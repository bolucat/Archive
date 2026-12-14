using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Services;
using SFW.Settings;
using Windows.Networking.Connectivity;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    private sealed class DiagnosticResultRow
    {
        private readonly ProgressRing _spinner = new()
        {
            Width = 14,
            Height = 14,
            IsActive = false,
            Visibility = Visibility.Collapsed,
            VerticalAlignment = VerticalAlignment.Center,
        };
        private readonly TextBlock _value = new()
        {
            Text = "-",
            Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
            VerticalAlignment = VerticalAlignment.Center,
            IsTextSelectionEnabled = true,
            TextWrapping = TextWrapping.Wrap,
        };
        private readonly TextBlock _confidence = new()
        {
            Style = AppTheme.Style("CaptionTextBlockStyle"),
            VerticalAlignment = VerticalAlignment.Center,
            Visibility = Visibility.Collapsed,
        };

        public SettingsCard Card { get; }

        public DiagnosticResultRow(string title, string? glyph = null, bool mono = false)
        {
            if (mono) _value.FontFamily = new FontFamily("Cascadia Mono, Consolas");
            var right = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
                Children = { _spinner, _value, _confidence },
            };
            Card = ToolUI.KeyValueCard(title, "", customValue: right, glyph: glyph);
        }

        public void Set(string? text, bool active, Brush? brush = null, (string Label, StatusTone Tone)? confidence = null)
        {
            _spinner.IsActive = active;
            _spinner.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            _value.Text = string.IsNullOrEmpty(text) ? (active ? "" : "-") : text;
            _value.Visibility = _value.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
            _value.Foreground = brush ?? ToolUI.Brush("TextFillColorSecondaryBrush");
            if (confidence is { } c)
            {
                _confidence.Text = c.Label;
                _confidence.Foreground = ToolUI.ToneBrush(c.Tone);
                _confidence.Visibility = Visibility.Visible;
            }
            else
            {
                _confidence.Text = "";
                _confidence.Visibility = Visibility.Collapsed;
            }
        }
    }

    private sealed class NetworkQualityPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly ScrollViewer _scroll;
        private readonly TextBox _url = new()
        {
            Style = AppTheme.Style("SettingsTextBoxStyle"),
            Width = 260,
        };
        private readonly ToggleSwitch _serial = ToolUI.CreateToggle("Serial");
        private readonly ToggleSwitch _http3 = ToolUI.CreateToggle("HTTP/3");
        private readonly ComboBox _runtime = new()
        {
            Style = AppTheme.Style("SettingsComboBoxStyle"),
            Items = { "20 seconds", "30 seconds", "60 seconds" },
            MinWidth = 140,
        };
        private static readonly int[] RuntimeOptions = [20, 30, 60];
        private readonly TextBlock _outboundLabel = ToolUI.ValueText("Default");
        private readonly SettingsCard _outboundCard;
        private readonly SettingsCard _actionCard;
        private readonly StackPanel _resultsSection = new() { Visibility = Visibility.Collapsed };
        private readonly DiagnosticResultRow _idleRow = new("Idle latency", AppIcons.Timer);
        private readonly DiagnosticResultRow _downloadRow = new("Download", AppIcons.ArrowDownload);
        private readonly DiagnosticResultRow _downloadRpmRow = new("Download RPM", AppIcons.ArrowDown);
        private readonly DiagnosticResultRow _uploadRow = new("Upload", AppIcons.ArrowUpload);
        private readonly DiagnosticResultRow _uploadRpmRow = new("Upload RPM", AppIcons.ArrowUp);

        private string _selectedOutbound = "";
        private RunSession? _run;
        private bool _starting;
        private bool _hasProgress;
        private NetworkQualityProgress _lastProgress;

        public override UIElement View => _scroll;

        public NetworkQualityPage(ToolsPage page) : base("Network quality")
        {
            _page = page;
            AutomationProperties.SetName(_url, "URL");
            AutomationProperties.SetName(_runtime, "Max runtime");
            var savedUrl = page._preferences.Read("nq-config-url");
            _url.Text = savedUrl.Length > 0 ? savedUrl : Libbox.NetworkQualityDefaultConfigURL;
            _serial.IsOn = page._preferences.Read("nq-serial") == "true";
            _http3.IsOn = page._preferences.Read("nq-http3") == "true";
            _runtime.SelectedIndex = Array.IndexOf(RuntimeOptions,
                int.TryParse(page._preferences.Read("nq-runtime"), out var savedRuntime) ? savedRuntime : RuntimeOptions[0]);

            _url.TextChanged += (_, _) => _page._preferences.Write("nq-config-url", _url.Text.Trim());
            _serial.Toggled += (_, _) => _page._preferences.Write("nq-serial", _serial.IsOn);
            _http3.Toggled += (_, _) => _page._preferences.Write("nq-http3", _http3.IsOn);
            _runtime.SelectionChanged += (_, _) =>
                _page._preferences.Write("nq-runtime", SelectedRuntime().ToString());

            var configGroup = new SettingsGroup();
            configGroup.Items.Add(ToolUI.ControlCard("URL", _url));
            configGroup.Items.Add(ToolUI.ControlCard("Serial", _serial));
            configGroup.Items.Add(ToolUI.ControlCard("HTTP/3", _http3));
            configGroup.Items.Add(ToolUI.ControlCard("Max runtime", _runtime));
            _outboundCard = ToolUI.NavigationCard("Outbound", content: _outboundLabel, onClick: () =>
            {
                if (_run != null) return;
                _page.Push(new OutboundPickerPage(_page, _selectedOutbound, selected =>
                {
                    _selectedOutbound = selected;
                    _outboundLabel.Text = selected.Length == 0 ? "Default" : selected;
                }));
            });
            configGroup.Items.Add(_outboundCard);

            _actionCard = ToolUI.ActionCard("Start", AppIcons.Play, onClick: async () => await ToggleAsync());
            var actionGroup = new SettingsGroup();
            actionGroup.Items.Add(_actionCard);

            var resultsGroup = new SettingsGroup();
            resultsGroup.Items.Add(_idleRow.Card);
            resultsGroup.Items.Add(_downloadRow.Card);
            resultsGroup.Items.Add(_downloadRpmRow.Card);
            resultsGroup.Items.Add(_uploadRow.Card);
            resultsGroup.Items.Add(_uploadRpmRow.Card);
            _resultsSection.Children.Add(ToolUI.SectionHeading("Results"));
            _resultsSection.Children.Add(resultsGroup);

            var root = ToolUI.PageStack();
            root.Children.Add(ToolUI.SectionHeading("Configuration", first: true));
            root.Children.Add(configGroup);
            root.Children.Add(ToolUI.SectionHeading("Action"));
            root.Children.Add(actionGroup);
            root.Children.Add(_resultsSection);
            _scroll = ToolUI.PageScroll(root);

            _page.ClientUpdated += OnEnvironmentChanged;
            OnEnvironmentChanged();
        }

        private void OnEnvironmentChanged()
        {
            CancelRun();
            if (_page._client == null)
            {
                _selectedOutbound = "";
                _outboundLabel.Text = "Default";
            }
            _outboundCard.Visibility = _page._client != null ? Visibility.Visible : Visibility.Collapsed;
        }

        private void SetIdleAction()
        {
            _actionCard.Header = "Start";
            _actionCard.Glyph = AppIcons.Play;
            _actionCard.Style = AppTheme.Style("SettingsActionCardStyle");
        }

        private void SetCancelAction()
        {
            _actionCard.Header = "Cancel";
            _actionCard.Glyph = AppIcons.Stop;
            _actionCard.Style = AppTheme.Style("SettingsDestructiveCardStyle");
        }

        private void SetInputsEnabled(bool enabled)
        {
            _url.IsEnabled = enabled;
            _serial.IsEnabled = enabled;
            _http3.IsEnabled = enabled;
            _runtime.IsEnabled = enabled;
            _outboundCard.IsEnabled = enabled;
        }

        private async Task ToggleAsync()
        {
            if (_run != null)
            {
                CancelRun();
                return;
            }
            if (_starting) return;
            _starting = true;
            _actionCard.IsEnabled = false;
            try
            {
                var client = _page._client;
                if (NetworkInformation.GetInternetConnectionProfile()?.GetConnectionCost().NetworkCostType
                    is NetworkCostType.Fixed or NetworkCostType.Variable)
                {
                    var dialog = new ContentDialog
                    {
                        Title = "Metered connection",
                        Content = "This test may use a large amount of data.",
                        PrimaryButtonText = "Start",
                        CloseButtonText = "Cancel",
                        DefaultButton = ContentDialogButton.Primary,
                    };
                    if (await _page.ShowSessionDialogAsync(dialog) != ContentDialogResult.Primary || client != _page._client)
                        return;
                }
                var url = _url.Text.Trim();
                var duration = SelectedRuntime();
                var serial = _serial.IsOn;
                var http3 = _http3.IsOn;
                _page._preferences.Write("nq-config-url", url);
                _page._preferences.Write("nq-serial", serial);
                _page._preferences.Write("nq-http3", http3);
                _page._preferences.Write("nq-runtime", duration.ToString());

                _hasProgress = false;
                _lastProgress = default;
                _resultsSection.Visibility = Visibility.Visible;
                _idleRow.Set(null, active: true);
                _downloadRow.Set(null, active: false);
                _downloadRpmRow.Set(null, active: false);
                _uploadRow.Set(null, active: false);
                _uploadRpmRow.Set(null, active: false);

                SetInputsEnabled(false);
                SetCancelAction();
                _run = new RunSession(this, serial);
                _page._activities.Add(_run);
                _run.Start(client, url, _selectedOutbound, serial, duration, http3);
            }
            catch (Exception error)
            {
                CancelRun();
                _page.ShowError(error.Message);
            }
            finally
            {
                _starting = false;
                _actionCard.IsEnabled = true;
            }
        }

        private int SelectedRuntime() => RuntimeOptions[_runtime.SelectedIndex];

        private void CancelRun()
        {
            if (_run == null) return;
            _page._activities.Remove(_run);
            _run.Dispose();
            _run = null;
            SetInputsEnabled(true);
            SetIdleAction();
            if (_hasProgress)
            {
                ShowProgress(_lastProgress, _serial.IsOn);
            }
            else
            {
                _resultsSection.Visibility = Visibility.Collapsed;
            }
        }

        private void FinishRun()
        {
            if (_run != null)
            {
                _page._activities.Remove(_run);
                _run.Dispose();
                _run = null;
            }
            SetInputsEnabled(true);
            SetIdleAction();
        }

        private static (string Label, StatusTone Tone) ConfidenceLabel(int accuracy) => accuracy switch
        {
            Libbox.NetworkQualityAccuracyHigh => ("Confidence high", StatusTone.Good),
            Libbox.NetworkQualityAccuracyMedium => ("Confidence medium", StatusTone.Caution),
            _ => ("Confidence low", StatusTone.Bad),
        };

        private void ShowProgress(NetworkQualityProgress p, bool serial)
        {
            _hasProgress = true;
            _lastProgress = p;
            var running = _run != null;
            var dlActive = running && ((!serial && p.Phase >= Libbox.NetworkQualityPhaseDownload && p.Phase < Libbox.NetworkQualityPhaseDone) || p.Phase == Libbox.NetworkQualityPhaseDownload);
            var ulActive = running && ((!serial && p.Phase >= Libbox.NetworkQualityPhaseDownload && p.Phase < Libbox.NetworkQualityPhaseDone) || p.Phase == Libbox.NetworkQualityPhaseUpload);
            _idleRow.Set(p.IdleLatencyMs > 0 ? $"{p.IdleLatencyMs} ms" : null, running && p.Phase == Libbox.NetworkQualityPhaseIdle);
            _downloadRow.Set(p.DownloadCapacity > 0 ? Libbox.FormatBitrate(p.DownloadCapacity) : null, dlActive);
            _downloadRpmRow.Set(p.DownloadRPM > 0 ? p.DownloadRPM.ToString() : null, dlActive);
            _uploadRow.Set(p.UploadCapacity > 0 ? Libbox.FormatBitrate(p.UploadCapacity) : null, ulActive);
            _uploadRpmRow.Set(p.UploadRPM > 0 ? p.UploadRPM.ToString() : null, ulActive);
        }

        private void ShowFinal(NetworkQualityResult r)
        {
            _hasProgress = true;
            _idleRow.Set(r.IdleLatencyMs > 0 ? $"{r.IdleLatencyMs} ms" : null, false);
            _downloadRow.Set(r.DownloadCapacity > 0 ? Libbox.FormatBitrate(r.DownloadCapacity) : null, false,
                confidence: r.DownloadCapacity > 0 ? ConfidenceLabel(r.DownloadCapacityAccuracy) : null);
            _downloadRpmRow.Set(r.DownloadRPM > 0 ? r.DownloadRPM.ToString() : null, false,
                confidence: r.DownloadRPM > 0 ? ConfidenceLabel(r.DownloadRPMAccuracy) : null);
            _uploadRow.Set(r.UploadCapacity > 0 ? Libbox.FormatBitrate(r.UploadCapacity) : null, false,
                confidence: r.UploadCapacity > 0 ? ConfidenceLabel(r.UploadCapacityAccuracy) : null);
            _uploadRpmRow.Set(r.UploadRPM > 0 ? r.UploadRPM.ToString() : null, false,
                confidence: r.UploadRPM > 0 ? ConfidenceLabel(r.UploadRPMAccuracy) : null);
            FinishRun();
        }

        public override void Dispose()
        {
            CancelRun();
            _page.ClientUpdated -= OnEnvironmentChanged;
        }

        private sealed class RunSession(NetworkQualityPage owner, bool serial) : ToolSession, INetworkQualityTestHandler
        {
            public void Start(CommandClient? client, string url, string outbound, bool serialMode, int duration, bool http3)
            {
                if (client != null)
                    _ = StartAsync(() => client.StartNetworkQualityTest(url, outbound, serialMode, duration, http3, this)!, s => s.Close());
                else
                    _ = StartAsync(() =>
                    {
                        var local = Libbox.NewNetworkQualityTest()!;
                        local.Start(url, serialMode, duration, http3, this);
                        return local;
                    }, s => s.Cancel());
            }

            public void OnProgress(NetworkQualityProgress p) => Post(() => owner.ShowProgress(p, serial));
            public void OnResult(NetworkQualityResult result) => Post(() => owner.ShowFinal(result));
            public override void OnError(string message) => Post(() =>
            {
                owner.CancelRun();
                owner._page.ShowError(message);
            });
        }
    }

    private sealed class StunTestPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly ScrollViewer _scroll;
        private readonly TextBox _server = new()
        {
            Style = AppTheme.Style("SettingsTextBoxStyle"),
            Width = 260,
        };
        private readonly TextBlock _outboundLabel = ToolUI.ValueText("Default");
        private readonly SettingsCard _outboundCard;
        private readonly SettingsCard _actionCard;
        private readonly StackPanel _resultsSection = new() { Visibility = Visibility.Collapsed };
        private readonly DiagnosticResultRow _addrRow = new("External address", AppIcons.Globe, mono: true);
        private readonly DiagnosticResultRow _latencyRow = new("Latency", AppIcons.Timer);
        private readonly DiagnosticResultRow _mappingRow = new("NAT mapping", AppIcons.ArrowRouting);
        private readonly DiagnosticResultRow _filteringRow = new("NAT filtering", AppIcons.Filter);
        private readonly SettingsCard _unsupportedCard;

        private string _selectedOutbound = "";
        private RunSession? _run;
        private bool _hasProgress;
        private STUNTestProgress _lastProgress;

        public override UIElement View => _scroll;

        public StunTestPage(ToolsPage page) : base("STUN test")
        {
            _page = page;
            AutomationProperties.SetName(_server, "Server");
            var savedServer = page._preferences.Read("stun-server");
            _server.Text = savedServer.Length > 0 ? savedServer : Libbox.STUNDefaultServer;
            _server.TextChanged += (_, _) => _page._preferences.Write("stun-server", _server.Text.Trim());

            var configGroup = new SettingsGroup();
            configGroup.Items.Add(ToolUI.ControlCard("Server", _server));
            _outboundCard = ToolUI.NavigationCard("Outbound", content: _outboundLabel, onClick: () =>
            {
                if (_run != null) return;
                _page.Push(new OutboundPickerPage(_page, _selectedOutbound, selected =>
                {
                    _selectedOutbound = selected;
                    _outboundLabel.Text = selected.Length == 0 ? "Default" : selected;
                }));
            });
            configGroup.Items.Add(_outboundCard);

            _actionCard = ToolUI.ActionCard("Start", AppIcons.Play, onClick: Toggle);
            var actionGroup = new SettingsGroup();
            actionGroup.Items.Add(_actionCard);

            _unsupportedCard = ToolUI.KeyValueCard("NAT type detection", "Not supported by server", glyph: AppIcons.Warning);
            _unsupportedCard.Visibility = Visibility.Collapsed;
            var resultsGroup = new SettingsGroup();
            resultsGroup.Items.Add(_addrRow.Card);
            resultsGroup.Items.Add(_latencyRow.Card);
            resultsGroup.Items.Add(_mappingRow.Card);
            resultsGroup.Items.Add(_filteringRow.Card);
            resultsGroup.Items.Add(_unsupportedCard);
            _resultsSection.Children.Add(ToolUI.SectionHeading("Results"));
            _resultsSection.Children.Add(resultsGroup);

            var root = ToolUI.PageStack();
            root.Children.Add(ToolUI.SectionHeading("Configuration", first: true));
            root.Children.Add(configGroup);
            root.Children.Add(ToolUI.SectionHeading("Action"));
            root.Children.Add(actionGroup);
            root.Children.Add(_resultsSection);
            _scroll = ToolUI.PageScroll(root);

            _page.ClientUpdated += OnEnvironmentChanged;
            OnEnvironmentChanged();
        }

        private void OnEnvironmentChanged()
        {
            CancelRun();
            if (_page._client == null)
            {
                _selectedOutbound = "";
                _outboundLabel.Text = "Default";
            }
            _outboundCard.Visibility = _page._client != null ? Visibility.Visible : Visibility.Collapsed;
        }

        private void SetIdleAction()
        {
            _actionCard.Header = "Start";
            _actionCard.Glyph = AppIcons.Play;
            _actionCard.Style = AppTheme.Style("SettingsActionCardStyle");
        }

        private void SetCancelAction()
        {
            _actionCard.Header = "Cancel";
            _actionCard.Glyph = AppIcons.Stop;
            _actionCard.Style = AppTheme.Style("SettingsDestructiveCardStyle");
        }

        private void SetInputsEnabled(bool enabled)
        {
            _server.IsEnabled = enabled;
            _outboundCard.IsEnabled = enabled;
        }

        private void Toggle()
        {
            if (_run != null)
            {
                CancelRun();
                return;
            }
            var server = _server.Text.Trim();
            _page._preferences.Write("stun-server", server);
            _hasProgress = false;
            _lastProgress = default;
            _resultsSection.Visibility = Visibility.Visible;
            _unsupportedCard.Visibility = Visibility.Collapsed;
            _mappingRow.Card.Visibility = Visibility.Visible;
            _filteringRow.Card.Visibility = Visibility.Visible;
            _addrRow.Set(null, active: true);
            _latencyRow.Set(null, active: true);
            _mappingRow.Set(null, active: false);
            _filteringRow.Set(null, active: false);

            SetInputsEnabled(false);
            SetCancelAction();
            _run = new RunSession(this);
            _page._activities.Add(_run);
            _run.Start(_page._client, server, _selectedOutbound);
        }

        private void CancelRun()
        {
            if (_run == null) return;
            _page._activities.Remove(_run);
            _run.Dispose();
            _run = null;
            SetInputsEnabled(true);
            SetIdleAction();
            if (_hasProgress)
            {
                ShowProgress(_lastProgress);
            }
            else
            {
                _resultsSection.Visibility = Visibility.Collapsed;
            }
        }

        private void FinishRun()
        {
            if (_run != null)
            {
                _page._activities.Remove(_run);
                _run.Dispose();
                _run = null;
            }
            SetInputsEnabled(true);
            SetIdleAction();
        }

        private static Brush? NatMappingBrush(int value) => value switch
        {
            Libbox.NATMappingEndpointIndependent => ToolUI.ToneBrush(StatusTone.Good),
            Libbox.NATMappingAddressDependent => ToolUI.ToneBrush(StatusTone.Caution),
            Libbox.NATMappingAddressAndPortDependent => ToolUI.ToneBrush(StatusTone.Bad),
            _ => null,
        };

        private static Brush? NatFilteringBrush(int value) => value switch
        {
            Libbox.NATFilteringEndpointIndependent => ToolUI.ToneBrush(StatusTone.Good),
            Libbox.NATFilteringAddressDependent => ToolUI.ToneBrush(StatusTone.Caution),
            Libbox.NATFilteringAddressAndPortDependent => ToolUI.ToneBrush(StatusTone.Bad),
            _ => null,
        };

        private void ShowProgress(STUNTestProgress p)
        {
            _hasProgress = true;
            _lastProgress = p;
            var running = _run != null;
            _addrRow.Set(p.ExternalAddr.Length > 0 ? p.ExternalAddr : null, running && p.Phase == Libbox.STUNPhaseBinding);
            _latencyRow.Set(p.LatencyMs > 0 ? $"{p.LatencyMs} ms" : null, running && p.Phase == Libbox.STUNPhaseBinding);
            _mappingRow.Set(p.NATMapping > 0 ? Libbox.FormatNATMapping(p.NATMapping) : null,
                running && p.Phase == Libbox.STUNPhaseNATMapping, NatMappingBrush(p.NATMapping));
            _filteringRow.Set(p.NATFiltering > 0 ? Libbox.FormatNATFiltering(p.NATFiltering) : null,
                running && p.Phase == Libbox.STUNPhaseNATFiltering, NatFilteringBrush(p.NATFiltering));
        }

        private void ShowFinal(STUNTestResult r)
        {
            _hasProgress = true;
            _addrRow.Set(r.ExternalAddr.Length > 0 ? r.ExternalAddr : null, false);
            _latencyRow.Set(r.LatencyMs > 0 ? $"{r.LatencyMs} ms" : null, false);
            if (!r.NATTypeSupported)
            {
                _mappingRow.Card.Visibility = Visibility.Collapsed;
                _filteringRow.Card.Visibility = Visibility.Collapsed;
                _unsupportedCard.Visibility = Visibility.Visible;
            }
            else
            {
                _mappingRow.Card.Visibility = Visibility.Visible;
                _filteringRow.Card.Visibility = Visibility.Visible;
                _unsupportedCard.Visibility = Visibility.Collapsed;
                _mappingRow.Set(r.NATMapping > 0 ? Libbox.FormatNATMapping(r.NATMapping) : null, false, NatMappingBrush(r.NATMapping));
                _filteringRow.Set(r.NATFiltering > 0 ? Libbox.FormatNATFiltering(r.NATFiltering) : null, false, NatFilteringBrush(r.NATFiltering));
            }
            FinishRun();
        }

        public override void Dispose()
        {
            CancelRun();
            _page.ClientUpdated -= OnEnvironmentChanged;
        }

        private sealed class RunSession(StunTestPage owner) : ToolSession, ISTUNTestHandler
        {
            public void Start(CommandClient? client, string server, string outbound)
            {
                if (client != null)
                    _ = StartAsync(() => client.StartSTUNTest(server, outbound, this)!, s => s.Close());
                else
                    _ = StartAsync(() =>
                    {
                        var local = Libbox.NewSTUNTest()!;
                        local.Start(server, this);
                        return local;
                    }, s => s.Cancel());
            }

            public void OnProgress(STUNTestProgress p) => Post(() => owner.ShowProgress(p));
            public void OnResult(STUNTestResult result) => Post(() => owner.ShowFinal(result));
            public override void OnError(string message) => Post(() =>
            {
                owner.CancelRun();
                owner._page.ShowError(message);
            });
        }
    }

    private sealed class OutboundPickerPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _selected;
        private readonly Action<string> _onSelect;
        private readonly ScrollViewer _scroll;
        private readonly TextBox _search = new() { PlaceholderText = "Search", Margin = new Thickness(0, 0, 0, 12) };
        private readonly SettingsGroup _group = new();
        private readonly CommandSubscription _subscription;
        private OutboundGroupItem[] _outbounds = [];

        public override UIElement View => _scroll;

        public OutboundPickerPage(ToolsPage page, string selected, Action<string> onSelect) : base("Outbound")
        {
            _page = page;
            _selected = selected;
            _onSelect = onSelect;

            var stack = ToolUI.PageStack();
            stack.Children.Add(_search);
            stack.Children.Add(_group);
            _scroll = ToolUI.PageScroll(stack);

            _search.TextChanged += (_, _) => Refresh();
            _page.ClientUpdated += OnClientUpdated;
            _subscription = new CommandSubscription(page._runtime, Libbox.CommandOutbounds);
            _subscription.Outbounds += items =>
            {
                _outbounds = items;
                Refresh();
            };
            _subscription.Restart();
            Refresh();
        }

        private void OnClientUpdated()
        {
            if (_page._client == null) _page.PopIfCurrent(this);
        }

        private void Refresh()
        {
            var query = _search.Text.Trim();
            _group.Items.Clear();

            var defaultCard = new SettingsCard
            {
                IsClickEnabled = true,
                Header = "Default",
                Content = _selected.Length == 0
                    ? AppIcons.Create(AppIcons.Checkmark, 14, ToolUI.ToneBrush(StatusTone.Accent))
                    : null,
            };
            defaultCard.Click += (_, _) => Choose("");
            _group.Items.Add(defaultCard);

            foreach (var item in _outbounds)
            {
                var displayType = Libbox.ProxyDisplayType(item.Type);
                if (query.Length > 0 &&
                    !item.Tag.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !displayType.Contains(query, StringComparison.OrdinalIgnoreCase))
                    continue;
                var right = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 10,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                if (item.URLTestDelay > 0)
                {
                    var tone = item.URLTestDelay switch
                    {
                        < 800 => StatusTone.Good,
                        < 1500 => StatusTone.Caution,
                        _ => StatusTone.Bad,
                    };
                    right.Children.Add(new TextBlock
                    {
                        Text = $"{item.URLTestDelay} ms",
                        Foreground = ToolUI.ToneBrush(tone),
                        Style = AppTheme.Style("CaptionTextBlockStyle"),
                        VerticalAlignment = VerticalAlignment.Center,
                    });
                }
                if (item.Tag == _selected)
                {
                    var check = AppIcons.Create(AppIcons.Checkmark, 14, ToolUI.ToneBrush(StatusTone.Accent));
                    check.VerticalAlignment = VerticalAlignment.Center;
                    right.Children.Add(check);
                }
                var tag = item.Tag;
                var card = new SettingsCard
                {
                    IsClickEnabled = true,
                    Header = tag,
                    Description = displayType,
                    Content = right.Children.Count > 0 ? right : null,
                };
                card.Click += (_, _) => Choose(tag);
                _group.Items.Add(card);
            }
        }

        private void Choose(string tag)
        {
            _onSelect(tag);
            _page.PopIfCurrent(this);
        }

        public override void Dispose()
        {
            _subscription.Dispose();
            _page.ClientUpdated -= OnClientUpdated;
        }
    }
}
