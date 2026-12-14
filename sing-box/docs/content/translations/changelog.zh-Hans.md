---
title: 更新日志
---

#### 1.15.0-beta.1

* 新增 IKEv2 客户端和服务器支持 **1**
* 改进 MASQUE 客户端的互操作性 **2**
* 修复与改进

**1**:

新增的 [IKEv2 客户端](/configuration/endpoint/ikev2-client/)和 [IKEv2 服务器](/configuration/endpoint/ikev2-server/)端点提供 IKEv2/IPsec VPN 支持。新增的 [IKEv2 DNS 服务器](/configuration/dns/server/ikev2/)使用 VPN 服务器提供的 DNS 设置。

**2**:

[MASQUE 客户端](/configuration/endpoint/masque-client/) 现支持静态隧道地址和新的协议选项，可兼容更多服务器。

#### 1.15.0-alpha.18

* Tailscale 端点现支持重新认证 **1**
* 修复与改进

**1**:

现在可以通过图形界面客户端、Dashboard 或 `sing-box api tailscale reauthenticate` 重新认证 [Tailscale](/configuration/endpoint/tailscale/) 端点，无需先退出登录。

#### 1.14.9

* iOS/tvOS 的 App Store 版本不再允许使用 `tun.loopback_address`
* 修复与改进

#### 1.15.0-alpha.17

* 将 tailscale 更新至 v1.106.3
* 修复与改进

#### 1.14.8

* 修复与改进

#### 1.15.0-alpha.16

* 修复与改进

#### 1.14.7

* 修复与改进

#### 1.15.0-alpha.15

* 修复与改进

#### 1.14.6

* 修复与改进

#### 1.15.0-alpha.14

* 停止支持 go1.25 **1**
* 修复 Linux 桌面客户端软件包与 CLI 软件包冲突的问题 **2**
* 将 quic-go 更新至 v0.66.0
* 将 tailscale 更新至 v1.106.1
* 修复与改进

**1**:

由于维护困难，编译 sing-box 1.15.0 至少需要 Go 1.26.11。

**2**:

Linux [桌面客户端](/clients/desktop/)（`SFL`）的软件包已从 `sing-box` 更名为 `sfl`，且不再安装 `/usr/bin/sing-box`。现有 SFL 用户在安装新软件包前需要先卸载旧的 `sing-box` 软件包，此操作只需执行一次（`/var/lib/sing-box-daemon` 中的守护进程数据会保留）。

#### 1.14.5

* 将 NaiveProxy 更新至 154.0.8037.49-2
* 修复 Linux 桌面客户端软件包与 CLI 软件包冲突的问题 **1**
* 修复与改进

**1**:

Linux [桌面客户端](/clients/desktop/)（`SFL`）的软件包已从 `sing-box` 更名为 `sfl`，且不再安装 `/usr/bin/sing-box`。现有 SFL 用户在安装新软件包前需要先卸载旧的 `sing-box` 软件包，此操作只需执行一次（`/var/lib/sing-box-daemon` 中的守护进程数据会保留）。

#### 1.15.0-alpha.13

* 修复与改进

#### 1.14.4

* 修复与改进

#### 1.15.0-alpha.12

* 修复与改进

#### 1.15.0-alpha.11

* 修复与改进

#### 1.14.3

* 修复与改进

#### 1.15.0-alpha.10

* 修复与改进

#### 1.15.0-alpha.9

* 将 NaiveProxy 更新至 154.0.8037.49-2
* 修复与改进

#### 1.15.0-alpha.8

* 新增 `dns_server_address` 和 `dns_search_domain` 规则项 **1**
* 修复与改进

**1**:

匹配 DNS 服务器从系统、DHCP 或 VPN 获取的服务器地址和搜索域。

参阅[路由规则](/configuration/route/rule/#dns_server_address)和 [DNS 规则](/configuration/dns/rule/#dns_server_address)。

#### 1.14.2

* 修复与改进

#### 1.15.0-alpha.7

* 新增 MASQUE 客户端和服务器支持 **1**
* HTTP 代理新增 HTTP/2、HTTP/3 和 UDP 支持 **2**
* TLS 新增完整证书固定功能 **3**
* 修复与改进

**1**:

新增的 [MASQUE 客户端](/configuration/endpoint/masque-client/)和 [MASQUE 服务器](/configuration/endpoint/masque-server/)端点通过 HTTP 提供 IP 代理（CONNECT-IP），支持 HTTP/1.1、HTTP/2、HTTP/3、地址分配和路由通告。两者均可使用内置网络协议栈或系统 TUN 接口。

**2**:

重写了 HTTP 代理实现，HTTP 入站和出站现支持 HTTP/2、HTTP/3，以及通过 CONNECT-UDP 代理 UDP 流量。

HTTP 出站默认使用 HTTP/2，可自动回退到 HTTP/1.1。使用 `path` 或 `Host` 请求头的配置仍使用 HTTP/1.1。可通过 `version` 选项启用 HTTP/3。

“MASQUE VPN”通常指 CONNECT-IP。将 CONNECT 与 CONNECT-UDP 结合使用只是对 HTTP 代理的增强。IETF 将 CONNECT-UDP 和 CONNECT-IP 统称为 [MASQUE](https://datatracker.ietf.org/wg/masque/about/)，传统的 TCP 代理方法 CONNECT 本身并不属于 MASQUE 协议。

参阅 [HTTP 入站](/configuration/inbound/http/)和 [HTTP 出站](/configuration/outbound/http/)。

**3**:

新增的 TLS 选项 `certificate_sha256` 和 `client_certificate_sha256` 可固定整个证书的 SHA-256 哈希值，作为现有公钥固定选项的补充。

参阅 [TLS](/configuration/shared/tls/)。

#### 1.15.0-alpha.6

* 修复与改进

#### 1.15.0-alpha.5

* 新增 Tailcat 支持 **1**
* 修复与改进

**1**:

[Tailcat](https://github.com/tailscale/tailcat) 仅保留了 Tailscale 的数据平面，去掉了控制平面。它通过 DERP 建立点对点 WireGuard 隧道，支持 NAT 穿透。

参阅 [Tailcat 入站](/configuration/inbound/tailcat/)和 [Tailcat 出站](/configuration/outbound/tailcat/)。

DERP 服务可通过新增的 `verify_client_inbound` 和 `verify_client_key` 选项验证 Tailcat 客户端，参阅 [DERP 服务](/configuration/service/derp/#verify_client_inbound)。

#### 1.15.0-alpha.4

* 修复与改进

#### 1.14.1

* 修复与改进

#### 1.15.0-alpha.3

* 采用新的 TCP/IP 协议栈，大幅提升 TUN 性能 **1**
* 修复与改进

**1**:

自 1.15.0 起，sing-tun 使用自有的 TCP/IP 协议栈，峰值性能、能效和内存占用均大幅优于以往所有实现。移除 `stack` 选项即可使用。

`stack` 选项已废弃，将在 sing-box 1.17.0 中移除。参阅[迁移指南](/migration/#迁移-tun-协议栈-迁移-tun-stack)。

#### 1.15.0-alpha.1

* 在 Android 上完整实现 `auto_redirect` **1**
* 新增端点选项 `on_demand` **2**
* 为缓存文件新增写入缓冲功能 **3**
* 修复与改进

**1**:

在 Android 上，通过图形界面客户端的 root 服务或 root shell 即可完整使用 `auto_redirect`。

参阅 [TUN](/configuration/inbound/tun/#auto_redirect)。

**2**:

允许在必要时断开端点连接。

参阅 [WireGuard](/configuration/endpoint/wireguard/#on_demand)、[Tailscale](/configuration/endpoint/tailscale/#on_demand)、[OpenVPN 客户端](/configuration/endpoint/openvpn-client/#on_demand)和 [OpenConnect](/configuration/endpoint/openconnect/#on_demand)。

**3**:

参阅[缓存文件](/configuration/experimental/cache-file/#buffer_size)。

#### 1.14.0

自 1.13 以来的重要变化

* iOS 和 tvOS 客户端重新上架 [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* 新增 OpenVPN 客户端和服务器支持 **2**
* 新增 OpenConnect 客户端支持 **3**
* 新增 Snell 协议支持 **4**
* 新增三层转发支持和 bridge 出站 **5**
* 新增网络命名空间支持 **6**
* 推出 sing-box API 服务、Dashboard 和远程控制功能 **7**
* 新增 `api` 命令 **8**
* 新增 USB/IP 服务 **9**
* 新增 Hysteria Realm 服务和 Hysteria2 NAT 穿透支持 **10**
* Hysteria2 新增 Chrome QUIC 指纹模拟、BBR 配置方案、端口跳跃间隔随机化和 gecko 混淆 **11**
* 新增 `evaluate` DNS 规则动作、响应匹配字段和 DNS 响应并行评估功能 **12**
* `ip_version` 和 `query_type` 现在也对内部 DNS 查询生效 **13**
* 修正规则集匹配语义未定义的问题 **14**
* 新增乐观 DNS 缓存 **15**
* 新增 DNS 查询超时选项 **16**
* 新增 mDNS DNS 服务器和 `preferred_by` DNS 规则项 **17**
* 新增 `source_mac_address` 和 `source_hostname` 规则项 **18**
* 允许自定义 TUN DNS 模式，默认劫持接口 DNS **19**
* 新增 UDP NAT 选项 **20**
* 预匹配现支持 `sniff` **21**
* 统一 HTTP 客户端 **22**
* 统一 HTTP/2 和 QUIC 参数 **23**
* 将 ACME 支持重构为证书提供者系统 **24**
* 新增 Cloudflare Origin CA 和 Tailscale 证书提供者 **25**
* 新增 TLS 伪装功能 **26**
* 新增 Windows 和 Apple TLS 引擎以及 Apple HTTP 引擎 **27**
* 新增 Tailscale SSH 服务器和 Taildrop 支持 **28**
* 新增 JSON Schema 支持 **29**
* 规则集现支持多个标签和 `initial_path` **30**
* 路由规则、DNS 规则和无头规则新增 `package_name_regex` 规则项
* 新增 `query_client_subnet` 和 `query_dnssec` DNS 规则项以及 `remove_client_subnet` DNS 规则动作选项
* SSH 出站新增加密算法、MAC 和密钥交换算法选项
* 新增 cloudflared 入站
* TUN 新增 `include_mac_address` 和 `exclude_mac_address` 选项
* TLS 新增 `handshake_timeout` 选项
* Tailscale 新增 `listen_port` 和 `accept_search_domain` 选项
* 格式化时保留注释
* 按约定移除[已废弃的功能](/deprecated/)
* 推出适用于 Windows 和 Linux 的 [sing-box for Desktop](/clients/desktop/) **31**
* 新增 iOS 越狱版本 **32**
* Apple、Android 和桌面客户端新增 JSON 编辑器补全、功耗报告和报告导出加密功能，并改进了更新程序
* 为 Linux 软件包和 Docker 新增 beta、testing 和 oldstable 发布渠道 **33**
* 停止支持 go1.24 **34**
* 将 quic-go 更新至 v0.61.0
* 将 gVisor 更新至 20260727.0
* 将 Tailscale 更新至 v1.102.1
* 将 uTLS 更新至 v1.8.7
* 将 NaiveProxy 更新至 v150.0.7871.63-2

**1**:

Apple 平台客户端已迁移至新的 Apple 开发者账户，iOS 和 tvOS 客户端以 sing-box MT 的名称重新上架 App Store。旧版 App Store 客户端（sing-box VT）的用户需要安装新应用。

受授权限制，SFM 不再通过 macOS App Store 提供，请改用[独立版](/clients/apple/#下载macos-独立版本)。独立版不会继承旧应用的配置文件和设置，参阅[迁移指南](/migration/#迁移-macos-独立版客户端数据-迁移-macos-standalone-客户端数据)。

**2**:

新增的 [OpenVPN 客户端](/configuration/endpoint/openvpn-client/)和 [OpenVPN 服务器](/configuration/endpoint/openvpn-server/)端点兼容标准 OpenVPN 客户端和服务器，支持静态密钥模式、旧版加密和摘要算法、与 OpenVPN 兼容的证书检查，以及隧道寻址、MSS 计算、重放窗口、计时器和 TLS 重新协商等选项。新增的 [OpenVPN DNS 服务器](/configuration/dns/server/openvpn/)使用 OpenVPN 服务器推送的 DNS 选项。可通过 sing-box 图形界面客户端和 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 进行交互式客户端认证。

**3**:

新增的 [OpenConnect 客户端](/configuration/endpoint/openconnect/)端点支持 Cisco AnyConnect、GlobalProtect、Fortinet、F5、Pulse Connect Secure 和 Juniper Network Connect VPN 服务器，支持 AnyConnect 单点登录（SSO）、复用已有认证会话、OIDC Bearer 认证、AnyConnect 压缩，以及通过 [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) 执行 Fortinet 主机检查。新增的 [OpenConnect DNS 服务器](/configuration/dns/server/openconnect/)使用服务器推送的分域 DNS 解析器。可通过 sing-box 图形界面客户端和 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 进行交互式认证。

**4**:

Surge 认为闭源并限制传播可以保持 [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) 的隐蔽性，但到了 2026 年，这已不可能。考虑到 Snell 仍具备其他随机流量协议所没有的优势，例如保留完整 TCP 语义的多路复用和多样的流量特征，我们选择[用 Go 实现 Snell](https://github.com/SagerNet/sing-snell)，以免重复造轮子。除 v5 的 QUIC 代理外，所有功能均已实现，行为尽可能与官方实现一致，性能至少与之持平。

参阅 [Snell 入站](/configuration/inbound/snell/)和 [Snell 出站](/configuration/outbound/snell/)。

**5**:

在 sing-box 1.13.0 引入的 ICMP 代理支持基础上，来自三层入站（TUN、WireGuard 和 Tailscale）的 TCP 和 UDP 流量现在可以直接在三层转发到 WireGuard 和 Tailscale 端点，无需从三层转换到四层。

新增的 [`bridge`](/configuration/outbound/bridge/) 出站相当于三层的 `direct`，可将来自 TUN 或其他三层端点的三层流量（TCP、UDP 和 ICMP）直接从网络接口转发出去。此功能需要特权，支持 Linux、macOS、Windows（通过 WinDivert）、已获取 root 权限的 Android 和已越狱的 iOS，也可与 [`preferred_by`](/configuration/route/rule/#preferred_by) 路由规则项配合使用。

参阅[预匹配](/configuration/shared/pre-match/)。

**6**:

新增的 [`network_namespaces`](/configuration/network-namespace/) 选项为入站和出站定义 Linux 网络命名空间。可通过 TUN 新增的 [`netns`](/configuration/inbound/tun/#netns) 字段以及[监听](/configuration/shared/listen/#netns)和[拨号](/configuration/shared/dial/#netns)中现有的 `netns` 字段按标签引用。

[`unshare`](/configuration/network-namespace/unshare/) 类型可在启动时创建命名空间，无需 root 权限。以普通用户身份运行的 sing-box 可在命名空间中提供 TUN（包括 `auto_route` 和 `auto_redirect`），可通过 `nsenter` 进入该命名空间。

**7**:

新增的 [sing-box API 服务](/configuration/service/api/)是一个 gRPC 服务器，可用于观察和控制正在运行的 sing-box 实例。它提供与图形界面客户端在本地使用的相同接口，包括服务状态、日志、出站组（选择和 URL 测试）、Clash 模式、连接跟踪，以及网络质量测试、STUN 测试和 Tailscale 操作等工具。通过 [`dashboard`](/configuration/service/api/#dashboard) 选项，还可以下载、更新 [sing-box-dashboard](/configuration/service/api/#dashboard)，并直接通过该服务的监听端口提供访问。

图形界面客户端可以控制运行 API 服务的远程 sing-box 实例。[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 是为 API 服务新开发的 Web 客户端，使用体验与图形界面客户端基本一致。公共实例位于 <http://sing-box-dashboard.sagernet.org> （快捷地址为 dash.sing-box.app）。

**8**:

新增的 `sing-box api` 命令是 [API 服务](/configuration/service/api/)的命令行客户端，提供与图形界面客户端和 Dashboard 相同的操作。

**9**:

新增的 [USB/IP 服务器](/configuration/service/usbip-server/)和 [USB/IP 客户端](/configuration/service/usbip-client/)服务通过 [USB/IP](https://usbip.sourceforge.net/) 协议导出和导入 USB 设备。它们基于 [sing-usbip](https://github.com/SagerNet/sing-usbip) 构建，在保持与标准 USB/IP 互操作性的同时支持热插拔。要导出配置中指定的本地设备（`provider: default`），需在 Linux、Windows 或 macOS 上以提升的权限运行 CLI（macOS 还需使用启用 CGO 的构建并关闭系统完整性保护）。使用 `provider: dynamic` 时，设备由图形界面客户端或 [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 在运行时通过 API 服务提供。

**10**:

新增的 [Hysteria Realm 服务](/configuration/service/hysteria-realm/)为 Hysteria2 NAT 穿透提供会合服务。位于 NAT 后的 Hysteria2 服务器通过新增的入站字段 [`realm`](/configuration/inbound/hysteria2/#realm) 向 Realm 注册，客户端通过新增的出站字段 [`realm`](/configuration/outbound/hysteria2/#realm) 经由 Realm 连接到服务器。[`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) 将 Realm 连接限制为单一 IP 版本，[`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) 通过 UPnP 或 NAT-PMP 在本地网关上维持 UDP 端口映射。

**11**:

Hysteria2 客户端连接默认模拟 Chrome 的 QUIC 握手，使流量更难通过握手指纹识别。由于 Chrome 不声明支持 Ed25519，使用 Ed25519 证书的服务器将无法完成握手，参阅 [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)。

此外还新增了 [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) 和 [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max)，并在 `salamander` 之外新增 QUIC 流量混淆类型 `gecko`，可配置 [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) 和 [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)。

**12**:

响应匹配字段（[`response_rcode`](/configuration/dns/rule/#response_rcode)、[`response_answer`](/configuration/dns/rule/#response_answer)、[`response_ns`](/configuration/dns/rule/#response_ns) 和 [`response_extra`](/configuration/dns/rule/#response_extra)）用于匹配已评估的 DNS 响应。通过新增的 [`match_response`](/configuration/dns/rule/#match_response) 字段启用这些字段，响应由此前的 [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS 规则动作提供。也可通过 [`respond`](/configuration/dns/rule_action/#respond) 动作直接返回已评估的响应。

`evaluate` 可为每个响应分配一个 `tag`，使多个已评估的响应同时存在，并可通过带标签的 `match_response` 规则选用。新增的 [`race`](/configuration/dns/rule_action/#race) 字段允许依赖响应的规则并行竞争，最先匹配的规则生效，其余查询随即取消。`speculative` 选项允许在竞态规则尚未判定时提前发起 `evaluate` 和 `route` 查询。

因此，DNS 规则中的旧版地址过滤字段（未设置 `match_response` 时使用的 `ip_cidr` 和 `ip_is_private`）、旧版 DNS 规则动作选项 `strategy` 和旧版 DNS 规则项 `rule_set_ip_cidr_accept_empty` 均已废弃，将在 sing-box 1.16.0 中移除。参阅[迁移指南](/migration/#迁移地址筛选字段到响应匹配)。

**13**:

DNS 规则中的 `ip_version` 和 `query_type`，以及所引用规则集中的 `query_type`，现对每次 DNS 规则评估都生效，包括未指定 DNS 服务器的内部域名解析所触发的匹配（例如未设置 `server` 的 `resolve` 路由规则动作）。同一份 DNS 配置中不再允许将这些字段与第 **12** 项中废弃的旧版 DNS 字段混用，否则将拒绝启动。参阅[迁移指南](/migration/#dns-规则中的-ip_version-和-query_type-行为更改)。

**14**:

我们一直将规则集的匹配方式描述为合并匹配，即把规则集中各条规则的字段视为已合并到引用它的规则中。然而，只有当规则集仅包含一条未设置 `invert` 的 `default` 规则时，这种描述才符合直觉。现在仅在这种情况下使用合并匹配。其他被引用的规则集均作为 `other field` 匹配，只要其中任意一条规则独立匹配，规则集即匹配。此次修正涉及的旧行为实际上没有明确定义，既违反直觉又难以理解，因此我们不认为这是破坏性变更，除非配置本来就能用，作者自己却不知道为什么。

**15**:

乐观 DNS 缓存会立即返回已过期的缓存响应，同时在后台刷新，从而降低重复查询的长尾延迟。可通过 DNS 选项 [`optimistic`](/configuration/dns/#optimistic) 启用，并通过新增的缓存文件选项 [`store_dns`](/configuration/experimental/cache-file/#store_dns) 在重启后保留缓存。DNS 规则动作和 `resolve` 路由规则动作还提供了可针对单次查询设置的 [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) 字段。

因此，DNS 选项 `independent_cache` 和缓存文件选项 `store_rdrc`（由 `store_dns` 取代）已废弃，均将在 sing-box 1.16.0 中移除。参阅[迁移指南](/migration/#迁移独立-dns-缓存-迁移-independent-dns-cache)。

**16**:

新增 [`dns.timeout`](/configuration/dns/#timeout)，可通过 [DNS 规则动作](/configuration/dns/rule_action/#timeout)和 [`resolve` 路由规则动作](/configuration/route/rule_action/#timeout)针对单次查询覆盖该值。此外，[`domain_resolver`](/configuration/shared/dial/#domain_resolver) 新增 `timeout` 字段。

**17**:

新增的 [mDNS DNS 服务器](/configuration/dns/server/mdns/)通过组播在本地网络上发送查询。默认的[本地 DNS 服务器](/configuration/dns/server/local/)现在也可解析 `*.local.` 和 IPv4/IPv6 链路本地地址的反向解析区域。新增的 [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) 选项可利用[邻居解析器](/configuration/shared/neighbor/)回答单标签主机名查询。

新增的 [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS 规则项用于匹配所列 DNS 服务器优先解析的域名。支持的服务器类型有 `hosts`、`local`、`mdns`、`tailscale`、`openvpn`、`openconnect` 和 `resolved`。

**18**:

新增规则项，可通过[邻居解析](/configuration/shared/neighbor/)按 MAC 地址和主机名匹配局域网设备。支持 Linux、macOS，以及 Android 和 macOS 上的图形界面客户端。

参阅[路由规则](/configuration/route/rule/#source_mac_address)和 [DNS 规则](/configuration/dns/rule/#source_mac_address)。

**19**:

TUN 入站新增 [`dns_mode`](/configuration/inbound/tun/#dns_mode) 和 [`dns_address`](/configuration/inbound/tun/#dns_address)。默认的 `hijack` 模式现在会设置平台原生的接口 DNS（Linux 上使用 `systemd-resolved`，Windows 和 Apple 平台上按接口设置 DNS），并在平台层面劫持 DNS。Linux 上使用 `iproute2` 规则，启用 `auto_redirect` 时使用 nftables DNAT。Windows 上启用 `strict_route` 时使用 WFP 过滤器。

**20**:

新增的 [UDP NAT](/configuration/shared/udp-nat/) 字段 [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)、[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) 和 [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) 可为 TUN 和 TProxy 入站以及 WireGuard 端点配置 NAT 映射和过滤行为，以及 UDP NAT 会话数上限。

**21**:

UDP 连接的预匹配现支持 `sniff` 动作。

参阅[预匹配](/configuration/shared/pre-match/#sniff)。

**22**:

新增的顶层选项 [`http_clients`](/configuration/shared/http-client/) 可定义可复用的 HTTP 客户端，包括引擎、版本、拨号器、TLS、HTTP/2 和 QUIC 参数。发起出站 HTTP 请求的组件（远程规则集、ACME 和 Cloudflare Origin CA 证书提供者，以及 DERP 的 `verify_client_url`）现可使用内嵌 HTTP 客户端对象或 `http_clients` 条目的标签，取代原先各组件内嵌的拨号和 TLS 字段。

[`route.default_http_client`](/configuration/route/#default_http_client) 用于选择远程规则集的默认客户端。旧版回退行为（`http_clients` 完全为空时使用默认出站）已废弃，将与远程规则集的旧版 `download_detour` 选项一同在 sing-box 1.16.0 中移除。

**23**:

基于 QUIC 的出站（[Hysteria](/configuration/outbound/hysteria/)、[Hysteria2](/configuration/outbound/hysteria2/)、[TUIC](/configuration/outbound/tuic/)）和使用 HTTP/2 或 HTTP/3 的 HTTP 客户端现在共用 [HTTP/2](/configuration/shared/http2/) 和 [QUIC](/configuration/shared/quic/) 参数。

因此，Hysteria v1 的调优字段 `recv_window_conn`、`recv_window`、`recv_window_client`、`max_conn_client` 和 `disable_mtu_discovery` 已废弃，将在 sing-box 1.16.0 中移除。

**24**:

TLS 中内嵌的 ACME 选项已废弃，由[证书提供者](/configuration/shared/certificate-provider/)系统取代，可通过新增的 TLS 字段 [`certificate_provider`](/configuration/shared/tls/#certificate_provider) 引用。[ACME](/configuration/shared/certificate-provider/acme/) 提供者新增 `account_key`、`key_type`、`profile`（包括 IP 地址证书）和 `http_client` 选项，[DNS-01 验证](/configuration/shared/dns01_challenge/)提供者新增 `ttl`、`propagation_delay`、`propagation_timeout`、`resolvers` 和 `override_domain` 选项。参阅[迁移指南](/migration/#迁移内联-acme-到证书提供者)。

**25**:

参阅 [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) 和 [Tailscale](/configuration/shared/certificate-provider/tailscale/)。

**26**:

出站 TLS 新增 [`spoof`](/configuration/shared/tls/#spoof) 和 [`spoof_method`](/configuration/shared/tls/#spoof_method) 字段，路由规则动作新增 [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) 和 [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) 字段。启用后，会在真实握手之前发送一条携带白名单内 SNI 的伪造 ClientHello，以误导按 SNI 过滤流量的中间设备。在 Linux 和 macOS 上需要 `CAP_NET_RAW` + `CAP_NET_ADMIN` 或 root 权限，在 Windows 上需要管理员权限（不支持 ARM64）。

**27**:

出站 TLS 的 [`engine`](/configuration/shared/tls/#engine) 新增 `windows` 选项值，可在 Windows 内部版本 17763 或更高版本上通过 SSPI 使用 Schannel 进行 TLS 握手。

出站 TLS 的 `engine` 新增 `apple` 选项值，可通过 `Network.framework` 进行 TLS 握手。[HTTP 客户端的 `engine`](/configuration/shared/http-client/#engine) 新增 `apple` 选项值，可通过 `NSURLSession` 发送 HTTP 请求。

**28**:

新增的 [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) 字段可在 tailnet 的 22 端口运行 Tailscale SSH 服务器，访问权限由 Tailscale 管理控制台中的 SSH ACL 控制。

[Tailscale](/configuration/endpoint/tailscale/) 端点现在也支持 [Taildrop](https://tailscale.com/kb/1106/taildrop)。接收的文件保存在 [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) 配置的目录中。可通过图形界面客户端、Dashboard 或 `sing-box api` 命令发送和管理文件。

**29**:

sing-box 现为配置提供 [JSON Schema](/configuration/schema/)，支持在兼容的编辑器中补全和验证配置。可通过新增的顶层字段 `$schema` 选择随文档发布的 Schema，也可通过新增的 `sing-box schema` 命令生成与当前二进制文件及其构建标记一致的 Schema。

**30**:

规则集的 [`tag`](/configuration/rule-set/#tag) 字段现接受标签列表，可一次性定义多个共用其他选项的规则集。`path` 或 `url` 中的 `{tag}` 占位符会替换为对应的标签。新增的 [`initial_path`](/configuration/rule-set/#initial_path) 选项可为远程规则集提供初始内容。

**31**:

全新的 [sing-box for Desktop](/clients/desktop/) 客户端提供与其他标准 sing-box 图形界面客户端一致的体验，支持 Windows 10 及以上版本（x64 / x86 / arm64）和 Linux（x64 / arm64 / armv7l），通过 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 发布。

**32**:

iOS 版 [sing-box for Apple](/clients/apple/) 客户端新增越狱版本，适用于采用 rootless 越狱的 iOS 15.0 及以上版本，通过 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 以 `.deb` 软件包（`SFI-iphoneos-arm64.deb`）形式发布。相较于 App Store 和 TestFlight 版本，越狱版可在设备上运行 [Tailscale SSH 服务器](/configuration/endpoint/tailscale/#ssh_server)，并在路由和 DNS 规则中支持[进程匹配](/configuration/route/rule/#process_name)。

**33**:

Linux 软件包和 Docker 镜像现通过四个渠道发布，分别为 `sing-box` / `latest`（稳定版）、`sing-box-beta` / `latest-beta`（稳定分支预发布版）、`sing-box-testing` / `latest-testing`（测试分支）和 `sing-box-oldstable` / `latest-oldstable`（上一稳定分支）。

**34**:

由于维护困难，编译 sing-box 1.14.0 至少需要 Go 1.25。

#### 1.14.0-rc.5

* 修复与改进

#### 1.13.21

* 修复与改进

#### 1.14.0-rc.4

* 修复与改进

#### 1.13.20

* 修复与改进

#### 1.14.0-rc.2

* 将 Apple 平台客户端迁移至新的 Apple 开发者账户 **1**
* 修复与改进

**1**:

macOS 独立版客户端不会继承配置文件和设置，参阅[迁移指南](/migration/#迁移-macos-独立版客户端数据-迁移-macos-standalone-客户端数据)。

#### 1.14.0-rc.1

* 修复与改进

#### 1.13.19

* 修复与改进

#### 1.14.0-beta.16

* 修复与改进

#### 1.14.0-beta.15

* 新增 `api` 命令 **1**
* 新增 Taildrop 支持 **2**
* Tailscale 端点新增 `listen_port` 选项
* 修复与改进

**1**:

新增的 `sing-box api` 命令是 [API 服务](/configuration/service/api/)的命令行客户端，提供与图形界面客户端和 Dashboard 相同的操作。

**2**:

[Tailscale](/configuration/endpoint/tailscale/) 端点现支持 Tailscale 的文件共享功能 [Taildrop](https://tailscale.com/kb/1106/taildrop)。接收的文件保存在新增选项 [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) 配置的目录中（默认为 `Taildrop`）。可通过图形界面客户端、Dashboard 或新增的 `sing-box api` 命令发送和管理文件。

#### 1.14.0-beta.14

* 修复与改进

#### 1.13.18

* 将 naiveproxy 更新至 v150.0.7871.63-1
* 修复与改进

#### 1.14.0-beta.10

* 修复与改进

#### 1.14.0-beta.7

* Hysteria2 新增 Chrome QUIC 指纹模拟功能 **1**
* 将 quic-go 更新至 v0.61.0
* 将 tailscale 更新至 v1.102.1
* 将 gvisor 更新至 20260727.0
* 修复与改进

**1**:

Hysteria2 客户端连接默认模拟 Chrome 的 QUIC 握手，使流量更难通过握手指纹识别。由于 Chrome 不声明支持 Ed25519，使用 Ed25519 证书的服务器将无法完成握手，参阅 [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)。

#### 1.14.0-beta.5

* 默认移除 AnyTLS 请求中的客户端元数据 **1**
* 将 naiveproxy 更新至 v150.0.7871.63-1
* 修复与改进

**1**:

我们发现 AnyTLS 客户端实现会上传一些元数据，而**开源服务器并不使用这些数据**。有报告称部分供应商利用这些数据对用户进行画像和区别对待。我们现在默认将此字段留空，并允许自定义，参阅 [AnyTLS 客户端元数据](/manual/misc/anytls-client-metadata/)。

#### 1.13.16

* 默认移除 AnyTLS 请求中的客户端元数据 **1**
* 修复与改进

**1**:

我们发现 AnyTLS 客户端实现会上传一些元数据，而**开源服务器并不使用这些数据**。有报告称部分供应商利用这些数据对用户进行画像和区别对待。我们现在默认将此字段留空，并允许自定义，参阅 [AnyTLS 客户端元数据](/manual/misc/anytls-client-metadata/)。

#### 1.14.0-beta.4

* 修复与改进

#### 1.13.15

* 修复与改进

#### 1.14.0-beta.2

* 新增 [JSON Schema](/configuration/schema/) 支持 **1**
* 修复与改进

**1**:

sing-box 现为配置提供 JSON Schema，支持在兼容的编辑器中补全和验证配置。可通过新增的顶层字段 `$schema` 选择随文档发布的 Schema，也可通过新增的 `sing-box schema` 命令生成与当前二进制文件及其构建标记一致的 Schema。

我们还改进了 macOS、Android、Windows 和 Linux 图形界面客户端的 JSON 编辑体验，并新增基于 Schema 的补全支持。

#### 1.14.0-beta.1

* 修正规则集匹配语义未定义的问题 **1**
* 新增 DNS 响应并行评估支持 **2**
* 修复与改进

**1**:

我们一直将规则集的匹配方式描述为合并匹配，即把规则集中各条规则的字段视为已合并到引用它的规则中。然而，只有当规则集仅包含一条未设置 `invert` 的 `default` 规则时，这种描述才符合直觉。现在仅在这种情况下使用合并匹配。其他被引用的规则集均作为 `other field` 匹配，只要其中任意一条规则独立匹配，规则集即匹配。此次修正涉及的旧行为实际上没有明确定义，既违反直觉又难以理解，因此我们不认为这是破坏性变更，除非配置本来就能用，作者自己却不知道为什么。

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) 动作现可为每个响应分配一个 `tag`，使多个已评估的响应同时存在，并可通过带标签的 [`match_response`](/configuration/dns/rule/#match_response) 规则选用。新增的 [`race`](/configuration/dns/rule_action/#race) 字段允许依赖响应的规则并行竞争，最先匹配的规则生效，其余查询随即取消。新增的 `speculative` 选项允许在竞态规则尚未判定时提前发起 `evaluate` 和 `route` 查询，从而降低延迟，但部分查询结果可能不会被使用。

#### 1.14.0-alpha.50

* 改进 OpenVPN 互操作性 **1**
* 改进 OpenConnect 互操作性 **2**
* 新增 Fortinet 主机检查支持 **3**
* 修复与改进

**1**:

OpenVPN 客户端和服务器现支持静态密钥模式、更多旧版加密和摘要算法，以及与 OpenVPN 兼容的证书用途、密钥用法、扩展密钥用法和证书配置方案检查，可与更多现有部署互通。此外还支持更多 OpenVPN 选项，用于隧道寻址、MSS 计算、重放窗口、计时器和 TLS 重新协商。新增的 [OpenVPN DNS 服务器](/configuration/dns/server/openvpn/)既可使用 OpenVPN 服务器推送的新版 DNS 选项，也可使用旧版选项，sing-box 服务器也可推送这两种选项。

**2**:

OpenConnect 客户端现支持复用已有认证会话、OIDC Bearer 认证、更多平台和 AnyConnect 移动端身份字段、AnyConnect 压缩，以及对 MTU、DPD 和重连时间、TCP 保活、TLS 信任和证书固定的控制。新增的 [OpenConnect DNS 服务器](/configuration/dns/server/openconnect/)可使用服务器推送的分域 DNS 解析器，也可在启用相应选项后使用推送的通用解析器。

**3**:

[OpenConnect 客户端](/configuration/endpoint/openconnect/)端点现可通过新增的 [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) 选项提交 Fortinet 主机检查结果。

#### 1.14.0-alpha.48

* AnyConnect 新增单点登录支持 **1**
* [桌面客户端应用](/clients/desktop/)新增 Linux 支持 **2**
* 修复与改进

**1**:

[OpenConnect 客户端](/configuration/endpoint/openconnect/)端点现支持通过 sing-box 图形界面客户端对 Cisco AnyConnect 服务器进行 SSO（单点登录）认证。

**2**:

适用于 Linux（x64 / arm64 / armv7l）的 [sing-box for Desktop](/clients/desktop/) 客户端现可从 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 下载。

#### 1.14.0-alpha.47

* 新增 OpenVPN 客户端和服务器支持 **1**
* 新增 OpenConnect 客户端支持 **2**
* 修复与改进

**1**:

新增的 [OpenVPN 客户端](/configuration/endpoint/openvpn-client/)和 [OpenVPN 服务器](/configuration/endpoint/openvpn-server/)端点兼容标准 OpenVPN 客户端和服务器。可通过 sing-box 图形界面客户端和 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 进行交互式客户端认证。

**2**:

新增的 [OpenConnect 客户端](/configuration/endpoint/openconnect/)端点支持 Cisco AnyConnect、GlobalProtect、Fortinet、F5、Pulse Connect Secure 和 Juniper Network Connect VPN 服务器。可通过 sing-box 图形界面客户端和 [Dashboard](https://github.com/SagerNet/sing-box-dashboard) 进行交互式认证。

#### 1.14.0-alpha.46

* 规则集现支持多个标签 **1**
* 新增 UDP NAT 选项 **2**
* 修复与改进

**1**:

规则集的 [`tag`](/configuration/rule-set/#tag) 字段现接受标签列表，可一次性定义多个共用其他选项的规则集。`path` 或 `url` 中的 `{tag}` 占位符会替换为对应的标签。

**2**:

新增的 [UDP NAT](/configuration/shared/udp-nat/) 字段 [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)、[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) 和 [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) 可为 TUN 和 TProxy 入站以及 WireGuard 端点配置 NAT 映射和过滤行为，以及 UDP NAT 会话数上限。

#### 1.14.0-alpha.45

* 改进 Windows 客户端应用 **1**
* 修复与改进

**1**:

[Windows 客户端](/clients/desktop/)现内置更新程序，支持通过 Windows 原生共享功能分享 sing-box 配置文件和 JSON 文件，并修复了 Tailscale SSH 终端。图形界面客户端中的 [Tailscale SSH 服务器](/configuration/endpoint/tailscale/#ssh_server)现可为任意本地用户开启会话，命令行客户端仍仅限于运行 sing-box 的用户。此外，默认会拒绝使用与网络无关权限的配置，可启用不安全模式允许此类配置。

#### 1.14.0-alpha.44

* 推出[全新的 Windows 客户端应用](/clients/desktop/) **1**
* 修复与改进

**1**:

全新的 [Windows 客户端](/clients/desktop/)提供与其他标准 sing-box 图形界面客户端一致的体验，支持 Windows 10 及以上版本（x64 / x86 / arm64），安装程序可从 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 下载（`SFW-<version>-<architecture>.exe`）。

#### 1.14.0-alpha.43

* 新增网络命名空间支持 **1**
* 修复与改进

**1**:

新增的 [`network_namespaces`](/configuration/network-namespace/) 选项为入站和出站定义 Linux 网络命名空间。可通过 TUN 新增的 [`netns`](/configuration/inbound/tun/#netns) 字段以及[监听](/configuration/shared/listen/#netns)和[拨号](/configuration/shared/dial/#netns)中现有的 `netns` 字段按标签引用。

[`unshare`](/configuration/network-namespace/unshare/) 类型可在启动时创建命名空间，无需 root 权限。以普通用户身份运行的 sing-box 可在命名空间中提供 TUN（包括 `auto_route` 和 `auto_redirect`），可通过 `nsenter` 进入该命名空间。

#### 1.14.0-alpha.42

* 修复与改进

#### 1.14.0-alpha.41

* Windows 新增 bridge 支持 **1**
* bridge 新增 `preferred_by` 支持 **2**
* Hysteria2 Realm 新增 IP 版本限制 **3**
* Hysteria2 Realm 新增端口映射功能 **4**
* 修复与改进

**1**:

Windows 现支持 [`bridge`](/configuration/outbound/bridge/) 出站，通过 WinDivert 实现，需要管理员权限。

**2**:

[`bridge`](/configuration/outbound/bridge/) 出站现可与 [`preferred_by`](/configuration/route/rule/#preferred_by) 路由规则项配合使用。建议在 `route` 规则中使用 `preferred_by` 作为前置条件。它仅在[预匹配](/configuration/shared/pre-match/)阶段匹配，并会排除无法路由的本地地址。

**3**:

新增的入站和出站字段 [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) 可将 Realm 连接（包括 STUN、打洞及由此建立的 QUIC 路径）限制为单一 IP 版本。

**4**:

新增的入站和出站字段 [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) 可通过 UPnP 或 NAT-PMP 在本地网关上维持 UDP 端口映射，从而提高在支持此功能的网关后打洞的可靠性。

#### 1.14.0-alpha.40

* 新增 bridge 出站 **1**
* 修复与改进

**1**:

新增的 `bridge` 出站相当于三层的 `direct`，可将来自 TUN 或其他三层端点的三层流量（TCP、UDP 和 ICMP）直接从网络接口转发出去，无需从三层转换到四层。此功能需要特权，支持 Linux、macOS、已获取 root 权限的 Android 和已越狱的 iOS。

参阅 [Bridge](/configuration/outbound/bridge/)。

#### 1.14.0-alpha.39

* 新增三层转发支持 **1**
* 修复与改进

**1**:

在 sing-box 1.13.0 引入的 ICMP 代理支持基础上，来自三层入站（TUN、WireGuard 和 Tailscale）的 TCP 和 UDP 流量现在可以直接在三层转发到 WireGuard 和 Tailscale 端点，无需从三层转换到四层。

参阅[预匹配](/configuration/shared/pre-match/)。

#### 1.14.0-alpha.38

* 新增 Snell 协议支持 **1**
* 修复与改进

**1**:

Surge 认为闭源并限制传播可以保持 [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) 的隐蔽性，但到了 2026 年，这已不可能。考虑到 Snell 仍具备其他随机流量协议所没有的优势，例如保留完整 TCP 语义的多路复用和多样的流量特征，我们选择[用 Go 实现 Snell](https://github.com/SagerNet/sing-snell)，以免重复造轮子。除 v5 的 QUIC 代理外，所有功能均已实现，行为尽可能与官方实现一致，性能至少与之持平。

参阅 [Snell 入站](/configuration/inbound/snell/)和 [Snell 出站](/configuration/outbound/snell/)。

#### 1.13.14

* 修复与改进

#### 1.14.0-alpha.33

* 新增 iOS 越狱版本 **1**
* 修复与改进

**1**:

iOS 版 [sing-box for Apple](/clients/apple/) 客户端新增越狱版本，适用于采用 rootless 越狱的 iOS 15.0 及以上版本，通过 [GitHub Releases](https://github.com/SagerNet/sing-box/releases) 以 `.deb` 软件包（`SFI-iphoneos-arm64.deb`）形式发布。相较于 App Store 和 TestFlight 版本，越狱版可在设备上运行 [Tailscale SSH 服务器](/configuration/endpoint/tailscale/#ssh_server)，并在路由和 DNS 规则中支持[进程匹配](/configuration/route/rule/#process_name)（`process_name`、`process_path`、`user` 等）。

#### 1.14.0-alpha.32

* API 服务新增 Dashboard 支持 **1**
* 新增 USB/IP 服务 **2**
* 修复与改进

**1**:

[sing-box API 服务](/configuration/service/api/)现可下载、更新 [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard)，并直接通过其监听端口提供访问。可通过新增的 [`dashboard`](/configuration/service/api/#dashboard) 选项进行配置。

**2**:

新增的 [USB/IP 服务器](/configuration/service/usbip-server/)和 [USB/IP 客户端](/configuration/service/usbip-client/)服务通过 [USB/IP](https://usbip.sourceforge.net/) 协议导出和导入 USB 设备。它们基于 [sing-usbip](https://github.com/SagerNet/sing-usbip) 构建，在保持与标准 USB/IP 互操作性的同时支持热插拔。要导出配置中指定的本地设备（`provider: default`），需在 Linux、Windows 或 macOS 上以提升的权限运行 CLI（macOS 还需使用启用 CGO 的构建并关闭系统完整性保护）。使用 `provider: dynamic` 时，设备由 macOS 和 Android 图形界面客户端或 [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 在运行时通过 API 服务提供。

#### 1.14.0-alpha.31

* 修复与改进

#### 1.14.0-alpha.30

* 推出 sing-box API 服务 **1**
* Apple 和 Android 客户端推出远程控制功能 **2**
* 推出 sing-box Dashboard **3**
* 修复与改进

**1**:

新增的 [sing-box API 服务](/configuration/service/api/)是一个 gRPC 服务器，可用于观察和控制正在运行的 sing-box 实例。它提供与图形界面客户端在本地使用的相同接口，包括服务状态、日志、出站组（选择和 URL 测试）、Clash 模式、连接跟踪，以及网络质量测试、STUN 测试和 Tailscale 操作等工具。

**2**:

Apple 平台和 Android 的图形界面客户端现可控制运行 API 服务的远程 sing-box 实例。在设置中管理远程服务器（URL 和密钥）后，即可在仪表盘、日志、连接、分组和工具页面切换本地服务和远程实例。

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) 是为 API 服务新开发的 Web 客户端，使用体验与图形界面客户端基本一致。公共实例位于 <http://sing-box-dashboard.sagernet.org> （快捷地址为 dash.sing-box.app）。

#### 1.14.0-alpha.29

* 修复与改进

#### 1.13.13

* 修复与改进

#### 1.14.0-alpha.27

* 新增 Tailscale SSH 服务器 **1**
* 修复与改进

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) 端点新增 [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) 字段，可在 tailnet 的 22 端口运行 Tailscale SSH 服务器。访问权限由 Tailscale 管理控制台中的 SSH ACL 控制，每个连接都会映射到一个本地用户（具体行为因平台而异，暂不支持 iOS 和 tvOS）。该字段可设为 `true`（等同于 `{ "enabled": true }`），也可设为对象，额外配置 [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty)、[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) 和 [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding)。

#### 1.14.0-alpha.26

* Hysteria2 新增 gecko 混淆 **1**
* 修复与改进

**1**:

[Hysteria2 入站](/configuration/inbound/hysteria2/#obfstype)和[出站](/configuration/outbound/hysteria2/#obfstype)在现有 `salamander` 之外新增 QUIC 流量混淆类型 `gecko`。Gecko 支持配置 [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size)（默认 512）和 [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)（默认 1200）字段。

#### 1.14.0-alpha.25

* 撤销对 Tailscale 端点拨号字段的废弃决定，并移除 `control_http_client` **1**
* 修复与改进

**1**:

移除 `1.14.0-alpha.13` 中为 [Tailscale](/configuration/endpoint/tailscale/) 端点引入的 `control_http_client` 字段，并撤销对[拨号字段](/configuration/endpoint/tailscale/#拨号字段)的废弃决定。

#### 1.13.12

* 将 naiveproxy 更新至 v148.0.7778.96-1
* 修复与改进

#### 1.14.0-alpha.22

* 新增 Hysteria Realm 服务和 Hysteria2 NAT 穿透支持 **1**
* 修复与改进

**1**:

新增的 [Hysteria Realm 服务](/configuration/service/hysteria-realm/)为 Hysteria2 NAT 穿透提供会合服务。位于 NAT 后的 Hysteria2 服务器通过新增的入站字段 [`realm`](/configuration/inbound/hysteria2/#realm) 向 Realm 注册，客户端通过新增的出站字段 [`realm`](/configuration/outbound/hysteria2/#realm) 经由 Realm 连接到服务器。

#### 1.14.0-alpha.21

* 允许自定义 TUN DNS 模式，默认劫持接口 DNS **1**
* 新增 mDNS DNS 服务器 **2**
* 新增 DNS 规则项 `preferred_by` **3**
* 本地 DNS 服务器新增基于邻居信息的主机名解析功能 **4**
* 将 NaiveProxy 更新至 148.0.7778.96-1
* 新增更多 TLS 伪装方法和路由规则动作支持 **5**
* 修复与改进

**1**:

TUN 入站新增 [`dns_mode`](/configuration/inbound/tun/#dns_mode) 和 [`dns_address`](/configuration/inbound/tun/#dns_address)。默认的 `hijack` 模式现在会设置平台原生的接口 DNS（Linux 上使用 `systemd-resolved`，Windows 和 Apple 平台上按接口设置 DNS），并在平台层面劫持 DNS。Linux 上使用 `iproute2` 规则，启用 `auto_redirect` 时使用 nftables DNAT。Windows 上启用 `strict_route` 时使用 WFP 过滤器。

**2**:

新增的 [mDNS DNS 服务器](/configuration/dns/server/mdns/)通过组播在本地网络上发送查询。默认的[本地 DNS 服务器](/configuration/dns/server/local/)现在也可解析 `*.local.` 和 IPv4/IPv6 链路本地地址的反向解析区域。

**3**:

新增的 [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS 规则项用于匹配所列 DNS 服务器优先解析的域名。支持的服务器类型有 `hosts`、`local`、`mdns`、`tailscale` 和 `resolved`。[Tailscale](/configuration/dns/server/tailscale/)、[Hosts](/configuration/dns/server/hosts/) 和 [Resolved](/configuration/dns/server/resolved/) 示例页面已更新，使用该规则项取代原先的 `evaluate` + `ip_accept_any` + `respond` 组合。

**4**:

本地 DNS 服务器新增 [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) 选项。对于所列后缀（均以 `.` 开头，例如 `[".", ".lan"]`）下的单标签主机名，其 A/AAAA 查询将由[邻居解析器](/configuration/shared/neighbor/)回答，不再发送至上游。

**5**:

新增 `wrong-ack`、`wrong-md5` 和 `wrong-timestamp` [伪装方法](/configuration/shared/tls/#spoof_method)，并在路由规则动作中新增 [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) 和 [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method)，无需配置出站 TLS 即可按规则启用 TLS 伪装。

#### 1.14.0-alpha.20

* 修复与改进

#### 1.14.0-alpha.19

* 格式化时保留注释
* SSH 出站新增加密算法、MAC 和密钥交换算法选项 **1**
* 新增 DNS 查询超时选项 **2**
* 修复与改进

**1**:

参阅 [SSH](/configuration/outbound/ssh/#cipher)。

**2**:

新增 [`dns.timeout`](/configuration/dns/#timeout)，可通过 [DNS 规则动作](/configuration/dns/rule_action/#timeout)和 [`resolve` 路由规则动作](/configuration/route/rule_action/#timeout)针对单次查询覆盖该值。此外，[`domain_resolver`](/configuration/shared/dial/#domain_resolver) 新增 `timeout` 字段。

#### 1.14.0-alpha.18

* 新增 Windows TLS 引擎 **1**
* 修复与改进

**1**:

出站 TLS 的 [`engine`](/configuration/shared/tls/#engine) 新增 `windows` 选项值，可通过 SSPI 使用 Schannel 进行 TLS 握手。仅适用于 Windows 内部版本 17763 或更高版本（Windows 10 版本 1809、Windows Server 2019 或更高版本）。只有 Windows 11、Windows Server 2022 及更高版本支持协商 TLS 1.3。

#### 1.13.11

* 修复 1.13.9 引入的进程查找失败问题
* 修复与改进

#### 1.14.0-alpha.16

* ACME 新增用于 IP 地址证书的配置方案支持 **1**
* 修复与改进

**1**:

参阅 [ACME 证书提供者](/configuration/shared/certificate-provider/acme/#profile)。

#### 1.13.10

* 修复 1.13.9 引入的进程查找失败问题

#### 1.14.0-alpha.15

* Tailscale DNS 新增搜索域支持 **1**
* 修复与改进

**1**:

参阅 [Tailscale DNS 服务器](/configuration/dns/server/tailscale/#accept_search_domain)。

#### 1.13.9

* 修复与改进

#### 1.14.0-alpha.13

* 统一 HTTP 客户端 **1**
* 新增 Apple HTTP 和 TLS 引擎 **2**
* 统一 HTTP/2 和 QUIC 参数 **3**
* 新增 TLS 伪装功能 **4**
* 修复与改进

**1**:

新增的顶层选项 [`http_clients`](/configuration/shared/http-client/) 可定义可复用的 HTTP 客户端，包括引擎、版本、拨号器、TLS、HTTP/2 和 QUIC 参数。发起出站 HTTP 请求的组件（远程规则集、ACME 和 Cloudflare Origin CA 证书提供者、DERP 的 `verify_client_url` 和 Tailscale 的 `control_http_client`）现可使用内嵌 HTTP 客户端对象或 `http_clients` 条目的标签，取代原先各组件内嵌的拨号和 TLS 字段。

[`route.default_http_client`](/configuration/route/#default_http_client) 用于选择远程规则集的默认 HTTP 客户端，留空时使用 `http_clients` 中的首个条目。旧版回退行为（`http_clients` 完全为空时使用默认出站）已废弃，将与远程规则集的旧版 `download_detour` 选项和 Tailscale 端点的旧版拨号器字段一同在 sing-box 1.16.0 中移除。

**2**:

Apple 平台在以下两处分别提供了新的 `apple` 引擎。

* [HTTP 客户端的 `engine`](/configuration/shared/http-client/#engine) 通过 `NSURLSession` 发送 HTTP 请求。
* 出站 TLS 的 [`engine`](/configuration/shared/tls/#engine) 通过 `Network.framework` 为直连 TCP TLS 客户端连接执行 TLS 握手。

两种引擎都有平台限制，详见对应字段的文档。

**3**:

基于 QUIC 的出站（[Hysteria](/configuration/outbound/hysteria/)、[Hysteria2](/configuration/outbound/hysteria2/)、[TUIC](/configuration/outbound/tuic/)）和使用 HTTP/2 或 HTTP/3 的 HTTP 客户端现在共用 [HTTP/2](/configuration/shared/http2/) 和 [QUIC](/configuration/shared/quic/) 参数（`idle_timeout`、`keep_alive_period`、`stream_receive_window`、`connection_receive_window`、`max_concurrent_streams`、`initial_packet_size`、`disable_path_mtu_discovery`）。

因此，Hysteria v1 的调优字段 `recv_window_conn`、`recv_window`、`recv_window_client`、`max_conn_client` 和 `disable_mtu_discovery` 已废弃，将在 sing-box 1.16.0 中移除。

**4**:

出站 TLS 新增 [`spoof`](/configuration/shared/tls/#spoof) 和 [`spoof_method`](/configuration/shared/tls/#spoof_method) 字段。启用后，会在真实握手之前发送一条携带白名单内 SNI 的伪造 ClientHello，以误导按 SNI 过滤流量的中间设备。在 Linux 和 macOS 上需要 `CAP_NET_RAW` + `CAP_NET_ADMIN` 或 root 权限，在 Windows 上需要管理员权限（不支持 ARM64）。不允许将 IP 地址常值用作服务器名称。

#### 1.14.0-alpha.12

* 修复 FakeIP DNS 服务器在未配置相应地址类型时未返回 SUCCESS 的问题
* 修复与改进

#### 1.13.8

* 将 naiveproxy 更新至 v147.0.7727.49-1
* 修复 FakeIP DNS 服务器在未配置相应地址类型时未返回 SUCCESS 的问题
* 修复与改进

#### 1.14.0-alpha.11

* 新增乐观 DNS 缓存 **1**
* 将 NaiveProxy 更新至 147.0.7727.49
* 修复与改进

**1**:

乐观 DNS 缓存会立即返回已过期的缓存响应，同时在后台刷新，从而降低重复查询的长尾延迟。可通过 DNS 选项 [`optimistic`](/configuration/dns/#optimistic) 启用，并通过新增的缓存文件选项 [`store_dns`](/configuration/experimental/cache-file/#store_dns) 在重启后保留缓存。DNS 规则动作和 `resolve` 路由规则动作还提供了可针对单次查询设置的 [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) 字段。

因此，DNS 选项 `independent_cache` 和缓存文件选项 `store_rdrc`（由 `store_dns` 取代）已废弃，均将在 sing-box 1.16.0 中移除。参阅[迁移指南](/migration/#迁移独立-dns-缓存-迁移-independent-dns-cache)。

#### 1.14.0-alpha.10

* 新增 `evaluate` DNS 规则动作和响应匹配字段 **1**
* `ip_version` 和 `query_type` 现在也对内部 DNS 查询生效 **2**
* 路由规则、DNS 规则和无头规则新增 `package_name_regex` 规则项 **3**
* 新增 cloudflared 入站 **4**
* 修复与改进

**1**:

响应匹配字段（[`response_rcode`](/configuration/dns/rule/#response_rcode)、[`response_answer`](/configuration/dns/rule/#response_answer)、[`response_ns`](/configuration/dns/rule/#response_ns) 和 [`response_extra`](/configuration/dns/rule/#response_extra)）用于匹配已评估的 DNS 响应。通过新增的 [`match_response`](/configuration/dns/rule/#match_response) 字段启用这些字段，响应由此前的 [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS 规则动作提供。也可通过 [`respond`](/configuration/dns/rule_action/#respond) 动作直接返回已评估的响应。

因此，DNS 规则中的旧版地址过滤字段（未设置 `match_response` 时使用的 `ip_cidr` 和 `ip_is_private`）、旧版 DNS 规则动作选项 `strategy` 和旧版 DNS 规则项 `rule_set_ip_cidr_accept_empty` 均已废弃，将在 sing-box 1.16.0 中移除。参阅[迁移指南](/migration/#迁移地址筛选字段到响应匹配)。

**2**:

DNS 规则中的 `ip_version` 和 `query_type`，以及所引用规则集中的 `query_type`，现对每次 DNS 规则评估都生效，包括未指定 DNS 服务器的内部域名解析所触发的匹配（例如未设置 `server` 的 `resolve` 路由规则动作）。同一份 DNS 配置中不再允许将这些字段与第 **1** 项中废弃的旧版 DNS 字段混用，否则将拒绝启动。参阅[迁移指南](/migration/#dns-规则中的-ip_version-和-query_type-行为更改)。

**3**:

参阅[路由规则](/configuration/route/rule/#package_name_regex)、[DNS 规则](/configuration/dns/rule/#package_name_regex)和[无头规则](/configuration/rule-set/headless-rule/#package_name_regex)。

**4**:

参阅 [Cloudflared](/configuration/inbound/cloudflared/)。

#### 1.13.7

* 修复与改进

#### 1.13.6

* 修复与改进

#### 1.14.0-alpha.8

* Hysteria2 新增 BBR 配置方案和端口跳跃间隔随机化 **1**
* 修复与改进

**1**:

参阅 [Hysteria2 入站](/configuration/inbound/hysteria2/#bbr_profile)和 [Hysteria2 出站](/configuration/outbound/hysteria2/#bbr_profile)。

#### 1.13.5

* 修复与改进

#### 1.14.0-alpha.7

* 修复与改进

#### 1.13.4

* 修复与改进

#### 1.14.0-alpha.4

* 将 ACME 支持重构为证书提供者系统 **1**
* 新增 Cloudflare Origin CA 证书提供者 **2**
* 新增 Tailscale 证书提供者 **3**
* 修复与改进

**1**:

参阅[证书提供者](/configuration/shared/certificate-provider/)和[迁移指南](/migration/#迁移内联-acme-到证书提供者)。

**2**:

参阅 [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca)。

**3**:

参阅 [Tailscale](/configuration/shared/certificate-provider/tailscale)。

#### 1.13.3

* 发布版本新增 OpenWrt 和 Alpine APK 软件包 **1**
* 将支持范围扩展至 macOS 10.13 High Sierra **2**
* OCM 服务的 Responses API 新增 WebSocket 支持 **3**
* 修复与改进

**1**:

Alpine APK 文件名使用 `linux` 以区别于使用 `openwrt` 前缀的 OpenWrt APK。

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

旧版 macOS 二进制文件（后缀为 `-legacy-macos-10.13`）现支持 macOS 10.13 High Sierra，使用带有 [SagerNet/go](https://github.com/SagerNet/go) 补丁的 Go 1.25 构建。

**3**:

参阅 [OCM](/configuration/service/ocm)。

#### 1.12.24

* 修复与改进

#### 1.14.0-alpha.2

* 发布版本新增 OpenWrt 和 Alpine APK 软件包 **1**
* 将支持范围扩展至 macOS 10.13 High Sierra **2**
* OCM 服务的 Responses API 新增 WebSocket 支持 **3**
* 修复与改进

**1**:

Alpine APK 文件名使用 `linux` 以区别于使用 `openwrt` 前缀的 OpenWrt APK。

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

旧版 macOS 二进制文件（后缀为 `-legacy-macos-10.13`）现支持 macOS 10.13 High Sierra，使用带有 [SagerNet/go](https://github.com/SagerNet/go) 补丁的 Go 1.25 构建。

**3**:

参阅 [OCM](/configuration/service/ocm)。

#### 1.14.0-alpha.1

* 新增 `source_mac_address` 和 `source_hostname` 规则项 **1**
* TUN 新增 `include_mac_address` 和 `exclude_mac_address` 选项 **2**
* 将 NaiveProxy 更新至 145.0.7632.159 **3**
* 修复与改进

**1**:

新增规则项，可通过邻居解析按 MAC 地址和主机名匹配局域网设备。支持 Linux、macOS，以及 Android 和 macOS 上的图形界面客户端。

参阅[路由规则](/configuration/route/rule/#source_mac_address)、[DNS 规则](/configuration/dns/rule/#source_mac_address)和[邻居解析](/configuration/shared/neighbor/)。

**2**:

可按 MAC 地址限定哪些设备使用 TUN 路由，或将指定设备排除在外。仅支持同时启用 `auto_route` 和 `auto_redirect` 的 Linux 系统。

参阅 [TUN](/configuration/inbound/tun/#include_mac_address)。

**3**:

本次更新由 Project S 维护，更新的是 Chromium 代码库，并非 NaiveProxy 官方更新。

#### 1.13.2

* 修复与改进

#### 1.13.1

* 修复与改进

#### 1.12.14

* 将修复移植至旧版分支

#### 1.13.0

自 1.12 以来的重要变化

* 新增 NaiveProxy 出站 **1**
* `auto_redirect` 新增预匹配支持 **2**
* 改进 `auto_redirect` **3**
* 新增 Chrome 根证书库选项 **4**
* 为 ACME DNS-01 验证提供者新增选项 **5**
* Linux 和 Windows 新增 Wi-Fi 状态支持 **6**
* TLS 选项新增曲线偏好、公钥 SHA-256 固定、双向 TLS（mTLS）和 ECH `query_server_name` **7**
* 新增 kTLS 支持 **8**
* 新增 ICMP 回显（ping）代理支持 **9**
* 新增 `interface_address`、`network_interface_address` 和 `default_interface_address` 规则项 **10**
* 新增路由规则项 `preferred_by` **11**
* 改进 `local` DNS 服务器 **12**
* 监听和拨号字段新增 `disable_tcp_keep_alive`、`tcp_keep_alive` 和 `tcp_keep_alive_interval` 选项 **13**
* 拨号字段新增 `bind_address_no_port` 选项 **14**
* Tailscale 端点新增系统接口、中继服务器和标签通告选项 **15**
* 新增 Claude Code Multiplexer 服务 **16**
* 新增 OpenAI Codex Multiplexer 服务 **17**
* 重构 Apple 和 Android 客户端的图形界面
* Apple 和 Android 客户端现支持通过 [QRS](https://github.com/qifi-dev/qrs) 共享配置
* Android 现支持通过 Xposed 防止 VPN 被检测
* 停止支持 go1.23 **18**
* 停止支持 Android 5.0 **19**
* 将 uTLS 更新至 v1.8.2 **20**
* 将 quic-go 更新至 v0.59.0
* 将 gVisor 更新至 v20250811
* 将 Tailscale 更新至 v1.92.4

**1**:

NaiveProxy 出站现支持 QUIC、ECH、UDP over TCP 和可配置的 QUIC 拥塞控制。

仅适用于 Apple 平台、Android、Windows 和部分 Linux 架构。每个 Windows 发行版均包含 `libcronet.dll`，请确保该文件与 `sing-box.exe` 位于同一目录，或放在 `PATH` 列出的目录中。

参阅 [NaiveProxy 出站](/configuration/outbound/naive/)。

**2**:

`auto_redirect` 现允许根据路由规则让连接绕过 sing-box。

为此新增了规则动作 `bypass`。在预匹配阶段命中该动作时，连接会绕过 sing-box 直接建立。

此功能仅适用于启用了 `auto_redirect` 的 Linux 系统。

参阅[预匹配](/configuration/shared/pre-match/)和[规则动作](/configuration/route/rule_action/#bypass)。

**3**:

为解决兼容性问题，`auto_redirect` 现在默认拒绝 MPTCP 连接。可通过新增的 `exclude_mptcp` 选项改为让这些连接绕过 sing-box。

新增一条在系统默认规则（32766: main、32767: default）之后检查的 iproute2 回退规则，确保在系统路由表中找不到路由时，将流量路由至 sing-box 路由表。可通过 `auto_redirect_iproute2_fallback_rule_index` 自定义规则索引（默认为 32768）。

参阅 [TUN](/configuration/inbound/tun/#exclude_mptcp)。

**4**:

在 `mozilla` 之外新增证书库选项 `chrome`。两个证书库均会过滤掉位于中国的 CA 的证书。

参阅[证书](/configuration/certificate/#store)。

**5**:

参阅 [DNS-01 验证](/configuration/shared/dns01_challenge/)。

**6**:

sing-box 现可在 Linux 和 Windows 上监控 Wi-Fi 状态，从而支持基于 `wifi_ssid` 和 `wifi_bssid` 的路由规则。

参阅 [Wi-Fi 状态](/configuration/shared/wifi-state/)。

**7**:

参阅 [TLS](/configuration/shared/tls/)。

**8**:

为 TLS 入站新增 `kernel_tx` 和 `kernel_rx` 选项。在 Linux 5.1 及以上版本使用 TLS 1.3 时，可通过 `splice(2)` 将 TLS 处理卸载到内核。

参阅 [TLS](/configuration/shared/tls/)。

**9**:

sing-box 现可代理 ICMP 回显（ping）请求。路由规则新增 `icmp` 网络类型。支持从 TUN、WireGuard 和 Tailscale 入站转发至 Direct、WireGuard 和 Tailscale 出站。`reject` 动作也可以回复 ICMP 回显请求。

**10**:

新增按接口 IP 地址匹配的规则项，可用于路由规则、DNS 规则和规则集。

**11**:

匹配出站的首选路由。对于 Tailscale，匹配 MagicDNS 域名和对等节点允许的 IP 地址。对于 WireGuard，匹配对等节点允许的 IP 地址。

**12**:

`local` DNS 服务器现使用平台原生解析方式，在 Apple 平台上使用 `getaddrinfo`/libresolv，在 Linux 上使用 systemd-resolved DBus。可通过新增的 `prefer_go` 选项停用此行为。

参阅[本地 DNS](/configuration/dns/server/local/)。

**13**:

TCP 保活的默认初始等待时间已从 10 分钟缩短至 5 分钟。

参阅[拨号字段](/configuration/shared/dial/#tcp_keep_alive)。

**14**:

显式绑定源地址时，新增对 Linux 套接字选项 `IP_BIND_ADDRESS_NO_PORT` 的支持。

这样可以让多个连接复用同一个源端口，提高高并发代理场景下的可扩展性。

参阅[拨号字段](/configuration/shared/dial/#bind_address_no_port)。

**15**:

Tailscale 端点现可创建系统 TUN 接口，直接处理流量。新增 `relay_server_port` 和 `relay_server_static_endpoints` 选项，用于接收中继连接。新增 `advertise_tags` 选项，用于通告 ACL 标签。

参阅 [Tailscale 端点](/configuration/endpoint/tailscale/)。

**16**:

CCM（Claude Code Multiplexer）服务允许通过自定义令牌远程使用本地的 Claude Code 订阅，无需在远程客户端上进行 OAuth 认证。

参阅 [CCM](/configuration/service/ccm)。

**17**:

参阅 [OCM](/configuration/service/ocm)。

**18**:

由于维护困难，编译 sing-box 1.13.0 至少需要 Go 1.24。

**19**:

由于维护困难，sing-box 1.13.0 将是最后一个支持 Android 5.0 的版本，且仅通过单独提供的旧版构建（后缀为 `-legacy-android-5`）支持。

由于 Termux 要求 Android 7.0 或更高版本，独立二进制文件支持的最低 Android 版本已提高到 Android 6.0。

**20**:

本次更新修复了 Chrome 120 及更高版本的指纹缺少填充扩展的问题。

文档还新增了有关 uTLS 指纹识别风险的警告。由于架构上的根本限制，不建议使用 uTLS 规避审查。如需抵抗 TLS 指纹识别，请改用 NaiveProxy。

#### 1.12.23

* 修复与改进

#### 1.13.0-rc.5

* NaiveProxy 出站新增 `mipsle`、`mips64le`、`riscv64` 和 `loong64` 支持

#### 1.12.22

* 修复与改进

#### 1.13.0-rc.3

* 修复与改进

#### 1.12.21

* 修复与改进

#### 1.13.0-rc.2

* 修复与改进

#### 1.12.20

* 修复与改进

#### 1.13.0-rc.1

* 修复与改进

#### 1.12.19

* 修复与改进

#### 1.13.0-beta.8

* 为 `auto_redirect` 新增回退路由规则 **1**
* 修复与改进

**1**:

新增一条在系统默认规则（32766: main、32767: default）之后检查的 iproute2 回退规则，确保在系统路由表中找不到路由时，将流量路由至 sing-box 路由表。

可通过 `auto_redirect_iproute2_fallback_rule_index` 自定义规则索引（默认为 32768）。

#### 1.12.18

* 为 `auto_redirect` 新增回退路由规则 **1**
* 修复与改进

**1**:

新增一条在系统默认规则（32766: main、32767: default）之后检查的 iproute2 回退规则，确保在系统路由表中找不到路由时，将流量路由至 sing-box 路由表。

可通过 `auto_redirect_iproute2_fallback_rule_index` 自定义规则索引（默认为 32768）。

#### 1.13.0-beta.6

* 将 uTLS 更新至 v1.8.2 **1**
* 修复与改进

**1**:

本次更新修复了 Chrome 120 及更高版本的指纹缺少填充扩展的问题。

文档还新增了有关 uTLS 指纹识别风险的警告。由于架构上的根本限制，不建议使用 uTLS 规避审查。如需抵抗 TLS 指纹识别，请改用 NaiveProxy。

#### 1.12.17

* 将 uTLS 更新至 v1.8.2 **1**
* 修复与改进

**1**:

本次更新修复了 Chrome 120 及更高版本的指纹缺少填充扩展的问题。

文档还新增了有关 uTLS 指纹识别风险的警告。由于架构上的根本限制，不建议使用 uTLS 规避审查。如需抵抗 TLS 指纹识别，请改用 NaiveProxy。

#### 1.13.0-beta.5

* 修复与改进

#### 1.12.16

* 修复与改进

#### 1.13.0-beta.4

* Apple 和 Android 客户端现支持通过 [QRS](https://github.com/qifi-dev/qrs) 共享配置
* Android 现支持通过 Xposed 防止 VPN 被检测
* 将 quic-go 更新至 v0.59.0
* 修复与改进

#### 1.13.0-beta.2

* 拨号字段新增 `bind_address_no_port` 选项 **1**
* 修复与改进

**1**:

显式绑定源地址时，新增对 Linux 套接字选项 `IP_BIND_ADDRESS_NO_PORT` 的支持。

这样可以让多个连接复用同一个源端口，提高高并发代理场景下的可扩展性。

参阅[拨号字段](/configuration/shared/dial/#bind_address_no_port)。

#### 1.13.0-beta.1

* Tailscale 端点新增系统接口支持 **1**
* 修复与改进

**1**:

Tailscale 端点现可创建系统 TUN 接口，直接处理流量。

参阅 [Tailscale 端点](/configuration/endpoint/tailscale/#system_interface)。

#### 1.12.15

* 修复与改进

#### 1.13.0-alpha.36

* 将 quic-go 降级至 v0.57.1
* 修复与改进

#### 1.13.0-alpha.35

* `auto_redirect` 新增预匹配支持 **1**
* 修复与改进

**1**:

`auto_redirect` 现允许根据路由规则让连接绕过 sing-box。

为此新增了规则动作 `bypass`。在预匹配阶段命中该动作时，连接会绕过 sing-box 直接建立。

此功能仅适用于启用了 `auto_redirect` 的 Linux 系统。

参阅[预匹配](/configuration/shared/pre-match/)和[规则动作](/configuration/route/rule_action/#bypass)。

#### 1.13.0-alpha.34

* 新增 Chrome 根证书库选项 **1**
* 为 ACME DNS-01 验证提供者新增选项 **2**
* Linux 和 Windows 新增 Wi-Fi 状态支持 **3**
* 将 naiveproxy 更新至 143.0.7499.109
* 将 quic-go 更新至 v0.58.0
* 将 tailscale 更新至 v1.92.4
* 停止支持 go1.23 **4**
* 停止支持 Android 5.0 **5**

**1**:

在 `mozilla` 之外新增证书库选项 `chrome`。两个证书库均会过滤掉位于中国的 CA 的证书。

参阅[证书](/configuration/certificate/#store)。

**2**:

参阅 [DNS-01 验证](/configuration/shared/dns01_challenge/)。

**3**:

sing-box 现可在 Linux 和 Windows 上监控 Wi-Fi 状态，从而支持基于 `wifi_ssid` 和 `wifi_bssid` 的路由规则。

参阅 [Wi-Fi 状态](/configuration/shared/wifi-state/)。

**4**:

由于维护困难，编译 sing-box 1.13.0 至少需要 Go 1.24。

**5**:

由于维护困难，sing-box 1.13.0 将是最后一个支持 Android 5.0 的版本，且仅通过单独提供的旧版构建（后缀为 `-legacy-android-5`）支持。

由于 Termux 要求 Android 7.0 或更高版本，独立二进制文件支持的最低 Android 版本已提高到 Android 6.0。

#### 1.12.14

* 修复与改进

#### 1.13.0-alpha.33

* 修复与改进

#### 1.13.0-alpha.32

* 移除 NaiveProxy 出站的 `certificate_public_key_sha256` 选项 **1**
* 修复与改进

**1**:

自签名证书会显著改变流量行为，有违 NaiveProxy 抵抗流量分析的设计初衷。考虑到这一点和维护成本，我们决定不再支持旨在简化自签名证书使用的 `certificate_public_key_sha256` 选项。

#### 1.13.0-alpha.31

* NaiveProxy 出站新增 QUIC 支持 **1**
* NaiveProxy 新增 QUIC 拥塞控制选项 **2**
* 修复与改进

**1**:

NaiveProxy 出站现支持 QUIC。

参阅 [NaiveProxy 出站](/configuration/outbound/naive/#quic)。

**2**:

NaiveProxy 入站和出站现支持配置 QUIC 拥塞控制算法，包括 BBR 和 BBRv2。

参阅 [NaiveProxy 入站](/configuration/inbound/naive/#quic_congestion_control)和 [NaiveProxy 出站](/configuration/outbound/naive/#quic_congestion_control)。

#### 1.13.0-alpha.30

* NaiveProxy 出站新增 ECH 支持 **1**
* 新增 `tls.ech.query_server_name` 选项 **2**
* 修复 Windows 上的 NaiveProxy 出站 **3**
* 新增 OpenAI Codex Multiplexer 服务 **4**
* 修复与改进

**1**:

参阅 [NaiveProxy 出站](/configuration/outbound/naive/#tls)。

**2**:

参阅 [TLS](/configuration/shared/tls/#query_server_name)。

**3**:

每个 Windows 发行版现均包含 `libcronet.dll`。请确保该文件与 `sing-box.exe` 位于同一目录，或放在 `PATH` 列出的目录中。

**4**:

参阅 [OCM](/configuration/service/ocm)。

#### 1.13.0-alpha.29

* NaiveProxy 出站新增 UDP over TCP 支持 **1**
* 修复与改进

**1**:

参阅 [NaiveProxy 出站](/configuration/outbound/naive/#udp_over_tcp)。

#### 1.13.0-alpha.28

* 新增 NaiveProxy 出站 **1**
* 拨号字段新增 `disable_tcp_keep_alive`、`tcp_keep_alive` 和 `tcp_keep_alive_interval` 选项 **2**
* 将 TCP 保活的默认初始等待时间从 10 分钟缩短至 5 分钟
* 将 quic-go 更新至 v0.57.1
* 修复与改进

**1**:

仅适用于 Apple 平台、Android、Windows 和部分 Linux 架构。

参阅 [NaiveProxy 出站](/configuration/outbound/naive/)。

**2**:

参阅[拨号字段](/configuration/shared/dial/#tcp_keep_alive)。

* __很遗憾，由于非技术原因，我们目前无法对 macOS 独立版客户端进行公证。由于系统扩展需要签名才能运行，我们不得不暂时停止发布该版本。__

__我们计划解决 App Store 发布问题并推出新的独立桌面客户端。在此之前，只有 TestFlight 上的客户端可用（除非你已加入 Apple Developer Program 并自行从源代码编译）。__

#### 1.12.13

* 修复 Naive 入站
* 修复与改进

__很遗憾，由于非技术原因，我们目前无法对 macOS 独立版客户端进行公证。由于系统扩展需要签名才能运行，我们不得不暂时停止发布该版本。__

__我们计划解决 App Store 发布问题并推出新的独立桌面客户端。在此之前，只有 TestFlight 上的客户端可用（除非你已加入 Apple Developer Program 并自行从源代码编译）。__

#### 1.12.12

* 修复与改进

#### 1.13.0-alpha.26

* 将 quic-go 更新至 v0.55.0
* 修复 Hysteria2 中的内存泄漏
* 修复与改进

#### 1.12.11

* 修复与改进

#### 1.13.0-alpha.24

* 新增 Claude Code Multiplexer 服务 **1**
* 修复与改进

**1**:

CCM（Claude Code Multiplexer）服务允许通过自定义令牌远程使用本地的 Claude Code 订阅，无需在远程客户端上进行 OAuth 认证。

参阅 [CCM](/configuration/service/ccm)。

#### 1.13.0-alpha.23

* 修复 MPTCP 兼容性问题 **1**
* 修复与改进

**1**:

为解决兼容性问题，`auto_redirect` 现在默认拒绝 MPTCP 连接，但可通过新增的 `exclude_mptcp` 选项改为让这些连接绕过 sing-box。

参阅 [TUN](/configuration/inbound/tun/#exclude_mptcp)。

#### 1.13.0-alpha.22

* 将 uTLS 更新至 v1.8.1 **1**
* 修复与改进

**1**:

本次更新修复了可能导致模拟的 Chrome 指纹被识别的严重问题，参阅 <https://github.com/refraction-networking/utls/pull/375>

#### 1.12.10

* 将 uTLS 更新至 v1.8.1 **1**
* 修复与改进

**1**:

本次更新修复了可能导致模拟的 Chrome 指纹被识别的严重问题，参阅 <https://github.com/refraction-networking/utls/pull/375>

#### 1.13.0-alpha.21

* 修复客户端选项缺少 mTLS 支持的问题 **1**
* 修复与改进

参阅 [TLS](/configuration/shared/tls/)。

#### 1.12.9

* 修复与改进

#### 1.13.0-alpha.16

* TLS 选项新增曲线偏好、公钥 SHA-256 固定和双向 TLS（mTLS） **1**
* 修复与改进

参阅 [TLS](/configuration/shared/tls/)。

#### 1.13.0-alpha.15

* 将 quic-go 更新至 v0.54.0
* 将 gVisor 更新至 v20250811
* 将 Tailscale 更新至 v1.86.5
* 修复与改进

#### 1.12.8

* 修复与改进

#### 1.13.0-alpha.11

* 修复与改进

#### 1.12.5

* 修复与改进

#### 1.13.0-alpha.10

* 改进 kTLS 支持 **1**
* 修复与改进

**1**:

kTLS 现兼容 uTLS 以外的自定义 TLS 实现。

#### 1.12.4

* 修复与改进

#### 1.12.3

* 修复与改进

#### 1.12.2

* 修复与改进

#### 1.12.1

* 修复与改进

#### 1.12.0

* 重构 DNS 服务器 **1**
* 新增域名解析器选项**2**
* 路由选项和出站 TLS 选项新增 TLS 分片和 TLS 记录分片支持 **3**
* 新增证书选项 **4**
* 新增 Tailscale 端点和 DNS 服务器 **5**
* 停止支持 go1.22 **6**
* 新增 AnyTLS 协议 **7**
* 迁移至标准库的 ECH 实现 **8**
* 新增 NTP 协议探测器 **9**
* ShadowTLS 入站新增通配符 SNI 支持 **10**
* 改进 `auto_redirect` **11**
* 为监听器新增控制选项 **12**
* 新增 DERP 服务 **13**
* 新增 Resolved 服务和 DNS 服务器 **14**
* 新增 SSM API 服务 **15**
* TUN 新增回环地址支持 **16**
* 提升 Apple 平台上的 TUN 性能 **17**
* 将 quic-go 更新至 v0.52.0
* 将 gVisor 更新至 20250319.0
* 更新图形界面客户端在各应用商店的上架状态 **18**

**1**:

重构了 DNS 服务器，以提升性能和可扩展性。

参阅 [DNS 服务器](/configuration/dns/server/)。

迁移方法参阅[迁移至新的 DNS 服务器格式](/migration/#迁移到新的-dns-服务器格式)。

sing-box 1.14.0 将移除对旧格式的兼容支持。

**2**:

旧版 `outbound` DNS 规则已废弃，可改用新增的 `domain_resolver` 选项。

参阅[拨号字段](/configuration/shared/dial/#domain_resolver)和[路由](/configuration/route/#default_domain_resolver)。

迁移方法参阅[将出站 DNS 规则项迁移至域名解析器](/migration/#迁移-outbound-dns-规则项到域解析选项)。

**3**:

参阅[路由动作](/configuration/route/rule_action/#tls_fragment)和 [TLS](/configuration/shared/tls/)。

**4**:

新增的证书选项可用于管理默认信任的 X509 CA 证书列表。

对于系统证书列表，修复了 Go 无法正确读取 Android 受信任证书的问题。

也可以改用 Mozilla Included List，或自行添加受信任的证书。

参阅[证书](/configuration/certificate/)。

**5**:

参阅 [Tailscale](/configuration/endpoint/tailscale/)。

**6**:

由于维护困难，编译 sing-box 1.12.0 至少需要 Go 1.23。

对于 Windows 7 用户，旧版二进制文件现继续使用 Go 1.23 和 [MetaCubeX/go](https://github.com/MetaCubeX/go) 的补丁编译。

**7**:

新的 AnyTLS 协议声称能减弱 TLS 代理的流量特征，并提供了一种新的多路复用方案。

参阅 [AnyTLS 入站](/configuration/inbound/anytls/)和 [AnyTLS 出站](/configuration/outbound/anytls/)。

**8**:

参阅 [TLS](/configuration/shared/tls)。

不再需要构建标记 `with_ech`，现已将其移除。

**9**:

参阅[协议探测](/configuration/route/sniff/)。

**10**:

参阅 [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)。

**11**:

`auto_redirect` 现已解决 TUN 与 Docker 桥接网络的兼容性问题，参阅 [TUN](/configuration/inbound/tun/#auto_redirect)。

**12**:

现在可以在监听字段中设置 `bind_interface`、`routing_mark` 和 `reuse_addr`。

参阅[监听字段](/configuration/shared/listen/)。

**13**:

DERP 服务是一个类似 [derper](https://pkg.go.dev/tailscale.com/cmd/derper) 的 Tailscale DERP 服务器。

参阅 [DERP 服务](/configuration/service/derp/)。

**14**:

Resolved 服务模拟 systemd-resolved 的 D-Bus 服务，接收来自其他程序（例如 NetworkManager）的 DNS 设置，并提供 DNS 解析。

参阅 [Resolved 服务](/configuration/service/resolved/)和 [Resolved DNS 服务器](/configuration/dns/server/resolved/)。

**15**:

SSM API 服务是一个用于管理 Shadowsocks 服务器的 RESTful API 服务器。

参阅 [SSM API 服务](/configuration/service/ssm-api/)。

**16**:

TUN 现已实现 SideStore 的 StosVPN。

参阅 [TUN](/configuration/inbound/tun/#loopback_address)。

**17**:

我们大幅提升了 Apple 平台上 TUN 入站的性能，尤其是在使用 gVisor 协议栈时。

以下数据使用 [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) 在搭载 M4 芯片的 MacBook Pro 上测得。

| 版本 | 协议栈 | MTU | 上传 | 下载 |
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

我们在 App Store 和 Play 商店更新 sing-box 应用时仍然遇到问题。在重写并重新提交应用之前，我们认为无法恢复更新。因此，本次发布后，除非有新消息，否则不会再重复此通知。

### 1.11.15

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.32

* 提升 Apple 平台上的 TUN 性能 **1**
* 修复与改进

**1**:

我们大幅提升了 Apple 平台上 TUN 入站的性能，尤其是在使用 gVisor 协议栈时。

### 1.11.14

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.24

* 允许同时启用 `tls_fragment` 和 `tls_record_fragment` **1**
* TLS 客户端配置也新增分片选项 **2**
* 修复与改进

**1**:

仅供调试使用。如果记录分片有效，建议禁用此选项。

参阅[路由动作](/configuration/route/rule_action/#tls_fragment)。

**2**:

参阅 [TLS](/configuration/shared/tls/)。

#### 1.12.0-beta.23

* TUN 新增回环地址支持 **1**
* 为 ssm-api 新增缓存支持 **2**
* 修复与改进

**1**:

TUN 现已实现 SideStore 的 StosVPN。

参阅 [TUN](/configuration/inbound/tun/#loopback_address)。

**2**:

参阅 [SSM API 服务](/configuration/service/ssm-api/#cache_path)。

#### 1.12.0-beta.21

* 补齐 DERP 服务缺失的 `home` 选项 **1**
* 修复与改进

**1**:

现在可以选择 DERP 首页显示的内容，效果与 derper 的 `-home` 标志相同。

参阅 [DERP](/configuration/service/derp/#home)。

### 1.11.13

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.17

* 将 quic-go 更新至 v0.52.0
* 修复与改进

#### 1.12.0-beta.15

* 新增 DERP 服务 **1**
* 新增 Resolved 服务和 DNS 服务器 **2**
* 新增 SSM API 服务 **3**
* 修复与改进

**1**:

DERP 服务是一个类似 [derper](https://pkg.go.dev/tailscale.com/cmd/derper) 的 Tailscale DERP 服务器。

参阅 [DERP 服务](/configuration/service/derp/)。

**2**:

Resolved 服务模拟 systemd-resolved 的 D-Bus 服务，接收来自其他程序（例如 NetworkManager）的 DNS 设置，并提供 DNS 解析。

参阅 [Resolved 服务](/configuration/service/resolved/)和 [Resolved DNS 服务器](/configuration/dns/server/resolved/)。

**3**:

SSM API 服务是一个用于管理 Shadowsocks 服务器的 RESTful API 服务器。

参阅 [SSM API 服务](/configuration/service/ssm-api/)。

### 1.11.11

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.13

* 新增 TLS 记录分片路由选项 **1**
* 补齐 Tailscale 缺失的 `accept_routes` 选项 **2**
* 修复与改进

**1**:

参阅[路由动作](/configuration/route/rule_action/#tls_record_fragment)。

**2**:

参阅 [Tailscale](/configuration/endpoint/tailscale/#accept_routes)。

#### 1.12.0-beta.10

* 为监听器新增控制选项 **1**
* 修复与改进

**1**:

现在可以在监听字段中设置 `bind_interface`、`routing_mark` 和 `reuse_addr`。

参阅[监听字段](/configuration/shared/listen/)。

### 1.11.10

* 撤销对 `block` 出站的废弃决定 **1**
* 修复与改进

**1**:

由于选择器中使用的 `block` 出站尚无替代方案，我们决定暂时撤销对 `block` 出站的废弃决定，直至有替代方案可用。

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.9

* 将 quic-go 更新至 v0.51.0
* 修复与改进

### 1.11.9

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.5

* 修复与改进

### 1.11.8

* 改进 `auto_redirect` **1**
* 修复与改进

**1**:

`auto_redirect` 现已解决 TUN 与 Docker 桥接网络的兼容性问题，参阅 [TUN](/configuration/inbound/tun/#auto_redirect)。

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.3

* 修复与改进

### 1.11.7

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-beta.1

* 修复与改进

**1**:

`auto_redirect` 现已解决 TUN 与 Docker 桥接网络的兼容性问题，参阅 [TUN](/configuration/inbound/tun/#auto_redirect)。

### 1.11.6

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-alpha.19

* 将 gVisor 更新至 20250319.0
* 修复与改进

#### 1.12.0-alpha.18

* ShadowTLS 入站新增通配符 SNI 支持 **1**
* 修复与改进

**1**:

参阅 [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)。

#### 1.12.0-alpha.17

* 新增 NTP 协议探测器 **1**
* 修复与改进

**1**:

参阅[协议探测](/configuration/route/sniff/)。

#### 1.12.0-alpha.16

* 更新 `domain_resolver` 的行为 **1**
* 修复与改进

**1**:

仅配置一个 DNS 服务器时，`route.default_domain_resolver` 或 `outbound.domain_resolver` 现在可以省略。

参阅[拨号字段](/configuration/shared/dial/#domain_resolver)。

### 1.11.5

* 修复与改进

_由于审核人员误判我们违规，暂时无法在 App Store 上更新 sing-box 应用（TestFlight 用户不受影响）。_

#### 1.12.0-alpha.13

* 将 `predefined` DNS 服务器移至 DNS 规则动作 **1**
* 修复与改进

**1**:

参阅 [DNS 规则动作](/configuration/dns/rule_action/#predefined)。

### 1.11.4

* 修复与改进

#### 1.12.0-alpha.11

* 修复与改进

#### 1.12.0-alpha.10

* 新增 AnyTLS 协议 **1**
* 改进 `resolve` 路由动作 **2**
* 迁移至标准库的 ECH 实现 **3**
* 修复与改进

**1**:

新的 AnyTLS 协议声称能减弱 TLS 代理的流量特征，并提供了一种新的多路复用方案。

参阅 [AnyTLS 入站](/configuration/inbound/anytls/)和 [AnyTLS 出站](/configuration/outbound/anytls/)。

**2**:

`resolve` 路由动作现支持与 DNS 路由动作相同的 `disable_cache` 等选项，参阅[路由动作](/configuration/route/rule_action)。

**3**:

参阅 [TLS](/configuration/shared/tls)。

不再需要构建标记 `with_ech`，现已将其移除。

#### 1.12.0-alpha.7

* 新增 Tailscale DNS 服务器 **1**
* 修复与改进

**1**:

参阅 [Tailscale](/configuration/dns/server/tailscale/)。

#### 1.12.0-alpha.6

* 新增 Tailscale 端点 **1**
* 停止支持 go1.22 **2**
* 修复与改进

**1**:

参阅 [Tailscale](/configuration/endpoint/tailscale/)。

**2**:

由于维护困难，编译 sing-box 1.12.0 至少需要 Go 1.23。

对于 Windows 7 用户，旧版二进制文件现继续使用 Go 1.23 和 [MetaCubeX/go](https://github.com/MetaCubeX/go) 的补丁编译。

### 1.11.3

* 修复与改进

_由于持续集成流程中的错误导致发布了不正确的二进制文件，此版本覆盖了 1.11.2。_

#### 1.12.0-alpha.5

* 修复与改进

### 1.11.1

* 修复与改进

#### 1.12.0-alpha.2

* 将 quic-go 更新至 v0.49.0
* 修复与改进

#### 1.12.0-alpha.1

* 重构 DNS 服务器 **1**
* 新增域名解析器选项**2**
* 新增 TLS 分片路由选项 **3**
* 新增证书选项 **4**

**1**:

重构了 DNS 服务器，以提升性能和可扩展性。

参阅 [DNS 服务器](/configuration/dns/server/)。

迁移方法参阅[迁移至新的 DNS 服务器格式](/migration/#迁移到新的-dns-服务器格式)。

sing-box 1.14.0 将移除对旧格式的兼容支持。

**2**:

旧版 `outbound` DNS 规则已废弃，可改用新增的 `domain_resolver` 选项。

参阅[拨号字段](/configuration/shared/dial/#domain_resolver)和[路由](/configuration/route/#default_domain_resolver)。

迁移方法参阅[将出站 DNS 规则项迁移至域名解析器](/migration/#迁移-outbound-dns-规则项到域解析选项)。

**3**:

新增的 TLS 分片路由选项允许对 TLS 握手进行分片，以绕过防火墙。

此功能仅用于绕过基于**明文数据包匹配**的简单防火墙，不应用于规避实际的审查系统。

由于设计时未针对性能进行优化，应仅对已知被封锁的服务器名称启用，避免对所有连接启用。

参阅[路由动作](/configuration/route/rule_action/#tls_fragment)。

**4**:

新增的证书选项可用于管理默认信任的 X509 CA 证书列表。

对于系统证书列表，修复了 Go 无法正确读取 Android 受信任证书的问题。

也可以改用 Mozilla Included List，或自行添加受信任的证书。

参阅[证书](/configuration/certificate/)。

### 1.11.0

自 1.10 以来的重要变化

* 引入规则动作 **1**
* 改进 TUN 兼容性 **3**
* 将路由选项合并至路由动作 **4**
* 新增 `network_type`、`network_is_expensive` 和 `network_is_constrainted` 规则项 **5**
* 新增多网络拨号 **6**
* 新增 DNS 选项 `cache_capacity` **7**
* 新增路由选项 `override_address` 和 `override_port` **8**
* 将 WireGuard 出站升级为端点 **9**
* WireGuard 新增 UDP GSO 支持
* 使 GSO 自适应 **10**
* 新增 UDP 超时路由选项 **11**
* Hysteria2 新增更多伪装选项 **12**
* 新增 `rule-set merge` 命令
* Hysteria2 新增端口跳跃支持 **13**
* 更新 Hysteria2 的 `ignore_client_bandwidth` 行为 **14**

**1**:

新的规则动作取代了旧版入站字段和特殊出站字段，并可用于预匹配 **2**。

参阅[规则](/configuration/route/rule/)、[规则动作](/configuration/route/rule_action/)、[DNS 规则](/configuration/dns/rule/)和 [DNS 规则动作](/configuration/dns/rule_action/)。

迁移方法参阅[将旧版特殊出站迁移至规则动作](/migration/#迁移旧的特殊出站到规则动作)、[将旧版入站字段迁移至规则动作](/migration/#迁移旧的入站字段到规则动作)和[将旧版 DNS 路由选项迁移至规则动作](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)。

**2**:

类似于 Surge 的预匹配。

具体而言，新的规则动作允许在连接建立前使用 TCP RST（针对 TCP 连接）和 ICMP 端口不可达消息（针对 UDP 数据包）拒绝连接，从而改善 TUN 的兼容性。

参阅[规则动作](/configuration/route/rule_action/)。

**3**:

启用 `gvisor` TUN 协议栈时，即使路由检查已放行请求，只要出站连接建立失败，就可以直接回复 TCP RST，无需先建立入站连接。

**4**:

DNS 路由动作中的路由选项不再视为已废弃，参阅 [DNS 路由动作](/configuration/dns/rule_action/)。

此外，现在也可以在路由动作中配置 `udp_disable_domain_unmapping` 和 `udp_connect`，参阅[路由动作](/configuration/route/rule_action/)。

**5**:

使用图形界面客户端时，可通过新的路由规则项匹配网络类型（Wi-Fi、蜂窝网络等）、网络是否按流量计费，以及是否启用了低数据模式。

参阅[路由规则](/configuration/route/rule/)、[DNS 路由规则](/configuration/dns/rule/)和[无头规则](/configuration/rule-set/headless-rule/)。

**6**:

类似于 Surge 的策略。

新增的选项允许使用多个网络接口建立连接、优先或仅使用某类接口，以及设置超时后回退到其他接口的等待时间。

参阅[拨号字段](/configuration/shared/dial/#network_strategy)、[规则动作](/configuration/route/rule_action/#network_strategy)和[路由](/configuration/route/#default_network_strategy)。

**7**:

参阅 [DNS](/configuration/dns/#cache_capacity)。

**8**:

参阅[规则动作](/configuration/route/rule_action/#override_address)和[将目标覆盖字段迁移至路由选项](/migration/#迁移-direct-出站中的目标地址覆盖字段到路由字段)。

**9**:

新的 WireGuard 端点整合了入站和出站功能，旧版出站将在 sing-box 1.13.0 中移除。

参阅[端点](/configuration/endpoint/)、[WireGuard 端点](/configuration/endpoint/wireguard/)和[将 WireGuard 出站迁移至端点](/migration/#迁移-wireguard-出站到端点)。

**10**:

WireGuard 出站和端点会在可用时自动启用 GSO，参阅 [WireGuard 出站](/configuration/outbound/wireguard/#gso)。

TUN 已移除 GSO，参阅[废弃功能列表](/deprecated/#tun-的-gso-字段)。

**11**:

参阅[规则动作](/configuration/route/rule_action/#udp_timeout)。

**12**:

参阅 [Hysteria2](/configuration/inbound/hysteria2/#masquerade)。

**13**:

参阅 [Hysteria2](/configuration/outbound/hysteria2/)。

**14**:

设置了 `up_mbps` 和 `down_mbps` 时，`ignore_client_bandwidth` 的作用改为禁止客户端使用 BBR 拥塞控制。

### 1.10.7

* 修复与改进

#### 1.11.0-beta.20

* 更新 Hysteria2 的 `ignore_client_bandwidth` 行为 **1**
* 修复与改进

**1**:

设置了 `up_mbps` 和 `down_mbps` 时，`ignore_client_bandwidth` 的作用改为禁止客户端使用 BBR 拥塞控制。

参阅 [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth)。

#### 1.11.0-beta.17

* Hysteria2 新增端口跳跃支持 **1**
* 修复与改进

**1**:

参阅 [Hysteria2](/configuration/outbound/hysteria2/)。

#### 1.11.0-beta.14

* 允许将路由地址集和排除地址集添加到路由表 **1**
* 修复与改进

**1**:

未启用 `auto_redirect` 时，直接将 `route[_exclude]_address_set` 添加至 TUN 路由（等同于 `route[_exclude]_address`）。

请注意，由于 Android VpnService 无法处理大量路由（DeadSystemException），此功能**在 Android 图形界面客户端上无法使用**，但在所有命令行客户端和 Apple 平台上都能正常工作。

参阅 [route_address_set](/configuration/inbound/tun/#route_address_set) 和 [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)。

#### 1.11.0-beta.12

* 新增 `rule-set merge` 命令
* 修复与改进

#### 1.11.0-beta.3

* Hysteria2 新增更多伪装选项 **1**
* 修复与改进

**1**:

参阅 [Hysteria2](/configuration/inbound/hysteria2/#masquerade)。

#### 1.11.0-alpha.25

* 将 quic-go 更新至 v0.48.2
* 修复与改进

#### 1.11.0-alpha.22

* 新增 UDP 超时路由选项 **1**
* 修复与改进

**1**:

参阅[规则动作](/configuration/route/rule_action/#udp_timeout)。

#### 1.11.0-alpha.20

* WireGuard 新增 UDP GSO 支持
* 使 GSO 自适应 **1**

**1**:

WireGuard 出站和端点会在可用时自动启用 GSO，参阅 [WireGuard 出站](/configuration/outbound/wireguard/#gso)。

TUN 已移除 GSO，参阅[废弃功能列表](/deprecated/#tun-的-gso-字段)。

#### 1.11.0-alpha.19

* 将 WireGuard 出站升级为端点 **1**
* 修复与改进

**1**:

新的 WireGuard 端点整合了入站和出站功能，旧版出站将在 sing-box 1.13.0 中移除。

参阅[端点](/configuration/endpoint/)、[WireGuard 端点](/configuration/endpoint/wireguard/)和[将 WireGuard 出站迁移至端点](/migration/#迁移-wireguard-出站到端点)。

### 1.10.2

* 新增废弃警告
* 修复 HTTP/mixed 入站代理 WebSocket 连接的问题
* 修复与改进

#### 1.11.0-alpha.18

* 修复与改进

#### 1.11.0-alpha.16

* 新增 DNS 选项 `cache_capacity` **1**
* 新增路由选项 `override_address` 和 `override_port` **2**
* 修复与改进

**1**:

参阅 [DNS](/configuration/dns/#cache_capacity)。

**2**:

参阅[规则动作](/configuration/route/rule_action/#override_address)和[将目标覆盖字段迁移至路由选项](/migration/#迁移-direct-出站中的目标地址覆盖字段到路由字段)。

#### 1.11.0-alpha.15

* 改进多网络拨号 **1**
* 修复与改进

**1**:

新增的选项允许灵活配置网络策略。

参阅[拨号字段](/configuration/shared/dial/#network_strategy)、[规则动作](/configuration/route/rule_action/#network_strategy)和[路由](/configuration/route/#default_network_strategy)。

#### 1.11.0-alpha.14

* 新增多网络拨号 **1**
* 修复与改进

**1**:

类似于 Surge 的策略。

新增的选项允许使用多个网络接口建立连接、优先或仅使用某类接口，以及设置超时后回退到其他接口的等待时间。

参阅[拨号字段](/configuration/shared/dial/#network_strategy)、[规则动作](/configuration/route/rule_action/#network_strategy)和[路由](/configuration/route/#default_network_strategy)。

#### 1.11.0-alpha.13

* 修复与改进

#### 1.11.0-alpha.12

* 将路由选项合并至路由动作 **1**
* 新增 `network_type`、`network_is_expensive` 和 `network_is_constrainted` 规则项 **2**
* 修复与改进

**1**:

DNS 路由动作中的路由选项不再视为已废弃，参阅 [DNS 路由动作](/configuration/dns/rule_action/)。

此外，现在也可以在路由动作中配置 `udp_disable_domain_unmapping` 和 `udp_connect`，参阅[路由动作](/configuration/route/rule_action/)。

**2**:

使用图形界面客户端时，可通过新的路由规则项匹配网络类型（Wi-Fi、蜂窝网络等）、网络是否按流量计费，以及是否启用了低数据模式。

参阅[路由规则](/configuration/route/rule/)、[DNS 路由规则](/configuration/dns/rule/)和[无头规则](/configuration/rule-set/headless-rule/)。

#### 1.11.0-alpha.9

* 改进 TUN 兼容性 **1**
* 修复与改进

**1**:

启用 `gvisor` TUN 协议栈时，即使路由检查已放行请求，只要出站连接建立失败，就可以直接回复 TCP RST，无需先建立入站连接。

#### 1.11.0-alpha.7

* 引入规则动作 **1**

**1**:

新的规则动作取代了旧版入站字段和特殊出站字段，并可用于预匹配 **2**。

参阅[规则](/configuration/route/rule/)、[规则动作](/configuration/route/rule_action/)、[DNS 规则](/configuration/dns/rule/)和 [DNS 规则动作](/configuration/dns/rule_action/)。

迁移方法参阅[将旧版特殊出站迁移至规则动作](/migration/#迁移旧的特殊出站到规则动作)、[将旧版入站字段迁移至规则动作](/migration/#迁移旧的入站字段到规则动作)和[将旧版 DNS 路由选项迁移至规则动作](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)。

**2**:

类似于 Surge 的预匹配。

具体而言，新的规则动作允许在连接建立前使用 TCP RST（针对 TCP 连接）和 ICMP 端口不可达消息（针对 UDP 数据包）拒绝连接，从而改善 TUN 的兼容性。

参阅[规则动作](/configuration/route/rule_action/)。

#### 1.11.0-alpha.6

* 将 quic-go 更新至 v0.48.1
* 修复 TUN 网关设置不正确的问题
* 修复与改进

#### 1.11.0-alpha.2

* 使用已废弃功能时发出警告
* 修复与改进

#### 1.11.0-alpha.1

* 将 quic-go 更新至 v0.48.0
* 修复与改进

### 1.10.1

* 修复与改进

### 1.10.0

自 1.9 以来的重要变化

* 引入自动重定向 **1**
* 新增 AdGuard DNS Filter 支持 **2**
* 合并 TUN 地址字段 **3**
* 为 `auto-route` 和 `auto-redirect` 新增自定义选项 **4**
* 停止支持 go1.18 和 go1.19 **5**
* JSON 配置现支持尾随逗号
* 改进协议探测器 **6**
* 新增 `inline` 规则集类型 **7**
* Clash API 新增访问控制选项 **8**
* 新增 DNS 地址过滤规则项 `rule_set_ip_cidr_accept_empty` **9**
* 本地规则集新增自动重载支持
* 更新 fsnotify 的使用方式 **10**
* `rule-set match` 命令新增 IP 地址支持
* 新增 `rule-set decompile` 命令
* 新增规则项 `process_path_regex`
* 将 uTLS 更新至 v1.6.7 **11**
* 优化规则集的内存占用 **12**

**1**:

新增的自动重定向功能允许 TUN 自动配置连接重定向，以提升代理性能。

启用自动重定向后，新增的路由地址集选项可将指定规则集中的目标 IP CIDR 规则自动配置到防火墙。

可让指定的目标或指定范围以外的目标绕过 sing-box 路由，以获得更好的性能（例如在路由器上保留直连流量的硬件卸载功能）。

参阅 [TUN](/configuration/inbound/tun)。

**2**:

有了这项新功能，无需安装 AdGuard Home 即可在 sing-box 中使用 AdGuard DNS Filter 列表。

参阅 [AdGuard DNS Filter](/configuration/rule-set/adguard/)。

**3**:

参阅[迁移指南](/migration/#tun-地址字段已合并)。

**4**:

参阅 [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)、[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)、[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) 和 [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)。

**5**:

由于维护困难，编译 sing-box 1.10.0 至少需要 Go 1.20。

**6**:

新增 BitTorrent、DTLS、RDP 和 SSH 协议探测器。

QUIC 探测器现可从 Chromium 请求中正确提取服务器名称，并识别常见的 QUIC 客户端，包括 Chromium、Safari、Firefox 和 quic-go（包括伪装为 Chrome 的 uquic）。

**7**:

[规则集](/configuration/rule-set/)新增 inline 类型，并将其设为默认类型。可直接编写无头规则，无需创建规则集文件。

**8**:

使用新增的访问控制选项，既可允许 Clash 面板访问局域网中的 Clash API，也可手动指定允许访问 API 的网站，无需向所有网站开放。

参阅 [Clash API](/configuration/experimental/clash-api/)。

**9**:

参阅 [DNS 规则](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)。

**10**:

sing-box 现已正确使用 fsnotify。在目标文件被删除或通过重命名（例如 `mv`）重新创建时，仍会继续监视。

此更改影响所有支持重载的路径选项，包括 `tls.certificate_path`、`tls.key_path`、`tls.ech.key_path` 和 `rule_set.path`。

**11**:

部分旧版 Chrome 指纹已移除，将回退至 chrome，参阅 [uTLS](/configuration/shared/tls#utls)。

**12**:

参阅[源文件格式](/configuration/rule-set/source-format/#version)。

### 1.9.7

* 修复与改进

#### 1.10.0-beta.11

* 将 uTLS 更新至 v1.6.7 **1**

**1**:

部分旧版 Chrome 指纹已移除，将回退至 chrome，参阅 [uTLS](/configuration/shared/tls#utls)。

#### 1.10.0-beta.10

* 新增规则项 `process_path_regex`
* 修复与改进

_macOS 独立版 sing-box（>=1.9.5 且 <1.10.0-beta.11）现在可能会在没有任何提示的情况下启动失败。需要手动授予系统扩展**完全磁盘访问权限**才能启动，可能是因为 Apple 更改了安全策略。我们将在后续版本中向用户提示此事。_

### 1.9.6

* 修复与改进

### 1.9.5

* 将 quic-go 更新至 v0.47.0
* 修复直连拨号器未解析域名的问题
* 修复获取到空的 DNS 缓存时未返回错误的问题
* 修复使用 go1.23 构建的问题
* 修复流协议探测器
* 修复 Clash API 的重定向错误
* 修复 WireGuard 事件通道泄漏
* 修复缓存连接导致读取截止时间失效的问题
* 修复 Windows 将已断开的接口选为默认接口的问题
* 更新 Apple 平台客户端的套装标识符 **1**

**1**:

参阅[迁移指南](/migration/#apple-平台客户端的套装标识符更新-apple-平台客户端的-bundle-identifier-更新)。

我们仍在努力让所有 sing-box 应用重新上架 App Store，预计一周内完成（目前已可在 App Store 下载 SFI，其他应用可通过 TestFlight 获取）。

#### 1.10.0-beta.8

* 修复与改进

_在一位网友的帮助下，我们正在让 sing-box 应用重新上架 App Store，预计一个月内完成（目前已可通过 TestFlight 获取）。_

#### 1.10.0-beta.7

* 将 quic-go 更新至 v0.47.0
* 修复与改进

#### 1.10.0-beta.6

* 新增 RDP 协议探测器
* 修复与改进

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) 新增 PNA 支持
* 修复与改进

#### 1.10.0-beta.3

* 新增 SSH 协议探测器
* 修复与改进

#### 1.10.0-beta.2

* 使用 go1.23 构建
* 修复与改进

### 1.9.4

* 将 quic-go 更新至 v0.46.0
* 更新 Hysteria2 的 BBR 拥塞控制
* 根据域名策略过滤 HTTPS 记录中的 ipv4hint/ipv6hint
* 修复 Android 上使用进程规则时崩溃的问题
* 修复地址过滤规则错误接受非 IP 查询的问题
* 修复 Shadowsocks AEAD 多用户入站的 UDP 服务器
* 修复 V2Ray QUIC 传输层的默认应用层协议列表
* 修复端口范围配置选项默认结束值不正确的问题
* 修复 V2Ray 传输层的重置问题
* 修复为 `domain_suffix` 生成规则集时出现重复键导致的 panic
* 修复探测协议时的 UDP 连接泄漏
* 修复与改进

_由于我们的 Apple 开发者账户出现问题，Apple 平台上的 sing-box 应用暂时无法下载或更新。如果你的公司或组织愿意帮助我们重新上架 App Store，请[联系我们](mailto:contact@sagernet.org)。_

#### 1.10.0-alpha.29

* 将 quic-go 更新至 v0.46.0
* 修复与改进

#### 1.10.0-alpha.25

* 新增 AdGuard DNS Filter 支持 **1**

**1**:

有了这项新功能，无需安装 AdGuard Home 即可在 sing-box 中使用 AdGuard DNS Filter 列表。

参阅 [AdGuard DNS Filter](/configuration/rule-set/adguard/)。

#### 1.10.0-alpha.23

* QUIC 探测器新增 Chromium 支持
* QUIC 探测器新增客户端类型识别支持 **1**
* 修复与改进

**1**:

QUIC 探测器现可从 Chromium 请求中正确提取服务器名称，并识别常见的 QUIC 客户端，包括 Chromium、Safari、Firefox 和 quic-go（包括伪装为 Chrome 的 uquic）。

参阅[协议探测](/configuration/route/sniff/)和[路由规则](/configuration/route/rule/#client)。

#### 1.10.0-alpha.22

* 优化规则集的内存占用 **1**
* 修复与改进

**1**:

参阅[源文件格式](/configuration/rule-set/source-format/#version)。

#### 1.10.0-alpha.20

* 新增 DTLS 协议探测器
* 修复与改进

#### 1.10.0-alpha.19

* 新增 `rule-set decompile` 命令
* `rule-set match` 命令新增 IP 地址支持
* 修复与改进

#### 1.10.0-alpha.18

* 新增 `inline` 规则集类型 **1**
* 本地规则集新增自动重载支持
* 更新 fsnotify 的使用方式 **2**
* 修复与改进

**1**:

[规则集](/configuration/rule-set/)新增 inline 类型，并将其设为默认类型。可直接编写无头规则，无需创建规则集文件。

**2**:

sing-box 现已正确使用 fsnotify。在目标文件被删除或通过重命名（例如 `mv`）重新创建时，仍会继续监视。

此更改影响所有支持重载的路径选项，包括 `tls.certificate_path`、`tls.key_path`、`tls.ech.key_path` 和 `rule_set.path`。

#### 1.10.0-alpha.17

* 一些较为混乱的改动 **1**
* 重命名 `rule_set_ipcidr_match_source` 规则项 **2**
* 新增 DNS 地址过滤规则项 `rule_set_ip_cidr_accept_empty` **3**
* 将 quic-go 更新至 v0.45.1
* 修复与改进

**1**:

此版本可能存在功能异常，请积极反馈遇到的问题。

**2**:

路由和 DNS 规则项 `rule_set_ipcidr_match_source` 已更名为 `rule_set_ip_cidr_match_source`，旧名称将在 sing-box 1.11.0 中移除。

**3**:

参阅 [DNS 规则](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)。

#### 1.10.0-alpha.16

* 为 `auto-route` 和 `auto-redirect` 新增自定义选项 **1**
* 修复与改进

**1**:

参阅 [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)、[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)、[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) 和 [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)。

#### 1.10.0-alpha.13

* 合并 TUN 地址字段 **1**
* 自动重定向新增路由地址集支持 **2**

**1**:

参阅[迁移指南](/migration/#tun-地址字段已合并)。

**2**:

此功能可将指定规则集中的目标 IP CIDR 规则自动配置到防火墙。

可让指定的目标或指定范围以外的目标绕过 sing-box 路由，以获得更好的性能（例如在路由器上保留直连流量的硬件卸载功能）。

参阅 [route_address_set](/configuration/inbound/tun/#route_address_set) 和 [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)。

#### 1.10.0-alpha.12

* 修复自动重定向未正确配置 nftables forward 链的问题
* 修复与改进

### 1.9.3

* 修复与改进

#### 1.10.0-alpha.10

* 修复与改进

### 1.9.2

* 修复与改进

#### 1.10.0-alpha.8

* 停止支持 go1.18 和 go1.19 **1**
* 将 quic-go 更新至 v0.45.0
* 更新 Hysteria2 的 BBR 拥塞控制
* 修复与改进

**1**:

由于维护困难，编译 sing-box 1.10.0 至少需要 Go 1.20。

### 1.9.1

* 修复与改进

#### 1.10.0-alpha.7

* 修复与改进

#### 1.10.0-alpha.5

* 改进自动重定向 **1**

**1**:

新增 nftables 支持和 DNS 劫持功能。

同时启用 `auto_route` 和 `auto_redirect` 的 TUN 入站现在**无需人工干预**即可在路由器上正常工作。

#### 1.10.0-alpha.4

* 修复自动重定向 **1**
* 改进 Linux 上的自动路由 **2**

**1**:

同时启用 `auto_route` 和 `auto_redirect` 的 TUN 入站现在可以在路由器上正常工作。

**2**:

同时启用 `auto_route` 和 `strict_route` 的 TUN 入站现在可以在路由器和服务器上正常工作，但需要更新 [exclude_interface](/configuration/inbound/tun/#exclude_interface) 的用法。

#### 1.10.0-alpha.2

* 将自动重定向移至 TUN **1**
* 修复与改进

**1**:

新增 Linux 支持。

参阅 [TUN](/configuration/inbound/tun/#auto_redirect)。

#### 1.10.0-alpha.1

* JSON 配置现支持尾随逗号
* 为 Android 新增简易自动重定向功能 **1**
* 新增 BitTorrent 协议探测器 **2**

**1**:

现在可以在 sing-box Android 客户端中使用 redirect 入站，并通过 su 自动配置 IPv4 TCP 重定向。

有些用户一直认定 redirect 比系统 HTTP 代理更省电，这项功能或许能缓解他们的执念。

参阅 [Redirect](/configuration/inbound/redirect/)。

**2**:

参阅[协议探测](/configuration/route/sniff/)。

### 1.9.0

* 修复与改进

自 1.8 以来的重要变化

* 更新 `domain_suffix` 的行为 **1**
* 更新 Windows 上的 `process_path` 格式 **2**
* 新增地址过滤 DNS 规则项 **3**
* 新增对 `client-subnet` DNS 选项的支持 **4**
* 新增被拒绝的 DNS 响应缓存支持 **5**
* 新增平台 HTTP 代理选项 `bypass_domain` 和 `search_domain` **6**
* 补齐 DNS 规则中缺失的 `rule_set_ipcidr_match_source` 规则项 **7**
* 处理 Windows 电源事件
* 禁用 `dns.independent_cache` 时，始终禁用 FakeIP DNS 传输的缓存
* 改进 DNS 截断行为
* 更新 Hysteria 协议
* 将 quic-go 更新至 v0.43.1
* 将 gVisor 更新至 20240422.0
* 缓解 TunnelVision 攻击 **8**

**1**:

参阅[迁移指南](/migration/#domain_suffix-行为更新)。

**2**:

参阅[迁移指南](/migration/#对-windows-上-process_path-格式的更新)。

**3**:

新的 DNS 功能允许通过 **DNS 泄漏**更精确地让中国网站绕过代理。使用此方法时，请勿使用明文本地 DNS。

参阅[旧版地址过滤字段](/configuration/dns/rule#旧版地址筛选字段)。

已更新[客户端示例](/manual/proxy/client#中国用户的流量分流用法)。

**4**:

参阅 [DNS](/configuration/dns)、[DNS 服务器](/configuration/dns/server)和 [DNS 规则](/configuration/dns/rule)。

得益于此功能，`alpha.1` 中提到的场景不再泄漏 DNS 请求，因此已更新[客户端示例](/manual/proxy/client#中国用户的流量分流用法)。

**5**:

此功能允许缓存[旧版地址过滤字段](/configuration/dns/rule/#旧版地址筛选字段)的检查结果，直至过期。

**6**:

参阅 [TUN](/configuration/inbound/tun) 入站。

**7**:

参阅 [DNS 规则](/configuration/dns/rule/)。

**8**:

参阅 [TunnelVision](/manual/misc/tunnelvision)。

#### 1.9.0-rc.22

* 修复与改进

#### 1.9.0-rc.20

* Linux 自动路由优先使用 `*_route_address`
* 修复 Darwin 自动路由中的 `*_route_address`

#### 1.8.14

* 修复 Hysteria2 的 panic
* 修复与改进

#### 1.9.0-rc.18

* EDNS0 客户端子网选项新增自定义前缀支持
* 修复 Hysteria2 崩溃问题
* 修复 `store_rdrc` 损坏的问题
* 将 quic-go 更新至 v0.43.1
* 修复与改进

#### 1.9.0-rc.16

* 缓解 TunnelVision 攻击 **1**
* 修复与改进

**1**:

参阅 [TunnelVision](/manual/misc/tunnelvision)。

#### 1.9.0-rc.15

* 修复与改进

#### 1.8.13

* 修复 FakeIP 映射
* 修复与改进

#### 1.9.0-rc.14

* 修复与改进

#### 1.9.0-rc.13

* 更新 Hysteria 协议
* 将 quic-go 更新至 v0.43.0
* 将 gVisor 更新至 20240422.0
* 修复与改进

#### 1.8.12

* 现已提供官方 APT 和 DNF 仓库 **1**
* 修复 QUIC 相关协议的数据包 MTU 设置
* 修复与改进

**1**:

仓库包含稳定版和测试版，参阅 <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* 修复与改进

#### 1.8.11

* 修复与改进

#### 1.8.10

* 修复与改进

#### 1.9.0-beta.17

* 将 `quic-go` 更新至 v0.42.0
* 修复与改进

#### 1.9.0-beta.16

* 修复与改进

_Apple 暂时阻止了我们通过 TestFlight 分发应用（可能是测试版本过多）。目前无法加入测试、安装或更新 sing-box 测试版应用，请耐心等待处理。_

#### 1.9.0-beta.14

* 将 gVisor 更新至 20240212.0-65-g71212d503
* 修复与改进

#### 1.8.9

* 修复与改进

#### 1.8.8

* 修复与改进

#### 1.9.0-beta.7

* 修复与改进

#### 1.9.0-beta.6

* 修复地址过滤 DNS 规则项 **1**
* 修复 DNS 出站返回错误数据的问题
* 修复与改进

**1**:

修复了地址过滤 DNS 规则在某些情况下错误拒绝响应的问题。如果已启用 `store_rdrc` 保存结果，请考虑清空缓存文件。

#### 1.8.7

* 修复与改进

#### 1.9.0-alpha.15

* 修复与改进

#### 1.9.0-alpha.14

* 改进 DNS 截断行为
* 修复与改进

#### 1.9.0-alpha.13

* 修复与改进

#### 1.8.6

* 修复与改进

#### 1.9.0-alpha.12

* 处理 Windows 电源事件
* 禁用 `dns.independent_cache` 时，始终禁用 FakeIP DNS 传输的缓存
* 修复与改进

#### 1.9.0-alpha.11

* 补齐 DNS 规则中缺失的 `rule_set_ipcidr_match_source` 规则项 **1**
* 修复与改进

**1**:

参阅 [DNS 规则](/configuration/dns/rule/)。

#### 1.9.0-alpha.10

* 新增平台 HTTP 代理选项 `bypass_domain` 和 `search_domain` **1**
* 修复与改进

**1**:

参阅 [TUN](/configuration/inbound/tun) 入站。

#### 1.9.0-alpha.8

* 新增被拒绝的 DNS 响应缓存支持 **1**
* 修复与改进

**1**:

此功能允许缓存[旧版地址过滤字段](/configuration/dns/rule/#旧版地址筛选字段)的检查结果，直至过期。

#### 1.9.0-alpha.7

* 将 gVisor 更新至 20240206.0
* 修复与改进

#### 1.9.0-alpha.6

* 修复与改进

#### 1.9.0-alpha.3

* 将 `quic-go` 更新至 v0.41.0
* 修复与改进

#### 1.9.0-alpha.2

* 新增对 `client-subnet` DNS 选项的支持 **1**
* 修复与改进

**1**:

参阅 [DNS](/configuration/dns)、[DNS 服务器](/configuration/dns/server)和 [DNS 规则](/configuration/dns/rule)。

得益于此功能，`alpha.1` 中提到的场景不再泄漏 DNS 请求，因此已更新[客户端示例](/manual/proxy/client#中国用户的流量分流用法)。

#### 1.9.0-alpha.1

* 更新 `domain_suffix` 的行为 **1**
* 更新 Windows 上的 `process_path` 格式 **2**
* 新增地址过滤 DNS 规则项 **3**

**1**:

参阅[迁移指南](/migration/#domain_suffix-行为更新)。

**2**:

参阅[迁移指南](/migration/#对-windows-上-process_path-格式的更新)。

**3**:

新的 DNS 功能允许通过 **DNS 泄漏**更精确地让中国网站绕过代理。使用此方法时，请勿使用明文本地 DNS。

参阅[旧版地址过滤字段](/configuration/dns/rule#旧版地址筛选字段)。

已更新[客户端示例](/manual/proxy/client#中国用户的流量分流用法)。

#### 1.8.5

* 修复与改进

#### 1.8.4

* 修复与改进

#### 1.8.2

* 修复与改进

#### 1.8.1

* 修复与改进

### 1.8.0

* 修复与改进

自 1.7 以来的重要变化

* 将缓存文件从 Clash API 迁移至独立选项 **1**
* 引入[规则集](/configuration/rule-set/) **2**
* 新增 `sing-box geoip`、`sing-box geosite` 和 `sing-box rule-set` 命令 **3**
* 允许嵌套逻辑规则 **4**
* 将 `source_ip_is_private` 和 `ip_is_private` 独立为规则项 **5**
* 在 JSON 解码错误消息中添加上下文 **6**
* 拒绝内部 FakeIP 查询 **7**
* TUN 和 WireGuard 系统接口新增 GSO 支持 **8**
* URLTest 出站新增 `idle_timeout` 选项 **9**
* 新增简单的回环检测
* 优化空闲连接的内存占用
* 将 uTLS 更新至 1.5.4 **10**
* 更新依赖 **11**

**1**:

参阅[缓存文件](/configuration/experimental/cache-file/)和[迁移指南](/migration/#将缓存文件从-clash-api-迁移到独立选项)。

**2**:

规则集是一组独立的规则，可编译为二进制文件以提升性能。与旧版 GeoIP 和 Geosite 资源相比，规则集能包含更多类型的规则，加载更快，内存占用更低，还能自动更新。

参阅[路由#rule_set](/configuration/route/#rule_set)、[路由规则](/configuration/route/rule/)、[DNS 规则](/configuration/dns/rule/)、[规则集](/configuration/rule-set/)、[源文件格式](/configuration/rule-set/source-format/)和[无头规则](/configuration/rule-set/headless-rule/)。

GEO 资源的迁移方法参阅[将 GeoIP 迁移至规则集](/migration/#迁移-geoip-到规则集)和[将 Geosite 迁移至规则集](/migration/#迁移-geosite-到规则集)。

**3**:

新命令可管理 GeoIP、Geosite 和规则集资源，并帮助将 GEO 资源迁移至规则集。

**4**:

路由规则、DNS 规则和新的无头规则中的逻辑规则现允许嵌套其他逻辑规则。

**5**:

GeoIP 中从来没有 `private` 这个国家代码，该功能实际由 V2Ray 在内部实现。由于 GeoIP 已废弃，我们将此规则独立出来，参阅[迁移指南](/migration/#迁移-geoip-到规则集)。

**6**:

JSON 解析错误现在会包含当前键的路径。仅在使用 Go 1.21 或更高版本编译时生效。

**7**:

所有内部 DNS 查询现在都会跳过 `server` 类型为 `fakeip` 的 DNS 规则，默认 DNS 服务器也不能再设为 `fakeip`。

此更改旨在阻止错误用法，通常无需采取任何操作。

**8**:

参阅 [TUN](/configuration/inbound/tun/) 入站和 [WireGuard](/configuration/outbound/wireguard/) 出站。

**9**:

URLTest 空闲一段时间后，会暂停定时延迟测试。

**10**:

新增了一些[指纹](/configuration/shared/tls#utls)。此外，从该版本起，uTLS 至少需要 Go 1.20。

**11**:

将 `cloudflare-tls`、`gomobile`、`smux`、`tfo-go` 和 `wireguard-go` 更新至最新版本，将 `quic-go` 更新至 `0.40.1`，将 `gvisor` 更新至 `20231204.0`

#### 1.8.0-rc.11

* 修复与改进

#### 1.7.8

* 修复与改进

#### 1.8.0-rc.10

* 修复与改进

#### 1.7.7

* 修复 V2Ray 传输层的 `path` 验证行为 **1**
* 修复与改进

**1**:

参阅 [V2Ray 传输层](/configuration/shared/v2ray-transport/)。

#### 1.8.0-rc.7

* 修复与改进

#### 1.8.0-rc.3

* 修复 V2Ray 传输层的 `path` 验证行为 **1**
* 修复与改进

**1**:

参阅 [V2Ray 传输层](/configuration/shared/v2ray-transport/)。

#### 1.7.6

* 修复与改进

#### 1.8.0-rc.1

* 修复与改进

#### 1.8.0-beta.9

* 新增简单的回环检测
* 修复与改进

#### 1.7.5

* 修复与改进

#### 1.8.0-alpha.17

* TUN 和 WireGuard 系统接口新增 GSO 支持 **1**
* 将 uTLS 更新至 1.5.4 **2**
* 更新依赖 **3**
* 修复与改进

**1**:

参阅 [TUN](/configuration/inbound/tun/) 入站和 [WireGuard](/configuration/outbound/wireguard/) 出站。

**2**:

新增了一些[指纹](/configuration/shared/tls#utls)。此外，从该版本起，uTLS 至少需要 Go 1.20。

**3**:

将 `cloudflare-tls`、`gomobile`、`smux`、`tfo-go` 和 `wireguard-go` 更新至最新版本，将 `gvisor` 更新至 `20231204.0`

这可能导致某些功能出问题，祝你好运！

#### 1.7.4

* 修复与改进

_由于等待时间过长，此版本不再等待 Apple App Store 审核通过后才发布，因此 Apple 平台上的更新会延迟。_

#### 1.8.0-alpha.16

* 修复与改进

#### 1.8.0-alpha.15

* 一些较为混乱的改动 **1**
* 修复与改进

**1**:

此项改动旨在优化空闲连接的内存占用，可能对以下协议生效。

| 协议 | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP 代理服务器 | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| 多路复用 | ✗ | ✓ |
| 普通 TLS（未使用额外子协议的 Trojan/VLESS） | ✓ | /                |
| 其他协议 | ✗ | ✗ |

与此同时，任何现有功能都可能出现异常，请积极反馈此版本中遇到的问题。

#### 1.8.0-alpha.13

* 修复与改进

#### 1.8.0-alpha.10

* URLTest 出站新增 `idle_timeout` 选项 **1**
* 修复与改进

**1**:

URLTest 空闲一段时间后，会暂停定时延迟测试。

#### 1.7.2

* 修复与改进

#### 1.8.0-alpha.8

* 在 JSON 解码错误消息中添加上下文 **1**
* 拒绝内部 FakeIP 查询 **2**
* 修复与改进

**1**:

JSON 解析错误现在会包含当前键的路径。仅在使用 Go 1.21 或更高版本编译时生效。

**2**:

所有内部 DNS 查询现在都会跳过 `server` 类型为 `fakeip` 的 DNS 规则，默认 DNS 服务器也不能再设为 `fakeip`。

此更改旨在阻止错误用法，通常无需采取任何操作。

#### 1.8.0-alpha.7

* 修复与改进

#### 1.7.1

* 修复与改进

#### 1.8.0-alpha.6

* 修复规则集的匹配逻辑 **1**
* 修复与改进

**1**:

从逻辑上看，`rule_set` 规则项中的规则现在可视为合并到了引用规则集的规则中，不再完全按照逻辑与进行匹配。

#### 1.8.0-alpha.5

* 并行初始化规则集
* 将 `source_ip_is_private` 和 `ip_is_private` 独立为规则项 **1**

**1**:

GeoIP 中从来没有 `private` 这个国家代码，该功能实际由 V2Ray 在内部实现。由于 GeoIP 已废弃，我们将此规则独立出来，参阅[迁移指南](/migration/#迁移-geoip-到规则集)。

#### 1.8.0-alpha.1

* 将缓存文件从 Clash API 迁移至独立选项 **1**
* 引入[规则集](/configuration/rule-set/) **2**
* 新增 `sing-box geoip`、`sing-box geosite` 和 `sing-box rule-set` 命令 **3**
* 允许嵌套逻辑规则 **4**

**1**:

参阅[缓存文件](/configuration/experimental/cache-file/)和[迁移指南](/migration/#将缓存文件从-clash-api-迁移到独立选项)。

**2**:

规则集是一组独立的规则，可编译为二进制文件以提升性能。与旧版 GeoIP 和 Geosite 资源相比，规则集能包含更多类型的规则，加载更快，内存占用更低，还能自动更新。

参阅[路由#rule_set](/configuration/route/#rule_set)、[路由规则](/configuration/route/rule/)、[DNS 规则](/configuration/dns/rule/)、[规则集](/configuration/rule-set/)、[源文件格式](/configuration/rule-set/source-format/)和[无头规则](/configuration/rule-set/headless-rule/)。

GEO 资源的迁移方法参阅[将 GeoIP 迁移至规则集](/migration/#迁移-geoip-到规则集)和[将 Geosite 迁移至规则集](/migration/#迁移-geosite-到规则集)。

**3**:

新命令可管理 GeoIP、Geosite 和规则集资源，并帮助将 GEO 资源迁移至规则集。

**4**:

路由规则、DNS 规则和新的无头规则中的逻辑规则现允许嵌套其他逻辑规则。

### 1.7.0

* 修复与改进

自 1.6 以来的重要变化

* 为 TUN 入站新增[排除路由支持](/configuration/inbound/tun/)
* 新增 `udp_disable_domain_unmapping` [入站监听选项](/configuration/shared/listen/) **1**
* 新增 [HTTPUpgrade V2Ray 传输层](/configuration/shared/v2ray-transport/#httpupgrade)支持 **2**
* 将多路复用和 UoT 服务器迁移至入站 **3**
* 多路复用新增 TCP Brutal 支持 **4**
* 新增 `wifi_ssid` 和 `wifi_bssid` 路由规则及 DNS 规则 **5**
* 将 quic-go 更新至 v0.40.0
* 将 gVisor 更新至 20231113.0

**1**:

启用后，对于目标为域名的 UDP 代理请求，响应中将使用数据包的原始地址，不再使用映射后的域名。

此选项用于兼容无法接收以域名为地址的 UDP 数据包的客户端，例如 Surge。

**2**:

此功能由 V2Ray 5.10.0 引入。

新的 HTTPUpgrade 传输层比 WebSocket 性能更好，也更适合滥用 CDN。

**3**:

从 1.7.0 开始，多路复用不再默认启用，需要在入站选项中显式启用。

**4**

在 TCP 中使用 Hysteria Brutal 拥塞控制算法。需要在 Linux 服务器上安装内核模块，详见 [TCP Brutal](/configuration/shared/tcp-brutal/)。

**5**:

仅支持 Android 和 Apple 平台上的图形界面客户端。

#### 1.7.0-rc.3

* 修复与改进

#### 1.6.7

* 在 macOS 独立版图形界面客户端中新增卸载系统扩展的按钮
* 修复 TUIC/Hysteria2 入站缺少 UDP 用户上下文的问题
* 修复与改进

#### 1.7.0-rc.2

* 修复 TUIC/Hysteria2 入站缺少 UDP 用户上下文的问题
* 在 macOS 独立版图形界面客户端中新增卸载系统扩展的按钮

#### 1.6.6

* 修复与改进

#### 1.7.0-rc.1

* 修复与改进

#### 1.7.0-beta.5

* 将 gVisor 更新至 20231113.0
* 修复与改进

#### 1.7.0-beta.4

* 新增 `wifi_ssid` 和 `wifi_bssid` 路由规则及 DNS 规则 **1**
* 修复与改进

**1**:

仅支持 Android 和 Apple 平台上的图形界面客户端。

#### 1.7.0-beta.3

* 修复 TTL 为零时被错误重置的问题
* 修复与改进

#### 1.6.5

* 修复 TUIC 入站认证失败时崩溃的问题
* 修复与改进

#### 1.7.0-beta.2

* 修复 TUIC 入站认证失败时崩溃的问题
* 将 quic-go 更新至 v0.40.0
* 修复与改进

#### 1.6.4

* 修复与改进

#### 1.7.0-beta.1

* 修复与改进

#### 1.6.3

* 修复 iOS 和 Android 的配置文件自动更新功能
* 修复与改进

#### 1.7.0-alpha.11

* 修复 iOS 和 Android 的配置文件自动更新功能
* 修复与改进

#### 1.7.0-alpha.10

* 修复 tcp-brutal 无法与 TLS 配合使用的问题
* 修复 Android 客户端在某些情况下无法关闭的问题
* 修复与改进

#### 1.6.2

* 修复与改进

#### 1.6.1

* 我们的 [Android 客户端](/clients/android/)现已上架 Google Play 商店 ▶️
* 修复与改进

#### 1.7.0-alpha.6

* 修复与改进

#### 1.7.0-alpha.4

* 将多路复用和 UoT 服务器迁移至入站 **1**
* 多路复用新增 TCP Brutal 支持 **2**

**1**:

从 1.7.0 开始，多路复用不再默认启用，需要在入站选项中显式启用。

**2**

在 TCP 中使用 Hysteria Brutal 拥塞控制算法。需要在 Linux 服务器上安装内核模块，详见 [TCP Brutal](/configuration/shared/tcp-brutal/)。

#### 1.7.0-alpha.3

* 新增 [HTTPUpgrade V2Ray 传输层](/configuration/shared/v2ray-transport/#httpupgrade)支持 **1**
* 修复与改进

**1**:

此功能由 V2Ray 5.10.0 引入。

新的 HTTPUpgrade 传输层比 WebSocket 性能更好，也更适合滥用 CDN。

### 1.6.0

* 修复与改进

自 1.5 以来的重要变化

* 我们的 [Apple tvOS 客户端](/clients/apple/)现已上架 App Store 🍎
* 更新 TUIC 和 Hysteria2 的 BBR 拥塞控制 **1**
* 更新 Hysteria2 的 Brutal 拥塞控制
* Hysteria2 新增 `brutal_debug` 选项
* 更新旧版 Hysteria 协议 **2**
* 新增生成 TLS 自签名证书和密钥对的命令
* 按约定移除[已废弃的功能](/deprecated/)

**1**:

现有的 Go 语言 BBR 拥塞控制实现均未经过审查或单元测试。本次更新旨在解决旧实现的多次发送问题，也可能引入新问题。

**2**

经与原作者讨论，已更新旧版协议（Hysteria 1）的 Brutal 拥塞控制和 QUIC 协议参数，使之与 Hysteria 2 一致

#### 1.7.0-alpha.2

* 修复 1.7.0-alpha.1 引入的问题

#### 1.7.0-alpha.1

* 为 TUN 入站新增[排除路由支持](/configuration/inbound/tun/)
* 新增 `udp_disable_domain_unmapping` [入站监听选项](/configuration/shared/listen/) **1**
* 修复与改进

**1**:

启用后，对于目标为域名的 UDP 代理请求，响应中将使用数据包的原始地址，不再使用映射后的域名。

此选项用于兼容无法接收以域名为地址的 UDP 数据包的客户端，例如 Surge。

#### 1.5.5

* 修复 Linux 上 IPv6 的 `auto_route` **1**
* 为旧版 Windows 和 macOS 系统新增兼容构建 **2**
* 修复与改进

**1**:

启用 `auto_route` 并禁用 `strict_route` 时，现在可以从外部 IPv6 地址访问该设备。

**2**:

使用 Go 1.20 构建。这是最后一个可在 Windows 7、Windows 8、Windows Server 2008、Windows Server 2012、macOS 10.13 High Sierra 和 macOS 10.14 Mojave 上运行的 Go 版本。

#### 1.6.0-rc.4

* 修复与改进

#### 1.6.0-rc.1

* 为旧版 Windows 和 macOS 系统新增兼容构建 **1**
* 修复与改进

**1**:

使用 Go 1.20 构建。这是最后一个可在 Windows 7、Windows 8、Windows Server 2008、Windows Server 2012、macOS 10.13 High Sierra 和 macOS 10.14 Mojave 上运行的 Go 版本。

#### 1.6.0-beta.4

* 修复 Linux 上 IPv6 的 `auto_route` **1**
* 修复与改进

**1**:

启用 `auto_route` 并禁用 `strict_route` 时，现在可以从外部 IPv6 地址访问该设备。

#### 1.5.4

* 修复 arm32 设备上 Clash 缓存导致的崩溃
* 修复与改进

#### 1.6.0-beta.3

* 更新旧版 Hysteria 协议 **1**
* 修复与改进

**1**

经与原作者讨论，已更新旧版协议（Hysteria 1）的 Brutal 拥塞控制和 QUIC 协议参数，使之与 Hysteria 2 一致

#### 1.6.0-beta.2

* 新增生成 TLS 自签名证书和密钥对的命令
* 更新 Hysteria2 的 Brutal 拥塞控制
* 修复 arm32 设备上 Clash 缓存导致的崩溃
* 将 golang.org/x/net 更新至 v0.17.0
* 修复与改进

#### 1.6.0-beta.3

* 更新旧版 Hysteria 协议 **1**
* 修复与改进

**1**

经与原作者讨论，已更新旧版协议（Hysteria 1）的 Brutal 拥塞控制和 QUIC 协议参数，使之与 Hysteria 2 一致

#### 1.6.0-beta.2

* 新增生成 TLS 自签名证书和密钥对的命令
* 更新 Hysteria2 的 Brutal 拥塞控制
* 修复 arm32 设备上 Clash 缓存导致的崩溃
* 将 golang.org/x/net 更新至 v0.17.0
* 修复与改进

#### 1.5.3

* 修复与 Android 14 的兼容性问题
* 修复与改进

#### 1.6.0-beta.1

* 修复与改进

#### 1.6.0-alpha.5

* 修复与 Android 14 的兼容性问题
* 更新 TUIC 和 Hysteria2 的 BBR 拥塞控制 **1**
* 修复与改进

**1**:

现有的 Go 语言 BBR 拥塞控制实现均未经过审查或单元测试。本次更新旨在修复 1.6.0-alpha.1 引入的新实现中的内存泄漏，也可能引入新问题。

#### 1.6.0-alpha.4

* Hysteria2 新增 `brutal_debug` 选项
* 修复与改进

#### 1.5.2

* 我们的 [Apple tvOS 客户端](/clients/apple/)现已上架 App Store 🍎
* 修复与改进

#### 1.6.0-alpha.3

* 修复与改进

#### 1.6.0-alpha.2

* 修复与改进

#### 1.5.1

* 修复与改进

#### 1.6.0-alpha.1

* 更新 TUIC 和 Hysteria2 的 BBR 拥塞控制 **1**
* 将 quic-go 更新至 v0.39.0
* 将 gVisor 更新至 20230814.0
* 按约定移除[已废弃的功能](/deprecated/)
* 修复与改进

**1**:

现有的 Go 语言 BBR 拥塞控制实现均未经过审查或单元测试。本次更新旨在解决旧实现的多次发送问题，也可能引入新问题。

### 1.5.0

* 修复与改进

自 1.4 以来的重要变化

* TLS 新增 [ECH 服务器](/configuration/shared/tls/)支持
* 改进 TLS ECH 客户端配置
* 新增 TLS ECH 密钥对生成器 **1**
* 基于 QUIC 的协议新增 TLS ECH 支持 **2**
* HTTP 入站的 `set_system_proxy` 选项新增 KDE 支持
* 新增 Hysteria2 协议支持 **3**
* `Selector` 和 `URLTest` 出站新增 `interrupt_exist_connections` 选项 **4**
* ACME TLS 证书签发器新增 DNS01 验证支持 **5**
* 新增 `merge` 命令 **6**
* 标记[已废弃的功能](/deprecated/)

**1**:

使用命令 `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

支持所有入站和出站，包括 `Naiveproxy`、`Hysteria[/2]`、`TUIC` 和 `V2ray QUIC transport`。

**3**:

参阅 [Hysteria2 入站](/configuration/inbound/hysteria2/)和 [Hysteria2 出站](/configuration/outbound/hysteria2/)

协议说明参阅 [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

选中的出站发生变化时，中断已有连接。

此设置只影响入站连接，内部连接始终会被中断。

**5**:

仅支持 `Alibaba Cloud DNS` 和 `Cloudflare`，参阅 [ACME 字段](/configuration/shared/tls#acme-字段)和 [DNS01 验证字段](/configuration/shared/dns01_challenge/)。

**6**:

此命令还会解析配置文件中通过路径引用的资源，并将其替换为内嵌配置，例如 TLS 证书或 SSH 私钥。

#### 1.5.0-rc.6

* 修复与改进

#### 1.4.6

* 修复与改进

#### 1.5.0-rc.5

* 修复 SOCKS5 入站中的身份验证不当漏洞
* 修复与改进

**安全公告**

本次更新修复了 sing-box SOCKS 入站中的身份验证不当漏洞。攻击者可能利用此漏洞构造特殊请求，绕过用户身份验证。如果你的 SOCKS 服务器启用了用户认证，且对不安全的网络开放，建议立即更新。

#### 1.4.5

* 修复 SOCKS5 入站中的身份验证不当漏洞
* 修复与改进

**安全公告**

本次更新修复了 sing-box SOCKS 入站中的身份验证不当漏洞。攻击者可能利用此漏洞构造特殊请求，绕过用户身份验证。如果你的 SOCKS 服务器启用了用户认证，且对不安全的网络开放，建议立即更新。

#### 1.5.0-rc.3

* 修复与改进

#### 1.5.0-beta.12

* 新增 `merge` 命令 **1**
* 修复与改进

**1**:

此命令还会解析配置文件中通过路径引用的资源，并将其替换为内嵌配置，例如 TLS 证书或 SSH 私钥。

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

* ACME TLS 证书签发器新增 DNS01 验证支持 **1**
* 修复与改进

**1**:

仅支持 `Alibaba Cloud DNS` 和 `Cloudflare`，参阅 [ACME 字段](/configuration/shared/tls#acme-字段)和 [DNS01 验证字段](/configuration/shared/dns01_challenge/)。

#### 1.5.0-beta.10

* `Selector` 和 `URLTest` 出站新增 `interrupt_exist_connections` 选项 **1**
* 修复与改进

**1**:

选中的出站发生变化时，中断已有连接。

此设置只影响入站连接，内部连接始终会被中断。

#### 1.4.3

* 修复与改进

#### 1.5.0-beta.8

* 修复与改进

#### 1.4.2

* 修复与改进

#### 1.5.0-beta.6

* 修复与 Hysteria2 官方服务器和客户端的兼容性问题
* 修复与改进
* 标记[已废弃的功能](/deprecated/)

#### 1.5.0-beta.3

* 修复与改进
* 更新 Hysteria2 文档 **1**

**1**:

补充说明使用 `fastOpen=false` 或 UDP MTU >= 1200 时与 Hysteria2 官方服务器和客户端之间的兼容性问题。

#### 1.5.0-beta.2

* 新增 Hysteria2 协议支持 **1**
* 修复与改进

**1**:

参阅 [Hysteria2 入站](/configuration/inbound/hysteria2/)和 [Hysteria2 出站](/configuration/outbound/hysteria2/)

协议说明参阅 [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* TLS 新增 [ECH 服务器](/configuration/shared/tls/)支持
* 改进 TLS ECH 客户端配置
* 新增 TLS ECH 密钥对生成器 **1**
* 基于 QUIC 的协议新增 TLS ECH 支持 **2**
* HTTP 入站的 `set_system_proxy` 选项新增 KDE 支持

**1**:

使用命令 `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

支持所有入站和出站，包括 `Naiveproxy`、`Hysteria`、`TUIC` 和 `V2ray QUIC transport`。

#### 1.4.1

* 修复与改进

### 1.4.0

* 修复问题并更新依赖

自 1.3 以来的重要变化

* 新增 TUIC 支持 **1**
* TUIC 客户端新增 `udp_over_stream` 选项 **2**
* 新增多路径 TCP 支持 **3**
* TUN 入站新增 `include_interface` 和 `exclude_interface` 选项
* 无网络连接或设备空闲时暂停周期性任务
* 改进 Android 和 Apple 平台客户端

*1*:

参阅 [TUIC 入站](/configuration/inbound/tuic/)和 [TUIC 出站](/configuration/outbound/tuic/)

**2**:

这是 [UDP over TCP 协议](/configuration/shared/udp-over-tcp/)在 TUIC 上的移植，旨在提供 TUIC 本身没有的、基于 QUIC 串流的 UDP 中继模式。由于这是附加协议，服务器端需要使用 sing-box 或其他兼容此协议的程序。

此模式对常规 UDP 代理场景没有帮助，仅应用于中继串流 UDP 流量（主要是 QUIC 串流）。

*3*:

要求使用 Go 1.21 编译 sing-box。

#### 1.4.0-rc.3

* 修复与改进

#### 1.4.0-rc.2

* 修复与改进

#### 1.4.0-rc.1

* 修复 TUIC 的 UDP 功能

#### 1.4.0-beta.6

* TUIC 客户端新增 `udp_over_stream` 选项 **1**
* TUN 入站新增 `include_interface` 和 `exclude_interface` 选项
* 修复与改进

**1**:

这是 [UDP over TCP 协议](/configuration/shared/udp-over-tcp/)在 TUIC 上的移植，旨在提供 TUIC 本身没有的、基于 QUIC 串流的 UDP 中继模式。由于这是附加协议，服务器端需要使用 sing-box 或其他兼容此协议的程序。

此模式对常规 UDP 代理场景没有帮助，仅应用于中继串流 UDP 流量（主要是 QUIC 串流）。

#### 1.4.0-beta.5

* 修复与改进

#### 1.4.0-beta.4

* 图形界面客户端现可保存分组展开状态
* 修复与改进

#### 1.4.0-beta.3

* 修复与改进

#### 1.4.0-beta.2

* 新增多路径 TCP 支持 **1**
* 由于上游变更，停止在 Go 1.18 和 1.19 上支持 QUIC
* 修复与改进

*1*:

要求使用 Go 1.21 编译 sing-box。

#### 1.4.0-beta.1

* 新增 TUIC 支持 **1**
* 无网络连接或设备空闲时暂停周期性任务
* 修复与改进

*1*:

参阅 [TUIC 入站](/configuration/inbound/tuic/)和 [TUIC 出站](/configuration/outbound/tuic/)

#### 1.3.6

* 修复与改进

#### 1.3.5

* 修复与改进
* 推出我们的 [Apple tvOS](/clients/apple/) 客户端应用 **1**
* Android 客户端新增分应用代理支持，并支持在应用安装或更新时触发操作
* Android、iOS 和 macOS 客户端新增配置文件共享支持

**1**:

由于需要 tvOS 17，应用暂时无法提交至 App Store，只能通过 TestFlight 下载。

#### 1.3.4

* 修复与改进
* 我们已上架 [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)，永久免费！请注意，由于审核更严格、耗时更长，商店版本会延迟发布。
* 我们制作了 macOS 独立版客户端（原有应用扩展依赖 App Store 分发），可在发布文件中下载 SFM-version-universal.zip。

#### 1.3.3

* 修复与改进

#### 1.3.1-rc.1

* 修复问题并更新依赖

#### 1.3.1-beta.3

* 推出我们[全新的 iOS](/clients/apple/) 和 [macOS](/clients/apple/) 客户端应用 **1**
* 修复与改进

**1**:

旧的 TestFlight 链接和应用已失效。

#### 1.3.1-beta.2

* 修复问题并更新依赖

#### 1.3.1-beta.1

* 修复与改进

### 1.3.0

* 修复问题并更新依赖

自 1.2 以来的重要变化

* 新增 [FakeIP](/configuration/dns/fakeip/) 支持 **1**
* 改进多路复用 **2**
* 新增 [DNS 反向映射](/configuration/dns#reverse_mapping)支持
* 新增 DNS 规则动作 `rewrite_ttl`
* Clash API 新增 `store_fakeip` 选项
* [WireGuard](/configuration/outbound/wireguard#peers) 出站新增多对等节点支持
* 新增回环检测
* Clash API 新增对 Clash.Meta API 的兼容支持
* 指定的 Clash `external_ui` 目录为空时，默认下载 Yacd-meta
* HTTP 出站新增路径和请求头选项
* 网络变化后重新执行 URLTest 检测
* 修复 iOS 上的 `system` TUN 协议栈
* 修复 Android 和 iOS 的网络监控
* 更新 VLESS 和 XUDP 协议
* 使 splice 可与 Clash API 等流量统计系统配合使用
* 大幅降低空闲连接的内存占用
* 改进 DNS 缓存
* DNS 新增 `independent_cache` [选项](/configuration/dns#independent_cache)
* 重新实现 Shadowsocks 客户端
* VLESS 出站新增多路复用支持
* 自动添加 Windows 防火墙规则，以便 system TUN 协议栈正常工作
* 修复 ShadowTLS 客户端的 TLS 1.2 支持
* Clash 缓存文件新增 `cache_id` [选项](/configuration/experimental/cache-file/#cache_id)
* 修复 Android 的 `local` DNS 传输

*1*:

更多信息参阅[常见问题](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)。

*2*:

新增 `h2mux` 多路复用协议和 `padding` 多路复用选项，参阅[多路复用](/configuration/shared/multiplex/)。

#### 1.3-rc2

* 修复 Android 的 `local` DNS 传输
* 修复问题并更新依赖

#### 1.3-rc1

* 修复问题并更新依赖

#### 1.3-beta14

* 修复与改进

#### 1.3-beta13

* 修复 FakeIP 域名解析  **1**
* 废弃三层路由
* 修复问题并更新依赖

**1**:

如果连接的目标地址来自 FakeIP，将跳过服务器类型为 fakeip 的 DNS 规则。

#### 1.3-beta12

* 自动添加 Windows 防火墙规则，以便 system TUN 协议栈正常工作
* 修复 ShadowTLS 客户端的 TLS 1.2 支持
* Clash 缓存文件新增 `cache_id` [选项](/configuration/experimental/cache-file/#cache_id)
* 修复与改进

#### 1.3-beta11

* 修复问题并更新依赖

#### 1.3-beta10

* 改进直接复制 **1**
* 改进 DNS 缓存
* DNS 新增 `independent_cache` [选项](/configuration/dns#independent_cache)
* 重新实现 Shadowsocks 客户端 **2**
* VLESS 出站新增多路复用支持
* 为 WireGuard 的 gVisor TCP 连接设置 TCP 保活
* 修复与改进

**1**:

* 使 splice 可与 Clash API 等流量统计系统配合使用
* 大幅降低空闲连接的内存占用

**2**:

提升性能并降低内存占用。

#### 1.3-beta9

* 改进多路复用 **1**
* 修复与改进

*1*:

新增 `h2mux` 多路复用协议和 `padding` 多路复用选项，参阅[多路复用](/configuration/shared/multiplex/)。

#### 1.2.6

* 修复问题并更新依赖

#### 1.3-beta8

* 修复 iOS 上的 `system` TUN 协议栈
* 修复 Android 和 iOS 的网络监控
* 更新 VLESS 和 XUDP 协议 **1**
* 修复与改进

*1*:

如果启用了 vision 流控，此更新与 VLESS 中原有的 XUDP 不兼容。

#### 1.3-beta7

* HTTP 出站新增 `path` 和 `headers` 选项
* Shadowsocks 旧版 AEAD 入站新增多用户支持
* 修复与改进

#### 1.2.4

* 修复与改进

#### 1.3-beta6

* 修复 WireGuard 重连
* 网络变化后重新执行 URLTest 检测
* 修复问题并更新依赖

#### 1.3-beta5

* Clash API 新增对 Clash.Meta API 的兼容支持
* 指定的 Clash `external_ui` 目录为空时，默认下载 Yacd-meta
* HTTP 出站新增路径和请求头选项
* 修复与改进

#### 1.3-beta4

* 修复问题

#### 1.3-beta2

* 指定的 Clash `external_ui` 目录为空时，下载 clash-dashboard
* 修复问题并更新依赖

#### 1.3-beta1

* 新增 [DNS 反向映射](/configuration/dns#reverse_mapping)支持
* 新增[三层路由](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md)支持 **1**
* 新增 DNS 规则动作 `rewrite_ttl`
* 新增 [FakeIP](/configuration/dns/fakeip/) 支持 **2**
* Clash API 新增 `store_fakeip` 选项
* [WireGuard](/configuration/outbound/wireguard#peers) 出站新增多对等节点支持
* 新增回环检测

*1*:

目前可用于[将连接直接路由至 WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md)，或在 IP 层阻止连接。

*2*:

更多信息参阅[常见问题](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)。

#### 1.2.3

* 推出我们[全新的 Android 客户端应用](/clients/android/)
* 改进 UDP 域名目标地址的 NAT 处理
* 更新 Reality 协议
* 修复 DNS 响应的 TTL 计算错误
* 修复 V2Ray HTTP 传输层的兼容性问题
* 修复问题并更新依赖

#### 1.2.2

* DNS 规则现接受 `any` 出站 **1**
* 修复问题并更新依赖

*1*:

现在可以使用 `any` 出站规则匹配服务器地址查询，无需在 `domain` 规则中列出所有服务器域名。

#### 1.2.1

* 修复 V2Ray HTTP 传输层请求缺少默认 Host 的问题
* 在 macOS 上启动或关闭 TUN 时清空 DNS 缓存
* 修复 TUN 的 DNS 劫持与 systemd-resolved 的兼容性问题

### 1.2.0

* 修复问题并更新依赖

自 1.1 以来的重要变化

* 推出我们[全新的 iOS 客户端应用](/clients/apple/)
* 引入 [UDP over TCP 协议第 2 版](/configuration/shared/udp-over-tcp/)
* TUN 入站新增[平台选项](/configuration/inbound/tun#platform)
* 新增 [ShadowTLS 协议 v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* 新增 [VLESS 服务器](/configuration/inbound/vless/)和 [vision](/configuration/outbound/vless#flow) 支持
* 新增 [Reality TLS](/configuration/shared/tls/) 支持
* 新增 [NTP 服务](/configuration/ntp/)
* 新增 [DHCP DNS 服务器](/configuration/dns/server/)支持
* SSH 新增[主机密钥验证](/configuration/outbound/ssh/)支持
* 新增 DNS 规则项 [query_type](/configuration/dns/rule/)
* V2Ray 传输层新增回退支持
* 基于 HTTP 的 V2Ray 传输层新增自定义 TLS 服务器支持
* 基于 HTTP 的 V2Ray 传输层新增健康检查支持
* 新增多配置文件支持

#### 1.2-rc1

* 修复问题并更新依赖

#### 1.2-beta10

* 新增多配置文件支持 **1**
* 修复问题并更新依赖

*1*:

现在可以多次传入 `--config` 或 `-c` 参数，也可使用新增的 `--config-directory` 或 `-C` 参数加载目录中的所有配置文件。

加载的配置文件按名称排序。如果需要控制合并顺序，请在文件名开头添加数字前缀。

#### 1.1.7

* 提升 VMess 服务器的稳定性
* 修复 `auto_detect_interface` 在 Windows 上错误识别默认接口的问题
* 修复问题并更新依赖

#### 1.2-beta9

* 引入 [UDP over TCP 协议第 2 版](/configuration/shared/udp-over-tcp/)
* 基于 HTTP 的 V2Ray 传输层新增健康检查支持
* 移除 Reality TLS 配置中 short_id 的长度限制
* 修复问题并更新依赖

#### 1.2-beta8

* 更新 Reality 和 uTLS 库
* 修复 `auto_detect_interface` 在 Windows 上错误识别默认接口的问题

#### 1.2-beta7

* 修复 VLESS 的 vision 子协议与 Xray-core 客户端的兼容性问题
* 提升 VMess 服务器的稳定性

#### 1.2-beta6

* 推出我们[全新的 iOS 客户端应用](/clients/apple/)
* TUN 入站新增[平台选项](/configuration/inbound/tun#platform)
* 基于 HTTP 的 V2Ray 传输层新增自定义 TLS 服务器支持
* 新增 generate 命令
* VLESS 默认启用 XUDP
* 更新 Reality 服务器
* 更新 vision 协议
* 修复 [VLESS 服务器的用户流控](/configuration/inbound/vless#usersflow)
* 修复问题
* 更新依赖

#### 1.2-beta5

* 新增 [VLESS 服务器](/configuration/inbound/vless/)和 [vision](/configuration/outbound/vless#flow) 支持
* 新增 [Reality TLS](/configuration/shared/tls/) 支持
* 修复私有地址匹配

#### 1.1.6

* 改进 VMess 请求
* 修复 Linux 上的 IPv6 重定向
* 修复 GeoIP private 匹配
* 修复 Hysteria UDP 消息解析
* 修复 SOCKS 连接响应
* 启用传输层时禁用 VMess 头部保护
* 更新 QUIC v2 的版本号和初始盐值

#### 1.2-beta4

* 新增 [NTP 服务](/configuration/ntp/)
* ShadowTLS 新增多服务器名称和多用户支持
* ShadowTLS v3 新增严格模式支持
* ShadowTLS v3 新增 uTLS 支持

#### 1.2-beta3

* 更新 QUIC v2 的版本号和初始盐值
* 修复 ShadowTLS v3 实现

#### 1.2-beta2

* 新增 [ShadowTLS 协议 v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* V2Ray 传输层新增回退支持
* 修复 Hysteria UDP 消息解析
* 修复 SOCKS 连接响应
* 启用传输层时禁用 VMess 头部保护

#### 1.2-beta1

* 新增 [DHCP DNS 服务器](/configuration/dns/server/)支持
* SSH 新增[主机密钥验证](/configuration/outbound/ssh/)支持
* 新增 DNS 规则项 [query_type](/configuration/dns/rule/)
* 新增 V2Ray [用户统计](/configuration/experimental/v2ray-api/#statsusers) API
* 新增 Clash DNS 查询 API
* 改进 VMess 请求
* 修复 Linux 上的 IPv6 重定向
* 修复 GeoIP private 匹配

#### 1.1.5

* 新增 Go 1.20 支持
* 修复入站的默认 DF 值
* 修复 Naive 入站的 auth_user 路由
* 修复 gRPC lite 的头部
* 路由规则匹配域名时忽略大小写

#### 1.1.4

* 修复 DNS 日志
* 修复在 HTTP/2 连接关闭后仍向其写入的问题
* 修复使用纯 IPv6 地址创建 UDP DNS 传输的问题

#### 1.1.2

* 修复 HTTP 代理认证
* 修复从流式数据包连接中获取用户的问题
* 修复 DNS 响应的 TTL
* 修复数据包连接的覆盖行为
* 不再覆盖系统代理绕过列表
* 改进 DNS 日志

#### 1.1.1

* 修复 ACME 配置
* 修复 VMess 数据包连接
* 抑制 quic-go 设置 DF 时的错误提示

#### 1.1

* 修复关闭 Clash 缓存时的问题

自 1.0 以来的重要变化

* 新增与 Android VpnService 配合使用的支持
* WireGuard 出站新增 TUN 支持
* 新增 system TUN 协议栈
* 新增配置注释过滤功能
* 新增选项，允许省略 PROXY 协议头
* 新增 Clash 模式和持久化支持
* 出站 TLS 选项新增 TLS ECH 和 uTLS 支持
* 内置 simple-obfs 和 v2ray-plugin
* 新增 ShadowsocksR 出站
* 新增 VLESS 出站和 XUDP
* 跳过等待 Hysteria TCP 握手响应的步骤
* 所有入站均新增 V2Ray Mux 支持
* VMess 新增 XUDP 支持
* 改进 WebSocket 写入器
* 改进 TProxy 回写
* 修复 Windows 常规多宿主 DNS 解析行为导致的 DNS 泄漏
* 新增 sniff_timeout 监听选项
* TUN 新增自定义路由支持
* 新增自定义 WireGuard 保留字节的选项
* 将 bind_address 拆分为 IPv4 和 IPv6 两个选项
* 新增 ShadowTLS v1 和 v2 支持

#### 1.1-rc1

* 修复 HTTP/2 服务器的 TLS 配置
* 修复 Shadowsocks 多用户入站输入错误加密方法时崩溃的问题
* 修复 UDP 监听
* 修复 macOS 上的无效数据包检查

#### 1.1-beta18

* 增强 ShadowTLS 服务器对主动探测的防护 **1**

**1**:

已移除 `fallback_after` 选项。

#### 1.1-beta17

* 修复 ShadowTLS 服务器 **1**

*1*:

新增 [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) 选项。

#### 1.0.7

* 新增对 x/h2 新版截止时间机制的支持
* 修复管道复制
* 修复 XPlus 数据包解密
* 修复 macOS Ventura 上的进程名称匹配
* 修复 smux 保活
* 修复 VMess 请求缓冲区
* 修复 h2c 传输
* 修复 Tor GeoIP
* 修复多路复用客户端的 UDP 连接
* 修复默认 DNS 传输策略

#### 1.1-beta16

* 改进 ShadowTLS 服务器
* 修复默认 DNS 传输策略
* 将 uTLS 更新至 v1.2.0

#### 1.1-beta15

* 新增对 x/h2 新版截止时间机制的支持
* 修复多路复用客户端的 UDP 连接
* 修复 DNS 缓冲区
* 修复 QUIC DNS 重试
* 修复 TLS 配置创建
* 修复 WebSocket 的 ALPN
* 修复 Tor GeoIP

#### 1.1-beta14

* Hysteria 入站新增多用户支持 **1**
* 标准 gRPC 新增自定义 TLS 客户端支持
* 修复 smux 保活
* 修复 VMess 请求缓冲区
* 修复默认本地 DNS 服务器的行为
* 修复 h2c 传输

*1*:

`auth` 和 `auth_str` 字段已由 `users` 字段取代。

#### 1.1-beta13

* WireGuard 出站新增自定义工作协程数量的选项
* 将 bind_address 拆分为 IPv4 和 IPv6 两个选项
* 将 WFP 相关操作移至严格路由
* 修复关闭 WireGuard 出站时发生的 panic
* 修复 macOS Ventura 上的进程名称匹配
* 修复 QUIC 连接迁移（由 @HyNetwork 贡献）
* 修复 QUIC 客户端 SNI 的处理（由 @HyNetwork 贡献）

#### 1.1-beta12

* 修复 uTLS 配置
* 将 quic-go 更新至 v0.30.0
* 将 cloudflare-tls 更新至 go1.18.7

#### 1.1-beta11

* 新增自定义 WireGuard 保留字节的选项
* 修复 ShadowTLS v2
* 修复 HTTP/3 DNS 传输
* 修复管道复制
* 修复 XPlus 数据包解密
* 修复 V2Ray API
* 抑制无网络连接时的错误提示
* 改进本地 DNS 传输

#### 1.1-beta10

* 新增 [sniff_timeout](/configuration/shared/listen#sniff_timeout) 监听选项
* TUN 新增[自定义路由](/configuration/inbound/tun#inet4_route_address)支持 **1**
* 修复接口监视器
* 修复 WebSocket 头部预留空间
* 修复 uTLS 握手
* 修复 SSH 出站
* 修复对分片 QUIC ClientHello 的探测
* 修复 Hysteria 的 DF 设置
* 修复 Naive 溢出问题
* 建立 UDP 连接前检查目标地址
* 将 uTLS 更新至 v1.1.5
* 将 tfo-go 更新至 v2.0.2
* 将 fsnotify 更新至 v1.6.0
* 将 grpc 更新至 v1.50.1

*1*:

已移除 Windows 上的 `strict_route`。

#### 1.0.6

* 修复 SSH 出站
* 修复对分片 QUIC ClientHello 的探测
* 修复 Naive 溢出问题
* 建立 UDP 连接前检查目标地址

#### 1.1-beta9

* 修复 Windows 路由 **1**
* 新增 [V2Ray 统计 API](/configuration/experimental/v2ray-api/)
* 新增 ShadowTLS v2 支持 **2**
* 修复与改进

**1**:

* 修复 Windows [常规多宿主 DNS 解析行为](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)导致的 DNS 泄漏
* 启动或关闭时清空 Windows DNS 缓存

**2**:

参阅 [ShadowTLS 入站](/configuration/inbound/shadowtls#version)和 [ShadowTLS 出站](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* 修复关闭时的资源泄漏
* 改进 WebSocket 写入器
* 改进 TProxy 回写
* 改进 4in6 处理
* 修复 Shadowsocks 插件
* 修复传输连接缺少源地址的问题
* 修复使用全限定域名的 SOCKS5 出站连接
* 修复从 grpc-go 读取源地址的问题

#### 1.0.5

* 修复传输连接缺少源地址的问题
* 修复使用全限定域名的 SOCKS5 出站连接
* 修复从 grpc-go 读取源地址的问题

#### 1.1-beta7

* VMess 入站新增 V2Ray Mux 和 XUDP 支持
* VMess 出站新增 XUDP 支持
* 直连出站默认禁用 DF
* 修复 1.1-beta6 中的问题

#### 1.1-beta6

* 新增 [URLTest 出站](/configuration/outbound/urltest/)
* 修复 1.1-beta5 中的问题

#### 1.1-beta5

* 在 version 命令中显示构建标记
* 将 Clash 欢迎页面重定向至外部界面
* 将 ShadowsocksR 实现移至 Clash
* 将 gVisor 改为可选依赖 **1**
* 使用 miekg/dns 重构 DNS 实现
* 重构绑定控制
* 修复在 go1.18 上构建的问题
* 修复 Clash 的 store-selected
* 修复关闭 gRPC 连接时的问题
* 修复端口规则的匹配逻辑
* 修复 Clash API 的代理类型

*1*:

构建标记 `no_gvisor` 已由 `with_gvisor` 取代。

默认 TUN 协议栈已改为 system。

#### 1.0.4

* 修复关闭 gRPC 连接时的问题
* 修复端口规则的匹配逻辑
* 修复 Clash API 的代理类型

#### 1.1-beta4

* 内置 simple-obfs 和 v2ray-plugin 两个 [Shadowsocks 插件](/configuration/outbound/shadowsocks#plugin)
* 新增 [ShadowsocksR 出站](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* 新增 [VLESS 出站和 XUDP](/configuration/outbound/vless/)
* 跳过等待 Hysteria TCP 握手响应的步骤
* 修复 SOCKS4 客户端
* 修复 Hysteria 入站
* 修复并发写入

#### 1.0.3

* 修复 SOCKS4 客户端
* 修复 Hysteria 入站
* 修复并发写入

#### 1.1-beta3

* 修复 HTTP/2 客户端使用自定义 TLS 客户端时的问题
* 修复 1.1-beta2 中的问题

#### 1.1-beta2

* 新增 Clash 模式和持久化支持 **1**
* 出站 TLS 选项新增 TLS ECH 和 uTLS 支持 **2**
* 修复 SOCKS4 请求
* 修复对空 DNS 结果的处理

*1*:

现支持通过 Clash API 切换模式，也支持 `store-selected`，参阅[实验性功能](/configuration/experimental/)。

*2*:

ECH（Encrypted Client Hello）是一种 TLS 扩展，允许客户端加密 ClientHello 消息的第一部分，参阅 [TLS#ECH](/configuration/shared/tls/#ech-字段)。

uTLS 是 “crypto/tls” 的一个分支，提供抵抗 ClientHello 指纹识别的能力，参阅 [TLS#uTLS](/configuration/shared/tls#utls)。

#### 1.0.2

* 修复 SOCKS4 请求
* 修复对空 DNS 结果的处理

#### 1.1-beta1

* 新增与 Android VpnService 配合使用的支持 **1**
* WireGuard 出站新增 TUN 支持 **2**
* 新增 system TUN 协议栈 **3**
* 新增配置注释过滤功能 **4**
* 新增选项，允许省略 PROXY 协议头
* smux 新增半关闭支持
* 默认设置 UDP DF 标志 **5**
* 将 TUN 的默认 MTU 设为 9000
* 将 gVisor 更新至 20220905.0

*1*:

在此前版本中，启用 TUN 时 Android VPN 无法工作。

现在既可以在 VPN 上使用 TUN，也可以在 TUN 上使用 VPN，参阅 [TUN 入站](/configuration/inbound/tun#auto_route)。

*2*:

在此前版本中，WireGuard 出站依赖性能较低的 gVisor 虚拟接口。

通过自动提供系统接口支持，现在可以达到与 wireguard-go 相同的性能。

*3*:

它不依赖 gVisor，在某些情况下性能更好。

它的兼容性较差，在某些环境中可能无法使用。

*4*:

现支持带注释的 JSON 配置文件。

*5*:

现在默认禁止 UDP 分片。

shadowsocks-libev、shadowsocks-rust 和 quic-go 等也都默认禁用分片。

参阅[拨号字段](/configuration/shared/dial#udp_fragment)和[监听字段](/configuration/shared/listen#udp_fragment)。

#### 1.0.1

* 修复 ip_cidr 中的 4in6 地址匹配
* 修复 Clash API 日志级别的格式错误
* 修复 Clash API 返回未知代理类型的问题

#### 1.0

* 修复 WireGuard 重连
* 修复 Naive 入站
* 修复 JSON 格式错误消息
* 修复 VMess 终止信号的处理
* 修复 Hysteria 流错误
* 修复 proxyproto 失败时监听器关闭的问题

#### 1.0-rc1

* 修复日志时间戳写入
* 修复零长度写入
* 修复直连出站的并行拨号
* 修复 Trojan UDP 写入
* 修复 DNS 路由
* Geosite 新增属性支持
* 更新[拨号字段](/configuration/shared/dial/)文档

#### 1.0-beta3

* 新增[链式入站](/configuration/shared/listen#detour)支持
* 新增 process_path 规则项
* macOS 新增重定向支持
* 新增 ShadowTLS [入站](/configuration/inbound/shadowtls/)、[出站](/configuration/outbound/shadowtls/)和[示例](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* 修复在 Android 非机主用户下查找应用包的问题
* 修复 socksaddr 类型判断
* 修复 smux 会话状态
* 重构入站和出站文档
* 小幅修复

#### 1.0-beta2

* [TUN 入站](/configuration/inbound/tun#strict_route)新增 strict_route 选项
* [VMess 出站](/configuration/outbound/vmess/#packet_encoding)新增 packetaddr 支持
* 新增性能更好的替代 gRPC 实现
* 新增 [Docker 镜像](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* 修复协议探测覆盖目标地址的问题

#### 1.0-beta1

* 首次发布

##### 2022/08/26

* 修复 Linux 上的 IPv6 路由
* 修复 DNS 消息读取

##### 2022/08/25

* 启用 TLS 时，VMess 改用 zero 取代 auto
* Trojan 新增按 ALPN 回退的功能
* 改进 ip_cidr 规则
* 修复 bind_address 格式化
* 修复 HTTP 代理处理压缩响应的问题
* 修复连接路由

##### 2022/08/24

* 修复 Naive 填充
* 修复 Unix 搜索路径
* 修复关闭非双工连接时的问题
* 新增 ACME EAB 支持
* 修复 Windows 上连接过早关闭的问题，并捕获所有异常
* 首次提供简体中文文档翻译

##### 2022/08/23

* VMess 和 Trojan 新增 [V2Ray 传输层](/configuration/shared/v2ray-transport/)支持
* Naive 入站允许明文 HTTP 请求（现可搭配 nginx 使用）
* 新增 PROXY 协议支持
* 启动后释放内存
* 解析 HTTP 请求中的 X-Forward-For
* 处理 SIGHUP 信号

##### 2022/08/22

* 允许为每个 [DNS 服务器](/configuration/dns/server/)设置独立策略
* 出站选项新增绑定地址

##### 2022/08/21

* 新增 [Tor 出站](/configuration/outbound/tor/)
* 新增 [SSH 出站](/configuration/outbound/ssh/)

##### 2022/08/20

* 尝试提取 socksaddr 中以全限定域名形式存储的 IP 地址
* 修复 Android 12 上读取应用包信息的问题
* 修复部分 Android 设备上的路由
* 改进 Linux 进程查找器
* 修复 SOCKS5 用户名和密码认证请求的写入
* 目标为私有地址时，不将连接绑定到接口
* 新增 [Trojan 连接回退](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* 新增 Hysteria [入站](/configuration/inbound/hysteria/)和[出站](/configuration/outbound/hysteria/)
* 新增 [ACME TLS 证书签发器](/configuration/shared/tls/)
* 允许从标准输入读取配置（-c stdin）
* 将 gVisor 更新至 20220815.0

##### 2022/08/18

* 修复使用 lwIP 协议栈时的进程查找
* 修复 Shadowsocks 服务器崩溃
* 修复 Darwin 上的 TUN 崩溃
* 修复日志写入文件的问题

##### 2022/08/17

* 改进异步 DNS 传输

##### 2022/08/16

* 新增 ip_version 路由和 DNS 规则项
* 新增 [WireGuard](/configuration/outbound/wireguard/) 出站

##### 2022/08/15

* [TUN](/configuration/inbound/tun/) 路由新增 UID、Android 用户和应用包规则支持。

##### 2022/08/13

* 修复 DNS 并发写入

##### 2022/08/12

* 性能改进
* [SOCKS](/configuration/outbound/socks/) 出站新增 UoT 选项

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) 出站新增 UoT 选项，所有入站均支持 UoT

##### 2022/08/10

* 新增功能完整的 [Naive](/configuration/inbound/naive/) 入站
* 修复默认 DNS 服务器选项 [#9]（由 iKirby 贡献）

##### 2022/08/09

此前没有更新日志。

[#9]: https://github.com/SagerNet/sing-box/pull/9
