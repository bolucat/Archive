using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace SFW.Profiles;

internal sealed partial class ConfigText(RichEditBox editor)
{
    private const int PaintSliceMilliseconds = 12;

    private readonly record struct Edit(int Start, string Removed, string Inserted);

    private readonly AccessibilitySettings _accessibility = new();
    private readonly List<Edit> _undo = [];
    private readonly List<Edit> _redo = [];
    private RichEditTextDocument Document => editor.TextDocument;
    private string _committed = "";
    private bool _typing;
    private bool _absorb;
    private bool _painting;
    private bool _scheduled;
    private string _previous = "";
    private int _dirtyBegin;
    private int _dirtyEnd;
    private int _generation;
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
            Document.UndoLimit = 0;
            Document.SetText(TextSetOptions.None, value.ReplaceLineEndings("\r"));
            _committed = Text;
            _undo.Clear();
            _redo.Clear();
            _typing = false;
            _absorb = false;
            _previous = "";
            _dirtyBegin = _dirtyEnd = 0;
            _generation++;
        }
    }

    public string SelectedText
    {
        get => Document.Selection.Text;
        set => Document.Selection.Text = value.ReplaceLineEndings("\r");
    }

    public int SelectionStart => Document.Selection.StartPosition;
    public int SelectionLength => Document.Selection.EndPosition - SelectionStart;
    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;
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

    public void Commit(string text)
    {
        var previous = _committed;
        if (text == previous) return;
        var start = text.AsSpan().CommonPrefixLength(previous);
        var end = text.Length;
        var previousEnd = previous.Length;
        while (end > start && previousEnd > start && text[end - 1] == previous[previousEnd - 1])
        {
            end--;
            previousEnd--;
        }
        var edit = new Edit(start, previous[start..previousEnd], text[start..end]);
        var absorb = _absorb;
        _absorb = false;
        if (absorb && _typing && edit is { Inserted.Length: 0, Removed.Length: 1 } && _undo[^1] is var run &&
            run.Inserted[^1] == edit.Removed[0] && run.Start + run.Inserted.Length - edit.Start is 0 or 1)
        {
            if (run.Inserted.Length == 1) _undo.RemoveAt(_undo.Count - 1);
            else _undo[^1] = run with { Inserted = run.Inserted[..^1] };
            _typing = false;
            _committed = text;
            return;
        }
        var typed = edit is { Removed.Length: 0, Inserted.Length: 1 } && !char.IsWhiteSpace(edit.Inserted[0]);
        if (typed && _typing && _undo[^1] is var last && last.Start + last.Inserted.Length == start)
            _undo[^1] = last with { Inserted = last.Inserted + edit.Inserted };
        else _undo.Add(edit);
        _typing = typed;
        _redo.Clear();
        _committed = text;
    }

    // The last typed character stepped over an existing one; drop it from history instead of recording its removal.
    public void AbsorbTyped() => _absorb = true;

    public void MoveHistory(bool redo)
    {
        Commit(Text);
        var source = redo ? _redo : _undo;
        if (source.Count == 0) return;
        var edit = source[^1];
        source.RemoveAt(source.Count - 1);
        (redo ? _undo : _redo).Add(edit);
        _typing = false;
        var (current, replacement) = redo ? (edit.Removed, edit.Inserted) : (edit.Inserted, edit.Removed);
        _committed = string.Concat(_committed.AsSpan(0, edit.Start), replacement, _committed.AsSpan(edit.Start + current.Length));
        Document.GetRange(edit.Start, edit.Start + current.Length).SetText(TextSetOptions.None, replacement);
        Select(edit.Start + replacement.Length, 0);
    }

    [GeneratedRegex("""//[^\r\n]*|/\*[\s\S]*?(?:\*/|\z)|"(?:\\.|[^"\\\r\n])*"?|-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?|\b(?:true|false|null)\b""", RegexOptions.CultureInvariant)]
    private static partial Regex Tokens();

    public void Highlight(string text, bool force = false)
    {
        var previous = _previous;
        _previous = text;
        _generation++;
        if (_accessibility.HighContrast)
        {
            _dirtyBegin = _dirtyEnd = 0;
            return;
        }
        int begin = 0, end = text.Length;
        if (!force && _theme == editor.ActualTheme && previous.Length != 0)
        {
            begin = text.AsSpan().CommonPrefixLength(previous);
            var previousEnd = previous.Length;
            while (end > begin && previousEnd > begin && previous[previousEnd - 1] == text[end - 1])
            {
                end--;
                previousEnd--;
            }
            var pendingBegin = _dirtyBegin <= begin ? _dirtyBegin : _dirtyBegin >= previousEnd ? _dirtyBegin + end - previousEnd : begin;
            var pendingEnd = _dirtyEnd <= begin ? _dirtyEnd : _dirtyEnd >= previousEnd ? _dirtyEnd + end - previousEnd : end;
            var around = Math.Max(begin - 1, 0);
            var commented = previous.AsSpan(begin, previousEnd - begin).ContainsAny('*', '/') ||
                text.AsSpan(around, Math.Min(end + 1, text.Length) - around).ContainsAny('*', '/');
            begin = text.AsSpan(0, begin).LastIndexOf('\r') + 1;
            end = !commented && text.IndexOf('\r', end) is var next and >= 0 ? next + 1 : text.Length;
            if (pendingBegin < pendingEnd)
            {
                begin = Math.Min(begin, pendingBegin);
                end = Math.Max(end, pendingEnd);
            }
        }
        _theme = editor.ActualTheme;
        _dirtyBegin = begin;
        _dirtyEnd = end;
        if (!_scheduled) Paint();
    }

    private async void Paint()
    {
        _scheduled = true;
        try
        {
            while (_dirtyBegin < _dirtyEnd)
            {
                var generation = _generation;
                var text = _previous;
                var end = _dirtyEnd;
                var dark = _theme == ElementTheme.Dark;
                var plain = dark ? Color.FromArgb(255, 236, 236, 236) : Color.FromArgb(255, 32, 32, 32);
                var key = dark ? Color.FromArgb(255, 156, 220, 254) : Color.FromArgb(255, 4, 81, 165);
                var value = dark ? Color.FromArgb(255, 238, 170, 143) : Color.FromArgb(255, 163, 21, 21);
                var number = dark ? Color.FromArgb(255, 181, 206, 168) : Color.FromArgb(255, 9, 117, 62);
                var keyword = dark ? Color.FromArgb(255, 201, 151, 232) : Color.FromArgb(255, 120, 42, 150);
                var comment = dark ? Color.FromArgb(255, 126, 181, 108) : Color.FromArgb(255, 44, 115, 42);
                var token = Tokens().Match(text);
                while (generation == _generation)
                {
                    var slice = Stopwatch.StartNew();
                    _painting = true;
                    Document.BatchDisplayUpdates();
                    try
                    {
                        while (_dirtyBegin < end && slice.ElapsedMilliseconds < PaintSliceMilliseconds)
                        {
                            if (!token.Success || token.Index >= end)
                            {
                                Colorize(_dirtyBegin, end, plain);
                                _dirtyBegin = end;
                                break;
                            }
                            var tokenEnd = token.Index + token.Length;
                            if (tokenEnd > _dirtyBegin)
                            {
                                Colorize(_dirtyBegin, token.Index, plain);
                                Colorize(Math.Max(token.Index, _dirtyBegin), Math.Min(tokenEnd, end), text[token.Index] switch
                                {
                                    '/' => comment,
                                    '"' => text.AsSpan(tokenEnd).TrimStart().StartsWith(":") ? key : value,
                                    '-' or >= '0' and <= '9' => number,
                                    _ => keyword,
                                });
                                _dirtyBegin = Math.Min(tokenEnd, end);
                            }
                            token = token.NextMatch();
                        }
                    }
                    finally
                    {
                        Document.ApplyDisplayUpdates();
                        _painting = false;
                    }
                    if (_dirtyBegin >= end) break;
                    var resumed = new TaskCompletionSource();
                    editor.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, resumed.SetResult);
                    await resumed.Task;
                }
            }
        }
        finally
        {
            _scheduled = false;
        }
    }

    private void Colorize(int start, int end, Color color)
    {
        if (end <= start) return;
        Document.GetRange(start, end).CharacterFormat.ForegroundColor = color;
    }
}
