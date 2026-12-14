using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SagerNet;
using Windows.UI.Notifications;

namespace SFW.Services;

internal sealed partial class TrayIcon
{
    private const string AppId = "io.nekohasekai.sfw";
    private ToastNotifier? _notifier;
    private ServiceNotification? _balloon;

    private static string Tag(string identifier) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identifier)), 0, 8);

    public void Notify(string title, string body) =>
        ShowNotification(new ServiceNotification("", "", 0, title, "", body, ""), false);

    public void Notify(ServiceNotification notification) => ShowNotification(notification, true);

    private void ShowNotification(ServiceNotification notification, bool service)
    {
        try
        {
            _notifier ??= ToastNotificationManager.CreateToastNotifier(AppId);
            var subtitle = notification.Subtitle.Length > 0;
            var xml = ToastNotificationManager.GetTemplateContent(subtitle ? ToastTemplateType.ToastText04 : ToastTemplateType.ToastText02);
            var lines = xml.GetElementsByTagName("text");
            lines[0].AppendChild(xml.CreateTextNode(notification.Title));
            if (subtitle) lines[1].AppendChild(xml.CreateTextNode(notification.Subtitle));
            lines[subtitle ? 2 : 1].AppendChild(xml.CreateTextNode(notification.Body));
            var toast = new ToastNotification(xml);
            if (service)
            {
                toast.Tag = Tag(notification.Identifier);
                toast.Group = notification.TypeID.ToString(CultureInfo.InvariantCulture);
            }
            toast.Activated += (_, _) => _queue.TryEnqueue(() =>
            {
                if (_self.IsAllocated) NotificationOpened?.Invoke(notification.OpenURL);
            });
            toast.Failed += (_, _) => _queue.TryEnqueue(() => ShowBalloon(notification));
            _notifier.Show(toast);
        }
        catch (Exception)
        {
            ShowBalloon(notification);
        }
    }

    public void CancelNotification(string identifier, int typeId)
    {
        if (_notifier != null)
        {
            try
            {
                ToastNotificationManager.History.Remove(Tag(identifier), typeId.ToString(CultureInfo.InvariantCulture), AppId);
            }
            catch (Exception) { }
        }
        if (_balloon is { } message && message.Identifier == identifier && message.TypeID == typeId)
        {
            _balloon = null;
            HideBalloon();
        }
    }
}
