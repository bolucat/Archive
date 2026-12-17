using Microsoft.UI.Xaml.Controls;
using SFW.Services;
using SFW.Settings;
using SFW.Tools;

namespace SFW.Dashboard;

internal sealed partial class ServiceSetupView : UserControl
{
    private readonly RuntimeController _runtime;
    private readonly SettingsCard _action;

    public ServiceSetupView(RuntimeController runtime)
    {
        _runtime = runtime;
        _action = ToolUI.ActionCard("", onClick: Perform);
        var group = new SettingsGroup();
        group.Items.Add(_action);
        var stack = ToolUI.PageStack();
        stack.Children.Add(group);
        Content = ToolUI.PageScroll(stack);
    }

    public void Refresh()
    {
        switch (_runtime.Phase)
        {
            case ServicePhase.NotInstalled:
                _action.Header = "Install service";
                _action.Glyph = AppIcons.ShieldLock;
                break;
            case ServicePhase.NotRunning:
                _action.Header = "Start service";
                _action.Glyph = AppIcons.Play;
                break;
            case ServicePhase.OwnedByOtherUser:
                _action.Header = "Take over service";
                _action.Glyph = AppIcons.ArrowSwap;
                break;
        }
    }

    private async void Perform()
    {
        var phase = _runtime.Phase;
        if (phase == ServicePhase.OwnedByOtherUser)
        {
            var confirmed = false;
            await DialogQueue.ShowAlertAsync(new AlertState(
                Title: "Service in use by another user",
                Message: "The other user’s service will be stopped.",
                Actions:
                [
                    new AlertAction("Stop service and take over", AlertRole.Destructive, IsDefault: true, Perform: () => confirmed = true),
                    new AlertAction("Cancel", AlertRole.Cancel),
                ]), XamlRoot);
            if (!confirmed || _runtime.Phase != phase) return;
        }
        _action.IsEnabled = false;
        _action.IsBusy = true;
        try
        {
            if (phase == ServicePhase.OwnedByOtherUser) await _runtime.TakeOverAsync();
            else await _runtime.RepairAsync();
        }
        catch (Exception error)
        {
            var title = phase switch
            {
                ServicePhase.NotInstalled => "Couldn’t install service",
                ServicePhase.NotRunning => "Couldn’t start service",
                _ => "Couldn’t take over service",
            };
            await ErrorDialog.ShowAsync(XamlRoot, title, error);
        }
        finally
        {
            _action.IsBusy = false;
            _action.IsEnabled = true;
        }
    }
}
