using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SagerNet;
using SFW.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace SFW.Profiles;

internal sealed class ProfileController
{
    private readonly ProfileStore _store;
    private readonly Window _window;
    private readonly Dictionary<string, ProfileEditor> _editors = [];

    internal bool HasEditors => _editors.Count > 0;
    internal event Action? EditorClosed;

    internal ProfileController(ProfileStore store, Window window)
    {
        _store = store;
        _window = window;

        if (_window.Content is FrameworkElement root)
        {
            var themeToken = root.RegisterPropertyChangedCallback(FrameworkElement.RequestedThemeProperty, (_, _) => SyncEditorThemes());
            _window.Closed += (_, _) => root.UnregisterPropertyChangedCallback(FrameworkElement.RequestedThemeProperty, themeToken);
        }
    }

    internal Task ShowPickerAsync() => RunAsync(async () =>
    {
        var dialog = new ProfilePickerDialog(_store, this)
        {
            XamlRoot = _window.Content.XamlRoot,
        };
        await DialogQueue.ShowAsync(dialog);
    }, "Couldn’t open profiles");

    internal MenuFlyout CreateAddMenu()
    {
        var flyout = new MenuFlyout();
        AddItem(flyout.Items, "Import from file", AppIcons.FolderOpen, "Couldn’t import profile", PickImportAsync);
        AddItem(flyout.Items, "Create manually", AppIcons.Edit, "Couldn’t create profile", NewAsync);
        return flyout;
    }

    internal MenuFlyout CreateShareMenu(Profile profile)
    {
        var flyout = new MenuFlyout();
        PopulateShareItems(flyout.Items, profile);
        return flyout;
    }

    internal void PopulateShareItems(IList<MenuFlyoutItemBase> items, Profile profile)
    {
        AddItem(items, "Save file", AppIcons.Save, "Couldn’t save profile", () => ExportAsync(profile, binary: true));
        AddItem(items, "Share file", AppIcons.Share, "Couldn’t share profile", () => ShareAsync(profile, binary: true));
        AddItem(items, "Save JSON", AppIcons.Save, "Couldn’t save configuration", () => ExportAsync(profile, binary: false));
        AddItem(items, "Share JSON", AppIcons.Share, "Couldn’t share configuration", () => ShareAsync(profile, binary: false));
        if (profile.CanRefresh)
        {
            var link = Libbox.GenerateRemoteProfileImportLink(profile.Name, profile.RemoteUrl!);
            AddItem(items, "URL as QR code", AppIcons.QrCode, "Couldn’t show QR code", () => ProfileShare.ShowLinkAsync(_window.Content.XamlRoot, link));
        }
        AddItem(items, "QRS code", AppIcons.QrCode, "Couldn’t show QRS code", async () =>
            await ProfileShare.ShowFileAsync(_window.Content.XamlRoot, FileName(profile) + ".bpf", await EncodeAsync(profile)));
    }

    internal Task NewAsync() => RunAsync(
        () => ShowFormAsync(new Profile(Guid.NewGuid().ToString(), "")),
        "Couldn’t create profile");

    internal Task EditAsync(Profile profile) => RunAsync(
        () => ShowFormAsync(profile, editing: true),
        "Couldn’t edit profile");

    internal Task UpdateAsync(Profile profile) => RunAsync(
        () => _store.SaveAsync(profile, refresh: true),
        "Couldn’t update profile");

    internal Task DeleteAsync(Profile profile) => RunAsync(async () =>
    {
        if (_editors.TryGetValue(profile.Id, out var editor) && !await editor.TryCloseAsync()) return;
        await _store.DeleteAsync(profile);
    }, "Couldn’t delete profile");

    internal Task PickImportAsync() => RunAsync(async () =>
    {
        var picker = new FileOpenPicker { SuggestedStartLocation = PickerLocationId.Downloads };
        picker.FileTypeFilter.Add(".json");
        picker.FileTypeFilter.Add(".bpf");
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(_window));
        if (await picker.PickSingleFileAsync() is { } file) await ImportSourceAsync(file.Path);
    }, "Couldn’t import profile");

    internal Task ImportAsync(string pathOrLink) => RunAsync(
        () => ImportSourceAsync(pathOrLink),
        "Couldn’t import profile");

    internal async Task OpenEditorAsync(Profile profile)
    {
        var current = _store.Items.FirstOrDefault(p => p.Id == profile.Id);
        if (current is null) return;
        if (!_editors.TryGetValue(current.Id, out var editor))
        {
            var content = await _store.ReadAsync(current);
            if (!_editors.TryGetValue(current.Id, out editor))
            {
                current = _store.Items.FirstOrDefault(p => p.Id == current.Id);
                if (current is null) return;
                editor = new ProfileEditor(_store, current, content);
                if (_window.Content is FrameworkElement root) editor.ApplyTheme(root.RequestedTheme);
                _editors.Add(current.Id, editor);
                editor.Closed += (_, _) =>
                {
                    _editors.Remove(current.Id);
                    EditorClosed?.Invoke();
                };
            }
        }
        editor.ShowEditor();
    }

    internal async Task<bool> CloseEditorsAsync()
    {
        foreach (var editor in _editors.Values.ToArray())
            if (!await editor.TryCloseAsync()) return false;
        return true;
    }

    private void SyncEditorThemes()
    {
        if (_window.Content is not FrameworkElement root) return;
        foreach (var editor in _editors.Values) editor.ApplyTheme(root.RequestedTheme);
    }

    private async Task RunAsync(Func<Task> action, string errorTitle)
    {
        try
        {
            await action();
        }
        catch (Exception error)
        {
            await ErrorDialog.ShowAsync(_window.Content.XamlRoot, errorTitle, error);
        }
    }

    private void AddItem(IList<MenuFlyoutItemBase> target, string label, string glyph, string errorTitle, Func<Task> action)
    {
        var item = new MenuFlyoutItem
        {
            Text = label,
            Icon = AppIcons.Create(glyph),
        };
        item.Click += async (_, _) => await RunAsync(action, errorTitle);
        target.Add(item);
    }

    private async Task ShowFormAsync(
        Profile profile,
        string? filePath = null,
        bool editing = false,
        bool isImport = false)
    {
        var dialog = new ProfileDialog(
            _store,
            _window,
            profile,
            filePath: filePath,
            editing: editing,
            isImport: isImport,
            openContent: editing ? OpenEditorAsync : null)
        {
            XamlRoot = _window.Content.XamlRoot,
        };
        await DialogQueue.ShowAsync(dialog);
    }

    private async Task ImportSourceAsync(string source)
    {
        var id = Guid.NewGuid().ToString();
        if (Path.IsPathFullyQualified(source))
        {
            var name = Path.GetFileNameWithoutExtension(source);
            switch (Path.GetExtension(source).ToLowerInvariant())
            {
                case ".bpf":
                    var bytes = await File.ReadAllBytesAsync(source);
                    var (profile, config) = await Task.Run(() => Profile.Decode(bytes, name));
                    var confirm = new ContentDialog
                    {
                        XamlRoot = _window.Content.XamlRoot,
                        Title = $"Import “{profile.Name}”?",
                        PrimaryButtonText = "Import",
                        CloseButtonText = "Cancel",
                        DefaultButton = ContentDialogButton.Primary,
                    };
                    if (await DialogQueue.ShowAsync(confirm) == ContentDialogResult.Primary)
                    {
                        await _store.SaveAsync(profile, config);
                    }
                    break;
                case ".json":
                    await ShowFormAsync(new Profile(id, name), filePath: source, isImport: true);
                    break;
                default:
                    throw new InvalidDataException("Choose a JSON or BPF file.");
            }
        }
        else if (Uri.TryCreate(source, UriKind.Absolute, out var uri) && uri.Scheme == "sing-box" && uri.Host == "import-remote-profile")
        {
            using var link = Libbox.ParseRemoteProfileImportLink(source)!;
            if (!Uri.TryCreate(link.URL, UriKind.Absolute, out var remoteUri) ||
                remoteUri.Scheme is not ("https" or "http") || remoteUri.Host.Length == 0)
                throw new InvalidDataException("This profile link is invalid.");
            var name = string.IsNullOrWhiteSpace(link.Name) ? remoteUri.Host : link.Name;
            var confirm = new ContentDialog
            {
                XamlRoot = _window.Content.XamlRoot,
                Title = $"Import “{name}”?",
                Content = $"The configuration will be downloaded from {remoteUri.Authority}.",
                PrimaryButtonText = "Continue",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
            };
            if (await DialogQueue.ShowAsync(confirm) == ContentDialogResult.Primary)
            {
                await ShowFormAsync(new Profile(id, name, link.URL, true), isImport: true);
            }
        }
        else
        {
            throw new InvalidDataException("This profile link is invalid.");
        }
    }

    private static string FileName(Profile profile)
    {
        var name = string.Concat(profile.Name.Split(Path.GetInvalidFileNameChars())).Trim().TrimEnd('.');
        return name.Length > 0 ? name : "profile";
    }

    private async Task ShareAsync(Profile profile, bool binary)
    {
        var file = FileName(profile) + (binary ? ".bpf" : ".json");
        var content = binary ? await EncodeAsync(profile) : System.Text.Encoding.UTF8.GetBytes(await _store.ReadAsync(profile));
        await FileShareDialog.ShowAsync(_window, file, content);
    }

    private async Task<byte[]> EncodeAsync(Profile profile)
    {
        var config = await _store.ReadAsync(profile);
        return await Task.Run(() => profile.Encode(config));
    }

    private async Task ExportAsync(Profile profile, bool binary)
    {
        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.Downloads,
            SuggestedFileName = FileName(profile),
        };
        picker.FileTypeChoices.Add(binary ? "sing-box profile" : "JSON configuration", new List<string> { binary ? ".bpf" : ".json" });
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(_window));
        if (await picker.PickSaveFileAsync() is not { } file) return;
        if (binary) await File.WriteAllBytesAsync(file.Path, await EncodeAsync(profile));
        else await File.WriteAllTextAsync(file.Path, await _store.ReadAsync(profile));
    }
}
