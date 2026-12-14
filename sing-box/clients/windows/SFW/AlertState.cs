using System.Diagnostics;
using Windows.ApplicationModel.DataTransfer;

namespace SFW;

public enum AlertRole
{
    Cancel,
    Destructive,
}

public sealed record AlertAction(
    string Label,
    AlertRole? Role = null,
    bool IsDefault = false,
    Action? Perform = null);

public sealed record AlertState(
    string Title,
    string Message = "",
    List<AlertAction>? Actions = null)
{
    public List<AlertAction> ResolvedActions =>
        Actions ?? [new AlertAction("OK", AlertRole.Cancel, IsDefault: true)];

    public static AlertState Failure(string failure, Exception? error) =>
        Failure(failure, error?.Message ?? "");

    public static AlertState Failure(
        string failure,
        string errorMessage,
        string? closeLabel = null,
        Action? onClose = null)
    {
        var message = errorMessage.Trim();
        var actions = new List<AlertAction>
        {
            new(closeLabel ?? "OK", AlertRole.Cancel, IsDefault: true, Perform: onClose),
        };
        if (!string.IsNullOrEmpty(message))
        {
            var copiedText = string.Equals(failure, "Error", StringComparison.Ordinal)
                ? message
                : $"{failure}\n{message}";
            actions.Insert(0, new AlertAction("Copy", Perform: () =>
            {
                CopyToClipboard(copiedText);
                onClose?.Invoke();
            }));
        }
        return new AlertState(failure, message, actions);
    }

    internal static void CopyToClipboard(string text)
    {
        try
        {
            var package = new DataPackage();
            package.SetText(text);
            Clipboard.SetContent(package);
            Clipboard.Flush();
        }
        catch (Exception error)
        {
            Trace.TraceWarning(error.Message);
        }
    }
}
