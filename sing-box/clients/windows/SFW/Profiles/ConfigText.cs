using System.Text.RegularExpressions;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace SFW.Profiles;

internal sealed partial class ConfigText(RichEditBox editor)
{
    private readonly AccessibilitySettings _accessibility = new();
    private RichEditTextDocument Document => editor.TextDocument;
    private bool _painting;
    private string _previous = "";
    private ElementTheme _theme;

    public string Text
    {
        get
        {
            Document.GetText(TextGetOptions.NoHidden | TextGetOptions.AllowFinalEop, out var text);
            return text.EndsWith('\r') ? text[..^1] : text;
        }
        set
        {
            _previous = "";
            Document.SetText(TextSetOptions.None, value.ReplaceLineEndings("\r"));
        }
    }

    public string SelectedText
    {
        get => Document.Selection.Text;
        set => Document.Selection.Text = value.ReplaceLineEndings("\r");
    }

    public int SelectionStart => Document.Selection.StartPosition;
    public int SelectionLength => Document.Selection.EndPosition - SelectionStart;
    public bool CanUndo => Document.CanUndo();
    public bool CanRedo => Document.CanRedo();
    public bool Painting => _painting;

    public void Select(int start, int length)
    {
        var selection = Document.Selection;
        selection.SetRange(start, start + length);
        selection.ScrollIntoView(PointOptions.None);
    }

    public void SelectAll() => Select(0, Text.Length);

    public Rect GetRectFromCharacterIndex(int position, bool trailing)
    {
        var index = trailing ? position + 1 : position;
        Document.GetRange(index, index).GetRect(PointOptions.ClientCoordinates | PointOptions.AllowOffClient, out var rect, out _);
        return rect;
    }

    public void MoveHistory(bool redo)
    {
        var before = Text;
        while (redo ? CanRedo : CanUndo)
        {
            if (redo) Document.Redo();
            else Document.Undo();
            if (Text != before) break;
        }
    }

    [GeneratedRegex("""//[^\r\n]*|/\*[\s\S]*?(?:\*/|\z)|"(?:\\.|[^"\\\r\n])*"?|-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?|\b(?:true|false|null)\b""", RegexOptions.CultureInvariant)]
    private static partial Regex Tokens();

    public void Highlight(string text, bool initial, bool force = false)
    {
        var themeChanged = _theme != editor.ActualTheme;
        if (_painting || text.Length == 0 || _accessibility.HighContrast || (!initial && !force && !themeChanged && CanRedo)) return;
        int begin = 0, end = text.Length;
        if (!initial && !force && !themeChanged && _previous.Length != 0)
        {
            var shared = Math.Min(_previous.Length, text.Length);
            while (begin < shared && _previous[begin] == text[begin]) begin++;
            var previousEnd = _previous.Length;
            while (end > begin && previousEnd > begin && _previous[previousEnd - 1] == text[end - 1])
            {
                end--;
                previousEnd--;
            }
            begin = text.AsSpan(0, begin).LastIndexOf('\r') + 1;
            if (!_previous.AsSpan(begin, previousEnd - begin).ContainsAny('*', '/') &&
                !text.AsSpan(begin, end - begin).ContainsAny('*', '/') && text.IndexOf('\r', end) is var next && next >= 0)
                end = next + 1;
            else end = text.Length;
        }
        _theme = editor.ActualTheme;
        _previous = text;
        var dark = _theme == ElementTheme.Dark;
        var plain = dark ? Color.FromArgb(255, 236, 236, 236) : Color.FromArgb(255, 32, 32, 32);
        var key = dark ? Color.FromArgb(255, 156, 220, 254) : Color.FromArgb(255, 4, 81, 165);
        var value = dark ? Color.FromArgb(255, 238, 170, 143) : Color.FromArgb(255, 163, 21, 21);
        var number = dark ? Color.FromArgb(255, 181, 206, 168) : Color.FromArgb(255, 9, 117, 62);
        var keyword = dark ? Color.FromArgb(255, 201, 151, 232) : Color.FromArgb(255, 120, 42, 150);
        var comment = dark ? Color.FromArgb(255, 126, 181, 108) : Color.FromArgb(255, 44, 115, 42);

        _painting = true;
        Document.BatchDisplayUpdates();
        Document.BeginUndoGroup();
        try
        {
            var offset = 0;
            foreach (var token in Tokens().EnumerateMatches(text))
            {
                if (token.Index > end) break;
                if (token.Index > begin) Colorize(Math.Max(offset, begin), token.Index, plain);
                offset = token.Index + token.Length;
                if (offset <= begin) continue;
                var color = text[token.Index] switch
                {
                    '/' => comment,
                    '"' => text.AsSpan(offset).TrimStart().StartsWith(":") ? key : value,
                    '-' or >= '0' and <= '9' => number,
                    _ => keyword,
                };
                Colorize(token.Index, offset, color);
            }
            Colorize(Math.Max(offset, begin), end, plain);
        }
        finally
        {
            Document.EndUndoGroup();
            Document.ApplyDisplayUpdates();
            if (initial) Document.ClearUndoRedoHistory();
            _painting = false;
        }
    }

    private void Colorize(int start, int end, Color color)
    {
        if (end <= start) return;
        var format = Document.GetRange(start, end).CharacterFormat;
        if (!format.ForegroundColor.Equals(color)) format.ForegroundColor = color;
    }
}
