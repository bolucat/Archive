using System.Security.Cryptography;
using System.Text;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using SagerNet;
using Windows.Graphics;
using Windows.System;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    private SignInWindow? _signIn;

    private async Task SignInAsync(CommandClient client, string tag, OpenConnectAuthChallenge challenge)
    {
        if (_signIn != null)
        {
            if (!_signIn.IsDismissed) _signIn.Activate();
            return;
        }
        var window = new SignInWindow(tag, challenge, ActualTheme);
        _signIn = window;
        try
        {
            var result = await window.RunAsync();
            if (result == null || client != _client || _signIn != window) return;
            await Task.Run(() => client.SubmitOpenConnectBrowserAuthResponse(tag, challenge.ID, result));
        }
        finally
        {
            if (window == _signIn) _signIn = null;
        }
    }

    private void CloseSignIn()
    {
        var window = _signIn;
        _signIn = null;
        window?.Dismiss();
    }
}

internal sealed partial class SignInWindow : Window
{
    private const int MaximumWindowCount = 9;
    private static readonly SizeInt32 DefaultSize = new(980, 760);
    private static readonly string IconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "icon.ico");

    private sealed class Page
    {
        public readonly HashSet<string> Documents = new(StringComparer.Ordinal);
        public bool AtFinalURL;
    }

    private readonly OpenConnectBrowserRequest _request;
    private readonly string _storageID;
    private readonly ElementTheme _theme;
    private readonly WebView2 _browser = new();
    private readonly TaskCompletionSource<OpenConnectBrowserResult?> _result = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TextBlock _origin = new()
    {
        Text = "Loading…",
        HorizontalAlignment = HorizontalAlignment.Center,
        TextTrimming = TextTrimming.CharacterEllipsis,
        Margin = new Thickness(12, 10, 12, 10),
    };
    private readonly ProgressBar _loading = new()
    {
        IsIndeterminate = true,
        VerticalAlignment = VerticalAlignment.Bottom,
    };
    private readonly List<Window> _popups = [];
    private readonly List<Page> _pages = [];
    private readonly Dictionary<string, OpenConnectBrowserHeader> _headers = new(StringComparer.OrdinalIgnoreCase);
    private CoreWebView2Environment? _environment;
    private CoreWebView2CookieManager? _cookies;
    private DispatcherQueueTimer? _cookieTimer;
    private bool _checkingCookies;
    private bool _closed;

    public string Endpoint { get; }
    public string ChallengeID { get; }
    public bool IsDismissed => _closed;
    private bool Finished => _closed || _result.Task.IsCompleted;

    public SignInWindow(string tag, OpenConnectAuthChallenge challenge, ElementTheme theme)
    {
        Endpoint = tag;
        ChallengeID = challenge.ID;
        _request = challenge.Browser;
        _storageID = _request.CacheID.Length > 0 ? $"{_request.CacheID}:{tag}" : tag;
        _theme = theme;
        Title = $"OpenConnect · {tag}";
        AppWindow.SetIcon(IconPath);
        AppWindow.Resize(DefaultSize);
        var header = new Grid { Children = { _origin, _loading } };
        Grid.SetRow(_browser, 1);
        Content = new Grid
        {
            RequestedTheme = theme,
            RowDefinitions = { new RowDefinition { Height = GridLength.Auto }, new RowDefinition() },
            Children = { header, _browser },
        };
        _browser.Loaded += Initialize;
        Closed += (_, _) =>
        {
            _closed = true;
            _result.TrySetResult(null);
            _cookieTimer?.Stop();
            foreach (var popup in _popups.ToArray()) popup.Close();
            _browser.Close();
        };
    }

    public async Task<OpenConnectBrowserResult?> RunAsync()
    {
        Activate();
        try { return await _result.Task; }
        finally { Dismiss(); }
    }

    public void Dismiss()
    {
        if (!_closed) Close();
    }

    private async void Initialize(object sender, RoutedEventArgs args)
    {
        _browser.Loaded -= Initialize;
        try
        {
            var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SagerNet", "SFW", "OpenConnect");
            _environment = await CoreWebView2Environment.CreateWithOptionsAsync(null, directory, null);
            if (_closed) return;
            await _browser.EnsureCoreWebView2Async(_environment, ControllerOptions());
            if (_closed) return;
            var core = _browser.CoreWebView2;
            Attach(core, this);
            core.NavigationStarting += (_, e) =>
            {
                _loading.Visibility = Visibility.Visible;
                _origin.Text = Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https"
                    ? uri.GetLeftPart(UriPartial.Authority)
                    : Endpoint;
            };
            core.NavigationCompleted += (_, _) =>
            {
                if (!_closed) _loading.Visibility = Visibility.Collapsed;
            };
            if (_request.CookieNames.Length > 0)
            {
                var cookies = core.CookieManager;
                var requested = _request.CookieNames.Concat(_request.EarlyCookieNames).ToHashSet(StringComparer.Ordinal);
                foreach (var cookie in await cookies.GetCookiesAsync(""))
                {
                    if (requested.Contains(cookie.Name)) cookies.DeleteCookie(cookie);
                }
                if (_closed) return;
                _cookies = cookies;
                _cookieTimer = DispatcherQueue.CreateTimer();
                _cookieTimer.Interval = TimeSpan.FromMilliseconds(250);
                _cookieTimer.Tick += (_, _) => _ = CheckCookiesAsync();
                _cookieTimer.Start();
            }
            core.Navigate(_request.URL);
        }
        catch (Exception error) { _result.TrySetException(error); }
    }

    private CoreWebView2ControllerOptions ControllerOptions()
    {
        var options = _environment!.CreateCoreWebView2ControllerOptions();
        options.ProfileName = "openconnect-" +
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(_storageID)))[..32];
        return options;
    }

    private Page Attach(CoreWebView2 core, Window host)
    {
        core.Settings.IsGeneralAutofillEnabled = false;
        core.Settings.IsPasswordAutosaveEnabled = false;
        core.Settings.IsWebMessageEnabled = false;
        core.Settings.AreHostObjectsAllowed = false;
        var page = new Page();
        _pages.Add(page);
        core.NavigationStarting += (_, e) =>
        {
            if (!e.IsRedirected) page.Documents.Clear();
            page.Documents.Add(e.Uri);
            page.AtFinalURL = false;
            if (MatchesCallback(e.Uri))
            {
                e.Cancel = true;
                _result.TrySetResult(new OpenConnectBrowserResult(e.Uri, [], []));
            }
            else if (!AllowedNavigation(e.Uri))
            {
                e.Cancel = true;
                Fail($"The sign-in page was blocked from opening {e.Uri}.");
            }
        };
        core.WebResourceResponseReceived += (_, e) =>
        {
            if (Finished || _request.HeaderNames.Length == 0 || !page.Documents.Contains(e.Request.Uri)) return;
            CollectHeaders(e.Response.Headers);
        };
        core.NavigationCompleted += (_, e) =>
        {
            if (e.HttpStatusCode >= 400)
            {
                Fail($"The sign-in page returned HTTP {e.HttpStatusCode}.");
                return;
            }
            if (!e.IsSuccess)
            {
                if (e.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled)
                    Fail($"The sign-in page failed to load: {e.WebErrorStatus}.");
                return;
            }
            page.AtFinalURL = core.Source == _request.FinalURL;
            _ = CheckCookiesAsync();
        };
        core.NewWindowRequested += NewWindowRequested;
        core.WindowCloseRequested += (_, _) => host.Close();
        core.DownloadStarting += (_, e) => e.Cancel = true;
        core.ProcessFailed += (_, _) => Fail("The sign-in browser stopped responding.");
        return page;
    }

    private async void NewWindowRequested(CoreWebView2 sender, CoreWebView2NewWindowRequestedEventArgs args)
    {
        args.Handled = true;
        var uri = args.Uri;
        if (MatchesCallback(uri))
        {
            _result.TrySetResult(new OpenConnectBrowserResult(uri, [], []));
            return;
        }
        if (!AllowedNavigation(uri))
        {
            if (Scheme(uri) is "mailto" or "tel")
                _ = Launcher.LaunchUriAsync(new Uri(uri));
            else
                Fail($"The sign-in page was blocked from opening {uri}.");
            return;
        }
        if (_popups.Count + 1 >= MaximumWindowCount)
        {
            Fail("The sign-in page opened too many windows.");
            return;
        }
        var deferral = args.GetDeferral();
        try
        {
            if (await OpenPopupAsync(args.WindowFeatures) is { } popup) args.NewWindow = popup;
        }
        catch (Exception error) { _result.TrySetException(error); }
        finally { deferral.Complete(); }
    }

    private async Task<CoreWebView2?> OpenPopupAsync(CoreWebView2WindowFeatures features)
    {
        var browser = new WebView2();
        var popup = new Window
        {
            Title = Title,
            Content = new Grid { RequestedTheme = _theme, Children = { browser } },
        };
        popup.AppWindow.SetIcon(IconPath);
        var scale = Content.XamlRoot?.RasterizationScale ?? 1;
        popup.AppWindow.Resize(features.HasSize
            ? new SizeInt32((int)(features.Width * scale), (int)(features.Height * scale))
            : DefaultSize);
        var loaded = new TaskCompletionSource();
        Page? page = null;
        _popups.Add(popup);
        popup.Closed += (_, _) =>
        {
            _popups.Remove(popup);
            if (page != null) _pages.Remove(page);
            loaded.TrySetResult();
            browser.Close();
        };
        browser.Loaded += (_, _) => loaded.TrySetResult();
        popup.Activate();
        await loaded.Task;
        if (Finished || !_popups.Contains(popup)) return null;
        await browser.EnsureCoreWebView2Async(_environment, ControllerOptions());
        if (Finished || !_popups.Contains(popup)) return null;
        var core = browser.CoreWebView2;
        page = Attach(core, popup);
        core.DocumentTitleChanged += (_, _) => popup.Title = core.DocumentTitle;
        return core;
    }

    private bool MatchesCallback(string uri) =>
        _request.CallbackURLPrefixes.Any(prefix => prefix.Length > 0 && uri.StartsWith(prefix, StringComparison.Ordinal));

    private static string Scheme(string uri)
    {
        var colon = uri.IndexOf(':');
        return colon > 0 ? uri[..colon].ToLowerInvariant() : "";
    }

    private static bool AllowedNavigation(string uri) => Scheme(uri) is "http" or "https" or "data" or "about" or "blob";

    private void Fail(string message) => _result.TrySetException(new InvalidOperationException(message));

    private async Task CheckCookiesAsync()
    {
        if (_cookies is not { } store || _checkingCookies || Finished) return;
        _checkingCookies = true;
        try
        {
            var cookies = await store.GetCookiesAsync("");
            if (Finished) return;
            var early = cookies.FirstOrDefault(c => _request.EarlyCookieNames.Contains(c.Name) && c.Value.Length > 0);
            if (early != null)
            {
                _result.TrySetResult(new OpenConnectBrowserResult("", [new OpenConnectBrowserCookie(early.Name, early.Value)], []));
                return;
            }
            if (!_pages.Any(p => p.AtFinalURL)) return;
            var preferred = await store.GetCookiesAsync(_request.FinalURL);
            if (Finished || !_pages.Any(p => p.AtFinalURL)) return;
            var accepted = _request.CookieNames
                .Select(name => preferred.FirstOrDefault(c => c.Name == name && c.Value.Length > 0)
                    ?? cookies.FirstOrDefault(c => c.Name == name && c.Value.Length > 0))
                .OfType<CoreWebView2Cookie>()
                .Select(c => new OpenConnectBrowserCookie(c.Name, c.Value))
                .ToArray();
            if (accepted.Length > 0)
                _result.TrySetResult(new OpenConnectBrowserResult(_request.FinalURL, accepted, []));
        }
        catch (Exception error) { _result.TrySetException(error); }
        finally { _checkingCookies = false; }
    }

    private void CollectHeaders(CoreWebView2HttpResponseHeaders headers)
    {
        foreach (var requested in _request.HeaderNames)
        {
            if (!headers.Contains(requested)) continue;
            var value = headers.GetHeader(requested);
            if (value.Trim().Length > 0)
                _headers[requested] = new OpenConnectBrowserHeader(requested, [value]);
        }
        if (!HeadersReady()) return;
        var ordered = _request.HeaderNames
            .Where(name => _headers.ContainsKey(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(name => _headers[name])
            .ToArray();
        _result.TrySetResult(new OpenConnectBrowserResult("", [], ordered));
    }

    private bool HeadersReady()
    {
        var requested = new HashSet<string>(_request.HeaderNames, StringComparer.OrdinalIgnoreCase);
        if (requested.Contains("saml-username") &&
            requested.Contains("prelogin-cookie") &&
            requested.Contains("portal-userauthcookie"))
        {
            return _headers.ContainsKey("saml-username") &&
                (_headers.ContainsKey("prelogin-cookie") || _headers.ContainsKey("portal-userauthcookie"));
        }
        return requested.All(name => _headers.ContainsKey(name));
    }
}
