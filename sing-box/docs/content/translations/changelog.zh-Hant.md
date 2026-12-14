---
title: 更新日誌
---

#### 1.15.0-beta.1

* 新增 IKEv2 用戶端與伺服器支援 **1**
* 改進 MASQUE 用戶端的互通性 **2**
* 修正與改進

**1**:

新增的 [IKEv2 用戶端](/configuration/endpoint/ikev2-client/)與 [IKEv2 伺服器](/configuration/endpoint/ikev2-server/)端點提供 IKEv2/IPsec VPN 支援。新增的 [IKEv2 DNS 伺服器](/configuration/dns/server/ikev2/)使用 VPN 伺服器提供的 DNS 設定。

**2**:

[MASQUE 用戶端](/configuration/endpoint/masque-client/) 現支援靜態通道位址和新的協定選項，可相容更多伺服器。

#### 1.15.0-alpha.18

* Tailscale 端點現已支援重新驗證 **1**
* 修正與改進

**1**:

現在可以透過圖形介面用戶端、Dashboard 或 `sing-box api tailscale reauthenticate` 重新驗證 [Tailscale](/configuration/endpoint/tailscale/) 端點，不需要先登出。

#### 1.14.9

* iOS/tvOS 的 App Store 版本不再允許使用 `tun.loopback_address`
* 修正與改進

#### 1.15.0-alpha.17

* 將 tailscale 更新至 v1.106.3
* 修正與改進

#### 1.14.8

* 修正與改進

#### 1.15.0-alpha.16

* 修正與改進

#### 1.14.7

* 修正與改進

#### 1.15.0-alpha.15

* 修正與改進

#### 1.14.6

* 修正與改進

#### 1.15.0-alpha.14

* 停止支援 go1.25 **1**
* 修正 Linux 桌面用戶端套件與 CLI 套件衝突的問題 **2**
* 將 quic-go 更新至 v0.66.0
* 將 tailscale 更新至 v1.106.1
* 修正與改進

**1**:

由於維護不易，編譯 sing-box 1.15.0 至少需要 Go 1.26.11。

**2**:

Linux [桌面用戶端](/clients/desktop/)（`SFL`）的套件已從 `sing-box` 更名為 `sfl`，且不再安裝 `/usr/bin/sing-box`。現有 SFL 使用者在安裝新套件前需要先解除安裝舊的 `sing-box` 套件，此操作只需執行一次（`/var/lib/sing-box-daemon` 中的常駐程式資料會保留）。

#### 1.14.5

* 將 NaiveProxy 更新至 154.0.8037.49-2
* 修正 Linux 桌面用戶端套件與 CLI 套件衝突的問題 **1**
* 修正與改進

**1**:

Linux [桌面用戶端](/clients/desktop/)（`SFL`）的套件已從 `sing-box` 更名為 `sfl`，且不再安裝 `/usr/bin/sing-box`。現有 SFL 使用者在安裝新套件前需要先解除安裝舊的 `sing-box` 套件，此操作只需執行一次（`/var/lib/sing-box-daemon` 中的常駐程式資料會保留）。

#### 1.15.0-alpha.13

* 修正與改進

#### 1.14.4

* 修正與改進

#### 1.15.0-alpha.12

* 修正與改進

#### 1.15.0-alpha.11

* 修正與改進

#### 1.14.3

* 修正與改進

#### 1.15.0-alpha.10

* 修正與改進

#### 1.15.0-alpha.9

* 將 NaiveProxy 更新至 154.0.8037.49-2
* 修正與改進

#### 1.15.0-alpha.8

* 新增 `dns_server_address` 和 `dns_search_domain` 規則項 **1**
* 修正與改進

**1**:

比對 DNS 伺服器從系統、DHCP 或 VPN 取得的伺服器位址和搜尋網域。

參閱[路由規則](/configuration/route/rule/#dns_server_address)與 [DNS 規則](/configuration/dns/rule/#dns_server_address)。

#### 1.14.2

* 修正與改進

#### 1.15.0-alpha.7

* 新增 MASQUE 用戶端與伺服器支援 **1**
* HTTP 代理新增 HTTP/2、HTTP/3 和 UDP 支援 **2**
* TLS 新增完整憑證固定功能 **3**
* 修正與改進

**1**:

新增的 [MASQUE 用戶端](/configuration/endpoint/masque-client/)與 [MASQUE 伺服器](/configuration/endpoint/masque-server/)端點透過 HTTP 提供 IP 代理（CONNECT-IP），支援 HTTP/1.1、HTTP/2、HTTP/3、位址指派和路由通告。兩者均可使用內建網路協定堆疊或系統 TUN 介面。

**2**:

重新實作了 HTTP 代理，HTTP 入站和出站現支援 HTTP/2、HTTP/3，以及透過 CONNECT-UDP 代理 UDP 流量。

HTTP 出站預設使用 HTTP/2，可自動回退到 HTTP/1.1。使用 `path` 或 `Host` 請求標頭的設定仍使用 HTTP/1.1。可透過 `version` 選項啟用 HTTP/3。

「MASQUE VPN」通常指 CONNECT-IP。將 CONNECT 與 CONNECT-UDP 結合使用只是對 HTTP 代理的增強。IETF 將 CONNECT-UDP 和 CONNECT-IP 統稱為 [MASQUE](https://datatracker.ietf.org/wg/masque/about/)，傳統的 TCP 代理方法 CONNECT 本身並不屬於 MASQUE 協定。

參閱 [HTTP 入站](/configuration/inbound/http/)與 [HTTP 出站](/configuration/outbound/http/)。

**3**:

新增的 TLS 選項 `certificate_sha256` 和 `client_certificate_sha256` 可固定整個憑證的 SHA-256 雜湊值，作為現有公開金鑰固定選項的補充。

參閱 [TLS](/configuration/shared/tls/)。

#### 1.15.0-alpha.6

* 修正與改進

#### 1.15.0-alpha.5

* 新增 Tailcat 支援 **1**
* 修正與改進

**1**:

[Tailcat](https://github.com/tailscale/tailcat) 僅保留了 Tailscale 的資料平面，去掉了控制平面。它透過 DERP 建立點對點 WireGuard 通道，支援 NAT 穿透。

參閱 [Tailcat 入站](/configuration/inbound/tailcat/)與 [Tailcat 出站](/configuration/outbound/tailcat/)。

DERP 服務可透過新增的 `verify_client_inbound` 和 `verify_client_key` 選項驗證 Tailcat 用戶端，參閱 [DERP 服務](/configuration/service/derp/#verify_client_inbound)。

#### 1.15.0-alpha.4

* 修正與改進

#### 1.14.1

* 修正與改進

#### 1.15.0-alpha.3

* 採用新的 TCP/IP 協定堆疊，大幅提升 TUN 效能 **1**
* 修正與改進

**1**:

自 1.15.0 起，sing-tun 使用自有的 TCP/IP 協定堆疊，峰值效能、能源效率和記憶體用量均大幅優於以往所有實作。移除 `stack` 選項即可使用。

`stack` 選項已棄用，將在 sing-box 1.17.0 中移除。參閱[遷移指南](/migration/#遷移-tun-堆疊-遷移-tun-stack)。

#### 1.15.0-alpha.1

* 在 Android 上完整實作 `auto_redirect` **1**
* 新增端點選項 `on_demand` **2**
* 為快取檔案新增寫入緩衝功能 **3**
* 修正與改進

**1**:

在 Android 上，透過圖形介面用戶端的 root 服務或 root shell 即可完整使用 `auto_redirect`。

參閱 [TUN](/configuration/inbound/tun/#auto_redirect)。

**2**:

允許在必要時中斷端點連線。

參閱 [WireGuard](/configuration/endpoint/wireguard/#on_demand)、[Tailscale](/configuration/endpoint/tailscale/#on_demand)、[OpenVPN 用戶端](/configuration/endpoint/openvpn-client/#on_demand)與 [OpenConnect](/configuration/endpoint/openconnect/#on_demand)。

**3**:

參閱[快取檔案](/configuration/experimental/cache-file/#buffer_size)。

#### 1.14.0

自 1.13 以來的重要變更

* iOS 和 tvOS 用戶端重新上架 [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* 新增 OpenVPN 用戶端與伺服器支援 **2**
* 新增 OpenConnect 用戶端支援 **3**
* 新增 Snell 協定支援 **4**
* 新增三層轉送支援和 bridge 出站 **5**
* 新增網路命名空間支援 **6**
* 推出 sing-box API 服務、Dashboard 和遠端控制功能 **7**
* 新增 `api` 指令 **8**
* 新增 USB/IP 服務 **9**
* 新增 Hysteria Realm 服務和 Hysteria2 NAT 穿透支援 **10**
* Hysteria2 新增 Chrome QUIC 指紋模擬、BBR 設定檔、連接埠跳躍間隔隨機化和 gecko 混淆 **11**
* 新增 `evaluate` DNS 規則動作、回應比對欄位和 DNS 回應平行評估功能 **12**
* `ip_version` 和 `query_type` 現在也對內部 DNS 查詢生效 **13**
* 修正規則集比對語意未定義的問題 **14**
* 新增樂觀 DNS 快取 **15**
* 新增 DNS 查詢逾時選項 **16**
* 新增 mDNS DNS 伺服器和 `preferred_by` DNS 規則項 **17**
* 新增 `source_mac_address` 和 `source_hostname` 規則項 **18**
* 允許自訂 TUN DNS 模式，預設劫持介面 DNS **19**
* 新增 UDP NAT 選項 **20**
* 預先比對現支援 `sniff` **21**
* 統一 HTTP 用戶端 **22**
* 統一 HTTP/2 和 QUIC 參數 **23**
* 將 ACME 支援重構為憑證提供者系統 **24**
* 新增 Cloudflare Origin CA 和 Tailscale 憑證提供者 **25**
* 新增 TLS 偽裝功能 **26**
* 新增 Windows 和 Apple TLS 引擎以及 Apple HTTP 引擎 **27**
* 新增 Tailscale SSH 伺服器和 Taildrop 支援 **28**
* 新增 JSON Schema 支援 **29**
* 規則集現支援多個標籤和 `initial_path` **30**
* 路由規則、DNS 規則和無頭規則新增 `package_name_regex` 規則項
* 新增 `query_client_subnet` 和 `query_dnssec` DNS 規則項以及 `remove_client_subnet` DNS 規則動作選項
* SSH 出站新增加密演算法、MAC 與金鑰交換演算法選項
* 新增 cloudflared 入站
* TUN 新增 `include_mac_address` 和 `exclude_mac_address` 選項
* TLS 新增 `handshake_timeout` 選項
* Tailscale 新增 `listen_port` 和 `accept_search_domain` 選項
* 格式化時保留註解
* 按約定移除[已棄用的功能](/deprecated/)
* 推出適用於 Windows 和 Linux 的 [sing-box for Desktop](/clients/desktop/) **31**
* 新增 iOS 越獄版本 **32**
* Apple、Android 和桌面用戶端新增 JSON 編輯器自動補齊、功耗報告和報告匯出加密功能，並改進了更新程式
* 為 Linux 套件和 Docker 新增 beta、testing 和 oldstable 發布管道 **33**
* 停止支援 go1.24 **34**
* 將 quic-go 更新至 v0.61.0
* 將 gVisor 更新至 20260727.0
* 將 Tailscale 更新至 v1.102.1
* 將 uTLS 更新至 v1.8.7
* 將 NaiveProxy 更新至 v150.0.7871.63-2

**1**:

Apple 平台用戶端已遷移至新的 Apple 開發者帳號，iOS 和 tvOS 用戶端以 sing-box MT 的名稱重新上架 App Store。舊版 App Store 用戶端（sing-box VT）的使用者需要安裝新 App。

受授權限制，SFM 不再透過 macOS App Store 提供，請改用[獨立版](/clients/apple/#下載macos-獨立版本)。獨立版不會繼承舊 App 的設定檔與設定，參閱[遷移指南](/migration/#遷移-macos-獨立版用戶端資料)。

**2**:

新增的 [OpenVPN 用戶端](/configuration/endpoint/openvpn-client/)與 [OpenVPN 伺服器](/configuration/endpoint/openvpn-server/)端點相容標準 OpenVPN 用戶端與伺服器，支援靜態金鑰模式、舊版加密和摘要演算法、與 OpenVPN 相容的憑證檢查，以及通道尋址、MSS 計算、重放視窗、計時器和 TLS 重新交涉等選項。新增的 [OpenVPN DNS 伺服器](/configuration/dns/server/openvpn/)使用 OpenVPN 伺服器推送的 DNS 選項。可透過 sing-box 圖形介面用戶端與 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 進行互動式用戶端驗證。

**3**:

新增的 [OpenConnect 用戶端](/configuration/endpoint/openconnect/)端點支援 Cisco AnyConnect、GlobalProtect、Fortinet、F5、Pulse Connect Secure 和 Juniper Network Connect VPN 伺服器，支援 AnyConnect 單點登入（SSO）、沿用現有驗證工作階段、OIDC Bearer 驗證、AnyConnect 壓縮，以及透過 [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) 執行 Fortinet 主機檢查。新增的 [OpenConnect DNS 伺服器](/configuration/dns/server/openconnect/)使用伺服器推送的分割 DNS 解析器。可透過 sing-box 圖形介面用戶端與 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 進行互動式驗證。

**4**:

Surge 認為不公開原始碼並限制傳播可以保持 [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) 的隱蔽性，但到了 2026 年，這已不可能。考慮到 Snell 仍具備其他隨機流量協定所沒有的優勢，例如保留完整 TCP 語意的多工和多樣的流量特徵，我們選擇[用 Go 實作 Snell](https://github.com/SagerNet/sing-snell)，以免重複開發。除 v5 的 QUIC 代理外，所有功能均已實作，行為盡可能與官方實作一致，效能至少與之持平。

參閱 [Snell 入站](/configuration/inbound/snell/)與 [Snell 出站](/configuration/outbound/snell/)。

**5**:

在 sing-box 1.13.0 引入的 ICMP 代理支援基礎上，來自三層入站（TUN、WireGuard 和 Tailscale）的 TCP 和 UDP 流量現在可以直接在三層轉送到 WireGuard 和 Tailscale 端點，不需要從三層轉換到四層。

新增的 [`bridge`](/configuration/outbound/bridge/) 出站相當於三層的 `direct`，可將來自 TUN 或其他三層端點的三層流量（TCP、UDP 和 ICMP）直接從網路介面轉送出去。此功能需要特權，支援 Linux、macOS、Windows（透過 WinDivert）、已取得 root 權限的 Android 和已越獄的 iOS，也可與 [`preferred_by`](/configuration/route/rule/#preferred_by) 路由規則項配合使用。

參閱[預先比對](/configuration/shared/pre-match/)。

**6**:

新增的 [`network_namespaces`](/configuration/network-namespace/) 選項為入站和出站定義 Linux 網路命名空間。可透過 TUN 新增的 [`netns`](/configuration/inbound/tun/#netns) 欄位以及[監聽](/configuration/shared/listen/#netns)與[撥號](/configuration/shared/dial/#netns)中現有的 `netns` 欄位按標籤引用。

[`unshare`](/configuration/network-namespace/unshare/) 類型可在啟動時建立命名空間，不需要 root 權限。以一般使用者身分執行的 sing-box 可在命名空間中提供 TUN（包括 `auto_route` 和 `auto_redirect`），可透過 `nsenter` 進入該命名空間。

**7**:

新增的 [sing-box API 服務](/configuration/service/api/)是一個 gRPC 伺服器，可用於觀察和控制正在執行的 sing-box 執行個體。它提供與圖形介面用戶端在本機使用的相同介面，包括服務狀態、日誌、出站群組（選擇和 URL 測試）、Clash 模式、連線追蹤，以及網路品質測試、STUN 測試和 Tailscale 操作等工具。透過 [`dashboard`](/configuration/service/api/#dashboard) 選項，還可以下載、更新 [sing-box-dashboard](/configuration/service/api/#dashboard)，並直接透過該服務的監聽連接埠提供存取。

圖形介面用戶端可以控制執行 API 服務的遠端 sing-box 執行個體。[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 是為 API 服務新開發的 Web 用戶端，使用體驗與圖形介面用戶端基本一致。公開執行個體位於 <http://sing-box-dashboard.sagernet.org> （快速連結為 dash.sing-box.app）。

**8**:

新增的 `sing-box api` 指令是 [API 服務](/configuration/service/api/)的命令列用戶端，提供與圖形介面用戶端與 Dashboard 相同的操作。

**9**:

新增的 [USB/IP 伺服器](/configuration/service/usbip-server/)與 [USB/IP 用戶端](/configuration/service/usbip-client/)服務透過 [USB/IP](https://usbip.sourceforge.net/) 協定匯出和匯入 USB 裝置。它們基於 [sing-usbip](https://github.com/SagerNet/sing-usbip) 建置，在保持與標準 USB/IP 互通性的同時支援熱插拔。要匯出設定中指定的本機裝置（`provider: default`），需在 Linux、Windows 或 macOS 上以提升的權限執行 CLI（macOS 還需使用啟用 CGO 的建置並關閉系統完整性保護）。使用 `provider: dynamic` 時，裝置由圖形介面用戶端或 [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 在執行時透過 API 服務提供。

**10**:

新增的 [Hysteria Realm 服務](/configuration/service/hysteria-realm/)為 Hysteria2 NAT 穿透提供會合服務。位於 NAT 後的 Hysteria2 伺服器透過新增的入站欄位 [`realm`](/configuration/inbound/hysteria2/#realm) 向 Realm 註冊，用戶端透過新增的出站欄位 [`realm`](/configuration/outbound/hysteria2/#realm) 經由 Realm 連線至伺服器。[`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) 將 Realm 連線限制為單一 IP 版本，[`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) 透過 UPnP 或 NAT-PMP 在本機閘道器上維持 UDP 連接埠映射。

**11**:

Hysteria2 用戶端連線預設模擬 Chrome 的 QUIC 交握，使流量更難透過交握指紋辨識。由於 Chrome 不聲明支援 Ed25519，使用 Ed25519 憑證的伺服器將無法完成交握，參閱 [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)。

此外還新增了 [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) 和 [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max)，並在 `salamander` 之外新增 QUIC 流量混淆類型 `gecko`，可設定 [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) 和 [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)。

**12**:

回應比對欄位（[`response_rcode`](/configuration/dns/rule/#response_rcode)、[`response_answer`](/configuration/dns/rule/#response_answer)、[`response_ns`](/configuration/dns/rule/#response_ns) 和 [`response_extra`](/configuration/dns/rule/#response_extra)）用於比對已評估的 DNS 回應。透過新增的 [`match_response`](/configuration/dns/rule/#match_response) 欄位啟用這些欄位，回應由此前的 [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS 規則動作提供。也可透過 [`respond`](/configuration/dns/rule_action/#respond) 動作直接傳回已評估的回應。

`evaluate` 可為每個回應指派一個 `tag`，使多個已評估的回應同時存在，並可透過帶標籤的 `match_response` 規則選用。新增的 [`race`](/configuration/dns/rule_action/#race) 欄位允許依賴回應的規則平行競爭，最先比對的規則生效，其餘查詢隨即取消。`speculative` 選項允許在競態規則尚未判定時提前發起 `evaluate` 和 `route` 查詢。

因此，DNS 規則中的舊版位址過濾欄位（未設定 `match_response` 時使用的 `ip_cidr` 和 `ip_is_private`）、舊版 DNS 規則動作選項 `strategy` 和舊版 DNS 規則項 `rule_set_ip_cidr_accept_empty` 均已棄用，將在 sing-box 1.16.0 中移除。參閱[遷移指南](/migration/#遷移位址篩選欄位到回應比對)。

**13**:

DNS 規則中的 `ip_version` 和 `query_type`，以及所引用規則集中的 `query_type`，現對每次 DNS 規則評估都生效，包括未指定 DNS 伺服器的內部網域解析所觸發的比對（例如未設定 `server` 的 `resolve` 路由規則動作）。同一份 DNS 設定中不再允許將這些欄位與第 **12** 項中棄用的舊版 DNS 欄位混用，否則將拒絕啟動。參閱[遷移指南](/migration/#dns-規則中的-ip_version-和-query_type-行為變更)。

**14**:

我們一直將規則集的比對方式描述為合併比對，即把規則集中各條規則的欄位視為已合併到引用它的規則中。然而，只有當規則集僅包含一條未設定 `invert` 的 `default` 規則時，這種描述才符合直覺。現在僅在這種情況下使用合併比對。其他被引用的規則集均作為 `other field` 比對，只要其中任一條規則單獨比對成功，整個規則集就會符合。此次修正涉及的舊行為實際上沒有明確定義，既違反直覺又難以理解，因此我們不認為這是破壞性變更，除非設定本來就能用，作者自己卻不知道為什麼。

**15**:

樂觀 DNS 快取會立即傳回已過期的快取回應，同時在背景更新快取，從而降低重複查詢的尾端延遲。可透過 DNS 選項 [`optimistic`](/configuration/dns/#optimistic) 啟用，並透過新增的快取檔案選項 [`store_dns`](/configuration/experimental/cache-file/#store_dns) 在重新啟動後保留快取。DNS 規則動作和 `resolve` 路由規則動作還提供了可針對單次查詢設定的 [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) 欄位。

因此，DNS 選項 `independent_cache` 和快取檔案選項 `store_rdrc`（由 `store_dns` 取代）已棄用，均將在 sing-box 1.16.0 中移除。參閱[遷移指南](/migration/#遷移獨立-dns-快取-遷移-independent-dns-cache)。

**16**:

新增 [`dns.timeout`](/configuration/dns/#timeout)，可透過 [DNS 規則動作](/configuration/dns/rule_action/#timeout)與 [`resolve` 路由規則動作](/configuration/route/rule_action/#timeout)針對單次查詢覆蓋該值。此外，[`domain_resolver`](/configuration/shared/dial/#domain_resolver) 新增 `timeout` 欄位。

**17**:

新增的 [mDNS DNS 伺服器](/configuration/dns/server/mdns/)透過多播在區域網路上傳送查詢。預設的[本機 DNS 伺服器](/configuration/dns/server/local/)現在也可解析 `*.local.` 和 IPv4/IPv6 鏈路本機位址的反向解析區域。新增的 [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) 選項可利用[鄰居解析器](/configuration/shared/neighbor/)回答單標籤主機名稱查詢。

新增的 [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS 規則項用於比對所列 DNS 伺服器優先解析的網域。支援的伺服器類型有 `hosts`、`local`、`mdns`、`tailscale`、`openvpn`、`openconnect` 和 `resolved`。

**18**:

新增規則項，可透過[鄰居解析](/configuration/shared/neighbor/)按 MAC 位址和主機名稱比對區域網路裝置。支援 Linux、macOS，以及 Android 和 macOS 上的圖形介面用戶端。

參閱[路由規則](/configuration/route/rule/#source_mac_address)與 [DNS 規則](/configuration/dns/rule/#source_mac_address)。

**19**:

TUN 入站新增 [`dns_mode`](/configuration/inbound/tun/#dns_mode) 和 [`dns_address`](/configuration/inbound/tun/#dns_address)。預設的 `hijack` 模式現在會設定平台原生的介面 DNS（Linux 上使用 `systemd-resolved`，Windows 和 Apple 平台上按介面設定 DNS），並在平台層面劫持 DNS。Linux 上使用 `iproute2` 規則，啟用 `auto_redirect` 時使用 nftables DNAT。Windows 上啟用 `strict_route` 時使用 WFP 過濾器。

**20**:

新增的 [UDP NAT](/configuration/shared/udp-nat/) 欄位 [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)、[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) 和 [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) 可為 TUN 和 TProxy 入站以及 WireGuard 端點設定 NAT 映射和過濾行為，以及 UDP NAT 工作階段數上限。

**21**:

UDP 連線的預先比對現支援 `sniff` 動作。

參閱[預先比對](/configuration/shared/pre-match/#sniff)。

**22**:

新增的頂層選項 [`http_clients`](/configuration/shared/http-client/) 可定義可重複使用的 HTTP 用戶端，包括引擎、版本、撥號器、TLS、HTTP/2 和 QUIC 參數。發起出站 HTTP 請求的元件（遠端規則集、ACME 和 Cloudflare Origin CA 憑證提供者，以及 DERP 的 `verify_client_url`）現可使用內嵌 HTTP 用戶端物件或 `http_clients` 條目的標籤，取代原先各元件內嵌的撥號和 TLS 欄位。

[`route.default_http_client`](/configuration/route/#default_http_client) 用於選擇遠端規則集的預設用戶端。舊版回退行為（`http_clients` 完全為空時使用預設出站）已棄用，將與遠端規則集的舊版 `download_detour` 選項一同在 sing-box 1.16.0 中移除。

**23**:

基於 QUIC 的出站（[Hysteria](/configuration/outbound/hysteria/)、[Hysteria2](/configuration/outbound/hysteria2/)、[TUIC](/configuration/outbound/tuic/)）和使用 HTTP/2 或 HTTP/3 的 HTTP 用戶端現在共用 [HTTP/2](/configuration/shared/http2/) 和 [QUIC](/configuration/shared/quic/) 參數。

因此，Hysteria v1 的調優欄位 `recv_window_conn`、`recv_window`、`recv_window_client`、`max_conn_client` 和 `disable_mtu_discovery` 已棄用，將在 sing-box 1.16.0 中移除。

**24**:

TLS 中內嵌的 ACME 選項已棄用，由[憑證提供者](/configuration/shared/certificate-provider/)系統取代，可透過新增的 TLS 欄位 [`certificate_provider`](/configuration/shared/tls/#certificate_provider) 引用。[ACME](/configuration/shared/certificate-provider/acme/) 提供者新增 `account_key`、`key_type`、`profile`（包括 IP 位址憑證）和 `http_client` 選項，[DNS-01 驗證](/configuration/shared/dns01_challenge/)提供者新增 `ttl`、`propagation_delay`、`propagation_timeout`、`resolvers` 和 `override_domain` 選項。參閱[遷移指南](/migration/#遷移內嵌-acme-到憑證提供者)。

**25**:

參閱 [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) 和 [Tailscale](/configuration/shared/certificate-provider/tailscale/)。

**26**:

出站 TLS 新增 [`spoof`](/configuration/shared/tls/#spoof) 和 [`spoof_method`](/configuration/shared/tls/#spoof_method) 欄位，路由規則動作新增 [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) 和 [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) 欄位。啟用後，會在真實交握之前傳送一條攜帶允許清單內 SNI 的偽造 ClientHello，以誤導按 SNI 過濾流量的中間裝置。在 Linux 和 macOS 上需要 `CAP_NET_RAW` + `CAP_NET_ADMIN` 或 root 權限，在 Windows 上需要管理員權限（不支援 ARM64）。

**27**:

出站 TLS 的 [`engine`](/configuration/shared/tls/#engine) 新增 `windows` 選項值，可在 Windows 內部版本 17763 或更高版本上透過 SSPI 使用 Schannel 進行 TLS 交握。

出站 TLS 的 `engine` 新增 `apple` 選項值，可透過 `Network.framework` 進行 TLS 交握。[HTTP 用戶端的 `engine`](/configuration/shared/http-client/#engine) 新增 `apple` 選項值，可透過 `NSURLSession` 傳送 HTTP 請求。

**28**:

新增的 [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) 欄位可在 tailnet 的 22 連接埠執行 Tailscale SSH 伺服器，存取權限由 Tailscale 管理控制台中的 SSH ACL 控制。

[Tailscale](/configuration/endpoint/tailscale/) 端點現在也支援 [Taildrop](https://tailscale.com/kb/1106/taildrop)。接收的檔案儲存在 [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) 設定的目錄中。可透過圖形介面用戶端、Dashboard 或 `sing-box api` 指令傳送和管理檔案。

**29**:

sing-box 現為設定檔提供 [JSON Schema](/configuration/schema/)，支援在相容的編輯器中自動補齊並驗證設定。可透過新增的頂層欄位 `$schema` 選擇隨文件發布的 Schema，也可透過新增的 `sing-box schema` 指令產生與目前二進位檔案及其建置標記一致的 Schema。

**30**:

規則集的 [`tag`](/configuration/rule-set/#tag) 欄位現接受標籤清單，可一次性定義多個共用其他選項的規則集。`path` 或 `url` 中的 `{tag}` 佔位符會替換為對應的標籤。新增的 [`initial_path`](/configuration/rule-set/#initial_path) 選項可為遠端規則集提供初始內容。

**31**:

全新的 [sing-box for Desktop](/clients/desktop/) 用戶端提供與其他標準 sing-box 圖形介面用戶端一致的體驗，支援 Windows 10 及以上版本（x64 / x86 / arm64）和 Linux（x64 / arm64 / armv7l），透過 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 發布。

**32**:

iOS 版 [sing-box for Apple](/clients/apple/) 用戶端新增越獄版本，適用於採用 rootless 越獄的 iOS 15.0 及以上版本，透過 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 以 `.deb` 套件（`SFI-iphoneos-arm64.deb`）形式發布。相較於 App Store 和 TestFlight 版本，越獄版可在裝置上執行 [Tailscale SSH 伺服器](/configuration/endpoint/tailscale/#ssh_server)，並在路由和 DNS 規則中支援[處理程序比對](/configuration/route/rule/#process_name)。

**33**:

Linux 套件和 Docker 映像檔現透過四個管道發布，分別為 `sing-box` / `latest`（穩定版）、`sing-box-beta` / `latest-beta`（穩定分支預發行版）、`sing-box-testing` / `latest-testing`（測試分支）和 `sing-box-oldstable` / `latest-oldstable`（上一穩定分支）。

**34**:

由於維護不易，編譯 sing-box 1.14.0 至少需要 Go 1.25。

#### 1.14.0-rc.5

* 修正與改進

#### 1.13.21

* 修正與改進

#### 1.14.0-rc.4

* 修正與改進

#### 1.13.20

* 修正與改進

#### 1.14.0-rc.2

* 將 Apple 平台用戶端遷移至新的 Apple 開發者帳號 **1**
* 修正與改進

**1**:

macOS 獨立版用戶端不會繼承設定檔與設定，參閱[遷移指南](/migration/#遷移-macos-獨立版用戶端資料)。

#### 1.14.0-rc.1

* 修正與改進

#### 1.13.19

* 修正與改進

#### 1.14.0-beta.16

* 修正與改進

#### 1.14.0-beta.15

* 新增 `api` 指令 **1**
* 新增 Taildrop 支援 **2**
* Tailscale 端點新增 `listen_port` 選項
* 修正與改進

**1**:

新增的 `sing-box api` 指令是 [API 服務](/configuration/service/api/)的命令列用戶端，提供與圖形介面用戶端與 Dashboard 相同的操作。

**2**:

[Tailscale](/configuration/endpoint/tailscale/) 端點現已支援 Tailscale 的檔案共享功能 [Taildrop](https://tailscale.com/kb/1106/taildrop)。接收的檔案儲存在新增選項 [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) 設定的目錄中（預設為 `Taildrop`）。可透過圖形介面用戶端、Dashboard 或新增的 `sing-box api` 指令傳送和管理檔案。

#### 1.14.0-beta.14

* 修正與改進

#### 1.13.18

* 將 naiveproxy 更新至 v150.0.7871.63-1
* 修正與改進

#### 1.14.0-beta.10

* 修正與改進

#### 1.14.0-beta.7

* Hysteria2 新增 Chrome QUIC 指紋模擬功能 **1**
* 將 quic-go 更新至 v0.61.0
* 將 tailscale 更新至 v1.102.1
* 將 gvisor 更新至 20260727.0
* 修正與改進

**1**:

Hysteria2 用戶端連線預設模擬 Chrome 的 QUIC 交握，使流量更難透過交握指紋辨識。由於 Chrome 不聲明支援 Ed25519，使用 Ed25519 憑證的伺服器將無法完成交握，參閱 [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)。

#### 1.14.0-beta.5

* 預設移除 AnyTLS 請求中的用戶端中繼資料 **1**
* 將 naiveproxy 更新至 v150.0.7871.63-1
* 修正與改進

**1**:

我們發現 AnyTLS 用戶端實作會上傳一些中繼資料，而**開放原始碼伺服器並未使用這些資料**。有報告稱部分供應商利用這些資料建立使用者輪廓，並據此差別對待使用者。我們現在預設將此欄位留空，並允許自訂，參閱 [AnyTLS 用戶端中繼資料](/manual/misc/anytls-client-metadata/)。

#### 1.13.16

* 預設移除 AnyTLS 請求中的用戶端中繼資料 **1**
* 修正與改進

**1**:

我們發現 AnyTLS 用戶端實作會上傳一些中繼資料，而**開放原始碼伺服器並未使用這些資料**。有報告稱部分供應商利用這些資料建立使用者輪廓，並據此差別對待使用者。我們現在預設將此欄位留空，並允許自訂，參閱 [AnyTLS 用戶端中繼資料](/manual/misc/anytls-client-metadata/)。

#### 1.14.0-beta.4

* 修正與改進

#### 1.13.15

* 修正與改進

#### 1.14.0-beta.2

* 新增 [JSON Schema](/configuration/schema/) 支援 **1**
* 修正與改進

**1**:

sing-box 現為設定檔提供 JSON Schema，支援在相容的編輯器中自動補齊並驗證設定。可透過新增的頂層欄位 `$schema` 選擇隨文件發布的 Schema，也可透過新增的 `sing-box schema` 指令產生與目前二進位檔案及其建置標記一致的 Schema。

我們還改進了 macOS、Android、Windows 和 Linux 圖形介面用戶端的 JSON 編輯體驗，並新增依據 Schema 自動補齊的功能。

#### 1.14.0-beta.1

* 修正規則集比對語意未定義的問題 **1**
* 新增 DNS 回應平行評估支援 **2**
* 修正與改進

**1**:

我們一直將規則集的比對方式描述為合併比對，即把規則集中各條規則的欄位視為已合併到引用它的規則中。然而，只有當規則集僅包含一條未設定 `invert` 的 `default` 規則時，這種描述才符合直覺。現在僅在這種情況下使用合併比對。其他被引用的規則集均作為 `other field` 比對，只要其中任一條規則單獨比對成功，整個規則集就會符合。此次修正涉及的舊行為實際上沒有明確定義，既違反直覺又難以理解，因此我們不認為這是破壞性變更，除非設定本來就能用，作者自己卻不知道為什麼。

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) 動作現可為每個回應指派一個 `tag`，使多個已評估的回應同時存在，並可透過帶標籤的 [`match_response`](/configuration/dns/rule/#match_response) 規則選用。新增的 [`race`](/configuration/dns/rule_action/#race) 欄位允許依賴回應的規則平行競爭，最先比對的規則生效，其餘查詢隨即取消。新增的 `speculative` 選項允許在競態規則尚未判定時提前發起 `evaluate` 和 `route` 查詢，從而降低延遲，但部分查詢結果可能不會被使用。

#### 1.14.0-alpha.50

* 改進 OpenVPN 互通性 **1**
* 改進 OpenConnect 互通性 **2**
* 新增 Fortinet 主機檢查支援 **3**
* 修正與改進

**1**:

OpenVPN 用戶端與伺服器現已支援靜態金鑰模式、更多舊版加密和摘要演算法，以及與 OpenVPN 相容的憑證用途、金鑰用途、延伸金鑰用途和憑證設定檔檢查，可與更多現有部署互通。此外還支援更多 OpenVPN 選項，用於通道尋址、MSS 計算、重放視窗、計時器和 TLS 重新交涉。新增的 [OpenVPN DNS 伺服器](/configuration/dns/server/openvpn/)既可使用 OpenVPN 伺服器推送的新版 DNS 選項，也可使用舊版選項，sing-box 伺服器也可推送這兩種選項。

**2**:

OpenConnect 用戶端現支援沿用現有驗證工作階段、OIDC Bearer 驗證、更多平台和 AnyConnect 行動裝置身分欄位、AnyConnect 壓縮，以及對 MTU、DPD 和重新連線時間、TCP 保活、TLS 信任和憑證固定的控制。新增的 [OpenConnect DNS 伺服器](/configuration/dns/server/openconnect/)可使用伺服器推送的分割 DNS 解析器，也可在啟用相應選項後使用推送的通用解析器。

**3**:

[OpenConnect 用戶端](/configuration/endpoint/openconnect/)端點現可透過新增的 [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) 選項提交 Fortinet 主機檢查結果。

#### 1.14.0-alpha.48

* AnyConnect 新增單點登入支援 **1**
* [桌面用戶端應用程式](/clients/desktop/)新增 Linux 支援 **2**
* 修正與改進

**1**:

[OpenConnect 用戶端](/configuration/endpoint/openconnect/)端點現已支援透過 sing-box 圖形介面用戶端對 Cisco AnyConnect 伺服器進行 SSO（單點登入）驗證。

**2**:

適用於 Linux（x64 / arm64 / armv7l）的 [sing-box for Desktop](/clients/desktop/) 用戶端現可從 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 下載。

#### 1.14.0-alpha.47

* 新增 OpenVPN 用戶端與伺服器支援 **1**
* 新增 OpenConnect 用戶端支援 **2**
* 修正與改進

**1**:

新增的 [OpenVPN 用戶端](/configuration/endpoint/openvpn-client/)與 [OpenVPN 伺服器](/configuration/endpoint/openvpn-server/)端點相容標準 OpenVPN 用戶端與伺服器。可透過 sing-box 圖形介面用戶端與 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 進行互動式用戶端驗證。

**2**:

新增的 [OpenConnect 用戶端](/configuration/endpoint/openconnect/)端點支援 Cisco AnyConnect、GlobalProtect、Fortinet、F5、Pulse Connect Secure 和 Juniper Network Connect VPN 伺服器。可透過 sing-box 圖形介面用戶端與 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 進行互動式驗證。

#### 1.14.0-alpha.46

* 規則集現支援多個標籤 **1**
* 新增 UDP NAT 選項 **2**
* 修正與改進

**1**:

規則集的 [`tag`](/configuration/rule-set/#tag) 欄位現接受標籤清單，可一次性定義多個共用其他選項的規則集。`path` 或 `url` 中的 `{tag}` 佔位符會替換為對應的標籤。

**2**:

新增的 [UDP NAT](/configuration/shared/udp-nat/) 欄位 [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)、[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) 和 [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) 可為 TUN 和 TProxy 入站以及 WireGuard 端點設定 NAT 映射和過濾行為，以及 UDP NAT 工作階段數上限。

#### 1.14.0-alpha.45

* 改進 Windows 用戶端應用程式 **1**
* 修正與改進

**1**:

[Windows 用戶端](/clients/desktop/)現內建更新程式，支援透過 Windows 原生共享功能分享 sing-box 設定檔和 JSON 檔案，並修正了 Tailscale SSH 終端。圖形介面用戶端中的 [Tailscale SSH 伺服器](/configuration/endpoint/tailscale/#ssh_server)現可為任意本機使用者開啟工作階段，命令列用戶端仍僅限於執行 sing-box 的使用者。此外，預設會拒絕使用與網路無關權限的設定，可啟用不安全模式允許此類設定。

#### 1.14.0-alpha.44

* 推出[全新的 Windows 用戶端應用程式](/clients/desktop/) **1**
* 修正與改進

**1**:

全新的 [Windows 用戶端](/clients/desktop/)提供與其他標準 sing-box 圖形介面用戶端一致的體驗，支援 Windows 10 及以上版本（x64 / x86 / arm64），安裝程式可從 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 下載（`SFW-<version>-<architecture>.exe`）。

#### 1.14.0-alpha.43

* 新增網路命名空間支援 **1**
* 修正與改進

**1**:

新增的 [`network_namespaces`](/configuration/network-namespace/) 選項為入站和出站定義 Linux 網路命名空間。可透過 TUN 新增的 [`netns`](/configuration/inbound/tun/#netns) 欄位以及[監聽](/configuration/shared/listen/#netns)與[撥號](/configuration/shared/dial/#netns)中現有的 `netns` 欄位按標籤引用。

[`unshare`](/configuration/network-namespace/unshare/) 類型可在啟動時建立命名空間，不需要 root 權限。以一般使用者身分執行的 sing-box 可在命名空間中提供 TUN（包括 `auto_route` 和 `auto_redirect`），可透過 `nsenter` 進入該命名空間。

#### 1.14.0-alpha.42

* 修正與改進

#### 1.14.0-alpha.41

* Windows 新增 bridge 支援 **1**
* bridge 新增 `preferred_by` 支援 **2**
* Hysteria2 Realm 新增 IP 版本限制 **3**
* Hysteria2 Realm 新增連接埠映射功能 **4**
* 修正與改進

**1**:

Windows 現支援 [`bridge`](/configuration/outbound/bridge/) 出站，透過 WinDivert 實作，需要管理員權限。

**2**:

[`bridge`](/configuration/outbound/bridge/) 出站現可與 [`preferred_by`](/configuration/route/rule/#preferred_by) 路由規則項配合使用。建議在 `route` 規則中使用 `preferred_by` 作為前置條件。它僅在[預先比對](/configuration/shared/pre-match/)階段比對，並會排除無法路由的本機位址。

**3**:

新增的入站和出站欄位 [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) 可將 Realm 連線（包括 STUN、打洞及由此建立的 QUIC 路徑）限制為單一 IP 版本。

**4**:

新增的入站和出站欄位 [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) 可透過 UPnP 或 NAT-PMP 在本機閘道器上維持 UDP 連接埠映射，從而提高在支援此功能的閘道器後打洞的可靠性。

#### 1.14.0-alpha.40

* 新增 bridge 出站 **1**
* 修正與改進

**1**:

新增的 `bridge` 出站相當於三層的 `direct`，可將來自 TUN 或其他三層端點的三層流量（TCP、UDP 和 ICMP）直接從網路介面轉送出去，不需要從三層轉換到四層。此功能需要特權，支援 Linux、macOS、已取得 root 權限的 Android 和已越獄的 iOS。

參閱 [Bridge](/configuration/outbound/bridge/)。

#### 1.14.0-alpha.39

* 新增三層轉送支援 **1**
* 修正與改進

**1**:

在 sing-box 1.13.0 引入的 ICMP 代理支援基礎上，來自三層入站（TUN、WireGuard 和 Tailscale）的 TCP 和 UDP 流量現在可以直接在三層轉送到 WireGuard 和 Tailscale 端點，不需要從三層轉換到四層。

參閱[預先比對](/configuration/shared/pre-match/)。

#### 1.14.0-alpha.38

* 新增 Snell 協定支援 **1**
* 修正與改進

**1**:

Surge 認為不公開原始碼並限制傳播可以保持 [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) 的隱蔽性，但到了 2026 年，這已不可能。考慮到 Snell 仍具備其他隨機流量協定所沒有的優勢，例如保留完整 TCP 語意的多工和多樣的流量特徵，我們選擇[用 Go 實作 Snell](https://github.com/SagerNet/sing-snell)，以免重複開發。除 v5 的 QUIC 代理外，所有功能均已實作，行為盡可能與官方實作一致，效能至少與之持平。

參閱 [Snell 入站](/configuration/inbound/snell/)與 [Snell 出站](/configuration/outbound/snell/)。

#### 1.13.14

* 修正與改進

#### 1.14.0-alpha.33

* 新增 iOS 越獄版本 **1**
* 修正與改進

**1**:

iOS 版 [sing-box for Apple](/clients/apple/) 用戶端新增越獄版本，適用於採用 rootless 越獄的 iOS 15.0 及以上版本，透過 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 以 `.deb` 套件（`SFI-iphoneos-arm64.deb`）形式發布。相較於 App Store 和 TestFlight 版本，越獄版可在裝置上執行 [Tailscale SSH 伺服器](/configuration/endpoint/tailscale/#ssh_server)，並在路由和 DNS 規則中支援[處理程序比對](/configuration/route/rule/#process_name)（`process_name`、`process_path`、`user` 等）。

#### 1.14.0-alpha.32

* API 服務新增 Dashboard 支援 **1**
* 新增 USB/IP 服務 **2**
* 修正與改進

**1**:

[sing-box API 服務](/configuration/service/api/)現可下載、更新 [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard)，並直接透過其監聽連接埠提供存取。可透過新增的 [`dashboard`](/configuration/service/api/#dashboard) 選項進行設定。

**2**:

新增的 [USB/IP 伺服器](/configuration/service/usbip-server/)與 [USB/IP 用戶端](/configuration/service/usbip-client/)服務透過 [USB/IP](https://usbip.sourceforge.net/) 協定匯出和匯入 USB 裝置。它們基於 [sing-usbip](https://github.com/SagerNet/sing-usbip) 建置，在保持與標準 USB/IP 互通性的同時支援熱插拔。要匯出設定中指定的本機裝置（`provider: default`），需在 Linux、Windows 或 macOS 上以提升的權限執行 CLI（macOS 還需使用啟用 CGO 的建置並關閉系統完整性保護）。使用 `provider: dynamic` 時，裝置由 macOS 和 Android 圖形介面用戶端或 [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 在執行時透過 API 服務提供。

#### 1.14.0-alpha.31

* 修正與改進

#### 1.14.0-alpha.30

* 推出 sing-box API 服務 **1**
* Apple 和 Android 用戶端推出遠端控制功能 **2**
* 推出 sing-box Dashboard **3**
* 修正與改進

**1**:

新增的 [sing-box API 服務](/configuration/service/api/)是一個 gRPC 伺服器，可用於觀察和控制正在執行的 sing-box 執行個體。它提供與圖形介面用戶端在本機使用的相同介面，包括服務狀態、日誌、出站群組（選擇和 URL 測試）、Clash 模式、連線追蹤，以及網路品質測試、STUN 測試和 Tailscale 操作等工具。

**2**:

Apple 平台和 Android 的圖形介面用戶端現可控制執行 API 服務的遠端 sing-box 執行個體。在設定中管理遠端伺服器（URL 與金鑰）後，即可在儀表板、日誌、連線、分組和工具頁面切換本機服務和遠端執行個體。

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 是為 API 服務新開發的 Web 用戶端，使用體驗與圖形介面用戶端基本一致。公開執行個體位於 <http://sing-box-dashboard.sagernet.org> （快速連結為 dash.sing-box.app）。

#### 1.14.0-alpha.29

* 修正與改進

#### 1.13.13

* 修正與改進

#### 1.14.0-alpha.27

* 新增 Tailscale SSH 伺服器 **1**
* 修正與改進

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) 端點新增 [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) 欄位，可在 tailnet 的 22 連接埠執行 Tailscale SSH 伺服器。存取權限由 Tailscale 管理控制台中的 SSH ACL 控制，每個連線都會映射到一個本機使用者（具體行為因平台而異，暫不支援 iOS 和 tvOS）。該欄位可設為 `true`（等同於 `{ "enabled": true }`），也可設為物件，額外設定 [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty)、[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) 和 [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding)。

#### 1.14.0-alpha.26

* Hysteria2 新增 gecko 混淆 **1**
* 修正與改進

**1**:

[Hysteria2 入站](/configuration/inbound/hysteria2/#obfstype)與[出站](/configuration/outbound/hysteria2/#obfstype)在現有 `salamander` 之外新增 QUIC 流量混淆類型 `gecko`。Gecko 支援設定 [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size)（預設 512）和 [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)（預設 1200）欄位。

#### 1.14.0-alpha.25

* 撤銷對 Tailscale 端點撥號欄位的棄用決定，並移除 `control_http_client` **1**
* 修正與改進

**1**:

移除 `1.14.0-alpha.13` 中為 [Tailscale](/configuration/endpoint/tailscale/) 端點引入的 `control_http_client` 欄位，並撤銷對[撥號欄位](/configuration/endpoint/tailscale/#撥號欄位)的棄用決定。

#### 1.13.12

* 將 naiveproxy 更新至 v148.0.7778.96-1
* 修正與改進

#### 1.14.0-alpha.22

* 新增 Hysteria Realm 服務和 Hysteria2 NAT 穿透支援 **1**
* 修正與改進

**1**:

新增的 [Hysteria Realm 服務](/configuration/service/hysteria-realm/)為 Hysteria2 NAT 穿透提供會合服務。位於 NAT 後的 Hysteria2 伺服器透過新增的入站欄位 [`realm`](/configuration/inbound/hysteria2/#realm) 向 Realm 註冊，用戶端透過新增的出站欄位 [`realm`](/configuration/outbound/hysteria2/#realm) 經由 Realm 連線至伺服器。

#### 1.14.0-alpha.21

* 允許自訂 TUN DNS 模式，預設劫持介面 DNS **1**
* 新增 mDNS DNS 伺服器 **2**
* 新增 DNS 規則項 `preferred_by` **3**
* 本機 DNS 伺服器新增基於鄰居資訊的主機名稱解析功能 **4**
* 將 NaiveProxy 更新至 148.0.7778.96-1
* 新增更多 TLS 偽裝方法和路由規則動作支援 **5**
* 修正與改進

**1**:

TUN 入站新增 [`dns_mode`](/configuration/inbound/tun/#dns_mode) 和 [`dns_address`](/configuration/inbound/tun/#dns_address)。預設的 `hijack` 模式現在會設定平台原生的介面 DNS（Linux 上使用 `systemd-resolved`，Windows 和 Apple 平台上按介面設定 DNS），並在平台層面劫持 DNS。Linux 上使用 `iproute2` 規則，啟用 `auto_redirect` 時使用 nftables DNAT。Windows 上啟用 `strict_route` 時使用 WFP 過濾器。

**2**:

新增的 [mDNS DNS 伺服器](/configuration/dns/server/mdns/)透過多播在區域網路上傳送查詢。預設的[本機 DNS 伺服器](/configuration/dns/server/local/)現在也可解析 `*.local.` 和 IPv4/IPv6 鏈路本機位址的反向解析區域。

**3**:

新增的 [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS 規則項用於比對所列 DNS 伺服器優先解析的網域。支援的伺服器類型有 `hosts`、`local`、`mdns`、`tailscale` 和 `resolved`。[Tailscale](/configuration/dns/server/tailscale/)、[Hosts](/configuration/dns/server/hosts/) 和 [Resolved](/configuration/dns/server/resolved/) 範例頁面已更新，使用該規則項取代原先的 `evaluate` + `ip_accept_any` + `respond` 組合。

**4**:

本機 DNS 伺服器新增 [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) 選項。對於所列後綴（均以 `.` 開頭，例如 `[".", ".lan"]`）下的單標籤主機名稱，其 A/AAAA 查詢將由[鄰居解析器](/configuration/shared/neighbor/)回答，不再傳送至上游。

**5**:

新增 `wrong-ack`、`wrong-md5` 和 `wrong-timestamp` [偽裝方法](/configuration/shared/tls/#spoof_method)，並在路由規則動作中新增 [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) 和 [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method)，不需要設定出站 TLS 即可按規則啟用 TLS 偽裝。

#### 1.14.0-alpha.20

* 修正與改進

#### 1.14.0-alpha.19

* 格式化時保留註解
* SSH 出站新增加密演算法、MAC 與金鑰交換演算法選項 **1**
* 新增 DNS 查詢逾時選項 **2**
* 修正與改進

**1**:

參閱 [SSH](/configuration/outbound/ssh/#cipher)。

**2**:

新增 [`dns.timeout`](/configuration/dns/#timeout)，可透過 [DNS 規則動作](/configuration/dns/rule_action/#timeout)與 [`resolve` 路由規則動作](/configuration/route/rule_action/#timeout)針對單次查詢覆蓋該值。此外，[`domain_resolver`](/configuration/shared/dial/#domain_resolver) 新增 `timeout` 欄位。

#### 1.14.0-alpha.18

* 新增 Windows TLS 引擎 **1**
* 修正與改進

**1**:

出站 TLS 的 [`engine`](/configuration/shared/tls/#engine) 新增 `windows` 選項值，可透過 SSPI 使用 Schannel 進行 TLS 交握。僅適用於 Windows 內部版本 17763 或更高版本（Windows 10 版本 1809、Windows Server 2019 或更高版本）。只有 Windows 11、Windows Server 2022 及更高版本支援協商 TLS 1.3。

#### 1.13.11

* 修正 1.13.9 引入的處理程序查找失敗問題
* 修正與改進

#### 1.14.0-alpha.16

* ACME 新增用於 IP 位址憑證的設定檔支援 **1**
* 修正與改進

**1**:

參閱 [ACME 憑證提供者](/configuration/shared/certificate-provider/acme/#profile)。

#### 1.13.10

* 修正 1.13.9 引入的處理程序查找失敗問題

#### 1.14.0-alpha.15

* Tailscale DNS 新增搜尋網域支援 **1**
* 修正與改進

**1**:

參閱 [Tailscale DNS 伺服器](/configuration/dns/server/tailscale/#accept_search_domain)。

#### 1.13.9

* 修正與改進

#### 1.14.0-alpha.13

* 統一 HTTP 用戶端 **1**
* 新增 Apple HTTP 和 TLS 引擎 **2**
* 統一 HTTP/2 和 QUIC 參數 **3**
* 新增 TLS 偽裝功能 **4**
* 修正與改進

**1**:

新增的頂層選項 [`http_clients`](/configuration/shared/http-client/) 可定義可重複使用的 HTTP 用戶端，包括引擎、版本、撥號器、TLS、HTTP/2 和 QUIC 參數。發起出站 HTTP 請求的元件（遠端規則集、ACME 和 Cloudflare Origin CA 憑證提供者、DERP 的 `verify_client_url` 和 Tailscale 的 `control_http_client`）現可使用內嵌 HTTP 用戶端物件或 `http_clients` 條目的標籤，取代原先各元件內嵌的撥號和 TLS 欄位。

[`route.default_http_client`](/configuration/route/#default_http_client) 用於選擇遠端規則集的預設 HTTP 用戶端，留空時使用 `http_clients` 中的首個條目。舊版回退行為（`http_clients` 完全為空時使用預設出站）已棄用，將與遠端規則集的舊版 `download_detour` 選項和 Tailscale 端點的舊版撥號器欄位一同在 sing-box 1.16.0 中移除。

**2**:

Apple 平台在以下兩處分別提供了新的 `apple` 引擎。

* [HTTP 用戶端的 `engine`](/configuration/shared/http-client/#engine) 透過 `NSURLSession` 傳送 HTTP 請求。
* 出站 TLS 的 [`engine`](/configuration/shared/tls/#engine) 透過 `Network.framework` 為直連 TCP TLS 用戶端連線執行 TLS 交握。

兩種引擎都有平台限制，詳見對應欄位的文件。

**3**:

基於 QUIC 的出站（[Hysteria](/configuration/outbound/hysteria/)、[Hysteria2](/configuration/outbound/hysteria2/)、[TUIC](/configuration/outbound/tuic/)）和使用 HTTP/2 或 HTTP/3 的 HTTP 用戶端現在共用 [HTTP/2](/configuration/shared/http2/) 和 [QUIC](/configuration/shared/quic/) 參數（`idle_timeout`、`keep_alive_period`、`stream_receive_window`、`connection_receive_window`、`max_concurrent_streams`、`initial_packet_size`、`disable_path_mtu_discovery`）。

因此，Hysteria v1 的調優欄位 `recv_window_conn`、`recv_window`、`recv_window_client`、`max_conn_client` 和 `disable_mtu_discovery` 已棄用，將在 sing-box 1.16.0 中移除。

**4**:

出站 TLS 新增 [`spoof`](/configuration/shared/tls/#spoof) 和 [`spoof_method`](/configuration/shared/tls/#spoof_method) 欄位。啟用後，會在真實交握之前傳送一條攜帶允許清單內 SNI 的偽造 ClientHello，以誤導按 SNI 過濾流量的中間裝置。在 Linux 和 macOS 上需要 `CAP_NET_RAW` + `CAP_NET_ADMIN` 或 root 權限，在 Windows 上需要管理員權限（不支援 ARM64）。不允許將 IP 位址常值用作伺服器名稱。

#### 1.14.0-alpha.12

* 修正 FakeIP DNS 伺服器在未設定相應位址類型時未傳回 SUCCESS 的問題
* 修正與改進

#### 1.13.8

* 將 naiveproxy 更新至 v147.0.7727.49-1
* 修正 FakeIP DNS 伺服器在未設定相應位址類型時未傳回 SUCCESS 的問題
* 修正與改進

#### 1.14.0-alpha.11

* 新增樂觀 DNS 快取 **1**
* 將 NaiveProxy 更新至 147.0.7727.49
* 修正與改進

**1**:

樂觀 DNS 快取會立即傳回已過期的快取回應，同時在背景更新快取，從而降低重複查詢的尾端延遲。可透過 DNS 選項 [`optimistic`](/configuration/dns/#optimistic) 啟用，並透過新增的快取檔案選項 [`store_dns`](/configuration/experimental/cache-file/#store_dns) 在重新啟動後保留快取。DNS 規則動作和 `resolve` 路由規則動作還提供了可針對單次查詢設定的 [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) 欄位。

因此，DNS 選項 `independent_cache` 和快取檔案選項 `store_rdrc`（由 `store_dns` 取代）已棄用，均將在 sing-box 1.16.0 中移除。參閱[遷移指南](/migration/#遷移獨立-dns-快取-遷移-independent-dns-cache)。

#### 1.14.0-alpha.10

* 新增 `evaluate` DNS 規則動作和回應比對欄位 **1**
* `ip_version` 和 `query_type` 現在也對內部 DNS 查詢生效 **2**
* 路由規則、DNS 規則和無頭規則新增 `package_name_regex` 規則項 **3**
* 新增 cloudflared 入站 **4**
* 修正與改進

**1**:

回應比對欄位（[`response_rcode`](/configuration/dns/rule/#response_rcode)、[`response_answer`](/configuration/dns/rule/#response_answer)、[`response_ns`](/configuration/dns/rule/#response_ns) 和 [`response_extra`](/configuration/dns/rule/#response_extra)）用於比對已評估的 DNS 回應。透過新增的 [`match_response`](/configuration/dns/rule/#match_response) 欄位啟用這些欄位，回應由此前的 [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS 規則動作提供。也可透過 [`respond`](/configuration/dns/rule_action/#respond) 動作直接傳回已評估的回應。

因此，DNS 規則中的舊版位址過濾欄位（未設定 `match_response` 時使用的 `ip_cidr` 和 `ip_is_private`）、舊版 DNS 規則動作選項 `strategy` 和舊版 DNS 規則項 `rule_set_ip_cidr_accept_empty` 均已棄用，將在 sing-box 1.16.0 中移除。參閱[遷移指南](/migration/#遷移位址篩選欄位到回應比對)。

**2**:

DNS 規則中的 `ip_version` 和 `query_type`，以及所引用規則集中的 `query_type`，現對每次 DNS 規則評估都生效，包括未指定 DNS 伺服器的內部網域解析所觸發的比對（例如未設定 `server` 的 `resolve` 路由規則動作）。同一份 DNS 設定中不再允許將這些欄位與第 **1** 項中棄用的舊版 DNS 欄位混用，否則將拒絕啟動。參閱[遷移指南](/migration/#dns-規則中的-ip_version-和-query_type-行為變更)。

**3**:

參閱[路由規則](/configuration/route/rule/#package_name_regex)、[DNS 規則](/configuration/dns/rule/#package_name_regex)與[無頭規則](/configuration/rule-set/headless-rule/#package_name_regex)。

**4**:

參閱 [Cloudflared](/configuration/inbound/cloudflared/)。

#### 1.13.7

* 修正與改進

#### 1.13.6

* 修正與改進

#### 1.14.0-alpha.8

* Hysteria2 新增 BBR 設定檔和連接埠跳躍間隔隨機化 **1**
* 修正與改進

**1**:

參閱 [Hysteria2 入站](/configuration/inbound/hysteria2/#bbr_profile)與 [Hysteria2 出站](/configuration/outbound/hysteria2/#bbr_profile)。

#### 1.13.5

* 修正與改進

#### 1.14.0-alpha.7

* 修正與改進

#### 1.13.4

* 修正與改進

#### 1.14.0-alpha.4

* 將 ACME 支援重構為憑證提供者系統 **1**
* 新增 Cloudflare Origin CA 憑證提供者 **2**
* 新增 Tailscale 憑證提供者 **3**
* 修正與改進

**1**:

參閱[憑證提供者](/configuration/shared/certificate-provider/)與[遷移指南](/migration/#遷移內嵌-acme-到憑證提供者)。

**2**:

參閱 [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca)。

**3**:

參閱 [Tailscale](/configuration/shared/certificate-provider/tailscale)。

#### 1.13.3

* 發布版本新增 OpenWrt 和 Alpine APK 套件 **1**
* 將支援範圍擴充功能至 macOS 10.13 High Sierra **2**
* OCM 服務的 Responses API 新增 WebSocket 支援 **3**
* 修正與改進

**1**:

Alpine APK 檔名使用 `linux` 以區別於使用 `openwrt` 前綴的 OpenWrt APK。

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

舊版 macOS 二進位檔案（後綴為 `-legacy-macos-10.13`）現支援 macOS 10.13 High Sierra，使用帶有 [SagerNet/go](https://github.com/SagerNet/go) 修補程式的 Go 1.25 建置。

**3**:

參閱 [OCM](/configuration/service/ocm)。

#### 1.12.24

* 修正與改進

#### 1.14.0-alpha.2

* 發布版本新增 OpenWrt 和 Alpine APK 套件 **1**
* 將支援範圍擴充功能至 macOS 10.13 High Sierra **2**
* OCM 服務的 Responses API 新增 WebSocket 支援 **3**
* 修正與改進

**1**:

Alpine APK 檔名使用 `linux` 以區別於使用 `openwrt` 前綴的 OpenWrt APK。

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

舊版 macOS 二進位檔案（後綴為 `-legacy-macos-10.13`）現支援 macOS 10.13 High Sierra，使用帶有 [SagerNet/go](https://github.com/SagerNet/go) 修補程式的 Go 1.25 建置。

**3**:

參閱 [OCM](/configuration/service/ocm)。

#### 1.14.0-alpha.1

* 新增 `source_mac_address` 和 `source_hostname` 規則項 **1**
* TUN 新增 `include_mac_address` 和 `exclude_mac_address` 選項 **2**
* 將 NaiveProxy 更新至 145.0.7632.159 **3**
* 修正與改進

**1**:

新增規則項，可透過鄰居解析按 MAC 位址和主機名稱比對區域網路裝置。支援 Linux、macOS，以及 Android 和 macOS 上的圖形介面用戶端。

參閱[路由規則](/configuration/route/rule/#source_mac_address)、[DNS 規則](/configuration/dns/rule/#source_mac_address)與[鄰居解析](/configuration/shared/neighbor/)。

**2**:

可按 MAC 位址限定哪些裝置使用 TUN 路由，或將指定裝置排除在外。僅支援同時啟用 `auto_route` 和 `auto_redirect` 的 Linux 系統。

參閱 [TUN](/configuration/inbound/tun/#include_mac_address)。

**3**:

本次更新由 Project S 維護，更新的是 Chromium 程式碼庫，並非 NaiveProxy 官方更新。

#### 1.13.2

* 修正與改進

#### 1.13.1

* 修正與改進

#### 1.12.14

* 將修正移植至舊版分支

#### 1.13.0

自 1.12 以來的重要變更

* 新增 NaiveProxy 出站 **1**
* `auto_redirect` 新增預先比對支援 **2**
* 改進 `auto_redirect` **3**
* 新增 Chrome 根憑證程式庫選項 **4**
* 為 ACME DNS-01 驗證提供者新增選項 **5**
* Linux 和 Windows 新增 Wi-Fi 狀態支援 **6**
* TLS 選項新增曲線偏好、公開金鑰 SHA-256 固定、雙向 TLS（mTLS）和 ECH `query_server_name` **7**
* 新增 kTLS 支援 **8**
* 新增 ICMP 回顯（ping）代理支援 **9**
* 新增 `interface_address`、`network_interface_address` 和 `default_interface_address` 規則項 **10**
* 新增路由規則項 `preferred_by` **11**
* 改進 `local` DNS 伺服器 **12**
* 監聽和撥號欄位新增 `disable_tcp_keep_alive`、`tcp_keep_alive` 和 `tcp_keep_alive_interval` 選項 **13**
* 撥號欄位新增 `bind_address_no_port` 選項 **14**
* Tailscale 端點新增系統介面、中繼伺服器和標籤通告選項 **15**
* 新增 Claude Code Multiplexer 服務 **16**
* 新增 OpenAI Codex Multiplexer 服務 **17**
* 重構 Apple 和 Android 用戶端的圖形介面
* Apple 和 Android 用戶端現支援透過 [QRS](https://github.com/qifi-dev/qrs) 共享設定
* Android 現支援透過 Xposed 防止 VPN 被偵測
* 停止支援 go1.23 **18**
* 停止支援 Android 5.0 **19**
* 將 uTLS 更新至 v1.8.2 **20**
* 將 quic-go 更新至 v0.59.0
* 將 gVisor 更新至 v20250811
* 將 Tailscale 更新至 v1.92.4

**1**:

NaiveProxy 出站現支援 QUIC、ECH、UDP over TCP 和可設定的 QUIC 壅塞控制。

僅適用於 Apple 平台、Android、Windows 和部分 Linux 架構。每個 Windows 發行版均包含 `libcronet.dll`，請確保該檔案與 `sing-box.exe` 位於同一個目錄，或放在 `PATH` 列出的目錄中。

參閱 [NaiveProxy 出站](/configuration/outbound/naive/)。

**2**:

`auto_redirect` 現允許根據路由規則讓連線繞過 sing-box。

為此新增了規則動作 `bypass`。在預先比對階段命中該動作時，連線會繞過 sing-box 直接建立。

此功能僅適用於啟用了 `auto_redirect` 的 Linux 系統。

參閱[預先比對](/configuration/shared/pre-match/)與[規則動作](/configuration/route/rule_action/#bypass)。

**3**:

為解決相容性問題，`auto_redirect` 現在預設拒絕 MPTCP 連線。可透過新增的 `exclude_mptcp` 選項改為讓這些連線繞過 sing-box。

新增一條在系統預設規則（32766: main、32767: default）之後檢查的 iproute2 回退規則，確保在系統路由表中找不到路由時，將流量路由至 sing-box 路由表。可透過 `auto_redirect_iproute2_fallback_rule_index` 自訂規則索引（預設為 32768）。

參閱 [TUN](/configuration/inbound/tun/#exclude_mptcp)。

**4**:

在 `mozilla` 之外新增憑證程式庫選項 `chrome`。兩個憑證程式庫均會過濾掉位於中國的 CA 的憑證。

參閱[憑證](/configuration/certificate/#store)。

**5**:

參閱 [DNS-01 驗證](/configuration/shared/dns01_challenge/)。

**6**:

sing-box 現可在 Linux 和 Windows 上監控 Wi-Fi 狀態，從而支援基於 `wifi_ssid` 和 `wifi_bssid` 的路由規則。

參閱 [Wi-Fi 狀態](/configuration/shared/wifi-state/)。

**7**:

參閱 [TLS](/configuration/shared/tls/)。

**8**:

為 TLS 入站新增 `kernel_tx` 和 `kernel_rx` 選項。在 Linux 5.1 及以上版本使用 TLS 1.3 時，可透過 `splice(2)` 將 TLS 處理卸載到核心。

參閱 [TLS](/configuration/shared/tls/)。

**9**:

sing-box 現可代理 ICMP 回顯（ping）請求。路由規則新增 `icmp` 網路類型。支援從 TUN、WireGuard 和 Tailscale 入站轉送至 Direct、WireGuard 和 Tailscale 出站。`reject` 動作也可以回覆 ICMP 回顯請求。

**10**:

新增按介面 IP 位址比對的規則項，可用於路由規則、DNS 規則和規則集。

**11**:

比對出站的首選路由。對於 Tailscale，比對 MagicDNS 網域和對等節點允許的 IP 位址。對於 WireGuard，比對對等節點允許的 IP 位址。

**12**:

`local` DNS 伺服器現使用平台原生解析方式，在 Apple 平台上使用 `getaddrinfo`/libresolv，在 Linux 上使用 systemd-resolved DBus。可透過新增的 `prefer_go` 選項停用此行為。

參閱[本機 DNS](/configuration/dns/server/local/)。

**13**:

TCP 保活的預設初始等待時間已從 10 分鐘縮短至 5 分鐘。

參閱[撥號欄位](/configuration/shared/dial/#tcp_keep_alive)。

**14**:

明確綁定來源位址時，新增對 Linux 通訊端選項 `IP_BIND_ADDRESS_NO_PORT` 的支援。

這樣可以讓多條連線重複使用同一個來源連接埠，提高同時有大量代理連線時的擴充性。

參閱[撥號欄位](/configuration/shared/dial/#bind_address_no_port)。

**15**:

Tailscale 端點現可建立系統 TUN 介面，直接處理流量。新增 `relay_server_port` 和 `relay_server_static_endpoints` 選項，用於接收中繼連線。新增 `advertise_tags` 選項，用於通告 ACL 標籤。

參閱 [Tailscale 端點](/configuration/endpoint/tailscale/)。

**16**:

CCM（Claude Code Multiplexer）服務允許透過自訂權杖遠端使用本機的 Claude Code 訂閱，不需要在遠端用戶端上進行 OAuth 驗證。

參閱 [CCM](/configuration/service/ccm)。

**17**:

參閱 [OCM](/configuration/service/ocm)。

**18**:

由於維護不易，編譯 sing-box 1.13.0 至少需要 Go 1.24。

**19**:

由於維護不易，sing-box 1.13.0 將是最後一個支援 Android 5.0 的版本，且僅透過單獨提供的舊版建置（後綴為 `-legacy-android-5`）支援。

由於 Termux 要求 Android 7.0 或更高版本，獨立二進位檔案支援的最低 Android 版本已提高到 Android 6.0。

**20**:

本次更新修正了 Chrome 120 及更高版本的指紋缺少填充擴充功能的問題。

文件還新增了有關 uTLS 指紋辨識風險的警告。由於架構上的根本限制，不建議使用 uTLS 規避審查。如需抵抗 TLS 指紋辨識，請改用 NaiveProxy。

#### 1.12.23

* 修正與改進

#### 1.13.0-rc.5

* NaiveProxy 出站新增 `mipsle`、`mips64le`、`riscv64` 和 `loong64` 支援

#### 1.12.22

* 修正與改進

#### 1.13.0-rc.3

* 修正與改進

#### 1.12.21

* 修正與改進

#### 1.13.0-rc.2

* 修正與改進

#### 1.12.20

* 修正與改進

#### 1.13.0-rc.1

* 修正與改進

#### 1.12.19

* 修正與改進

#### 1.13.0-beta.8

* 為 `auto_redirect` 新增回退路由規則 **1**
* 修正與改進

**1**:

新增一條在系統預設規則（32766: main、32767: default）之後檢查的 iproute2 回退規則，確保在系統路由表中找不到路由時，將流量路由至 sing-box 路由表。

可透過 `auto_redirect_iproute2_fallback_rule_index` 自訂規則索引（預設為 32768）。

#### 1.12.18

* 為 `auto_redirect` 新增回退路由規則 **1**
* 修正與改進

**1**:

新增一條在系統預設規則（32766: main、32767: default）之後檢查的 iproute2 回退規則，確保在系統路由表中找不到路由時，將流量路由至 sing-box 路由表。

可透過 `auto_redirect_iproute2_fallback_rule_index` 自訂規則索引（預設為 32768）。

#### 1.13.0-beta.6

* 將 uTLS 更新至 v1.8.2 **1**
* 修正與改進

**1**:

本次更新修正了 Chrome 120 及更高版本的指紋缺少填充擴充功能的問題。

文件還新增了有關 uTLS 指紋辨識風險的警告。由於架構上的根本限制，不建議使用 uTLS 規避審查。如需抵抗 TLS 指紋辨識，請改用 NaiveProxy。

#### 1.12.17

* 將 uTLS 更新至 v1.8.2 **1**
* 修正與改進

**1**:

本次更新修正了 Chrome 120 及更高版本的指紋缺少填充擴充功能的問題。

文件還新增了有關 uTLS 指紋辨識風險的警告。由於架構上的根本限制，不建議使用 uTLS 規避審查。如需抵抗 TLS 指紋辨識，請改用 NaiveProxy。

#### 1.13.0-beta.5

* 修正與改進

#### 1.12.16

* 修正與改進

#### 1.13.0-beta.4

* Apple 和 Android 用戶端現支援透過 [QRS](https://github.com/qifi-dev/qrs) 共享設定
* Android 現支援透過 Xposed 防止 VPN 被偵測
* 將 quic-go 更新至 v0.59.0
* 修正與改進

#### 1.13.0-beta.2

* 撥號欄位新增 `bind_address_no_port` 選項 **1**
* 修正與改進

**1**:

明確綁定來源位址時，新增對 Linux 通訊端選項 `IP_BIND_ADDRESS_NO_PORT` 的支援。

這樣可以讓多條連線重複使用同一個來源連接埠，提高同時有大量代理連線時的擴充性。

參閱[撥號欄位](/configuration/shared/dial/#bind_address_no_port)。

#### 1.13.0-beta.1

* Tailscale 端點新增系統介面支援 **1**
* 修正與改進

**1**:

Tailscale 端點現可建立系統 TUN 介面，直接處理流量。

參閱 [Tailscale 端點](/configuration/endpoint/tailscale/#system_interface)。

#### 1.12.15

* 修正與改進

#### 1.13.0-alpha.36

* 將 quic-go 降級至 v0.57.1
* 修正與改進

#### 1.13.0-alpha.35

* `auto_redirect` 新增預先比對支援 **1**
* 修正與改進

**1**:

`auto_redirect` 現允許根據路由規則讓連線繞過 sing-box。

為此新增了規則動作 `bypass`。在預先比對階段命中該動作時，連線會繞過 sing-box 直接建立。

此功能僅適用於啟用了 `auto_redirect` 的 Linux 系統。

參閱[預先比對](/configuration/shared/pre-match/)與[規則動作](/configuration/route/rule_action/#bypass)。

#### 1.13.0-alpha.34

* 新增 Chrome 根憑證程式庫選項 **1**
* 為 ACME DNS-01 驗證提供者新增選項 **2**
* Linux 和 Windows 新增 Wi-Fi 狀態支援 **3**
* 將 naiveproxy 更新至 143.0.7499.109
* 將 quic-go 更新至 v0.58.0
* 將 tailscale 更新至 v1.92.4
* 停止支援 go1.23 **4**
* 停止支援 Android 5.0 **5**

**1**:

在 `mozilla` 之外新增憑證程式庫選項 `chrome`。兩個憑證程式庫均會過濾掉位於中國的 CA 的憑證。

參閱[憑證](/configuration/certificate/#store)。

**2**:

參閱 [DNS-01 驗證](/configuration/shared/dns01_challenge/)。

**3**:

sing-box 現可在 Linux 和 Windows 上監控 Wi-Fi 狀態，從而支援基於 `wifi_ssid` 和 `wifi_bssid` 的路由規則。

參閱 [Wi-Fi 狀態](/configuration/shared/wifi-state/)。

**4**:

由於維護不易，編譯 sing-box 1.13.0 至少需要 Go 1.24。

**5**:

由於維護不易，sing-box 1.13.0 將是最後一個支援 Android 5.0 的版本，且僅透過單獨提供的舊版建置（後綴為 `-legacy-android-5`）支援。

由於 Termux 要求 Android 7.0 或更高版本，獨立二進位檔案支援的最低 Android 版本已提高到 Android 6.0。

#### 1.12.14

* 修正與改進

#### 1.13.0-alpha.33

* 修正與改進

#### 1.13.0-alpha.32

* 移除 NaiveProxy 出站的 `certificate_public_key_sha256` 選項 **1**
* 修正與改進

**1**:

自我簽署憑證會顯著改變流量行為，有違 NaiveProxy 抵抗流量分析的設計初衷。考慮到這一點和維護成本，我們決定不再支援旨在簡化自我簽署憑證使用的 `certificate_public_key_sha256` 選項。

#### 1.13.0-alpha.31

* NaiveProxy 出站新增 QUIC 支援 **1**
* NaiveProxy 新增 QUIC 壅塞控制選項 **2**
* 修正與改進

**1**:

NaiveProxy 出站現支援 QUIC。

參閱 [NaiveProxy 出站](/configuration/outbound/naive/#quic)。

**2**:

NaiveProxy 入站和出站現支援設定 QUIC 壅塞控制演算法，包括 BBR 和 BBRv2。

參閱 [NaiveProxy 入站](/configuration/inbound/naive/#quic_congestion_control)與 [NaiveProxy 出站](/configuration/outbound/naive/#quic_congestion_control)。

#### 1.13.0-alpha.30

* NaiveProxy 出站新增 ECH 支援 **1**
* 新增 `tls.ech.query_server_name` 選項 **2**
* 修正 Windows 上的 NaiveProxy 出站 **3**
* 新增 OpenAI Codex Multiplexer 服務 **4**
* 修正與改進

**1**:

參閱 [NaiveProxy 出站](/configuration/outbound/naive/#tls)。

**2**:

參閱 [TLS](/configuration/shared/tls/#query_server_name)。

**3**:

每個 Windows 發行版現均包含 `libcronet.dll`。請確保該檔案與 `sing-box.exe` 位於同一個目錄，或放在 `PATH` 列出的目錄中。

**4**:

參閱 [OCM](/configuration/service/ocm)。

#### 1.13.0-alpha.29

* NaiveProxy 出站新增 UDP over TCP 支援 **1**
* 修正與改進

**1**:

參閱 [NaiveProxy 出站](/configuration/outbound/naive/#udp_over_tcp)。

#### 1.13.0-alpha.28

* 新增 NaiveProxy 出站 **1**
* 撥號欄位新增 `disable_tcp_keep_alive`、`tcp_keep_alive` 和 `tcp_keep_alive_interval` 選項 **2**
* 將 TCP 保活的預設初始等待時間從 10 分鐘縮短至 5 分鐘
* 將 quic-go 更新至 v0.57.1
* 修正與改進

**1**:

僅適用於 Apple 平台、Android、Windows 和部分 Linux 架構。

參閱 [NaiveProxy 出站](/configuration/outbound/naive/)。

**2**:

參閱[撥號欄位](/configuration/shared/dial/#tcp_keep_alive)。

* __很遺憾，由於非技術原因，我們目前無法對 macOS 獨立版用戶端進行公證。由於系統延伸功能需要簽章才能執行，我們不得不暫時停止發布該版本。__

__我們計畫解決 App Store 發布問題並推出新的獨立桌面用戶端。在此之前，只有 TestFlight 上的用戶端可用（除非你已加入 Apple Developer Program 並自行從原始碼編譯）。__

#### 1.12.13

* 修正 Naive 入站
* 修正與改進

__很遺憾，由於非技術原因，我們目前無法對 macOS 獨立版用戶端進行公證。由於系統延伸功能需要簽章才能執行，我們不得不暫時停止發布該版本。__

__我們計畫解決 App Store 發布問題並推出新的獨立桌面用戶端。在此之前，只有 TestFlight 上的用戶端可用（除非你已加入 Apple Developer Program 並自行從原始碼編譯）。__

#### 1.12.12

* 修正與改進

#### 1.13.0-alpha.26

* 將 quic-go 更新至 v0.55.0
* 修正 Hysteria2 中的記憶體洩漏
* 修正與改進

#### 1.12.11

* 修正與改進

#### 1.13.0-alpha.24

* 新增 Claude Code Multiplexer 服務 **1**
* 修正與改進

**1**:

CCM（Claude Code Multiplexer）服務允許透過自訂權杖遠端使用本機的 Claude Code 訂閱，不需要在遠端用戶端上進行 OAuth 驗證。

參閱 [CCM](/configuration/service/ccm)。

#### 1.13.0-alpha.23

* 修正 MPTCP 相容性問題 **1**
* 修正與改進

**1**:

為解決相容性問題，`auto_redirect` 現在預設拒絕 MPTCP 連線，但可透過新增的 `exclude_mptcp` 選項改為讓這些連線繞過 sing-box。

參閱 [TUN](/configuration/inbound/tun/#exclude_mptcp)。

#### 1.13.0-alpha.22

* 將 uTLS 更新至 v1.8.1 **1**
* 修正與改進

**1**:

本次更新修正了可能導致模擬的 Chrome 指紋被辨識的嚴重問題，參閱 <https://github.com/refraction-networking/utls/pull/375>

#### 1.12.10

* 將 uTLS 更新至 v1.8.1 **1**
* 修正與改進

**1**:

本次更新修正了可能導致模擬的 Chrome 指紋被辨識的嚴重問題，參閱 <https://github.com/refraction-networking/utls/pull/375>

#### 1.13.0-alpha.21

* 修正用戶端選項缺少 mTLS 支援的問題 **1**
* 修正與改進

參閱 [TLS](/configuration/shared/tls/)。

#### 1.12.9

* 修正與改進

#### 1.13.0-alpha.16

* TLS 選項新增曲線偏好、公開金鑰 SHA-256 固定和雙向 TLS（mTLS） **1**
* 修正與改進

參閱 [TLS](/configuration/shared/tls/)。

#### 1.13.0-alpha.15

* 將 quic-go 更新至 v0.54.0
* 將 gVisor 更新至 v20250811
* 將 Tailscale 更新至 v1.86.5
* 修正與改進

#### 1.12.8

* 修正與改進

#### 1.13.0-alpha.11

* 修正與改進

#### 1.12.5

* 修正與改進

#### 1.13.0-alpha.10

* 改進 kTLS 支援 **1**
* 修正與改進

**1**:

kTLS 現相容 uTLS 以外的自訂 TLS 實作。

#### 1.12.4

* 修正與改進

#### 1.12.3

* 修正與改進

#### 1.12.2

* 修正與改進

#### 1.12.1

* 修正與改進

#### 1.12.0

* 重構 DNS 伺服器 **1**
* 新增網域解析器選項**2**
* 路由選項和出站 TLS 選項新增 TLS 分段和 TLS 記錄分段支援 **3**
* 新增憑證選項 **4**
* 新增 Tailscale 端點和 DNS 伺服器 **5**
* 停止支援 go1.22 **6**
* 新增 AnyTLS 協定 **7**
* 遷移至標準程式庫的 ECH 實作 **8**
* 新增 NTP 協定探測器 **9**
* ShadowTLS 入站新增通配符 SNI 支援 **10**
* 改進 `auto_redirect` **11**
* 為監聽器新增控制選項 **12**
* 新增 DERP 服務 **13**
* 新增 Resolved 服務和 DNS 伺服器 **14**
* 新增 SSM API 服務 **15**
* TUN 新增回送位址支援 **16**
* 提升 Apple 平台上的 TUN 效能 **17**
* 將 quic-go 更新至 v0.52.0
* 將 gVisor 更新至 20250319.0
* 更新圖形介面用戶端在各App 商店的上架狀態 **18**

**1**:

重構了 DNS 伺服器，以提升效能和擴充性。

參閱 [DNS 伺服器](/configuration/dns/server/)。

遷移方法參閱[遷移至新的 DNS 伺服器格式](/migration/#遷移到新的-dns-伺服器格式)。

sing-box 1.14.0 將移除對舊格式的相容支援。

**2**:

舊版 `outbound` DNS 規則已棄用，可改用新增的 `domain_resolver` 選項。

參閱[撥號欄位](/configuration/shared/dial/#domain_resolver)與[路由](/configuration/route/#default_domain_resolver)。

遷移方法參閱[將出站 DNS 規則項遷移至網域解析器](/migration/#遷移-outbound-dns-規則項目到網域解析選項)。

**3**:

參閱[路由動作](/configuration/route/rule_action/#tls_fragment)與 [TLS](/configuration/shared/tls/)。

**4**:

新增的憑證選項可用於管理預設信任的 X509 CA 憑證清單。

對於系統憑證清單，修正了 Go 無法正確讀取 Android 受信任憑證的問題。

也可以改用 Mozilla Included List，或自行新增受信任的憑證。

參閱[憑證](/configuration/certificate/)。

**5**:

參閱 [Tailscale](/configuration/endpoint/tailscale/)。

**6**:

由於維護不易，編譯 sing-box 1.12.0 至少需要 Go 1.23。

對於 Windows 7 使用者，舊版二進位檔現繼續使用 Go 1.23 和 [MetaCubeX/go](https://github.com/MetaCubeX/go) 的修補程式編譯。

**7**:

新的 AnyTLS 協定聲稱能減弱 TLS 代理的流量特徵，並提供了一種新的多工方案。

參閱 [AnyTLS 入站](/configuration/inbound/anytls/)與 [AnyTLS 出站](/configuration/outbound/anytls/)。

**8**:

參閱 [TLS](/configuration/shared/tls)。

不再需要建置標記 `with_ech`，現已將其移除。

**9**:

參閱[協定探測](/configuration/route/sniff/)。

**10**:

參閱 [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)。

**11**:

`auto_redirect` 現已解決 TUN 與 Docker 橋接網路的相容性問題，參閱 [TUN](/configuration/inbound/tun/#auto_redirect)。

**12**:

現在可以在監聽欄位中設定 `bind_interface`、`routing_mark` 和 `reuse_addr`。

參閱[監聽欄位](/configuration/shared/listen/)。

**13**:

DERP 服務是一個類似 [derper](https://pkg.go.dev/tailscale.com/cmd/derper) 的 Tailscale DERP 伺服器。

參閱 [DERP 服務](/configuration/service/derp/)。

**14**:

Resolved 服務模擬 systemd-resolved 的 D-Bus 服務，接收來自其他程式（例如 NetworkManager）的 DNS 設定，並提供 DNS 解析。

參閱 [Resolved 服務](/configuration/service/resolved/)與 [Resolved DNS 伺服器](/configuration/dns/server/resolved/)。

**15**:

SSM API 服務是一個用於管理 Shadowsocks 伺服器的 RESTful API 伺服器。

參閱 [SSM API 服務](/configuration/service/ssm-api/)。

**16**:

TUN 現已實作 SideStore 的 StosVPN。

參閱 [TUN](/configuration/inbound/tun/#loopback_address)。

**17**:

我們大幅提升了 Apple 平台上 TUN 入站的效能，尤其是在使用 gVisor 協定堆疊時。

以下資料使用 [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) 在搭載 M4 芯片的 MacBook Pro 上測得。

| 版本 | 協定堆疊 | MTU | 上傳 | 下載 |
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

我們在 App Store 和 Play 商店更新 sing-box App 時仍然遇到問題。在重寫並重新提交 App 之前，我們認為無法恢復更新。因此，本次發布後，除非有新訊息，否則不會再重複此通知。

### 1.11.15

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.32

* 提升 Apple 平台上的 TUN 效能 **1**
* 修正與改進

**1**:

我們大幅提升了 Apple 平台上 TUN 入站的效能，尤其是在使用 gVisor 協定堆疊時。

### 1.11.14

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.24

* 允許同時啟用 `tls_fragment` 和 `tls_record_fragment` **1**
* TLS 用戶端設定也新增分段選項 **2**
* 修正與改進

**1**:

僅供偵錯使用。如果記錄分段有效，建議停用此選項。

參閱[路由動作](/configuration/route/rule_action/#tls_fragment)。

**2**:

參閱 [TLS](/configuration/shared/tls/)。

#### 1.12.0-beta.23

* TUN 新增回送位址支援 **1**
* 為 ssm-api 新增快取支援 **2**
* 修正與改進

**1**:

TUN 現已實作 SideStore 的 StosVPN。

參閱 [TUN](/configuration/inbound/tun/#loopback_address)。

**2**:

參閱 [SSM API 服務](/configuration/service/ssm-api/#cache_path)。

#### 1.12.0-beta.21

* 補齊 DERP 服務缺失的 `home` 選項 **1**
* 修正與改進

**1**:

現在可以選擇 DERP 首頁顯示的內容，效果與 derper 的 `-home` 旗標相同。

參閱 [DERP](/configuration/service/derp/#home)。

### 1.11.13

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.17

* 將 quic-go 更新至 v0.52.0
* 修正與改進

#### 1.12.0-beta.15

* 新增 DERP 服務 **1**
* 新增 Resolved 服務和 DNS 伺服器 **2**
* 新增 SSM API 服務 **3**
* 修正與改進

**1**:

DERP 服務是一個類似 [derper](https://pkg.go.dev/tailscale.com/cmd/derper) 的 Tailscale DERP 伺服器。

參閱 [DERP 服務](/configuration/service/derp/)。

**2**:

Resolved 服務模擬 systemd-resolved 的 D-Bus 服務，接收來自其他程式（例如 NetworkManager）的 DNS 設定，並提供 DNS 解析。

參閱 [Resolved 服務](/configuration/service/resolved/)與 [Resolved DNS 伺服器](/configuration/dns/server/resolved/)。

**3**:

SSM API 服務是一個用於管理 Shadowsocks 伺服器的 RESTful API 伺服器。

參閱 [SSM API 服務](/configuration/service/ssm-api/)。

### 1.11.11

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.13

* 新增 TLS 記錄分段路由選項 **1**
* 補齊 Tailscale 缺失的 `accept_routes` 選項 **2**
* 修正與改進

**1**:

參閱[路由動作](/configuration/route/rule_action/#tls_record_fragment)。

**2**:

參閱 [Tailscale](/configuration/endpoint/tailscale/#accept_routes)。

#### 1.12.0-beta.10

* 為監聽器新增控制選項 **1**
* 修正與改進

**1**:

現在可以在監聽欄位中設定 `bind_interface`、`routing_mark` 和 `reuse_addr`。

參閱[監聽欄位](/configuration/shared/listen/)。

### 1.11.10

* 撤銷對 `block` 出站的棄用決定 **1**
* 修正與改進

**1**:

由於選擇器中使用的 `block` 出站尚無替代方案，我們決定暫時撤銷對 `block` 出站的棄用決定，直至有替代方案可用。

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.9

* 將 quic-go 更新至 v0.51.0
* 修正與改進

### 1.11.9

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.5

* 修正與改進

### 1.11.8

* 改進 `auto_redirect` **1**
* 修正與改進

**1**:

`auto_redirect` 現已解決 TUN 與 Docker 橋接網路的相容性問題，參閱 [TUN](/configuration/inbound/tun/#auto_redirect)。

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.3

* 修正與改進

### 1.11.7

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-beta.1

* 修正與改進

**1**:

`auto_redirect` 現已解決 TUN 與 Docker 橋接網路的相容性問題，參閱 [TUN](/configuration/inbound/tun/#auto_redirect)。

### 1.11.6

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-alpha.19

* 將 gVisor 更新至 20250319.0
* 修正與改進

#### 1.12.0-alpha.18

* ShadowTLS 入站新增通配符 SNI 支援 **1**
* 修正與改進

**1**:

參閱 [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)。

#### 1.12.0-alpha.17

* 新增 NTP 協定探測器 **1**
* 修正與改進

**1**:

參閱[協定探測](/configuration/route/sniff/)。

#### 1.12.0-alpha.16

* 更新 `domain_resolver` 的行為 **1**
* 修正與改進

**1**:

僅設定一個 DNS 伺服器時，`route.default_domain_resolver` 或 `outbound.domain_resolver` 現在可以省略。

參閱[撥號欄位](/configuration/shared/dial/#domain_resolver)。

### 1.11.5

* 修正與改進

_由於審核人員誤判我們違反了規則，暫時無法在 App Store 上更新 sing-box App（TestFlight 使用者不受影響）。_

#### 1.12.0-alpha.13

* 將 `predefined` DNS 伺服器移至 DNS 規則動作 **1**
* 修正與改進

**1**:

參閱 [DNS 規則動作](/configuration/dns/rule_action/#predefined)。

### 1.11.4

* 修正與改進

#### 1.12.0-alpha.11

* 修正與改進

#### 1.12.0-alpha.10

* 新增 AnyTLS 協定 **1**
* 改進 `resolve` 路由動作 **2**
* 遷移至標準程式庫的 ECH 實作 **3**
* 修正與改進

**1**:

新的 AnyTLS 協定聲稱能減弱 TLS 代理的流量特徵，並提供了一種新的多工方案。

參閱 [AnyTLS 入站](/configuration/inbound/anytls/)與 [AnyTLS 出站](/configuration/outbound/anytls/)。

**2**:

`resolve` 路由動作現支援與 DNS 路由動作相同的 `disable_cache` 等選項，參閱[路由動作](/configuration/route/rule_action)。

**3**:

參閱 [TLS](/configuration/shared/tls)。

不再需要建置標記 `with_ech`，現已將其移除。

#### 1.12.0-alpha.7

* 新增 Tailscale DNS 伺服器 **1**
* 修正與改進

**1**:

參閱 [Tailscale](/configuration/dns/server/tailscale/)。

#### 1.12.0-alpha.6

* 新增 Tailscale 端點 **1**
* 停止支援 go1.22 **2**
* 修正與改進

**1**:

參閱 [Tailscale](/configuration/endpoint/tailscale/)。

**2**:

由於維護不易，編譯 sing-box 1.12.0 至少需要 Go 1.23。

對於 Windows 7 使用者，舊版二進位檔現繼續使用 Go 1.23 和 [MetaCubeX/go](https://github.com/MetaCubeX/go) 的修補程式編譯。

### 1.11.3

* 修正與改進

_由於持續整合流程中的錯誤導致發布了不正確的二進位檔案，此版本覆蓋了 1.11.2。_

#### 1.12.0-alpha.5

* 修正與改進

### 1.11.1

* 修正與改進

#### 1.12.0-alpha.2

* 將 quic-go 更新至 v0.49.0
* 修正與改進

#### 1.12.0-alpha.1

* 重構 DNS 伺服器 **1**
* 新增網域解析器選項**2**
* 新增 TLS 分段路由選項 **3**
* 新增憑證選項 **4**

**1**:

重構了 DNS 伺服器，以提升效能和擴充性。

參閱 [DNS 伺服器](/configuration/dns/server/)。

遷移方法參閱[遷移至新的 DNS 伺服器格式](/migration/#遷移到新的-dns-伺服器格式)。

sing-box 1.14.0 將移除對舊格式的相容支援。

**2**:

舊版 `outbound` DNS 規則已棄用，可改用新增的 `domain_resolver` 選項。

參閱[撥號欄位](/configuration/shared/dial/#domain_resolver)與[路由](/configuration/route/#default_domain_resolver)。

遷移方法參閱[將出站 DNS 規則項遷移至網域解析器](/migration/#遷移-outbound-dns-規則項目到網域解析選項)。

**3**:

新增的 TLS 分段路由選項允許對 TLS 交握分段，以繞過防火牆。

此功能僅用於繞過基於**明文封包比對**的簡單防火牆，不應用於規避實際的審查系統。

由於設計時未針對效能進行最佳化，應僅對已知被封鎖的伺服器名稱啟用，避免對所有連線啟用。

參閱[路由動作](/configuration/route/rule_action/#tls_fragment)。

**4**:

新增的憑證選項可用於管理預設信任的 X509 CA 憑證清單。

對於系統憑證清單，修正了 Go 無法正確讀取 Android 受信任憑證的問題。

也可以改用 Mozilla Included List，或自行新增受信任的憑證。

參閱[憑證](/configuration/certificate/)。

### 1.11.0

自 1.10 以來的重要變更

* 引入規則動作 **1**
* 改進 TUN 相容性 **3**
* 將路由選項合併至路由動作 **4**
* 新增 `network_type`、`network_is_expensive` 和 `network_is_constrainted` 規則項 **5**
* 新增多網路撥號 **6**
* 新增 DNS 選項 `cache_capacity` **7**
* 新增路由選項 `override_address` 和 `override_port` **8**
* 將 WireGuard 出站升級為端點 **9**
* WireGuard 新增 UDP GSO 支援
* 使 GSO 自適應 **10**
* 新增 UDP 逾時路由選項 **11**
* Hysteria2 新增更多偽裝選項 **12**
* 新增 `rule-set merge` 指令
* Hysteria2 新增連接埠跳躍支援 **13**
* 更新 Hysteria2 的 `ignore_client_bandwidth` 行為 **14**

**1**:

新的規則動作取代了舊版入站欄位和特殊出站欄位，並可用於預先比對 **2**。

參閱[規則](/configuration/route/rule/)、[規則動作](/configuration/route/rule_action/)、[DNS 規則](/configuration/dns/rule/)與 [DNS 規則動作](/configuration/dns/rule_action/)。

遷移方法參閱[將舊版特殊出站遷移至規則動作](/migration/#遷移舊版特殊出站到規則動作)、[將舊版入站欄位遷移至規則動作](/migration/#遷移舊版入站欄位到規則動作)與[將舊版 DNS 路由選項遷移至規則動作](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)。

**2**:

類似於 Surge 的預先比對。

具體而言，新的規則動作允許在連線建立前使用 TCP RST（針對 TCP 連線）和 ICMP 連接埠不可達訊息（針對 UDP 封包）拒絕連線，從而改善 TUN 的相容性。

參閱[規則動作](/configuration/route/rule_action/)。

**3**:

啟用 `gvisor` TUN 協定堆疊時，即使路由檢查已放行請求，只要出站連線建立失敗，就可以直接回覆 TCP RST，不需要先建立入站連線。

**4**:

DNS 路由動作中的路由選項不再視為已棄用，參閱 [DNS 路由動作](/configuration/dns/rule_action/)。

此外，現在也可以在路由動作中設定 `udp_disable_domain_unmapping` 和 `udp_connect`，參閱[路由動作](/configuration/route/rule_action/)。

**5**:

使用圖形介面用戶端時，可透過新的路由規則項比對網路類型（Wi-Fi、行動網路等）、網路是否按流量計費，以及是否啟用了低數據模式。

參閱[路由規則](/configuration/route/rule/)、[DNS 路由規則](/configuration/dns/rule/)與[無頭規則](/configuration/rule-set/headless-rule/)。

**6**:

類似於 Surge 的策略。

新增的選項允許使用多個網路介面建立連線、優先或僅使用某類介面，以及設定逾時後回退到其他介面的等待時間。

參閱[撥號欄位](/configuration/shared/dial/#network_strategy)、[規則動作](/configuration/route/rule_action/#network_strategy)與[路由](/configuration/route/#default_network_strategy)。

**7**:

參閱 [DNS](/configuration/dns/#cache_capacity)。

**8**:

參閱[規則動作](/configuration/route/rule_action/#override_address)與[將目標覆蓋欄位遷移至路由選項](/migration/#遷移-direct-出站中的目標位址覆寫欄位到路由欄位)。

**9**:

新的 WireGuard 端點整合了入站和出站功能，舊版出站將在 sing-box 1.13.0 中移除。

參閱[端點](/configuration/endpoint/)、[WireGuard 端點](/configuration/endpoint/wireguard/)與[將 WireGuard 出站遷移至端點](/migration/#遷移-wireguard-出站到端點)。

**10**:

WireGuard 出站和端點會在可用時自動啟用 GSO，參閱 [WireGuard 出站](/configuration/outbound/wireguard/#gso)。

TUN 已移除 GSO，參閱[已棄用功能清單](/deprecated/#tun-中的-gso-選項)。

**11**:

參閱[規則動作](/configuration/route/rule_action/#udp_timeout)。

**12**:

參閱 [Hysteria2](/configuration/inbound/hysteria2/#masquerade)。

**13**:

參閱 [Hysteria2](/configuration/outbound/hysteria2/)。

**14**:

設定了 `up_mbps` 和 `down_mbps` 時，`ignore_client_bandwidth` 的作用改為禁止用戶端使用 BBR 壅塞控制。

### 1.10.7

* 修正與改進

#### 1.11.0-beta.20

* 更新 Hysteria2 的 `ignore_client_bandwidth` 行為 **1**
* 修正與改進

**1**:

設定了 `up_mbps` 和 `down_mbps` 時，`ignore_client_bandwidth` 的作用改為禁止用戶端使用 BBR 壅塞控制。

參閱 [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth)。

#### 1.11.0-beta.17

* Hysteria2 新增連接埠跳躍支援 **1**
* 修正與改進

**1**:

參閱 [Hysteria2](/configuration/outbound/hysteria2/)。

#### 1.11.0-beta.14

* 允許將路由位址集和排除位址集新增到路由表 **1**
* 修正與改進

**1**:

未啟用 `auto_redirect` 時，直接將 `route[_exclude]_address_set` 新增至 TUN 路由（等同於 `route[_exclude]_address`）。

請注意，由於 Android VpnService 無法處理大量路由（DeadSystemException），此功能**在 Android 圖形介面用戶端上無法使用**，但在所有命令列用戶端與 Apple 平台上都能正常運作。

參閱 [route_address_set](/configuration/inbound/tun/#route_address_set) 和 [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)。

#### 1.11.0-beta.12

* 新增 `rule-set merge` 指令
* 修正與改進

#### 1.11.0-beta.3

* Hysteria2 新增更多偽裝選項 **1**
* 修正與改進

**1**:

參閱 [Hysteria2](/configuration/inbound/hysteria2/#masquerade)。

#### 1.11.0-alpha.25

* 將 quic-go 更新至 v0.48.2
* 修正與改進

#### 1.11.0-alpha.22

* 新增 UDP 逾時路由選項 **1**
* 修正與改進

**1**:

參閱[規則動作](/configuration/route/rule_action/#udp_timeout)。

#### 1.11.0-alpha.20

* WireGuard 新增 UDP GSO 支援
* 使 GSO 自適應 **1**

**1**:

WireGuard 出站和端點會在可用時自動啟用 GSO，參閱 [WireGuard 出站](/configuration/outbound/wireguard/#gso)。

TUN 已移除 GSO，參閱[已棄用功能清單](/deprecated/#tun-中的-gso-選項)。

#### 1.11.0-alpha.19

* 將 WireGuard 出站升級為端點 **1**
* 修正與改進

**1**:

新的 WireGuard 端點整合了入站和出站功能，舊版出站將在 sing-box 1.13.0 中移除。

參閱[端點](/configuration/endpoint/)、[WireGuard 端點](/configuration/endpoint/wireguard/)與[將 WireGuard 出站遷移至端點](/migration/#遷移-wireguard-出站到端點)。

### 1.10.2

* 新增棄用警告
* 修正 HTTP/mixed 入站代理 WebSocket 連線的問題
* 修正與改進

#### 1.11.0-alpha.18

* 修正與改進

#### 1.11.0-alpha.16

* 新增 DNS 選項 `cache_capacity` **1**
* 新增路由選項 `override_address` 和 `override_port` **2**
* 修正與改進

**1**:

參閱 [DNS](/configuration/dns/#cache_capacity)。

**2**:

參閱[規則動作](/configuration/route/rule_action/#override_address)與[將目標覆蓋欄位遷移至路由選項](/migration/#遷移-direct-出站中的目標位址覆寫欄位到路由欄位)。

#### 1.11.0-alpha.15

* 改進多網路撥號 **1**
* 修正與改進

**1**:

新增的選項允許靈活設定網路策略。

參閱[撥號欄位](/configuration/shared/dial/#network_strategy)、[規則動作](/configuration/route/rule_action/#network_strategy)與[路由](/configuration/route/#default_network_strategy)。

#### 1.11.0-alpha.14

* 新增多網路撥號 **1**
* 修正與改進

**1**:

類似於 Surge 的策略。

新增的選項允許使用多個網路介面建立連線、優先或僅使用某類介面，以及設定逾時後回退到其他介面的等待時間。

參閱[撥號欄位](/configuration/shared/dial/#network_strategy)、[規則動作](/configuration/route/rule_action/#network_strategy)與[路由](/configuration/route/#default_network_strategy)。

#### 1.11.0-alpha.13

* 修正與改進

#### 1.11.0-alpha.12

* 將路由選項合併至路由動作 **1**
* 新增 `network_type`、`network_is_expensive` 和 `network_is_constrainted` 規則項 **2**
* 修正與改進

**1**:

DNS 路由動作中的路由選項不再視為已棄用，參閱 [DNS 路由動作](/configuration/dns/rule_action/)。

此外，現在也可以在路由動作中設定 `udp_disable_domain_unmapping` 和 `udp_connect`，參閱[路由動作](/configuration/route/rule_action/)。

**2**:

使用圖形介面用戶端時，可透過新的路由規則項比對網路類型（Wi-Fi、行動網路等）、網路是否按流量計費，以及是否啟用了低數據模式。

參閱[路由規則](/configuration/route/rule/)、[DNS 路由規則](/configuration/dns/rule/)與[無頭規則](/configuration/rule-set/headless-rule/)。

#### 1.11.0-alpha.9

* 改進 TUN 相容性 **1**
* 修正與改進

**1**:

啟用 `gvisor` TUN 協定堆疊時，即使路由檢查已放行請求，只要出站連線建立失敗，就可以直接回覆 TCP RST，不需要先建立入站連線。

#### 1.11.0-alpha.7

* 引入規則動作 **1**

**1**:

新的規則動作取代了舊版入站欄位和特殊出站欄位，並可用於預先比對 **2**。

參閱[規則](/configuration/route/rule/)、[規則動作](/configuration/route/rule_action/)、[DNS 規則](/configuration/dns/rule/)與 [DNS 規則動作](/configuration/dns/rule_action/)。

遷移方法參閱[將舊版特殊出站遷移至規則動作](/migration/#遷移舊版特殊出站到規則動作)、[將舊版入站欄位遷移至規則動作](/migration/#遷移舊版入站欄位到規則動作)與[將舊版 DNS 路由選項遷移至規則動作](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)。

**2**:

類似於 Surge 的預先比對。

具體而言，新的規則動作允許在連線建立前使用 TCP RST（針對 TCP 連線）和 ICMP 連接埠不可達訊息（針對 UDP 封包）拒絕連線，從而改善 TUN 的相容性。

參閱[規則動作](/configuration/route/rule_action/)。

#### 1.11.0-alpha.6

* 將 quic-go 更新至 v0.48.1
* 修正 TUN 閘道器設定不正確的問題
* 修正與改進

#### 1.11.0-alpha.2

* 使用已棄用功能時發出警告
* 修正與改進

#### 1.11.0-alpha.1

* 將 quic-go 更新至 v0.48.0
* 修正與改進

### 1.10.1

* 修正與改進

### 1.10.0

自 1.9 以來的重要變更

* 引入自動重新導向 **1**
* 新增 AdGuard DNS Filter 支援 **2**
* 合併 TUN 位址欄位 **3**
* 為 `auto-route` 和 `auto-redirect` 新增自訂選項 **4**
* 停止支援 go1.18 和 go1.19 **5**
* JSON 設定現支援尾隨逗號
* 改進協定探測器 **6**
* 新增 `inline` 規則集類型 **7**
* Clash API 新增存取控制選項 **8**
* 新增 DNS 位址過濾規則項 `rule_set_ip_cidr_accept_empty` **9**
* 本機規則集新增自動重新載入支援
* 更新 fsnotify 的使用方式 **10**
* `rule-set match` 指令新增 IP 位址支援
* 新增 `rule-set decompile` 指令
* 新增規則項 `process_path_regex`
* 將 uTLS 更新至 v1.6.7 **11**
* 最佳化規則集的記憶體用量 **12**

**1**:

新增的自動重新導向功能允許 TUN 自動設定連線重新導向，以提升代理效能。

啟用自動重新導向後，新增的路由位址集選項可將指定規則集中的目標 IP CIDR 規則自動設定到防火牆。

可讓指定的目標或指定範圍以外的目標繞過 sing-box 路由，以獲得更好的效能（例如在路由器上保留直連流量的硬體卸載功能）。

參閱 [TUN](/configuration/inbound/tun)。

**2**:

有了這項新功能，不需要安裝 AdGuard Home 即可在 sing-box 中使用 AdGuard DNS Filter 清單。

參閱 [AdGuard DNS Filter](/configuration/rule-set/adguard/)。

**3**:

參閱[遷移指南](/migration/#tun-位址欄位已合併)。

**4**:

參閱 [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)、[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)、[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) 和 [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)。

**5**:

由於維護不易，編譯 sing-box 1.10.0 至少需要 Go 1.20。

**6**:

新增 BitTorrent、DTLS、RDP 和 SSH 協定探測器。

QUIC 探測器現可從 Chromium 請求中正確提取伺服器名稱，並辨識常見的 QUIC 用戶端，包括 Chromium、Safari、Firefox 和 quic-go（包括偽裝為 Chrome 的 uquic）。

**7**:

[規則集](/configuration/rule-set/)新增 inline 類型，並將其設為預設類型。可直接編寫無頭規則，不需要建立規則集檔案。

**8**:

使用新增的存取控制選項，既可允許 Clash 面板存取區域網路中的 Clash API，也可手動指定允許存取 API 的網站，不需要向所有網站開放。

參閱 [Clash API](/configuration/experimental/clash-api/)。

**9**:

參閱 [DNS 規則](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)。

**10**:

sing-box 現已正確使用 fsnotify。在目標檔案被刪除或透過重新命名（例如 `mv`）重新建立時，仍會繼續監看。

此更改影響所有支援重新載入的路徑選項，包括 `tls.certificate_path`、`tls.key_path`、`tls.ech.key_path` 和 `rule_set.path`。

**11**:

部分舊版 Chrome 指紋已移除，將回退至 chrome，參閱 [uTLS](/configuration/shared/tls#utls)。

**12**:

參閱[原始檔格式](/configuration/rule-set/source-format/#version)。

### 1.9.7

* 修正與改進

#### 1.10.0-beta.11

* 將 uTLS 更新至 v1.6.7 **1**

**1**:

部分舊版 Chrome 指紋已移除，將回退至 chrome，參閱 [uTLS](/configuration/shared/tls#utls)。

#### 1.10.0-beta.10

* 新增規則項 `process_path_regex`
* 修正與改進

_macOS 獨立版 sing-box（>=1.9.5 且 <1.10.0-beta.11）現在可能會在沒有任何提示的情況下啟動失敗。需要手動授予系統延伸功能**完整磁碟存取權**才能啟動，可能是因為 Apple 更改了安全策略。我們將在後續版本中向使用者提示此事。_

### 1.9.6

* 修正與改進

### 1.9.5

* 將 quic-go 更新至 v0.47.0
* 修正直連撥號器未解析網域的問題
* 修正取得到空的 DNS 快取時未傳回錯誤的問題
* 修正使用 go1.23 建置的問題
* 修正流協定探測器
* 修正 Clash API 的重新導向錯誤
* 修正 WireGuard 事件通道洩漏
* 修正快取連線導致讀取截止時間失效的問題
* 修正 Windows 將已中斷的介面選為預設介面的問題
* 更新 Apple 平台用戶端的套件識別碼 **1**

**1**:

參閱[遷移指南](/migration/#apple-平台用戶端的-bundle-identifier-更新)。

我們仍在努力讓所有 sing-box App 重新上架 App Store，預計一週內完成（目前已可在 App Store 下載 SFI，其他 App 可透過 TestFlight 取得）。

#### 1.10.0-beta.8

* 修正與改進

_在一位網友的幫助下，我們正在讓 sing-box App 重新上架 App Store，預計一個月內完成（目前已可透過 TestFlight 取得）。_

#### 1.10.0-beta.7

* 將 quic-go 更新至 v0.47.0
* 修正與改進

#### 1.10.0-beta.6

* 新增 RDP 協定探測器
* 修正與改進

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) 新增 PNA 支援
* 修正與改進

#### 1.10.0-beta.3

* 新增 SSH 協定探測器
* 修正與改進

#### 1.10.0-beta.2

* 使用 go1.23 建置
* 修正與改進

### 1.9.4

* 將 quic-go 更新至 v0.46.0
* 更新 Hysteria2 的 BBR 壅塞控制
* 根據網域策略過濾 HTTPS 記錄中的 ipv4hint/ipv6hint
* 修正 Android 上使用處理程序規則時當機的問題
* 修正位址過濾規則錯誤接受非 IP 查詢的問題
* 修正 Shadowsocks AEAD 多使用者入站的 UDP 伺服器
* 修正 V2Ray QUIC 傳輸層的預設應用層協定清單
* 修正連接埠範圍設定選項預設結束值不正確的問題
* 修正 V2Ray 傳輸層的重設問題
* 修正為 `domain_suffix` 產生規則集時出現重複鍵導致的 panic
* 修正探測協定時的 UDP 連線洩漏
* 修正與改進

_由於我們的 Apple 開發者帳號出現問題，Apple 平台上的 sing-box App 暫時無法下載或更新。如果你的公司或組織願意幫助我們重新上架 App Store，請[聯絡我們](mailto:contact@sagernet.org)。_

#### 1.10.0-alpha.29

* 將 quic-go 更新至 v0.46.0
* 修正與改進

#### 1.10.0-alpha.25

* 新增 AdGuard DNS Filter 支援 **1**

**1**:

有了這項新功能，不需要安裝 AdGuard Home 即可在 sing-box 中使用 AdGuard DNS Filter 清單。

參閱 [AdGuard DNS Filter](/configuration/rule-set/adguard/)。

#### 1.10.0-alpha.23

* QUIC 探測器新增 Chromium 支援
* QUIC 探測器新增用戶端類型辨識支援 **1**
* 修正與改進

**1**:

QUIC 探測器現可從 Chromium 請求中正確提取伺服器名稱，並辨識常見的 QUIC 用戶端，包括 Chromium、Safari、Firefox 和 quic-go（包括偽裝為 Chrome 的 uquic）。

參閱[協定探測](/configuration/route/sniff/)與[路由規則](/configuration/route/rule/#client)。

#### 1.10.0-alpha.22

* 最佳化規則集的記憶體用量 **1**
* 修正與改進

**1**:

參閱[原始檔格式](/configuration/rule-set/source-format/#version)。

#### 1.10.0-alpha.20

* 新增 DTLS 協定探測器
* 修正與改進

#### 1.10.0-alpha.19

* 新增 `rule-set decompile` 指令
* `rule-set match` 指令新增 IP 位址支援
* 修正與改進

#### 1.10.0-alpha.18

* 新增 `inline` 規則集類型 **1**
* 本機規則集新增自動重新載入支援
* 更新 fsnotify 的使用方式 **2**
* 修正與改進

**1**:

[規則集](/configuration/rule-set/)新增 inline 類型，並將其設為預設類型。可直接編寫無頭規則，不需要建立規則集檔案。

**2**:

sing-box 現已正確使用 fsnotify。在目標檔案被刪除或透過重新命名（例如 `mv`）重新建立時，仍會繼續監看。

此更改影響所有支援重新載入的路徑選項，包括 `tls.certificate_path`、`tls.key_path`、`tls.ech.key_path` 和 `rule_set.path`。

#### 1.10.0-alpha.17

* 一些較為混亂的改動 **1**
* 重新命名 `rule_set_ipcidr_match_source` 規則項 **2**
* 新增 DNS 位址過濾規則項 `rule_set_ip_cidr_accept_empty` **3**
* 將 quic-go 更新至 v0.45.1
* 修正與改進

**1**:

此版本可能存在功能異常，請踴躍回報遇到的問題。

**2**:

路由和 DNS 規則項 `rule_set_ipcidr_match_source` 已更名為 `rule_set_ip_cidr_match_source`，舊名稱將在 sing-box 1.11.0 中移除。

**3**:

參閱 [DNS 規則](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)。

#### 1.10.0-alpha.16

* 為 `auto-route` 和 `auto-redirect` 新增自訂選項 **1**
* 修正與改進

**1**:

參閱 [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)、[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)、[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) 和 [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)。

#### 1.10.0-alpha.13

* 合併 TUN 位址欄位 **1**
* 自動重新導向新增路由位址集支援 **2**

**1**:

參閱[遷移指南](/migration/#tun-位址欄位已合併)。

**2**:

此功能可將指定規則集中的目標 IP CIDR 規則自動設定到防火牆。

可讓指定的目標或指定範圍以外的目標繞過 sing-box 路由，以獲得更好的效能（例如在路由器上保留直連流量的硬體卸載功能）。

參閱 [route_address_set](/configuration/inbound/tun/#route_address_set) 和 [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)。

#### 1.10.0-alpha.12

* 修正自動重新導向未正確設定 nftables forward 鏈的問題
* 修正與改進

### 1.9.3

* 修正與改進

#### 1.10.0-alpha.10

* 修正與改進

### 1.9.2

* 修正與改進

#### 1.10.0-alpha.8

* 停止支援 go1.18 和 go1.19 **1**
* 將 quic-go 更新至 v0.45.0
* 更新 Hysteria2 的 BBR 壅塞控制
* 修正與改進

**1**:

由於維護不易，編譯 sing-box 1.10.0 至少需要 Go 1.20。

### 1.9.1

* 修正與改進

#### 1.10.0-alpha.7

* 修正與改進

#### 1.10.0-alpha.5

* 改進自動重新導向 **1**

**1**:

新增 nftables 支援和 DNS 劫持功能。

同時啟用 `auto_route` 和 `auto_redirect` 的 TUN 入站現在**不需要人工干預**即可在路由器上正常運作。

#### 1.10.0-alpha.4

* 修正自動重新導向 **1**
* 改進 Linux 上的自動路由 **2**

**1**:

同時啟用 `auto_route` 和 `auto_redirect` 的 TUN 入站現在可以在路由器上正常運作。

**2**:

同時啟用 `auto_route` 和 `strict_route` 的 TUN 入站現在可以在路由器和伺服器上正常運作，但需要更新 [exclude_interface](/configuration/inbound/tun/#exclude_interface) 的用法。

#### 1.10.0-alpha.2

* 將自動重新導向移至 TUN **1**
* 修正與改進

**1**:

新增 Linux 支援。

參閱 [TUN](/configuration/inbound/tun/#auto_redirect)。

#### 1.10.0-alpha.1

* JSON 設定現支援尾隨逗號
* 為 Android 新增簡易自動重新導向功能 **1**
* 新增 BitTorrent 協定探測器 **2**

**1**:

現在可以在 sing-box Android 用戶端中使用 redirect 入站，並透過 su 自動設定 IPv4 TCP 重新導向。

有些使用者一直認定 redirect 比系統 HTTP 代理更省電，這項功能或許能緩解他們的執念。

參閱 [Redirect](/configuration/inbound/redirect/)。

**2**:

參閱[協定探測](/configuration/route/sniff/)。

### 1.9.0

* 修正與改進

自 1.8 以來的重要變更

* 更新 `domain_suffix` 的行為 **1**
* 更新 Windows 上的 `process_path` 格式 **2**
* 新增位址過濾 DNS 規則項 **3**
* 新增對 `client-subnet` DNS 選項的支援 **4**
* 新增被拒絕的 DNS 回應快取支援 **5**
* 新增平台 HTTP 代理選項 `bypass_domain` 和 `search_domain` **6**
* 補齊 DNS 規則中缺失的 `rule_set_ipcidr_match_source` 規則項 **7**
* 處理 Windows 電源事件
* 停用 `dns.independent_cache` 時，始終停用 FakeIP DNS 傳輸的快取
* 改進 DNS 截斷行為
* 更新 Hysteria 協定
* 將 quic-go 更新至 v0.43.1
* 將 gVisor 更新至 20240422.0
* 緩解 TunnelVision 攻擊 **8**

**1**:

參閱[遷移指南](/migration/#domain_suffix-行為更新)。

**2**:

參閱[遷移指南](/migration/#windows-上-process_path-格式的更新)。

**3**:

新的 DNS 功能允許透過 **DNS 洩漏**更精確地讓中國網站繞過代理。使用此方法時，請勿使用明文本機 DNS。

參閱[舊版位址過濾欄位](/configuration/dns/rule#舊版位址篩選欄位)。

已更新[用戶端範例](/manual/proxy/client#中國使用者的流量分流用法)。

**4**:

參閱 [DNS](/configuration/dns)、[DNS 伺服器](/configuration/dns/server)與 [DNS 規則](/configuration/dns/rule)。

得益於此功能，`alpha.1` 中提到的場景不再洩漏 DNS 請求，因此已更新[用戶端範例](/manual/proxy/client#中國使用者的流量分流用法)。

**5**:

此功能允許快取[舊版位址過濾欄位](/configuration/dns/rule/#舊版位址篩選欄位)的檢查結果，直至過期。

**6**:

參閱 [TUN](/configuration/inbound/tun) 入站。

**7**:

參閱 [DNS 規則](/configuration/dns/rule/)。

**8**:

參閱 [TunnelVision](/manual/misc/tunnelvision)。

#### 1.9.0-rc.22

* 修正與改進

#### 1.9.0-rc.20

* Linux 自動路由優先使用 `*_route_address`
* 修正 Darwin 自動路由中的 `*_route_address`

#### 1.8.14

* 修正 Hysteria2 的 panic
* 修正與改進

#### 1.9.0-rc.18

* EDNS0 用戶端子網選項新增自訂前綴支援
* 修正 Hysteria2 當機問題
* 修正 `store_rdrc` 損毀的問題
* 將 quic-go 更新至 v0.43.1
* 修正與改進

#### 1.9.0-rc.16

* 緩解 TunnelVision 攻擊 **1**
* 修正與改進

**1**:

參閱 [TunnelVision](/manual/misc/tunnelvision)。

#### 1.9.0-rc.15

* 修正與改進

#### 1.8.13

* 修正 FakeIP 映射
* 修正與改進

#### 1.9.0-rc.14

* 修正與改進

#### 1.9.0-rc.13

* 更新 Hysteria 協定
* 將 quic-go 更新至 v0.43.0
* 將 gVisor 更新至 20240422.0
* 修正與改進

#### 1.8.12

* 現已提供官方 APT 和 DNF 套件庫 **1**
* 修正 QUIC 相關協定的封包 MTU 設定
* 修正與改進

**1**:

套件庫包含穩定版和測試版，參閱 <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* 修正與改進

#### 1.8.11

* 修正與改進

#### 1.8.10

* 修正與改進

#### 1.9.0-beta.17

* 將 `quic-go` 更新至 v0.42.0
* 修正與改進

#### 1.9.0-beta.16

* 修正與改進

_Apple 暫時阻擋了我們透過 TestFlight 分發 App（可能是測試版本過多）。目前無法加入測試、安裝或更新 sing-box 測試版 App，請耐心等待處理。_

#### 1.9.0-beta.14

* 將 gVisor 更新至 20240212.0-65-g71212d503
* 修正與改進

#### 1.8.9

* 修正與改進

#### 1.8.8

* 修正與改進

#### 1.9.0-beta.7

* 修正與改進

#### 1.9.0-beta.6

* 修正位址過濾 DNS 規則項 **1**
* 修正 DNS 出站傳回錯誤資料的問題
* 修正與改進

**1**:

修正了位址過濾 DNS 規則在某些情況下錯誤拒絕回應的問題。如果已啟用 `store_rdrc` 儲存結果，請考慮清空快取檔案。

#### 1.8.7

* 修正與改進

#### 1.9.0-alpha.15

* 修正與改進

#### 1.9.0-alpha.14

* 改進 DNS 截斷行為
* 修正與改進

#### 1.9.0-alpha.13

* 修正與改進

#### 1.8.6

* 修正與改進

#### 1.9.0-alpha.12

* 處理 Windows 電源事件
* 停用 `dns.independent_cache` 時，始終停用 FakeIP DNS 傳輸的快取
* 修正與改進

#### 1.9.0-alpha.11

* 補齊 DNS 規則中缺失的 `rule_set_ipcidr_match_source` 規則項 **1**
* 修正與改進

**1**:

參閱 [DNS 規則](/configuration/dns/rule/)。

#### 1.9.0-alpha.10

* 新增平台 HTTP 代理選項 `bypass_domain` 和 `search_domain` **1**
* 修正與改進

**1**:

參閱 [TUN](/configuration/inbound/tun) 入站。

#### 1.9.0-alpha.8

* 新增被拒絕的 DNS 回應快取支援 **1**
* 修正與改進

**1**:

此功能允許快取[舊版位址過濾欄位](/configuration/dns/rule/#舊版位址篩選欄位)的檢查結果，直至過期。

#### 1.9.0-alpha.7

* 將 gVisor 更新至 20240206.0
* 修正與改進

#### 1.9.0-alpha.6

* 修正與改進

#### 1.9.0-alpha.3

* 將 `quic-go` 更新至 v0.41.0
* 修正與改進

#### 1.9.0-alpha.2

* 新增對 `client-subnet` DNS 選項的支援 **1**
* 修正與改進

**1**:

參閱 [DNS](/configuration/dns)、[DNS 伺服器](/configuration/dns/server)與 [DNS 規則](/configuration/dns/rule)。

得益於此功能，`alpha.1` 中提到的場景不再洩漏 DNS 請求，因此已更新[用戶端範例](/manual/proxy/client#中國使用者的流量分流用法)。

#### 1.9.0-alpha.1

* 更新 `domain_suffix` 的行為 **1**
* 更新 Windows 上的 `process_path` 格式 **2**
* 新增位址過濾 DNS 規則項 **3**

**1**:

參閱[遷移指南](/migration/#domain_suffix-行為更新)。

**2**:

參閱[遷移指南](/migration/#windows-上-process_path-格式的更新)。

**3**:

新的 DNS 功能允許透過 **DNS 洩漏**更精確地讓中國網站繞過代理。使用此方法時，請勿使用明文本機 DNS。

參閱[舊版位址過濾欄位](/configuration/dns/rule#舊版位址篩選欄位)。

已更新[用戶端範例](/manual/proxy/client#中國使用者的流量分流用法)。

#### 1.8.5

* 修正與改進

#### 1.8.4

* 修正與改進

#### 1.8.2

* 修正與改進

#### 1.8.1

* 修正與改進

### 1.8.0

* 修正與改進

自 1.7 以來的重要變更

* 將快取檔案從 Clash API 遷移至獨立選項 **1**
* 引入[規則集](/configuration/rule-set/) **2**
* 新增 `sing-box geoip`、`sing-box geosite` 和 `sing-box rule-set` 指令 **3**
* 允許嵌套邏輯規則 **4**
* 將 `source_ip_is_private` 和 `ip_is_private` 獨立為規則項 **5**
* 在 JSON 解碼錯誤訊息中新增上下文 **6**
* 拒絕內部 FakeIP 查詢 **7**
* TUN 和 WireGuard 系統介面新增 GSO 支援 **8**
* URLTest 出站新增 `idle_timeout` 選項 **9**
* 新增簡單的回環偵測
* 最佳化閒置連線的記憶體用量
* 將 uTLS 更新至 1.5.4 **10**
* 更新依賴 **11**

**1**:

參閱[快取檔案](/configuration/experimental/cache-file/)與[遷移指南](/migration/#將快取檔案從-clash-api-遷移到獨立選項)。

**2**:

規則集是一組獨立的規則，可編譯為二進位檔案以提升效能。與舊版 GeoIP 和 Geosite 資源相比，規則集能包含更多類型的規則，載入更快，記憶體用量更低，還能自動更新。

參閱[路由#rule_set](/configuration/route/#rule_set)、[路由規則](/configuration/route/rule/)、[DNS 規則](/configuration/dns/rule/)、[規則集](/configuration/rule-set/)、[原始檔格式](/configuration/rule-set/source-format/)與[無頭規則](/configuration/rule-set/headless-rule/)。

GEO 資源的遷移方法參閱[將 GeoIP 遷移至規則集](/migration/#遷移-geoip-到規則集)與[將 Geosite 遷移至規則集](/migration/#遷移-geosite-到規則集)。

**3**:

新指令可管理 GeoIP、Geosite 和規則集資源，並幫助將 GEO 資源遷移至規則集。

**4**:

路由規則、DNS 規則和新的無頭規則中的邏輯規則現允許嵌套其他邏輯規則。

**5**:

GeoIP 中從來沒有 `private` 這個國家代碼，該功能實際由 V2Ray 在內部實作。由於 GeoIP 已棄用，我們將此規則獨立出來，參閱[遷移指南](/migration/#遷移-geoip-到規則集)。

**6**:

JSON 解析錯誤現在會包含目前鍵的路徑。僅在使用 Go 1.21 或更高版本編譯時生效。

**7**:

所有內部 DNS 查詢現在都會跳過 `server` 類型為 `fakeip` 的 DNS 規則，預設 DNS 伺服器也不能再設為 `fakeip`。

此更改旨在阻擋錯誤用法，通常不需要採取任何操作。

**8**:

參閱 [TUN](/configuration/inbound/tun/) 入站和 [WireGuard](/configuration/outbound/wireguard/) 出站。

**9**:

URLTest 閒置一段時間後，會暫停定時延遲測試。

**10**:

新增了一些[指紋](/configuration/shared/tls#utls)。此外，從該版本起，uTLS 至少需要 Go 1.20。

**11**:

將 `cloudflare-tls`、`gomobile`、`smux`、`tfo-go` 和 `wireguard-go` 更新至最新版本，將 `quic-go` 更新至 `0.40.1`，將 `gvisor` 更新至 `20231204.0`

#### 1.8.0-rc.11

* 修正與改進

#### 1.7.8

* 修正與改進

#### 1.8.0-rc.10

* 修正與改進

#### 1.7.7

* 修正 V2Ray 傳輸層的 `path` 驗證行為 **1**
* 修正與改進

**1**:

參閱 [V2Ray 傳輸層](/configuration/shared/v2ray-transport/)。

#### 1.8.0-rc.7

* 修正與改進

#### 1.8.0-rc.3

* 修正 V2Ray 傳輸層的 `path` 驗證行為 **1**
* 修正與改進

**1**:

參閱 [V2Ray 傳輸層](/configuration/shared/v2ray-transport/)。

#### 1.7.6

* 修正與改進

#### 1.8.0-rc.1

* 修正與改進

#### 1.8.0-beta.9

* 新增簡單的回環偵測
* 修正與改進

#### 1.7.5

* 修正與改進

#### 1.8.0-alpha.17

* TUN 和 WireGuard 系統介面新增 GSO 支援 **1**
* 將 uTLS 更新至 1.5.4 **2**
* 更新依賴 **3**
* 修正與改進

**1**:

參閱 [TUN](/configuration/inbound/tun/) 入站和 [WireGuard](/configuration/outbound/wireguard/) 出站。

**2**:

新增了一些[指紋](/configuration/shared/tls#utls)。此外，從該版本起，uTLS 至少需要 Go 1.20。

**3**:

將 `cloudflare-tls`、`gomobile`、`smux`、`tfo-go` 和 `wireguard-go` 更新至最新版本，將 `gvisor` 更新至 `20231204.0`

這可能導致某些功能出問題，祝你好運！

#### 1.7.4

* 修正與改進

_由於等待時間過長，此版本不再等待 Apple App Store 審核通過後才發布，因此 Apple 平台上的更新會延遲。_

#### 1.8.0-alpha.16

* 修正與改進

#### 1.8.0-alpha.15

* 一些較為混亂的改動 **1**
* 修正與改進

**1**:

此項改動旨在最佳化閒置連線的記憶體用量，可能對以下協定生效。

| 協定 | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP 代理伺服器 | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| 多工 | ✗ | ✓ |
| 普通 TLS（未使用額外子協定的 Trojan/VLESS） | ✓ | /                |
| 其他協定 | ✗ | ✗ |

與此同時，任何現有功能都可能出現異常，請積極回報此版本中遇到的問題。

#### 1.8.0-alpha.13

* 修正與改進

#### 1.8.0-alpha.10

* URLTest 出站新增 `idle_timeout` 選項 **1**
* 修正與改進

**1**:

URLTest 閒置一段時間後，會暫停定時延遲測試。

#### 1.7.2

* 修正與改進

#### 1.8.0-alpha.8

* 在 JSON 解碼錯誤訊息中新增上下文 **1**
* 拒絕內部 FakeIP 查詢 **2**
* 修正與改進

**1**:

JSON 解析錯誤現在會包含目前鍵的路徑。僅在使用 Go 1.21 或更高版本編譯時生效。

**2**:

所有內部 DNS 查詢現在都會跳過 `server` 類型為 `fakeip` 的 DNS 規則，預設 DNS 伺服器也不能再設為 `fakeip`。

此更改旨在阻擋錯誤用法，通常不需要採取任何操作。

#### 1.8.0-alpha.7

* 修正與改進

#### 1.7.1

* 修正與改進

#### 1.8.0-alpha.6

* 修正規則集的比對邏輯 **1**
* 修正與改進

**1**:

從邏輯上看，`rule_set` 規則項中的規則現在可視為已合併至引用規則集的規則中，不再完全按照邏輯與進行比對。

#### 1.8.0-alpha.5

* 平行初始化規則集
* 將 `source_ip_is_private` 和 `ip_is_private` 獨立為規則項 **1**

**1**:

GeoIP 中從來沒有 `private` 這個國家代碼，該功能實際由 V2Ray 在內部實作。由於 GeoIP 已棄用，我們將此規則獨立出來，參閱[遷移指南](/migration/#遷移-geoip-到規則集)。

#### 1.8.0-alpha.1

* 將快取檔案從 Clash API 遷移至獨立選項 **1**
* 引入[規則集](/configuration/rule-set/) **2**
* 新增 `sing-box geoip`、`sing-box geosite` 和 `sing-box rule-set` 指令 **3**
* 允許嵌套邏輯規則 **4**

**1**:

參閱[快取檔案](/configuration/experimental/cache-file/)與[遷移指南](/migration/#將快取檔案從-clash-api-遷移到獨立選項)。

**2**:

規則集是一組獨立的規則，可編譯為二進位檔案以提升效能。與舊版 GeoIP 和 Geosite 資源相比，規則集能包含更多類型的規則，載入更快，記憶體用量更低，還能自動更新。

參閱[路由#rule_set](/configuration/route/#rule_set)、[路由規則](/configuration/route/rule/)、[DNS 規則](/configuration/dns/rule/)、[規則集](/configuration/rule-set/)、[原始檔格式](/configuration/rule-set/source-format/)與[無頭規則](/configuration/rule-set/headless-rule/)。

GEO 資源的遷移方法參閱[將 GeoIP 遷移至規則集](/migration/#遷移-geoip-到規則集)與[將 Geosite 遷移至規則集](/migration/#遷移-geosite-到規則集)。

**3**:

新指令可管理 GeoIP、Geosite 和規則集資源，並幫助將 GEO 資源遷移至規則集。

**4**:

路由規則、DNS 規則和新的無頭規則中的邏輯規則現允許嵌套其他邏輯規則。

### 1.7.0

* 修正與改進

自 1.6 以來的重要變更

* 為 TUN 入站新增[排除路由支援](/configuration/inbound/tun/)
* 新增 `udp_disable_domain_unmapping` [入站監聽選項](/configuration/shared/listen/) **1**
* 新增 [HTTPUpgrade V2Ray 傳輸層](/configuration/shared/v2ray-transport/#httpupgrade)支援 **2**
* 將多工和 UoT 伺服器遷移至入站 **3**
* 多工新增 TCP Brutal 支援 **4**
* 新增 `wifi_ssid` 和 `wifi_bssid` 路由規則及 DNS 規則 **5**
* 將 quic-go 更新至 v0.40.0
* 將 gVisor 更新至 20231113.0

**1**:

啟用後，對於目標為網域的 UDP 代理請求，回應中將使用封包的原始位址，不再使用映射後的網域。

此選項用於相容無法接收以網域為位址的 UDP 封包的用戶端，例如 Surge。

**2**:

此功能由 V2Ray 5.10.0 引入。

新的 HTTPUpgrade 傳輸層比 WebSocket 效能更好，也更適合濫用 CDN。

**3**:

從 1.7.0 開始，多工不再預設啟用，需要在入站選項中明確啟用。

**4**

在 TCP 中使用 Hysteria Brutal 壅塞控制演算法。需要在 Linux 伺服器上安裝核心模組，詳見 [TCP Brutal](/configuration/shared/tcp-brutal/)。

**5**:

僅支援 Android 和 Apple 平台上的圖形介面用戶端。

#### 1.7.0-rc.3

* 修正與改進

#### 1.6.7

* 在 macOS 獨立版圖形介面用戶端中新增解除安裝系統延伸功能的按鈕
* 修正 TUIC/Hysteria2 入站缺少 UDP 使用者上下文的問題
* 修正與改進

#### 1.7.0-rc.2

* 修正 TUIC/Hysteria2 入站缺少 UDP 使用者上下文的問題
* 在 macOS 獨立版圖形介面用戶端中新增解除安裝系統延伸功能的按鈕

#### 1.6.6

* 修正與改進

#### 1.7.0-rc.1

* 修正與改進

#### 1.7.0-beta.5

* 將 gVisor 更新至 20231113.0
* 修正與改進

#### 1.7.0-beta.4

* 新增 `wifi_ssid` 和 `wifi_bssid` 路由規則及 DNS 規則 **1**
* 修正與改進

**1**:

僅支援 Android 和 Apple 平台上的圖形介面用戶端。

#### 1.7.0-beta.3

* 修正 TTL 為零時被錯誤重設的問題
* 修正與改進

#### 1.6.5

* 修正 TUIC 入站驗證失敗時當機的問題
* 修正與改進

#### 1.7.0-beta.2

* 修正 TUIC 入站驗證失敗時當機的問題
* 將 quic-go 更新至 v0.40.0
* 修正與改進

#### 1.6.4

* 修正與改進

#### 1.7.0-beta.1

* 修正與改進

#### 1.6.3

* 修正 iOS 和 Android 的設定檔自動更新功能
* 修正與改進

#### 1.7.0-alpha.11

* 修正 iOS 和 Android 的設定檔自動更新功能
* 修正與改進

#### 1.7.0-alpha.10

* 修正 tcp-brutal 無法與 TLS 配合使用的問題
* 修正 Android 用戶端在某些情況下無法關閉的問題
* 修正與改進

#### 1.6.2

* 修正與改進

#### 1.6.1

* 我們的 [Android 用戶端](/clients/android/)現已上架 Google Play 商店 ▶️
* 修正與改進

#### 1.7.0-alpha.6

* 修正與改進

#### 1.7.0-alpha.4

* 將多工和 UoT 伺服器遷移至入站 **1**
* 多工新增 TCP Brutal 支援 **2**

**1**:

從 1.7.0 開始，多工不再預設啟用，需要在入站選項中明確啟用。

**2**

在 TCP 中使用 Hysteria Brutal 壅塞控制演算法。需要在 Linux 伺服器上安裝核心模組，詳見 [TCP Brutal](/configuration/shared/tcp-brutal/)。

#### 1.7.0-alpha.3

* 新增 [HTTPUpgrade V2Ray 傳輸層](/configuration/shared/v2ray-transport/#httpupgrade)支援 **1**
* 修正與改進

**1**:

此功能由 V2Ray 5.10.0 引入。

新的 HTTPUpgrade 傳輸層比 WebSocket 效能更好，也更適合濫用 CDN。

### 1.6.0

* 修正與改進

自 1.5 以來的重要變更

* 我們的 [Apple tvOS 用戶端](/clients/apple/)現已上架 App Store 🍎
* 更新 TUIC 和 Hysteria2 的 BBR 壅塞控制 **1**
* 更新 Hysteria2 的 Brutal 壅塞控制
* Hysteria2 新增 `brutal_debug` 選項
* 更新舊版 Hysteria 協定 **2**
* 新增產生 TLS 自我簽署憑證與金鑰對的指令
* 按約定移除[已棄用的功能](/deprecated/)

**1**:

現有的 Go 語言 BBR 壅塞控制實作均未經過審查或單元測試。本次更新旨在解決舊實作的多次傳送問題，也可能引入新問題。

**2**

經與原作者討論，已更新舊版協定（Hysteria 1）的 Brutal 壅塞控制和 QUIC 協定參數，使之與 Hysteria 2 一致

#### 1.7.0-alpha.2

* 修正 1.7.0-alpha.1 引入的問題

#### 1.7.0-alpha.1

* 為 TUN 入站新增[排除路由支援](/configuration/inbound/tun/)
* 新增 `udp_disable_domain_unmapping` [入站監聽選項](/configuration/shared/listen/) **1**
* 修正與改進

**1**:

啟用後，對於目標為網域的 UDP 代理請求，回應中將使用封包的原始位址，不再使用映射後的網域。

此選項用於相容無法接收以網域為位址的 UDP 封包的用戶端，例如 Surge。

#### 1.5.5

* 修正 Linux 上 IPv6 的 `auto_route` **1**
* 為舊版 Windows 和 macOS 系統新增相容建置 **2**
* 修正與改進

**1**:

啟用 `auto_route` 並停用 `strict_route` 時，現在可以從外部 IPv6 位址存取該裝置。

**2**:

使用 Go 1.20 建置。這是最後一個可在 Windows 7、Windows 8、Windows Server 2008、Windows Server 2012、macOS 10.13 High Sierra 和 macOS 10.14 Mojave 上執行的 Go 版本。

#### 1.6.0-rc.4

* 修正與改進

#### 1.6.0-rc.1

* 為舊版 Windows 和 macOS 系統新增相容建置 **1**
* 修正與改進

**1**:

使用 Go 1.20 建置。這是最後一個可在 Windows 7、Windows 8、Windows Server 2008、Windows Server 2012、macOS 10.13 High Sierra 和 macOS 10.14 Mojave 上執行的 Go 版本。

#### 1.6.0-beta.4

* 修正 Linux 上 IPv6 的 `auto_route` **1**
* 修正與改進

**1**:

啟用 `auto_route` 並停用 `strict_route` 時，現在可以從外部 IPv6 位址存取該裝置。

#### 1.5.4

* 修正 arm32 裝置上 Clash 快取導致的當機
* 修正與改進

#### 1.6.0-beta.3

* 更新舊版 Hysteria 協定 **1**
* 修正與改進

**1**

經與原作者討論，已更新舊版協定（Hysteria 1）的 Brutal 壅塞控制和 QUIC 協定參數，使之與 Hysteria 2 一致

#### 1.6.0-beta.2

* 新增產生 TLS 自我簽署憑證與金鑰對的指令
* 更新 Hysteria2 的 Brutal 壅塞控制
* 修正 arm32 裝置上 Clash 快取導致的當機
* 將 golang.org/x/net 更新至 v0.17.0
* 修正與改進

#### 1.6.0-beta.3

* 更新舊版 Hysteria 協定 **1**
* 修正與改進

**1**

經與原作者討論，已更新舊版協定（Hysteria 1）的 Brutal 壅塞控制和 QUIC 協定參數，使之與 Hysteria 2 一致

#### 1.6.0-beta.2

* 新增產生 TLS 自我簽署憑證與金鑰對的指令
* 更新 Hysteria2 的 Brutal 壅塞控制
* 修正 arm32 裝置上 Clash 快取導致的當機
* 將 golang.org/x/net 更新至 v0.17.0
* 修正與改進

#### 1.5.3

* 修正與 Android 14 的相容性問題
* 修正與改進

#### 1.6.0-beta.1

* 修正與改進

#### 1.6.0-alpha.5

* 修正與 Android 14 的相容性問題
* 更新 TUIC 和 Hysteria2 的 BBR 壅塞控制 **1**
* 修正與改進

**1**:

現有的 Go 語言 BBR 壅塞控制實作均未經過審查或單元測試。本次更新旨在修正 1.6.0-alpha.1 引入的新實作中的記憶體洩漏，也可能引入新問題。

#### 1.6.0-alpha.4

* Hysteria2 新增 `brutal_debug` 選項
* 修正與改進

#### 1.5.2

* 我們的 [Apple tvOS 用戶端](/clients/apple/)現已上架 App Store 🍎
* 修正與改進

#### 1.6.0-alpha.3

* 修正與改進

#### 1.6.0-alpha.2

* 修正與改進

#### 1.5.1

* 修正與改進

#### 1.6.0-alpha.1

* 更新 TUIC 和 Hysteria2 的 BBR 壅塞控制 **1**
* 將 quic-go 更新至 v0.39.0
* 將 gVisor 更新至 20230814.0
* 按約定移除[已棄用的功能](/deprecated/)
* 修正與改進

**1**:

現有的 Go 語言 BBR 壅塞控制實作均未經過審查或單元測試。本次更新旨在解決舊實作的多次傳送問題，也可能引入新問題。

### 1.5.0

* 修正與改進

自 1.4 以來的重要變更

* TLS 新增 [ECH 伺服器](/configuration/shared/tls/)支援
* 改進 TLS ECH 用戶端設定
* 新增 TLS ECH 金鑰對產生器 **1**
* 基於 QUIC 的協定新增 TLS ECH 支援 **2**
* HTTP 入站的 `set_system_proxy` 選項新增 KDE 支援
* 新增 Hysteria2 協定支援 **3**
* `Selector` 和 `URLTest` 出站新增 `interrupt_exist_connections` 選項 **4**
* ACME TLS 憑證簽發者新增 DNS01 驗證支援 **5**
* 新增 `merge` 指令 **6**
* 標記[已棄用的功能](/deprecated/)

**1**:

使用指令 `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

支援所有入站和出站，包括 `Naiveproxy`、`Hysteria[/2]`、`TUIC` 和 `V2ray QUIC transport`。

**3**:

參閱 [Hysteria2 入站](/configuration/inbound/hysteria2/)與 [Hysteria2 出站](/configuration/outbound/hysteria2/)

協定說明參閱 [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

選取的出站發生變化時，中斷已有連線。

此設定只影響入站連線，內部連線始終會被中斷。

**5**:

僅支援 `Alibaba Cloud DNS` 和 `Cloudflare`，參閱 [ACME 欄位](/configuration/shared/tls#acme-欄位)與 [DNS01 驗證欄位](/configuration/shared/dns01_challenge/)。

**6**:

此指令還會解析設定檔中透過路徑引用的資源，並將其替換為內嵌設定，例如 TLS 憑證或 SSH 私密金鑰。

#### 1.5.0-rc.6

* 修正與改進

#### 1.4.6

* 修正與改進

#### 1.5.0-rc.5

* 修正 SOCKS5 入站中的身分驗證不當漏洞
* 修正與改進

**安全性公告**

本次更新修正了 sing-box SOCKS 入站中的身分驗證不當漏洞。攻擊者可能利用此漏洞構造特殊請求，繞過使用者身分驗證。如果你的 SOCKS 伺服器啟用了使用者驗證，且對不安全的網路開放，建議立即更新。

#### 1.4.5

* 修正 SOCKS5 入站中的身分驗證不當漏洞
* 修正與改進

**安全性公告**

本次更新修正了 sing-box SOCKS 入站中的身分驗證不當漏洞。攻擊者可能利用此漏洞構造特殊請求，繞過使用者身分驗證。如果你的 SOCKS 伺服器啟用了使用者驗證，且對不安全的網路開放，建議立即更新。

#### 1.5.0-rc.3

* 修正與改進

#### 1.5.0-beta.12

* 新增 `merge` 指令 **1**
* 修正與改進

**1**:

此指令還會解析設定檔中透過路徑引用的資源，並將其替換為內嵌設定，例如 TLS 憑證或 SSH 私密金鑰。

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

* ACME TLS 憑證簽發者新增 DNS01 驗證支援 **1**
* 修正與改進

**1**:

僅支援 `Alibaba Cloud DNS` 和 `Cloudflare`，參閱 [ACME 欄位](/configuration/shared/tls#acme-欄位)與 [DNS01 驗證欄位](/configuration/shared/dns01_challenge/)。

#### 1.5.0-beta.10

* `Selector` 和 `URLTest` 出站新增 `interrupt_exist_connections` 選項 **1**
* 修正與改進

**1**:

選取的出站發生變化時，中斷已有連線。

此設定只影響入站連線，內部連線始終會被中斷。

#### 1.4.3

* 修正與改進

#### 1.5.0-beta.8

* 修正與改進

#### 1.4.2

* 修正與改進

#### 1.5.0-beta.6

* 修正與 Hysteria2 官方伺服器和用戶端的相容性問題
* 修正與改進
* 標記[已棄用的功能](/deprecated/)

#### 1.5.0-beta.3

* 修正與改進
* 更新 Hysteria2 文件 **1**

**1**:

補充說明使用 `fastOpen=false` 或 UDP MTU >= 1200 時與 Hysteria2 官方伺服器和用戶端之間的相容性問題。

#### 1.5.0-beta.2

* 新增 Hysteria2 協定支援 **1**
* 修正與改進

**1**:

參閱 [Hysteria2 入站](/configuration/inbound/hysteria2/)與 [Hysteria2 出站](/configuration/outbound/hysteria2/)

協定說明參閱 [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* TLS 新增 [ECH 伺服器](/configuration/shared/tls/)支援
* 改進 TLS ECH 用戶端設定
* 新增 TLS ECH 金鑰對產生器 **1**
* 基於 QUIC 的協定新增 TLS ECH 支援 **2**
* HTTP 入站的 `set_system_proxy` 選項新增 KDE 支援

**1**:

使用指令 `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

支援所有入站和出站，包括 `Naiveproxy`、`Hysteria`、`TUIC` 和 `V2ray QUIC transport`。

#### 1.4.1

* 修正與改進

### 1.4.0

* 修正問題並更新依賴

自 1.3 以來的重要變更

* 新增 TUIC 支援 **1**
* TUIC 用戶端新增 `udp_over_stream` 選項 **2**
* 新增多路徑 TCP 支援 **3**
* TUN 入站新增 `include_interface` 和 `exclude_interface` 選項
* 無網路連線或裝置閒置時暫停週期性任務
* 改進 Android 和 Apple 平台用戶端

*1*:

參閱 [TUIC 入站](/configuration/inbound/tuic/)與 [TUIC 出站](/configuration/outbound/tuic/)

**2**:

這是 [UDP over TCP 協定](/configuration/shared/udp-over-tcp/)在 TUIC 上的移植，旨在提供 TUIC 本身沒有的、基於 QUIC 串流的 UDP 中繼模式。由於這是附加協定，伺服器端需要使用 sing-box 或其他相容此協定的程式。

此模式對常規 UDP 代理場景沒有幫助，僅應用於中繼串流 UDP 流量（主要是 QUIC 串流）。

*3*:

要求使用 Go 1.21 編譯 sing-box。

#### 1.4.0-rc.3

* 修正與改進

#### 1.4.0-rc.2

* 修正與改進

#### 1.4.0-rc.1

* 修正 TUIC 的 UDP 功能

#### 1.4.0-beta.6

* TUIC 用戶端新增 `udp_over_stream` 選項 **1**
* TUN 入站新增 `include_interface` 和 `exclude_interface` 選項
* 修正與改進

**1**:

這是 [UDP over TCP 協定](/configuration/shared/udp-over-tcp/)在 TUIC 上的移植，旨在提供 TUIC 本身沒有的、基於 QUIC 串流的 UDP 中繼模式。由於這是附加協定，伺服器端需要使用 sing-box 或其他相容此協定的程式。

此模式對常規 UDP 代理場景沒有幫助，僅應用於中繼串流 UDP 流量（主要是 QUIC 串流）。

#### 1.4.0-beta.5

* 修正與改進

#### 1.4.0-beta.4

* 圖形介面用戶端現可儲存分組展開狀態
* 修正與改進

#### 1.4.0-beta.3

* 修正與改進

#### 1.4.0-beta.2

* 新增多路徑 TCP 支援 **1**
* 由於上游變更，停止在 Go 1.18 和 1.19 上支援 QUIC
* 修正與改進

*1*:

要求使用 Go 1.21 編譯 sing-box。

#### 1.4.0-beta.1

* 新增 TUIC 支援 **1**
* 無網路連線或裝置閒置時暫停週期性任務
* 修正與改進

*1*:

參閱 [TUIC 入站](/configuration/inbound/tuic/)與 [TUIC 出站](/configuration/outbound/tuic/)

#### 1.3.6

* 修正與改進

#### 1.3.5

* 修正與改進
* 推出我們的 [Apple tvOS](/clients/apple/) 用戶端應用程式 **1**
* Android 用戶端新增個別 App 代理支援，並支援在App 安裝或更新時觸發操作
* Android、iOS 和 macOS 用戶端新增設定檔共享支援

**1**:

由於需要 tvOS 17，App 暫時無法提交至 App Store，只能透過 TestFlight 下載。

#### 1.3.4

* 修正與改進
* 我們已上架 [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)，永久免費！請注意，由於審核更嚴格、耗時更長，商店版本會延遲發布。
* 我們製作了 macOS 獨立版用戶端（原有的 App 延伸功能依賴 App Store 分發），可在發布檔案中下載 SFM-version-universal.zip。

#### 1.3.3

* 修正與改進

#### 1.3.1-rc.1

* 修正問題並更新依賴

#### 1.3.1-beta.3

* 推出我們[全新的 iOS](/clients/apple/) 和 [macOS](/clients/apple/) 用戶端應用程式 **1**
* 修正與改進

**1**:

舊的 TestFlight 連結和App 已失效。

#### 1.3.1-beta.2

* 修正問題並更新依賴

#### 1.3.1-beta.1

* 修正與改進

### 1.3.0

* 修正問題並更新依賴

自 1.2 以來的重要變更

* 新增 [FakeIP](/configuration/dns/fakeip/) 支援 **1**
* 改進多工 **2**
* 新增 [DNS 反向映射](/configuration/dns#reverse_mapping)支援
* 新增 DNS 規則動作 `rewrite_ttl`
* Clash API 新增 `store_fakeip` 選項
* [WireGuard](/configuration/outbound/wireguard#peers) 出站新增多對等節點支援
* 新增回環偵測
* Clash API 新增對 Clash.Meta API 的相容支援
* 指定的 Clash `external_ui` 目錄為空時，預設下載 Yacd-meta
* HTTP 出站新增路徑和請求標頭選項
* 網路變化後重新執行 URLTest 偵測
* 修正 iOS 上的 `system` TUN 協定堆疊
* 修正 Android 和 iOS 的網路監控
* 更新 VLESS 和 XUDP 協定
* 使 splice 可與 Clash API 等流量統計系統配合使用
* 大幅降低閒置連線的記憶體用量
* 改進 DNS 快取
* DNS 新增 `independent_cache` [選項](/configuration/dns#independent_cache)
* 重新實作 Shadowsocks 用戶端
* VLESS 出站新增多工支援
* 自動新增 Windows 防火牆規則，以便 system TUN 協定堆疊正常運作
* 修正 ShadowTLS 用戶端的 TLS 1.2 支援
* Clash 快取檔案新增 `cache_id` [選項](/configuration/experimental/cache-file/#cache_id)
* 修正 Android 的 `local` DNS 傳輸

*1*:

更多資訊參閱[常見問題](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)。

*2*:

新增 `h2mux` 多工協定和 `padding` 多工選項，參閱[多工](/configuration/shared/multiplex/)。

#### 1.3-rc2

* 修正 Android 的 `local` DNS 傳輸
* 修正問題並更新依賴

#### 1.3-rc1

* 修正問題並更新依賴

#### 1.3-beta14

* 修正與改進

#### 1.3-beta13

* 修正 FakeIP 網域解析  **1**
* 棄用三層路由
* 修正問題並更新依賴

**1**:

如果連線的目標位址來自 FakeIP，將跳過伺服器類型為 fakeip 的 DNS 規則。

#### 1.3-beta12

* 自動新增 Windows 防火牆規則，以便 system TUN 協定堆疊正常運作
* 修正 ShadowTLS 用戶端的 TLS 1.2 支援
* Clash 快取檔案新增 `cache_id` [選項](/configuration/experimental/cache-file/#cache_id)
* 修正與改進

#### 1.3-beta11

* 修正問題並更新依賴

#### 1.3-beta10

* 改進直接複製 **1**
* 改進 DNS 快取
* DNS 新增 `independent_cache` [選項](/configuration/dns#independent_cache)
* 重新實作 Shadowsocks 用戶端 **2**
* VLESS 出站新增多工支援
* 為 WireGuard 的 gVisor TCP 連線設定 TCP 保活
* 修正與改進

**1**:

* 使 splice 可與 Clash API 等流量統計系統配合使用
* 大幅降低閒置連線的記憶體用量

**2**:

提升效能並降低記憶體用量。

#### 1.3-beta9

* 改進多工 **1**
* 修正與改進

*1*:

新增 `h2mux` 多工協定和 `padding` 多工選項，參閱[多工](/configuration/shared/multiplex/)。

#### 1.2.6

* 修正問題並更新依賴

#### 1.3-beta8

* 修正 iOS 上的 `system` TUN 協定堆疊
* 修正 Android 和 iOS 的網路監控
* 更新 VLESS 和 XUDP 協定 **1**
* 修正與改進

*1*:

如果啟用了 vision 流控，此更新與 VLESS 中原有的 XUDP 不相容。

#### 1.3-beta7

* HTTP 出站新增 `path` 和 `headers` 選項
* Shadowsocks 舊版 AEAD 入站新增多使用者支援
* 修正與改進

#### 1.2.4

* 修正與改進

#### 1.3-beta6

* 修正 WireGuard 重新連線
* 網路變化後重新執行 URLTest 偵測
* 修正問題並更新依賴

#### 1.3-beta5

* Clash API 新增對 Clash.Meta API 的相容支援
* 指定的 Clash `external_ui` 目錄為空時，預設下載 Yacd-meta
* HTTP 出站新增路徑和請求標頭選項
* 修正與改進

#### 1.3-beta4

* 修正問題

#### 1.3-beta2

* 指定的 Clash `external_ui` 目錄為空時，下載 clash-dashboard
* 修正問題並更新依賴

#### 1.3-beta1

* 新增 [DNS 反向映射](/configuration/dns#reverse_mapping)支援
* 新增[三層路由](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md)支援 **1**
* 新增 DNS 規則動作 `rewrite_ttl`
* 新增 [FakeIP](/configuration/dns/fakeip/) 支援 **2**
* Clash API 新增 `store_fakeip` 選項
* [WireGuard](/configuration/outbound/wireguard#peers) 出站新增多對等節點支援
* 新增回環偵測

*1*:

目前可用於[將連線直接路由至 WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md)，或在 IP 層阻擋連線。

*2*:

更多資訊參閱[常見問題](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)。

#### 1.2.3

* 推出我們[全新的 Android 用戶端應用程式](/clients/android/)
* 改進 UDP 網域目標位址的 NAT 處理
* 更新 Reality 協定
* 修正 DNS 回應的 TTL 計算錯誤
* 修正 V2Ray HTTP 傳輸層的相容性問題
* 修正問題並更新依賴

#### 1.2.2

* DNS 規則現接受 `any` 出站 **1**
* 修正問題並更新依賴

*1*:

現在可以使用 `any` 出站規則比對伺服器位址查詢，不需要在 `domain` 規則中列出所有伺服器網域。

#### 1.2.1

* 修正 V2Ray HTTP 傳輸層請求缺少預設 Host 的問題
* 在 macOS 上啟動或關閉 TUN 時清空 DNS 快取
* 修正 TUN 的 DNS 劫持與 systemd-resolved 的相容性問題

### 1.2.0

* 修正問題並更新依賴

自 1.1 以來的重要變更

* 推出我們[全新的 iOS 用戶端應用程式](/clients/apple/)
* 引入 [UDP over TCP 協定第 2 版](/configuration/shared/udp-over-tcp/)
* TUN 入站新增[平台選項](/configuration/inbound/tun#platform)
* 新增 [ShadowTLS 協定 v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* 新增 [VLESS 伺服器](/configuration/inbound/vless/)與 [vision](/configuration/outbound/vless#flow) 支援
* 新增 [Reality TLS](/configuration/shared/tls/) 支援
* 新增 [NTP 服務](/configuration/ntp/)
* 新增 [DHCP DNS 伺服器](/configuration/dns/server/)支援
* SSH 新增[主機金鑰驗證](/configuration/outbound/ssh/)支援
* 新增 DNS 規則項 [query_type](/configuration/dns/rule/)
* V2Ray 傳輸層新增回退支援
* 基於 HTTP 的 V2Ray 傳輸層新增自訂 TLS 伺服器支援
* 基於 HTTP 的 V2Ray 傳輸層新增健康檢查支援
* 新增多設定檔支援

#### 1.2-rc1

* 修正問題並更新依賴

#### 1.2-beta10

* 新增多設定檔支援 **1**
* 修正問題並更新依賴

*1*:

現在可以多次傳入 `--config` 或 `-c` 參數，也可使用新增的 `--config-directory` 或 `-C` 參數載入目錄中的所有設定檔。

載入的設定檔按名稱排序。如果需要控制合併順序，請在檔名開頭新增數字前綴。

#### 1.1.7

* 提升 VMess 伺服器的穩定性
* 修正 `auto_detect_interface` 在 Windows 上辨識預設介面錯誤的問題
* 修正問題並更新依賴

#### 1.2-beta9

* 引入 [UDP over TCP 協定第 2 版](/configuration/shared/udp-over-tcp/)
* 基於 HTTP 的 V2Ray 傳輸層新增健康檢查支援
* 移除 Reality TLS 設定中 short_id 的長度限制
* 修正問題並更新依賴

#### 1.2-beta8

* 更新 Reality 和 uTLS 程式庫
* 修正 `auto_detect_interface` 在 Windows 上辨識預設介面錯誤的問題

#### 1.2-beta7

* 修正 VLESS 的 vision 子協定與 Xray-core 用戶端的相容性問題
* 提升 VMess 伺服器的穩定性

#### 1.2-beta6

* 推出我們[全新的 iOS 用戶端應用程式](/clients/apple/)
* TUN 入站新增[平台選項](/configuration/inbound/tun#platform)
* 基於 HTTP 的 V2Ray 傳輸層新增自訂 TLS 伺服器支援
* 新增 generate 指令
* VLESS 預設啟用 XUDP
* 更新 Reality 伺服器
* 更新 vision 協定
* 修正 [VLESS 伺服器的使用者流控](/configuration/inbound/vless#usersflow)
* 修正問題
* 更新依賴

#### 1.2-beta5

* 新增 [VLESS 伺服器](/configuration/inbound/vless/)與 [vision](/configuration/outbound/vless#flow) 支援
* 新增 [Reality TLS](/configuration/shared/tls/) 支援
* 修正私有位址比對

#### 1.1.6

* 改進 VMess 請求
* 修正 Linux 上的 IPv6 重新導向
* 修正 GeoIP private 比對
* 修正 Hysteria UDP 訊息解析
* 修正 SOCKS 連線回應
* 啟用傳輸層時停用 VMess 標頭保護
* 更新 QUIC v2 的版本編號和初始鹽值

#### 1.2-beta4

* 新增 [NTP 服務](/configuration/ntp/)
* ShadowTLS 新增多伺服器名稱和多使用者支援
* ShadowTLS v3 新增嚴格模式支援
* ShadowTLS v3 新增 uTLS 支援

#### 1.2-beta3

* 更新 QUIC v2 的版本編號和初始鹽值
* 修正 ShadowTLS v3 實作

#### 1.2-beta2

* 新增 [ShadowTLS 協定 v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* V2Ray 傳輸層新增回退支援
* 修正 Hysteria UDP 訊息解析
* 修正 SOCKS 連線回應
* 啟用傳輸層時停用 VMess 標頭保護

#### 1.2-beta1

* 新增 [DHCP DNS 伺服器](/configuration/dns/server/)支援
* SSH 新增[主機金鑰驗證](/configuration/outbound/ssh/)支援
* 新增 DNS 規則項 [query_type](/configuration/dns/rule/)
* 新增 V2Ray [使用者統計](/configuration/experimental/v2ray-api/#statsusers) API
* 新增 Clash DNS 查詢 API
* 改進 VMess 請求
* 修正 Linux 上的 IPv6 重新導向
* 修正 GeoIP private 比對

#### 1.1.5

* 新增 Go 1.20 支援
* 修正入站的預設 DF 值
* 修正 Naive 入站的 auth_user 路由
* 修正 gRPC lite 的標頭
* 路由規則比對網域時忽略大小寫

#### 1.1.4

* 修正 DNS 日誌
* 修正在 HTTP/2 連線關閉後仍向其寫入的問題
* 修正使用純 IPv6 位址建立 UDP DNS 傳輸的問題

#### 1.1.2

* 修正 HTTP 代理驗證
* 修正從流式封包連線中取得使用者的問題
* 修正 DNS 回應的 TTL
* 修正封包連線的覆蓋行為
* 不再覆蓋系統代理繞過清單
* 改進 DNS 日誌

#### 1.1.1

* 修正 ACME 設定
* 修正 VMess 封包連線
* 抑制 quic-go 設定 DF 時的錯誤提示

#### 1.1

* 修正關閉 Clash 快取時的問題

自 1.0 以來的重要變更

* 新增與 Android VpnService 配合使用的支援
* WireGuard 出站新增 TUN 支援
* 新增 system TUN 協定堆疊
* 新增設定註解過濾功能
* 新增選項，允許省略 PROXY 協定頭
* 新增 Clash 模式與持久化支援
* 出站 TLS 選項新增 TLS ECH 和 uTLS 支援
* 內建 simple-obfs 和 v2ray-plugin
* 新增 ShadowsocksR 出站
* 新增 VLESS 出站和 XUDP
* 跳過等待 Hysteria TCP 交握回應的步驟
* 所有入站均新增 V2Ray Mux 支援
* VMess 新增 XUDP 支援
* 改進 WebSocket 寫入器
* 改進 TProxy 回寫
* 修正 Windows 常規多宿主 DNS 解析行為導致的 DNS 洩漏
* 新增 sniff_timeout 監聽選項
* TUN 新增自訂路由支援
* 新增自訂 WireGuard 保留位元組的選項
* 將 bind_address 拆分為 IPv4 和 IPv6 兩個選項
* 新增 ShadowTLS v1 和 v2 支援

#### 1.1-rc1

* 修正 HTTP/2 伺服器的 TLS 設定
* 修正 Shadowsocks 多使用者入站輸入錯誤加密方法時當機的問題
* 修正 UDP 監聽
* 修正 macOS 上的無效封包檢查

#### 1.1-beta18

* 增強 ShadowTLS 伺服器對主動探測的防護 **1**

**1**:

已移除 `fallback_after` 選項。

#### 1.1-beta17

* 修正 ShadowTLS 伺服器 **1**

*1*:

新增 [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) 選項。

#### 1.0.7

* 新增對 x/h2 新版截止時間機制的支援
* 修正管道複製
* 修正 XPlus 封包解密
* 修正 macOS Ventura 上的處理程序名稱比對
* 修正 smux 保活
* 修正 VMess 請求緩衝區
* 修正 h2c 傳輸
* 修正 Tor GeoIP
* 修正多工用戶端的 UDP 連線
* 修正預設 DNS 傳輸策略

#### 1.1-beta16

* 改進 ShadowTLS 伺服器
* 修正預設 DNS 傳輸策略
* 將 uTLS 更新至 v1.2.0

#### 1.1-beta15

* 新增對 x/h2 新版截止時間機制的支援
* 修正多工用戶端的 UDP 連線
* 修正 DNS 緩衝區
* 修正 QUIC DNS 重試
* 修正 TLS 設定建立
* 修正 WebSocket 的 ALPN
* 修正 Tor GeoIP

#### 1.1-beta14

* Hysteria 入站新增多使用者支援 **1**
* 標準 gRPC 新增自訂 TLS 用戶端支援
* 修正 smux 保活
* 修正 VMess 請求緩衝區
* 修正預設本機 DNS 伺服器的行為
* 修正 h2c 傳輸

*1*:

`auth` 和 `auth_str` 欄位已由 `users` 欄位取代。

#### 1.1-beta13

* WireGuard 出站新增自訂工作協程數量的選項
* 將 bind_address 拆分為 IPv4 和 IPv6 兩個選項
* 將 WFP 相關操作移至嚴格路由
* 修正關閉 WireGuard 出站時發生的 panic
* 修正 macOS Ventura 上的處理程序名稱比對
* 修正 QUIC 連線遷移（由 @HyNetwork 貢獻）
* 修正 QUIC 用戶端 SNI 的處理（由 @HyNetwork 貢獻）

#### 1.1-beta12

* 修正 uTLS 設定
* 將 quic-go 更新至 v0.30.0
* 將 cloudflare-tls 更新至 go1.18.7

#### 1.1-beta11

* 新增自訂 WireGuard 保留位元組的選項
* 修正 ShadowTLS v2
* 修正 HTTP/3 DNS 傳輸
* 修正管道複製
* 修正 XPlus 封包解密
* 修正 V2Ray API
* 抑制無網路連線時的錯誤提示
* 改進本機 DNS 傳輸

#### 1.1-beta10

* 新增 [sniff_timeout](/configuration/shared/listen#sniff_timeout) 監聽選項
* TUN 新增[自訂路由](/configuration/inbound/tun#inet4_route_address)支援 **1**
* 修正介面監看器
* 修正 WebSocket 標頭預留空間
* 修正 uTLS 交握
* 修正 SSH 出站
* 修正對分段 QUIC ClientHello 的探測
* 修正 Hysteria 的 DF 設定
* 修正 Naive 溢出問題
* 建立 UDP 連線前檢查目標位址
* 將 uTLS 更新至 v1.1.5
* 將 tfo-go 更新至 v2.0.2
* 將 fsnotify 更新至 v1.6.0
* 將 grpc 更新至 v1.50.1

*1*:

已移除 Windows 上的 `strict_route`。

#### 1.0.6

* 修正 SSH 出站
* 修正對分段 QUIC ClientHello 的探測
* 修正 Naive 溢出問題
* 建立 UDP 連線前檢查目標位址

#### 1.1-beta9

* 修正 Windows 路由 **1**
* 新增 [V2Ray 統計 API](/configuration/experimental/v2ray-api/)
* 新增 ShadowTLS v2 支援 **2**
* 修正與改進

**1**:

* 修正 Windows [常規多宿主 DNS 解析行為](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)導致的 DNS 洩漏
* 啟動或關閉時清空 Windows DNS 快取

**2**:

參閱 [ShadowTLS 入站](/configuration/inbound/shadowtls#version)與 [ShadowTLS 出站](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* 修正關閉時的資源洩漏
* 改進 WebSocket 寫入器
* 改進 TProxy 回寫
* 改進 4in6 處理
* 修正 Shadowsocks 插件
* 修正傳輸連線缺少來源位址的問題
* 修正使用完整網域名稱的 SOCKS5 出站連線
* 修正從 grpc-go 讀取來源位址的問題

#### 1.0.5

* 修正傳輸連線缺少來源位址的問題
* 修正使用完整網域名稱的 SOCKS5 出站連線
* 修正從 grpc-go 讀取來源位址的問題

#### 1.1-beta7

* VMess 入站新增 V2Ray Mux 和 XUDP 支援
* VMess 出站新增 XUDP 支援
* 直連出站預設停用 DF
* 修正 1.1-beta6 中的問題

#### 1.1-beta6

* 新增 [URLTest 出站](/configuration/outbound/urltest/)
* 修正 1.1-beta5 中的問題

#### 1.1-beta5

* 在 version 指令中顯示建置標記
* 將 Clash 歡迎頁面重新導向至外部介面
* 將 ShadowsocksR 實作移至 Clash
* 將 gVisor 改為可選依賴 **1**
* 使用 miekg/dns 重構 DNS 實作
* 重構綁定控制
* 修正在 go1.18 上建置的問題
* 修正 Clash 的 store-selected
* 修正關閉 gRPC 連線時的問題
* 修正連接埠規則的比對邏輯
* 修正 Clash API 的代理類型

*1*:

建置標記 `no_gvisor` 已由 `with_gvisor` 取代。

預設 TUN 協定堆疊已改為 system。

#### 1.0.4

* 修正關閉 gRPC 連線時的問題
* 修正連接埠規則的比對邏輯
* 修正 Clash API 的代理類型

#### 1.1-beta4

* 內建 simple-obfs 和 v2ray-plugin 兩個 [Shadowsocks 插件](/configuration/outbound/shadowsocks#plugin)
* 新增 [ShadowsocksR 出站](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* 新增 [VLESS 出站和 XUDP](/configuration/outbound/vless/)
* 跳過等待 Hysteria TCP 交握回應的步驟
* 修正 SOCKS4 用戶端
* 修正 Hysteria 入站
* 修正並行寫入

#### 1.0.3

* 修正 SOCKS4 用戶端
* 修正 Hysteria 入站
* 修正並行寫入

#### 1.1-beta3

* 修正 HTTP/2 用戶端使用自訂 TLS 用戶端時的問題
* 修正 1.1-beta2 中的問題

#### 1.1-beta2

* 新增 Clash 模式與持久化支援 **1**
* 出站 TLS 選項新增 TLS ECH 和 uTLS 支援 **2**
* 修正 SOCKS4 請求
* 修正對空 DNS 結果的處理

*1*:

現支援透過 Clash API 切換模式，也支援 `store-selected`，參閱[實驗性功能](/configuration/experimental/)。

*2*:

ECH（Encrypted Client Hello）是一種 TLS 擴充功能，允許用戶端加密 ClientHello 訊息的第一部分，參閱 [TLS#ECH](/configuration/shared/tls/#ech-欄位)。

uTLS 是 「crypto/tls」 的一個分支，提供抵抗 ClientHello 指紋辨識的能力，參閱 [TLS#uTLS](/configuration/shared/tls#utls)。

#### 1.0.2

* 修正 SOCKS4 請求
* 修正對空 DNS 結果的處理

#### 1.1-beta1

* 新增與 Android VpnService 配合使用的支援 **1**
* WireGuard 出站新增 TUN 支援 **2**
* 新增 system TUN 協定堆疊 **3**
* 新增設定註解過濾功能 **4**
* 新增選項，允許省略 PROXY 協定頭
* smux 新增半關閉支援
* 預設設定 UDP DF 旗標 **5**
* 將 TUN 的預設 MTU 設為 9000
* 將 gVisor 更新至 20220905.0

*1*:

在此前版本中，啟用 TUN 時 Android VPN 無法工作。

現在既可以在 VPN 上使用 TUN，也可以在 TUN 上使用 VPN，參閱 [TUN 入站](/configuration/inbound/tun#auto_route)。

*2*:

在此前版本中，WireGuard 出站依賴效能較低的 gVisor 虛擬介面。

透過自動提供系統介面支援，現在可以達到與 wireguard-go 相同的效能。

*3*:

它不依賴 gVisor，在某些情況下效能更好。

它的相容性較差，在某些環境中可能無法使用。

*4*:

現支援帶註解的 JSON 設定檔。

*5*:

現在預設禁止 UDP 分段。

shadowsocks-libev、shadowsocks-rust 和 quic-go 等也都預設停用分段。

參閱[撥號欄位](/configuration/shared/dial#udp_fragment)與[監聽欄位](/configuration/shared/listen#udp_fragment)。

#### 1.0.1

* 修正 ip_cidr 中的 4in6 位址比對
* 修正 Clash API 日誌級別的格式錯誤
* 修正 Clash API 傳回未知代理類型的問題

#### 1.0

* 修正 WireGuard 重新連線
* 修正 Naive 入站
* 修正 JSON 格式錯誤訊息
* 修正 VMess 終止訊號的處理
* 修正 Hysteria 流錯誤
* 修正 proxyproto 失敗時監聽器關閉的問題

#### 1.0-rc1

* 修正日誌時間戳寫入
* 修正零長度寫入
* 修正直連出站的平行撥號
* 修正 Trojan UDP 寫入
* 修正 DNS 路由
* Geosite 新增屬性支援
* 更新[撥號欄位](/configuration/shared/dial/)文件

#### 1.0-beta3

* 新增[鏈式入站](/configuration/shared/listen#detour)支援
* 新增 process_path 規則項
* macOS 新增重新導向支援
* 新增 ShadowTLS [入站](/configuration/inbound/shadowtls/)、[出站](/configuration/outbound/shadowtls/)與[範例](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* 修正在 Android 非裝置擁有者的帳號中查找套件的問題
* 修正 socksaddr 類型判斷
* 修正 smux 工作階段狀態
* 重構入站和出站文件
* 小幅修正

#### 1.0-beta2

* [TUN 入站](/configuration/inbound/tun#strict_route)新增 strict_route 選項
* [VMess 出站](/configuration/outbound/vmess/#packet_encoding)新增 packetaddr 支援
* 新增效能更好的替代 gRPC 實作
* 新增 [Docker 映像檔](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* 修正協定探測覆蓋目標位址的問題

#### 1.0-beta1

* 首次發布

##### 2022/08/26

* 修正 Linux 上的 IPv6 路由
* 修正 DNS 訊息讀取

##### 2022/08/25

* 啟用 TLS 時，VMess 改用 zero 取代 auto
* Trojan 新增按 ALPN 回退的功能
* 改進 ip_cidr 規則
* 修正 bind_address 格式化
* 修正 HTTP 代理處理壓縮回應的問題
* 修正連線路由

##### 2022/08/24

* 修正 Naive 填充
* 修正 Unix 搜尋路徑
* 修正關閉非雙工連線時的問題
* 新增 ACME EAB 支援
* 修正 Windows 上連線過早關閉的問題，並捕獲所有異常
* 首次提供簡體中文文件翻譯

##### 2022/08/23

* VMess 和 Trojan 新增 [V2Ray 傳輸層](/configuration/shared/v2ray-transport/)支援
* Naive 入站允許明文 HTTP 請求（現可搭配 nginx 使用）
* 新增 PROXY 協定支援
* 啟動後釋放記憶體
* 解析 HTTP 請求中的 X-Forward-For
* 處理 SIGHUP 訊號

##### 2022/08/22

* 允許為每個 [DNS 伺服器](/configuration/dns/server/)設定獨立策略
* 出站選項新增綁定位址

##### 2022/08/21

* 新增 [Tor 出站](/configuration/outbound/tor/)
* 新增 [SSH 出站](/configuration/outbound/ssh/)

##### 2022/08/20

* 嘗試提取 socksaddr 中以完整網域名稱形式儲存的 IP 位址
* 修正 Android 12 上讀取套件資訊的問題
* 修正部分 Android 裝置上的路由
* 改進 Linux 處理程序查找器
* 修正 SOCKS5 使用者名稱和密碼驗證請求的寫入
* 目標為私有位址時，不將連線綁定到介面
* 新增 [Trojan 連線回退](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* 新增 Hysteria [入站](/configuration/inbound/hysteria/)與[出站](/configuration/outbound/hysteria/)
* 新增 [ACME TLS 憑證簽發者](/configuration/shared/tls/)
* 允許從標準輸入讀取設定（-c stdin）
* 將 gVisor 更新至 20220815.0

##### 2022/08/18

* 修正使用 lwIP 協定堆疊時的處理程序查找
* 修正 Shadowsocks 伺服器當機
* 修正 Darwin 上的 TUN 當機
* 修正日誌寫入檔案的問題

##### 2022/08/17

* 改進異步 DNS 傳輸

##### 2022/08/16

* 新增 ip_version 路由和 DNS 規則項
* 新增 [WireGuard](/configuration/outbound/wireguard/) 出站

##### 2022/08/15

* [TUN](/configuration/inbound/tun/) 路由新增 UID、Android 使用者和套件規則支援。

##### 2022/08/13

* 修正 DNS 並行寫入

##### 2022/08/12

* 效能改進
* [SOCKS](/configuration/outbound/socks/) 出站新增 UoT 選項

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) 出站新增 UoT 選項，所有入站均支援 UoT

##### 2022/08/10

* 新增功能完整的 [Naive](/configuration/inbound/naive/) 入站
* 修正預設 DNS 伺服器選項 [#9]（由 iKirby 貢獻）

##### 2022/08/09

此前沒有更新日誌。

[#9]: https://github.com/SagerNet/sing-box/pull/9
