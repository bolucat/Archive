using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using SagerNet;
using SFW.Services;
using SFW.Settings;
using SFW.Terminal;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.System;
using WinRT.Interop;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    private string? _requestedInbox;
    private readonly List<SendTransfer> _sendTransfers = [];
    private readonly List<DownloadTransfer> _downloads = [];
    private RemoteServer? _server;
    private event Action? TaildropDownloadsUpdated;
    private static readonly string TransferCache = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SagerNet", "SFW", "Transfers");
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(10);

    internal void OpenTaildrop(string endpointTag)
    {
        _requestedInbox = endpointTag;
        if (IsLoaded) TryOpenInbox();
        else Loaded += OnInboxLoaded;
    }

    private void OnInboxLoaded(object sender, RoutedEventArgs args)
    {
        Loaded -= OnInboxLoaded;
        TryOpenInbox();
    }

    private void TryOpenInbox()
    {
        if (_requestedInbox is not { } tag || !_local || !IsLoaded || _client == null ||
            _status?.SupportsTaildrop != true || SshEndpoints.Length == 0)
            return;
        _requestedInbox = null;
        if (!SshEndpoints.Any(endpoint => endpoint.EndpointTag == tag)) tag = SshEndpoints[0].EndpointTag;
        OpenTaildropPage(tag);
    }

    private void OpenTaildropPage(string tag)
    {
        if (_stack.Count > 0 && _stack[^1] is TaildropInboxPage current && current.EndpointTag == tag)
            return;
        Push(new TaildropInboxPage(this, tag));
    }

    private string ServerKey => _server?.Id ?? "";

    private static string TransferServerKey(RemoteServer? server) => server?.Id ?? "";

    private static CommandClient NewTransferClient(RemoteServer? server)
    {
        if (server == null) return Libbox.NewStandaloneCommandClient()!;
        using var options = Libbox.NewRemoteConnectionOptions();
        options.URL = server.ConnectUrl;
        options.Secret = server.Secret;
        return Libbox.NewStandaloneRemoteCommandClient(options)!;
    }

    private IEnumerable<SendTransfer> CurrentTaildropSends(string tag) =>
        _sendTransfers.Where(s => s.ServerKey == ServerKey && s.EndpointTag == tag);

    private bool HasTaildropSends(string tag) => CurrentTaildropSends(tag).Any();
    private bool HasFailedTaildropSends(string tag) => CurrentTaildropSends(tag).Any(s => s.ErrorMessage != null);
    private bool IsSendingTaildrop(string tag) => CurrentTaildropSends(tag).Any(s => !s.Finished);

    private void ClearTaildropTransfers()
    {
        foreach (var transfer in _sendTransfers.ToArray()) transfer.Dispose();
        _sendTransfers.Clear();
        foreach (var download in _downloads.ToArray()) download.Dispose();
        _downloads.Clear();
        TaildropSendsUpdated?.Invoke();
        TaildropDownloadsUpdated?.Invoke();
    }

    private void RemoveSendTransfer(SendTransfer transfer)
    {
        if (!_sendTransfers.Remove(transfer)) return;
        transfer.Dispose();
        SyncRootEndpoints();
        TaildropSendsUpdated?.Invoke();
    }

    private void StartTaildropSend(string tag, string stableID, string peerName, string[] paths, bool openInbox = true)
    {
        var transfer = new SendTransfer(this, _server, tag, peerName);
        _sendTransfers.Add(transfer);
        SyncRootEndpoints();
        TaildropSendsUpdated?.Invoke();
        if (openInbox) OpenTaildropPage(tag);
        _ = transfer.StartUploadAsync(stableID, paths);
    }

    private async Task SendFilesAsync(CommandClient client, string tag, TailscalePeer peer)
    {
        var picker = new FileOpenPicker { FileTypeFilter = { "*" } };
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(_window));
        var files = await picker.PickMultipleFilesAsync();
        if (files.Count == 0 || client != _client) return;
        StartTaildropSend(tag, peer.StableID, SshTarget.PeerName(peer), files.Select(file => file.Path).ToArray(), openInbox: true);
    }

    private DownloadTransfer? FindTaildropDownload(string tag, string name) =>
        _downloads.FirstOrDefault(d => d.ServerKey == ServerKey && d.EndpointTag == tag && d.FileName == name);

    private void StartTaildropDownload(string tag, TaildropFile file, DownloadTarget target)
    {
        var download = new DownloadTransfer(this, _server, tag, file.Name, target);
        _downloads.Add(download);
        TaildropDownloadsUpdated?.Invoke();
        download.Start();
    }

    private void RemoveTaildropDownload(DownloadTransfer download)
    {
        if (!_downloads.Remove(download)) return;
        download.Dispose();
        TaildropDownloadsUpdated?.Invoke();
    }

    private const int SaveDialogBufferLength = 32768;
    private const int OfnOverwritePrompt = 0x2;
    private const int OfnNoChangeDirectory = 0x8;
    private const int OfnPathMustExist = 0x800;
    private const int OfnExplorer = 0x80000;

    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct OpenFileName
    {
        public int StructSize;
        public nint Owner;
        public nint Instance;
        public char* Filter;
        public char* CustomFilter;
        public int MaxCustomFilter;
        public int FilterIndex;
        public char* File;
        public int MaxFile;
        public char* FileTitle;
        public int MaxFileTitle;
        public char* InitialDirectory;
        public char* Title;
        public int Flags;
        public short FileOffset;
        public short FileExtension;
        public char* DefaultExtension;
        public nint CustomData;
        public nint Hook;
        public char* TemplateName;
        public nint Reserved;
        public int ReservedFlags;
        public int FlagsEx;
    }

    [LibraryImport("comdlg32.dll", EntryPoint = "GetSaveFileNameW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static unsafe partial bool GetSaveFileName(OpenFileName* parameters);

    [LibraryImport("comdlg32.dll")]
    private static partial uint CommDlgExtendedError();

    private unsafe string? PickTaildropSavePath(string name)
    {
        var buffer = new char[SaveDialogBufferLength];
        name.AsSpan(0, Math.Min(name.Length, SaveDialogBufferLength - 1)).CopyTo(buffer);
        var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        var initialDirectory = Directory.Exists(downloads) ? downloads : "";
        const string filter = "All files\0*.*\0\0";
        fixed (char* file = buffer)
        fixed (char* filterText = filter)
        fixed (char* directory = initialDirectory)
        {
            var parameters = new OpenFileName
            {
                StructSize = sizeof(OpenFileName),
                Owner = WindowNative.GetWindowHandle(_window),
                Filter = filterText,
                FilterIndex = 1,
                File = file,
                MaxFile = SaveDialogBufferLength,
                InitialDirectory = initialDirectory.Length > 0 ? directory : null,
                Flags = OfnOverwritePrompt | OfnNoChangeDirectory | OfnPathMustExist | OfnExplorer,
            };
            if (GetSaveFileName(&parameters)) return new string(file);
            var error = CommDlgExtendedError();
            if (error != 0) throw new InvalidOperationException($"Could not open the save dialog (0x{error:x}).");
            return null;
        }
    }

    private static void CleanDownloads()
    {
        try
        {
            if (!Directory.Exists(TransferCache)) return;
            var cutoff = DateTime.UtcNow - CacheLifetime;
            foreach (var folder in new DirectoryInfo(TransferCache).EnumerateDirectories())
            {
                if (folder.LastWriteTimeUtc > cutoff || !Guid.TryParseExact(folder.Name, "N", out _)) continue;
                try { folder.Delete(recursive: true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static async Task RemoveDownloadAsync(string path)
    {
        await Task.Delay(CacheLifetime).ConfigureAwait(false);
        try { Directory.Delete(Path.GetDirectoryName(path)!, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static string TemporaryFile(string name)
    {
        if (name.Length == 0 || name is "." or ".." || name != Path.GetFileName(name))
            throw new IOException("Invalid file name.");
        var folder = Directory.CreateDirectory(Path.Combine(TransferCache, Guid.NewGuid().ToString("N")));
        return Path.Combine(folder.FullName, name);
    }

    private enum ReceiveAction { Save, Open, Share }

    private sealed record DownloadTarget(string Path, ReceiveAction Action, long Size)
    {
        public string Partial { get; } = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Path)!, $".{Guid.NewGuid():N}.partial");
    }

    private sealed class SendFileState(string name, long size)
    {
        public string Name { get; } = name;
        public long Size { get; } = size;
        public long SentBytes { get; set; }
        public bool Completed { get; set; }
    }

    private sealed class SendTransfer : ToolSession, ITaildropSendHandler
    {
        private readonly ToolsPage _page;
        private readonly RemoteServer? _server;
        public Guid Id { get; } = Guid.NewGuid();
        public string ServerKey { get; }
        public string EndpointTag { get; }
        public string PeerName { get; }
        public List<SendFileState> Files { get; } = [];
        public bool Finished { get; private set; }
        public string? ErrorMessage { get; private set; }

        public SendTransfer(ToolsPage page, RemoteServer? server, string endpointTag, string peerName)
        {
            _page = page;
            _server = server;
            ServerKey = TransferServerKey(server);
            EndpointTag = endpointTag;
            PeerName = peerName;
        }

        public async Task StartUploadAsync(string stableID, string[] paths)
        {
            var tag = EndpointTag;
            try
            {
                var outgoing = await Task.Run(() => paths.Select(path =>
                {
                    var info = new FileInfo(path);
                    return new TaildropOutgoingFile(info.Name, info.Length);
                }).ToArray());
                if (IsClosed) return;
                foreach (var entry in outgoing) Files.Add(new SendFileState(entry.Name, entry.Size));
                _page.TaildropSendsUpdated?.Invoke();

                var options = new TaildropSendOptions(tag, stableID, outgoing);
                var client = await Task.Run(() => NewTransferClient(_server));
                var released = 0;
                void ReleaseClient()
                {
                    if (Interlocked.Exchange(ref released, 1) == 0) client.Dispose();
                }
                var send = await StartAsync(() => client.SendTaildropFiles(options, this)!, s =>
                {
                    s.Close();
                    ReleaseClient();
                });
                if (send == null)
                {
                    ReleaseClient();
                    return;
                }
                await Task.Run(() =>
                {
                    var buffer = new byte[Libbox.TaildropChunkSize];
                    foreach (var path in paths)
                    {
                        using var stream = File.OpenRead(path);
                        int length;
                        while ((length = stream.Read(buffer)) != 0)
                            send.WriteChunk(length == buffer.Length ? buffer : buffer[..length]);
                        send.FinishFile();
                    }
                });
            }
            catch (Exception error)
            {
                OnError(error.Message);
            }
        }

        public void OnProgress(int fileIndex, long sentBytes) => Post(() =>
        {
            if (fileIndex >= 0 && fileIndex < Files.Count)
            {
                Files[fileIndex].SentBytes = sentBytes;
                _page.TaildropSendsUpdated?.Invoke();
            }
        });

        public void OnFileCompleted(int fileIndex, long sentBytes) => Post(() =>
        {
            if (fileIndex >= 0 && fileIndex < Files.Count)
            {
                Files[fileIndex].SentBytes = sentBytes;
                Files[fileIndex].Completed = true;
                _page.TaildropSendsUpdated?.Invoke();
            }
        });

        public override void OnError(string message) => OnFinish(message);

        public void OnFinish(string errorMessage) => Post(() =>
        {
            Finished = true;
            if (errorMessage.Length > 0) ErrorMessage = errorMessage;
            _page.SyncRootEndpoints();
            _page.TaildropSendsUpdated?.Invoke();
        });
    }

    private sealed class TaildropInboxPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly ScrollViewer _scroll;
        private readonly StackPanel _root;
        private readonly ProgressRing _loading = new() { IsActive = true, Width = 28, Height = 28, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 32, 0, 0) };

        private readonly StackPanel _sendSection;
        private readonly TextBlock _sendHeading;
        private readonly SettingsGroup _sendGroup = new();
        private readonly Dictionary<(Guid SessionId, int Index), TransferRow> _sendRows = [];

        private readonly StackPanel _receiveSection;
        private readonly TextBlock _receiveHeading;
        private readonly SettingsGroup _receiveGroup = new();
        private readonly Dictionary<(string SenderId, string Name), TransferRow> _receiveRows = [];

        private readonly StackPanel _filesSection;
        private readonly TextBlock _filesHeading;
        private readonly SettingsGroup _filesGroup = new();
        private readonly Dictionary<string, ReceivedFileRow> _fileRows = [];

        private readonly InboxSession? _session;
        private readonly Button _moreButton;
        private TaildropInbox _inbox;
        private bool _inboxLoaded;
        private bool _navigated;
        private bool _presentingFailed;
        private bool _disposed;

        public string EndpointTag { get; }
        public override UIElement View => _scroll;

        public TaildropInboxPage(ToolsPage page, string tag) : base("Taildrop")
        {
            _page = page;
            EndpointTag = tag;

            var deleteAllItem = new MenuFlyoutItem
            {
                Text = "Delete all",
                Icon = AppIcons.Create(AppIcons.Delete),
                Foreground = ToolUI.ToneBrush(StatusTone.Bad),
            };
            deleteAllItem.Click += async (_, _) => await DeleteAllAsync();
            var moreFlyout = new MenuFlyout
            {
                Placement = FlyoutPlacementMode.BottomEdgeAlignedRight,
                Items = { deleteAllItem },
            };
            _moreButton = ToolUI.HeaderIconButton(AppIcons.MoreHorizontal, "More", flyout: moreFlyout);

            _sendHeading = ToolUI.SectionHeading("Send");
            _sendSection = new StackPanel { Visibility = Visibility.Collapsed, Children = { _sendHeading, _sendGroup } };

            _receiveHeading = ToolUI.SectionHeading("Receive");
            _receiveSection = new StackPanel { Visibility = Visibility.Collapsed, Children = { _receiveHeading, _receiveGroup } };

            _filesHeading = ToolUI.SectionHeading("Files");
            _filesSection = new StackPanel { Visibility = Visibility.Collapsed, Children = { _filesHeading, _filesGroup } };

            _root = ToolUI.PageStack();
            _root.Children.Add(_loading);
            _root.Children.Add(_sendSection);
            _root.Children.Add(_receiveSection);
            _root.Children.Add(_filesSection);
            _scroll = ToolUI.PageScroll(_root);

            _page.TaildropSendsUpdated += SyncSendSection;
            _page.TaildropDownloadsUpdated += SyncDownloadStates;
            if (_page._client is { } client)
            {
                _session = new InboxSession(this, client, tag);
                _page._activities.Add(_session);
            }
            else
            {
                _inboxLoaded = true;
                _loading.IsActive = false;
                _loading.Visibility = Visibility.Collapsed;
            }
            SyncSendSection();
        }

        public override void OnNavigatedTo()
        {
            _navigated = true;
            _ = PresentNextFailedSessionAsync();
        }

        public override void OnNavigatedFrom() => _navigated = false;

        private void UpdateSectionSpacing()
        {
            var hasAbove = false;
            if (_sendSection.Visibility == Visibility.Visible)
            {
                _sendHeading.Margin = new Thickness(1, 0, 0, 6);
                hasAbove = true;
            }
            if (_receiveSection.Visibility == Visibility.Visible)
            {
                _receiveHeading.Margin = hasAbove ? new Thickness(1, 20, 0, 6) : new Thickness(1, 0, 0, 6);
                hasAbove = true;
            }
            if (_filesSection.Visibility == Visibility.Visible)
            {
                _filesHeading.Margin = hasAbove ? new Thickness(1, 20, 0, 6) : new Thickness(1, 0, 0, 6);
                hasAbove = true;
            }
            if (_inboxLoaded && !hasAbove && !_presentingFailed && !_disposed)
                _page.PopIfCurrent(this);
        }

        private async Task PresentNextFailedSessionAsync()
        {
            if (!_navigated || _presentingFailed || _disposed) return;
            if (_page._window.Content?.XamlRoot is not { } root) return;
            var failed = _page.CurrentTaildropSends(EndpointTag).FirstOrDefault(s => s.ErrorMessage != null);
            if (failed == null) return;
            _presentingFailed = true;
            try
            {
                await ErrorDialog.ShowAsync(root, "Error", failed.ErrorMessage!);
            }
            finally
            {
                _presentingFailed = false;
                _page.RemoveSendTransfer(failed);
            }
            if (!_disposed) await PresentNextFailedSessionAsync();
        }

        private void OnInboxUpdate(TaildropInbox inbox)
        {
            _inbox = inbox;
            _inboxLoaded = true;
            _loading.IsActive = false;
            _loading.Visibility = Visibility.Collapsed;

            SyncReceiveSection(inbox.Receiving);
            SyncFilesSection(inbox.Files);
            Actions = inbox.Files.Length > 0 ? _moreButton : null;
            UpdateSectionSpacing();
            if (inbox.Files.Length != 0 && _page._client is { } client)
                _ = MarkReadAsync(client, inbox.EndpointTag);
        }

        private async Task MarkReadAsync(CommandClient client, string tag)
        {
            try { await Task.Run(() => client.MarkTaildropInboxRead(tag)); }
            catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
        }

        private void SyncSendSection()
        {
            var active = new HashSet<(Guid, int)>();
            foreach (var session in _page.CurrentTaildropSends(EndpointTag))
            {
                var files = session.Files.Count > 0
                    ? session.Files
                    : [new SendFileState("Starting…", 0)];
                for (var i = 0; i < files.Count; i++)
                {
                    var key = (session.Id, i);
                    active.Add(key);
                    var file = files[i];
                    var transfer = session;
                    if (!_sendRows.TryGetValue(key, out var row))
                    {
                        row = new TransferRow(() => _page.RemoveSendTransfer(transfer));
                        _sendRows.Add(key, row);
                        _sendGroup.Items.Add(row.Card);
                    }
                    var subtitle = $"{FormatTransferProgress(file.SentBytes, file.Size, session.Finished)} · to {session.PeerName}";
                    row.Update(file.Name, subtitle, file.SentBytes, file.Size, session.Finished);
                }
            }
            foreach (var key in _sendRows.Keys.Where(k => !active.Contains(k)).ToArray())
            {
                _sendGroup.Items.Remove(_sendRows[key].Card);
                _sendRows.Remove(key);
            }
            _sendSection.Visibility = _sendGroup.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            UpdateSectionSpacing();
            _ = PresentNextFailedSessionAsync();
        }

        private void SyncReceiveSection(TaildropReceivingFile[] receiving)
        {
            var active = new HashSet<(string, string)>();
            foreach (var file in receiving)
            {
                var key = (file.SenderID, file.Name);
                active.Add(key);
                var senderId = file.SenderID;
                var fileName = file.Name;
                if (!_receiveRows.TryGetValue(key, out var row))
                {
                    row = new TransferRow(async () =>
                    {
                        if (_page._client is not { } client) return;
                        try { await Task.Run(() => client.CancelTaildropReceiving(EndpointTag, senderId, fileName)); }
                        catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
                    });
                    _receiveRows.Add(key, row);
                    _receiveGroup.Items.Add(row.Card);
                }
                var sender = file.SenderName.Length > 0 ? $" · from {file.SenderName}" : "";
                row.Update(file.Name, $"{FormatTransferProgress(file.ReceivedBytes, file.Size, false)}{sender}",
                    file.ReceivedBytes, file.Size, finished: false);
            }
            foreach (var key in _receiveRows.Keys.Where(k => !active.Contains(k)).ToArray())
            {
                _receiveGroup.Items.Remove(_receiveRows[key].Card);
                _receiveRows.Remove(key);
            }
            _receiveSection.Visibility = _receiveGroup.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void SyncFilesSection(TaildropFile[] files)
        {
            var active = new HashSet<string>();
            foreach (var file in files)
            {
                active.Add(file.Name);
                if (!_fileRows.TryGetValue(file.Name, out var row))
                {
                    var fileName = file.Name;
                    row = new ReceivedFileRow(
                        onOpen: () => StartDownload(fileName, ReceiveAction.Open),
                        onSave: () => StartDownload(fileName, ReceiveAction.Save),
                        onShare: () => StartDownload(fileName, ReceiveAction.Share),
                        onDelete: () => _ = DeleteFileAsync(fileName),
                        onCancelDownload: () => CancelDownload(fileName));
                    _fileRows.Add(file.Name, row);
                    _filesGroup.Items.Add(row.Card);
                }
                var parts = new List<string> { Libbox.FormatBytes(file.Size) };
                if (file.SenderName.Length > 0) parts.Add($"from {file.SenderName}");
                if (file.ModifiedAt > 0) parts.Add(ToolUI.FormatRelativeTime(file.ModifiedAt));
                row.Update(file.Name, string.Join(" · ", parts));
                UpdateDownloadState(file.Name, row);
            }
            foreach (var name in _fileRows.Keys.Where(n => !active.Contains(n)).ToArray())
            {
                _filesGroup.Items.Remove(_fileRows[name].Card);
                _fileRows.Remove(name);
            }
            _filesSection.Visibility = _filesGroup.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void SyncDownloadStates()
        {
            foreach (var (name, row) in _fileRows) UpdateDownloadState(name, row);
        }

        private void UpdateDownloadState(string name, ReceivedFileRow row)
        {
            if (_page.FindTaildropDownload(EndpointTag, name) is { } download)
                row.SetDownloading(true, download.Received, download.Total);
            else
                row.SetDownloading(false, 0, 0);
        }

        private void StartDownload(string fileName, ReceiveAction action)
        {
            if (_page._client is not { } client ||
                _page.FindTaildropDownload(EndpointTag, fileName) != null ||
                _inbox.Files?.FirstOrDefault(f => f.Name == fileName) is not { } file) return;
            var name = string.Join("_", file.Name.Split(Path.GetInvalidFileNameChars())).TrimEnd(' ', '.');
            if (name.Length == 0) name = "file";
            string destination;
            if (action == ReceiveAction.Save)
            {
                try
                {
                    if (_page.PickTaildropSavePath(name) is not { } target || _page._client != client ||
                        _page.FindTaildropDownload(EndpointTag, fileName) != null) return;
                    destination = target;
                }
                catch (Exception error)
                {
                    _page.ShowError(error.Message);
                    return;
                }
            }
            else
            {
                try { destination = TemporaryFile(name); }
                catch (Exception error)
                {
                    _page.ShowError(error.Message);
                    return;
                }
            }
            _page.StartTaildropDownload(EndpointTag, file, new DownloadTarget(destination, action, file.Size));
        }

        private void CancelDownload(string fileName)
        {
            if (_page.FindTaildropDownload(EndpointTag, fileName) is { } download)
                _page.RemoveTaildropDownload(download);
        }

        private async Task DeleteFileAsync(string name)
        {
            if (_page._client is not { } client) return;
            if (!await _page.ConfirmDestructiveAsync("Delete", $"Delete this received file?\n\n{name}", "Delete") ||
                client != _page._client) return;
            try { await Task.Run(() => client.DeleteTaildropFile(EndpointTag, name)); }
            catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
        }

        private async Task DeleteAllAsync()
        {
            if (_page._client is not { } client || _inbox.Files is not { Length: > 0 } files) return;
            var names = files.Select(f => f.Name).ToArray();
            try
            {
                await Task.Run(() =>
                {
                    foreach (var name in names) client.DeleteTaildropFile(EndpointTag, name);
                });
            }
            catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
        }

        private static string FormatTransferProgress(long transferred, long total, bool finished)
        {
            if (total <= 0) return Libbox.FormatBytes(transferred);
            if (finished && transferred >= total) return Libbox.FormatBytes(total);
            return $"{Libbox.FormatBytes(transferred)} / {Libbox.FormatBytes(total)}";
        }

        public override void Dispose()
        {
            _disposed = true;
            _page.TaildropSendsUpdated -= SyncSendSection;
            _page.TaildropDownloadsUpdated -= SyncDownloadStates;
            if (_session != null)
            {
                _page._activities.Remove(_session);
                _session.Dispose();
            }
        }

        private sealed class InboxSession : ToolSession, ITaildropInboxHandler
        {
            private readonly TaildropInboxPage _owner;

            public InboxSession(TaildropInboxPage owner, CommandClient client, string tag)
            {
                _owner = owner;
                _ = StartAsync(() => client.SubscribeTaildropInbox(tag, this)!, s => s.Close());
            }

            public void OnInboxUpdate(TaildropInbox inbox) => Post(() => _owner.OnInboxUpdate(inbox));

            public override void OnError(string message) => Post(() =>
            {
                _owner._page.ShowError(message);
                _owner._page.PopIfCurrent(_owner);
            });
        }
    }

    private sealed class TransferRow
    {
        private readonly TextBlock _name = new() { TextTrimming = TextTrimming.CharacterEllipsis };
        private readonly TextBlock _subtitle = new() { Style = AppTheme.Style("DetailStyle") };
        private readonly ProgressBar _progress = new();
        private readonly Button _cancel;
        private readonly FontIcon _cancelIcon;

        public SettingsCard Card { get; }

        public TransferRow(Action onCancel)
        {
            _cancel = ToolUI.InlineIconButton(AppIcons.Dismiss, "Cancel", onClick: onCancel, destructive: true);
            _cancelIcon = (FontIcon)_cancel.Content;
            var header = new Grid
            {
                ColumnSpacing = 12,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = GridLength.Auto },
                },
                Children =
                {
                    new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Children = { _name, _subtitle } },
                    _cancel,
                },
            };
            Grid.SetColumn(_cancel, 1);
            Card = new SettingsCard
            {
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Content = new StackPanel
                {
                    Spacing = 8,
                    Padding = new Thickness(0, 4, 0, 4),
                    Children = { header, _progress },
                },
            };
        }

        public void Update(string name, string subtitle, long transferred, long total, bool finished)
        {
            _name.Text = name;
            _subtitle.Text = subtitle;
            _progress.Visibility = finished ? Visibility.Collapsed : Visibility.Visible;
            if (!finished)
            {
                _progress.IsIndeterminate = total <= 0;
                _progress.Maximum = Math.Max(total, 1);
                _progress.Value = Math.Clamp(transferred, 0, Math.Max(total, 1));
            }
            _cancelIcon.Foreground = finished ? ToolUI.Brush("TextFillColorSecondaryBrush") : ToolUI.ToneBrush(StatusTone.Bad);
            ToolTipService.SetToolTip(_cancel, finished ? "Close" : "Cancel");
        }
    }

    private sealed class ReceivedFileRow
    {
        private readonly Button _moreButton;
        private readonly StackPanel _progressPanel;
        private readonly ProgressBar _progress = new() { Width = 72, VerticalAlignment = VerticalAlignment.Center };

        public SettingsCard Card { get; }

        public ReceivedFileRow(Action onOpen, Action onSave, Action onShare, Action onDelete, Action onCancelDownload)
        {
            var saveItem = new MenuFlyoutItem { Text = "Save", Icon = AppIcons.Create(AppIcons.Save) };
            saveItem.Click += (_, _) => onSave();
            var shareItem = new MenuFlyoutItem { Text = "Share", Icon = AppIcons.Create(AppIcons.Share) };
            shareItem.Click += (_, _) => onShare();
            var deleteItem = new MenuFlyoutItem
            {
                Text = "Delete",
                Icon = AppIcons.Create(AppIcons.Delete),
                Foreground = ToolUI.ToneBrush(StatusTone.Bad),
            };
            deleteItem.Click += (_, _) => onDelete();
            var menu = new MenuFlyout
            {
                Placement = FlyoutPlacementMode.BottomEdgeAlignedRight,
                Items = { saveItem, shareItem, deleteItem },
            };
            _moreButton = ToolUI.InlineIconButton(AppIcons.MoreHorizontal, "More", flyout: menu);

            var cancelButton = ToolUI.InlineIconButton(AppIcons.Dismiss, "Cancel", onClick: onCancelDownload, destructive: true);
            _progressPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center,
                Visibility = Visibility.Collapsed,
                Children = { _progress, cancelButton },
            };

            Card = new SettingsCard
            {
                IsClickEnabled = true,
                TrailingContent = new Grid { Children = { _moreButton, _progressPanel } },
            };
            Card.Click += (_, _) => onOpen();
        }

        public void Update(string name, string subtitle)
        {
            Card.Header = name;
            Card.Description = subtitle;
        }

        public void SetDownloading(bool active, long received, long total)
        {
            _moreButton.Visibility = active ? Visibility.Collapsed : Visibility.Visible;
            _progressPanel.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            if (active)
            {
                _progress.IsIndeterminate = total <= 0;
                _progress.Maximum = Math.Max(total, 1);
                _progress.Value = Math.Clamp(received, 0, Math.Max(total, 1));
            }
        }
    }

    private sealed class DownloadTransfer : ToolSession, ITaildropDownloadHandler
    {
        private readonly ToolsPage _page;
        private readonly RemoteServer? _server;
        private readonly DownloadTarget _target;
        private bool _received;

        public string ServerKey { get; }
        public string EndpointTag { get; }
        public string FileName { get; }
        public long Received { get; private set; }
        public long Total { get; private set; }

        public DownloadTransfer(ToolsPage page, RemoteServer? server, string endpointTag, string fileName, DownloadTarget target)
        {
            _page = page;
            _server = server;
            _target = target;
            ServerKey = TransferServerKey(server);
            EndpointTag = endpointTag;
            FileName = fileName;
            Total = target.Size;
        }

        public async void Start()
        {
            CommandClient? client = null;
            var released = 0;
            void ReleaseClient()
            {
                if (client != null && Interlocked.Exchange(ref released, 1) == 0) client.Dispose();
            }
            var session = await StartAsync(() =>
            {
                client = NewTransferClient(_server);
                return client.DownloadTaildropFile(EndpointTag, FileName, _target.Partial, this)!;
            }, s =>
            {
                s.Close();
                ReleaseClient();
                if (!_received && File.Exists(_target.Partial))
                {
                    try { File.Delete(_target.Partial); }
                    catch (IOException) { }
                }
            });
            if (session == null) ReleaseClient();
        }

        public void OnProgress(long downloaded, long total) => Post(() =>
        {
            Received = downloaded;
            Total = total;
            _page.TaildropDownloadsUpdated?.Invoke();
        });

        public override void OnError(string message) => OnFinish(message);

        public void OnFinish(string errorMessage) => Post(() =>
        {
            _received = errorMessage.Length == 0;
            _page.RemoveTaildropDownload(this);
            if (!_received) _page.ShowError(errorMessage);
            else _ = CompleteDownloadAsync(_target);
        });

        private async Task CompleteDownloadAsync(DownloadTarget target)
        {
            try
            {
                if (new FileInfo(target.Partial).Length != target.Size)
                {
                    File.Delete(target.Partial);
                    throw new IOException("Incomplete Taildrop download.");
                }
                File.Move(target.Partial, target.Path, overwrite: true);
                if (target.Action == ReceiveAction.Save) return;
                if (target.Action == ReceiveAction.Share)
                {
                    await FileShareDialog.ShowAsync(_page._window, target.Path);
                    return;
                }
                var file = await StorageFile.GetFileFromPathAsync(target.Path);
                if (!await Launcher.LaunchFileAsync(file, new LauncherOptions { TreatAsUntrusted = true }))
                    _page.ShowError($"Windows couldn’t open {file.Name}.");
            }
            catch (Exception error)
            {
                _page.ShowError(File.Exists(target.Partial)
                    ? $"{error.Message}\n\n{target.Partial}" : error.Message);
            }
            finally
            {
                if (target.Action != ReceiveAction.Save) _ = RemoveDownloadAsync(target.Path);
            }
        }
    }
}
