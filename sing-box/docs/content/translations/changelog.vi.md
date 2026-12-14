---
title: Nhật ký thay đổi
---

#### 1.15.0-beta.1

* Thêm hỗ trợ ứng dụng khách và máy chủ IKEv2 **1**
* Cải thiện khả năng tương tác của ứng dụng khách MASQUE **2**
* Sửa lỗi và cải tiến

**1**:

Hai điểm cuối mới [Ứng dụng khách IKEv2](/configuration/endpoint/ikev2-client/) và [Máy chủ IKEv2](/configuration/endpoint/ikev2-server/) hỗ trợ VPN IKEv2/IPsec. [Máy chủ DNS IKEv2](/configuration/dns/server/ikev2/) mới sử dụng cài đặt DNS do máy chủ VPN cung cấp.

**2**:

[Ứng dụng khách MASQUE](/configuration/endpoint/masque-client/) hiện hỗ trợ địa chỉ đường hầm tĩnh và các tùy chọn giao thức mới để tương thích với nhiều máy chủ hơn.

#### 1.15.0-alpha.18

* Thêm hỗ trợ xác thực lại cho điểm cuối Tailscale **1**
* Sửa lỗi và cải tiến

**1**:

Giờ đây, bạn có thể dùng ứng dụng khách đồ họa, Dashboard hoặc `sing-box api tailscale reauthenticate` để xác thực lại điểm cuối [Tailscale](/configuration/endpoint/tailscale/) mà không cần đăng xuất.

#### 1.14.9

* iOS/tvOS: Từ chối `tun.loopback_address` trong các bản dựng trên App Store
* Sửa lỗi và cải tiến

#### 1.15.0-alpha.17

* Cập nhật tailscale lên v1.106.3
* Sửa lỗi và cải tiến

#### 1.14.8

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.16

* Sửa lỗi và cải tiến

#### 1.14.7

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.15

* Sửa lỗi và cải tiến

#### 1.14.6

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.14

* Ngừng hỗ trợ go1.25 **1**
* Khắc phục xung đột giữa gói ứng dụng khách cho máy tính Linux và gói CLI **2**
* Cập nhật quic-go lên v0.66.0
* Cập nhật tailscale lên v1.106.1
* Sửa lỗi và cải tiến

**1**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.26.11 để biên dịch sing-box 1.15.0.

**2**:

Gói [ứng dụng khách cho máy tính](/clients/desktop/) Linux (`SFL`) đã đổi tên từ `sing-box` thành `sfl` và không còn cài đặt `/usr/bin/sing-box`. Người dùng SFL hiện tại phải gỡ gói `sing-box` cũ một lần trước khi cài gói mới (dữ liệu của dịch vụ nền trong `/var/lib/sing-box-daemon` được giữ nguyên).

#### 1.14.5

* Cập nhật NaiveProxy lên 154.0.8037.49-2
* Khắc phục xung đột giữa gói ứng dụng khách cho máy tính Linux và gói CLI **1**
* Sửa lỗi và cải tiến

**1**:

Gói [ứng dụng khách cho máy tính](/clients/desktop/) Linux (`SFL`) đã đổi tên từ `sing-box` thành `sfl` và không còn cài đặt `/usr/bin/sing-box`. Người dùng SFL hiện tại phải gỡ gói `sing-box` cũ một lần trước khi cài gói mới (dữ liệu của dịch vụ nền trong `/var/lib/sing-box-daemon` được giữ nguyên).

#### 1.15.0-alpha.13

* Sửa lỗi và cải tiến

#### 1.14.4

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.12

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.11

* Sửa lỗi và cải tiến

#### 1.14.3

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.10

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.9

* Cập nhật NaiveProxy lên 154.0.8037.49-2
* Sửa lỗi và cải tiến

#### 1.15.0-alpha.8

* Thêm các mục quy tắc `dns_server_address` và `dns_search_domain` **1**
* Sửa lỗi và cải tiến

**1**:

Đối chiếu địa chỉ máy chủ và miền tìm kiếm mà máy chủ DNS nhận được từ hệ thống, DHCP hoặc VPN.

Xem [Quy tắc định tuyến](/configuration/route/rule/#dns_server_address) và [Quy tắc DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.7

* Thêm hỗ trợ ứng dụng khách và máy chủ MASQUE **1**
* Thêm hỗ trợ HTTP/2, HTTP/3 và UDP cho proxy HTTP **2**
* Thêm tính năng ghim toàn bộ chứng chỉ cho TLS **3**
* Sửa lỗi và cải tiến

**1**:

Hai điểm cuối mới [Ứng dụng khách MASQUE](/configuration/endpoint/masque-client/) và [Máy chủ MASQUE](/configuration/endpoint/masque-server/) cung cấp tính năng proxy IP qua HTTP (CONNECT-IP), hỗ trợ HTTP/1.1, HTTP/2 và HTTP/3, cấp phát địa chỉ và quảng bá tuyến. Cả hai có thể dùng ngăn xếp mạng nội bộ hoặc giao diện TUN của hệ thống.

**2**:

Phần triển khai proxy HTTP đã được viết lại, bổ sung HTTP/2, HTTP/3 và khả năng chuyển tiếp UDP qua CONNECT-UDP cho đầu vào và đầu ra HTTP.

Đầu ra HTTP hiện dùng HTTP/2 theo mặc định và tự động chuyển về HTTP/1.1 khi cần. Các cấu hình sử dụng `path` hoặc tiêu đề `Host` vẫn dùng HTTP/1.1. Bạn có thể bật HTTP/3 qua tùy chọn `version`.

Thuật ngữ “MASQUE VPN” thường chỉ CONNECT-IP, còn sự kết hợp giữa CONNECT và CONNECT-UDP là một cải tiến của proxy HTTP. IETF gọi chung CONNECT-UDP và CONNECT-IP là [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Bản thân phương thức CONNECT truyền thống dùng cho proxy TCP không thuộc nhóm giao thức MASQUE.

Xem [Đầu vào HTTP](/configuration/inbound/http/) và [Đầu ra HTTP](/configuration/outbound/http/).

**3**:

Hai tùy chọn TLS mới `certificate_sha256` và `client_certificate_sha256` ghim giá trị băm SHA-256 của toàn bộ chứng chỉ, bổ sung cho các tùy chọn ghim khóa công khai hiện có.

Xem [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.5

* Thêm hỗ trợ Tailcat **1**
* Sửa lỗi và cải tiến

**1**:

[Tailcat](https://github.com/tailscale/tailcat) là mặt phẳng dữ liệu của Tailscale, không kèm mặt phẳng điều khiển. Các đường hầm WireGuard điểm đến điểm được thiết lập qua DERP và có khả năng vượt NAT.

Xem [Đầu vào Tailcat](/configuration/inbound/tailcat/) và [Đầu ra Tailcat](/configuration/outbound/tailcat/).

Dịch vụ DERP có thể xác minh ứng dụng khách Tailcat bằng hai tùy chọn mới `verify_client_inbound` và `verify_client_key`. Xem [Dịch vụ DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Sửa lỗi và cải tiến

#### 1.14.1

* Sửa lỗi và cải tiến

#### 1.15.0-alpha.3

* Cải thiện đáng kể hiệu năng TUN bằng ngăn xếp TCP/IP mới **1**
* Sửa lỗi và cải tiến

**1**:

Kể từ 1.15.0, sing-tun dùng ngăn xếp TCP/IP riêng, cải thiện đáng kể hiệu năng đỉnh, hiệu quả sử dụng năng lượng và mức sử dụng bộ nhớ so với mọi bản triển khai trước đây. Hãy xóa tùy chọn `stack` để sử dụng ngăn xếp này.

Tùy chọn `stack` đã được đánh dấu là lỗi thời và sẽ bị xóa trong sing-box 1.17.0. Xem [Di chuyển](/migration/#di-chuyển-ngăn-xếp-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Triển khai đầy đủ chức năng `auto_redirect` cho Android **1**
* Thêm tùy chọn `on_demand` cho điểm cuối **2**
* Thêm bộ đệm ghi cho tệp bộ nhớ đệm **3**
* Sửa lỗi và cải tiến

**1**:

Android hiện hỗ trợ đầy đủ `auto_redirect` thông qua dịch vụ có quyền root của ứng dụng khách đồ họa hoặc shell có quyền root.

Xem [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Cho phép ngắt kết nối điểm cuối khi cần.

Xem [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Ứng dụng khách OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) và [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Xem [Tệp bộ nhớ đệm](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Những thay đổi quan trọng kể từ 1.13:

* Ứng dụng khách iOS và tvOS đã có mặt trở lại trên [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Thêm hỗ trợ ứng dụng khách và máy chủ OpenVPN **2**
* Thêm hỗ trợ ứng dụng khách OpenConnect **3**
* Thêm hỗ trợ giao thức Snell **4**
* Thêm hỗ trợ chuyển tiếp ở lớp 3 và đầu ra bridge **5**
* Thêm hỗ trợ không gian tên mạng **6**
* Ra mắt dịch vụ API sing-box, Dashboard và tính năng điều khiển từ xa **7**
* Thêm lệnh `api` **8**
* Thêm các dịch vụ USB/IP **9**
* Thêm dịch vụ Hysteria Realm và hỗ trợ vượt NAT cho Hysteria2 **10**
* Bổ sung khả năng mô phỏng dấu vân tay QUIC của Chrome, cấu hình BBR, khoảng thời gian đổi cổng ngẫu nhiên và cơ chế làm rối gecko cho Hysteria2 **11**
* Thêm hành động quy tắc DNS `evaluate`, các trường đối chiếu phản hồi và khả năng đánh giá song song các phản hồi DNS **12**
* `ip_version` và `query_type` hiện cũng có hiệu lực khi tra cứu DNS nội bộ **13**
* Làm rõ và sửa cách đối chiếu bộ quy tắc trong các trường hợp chưa được định nghĩa **14**
* Thêm bộ nhớ đệm DNS lạc quan **15**
* Thêm các tùy chọn thời gian chờ truy vấn DNS **16**
* Thêm máy chủ DNS mDNS và mục quy tắc DNS `preferred_by` **17**
* Thêm các mục quy tắc `source_mac_address` và `source_hostname` **18**
* Cho phép tùy chỉnh chế độ DNS của TUN và mặc định chuyển hướng DNS của giao diện mạng **19**
* Thêm các tùy chọn NAT UDP mới **20**
* Hỗ trợ `sniff` khi khớp trước **21**
* Thống nhất cách triển khai ứng dụng khách HTTP **22**
* Thống nhất các tham số HTTP/2 và QUIC **23**
* Tái cấu trúc phần hỗ trợ ACME để dùng hệ thống nhà cung cấp chứng chỉ **24**
* Thêm các nhà cung cấp chứng chỉ Cloudflare Origin CA và Tailscale **25**
* Thêm tính năng giả mạo TLS **26**
* Thêm bộ xử lý TLS của Windows và Apple cùng bộ xử lý HTTP của Apple **27**
* Thêm hỗ trợ máy chủ SSH của Tailscale và Taildrop **28**
* Thêm hỗ trợ JSON Schema **29**
* Cho phép dùng nhiều thẻ và `initial_path` cho bộ quy tắc **30**
* Thêm mục `package_name_regex` cho quy tắc định tuyến, quy tắc DNS và quy tắc không đầu
* Thêm các mục quy tắc DNS `query_client_subnet` và `query_dnssec` cùng tùy chọn `remove_client_subnet` cho hành động quy tắc DNS
* Thêm tùy chọn thuật toán mã hóa, MAC và trao đổi khóa cho đầu ra SSH
* Thêm đầu vào cloudflared
* Thêm các tùy chọn TUN `include_mac_address` và `exclude_mac_address`
* Thêm tùy chọn TLS `handshake_timeout`
* Thêm các tùy chọn `listen_port` và `accept_search_domain` cho Tailscale
* Giữ nguyên chú thích khi định dạng lại
* Xóa các [tính năng đã ngừng hỗ trợ](/deprecated/) theo thỏa thuận
* Ra mắt [sing-box cho máy tính](/clients/desktop/) trên Windows và Linux **31**
* Thêm bản phát hành cho iOS đã jailbreak **32**
* Apple/Android/Máy tính: Thêm tính năng tự động hoàn thành trong trình soạn thảo JSON, báo cáo mức tiêu thụ điện năng, mã hóa báo cáo khi xuất và cải tiến trình cập nhật
* Thêm các kênh phát hành beta, testing và oldstable cho gói Linux và Docker **33**
* Ngừng hỗ trợ go1.24 **34**
* Cập nhật quic-go lên v0.61.0
* Cập nhật gVisor lên 20260727.0
* Cập nhật Tailscale lên v1.102.1
* Cập nhật uTLS lên v1.8.7
* Cập nhật NaiveProxy lên v150.0.7871.63-2

**1**:

Các ứng dụng khách trên nền tảng Apple đã chuyển sang tài khoản nhà phát triển Apple mới. Ứng dụng khách iOS và tvOS đã có mặt trở lại trên App Store với tên sing-box MT. Người dùng phiên bản App Store trước đây (sing-box VT) cần cài đặt ứng dụng mới.

Do các hạn chế về quyền, SFM không còn được phân phối qua App Store trên macOS. Hãy sử dụng [phiên bản độc lập](/clients/apple/#tải-xuống-phiên-bản-độc-lập-cho-macos-download-macos-standalone-version). Phiên bản này không kế thừa hồ sơ và cài đặt từ ứng dụng trước. Xem [Di chuyển](/migration/#di-chuyển-dữ-liệu-ứng-dụng-khách-độc-lập-cho-macos-migrate-the-macos-standalone-client-data).

**2**:

Hai điểm cuối mới [Ứng dụng khách OpenVPN](/configuration/endpoint/openvpn-client/) và [Máy chủ OpenVPN](/configuration/endpoint/openvpn-server/) tương thích với các ứng dụng khách và máy chủ OpenVPN tiêu chuẩn. Cả hai hỗ trợ chế độ khóa tĩnh, các thuật toán mã hóa và băm cũ, kiểm tra chứng chỉ tương thích với OpenVPN cùng các tùy chọn đặt địa chỉ đường hầm, tính MSS, thiết lập cửa sổ chống phát lại, bộ định thời và thương lượng lại TLS. [Máy chủ DNS OpenVPN](/configuration/dns/server/openvpn/) mới sử dụng các tùy chọn DNS do máy chủ OpenVPN đẩy xuống. Bạn có thể xác thực tương tác cho máy khách qua các ứng dụng khách đồ họa của sing-box và [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Điểm cuối [Ứng dụng khách OpenConnect](/configuration/endpoint/openconnect/) mới hỗ trợ máy chủ VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure và Juniper Network Connect. Các tính năng bao gồm đăng nhập một lần (SSO) cho AnyConnect, sử dụng phiên xác thực hiện có, xác thực OIDC Bearer, nén dữ liệu AnyConnect và kiểm tra máy của Fortinet qua [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). [Máy chủ DNS OpenConnect](/configuration/dns/server/openconnect/) mới sử dụng các trình phân giải DNS phân tách do máy chủ đẩy xuống. Bạn có thể xác thực tương tác qua các ứng dụng khách đồ họa của sing-box và [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge cho rằng việc đóng mã nguồn và hạn chế phổ biến có thể giúp [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) tránh bị phát hiện, nhưng đến năm 2026 thì điều đó đã không còn khả thi. Snell vẫn có những ưu điểm mà các giao thức tạo lưu lượng trông ngẫu nhiên khác không có, như hỗ trợ ghép kênh với đầy đủ ngữ nghĩa TCP và đặc trưng lưu lượng đa dạng. Vì vậy, chúng tôi đã [triển khai giao thức này bằng Go](https://github.com/SagerNet/sing-snell) để tận dụng thiết kế sẵn có. Bản triển khai hỗ trợ mọi tính năng ngoại trừ proxy QUIC của v5, hoạt động sát với bản chính thức nhất có thể và có hiệu năng ít nhất là tương đương.

Xem [Đầu vào Snell](/configuration/inbound/snell/) và [Đầu ra Snell](/configuration/outbound/snell/).

**5**:

Dựa trên tính năng proxy ICMP được giới thiệu trong sing-box 1.13.0, giờ đây lưu lượng TCP và UDP từ các đầu vào lớp 3 (TUN, WireGuard và Tailscale) có thể được chuyển tiếp trực tiếp ở lớp 3 đến các điểm cuối WireGuard và Tailscale mà không cần chuyển đổi từ lớp 3 sang lớp 4.

Đầu ra [`bridge`](/configuration/outbound/bridge/) mới tương đương với `direct` ở lớp 3. Đầu ra này chuyển tiếp lưu lượng lớp 3 (TCP, UDP và ICMP) từ TUN hoặc các điểm cuối lớp 3 khác trực tiếp ra một giao diện mạng. Tính năng này cần đặc quyền và được hỗ trợ trên Linux, macOS, Windows (qua WinDivert), Android đã root và iOS đã jailbreak. Bạn cũng có thể dùng tính năng này với mục quy tắc định tuyến [`preferred_by`](/configuration/route/rule/#preferred_by).

Xem [Khớp trước](/configuration/shared/pre-match/).

**6**:

Tùy chọn mới [`network_namespaces`](/configuration/network-namespace/) định nghĩa các không gian tên mạng Linux cho đầu vào và đầu ra. Bạn có thể tham chiếu đến chúng bằng thẻ qua trường [`netns`](/configuration/inbound/tun/#netns) mới của TUN và các trường `netns` hiện có trong [Listen](/configuration/shared/listen/#netns) và [Dial](/configuration/shared/dial/#netns).

Loại [`unshare`](/configuration/network-namespace/unshare/) tạo không gian tên khi khởi động mà không cần quyền root. Khi chạy không có quyền root, sing-box có thể cung cấp TUN (bao gồm `auto_route` và `auto_redirect`) trong một không gian tên mà bạn có thể truy cập bằng `nsenter`.

**7**:

[Dịch vụ API sing-box](/configuration/service/api/) mới là máy chủ gRPC dùng để theo dõi và điều khiển phiên bản sing-box đang chạy. Dịch vụ cung cấp cùng giao diện mà các ứng dụng khách đồ họa dùng cục bộ, cho phép xem trạng thái dịch vụ và nhật ký, quản lý nhóm đầu ra (lựa chọn và kiểm tra URL), điều chỉnh chế độ Clash, theo dõi kết nối và sử dụng các công cụ như kiểm tra chất lượng mạng, kiểm tra STUN và thao tác với Tailscale. Tùy chọn [`dashboard`](/configuration/service/api/#dashboard) còn cho phép dịch vụ tải xuống, cập nhật và phục vụ [sing-box-dashboard](/configuration/service/api/#dashboard) trực tiếp qua cổng lắng nghe của mình.

Các ứng dụng khách đồ họa có thể điều khiển các phiên bản sing-box từ xa đang chạy dịch vụ API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) là ứng dụng khách web mới cho dịch vụ API, mang lại trải nghiệm gần như giống hệt ứng dụng khách đồ họa. Bạn có thể truy cập bản công khai tại <http://sing-box-dashboard.sagernet.org> (địa chỉ rút gọn là dash.sing-box.app).

**8**:

Lệnh `sing-box api` mới là ứng dụng khách dòng lệnh (CLI) cho [dịch vụ API](/configuration/service/api/), cung cấp các thao tác giống như trong ứng dụng khách đồ họa và Dashboard.

**9**:

Các dịch vụ mới [Máy chủ USB/IP](/configuration/service/usbip-server/) và [Ứng dụng khách USB/IP](/configuration/service/usbip-client/) cho phép xuất và nhập thiết bị USB qua giao thức [USB/IP](https://usbip.sourceforge.net/). Hai dịch vụ dựa trên [sing-usbip](https://github.com/SagerNet/sing-usbip), bổ sung khả năng cắm nóng và vẫn tương thích với USB/IP tiêu chuẩn. Trên Linux, Windows và macOS, bạn cần chạy CLI với đặc quyền nâng cao để xuất các thiết bị cục bộ đã chọn trong cấu hình (`provider: default`) (trên macOS còn cần bản dựng có CGO và phải tắt System Integrity Protection). Với `provider: dynamic`, ứng dụng khách đồ họa hoặc [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) sẽ cung cấp thiết bị qua dịch vụ API trong khi chạy.

**10**:

[Dịch vụ Hysteria Realm](/configuration/service/hysteria-realm/) mới giúp các bên kết nối với nhau khi vượt NAT bằng Hysteria2. Máy chủ Hysteria2 sau NAT đăng ký với realm qua trường [`realm`](/configuration/inbound/hysteria2/#realm) mới của đầu vào. Máy khách kết nối đến các máy chủ đó thông qua realm bằng trường [`realm`](/configuration/outbound/hysteria2/#realm) mới của đầu ra. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) giới hạn kết nối đến realm ở một phiên bản IP duy nhất, còn [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) duy trì ánh xạ cổng UDP trên cổng mạng cục bộ qua UPnP hoặc NAT-PMP.

**11**:

Kết nối của máy khách Hysteria2 hiện mô phỏng quá trình bắt tay QUIC của Chrome theo mặc định, khiến việc nhận diện lưu lượng qua dấu vân tay bắt tay khó hơn. Vì Chrome không công bố hỗ trợ Ed25519 nên quá trình bắt tay sẽ thất bại với máy chủ dùng chứng chỉ Ed25519. Xem [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Bổ sung [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) và kiểu làm rối lưu lượng QUIC mới `gecko` bên cạnh `salamander`, với hai tùy chọn cấu hình [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) và [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Các trường đối chiếu phản hồi ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) và [`response_extra`](/configuration/dns/rule/#response_extra)) dùng để đối chiếu phản hồi DNS đã được đánh giá. Trường mới [`match_response`](/configuration/dns/rule/#match_response) quyết định có sử dụng các trường này hay không. Hành động quy tắc DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) trước đó cung cấp dữ liệu cho chúng. Hành động [`respond`](/configuration/dns/rule_action/#respond) cũng có thể trả về trực tiếp phản hồi đã đánh giá.

`evaluate` có thể gán một `tag` cho mỗi phản hồi, cho phép lưu đồng thời nhiều phản hồi đã đánh giá và chọn giữa chúng bằng các quy tắc `match_response` có thẻ. Trường mới [`race`](/configuration/dns/rule_action/#race) cho phép đánh giá song song các quy tắc phụ thuộc vào phản hồi. Quy tắc khớp đầu tiên sẽ có hiệu lực và các truy vấn còn lại sẽ bị hủy. Tùy chọn `speculative` có thể khởi chạy truy vấn `evaluate` và `route` trong khi các quy tắc này vẫn đang chờ kết quả.

Các trường lọc địa chỉ cũ (`ip_cidr`, `ip_is_private` khi không có `match_response`) trong quy tắc DNS, tùy chọn `strategy` cũ của hành động quy tắc DNS và mục quy tắc DNS `rule_set_ip_cidr_accept_empty` cũ nay đều được đánh dấu là lỗi thời. Cả ba sẽ bị xóa trong sing-box 1.16.0. Xem [Di chuyển](/migration/#di-chuyển-các-trường-bộ-lọc-địa-chỉ-sang-khớp-phản-hồi-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` và `query_type` trong quy tắc DNS cùng với `query_type` trong các bộ quy tắc được tham chiếu hiện có hiệu lực mỗi lần đánh giá quy tắc DNS, kể cả khi đối chiếu trong quá trình phân giải tên miền nội bộ không chỉ định máy chủ DNS cụ thể (ví dụ như hành động quy tắc định tuyến `resolve` không đặt `server`). Việc kết hợp các trường này với bất kỳ trường DNS cũ nào đã được đánh dấu là lỗi thời ở mục **12** trong cùng một cấu hình DNS không còn được hỗ trợ và sẽ bị từ chối khi khởi động. Xem [Di chuyển](/migration/#thay-đổi-hành-vi-của-ip_version-và-query_type-trong-quy-tắc-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Cách đối chiếu bộ quy tắc từ trước đến nay được mô tả là đối chiếu gộp, tức là coi các trường của các quy tắc trong bộ như được gộp vào quy tắc tham chiếu đến bộ đó. Tuy nhiên, cách mô tả này chỉ trực quan khi bộ quy tắc chứa đúng một quy tắc `default` không có `invert`. Giờ đây, việc đối chiếu gộp chỉ áp dụng cho trường hợp này. Mọi bộ quy tắc khác được tham chiếu đều được đối chiếu như một `other field`, tức là chỉ cần một quy tắc trong bộ tự khớp là cả bộ khớp. Vì hành vi trước đây trong những trường hợp đã sửa thực chất chưa được định nghĩa, trái với trực giác và khó hiểu, chúng tôi không coi đây là thay đổi phá vỡ tính tương thích – ngoại trừ với những cấu hình từng hoạt động mà chính tác giả cũng không hiểu vì sao.

**15**:

Bộ nhớ đệm DNS lạc quan trả về ngay phản hồi đã hết hạn trong bộ nhớ đệm, đồng thời làm mới phản hồi trong nền, giúp giảm độ trễ ở các truy vấn lặp lại chậm nhất. Bạn có thể bật tính năng này bằng [`optimistic`](/configuration/dns/#optimistic) trong tùy chọn DNS và giữ lại bộ nhớ đệm qua các lần khởi động lại bằng tùy chọn tệp bộ nhớ đệm mới [`store_dns`](/configuration/experimental/cache-file/#store_dns). Các hành động quy tắc DNS và hành động quy tắc định tuyến `resolve` cũng có trường [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) để điều chỉnh cho từng truy vấn.

Tùy chọn DNS `independent_cache` và tùy chọn tệp bộ nhớ đệm `store_rdrc` (được thay thế bằng `store_dns`) đã được đánh dấu là lỗi thời. Cả hai sẽ bị xóa trong sing-box 1.16.0. Xem [Di chuyển](/migration/#di-chuyển-bộ-nhớ-đệm-dns-độc-lập-migrate-independent-dns-cache).

**16**:

Thêm [`dns.timeout`](/configuration/dns/#timeout), cho phép ghi đè theo từng truy vấn qua [hành động quy tắc DNS](/configuration/dns/rule_action/#timeout) và [hành động quy tắc định tuyến `resolve`](/configuration/route/rule_action/#timeout), đồng thời thêm trường `timeout` vào [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

[Máy chủ DNS mDNS](/configuration/dns/server/mdns/) mới gửi truy vấn qua multicast trên mạng cục bộ. [Máy chủ DNS cục bộ](/configuration/dns/server/local/) mặc định cũng phân giải `*.local.` và các vùng tra cứu ngược cho địa chỉ liên kết cục bộ IPv4/IPv6. Tùy chọn mới [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) dùng [trình phân giải thiết bị lân cận](/configuration/shared/neighbor/) để trả lời truy vấn tên máy chỉ có một nhãn.

Mục quy tắc DNS mới [`preferred_by`](/configuration/dns/rule/#preferred_by) khớp với các tên miền mà những máy chủ DNS trong danh sách coi là tên ưu tiên của mình. Các loại máy chủ được hỗ trợ gồm `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` và `resolved`.

**18**:

Thêm các mục quy tắc để đối chiếu thiết bị trong mạng LAN theo địa chỉ MAC và tên máy qua [phân giải thiết bị lân cận](/configuration/shared/neighbor/). Hỗ trợ trên Linux, macOS và trong ứng dụng khách đồ họa trên Android và macOS.

Xem [Quy tắc định tuyến](/configuration/route/rule/#source_mac_address) và [Quy tắc DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Thêm [`dns_mode`](/configuration/inbound/tun/#dns_mode) và [`dns_address`](/configuration/inbound/tun/#dns_address) cho đầu vào TUN. Chế độ mặc định `hijack` hiện thiết lập DNS của giao diện mạng bằng cơ chế gốc của nền tảng (`systemd-resolved` trên Linux, DNS riêng cho từng giao diện trên Windows và Apple) và thiết lập chuyển hướng truy vấn DNS ở cấp nền tảng (quy tắc `iproute2` trên Linux, DNAT của nftables khi bật `auto_redirect`, bộ lọc WFP trên Windows khi bật `strict_route`).

**20**:

Các trường [NAT UDP](/configuration/shared/udp-nat/) mới [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) và [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) dùng để cấu hình cách ánh xạ và lọc NAT cũng như số phiên NAT UDP tối đa cho đầu vào TUN, TProxy và điểm cuối WireGuard.

**21**:

Hành động `sniff` hiện dùng được khi khớp trước các kết nối UDP.

Xem [Khớp trước](/configuration/shared/pre-match/#sniff).

**22**:

Tùy chọn cấp cao nhất mới [`http_clients`](/configuration/shared/http-client/) định nghĩa các ứng dụng khách HTTP có thể dùng lại (bộ xử lý, phiên bản, trình kết nối, TLS, các tham số HTTP/2 và QUIC). Các thành phần gửi yêu cầu HTTP ra ngoài – bộ quy tắc từ xa, nhà cung cấp chứng chỉ ACME, Cloudflare Origin CA và `verify_client_url` của DERP – hiện nhận một đối tượng ứng dụng khách HTTP nội tuyến hoặc thẻ của một mục trong `http_clients`, thay cho các trường Dial và TLS trước đây được khai báo trực tiếp trong từng thành phần.

[`route.default_http_client`](/configuration/route/#default_http_client) chọn ứng dụng khách mặc định cho bộ quy tắc từ xa. Cơ chế dự phòng cũ (dùng đầu ra mặc định khi `http_clients` hoàn toàn trống) đã được đánh dấu là lỗi thời và sẽ bị xóa trong sing-box 1.16.0 cùng với tùy chọn `download_detour` cũ của bộ quy tắc từ xa.

**23**:

Các đầu ra dựa trên QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) và các ứng dụng khách HTTP chạy HTTP/2 hoặc HTTP/3 hiện dùng chung các tham số [HTTP/2](/configuration/shared/http2/) và [QUIC](/configuration/shared/quic/).

Các trường tinh chỉnh `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` và `disable_mtu_discovery` của Hysteria v1 đã được đánh dấu là lỗi thời và sẽ bị xóa trong sing-box 1.16.0.

**24**:

Các tùy chọn ACME nội tuyến trong TLS đã được đánh dấu là lỗi thời và được thay thế bằng hệ thống [nhà cung cấp chứng chỉ](/configuration/shared/certificate-provider/), được tham chiếu qua trường TLS mới [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Nhà cung cấp [ACME](/configuration/shared/certificate-provider/acme/) bổ sung các tùy chọn `account_key`, `key_type`, `profile` (bao gồm chứng chỉ cho địa chỉ IP) và `http_client`. Các nhà cung cấp [thử thách DNS-01](/configuration/shared/dns01_challenge/) có thêm các tùy chọn `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` và `override_domain`. Xem [Di chuyển](/migration/#di-chuyển-acme-nội-tuyến-sang-nhà-cung-cấp-chứng-chỉ-migrate-inline-acme-to-certificate-provider).

**25**:

Xem [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) và [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Thêm các trường [`spoof`](/configuration/shared/tls/#spoof) và [`spoof_method`](/configuration/shared/tls/#spoof_method) cho TLS đầu ra cùng các trường [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) cho hành động quy tắc định tuyến. Khi bật tính năng này, một ClientHello giả chứa SNI nằm trong danh sách cho phép sẽ được gửi trước quá trình bắt tay thực để đánh lừa các thiết bị trung gian lọc SNI. Cần có `CAP_NET_RAW` + `CAP_NET_ADMIN` hoặc quyền root trên Linux và macOS, quyền quản trị viên trên Windows (không hỗ trợ ARM64).

**27**:

Giá trị mới `windows` của trường [`engine`](/configuration/shared/tls/#engine) trong TLS đầu ra chuyển quá trình bắt tay TLS qua Schannel bằng SSPI trên Windows bản dựng 17763 trở lên.

Giá trị mới `apple` của trường `engine` trong TLS đầu ra chuyển quá trình bắt tay TLS qua `Network.framework`. Giá trị mới `apple` của [trường `engine` trong ứng dụng khách HTTP](/configuration/shared/http-client/#engine) chuyển yêu cầu HTTP qua `NSURLSession`.

**28**:

Trường mới [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) cho phép chạy máy chủ SSH của Tailscale trên cổng 22 của tailnet. ACL SSH trong bảng điều khiển quản trị Tailscale kiểm soát quyền truy cập.

Các điểm cuối [Tailscale](/configuration/endpoint/tailscale/) hiện cũng hỗ trợ [Taildrop](https://tailscale.com/kb/1106/taildrop). Tệp nhận được sẽ được lưu trong thư mục do [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) chỉ định. Bạn có thể gửi và quản lý tệp qua ứng dụng khách đồ họa, Dashboard hoặc lệnh `sing-box api`.

**29**:

sing-box hiện cung cấp [JSON Schema](/configuration/schema/) cho cấu hình, cho phép tự động hoàn thành và kiểm tra tính hợp lệ trong các trình soạn thảo tương thích. Bạn có thể chọn lược đồ được công bố cùng tài liệu bằng trường cấp cao nhất mới `$schema` hoặc dùng lệnh mới `sing-box schema` để tạo lược đồ phù hợp với tệp nhị phân hiện tại và các thẻ biên dịch của tệp đó.

**30**:

Trường [`tag`](/configuration/rule-set/#tag) của bộ quy tắc hiện nhận danh sách thẻ để định nghĩa cùng lúc nhiều bộ quy tắc dùng chung các tùy chọn khác. Từng thẻ sẽ được thay vào vị trí `{tag}` trong `path` hoặc `url`. Tùy chọn mới [`initial_path`](/configuration/rule-set/#initial_path) cung cấp nội dung ban đầu cho bộ quy tắc từ xa.

**31**:

Ứng dụng khách [sing-box cho máy tính](/clients/desktop/) mới mang lại trải nghiệm tương đương với các ứng dụng khách đồ họa tiêu chuẩn khác của sing-box, hỗ trợ Windows 10 trở lên (x64 / x86 / arm64) và Linux (x64 / arm64 / armv7l). Bạn có thể tải ứng dụng từ [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Ứng dụng khách [sing-box cho Apple](/clients/apple/) trên iOS có bản dựng mới dành cho thiết bị đã jailbreak, được phân phối dưới dạng gói `.deb` cho iOS 15.0 trở lên đã jailbreak theo phương thức rootless qua [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Khác với các bản dựng trên App Store và TestFlight, bản này có thể chạy [máy chủ SSH của Tailscale](/configuration/endpoint/tailscale/#ssh_server) trên thiết bị và hỗ trợ [đối chiếu tiến trình](/configuration/route/rule/#process_name) trong quy tắc định tuyến và DNS.

**33**:

Gói Linux và ảnh Docker hiện được phát hành trên bốn kênh gồm `sing-box` / `latest` (bản ổn định), `sing-box-beta` / `latest-beta` (bản phát hành trước của nhánh ổn định), `sing-box-testing` / `latest-testing` (nhánh thử nghiệm) và `sing-box-oldstable` / `latest-oldstable` (nhánh ổn định trước đó).

**34**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.25 để biên dịch sing-box 1.14.0.

#### 1.14.0-rc.5

* Sửa lỗi và cải tiến

#### 1.13.21

* Sửa lỗi và cải tiến

#### 1.14.0-rc.4

* Sửa lỗi và cải tiến

#### 1.13.20

* Sửa lỗi và cải tiến

#### 1.14.0-rc.2

* Chuyển các ứng dụng khách trên nền tảng Apple sang tài khoản nhà phát triển Apple mới **1**
* Sửa lỗi và cải tiến

**1**:

Ứng dụng khách độc lập trên macOS không kế thừa hồ sơ và cài đặt cũ. Xem [Di chuyển](/migration/#di-chuyển-dữ-liệu-ứng-dụng-khách-độc-lập-cho-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Sửa lỗi và cải tiến

#### 1.13.19

* Sửa lỗi và cải tiến

#### 1.14.0-beta.16

* Sửa lỗi và cải tiến

#### 1.14.0-beta.15

* Thêm lệnh `api` **1**
* Thêm hỗ trợ Taildrop **2**
* Thêm tùy chọn `listen_port` cho điểm cuối Tailscale
* Sửa lỗi và cải tiến

**1**:

Lệnh `sing-box api` mới là ứng dụng khách dòng lệnh (CLI) cho [dịch vụ API](/configuration/service/api/), cung cấp các thao tác giống như trong ứng dụng khách đồ họa và Dashboard.

**2**:

Các điểm cuối [Tailscale](/configuration/endpoint/tailscale/) hiện hỗ trợ [Taildrop](https://tailscale.com/kb/1106/taildrop), tính năng chia sẻ tệp của Tailscale. Tệp nhận được sẽ được lưu trong thư mục do tùy chọn mới [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) chỉ định (mặc định là `Taildrop`). Bạn có thể gửi và quản lý tệp qua ứng dụng khách đồ họa, Dashboard hoặc lệnh mới `sing-box api`.

#### 1.14.0-beta.14

* Sửa lỗi và cải tiến

#### 1.13.18

* Cập nhật naiveproxy lên v150.0.7871.63-1
* Sửa lỗi và cải tiến

#### 1.14.0-beta.10

* Sửa lỗi và cải tiến

#### 1.14.0-beta.7

* Thêm khả năng mô phỏng dấu vân tay QUIC của Chrome cho Hysteria2 **1**
* Cập nhật quic-go lên v0.61.0
* Cập nhật tailscale lên v1.102.1
* Cập nhật gvisor lên 20260727.0
* Sửa lỗi và cải tiến

**1**:

Kết nối của máy khách Hysteria2 hiện mô phỏng quá trình bắt tay QUIC của Chrome theo mặc định, khiến việc nhận diện lưu lượng qua dấu vân tay bắt tay khó hơn. Vì Chrome không công bố hỗ trợ Ed25519 nên quá trình bắt tay sẽ thất bại với máy chủ dùng chứng chỉ Ed25519. Xem [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Mặc định loại bỏ siêu dữ liệu của máy khách khỏi yêu cầu AnyTLS **1**
* Cập nhật naiveproxy lên v150.0.7871.63-1
* Sửa lỗi và cải tiến

**1**:

Chúng tôi phát hiện ứng dụng khách AnyTLS tải lên siêu dữ liệu mà **máy chủ nguồn mở không sử dụng**. Đã có báo cáo về việc các nhà cung cấp dùng dữ liệu này để lập hồ sơ và phân biệt đối xử với người dùng. Giờ đây, chúng tôi để trống dữ liệu này theo mặc định và cho phép bạn tùy chỉnh. Xem [Siêu dữ liệu của máy khách AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Mặc định loại bỏ siêu dữ liệu của máy khách khỏi yêu cầu AnyTLS **1**
* Sửa lỗi và cải tiến

**1**:

Chúng tôi phát hiện ứng dụng khách AnyTLS tải lên siêu dữ liệu mà **máy chủ nguồn mở không sử dụng**. Đã có báo cáo về việc các nhà cung cấp dùng dữ liệu này để lập hồ sơ và phân biệt đối xử với người dùng. Giờ đây, chúng tôi để trống dữ liệu này theo mặc định và cho phép bạn tùy chỉnh. Xem [Siêu dữ liệu của máy khách AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Sửa lỗi và cải tiến

#### 1.13.15

* Sửa lỗi và cải tiến

#### 1.14.0-beta.2

* Thêm hỗ trợ [JSON Schema](/configuration/schema/) **1**
* Sửa lỗi và cải tiến

**1**:

sing-box hiện cung cấp JSON Schema cho cấu hình, cho phép tự động hoàn thành và kiểm tra tính hợp lệ trong các trình soạn thảo tương thích. Bạn có thể chọn lược đồ được công bố cùng tài liệu bằng trường cấp cao nhất mới `$schema` hoặc dùng lệnh mới `sing-box schema` để tạo lược đồ phù hợp với tệp nhị phân hiện tại và các thẻ biên dịch của tệp đó.

Chúng tôi cũng đã cải thiện trải nghiệm soạn thảo JSON trong ứng dụng khách đồ họa trên macOS, Android, Windows và Linux, đồng thời bổ sung tính năng tự động hoàn thành dựa trên lược đồ.

#### 1.14.0-beta.1

* Làm rõ và sửa cách đối chiếu bộ quy tắc trong các trường hợp chưa được định nghĩa **1**
* Thêm hỗ trợ đánh giá song song các phản hồi DNS **2**
* Sửa lỗi và cải tiến

**1**:

Cách đối chiếu bộ quy tắc từ trước đến nay được mô tả là đối chiếu gộp, tức là coi các trường của các quy tắc trong bộ như được gộp vào quy tắc tham chiếu đến bộ đó. Tuy nhiên, cách mô tả này chỉ trực quan khi bộ quy tắc chứa đúng một quy tắc `default` không có `invert`. Giờ đây, việc đối chiếu gộp chỉ áp dụng cho trường hợp này. Mọi bộ quy tắc khác được tham chiếu đều được đối chiếu như một `other field`, tức là chỉ cần một quy tắc trong bộ tự khớp là cả bộ khớp. Vì hành vi trước đây trong những trường hợp đã sửa thực chất chưa được định nghĩa, trái với trực giác và khó hiểu, chúng tôi không coi đây là thay đổi phá vỡ tính tương thích – ngoại trừ với những cấu hình từng hoạt động mà chính tác giả cũng không hiểu vì sao.

**2**:

Hành động [`evaluate`](/configuration/dns/rule_action/#evaluate) hiện có thể gán một `tag` cho mỗi phản hồi, cho phép lưu đồng thời nhiều phản hồi đã đánh giá và chọn giữa chúng bằng các quy tắc [`match_response`](/configuration/dns/rule/#match_response) có thẻ. Trường mới [`race`](/configuration/dns/rule_action/#race) cho phép đánh giá song song các quy tắc phụ thuộc vào phản hồi. Quy tắc khớp đầu tiên sẽ có hiệu lực và các truy vấn còn lại sẽ bị hủy. Tùy chọn mới `speculative` có thể khởi chạy truy vấn `evaluate` và `route` trong khi các quy tắc này vẫn đang chờ kết quả, giúp giảm độ trễ nhưng có thể tạo ra những truy vấn không dùng đến.

#### 1.14.0-alpha.50

* Cải thiện khả năng tương tác của OpenVPN **1**
* Cải thiện khả năng tương tác của OpenConnect **2**
* Thêm hỗ trợ kiểm tra máy của Fortinet **3**
* Sửa lỗi và cải tiến

**1**:

Ứng dụng khách và máy chủ OpenVPN hiện tương thích với nhiều hệ thống đang hoạt động hơn nhờ chế độ khóa tĩnh, hỗ trợ thêm các thuật toán mã hóa và băm cũ cùng các phép kiểm tra tương thích với OpenVPN về mục đích của chứng chỉ, cách sử dụng khóa, cách sử dụng khóa mở rộng và hồ sơ chứng chỉ. Cả hai cũng hỗ trợ thêm các tùy chọn OpenVPN về địa chỉ đường hầm, cách tính MSS, cửa sổ chống phát lại, bộ định thời và thương lượng lại TLS. [Máy chủ DNS OpenVPN](/configuration/dns/server/openvpn/) mới dùng được cả tùy chọn DNS mới và cũ do máy chủ OpenVPN đẩy xuống. Máy chủ sing-box có thể đẩy xuống cả hai dạng.

**2**:

Ứng dụng khách OpenConnect hiện hỗ trợ phiên xác thực sẵn có, xác thực OIDC Bearer, các trường bổ sung về nền tảng và danh tính thiết bị di động AnyConnect, nén dữ liệu AnyConnect cùng các tùy chọn điều chỉnh MTU, thời gian DPD và kết nối lại, duy trì kết nối TCP, thiết lập độ tin cậy TLS và ghim chứng chỉ. [Máy chủ DNS OpenConnect](/configuration/dns/server/openconnect/) mới dùng được các trình phân giải DNS phân tách do máy chủ đẩy xuống và cả trình phân giải chung nếu bật tùy chọn tương ứng.

**3**:

Điểm cuối [Ứng dụng khách OpenConnect](/configuration/endpoint/openconnect/) hiện có thể gửi kết quả kiểm tra máy của Fortinet bằng tùy chọn mới [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Thêm hỗ trợ SSO cho AnyConnect **1**
* Hỗ trợ Linux cho [ứng dụng khách trên máy tính](/clients/desktop/) **2**
* Sửa lỗi và cải tiến

**1**:

Điểm cuối [Ứng dụng khách OpenConnect](/configuration/endpoint/openconnect/) hiện hỗ trợ xác thực SSO (đăng nhập một lần) cho máy chủ Cisco AnyConnect qua các ứng dụng khách đồ họa của sing-box.

**2**:

Bạn hiện có thể tải ứng dụng khách [sing-box cho máy tính](/clients/desktop/) dành cho Linux (x64 / arm64 / armv7l) từ [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Thêm hỗ trợ ứng dụng khách và máy chủ OpenVPN **1**
* Thêm hỗ trợ ứng dụng khách OpenConnect **2**
* Sửa lỗi và cải tiến

**1**:

Hai điểm cuối mới [Ứng dụng khách OpenVPN](/configuration/endpoint/openvpn-client/) và [Máy chủ OpenVPN](/configuration/endpoint/openvpn-server/) tương thích với các ứng dụng khách và máy chủ OpenVPN tiêu chuẩn. Bạn có thể xác thực tương tác cho máy khách qua các ứng dụng khách đồ họa của sing-box và [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Điểm cuối [Ứng dụng khách OpenConnect](/configuration/endpoint/openconnect/) mới hỗ trợ máy chủ VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure và Juniper Network Connect. Bạn có thể xác thực tương tác qua các ứng dụng khách đồ họa của sing-box và [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Hỗ trợ nhiều thẻ cho bộ quy tắc **1**
* Thêm các tùy chọn NAT UDP mới **2**
* Sửa lỗi và cải tiến

**1**:

Trường [`tag`](/configuration/rule-set/#tag) của bộ quy tắc hiện nhận danh sách thẻ để định nghĩa cùng lúc nhiều bộ quy tắc dùng chung các tùy chọn khác. Từng thẻ sẽ được thay vào vị trí `{tag}` trong `path` hoặc `url`.

**2**:

Các trường [NAT UDP](/configuration/shared/udp-nat/) mới [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) và [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) dùng để cấu hình cách ánh xạ và lọc NAT cũng như số phiên NAT UDP tối đa cho đầu vào TUN, TProxy và điểm cuối WireGuard.

#### 1.14.0-alpha.45

* Cải tiến ứng dụng khách trên Windows **1**
* Sửa lỗi và cải tiến

**1**:

[Ứng dụng khách Windows](/clients/desktop/) hiện có trình cập nhật, hỗ trợ chia sẻ tệp hồ sơ sing-box và tệp JSON bằng tính năng chia sẻ gốc của Windows và đã sửa lỗi thiết bị đầu cuối SSH của Tailscale. Trong ứng dụng khách đồ họa, [máy chủ SSH của Tailscale](/configuration/endpoint/tailscale/#ssh_server) hiện có thể mở phiên cho bất kỳ người dùng cục bộ nào. Ứng dụng khách dòng lệnh vẫn chỉ hỗ trợ người dùng chạy sing-box. Ngoài ra, các cấu hình sử dụng đặc quyền không liên quan đến mạng hiện bị từ chối theo mặc định. Bạn có thể cho phép chúng bằng chế độ không an toàn.

#### 1.14.0-alpha.44

* Ra mắt [ứng dụng khách Windows mới](/clients/desktop/) của chúng tôi **1**
* Sửa lỗi và cải tiến

**1**:

[Ứng dụng khách Windows](/clients/desktop/) mới mang lại trải nghiệm tương đương với các ứng dụng khách đồ họa tiêu chuẩn khác của sing-box, hỗ trợ Windows 10 trở lên (x64 / x86 / arm64). Bạn có thể tải bộ cài đặt từ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Thêm hỗ trợ không gian tên mạng **1**
* Sửa lỗi và cải tiến

**1**:

Tùy chọn mới [`network_namespaces`](/configuration/network-namespace/) định nghĩa các không gian tên mạng Linux cho đầu vào và đầu ra. Bạn có thể tham chiếu đến chúng bằng thẻ qua trường [`netns`](/configuration/inbound/tun/#netns) mới của TUN và các trường `netns` hiện có trong [Listen](/configuration/shared/listen/#netns) và [Dial](/configuration/shared/dial/#netns).

Loại [`unshare`](/configuration/network-namespace/unshare/) tạo không gian tên khi khởi động mà không cần quyền root. Khi chạy không có quyền root, sing-box có thể cung cấp TUN (bao gồm `auto_route` và `auto_redirect`) trong một không gian tên mà bạn có thể truy cập bằng `nsenter`.

#### 1.14.0-alpha.42

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.41

* Thêm hỗ trợ bridge trên Windows **1**
* Hỗ trợ `preferred_by` cho bridge **2**
* Thêm tùy chọn giới hạn phiên bản IP cho realm của Hysteria2 **3**
* Thêm tính năng ánh xạ cổng cho realm của Hysteria2 **4**
* Sửa lỗi và cải tiến

**1**:

Đầu ra [`bridge`](/configuration/outbound/bridge/) hiện hỗ trợ Windows thông qua WinDivert và cần quyền quản trị viên.

**2**:

Đầu ra [`bridge`](/configuration/outbound/bridge/) hiện dùng được với mục quy tắc định tuyến [`preferred_by`](/configuration/route/rule/#preferred_by). Nên dùng `preferred_by` làm điều kiện trong quy tắc `route` vì mục này chỉ có hiệu lực trong giai đoạn [khớp trước](/configuration/shared/pre-match/) và loại trừ các địa chỉ cục bộ không thể định tuyến.

**3**:

Trường [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) mới của đầu vào và đầu ra giới hạn các kết nối realm (STUN, đục lỗ NAT và đường truyền QUIC được thiết lập sau đó) ở một phiên bản IP duy nhất.

**4**:

Trường [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mới của đầu vào và đầu ra duy trì ánh xạ cổng UDP trên cổng mạng cục bộ qua UPnP hoặc NAT-PMP, giúp đục lỗ NAT ổn định hơn khi ở sau các cổng mạng hỗ trợ tính năng này.

#### 1.14.0-alpha.40

* Thêm đầu ra bridge **1**
* Sửa lỗi và cải tiến

**1**:

Đầu ra `bridge` mới tương đương với `direct` ở lớp 3. Đầu ra này chuyển tiếp lưu lượng lớp 3 (TCP, UDP và ICMP) từ TUN hoặc các điểm cuối lớp 3 khác trực tiếp ra một giao diện mạng mà không cần chuyển đổi từ lớp 3 sang lớp 4. Tính năng này cần đặc quyền và được hỗ trợ trên Linux, macOS, Android đã root và iOS đã jailbreak.

Xem [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Thêm hỗ trợ chuyển tiếp ở lớp 3 **1**
* Sửa lỗi và cải tiến

**1**:

Dựa trên tính năng proxy ICMP được giới thiệu trong sing-box 1.13.0, giờ đây lưu lượng TCP và UDP từ các đầu vào lớp 3 (TUN, WireGuard và Tailscale) có thể được chuyển tiếp trực tiếp ở lớp 3 đến các điểm cuối WireGuard và Tailscale mà không cần chuyển đổi từ lớp 3 sang lớp 4.

Xem [Khớp trước](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Thêm hỗ trợ giao thức Snell **1**
* Sửa lỗi và cải tiến

**1**:

Surge cho rằng việc đóng mã nguồn và hạn chế phổ biến có thể giúp [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) tránh bị phát hiện, nhưng đến năm 2026 thì điều đó đã không còn khả thi. Snell vẫn có những ưu điểm mà các giao thức tạo lưu lượng trông ngẫu nhiên khác không có, như hỗ trợ ghép kênh với đầy đủ ngữ nghĩa TCP và đặc trưng lưu lượng đa dạng. Vì vậy, chúng tôi đã [triển khai giao thức này bằng Go](https://github.com/SagerNet/sing-snell) để tận dụng thiết kế sẵn có. Bản triển khai hỗ trợ mọi tính năng ngoại trừ proxy QUIC của v5, hoạt động sát với bản chính thức nhất có thể và có hiệu năng ít nhất là tương đương.

Xem [Đầu vào Snell](/configuration/inbound/snell/) và [Đầu ra Snell](/configuration/outbound/snell/).

#### 1.13.14

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.33

* Thêm bản phát hành cho iOS đã jailbreak **1**
* Sửa lỗi và cải tiến

**1**:

Ứng dụng khách [sing-box cho Apple](/clients/apple/) trên iOS có bản dựng mới dành cho thiết bị đã jailbreak, được phân phối dưới dạng gói `.deb` cho iOS 15.0 trở lên đã jailbreak theo phương thức rootless qua [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Khác với các bản dựng trên App Store và TestFlight, bản này có thể chạy [máy chủ SSH của Tailscale](/configuration/endpoint/tailscale/#ssh_server) trên thiết bị và hỗ trợ [đối chiếu tiến trình](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`, v.v.) trong quy tắc định tuyến và DNS.

#### 1.14.0-alpha.32

* Thêm hỗ trợ Dashboard cho dịch vụ API **1**
* Thêm dịch vụ USB/IP **2**
* Sửa lỗi và cải tiến

**1**:

[Dịch vụ API sing-box](/configuration/service/api/) hiện có thể tải xuống, cập nhật và phục vụ [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) trực tiếp qua cổng lắng nghe của mình bằng tùy chọn mới [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Các dịch vụ mới [Máy chủ USB/IP](/configuration/service/usbip-server/) và [Ứng dụng khách USB/IP](/configuration/service/usbip-client/) cho phép xuất và nhập thiết bị USB qua giao thức [USB/IP](https://usbip.sourceforge.net/). Hai dịch vụ dựa trên [sing-usbip](https://github.com/SagerNet/sing-usbip), bổ sung khả năng cắm nóng và vẫn tương thích với USB/IP tiêu chuẩn. Trên Linux, Windows và macOS, bạn cần chạy CLI với đặc quyền nâng cao để xuất các thiết bị cục bộ đã chọn trong cấu hình (`provider: default`) (trên macOS còn cần bản dựng có CGO và phải tắt System Integrity Protection). Với `provider: dynamic`, ứng dụng khách đồ họa trên macOS và Android hoặc [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) sẽ cung cấp thiết bị qua dịch vụ API trong khi chạy.

#### 1.14.0-alpha.31

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.30

* Ra mắt dịch vụ API sing-box **1**
* Apple/Android: Ra mắt tính năng điều khiển từ xa **2**
* Ra mắt sing-box Dashboard **3**
* Sửa lỗi và cải tiến

**1**:

[Dịch vụ API sing-box](/configuration/service/api/) mới là máy chủ gRPC dùng để theo dõi và điều khiển phiên bản sing-box đang chạy. Dịch vụ cung cấp cùng giao diện mà các ứng dụng khách đồ họa dùng cục bộ, cho phép xem trạng thái dịch vụ và nhật ký, quản lý nhóm đầu ra (lựa chọn và kiểm tra URL), điều chỉnh chế độ Clash, theo dõi kết nối và sử dụng các công cụ như kiểm tra chất lượng mạng, kiểm tra STUN và thao tác với Tailscale.

**2**:

Các ứng dụng khách đồ họa cho nền tảng Apple và Android hiện có thể điều khiển các phiên bản sing-box từ xa đang chạy dịch vụ API. Bạn có thể quản lý máy chủ từ xa (URL và mã bí mật) trong phần cài đặt, sau đó chuyển giữa dịch vụ cục bộ và các phiên bản từ xa trên các trang tổng quan, nhật ký, kết nối, nhóm và công cụ.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) là ứng dụng khách web mới cho dịch vụ API, mang lại trải nghiệm gần như giống hệt ứng dụng khách đồ họa. Bạn có thể truy cập bản công khai tại <http://sing-box-dashboard.sagernet.org> (địa chỉ rút gọn là dash.sing-box.app).

#### 1.14.0-alpha.29

* Sửa lỗi và cải tiến

#### 1.13.13

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.27

* Thêm máy chủ SSH của Tailscale **1**
* Sửa lỗi và cải tiến

**1**:

Thêm trường [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) cho điểm cuối [Tailscale](/configuration/endpoint/tailscale/) để chạy máy chủ SSH của Tailscale trên cổng 22 của tailnet. ACL SSH trong bảng điều khiển quản trị Tailscale kiểm soát quyền truy cập và ánh xạ từng kết nối đến một người dùng cục bộ (cách hoạt động tùy theo nền tảng, hiện chưa hỗ trợ iOS và tvOS). Giá trị có thể là `true` (tương đương `{ "enabled": true }`) hoặc một đối tượng có thêm các thiết lập [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) và [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Thêm cơ chế làm rối gecko cho Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

Bên cạnh `salamander` hiện có, bổ sung `gecko` làm kiểu làm rối lưu lượng QUIC mới cho [đầu vào Hysteria2](/configuration/inbound/hysteria2/#obfstype) và [đầu ra](/configuration/outbound/hysteria2/#obfstype). Gecko hỗ trợ cấu hình các trường [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (mặc định 512) và [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (mặc định 1200).

#### 1.14.0-alpha.25

* Hủy việc đánh dấu các trường Dial của điểm cuối Tailscale là lỗi thời và xóa `control_http_client` **1**
* Sửa lỗi và cải tiến

**1**:

Xóa trường `control_http_client` trên điểm cuối [Tailscale](/configuration/endpoint/tailscale/) được giới thiệu trong `1.14.0-alpha.13` và hủy việc đánh dấu [các trường Dial](/configuration/endpoint/tailscale/#trường-dial-dial-fields) là lỗi thời.

#### 1.13.12

* Cập nhật naiveproxy lên v148.0.7778.96-1
* Sửa lỗi và cải tiến

#### 1.14.0-alpha.22

* Thêm dịch vụ Hysteria Realm và hỗ trợ vượt NAT cho Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

[Dịch vụ Hysteria Realm](/configuration/service/hysteria-realm/) mới giúp các bên kết nối với nhau khi vượt NAT bằng Hysteria2. Máy chủ Hysteria2 sau NAT đăng ký với realm qua trường [`realm`](/configuration/inbound/hysteria2/#realm) mới của đầu vào. Máy khách kết nối đến các máy chủ đó thông qua realm bằng trường [`realm`](/configuration/outbound/hysteria2/#realm) mới của đầu ra.

#### 1.14.0-alpha.21

* Cho phép tùy chỉnh chế độ DNS của TUN và mặc định chuyển hướng DNS của giao diện mạng **1**
* Thêm máy chủ DNS mDNS **2**
* Thêm mục quy tắc DNS `preferred_by` **3**
* Thêm tính năng phân giải tên máy dựa trên thiết bị lân cận cho máy chủ DNS cục bộ **4**
* Cập nhật NaiveProxy lên 148.0.7778.96-1
* Thêm các phương thức giả mạo TLS và hỗ trợ trong hành động quy tắc định tuyến **5**
* Sửa lỗi và cải tiến

**1**:

Thêm [`dns_mode`](/configuration/inbound/tun/#dns_mode) và [`dns_address`](/configuration/inbound/tun/#dns_address) cho đầu vào TUN. Chế độ mặc định `hijack` hiện thiết lập DNS của giao diện mạng bằng cơ chế gốc của nền tảng (`systemd-resolved` trên Linux, DNS riêng cho từng giao diện trên Windows và Apple) và thiết lập chuyển hướng truy vấn DNS ở cấp nền tảng (quy tắc `iproute2` trên Linux, DNAT của nftables khi bật `auto_redirect`, bộ lọc WFP trên Windows khi bật `strict_route`).

**2**:

[Máy chủ DNS mDNS](/configuration/dns/server/mdns/) mới gửi truy vấn qua multicast trên mạng cục bộ. [Máy chủ DNS cục bộ](/configuration/dns/server/local/) mặc định cũng phân giải `*.local.` và các vùng tra cứu ngược cho địa chỉ liên kết cục bộ IPv4/IPv6.

**3**:

Mục quy tắc DNS mới [`preferred_by`](/configuration/dns/rule/#preferred_by) khớp với các tên miền mà những máy chủ DNS trong danh sách coi là tên ưu tiên của mình. Các loại máy chủ được hỗ trợ gồm `hosts`, `local`, `mdns`, `tailscale` và `resolved`. Các trang ví dụ về [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) và [Resolved](/configuration/dns/server/resolved/) đã được cập nhật để dùng mục quy tắc này thay cho tổ hợp `evaluate` + `ip_accept_any` + `respond` trước đây.

**4**:

Thêm [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) cho máy chủ DNS cục bộ. Với các hậu tố trong danh sách (mỗi hậu tố bắt đầu bằng `.`), [trình phân giải thiết bị lân cận](/configuration/shared/neighbor/) sẽ trả lời truy vấn A/AAAA cho tên máy một nhãn có các hậu tố đó thay cho máy chủ thượng nguồn (ví dụ `[".", ".lan"]`).

**5**:

Thêm các [phương thức giả mạo](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` và `wrong-timestamp`, đồng thời thêm [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) cho hành động quy tắc định tuyến để giả mạo TLS theo từng quy tắc mà không cần thiết lập TLS đầu ra.

#### 1.14.0-alpha.20

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.19

* Giữ nguyên chú thích khi định dạng lại
* Thêm tùy chọn thuật toán mã hóa, MAC và trao đổi khóa cho đầu ra SSH **1**
* Thêm các tùy chọn thời gian chờ truy vấn DNS **2**
* Sửa lỗi và cải tiến

**1**:

Xem [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Thêm [`dns.timeout`](/configuration/dns/#timeout), cho phép ghi đè theo từng truy vấn qua [hành động quy tắc DNS](/configuration/dns/rule_action/#timeout) và [hành động quy tắc định tuyến `resolve`](/configuration/route/rule_action/#timeout), đồng thời thêm trường `timeout` vào [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Thêm bộ xử lý TLS của Windows **1**
* Sửa lỗi và cải tiến

**1**:

Giá trị mới `windows` của trường [`engine`](/configuration/shared/tls/#engine) trong TLS đầu ra chuyển quá trình bắt tay TLS qua Schannel bằng SSPI. Chỉ có trên Windows bản dựng 17763 trở lên (Windows 10 phiên bản 1809, Windows Server 2019 hoặc mới hơn). Chỉ có thể thương lượng TLS 1.3 trên Windows 11, Windows Server 2022 trở lên.

#### 1.13.11

* Sửa lỗi tìm kiếm tiến trình xuất hiện từ 1.13.9
* Sửa lỗi và cải tiến

#### 1.14.0-alpha.16

* Hỗ trợ hồ sơ ACME cho chứng chỉ địa chỉ IP **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Nhà cung cấp chứng chỉ ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Sửa lỗi tìm kiếm tiến trình xuất hiện từ 1.13.9

#### 1.14.0-alpha.15

* Thêm hỗ trợ miền tìm kiếm cho DNS của Tailscale **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Máy chủ DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.13

* Thống nhất cách triển khai ứng dụng khách HTTP **1**
* Thêm bộ xử lý HTTP và TLS của Apple **2**
* Thống nhất các tham số HTTP/2 và QUIC **3**
* Thêm tính năng giả mạo TLS **4**
* Sửa lỗi và cải tiến

**1**:

Tùy chọn cấp cao nhất mới [`http_clients`](/configuration/shared/http-client/) định nghĩa các ứng dụng khách HTTP có thể dùng lại (bộ xử lý, phiên bản, trình kết nối, TLS, các tham số HTTP/2 và QUIC). Các thành phần gửi yêu cầu HTTP ra ngoài – bộ quy tắc từ xa, nhà cung cấp chứng chỉ ACME, Cloudflare Origin CA, `verify_client_url` của DERP và `control_http_client` của Tailscale – hiện nhận một đối tượng ứng dụng khách HTTP nội tuyến hoặc thẻ của một mục trong `http_clients`, thay cho các trường Dial và TLS trước đây được khai báo trực tiếp trong từng thành phần.

[`route.default_http_client`](/configuration/route/#default_http_client) chọn ứng dụng khách HTTP mặc định cho bộ quy tắc từ xa. Nếu để trống, mục đầu tiên trong `http_clients` sẽ được dùng. Cơ chế dự phòng cũ (dùng đầu ra mặc định khi `http_clients` hoàn toàn trống) đã được đánh dấu là lỗi thời và sẽ bị xóa trong sing-box 1.16.0 cùng với tùy chọn `download_detour` cũ của bộ quy tắc từ xa và các trường Dial cũ của điểm cuối Tailscale.

**2**:

Bộ xử lý mới `apple` có mặt ở hai vị trí độc lập trên các nền tảng Apple:

* [Trường `engine` của ứng dụng khách HTTP](/configuration/shared/http-client/#engine) – chuyển yêu cầu HTTP qua `NSURLSession`.
* Trường [`engine`](/configuration/shared/tls/#engine) của TLS đầu ra – chuyển quá trình bắt tay TLS qua `Network.framework` cho các kết nối TLS trực tiếp của máy khách qua TCP.

Cả hai bộ xử lý đều có những hạn chế tùy theo nền tảng, được nêu trong tài liệu của từng trường.

**3**:

Các đầu ra dựa trên QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) và các ứng dụng khách HTTP chạy HTTP/2 hoặc HTTP/3 hiện dùng chung các tham số [HTTP/2](/configuration/shared/http2/) và [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`).

Các trường tinh chỉnh `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` và `disable_mtu_discovery` của Hysteria v1 đã được đánh dấu là lỗi thời và sẽ bị xóa trong sing-box 1.16.0.

**4**:

Thêm các trường [`spoof`](/configuration/shared/tls/#spoof) và [`spoof_method`](/configuration/shared/tls/#spoof_method) cho TLS đầu ra. Khi bật tính năng này, một ClientHello giả chứa SNI nằm trong danh sách cho phép sẽ được gửi trước quá trình bắt tay thực để đánh lừa các thiết bị trung gian lọc SNI. Cần có `CAP_NET_RAW` + `CAP_NET_ADMIN` hoặc quyền root trên Linux và macOS, quyền quản trị viên trên Windows (không hỗ trợ ARM64). Không chấp nhận tên máy chủ ở dạng địa chỉ IP.

#### 1.14.0-alpha.12

* Sửa lỗi để máy chủ DNS fake-ip trả về SUCCESS khi chưa cấu hình loại địa chỉ
* Sửa lỗi và cải tiến

#### 1.13.8

* Cập nhật naiveproxy lên v147.0.7727.49-1
* Sửa lỗi để máy chủ DNS fake-ip trả về SUCCESS khi chưa cấu hình loại địa chỉ
* Sửa lỗi và cải tiến

#### 1.14.0-alpha.11

* Thêm bộ nhớ đệm DNS lạc quan **1**
* Cập nhật NaiveProxy lên 147.0.7727.49
* Sửa lỗi và cải tiến

**1**:

Bộ nhớ đệm DNS lạc quan trả về ngay phản hồi đã hết hạn trong bộ nhớ đệm, đồng thời làm mới phản hồi trong nền, giúp giảm độ trễ ở các truy vấn lặp lại chậm nhất. Bạn có thể bật tính năng này bằng [`optimistic`](/configuration/dns/#optimistic) trong tùy chọn DNS và giữ lại bộ nhớ đệm qua các lần khởi động lại bằng tùy chọn tệp bộ nhớ đệm mới [`store_dns`](/configuration/experimental/cache-file/#store_dns). Các hành động quy tắc DNS và hành động quy tắc định tuyến `resolve` cũng có trường [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) để điều chỉnh cho từng truy vấn.

Tùy chọn DNS `independent_cache` và tùy chọn tệp bộ nhớ đệm `store_rdrc` (được thay thế bằng `store_dns`) đã được đánh dấu là lỗi thời. Cả hai sẽ bị xóa trong sing-box 1.16.0. Xem [Di chuyển](/migration/#di-chuyển-bộ-nhớ-đệm-dns-độc-lập-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Thêm hành động quy tắc DNS `evaluate` và các trường đối chiếu phản hồi **1**
* `ip_version` và `query_type` hiện cũng có hiệu lực khi tra cứu DNS nội bộ **2**
* Thêm mục `package_name_regex` cho quy tắc định tuyến, quy tắc DNS và quy tắc không đầu **3**
* Thêm đầu vào cloudflared **4**
* Sửa lỗi và cải tiến

**1**:

Các trường đối chiếu phản hồi ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) và [`response_extra`](/configuration/dns/rule/#response_extra)) dùng để đối chiếu phản hồi DNS đã được đánh giá. Trường mới [`match_response`](/configuration/dns/rule/#match_response) quyết định có sử dụng các trường này hay không. Hành động quy tắc DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) trước đó cung cấp dữ liệu cho chúng. Hành động [`respond`](/configuration/dns/rule_action/#respond) cũng có thể trả về trực tiếp phản hồi đã đánh giá.

Các trường lọc địa chỉ cũ (`ip_cidr`, `ip_is_private` khi không có `match_response`) trong quy tắc DNS, tùy chọn `strategy` cũ của hành động quy tắc DNS và mục quy tắc DNS `rule_set_ip_cidr_accept_empty` cũ nay đều được đánh dấu là lỗi thời. Cả ba sẽ bị xóa trong sing-box 1.16.0. Xem [Di chuyển](/migration/#di-chuyển-các-trường-bộ-lọc-địa-chỉ-sang-khớp-phản-hồi-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` và `query_type` trong quy tắc DNS cùng với `query_type` trong các bộ quy tắc được tham chiếu hiện có hiệu lực mỗi lần đánh giá quy tắc DNS, kể cả khi đối chiếu trong quá trình phân giải tên miền nội bộ không chỉ định máy chủ DNS cụ thể (ví dụ như hành động quy tắc định tuyến `resolve` không đặt `server`). Việc kết hợp các trường này với bất kỳ trường DNS cũ nào đã được đánh dấu là lỗi thời ở mục **1** trong cùng một cấu hình DNS không còn được hỗ trợ và sẽ bị từ chối khi khởi động. Xem [Di chuyển](/migration/#thay-đổi-hành-vi-của-ip_version-và-query_type-trong-quy-tắc-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Xem [Quy tắc định tuyến](/configuration/route/rule/#package_name_regex), [Quy tắc DNS](/configuration/dns/rule/#package_name_regex) và [Quy tắc không đầu](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Xem [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Sửa lỗi và cải tiến

#### 1.13.6

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.8

* Thêm cấu hình BBR và khoảng thời gian đổi cổng ngẫu nhiên cho Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Đầu vào Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) và [Đầu ra Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.7

* Sửa lỗi và cải tiến

#### 1.13.4

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.4

* Tái cấu trúc phần hỗ trợ ACME để dùng hệ thống nhà cung cấp chứng chỉ **1**
* Thêm nhà cung cấp chứng chỉ Cloudflare Origin CA **2**
* Thêm nhà cung cấp chứng chỉ Tailscale **3**
* Sửa lỗi và cải tiến

**1**:

Xem [Nhà cung cấp chứng chỉ](/configuration/shared/certificate-provider/) và [Di chuyển](/migration/#di-chuyển-acme-nội-tuyến-sang-nhà-cung-cấp-chứng-chỉ-migrate-inline-acme-to-certificate-provider).

**2**:

Xem [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Xem [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Bổ sung các gói APK cho OpenWrt và Alpine vào bản phát hành **1**
* Bổ sung khả năng chạy trên macOS 10.13 High Sierra **2**
* Dịch vụ OCM: Thêm hỗ trợ WebSocket cho Responses API **3**
* Sửa lỗi và cải tiến

**1**:

Tệp APK cho Alpine có `linux` trong tên tệp để phân biệt với APK cho OpenWrt có tiền tố `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Các tệp nhị phân cho macOS cũ (có hậu tố `-legacy-macos-10.13`) hiện hỗ trợ macOS 10.13 High Sierra và được biên dịch bằng Go 1.25 với các bản vá từ [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Xem [OCM](/configuration/service/ocm).

#### 1.12.24

* Sửa lỗi và cải tiến

#### 1.14.0-alpha.2

* Bổ sung các gói APK cho OpenWrt và Alpine vào bản phát hành **1**
* Bổ sung khả năng chạy trên macOS 10.13 High Sierra **2**
* Dịch vụ OCM: Thêm hỗ trợ WebSocket cho Responses API **3**
* Sửa lỗi và cải tiến

**1**:

Tệp APK cho Alpine có `linux` trong tên tệp để phân biệt với APK cho OpenWrt có tiền tố `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Các tệp nhị phân cho macOS cũ (có hậu tố `-legacy-macos-10.13`) hiện hỗ trợ macOS 10.13 High Sierra và được biên dịch bằng Go 1.25 với các bản vá từ [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Xem [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Thêm các mục quy tắc `source_mac_address` và `source_hostname` **1**
* Thêm các tùy chọn TUN `include_mac_address` và `exclude_mac_address` **2**
* Cập nhật NaiveProxy lên 145.0.7632.159 **3**
* Sửa lỗi và cải tiến

**1**:

Thêm các mục quy tắc để đối chiếu thiết bị trong mạng LAN theo địa chỉ MAC và tên máy qua phân giải thiết bị lân cận. Hỗ trợ trên Linux, macOS và trong ứng dụng khách đồ họa trên Android và macOS.

Xem [Quy tắc định tuyến](/configuration/route/rule/#source_mac_address), [Quy tắc DNS](/configuration/dns/rule/#source_mac_address) và [Phân giải lân cận](/configuration/shared/neighbor/).

**2**:

Giới hạn hoặc loại trừ thiết bị khỏi phạm vi định tuyến của TUN theo địa chỉ MAC. Chỉ hỗ trợ trên Linux khi bật `auto_route` và `auto_redirect`.

Xem [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Đây là bản cập nhật mã nguồn Chromium do Project S duy trì, không phải bản cập nhật chính thức của NaiveProxy.

#### 1.13.2

* Sửa lỗi và cải tiến

#### 1.13.1

* Sửa lỗi và cải tiến

#### 1.12.14

* Áp dụng các bản sửa lỗi từ phiên bản mới hơn

#### 1.13.0

Những thay đổi quan trọng kể từ 1.12:

* Thêm đầu ra NaiveProxy **1**
* Thêm hỗ trợ khớp trước cho `auto_redirect` **2**
* Cải tiến `auto_redirect` **3**
* Thêm tùy chọn kho chứng chỉ Chrome Root Store **4**
* Thêm tùy chọn mới cho các nhà cung cấp thử thách ACME DNS-01 **5**
* Thêm hỗ trợ theo dõi trạng thái Wi-Fi trên Linux và Windows **6**
* Thêm các tùy chọn TLS về thứ tự ưu tiên đường cong, ghim khóa công khai bằng SHA256, mTLS và `query_server_name` của ECH **7**
* Thêm hỗ trợ kTLS **8**
* Thêm hỗ trợ proxy cho ICMP echo (ping) **9**
* Thêm các mục quy tắc `interface_address`, `network_interface_address` và `default_interface_address` **10**
* Thêm mục quy tắc định tuyến `preferred_by` **11**
* Cải tiến máy chủ DNS `local` **12**
* Thêm các tùy chọn `disable_tcp_keep_alive`, `tcp_keep_alive` và `tcp_keep_alive_interval` cho các trường Listen và Dial **13**
* Thêm tùy chọn `bind_address_no_port` cho các trường Dial **14**
* Thêm tùy chọn giao diện hệ thống, máy chủ chuyển tiếp và quảng bá thẻ cho điểm cuối Tailscale **15**
* Thêm dịch vụ Claude Code Multiplexer **16**
* Thêm dịch vụ OpenAI Codex Multiplexer **17**
* Apple/Android: Tái cấu trúc giao diện đồ họa (GUI)
* Apple/Android: Thêm hỗ trợ chia sẻ cấu hình qua [QRS](https://github.com/qifi-dev/qrs)
* Android: Thêm hỗ trợ chống phát hiện VPN qua Xposed
* Ngừng hỗ trợ go1.23 **18**
* Ngừng hỗ trợ Android 5.0 **19**
* Cập nhật uTLS lên v1.8.2 **20**
* Cập nhật quic-go lên v0.59.0
* Cập nhật gVisor lên v20250811
* Cập nhật Tailscale lên v1.92.4

**1**:

Đầu ra NaiveProxy hiện hỗ trợ QUIC, ECH, UDP qua TCP và tùy chỉnh cơ chế kiểm soát tắc nghẽn QUIC.

Chỉ có trên nền tảng Apple, Android, Windows và một số kiến trúc Linux. Mỗi bản phát hành cho Windows đều kèm `libcronet.dll` – hãy đảm bảo tệp này nằm cùng thư mục với `sing-box.exe` hoặc trong một thư mục có trong `PATH`.

Xem [Đầu ra NaiveProxy](/configuration/outbound/naive/).

**2**:

`auto_redirect` hiện cho phép bạn chọn các kết nối không đi qua sing-box dựa trên quy tắc định tuyến.

Hành động quy tắc mới `bypass` hỗ trợ tính năng này. Nếu quy tắc được áp dụng ngay ở bước khớp trước, kết nối sẽ được thiết lập trực tiếp mà không đi qua sing-box.

Tính năng này yêu cầu Linux có bật `auto_redirect`.

Xem [Khớp trước](/configuration/shared/pre-match/) và [Hành động quy tắc](/configuration/route/rule_action/#bypass).

**3**:

`auto_redirect` hiện từ chối kết nối MPTCP theo mặc định để khắc phục vấn đề tương thích. Bạn có thể dùng tùy chọn mới `exclude_mptcp` để cho phép các kết nối này đi thẳng mà không qua sing-box.

Thêm quy tắc iproute2 dự phòng được kiểm tra sau các quy tắc mặc định của hệ thống (32766: main, 32767: default), đảm bảo lưu lượng được chuyển đến bảng sing-box khi không tìm thấy tuyến trong các bảng hệ thống. Bạn có thể tùy chỉnh chỉ số quy tắc qua `auto_redirect_iproute2_fallback_rule_index` (mặc định là 32768).

Xem [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Thêm tùy chọn kho chứng chỉ `chrome` bên cạnh `mozilla`. Cả hai kho đều lọc bỏ chứng chỉ của các CA có trụ sở tại Trung Quốc.

Xem [Chứng chỉ](/configuration/certificate/#store).

**5**:

Xem [Thử thách DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box hiện có thể theo dõi trạng thái Wi-Fi trên Linux và Windows để áp dụng các quy tắc định tuyến dựa trên `wifi_ssid` và `wifi_bssid`.

Xem [Trạng thái Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Xem [TLS](/configuration/shared/tls/).

**8**:

Thêm các tùy chọn `kernel_tx` và `kernel_rx` cho TLS đầu vào. Cho phép chuyển việc xử lý TLS xuống nhân hệ điều hành qua `splice(2)` trên Linux 5.1 trở lên với TLS 1.3.

Xem [TLS](/configuration/shared/tls/).

**9**:

sing-box hiện có thể chuyển tiếp yêu cầu ICMP echo (ping) qua proxy. Các quy tắc định tuyến có thêm loại mạng `icmp`. Hỗ trợ chuyển tiếp từ đầu vào TUN, WireGuard và Tailscale đến đầu ra Direct, WireGuard và Tailscale. Hành động `reject` cũng có thể trả lời yêu cầu ICMP echo.

**10**:

Thêm các mục đối chiếu theo địa chỉ IP của giao diện mạng cho quy tắc định tuyến, quy tắc DNS và bộ quy tắc.

**11**:

Khớp với các tuyến ưu tiên của đầu ra. Với Tailscale, đó là tên miền MagicDNS và các IP được phép của nút ngang hàng. Với WireGuard, đó là các IP được phép của nút ngang hàng.

**12**:

Máy chủ DNS `local` hiện dùng cơ chế phân giải gốc của nền tảng, gồm `getaddrinfo`/libresolv trên nền tảng Apple và D-Bus của systemd-resolved trên Linux. Bạn có thể dùng tùy chọn mới `prefer_go` để tắt cơ chế này.

Xem [DNS cục bộ](/configuration/dns/server/local/).

**13**:

Thời gian chờ ban đầu mặc định của TCP keep-alive đã giảm từ 10 phút xuống 5 phút.

Xem [Trường Dial](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Thêm hỗ trợ tùy chọn socket `IP_BIND_ADDRESS_NO_PORT` của Linux khi chỉ định rõ địa chỉ nguồn cần liên kết.

Nhờ đó, nhiều kết nối có thể dùng lại cùng một cổng nguồn, giúp proxy phục vụ được nhiều kết nối đồng thời hơn.

Xem [Trường Dial](/configuration/shared/dial/#bind_address_no_port).

**15**:

Điểm cuối Tailscale hiện có thể tạo giao diện TUN của hệ thống để xử lý trực tiếp lưu lượng. Thêm các tùy chọn `relay_server_port` và `relay_server_static_endpoints` cho kết nối chuyển tiếp đến, cùng tùy chọn `advertise_tags` để quảng bá thẻ ACL.

Xem [Điểm cuối Tailscale](/configuration/endpoint/tailscale/).

**16**:

Dịch vụ CCM (Claude Code Multiplexer) cho phép bạn truy cập từ xa gói đăng ký Claude Code trên máy cục bộ bằng mã thông báo tùy chỉnh mà không cần xác thực OAuth trên các máy khách từ xa.

Xem [CCM](/configuration/service/ccm).

**17**:

Xem [OCM](/configuration/service/ocm).

**18**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.24 để biên dịch sing-box 1.13.0.

**19**:

Do khó khăn trong việc bảo trì, sing-box 1.13.0 sẽ là phiên bản cuối cùng hỗ trợ Android 5.0 và chỉ hỗ trợ qua một bản dựng riêng cho hệ thống cũ (có hậu tố `-legacy-android-5`).

Đối với các tệp nhị phân độc lập, phiên bản Android tối thiểu đã được nâng lên Android 6.0 vì Termux yêu cầu Android 7.0 trở lên.

**20**:

Bản cập nhật này khắc phục lỗi thiếu phần mở rộng đệm trong dấu vân tay Chrome 120 trở lên.

Tài liệu cũng đã được cập nhật để cảnh báo về các điểm yếu của uTLS khiến lưu lượng có thể bị nhận diện qua dấu vân tay. Do những hạn chế cơ bản về kiến trúc, chúng tôi không khuyến nghị dùng uTLS để vượt kiểm duyệt. Hãy dùng NaiveProxy để chống nhận diện qua dấu vân tay TLS.

#### 1.12.23

* Sửa lỗi và cải tiến

#### 1.13.0-rc.5

* Thêm hỗ trợ `mipsle`, `mips64le`, `riscv64` và `loong64` cho đầu ra NaiveProxy

#### 1.12.22

* Sửa lỗi và cải tiến

#### 1.13.0-rc.3

* Sửa lỗi và cải tiến

#### 1.12.21

* Sửa lỗi và cải tiến

#### 1.13.0-rc.2

* Sửa lỗi và cải tiến

#### 1.12.20

* Sửa lỗi và cải tiến

#### 1.13.0-rc.1

* Sửa lỗi và cải tiến

#### 1.12.19

* Sửa lỗi và cải tiến

#### 1.13.0-beta.8

* Thêm quy tắc định tuyến dự phòng cho `auto_redirect` **1**
* Sửa lỗi và cải tiến

**1**:

Thêm quy tắc iproute2 dự phòng được kiểm tra sau các quy tắc mặc định của hệ thống (32766: main, 32767: default), đảm bảo lưu lượng được chuyển đến bảng sing-box khi không tìm thấy tuyến trong các bảng hệ thống.

Bạn có thể tùy chỉnh chỉ số quy tắc qua `auto_redirect_iproute2_fallback_rule_index` (mặc định là 32768).

#### 1.12.18

* Thêm quy tắc định tuyến dự phòng cho `auto_redirect` **1**
* Sửa lỗi và cải tiến

**1**:

Thêm quy tắc iproute2 dự phòng được kiểm tra sau các quy tắc mặc định của hệ thống (32766: main, 32767: default), đảm bảo lưu lượng được chuyển đến bảng sing-box khi không tìm thấy tuyến trong các bảng hệ thống.

Bạn có thể tùy chỉnh chỉ số quy tắc qua `auto_redirect_iproute2_fallback_rule_index` (mặc định là 32768).

#### 1.13.0-beta.6

* Cập nhật uTLS lên v1.8.2 **1**
* Sửa lỗi và cải tiến

**1**:

Bản cập nhật này khắc phục lỗi thiếu phần mở rộng đệm trong dấu vân tay Chrome 120 trở lên.

Tài liệu cũng đã được cập nhật để cảnh báo về các điểm yếu của uTLS khiến lưu lượng có thể bị nhận diện qua dấu vân tay. Do những hạn chế cơ bản về kiến trúc, chúng tôi không khuyến nghị dùng uTLS để vượt kiểm duyệt. Hãy dùng NaiveProxy để chống nhận diện qua dấu vân tay TLS.

#### 1.12.17

* Cập nhật uTLS lên v1.8.2 **1**
* Sửa lỗi và cải tiến

**1**:

Bản cập nhật này khắc phục lỗi thiếu phần mở rộng đệm trong dấu vân tay Chrome 120 trở lên.

Tài liệu cũng đã được cập nhật để cảnh báo về các điểm yếu của uTLS khiến lưu lượng có thể bị nhận diện qua dấu vân tay. Do những hạn chế cơ bản về kiến trúc, chúng tôi không khuyến nghị dùng uTLS để vượt kiểm duyệt. Hãy dùng NaiveProxy để chống nhận diện qua dấu vân tay TLS.

#### 1.13.0-beta.5

* Sửa lỗi và cải tiến

#### 1.12.16

* Sửa lỗi và cải tiến

#### 1.13.0-beta.4

* Apple/Android: Thêm hỗ trợ chia sẻ cấu hình qua [QRS](https://github.com/qifi-dev/qrs)
* Android: Thêm hỗ trợ chống phát hiện VPN qua Xposed
* Cập nhật quic-go lên v0.59.0
* Sửa lỗi và cải tiến

#### 1.13.0-beta.2

* Thêm tùy chọn `bind_address_no_port` cho các trường Dial **1**
* Sửa lỗi và cải tiến

**1**:

Thêm hỗ trợ tùy chọn socket `IP_BIND_ADDRESS_NO_PORT` của Linux khi chỉ định rõ địa chỉ nguồn cần liên kết.

Nhờ đó, nhiều kết nối có thể dùng lại cùng một cổng nguồn, giúp proxy phục vụ được nhiều kết nối đồng thời hơn.

Xem [Trường Dial](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Hỗ trợ giao diện hệ thống cho điểm cuối Tailscale **1**
* Sửa lỗi và cải tiến

**1**:

Điểm cuối Tailscale hiện có thể tạo giao diện TUN của hệ thống để xử lý trực tiếp lưu lượng.

Xem [Điểm cuối Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.36

* Hạ phiên bản quic-go xuống v0.57.1
* Sửa lỗi và cải tiến

#### 1.13.0-alpha.35

* Thêm hỗ trợ khớp trước cho `auto_redirect` **1**
* Sửa lỗi và cải tiến

**1**:

`auto_redirect` hiện cho phép bạn chọn các kết nối không đi qua sing-box dựa trên quy tắc định tuyến.

Hành động quy tắc mới `bypass` hỗ trợ tính năng này. Nếu quy tắc được áp dụng ngay ở bước khớp trước, kết nối sẽ được thiết lập trực tiếp mà không đi qua sing-box.

Tính năng này yêu cầu Linux có bật `auto_redirect`.

Xem [Khớp trước](/configuration/shared/pre-match/) và [Hành động quy tắc](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Thêm tùy chọn kho chứng chỉ Chrome Root Store **1**
* Thêm tùy chọn mới cho các nhà cung cấp thử thách ACME DNS-01 **2**
* Thêm hỗ trợ theo dõi trạng thái Wi-Fi trên Linux và Windows **3**
* Cập nhật naiveproxy lên 143.0.7499.109
* Cập nhật quic-go lên v0.58.0
* Cập nhật tailscale lên v1.92.4
* Ngừng hỗ trợ go1.23 **4**
* Ngừng hỗ trợ Android 5.0 **5**

**1**:

Thêm tùy chọn kho chứng chỉ `chrome` bên cạnh `mozilla`. Cả hai kho đều lọc bỏ chứng chỉ của các CA có trụ sở tại Trung Quốc.

Xem [Chứng chỉ](/configuration/certificate/#store).

**2**:

Xem [Thử thách DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box hiện có thể theo dõi trạng thái Wi-Fi trên Linux và Windows để áp dụng các quy tắc định tuyến dựa trên `wifi_ssid` và `wifi_bssid`.

Xem [Trạng thái Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.24 để biên dịch sing-box 1.13.0.

**5**:

Do khó khăn trong việc bảo trì, sing-box 1.13.0 sẽ là phiên bản cuối cùng hỗ trợ Android 5.0 và chỉ hỗ trợ qua một bản dựng riêng cho hệ thống cũ (có hậu tố `-legacy-android-5`).

Đối với các tệp nhị phân độc lập, phiên bản Android tối thiểu đã được nâng lên Android 6.0 vì Termux yêu cầu Android 7.0 trở lên.

#### 1.12.14

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.33

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.32

* Xóa tùy chọn `certificate_public_key_sha256` của đầu ra NaiveProxy **1**
* Sửa lỗi và cải tiến

**1**:

Chứng chỉ tự ký làm thay đổi đáng kể đặc trưng lưu lượng, đi ngược lại mục đích chống phân tích lưu lượng trong thiết kế của NaiveProxy. Vì lý do này và chi phí bảo trì, chúng tôi không còn lý do để tiếp tục hỗ trợ `certificate_public_key_sha256`, vốn được thiết kế để đơn giản hóa việc dùng chứng chỉ tự ký.

#### 1.13.0-alpha.31

* Thêm hỗ trợ QUIC cho đầu ra NaiveProxy **1**
* Thêm tùy chọn kiểm soát tắc nghẽn QUIC cho NaiveProxy **2**
* Sửa lỗi và cải tiến

**1**:

Đầu ra NaiveProxy hiện hỗ trợ QUIC.

Xem [Đầu ra NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Đầu vào và đầu ra NaiveProxy hiện cho phép tùy chỉnh thuật toán kiểm soát tắc nghẽn QUIC, bao gồm BBR và BBRv2.

Xem [Đầu vào NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) và [Đầu ra NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Thêm hỗ trợ ECH cho đầu ra NaiveProxy **1**
* Thêm tùy chọn `tls.ech.query_server_name` **2**
* Sửa lỗi đầu ra NaiveProxy trên Windows **3**
* Thêm dịch vụ OpenAI Codex Multiplexer **4**
* Sửa lỗi và cải tiến

**1**:

Xem [Đầu ra NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Xem [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Mỗi bản phát hành cho Windows hiện đều kèm `libcronet.dll`. Hãy đảm bảo tệp này nằm cùng thư mục với `sing-box.exe` hoặc trong một thư mục có trong `PATH`.

**4**:

Xem [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Thêm hỗ trợ UDP qua TCP cho đầu ra NaiveProxy **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Đầu ra NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Thêm đầu ra NaiveProxy **1**
* Thêm các tùy chọn `disable_tcp_keep_alive`, `tcp_keep_alive` và `tcp_keep_alive_interval` cho các trường Dial **2**
* Giảm thời gian chờ ban đầu mặc định của TCP keep-alive từ 10 phút xuống 5 phút
* Cập nhật quic-go lên v0.57.1
* Sửa lỗi và cải tiến

**1**:

Chỉ có trên nền tảng Apple, Android, Windows và một số kiến trúc Linux.

Xem [Đầu ra NaiveProxy](/configuration/outbound/naive/).

**2**:

Xem [Trường Dial](/configuration/shared/dial/#tcp_keep_alive).

* __Rất tiếc, vì những lý do ngoài kỹ thuật, chúng tôi hiện không thể hoàn tất thủ tục công chứng của Apple cho phiên bản độc lập của ứng dụng khách macOS. Do các phần mở rộng hệ thống cần có chữ ký mới hoạt động được, chúng tôi buộc phải tạm dừng phát hành phiên bản này.__

__Chúng tôi dự định khắc phục vấn đề phát hành trên App Store và ra mắt ứng dụng khách độc lập mới cho máy tính. Trong thời gian chờ đợi, bạn chỉ có thể dùng các ứng dụng khách trên TestFlight (trừ khi bạn tham gia Apple Developer Program và tự biên dịch từ mã nguồn).__

#### 1.12.13

* Sửa lỗi đầu vào Naive
* Sửa lỗi và cải tiến

__Rất tiếc, vì những lý do ngoài kỹ thuật, chúng tôi hiện không thể hoàn tất thủ tục công chứng của Apple cho phiên bản độc lập của ứng dụng khách macOS. Do các phần mở rộng hệ thống cần có chữ ký mới hoạt động được, chúng tôi buộc phải tạm dừng phát hành phiên bản này.__

__Chúng tôi dự định khắc phục vấn đề phát hành trên App Store và ra mắt ứng dụng khách độc lập mới cho máy tính. Trong thời gian chờ đợi, bạn chỉ có thể dùng các ứng dụng khách trên TestFlight (trừ khi bạn tham gia Apple Developer Program và tự biên dịch từ mã nguồn).__

#### 1.12.12

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.26

* Cập nhật quic-go lên v0.55.0
* Khắc phục rò rỉ bộ nhớ trong Hysteria2
* Sửa lỗi và cải tiến

#### 1.12.11

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.24

* Thêm dịch vụ Claude Code Multiplexer **1**
* Sửa lỗi và cải tiến

**1**:

Dịch vụ CCM (Claude Code Multiplexer) cho phép bạn truy cập từ xa gói đăng ký Claude Code trên máy cục bộ bằng mã thông báo tùy chỉnh mà không cần xác thực OAuth trên các máy khách từ xa.

Xem [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Khắc phục vấn đề tương thích với MPTCP **1**
* Sửa lỗi và cải tiến

**1**:

`auto_redirect` hiện từ chối kết nối MPTCP theo mặc định để khắc phục vấn đề tương thích. Bạn có thể dùng tùy chọn mới `exclude_mptcp` để cho phép các kết nối này đi thẳng mà không qua sing-box.

Xem [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Cập nhật uTLS lên v1.8.1 **1**
* Sửa lỗi và cải tiến

**1**:

Bản cập nhật này khắc phục một vấn đề nghiêm trọng có thể khiến dấu vân tay Chrome mô phỏng bị phát hiện. Xem <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Cập nhật uTLS lên v1.8.1 **1**
* Sửa lỗi và cải tiến

**1**:

Bản cập nhật này khắc phục một vấn đề nghiêm trọng có thể khiến dấu vân tay Chrome mô phỏng bị phát hiện. Xem <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Khắc phục việc thiếu hỗ trợ mTLS trong tùy chọn máy khách **1**
* Sửa lỗi và cải tiến

Xem [TLS](/configuration/shared/tls/).

#### 1.12.9

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.16

* Thêm các tùy chọn TLS về thứ tự ưu tiên đường cong, ghim khóa công khai bằng SHA256 và mTLS **1**
* Sửa lỗi và cải tiến

Xem [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Cập nhật quic-go lên v0.54.0
* Cập nhật gVisor lên v20250811
* Cập nhật Tailscale lên v1.86.5
* Sửa lỗi và cải tiến

#### 1.12.8

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.11

* Sửa lỗi và cải tiến

#### 1.12.5

* Sửa lỗi và cải tiến

#### 1.13.0-alpha.10

* Cải thiện hỗ trợ kTLS **1**
* Sửa lỗi và cải tiến

**1**:

kTLS hiện tương thích với các bản triển khai TLS tùy chỉnh ngoại trừ uTLS.

#### 1.12.4

* Sửa lỗi và cải tiến

#### 1.12.3

* Sửa lỗi và cải tiến

#### 1.12.2

* Sửa lỗi và cải tiến

#### 1.12.1

* Sửa lỗi và cải tiến

#### 1.12.0

* Tái cấu trúc máy chủ DNS **1**
* Thêm tùy chọn trình phân giải tên miền**2**
* Thêm hỗ trợ phân mảnh TLS và phân mảnh bản ghi TLS cho tùy chọn định tuyến và TLS đầu ra **3**
* Thêm các tùy chọn chứng chỉ **4**
* Thêm điểm cuối và máy chủ DNS Tailscale **5**
* Ngừng hỗ trợ go1.22 **6**
* Thêm giao thức AnyTLS **7**
* Chuyển sang bản triển khai ECH của thư viện chuẩn **8**
* Thêm bộ nhận diện NTP **9**
* Thêm hỗ trợ SNI có ký tự đại diện cho đầu vào ShadowTLS **10**
* Cải tiến `auto_redirect` **11**
* Thêm các tùy chọn điều khiển cho trình lắng nghe **12**
* Thêm dịch vụ DERP **13**
* Thêm dịch vụ và máy chủ DNS Resolved **14**
* Thêm dịch vụ SSM API **15**
* Thêm hỗ trợ địa chỉ loopback cho TUN **16**
* Cải thiện hiệu năng TUN trên các nền tảng Apple **17**
* Cập nhật quic-go lên v0.52.0
* Cập nhật gVisor lên 20250319.0
* Cập nhật tình trạng các ứng dụng khách đồ họa trên các cửa hàng ứng dụng **18**

**1**:

Tái cấu trúc máy chủ DNS để cải thiện hiệu năng và khả năng mở rộng.

Xem [Máy chủ DNS](/configuration/dns/server/).

Để biết cách di chuyển, xem [Chuyển sang định dạng máy chủ DNS mới](/migration/#di-chuyển-sang-định-dạng-máy-chủ-dns-mới-migrate-to-new-dns-server-formats).

sing-box 1.14.0 sẽ không còn tương thích với các định dạng cũ.

**2**:

Các quy tắc DNS `outbound` cũ đã được đánh dấu là lỗi thời và có thể được thay thế bằng tùy chọn mới `domain_resolver`.

Xem [Trường Dial](/configuration/shared/dial/#domain_resolver) và [Định tuyến](/configuration/route/#default_domain_resolver).

Để biết cách di chuyển, xem [Chuyển các mục quy tắc DNS outbound sang trình phân giải tên miền](/migration/#di-chuyển-các-mục-quy-tắc-dns-outbound-sang-trình-phân-giải-tên-miền-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Xem [Hành động định tuyến](/configuration/route/rule_action/#tls_fragment) và [TLS](/configuration/shared/tls/).

**4**:

Các tùy chọn chứng chỉ mới cho phép bạn quản lý danh sách chứng chỉ CA X509 đáng tin cậy mặc định.

Đối với danh sách chứng chỉ hệ thống, đã sửa lỗi Go đọc sai các chứng chỉ đáng tin cậy của Android.

Bạn cũng có thể dùng danh sách Mozilla Included List hoặc tự thêm chứng chỉ đáng tin cậy.

Xem [Chứng chỉ](/configuration/certificate/).

**5**:

Xem [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.23 để biên dịch sing-box 1.12.0.

Với người dùng Windows 7, các tệp nhị phân cho hệ thống cũ tiếp tục được biên dịch bằng Go 1.23 với các bản vá từ [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Giao thức AnyTLS mới được giới thiệu là có thể giảm các đặc trưng dễ nhận diện của lưu lượng proxy TLS và đi kèm một cơ chế ghép kênh mới.

Xem [Đầu vào AnyTLS](/configuration/inbound/anytls/) và [Đầu ra AnyTLS](/configuration/outbound/anytls/).

**8**:

Xem [TLS](/configuration/shared/tls).

Thẻ biên dịch `with_ech` không còn cần thiết và đã bị xóa.

**9**:

Xem [Nhận diện giao thức](/configuration/route/sniff/).

**10**:

Xem [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` hiện khắc phục các vấn đề tương thích giữa TUN và mạng bridge của Docker. Xem [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Giờ đây, bạn có thể đặt `bind_interface`, `routing_mark` và `reuse_addr` trong các trường Listen.

Xem [Trường Listen](/configuration/shared/listen/).

**13**:

Dịch vụ DERP là máy chủ DERP của Tailscale, tương tự [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Xem [Dịch vụ DERP](/configuration/service/derp/).

**14**:

Dịch vụ Resolved mô phỏng dịch vụ D-Bus của systemd-resolved để nhận cài đặt DNS từ các chương trình khác (ví dụ như NetworkManager) và cung cấp khả năng phân giải DNS.

Xem [Dịch vụ Resolved](/configuration/service/resolved/) và [Máy chủ DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Dịch vụ SSM API là máy chủ API RESTful dùng để quản lý các máy chủ Shadowsocks.

Xem [Dịch vụ SSM API](/configuration/service/ssm-api/).

**16**:

TUN hiện triển khai StosVPN của SideStore.

Xem [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Chúng tôi đã cải thiện đáng kể hiệu năng đầu vào TUN trên các nền tảng Apple, đặc biệt là với ngăn xếp gVisor.

Dữ liệu dưới đây được đo bằng [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) trên MacBook Pro M4.

| Phiên bản | Ngăn xếp | MTU | Tải lên | Tải xuống |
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

Chúng tôi vẫn gặp khó khăn khi cập nhật các ứng dụng sing-box trên App Store và Play Store. Chúng tôi coi như không thể khôi phục các ứng dụng này cho đến khi viết lại và gửi duyệt lại. Vì vậy, sau bản phát hành này, chúng tôi sẽ chỉ nhắc lại thông báo khi có thông tin mới.

### 1.11.15

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.32

* Cải thiện hiệu năng TUN trên các nền tảng Apple **1**
* Sửa lỗi và cải tiến

**1**:

Chúng tôi đã cải thiện đáng kể hiệu năng đầu vào TUN trên các nền tảng Apple, đặc biệt là với ngăn xếp gVisor.

### 1.11.14

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.24

* Cho phép bật đồng thời `tls_fragment` và `tls_record_fragment` **1**
* Bổ sung cả tùy chọn phân mảnh cho cấu hình máy khách TLS **2**
* Sửa lỗi và cải tiến

**1**:

Chỉ dùng để gỡ lỗi. Nên tắt nếu tính năng phân mảnh bản ghi hoạt động.

Xem [Hành động định tuyến](/configuration/route/rule_action/#tls_fragment).

**2**:

Xem [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Thêm hỗ trợ địa chỉ loopback cho TUN **1**
* Thêm hỗ trợ bộ nhớ đệm cho ssm-api **2**
* Sửa lỗi và cải tiến

**1**:

TUN hiện triển khai StosVPN của SideStore.

Xem [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Xem [Dịch vụ SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Bổ sung tùy chọn `home` còn thiếu cho dịch vụ DERP **1**
* Sửa lỗi và cải tiến

**1**:

Giờ đây, bạn có thể chọn nội dung hiển thị trên trang chủ DERP tương tự như khi dùng cờ `-home` của derper.

Xem [DERP](/configuration/service/derp/#home).

### 1.11.13

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.17

* Cập nhật quic-go lên v0.52.0
* Sửa lỗi và cải tiến

#### 1.12.0-beta.15

* Thêm dịch vụ DERP **1**
* Thêm dịch vụ và máy chủ DNS Resolved **2**
* Thêm dịch vụ SSM API **3**
* Sửa lỗi và cải tiến

**1**:

Dịch vụ DERP là máy chủ DERP của Tailscale, tương tự [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Xem [Dịch vụ DERP](/configuration/service/derp/).

**2**:

Dịch vụ Resolved mô phỏng dịch vụ D-Bus của systemd-resolved để nhận cài đặt DNS từ các chương trình khác (ví dụ như NetworkManager) và cung cấp khả năng phân giải DNS.

Xem [Dịch vụ Resolved](/configuration/service/resolved/) và [Máy chủ DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Dịch vụ SSM API là máy chủ API RESTful dùng để quản lý các máy chủ Shadowsocks.

Xem [Dịch vụ SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.13

* Thêm tùy chọn định tuyến để phân mảnh bản ghi TLS **1**
* Bổ sung tùy chọn `accept_routes` còn thiếu cho Tailscale **2**
* Sửa lỗi và cải tiến

**1**:

Xem [Hành động định tuyến](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Xem [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Thêm các tùy chọn điều khiển cho trình lắng nghe **1**
* Sửa lỗi và cải tiến

**1**:

Giờ đây, bạn có thể đặt `bind_interface`, `routing_mark` và `reuse_addr` trong các trường Listen.

Xem [Trường Listen](/configuration/shared/listen/).

### 1.11.10

* Bỏ đánh dấu lỗi thời cho đầu ra `block` **1**
* Sửa lỗi và cải tiến

**1**:

Vì chưa có giải pháp thay thế cho việc dùng đầu ra `block` trong bộ chọn, chúng tôi quyết định tạm thời bỏ đánh dấu lỗi thời cho đầu ra `block` cho đến khi có giải pháp thay thế.

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.9

* Cập nhật quic-go lên v0.51.0
* Sửa lỗi và cải tiến

### 1.11.9

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.5

* Sửa lỗi và cải tiến

### 1.11.8

* Cải tiến `auto_redirect` **1**
* Sửa lỗi và cải tiến

**1**:

`auto_redirect` hiện khắc phục các vấn đề tương thích giữa TUN và mạng bridge của Docker. Xem [TUN](/configuration/inbound/tun/#auto_redirect).

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.3

* Sửa lỗi và cải tiến

### 1.11.7

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-beta.1

* Sửa lỗi và cải tiến

**1**:

`auto_redirect` hiện khắc phục các vấn đề tương thích giữa TUN và mạng bridge của Docker. Xem [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-alpha.19

* Cập nhật gVisor lên 20250319.0
* Sửa lỗi và cải tiến

#### 1.12.0-alpha.18

* Thêm hỗ trợ SNI có ký tự đại diện cho đầu vào ShadowTLS **1**
* Sửa lỗi và cải tiến

**1**:

Xem [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Thêm bộ nhận diện NTP **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Nhận diện giao thức](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Cập nhật cách hoạt động của `domain_resolver` **1**
* Sửa lỗi và cải tiến

**1**:

Khi chỉ cấu hình một máy chủ DNS, bạn có thể bỏ qua `route.default_domain_resolver` hoặc `outbound.domain_resolver`.

Xem [Trường Dial](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Sửa lỗi và cải tiến

_Chúng tôi tạm thời không thể cập nhật các ứng dụng sing-box trên App Store do người xét duyệt kết luận nhầm rằng chúng tôi đã vi phạm quy định (người dùng TestFlight không bị ảnh hưởng)._

#### 1.12.0-alpha.13

* Chuyển máy chủ DNS `predefined` thành hành động quy tắc DNS **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Hành động quy tắc DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Sửa lỗi và cải tiến

#### 1.12.0-alpha.11

* Sửa lỗi và cải tiến

#### 1.12.0-alpha.10

* Thêm giao thức AnyTLS **1**
* Cải tiến hành động định tuyến `resolve` **2**
* Chuyển sang bản triển khai ECH của thư viện chuẩn **3**
* Sửa lỗi và cải tiến

**1**:

Giao thức AnyTLS mới được giới thiệu là có thể giảm các đặc trưng dễ nhận diện của lưu lượng proxy TLS và đi kèm một cơ chế ghép kênh mới.

Xem [Đầu vào AnyTLS](/configuration/inbound/anytls/) và [Đầu ra AnyTLS](/configuration/outbound/anytls/).

**2**:

Hành động định tuyến `resolve` hiện chấp nhận `disable_cache` và các tùy chọn khác như trong hành động định tuyến DNS. Xem [Hành động định tuyến](/configuration/route/rule_action).

**3**:

Xem [TLS](/configuration/shared/tls).

Thẻ biên dịch `with_ech` không còn cần thiết và đã bị xóa.

#### 1.12.0-alpha.7

* Thêm máy chủ DNS Tailscale **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Thêm điểm cuối Tailscale **1**
* Ngừng hỗ trợ go1.22 **2**
* Sửa lỗi và cải tiến

**1**:

Xem [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.23 để biên dịch sing-box 1.12.0.

Với người dùng Windows 7, các tệp nhị phân cho hệ thống cũ tiếp tục được biên dịch bằng Go 1.23 với các bản vá từ [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Sửa lỗi và cải tiến

_Phiên bản này thay thế 1.11.2 vì lỗi trong quy trình tích hợp liên tục đã khiến các tệp nhị phân được phát hành không đúng._

#### 1.12.0-alpha.5

* Sửa lỗi và cải tiến

### 1.11.1

* Sửa lỗi và cải tiến

#### 1.12.0-alpha.2

* Cập nhật quic-go lên v0.49.0
* Sửa lỗi và cải tiến

#### 1.12.0-alpha.1

* Tái cấu trúc máy chủ DNS **1**
* Thêm tùy chọn trình phân giải tên miền**2**
* Thêm tùy chọn định tuyến để phân mảnh TLS **3**
* Thêm các tùy chọn chứng chỉ **4**

**1**:

Tái cấu trúc máy chủ DNS để cải thiện hiệu năng và khả năng mở rộng.

Xem [Máy chủ DNS](/configuration/dns/server/).

Để biết cách di chuyển, xem [Chuyển sang định dạng máy chủ DNS mới](/migration/#di-chuyển-sang-định-dạng-máy-chủ-dns-mới-migrate-to-new-dns-server-formats).

sing-box 1.14.0 sẽ không còn tương thích với các định dạng cũ.

**2**:

Các quy tắc DNS `outbound` cũ đã được đánh dấu là lỗi thời và có thể được thay thế bằng tùy chọn mới `domain_resolver`.

Xem [Trường Dial](/configuration/shared/dial/#domain_resolver) và [Định tuyến](/configuration/route/#default_domain_resolver).

Để biết cách di chuyển, xem [Chuyển các mục quy tắc DNS outbound sang trình phân giải tên miền](/migration/#di-chuyển-các-mục-quy-tắc-dns-outbound-sang-trình-phân-giải-tên-miền-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Các tùy chọn định tuyến mới về phân mảnh TLS cho phép bạn phân mảnh quá trình bắt tay TLS để vượt tường lửa.

Tính năng này dành cho các tường lửa đơn giản dựa trên **đối chiếu gói tin ở dạng văn bản rõ** và không nên được dùng để vượt các hệ thống kiểm duyệt thực tế.

Vì tính năng này không được tối ưu cho hiệu năng, bạn chỉ nên áp dụng cho những tên máy chủ đã biết là bị chặn, tránh áp dụng cho mọi kết nối.

Xem [Hành động định tuyến](/configuration/route/rule_action/#tls_fragment).

**4**:

Các tùy chọn chứng chỉ mới cho phép bạn quản lý danh sách chứng chỉ CA X509 đáng tin cậy mặc định.

Đối với danh sách chứng chỉ hệ thống, đã sửa lỗi Go đọc sai các chứng chỉ đáng tin cậy của Android.

Bạn cũng có thể dùng danh sách Mozilla Included List hoặc tự thêm chứng chỉ đáng tin cậy.

Xem [Chứng chỉ](/configuration/certificate/).

### 1.11.0

Những thay đổi quan trọng kể từ 1.10:

* Ra mắt hành động quy tắc **1**
* Cải thiện khả năng tương thích của TUN **3**
* Gộp các tùy chọn định tuyến vào hành động định tuyến **4**
* Thêm các mục quy tắc `network_type`, `network_is_expensive` và `network_is_constrainted` **5**
* Thêm khả năng kết nối qua nhiều mạng **6**
* Thêm tùy chọn DNS `cache_capacity` **7**
* Thêm các tùy chọn định tuyến `override_address` và `override_port` **8**
* Nâng cấp đầu ra WireGuard thành điểm cuối **9**
* Hỗ trợ GSO cho UDP trong WireGuard
* Cho phép GSO tự thích ứng **10**
* Thêm tùy chọn định tuyến về thời gian chờ UDP **11**
* Bổ sung tùy chọn ngụy trang cho Hysteria2 **12**
* Thêm lệnh `rule-set merge`
* Thêm hỗ trợ nhảy cổng cho Hysteria2 **13**
* Cập nhật cách hoạt động của `ignore_client_bandwidth` trong Hysteria2 **14**

**1**:

Các hành động quy tắc mới thay thế các trường đầu vào cũ và các trường đầu ra đặc biệt, đồng thời có thể dùng để khớp trước **2**.

Xem [Quy tắc](/configuration/route/rule/), [Hành động quy tắc](/configuration/route/rule_action/), [Quy tắc DNS](/configuration/dns/rule/) và [Hành động quy tắc DNS](/configuration/dns/rule_action/).

Để biết cách di chuyển, xem [Chuyển các đầu ra đặc biệt cũ sang hành động quy tắc](/migration/#di-chuyển-các-đầu-ra-đặc-biệt-cũ-sang-hành-động-quy-tắc-migrate-legacy-special-outbounds-to-rule-actions), [Chuyển các trường đầu vào cũ sang hành động quy tắc](/migration/#di-chuyển-các-trường-đầu-vào-cũ-sang-hành-động-quy-tắc-migrate-legacy-inbound-fields-to-rule-actions) và [Chuyển các tùy chọn định tuyến DNS cũ sang hành động quy tắc](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Tương tự tính năng khớp trước của Surge.

Cụ thể, để cải thiện khả năng tương thích của TUN, các hành động quy tắc mới cho phép bạn từ chối kết nối trước khi thiết lập bằng TCP RST (với kết nối TCP) hoặc thông báo ICMP không thể truy cập cổng (với gói tin UDP).

Xem [Hành động quy tắc](/configuration/route/rule_action/).

**3**:

Khi bật ngăn xếp TUN `gvisor`, ngay cả khi yêu cầu vượt qua bước định tuyến, nếu không thể thiết lập kết nối đầu ra thì cũng không cần thiết lập kết nối đầu vào và hệ thống sẽ trả về TCP RST.

**4**:

Các tùy chọn định tuyến trong hành động định tuyến DNS sẽ không còn bị coi là lỗi thời. Xem [Hành động định tuyến DNS](/configuration/dns/rule_action/).

Giờ đây, bạn cũng có thể cấu hình `udp_disable_domain_unmapping` và `udp_connect` trong hành động định tuyến. Xem [Hành động định tuyến](/configuration/route/rule_action/).

**5**:

Trong ứng dụng khách đồ họa, các mục quy tắc định tuyến mới cho phép bạn đối chiếu theo loại mạng (Wi-Fi, di động, v.v.), kiểm tra xem mạng có tính cước cao hay không và Chế độ dữ liệu thấp có đang bật hay không.

Xem [Quy tắc định tuyến](/configuration/route/rule/), [Quy tắc định tuyến DNS](/configuration/dns/rule/) và [Quy tắc không đầu](/configuration/rule-set/headless-rule/).

**6**:

Tương tự chiến lược của Surge.

Các tùy chọn mới cho phép bạn kết nối qua nhiều giao diện mạng, ưu tiên hoặc chỉ dùng một loại giao diện và đặt thời gian chờ trước khi chuyển sang giao diện khác.

Xem [Trường Dial](/configuration/shared/dial/#network_strategy), [Hành động quy tắc](/configuration/route/rule_action/#network_strategy) và [Định tuyến](/configuration/route/#default_network_strategy).

**7**:

Xem [DNS](/configuration/dns/#cache_capacity).

**8**:

Xem [Hành động quy tắc](/configuration/route/rule_action/#override_address) và [Chuyển các trường ghi đè đích sang tùy chọn định tuyến](/migration/#di-chuyển-các-trường-ghi-đè-đích-sang-tùy-chọn-định-tuyến-migrate-destination-override-fields-to-route-options).

**9**:

Điểm cuối WireGuard mới kết hợp chức năng đầu vào và đầu ra. Đầu ra cũ sẽ bị xóa trong sing-box 1.13.0.

Xem [Điểm cuối](/configuration/endpoint/), [Điểm cuối WireGuard](/configuration/endpoint/wireguard/) và [Chuyển các trường đầu ra WireGuard sang tùy chọn định tuyến](/migration/#di-chuyển-đầu-ra-wireguard-sang-điểm-cuối-migrate-wireguard-outbound-to-endpoint).

**10**:

Với đầu ra và điểm cuối WireGuard, GSO sẽ tự động bật khi khả dụng. Xem [Đầu ra WireGuard](/configuration/outbound/wireguard/#gso).

GSO đã bị xóa khỏi TUN. Xem [Tính năng đã ngừng hỗ trợ](/deprecated/#tùy-chọn-gso-trong-tun).

**11**:

Xem [Hành động quy tắc](/configuration/route/rule_action/#udp_timeout).

**12**:

Xem [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Xem [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Khi đã đặt `up_mbps` và `down_mbps`, `ignore_client_bandwidth` sẽ có tác dụng ngược lại, ngăn máy khách dùng cơ chế kiểm soát tắc nghẽn BBR.

### 1.10.7

* Sửa lỗi và cải tiến

#### 1.11.0-beta.20

* Cập nhật cách hoạt động của `ignore_client_bandwidth` trong Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

Khi đã đặt `up_mbps` và `down_mbps`, `ignore_client_bandwidth` sẽ có tác dụng ngược lại, ngăn máy khách dùng cơ chế kiểm soát tắc nghẽn BBR.

Xem [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Thêm hỗ trợ nhảy cổng cho Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Cho phép thêm tập địa chỉ định tuyến hoặc loại trừ vào các tuyến **1**
* Sửa lỗi và cải tiến

**1**:

Khi không bật `auto_redirect`, thêm trực tiếp `route[_exclude]_address_set` vào các tuyến của TUN (tương đương với `route[_exclude]_address`).

Lưu ý rằng tính năng này **không hoạt động trên ứng dụng khách đồ họa Android** vì VpnService của Android không xử lý được quá nhiều tuyến (DeadSystemException), nhưng vẫn hoạt động tốt trên mọi ứng dụng khách dòng lệnh và trên các nền tảng Apple.

Xem [route_address_set](/configuration/inbound/tun/#route_address_set) và [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Thêm lệnh `rule-set merge`
* Sửa lỗi và cải tiến

#### 1.11.0-beta.3

* Bổ sung tùy chọn ngụy trang cho Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Cập nhật quic-go lên v0.48.2
* Sửa lỗi và cải tiến

#### 1.11.0-alpha.22

* Thêm tùy chọn định tuyến về thời gian chờ UDP **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Hành động quy tắc](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Hỗ trợ GSO cho UDP trong WireGuard
* Cho phép GSO tự thích ứng **1**

**1**:

Với đầu ra và điểm cuối WireGuard, GSO sẽ tự động bật khi khả dụng. Xem [Đầu ra WireGuard](/configuration/outbound/wireguard/#gso).

GSO đã bị xóa khỏi TUN. Xem [Tính năng đã ngừng hỗ trợ](/deprecated/#tùy-chọn-gso-trong-tun).

#### 1.11.0-alpha.19

* Nâng cấp đầu ra WireGuard thành điểm cuối **1**
* Sửa lỗi và cải tiến

**1**:

Điểm cuối WireGuard mới kết hợp chức năng đầu vào và đầu ra. Đầu ra cũ sẽ bị xóa trong sing-box 1.13.0.

Xem [Điểm cuối](/configuration/endpoint/), [Điểm cuối WireGuard](/configuration/endpoint/wireguard/) và [Chuyển các trường đầu ra WireGuard sang tùy chọn định tuyến](/migration/#di-chuyển-đầu-ra-wireguard-sang-điểm-cuối-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Thêm cảnh báo về tính năng lỗi thời
* Sửa lỗi chuyển tiếp kết nối WebSocket qua proxy ở đầu vào HTTP/mixed
* Sửa lỗi và cải tiến

#### 1.11.0-alpha.18

* Sửa lỗi và cải tiến

#### 1.11.0-alpha.16

* Thêm tùy chọn DNS `cache_capacity` **1**
* Thêm các tùy chọn định tuyến `override_address` và `override_port` **2**
* Sửa lỗi và cải tiến

**1**:

Xem [DNS](/configuration/dns/#cache_capacity).

**2**:

Xem [Hành động quy tắc](/configuration/route/rule_action/#override_address) và [Chuyển các trường ghi đè đích sang tùy chọn định tuyến](/migration/#di-chuyển-các-trường-ghi-đè-đích-sang-tùy-chọn-định-tuyến-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Cải thiện khả năng kết nối qua nhiều mạng **1**
* Sửa lỗi và cải tiến

**1**:

Các tùy chọn mới cho phép bạn cấu hình chiến lược mạng linh hoạt.

Xem [Trường Dial](/configuration/shared/dial/#network_strategy), [Hành động quy tắc](/configuration/route/rule_action/#network_strategy) và [Định tuyến](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Thêm khả năng kết nối qua nhiều mạng **1**
* Sửa lỗi và cải tiến

**1**:

Tương tự chiến lược của Surge.

Các tùy chọn mới cho phép bạn kết nối qua nhiều giao diện mạng, ưu tiên hoặc chỉ dùng một loại giao diện và đặt thời gian chờ trước khi chuyển sang giao diện khác.

Xem [Trường Dial](/configuration/shared/dial/#network_strategy), [Hành động quy tắc](/configuration/route/rule_action/#network_strategy) và [Định tuyến](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Sửa lỗi và cải tiến

#### 1.11.0-alpha.12

* Gộp các tùy chọn định tuyến vào hành động định tuyến **1**
* Thêm các mục quy tắc `network_type`, `network_is_expensive` và `network_is_constrainted` **2**
* Sửa lỗi và cải tiến

**1**:

Các tùy chọn định tuyến trong hành động định tuyến DNS sẽ không còn bị coi là lỗi thời. Xem [Hành động định tuyến DNS](/configuration/dns/rule_action/).

Giờ đây, bạn cũng có thể cấu hình `udp_disable_domain_unmapping` và `udp_connect` trong hành động định tuyến. Xem [Hành động định tuyến](/configuration/route/rule_action/).

**2**:

Trong ứng dụng khách đồ họa, các mục quy tắc định tuyến mới cho phép bạn đối chiếu theo loại mạng (Wi-Fi, di động, v.v.), kiểm tra xem mạng có tính cước cao hay không và Chế độ dữ liệu thấp có đang bật hay không.

Xem [Quy tắc định tuyến](/configuration/route/rule/), [Quy tắc định tuyến DNS](/configuration/dns/rule/) và [Quy tắc không đầu](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Cải thiện khả năng tương thích của TUN **1**
* Sửa lỗi và cải tiến

**1**:

Khi bật ngăn xếp TUN `gvisor`, ngay cả khi yêu cầu vượt qua bước định tuyến, nếu không thể thiết lập kết nối đầu ra thì cũng không cần thiết lập kết nối đầu vào và hệ thống sẽ trả về TCP RST.

#### 1.11.0-alpha.7

* Ra mắt hành động quy tắc **1**

**1**:

Các hành động quy tắc mới thay thế các trường đầu vào cũ và các trường đầu ra đặc biệt, đồng thời có thể dùng để khớp trước **2**.

Xem [Quy tắc](/configuration/route/rule/), [Hành động quy tắc](/configuration/route/rule_action/), [Quy tắc DNS](/configuration/dns/rule/) và [Hành động quy tắc DNS](/configuration/dns/rule_action/).

Để biết cách di chuyển, xem [Chuyển các đầu ra đặc biệt cũ sang hành động quy tắc](/migration/#di-chuyển-các-đầu-ra-đặc-biệt-cũ-sang-hành-động-quy-tắc-migrate-legacy-special-outbounds-to-rule-actions), [Chuyển các trường đầu vào cũ sang hành động quy tắc](/migration/#di-chuyển-các-trường-đầu-vào-cũ-sang-hành-động-quy-tắc-migrate-legacy-inbound-fields-to-rule-actions) và [Chuyển các tùy chọn định tuyến DNS cũ sang hành động quy tắc](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Tương tự tính năng khớp trước của Surge.

Cụ thể, để cải thiện khả năng tương thích của TUN, các hành động quy tắc mới cho phép bạn từ chối kết nối trước khi thiết lập bằng TCP RST (với kết nối TCP) hoặc thông báo ICMP không thể truy cập cổng (với gói tin UDP).

Xem [Hành động quy tắc](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Cập nhật quic-go lên v0.48.1
* Thiết lập đúng cổng mạng cho TUN
* Sửa lỗi và cải tiến

#### 1.11.0-alpha.2

* Thêm cảnh báo khi dùng các tính năng lỗi thời
* Sửa lỗi và cải tiến

#### 1.11.0-alpha.1

* Cập nhật quic-go lên v0.48.0
* Sửa lỗi và cải tiến

### 1.10.1

* Sửa lỗi và cải tiến

### 1.10.0

Những thay đổi quan trọng kể từ 1.9:

* Ra mắt tính năng tự động chuyển hướng **1**
* Thêm hỗ trợ AdGuard DNS Filter **2**
* Gộp các trường địa chỉ của TUN **3**
* Cho phép tùy chỉnh `auto-route` và `auto-redirect` **4**
* Ngừng hỗ trợ go1.18 và go1.19 **5**
* Cho phép dấu phẩy ở cuối danh sách và đối tượng trong cấu hình JSON
* Cải tiến các bộ nhận diện giao thức **6**
* Thêm loại bộ quy tắc mới `inline` **7**
* Thêm tùy chọn kiểm soát truy cập cho Clash API **8**
* Thêm mục quy tắc lọc địa chỉ DNS `rule_set_ip_cidr_accept_empty` **9**
* Thêm hỗ trợ tự động tải lại bộ quy tắc cục bộ
* Cập nhật cách sử dụng fsnotify **10**
* Thêm hỗ trợ địa chỉ IP cho lệnh `rule-set match`
* Thêm lệnh `rule-set decompile`
* Thêm mục quy tắc `process_path_regex`
* Cập nhật uTLS lên v1.6.7 **11**
* Tối ưu mức sử dụng bộ nhớ của các bộ quy tắc **12**

**1**:

Tính năng tự động chuyển hướng mới cho phép TUN tự động cấu hình chuyển hướng kết nối để cải thiện hiệu năng proxy.

Khi bật tự động chuyển hướng, các tùy chọn tập địa chỉ định tuyến mới cho phép bạn tự động thiết lập trên tường lửa các quy tắc CIDR của IP đích lấy từ bộ quy tắc chỉ định.

Tùy theo cấu hình, các đích được chỉ định hoặc các đích còn lại sẽ bỏ qua các tuyến của sing-box để đạt hiệu năng cao hơn (chẳng hạn như duy trì khả năng xử lý lưu lượng trực tiếp bằng phần cứng trên bộ định tuyến).

Xem [TUN](/configuration/inbound/tun).

**2**:

Tính năng mới cho phép bạn dùng danh sách AdGuard DNS Filter trong sing-box mà không cần AdGuard Home.

Xem [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Xem [Di chuyển](/migration/#các-trường-địa-chỉ-tun-được-hợp-nhất-tun-address-fields-are-merged).

**4**:

Xem [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) và [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.20 để biên dịch sing-box 1.10.0.

**6**:

Bổ sung bộ nhận diện BitTorrent, DTLS, RDP và SSH.

Bộ nhận diện QUIC hiện có thể trích xuất đúng tên máy chủ từ yêu cầu của Chromium và nhận diện các ứng dụng khách QUIC phổ biến như Chromium, Safari, Firefox, quic-go (kể cả uquic giả dạng Chrome).

**7**:

Loại [bộ quy tắc](/configuration/rule-set/) mới inline (cũng là loại mặc định mới) cho phép bạn viết trực tiếp các quy tắc không đầu mà không cần tạo tệp bộ quy tắc.

**8**:

Với các tùy chọn kiểm soát truy cập mới, bạn có thể cho phép bảng điều khiển Clash truy cập Clash API trên mạng cục bộ và tự giới hạn những trang web được truy cập API thay vì mở cho tất cả.

Xem [Clash API](/configuration/experimental/clash-api/).

**9**:

Xem [Quy tắc DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box hiện dùng fsnotify đúng cách và sẽ không ngừng theo dõi khi tệp đích bị xóa hoặc được tạo lại bằng thao tác đổi tên (ví dụ `mv`).

Thay đổi này ảnh hưởng đến mọi tùy chọn đường dẫn hỗ trợ tải lại, bao gồm `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` và `rule_set.path`.

**11**:

Một số dấu vân tay Chrome cũ đã bị xóa và sẽ chuyển về chrome. Xem [uTLS](/configuration/shared/tls#utls).

**12**:

Xem [Định dạng nguồn](/configuration/rule-set/source-format/#version).

### 1.9.7

* Sửa lỗi và cải tiến

#### 1.10.0-beta.11

* Cập nhật uTLS lên v1.6.7 **1**

**1**:

Một số dấu vân tay Chrome cũ đã bị xóa và sẽ chuyển về chrome. Xem [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Thêm mục quy tắc `process_path_regex`
* Sửa lỗi và cải tiến

_Các bản sing-box độc lập cho macOS (>=1.9.5/<1.10.0-beta.11) hiện không khởi động được và không báo lỗi. Bạn phải tự cấp quyền **Truy cập toàn bộ ổ đĩa** cho phần mở rộng hệ thống để ứng dụng khởi động. Nguyên nhân có thể là do Apple thay đổi chính sách bảo mật. Chúng tôi sẽ thông báo cho người dùng trong các phiên bản sau._

### 1.9.6

* Sửa lỗi và cải tiến

### 1.9.5

* Cập nhật quic-go lên v0.47.0
* Sửa lỗi trình kết nối trực tiếp không phân giải tên miền
* Sửa lỗi không trả về thông báo lỗi khi truy xuất bộ nhớ đệm DNS trống
* Sửa lỗi biên dịch với go1.23
* Sửa lỗi bộ nhận diện giao thức cho luồng dữ liệu
* Sửa lỗi chuyển hướng sai trong clash-api
* Khắc phục rò rỉ kênh sự kiện WireGuard
* Sửa lỗi kết nối dùng bộ nhớ đệm làm mất thời hạn đọc
* Sửa lỗi chọn giao diện đã ngắt kết nối làm giao diện mặc định trên Windows
* Cập nhật mã định danh gói ứng dụng cho các ứng dụng khách trên nền tảng Apple **1**

**1**:

Xem [Di chuyển](/migration/#cập-nhật-bundle-identifier-trong-các-ứng-dụng-khách-nền-tảng-apple-bundle-identifier-updates-in-apple-platform-clients).

Chúng tôi vẫn đang đưa tất cả ứng dụng sing-box trở lại App Store và dự kiến hoàn tất trong vòng một tuần (SFI đã có trên App Store, các ứng dụng khác đã có trên TestFlight).

#### 1.10.0-beta.8

* Sửa lỗi và cải tiến

_Nhờ sự trợ giúp của một người dùng trên mạng, chúng tôi đang đưa các ứng dụng sing-box trở lại App Store và dự kiến hoàn tất trong vòng một tháng (hiện đã có trên TestFlight)._

#### 1.10.0-beta.7

* Cập nhật quic-go lên v0.47.0
* Sửa lỗi và cải tiến

#### 1.10.0-beta.6

* Thêm bộ nhận diện RDP
* Sửa lỗi và cải tiến

#### 1.10.0-beta.5

* Thêm hỗ trợ PNA cho [Clash API](/configuration/experimental/clash-api/)
* Sửa lỗi và cải tiến

#### 1.10.0-beta.3

* Thêm bộ nhận diện SSH
* Sửa lỗi và cải tiến

#### 1.10.0-beta.2

* Biên dịch bằng go1.23
* Sửa lỗi và cải tiến

### 1.9.4

* Cập nhật quic-go lên v0.46.0
* Cập nhật cơ chế kiểm soát tắc nghẽn BBR của Hysteria2
* Lọc ipv4hint/ipv6hint trong bản ghi HTTPS theo chiến lược tên miền
* Sửa lỗi ứng dụng bị dừng đột ngột trên Android khi dùng quy tắc tiến trình
* Sửa lỗi quy tắc lọc địa chỉ chấp nhận truy vấn không phải IP
* Sửa lỗi máy chủ UDP cho đầu vào Shadowsocks AEAD nhiều người dùng
* Sửa danh sách giao thức mặc định cho lớp truyền tải QUIC của V2Ray
* Sửa giá trị kết thúc mặc định trong các tùy chọn cấu hình dải cổng
* Sửa lỗi đặt lại các lớp truyền tải V2Ray
* Sửa lỗi panic do bộ quy tắc tạo khóa trùng lặp cho `domain_suffix`
* Khắc phục rò rỉ kết nối UDP khi nhận diện giao thức
* Sửa lỗi và cải tiến

_Do sự cố với tài khoản nhà phát triển Apple của chúng tôi, các ứng dụng sing-box trên nền tảng Apple tạm thời không thể tải xuống hoặc cập nhật. Nếu công ty hoặc tổ chức của bạn sẵn lòng giúp chúng tôi trở lại App Store, vui lòng [liên hệ với chúng tôi](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Cập nhật quic-go lên v0.46.0
* Sửa lỗi và cải tiến

#### 1.10.0-alpha.25

* Thêm hỗ trợ AdGuard DNS Filter **1**

**1**:

Tính năng mới cho phép bạn dùng danh sách AdGuard DNS Filter trong sing-box mà không cần AdGuard Home.

Xem [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Thêm hỗ trợ Chromium cho bộ nhận diện QUIC
* Thêm khả năng xác định loại máy khách cho bộ nhận diện QUIC **1**
* Sửa lỗi và cải tiến

**1**:

Bộ nhận diện QUIC hiện có thể trích xuất đúng tên máy chủ từ yêu cầu của Chromium và nhận diện các ứng dụng khách QUIC phổ biến như Chromium, Safari, Firefox, quic-go (kể cả uquic giả dạng Chrome).

Xem [Nhận diện giao thức](/configuration/route/sniff/) và [Quy tắc định tuyến](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Tối ưu mức sử dụng bộ nhớ của các bộ quy tắc **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Định dạng nguồn](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Thêm bộ nhận diện DTLS
* Sửa lỗi và cải tiến

#### 1.10.0-alpha.19

* Thêm lệnh `rule-set decompile`
* Thêm hỗ trợ địa chỉ IP cho lệnh `rule-set match`
* Sửa lỗi và cải tiến

#### 1.10.0-alpha.18

* Thêm loại bộ quy tắc mới `inline` **1**
* Thêm hỗ trợ tự động tải lại bộ quy tắc cục bộ
* Cập nhật cách sử dụng fsnotify **2**
* Sửa lỗi và cải tiến

**1**:

Loại [bộ quy tắc](/configuration/rule-set/) mới inline (cũng là loại mặc định mới) cho phép bạn viết trực tiếp các quy tắc không đầu mà không cần tạo tệp bộ quy tắc.

**2**:

sing-box hiện dùng fsnotify đúng cách và sẽ không ngừng theo dõi khi tệp đích bị xóa hoặc được tạo lại bằng thao tác đổi tên (ví dụ `mv`).

Thay đổi này ảnh hưởng đến mọi tùy chọn đường dẫn hỗ trợ tải lại, bao gồm `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` và `rule_set.path`.

#### 1.10.0-alpha.17

* Một số thay đổi gây xáo trộn **1**
* Đổi tên các mục quy tắc `rule_set_ipcidr_match_source` **2**
* Thêm mục quy tắc lọc địa chỉ DNS `rule_set_ip_cidr_accept_empty` **3**
* Cập nhật quic-go lên v0.45.1
* Sửa lỗi và cải tiến

**1**:

Một số tính năng có thể không còn hoạt động. Hãy chủ động báo cáo các vấn đề bạn gặp phải với phiên bản này.

**2**:

Các mục `rule_set_ipcidr_match_source` trong quy tắc định tuyến và DNS được đổi tên thành `rule_set_ip_cidr_match_source`. Tên cũ sẽ bị xóa trong sing-box 1.11.0.

**3**:

Xem [Quy tắc DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Cho phép tùy chỉnh `auto-route` và `auto-redirect` **1**
* Sửa lỗi và cải tiến

**1**:

Xem [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) và [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Gộp các trường địa chỉ của TUN **1**
* Hỗ trợ tập địa chỉ định tuyến cho tính năng tự động chuyển hướng **2**

**1**:

Xem [Di chuyển](/migration/#các-trường-địa-chỉ-tun-được-hợp-nhất-tun-address-fields-are-merged).

**2**:

Tính năng mới cho phép bạn tự động thiết lập trên tường lửa các quy tắc CIDR của IP đích lấy từ các bộ quy tắc chỉ định.

Tùy theo cấu hình, các đích được chỉ định hoặc các đích còn lại sẽ bỏ qua các tuyến của sing-box để đạt hiệu năng cao hơn (chẳng hạn như duy trì khả năng xử lý lưu lượng trực tiếp bằng phần cứng trên bộ định tuyến).

Xem [route_address_set](/configuration/inbound/tun/#route_address_set) và [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Sửa lỗi tự động chuyển hướng cấu hình sai chuỗi forward của nftables
* Sửa lỗi và cải tiến

### 1.9.3

* Sửa lỗi và cải tiến

#### 1.10.0-alpha.10

* Sửa lỗi và cải tiến

### 1.9.2

* Sửa lỗi và cải tiến

#### 1.10.0-alpha.8

* Ngừng hỗ trợ go1.18 và go1.19 **1**
* Cập nhật quic-go lên v0.45.0
* Cập nhật cơ chế kiểm soát tắc nghẽn BBR của Hysteria2
* Sửa lỗi và cải tiến

**1**:

Do khó khăn trong việc bảo trì, cần ít nhất Go 1.20 để biên dịch sing-box 1.10.0.

### 1.9.1

* Sửa lỗi và cải tiến

#### 1.10.0-alpha.7

* Sửa lỗi và cải tiến

#### 1.10.0-alpha.5

* Cải tiến tính năng tự động chuyển hướng **1**

**1**:

Đã thêm hỗ trợ nftables và chuyển hướng truy vấn DNS.

Đầu vào TUN có bật `auto_route` và `auto_redirect` hiện hoạt động đúng như mong đợi trên bộ định tuyến **mà không cần can thiệp**.

#### 1.10.0-alpha.4

* Sửa lỗi tự động chuyển hướng **1**
* Cải tiến tính năng tự động định tuyến trên Linux **2**

**1**:

Đầu vào TUN có bật `auto_route` và `auto_redirect` hiện hoạt động đúng như mong đợi trên bộ định tuyến.

**2**:

Đầu vào TUN có bật `auto_route` và `strict_route` hiện hoạt động đúng như mong đợi trên bộ định tuyến và máy chủ, nhưng bạn cần cập nhật cách dùng [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Chuyển tính năng tự động chuyển hướng sang TUN **1**
* Sửa lỗi và cải tiến

**1**:

Đã thêm hỗ trợ Linux.

Xem [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Cho phép dấu phẩy ở cuối danh sách và đối tượng trong cấu hình JSON
* Thêm tính năng tự động chuyển hướng đơn giản cho Android **1**
* Thêm bộ nhận diện BitTorrent **2**

**1**:

Tính năng này cho phép bạn dùng đầu vào redirect trong ứng dụng khách sing-box cho Android và tự động cấu hình chuyển hướng TCP IPv4 qua su.

Tính năng này có thể giúp giảm triệu chứng cho một số người mắc chứng rối loạn ám ảnh cưỡng chế (OCD) vốn cho rằng redirect tiết kiệm điện năng hơn hẳn proxy HTTP của hệ thống.

Xem [Redirect](/configuration/inbound/redirect/).

**2**:

Xem [Nhận diện giao thức](/configuration/route/sniff/).

### 1.9.0

* Sửa lỗi và cải tiến

Những thay đổi quan trọng kể từ 1.8:

* Cập nhật cách hoạt động của `domain_suffix` **1**
* Cập nhật định dạng `process_path` trên Windows **2**
* Thêm các mục quy tắc DNS để lọc địa chỉ **3**
* Thêm hỗ trợ tùy chọn DNS `client-subnet` **4**
* Hỗ trợ lưu phản hồi DNS bị từ chối vào bộ nhớ đệm **5**
* Thêm tùy chọn `bypass_domain` và `search_domain` cho proxy HTTP của nền tảng **6**
* Bổ sung mục `rule_set_ipcidr_match_source` còn thiếu trong quy tắc DNS **7**
* Xử lý sự kiện nguồn điện của Windows
* Luôn tắt bộ nhớ đệm cho lớp truyền tải DNS fake-ip khi tắt `dns.independent_cache`
* Cải tiến cách cắt ngắn phản hồi DNS
* Cập nhật giao thức Hysteria
* Cập nhật quic-go lên v0.43.1
* Cập nhật gVisor lên 20240422.0
* Giảm thiểu tác động của các cuộc tấn công TunnelVision **8**

**1**:

Xem [Di chuyển](/migration/#cập-nhật-hành-vi-của-domain_suffix-domain_suffix-behavior-update).

**2**:

Xem [Di chuyển](/migration/#cập-nhật-định-dạng-process_path-trên-windows-process_path-format-update-on-windows).

**3**:

Tính năng DNS mới cho phép bạn bỏ qua proxy chính xác hơn đối với các trang web Trung Quốc thông qua **rò rỉ DNS**. Khi dùng phương pháp này, đừng dùng DNS cục bộ không mã hóa.

Xem [Các trường lọc địa chỉ cũ](/configuration/dns/rule#các-trường-bộ-lọc-địa-chỉ-cũ-legacy-address-filter-fields).

Đã cập nhật [Ví dụ cấu hình máy khách](/manual/proxy/client#bỏ-qua-lưu-lượng-cho-người-dùng-trung-quốc).

**4**:

Xem [DNS](/configuration/dns), [Máy chủ DNS](/configuration/dns/server) và [Quy tắc DNS](/configuration/dns/rule).

Vì tính năng này giúp tránh rò rỉ truy vấn DNS trong trường hợp nêu ở `alpha.1`, chúng tôi đã cập nhật [Ví dụ cấu hình máy khách](/manual/proxy/client#bỏ-qua-lưu-lượng-cho-người-dùng-trung-quốc).

**5**:

Tính năng mới cho phép bạn lưu kết quả kiểm tra của [các trường lọc địa chỉ cũ](/configuration/dns/rule/#các-trường-bộ-lọc-địa-chỉ-cũ-legacy-address-filter-fields) vào bộ nhớ đệm cho đến khi hết hạn.

**6**:

Xem đầu vào [TUN](/configuration/inbound/tun).

**7**:

Xem [Quy tắc DNS](/configuration/dns/rule/).

**8**:

Xem [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Sửa lỗi và cải tiến

#### 1.9.0-rc.20

* Ưu tiên `*_route_address` khi tự động định tuyến trên Linux
* Sửa lỗi `*_route_address` khi tự động định tuyến trên Darwin

#### 1.8.14

* Sửa lỗi panic trong Hysteria2
* Sửa lỗi và cải tiến

#### 1.9.0-rc.18

* Hỗ trợ tiền tố tùy chỉnh trong các tùy chọn mạng con máy khách EDNS0
* Sửa lỗi Hysteria2 dừng đột ngột
* Sửa lỗi hỏng dữ liệu `store_rdrc`
* Cập nhật quic-go lên v0.43.1
* Sửa lỗi và cải tiến

#### 1.9.0-rc.16

* Giảm thiểu tác động của các cuộc tấn công TunnelVision **1**
* Sửa lỗi và cải tiến

**1**:

Xem [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Sửa lỗi và cải tiến

#### 1.8.13

* Sửa lỗi ánh xạ fake-ip
* Sửa lỗi và cải tiến

#### 1.9.0-rc.14

* Sửa lỗi và cải tiến

#### 1.9.0-rc.13

* Cập nhật giao thức Hysteria
* Cập nhật quic-go lên v0.43.0
* Cập nhật gVisor lên 20240422.0
* Sửa lỗi và cải tiến

#### 1.8.12

* Đã có kho gói APT và DNF chính thức **1**
* Sửa MTU gói tin cho các giao thức QUIC
* Sửa lỗi và cải tiến

**1**:

Bao gồm cả bản ổn định và bản beta, xem <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Sửa lỗi và cải tiến

#### 1.8.11

* Sửa lỗi và cải tiến

#### 1.8.10

* Sửa lỗi và cải tiến

#### 1.9.0-beta.17

* Cập nhật `quic-go` lên v0.42.0
* Sửa lỗi và cải tiến

#### 1.9.0-beta.16

* Sửa lỗi và cải tiến

_Apple đã tạm chặn việc phân phối ứng dụng của chúng tôi qua TestFlight (có thể do có quá nhiều phiên bản beta). Hiện bạn không thể tham gia thử nghiệm, cài đặt hoặc cập nhật ứng dụng sing-box beta. Vui lòng kiên nhẫn chờ xử lý._

#### 1.9.0-beta.14

* Cập nhật gVisor lên 20240212.0-65-g71212d503
* Sửa lỗi và cải tiến

#### 1.8.9

* Sửa lỗi và cải tiến

#### 1.8.8

* Sửa lỗi và cải tiến

#### 1.9.0-beta.7

* Sửa lỗi và cải tiến

#### 1.9.0-beta.6

* Sửa lỗi các mục quy tắc DNS dùng để lọc địa chỉ **1**
* Sửa lỗi đầu ra DNS trả về dữ liệu sai
* Sửa lỗi và cải tiến

**1**:

Đã sửa lỗi quy tắc DNS lọc địa chỉ bị từ chối nhầm trong một số trường hợp. Nếu đã bật `store_rdrc` để lưu kết quả, bạn nên cân nhắc xóa tệp bộ nhớ đệm.

#### 1.8.7

* Sửa lỗi và cải tiến

#### 1.9.0-alpha.15

* Sửa lỗi và cải tiến

#### 1.9.0-alpha.14

* Cải tiến cách cắt ngắn phản hồi DNS
* Sửa lỗi và cải tiến

#### 1.9.0-alpha.13

* Sửa lỗi và cải tiến

#### 1.8.6

* Sửa lỗi và cải tiến

#### 1.9.0-alpha.12

* Xử lý sự kiện nguồn điện của Windows
* Luôn tắt bộ nhớ đệm cho lớp truyền tải DNS fake-ip khi tắt `dns.independent_cache`
* Sửa lỗi và cải tiến

#### 1.9.0-alpha.11

* Bổ sung mục `rule_set_ipcidr_match_source` còn thiếu trong quy tắc DNS **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Quy tắc DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Thêm tùy chọn `bypass_domain` và `search_domain` cho proxy HTTP của nền tảng **1**
* Sửa lỗi và cải tiến

**1**:

Xem đầu vào [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Hỗ trợ lưu phản hồi DNS bị từ chối vào bộ nhớ đệm **1**
* Sửa lỗi và cải tiến

**1**:

Tính năng mới cho phép bạn lưu kết quả kiểm tra của [các trường lọc địa chỉ cũ](/configuration/dns/rule/#các-trường-bộ-lọc-địa-chỉ-cũ-legacy-address-filter-fields) vào bộ nhớ đệm cho đến khi hết hạn.

#### 1.9.0-alpha.7

* Cập nhật gVisor lên 20240206.0
* Sửa lỗi và cải tiến

#### 1.9.0-alpha.6

* Sửa lỗi và cải tiến

#### 1.9.0-alpha.3

* Cập nhật `quic-go` lên v0.41.0
* Sửa lỗi và cải tiến

#### 1.9.0-alpha.2

* Thêm hỗ trợ tùy chọn DNS `client-subnet` **1**
* Sửa lỗi và cải tiến

**1**:

Xem [DNS](/configuration/dns), [Máy chủ DNS](/configuration/dns/server) và [Quy tắc DNS](/configuration/dns/rule).

Vì tính năng này giúp tránh rò rỉ truy vấn DNS trong trường hợp nêu ở `alpha.1`, chúng tôi đã cập nhật [Ví dụ cấu hình máy khách](/manual/proxy/client#bỏ-qua-lưu-lượng-cho-người-dùng-trung-quốc).

#### 1.9.0-alpha.1

* Cập nhật cách hoạt động của `domain_suffix` **1**
* Cập nhật định dạng `process_path` trên Windows **2**
* Thêm các mục quy tắc DNS để lọc địa chỉ **3**

**1**:

Xem [Di chuyển](/migration/#cập-nhật-hành-vi-của-domain_suffix-domain_suffix-behavior-update).

**2**:

Xem [Di chuyển](/migration/#cập-nhật-định-dạng-process_path-trên-windows-process_path-format-update-on-windows).

**3**:

Tính năng DNS mới cho phép bạn bỏ qua proxy chính xác hơn đối với các trang web Trung Quốc thông qua **rò rỉ DNS**. Khi dùng phương pháp này, đừng dùng DNS cục bộ không mã hóa.

Xem [Các trường lọc địa chỉ cũ](/configuration/dns/rule#các-trường-bộ-lọc-địa-chỉ-cũ-legacy-address-filter-fields).

Đã cập nhật [Ví dụ cấu hình máy khách](/manual/proxy/client#bỏ-qua-lưu-lượng-cho-người-dùng-trung-quốc).

#### 1.8.5

* Sửa lỗi và cải tiến

#### 1.8.4

* Sửa lỗi và cải tiến

#### 1.8.2

* Sửa lỗi và cải tiến

#### 1.8.1

* Sửa lỗi và cải tiến

### 1.8.0

* Sửa lỗi và cải tiến

Những thay đổi quan trọng kể từ 1.7:

* Tách cài đặt tệp bộ nhớ đệm khỏi Clash API thành các tùy chọn độc lập **1**
* Ra mắt [bộ quy tắc](/configuration/rule-set/) **2**
* Thêm các lệnh `sing-box geoip`, `sing-box geosite` và `sing-box rule-set` **3**
* Cho phép lồng các quy tắc logic **4**
* Tách `source_ip_is_private` và `ip_is_private` thành các quy tắc độc lập **5**
* Thêm thông tin ngữ cảnh vào thông báo lỗi giải mã JSON **6**
* Từ chối truy vấn fake-ip nội bộ **7**
* Thêm hỗ trợ GSO cho TUN và giao diện hệ thống của WireGuard **8**
* Thêm `idle_timeout` cho đầu ra URLTest **9**
* Thêm cơ chế phát hiện vòng lặp đơn giản
* Tối ưu mức sử dụng bộ nhớ của các kết nối nhàn rỗi
* Cập nhật uTLS lên 1.5.4 **10**
* Cập nhật các thư viện phụ thuộc **11**

**1**:

Xem [Tệp bộ nhớ đệm](/configuration/experimental/cache-file/) và [Di chuyển](/migration/#di-chuyển-tệp-bộ-nhớ-đệm-từ-clash-api-sang-các-tùy-chọn-độc-lập-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Bộ quy tắc là một tập hợp quy tắc độc lập có thể biên dịch sang dạng nhị phân để cải thiện hiệu năng. So với tài nguyên GeoIP và Geosite cũ, bộ quy tắc có thể chứa nhiều loại quy tắc hơn, tải nhanh hơn, dùng ít bộ nhớ hơn và tự động cập nhật.

Xem [Định tuyến#rule_set](/configuration/route/#rule_set), [Quy tắc định tuyến](/configuration/route/rule/), [Quy tắc DNS](/configuration/dns/rule/), [Bộ quy tắc](/configuration/rule-set/), [Định dạng nguồn](/configuration/rule-set/source-format/) và [Quy tắc không đầu](/configuration/rule-set/headless-rule/).

Để di chuyển tài nguyên GEO, xem [Chuyển GeoIP sang bộ quy tắc](/migration/#di-chuyển-geoip-sang-bộ-quy-tắc-migrate-geoip-to-rule-sets) và [Chuyển Geosite sang bộ quy tắc](/migration/#di-chuyển-geosite-sang-bộ-quy-tắc-migrate-geosite-to-rule-sets).

**3**:

Các lệnh mới giúp quản lý tài nguyên GeoIP, Geosite và bộ quy tắc, đồng thời hỗ trợ bạn chuyển tài nguyên GEO sang bộ quy tắc.

**4**:

Trong quy tắc định tuyến, quy tắc DNS và loại quy tắc không đầu mới, giờ đây các quy tắc logic có thể lồng vào nhau.

**5**:

GeoIP chưa bao giờ có quốc gia `private`. Thực ra đây là quy tắc được triển khai bên trong V2Ray. Vì GeoIP đã được đánh dấu là lỗi thời, chúng tôi đã tách quy tắc này ra riêng. Xem [Di chuyển](/migration/#di-chuyển-geoip-sang-bộ-quy-tắc-migrate-geoip-to-rule-sets).

**6**:

Thông báo lỗi phân tích cú pháp JSON hiện bao gồm đường dẫn đến khóa hiện tại. Chỉ có hiệu lực khi biên dịch bằng Go 1.21 trở lên.

**7**:

Mọi truy vấn DNS nội bộ hiện đều bỏ qua quy tắc DNS có `server` thuộc loại `fakeip` và máy chủ DNS mặc định không còn được phép là `fakeip`.

Thay đổi này nhằm ngăn cách sử dụng sai và về cơ bản bạn không cần làm gì.

**8**:

Xem đầu vào [TUN](/configuration/inbound/tun/) và đầu ra [WireGuard](/configuration/outbound/wireguard/).

**9**:

Khi URLTest không hoạt động trong một khoảng thời gian nhất định, việc kiểm tra độ trễ theo lịch sẽ tạm dừng.

**10**:

Đã thêm một số [dấu vân tay](/configuration/shared/tls#utls) mới. Ngoài ra, kể từ bản phát hành này, uTLS yêu cầu ít nhất Go 1.20.

**11**:

Cập nhật `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` và `wireguard-go` lên bản mới nhất, `quic-go` lên `0.40.1` và `gvisor` lên `20231204.0`

#### 1.8.0-rc.11

* Sửa lỗi và cải tiến

#### 1.7.8

* Sửa lỗi và cải tiến

#### 1.8.0-rc.10

* Sửa lỗi và cải tiến

#### 1.7.7

* Sửa cách kiểm tra tính hợp lệ của `path` trong lớp truyền tải V2Ray **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Lớp truyền tải V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Sửa lỗi và cải tiến

#### 1.8.0-rc.3

* Sửa cách kiểm tra tính hợp lệ của `path` trong lớp truyền tải V2Ray **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Lớp truyền tải V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Sửa lỗi và cải tiến

#### 1.8.0-rc.1

* Sửa lỗi và cải tiến

#### 1.8.0-beta.9

* Thêm cơ chế phát hiện vòng lặp đơn giản
* Sửa lỗi và cải tiến

#### 1.7.5

* Sửa lỗi và cải tiến

#### 1.8.0-alpha.17

* Thêm hỗ trợ GSO cho TUN và giao diện hệ thống của WireGuard **1**
* Cập nhật uTLS lên 1.5.4 **2**
* Cập nhật các thư viện phụ thuộc **3**
* Sửa lỗi và cải tiến

**1**:

Xem đầu vào [TUN](/configuration/inbound/tun/) và đầu ra [WireGuard](/configuration/outbound/wireguard/).

**2**:

Đã thêm một số [dấu vân tay](/configuration/shared/tls#utls) mới. Ngoài ra, kể từ bản phát hành này, uTLS yêu cầu ít nhất Go 1.20.

**3**:

Cập nhật `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` và `wireguard-go` lên bản mới nhất, còn `gvisor` lên `20231204.0`

Có thể có thứ gì đó sẽ hỏng, chúc bạn may mắn!

#### 1.7.4

* Sửa lỗi và cải tiến

_Do thời gian chờ quá lâu, chúng tôi quyết định phát hành phiên bản này mà không chờ Apple App Store phê duyệt. Vì vậy, bản cập nhật cho các nền tảng Apple sẽ đến muộn hơn._

#### 1.8.0-alpha.16

* Sửa lỗi và cải tiến

#### 1.8.0-alpha.15

* Một số thay đổi gây xáo trộn **1**
* Sửa lỗi và cải tiến

**1**:

Thay đổi này nhằm tối ưu mức sử dụng bộ nhớ của các kết nối nhàn rỗi và có thể có tác dụng với các giao thức sau:

| Giao thức | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Máy chủ proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Ghép kênh | ✗ | ✓ |
| TLS thuần (Trojan/VLESS không có giao thức con bổ sung) | ✓ | /                |
| Các giao thức khác | ✗ | ✗ |

Đồng thời, mọi tính năng hiện có đều có thể gặp trục trặc. Hãy chủ động báo cáo các vấn đề bạn gặp phải với phiên bản này.

#### 1.8.0-alpha.13

* Sửa lỗi và cải tiến

#### 1.8.0-alpha.10

* Thêm `idle_timeout` cho đầu ra URLTest **1**
* Sửa lỗi và cải tiến

**1**:

Khi URLTest không hoạt động trong một khoảng thời gian nhất định, việc kiểm tra độ trễ theo lịch sẽ tạm dừng.

#### 1.7.2

* Sửa lỗi và cải tiến

#### 1.8.0-alpha.8

* Thêm thông tin ngữ cảnh vào thông báo lỗi giải mã JSON **1**
* Từ chối truy vấn fake-ip nội bộ **2**
* Sửa lỗi và cải tiến

**1**:

Thông báo lỗi phân tích cú pháp JSON hiện bao gồm đường dẫn đến khóa hiện tại. Chỉ có hiệu lực khi biên dịch bằng Go 1.21 trở lên.

**2**:

Mọi truy vấn DNS nội bộ hiện đều bỏ qua quy tắc DNS có `server` thuộc loại `fakeip` và máy chủ DNS mặc định không còn được phép là `fakeip`.

Thay đổi này nhằm ngăn cách sử dụng sai và về cơ bản bạn không cần làm gì.

#### 1.8.0-alpha.7

* Sửa lỗi và cải tiến

#### 1.7.1

* Sửa lỗi và cải tiến

#### 1.8.0-alpha.6

* Sửa logic đối chiếu bộ quy tắc **1**
* Sửa lỗi và cải tiến

**1**:

Giờ đây, về mặt logic, có thể coi các quy tắc trong mục `rule_set` là một phần của quy tắc sử dụng bộ quy tắc đó, thay vì luôn áp dụng phép AND.

#### 1.8.0-alpha.5

* Khởi tạo song song các bộ quy tắc
* Tách `source_ip_is_private` và `ip_is_private` thành các quy tắc độc lập **1**

**1**:

GeoIP chưa bao giờ có quốc gia `private`. Thực ra đây là quy tắc được triển khai bên trong V2Ray. Vì GeoIP đã được đánh dấu là lỗi thời, chúng tôi đã tách quy tắc này ra riêng. Xem [Di chuyển](/migration/#di-chuyển-geoip-sang-bộ-quy-tắc-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Tách cài đặt tệp bộ nhớ đệm khỏi Clash API thành các tùy chọn độc lập **1**
* Ra mắt [bộ quy tắc](/configuration/rule-set/) **2**
* Thêm các lệnh `sing-box geoip`, `sing-box geosite` và `sing-box rule-set` **3**
* Cho phép lồng các quy tắc logic **4**

**1**:

Xem [Tệp bộ nhớ đệm](/configuration/experimental/cache-file/) và [Di chuyển](/migration/#di-chuyển-tệp-bộ-nhớ-đệm-từ-clash-api-sang-các-tùy-chọn-độc-lập-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Bộ quy tắc là một tập hợp quy tắc độc lập có thể biên dịch sang dạng nhị phân để cải thiện hiệu năng. So với tài nguyên GeoIP và Geosite cũ, bộ quy tắc có thể chứa nhiều loại quy tắc hơn, tải nhanh hơn, dùng ít bộ nhớ hơn và tự động cập nhật.

Xem [Định tuyến#rule_set](/configuration/route/#rule_set), [Quy tắc định tuyến](/configuration/route/rule/), [Quy tắc DNS](/configuration/dns/rule/), [Bộ quy tắc](/configuration/rule-set/), [Định dạng nguồn](/configuration/rule-set/source-format/) và [Quy tắc không đầu](/configuration/rule-set/headless-rule/).

Để di chuyển tài nguyên GEO, xem [Chuyển GeoIP sang bộ quy tắc](/migration/#di-chuyển-geoip-sang-bộ-quy-tắc-migrate-geoip-to-rule-sets) và [Chuyển Geosite sang bộ quy tắc](/migration/#di-chuyển-geosite-sang-bộ-quy-tắc-migrate-geosite-to-rule-sets).

**3**:

Các lệnh mới giúp quản lý tài nguyên GeoIP, Geosite và bộ quy tắc, đồng thời hỗ trợ bạn chuyển tài nguyên GEO sang bộ quy tắc.

**4**:

Trong quy tắc định tuyến, quy tắc DNS và loại quy tắc không đầu mới, giờ đây các quy tắc logic có thể lồng vào nhau.

### 1.7.0

* Sửa lỗi và cải tiến

Những thay đổi quan trọng kể từ 1.6:

* Thêm [hỗ trợ loại trừ tuyến](/configuration/inbound/tun/) cho đầu vào TUN
* Thêm [tùy chọn lắng nghe của đầu vào](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Thêm hỗ trợ [lớp truyền tải HTTPUpgrade của V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Chuyển máy chủ ghép kênh và UoT sang đầu vào **3**
* Thêm hỗ trợ TCP Brutal cho ghép kênh **4**
* Thêm các quy tắc định tuyến và DNS `wifi_ssid` và `wifi_bssid` **5**
* Cập nhật quic-go lên v0.40.0
* Cập nhật gVisor lên 20231113.0

**1**:

Khi bật tùy chọn này, với yêu cầu proxy UDP có đích là tên miền, phản hồi sẽ chứa địa chỉ gốc của gói tin thay cho tên miền đã ánh xạ.

Tùy chọn này giúp tương thích với các máy khách không hỗ trợ nhận gói UDP có địa chỉ dạng tên miền, chẳng hạn như Surge.

**2**:

Được giới thiệu trong V2Ray 5.10.0.

Lớp truyền tải HTTPUpgrade mới có hiệu năng cao hơn WebSocket và phù hợp hơn cho việc lạm dụng CDN.

**3**:

Kể từ 1.7.0, tính năng ghép kênh không còn được bật theo mặc định. Bạn cần bật rõ ràng trong các tùy chọn đầu vào.

**4**

Thuật toán kiểm soát tắc nghẽn Brutal của Hysteria dùng cho TCP. Bạn cần cài đặt mô-đun nhân trên máy chủ Linux. Xem [TCP Brutal](/configuration/shared/tcp-brutal/) để biết chi tiết.

**5**:

Chỉ hỗ trợ trong ứng dụng khách đồ họa trên Android và các nền tảng Apple.

#### 1.7.0-rc.3

* Sửa lỗi và cải tiến

#### 1.6.7

* macOS: Thêm nút gỡ cài đặt SystemExtension trong ứng dụng khách đồ họa độc lập
* Sửa lỗi thiếu ngữ cảnh người dùng UDP ở đầu vào TUIC/Hysteria2
* Sửa lỗi và cải tiến

#### 1.7.0-rc.2

* Sửa lỗi thiếu ngữ cảnh người dùng UDP ở đầu vào TUIC/Hysteria2
* macOS: Thêm nút gỡ cài đặt SystemExtension trong ứng dụng khách đồ họa độc lập

#### 1.6.6

* Sửa lỗi và cải tiến

#### 1.7.0-rc.1

* Sửa lỗi và cải tiến

#### 1.7.0-beta.5

* Cập nhật gVisor lên 20231113.0
* Sửa lỗi và cải tiến

#### 1.7.0-beta.4

* Thêm các quy tắc định tuyến và DNS `wifi_ssid` và `wifi_bssid` **1**
* Sửa lỗi và cải tiến

**1**:

Chỉ hỗ trợ trong ứng dụng khách đồ họa trên Android và các nền tảng Apple.

#### 1.7.0-beta.3

* Sửa lỗi đặt lại nhầm các giá trị TTL bằng 0
* Sửa lỗi và cải tiến

#### 1.6.5

* Sửa lỗi ứng dụng dừng đột ngột khi xác thực đầu vào TUIC thất bại
* Sửa lỗi và cải tiến

#### 1.7.0-beta.2

* Sửa lỗi ứng dụng dừng đột ngột khi xác thực đầu vào TUIC thất bại
* Cập nhật quic-go lên v0.40.0
* Sửa lỗi và cải tiến

#### 1.6.4

* Sửa lỗi và cải tiến

#### 1.7.0-beta.1

* Sửa lỗi và cải tiến

#### 1.6.3

* iOS/Android: Sửa lỗi tự động cập nhật hồ sơ
* Sửa lỗi và cải tiến

#### 1.7.0-alpha.11

* iOS/Android: Sửa lỗi tự động cập nhật hồ sơ
* Sửa lỗi và cải tiến

#### 1.7.0-alpha.10

* Sửa lỗi tcp-brutal không hoạt động với TLS
* Sửa lỗi ứng dụng khách Android không đóng trong một số trường hợp
* Sửa lỗi và cải tiến

#### 1.6.2

* Sửa lỗi và cải tiến

#### 1.6.1

* [Ứng dụng khách Android](/clients/android/) của chúng tôi đã có trên Google Play Store ▶️
* Sửa lỗi và cải tiến

#### 1.7.0-alpha.6

* Sửa lỗi và cải tiến

#### 1.7.0-alpha.4

* Chuyển máy chủ ghép kênh và UoT sang đầu vào **1**
* Thêm hỗ trợ TCP Brutal cho ghép kênh **2**

**1**:

Kể từ 1.7.0, tính năng ghép kênh không còn được bật theo mặc định. Bạn cần bật rõ ràng trong các tùy chọn đầu vào.

**2**

Thuật toán kiểm soát tắc nghẽn Brutal của Hysteria dùng cho TCP. Bạn cần cài đặt mô-đun nhân trên máy chủ Linux. Xem [TCP Brutal](/configuration/shared/tcp-brutal/) để biết chi tiết.

#### 1.7.0-alpha.3

* Thêm hỗ trợ [lớp truyền tải HTTPUpgrade của V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Sửa lỗi và cải tiến

**1**:

Được giới thiệu trong V2Ray 5.10.0.

Lớp truyền tải HTTPUpgrade mới có hiệu năng cao hơn WebSocket và phù hợp hơn cho việc lạm dụng CDN.

### 1.6.0

* Sửa lỗi và cải tiến

Những thay đổi quan trọng kể từ 1.5:

* [Ứng dụng khách Apple tvOS](/clients/apple/) của chúng tôi đã có trên App Store 🍎
* Cập nhật cơ chế kiểm soát tắc nghẽn BBR cho TUIC và Hysteria2 **1**
* Cập nhật cơ chế kiểm soát tắc nghẽn Brutal cho Hysteria2
* Thêm tùy chọn `brutal_debug` cho Hysteria2
* Cập nhật giao thức Hysteria cũ **2**
* Thêm lệnh tạo cặp khóa TLS tự ký
* Xóa các [tính năng đã ngừng hỗ trợ](/deprecated/) theo thỏa thuận

**1**:

Chưa có bản triển khai nào của cơ chế kiểm soát tắc nghẽn BBR bằng Go được rà soát hoặc kiểm thử đơn vị. Bản cập nhật này nhằm khắc phục các lỗi khi gửi nhiều lần trong bản triển khai cũ và có thể phát sinh vấn đề mới.

**2**

Sau khi trao đổi với tác giả ban đầu, chúng tôi đã cập nhật cơ chế kiểm soát tắc nghẽn Brutal và các tham số giao thức QUIC của giao thức cũ (Hysteria 1) cho nhất quán với Hysteria 2

#### 1.7.0-alpha.2

* Sửa các lỗi phát sinh từ 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Thêm [hỗ trợ loại trừ tuyến](/configuration/inbound/tun/) cho đầu vào TUN
* Thêm [tùy chọn lắng nghe của đầu vào](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Sửa lỗi và cải tiến

**1**:

Khi bật tùy chọn này, với yêu cầu proxy UDP có đích là tên miền, phản hồi sẽ chứa địa chỉ gốc của gói tin thay cho tên miền đã ánh xạ.

Tùy chọn này giúp tương thích với các máy khách không hỗ trợ nhận gói UDP có địa chỉ dạng tên miền, chẳng hạn như Surge.

#### 1.5.5

* Sửa lỗi `auto_route` cho IPv6 trên Linux **1**
* Thêm bản dựng cho các hệ thống Windows và macOS cũ **2**
* Sửa lỗi và cải tiến

**1**:

Khi bật `auto_route` và tắt `strict_route`, giờ đây có thể truy cập thiết bị từ các địa chỉ IPv6 bên ngoài.

**2**:

Biên dịch bằng Go 1.20, phiên bản cuối cùng chạy được trên Windows 7, 8, Server 2008, Server 2012 và macOS 10.13 High Sierra, 10.14 Mojave.

#### 1.6.0-rc.4

* Sửa lỗi và cải tiến

#### 1.6.0-rc.1

* Thêm bản dựng cho các hệ thống Windows và macOS cũ **1**
* Sửa lỗi và cải tiến

**1**:

Biên dịch bằng Go 1.20, phiên bản cuối cùng chạy được trên Windows 7, 8, Server 2008, Server 2012 và macOS 10.13 High Sierra, 10.14 Mojave.

#### 1.6.0-beta.4

* Sửa lỗi `auto_route` cho IPv6 trên Linux **1**
* Sửa lỗi và cải tiến

**1**:

Khi bật `auto_route` và tắt `strict_route`, giờ đây có thể truy cập thiết bị từ các địa chỉ IPv6 bên ngoài.

#### 1.5.4

* Sửa lỗi bộ nhớ đệm Clash khiến ứng dụng dừng đột ngột trên thiết bị arm32
* Sửa lỗi và cải tiến

#### 1.6.0-beta.3

* Cập nhật giao thức Hysteria cũ **1**
* Sửa lỗi và cải tiến

**1**

Sau khi trao đổi với tác giả ban đầu, chúng tôi đã cập nhật cơ chế kiểm soát tắc nghẽn Brutal và các tham số giao thức QUIC của giao thức cũ (Hysteria 1) cho nhất quán với Hysteria 2

#### 1.6.0-beta.2

* Thêm lệnh tạo cặp khóa TLS tự ký
* Cập nhật cơ chế kiểm soát tắc nghẽn Brutal cho Hysteria2
* Sửa lỗi bộ nhớ đệm Clash khiến ứng dụng dừng đột ngột trên thiết bị arm32
* Cập nhật golang.org/x/net lên v0.17.0
* Sửa lỗi và cải tiến

#### 1.6.0-beta.3

* Cập nhật giao thức Hysteria cũ **1**
* Sửa lỗi và cải tiến

**1**

Sau khi trao đổi với tác giả ban đầu, chúng tôi đã cập nhật cơ chế kiểm soát tắc nghẽn Brutal và các tham số giao thức QUIC của giao thức cũ (Hysteria 1) cho nhất quán với Hysteria 2

#### 1.6.0-beta.2

* Thêm lệnh tạo cặp khóa TLS tự ký
* Cập nhật cơ chế kiểm soát tắc nghẽn Brutal cho Hysteria2
* Sửa lỗi bộ nhớ đệm Clash khiến ứng dụng dừng đột ngột trên thiết bị arm32
* Cập nhật golang.org/x/net lên v0.17.0
* Sửa lỗi và cải tiến

#### 1.5.3

* Khắc phục vấn đề tương thích với Android 14
* Sửa lỗi và cải tiến

#### 1.6.0-beta.1

* Sửa lỗi và cải tiến

#### 1.6.0-alpha.5

* Khắc phục vấn đề tương thích với Android 14
* Cập nhật cơ chế kiểm soát tắc nghẽn BBR cho TUIC và Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

Chưa có bản triển khai nào của cơ chế kiểm soát tắc nghẽn BBR bằng Go được rà soát hoặc kiểm thử đơn vị. Bản cập nhật này nhằm khắc phục lỗi rò rỉ bộ nhớ trong bản triển khai mới được giới thiệu ở 1.6.0-alpha.1 và có thể phát sinh vấn đề mới.

#### 1.6.0-alpha.4

* Thêm tùy chọn `brutal_debug` cho Hysteria2
* Sửa lỗi và cải tiến

#### 1.5.2

* [Ứng dụng khách Apple tvOS](/clients/apple/) của chúng tôi đã có trên App Store 🍎
* Sửa lỗi và cải tiến

#### 1.6.0-alpha.3

* Sửa lỗi và cải tiến

#### 1.6.0-alpha.2

* Sửa lỗi và cải tiến

#### 1.5.1

* Sửa lỗi và cải tiến

#### 1.6.0-alpha.1

* Cập nhật cơ chế kiểm soát tắc nghẽn BBR cho TUIC và Hysteria2 **1**
* Cập nhật quic-go lên v0.39.0
* Cập nhật gVisor lên 20230814.0
* Xóa các [tính năng đã ngừng hỗ trợ](/deprecated/) theo thỏa thuận
* Sửa lỗi và cải tiến

**1**:

Chưa có bản triển khai nào của cơ chế kiểm soát tắc nghẽn BBR bằng Go được rà soát hoặc kiểm thử đơn vị. Bản cập nhật này nhằm khắc phục các lỗi khi gửi nhiều lần trong bản triển khai cũ và có thể phát sinh vấn đề mới.

### 1.5.0

* Sửa lỗi và cải tiến

Những thay đổi quan trọng kể từ 1.4:

* Thêm hỗ trợ [máy chủ ECH](/configuration/shared/tls/) cho TLS
* Cải tiến cấu hình máy khách TLS ECH
* Thêm trình tạo cặp khóa TLS ECH **1**
* Hỗ trợ TLS ECH cho các giao thức dựa trên QUIC **2**
* Hỗ trợ KDE cho tùy chọn `set_system_proxy` của đầu vào HTTP
* Thêm hỗ trợ giao thức Hysteria2 **3**
* Thêm tùy chọn `interrupt_exist_connections` cho đầu ra `Selector` và `URLTest` **4**
* Hỗ trợ thử thách DNS01 cho nhà phát hành chứng chỉ TLS ACME **5**
* Thêm lệnh `merge` **6**
* Đánh dấu [các tính năng đã ngừng hỗ trợ](/deprecated/)

**1**:

Lệnh: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Hỗ trợ mọi đầu vào và đầu ra, bao gồm `Naiveproxy`, `Hysteria[/2]`, `TUIC` và `V2ray QUIC transport`.

**3**:

Xem [Đầu vào Hysteria2](/configuration/inbound/hysteria2/) và [Đầu ra Hysteria2](/configuration/outbound/hysteria2/)

Để biết mô tả giao thức, vui lòng xem [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Ngắt các kết nối hiện có khi đầu ra được chọn thay đổi.

Cài đặt này chỉ ảnh hưởng đến các kết nối đầu vào. Các kết nối nội bộ sẽ luôn bị ngắt.

**5**:

Chỉ hỗ trợ `Alibaba Cloud DNS` và `Cloudflare`. Xem [Các trường ACME](/configuration/shared/tls#các-trường-acme-acme-fields) và [Các trường thử thách DNS01](/configuration/shared/dns01_challenge/).

**6**:

Lệnh này cũng phân tích các tài nguyên được tham chiếu bằng đường dẫn trong tệp cấu hình và thay thế chúng bằng cấu hình nhúng, chẳng hạn như chứng chỉ TLS hoặc khóa riêng SSH.

#### 1.5.0-rc.6

* Sửa lỗi và cải tiến

#### 1.4.6

* Sửa lỗi và cải tiến

#### 1.5.0-rc.5

* Khắc phục lỗ hổng do xác thực không đúng cách ở đầu vào SOCKS5
* Sửa lỗi và cải tiến

**Thông báo bảo mật**

Bản cập nhật này khắc phục một lỗ hổng do xác thực không đúng cách ở đầu vào SOCKS của sing-box. Lỗ hổng này cho phép kẻ tấn công tạo yêu cầu đặc biệt để bỏ qua bước xác thực người dùng. Mọi người dùng cung cấp máy chủ SOCKS có xác thực người dùng trong môi trường không an toàn nên cập nhật ngay.

#### 1.4.5

* Khắc phục lỗ hổng do xác thực không đúng cách ở đầu vào SOCKS5
* Sửa lỗi và cải tiến

**Thông báo bảo mật**

Bản cập nhật này khắc phục một lỗ hổng do xác thực không đúng cách ở đầu vào SOCKS của sing-box. Lỗ hổng này cho phép kẻ tấn công tạo yêu cầu đặc biệt để bỏ qua bước xác thực người dùng. Mọi người dùng cung cấp máy chủ SOCKS có xác thực người dùng trong môi trường không an toàn nên cập nhật ngay.

#### 1.5.0-rc.3

* Sửa lỗi và cải tiến

#### 1.5.0-beta.12

* Thêm lệnh `merge` **1**
* Sửa lỗi và cải tiến

**1**:

Lệnh này cũng phân tích các tài nguyên được tham chiếu bằng đường dẫn trong tệp cấu hình và thay thế chúng bằng cấu hình nhúng, chẳng hạn như chứng chỉ TLS hoặc khóa riêng SSH.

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

* Hỗ trợ thử thách DNS01 cho nhà phát hành chứng chỉ TLS ACME **1**
* Sửa lỗi và cải tiến

**1**:

Chỉ hỗ trợ `Alibaba Cloud DNS` và `Cloudflare`. Xem [Các trường ACME](/configuration/shared/tls#các-trường-acme-acme-fields) và [Các trường thử thách DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Thêm tùy chọn `interrupt_exist_connections` cho đầu ra `Selector` và `URLTest` **1**
* Sửa lỗi và cải tiến

**1**:

Ngắt các kết nối hiện có khi đầu ra được chọn thay đổi.

Cài đặt này chỉ ảnh hưởng đến các kết nối đầu vào. Các kết nối nội bộ sẽ luôn bị ngắt.

#### 1.4.3

* Sửa lỗi và cải tiến

#### 1.5.0-beta.8

* Sửa lỗi và cải tiến

#### 1.4.2

* Sửa lỗi và cải tiến

#### 1.5.0-beta.6

* Khắc phục vấn đề tương thích với máy chủ và ứng dụng khách Hysteria2 chính thức
* Sửa lỗi và cải tiến
* Đánh dấu [các tính năng đã ngừng hỗ trợ](/deprecated/)

#### 1.5.0-beta.3

* Sửa lỗi và cải tiến
* Cập nhật tài liệu Hysteria2 **1**

**1**:

Bổ sung lưu ý về vấn đề tương thích với máy chủ và ứng dụng khách Hysteria2 chính thức khi dùng `fastOpen=false` hoặc MTU của UDP >= 1200.

#### 1.5.0-beta.2

* Thêm hỗ trợ giao thức Hysteria2 **1**
* Sửa lỗi và cải tiến

**1**:

Xem [Đầu vào Hysteria2](/configuration/inbound/hysteria2/) và [Đầu ra Hysteria2](/configuration/outbound/hysteria2/)

Để biết mô tả giao thức, vui lòng xem [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Thêm hỗ trợ [máy chủ ECH](/configuration/shared/tls/) cho TLS
* Cải tiến cấu hình máy khách TLS ECH
* Thêm trình tạo cặp khóa TLS ECH **1**
* Hỗ trợ TLS ECH cho các giao thức dựa trên QUIC **2**
* Hỗ trợ KDE cho tùy chọn `set_system_proxy` của đầu vào HTTP

**1**:

Lệnh: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Hỗ trợ mọi đầu vào và đầu ra, bao gồm `Naiveproxy`, `Hysteria`, `TUIC` và `V2ray QUIC transport`.

#### 1.4.1

* Sửa lỗi và cải tiến

### 1.4.0

* Sửa lỗi và cập nhật các thư viện phụ thuộc

Những thay đổi quan trọng kể từ 1.3:

* Thêm hỗ trợ TUIC **1**
* Thêm tùy chọn `udp_over_stream` cho máy khách TUIC **2**
* Thêm hỗ trợ MultiPath TCP **3**
* Thêm các tùy chọn `include_interface` và `exclude_interface` cho đầu vào TUN
* Tạm dừng tác vụ định kỳ khi mất mạng hoặc khi thiết bị ở trạng thái nhàn rỗi
* Cải tiến ứng dụng khách trên Android và các nền tảng Apple

*1*:

Xem [Đầu vào TUIC](/configuration/inbound/tuic/) và [Đầu ra TUIC](/configuration/outbound/tuic/)

**2**:

Đây là bản chuyển [giao thức UDP qua TCP](/configuration/shared/udp-over-tcp/) sang TUIC nhằm cung cấp chế độ chuyển tiếp UDP dựa trên luồng QUIC mà TUIC còn thiếu. Vì đây là giao thức bổ sung, bạn cần dùng sing-box hoặc chương trình khác tương thích với giao thức này làm máy chủ.

Chế độ này không mang lại lợi ích cho việc dùng proxy UDP thông thường và chỉ nên áp dụng khi chuyển tiếp lưu lượng UDP dạng luồng (chủ yếu là luồng QUIC).

*3*:

Cần biên dịch sing-box bằng Go 1.21.

#### 1.4.0-rc.3

* Sửa lỗi và cải tiến

#### 1.4.0-rc.2

* Sửa lỗi và cải tiến

#### 1.4.0-rc.1

* Sửa lỗi UDP trong TUIC

#### 1.4.0-beta.6

* Thêm tùy chọn `udp_over_stream` cho máy khách TUIC **1**
* Thêm các tùy chọn `include_interface` và `exclude_interface` cho đầu vào TUN
* Sửa lỗi và cải tiến

**1**:

Đây là bản chuyển [giao thức UDP qua TCP](/configuration/shared/udp-over-tcp/) sang TUIC nhằm cung cấp chế độ chuyển tiếp UDP dựa trên luồng QUIC mà TUIC còn thiếu. Vì đây là giao thức bổ sung, bạn cần dùng sing-box hoặc chương trình khác tương thích với giao thức này làm máy chủ.

Chế độ này không mang lại lợi ích cho việc dùng proxy UDP thông thường và chỉ nên áp dụng khi chuyển tiếp lưu lượng UDP dạng luồng (chủ yếu là luồng QUIC).

#### 1.4.0-beta.5

* Sửa lỗi và cải tiến

#### 1.4.0-beta.4

* Ứng dụng khách đồ họa: Ghi nhớ trạng thái mở rộng của nhóm
* Sửa lỗi và cải tiến

#### 1.4.0-beta.3

* Sửa lỗi và cải tiến

#### 1.4.0-beta.2

* Thêm hỗ trợ MultiPath TCP **1**
* Ngừng hỗ trợ QUIC trên Go 1.18 và 1.19 do các thay đổi từ dự án thượng nguồn
* Sửa lỗi và cải tiến

*1*:

Cần biên dịch sing-box bằng Go 1.21.

#### 1.4.0-beta.1

* Thêm hỗ trợ TUIC **1**
* Tạm dừng tác vụ định kỳ khi mất mạng hoặc khi thiết bị ở trạng thái nhàn rỗi
* Sửa lỗi và cải tiến

*1*:

Xem [Đầu vào TUIC](/configuration/inbound/tuic/) và [Đầu ra TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Sửa lỗi và cải tiến

#### 1.3.5

* Sửa lỗi và cải tiến
* Ra mắt ứng dụng khách [Apple tvOS](/clients/apple/) của chúng tôi **1**
* Thêm hỗ trợ proxy theo từng ứng dụng và kích hoạt khi cài đặt hoặc cập nhật ứng dụng cho máy khách Android
* Thêm hỗ trợ chia sẻ hồ sơ cho ứng dụng khách Android/iOS/macOS

**1**:

Do yêu cầu tvOS 17, hiện chưa thể gửi ứng dụng lên App Store và chỉ có thể tải xuống qua TestFlight.

#### 1.3.4

* Sửa lỗi và cải tiến
* Chúng tôi đã có mặt trên [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) và sẽ luôn miễn phí! Xin lưu ý rằng do quy trình xét duyệt nghiêm ngặt hơn và mất nhiều thời gian hơn, các phiên bản trên cửa hàng sẽ được phát hành muộn hơn.
* Chúng tôi đã tạo phiên bản độc lập của ứng dụng khách macOS (phần mở rộng ứng dụng ban đầu phụ thuộc vào việc phân phối qua App Store). Bạn có thể tải tệp SFM-version-universal.zip trong danh sách tệp của bản phát hành.

#### 1.3.3

* Sửa lỗi và cải tiến

#### 1.3.1-rc.1

* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3.1-beta.3

* Ra mắt các ứng dụng khách mới cho [iOS](/clients/apple/) và [macOS](/clients/apple/) **1**
* Sửa lỗi và cải tiến

**1**:

Liên kết TestFlight cũ và ứng dụng cũ không còn dùng được.

#### 1.3.1-beta.2

* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3.1-beta.1

* Sửa lỗi và cải tiến

### 1.3.0

* Sửa lỗi và cập nhật các thư viện phụ thuộc

Những thay đổi quan trọng kể từ 1.2:

* Thêm hỗ trợ [FakeIP](/configuration/dns/fakeip/) **1**
* Cải tiến tính năng ghép kênh **2**
* Thêm hỗ trợ [ánh xạ ngược DNS](/configuration/dns#reverse_mapping)
* Thêm hành động quy tắc DNS `rewrite_ttl`
* Thêm tùy chọn `store_fakeip` cho Clash API
* Hỗ trợ nhiều nút ngang hàng cho đầu ra [WireGuard](/configuration/outbound/wireguard#peers)
* Thêm tính năng phát hiện vòng lặp
* Bổ sung khả năng tương thích với Clash.Meta API cho Clash API
* Mặc định tải xuống Yacd-meta nếu thư mục `external_ui` đã chỉ định của Clash trống
* Thêm tùy chọn đường dẫn và tiêu đề cho đầu ra HTTP
* Kiểm tra lại bằng URLTest sau khi mạng thay đổi
* Sửa lỗi ngăn xếp TUN `system` trên iOS
* Sửa lỗi theo dõi mạng trên Android/iOS
* Cập nhật giao thức VLESS và XUDP
* Cho phép splice hoạt động với các hệ thống thống kê lưu lượng như Clash API
* Giảm đáng kể mức sử dụng bộ nhớ của các kết nối nhàn rỗi
* Cải tiến bộ nhớ đệm DNS
* Thêm [tùy chọn](/configuration/dns#independent_cache) `independent_cache` cho DNS
* Viết lại ứng dụng khách Shadowsocks
* Hỗ trợ ghép kênh cho đầu ra VLESS
* Tự động thêm quy tắc tường lửa Windows để ngăn xếp TUN system hoạt động
* Sửa lỗi hỗ trợ TLS 1.2 cho máy khách ShadowTLS
* Thêm [tùy chọn](/configuration/experimental/cache-file/#cache_id) `cache_id` cho tệp bộ nhớ đệm Clash
* Sửa lỗi lớp truyền tải DNS `local` trên Android

*1*:

Xem [Câu hỏi thường gặp](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) để biết thêm thông tin.

*2*:

Thêm giao thức ghép kênh mới `h2mux` và tùy chọn ghép kênh `padding`. Xem [Ghép kênh](/configuration/shared/multiplex/).

#### 1.3-rc2

* Sửa lỗi lớp truyền tải DNS `local` trên Android
* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3-rc1

* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3-beta14

* Sửa lỗi và cải tiến

#### 1.3-beta13

* Sửa lỗi phân giải tên miền fakeip  **1**
* Đánh dấu tính năng định tuyến lớp 3 là lỗi thời
* Sửa lỗi và cập nhật các thư viện phụ thuộc

**1**:

Nếu địa chỉ đích của kết nối lấy từ fakeip, các quy tắc DNS có loại máy chủ là fakeip sẽ được bỏ qua.

#### 1.3-beta12

* Tự động thêm quy tắc tường lửa Windows để ngăn xếp TUN system hoạt động
* Sửa lỗi hỗ trợ TLS 1.2 cho máy khách ShadowTLS
* Thêm [tùy chọn](/configuration/experimental/cache-file/#cache_id) `cache_id` cho tệp bộ nhớ đệm Clash
* Sửa lỗi và cải tiến

#### 1.3-beta11

* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3-beta10

* Cải tiến tính năng sao chép trực tiếp **1**
* Cải tiến bộ nhớ đệm DNS
* Thêm [tùy chọn](/configuration/dns#independent_cache) `independent_cache` cho DNS
* Viết lại ứng dụng khách Shadowsocks **2**
* Hỗ trợ ghép kênh cho đầu ra VLESS
* Thiết lập TCP keep-alive cho các kết nối TCP dùng gVisor của WireGuard
* Sửa lỗi và cải tiến

**1**:

* Cho phép splice hoạt động với các hệ thống thống kê lưu lượng như Clash API
* Giảm đáng kể mức sử dụng bộ nhớ của các kết nối nhàn rỗi

**2**:

Cải thiện hiệu năng và giảm mức sử dụng bộ nhớ.

#### 1.3-beta9

* Cải tiến tính năng ghép kênh **1**
* Sửa lỗi và cải tiến

*1*:

Thêm giao thức ghép kênh mới `h2mux` và tùy chọn ghép kênh `padding`. Xem [Ghép kênh](/configuration/shared/multiplex/).

#### 1.2.6

* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3-beta8

* Sửa lỗi ngăn xếp TUN `system` trên iOS
* Sửa lỗi theo dõi mạng trên Android/iOS
* Cập nhật giao thức VLESS và XUDP **1**
* Sửa lỗi và cải tiến

*1*:

Bản cập nhật này phá vỡ khả năng tương thích của XUDP trong VLESS khi bật luồng vision.

#### 1.3-beta7

* Thêm các tùy chọn `path` và `headers` cho đầu ra HTTP
* Hỗ trợ nhiều người dùng cho đầu vào Shadowsocks AEAD cũ
* Sửa lỗi và cải tiến

#### 1.2.4

* Sửa lỗi và cải tiến

#### 1.3-beta6

* Sửa lỗi kết nối lại WireGuard
* Kiểm tra lại bằng URLTest sau khi mạng thay đổi
* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3-beta5

* Bổ sung khả năng tương thích với Clash.Meta API cho Clash API
* Mặc định tải xuống Yacd-meta nếu thư mục `external_ui` đã chỉ định của Clash trống
* Thêm tùy chọn đường dẫn và tiêu đề cho đầu ra HTTP
* Sửa lỗi và cải tiến

#### 1.3-beta4

* Sửa lỗi

#### 1.3-beta2

* Tải xuống clash-dashboard nếu thư mục `external_ui` đã chỉ định của Clash trống
* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.3-beta1

* Thêm hỗ trợ [ánh xạ ngược DNS](/configuration/dns#reverse_mapping)
* Thêm hỗ trợ [định tuyến lớp 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Thêm hành động quy tắc DNS `rewrite_ttl`
* Thêm hỗ trợ [FakeIP](/configuration/dns/fakeip/) **2**
* Thêm tùy chọn `store_fakeip` cho Clash API
* Hỗ trợ nhiều nút ngang hàng cho đầu ra [WireGuard](/configuration/outbound/wireguard#peers)
* Thêm tính năng phát hiện vòng lặp

*1*:

Hiện có thể dùng tính năng này để [định tuyến kết nối trực tiếp đến WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) hoặc chặn kết nối ở lớp IP.

*2*:

Xem [Câu hỏi thường gặp](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) để biết thêm thông tin.

#### 1.2.3

* Ra mắt [ứng dụng khách Android mới](/clients/android/) của chúng tôi
* Cải tiến NAT đích cho gói UDP có đích là tên miền
* Cập nhật giao thức REALITY
* Sửa cách tính TTL cho phản hồi DNS
* Khắc phục vấn đề tương thích của lớp truyền tải HTTP của V2Ray
* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.2.2

* Cho phép dùng đầu ra `any` trong quy tắc DNS **1**
* Sửa lỗi và cập nhật các thư viện phụ thuộc

*1*:

Giờ đây, bạn có thể dùng quy tắc đầu ra `any` để khớp với các truy vấn địa chỉ máy chủ mà không cần nhập mọi tên miền máy chủ vào quy tắc `domain`.

#### 1.2.1

* Bổ sung tên máy mặc định còn thiếu trong yêu cầu của lớp truyền tải HTTP của V2Ray
* Xóa bộ nhớ đệm DNS trên macOS khi khởi động hoặc đóng TUN
* Khắc phục vấn đề tương thích giữa tính năng chuyển hướng DNS của TUN và systemd-resolved

### 1.2.0

* Sửa lỗi và cập nhật các thư viện phụ thuộc

Những thay đổi quan trọng kể từ 1.1:

* Ra mắt [ứng dụng khách iOS mới](/clients/apple/) của chúng tôi
* Ra mắt [giao thức UDP qua TCP phiên bản 2](/configuration/shared/udp-over-tcp/)
* Thêm [các tùy chọn nền tảng](/configuration/inbound/tun#platform) cho đầu vào TUN
* Thêm [giao thức ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Thêm hỗ trợ [máy chủ VLESS](/configuration/inbound/vless/) và [vision](/configuration/outbound/vless#flow)
* Thêm hỗ trợ [REALITY TLS](/configuration/shared/tls/)
* Thêm [dịch vụ NTP](/configuration/ntp/)
* Thêm hỗ trợ [máy chủ DNS DHCP](/configuration/dns/server/)
* Thêm hỗ trợ [xác minh khóa máy chủ](/configuration/outbound/ssh/) cho SSH
* Thêm mục quy tắc DNS [query_type](/configuration/dns/rule/)
* Hỗ trợ cơ chế dự phòng cho lớp truyền tải V2Ray
* Hỗ trợ máy chủ TLS tùy chỉnh cho các lớp truyền tải V2Ray dựa trên HTTP
* Hỗ trợ kiểm tra tình trạng cho các lớp truyền tải V2Ray dựa trên HTTP
* Thêm hỗ trợ nhiều cấu hình

#### 1.2-rc1

* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.2-beta10

* Thêm hỗ trợ nhiều cấu hình **1**
* Sửa lỗi và cập nhật các thư viện phụ thuộc

*1*:

Giờ đây, bạn có thể truyền tham số `--config` hoặc `-c` nhiều lần, hoặc dùng tham số mới `--config-directory` hoặc `-C` để tải tất cả tệp cấu hình trong một thư mục.

Các tệp cấu hình được tải sẽ được sắp xếp theo tên. Nếu muốn kiểm soát thứ tự gộp, hãy thêm tiền tố dạng số vào tên tệp.

#### 1.1.7

* Cải thiện độ ổn định của máy chủ VMess
* Sửa lỗi `auto_detect_interface` nhận diện sai giao diện mặc định trên Windows
* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.2-beta9

* Ra mắt [giao thức UDP qua TCP phiên bản 2](/configuration/shared/udp-over-tcp/)
* Hỗ trợ kiểm tra tình trạng cho các lớp truyền tải V2Ray dựa trên HTTP
* Bỏ giới hạn độ dài của short_id trong cấu hình REALITY TLS
* Sửa lỗi và cập nhật các thư viện phụ thuộc

#### 1.2-beta8

* Cập nhật thư viện REALITY và uTLS
* Sửa lỗi `auto_detect_interface` nhận diện sai giao diện mặc định trên Windows

#### 1.2-beta7

* Khắc phục vấn đề tương thích giữa giao thức con vision của VLESS và ứng dụng khách Xray-core
* Cải thiện độ ổn định của máy chủ VMess

#### 1.2-beta6

* Ra mắt [ứng dụng khách iOS mới](/clients/apple/) của chúng tôi
* Thêm [các tùy chọn nền tảng](/configuration/inbound/tun#platform) cho đầu vào TUN
* Hỗ trợ máy chủ TLS tùy chỉnh cho các lớp truyền tải V2Ray dựa trên HTTP
* Thêm các lệnh tạo dữ liệu
* Bật XUDP theo mặc định trong VLESS
* Cập nhật máy chủ REALITY
* Cập nhật giao thức vision
* Sửa lỗi [luồng của người dùng trên máy chủ VLESS](/configuration/inbound/vless#usersflow)
* Sửa lỗi
* Cập nhật các thư viện phụ thuộc

#### 1.2-beta5

* Thêm hỗ trợ [máy chủ VLESS](/configuration/inbound/vless/) và [vision](/configuration/outbound/vless#flow)
* Thêm hỗ trợ [REALITY TLS](/configuration/shared/tls/)
* Sửa lỗi đối chiếu địa chỉ riêng

#### 1.1.6

* Cải tiến yêu cầu VMess
* Sửa lỗi chuyển hướng IPv6 trên Linux
* Sửa lỗi đối chiếu GeoIP private
* Sửa lỗi phân tích thông điệp UDP của Hysteria
* Sửa lỗi phản hồi kết nối SOCKS
* Tắt bảo vệ tiêu đề VMess khi bật lớp truyền tải
* Cập nhật số phiên bản và giá trị salt ban đầu của QUIC v2

#### 1.2-beta4

* Thêm [dịch vụ NTP](/configuration/ntp/)
* Hỗ trợ nhiều tên máy chủ và nhiều người dùng cho ShadowTLS
* Hỗ trợ chế độ nghiêm ngặt cho ShadowTLS v3
* Hỗ trợ uTLS cho ShadowTLS v3

#### 1.2-beta3

* Cập nhật số phiên bản và giá trị salt ban đầu của QUIC v2
* Sửa lỗi trong bản triển khai ShadowTLS v3

#### 1.2-beta2

* Thêm [giao thức ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Hỗ trợ cơ chế dự phòng cho lớp truyền tải V2Ray
* Sửa lỗi phân tích thông điệp UDP của Hysteria
* Sửa lỗi phản hồi kết nối SOCKS
* Tắt bảo vệ tiêu đề VMess khi bật lớp truyền tải

#### 1.2-beta1

* Thêm hỗ trợ [máy chủ DNS DHCP](/configuration/dns/server/)
* Thêm hỗ trợ [xác minh khóa máy chủ](/configuration/outbound/ssh/) cho SSH
* Thêm mục quy tắc DNS [query_type](/configuration/dns/rule/)
* Thêm API [thống kê người dùng](/configuration/experimental/v2ray-api/#statsusers) của V2Ray
* Thêm API truy vấn DNS mới của Clash
* Cải tiến yêu cầu VMess
* Sửa lỗi chuyển hướng IPv6 trên Linux
* Sửa lỗi đối chiếu GeoIP private

#### 1.1.5

* Thêm hỗ trợ Go 1.20
* Sửa giá trị DF mặc định của đầu vào
* Sửa lỗi định tuyến theo auth_user cho đầu vào Naive
* Sửa lỗi tiêu đề gRPC lite
* Không phân biệt chữ hoa và chữ thường trong tên miền ở quy tắc định tuyến

#### 1.1.4

* Sửa lỗi nhật ký DNS
* Sửa lỗi ghi vào kết nối h2 sau khi đóng
* Sửa lỗi tạo lớp truyền tải DNS qua UDP từ địa chỉ IPv6 thuần

#### 1.1.2

* Sửa lỗi xác thực proxy HTTP
* Sửa lỗi lấy thông tin người dùng từ kết nối gói tin qua luồng
* Sửa TTL của phản hồi DNS
* Sửa lỗi ghi đè kết nối gói tin
* Giữ nguyên danh sách ngoại lệ của proxy hệ thống
* Cải tiến nhật ký DNS

#### 1.1.1

* Sửa lỗi cấu hình ACME
* Sửa lỗi kết nối gói tin VMess
* Ẩn lỗi đặt cờ DF của quic-go

#### 1.1

* Sửa lỗi đóng bộ nhớ đệm Clash

Những thay đổi quan trọng kể từ 1.0:

* Thêm hỗ trợ sử dụng với VpnService của Android
* Hỗ trợ TUN cho đầu ra WireGuard
* Thêm ngăn xếp TUN system
* Thêm bộ lọc chú thích cho cấu hình
* Thêm tùy chọn cho phép bỏ qua tiêu đề Proxy Protocol
* Thêm hỗ trợ chế độ Clash và lưu trạng thái
* Thêm hỗ trợ TLS ECH và uTLS cho tùy chọn TLS đầu ra
* Tích hợp simple-obfs và v2ray-plugin
* Thêm đầu ra ShadowsocksR
* Thêm đầu ra VLESS và XUDP
* Bỏ qua bước chờ phản hồi bắt tay TCP của Hysteria
* Hỗ trợ ghép kênh V2Ray cho mọi đầu vào
* Hỗ trợ XUDP cho VMess
* Cải tiến trình ghi WebSocket
* Tinh chỉnh cơ chế ghi trả của TProxy
* Khắc phục rò rỉ DNS do cách phân giải DNS thông thường của Windows khi có nhiều kết nối mạng
* Thêm tùy chọn lắng nghe sniff_timeout
* Hỗ trợ tuyến tùy chỉnh cho TUN
* Cho phép tùy chỉnh các byte dành riêng của WireGuard
* Tách bind_address thành hai trường riêng cho IPv4 và IPv6
* Thêm hỗ trợ ShadowTLS v1 và v2

#### 1.1-rc1

* Sửa cấu hình TLS cho máy chủ h2
* Sửa lỗi ứng dụng dừng đột ngột khi nhập sai phương thức mã hóa ở đầu vào Shadowsocks nhiều người dùng
* Sửa lỗi lắng nghe UDP
* Sửa lỗi kiểm tra gói tin không hợp lệ trên macOS

#### 1.1-beta18

* Tăng khả năng chống thăm dò chủ động cho máy chủ ShadowTLS **1**

**1**:

Đã xóa tùy chọn `fallback_after`.

#### 1.1-beta17

* Sửa lỗi máy chủ ShadowTLS **1**

*1*:

Đã thêm tùy chọn [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Hỗ trợ cơ chế thời hạn mới của x/h2
* Sửa lỗi sao chép qua đường ống
* Sửa lỗi giải mã gói tin XPlus
* Sửa lỗi đối chiếu tên tiến trình trên macOS Ventura
* Sửa lỗi duy trì kết nối smux
* Sửa lỗi bộ đệm yêu cầu VMess
* Sửa lỗi lớp truyền tải h2c
* Sửa lỗi GeoIP của Tor
* Sửa lỗi kết nối UDP cho máy khách ghép kênh
* Sửa chiến lược mặc định của lớp truyền tải DNS

#### 1.1-beta16

* Cải tiến máy chủ ShadowTLS
* Sửa chiến lược mặc định của lớp truyền tải DNS
* Cập nhật uTLS lên v1.2.0

#### 1.1-beta15

* Hỗ trợ cơ chế thời hạn mới của x/h2
* Sửa lỗi kết nối UDP cho máy khách ghép kênh
* Sửa lỗi bộ đệm DNS
* Sửa lỗi thử lại truy vấn DNS qua QUIC
* Sửa lỗi tạo cấu hình TLS
* Sửa lỗi ALPN của WebSocket
* Sửa lỗi GeoIP của Tor

#### 1.1-beta14

* Hỗ trợ nhiều người dùng cho đầu vào Hysteria **1**
* Hỗ trợ máy khách TLS tùy chỉnh cho gRPC tiêu chuẩn
* Sửa lỗi duy trì kết nối smux
* Sửa lỗi bộ đệm yêu cầu VMess
* Sửa cách hoạt động mặc định của máy chủ DNS cục bộ
* Sửa lỗi lớp truyền tải h2c

*1*:

Các trường `auth` và `auth_str` đã được thay thế bằng trường `users`.

#### 1.1-beta13

* Cho phép tùy chỉnh số luồng xử lý của đầu ra WireGuard
* Tách bind_address thành hai trường riêng cho IPv4 và IPv6
* Chuyển thao tác với WFP sang chế độ định tuyến nghiêm ngặt
* Sửa lỗi panic khi đóng đầu ra WireGuard
* Sửa lỗi đối chiếu tên tiến trình trên macOS Ventura
* Sửa lỗi di chuyển kết nối QUIC, do @HyNetwork đóng góp
* Sửa lỗi xử lý SNI của máy khách QUIC, do @HyNetwork đóng góp

#### 1.1-beta12

* Sửa lỗi cấu hình uTLS
* Cập nhật quic-go lên v0.30.0
* Cập nhật cloudflare-tls lên go1.18.7

#### 1.1-beta11

* Cho phép tùy chỉnh các byte dành riêng của WireGuard
* Sửa lỗi ShadowTLS v2
* Sửa lỗi lớp truyền tải DNS qua h3
* Sửa lỗi sao chép qua đường ống
* Sửa lỗi giải mã gói tin XPlus
* Sửa lỗi API V2Ray
* Ẩn lỗi không có mạng
* Cải tiến lớp truyền tải DNS cục bộ

#### 1.1-beta10

* Thêm tùy chọn lắng nghe [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Thêm hỗ trợ [tuyến tùy chỉnh](/configuration/inbound/tun#inet4_route_address) cho TUN **1**
* Sửa lỗi theo dõi giao diện mạng
* Sửa lỗi phần bộ đệm dành cho tiêu đề WebSocket
* Sửa lỗi bắt tay uTLS
* Sửa lỗi đầu ra SSH
* Sửa lỗi nhận diện ClientHello của QUIC bị phân mảnh
* Sửa lỗi cờ DF cho Hysteria
* Sửa lỗi tràn trong Naive
* Kiểm tra đích trước khi kết nối UDP
* Cập nhật uTLS lên v1.1.5
* Cập nhật tfo-go lên v2.0.2
* Cập nhật fsnotify lên v1.6.0
* Cập nhật grpc lên v1.50.1

*1*:

Đã xóa `strict_route` trên Windows.

#### 1.0.6

* Sửa lỗi đầu ra SSH
* Sửa lỗi nhận diện ClientHello của QUIC bị phân mảnh
* Sửa lỗi tràn trong Naive
* Kiểm tra đích trước khi kết nối UDP

#### 1.1-beta9

* Sửa lỗi định tuyến trên Windows **1**
* Thêm [API thống kê của V2Ray](/configuration/experimental/v2ray-api/)
* Thêm hỗ trợ ShadowTLS v2 **2**
* Sửa lỗi và cải tiến

**1**:

* Khắc phục rò rỉ DNS do [cách phân giải DNS thông thường khi có nhiều kết nối mạng](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) của Windows
* Xóa bộ nhớ đệm DNS của Windows khi khởi động hoặc đóng ứng dụng

**2**:

Xem [Đầu vào ShadowTLS](/configuration/inbound/shadowtls#version) và [Đầu ra ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Khắc phục rò rỉ tài nguyên khi đóng
* Cải tiến trình ghi WebSocket
* Tinh chỉnh cơ chế ghi trả của TProxy
* Tinh chỉnh cách xử lý 4in6
* Sửa lỗi các phần bổ trợ Shadowsocks
* Khắc phục tình trạng thiếu địa chỉ nguồn trong kết nối truyền tải
* Sửa lỗi kết nối đầu ra SOCKS5 dùng FQDN
* Sửa lỗi đọc địa chỉ nguồn từ grpc-go

#### 1.0.5

* Khắc phục tình trạng thiếu địa chỉ nguồn trong kết nối truyền tải
* Sửa lỗi kết nối đầu ra SOCKS5 dùng FQDN
* Sửa lỗi đọc địa chỉ nguồn từ grpc-go

#### 1.1-beta7

* Hỗ trợ ghép kênh V2Ray và XUDP cho đầu vào VMess
* Hỗ trợ XUDP cho đầu ra VMess
* Mặc định tắt cờ DF cho đầu ra direct
* Sửa các lỗi trong 1.1-beta6

#### 1.1-beta6

* Thêm [đầu ra URLTest](/configuration/outbound/urltest/)
* Sửa các lỗi trong 1.1-beta5

#### 1.1-beta5

* Hiển thị các thẻ khi chạy lệnh version
* Chuyển hướng trang chào của Clash đến giao diện bên ngoài
* Chuyển phần triển khai ShadowsocksR sang Clash
* Cho phép lựa chọn có sử dụng gVisor hay không **1**
* Tái cấu trúc để dùng miekg/dns
* Tái cấu trúc cơ chế điều khiển liên kết địa chỉ
* Sửa lỗi biên dịch trên go1.18
* Sửa lỗi store-selected của Clash
* Sửa lỗi đóng kết nối gRPC
* Sửa logic đối chiếu quy tắc cổng
* Sửa lỗi loại proxy trong Clash API

*1*:

Thẻ biên dịch `no_gvisor` được thay thế bằng `with_gvisor`.

Ngăn xếp TUN mặc định được đổi thành system.

#### 1.0.4

* Sửa lỗi đóng kết nối gRPC
* Sửa logic đối chiếu quy tắc cổng
* Sửa lỗi loại proxy trong Clash API

#### 1.1-beta4

* Tích hợp các [phần bổ trợ Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs và v2ray-plugin
* Thêm [đầu ra ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Thêm [đầu ra VLESS và XUDP](/configuration/outbound/vless/)
* Bỏ qua bước chờ phản hồi bắt tay TCP của Hysteria
* Sửa lỗi máy khách SOCKS4
* Sửa lỗi đầu vào Hysteria
* Sửa lỗi ghi đồng thời

#### 1.0.3

* Sửa lỗi máy khách SOCKS4
* Sửa lỗi đầu vào Hysteria
* Sửa lỗi ghi đồng thời

#### 1.1-beta3

* Sửa lỗi dùng máy khách TLS tùy chỉnh trong máy khách HTTP/2
* Sửa các lỗi trong 1.1-beta2

#### 1.1-beta2

* Thêm hỗ trợ chế độ Clash và lưu trạng thái **1**
* Thêm hỗ trợ TLS ECH và uTLS cho tùy chọn TLS đầu ra **2**
* Sửa lỗi yêu cầu SOCKS4
* Sửa lỗi xử lý kết quả DNS trống

*1*:

Hiện đã hỗ trợ chuyển chế độ bằng Clash API và `store-selected`. Xem [Thử nghiệm](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) là phần mở rộng TLS cho phép máy khách mã hóa phần đầu của thông điệp ClientHello. Xem [TLS#ECH](/configuration/shared/tls/#các-trường-ech-ech-fields).

uTLS là một nhánh của “crypto/tls”, giúp chống nhận diện qua dấu vân tay ClientHello. Xem [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Sửa lỗi yêu cầu SOCKS4
* Sửa lỗi xử lý kết quả DNS trống

#### 1.1-beta1

* Thêm hỗ trợ sử dụng với VpnService của Android **1**
* Hỗ trợ TUN cho đầu ra WireGuard **2**
* Thêm ngăn xếp TUN system **3**
* Thêm bộ lọc chú thích cho cấu hình **4**
* Thêm tùy chọn cho phép bỏ qua tiêu đề Proxy Protocol
* Thêm hỗ trợ đóng một chiều cho smux
* Mặc định đặt cờ DF cho UDP **5**
* Đặt MTU mặc định của TUN thành 9000
* Cập nhật gVisor lên 20220905.0

*1*:

Trong các phiên bản trước, VPN trên Android không hoạt động khi bật TUN.

Hiện đã hỗ trợ dùng TUN qua VPN và VPN qua TUN. Xem [Đầu vào TUN](/configuration/inbound/tun#auto_route).

*2*:

Trong các bản phát hành trước, đầu ra WireGuard dựa trên giao diện ảo gVisor có hiệu năng thấp hơn.

Nhờ tự động hỗ trợ giao diện hệ thống, đầu ra này đạt hiệu năng ngang với wireguard-go.

*3*:

Ngăn xếp này không phụ thuộc vào gVisor và có hiệu năng cao hơn trong một số trường hợp.

Khả năng tương thích của ngăn xếp này thấp hơn và có thể không dùng được trong một số môi trường.

*4*:

Hiện đã hỗ trợ tệp cấu hình JSON có chú thích.

*5*:

Hiện mặc định chặn phân mảnh UDP.

shadowsocks-libev, shadowsocks-rust và quic-go cũng đều tắt phân đoạn theo mặc định.

Xem [Trường Dial](/configuration/shared/dial#udp_fragment) và [Trường Listen](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Sửa lỗi đối chiếu địa chỉ 4in6 trong ip_cidr
* Sửa lỗi định dạng mức nhật ký trong Clash API
* Sửa lỗi loại proxy không xác định trong Clash API

#### 1.0

* Sửa lỗi kết nối lại WireGuard
* Sửa lỗi đầu vào Naive
* Sửa thông báo lỗi định dạng JSON
* Sửa lỗi xử lý tín hiệu kết thúc của VMess
* Sửa lỗi luồng Hysteria
* Sửa lỗi trình lắng nghe bị đóng khi proxyproto gặp lỗi

#### 1.0-rc1

* Sửa lỗi ghi dấu thời gian vào nhật ký
* Sửa lỗi ghi giá trị 0
* Sửa lỗi kết nối song song ở đầu ra direct
* Sửa lỗi ghi gói UDP của Trojan
* Sửa lỗi định tuyến DNS
* Hỗ trợ thuộc tính cho Geosite
* Cập nhật tài liệu về [các trường Dial](/configuration/shared/dial/)

#### 1.0-beta3

* Thêm hỗ trợ [đầu vào nối chuỗi](/configuration/shared/listen#detour)
* Thêm mục quy tắc process_path
* Thêm hỗ trợ chuyển hướng trên macOS
* Thêm [đầu vào](/configuration/inbound/shadowtls/), [đầu ra](/configuration/outbound/shadowtls/) và [ví dụ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) cho ShadowTLS
* Sửa lỗi tìm gói Android của người dùng không phải chủ thiết bị
* Sửa điều kiện kiểm tra loại socksaddr
* Sửa lỗi trạng thái phiên smux
* Tổ chức lại tài liệu về đầu vào và đầu ra
* Sửa một số lỗi nhỏ

#### 1.0-beta2

* Thêm tùy chọn strict_route cho [đầu vào TUN](/configuration/inbound/tun#strict_route)
* Hỗ trợ packetaddr cho [đầu ra VMess](/configuration/outbound/vmess/#packet_encoding)
* Thêm bản triển khai gRPC thay thế có hiệu năng cao hơn
* Thêm [ảnh Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Sửa lỗi ghi đè đích khi nhận diện giao thức

#### 1.0-beta1

* Bản phát hành đầu tiên

##### 2022/08/26

* Sửa lỗi định tuyến IPv6 trên Linux
* Sửa lỗi đọc thông điệp DNS

##### 2022/08/25

* Cho VMess dùng zero thay cho auto khi bật TLS
* Thêm hỗ trợ dự phòng theo ALPN cho Trojan
* Cải tiến quy tắc ip_cidr
* Sửa lỗi định dạng bind_address
* Sửa lỗi proxy HTTP khi nhận phản hồi nén
* Sửa lỗi định tuyến kết nối

##### 2022/08/24

* Sửa lỗi đệm dữ liệu của Naive
* Sửa lỗi đường dẫn tìm kiếm trên Unix
* Sửa lỗi đóng kết nối không song công
* Thêm hỗ trợ EAB cho ACME
* Sửa lỗi đóng sớm trên Windows và xử lý mọi ngoại lệ
* Bản dịch tài liệu zh-CN đầu tiên

##### 2022/08/23

* Hỗ trợ [lớp truyền tải V2Ray](/configuration/shared/v2ray-transport/) cho VMess và Trojan
* Cho phép yêu cầu HTTP thuần ở đầu vào Naive (hiện có thể dùng với nginx)
* Thêm hỗ trợ Proxy Protocol
* Giải phóng bộ nhớ sau khi khởi động
* Phân tích X-Forward-For trong yêu cầu HTTP
* Xử lý tín hiệu SIGHUP

##### 2022/08/22

* Thêm cài đặt chiến lược cho từng [máy chủ DNS](/configuration/dns/server/)
* Thêm địa chỉ liên kết vào các tùy chọn đầu ra

##### 2022/08/21

* Thêm [đầu ra Tor](/configuration/outbound/tor/)
* Thêm [đầu ra SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Thử trích xuất địa chỉ IP nằm trong trường FQDN của socksaddr
* Sửa lỗi đọc danh sách gói trên Android 12
* Sửa lỗi định tuyến trên một số thiết bị Android
* Cải tiến tính năng tìm kiếm tiến trình trên Linux
* Sửa lỗi ghi yêu cầu xác thực SOCKS5 bằng tên người dùng và mật khẩu
* Bỏ qua bước gắn kết nối với giao diện mạng nếu đích là địa chỉ riêng
* Thêm [cơ chế dự phòng cho kết nối Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Thêm [đầu vào](/configuration/inbound/hysteria/) và [đầu ra](/configuration/outbound/hysteria/) cho Hysteria
* Thêm [nhà phát hành chứng chỉ TLS ACME](/configuration/shared/tls/)
* Cho phép đọc cấu hình từ stdin (-c stdin)
* Cập nhật gVisor lên 20220815.0

##### 2022/08/18

* Sửa lỗi tìm tiến trình khi dùng ngăn xếp lwIP
* Sửa lỗi máy chủ Shadowsocks dừng đột ngột
* Sửa lỗi dừng đột ngột khi dùng TUN trên Darwin
* Sửa lỗi ghi nhật ký vào tệp

##### 2022/08/17

* Cải tiến các lớp truyền tải DNS bất đồng bộ

##### 2022/08/16

* Thêm mục ip_version cho quy tắc định tuyến và DNS
* Thêm đầu ra [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Hỗ trợ quy tắc theo UID, người dùng Android và gói ứng dụng khi định tuyến [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Sửa lỗi ghi đồng thời trong DNS

##### 2022/08/12

* Cải thiện hiệu năng
* Thêm tùy chọn UoT cho đầu ra [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Thêm tùy chọn UoT cho đầu ra [Shadowsocks](/configuration/outbound/shadowsocks/) và hỗ trợ UoT cho mọi đầu vào

##### 2022/08/10

* Thêm đầu vào [Naive](/configuration/inbound/naive/) với đầy đủ tính năng
* Sửa lỗi tùy chọn máy chủ DNS mặc định [#9], do iKirby đóng góp

##### 2022/08/09

Không có nhật ký thay đổi trước thời điểm này.

[#9]: https://github.com/SagerNet/sing-box/pull/9
