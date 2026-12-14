---
title: Log Perubahan
---

#### 1.15.0-beta.1

* Menambah sokongan untuk klien dan pelayan IKEv2 **1**
* Meningkatkan kesalingoperasian klien MASQUE **2**
* Pembaikan dan penambahbaikan

**1**:

Titik akhir baharu [Klien IKEv2](/configuration/endpoint/ikev2-client/) dan [Pelayan IKEv2](/configuration/endpoint/ikev2-server/) menyediakan sokongan VPN IKEv2/IPsec. [Pelayan DNS IKEv2](/configuration/dns/server/ikev2/) baharu menggunakan tetapan DNS yang disediakan oleh pelayan VPN.

**2**:

[Klien MASQUE](/configuration/endpoint/masque-client/) kini menyokong alamat terowong statik dan pilihan protokol baharu untuk keserasian dengan lebih banyak pelayan.

#### 1.15.0-alpha.18

* Menambah sokongan untuk pengesahan semula titik akhir Tailscale **1**
* Pembaikan dan penambahbaikan

**1**:

Melalui klien grafik, Papan Pemuka atau `sing-box api tailscale reauthenticate`, anda kini boleh mengesahkan semula titik akhir [Tailscale](/configuration/endpoint/tailscale/) tanpa perlu log keluar.

#### 1.14.9

* iOS/tvOS: Menolak `tun.loopback_address` dalam binaan App Store
* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.17

* Mengemas kini tailscale kepada v1.106.3
* Pembaikan dan penambahbaikan

#### 1.14.8

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.16

* Pembaikan dan penambahbaikan

#### 1.14.7

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.15

* Pembaikan dan penambahbaikan

#### 1.14.6

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.14

* Menghentikan sokongan untuk go1.25 **1**
* Membetulkan konflik antara pakej klien desktop Linux dengan pakej CLI **2**
* Mengemas kini quic-go kepada v0.66.0
* Mengemas kini tailscale kepada v1.106.1
* Pembaikan dan penambahbaikan

**1**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.15.0 memerlukan sekurang-kurangnya Go 1.26.11 untuk dikompil.

**2**:

Nama pakej [klien desktop](/clients/desktop/) Linux (`SFL`) telah ditukar daripada `sing-box` kepada `sfl` dan pakej ini tidak lagi memasang `/usr/bin/sing-box`. Pengguna SFL sedia ada perlu mengalih keluar pakej `sing-box` lama sekali sahaja sebelum memasang pakej baharu (data daemon dalam `/var/lib/sing-box-daemon` dikekalkan).

#### 1.14.5

* Mengemas kini NaiveProxy kepada 154.0.8037.49-2
* Membetulkan konflik antara pakej klien desktop Linux dengan pakej CLI **1**
* Pembaikan dan penambahbaikan

**1**:

Nama pakej [klien desktop](/clients/desktop/) Linux (`SFL`) telah ditukar daripada `sing-box` kepada `sfl` dan pakej ini tidak lagi memasang `/usr/bin/sing-box`. Pengguna SFL sedia ada perlu mengalih keluar pakej `sing-box` lama sekali sahaja sebelum memasang pakej baharu (data daemon dalam `/var/lib/sing-box-daemon` dikekalkan).

#### 1.15.0-alpha.13

* Pembaikan dan penambahbaikan

#### 1.14.4

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.12

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.11

* Pembaikan dan penambahbaikan

#### 1.14.3

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.10

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.9

* Mengemas kini NaiveProxy kepada 154.0.8037.49-2
* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.8

* Menambah item peraturan `dns_server_address` dan `dns_search_domain` **1**
* Pembaikan dan penambahbaikan

**1**:

Memadankan alamat pelayan dan domain carian yang diperoleh pelayan DNS daripada sistem, DHCP atau VPN.

Lihat [Peraturan Penghalaan](/configuration/route/rule/#dns_server_address) dan [Peraturan DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.7

* Menambah sokongan untuk klien dan pelayan MASQUE **1**
* Menambah sokongan HTTP/2, HTTP/3 dan UDP untuk proksi HTTP **2**
* Menambah sokongan penyematan keseluruhan sijil untuk TLS **3**
* Pembaikan dan penambahbaikan

**1**:

Titik akhir baharu [Klien MASQUE](/configuration/endpoint/masque-client/) dan [Pelayan MASQUE](/configuration/endpoint/masque-server/) menyediakan pemproksian IP melalui HTTP (CONNECT-IP) dengan sokongan untuk HTTP/1.1, HTTP/2, HTTP/3, pemberian alamat dan pengiklanan laluan. Kedua-duanya boleh menggunakan tindanan rangkaian dalaman atau antara muka TUN sistem.

**2**:

Pelaksanaan proksi HTTP telah ditulis semula untuk menambah sokongan HTTP/2, HTTP/3 dan pemproksian UDP melalui CONNECT-UDP pada inbound dan outbound HTTP.

Outbound HTTP kini menggunakan HTTP/2 secara lalai dan beralih kepada HTTP/1.1 secara automatik jika perlu. Konfigurasi yang menggunakan `path` atau pengepala `Host` terus menggunakan HTTP/1.1. HTTP/3 boleh didayakan melalui pilihan `version`.

Istilah “MASQUE VPN” biasanya merujuk kepada CONNECT-IP. Gabungan CONNECT dan CONNECT-UDP pula ialah penambahbaikan kepada pemproksian HTTP. IETF secara kolektif menamakan CONNECT-UDP dan CONNECT-IP sebagai [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Kaedah CONNECT tradisional untuk pemproksian TCP itu sendiri bukan protokol MASQUE.

Lihat [Inbound HTTP](/configuration/inbound/http/) dan [Outbound HTTP](/configuration/outbound/http/).

**3**:

Pilihan TLS baharu `certificate_sha256` dan `client_certificate_sha256` menyematkan cincangan SHA-256 bagi keseluruhan sijil untuk melengkapi pilihan penyematan kunci awam sedia ada.

Lihat [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.5

* Menambah sokongan Tailcat **1**
* Pembaikan dan penambahbaikan

**1**:

[Tailcat](https://github.com/tailscale/tailcat) menggunakan satah data Tailscale tanpa satah kawalannya. Terowong WireGuard titik ke titik diwujudkan melalui DERP dengan sokongan rentasan NAT.

Lihat [Inbound Tailcat](/configuration/inbound/tailcat/) dan [Outbound Tailcat](/configuration/outbound/tailcat/).

Perkhidmatan DERP boleh mengesahkan klien Tailcat dengan pilihan baharu `verify_client_inbound` dan `verify_client_key`. Lihat [Perkhidmatan DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Pembaikan dan penambahbaikan

#### 1.14.1

* Pembaikan dan penambahbaikan

#### 1.15.0-alpha.3

* Meningkatkan prestasi TUN dengan ketara menggunakan tindanan TCP/IP baharu **1**
* Pembaikan dan penambahbaikan

**1**:

Sejak 1.15.0, sing-tun menggunakan tindanan TCP/IP sendiri dengan penambahbaikan ketara dari segi prestasi puncak, kecekapan tenaga dan penggunaan memori berbanding semua pelaksanaan terdahulu. Alih keluar pilihan `stack` untuk menggunakannya.

Pilihan `stack` telah ditamatkan dan akan dialih keluar dalam sing-box 1.17.0. Lihat [Migrasi](/migration/#pindahkan-tindanan-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Melaksanakan semua fungsi `auto_redirect` pada Android **1**
* Menambah pilihan `on_demand` untuk titik akhir **2**
* Menambah penimbalan operasi tulis pada fail cache **3**
* Pembaikan dan penambahbaikan

**1**:

`auto_redirect` kini disokong sepenuhnya pada Android melalui perkhidmatan root klien grafik atau shell root.

Lihat [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Membolehkan sambungan titik akhir diputuskan apabila perlu.

Lihat [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Klien OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) dan [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Lihat [Fail Cache](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Perubahan penting sejak 1.13:

* Klien iOS dan tvOS kembali tersedia di [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Menambah sokongan untuk klien dan pelayan OpenVPN **2**
* Menambah sokongan klien OpenConnect **3**
* Menambah sokongan protokol Snell **4**
* Menambah sokongan pemajuan L3 dan outbound bridge **5**
* Menambah sokongan ruang nama rangkaian **6**
* Memperkenalkan perkhidmatan API sing-box, Papan Pemuka dan kawalan jauh **7**
* Menambah arahan `api` **8**
* Menambah perkhidmatan USB/IP **9**
* Menambah perkhidmatan Hysteria Realm dan sokongan rentasan NAT untuk Hysteria2 **10**
* Menambah peniruan cap jari QUIC Chrome, profil BBR, selang lompatan port rawak dan pengaburan gecko untuk Hysteria2 **11**
* Menambah tindakan peraturan DNS `evaluate`, medan padanan respons dan penilaian respons DNS secara selari **12**
* `ip_version` dan `query_type` kini turut berkuat kuasa untuk carian DNS dalaman **13**
* Membetulkan semantik padanan set peraturan yang tidak ditakrifkan **14**
* Menambah cache DNS optimistik **15**
* Menambah pilihan tamat masa pertanyaan DNS **16**
* Menambah pelayan DNS mDNS dan item peraturan DNS `preferred_by` **17**
* Menambah item peraturan `source_mac_address` dan `source_hostname` **18**
* Membolehkan mod DNS TUN disesuaikan dan memintas DNS antara muka secara lalai **19**
* Menambah pilihan NAT UDP baharu **20**
* Menambah sokongan `sniff` untuk pra-padanan **21**
* Menyeragamkan klien HTTP **22**
* Menyeragamkan parameter HTTP/2 dan QUIC **23**
* Menstrukturkan semula sokongan ACME untuk menggunakan sistem penyedia sijil **24**
* Menambah penyedia sijil Cloudflare Origin CA dan Tailscale **25**
* Menambah pemalsuan TLS **26**
* Menambah enjin TLS Windows dan Apple serta enjin HTTP Apple **27**
* Menambah sokongan pelayan SSH Tailscale dan Taildrop **28**
* Menambah sokongan JSON Schema **29**
* Menambah sokongan berbilang tag dan `initial_path` untuk set peraturan **30**
* Menambah item peraturan `package_name_regex` untuk penghalaan, DNS dan peraturan tanpa kepala
* Menambah item peraturan DNS `query_client_subnet` dan `query_dnssec` serta pilihan tindakan peraturan DNS `remove_client_subnet`
* Menambah pilihan sifer, MAC dan algoritma pertukaran kunci untuk outbound SSH
* Menambah inbound cloudflared
* Menambah pilihan TUN `include_mac_address` dan `exclude_mac_address`
* Menambah pilihan TLS `handshake_timeout`
* Menambah pilihan `listen_port` dan `accept_search_domain` untuk Tailscale
* Mengekalkan komen semasa pemformatan
* Mengalih keluar [ciri yang ditamatkan](/deprecated/) seperti yang dipersetujui
* Memperkenalkan [sing-box untuk Desktop](/clients/desktop/) bagi Windows dan Linux **31**
* Menambah keluaran untuk iOS yang telah dijailbreak **32**
* Apple/Android/Desktop: Menambah pelengkapan automatik dalam editor JSON, laporan penggunaan kuasa dan penyulitan eksport laporan serta menambah baik pengemas kini
* Menambah saluran keluaran beta, testing dan oldstable untuk pakej Linux dan Docker **33**
* Menghentikan sokongan untuk go1.24 **34**
* Mengemas kini quic-go kepada v0.61.0
* Mengemas kini gVisor kepada 20260727.0
* Mengemas kini Tailscale kepada v1.102.1
* Mengemas kini uTLS kepada v1.8.7
* Mengemas kini NaiveProxy kepada v150.0.7871.63-2

**1**:

Klien platform Apple telah berpindah ke akaun pembangun Apple baharu. Klien iOS dan tvOS kini tersedia semula di App Store dengan nama sing-box MT. Pengguna versi App Store terdahulu (sing-box VT) perlu memasang aplikasi baharu ini.

Disebabkan sekatan kelayakan, SFM tidak lagi ditawarkan di App Store macOS. Gunakan [versi kendiri](/clients/apple/#muat-turun-versi-kendiri-macos-download-macos-standalone-version) sebagai ganti. Profil dan tetapan daripada aplikasi terdahulu tidak diwarisi. Lihat [Migrasi](/migration/#pindahkan-data-klien-kendiri-macos-migrate-the-macos-standalone-client-data).

**2**:

Titik akhir baharu [Klien OpenVPN](/configuration/endpoint/openvpn-client/) dan [Pelayan OpenVPN](/configuration/endpoint/openvpn-server/) serasi dengan klien dan pelayan OpenVPN standard. Sokongan ini merangkumi mod kunci statik, sifer dan ringkasan mesej lama, semakan sijil yang serasi dengan OpenVPN serta pilihan untuk pengalamatan terowong, pengiraan MSS, tetingkap main semula, pemasa dan rundingan semula TLS. [Pelayan DNS OpenVPN](/configuration/dns/server/openvpn/) baharu menggunakan pilihan DNS yang dihantar oleh pelayan OpenVPN. Pengesahan klien secara interaktif tersedia melalui klien grafik sing-box dan [Papan Pemuka](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Titik akhir [Klien OpenConnect](/configuration/endpoint/openconnect/) baharu menyokong pelayan VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure dan Juniper Network Connect. Ciri yang disokong termasuk SSO (daftar masuk tunggal) untuk AnyConnect, sesi pengesahan sedia ada, pengesahan OIDC Bearer, pemampatan AnyConnect dan semakan hos Fortinet melalui [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). [Pelayan DNS OpenConnect](/configuration/dns/server/openconnect/) baharu menggunakan penyelesai DNS terpisah yang dihantar oleh pelayan. Pengesahan interaktif tersedia melalui klien grafik sing-box dan [Papan Pemuka](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge percaya bahawa [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) boleh kekal tersembunyi dengan menutup kod sumbernya dan mengehadkan pengedarannya, tetapi ini sudah mustahil pada tahun 2026. Snell masih mempunyai kelebihan yang tiada pada protokol trafik rawak lain, seperti sokongan pemultipleksan dengan semantik TCP yang lengkap dan kepelbagaian ciri trafik. Oleh itu, kami [melaksanakannya dalam Go](https://github.com/SagerNet/sing-snell) tanpa perlu mereka bentuk protokol baharu. Pelaksanaan ini menyokong semua ciri kecuali proksi QUIC v5, dengan tingkah laku yang sedekat mungkin dengan pelaksanaan rasmi dan prestasi yang sekurang-kurangnya setanding dengannya.

Lihat [Inbound Snell](/configuration/inbound/snell/) dan [Outbound Snell](/configuration/outbound/snell/).

**5**:

Susulan sokongan proksi ICMP yang diperkenalkan dalam sing-box 1.13.0, trafik TCP dan UDP daripada inbound L3 (TUN, WireGuard dan Tailscale) kini boleh dimajukan terus ke titik akhir WireGuard dan Tailscale pada L3 tanpa melalui terjemahan L3 ke L4.

Outbound [`bridge`](/configuration/outbound/bridge/) baharu ialah padanan `direct` pada L3. Ia memajukan trafik L3 (TCP, UDP dan ICMP) daripada TUN atau titik akhir L3 lain terus keluar melalui antara muka rangkaian. Ciri ini memerlukan keistimewaan khas dan disokong pada Linux, macOS, Windows (melalui WinDivert), Android dengan akses root dan iOS yang telah dijailbreak. Ia juga berfungsi dengan item peraturan penghalaan [`preferred_by`](/configuration/route/rule/#preferred_by).

Lihat [Pra-padanan](/configuration/shared/pre-match/).

**6**:

Pilihan baharu [`network_namespaces`](/configuration/network-namespace/) mentakrifkan ruang nama rangkaian Linux untuk inbound dan outbound. Ruang nama ini dirujuk mengikut tag melalui medan tun [`netns`](/configuration/inbound/tun/#netns) baharu dan medan `netns` sedia ada dalam [Dengar](/configuration/shared/listen/#netns) dan [Dail](/configuration/shared/dial/#netns).

Jenis [`unshare`](/configuration/network-namespace/unshare/) mencipta ruang nama semasa permulaan tanpa memerlukan keistimewaan root. sing-box yang berjalan tanpa root boleh menyediakan tun (termasuk `auto_route` dan `auto_redirect`) dalam ruang nama yang boleh dimasuki menggunakan `nsenter`.

**7**:

[Perkhidmatan API sing-box](/configuration/service/api/) baharu ialah pelayan gRPC untuk memantau dan mengawal tika sing-box yang sedang berjalan. Ia menyediakan antara muka yang sama seperti yang digunakan oleh klien grafik secara setempat, termasuk status perkhidmatan, log, kumpulan outbound (pemilihan dan ujian URL), mod Clash, penjejakan sambungan serta alat seperti ujian kualiti rangkaian, ujian STUN dan operasi Tailscale. Melalui pilihan [`dashboard`](/configuration/service/api/#dashboard), perkhidmatan ini juga boleh memuat turun, mengemas kini dan menyediakan [sing-box-dashboard](/configuration/service/api/#dashboard) terus melalui pendengarnya.

Klien grafik boleh mengawal tika sing-box jauh yang menjalankan perkhidmatan API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ialah klien web baharu untuk perkhidmatan API yang menawarkan pengalaman hampir sama dengan klien grafik. Tika awam tersedia di <http://sing-box-dashboard.sagernet.org> (pintasan: dash.sing-box.app).

**8**:

Arahan baharu `sing-box api` ialah klien CLI untuk [perkhidmatan API](/configuration/service/api/) yang menyediakan operasi yang sama seperti dalam klien grafik dan Papan Pemuka.

**9**:

Perkhidmatan baharu [Pelayan USB/IP](/configuration/service/usbip-server/) dan [Klien USB/IP](/configuration/service/usbip-client/) mengeksport dan mengimport peranti USB melalui protokol [USB/IP](https://usbip.sourceforge.net/). Kedua-duanya dibina berasaskan [sing-usbip](https://github.com/SagerNet/sing-usbip) yang menambah sokongan penyambungan semasa operasi sambil mengekalkan keserasian dengan USB/IP standard. Peranti setempat yang dipilih dalam konfigurasi (`provider: default`) dieksport melalui CLI pada Linux, Windows dan macOS dengan keistimewaan yang lebih tinggi (macOS turut memerlukan binaan CGO dan Perlindungan Integriti Sistem yang dinyahdayakan). Dengan `provider: dynamic`, peranti dibekalkan semasa aplikasi berjalan melalui perkhidmatan API oleh klien grafik atau [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**10**:

[Perkhidmatan Hysteria Realm](/configuration/service/hysteria-realm/) baharu mempertemukan klien dengan pelayan untuk rentasan NAT Hysteria2. Pelayan Hysteria2 di sebalik NAT mendaftar dengan realm melalui medan inbound baharu [`realm`](/configuration/inbound/hysteria2/#realm) dan klien bersambung kepadanya melalui realm menggunakan medan outbound baharu [`realm`](/configuration/outbound/hysteria2/#realm). [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) mengehadkan sambungan realm kepada satu versi IP dan [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mengekalkan pemetaan port UDP pada get laluan setempat melalui UPnP atau NAT-PMP.

**11**:

Sambungan klien Hysteria2 kini meniru jabat tangan QUIC Chrome secara lalai, menjadikan trafik lebih sukar dikenal pasti melalui cap jari jabat tangan. Oleh sebab Chrome tidak mengisytiharkan sokongan Ed25519, jabat tangan dengan pelayan yang menggunakan sijil Ed25519 akan gagal. Lihat [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Turut menambah [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) dan [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) serta memperkenalkan `gecko` sebagai jenis pengaburan trafik QUIC baharu di samping `salamander`, dengan [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) dan [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) yang boleh dikonfigurasikan.

**12**:

Medan padanan respons ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) dan [`response_extra`](/configuration/dns/rule/#response_extra)) memadankan respons DNS yang telah dinilai. Medan ini dikawal oleh medan baharu [`match_response`](/configuration/dns/rule/#match_response) dan diisi oleh tindakan peraturan DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) terdahulu. Tindakan [`respond`](/configuration/dns/rule_action/#respond) juga boleh mengembalikan respons yang dinilai itu secara langsung.

`evaluate` boleh memberikan `tag` kepada setiap respons supaya beberapa respons yang telah dinilai boleh disimpan serentak dan dipilih melalui peraturan `match_response` bertag. Medan baharu [`race`](/configuration/dns/rule_action/#race) membolehkan peraturan yang bergantung pada respons bersaing secara selari. Peraturan pertama yang sepadan berkuat kuasa dan pertanyaan selebihnya dibatalkan. Pilihan `speculative` boleh memulakan pertanyaan `evaluate` dan `route` sementara peraturan yang bersaing masih menunggu keputusan.

Perubahan ini menamatkan penggunaan medan penapis alamat lama (`ip_cidr`, `ip_is_private` tanpa `match_response`) dalam peraturan DNS, pilihan tindakan peraturan DNS lama `strategy` dan item peraturan DNS lama `rule_set_ip_cidr_accept_empty`. Ketiga-tiganya akan dialih keluar dalam sing-box 1.16.0. Lihat [Migrasi](/migration/#pindahkan-medan-penapis-alamat-kepada-pemadanan-respons-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` dan `query_type` dalam peraturan DNS serta `query_type` dalam set peraturan yang dirujuk kini berkuat kuasa setiap kali peraturan DNS dinilai. Ini termasuk padanan daripada penyelesaian domain dalaman yang tidak menyasarkan pelayan DNS tertentu (contohnya tindakan peraturan penghalaan `resolve` tanpa tetapan `server`). Gabungan medan ini dengan mana-mana medan DNS lama yang ditamatkan dalam **12** dalam konfigurasi DNS yang sama tidak lagi disokong dan akan ditolak semasa permulaan. Lihat [Migrasi](/migration/#perubahan-tingkah-laku-ip_version-dan-query_type-dalam-peraturan-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Padanan set peraturan selama ini diterangkan sebagai padanan gabungan, iaitu medan peraturan dalam set dianggap digabungkan ke dalam peraturan yang merujuknya. Namun, penerangan ini hanya mudah difahami apabila set tersebut mengandungi satu peraturan `default` sahaja tanpa `invert`. Padanan gabungan kini terhad kepada kes ini sahaja. Set peraturan lain yang dirujuk dipadankan sebagai `other field`, yang sepadan jika mana-mana peraturannya sepadan secara tersendiri. Oleh sebab tingkah laku terdahulu dalam kes yang dibetulkan ini pada dasarnya tidak ditakrifkan, di luar jangkaan dan sukar difahami, kami tidak menganggap pembetulan ini menjejaskan keserasian, kecuali bagi konfigurasi yang berfungsi tanpa diketahui sebabnya oleh penulisnya.

**15**:

Cache DNS optimistik mengembalikan respons cache yang telah tamat tempoh dengan serta-merta sambil menyegarkannya semula di latar belakang. Ini mengurangkan kependaman bagi pertanyaan berulang yang paling lambat. Dayakannya melalui [`optimistic`](/configuration/dns/#optimistic) dalam pilihan DNS. Cache boleh dikekalkan selepas mula semula dengan pilihan fail cache baharu [`store_dns`](/configuration/experimental/cache-file/#store_dns). Medan [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) bagi setiap pertanyaan juga tersedia untuk tindakan peraturan DNS dan tindakan peraturan penghalaan `resolve`.

Perubahan ini menamatkan penggunaan pilihan DNS `independent_cache` dan pilihan fail cache `store_rdrc` (digantikan dengan `store_dns`). Kedua-duanya akan dialih keluar dalam sing-box 1.16.0. Lihat [Migrasi](/migration/#pindahkan-cache-dns-bebas-migrate-independent-dns-cache).

**16**:

Menambah [`dns.timeout`](/configuration/dns/#timeout) yang boleh ditindih bagi setiap pertanyaan melalui [tindakan peraturan DNS](/configuration/dns/rule_action/#timeout) dan [tindakan peraturan penghalaan `resolve`](/configuration/route/rule_action/#timeout) serta medan `timeout` pada [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

[Pelayan DNS mDNS](/configuration/dns/server/mdns/) baharu menghantar pertanyaan melalui multisiar pada rangkaian setempat. [Pelayan DNS setempat](/configuration/dns/server/local/) lalai turut menyelesaikan `*.local.` dan zon songsang pautan setempat IPv4/IPv6. Pilihan baharu [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) menjawab pertanyaan hos berlabel tunggal menggunakan [penyelesai jiran](/configuration/shared/neighbor/).

Item peraturan DNS baharu [`preferred_by`](/configuration/dns/rule/#preferred_by) memadankan domain yang dianggap sebagai nama pilihan oleh pelayan DNS yang disenaraikan. Jenis pelayan yang disokong ialah `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` dan `resolved`.

**18**:

Item peraturan baharu untuk memadankan peranti LAN mengikut alamat MAC dan nama hos melalui [penyelesaian jiran](/configuration/shared/neighbor/). Disokong pada Linux, macOS atau dalam klien grafik pada Android dan macOS.

Lihat [Peraturan Penghalaan](/configuration/route/rule/#source_mac_address) dan [Peraturan DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Menambah [`dns_mode`](/configuration/inbound/tun/#dns_mode) dan [`dns_address`](/configuration/inbound/tun/#dns_address) pada inbound TUN. Mod lalai `hijack` kini menetapkan DNS antara muka asli platform (`systemd-resolved` pada Linux, DNS bagi setiap antara muka pada Windows dan Apple) dan menyediakan pemintasan DNS pada peringkat platform (peraturan `iproute2` pada Linux, DNAT nftables apabila `auto_redirect` didayakan dan penapis WFP pada Windows apabila `strict_route` didayakan).

**20**:

Medan [NAT UDP](/configuration/shared/udp-nat/) baharu [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) dan [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) mengkonfigurasi tingkah laku pemetaan dan penapisan NAT serta bilangan maksimum sesi NAT UDP untuk inbound TUN dan TProxy serta titik akhir WireGuard.

**21**:

Tindakan `sniff` kini berfungsi semasa pra-padanan untuk sambungan UDP.

Lihat [Pra-padanan](/configuration/shared/pre-match/#sniff).

**22**:

Pilihan peringkat atas baharu [`http_clients`](/configuration/shared/http-client/) mentakrifkan klien HTTP yang boleh digunakan semula (enjin, versi, pendail, TLS serta parameter HTTP/2 dan QUIC). Komponen yang membuat permintaan HTTP keluar, iaitu set peraturan jauh, penyedia sijil ACME dan Cloudflare Origin CA serta `verify_client_url` DERP, kini menerima objek klien HTTP sebaris atau tag entri `http_clients`. Ini menggantikan medan dail dan TLS yang sebelum ini dinyatakan sebaris dalam setiap komponen.

[`route.default_http_client`](/configuration/route/#default_http_client) memilih klien lalai untuk set peraturan jauh. Penggunaan kaedah sandaran lama (menggunakan outbound lalai apabila `http_clients` kosong sepenuhnya) telah ditamatkan. Kaedah ini akan dialih keluar dalam sing-box 1.16.0 bersama-sama pilihan set peraturan jauh lama `download_detour`.

**23**:

Parameter [HTTP/2](/configuration/shared/http2/) dan [QUIC](/configuration/shared/quic/) kini dikongsi oleh outbound berasaskan QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) dan klien HTTP yang menjalankan HTTP/2 atau HTTP/3.

Perubahan ini menamatkan penggunaan medan penalaan Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` dan `disable_mtu_discovery`. Medan ini akan dialih keluar dalam sing-box 1.16.0.

**24**:

Pilihan ACME sebaris dalam TLS telah ditamatkan dan digantikan dengan sistem [penyedia sijil](/configuration/shared/certificate-provider/) yang dirujuk melalui medan TLS baharu [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Penyedia [ACME](/configuration/shared/certificate-provider/acme/) menambah pilihan `account_key`, `key_type`, `profile` (termasuk sijil alamat IP) dan `http_client`. Penyedia [cabaran DNS-01](/configuration/shared/dns01_challenge/) pula mendapat pilihan `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` dan `override_domain`. Lihat [Migrasi](/migration/#pindahkan-acme-sebaris-kepada-penyedia-sijil-migrate-inline-acme-to-certificate-provider).

**25**:

Lihat [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) dan [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Menambah medan TLS outbound [`spoof`](/configuration/shared/tls/#spoof) dan [`spoof_method`](/configuration/shared/tls/#spoof_method) serta medan tindakan peraturan penghalaan [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Apabila didayakan, ClientHello palsu yang membawa SNI dalam senarai dibenarkan dihantar sebelum jabat tangan sebenar untuk mengelirukan peranti perantara yang menapis SNI. Ciri ini memerlukan `CAP_NET_RAW` + `CAP_NET_ADMIN` atau akses root pada Linux dan macOS serta keistimewaan Pentadbir pada Windows (ARM64 tidak disokong).

**27**:

Nilai baharu `windows` untuk [`engine`](/configuration/shared/tls/#engine) TLS outbound menghalakan jabat tangan TLS melalui Schannel menggunakan SSPI pada Windows binaan 17763 atau lebih baharu.

Nilai baharu `apple` untuk `engine` TLS outbound menghalakan jabat tangan TLS melalui `Network.framework`. Nilai baharu `apple` untuk [`engine` klien HTTP](/configuration/shared/http-client/#engine) pula menghalakan permintaan HTTP melalui `NSURLSession`.

**28**:

Medan baharu [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) menjalankan pelayan SSH Tailscale pada port 22 tailnet. Akses dikawal oleh ACL SSH dalam konsol pentadbir Tailscale.

Titik akhir [Tailscale](/configuration/endpoint/tailscale/) kini turut menyokong [Taildrop](https://tailscale.com/kb/1106/taildrop). Fail yang diterima disimpan dalam direktori yang ditetapkan oleh [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Fail boleh dihantar dan diurus melalui klien grafik, Papan Pemuka atau arahan `sing-box api`.

**29**:

sing-box kini menyediakan [JSON Schema](/configuration/schema/) untuk konfigurasinya bagi membolehkan pelengkapan automatik dan pengesahan dalam editor yang serasi. Skema yang diterbitkan bersama dokumentasi boleh dipilih melalui medan peringkat atas baharu `$schema`, manakala arahan baharu `sing-box schema` menjana skema yang sepadan dengan binari semasa dan tag binaannya.

**30**:

Medan [`tag`](/configuration/rule-set/#tag) set peraturan kini menerima senarai tag untuk mentakrifkan beberapa set peraturan yang berkongsi pilihan lain sekali gus. Setiap tag menggantikan ruang letak `{tag}` dalam `path` atau `url`. Pilihan baharu [`initial_path`](/configuration/rule-set/#initial_path) menyediakan kandungan awal untuk set peraturan jauh.

**31**:

Klien [sing-box untuk Desktop](/clients/desktop/) baharu menawarkan pengalaman yang setara dengan klien grafik sing-box standard lain. Klien ini tersedia untuk Windows 10+ (x64 / x86 / arm64) dan Linux (x64 / arm64 / armv7l) melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Binaan jailbreak baharu klien iOS [sing-box untuk Apple](/clients/apple/) tersedia dalam bentuk pakej `.deb` untuk iOS 15.0+ dengan jailbreak tanpa root melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Berbeza dengan binaan App Store dan TestFlight, binaan ini boleh menjalankan [pelayan SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) pada peranti dan menyokong [padanan proses](/configuration/route/rule/#process_name) dalam peraturan penghalaan dan DNS.

**33**:

Pakej Linux dan imej Docker kini diterbitkan melalui empat saluran, iaitu `sing-box` / `latest` (keluaran stabil), `sing-box-beta` / `latest-beta` (prakeluaran stabil), `sing-box-testing` / `latest-testing` (cabang testing) dan `sing-box-oldstable` / `latest-oldstable` (cabang stabil terdahulu).

**34**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.14.0 memerlukan sekurang-kurangnya Go 1.25 untuk dikompil.

#### 1.14.0-rc.5

* Pembaikan dan penambahbaikan

#### 1.13.21

* Pembaikan dan penambahbaikan

#### 1.14.0-rc.4

* Pembaikan dan penambahbaikan

#### 1.13.20

* Pembaikan dan penambahbaikan

#### 1.14.0-rc.2

* Memindahkan klien platform Apple ke akaun pembangun Apple baharu **1**
* Pembaikan dan penambahbaikan

**1**:

Bagi klien kendiri macOS, profil dan tetapan tidak diwarisi. Lihat [Migrasi](/migration/#pindahkan-data-klien-kendiri-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Pembaikan dan penambahbaikan

#### 1.13.19

* Pembaikan dan penambahbaikan

#### 1.14.0-beta.16

* Pembaikan dan penambahbaikan

#### 1.14.0-beta.15

* Menambah arahan `api` **1**
* Menambah sokongan Taildrop **2**
* Menambah pilihan `listen_port` pada titik akhir Tailscale
* Pembaikan dan penambahbaikan

**1**:

Arahan baharu `sing-box api` ialah klien CLI untuk [perkhidmatan API](/configuration/service/api/) yang menyediakan operasi yang sama seperti dalam klien grafik dan Papan Pemuka.

**2**:

Titik akhir [Tailscale](/configuration/endpoint/tailscale/) kini menyokong [Taildrop](https://tailscale.com/kb/1106/taildrop), ciri perkongsian fail Tailscale. Fail yang diterima disimpan dalam direktori yang ditetapkan melalui pilihan baharu [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` secara lalai). Fail boleh dihantar dan diurus melalui klien grafik, Papan Pemuka atau arahan baharu `sing-box api`.

#### 1.14.0-beta.14

* Pembaikan dan penambahbaikan

#### 1.13.18

* Mengemas kini naiveproxy kepada v150.0.7871.63-1
* Pembaikan dan penambahbaikan

#### 1.14.0-beta.10

* Pembaikan dan penambahbaikan

#### 1.14.0-beta.7

* Menambah peniruan cap jari QUIC Chrome untuk Hysteria2 **1**
* Mengemas kini quic-go kepada v0.61.0
* Mengemas kini tailscale kepada v1.102.1
* Mengemas kini gvisor kepada 20260727.0
* Pembaikan dan penambahbaikan

**1**:

Sambungan klien Hysteria2 kini meniru jabat tangan QUIC Chrome secara lalai, menjadikan trafik lebih sukar dikenal pasti melalui cap jari jabat tangan. Oleh sebab Chrome tidak mengisytiharkan sokongan Ed25519, jabat tangan dengan pelayan yang menggunakan sijil Ed25519 akan gagal. Lihat [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Mengalih keluar metadata klien daripada permintaan AnyTLS secara lalai **1**
* Mengemas kini naiveproxy kepada v150.0.7871.63-1
* Pembaikan dan penambahbaikan

**1**:

Kami mendapati bahawa pelaksanaan klien AnyTLS memuat naik metadata yang **tidak digunakan oleh pelayan sumber terbuka**. Terdapat laporan bahawa pembekal menggunakannya untuk membina profil pengguna dan mendiskriminasi mereka. Kami kini membiarkan metadata ini kosong secara lalai dan membolehkan anda menyesuaikannya. Lihat [Metadata klien AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Mengalih keluar metadata klien daripada permintaan AnyTLS secara lalai **1**
* Pembaikan dan penambahbaikan

**1**:

Kami mendapati bahawa pelaksanaan klien AnyTLS memuat naik metadata yang **tidak digunakan oleh pelayan sumber terbuka**. Terdapat laporan bahawa pembekal menggunakannya untuk membina profil pengguna dan mendiskriminasi mereka. Kami kini membiarkan metadata ini kosong secara lalai dan membolehkan anda menyesuaikannya. Lihat [Metadata klien AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Pembaikan dan penambahbaikan

#### 1.13.15

* Pembaikan dan penambahbaikan

#### 1.14.0-beta.2

* Menambah sokongan [JSON Schema](/configuration/schema/) **1**
* Pembaikan dan penambahbaikan

**1**:

sing-box kini menyediakan JSON Schema untuk konfigurasinya bagi membolehkan pelengkapan automatik dan pengesahan dalam editor yang serasi. Skema yang diterbitkan bersama dokumentasi boleh dipilih melalui medan peringkat atas baharu `$schema`, manakala arahan baharu `sing-box schema` menjana skema yang sepadan dengan binari semasa dan tag binaannya.

Kami juga telah menambah baik pengalaman menggunakan editor JSON dalam klien grafik pada macOS, Android, Windows dan Linux serta menambah sokongan pelengkapan automatik berasaskan skema.

#### 1.14.0-beta.1

* Membetulkan semantik padanan set peraturan yang tidak ditakrifkan **1**
* Menambah sokongan penilaian respons DNS secara selari **2**
* Pembaikan dan penambahbaikan

**1**:

Padanan set peraturan selama ini diterangkan sebagai padanan gabungan, iaitu medan peraturan dalam set dianggap digabungkan ke dalam peraturan yang merujuknya. Namun, penerangan ini hanya mudah difahami apabila set tersebut mengandungi satu peraturan `default` sahaja tanpa `invert`. Padanan gabungan kini terhad kepada kes ini sahaja. Set peraturan lain yang dirujuk dipadankan sebagai `other field`, yang sepadan jika mana-mana peraturannya sepadan secara tersendiri. Oleh sebab tingkah laku terdahulu dalam kes yang dibetulkan ini pada dasarnya tidak ditakrifkan, di luar jangkaan dan sukar difahami, kami tidak menganggap pembetulan ini menjejaskan keserasian, kecuali bagi konfigurasi yang berfungsi tanpa diketahui sebabnya oleh penulisnya.

**2**:

Tindakan [`evaluate`](/configuration/dns/rule_action/#evaluate) kini boleh memberikan `tag` kepada setiap respons supaya beberapa respons yang telah dinilai boleh disimpan serentak dan dipilih melalui peraturan [`match_response`](/configuration/dns/rule/#match_response) bertag. Medan baharu [`race`](/configuration/dns/rule_action/#race) membolehkan peraturan yang bergantung pada respons bersaing secara selari. Peraturan pertama yang sepadan berkuat kuasa dan pertanyaan selebihnya dibatalkan. Pilihan baharu `speculative` boleh memulakan pertanyaan `evaluate` dan `route` sementara peraturan yang bersaing masih menunggu keputusan. Ini mengurangkan kependaman tetapi mungkin menghasilkan pertanyaan yang tidak digunakan.

#### 1.14.0-alpha.50

* Meningkatkan kesalingoperasian OpenVPN **1**
* Meningkatkan kesalingoperasian OpenConnect **2**
* Menambah sokongan semakan hos Fortinet **3**
* Pembaikan dan penambahbaikan

**1**:

Klien dan pelayan OpenVPN kini serasi dengan lebih banyak pemasangan sedia ada melalui mod kunci statik, tambahan sifer dan ringkasan mesej lama serta semakan tujuan sijil, penggunaan kunci, penggunaan kunci lanjutan dan profil sijil yang serasi dengan OpenVPN. Kedua-duanya turut menyokong lebih banyak pilihan OpenVPN untuk pengalamatan terowong, pengiraan MSS, tetingkap main semula, pemasa dan rundingan semula TLS. [Pelayan DNS OpenVPN](/configuration/dns/server/openvpn/) baharu boleh menggunakan pilihan DNS moden dan lama yang dihantar oleh pelayan OpenVPN, manakala pelayan sing-box boleh menghantar kedua-dua bentuk pilihan ini.

**2**:

Klien OpenConnect kini menyokong sesi pengesahan sedia ada, pengesahan OIDC Bearer, medan tambahan untuk platform dan identiti mudah alih AnyConnect, pemampatan AnyConnect serta kawalan untuk MTU, DPD, masa penyambungan semula, kekalan sambungan TCP, kepercayaan TLS dan penyematan sijil. [Pelayan DNS OpenConnect](/configuration/dns/server/openconnect/) baharu boleh menggunakan penyelesai DNS terpisah yang dihantar oleh pelayan serta penyelesai umum yang dihantar jika pilihan itu didayakan.

**3**:

Titik akhir [Klien OpenConnect](/configuration/endpoint/openconnect/) kini boleh menghantar hasil semakan hos Fortinet melalui pilihan baharu [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Menambah sokongan SSO untuk AnyConnect **1**
* Menambah sokongan Linux untuk [aplikasi klien desktop](/clients/desktop/) **2**
* Pembaikan dan penambahbaikan

**1**:

Titik akhir [Klien OpenConnect](/configuration/endpoint/openconnect/) kini menyokong pengesahan SSO (daftar masuk tunggal) untuk pelayan Cisco AnyConnect melalui klien grafik sing-box.

**2**:

Klien [sing-box untuk Desktop](/clients/desktop/) kini tersedia untuk Linux (x64 / arm64 / armv7l) melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Menambah sokongan untuk klien dan pelayan OpenVPN **1**
* Menambah sokongan klien OpenConnect **2**
* Pembaikan dan penambahbaikan

**1**:

Titik akhir baharu [Klien OpenVPN](/configuration/endpoint/openvpn-client/) dan [Pelayan OpenVPN](/configuration/endpoint/openvpn-server/) serasi dengan klien dan pelayan OpenVPN standard. Pengesahan klien secara interaktif tersedia melalui klien grafik sing-box dan [Papan Pemuka](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Titik akhir [Klien OpenConnect](/configuration/endpoint/openconnect/) baharu menyokong pelayan VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure dan Juniper Network Connect. Pengesahan interaktif tersedia melalui klien grafik sing-box dan [Papan Pemuka](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Menambah sokongan berbilang tag untuk set peraturan **1**
* Menambah pilihan NAT UDP baharu **2**
* Pembaikan dan penambahbaikan

**1**:

Medan [`tag`](/configuration/rule-set/#tag) set peraturan kini menerima senarai tag untuk mentakrifkan beberapa set peraturan yang berkongsi pilihan lain sekali gus. Setiap tag menggantikan ruang letak `{tag}` dalam `path` atau `url`.

**2**:

Medan [NAT UDP](/configuration/shared/udp-nat/) baharu [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) dan [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) mengkonfigurasi tingkah laku pemetaan dan penapisan NAT serta bilangan maksimum sesi NAT UDP untuk inbound TUN dan TProxy serta titik akhir WireGuard.

#### 1.14.0-alpha.45

* Menambah baik aplikasi klien Windows **1**
* Pembaikan dan penambahbaikan

**1**:

[Klien Windows](/clients/desktop/) kini menyertakan pengemas kini, menyokong perkongsian profil sing-box dan fail JSON melalui fungsi perkongsian asli Windows serta membetulkan terminal SSH Tailscale. [Pelayan SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) kini boleh membuka sesi untuk mana-mana pengguna setempat dalam klien grafik, manakala klien baris perintah masih terhad kepada pengguna yang menjalankan sing-box. Selain itu, konfigurasi yang menggunakan keistimewaan yang tidak berkaitan dengan rangkaian kini ditolak secara lalai. Mod tidak selamat tersedia untuk membenarkannya.

#### 1.14.0-alpha.44

* Memperkenalkan [aplikasi klien Windows baharu](/clients/desktop/) kami **1**
* Pembaikan dan penambahbaikan

**1**:

[Klien Windows](/clients/desktop/) baharu menawarkan pengalaman yang setara dengan klien grafik sing-box standard lain. Klien ini tersedia untuk Windows 10+ (x64 / x86 / arm64) dan diedarkan sebagai pemasang melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Menambah sokongan ruang nama rangkaian **1**
* Pembaikan dan penambahbaikan

**1**:

Pilihan baharu [`network_namespaces`](/configuration/network-namespace/) mentakrifkan ruang nama rangkaian Linux untuk inbound dan outbound. Ruang nama ini dirujuk mengikut tag melalui medan tun [`netns`](/configuration/inbound/tun/#netns) baharu dan medan `netns` sedia ada dalam [Dengar](/configuration/shared/listen/#netns) dan [Dail](/configuration/shared/dial/#netns).

Jenis [`unshare`](/configuration/network-namespace/unshare/) mencipta ruang nama semasa permulaan tanpa memerlukan keistimewaan root. sing-box yang berjalan tanpa root boleh menyediakan tun (termasuk `auto_route` dan `auto_redirect`) dalam ruang nama yang boleh dimasuki menggunakan `nsenter`.

#### 1.14.0-alpha.42

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.41

* Menambah sokongan bridge pada Windows **1**
* Menambah sokongan `preferred_by` untuk bridge **2**
* Menambah sekatan versi IP untuk realm Hysteria2 **3**
* Menambah pemetaan port untuk realm Hysteria2 **4**
* Pembaikan dan penambahbaikan

**1**:

Outbound [`bridge`](/configuration/outbound/bridge/) kini disokong pada Windows melalui WinDivert dan memerlukan keistimewaan Pentadbir.

**2**:

Outbound [`bridge`](/configuration/outbound/bridge/) kini berfungsi dengan item peraturan penghalaan [`preferred_by`](/configuration/route/rule/#preferred_by). Kami mengesyorkan penggunaan `preferred_by` sebagai syarat dalam peraturan `route` kerana ia hanya sepadan semasa [pra-padanan](/configuration/shared/pre-match/) dan mengecualikan alamat setempat yang tidak boleh dihalakan.

**3**:

Medan inbound dan outbound baharu [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) mengehadkan sambungan realm (STUN, penebukan lubang NAT dan laluan QUIC yang terhasil) kepada satu versi IP.

**4**:

Medan inbound dan outbound baharu [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mengekalkan pemetaan port UDP pada get laluan setempat melalui UPnP atau NAT-PMP untuk meningkatkan kebolehpercayaan penebukan lubang NAT di sebalik get laluan yang menyokongnya.

#### 1.14.0-alpha.40

* Menambah outbound bridge **1**
* Pembaikan dan penambahbaikan

**1**:

Outbound `bridge` baharu ialah padanan `direct` pada L3. Ia memajukan trafik L3 (TCP, UDP dan ICMP) daripada TUN atau titik akhir L3 lain terus keluar melalui antara muka rangkaian tanpa melalui terjemahan L3 ke L4. Ciri ini memerlukan keistimewaan khas dan disokong pada Linux, macOS, Android dengan akses root dan iOS yang telah dijailbreak.

Lihat [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Menambah sokongan pemajuan L3 **1**
* Pembaikan dan penambahbaikan

**1**:

Susulan sokongan proksi ICMP yang diperkenalkan dalam sing-box 1.13.0, trafik TCP dan UDP daripada inbound L3 (TUN, WireGuard dan Tailscale) kini boleh dimajukan terus ke titik akhir WireGuard dan Tailscale pada L3 tanpa melalui terjemahan L3 ke L4.

Lihat [Pra-padanan](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Menambah sokongan protokol Snell **1**
* Pembaikan dan penambahbaikan

**1**:

Surge percaya bahawa [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) boleh kekal tersembunyi dengan menutup kod sumbernya dan mengehadkan pengedarannya, tetapi ini sudah mustahil pada tahun 2026. Snell masih mempunyai kelebihan yang tiada pada protokol trafik rawak lain, seperti sokongan pemultipleksan dengan semantik TCP yang lengkap dan kepelbagaian ciri trafik. Oleh itu, kami [melaksanakannya dalam Go](https://github.com/SagerNet/sing-snell) tanpa perlu mereka bentuk protokol baharu. Pelaksanaan ini menyokong semua ciri kecuali proksi QUIC v5, dengan tingkah laku yang sedekat mungkin dengan pelaksanaan rasmi dan prestasi yang sekurang-kurangnya setanding dengannya.

Lihat [Inbound Snell](/configuration/inbound/snell/) dan [Outbound Snell](/configuration/outbound/snell/).

#### 1.13.14

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.33

* Menambah keluaran untuk iOS yang telah dijailbreak **1**
* Pembaikan dan penambahbaikan

**1**:

Binaan jailbreak baharu klien iOS [sing-box untuk Apple](/clients/apple/) tersedia dalam bentuk pakej `.deb` untuk iOS 15.0+ dengan jailbreak tanpa root melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Berbeza dengan binaan App Store dan TestFlight, binaan ini boleh menjalankan [pelayan SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) pada peranti dan menyokong [padanan proses](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` dan sebagainya) dalam peraturan penghalaan dan DNS.

#### 1.14.0-alpha.32

* Menambah sokongan papan pemuka untuk perkhidmatan API **1**
* Menambah perkhidmatan USB/IP **2**
* Pembaikan dan penambahbaikan

**1**:

[Perkhidmatan API sing-box](/configuration/service/api/) kini boleh memuat turun, mengemas kini dan menyediakan [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) terus melalui pendengarnya dengan menggunakan pilihan baharu [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Perkhidmatan baharu [Pelayan USB/IP](/configuration/service/usbip-server/) dan [Klien USB/IP](/configuration/service/usbip-client/) mengeksport dan mengimport peranti USB melalui protokol [USB/IP](https://usbip.sourceforge.net/). Kedua-duanya dibina berasaskan [sing-usbip](https://github.com/SagerNet/sing-usbip) yang menambah sokongan penyambungan semasa operasi sambil mengekalkan keserasian dengan USB/IP standard. Peranti setempat yang dipilih dalam konfigurasi (`provider: default`) dieksport melalui CLI pada Linux, Windows dan macOS dengan keistimewaan yang lebih tinggi (macOS turut memerlukan binaan CGO dan Perlindungan Integriti Sistem yang dinyahdayakan). Dengan `provider: dynamic`, peranti dibekalkan semasa aplikasi berjalan melalui perkhidmatan API oleh klien grafik pada macOS dan Android atau [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.31

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.30

* Memperkenalkan perkhidmatan API sing-box **1**
* Apple/Android: Memperkenalkan kawalan jauh **2**
* Memperkenalkan Papan Pemuka sing-box **3**
* Pembaikan dan penambahbaikan

**1**:

[Perkhidmatan API sing-box](/configuration/service/api/) baharu ialah pelayan gRPC untuk memantau dan mengawal tika sing-box yang sedang berjalan. Ia menyediakan antara muka yang sama seperti yang digunakan oleh klien grafik secara setempat, termasuk status perkhidmatan, log, kumpulan outbound (pemilihan dan ujian URL), mod Clash, penjejakan sambungan serta alat seperti ujian kualiti rangkaian, ujian STUN dan operasi Tailscale.

**2**:

Klien grafik untuk platform Apple dan Android kini boleh mengawal tika sing-box jauh yang menjalankan perkhidmatan API. Pelayan jauh (URL dan rahsia) diurus dalam tetapan. Anda kemudian boleh beralih antara perkhidmatan setempat dengan tika jauh pada halaman papan pemuka, log, sambungan, kumpulan dan alat.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ialah klien web baharu untuk perkhidmatan API yang menawarkan pengalaman hampir sama dengan klien grafik. Tika awam tersedia di <http://sing-box-dashboard.sagernet.org> (pintasan: dash.sing-box.app).

#### 1.14.0-alpha.29

* Pembaikan dan penambahbaikan

#### 1.13.13

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.27

* Menambah pelayan SSH Tailscale **1**
* Pembaikan dan penambahbaikan

**1**:

Menambah medan [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) pada titik akhir [Tailscale](/configuration/endpoint/tailscale/) untuk menjalankan pelayan SSH Tailscale pada port 22 tailnet. Akses dikawal oleh ACL SSH dalam konsol pentadbir Tailscale yang memetakan setiap sambungan kepada pengguna setempat (tingkah laku berbeza mengikut platform, iOS dan tvOS belum disokong). Nilainya boleh berupa `true` (bersamaan dengan `{ "enabled": true }`) atau objek yang turut menetapkan [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) dan [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Menambah pengaburan gecko untuk Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

Menambah `gecko` sebagai jenis pengaburan trafik QUIC baharu untuk [inbound Hysteria2](/configuration/inbound/hysteria2/#obfstype) dan [outbound](/configuration/outbound/hysteria2/#obfstype) di samping `salamander` yang sedia ada. Gecko menyokong medan [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (lalai 512) dan [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (lalai 1200) yang boleh dikonfigurasikan.

#### 1.14.0-alpha.25

* Membatalkan penamatan medan dail titik akhir Tailscale dan mengalih keluar `control_http_client` **1**
* Pembaikan dan penambahbaikan

**1**:

Medan `control_http_client` pada titik akhir [Tailscale](/configuration/endpoint/tailscale/) yang diperkenalkan dalam `1.14.0-alpha.13` telah dialih keluar dan penamatan [Medan Dail](/configuration/endpoint/tailscale/#medan-dail-dial-fields) telah dibatalkan.

#### 1.13.12

* Mengemas kini naiveproxy kepada v148.0.7778.96-1
* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.22

* Menambah perkhidmatan Hysteria Realm dan sokongan rentasan NAT untuk Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

[Perkhidmatan Hysteria Realm](/configuration/service/hysteria-realm/) baharu mempertemukan klien dengan pelayan untuk rentasan NAT Hysteria2. Pelayan Hysteria2 di sebalik NAT mendaftar dengan realm melalui medan inbound baharu [`realm`](/configuration/inbound/hysteria2/#realm) dan klien bersambung kepadanya melalui realm menggunakan medan outbound baharu [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Membolehkan mod DNS TUN disesuaikan dan memintas DNS antara muka secara lalai **1**
* Menambah pelayan DNS mDNS **2**
* Menambah item peraturan DNS `preferred_by` **3**
* Menambah penyelesaian nama hos berasaskan jiran untuk pelayan DNS setempat **4**
* Mengemas kini NaiveProxy kepada 148.0.7778.96-1
* Menambah kaedah pemalsuan TLS dan sokongan tindakan peraturan penghalaan **5**
* Pembaikan dan penambahbaikan

**1**:

Menambah [`dns_mode`](/configuration/inbound/tun/#dns_mode) dan [`dns_address`](/configuration/inbound/tun/#dns_address) pada inbound TUN. Mod lalai `hijack` kini menetapkan DNS antara muka asli platform (`systemd-resolved` pada Linux, DNS bagi setiap antara muka pada Windows dan Apple) dan menyediakan pemintasan DNS pada peringkat platform (peraturan `iproute2` pada Linux, DNAT nftables apabila `auto_redirect` didayakan dan penapis WFP pada Windows apabila `strict_route` didayakan).

**2**:

[Pelayan DNS mDNS](/configuration/dns/server/mdns/) baharu menghantar pertanyaan melalui multisiar pada rangkaian setempat. [Pelayan DNS setempat](/configuration/dns/server/local/) lalai turut menyelesaikan `*.local.` dan zon songsang pautan setempat IPv4/IPv6.

**3**:

Item peraturan DNS baharu [`preferred_by`](/configuration/dns/rule/#preferred_by) memadankan domain yang dianggap sebagai nama pilihan oleh pelayan DNS yang disenaraikan. Jenis pelayan yang disokong ialah `hosts`, `local`, `mdns`, `tailscale` dan `resolved`. Halaman contoh [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) dan [Resolved](/configuration/dns/server/resolved/) telah dikemas kini untuk menggunakan item peraturan ini bagi menggantikan gabungan `evaluate` + `ip_accept_any` + `respond` yang digunakan sebelum ini.

**4**:

Menambah [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) pada pelayan DNS setempat. Bagi akhiran yang disenaraikan (setiap satunya bermula dengan `.`), pertanyaan A/AAAA untuk hos berlabel tunggal di bawah akhiran tersebut dijawab oleh [penyelesai jiran](/configuration/shared/neighbor/) dan bukannya pelayan huluan (contohnya `[".", ".lan"]`).

**5**:

Menambah [kaedah pemalsuan](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` dan `wrong-timestamp` serta menambah [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) pada tindakan peraturan penghalaan untuk membolehkan pemalsuan TLS bagi setiap peraturan tanpa tetapan TLS outbound.

#### 1.14.0-alpha.20

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.19

* Mengekalkan komen semasa pemformatan
* Menambah pilihan sifer, MAC dan algoritma pertukaran kunci untuk outbound SSH **1**
* Menambah pilihan tamat masa pertanyaan DNS **2**
* Pembaikan dan penambahbaikan

**1**:

Lihat [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Menambah [`dns.timeout`](/configuration/dns/#timeout) yang boleh ditindih bagi setiap pertanyaan melalui [tindakan peraturan DNS](/configuration/dns/rule_action/#timeout) dan [tindakan peraturan penghalaan `resolve`](/configuration/route/rule_action/#timeout) serta medan `timeout` pada [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Menambah enjin TLS Windows **1**
* Pembaikan dan penambahbaikan

**1**:

Nilai baharu `windows` untuk [`engine`](/configuration/shared/tls/#engine) TLS outbound menghalakan jabat tangan TLS melalui Schannel menggunakan SSPI. Hanya tersedia pada Windows binaan 17763 atau lebih baharu (Windows 10 versi 1809, Windows Server 2019 atau lebih baharu). TLS 1.3 hanya dirundingkan pada Windows 11 atau Windows Server 2022 dan versi yang lebih baharu.

#### 1.13.11

* Membetulkan kegagalan pencarian proses yang mula berlaku dalam 1.13.9
* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.16

* Menambah sokongan profil ACME untuk sijil alamat IP **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Penyedia Sijil ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Membetulkan kegagalan pencarian proses yang mula berlaku dalam 1.13.9

#### 1.14.0-alpha.15

* Menambah sokongan domain carian untuk DNS Tailscale **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Pelayan DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.13

* Menyeragamkan klien HTTP **1**
* Menambah enjin HTTP dan TLS Apple **2**
* Menyeragamkan parameter HTTP/2 dan QUIC **3**
* Menambah pemalsuan TLS **4**
* Pembaikan dan penambahbaikan

**1**:

Pilihan peringkat atas baharu [`http_clients`](/configuration/shared/http-client/) mentakrifkan klien HTTP yang boleh digunakan semula (enjin, versi, pendail, TLS serta parameter HTTP/2 dan QUIC). Komponen yang membuat permintaan HTTP keluar, iaitu set peraturan jauh, penyedia sijil ACME dan Cloudflare Origin CA, `verify_client_url` DERP dan `control_http_client` Tailscale, kini menerima objek klien HTTP sebaris atau tag entri `http_clients`. Ini menggantikan medan dail dan TLS yang sebelum ini dinyatakan sebaris dalam setiap komponen.

[`route.default_http_client`](/configuration/route/#default_http_client) memilih klien HTTP lalai untuk set peraturan jauh. Jika kosong, entri `http_clients` pertama digunakan. Penggunaan kaedah sandaran lama (menggunakan outbound lalai apabila `http_clients` kosong sepenuhnya) telah ditamatkan. Kaedah ini akan dialih keluar dalam sing-box 1.16.0 bersama-sama pilihan set peraturan jauh lama `download_detour` dan medan pendail lama pada titik akhir Tailscale.

**2**:

Enjin baharu `apple` tersedia pada platform Apple di dua tempat yang berasingan:

* [`engine` klien HTTP](/configuration/shared/http-client/#engine) menghalakan permintaan HTTP melalui `NSURLSession`.
* [`engine`](/configuration/shared/tls/#engine) TLS outbound menghalakan jabat tangan TLS melalui `Network.framework` untuk sambungan TLS klien melalui TCP langsung.

Kedua-dua enjin mempunyai sekatan platform yang didokumenkan bagi setiap medan.

**3**:

Parameter [HTTP/2](/configuration/shared/http2/) dan [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) kini dikongsi oleh outbound berasaskan QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) dan klien HTTP yang menjalankan HTTP/2 atau HTTP/3.

Perubahan ini menamatkan penggunaan medan penalaan Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` dan `disable_mtu_discovery`. Medan ini akan dialih keluar dalam sing-box 1.16.0.

**4**:

Menambah medan TLS outbound [`spoof`](/configuration/shared/tls/#spoof) dan [`spoof_method`](/configuration/shared/tls/#spoof_method). Apabila didayakan, ClientHello palsu yang membawa SNI dalam senarai dibenarkan dihantar sebelum jabat tangan sebenar untuk mengelirukan peranti perantara yang menapis SNI. Ciri ini memerlukan `CAP_NET_RAW` + `CAP_NET_ADMIN` atau akses root pada Linux dan macOS serta keistimewaan Pentadbir pada Windows (ARM64 tidak disokong). Nama pelayan dalam bentuk alamat IP literal ditolak.

#### 1.14.0-alpha.12

* Membetulkan pelayan DNS fake-ip supaya mengembalikan SUCCESS apabila jenis alamat tidak dikonfigurasikan
* Pembaikan dan penambahbaikan

#### 1.13.8

* Mengemas kini naiveproxy kepada v147.0.7727.49-1
* Membetulkan pelayan DNS fake-ip supaya mengembalikan SUCCESS apabila jenis alamat tidak dikonfigurasikan
* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.11

* Menambah cache DNS optimistik **1**
* Mengemas kini NaiveProxy kepada 147.0.7727.49
* Pembaikan dan penambahbaikan

**1**:

Cache DNS optimistik mengembalikan respons cache yang telah tamat tempoh dengan serta-merta sambil menyegarkannya semula di latar belakang. Ini mengurangkan kependaman bagi pertanyaan berulang yang paling lambat. Dayakannya melalui [`optimistic`](/configuration/dns/#optimistic) dalam pilihan DNS. Cache boleh dikekalkan selepas mula semula dengan pilihan fail cache baharu [`store_dns`](/configuration/experimental/cache-file/#store_dns). Medan [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) bagi setiap pertanyaan juga tersedia untuk tindakan peraturan DNS dan tindakan peraturan penghalaan `resolve`.

Perubahan ini menamatkan penggunaan pilihan DNS `independent_cache` dan pilihan fail cache `store_rdrc` (digantikan dengan `store_dns`). Kedua-duanya akan dialih keluar dalam sing-box 1.16.0. Lihat [Migrasi](/migration/#pindahkan-cache-dns-bebas-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Menambah tindakan peraturan DNS `evaluate` dan medan padanan respons **1**
* `ip_version` dan `query_type` kini turut berkuat kuasa untuk carian DNS dalaman **2**
* Menambah item peraturan `package_name_regex` untuk penghalaan, DNS dan peraturan tanpa kepala **3**
* Menambah inbound cloudflared **4**
* Pembaikan dan penambahbaikan

**1**:

Medan padanan respons ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) dan [`response_extra`](/configuration/dns/rule/#response_extra)) memadankan respons DNS yang telah dinilai. Medan ini dikawal oleh medan baharu [`match_response`](/configuration/dns/rule/#match_response) dan diisi oleh tindakan peraturan DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) terdahulu. Tindakan [`respond`](/configuration/dns/rule_action/#respond) juga boleh mengembalikan respons yang dinilai itu secara langsung.

Perubahan ini menamatkan penggunaan medan penapis alamat lama (`ip_cidr`, `ip_is_private` tanpa `match_response`) dalam peraturan DNS, pilihan tindakan peraturan DNS lama `strategy` dan item peraturan DNS lama `rule_set_ip_cidr_accept_empty`. Ketiga-tiganya akan dialih keluar dalam sing-box 1.16.0. Lihat [Migrasi](/migration/#pindahkan-medan-penapis-alamat-kepada-pemadanan-respons-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` dan `query_type` dalam peraturan DNS serta `query_type` dalam set peraturan yang dirujuk kini berkuat kuasa setiap kali peraturan DNS dinilai. Ini termasuk padanan daripada penyelesaian domain dalaman yang tidak menyasarkan pelayan DNS tertentu (contohnya tindakan peraturan penghalaan `resolve` tanpa tetapan `server`). Gabungan medan ini dengan mana-mana medan DNS lama yang ditamatkan dalam **1** dalam konfigurasi DNS yang sama tidak lagi disokong dan akan ditolak semasa permulaan. Lihat [Migrasi](/migration/#perubahan-tingkah-laku-ip_version-dan-query_type-dalam-peraturan-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Lihat [Peraturan Penghalaan](/configuration/route/rule/#package_name_regex), [Peraturan DNS](/configuration/dns/rule/#package_name_regex) dan [Peraturan Tanpa Kepala](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Lihat [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Pembaikan dan penambahbaikan

#### 1.13.6

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.8

* Menambah profil BBR dan selang lompatan port rawak untuk Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Inbound Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) dan [Outbound Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.7

* Pembaikan dan penambahbaikan

#### 1.13.4

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.4

* Menstrukturkan semula sokongan ACME untuk menggunakan sistem penyedia sijil **1**
* Menambah penyedia sijil Cloudflare Origin CA **2**
* Menambah penyedia sijil Tailscale **3**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Penyedia Sijil](/configuration/shared/certificate-provider/) dan [Migrasi](/migration/#pindahkan-acme-sebaris-kepada-penyedia-sijil-migrate-inline-acme-to-certificate-provider).

**2**:

Lihat [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Lihat [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Menambah pakej APK OpenWrt dan Alpine pada keluaran **1**
* Melanjutkan sokongan kepada macOS 10.13 High Sierra **2**
* Perkhidmatan OCM: Menambah sokongan WebSocket untuk Responses API **3**
* Pembaikan dan penambahbaikan

**1**:

Fail APK Alpine menggunakan `linux` dalam nama fail untuk membezakannya daripada APK OpenWrt yang menggunakan awalan `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binari untuk macOS lama (dengan akhiran `-legacy-macos-10.13`) kini menyokong macOS 10.13 High Sierra dan dibina menggunakan Go 1.25 dengan tampalan daripada [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Lihat [OCM](/configuration/service/ocm).

#### 1.12.24

* Pembaikan dan penambahbaikan

#### 1.14.0-alpha.2

* Menambah pakej APK OpenWrt dan Alpine pada keluaran **1**
* Melanjutkan sokongan kepada macOS 10.13 High Sierra **2**
* Perkhidmatan OCM: Menambah sokongan WebSocket untuk Responses API **3**
* Pembaikan dan penambahbaikan

**1**:

Fail APK Alpine menggunakan `linux` dalam nama fail untuk membezakannya daripada APK OpenWrt yang menggunakan awalan `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binari untuk macOS lama (dengan akhiran `-legacy-macos-10.13`) kini menyokong macOS 10.13 High Sierra dan dibina menggunakan Go 1.25 dengan tampalan daripada [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Lihat [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Menambah item peraturan `source_mac_address` dan `source_hostname` **1**
* Menambah pilihan TUN `include_mac_address` dan `exclude_mac_address` **2**
* Mengemas kini NaiveProxy kepada 145.0.7632.159 **3**
* Pembaikan dan penambahbaikan

**1**:

Item peraturan baharu untuk memadankan peranti LAN mengikut alamat MAC dan nama hos melalui penyelesaian jiran. Disokong pada Linux, macOS atau dalam klien grafik pada Android dan macOS.

Lihat [Peraturan Penghalaan](/configuration/route/rule/#source_mac_address), [Peraturan DNS](/configuration/dns/rule/#source_mac_address) dan [Penyelesaian Jiran](/configuration/shared/neighbor/).

**2**:

Hadkan atau kecualikan peranti daripada penghalaan TUN mengikut alamat MAC. Hanya disokong pada Linux apabila `auto_route` dan `auto_redirect` didayakan.

Lihat [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Ini ialah kemas kini pangkalan kod Chromium yang diselenggarakan oleh Project S dan bukan kemas kini rasmi daripada NaiveProxy.

#### 1.13.2

* Pembaikan dan penambahbaikan

#### 1.13.1

* Pembaikan dan penambahbaikan

#### 1.12.14

* Mengguna pakai pembaikan pada versi terdahulu

#### 1.13.0

Perubahan penting sejak 1.12:

* Menambah outbound NaiveProxy **1**
* Menambah sokongan pra-padanan untuk `auto_redirect` **2**
* Menambah baik `auto_redirect` **3**
* Menambah pilihan sijil Chrome Root Store **4**
* Menambah pilihan baharu untuk penyedia cabaran DNS-01 ACME **5**
* Menambah sokongan status Wi-Fi untuk Linux dan Windows **6**
* Menambah pilihan keutamaan lengkung, penyematan kunci awam melalui SHA256, mTLS dan `query_server_name` ECH pada tetapan TLS **7**
* Menambah sokongan kTLS **8**
* Menambah sokongan proksi gema ICMP (ping) **9**
* Menambah item peraturan `interface_address`, `network_interface_address` dan `default_interface_address` **10**
* Menambah item peraturan penghalaan `preferred_by` **11**
* Menambah baik pelayan DNS `local` **12**
* Menambah pilihan `disable_tcp_keep_alive`, `tcp_keep_alive` dan `tcp_keep_alive_interval` untuk medan dengar dan dail **13**
* Menambah pilihan `bind_address_no_port` untuk medan dail **14**
* Menambah pilihan antara muka sistem, pelayan geganti dan pengiklanan tag untuk titik akhir Tailscale **15**
* Menambah perkhidmatan Claude Code Multiplexer **16**
* Menambah perkhidmatan OpenAI Codex Multiplexer **17**
* Apple/Android: Menstrukturkan semula GUI
* Apple/Android: Menambah sokongan perkongsian konfigurasi melalui [QRS](https://github.com/qifi-dev/qrs)
* Android: Menambah sokongan untuk menghalang pengesanan VPN melalui Xposed
* Menghentikan sokongan untuk go1.23 **18**
* Menghentikan sokongan untuk Android 5.0 **19**
* Mengemas kini uTLS kepada v1.8.2 **20**
* Mengemas kini quic-go kepada v0.59.0
* Mengemas kini gVisor kepada v20250811
* Mengemas kini Tailscale kepada v1.92.4

**1**:

Outbound NaiveProxy kini menyokong QUIC, ECH, UDP melalui TCP dan kawalan kesesakan QUIC yang boleh dikonfigurasikan.

Hanya tersedia pada platform Apple, Android, Windows dan beberapa seni bina Linux. Setiap keluaran Windows menyertakan `libcronet.dll`. Pastikan fail ini berada dalam direktori yang sama dengan `sing-box.exe` atau dalam direktori yang disenaraikan dalam `PATH`.

Lihat [outbound NaiveProxy](/configuration/outbound/naive/).

**2**:

`auto_redirect` kini membolehkan anda memintas sing-box untuk sambungan tertentu berdasarkan peraturan penghalaan.

Tindakan peraturan baharu `bypass` diperkenalkan untuk menyokong ciri ini. Jika tindakan ini sepadan semasa pra-padanan, sambungan akan memintas sing-box dan dibuat secara langsung.

Ciri ini memerlukan Linux dengan `auto_redirect` didayakan.

Lihat [Pra-padanan](/configuration/shared/pre-match/) dan [Tindakan Peraturan](/configuration/route/rule_action/#bypass).

**3**:

`auto_redirect` kini menolak sambungan MPTCP secara lalai untuk membetulkan isu keserasian. Anda boleh menggunakan pilihan baharu `exclude_mptcp` supaya sambungan ini memintas sing-box.

Menambah peraturan sandaran iproute2 yang disemak selepas peraturan lalai sistem (32766: main, 32767: default) untuk memastikan trafik dihalakan ke jadual sing-box apabila tiada laluan ditemui dalam jadual sistem. Indeks peraturan boleh disesuaikan melalui `auto_redirect_iproute2_fallback_rule_index` (lalai: 32768).

Lihat [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Menambah `chrome` sebagai pilihan stor sijil baharu di samping `mozilla`. Kedua-dua stor menapis keluar sijil CA yang berpangkalan di China.

Lihat [Sijil](/configuration/certificate/#store).

**5**:

Lihat [Cabaran DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box kini boleh memantau status Wi-Fi pada Linux dan Windows untuk membolehkan penggunaan peraturan penghalaan berdasarkan `wifi_ssid` dan `wifi_bssid`.

Lihat [Status Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Lihat [TLS](/configuration/shared/tls/).

**8**:

Menambah pilihan `kernel_tx` dan `kernel_rx` untuk inbound TLS. Pilihan ini membolehkan pemprosesan TLS dipindahkan ke kernel melalui `splice(2)` pada Linux 5.1+ dengan TLS 1.3.

Lihat [TLS](/configuration/shared/tls/).

**9**:

sing-box kini boleh memproksikan permintaan gema ICMP (ping). Jenis rangkaian baharu `icmp` tersedia untuk peraturan penghalaan. Pemproksian disokong daripada inbound TUN, WireGuard dan Tailscale ke outbound Direct, WireGuard dan Tailscale. Tindakan `reject` juga boleh menjawab permintaan gema ICMP.

**10**:

Item peraturan baharu untuk padanan berdasarkan alamat IP antara muka tersedia dalam peraturan penghalaan, peraturan DNS dan set peraturan.

**11**:

Memadankan laluan pilihan outbound. Untuk Tailscale, padanan meliputi domain MagicDNS dan IP rakan setara yang dibenarkan. Untuk WireGuard, padanan meliputi IP rakan setara yang dibenarkan.

**12**:

Pelayan DNS `local` kini menggunakan kaedah penyelesaian asli platform, iaitu `getaddrinfo`/libresolv pada platform Apple dan DBus systemd-resolved pada Linux. Pilihan baharu `prefer_go` tersedia untuk menyahdayakan kaedah ini.

Lihat [DNS Setempat](/configuration/dns/server/local/).

**13**:

Tempoh awal lalai untuk mengekalkan sambungan TCP telah diubah daripada 10 minit kepada 5 minit.

Lihat [Medan Dail](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Menambah sokongan pilihan soket Linux `IP_BIND_ADDRESS_NO_PORT` apabila mengikat soket secara eksplisit pada alamat sumber.

Ini membolehkan port sumber yang sama digunakan semula untuk beberapa sambungan dan meningkatkan kebolehskalaan proksi yang mengendalikan banyak sambungan serentak.

Lihat [Medan Dail](/configuration/shared/dial/#bind_address_no_port).

**15**:

Titik akhir Tailscale kini boleh mencipta antara muka TUN sistem untuk mengendalikan trafik secara langsung. Pilihan baharu `relay_server_port` dan `relay_server_static_endpoints` disediakan untuk sambungan geganti masuk dan pilihan baharu `advertise_tags` untuk pengiklanan tag ACL.

Lihat [titik akhir Tailscale](/configuration/endpoint/tailscale/).

**16**:

Perkhidmatan CCM (Claude Code Multiplexer) membolehkan anda mengakses langganan Claude Code setempat dari jauh melalui token tersuai tanpa memerlukan pengesahan OAuth pada klien jauh.

Lihat [CCM](/configuration/service/ccm).

**17**:

Lihat [OCM](/configuration/service/ocm).

**18**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.13.0 memerlukan sekurang-kurangnya Go 1.24 untuk dikompil.

**19**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.13.0 akan menjadi versi terakhir yang menyokong Android 5.0 dan sokongan ini hanya tersedia melalui binaan lama yang berasingan (dengan akhiran `-legacy-android-5`).

Bagi binari kendiri, versi minimum Android telah dinaikkan kepada Android 6.0 kerana Termux memerlukan Android 7.0 atau lebih baharu.

**20**:

Kemas kini ini memulihkan sambungan pelapik TLS yang tiada pada cap jari Chrome 120+.

Dokumentasi juga telah dikemas kini dengan amaran tentang kelemahan cap jari uTLS. Disebabkan kekangan asas seni binanya, uTLS tidak disyorkan untuk memintas penapisan. Gunakan NaiveProxy untuk menghalang pengecaman melalui cap jari TLS.

#### 1.12.23

* Pembaikan dan penambahbaikan

#### 1.13.0-rc.5

* Menambah sokongan `mipsle`, `mips64le`, `riscv64` dan `loong64` untuk outbound NaiveProxy

#### 1.12.22

* Pembaikan dan penambahbaikan

#### 1.13.0-rc.3

* Pembaikan dan penambahbaikan

#### 1.12.21

* Pembaikan dan penambahbaikan

#### 1.13.0-rc.2

* Pembaikan dan penambahbaikan

#### 1.12.20

* Pembaikan dan penambahbaikan

#### 1.13.0-rc.1

* Pembaikan dan penambahbaikan

#### 1.12.19

* Pembaikan dan penambahbaikan

#### 1.13.0-beta.8

* Menambah peraturan penghalaan sandaran untuk `auto_redirect` **1**
* Pembaikan dan penambahbaikan

**1**:

Menambah peraturan sandaran iproute2 yang disemak selepas peraturan lalai sistem (32766: main, 32767: default) untuk memastikan trafik dihalakan ke jadual sing-box apabila tiada laluan ditemui dalam jadual sistem.

Indeks peraturan boleh disesuaikan melalui `auto_redirect_iproute2_fallback_rule_index` (lalai: 32768).

#### 1.12.18

* Menambah peraturan penghalaan sandaran untuk `auto_redirect` **1**
* Pembaikan dan penambahbaikan

**1**:

Menambah peraturan sandaran iproute2 yang disemak selepas peraturan lalai sistem (32766: main, 32767: default) untuk memastikan trafik dihalakan ke jadual sing-box apabila tiada laluan ditemui dalam jadual sistem.

Indeks peraturan boleh disesuaikan melalui `auto_redirect_iproute2_fallback_rule_index` (lalai: 32768).

#### 1.13.0-beta.6

* Mengemas kini uTLS kepada v1.8.2 **1**
* Pembaikan dan penambahbaikan

**1**:

Kemas kini ini memulihkan sambungan pelapik TLS yang tiada pada cap jari Chrome 120+.

Dokumentasi juga telah dikemas kini dengan amaran tentang kelemahan cap jari uTLS. Disebabkan kekangan asas seni binanya, uTLS tidak disyorkan untuk memintas penapisan. Gunakan NaiveProxy untuk menghalang pengecaman melalui cap jari TLS.

#### 1.12.17

* Mengemas kini uTLS kepada v1.8.2 **1**
* Pembaikan dan penambahbaikan

**1**:

Kemas kini ini memulihkan sambungan pelapik TLS yang tiada pada cap jari Chrome 120+.

Dokumentasi juga telah dikemas kini dengan amaran tentang kelemahan cap jari uTLS. Disebabkan kekangan asas seni binanya, uTLS tidak disyorkan untuk memintas penapisan. Gunakan NaiveProxy untuk menghalang pengecaman melalui cap jari TLS.

#### 1.13.0-beta.5

* Pembaikan dan penambahbaikan

#### 1.12.16

* Pembaikan dan penambahbaikan

#### 1.13.0-beta.4

* Apple/Android: Menambah sokongan perkongsian konfigurasi melalui [QRS](https://github.com/qifi-dev/qrs)
* Android: Menambah sokongan untuk menghalang pengesanan VPN melalui Xposed
* Mengemas kini quic-go kepada v0.59.0
* Pembaikan dan penambahbaikan

#### 1.13.0-beta.2

* Menambah pilihan `bind_address_no_port` untuk medan dail **1**
* Pembaikan dan penambahbaikan

**1**:

Menambah sokongan pilihan soket Linux `IP_BIND_ADDRESS_NO_PORT` apabila mengikat soket secara eksplisit pada alamat sumber.

Ini membolehkan port sumber yang sama digunakan semula untuk beberapa sambungan dan meningkatkan kebolehskalaan proksi yang mengendalikan banyak sambungan serentak.

Lihat [Medan Dail](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Menambah sokongan antara muka sistem untuk titik akhir Tailscale **1**
* Pembaikan dan penambahbaikan

**1**:

Titik akhir Tailscale kini boleh mencipta antara muka TUN sistem untuk mengendalikan trafik secara langsung.

Lihat [titik akhir Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.36

* Menurunkan versi quic-go kepada v0.57.1
* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.35

* Menambah sokongan pra-padanan untuk `auto_redirect` **1**
* Pembaikan dan penambahbaikan

**1**:

`auto_redirect` kini membolehkan anda memintas sing-box untuk sambungan tertentu berdasarkan peraturan penghalaan.

Tindakan peraturan baharu `bypass` diperkenalkan untuk menyokong ciri ini. Jika tindakan ini sepadan semasa pra-padanan, sambungan akan memintas sing-box dan dibuat secara langsung.

Ciri ini memerlukan Linux dengan `auto_redirect` didayakan.

Lihat [Pra-padanan](/configuration/shared/pre-match/) dan [Tindakan Peraturan](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Menambah pilihan sijil Chrome Root Store **1**
* Menambah pilihan baharu untuk penyedia cabaran DNS-01 ACME **2**
* Menambah sokongan status Wi-Fi untuk Linux dan Windows **3**
* Mengemas kini naiveproxy kepada 143.0.7499.109
* Mengemas kini quic-go kepada v0.58.0
* Mengemas kini tailscale kepada v1.92.4
* Menghentikan sokongan untuk go1.23 **4**
* Menghentikan sokongan untuk Android 5.0 **5**

**1**:

Menambah `chrome` sebagai pilihan stor sijil baharu di samping `mozilla`. Kedua-dua stor menapis keluar sijil CA yang berpangkalan di China.

Lihat [Sijil](/configuration/certificate/#store).

**2**:

Lihat [Cabaran DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box kini boleh memantau status Wi-Fi pada Linux dan Windows untuk membolehkan penggunaan peraturan penghalaan berdasarkan `wifi_ssid` dan `wifi_bssid`.

Lihat [Status Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.13.0 memerlukan sekurang-kurangnya Go 1.24 untuk dikompil.

**5**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.13.0 akan menjadi versi terakhir yang menyokong Android 5.0 dan sokongan ini hanya tersedia melalui binaan lama yang berasingan (dengan akhiran `-legacy-android-5`).

Bagi binari kendiri, versi minimum Android telah dinaikkan kepada Android 6.0 kerana Termux memerlukan Android 7.0 atau lebih baharu.

#### 1.12.14

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.33

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.32

* Mengalih keluar pilihan `certificate_public_key_sha256` untuk outbound NaiveProxy **1**
* Pembaikan dan penambahbaikan

**1**:

Sijil yang ditandatangani sendiri mengubah tingkah laku trafik dengan ketara sehingga menjejaskan matlamat reka bentuk NaiveProxy untuk menghalang analisis trafik. Atas sebab ini dan kos penyelenggaraan, tiada lagi alasan untuk terus menyokong `certificate_public_key_sha256` yang direka bagi memudahkan penggunaan sijil yang ditandatangani sendiri.

#### 1.13.0-alpha.31

* Menambah sokongan QUIC untuk outbound NaiveProxy **1**
* Menambah pilihan kawalan kesesakan QUIC untuk NaiveProxy **2**
* Pembaikan dan penambahbaikan

**1**:

Outbound NaiveProxy kini menyokong QUIC.

Lihat [outbound NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Inbound dan outbound NaiveProxy kini menyokong algoritma kawalan kesesakan QUIC yang boleh dikonfigurasikan, termasuk BBR dan BBRv2.

Lihat [inbound NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) dan [outbound NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Menambah sokongan ECH untuk outbound NaiveProxy **1**
* Menambah pilihan `tls.ech.query_server_name` **2**
* Membetulkan outbound NaiveProxy pada Windows **3**
* Menambah perkhidmatan OpenAI Codex Multiplexer **4**
* Pembaikan dan penambahbaikan

**1**:

Lihat [outbound NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Lihat [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Setiap keluaran Windows kini menyertakan `libcronet.dll`. Pastikan fail ini berada dalam direktori yang sama dengan `sing-box.exe` atau dalam direktori yang disenaraikan dalam `PATH`.

**4**:

Lihat [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Menambah sokongan UDP melalui TCP untuk outbound NaiveProxy **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [outbound NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Menambah outbound NaiveProxy **1**
* Menambah pilihan `disable_tcp_keep_alive`, `tcp_keep_alive` dan `tcp_keep_alive_interval` untuk medan dail **2**
* Mengubah tempoh awal lalai untuk mengekalkan sambungan TCP daripada 10 minit kepada 5 minit
* Mengemas kini quic-go kepada v0.57.1
* Pembaikan dan penambahbaikan

**1**:

Hanya tersedia pada platform Apple, Android, Windows dan beberapa seni bina Linux.

Lihat [outbound NaiveProxy](/configuration/outbound/naive/).

**2**:

Lihat [Medan Dail](/configuration/shared/dial/#tcp_keep_alive).

* __Malangnya, atas sebab bukan teknikal, kami tidak dapat memperoleh pengesahan notari untuk versi kendiri klien macOS buat masa ini. Oleh sebab sambungan sistem memerlukan tandatangan untuk berfungsi, kami terpaksa menangguhkan keluarannya buat sementara waktu.__

__Kami merancang untuk menyelesaikan isu keluaran App Store dan melancarkan klien desktop kendiri baharu. Sehingga itu, hanya klien di TestFlight yang tersedia (melainkan anda menyertai Apple Developer Program dan mengkompil sendiri daripada kod sumber).__

#### 1.12.13

* Membetulkan inbound naive
* Pembaikan dan penambahbaikan

__Malangnya, atas sebab bukan teknikal, kami tidak dapat memperoleh pengesahan notari untuk versi kendiri klien macOS buat masa ini. Oleh sebab sambungan sistem memerlukan tandatangan untuk berfungsi, kami terpaksa menangguhkan keluarannya buat sementara waktu.__

__Kami merancang untuk menyelesaikan isu keluaran App Store dan melancarkan klien desktop kendiri baharu. Sehingga itu, hanya klien di TestFlight yang tersedia (melainkan anda menyertai Apple Developer Program dan mengkompil sendiri daripada kod sumber).__

#### 1.12.12

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.26

* Mengemas kini quic-go kepada v0.55.0
* Membetulkan kebocoran memori dalam Hysteria2
* Pembaikan dan penambahbaikan

#### 1.12.11

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.24

* Menambah perkhidmatan Claude Code Multiplexer **1**
* Pembaikan dan penambahbaikan

**1**:

Perkhidmatan CCM (Claude Code Multiplexer) membolehkan anda mengakses langganan Claude Code setempat dari jauh melalui token tersuai tanpa memerlukan pengesahan OAuth pada klien jauh.

Lihat [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Membetulkan keserasian dengan MPTCP **1**
* Pembaikan dan penambahbaikan

**1**:

`auto_redirect` kini menolak sambungan MPTCP secara lalai untuk membetulkan isu keserasian. Anda boleh menggunakan pilihan baharu `exclude_mptcp` supaya sambungan ini memintas sing-box.

Lihat [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Mengemas kini uTLS kepada v1.8.1 **1**
* Pembaikan dan penambahbaikan

**1**:

Kemas kini ini membetulkan isu kritikal yang boleh menyebabkan cap jari Chrome tiruan dikesan. Lihat <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Mengemas kini uTLS kepada v1.8.1 **1**
* Pembaikan dan penambahbaikan

**1**:

Kemas kini ini membetulkan isu kritikal yang boleh menyebabkan cap jari Chrome tiruan dikesan. Lihat <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Memulihkan sokongan mTLS yang tiada dalam pilihan klien **1**
* Pembaikan dan penambahbaikan

Lihat [TLS](/configuration/shared/tls/).

#### 1.12.9

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.16

* Menambah pilihan keutamaan lengkung, penyematan kunci awam melalui SHA256 dan mTLS pada tetapan TLS **1**
* Pembaikan dan penambahbaikan

Lihat [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Mengemas kini quic-go kepada v0.54.0
* Mengemas kini gVisor kepada v20250811
* Mengemas kini Tailscale kepada v1.86.5
* Pembaikan dan penambahbaikan

#### 1.12.8

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.11

* Pembaikan dan penambahbaikan

#### 1.12.5

* Pembaikan dan penambahbaikan

#### 1.13.0-alpha.10

* Menambah baik sokongan kTLS **1**
* Pembaikan dan penambahbaikan

**1**:

kTLS kini serasi dengan pelaksanaan TLS tersuai selain uTLS.

#### 1.12.4

* Pembaikan dan penambahbaikan

#### 1.12.3

* Pembaikan dan penambahbaikan

#### 1.12.2

* Pembaikan dan penambahbaikan

#### 1.12.1

* Pembaikan dan penambahbaikan

#### 1.12.0

* Menstrukturkan semula pelayan DNS **1**
* Menambah pilihan penyelesai domain**2**
* Menambah sokongan pemecahan TLS dan rekod TLS pada pilihan penghalaan dan pilihan TLS outbound **3**
* Menambah pilihan sijil **4**
* Menambah titik akhir dan pelayan DNS Tailscale **5**
* Menghentikan sokongan untuk go1.22 **6**
* Menambah protokol AnyTLS **7**
* Beralih kepada pelaksanaan ECH dalam pustaka standard **8**
* Menambah pengesan protokol NTP **9**
* Menambah sokongan aksara bebas dalam SNI untuk inbound ShadowTLS **10**
* Menambah baik `auto_redirect` **11**
* Menambah pilihan kawalan untuk pendengar **12**
* Menambah perkhidmatan DERP **13**
* Menambah perkhidmatan dan pelayan DNS Resolved **14**
* Menambah perkhidmatan API SSM **15**
* Menambah sokongan alamat gelung balik untuk TUN **16**
* Meningkatkan prestasi TUN pada platform Apple **17**
* Mengemas kini quic-go kepada v0.52.0
* Mengemas kini gVisor kepada 20250319.0
* Mengemas kini status klien grafik di gedung aplikasi **18**

**1**:

Pelayan DNS telah distrukturkan semula untuk meningkatkan prestasi dan kebolehskalaan.

Lihat [Pelayan DNS](/configuration/dns/server/).

Untuk migrasi, lihat [Beralih kepada format pelayan DNS baharu](/migration/#pindah-ke-format-pelayan-dns-baharu-migrate-to-new-dns-server-formats).

Sokongan untuk format lama akan dialih keluar dalam sing-box 1.14.0.

**2**:

Peraturan DNS `outbound` lama telah ditamatkan dan boleh digantikan dengan pilihan baharu `domain_resolver`.

Lihat [Medan Dail](/configuration/shared/dial/#domain_resolver) dan [Penghalaan](/configuration/route/#default_domain_resolver).

Untuk migrasi, lihat [Pindahkan item peraturan DNS outbound kepada penyelesai domain](/migration/#pindahkan-item-peraturan-dns-outbound-kepada-penyelesai-nama-domain-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#tls_fragment) dan [TLS](/configuration/shared/tls/).

**4**:

Pilihan sijil baharu membolehkan anda mengurus senarai lalai sijil CA X509 yang dipercayai.

Bagi senarai sijil sistem, masalah Go tidak membaca sijil dipercayai Android dengan betul telah dibetulkan.

Anda juga boleh menggunakan Mozilla Included List sebagai ganti atau menambah sendiri sijil yang dipercayai.

Lihat [Sijil](/configuration/certificate/).

**5**:

Lihat [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.12.0 memerlukan sekurang-kurangnya Go 1.23 untuk dikompil.

Untuk pengguna Windows 7, binari lama terus dikompil menggunakan Go 1.23 dan tampalan daripada [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Protokol AnyTLS baharu dikatakan dapat mengurangkan ciri trafik yang boleh mengenal pasti proksi TLS dan disertakan dengan kaedah pemultipleksan baharu.

Lihat [Inbound AnyTLS](/configuration/inbound/anytls/) dan [Outbound AnyTLS](/configuration/outbound/anytls/).

**8**:

Lihat [TLS](/configuration/shared/tls).

Tag binaan `with_ech` tidak lagi diperlukan dan telah dialih keluar.

**9**:

Lihat [Hidu Protokol](/configuration/route/sniff/).

**10**:

Lihat [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` kini membetulkan isu keserasian antara TUN dengan rangkaian jambatan Docker. Lihat [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Anda kini boleh menetapkan `bind_interface`, `routing_mark` dan `reuse_addr` dalam Medan Dengar.

Lihat [Medan Dengar](/configuration/shared/listen/).

**13**:

Perkhidmatan DERP ialah pelayan DERP Tailscale yang serupa dengan [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Lihat [Perkhidmatan DERP](/configuration/service/derp/).

**14**:

Perkhidmatan Resolved meniru perkhidmatan DBus systemd-resolved untuk menerima tetapan DNS daripada program lain (seperti NetworkManager) dan menyediakan penyelesaian DNS.

Lihat [Perkhidmatan Resolved](/configuration/service/resolved/) dan [Pelayan DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Perkhidmatan API SSM ialah pelayan API RESTful untuk mengurus pelayan Shadowsocks.

Lihat [Perkhidmatan API SSM](/configuration/service/ssm-api/).

**16**:

TUN kini melaksanakan StosVPN daripada SideStore.

Lihat [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Kami telah meningkatkan prestasi inbound TUN dengan ketara pada platform Apple, terutamanya dalam tindanan gVisor.

Data berikut diperoleh melalui ujian menggunakan [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) pada MacBook Pro M4.

| Versi | Tindanan | MTU | Muat naik | Muat turun |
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

Kami masih menghadapi masalah mengemas kini aplikasi sing-box di App Store dan Play Store. Kami menganggap aplikasi ini tidak dapat dipulihkan sehingga kami menulisnya semula dan menyerahkannya semula untuk semakan. Oleh itu, selepas keluaran ini, kami hanya akan mengulangi notis ini jika terdapat maklumat baharu.

### 1.11.15

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.32

* Meningkatkan prestasi TUN pada platform Apple **1**
* Pembaikan dan penambahbaikan

**1**:

Kami telah meningkatkan prestasi inbound TUN dengan ketara pada platform Apple, terutamanya dalam tindanan gVisor.

### 1.11.14

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.24

* Membolehkan `tls_fragment` dan `tls_record_fragment` didayakan serentak **1**
* Turut menambah pilihan pemecahan untuk konfigurasi klien TLS **2**
* Pembaikan dan penambahbaikan

**1**:

Untuk penyahpepijatan sahaja. Kami mengesyorkan agar pilihan ini dinyahdayakan jika pemecahan rekod berfungsi.

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#tls_fragment).

**2**:

Lihat [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Menambah sokongan alamat gelung balik untuk TUN **1**
* Menambah sokongan cache untuk ssm-api **2**
* Pembaikan dan penambahbaikan

**1**:

TUN kini melaksanakan StosVPN daripada SideStore.

Lihat [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Lihat [Perkhidmatan API SSM](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Memulihkan pilihan `home` yang tiada untuk perkhidmatan DERP **1**
* Pembaikan dan penambahbaikan

**1**:

Anda kini boleh memilih kandungan yang dipaparkan pada halaman utama DERP, seperti dengan bendera `-home` derper.

Lihat [DERP](/configuration/service/derp/#home).

### 1.11.13

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.17

* Mengemas kini quic-go kepada v0.52.0
* Pembaikan dan penambahbaikan

#### 1.12.0-beta.15

* Menambah perkhidmatan DERP **1**
* Menambah perkhidmatan dan pelayan DNS Resolved **2**
* Menambah perkhidmatan API SSM **3**
* Pembaikan dan penambahbaikan

**1**:

Perkhidmatan DERP ialah pelayan DERP Tailscale yang serupa dengan [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Lihat [Perkhidmatan DERP](/configuration/service/derp/).

**2**:

Perkhidmatan Resolved meniru perkhidmatan DBus systemd-resolved untuk menerima tetapan DNS daripada program lain (seperti NetworkManager) dan menyediakan penyelesaian DNS.

Lihat [Perkhidmatan Resolved](/configuration/service/resolved/) dan [Pelayan DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Perkhidmatan API SSM ialah pelayan API RESTful untuk mengurus pelayan Shadowsocks.

Lihat [Perkhidmatan API SSM](/configuration/service/ssm-api/).

### 1.11.11

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.13

* Menambah pilihan penghalaan untuk pemecahan rekod TLS **1**
* Menambah pilihan `accept_routes` yang tiada untuk Tailscale **2**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Lihat [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Menambah pilihan kawalan untuk pendengar **1**
* Pembaikan dan penambahbaikan

**1**:

Anda kini boleh menetapkan `bind_interface`, `routing_mark` dan `reuse_addr` dalam Medan Dengar.

Lihat [Medan Dengar](/configuration/shared/listen/).

### 1.11.10

* Membatalkan penamatan outbound `block` **1**
* Pembaikan dan penambahbaikan

**1**:

Oleh sebab kami belum mempunyai pengganti untuk penggunaan outbound `block` dalam pemilih, kami memutuskan untuk membatalkan penamatan outbound `block` buat sementara waktu sehingga pengganti tersedia.

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.9

* Mengemas kini quic-go kepada v0.51.0
* Pembaikan dan penambahbaikan

### 1.11.9

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.5

* Pembaikan dan penambahbaikan

### 1.11.8

* Menambah baik `auto_redirect` **1**
* Pembaikan dan penambahbaikan

**1**:

`auto_redirect` kini membetulkan isu keserasian antara TUN dengan rangkaian jambatan Docker. Lihat [TUN](/configuration/inbound/tun/#auto_redirect).

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.3

* Pembaikan dan penambahbaikan

### 1.11.7

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-beta.1

* Pembaikan dan penambahbaikan

**1**:

`auto_redirect` kini membetulkan isu keserasian antara TUN dengan rangkaian jambatan Docker. Lihat [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-alpha.19

* Mengemas kini gVisor kepada 20250319.0
* Pembaikan dan penambahbaikan

#### 1.12.0-alpha.18

* Menambah sokongan aksara bebas dalam SNI untuk inbound ShadowTLS **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Menambah pengesan protokol NTP **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Hidu Protokol](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Mengemas kini tingkah laku `domain_resolver` **1**
* Pembaikan dan penambahbaikan

**1**:

`route.default_domain_resolver` atau `outbound.domain_resolver` kini tidak wajib apabila hanya satu pelayan DNS dikonfigurasikan.

Lihat [Medan Dail](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Pembaikan dan penambahbaikan

_Buat sementara waktu, kami tidak dapat mengemas kini aplikasi sing-box di App Store kerana penyemak tersilap menyimpulkan bahawa kami melanggar peraturan (pengguna TestFlight tidak terjejas)._

#### 1.12.0-alpha.13

* Memindahkan pelayan DNS `predefined` kepada tindakan peraturan DNS **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Tindakan Peraturan DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Pembaikan dan penambahbaikan

#### 1.12.0-alpha.11

* Pembaikan dan penambahbaikan

#### 1.12.0-alpha.10

* Menambah protokol AnyTLS **1**
* Menambah baik tindakan penghalaan `resolve` **2**
* Beralih kepada pelaksanaan ECH dalam pustaka standard **3**
* Pembaikan dan penambahbaikan

**1**:

Protokol AnyTLS baharu dikatakan dapat mengurangkan ciri trafik yang boleh mengenal pasti proksi TLS dan disertakan dengan kaedah pemultipleksan baharu.

Lihat [Inbound AnyTLS](/configuration/inbound/anytls/) dan [Outbound AnyTLS](/configuration/outbound/anytls/).

**2**:

Tindakan penghalaan `resolve` kini menerima `disable_cache` dan pilihan lain seperti dalam tindakan penghalaan DNS. Lihat [Tindakan Peraturan](/configuration/route/rule_action).

**3**:

Lihat [TLS](/configuration/shared/tls).

Tag binaan `with_ech` tidak lagi diperlukan dan telah dialih keluar.

#### 1.12.0-alpha.7

* Menambah pelayan DNS Tailscale **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Menambah titik akhir Tailscale **1**
* Menghentikan sokongan untuk go1.22 **2**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.12.0 memerlukan sekurang-kurangnya Go 1.23 untuk dikompil.

Untuk pengguna Windows 7, binari lama terus dikompil menggunakan Go 1.23 dan tampalan daripada [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Pembaikan dan penambahbaikan

_Versi ini menggantikan 1.11.2 kerana pepijat dalam proses penyepaduan berterusan telah menyebabkan binari yang salah diterbitkan._

#### 1.12.0-alpha.5

* Pembaikan dan penambahbaikan

### 1.11.1

* Pembaikan dan penambahbaikan

#### 1.12.0-alpha.2

* Mengemas kini quic-go kepada v0.49.0
* Pembaikan dan penambahbaikan

#### 1.12.0-alpha.1

* Menstrukturkan semula pelayan DNS **1**
* Menambah pilihan penyelesai domain**2**
* Menambah pilihan penghalaan untuk pemecahan TLS **3**
* Menambah pilihan sijil **4**

**1**:

Pelayan DNS telah distrukturkan semula untuk meningkatkan prestasi dan kebolehskalaan.

Lihat [Pelayan DNS](/configuration/dns/server/).

Untuk migrasi, lihat [Beralih kepada format pelayan DNS baharu](/migration/#pindah-ke-format-pelayan-dns-baharu-migrate-to-new-dns-server-formats).

Sokongan untuk format lama akan dialih keluar dalam sing-box 1.14.0.

**2**:

Peraturan DNS `outbound` lama telah ditamatkan dan boleh digantikan dengan pilihan baharu `domain_resolver`.

Lihat [Medan Dail](/configuration/shared/dial/#domain_resolver) dan [Penghalaan](/configuration/route/#default_domain_resolver).

Untuk migrasi, lihat [Pindahkan item peraturan DNS outbound kepada penyelesai domain](/migration/#pindahkan-item-peraturan-dns-outbound-kepada-penyelesai-nama-domain-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Pilihan penghalaan pemecahan TLS yang baharu membolehkan anda memecahkan jabat tangan TLS untuk memintas tembok api.

Ciri ini bertujuan untuk memintas tembok api ringkas yang berasaskan **padanan paket teks biasa** dan tidak sepatutnya digunakan untuk memintas sistem penapisan sebenar.

Oleh sebab ciri ini tidak direka untuk prestasi tinggi, gunakan hanya untuk nama pelayan yang diketahui disekat dan elakkan penggunaannya pada semua sambungan.

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#tls_fragment).

**4**:

Pilihan sijil baharu membolehkan anda mengurus senarai lalai sijil CA X509 yang dipercayai.

Bagi senarai sijil sistem, masalah Go tidak membaca sijil dipercayai Android dengan betul telah dibetulkan.

Anda juga boleh menggunakan Mozilla Included List sebagai ganti atau menambah sendiri sijil yang dipercayai.

Lihat [Sijil](/configuration/certificate/).

### 1.11.0

Perubahan penting sejak 1.10:

* Memperkenalkan tindakan peraturan **1**
* Meningkatkan keserasian TUN **3**
* Menggabungkan pilihan penghalaan ke dalam tindakan penghalaan **4**
* Menambah item peraturan `network_type`, `network_is_expensive` dan `network_is_constrainted` **5**
* Menambah sokongan pendailan melalui berbilang rangkaian **6**
* Menambah pilihan DNS `cache_capacity` **7**
* Menambah pilihan penghalaan `override_address` dan `override_port` **8**
* Menaik taraf outbound WireGuard kepada titik akhir **9**
* Menambah sokongan GSO UDP untuk WireGuard
* Menjadikan GSO boleh suai **10**
* Menambah pilihan penghalaan untuk tamat masa UDP **11**
* Menambah pilihan penyamaran untuk Hysteria2 **12**
* Menambah arahan `rule-set merge`
* Menambah sokongan lompatan port untuk Hysteria2 **13**
* Mengemas kini tingkah laku `ignore_client_bandwidth` Hysteria2 **14**

**1**:

Tindakan peraturan baharu menggantikan medan inbound lama dan medan outbound khas serta boleh digunakan untuk pra-padanan **2**.

Lihat [Peraturan](/configuration/route/rule/), [Tindakan Peraturan](/configuration/route/rule_action/), [Peraturan DNS](/configuration/dns/rule/) dan [Tindakan Peraturan DNS](/configuration/dns/rule_action/).

Untuk migrasi, lihat [Pindahkan outbound khas lama kepada tindakan peraturan](/migration/#pindahkan-sambungan-keluar-khas-lama-kepada-tindakan-peraturan-migrate-legacy-special-outbounds-to-rule-actions), [Pindahkan medan inbound lama kepada tindakan peraturan](/migration/#pindahkan-medan-sambungan-masuk-lama-kepada-tindakan-peraturan-migrate-legacy-inbound-fields-to-rule-actions) dan [Pindahkan pilihan penghalaan DNS lama kepada tindakan peraturan](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Serupa dengan pra-padanan Surge.

Secara khususnya, tindakan peraturan baharu membolehkan anda menolak sambungan sebelum ia diwujudkan dengan menghantar TCP RST (untuk sambungan TCP) atau mesej ICMP port tidak dapat dicapai (untuk paket UDP) bagi meningkatkan keserasian TUN.

Lihat [Tindakan Peraturan](/configuration/route/rule_action/).

**3**:

Apabila tindanan TUN `gvisor` didayakan, walaupun permintaan melepasi peringkat penghalaan, sambungan masuk masih tidak perlu diwujudkan jika sambungan keluar gagal diwujudkan. Sebaliknya, TCP RST dihantar sebagai balasan.

**4**:

Pilihan penghalaan dalam tindakan penghalaan DNS tidak lagi dianggap sebagai ciri yang ditamatkan. Lihat [Tindakan Peraturan DNS](/configuration/dns/rule_action/).

Selain itu, `udp_disable_domain_unmapping` dan `udp_connect` kini boleh dikonfigurasikan dalam tindakan penghalaan. Lihat [Tindakan Peraturan](/configuration/route/rule_action/).

**5**:

Dalam klien grafik, item peraturan penghalaan baharu membolehkan anda membuat padanan berdasarkan jenis rangkaian (Wi-Fi, selular dan sebagainya), sama ada rangkaian berkos tinggi dan sama ada Mod Data Rendah didayakan.

Lihat [Peraturan Penghalaan](/configuration/route/rule/), [Peraturan Penghalaan DNS](/configuration/dns/rule/) dan [Peraturan Tanpa Kepala](/configuration/rule-set/headless-rule/).

**6**:

Serupa dengan strategi Surge.

Pilihan baharu membolehkan anda menyambung melalui berbilang antara muka rangkaian, mengutamakan atau menggunakan satu jenis antara muka sahaja dan menetapkan tempoh tamat masa sebelum beralih kepada antara muka lain.

Lihat [Medan Dail](/configuration/shared/dial/#network_strategy), [Tindakan Peraturan](/configuration/route/rule_action/#network_strategy) dan [Penghalaan](/configuration/route/#default_network_strategy).

**7**:

Lihat [DNS](/configuration/dns/#cache_capacity).

**8**:

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#override_address) dan [Pindahkan medan penggantian destinasi kepada pilihan penghalaan](/migration/#pindahkan-medan-penggantian-destinasi-kepada-pilihan-penghalaan-migrate-destination-override-fields-to-route-options).

**9**:

Titik akhir WireGuard baharu menggabungkan fungsi inbound dan outbound. Outbound lama akan dialih keluar dalam sing-box 1.13.0.

Lihat [Titik Akhir](/configuration/endpoint/), [Titik Akhir WireGuard](/configuration/endpoint/wireguard/) dan [Pindahkan medan outbound WireGuard kepada pilihan penghalaan](/migration/#pindahkan-sambungan-keluar-wireguard-kepada-titik-akhir-migrate-wireguard-outbound-to-endpoint).

**10**:

Untuk outbound dan titik akhir WireGuard, GSO akan didayakan secara automatik apabila tersedia. Lihat [Outbound WireGuard](/configuration/outbound/wireguard/#gso).

Untuk TUN, GSO telah dialih keluar. Lihat [Ciri yang Ditamatkan](/deprecated/#pilihan-gso-dalam-tun).

**11**:

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#udp_timeout).

**12**:

Lihat [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Lihat [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Apabila `up_mbps` dan `down_mbps` ditetapkan, `ignore_client_bandwidth` sebaliknya menghalang klien daripada menggunakan kawalan kesesakan BBR.

### 1.10.7

* Pembaikan dan penambahbaikan

#### 1.11.0-beta.20

* Mengemas kini tingkah laku `ignore_client_bandwidth` Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

Apabila `up_mbps` dan `down_mbps` ditetapkan, `ignore_client_bandwidth` sebaliknya menghalang klien daripada menggunakan kawalan kesesakan BBR.

Lihat [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Menambah sokongan lompatan port untuk Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Membolehkan set alamat laluan (termasuk set pengecualian) ditambahkan pada laluan **1**
* Pembaikan dan penambahbaikan

**1**:

Apabila `auto_redirect` tidak didayakan, `route[_exclude]_address_set` ditambahkan terus pada laluan TUN (bersamaan dengan `route[_exclude]_address`).

Harap maklum bahawa ciri ini **tidak berfungsi pada klien grafik Android** kerana VpnService Android tidak dapat mengendalikan terlalu banyak laluan (DeadSystemException). Ciri ini berfungsi dengan baik pada semua klien baris perintah dan platform Apple.

Lihat [route_address_set](/configuration/inbound/tun/#route_address_set) dan [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Menambah arahan `rule-set merge`
* Pembaikan dan penambahbaikan

#### 1.11.0-beta.3

* Menambah pilihan penyamaran untuk Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Mengemas kini quic-go kepada v0.48.2
* Pembaikan dan penambahbaikan

#### 1.11.0-alpha.22

* Menambah pilihan penghalaan untuk tamat masa UDP **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Menambah sokongan GSO UDP untuk WireGuard
* Menjadikan GSO boleh suai **1**

**1**:

Untuk outbound dan titik akhir WireGuard, GSO akan didayakan secara automatik apabila tersedia. Lihat [Outbound WireGuard](/configuration/outbound/wireguard/#gso).

Untuk TUN, GSO telah dialih keluar. Lihat [Ciri yang Ditamatkan](/deprecated/#pilihan-gso-dalam-tun).

#### 1.11.0-alpha.19

* Menaik taraf outbound WireGuard kepada titik akhir **1**
* Pembaikan dan penambahbaikan

**1**:

Titik akhir WireGuard baharu menggabungkan fungsi inbound dan outbound. Outbound lama akan dialih keluar dalam sing-box 1.13.0.

Lihat [Titik Akhir](/configuration/endpoint/), [Titik Akhir WireGuard](/configuration/endpoint/wireguard/) dan [Pindahkan medan outbound WireGuard kepada pilihan penghalaan](/migration/#pindahkan-sambungan-keluar-wireguard-kepada-titik-akhir-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Menambah amaran penamatan
* Membetulkan pemproksian sambungan WebSocket dalam inbound HTTP/mixed
* Pembaikan dan penambahbaikan

#### 1.11.0-alpha.18

* Pembaikan dan penambahbaikan

#### 1.11.0-alpha.16

* Menambah pilihan DNS `cache_capacity` **1**
* Menambah pilihan penghalaan `override_address` dan `override_port` **2**
* Pembaikan dan penambahbaikan

**1**:

Lihat [DNS](/configuration/dns/#cache_capacity).

**2**:

Lihat [Tindakan Peraturan](/configuration/route/rule_action/#override_address) dan [Pindahkan medan penggantian destinasi kepada pilihan penghalaan](/migration/#pindahkan-medan-penggantian-destinasi-kepada-pilihan-penghalaan-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Menambah baik pendailan melalui berbilang rangkaian **1**
* Pembaikan dan penambahbaikan

**1**:

Pilihan baharu membolehkan anda mengkonfigurasi strategi rangkaian dengan fleksibel.

Lihat [Medan Dail](/configuration/shared/dial/#network_strategy), [Tindakan Peraturan](/configuration/route/rule_action/#network_strategy) dan [Penghalaan](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Menambah sokongan pendailan melalui berbilang rangkaian **1**
* Pembaikan dan penambahbaikan

**1**:

Serupa dengan strategi Surge.

Pilihan baharu membolehkan anda menyambung melalui berbilang antara muka rangkaian, mengutamakan atau menggunakan satu jenis antara muka sahaja dan menetapkan tempoh tamat masa sebelum beralih kepada antara muka lain.

Lihat [Medan Dail](/configuration/shared/dial/#network_strategy), [Tindakan Peraturan](/configuration/route/rule_action/#network_strategy) dan [Penghalaan](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Pembaikan dan penambahbaikan

#### 1.11.0-alpha.12

* Menggabungkan pilihan penghalaan ke dalam tindakan penghalaan **1**
* Menambah item peraturan `network_type`, `network_is_expensive` dan `network_is_constrainted` **2**
* Pembaikan dan penambahbaikan

**1**:

Pilihan penghalaan dalam tindakan penghalaan DNS tidak lagi dianggap sebagai ciri yang ditamatkan. Lihat [Tindakan Peraturan DNS](/configuration/dns/rule_action/).

Selain itu, `udp_disable_domain_unmapping` dan `udp_connect` kini boleh dikonfigurasikan dalam tindakan penghalaan. Lihat [Tindakan Peraturan](/configuration/route/rule_action/).

**2**:

Dalam klien grafik, item peraturan penghalaan baharu membolehkan anda membuat padanan berdasarkan jenis rangkaian (Wi-Fi, selular dan sebagainya), sama ada rangkaian berkos tinggi dan sama ada Mod Data Rendah didayakan.

Lihat [Peraturan Penghalaan](/configuration/route/rule/), [Peraturan Penghalaan DNS](/configuration/dns/rule/) dan [Peraturan Tanpa Kepala](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Meningkatkan keserasian TUN **1**
* Pembaikan dan penambahbaikan

**1**:

Apabila tindanan TUN `gvisor` didayakan, walaupun permintaan melepasi peringkat penghalaan, sambungan masuk masih tidak perlu diwujudkan jika sambungan keluar gagal diwujudkan. Sebaliknya, TCP RST dihantar sebagai balasan.

#### 1.11.0-alpha.7

* Memperkenalkan tindakan peraturan **1**

**1**:

Tindakan peraturan baharu menggantikan medan inbound lama dan medan outbound khas serta boleh digunakan untuk pra-padanan **2**.

Lihat [Peraturan](/configuration/route/rule/), [Tindakan Peraturan](/configuration/route/rule_action/), [Peraturan DNS](/configuration/dns/rule/) dan [Tindakan Peraturan DNS](/configuration/dns/rule_action/).

Untuk migrasi, lihat [Pindahkan outbound khas lama kepada tindakan peraturan](/migration/#pindahkan-sambungan-keluar-khas-lama-kepada-tindakan-peraturan-migrate-legacy-special-outbounds-to-rule-actions), [Pindahkan medan inbound lama kepada tindakan peraturan](/migration/#pindahkan-medan-sambungan-masuk-lama-kepada-tindakan-peraturan-migrate-legacy-inbound-fields-to-rule-actions) dan [Pindahkan pilihan penghalaan DNS lama kepada tindakan peraturan](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Serupa dengan pra-padanan Surge.

Secara khususnya, tindakan peraturan baharu membolehkan anda menolak sambungan sebelum ia diwujudkan dengan menghantar TCP RST (untuk sambungan TCP) atau mesej ICMP port tidak dapat dicapai (untuk paket UDP) bagi meningkatkan keserasian TUN.

Lihat [Tindakan Peraturan](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Mengemas kini quic-go kepada v0.48.1
* Menetapkan get laluan TUN dengan betul
* Pembaikan dan penambahbaikan

#### 1.11.0-alpha.2

* Menambah amaran apabila ciri yang telah ditamatkan digunakan
* Pembaikan dan penambahbaikan

#### 1.11.0-alpha.1

* Mengemas kini quic-go kepada v0.48.0
* Pembaikan dan penambahbaikan

### 1.10.1

* Pembaikan dan penambahbaikan

### 1.10.0

Perubahan penting sejak 1.9:

* Memperkenalkan pengalihan automatik **1**
* Menambah sokongan AdGuard DNS Filter **2**
* Menggabungkan medan alamat TUN **3**
* Menambah pilihan tersuai untuk `auto-route` dan `auto-redirect` **4**
* Menghentikan sokongan untuk go1.18 dan go1.19 **5**
* Membenarkan koma di hujung senarai atau objek dalam konfigurasi JSON
* Menambah baik pengesan protokol **6**
* Menambah jenis set peraturan baharu `inline` **7**
* Menambah pilihan kawalan akses untuk API Clash **8**
* Menambah item peraturan penapis alamat DNS `rule_set_ip_cidr_accept_empty` **9**
* Menambah sokongan pemuatan semula automatik untuk set peraturan setempat
* Mengemas kini cara penggunaan fsnotify **10**
* Menambah sokongan alamat IP untuk arahan `rule-set match`
* Menambah arahan `rule-set decompile`
* Menambah item peraturan `process_path_regex`
* Mengemas kini uTLS kepada v1.6.7 **11**
* Mengoptimumkan penggunaan memori set peraturan **12**

**1**:

Ciri pengalihan automatik baharu membolehkan TUN mengkonfigurasi pengalihan sambungan secara automatik untuk meningkatkan prestasi proksi.

Apabila pengalihan automatik didayakan, pilihan set alamat laluan baharu membolehkan anda mengkonfigurasi peraturan CIDR IP destinasi daripada set peraturan tertentu pada tembok api secara automatik.

Trafik ke destinasi yang ditentukan atau tidak ditentukan akan memintas laluan sing-box untuk meningkatkan prestasi (contohnya, mengekalkan pemprosesan trafik langsung oleh perkakasan penghala).

Lihat [TUN](/configuration/inbound/tun).

**2**:

Ciri baharu ini membolehkan anda menggunakan senarai AdGuard DNS Filter dalam sing-box tanpa AdGuard Home.

Lihat [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Lihat [Migrasi](/migration/#medan-alamat-tun-digabungkan-tun-address-fields-are-merged).

**4**:

Lihat [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) dan [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.10.0 memerlukan sekurang-kurangnya Go 1.20 untuk dikompil.

**6**:

Pengesan protokol BitTorrent, DTLS, RDP dan SSH telah ditambah.

Pengesan QUIC kini boleh mengekstrak nama pelayan dengan betul daripada permintaan Chromium dan mengenal pasti klien QUIC yang lazim digunakan, termasuk Chromium, Safari, Firefox dan quic-go (termasuk uquic yang menyamar sebagai Chrome).

**7**:

Jenis [set peraturan](/configuration/rule-set/) baharu, inline (yang juga menjadi jenis lalai), membolehkan anda menulis peraturan tanpa kepala secara langsung tanpa mencipta fail set peraturan.

**8**:

Dengan pilihan kawalan akses baharu, anda boleh membenarkan papan pemuka Clash mengakses API Clash pada rangkaian setempat anda. Anda juga boleh mengehadkan akses API secara manual kepada laman web tertentu sahaja.

Lihat [API Clash](/configuration/experimental/clash-api/).

**9**:

Lihat [Peraturan DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box kini menggunakan fsnotify dengan betul dan tidak akan menghentikan pemantauan jika fail sasaran dipadamkan atau dicipta semula melalui penamaan semula (contohnya `mv`).

Perubahan ini mempengaruhi semua pilihan laluan fail yang menyokong pemuatan semula, termasuk `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` dan `rule_set.path`.

**11**:

Beberapa cap jari Chrome lama telah dialih keluar dan akan menggunakan chrome sebagai sandaran. Lihat [utls](/configuration/shared/tls#utls).

**12**:

Lihat [Format Sumber](/configuration/rule-set/source-format/#version).

### 1.9.7

* Pembaikan dan penambahbaikan

#### 1.10.0-beta.11

* Mengemas kini uTLS kepada v1.6.7 **1**

**1**:

Beberapa cap jari Chrome lama telah dialih keluar dan akan menggunakan chrome sebagai sandaran. Lihat [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Menambah item peraturan `process_path_regex`
* Pembaikan dan penambahbaikan

_Versi kendiri sing-box untuk macOS (>=1.9.5/<1.10.0-beta.11) kini gagal dimulakan tanpa sebarang mesej ralat. Anda perlu memberikan kebenaran **Akses Cakera Penuh** kepada sambungan sistem secara manual untuk memulakannya. Ini mungkin disebabkan oleh perubahan dasar keselamatan Apple. Kami akan memaklumkan perkara ini kepada pengguna dalam versi akan datang._

### 1.9.6

* Pembaikan dan penambahbaikan

### 1.9.5

* Mengemas kini quic-go kepada v0.47.0
* Membetulkan masalah pendail langsung yang tidak menyelesaikan nama domain
* Membetulkan masalah ralat tidak dikembalikan apabila cache DNS yang diperoleh kosong
* Membetulkan binaan dengan go1.23
* Membetulkan pengesan protokol aliran
* Membetulkan pengalihan yang salah dalam clash-api
* Membetulkan kebocoran saluran peristiwa WireGuard
* Membetulkan masalah sambungan dalam cache yang mengabaikan had masa bacaan
* Membetulkan masalah antara muka yang terputus dipilih sebagai lalai pada Windows
* Mengemas kini pengecam berkas untuk klien platform Apple **1**

**1**:

Lihat [Migrasi](/migration/#kemas-kini-bundle-identifier-dalam-klien-platform-apple-bundle-identifier-updates-in-apple-platform-clients).

Kami masih berusaha untuk mengembalikan semua aplikasi sing-box ke App Store dan menjangkakan proses ini selesai dalam masa seminggu (SFI sudah tersedia di App Store dan aplikasi lain di TestFlight).

#### 1.10.0-beta.8

* Pembaikan dan penambahbaikan

_Dengan bantuan seorang pengguna Internet, kami sedang berusaha untuk mengembalikan aplikasi sing-box ke App Store dan menjangkakan proses ini selesai dalam masa sebulan (aplikasi sudah tersedia di TestFlight)._

#### 1.10.0-beta.7

* Mengemas kini quic-go kepada v0.47.0
* Pembaikan dan penambahbaikan

#### 1.10.0-beta.6

* Menambah pengesan RDP
* Pembaikan dan penambahbaikan

#### 1.10.0-beta.5

* Menambah sokongan PNA untuk [API Clash](/configuration/experimental/clash-api/)
* Pembaikan dan penambahbaikan

#### 1.10.0-beta.3

* Menambah pengesan SSH
* Pembaikan dan penambahbaikan

#### 1.10.0-beta.2

* Membina dengan go1.23
* Pembaikan dan penambahbaikan

### 1.9.4

* Mengemas kini quic-go kepada v0.46.0
* Mengemas kini kawalan kesesakan BBR Hysteria2
* Menapis ipv4hint/ipv6hint dalam rekod HTTPS mengikut strategi domain
* Membetulkan ranap pada Android apabila menggunakan peraturan proses
* Membetulkan masalah peraturan penapis alamat yang menerima pertanyaan selain IP
* Membetulkan pelayan UDP untuk inbound Shadowsocks AEAD berbilang pengguna
* Membetulkan nilai lalai senarai protokol seterusnya untuk pengangkutan QUIC V2Ray
* Membetulkan nilai akhir lalai bagi pilihan konfigurasi julat port
* Membetulkan penetapan semula pengangkutan V2Ray
* Membetulkan panik akibat penjanaan kunci pendua untuk `domain_suffix` dalam set peraturan
* Membetulkan kebocoran sambungan UDP semasa pengesanan protokol
* Pembaikan dan penambahbaikan

_Disebabkan masalah dengan akaun pembangun Apple kami, aplikasi sing-box pada platform Apple tidak dapat dimuat turun atau dikemas kini buat sementara waktu. Jika syarikat atau organisasi anda sudi membantu kami kembali ke App Store, sila [hubungi kami](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Mengemas kini quic-go kepada v0.46.0
* Pembaikan dan penambahbaikan

#### 1.10.0-alpha.25

* Menambah sokongan AdGuard DNS Filter **1**

**1**:

Ciri baharu ini membolehkan anda menggunakan senarai AdGuard DNS Filter dalam sing-box tanpa AdGuard Home.

Lihat [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Menambah sokongan Chromium untuk pengesan QUIC
* Menambah sokongan pengenalpastian jenis klien untuk pengesan QUIC **1**
* Pembaikan dan penambahbaikan

**1**:

Pengesan QUIC kini boleh mengekstrak nama pelayan dengan betul daripada permintaan Chromium dan mengenal pasti klien QUIC yang lazim digunakan, termasuk Chromium, Safari, Firefox dan quic-go (termasuk uquic yang menyamar sebagai Chrome).

Lihat [Hidu Protokol](/configuration/route/sniff/) dan [Peraturan Penghalaan](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Mengoptimumkan penggunaan memori set peraturan **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Format Sumber](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Menambah pengesan DTLS
* Pembaikan dan penambahbaikan

#### 1.10.0-alpha.19

* Menambah arahan `rule-set decompile`
* Menambah sokongan alamat IP untuk arahan `rule-set match`
* Pembaikan dan penambahbaikan

#### 1.10.0-alpha.18

* Menambah jenis set peraturan baharu `inline` **1**
* Menambah sokongan pemuatan semula automatik untuk set peraturan setempat
* Mengemas kini cara penggunaan fsnotify **2**
* Pembaikan dan penambahbaikan

**1**:

Jenis [set peraturan](/configuration/rule-set/) baharu, inline (yang juga menjadi jenis lalai), membolehkan anda menulis peraturan tanpa kepala secara langsung tanpa mencipta fail set peraturan.

**2**:

sing-box kini menggunakan fsnotify dengan betul dan tidak akan menghentikan pemantauan jika fail sasaran dipadamkan atau dicipta semula melalui penamaan semula (contohnya `mv`).

Perubahan ini mempengaruhi semua pilihan laluan fail yang menyokong pemuatan semula, termasuk `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` dan `rule_set.path`.

#### 1.10.0-alpha.17

* Beberapa perubahan yang agak bercelaru **1**
* Menamakan semula item peraturan `rule_set_ipcidr_match_source` **2**
* Menambah item peraturan penapis alamat DNS `rule_set_ip_cidr_accept_empty` **3**
* Mengemas kini quic-go kepada v0.45.1
* Pembaikan dan penambahbaikan

**1**:

Sesetengah fungsi mungkin terjejas. Sila laporkan sebarang masalah yang anda temui dalam versi ini.

**2**:

Item peraturan penghalaan dan DNS `rule_set_ipcidr_match_source` telah dinamakan semula kepada `rule_set_ip_cidr_match_source`. Nama lama akan dialih keluar dalam sing-box 1.11.0.

**3**:

Lihat [Peraturan DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Menambah pilihan tersuai untuk `auto-route` dan `auto-redirect` **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) dan [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Menggabungkan medan alamat TUN **1**
* Menambah sokongan set alamat laluan untuk pengalihan automatik **2**

**1**:

Lihat [Migrasi](/migration/#medan-alamat-tun-digabungkan-tun-address-fields-are-merged).

**2**:

Ciri baharu ini membolehkan anda mengkonfigurasi peraturan CIDR IP destinasi daripada set peraturan yang ditentukan pada tembok api secara automatik.

Trafik ke destinasi yang ditentukan atau tidak ditentukan akan memintas laluan sing-box untuk meningkatkan prestasi (contohnya, mengekalkan pemprosesan trafik langsung oleh perkakasan penghala).

Lihat [route_address_set](/configuration/inbound/tun/#route_address_set) dan [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Membetulkan masalah pengalihan automatik yang tidak mengkonfigurasi rantai forward nftables dengan betul
* Pembaikan dan penambahbaikan

### 1.9.3

* Pembaikan dan penambahbaikan

#### 1.10.0-alpha.10

* Pembaikan dan penambahbaikan

### 1.9.2

* Pembaikan dan penambahbaikan

#### 1.10.0-alpha.8

* Menghentikan sokongan untuk go1.18 dan go1.19 **1**
* Mengemas kini quic-go kepada v0.45.0
* Mengemas kini kawalan kesesakan BBR Hysteria2
* Pembaikan dan penambahbaikan

**1**:

Disebabkan kesukaran penyelenggaraan, sing-box 1.10.0 memerlukan sekurang-kurangnya Go 1.20 untuk dikompil.

### 1.9.1

* Pembaikan dan penambahbaikan

#### 1.10.0-alpha.7

* Pembaikan dan penambahbaikan

#### 1.10.0-alpha.5

* Menambah baik pengalihan automatik **1**

**1**:

Sokongan nftables dan pemintasan DNS telah ditambah.

Inbound TUN dengan `auto_route` dan `auto_redirect` kini berfungsi seperti yang dijangkakan pada penghala **tanpa campur tangan pengguna**.

#### 1.10.0-alpha.4

* Membetulkan pengalihan automatik **1**
* Menambah baik penghalaan automatik pada Linux **2**

**1**:

Inbound TUN dengan `auto_route` dan `auto_redirect` kini berfungsi seperti yang dijangkakan pada penghala.

**2**:

Inbound TUN dengan `auto_route` dan `strict_route` kini berfungsi seperti yang dijangkakan pada penghala dan pelayan, tetapi cara penggunaan [exclude_interface](/configuration/inbound/tun/#exclude_interface) perlu dikemas kini.

#### 1.10.0-alpha.2

* Memindahkan pengalihan automatik ke TUN **1**
* Pembaikan dan penambahbaikan

**1**:

Sokongan Linux telah ditambah.

Lihat [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Membenarkan koma di hujung senarai atau objek dalam konfigurasi JSON
* Menambah pengalihan automatik ringkas untuk Android **1**
* Menambah pengesan BitTorrent **2**

**1**:

Ciri ini membolehkan anda menggunakan inbound redirect dalam klien Android sing-box dan mengkonfigurasi pengalihan TCP IPv4 secara automatik melalui su.

Ini mungkin dapat meredakan gejala sesetengah penghidap OCD yang berpendapat bahawa redirect lebih berkesan menjimatkan kuasa berbanding proksi HTTP sistem.

Lihat [Redirect](/configuration/inbound/redirect/).

**2**:

Lihat [Hidu Protokol](/configuration/route/sniff/).

### 1.9.0

* Pembaikan dan penambahbaikan

Perubahan penting sejak 1.8:

* Kemas kini tingkah laku `domain_suffix` **1**
* Kemas kini format `process_path` pada Windows **2**
* Menambah item peraturan DNS untuk penapisan alamat **3**
* Menambah sokongan untuk pilihan DNS `client-subnet` **4**
* Menambah sokongan cache untuk respons DNS yang ditolak **5**
* Menambah pilihan proksi HTTP platform `bypass_domain` dan `search_domain` **6**
* Memulihkan item `rule_set_ipcidr_match_source` yang tiada dalam peraturan DNS **7**
* Mengendalikan peristiwa kuasa Windows
* Sentiasa menyahdayakan cache untuk pengangkutan DNS fake-ip jika `dns.independent_cache` dinyahdayakan
* Menambah baik cara pemotongan respons DNS
* Mengemas kini protokol Hysteria
* Mengemas kini quic-go kepada v0.43.1
* Mengemas kini gVisor kepada 20240422.0
* Mengurangkan kesan serangan TunnelVision **8**

**1**:

Lihat [Migrasi](/migration/#kemas-kini-tingkah-laku-domain_suffix-domain_suffix-behavior-update).

**2**:

Lihat [Migrasi](/migration/#kemas-kini-format-process_path-pada-windows-process_path-format-update-on-windows).

**3**:

Ciri DNS baharu membolehkan anda memintas proksi dengan lebih tepat untuk laman web China melalui **kebocoran DNS**. Jangan gunakan DNS setempat tanpa penyulitan jika menggunakan kaedah ini.

Lihat [Medan Penapis Alamat Legasi](/configuration/dns/rule#medan-penapis-alamat-legasi-legacy-address-filter-fields).

[Contoh klien](/manual/proxy/client#penggunaan-pintasan-trafik-untuk-pengguna-china) telah dikemas kini.

**4**:

Lihat [DNS](/configuration/dns), [Pelayan DNS](/configuration/dns/server) dan [Peraturan DNS](/configuration/dns/rule).

Oleh sebab ciri ini menghalang kebocoran permintaan DNS dalam situasi yang disebut dalam `alpha.1`, [contoh klien](/manual/proxy/client#penggunaan-pintasan-trafik-untuk-pengguna-china) telah dikemas kini.

**5**:

Ciri baharu ini membolehkan anda menyimpan hasil semakan [Medan Penapis Alamat Legasi](/configuration/dns/rule/#medan-penapis-alamat-legasi-legacy-address-filter-fields) dalam cache sehingga tamat tempoh.

**6**:

Lihat inbound [TUN](/configuration/inbound/tun).

**7**:

Lihat [Peraturan DNS](/configuration/dns/rule/).

**8**:

Lihat [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Pembaikan dan penambahbaikan

#### 1.9.0-rc.20

* Mengutamakan `*_route_address` dalam penghalaan automatik Linux
* Membetulkan `*_route_address` dalam penghalaan automatik Darwin

#### 1.8.14

* Membetulkan panik dalam Hysteria2
* Pembaikan dan penambahbaikan

#### 1.9.0-rc.18

* Menambah sokongan awalan tersuai dalam pilihan subnet klien EDNS0
* Membetulkan ranap Hysteria2
* Membetulkan kerosakan `store_rdrc`
* Mengemas kini quic-go kepada v0.43.1
* Pembaikan dan penambahbaikan

#### 1.9.0-rc.16

* Mengurangkan kesan serangan TunnelVision **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Pembaikan dan penambahbaikan

#### 1.8.13

* Membetulkan pemetaan fake-ip
* Pembaikan dan penambahbaikan

#### 1.9.0-rc.14

* Pembaikan dan penambahbaikan

#### 1.9.0-rc.13

* Mengemas kini protokol Hysteria
* Mengemas kini quic-go kepada v0.43.0
* Mengemas kini gVisor kepada 20240422.0
* Pembaikan dan penambahbaikan

#### 1.8.12

* Repositori APT dan DNF rasmi kini tersedia **1**
* Membetulkan MTU paket untuk protokol QUIC
* Pembaikan dan penambahbaikan

**1**:

Merangkumi versi stabil dan beta. Lihat <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Pembaikan dan penambahbaikan

#### 1.8.11

* Pembaikan dan penambahbaikan

#### 1.8.10

* Pembaikan dan penambahbaikan

#### 1.9.0-beta.17

* Mengemas kini `quic-go` kepada v0.42.0
* Pembaikan dan penambahbaikan

#### 1.9.0-beta.16

* Pembaikan dan penambahbaikan

_Apple telah menyekat pengedaran kami melalui TestFlight buat sementara waktu (mungkin kerana terlalu banyak versi beta). Buat masa ini, anda tidak dapat menyertai ujian, memasang atau mengemas kini aplikasi beta sing-box. Sila tunggu sementara perkara ini diuruskan._

#### 1.9.0-beta.14

* Mengemas kini gVisor kepada 20240212.0-65-g71212d503
* Pembaikan dan penambahbaikan

#### 1.8.9

* Pembaikan dan penambahbaikan

#### 1.8.8

* Pembaikan dan penambahbaikan

#### 1.9.0-beta.7

* Pembaikan dan penambahbaikan

#### 1.9.0-beta.6

* Membetulkan item peraturan DNS untuk penapisan alamat **1**
* Membetulkan masalah outbound DNS yang membalas dengan data yang salah
* Pembaikan dan penambahbaikan

**1**:

Membetulkan masalah peraturan DNS penapis alamat yang tersilap ditolak dalam keadaan tertentu. Jika anda telah mendayakan `store_rdrc` untuk menyimpan hasil, pertimbangkan untuk mengosongkan fail cache.

#### 1.8.7

* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.15

* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.14

* Menambah baik cara pemotongan respons DNS
* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.13

* Pembaikan dan penambahbaikan

#### 1.8.6

* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.12

* Mengendalikan peristiwa kuasa Windows
* Sentiasa menyahdayakan cache untuk pengangkutan DNS fake-ip jika `dns.independent_cache` dinyahdayakan
* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.11

* Memulihkan item `rule_set_ipcidr_match_source` yang tiada dalam peraturan DNS **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Peraturan DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Menambah pilihan proksi HTTP platform `bypass_domain` dan `search_domain` **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat inbound [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Menambah sokongan cache untuk respons DNS yang ditolak **1**
* Pembaikan dan penambahbaikan

**1**:

Ciri baharu ini membolehkan anda menyimpan hasil semakan [Medan Penapis Alamat Legasi](/configuration/dns/rule/#medan-penapis-alamat-legasi-legacy-address-filter-fields) dalam cache sehingga tamat tempoh.

#### 1.9.0-alpha.7

* Mengemas kini gVisor kepada 20240206.0
* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.6

* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.3

* Mengemas kini `quic-go` kepada v0.41.0
* Pembaikan dan penambahbaikan

#### 1.9.0-alpha.2

* Menambah sokongan untuk pilihan DNS `client-subnet` **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [DNS](/configuration/dns), [Pelayan DNS](/configuration/dns/server) dan [Peraturan DNS](/configuration/dns/rule).

Oleh sebab ciri ini menghalang kebocoran permintaan DNS dalam situasi yang disebut dalam `alpha.1`, [contoh klien](/manual/proxy/client#penggunaan-pintasan-trafik-untuk-pengguna-china) telah dikemas kini.

#### 1.9.0-alpha.1

* Kemas kini tingkah laku `domain_suffix` **1**
* Kemas kini format `process_path` pada Windows **2**
* Menambah item peraturan DNS untuk penapisan alamat **3**

**1**:

Lihat [Migrasi](/migration/#kemas-kini-tingkah-laku-domain_suffix-domain_suffix-behavior-update).

**2**:

Lihat [Migrasi](/migration/#kemas-kini-format-process_path-pada-windows-process_path-format-update-on-windows).

**3**:

Ciri DNS baharu membolehkan anda memintas proksi dengan lebih tepat untuk laman web China melalui **kebocoran DNS**. Jangan gunakan DNS setempat tanpa penyulitan jika menggunakan kaedah ini.

Lihat [Medan Penapis Alamat Legasi](/configuration/dns/rule#medan-penapis-alamat-legasi-legacy-address-filter-fields).

[Contoh klien](/manual/proxy/client#penggunaan-pintasan-trafik-untuk-pengguna-china) telah dikemas kini.

#### 1.8.5

* Pembaikan dan penambahbaikan

#### 1.8.4

* Pembaikan dan penambahbaikan

#### 1.8.2

* Pembaikan dan penambahbaikan

#### 1.8.1

* Pembaikan dan penambahbaikan

### 1.8.0

* Pembaikan dan penambahbaikan

Perubahan penting sejak 1.7:

* Memindahkan tetapan fail cache daripada API Clash kepada pilihan berasingan **1**
* Memperkenalkan [set peraturan](/configuration/rule-set/) **2**
* Menambah arahan `sing-box geoip`, `sing-box geosite` dan `sing-box rule-set` **3**
* Membenarkan peraturan logik bersarang **4**
* Menjadikan `source_ip_is_private` dan `ip_is_private` peraturan tersendiri **5**
* Menambah konteks pada mesej ralat penyahkodan JSON **6**
* Menolak pertanyaan fake-ip dalaman **7**
* Menambah sokongan GSO untuk TUN dan antara muka sistem WireGuard **8**
* Menambah `idle_timeout` untuk outbound URLTest **9**
* Menambah pengesanan gelung balik ringkas
* Mengoptimumkan penggunaan memori sambungan melahu
* Mengemas kini uTLS kepada 1.5.4 **10**
* Mengemas kini kebergantungan **11**

**1**:

Lihat [Fail Cache](/configuration/experimental/cache-file/) dan [Migrasi](/migration/#pindahkan-fail-cache-daripada-clash-api-kepada-pilihan-bebas-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Set peraturan ialah koleksi peraturan tersendiri yang boleh dikompil ke dalam bentuk binari untuk meningkatkan prestasi. Berbanding sumber GeoIP dan Geosite lama, set peraturan boleh merangkumi lebih banyak jenis peraturan, dimuatkan dengan lebih pantas, menggunakan kurang memori dan dikemas kini secara automatik.

Lihat [Penghalaan#rule_set](/configuration/route/#rule_set), [Peraturan Penghalaan](/configuration/route/rule/), [Peraturan DNS](/configuration/dns/rule/), [Set Peraturan](/configuration/rule-set/), [Format Sumber](/configuration/rule-set/source-format/) dan [Peraturan Tanpa Kepala](/configuration/rule-set/headless-rule/).

Untuk migrasi sumber GEO, lihat [Pindahkan GeoIP kepada set peraturan](/migration/#pindahkan-geoip-kepada-set-peraturan-migrate-geoip-to-rule-sets) dan [Pindahkan Geosite kepada set peraturan](/migration/#pindahkan-geosite-kepada-set-peraturan-migrate-geosite-to-rule-sets).

**3**:

Arahan baharu mengurus sumber GeoIP, Geosite dan set peraturan serta membantu anda memindahkan sumber GEO kepada set peraturan.

**4**:

Peraturan logik dalam peraturan penghalaan, peraturan DNS dan peraturan tanpa kepala baharu kini boleh mengandungi peraturan logik bersarang.

**5**:

Negara `private` tidak pernah wujud dalam GeoIP. Fungsinya sebenarnya dilaksanakan dalam V2Ray. Oleh sebab penggunaan GeoIP telah ditamatkan, kami menjadikannya peraturan tersendiri. Lihat [Migrasi](/migration/#pindahkan-geoip-kepada-set-peraturan-migrate-geoip-to-rule-sets).

**6**:

Ralat penghuraian JSON kini menyertakan laluan kunci semasa. Perubahan ini hanya berkuat kuasa apabila dikompil dengan Go 1.21+.

**7**:

Semua pertanyaan DNS dalaman kini melangkau peraturan DNS dengan `server` jenis `fakeip` dan pelayan DNS lalai tidak lagi boleh ditetapkan kepada `fakeip`.

Perubahan ini bertujuan untuk menghentikan penggunaan yang salah dan pada asasnya tidak memerlukan sebarang tindakan.

**8**:

Lihat inbound [TUN](/configuration/inbound/tun/) dan outbound [WireGuard](/configuration/outbound/wireguard/).

**9**:

Apabila URLTest melahu untuk tempoh tertentu, ujian kependaman berjadual akan dijeda.

**10**:

Beberapa [cap jari](/configuration/shared/tls#utls) baharu telah ditambah. Selain itu, mulai keluaran ini, uTLS memerlukan sekurang-kurangnya Go 1.20.

**11**:

Mengemas kini `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` dan `wireguard-go` kepada versi terkini, `quic-go` kepada `0.40.1` dan `gvisor` kepada `20231204.0`

#### 1.8.0-rc.11

* Pembaikan dan penambahbaikan

#### 1.7.8

* Pembaikan dan penambahbaikan

#### 1.8.0-rc.10

* Pembaikan dan penambahbaikan

#### 1.7.7

* Membetulkan cara `path` disahkan dalam pengangkutan V2Ray **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Pengangkutan V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Pembaikan dan penambahbaikan

#### 1.8.0-rc.3

* Membetulkan cara `path` disahkan dalam pengangkutan V2Ray **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [Pengangkutan V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Pembaikan dan penambahbaikan

#### 1.8.0-rc.1

* Pembaikan dan penambahbaikan

#### 1.8.0-beta.9

* Menambah pengesanan gelung balik ringkas
* Pembaikan dan penambahbaikan

#### 1.7.5

* Pembaikan dan penambahbaikan

#### 1.8.0-alpha.17

* Menambah sokongan GSO untuk TUN dan antara muka sistem WireGuard **1**
* Mengemas kini uTLS kepada 1.5.4 **2**
* Mengemas kini kebergantungan **3**
* Pembaikan dan penambahbaikan

**1**:

Lihat inbound [TUN](/configuration/inbound/tun/) dan outbound [WireGuard](/configuration/outbound/wireguard/).

**2**:

Beberapa [cap jari](/configuration/shared/tls#utls) baharu telah ditambah. Selain itu, mulai keluaran ini, uTLS memerlukan sekurang-kurangnya Go 1.20.

**3**:

Mengemas kini `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` dan `wireguard-go` kepada versi terkini serta `gvisor` kepada `20231204.0`

Sesetengah fungsi mungkin terjejas. Semoga berjaya!

#### 1.7.4

* Pembaikan dan penambahbaikan

_Oleh sebab tempoh menunggu terlalu lama, kami mengeluarkan versi ini tanpa menunggu kelulusan App Store Apple. Oleh itu, kemas kini untuk platform Apple akan lewat._

#### 1.8.0-alpha.16

* Pembaikan dan penambahbaikan

#### 1.8.0-alpha.15

* Beberapa perubahan yang agak bercelaru **1**
* Pembaikan dan penambahbaikan

**1**:

Pengoptimuman penggunaan memori sambungan melahu ini mungkin berkesan untuk protokol berikut:

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Pelayan proksi HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Pemultipleksan | ✗ | ✓ |
| TLS biasa (Trojan/VLESS tanpa subprotokol tambahan) | ✓ | /                |
| Protokol lain | ✗ | ✗ |

Pada masa yang sama, semua fungsi sedia ada mungkin terjejas. Sila laporkan sebarang masalah yang anda temui dalam versi ini.

#### 1.8.0-alpha.13

* Pembaikan dan penambahbaikan

#### 1.8.0-alpha.10

* Menambah `idle_timeout` untuk outbound URLTest **1**
* Pembaikan dan penambahbaikan

**1**:

Apabila URLTest melahu untuk tempoh tertentu, ujian kependaman berjadual akan dijeda.

#### 1.7.2

* Pembaikan dan penambahbaikan

#### 1.8.0-alpha.8

* Menambah konteks pada mesej ralat penyahkodan JSON **1**
* Menolak pertanyaan fake-ip dalaman **2**
* Pembaikan dan penambahbaikan

**1**:

Ralat penghuraian JSON kini menyertakan laluan kunci semasa. Perubahan ini hanya berkuat kuasa apabila dikompil dengan Go 1.21+.

**2**:

Semua pertanyaan DNS dalaman kini melangkau peraturan DNS dengan `server` jenis `fakeip` dan pelayan DNS lalai tidak lagi boleh ditetapkan kepada `fakeip`.

Perubahan ini bertujuan untuk menghentikan penggunaan yang salah dan pada asasnya tidak memerlukan sebarang tindakan.

#### 1.8.0-alpha.7

* Pembaikan dan penambahbaikan

#### 1.7.1

* Pembaikan dan penambahbaikan

#### 1.8.0-alpha.6

* Membetulkan logik padanan set peraturan **1**
* Pembaikan dan penambahbaikan

**1**:

Peraturan dalam item peraturan `rule_set` kini boleh dianggap bergabung secara logik dengan peraturan yang menggunakan set tersebut dan tidak lagi tertakluk sepenuhnya pada logik AND.

#### 1.8.0-alpha.5

* Memulakan set peraturan secara selari
* Menjadikan `source_ip_is_private` dan `ip_is_private` peraturan tersendiri **1**

**1**:

Negara `private` tidak pernah wujud dalam GeoIP. Fungsinya sebenarnya dilaksanakan dalam V2Ray. Oleh sebab penggunaan GeoIP telah ditamatkan, kami menjadikannya peraturan tersendiri. Lihat [Migrasi](/migration/#pindahkan-geoip-kepada-set-peraturan-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Memindahkan tetapan fail cache daripada API Clash kepada pilihan berasingan **1**
* Memperkenalkan [set peraturan](/configuration/rule-set/) **2**
* Menambah arahan `sing-box geoip`, `sing-box geosite` dan `sing-box rule-set` **3**
* Membenarkan peraturan logik bersarang **4**

**1**:

Lihat [Fail Cache](/configuration/experimental/cache-file/) dan [Migrasi](/migration/#pindahkan-fail-cache-daripada-clash-api-kepada-pilihan-bebas-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Set peraturan ialah koleksi peraturan tersendiri yang boleh dikompil ke dalam bentuk binari untuk meningkatkan prestasi. Berbanding sumber GeoIP dan Geosite lama, set peraturan boleh merangkumi lebih banyak jenis peraturan, dimuatkan dengan lebih pantas, menggunakan kurang memori dan dikemas kini secara automatik.

Lihat [Penghalaan#rule_set](/configuration/route/#rule_set), [Peraturan Penghalaan](/configuration/route/rule/), [Peraturan DNS](/configuration/dns/rule/), [Set Peraturan](/configuration/rule-set/), [Format Sumber](/configuration/rule-set/source-format/) dan [Peraturan Tanpa Kepala](/configuration/rule-set/headless-rule/).

Untuk migrasi sumber GEO, lihat [Pindahkan GeoIP kepada set peraturan](/migration/#pindahkan-geoip-kepada-set-peraturan-migrate-geoip-to-rule-sets) dan [Pindahkan Geosite kepada set peraturan](/migration/#pindahkan-geosite-kepada-set-peraturan-migrate-geosite-to-rule-sets).

**3**:

Arahan baharu mengurus sumber GeoIP, Geosite dan set peraturan serta membantu anda memindahkan sumber GEO kepada set peraturan.

**4**:

Peraturan logik dalam peraturan penghalaan, peraturan DNS dan peraturan tanpa kepala baharu kini boleh mengandungi peraturan logik bersarang.

### 1.7.0

* Pembaikan dan penambahbaikan

Perubahan penting sejak 1.6:

* Menambah [sokongan pengecualian laluan](/configuration/inbound/tun/) untuk inbound TUN
* Menambah [pilihan dengar inbound](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Menambah sokongan [pengangkutan HTTPUpgrade V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Memindahkan pelayan pemultipleksan dan UoT ke inbound **3**
* Menambah sokongan TCP Brutal untuk pemultipleksan **4**
* Menambah peraturan penghalaan dan DNS `wifi_ssid` dan `wifi_bssid` **5**
* Mengemas kini quic-go kepada v0.40.0
* Mengemas kini gVisor kepada 20231113.0

**1**:

Jika didayakan, bagi permintaan proksi UDP yang ditujukan kepada domain, respons akan mengandungi alamat paket asal dan bukannya domain yang dipetakan.

Pilihan ini memastikan keserasian dengan klien yang tidak menyokong penerimaan paket UDP dengan alamat domain, seperti Surge.

**2**:

Diperkenalkan dalam V2Ray 5.10.0.

Pengangkutan HTTPUpgrade baharu menawarkan prestasi yang lebih baik daripada WebSocket dan lebih sesuai untuk penyalahgunaan CDN.

**3**:

Mulai 1.7.0, sokongan pemultipleksan tidak lagi didayakan secara lalai dan perlu didayakan secara eksplisit dalam pilihan inbound.

**4**

Algoritma kawalan kesesakan Brutal Hysteria dalam TCP. Modul kernel perlu dipasang pada pelayan Linux. Lihat [TCP Brutal](/configuration/shared/tcp-brutal/) untuk butiran lanjut.

**5**:

Hanya disokong dalam klien grafik pada platform Android dan Apple.

#### 1.7.0-rc.3

* Pembaikan dan penambahbaikan

#### 1.6.7

* macOS: Menambah butang untuk menyahpasang SystemExtension dalam klien grafik kendiri
* Memulihkan konteks pengguna UDP yang tiada pada inbound TUIC/Hysteria2
* Pembaikan dan penambahbaikan

#### 1.7.0-rc.2

* Memulihkan konteks pengguna UDP yang tiada pada inbound TUIC/Hysteria2
* macOS: Menambah butang untuk menyahpasang SystemExtension dalam klien grafik kendiri

#### 1.6.6

* Pembaikan dan penambahbaikan

#### 1.7.0-rc.1

* Pembaikan dan penambahbaikan

#### 1.7.0-beta.5

* Mengemas kini gVisor kepada 20231113.0
* Pembaikan dan penambahbaikan

#### 1.7.0-beta.4

* Menambah peraturan penghalaan dan DNS `wifi_ssid` dan `wifi_bssid` **1**
* Pembaikan dan penambahbaikan

**1**:

Hanya disokong dalam klien grafik pada platform Android dan Apple.

#### 1.7.0-beta.3

* Membetulkan masalah TTL sifar yang tersilap ditetapkan semula
* Pembaikan dan penambahbaikan

#### 1.6.5

* Membetulkan ranap apabila pengesahan inbound TUIC gagal
* Pembaikan dan penambahbaikan

#### 1.7.0-beta.2

* Membetulkan ranap apabila pengesahan inbound TUIC gagal
* Mengemas kini quic-go kepada v0.40.0
* Pembaikan dan penambahbaikan

#### 1.6.4

* Pembaikan dan penambahbaikan

#### 1.7.0-beta.1

* Pembaikan dan penambahbaikan

#### 1.6.3

* iOS/Android: Membetulkan kemas kini profil automatik
* Pembaikan dan penambahbaikan

#### 1.7.0-alpha.11

* iOS/Android: Membetulkan kemas kini profil automatik
* Pembaikan dan penambahbaikan

#### 1.7.0-alpha.10

* Membetulkan masalah tcp-brutal yang tidak berfungsi dengan TLS
* Membetulkan masalah klien Android yang tidak ditutup dalam keadaan tertentu
* Pembaikan dan penambahbaikan

#### 1.6.2

* Pembaikan dan penambahbaikan

#### 1.6.1

* [Klien Android](/clients/android/) kami kini tersedia di Google Play Store ▶️
* Pembaikan dan penambahbaikan

#### 1.7.0-alpha.6

* Pembaikan dan penambahbaikan

#### 1.7.0-alpha.4

* Memindahkan pelayan pemultipleksan dan UoT ke inbound **1**
* Menambah sokongan TCP Brutal untuk pemultipleksan **2**

**1**:

Mulai 1.7.0, sokongan pemultipleksan tidak lagi didayakan secara lalai dan perlu didayakan secara eksplisit dalam pilihan inbound.

**2**

Algoritma kawalan kesesakan Brutal Hysteria dalam TCP. Modul kernel perlu dipasang pada pelayan Linux. Lihat [TCP Brutal](/configuration/shared/tcp-brutal/) untuk butiran lanjut.

#### 1.7.0-alpha.3

* Menambah sokongan [pengangkutan HTTPUpgrade V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Pembaikan dan penambahbaikan

**1**:

Diperkenalkan dalam V2Ray 5.10.0.

Pengangkutan HTTPUpgrade baharu menawarkan prestasi yang lebih baik daripada WebSocket dan lebih sesuai untuk penyalahgunaan CDN.

### 1.6.0

* Pembaikan dan penambahbaikan

Perubahan penting sejak 1.5:

* [Klien Apple tvOS](/clients/apple/) kami kini tersedia di App Store 🍎
* Mengemas kini kawalan kesesakan BBR untuk TUIC dan Hysteria2 **1**
* Mengemas kini kawalan kesesakan Brutal untuk Hysteria2
* Menambah pilihan `brutal_debug` untuk Hysteria2
* Mengemas kini protokol Hysteria lama **2**
* Menambah arahan untuk menjana pasangan kunci TLS bagi sijil yang ditandatangani sendiri
* Mengalih keluar [ciri yang ditamatkan](/deprecated/) seperti yang dipersetujui

**1**:

Belum ada pelaksanaan kawalan kesesakan BBR dalam Go yang disemak atau menjalani ujian unit. Kemas kini ini bertujuan untuk membetulkan masalah penghantaran berulang dalam pelaksanaan lama dan mungkin menimbulkan masalah baharu.

**2**

Berdasarkan perbincangan dengan pengarang asal, parameter kawalan kesesakan Brutal dan protokol QUIC dalam protokol lama (Hysteria 1) telah dikemas kini supaya selaras dengan Hysteria 2

#### 1.7.0-alpha.2

* Membetulkan pepijat yang mula muncul dalam 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Menambah [sokongan pengecualian laluan](/configuration/inbound/tun/) untuk inbound TUN
* Menambah [pilihan dengar inbound](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Pembaikan dan penambahbaikan

**1**:

Jika didayakan, bagi permintaan proksi UDP yang ditujukan kepada domain, respons akan mengandungi alamat paket asal dan bukannya domain yang dipetakan.

Pilihan ini memastikan keserasian dengan klien yang tidak menyokong penerimaan paket UDP dengan alamat domain, seperti Surge.

#### 1.5.5

* Membetulkan `auto_route` IPv6 untuk Linux **1**
* Menambah binaan untuk sistem Windows dan macOS lama **2**
* Pembaikan dan penambahbaikan

**1**:

Apabila `auto_route` didayakan dan `strict_route` dinyahdayakan, peranti kini boleh dicapai daripada alamat IPv6 luaran.

**2**:

Dibina menggunakan Go 1.20, versi terakhir yang boleh dijalankan pada Windows 7, 8, Server 2008, Server 2012 serta macOS 10.13 High Sierra dan 10.14 Mojave.

#### 1.6.0-rc.4

* Pembaikan dan penambahbaikan

#### 1.6.0-rc.1

* Menambah binaan untuk sistem Windows dan macOS lama **1**
* Pembaikan dan penambahbaikan

**1**:

Dibina menggunakan Go 1.20, versi terakhir yang boleh dijalankan pada Windows 7, 8, Server 2008, Server 2012 serta macOS 10.13 High Sierra dan 10.14 Mojave.

#### 1.6.0-beta.4

* Membetulkan `auto_route` IPv6 untuk Linux **1**
* Pembaikan dan penambahbaikan

**1**:

Apabila `auto_route` didayakan dan `strict_route` dinyahdayakan, peranti kini boleh dicapai daripada alamat IPv6 luaran.

#### 1.5.4

* Membetulkan ranap cache Clash pada peranti arm32
* Pembaikan dan penambahbaikan

#### 1.6.0-beta.3

* Mengemas kini protokol Hysteria lama **1**
* Pembaikan dan penambahbaikan

**1**

Berdasarkan perbincangan dengan pengarang asal, parameter kawalan kesesakan Brutal dan protokol QUIC dalam protokol lama (Hysteria 1) telah dikemas kini supaya selaras dengan Hysteria 2

#### 1.6.0-beta.2

* Menambah arahan untuk menjana pasangan kunci TLS bagi sijil yang ditandatangani sendiri
* Mengemas kini kawalan kesesakan Brutal untuk Hysteria2
* Membetulkan ranap cache Clash pada peranti arm32
* Mengemas kini golang.org/x/net kepada v0.17.0
* Pembaikan dan penambahbaikan

#### 1.6.0-beta.3

* Mengemas kini protokol Hysteria lama **1**
* Pembaikan dan penambahbaikan

**1**

Berdasarkan perbincangan dengan pengarang asal, parameter kawalan kesesakan Brutal dan protokol QUIC dalam protokol lama (Hysteria 1) telah dikemas kini supaya selaras dengan Hysteria 2

#### 1.6.0-beta.2

* Menambah arahan untuk menjana pasangan kunci TLS bagi sijil yang ditandatangani sendiri
* Mengemas kini kawalan kesesakan Brutal untuk Hysteria2
* Membetulkan ranap cache Clash pada peranti arm32
* Mengemas kini golang.org/x/net kepada v0.17.0
* Pembaikan dan penambahbaikan

#### 1.5.3

* Membetulkan keserasian dengan Android 14
* Pembaikan dan penambahbaikan

#### 1.6.0-beta.1

* Pembaikan dan penambahbaikan

#### 1.6.0-alpha.5

* Membetulkan keserasian dengan Android 14
* Mengemas kini kawalan kesesakan BBR untuk TUIC dan Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

Belum ada pelaksanaan kawalan kesesakan BBR dalam Go yang disemak atau menjalani ujian unit. Kemas kini ini bertujuan untuk membetulkan kebocoran memori dalam pelaksanaan baharu yang diperkenalkan dalam 1.6.0-alpha.1 dan mungkin menimbulkan masalah baharu.

#### 1.6.0-alpha.4

* Menambah pilihan `brutal_debug` untuk Hysteria2
* Pembaikan dan penambahbaikan

#### 1.5.2

* [Klien Apple tvOS](/clients/apple/) kami kini tersedia di App Store 🍎
* Pembaikan dan penambahbaikan

#### 1.6.0-alpha.3

* Pembaikan dan penambahbaikan

#### 1.6.0-alpha.2

* Pembaikan dan penambahbaikan

#### 1.5.1

* Pembaikan dan penambahbaikan

#### 1.6.0-alpha.1

* Mengemas kini kawalan kesesakan BBR untuk TUIC dan Hysteria2 **1**
* Mengemas kini quic-go kepada v0.39.0
* Mengemas kini gVisor kepada 20230814.0
* Mengalih keluar [ciri yang ditamatkan](/deprecated/) seperti yang dipersetujui
* Pembaikan dan penambahbaikan

**1**:

Belum ada pelaksanaan kawalan kesesakan BBR dalam Go yang disemak atau menjalani ujian unit. Kemas kini ini bertujuan untuk membetulkan masalah penghantaran berulang dalam pelaksanaan lama dan mungkin menimbulkan masalah baharu.

### 1.5.0

* Pembaikan dan penambahbaikan

Perubahan penting sejak 1.4:

* Menambah sokongan [pelayan ECH](/configuration/shared/tls/) untuk TLS
* Menambah baik konfigurasi klien ECH TLS
* Menambah penjana pasangan kunci ECH TLS **1**
* Menambah sokongan ECH TLS untuk protokol berasaskan QUIC **2**
* Menambah sokongan KDE untuk pilihan `set_system_proxy` dalam inbound HTTP
* Menambah sokongan protokol Hysteria2 **3**
* Menambah pilihan `interrupt_exist_connections` untuk outbound `Selector` dan `URLTest` **4**
* Menambah sokongan cabaran DNS01 untuk pengeluar sijil TLS ACME **5**
* Menambah arahan `merge` **6**
* Menandakan [ciri yang ditamatkan](/deprecated/)

**1**:

Arahan: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Semua inbound dan outbound disokong, termasuk `Naiveproxy`, `Hysteria[/2]`, `TUIC` dan `V2ray QUIC transport`.

**3**:

Lihat [inbound Hysteria2](/configuration/inbound/hysteria2/) dan [outbound Hysteria2](/configuration/outbound/hysteria2/)

Untuk perihalan protokol, sila rujuk [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Memutuskan sambungan sedia ada apabila outbound yang dipilih berubah.

Tetapan ini hanya mempengaruhi sambungan masuk. Sambungan dalaman akan sentiasa diputuskan.

**5**:

Hanya `Alibaba Cloud DNS` dan `Cloudflare` disokong. Lihat [Medan ACME](/configuration/shared/tls#medan-acme-acme-fields) dan [Medan Cabaran DNS01](/configuration/shared/dns01_challenge/).

**6**:

Arahan ini turut menghuraikan sumber yang dirujuk melalui laluan fail dalam fail konfigurasi dan menggantikannya dengan konfigurasi terbenam, seperti sijil TLS atau kunci peribadi SSH.

#### 1.5.0-rc.6

* Pembaikan dan penambahbaikan

#### 1.4.6

* Pembaikan dan penambahbaikan

#### 1.5.0-rc.5

* Membetulkan kelemahan akibat pengesahan yang tidak lengkap dalam inbound SOCKS5
* Pembaikan dan penambahbaikan

**Nasihat Keselamatan**

Kemas kini ini membetulkan kelemahan akibat pengesahan yang tidak lengkap dalam inbound SOCKS sing-box. Kelemahan ini membolehkan penyerang mencipta permintaan khas untuk memintas pengesahan pengguna. Semua pengguna yang mendedahkan pelayan SOCKS dengan pengesahan pengguna dalam persekitaran yang tidak selamat dinasihatkan supaya mengemas kini dengan segera.

#### 1.4.5

* Membetulkan kelemahan akibat pengesahan yang tidak lengkap dalam inbound SOCKS5
* Pembaikan dan penambahbaikan

**Nasihat Keselamatan**

Kemas kini ini membetulkan kelemahan akibat pengesahan yang tidak lengkap dalam inbound SOCKS sing-box. Kelemahan ini membolehkan penyerang mencipta permintaan khas untuk memintas pengesahan pengguna. Semua pengguna yang mendedahkan pelayan SOCKS dengan pengesahan pengguna dalam persekitaran yang tidak selamat dinasihatkan supaya mengemas kini dengan segera.

#### 1.5.0-rc.3

* Pembaikan dan penambahbaikan

#### 1.5.0-beta.12

* Menambah arahan `merge` **1**
* Pembaikan dan penambahbaikan

**1**:

Arahan ini turut menghuraikan sumber yang dirujuk melalui laluan fail dalam fail konfigurasi dan menggantikannya dengan konfigurasi terbenam, seperti sijil TLS atau kunci peribadi SSH.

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

* Menambah sokongan cabaran DNS01 untuk pengeluar sijil TLS ACME **1**
* Pembaikan dan penambahbaikan

**1**:

Hanya `Alibaba Cloud DNS` dan `Cloudflare` disokong. Lihat [Medan ACME](/configuration/shared/tls#medan-acme-acme-fields) dan [Medan Cabaran DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Menambah pilihan `interrupt_exist_connections` untuk outbound `Selector` dan `URLTest` **1**
* Pembaikan dan penambahbaikan

**1**:

Memutuskan sambungan sedia ada apabila outbound yang dipilih berubah.

Tetapan ini hanya mempengaruhi sambungan masuk. Sambungan dalaman akan sentiasa diputuskan.

#### 1.4.3

* Pembaikan dan penambahbaikan

#### 1.5.0-beta.8

* Pembaikan dan penambahbaikan

#### 1.4.2

* Pembaikan dan penambahbaikan

#### 1.5.0-beta.6

* Membetulkan isu keserasian dengan pelayan dan klien rasmi Hysteria2
* Pembaikan dan penambahbaikan
* Menandakan [ciri yang ditamatkan](/deprecated/)

#### 1.5.0-beta.3

* Pembaikan dan penambahbaikan
* Mengemas kini dokumentasi Hysteria2 **1**

**1**:

Menambah nota tentang isu keserasian dengan pelayan dan klien rasmi Hysteria2 apabila menggunakan `fastOpen=false` atau MTU UDP >= 1200.

#### 1.5.0-beta.2

* Menambah sokongan protokol Hysteria2 **1**
* Pembaikan dan penambahbaikan

**1**:

Lihat [inbound Hysteria2](/configuration/inbound/hysteria2/) dan [outbound Hysteria2](/configuration/outbound/hysteria2/)

Untuk perihalan protokol, sila rujuk [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Menambah sokongan [pelayan ECH](/configuration/shared/tls/) untuk TLS
* Menambah baik konfigurasi klien ECH TLS
* Menambah penjana pasangan kunci ECH TLS **1**
* Menambah sokongan ECH TLS untuk protokol berasaskan QUIC **2**
* Menambah sokongan KDE untuk pilihan `set_system_proxy` dalam inbound HTTP

**1**:

Arahan: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Semua inbound dan outbound disokong, termasuk `Naiveproxy`, `Hysteria`, `TUIC` dan `V2ray QUIC transport`.

#### 1.4.1

* Pembaikan dan penambahbaikan

### 1.4.0

* Membetulkan pepijat dan mengemas kini kebergantungan

Perubahan penting sejak 1.3:

* Menambah sokongan TUIC **1**
* Menambah pilihan `udp_over_stream` untuk klien TUIC **2**
* Menambah sokongan MultiPath TCP **3**
* Menambah pilihan `include_interface` dan `exclude_interface` untuk inbound TUN
* Menjeda tugas berulang apabila tiada rangkaian atau peranti melahu
* Menambah baik klien untuk platform Android dan Apple

*1*:

Lihat [inbound TUIC](/configuration/inbound/tuic/) dan [outbound TUIC](/configuration/outbound/tuic/)

**2**:

Ini ialah penyesuaian [protokol UDP melalui TCP](/configuration/shared/udp-over-tcp/) untuk TUIC yang direka bagi menyediakan mod geganti UDP berasaskan aliran QUIC yang tidak disediakan oleh TUIC. Oleh sebab ini ialah protokol tambahan, anda perlu menggunakan sing-box atau program lain yang serasi dengan protokol ini sebagai pelayan.

Mod ini tidak memberikan manfaat dalam penggunaan proksi UDP biasa dan hanya patut digunakan untuk menyampaikan trafik penstriman UDP (pada asasnya aliran QUIC).

*3*:

sing-box perlu dikompil dengan Go 1.21.

#### 1.4.0-rc.3

* Pembaikan dan penambahbaikan

#### 1.4.0-rc.2

* Pembaikan dan penambahbaikan

#### 1.4.0-rc.1

* Membetulkan UDP TUIC

#### 1.4.0-beta.6

* Menambah pilihan `udp_over_stream` untuk klien TUIC **1**
* Menambah pilihan `include_interface` dan `exclude_interface` untuk inbound TUN
* Pembaikan dan penambahbaikan

**1**:

Ini ialah penyesuaian [protokol UDP melalui TCP](/configuration/shared/udp-over-tcp/) untuk TUIC yang direka bagi menyediakan mod geganti UDP berasaskan aliran QUIC yang tidak disediakan oleh TUIC. Oleh sebab ini ialah protokol tambahan, anda perlu menggunakan sing-box atau program lain yang serasi dengan protokol ini sebagai pelayan.

Mod ini tidak memberikan manfaat dalam penggunaan proksi UDP biasa dan hanya patut digunakan untuk menyampaikan trafik penstriman UDP (pada asasnya aliran QUIC).

#### 1.4.0-beta.5

* Pembaikan dan penambahbaikan

#### 1.4.0-beta.4

* Klien grafik: Mengekalkan keadaan kumpulan yang dikembangkan
* Pembaikan dan penambahbaikan

#### 1.4.0-beta.3

* Pembaikan dan penambahbaikan

#### 1.4.0-beta.2

* Menambah sokongan MultiPath TCP **1**
* Menghentikan sokongan QUIC untuk Go 1.18 dan 1.19 disebabkan perubahan huluan
* Pembaikan dan penambahbaikan

*1*:

sing-box perlu dikompil dengan Go 1.21.

#### 1.4.0-beta.1

* Menambah sokongan TUIC **1**
* Menjeda tugas berulang apabila tiada rangkaian atau peranti melahu
* Pembaikan dan penambahbaikan

*1*:

Lihat [inbound TUIC](/configuration/inbound/tuic/) dan [outbound TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Pembaikan dan penambahbaikan

#### 1.3.5

* Pembaikan dan penambahbaikan
* Memperkenalkan aplikasi klien [Apple tvOS](/clients/apple/) kami **1**
* Menambah sokongan proksi mengikut aplikasi dan pencetus pemasangan atau kemas kini aplikasi untuk klien Android
* Menambah sokongan perkongsian profil untuk klien Android/iOS/macOS

**1**:

Disebabkan keperluan tvOS 17, aplikasi ini belum boleh diserahkan ke App Store buat masa ini dan hanya boleh dimuat turun melalui TestFlight.

#### 1.3.4

* Pembaikan dan penambahbaikan
* Kami kini berada di [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) dan akan sentiasa percuma! Harap maklum bahawa proses semakan yang lebih ketat dan perlahan akan melambatkan keluaran versi App Store.
* Kami telah menghasilkan versi kendiri klien macOS (Application Extension asal bergantung pada pengedaran melalui App Store). Anda boleh memuat turunnya sebagai SFM-version-universal.zip dalam artifak keluaran.

#### 1.3.3

* Pembaikan dan penambahbaikan

#### 1.3.1-rc.1

* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3.1-beta.3

* Memperkenalkan aplikasi klien [iOS baharu](/clients/apple/) dan [macOS](/clients/apple/) kami **1**
* Pembaikan dan penambahbaikan

**1**:

Pautan TestFlight dan aplikasi lama tidak lagi sah.

#### 1.3.1-beta.2

* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3.1-beta.1

* Pembaikan dan penambahbaikan

### 1.3.0

* Membetulkan pepijat dan mengemas kini kebergantungan

Perubahan penting sejak 1.2:

* Menambah sokongan [FakeIP](/configuration/dns/fakeip/) **1**
* Menambah baik pemultipleksan **2**
* Menambah sokongan [pemetaan songsang DNS](/configuration/dns#reverse_mapping)
* Menambah tindakan peraturan DNS `rewrite_ttl`
* Menambah pilihan API Clash `store_fakeip`
* Menambah sokongan berbilang rakan setara untuk outbound [WireGuard](/configuration/outbound/wireguard#peers)
* Menambah pengesanan gelung balik
* Menambah keserasian API Clash.Meta pada API Clash
* Memuat turun Yacd-meta secara lalai jika direktori `external_ui` Clash yang ditentukan kosong
* Menambah pilihan laluan dan pengepala untuk outbound HTTP
* Menjalankan semula semakan URLTest selepas perubahan rangkaian
* Membetulkan tindanan TUN `system` untuk iOS
* Membetulkan pemantau rangkaian untuk Android/iOS
* Mengemas kini protokol VLESS dan XUDP
* Membolehkan splice berfungsi dengan sistem statistik trafik seperti API Clash
* Mengurangkan penggunaan memori sambungan melahu dengan ketara
* Menambah baik penyimpanan cache DNS
* Menambah [pilihan](/configuration/dns#independent_cache) `independent_cache` untuk DNS
* Melaksanakan semula klien Shadowsocks
* Menambah sokongan pemultipleksan untuk outbound VLESS
* Menambah peraturan tembok api Windows secara automatik supaya tindanan TUN sistem berfungsi
* Membetulkan sokongan TLS 1.2 untuk klien ShadowTLS
* Menambah [pilihan](/configuration/experimental/cache-file/#cache_id) `cache_id` untuk fail cache Clash
* Membetulkan pengangkutan DNS `local` untuk Android

*1*:

Lihat [Soalan Lazim](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) untuk maklumat lanjut.

*2*:

Menambah protokol pemultipleksan baharu `h2mux` dan pilihan pemultipleksan `padding`. Lihat [Pemultipleksan](/configuration/shared/multiplex/).

#### 1.3-rc2

* Membetulkan pengangkutan DNS `local` untuk Android
* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3-rc1

* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3-beta14

* Pembaikan dan penambahbaikan

#### 1.3-beta13

* Membetulkan penyelesaian domain fakeip  **1**
* Menamatkan penggunaan penghalaan L3
* Membetulkan pepijat dan mengemas kini kebergantungan

**1**:

Jika alamat destinasi sambungan diperoleh daripada fakeip, peraturan DNS dengan pelayan jenis fakeip akan dilangkau.

#### 1.3-beta12

* Menambah peraturan tembok api Windows secara automatik supaya tindanan TUN sistem berfungsi
* Membetulkan sokongan TLS 1.2 untuk klien ShadowTLS
* Menambah [pilihan](/configuration/experimental/cache-file/#cache_id) `cache_id` untuk fail cache Clash
* Pembaikan dan penambahbaikan

#### 1.3-beta11

* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3-beta10

* Menambah baik penyalinan langsung **1**
* Menambah baik penyimpanan cache DNS
* Menambah [pilihan](/configuration/dns#independent_cache) `independent_cache` untuk DNS
* Melaksanakan semula klien Shadowsocks **2**
* Menambah sokongan pemultipleksan untuk outbound VLESS
* Menetapkan mekanisme kekalan sambungan TCP untuk sambungan TCP gVisor WireGuard
* Pembaikan dan penambahbaikan

**1**:

* Membolehkan splice berfungsi dengan sistem statistik trafik seperti API Clash
* Mengurangkan penggunaan memori sambungan melahu dengan ketara

**2**:

Meningkatkan prestasi dan mengurangkan penggunaan memori.

#### 1.3-beta9

* Menambah baik pemultipleksan **1**
* Pembaikan dan penambahbaikan

*1*:

Menambah protokol pemultipleksan baharu `h2mux` dan pilihan pemultipleksan `padding`. Lihat [Pemultipleksan](/configuration/shared/multiplex/).

#### 1.2.6

* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3-beta8

* Membetulkan tindanan TUN `system` untuk iOS
* Membetulkan pemantau rangkaian untuk Android/iOS
* Mengemas kini protokol VLESS dan XUDP **1**
* Pembaikan dan penambahbaikan

*1*:

Kemas kini XUDP dalam VLESS ini tidak serasi dengan versi terdahulu jika aliran vision didayakan.

#### 1.3-beta7

* Menambah pilihan `path` dan `headers` untuk outbound HTTP
* Menambah sokongan berbilang pengguna untuk inbound AEAD lama Shadowsocks
* Pembaikan dan penambahbaikan

#### 1.2.4

* Pembaikan dan penambahbaikan

#### 1.3-beta6

* Membetulkan penyambungan semula WireGuard
* Menjalankan semula semakan URLTest selepas perubahan rangkaian
* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3-beta5

* Menambah keserasian API Clash.Meta pada API Clash
* Memuat turun Yacd-meta secara lalai jika direktori `external_ui` Clash yang ditentukan kosong
* Menambah pilihan laluan dan pengepala untuk outbound HTTP
* Pembaikan dan penambahbaikan

#### 1.3-beta4

* Membetulkan pepijat

#### 1.3-beta2

* Memuat turun clash-dashboard jika direktori `external_ui` Clash yang ditentukan kosong
* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.3-beta1

* Menambah sokongan [pemetaan songsang DNS](/configuration/dns#reverse_mapping)
* Menambah sokongan [penghalaan L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Menambah tindakan peraturan DNS `rewrite_ttl`
* Menambah sokongan [FakeIP](/configuration/dns/fakeip/) **2**
* Menambah pilihan API Clash `store_fakeip`
* Menambah sokongan berbilang rakan setara untuk outbound [WireGuard](/configuration/outbound/wireguard#peers)
* Menambah pengesanan gelung balik

*1*:

Buat masa ini, ciri ini boleh digunakan untuk [menghalakan sambungan terus ke WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) atau menyekat sambungan pada lapisan IP.

*2*:

Lihat [Soalan Lazim](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) untuk maklumat lanjut.

#### 1.2.3

* Memperkenalkan [aplikasi klien Android baharu](/clients/android/) kami
* Menambah baik NAT destinasi domain UDP
* Mengemas kini protokol reality
* Membetulkan pengiraan TTL untuk respons DNS
* Membetulkan keserasian pengangkutan HTTP V2Ray
* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.2.2

* Menerima outbound `any` dalam peraturan DNS **1**
* Membetulkan pepijat dan mengemas kini kebergantungan

*1*:

Anda kini boleh menggunakan peraturan outbound `any` untuk memadankan pertanyaan alamat pelayan tanpa perlu mengisi semua domain pelayan dalam peraturan `domain`.

#### 1.2.1

* Memulihkan hos lalai yang tiada dalam permintaan pengangkutan HTTP V2Ray
* Mengosongkan cache DNS pada macOS apabila TUN dimulakan atau ditutup
* Membetulkan keserasian pemintasan DNS TUN dengan systemd-resolved

### 1.2.0

* Membetulkan pepijat dan mengemas kini kebergantungan

Perubahan penting sejak 1.1:

* Memperkenalkan [aplikasi klien iOS baharu](/clients/apple/) kami
* Memperkenalkan [protokol UDP melalui TCP versi 2](/configuration/shared/udp-over-tcp/)
* Menambah [pilihan platform](/configuration/inbound/tun#platform) untuk inbound TUN
* Menambah [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Menambah sokongan [pelayan VLESS](/configuration/inbound/vless/) dan [vision](/configuration/outbound/vless#flow)
* Menambah sokongan [TLS reality](/configuration/shared/tls/)
* Menambah [perkhidmatan NTP](/configuration/ntp/)
* Menambah sokongan [pelayan DNS DHCP](/configuration/dns/server/)
* Menambah sokongan [pengesahan kunci hos](/configuration/outbound/ssh/) SSH
* Menambah item peraturan DNS [query_type](/configuration/dns/rule/)
* Menambah sokongan sandaran untuk pengangkutan V2Ray
* Menambah sokongan pelayan TLS tersuai untuk pengangkutan V2Ray berasaskan HTTP
* Menambah sokongan semakan kesihatan untuk pengangkutan V2Ray berasaskan HTTP
* Menambah sokongan berbilang konfigurasi

#### 1.2-rc1

* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.2-beta10

* Menambah sokongan berbilang konfigurasi **1**
* Membetulkan pepijat dan mengemas kini kebergantungan

*1*:

Anda kini boleh menentukan parameter `--config` atau `-c` beberapa kali atau menggunakan parameter baharu `--config-directory` atau `-C` untuk memuatkan semua fail konfigurasi dalam satu direktori.

Fail konfigurasi yang dimuatkan diisih mengikut nama. Jika anda mahu mengawal urutan penggabungan, tambahkan awalan angka pada nama fail.

#### 1.1.7

* Meningkatkan kestabilan pelayan VMess
* Membetulkan masalah `auto_detect_interface` yang tersilap mengenal pasti antara muka lalai pada Windows
* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.2-beta9

* Memperkenalkan [protokol UDP melalui TCP versi 2](/configuration/shared/udp-over-tcp/)
* Menambah sokongan semakan kesihatan untuk pengangkutan V2Ray berasaskan HTTP
* Mengalih keluar had panjang short_id dalam konfigurasi TLS reality
* Membetulkan pepijat dan mengemas kini kebergantungan

#### 1.2-beta8

* Mengemas kini pustaka reality dan uTLS
* Membetulkan masalah `auto_detect_interface` yang tersilap mengenal pasti antara muka lalai pada Windows

#### 1.2-beta7

* Membetulkan isu keserasian antara subprotokol vision VLESS dengan klien Xray-core
* Meningkatkan kestabilan pelayan VMess

#### 1.2-beta6

* Memperkenalkan [aplikasi klien iOS baharu](/clients/apple/) kami
* Menambah [pilihan platform](/configuration/inbound/tun#platform) untuk inbound TUN
* Menambah sokongan pelayan TLS tersuai untuk pengangkutan V2Ray berasaskan HTTP
* Menambah arahan generate
* Mendayakan XUDP secara lalai dalam VLESS
* Mengemas kini pelayan reality
* Mengemas kini protokol vision
* Membetulkan [aliran pengguna dalam pelayan VLESS](/configuration/inbound/vless#usersflow)
* Pembaikan pepijat
* Mengemas kini kebergantungan

#### 1.2-beta5

* Menambah sokongan [pelayan VLESS](/configuration/inbound/vless/) dan [vision](/configuration/outbound/vless#flow)
* Menambah sokongan [TLS reality](/configuration/shared/tls/)
* Membetulkan padanan alamat peribadi

#### 1.1.6

* Menambah baik permintaan VMess
* Membetulkan pengalihan IPv6 pada Linux
* Membetulkan padanan GeoIP private
* Membetulkan penghuraian mesej UDP Hysteria
* Membetulkan respons CONNECT SOCKS
* Menyahdayakan perlindungan pengepala VMess jika pengangkutan didayakan
* Mengemas kini nombor versi dan nilai garam awal QUIC v2

#### 1.2-beta4

* Menambah [perkhidmatan NTP](/configuration/ntp/)
* Menambah sokongan berbilang nama pelayan dan pengguna untuk ShadowTLS
* Menambah sokongan mod ketat untuk ShadowTLS v3
* Menambah sokongan uTLS untuk ShadowTLS v3

#### 1.2-beta3

* Mengemas kini nombor versi dan nilai garam awal QUIC v2
* Membetulkan pelaksanaan ShadowTLS v3

#### 1.2-beta2

* Menambah [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Menambah sokongan sandaran untuk pengangkutan V2Ray
* Membetulkan penghuraian mesej UDP Hysteria
* Membetulkan respons CONNECT SOCKS
* Menyahdayakan perlindungan pengepala VMess jika pengangkutan didayakan

#### 1.2-beta1

* Menambah sokongan [pelayan DNS DHCP](/configuration/dns/server/)
* Menambah sokongan [pengesahan kunci hos](/configuration/outbound/ssh/) SSH
* Menambah item peraturan DNS [query_type](/configuration/dns/rule/)
* Menambah API [statistik pengguna](/configuration/experimental/v2ray-api/#statsusers) V2Ray
* Menambah API pertanyaan DNS Clash baharu
* Menambah baik permintaan VMess
* Membetulkan pengalihan IPv6 pada Linux
* Membetulkan padanan GeoIP private

#### 1.1.5

* Menambah sokongan Go 1.20
* Membetulkan nilai DF lalai inbound
* Membetulkan penghalaan auth_user untuk inbound naive
* Membetulkan pengepala gRPC lite
* Mengabaikan perbezaan huruf besar dan kecil dalam nama domain pada peraturan penghalaan

#### 1.1.4

* Membetulkan log DNS
* Membetulkan masalah penulisan pada sambungan h2 yang telah ditutup
* Membetulkan penciptaan pengangkutan DNS UDP daripada alamat IPv6 sahaja

#### 1.1.2

* Membetulkan pengesahan proksi HTTP
* Membetulkan pengenalpastian pengguna daripada sambungan paket berasaskan aliran
* Membetulkan TTL respons DNS
* Membetulkan penggantian sambungan paket
* Mengekalkan senarai pengecualian proksi sistem tanpa menimpanya
* Menambah baik log DNS

#### 1.1.1

* Membetulkan konfigurasi ACME
* Membetulkan sambungan paket VMess
* Menyembunyikan ralat penetapan DF oleh quic-go

#### 1.1

* Membetulkan penutupan cache Clash

Perubahan penting sejak 1.0:

* Menambah sokongan penggunaan bersama VPNService Android
* Menambah sokongan TUN untuk outbound WireGuard
* Menambah tindanan TUN sistem
* Menambah penapis komen untuk konfigurasi
* Menambah pilihan untuk membenarkan pengepala protokol proksi yang tidak wajib
* Menambah sokongan mod Clash dan penyimpanan kekal
* Menambah sokongan ECH TLS dan uTLS pada pilihan TLS outbound
* Menambah simple-obfs dan v2ray-plugin terbina dalam
* Menambah outbound ShadowsocksR
* Menambah outbound VLESS dan XUDP
* Tidak lagi menunggu respons jabat tangan TCP Hysteria
* Menambah sokongan mux V2Ray untuk semua inbound
* Menambah sokongan XUDP untuk VMess
* Menambah baik penulis WebSocket
* Memperkemas penulisan balik TProxy
* Membetulkan kebocoran DNS akibat tingkah laku biasa Windows semasa menyelesaikan DNS melalui berbilang antara muka
* Menambah pilihan dengar sniff_timeout
* Menambah sokongan laluan tersuai untuk TUN
* Menambah pilihan untuk menyesuaikan bait rizab WireGuard
* Memisahkan bind_address kepada IPv4 dan IPv6
* Menambah sokongan ShadowTLS v1 dan v2

#### 1.1-rc1

* Membetulkan konfigurasi TLS untuk pelayan h2
* Membetulkan ranap apabila kaedah yang tidak sah dimasukkan dalam inbound Shadowsocks berbilang pengguna
* Membetulkan fungsi mendengar UDP
* Membetulkan semakan paket tidak sah pada macOS

#### 1.1-beta18

* Mempertingkatkan perlindungan pelayan ShadowTLS daripada peninjauan aktif **1**

**1**:

Pilihan `fallback_after` telah dialih keluar.

#### 1.1-beta17

* Membetulkan pelayan ShadowTLS **1**

*1*:

Menambah pilihan [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Menambah sokongan had masa baharu x/h2
* Membetulkan penyalinan melalui paip
* Membetulkan penyahsulitan paket xplus
* Membetulkan padanan nama proses pada macOS Ventura
* Membetulkan mekanisme kekalan sambungan smux
* Membetulkan penimbal permintaan VMess
* Membetulkan pengangkutan h2c
* Membetulkan GeoIP Tor
* Membetulkan sambungan UDP untuk klien mux
* Membetulkan strategi pengangkutan DNS lalai

#### 1.1-beta16

* Menambah baik pelayan ShadowTLS
* Membetulkan strategi pengangkutan DNS lalai
* Mengemas kini uTLS kepada v1.2.0

#### 1.1-beta15

* Menambah sokongan had masa baharu x/h2
* Membetulkan sambungan UDP untuk klien mux
* Membetulkan penimbal DNS
* Membetulkan percubaan semula DNS melalui QUIC
* Membetulkan penciptaan konfigurasi TLS
* Membetulkan ALPN WebSocket
* Membetulkan GeoIP Tor

#### 1.1-beta14

* Menambah sokongan berbilang pengguna untuk inbound Hysteria **1**
* Menambah sokongan klien TLS tersuai untuk gRPC standard
* Membetulkan mekanisme kekalan sambungan smux
* Membetulkan penimbal permintaan VMess
* Membetulkan tingkah laku lalai pelayan DNS setempat
* Membetulkan pengangkutan h2c

*1*:

Medan `auth` dan `auth_str` telah digantikan dengan medan `users`.

#### 1.1-beta13

* Menambah pilihan untuk menyesuaikan bilangan pekerja bagi outbound WireGuard
* Memisahkan bind_address kepada IPv4 dan IPv6
* Memindahkan pengendalian WFP ke penghalaan ketat
* Membetulkan panik semasa menutup outbound WireGuard
* Membetulkan padanan nama proses pada macOS Ventura
* Membetulkan migrasi sambungan QUIC (sumbangan @HyNetwork)
* Membetulkan pengendalian SNI klien QUIC (sumbangan @HyNetwork)

#### 1.1-beta12

* Membetulkan konfigurasi uTLS
* Mengemas kini quic-go kepada v0.30.0
* Mengemas kini cloudflare-tls kepada go1.18.7

#### 1.1-beta11

* Menambah pilihan untuk menyesuaikan bait rizab WireGuard
* Membetulkan ShadowTLS v2
* Membetulkan pengangkutan DNS h3
* Membetulkan penyalinan melalui paip
* Membetulkan penyahsulitan paket xplus
* Membetulkan API V2Ray
* Menyembunyikan ralat ketiadaan rangkaian
* Menambah baik pengangkutan DNS setempat

#### 1.1-beta10

* Menambah pilihan dengar [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Menambah sokongan [laluan tersuai](/configuration/inbound/tun#inet4_route_address) untuk TUN **1**
* Membetulkan pemantau antara muka
* Membetulkan ruang penimbal yang diperuntukkan untuk pengepala WebSocket
* Membetulkan jabat tangan uTLS
* Membetulkan outbound SSH
* Membetulkan pengesanan ClientHello QUIC yang terpecah
* Membetulkan DF untuk Hysteria
* Membetulkan limpahan dalam naive
* Menyemak destinasi sebelum membuat sambungan UDP
* Mengemas kini uTLS kepada v1.1.5
* Mengemas kini tfo-go kepada v2.0.2
* Mengemas kini fsnotify kepada v1.6.0
* Mengemas kini grpc kepada v1.50.1

*1*:

`strict_route` pada Windows telah dialih keluar.

#### 1.0.6

* Membetulkan outbound SSH
* Membetulkan pengesanan ClientHello QUIC yang terpecah
* Membetulkan limpahan dalam naive
* Menyemak destinasi sebelum membuat sambungan UDP

#### 1.1-beta9

* Membetulkan penghalaan Windows **1**
* Menambah [API statistik V2Ray](/configuration/experimental/v2ray-api/)
* Menambah sokongan ShadowTLS v2 **2**
* Pembaikan dan penambahbaikan

**1**:

* Membetulkan kebocoran DNS akibat [tingkah laku biasa Windows semasa menyelesaikan DNS melalui berbilang antara muka](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Mengosongkan cache DNS Windows semasa permulaan dan penutupan

**2**:

Lihat [inbound ShadowTLS](/configuration/inbound/shadowtls#version) dan [outbound ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Membetulkan kebocoran semasa penutupan
* Menambah baik penulis WebSocket
* Memperkemas penulisan balik TProxy
* Memperkemas pemprosesan 4in6
* Membetulkan pemalam Shadowsocks
* Memulihkan alamat sumber yang tiada dalam sambungan pengangkutan
* Membetulkan sambungan outbound SOCKS5 dengan FQDN
* Membetulkan bacaan alamat sumber daripada grpc-go

#### 1.0.5

* Memulihkan alamat sumber yang tiada dalam sambungan pengangkutan
* Membetulkan sambungan outbound SOCKS5 dengan FQDN
* Membetulkan bacaan alamat sumber daripada grpc-go

#### 1.1-beta7

* Menambah sokongan mux V2Ray dan XUDP untuk inbound VMess
* Menambah sokongan XUDP untuk outbound VMess
* Menyahdayakan DF pada outbound direct secara lalai
* Membetulkan pepijat dalam 1.1-beta6

#### 1.1-beta6

* Menambah [outbound URLTest](/configuration/outbound/urltest/)
* Membetulkan pepijat dalam 1.1-beta5

#### 1.1-beta5

* Memaparkan tag dalam arahan version
* Mengalihkan halaman alu-aluan Clash ke antara muka luaran
* Memindahkan pelaksanaan ShadowsocksR ke Clash
* Menjadikan gVisor pilihan **1**
* Menstrukturkan semula kod untuk menggunakan miekg/dns
* Menstrukturkan semula kawalan pengikatan
* Membetulkan binaan pada go1.18
* Membetulkan store-selected Clash
* Membetulkan penutupan sambungan gRPC
* Membetulkan logik padanan peraturan port
* Membetulkan jenis proksi dalam API Clash

*1*:

Tag binaan `no_gvisor` digantikan dengan `with_gvisor`.

Tindanan TUN lalai ditukar kepada system.

#### 1.0.4

* Membetulkan penutupan sambungan gRPC
* Membetulkan logik padanan peraturan port
* Membetulkan jenis proksi dalam API Clash

#### 1.1-beta4

* Menambah [pemalam Shadowsocks](/configuration/outbound/shadowsocks#plugin) terbina dalam simple-obfs dan v2ray-plugin
* Menambah [outbound ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Menambah [outbound VLESS dan XUDP](/configuration/outbound/vless/)
* Tidak lagi menunggu respons jabat tangan TCP Hysteria
* Membetulkan klien SOCKS4
* Membetulkan inbound Hysteria
* Membetulkan penulisan serentak

#### 1.0.3

* Membetulkan klien SOCKS4
* Membetulkan inbound Hysteria
* Membetulkan penulisan serentak

#### 1.1-beta3

* Membetulkan penggunaan klien TLS tersuai dalam klien HTTP/2
* Membetulkan pepijat dalam 1.1-beta2

#### 1.1-beta2

* Menambah sokongan mod Clash dan penyimpanan kekal **1**
* Menambah sokongan ECH TLS dan uTLS pada pilihan TLS outbound **2**
* Membetulkan permintaan SOCKS4
* Membetulkan pemprosesan hasil DNS kosong

*1*:

Pertukaran mod menggunakan API Clash dan `store-selected` kini disokong. Lihat [Eksperimen](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) ialah sambungan TLS yang membolehkan klien menyulitkan bahagian pertama mesej ClientHello. Lihat [TLS#ECH](/configuration/shared/tls/#medan-ech-ech-fields).

uTLS ialah cabang “crypto/tls” yang menyediakan perlindungan terhadap pengecaman melalui cap jari ClientHello. Lihat [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Membetulkan permintaan SOCKS4
* Membetulkan pemprosesan hasil DNS kosong

#### 1.1-beta1

* Menambah sokongan penggunaan bersama VPNService Android **1**
* Menambah sokongan TUN untuk outbound WireGuard **2**
* Menambah tindanan TUN sistem **3**
* Menambah penapis komen untuk konfigurasi **4**
* Menambah pilihan untuk membenarkan pengepala protokol proksi yang tidak wajib
* Menambah sokongan penutupan sebelah sambungan untuk smux
* Menetapkan DF UDP secara lalai **5**
* Menetapkan MTU lalai TUN kepada 9000
* Mengemas kini gVisor kepada 20220905.0

*1*:

Dalam versi terdahulu, VPN Android tidak berfungsi apabila TUN didayakan.

Penggunaan TUN melalui VPN dan VPN melalui TUN kini disokong. Lihat [Inbound TUN](/configuration/inbound/tun#auto_route).

*2*:

Dalam keluaran terdahulu, sokongan outbound WireGuard bergantung pada antara muka maya gVisor yang berprestasi lebih rendah.

Dengan sokongan automatik untuk antara muka sistem, prestasinya kini setanding dengan wireguard-go.

*3*:

Ia tidak bergantung pada gVisor dan menawarkan prestasi yang lebih baik dalam sesetengah keadaan.

Keserasiannya lebih terhad dan ia mungkin tidak tersedia dalam sesetengah persekitaran.

*4*:

Fail konfigurasi JSON yang mengandungi komen kini disokong.

*5*:

Pemecahan paket UDP kini disekat secara lalai.

shadowsocks-libev, shadowsocks-rust dan quic-go juga menyahdayakan pembahagian segmen secara lalai.

Lihat [Medan Dail](/configuration/shared/dial#udp_fragment) dan [Medan Dengar](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Membetulkan padanan alamat 4in6 dalam ip_cidr
* Membetulkan ralat format aras log API Clash
* Membetulkan masalah jenis proksi tidak diketahui dalam API Clash

#### 1.0

* Membetulkan penyambungan semula WireGuard
* Membetulkan inbound naive
* Membetulkan mesej ralat format JSON
* Membetulkan pengendalian isyarat penamatan VMess
* Membetulkan ralat aliran Hysteria
* Membetulkan masalah pendengar yang ditutup apabila proxyproto gagal

#### 1.0-rc1

* Membetulkan penulisan cap masa log
* Membetulkan penulisan sifar
* Membetulkan pendailan selari dalam outbound direct
* Membetulkan penulisan UDP Trojan
* Membetulkan penghalaan DNS
* Menambah sokongan atribut untuk Geosite
* Mengemas kini dokumentasi [Medan Dail](/configuration/shared/dial/)

#### 1.0-beta3

* Menambah sokongan [inbound berantai](/configuration/shared/listen#detour)
* Menambah item peraturan process_path
* Menambah sokongan pengalihan pada macOS
* Menambah [Inbound](/configuration/inbound/shadowtls/), [Outbound](/configuration/outbound/shadowtls/) dan [Contoh](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) ShadowTLS
* Membetulkan carian pakej Android bagi pengguna selain pemilik
* Membetulkan syarat jenis socksaddr
* Membetulkan status sesi smux
* Menstrukturkan semula dokumentasi inbound dan outbound
* Pembaikan kecil

#### 1.0-beta2

* Menambah pilihan strict_route untuk [inbound TUN](/configuration/inbound/tun#strict_route)
* Menambah sokongan packetaddr untuk [outbound VMess](/configuration/outbound/vmess/#packet_encoding)
* Menambah pelaksanaan gRPC alternatif dengan prestasi yang lebih baik
* Menambah [imej Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Membetulkan penggantian destinasi berdasarkan pengesanan protokol

#### 1.0-beta1

* Keluaran pertama

##### 2022/08/26

* Membetulkan penghalaan IPv6 pada Linux
* Membetulkan bacaan mesej DNS

##### 2022/08/25

* Menggunakan zero dan bukannya auto dalam VMess jika TLS didayakan
* Menambah pilihan sandaran Trojan untuk ALPN
* Menambah baik peraturan ip_cidr
* Membetulkan format bind_address
* Membetulkan pengendalian respons termampat oleh proksi HTTP
* Membetulkan penghalaan sambungan

##### 2022/08/24

* Membetulkan pelapik naive
* Membetulkan laluan carian Unix
* Membetulkan penutupan sambungan yang tidak beroperasi secara dupleks
* Menambah sokongan EAB ACME
* Membetulkan penutupan pramatang pada Windows dan menangkap sebarang ralat
* Terjemahan awal dokumentasi ke bahasa Cina Ringkas (zh-CN)

##### 2022/08/23

* Menambah sokongan [Pengangkutan V2Ray](/configuration/shared/v2ray-transport/) untuk VMess dan Trojan
* Membenarkan permintaan HTTP biasa dalam inbound Naive (kini boleh digunakan dengan nginx)
* Menambah sokongan protokol proksi
* Membebaskan memori selepas permulaan
* Menghuraikan X-Forward-For dalam permintaan HTTP
* Mengendalikan isyarat SIGHUP

##### 2022/08/22

* Menambah tetapan strategi untuk setiap [pelayan DNS](/configuration/dns/server/)
* Menambah alamat pengikatan pada pilihan outbound

##### 2022/08/21

* Menambah [outbound Tor](/configuration/outbound/tor/)
* Menambah [outbound SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Mencuba untuk mengekstrak alamat IP daripada FQDN dalam socksaddr
* Membetulkan bacaan pakej pada Android 12
* Membetulkan penghalaan pada sesetengah peranti Android
* Menambah baik carian proses Linux
* Membetulkan penulisan permintaan pengesahan nama pengguna dan kata laluan SOCKS5
* Melangkau pengikatan sambungan ke antara muka apabila destinasi menggunakan alamat peribadi
* Menambah [sambungan sandaran Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Menambah [Inbound](/configuration/inbound/hysteria/) dan [Outbound](/configuration/outbound/hysteria/) Hysteria
* Menambah [pengeluar sijil TLS ACME](/configuration/shared/tls/)
* Membenarkan pembacaan konfigurasi daripada stdin (-c stdin)
* Mengemas kini gVisor kepada 20220815.0

##### 2022/08/18

* Membetulkan carian proses dengan tindanan lwIP
* Membetulkan ranap pada pelayan Shadowsocks
* Membetulkan ranap pada TUN Darwin
* Membetulkan penulisan log ke fail

##### 2022/08/17

* Menambah baik pengangkutan DNS tak segerak

##### 2022/08/16

* Menambah item peraturan ip_version (penghalaan/DNS)
* Menambah outbound [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Menambah sokongan peraturan uid, pengguna Android dan pakej dalam penghalaan [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Membetulkan penulisan DNS serentak

##### 2022/08/12

* Peningkatan prestasi
* Menambah pilihan UoT untuk outbound [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Menambah pilihan UoT untuk outbound [Shadowsocks](/configuration/outbound/shadowsocks/) dan sokongan UoT untuk semua inbound

##### 2022/08/10

* Menambah inbound [Naive](/configuration/inbound/naive/) dengan ciri lengkap
* Membetulkan pilihan pelayan DNS lalai [#9] (sumbangan iKirby)

##### 2022/08/09

Tiada log perubahan sebelum ini.

[#9]: https://github.com/SagerNet/sing-box/pull/9
