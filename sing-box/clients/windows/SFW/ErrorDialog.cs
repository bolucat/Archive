using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;

namespace SFW;

internal static class ErrorDialog
{
    private static readonly HashSet<(XamlRoot Root, string Title, string Message)> Pending = [];

    internal static Task ShowAsync(XamlRoot? root, string title, Exception error) => ShowAsync(root, title, error.Message);

    internal static async Task ShowAsync(XamlRoot? root, string title, string message)
    {
        if (root is null || root.Content is not FrameworkElement { IsLoaded: true }) return;
        if (!Pending.Add((root, title, message))) return;
        try
        {
            await DialogQueue.ShowAlertAsync(AlertState.Failure(title, message), root);
        }
        finally
        {
            Pending.Remove((root, title, message));
        }
    }

    internal static unsafe void ShowNative(nint owner, string title, string message, string close)
    {
        var text = message.Trim();
        fixed (char* caption = "sing-box", heading = title, body = text, copyText = "Copy", closeText = close)
        {
            var buttons = stackalloc NativeButton[2];
            var count = 0;
            if (text.Length > 0) buttons[count++] = new NativeButton { Id = 101, Label = copyText };
            buttons[count++] = new NativeButton { Id = 102, Label = closeText };
            var config = new NativeDialog
            {
                Size = sizeof(NativeDialog),
                Owner = owner,
                WindowTitle = caption,
                MainIcon = 0xfffe,
                Heading = heading,
                Content = body,
                Buttons = buttons,
                ButtonCount = count,
                DefaultButton = 102,
                Flags = owner == 0 ? 0 : 0x1000,
            };
            while (true)
            {
                if (TaskDialogIndirect(&config, out var result, 0, 0) < 0)
                {
                    MessageBoxW(owner, text.Length == 0 ? title : $"{title}\n{text}", "sing-box", 0x10);
                    return;
                }
                if (result == 101)
                {
                    AlertState.CopyToClipboard(string.Equals(title, "Error", StringComparison.Ordinal) ? text : $"{title}\n{text}");
                    continue;
                }
                return;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private unsafe struct NativeButton
    {
        public int Id;
        public char* Label;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private unsafe struct NativeDialog
    {
        public int Size;
        public nint Owner, Instance;
        public int Flags, CommonButtons;
        public char* WindowTitle;
        public nint MainIcon;
        public char* Heading;
        public char* Content;
        public int ButtonCount;
        public NativeButton* Buttons;
        public int DefaultButton, RadioCount;
        public nint RadioButtons;
        public int DefaultRadio;
        public nint Verification, Expanded, Expand, Collapse, FooterIcon, Footer, Callback, CallbackData;
        public int Width;
    }

    [DllImport("comctl32.dll", ExactSpelling = true)]
    private static extern unsafe int TaskDialogIndirect(NativeDialog* config, out int button, nint radio, nint verified);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int MessageBoxW(nint owner, string message, string title, uint flags);
}
