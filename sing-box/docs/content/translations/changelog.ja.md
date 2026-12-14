---
title: 変更履歴
---

#### 1.15.0-beta.1

* IKEv2クライアントとサーバに対応 **1**
* MASQUEクライアントの相互運用性を向上 **2**
* 不具合の修正と改善

**1**:

新しい[IKEv2クライアント](/configuration/endpoint/ikev2-client/)と[IKEv2サーバ](/configuration/endpoint/ikev2-server/)のエンドポイントでIKEv2/IPsec VPNに対応しました。新しい[IKEv2 DNSサーバ](/configuration/dns/server/ikev2/)では、VPNサーバから提供されるDNS設定を使用します。

**2**:

より多くのサーバと接続できるようにするため、[MASQUEクライアント](/configuration/endpoint/masque-client/)で静的トンネルアドレスと新しいプロトコルオプションに対応しました。

#### 1.15.0-alpha.18

* Tailscaleエンドポイントの再認証に対応 **1**
* 不具合の修正と改善

**1**:

GUIクライアント、ダッシュボード、または`sing-box api tailscale reauthenticate`から、ログアウトせずに[Tailscale](/configuration/endpoint/tailscale/)エンドポイントを再認証できるようになりました。

#### 1.14.9

* iOS/tvOSのApp Store版で`tun.loopback_address`の指定を禁止
* 不具合の修正と改善

#### 1.15.0-alpha.17

* Tailscaleをv1.106.3に更新
* 不具合の修正と改善

#### 1.14.8

* 不具合の修正と改善

#### 1.15.0-alpha.16

* 不具合の修正と改善

#### 1.14.7

* 不具合の修正と改善

#### 1.15.0-alpha.15

* 不具合の修正と改善

#### 1.14.6

* 不具合の修正と改善

#### 1.15.0-alpha.14

* Go 1.25のサポートを終了 **1**
* Linux版デスクトップクライアントのパッケージがCLIパッケージと競合する問題を修正 **2**
* quic-goをv0.66.0に更新
* Tailscaleをv1.106.1に更新
* 不具合の修正と改善

**1**:

メンテナンス上の理由により、sing-box 1.15.0のコンパイルにはGo 1.26.11以降が必要です。

**2**:

Linux版[デスクトップクライアント](/clients/desktop/)（`SFL`）のパッケージ名を`sing-box`から`sfl`に変更し、`/usr/bin/sing-box`をインストールしないようにしました。すでにSFLをお使いの場合は、新しいパッケージをインストールする前に一度、古い`sing-box`パッケージを削除してください（`/var/lib/sing-box-daemon`内のデーモンのデータは保持されます）。

#### 1.14.5

* NaiveProxyを154.0.8037.49-2に更新
* Linux版デスクトップクライアントのパッケージがCLIパッケージと競合する問題を修正 **1**
* 不具合の修正と改善

**1**:

Linux版[デスクトップクライアント](/clients/desktop/)（`SFL`）のパッケージ名を`sing-box`から`sfl`に変更し、`/usr/bin/sing-box`をインストールしないようにしました。すでにSFLをお使いの場合は、新しいパッケージをインストールする前に一度、古い`sing-box`パッケージを削除してください（`/var/lib/sing-box-daemon`内のデーモンのデータは保持されます）。

#### 1.15.0-alpha.13

* 不具合の修正と改善

#### 1.14.4

* 不具合の修正と改善

#### 1.15.0-alpha.12

* 不具合の修正と改善

#### 1.15.0-alpha.11

* 不具合の修正と改善

#### 1.14.3

* 不具合の修正と改善

#### 1.15.0-alpha.10

* 不具合の修正と改善

#### 1.15.0-alpha.9

* NaiveProxyを154.0.8037.49-2に更新
* 不具合の修正と改善

#### 1.15.0-alpha.8

* ルール項目`dns_server_address`と`dns_search_domain`を追加 **1**
* 不具合の修正と改善

**1**:

DNSサーバがシステム、DHCP、またはVPNから取得したサーバアドレスと検索ドメインをマッチングに使用できます。

[ルーティングルール](/configuration/route/rule/#dns_server_address)と[DNSルール](/configuration/dns/rule/#dns_server_address)を参照してください。

#### 1.14.2

* 不具合の修正と改善

#### 1.15.0-alpha.7

* MASQUEクライアントとサーバに対応 **1**
* HTTPプロキシでHTTP/2、HTTP/3、およびUDPに対応 **2**
* TLSで証明書全体のピンニングに対応 **3**
* 不具合の修正と改善

**1**:

新しい[MASQUEクライアント](/configuration/endpoint/masque-client/)と[MASQUEサーバ](/configuration/endpoint/masque-server/)のエンドポイントでは、HTTP経由でIPをプロキシするCONNECT-IPを利用できます。HTTP/1.1、HTTP/2、HTTP/3、アドレスの割り当て、経路の広告に対応し、内部ネットワークスタックまたはシステムのTUNインターフェイスを使用できます。

**2**:

HTTPプロキシの実装を書き直し、HTTPインバウンドとアウトバウンドでHTTP/2、HTTP/3、およびCONNECT-UDPによるUDPのプロキシに対応しました。

HTTPアウトバウンドではデフォルトでHTTP/2を使用し、必要に応じてHTTP/1.1に自動的にフォールバックします。`path`または`Host`ヘッダを使用する設定では、引き続きHTTP/1.1を使用します。`version`オプションでHTTP/3を有効にできます。

“MASQUE VPN”は通常、CONNECT-IPを指します。CONNECTとCONNECT-UDPの組み合わせはHTTPプロキシの拡張です。IETFではCONNECT-UDPとCONNECT-IPを総称して[MASQUE](https://datatracker.ietf.org/wg/masque/about/)と呼びます。TCPのプロキシに使われる従来のCONNECTメソッド自体はMASQUEプロトコルには含まれません。

[HTTPインバウンド](/configuration/inbound/http/)と[HTTPアウトバウンド](/configuration/outbound/http/)を参照してください。

**3**:

既存の公開鍵ピンニングオプションに加え、新しいTLSオプション`certificate_sha256`と`client_certificate_sha256`で証明書全体のSHA-256ハッシュを固定できるようになりました。

[TLS](/configuration/shared/tls/)を参照してください。

#### 1.15.0-alpha.6

* 不具合の修正と改善

#### 1.15.0-alpha.5

* Tailcatに対応 **1**
* 不具合の修正と改善

**1**:

[Tailcat](https://github.com/tailscale/tailcat)はTailscaleからコントロールプレーンを除いたデータプレーンです。DERPを介してポイントツーポイントのWireGuardトンネルを確立し、NATトラバーサルにも対応しています。

[Tailcatインバウンド](/configuration/inbound/tailcat/)と[Tailcatアウトバウンド](/configuration/outbound/tailcat/)を参照してください。

DERPサービスの新しいオプション`verify_client_inbound`と`verify_client_key`でTailcatクライアントを検証できます。[DERPサービス](/configuration/service/derp/#verify_client_inbound)を参照してください。

#### 1.15.0-alpha.4

* 不具合の修正と改善

#### 1.14.1

* 不具合の修正と改善

#### 1.15.0-alpha.3

* 新しいTCP/IPスタックでTUNのパフォーマンスを大幅に向上 **1**
* 不具合の修正と改善

**1**:

1.15.0以降、sing-tunは独自のTCP/IPスタックを使用しており、ピーク性能、エネルギー効率、メモリ使用量のいずれにおいても従来のすべての実装を大幅に上回っています。使用するには`stack`オプションを削除してください。

`stack`オプションは非推奨となり、sing-box 1.17.0で削除される予定です。[移行](/migration/#tunスタックの移行)を参照してください。

#### 1.15.0-alpha.1

* Androidで`auto_redirect`の全機能を実装 **1**
* エンドポイントに`on_demand`オプションを追加 **2**
* キャッシュファイルへの書き込みをバッファリング **3**
* 不具合の修正と改善

**1**:

Androidでも、GUIクライアントのrootサービスまたはrootシェルから`auto_redirect`の全機能を利用できるようになりました。

[TUN](/configuration/inbound/tun/#auto_redirect)を参照してください。

**2**:

必要に応じてエンドポイントを切断できるようにします。

[WireGuard](/configuration/endpoint/wireguard/#on_demand)、[Tailscale](/configuration/endpoint/tailscale/#on_demand)、[OpenVPNクライアント](/configuration/endpoint/openvpn-client/#on_demand)、[OpenConnect](/configuration/endpoint/openconnect/#on_demand)を参照してください。

**3**:

[キャッシュファイル](/configuration/experimental/cache-file/#buffer_size)を参照してください。

#### 1.14.0

1.13以降の主な変更点

* iOS版とtvOS版のクライアントを[App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793)で再び公開 **1**
* OpenVPNクライアントとサーバに対応 **2**
* OpenConnectクライアントに対応 **3**
* Snellプロトコルに対応 **4**
* L3転送に対応し、bridgeアウトバウンドを追加 **5**
* ネットワーク名前空間に対応 **6**
* sing-box APIサービス、ダッシュボード、リモート制御を導入 **7**
* `api`コマンドを追加 **8**
* USB/IPサービスを追加 **9**
* Hysteria Realmサービスを追加し、Hysteria2のNATトラバーサルに対応 **10**
* Hysteria2にChromeのQUICフィンガープリントの模倣、BBRプロファイル、ホップ間隔のランダム化、gecko難読化を追加 **11**
* `evaluate` DNSルールアクション、レスポンスマッチフィールド、DNSレスポンスの並列評価を追加 **12**
* 内部DNSルックアップにも`ip_version`と`query_type`を適用 **13**
* ルールセットのマッチングで動作が未定義だったケースを修正 **14**
* 楽観的DNSキャッシュを追加 **15**
* DNSクエリのタイムアウトオプションを追加 **16**
* mDNSサーバと`preferred_by` DNSルール項目を追加 **17**
* ルール項目`source_mac_address`と`source_hostname`を追加 **18**
* TUNのDNSモードをカスタマイズ可能にし、デフォルトでインターフェイスのDNSをハイジャック **19**
* 新しいUDP NATオプションを追加 **20**
* 事前マッチで`sniff`に対応 **21**
* HTTPクライアントを統一 **22**
* HTTP/2とQUICのパラメータを統一 **23**
* ACMEの実装を証明書プロバイダ方式に移行 **24**
* Cloudflare Origin CAとTailscaleの証明書プロバイダを追加 **25**
* TLS偽装機能を追加 **26**
* WindowsとAppleのTLSエンジンおよびAppleのHTTPエンジンを追加 **27**
* Tailscale SSHサーバとTaildropに対応 **28**
* JSON Schemaに対応 **29**
* ルールセットで複数のタグと`initial_path`に対応 **30**
* ルーティングルール、DNSルール、ヘッドレスルールに`package_name_regex`項目を追加
* DNSルール項目`query_client_subnet`と`query_dnssec`、DNSルールアクションオプション`remove_client_subnet`を追加
* SSHアウトバウンドに暗号、MAC、鍵交換のアルゴリズムを指定するオプションを追加
* cloudflaredインバウンドを追加
* TUNオプション`include_mac_address`と`exclude_mac_address`を追加
* TLSオプション`handshake_timeout`を追加
* Tailscaleに`listen_port`と`accept_search_domain`のオプションを追加
* 設定の整形時にコメントを保持
* 予告どおり[非推奨機能一覧](/deprecated/)に記載の機能を削除
* WindowsおよびLinux向けに[sing-box for Desktop](/clients/desktop/)をリリース **31**
* 脱獄済みiOS向けのリリースを追加 **32**
* Apple/Android/デスクトップ版でJSONエディタの入力補完、消費電力レポート、レポートの暗号化エクスポートを追加し、アップデータを改善
* LinuxパッケージとDockerにbeta、testing、oldstableのリリースチャネルを追加 **33**
* Go 1.24のサポートを終了 **34**
* quic-goをv0.61.0に更新
* gVisorを20260727.0に更新
* Tailscaleをv1.102.1に更新
* uTLSをv1.8.7に更新
* NaiveProxyをv150.0.7871.63-2に更新

**1**:

Appleプラットフォームのクライアントを新しいApple開発者アカウントに移行し、iOS版とtvOS版をsing-box MTとしてApp Storeで再び公開しました。以前のApp Store版（sing-box VT）をお使いの場合は、新しいアプリをインストールしてください。

エンタイトルメントの制約により、SFMのmacOS App Storeでの配信を終了しました。[スタンドアロン版](/clients/apple/#ダウンロードmacos-スタンドアロン版)をご利用ください。以前のアプリからプロファイルと設定は引き継がれません。詳しくは[移行](/migration/#macosスタンドアロンクライアントのデータの移行)を参照してください。

**2**:

新しい[OpenVPNクライアント](/configuration/endpoint/openvpn-client/)と[OpenVPNサーバ](/configuration/endpoint/openvpn-server/)のエンドポイントは、標準のOpenVPNクライアントおよびサーバと互換性があります。静的鍵モード、従来の暗号とダイジェスト、OpenVPN互換の証明書検証に対応し、トンネルのアドレス割り当て、MSSの計算、リプレイウィンドウ、タイマー、TLS再ネゴシエーションを設定できます。新しい[OpenVPN DNSサーバ](/configuration/dns/server/openvpn/)では、OpenVPNサーバからプッシュされたDNSオプションを使用します。sing-boxのGUIクライアントと[ダッシュボード](https://github.com/SagerNet/sing-box-dashboard)から対話式のクライアント認証を行えます。

**3**:

新しい[OpenConnectクライアント](/configuration/endpoint/openconnect/)エンドポイントは、Cisco AnyConnect、GlobalProtect、Fortinet、F5、Pulse Connect Secure、Juniper Network ConnectのVPNサーバに対応しています。AnyConnectのSSO（シングルサインオン）、既存の認証セッション、OIDC Bearer認証、AnyConnectの圧縮、[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check)によるFortinetのホストチェックを利用できます。新しい[OpenConnect DNSサーバ](/configuration/dns/server/openconnect/)では、プッシュされたスプリットDNSリゾルバを使用します。sing-boxのGUIクライアントと[ダッシュボード](https://github.com/SagerNet/sing-box-dashboard)から対話式認証を行えます。

**4**:

Surgeはソースコードの非公開と普及の抑制によって[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)の秘匿性を維持できると考えていますが、2026年にはすでにそれは不可能です。それでもSnellには、TCPのセマンティクスを完全に保った多重化やトラフィック特性の多様性など、ランダムなトラフィックを生成するほかのプロトコルにはない利点があります。そこで、車輪の再発明を避け、Snellを[Goで実装しました](https://github.com/SagerNet/sing-snell)。v5のQUICプロキシを除く全機能を備え、動作を公式実装にできる限り近づけ、公式実装と同等以上の性能を実現しました。

[Snellインバウンド](/configuration/inbound/snell/)と[Snellアウトバウンド](/configuration/outbound/snell/)を参照してください。

**5**:

sing-box 1.13.0で導入したICMPプロキシに続き、L3インバウンド（TUN、WireGuard、Tailscale）からのTCPおよびUDPトラフィックを、L3からL4への変換を経ずに、L3のままWireGuardおよびTailscaleエンドポイントに直接転送できるようになりました。

新しい[`bridge`](/configuration/outbound/bridge/)アウトバウンドは`direct`のL3版で、TUNやほかのL3エンドポイントからのL3トラフィック（TCP、UDP、ICMP）をネットワークインターフェイスから直接送出します。利用には特権が必要です。Linux、macOS、Windows（WinDivert経由）、root化済みのAndroid、脱獄済みのiOSに対応しています。[`preferred_by`](/configuration/route/rule/#preferred_by)ルーティングルール項目と組み合わせて使用することもできます。

[事前マッチ](/configuration/shared/pre-match/)を参照してください。

**6**:

新しい[`network_namespaces`](/configuration/network-namespace/)オプションで、インバウンドとアウトバウンド用のLinuxネットワーク名前空間を定義できます。TUNの新しい[`netns`](/configuration/inbound/tun/#netns)フィールド、および[リッスン](/configuration/shared/listen/#netns)と[ダイヤル](/configuration/shared/dial/#netns)の既存の`netns`フィールドからタグで参照します。

[`unshare`](/configuration/network-namespace/unshare/)タイプでは、root権限なしで起動時に名前空間を作成します。root権限のないsing-boxでも名前空間内にTUN（`auto_route`と`auto_redirect`を含む）を用意でき、`nsenter`でその名前空間に入ることができます。

**7**:

新しい[sing-box APIサービス](/configuration/service/api/)は、実行中のsing-boxインスタンスの監視と制御を行うgRPCサーバです。GUIクライアントがローカルで使用するものと同じインターフェイスを公開します。サービスの状態、ログ、アウトバウンドグループ（選択とURLテスト）、Clashモード、接続追跡に加え、ネットワーク品質テスト、STUNテスト、Tailscaleの操作などのツールも利用できます。[`dashboard`](/configuration/service/api/#dashboard)オプションを使用すると、[sing-box-dashboard](/configuration/service/api/#dashboard)をダウンロード、更新し、サービスのリスナーから直接配信できます。

GUIクライアントから、APIサービスを実行しているリモートのsing-boxインスタンスを制御できます。[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)はAPIサービス用の新しいWebクライアントで、GUIクライアントとほぼ同じ操作感で使用できます。公開インスタンスは <http://sing-box-dashboard.sagernet.org> から利用できます（短縮アドレスはdash.sing-box.app）。

**8**:

新しい`sing-box api`コマンドは[APIサービス](/configuration/service/api/)用のCLIクライアントで、GUIクライアントやダッシュボードと同じ操作ができます。

**9**:

新しい[USB/IPサーバ](/configuration/service/usbip-server/)サービスと[USB/IPクライアント](/configuration/service/usbip-client/)サービスでは、[USB/IP](https://usbip.sourceforge.net/)プロトコル経由でUSBデバイスをエクスポートおよびインポートできます。標準のUSB/IPとの相互運用性を維持しながらホットプラグに対応した[sing-usbip](https://github.com/SagerNet/sing-usbip)をベースにしています。設定で指定したローカルデバイスのエクスポート（`provider: default`）はLinux、Windows、macOSのCLIから実行でき、管理者権限が必要です（macOSではさらにCGOビルドを使用し、システム整合性保護を無効にする必要があります）。`provider: dynamic`では、GUIクライアントまたは[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)からAPIサービス経由で実行時にデバイスを提供します。

**10**:

新しい[Hysteria Realmサービス](/configuration/service/hysteria-realm/)は、Hysteria2でNATトラバーサルを行うためのランデブーサービスです。NATの背後にあるHysteria2サーバは新しいインバウンドフィールド[`realm`](/configuration/inbound/hysteria2/#realm)でRealmに登録し、クライアントは新しいアウトバウンドフィールド[`realm`](/configuration/outbound/hysteria2/#realm)でRealm経由でサーバに接続します。[`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version)でRealm接続を単一のIPバージョンに制限し、[`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping)でUPnPまたはNAT-PMPを介してローカルゲートウェイ上のUDPポートマッピングを維持できます。

**11**:

Hysteria2のクライアント接続ではデフォルトでChromeのQUICハンドシェイクを模倣し、ハンドシェイクのフィンガープリントによるトラフィックの識別を難しくします。ChromeはEd25519のサポートを宣言しないため、Ed25519証明書を使用するサーバではハンドシェイクに失敗します。[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)を参照してください。

[`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile)と[`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max)も追加しました。また、QUICトラフィックの難読化方式として、新たに`gecko`を既存の`salamander`に加えました。[`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size)と[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)を設定できます。

**12**:

レスポンスマッチフィールド（[`response_rcode`](/configuration/dns/rule/#response_rcode)、[`response_answer`](/configuration/dns/rule/#response_answer)、[`response_ns`](/configuration/dns/rule/#response_ns)、[`response_extra`](/configuration/dns/rule/#response_extra)）は評価済みのDNSレスポンスと照合します。新しい[`match_response`](/configuration/dns/rule/#match_response)フィールドで有効にすると、先行する[`evaluate`](/configuration/dns/rule_action/#evaluate) DNSルールアクションによって値が設定されます。評価済みのレスポンスは[`respond`](/configuration/dns/rule_action/#respond)アクションでそのまま返すこともできます。

`evaluate`で各レスポンスに`tag`を割り当てられるため、複数の評価済みレスポンスを保持し、タグを指定した`match_response`ルールで選択できます。新しい[`race`](/configuration/dns/rule_action/#race)フィールドを使用すると、レスポンスに依存するルールが並列に評価され、最初にマッチしたルールが適用されて残りのクエリはキャンセルされます。`speculative`オプションを使用すると、並列評価の完了を待たずに`evaluate`と`route`のクエリを開始できます。

これに伴い、DNSルールの従来のアドレスフィルタフィールド（`ip_cidr`、`ip_is_private`を`match_response`なしで使用する場合）、従来のDNSルールアクションオプション`strategy`、従来のDNSルール項目`rule_set_ip_cidr_accept_empty`は非推奨となりました。いずれもsing-box 1.16.0で削除される予定です。[移行](/migration/#アドレスフィルタフィールドからレスポンスマッチングへの移行)を参照してください。

**13**:

DNSルールの`ip_version`と`query_type`、および参照先のルールセットの`query_type`が、すべてのDNSルール評価で有効になりました。特定のDNSサーバを対象としない内部ドメイン解決（例として、`server`を設定していない`resolve`ルーティングルールアクション）でのマッチングも含みます。同じDNS設定でこれらのフィールドと **12** で非推奨になった従来のDNSフィールドを併用することはできなくなり、起動時にエラーになります。[移行](/migration/#dnsルールにおけるip_versionとquery_typeの動作変更)を参照してください。

**14**:

ルールセットのマッチングについては従来、ルールセット内のルールのフィールドを参照元のルールにマージして照合すると説明してきました。しかし、この説明が直感に合うのは、ルールセットに`invert`を指定しない`default`ルールが1つだけある場合に限られます。今後はこの場合にのみマージして照合します。それ以外のルールセットは`other field`として扱われ、含まれるルールのいずれかが単独でマッチすればマッチします。今回修正したケースでの従来の動作は事実上未定義で、直感に反し、理解が難しいものでした。そのため、設定した本人にもなぜ動作するのか分からなかったケースを除き、破壊的変更とは考えていません。

**15**:

楽観的DNSキャッシュでは、期限切れのキャッシュ済みレスポンスを直ちに返し、バックグラウンドで更新します。これにより、繰り返し実行するクエリのテールレイテンシを短縮できます。DNSオプションの[`optimistic`](/configuration/dns/#optimistic)で有効にでき、新しいキャッシュファイルオプション[`store_dns`](/configuration/experimental/cache-file/#store_dns)で再起動後も保持できます。DNSルールアクションと`resolve`ルーティングルールアクションでは、クエリごとに[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache)フィールドも使用できます。

これに伴い、DNSオプション`independent_cache`とキャッシュファイルオプション`store_rdrc`（`store_dns`に置き換え）は非推奨となりました。両方ともsing-box 1.16.0で削除される予定です。[移行](/migration/#独立dnsキャッシュの移行)を参照してください。

**16**:

[`dns.timeout`](/configuration/dns/#timeout)を追加しました。[DNSルールアクション](/configuration/dns/rule_action/#timeout)と[`resolve`ルーティングルールアクション](/configuration/route/rule_action/#timeout)でクエリごとに上書きできます。また、[`domain_resolver`](/configuration/shared/dial/#domain_resolver)に`timeout`フィールドを追加しました。

**17**:

新しい[mDNSサーバ](/configuration/dns/server/mdns/)はローカルネットワーク上でマルチキャストを使用してクエリを送信します。デフォルトの[ローカルDNSサーバ](/configuration/dns/server/local/)でも`*.local.`とIPv4/IPv6のリンクローカル逆引きゾーンを解決できるようになりました。新しい[`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain)オプションでは、単一ラベルのホスト名に対して[近隣リゾルバ](/configuration/shared/neighbor/)の情報を使って応答します。

新しいDNSルール項目[`preferred_by`](/configuration/dns/rule/#preferred_by)は、指定したDNSサーバが優先的に解決するドメインにマッチします。対応するサーバタイプは`hosts`、`local`、`mdns`、`tailscale`、`openvpn`、`openconnect`、`resolved`です。

**18**:

[近隣解決](/configuration/shared/neighbor/)により、LAN内のデバイスをMACアドレスとホスト名で照合する新しいルール項目を追加しました。LinuxとmacOS、およびAndroidとmacOSのGUIクライアントで利用できます。

[ルーティングルール](/configuration/route/rule/#source_mac_address)と[DNSルール](/configuration/dns/rule/#source_mac_address)を参照してください。

**19**:

TUNインバウンドに[`dns_mode`](/configuration/inbound/tun/#dns_mode)と[`dns_address`](/configuration/inbound/tun/#dns_address)を追加しました。デフォルトの`hijack`モードでは、プラットフォーム標準のインターフェイスDNS（Linuxでは`systemd-resolved`、WindowsおよびAppleではインターフェイスごとのDNS）を設定し、OSレベルでDNSをハイジャックします。Linuxでは`iproute2`ルール、`auto_redirect`が有効な場合はnftablesのDNAT、Windowsで`strict_route`が有効な場合はWFPフィルタを使用します。

**20**:

新しい[UDP NAT](/configuration/shared/udp-nat/)フィールド[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)、[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering)、[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max)で、TUNおよびTProxyインバウンドとWireGuardエンドポイントのNATマッピングとフィルタリングの動作、およびUDP NATセッションの最大数を設定できます。

**21**:

UDP接続の事前マッチで`sniff`アクションが使用できるようになりました。

[事前マッチ](/configuration/shared/pre-match/#sniff)を参照してください。

**22**:

新しいトップレベルオプション[`http_clients`](/configuration/shared/http-client/)で、再利用可能なHTTPクライアント（エンジン、バージョン、ダイヤラー、TLS、HTTP/2およびQUICのパラメータ）を定義できます。外部にHTTPリクエストを送信するコンポーネント（リモートルールセット、ACMEとCloudflare Origin CAの証明書プロバイダ、DERPの`verify_client_url`）では、各コンポーネントに直接記述していたダイヤルとTLSのフィールドに代わり、インラインのHTTPクライアントオブジェクトまたは`http_clients`のエントリのタグを指定できます。

[`route.default_http_client`](/configuration/route/#default_http_client)でリモートルールセットのデフォルトクライアントを選択します。従来のフォールバック動作（`http_clients`が空の場合にデフォルトのアウトバウンドを使用）は非推奨となり、リモートルールセットの従来の`download_detour`オプションとともにsing-box 1.16.0で削除される予定です。

**23**:

[HTTP/2](/configuration/shared/http2/)と[QUIC](/configuration/shared/quic/)のパラメータを、QUICベースのアウトバウンド（[Hysteria](/configuration/outbound/hysteria/)、[Hysteria2](/configuration/outbound/hysteria2/)、[TUIC](/configuration/outbound/tuic/)）とHTTP/2またはHTTP/3を使用するHTTPクライアントで共通化しました。

これに伴い、Hysteria v1の調整用フィールド`recv_window_conn`、`recv_window`、`recv_window_client`、`max_conn_client`、`disable_mtu_discovery`は非推奨となり、sing-box 1.16.0で削除される予定です。

**24**:

TLSのインラインACMEオプションは非推奨となり、新しいTLSフィールド[`certificate_provider`](/configuration/shared/tls/#certificate_provider)から参照する[証明書プロバイダ](/configuration/shared/tls/#certificate_provider)方式に置き換えられました。[ACME](/configuration/shared/certificate-provider/acme/)プロバイダに`account_key`、`key_type`、`profile`（IPアドレス証明書にも対応）、`http_client`のオプションを、[DNS-01チャレンジ](/configuration/shared/dns01_challenge/)プロバイダに`ttl`、`propagation_delay`、`propagation_timeout`、`resolvers`、`override_domain`のオプションを追加しました。[移行](/migration/#インラインacmeから証明書プロバイダへの移行)を参照してください。

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/)と[Tailscale](/configuration/shared/certificate-provider/tailscale/)を参照してください。

**26**:

アウトバウンドTLSに[`spoof`](/configuration/shared/tls/#spoof)と[`spoof_method`](/configuration/shared/tls/#spoof_method)、ルーティングルールアクションに[`tls_spoof`](/configuration/route/rule_action/#tls_spoof)と[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method)のフィールドを追加しました。有効にすると、実際のハンドシェイクの前に、許可リストにあるSNIを含む偽のClientHelloを送信し、SNIフィルタリングを行うミドルボックスを欺きます。LinuxとmacOSでは`CAP_NET_RAW`と`CAP_NET_ADMIN`またはroot権限が、Windowsでは管理者権限が必要です（ARM64には未対応）。

**27**:

Windowsビルド17763以降では、アウトバウンドTLSの[`engine`](/configuration/shared/tls/#engine)に新しい値`windows`を指定すると、SSPI経由でSchannelを使用してTLSハンドシェイクを行います。

アウトバウンドTLSの`engine`に新しい値`apple`を指定すると、`Network.framework`経由でTLSハンドシェイクを行います。また、[HTTPクライアントの`engine`](/configuration/shared/http-client/#engine)に新しい値`apple`を指定すると、`NSURLSession`経由でHTTPリクエストを送信します。

**28**:

新しい[`ssh_server`](/configuration/endpoint/tailscale/#ssh_server)フィールドで、tailnetのポート22で動作するTailscale SSHサーバを起動できます。アクセスはTailscale管理コンソールのSSH ACLで制御します。

[Tailscale](/configuration/endpoint/tailscale/)エンドポイントで[Taildrop](https://tailscale.com/kb/1106/taildrop)も利用できるようになりました。受信したファイルは[`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)で指定したディレクトリに保存されます。GUIクライアント、ダッシュボード、または`sing-box api`コマンドからファイルの送信と管理ができます。

**29**:

sing-boxの設定用に[JSON Schema](/configuration/schema/)を提供するようになりました。対応エディタで入力補完と検証ができます。ドキュメントとともに公開されるスキーマは、新しいトップレベルフィールド`$schema`で選択できます。また、新しい`sing-box schema`コマンドで、現在のバイナリとそのビルドタグに合ったスキーマを生成できます。

**30**:

ルールセットの[`tag`](/configuration/rule-set/#tag)フィールドにタグのリストを指定し、ほかのオプションを共有する複数のルールセットを一度に定義できるようになりました。`path`または`url`内のプレースホルダ`{tag}`は各タグに置き換えられます。新しい[`initial_path`](/configuration/rule-set/#initial_path)オプションでリモートルールセットの初期コンテンツを指定できます。

**31**:

新しい[sing-box for Desktop](/clients/desktop/)は、sing-boxのほかの標準GUIクライアントと同等の操作性を備えています。Windows 10以降（x64 / x86 / arm64）とLinux（x64 / arm64 / armv7l）に対応し、[GitHub Releases](https://github.com/SagerNet/sing-box/releases)で配布しています。

**32**:

iOS版[sing-box for Apple](/clients/apple/)に脱獄環境向けのビルドを追加しました。ルートレス脱獄済みのiOS 15.0以降向けに`.deb`パッケージを[GitHub Releases](https://github.com/SagerNet/sing-box/releases)（`SFI-iphoneos-arm64.deb`）で配布しています。App Store版やTestFlight版では利用できない機能として、デバイス上での[Tailscale SSHサーバ](/configuration/endpoint/tailscale/#ssh_server)の実行と、ルーティングルールおよびDNSルールでの[プロセスのマッチング](/configuration/route/rule/#process_name)に対応しています。

**33**:

LinuxパッケージとDockerイメージを4つのチャネルで公開するようになりました。`sing-box` / `latest`（安定版）、`sing-box-beta` / `latest-beta`（安定版のプレリリース）、`sing-box-testing` / `latest-testing`（testingブランチ）、`sing-box-oldstable` / `latest-oldstable`（1つ前の安定版ブランチ）です。

**34**:

メンテナンス上の理由により、sing-box 1.14.0のコンパイルにはGo 1.25以降が必要です。

#### 1.14.0-rc.5

* 不具合の修正と改善

#### 1.13.21

* 不具合の修正と改善

#### 1.14.0-rc.4

* 不具合の修正と改善

#### 1.13.20

* 不具合の修正と改善

#### 1.14.0-rc.2

* Appleプラットフォームのクライアントを新しいApple開発者アカウントに移行 **1**
* 不具合の修正と改善

**1**:

macOSスタンドアロンクライアントのプロファイルと設定は引き継がれません。[移行](/migration/#macosスタンドアロンクライアントのデータの移行)を参照してください。

#### 1.14.0-rc.1

* 不具合の修正と改善

#### 1.13.19

* 不具合の修正と改善

#### 1.14.0-beta.16

* 不具合の修正と改善

#### 1.14.0-beta.15

* `api`コマンドを追加 **1**
* Taildropに対応 **2**
* Tailscaleエンドポイントに`listen_port`オプションを追加
* 不具合の修正と改善

**1**:

新しい`sing-box api`コマンドは[APIサービス](/configuration/service/api/)用のCLIクライアントで、GUIクライアントやダッシュボードと同じ操作ができます。

**2**:

[Tailscale](/configuration/endpoint/tailscale/)エンドポイントで、Tailscaleのファイル共有機能[Taildrop](https://tailscale.com/kb/1106/taildrop)を利用できるようになりました。受信したファイルは新しい[`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)オプションで指定したディレクトリ（デフォルトは`Taildrop`）に保存されます。GUIクライアント、ダッシュボード、または新しい`sing-box api`コマンドからファイルの送信と管理ができます。

#### 1.14.0-beta.14

* 不具合の修正と改善

#### 1.13.18

* NaiveProxyをv150.0.7871.63-1に更新
* 不具合の修正と改善

#### 1.14.0-beta.10

* 不具合の修正と改善

#### 1.14.0-beta.7

* Hysteria2でChromeのQUICフィンガープリントの模倣に対応 **1**
* quic-goをv0.61.0に更新
* Tailscaleをv1.102.1に更新
* gVisorを20260727.0に更新
* 不具合の修正と改善

**1**:

Hysteria2のクライアント接続ではデフォルトでChromeのQUICハンドシェイクを模倣し、ハンドシェイクのフィンガープリントによるトラフィックの識別を難しくします。ChromeはEd25519のサポートを宣言しないため、Ed25519証明書を使用するサーバではハンドシェイクに失敗します。[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)を参照してください。

#### 1.14.0-beta.5

* デフォルトでAnyTLSリクエストからクライアントのメタデータを削除 **1**
* NaiveProxyをv150.0.7871.63-1に更新
* 不具合の修正と改善

**1**:

AnyTLSのクライアント実装が **オープンソース版のサーバでは使用されない** メタデータをアップロードしていることが分かりました。一部の事業者がこれをユーザのプロファイリングや差別的な扱いに利用しているとの報告もあります。そこで、デフォルトでは空にし、必要に応じてカスタマイズできるようにしました。[AnyTLSクライアントのメタデータ](/manual/misc/anytls-client-metadata/)を参照してください。

#### 1.13.16

* デフォルトでAnyTLSリクエストからクライアントのメタデータを削除 **1**
* 不具合の修正と改善

**1**:

AnyTLSのクライアント実装が **オープンソース版のサーバでは使用されない** メタデータをアップロードしていることが分かりました。一部の事業者がこれをユーザのプロファイリングや差別的な扱いに利用しているとの報告もあります。そこで、デフォルトでは空にし、必要に応じてカスタマイズできるようにしました。[AnyTLSクライアントのメタデータ](/manual/misc/anytls-client-metadata/)を参照してください。

#### 1.14.0-beta.4

* 不具合の修正と改善

#### 1.13.15

* 不具合の修正と改善

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/)に対応 **1**
* 不具合の修正と改善

**1**:

sing-boxの設定用にJSON Schemaを提供するようになりました。対応エディタで入力補完と検証ができます。ドキュメントとともに公開されるスキーマは、新しいトップレベルフィールド`$schema`で選択できます。また、新しい`sing-box schema`コマンドで、現在のバイナリとそのビルドタグに合ったスキーマを生成できます。

また、macOS、Android、Windows、LinuxのGUIクライアントでJSONエディタの操作性を改善し、スキーマに基づく入力補完に対応しました。

#### 1.14.0-beta.1

* ルールセットのマッチングで動作が未定義だったケースを修正 **1**
* DNSレスポンスの並列評価に対応 **2**
* 不具合の修正と改善

**1**:

ルールセットのマッチングについては従来、ルールセット内のルールのフィールドを参照元のルールにマージして照合すると説明してきました。しかし、この説明が直感に合うのは、ルールセットに`invert`を指定しない`default`ルールが1つだけある場合に限られます。今後はこの場合にのみマージして照合します。それ以外のルールセットは`other field`として扱われ、含まれるルールのいずれかが単独でマッチすればマッチします。今回修正したケースでの従来の動作は事実上未定義で、直感に反し、理解が難しいものでした。そのため、設定した本人にもなぜ動作するのか分からなかったケースを除き、破壊的変更とは考えていません。

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate)で各レスポンスに`tag`を割り当てられるため、複数の評価済みレスポンスを保持し、タグを指定した[`match_response`](/configuration/dns/rule/#match_response)ルールで選択できます。新しい[`race`](/configuration/dns/rule_action/#race)フィールドを使用すると、レスポンスに依存するルールが並列に評価され、最初にマッチしたルールが適用されて残りのクエリはキャンセルされます。新しい`speculative`オプションを使用すると、並列評価の完了を待たずに`evaluate`と`route`のクエリを開始できます。使われないクエリが発生する可能性と引き換えに、レイテンシを短縮できます。

#### 1.14.0-alpha.50

* OpenVPNの相互運用性を向上 **1**
* OpenConnectの相互運用性を向上 **2**
* Fortinetのホストチェックに対応 **3**
* 不具合の修正と改善

**1**:

OpenVPNクライアントとサーバで、静的鍵モード、従来の暗号とダイジェストの追加、およびOpenVPN互換の証明書の目的、鍵用途、拡張鍵用途、証明書プロファイルの検証により、より多くの既存環境と相互運用できるようになりました。トンネルのアドレス割り当て、MSSの計算、リプレイウィンドウ、タイマー、TLS再ネゴシエーションについても、対応するOpenVPNオプションが増えました。新しい[OpenVPN DNSサーバ](/configuration/dns/server/openvpn/)ではOpenVPNサーバがプッシュする新旧両形式のDNSオプションを使用でき、sing-boxサーバからも両形式をプッシュできます。

**2**:

OpenConnectクライアントで既存の認証セッション、OIDC Bearer認証、プラットフォームとAnyConnectモバイルクライアントの追加識別フィールド、AnyConnectの圧縮に対応しました。MTU、DPDと再接続のタイミング、TCPキープアライブ、TLSの信頼設定と証明書ピンニングも設定できます。新しい[OpenConnect DNSサーバ](/configuration/dns/server/openconnect/)では、プッシュされたスプリットDNSリゾルバに加え、設定で有効にすれば通常のリゾルバも使用できます。

**3**:

[OpenConnectクライアント](/configuration/endpoint/openconnect/)エンドポイントの新しい[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check)オプションでFortinetのホストチェック結果を送信できるようになりました。

#### 1.14.0-alpha.48

* AnyConnectでSSOに対応 **1**
* [デスクトップクライアントアプリ](/clients/desktop/)でLinuxに対応 **2**
* 不具合の修正と改善

**1**:

[OpenConnectクライアント](/configuration/endpoint/openconnect/)エンドポイントでCisco AnyConnectサーバのSSO（シングルサインオン）認証に対応しました。sing-boxのGUIクライアントから利用できます。

**2**:

Linux版（x64 / arm64 / armv7l）の[sing-box for Desktop](/clients/desktop/)を[GitHub Releases](https://github.com/SagerNet/sing-box/releases)からダウンロードできるようになりました。

#### 1.14.0-alpha.47

* OpenVPNクライアントとサーバに対応 **1**
* OpenConnectクライアントに対応 **2**
* 不具合の修正と改善

**1**:

新しい[OpenVPNクライアント](/configuration/endpoint/openvpn-client/)と[OpenVPNサーバ](/configuration/endpoint/openvpn-server/)のエンドポイントは、標準のOpenVPNクライアントおよびサーバと互換性があります。sing-boxのGUIクライアントと[ダッシュボード](https://github.com/SagerNet/sing-box-dashboard)から対話式のクライアント認証を行えます。

**2**:

新しい[OpenConnectクライアント](/configuration/endpoint/openconnect/)エンドポイントは、Cisco AnyConnect、GlobalProtect、Fortinet、F5、Pulse Connect Secure、Juniper Network ConnectのVPNサーバに対応しています。sing-boxのGUIクライアントと[ダッシュボード](https://github.com/SagerNet/sing-box-dashboard)から対話式認証を行えます。

#### 1.14.0-alpha.46

* ルールセットで複数のタグに対応 **1**
* 新しいUDP NATオプションを追加 **2**
* 不具合の修正と改善

**1**:

ルールセットの[`tag`](/configuration/rule-set/#tag)フィールドにタグのリストを指定し、ほかのオプションを共有する複数のルールセットを一度に定義できるようになりました。`path`または`url`内のプレースホルダ`{tag}`は各タグに置き換えられます。

**2**:

新しい[UDP NAT](/configuration/shared/udp-nat/)フィールド[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)、[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering)、[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max)で、TUNおよびTProxyインバウンドとWireGuardエンドポイントのNATマッピングとフィルタリングの動作、およびUDP NATセッションの最大数を設定できます。

#### 1.14.0-alpha.45

* Windowsクライアントアプリを改善 **1**
* 不具合の修正と改善

**1**:

[Windowsクライアント](/clients/desktop/)にアップデータを追加し、Windows標準の共有機能でsing-boxプロファイルとJSONファイルを共有できるようにしました。Tailscale SSHターミナルも修正しました。GUIクライアントでは、[Tailscale SSHサーバ](/configuration/endpoint/tailscale/#ssh_server)が任意のローカルユーザのセッションを開けるようになりました。コマンドラインクライアントでは引き続きsing-boxを実行しているユーザに限られます。また、ネットワークと無関係な特権を使用する設定はデフォルトで拒否されるようになりました。許可するには安全でないモードを使用できます。

#### 1.14.0-alpha.44

* [新しいWindowsクライアントアプリ](/clients/desktop/)を公開 **1**
* 不具合の修正と改善

**1**:

新しい[Windowsクライアント](/clients/desktop/)は、sing-boxのほかの標準GUIクライアントと同等の操作性を備えています。Windows 10以降（x64 / x86 / arm64）に対応し、[GitHub Releases](https://github.com/SagerNet/sing-box/releases)でインストーラ（`SFW-<version>-<architecture>.exe`）を配布しています。

#### 1.14.0-alpha.43

* ネットワーク名前空間に対応 **1**
* 不具合の修正と改善

**1**:

新しい[`network_namespaces`](/configuration/network-namespace/)オプションで、インバウンドとアウトバウンド用のLinuxネットワーク名前空間を定義できます。TUNの新しい[`netns`](/configuration/inbound/tun/#netns)フィールド、および[リッスン](/configuration/shared/listen/#netns)と[ダイヤル](/configuration/shared/dial/#netns)の既存の`netns`フィールドからタグで参照します。

[`unshare`](/configuration/network-namespace/unshare/)タイプでは、root権限なしで起動時に名前空間を作成します。root権限のないsing-boxでも名前空間内にTUN（`auto_route`と`auto_redirect`を含む）を用意でき、`nsenter`でその名前空間に入ることができます。

#### 1.14.0-alpha.42

* 不具合の修正と改善

#### 1.14.0-alpha.41

* Windowsでbridgeに対応 **1**
* bridgeで`preferred_by`に対応 **2**
* Hysteria2 RealmのIPバージョン制限を追加 **3**
* Hysteria2 Realmのポートマッピングを追加 **4**
* 不具合の修正と改善

**1**:

Windowsでも[`bridge`](/configuration/outbound/bridge/)アウトバウンドを利用できるようになりました。WinDivertを使用しており、管理者権限が必要です。

**2**:

[`bridge`](/configuration/outbound/bridge/)アウトバウンドで[`preferred_by`](/configuration/route/rule/#preferred_by)ルーティングルール項目を使用できるようになりました。`route`ルールの適用条件に`preferred_by`を使用することをお勧めします。[事前マッチ](/configuration/shared/pre-match/)でのみマッチし、ルーティングできないローカルアドレスを除外できます。

**3**:

インバウンドとアウトバウンドの新しい[`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version)フィールドで、Realm接続（STUN、ホールパンチング、およびその結果確立されるQUICパス）を単一のIPバージョンに制限できます。

**4**:

インバウンドとアウトバウンドの新しい[`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping)フィールドで、UPnPまたはNAT-PMP経由でローカルゲートウェイのUDPポートマッピングを維持できます。対応ゲートウェイの背後でホールパンチングの成功率が向上します。

#### 1.14.0-alpha.40

* bridgeアウトバウンドを追加 **1**
* 不具合の修正と改善

**1**:

新しい`bridge`アウトバウンドは`direct`のL3版で、TUNやほかのL3エンドポイントからのL3トラフィック（TCP、UDP、ICMP）をL3からL4への変換を経ずにネットワークインターフェイスから直接送出します。利用には特権が必要です。Linux、macOS、root化済みのAndroid、脱獄済みのiOSに対応しています。

[ブリッジ](/configuration/outbound/bridge/)を参照してください。

#### 1.14.0-alpha.39

* L3転送に対応 **1**
* 不具合の修正と改善

**1**:

sing-box 1.13.0で導入したICMPプロキシに続き、L3インバウンド（TUN、WireGuard、Tailscale）からのTCPおよびUDPトラフィックを、L3からL4への変換を経ずに、L3のままWireGuardおよびTailscaleエンドポイントに直接転送できるようになりました。

[事前マッチ](/configuration/shared/pre-match/)を参照してください。

#### 1.14.0-alpha.38

* Snellプロトコルに対応 **1**
* 不具合の修正と改善

**1**:

Surgeはソースコードの非公開と普及の抑制によって[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)の秘匿性を維持できると考えていますが、2026年にはすでにそれは不可能です。それでもSnellには、TCPのセマンティクスを完全に保った多重化やトラフィック特性の多様性など、ランダムなトラフィックを生成するほかのプロトコルにはない利点があります。そこで、車輪の再発明を避け、Snellを[Goで実装しました](https://github.com/SagerNet/sing-snell)。v5のQUICプロキシを除く全機能を備え、動作を公式実装にできる限り近づけ、公式実装と同等以上の性能を実現しました。

[Snellインバウンド](/configuration/inbound/snell/)と[Snellアウトバウンド](/configuration/outbound/snell/)を参照してください。

#### 1.13.14

* 不具合の修正と改善

#### 1.14.0-alpha.33

* 脱獄済みiOS向けのリリースを追加 **1**
* 不具合の修正と改善

**1**:

iOS版[sing-box for Apple](/clients/apple/)に脱獄環境向けのビルドを追加しました。ルートレス脱獄済みのiOS 15.0以降向けに`.deb`パッケージを[GitHub Releases](https://github.com/SagerNet/sing-box/releases)（`SFI-iphoneos-arm64.deb`）で配布しています。App Store版やTestFlight版では利用できない機能として、デバイス上での[Tailscale SSHサーバ](/configuration/endpoint/tailscale/#ssh_server)の実行と、ルーティングルールおよびDNSルールでの[プロセスのマッチング](/configuration/route/rule/#process_name)（`process_name`、`process_path`、`user`など）に対応しています。

#### 1.14.0-alpha.32

* APIサービスでダッシュボードに対応 **1**
* USB/IPサービスを追加 **2**
* 不具合の修正と改善

**1**:

[sing-box APIサービス](/configuration/service/api/)の新しい[`dashboard`](/configuration/service/api/#dashboard)オプションで、[sing-box-dashboard](/configuration/service/api/#dashboard)をダウンロード、更新し、サービスのリスナーから直接配信できるようになりました。

**2**:

新しい[USB/IPサーバ](/configuration/service/usbip-server/)サービスと[USB/IPクライアント](/configuration/service/usbip-client/)サービスでは、[USB/IP](https://usbip.sourceforge.net/)プロトコル経由でUSBデバイスをエクスポートおよびインポートできます。標準のUSB/IPとの相互運用性を維持しながらホットプラグに対応した[sing-usbip](https://github.com/SagerNet/sing-usbip)をベースにしています。設定で指定したローカルデバイスのエクスポート（`provider: default`）はLinux、Windows、macOSのCLIから実行でき、管理者権限が必要です（macOSではさらにCGOビルドを使用し、システム整合性保護を無効にする必要があります）。`provider: dynamic`では、macOSとAndroidのGUIクライアントまたは[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)からAPIサービス経由で実行時にデバイスを提供します。

#### 1.14.0-alpha.31

* 不具合の修正と改善

#### 1.14.0-alpha.30

* sing-box APIサービスを導入 **1**
* Apple/Android版にリモート制御を導入 **2**
* sing-box Dashboardを公開 **3**
* 不具合の修正と改善

**1**:

新しい[sing-box APIサービス](/configuration/service/api/)は、実行中のsing-boxインスタンスの監視と制御を行うgRPCサーバです。GUIクライアントがローカルで使用するものと同じインターフェイスを公開します。サービスの状態、ログ、アウトバウンドグループ（選択とURLテスト）、Clashモード、接続追跡に加え、ネットワーク品質テスト、STUNテスト、Tailscaleの操作などのツールも利用できます。

**2**:

AppleプラットフォームとAndroidのGUIクライアントから、APIサービスを実行しているリモートのsing-boxインスタンスを制御できるようになりました。設定でリモートサーバ（URLとシークレット）を登録すると、ダッシュボード、ログ、接続、グループ、ツールの各ページでローカルサービスとリモートインスタンスを切り替えられます。

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)はAPIサービス用の新しいWebクライアントで、GUIクライアントとほぼ同じ操作感で使用できます。公開インスタンスは <http://sing-box-dashboard.sagernet.org> から利用できます（短縮アドレスはdash.sing-box.app）。

#### 1.14.0-alpha.29

* 不具合の修正と改善

#### 1.13.13

* 不具合の修正と改善

#### 1.14.0-alpha.27

* Tailscale SSHサーバを追加 **1**
* 不具合の修正と改善

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server)エンドポイントに[`ssh_server`](/configuration/endpoint/tailscale/#ssh_server)フィールドを追加しました。tailnetのポート22でTailscale SSHサーバを実行します。アクセスはTailscale管理コンソールのSSH ACLで制御し、各接続をローカルユーザにマッピングします（動作はプラットフォームによって異なり、iOSとtvOSにはまだ対応していません）。値には`true`（`{ "enabled": true }`と同等）、または[`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty)、[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp)、[`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding)を追加で設定できるオブジェクトを指定します。

#### 1.14.0-alpha.26

* Hysteria2にgecko難読化を追加 **1**
* 不具合の修正と改善

**1**:

[Hysteria2インバウンド](/configuration/inbound/hysteria2/#obfstype)と[アウトバウンド](/configuration/outbound/hysteria2/#obfstype)に、既存の`salamander`に加えて新しいQUICトラフィック難読化方式`gecko`を追加しました。Geckoでは[`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size)（デフォルトは512）と[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)（デフォルトは1200）を設定できます。

#### 1.14.0-alpha.25

* Tailscaleエンドポイントのダイヤルフィールドの非推奨指定を撤回し、`control_http_client`を削除 **1**
* 不具合の修正と改善

**1**:

`1.14.0-alpha.13`で導入した[Tailscale](/configuration/endpoint/tailscale/)エンドポイントの`control_http_client`フィールドを削除し、[ダイヤルフィールド](/configuration/endpoint/tailscale/#ダイヤルフィールド)の非推奨指定を撤回しました。

#### 1.13.12

* NaiveProxyをv148.0.7778.96-1に更新
* 不具合の修正と改善

#### 1.14.0-alpha.22

* Hysteria Realmサービスを追加し、Hysteria2のNATトラバーサルに対応 **1**
* 不具合の修正と改善

**1**:

新しい[Hysteria Realmサービス](/configuration/service/hysteria-realm/)は、Hysteria2でNATトラバーサルを行うためのランデブーサービスです。NATの背後にあるHysteria2サーバは新しいインバウンドフィールド[`realm`](/configuration/inbound/hysteria2/#realm)でRealmに登録し、クライアントは新しいアウトバウンドフィールド[`realm`](/configuration/outbound/hysteria2/#realm)でRealm経由でサーバに接続します。

#### 1.14.0-alpha.21

* TUNのDNSモードをカスタマイズ可能にし、デフォルトでインターフェイスのDNSをハイジャック **1**
* mDNSサーバを追加 **2**
* DNSルール項目`preferred_by`を追加 **3**
* ローカルDNSサーバで近隣情報に基づくホスト名解決に対応 **4**
* NaiveProxyを148.0.7778.96-1に更新
* TLS偽装方式を追加し、ルーティングルールアクションに対応 **5**
* 不具合の修正と改善

**1**:

TUNインバウンドに[`dns_mode`](/configuration/inbound/tun/#dns_mode)と[`dns_address`](/configuration/inbound/tun/#dns_address)を追加しました。デフォルトの`hijack`モードでは、プラットフォーム標準のインターフェイスDNS（Linuxでは`systemd-resolved`、WindowsおよびAppleではインターフェイスごとのDNS）を設定し、OSレベルでDNSをハイジャックします。Linuxでは`iproute2`ルール、`auto_redirect`が有効な場合はnftablesのDNAT、Windowsで`strict_route`が有効な場合はWFPフィルタを使用します。

**2**:

新しい[mDNSサーバ](/configuration/dns/server/mdns/)はローカルネットワーク上でマルチキャストを使用してクエリを送信します。デフォルトの[ローカルDNSサーバ](/configuration/dns/server/local/)でも`*.local.`とIPv4/IPv6のリンクローカル逆引きゾーンを解決できるようになりました。

**3**:

新しいDNSルール項目[`preferred_by`](/configuration/dns/rule/#preferred_by)は、指定したDNSサーバが優先的に解決するドメインにマッチします。対応するサーバタイプは`hosts`、`local`、`mdns`、`tailscale`、`resolved`です。[Tailscale](/configuration/dns/server/tailscale/)、[Hosts](/configuration/dns/server/hosts/)、[Resolved](/configuration/dns/server/resolved/)の設定例を更新し、従来の`evaluate` + `ip_accept_any` + `respond`の組み合わせをこのルール項目に置き換えました。

**4**:

ローカルDNSサーバに[`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain)を追加しました。サフィックス（それぞれ`.`で始まるもの）を指定すると、その配下の単一ラベルのホストに対するA/AAAAクエリには上流サーバに問い合わせず、[近隣リゾルバ](/configuration/shared/neighbor/)の情報を使って応答します（設定例は`[".", ".lan"]`）。

**5**:

[偽装方式](/configuration/shared/tls/#spoof_method)に`wrong-ack`、`wrong-md5`、`wrong-timestamp`を追加しました。また、ルーティングルールアクションに[`tls_spoof`](/configuration/route/rule_action/#tls_spoof)と[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method)を追加し、アウトバウンドのTLS設定なしでルールごとにTLS偽装を行えるようにしました。

#### 1.14.0-alpha.20

* 不具合の修正と改善

#### 1.14.0-alpha.19

* 設定の整形時にコメントを保持
* SSHアウトバウンドに暗号、MAC、鍵交換のアルゴリズムを指定するオプションを追加 **1**
* DNSクエリのタイムアウトオプションを追加 **2**
* 不具合の修正と改善

**1**:

[SSH](/configuration/outbound/ssh/#cipher)を参照してください。

**2**:

[`dns.timeout`](/configuration/dns/#timeout)を追加しました。[DNSルールアクション](/configuration/dns/rule_action/#timeout)と[`resolve`ルーティングルールアクション](/configuration/route/rule_action/#timeout)でクエリごとに上書きできます。また、[`domain_resolver`](/configuration/shared/dial/#domain_resolver)に`timeout`フィールドを追加しました。

#### 1.14.0-alpha.18

* WindowsのTLSエンジンを追加 **1**
* 不具合の修正と改善

**1**:

アウトバウンドTLSの[`engine`](/configuration/shared/tls/#engine)に新しい値`windows`を指定すると、SSPI経由でSchannelを使用してTLSハンドシェイクを行います。Windowsビルド17763以降（Windows 10バージョン1809、Windows Server 2019以降）でのみ使用できます。TLS 1.3のネゴシエーションにはWindows 11またはWindows Server 2022以降が必要です。

#### 1.13.11

* 1.13.9で発生したプロセス検索の不具合を修正
* 不具合の修正と改善

#### 1.14.0-alpha.16

* IPアドレス証明書用のACMEプロファイルに対応 **1**
* 不具合の修正と改善

**1**:

[ACME証明書プロバイダ](/configuration/shared/certificate-provider/acme/#profile)を参照してください。

#### 1.13.10

* 1.13.9で発生したプロセス検索の不具合を修正

#### 1.14.0-alpha.15

* Tailscale DNSで検索ドメインに対応 **1**
* 不具合の修正と改善

**1**:

[Tailscale DNSサーバ](/configuration/dns/server/tailscale/#accept_search_domain)を参照してください。

#### 1.13.9

* 不具合の修正と改善

#### 1.14.0-alpha.13

* HTTPクライアントを統一 **1**
* AppleのHTTPエンジンとTLSエンジンを追加 **2**
* HTTP/2とQUICのパラメータを統一 **3**
* TLS偽装機能を追加 **4**
* 不具合の修正と改善

**1**:

新しいトップレベルオプション[`http_clients`](/configuration/shared/http-client/)で、再利用可能なHTTPクライアント（エンジン、バージョン、ダイヤラー、TLS、HTTP/2およびQUICのパラメータ）を定義できます。外部にHTTPリクエストを送信するコンポーネント（リモートルールセット、ACMEとCloudflare Origin CAの証明書プロバイダ、DERPの`verify_client_url`、Tailscaleの`control_http_client`）では、各コンポーネントに直接記述していたダイヤルとTLSのフィールドに代わり、インラインのHTTPクライアントオブジェクトまたは`http_clients`のエントリのタグを指定できます。

[`route.default_http_client`](/configuration/route/#default_http_client)でリモートルールセットのデフォルトHTTPクライアントを選択します。空の場合は`http_clients`の最初のエントリが使用されます。従来のフォールバック動作（`http_clients`が空の場合にデフォルトのアウトバウンドを使用）は非推奨となり、リモートルールセットの従来の`download_detour`オプションおよびTailscaleエンドポイントの従来のダイヤラーフィールドとともにsing-box 1.16.0で削除される予定です。

**2**:

Appleプラットフォームでは、新しい`apple`エンジンを次の2か所で個別に利用できます。

* [HTTPクライアントの`engine`](/configuration/shared/http-client/#engine)では、`NSURLSession`経由でHTTPリクエストを送信します。
* アウトバウンドTLSの[`engine`](/configuration/shared/tls/#engine)では、TCPで直接接続するTLSクライアントのハンドシェイクに`Network.framework`を使用します。

どちらのエンジンにもプラットフォーム上の制約があります。詳しくは各フィールドの説明を参照してください。

**3**:

[HTTP/2](/configuration/shared/http2/)と[QUIC](/configuration/shared/quic/)のパラメータ（`idle_timeout`、`keep_alive_period`、`stream_receive_window`、`connection_receive_window`、`max_concurrent_streams`、`initial_packet_size`、`disable_path_mtu_discovery`）を、QUICベースのアウトバウンド（[Hysteria](/configuration/outbound/hysteria/)、[Hysteria2](/configuration/outbound/hysteria2/)、[TUIC](/configuration/outbound/tuic/)）とHTTP/2またはHTTP/3を使用するHTTPクライアントで共通化しました。

これに伴い、Hysteria v1の調整用フィールド`recv_window_conn`、`recv_window`、`recv_window_client`、`max_conn_client`、`disable_mtu_discovery`は非推奨となり、sing-box 1.16.0で削除される予定です。

**4**:

アウトバウンドTLSに[`spoof`](/configuration/shared/tls/#spoof)と[`spoof_method`](/configuration/shared/tls/#spoof_method)のフィールドを追加しました。有効にすると、実際のハンドシェイクの前に、許可リストにあるSNIを含む偽のClientHelloを送信し、SNIフィルタリングを行うミドルボックスを欺きます。LinuxとmacOSでは`CAP_NET_RAW`と`CAP_NET_ADMIN`またはroot権限が、Windowsでは管理者権限が必要です（ARM64には未対応）。サーバ名にIPアドレスを直接指定することはできません。

#### 1.14.0-alpha.12

* fake-ip DNSサーバでアドレスタイプが未設定の場合にSUCCESSを返すよう修正
* 不具合の修正と改善

#### 1.13.8

* NaiveProxyをv147.0.7727.49-1に更新
* fake-ip DNSサーバでアドレスタイプが未設定の場合にSUCCESSを返すよう修正
* 不具合の修正と改善

#### 1.14.0-alpha.11

* 楽観的DNSキャッシュを追加 **1**
* NaiveProxyを147.0.7727.49に更新
* 不具合の修正と改善

**1**:

楽観的DNSキャッシュでは、期限切れのキャッシュ済みレスポンスを直ちに返し、バックグラウンドで更新します。これにより、繰り返し実行するクエリのテールレイテンシを短縮できます。DNSオプションの[`optimistic`](/configuration/dns/#optimistic)で有効にでき、新しいキャッシュファイルオプション[`store_dns`](/configuration/experimental/cache-file/#store_dns)で再起動後も保持できます。DNSルールアクションと`resolve`ルーティングルールアクションでは、クエリごとに[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache)フィールドも使用できます。

これに伴い、DNSオプション`independent_cache`とキャッシュファイルオプション`store_rdrc`（`store_dns`に置き換え）は非推奨となりました。両方ともsing-box 1.16.0で削除される予定です。[移行](/migration/#独立dnsキャッシュの移行)を参照してください。

#### 1.14.0-alpha.10

* `evaluate` DNSルールアクションとレスポンスマッチフィールドを追加 **1**
* 内部DNSルックアップにも`ip_version`と`query_type`を適用 **2**
* ルーティングルール、DNSルール、ヘッドレスルールに`package_name_regex`項目を追加 **3**
* cloudflaredインバウンドを追加 **4**
* 不具合の修正と改善

**1**:

レスポンスマッチフィールド（[`response_rcode`](/configuration/dns/rule/#response_rcode)、[`response_answer`](/configuration/dns/rule/#response_answer)、[`response_ns`](/configuration/dns/rule/#response_ns)、[`response_extra`](/configuration/dns/rule/#response_extra)）は評価済みのDNSレスポンスと照合します。新しい[`match_response`](/configuration/dns/rule/#match_response)フィールドで有効にすると、先行する[`evaluate`](/configuration/dns/rule_action/#evaluate) DNSルールアクションによって値が設定されます。評価済みのレスポンスは[`respond`](/configuration/dns/rule_action/#respond)アクションでそのまま返すこともできます。

これに伴い、DNSルールの従来のアドレスフィルタフィールド（`ip_cidr`、`ip_is_private`を`match_response`なしで使用する場合）、従来のDNSルールアクションオプション`strategy`、従来のDNSルール項目`rule_set_ip_cidr_accept_empty`は非推奨となりました。いずれもsing-box 1.16.0で削除される予定です。[移行](/migration/#アドレスフィルタフィールドからレスポンスマッチングへの移行)を参照してください。

**2**:

DNSルールの`ip_version`と`query_type`、および参照先のルールセットの`query_type`が、すべてのDNSルール評価で有効になりました。特定のDNSサーバを対象としない内部ドメイン解決（例として、`server`を設定していない`resolve`ルーティングルールアクション）でのマッチングも含みます。同じDNS設定でこれらのフィールドと **1** で非推奨になった従来のDNSフィールドを併用することはできなくなり、起動時にエラーになります。[移行](/migration/#dnsルールにおけるip_versionとquery_typeの動作変更)を参照してください。

**3**:

[ルーティングルール](/configuration/route/rule/#package_name_regex)、[DNSルール](/configuration/dns/rule/#package_name_regex)、[ヘッドレスルール](/configuration/rule-set/headless-rule/#package_name_regex)を参照してください。

**4**:

[Cloudflared](/configuration/inbound/cloudflared/)を参照してください。

#### 1.13.7

* 不具合の修正と改善

#### 1.13.6

* 不具合の修正と改善

#### 1.14.0-alpha.8

* Hysteria2にBBRプロファイルとホップ間隔のランダム化を追加 **1**
* 不具合の修正と改善

**1**:

[Hysteria2インバウンド](/configuration/inbound/hysteria2/#bbr_profile)と[Hysteria2アウトバウンド](/configuration/outbound/hysteria2/#bbr_profile)を参照してください。

#### 1.13.5

* 不具合の修正と改善

#### 1.14.0-alpha.7

* 不具合の修正と改善

#### 1.13.4

* 不具合の修正と改善

#### 1.14.0-alpha.4

* ACMEの実装を証明書プロバイダ方式に移行 **1**
* Cloudflare Origin CA証明書プロバイダを追加 **2**
* Tailscale証明書プロバイダを追加 **3**
* 不具合の修正と改善

**1**:

[証明書プロバイダ](/configuration/shared/certificate-provider/)と[移行](/migration/#インラインacmeから証明書プロバイダへの移行)を参照してください。

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca)を参照してください。

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale)を参照してください。

#### 1.13.3

* リリースにOpenWrtとAlpineのAPKパッケージを追加 **1**
* macOS 10.13 High Sierraにバックポート **2**
* OCMサービスでResponses APIのWebSocketに対応 **3**
* 不具合の修正と改善

**1**:

AlpineのAPKファイルは、`linux`をファイル名に使用することで、`openwrt`プレフィックスを使用するOpenWrtのAPKファイルと区別しています。

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

従来のmacOS向けバイナリ（サフィックスは`-legacy-macos-10.13`）がmacOS 10.13 High Sierraに対応しました。[SagerNet/go](https://github.com/SagerNet/go)のパッチを適用したGo 1.25でビルドしています。

**3**:

[OCM](/configuration/service/ocm)を参照してください。

#### 1.12.24

* 不具合の修正と改善

#### 1.14.0-alpha.2

* リリースにOpenWrtとAlpineのAPKパッケージを追加 **1**
* macOS 10.13 High Sierraにバックポート **2**
* OCMサービスでResponses APIのWebSocketに対応 **3**
* 不具合の修正と改善

**1**:

AlpineのAPKファイルは、`linux`をファイル名に使用することで、`openwrt`プレフィックスを使用するOpenWrtのAPKファイルと区別しています。

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

従来のmacOS向けバイナリ（サフィックスは`-legacy-macos-10.13`）がmacOS 10.13 High Sierraに対応しました。[SagerNet/go](https://github.com/SagerNet/go)のパッチを適用したGo 1.25でビルドしています。

**3**:

[OCM](/configuration/service/ocm)を参照してください。

#### 1.14.0-alpha.1

* ルール項目`source_mac_address`と`source_hostname`を追加 **1**
* TUNオプション`include_mac_address`と`exclude_mac_address`を追加 **2**
* NaiveProxyを145.0.7632.159に更新 **3**
* 不具合の修正と改善

**1**:

近隣解決により、LAN内のデバイスをMACアドレスとホスト名で照合する新しいルール項目を追加しました。LinuxとmacOS、およびAndroidとmacOSのGUIクライアントで利用できます。

[ルーティングルール](/configuration/route/rule/#source_mac_address)、[DNSルール](/configuration/dns/rule/#source_mac_address)、[近隣解決](/configuration/shared/neighbor/)を参照してください。

**2**:

MACアドレスでTUNルーティングの対象デバイスを限定または除外できます。Linuxで`auto_route`と`auto_redirect`の両方を有効にした場合にのみ使用できます。

[TUN](/configuration/inbound/tun/#include_mac_address)を参照してください。

**3**:

この更新はNaiveProxy公式のものではありません。Project SがメンテナンスしているChromiumのコードベースを更新したものです。

#### 1.13.2

* 不具合の修正と改善

#### 1.13.1

* 不具合の修正と改善

#### 1.12.14

* 修正をバックポート

#### 1.13.0

1.12以降の主な変更点

* NaiveProxyアウトバウンドを追加 **1**
* `auto_redirect`で事前マッチに対応 **2**
* `auto_redirect`を改善 **3**
* Chrome Root Storeの証明書オプションを追加 **4**
* ACME DNS-01チャレンジプロバイダに新しいオプションを追加 **5**
* LinuxとWindowsでWi-Fiの状態の取得に対応 **6**
* TLSオプションに楕円曲線の優先順位、公開鍵のSHA256によるピンニング、mTLS、ECHの`query_server_name`を追加 **7**
* kTLSに対応 **8**
* ICMPエコー（ping）のプロキシに対応 **9**
* ルール項目`interface_address`、`network_interface_address`、`default_interface_address`を追加 **10**
* ルーティングルール項目`preferred_by`を追加 **11**
* `local` DNSサーバを改善 **12**
* リッスンフィールドとダイヤルフィールドに`disable_tcp_keep_alive`、`tcp_keep_alive`、`tcp_keep_alive_interval`のオプションを追加 **13**
* ダイヤルフィールドに`bind_address_no_port`オプションを追加 **14**
* Tailscaleエンドポイントにシステムインターフェイス、リレーサーバ、タグ広告のオプションを追加 **15**
* Claude Code Multiplexerサービスを追加 **16**
* OpenAI Codex Multiplexerサービスを追加 **17**
* Apple/Android版のGUIをリファクタリング
* Apple/Android版で[QRS](https://github.com/qifi-dev/qrs)を使った設定の共有に対応
* Android版でXposedによるVPN検出対策に対応
* Go 1.23のサポートを終了 **18**
* Android 5.0のサポートを終了 **19**
* uTLSをv1.8.2に更新 **20**
* quic-goをv0.59.0に更新
* gVisorをv20250811に更新
* Tailscaleをv1.92.4に更新

**1**:

NaiveProxyアウトバウンドでQUIC、ECH、UDP over TCP、およびQUIC輻輳制御の設定に対応しました。

Appleプラットフォーム、Android、Windows、および一部のLinuxアーキテクチャでのみ利用できます。Windows版のリリースには毎回`libcronet.dll`が含まれます。このファイルは`sing-box.exe`と同じディレクトリ、または`PATH`に含まれるディレクトリに置いてください。

[NaiveProxyアウトバウンド](/configuration/outbound/naive/)を参照してください。

**2**:

`auto_redirect`でルーティングルールに基づき、接続ごとにsing-boxをバイパスできるようになりました。

この機能のために新しいルールアクション`bypass`を導入しました。事前マッチでマッチすると、sing-boxをバイパスして直接接続します。

この機能はLinuxで`auto_redirect`を有効にした場合に利用できます。

[事前マッチ](/configuration/shared/pre-match/)と[ルールアクション](/configuration/route/rule_action/#bypass)を参照してください。

**3**:

互換性の問題を解消するため、`auto_redirect`ではデフォルトでMPTCP接続を拒否するようになりました。新しい`exclude_mptcp`オプションで、sing-boxをバイパスするように変更できます。

システムのデフォルトルール（32766はmain、32767はdefault）の後に評価されるフォールバック用のiproute2ルールを追加しました。システムのテーブルに経路が見つからなかった場合に、トラフィックが確実にsing-boxのテーブルに送られます。ルールのインデックスは`auto_redirect_iproute2_fallback_rule_index`（デフォルトは32768）で変更できます。

[TUN](/configuration/inbound/tun/#exclude_mptcp)を参照してください。

**4**:

証明書ストアの選択肢として`mozilla`に加え、`chrome`を追加しました。どちらのストアでも中国に拠点を置く認証局の証明書を除外します。

[証明書](/configuration/certificate/#store)を参照してください。

**5**:

[DNS-01チャレンジ](/configuration/shared/dns01_challenge/)を参照してください。

**6**:

LinuxとWindowsでsing-boxがWi-Fiの状態を監視し、`wifi_ssid`と`wifi_bssid`に基づくルーティングルールを使用できるようになりました。

[Wi-Fiの状態](/configuration/shared/wifi-state/)を参照してください。

**7**:

[TLS](/configuration/shared/tls/)を参照してください。

**8**:

TLSインバウンドに`kernel_tx`と`kernel_rx`のオプションを追加しました。Linux 5.1以降でTLS 1.3を使用する場合に、`splice(2)`によるカーネルレベルのTLSオフロードを有効にできます。

[TLS](/configuration/shared/tls/)を参照してください。

**9**:

sing-boxでICMPエコー（ping）リクエストをプロキシできるようになりました。ルーティングルールで新しいネットワークタイプ`icmp`を使用できます。TUN、WireGuard、Tailscaleの各インバウンドからDirect、WireGuard、Tailscaleの各アウトバウンドへの転送に対応しています。`reject`アクションでもICMPエコーリクエストに応答できます。

**10**:

インターフェイスのIPアドレスに基づいてマッチする新しいルール項目を追加しました。ルーティングルール、DNSルール、ルールセットで使用できます。

**11**:

アウトバウンドが優先する経路にマッチします。TailscaleではMagicDNSドメインとピアの許可IP、WireGuardではピアの許可IPが対象です。

**12**:

`local` DNSサーバでプラットフォーム標準の名前解決を使用するようになりました。Appleプラットフォームでは`getaddrinfo`/libresolv、Linuxではsystemd-resolvedのD-Busを使用します。新しい`prefer_go`オプションでこの動作を無効にできます。

[ローカルDNS](/configuration/dns/server/local/)を参照してください。

**13**:

TCPキープアライブを開始するまでのデフォルトの待ち時間を10分から5分に変更しました。

[ダイヤルフィールド](/configuration/shared/dial/#tcp_keep_alive)を参照してください。

**14**:

送信元アドレスに明示的にバインドする際に、Linuxのソケットオプション`IP_BIND_ADDRESS_NO_PORT`を使用できるようになりました。

これにより、複数の接続で同じ送信元ポートを再利用できるため、多数の同時接続を処理するプロキシのスケーラビリティが向上します。

[ダイヤルフィールド](/configuration/shared/dial/#bind_address_no_port)を参照してください。

**15**:

TailscaleエンドポイントでシステムのTUNインターフェイスを作成し、トラフィックを直接処理できるようになりました。リレー接続の受け入れ用に`relay_server_port`と`relay_server_static_endpoints`、ACLタグの広告用に`advertise_tags`のオプションを追加しました。

[Tailscaleエンドポイント](/configuration/endpoint/tailscale/)を参照してください。

**16**:

CCM（Claude Code Multiplexer）サービスでは、カスタムトークンを使ってローカルのClaude Codeサブスクリプションにリモートからアクセスできます。リモートクライアントでのOAuth認証が不要になります。

[CCM](/configuration/service/ccm)を参照してください。

**17**:

[OCM](/configuration/service/ocm)を参照してください。

**18**:

メンテナンス上の理由により、sing-box 1.13.0のコンパイルにはGo 1.24以降が必要です。

**19**:

メンテナンス上の理由により、Android 5.0のサポートはsing-box 1.13.0で終了します。このバージョンでも別途提供するレガシービルド（サフィックスは`-legacy-android-5`）でのみ対応します。

TermuxにはAndroid 7.0以降が必要なため、スタンドアロンバイナリの最小対応バージョンをAndroid 6.0に引き上げました。

**20**:

この更新で、Chrome 120以降のフィンガープリントにパディング拡張が欠けていた問題を修正しました。

また、uTLSのフィンガープリントに関する脆弱性について、ドキュメントに警告を追加しました。uTLSにはアーキテクチャ上の根本的な制約があり、検閲回避には推奨されません。TLSフィンガープリンティング対策にはNaiveProxyを使用してください。

#### 1.12.23

* 不具合の修正と改善

#### 1.13.0-rc.5

* NaiveProxyアウトバウンドで`mipsle`、`mips64le`、`riscv64`、`loong64`に対応

#### 1.12.22

* 不具合の修正と改善

#### 1.13.0-rc.3

* 不具合の修正と改善

#### 1.12.21

* 不具合の修正と改善

#### 1.13.0-rc.2

* 不具合の修正と改善

#### 1.12.20

* 不具合の修正と改善

#### 1.13.0-rc.1

* 不具合の修正と改善

#### 1.12.19

* 不具合の修正と改善

#### 1.13.0-beta.8

* `auto_redirect`にフォールバック用のルーティングルールを追加 **1**
* 不具合の修正と改善

**1**:

システムのデフォルトルール（32766はmain、32767はdefault）の後に評価されるフォールバック用のiproute2ルールを追加しました。システムのテーブルに経路が見つからなかった場合に、トラフィックが確実にsing-boxのテーブルに送られます。

ルールのインデックスは`auto_redirect_iproute2_fallback_rule_index`（デフォルトは32768）で変更できます。

#### 1.12.18

* `auto_redirect`にフォールバック用のルーティングルールを追加 **1**
* 不具合の修正と改善

**1**:

システムのデフォルトルール（32766はmain、32767はdefault）の後に評価されるフォールバック用のiproute2ルールを追加しました。システムのテーブルに経路が見つからなかった場合に、トラフィックが確実にsing-boxのテーブルに送られます。

ルールのインデックスは`auto_redirect_iproute2_fallback_rule_index`（デフォルトは32768）で変更できます。

#### 1.13.0-beta.6

* uTLSをv1.8.2に更新 **1**
* 不具合の修正と改善

**1**:

この更新で、Chrome 120以降のフィンガープリントにパディング拡張が欠けていた問題を修正しました。

また、uTLSのフィンガープリントに関する脆弱性について、ドキュメントに警告を追加しました。uTLSにはアーキテクチャ上の根本的な制約があり、検閲回避には推奨されません。TLSフィンガープリンティング対策にはNaiveProxyを使用してください。

#### 1.12.17

* uTLSをv1.8.2に更新 **1**
* 不具合の修正と改善

**1**:

この更新で、Chrome 120以降のフィンガープリントにパディング拡張が欠けていた問題を修正しました。

また、uTLSのフィンガープリントに関する脆弱性について、ドキュメントに警告を追加しました。uTLSにはアーキテクチャ上の根本的な制約があり、検閲回避には推奨されません。TLSフィンガープリンティング対策にはNaiveProxyを使用してください。

#### 1.13.0-beta.5

* 不具合の修正と改善

#### 1.12.16

* 不具合の修正と改善

#### 1.13.0-beta.4

* Apple/Android版で[QRS](https://github.com/qifi-dev/qrs)を使った設定の共有に対応
* Android版でXposedによるVPN検出対策に対応
* quic-goをv0.59.0に更新
* 不具合の修正と改善

#### 1.13.0-beta.2

* ダイヤルフィールドに`bind_address_no_port`オプションを追加 **1**
* 不具合の修正と改善

**1**:

送信元アドレスに明示的にバインドする際に、Linuxのソケットオプション`IP_BIND_ADDRESS_NO_PORT`を使用できるようになりました。

これにより、複数の接続で同じ送信元ポートを再利用できるため、多数の同時接続を処理するプロキシのスケーラビリティが向上します。

[ダイヤルフィールド](/configuration/shared/dial/#bind_address_no_port)を参照してください。

#### 1.13.0-beta.1

* Tailscaleエンドポイントでシステムインターフェイスに対応 **1**
* 不具合の修正と改善

**1**:

TailscaleエンドポイントでシステムのTUNインターフェイスを作成し、トラフィックを直接処理できるようになりました。

[Tailscaleエンドポイント](/configuration/endpoint/tailscale/#system_interface)を参照してください。

#### 1.12.15

* 不具合の修正と改善

#### 1.13.0-alpha.36

* quic-goをv0.57.1にダウングレード
* 不具合の修正と改善

#### 1.13.0-alpha.35

* `auto_redirect`で事前マッチに対応 **1**
* 不具合の修正と改善

**1**:

`auto_redirect`でルーティングルールに基づき、接続ごとにsing-boxをバイパスできるようになりました。

この機能のために新しいルールアクション`bypass`を導入しました。事前マッチでマッチすると、sing-boxをバイパスして直接接続します。

この機能はLinuxで`auto_redirect`を有効にした場合に利用できます。

[事前マッチ](/configuration/shared/pre-match/)と[ルールアクション](/configuration/route/rule_action/#bypass)を参照してください。

#### 1.13.0-alpha.34

* Chrome Root Storeの証明書オプションを追加 **1**
* ACME DNS-01チャレンジプロバイダに新しいオプションを追加 **2**
* LinuxとWindowsでWi-Fiの状態の取得に対応 **3**
* NaiveProxyを143.0.7499.109に更新
* quic-goをv0.58.0に更新
* Tailscaleをv1.92.4に更新
* Go 1.23のサポートを終了 **4**
* Android 5.0のサポートを終了 **5**

**1**:

証明書ストアの選択肢として`mozilla`に加え、`chrome`を追加しました。どちらのストアでも中国に拠点を置く認証局の証明書を除外します。

[証明書](/configuration/certificate/#store)を参照してください。

**2**:

[DNS-01チャレンジ](/configuration/shared/dns01_challenge/)を参照してください。

**3**:

LinuxとWindowsでsing-boxがWi-Fiの状態を監視し、`wifi_ssid`と`wifi_bssid`に基づくルーティングルールを使用できるようになりました。

[Wi-Fiの状態](/configuration/shared/wifi-state/)を参照してください。

**4**:

メンテナンス上の理由により、sing-box 1.13.0のコンパイルにはGo 1.24以降が必要です。

**5**:

メンテナンス上の理由により、Android 5.0のサポートはsing-box 1.13.0で終了します。このバージョンでも別途提供するレガシービルド（サフィックスは`-legacy-android-5`）でのみ対応します。

TermuxにはAndroid 7.0以降が必要なため、スタンドアロンバイナリの最小対応バージョンをAndroid 6.0に引き上げました。

#### 1.12.14

* 不具合の修正と改善

#### 1.13.0-alpha.33

* 不具合の修正と改善

#### 1.13.0-alpha.32

* NaiveProxyアウトバウンドの`certificate_public_key_sha256`オプションを削除 **1**
* 不具合の修正と改善

**1**:

自己署名証明書を使用するとトラフィックの挙動が大きく変化し、トラフィック分析に耐えるというNaiveProxyの設計目的が損なわれます。この点とメンテナンスコストを考慮し、自己署名証明書の利用を簡単にするために設けた`certificate_public_key_sha256`のサポートを継続する理由はないと判断しました。

#### 1.13.0-alpha.31

* NaiveProxyアウトバウンドでQUICに対応 **1**
* NaiveProxyにQUIC輻輳制御オプションを追加 **2**
* 不具合の修正と改善

**1**:

NaiveProxyアウトバウンドでQUICに対応しました。

[NaiveProxyアウトバウンド](/configuration/outbound/naive/#quic)を参照してください。

**2**:

NaiveProxyのインバウンドとアウトバウンドで、BBRやBBRv2などのQUIC輻輳制御アルゴリズムを設定できるようになりました。

[NaiveProxyインバウンド](/configuration/inbound/naive/#quic_congestion_control)と[NaiveProxyアウトバウンド](/configuration/outbound/naive/#quic_congestion_control)を参照してください。

#### 1.13.0-alpha.30

* NaiveProxyアウトバウンドでECHに対応 **1**
* `tls.ech.query_server_name`オプションを追加 **2**
* WindowsでのNaiveProxyアウトバウンドの不具合を修正 **3**
* OpenAI Codex Multiplexerサービスを追加 **4**
* 不具合の修正と改善

**1**:

[NaiveProxyアウトバウンド](/configuration/outbound/naive/#tls)を参照してください。

**2**:

[TLS](/configuration/shared/tls/#query_server_name)を参照してください。

**3**:

Windows版のリリースには毎回`libcronet.dll`が含まれます。このファイルは`sing-box.exe`と同じディレクトリ、または`PATH`に含まれるディレクトリに置いてください。

**4**:

[OCM](/configuration/service/ocm)を参照してください。

#### 1.13.0-alpha.29

* NaiveProxyアウトバウンドでUDP over TCPに対応 **1**
* 不具合の修正と改善

**1**:

[NaiveProxyアウトバウンド](/configuration/outbound/naive/#udp_over_tcp)を参照してください。

#### 1.13.0-alpha.28

* NaiveProxyアウトバウンドを追加 **1**
* ダイヤルフィールドに`disable_tcp_keep_alive`、`tcp_keep_alive`、`tcp_keep_alive_interval`のオプションを追加 **2**
* TCPキープアライブを開始するまでのデフォルトの待ち時間を10分から5分に変更
* quic-goをv0.57.1に更新
* 不具合の修正と改善

**1**:

Appleプラットフォーム、Android、Windows、および一部のLinuxアーキテクチャでのみ利用できます。

[NaiveProxyアウトバウンド](/configuration/outbound/naive/)を参照してください。

**2**:

[ダイヤルフィールド](/configuration/shared/dial/#tcp_keep_alive)を参照してください。

* __残念ながら、技術面以外の事情により、現在macOSクライアントのスタンドアロン版の公証を受けられません。システム拡張の動作には署名が必要なため、やむを得ず一時的にリリースを停止しています。__

__App Storeでのリリースに関する問題を解決し、新しいスタンドアロンのデスクトップクライアントを公開する予定です。それまでは、Apple Developer Programに加入してソースコードからコンパイルする場合を除き、TestFlight版クライアントのみ利用できます。__

#### 1.12.13

* Naiveインバウンドの不具合を修正
* 不具合の修正と改善

__残念ながら、技術面以外の事情により、現在macOSクライアントのスタンドアロン版の公証を受けられません。システム拡張の動作には署名が必要なため、やむを得ず一時的にリリースを停止しています。__

__App Storeでのリリースに関する問題を解決し、新しいスタンドアロンのデスクトップクライアントを公開する予定です。それまでは、Apple Developer Programに加入してソースコードからコンパイルする場合を除き、TestFlight版クライアントのみ利用できます。__

#### 1.12.12

* 不具合の修正と改善

#### 1.13.0-alpha.26

* quic-goをv0.55.0に更新
* Hysteria2のメモリリークを修正
* 不具合の修正と改善

#### 1.12.11

* 不具合の修正と改善

#### 1.13.0-alpha.24

* Claude Code Multiplexerサービスを追加 **1**
* 不具合の修正と改善

**1**:

CCM（Claude Code Multiplexer）サービスでは、カスタムトークンを使ってローカルのClaude Codeサブスクリプションにリモートからアクセスできます。リモートクライアントでのOAuth認証が不要になります。

[CCM](/configuration/service/ccm)を参照してください。

#### 1.13.0-alpha.23

* MPTCPとの互換性の問題を修正 **1**
* 不具合の修正と改善

**1**:

互換性の問題を解消するため、`auto_redirect`ではデフォルトでMPTCP接続を拒否するようになりました。新しい`exclude_mptcp`オプションで、sing-boxをバイパスするように変更できます。

[TUN](/configuration/inbound/tun/#exclude_mptcp)を参照してください。

#### 1.13.0-alpha.22

* uTLSをv1.8.1に更新 **1**
* 不具合の修正と改善

**1**:

この更新で、模倣したChromeのフィンガープリントが検出される可能性のある重大な問題を修正しました。詳しくは <https://github.com/refraction-networking/utls/pull/375> を参照してください。

#### 1.12.10

* uTLSをv1.8.1に更新 **1**
* 不具合の修正と改善

**1**:

この更新で、模倣したChromeのフィンガープリントが検出される可能性のある重大な問題を修正しました。詳しくは <https://github.com/refraction-networking/utls/pull/375> を参照してください。

#### 1.13.0-alpha.21

* クライアントオプションでmTLSへの対応が欠けていた問題を修正 **1**
* 不具合の修正と改善

[TLS](/configuration/shared/tls/)を参照してください。

#### 1.12.9

* 不具合の修正と改善

#### 1.13.0-alpha.16

* TLSオプションに楕円曲線の優先順位、公開鍵のSHA256によるピンニング、mTLSを追加 **1**
* 不具合の修正と改善

[TLS](/configuration/shared/tls/)を参照してください。

#### 1.13.0-alpha.15

* quic-goをv0.54.0に更新
* gVisorをv20250811に更新
* Tailscaleをv1.86.5に更新
* 不具合の修正と改善

#### 1.12.8

* 不具合の修正と改善

#### 1.13.0-alpha.11

* 不具合の修正と改善

#### 1.12.5

* 不具合の修正と改善

#### 1.13.0-alpha.10

* kTLSのサポートを改善 **1**
* 不具合の修正と改善

**1**:

kTLSがuTLS以外のカスタムTLS実装にも対応しました。

#### 1.12.4

* 不具合の修正と改善

#### 1.12.3

* 不具合の修正と改善

#### 1.12.2

* 不具合の修正と改善

#### 1.12.1

* 不具合の修正と改善

#### 1.12.0

* DNSサーバをリファクタリング **1**
* ドメインリゾルバのオプションを追加 **2**
* ルーティングオプションとアウトバウンドTLSオプションでTLSのフラグメント化とレコードのフラグメント化に対応 **3**
* 証明書オプションを追加 **4**
* TailscaleエンドポイントとDNSサーバを追加 **5**
* Go 1.22のサポートを終了 **6**
* AnyTLSプロトコルを追加 **7**
* 標準ライブラリのECH実装に移行 **8**
* NTPスニッファーを追加 **9**
* ShadowTLSインバウンドでワイルドカードSNIに対応 **10**
* `auto_redirect`を改善 **11**
* リスナーに制御オプションを追加 **12**
* DERPサービスを追加 **13**
* ResolvedサービスとDNSサーバを追加 **14**
* SSM APIサービスを追加 **15**
* TUNでループバックアドレスに対応 **16**
* AppleプラットフォームでTUNのパフォーマンスを向上 **17**
* quic-goをv0.52.0に更新
* gVisorを20250319.0に更新
* 各ストアでのGUIクライアントの配信状況を更新 **18**

**1**:

パフォーマンスとスケーラビリティを向上させるため、DNSサーバをリファクタリングしました。

[DNSサーバ](/configuration/dns/server/)を参照してください。

移行方法については、[新しいDNSサーバ形式への移行](/migration/#新しいdnsサーバ形式への移行)を参照してください。

旧形式のサポートはsing-box 1.14.0で終了します。

**2**:

従来の`outbound` DNSルールは非推奨となりました。新しい`domain_resolver`オプションに置き換えることができます。

[ダイヤルフィールド](/configuration/shared/dial/#domain_resolver)と[ルーティング](/configuration/route/#default_domain_resolver)を参照してください。

移行方法については、[outbound DNSルール項目からドメインリゾルバへの移行](/migration/#outbound-dnsルール項目からドメインリゾルバへの移行)を参照してください。

**3**:

[ルーティングアクション](/configuration/route/rule_action/#tls_fragment)と[TLS](/configuration/shared/tls/)を参照してください。

**4**:

新しい証明書オプションで、デフォルトで信頼するX509 CA証明書のリストを管理できるようになりました。

システムの証明書リストについて、GoがAndroidの信頼済み証明書を正しく読み込めない問題を修正しました。

代わりにMozilla Included Listを使用したり、信頼する証明書を自分で追加したりすることもできます。

[証明書](/configuration/certificate/)を参照してください。

**5**:

[Tailscale](/configuration/endpoint/tailscale/)を参照してください。

**6**:

メンテナンス上の理由により、sing-box 1.12.0のコンパイルにはGo 1.23以降が必要です。

Windows 7向けのレガシーバイナリは、Go 1.23と[MetaCubeX/go](https://github.com/MetaCubeX/go)のパッチを使って引き続きビルドします。

**7**:

新しいAnyTLSプロトコルは、TLSプロキシ特有のトラフィックの特徴を軽減できるとうたっており、新しい多重化方式を採用しています。

[AnyTLSインバウンド](/configuration/inbound/anytls/)と[AnyTLSアウトバウンド](/configuration/outbound/anytls/)を参照してください。

**8**:

[TLS](/configuration/shared/tls)を参照してください。

ビルドタグ`with_ech`は不要になったため削除しました。

**9**:

[プロトコルスニッフィング](/configuration/route/sniff/)を参照してください。

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)を参照してください。

**11**:

`auto_redirect`でTUNとDockerブリッジネットワーク間の互換性の問題を解消しました。[TUN](/configuration/inbound/tun/#auto_redirect)を参照してください。

**12**:

リッスンフィールドで`bind_interface`、`routing_mark`、`reuse_addr`を設定できるようになりました。

[リッスンフィールド](/configuration/shared/listen/)を参照してください。

**13**:

DERPサービスは[derper](https://pkg.go.dev/tailscale.com/cmd/derper)と同様のTailscale DERPサーバです。

[DERPサービス](/configuration/service/derp/)を参照してください。

**14**:

Resolvedサービスは、ほかのプログラム（NetworkManagerなど）からDNS設定を受け取り、DNS名前解決を提供するためにsystemd-resolvedのD-Busサービスを模倣します。

[Resolvedサービス](/configuration/service/resolved/)と[Resolved DNSサーバ](/configuration/dns/server/resolved/)を参照してください。

**15**:

SSM APIサービスはShadowsocksサーバを管理するためのRESTful APIサーバです。

[SSM APIサービス](/configuration/service/ssm-api/)を参照してください。

**16**:

TUNにSideStoreのStosVPNを実装しました。

[TUN](/configuration/inbound/tun/#loopback_address)を参照してください。

**17**:

AppleプラットフォームでTUNインバウンドのパフォーマンスを大幅に向上させました。特にgVisorスタックでの改善が顕著です。

以下はM4搭載MacBook Proで[tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go)を使って測定した結果です。

| バージョン | スタック | MTU | アップロード | ダウンロード |
|-------------|--------|-------|--------|----------|
| 1.11.15     | gvisor | 1500  | 852M   | 2.57G    |
| 1.12.0-rc.4 | gvisor | 1500  | 2.90G  | 4.68G    |
| 1.11.15     | gvisor | 4064  | 2.31G  | 6.34G    |
| 1.12.0-rc.4 | gvisor | 4064  | 7.54G  | 12.2G    |
| 1.11.15     | gvisor | 65535 | 27.6G  | 18.1G    |
| 1.12.0-rc.4 | gvisor | 65535 | 39.8G  | 34.7G    |
| 1.11.15     | system | 1500  | 664M   | 706M     |
| 1.12.0-rc.4 | system | 1500  | 2.44G  | 2.51G    |
| 1.11.15     | system | 4064  | 1.88G  | 1.94G    |
| 1.12.0-rc.4 | system | 4064  | 6.45G  | 6.27G    |
| 1.11.15     | system | 65535 | 26.2G  | 17.4G    |
| 1.12.0-rc.4 | system | 65535 | 17.6G  | 21.0G    |

**18**:

App StoreとPlayストアでsing-boxアプリを更新できない問題が続いています。アプリを書き直して再提出するまでは復旧の見込みがありません。このため、今回のリリースを最後に、新しい情報がない限りこのお知らせは掲載しません。

### 1.11.15

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.32

* AppleプラットフォームでTUNのパフォーマンスを向上 **1**
* 不具合の修正と改善

**1**:

AppleプラットフォームでTUNインバウンドのパフォーマンスを大幅に向上させました。特にgVisorスタックでの改善が顕著です。

### 1.11.14

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.24

* `tls_fragment`と`tls_record_fragment`の同時有効化に対応 **1**
* TLSクライアント設定にもフラグメント化オプションを追加 **2**
* 不具合の修正と改善

**1**:

デバッグ専用です。レコードのフラグメント化が機能する場合は無効にすることをお勧めします。

[ルーティングアクション](/configuration/route/rule_action/#tls_fragment)を参照してください。

**2**:

[TLS](/configuration/shared/tls/)を参照してください。

#### 1.12.0-beta.23

* TUNでループバックアドレスに対応 **1**
* ssm-apiでキャッシュに対応 **2**
* 不具合の修正と改善

**1**:

TUNにSideStoreのStosVPNを実装しました。

[TUN](/configuration/inbound/tun/#loopback_address)を参照してください。

**2**:

[SSM APIサービス](/configuration/service/ssm-api/#cache_path)を参照してください。

#### 1.12.0-beta.21

* DERPサービスで`home`オプションが欠けていた問題を修正 **1**
* 不具合の修正と改善

**1**:

derperの`-home`フラグと同様に、DERPホームページの表示内容を選択できるようになりました。

[DERP](/configuration/service/derp/#home)を参照してください。

### 1.11.13

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.17

* quic-goをv0.52.0に更新
* 不具合の修正と改善

#### 1.12.0-beta.15

* DERPサービスを追加 **1**
* ResolvedサービスとDNSサーバを追加 **2**
* SSM APIサービスを追加 **3**
* 不具合の修正と改善

**1**:

DERPサービスは[derper](https://pkg.go.dev/tailscale.com/cmd/derper)と同様のTailscale DERPサーバです。

[DERPサービス](/configuration/service/derp/)を参照してください。

**2**:

Resolvedサービスは、ほかのプログラム（NetworkManagerなど）からDNS設定を受け取り、DNS名前解決を提供するためにsystemd-resolvedのD-Busサービスを模倣します。

[Resolvedサービス](/configuration/service/resolved/)と[Resolved DNSサーバ](/configuration/dns/server/resolved/)を参照してください。

**3**:

SSM APIサービスはShadowsocksサーバを管理するためのRESTful APIサーバです。

[SSM APIサービス](/configuration/service/ssm-api/)を参照してください。

### 1.11.11

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.13

* TLSレコードのフラグメント化用ルーティングオプションを追加 **1**
* Tailscaleで欠けていた`accept_routes`オプションを追加 **2**
* 不具合の修正と改善

**1**:

[ルーティングアクション](/configuration/route/rule_action/#tls_record_fragment)を参照してください。

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes)を参照してください。

#### 1.12.0-beta.10

* リスナーに制御オプションを追加 **1**
* 不具合の修正と改善

**1**:

リッスンフィールドで`bind_interface`、`routing_mark`、`reuse_addr`を設定できるようになりました。

[リッスンフィールド](/configuration/shared/listen/)を参照してください。

### 1.11.10

* `block`アウトバウンドの非推奨指定を撤回 **1**
* 不具合の修正と改善

**1**:

セレクタで使える`block`アウトバウンドの代替手段がまだないため、代替手段を提供できるようになるまで`block`アウトバウンドの非推奨指定を撤回することにしました。

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.9

* quic-goをv0.51.0に更新
* 不具合の修正と改善

### 1.11.9

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.5

* 不具合の修正と改善

### 1.11.8

* `auto_redirect`を改善 **1**
* 不具合の修正と改善

**1**:

`auto_redirect`でTUNとDockerブリッジネットワーク間の互換性の問題を解消しました。[TUN](/configuration/inbound/tun/#auto_redirect)を参照してください。

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.3

* 不具合の修正と改善

### 1.11.7

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-beta.1

* 不具合の修正と改善

**1**:

`auto_redirect`でTUNとDockerブリッジネットワーク間の互換性の問題を解消しました。[TUN](/configuration/inbound/tun/#auto_redirect)を参照してください。

### 1.11.6

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-alpha.19

* gVisorを20250319.0に更新
* 不具合の修正と改善

#### 1.12.0-alpha.18

* ShadowTLSインバウンドでワイルドカードSNIに対応 **1**
* 不具合の修正と改善

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)を参照してください。

#### 1.12.0-alpha.17

* NTPスニッファーを追加 **1**
* 不具合の修正と改善

**1**:

[プロトコルスニッフィング](/configuration/route/sniff/)を参照してください。

#### 1.12.0-alpha.16

* `domain_resolver`の動作を更新 **1**
* 不具合の修正と改善

**1**:

DNSサーバを1つだけ設定している場合は、`route.default_domain_resolver`または`outbound.domain_resolver`の指定を省略できるようになりました。

[ダイヤルフィールド](/configuration/shared/dial/#domain_resolver)を参照してください。

### 1.11.5

* 不具合の修正と改善

_審査担当者が規約違反と誤認したため、一時的にApp Storeでsing-boxアプリを更新できなくなっています（TestFlightユーザへの影響はありません）。_

#### 1.12.0-alpha.13

* `predefined` DNSサーバをDNSルールアクションに移行 **1**
* 不具合の修正と改善

**1**:

[DNSルールアクション](/configuration/dns/rule_action/#predefined)を参照してください。

### 1.11.4

* 不具合の修正と改善

#### 1.12.0-alpha.11

* 不具合の修正と改善

#### 1.12.0-alpha.10

* AnyTLSプロトコルを追加 **1**
* `resolve`ルーティングアクションを改善 **2**
* 標準ライブラリのECH実装に移行 **3**
* 不具合の修正と改善

**1**:

新しいAnyTLSプロトコルは、TLSプロキシ特有のトラフィックの特徴を軽減できるとうたっており、新しい多重化方式を採用しています。

[AnyTLSインバウンド](/configuration/inbound/anytls/)と[AnyTLSアウトバウンド](/configuration/outbound/anytls/)を参照してください。

**2**:

`resolve`ルーティングアクションで、DNSルーティングアクションと同様に`disable_cache`などのオプションを指定できるようになりました。[ルーティングアクション](/configuration/route/rule_action)を参照してください。

**3**:

[TLS](/configuration/shared/tls)を参照してください。

ビルドタグ`with_ech`は不要になったため削除しました。

#### 1.12.0-alpha.7

* Tailscale DNSサーバを追加 **1**
* 不具合の修正と改善

**1**:

[Tailscale](/configuration/dns/server/tailscale/)を参照してください。

#### 1.12.0-alpha.6

* Tailscaleエンドポイントを追加 **1**
* Go 1.22のサポートを終了 **2**
* 不具合の修正と改善

**1**:

[Tailscale](/configuration/endpoint/tailscale/)を参照してください。

**2**:

メンテナンス上の理由により、sing-box 1.12.0のコンパイルにはGo 1.23以降が必要です。

Windows 7向けのレガシーバイナリは、Go 1.23と[MetaCubeX/go](https://github.com/MetaCubeX/go)のパッチを使って引き続きビルドします。

### 1.11.3

* 不具合の修正と改善

_継続的インテグレーションの不具合により誤ったバイナリが公開されたため、このバージョンで1.11.2を置き換えます。_

#### 1.12.0-alpha.5

* 不具合の修正と改善

### 1.11.1

* 不具合の修正と改善

#### 1.12.0-alpha.2

* quic-goをv0.49.0に更新
* 不具合の修正と改善

#### 1.12.0-alpha.1

* DNSサーバをリファクタリング **1**
* ドメインリゾルバのオプションを追加 **2**
* TLSフラグメント化用ルーティングオプションを追加 **3**
* 証明書オプションを追加 **4**

**1**:

パフォーマンスとスケーラビリティを向上させるため、DNSサーバをリファクタリングしました。

[DNSサーバ](/configuration/dns/server/)を参照してください。

移行方法については、[新しいDNSサーバ形式への移行](/migration/#新しいdnsサーバ形式への移行)を参照してください。

旧形式のサポートはsing-box 1.14.0で終了します。

**2**:

従来の`outbound` DNSルールは非推奨となりました。新しい`domain_resolver`オプションに置き換えることができます。

[ダイヤルフィールド](/configuration/shared/dial/#domain_resolver)と[ルーティング](/configuration/route/#default_domain_resolver)を参照してください。

移行方法については、[outbound DNSルール項目からドメインリゾルバへの移行](/migration/#outbound-dnsルール項目からドメインリゾルバへの移行)を参照してください。

**3**:

新しいTLSフラグメント化用ルーティングオプションで、TLSハンドシェイクを分割してファイアウォールを回避できます。

この機能は **平文パケットのマッチング** に基づく単純なファイアウォールを回避するためのものです。実際の検閲回避には使用しないでください。

パフォーマンスを重視した設計ではないため、すべての接続への適用は避け、ブロックされていることが分かっているサーバ名にのみ適用してください。

[ルーティングアクション](/configuration/route/rule_action/#tls_fragment)を参照してください。

**4**:

新しい証明書オプションで、デフォルトで信頼するX509 CA証明書のリストを管理できるようになりました。

システムの証明書リストについて、GoがAndroidの信頼済み証明書を正しく読み込めない問題を修正しました。

代わりにMozilla Included Listを使用したり、信頼する証明書を自分で追加したりすることもできます。

[証明書](/configuration/certificate/)を参照してください。

### 1.11.0

1.10以降の主な変更点

* ルールアクションを導入 **1**
* TUNの互換性を改善 **3**
* ルーティングオプションをルーティングアクションに統合 **4**
* ルール項目`network_type`、`network_is_expensive`、`network_is_constrainted`を追加 **5**
* 複数ネットワークを使ったダイヤルに対応 **6**
* DNSオプション`cache_capacity`を追加 **7**
* ルーティングオプション`override_address`と`override_port`を追加 **8**
* WireGuardアウトバウンドをエンドポイントにアップグレード **9**
* WireGuardでUDP GSOに対応
* GSOを動的に調整 **10**
* UDPタイムアウトのルーティングオプションを追加 **11**
* Hysteria2のマスカレードオプションを拡充 **12**
* `rule-set merge`コマンドを追加
* Hysteria2でポートホッピングに対応 **13**
* Hysteria2の`ignore_client_bandwidth`の動作を更新 **14**

**1**:

新しいルールアクションは従来のインバウンドフィールドと特殊アウトバウンドフィールドに代わるもので、事前マッチ **2** にも使用できます。

[ルール](/configuration/route/rule/)、[ルールアクション](/configuration/route/rule_action/)、[DNSルール](/configuration/dns/rule/)、[DNSルールアクション](/configuration/dns/rule_action/)を参照してください。

移行方法については、[従来の特殊アウトバウンドからルールアクションへの移行](/migration/#従来の特殊アウトバウンドからルールアクションへの移行)、[従来のインバウンドフィールドからルールアクションへの移行](/migration/#従来のインバウンドフィールドからルールアクションへの移行)、[従来のDNSルーティングオプションからルールアクションへの移行](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)を参照してください。

**2**:

Surgeの事前マッチと同様の機能です。

具体的には、新しいルールアクションで接続の確立前にTCP RST（TCP接続の場合）またはICMPポート到達不能（UDPパケットの場合）を返して接続を拒否できるようになり、TUNの互換性が向上します。

[ルールアクション](/configuration/route/rule_action/)を参照してください。

**3**:

`gvisor`のTUNスタックを有効にすると、リクエストがルーティングを通過しても、アウトバウンド接続の確立に失敗した場合は接続を確立せずにTCP RSTを返します。

**4**:

DNSルーティングアクションのルーティングオプションは非推奨ではなくなりました。[DNSルーティングアクション](/configuration/dns/rule_action/)を参照してください。

また、ルーティングアクションでも`udp_disable_domain_unmapping`と`udp_connect`を設定できるようになりました。[ルーティングアクション](/configuration/route/rule_action/)を参照してください。

**5**:

GUIクライアントでは、新しいルーティングルール項目で、ネットワークタイプ（Wi-Fi、モバイル通信など）、従量課金の有無、省データモードの有効/無効をマッチング条件に指定できます。

[ルーティングルール](/configuration/route/rule/)、[DNSルーティングルール](/configuration/dns/rule/)、[ヘッドレスルール](/configuration/rule-set/headless-rule/)を参照してください。

**6**:

Surgeの戦略と同様の機能です。

新しいオプションで、複数のネットワークインターフェイスを使った接続、特定の種類のインターフェイスの優先使用または限定使用、ほかのインターフェイスにフォールバックするまでのタイムアウトを設定できます。

[ダイヤルフィールド](/configuration/shared/dial/#network_strategy)、[ルールアクション](/configuration/route/rule_action/#network_strategy)、[ルーティング](/configuration/route/#default_network_strategy)を参照してください。

**7**:

[DNS](/configuration/dns/#cache_capacity)を参照してください。

**8**:

[ルールアクション](/configuration/route/rule_action/#override_address)と[宛先の上書きフィールドからルーティングオプションへの移行](/migration/#宛先オーバーライドフィールドからルートオプションへの移行)を参照してください。

**9**:

新しいWireGuardエンドポイントではインバウンドとアウトバウンドの機能を統合しました。従来のアウトバウンドはsing-box 1.13.0で削除される予定です。

[エンドポイント](/configuration/endpoint/)、[WireGuardエンドポイント](/configuration/endpoint/wireguard/)、[WireGuardアウトバウンドフィールドからルーティングオプションへの移行](/migration/#wireguardアウトバウンドからエンドポイントへの移行)を参照してください。

**10**:

WireGuardアウトバウンドとエンドポイントでは、GSOが利用可能な場合に自動で有効になります。[WireGuardアウトバウンド](/configuration/outbound/wireguard/#gso)を参照してください。

TUNではGSOを削除しました。[非推奨機能一覧](/deprecated/#tunのgsoオプション)を参照してください。

**11**:

[ルールアクション](/configuration/route/rule_action/#udp_timeout)を参照してください。

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade)を参照してください。

**13**:

[Hysteria2](/configuration/outbound/hysteria2/)を参照してください。

**14**:

`up_mbps`と`down_mbps`を設定した場合、`ignore_client_bandwidth`はクライアントによるBBR輻輳制御の使用を禁止するオプションとして機能します。

### 1.10.7

* 不具合の修正と改善

#### 1.11.0-beta.20

* Hysteria2の`ignore_client_bandwidth`の動作を更新 **1**
* 不具合の修正と改善

**1**:

`up_mbps`と`down_mbps`を設定した場合、`ignore_client_bandwidth`はクライアントによるBBR輻輳制御の使用を禁止するオプションとして機能します。

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth)を参照してください。

#### 1.11.0-beta.17

* Hysteria2でポートホッピングに対応 **1**
* 不具合の修正と改善

**1**:

[Hysteria2](/configuration/outbound/hysteria2/)を参照してください。

#### 1.11.0-beta.14

* ルートに対象または除外アドレスセットを追加できるように変更 **1**
* 不具合の修正と改善

**1**:

`auto_redirect`が無効な場合は、`route[_exclude]_address_set`を直接TUNのルートに追加します（`route[_exclude]_address`と同等）。

AndroidのVpnServiceは大量のルートを処理できないため（DeadSystemException）、**AndroidのGUIクライアントでは機能しません**。それ以外のすべてのコマンドラインクライアントとAppleプラットフォームでは正常に動作します。

[route_address_set](/configuration/inbound/tun/#route_address_set)と[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)を参照してください。

#### 1.11.0-beta.12

* `rule-set merge`コマンドを追加
* 不具合の修正と改善

#### 1.11.0-beta.3

* Hysteria2のマスカレードオプションを拡充 **1**
* 不具合の修正と改善

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade)を参照してください。

#### 1.11.0-alpha.25

* quic-goをv0.48.2に更新
* 不具合の修正と改善

#### 1.11.0-alpha.22

* UDPタイムアウトのルーティングオプションを追加 **1**
* 不具合の修正と改善

**1**:

[ルールアクション](/configuration/route/rule_action/#udp_timeout)を参照してください。

#### 1.11.0-alpha.20

* WireGuardでUDP GSOに対応
* GSOを動的に調整 **1**

**1**:

WireGuardアウトバウンドとエンドポイントでは、GSOが利用可能な場合に自動で有効になります。[WireGuardアウトバウンド](/configuration/outbound/wireguard/#gso)を参照してください。

TUNではGSOを削除しました。[非推奨機能一覧](/deprecated/#tunのgsoオプション)を参照してください。

#### 1.11.0-alpha.19

* WireGuardアウトバウンドをエンドポイントにアップグレード **1**
* 不具合の修正と改善

**1**:

新しいWireGuardエンドポイントではインバウンドとアウトバウンドの機能を統合しました。従来のアウトバウンドはsing-box 1.13.0で削除される予定です。

[エンドポイント](/configuration/endpoint/)、[WireGuardエンドポイント](/configuration/endpoint/wireguard/)、[WireGuardアウトバウンドフィールドからルーティングオプションへの移行](/migration/#wireguardアウトバウンドからエンドポイントへの移行)を参照してください。

### 1.10.2

* 非推奨の警告を追加
* HTTP/mixedインバウンドでWebSocket接続をプロキシする際の不具合を修正
* 不具合の修正と改善

#### 1.11.0-alpha.18

* 不具合の修正と改善

#### 1.11.0-alpha.16

* DNSオプション`cache_capacity`を追加 **1**
* ルーティングオプション`override_address`と`override_port`を追加 **2**
* 不具合の修正と改善

**1**:

[DNS](/configuration/dns/#cache_capacity)を参照してください。

**2**:

[ルールアクション](/configuration/route/rule_action/#override_address)と[宛先の上書きフィールドからルーティングオプションへの移行](/migration/#宛先オーバーライドフィールドからルートオプションへの移行)を参照してください。

#### 1.11.0-alpha.15

* 複数ネットワークを使ったダイヤルを改善 **1**
* 不具合の修正と改善

**1**:

新しいオプションでネットワーク戦略を柔軟に設定できます。

[ダイヤルフィールド](/configuration/shared/dial/#network_strategy)、[ルールアクション](/configuration/route/rule_action/#network_strategy)、[ルーティング](/configuration/route/#default_network_strategy)を参照してください。

#### 1.11.0-alpha.14

* 複数ネットワークを使ったダイヤルに対応 **1**
* 不具合の修正と改善

**1**:

Surgeの戦略と同様の機能です。

新しいオプションで、複数のネットワークインターフェイスを使った接続、特定の種類のインターフェイスの優先使用または限定使用、ほかのインターフェイスにフォールバックするまでのタイムアウトを設定できます。

[ダイヤルフィールド](/configuration/shared/dial/#network_strategy)、[ルールアクション](/configuration/route/rule_action/#network_strategy)、[ルーティング](/configuration/route/#default_network_strategy)を参照してください。

#### 1.11.0-alpha.13

* 不具合の修正と改善

#### 1.11.0-alpha.12

* ルーティングオプションをルーティングアクションに統合 **1**
* ルール項目`network_type`、`network_is_expensive`、`network_is_constrainted`を追加 **2**
* 不具合の修正と改善

**1**:

DNSルーティングアクションのルーティングオプションは非推奨ではなくなりました。[DNSルーティングアクション](/configuration/dns/rule_action/)を参照してください。

また、ルーティングアクションでも`udp_disable_domain_unmapping`と`udp_connect`を設定できるようになりました。[ルーティングアクション](/configuration/route/rule_action/)を参照してください。

**2**:

GUIクライアントでは、新しいルーティングルール項目で、ネットワークタイプ（Wi-Fi、モバイル通信など）、従量課金の有無、省データモードの有効/無効をマッチング条件に指定できます。

[ルーティングルール](/configuration/route/rule/)、[DNSルーティングルール](/configuration/dns/rule/)、[ヘッドレスルール](/configuration/rule-set/headless-rule/)を参照してください。

#### 1.11.0-alpha.9

* TUNの互換性を改善 **1**
* 不具合の修正と改善

**1**:

`gvisor`のTUNスタックを有効にすると、リクエストがルーティングを通過しても、アウトバウンド接続の確立に失敗した場合は接続を確立せずにTCP RSTを返します。

#### 1.11.0-alpha.7

* ルールアクションを導入 **1**

**1**:

新しいルールアクションは従来のインバウンドフィールドと特殊アウトバウンドフィールドに代わるもので、事前マッチ **2** にも使用できます。

[ルール](/configuration/route/rule/)、[ルールアクション](/configuration/route/rule_action/)、[DNSルール](/configuration/dns/rule/)、[DNSルールアクション](/configuration/dns/rule_action/)を参照してください。

移行方法については、[従来の特殊アウトバウンドからルールアクションへの移行](/migration/#従来の特殊アウトバウンドからルールアクションへの移行)、[従来のインバウンドフィールドからルールアクションへの移行](/migration/#従来のインバウンドフィールドからルールアクションへの移行)、[従来のDNSルーティングオプションからルールアクションへの移行](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)を参照してください。

**2**:

Surgeの事前マッチと同様の機能です。

具体的には、新しいルールアクションで接続の確立前にTCP RST（TCP接続の場合）またはICMPポート到達不能（UDPパケットの場合）を返して接続を拒否できるようになり、TUNの互換性が向上します。

[ルールアクション](/configuration/route/rule_action/)を参照してください。

#### 1.11.0-alpha.6

* quic-goをv0.48.1に更新
* TUNのゲートウェイが正しく設定されるよう修正
* 不具合の修正と改善

#### 1.11.0-alpha.2

* 非推奨機能の使用時に警告を表示
* 不具合の修正と改善

#### 1.11.0-alpha.1

* quic-goをv0.48.0に更新
* 不具合の修正と改善

### 1.10.1

* 不具合の修正と改善

### 1.10.0

1.9以降の主な変更点

* 自動リダイレクトを導入 **1**
* AdGuard DNSフィルタに対応 **2**
* TUNのアドレスフィールドを統合 **3**
* `auto-route`と`auto-redirect`にカスタムオプションを追加 **4**
* Go 1.18とGo 1.19のサポートを終了 **5**
* JSON設定で末尾のカンマを許可
* スニッファーを改善 **6**
* 新しいルールセットタイプ`inline`を追加 **7**
* Clash APIにアクセス制御オプションを追加 **8**
* DNSアドレスフィルタのルール項目`rule_set_ip_cidr_accept_empty`を追加 **9**
* ローカルルールセットの自動再読み込みに対応
* fsnotifyの使用方法を更新 **10**
* `rule-set match`コマンドでIPアドレスに対応
* `rule-set decompile`コマンドを追加
* ルール項目`process_path_regex`を追加
* uTLSをv1.6.7に更新 **11**
* ルールセットのメモリ使用量を最適化 **12**

**1**:

新しい自動リダイレクト機能では、TUNが接続のリダイレクトを自動設定し、プロキシのパフォーマンスを向上させます。

自動リダイレクトが有効な場合、新しいルートアドレスセットオプションで、指定したルールセットの宛先IP CIDRルールをファイアウォールに自動設定できます。

指定した宛先または指定外の宛先への通信がsing-boxのルートをバイパスするため、パフォーマンスが向上します。例えば、ルーター上で直接通信のハードウェアオフロードを維持できます。

[TUN](/configuration/inbound/tun)を参照してください。

**2**:

この新機能により、AdGuard Homeを使わずにsing-boxでAdGuard DNSフィルタリストを使用できます。

[AdGuard DNS Filter](/configuration/rule-set/adguard/)を参照してください。

**3**:

[移行](/migration/#tunアドレスフィールドの統合)を参照してください。

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)、[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)、[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark)、[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)を参照してください。

**5**:

メンテナンス上の理由により、sing-box 1.10.0のコンパイルにはGo 1.20以降が必要です。

**6**:

BitTorrent、DTLS、RDP、SSHのスニッファーを追加しました。

QUICスニッファーがChromiumのリクエストからサーバ名を正しく抽出できるようになりました。また、Chromium、Safari、Firefox、quic-go（Chromeを模倣するuquicを含む）など、一般的なQUICクライアントを識別できるようになりました。

**7**:

新しい[ルールセット](/configuration/rule-set/)タイプinline（新しいデフォルトタイプ）では、ルールセットファイルを作成せずにヘッドレスルールを直接記述できます。

**8**:

新しいアクセス制御オプションで、ローカルネットワーク上のClashダッシュボードからClash APIへのアクセスを許可できます。また、すべてのWebサイトにアクセスを許可する代わりに、APIにアクセスできるWebサイトを手動で制限できます。

[Clash API](/configuration/experimental/clash-api/)を参照してください。

**9**:

[DNSルール](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)を参照してください。

**10**:

sing-boxでのfsnotifyの使い方を修正し、対象ファイルが削除された場合や名前変更（`mv`など）によって再作成された場合にも監視を継続するようにしました。

この変更は、`tls.certificate_path`、`tls.key_path`、`tls.ech.key_path`、`rule_set.path`を含む、再読み込みに対応したすべてのパスオプションに適用されます。

**11**:

一部の古いChromeフィンガープリントを削除しました。指定した場合はchromeにフォールバックします。[utls](/configuration/shared/tls#utls)を参照してください。

**12**:

[ソース形式](/configuration/rule-set/source-format/#version)を参照してください。

### 1.9.7

* 不具合の修正と改善

#### 1.10.0-beta.11

* uTLSをv1.6.7に更新 **1**

**1**:

一部の古いChromeフィンガープリントを削除しました。指定した場合はchromeにフォールバックします。[utls](/configuration/shared/tls#utls)を参照してください。

#### 1.10.0-beta.10

* ルール項目`process_path_regex`を追加
* 不具合の修正と改善

_Appleのセキュリティポリシーの変更が原因とみられますが、macOSスタンドアロン版のsing-box（1.9.5以上、1.10.0-beta.11未満）は、システム拡張に **フルディスクアクセス** 権限を手動で付与しないと、エラーを表示せずに起動に失敗するようになりました。今後のバージョンでは、この点をユーザに案内する予定です。_

### 1.9.6

* 不具合の修正と改善

### 1.9.5

* quic-goをv0.47.0に更新
* directダイヤラーでドメインを解決できない問題を修正
* 空のDNSキャッシュを取得してもエラーが返らない問題を修正
* Go 1.23でのビルドを修正
* ストリームスニッファーの不具合を修正
* clash-apiの誤ったリダイレクトを修正
* WireGuardのイベントチャネルのリークを修正
* キャッシュされた接続で読み取り期限が失われる問題を修正
* Windowsで切断済みのインターフェイスがデフォルトに選択される問題を修正
* AppleプラットフォームのクライアントのバンドルIDを更新 **1**

**1**:

[移行](/migration/#appleプラットフォームクライアントのbundle-identifierの更新)を参照してください。

すべてのsing-boxアプリをApp Storeで再公開するための作業を続けています。1週間以内に完了する見込みです（SFIはApp Storeで、ほかのアプリはTestFlightですでに利用できます）。

#### 1.10.0-beta.8

* 不具合の修正と改善

_インターネットを通じて協力してくださった方の助けを借りて、sing-boxアプリのApp Storeでの再公開を進めています。1か月以内に完了する見込みです（TestFlightではすでに利用できます）。_

#### 1.10.0-beta.7

* quic-goをv0.47.0に更新
* 不具合の修正と改善

#### 1.10.0-beta.6

* RDPスニッファーを追加
* 不具合の修正と改善

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/)でPNAに対応
* 不具合の修正と改善

#### 1.10.0-beta.3

* SSHスニッファーを追加
* 不具合の修正と改善

#### 1.10.0-beta.2

* Go 1.23でビルド
* 不具合の修正と改善

### 1.9.4

* quic-goをv0.46.0に更新
* Hysteria2のBBR輻輳制御を更新
* ドメイン戦略に基づいてHTTPSレコードのipv4hint/ipv6hintをフィルタリング
* Androidでプロセスルールの使用時にクラッシュする問題を修正
* アドレスフィルタルールがIP以外のクエリを受け入れる問題を修正
* Shadowsocks AEADマルチユーザインバウンドのUDPサーバを修正
* V2Ray QUICトランスポートのデフォルトのNextProtosを修正
* ポート範囲設定の終了値のデフォルトを修正
* V2Rayトランスポートのリセット処理を修正
* ルールセットが`domain_suffix`の重複キーを生成してパニックが発生する問題を修正
* スニッフィング時のUDP接続のリークを修正
* 不具合の修正と改善

_Apple開発者アカウントの問題により、Appleプラットフォームのsing-boxアプリを一時的にダウンロードおよび更新できなくなっています。App Storeでの再公開にご協力いただける企業や団体の方は、ぜひ[お問い合わせください](mailto:contact@sagernet.org)。_

#### 1.10.0-alpha.29

* quic-goをv0.46.0に更新
* 不具合の修正と改善

#### 1.10.0-alpha.25

* AdGuard DNSフィルタに対応 **1**

**1**:

この新機能により、AdGuard Homeを使わずにsing-boxでAdGuard DNSフィルタリストを使用できます。

[AdGuard DNS Filter](/configuration/rule-set/adguard/)を参照してください。

#### 1.10.0-alpha.23

* QUICスニッファーでChromiumに対応
* QUICスニッファーでクライアントタイプの検出に対応 **1**
* 不具合の修正と改善

**1**:

QUICスニッファーがChromiumのリクエストからサーバ名を正しく抽出できるようになりました。また、Chromium、Safari、Firefox、quic-go（Chromeを模倣するuquicを含む）など、一般的なQUICクライアントを識別できるようになりました。

[プロトコルスニッフィング](/configuration/route/sniff/)と[ルーティングルール](/configuration/route/rule/#client)を参照してください。

#### 1.10.0-alpha.22

* ルールセットのメモリ使用量を最適化 **1**
* 不具合の修正と改善

**1**:

[ソース形式](/configuration/rule-set/source-format/#version)を参照してください。

#### 1.10.0-alpha.20

* DTLSスニッファーを追加
* 不具合の修正と改善

#### 1.10.0-alpha.19

* `rule-set decompile`コマンドを追加
* `rule-set match`コマンドでIPアドレスに対応
* 不具合の修正と改善

#### 1.10.0-alpha.18

* 新しいルールセットタイプ`inline`を追加 **1**
* ローカルルールセットの自動再読み込みに対応
* fsnotifyの使用方法を更新 **2**
* 不具合の修正と改善

**1**:

新しい[ルールセット](/configuration/rule-set/)タイプinline（新しいデフォルトタイプ）では、ルールセットファイルを作成せずにヘッドレスルールを直接記述できます。

**2**:

sing-boxでのfsnotifyの使い方を修正し、対象ファイルが削除された場合や名前変更（`mv`など）によって再作成された場合にも監視を継続するようにしました。

この変更は、`tls.certificate_path`、`tls.key_path`、`tls.ech.key_path`、`rule_set.path`を含む、再読み込みに対応したすべてのパスオプションに適用されます。

#### 1.10.0-alpha.17

* いくつかの混乱を招きかねない変更 **1**
* `rule_set_ipcidr_match_source`ルール項目の名前を変更 **2**
* DNSアドレスフィルタのルール項目`rule_set_ip_cidr_accept_empty`を追加 **3**
* quic-goをv0.45.1に更新
* 不具合の修正と改善

**1**:

一部の機能が動作しなくなっている可能性があります。このバージョンで問題が発生した場合は、ぜひご報告ください。

**2**:

ルーティングルールとDNSルールの`rule_set_ipcidr_match_source`項目の名前を`rule_set_ip_cidr_match_source`に変更しました。旧名はsing-box 1.11.0で削除される予定です。

**3**:

[DNSルール](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)を参照してください。

#### 1.10.0-alpha.16

* `auto-route`と`auto-redirect`にカスタムオプションを追加 **1**
* 不具合の修正と改善

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)、[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)、[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark)、[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)を参照してください。

#### 1.10.0-alpha.13

* TUNのアドレスフィールドを統合 **1**
* 自動リダイレクトでルートアドレスセットに対応 **2**

**1**:

[移行](/migration/#tunアドレスフィールドの統合)を参照してください。

**2**:

この新機能により、指定したルールセットの宛先IP CIDRルールをファイアウォールに自動設定できるようになります。

指定した宛先または指定外の宛先への通信がsing-boxのルートをバイパスするため、パフォーマンスが向上します。例えば、ルーター上で直接通信のハードウェアオフロードを維持できます。

[route_address_set](/configuration/inbound/tun/#route_address_set)と[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)を参照してください。

#### 1.10.0-alpha.12

* 自動リダイレクトでnftablesのforwardチェーンが正しく設定されない問題を修正
* 不具合の修正と改善

### 1.9.3

* 不具合の修正と改善

#### 1.10.0-alpha.10

* 不具合の修正と改善

### 1.9.2

* 不具合の修正と改善

#### 1.10.0-alpha.8

* Go 1.18とGo 1.19のサポートを終了 **1**
* quic-goをv0.45.0に更新
* Hysteria2のBBR輻輳制御を更新
* 不具合の修正と改善

**1**:

メンテナンス上の理由により、sing-box 1.10.0のコンパイルにはGo 1.20以降が必要です。

### 1.9.1

* 不具合の修正と改善

#### 1.10.0-alpha.7

* 不具合の修正と改善

#### 1.10.0-alpha.5

* 自動リダイレクトを改善 **1**

**1**:

nftablesとDNSハイジャックに対応しました。

`auto_route`と`auto_redirect`を有効にしたTUNインバウンドが、ルーター上で **手動の調整なしで** 期待どおりに動作するようになりました。

#### 1.10.0-alpha.4

* 自動リダイレクトの不具合を修正 **1**
* Linuxで自動ルーティングを改善 **2**

**1**:

`auto_route`と`auto_redirect`を有効にしたTUNインバウンドが、ルーター上で期待どおりに動作するようになりました。

**2**:

`auto_route`と`strict_route`を有効にしたTUNインバウンドが、ルーターとサーバ上で期待どおりに動作するようになりました。ただし、[exclude_interface](/configuration/inbound/tun/#exclude_interface)の使い方を変更する必要があります。

#### 1.10.0-alpha.2

* 自動リダイレクトをTUNに移動 **1**
* 不具合の修正と改善

**1**:

Linuxに対応しました。

[TUN](/configuration/inbound/tun/#auto_redirect)を参照してください。

#### 1.10.0-alpha.1

* JSON設定で末尾のカンマを許可
* Androidに簡易自動リダイレクト機能を追加 **1**
* BitTorrentスニッファーを追加 **2**

**1**:

sing-boxのAndroidクライアントでredirectインバウンドを使用できるようになり、su経由でIPv4 TCPのリダイレクトが自動設定されます。

システムのHTTPプロキシよりもリダイレクトの方が効果的に節電できると考えている一部の強迫性障害の方には、これで少し症状が和らぐかもしれません。

[Redirect](/configuration/inbound/redirect/)を参照してください。

**2**:

[プロトコルスニッフィング](/configuration/route/sniff/)を参照してください。

### 1.9.0

* 不具合の修正と改善

1.8以降の主な変更点

* `domain_suffix`の動作を更新 **1**
* Windowsでの`process_path`の形式を更新 **2**
* アドレスフィルタ用のDNSルール項目を追加 **3**
* DNSオプション`client-subnet`に対応 **4**
* 拒否したDNSレスポンスのキャッシュに対応 **5**
* プラットフォームのHTTPプロキシオプションに`bypass_domain`と`search_domain`を追加 **6**
* DNSルールで`rule_set_ipcidr_match_source`項目が欠けていた問題を修正 **7**
* Windowsの電源イベントを処理
* `dns.independent_cache`が無効な場合はfake-ip DNSトランスポートのキャッシュを常に無効化
* DNSレスポンスの切り詰め処理を改善
* Hysteriaプロトコルを更新
* quic-goをv0.43.1に更新
* gVisorを20240422.0に更新
* TunnelVision攻撃の影響を緩和 **8**

**1**:

[移行](/migration/#domain_suffixの動作の更新)を参照してください。

**2**:

[移行](/migration/#windowsにおけるprocess_path形式の更新)を参照してください。

**3**:

新しいDNS機能により、**DNSリーク** を利用して、中国のWebサイトへの通信をより正確にプロキシの対象から外せるようになりました。この方法を使用する場合は、平文のローカルDNSを使用しないでください。

[従来のアドレスフィルタフィールド](/configuration/dns/rule#レガシーアドレスフィルタフィールド)を参照してください。

[クライアントの設定例](/manual/proxy/client#中国のユーザ向けのトラフィックバイパスの使い方)を更新しました。

**4**:

[DNS](/configuration/dns)、[DNSサーバ](/configuration/dns/server)、[DNSルール](/configuration/dns/rule)を参照してください。

この機能により、`alpha.1`で言及した状況でDNSリクエストが漏れなくなったため、[クライアントの設定例](/manual/proxy/client#中国のユーザ向けのトラフィックバイパスの使い方)を更新しました。

**5**:

この新機能により、[従来のアドレスフィルタフィールド](/configuration/dns/rule/#レガシーアドレスフィルタフィールド)のチェック結果を有効期限までキャッシュできます。

**6**:

[TUN](/configuration/inbound/tun)インバウンドを参照してください。

**7**:

[DNSルール](/configuration/dns/rule/)を参照してください。

**8**:

[TunnelVision](/manual/misc/tunnelvision)を参照してください。

#### 1.9.0-rc.22

* 不具合の修正と改善

#### 1.9.0-rc.20

* Linuxの自動ルーティングで`*_route_address`を優先
* Darwinの自動ルーティングで`*_route_address`の処理を修正

#### 1.8.14

* Hysteria2のパニックを修正
* 不具合の修正と改善

#### 1.9.0-rc.18

* EDNS0クライアントサブネットオプションでカスタムプレフィックスに対応
* Hysteria2のクラッシュを修正
* `store_rdrc`が破損する問題を修正
* quic-goをv0.43.1に更新
* 不具合の修正と改善

#### 1.9.0-rc.16

* TunnelVision攻撃の影響を緩和 **1**
* 不具合の修正と改善

**1**:

[TunnelVision](/manual/misc/tunnelvision)を参照してください。

#### 1.9.0-rc.15

* 不具合の修正と改善

#### 1.8.13

* fake-ipのマッピングを修正
* 不具合の修正と改善

#### 1.9.0-rc.14

* 不具合の修正と改善

#### 1.9.0-rc.13

* Hysteriaプロトコルを更新
* quic-goをv0.43.0に更新
* gVisorを20240422.0に更新
* 不具合の修正と改善

#### 1.8.12

* 公式APTおよびDNFリポジトリを開設 **1**
* QUICプロトコルのパケットMTUを修正
* 不具合の修正と改善

**1**:

安定版とベータ版の両方を提供しています。詳しくは <https://sing-box.sagernet.org/installation/package-manager/> を参照してください。

#### 1.9.0-rc.11

* 不具合の修正と改善

#### 1.8.11

* 不具合の修正と改善

#### 1.8.10

* 不具合の修正と改善

#### 1.9.0-beta.17

* `quic-go`をv0.42.0に更新
* 不具合の修正と改善

#### 1.9.0-beta.16

* 不具合の修正と改善

_AppleによりTestFlightでの配信が一時的にブロックされました（ベータ版が多すぎるためかもしれません）。現在はテストへの参加、sing-boxベータ版アプリのインストールおよび更新ができません。対応が完了するまでしばらくお待ちください。_

#### 1.9.0-beta.14

* gVisorを20240212.0-65-g71212d503に更新
* 不具合の修正と改善

#### 1.8.9

* 不具合の修正と改善

#### 1.8.8

* 不具合の修正と改善

#### 1.9.0-beta.7

* 不具合の修正と改善

#### 1.9.0-beta.6

* アドレスフィルタ用のDNSルール項目を修正 **1**
* DNSアウトバウンドが誤ったデータを返す問題を修正
* 不具合の修正と改善

**1**:

特定の状況でアドレスフィルタのDNSルールが誤って拒否される問題を修正しました。結果を保存するために`store_rdrc`を有効にしている場合は、キャッシュファイルの消去をご検討ください。

#### 1.8.7

* 不具合の修正と改善

#### 1.9.0-alpha.15

* 不具合の修正と改善

#### 1.9.0-alpha.14

* DNSレスポンスの切り詰め処理を改善
* 不具合の修正と改善

#### 1.9.0-alpha.13

* 不具合の修正と改善

#### 1.8.6

* 不具合の修正と改善

#### 1.9.0-alpha.12

* Windowsの電源イベントを処理
* `dns.independent_cache`が無効な場合はfake-ip DNSトランスポートのキャッシュを常に無効化
* 不具合の修正と改善

#### 1.9.0-alpha.11

* DNSルールで`rule_set_ipcidr_match_source`項目が欠けていた問題を修正 **1**
* 不具合の修正と改善

**1**:

[DNSルール](/configuration/dns/rule/)を参照してください。

#### 1.9.0-alpha.10

* プラットフォームのHTTPプロキシオプションに`bypass_domain`と`search_domain`を追加 **1**
* 不具合の修正と改善

**1**:

[TUN](/configuration/inbound/tun)インバウンドを参照してください。

#### 1.9.0-alpha.8

* 拒否したDNSレスポンスのキャッシュに対応 **1**
* 不具合の修正と改善

**1**:

この新機能により、[従来のアドレスフィルタフィールド](/configuration/dns/rule/#レガシーアドレスフィルタフィールド)のチェック結果を有効期限までキャッシュできます。

#### 1.9.0-alpha.7

* gVisorを20240206.0に更新
* 不具合の修正と改善

#### 1.9.0-alpha.6

* 不具合の修正と改善

#### 1.9.0-alpha.3

* `quic-go`をv0.41.0に更新
* 不具合の修正と改善

#### 1.9.0-alpha.2

* DNSオプション`client-subnet`に対応 **1**
* 不具合の修正と改善

**1**:

[DNS](/configuration/dns)、[DNSサーバ](/configuration/dns/server)、[DNSルール](/configuration/dns/rule)を参照してください。

この機能により、`alpha.1`で言及した状況でDNSリクエストが漏れなくなったため、[クライアントの設定例](/manual/proxy/client#中国のユーザ向けのトラフィックバイパスの使い方)を更新しました。

#### 1.9.0-alpha.1

* `domain_suffix`の動作を更新 **1**
* Windowsでの`process_path`の形式を更新 **2**
* アドレスフィルタ用のDNSルール項目を追加 **3**

**1**:

[移行](/migration/#domain_suffixの動作の更新)を参照してください。

**2**:

[移行](/migration/#windowsにおけるprocess_path形式の更新)を参照してください。

**3**:

新しいDNS機能により、**DNSリーク** を利用して、中国のWebサイトへの通信をより正確にプロキシの対象から外せるようになりました。この方法を使用する場合は、平文のローカルDNSを使用しないでください。

[従来のアドレスフィルタフィールド](/configuration/dns/rule#レガシーアドレスフィルタフィールド)を参照してください。

[クライアントの設定例](/manual/proxy/client#中国のユーザ向けのトラフィックバイパスの使い方)を更新しました。

#### 1.8.5

* 不具合の修正と改善

#### 1.8.4

* 不具合の修正と改善

#### 1.8.2

* 不具合の修正と改善

#### 1.8.1

* 不具合の修正と改善

### 1.8.0

* 不具合の修正と改善

1.7以降の主な変更点

* キャッシュファイル設定をClash APIから独立したオプションに移行 **1**
* [ルールセット](/configuration/rule-set/)を導入 **2**
* `sing-box geoip`、`sing-box geosite`、`sing-box rule-set`コマンドを追加 **3**
* 論理ルールのネストを許可 **4**
* `source_ip_is_private`と`ip_is_private`を独立したルールに変更 **5**
* JSONデコードのエラーメッセージにコンテキストを追加 **6**
* 内部からのfake-ipクエリを拒否 **7**
* TUNとWireGuardのシステムインターフェイスでGSOに対応 **8**
* URLTestアウトバウンドに`idle_timeout`を追加 **9**
* 簡易ループバック検出を追加
* アイドル接続のメモリ使用量を最適化
* uTLSを1.5.4に更新 **10**
* 依存関係を更新 **11**

**1**:

[キャッシュファイル](/configuration/experimental/cache-file/)と[移行](/migration/#clash-apiのキャッシュファイルから独立オプションへの移行)を参照してください。

**2**:

ルールセットは独立したルールの集合で、バイナリにコンパイルしてパフォーマンスを向上させることができます。従来のGeoIPやGeositeリソースより多くの種類のルールを含めることができ、読み込みが速く、メモリ使用量が少なく、自動更新も可能です。

[ルーティング#rule_set](/configuration/route/#rule_set)、[ルーティングルール](/configuration/route/rule/)、[DNSルール](/configuration/dns/rule/)、[ルールセット](/configuration/rule-set/)、[ソース形式](/configuration/rule-set/source-format/)、[ヘッドレスルール](/configuration/rule-set/headless-rule/)を参照してください。

GEOリソースの移行については、[GeoIPからルールセットへの移行](/migration/#geoipからルールセットへの移行)と[Geositeからルールセットへの移行](/migration/#geositeからルールセットへの移行)を参照してください。

**3**:

新しいコマンドでGeoIP、Geosite、ルールセットの各リソースを管理でき、GEOリソースからルールセットへの移行も簡単になります。

**4**:

ルーティングルール、DNSルール、および新しいヘッドレスルールで、論理ルールの中に論理ルールをネストできるようになりました。

**5**:

GeoIPの国コード`private`はもともと存在せず、実際にはV2Ray内部で実装されていたものです。GeoIPの非推奨化に伴い、このルールを独立させました。[移行](/migration/#geoipからルールセットへの移行)を参照してください。

**6**:

JSONの解析エラーに現在のキーのパスが含まれるようになりました。Go 1.21以降でコンパイルした場合にのみ有効です。

**7**:

すべての内部DNSクエリで、`server`のタイプが`fakeip`のDNSルールをスキップするようになりました。また、デフォルトのDNSサーバに`fakeip`を指定できなくなりました。

誤った使い方をできなくするための変更であり、基本的に対応は不要です。

**8**:

[TUN](/configuration/inbound/tun/)インバウンドと[WireGuard](/configuration/outbound/wireguard/)アウトバウンドを参照してください。

**9**:

URLTestが一定時間アイドル状態になると、定期的な遅延テストが一時停止します。

**10**:

新しい[フィンガープリント](/configuration/shared/tls#utls)をいくつか追加しました。また、このリリース以降、uTLSにはGo 1.20以降が必要です。

**11**:

`cloudflare-tls`、`gomobile`、`smux`、`tfo-go`、`wireguard-go`を最新版に、`quic-go`を`0.40.1`に、`gvisor`を`20231204.0`に更新しました。

#### 1.8.0-rc.11

* 不具合の修正と改善

#### 1.7.8

* 不具合の修正と改善

#### 1.8.0-rc.10

* 不具合の修正と改善

#### 1.7.7

* V2Rayトランスポートの`path`の検証動作を修正 **1**
* 不具合の修正と改善

**1**:

[V2Rayトランスポート](/configuration/shared/v2ray-transport/)を参照してください。

#### 1.8.0-rc.7

* 不具合の修正と改善

#### 1.8.0-rc.3

* V2Rayトランスポートの`path`の検証動作を修正 **1**
* 不具合の修正と改善

**1**:

[V2Rayトランスポート](/configuration/shared/v2ray-transport/)を参照してください。

#### 1.7.6

* 不具合の修正と改善

#### 1.8.0-rc.1

* 不具合の修正と改善

#### 1.8.0-beta.9

* 簡易ループバック検出を追加
* 不具合の修正と改善

#### 1.7.5

* 不具合の修正と改善

#### 1.8.0-alpha.17

* TUNとWireGuardのシステムインターフェイスでGSOに対応 **1**
* uTLSを1.5.4に更新 **2**
* 依存関係を更新 **3**
* 不具合の修正と改善

**1**:

[TUN](/configuration/inbound/tun/)インバウンドと[WireGuard](/configuration/outbound/wireguard/)アウトバウンドを参照してください。

**2**:

新しい[フィンガープリント](/configuration/shared/tls#utls)をいくつか追加しました。また、このリリース以降、uTLSにはGo 1.20以降が必要です。

**3**:

`cloudflare-tls`、`gomobile`、`smux`、`tfo-go`、`wireguard-go`を最新版に、`gvisor`を`20231204.0`に更新しました。

何かが壊れるかもしれません。幸運を祈ります!

#### 1.7.4

* 不具合の修正と改善

_審査の待ち時間が長いため、このバージョンはAppleのApp Storeでの承認を待たずにリリースします。Appleプラットフォーム向けの更新は遅れます。_

#### 1.8.0-alpha.16

* 不具合の修正と改善

#### 1.8.0-alpha.15

* いくつかの混乱を招きかねない変更 **1**
* 不具合の修正と改善

**1**:

アイドル接続のメモリ使用量を最適化するための変更です。次のプロトコルで効果が見込まれます。

| プロトコル | TCP | UDP |
|------------------------------------------------------|------------------|------------------|
| HTTPプロキシサーバ | ✓ | / |
| SOCKS5 | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022 | ✓ | ✓ |
| Trojan | / | ✓ |
| TUIC/Hysteria/Hysteria2 | ✗ | ✓ |
| 多重化 | ✗ | ✓ |
| 通常のTLS（追加サブプロトコルなしのTrojan/VLESS） | ✓ | / |
| その他のプロトコル | ✗ | ✗ |

一方で、既存のどの機能にも不具合が生じる可能性があります。このバージョンで問題が発生した場合は、ぜひご報告ください。

#### 1.8.0-alpha.13

* 不具合の修正と改善

#### 1.8.0-alpha.10

* URLTestアウトバウンドに`idle_timeout`を追加 **1**
* 不具合の修正と改善

**1**:

URLTestが一定時間アイドル状態になると、定期的な遅延テストが一時停止します。

#### 1.7.2

* 不具合の修正と改善

#### 1.8.0-alpha.8

* JSONデコードのエラーメッセージにコンテキストを追加 **1**
* 内部からのfake-ipクエリを拒否 **2**
* 不具合の修正と改善

**1**:

JSONの解析エラーに現在のキーのパスが含まれるようになりました。Go 1.21以降でコンパイルした場合にのみ有効です。

**2**:

すべての内部DNSクエリで、`server`のタイプが`fakeip`のDNSルールをスキップするようになりました。また、デフォルトのDNSサーバに`fakeip`を指定できなくなりました。

誤った使い方をできなくするための変更であり、基本的に対応は不要です。

#### 1.8.0-alpha.7

* 不具合の修正と改善

#### 1.7.1

* 不具合の修正と改善

#### 1.8.0-alpha.6

* ルールセットのマッチングロジックを修正 **1**
* 不具合の修正と改善

**1**:

今後は`rule_set`ルール項目内のルールを、常にAND条件で評価するのではなく、ルールセットを使用する側のルールに論理的にマージされたものとして扱えます。

#### 1.8.0-alpha.5

* ルールセットを並列に初期化
* `source_ip_is_private`と`ip_is_private`を独立したルールに変更 **1**

**1**:

GeoIPの国コード`private`はもともと存在せず、実際にはV2Ray内部で実装されていたものです。GeoIPの非推奨化に伴い、このルールを独立させました。[移行](/migration/#geoipからルールセットへの移行)を参照してください。

#### 1.8.0-alpha.1

* キャッシュファイル設定をClash APIから独立したオプションに移行 **1**
* [ルールセット](/configuration/rule-set/)を導入 **2**
* `sing-box geoip`、`sing-box geosite`、`sing-box rule-set`コマンドを追加 **3**
* 論理ルールのネストを許可 **4**

**1**:

[キャッシュファイル](/configuration/experimental/cache-file/)と[移行](/migration/#clash-apiのキャッシュファイルから独立オプションへの移行)を参照してください。

**2**:

ルールセットは独立したルールの集合で、バイナリにコンパイルしてパフォーマンスを向上させることができます。従来のGeoIPやGeositeリソースより多くの種類のルールを含めることができ、読み込みが速く、メモリ使用量が少なく、自動更新も可能です。

[ルーティング#rule_set](/configuration/route/#rule_set)、[ルーティングルール](/configuration/route/rule/)、[DNSルール](/configuration/dns/rule/)、[ルールセット](/configuration/rule-set/)、[ソース形式](/configuration/rule-set/source-format/)、[ヘッドレスルール](/configuration/rule-set/headless-rule/)を参照してください。

GEOリソースの移行については、[GeoIPからルールセットへの移行](/migration/#geoipからルールセットへの移行)と[Geositeからルールセットへの移行](/migration/#geositeからルールセットへの移行)を参照してください。

**3**:

新しいコマンドでGeoIP、Geosite、ルールセットの各リソースを管理でき、GEOリソースからルールセットへの移行も簡単になります。

**4**:

ルーティングルール、DNSルール、および新しいヘッドレスルールで、論理ルールの中に論理ルールをネストできるようになりました。

### 1.7.0

* 不具合の修正と改善

1.6以降の主な変更点

* TUNインバウンドで[経路の除外](/configuration/inbound/tun/)に対応
* [インバウンドのリッスンオプション](/configuration/shared/listen/)に`udp_disable_domain_unmapping`を追加 **1**
* [HTTPUpgrade V2Rayトランスポート](/configuration/shared/v2ray-transport/#httpupgrade)に対応 **2**
* 多重化とUoTのサーバをインバウンドに移行 **3**
* 多重化でTCP Brutalに対応 **4**
* ルーティングルールとDNSルールに`wifi_ssid`と`wifi_bssid`を追加 **5**
* quic-goをv0.40.0に更新
* gVisorを20231113.0に更新

**1**:

有効にすると、ドメイン宛てのUDPプロキシリクエストに対して、マッピングされたドメインの代わりに元のパケットアドレスを応答に含めて送信します。

このオプションは、Surgeのようにドメインアドレスを持つUDPパケットの受信に対応していないクライアントとの互換性を保つためのものです。

**2**:

V2Ray 5.10.0で導入されました。

新しいHTTPUpgradeトランスポートはWebSocketよりもパフォーマンスが高く、CDNの悪用により適しています。

**3**:

1.7.0以降、多重化はデフォルトで無効になるため、インバウンドオプションで明示的に有効にする必要があります。

**4**

HysteriaのBrutal輻輳制御アルゴリズムをTCPで使用します。Linuxサーバにカーネルモジュールをインストールする必要があります。詳しくは[TCP Brutal](/configuration/shared/tcp-brutal/)を参照してください。

**5**:

AndroidとAppleプラットフォームのGUIクライアントでのみ利用できます。

#### 1.7.0-rc.3

* 不具合の修正と改善

#### 1.6.7

* macOSのスタンドアロンGUIクライアントにシステム拡張をアンインストールするボタンを追加
* TUIC/Hysteria2インバウンドでUDPのユーザコンテキストが欠けていた問題を修正
* 不具合の修正と改善

#### 1.7.0-rc.2

* TUIC/Hysteria2インバウンドでUDPのユーザコンテキストが欠けていた問題を修正
* macOSのスタンドアロンGUIクライアントにシステム拡張をアンインストールするボタンを追加

#### 1.6.6

* 不具合の修正と改善

#### 1.7.0-rc.1

* 不具合の修正と改善

#### 1.7.0-beta.5

* gVisorを20231113.0に更新
* 不具合の修正と改善

#### 1.7.0-beta.4

* ルーティングルールとDNSルールに`wifi_ssid`と`wifi_bssid`を追加 **1**
* 不具合の修正と改善

**1**:

AndroidとAppleプラットフォームのGUIクライアントでのみ利用できます。

#### 1.7.0-beta.3

* TTLが0の場合に誤ってリセットされる問題を修正
* 不具合の修正と改善

#### 1.6.5

* TUICインバウンドの認証失敗時にクラッシュする問題を修正
* 不具合の修正と改善

#### 1.7.0-beta.2

* TUICインバウンドの認証失敗時にクラッシュする問題を修正
* quic-goをv0.40.0に更新
* 不具合の修正と改善

#### 1.6.4

* 不具合の修正と改善

#### 1.7.0-beta.1

* 不具合の修正と改善

#### 1.6.3

* iOS/Android版でプロファイルの自動更新を修正
* 不具合の修正と改善

#### 1.7.0-alpha.11

* iOS/Android版でプロファイルの自動更新を修正
* 不具合の修正と改善

#### 1.7.0-alpha.10

* TLS使用時にtcp-brutalが動作しない問題を修正
* Androidクライアントが終了しないことがある問題を修正
* 不具合の修正と改善

#### 1.6.2

* 不具合の修正と改善

#### 1.6.1

* [Androidクライアント](/clients/android/)をGoogle Playストアで公開しました ▶️
* 不具合の修正と改善

#### 1.7.0-alpha.6

* 不具合の修正と改善

#### 1.7.0-alpha.4

* 多重化とUoTのサーバをインバウンドに移行 **1**
* 多重化でTCP Brutalに対応 **2**

**1**:

1.7.0以降、多重化はデフォルトで無効になるため、インバウンドオプションで明示的に有効にする必要があります。

**2**

HysteriaのBrutal輻輳制御アルゴリズムをTCPで使用します。Linuxサーバにカーネルモジュールをインストールする必要があります。詳しくは[TCP Brutal](/configuration/shared/tcp-brutal/)を参照してください。

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Rayトランスポート](/configuration/shared/v2ray-transport/#httpupgrade)に対応 **1**
* 不具合の修正と改善

**1**:

V2Ray 5.10.0で導入されました。

新しいHTTPUpgradeトランスポートはWebSocketよりもパフォーマンスが高く、CDNの悪用により適しています。

### 1.6.0

* 不具合の修正と改善

1.5以降の主な変更点

* [Apple tvOSクライアント](/clients/apple/)をApp Storeで公開しました 🍎
* TUICとHysteria2のBBR輻輳制御を更新 **1**
* Hysteria2のBrutal輻輳制御を更新
* Hysteria2に`brutal_debug`オプションを追加
* 従来のHysteriaプロトコルを更新 **2**
* TLS自己署名用の鍵ペアを生成するコマンドを追加
* 予告どおり[非推奨機能一覧](/deprecated/)に記載の機能を削除

**1**:

既存のGo製BBR輻輳制御実装は、いずれもレビューや単体テストを経ていません。この更新は旧実装の複数回送信の不具合に対処するためのものですが、新たな問題が生じる可能性があります。

**2**

原作者との協議に基づき、旧プロトコル（Hysteria 1）のBrutal輻輳制御とQUICプロトコルのパラメータをHysteria 2と一致するように更新しました。

#### 1.7.0-alpha.2

* 1.7.0-alpha.1で発生した不具合を修正

#### 1.7.0-alpha.1

* TUNインバウンドで[経路の除外](/configuration/inbound/tun/)に対応
* [インバウンドのリッスンオプション](/configuration/shared/listen/)に`udp_disable_domain_unmapping`を追加 **1**
* 不具合の修正と改善

**1**:

有効にすると、ドメイン宛てのUDPプロキシリクエストに対して、マッピングされたドメインの代わりに元のパケットアドレスを応答に含めて送信します。

このオプションは、Surgeのようにドメインアドレスを持つUDPパケットの受信に対応していないクライアントとの互換性を保つためのものです。

#### 1.5.5

* LinuxでIPv6の`auto_route`を修正 **1**
* 旧バージョンのWindowsとmacOS向けのレガシービルドを追加 **2**
* 不具合の修正と改善

**1**:

`auto_route`が有効で`strict_route`が無効の場合に、外部のIPv6アドレスからデバイスにアクセスできるようになりました。

**2**:

Windows 7、8、Server 2008、Server 2012、およびmacOS 10.13 High Sierra、10.14 Mojaveで動作する最後のバージョンであるGo 1.20でビルドしています。

#### 1.6.0-rc.4

* 不具合の修正と改善

#### 1.6.0-rc.1

* 旧バージョンのWindowsとmacOS向けのレガシービルドを追加 **1**
* 不具合の修正と改善

**1**:

Windows 7、8、Server 2008、Server 2012、およびmacOS 10.13 High Sierra、10.14 Mojaveで動作する最後のバージョンであるGo 1.20でビルドしています。

#### 1.6.0-beta.4

* LinuxでIPv6の`auto_route`を修正 **1**
* 不具合の修正と改善

**1**:

`auto_route`が有効で`strict_route`が無効の場合に、外部のIPv6アドレスからデバイスにアクセスできるようになりました。

#### 1.5.4

* arm32デバイスでClashキャッシュがクラッシュする問題を修正
* 不具合の修正と改善

#### 1.6.0-beta.3

* 従来のHysteriaプロトコルを更新 **1**
* 不具合の修正と改善

**1**

原作者との協議に基づき、旧プロトコル（Hysteria 1）のBrutal輻輳制御とQUICプロトコルのパラメータをHysteria 2と一致するように更新しました。

#### 1.6.0-beta.2

* TLS自己署名用の鍵ペアを生成するコマンドを追加
* Hysteria2のBrutal輻輳制御を更新
* arm32デバイスでClashキャッシュがクラッシュする問題を修正
* golang.org/x/netをv0.17.0に更新
* 不具合の修正と改善

#### 1.6.0-beta.3

* 従来のHysteriaプロトコルを更新 **1**
* 不具合の修正と改善

**1**

原作者との協議に基づき、旧プロトコル（Hysteria 1）のBrutal輻輳制御とQUICプロトコルのパラメータをHysteria 2と一致するように更新しました。

#### 1.6.0-beta.2

* TLS自己署名用の鍵ペアを生成するコマンドを追加
* Hysteria2のBrutal輻輳制御を更新
* arm32デバイスでClashキャッシュがクラッシュする問題を修正
* golang.org/x/netをv0.17.0に更新
* 不具合の修正と改善

#### 1.5.3

* Android 14との互換性の問題を修正
* 不具合の修正と改善

#### 1.6.0-beta.1

* 不具合の修正と改善

#### 1.6.0-alpha.5

* Android 14との互換性の問題を修正
* TUICとHysteria2のBBR輻輳制御を更新 **1**
* 不具合の修正と改善

**1**:

既存のGo製BBR輻輳制御実装は、いずれもレビューや単体テストを経ていません。この更新は1.6.0-alpha.1で導入した新しい実装のメモリリークを修正するためのものですが、新たな問題が生じる可能性があります。

#### 1.6.0-alpha.4

* Hysteria2に`brutal_debug`オプションを追加
* 不具合の修正と改善

#### 1.5.2

* [Apple tvOSクライアント](/clients/apple/)をApp Storeで公開しました 🍎
* 不具合の修正と改善

#### 1.6.0-alpha.3

* 不具合の修正と改善

#### 1.6.0-alpha.2

* 不具合の修正と改善

#### 1.5.1

* 不具合の修正と改善

#### 1.6.0-alpha.1

* TUICとHysteria2のBBR輻輳制御を更新 **1**
* quic-goをv0.39.0に更新
* gVisorを20230814.0に更新
* 予告どおり[非推奨機能一覧](/deprecated/)に記載の機能を削除
* 不具合の修正と改善

**1**:

既存のGo製BBR輻輳制御実装は、いずれもレビューや単体テストを経ていません。この更新は旧実装の複数回送信の不具合に対処するためのものですが、新たな問題が生じる可能性があります。

### 1.5.0

* 不具合の修正と改善

1.4以降の主な変更点

* TLSで[ECHサーバ](/configuration/shared/tls/)に対応
* TLS ECHのクライアント設定を改善
* TLS ECHの鍵ペア生成機能を追加 **1**
* QUICベースのプロトコルでTLS ECHに対応 **2**
* HTTPインバウンドの`set_system_proxy`オプションでKDEに対応
* Hysteria2プロトコルに対応 **3**
* `Selector`と`URLTest`のアウトバウンドに`interrupt_exist_connections`オプションを追加 **4**
* ACME TLS証明書発行機能でDNS01チャレンジに対応 **5**
* `merge`コマンドを追加 **6**
* [非推奨機能一覧](/deprecated/)に対象機能を明記

**1**:

次のコマンドを使用します。`sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`、`Hysteria[/2]`、`TUIC`、`V2ray QUIC transport`を含むすべてのインバウンドとアウトバウンドに対応しています。

**3**:

[Hysteria2インバウンド](/configuration/inbound/hysteria2/)と[Hysteria2アウトバウンド](/configuration/outbound/hysteria2/)を参照してください。

プロトコルの説明については[https://v2.hysteria.network](https://v2.hysteria.network)を参照してください。

**4**:

選択したアウトバウンドが変わったときに既存の接続を切断します。

この設定の影響を受けるのはインバウンド接続のみです。内部接続は常に切断されます。

**5**:

`Alibaba Cloud DNS`と`Cloudflare`のみに対応しています。[ACMEフィールド](/configuration/shared/tls#acmeフィールド)と[DNS01チャレンジフィールド](/configuration/shared/dns01_challenge/)を参照してください。

**6**:

このコマンドは設定ファイル内のパスで参照されるリソースも解析し、TLS証明書やSSH秘密鍵などを設定に直接埋め込んだ形式に置き換えます。

#### 1.5.0-rc.6

* 不具合の修正と改善

#### 1.4.6

* 不具合の修正と改善

#### 1.5.0-rc.5

* SOCKS5インバウンドの不適切な認証に関する脆弱性を修正
* 不具合の修正と改善

**セキュリティに関するお知らせ**

この更新では、sing-boxのSOCKSインバウンドの不適切な認証に関する脆弱性を修正しました。この脆弱性により、攻撃者は細工したリクエストを送信してユーザ認証を回避できます。安全でない環境でユーザ認証を使用するSOCKSサーバを公開しているすべての方に、直ちに更新することをお勧めします。

#### 1.4.5

* SOCKS5インバウンドの不適切な認証に関する脆弱性を修正
* 不具合の修正と改善

**セキュリティに関するお知らせ**

この更新では、sing-boxのSOCKSインバウンドの不適切な認証に関する脆弱性を修正しました。この脆弱性により、攻撃者は細工したリクエストを送信してユーザ認証を回避できます。安全でない環境でユーザ認証を使用するSOCKSサーバを公開しているすべての方に、直ちに更新することをお勧めします。

#### 1.5.0-rc.3

* 不具合の修正と改善

#### 1.5.0-beta.12

* `merge`コマンドを追加 **1**
* 不具合の修正と改善

**1**:

このコマンドは設定ファイル内のパスで参照されるリソースも解析し、TLS証明書やSSH秘密鍵などを設定に直接埋め込んだ形式に置き換えます。

```
Merge configurations

Usage:
  sing-box merge [output] [flags]

Flags:
  -h, --help   help for merge

Global Flags:
  -c, --config stringArray             set configuration file path
  -C, --config-directory stringArray   set configuration directory path
  -D, --directory string               set working directory
      --disable-color                  disable color output
```

#### 1.5.0-beta.11

* ACME TLS証明書発行機能でDNS01チャレンジに対応 **1**
* 不具合の修正と改善

**1**:

`Alibaba Cloud DNS`と`Cloudflare`のみに対応しています。[ACMEフィールド](/configuration/shared/tls#acmeフィールド)と[DNS01チャレンジフィールド](/configuration/shared/dns01_challenge/)を参照してください。

#### 1.5.0-beta.10

* `Selector`と`URLTest`のアウトバウンドに`interrupt_exist_connections`オプションを追加 **1**
* 不具合の修正と改善

**1**:

選択したアウトバウンドが変わったときに既存の接続を切断します。

この設定の影響を受けるのはインバウンド接続のみです。内部接続は常に切断されます。

#### 1.4.3

* 不具合の修正と改善

#### 1.5.0-beta.8

* 不具合の修正と改善

#### 1.4.2

* 不具合の修正と改善

#### 1.5.0-beta.6

* 公式Hysteria2サーバおよびクライアントとの互換性の問題を修正
* 不具合の修正と改善
* [非推奨機能一覧](/deprecated/)に対象機能を明記

#### 1.5.0-beta.3

* 不具合の修正と改善
* Hysteria2のドキュメントを更新 **1**

**1**:

`fastOpen=false`を使用する場合、またはUDP MTUが1200以上の場合に、公式Hysteria2サーバおよびクライアントとの互換性に問題があることを示す注記を追加しました。

#### 1.5.0-beta.2

* Hysteria2プロトコルに対応 **1**
* 不具合の修正と改善

**1**:

[Hysteria2インバウンド](/configuration/inbound/hysteria2/)と[Hysteria2アウトバウンド](/configuration/outbound/hysteria2/)を参照してください。

プロトコルの説明については[https://v2.hysteria.network](https://v2.hysteria.network)を参照してください。

#### 1.5.0-beta.1

* TLSで[ECHサーバ](/configuration/shared/tls/)に対応
* TLS ECHのクライアント設定を改善
* TLS ECHの鍵ペア生成機能を追加 **1**
* QUICベースのプロトコルでTLS ECHに対応 **2**
* HTTPインバウンドの`set_system_proxy`オプションでKDEに対応

**1**:

次のコマンドを使用します。`sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`、`Hysteria`、`TUIC`、`V2ray QUIC transport`を含むすべてのインバウンドとアウトバウンドに対応しています。

#### 1.4.1

* 不具合の修正と改善

### 1.4.0

* 不具合を修正し、依存関係を更新

1.3以降の主な変更点

* TUICに対応 **1**
* TUICクライアントに`udp_over_stream`オプションを追加 **2**
* MultiPath TCPに対応 **3**
* TUNインバウンドに`include_interface`と`exclude_interface`のオプションを追加
* ネットワーク未接続時やデバイスのアイドル時に定期タスクを一時停止
* AndroidとAppleプラットフォームのクライアントを改善

*1*:

[TUICインバウンド](/configuration/inbound/tuic/)と[TUICアウトバウンド](/configuration/outbound/tuic/)を参照してください。

**2**:

これは[UDP over TCPプロトコル](/configuration/shared/udp-over-tcp/)をTUIC向けに移植したもので、TUICにはないQUICストリームベースのUDPリレーモードを提供します。追加のプロトコルであるため、サーバにはsing-boxまたはこのプロトコルと互換性のある別のプログラムを使用する必要があります。

このモードは通常のUDPプロキシ用途では効果がありません。ストリーミング型のUDPトラフィック（主にQUICストリーム）を中継する場合にのみ使用してください。

*3*:

sing-boxをGo 1.21でコンパイルする必要があります。

#### 1.4.0-rc.3

* 不具合の修正と改善

#### 1.4.0-rc.2

* 不具合の修正と改善

#### 1.4.0-rc.1

* TUICのUDP処理を修正

#### 1.4.0-beta.6

* TUICクライアントに`udp_over_stream`オプションを追加 **1**
* TUNインバウンドに`include_interface`と`exclude_interface`のオプションを追加
* 不具合の修正と改善

**1**:

これは[UDP over TCPプロトコル](/configuration/shared/udp-over-tcp/)をTUIC向けに移植したもので、TUICにはないQUICストリームベースのUDPリレーモードを提供します。追加のプロトコルであるため、サーバにはsing-boxまたはこのプロトコルと互換性のある別のプログラムを使用する必要があります。

このモードは通常のUDPプロキシ用途では効果がありません。ストリーミング型のUDPトラフィック（主にQUICストリーム）を中継する場合にのみ使用してください。

#### 1.4.0-beta.5

* 不具合の修正と改善

#### 1.4.0-beta.4

* GUIクライアントでグループの展開状態を保存
* 不具合の修正と改善

#### 1.4.0-beta.3

* 不具合の修正と改善

#### 1.4.0-beta.2

* MultiPath TCPに対応 **1**
* 上流の変更に伴い、Go 1.18と1.19でのQUICサポートを終了
* 不具合の修正と改善

*1*:

sing-boxをGo 1.21でコンパイルする必要があります。

#### 1.4.0-beta.1

* TUICに対応 **1**
* ネットワーク未接続時やデバイスのアイドル時に定期タスクを一時停止
* 不具合の修正と改善

*1*:

[TUICインバウンド](/configuration/inbound/tuic/)と[TUICアウトバウンド](/configuration/outbound/tuic/)を参照してください。

#### 1.3.6

* 不具合の修正と改善

#### 1.3.5

* 不具合の修正と改善
* [Apple tvOS](/clients/apple/)向けクライアントアプリを公開 **1**
* Androidクライアントでアプリごとのプロキシと、アプリのインストール/更新時のトリガーに対応
* Android/iOS/macOSクライアントでプロファイルの共有に対応

**1**:

tvOS 17が必要なため、現時点ではアプリをApp Storeに提出できません。ダウンロードはTestFlightからのみ可能です。

#### 1.3.4

* 不具合の修正と改善
* [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)で公開しました。これからもずっと無料です! 審査の厳格化と長期化により、ストア版のリリースが遅れる点にご注意ください。
* macOSクライアントのスタンドアロン版を作成しました（従来のアプリ拡張はApp Storeでの配信に依存しています）。リリースページからSFM-version-universal.zipをダウンロードできます。

#### 1.3.3

* 不具合の修正と改善

#### 1.3.1-rc.1

* 不具合を修正し、依存関係を更新

#### 1.3.1-beta.3

* [新しいiOS](/clients/apple/)および[macOS](/clients/apple/)向けクライアントアプリを公開 **1**
* 不具合の修正と改善

**1**:

以前のTestFlightリンクとアプリは無効になりました。

#### 1.3.1-beta.2

* 不具合を修正し、依存関係を更新

#### 1.3.1-beta.1

* 不具合の修正と改善

### 1.3.0

* 不具合を修正し、依存関係を更新

1.2以降の主な変更点

* [FakeIP](/configuration/dns/fakeip/)に対応 **1**
* 多重化を改善 **2**
* [DNS逆マッピング](/configuration/dns#reverse_mapping)に対応
* DNSルールアクション`rewrite_ttl`を追加
* Clash APIオプション`store_fakeip`を追加
* [WireGuard](/configuration/outbound/wireguard#peers)アウトバウンドで複数のピアに対応
* ループバック検出を追加
* Clash APIにClash.Meta APIとの互換性を追加
* Clashの`external_ui`で指定したディレクトリが空の場合、デフォルトでYacd-metaをダウンロード
* HTTPアウトバウンドにpathとheadersオプションを追加
* ネットワークの変更後にURLTestを再実行
* iOSで`system` TUNスタックを修正
* Android/iOSのネットワーク監視を修正
* VLESSとXUDPのプロトコルを更新
* Clash APIなどのトラフィック統計システムとspliceを併用できるように変更
* アイドル接続のメモリ使用量を大幅に削減
* DNSキャッシュを改善
* DNSに`independent_cache`[オプション](/configuration/dns#independent_cache)を追加
* Shadowsocksクライアントを再実装
* VLESSアウトバウンドで多重化に対応
* システムTUNスタックが動作するようにWindowsファイアウォールのルールを自動追加
* ShadowTLSクライアントのTLS 1.2対応を修正
* Clashキャッシュファイルに`cache_id`[オプション](/configuration/experimental/cache-file/#cache_id)を追加
* Androidの`local` DNSトランスポートを修正

*1*:

詳しくは[FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)を参照してください。

*2*:

新しい多重化プロトコル`h2mux`と多重化オプション`padding`を追加しました。[多重化](/configuration/shared/multiplex/)を参照してください。

#### 1.3-rc2

* Androidの`local` DNSトランスポートを修正
* 不具合を修正し、依存関係を更新

#### 1.3-rc1

* 不具合を修正し、依存関係を更新

#### 1.3-beta14

* 不具合の修正と改善

#### 1.3-beta13

* fakeipドメインの解決を修正 **1**
* L3ルーティングを非推奨に変更
* 不具合を修正し、依存関係を更新

**1**:

接続先アドレスをfakeipから取得した場合は、サーバタイプがfakeipのDNSルールをスキップします。

#### 1.3-beta12

* システムTUNスタックが動作するようにWindowsファイアウォールのルールを自動追加
* ShadowTLSクライアントのTLS 1.2対応を修正
* Clashキャッシュファイルに`cache_id`[オプション](/configuration/experimental/cache-file/#cache_id)を追加
* 不具合の修正と改善

#### 1.3-beta11

* 不具合を修正し、依存関係を更新

#### 1.3-beta10

* 直接コピーを改善 **1**
* DNSキャッシュを改善
* DNSに`independent_cache`[オプション](/configuration/dns#independent_cache)を追加
* Shadowsocksクライアントを再実装 **2**
* VLESSアウトバウンドで多重化に対応
* WireGuardのgVisor TCP接続にTCPキープアライブを設定
* 不具合の修正と改善

**1**:

* Clash APIなどのトラフィック統計システムとspliceを併用できるように変更
* アイドル接続のメモリ使用量を大幅に削減

**2**:

パフォーマンスを向上させ、メモリ使用量を削減しました。

#### 1.3-beta9

* 多重化を改善 **1**
* 不具合の修正と改善

*1*:

新しい多重化プロトコル`h2mux`と多重化オプション`padding`を追加しました。[多重化](/configuration/shared/multiplex/)を参照してください。

#### 1.2.6

* 不具合を修正し、依存関係を更新

#### 1.3-beta8

* iOSで`system` TUNスタックを修正
* Android/iOSのネットワーク監視を修正
* VLESSとXUDPのプロトコルを更新 **1**
* 不具合の修正と改善

*1*:

visionフローが有効な場合、この更新によりVLESSのXUDPに互換性のない変更が加わります。

#### 1.3-beta7

* HTTPアウトバウンドに`path`と`headers`のオプションを追加
* Shadowsocksの従来のAEADインバウンドで複数ユーザに対応
* 不具合の修正と改善

#### 1.2.4

* 不具合の修正と改善

#### 1.3-beta6

* WireGuardの再接続を修正
* ネットワークの変更後にURLTestを再実行
* 不具合を修正し、依存関係を更新

#### 1.3-beta5

* Clash APIにClash.Meta APIとの互換性を追加
* Clashの`external_ui`で指定したディレクトリが空の場合、デフォルトでYacd-metaをダウンロード
* HTTPアウトバウンドにpathとheadersオプションを追加
* 不具合の修正と改善

#### 1.3-beta4

* 不具合を修正

#### 1.3-beta2

* Clashの`external_ui`で指定したディレクトリが空の場合、clash-dashboardをダウンロード
* 不具合を修正し、依存関係を更新

#### 1.3-beta1

* [DNS逆マッピング](/configuration/dns#reverse_mapping)に対応
* [L3ルーティング](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md)に対応 **1**
* DNSルールアクション`rewrite_ttl`を追加
* [FakeIP](/configuration/dns/fakeip/)に対応 **2**
* Clash APIオプション`store_fakeip`を追加
* [WireGuard](/configuration/outbound/wireguard#peers)アウトバウンドで複数のピアに対応
* ループバック検出を追加

*1*:

現在は、[接続を直接WireGuardにルーティング](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md)したり、IP層で接続をブロックしたりするために使用できます。

*2*:

詳しくは[FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)を参照してください。

#### 1.2.3

* [新しいAndroidクライアントアプリ](/clients/android/)を公開
* UDPのドメイン宛先NATを改善
* realityプロトコルを更新
* DNSレスポンスのTTL計算を修正
* V2Ray HTTPトランスポートの互換性を修正
* 不具合を修正し、依存関係を更新

#### 1.2.2

* DNSルールで`any`アウトバウンドを許可 **1**
* 不具合を修正し、依存関係を更新

*1*:

サーバのアドレスを解決するクエリにマッチさせるには、`any`アウトバウンドルールを使用できるようになりました。すべてのサーバドメインを`domain`ルールに列挙する必要がなくなります。

#### 1.2.1

* V2Ray HTTPトランスポートのリクエストでデフォルトホストが欠けていた問題を修正
* macOSでTUNの起動時と終了時にDNSキャッシュを消去
* TUNのDNSハイジャックとsystemd-resolvedの互換性の問題を修正

### 1.2.0

* 不具合を修正し、依存関係を更新

1.1以降の主な変更点

* [新しいiOSクライアントアプリ](/clients/apple/)を公開
* [UDP over TCPプロトコルバージョン2](/configuration/shared/udp-over-tcp/)を導入
* TUNインバウンドに[プラットフォームオプション](/configuration/inbound/tun#platform)を追加
* [ShadowTLSプロトコルv3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)を追加
* [VLESSサーバ](/configuration/inbound/vless/)と[vision](/configuration/outbound/vless#flow)に対応
* [reality TLS](/configuration/shared/tls/)に対応
* [NTPサービス](/configuration/ntp/)を追加
* [DHCP DNSサーバ](/configuration/dns/server/)に対応
* SSHの[ホスト鍵の検証](/configuration/outbound/ssh/)に対応
* DNSルール項目[query_type](/configuration/dns/rule/)を追加
* V2Rayトランスポートでフォールバックに対応
* HTTPベースのV2RayトランスポートでカスタムTLSサーバに対応
* HTTPベースのV2Rayトランスポートでヘルスチェックに対応
* 複数の設定ファイルに対応

#### 1.2-rc1

* 不具合を修正し、依存関係を更新

#### 1.2-beta10

* 複数の設定ファイルに対応 **1**
* 不具合を修正し、依存関係を更新

*1*:

`--config`または`-c`パラメータを複数回指定できるようになりました。新しい`--config-directory`または`-C`パラメータを使って、ディレクトリ内のすべての設定ファイルを読み込むこともできます。

読み込んだ設定ファイルは名前順に並べ替えられます。マージの順序を指定したい場合はファイル名の先頭に数字を付けてください。

#### 1.1.7

* VMessサーバの安定性を向上
* Windowsで`auto_detect_interface`がデフォルトインターフェイスを誤認する問題を修正
* 不具合を修正し、依存関係を更新

#### 1.2-beta9

* [UDP over TCPプロトコルバージョン2](/configuration/shared/udp-over-tcp/)を導入
* HTTPベースのV2Rayトランスポートでヘルスチェックに対応
* reality TLS設定のshort_idの長さ制限を撤廃
* 不具合を修正し、依存関係を更新

#### 1.2-beta8

* realityとuTLSのライブラリを更新
* Windowsで`auto_detect_interface`がデフォルトインターフェイスを誤認する問題を修正

#### 1.2-beta7

* VLESSのvisionサブプロトコルとXray-coreクライアント間の互換性の問題を修正
* VMessサーバの安定性を向上

#### 1.2-beta6

* [新しいiOSクライアントアプリ](/clients/apple/)を公開
* TUNインバウンドに[プラットフォームオプション](/configuration/inbound/tun#platform)を追加
* HTTPベースのV2RayトランスポートでカスタムTLSサーバに対応
* generateコマンドを追加
* VLESSでXUDPをデフォルトで有効化
* realityサーバを更新
* visionプロトコルを更新
* [VLESSサーバのユーザフロー](/configuration/inbound/vless#usersflow)を修正
* 不具合を修正
* 依存関係を更新

#### 1.2-beta5

* [VLESSサーバ](/configuration/inbound/vless/)と[vision](/configuration/outbound/vless#flow)に対応
* [reality TLS](/configuration/shared/tls/)に対応
* プライベートアドレスのマッチングを修正

#### 1.1.6

* VMessリクエストを改善
* LinuxでのIPv6リダイレクトを修正
* GeoIPのprivateのマッチングを修正
* HysteriaのUDPメッセージの解析を修正
* SOCKSの接続応答を修正
* トランスポートが有効な場合はVMessのヘッダ保護を無効化
* QUIC v2のバージョン番号と初期ソルトを更新

#### 1.2-beta4

* [NTPサービス](/configuration/ntp/)を追加
* ShadowTLSで複数のサーバ名と複数のユーザに対応
* ShadowTLS v3で厳格モードに対応
* ShadowTLS v3でuTLSに対応

#### 1.2-beta3

* QUIC v2のバージョン番号と初期ソルトを更新
* ShadowTLS v3の実装を修正

#### 1.2-beta2

* [ShadowTLSプロトコルv3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)を追加
* V2Rayトランスポートでフォールバックに対応
* HysteriaのUDPメッセージの解析を修正
* SOCKSの接続応答を修正
* トランスポートが有効な場合はVMessのヘッダ保護を無効化

#### 1.2-beta1

* [DHCP DNSサーバ](/configuration/dns/server/)に対応
* SSHの[ホスト鍵の検証](/configuration/outbound/ssh/)に対応
* DNSルール項目[query_type](/configuration/dns/rule/)を追加
* V2Rayの[ユーザ統計](/configuration/experimental/v2ray-api/#statsusers)APIを追加
* 新しいClash DNSクエリAPIを追加
* VMessリクエストを改善
* LinuxでのIPv6リダイレクトを修正
* GeoIPのprivateのマッチングを修正

#### 1.1.5

* Go 1.20に対応
* インバウンドのDFのデフォルト値を修正
* Naiveインバウンドのauth_userルーティングを修正
* gRPC Liteのヘッダを修正
* ルーティングルールでドメイン名の大文字と小文字を区別しないように変更

#### 1.1.4

* DNSログを修正
* クローズ後のHTTP/2接続に書き込む問題を修正
* IPv6アドレスを直接指定したときのUDP DNSトランスポートの作成処理を修正

#### 1.1.2

* HTTPプロキシ認証を修正
* ストリームパケット接続からのユーザ取得を修正
* DNSレスポンスのTTLを修正
* パケット接続の上書き処理を修正
* システムプロキシのバイパスリストを上書きしないように変更
* DNSログを改善

#### 1.1.1

* ACME設定を修正
* VMessのパケット接続を修正
* quic-goのDF設定エラーを抑制

#### 1.1

* Clashキャッシュの終了処理を修正

1.0以降の主な変更点

* AndroidのVpnServiceとの併用に対応
* WireGuardアウトバウンドでTUNに対応
* システムTUNスタックを追加
* 設定ファイルにコメントフィルタを追加
* PROXYプロトコルヘッダを省略可能にするオプションを追加
* Clashモードとその永続化に対応
* アウトバウンドのTLSオプションでTLS ECHとuTLSに対応
* simple-obfsとv2ray-pluginを内蔵
* ShadowsocksRアウトバウンドを追加
* VLESSアウトバウンドとXUDPを追加
* HysteriaのTCPハンドシェイク応答待ちを省略
* すべてのインバウンドでV2Ray Muxに対応
* VMessでXUDPに対応
* WebSocketの書き込み処理を改善
* TProxyの書き戻し処理を改善
* Windowsのマルチホーム環境での標準のDNS名前解決動作によるDNSリークを修正
* リッスンオプションsniff_timeoutを追加
* TUNでカスタムルートに対応
* WireGuardの予約バイトをカスタマイズするオプションを追加
* bind_addressをIPv4用とIPv6用に分割
* ShadowTLS v1とv2に対応

#### 1.1-rc1

* HTTP/2サーバのTLS設定を修正
* Shadowsocksマルチユーザインバウンドで無効な暗号方式を入力するとクラッシュする問題を修正
* UDPのリッスン処理を修正
* macOSで無効なパケットのチェックを修正

#### 1.1-beta18

* ShadowTLSサーバのアクティブプロービング対策を強化 **1**

**1**:

`fallback_after`オプションを削除しました。

#### 1.1-beta17

* ShadowTLSサーバを修正 **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after)オプションを追加しました。

#### 1.0.7

* x/h2の新しいデッドラインに対応
* パイプのコピー処理を修正
* XPlusパケットの復号処理を修正
* macOS Venturaでプロセス名のマッチングを修正
* smuxのキープアライブを修正
* VMessリクエストのバッファを修正
* h2cトランスポートを修正
* TorのGeoIPを修正
* MuxクライアントのUDP接続を修正
* DNSトランスポートのデフォルト戦略を修正

#### 1.1-beta16

* ShadowTLSサーバを改善
* DNSトランスポートのデフォルト戦略を修正
* uTLSをv1.2.0に更新

#### 1.1-beta15

* x/h2の新しいデッドラインに対応
* MuxクライアントのUDP接続を修正
* DNSバッファを修正
* QUIC DNSの再試行処理を修正
* TLS設定の作成処理を修正
* WebSocketのALPNを修正
* TorのGeoIPを修正

#### 1.1-beta14

* Hysteriaインバウンドで複数ユーザに対応 **1**
* 標準のgRPCでカスタムTLSクライアントに対応
* smuxのキープアライブを修正
* VMessリクエストのバッファを修正
* デフォルトのローカルDNSサーバの動作を修正
* h2cトランスポートを修正

*1*:

`auth`フィールドと`auth_str`フィールドを`users`フィールドに置き換えました。

#### 1.1-beta13

* WireGuardアウトバウンドにワーカー数を指定するオプションを追加
* bind_addressをIPv4用とIPv6用に分割
* WFPの操作を厳格なルーティングに移動
* WireGuardアウトバウンドの終了時にパニックが発生する問題を修正
* macOS Venturaでプロセス名のマッチングを修正
* QUICの接続マイグレーションを修正（@HyNetwork）
* QUICクライアントのSNI処理を修正（@HyNetwork）

#### 1.1-beta12

* uTLS設定を修正
* quic-goをv0.30.0に更新
* cloudflare-tlsをgo1.18.7に更新

#### 1.1-beta11

* WireGuardの予約バイトをカスタマイズするオプションを追加
* ShadowTLS v2を修正
* HTTP/3 DNSトランスポートを修正
* パイプのコピー処理を修正
* XPlusパケットの復号処理を修正
* V2Ray APIを修正
* ネットワーク未接続時のエラーを抑制
* ローカルDNSトランスポートを改善

#### 1.1-beta10

* リッスンオプション[sniff_timeout](/configuration/shared/listen#sniff_timeout)を追加
* TUNで[カスタムルート](/configuration/inbound/tun#inet4_route_address)に対応 **1**
* インターフェイス監視を修正
* WebSocketのヘッドルームを修正
* uTLSハンドシェイクを修正
* SSHアウトバウンドを修正
* 分割されたQUIC ClientHelloのスニッフィングを修正
* HysteriaのDFを修正
* Naiveのオーバーフローを修正
* UDP接続の前に宛先を確認
* uTLSをv1.1.5に更新
* tfo-goをv2.0.2に更新
* fsnotifyをv1.6.0に更新
* grpcをv1.50.1に更新

*1*:

Windowsの`strict_route`を削除しました。

#### 1.0.6

* SSHアウトバウンドを修正
* 分割されたQUIC ClientHelloのスニッフィングを修正
* Naiveのオーバーフローを修正
* UDP接続の前に宛先を確認

#### 1.1-beta9

* Windowsのルーティングを修正 **1**
* [V2Ray統計API](/configuration/experimental/v2ray-api/)を追加
* ShadowTLS v2に対応 **2**
* 不具合の修正と改善

**1**:

* Windowsの[マルチホーム環境での標準のDNS名前解決動作](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)によるDNSリークを修正
* 起動時と終了時にWindowsのDNSキャッシュを消去

**2**:

[ShadowTLSインバウンド](/configuration/inbound/shadowtls#version)と[ShadowTLSアウトバウンド](/configuration/outbound/shadowtls#version)を参照してください。

#### 1.1-beta8

* 終了時のリークを修正
* WebSocketの書き込み処理を改善
* TProxyの書き戻し処理を改善
* 4in6の処理を改善
* Shadowsocksプラグインを修正
* トランスポート接続の送信元アドレスが欠けていた問題を修正
* FQDNを使用するSOCKS5アウトバウンド接続を修正
* grpc-goからの送信元アドレスの読み取りを修正

#### 1.0.5

* トランスポート接続の送信元アドレスが欠けていた問題を修正
* FQDNを使用するSOCKS5アウトバウンド接続を修正
* grpc-goからの送信元アドレスの読み取りを修正

#### 1.1-beta7

* VMessインバウンドでV2Ray MuxとXUDPに対応
* VMessアウトバウンドでXUDPに対応
* directアウトバウンドでデフォルトでDFを無効化
* 1.1-beta6の不具合を修正

#### 1.1-beta6

* [URLTestアウトバウンド](/configuration/outbound/urltest/)を追加
* 1.1-beta5の不具合を修正

#### 1.1-beta5

* versionコマンドでタグを表示
* Clashのhelloを外部UIにリダイレクト
* ShadowsocksRの実装をClashに移行
* gVisorをオプション化 **1**
* miekg/dnsを使用するようにリファクタリング
* バインド制御をリファクタリング
* Go 1.18でのビルドを修正
* Clashのstore-selectedを修正
* gRPC接続の終了処理を修正
* ポートルールのマッチングロジックを修正
* Clash APIのプロキシタイプを修正

*1*:

ビルドタグ`no_gvisor`を`with_gvisor`に置き換えました。

デフォルトのTUNスタックをsystemに変更しました。

#### 1.0.4

* gRPC接続の終了処理を修正
* ポートルールのマッチングロジックを修正
* Clash APIのプロキシタイプを修正

#### 1.1-beta4

* [Shadowsocksプラグイン](/configuration/outbound/shadowsocks#plugin)としてsimple-obfsとv2ray-pluginを内蔵
* [ShadowsocksRアウトバウンド](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)を追加
* [VLESSアウトバウンドとXUDP](/configuration/outbound/vless/)を追加
* HysteriaのTCPハンドシェイク応答待ちを省略
* SOCKS4クライアントを修正
* Hysteriaインバウンドを修正
* 同時書き込みの不具合を修正

#### 1.0.3

* SOCKS4クライアントを修正
* Hysteriaインバウンドを修正
* 同時書き込みの不具合を修正

#### 1.1-beta3

* HTTP/2クライアントでカスタムTLSクライアントを使用する際の不具合を修正
* 1.1-beta2の不具合を修正

#### 1.1-beta2

* Clashモードとその永続化に対応 **1**
* アウトバウンドのTLSオプションでTLS ECHとuTLSに対応 **2**
* SOCKS4リクエストを修正
* 空のDNS結果の処理を修正

*1*:

Clash APIを使ったモード切り替えと`store-selected`に対応しました。[実験的機能](/configuration/experimental/)を参照してください。

*2*:

ECH（Encrypted Client Hello）は、クライアントがClientHelloメッセージの先頭部分を暗号化できるようにするTLS拡張です。[TLS#ECH](/configuration/shared/tls/#echフィールド)を参照してください。

uTLSは“crypto/tls”のフォークで、ClientHelloのフィンガープリンティングに対する耐性を提供します。[TLS#uTLS](/configuration/shared/tls#utls)を参照してください。

#### 1.0.2

* SOCKS4リクエストを修正
* 空のDNS結果の処理を修正

#### 1.1-beta1

* AndroidのVpnServiceとの併用に対応 **1**
* WireGuardアウトバウンドでTUNに対応 **2**
* システムTUNスタックを追加 **3**
* 設定ファイルにコメントフィルタを追加 **4**
* PROXYプロトコルヘッダを省略可能にするオプションを追加
* smuxに半クローズを追加
* UDPでDFをデフォルトで設定 **5**
* TUNのデフォルトMTUを9000に設定
* gVisorを20220905.0に更新

*1*:

以前のバージョンでは、TUNを有効にするとAndroid VPNが動作しませんでした。

VPN上でのTUNの使用と、TUN上でのVPNの使用に対応しました。[TUNインバウンド](/configuration/inbound/tun#auto_route)を参照してください。

*2*:

以前のリリースでは、WireGuardアウトバウンドにパフォーマンスの低いgVisor仮想インターフェイスを使用していました。

システムインターフェイスを自動的に利用できるようにしたことで、wireguard-goと同等のパフォーマンスを実現しました。

*3*:

gVisorに依存せず、状況によってはパフォーマンスが向上します。

互換性は低く、一部の環境では利用できない場合があります。

*4*:

コメント付きのJSON設定ファイルに対応しました。

*5*:

デフォルトでUDPのフラグメント化を禁止するようになりました。

shadowsocks-libev、shadowsocks-rust、quic-goなども、デフォルトで分割を無効にしています。

[ダイヤルフィールド](/configuration/shared/dial#udp_fragment)と[リッスンフィールド](/configuration/shared/listen#udp_fragment)を参照してください。

#### 1.0.1

* ip_cidrでの4in6アドレスのマッチングを修正
* Clash APIのログレベルの形式エラーを修正
* Clash APIでプロキシタイプが不明になる問題を修正

#### 1.0

* WireGuardの再接続を修正
* Naiveインバウンドの不具合を修正
* JSONの形式エラーメッセージを修正
* VMessの終了シグナルの処理を修正
* Hysteriaのストリームエラーを修正
* proxyprotoの失敗時にリスナーが閉じる問題を修正

#### 1.0-rc1

* ログのタイムスタンプの書き込みを修正
* ゼロの書き込み処理を修正
* directアウトバウンドの並列ダイヤルを修正
* TrojanのUDP書き込み処理を修正
* DNSルーティングを修正
* Geositeで属性に対応
* [ダイヤルフィールド](/configuration/shared/dial/)のドキュメントを更新

#### 1.0-beta3

* [インバウンドの連結](/configuration/shared/listen#detour)に対応
* ルール項目process_pathを追加
* macOSでリダイレクトに対応
* ShadowTLSの[インバウンド](/configuration/inbound/shadowtls/)、[アウトバウンド](/configuration/outbound/shadowtls/)、[設定例](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)を追加
* 所有者以外のユーザでのAndroidパッケージ検索を修正
* socksaddrの型判定条件を修正
* smuxのセッション状態を修正
* インバウンドとアウトバウンドのドキュメントを再構成
* 軽微な不具合を修正

#### 1.0-beta2

* [TUNインバウンド](/configuration/inbound/tun#strict_route)にstrict_routeオプションを追加
* [VMessアウトバウンド](/configuration/outbound/vmess/#packet_encoding)でpacketaddrに対応
* より高性能な代替gRPC実装を追加
* [Dockerイメージ](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)を追加
* スニッフィングによる宛先の上書きを修正

#### 1.0-beta1

* 初回リリース

##### 2022/08/26

* LinuxでのIPv6ルーティングを修正
* DNSメッセージの読み取りを修正

##### 2022/08/25

* TLSが有効な場合はVMessでautoの代わりにzeroを使用
* TrojanにALPN用のフォールバックを追加
* ip_cidrルールを改善
* bind_addressのフォーマットを修正
* 圧縮レスポンスを受け取る場合のHTTPプロキシの不具合を修正
* 接続のルーティングを修正

##### 2022/08/24

* Naiveのパディングを修正
* Unixの検索パスを修正
* 双方向通信に対応しない接続の終了処理を修正
* ACME EABに対応
* Windowsで接続が早期に閉じる問題を修正し、すべての例外を捕捉
* ドキュメントの簡体字中国語（zh-CN）訳を初公開

##### 2022/08/23

* VMessとTrojanで[V2Rayトランスポート](/configuration/shared/v2ray-transport/)に対応
* Naiveインバウンドで平文のHTTPリクエストを許可（nginxと併用可能に）
* PROXYプロトコルに対応
* 起動後にメモリを解放
* HTTPリクエストのX-Forward-Forを解析
* SIGHUPシグナルを処理

##### 2022/08/22

* [DNSサーバ](/configuration/dns/server/)ごとに戦略設定を追加
* アウトバウンドオプションにバインドアドレスを追加

##### 2022/08/21

* [Torアウトバウンド](/configuration/outbound/tor/)を追加
* [SSHアウトバウンド](/configuration/outbound/ssh/)を追加

##### 2022/08/20

* socksaddrのFQDNに含まれるIPアドレスの取り出しを試行
* Android 12でのパッケージの読み取りを修正
* 一部のAndroidデバイスでのルーティングを修正
* Linuxのプロセス検索を改善
* SOCKS5のユーザ名/パスワード認証リクエストの書き込みを修正
* 宛先がプライベートアドレスの場合は接続のインターフェイスへのバインドを省略
* [Trojan接続のフォールバック](/configuration/inbound/trojan#fallback)を追加

##### 2022/08/19

* Hysteriaの[インバウンド](/configuration/inbound/hysteria/)と[アウトバウンド](/configuration/outbound/hysteria/)を追加
* [ACME TLS証明書発行機能](/configuration/shared/tls/)を追加
* 標準入力からの設定の読み込みを許可（-c stdin）
* gVisorを20220815.0に更新

##### 2022/08/18

* lwIPスタックでのプロセス検索を修正
* Shadowsocksサーバのクラッシュを修正
* DarwinでのTUNのクラッシュを修正
* ファイルへのログの書き込みを修正

##### 2022/08/17

* 非同期DNSトランスポートを改善

##### 2022/08/16

* ルーティングルールとDNSルールにip_version項目を追加
* [WireGuard](/configuration/outbound/wireguard/)アウトバウンドを追加

##### 2022/08/15

* [TUN](/configuration/inbound/tun/)のルーティングでUID、Androidユーザ、パッケージのルールに対応

##### 2022/08/13

* DNSの同時書き込みを修正

##### 2022/08/12

* パフォーマンスを向上
* [SOCKS](/configuration/outbound/socks/)アウトバウンドにUoTオプションを追加

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/)アウトバウンドにUoTオプションを追加し、すべてのインバウンドでUoTに対応

##### 2022/08/10

* 全機能を備えた[Naive](/configuration/inbound/naive/)インバウンドを追加
* デフォルトDNSサーバのオプションを修正 [#9]（iKirby）

##### 2022/08/09

これより前の変更履歴はありません。

[#9]: https://github.com/SagerNet/sing-box/pull/9
