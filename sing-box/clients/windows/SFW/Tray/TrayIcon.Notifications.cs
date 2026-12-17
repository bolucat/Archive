using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SagerNet;
using Windows.UI.Notifications;
using Notification = SagerNet.Notification;

namespace SFW.Tray;

internal sealed partial class TrayIcon
{
    private const string AppId = "io.nekohasekai.sfw";
    private ToastNotifier? _notifier;

    private static string Tag(string identifier) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identifier)), 0, 8);

    public void Notify(string title, string body) =>
        ShowNotification(new Notification("", "", 0, title, "", body, ""), false);

    public void Notify(Notification notification) => ShowNotification(notification, true);

    private void ShowNotification(Notification notification, bool service)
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
        _notifier.Show(toast);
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
    }
}
