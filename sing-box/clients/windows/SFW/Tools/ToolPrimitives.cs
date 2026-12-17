using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using SFW.Settings;
using Windows.ApplicationModel.DataTransfer;
using Ellipse = Microsoft.UI.Xaml.Shapes.Ellipse;

namespace SFW.Tools;

internal enum StatusTone
{
    Neutral,
    Good,
    Caution,
    Bad,
    Accent,
}

internal abstract class ToolSubView : IDisposable
{
    private PageBreadcrumb _breadcrumb;
    private FrameworkElement? _actions;

    protected ToolSubView(string title) => _breadcrumb = new(title);

    public string Title
    {
        get => _breadcrumb.Title;
        protected set => Breadcrumb = new(value);
    }

    public PageBreadcrumb Breadcrumb
    {
        get => _breadcrumb;
        protected set
        {
            if (_breadcrumb == value) return;
            _breadcrumb = value;
            HeaderChanged?.Invoke();
        }
    }

    public FrameworkElement? Actions
    {
        get => _actions;
        protected set
        {
            if (ReferenceEquals(_actions, value)) return;
            _actions = value;
            HeaderChanged?.Invoke();
        }
    }

    public abstract UIElement View { get; }
    public event Action? HeaderChanged;

    public virtual void OnNavigatedTo() { }
    public virtual void OnNavigatedFrom() { }
    public virtual void Dispose() { }
}

internal static class ToolUI
{
    internal static Brush Brush(string key) =>
        (Brush)Application.Current.Resources[key];

    internal static Brush ToneBrush(StatusTone tone) => Brush(tone switch
    {
        StatusTone.Good => "SystemFillColorSuccessBrush",
        StatusTone.Caution => "SystemFillColorCautionBrush",
        StatusTone.Bad => "SystemFillColorCriticalBrush",
        StatusTone.Accent => "AccentFillColorDefaultBrush",
        _ => "ControlStrongFillColorDefaultBrush",
    });

    internal static ScrollViewer PageScroll(FrameworkElement content) => new()
    {
        Content = content,
    };

    internal static StackPanel PageStack() => new()
    {
        Style = AppTheme.Style("SettingsPageContentStyle"),
    };

    internal static TextBlock SectionHeading(string title, bool first = false)
    {
        var heading = new TextBlock
        {
            Text = title,
            Style = AppTheme.Style("SettingsSectionHeaderTextStyle"),
        };
        if (first) heading.Margin = new Thickness(1, 0, 0, 6);
        return heading;
    }

    internal static TextBlock SectionFooter(string text) => new()
    {
        Text = text,
        Style = AppTheme.Style("SettingsSectionFooterTextStyle"),
    };

    internal static TextBlock ValueText(string value = "") => new()
    {
        Text = value,
        Style = AppTheme.Style("SettingsValueTextStyle"),
    };

    internal static Ellipse StatusDot(StatusTone tone, double size = 8) => new()
    {
        Width = size,
        Height = size,
        Fill = ToneBrush(tone),
        VerticalAlignment = VerticalAlignment.Center,
    };

    internal static Border BadgePill(string text, StatusTone tone)
    {
        var background = tone switch
        {
            StatusTone.Neutral => Brush("ControlFillColorSecondaryBrush"),
            _ => ToneBrush(tone),
        };
        var foreground = tone switch
        {
            StatusTone.Neutral => Brush("TextFillColorSecondaryBrush"),
            _ => new SolidColorBrush(Colors.White),
        };
        return new Border
        {
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(6, 1, 6, 2),
            Background = background,
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = text,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = foreground,
            },
        };
    }

    internal static ToggleSwitch CreateToggle(string? automationName = null)
    {
        var toggle = new ToggleSwitch { Style = AppTheme.Style("SettingsToggleSwitchStyle") };
        if (!string.IsNullOrEmpty(automationName))
            AutomationProperties.SetName(toggle, automationName);
        return toggle;
    }

    internal static Button HeaderIconButton(string glyph, string tooltip, Action? onClick = null, FlyoutBase? flyout = null, bool destructive = false)
    {
        var button = new Button
        {
            Width = 32,
            Height = 32,
            Padding = new Thickness(0),
            Content = AppIcons.Create(glyph, 16, destructive ? ToneBrush(StatusTone.Bad) : null),
            Flyout = flyout,
        };
        AutomationProperties.SetName(button, tooltip);
        ToolTipService.SetToolTip(button, tooltip);
        if (onClick != null) button.Click += (_, _) => onClick();
        return button;
    }

    internal static Button InlineIconButton(string glyph, string tooltip, Action? onClick = null, FlyoutBase? flyout = null, bool destructive = false)
    {
        var button = new Button
        {
            Style = AppTheme.Style("SettingsIconButtonStyle"),
            Content = AppIcons.Create(glyph, 14,
                destructive ? ToneBrush(StatusTone.Bad) : Brush("TextFillColorSecondaryBrush")),
            Flyout = flyout,
        };
        AutomationProperties.SetName(button, tooltip);
        ToolTipService.SetToolTip(button, tooltip);
        if (onClick != null) button.Click += (_, _) => onClick();
        return button;
    }

    internal static Button CopyButton(string value, string automationName)
    {
        var copyIcon = AppIcons.Create(AppIcons.Copy, 14, Brush("AccentTextFillColorPrimaryBrush"));
        var button = new Button
        {
            Style = AppTheme.Style("SettingsIconButtonStyle"),
            Content = copyIcon,
        };
        AutomationProperties.SetName(button, automationName);
        ToolTipService.SetToolTip(button, "Copy");
        var generation = 0;
        button.Click += async (_, _) =>
        {
            CopyText(value);
            var current = ++generation;
            copyIcon.Glyph = AppIcons.Checkmark;
            copyIcon.Foreground = Brush("TextFillColorSecondaryBrush");
            await Task.Delay(2000);
            if (current == generation)
            {
                copyIcon.Glyph = AppIcons.Copy;
                copyIcon.Foreground = Brush("AccentTextFillColorPrimaryBrush");
            }
        };
        return button;
    }

    internal static SettingsCard NavigationCard(string title, string? glyph = null, object? content = null, Action? onClick = null)
    {
        var card = new SettingsCard
        {
            Style = AppTheme.Style("SettingsNavigationCardStyle"),
            Header = title,
            Glyph = glyph,
            Content = content,
        };
        if (onClick != null) card.Click += (_, _) => onClick();
        return card;
    }

    internal static SettingsCard ActionCard(string title, string? glyph = null, bool destructive = false, Action? onClick = null)
    {
        var card = new SettingsCard
        {
            Style = AppTheme.Style(destructive ? "SettingsDestructiveCardStyle" : "SettingsActionCardStyle"),
            Header = title,
            Glyph = glyph,
        };
        if (onClick != null) card.Click += (_, _) => onClick();
        return card;
    }

    internal static SettingsCard ControlCard(string title, object content, string? description = null, string? glyph = null) => new()
    {
        Header = title,
        Description = description,
        Glyph = glyph,
        Content = content,
    };

    internal static SettingsCard EmptyCard(string text) => new()
    {
        HorizontalContentAlignment = HorizontalAlignment.Left,
        Content = new TextBlock
        {
            Text = text,
            Foreground = Brush("TextFillColorSecondaryBrush"),
            TextWrapping = TextWrapping.Wrap,
        },
    };

    internal static SettingsCard KeyValueCard(
        string label,
        string value,
        bool mono = false,
        Brush? valueBrush = null,
        UIElement? customValue = null,
        string? glyph = null)
    {
        if (customValue != null || glyph != null)
        {
            object content = customValue ?? CreateValueTextBlock(value, mono, valueBrush);
            return new SettingsCard
            {
                Header = label,
                Glyph = glyph,
                Content = content,
            };
        }
        var grid = new Grid
        {
            ColumnSpacing = 16,
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) },
            },
            Children =
            {
                new TextBlock
                {
                    Text = label,
                    TextWrapping = TextWrapping.Wrap,
                    VerticalAlignment = VerticalAlignment.Center,
                },
            },
        };
        var valueBlock = CreateValueTextBlock(value, mono, valueBrush);
        Grid.SetColumn(valueBlock, 1);
        grid.Children.Add(valueBlock);
        return new SettingsCard
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Content = grid,
        };
    }

    private static TextBlock CreateValueTextBlock(string value, bool mono, Brush? valueBrush)
    {
        var block = new TextBlock
        {
            Text = value,
            Foreground = valueBrush ?? Brush("TextFillColorSecondaryBrush"),
            TextAlignment = TextAlignment.Right,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            IsTextSelectionEnabled = true,
        };
        if (mono) block.FontFamily = new FontFamily("Cascadia Mono, Consolas");
        return block;
    }

    internal static void CopyText(string text)
    {
        try
        {
            var data = new DataPackage();
            data.SetText(text);
            Clipboard.SetContent(data);
            Clipboard.Flush();
        }
        catch (Exception error)
        {
            System.Diagnostics.Trace.TraceWarning(error.Message);
        }
    }

    internal static string FormatRelativeTime(long unixSeconds)
    {
        if (unixSeconds <= 0) return "";
        var target = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
        var delta = DateTimeOffset.Now - target;
        var future = delta < TimeSpan.Zero;
        var span = future ? -delta : delta;
        string unit;
        if (span.TotalSeconds < 60) return future ? "in a moment" : "just now";
        if (span.TotalMinutes < 60) unit = $"{(int)span.TotalMinutes}m";
        else if (span.TotalHours < 24) unit = $"{(int)span.TotalHours}h";
        else if (span.TotalDays < 30) unit = $"{(int)span.TotalDays}d";
        else if (span.TotalDays < 365) unit = $"{(int)(span.TotalDays / 30)}mo";
        else unit = $"{(int)(span.TotalDays / 365)}y";
        return future ? $"in {unit}" : $"{unit} ago";
    }
}
