using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace SFW;

// microsoft/fluentui-system-icons@e4d15eae, Filled subset. The line box matches
// the square em and each left side bearing matches the glyph's original xMin.
public static class AppIcons
{
    public const string Add = "\uF108";
    public const string ArrowCircleDown = "\uE08A";
    public const string ArrowCircleUp = "\uE0A1";
    public const string ArrowClockwise = "\uE0AA";
    public const string ArrowDown = "\uF147";
    public const string ArrowDownload = "\uF14F";
    public const string ArrowRedo = "\uE0E4";
    public const string ArrowRouting = "\U000F01E6";
    public const string ArrowSort = "\uF18A";
    public const string ArrowSwap = "\U000F02B7";
    public const string ArrowUndo = "\uE126";
    public const string ArrowUp = "\uF1B4";
    public const string ArrowUpload = "\uE132";
    public const string BatteryCharge = "\uF1CF";
    public const string Board = "\uE167";
    public const string Book = "\U000F039B";
    public const string Branch = "\uF0A6";
    public const string Bug = "\uE219";
    public const string Checkmark = "\uE319";
    public const string CheckmarkCircle = "\uF297";
    public const string ChevronDown = "\uF2A2";
    public const string ChevronRight = "\uF2AF";
    public const string ChevronUp = "\uF2B5";
    public const string ChevronUpDown = "\uE343";
    public const string ClipboardPaste = "\uE36F";
    public const string Clock = "\uF2DC";
    public const string Code = "\uF339";
    public const string Color = "\uE3D1";
    public const string Connected = "\uEEEB";
    public const string Copy = "\uF32A";
    public const string Cut = "\U000F039F";
    public const string Delete = "\uE487";
    public const string Desktop = "\uF358";
    public const string DesktopSignal = "\uE4AE";
    public const string DeveloperBoard = "\uF0D9";
    public const string Dismiss = "\uF368";
    public const string Document = "\uE4E3";
    public const string DocumentText = "\uEEED";
    public const string Edit = "\uF3DB";
    public const string Filter = "\uE617";
    public const string FolderOpen = "\uF431";
    public const string Globe = "\uE6BE";
    public const string GlobeArrowForward = "\U000F0315";
    public const string Grid = "\uE6D0";
    public const string HardDrive = "\uF0EA";
    public const string Info = "\uF4A9";
    public const string Key = "\uE74E";
    public const string Layer = "\uF4D5";
    public const string Link = "\uF4ED";
    public const string LockOpen = "\uE7A2";
    public const string MoreHorizontal = "\uE831";
    public const string Open = "\uF58B";
    public const string Options = "\uF590";
    public const string PanelBottom = "\uE8BA";
    public const string PanelBottomContract = "\uE8BB";
    public const string Pause = "\uF5AA";
    public const string Play = "\uE9A2";
    public const string Power = "\uF618";
    public const string Pulse = "\uE9E4";
    public const string QrCode = "\uE9F4";
    public const string Ram = "\uF1D1";
    public const string ReOrderDotsVertical = "\uE9FF";
    public const string Router = "\uEA43";
    public const string Save = "\uEA4B";
    public const string Search = "\uEA84";
    public const string SelectAllOn = "\U000F0532";
    public const string Settings = "\uF6B2";
    public const string Share = "\uEAAF";
    public const string ShieldLock = "\uEAD8";
    public const string SignOut = "\uEB03";
    public const string Stop = "\uF741";
    public const string TextBulletListSquare = "\uECE0";
    public const string Timer = "\uED86";
    public const string TopSpeed = "\uED9B";
    public const string UsbPlug = "\uEDCF";
    public const string Warning = "\uF880";
    public const string WindowConsole = "\uEE6F";
    public const string WindowSettings = "\uEE7D";

    internal static FontIcon Create(string glyph, double size = 16, Brush? foreground = null)
    {
        var icon = new FontIcon
        {
            FontFamily = (FontFamily)Application.Current.Resources["FilledIconFont"],
            FontSize = size,
            Glyph = glyph,
        };
        if (foreground != null) icon.Foreground = foreground;
        return icon;
    }
}
