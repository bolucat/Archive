using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace SFW;

internal static class AppTheme
{
    public static void SetTitleBar(Window window, TitleBar bar)
    {
        window.ExtendsContentIntoTitleBar = true;
        window.SetTitleBar(bar);
        var caption = window.AppWindow.TitleBar;
        caption.PreferredHeightOption = TitleBarHeightOption.Standard;
        bar.Loaded += (_, _) =>
        {
            // WinUI 2.7 puts the physical caption inset directly into a DIP column.
            var layout = (FrameworkElement)VisualTreeHelper.GetChild(bar, 0);
            if (layout.FindName("RightPaddingColumn") is not ColumnDefinition padding) return;
            void UpdatePadding()
            {
                if (bar.XamlRoot is not { } root) return;
                var width = caption.RightInset / root.RasterizationScale;
                if (padding.Width.Value != width) padding.Width = new GridLength(width);
            }
            padding.RegisterPropertyChangedCallback(ColumnDefinition.WidthProperty, (_, _) => UpdatePadding());
            UpdatePadding();
        };
    }

    public static void ApplyCaptionButtonColors(AppWindowTitleBar titleBar, ElementTheme theme)
    {
        if (new AccessibilitySettings().HighContrast)
        {
            titleBar.ButtonBackgroundColor = null;
            titleBar.ButtonInactiveBackgroundColor = null;
            titleBar.ButtonForegroundColor = null;
            titleBar.ButtonHoverForegroundColor = null;
            titleBar.ButtonPressedForegroundColor = null;
            titleBar.ButtonHoverBackgroundColor = null;
            titleBar.ButtonPressedBackgroundColor = null;
            titleBar.ButtonInactiveForegroundColor = null;
            return;
        }

        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        titleBar.ButtonForegroundColor = ThemeColor("TextFillColorPrimaryBrush", theme);
        titleBar.ButtonHoverForegroundColor = ThemeColor("TextFillColorPrimaryBrush", theme);
        titleBar.ButtonPressedForegroundColor = ThemeColor("TextFillColorSecondaryBrush", theme);
        titleBar.ButtonHoverBackgroundColor = ThemeColor("SubtleFillColorSecondaryBrush", theme);
        titleBar.ButtonPressedBackgroundColor = ThemeColor("SubtleFillColorTertiaryBrush", theme);
        titleBar.ButtonInactiveForegroundColor = ThemeColor("TextFillColorDisabledBrush", theme);
    }

    public static Style? Style(string key) =>
        Application.Current?.Resources is { } resources && resources.TryGetValue(key, out var found) ? found as Style : null;

    private static Color ThemeColor(string key, ElementTheme theme)
    {
        if (Application.Current?.Resources is not { } resources)
        {
            return Colors.Transparent;
        }
        var brush = FindThemeBrush(resources, key, theme == ElementTheme.Light ? "Light" : "Dark") ??
                    (resources.TryGetValue(key, out var found) ? found as Brush : null);
        return brush is SolidColorBrush solid ? solid.Color : Colors.Transparent;
    }

    private static Brush? FindThemeBrush(ResourceDictionary dictionary, string key, string themeKey)
    {
        if (FindInThemeDictionary(dictionary, themeKey, key) is { } brush)
        {
            return brush;
        }
        if (FindInThemeDictionary(dictionary, "Default", key) is { } defaultBrush)
        {
            return defaultBrush;
        }
        for (var i = dictionary.MergedDictionaries.Count - 1; i >= 0; i--)
        {
            if (FindThemeBrush(dictionary.MergedDictionaries[i], key, themeKey) is { } merged)
            {
                return merged;
            }
        }
        return null;
    }

    private static Brush? FindInThemeDictionary(ResourceDictionary dictionary, string themeKey, string key) =>
        dictionary.ThemeDictionaries.TryGetValue(themeKey, out var themed) &&
        themed is ResourceDictionary themedDictionary &&
        themedDictionary.TryGetValue(key, out var found)
            ? found as Brush
            : null;
}
