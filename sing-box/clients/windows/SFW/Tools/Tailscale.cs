using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Profiles;
using SFW.Settings;
using SFW.Terminal;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Storage;
using Ellipse = Microsoft.UI.Xaml.Shapes.Ellipse;
using Polyline = Microsoft.UI.Xaml.Shapes.Polyline;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    private static StatusTone TailscaleStateTone(string state) => state switch
    {
        "Running" => StatusTone.Good,
        "NeedsLogin" or "NeedsMachineAuth" => StatusTone.Caution,
        "Starting" => StatusTone.Caution,
        _ => StatusTone.Neutral,
    };

    private TailscaleEndpointStatus? FindTailscaleEndpoint(string tag)
    {
        foreach (var endpoint in _tailscaleEndpoints)
            if (endpoint.EndpointTag == tag) return endpoint;
        return null;
    }

    private sealed class TailscaleEndpointPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly ScrollViewer _scroll;
        private readonly StackPanel _root;
        private readonly SettingsGroup _statusGroup = new();

        private readonly Ellipse _stateDot = ToolUI.StatusDot(StatusTone.Neutral);
        private readonly TextBlock _stateText = new()
        {
            Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        private readonly TextBlock _selfName = ToolUI.ValueText();
        private readonly SettingsCard _selfCard;
        private readonly TextBlock _exitNodeName = ToolUI.ValueText();
        private readonly SettingsCard _exitNodeCard;
        private readonly ContentPresenter _taildropAccessory = new() { VerticalAlignment = VerticalAlignment.Center };
        private readonly SettingsCard _taildropCard;
        private readonly SettingsCard _authUrlCard;
        private readonly SettingsCard _authQrCard;
        private readonly SettingsCard _reauthCard;

        private readonly StackPanel _groupsHost = new() { Spacing = 0 };
        private readonly Dictionary<long, PeerGroupSection> _groups = [];
        private string _authUrl = "";
        private string _selfStableId = "";

        public override UIElement View => _scroll;

        public TailscaleEndpointPage(ToolsPage page, string tag)
            : base(page._tailscaleEndpoints.Length > 1 && tag.Length > 0 ? $"Tailscale: {tag}" : "Tailscale")
        {
            _page = page;
            _tag = tag;
            _root = ToolUI.PageStack();

            _root.Children.Add(ToolUI.SectionHeading("Status", first: true));
            var stateValue = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { _stateDot, _stateText },
            };
            _statusGroup.Items.Add(ToolUI.KeyValueCard("State", "", customValue: stateValue, glyph: AppIcons.Pulse));

            _selfCard = ToolUI.NavigationCard("This device", AppIcons.Desktop, content: _selfName, onClick: () =>
            {
                if (_selfStableId.Length > 0)
                    _page.Push(new TailscalePeerPage(_page, _tag, _selfStableId, isSelf: true));
            });
            _selfCard.Visibility = Visibility.Collapsed;
            _statusGroup.Items.Add(_selfCard);

            _exitNodeCard = ToolUI.NavigationCard("Exit node", AppIcons.GlobeArrowForward, content: _exitNodeName,
                onClick: () => _page.Push(new TailscaleExitNodePage(_page, _tag)));
            _exitNodeCard.Visibility = Visibility.Collapsed;
            _statusGroup.Items.Add(_exitNodeCard);

            _taildropCard = ToolUI.NavigationCard("Taildrop", AppIcons.ArrowSwap, content: _taildropAccessory,
                onClick: () => _page.Push(new TaildropInboxPage(_page, _tag)));
            _taildropCard.Visibility = Visibility.Collapsed;
            _statusGroup.Items.Add(_taildropCard);

            _authUrlCard = ToolUI.ActionCard("Open auth URL", AppIcons.Open, onClick: async () =>
            {
                if (_authUrl.Length == 0) return;
                try { await OpenUrlAsync(_authUrl); }
                catch (Exception error) { _page.ShowError(error.Message); }
            });
            _authUrlCard.Visibility = Visibility.Collapsed;
            _statusGroup.Items.Add(_authUrlCard);

            _authQrCard = ToolUI.ActionCard("Show auth URL QR code", AppIcons.QrCode, onClick: async () =>
            {
                if (_authUrl.Length == 0) return;
                try { await ProfileShare.ShowLinkAsync(_page.XamlRoot, _authUrl, "Auth URL"); }
                catch (Exception error) { _page.ShowError(error.Message); }
            });
            _authQrCard.Visibility = Visibility.Collapsed;
            _statusGroup.Items.Add(_authQrCard);

            SettingsCard? reauthCard = null;
            reauthCard = ToolUI.ActionCard("Reauthenticate", AppIcons.Key, onClick: async () =>
            {
                if (_page._client is not { } client) return;
                reauthCard!.IsEnabled = false;
                reauthCard.IsBusy = true;
                try { await Task.Run(() => client.TailscaleReauthenticate(_tag)); }
                catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
                finally
                {
                    reauthCard.IsBusy = false;
                    reauthCard.IsEnabled = true;
                }
            });
            _reauthCard = reauthCard;
            _reauthCard.Visibility = Visibility.Collapsed;
            _statusGroup.Items.Add(_reauthCard);

            _root.Children.Add(_statusGroup);
            _root.Children.Add(_groupsHost);
            _scroll = ToolUI.PageScroll(_root);

            _page.TailscaleUpdated += Refresh;
            _page.TaildropSendsUpdated += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (_page.FindTailscaleEndpoint(_tag) is not { } endpoint)
            {
                _page.PopIfCurrent(this);
                return;
            }
            Title = _page._tailscaleEndpoints.Length > 1 && _tag.Length > 0 ? $"Tailscale: {_tag}" : "Tailscale";
            var running = endpoint.BackendState == "Running";
            _stateDot.Fill = ToolUI.ToneBrush(TailscaleStateTone(endpoint.BackendState));
            _stateText.Text = endpoint.StateText;

            if (running && endpoint.HasLocalPeer)
            {
                _selfStableId = endpoint.LocalPeer.StableID;
                _selfName.Text = SshTarget.PeerName(endpoint.LocalPeer);
                _selfCard.Visibility = Visibility.Visible;
            }
            else
            {
                _selfStableId = "";
                _selfCard.Visibility = Visibility.Collapsed;
            }

            var hasExitCandidates = endpoint.UserGroups.SelectMany(g => g.Peers)
                .Any(p => p.ExitNodeOption && (!endpoint.HasLocalPeer || p.StableID != endpoint.LocalPeer.StableID));
            if (running && (hasExitCandidates || endpoint.HasExitNode))
            {
                _exitNodeName.Text = endpoint.HasExitNode ? SshTarget.PeerName(endpoint.ExitNode) : "Disabled";
                _exitNodeCard.Visibility = Visibility.Visible;
            }
            else
            {
                _exitNodeCard.Visibility = Visibility.Collapsed;
            }

            var supportsTaildrop = _page._status?.SupportsTaildrop == true;
            var hasSendSessions = _page.HasTaildropSends(_tag);
            var pending = endpoint.WaitingFileCount + endpoint.ReceivingFileCount;
            if (running && supportsTaildrop && (pending > 0 || hasSendSessions))
            {
                _taildropAccessory.Content = _page.HasFailedTaildropSends(_tag)
                    ? ToolUI.BadgePill("!", StatusTone.Bad)
                    : endpoint.WaitingFileCount > 0
                        ? ToolUI.ValueText(endpoint.WaitingFileCount.ToString())
                        : endpoint.ReceivingFileCount > 0
                            ? ToolUI.ValueText("Receive")
                            : _page.IsSendingTaildrop(_tag)
                                ? ToolUI.ValueText("Send")
                                : null;
                _taildropCard.Visibility = Visibility.Visible;
            }
            else
            {
                _taildropCard.Visibility = Visibility.Collapsed;
            }

            _authUrl = endpoint.AuthURL;
            var hasAuthUrl = _authUrl.Length > 0;
            _authUrlCard.Visibility = hasAuthUrl ? Visibility.Visible : Visibility.Collapsed;
            _authQrCard.Visibility = hasAuthUrl ? Visibility.Visible : Visibility.Collapsed;

            _reauthCard.Visibility = _page._status?.SupportsReauthentication == true &&
                !endpoint.KeyAuth && !hasAuthUrl && endpoint.BackendState == "NeedsLogin"
                ? Visibility.Visible : Visibility.Collapsed;

            SyncGroups(endpoint, running, supportsTaildrop);
        }

        private void SyncGroups(TailscaleEndpointStatus endpoint, bool running, bool supportsTaildrop)
        {
            if (!running)
            {
                _groups.Clear();
                _groupsHost.Children.Clear();
                return;
            }
            var activeGroups = new HashSet<long>();
            var groupIndex = 0;
            foreach (var group in endpoint.UserGroups)
            {
                if (group.Peers.Length == 0) continue;
                activeGroups.Add(group.UserID);
                if (!_groups.TryGetValue(group.UserID, out var section))
                {
                    section = new PeerGroupSection(_page, _tag);
                    _groups.Add(group.UserID, section);
                    _groupsHost.Children.Insert(Math.Min(groupIndex, _groupsHost.Children.Count), section.View);
                }
                else
                {
                    var currentIndex = _groupsHost.Children.IndexOf(section.View);
                    if (currentIndex != groupIndex)
                    {
                        _groupsHost.Children.Remove(section.View);
                        _groupsHost.Children.Insert(Math.Min(groupIndex, _groupsHost.Children.Count), section.View);
                    }
                }
                section.Update(endpoint, group, supportsTaildrop);
                groupIndex++;
            }
            foreach (var id in _groups.Keys.Where(id => !activeGroups.Contains(id)).ToArray())
            {
                _groupsHost.Children.Remove(_groups[id].View);
                _groups.Remove(id);
            }
        }

        public override void Dispose()
        {
            _page.TailscaleUpdated -= Refresh;
            _page.TaildropSendsUpdated -= Refresh;
        }
    }

    private sealed class PeerGroupSection
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly TextBlock _heading;
        private readonly SettingsGroup _group = new();
        private readonly Dictionary<string, PeerListRow> _rows = [];

        public StackPanel View { get; }

        public PeerGroupSection(ToolsPage page, string tag)
        {
            _page = page;
            _tag = tag;
            _heading = ToolUI.SectionHeading("");
            View = new StackPanel { Children = { _heading, _group } };
        }

        public void Update(TailscaleEndpointStatus endpoint, TailscaleUserGroup group, bool supportsTaildrop)
        {
            _heading.Text = group.DisplayName.Length > 0 ? group.DisplayName : group.LoginName;
            var active = new HashSet<string>();
            foreach (var peer in group.Peers)
            {
                active.Add(peer.StableID);
                var isLocal = endpoint.HasLocalPeer && peer.StableID == endpoint.LocalPeer.StableID;
                var canSend = supportsTaildrop && !isLocal && peer.Online && peer.CanReceiveFiles && endpoint.CanShareFiles;
                if (!_rows.TryGetValue(peer.StableID, out var row))
                {
                    row = new PeerListRow(_page, _tag, peer.StableID);
                    _rows.Add(peer.StableID, row);
                    _group.Items.Add(row.Card);
                }
                row.Update(peer, isLocal, canSend);
            }
            foreach (var id in _rows.Keys.Where(id => !active.Contains(id)).ToArray())
            {
                _group.Items.Remove(_rows[id].Card);
                _rows.Remove(id);
            }
        }
    }

    private sealed class PeerListRow
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly string _stableId;
        private readonly Ellipse _dot = ToolUI.StatusDot(StatusTone.Neutral);
        private readonly TextBlock _name = new() { TextTrimming = TextTrimming.CharacterEllipsis };
        private readonly TextBlock _ip = new() { Style = AppTheme.Style("DetailStyle") };
        private readonly StackPanel _badges = new() { Orientation = Orientation.Horizontal, Spacing = 4, Visibility = Visibility.Collapsed };
        private TailscalePeer _peer;
        private bool _isLocal;
        private bool _canSend;
        private bool _canSsh;
        private string _badgeSignature = "";

        public SettingsCard Card { get; }

        public PeerListRow(ToolsPage page, string tag, string stableId)
        {
            _page = page;
            _tag = tag;
            _stableId = stableId;

            var textStack = new StackPanel
            {
                Spacing = 2,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { _name, _ip, _badges },
            };
            var content = new Grid
            {
                ColumnSpacing = 12,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                },
                Children = { _dot, textStack },
            };
            Grid.SetColumn(textStack, 1);

            Card = new SettingsCard
            {
                Style = AppTheme.Style("SettingsNavigationCardStyle"),
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                AllowDrop = true,
                Content = content,
            };
            Card.Click += (_, _) => _page.Push(new TailscalePeerPage(_page, _tag, _stableId, _isLocal));
            Card.ContextRequested += (_, args) =>
            {
                if (!_canSsh) return;
                var connect = new MenuFlyoutItem
                {
                    Text = "Connect via SSH",
                    Icon = AppIcons.Create(AppIcons.WindowConsole),
                };
                connect.Click += (_, _) => _page.ConnectViaSsh(_tag, _peer);
                var menu = new MenuFlyout { Items = { connect } };
                if (args.TryGetPosition(Card, out var point))
                    menu.ShowAt(Card, new FlyoutShowOptions { Position = point });
                else
                    menu.ShowAt(Card);
                args.Handled = true;
            };
            Card.DragOver += (_, args) =>
            {
                if (!_canSend || !args.DataView.Contains(StandardDataFormats.StorageItems)) return;
                args.AcceptedOperation = DataPackageOperation.Copy;
                args.DragUIOverride.Caption = $"Send to {SshTarget.PeerName(_peer)}";
                args.DragUIOverride.IsCaptionVisible = true;
            };
            Card.Drop += async (_, args) =>
            {
                if (!_canSend || _page._client is not { } client ||
                    !args.DataView.Contains(StandardDataFormats.StorageItems)) return;
                var items = await args.DataView.GetStorageItemsAsync();
                var paths = items.OfType<StorageFile>().Select(file => file.Path).Where(p => p.Length > 0).ToArray();
                if (paths.Length == 0 || client != _page._client) return;
                _page.StartTaildropSend(_tag, _peer.StableID, SshTarget.PeerName(_peer), paths, openInbox: true);
            };
        }

        public void Update(TailscalePeer peer, bool isLocal, bool canSend)
        {
            _peer = peer;
            _isLocal = isLocal;
            _canSend = canSend;
            _canSsh = !isLocal && peer.Online && peer.SSHHostKeys.Length > 0 && peer.TailscaleIPs.Length > 0;
            _dot.Fill = ToolUI.ToneBrush(peer.Online ? StatusTone.Good : StatusTone.Neutral);
            var displayName = SshTarget.PeerName(peer);
            _name.Text = displayName;
            AutomationProperties.SetName(Card, displayName);
            var firstIp = peer.TailscaleIPs.FirstOrDefault() ?? "";
            _ip.Text = firstIp;
            _ip.Visibility = firstIp.Length > 0 ? Visibility.Visible : Visibility.Collapsed;

            var badges = BuildPeerBadges(peer);
            var sig = string.Join("|", badges.Select(b => $"{b.Text}:{(int)b.Tone}"));
            if (sig != _badgeSignature)
            {
                _badgeSignature = sig;
                _badges.Children.Clear();
                foreach (var (text, tone) in badges) _badges.Children.Add(ToolUI.BadgePill(text, tone));
                _badges.Visibility = badges.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private static List<(string Text, StatusTone Tone)> BuildPeerBadges(TailscalePeer peer)
        {
            var result = new List<(string, StatusTone)>();
            if (!peer.Online) return result;
            if (peer.ShareeNode) result.Add(("Shared in", StatusTone.Bad));
            if (peer.ExitNodeOption) result.Add(("Exit node", StatusTone.Accent));
            if (peer.Expired)
            {
                result.Add(("Expired", StatusTone.Bad));
            }
            else if (peer.KeyExpiry > 0)
            {
                var remaining = DateTimeOffset.FromUnixTimeSeconds(peer.KeyExpiry) - DateTimeOffset.Now;
                if (remaining <= TimeSpan.FromDays(30))
                    result.Add(($"Expires {ToolUI.FormatRelativeTime(peer.KeyExpiry)}", StatusTone.Neutral));
            }
            else
            {
                result.Add(("Key expiry disabled", StatusTone.Neutral));
            }
            if (peer.SSHHostKeys.Length > 0) result.Add(("SSH", StatusTone.Good));
            return result;
        }
    }

    private sealed class TailscalePeerPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly string _stableId;
        private readonly bool _isSelf;
        private readonly ScrollViewer _scroll;
        private readonly StackPanel _root;

        private readonly Ellipse _statusDot = ToolUI.StatusDot(StatusTone.Neutral, size: 6);
        private readonly TextBlock _statusText = new()
        {
            Style = AppTheme.Style("CaptionTextBlockStyle"),
            Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
            VerticalAlignment = VerticalAlignment.Center,
        };

        private readonly StackPanel _networkSection = new();
        private readonly SettingsGroup _networkGroup = new();
        private readonly TextBlock _addressesHeading;
        private readonly SettingsGroup _addressesGroup = new();
        private readonly SettingsGroup _detailsGroup = new();

        private readonly StackPanel _pingSection = new();
        private readonly SettingsGroup _pingGroup = new();
        private readonly Button _pingButton;
        private readonly FontIcon _pingButtonIcon = AppIcons.Create(AppIcons.Play, 14);
        private readonly PingSparkline _sparkline = new();
        private readonly SettingsCard _sparklineCard;
        private readonly List<double> _latencyHistory = [];
        private PingSession? _ping;
        private bool _pingHasResult;
        private TailscalePingResult _lastPing;

        private readonly StackPanel _taildropSection = new();
        private TailscalePeer _peer;
        private string _addressesSignature = "";
        private string _networkSignature = "";
        private string _detailsSignature = "";

        public override UIElement View => _scroll;

        public TailscalePeerPage(ToolsPage page, string tag, string stableId, bool isSelf) : base("")
        {
            _page = page;
            _tag = tag;
            _stableId = stableId;
            _isSelf = isSelf;
            _root = ToolUI.PageStack();

            _root.Children.Add(new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                Margin = new Thickness(1, 0, 0, 12),
                Children = { _statusDot, _statusText },
            });

            _networkSection.Visibility = Visibility.Collapsed;
            _networkSection.Children.Add(ToolUI.SectionHeading("Network", first: true));
            _networkSection.Children.Add(_networkGroup);
            _root.Children.Add(_networkSection);

            _addressesHeading = ToolUI.SectionHeading("Tailscale addresses", first: true);
            _root.Children.Add(_addressesHeading);
            _root.Children.Add(_addressesGroup);

            _pingButton = new Button
            {
                Style = AppTheme.Style("SettingsIconButtonStyle"),
                Content = _pingButtonIcon,
            };
            AutomationProperties.SetName(_pingButton, "Ping");
            ToolTipService.SetToolTip(_pingButton, "Ping");
            _pingButton.Click += (_, _) => TogglePing();
            var pingHeader = new Grid
            {
                Margin = new Thickness(1, 20, 0, 6),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = GridLength.Auto },
                },
                Children =
                {
                    new TextBlock
                    {
                        Text = "Ping",
                        Style = AppTheme.Style("BodyStrongTextBlockStyle"),
                        VerticalAlignment = VerticalAlignment.Center,
                    },
                    _pingButton,
                },
            };
            Grid.SetColumn(_pingButton, 1);
            _sparklineCard = new SettingsCard
            {
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Content = _sparkline.View,
            };
            _pingSection.Visibility = Visibility.Collapsed;
            _pingSection.Children.Add(pingHeader);
            _pingSection.Children.Add(_pingGroup);
            _root.Children.Add(_pingSection);

            BuildTaildropZone();
            _taildropSection.Visibility = Visibility.Collapsed;
            _root.Children.Add(_taildropSection);

            _root.Children.Add(ToolUI.SectionHeading("Details"));
            _root.Children.Add(_detailsGroup);

            _scroll = ToolUI.PageScroll(_root);
            RenderPing();
            _page.TailscaleUpdated += Refresh;
            SshTarget.OptionsSaved += Refresh;
            Refresh();
        }

        private static SettingsCard AddressCard(string address, string label) => new()
        {
            Header = address,
            Description = label,
            Content = ToolUI.CopyButton(address, $"Copy {label}"),
        };

        private void BuildTaildropZone()
        {
            _taildropSection.Children.Add(ToolUI.SectionHeading("Taildrop"));
            var dropCard = new SettingsCard
            {
                IsClickEnabled = true,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                AllowDrop = true,
                Content = new StackPanel
                {
                    Spacing = 8,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Padding = new Thickness(0, 14, 0, 14),
                    Children =
                    {
                        AppIcons.Create(AppIcons.ArrowUpload, 18, ToolUI.Brush("TextFillColorSecondaryBrush")),
                        new TextBlock
                        {
                            Text = "Drop files here to send, or click to select",
                            Style = AppTheme.Style("DetailStyle"),
                        },
                    },
                },
            };
            AutomationProperties.SetName(dropCard, "Send files via Taildrop");
            dropCard.Click += async (_, _) =>
            {
                if (_page._client is not { } client) return;
                try { await _page.SendFilesAsync(client, _tag, _peer); }
                catch (Exception error) { if (client == _page._client) _page.ShowError(error.Message); }
            };
            dropCard.DragOver += (_, args) =>
            {
                if (!args.DataView.Contains(StandardDataFormats.StorageItems)) return;
                args.AcceptedOperation = DataPackageOperation.Copy;
                args.DragUIOverride.Caption = $"Send to {SshTarget.PeerName(_peer)}";
                args.DragUIOverride.IsCaptionVisible = true;
            };
            dropCard.Drop += async (_, args) =>
            {
                if (_page._client is not { } client || !args.DataView.Contains(StandardDataFormats.StorageItems)) return;
                var items = await args.DataView.GetStorageItemsAsync();
                var paths = items.OfType<StorageFile>().Select(f => f.Path).Where(p => p.Length > 0).ToArray();
                if (paths.Length == 0 || client != _page._client) return;
                _page.StartTaildropSend(_tag, _peer.StableID, SshTarget.PeerName(_peer), paths, openInbox: true);
            };
            var group = new SettingsGroup();
            group.Items.Add(dropCard);
            _taildropSection.Children.Add(group);
        }

        private void Refresh()
        {
            var endpoint = _page.FindTailscaleEndpoint(_tag);
            if (endpoint is not { } ep)
            {
                _page.PopIfCurrent(this);
                return;
            }
            TailscalePeer? found = null;
            if (_isSelf)
            {
                if (ep.BackendState == "Running" && ep.HasLocalPeer) found = ep.LocalPeer;
            }
            else
            {
                foreach (var group in ep.UserGroups)
                {
                    foreach (var item in group.Peers)
                    {
                        if (item.StableID == _stableId)
                        {
                            found = item;
                            break;
                        }
                    }
                    if (found != null) break;
                }
            }
            if (found is not { } peer)
            {
                _page.PopIfCurrent(this);
                return;
            }
            _peer = peer;
            Title = SshTarget.PeerName(peer);
            _statusDot.Fill = ToolUI.ToneBrush(peer.Online ? StatusTone.Good : StatusTone.Neutral);
            _statusText.Text = peer.Online ? "Connected" : "Not connected";

            UpdateNetworkSection(ep);
            UpdateAddressesSection(peer);

            var canPing = !_isSelf && peer.Online && peer.TailscaleIPs.Length > 0;
            _pingSection.Visibility = canPing ? Visibility.Visible : Visibility.Collapsed;
            if (!canPing && _ping != null) StopPing();

            var canTaildrop = !_isSelf && peer.Online && peer.CanReceiveFiles && ep.CanShareFiles &&
                _page._status?.SupportsTaildrop == true;
            _taildropSection.Visibility = canTaildrop ? Visibility.Visible : Visibility.Collapsed;

            UpdateDetailsSection(peer);
        }

        private void UpdateNetworkSection(TailscaleEndpointStatus ep)
        {
            var show = _isSelf && (ep.NetworkName.Length > 0 || !ep.KeyAuth);
            _networkSection.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            _addressesHeading.Margin = show ? new Thickness(1, 20, 0, 6) : new Thickness(1, 0, 0, 6);
            if (!show) return;
            var reauth = _page._status?.SupportsReauthentication == true && !ep.KeyAuth;
            var sig = $"{ep.NetworkName}|{ep.KeyAuth}|{reauth}";
            if (sig == _networkSignature) return;
            _networkSignature = sig;
            _networkGroup.Items.Clear();
            if (ep.NetworkName.Length > 0)
                _networkGroup.Items.Add(AddressCard(ep.NetworkName, "Network"));
            if (reauth)
            {
                SettingsCard? reauthCard = null;
                reauthCard = ToolUI.ActionCard("Reauthenticate", AppIcons.Key, onClick: async () =>
                {
                    if (_page._client is not { } client) return;
                    reauthCard!.IsEnabled = false;
                    reauthCard.IsBusy = true;
                    try
                    {
                        await Task.Run(() => client.TailscaleReauthenticate(_tag));
                        _page.PopIfCurrent(this);
                    }
                    catch (Exception error)
                    {
                        if (client == _page._client) _page.ShowError(error.Message);
                    }
                    finally
                    {
                        reauthCard.IsBusy = false;
                        reauthCard.IsEnabled = true;
                    }
                });
                _networkGroup.Items.Add(reauthCard);
            }
            if (!ep.KeyAuth)
            {
                SettingsCard? logoutCard = null;
                logoutCard = ToolUI.ActionCard("Log out", AppIcons.SignOut, destructive: true, onClick: async () =>
                {
                    if (_page._client is not { } client) return;
                    if (!await _page.ConfirmDestructiveAsync("Log out", "Log out from this Tailscale network?", "Log out") ||
                        client != _page._client) return;
                    logoutCard!.IsEnabled = false;
                    logoutCard.IsBusy = true;
                    try
                    {
                        await Task.Run(() => client.TailscaleLogout(_tag));
                        _page.PopIfCurrent(this);
                    }
                    catch (Exception error)
                    {
                        if (client == _page._client) _page.ShowError(error.Message);
                    }
                    finally
                    {
                        logoutCard.IsBusy = false;
                        logoutCard.IsEnabled = true;
                    }
                });
                _networkGroup.Items.Add(logoutCard);
            }
        }

        private void UpdateAddressesSection(TailscalePeer peer)
        {
            var sig = $"{peer.DNSName}|{peer.HostName}|{string.Join(",", peer.TailscaleIPs)}";
            if (sig == _addressesSignature) return;
            _addressesSignature = sig;
            _addressesGroup.Items.Clear();
            if (peer.DNSName.Length > 0)
                _addressesGroup.Items.Add(AddressCard(Libbox.FormatFQDN(peer.DNSName), "MagicDNS"));
            if (peer.HostName.Length > 0)
                _addressesGroup.Items.Add(AddressCard(peer.HostName, "Hostname"));
            foreach (var ip in peer.TailscaleIPs)
                _addressesGroup.Items.Add(AddressCard(ip, ip.Contains(':') ? "IPv6" : "IPv4"));
        }

        private void UpdateDetailsSection(TailscalePeer peer)
        {
            var remembered = !_isSelf && SshTarget.Remembered(_page._preferences, peer);
            var sig = $"{peer.Expired}|{peer.KeyExpiry}|{peer.OS}|{peer.Online}|{peer.LastSeen}|{peer.ExitNode}|{peer.ExitNodeOption}|{peer.ShareeNode}|{peer.SSHHostKeys.Length}|{remembered}";
            if (sig == _detailsSignature) return;
            _detailsSignature = sig;
            _detailsGroup.Items.Clear();

            if (peer.Expired)
                _detailsGroup.Items.Add(ToolUI.KeyValueCard("Key expiry", "Expired", valueBrush: ToolUI.ToneBrush(StatusTone.Bad)));
            else if (peer.KeyExpiry > 0)
                _detailsGroup.Items.Add(ToolUI.KeyValueCard("Key expiry", ToolUI.FormatRelativeTime(peer.KeyExpiry)));
            else
                _detailsGroup.Items.Add(ToolUI.KeyValueCard("Key expiry", "Disabled"));

            if (peer.OS.Length > 0) _detailsGroup.Items.Add(ToolUI.KeyValueCard("OS", peer.OS));
            if (!peer.Online && peer.LastSeen > 0)
                _detailsGroup.Items.Add(ToolUI.KeyValueCard("Last seen", ToolUI.FormatRelativeTime(peer.LastSeen)));
            if (peer.ExitNode || peer.ExitNodeOption)
                _detailsGroup.Items.Add(ToolUI.KeyValueCard("Exit node", peer.ExitNode ? "Active" : "Available"));
            if (peer.ShareeNode)
                _detailsGroup.Items.Add(ToolUI.KeyValueCard("Shared in", "Yes"));

            if (peer.SSHHostKeys.Length > 0)
            {
                if (!_isSelf && peer.Online && peer.TailscaleIPs.Length > 0)
                {
                    if (remembered)
                    {
                        _detailsGroup.Items.Add(ToolUI.NavigationCard("Edit SSH configuration", AppIcons.Edit,
                            onClick: () => _page.EditSshOptions(_tag, _peer)));
                    }
                    _detailsGroup.Items.Add(ToolUI.NavigationCard("Connect via SSH", AppIcons.WindowConsole,
                        onClick: () => _page.ConnectViaSsh(_tag, _peer)));
                }
                else
                {
                    _detailsGroup.Items.Add(ToolUI.KeyValueCard("SSH", "Available"));
                }
            }
        }

        private void TogglePing()
        {
            if (_ping != null)
            {
                StopPing();
                RenderPing();
                return;
            }
            if (_page._client is not { } client || _peer.TailscaleIPs.Length == 0) return;
            _latencyHistory.Clear();
            _pingHasResult = false;
            _lastPing = default;
            _pingButtonIcon.Glyph = AppIcons.Stop;
            ToolTipService.SetToolTip(_pingButton, "Stop");
            _ping = new PingSession(client, _tag, _peer.TailscaleIPs[0], OnPingSample, error =>
            {
                StopPing();
                RenderPing();
                _page.ShowError(error);
            });
            _page._activities.Add(_ping);
            RenderPing();
        }

        private void StopPing()
        {
            if (_ping == null) return;
            _page._activities.Remove(_ping);
            _ping.Dispose();
            _ping = null;
            _pingButtonIcon.Glyph = AppIcons.Play;
            ToolTipService.SetToolTip(_pingButton, "Ping");
        }

        private void OnPingSample(TailscalePingResult result)
        {
            _lastPing = result;
            if (string.IsNullOrEmpty(result.Error))
            {
                _pingHasResult = true;
                _latencyHistory.Add(result.LatencyMs);
                if (_latencyHistory.Count > 30) _latencyHistory.RemoveAt(0);
            }
            RenderPing();
        }

        private void RenderPing()
        {
            _pingGroup.Items.Clear();
            if (_pingHasResult)
            {
                var (label, tone, glyph) = _lastPing.IsDirect
                    ? ("Direct connection", StatusTone.Good, AppIcons.Link)
                    : _lastPing.PeerRelay.Length > 0
                        ? ("Peer relay connection", StatusTone.Accent, AppIcons.ArrowRouting)
                        : ("DERP-relayed connection", StatusTone.Caution, AppIcons.ArrowRouting);
                var color = ToolUI.ToneBrush(tone);
                var header = new Grid
                {
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                        new ColumnDefinition { Width = GridLength.Auto },
                    },
                    Children =
                    {
                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            Spacing = 8,
                            VerticalAlignment = VerticalAlignment.Center,
                            Children =
                            {
                                AppIcons.Create(glyph, 14, color),
                                new TextBlock { Text = label, Foreground = color, FontWeight = FontWeights.SemiBold },
                            },
                        },
                    },
                };
                var latency = new TextBlock
                {
                    Text = $"{(int)_lastPing.LatencyMs} ms",
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                Grid.SetColumn(latency, 1);
                header.Children.Add(latency);
                _pingGroup.Items.Add(new SettingsCard
                {
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Content = header,
                });

                var routeTitle = _lastPing.IsDirect ? "Endpoint" : _lastPing.PeerRelay.Length > 0 ? "Peer relay" : "DERP region";
                var routeValue = _lastPing.IsDirect ? _lastPing.Endpoint : _lastPing.PeerRelay.Length > 0 ? _lastPing.PeerRelay : _lastPing.DERPRegionCode;
                if (routeValue.Length > 0)
                    _pingGroup.Items.Add(ToolUI.KeyValueCard(routeTitle, routeValue, mono: true));

                if (_ping != null && _latencyHistory.Count > 1)
                {
                    _sparkline.Update(_latencyHistory, ToolUI.ToneBrush(_lastPing.IsDirect ? StatusTone.Good : StatusTone.Accent));
                    _pingGroup.Items.Add(_sparklineCard);
                }
            }

            if (!string.IsNullOrEmpty(_lastPing.Error))
            {
                _pingGroup.Items.Add(new SettingsCard
                {
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Content = new TextBlock
                    {
                        Text = _lastPing.Error,
                        Foreground = ToolUI.ToneBrush(StatusTone.Bad),
                        TextWrapping = TextWrapping.Wrap,
                    },
                });
            }
            else if (_ping != null && !_pingHasResult)
            {
                _pingGroup.Items.Add(new SettingsCard
                {
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Content = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 8,
                        Children =
                        {
                            new ProgressRing { IsActive = true, Width = 16, Height = 16 },
                            new TextBlock { Text = "Connecting…", Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"), VerticalAlignment = VerticalAlignment.Center },
                        },
                    },
                });
            }
            else if (!_pingHasResult)
            {
                _pingGroup.Items.Add(ToolUI.EmptyCard("No data"));
            }
        }

        public override void OnNavigatedFrom() => StopPing();

        public override void Dispose()
        {
            StopPing();
            _page.TailscaleUpdated -= Refresh;
            SshTarget.OptionsSaved -= Refresh;
        }
    }

    private sealed class PingSparkline
    {
        private const double ChartHeight = 80;
        private readonly Canvas _canvas = new() { Height = ChartHeight };
        private readonly Polyline _polyline = new() { StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round };
        private readonly TextBlock _tickTop = TickLabel();
        private readonly TextBlock _tickHigh = TickLabel();
        private readonly TextBlock _tickLow = TickLabel();
        private readonly TextBlock _tickBottom = TickLabel("0ms");
        private double[] _samples = [];
        private double _maxMs = 1;

        public Grid View { get; }

        public PingSparkline()
        {
            _canvas.Children.Add(_polyline);
            _canvas.SizeChanged += (_, args) => LayoutPoints(args.NewSize.Width);
            _canvas.Loaded += (_, _) => LayoutPoints(_canvas.ActualWidth);

            var scale = new Grid
            {
                Height = ChartHeight,
                Width = 48,
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = GridLength.Auto },
                },
            };
            Grid.SetRow(_tickTop, 0);
            Grid.SetRow(_tickHigh, 2);
            Grid.SetRow(_tickLow, 4);
            Grid.SetRow(_tickBottom, 6);
            scale.Children.Add(_tickTop);
            scale.Children.Add(_tickHigh);
            scale.Children.Add(_tickLow);
            scale.Children.Add(_tickBottom);

            View = new Grid
            {
                Margin = new Thickness(0, 4, 0, 4),
                ColumnSpacing = 8,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = GridLength.Auto },
                },
                Children = { _canvas, scale },
            };
            Grid.SetColumn(scale, 1);
        }

        private static TextBlock TickLabel(string text = "") => new()
        {
            Text = text,
            FontSize = 11,
            HorizontalAlignment = HorizontalAlignment.Right,
            Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
        };

        public void Update(List<double> samples, Brush stroke)
        {
            _samples = [.. samples];
            _maxMs = Math.Max((int)Math.Ceiling(_samples.Max() * 1.2), 1);
            var max = (int)_maxMs;
            _tickTop.Text = $"{max}ms";
            _tickHigh.Text = $"{max * 2 / 3}ms";
            _tickLow.Text = $"{max / 3}ms";
            _polyline.Stroke = stroke;
            LayoutPoints(_canvas.ActualWidth);
        }

        private void LayoutPoints(double width)
        {
            if (width <= 2 || _samples.Length < 2) return;
            var points = new PointCollection();
            var step = width / (_samples.Length - 1);
            for (var i = 0; i < _samples.Length; i++)
            {
                var y = ChartHeight - 4 - Math.Clamp(_samples[i] / _maxMs, 0, 1) * (ChartHeight - 8);
                points.Add(new Point(i * step, y));
            }
            _polyline.Points = points;
        }
    }

    private sealed class TailscaleExitNodePage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly ScrollViewer _scroll;
        private readonly TextBox _search = new() { PlaceholderText = "Search", Margin = new Thickness(0, 0, 0, 12) };
        private readonly SettingsGroup _group = new();
        private bool _applying;

        public override UIElement View => _scroll;

        public TailscaleExitNodePage(ToolsPage page, string tag) : base("Exit node")
        {
            _page = page;
            _tag = tag;
            var stack = ToolUI.PageStack();
            stack.Children.Add(_search);
            stack.Children.Add(_group);
            _scroll = ToolUI.PageScroll(stack);
            _search.TextChanged += (_, _) => Refresh();
            _page.TailscaleUpdated += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            if (_page.FindTailscaleEndpoint(_tag) is not { } endpoint || endpoint.BackendState != "Running")
            {
                _page.PopIfCurrent(this);
                return;
            }
            var query = _search.Text.Trim();
            var selfId = endpoint.HasLocalPeer ? endpoint.LocalPeer.StableID : "";
            var activeId = endpoint.HasExitNode ? endpoint.ExitNode.StableID : "";

            var candidates = endpoint.UserGroups
                .SelectMany(group => group.Peers)
                .Where(peer => peer.ExitNodeOption && peer.StableID != selfId)
                .ToList();
            if (endpoint.HasExitNode && !candidates.Any(p => p.StableID == activeId))
                candidates.Insert(0, endpoint.ExitNode);

            _group.Items.Clear();

            var disabledCard = new SettingsCard
            {
                IsClickEnabled = true,
                Header = "Disabled",
                Content = activeId.Length == 0
                    ? AppIcons.Create(AppIcons.Checkmark, 14, ToolUI.ToneBrush(StatusTone.Accent))
                    : null,
            };
            disabledCard.Click += (_, _) => Select("");
            _group.Items.Add(disabledCard);

            foreach (var peer in candidates)
            {
                var name = SshTarget.PeerName(peer);
                if (query.Length > 0 &&
                    !name.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !peer.HostName.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !peer.DNSName.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !peer.TailscaleIPs.Any(ip => ip.Contains(query, StringComparison.OrdinalIgnoreCase)))
                    continue;
                var isSelected = peer.StableID == activeId;
                var firstIp = peer.TailscaleIPs.FirstOrDefault() ?? "";
                var rowBody = new Grid
                {
                    ColumnSpacing = 12,
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = GridLength.Auto },
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                        new ColumnDefinition { Width = GridLength.Auto },
                    },
                    Children =
                    {
                        ToolUI.StatusDot(peer.Online ? StatusTone.Good : StatusTone.Neutral),
                    },
                };
                var textStack = new StackPanel
                {
                    Spacing = 2,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children = { new TextBlock { Text = name, TextTrimming = TextTrimming.CharacterEllipsis } },
                };
                if (firstIp.Length > 0)
                    textStack.Children.Add(new TextBlock { Text = firstIp, Style = AppTheme.Style("DetailStyle") });
                Grid.SetColumn(textStack, 1);
                rowBody.Children.Add(textStack);
                if (isSelected)
                {
                    var check = AppIcons.Create(AppIcons.Checkmark, 14, ToolUI.ToneBrush(StatusTone.Accent));
                    check.VerticalAlignment = VerticalAlignment.Center;
                    Grid.SetColumn(check, 2);
                    rowBody.Children.Add(check);
                }
                var targetId = peer.StableID;
                var card = new SettingsCard
                {
                    IsClickEnabled = true,
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Content = rowBody,
                };
                AutomationProperties.SetName(card, name);
                card.Click += (_, _) => Select(targetId);
                _group.Items.Add(card);
            }
        }

        private async void Select(string stableId)
        {
            if (_applying || _page._client is not { } client) return;
            _applying = true;
            try
            {
                await Task.Run(() => client.SetTailscaleExitNode(_tag, stableId));
                _page.PopIfCurrent(this);
            }
            catch (Exception error)
            {
                if (client == _page._client) _page.ShowError(error.Message);
            }
            finally { _applying = false; }
        }

        public override void Dispose() => _page.TailscaleUpdated -= Refresh;
    }

    private sealed class PingSession : ToolSession, ITailscalePingHandler
    {
        private readonly Action<TailscalePingResult> _sample;
        private readonly Action<string> _failed;

        public PingSession(CommandClient client, string tag, string address,
            Action<TailscalePingResult> sample, Action<string> failed)
        {
            _sample = sample;
            _failed = failed;
            _ = StartAsync(() => client.StartTailscalePing(tag, address, this)!, s => s.Close());
        }

        public void OnPingResult(TailscalePingResult result) => Post(() => _sample(result));
        public override void OnError(string message) => Post(() => _failed(message));
    }
}
