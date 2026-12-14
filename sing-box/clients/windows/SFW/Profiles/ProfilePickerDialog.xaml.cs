using System.Collections.ObjectModel;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Windows.ApplicationModel.DataTransfer;

namespace SFW.Profiles;

public sealed record ProfilePickerRow(Profile Profile, bool IsSelected, bool IsUpdating, bool IsEditing, string LastUpdated)
{
    public bool ShowCheckmark => !IsEditing && IsSelected;
    public bool ShowUpdating => !IsEditing && IsUpdating;
    public bool ShowMenuButton => !IsEditing && !IsUpdating;
}

public sealed partial class ProfilePickerDialog : ContentDialog
{
    private readonly ProfileStore _store;
    private readonly ProfileController _controller;
    private readonly ObservableCollection<ProfilePickerRow> _rows = [];
    private readonly DispatcherQueueTimer _clock;
    private bool _editing;
    private bool _dragging;

    internal ProfilePickerDialog(ProfileStore store, ProfileController controller)
    {
        _store = store;
        _controller = controller;
        InitializeComponent();
        Entries.ItemsSource = _rows;
        PreviewKeyDown += (_, args) =>
        {
            if (!_editing || args.Key != Windows.System.VirtualKey.Escape) return;
            args.Handled = true;
            SetEditing(false);
        };

        DialogQueue.TrackRootSize(this, size =>
        {
            RootGrid.Width = Math.Clamp(size.Width - 96, 280, 460);
            Entries.MaxHeight = Math.Clamp(size.Height - 240, 180, 440);
        });

        _clock = DispatcherQueue.CreateTimer();
        _clock.Interval = TimeSpan.FromMinutes(1);
        _clock.Tick += (_, _) => Render();

        Loaded += (_, _) =>
        {
            _store.Changed += Render;
            _store.UpdatingChanged += Render;
            _clock.Start();
            Render();
        };
        Unloaded += (_, _) =>
        {
            _clock.Stop();
            _store.Changed -= Render;
            _store.UpdatingChanged -= Render;
        };
    }

    private void Render()
    {
        if (_dragging) return;
        if (_editing && _store.Items.Count == 0)
        {
            _editing = false;
            ApplyMode();
        }
        var selectedId = _store.Selected?.Id;
        for (var i = 0; i < _store.Items.Count; i++)
        {
            var profile = _store.Items[i];
            var row = new ProfilePickerRow(profile, profile.Id == selectedId, _store.IsUpdating(profile.Id), _editing, profile.LastUpdatedText);
            if (i >= _rows.Count) _rows.Add(row);
            else if (_rows[i] != row) _rows[i] = row;
        }
        while (_rows.Count > _store.Items.Count) _rows.RemoveAt(_rows.Count - 1);

        var hasItems = _rows.Count > 0;
        Entries.Visibility = hasItems ? Visibility.Visible : Visibility.Collapsed;
        EmptyText.Visibility = hasItems ? Visibility.Collapsed : Visibility.Visible;
        EditButton.Visibility = hasItems && !_editing ? Visibility.Visible : Visibility.Collapsed;
        CancelButton.Visibility = _editing ? Visibility.Collapsed : Visibility.Visible;
        DoneButton.Visibility = _editing ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SetEditing(bool editing)
    {
        if (_editing == editing) return;
        _editing = editing;
        ApplyMode();
        Render();
    }

    private void ApplyMode()
    {
        Entries.IsItemClickEnabled = !_editing;
        Entries.CanDragItems = _editing;
        Entries.CanReorderItems = _editing;
        Entries.AllowDrop = _editing;
    }

    private async void OnItemClick(object sender, ItemClickEventArgs args)
    {
        if (_editing || args.ClickedItem is not ProfilePickerRow row || row.IsUpdating) return;
        try
        {
            _store.Select(row.Profile.Id);
            DialogQueue.Close(this);
        }
        catch (Exception error)
        {
            Render();
            await ErrorDialog.ShowAsync(XamlRoot, "Couldn’t select profile", error);
        }
    }

    private void OnEditClick(object sender, RoutedEventArgs args) => SetEditing(true);

    private void OnDoneClick(object sender, RoutedEventArgs args) => SetEditing(false);

    private void OnCancelClick(object sender, RoutedEventArgs args) => DialogQueue.Close(this);

    private void OnDragItemsStarting(object sender, DragItemsStartingEventArgs args) => _dragging = true;

    private async void OnDragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
    {
        _dragging = false;
        try
        {
            if (args.DropResult == DataPackageOperation.Move)
                _store.Reorder(_rows.Select(r => r.Profile).ToList());
        }
        catch (Exception error)
        {
            await ErrorDialog.ShowAsync(XamlRoot, "Couldn’t reorder profiles", error);
        }
        Render();
    }

    private void OnMoreClick(object sender, RoutedEventArgs args)
    {
        var button = (Button)sender;
        var row = (ProfilePickerRow)button.DataContext;
        BuildRowMenu(row.Profile).ShowAt(button);
    }

    private void OnRowContextRequested(UIElement sender, ContextRequestedEventArgs args)
    {
        if (_editing || sender is not FrameworkElement element || element.DataContext is not ProfilePickerRow row || row.IsUpdating) return;
        args.Handled = true;
        var flyout = BuildRowMenu(row.Profile);
        if (args.TryGetPosition(element, out var point))
            flyout.ShowAt(element, new FlyoutShowOptions { Position = point });
        else
            flyout.ShowAt(element);
    }

    private async void OnDeleteClick(object sender, RoutedEventArgs args)
    {
        var row = (ProfilePickerRow)((Button)sender).DataContext;
        await _controller.DeleteAsync(row.Profile);
    }

    private MenuFlyout BuildRowMenu(Profile profile)
    {
        var flyout = new MenuFlyout();

        var edit = new MenuFlyoutItem { Text = "Edit", Icon = AppIcons.Create(AppIcons.Edit) };
        edit.Click += async (_, _) => await _controller.EditAsync(profile);
        flyout.Items.Add(edit);

        if (profile.CanRefresh)
        {
            var update = new MenuFlyoutItem { Text = "Update", Icon = AppIcons.Create(AppIcons.ArrowClockwise) };
            update.Click += async (_, _) => await _controller.UpdateAsync(profile);
            flyout.Items.Add(update);
        }

        var share = new MenuFlyoutSubItem { Text = "Share", Icon = AppIcons.Create(AppIcons.Share) };
        _controller.PopulateShareItems(share.Items, profile);
        flyout.Items.Add(share);

        return flyout;
    }
}
