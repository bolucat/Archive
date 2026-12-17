using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Services;
using SFW.Settings;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Ellipse = Microsoft.UI.Xaml.Shapes.Ellipse;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    private const int MaxReportPreviewBytes = 2 * 1024 * 1024;

    private sealed record Report(int Kind, ReportEntry Entry, DirectoryInfo? Directory = null)
    {
        public string FormattedDate => DateTimeOffset.FromUnixTimeMilliseconds(Entry.RecordedAt).LocalDateTime.ToString("G");
        public string ShortDate => DateTimeOffset.FromUnixTimeMilliseconds(Entry.RecordedAt).LocalDateTime.ToString("g");

        public ReportFile[] Read()
        {
            if (Directory != null)
            {
                var files = ApplicationReports.Files(Directory)
                    .Select(file => file.Extension.Equals(".dmp", StringComparison.OrdinalIgnoreCase)
                        ? new ReportFile(file.Name, [], true)
                        : new ReportFile(file.Name, ReadFilePreview(file), false)).ToArray();
                if (!Entry.IsRead) File.WriteAllBytes(Path.Combine(Directory.FullName, ".read"), []);
                return files;
            }
            using var client = Libbox.NewStandaloneCommandClient()!;
            var result = client.ReadReport(Kind, Entry.Name);
            if (!Entry.IsRead) client.MarkReportRead(Kind, Entry.Name);
            return result;
        }

        public void Delete()
        {
            if (Directory != null)
            {
                Directory.Delete(recursive: true);
                return;
            }
            using var client = Libbox.NewStandaloneCommandClient()!;
            client.DeleteReport(Kind, Entry.Name);
        }

        public void Export(string destination, bool withConfiguration, bool withLog, bool encrypt)
        {
            if (Directory == null)
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                client.ExportReport(Kind, Entry.Name, withConfiguration, withLog, encrypt, destination);
                return;
            }
            var temp = System.IO.Directory.CreateDirectory(Path.Combine(Preferences.DirectoryPath, "temp", Guid.NewGuid().ToString("N")));
            try
            {
                var source = temp.CreateSubdirectory(Directory.Name);
                foreach (var entry in ApplicationReports.Files(Directory))
                {
                    if (!withConfiguration && entry.Name.Equals("configuration.json", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!withLog && entry.Name is "go.log" or "native.log") continue;
                    entry.CopyTo(Path.Combine(source.FullName, entry.Name));
                }
                Libbox.CreateZipArchive(source.FullName, destination, encrypt);
            }
            finally { temp.Delete(recursive: true); }
        }

        private static byte[] ReadFilePreview(FileInfo file)
        {
            if (file.Length <= MaxReportPreviewBytes) return File.ReadAllBytes(file.FullName);
            using var stream = file.OpenRead();
            stream.Seek(-MaxReportPreviewBytes, SeekOrigin.End);
            var buffer = new byte[MaxReportPreviewBytes];
            var read = stream.Read(buffer, 0, buffer.Length);
            var text = Encoding.UTF8.GetString(buffer, 0, read);
            var lineBreak = text.IndexOf('\n');
            if (lineBreak >= 0) text = text[(lineBreak + 1)..];
            return Encoding.UTF8.GetBytes("…\n" + text);
        }
    }

    private static string ReportFileDisplayName(int kind, string name) => name switch
    {
        "metadata.json" => "Metadata",
        "configuration.json" => "Configuration",
        "go.log" => kind == Libbox.ReportCrash ? "Go crash log" : "Log",
        "managed.log" => ".NET crash log",
        "native.log" => "Crash report",
        "js.log" => "JS log",
        "timeline.jsonl" => "Timeline",
        "events.jsonl" => "Events",
        _ => name,
    };

    private static (Report[] Items, string? ServiceError) LoadReports(int kind, bool service)
    {
        var reports = new List<Report>();
        if (kind == Libbox.ReportCrash)
        {
            foreach (var path in ApplicationReports.Directories())
            {
                var timestamp = ApplicationReports.RecordedAt(path);
                var isRead = File.Exists(Path.Combine(path.FullName, ".read"));
                reports.Add(new Report(kind, new ReportEntry(path.Name, timestamp, isRead), path));
            }
        }
        string? serviceError = null;
        try
        {
            if (service)
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                reports.AddRange(client.ListReports(kind).Select(entry => new Report(kind, entry)));
            }
        }
        catch (Exception error) { serviceError = error.Message; }
        return (reports.OrderByDescending(report => report.Entry.RecordedAt).ToArray(), serviceError);
    }

    private async Task RefreshAllReportBadgesAsync()
    {
        foreach (var kind in new[] { Libbox.ReportCrash, Libbox.ReportOOM, Libbox.ReportPower })
        {
            if (!_local) return;
            try
            {
                var service = _runtime.LocalServiceAvailable;
                var (items, _) = await Task.Run(() => LoadReports(kind, service));
                if (!_local) return;
                UpdateReportBadge(kind, items.Count(r => !r.Entry.IsRead));
            }
            catch { }
        }
    }

    private void UpdateReportBadge(int kind, int unread)
    {
        _reportUnread[kind] = unread;
        if (_reportBadges.TryGetValue(kind, out var badge))
        {
            badge.Value = unread;
            badge.Visibility = unread > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        RefreshBadge();
    }

    private sealed class ReportListPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly int _kind;
        private readonly ScrollViewer _scroll;
        private readonly ProgressRing _loading = new()
        {
            IsActive = true,
            Width = 28,
            Height = 28,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 32, 0, 0),
        };
        private readonly StackPanel _content = new() { Visibility = Visibility.Collapsed };
        private readonly SettingsGroup _reportsGroup = new();
        private readonly Button _moreButton;
        private readonly MenuFlyout _moreMenu = new() { Placement = FlyoutPlacementMode.BottomEdgeAlignedRight };

        private Report[] _reports = [];
        private int _revision;
        private bool _disposed;

        public override UIElement View => _scroll;

        public ReportListPage(ToolsPage page, int kind, string title) : base(title)
        {
            _page = page;
            _kind = kind;

            _moreMenu.Opening += (_, _) => PopulateMenu();
            _moreButton = ToolUI.HeaderIconButton(AppIcons.MoreHorizontal, "More", flyout: _moreMenu);
            if (_kind == Libbox.ReportOOM || CrashTriggerAvailable(_kind)) Actions = _moreButton;

            var reportsBlock = new StackPanel();
            reportsBlock.Children.Add(ToolUI.SectionHeading("Reports", first: kind != Libbox.ReportPower));
            reportsBlock.Children.Add(_reportsGroup);
            if (kind == Libbox.ReportCrash)
                reportsBlock.Children.Add(ToolUI.SectionFooter("You will receive a report when a crash occurs."));
            else if (kind == Libbox.ReportOOM)
                reportsBlock.Children.Add(ToolUI.SectionFooter("When memory limit is enabled, you will receive a report if the service memory exceeds the limit. You can also manually trigger report collection."));

            if (kind == Libbox.ReportPower)
            {
                _content.Children.Add(ToolUI.SectionHeading("Settings", first: true));
                _content.Children.Add(new ReportSettingsView(kind, _page._runtime));
                _content.Children.Add(reportsBlock);
            }
            else if (kind == Libbox.ReportOOM)
            {
                _content.Children.Add(reportsBlock);
                _content.Children.Add(ToolUI.SectionHeading("Settings"));
                _content.Children.Add(new ReportSettingsView(kind, _page._runtime));
            }
            else
            {
                _content.Children.Add(reportsBlock);
            }

            var root = ToolUI.PageStack();
            root.Children.Add(_loading);
            root.Children.Add(_content);
            _scroll = ToolUI.PageScroll(root);
        }

        public override void OnNavigatedTo() => Reload();

        public void Reload() => _ = ReloadAsync();

        private void PopulateMenu()
        {
            _moreMenu.Items.Clear();
            if (CrashTriggerAvailable(_kind)) _moreMenu.Items.Add(CreateCrashTriggerMenu());
            if (_kind == Libbox.ReportOOM)
            {
                var fetch = new MenuFlyoutItem
                {
                    Text = "Fetch memory report",
                    Icon = AppIcons.Create(AppIcons.ArrowDownload),
                    IsEnabled = _page._runtime.Local.Running,
                };
                fetch.Click += async (_, _) => await FetchOomReportAsync();
                _moreMenu.Items.Add(fetch);
            }

            if (_reports.Length > 0)
            {
                var deleteAll = new MenuFlyoutItem
                {
                    Text = "Delete all",
                    Icon = AppIcons.Create(AppIcons.Delete),
                    Foreground = ToolUI.ToneBrush(StatusTone.Bad),
                };
                deleteAll.Click += async (_, _) => await DeleteAllAsync();
                _moreMenu.Items.Add(deleteAll);
            }
        }

        private async Task ReloadAsync()
        {
            var current = ++_revision;
            if (_content.Visibility != Visibility.Visible)
            {
                _loading.IsActive = true;
                _loading.Visibility = Visibility.Visible;
            }
            try
            {
                var service = _page._runtime.LocalServiceAvailable;
                var (reports, serviceError) = await Task.Run(() => LoadReports(_kind, service));
                if (_disposed || current != _revision) return;
                _reports = reports;
                _page.UpdateReportBadge(_kind, reports.Count(r => !r.Entry.IsRead));
                RenderReports();
                Actions = _kind == Libbox.ReportOOM || CrashTriggerAvailable(_kind) || _reports.Length > 0 ? _moreButton : null;
                _loading.IsActive = false;
                _loading.Visibility = Visibility.Collapsed;
                _content.Visibility = Visibility.Visible;
                if (serviceError != null) _page.ShowError(serviceError);
            }
            catch (Exception error)
            {
                if (_disposed || current != _revision) return;
                _loading.IsActive = false;
                _loading.Visibility = Visibility.Collapsed;
                _content.Visibility = Visibility.Visible;
                _page.ShowError(error.Message);
            }
        }

        private void RenderReports()
        {
            _reportsGroup.Items.Clear();
            if (_reports.Length == 0)
            {
                _reportsGroup.Items.Add(ToolUI.EmptyCard("Empty"));
                return;
            }
            foreach (var report in _reports)
            {
                var current = report;
                var dot = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = ToolUI.ToneBrush(StatusTone.Accent),
                    Visibility = current.Entry.IsRead ? Visibility.Collapsed : Visibility.Visible,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                var label = new TextBlock
                {
                    Text = current.FormattedDate,
                    FontWeight = current.Entry.IsRead ? FontWeights.Normal : FontWeights.SemiBold,
                    TextWrapping = TextWrapping.Wrap,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                var row = new Grid
                {
                    ColumnSpacing = 10,
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = new GridLength(8) },
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    },
                    Children = { dot, label },
                };
                Grid.SetColumn(label, 1);

                var card = new SettingsCard
                {
                    Style = AppTheme.Style("SettingsNavigationCardStyle"),
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Content = row,
                };
                AutomationProperties.SetName(card, current.FormattedDate);
                card.Click += (_, _) => _page.Push(new ReportDetailPage(_page, current, () => _ = ReloadAsync()));
                _reportsGroup.Items.Add(card);
            }
        }

        private async Task FetchOomReportAsync()
        {
            try
            {
                await Task.Run(() =>
                {
                    using var client = Libbox.NewStandaloneCommandClient()!;
                    client.TriggerOOMReport();
                });
                await Task.Delay(1000);
                if (!_disposed) await ReloadAsync();
            }
            catch (Exception error)
            {
                if (!_disposed) _page.ShowError(error.Message);
            }
        }

        private async Task DeleteAllAsync()
        {
            if (_reports.Length == 0) return;
            var snapshot = _reports;
            try
            {
                await Task.Run(() =>
                {
                    foreach (var report in snapshot.Where(r => r.Directory != null)) report.Delete();
                    if (!snapshot.Any(r => r.Directory == null)) return;
                    using var client = Libbox.NewStandaloneCommandClient()!;
                    client.DeleteAllReports(_kind);
                });
                if (!_disposed) await ReloadAsync();
            }
            catch (Exception error)
            {
                if (!_disposed) _page.ShowError(error.Message);
            }
        }

        private MenuFlyoutSubItem CreateCrashTriggerMenu()
        {
            void Add(MenuFlyoutSubItem menu, string text, Func<Task> trigger)
            {
                var item = new MenuFlyoutItem { Text = text };
                item.Click += async (_, _) =>
                {
                    try { await trigger(); }
                    catch (Exception error) { if (!_disposed) _page.ShowError(error.Message); }
                };
                menu.Items.Add(item);
            }
            var application = new MenuFlyoutSubItem { Text = "Application" };
            Add(application, "Go crash", () =>
            {
                Libbox.TriggerGoPanic();
                return Task.CompletedTask;
            });
            Add(application, "Native crash", TriggerApplicationNativeCrashAsync);
            Add(application, ".NET crash", () =>
            {
                TriggerApplicationManagedCrash();
                return Task.CompletedTask;
            });
            var menu = new MenuFlyoutSubItem
            {
                Text = "Crash trigger",
                Icon = AppIcons.Create(AppIcons.Bug),
                Items = { application },
            };
            if (_page._runtime.LocalServiceAvailable)
            {
                var service = new MenuFlyoutSubItem { Text = "Service" };
                Add(service, "Go crash", () => TriggerServiceCrashAsync(client => client.TriggerGoCrash()));
                Add(service, "Native crash", () => TriggerServiceCrashAsync(client => client.TriggerNativeCrash()));
                menu.Items.Add(service);
            }
            return menu;
        }

        private async Task TriggerServiceCrashAsync(Action<CommandClient> trigger)
        {
            await Task.Run(() =>
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                trigger(client);
            });
            await Task.Delay(1000);
            if (!_disposed) await ReloadAsync();
        }

        public override void Dispose() => _disposed = true;
    }

#if DEBUG
    private static bool CrashTriggerAvailable(int kind) => kind == Libbox.ReportCrash;
#else
    private static bool CrashTriggerAvailable(int kind) => false;
#endif

    private static async void TriggerApplicationManagedCrash()
    {
        await Task.Delay(200);
        throw new InvalidOperationException("debug managed crash");
    }

    private static async Task TriggerApplicationNativeCrashAsync()
    {
        await Task.Delay(200);
        RaiseFailFastException(0, 0, 0);
    }

    [DllImport("kernel32.dll")]
    private static extern void RaiseFailFastException(nint exceptionRecord, nint contextRecord, uint flags);

    private sealed class ReportDetailPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly Report _report;
        private readonly Action _onChanged;
        private readonly Grid _root = new();
        private readonly ScrollViewer _scroll;
        private readonly ProgressRing _loading = new()
        {
            IsActive = true,
            Width = 32,
            Height = 32,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        private readonly TextBlock _empty = new()
        {
            Text = "Empty",
            Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Visibility = Visibility.Collapsed,
        };
        private readonly SettingsGroup _filesGroup = new();
        private readonly StackPanel _headerActions;
        private ReportFile[] _files = [];
        private bool _disposed;

        public override UIElement View => _root;

        public ReportDetailPage(ToolsPage page, Report report, Action onChanged) : base(report.ShortDate)
        {
            _page = page;
            _report = report;
            _onChanged = onChanged;

            var shareButton = ToolUI.HeaderIconButton(AppIcons.Share, "Share", onClick: async () =>
            {
                try { await _page.ExportReportAsync(_report, _files); }
                catch (Exception error) { _page.ShowError(error.Message); }
            });
            var deleteButton = ToolUI.HeaderIconButton(AppIcons.Delete, "Delete", destructive: true, onClick: async () =>
            {
                try
                {
                    await Task.Run(_report.Delete);
                    _onChanged();
                    _page.PopIfCurrent(this);
                }
                catch (Exception error) { _page.ShowError(error.Message); }
            });
            _headerActions = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Children = { shareButton, deleteButton },
            };

            var stack = ToolUI.PageStack();
            stack.Children.Add(ToolUI.SectionHeading("Files", first: true));
            stack.Children.Add(_filesGroup);
            _scroll = ToolUI.PageScroll(stack);
            _scroll.Visibility = Visibility.Collapsed;

            _root.Children.Add(_loading);
            _root.Children.Add(_empty);
            _root.Children.Add(_scroll);

            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                var files = await Task.Run(_report.Read);
                if (_disposed) return;
                _files = files;
                _loading.IsActive = false;
                _loading.Visibility = Visibility.Collapsed;
                _filesGroup.Items.Clear();
                if (files.Length == 0)
                {
                    _empty.Visibility = Visibility.Visible;
                    Actions = null;
                    return;
                }
                _scroll.Visibility = Visibility.Visible;
                Actions = _headerActions;
                foreach (var file in files)
                {
                    var current = file;
                    var displayName = ReportFileDisplayName(_report.Kind, current.Name);
                    var card = new SettingsCard
                    {
                        Style = AppTheme.Style("SettingsNavigationCardStyle"),
                        Header = displayName,
                        IsClickEnabled = !current.IsProfile,
                    };
                    if (!current.IsProfile)
                        card.Click += (_, _) => _page.Push(new ReportFilePage(displayName, current));
                    _filesGroup.Items.Add(card);
                }
                if (!_report.Entry.IsRead) _onChanged();
            }
            catch (Exception error)
            {
                if (_disposed) return;
                _loading.IsActive = false;
                _loading.Visibility = Visibility.Collapsed;
                _page.ShowError(error.Message);
                _page.PopIfCurrent(this);
            }
        }

        public override void Dispose() => _disposed = true;
    }

    private sealed class ReportFilePage : ToolSubView
    {
        private readonly UIElement _view;
        public override UIElement View => _view;

        public ReportFilePage(string title, ReportFile file) : base(title)
        {
            var text = Encoding.UTF8.GetString(file.Content);
            if (text.Length == 0)
            {
                _view = new Grid
                {
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "Empty",
                            Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                        },
                    },
                };
                return;
            }

            var root = ToolUI.PageStack();
            if (file.Name.Equals("metadata.json", StringComparison.OrdinalIgnoreCase) && TryBuildMetadata(text) is { } group)
            {
                root.Children.Add(group);
            }
            else
            {
                root.Children.Add(new Border
                {
                    Style = AppTheme.Style("SettingsGroupBorderStyle"),
                    Padding = new Thickness(16, 12, 16, 12),
                    Child = new TextBlock
                    {
                        Text = text,
                        FlowDirection = FlowDirection.LeftToRight,
                        FontFamily = new FontFamily("Cascadia Mono, Consolas"),
                        FontSize = 13,
                        TextWrapping = TextWrapping.Wrap,
                        IsTextSelectionEnabled = true,
                    },
                });
            }

            _view = ToolUI.PageScroll(root);
        }

        private static SettingsGroup? TryBuildMetadata(string json)
        {
            try
            {
                using var document = JsonDocument.Parse(json);
                if (document.RootElement.ValueKind != JsonValueKind.Object) return null;
                var group = new SettingsGroup();
                foreach (var property in document.RootElement.EnumerateObject())
                {
                    var value = property.Value.ValueKind == JsonValueKind.Null ? "" : property.Value.ToString();
                    if (value.Length == 0) continue;
                    group.Items.Add(ToolUI.KeyValueCard(property.Name, value));
                }
                return group.Items.Count > 0 ? group : null;
            }
            catch (JsonException) { return null; }
        }
    }

    private async Task ExportReportAsync(Report report, ReportFile[] files)
    {
        var hasConfig = files.Any(file => file.Name.Equals("configuration.json", StringComparison.OrdinalIgnoreCase));
        var hasLog = report.Kind != Libbox.ReportCrash && files.Any(file => file.Name.Equals("go.log", StringComparison.OrdinalIgnoreCase));

        var includeLog = ToolUI.CreateToggle("With log");
        includeLog.IsOn = report.Kind == Libbox.ReportOOM;
        var includeConfig = ToolUI.CreateToggle("With configuration");
        includeConfig.IsOn = false;
        var encryptToggle = ToolUI.CreateToggle("Encrypt with age for Project S");
        encryptToggle.IsOn = false;

        var options = new StackPanel { Spacing = 14, MinWidth = 360 };
        if (hasLog || hasConfig)
        {
            var contentGroup = new SettingsGroup();
            if (hasLog) contentGroup.Items.Add(ToolUI.ControlCard("With log", includeLog));
            if (hasConfig) contentGroup.Items.Add(ToolUI.ControlCard("With configuration", includeConfig));
            options.Children.Add(new StackPanel
            {
                Children =
                {
                    contentGroup,
                    ToolUI.SectionFooter(hasLog
                        ? "Logs and configuration files may contain private content and should not be made public."
                        : "Configuration files may contain private content and should not be made public."),
                },
            });
        }

        var encryptGroup = new SettingsGroup();
        encryptGroup.Items.Add(ToolUI.ControlCard("Encrypt with age for Project S", encryptToggle));
        var ageLink = new Hyperlink { NavigateUri = new Uri("https://github.com/filosottile/age") };
        ageLink.Inlines.Add(new Run { Text = "age" });
        var ageNote = new TextBlock
        {
            Style = AppTheme.Style("SettingsSectionFooterTextStyle"),
        };
        ageNote.Inlines.Add(ageLink);
        ageNote.Inlines.Add(new Run
        {
            Text = " is a modern and secure asymmetric encryption tool. When enabled, the zip file is encrypted with this project's public key so it can be posted publicly, e.g. in GitHub issues.",
        });
        options.Children.Add(new StackPanel { Children = { encryptGroup, ageNote } });

        var dialog = new ContentDialog
        {
            Title = "Share",
            Content = new ScrollViewer { Content = options, MaxHeight = 420 },
            PrimaryButtonText = "Save",
            SecondaryButtonText = "Share",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
        };
        var action = await ShowSessionDialogAsync(dialog);
        if (action == ContentDialogResult.None) return;

        var encrypted = encryptToggle.IsOn;
        var withConfig = hasConfig && includeConfig.IsOn;
        var withLog = hasLog ? includeLog.IsOn : true;
        var name = $"sing-box-{report.Entry.Name}.zip" + (encrypted ? ".age" : "");
        if (action == ContentDialogResult.Secondary)
        {
            var path = TemporaryFile(name);
            try
            {
                await Task.Run(() => report.Export(path, withConfig, withLog, encrypted));
                await FileShareDialog.ShowAsync(_window, path);
            }
            finally { _ = RemoveDownloadAsync(path); }
            return;
        }
        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.Downloads,
            SuggestedFileName = name,
        };
        picker.FileTypeChoices.Add(encrypted ? "Encrypted archive" : "ZIP archive", new List<string> { encrypted ? ".age" : ".zip" });
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(_window));
        if (await picker.PickSaveFileAsync() is not { } target) return;
        var destination = target.Path;
        await Task.Run(() => report.Export(destination, withConfig, withLog, encrypted));
    }
}
