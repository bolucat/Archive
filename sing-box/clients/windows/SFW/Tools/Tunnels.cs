using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using SagerNet;
using SFW.Profiles;
using SFW.Settings;
using Windows.System;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    private static StatusTone TunnelStateTone(string state) => state switch
    {
        "connected" => StatusTone.Good,
        "auth-pending" => StatusTone.Caution,
        "connecting" => StatusTone.Caution,
        "error" => StatusTone.Bad,
        _ => StatusTone.Neutral,
    };

    private static void AddNetworkRows(SettingsGroup group, string[]? ipv4, string[]? ipv6, string[]? dns, int mtu, long since)
    {
        if (ipv4 is { Length: > 0 }) group.Items.Add(ToolUI.KeyValueCard("IPv4", string.Join(", ", ipv4), mono: true));
        if (ipv6 is { Length: > 0 }) group.Items.Add(ToolUI.KeyValueCard("IPv6", string.Join(", ", ipv6), mono: true));
        if (dns is { Length: > 0 }) group.Items.Add(ToolUI.KeyValueCard("DNS", string.Join(", ", dns), mono: true));
        if (mtu > 0) group.Items.Add(ToolUI.KeyValueCard("MTU", mtu.ToString(), mono: true));
        if (since > 0) group.Items.Add(ToolUI.KeyValueCard("Connected", ToolUI.FormatRelativeTime(since)));
    }

    private static void FocusWhenLoaded(Control control)
    {
        control.Loaded += Focus;

        void Focus(object sender, RoutedEventArgs args)
        {
            control.Loaded -= Focus;
            control.Focus(FocusState.Programmatic);
        }
    }

    private static SettingsCard VerifyingCard() => new()
    {
        HorizontalContentAlignment = HorizontalAlignment.Left,
        Content = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
            Children =
            {
                new ProgressRing { IsActive = true, Width = 16, Height = 16 },
                new TextBlock { Text = "Verifying", VerticalAlignment = VerticalAlignment.Center },
            },
        },
    };

    private static SettingsCard MessageCard(string text, bool secondary = false) => new()
    {
        HorizontalContentAlignment = HorizontalAlignment.Left,
        Content = new TextBlock
        {
            Text = text,
            Style = secondary ? AppTheme.Style("DetailStyle") : null,
            TextWrapping = TextWrapping.Wrap,
        },
    };

    private IKEv2EndpointStatus? FindIkeV2Endpoint(string tag)
    {
        foreach (var item in _ikeV2Endpoints)
            if (item.EndpointTag == tag) return item;
        return null;
    }

    private OpenVPNEndpointStatus? FindOpenVpnEndpoint(string tag)
    {
        foreach (var item in _openVpnEndpoints)
            if (item.EndpointTag == tag) return item;
        return null;
    }

    private OpenConnectEndpointStatus? FindOpenConnectEndpoint(string tag)
    {
        foreach (var item in _openConnectEndpoints)
            if (item.EndpointTag == tag) return item;
        return null;
    }

    private sealed class IkeV2EndpointPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly ScrollViewer _scroll;
        private readonly SettingsGroup _statusGroup = new();
        private string _lastError = "";
        private string _signature = "";

        public override UIElement View => _scroll;

        public IkeV2EndpointPage(ToolsPage page, string tag)
            : base(page._ikeV2Endpoints.Length > 1 && tag.Length > 0 ? $"IKEv2: {tag}" : "IKEv2")
        {
            _page = page;
            _tag = tag;
            var root = ToolUI.PageStack();
            root.Children.Add(ToolUI.SectionHeading("Status", first: true));
            root.Children.Add(_statusGroup);
            _scroll = ToolUI.PageScroll(root);
            _page.IkeV2Updated += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (_page.FindIkeV2Endpoint(_tag) is not { } endpoint)
            {
                _page.PopIfCurrent(this);
                return;
            }
            Title = _page._ikeV2Endpoints.Length > 1 && _tag.Length > 0 ? $"IKEv2: {_tag}" : "IKEv2";
            var err = endpoint.Error.Length > 0 ? endpoint.Error : endpoint.LastError;
            if (err.Length > 0 && err != _lastError)
            {
                _lastError = err;
                _page.ShowError(err);
            }
            else if (err.Length == 0)
            {
                _lastError = "";
            }

            var info = endpoint.HasTunnelInfo ? endpoint.TunnelInfo : default;
            var sig = $"{endpoint.State}|{endpoint.StateText}|{endpoint.HasTunnelInfo}|{info.Server}|{info.Transport}|{info.LocalAddress}|{info.RemoteAddress}|{string.Join(",", info.IPv4 ?? [])}|{string.Join(",", info.IPv6 ?? [])}|{string.Join(",", info.DNS ?? [])}|{info.MTU}|{info.ConnectedSince}";
            if (sig == _signature) return;
            _signature = sig;

            _statusGroup.Items.Clear();
            _statusGroup.Items.Add(ToolUI.KeyValueCard("State", "", customValue: StatePill(TunnelStateTone(endpoint.State), endpoint.StateText)));
            if (endpoint.HasTunnelInfo)
            {
                var tunnel = endpoint.TunnelInfo;
                if (!string.IsNullOrEmpty(tunnel.Server)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Server", tunnel.Server));
                if (!string.IsNullOrEmpty(tunnel.Transport)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Transport", tunnel.Transport));
                if (!string.IsNullOrEmpty(tunnel.LocalAddress)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Local address", tunnel.LocalAddress, mono: true));
                if (!string.IsNullOrEmpty(tunnel.RemoteAddress)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Remote address", tunnel.RemoteAddress, mono: true));
                AddNetworkRows(_statusGroup, tunnel.IPv4, tunnel.IPv6, tunnel.DNS, tunnel.MTU, tunnel.ConnectedSince);
            }
        }

        public override void Dispose() => _page.IkeV2Updated -= Refresh;
    }

    private sealed class OpenVpnEndpointPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly ScrollViewer _scroll;
        private readonly SettingsGroup _statusGroup = new();
        private readonly StackPanel _authSection = new() { Visibility = Visibility.Collapsed };
        private readonly SettingsGroup _authGroup = new();
        private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };

        private string _statusSignature = "";
        private string _activeChallengeId = "";
        private string _lastEndpointError = "";
        private string _lastPreviousError = "";
        private long _deadline;
        private TextBlock? _expiresValue;
        private List<Control> _inputs = [];
        private SettingsCard? _submitCard;
        private bool _submitting;
        private bool _submitted;

        public override UIElement View => _scroll;

        public OpenVpnEndpointPage(ToolsPage page, string tag)
            : base(page._openVpnEndpoints.Length > 1 && tag.Length > 0 ? $"OpenVPN: {tag}" : "OpenVPN")
        {
            _page = page;
            _tag = tag;
            var root = ToolUI.PageStack();
            root.Children.Add(ToolUI.SectionHeading("Status", first: true));
            root.Children.Add(_statusGroup);
            _authSection.Children.Add(ToolUI.SectionHeading("Authentication"));
            _authSection.Children.Add(_authGroup);
            root.Children.Add(_authSection);
            _scroll = ToolUI.PageScroll(root);

            _timer.Tick += (_, _) => UpdateCountdown();
            _page.OpenVpnUpdated += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (_page.FindOpenVpnEndpoint(_tag) is not { } endpoint)
            {
                _page.PopIfCurrent(this);
                return;
            }
            Title = _page._openVpnEndpoints.Length > 1 && _tag.Length > 0 ? $"OpenVPN: {_tag}" : "OpenVPN";

            if (endpoint.Error.Length > 0 && endpoint.Error != _lastEndpointError)
            {
                _lastEndpointError = endpoint.Error;
                _page.ShowError(endpoint.Error);
            }
            else if (endpoint.Error.Length == 0)
            {
                _lastEndpointError = "";
            }

            var hasInfo = endpoint.HasTunnelInfo && endpoint.State == "connected";
            var info = hasInfo ? endpoint.TunnelInfo : default;
            var sig = $"{endpoint.State}|{endpoint.StateText}|{hasInfo}|{info.Server}|{info.Network}|{info.Cipher}|{string.Join(",", info.IPv4 ?? [])}|{string.Join(",", info.IPv6 ?? [])}|{string.Join(",", info.DNS ?? [])}|{info.MTU}|{info.ConnectedSince}";
            if (sig != _statusSignature)
            {
                _statusSignature = sig;
                _statusGroup.Items.Clear();
                _statusGroup.Items.Add(ToolUI.KeyValueCard("State", "", customValue: StatePill(TunnelStateTone(endpoint.State), endpoint.StateText)));
                if (hasInfo)
                {
                    var tunnel = endpoint.TunnelInfo;
                    if (!string.IsNullOrEmpty(tunnel.Server)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Server", tunnel.Server));
                    if (!string.IsNullOrEmpty(tunnel.Network)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Network", tunnel.Network));
                    if (!string.IsNullOrEmpty(tunnel.Cipher)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Cipher", tunnel.Cipher));
                    AddNetworkRows(_statusGroup, tunnel.IPv4, tunnel.IPv6, tunnel.DNS, tunnel.MTU, tunnel.ConnectedSince);
                }
            }

            var hasAuth = endpoint.State == "auth-pending" && endpoint.HasChallenge &&
                endpoint.Challenge.Kind is "open-url" or "credentials" or "secret";
            if (!hasAuth)
            {
                _authSection.Visibility = Visibility.Collapsed;
                _activeChallengeId = "";
                _lastPreviousError = "";
                _timer.Stop();
                return;
            }

            var challenge = endpoint.Challenge;
            if (challenge.PreviousError.Length > 0 && challenge.PreviousError != _lastPreviousError)
            {
                _lastPreviousError = challenge.PreviousError;
                _page.ShowError(challenge.PreviousError);
            }

            _authSection.Visibility = Visibility.Visible;
            if (_activeChallengeId == challenge.ID) return;
            _activeChallengeId = challenge.ID;
            BuildChallengeForm(challenge);
        }

        private void BuildChallengeForm(OpenVPNChallenge challenge)
        {
            _timer.Stop();
            _authGroup.Items.Clear();
            _inputs = [];
            _expiresValue = null;
            _submitCard = null;
            _submitting = false;
            _submitted = false;
            _deadline = challenge.Deadline;

            if (challenge.Kind == "open-url")
            {
                if (challenge.Message.Length > 0)
                    _authGroup.Items.Add(MessageCard(challenge.Message));
                _authGroup.Items.Add(ToolUI.ActionCard("Open auth URL", AppIcons.Open, onClick: async () =>
                {
                    try { await OpenUrlAsync(challenge.URL); }
                    catch (Exception error) { _page.ShowError(error.Message); }
                }));
                _authGroup.Items.Add(ToolUI.ActionCard("Show auth URL QR code", AppIcons.QrCode, onClick: async () =>
                {
                    try { await ProfileShare.ShowLinkAsync(_page.XamlRoot, challenge.URL, "Auth URL"); }
                    catch (Exception error) { _page.ShowError(error.Message); }
                }));
                return;
            }

            if (challenge.Message.Length > 0)
                _authGroup.Items.Add(MessageCard(challenge.Message));
            if (_deadline > 0)
            {
                _expiresValue = ToolUI.ValueText();
                _authGroup.Items.Add(ToolUI.KeyValueCard("Expires", "", customValue: _expiresValue));
            }

            var username = new TextBox { Style = AppTheme.Style("SettingsTextBoxStyle"), Text = challenge.Username };
            AutomationProperties.SetName(username, "Username");
            var password = new PasswordBox { Style = AppTheme.Style("SettingsPasswordBoxStyle") };
            AutomationProperties.SetName(password, "Password");
            if (challenge.Kind == "credentials")
            {
                _inputs.Add(username);
                _inputs.Add(password);
                _authGroup.Items.Add(ToolUI.ControlCard("Username", username));
                _authGroup.Items.Add(ToolUI.ControlCard("Password", password));
                FocusWhenLoaded(challenge.Username.Length == 0 ? username : password);
            }

            Func<string> readSecret = () => "";
            if (challenge.Kind == "secret" || challenge.SecretMessage.Length > 0)
            {
                var label = challenge.SecretMessage.Length == 0 ? "Response" : challenge.SecretMessage;
                if (challenge.Echo)
                {
                    var text = new TextBox { Style = AppTheme.Style("SettingsTextBoxStyle") };
                    AutomationProperties.SetName(text, label);
                    _inputs.Add(text);
                    readSecret = () => text.Text;
                    _authGroup.Items.Add(ToolUI.ControlCard(label, text));
                    if (challenge.Kind == "secret") FocusWhenLoaded(text);
                }
                else
                {
                    var box = new PasswordBox { Style = AppTheme.Style("SettingsPasswordBoxStyle") };
                    AutomationProperties.SetName(box, label);
                    _inputs.Add(box);
                    readSecret = () => box.Password;
                    _authGroup.Items.Add(ToolUI.ControlCard(label, box));
                    if (challenge.Kind == "secret") FocusWhenLoaded(box);
                }
            }

            async Task SubmitAsync()
            {
                if (_submitting || _submitted || _page._client is not { } client) return;
                if (_deadline > 0 && _deadline <= DateTimeOffset.Now.ToUnixTimeSeconds())
                {
                    UpdateCountdown();
                    return;
                }
                _submitting = true;
                UpdateEditable();
                try
                {
                    using var response = Libbox.NewOpenVPNChallengeResponse();
                    if (challenge.Kind == "credentials")
                    {
                        response.Username = username.Text;
                        response.Password = password.Password;
                    }
                    response.Secret = readSecret();
                    await Task.Run(() => client.SubmitOpenVPNChallengeResponse(_tag, challenge.ID, response));
                    if (client != _page._client || _activeChallengeId != challenge.ID) return;
                    _submitted = true;
                    _timer.Stop();
                    _authGroup.Items.Clear();
                    _authGroup.Items.Add(VerifyingCard());
                }
                catch (Exception error)
                {
                    if (client == _page._client) _page.ShowError(error.Message);
                }
                finally
                {
                    _submitting = false;
                    if (!_submitted) UpdateEditable();
                }
            }

            foreach (var input in _inputs)
            {
                input.KeyDown += async (_, args) =>
                {
                    if (args.Key == VirtualKey.Enter)
                    {
                        args.Handled = true;
                        await SubmitAsync();
                    }
                };
            }

            _submitCard = ToolUI.ActionCard("Submit", onClick: async () => await SubmitAsync());
            _authGroup.Items.Add(_submitCard);

            if (_deadline > 0)
            {
                UpdateCountdown();
                _timer.Start();
            }
        }

        private void UpdateCountdown()
        {
            if (_deadline <= 0 || _expiresValue == null) return;
            var remaining = Math.Max(0, _deadline - DateTimeOffset.Now.ToUnixTimeSeconds());
            _expiresValue.Text = $"{remaining / 60}:{remaining % 60:D2}";
            UpdateEditable();
            if (remaining == 0) _timer.Stop();
        }

        private void UpdateEditable()
        {
            var expired = _deadline > 0 && _deadline <= DateTimeOffset.Now.ToUnixTimeSeconds();
            var editable = !_submitting && !expired;
            foreach (var input in _inputs) input.IsEnabled = editable;
            if (_submitCard != null)
            {
                _submitCard.IsEnabled = editable;
                _submitCard.IsBusy = _submitting;
            }
        }

        public override void OnNavigatedFrom() => _timer.Stop();

        public override void OnNavigatedTo()
        {
            if (_deadline > 0 && !_submitted && _activeChallengeId.Length > 0)
            {
                UpdateCountdown();
                if (_deadline > DateTimeOffset.Now.ToUnixTimeSeconds()) _timer.Start();
            }
        }

        public override void Dispose()
        {
            _timer.Stop();
            _page.OpenVpnUpdated -= Refresh;
        }
    }

    private sealed class OpenConnectEndpointPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly ScrollViewer _scroll;
        private readonly SettingsGroup _statusGroup = new();
        private readonly StackPanel _authSection = new() { Visibility = Visibility.Collapsed };
        private readonly SettingsGroup _authGroup = new();

        private string _statusSignature = "";
        private string _activeChallengeId = "";
        private string _lastEndpointError = "";
        private string _lastChallengeError = "";

        public override UIElement View => _scroll;

        public OpenConnectEndpointPage(ToolsPage page, string tag)
            : base(page._openConnectEndpoints.Length > 1 && tag.Length > 0 ? $"OpenConnect: {tag}" : "OpenConnect")
        {
            _page = page;
            _tag = tag;
            var root = ToolUI.PageStack();
            root.Children.Add(ToolUI.SectionHeading("Status", first: true));
            root.Children.Add(_statusGroup);
            _authSection.Children.Add(ToolUI.SectionHeading("Authentication"));
            _authSection.Children.Add(_authGroup);
            root.Children.Add(_authSection);
            _scroll = ToolUI.PageScroll(root);
            _page.OpenConnectUpdated += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (_page.FindOpenConnectEndpoint(_tag) is not { } endpoint)
            {
                _page.PopIfCurrent(this);
                return;
            }
            Title = _page._openConnectEndpoints.Length > 1 && _tag.Length > 0 ? $"OpenConnect: {_tag}" : "OpenConnect";

            if (endpoint.Error.Length > 0 && endpoint.Error != _lastEndpointError)
            {
                _lastEndpointError = endpoint.Error;
                _page.ShowError(endpoint.Error);
            }
            else if (endpoint.Error.Length == 0)
            {
                _lastEndpointError = "";
            }

            var hasInfo = endpoint.HasTunnelInfo && endpoint.State == "connected";
            var info = hasInfo ? endpoint.TunnelInfo : default;
            var sig = $"{endpoint.State}|{endpoint.StateText}|{hasInfo}|{info.Server}|{info.Flavor}|{info.Transport}|{string.Join(",", info.IPv4 ?? [])}|{string.Join(",", info.IPv6 ?? [])}|{string.Join(",", info.DNS ?? [])}|{info.MTU}|{info.ConnectedSince}";
            if (sig != _statusSignature)
            {
                _statusSignature = sig;
                _statusGroup.Items.Clear();
                _statusGroup.Items.Add(ToolUI.KeyValueCard("State", "", customValue: StatePill(TunnelStateTone(endpoint.State), endpoint.StateText)));
                if (hasInfo)
                {
                    var tunnel = endpoint.TunnelInfo;
                    if (!string.IsNullOrEmpty(tunnel.Server)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Server", tunnel.Server));
                    if (!string.IsNullOrEmpty(tunnel.Flavor)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Flavor", tunnel.Flavor));
                    if (!string.IsNullOrEmpty(tunnel.Transport)) _statusGroup.Items.Add(ToolUI.KeyValueCard("Transport", tunnel.Transport));
                    AddNetworkRows(_statusGroup, tunnel.IPv4, tunnel.IPv6, tunnel.DNS, tunnel.MTU, tunnel.ConnectedSince);
                }
            }

            var hasAuth = endpoint.State == "auth-pending" && endpoint.HasAuthChallenge;
            if (!hasAuth)
            {
                _authSection.Visibility = Visibility.Collapsed;
                _activeChallengeId = "";
                _lastChallengeError = "";
                return;
            }

            var challenge = endpoint.AuthChallenge;
            if (challenge.Error.Length > 0 && challenge.Error != _lastChallengeError)
            {
                _lastChallengeError = challenge.Error;
                _page.ShowError(challenge.Error);
            }

            _authSection.Visibility = Visibility.Visible;
            if (_activeChallengeId == challenge.ID) return;
            _activeChallengeId = challenge.ID;
            BuildChallenge(challenge);
        }

        private void BuildChallenge(OpenConnectAuthChallenge challenge)
        {
            _authGroup.Items.Clear();
            if (challenge.Banner.Length > 0)
                _authGroup.Items.Add(MessageCard(challenge.Banner, secondary: true));
            if (challenge.Message.Length > 0)
                _authGroup.Items.Add(MessageCard(challenge.Message));

            if (challenge.HasBrowser)
            {
                SettingsCard? continueCard = null;
                SettingsCard? cancelCard = null;
                continueCard = ToolUI.ActionCard("Continue", onClick: async () =>
                {
                    if (_page._client is not { } client) return;
                    continueCard!.IsEnabled = false;
                    continueCard.IsBusy = true;
                    try { await _page.SignInAsync(client, _tag, challenge); }
                    catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
                    finally
                    {
                        continueCard.IsBusy = false;
                        continueCard.IsEnabled = true;
                    }
                });
                cancelCard = ToolUI.ActionCard("Cancel", destructive: true, onClick: async () =>
                {
                    if (_page._client is not { } client) return;
                    cancelCard!.IsEnabled = false;
                    try { await Task.Run(() => client.CancelOpenConnectAuthChallenge(_tag, challenge.ID)); }
                    catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
                    finally { cancelCard.IsEnabled = true; }
                });
                _authGroup.Items.Add(continueCard);
                _authGroup.Items.Add(cancelCard);
                return;
            }

            if (challenge.HasForm)
            {
                var inputs = new List<Control>();
                var answers = new Dictionary<string, Func<string>>();
                var firstEmpty = Array.FindIndex(challenge.Form.Fields, field => field.Kind != "select" && field.Value.Length == 0);
                foreach (var field in challenge.Form.Fields)
                {
                    var label = field.Label.Length == 0 ? field.Name : field.Label;
                    switch (field.Kind)
                    {
                        case "select":
                            var choices = new ComboBox
                            {
                                Style = AppTheme.Style("SettingsComboBoxStyle"),
                                ItemsSource = field.Options.Select(o => o.Label).ToArray(),
                                SelectedIndex = field.Options.Length == 0 ? -1 : Math.Max(0, Array.FindIndex(field.Options, option => option.Value == field.Value)),
                                Width = 240,
                            };
                            AutomationProperties.SetName(choices, label);
                            inputs.Add(choices);
                            _authGroup.Items.Add(ToolUI.ControlCard(label, choices));
                            answers[field.SubmissionKey] = () => choices.SelectedIndex < 0 || choices.SelectedIndex >= field.Options.Length
                                ? "" : field.Options[choices.SelectedIndex].Value;
                            break;
                        case "password":
                            var password = new PasswordBox { Style = AppTheme.Style("SettingsPasswordBoxStyle"), Password = field.Value };
                            AutomationProperties.SetName(password, label);
                            inputs.Add(password);
                            _authGroup.Items.Add(ToolUI.ControlCard(label, password));
                            if (inputs.Count - 1 == firstEmpty) FocusWhenLoaded(password);
                            answers[field.SubmissionKey] = () => password.Password;
                            break;
                        default:
                            var text = new TextBox { Style = AppTheme.Style("SettingsTextBoxStyle"), Text = field.Value };
                            AutomationProperties.SetName(text, label);
                            inputs.Add(text);
                            _authGroup.Items.Add(ToolUI.ControlCard(label, text));
                            if (inputs.Count - 1 == firstEmpty) FocusWhenLoaded(text);
                            answers[field.SubmissionKey] = () => text.Text;
                            break;
                    }
                }

                SettingsCard? submitCard = null;
                var submitting = false;
                async Task SubmitAsync()
                {
                    if (submitting || _page._client is not { } client) return;
                    submitting = true;
                    submitCard!.IsEnabled = false;
                    submitCard.IsBusy = true;
                    foreach (var input in inputs) input.IsEnabled = false;
                    try
                    {
                        var values = answers.Select(pair => new OpenConnectFormValue(pair.Key, pair.Value())).ToArray();
                        await Task.Run(() => client.SubmitOpenConnectAuthFormResponse(_tag, challenge.ID, values));
                        if (client != _page._client || _activeChallengeId != challenge.ID) return;
                        _authGroup.Items.Clear();
                        _authGroup.Items.Add(VerifyingCard());
                    }
                    catch (Exception error)
                    {
                        submitting = false;
                        submitCard.IsBusy = false;
                        submitCard.IsEnabled = true;
                        foreach (var input in inputs) input.IsEnabled = true;
                        if (client == _page._client) _page.ShowError(error.Message);
                    }
                }

                foreach (var input in inputs)
                {
                    if (input is TextBox or PasswordBox)
                    {
                        input.KeyDown += async (_, args) =>
                        {
                            if (args.Key == VirtualKey.Enter)
                            {
                                args.Handled = true;
                                await SubmitAsync();
                            }
                        };
                    }
                }

                submitCard = ToolUI.ActionCard(challenge.Form.Fields.Length == 0 ? "Continue" : "Submit", onClick: async () => await SubmitAsync());
                _authGroup.Items.Add(submitCard);
                return;
            }

            _authGroup.Items.Add(VerifyingCard());
        }

        public override void Dispose() => _page.OpenConnectUpdated -= Refresh;
    }
}
