using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using SagerNet;
using SFW.Services;

namespace SFW.Settings;

internal sealed partial class ReportSettingsView : UserControl
{
    private static readonly SemaphoreSlim Saving = new(1, 1);
    private static readonly int[] DefaultLimits = [50, 100, 200, 300, 500, 750, 1024];
    private readonly RuntimeController _runtime;
    private readonly bool _memory;
    private readonly ToggleSwitch _enabled;
    private readonly ComboBox _limit = new()
    {
        MinWidth = 112,
        Style = AppTheme.Style("SettingsComboBoxStyle"),
    };
    private readonly ToggleSwitch _close;
    private readonly SettingsCard _limitCard;
    private readonly SettingsCard _closeCard;
    private List<int> _limits = [.. DefaultLimits];
    private bool _updating;
    private ReportSettings _settings;

    internal ReportSettingsView(int kind, RuntimeController runtime)
    {
        _runtime = runtime;
        _memory = kind == Libbox.ReportOOM;
        _enabled = CreateToggle(_memory ? "Enable memory limit" : "Enable power report");
        _close = CreateToggle("Kill connections");
        AutomationProperties.SetName(_limit, "Memory limit");
        PopulateLimits(_limits);

        var group = new SettingsGroup();
        group.Items.Add(new SettingsCard
        {
            Header = _memory ? "Enable memory limit" : "Enable power report",
            Description = _memory
                ? "Provide a soft memory limit for the service. The service will try to stay within this memory limit."
                : "A report is saved for each service run.",
            Content = _enabled,
        });

        _limitCard = new SettingsCard
        {
            Header = "Memory limit",
            Content = _limit,
            Visibility = Visibility.Collapsed,
        };
        _closeCard = new SettingsCard
        {
            Header = "Kill connections",
            Description = "Kill all connections to free memory when the service memory exceeds the limit.",
            Content = _close,
            Visibility = Visibility.Collapsed,
        };
        if (_memory)
        {
            group.Items.Add(_limitCard);
            group.Items.Add(_closeCard);
        }

        Content = group;

        IsEnabled = false;
        Loaded += Load;
        Loaded += (_, _) => _runtime.LocalServiceChanged += ServiceChanged;
        Unloaded += (_, _) => _runtime.LocalServiceChanged -= ServiceChanged;
        _enabled.Toggled += (_, _) => Save();
        _limit.SelectionChanged += (_, _) => Save();
        _close.Toggled += (_, _) => Save();
    }

    private static ToggleSwitch CreateToggle(string automationName)
    {
        var toggle = new ToggleSwitch { Style = AppTheme.Style("SettingsToggleSwitchStyle") };
        AutomationProperties.SetName(toggle, automationName);
        return toggle;
    }

    private void PopulateLimits(IEnumerable<int> values)
    {
        _limit.Items.Clear();
        foreach (var value in values) _limit.Items.Add(Libbox.FormatMemoryBytes(value * 1048576L));
    }

    private void ServiceChanged()
    {
        IsEnabled = false;
        Load(this, new RoutedEventArgs());
    }

    private async void Load(object sender, RoutedEventArgs args)
    {
        if (!_runtime.LocalServiceAvailable) return;
        try
        {
            var settings = await Task.Run(() =>
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                return client.GetReportSettings();
            });
            if (!IsLoaded) return;
            _settings = settings;
            ShowSettings();
            IsEnabled = true;
        }
        catch (Exception error) { await ErrorDialog.ShowAsync(XamlRoot, "Error", error); }
    }

    private void ShowSettings()
    {
        _updating = true;
        _enabled.IsOn = _memory ? _settings.OomKillerEnabled : _settings.PowerReportEnabled;
        _close.IsOn = !_settings.OomKillerDisabled;
        var currentMb = (int)Math.Max(1, _settings.OomMemoryLimit / 1048576);
        if (!_limits.Contains(currentMb))
        {
            _limits = [.. DefaultLimits, currentMb];
            _limits.Sort();
            PopulateLimits(_limits);
        }
        _limit.SelectedIndex = Math.Max(0, _limits.IndexOf(currentMb));
        var detailsVisibility = _memory && _enabled.IsOn ? Visibility.Visible : Visibility.Collapsed;
        _limitCard.Visibility = detailsVisibility;
        _closeCard.Visibility = detailsVisibility;
        _updating = false;
    }

    private async void Save()
    {
        if (_updating || _limit.SelectedIndex < 0 || _limit.SelectedIndex >= _limits.Count) return;
        IsEnabled = false;
        var enabled = _enabled.IsOn;
        var limit = _limits[_limit.SelectedIndex];
        var close = _close.IsOn;
        ReportSettings Update(ReportSettings current) => _memory
            ? current with { OomKillerEnabled = enabled, OomMemoryLimit = limit * 1048576L, OomKillerDisabled = !close }
            : current with { PowerReportEnabled = enabled };
        await Saving.WaitAsync();
        try
        {
            var settings = await Task.Run(() =>
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                var next = Update(client.GetReportSettings());
                client.SetReportSettings(next);
                return next;
            });
            _settings = settings;
        }
        catch (Exception error) { await ErrorDialog.ShowAsync(XamlRoot, "Error", error); }
        finally
        {
            Saving.Release();
            ShowSettings();
            IsEnabled = true;
        }
    }
}
