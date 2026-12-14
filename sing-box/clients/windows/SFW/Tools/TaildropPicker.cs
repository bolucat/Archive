using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using SagerNet;
using SFW.Settings;
using SFW.Terminal;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    public void SendFiles(IEnumerable<string> paths)
    {
        _taildrop.Add(paths);
    }

    private sealed class TaildropPicker
    {
        private readonly ToolsPage _page;
        private readonly HashSet<string> _paths = new(StringComparer.OrdinalIgnoreCase);
        private readonly DispatcherTimer _batch = new() { Interval = TimeSpan.FromMilliseconds(250) };
        private readonly StackPanel _body = new() { Spacing = 0, MinWidth = 340 };
        private TailscaleEndpointStatus[]? _endpoints;
        private ContentDialog? _dialog;
        private bool _pendingShow;

        public TaildropPicker(ToolsPage page)
        {
            _page = page;
            _batch.Tick += (_, _) =>
            {
                _batch.Stop();
                if (_paths.Count == 0) return;
                EnsureDialog();
                Render();
            };
        }

        public void Add(IEnumerable<string> paths)
        {
            if (!_batch.IsEnabled && _dialog == null) _paths.Clear();
            _paths.UnionWith(paths.Where(Path.IsPathFullyQualified));
            if (_paths.Count == 0) return;
            _batch.Stop();
            _batch.Start();
        }

        public void Cancel()
        {
            _batch.Stop();
            _pendingShow = false;
            _paths.Clear();
            if (_dialog is { } dialog)
            {
                _dialog = null;
                DialogQueue.Close(dialog);
            }
        }

        public void Update(TailscaleEndpointStatus[]? endpoints)
        {
            _endpoints = endpoints;
            if (_dialog != null) Render();
        }

        private void EnsureDialog()
        {
            if (_dialog != null || _pendingShow) return;
            var root = _page.XamlRoot ?? _page._window.Content?.XamlRoot;
            if (root == null)
            {
                _pendingShow = true;
                _page.Loaded += OnPageLoaded;
                return;
            }
            _ = ShowDialogAsync(root);
        }

        private void OnPageLoaded(object sender, RoutedEventArgs args)
        {
            _page.Loaded -= OnPageLoaded;
            if (!_pendingShow || _paths.Count == 0) return;
            _pendingShow = false;
            EnsureDialog();
        }

        private async Task ShowDialogAsync(XamlRoot root)
        {
            var scroll = new ScrollViewer { Content = _body, MaxHeight = 400 };
            var dialog = new ContentDialog
            {
                XamlRoot = root,
                Title = "Taildrop",
                Content = scroll,
                CloseButtonText = "Cancel",
            };
            _dialog = dialog;
            Render();
            try
            {
                await DialogQueue.ShowAsync(dialog);
            }
            finally
            {
                scroll.Content = null;
                dialog.Content = null;
                if (ReferenceEquals(_dialog, dialog))
                {
                    _dialog = null;
                    _paths.Clear();
                }
            }
        }

        private void Render()
        {
            _body.Children.Clear();
            if (_page._client == null)
            {
                _body.Children.Add(new TextBlock
                {
                    Text = "The sing-box service is not running",
                    Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
                    TextWrapping = TextWrapping.Wrap,
                });
                return;
            }
            if (_endpoints == null)
            {
                _body.Children.Add(new ProgressRing
                {
                    IsActive = true,
                    Width = 24,
                    Height = 24,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 12, 0, 12),
                });
                return;
            }
            if (_page._status?.SupportsTaildrop != true)
            {
                _body.Children.Add(new TextBlock
                {
                    Text = "This server does not support Taildrop",
                    Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
                    TextWrapping = TextWrapping.Wrap,
                });
                return;
            }

            var targets = new List<(TailscaleEndpointStatus Endpoint, TailscalePeer[] Peers)>();
            foreach (var endpoint in _endpoints)
            {
                if (!endpoint.CanShareFiles) continue;
                var peers = endpoint.UserGroups
                    .SelectMany(group => group.Peers)
                    .Where(peer => peer.Online && peer.CanReceiveFiles &&
                        (!endpoint.HasLocalPeer || endpoint.LocalPeer.StableID != peer.StableID))
                    .ToArray();
                if (peers.Length > 0) targets.Add((endpoint, peers));
            }

            if (targets.Count == 0)
            {
                _body.Children.Add(new TextBlock
                {
                    Text = "No devices can receive files",
                    Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
                    TextWrapping = TextWrapping.Wrap,
                });
                return;
            }

            for (var i = 0; i < targets.Count; i++)
            {
                var (endpoint, peers) = targets[i];
                if (targets.Count > 1)
                {
                    var heading = endpoint.NetworkName.Length > 0 ? endpoint.NetworkName : endpoint.EndpointTag;
                    _body.Children.Add(ToolUI.SectionHeading(heading, first: i == 0));
                }
                var group = new SettingsGroup();
                foreach (var peer in peers)
                {
                    var targetEndpoint = endpoint.EndpointTag;
                    var targetPeer = peer;
                    var name = SshTarget.PeerName(targetPeer);
                    var firstIp = targetPeer.TailscaleIPs.FirstOrDefault() ?? "";
                    var row = new Grid
                    {
                        ColumnSpacing = 12,
                        ColumnDefinitions =
                        {
                            new ColumnDefinition { Width = GridLength.Auto },
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                        },
                        Children = { ToolUI.StatusDot(StatusTone.Good) },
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
                    row.Children.Add(textStack);

                    var card = new SettingsCard
                    {
                        IsClickEnabled = true,
                        HorizontalContentAlignment = HorizontalAlignment.Stretch,
                        Content = row,
                    };
                    AutomationProperties.SetName(card, name);
                    card.Click += (_, _) =>
                    {
                        if (_page._client == null) return;
                        var files = _paths.ToArray();
                        Cancel();
                        if (files.Length > 0)
                            _page.StartTaildropSend(targetEndpoint, targetPeer.StableID, name, files, openInbox: true);
                    };
                    group.Items.Add(card);
                }
                _body.Children.Add(group);
            }
        }
    }
}
