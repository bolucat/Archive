---
title: 변경 내역
---

#### 1.15.0-beta.1

* IKEv2 클라이언트 및 서버 지원 추가 **1**
* MASQUE 클라이언트 상호 운용성 개선 **2**
* 버그 수정 및 개선

**1**:

새 [IKEv2 클라이언트](/configuration/endpoint/ikev2-client/) 및 [IKEv2 서버](/configuration/endpoint/ikev2-server/) 엔드포인트는 IKEv2/IPsec VPN을 지원합니다. 새 [IKEv2 DNS 서버](/configuration/dns/server/ikev2/)는 VPN 서버가 제공하는 DNS 설정을 사용합니다.

**2**:

이제 [MASQUE 클라이언트](/configuration/endpoint/masque-client/)에서 정적 터널 주소와 새로운 프로토콜 옵션을 지원하여 더 많은 서버와 호환됩니다.

#### 1.15.0-alpha.18

* Tailscale 엔드포인트 재인증 지원 추가 **1**
* 버그 수정 및 개선

**1**:

이제 그래픽 클라이언트, 대시보드 또는 `sing-box api tailscale reauthenticate` 명령을 통해 로그아웃하지 않고도 [Tailscale](/configuration/endpoint/tailscale/) 엔드포인트를 다시 인증할 수 있습니다.

#### 1.14.9

* iOS/tvOS용 App Store 빌드에서 `tun.loopback_address` 설정 거부
* 버그 수정 및 개선

#### 1.15.0-alpha.17

* tailscale v1.106.3 버전으로 업데이트
* 버그 수정 및 개선

#### 1.14.8

* 버그 수정 및 개선

#### 1.15.0-alpha.16

* 버그 수정 및 개선

#### 1.14.7

* 버그 수정 및 개선

#### 1.15.0-alpha.15

* 버그 수정 및 개선

#### 1.14.6

* 버그 수정 및 개선

#### 1.15.0-alpha.14

* go1.25 지원 종료 **1**
* Linux 데스크톱 클라이언트 패키지와 CLI 패키지 간의 충돌 수정 **2**
* quic-go v0.66.0 버전으로 업데이트
* tailscale v1.106.1 버전으로 업데이트
* 버그 수정 및 개선

**1**:

유지 관리상의 어려움으로 인해 sing-box 1.15.0 컴파일에 Go 1.26.11 이상이 필요합니다.

**2**:

Linux [데스크톱 클라이언트](/clients/desktop/)(`SFL`) 패키지 이름이 `sing-box`에서 `sfl`로 변경되었으며 더 이상 `/usr/bin/sing-box`를 설치하지 않습니다. 기존 SFL 사용자는 새 패키지를 설치하기 전에 기존 `sing-box` 패키지를 한 번 제거해야 합니다. `/var/lib/sing-box-daemon`에 있는 데몬 데이터는 유지됩니다.

#### 1.14.5

* NaiveProxy 154.0.8037.49-2 버전으로 업데이트
* Linux 데스크톱 클라이언트 패키지와 CLI 패키지 간의 충돌 수정 **1**
* 버그 수정 및 개선

**1**:

Linux [데스크톱 클라이언트](/clients/desktop/)(`SFL`) 패키지 이름이 `sing-box`에서 `sfl`로 변경되었으며 더 이상 `/usr/bin/sing-box`를 설치하지 않습니다. 기존 SFL 사용자는 새 패키지를 설치하기 전에 기존 `sing-box` 패키지를 한 번 제거해야 합니다. `/var/lib/sing-box-daemon`에 있는 데몬 데이터는 유지됩니다.

#### 1.15.0-alpha.13

* 버그 수정 및 개선

#### 1.14.4

* 버그 수정 및 개선

#### 1.15.0-alpha.12

* 버그 수정 및 개선

#### 1.15.0-alpha.11

* 버그 수정 및 개선

#### 1.14.3

* 버그 수정 및 개선

#### 1.15.0-alpha.10

* 버그 수정 및 개선

#### 1.15.0-alpha.9

* NaiveProxy 154.0.8037.49-2 버전으로 업데이트
* 버그 수정 및 개선

#### 1.15.0-alpha.8

* `dns_server_address` 및 `dns_search_domain` 규칙 항목 추가 **1**
* 버그 수정 및 개선

**1**:

DNS 서버가 시스템, DHCP 또는 VPN에서 가져온 서버 주소와 검색 도메인을 매칭합니다.

[라우팅 규칙](/configuration/route/rule/#dns_server_address) 및 [DNS 규칙](/configuration/dns/rule/#dns_server_address)을 참조하십시오.

#### 1.14.2

* 버그 수정 및 개선

#### 1.15.0-alpha.7

* MASQUE 클라이언트 및 서버 지원 추가 **1**
* HTTP 프록시에 HTTP/2, HTTP/3 및 UDP 지원 추가 **2**
* TLS에 인증서 전체 고정 기능 추가 **3**
* 버그 수정 및 개선

**1**:

새 [MASQUE 클라이언트](/configuration/endpoint/masque-client/) 및 [MASQUE 서버](/configuration/endpoint/masque-server/) 엔드포인트는 HTTP를 통한 IP 프록시(CONNECT-IP) 기능을 제공하며 HTTP/1.1, HTTP/2, HTTP/3, 주소 할당 및 경로 광고를 지원합니다. 내부 네트워크 스택이나 시스템 TUN 인터페이스를 사용할 수 있습니다.

**2**:

HTTP 프록시 구현을 새로 작성하여 HTTP 인바운드와 아웃바운드에 HTTP/2, HTTP/3 및 CONNECT-UDP를 통한 UDP 프록시 지원을 추가했습니다.

이제 HTTP 아웃바운드는 기본적으로 HTTP/2를 사용하며 필요하면 자동으로 HTTP/1.1로 전환합니다. `path` 또는 `Host` 헤더를 사용하는 구성은 계속 HTTP/1.1을 사용합니다. `version` 옵션으로 HTTP/3을 활성화할 수 있습니다.

일반적으로 “MASQUE VPN”은 CONNECT-IP를 가리킵니다. CONNECT와 CONNECT-UDP의 조합은 HTTP 프록시 기능을 확장한 것입니다. IETF에서는 CONNECT-UDP와 CONNECT-IP를 통틀어 [MASQUE](https://datatracker.ietf.org/wg/masque/about/)라고 부릅니다. TCP 프록시에 사용하는 기존 CONNECT 메서드 자체는 MASQUE 프로토콜에 속하지 않습니다.

[HTTP 인바운드](/configuration/inbound/http/) 및 [HTTP 아웃바운드](/configuration/outbound/http/)를 참조하십시오.

**3**:

새 TLS 옵션 `certificate_sha256` 및 `client_certificate_sha256`을 사용하면 기존의 공개 키 고정 외에 인증서 전체의 SHA-256 해시도 고정할 수 있습니다.

[TLS](/configuration/shared/tls/)를 참조하십시오.

#### 1.15.0-alpha.6

* 버그 수정 및 개선

#### 1.15.0-alpha.5

* Tailcat 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[Tailcat](https://github.com/tailscale/tailcat)은 Tailscale에서 제어 평면을 제외한 데이터 평면입니다. DERP를 통해 지점 간 WireGuard 터널을 설정하며 NAT 통과를 지원합니다.

[Tailcat 인바운드](/configuration/inbound/tailcat/) 및 [Tailcat 아웃바운드](/configuration/outbound/tailcat/)를 참조하십시오.

DERP 서비스에서 새 `verify_client_inbound` 및 `verify_client_key` 옵션으로 Tailcat 클라이언트를 검증할 수 있습니다. [DERP 서비스](/configuration/service/derp/#verify_client_inbound)를 참조하십시오.

#### 1.15.0-alpha.4

* 버그 수정 및 개선

#### 1.14.1

* 버그 수정 및 개선

#### 1.15.0-alpha.3

* 새 TCP/IP 스택으로 TUN 성능 대폭 개선 **1**
* 버그 수정 및 개선

**1**:

1.15.0부터 sing-tun은 자체 TCP/IP 스택을 사용합니다. 이전의 모든 구현에 비해 최대 성능과 에너지 효율이 크게 향상되고 메모리 사용량도 대폭 줄었습니다. 이 스택을 사용하려면 `stack` 옵션을 제거하십시오.

`stack` 옵션은 지원이 중단되었으며 sing-box 1.17.0에서 제거될 예정입니다. [마이그레이션](/migration/#tun-스택-마이그레이션)을 참조하십시오.

#### 1.15.0-alpha.1

* Android에서 `auto_redirect`의 모든 기능 구현 **1**
* 엔드포인트에 `on_demand` 옵션 추가 **2**
* 캐시 파일 쓰기 버퍼링 추가 **3**
* 버그 수정 및 개선

**1**:

이제 Android에서 그래픽 클라이언트의 루트 서비스나 루트 셸을 통해 `auto_redirect`의 모든 기능을 사용할 수 있습니다.

[TUN](/configuration/inbound/tun/#auto_redirect)을 참조하십시오.

**2**:

필요할 때 엔드포인트의 연결을 해제할 수 있습니다.

[WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN 클라이언트](/configuration/endpoint/openvpn-client/#on_demand) 및 [OpenConnect](/configuration/endpoint/openconnect/#on_demand)를 참조하십시오.

**3**:

[캐시 파일](/configuration/experimental/cache-file/#buffer_size)을 참조하십시오.

#### 1.14.0

1.13 이후 주요 변경 사항

* iOS 및 tvOS 클라이언트 [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) 배포 재개 **1**
* OpenVPN 클라이언트 및 서버 지원 추가 **2**
* OpenConnect 클라이언트 지원 추가 **3**
* Snell 프로토콜 지원 추가 **4**
* L3 포워딩 지원 및 브리지 아웃바운드 추가 **5**
* 네트워크 네임스페이스 지원 추가 **6**
* sing-box API 서비스, 대시보드 및 원격 제어 기능 도입 **7**
* `api` 명령 추가 **8**
* USB/IP 서비스 추가 **9**
* Hysteria Realm 서비스 및 Hysteria2 NAT 통과 지원 추가 **10**
* Hysteria2에 Chrome QUIC 지문 모방, BBR 프로필, 포트 전환 간격 무작위화 및 gecko 난독화 추가 **11**
* `evaluate` DNS 규칙 동작, 응답 매칭 필드 및 DNS 응답 병렬 평가 추가 **12**
* 내부 DNS 조회에도 `ip_version` 및 `query_type` 적용 **13**
* 정의가 불명확했던 규칙 세트 매칭 동작 수정 **14**
* 낙관적 DNS 캐시 추가 **15**
* DNS 쿼리 시간 초과 옵션 추가 **16**
* mDNS DNS 서버 및 `preferred_by` DNS 규칙 항목 추가 **17**
* `source_mac_address` 및 `source_hostname` 규칙 항목 추가 **18**
* TUN DNS 모드 사용자 지정 지원 및 기본적으로 인터페이스의 DNS 요청 가로채기 **19**
* 새 UDP NAT 옵션 추가 **20**
* 사전 매칭에 `sniff` 지원 추가 **21**
* HTTP 클라이언트 통합 **22**
* HTTP/2 및 QUIC 매개변수 통일 **23**
* 인증서 공급자 체계를 사용하도록 ACME 지원 방식 변경 **24**
* Cloudflare Origin CA 및 Tailscale 인증서 공급자 추가 **25**
* TLS 스푸핑 추가 **26**
* Windows 및 Apple TLS 엔진과 Apple HTTP 엔진 추가 **27**
* Tailscale SSH 서버 및 Taildrop 지원 추가 **28**
* JSON Schema 지원 추가 **29**
* 규칙 세트에 여러 태그 및 `initial_path` 지원 추가 **30**
* 라우팅 규칙, DNS 규칙 및 헤드리스 규칙에 `package_name_regex` 항목 추가
* DNS 규칙에 `query_client_subnet` 및 `query_dnssec` 항목, DNS 규칙 동작에 `remove_client_subnet` 옵션 추가
* SSH 아웃바운드에 암호, MAC 및 키 교환 알고리즘 옵션 추가
* cloudflared 인바운드 추가
* TUN에 `include_mac_address` 및 `exclude_mac_address` 옵션 추가
* TLS에 `handshake_timeout` 옵션 추가
* Tailscale에 `listen_port` 및 `accept_search_domain` 옵션 추가
* 서식 지정 시 주석 보존
* 예고한 대로 [지원 중단 기능](/deprecated/) 제거
* Windows 및 Linux용 [sing-box for Desktop](/clients/desktop/) 출시 **31**
* 탈옥한 iOS용 릴리스 추가 **32**
* Apple, Android 및 데스크톱 클라이언트에 JSON 편집기 자동 완성, 전력 사용 보고서, 보고서 내보내기 암호화 추가 및 업데이트 도구 개선
* Linux 패키지 및 Docker에 beta, testing, oldstable 릴리스 채널 추가 **33**
* go1.24 지원 종료 **34**
* quic-go v0.61.0 버전으로 업데이트
* gVisor 20260727.0 버전으로 업데이트
* Tailscale v1.102.1 버전으로 업데이트
* uTLS v1.8.7 버전으로 업데이트
* NaiveProxy v150.0.7871.63-2 버전으로 업데이트

**1**:

Apple 플랫폼 클라이언트를 새 Apple 개발자 계정으로 이전했습니다. iOS 및 tvOS 클라이언트는 sing-box MT라는 이름으로 App Store에서 다시 제공됩니다. 이전 App Store 버전(sing-box VT) 사용자는 새 앱을 설치해야 합니다.

사용 권한 제한으로 macOS App Store에서 더 이상 SFM을 제공하지 않습니다. [독립 실행형 버전](/clients/apple/#다운로드-macos-독립-실행형-버전)을 사용하십시오. 이전 앱의 프로필과 설정은 자동으로 이전되지 않습니다. [마이그레이션](/migration/#macos-독립-실행형-클라이언트-데이터-마이그레이션)을 참조하십시오.

**2**:

새 [OpenVPN 클라이언트](/configuration/endpoint/openvpn-client/) 및 [OpenVPN 서버](/configuration/endpoint/openvpn-server/) 엔드포인트는 표준 OpenVPN 클라이언트 및 서버와 호환됩니다. 정적 키 모드, 레거시 암호 및 다이제스트, OpenVPN 호환 인증서 검사와 터널 주소 지정, MSS 계산, 재전송 공격 방지 윈도우, 타이머 및 TLS 재협상 옵션을 지원합니다. 새 [OpenVPN DNS 서버](/configuration/dns/server/openvpn/)는 OpenVPN 서버에서 푸시한 DNS 옵션을 사용합니다. sing-box 그래픽 클라이언트 및 [대시보드](https://github.com/SagerNet/sing-box-dashboard)에서 대화형 클라이언트 인증을 사용할 수 있습니다.

**3**:

새 [OpenConnect 클라이언트](/configuration/endpoint/openconnect/) 엔드포인트는 Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure 및 Juniper Network Connect VPN 서버를 지원합니다. AnyConnect SSO(통합 로그인), 기존 인증 세션, OIDC Bearer 인증, AnyConnect 압축 및 [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) 옵션을 통한 Fortinet 호스트 검사도 지원합니다. 새 [OpenConnect DNS 서버](/configuration/dns/server/openconnect/)는 서버에서 푸시한 분할 DNS 리졸버를 사용합니다. sing-box 그래픽 클라이언트 및 [대시보드](https://github.com/SagerNet/sing-box-dashboard)에서 대화형 인증을 사용할 수 있습니다.

**4**:

Surge는 소스를 공개하지 않고 보급을 제한하면 [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)을 은밀하게 유지할 수 있다고 보지만, 2026년에는 이미 불가능한 일입니다. 그래도 Snell에는 TCP의 의미 체계를 온전히 보존하는 멀티플렉싱 지원과 다양한 트래픽 특성 등 다른 무작위 트래픽 프로토콜에는 없는 장점이 있습니다. 그래서 새 프로토콜을 만드는 대신 Snell을 [Go로 구현했습니다](https://github.com/SagerNet/sing-snell). v5 QUIC 프록시를 제외한 모든 기능을 갖추었으며 공식 구현과 최대한 동일하게 동작하고 성능도 공식 구현과 동등하거나 더 우수합니다.

[Snell 인바운드](/configuration/inbound/snell/) 및 [Snell 아웃바운드](/configuration/outbound/snell/)를 참조하십시오.

**5**:

sing-box 1.13.0에서 도입한 ICMP 프록시 지원을 확장했습니다. 이제 L3 인바운드(TUN, WireGuard 및 Tailscale)의 TCP 및 UDP 트래픽을 L4로 변환하지 않고 L3에서 WireGuard 및 Tailscale 엔드포인트로 직접 전달할 수 있습니다.

새 [`bridge`](/configuration/outbound/bridge/) 아웃바운드는 L3에서 `direct`에 해당하는 기능을 제공합니다. TUN이나 다른 L3 엔드포인트의 L3 트래픽(TCP, UDP 및 ICMP)을 네트워크 인터페이스를 통해 직접 내보냅니다. 권한 상승이 필요하며 Linux, macOS, Windows(WinDivert 사용), 루팅한 Android 및 탈옥한 iOS에서 지원됩니다. [`preferred_by`](/configuration/route/rule/#preferred_by) 라우팅 규칙 항목과도 함께 사용할 수 있습니다.

[사전 매칭](/configuration/shared/pre-match/)을 참조하십시오.

**6**:

새 [`network_namespaces`](/configuration/network-namespace/) 옵션은 인바운드와 아웃바운드에서 사용할 Linux 네트워크 네임스페이스를 정의합니다. 새 TUN [`netns`](/configuration/inbound/tun/#netns) 필드와 기존 [리슨](/configuration/shared/listen/#netns) 및 [다이얼](/configuration/shared/dial/#netns) 설정의 `netns` 필드에서 태그로 참조할 수 있습니다.

[`unshare`](/configuration/network-namespace/unshare/) 유형은 시작 시 루트 권한 없이 네임스페이스를 생성합니다. 루트 권한이 없는 sing-box도 네임스페이스 안에서 TUN(`auto_route` 및 `auto_redirect` 포함)을 제공할 수 있으며, `nsenter`로 해당 네임스페이스에 진입할 수 있습니다.

**7**:

새 [sing-box API 서비스](/configuration/service/api/)는 실행 중인 sing-box 인스턴스를 모니터링하고 제어하는 gRPC 서버입니다. 그래픽 클라이언트가 로컬에서 사용하는 것과 동일한 인터페이스로 서비스 상태, 로그, 아웃바운드 그룹(선택 및 URL 테스트), Clash 모드, 연결 추적과 네트워크 품질 테스트, STUN 테스트, Tailscale 작업 등의 도구를 제공합니다. [`dashboard`](/configuration/service/api/#dashboard) 옵션을 사용하면 [sing-box-dashboard](/configuration/service/api/#dashboard)를 다운로드하고 업데이트하며 자체 리스너를 통해 직접 제공할 수도 있습니다.

그래픽 클라이언트에서 API 서비스를 실행하는 원격 sing-box 인스턴스를 제어할 수 있습니다. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)는 API 서비스용 새 웹 클라이언트로 그래픽 클라이언트와 거의 동일한 사용 환경을 제공합니다. 공개 인스턴스는 <http://sing-box-dashboard.sagernet.org> (단축 주소 dash.sing-box.app)에서 이용할 수 있습니다.

**8**:

새 `sing-box api` 명령은 [API 서비스](/configuration/service/api/)용 CLI 클라이언트로 그래픽 클라이언트 및 대시보드와 동일한 작업을 지원합니다.

**9**:

새 [USB/IP 서버](/configuration/service/usbip-server/) 및 [USB/IP 클라이언트](/configuration/service/usbip-client/) 서비스는 [USB/IP](https://usbip.sourceforge.net/) 프로토콜로 USB 장치를 내보내고 가져옵니다. 표준 USB/IP와의 상호 운용성을 유지하면서 핫플러그를 지원하는 [sing-usbip](https://github.com/SagerNet/sing-usbip) 프로젝트를 기반으로 합니다. 구성에서 선택한 로컬 장치 내보내기(`provider: default`)는 Linux, Windows 및 macOS에서 CLI로 실행하며 권한 상승이 필요합니다. macOS에서는 추가로 CGO 빌드가 필요하며 시스템 무결성 보호를 비활성화해야 합니다. `provider: dynamic` 설정을 사용하면 그래픽 클라이언트 또는 [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)에서 실행 중에 API 서비스를 통해 장치를 제공합니다.

**10**:

새 [Hysteria Realm 서비스](/configuration/service/hysteria-realm/)는 Hysteria2의 NAT 통과를 위한 랑데부 서비스입니다. NAT 뒤에 있는 Hysteria2 서버는 새 인바운드 필드 [`realm`](/configuration/inbound/hysteria2/#realm)을 통해 Realm에 등록하며 클라이언트는 새 아웃바운드 필드 [`realm`](/configuration/outbound/hysteria2/#realm)을 사용하여 Realm을 통해 해당 서버에 연결합니다. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version)은 Realm 연결을 단일 IP 버전으로 제한하고 [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping)은 UPnP 또는 NAT-PMP를 통해 로컬 게이트웨이의 UDP 포트 매핑을 유지합니다.

**11**:

이제 Hysteria2 클라이언트 연결은 기본적으로 Chrome의 QUIC 핸드셰이크를 모방하므로 핸드셰이크 지문으로 트래픽을 식별하기가 더 어려워집니다. Chrome은 Ed25519 지원을 명시하지 않으므로 Ed25519 인증서를 사용하는 서버에서는 핸드셰이크가 실패합니다. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) 옵션을 참조하십시오.

또한 [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) 및 [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) 옵션을 추가하고, 기존 `salamander` 외에 새로운 QUIC 트래픽 난독화 유형 `gecko`를 추가했습니다. [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) 및 [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)를 설정할 수 있습니다.

**12**:

응답 매칭 필드([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), [`response_extra`](/configuration/dns/rule/#response_extra))는 평가된 DNS 응답을 매칭합니다. 새 [`match_response`](/configuration/dns/rule/#match_response) 필드로 활성화하며 앞선 [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS 규칙 동작으로 값을 채웁니다. [`respond`](/configuration/dns/rule_action/#respond) 동작으로 평가된 응답을 직접 반환할 수도 있습니다.

`evaluate` 동작으로 각 응답에 `tag`를 지정할 수 있습니다. 이렇게 하면 여러 응답의 평가 결과를 함께 유지하고 태그를 지정한 `match_response` 규칙으로 선택할 수 있습니다. 새 [`race`](/configuration/dns/rule_action/#race) 필드를 사용하면 응답에 따라 달라지는 규칙을 병렬로 평가하여 가장 먼저 매칭되는 규칙을 적용하고 나머지 쿼리를 취소합니다. `speculative` 옵션을 사용하면 병렬 규칙의 결과를 기다리는 동안에도 `evaluate` 및 `route` 쿼리를 시작할 수 있습니다.

이에 따라 DNS 규칙의 레거시 주소 필터 필드(`match_response` 없이 사용하는 `ip_cidr`, `ip_is_private`), 레거시 `strategy` DNS 규칙 동작 옵션 및 레거시 `rule_set_ip_cidr_accept_empty` DNS 규칙 항목의 지원이 중단됩니다. 세 가지 모두 sing-box 1.16.0에서 제거될 예정입니다. [마이그레이션](/migration/#주소-필터-필드를-응답-매칭으로-마이그레이션)을 참조하십시오.

**13**:

이제 DNS 규칙의 `ip_version` 및 `query_type` 필드와 참조된 규칙 세트의 `query_type` 필드가 모든 DNS 규칙 평가에 적용됩니다. 특정 DNS 서버를 지정하지 않는 내부 도메인 확인(예를 들어 `server`를 설정하지 않은 `resolve` 라우팅 규칙 동작)도 포함됩니다. 이 필드와 **12**에서 지원 중단된 레거시 DNS 필드를 같은 DNS 구성에서 함께 사용할 수 없습니다. 이러한 구성은 시작 시 거부됩니다. [마이그레이션](/migration/#dns-규칙의-ip_version-및-query_type-동작-변경)을 참조하십시오.

**14**:

지금까지 규칙 세트 매칭은 규칙 세트 안의 필드를 해당 세트를 참조하는 규칙에 병합해 매칭하는 방식으로 설명해 왔습니다. 하지만 이 설명은 규칙 세트에 `invert`가 없는 `default` 규칙이 단 하나 있을 때만 직관적으로 이해할 수 있습니다. 이제 이 경우에만 병합 매칭을 적용합니다. 그 외에 참조하는 규칙 세트는 `other field`로 매칭되며, 내부 규칙 중 하나라도 단독으로 매칭되면 해당 규칙 세트가 매칭됩니다. 이번에 수정한 동작은 그동안 사실상 정의되지 않은 데다 직관에 어긋나 이해하기 어려웠습니다. 따라서 작성자도 동작 원리를 모른 채 사용하던 구성을 제외하면 호환성을 깨는 변경은 아니라고 봅니다.

**15**:

낙관적 DNS 캐시는 만료된 캐시 응답을 즉시 반환하고 백그라운드에서 갱신하여 반복 쿼리에서 특히 오래 걸리는 응답의 지연 시간을 줄입니다. DNS 옵션의 [`optimistic`](/configuration/dns/#optimistic)으로 활성화하며 새 캐시 파일 옵션 [`store_dns`](/configuration/experimental/cache-file/#store_dns)를 사용하면 재시작 후에도 캐시를 유지할 수 있습니다. DNS 규칙 동작과 `resolve` 라우팅 규칙 동작에서 쿼리별로 [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) 필드를 설정할 수도 있습니다.

이에 따라 `independent_cache` DNS 옵션과 `store_rdrc` 캐시 파일 옵션(`store_dns`로 대체)의 지원이 중단되며 두 옵션 모두 sing-box 1.16.0에서 제거될 예정입니다. [마이그레이션](/migration/#독립-dns-캐시-마이그레이션)을 참조하십시오.

**16**:

[`dns.timeout`](/configuration/dns/#timeout) 옵션을 추가했습니다. [DNS 규칙 동작](/configuration/dns/rule_action/#timeout) 및 [`resolve` 라우팅 규칙 동작](/configuration/route/rule_action/#timeout)에서 쿼리별로 이 설정을 재정의할 수 있습니다. [`domain_resolver`](/configuration/shared/dial/#domain_resolver)에도 `timeout` 필드를 추가했습니다.

**17**:

새 [mDNS DNS 서버](/configuration/dns/server/mdns/)는 로컬 네트워크에서 멀티캐스트로 쿼리를 보냅니다. 기본 [로컬 DNS 서버](/configuration/dns/server/local/)도 `*.local.` 및 IPv4/IPv6 링크 로컬 역방향 조회 영역을 확인합니다. 새 [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) 옵션을 사용하면 레이블이 하나인 호스트에 대해 [이웃 리졸버](/configuration/shared/neighbor/)의 정보로 응답합니다.

새 [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS 규칙 항목은 목록의 DNS 서버들이 우선 처리하는 도메인 이름을 매칭합니다. 지원하는 서버 유형은 `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` 및 `resolved`입니다.

**18**:

[이웃 확인](/configuration/shared/neighbor/)을 통해 MAC 주소와 호스트 이름으로 LAN 장치를 매칭하는 규칙 항목을 추가했습니다. Linux, macOS 및 Android와 macOS용 그래픽 클라이언트에서 지원합니다.

[라우팅 규칙](/configuration/route/rule/#source_mac_address) 및 [DNS 규칙](/configuration/dns/rule/#source_mac_address)을 참조하십시오.

**19**:

TUN 인바운드에 [`dns_mode`](/configuration/inbound/tun/#dns_mode) 및 [`dns_address`](/configuration/inbound/tun/#dns_address)를 추가했습니다. 이제 기본 모드인 `hijack`에서는 플랫폼 고유 방식으로 인터페이스 DNS를 설정하고 플랫폼 수준에서 DNS 요청을 가로챕니다. DNS 설정에는 Linux에서 `systemd-resolved`를, Windows 및 Apple 플랫폼에서 인터페이스별 DNS를 사용합니다. Linux에서는 `iproute2` 규칙을 사용하며 `auto_redirect`가 활성화된 경우 nftables DNAT를 사용합니다. Windows에서는 `strict_route`가 활성화된 경우 WFP 필터를 사용합니다.

**20**:

새 [UDP NAT](/configuration/shared/udp-nat/) 설정 항목인 [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) 및 [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) 필드로 TUN 인바운드, TProxy 인바운드 및 WireGuard 엔드포인트의 NAT 매핑과 필터링 동작 및 최대 UDP NAT 세션 수를 설정할 수 있습니다.

**21**:

이제 UDP 연결의 사전 매칭에서도 `sniff` 동작을 사용할 수 있습니다.

[사전 매칭](/configuration/shared/pre-match/#sniff)을 참조하십시오.

**22**:

새 최상위 [`http_clients`](/configuration/shared/http-client/) 옵션으로 재사용 가능한 HTTP 클라이언트(엔진, 버전, 다이얼러, TLS, HTTP/2 및 QUIC 매개변수)를 정의합니다. 외부로 HTTP 요청을 보내는 구성 요소인 원격 규칙 세트, ACME 및 Cloudflare Origin CA 인증서 공급자, DERP의 `verify_client_url`에서는 이제 각 구성 요소에 직접 지정하던 다이얼 및 TLS 필드 대신 인라인 HTTP 클라이언트 객체나 `http_clients` 항목의 태그를 사용할 수 있습니다.

[`route.default_http_client`](/configuration/route/#default_http_client)로 원격 규칙 세트의 기본 클라이언트를 선택합니다. 기존 폴백 동작(`http_clients`가 완전히 비어 있으면 기본 아웃바운드 사용)은 지원이 중단되었으며 레거시 원격 규칙 세트 옵션 `download_detour`와 함께 sing-box 1.16.0에서 제거될 예정입니다.

**23**:

이제 QUIC 기반 아웃바운드([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/))와 HTTP/2 또는 HTTP/3을 사용하는 HTTP 클라이언트가 [HTTP/2](/configuration/shared/http2/) 및 [QUIC](/configuration/shared/quic/) 매개변수를 공유합니다.

이에 따라 Hysteria v1의 조정 필드 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` 및 `disable_mtu_discovery`의 지원이 중단되며 sing-box 1.16.0에서 제거될 예정입니다.

**24**:

TLS의 인라인 ACME 옵션은 지원이 중단되었으며 새 TLS 필드 [`certificate_provider`](/configuration/shared/tls/#certificate_provider)로 참조하는 [인증서 공급자](/configuration/shared/tls/#certificate_provider) 체계로 대체됩니다. [ACME](/configuration/shared/certificate-provider/acme/) 공급자에 `account_key`, `key_type`, `profile`(IP 주소 인증서 포함) 및 `http_client` 옵션을 추가하고 [DNS-01 챌린지](/configuration/shared/dns01_challenge/) 공급자에 `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` 및 `override_domain` 옵션을 추가했습니다. [마이그레이션](/migration/#인라인-acme를-인증서-공급자로-마이그레이션)을 참조하십시오.

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) 및 [Tailscale](/configuration/shared/certificate-provider/tailscale/)을 참조하십시오.

**26**:

아웃바운드 TLS에 [`spoof`](/configuration/shared/tls/#spoof) 및 [`spoof_method`](/configuration/shared/tls/#spoof_method) 필드를, 라우팅 규칙 동작에 [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) 및 [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) 필드를 추가했습니다. 활성화하면 실제 핸드셰이크 전에 허용 목록의 SNI를 담은 위조 ClientHello를 보내 SNI를 필터링하는 중간 장비를 속입니다. Linux 및 macOS에서는 `CAP_NET_RAW`와 `CAP_NET_ADMIN` 또는 루트 권한이 필요하고 Windows에서는 관리자 권한이 필요합니다(ARM64는 지원하지 않음).

**27**:

Windows 빌드 17763 이상에서 아웃바운드 TLS [`engine`](/configuration/shared/tls/#engine)을 새 값 `windows`로 설정하면 SSPI를 통해 Schannel이 TLS 핸드셰이크를 처리합니다.

아웃바운드 TLS `engine` 필드에 새 값 `apple`을 지정하면 `Network.framework`가 TLS 핸드셰이크를 처리하고, [HTTP 클라이언트의 `engine`](/configuration/shared/http-client/#engine) 필드에 새 값 `apple`을 지정하면 `NSURLSession`이 HTTP 요청을 처리합니다.

**28**:

새 [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) 필드로 tailnet의 22번 포트에서 Tailscale SSH 서버를 실행합니다. Tailscale 관리 콘솔의 SSH ACL로 액세스를 제어합니다.

이제 [Tailscale](/configuration/endpoint/tailscale/) 엔드포인트는 [Taildrop](https://tailscale.com/kb/1106/taildrop)도 지원합니다. 받은 파일은 [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)로 설정한 디렉터리에 저장됩니다. 그래픽 클라이언트, 대시보드 또는 `sing-box api` 명령을 통해 파일을 보내고 관리할 수 있습니다.

**29**:

이제 sing-box에서 구성용 [JSON Schema](/configuration/schema/)를 제공하므로 호환되는 편집기에서 자동 완성과 유효성 검사를 사용할 수 있습니다. 새 최상위 `$schema` 필드로 문서와 함께 게시된 스키마를 선택할 수 있으며 새 `sing-box schema` 명령은 현재 바이너리 및 빌드 태그에 맞는 스키마를 생성합니다.

**30**:

이제 규칙 세트의 [`tag`](/configuration/rule-set/#tag) 필드에 태그 목록을 지정하여 다른 옵션을 공유하는 여러 규칙 세트를 한 번에 정의할 수 있습니다. `path` 또는 `url`의 `{tag}` 자리표시자는 각 태그로 대체됩니다. 새 [`initial_path`](/configuration/rule-set/#initial_path) 옵션으로 원격 규칙 세트의 초기 내용을 제공합니다.

**31**:

새 [sing-box for Desktop](/clients/desktop/) 클라이언트는 다른 표준 sing-box 그래픽 클라이언트와 동일한 사용 환경을 제공합니다. Windows 10 이상(x64 / x86 / arm64)과 Linux(x64 / arm64 / armv7l)에서 사용할 수 있으며 [GitHub 릴리스](https://github.com/SagerNet/sing-box/releases)에서 배포합니다.

**32**:

iOS용 [sing-box for Apple](/clients/apple/) 클라이언트의 탈옥 기기용 빌드를 새로 제공합니다. 루트리스 탈옥을 적용한 iOS 15.0 이상용 `.deb` 패키지(`SFI-iphoneos-arm64.deb`)로 [GitHub 릴리스](https://github.com/SagerNet/sing-box/releases)에서 배포합니다. App Store 및 TestFlight 빌드와 달리 기기에서 [Tailscale SSH 서버](/configuration/endpoint/tailscale/#ssh_server)를 실행할 수 있으며 라우팅 및 DNS 규칙에서 [프로세스 매칭](/configuration/route/rule/#process_name)을 지원합니다.

**33**:

이제 Linux 패키지와 Docker 이미지를 `sing-box` / `latest`(안정 버전), `sing-box-beta` / `latest-beta`(안정화 단계의 사전 릴리스), `sing-box-testing` / `latest-testing`(테스트 브랜치), `sing-box-oldstable` / `latest-oldstable`(이전 안정 브랜치)의 네 채널로 배포합니다.

**34**:

유지 관리상의 어려움으로 인해 sing-box 1.14.0 컴파일에 Go 1.25 이상이 필요합니다.

#### 1.14.0-rc.5

* 버그 수정 및 개선

#### 1.13.21

* 버그 수정 및 개선

#### 1.14.0-rc.4

* 버그 수정 및 개선

#### 1.13.20

* 버그 수정 및 개선

#### 1.14.0-rc.2

* Apple 플랫폼 클라이언트를 새 Apple 개발자 계정으로 이전 **1**
* 버그 수정 및 개선

**1**:

macOS 독립 실행형 클라이언트의 프로필과 설정은 자동으로 이전되지 않습니다. [마이그레이션](/migration/#macos-독립-실행형-클라이언트-데이터-마이그레이션)을 참조하십시오.

#### 1.14.0-rc.1

* 버그 수정 및 개선

#### 1.13.19

* 버그 수정 및 개선

#### 1.14.0-beta.16

* 버그 수정 및 개선

#### 1.14.0-beta.15

* `api` 명령 추가 **1**
* Taildrop 지원 추가 **2**
* Tailscale 엔드포인트에 `listen_port` 옵션 추가
* 버그 수정 및 개선

**1**:

새 `sing-box api` 명령은 [API 서비스](/configuration/service/api/)용 CLI 클라이언트로 그래픽 클라이언트 및 대시보드와 동일한 작업을 지원합니다.

**2**:

이제 [Tailscale](/configuration/endpoint/tailscale/) 엔드포인트는 Tailscale의 파일 공유 기능인 [Taildrop](https://tailscale.com/kb/1106/taildrop)을 지원합니다. 받은 파일은 새 [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) 옵션으로 설정한 디렉터리(기본값 `Taildrop`)에 저장됩니다. 그래픽 클라이언트, 대시보드 또는 새 `sing-box api` 명령을 통해 파일을 보내고 관리할 수 있습니다.

#### 1.14.0-beta.14

* 버그 수정 및 개선

#### 1.13.18

* naiveproxy v150.0.7871.63-1 버전으로 업데이트
* 버그 수정 및 개선

#### 1.14.0-beta.10

* 버그 수정 및 개선

#### 1.14.0-beta.7

* Hysteria2에 Chrome QUIC 지문 모방 기능 추가 **1**
* quic-go v0.61.0 버전으로 업데이트
* tailscale v1.102.1 버전으로 업데이트
* gvisor 20260727.0 버전으로 업데이트
* 버그 수정 및 개선

**1**:

이제 Hysteria2 클라이언트 연결은 기본적으로 Chrome의 QUIC 핸드셰이크를 모방하므로 핸드셰이크 지문으로 트래픽을 식별하기가 더 어려워집니다. Chrome은 Ed25519 지원을 명시하지 않으므로 Ed25519 인증서를 사용하는 서버에서는 핸드셰이크가 실패합니다. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) 옵션을 참조하십시오.

#### 1.14.0-beta.5

* 기본적으로 AnyTLS 요청에서 클라이언트 메타데이터 제외 **1**
* naiveproxy v150.0.7871.63-1 버전으로 업데이트
* 버그 수정 및 개선

**1**:

AnyTLS 클라이언트 구현이 **오픈 소스 서버에서 사용하지 않는** 메타데이터를 전송한다는 사실을 확인했습니다. 일부 업체가 이 정보를 사용자 프로파일링과 차별에 활용한다는 보고도 있습니다. 이제 이 값은 기본적으로 비어 있으며 사용자가 직접 지정할 수 있습니다. [AnyTLS 클라이언트 메타데이터](/manual/misc/anytls-client-metadata/)를 참조하십시오.

#### 1.13.16

* 기본적으로 AnyTLS 요청에서 클라이언트 메타데이터 제외 **1**
* 버그 수정 및 개선

**1**:

AnyTLS 클라이언트 구현이 **오픈 소스 서버에서 사용하지 않는** 메타데이터를 전송한다는 사실을 확인했습니다. 일부 업체가 이 정보를 사용자 프로파일링과 차별에 활용한다는 보고도 있습니다. 이제 이 값은 기본적으로 비어 있으며 사용자가 직접 지정할 수 있습니다. [AnyTLS 클라이언트 메타데이터](/manual/misc/anytls-client-metadata/)를 참조하십시오.

#### 1.14.0-beta.4

* 버그 수정 및 개선

#### 1.13.15

* 버그 수정 및 개선

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) 지원 추가 **1**
* 버그 수정 및 개선

**1**:

이제 sing-box에서 구성용 JSON Schema를 제공하므로 호환되는 편집기에서 자동 완성과 유효성 검사를 사용할 수 있습니다. 새 최상위 `$schema` 필드로 문서와 함께 게시된 스키마를 선택할 수 있으며 새 `sing-box schema` 명령은 현재 바이너리 및 빌드 태그에 맞는 스키마를 생성합니다.

macOS, Android, Windows 및 Linux용 그래픽 클라이언트의 JSON 편집기 사용 환경도 개선하고 스키마 기반 자동 완성 지원을 추가했습니다.

#### 1.14.0-beta.1

* 정의가 불명확했던 규칙 세트 매칭 동작 수정 **1**
* DNS 응답 병렬 평가 지원 추가 **2**
* 버그 수정 및 개선

**1**:

지금까지 규칙 세트 매칭은 규칙 세트 안의 필드를 해당 세트를 참조하는 규칙에 병합해 매칭하는 방식으로 설명해 왔습니다. 하지만 이 설명은 규칙 세트에 `invert`가 없는 `default` 규칙이 단 하나 있을 때만 직관적으로 이해할 수 있습니다. 이제 이 경우에만 병합 매칭을 적용합니다. 그 외에 참조하는 규칙 세트는 `other field`로 매칭되며, 내부 규칙 중 하나라도 단독으로 매칭되면 해당 규칙 세트가 매칭됩니다. 이번에 수정한 동작은 그동안 사실상 정의되지 않은 데다 직관에 어긋나 이해하기 어려웠습니다. 따라서 작성자도 동작 원리를 모른 채 사용하던 구성을 제외하면 호환성을 깨는 변경은 아니라고 봅니다.

**2**:

이제 [`evaluate`](/configuration/dns/rule_action/#evaluate) 동작으로 각 응답에 `tag`를 지정할 수 있습니다. 이렇게 하면 여러 응답의 평가 결과를 함께 유지하고 태그를 지정한 [`match_response`](/configuration/dns/rule/#match_response) 규칙으로 선택할 수 있습니다. 새 [`race`](/configuration/dns/rule_action/#race) 필드를 사용하면 응답에 따라 달라지는 규칙을 병렬로 평가하여 가장 먼저 매칭되는 규칙을 적용하고 나머지 쿼리를 취소합니다. `speculative` 옵션을 사용하면 병렬 규칙의 결과를 기다리는 동안에도 `evaluate` 및 `route` 쿼리를 시작할 수 있습니다. 이 경우 사용하지 않을 쿼리가 발생할 수 있지만 지연 시간은 줄어듭니다.

#### 1.14.0-alpha.50

* OpenVPN 상호 운용성 개선 **1**
* OpenConnect 상호 운용성 개선 **2**
* Fortinet 호스트 검사 지원 추가 **3**
* 버그 수정 및 개선

**1**:

이제 OpenVPN 클라이언트와 서버는 정적 키 모드, 추가 레거시 암호 및 다이제스트, OpenVPN 호환 인증서 용도, 키 사용, 확장 키 사용 및 인증서 프로필 검사를 통해 더 많은 기존 환경과 호환됩니다. 터널 주소 지정, MSS 계산, 재전송 공격 방지 윈도우, 타이머 및 TLS 재협상에 관한 OpenVPN 옵션도 더 많이 지원합니다. 새 [OpenVPN DNS 서버](/configuration/dns/server/openvpn/)는 OpenVPN 서버에서 푸시한 최신 및 레거시 DNS 옵션을 모두 사용할 수 있으며 sing-box 서버도 두 형식 모두 푸시할 수 있습니다.

**2**:

이제 OpenConnect 클라이언트는 기존 인증 세션, OIDC Bearer 인증, 추가 플랫폼 및 AnyConnect 모바일 식별 필드, AnyConnect 압축을 지원합니다. MTU, DPD 및 재연결 시점, TCP 연결 유지, TLS 신뢰 설정과 인증서 고정도 제어할 수 있습니다. 새 [OpenConnect DNS 서버](/configuration/dns/server/openconnect/)는 서버에서 푸시한 분할 DNS 리졸버를 사용하며 설정에 따라 일반 리졸버도 사용할 수 있습니다.

**3**:

이제 [OpenConnect 클라이언트](/configuration/endpoint/openconnect/) 엔드포인트는 새 [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) 옵션으로 Fortinet 호스트 검사 결과를 제출할 수 있습니다.

#### 1.14.0-alpha.48

* AnyConnect에 SSO 지원 추가 **1**
* [데스크톱 클라이언트 앱](/clients/desktop/)에 Linux 지원 추가 **2**
* 버그 수정 및 개선

**1**:

이제 [OpenConnect 클라이언트](/configuration/endpoint/openconnect/) 엔드포인트는 Cisco AnyConnect 서버에 대한 SSO(통합 로그인) 인증을 지원합니다. sing-box 그래픽 클라이언트에서 사용할 수 있습니다.

**2**:

이제 [GitHub 릴리스](https://github.com/SagerNet/sing-box/releases)에서 Linux용 [sing-box for Desktop](/clients/desktop/) 클라이언트(x64 / arm64 / armv7l)를 받을 수 있습니다.

#### 1.14.0-alpha.47

* OpenVPN 클라이언트 및 서버 지원 추가 **1**
* OpenConnect 클라이언트 지원 추가 **2**
* 버그 수정 및 개선

**1**:

새 [OpenVPN 클라이언트](/configuration/endpoint/openvpn-client/) 및 [OpenVPN 서버](/configuration/endpoint/openvpn-server/) 엔드포인트는 표준 OpenVPN 클라이언트 및 서버와 호환됩니다. sing-box 그래픽 클라이언트 및 [대시보드](https://github.com/SagerNet/sing-box-dashboard)에서 대화형 클라이언트 인증을 사용할 수 있습니다.

**2**:

새 [OpenConnect 클라이언트](/configuration/endpoint/openconnect/) 엔드포인트는 Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure 및 Juniper Network Connect VPN 서버를 지원합니다. sing-box 그래픽 클라이언트 및 [대시보드](https://github.com/SagerNet/sing-box-dashboard)에서 대화형 인증을 사용할 수 있습니다.

#### 1.14.0-alpha.46

* 규칙 세트에 여러 태그 지원 추가 **1**
* 새 UDP NAT 옵션 추가 **2**
* 버그 수정 및 개선

**1**:

이제 규칙 세트의 [`tag`](/configuration/rule-set/#tag) 필드에 태그 목록을 지정하여 다른 옵션을 공유하는 여러 규칙 세트를 한 번에 정의할 수 있습니다. `path` 또는 `url`의 `{tag}` 자리표시자는 각 태그로 대체됩니다.

**2**:

새 [UDP NAT](/configuration/shared/udp-nat/) 설정 항목인 [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) 및 [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) 필드로 TUN 인바운드, TProxy 인바운드 및 WireGuard 엔드포인트의 NAT 매핑과 필터링 동작 및 최대 UDP NAT 세션 수를 설정할 수 있습니다.

#### 1.14.0-alpha.45

* Windows 클라이언트 앱 개선 **1**
* 버그 수정 및 개선

**1**:

이제 [Windows 클라이언트](/clients/desktop/)에 업데이트 도구가 포함됩니다. Windows 기본 공유 기능으로 sing-box 프로필 및 JSON 파일을 공유할 수 있으며 Tailscale SSH 터미널 문제를 수정했습니다. 그래픽 클라이언트의 [Tailscale SSH 서버](/configuration/endpoint/tailscale/#ssh_server)는 이제 모든 로컬 사용자의 세션을 열 수 있습니다. 명령줄 클라이언트는 계속해서 sing-box를 실행하는 사용자의 세션만 열 수 있습니다. 또한 네트워크와 무관한 권한을 사용하는 구성은 이제 기본적으로 거부됩니다. 안전하지 않은 모드에서 이러한 구성을 허용할 수 있습니다.

#### 1.14.0-alpha.44

* [새 Windows 클라이언트 앱](/clients/desktop/) 출시 **1**
* 버그 수정 및 개선

**1**:

새 [Windows 클라이언트](/clients/desktop/)는 다른 표준 sing-box 그래픽 클라이언트와 동일한 사용 환경을 제공합니다. Windows 10 이상(x64 / x86 / arm64)에서 사용할 수 있으며 [GitHub 릴리스](https://github.com/SagerNet/sing-box/releases)에서 설치 프로그램(`SFW-<version>-<architecture>.exe`)으로 배포합니다.

#### 1.14.0-alpha.43

* 네트워크 네임스페이스 지원 추가 **1**
* 버그 수정 및 개선

**1**:

새 [`network_namespaces`](/configuration/network-namespace/) 옵션은 인바운드와 아웃바운드에서 사용할 Linux 네트워크 네임스페이스를 정의합니다. 새 TUN [`netns`](/configuration/inbound/tun/#netns) 필드와 기존 [리슨](/configuration/shared/listen/#netns) 및 [다이얼](/configuration/shared/dial/#netns) 설정의 `netns` 필드에서 태그로 참조할 수 있습니다.

[`unshare`](/configuration/network-namespace/unshare/) 유형은 시작 시 루트 권한 없이 네임스페이스를 생성합니다. 루트 권한이 없는 sing-box도 네임스페이스 안에서 TUN(`auto_route` 및 `auto_redirect` 포함)을 제공할 수 있으며, `nsenter`로 해당 네임스페이스에 진입할 수 있습니다.

#### 1.14.0-alpha.42

* 버그 수정 및 개선

#### 1.14.0-alpha.41

* Windows에 브리지 지원 추가 **1**
* 브리지에 `preferred_by` 지원 추가 **2**
* Hysteria2 Realm에 IP 버전 제한 추가 **3**
* Hysteria2 Realm에 포트 매핑 추가 **4**
* 버그 수정 및 개선

**1**:

이제 Windows에서도 [`bridge`](/configuration/outbound/bridge/) 아웃바운드를 지원합니다. WinDivert로 구현했으며 관리자 권한이 필요합니다.

**2**:

이제 [`bridge`](/configuration/outbound/bridge/) 아웃바운드를 [`preferred_by`](/configuration/route/rule/#preferred_by) 라우팅 규칙 항목과 함께 사용할 수 있습니다. `route` 규칙에 `preferred_by`를 조건으로 사용하는 것이 좋습니다. [사전 매칭](/configuration/shared/pre-match/)에서만 매칭되며 라우팅할 수 없는 로컬 주소를 제외합니다.

**3**:

새 인바운드 및 아웃바운드 필드 [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version)은 Realm 연결(STUN, 홀 펀칭 및 그 결과로 설정되는 QUIC 경로)을 단일 IP 버전으로 제한합니다.

**4**:

새 인바운드 및 아웃바운드 필드 [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping)은 UPnP 또는 NAT-PMP를 통해 로컬 게이트웨이의 UDP 포트 매핑을 유지합니다. 이를 지원하는 게이트웨이 뒤에서 홀 펀칭의 안정성이 향상됩니다.

#### 1.14.0-alpha.40

* 브리지 아웃바운드 추가 **1**
* 버그 수정 및 개선

**1**:

새 `bridge` 아웃바운드는 L3에서 `direct`에 해당하는 기능을 제공합니다. TUN이나 다른 L3 엔드포인트의 L3 트래픽(TCP, UDP 및 ICMP)을 L4로 변환하지 않고 네트워크 인터페이스를 통해 직접 내보냅니다. 권한 상승이 필요하며 Linux, macOS, 루팅한 Android 및 탈옥한 iOS에서 지원됩니다.

[브리지](/configuration/outbound/bridge/)를 참조하십시오.

#### 1.14.0-alpha.39

* L3 포워딩 지원 추가 **1**
* 버그 수정 및 개선

**1**:

sing-box 1.13.0에서 도입한 ICMP 프록시 지원을 확장했습니다. 이제 L3 인바운드(TUN, WireGuard 및 Tailscale)의 TCP 및 UDP 트래픽을 L4로 변환하지 않고 L3에서 WireGuard 및 Tailscale 엔드포인트로 직접 전달할 수 있습니다.

[사전 매칭](/configuration/shared/pre-match/)을 참조하십시오.

#### 1.14.0-alpha.38

* Snell 프로토콜 지원 추가 **1**
* 버그 수정 및 개선

**1**:

Surge는 소스를 공개하지 않고 보급을 제한하면 [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)을 은밀하게 유지할 수 있다고 보지만, 2026년에는 이미 불가능한 일입니다. 그래도 Snell에는 TCP의 의미 체계를 온전히 보존하는 멀티플렉싱 지원과 다양한 트래픽 특성 등 다른 무작위 트래픽 프로토콜에는 없는 장점이 있습니다. 그래서 새 프로토콜을 만드는 대신 Snell을 [Go로 구현했습니다](https://github.com/SagerNet/sing-snell). v5 QUIC 프록시를 제외한 모든 기능을 갖추었으며 공식 구현과 최대한 동일하게 동작하고 성능도 공식 구현과 동등하거나 더 우수합니다.

[Snell 인바운드](/configuration/inbound/snell/) 및 [Snell 아웃바운드](/configuration/outbound/snell/)를 참조하십시오.

#### 1.13.14

* 버그 수정 및 개선

#### 1.14.0-alpha.33

* 탈옥한 iOS용 릴리스 추가 **1**
* 버그 수정 및 개선

**1**:

iOS용 [sing-box for Apple](/clients/apple/) 클라이언트의 탈옥 기기용 빌드를 새로 제공합니다. 루트리스 탈옥을 적용한 iOS 15.0 이상용 `.deb` 패키지(`SFI-iphoneos-arm64.deb`)로 [GitHub 릴리스](https://github.com/SagerNet/sing-box/releases)에서 배포합니다. App Store 및 TestFlight 빌드와 달리 기기에서 [Tailscale SSH 서버](/configuration/endpoint/tailscale/#ssh_server)를 실행할 수 있으며 라우팅 및 DNS 규칙에서 [프로세스 매칭](/configuration/route/rule/#process_name)(`process_name`, `process_path`, `user` 등)을 지원합니다.

#### 1.14.0-alpha.32

* API 서비스에 대시보드 지원 추가 **1**
* USB/IP 서비스 추가 **2**
* 버그 수정 및 개선

**1**:

이제 [sing-box API 서비스](/configuration/service/api/)에서 새 [`dashboard`](/configuration/service/api/#dashboard) 옵션을 설정하면 [sing-box-dashboard](/configuration/service/api/#dashboard)를 다운로드하고 업데이트하며 자체 리스너를 통해 직접 제공할 수 있습니다.

**2**:

새 [USB/IP 서버](/configuration/service/usbip-server/) 및 [USB/IP 클라이언트](/configuration/service/usbip-client/) 서비스는 [USB/IP](https://usbip.sourceforge.net/) 프로토콜로 USB 장치를 내보내고 가져옵니다. 표준 USB/IP와의 상호 운용성을 유지하면서 핫플러그를 지원하는 [sing-usbip](https://github.com/SagerNet/sing-usbip) 프로젝트를 기반으로 합니다. 구성에서 선택한 로컬 장치 내보내기(`provider: default`)는 Linux, Windows 및 macOS에서 CLI로 실행하며 권한 상승이 필요합니다. macOS에서는 추가로 CGO 빌드가 필요하며 시스템 무결성 보호를 비활성화해야 합니다. `provider: dynamic` 설정을 사용하면 macOS 및 Android용 그래픽 클라이언트 또는 [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)에서 실행 중에 API 서비스를 통해 장치를 제공합니다.

#### 1.14.0-alpha.31

* 버그 수정 및 개선

#### 1.14.0-alpha.30

* sing-box API 서비스 도입 **1**
* Apple 및 Android 클라이언트에 원격 제어 기능 도입 **2**
* sing-box 대시보드 도입 **3**
* 버그 수정 및 개선

**1**:

새 [sing-box API 서비스](/configuration/service/api/)는 실행 중인 sing-box 인스턴스를 모니터링하고 제어하는 gRPC 서버입니다. 그래픽 클라이언트가 로컬에서 사용하는 것과 동일한 인터페이스로 서비스 상태, 로그, 아웃바운드 그룹(선택 및 URL 테스트), Clash 모드, 연결 추적과 네트워크 품질 테스트, STUN 테스트, Tailscale 작업 등의 도구를 제공합니다.

**2**:

이제 Apple 플랫폼 및 Android용 그래픽 클라이언트에서 API 서비스를 실행하는 원격 sing-box 인스턴스를 제어할 수 있습니다. 설정에서 원격 서버(URL 및 비밀 키)를 관리하며 대시보드, 로그, 연결, 그룹 및 도구 페이지에서 로컬 서비스와 원격 인스턴스 간에 전환할 수 있습니다.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)는 API 서비스용 새 웹 클라이언트로 그래픽 클라이언트와 거의 동일한 사용 환경을 제공합니다. 공개 인스턴스는 <http://sing-box-dashboard.sagernet.org> (단축 주소 dash.sing-box.app)에서 이용할 수 있습니다.

#### 1.14.0-alpha.29

* 버그 수정 및 개선

#### 1.13.13

* 버그 수정 및 개선

#### 1.14.0-alpha.27

* Tailscale SSH 서버 추가 **1**
* 버그 수정 및 개선

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) 엔드포인트에 [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) 필드를 추가하여 tailnet의 22번 포트에서 Tailscale SSH 서버를 실행할 수 있습니다. Tailscale 관리 콘솔의 SSH ACL은 각 연결을 로컬 사용자에 매핑하여 액세스를 제어합니다(플랫폼에 따라 동작이 다르며 iOS 및 tvOS는 아직 지원되지 않음). 값은 `true`(`{ "enabled": true }`와 동일) 또는 [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) 및 [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding)을 추가로 설정한 객체로 지정할 수 있습니다.

#### 1.14.0-alpha.26

* Hysteria2에 gecko 난독화 추가 **1**
* 버그 수정 및 개선

**1**:

[Hysteria2 인바운드](/configuration/inbound/hysteria2/#obfstype) 및 [아웃바운드](/configuration/outbound/hysteria2/#obfstype)에 기존 `salamander` 외에 새로운 QUIC 트래픽 난독화 유형 `gecko`를 추가했습니다. Gecko에서는 [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size)(기본값 512) 및 [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)(기본값 1200) 필드를 설정할 수 있습니다.

#### 1.14.0-alpha.25

* Tailscale 엔드포인트 다이얼 필드 지원 중단 철회 및 `control_http_client` 제거 **1**
* 버그 수정 및 개선

**1**:

`1.14.0-alpha.13`에서 도입한 [Tailscale](/configuration/endpoint/tailscale/) 엔드포인트의 `control_http_client` 필드를 제거하고 [다이얼 필드](/configuration/endpoint/tailscale/#다이얼-필드)의 지원 중단을 철회했습니다.

#### 1.13.12

* naiveproxy v148.0.7778.96-1 버전으로 업데이트
* 버그 수정 및 개선

#### 1.14.0-alpha.22

* Hysteria Realm 서비스 및 Hysteria2 NAT 통과 지원 추가 **1**
* 버그 수정 및 개선

**1**:

새 [Hysteria Realm 서비스](/configuration/service/hysteria-realm/)는 Hysteria2의 NAT 통과를 위한 랑데부 서비스입니다. NAT 뒤에 있는 Hysteria2 서버는 새 인바운드 필드 [`realm`](/configuration/inbound/hysteria2/#realm)을 통해 Realm에 등록하며 클라이언트는 새 아웃바운드 필드 [`realm`](/configuration/outbound/hysteria2/#realm)을 사용하여 Realm을 통해 해당 서버에 연결합니다.

#### 1.14.0-alpha.21

* TUN DNS 모드 사용자 지정 지원 및 기본적으로 인터페이스의 DNS 요청 가로채기 **1**
* mDNS DNS 서버 추가 **2**
* DNS 규칙에 `preferred_by` 항목 추가 **3**
* 로컬 DNS 서버에 이웃 정보 기반 호스트 이름 확인 기능 추가 **4**
* NaiveProxy 148.0.7778.96-1 버전으로 업데이트
* TLS 스푸핑 방식 추가 및 라우팅 규칙 동작 지원 **5**
* 버그 수정 및 개선

**1**:

TUN 인바운드에 [`dns_mode`](/configuration/inbound/tun/#dns_mode) 및 [`dns_address`](/configuration/inbound/tun/#dns_address)를 추가했습니다. 이제 기본 모드인 `hijack`에서는 플랫폼 고유 방식으로 인터페이스 DNS를 설정하고 플랫폼 수준에서 DNS 요청을 가로챕니다. DNS 설정에는 Linux에서 `systemd-resolved`를, Windows 및 Apple 플랫폼에서 인터페이스별 DNS를 사용합니다. Linux에서는 `iproute2` 규칙을 사용하며 `auto_redirect`가 활성화된 경우 nftables DNAT를 사용합니다. Windows에서는 `strict_route`가 활성화된 경우 WFP 필터를 사용합니다.

**2**:

새 [mDNS DNS 서버](/configuration/dns/server/mdns/)는 로컬 네트워크에서 멀티캐스트로 쿼리를 보냅니다. 기본 [로컬 DNS 서버](/configuration/dns/server/local/)도 `*.local.` 및 IPv4/IPv6 링크 로컬 역방향 조회 영역을 확인합니다.

**3**:

새 [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS 규칙 항목은 목록의 DNS 서버들이 우선 처리하는 도메인 이름을 매칭합니다. 지원하는 서버 유형은 `hosts`, `local`, `mdns`, `tailscale` 및 `resolved`입니다. [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) 및 [Resolved](/configuration/dns/server/resolved/)의 예제 페이지를 업데이트하여 기존의 `evaluate` + `ip_accept_any` + `respond` 조합 대신 이 규칙 항목을 사용하도록 했습니다.

**4**:

로컬 DNS 서버에 [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain)을 추가했습니다. `.`으로 시작하는 접미사 목록(예를 들어 `[".", ".lan"]`)을 지정하면 해당 접미사 아래의 단일 레이블 호스트에 대한 A/AAAA 쿼리에 업스트림 대신 [이웃 리졸버](/configuration/shared/neighbor/)의 정보로 응답합니다.

**5**:

`wrong-ack`, `wrong-md5` 및 `wrong-timestamp` [스푸핑 방식](/configuration/shared/tls/#spoof_method)을 추가했습니다. 라우팅 규칙 동작에 [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) 및 [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method)를 추가하여 아웃바운드 TLS 설정 없이도 규칙별로 TLS 스푸핑을 적용할 수 있습니다.

#### 1.14.0-alpha.20

* 버그 수정 및 개선

#### 1.14.0-alpha.19

* 서식 지정 시 주석 보존
* SSH 아웃바운드에 암호, MAC 및 키 교환 알고리즘 옵션 추가 **1**
* DNS 쿼리 시간 초과 옵션 추가 **2**
* 버그 수정 및 개선

**1**:

[SSH](/configuration/outbound/ssh/#cipher) 문서를 참조하십시오.

**2**:

[`dns.timeout`](/configuration/dns/#timeout) 옵션을 추가했습니다. [DNS 규칙 동작](/configuration/dns/rule_action/#timeout) 및 [`resolve` 라우팅 규칙 동작](/configuration/route/rule_action/#timeout)에서 쿼리별로 이 설정을 재정의할 수 있습니다. [`domain_resolver`](/configuration/shared/dial/#domain_resolver)에도 `timeout` 필드를 추가했습니다.

#### 1.14.0-alpha.18

* Windows TLS 엔진 추가 **1**
* 버그 수정 및 개선

**1**:

아웃바운드 TLS [`engine`](/configuration/shared/tls/#engine)을 새 값 `windows`로 설정하면 SSPI를 통해 Schannel이 TLS 핸드셰이크를 처리합니다. Windows 빌드 17763 이상(Windows 10 버전 1809, Windows Server 2019 이상)에서만 사용할 수 있으며 TLS 1.3 협상은 Windows 11 또는 Windows Server 2022 이상에서만 가능합니다.

#### 1.13.11

* 1.13.9에서 발생한 프로세스 검색 실패 문제 수정
* 버그 수정 및 개선

#### 1.14.0-alpha.16

* IP 주소 인증서용 ACME 프로필 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[ACME 인증서 공급자](/configuration/shared/certificate-provider/acme/#profile)를 참조하십시오.

#### 1.13.10

* 1.13.9에서 발생한 프로세스 검색 실패 문제 수정

#### 1.14.0-alpha.15

* Tailscale DNS에 검색 도메인 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[Tailscale DNS 서버](/configuration/dns/server/tailscale/#accept_search_domain)를 참조하십시오.

#### 1.13.9

* 버그 수정 및 개선

#### 1.14.0-alpha.13

* HTTP 클라이언트 통합 **1**
* Apple HTTP 및 TLS 엔진 추가 **2**
* HTTP/2 및 QUIC 매개변수 통일 **3**
* TLS 스푸핑 추가 **4**
* 버그 수정 및 개선

**1**:

새 최상위 [`http_clients`](/configuration/shared/http-client/) 옵션으로 재사용 가능한 HTTP 클라이언트(엔진, 버전, 다이얼러, TLS, HTTP/2 및 QUIC 매개변수)를 정의합니다. 외부로 HTTP 요청을 보내는 구성 요소인 원격 규칙 세트, ACME 및 Cloudflare Origin CA 인증서 공급자, DERP의 `verify_client_url` 및 Tailscale의 `control_http_client`에서는 이제 각 구성 요소에 직접 지정하던 다이얼 및 TLS 필드 대신 인라인 HTTP 클라이언트 객체나 `http_clients` 항목의 태그를 사용할 수 있습니다.

[`route.default_http_client`](/configuration/route/#default_http_client)로 원격 규칙 세트의 기본 HTTP 클라이언트를 선택합니다. 비워 두면 `http_clients`의 첫 번째 항목을 사용합니다. 기존 폴백 동작(`http_clients`가 완전히 비어 있으면 기본 아웃바운드 사용)은 지원이 중단되었으며 레거시 원격 규칙 세트 옵션 `download_detour` 및 Tailscale 엔드포인트의 레거시 다이얼러 필드와 함께 sing-box 1.16.0에서 제거될 예정입니다.

**2**:

Apple 플랫폼에서는 두 곳에서 새 `apple` 엔진을 각각 독립적으로 사용할 수 있습니다.

* [HTTP 클라이언트의 `engine`](/configuration/shared/http-client/#engine)은 `NSURLSession`을 통해 HTTP 요청을 처리합니다.
* 아웃바운드 TLS [`engine`](/configuration/shared/tls/#engine)은 TCP로 직접 연결하는 TLS 클라이언트의 핸드셰이크를 `Network.framework`를 통해 처리합니다.

두 엔진의 플랫폼별 제한 사항은 각 필드의 설명을 참조하십시오.

**3**:

이제 QUIC 기반 아웃바운드([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/))와 HTTP/2 또는 HTTP/3을 사용하는 HTTP 클라이언트가 [HTTP/2](/configuration/shared/http2/) 및 [QUIC](/configuration/shared/quic/) 매개변수(`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`)를 공유합니다.

이에 따라 Hysteria v1의 조정 필드 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` 및 `disable_mtu_discovery`의 지원이 중단되며 sing-box 1.16.0에서 제거될 예정입니다.

**4**:

아웃바운드 TLS에 [`spoof`](/configuration/shared/tls/#spoof) 및 [`spoof_method`](/configuration/shared/tls/#spoof_method) 필드를 추가했습니다. 활성화하면 실제 핸드셰이크 전에 허용 목록의 SNI를 담은 위조 ClientHello를 보내 SNI를 필터링하는 중간 장비를 속입니다. Linux 및 macOS에서는 `CAP_NET_RAW`와 `CAP_NET_ADMIN` 또는 루트 권한이 필요하고 Windows에서는 관리자 권한이 필요합니다(ARM64는 지원하지 않음). IP 주소를 직접 지정한 서버 이름은 거부됩니다.

#### 1.14.0-alpha.12

* FakeIP DNS 서버에서 주소 유형을 설정하지 않은 경우 SUCCESS를 반환하도록 수정
* 버그 수정 및 개선

#### 1.13.8

* naiveproxy v147.0.7727.49-1 버전으로 업데이트
* FakeIP DNS 서버에서 주소 유형을 설정하지 않은 경우 SUCCESS를 반환하도록 수정
* 버그 수정 및 개선

#### 1.14.0-alpha.11

* 낙관적 DNS 캐시 추가 **1**
* NaiveProxy 147.0.7727.49 버전으로 업데이트
* 버그 수정 및 개선

**1**:

낙관적 DNS 캐시는 만료된 캐시 응답을 즉시 반환하고 백그라운드에서 갱신하여 반복 쿼리에서 특히 오래 걸리는 응답의 지연 시간을 줄입니다. DNS 옵션의 [`optimistic`](/configuration/dns/#optimistic)으로 활성화하며 새 캐시 파일 옵션 [`store_dns`](/configuration/experimental/cache-file/#store_dns)를 사용하면 재시작 후에도 캐시를 유지할 수 있습니다. DNS 규칙 동작과 `resolve` 라우팅 규칙 동작에서 쿼리별로 [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) 필드를 설정할 수도 있습니다.

이에 따라 `independent_cache` DNS 옵션과 `store_rdrc` 캐시 파일 옵션(`store_dns`로 대체)의 지원이 중단되며 두 옵션 모두 sing-box 1.16.0에서 제거될 예정입니다. [마이그레이션](/migration/#독립-dns-캐시-마이그레이션)을 참조하십시오.

#### 1.14.0-alpha.10

* `evaluate` DNS 규칙 동작 및 응답 매칭 필드 추가 **1**
* 내부 DNS 조회에도 `ip_version` 및 `query_type` 적용 **2**
* 라우팅 규칙, DNS 규칙 및 헤드리스 규칙에 `package_name_regex` 항목 추가 **3**
* cloudflared 인바운드 추가 **4**
* 버그 수정 및 개선

**1**:

응답 매칭 필드([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), [`response_extra`](/configuration/dns/rule/#response_extra))는 평가된 DNS 응답을 매칭합니다. 새 [`match_response`](/configuration/dns/rule/#match_response) 필드로 활성화하며 앞선 [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS 규칙 동작으로 값을 채웁니다. [`respond`](/configuration/dns/rule_action/#respond) 동작으로 평가된 응답을 직접 반환할 수도 있습니다.

이에 따라 DNS 규칙의 레거시 주소 필터 필드(`match_response` 없이 사용하는 `ip_cidr`, `ip_is_private`), 레거시 `strategy` DNS 규칙 동작 옵션 및 레거시 `rule_set_ip_cidr_accept_empty` DNS 규칙 항목의 지원이 중단됩니다. 세 가지 모두 sing-box 1.16.0에서 제거될 예정입니다. [마이그레이션](/migration/#주소-필터-필드를-응답-매칭으로-마이그레이션)을 참조하십시오.

**2**:

이제 DNS 규칙의 `ip_version` 및 `query_type` 필드와 참조된 규칙 세트의 `query_type` 필드가 모든 DNS 규칙 평가에 적용됩니다. 특정 DNS 서버를 지정하지 않는 내부 도메인 확인(예를 들어 `server`를 설정하지 않은 `resolve` 라우팅 규칙 동작)도 포함됩니다. 이 필드와 **1**에서 지원 중단된 레거시 DNS 필드를 같은 DNS 구성에서 함께 사용할 수 없습니다. 이러한 구성은 시작 시 거부됩니다. [마이그레이션](/migration/#dns-규칙의-ip_version-및-query_type-동작-변경)을 참조하십시오.

**3**:

[라우팅 규칙](/configuration/route/rule/#package_name_regex), [DNS 규칙](/configuration/dns/rule/#package_name_regex) 및 [헤드리스 규칙](/configuration/rule-set/headless-rule/#package_name_regex)을 참조하십시오.

**4**:

[Cloudflared](/configuration/inbound/cloudflared/)를 참조하십시오.

#### 1.13.7

* 버그 수정 및 개선

#### 1.13.6

* 버그 수정 및 개선

#### 1.14.0-alpha.8

* Hysteria2에 BBR 프로필 및 포트 전환 간격 무작위화 추가 **1**
* 버그 수정 및 개선

**1**:

[Hysteria2 인바운드](/configuration/inbound/hysteria2/#bbr_profile) 및 [Hysteria2 아웃바운드](/configuration/outbound/hysteria2/#bbr_profile)를 참조하십시오.

#### 1.13.5

* 버그 수정 및 개선

#### 1.14.0-alpha.7

* 버그 수정 및 개선

#### 1.13.4

* 버그 수정 및 개선

#### 1.14.0-alpha.4

* 인증서 공급자 체계를 사용하도록 ACME 지원 방식 변경 **1**
* Cloudflare Origin CA 인증서 공급자 추가 **2**
* Tailscale 인증서 공급자 추가 **3**
* 버그 수정 및 개선

**1**:

[인증서 공급자](/configuration/shared/certificate-provider/) 및 [마이그레이션](/migration/#인라인-acme를-인증서-공급자로-마이그레이션)을 참조하십시오.

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca)를 참조하십시오.

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) 문서를 참조하십시오.

#### 1.13.3

* 릴리스에 OpenWrt 및 Alpine용 APK 패키지 추가 **1**
* macOS 10.13 High Sierra로 백포트 **2**
* OCM 서비스의 Responses API에 WebSocket 지원 추가 **3**
* 버그 수정 및 개선

**1**:

Alpine APK는 `openwrt` 접두사를 사용하는 OpenWrt APK와 구분하기 위해 파일 이름에 `linux`를 사용합니다.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

이제 레거시 macOS 바이너리(`-legacy-macos-10.13` 접미사)는 macOS 10.13 High Sierra를 지원합니다. [SagerNet/go](https://github.com/SagerNet/go)의 패치를 적용한 Go 1.25로 빌드했습니다.

**3**:

[OCM](/configuration/service/ocm)을 참조하십시오.

#### 1.12.24

* 버그 수정 및 개선

#### 1.14.0-alpha.2

* 릴리스에 OpenWrt 및 Alpine용 APK 패키지 추가 **1**
* macOS 10.13 High Sierra로 백포트 **2**
* OCM 서비스의 Responses API에 WebSocket 지원 추가 **3**
* 버그 수정 및 개선

**1**:

Alpine APK는 `openwrt` 접두사를 사용하는 OpenWrt APK와 구분하기 위해 파일 이름에 `linux`를 사용합니다.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

이제 레거시 macOS 바이너리(`-legacy-macos-10.13` 접미사)는 macOS 10.13 High Sierra를 지원합니다. [SagerNet/go](https://github.com/SagerNet/go)의 패치를 적용한 Go 1.25로 빌드했습니다.

**3**:

[OCM](/configuration/service/ocm)을 참조하십시오.

#### 1.14.0-alpha.1

* `source_mac_address` 및 `source_hostname` 규칙 항목 추가 **1**
* TUN에 `include_mac_address` 및 `exclude_mac_address` 옵션 추가 **2**
* NaiveProxy 145.0.7632.159 버전으로 업데이트 **3**
* 버그 수정 및 개선

**1**:

이웃 확인을 통해 MAC 주소와 호스트 이름으로 LAN 장치를 매칭하는 규칙 항목을 추가했습니다. Linux, macOS 및 Android와 macOS용 그래픽 클라이언트에서 지원합니다.

[라우팅 규칙](/configuration/route/rule/#source_mac_address), [DNS 규칙](/configuration/dns/rule/#source_mac_address) 및 [이웃 확인](/configuration/shared/neighbor/)을 참조하십시오.

**2**:

MAC 주소로 TUN 라우팅 대상 장치를 제한하거나 제외할 수 있습니다. Linux에서 `auto_route` 및 `auto_redirect`를 모두 활성화한 경우에만 지원합니다.

[TUN](/configuration/inbound/tun/#include_mac_address)을 참조하십시오.

**3**:

이번 업데이트는 Project S가 유지 관리하는 Chromium 코드베이스 업데이트이며 NaiveProxy의 공식 업데이트는 아닙니다.

#### 1.13.2

* 버그 수정 및 개선

#### 1.13.1

* 버그 수정 및 개선

#### 1.12.14

* 버그 수정 사항 백포트

#### 1.13.0

1.12 이후 주요 변경 사항

* NaiveProxy 아웃바운드 추가 **1**
* `auto_redirect`에 사전 매칭 지원 추가 **2**
* `auto_redirect` 개선 **3**
* Chrome Root Store 인증서 옵션 추가 **4**
* ACME DNS-01 챌린지 공급자에 새 옵션 추가 **5**
* Linux 및 Windows에 Wi-Fi 상태 지원 추가 **6**
* TLS 옵션에 선호 곡선, 공개 키 SHA256 고정, mTLS 및 ECH `query_server_name` 추가 **7**
* kTLS 지원 추가 **8**
* ICMP 에코(ping) 프록시 지원 추가 **9**
* `interface_address`, `network_interface_address` 및 `default_interface_address` 규칙 항목 추가 **10**
* 라우팅 규칙에 `preferred_by` 항목 추가 **11**
* `local` DNS 서버 개선 **12**
* 리슨 및 다이얼 필드에 `disable_tcp_keep_alive`, `tcp_keep_alive` 및 `tcp_keep_alive_interval` 옵션 추가 **13**
* 다이얼 필드에 `bind_address_no_port` 옵션 추가 **14**
* Tailscale 엔드포인트에 시스템 인터페이스, 릴레이 서버 및 태그 광고 옵션 추가 **15**
* Claude Code Multiplexer 서비스 추가 **16**
* OpenAI Codex Multiplexer 서비스 추가 **17**
* Apple 및 Android 클라이언트의 GUI 리팩터링
* Apple 및 Android 클라이언트에 [QRS](https://github.com/qifi-dev/qrs)를 통한 구성 공유 지원 추가
* Android에서 Xposed를 통한 VPN 감지 방지 기능 추가
* go1.23 지원 종료 **18**
* Android 5.0 지원 종료 **19**
* uTLS v1.8.2 버전으로 업데이트 **20**
* quic-go v0.59.0 버전으로 업데이트
* gVisor v20250811 버전으로 업데이트
* Tailscale v1.92.4 버전으로 업데이트

**1**:

이제 NaiveProxy 아웃바운드는 QUIC, ECH, UDP over TCP를 지원하며 QUIC 혼잡 제어 방식을 설정할 수 있습니다.

Apple 플랫폼, Android, Windows 및 일부 Linux 아키텍처에서만 사용할 수 있습니다. 각 Windows 릴리스에는 `libcronet.dll`이 포함됩니다. 이 파일을 `sing-box.exe`와 같은 디렉터리 또는 `PATH`에 나열된 디렉터리 중 하나에 두십시오.

[NaiveProxy 아웃바운드](/configuration/outbound/naive/)를 참조하십시오.

**2**:

이제 `auto_redirect`를 사용하면 라우팅 규칙에 따라 특정 연결이 sing-box를 우회하도록 할 수 있습니다.

이 기능을 지원하기 위해 새 규칙 동작 `bypass`를 도입했습니다. 사전 매칭 단계에서 규칙에 매칭되면 sing-box를 우회하여 직접 연결합니다.

이 기능은 Linux에서 `auto_redirect`를 활성화해야 사용할 수 있습니다.

[사전 매칭](/configuration/shared/pre-match/) 및 [규칙 동작](/configuration/route/rule_action/#bypass)을 참조하십시오.

**3**:

호환성 문제를 해결하기 위해 이제 `auto_redirect`는 기본적으로 MPTCP 연결을 거부합니다. 새 `exclude_mptcp` 옵션으로 MPTCP 연결이 sing-box를 우회하도록 변경할 수 있습니다.

시스템 기본 규칙(32766: main, 32767: default) 다음에 검사하는 폴백 iproute2 규칙을 추가했습니다. 시스템 테이블에서 경로를 찾지 못하면 트래픽이 sing-box 테이블로 라우팅됩니다. `auto_redirect_iproute2_fallback_rule_index` 옵션으로 규칙 인덱스를 지정할 수 있습니다(기본값 32768).

[TUN](/configuration/inbound/tun/#exclude_mptcp)을 참조하십시오.

**4**:

인증서 저장소 옵션으로 기존 `mozilla` 외에 `chrome`을 추가했습니다. 두 저장소 모두 중국에 기반을 둔 인증 기관의 인증서를 제외합니다.

[인증서](/configuration/certificate/#store)를 참조하십시오.

**5**:

[DNS-01 챌린지](/configuration/shared/dns01_challenge/)를 참조하십시오.

**6**:

이제 sing-box는 Linux 및 Windows에서 Wi-Fi 상태를 모니터링하여 `wifi_ssid` 및 `wifi_bssid` 기반 라우팅 규칙을 적용할 수 있습니다.

[Wi-Fi 상태](/configuration/shared/wifi-state/)를 참조하십시오.

**7**:

[TLS](/configuration/shared/tls/)를 참조하십시오.

**8**:

TLS 인바운드에 `kernel_tx` 및 `kernel_rx` 옵션을 추가했습니다. Linux 5.1 이상에서 TLS 1.3을 사용하면 `splice(2)`를 통해 커널 수준의 TLS 오프로딩을 활성화할 수 있습니다.

[TLS](/configuration/shared/tls/)를 참조하십시오.

**9**:

이제 sing-box가 ICMP 에코(ping) 요청을 프록시할 수 있습니다. 라우팅 규칙에 새 네트워크 유형 `icmp`를 추가했습니다. TUN, WireGuard 및 Tailscale 인바운드에서 Direct, WireGuard 및 Tailscale 아웃바운드로의 프록시를 지원합니다. `reject` 동작으로도 ICMP 에코 요청에 응답할 수 있습니다.

**10**:

인터페이스 IP 주소를 기준으로 매칭하는 새 규칙 항목을 라우팅 규칙, DNS 규칙 및 규칙 세트에서 사용할 수 있습니다.

**11**:

아웃바운드가 선호하는 경로를 매칭합니다. Tailscale의 경우 MagicDNS 도메인과 피어에 허용된 IP를, WireGuard의 경우 피어에 허용된 IP를 매칭합니다.

**12**:

이제 `local` DNS 서버는 플랫폼 고유의 이름 확인 방식(Apple 플랫폼에서는 `getaddrinfo`/libresolv, Linux에서는 systemd-resolved D-Bus)을 사용합니다. 새 `prefer_go` 옵션으로 이 동작을 비활성화할 수 있습니다.

[로컬 DNS](/configuration/dns/server/local/)를 참조하십시오.

**13**:

TCP 연결 유지의 초기 대기 시간 기본값을 10분에서 5분으로 변경했습니다.

[다이얼 필드](/configuration/shared/dial/#tcp_keep_alive)를 참조하십시오.

**14**:

출발지 주소에 명시적으로 바인딩할 때 Linux 소켓 옵션 `IP_BIND_ADDRESS_NO_PORT`를 지원합니다.

여러 연결에서 동일한 출발지 포트를 재사용할 수 있어 동시 연결이 많은 프록시 환경의 확장성이 향상됩니다.

[다이얼 필드](/configuration/shared/dial/#bind_address_no_port)를 참조하십시오.

**15**:

이제 Tailscale 엔드포인트가 시스템 TUN 인터페이스를 생성하여 트래픽을 직접 처리할 수 있습니다. 수신 릴레이 연결에 `relay_server_port` 및 `relay_server_static_endpoints` 옵션을, ACL 태그 광고에 `advertise_tags` 옵션을 추가했습니다.

[Tailscale 엔드포인트](/configuration/endpoint/tailscale/)를 참조하십시오.

**16**:

CCM(Claude Code Multiplexer) 서비스를 사용하면 사용자 지정 토큰으로 로컬 Claude Code 구독에 원격으로 액세스할 수 있으므로 원격 클라이언트에서 OAuth 인증을 할 필요가 없습니다.

[CCM](/configuration/service/ccm)을 참조하십시오.

**17**:

[OCM](/configuration/service/ocm)을 참조하십시오.

**18**:

유지 관리상의 어려움으로 인해 sing-box 1.13.0 컴파일에 Go 1.24 이상이 필요합니다.

**19**:

유지 관리상의 어려움으로 인해 sing-box 1.13.0이 Android 5.0을 지원하는 마지막 버전이 되며 별도의 레거시 빌드(`-legacy-android-5` 접미사)로만 지원합니다.

Termux에 Android 7.0 이상이 필요하므로 독립 실행형 바이너리의 최소 Android 버전을 Android 6.0으로 높였습니다.

**20**:

이번 업데이트에서는 Chrome 120 이상 지문에 패딩 확장이 누락된 문제를 수정했습니다.

또한 문서에 uTLS 지문 식별 취약점에 대한 경고를 추가했습니다. uTLS는 근본적인 아키텍처 제약으로 인해 검열 우회용으로 권장하지 않습니다. TLS 지문 식별을 방지하려면 NaiveProxy를 사용하십시오.

#### 1.12.23

* 버그 수정 및 개선

#### 1.13.0-rc.5

* NaiveProxy 아웃바운드에 `mipsle`, `mips64le`, `riscv64` 및 `loong64` 지원 추가

#### 1.12.22

* 버그 수정 및 개선

#### 1.13.0-rc.3

* 버그 수정 및 개선

#### 1.12.21

* 버그 수정 및 개선

#### 1.13.0-rc.2

* 버그 수정 및 개선

#### 1.12.20

* 버그 수정 및 개선

#### 1.13.0-rc.1

* 버그 수정 및 개선

#### 1.12.19

* 버그 수정 및 개선

#### 1.13.0-beta.8

* `auto_redirect`에 폴백 라우팅 규칙 추가 **1**
* 버그 수정 및 개선

**1**:

시스템 기본 규칙(32766: main, 32767: default) 다음에 검사하는 폴백 iproute2 규칙을 추가했습니다. 시스템 테이블에서 경로를 찾지 못하면 트래픽이 sing-box 테이블로 라우팅됩니다.

`auto_redirect_iproute2_fallback_rule_index` 옵션으로 규칙 인덱스를 지정할 수 있습니다(기본값 32768).

#### 1.12.18

* `auto_redirect`에 폴백 라우팅 규칙 추가 **1**
* 버그 수정 및 개선

**1**:

시스템 기본 규칙(32766: main, 32767: default) 다음에 검사하는 폴백 iproute2 규칙을 추가했습니다. 시스템 테이블에서 경로를 찾지 못하면 트래픽이 sing-box 테이블로 라우팅됩니다.

`auto_redirect_iproute2_fallback_rule_index` 옵션으로 규칙 인덱스를 지정할 수 있습니다(기본값 32768).

#### 1.13.0-beta.6

* uTLS v1.8.2 버전으로 업데이트 **1**
* 버그 수정 및 개선

**1**:

이번 업데이트에서는 Chrome 120 이상 지문에 패딩 확장이 누락된 문제를 수정했습니다.

또한 문서에 uTLS 지문 식별 취약점에 대한 경고를 추가했습니다. uTLS는 근본적인 아키텍처 제약으로 인해 검열 우회용으로 권장하지 않습니다. TLS 지문 식별을 방지하려면 NaiveProxy를 사용하십시오.

#### 1.12.17

* uTLS v1.8.2 버전으로 업데이트 **1**
* 버그 수정 및 개선

**1**:

이번 업데이트에서는 Chrome 120 이상 지문에 패딩 확장이 누락된 문제를 수정했습니다.

또한 문서에 uTLS 지문 식별 취약점에 대한 경고를 추가했습니다. uTLS는 근본적인 아키텍처 제약으로 인해 검열 우회용으로 권장하지 않습니다. TLS 지문 식별을 방지하려면 NaiveProxy를 사용하십시오.

#### 1.13.0-beta.5

* 버그 수정 및 개선

#### 1.12.16

* 버그 수정 및 개선

#### 1.13.0-beta.4

* Apple 및 Android 클라이언트에 [QRS](https://github.com/qifi-dev/qrs)를 통한 구성 공유 지원 추가
* Android에서 Xposed를 통한 VPN 감지 방지 기능 추가
* quic-go v0.59.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.13.0-beta.2

* 다이얼 필드에 `bind_address_no_port` 옵션 추가 **1**
* 버그 수정 및 개선

**1**:

출발지 주소에 명시적으로 바인딩할 때 Linux 소켓 옵션 `IP_BIND_ADDRESS_NO_PORT`를 지원합니다.

여러 연결에서 동일한 출발지 포트를 재사용할 수 있어 동시 연결이 많은 프록시 환경의 확장성이 향상됩니다.

[다이얼 필드](/configuration/shared/dial/#bind_address_no_port)를 참조하십시오.

#### 1.13.0-beta.1

* Tailscale 엔드포인트에 시스템 인터페이스 지원 추가 **1**
* 버그 수정 및 개선

**1**:

이제 Tailscale 엔드포인트가 시스템 TUN 인터페이스를 생성하여 트래픽을 직접 처리할 수 있습니다.

[Tailscale 엔드포인트](/configuration/endpoint/tailscale/#system_interface)를 참조하십시오.

#### 1.12.15

* 버그 수정 및 개선

#### 1.13.0-alpha.36

* quic-go를 v0.57.1 버전으로 다운그레이드
* 버그 수정 및 개선

#### 1.13.0-alpha.35

* `auto_redirect`에 사전 매칭 지원 추가 **1**
* 버그 수정 및 개선

**1**:

이제 `auto_redirect`를 사용하면 라우팅 규칙에 따라 특정 연결이 sing-box를 우회하도록 할 수 있습니다.

이 기능을 지원하기 위해 새 규칙 동작 `bypass`를 도입했습니다. 사전 매칭 단계에서 규칙에 매칭되면 sing-box를 우회하여 직접 연결합니다.

이 기능은 Linux에서 `auto_redirect`를 활성화해야 사용할 수 있습니다.

[사전 매칭](/configuration/shared/pre-match/) 및 [규칙 동작](/configuration/route/rule_action/#bypass)을 참조하십시오.

#### 1.13.0-alpha.34

* Chrome Root Store 인증서 옵션 추가 **1**
* ACME DNS-01 챌린지 공급자에 새 옵션 추가 **2**
* Linux 및 Windows에 Wi-Fi 상태 지원 추가 **3**
* naiveproxy 143.0.7499.109 버전으로 업데이트
* quic-go v0.58.0 버전으로 업데이트
* tailscale v1.92.4 버전으로 업데이트
* go1.23 지원 종료 **4**
* Android 5.0 지원 종료 **5**

**1**:

인증서 저장소 옵션으로 기존 `mozilla` 외에 `chrome`을 추가했습니다. 두 저장소 모두 중국에 기반을 둔 인증 기관의 인증서를 제외합니다.

[인증서](/configuration/certificate/#store)를 참조하십시오.

**2**:

[DNS-01 챌린지](/configuration/shared/dns01_challenge/)를 참조하십시오.

**3**:

이제 sing-box는 Linux 및 Windows에서 Wi-Fi 상태를 모니터링하여 `wifi_ssid` 및 `wifi_bssid` 기반 라우팅 규칙을 적용할 수 있습니다.

[Wi-Fi 상태](/configuration/shared/wifi-state/)를 참조하십시오.

**4**:

유지 관리상의 어려움으로 인해 sing-box 1.13.0 컴파일에 Go 1.24 이상이 필요합니다.

**5**:

유지 관리상의 어려움으로 인해 sing-box 1.13.0이 Android 5.0을 지원하는 마지막 버전이 되며 별도의 레거시 빌드(`-legacy-android-5` 접미사)로만 지원합니다.

Termux에 Android 7.0 이상이 필요하므로 독립 실행형 바이너리의 최소 Android 버전을 Android 6.0으로 높였습니다.

#### 1.12.14

* 버그 수정 및 개선

#### 1.13.0-alpha.33

* 버그 수정 및 개선

#### 1.13.0-alpha.32

* NaiveProxy 아웃바운드에서 `certificate_public_key_sha256` 옵션 제거 **1**
* 버그 수정 및 개선

**1**:

자체 서명 인증서는 트래픽 동작을 크게 바꾸므로 트래픽 분석에 대응하려는 NaiveProxy의 설계 목적에 어긋납니다. 이 점과 유지 관리 비용을 고려하면 자체 서명 인증서를 간편하게 사용하도록 설계한 `certificate_public_key_sha256` 옵션을 계속 지원할 이유가 없습니다.

#### 1.13.0-alpha.31

* NaiveProxy 아웃바운드에 QUIC 지원 추가 **1**
* NaiveProxy에 QUIC 혼잡 제어 옵션 추가 **2**
* 버그 수정 및 개선

**1**:

이제 NaiveProxy 아웃바운드는 QUIC을 지원합니다.

[NaiveProxy 아웃바운드](/configuration/outbound/naive/#quic)를 참조하십시오.

**2**:

이제 NaiveProxy 인바운드 및 아웃바운드에서 BBR, BBRv2 등을 포함한 QUIC 혼잡 제어 알고리즘을 설정할 수 있습니다.

[NaiveProxy 인바운드](/configuration/inbound/naive/#quic_congestion_control) 및 [NaiveProxy 아웃바운드](/configuration/outbound/naive/#quic_congestion_control)를 참조하십시오.

#### 1.13.0-alpha.30

* NaiveProxy 아웃바운드에 ECH 지원 추가 **1**
* `tls.ech.query_server_name` 옵션 추가 **2**
* Windows에서 NaiveProxy 아웃바운드 문제 수정 **3**
* OpenAI Codex Multiplexer 서비스 추가 **4**
* 버그 수정 및 개선

**1**:

[NaiveProxy 아웃바운드](/configuration/outbound/naive/#tls)를 참조하십시오.

**2**:

[TLS](/configuration/shared/tls/#query_server_name)를 참조하십시오.

**3**:

이제 각 Windows 릴리스에는 `libcronet.dll`이 포함됩니다. 이 파일을 `sing-box.exe`와 같은 디렉터리 또는 `PATH`에 나열된 디렉터리 중 하나에 두십시오.

**4**:

[OCM](/configuration/service/ocm)을 참조하십시오.

#### 1.13.0-alpha.29

* NaiveProxy 아웃바운드에 UDP over TCP 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[NaiveProxy 아웃바운드](/configuration/outbound/naive/#udp_over_tcp)를 참조하십시오.

#### 1.13.0-alpha.28

* NaiveProxy 아웃바운드 추가 **1**
* 다이얼 필드에 `disable_tcp_keep_alive`, `tcp_keep_alive` 및 `tcp_keep_alive_interval` 옵션 추가 **2**
* TCP 연결 유지의 초기 대기 시간 기본값을 10분에서 5분으로 변경
* quic-go v0.57.1 버전으로 업데이트
* 버그 수정 및 개선

**1**:

Apple 플랫폼, Android, Windows 및 일부 Linux 아키텍처에서만 사용할 수 있습니다.

[NaiveProxy 아웃바운드](/configuration/outbound/naive/)를 참조하십시오.

**2**:

[다이얼 필드](/configuration/shared/dial/#tcp_keep_alive)를 참조하십시오.

* __안타깝게도 기술 외적인 이유로 현재 macOS 클라이언트의 독립 실행형 버전에 대한 공증을 받을 수 없습니다. 시스템 확장 프로그램이 작동하려면 서명이 필요하므로 이 버전의 배포를 일시 중단했습니다.__

__App Store 배포 문제를 해결하고 새로운 독립 실행형 데스크톱 클라이언트를 출시할 계획입니다. 그때까지는 Apple Developer Program에 가입하여 소스 코드에서 직접 컴파일하는 경우를 제외하면 TestFlight에서만 클라이언트를 이용할 수 있습니다.__

#### 1.12.13

* Naive 인바운드 문제 수정
* 버그 수정 및 개선

__안타깝게도 기술 외적인 이유로 현재 macOS 클라이언트의 독립 실행형 버전에 대한 공증을 받을 수 없습니다. 시스템 확장 프로그램이 작동하려면 서명이 필요하므로 이 버전의 배포를 일시 중단했습니다.__

__App Store 배포 문제를 해결하고 새로운 독립 실행형 데스크톱 클라이언트를 출시할 계획입니다. 그때까지는 Apple Developer Program에 가입하여 소스 코드에서 직접 컴파일하는 경우를 제외하면 TestFlight에서만 클라이언트를 이용할 수 있습니다.__

#### 1.12.12

* 버그 수정 및 개선

#### 1.13.0-alpha.26

* quic-go v0.55.0 버전으로 업데이트
* Hysteria2 메모리 누수 수정
* 버그 수정 및 개선

#### 1.12.11

* 버그 수정 및 개선

#### 1.13.0-alpha.24

* Claude Code Multiplexer 서비스 추가 **1**
* 버그 수정 및 개선

**1**:

CCM(Claude Code Multiplexer) 서비스를 사용하면 사용자 지정 토큰으로 로컬 Claude Code 구독에 원격으로 액세스할 수 있으므로 원격 클라이언트에서 OAuth 인증을 할 필요가 없습니다.

[CCM](/configuration/service/ccm)을 참조하십시오.

#### 1.13.0-alpha.23

* MPTCP 호환성 문제 수정 **1**
* 버그 수정 및 개선

**1**:

호환성 문제를 해결하기 위해 이제 `auto_redirect`는 기본적으로 MPTCP 연결을 거부합니다. 새 `exclude_mptcp` 옵션으로 MPTCP 연결이 sing-box를 우회하도록 변경할 수 있습니다.

[TUN](/configuration/inbound/tun/#exclude_mptcp)을 참조하십시오.

#### 1.13.0-alpha.22

* uTLS v1.8.1 버전으로 업데이트 **1**
* 버그 수정 및 개선

**1**:

이번 업데이트에서는 모방한 Chrome 지문이 감지될 수 있는 심각한 문제를 수정했습니다. 자세한 내용은 <https://github.com/refraction-networking/utls/pull/375> 링크를 참조하십시오.

#### 1.12.10

* uTLS v1.8.1 버전으로 업데이트 **1**
* 버그 수정 및 개선

**1**:

이번 업데이트에서는 모방한 Chrome 지문이 감지될 수 있는 심각한 문제를 수정했습니다. 자세한 내용은 <https://github.com/refraction-networking/utls/pull/375> 링크를 참조하십시오.

#### 1.13.0-alpha.21

* 클라이언트 옵션에서 mTLS 지원이 누락된 문제 수정 **1**
* 버그 수정 및 개선

[TLS](/configuration/shared/tls/)를 참조하십시오.

#### 1.12.9

* 버그 수정 및 개선

#### 1.13.0-alpha.16

* TLS 옵션에 선호 곡선, 공개 키 SHA256 고정 및 mTLS 추가 **1**
* 버그 수정 및 개선

[TLS](/configuration/shared/tls/)를 참조하십시오.

#### 1.13.0-alpha.15

* quic-go v0.54.0 버전으로 업데이트
* gVisor v20250811 버전으로 업데이트
* Tailscale v1.86.5 버전으로 업데이트
* 버그 수정 및 개선

#### 1.12.8

* 버그 수정 및 개선

#### 1.13.0-alpha.11

* 버그 수정 및 개선

#### 1.12.5

* 버그 수정 및 개선

#### 1.13.0-alpha.10

* kTLS 지원 개선 **1**
* 버그 수정 및 개선

**1**:

이제 kTLS는 uTLS를 제외한 사용자 지정 TLS 구현과 호환됩니다.

#### 1.12.4

* 버그 수정 및 개선

#### 1.12.3

* 버그 수정 및 개선

#### 1.12.2

* 버그 수정 및 개선

#### 1.12.1

* 버그 수정 및 개선

#### 1.12.0

* DNS 서버 리팩터링 **1**
* 도메인 리졸버 옵션 추가**2**
* 라우팅 옵션 및 아웃바운드 TLS 옵션에 TLS 분할 및 TLS 레코드 분할 지원 추가 **3**
* 인증서 옵션 추가 **4**
* Tailscale 엔드포인트 및 DNS 서버 추가 **5**
* go1.22 지원 종료 **6**
* AnyTLS 프로토콜 추가 **7**
* 표준 라이브러리의 ECH 구현으로 마이그레이션 **8**
* NTP 스니퍼 추가 **9**
* ShadowTLS 인바운드에 와일드카드 SNI 지원 추가 **10**
* `auto_redirect` 개선 **11**
* 리스너 제어 옵션 추가 **12**
* DERP 서비스 추가 **13**
* Resolved 서비스 및 DNS 서버 추가 **14**
* SSM API 서비스 추가 **15**
* TUN에 루프백 주소 지원 추가 **16**
* Apple 플랫폼에서 TUN 성능 개선 **17**
* quic-go v0.52.0 버전으로 업데이트
* gVisor 20250319.0 버전으로 업데이트
* 스토어별 그래픽 클라이언트 배포 현황 안내 **18**

**1**:

성능과 확장성을 개선하기 위해 DNS 서버를 리팩터링했습니다.

[DNS 서버](/configuration/dns/server/)를 참조하십시오.

마이그레이션 방법은 [새 DNS 서버 형식으로 마이그레이션](/migration/#새-dns-서버-형식으로-마이그레이션)을 참조하십시오.

sing-box 1.14.0에서 이전 형식에 대한 호환성 지원을 제거할 예정입니다.

**2**:

레거시 `outbound` DNS 규칙은 지원이 중단되었으며 새 `domain_resolver` 옵션으로 대체할 수 있습니다.

[다이얼 필드](/configuration/shared/dial/#domain_resolver) 및 [라우팅](/configuration/route/#default_domain_resolver)을 참조하십시오.

마이그레이션 방법은 [outbound DNS 규칙 항목을 도메인 리졸버로 마이그레이션](/migration/#outbound-dns-규칙-항목을-도메인-리졸버로-마이그레이션)을 참조하십시오.

**3**:

[라우팅 동작](/configuration/route/rule_action/#tls_fragment) 및 [TLS](/configuration/shared/tls/)를 참조하십시오.

**4**:

새 인증서 옵션으로 신뢰할 수 있는 X509 CA 인증서의 기본 목록을 관리할 수 있습니다.

시스템 인증서 목록에서 Go가 Android의 신뢰할 수 있는 인증서를 올바르게 읽지 못하는 문제를 수정했습니다.

대신 Mozilla의 인증서 목록(Mozilla Included List)을 사용하거나 신뢰할 수 있는 인증서를 직접 추가할 수도 있습니다.

[인증서](/configuration/certificate/)를 참조하십시오.

**5**:

[Tailscale](/configuration/endpoint/tailscale/) 문서를 참조하십시오.

**6**:

유지 관리상의 어려움으로 인해 sing-box 1.12.0 컴파일에 Go 1.23 이상이 필요합니다.

Windows 7 사용자를 위해 레거시 바이너리는 Go 1.23과 [MetaCubeX/go](https://github.com/MetaCubeX/go)의 패치를 사용하여 계속 컴파일합니다.

**7**:

새 AnyTLS 프로토콜은 TLS 프록시 트래픽의 특징을 줄일 수 있다고 주장하며 새로운 멀티플렉싱 방식을 제공합니다.

[AnyTLS 인바운드](/configuration/inbound/anytls/) 및 [AnyTLS 아웃바운드](/configuration/outbound/anytls/)를 참조하십시오.

**8**:

[TLS](/configuration/shared/tls)를 참조하십시오.

`with_ech` 빌드 태그가 더 이상 필요하지 않아 제거했습니다.

**9**:

[프로토콜 스니핑](/configuration/route/sniff/)을 참조하십시오.

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) 문서를 참조하십시오.

**11**:

이제 `auto_redirect`를 사용하면 TUN과 Docker 브리지 네트워크 간의 호환성 문제가 해결됩니다. [TUN](/configuration/inbound/tun/#auto_redirect)을 참조하십시오.

**12**:

이제 리슨 필드에서 `bind_interface`, `routing_mark` 및 `reuse_addr`를 설정할 수 있습니다.

[리슨 필드](/configuration/shared/listen/)를 참조하십시오.

**13**:

DERP 서비스는 [derper](https://pkg.go.dev/tailscale.com/cmd/derper)와 유사한 Tailscale DERP 서버입니다.

[DERP 서비스](/configuration/service/derp/)를 참조하십시오.

**14**:

Resolved 서비스는 systemd-resolved의 D-Bus 서비스를 모방하여 다른 프로그램(예를 들어 NetworkManager)에서 DNS 설정을 받아 DNS 이름 확인 기능을 제공합니다.

[Resolved 서비스](/configuration/service/resolved/) 및 [Resolved DNS 서버](/configuration/dns/server/resolved/)를 참조하십시오.

**15**:

SSM API 서비스는 Shadowsocks 서버를 관리하는 RESTful API 서버입니다.

[SSM API 서비스](/configuration/service/ssm-api/)를 참조하십시오.

**16**:

이제 TUN에서 SideStore의 StosVPN을 구현했습니다.

[TUN](/configuration/inbound/tun/#loopback_address)을 참조하십시오.

**17**:

Apple 플랫폼에서 TUN 인바운드의 성능을 크게 개선했습니다. 특히 gVisor 스택에서 성능이 많이 향상되었습니다.

다음은 M4 MacBook Pro에서 [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go)를 사용하여 측정한 결과입니다.

| 버전 | 스택 | MTU | 업로드 | 다운로드 |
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

App Store와 Play 스토어에서 sing-box 앱을 업데이트하는 데 계속 문제가 발생하고 있습니다. 앱을 새로 작성해 다시 제출하기 전까지는 복구가 어려울 것으로 판단합니다. 따라서 이번 릴리스 이후에는 새로운 소식이 있을 때만 관련 안내를 드리겠습니다.

### 1.11.15

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.32

* Apple 플랫폼에서 TUN 성능 개선 **1**
* 버그 수정 및 개선

**1**:

Apple 플랫폼에서 TUN 인바운드의 성능을 크게 개선했습니다. 특히 gVisor 스택에서 성능이 많이 향상되었습니다.

### 1.11.14

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.24

* `tls_fragment` 및 `tls_record_fragment` 동시 활성화 허용 **1**
* TLS 클라이언트 구성에도 분할 옵션 추가 **2**
* 버그 수정 및 개선

**1**:

디버깅 전용 기능입니다. 레코드 분할가 작동하면 비활성화하는 것이 좋습니다.

[라우팅 동작](/configuration/route/rule_action/#tls_fragment)을 참조하십시오.

**2**:

[TLS](/configuration/shared/tls/)를 참조하십시오.

#### 1.12.0-beta.23

* TUN에 루프백 주소 지원 추가 **1**
* ssm-api에 캐시 지원 추가 **2**
* 버그 수정 및 개선

**1**:

이제 TUN에서 SideStore의 StosVPN을 구현했습니다.

[TUN](/configuration/inbound/tun/#loopback_address)을 참조하십시오.

**2**:

[SSM API 서비스](/configuration/service/ssm-api/#cache_path)를 참조하십시오.

#### 1.12.0-beta.21

* DERP 서비스에서 `home` 옵션이 누락된 문제 수정 **1**
* 버그 수정 및 개선

**1**:

이제 derper의 `-home` 플래그와 마찬가지로 DERP 홈페이지에 표시할 내용을 선택할 수 있습니다.

[DERP](/configuration/service/derp/#home)를 참조하십시오.

### 1.11.13

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.17

* quic-go v0.52.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.12.0-beta.15

* DERP 서비스 추가 **1**
* Resolved 서비스 및 DNS 서버 추가 **2**
* SSM API 서비스 추가 **3**
* 버그 수정 및 개선

**1**:

DERP 서비스는 [derper](https://pkg.go.dev/tailscale.com/cmd/derper)와 유사한 Tailscale DERP 서버입니다.

[DERP 서비스](/configuration/service/derp/)를 참조하십시오.

**2**:

Resolved 서비스는 systemd-resolved의 D-Bus 서비스를 모방하여 다른 프로그램(예를 들어 NetworkManager)에서 DNS 설정을 받아 DNS 이름 확인 기능을 제공합니다.

[Resolved 서비스](/configuration/service/resolved/) 및 [Resolved DNS 서버](/configuration/dns/server/resolved/)를 참조하십시오.

**3**:

SSM API 서비스는 Shadowsocks 서버를 관리하는 RESTful API 서버입니다.

[SSM API 서비스](/configuration/service/ssm-api/)를 참조하십시오.

### 1.11.11

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.13

* TLS 레코드 분할 라우팅 옵션 추가 **1**
* Tailscale에 누락된 `accept_routes` 옵션 추가 **2**
* 버그 수정 및 개선

**1**:

[라우팅 동작](/configuration/route/rule_action/#tls_record_fragment)을 참조하십시오.

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) 문서를 참조하십시오.

#### 1.12.0-beta.10

* 리스너 제어 옵션 추가 **1**
* 버그 수정 및 개선

**1**:

이제 리슨 필드에서 `bind_interface`, `routing_mark` 및 `reuse_addr`를 설정할 수 있습니다.

[리슨 필드](/configuration/shared/listen/)를 참조하십시오.

### 1.11.10

* `block` 아웃바운드 지원 중단 철회 **1**
* 버그 수정 및 개선

**1**:

선택기에서 `block` 아웃바운드를 대체할 방법이 아직 없어 대안이 마련될 때까지 `block` 아웃바운드의 지원 중단을 잠정 철회하기로 했습니다.

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.9

* quic-go v0.51.0 버전으로 업데이트
* 버그 수정 및 개선

### 1.11.9

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.5

* 버그 수정 및 개선

### 1.11.8

* `auto_redirect` 개선 **1**
* 버그 수정 및 개선

**1**:

이제 `auto_redirect`를 사용하면 TUN과 Docker 브리지 네트워크 간의 호환성 문제가 해결됩니다. [TUN](/configuration/inbound/tun/#auto_redirect)을 참조하십시오.

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.3

* 버그 수정 및 개선

### 1.11.7

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-beta.1

* 버그 수정 및 개선

**1**:

이제 `auto_redirect`를 사용하면 TUN과 Docker 브리지 네트워크 간의 호환성 문제가 해결됩니다. [TUN](/configuration/inbound/tun/#auto_redirect)을 참조하십시오.

### 1.11.6

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-alpha.19

* gVisor 20250319.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.12.0-alpha.18

* ShadowTLS 인바운드에 와일드카드 SNI 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) 문서를 참조하십시오.

#### 1.12.0-alpha.17

* NTP 스니퍼 추가 **1**
* 버그 수정 및 개선

**1**:

[프로토콜 스니핑](/configuration/route/sniff/)을 참조하십시오.

#### 1.12.0-alpha.16

* `domain_resolver` 동작 변경 **1**
* 버그 수정 및 개선

**1**:

이제 DNS 서버를 하나만 구성한 경우 `route.default_domain_resolver` 또는 `outbound.domain_resolver` 설정을 생략할 수 있습니다.

[다이얼 필드](/configuration/shared/dial/#domain_resolver)를 참조하십시오.

### 1.11.5

* 버그 수정 및 개선

_심사 담당자가 규정 위반으로 잘못 판단하여 일시적으로 App Store에서 sing-box 앱을 업데이트할 수 없습니다(TestFlight 사용자에게는 영향이 없습니다)._

#### 1.12.0-alpha.13

* `predefined` DNS 서버를 DNS 규칙 동작으로 이동 **1**
* 버그 수정 및 개선

**1**:

[DNS 규칙 동작](/configuration/dns/rule_action/#predefined)을 참조하십시오.

### 1.11.4

* 버그 수정 및 개선

#### 1.12.0-alpha.11

* 버그 수정 및 개선

#### 1.12.0-alpha.10

* AnyTLS 프로토콜 추가 **1**
* `resolve` 라우팅 동작 개선 **2**
* 표준 라이브러리의 ECH 구현으로 마이그레이션 **3**
* 버그 수정 및 개선

**1**:

새 AnyTLS 프로토콜은 TLS 프록시 트래픽의 특징을 줄일 수 있다고 주장하며 새로운 멀티플렉싱 방식을 제공합니다.

[AnyTLS 인바운드](/configuration/inbound/anytls/) 및 [AnyTLS 아웃바운드](/configuration/outbound/anytls/)를 참조하십시오.

**2**:

이제 `resolve` 라우팅 동작에서도 DNS 라우팅 동작과 마찬가지로 `disable_cache` 등의 옵션을 사용할 수 있습니다. [라우팅 동작](/configuration/route/rule_action)을 참조하십시오.

**3**:

[TLS](/configuration/shared/tls)를 참조하십시오.

`with_ech` 빌드 태그가 더 이상 필요하지 않아 제거했습니다.

#### 1.12.0-alpha.7

* Tailscale DNS 서버 추가 **1**
* 버그 수정 및 개선

**1**:

[Tailscale](/configuration/dns/server/tailscale/) 문서를 참조하십시오.

#### 1.12.0-alpha.6

* Tailscale 엔드포인트 추가 **1**
* go1.22 지원 종료 **2**
* 버그 수정 및 개선

**1**:

[Tailscale](/configuration/endpoint/tailscale/) 문서를 참조하십시오.

**2**:

유지 관리상의 어려움으로 인해 sing-box 1.12.0 컴파일에 Go 1.23 이상이 필요합니다.

Windows 7 사용자를 위해 레거시 바이너리는 Go 1.23과 [MetaCubeX/go](https://github.com/MetaCubeX/go)의 패치를 사용하여 계속 컴파일합니다.

### 1.11.3

* 버그 수정 및 개선

_지속적 통합 과정의 버그로 잘못된 바이너리가 배포되어 이 버전으로 1.11.2 릴리스를 대체합니다._

#### 1.12.0-alpha.5

* 버그 수정 및 개선

### 1.11.1

* 버그 수정 및 개선

#### 1.12.0-alpha.2

* quic-go v0.49.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.12.0-alpha.1

* DNS 서버 리팩터링 **1**
* 도메인 리졸버 옵션 추가**2**
* TLS 분할 라우팅 옵션 추가 **3**
* 인증서 옵션 추가 **4**

**1**:

성능과 확장성을 개선하기 위해 DNS 서버를 리팩터링했습니다.

[DNS 서버](/configuration/dns/server/)를 참조하십시오.

마이그레이션 방법은 [새 DNS 서버 형식으로 마이그레이션](/migration/#새-dns-서버-형식으로-마이그레이션)을 참조하십시오.

sing-box 1.14.0에서 이전 형식에 대한 호환성 지원을 제거할 예정입니다.

**2**:

레거시 `outbound` DNS 규칙은 지원이 중단되었으며 새 `domain_resolver` 옵션으로 대체할 수 있습니다.

[다이얼 필드](/configuration/shared/dial/#domain_resolver) 및 [라우팅](/configuration/route/#default_domain_resolver)을 참조하십시오.

마이그레이션 방법은 [outbound DNS 규칙 항목을 도메인 리졸버로 마이그레이션](/migration/#outbound-dns-규칙-항목을-도메인-리졸버로-마이그레이션)을 참조하십시오.

**3**:

새 TLS 분할 라우팅 옵션으로 TLS 핸드셰이크를 분할하여 방화벽을 우회할 수 있습니다.

이 기능은 **평문 패킷 매칭**을 기반으로 하는 단순한 방화벽을 우회하기 위한 것으로 실제 검열 우회에 사용해서는 안 됩니다.

성능을 고려해 설계한 기능이 아니므로 모든 연결에 적용하지 말고 차단된 것으로 확인된 서버 이름에만 적용하십시오.

[라우팅 동작](/configuration/route/rule_action/#tls_fragment)을 참조하십시오.

**4**:

새 인증서 옵션으로 신뢰할 수 있는 X509 CA 인증서의 기본 목록을 관리할 수 있습니다.

시스템 인증서 목록에서 Go가 Android의 신뢰할 수 있는 인증서를 올바르게 읽지 못하는 문제를 수정했습니다.

대신 Mozilla의 인증서 목록(Mozilla Included List)을 사용하거나 신뢰할 수 있는 인증서를 직접 추가할 수도 있습니다.

[인증서](/configuration/certificate/)를 참조하십시오.

### 1.11.0

1.10 이후 주요 변경 사항

* 규칙 동작 도입 **1**
* TUN 호환성 개선 **3**
* 라우팅 옵션을 라우팅 동작에 통합 **4**
* `network_type`, `network_is_expensive` 및 `network_is_constrainted` 규칙 항목 추가 **5**
* 여러 네트워크를 통한 연결 기능 추가 **6**
* DNS에 `cache_capacity` 옵션 추가 **7**
* 라우팅에 `override_address` 및 `override_port` 옵션 추가 **8**
* WireGuard 아웃바운드를 엔드포인트로 업그레이드 **9**
* WireGuard에 UDP GSO 지원 추가
* GSO 자동 조정 지원 **10**
* UDP 시간 초과 라우팅 옵션 추가 **11**
* Hysteria2에 위장 옵션 추가 **12**
* `rule-set merge` 명령 추가
* Hysteria2에 포트 호핑 지원 추가 **13**
* Hysteria2 `ignore_client_bandwidth` 동작 변경 **14**

**1**:

새 규칙 동작은 레거시 인바운드 필드와 특수 아웃바운드 필드를 대체하며 사전 매칭에도 사용할 수 있습니다. **2**

[규칙](/configuration/route/rule/), [규칙 동작](/configuration/route/rule_action/), [DNS 규칙](/configuration/dns/rule/) 및 [DNS 규칙 동작](/configuration/dns/rule_action/)을 참조하십시오.

마이그레이션 방법은 [레거시 특수 아웃바운드를 규칙 액션으로 마이그레이션](/migration/#레거시-특수-아웃바운드를-규칙-액션으로-마이그레이션), [레거시 인바운드 필드를 규칙 액션으로 마이그레이션](/migration/#레거시-인바운드-필드를-규칙-액션으로-마이그레이션) 및 [레거시 DNS 라우팅 옵션을 규칙 액션으로 마이그레이션](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)을 참조하십시오.

**2**:

Surge의 사전 매칭과 유사합니다.

구체적으로 새 규칙 동작을 사용하면 연결이 설정되기 전에 TCP 연결은 TCP RST로, UDP 패킷은 ICMP 포트 도달 불가 메시지로 거부할 수 있어 TUN 호환성이 향상됩니다.

[규칙 동작](/configuration/route/rule_action/)을 참조하십시오.

**3**:

`gvisor` TUN 스택이 활성화되어 있으면 요청이 라우팅 규칙을 통과하더라도 아웃바운드 연결 설정이 실패한 경우 인바운드 연결을 맺을 필요 없이 TCP RST로 응답합니다.

**4**:

DNS 라우팅 동작의 라우팅 옵션은 더 이상 지원 중단 대상으로 간주하지 않습니다. [DNS 라우팅 동작](/configuration/dns/rule_action/)을 참조하십시오.

이제 라우팅 동작에서도 `udp_disable_domain_unmapping` 및 `udp_connect`를 설정할 수 있습니다. [라우팅 동작](/configuration/route/rule_action/)을 참조하십시오.

**5**:

그래픽 클라이언트에서 새 라우팅 규칙 항목을 사용하면 네트워크 유형(Wi-Fi, 셀룰러 등), 고비용 네트워크 여부 및 저데이터 모드 활성화 여부를 기준으로 매칭할 수 있습니다.

[라우팅 규칙](/configuration/route/rule/), [DNS 라우팅 규칙](/configuration/dns/rule/) 및 [헤드리스 규칙](/configuration/rule-set/headless-rule/)을 참조하십시오.

**6**:

Surge의 전략과 유사합니다.

새 옵션을 사용하면 여러 네트워크 인터페이스를 통해 연결하거나 특정 유형의 인터페이스를 우선 또는 단독으로 사용할 수 있으며, 다른 인터페이스로 전환하기까지의 대기 시간도 설정할 수 있습니다.

[다이얼 필드](/configuration/shared/dial/#network_strategy), [규칙 동작](/configuration/route/rule_action/#network_strategy) 및 [라우팅](/configuration/route/#default_network_strategy)을 참조하십시오.

**7**:

[DNS](/configuration/dns/#cache_capacity)를 참조하십시오.

**8**:

[규칙 동작](/configuration/route/rule_action/#override_address) 및 [대상 재정의 필드를 라우트 옵션으로 마이그레이션](/migration/#대상-재정의-필드를-라우트-옵션으로-마이그레이션)을 참조하십시오.

**9**:

새 WireGuard 엔드포인트는 인바운드와 아웃바운드의 기능을 통합합니다. 기존 아웃바운드는 sing-box 1.13.0에서 제거될 예정입니다.

[엔드포인트](/configuration/endpoint/), [WireGuard 엔드포인트](/configuration/endpoint/wireguard/) 및 [WireGuard 아웃바운드 필드를 라우팅 옵션으로 마이그레이션](/migration/#wireguard-아웃바운드를-엔드포인트로-마이그레이션)을 참조하십시오.

**10**:

WireGuard 아웃바운드와 엔드포인트에서는 GSO를 사용할 수 있으면 자동으로 활성화합니다. [WireGuard 아웃바운드](/configuration/outbound/wireguard/#gso)를 참조하십시오.

TUN에서 GSO를 제거했습니다. [지원 중단 기능 목록](/deprecated/#tun의-gso-옵션)을 참조하십시오.

**11**:

[규칙 동작](/configuration/route/rule_action/#udp_timeout)을 참조하십시오.

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) 문서를 참조하십시오.

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) 문서를 참조하십시오.

**14**:

`up_mbps` 및 `down_mbps`를 설정하면 `ignore_client_bandwidth`는 반대로 클라이언트가 BBR 혼잡 제어를 사용하지 못하게 합니다.

### 1.10.7

* 버그 수정 및 개선

#### 1.11.0-beta.20

* Hysteria2 `ignore_client_bandwidth` 동작 변경 **1**
* 버그 수정 및 개선

**1**:

`up_mbps` 및 `down_mbps`를 설정하면 `ignore_client_bandwidth`는 반대로 클라이언트가 BBR 혼잡 제어를 사용하지 못하게 합니다.

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) 문서를 참조하십시오.

#### 1.11.0-beta.17

* Hysteria2에 포트 호핑 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) 문서를 참조하십시오.

#### 1.11.0-beta.14

* 라우팅에 경로 주소 세트 및 제외 주소 세트 추가 허용 **1**
* 버그 수정 및 개선

**1**:

`auto_redirect`가 비활성화된 경우 `route[_exclude]_address_set` 항목을 TUN 경로에 직접 추가합니다(`route[_exclude]_address`와 동일).

Android VpnService에서 많은 경로를 처리할 수 없어(DeadSystemException) **Android 그래픽 클라이언트에서는 작동하지 않습니다**. 그 외의 모든 명령줄 클라이언트와 Apple 플랫폼에서는 정상 작동합니다.

[route_address_set](/configuration/inbound/tun/#route_address_set) 및 [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) 항목을 참조하십시오.

#### 1.11.0-beta.12

* `rule-set merge` 명령 추가
* 버그 수정 및 개선

#### 1.11.0-beta.3

* Hysteria2에 위장 옵션 추가 **1**
* 버그 수정 및 개선

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) 문서를 참조하십시오.

#### 1.11.0-alpha.25

* quic-go v0.48.2 버전으로 업데이트
* 버그 수정 및 개선

#### 1.11.0-alpha.22

* UDP 시간 초과 라우팅 옵션 추가 **1**
* 버그 수정 및 개선

**1**:

[규칙 동작](/configuration/route/rule_action/#udp_timeout)을 참조하십시오.

#### 1.11.0-alpha.20

* WireGuard에 UDP GSO 지원 추가
* GSO 자동 조정 지원 **1**

**1**:

WireGuard 아웃바운드와 엔드포인트에서는 GSO를 사용할 수 있으면 자동으로 활성화합니다. [WireGuard 아웃바운드](/configuration/outbound/wireguard/#gso)를 참조하십시오.

TUN에서 GSO를 제거했습니다. [지원 중단 기능 목록](/deprecated/#tun의-gso-옵션)을 참조하십시오.

#### 1.11.0-alpha.19

* WireGuard 아웃바운드를 엔드포인트로 업그레이드 **1**
* 버그 수정 및 개선

**1**:

새 WireGuard 엔드포인트는 인바운드와 아웃바운드의 기능을 통합합니다. 기존 아웃바운드는 sing-box 1.13.0에서 제거될 예정입니다.

[엔드포인트](/configuration/endpoint/), [WireGuard 엔드포인트](/configuration/endpoint/wireguard/) 및 [WireGuard 아웃바운드 필드를 라우팅 옵션으로 마이그레이션](/migration/#wireguard-아웃바운드를-엔드포인트로-마이그레이션)을 참조하십시오.

### 1.10.2

* 지원 중단 경고 추가
* HTTP 및 mixed 인바운드에서 WebSocket 연결 프록시 문제 수정
* 버그 수정 및 개선

#### 1.11.0-alpha.18

* 버그 수정 및 개선

#### 1.11.0-alpha.16

* DNS에 `cache_capacity` 옵션 추가 **1**
* 라우팅에 `override_address` 및 `override_port` 옵션 추가 **2**
* 버그 수정 및 개선

**1**:

[DNS](/configuration/dns/#cache_capacity)를 참조하십시오.

**2**:

[규칙 동작](/configuration/route/rule_action/#override_address) 및 [대상 재정의 필드를 라우트 옵션으로 마이그레이션](/migration/#대상-재정의-필드를-라우트-옵션으로-마이그레이션)을 참조하십시오.

#### 1.11.0-alpha.15

* 여러 네트워크를 통한 연결 기능 개선 **1**
* 버그 수정 및 개선

**1**:

새 옵션으로 네트워크 전략을 유연하게 구성할 수 있습니다.

[다이얼 필드](/configuration/shared/dial/#network_strategy), [규칙 동작](/configuration/route/rule_action/#network_strategy) 및 [라우팅](/configuration/route/#default_network_strategy)을 참조하십시오.

#### 1.11.0-alpha.14

* 여러 네트워크를 통한 연결 기능 추가 **1**
* 버그 수정 및 개선

**1**:

Surge의 전략과 유사합니다.

새 옵션을 사용하면 여러 네트워크 인터페이스를 통해 연결하거나 특정 유형의 인터페이스를 우선 또는 단독으로 사용할 수 있으며, 다른 인터페이스로 전환하기까지의 대기 시간도 설정할 수 있습니다.

[다이얼 필드](/configuration/shared/dial/#network_strategy), [규칙 동작](/configuration/route/rule_action/#network_strategy) 및 [라우팅](/configuration/route/#default_network_strategy)을 참조하십시오.

#### 1.11.0-alpha.13

* 버그 수정 및 개선

#### 1.11.0-alpha.12

* 라우팅 옵션을 라우팅 동작에 통합 **1**
* `network_type`, `network_is_expensive` 및 `network_is_constrainted` 규칙 항목 추가 **2**
* 버그 수정 및 개선

**1**:

DNS 라우팅 동작의 라우팅 옵션은 더 이상 지원 중단 대상으로 간주하지 않습니다. [DNS 라우팅 동작](/configuration/dns/rule_action/)을 참조하십시오.

이제 라우팅 동작에서도 `udp_disable_domain_unmapping` 및 `udp_connect`를 설정할 수 있습니다. [라우팅 동작](/configuration/route/rule_action/)을 참조하십시오.

**2**:

그래픽 클라이언트에서 새 라우팅 규칙 항목을 사용하면 네트워크 유형(Wi-Fi, 셀룰러 등), 고비용 네트워크 여부 및 저데이터 모드 활성화 여부를 기준으로 매칭할 수 있습니다.

[라우팅 규칙](/configuration/route/rule/), [DNS 라우팅 규칙](/configuration/dns/rule/) 및 [헤드리스 규칙](/configuration/rule-set/headless-rule/)을 참조하십시오.

#### 1.11.0-alpha.9

* TUN 호환성 개선 **1**
* 버그 수정 및 개선

**1**:

`gvisor` TUN 스택이 활성화되어 있으면 요청이 라우팅 규칙을 통과하더라도 아웃바운드 연결 설정이 실패한 경우 인바운드 연결을 맺을 필요 없이 TCP RST로 응답합니다.

#### 1.11.0-alpha.7

* 규칙 동작 도입 **1**

**1**:

새 규칙 동작은 레거시 인바운드 필드와 특수 아웃바운드 필드를 대체하며 사전 매칭에도 사용할 수 있습니다. **2**

[규칙](/configuration/route/rule/), [규칙 동작](/configuration/route/rule_action/), [DNS 규칙](/configuration/dns/rule/) 및 [DNS 규칙 동작](/configuration/dns/rule_action/)을 참조하십시오.

마이그레이션 방법은 [레거시 특수 아웃바운드를 규칙 액션으로 마이그레이션](/migration/#레거시-특수-아웃바운드를-규칙-액션으로-마이그레이션), [레거시 인바운드 필드를 규칙 액션으로 마이그레이션](/migration/#레거시-인바운드-필드를-규칙-액션으로-마이그레이션) 및 [레거시 DNS 라우팅 옵션을 규칙 액션으로 마이그레이션](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)을 참조하십시오.

**2**:

Surge의 사전 매칭과 유사합니다.

구체적으로 새 규칙 동작을 사용하면 연결이 설정되기 전에 TCP 연결은 TCP RST로, UDP 패킷은 ICMP 포트 도달 불가 메시지로 거부할 수 있어 TUN 호환성이 향상됩니다.

[규칙 동작](/configuration/route/rule_action/)을 참조하십시오.

#### 1.11.0-alpha.6

* quic-go v0.48.1 버전으로 업데이트
* TUN 게이트웨이 설정 오류 수정
* 버그 수정 및 개선

#### 1.11.0-alpha.2

* 지원 중단된 기능 사용 시 경고 추가
* 버그 수정 및 개선

#### 1.11.0-alpha.1

* quic-go v0.48.0 버전으로 업데이트
* 버그 수정 및 개선

### 1.10.1

* 버그 수정 및 개선

### 1.10.0

1.9 이후 주요 변경 사항

* 자동 리디렉션 도입 **1**
* AdGuard DNS 필터 지원 추가 **2**
* TUN 주소 필드 통합 **3**
* `auto-route` 및 `auto-redirect` 사용자 지정 옵션 추가 **4**
* go1.18 및 go1.19 지원 종료 **5**
* JSON 구성에서 후행 쉼표 지원 추가
* 스니퍼 개선 **6**
* 새 `inline` 규칙 세트 유형 추가 **7**
* Clash API에 액세스 제어 옵션 추가 **8**
* DNS 주소 필터 규칙에 `rule_set_ip_cidr_accept_empty` 항목 추가 **9**
* 로컬 규칙 세트 자동 다시 로드 지원 추가
* fsnotify 사용 방식 변경 **10**
* `rule-set match` 명령에 IP 주소 지원 추가
* `rule-set decompile` 명령 추가
* `process_path_regex` 규칙 항목 추가
* uTLS v1.6.7 버전으로 업데이트 **11**
* 규칙 세트 메모리 사용량 최적화 **12**

**1**:

새 자동 리디렉션 기능을 사용하면 TUN이 연결 리디렉션을 자동으로 구성하여 프록시 성능을 개선할 수 있습니다.

자동 리디렉션을 활성화하면 새 경로 주소 세트 옵션을 통해 지정한 규칙 세트의 대상 IP CIDR 규칙을 방화벽에 자동으로 설정할 수 있습니다.

지정한 대상 또는 지정하지 않은 대상이 sing-box 경로를 우회하므로 성능이 향상됩니다. 예를 들어 라우터에서 직접 연결 트래픽의 하드웨어 오프로딩을 유지할 수 있습니다.

[TUN](/configuration/inbound/tun)을 참조하십시오.

**2**:

이제 AdGuard Home 없이도 sing-box에서 AdGuard DNS 필터 목록을 사용할 수 있습니다.

[AdGuard DNS 필터](/configuration/rule-set/adguard/)를 참조하십시오.

**3**:

[마이그레이션](/migration/#tun-주소-필드-통합)을 참조하십시오.

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) 및 [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) 항목을 참조하십시오.

**5**:

유지 관리상의 어려움으로 인해 sing-box 1.10.0 컴파일에 Go 1.20 이상이 필요합니다.

**6**:

BitTorrent, DTLS, RDP 및 SSH 스니퍼를 추가했습니다.

이제 QUIC 스니퍼가 Chromium 요청에서 서버 이름을 올바르게 추출하며 Chromium, Safari, Firefox, quic-go(Chrome으로 위장한 uquic 포함) 등 주요 QUIC 클라이언트를 식별할 수 있습니다.

**7**:

새 기본 [규칙 세트](/configuration/rule-set/) 유형인 inline을 사용하면 규칙 세트 파일을 생성하지 않고도 헤드리스 규칙을 직접 작성할 수 있습니다.

**8**:

새 액세스 제어 옵션으로 Clash 대시보드가 로컬 네트워크의 Clash API에 액세스하도록 허용할 수 있습니다. 또한 모든 웹사이트에 액세스를 허용하는 대신 API에 액세스할 수 있는 웹사이트를 직접 제한할 수 있습니다.

[Clash API](/configuration/experimental/clash-api/)를 참조하십시오.

**9**:

[DNS 규칙](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)을 참조하십시오.

**10**:

이제 sing-box가 fsnotify를 올바르게 사용하므로 대상 파일이 삭제되거나 이름 변경 작업(예를 들어 `mv`)을 통해 다시 생성되어도 감시가 중단되지 않습니다.

이 변경 사항은 `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` 및 `rule_set.path` 등 다시 로드를 지원하는 모든 경로 옵션에 적용됩니다.

**11**:

일부 레거시 Chrome 지문을 제거했으며 해당 지문을 지정하면 chrome으로 대체됩니다. [uTLS](/configuration/shared/tls#utls)를 참조하십시오.

**12**:

[소스 형식](/configuration/rule-set/source-format/#version)을 참조하십시오.

### 1.9.7

* 버그 수정 및 개선

#### 1.10.0-beta.11

* uTLS v1.6.7 버전으로 업데이트 **1**

**1**:

일부 레거시 Chrome 지문을 제거했으며 해당 지문을 지정하면 chrome으로 대체됩니다. [uTLS](/configuration/shared/tls#utls)를 참조하십시오.

#### 1.10.0-beta.10

* `process_path_regex` 규칙 항목 추가
* 버그 수정 및 개선

_현재 macOS용 sing-box 독립 실행형 버전(1.9.5 이상, 1.10.0-beta.11 미만)은 오류 메시지 없이 시작에 실패합니다. 시작하려면 시스템 확장 프로그램에 **전체 디스크 접근 권한**을 수동으로 부여해야 합니다. Apple의 보안 정책 변경이 원인으로 보입니다. 향후 버전에서는 이에 관한 안내를 표시할 예정입니다._

### 1.9.6

* 버그 수정 및 개선

### 1.9.5

* quic-go v0.47.0 버전으로 업데이트
* 직접 연결 다이얼러가 도메인을 확인하지 못하는 문제 수정
* 빈 DNS 캐시를 가져왔을 때 오류를 반환하지 않는 문제 수정
* go1.23 빌드 문제 수정
* 스트림 스니퍼 문제 수정
* Clash API의 잘못된 리디렉션 수정
* WireGuard 이벤트 채널 누수 수정
* 캐시된 연결에서 읽기 기한 설정이 무시되는 문제 수정
* Windows에서 연결이 끊긴 인터페이스가 기본 인터페이스로 선택되는 문제 수정
* Apple 플랫폼 클라이언트의 번들 식별자 업데이트 **1**

**1**:

[마이그레이션](/migration/#apple-플랫폼-클라이언트의-bundle-identifier-업데이트)을 참조하십시오.

모든 sing-box 앱을 App Store에 다시 등록하는 작업을 계속 진행 중이며 일주일 안에 완료할 예정입니다. 현재 SFI는 App Store에서, 나머지 앱은 TestFlight에서 이용할 수 있습니다.

#### 1.10.0-beta.8

* 버그 수정 및 개선

_한 인터넷 사용자의 도움으로 sing-box 앱을 App Store에 다시 등록하는 작업을 진행 중이며 한 달 안에 완료할 예정입니다. TestFlight에서는 이미 이용할 수 있습니다._

#### 1.10.0-beta.7

* quic-go v0.47.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.10.0-beta.6

* RDP 스니퍼 추가
* 버그 수정 및 개선

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/)에 PNA 지원 추가
* 버그 수정 및 개선

#### 1.10.0-beta.3

* SSH 스니퍼 추가
* 버그 수정 및 개선

#### 1.10.0-beta.2

* go1.23 버전으로 빌드
* 버그 수정 및 개선

### 1.9.4

* quic-go v0.46.0 버전으로 업데이트
* Hysteria2 BBR 혼잡 제어 업데이트
* 도메인 전략에 따라 HTTPS의 ipv4hint/ipv6hint 필터링
* Android에서 프로세스 규칙 사용 시 비정상 종료되는 문제 수정
* 주소 필터 규칙이 IP 이외의 쿼리도 허용하는 문제 수정
* Shadowsocks AEAD 다중 사용자 인바운드의 UDP 서버 문제 수정
* V2Ray QUIC 전송의 기본 NextProtos 설정 수정
* 포트 범위 구성 옵션의 기본 종료 값 수정
* V2Ray 전송 재설정 문제 수정
* 규칙 세트에서 `domain_suffix`의 중복 키를 생성하여 패닉이 발생하는 문제 수정
* 스니핑 시 UDP 연결 누수 수정
* 버그 수정 및 개선

_Apple 개발자 계정 문제로 Apple 플랫폼에서 일시적으로 sing-box 앱을 다운로드하거나 업데이트할 수 없습니다. App Store 복귀를 도와주실 기업이나 단체는 [연락해 주십시오](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go v0.46.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.10.0-alpha.25

* AdGuard DNS 필터 지원 추가 **1**

**1**:

이제 AdGuard Home 없이도 sing-box에서 AdGuard DNS 필터 목록을 사용할 수 있습니다.

[AdGuard DNS 필터](/configuration/rule-set/adguard/)를 참조하십시오.

#### 1.10.0-alpha.23

* QUIC 스니퍼에 Chromium 지원 추가
* QUIC 스니퍼에 클라이언트 유형 감지 지원 추가 **1**
* 버그 수정 및 개선

**1**:

이제 QUIC 스니퍼가 Chromium 요청에서 서버 이름을 올바르게 추출하며 Chromium, Safari, Firefox, quic-go(Chrome으로 위장한 uquic 포함) 등 주요 QUIC 클라이언트를 식별할 수 있습니다.

[프로토콜 스니핑](/configuration/route/sniff/) 및 [라우팅 규칙](/configuration/route/rule/#client)을 참조하십시오.

#### 1.10.0-alpha.22

* 규칙 세트 메모리 사용량 최적화 **1**
* 버그 수정 및 개선

**1**:

[소스 형식](/configuration/rule-set/source-format/#version)을 참조하십시오.

#### 1.10.0-alpha.20

* DTLS 스니퍼 추가
* 버그 수정 및 개선

#### 1.10.0-alpha.19

* `rule-set decompile` 명령 추가
* `rule-set match` 명령에 IP 주소 지원 추가
* 버그 수정 및 개선

#### 1.10.0-alpha.18

* 새 `inline` 규칙 세트 유형 추가 **1**
* 로컬 규칙 세트 자동 다시 로드 지원 추가
* fsnotify 사용 방식 변경 **2**
* 버그 수정 및 개선

**1**:

새 기본 [규칙 세트](/configuration/rule-set/) 유형인 inline을 사용하면 규칙 세트 파일을 생성하지 않고도 헤드리스 규칙을 직접 작성할 수 있습니다.

**2**:

이제 sing-box가 fsnotify를 올바르게 사용하므로 대상 파일이 삭제되거나 이름 변경 작업(예를 들어 `mv`)을 통해 다시 생성되어도 감시가 중단되지 않습니다.

이 변경 사항은 `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` 및 `rule_set.path` 등 다시 로드를 지원하는 모든 경로 옵션에 적용됩니다.

#### 1.10.0-alpha.17

* 다소 혼란스러운 몇 가지 변경 **1**
* `rule_set_ipcidr_match_source` 규칙 항목 이름 변경 **2**
* DNS 주소 필터 규칙에 `rule_set_ip_cidr_accept_empty` 항목 추가 **3**
* quic-go v0.45.1 버전으로 업데이트
* 버그 수정 및 개선

**1**:

일부 기능이 제대로 작동하지 않을 수 있습니다. 이 버전에서 문제가 발생하면 적극적으로 알려 주십시오.

**2**:

라우팅 규칙 및 DNS 규칙의 `rule_set_ipcidr_match_source` 항목 이름이 `rule_set_ip_cidr_match_source`로 변경되었습니다. 이전 이름은 sing-box 1.11.0에서 제거될 예정입니다.

**3**:

[DNS 규칙](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)을 참조하십시오.

#### 1.10.0-alpha.16

* `auto-route` 및 `auto-redirect` 사용자 지정 옵션 추가 **1**
* 버그 수정 및 개선

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) 및 [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) 항목을 참조하십시오.

#### 1.10.0-alpha.13

* TUN 주소 필드 통합 **1**
* 자동 리디렉션에 경로 주소 세트 지원 추가 **2**

**1**:

[마이그레이션](/migration/#tun-주소-필드-통합)을 참조하십시오.

**2**:

새 기능을 사용하면 지정한 규칙 세트의 대상 IP CIDR 규칙을 방화벽에 자동으로 설정할 수 있습니다.

지정한 대상 또는 지정하지 않은 대상이 sing-box 경로를 우회하므로 성능이 향상됩니다. 예를 들어 라우터에서 직접 연결 트래픽의 하드웨어 오프로딩을 유지할 수 있습니다.

[route_address_set](/configuration/inbound/tun/#route_address_set) 및 [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) 항목을 참조하십시오.

#### 1.10.0-alpha.12

* 자동 리디렉션에서 nftables의 forward 체인을 올바르게 구성하지 못하는 문제 수정
* 버그 수정 및 개선

### 1.9.3

* 버그 수정 및 개선

#### 1.10.0-alpha.10

* 버그 수정 및 개선

### 1.9.2

* 버그 수정 및 개선

#### 1.10.0-alpha.8

* go1.18 및 go1.19 지원 종료 **1**
* quic-go v0.45.0 버전으로 업데이트
* Hysteria2 BBR 혼잡 제어 업데이트
* 버그 수정 및 개선

**1**:

유지 관리상의 어려움으로 인해 sing-box 1.10.0 컴파일에 Go 1.20 이상이 필요합니다.

### 1.9.1

* 버그 수정 및 개선

#### 1.10.0-alpha.7

* 버그 수정 및 개선

#### 1.10.0-alpha.5

* 자동 리디렉션 개선 **1**

**1**:

nftables 지원 및 DNS 요청 가로채기를 추가했습니다.

이제 `auto_route` 및 `auto_redirect`를 설정한 TUN 인바운드가 라우터에서 **별도 조치 없이** 정상적으로 작동합니다.

#### 1.10.0-alpha.4

* 자동 리디렉션 문제 수정 **1**
* Linux에서 자동 라우팅 개선 **2**

**1**:

이제 `auto_route` 및 `auto_redirect`를 설정한 TUN 인바운드가 라우터에서 정상적으로 작동합니다.

**2**:

이제 `auto_route` 및 `strict_route`를 설정한 TUN 인바운드가 라우터 및 서버에서 정상적으로 작동하지만 [exclude_interface](/configuration/inbound/tun/#exclude_interface) 사용 방식은 변경해야 합니다.

#### 1.10.0-alpha.2

* 자동 리디렉션을 TUN으로 이동 **1**
* 버그 수정 및 개선

**1**:

Linux 지원을 추가했습니다.

[TUN](/configuration/inbound/tun/#auto_redirect)을 참조하십시오.

#### 1.10.0-alpha.1

* JSON 구성에서 후행 쉼표 지원 추가
* Android에 간단한 자동 리디렉션 기능 추가 **1**
* BitTorrent 스니퍼 추가 **2**

**1**:

sing-box Android 클라이언트에서 redirect 인바운드를 사용할 수 있으며 su를 통해 IPv4 TCP 리디렉션을 자동으로 구성합니다.

시스템 HTTP 프록시보다 리디렉션이 전력 절약에 효과적이라고 생각하는 일부 사용자의 강박 증상을 덜어 줄지도 모릅니다.

[Redirect](/configuration/inbound/redirect/)를 참조하십시오.

**2**:

[프로토콜 스니핑](/configuration/route/sniff/)을 참조하십시오.

### 1.9.0

* 버그 수정 및 개선

1.8 이후 주요 변경 사항

* `domain_suffix` 동작 변경 **1**
* Windows에서 `process_path` 형식 변경 **2**
* DNS 규칙에 주소 필터 항목 추가 **3**
* DNS의 `client-subnet` 옵션 지원 추가 **4**
* 거부된 DNS 응답 캐시 지원 추가 **5**
* 플랫폼 HTTP 프록시에 `bypass_domain` 및 `search_domain` 옵션 추가 **6**
* DNS 규칙에서 `rule_set_ipcidr_match_source` 항목이 누락된 문제 수정 **7**
* Windows 전원 이벤트 처리
* `dns.independent_cache`가 비활성화된 경우 FakeIP DNS 전송의 캐시를 항상 비활성화
* DNS 응답 잘림 처리 개선
* Hysteria 프로토콜 업데이트
* quic-go v0.43.1 버전으로 업데이트
* gVisor 20240422.0 버전으로 업데이트
* TunnelVision 공격 완화 **8**

**1**:

[마이그레이션](/migration/#domain_suffix-동작-업데이트)을 참조하십시오.

**2**:

[마이그레이션](/migration/#windows의-process_path-형식-업데이트)을 참조하십시오.

**3**:

새 DNS 기능으로 **DNS 누출**을 이용해 중국 웹사이트를 더 정확하게 프록시 대상에서 제외할 수 있습니다. 이 방식을 사용할 때는 암호화되지 않은 로컬 DNS를 사용하지 마십시오.

[레거시 주소 필터 필드](/configuration/dns/rule#레거시-주소-필터-필드)를 참조하십시오.

[클라이언트 예제](/manual/proxy/client#중국-사용자를-위한-트래픽-우회-사용법)를 업데이트했습니다.

**4**:

[DNS](/configuration/dns), [DNS 서버](/configuration/dns/server) 및 [DNS 규칙](/configuration/dns/rule)을 참조하십시오.

이 기능으로 `alpha.1`에서 언급한 상황에서도 더 이상 DNS 요청이 누출되지 않으므로 [클라이언트 예제](/manual/proxy/client#중국-사용자를-위한-트래픽-우회-사용법)를 업데이트했습니다.

**5**:

새 기능으로 [레거시 주소 필터 필드](/configuration/dns/rule/#레거시-주소-필터-필드)의 검사 결과를 만료 시점까지 캐시할 수 있습니다.

**6**:

[TUN](/configuration/inbound/tun) 인바운드를 참조하십시오.

**7**:

[DNS 규칙](/configuration/dns/rule/)을 참조하십시오.

**8**:

[TunnelVision](/manual/misc/tunnelvision)을 참조하십시오.

#### 1.9.0-rc.22

* 버그 수정 및 개선

#### 1.9.0-rc.20

* Linux 자동 라우팅에서 `*_route_address` 우선 적용
* Darwin 자동 라우팅의 `*_route_address` 문제 수정

#### 1.8.14

* Hysteria2 패닉 수정
* 버그 수정 및 개선

#### 1.9.0-rc.18

* EDNS0 클라이언트 서브넷 옵션에 사용자 지정 접두사 지원 추가
* Hysteria2 비정상 종료 문제 수정
* `store_rdrc` 손상 문제 수정
* quic-go v0.43.1 버전으로 업데이트
* 버그 수정 및 개선

#### 1.9.0-rc.16

* TunnelVision 공격 완화 **1**
* 버그 수정 및 개선

**1**:

[TunnelVision](/manual/misc/tunnelvision)을 참조하십시오.

#### 1.9.0-rc.15

* 버그 수정 및 개선

#### 1.8.13

* FakeIP 매핑 문제 수정
* 버그 수정 및 개선

#### 1.9.0-rc.14

* 버그 수정 및 개선

#### 1.9.0-rc.13

* Hysteria 프로토콜 업데이트
* quic-go v0.43.0 버전으로 업데이트
* gVisor 20240422.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.8.12

* 공식 APT 및 DNF 저장소 제공 시작 **1**
* QUIC 기반 프로토콜의 패킷 MTU 수정
* 버그 수정 및 개선

**1**:

안정 버전과 베타 버전을 모두 제공합니다. 자세한 내용은 <https://sing-box.sagernet.org/installation/package-manager/> 페이지를 참조하십시오.

#### 1.9.0-rc.11

* 버그 수정 및 개선

#### 1.8.11

* 버그 수정 및 개선

#### 1.8.10

* 버그 수정 및 개선

#### 1.9.0-beta.17

* `quic-go` v0.42.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.9.0-beta.16

* 버그 수정 및 개선

_Apple이 일시적으로 TestFlight 배포를 차단했습니다. 베타 버전이 너무 많아서일 수 있습니다. 현재는 테스트에 참여하거나 sing-box 베타 앱을 설치 또는 업데이트할 수 없습니다. 문제가 해결될 때까지 기다려 주십시오._

#### 1.9.0-beta.14

* gVisor 20240212.0-65-g71212d503 버전으로 업데이트
* 버그 수정 및 개선

#### 1.8.9

* 버그 수정 및 개선

#### 1.8.8

* 버그 수정 및 개선

#### 1.9.0-beta.7

* 버그 수정 및 개선

#### 1.9.0-beta.6

* DNS 규칙의 주소 필터 항목 문제 수정 **1**
* DNS 아웃바운드가 잘못된 데이터로 응답하는 문제 수정
* 버그 수정 및 개선

**1**:

특정 상황에서 주소 필터 DNS 규칙이 잘못 거부되는 문제를 수정했습니다. 결과를 저장하기 위해 `store_rdrc`를 활성화했다면 캐시 파일을 비우는 것이 좋습니다.

#### 1.8.7

* 버그 수정 및 개선

#### 1.9.0-alpha.15

* 버그 수정 및 개선

#### 1.9.0-alpha.14

* DNS 응답 잘림 처리 개선
* 버그 수정 및 개선

#### 1.9.0-alpha.13

* 버그 수정 및 개선

#### 1.8.6

* 버그 수정 및 개선

#### 1.9.0-alpha.12

* Windows 전원 이벤트 처리
* `dns.independent_cache`가 비활성화된 경우 FakeIP DNS 전송의 캐시를 항상 비활성화
* 버그 수정 및 개선

#### 1.9.0-alpha.11

* DNS 규칙에서 `rule_set_ipcidr_match_source` 항목이 누락된 문제 수정 **1**
* 버그 수정 및 개선

**1**:

[DNS 규칙](/configuration/dns/rule/)을 참조하십시오.

#### 1.9.0-alpha.10

* 플랫폼 HTTP 프록시에 `bypass_domain` 및 `search_domain` 옵션 추가 **1**
* 버그 수정 및 개선

**1**:

[TUN](/configuration/inbound/tun) 인바운드를 참조하십시오.

#### 1.9.0-alpha.8

* 거부된 DNS 응답 캐시 지원 추가 **1**
* 버그 수정 및 개선

**1**:

새 기능으로 [레거시 주소 필터 필드](/configuration/dns/rule/#레거시-주소-필터-필드)의 검사 결과를 만료 시점까지 캐시할 수 있습니다.

#### 1.9.0-alpha.7

* gVisor 20240206.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.9.0-alpha.6

* 버그 수정 및 개선

#### 1.9.0-alpha.3

* `quic-go` v0.41.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.9.0-alpha.2

* DNS의 `client-subnet` 옵션 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[DNS](/configuration/dns), [DNS 서버](/configuration/dns/server) 및 [DNS 규칙](/configuration/dns/rule)을 참조하십시오.

이 기능으로 `alpha.1`에서 언급한 상황에서도 더 이상 DNS 요청이 누출되지 않으므로 [클라이언트 예제](/manual/proxy/client#중국-사용자를-위한-트래픽-우회-사용법)를 업데이트했습니다.

#### 1.9.0-alpha.1

* `domain_suffix` 동작 변경 **1**
* Windows에서 `process_path` 형식 변경 **2**
* DNS 규칙에 주소 필터 항목 추가 **3**

**1**:

[마이그레이션](/migration/#domain_suffix-동작-업데이트)을 참조하십시오.

**2**:

[마이그레이션](/migration/#windows의-process_path-형식-업데이트)을 참조하십시오.

**3**:

새 DNS 기능으로 **DNS 누출**을 이용해 중국 웹사이트를 더 정확하게 프록시 대상에서 제외할 수 있습니다. 이 방식을 사용할 때는 암호화되지 않은 로컬 DNS를 사용하지 마십시오.

[레거시 주소 필터 필드](/configuration/dns/rule#레거시-주소-필터-필드)를 참조하십시오.

[클라이언트 예제](/manual/proxy/client#중국-사용자를-위한-트래픽-우회-사용법)를 업데이트했습니다.

#### 1.8.5

* 버그 수정 및 개선

#### 1.8.4

* 버그 수정 및 개선

#### 1.8.2

* 버그 수정 및 개선

#### 1.8.1

* 버그 수정 및 개선

### 1.8.0

* 버그 수정 및 개선

1.7 이후 주요 변경 사항

* Clash API의 캐시 파일을 독립 옵션으로 마이그레이션 **1**
* [규칙 세트](/configuration/rule-set/) 도입 **2**
* `sing-box geoip`, `sing-box geosite` 및 `sing-box rule-set` 명령 추가 **3**
* 논리 규칙 중첩 허용 **4**
* `source_ip_is_private` 및 `ip_is_private` 규칙 분리 **5**
* JSON 디코딩 오류 메시지에 문맥 정보 추가 **6**
* 내부 FakeIP 쿼리 거부 **7**
* TUN 및 WireGuard 시스템 인터페이스에 GSO 지원 추가 **8**
* URLTest 아웃바운드에 `idle_timeout` 추가 **9**
* 간단한 루프백 감지 기능 추가
* 유휴 연결의 메모리 사용량 최적화
* uTLS 1.5.4 버전으로 업데이트 **10**
* 의존성 업데이트 **11**

**1**:

[캐시 파일](/configuration/experimental/cache-file/) 및 [마이그레이션](/migration/#clash-api의-캐시-파일을-독립-옵션으로-마이그레이션)을 참조하십시오.

**2**:

규칙 세트는 독립적인 규칙 모음으로, 바이너리로 컴파일하여 성능을 높일 수 있습니다. 기존 GeoIP 및 Geosite 리소스보다 다양한 유형의 규칙을 담을 수 있고 로드 속도가 빠르며 메모리를 적게 사용하고 자동 업데이트도 지원합니다.

[라우팅#rule_set](/configuration/route/#rule_set), [라우팅 규칙](/configuration/route/rule/), [DNS 규칙](/configuration/dns/rule/), [규칙 세트](/configuration/rule-set/), [소스 형식](/configuration/rule-set/source-format/) 및 [헤드리스 규칙](/configuration/rule-set/headless-rule/)을 참조하십시오.

GEO 리소스 마이그레이션 방법은 [GeoIP를 규칙 세트로 마이그레이션](/migration/#geoip를-규칙-세트로-마이그레이션) 및 [Geosite를 규칙 세트로 마이그레이션](/migration/#geosite를-규칙-세트로-마이그레이션)을 참조하십시오.

**3**:

새 명령으로 GeoIP, Geosite 및 규칙 세트 리소스를 관리하고 GEO 리소스를 규칙 세트로 마이그레이션할 수 있습니다.

**4**:

이제 라우팅 규칙, DNS 규칙 및 새 헤드리스 규칙에서 논리 규칙 안에 다른 논리 규칙을 중첩할 수 있습니다.

**5**:

GeoIP에는 `private`라는 국가가 존재한 적이 없으며 실제로는 V2Ray 내부에서 구현한 기능입니다. GeoIP의 지원이 중단됨에 따라 이 규칙을 분리했습니다. [마이그레이션](/migration/#geoip를-규칙-세트로-마이그레이션)을 참조하십시오.

**6**:

이제 JSON 구문 분석 오류에 현재 키 경로가 포함됩니다. Go 1.21 이상으로 컴파일한 경우에만 적용됩니다.

**7**:

이제 모든 내부 DNS 쿼리가 `server` 유형이 `fakeip`인 DNS 규칙을 건너뛰며 기본 DNS 서버로 `fakeip` 유형을 지정할 수 없습니다.

이 변경은 잘못된 사용 방식을 차단하기 위한 것으로 일반적으로 별도 조치가 필요하지 않습니다.

**8**:

[TUN](/configuration/inbound/tun/) 인바운드 및 [WireGuard](/configuration/outbound/wireguard/) 아웃바운드를 참조하십시오.

**9**:

URLTest가 일정 시간 동안 유휴 상태이면 예약된 지연 시간 테스트를 일시 중지합니다.

**10**:

몇 가지 새로운 [지문](/configuration/shared/tls#utls)을 추가했습니다. 또한 이번 릴리스부터 uTLS에 Go 1.20 이상이 필요합니다.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` 및 `wireguard-go`를 최신 버전으로, `quic-go`를 `0.40.1` 버전으로, `gvisor`를 `20231204.0` 버전으로 업데이트했습니다.

#### 1.8.0-rc.11

* 버그 수정 및 개선

#### 1.7.8

* 버그 수정 및 개선

#### 1.8.0-rc.10

* 버그 수정 및 개선

#### 1.7.7

* V2Ray 전송의 `path` 유효성 검사 동작 수정 **1**
* 버그 수정 및 개선

**1**:

[V2Ray 전송](/configuration/shared/v2ray-transport/)을 참조하십시오.

#### 1.8.0-rc.7

* 버그 수정 및 개선

#### 1.8.0-rc.3

* V2Ray 전송의 `path` 유효성 검사 동작 수정 **1**
* 버그 수정 및 개선

**1**:

[V2Ray 전송](/configuration/shared/v2ray-transport/)을 참조하십시오.

#### 1.7.6

* 버그 수정 및 개선

#### 1.8.0-rc.1

* 버그 수정 및 개선

#### 1.8.0-beta.9

* 간단한 루프백 감지 기능 추가
* 버그 수정 및 개선

#### 1.7.5

* 버그 수정 및 개선

#### 1.8.0-alpha.17

* TUN 및 WireGuard 시스템 인터페이스에 GSO 지원 추가 **1**
* uTLS 1.5.4 버전으로 업데이트 **2**
* 의존성 업데이트 **3**
* 버그 수정 및 개선

**1**:

[TUN](/configuration/inbound/tun/) 인바운드 및 [WireGuard](/configuration/outbound/wireguard/) 아웃바운드를 참조하십시오.

**2**:

몇 가지 새로운 [지문](/configuration/shared/tls#utls)을 추가했습니다. 또한 이번 릴리스부터 uTLS에 Go 1.20 이상이 필요합니다.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` 및 `wireguard-go`를 최신 버전으로, `gvisor`를 `20231204.0` 버전으로 업데이트했습니다.

일부 기능에 문제가 생길 수도 있습니다. 행운을 빕니다!

#### 1.7.4

* 버그 수정 및 개선

_Apple App Store 승인 대기 시간이 너무 길어 이번 버전은 승인을 기다리지 않고 릴리스합니다. 이에 따라 Apple 플랫폼 업데이트는 늦어질 예정입니다._

#### 1.8.0-alpha.16

* 버그 수정 및 개선

#### 1.8.0-alpha.15

* 다소 혼란스러운 몇 가지 변경 **1**
* 버그 수정 및 개선

**1**:

유휴 연결의 메모리 사용량을 최적화하기 위한 변경으로 다음 프로토콜에 적용될 수 있습니다.

| 프로토콜 | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP 프록시 서버 | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| 멀티플렉싱 | ✗ | ✓ |
| 일반 TLS(추가 하위 프로토콜이 없는 Trojan/VLESS) | ✓ | /                |
| 기타 프로토콜 | ✗ | ✗ |

동시에 기존 기능 전반에 문제가 생길 수도 있습니다. 이 버전에서 문제가 발생하면 적극적으로 알려 주십시오.

#### 1.8.0-alpha.13

* 버그 수정 및 개선

#### 1.8.0-alpha.10

* URLTest 아웃바운드에 `idle_timeout` 추가 **1**
* 버그 수정 및 개선

**1**:

URLTest가 일정 시간 동안 유휴 상태이면 예약된 지연 시간 테스트를 일시 중지합니다.

#### 1.7.2

* 버그 수정 및 개선

#### 1.8.0-alpha.8

* JSON 디코딩 오류 메시지에 문맥 정보 추가 **1**
* 내부 FakeIP 쿼리 거부 **2**
* 버그 수정 및 개선

**1**:

이제 JSON 구문 분석 오류에 현재 키 경로가 포함됩니다. Go 1.21 이상으로 컴파일한 경우에만 적용됩니다.

**2**:

이제 모든 내부 DNS 쿼리가 `server` 유형이 `fakeip`인 DNS 규칙을 건너뛰며 기본 DNS 서버로 `fakeip` 유형을 지정할 수 없습니다.

이 변경은 잘못된 사용 방식을 차단하기 위한 것으로 일반적으로 별도 조치가 필요하지 않습니다.

#### 1.8.0-alpha.7

* 버그 수정 및 개선

#### 1.7.1

* 버그 수정 및 개선

#### 1.8.0-alpha.6

* 규칙 세트 매칭 로직 수정 **1**
* 버그 수정 및 개선

**1**:

이제 `rule_set` 항목의 규칙은 무조건 AND 연산으로 처리되는 것이 아니라 규칙 세트를 사용하는 규칙에 논리적으로 병합되는 것으로 볼 수 있습니다.

#### 1.8.0-alpha.5

* 규칙 세트 병렬 초기화
* `source_ip_is_private` 및 `ip_is_private` 규칙 분리 **1**

**1**:

GeoIP에는 `private`라는 국가가 존재한 적이 없으며 실제로는 V2Ray 내부에서 구현한 기능입니다. GeoIP의 지원이 중단됨에 따라 이 규칙을 분리했습니다. [마이그레이션](/migration/#geoip를-규칙-세트로-마이그레이션)을 참조하십시오.

#### 1.8.0-alpha.1

* Clash API의 캐시 파일을 독립 옵션으로 마이그레이션 **1**
* [규칙 세트](/configuration/rule-set/) 도입 **2**
* `sing-box geoip`, `sing-box geosite` 및 `sing-box rule-set` 명령 추가 **3**
* 논리 규칙 중첩 허용 **4**

**1**:

[캐시 파일](/configuration/experimental/cache-file/) 및 [마이그레이션](/migration/#clash-api의-캐시-파일을-독립-옵션으로-마이그레이션)을 참조하십시오.

**2**:

규칙 세트는 독립적인 규칙 모음으로, 바이너리로 컴파일하여 성능을 높일 수 있습니다. 기존 GeoIP 및 Geosite 리소스보다 다양한 유형의 규칙을 담을 수 있고 로드 속도가 빠르며 메모리를 적게 사용하고 자동 업데이트도 지원합니다.

[라우팅#rule_set](/configuration/route/#rule_set), [라우팅 규칙](/configuration/route/rule/), [DNS 규칙](/configuration/dns/rule/), [규칙 세트](/configuration/rule-set/), [소스 형식](/configuration/rule-set/source-format/) 및 [헤드리스 규칙](/configuration/rule-set/headless-rule/)을 참조하십시오.

GEO 리소스 마이그레이션 방법은 [GeoIP를 규칙 세트로 마이그레이션](/migration/#geoip를-규칙-세트로-마이그레이션) 및 [Geosite를 규칙 세트로 마이그레이션](/migration/#geosite를-규칙-세트로-마이그레이션)을 참조하십시오.

**3**:

새 명령으로 GeoIP, Geosite 및 규칙 세트 리소스를 관리하고 GEO 리소스를 규칙 세트로 마이그레이션할 수 있습니다.

**4**:

이제 라우팅 규칙, DNS 규칙 및 새 헤드리스 규칙에서 논리 규칙 안에 다른 논리 규칙을 중첩할 수 있습니다.

### 1.7.0

* 버그 수정 및 개선

1.6 이후 주요 변경 사항

* TUN 인바운드에 [경로 제외 지원](/configuration/inbound/tun/) 추가
* [인바운드 리슨 옵션](/configuration/shared/listen/)에 `udp_disable_domain_unmapping` 추가 **1**
* [HTTPUpgrade V2Ray 전송](/configuration/shared/v2ray-transport/#httpupgrade) 지원 추가 **2**
* 멀티플렉싱 및 UoT 서버를 인바운드로 이전 **3**
* 멀티플렉싱에 TCP Brutal 지원 추가 **4**
* 라우팅 및 DNS 규칙에 `wifi_ssid` 및 `wifi_bssid` 추가 **5**
* quic-go v0.40.0 버전으로 업데이트
* gVisor 20231113.0 버전으로 업데이트

**1**:

이 옵션을 활성화하면 도메인을 대상으로 하는 UDP 프록시 요청에 응답할 때 매핑된 도메인 대신 원래 패킷 주소를 보냅니다.

이 옵션은 도메인 주소가 포함된 UDP 패킷 수신을 지원하지 않는 Surge 등의 클라이언트와 호환되도록 하기 위한 것입니다.

**2**:

V2Ray 5.10.0에서 도입되었습니다.

새 HTTPUpgrade 전송은 WebSocket보다 성능이 우수하며 CDN을 편법으로 사용하는 데 더 적합합니다.

**3**:

1.7.0부터 멀티플렉싱 지원은 기본적으로 비활성화되며 인바운드 옵션에서 명시적으로 활성화해야 합니다.

**4**

Hysteria의 Brutal 혼잡 제어 알고리즘을 TCP에 적용합니다. Linux 서버에 커널 모듈을 설치해야 합니다. 자세한 내용은 [TCP Brutal](/configuration/shared/tcp-brutal/)을 참조하십시오.

**5**:

Android 및 Apple 플랫폼의 그래픽 클라이언트에서만 지원합니다.

#### 1.7.0-rc.3

* 버그 수정 및 개선

#### 1.6.7

* macOS 독립 실행형 그래픽 클라이언트에 시스템 확장 프로그램 제거 버튼 추가
* TUIC/Hysteria2 인바운드에서 UDP 사용자 컨텍스트 누락 문제 수정
* 버그 수정 및 개선

#### 1.7.0-rc.2

* TUIC/Hysteria2 인바운드에서 UDP 사용자 컨텍스트 누락 문제 수정
* macOS 독립 실행형 그래픽 클라이언트에 시스템 확장 프로그램 제거 버튼 추가

#### 1.6.6

* 버그 수정 및 개선

#### 1.7.0-rc.1

* 버그 수정 및 개선

#### 1.7.0-beta.5

* gVisor 20231113.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.7.0-beta.4

* 라우팅 및 DNS 규칙에 `wifi_ssid` 및 `wifi_bssid` 추가 **1**
* 버그 수정 및 개선

**1**:

Android 및 Apple 플랫폼의 그래픽 클라이언트에서만 지원합니다.

#### 1.7.0-beta.3

* TTL 값이 0일 때 잘못 재설정되는 문제 수정
* 버그 수정 및 개선

#### 1.6.5

* TUIC 인바운드 인증 실패 시 비정상 종료되는 문제 수정
* 버그 수정 및 개선

#### 1.7.0-beta.2

* TUIC 인바운드 인증 실패 시 비정상 종료되는 문제 수정
* quic-go v0.40.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.6.4

* 버그 수정 및 개선

#### 1.7.0-beta.1

* 버그 수정 및 개선

#### 1.6.3

* iOS 및 Android에서 프로필 자동 업데이트 문제 수정
* 버그 수정 및 개선

#### 1.7.0-alpha.11

* iOS 및 Android에서 프로필 자동 업데이트 문제 수정
* 버그 수정 및 개선

#### 1.7.0-alpha.10

* TLS 사용 시 tcp-brutal이 작동하지 않는 문제 수정
* 일부 상황에서 Android 클라이언트가 종료되지 않는 문제 수정
* 버그 수정 및 개선

#### 1.6.2

* 버그 수정 및 개선

#### 1.6.1

* 이제 Google Play 스토어에서 [Android 클라이언트](/clients/android/)를 이용할 수 있습니다 ▶️
* 버그 수정 및 개선

#### 1.7.0-alpha.6

* 버그 수정 및 개선

#### 1.7.0-alpha.4

* 멀티플렉싱 및 UoT 서버를 인바운드로 이전 **1**
* 멀티플렉싱에 TCP Brutal 지원 추가 **2**

**1**:

1.7.0부터 멀티플렉싱 지원은 기본적으로 비활성화되며 인바운드 옵션에서 명시적으로 활성화해야 합니다.

**2**

Hysteria의 Brutal 혼잡 제어 알고리즘을 TCP에 적용합니다. Linux 서버에 커널 모듈을 설치해야 합니다. 자세한 내용은 [TCP Brutal](/configuration/shared/tcp-brutal/)을 참조하십시오.

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray 전송](/configuration/shared/v2ray-transport/#httpupgrade) 지원 추가 **1**
* 버그 수정 및 개선

**1**:

V2Ray 5.10.0에서 도입되었습니다.

새 HTTPUpgrade 전송은 WebSocket보다 성능이 우수하며 CDN을 편법으로 사용하는 데 더 적합합니다.

### 1.6.0

* 버그 수정 및 개선

1.5 이후 주요 변경 사항

* 이제 App Store에서 [Apple tvOS 클라이언트](/clients/apple/)를 이용할 수 있습니다 🍎
* TUIC 및 Hysteria2의 BBR 혼잡 제어 업데이트 **1**
* Hysteria2의 Brutal 혼잡 제어 업데이트
* Hysteria2에 `brutal_debug` 옵션 추가
* 레거시 Hysteria 프로토콜 업데이트 **2**
* TLS 자체 서명 키 쌍 생성 명령 추가
* 예고한 대로 [지원 중단 기능](/deprecated/) 제거

**1**:

기존의 Go BBR 혼잡 제어 구현은 어느 것도 코드 검토나 단위 테스트를 거치지 않았습니다. 이번 업데이트는 기존 구현의 다중 전송 결함을 해결하기 위한 것으로 새로운 문제가 발생할 수 있습니다.

**2**

원작자와 논의한 결과 기존 프로토콜(Hysteria 1)의 Brutal 혼잡 제어 및 QUIC 프로토콜 매개변수를 Hysteria 2와 일치하도록 변경했습니다.

#### 1.7.0-alpha.2

* 1.7.0-alpha.1에서 발생한 버그 수정

#### 1.7.0-alpha.1

* TUN 인바운드에 [경로 제외 지원](/configuration/inbound/tun/) 추가
* [인바운드 리슨 옵션](/configuration/shared/listen/)에 `udp_disable_domain_unmapping` 추가 **1**
* 버그 수정 및 개선

**1**:

이 옵션을 활성화하면 도메인을 대상으로 하는 UDP 프록시 요청에 응답할 때 매핑된 도메인 대신 원래 패킷 주소를 보냅니다.

이 옵션은 도메인 주소가 포함된 UDP 패킷 수신을 지원하지 않는 Surge 등의 클라이언트와 호환되도록 하기 위한 것입니다.

#### 1.5.5

* Linux에서 IPv6 `auto_route` 문제 수정 **1**
* 이전 Windows 및 macOS 시스템용 레거시 빌드 추가 **2**
* 버그 수정 및 개선

**1**:

이제 `auto_route`가 활성화되고 `strict_route`가 비활성화된 경우 외부 IPv6 주소에서 기기에 접근할 수 있습니다.

**2**:

Windows 7, 8, Server 2008, Server 2012 및 macOS 10.13 High Sierra, 10.14 Mojave에서 실행되는 마지막 Go 버전인 1.20으로 빌드했습니다.

#### 1.6.0-rc.4

* 버그 수정 및 개선

#### 1.6.0-rc.1

* 이전 Windows 및 macOS 시스템용 레거시 빌드 추가 **1**
* 버그 수정 및 개선

**1**:

Windows 7, 8, Server 2008, Server 2012 및 macOS 10.13 High Sierra, 10.14 Mojave에서 실행되는 마지막 Go 버전인 1.20으로 빌드했습니다.

#### 1.6.0-beta.4

* Linux에서 IPv6 `auto_route` 문제 수정 **1**
* 버그 수정 및 개선

**1**:

이제 `auto_route`가 활성화되고 `strict_route`가 비활성화된 경우 외부 IPv6 주소에서 기기에 접근할 수 있습니다.

#### 1.5.4

* arm32 기기에서 Clash 캐시로 인한 비정상 종료 문제 수정
* 버그 수정 및 개선

#### 1.6.0-beta.3

* 레거시 Hysteria 프로토콜 업데이트 **1**
* 버그 수정 및 개선

**1**

원작자와 논의한 결과 기존 프로토콜(Hysteria 1)의 Brutal 혼잡 제어 및 QUIC 프로토콜 매개변수를 Hysteria 2와 일치하도록 변경했습니다.

#### 1.6.0-beta.2

* TLS 자체 서명 키 쌍 생성 명령 추가
* Hysteria2의 Brutal 혼잡 제어 업데이트
* arm32 기기에서 Clash 캐시로 인한 비정상 종료 문제 수정
* golang.org/x/net v0.17.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.6.0-beta.3

* 레거시 Hysteria 프로토콜 업데이트 **1**
* 버그 수정 및 개선

**1**

원작자와 논의한 결과 기존 프로토콜(Hysteria 1)의 Brutal 혼잡 제어 및 QUIC 프로토콜 매개변수를 Hysteria 2와 일치하도록 변경했습니다.

#### 1.6.0-beta.2

* TLS 자체 서명 키 쌍 생성 명령 추가
* Hysteria2의 Brutal 혼잡 제어 업데이트
* arm32 기기에서 Clash 캐시로 인한 비정상 종료 문제 수정
* golang.org/x/net v0.17.0 버전으로 업데이트
* 버그 수정 및 개선

#### 1.5.3

* Android 14 호환성 문제 수정
* 버그 수정 및 개선

#### 1.6.0-beta.1

* 버그 수정 및 개선

#### 1.6.0-alpha.5

* Android 14 호환성 문제 수정
* TUIC 및 Hysteria2의 BBR 혼잡 제어 업데이트 **1**
* 버그 수정 및 개선

**1**:

기존의 Go BBR 혼잡 제어 구현은 어느 것도 코드 검토나 단위 테스트를 거치지 않았습니다. 이번 업데이트는 1.6.0-alpha.1에서 도입한 새 구현의 메모리 누수 문제를 수정하기 위한 것으로 새로운 문제가 발생할 수 있습니다.

#### 1.6.0-alpha.4

* Hysteria2에 `brutal_debug` 옵션 추가
* 버그 수정 및 개선

#### 1.5.2

* 이제 App Store에서 [Apple tvOS 클라이언트](/clients/apple/)를 이용할 수 있습니다 🍎
* 버그 수정 및 개선

#### 1.6.0-alpha.3

* 버그 수정 및 개선

#### 1.6.0-alpha.2

* 버그 수정 및 개선

#### 1.5.1

* 버그 수정 및 개선

#### 1.6.0-alpha.1

* TUIC 및 Hysteria2의 BBR 혼잡 제어 업데이트 **1**
* quic-go v0.39.0 버전으로 업데이트
* gVisor 20230814.0 버전으로 업데이트
* 예고한 대로 [지원 중단 기능](/deprecated/) 제거
* 버그 수정 및 개선

**1**:

기존의 Go BBR 혼잡 제어 구현은 어느 것도 코드 검토나 단위 테스트를 거치지 않았습니다. 이번 업데이트는 기존 구현의 다중 전송 결함을 해결하기 위한 것으로 새로운 문제가 발생할 수 있습니다.

### 1.5.0

* 버그 수정 및 개선

1.4 이후 주요 변경 사항

* TLS [ECH 서버](/configuration/shared/tls/) 지원 추가
* TLS ECH 클라이언트 구성 개선
* TLS ECH 키 쌍 생성기 추가 **1**
* QUIC 기반 프로토콜에 TLS ECH 지원 추가 **2**
* HTTP 인바운드의 `set_system_proxy` 옵션에 KDE 지원 추가
* Hysteria2 프로토콜 지원 추가 **3**
* `Selector` 및 `URLTest` 아웃바운드에 `interrupt_exist_connections` 옵션 추가 **4**
* ACME TLS 인증서 발급자에 DNS01 챌린지 지원 추가 **5**
* `merge` 명령 추가 **6**
* [지원 중단 기능](/deprecated/) 표시

**1**:

`sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]` 명령을 사용하십시오.

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC`, `V2ray QUIC transport` 등 모든 인바운드와 아웃바운드를 지원합니다.

**3**:

[Hysteria2 인바운드](/configuration/inbound/hysteria2/) 및 [Hysteria2 아웃바운드](/configuration/outbound/hysteria2/)를 참조하십시오.

프로토콜 설명은 [https://v2.hysteria.network](https://v2.hysteria.network) 페이지를 참조하십시오.

**4**:

선택한 아웃바운드가 변경되면 기존 연결을 중단합니다.

이 설정은 인바운드 연결에만 영향을 줍니다. 내부 연결은 항상 중단됩니다.

**5**:

`Alibaba Cloud DNS` 및 `Cloudflare`만 지원합니다. [ACME 필드](/configuration/shared/tls#acme-필드) 및 [DNS01 챌린지 필드](/configuration/shared/dns01_challenge/)를 참조하십시오.

**6**:

이 명령은 구성 파일에서 경로로 지정한 TLS 인증서나 SSH 개인 키 등의 리소스를 읽어 구성에 직접 포함하는 형태로 바꿉니다.

#### 1.5.0-rc.6

* 버그 수정 및 개선

#### 1.4.6

* 버그 수정 및 개선

#### 1.5.0-rc.5

* SOCKS5 인바운드의 부적절한 인증 취약점 수정
* 버그 수정 및 개선

**보안 권고**

이번 업데이트에서는 sing-box SOCKS 인바운드의 부적절한 인증 취약점을 수정했습니다. 공격자가 특수하게 조작한 요청으로 사용자 인증을 우회할 수 있는 취약점입니다. 사용자 인증을 사용하는 SOCKS 서버를 안전하지 않은 환경에 노출한 모든 사용자는 즉시 업데이트하시기 바랍니다.

#### 1.4.5

* SOCKS5 인바운드의 부적절한 인증 취약점 수정
* 버그 수정 및 개선

**보안 권고**

이번 업데이트에서는 sing-box SOCKS 인바운드의 부적절한 인증 취약점을 수정했습니다. 공격자가 특수하게 조작한 요청으로 사용자 인증을 우회할 수 있는 취약점입니다. 사용자 인증을 사용하는 SOCKS 서버를 안전하지 않은 환경에 노출한 모든 사용자는 즉시 업데이트하시기 바랍니다.

#### 1.5.0-rc.3

* 버그 수정 및 개선

#### 1.5.0-beta.12

* `merge` 명령 추가 **1**
* 버그 수정 및 개선

**1**:

이 명령은 구성 파일에서 경로로 지정한 TLS 인증서나 SSH 개인 키 등의 리소스를 읽어 구성에 직접 포함하는 형태로 바꿉니다.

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

* ACME TLS 인증서 발급자에 DNS01 챌린지 지원 추가 **1**
* 버그 수정 및 개선

**1**:

`Alibaba Cloud DNS` 및 `Cloudflare`만 지원합니다. [ACME 필드](/configuration/shared/tls#acme-필드) 및 [DNS01 챌린지 필드](/configuration/shared/dns01_challenge/)를 참조하십시오.

#### 1.5.0-beta.10

* `Selector` 및 `URLTest` 아웃바운드에 `interrupt_exist_connections` 옵션 추가 **1**
* 버그 수정 및 개선

**1**:

선택한 아웃바운드가 변경되면 기존 연결을 중단합니다.

이 설정은 인바운드 연결에만 영향을 줍니다. 내부 연결은 항상 중단됩니다.

#### 1.4.3

* 버그 수정 및 개선

#### 1.5.0-beta.8

* 버그 수정 및 개선

#### 1.4.2

* 버그 수정 및 개선

#### 1.5.0-beta.6

* 공식 Hysteria2 서버 및 클라이언트와의 호환성 문제 수정
* 버그 수정 및 개선
* [지원 중단 기능](/deprecated/) 표시

#### 1.5.0-beta.3

* 버그 수정 및 개선
* Hysteria2 문서 업데이트 **1**

**1**:

`fastOpen=false`를 사용하거나 UDP MTU가 1200 이상인 경우 공식 Hysteria2 서버 및 클라이언트와 호환성 문제가 발생할 수 있다는 안내를 추가했습니다.

#### 1.5.0-beta.2

* Hysteria2 프로토콜 지원 추가 **1**
* 버그 수정 및 개선

**1**:

[Hysteria2 인바운드](/configuration/inbound/hysteria2/) 및 [Hysteria2 아웃바운드](/configuration/outbound/hysteria2/)를 참조하십시오.

프로토콜 설명은 [https://v2.hysteria.network](https://v2.hysteria.network) 페이지를 참조하십시오.

#### 1.5.0-beta.1

* TLS [ECH 서버](/configuration/shared/tls/) 지원 추가
* TLS ECH 클라이언트 구성 개선
* TLS ECH 키 쌍 생성기 추가 **1**
* QUIC 기반 프로토콜에 TLS ECH 지원 추가 **2**
* HTTP 인바운드의 `set_system_proxy` 옵션에 KDE 지원 추가

**1**:

`sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]` 명령을 사용하십시오.

**2**:

`Naiveproxy`, `Hysteria`, `TUIC`, `V2ray QUIC transport` 등 모든 인바운드와 아웃바운드를 지원합니다.

#### 1.4.1

* 버그 수정 및 개선

### 1.4.0

* 버그 수정 및 의존성 업데이트

1.3 이후 주요 변경 사항

* TUIC 지원 추가 **1**
* TUIC 클라이언트에 `udp_over_stream` 옵션 추가 **2**
* 멀티패스 TCP 지원 추가 **3**
* TUN 인바운드에 `include_interface` 및 `exclude_interface` 옵션 추가
* 네트워크 연결이 없거나 기기가 유휴 상태일 때 반복 작업 일시 중지
* Android 및 Apple 플랫폼 클라이언트 개선

*1*:

[TUIC 인바운드](/configuration/inbound/tuic/) 및 [TUIC 아웃바운드](/configuration/outbound/tuic/)를 참조하십시오.

**2**:

[UDP over TCP 프로토콜](/configuration/shared/udp-over-tcp/)을 TUIC에 이식한 것으로 TUIC에서 제공하지 않는 QUIC 스트림 기반 UDP 릴레이 모드를 지원하기 위해 설계했습니다. 추가 프로토콜이므로 서버에서도 sing-box 또는 이 프로토콜과 호환되는 다른 프로그램을 사용해야 합니다.

이 모드는 일반적인 UDP 프록시 환경에서는 이점이 없으며 스트리밍 UDP 트래픽(주로 QUIC 스트림)을 중계할 때만 사용해야 합니다.

*3*:

sing-box를 컴파일하려면 Go 1.21 버전이 필요합니다.

#### 1.4.0-rc.3

* 버그 수정 및 개선

#### 1.4.0-rc.2

* 버그 수정 및 개선

#### 1.4.0-rc.1

* TUIC UDP 문제 수정

#### 1.4.0-beta.6

* TUIC 클라이언트에 `udp_over_stream` 옵션 추가 **1**
* TUN 인바운드에 `include_interface` 및 `exclude_interface` 옵션 추가
* 버그 수정 및 개선

**1**:

[UDP over TCP 프로토콜](/configuration/shared/udp-over-tcp/)을 TUIC에 이식한 것으로 TUIC에서 제공하지 않는 QUIC 스트림 기반 UDP 릴레이 모드를 지원하기 위해 설계했습니다. 추가 프로토콜이므로 서버에서도 sing-box 또는 이 프로토콜과 호환되는 다른 프로그램을 사용해야 합니다.

이 모드는 일반적인 UDP 프록시 환경에서는 이점이 없으며 스트리밍 UDP 트래픽(주로 QUIC 스트림)을 중계할 때만 사용해야 합니다.

#### 1.4.0-beta.5

* 버그 수정 및 개선

#### 1.4.0-beta.4

* 그래픽 클라이언트에서 그룹 펼침 상태 유지
* 버그 수정 및 개선

#### 1.4.0-beta.3

* 버그 수정 및 개선

#### 1.4.0-beta.2

* 멀티패스 TCP 지원 추가 **1**
* 업스트림 변경으로 Go 1.18 및 1.19의 QUIC 지원 종료
* 버그 수정 및 개선

*1*:

sing-box를 컴파일하려면 Go 1.21 버전이 필요합니다.

#### 1.4.0-beta.1

* TUIC 지원 추가 **1**
* 네트워크 연결이 없거나 기기가 유휴 상태일 때 반복 작업 일시 중지
* 버그 수정 및 개선

*1*:

[TUIC 인바운드](/configuration/inbound/tuic/) 및 [TUIC 아웃바운드](/configuration/outbound/tuic/)를 참조하십시오.

#### 1.3.6

* 버그 수정 및 개선

#### 1.3.5

* 버그 수정 및 개선
* [Apple tvOS](/clients/apple/) 클라이언트 앱 출시 **1**
* Android 클라이언트에 앱별 프록시 및 앱 설치·업데이트 트리거 지원 추가
* Android, iOS 및 macOS 클라이언트에 프로필 공유 지원 추가

**1**:

tvOS 17이 필요해 당분간 앱을 App Store에 제출할 수 없으므로 TestFlight에서만 다운로드할 수 있습니다.

#### 1.3.4

* 버그 수정 및 개선
* 이제 [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)에서도 이용할 수 있습니다. 앞으로도 계속 무료입니다! 다만 심사가 더 엄격하고 오래 걸리므로 스토어 버전은 늦게 출시됩니다.
* macOS 클라이언트의 독립 실행형 버전을 만들었습니다. 기존 앱 확장 프로그램은 App Store 배포에 의존합니다. 릴리스 파일 중 SFM-version-universal.zip을 다운로드하십시오.

#### 1.3.3

* 버그 수정 및 개선

#### 1.3.1-rc.1

* 버그 수정 및 의존성 업데이트

#### 1.3.1-beta.3

* [새 iOS](/clients/apple/) 및 [macOS](/clients/apple/) 클라이언트 앱 출시 **1**
* 버그 수정 및 개선

**1**:

기존 TestFlight 링크와 앱은 더 이상 유효하지 않습니다.

#### 1.3.1-beta.2

* 버그 수정 및 의존성 업데이트

#### 1.3.1-beta.1

* 버그 수정 및 개선

### 1.3.0

* 버그 수정 및 의존성 업데이트

1.2 이후 주요 변경 사항

* [FakeIP](/configuration/dns/fakeip/) 지원 추가 **1**
* 멀티플렉싱 개선 **2**
* [DNS 역방향 매핑](/configuration/dns#reverse_mapping) 지원 추가
* DNS 규칙에 `rewrite_ttl` 동작 추가
* Clash API에 `store_fakeip` 옵션 추가
* [WireGuard](/configuration/outbound/wireguard#peers) 아웃바운드에 다중 피어 지원 추가
* 루프백 감지 추가
* Clash API에 Clash.Meta API 호환성 추가
* 지정한 Clash `external_ui` 디렉터리가 비어 있으면 기본적으로 Yacd-meta 다운로드
* HTTP 아웃바운드에 path 및 headers 옵션 추가
* 네트워크 변경 후 URLTest 재검사 수행
* iOS에서 `system` TUN 스택 문제 수정
* Android 및 iOS의 네트워크 모니터 문제 수정
* VLESS 및 XUDP 프로토콜 업데이트
* Clash API 등 트래픽 통계 시스템에서 splice가 작동하도록 개선
* 유휴 연결의 메모리 사용량 대폭 절감
* DNS 캐싱 개선
* DNS에 `independent_cache` [옵션](/configuration/dns#independent_cache) 추가
* Shadowsocks 클라이언트 재구현
* VLESS 아웃바운드에 멀티플렉싱 지원 추가
* system TUN 스택이 작동하도록 Windows 방화벽 규칙 자동 추가
* ShadowTLS 클라이언트의 TLS 1.2 지원 문제 수정
* Clash 캐시 파일에 `cache_id` [옵션](/configuration/experimental/cache-file/#cache_id) 추가
* Android에서 `local` DNS 전송 문제 수정

*1*:

자세한 내용은 [자주 묻는 질문](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)을 참조하십시오.

*2*:

새 멀티플렉싱 프로토콜 `h2mux` 및 멀티플렉싱 옵션 `padding`을 추가했습니다. [멀티플렉싱](/configuration/shared/multiplex/)을 참조하십시오.

#### 1.3-rc2

* Android에서 `local` DNS 전송 문제 수정
* 버그 수정 및 의존성 업데이트

#### 1.3-rc1

* 버그 수정 및 의존성 업데이트

#### 1.3-beta14

* 버그 수정 및 개선

#### 1.3-beta13

* FakeIP 도메인 확인 문제 수정  **1**
* L3 라우팅 지원 중단
* 버그 수정 및 의존성 업데이트

**1**:

연결의 대상 주소를 FakeIP에서 가져온 경우 서버 유형이 fakeip인 DNS 규칙을 건너뜁니다.

#### 1.3-beta12

* system TUN 스택이 작동하도록 Windows 방화벽 규칙 자동 추가
* ShadowTLS 클라이언트의 TLS 1.2 지원 문제 수정
* Clash 캐시 파일에 `cache_id` [옵션](/configuration/experimental/cache-file/#cache_id) 추가
* 버그 수정 및 개선

#### 1.3-beta11

* 버그 수정 및 의존성 업데이트

#### 1.3-beta10

* 직접 복사 개선 **1**
* DNS 캐싱 개선
* DNS에 `independent_cache` [옵션](/configuration/dns#independent_cache) 추가
* Shadowsocks 클라이언트 재구현 **2**
* VLESS 아웃바운드에 멀티플렉싱 지원 추가
* WireGuard gVisor TCP 연결에 TCP 연결 유지 설정
* 버그 수정 및 개선

**1**:

* Clash API 등 트래픽 통계 시스템에서 splice가 작동하도록 개선
* 유휴 연결의 메모리 사용량 대폭 절감

**2**:

성능이 향상되고 메모리 사용량이 줄었습니다.

#### 1.3-beta9

* 멀티플렉싱 개선 **1**
* 버그 수정 및 개선

*1*:

새 멀티플렉싱 프로토콜 `h2mux` 및 멀티플렉싱 옵션 `padding`을 추가했습니다. [멀티플렉싱](/configuration/shared/multiplex/)을 참조하십시오.

#### 1.2.6

* 버그 수정 및 의존성 업데이트

#### 1.3-beta8

* iOS에서 `system` TUN 스택 문제 수정
* Android 및 iOS의 네트워크 모니터 문제 수정
* VLESS 및 XUDP 프로토콜 업데이트 **1**
* 버그 수정 및 개선

*1*:

VLESS에서 vision 플로를 활성화한 경우 이번 업데이트의 XUDP는 이전 버전과 호환되지 않습니다.

#### 1.3-beta7

* HTTP 아웃바운드에 `path` 및 `headers` 옵션 추가
* Shadowsocks 레거시 AEAD 인바운드에 다중 사용자 지원 추가
* 버그 수정 및 개선

#### 1.2.4

* 버그 수정 및 개선

#### 1.3-beta6

* WireGuard 재연결 문제 수정
* 네트워크 변경 후 URLTest 재검사 수행
* 버그 수정 및 의존성 업데이트

#### 1.3-beta5

* Clash API에 Clash.Meta API 호환성 추가
* 지정한 Clash `external_ui` 디렉터리가 비어 있으면 기본적으로 Yacd-meta 다운로드
* HTTP 아웃바운드에 path 및 headers 옵션 추가
* 버그 수정 및 개선

#### 1.3-beta4

* 버그 수정

#### 1.3-beta2

* 지정한 Clash `external_ui` 디렉터리가 비어 있으면 clash-dashboard 다운로드
* 버그 수정 및 의존성 업데이트

#### 1.3-beta1

* [DNS 역방향 매핑](/configuration/dns#reverse_mapping) 지원 추가
* [L3 라우팅](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) 지원 추가 **1**
* DNS 규칙에 `rewrite_ttl` 동작 추가
* [FakeIP](/configuration/dns/fakeip/) 지원 추가 **2**
* Clash API에 `store_fakeip` 옵션 추가
* [WireGuard](/configuration/outbound/wireguard#peers) 아웃바운드에 다중 피어 지원 추가
* 루프백 감지 추가

*1*:

현재는 [연결을 WireGuard로 직접 라우팅](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md)하거나 IP 계층에서 연결을 차단하는 데 사용할 수 있습니다.

*2*:

자세한 내용은 [자주 묻는 질문](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)을 참조하십시오.

#### 1.2.3

* [새 Android 클라이언트 앱](/clients/android/) 출시
* UDP 도메인 대상 NAT 개선
* Reality 프로토콜 업데이트
* DNS 응답의 TTL 계산 오류 수정
* V2Ray HTTP 전송 호환성 문제 수정
* 버그 수정 및 의존성 업데이트

#### 1.2.2

* DNS 규칙에서 `any` 아웃바운드 허용 **1**
* 버그 수정 및 의존성 업데이트

*1*:

이제 모든 서버 도메인을 `domain` 규칙에 입력하는 대신 `any` 아웃바운드 규칙으로 서버 주소 쿼리를 매칭할 수 있습니다.

#### 1.2.1

* V2Ray HTTP 전송 요청에서 기본 호스트가 누락된 문제 수정
* macOS에서 TUN 시작 및 종료 시 DNS 캐시 비우기
* TUN DNS 요청 가로채기와 systemd-resolved 간의 호환성 문제 수정

### 1.2.0

* 버그 수정 및 의존성 업데이트

1.1 이후 주요 변경 사항

* [새 iOS 클라이언트 앱](/clients/apple/) 출시
* [UDP over TCP 프로토콜 버전 2](/configuration/shared/udp-over-tcp/) 도입
* TUN 인바운드에 [플랫폼 옵션](/configuration/inbound/tun#platform) 추가
* [ShadowTLS 프로토콜 v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) 추가
* [VLESS 서버](/configuration/inbound/vless/) 및 [vision](/configuration/outbound/vless#flow) 지원 추가
* [Reality TLS](/configuration/shared/tls/) 지원 추가
* [NTP 서비스](/configuration/ntp/) 추가
* [DHCP DNS 서버](/configuration/dns/server/) 지원 추가
* SSH [호스트 키 검증](/configuration/outbound/ssh/) 지원 추가
* DNS 규칙에 [query_type](/configuration/dns/rule/) 항목 추가
* V2Ray 전송에 폴백 지원 추가
* HTTP 기반 V2Ray 전송에 사용자 지정 TLS 서버 지원 추가
* HTTP 기반 V2Ray 전송에 상태 확인 지원 추가
* 여러 구성 파일 지원 추가

#### 1.2-rc1

* 버그 수정 및 의존성 업데이트

#### 1.2-beta10

* 여러 구성 파일 지원 추가 **1**
* 버그 수정 및 의존성 업데이트

*1*:

이제 `--config` 또는 `-c` 매개변수를 여러 번 전달하거나 새 매개변수 `--config-directory` 또는 `-C`를 사용하여 디렉터리의 모든 구성 파일을 로드할 수 있습니다.

로드한 구성 파일은 이름순으로 정렬됩니다. 병합 순서를 제어하려면 파일 이름 앞에 숫자를 붙이십시오.

#### 1.1.7

* VMess 서버 안정성 개선
* Windows에서 `auto_detect_interface`가 기본 인터페이스를 잘못 식별하는 문제 수정
* 버그 수정 및 의존성 업데이트

#### 1.2-beta9

* [UDP over TCP 프로토콜 버전 2](/configuration/shared/udp-over-tcp/) 도입
* HTTP 기반 V2Ray 전송에 상태 확인 지원 추가
* Reality TLS 구성에서 short_id 길이 제한 제거
* 버그 수정 및 의존성 업데이트

#### 1.2-beta8

* Reality 및 uTLS 라이브러리 업데이트
* Windows에서 `auto_detect_interface`가 기본 인터페이스를 잘못 식별하는 문제 수정

#### 1.2-beta7

* VLESS의 vision 하위 프로토콜과 Xray-core 클라이언트 간의 호환성 문제 수정
* VMess 서버 안정성 개선

#### 1.2-beta6

* [새 iOS 클라이언트 앱](/clients/apple/) 출시
* TUN 인바운드에 [플랫폼 옵션](/configuration/inbound/tun#platform) 추가
* HTTP 기반 V2Ray 전송에 사용자 지정 TLS 서버 지원 추가
* generate 명령 추가
* VLESS에서 XUDP 기본 활성화
* Reality 서버 업데이트
* vision 프로토콜 업데이트
* [VLESS 서버의 사용자 플로](/configuration/inbound/vless#usersflow) 수정
* 버그 수정
* 의존성 업데이트

#### 1.2-beta5

* [VLESS 서버](/configuration/inbound/vless/) 및 [vision](/configuration/outbound/vless#flow) 지원 추가
* [Reality TLS](/configuration/shared/tls/) 지원 추가
* 사설 주소 매칭 문제 수정

#### 1.1.6

* VMess 요청 개선
* Linux에서 IPv6 리디렉션 문제 수정
* GeoIP의 private 매칭 문제 수정
* Hysteria UDP 메시지 구문 분석 오류 수정
* SOCKS 연결 응답 문제 수정
* 전송 계층을 활성화한 경우 VMess 헤더 보호 비활성화
* QUIC v2 버전 번호 및 초기 솔트 업데이트

#### 1.2-beta4

* [NTP 서비스](/configuration/ntp/) 추가
* ShadowTLS에 여러 서버 이름 및 다중 사용자 지원 추가
* ShadowTLS v3에 엄격 모드 지원 추가
* ShadowTLS v3에 uTLS 지원 추가

#### 1.2-beta3

* QUIC v2 버전 번호 및 초기 솔트 업데이트
* ShadowTLS v3 구현 오류 수정

#### 1.2-beta2

* [ShadowTLS 프로토콜 v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) 추가
* V2Ray 전송에 폴백 지원 추가
* Hysteria UDP 메시지 구문 분석 오류 수정
* SOCKS 연결 응답 문제 수정
* 전송 계층을 활성화한 경우 VMess 헤더 보호 비활성화

#### 1.2-beta1

* [DHCP DNS 서버](/configuration/dns/server/) 지원 추가
* SSH [호스트 키 검증](/configuration/outbound/ssh/) 지원 추가
* DNS 규칙에 [query_type](/configuration/dns/rule/) 항목 추가
* V2Ray [사용자 통계](/configuration/experimental/v2ray-api/#statsusers) API 추가
* 새 Clash DNS 쿼리 API 추가
* VMess 요청 개선
* Linux에서 IPv6 리디렉션 문제 수정
* GeoIP의 private 매칭 문제 수정

#### 1.1.5

* Go 1.20 지원 추가
* 인바운드의 기본 DF 값 수정
* Naive 인바운드의 auth_user 라우팅 문제 수정
* gRPC lite 헤더 수정
* 라우팅 규칙에서 도메인 대소문자 무시

#### 1.1.4

* DNS 로그 문제 수정
* 종료된 HTTP/2 연결에 데이터를 쓰는 문제 수정
* IPv6 주소만으로 UDP DNS 전송을 생성할 때의 문제 수정

#### 1.1.2

* HTTP 프록시 인증 문제 수정
* 스트림 패킷 연결에서 사용자 정보를 가져오는 문제 수정
* DNS 응답 TTL 수정
* 패킷 연결 재정의 문제 수정
* 시스템 프록시 우회 목록 덮어쓰기 생략
* DNS 로그 개선

#### 1.1.1

* ACME 구성 문제 수정
* VMess 패킷 연결 문제 수정
* quic-go의 DF 설정 오류 표시 억제

#### 1.1

* Clash 캐시 종료 문제 수정

1.0 이후 주요 변경 사항

* Android VpnService 연동 지원 추가
* WireGuard 아웃바운드에 TUN 지원 추가
* system TUN 스택 추가
* 구성 파일에 주석 필터 추가
* 프록시 프로토콜 헤더를 선택 사항으로 허용하는 옵션 추가
* Clash 모드 및 상태 저장 지원 추가
* 아웃바운드 TLS 옵션에 TLS ECH 및 uTLS 지원 추가
* 내장 simple-obfs 및 v2ray-plugin 추가
* ShadowsocksR 아웃바운드 추가
* VLESS 아웃바운드 및 XUDP 추가
* Hysteria TCP 핸드셰이크 응답 대기 생략
* 모든 인바운드에 V2Ray Mux 지원 추가
* VMess에 XUDP 지원 추가
* WebSocket 쓰기 처리 개선
* TProxy 응답 쓰기 처리 개선
* Windows의 기본 다중 홈 DNS 이름 확인 동작으로 인한 DNS 누출 수정
* sniff_timeout 리슨 옵션 추가
* TUN에 사용자 지정 경로 지원 추가
* WireGuard 예약 바이트 사용자 지정 옵션 추가
* bind_address를 IPv4 및 IPv6용으로 분리
* ShadowTLS v1 및 v2 지원 추가

#### 1.1-rc1

* HTTP/2 서버의 TLS 구성 문제 수정
* Shadowsocks 다중 사용자 인바운드에 잘못된 암호화 방식을 입력하면 비정상 종료되는 문제 수정
* UDP 리슨 문제 수정
* macOS에서 잘못된 패킷 검사 문제 수정

#### 1.1-beta18

* ShadowTLS 서버의 능동 탐지 방어 강화 **1**

**1**:

`fallback_after` 옵션을 제거했습니다.

#### 1.1-beta17

* ShadowTLS 서버 문제 수정 **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) 옵션을 추가했습니다.

#### 1.0.7

* x/h2의 새 기한 설정 지원 추가
* 파이프 복사 문제 수정
* XPlus 패킷 복호화 문제 수정
* macOS Ventura에서 프로세스 이름 매칭 문제 수정
* smux 연결 유지 문제 수정
* VMess 요청 버퍼 문제 수정
* h2c 전송 문제 수정
* Tor GeoIP 문제 수정
* Mux 클라이언트의 UDP 연결 문제 수정
* 기본 DNS 전송 전략 수정

#### 1.1-beta16

* ShadowTLS 서버 개선
* 기본 DNS 전송 전략 수정
* uTLS v1.2.0 버전으로 업데이트

#### 1.1-beta15

* x/h2의 새 기한 설정 지원 추가
* Mux 클라이언트의 UDP 연결 문제 수정
* DNS 버퍼 문제 수정
* QUIC DNS 재시도 문제 수정
* TLS 구성 생성 문제 수정
* WebSocket ALPN 문제 수정
* Tor GeoIP 문제 수정

#### 1.1-beta14

* Hysteria 인바운드에 다중 사용자 지원 추가 **1**
* 표준 gRPC에 사용자 지정 TLS 클라이언트 지원 추가
* smux 연결 유지 문제 수정
* VMess 요청 버퍼 문제 수정
* 기본 로컬 DNS 서버 동작 수정
* h2c 전송 문제 수정

*1*:

`auth` 및 `auth_str` 필드가 `users` 필드로 대체되었습니다.

#### 1.1-beta13

* WireGuard 아웃바운드에 워커 수 지정 옵션 추가
* bind_address를 IPv4 및 IPv6용으로 분리
* WFP 제어를 엄격한 라우팅으로 이동
* WireGuard 아웃바운드 종료 시 패닉이 발생하는 문제 수정
* macOS Ventura에서 프로세스 이름 매칭 문제 수정
* QUIC 연결 마이그레이션 문제 수정(@HyNetwork)
* QUIC 클라이언트의 SNI 처리 문제 수정(@HyNetwork)

#### 1.1-beta12

* uTLS 구성 문제 수정
* quic-go v0.30.0 버전으로 업데이트
* cloudflare-tls go1.18.7 버전으로 업데이트

#### 1.1-beta11

* WireGuard 예약 바이트 사용자 지정 옵션 추가
* ShadowTLS v2 문제 수정
* HTTP/3 DNS 전송 문제 수정
* 파이프 복사 문제 수정
* XPlus 패킷 복호화 문제 수정
* V2Ray API 문제 수정
* 네트워크 없음 오류 표시 억제
* 로컬 DNS 전송 개선

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) 리슨 옵션 추가
* TUN에 [사용자 지정 경로](/configuration/inbound/tun#inet4_route_address) 지원 추가 **1**
* 인터페이스 모니터 문제 수정
* WebSocket 버퍼의 앞쪽 여유 공간 문제 수정
* uTLS 핸드셰이크 문제 수정
* SSH 아웃바운드 문제 수정
* 단편화된 QUIC ClientHello 스니핑 문제 수정
* Hysteria의 DF 문제 수정
* Naive 오버플로 문제 수정
* UDP 연결 전 대상 확인
* uTLS v1.1.5 버전으로 업데이트
* tfo-go v2.0.2 버전으로 업데이트
* fsnotify v1.6.0 버전으로 업데이트
* grpc v1.50.1 버전으로 업데이트

*1*:

Windows에서 `strict_route`를 제거했습니다.

#### 1.0.6

* SSH 아웃바운드 문제 수정
* 단편화된 QUIC ClientHello 스니핑 문제 수정
* Naive 오버플로 문제 수정
* UDP 연결 전 대상 확인

#### 1.1-beta9

* Windows 라우팅 문제 수정 **1**
* [V2Ray 통계 API](/configuration/experimental/v2ray-api/) 추가
* ShadowTLS v2 지원 추가 **2**
* 버그 수정 및 개선

**1**:

* Windows의 [기본 다중 홈 DNS 이름 확인 동작](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)으로 인한 DNS 누출 수정
* 시작 및 종료 시 Windows DNS 캐시 비우기

**2**:

[ShadowTLS 인바운드](/configuration/inbound/shadowtls#version) 및 [ShadowTLS 아웃바운드](/configuration/outbound/shadowtls#version)를 참조하십시오.

#### 1.1-beta8

* 종료 시 리소스 누수 수정
* WebSocket 쓰기 처리 개선
* TProxy 응답 쓰기 처리 개선
* 4in6 처리 개선
* Shadowsocks 플러그인 문제 수정
* 전송 연결에서 출발지 주소가 누락되는 문제 수정
* FQDN을 사용하는 SOCKS5 아웃바운드 연결 문제 수정
* grpc-go에서 출발지 주소를 읽을 때의 문제 수정

#### 1.0.5

* 전송 연결에서 출발지 주소가 누락되는 문제 수정
* FQDN을 사용하는 SOCKS5 아웃바운드 연결 문제 수정
* grpc-go에서 출발지 주소를 읽을 때의 문제 수정

#### 1.1-beta7

* VMess 인바운드에 V2Ray Mux 및 XUDP 지원 추가
* VMess 아웃바운드에 XUDP 지원 추가
* direct 아웃바운드에서 기본적으로 DF 비활성화
* 1.1-beta6 버그 수정

#### 1.1-beta6

* [URLTest 아웃바운드](/configuration/outbound/urltest/) 추가
* 1.1-beta5 버그 수정

#### 1.1-beta5

* version 명령에서 태그 출력
* Clash의 hello 요청을 외부 UI로 리디렉션
* ShadowsocksR 구현을 Clash로 이동
* gVisor를 선택 사항으로 변경 **1**
* miekg/dns를 사용하도록 리팩터링
* 바인딩 제어 리팩터링
* go1.18 빌드 문제 수정
* Clash의 store-selected 문제 수정
* gRPC 연결 종료 문제 수정
* 포트 규칙 매칭 로직 수정
* Clash API의 프록시 유형 수정

*1*:

`no_gvisor` 빌드 태그가 `with_gvisor`로 대체되었습니다.

기본 TUN 스택이 system으로 변경되었습니다.

#### 1.0.4

* gRPC 연결 종료 문제 수정
* 포트 규칙 매칭 로직 수정
* Clash API의 프록시 유형 수정

#### 1.1-beta4

* 내장 [Shadowsocks 플러그인](/configuration/outbound/shadowsocks#plugin)으로 simple-obfs 및 v2ray-plugin 추가
* [ShadowsocksR 아웃바운드](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) 추가
* [VLESS 아웃바운드 및 XUDP](/configuration/outbound/vless/) 추가
* Hysteria TCP 핸드셰이크 응답 대기 생략
* SOCKS4 클라이언트 문제 수정
* Hysteria 인바운드 문제 수정
* 동시 쓰기 문제 수정

#### 1.0.3

* SOCKS4 클라이언트 문제 수정
* Hysteria 인바운드 문제 수정
* 동시 쓰기 문제 수정

#### 1.1-beta3

* HTTP/2 클라이언트에서 사용자 지정 TLS 클라이언트를 사용할 때의 문제 수정
* 1.1-beta2 버그 수정

#### 1.1-beta2

* Clash 모드 및 상태 저장 지원 추가 **1**
* 아웃바운드 TLS 옵션에 TLS ECH 및 uTLS 지원 추가 **2**
* SOCKS4 요청 문제 수정
* 빈 DNS 결과 처리 문제 수정

*1*:

이제 Clash API를 통한 모드 전환과 `store-selected`를 지원합니다. [실험적 기능](/configuration/experimental/)을 참조하십시오.

*2*:

ECH(Encrypted Client Hello)는 클라이언트가 ClientHello 메시지의 첫 부분을 암호화할 수 있게 하는 TLS 확장입니다. [TLS#ECH](/configuration/shared/tls/#ech-필드)를 참조하십시오.

uTLS는 ClientHello 지문 식별에 대응하는 “crypto/tls”의 포크입니다. [TLS#uTLS](/configuration/shared/tls#utls)를 참조하십시오.

#### 1.0.2

* SOCKS4 요청 문제 수정
* 빈 DNS 결과 처리 문제 수정

#### 1.1-beta1

* Android VpnService 연동 지원 추가 **1**
* WireGuard 아웃바운드에 TUN 지원 추가 **2**
* system TUN 스택 추가 **3**
* 구성 파일에 주석 필터 추가 **4**
* 프록시 프로토콜 헤더를 선택 사항으로 허용하는 옵션 추가
* smux에 단방향 연결 종료 지원 추가
* UDP에 기본적으로 DF 설정 **5**
* 기본 TUN MTU를 9000으로 설정
* gVisor 20220905.0 버전으로 업데이트

*1*:

이전 버전에서는 TUN을 활성화하면 Android VPN이 작동하지 않았습니다.

이제 VPN 위에서 TUN을 사용하거나 TUN 위에서 VPN을 사용할 수 있습니다. [TUN 인바운드](/configuration/inbound/tun#auto_route)를 참조하십시오.

*2*:

이전 릴리스에서는 성능이 상대적으로 낮은 gVisor 가상 인터페이스로 WireGuard 아웃바운드를 지원했습니다.

이제 시스템 인터페이스를 자동으로 지원하여 wireguard-go와 동일한 성능을 제공합니다.

*3*:

gVisor에 의존하지 않으며 일부 상황에서 성능이 더 우수합니다.

호환성이 낮아 일부 환경에서는 사용할 수 없을 수 있습니다.

*4*:

이제 주석이 포함된 JSON 구성 파일을 지원합니다.

*5*:

이제 기본적으로 UDP 단편화를 차단합니다.

shadowsocks-libev, shadowsocks-rust 및 quic-go도 모두 기본적으로 세그먼트 분할을 비활성화합니다.

[다이얼 필드](/configuration/shared/dial#udp_fragment) 및 [리슨 필드](/configuration/shared/listen#udp_fragment)를 참조하십시오.

#### 1.0.1

* ip_cidr의 4in6 주소 매칭 문제 수정
* Clash API의 로그 수준 형식 오류 수정
* Clash API에서 프록시 유형이 알 수 없음으로 표시되는 문제 수정

#### 1.0

* WireGuard 재연결 문제 수정
* Naive 인바운드 문제 수정
* JSON 형식 오류 메시지 수정
* VMess 종료 신호 처리 문제 수정
* Hysteria 스트림 오류 수정
* 프록시 프로토콜 처리 실패 시 리스너가 닫히는 문제 수정

#### 1.0-rc1

* 로그 타임스탬프 기록 문제 수정
* 값이 0인 바이트를 쓸 때 발생하는 문제 수정
* direct 아웃바운드의 병렬 연결 문제 수정
* Trojan UDP 쓰기 문제 수정
* DNS 라우팅 문제 수정
* Geosite에 속성 지원 추가
* [다이얼 필드](/configuration/shared/dial/) 문서 업데이트

#### 1.0-beta3

* [인바운드 체이닝](/configuration/shared/listen#detour) 지원 추가
* process_path 규칙 항목 추가
* macOS 리디렉션 지원 추가
* ShadowTLS [인바운드](/configuration/inbound/shadowtls/), [아웃바운드](/configuration/outbound/shadowtls/) 및 [예제](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) 추가
* Android에서 기기 소유자 이외 사용자의 패키지 검색 문제 수정
* socksaddr 유형 조건 수정
* smux 세션 상태 문제 수정
* 인바운드 및 아웃바운드 문서 개편
* 경미한 문제 수정

#### 1.0-beta2

* [TUN 인바운드](/configuration/inbound/tun#strict_route)에 strict_route 옵션 추가
* [VMess 아웃바운드](/configuration/outbound/vmess/#packet_encoding)에 packetaddr 지원 추가
* 성능이 더 우수한 대체 gRPC 구현 추가
* [Docker 이미지](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) 추가
* 스니핑 시 대상 재정의 문제 수정

#### 1.0-beta1

* 최초 릴리스

##### 2022/08/26

* Linux의 IPv6 라우팅 문제 수정
* DNS 메시지 읽기 문제 수정

##### 2022/08/25

* TLS가 활성화된 경우 VMess에서 auto 대신 zero 사용
* Trojan에 ALPN 기반 폴백 추가
* ip_cidr 규칙 개선
* bind_address 형식 지정 문제 수정
* 압축된 응답을 처리할 때의 HTTP 프록시 문제 수정
* 연결 라우팅 문제 수정

##### 2022/08/24

* Naive 패딩 문제 수정
* Unix 검색 경로 수정
* 양방향 통신을 지원하지 않는 연결의 종료 문제 수정
* ACME EAB 지원 추가
* Windows에서 조기 종료 문제를 수정하고 모든 패닉을 포착하도록 변경
* 중국어 간체(zh-CN) 문서 번역 최초 추가

##### 2022/08/23

* VMess 및 Trojan에 [V2Ray 전송](/configuration/shared/v2ray-transport/) 지원 추가
* Naive 인바운드에서 평문 HTTP 요청 허용(nginx와 함께 사용 가능)
* 프록시 프로토콜 지원 추가
* 시작 후 메모리 해제
* HTTP 요청의 X-Forward-For 구문 분석
* SIGHUP 신호 처리

##### 2022/08/22

* [DNS 서버](/configuration/dns/server/)별 전략 설정 추가
* 아웃바운드 옵션에 바인딩 주소 추가

##### 2022/08/21

* [Tor 아웃바운드](/configuration/outbound/tor/) 추가
* [SSH 아웃바운드](/configuration/outbound/ssh/) 추가

##### 2022/08/20

* socksaddr의 FQDN에 포함된 IP 주소 추출 시도
* Android 12에서 패키지 읽기 문제 수정
* 일부 Android 기기의 라우팅 문제 수정
* Linux 프로세스 검색 기능 개선
* SOCKS5 사용자 이름 및 암호 인증 요청 쓰기 문제 수정
* 대상이 사설 주소인 연결은 인터페이스 바인딩 생략
* [Trojan 연결 폴백](/configuration/inbound/trojan#fallback) 추가

##### 2022/08/19

* Hysteria [인바운드](/configuration/inbound/hysteria/) 및 [아웃바운드](/configuration/outbound/hysteria/) 추가
* [ACME TLS 인증서 발급자](/configuration/shared/tls/) 추가
* 표준 입력에서 구성 읽기 허용(-c stdin)
* gVisor 20220815.0 버전으로 업데이트

##### 2022/08/18

* lwIP 스택 사용 시 프로세스 검색 문제 수정
* Shadowsocks 서버 비정상 종료 문제 수정
* Darwin에서 TUN 비정상 종료 문제 수정
* 파일에 로그를 기록할 때의 문제 수정

##### 2022/08/17

* 비동기 DNS 전송 개선

##### 2022/08/16

* 라우팅 및 DNS 규칙에 ip_version 항목 추가
* [WireGuard](/configuration/outbound/wireguard/) 아웃바운드 추가

##### 2022/08/15

* [TUN](/configuration/inbound/tun/) 라우팅에 UID, Android 사용자 및 패키지 규칙 지원 추가

##### 2022/08/13

* DNS 동시 쓰기 문제 수정

##### 2022/08/12

* 성능 개선
* [SOCKS](/configuration/outbound/socks/) 아웃바운드에 UoT 옵션 추가

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) 아웃바운드에 UoT 옵션 추가 및 모든 인바운드에서 UoT 지원

##### 2022/08/10

* 모든 기능을 갖춘 [Naive](/configuration/inbound/naive/) 인바운드 추가
* 기본 DNS 서버 옵션 수정 [#9] (iKirby)

##### 2022/08/09

이전 변경 기록은 없습니다.

[#9]: https://github.com/SagerNet/sing-box/pull/9
