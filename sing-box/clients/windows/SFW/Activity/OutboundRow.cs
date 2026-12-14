using System.ComponentModel;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using SagerNet;

namespace SFW.Activity;

internal sealed class OutboundRows
{
    internal readonly List<OutboundRow> Items;
    internal OutboundGroup Group { get; private set; }
    internal string Selected { get; private set; } = "";
    internal bool Dark { get; private set; }

    internal OutboundRows(int count)
    {
        Items = new(count);
        for (var i = 0; i < count; i++) Items.Add(new OutboundRow(this, i));
    }

    internal void Update(OutboundGroup group, string? pendingSelection, bool dark)
    {
        var previous = Group;
        var previousSelection = Selected;
        var previousDark = Dark;
        Group = group;
        Selected = pendingSelection ?? group.Selected;
        Dark = dark;
        foreach (var row in Items) row.Update(previous, previousSelection, previousDark);
    }
}

public sealed class OutboundRow : INotifyPropertyChanged
{
    private static readonly Dictionary<string, string> DisplayTypes = [];
    private static readonly PropertyChangedEventArgs AllChanged = new("");
    private static readonly PropertyChangedEventArgs DelayChanged = new(nameof(Delay));
    private static readonly PropertyChangedEventArgs BrushChanged = new(nameof(DelayBrush));
    private static readonly PropertyChangedEventArgs DescriptionChanged = new(nameof(Description));
    private static readonly PropertyChangedEventArgs CheckChanged = new(nameof(Check));
    private static readonly PropertyChangedEventArgs UnselectedChanged = new(nameof(Unselected));
    private static readonly PropertyChangedEventArgs SelectableChanged = new(nameof(SelectableVisibility));

    private static readonly SolidColorBrush GoodLight = new(ColorHelper.FromArgb(255, 61, 129, 104));
    private static readonly SolidColorBrush GoodDark = new(ColorHelper.FromArgb(255, 124, 184, 158));
    private static readonly SolidColorBrush MediumLight = new(ColorHelper.FromArgb(255, 168, 116, 47));
    private static readonly SolidColorBrush MediumDark = new(ColorHelper.FromArgb(255, 211, 164, 94));
    private static readonly SolidColorBrush BadLight = new(ColorHelper.FromArgb(255, 194, 94, 50));
    private static readonly SolidColorBrush BadDark = new(ColorHelper.FromArgb(255, 219, 138, 98));
    private static readonly SolidColorBrush NeutralLight = new(ColorHelper.FromArgb(38, 0, 0, 0));
    private static readonly SolidColorBrush NeutralDark = new(ColorHelper.FromArgb(38, 255, 255, 255));

    private readonly OutboundRows _rows;
    private readonly int _index;

    internal OutboundRow(OutboundRows rows, int index)
    {
        _rows = rows;
        _index = index;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private ref readonly OutboundGroupItem Item => ref _rows.Group.Items[_index];
    public string Tag => Item.Tag;
    public string Type => DisplayType(Item.Type);
    public bool Selected => Tag == _rows.Selected;
    public Visibility Check => Selected ? Visibility.Visible : Visibility.Collapsed;
    public Visibility Unselected => Selected ? Visibility.Collapsed : Visibility.Visible;
    public Visibility SelectableVisibility => _rows.Group.Selectable && !Selected ? Visibility.Visible : Visibility.Collapsed;
    public string Delay => Item.URLTestDelay > 0 ? $"{Item.URLTestDelay}ms" : "";
    public string Description => Item.URLTestDelay > 0 ? $"{Tag} ({Item.URLTestDelay}ms)" : Tag;
    public Brush DelayBrush => BrushFor(Item.URLTestDelay, _rows.Dark);

    internal static string DisplayType(string type)
    {
        if (!DisplayTypes.TryGetValue(type, out var name)) DisplayTypes.Add(type, name = Libbox.ProxyDisplayType(type));
        return name;
    }

    private static Brush BrushFor(int delay, bool dark) => delay switch
    {
        <= 0 => dark ? NeutralDark : NeutralLight,
        < 800 => dark ? GoodDark : GoodLight,
        < 1500 => dark ? MediumDark : MediumLight,
        _ => dark ? BadDark : BadLight,
    };

    internal void Update(in OutboundGroup previous, string previousSelection, bool previousDark)
    {
        if (PropertyChanged is not { } changed) return;
        ref readonly var old = ref previous.Items[_index];
        if (old.Tag != Tag || old.Type != Item.Type)
        {
            changed(this, AllChanged);
            return;
        }
        var selectedChanged = (old.Tag == previousSelection) != Selected;
        if (selectedChanged)
        {
            changed(this, CheckChanged);
            changed(this, UnselectedChanged);
        }
        if (selectedChanged || previous.Selectable != _rows.Group.Selectable) changed(this, SelectableChanged);
        if (old.URLTestDelay != Item.URLTestDelay)
        {
            changed(this, DelayChanged);
            changed(this, DescriptionChanged);
        }
        if (previousDark != _rows.Dark || old.URLTestDelay != Item.URLTestDelay && BrushFor(old.URLTestDelay, previousDark) != DelayBrush)
            changed(this, BrushChanged);
    }
}
