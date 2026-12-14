using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SFW.Services;

namespace SFW.Activity;

public sealed partial class GroupsPage : UserControl
{
    private readonly RuntimeController _runtime;
    private readonly List<GroupCard> _cards = [];
    private GroupCard? _sticky;

    internal FrameworkElement? Actions => null;

    internal GroupsPage(RuntimeController runtime)
    {
        InitializeComponent();
        _runtime = runtime;
        Loaded += (_, _) => Refresh();
        runtime.GroupsUpdated += () =>
        {
            if (runtime.Groups.Length == 0)
            {
                _sticky = null;
                Cards.Children.Clear();
                _cards.Clear();
            }
            if (IsLoaded) Refresh();
        };
    }

    private void ScrollChanged(object? sender, ScrollViewerViewChangedEventArgs e) => UpdateStickyHeader();

    private void ScrollSizeChanged(object sender, SizeChangedEventArgs e) => UpdateStickyHeader();

    private void Refresh()
    {
        var index = 0;
        foreach (var group in _runtime.Groups)
        {
            var previous = index;
            while (previous < _cards.Count && _cards[previous].GroupTag != group.Tag) previous++;
            if (previous == _cards.Count)
            {
                var card = new GroupCard(_runtime);
                card.ExpandedChanged += UpdateStickyHeader;
                _cards.Insert(index, card);
                Cards.Children.Insert(index, card);
            }
            else if (previous != index)
            {
                var card = _cards[previous];
                _cards.RemoveAt(previous);
                Cards.Children.RemoveAt(previous);
                _cards.Insert(index, card);
                Cards.Children.Insert(index, card);
            }
            _cards[index++].Update(group);
        }
        while (_cards.Count > index)
        {
            _cards.RemoveAt(_cards.Count - 1);
            Cards.Children.RemoveAt(_cards.Count);
        }
        Empty.Visibility = index == 0 ? Visibility.Visible : Visibility.Collapsed;
        UpdateStickyHeader();
    }

    private void UpdateStickyHeader()
    {
        if (!IsLoaded) return;
        var scrollY = Scroller.VerticalOffset;
        var index = 0;
        while (index < _cards.Count && _cards[index].ActualOffset.Y < scrollY) index++;
        var current = index > 0 && _cards[index - 1].IsExpanded ? _cards[index - 1] : null;
        if (_sticky != current)
        {
            _sticky?.SetHeaderOffset(0);
            _sticky = current;
        }
        if (current != null) current.SetHeaderOffset(scrollY - current.ActualOffset.Y);
    }
}
