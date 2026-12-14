---
title: Log Perubahan
---

#### 1.15.0-beta.1

* Menambahkan dukungan untuk klien dan server IKEv2 **1**
* Meningkatkan interoperabilitas klien MASQUE **2**
* Perbaikan dan penyempurnaan

**1**:

Endpoint baru [Klien IKEv2](/configuration/endpoint/ikev2-client/) dan [Server IKEv2](/configuration/endpoint/ikev2-server/) menyediakan dukungan VPN IKEv2/IPsec. [Server DNS IKEv2](/configuration/dns/server/ikev2/) yang baru menggunakan pengaturan DNS dari server VPN.

**2**:

[Klien MASQUE](/configuration/endpoint/masque-client/) kini mendukung alamat tunnel statis dan opsi protokol baru agar kompatibel dengan lebih banyak server.

#### 1.15.0-alpha.18

* Menambahkan dukungan autentikasi ulang untuk endpoint Tailscale **1**
* Perbaikan dan penyempurnaan

**1**:

Melalui klien grafis, Dashboard, atau `sing-box api tailscale reauthenticate`, Anda kini dapat mengautentikasi ulang endpoint [Tailscale](/configuration/endpoint/tailscale/) tanpa keluar dari akun.

#### 1.14.9

* iOS/tvOS: Menolak `tun.loopback_address` pada build App Store
* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.17

* Memperbarui tailscale ke v1.106.3
* Perbaikan dan penyempurnaan

#### 1.14.8

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.16

* Perbaikan dan penyempurnaan

#### 1.14.7

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.15

* Perbaikan dan penyempurnaan

#### 1.14.6

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.14

* Menghentikan dukungan untuk go1.25 **1**
* Memperbaiki konflik antara paket klien desktop Linux dan paket CLI **2**
* Memperbarui quic-go ke v0.66.0
* Memperbarui tailscale ke v1.106.1
* Perbaikan dan penyempurnaan

**1**:

Karena kendala pemeliharaan, kompilasi sing-box 1.15.0 memerlukan setidaknya Go 1.26.11.

**2**:

Paket [klien desktop](/clients/desktop/) Linux (`SFL`) berganti nama dari `sing-box` menjadi `sfl` dan tidak lagi memasang `/usr/bin/sing-box`. Pengguna lama SFL perlu menghapus paket `sing-box` yang lama satu kali sebelum memasang paket baru. Data daemon di `/var/lib/sing-box-daemon` tetap tersimpan.

#### 1.14.5

* Memperbarui NaiveProxy ke 154.0.8037.49-2
* Memperbaiki konflik antara paket klien desktop Linux dan paket CLI **1**
* Perbaikan dan penyempurnaan

**1**:

Paket [klien desktop](/clients/desktop/) Linux (`SFL`) berganti nama dari `sing-box` menjadi `sfl` dan tidak lagi memasang `/usr/bin/sing-box`. Pengguna lama SFL perlu menghapus paket `sing-box` yang lama satu kali sebelum memasang paket baru. Data daemon di `/var/lib/sing-box-daemon` tetap tersimpan.

#### 1.15.0-alpha.13

* Perbaikan dan penyempurnaan

#### 1.14.4

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.12

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.11

* Perbaikan dan penyempurnaan

#### 1.14.3

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.10

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.9

* Memperbarui NaiveProxy ke 154.0.8037.49-2
* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.8

* Menambahkan item aturan `dns_server_address` dan `dns_search_domain` **1**
* Perbaikan dan penyempurnaan

**1**:

Mencocokkan alamat server dan domain pencarian yang diperoleh server DNS dari sistem, DHCP, atau VPN.

Lihat [Aturan Rute](/configuration/route/rule/#dns_server_address) dan [Aturan DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.7

* Menambahkan dukungan untuk klien dan server MASQUE **1**
* Menambahkan dukungan HTTP/2, HTTP/3, dan UDP untuk proksi HTTP **2**
* Menambahkan dukungan penyematan sertifikat utuh untuk TLS **3**
* Perbaikan dan penyempurnaan

**1**:

Endpoint baru [Klien MASQUE](/configuration/endpoint/masque-client/) dan [Server MASQUE](/configuration/endpoint/masque-server/) menyediakan proksi IP melalui HTTP (CONNECT-IP), dengan dukungan HTTP/1.1, HTTP/2, HTTP/3, alokasi alamat, dan pengumuman rute. Keduanya dapat menggunakan stack jaringan internal atau antarmuka TUN sistem.

**2**:

Implementasi proksi HTTP ditulis ulang untuk menambahkan dukungan HTTP/2, HTTP/3, dan proksi UDP melalui CONNECT-UDP pada inbound dan outbound HTTP.

Secara default, outbound HTTP kini menggunakan HTTP/2 dan otomatis beralih ke HTTP/1.1 jika diperlukan. Konfigurasi yang menggunakan `path` atau header `Host` tetap menggunakan HTTP/1.1. HTTP/3 dapat diaktifkan melalui opsi `version`.

Istilah “VPN MASQUE” biasanya merujuk pada CONNECT-IP, bukan pada kombinasi CONNECT dan CONNECT-UDP yang memperluas kemampuan proksi HTTP. IETF menyebut CONNECT-UDP dan CONNECT-IP secara kolektif sebagai [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Metode CONNECT tradisional untuk proksi TCP sendiri tidak termasuk protokol MASQUE.

Lihat [Inbound HTTP](/configuration/inbound/http/) dan [Outbound HTTP](/configuration/outbound/http/).

**3**:

Opsi TLS baru `certificate_sha256` dan `client_certificate_sha256` menyematkan hash SHA-256 dari keseluruhan sertifikat, melengkapi opsi penyematan kunci publik yang sudah ada.

Lihat [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.5

* Menambahkan dukungan Tailcat **1**
* Perbaikan dan penyempurnaan

**1**:

[Tailcat](https://github.com/tailscale/tailcat) adalah lapisan data Tailscale tanpa lapisan kontrolnya. Sistem ini membentuk tunnel WireGuard antartitik melalui DERP dan mendukung penembusan NAT.

Lihat [Inbound Tailcat](/configuration/inbound/tailcat/) dan [Outbound Tailcat](/configuration/outbound/tailcat/).

Layanan DERP dapat memverifikasi klien Tailcat dengan opsi baru `verify_client_inbound` dan `verify_client_key`. Lihat [Layanan DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Perbaikan dan penyempurnaan

#### 1.14.1

* Perbaikan dan penyempurnaan

#### 1.15.0-alpha.3

* Meningkatkan performa TUN secara signifikan dengan stack TCP/IP baru **1**
* Perbaikan dan penyempurnaan

**1**:

Sejak 1.15.0, sing-tun menggunakan stack TCP/IP miliknya sendiri. Performa puncak, efisiensi energi, dan penggunaan memorinya jauh lebih baik dibandingkan dengan semua implementasi sebelumnya. Hapus opsi `stack` untuk menggunakannya.

Opsi `stack` sudah usang dan akan dihapus di sing-box 1.17.0. Lihat [Migrasi](/migration/#migrasi-stack-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Mengimplementasikan seluruh fungsi `auto_redirect` di Android **1**
* Menambahkan opsi endpoint `on_demand` **2**
* Menambahkan buffer untuk penulisan ke berkas cache **3**
* Perbaikan dan penyempurnaan

**1**:

Android kini mendukung `auto_redirect` sepenuhnya melalui layanan root klien grafis atau shell root.

Lihat [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Memungkinkan pemutusan koneksi endpoint bila perlu.

Lihat [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Klien OpenVPN](/configuration/endpoint/openvpn-client/#on_demand), dan [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Lihat [Berkas Cache](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Berikut perubahan penting sejak 1.13.

* Klien iOS dan tvOS kembali tersedia di [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Menambahkan dukungan untuk klien dan server OpenVPN **2**
* Menambahkan dukungan untuk klien OpenConnect **3**
* Menambahkan dukungan protokol Snell **4**
* Menambahkan dukungan penerusan L3 dan outbound bridge **5**
* Menambahkan dukungan namespace jaringan **6**
* Memperkenalkan layanan API sing-box, Dashboard, dan kendali jarak jauh **7**
* Menambahkan perintah `api` **8**
* Menambahkan layanan USB/IP **9**
* Menambahkan layanan Hysteria Realm dan dukungan penembusan NAT untuk Hysteria2 **10**
* Menambahkan peniruan sidik jari QUIC Chrome, profil BBR, pengacakan interval perpindahan port, dan obfuskasi gecko untuk Hysteria2 **11**
* Menambahkan aksi aturan DNS `evaluate`, field pencocokan respons, dan evaluasi respons DNS secara paralel **12**
* `ip_version` dan `query_type` kini juga berlaku untuk pencarian DNS internal **13**
* Memperbaiki semantik pencocokan rule-set yang sebelumnya tidak terdefinisi **14**
* Menambahkan cache DNS optimistis **15**
* Menambahkan opsi batas waktu kueri DNS **16**
* Menambahkan server DNS mDNS dan item aturan DNS `preferred_by` **17**
* Menambahkan item aturan `source_mac_address` dan `source_hostname` **18**
* Memungkinkan penyesuaian mode DNS TUN dan mengalihkan DNS antarmuka secara default **19**
* Menambahkan opsi NAT UDP baru **20**
* Menambahkan dukungan `sniff` untuk pra-pencocokan **21**
* Menyatukan klien HTTP **22**
* Menyatukan parameter HTTP/2 dan QUIC **23**
* Menata ulang dukungan ACME agar menggunakan sistem penyedia sertifikat **24**
* Menambahkan penyedia sertifikat Cloudflare Origin CA dan Tailscale **25**
* Menambahkan pemalsuan TLS **26**
* Menambahkan mesin TLS Windows dan Apple serta mesin HTTP Apple **27**
* Menambahkan server SSH Tailscale dan dukungan Taildrop **28**
* Menambahkan dukungan JSON Schema **29**
* Menambahkan dukungan untuk beberapa tag dan `initial_path` pada rule-set **30**
* Menambahkan item `package_name_regex` untuk aturan rute, DNS, dan headless
* Menambahkan item aturan DNS `query_client_subnet` dan `query_dnssec` serta opsi aksi aturan DNS `remove_client_subnet`
* Menambahkan opsi cipher, MAC, dan algoritma pertukaran kunci untuk outbound SSH
* Menambahkan inbound cloudflared
* Menambahkan opsi TUN `include_mac_address` dan `exclude_mac_address`
* Menambahkan opsi TLS `handshake_timeout`
* Menambahkan opsi `listen_port` dan `accept_search_domain` untuk Tailscale
* Mempertahankan komentar saat memformat ulang
* Menghapus [Fitur Usang](/deprecated/) sesuai jadwal yang disepakati
* Memperkenalkan [sing-box for Desktop](/clients/desktop/) bagi pengguna Windows dan Linux **31**
* Menambahkan rilis untuk perangkat iOS yang di-jailbreak **32**
* Apple/Android/Desktop: Menambahkan pelengkapan otomatis di editor JSON, laporan daya, enkripsi ekspor laporan, dan penyempurnaan fitur pembaruan
* Menambahkan jalur rilis beta, testing, dan oldstable untuk paket Linux dan Docker **33**
* Menghentikan dukungan untuk go1.24 **34**
* Memperbarui quic-go ke v0.61.0
* Memperbarui gVisor ke 20260727.0
* Memperbarui Tailscale ke v1.102.1
* Memperbarui uTLS ke v1.8.7
* Memperbarui NaiveProxy ke v150.0.7871.63-2

**1**:

Klien platform Apple telah beralih ke akun pengembang Apple yang baru. Klien iOS dan tvOS kembali tersedia di App Store dengan nama sing-box MT. Pengguna versi App Store sebelumnya (sing-box VT) perlu memasang aplikasi baru ini.

Karena pembatasan hak akses, SFM tidak lagi tersedia di App Store macOS. Gunakan [versi mandiri](/clients/apple/#unduh-versi-mandiri-macos-download-macos-standalone-version). Profil dan pengaturan aplikasi sebelumnya tidak otomatis dipindahkan. Lihat [Migrasi](/migration/#migrasi-data-klien-mandiri-macos-migrate-the-macos-standalone-client-data).

**2**:

Endpoint baru [Klien OpenVPN](/configuration/endpoint/openvpn-client/) dan [Server OpenVPN](/configuration/endpoint/openvpn-server/) kompatibel dengan klien dan server OpenVPN standar. Keduanya mendukung mode kunci statis, cipher dan digest lama, pemeriksaan sertifikat yang kompatibel dengan OpenVPN, serta opsi untuk pengalamatan tunnel, penghitungan MSS, jendela replay, pewaktu, dan negosiasi ulang TLS. [Server DNS OpenVPN](/configuration/dns/server/openvpn/) yang baru menggunakan opsi DNS yang dikirim oleh server OpenVPN. Autentikasi klien interaktif tersedia melalui klien grafis sing-box dan [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Endpoint baru [Klien OpenConnect](/configuration/endpoint/openconnect/) mendukung server VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure, dan Juniper Network Connect. Fitur yang didukung meliputi SSO (single sign-on) untuk AnyConnect, sesi autentikasi yang sudah ada, autentikasi Bearer OIDC, kompresi AnyConnect, dan pemeriksaan host Fortinet melalui [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). [Server DNS OpenConnect](/configuration/dns/server/openconnect/) yang baru menggunakan resolver split-DNS yang dikirim oleh server. Autentikasi interaktif tersedia melalui klien grafis sing-box dan [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge beranggapan bahwa dengan menutup kode sumber dan membatasi penyebarannya, [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) dapat tetap tersamarkan. Namun, pada 2026 hal itu sudah mustahil. Snell masih memiliki keunggulan yang tidak dimiliki protokol lain dengan lalu lintas acak, seperti dukungan multipleksing dengan semantik TCP yang lengkap dan karakteristik lalu lintas yang beragam. Karena itu, untuk menghindari pengulangan pekerjaan yang sudah ada, kami [mengimplementasikannya dalam Go](https://github.com/SagerNet/sing-snell) dengan semua fitur kecuali proksi QUIC v5. Perilakunya sedekat mungkin dengan implementasi resmi dan performanya setidaknya setara.

Lihat [Inbound Snell](/configuration/inbound/snell/) dan [Outbound Snell](/configuration/outbound/snell/).

**5**:

Sebagai kelanjutan dari dukungan proksi ICMP yang diperkenalkan di sing-box 1.13.0, lalu lintas TCP dan UDP dari inbound L3 (TUN, WireGuard, dan Tailscale) kini dapat diteruskan langsung di L3 ke endpoint WireGuard dan Tailscale tanpa konversi dari L3 ke L4.

Outbound baru [`bridge`](/configuration/outbound/bridge/) adalah padanan `direct` di L3. Outbound ini meneruskan lalu lintas L3 (TCP, UDP, dan ICMP) dari TUN atau endpoint L3 lainnya langsung ke luar melalui antarmuka jaringan. Fitur ini memerlukan hak akses khusus dan didukung di Linux, macOS, Windows (melalui WinDivert), Android dengan akses root, dan iOS yang di-jailbreak. Fitur ini juga dapat digunakan dengan item aturan rute [`preferred_by`](/configuration/route/rule/#preferred_by).

Lihat [Pra-pencocokan](/configuration/shared/pre-match/).

**6**:

Opsi baru [`network_namespaces`](/configuration/network-namespace/) mendefinisikan namespace jaringan Linux untuk inbound dan outbound. Namespace dirujuk berdasarkan tag melalui field [`netns`](/configuration/inbound/tun/#netns) yang baru pada tun serta field `netns` yang sudah ada di [Listen](/configuration/shared/listen/#netns) dan [Dial](/configuration/shared/dial/#netns).

Tipe [`unshare`](/configuration/network-namespace/unshare/) membuat namespace saat startup tanpa memerlukan hak akses root. sing-box yang berjalan tanpa root dapat menyediakan tun (termasuk `auto_route` dan `auto_redirect`) di dalam namespace yang dapat dimasuki dengan `nsenter`.

**7**:

[Layanan API sing-box](/configuration/service/api/) yang baru adalah server gRPC untuk memantau dan mengendalikan instans sing-box yang sedang berjalan. Layanan ini menyediakan antarmuka yang sama dengan yang digunakan klien grafis secara lokal, mencakup status layanan, log, grup outbound (pemilihan dan pengujian URL), mode Clash, pelacakan koneksi, serta alat seperti uji kualitas jaringan, uji STUN, dan operasi Tailscale. Dengan opsi [`dashboard`](/configuration/service/api/#dashboard), layanan ini juga dapat mengunduh, memperbarui, dan menyajikan [sing-box-dashboard](/configuration/service/api/#dashboard) secara langsung melalui listener-nya.

Klien grafis dapat mengendalikan instans sing-box jarak jauh yang menjalankan layanan API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) adalah klien web baru untuk layanan API dengan pengalaman penggunaan yang hampir sama dengan klien grafis. Instans publik tersedia di <http://sing-box-dashboard.sagernet.org> (alamat singkat dash.sing-box.app).

**8**:

Perintah baru `sing-box api` merupakan klien CLI untuk [layanan API](/configuration/service/api/) yang menyediakan operasi yang sama seperti pada klien grafis dan Dashboard.

**9**:

Layanan baru [Server USB/IP](/configuration/service/usbip-server/) dan [Klien USB/IP](/configuration/service/usbip-client/) mengekspor dan mengimpor perangkat USB melalui protokol [USB/IP](https://usbip.sourceforge.net/). Keduanya dibangun di atas [sing-usbip](https://github.com/SagerNet/sing-usbip), yang menambahkan dukungan hotplug dan tetap kompatibel dengan USB/IP standar. Ekspor perangkat lokal yang dipilih dalam konfigurasi (`provider: default`) dijalankan melalui CLI di Linux, Windows, dan macOS serta memerlukan hak akses yang lebih tinggi. Di macOS, diperlukan juga build CGO dan System Integrity Protection harus dinonaktifkan. Dengan `provider: dynamic`, klien grafis atau [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) menyediakan perangkat saat program berjalan melalui layanan API.

**10**:

[Layanan Hysteria Realm](/configuration/service/hysteria-realm/) yang baru mempertemukan klien dan server Hysteria2 untuk menembus NAT. Server Hysteria2 di balik NAT mendaftarkan diri ke realm melalui field inbound baru [`realm`](/configuration/inbound/hysteria2/#realm), lalu klien terhubung ke server melalui realm dengan field outbound baru [`realm`](/configuration/outbound/hysteria2/#realm). [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) membatasi koneksi realm ke satu versi IP, sedangkan [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mempertahankan pemetaan port UDP di gateway lokal melalui UPnP atau NAT-PMP.

**11**:

Secara default, koneksi klien Hysteria2 kini meniru handshake QUIC Chrome sehingga lalu lintas lebih sulit dikenali dari sidik jari handshake. Karena Chrome tidak menyatakan dukungan untuk Ed25519, handshake dengan server yang menggunakan sertifikat Ed25519 akan gagal. Lihat [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Pembaruan ini juga menambahkan [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max), serta `gecko` sebagai jenis obfuskasi lalu lintas QUIC baru selain `salamander`. Nilai [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) dan [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) dapat dikonfigurasi.

**12**:

Field pencocokan respons ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), dan [`response_extra`](/configuration/dns/rule/#response_extra)) mencocokkan respons DNS yang telah dievaluasi. Field baru [`match_response`](/configuration/dns/rule/#match_response) mengatur kapan pencocokan ini berlaku. Nilainya diisi oleh aksi aturan DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) sebelumnya. Aksi [`respond`](/configuration/dns/rule_action/#respond) juga dapat langsung mengembalikan respons yang telah dievaluasi.

`evaluate` dapat menetapkan `tag` untuk setiap respons sehingga beberapa respons yang telah dievaluasi dapat tersedia sekaligus dan dipilih melalui aturan `match_response` bertag. Field baru [`race`](/configuration/dns/rule_action/#race) memungkinkan aturan yang bergantung pada respons bersaing secara paralel. Aturan pertama yang cocok akan diterapkan dan kueri lainnya dibatalkan. Opsi `speculative` dapat memulai kueri `evaluate` dan `route` selagi aturan yang bersaing masih menunggu hasil.

Dengan perubahan ini, field filter alamat lama (`ip_cidr` dan `ip_is_private` tanpa `match_response`) dalam aturan DNS, opsi aksi aturan DNS lama `strategy`, dan item aturan DNS lama `rule_set_ip_cidr_accept_empty` menjadi usang. Ketiganya akan dihapus di sing-box 1.16.0. Lihat [Migrasi](/migration/#migrasi-field-filter-alamat-ke-pencocokan-respons-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` dan `query_type` dalam aturan DNS beserta `query_type` dalam rule-set yang dirujuk kini berlaku pada setiap evaluasi aturan DNS, termasuk pencocokan dari resolusi domain internal yang tidak menargetkan server DNS tertentu (misalnya, aksi aturan rute `resolve` tanpa pengaturan `server`). Penggunaan field tersebut bersama field DNS lama yang dinyatakan usang pada poin **12** dalam konfigurasi DNS yang sama tidak lagi didukung dan akan ditolak saat startup. Lihat [Migrasi](/migration/#perubahan-perilaku-ip_version-dan-query_type-dalam-aturan-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Pencocokan rule-set selama ini dijelaskan sebagai pencocokan gabungan. Field aturan dalam rule-set dianggap menyatu dengan aturan yang merujuknya. Namun, penjelasan ini hanya masuk akal jika rule-set berisi satu aturan `default` tanpa `invert`. Pencocokan gabungan kini terbatas pada kasus tersebut. Rule-set lain yang dirujuk diperlakukan sebagai `other field`, yang cocok jika salah satu aturannya cocok secara mandiri. Dalam kasus yang diperbaiki ini, perilaku sebelumnya praktis tidak terdefinisi, bertentangan dengan intuisi, dan sulit dipahami. Karena itu, kami menilai perubahan ini tetap menjaga kompatibilitas, kecuali untuk konfigurasi yang berjalan tanpa diketahui alasannya oleh pembuatnya.

**15**:

Cache DNS optimistis langsung mengembalikan respons tersimpan yang sudah kedaluwarsa sambil memperbaruinya di latar belakang sehingga mengurangi latensi ekstrem pada kueri berulang. Aktifkan fitur ini melalui [`optimistic`](/configuration/dns/#optimistic) di opsi DNS. Cache dapat dipertahankan saat program dimulai ulang dengan opsi berkas cache baru [`store_dns`](/configuration/experimental/cache-file/#store_dns). Field [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) juga tersedia per kueri pada aksi aturan DNS dan aksi aturan rute `resolve`.

Dengan perubahan ini, opsi DNS `independent_cache` dan opsi berkas cache `store_rdrc` (digantikan oleh `store_dns`) menjadi usang. Keduanya akan dihapus di sing-box 1.16.0. Lihat [Migrasi](/migration/#migrasi-cache-dns-independen-migrate-independent-dns-cache).

**16**:

Menambahkan [`dns.timeout`](/configuration/dns/#timeout) yang dapat ditimpa per kueri melalui [aksi aturan DNS](/configuration/dns/rule_action/#timeout) dan [aksi aturan rute `resolve`](/configuration/route/rule_action/#timeout), serta field `timeout` pada [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

[Server DNS mDNS](/configuration/dns/server/mdns/) yang baru mengirim kueri melalui multicast di jaringan lokal. [Server DNS lokal](/configuration/dns/server/local/) default juga menangani resolusi `*.local.` dan zona pencarian balik untuk alamat link-local IPv4/IPv6. Opsi baru [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) menjawab kueri nama host berlabel tunggal menggunakan [resolver tetangga](/configuration/shared/neighbor/).

Item aturan DNS baru [`preferred_by`](/configuration/dns/rule/#preferred_by) mencocokkan domain yang dianggap sebagai nama pilihan oleh server DNS yang tercantum. Tipe server yang didukung adalah `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect`, dan `resolved`.

**18**:

Item aturan baru untuk mencocokkan perangkat LAN berdasarkan alamat MAC dan nama host melalui [resolusi tetangga](/configuration/shared/neighbor/). Didukung di Linux dan macOS serta di klien grafis untuk Android dan macOS.

Lihat [Aturan Rute](/configuration/route/rule/#source_mac_address) dan [Aturan DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Menambahkan [`dns_mode`](/configuration/inbound/tun/#dns_mode) dan [`dns_address`](/configuration/inbound/tun/#dns_address) pada inbound TUN. Mode default `hijack` kini mengatur DNS antarmuka bawaan platform (`systemd-resolved` di Linux, DNS per antarmuka di Windows dan Apple) dan menerapkan pengalihan DNS di tingkat platform (aturan `iproute2` di Linux, DNAT nftables saat `auto_redirect` aktif, dan filter WFP di Windows saat `strict_route` aktif).

**20**:

Field baru [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping), dan [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) untuk [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) mengatur perilaku pemetaan dan pemfilteran NAT serta jumlah maksimum sesi NAT UDP untuk inbound TUN dan TProxy serta endpoint WireGuard.

**21**:

Aksi `sniff` kini berfungsi pada pra-pencocokan koneksi UDP.

Lihat [Pra-pencocokan](/configuration/shared/pre-match/#sniff).

**22**:

Opsi tingkat atas baru [`http_clients`](/configuration/shared/http-client/) mendefinisikan klien HTTP yang dapat digunakan kembali (mesin, versi, dialer, TLS, serta parameter HTTP/2 dan QUIC). Komponen yang mengirim permintaan HTTP keluar—rule-set jarak jauh, penyedia sertifikat ACME dan Cloudflare Origin CA, serta `verify_client_url` DERP—kini menerima objek klien HTTP inline atau tag entri `http_clients` sebagai pengganti field dial dan TLS yang sebelumnya didefinisikan langsung di setiap komponen.

[`route.default_http_client`](/configuration/route/#default_http_client) memilih klien default untuk rule-set jarak jauh. Mekanisme cadangan lama yang menggunakan outbound default ketika `http_clients` sepenuhnya kosong sudah usang dan akan dihapus di sing-box 1.16.0 bersama opsi lama `download_detour` untuk rule-set jarak jauh.

**23**:

Parameter [HTTP/2](/configuration/shared/http2/) dan [QUIC](/configuration/shared/quic/) kini digunakan bersama oleh outbound berbasis QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) dan klien HTTP yang menjalankan HTTP/2 atau HTTP/3.

Dengan perubahan ini, field penyetelan Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client`, dan `disable_mtu_discovery` menjadi usang dan akan dihapus di sing-box 1.16.0.

**24**:

Opsi ACME inline di TLS sudah usang dan digantikan oleh sistem [penyedia sertifikat](/configuration/shared/certificate-provider/) yang dirujuk melalui field TLS baru [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Penyedia [ACME](/configuration/shared/certificate-provider/acme/) menambahkan opsi `account_key`, `key_type`, `profile` (termasuk sertifikat alamat IP), dan `http_client`. Penyedia [tantangan DNS-01](/configuration/shared/dns01_challenge/) kini memiliki opsi `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers`, dan `override_domain`. Lihat [Migrasi](/migration/#migrasi-acme-inline-ke-penyedia-sertifikat-migrate-inline-acme-to-certificate-provider).

**25**:

Lihat [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) dan [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Menambahkan field TLS outbound [`spoof`](/configuration/shared/tls/#spoof) dan [`spoof_method`](/configuration/shared/tls/#spoof_method) serta field aksi aturan rute [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) dan [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Saat fitur ini aktif, ClientHello palsu berisi SNI yang diizinkan dikirim sebelum handshake sebenarnya untuk mengelabui perangkat perantara yang memfilter SNI. Fitur ini memerlukan `CAP_NET_RAW` + `CAP_NET_ADMIN` atau akses root di Linux dan macOS, serta hak Administrator di Windows (ARM64 tidak didukung).

**27**:

Nilai baru `windows` untuk [`engine`](/configuration/shared/tls/#engine) TLS outbound mengarahkan handshake TLS melalui Schannel menggunakan SSPI di Windows build 17763 atau yang lebih baru.

Nilai baru `apple` untuk `engine` TLS outbound mengarahkan handshake TLS melalui `Network.framework`. Nilai baru `apple` untuk [`engine` klien HTTP](/configuration/shared/http-client/#engine) mengarahkan permintaan HTTP melalui `NSURLSession`.

**28**:

Field baru [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) menjalankan server SSH Tailscale di port 22 pada tailnet. Akses dikendalikan melalui ACL SSH di konsol admin Tailscale.

Endpoint [Tailscale](/configuration/endpoint/tailscale/) kini juga mendukung [Taildrop](https://tailscale.com/kb/1106/taildrop). Berkas yang diterima disimpan di direktori yang diatur melalui [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Anda dapat mengirim dan mengelola berkas melalui klien grafis, Dashboard, atau perintah `sing-box api`.

**29**:

sing-box kini menyediakan [JSON Schema](/configuration/schema/) untuk konfigurasinya sehingga editor yang kompatibel dapat menyediakan pelengkapan otomatis dan validasi. Anda dapat memilih skema yang diterbitkan bersama dokumentasi melalui field tingkat atas baru `$schema`. Perintah baru `sing-box schema` menghasilkan skema yang sesuai dengan berkas biner saat ini beserta build tag-nya.

**30**:

Field [`tag`](/configuration/rule-set/#tag) pada rule-set kini menerima daftar tag untuk mendefinisikan beberapa rule-set dengan opsi lain yang sama sekaligus. Placeholder `{tag}` di `path` atau `url` diganti dengan masing-masing tag. Opsi baru [`initial_path`](/configuration/rule-set/#initial_path) menyediakan konten awal untuk rule-set jarak jauh.

**31**:

Klien baru [sing-box for Desktop](/clients/desktop/) memberikan pengalaman yang setara dengan klien grafis standar sing-box lainnya. Klien ini tersedia untuk Windows 10+ (x64 / x86 / arm64) dan Linux (x64 / arm64 / armv7l) melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Build jailbreak baru untuk klien iOS [sing-box for Apple](/clients/apple/) tersedia dalam format `.deb` bagi pengguna jailbreak rootless di iOS 15.0+ melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Berbeda dengan build App Store dan TestFlight, build ini dapat menjalankan [server SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) di perangkat dan mendukung [pencocokan proses](/configuration/route/rule/#process_name) dalam aturan rute dan DNS.

**33**:

Paket Linux dan image Docker kini diterbitkan melalui empat jalur, yaitu `sing-box` / `latest` (rilis stabil), `sing-box-beta` / `latest-beta` (prarilis stabil), `sing-box-testing` / `latest-testing` (cabang pengujian), dan `sing-box-oldstable` / `latest-oldstable` (cabang stabil sebelumnya).

**34**:

Karena kendala pemeliharaan, kompilasi sing-box 1.14.0 memerlukan setidaknya Go 1.25.

#### 1.14.0-rc.5

* Perbaikan dan penyempurnaan

#### 1.13.21

* Perbaikan dan penyempurnaan

#### 1.14.0-rc.4

* Perbaikan dan penyempurnaan

#### 1.13.20

* Perbaikan dan penyempurnaan

#### 1.14.0-rc.2

* Memigrasikan klien platform Apple ke akun pengembang Apple yang baru **1**
* Perbaikan dan penyempurnaan

**1**:

Pada klien mandiri macOS, profil dan pengaturan lama tidak dipindahkan secara otomatis. Lihat [Migrasi](/migration/#migrasi-data-klien-mandiri-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Perbaikan dan penyempurnaan

#### 1.13.19

* Perbaikan dan penyempurnaan

#### 1.14.0-beta.16

* Perbaikan dan penyempurnaan

#### 1.14.0-beta.15

* Menambahkan perintah `api` **1**
* Menambahkan dukungan Taildrop **2**
* Menambahkan opsi `listen_port` ke endpoint Tailscale
* Perbaikan dan penyempurnaan

**1**:

Perintah baru `sing-box api` merupakan klien CLI untuk [layanan API](/configuration/service/api/) yang menyediakan operasi yang sama seperti pada klien grafis dan Dashboard.

**2**:

Endpoint [Tailscale](/configuration/endpoint/tailscale/) kini mendukung [Taildrop](https://tailscale.com/kb/1106/taildrop), fitur berbagi berkas Tailscale. Berkas yang diterima disimpan di direktori yang diatur melalui opsi baru [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (secara default `Taildrop`). Anda dapat mengirim dan mengelola berkas melalui klien grafis, Dashboard, atau perintah baru `sing-box api`.

#### 1.14.0-beta.14

* Perbaikan dan penyempurnaan

#### 1.13.18

* Memperbarui naiveproxy ke v150.0.7871.63-1
* Perbaikan dan penyempurnaan

#### 1.14.0-beta.10

* Perbaikan dan penyempurnaan

#### 1.14.0-beta.7

* Menambahkan peniruan sidik jari QUIC Chrome untuk Hysteria2 **1**
* Memperbarui quic-go ke v0.61.0
* Memperbarui tailscale ke v1.102.1
* Memperbarui gvisor ke 20260727.0
* Perbaikan dan penyempurnaan

**1**:

Secara default, koneksi klien Hysteria2 kini meniru handshake QUIC Chrome sehingga lalu lintas lebih sulit dikenali dari sidik jari handshake. Karena Chrome tidak menyatakan dukungan untuk Ed25519, handshake dengan server yang menggunakan sertifikat Ed25519 akan gagal. Lihat [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Menghapus metadata klien dari permintaan AnyTLS secara default **1**
* Memperbarui naiveproxy ke v150.0.7871.63-1
* Perbaikan dan penyempurnaan

**1**:

Kami menemukan bahwa implementasi klien AnyTLS mengunggah metadata yang **tidak digunakan oleh server sumber terbuka**. Ada pula laporan bahwa sejumlah vendor menggunakannya untuk membuat profil pengguna dan melakukan diskriminasi. Kini kami mengosongkan metadata ini secara default dan memungkinkan Anda menyesuaikannya. Lihat [Metadata klien AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Menghapus metadata klien dari permintaan AnyTLS secara default **1**
* Perbaikan dan penyempurnaan

**1**:

Kami menemukan bahwa implementasi klien AnyTLS mengunggah metadata yang **tidak digunakan oleh server sumber terbuka**. Ada pula laporan bahwa sejumlah vendor menggunakannya untuk membuat profil pengguna dan melakukan diskriminasi. Kini kami mengosongkan metadata ini secara default dan memungkinkan Anda menyesuaikannya. Lihat [Metadata klien AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Perbaikan dan penyempurnaan

#### 1.13.15

* Perbaikan dan penyempurnaan

#### 1.14.0-beta.2

* Menambahkan dukungan [JSON Schema](/configuration/schema/) **1**
* Perbaikan dan penyempurnaan

**1**:

sing-box kini menyediakan JSON Schema untuk konfigurasinya sehingga editor yang kompatibel dapat menyediakan pelengkapan otomatis dan validasi. Anda dapat memilih skema yang diterbitkan bersama dokumentasi melalui field tingkat atas baru `$schema`. Perintah baru `sing-box schema` menghasilkan skema yang sesuai dengan berkas biner saat ini beserta build tag-nya.

Kami juga menyempurnakan editor JSON di klien grafis untuk macOS, Android, Windows, dan Linux serta menambahkan dukungan pelengkapan otomatis berbasis skema.

#### 1.14.0-beta.1

* Memperbaiki semantik pencocokan rule-set yang sebelumnya tidak terdefinisi **1**
* Menambahkan dukungan evaluasi respons DNS secara paralel **2**
* Perbaikan dan penyempurnaan

**1**:

Pencocokan rule-set selama ini dijelaskan sebagai pencocokan gabungan. Field aturan dalam rule-set dianggap menyatu dengan aturan yang merujuknya. Namun, penjelasan ini hanya masuk akal jika rule-set berisi satu aturan `default` tanpa `invert`. Pencocokan gabungan kini terbatas pada kasus tersebut. Rule-set lain yang dirujuk diperlakukan sebagai `other field`, yang cocok jika salah satu aturannya cocok secara mandiri. Dalam kasus yang diperbaiki ini, perilaku sebelumnya praktis tidak terdefinisi, bertentangan dengan intuisi, dan sulit dipahami. Karena itu, kami menilai perubahan ini tetap menjaga kompatibilitas, kecuali untuk konfigurasi yang berjalan tanpa diketahui alasannya oleh pembuatnya.

**2**:

Aksi [`evaluate`](/configuration/dns/rule_action/#evaluate) kini dapat menetapkan `tag` untuk setiap respons sehingga beberapa respons yang telah dievaluasi dapat tersedia sekaligus dan dipilih melalui aturan [`match_response`](/configuration/dns/rule/#match_response) bertag. Field baru [`race`](/configuration/dns/rule_action/#race) memungkinkan aturan yang bergantung pada respons bersaing secara paralel. Aturan pertama yang cocok akan diterapkan dan kueri lainnya dibatalkan. Opsi baru `speculative` dapat memulai kueri `evaluate` dan `route` selagi aturan yang bersaing masih menunggu hasil. Ini mengurangi latensi, meski sebagian kueri mungkin tidak terpakai.

#### 1.14.0-alpha.50

* Meningkatkan interoperabilitas OpenVPN **1**
* Meningkatkan interoperabilitas OpenConnect **2**
* Menambahkan dukungan pemeriksaan host Fortinet **3**
* Perbaikan dan penyempurnaan

**1**:

Klien dan server OpenVPN kini kompatibel dengan lebih banyak sistem yang sudah digunakan berkat mode kunci statis, tambahan cipher dan digest lama, serta pemeriksaan tujuan sertifikat, penggunaan kunci, penggunaan kunci yang diperluas, dan profil sertifikat yang kompatibel dengan OpenVPN. Keduanya juga mendukung lebih banyak opsi OpenVPN untuk pengalamatan tunnel, penghitungan MSS, jendela replay, pewaktu, dan negosiasi ulang TLS. [Server DNS OpenVPN](/configuration/dns/server/openvpn/) yang baru dapat menggunakan opsi DNS modern maupun lama yang dikirim oleh server OpenVPN, dan server sing-box dapat mengirim kedua bentuk opsi tersebut.

**2**:

Klien OpenConnect kini mendukung sesi autentikasi yang sudah ada, autentikasi Bearer OIDC, field tambahan untuk platform dan identitas seluler AnyConnect, kompresi AnyConnect, serta pengaturan MTU, DPD, waktu penyambungan ulang, keepalive TCP, kepercayaan TLS, dan penyematan sertifikat. [Server DNS OpenConnect](/configuration/dns/server/openconnect/) yang baru dapat menggunakan resolver split-DNS yang dikirim oleh server serta resolver umum dari server jika opsi tersebut diaktifkan.

**3**:

Endpoint [Klien OpenConnect](/configuration/endpoint/openconnect/) kini dapat mengirim hasil pemeriksaan host Fortinet menggunakan opsi baru [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Menambahkan dukungan SSO untuk AnyConnect **1**
* Menambahkan dukungan Linux untuk [aplikasi klien desktop](/clients/desktop/) **2**
* Perbaikan dan penyempurnaan

**1**:

Endpoint [Klien OpenConnect](/configuration/endpoint/openconnect/) kini mendukung autentikasi SSO (single sign-on) untuk server Cisco AnyConnect melalui klien grafis sing-box.

**2**:

Klien [sing-box for Desktop](/clients/desktop/) kini tersedia untuk Linux (x64 / arm64 / armv7l) melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Menambahkan dukungan untuk klien dan server OpenVPN **1**
* Menambahkan dukungan untuk klien OpenConnect **2**
* Perbaikan dan penyempurnaan

**1**:

Endpoint baru [Klien OpenVPN](/configuration/endpoint/openvpn-client/) dan [Server OpenVPN](/configuration/endpoint/openvpn-server/) kompatibel dengan klien dan server OpenVPN standar. Autentikasi klien interaktif tersedia melalui klien grafis sing-box dan [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Endpoint baru [Klien OpenConnect](/configuration/endpoint/openconnect/) mendukung server VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure, dan Juniper Network Connect. Autentikasi interaktif tersedia melalui klien grafis sing-box dan [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Menambahkan dukungan untuk beberapa tag pada rule-set **1**
* Menambahkan opsi NAT UDP baru **2**
* Perbaikan dan penyempurnaan

**1**:

Field [`tag`](/configuration/rule-set/#tag) pada rule-set kini menerima daftar tag untuk mendefinisikan beberapa rule-set dengan opsi lain yang sama sekaligus. Placeholder `{tag}` di `path` atau `url` diganti dengan masing-masing tag.

**2**:

Field baru [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping), dan [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) untuk [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) mengatur perilaku pemetaan dan pemfilteran NAT serta jumlah maksimum sesi NAT UDP untuk inbound TUN dan TProxy serta endpoint WireGuard.

#### 1.14.0-alpha.45

* Menyempurnakan aplikasi klien Windows **1**
* Perbaikan dan penyempurnaan

**1**:

[Klien Windows](/clients/desktop/) kini dilengkapi fitur pembaruan, dukungan fitur berbagi bawaan Windows untuk profil sing-box dan berkas JSON, serta perbaikan terminal SSH Tailscale. [Server SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) di klien grafis kini dapat membuka sesi untuk pengguna lokal mana pun. Pada klien baris perintah, sesi tetap terbatas pada pengguna yang menjalankan sing-box. Selain itu, konfigurasi yang menggunakan hak akses di luar keperluan jaringan kini ditolak secara default. Mode tidak aman tersedia untuk mengizinkannya.

#### 1.14.0-alpha.44

* Memperkenalkan [aplikasi klien Windows baru](/clients/desktop/) kami **1**
* Perbaikan dan penyempurnaan

**1**:

[Klien Windows](/clients/desktop/) baru memberikan pengalaman yang setara dengan klien grafis standar sing-box lainnya. Klien ini tersedia untuk Windows 10+ (x64 / x86 / arm64) dalam bentuk penginstal di [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Menambahkan dukungan namespace jaringan **1**
* Perbaikan dan penyempurnaan

**1**:

Opsi baru [`network_namespaces`](/configuration/network-namespace/) mendefinisikan namespace jaringan Linux untuk inbound dan outbound. Namespace dirujuk berdasarkan tag melalui field [`netns`](/configuration/inbound/tun/#netns) yang baru pada tun serta field `netns` yang sudah ada di [Listen](/configuration/shared/listen/#netns) dan [Dial](/configuration/shared/dial/#netns).

Tipe [`unshare`](/configuration/network-namespace/unshare/) membuat namespace saat startup tanpa memerlukan hak akses root. sing-box yang berjalan tanpa root dapat menyediakan tun (termasuk `auto_route` dan `auto_redirect`) di dalam namespace yang dapat dimasuki dengan `nsenter`.

#### 1.14.0-alpha.42

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.41

* Menambahkan dukungan bridge untuk Windows **1**
* Menambahkan dukungan `preferred_by` untuk bridge **2**
* Menambahkan pembatasan versi IP untuk realm Hysteria2 **3**
* Menambahkan pemetaan port untuk realm Hysteria2 **4**
* Perbaikan dan penyempurnaan

**1**:

Outbound [`bridge`](/configuration/outbound/bridge/) kini didukung di Windows melalui WinDivert dan memerlukan hak Administrator.

**2**:

Outbound [`bridge`](/configuration/outbound/bridge/) kini dapat digunakan dengan item aturan rute [`preferred_by`](/configuration/route/rule/#preferred_by). Sebaiknya gunakan `preferred_by` sebagai syarat dalam aturan `route` karena item ini hanya cocok saat [pra-pencocokan](/configuration/shared/pre-match/) dan mengecualikan alamat lokal yang tidak dapat dirutekan.

**3**:

Field inbound dan outbound baru [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) membatasi koneksi realm (STUN, hole punching, dan jalur QUIC yang dihasilkan) ke satu versi IP.

**4**:

Field inbound dan outbound baru [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mempertahankan pemetaan port UDP di gateway lokal melalui UPnP atau NAT-PMP sehingga hole punching lebih andal di balik gateway yang mendukungnya.

#### 1.14.0-alpha.40

* Menambahkan outbound bridge **1**
* Perbaikan dan penyempurnaan

**1**:

Outbound baru `bridge` adalah padanan `direct` di L3. Outbound ini meneruskan lalu lintas L3 (TCP, UDP, dan ICMP) dari TUN atau endpoint L3 lainnya langsung ke luar melalui antarmuka jaringan tanpa konversi dari L3 ke L4. Fitur ini memerlukan hak akses khusus dan didukung di Linux, macOS, Android dengan akses root, dan iOS yang di-jailbreak.

Lihat [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Menambahkan dukungan penerusan L3 **1**
* Perbaikan dan penyempurnaan

**1**:

Sebagai kelanjutan dari dukungan proksi ICMP yang diperkenalkan di sing-box 1.13.0, lalu lintas TCP dan UDP dari inbound L3 (TUN, WireGuard, dan Tailscale) kini dapat diteruskan langsung di L3 ke endpoint WireGuard dan Tailscale tanpa konversi dari L3 ke L4.

Lihat [Pra-pencocokan](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Menambahkan dukungan protokol Snell **1**
* Perbaikan dan penyempurnaan

**1**:

Surge beranggapan bahwa dengan menutup kode sumber dan membatasi penyebarannya, [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) dapat tetap tersamarkan. Namun, pada 2026 hal itu sudah mustahil. Snell masih memiliki keunggulan yang tidak dimiliki protokol lain dengan lalu lintas acak, seperti dukungan multipleksing dengan semantik TCP yang lengkap dan karakteristik lalu lintas yang beragam. Karena itu, untuk menghindari pengulangan pekerjaan yang sudah ada, kami [mengimplementasikannya dalam Go](https://github.com/SagerNet/sing-snell) dengan semua fitur kecuali proksi QUIC v5. Perilakunya sedekat mungkin dengan implementasi resmi dan performanya setidaknya setara.

Lihat [Inbound Snell](/configuration/inbound/snell/) dan [Outbound Snell](/configuration/outbound/snell/).

#### 1.13.14

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.33

* Menambahkan rilis untuk perangkat iOS yang di-jailbreak **1**
* Perbaikan dan penyempurnaan

**1**:

Build jailbreak baru untuk klien iOS [sing-box for Apple](/clients/apple/) tersedia dalam format `.deb` bagi pengguna jailbreak rootless di iOS 15.0+ melalui [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Berbeda dengan build App Store dan TestFlight, build ini dapat menjalankan [server SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) di perangkat dan mendukung [pencocokan proses](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`, dan sebagainya) dalam aturan rute dan DNS.

#### 1.14.0-alpha.32

* Menambahkan dukungan dashboard untuk layanan API **1**
* Menambahkan layanan USB/IP **2**
* Perbaikan dan penyempurnaan

**1**:

[Layanan API sing-box](/configuration/service/api/) kini dapat mengunduh, memperbarui, dan menyajikan [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) secara langsung melalui listener-nya dengan pengaturan melalui opsi baru [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Layanan baru [Server USB/IP](/configuration/service/usbip-server/) dan [Klien USB/IP](/configuration/service/usbip-client/) mengekspor dan mengimpor perangkat USB melalui protokol [USB/IP](https://usbip.sourceforge.net/). Keduanya dibangun di atas [sing-usbip](https://github.com/SagerNet/sing-usbip), yang menambahkan dukungan hotplug dan tetap kompatibel dengan USB/IP standar. Ekspor perangkat lokal yang dipilih dalam konfigurasi (`provider: default`) dijalankan melalui CLI di Linux, Windows, dan macOS serta memerlukan hak akses yang lebih tinggi. Di macOS, diperlukan juga build CGO dan System Integrity Protection harus dinonaktifkan. Dengan `provider: dynamic`, klien grafis di macOS dan Android atau [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) menyediakan perangkat saat program berjalan melalui layanan API.

#### 1.14.0-alpha.31

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.30

* Memperkenalkan layanan API sing-box **1**
* Apple/Android: Memperkenalkan kendali jarak jauh **2**
* Memperkenalkan sing-box Dashboard **3**
* Perbaikan dan penyempurnaan

**1**:

[Layanan API sing-box](/configuration/service/api/) yang baru adalah server gRPC untuk memantau dan mengendalikan instans sing-box yang sedang berjalan. Layanan ini menyediakan antarmuka yang sama dengan yang digunakan klien grafis secara lokal, mencakup status layanan, log, grup outbound (pemilihan dan pengujian URL), mode Clash, pelacakan koneksi, serta alat seperti uji kualitas jaringan, uji STUN, dan operasi Tailscale.

**2**:

Klien grafis untuk platform Apple dan Android kini dapat mengendalikan instans sing-box jarak jauh yang menjalankan layanan API. Anda dapat mengelola server jarak jauh (URL dan kunci rahasia) di pengaturan, lalu beralih antara layanan lokal dan instans jarak jauh di halaman dasbor, log, koneksi, grup, dan alat.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) adalah klien web baru untuk layanan API dengan pengalaman penggunaan yang hampir sama dengan klien grafis. Instans publik tersedia di <http://sing-box-dashboard.sagernet.org> (alamat singkat dash.sing-box.app).

#### 1.14.0-alpha.29

* Perbaikan dan penyempurnaan

#### 1.13.13

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.27

* Menambahkan server SSH Tailscale **1**
* Perbaikan dan penyempurnaan

**1**:

Menambahkan field [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ke endpoint [Tailscale](/configuration/endpoint/tailscale/) untuk menjalankan server SSH Tailscale di port 22 pada tailnet. Akses dikendalikan oleh ACL SSH di konsol admin Tailscale yang memetakan setiap koneksi ke pengguna lokal. Perilakunya berbeda menurut platform dan iOS serta tvOS belum didukung. Nilainya dapat berupa `true` (setara dengan `{ "enabled": true }`) atau objek yang juga mengatur [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp), dan [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Menambahkan obfuskasi gecko untuk Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

Menambahkan `gecko` sebagai jenis obfuskasi lalu lintas QUIC baru untuk [inbound Hysteria2](/configuration/inbound/hysteria2/#obfstype) dan [outbound](/configuration/outbound/hysteria2/#obfstype) selain `salamander` yang sudah ada. Gecko mendukung pengaturan field [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (default 512) dan [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (default 1200).

#### 1.14.0-alpha.25

* Membatalkan penandaan field dial endpoint Tailscale sebagai usang dan menghapus `control_http_client` **1**
* Perbaikan dan penyempurnaan

**1**:

Field `control_http_client` pada endpoint [Tailscale](/configuration/endpoint/tailscale/) yang diperkenalkan di `1.14.0-alpha.13` telah dihapus dan [Field Dial](/configuration/endpoint/tailscale/#field-dial-dial-fields) tidak lagi dianggap usang.

#### 1.13.12

* Memperbarui naiveproxy ke v148.0.7778.96-1
* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.22

* Menambahkan layanan Hysteria Realm dan dukungan penembusan NAT untuk Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

[Layanan Hysteria Realm](/configuration/service/hysteria-realm/) yang baru mempertemukan klien dan server Hysteria2 untuk menembus NAT. Server Hysteria2 di balik NAT mendaftarkan diri ke realm melalui field inbound baru [`realm`](/configuration/inbound/hysteria2/#realm), lalu klien terhubung ke server melalui realm dengan field outbound baru [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Memungkinkan penyesuaian mode DNS TUN dan mengalihkan DNS antarmuka secara default **1**
* Menambahkan server DNS mDNS **2**
* Menambahkan item aturan DNS `preferred_by` **3**
* Menambahkan resolusi nama host berbasis tetangga untuk server DNS lokal **4**
* Memperbarui NaiveProxy ke 148.0.7778.96-1
* Menambahkan metode pemalsuan TLS dan dukungan aksi aturan rute **5**
* Perbaikan dan penyempurnaan

**1**:

Menambahkan [`dns_mode`](/configuration/inbound/tun/#dns_mode) dan [`dns_address`](/configuration/inbound/tun/#dns_address) pada inbound TUN. Mode default `hijack` kini mengatur DNS antarmuka bawaan platform (`systemd-resolved` di Linux, DNS per antarmuka di Windows dan Apple) dan menerapkan pengalihan DNS di tingkat platform (aturan `iproute2` di Linux, DNAT nftables saat `auto_redirect` aktif, dan filter WFP di Windows saat `strict_route` aktif).

**2**:

[Server DNS mDNS](/configuration/dns/server/mdns/) yang baru mengirim kueri melalui multicast di jaringan lokal. [Server DNS lokal](/configuration/dns/server/local/) default juga menangani resolusi `*.local.` dan zona pencarian balik untuk alamat link-local IPv4/IPv6.

**3**:

Item aturan DNS baru [`preferred_by`](/configuration/dns/rule/#preferred_by) mencocokkan domain yang dianggap sebagai nama pilihan oleh server DNS yang tercantum. Tipe server yang didukung adalah `hosts`, `local`, `mdns`, `tailscale`, dan `resolved`. Halaman contoh [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/), dan [Resolved](/configuration/dns/server/resolved/) telah diperbarui agar menggunakan item aturan ini untuk menggantikan pola `evaluate` + `ip_accept_any` + `respond` sebelumnya.

**4**:

Menambahkan [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) pada server DNS lokal. Anda dapat mencantumkan akhiran yang masing-masing diawali `.` (misalnya `[".", ".lan"]`). Kueri A/AAAA untuk host berlabel tunggal dengan akhiran tersebut akan dijawab oleh [resolver tetangga](/configuration/shared/neighbor/) tanpa diteruskan ke server hulu.

**5**:

Menambahkan [metode pemalsuan](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5`, dan `wrong-timestamp` serta [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) dan [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) pada aksi aturan rute untuk pemalsuan TLS per aturan tanpa pengaturan TLS outbound.

#### 1.14.0-alpha.20

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.19

* Mempertahankan komentar saat memformat ulang
* Menambahkan opsi cipher, MAC, dan algoritma pertukaran kunci untuk outbound SSH **1**
* Menambahkan opsi batas waktu kueri DNS **2**
* Perbaikan dan penyempurnaan

**1**:

Lihat [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Menambahkan [`dns.timeout`](/configuration/dns/#timeout) yang dapat ditimpa per kueri melalui [aksi aturan DNS](/configuration/dns/rule_action/#timeout) dan [aksi aturan rute `resolve`](/configuration/route/rule_action/#timeout), serta field `timeout` pada [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Menambahkan mesin TLS Windows **1**
* Perbaikan dan penyempurnaan

**1**:

Nilai baru `windows` untuk [`engine`](/configuration/shared/tls/#engine) TLS outbound mengarahkan handshake TLS melalui Schannel menggunakan SSPI. Fitur ini hanya tersedia di Windows build 17763 atau yang lebih baru (Windows 10 versi 1809, Windows Server 2019, atau yang lebih baru). TLS 1.3 hanya dapat dinegosiasikan di Windows 11 atau Windows Server 2022 dan versi yang lebih baru.

#### 1.13.11

* Memperbaiki kegagalan pencarian proses yang muncul di 1.13.9
* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.16

* Menambahkan dukungan profil ACME untuk sertifikat alamat IP **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Penyedia Sertifikat ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Memperbaiki kegagalan pencarian proses yang muncul di 1.13.9

#### 1.14.0-alpha.15

* Menambahkan dukungan domain pencarian untuk DNS Tailscale **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Server DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.13

* Menyatukan klien HTTP **1**
* Menambahkan mesin HTTP dan TLS Apple **2**
* Menyatukan parameter HTTP/2 dan QUIC **3**
* Menambahkan pemalsuan TLS **4**
* Perbaikan dan penyempurnaan

**1**:

Opsi tingkat atas baru [`http_clients`](/configuration/shared/http-client/) mendefinisikan klien HTTP yang dapat digunakan kembali (mesin, versi, dialer, TLS, serta parameter HTTP/2 dan QUIC). Komponen yang mengirim permintaan HTTP keluar—rule-set jarak jauh, penyedia sertifikat ACME dan Cloudflare Origin CA, `verify_client_url` DERP, dan `control_http_client` Tailscale—kini menerima objek klien HTTP inline atau tag entri `http_clients` sebagai pengganti field dial dan TLS yang sebelumnya didefinisikan langsung di setiap komponen.

[`route.default_http_client`](/configuration/route/#default_http_client) memilih klien HTTP default untuk rule-set jarak jauh. Jika kosong, entri pertama `http_clients` akan digunakan. Mekanisme cadangan lama yang menggunakan outbound default ketika `http_clients` sepenuhnya kosong sudah usang dan akan dihapus di sing-box 1.16.0 bersama opsi lama `download_detour` untuk rule-set jarak jauh dan field dialer lama pada endpoint Tailscale.

**2**:

Mesin baru `apple` tersedia di platform Apple melalui dua pengaturan terpisah.

* [`engine` klien HTTP](/configuration/shared/http-client/#engine) mengarahkan permintaan HTTP melalui `NSURLSession`.
* [`engine`](/configuration/shared/tls/#engine) TLS outbound mengarahkan handshake TLS melalui `Network.framework` untuk koneksi klien TLS langsung lewat TCP.

Kedua mesin memiliki batasan platform yang dijelaskan di masing-masing field.

**3**:

Parameter [HTTP/2](/configuration/shared/http2/) dan [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) kini digunakan bersama oleh outbound berbasis QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) dan klien HTTP yang menjalankan HTTP/2 atau HTTP/3.

Dengan perubahan ini, field penyetelan Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client`, dan `disable_mtu_discovery` menjadi usang dan akan dihapus di sing-box 1.16.0.

**4**:

Menambahkan field TLS outbound [`spoof`](/configuration/shared/tls/#spoof) dan [`spoof_method`](/configuration/shared/tls/#spoof_method). Saat fitur ini aktif, ClientHello palsu berisi SNI yang diizinkan dikirim sebelum handshake sebenarnya untuk mengelabui perangkat perantara yang memfilter SNI. Fitur ini memerlukan `CAP_NET_RAW` + `CAP_NET_ADMIN` atau akses root di Linux dan macOS, serta hak Administrator di Windows (ARM64 tidak didukung). Nama server berupa alamat IP literal ditolak.

#### 1.14.0-alpha.12

* Memperbaiki server DNS fake-ip agar mengembalikan SUCCESS saat jenis alamat tidak dikonfigurasi
* Perbaikan dan penyempurnaan

#### 1.13.8

* Memperbarui naiveproxy ke v147.0.7727.49-1
* Memperbaiki server DNS fake-ip agar mengembalikan SUCCESS saat jenis alamat tidak dikonfigurasi
* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.11

* Menambahkan cache DNS optimistis **1**
* Memperbarui NaiveProxy ke 147.0.7727.49
* Perbaikan dan penyempurnaan

**1**:

Cache DNS optimistis langsung mengembalikan respons tersimpan yang sudah kedaluwarsa sambil memperbaruinya di latar belakang sehingga mengurangi latensi ekstrem pada kueri berulang. Aktifkan fitur ini melalui [`optimistic`](/configuration/dns/#optimistic) di opsi DNS. Cache dapat dipertahankan saat program dimulai ulang dengan opsi berkas cache baru [`store_dns`](/configuration/experimental/cache-file/#store_dns). Field [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) juga tersedia per kueri pada aksi aturan DNS dan aksi aturan rute `resolve`.

Dengan perubahan ini, opsi DNS `independent_cache` dan opsi berkas cache `store_rdrc` (digantikan oleh `store_dns`) menjadi usang. Keduanya akan dihapus di sing-box 1.16.0. Lihat [Migrasi](/migration/#migrasi-cache-dns-independen-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Menambahkan aksi aturan DNS `evaluate` dan field pencocokan respons **1**
* `ip_version` dan `query_type` kini juga berlaku untuk pencarian DNS internal **2**
* Menambahkan item `package_name_regex` untuk aturan rute, DNS, dan headless **3**
* Menambahkan inbound cloudflared **4**
* Perbaikan dan penyempurnaan

**1**:

Field pencocokan respons ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), dan [`response_extra`](/configuration/dns/rule/#response_extra)) mencocokkan respons DNS yang telah dievaluasi. Field baru [`match_response`](/configuration/dns/rule/#match_response) mengatur kapan pencocokan ini berlaku. Nilainya diisi oleh aksi aturan DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) sebelumnya. Aksi [`respond`](/configuration/dns/rule_action/#respond) juga dapat langsung mengembalikan respons yang telah dievaluasi.

Dengan perubahan ini, field filter alamat lama (`ip_cidr` dan `ip_is_private` tanpa `match_response`) dalam aturan DNS, opsi aksi aturan DNS lama `strategy`, dan item aturan DNS lama `rule_set_ip_cidr_accept_empty` menjadi usang. Ketiganya akan dihapus di sing-box 1.16.0. Lihat [Migrasi](/migration/#migrasi-field-filter-alamat-ke-pencocokan-respons-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` dan `query_type` dalam aturan DNS beserta `query_type` dalam rule-set yang dirujuk kini berlaku pada setiap evaluasi aturan DNS, termasuk pencocokan dari resolusi domain internal yang tidak menargetkan server DNS tertentu (misalnya, aksi aturan rute `resolve` tanpa pengaturan `server`). Penggunaan field tersebut bersama field DNS lama yang dinyatakan usang pada poin **1** dalam konfigurasi DNS yang sama tidak lagi didukung dan akan ditolak saat startup. Lihat [Migrasi](/migration/#perubahan-perilaku-ip_version-dan-query_type-dalam-aturan-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Lihat [Aturan Rute](/configuration/route/rule/#package_name_regex), [Aturan DNS](/configuration/dns/rule/#package_name_regex), dan [Aturan Headless](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Lihat [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Perbaikan dan penyempurnaan

#### 1.13.6

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.8

* Menambahkan profil BBR dan pengacakan interval perpindahan port untuk Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Inbound Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) dan [Outbound Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.7

* Perbaikan dan penyempurnaan

#### 1.13.4

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.4

* Menata ulang dukungan ACME agar menggunakan sistem penyedia sertifikat **1**
* Menambahkan penyedia sertifikat Cloudflare Origin CA **2**
* Menambahkan penyedia sertifikat Tailscale **3**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Penyedia Sertifikat](/configuration/shared/certificate-provider/) dan [Migrasi](/migration/#migrasi-acme-inline-ke-penyedia-sertifikat-migrate-inline-acme-to-certificate-provider).

**2**:

Lihat [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Lihat [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Menyertakan paket APK OpenWrt dan Alpine dalam rilis **1**
* Menyesuaikan sing-box agar dapat dijalankan di macOS 10.13 High Sierra **2**
* Layanan OCM: Menambahkan dukungan WebSocket untuk Responses API **3**
* Perbaikan dan penyempurnaan

**1**:

Nama berkas APK Alpine menggunakan `linux` untuk membedakannya dari APK OpenWrt yang menggunakan awalan `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Berkas biner untuk macOS lama (dengan akhiran `-legacy-macos-10.13`) kini mendukung macOS 10.13 High Sierra dan dikompilasi menggunakan Go 1.25 dengan patch dari [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Lihat [OCM](/configuration/service/ocm).

#### 1.12.24

* Perbaikan dan penyempurnaan

#### 1.14.0-alpha.2

* Menyertakan paket APK OpenWrt dan Alpine dalam rilis **1**
* Menyesuaikan sing-box agar dapat dijalankan di macOS 10.13 High Sierra **2**
* Layanan OCM: Menambahkan dukungan WebSocket untuk Responses API **3**
* Perbaikan dan penyempurnaan

**1**:

Nama berkas APK Alpine menggunakan `linux` untuk membedakannya dari APK OpenWrt yang menggunakan awalan `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Berkas biner untuk macOS lama (dengan akhiran `-legacy-macos-10.13`) kini mendukung macOS 10.13 High Sierra dan dikompilasi menggunakan Go 1.25 dengan patch dari [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Lihat [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Menambahkan item aturan `source_mac_address` dan `source_hostname` **1**
* Menambahkan opsi TUN `include_mac_address` dan `exclude_mac_address` **2**
* Memperbarui NaiveProxy ke 145.0.7632.159 **3**
* Perbaikan dan penyempurnaan

**1**:

Item aturan baru untuk mencocokkan perangkat LAN berdasarkan alamat MAC dan nama host melalui resolusi tetangga. Didukung di Linux dan macOS serta di klien grafis untuk Android dan macOS.

Lihat [Aturan Rute](/configuration/route/rule/#source_mac_address), [Aturan DNS](/configuration/dns/rule/#source_mac_address), dan [Resolusi Tetangga](/configuration/shared/neighbor/).

**2**:

Membatasi atau mengecualikan perangkat dari perutean TUN berdasarkan alamat MAC. Hanya didukung di Linux jika `auto_route` dan `auto_redirect` diaktifkan.

Lihat [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Pembaruan basis kode Chromium ini dikelola oleh Project S dan bukan pembaruan resmi dari NaiveProxy.

#### 1.13.2

* Perbaikan dan penyempurnaan

#### 1.13.1

* Perbaikan dan penyempurnaan

#### 1.12.14

* Menerapkan perbaikan dari versi yang lebih baru

#### 1.13.0

Berikut perubahan penting sejak 1.12.

* Menambahkan outbound NaiveProxy **1**
* Menambahkan dukungan pra-pencocokan untuk `auto_redirect` **2**
* Menyempurnakan `auto_redirect` **3**
* Menambahkan opsi sertifikat Chrome Root Store **4**
* Menambahkan opsi baru untuk penyedia tantangan DNS-01 ACME **5**
* Menambahkan dukungan status Wi-Fi untuk Linux dan Windows **6**
* Menambahkan preferensi kurva, penyematan SHA256 kunci publik, mTLS, dan `query_server_name` ECH ke opsi TLS **7**
* Menambahkan dukungan kTLS **8**
* Menambahkan dukungan proksi ICMP echo (ping) **9**
* Menambahkan item aturan `interface_address`, `network_interface_address`, dan `default_interface_address` **10**
* Menambahkan item aturan rute `preferred_by` **11**
* Menyempurnakan server DNS `local` **12**
* Menambahkan opsi `disable_tcp_keep_alive`, `tcp_keep_alive`, dan `tcp_keep_alive_interval` untuk field listen dan dial **13**
* Menambahkan opsi `bind_address_no_port` untuk field dial **14**
* Menambahkan opsi antarmuka sistem, server relai, dan pengumuman tag untuk endpoint Tailscale **15**
* Menambahkan layanan Claude Code Multiplexer **16**
* Menambahkan layanan OpenAI Codex Multiplexer **17**
* Apple/Android: Menata ulang GUI
* Apple/Android: Menambahkan dukungan berbagi konfigurasi melalui [QRS](https://github.com/qifi-dev/qrs)
* Android: Menambahkan dukungan untuk mencegah deteksi VPN melalui Xposed
* Menghentikan dukungan untuk go1.23 **18**
* Menghentikan dukungan untuk Android 5.0 **19**
* Memperbarui uTLS ke v1.8.2 **20**
* Memperbarui quic-go ke v0.59.0
* Memperbarui gVisor ke v20250811
* Memperbarui Tailscale ke v1.92.4

**1**:

Outbound NaiveProxy kini mendukung QUIC, ECH, UDP melalui TCP, dan kontrol kemacetan QUIC yang dapat dikonfigurasi.

Hanya tersedia di platform Apple, Android, Windows, dan sejumlah arsitektur Linux. Setiap rilis Windows menyertakan `libcronet.dll`. Pastikan berkas ini berada di direktori yang sama dengan `sing-box.exe` atau di direktori yang tercantum dalam `PATH`.

Lihat [outbound NaiveProxy](/configuration/outbound/naive/).

**2**:

`auto_redirect` kini memungkinkan Anda menentukan koneksi yang tidak perlu melewati sing-box berdasarkan aturan perutean.

Aksi aturan baru `bypass` diperkenalkan untuk mendukung fitur ini. Jika cocok saat pra-pencocokan, koneksi akan dibuat secara langsung tanpa melalui sing-box.

Fitur ini memerlukan Linux dengan `auto_redirect` diaktifkan.

Lihat [Pra-pencocokan](/configuration/shared/pre-match/) dan [Aksi Aturan](/configuration/route/rule_action/#bypass).

**3**:

Untuk mengatasi masalah kompatibilitas, `auto_redirect` kini menolak koneksi MPTCP secara default. Anda dapat menggunakan opsi baru `exclude_mptcp` agar koneksi tersebut tidak melewati sing-box.

Menambahkan aturan cadangan iproute2 yang diperiksa setelah aturan default sistem (32766: main, 32767: default) sehingga lalu lintas diarahkan ke tabel sing-box jika tidak ada rute yang ditemukan di tabel sistem. Indeks aturan dapat diatur melalui `auto_redirect_iproute2_fallback_rule_index` (default 32768).

Lihat [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Menambahkan `chrome` sebagai opsi penyimpanan sertifikat baru selain `mozilla`. Keduanya mengecualikan sertifikat dari CA yang berbasis di Tiongkok.

Lihat [Sertifikat](/configuration/certificate/#store).

**5**:

Lihat [Tantangan DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box kini dapat memantau status Wi-Fi di Linux dan Windows untuk menerapkan aturan perutean berdasarkan `wifi_ssid` dan `wifi_bssid`.

Lihat [Status Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Lihat [TLS](/configuration/shared/tls/).

**8**:

Menambahkan opsi `kernel_tx` dan `kernel_rx` untuk TLS inbound. Opsi ini memungkinkan pemrosesan TLS dialihkan ke kernel melalui `splice(2)` di Linux 5.1+ dengan TLS 1.3.

Lihat [TLS](/configuration/shared/tls/).

**9**:

sing-box kini dapat meneruskan permintaan ICMP echo (ping) melalui proksi. Jenis jaringan baru `icmp` tersedia untuk aturan rute. Fitur ini didukung dari inbound TUN, WireGuard, dan Tailscale ke outbound Direct, WireGuard, dan Tailscale. Aksi `reject` juga dapat menjawab permintaan ICMP echo.

**10**:

Item aturan baru untuk pencocokan berdasarkan alamat IP antarmuka tersedia di aturan rute, aturan DNS, dan rule-set.

**11**:

Mencocokkan rute pilihan outbound. Untuk Tailscale, rute ini mencakup domain MagicDNS dan IP yang diizinkan untuk setiap peer. Untuk WireGuard, rute ini mencakup IP yang diizinkan untuk setiap peer.

**12**:

Server DNS `local` kini menggunakan resolusi bawaan platform, yaitu `getaddrinfo`/libresolv di platform Apple dan DBus systemd-resolved di Linux. Opsi baru `prefer_go` tersedia untuk menonaktifkannya.

Lihat [DNS Lokal](/configuration/dns/server/local/).

**13**:

Periode awal default keepalive TCP diubah dari 10 menit menjadi 5 menit.

Lihat [Field Dial](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Menambahkan dukungan opsi soket Linux `IP_BIND_ADDRESS_NO_PORT` saat mengikat soket secara eksplisit ke alamat sumber.

Dengan demikian, beberapa koneksi dapat menggunakan kembali port sumber yang sama sehingga proksi lebih mudah menangani banyak koneksi serentak.

Lihat [Field Dial](/configuration/shared/dial/#bind_address_no_port).

**15**:

Endpoint Tailscale kini dapat membuat antarmuka TUN sistem untuk menangani lalu lintas secara langsung. Opsi baru `relay_server_port` dan `relay_server_static_endpoints` mengatur koneksi relai masuk. Opsi baru `advertise_tags` digunakan untuk mengumumkan tag ACL.

Lihat [endpoint Tailscale](/configuration/endpoint/tailscale/).

**16**:

Layanan CCM (Claude Code Multiplexer) memungkinkan Anda mengakses langganan Claude Code lokal dari jarak jauh menggunakan token khusus sehingga klien jarak jauh tidak memerlukan autentikasi OAuth.

Lihat [CCM](/configuration/service/ccm).

**17**:

Lihat [OCM](/configuration/service/ocm).

**18**:

Karena kendala pemeliharaan, kompilasi sing-box 1.13.0 memerlukan setidaknya Go 1.24.

**19**:

Karena kendala pemeliharaan, sing-box 1.13.0 akan menjadi versi terakhir yang mendukung Android 5.0, itu pun hanya melalui build lama terpisah (dengan akhiran `-legacy-android-5`).

Untuk berkas biner mandiri, versi minimum Android dinaikkan ke Android 6.0 karena Termux memerlukan Android 7.0 atau yang lebih baru.

**20**:

Pembaruan ini memperbaiki masalah tidak adanya ekstensi padding pada sidik jari Chrome 120+.

Dokumentasi juga telah diperbarui dengan peringatan tentang kerentanan uTLS terhadap identifikasi sidik jari. Karena keterbatasan mendasar pada arsitekturnya, uTLS tidak disarankan untuk menghindari penyensoran. Gunakan NaiveProxy untuk mencegah identifikasi melalui sidik jari TLS.

#### 1.12.23

* Perbaikan dan penyempurnaan

#### 1.13.0-rc.5

* Menambahkan dukungan `mipsle`, `mips64le`, `riscv64`, dan `loong64` untuk outbound NaiveProxy

#### 1.12.22

* Perbaikan dan penyempurnaan

#### 1.13.0-rc.3

* Perbaikan dan penyempurnaan

#### 1.12.21

* Perbaikan dan penyempurnaan

#### 1.13.0-rc.2

* Perbaikan dan penyempurnaan

#### 1.12.20

* Perbaikan dan penyempurnaan

#### 1.13.0-rc.1

* Perbaikan dan penyempurnaan

#### 1.12.19

* Perbaikan dan penyempurnaan

#### 1.13.0-beta.8

* Menambahkan aturan perutean cadangan untuk `auto_redirect` **1**
* Perbaikan dan penyempurnaan

**1**:

Menambahkan aturan cadangan iproute2 yang diperiksa setelah aturan default sistem (32766: main, 32767: default) sehingga lalu lintas diarahkan ke tabel sing-box jika tidak ada rute yang ditemukan di tabel sistem.

Indeks aturan dapat diatur melalui `auto_redirect_iproute2_fallback_rule_index` (default 32768).

#### 1.12.18

* Menambahkan aturan perutean cadangan untuk `auto_redirect` **1**
* Perbaikan dan penyempurnaan

**1**:

Menambahkan aturan cadangan iproute2 yang diperiksa setelah aturan default sistem (32766: main, 32767: default) sehingga lalu lintas diarahkan ke tabel sing-box jika tidak ada rute yang ditemukan di tabel sistem.

Indeks aturan dapat diatur melalui `auto_redirect_iproute2_fallback_rule_index` (default 32768).

#### 1.13.0-beta.6

* Memperbarui uTLS ke v1.8.2 **1**
* Perbaikan dan penyempurnaan

**1**:

Pembaruan ini memperbaiki masalah tidak adanya ekstensi padding pada sidik jari Chrome 120+.

Dokumentasi juga telah diperbarui dengan peringatan tentang kerentanan uTLS terhadap identifikasi sidik jari. Karena keterbatasan mendasar pada arsitekturnya, uTLS tidak disarankan untuk menghindari penyensoran. Gunakan NaiveProxy untuk mencegah identifikasi melalui sidik jari TLS.

#### 1.12.17

* Memperbarui uTLS ke v1.8.2 **1**
* Perbaikan dan penyempurnaan

**1**:

Pembaruan ini memperbaiki masalah tidak adanya ekstensi padding pada sidik jari Chrome 120+.

Dokumentasi juga telah diperbarui dengan peringatan tentang kerentanan uTLS terhadap identifikasi sidik jari. Karena keterbatasan mendasar pada arsitekturnya, uTLS tidak disarankan untuk menghindari penyensoran. Gunakan NaiveProxy untuk mencegah identifikasi melalui sidik jari TLS.

#### 1.13.0-beta.5

* Perbaikan dan penyempurnaan

#### 1.12.16

* Perbaikan dan penyempurnaan

#### 1.13.0-beta.4

* Apple/Android: Menambahkan dukungan berbagi konfigurasi melalui [QRS](https://github.com/qifi-dev/qrs)
* Android: Menambahkan dukungan untuk mencegah deteksi VPN melalui Xposed
* Memperbarui quic-go ke v0.59.0
* Perbaikan dan penyempurnaan

#### 1.13.0-beta.2

* Menambahkan opsi `bind_address_no_port` untuk field dial **1**
* Perbaikan dan penyempurnaan

**1**:

Menambahkan dukungan opsi soket Linux `IP_BIND_ADDRESS_NO_PORT` saat mengikat soket secara eksplisit ke alamat sumber.

Dengan demikian, beberapa koneksi dapat menggunakan kembali port sumber yang sama sehingga proksi lebih mudah menangani banyak koneksi serentak.

Lihat [Field Dial](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Menambahkan dukungan antarmuka sistem untuk endpoint Tailscale **1**
* Perbaikan dan penyempurnaan

**1**:

Endpoint Tailscale kini dapat membuat antarmuka TUN sistem untuk menangani lalu lintas secara langsung.

Lihat [endpoint Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.36

* Menurunkan versi quic-go ke v0.57.1
* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.35

* Menambahkan dukungan pra-pencocokan untuk `auto_redirect` **1**
* Perbaikan dan penyempurnaan

**1**:

`auto_redirect` kini memungkinkan Anda menentukan koneksi yang tidak perlu melewati sing-box berdasarkan aturan perutean.

Aksi aturan baru `bypass` diperkenalkan untuk mendukung fitur ini. Jika cocok saat pra-pencocokan, koneksi akan dibuat secara langsung tanpa melalui sing-box.

Fitur ini memerlukan Linux dengan `auto_redirect` diaktifkan.

Lihat [Pra-pencocokan](/configuration/shared/pre-match/) dan [Aksi Aturan](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Menambahkan opsi sertifikat Chrome Root Store **1**
* Menambahkan opsi baru untuk penyedia tantangan DNS-01 ACME **2**
* Menambahkan dukungan status Wi-Fi untuk Linux dan Windows **3**
* Memperbarui naiveproxy ke 143.0.7499.109
* Memperbarui quic-go ke v0.58.0
* Memperbarui tailscale ke v1.92.4
* Menghentikan dukungan untuk go1.23 **4**
* Menghentikan dukungan untuk Android 5.0 **5**

**1**:

Menambahkan `chrome` sebagai opsi penyimpanan sertifikat baru selain `mozilla`. Keduanya mengecualikan sertifikat dari CA yang berbasis di Tiongkok.

Lihat [Sertifikat](/configuration/certificate/#store).

**2**:

Lihat [Tantangan DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box kini dapat memantau status Wi-Fi di Linux dan Windows untuk menerapkan aturan perutean berdasarkan `wifi_ssid` dan `wifi_bssid`.

Lihat [Status Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Karena kendala pemeliharaan, kompilasi sing-box 1.13.0 memerlukan setidaknya Go 1.24.

**5**:

Karena kendala pemeliharaan, sing-box 1.13.0 akan menjadi versi terakhir yang mendukung Android 5.0, itu pun hanya melalui build lama terpisah (dengan akhiran `-legacy-android-5`).

Untuk berkas biner mandiri, versi minimum Android dinaikkan ke Android 6.0 karena Termux memerlukan Android 7.0 atau yang lebih baru.

#### 1.12.14

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.33

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.32

* Menghapus opsi `certificate_public_key_sha256` untuk outbound NaiveProxy **1**
* Perbaikan dan penyempurnaan

**1**:

Sertifikat yang ditandatangani sendiri mengubah perilaku lalu lintas secara signifikan sehingga menggagalkan tujuan desain NaiveProxy untuk menangkal analisis lalu lintas. Mengingat hal ini serta biaya pemeliharaannya, tidak ada alasan untuk tetap mendukung `certificate_public_key_sha256`, yang dirancang untuk mempermudah penggunaan sertifikat yang ditandatangani sendiri.

#### 1.13.0-alpha.31

* Menambahkan dukungan QUIC untuk outbound NaiveProxy **1**
* Menambahkan opsi kontrol kemacetan QUIC untuk NaiveProxy **2**
* Perbaikan dan penyempurnaan

**1**:

Outbound NaiveProxy kini mendukung QUIC.

Lihat [outbound NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Inbound dan outbound NaiveProxy kini mendukung pengaturan algoritma kontrol kemacetan QUIC, termasuk BBR dan BBRv2.

Lihat [inbound NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) dan [outbound NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Menambahkan dukungan ECH untuk outbound NaiveProxy **1**
* Menambahkan opsi `tls.ech.query_server_name` **2**
* Memperbaiki outbound NaiveProxy di Windows **3**
* Menambahkan layanan OpenAI Codex Multiplexer **4**
* Perbaikan dan penyempurnaan

**1**:

Lihat [outbound NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Lihat [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Setiap rilis Windows kini menyertakan `libcronet.dll`. Pastikan berkas ini berada di direktori yang sama dengan `sing-box.exe` atau di direktori yang tercantum dalam `PATH`.

**4**:

Lihat [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Menambahkan dukungan UDP melalui TCP untuk outbound NaiveProxy **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [outbound NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Menambahkan outbound NaiveProxy **1**
* Menambahkan opsi `disable_tcp_keep_alive`, `tcp_keep_alive`, dan `tcp_keep_alive_interval` untuk field dial **2**
* Mengubah periode awal default keepalive TCP dari 10 menit menjadi 5 menit
* Memperbarui quic-go ke v0.57.1
* Perbaikan dan penyempurnaan

**1**:

Hanya tersedia di platform Apple, Android, Windows, dan sejumlah arsitektur Linux.

Lihat [outbound NaiveProxy](/configuration/outbound/naive/).

**2**:

Lihat [Field Dial](/configuration/shared/dial/#tcp_keep_alive).

* __Sayangnya, karena alasan nonteknis, saat ini kami tidak dapat memperoleh notarisasi untuk versi mandiri klien macOS. Karena ekstensi sistem memerlukan tanda tangan agar dapat berfungsi, kami terpaksa menghentikan sementara rilisnya.__

__Kami berencana mengatasi masalah rilis App Store dan meluncurkan klien desktop mandiri baru. Hingga saat itu, hanya klien di TestFlight yang tersedia, kecuali jika Anda terdaftar dalam Apple Developer Program dan mengompilasi sendiri dari kode sumber.__

#### 1.12.13

* Memperbaiki inbound naive
* Perbaikan dan penyempurnaan

__Sayangnya, karena alasan nonteknis, saat ini kami tidak dapat memperoleh notarisasi untuk versi mandiri klien macOS. Karena ekstensi sistem memerlukan tanda tangan agar dapat berfungsi, kami terpaksa menghentikan sementara rilisnya.__

__Kami berencana mengatasi masalah rilis App Store dan meluncurkan klien desktop mandiri baru. Hingga saat itu, hanya klien di TestFlight yang tersedia, kecuali jika Anda terdaftar dalam Apple Developer Program dan mengompilasi sendiri dari kode sumber.__

#### 1.12.12

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.26

* Memperbarui quic-go ke v0.55.0
* Memperbaiki kebocoran memori di Hysteria2
* Perbaikan dan penyempurnaan

#### 1.12.11

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.24

* Menambahkan layanan Claude Code Multiplexer **1**
* Perbaikan dan penyempurnaan

**1**:

Layanan CCM (Claude Code Multiplexer) memungkinkan Anda mengakses langganan Claude Code lokal dari jarak jauh menggunakan token khusus sehingga klien jarak jauh tidak memerlukan autentikasi OAuth.

Lihat [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Memperbaiki kompatibilitas dengan MPTCP **1**
* Perbaikan dan penyempurnaan

**1**:

Untuk mengatasi masalah kompatibilitas, `auto_redirect` kini menolak koneksi MPTCP secara default, tetapi Anda dapat menggunakan opsi baru `exclude_mptcp` agar koneksi tersebut tidak melewati sing-box.

Lihat [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Memperbarui uTLS ke v1.8.1 **1**
* Perbaikan dan penyempurnaan

**1**:

Pembaruan ini memperbaiki masalah kritis yang dapat menyebabkan sidik jari tiruan Chrome terdeteksi. Lihat <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Memperbarui uTLS ke v1.8.1 **1**
* Perbaikan dan penyempurnaan

**1**:

Pembaruan ini memperbaiki masalah kritis yang dapat menyebabkan sidik jari tiruan Chrome terdeteksi. Lihat <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Memperbaiki masalah tidak adanya dukungan mTLS di opsi klien **1**
* Perbaikan dan penyempurnaan

Lihat [TLS](/configuration/shared/tls/).

#### 1.12.9

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.16

* Menambahkan preferensi kurva, penyematan SHA256 kunci publik, dan mTLS ke opsi TLS **1**
* Perbaikan dan penyempurnaan

Lihat [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Memperbarui quic-go ke v0.54.0
* Memperbarui gVisor ke v20250811
* Memperbarui Tailscale ke v1.86.5
* Perbaikan dan penyempurnaan

#### 1.12.8

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.11

* Perbaikan dan penyempurnaan

#### 1.12.5

* Perbaikan dan penyempurnaan

#### 1.13.0-alpha.10

* Menyempurnakan dukungan kTLS **1**
* Perbaikan dan penyempurnaan

**1**:

kTLS kini kompatibel dengan implementasi TLS khusus selain uTLS.

#### 1.12.4

* Perbaikan dan penyempurnaan

#### 1.12.3

* Perbaikan dan penyempurnaan

#### 1.12.2

* Perbaikan dan penyempurnaan

#### 1.12.1

* Perbaikan dan penyempurnaan

#### 1.12.0

* Menata ulang server DNS **1**
* Menambahkan opsi resolver domain**2**
* Menambahkan dukungan fragmentasi TLS dan fragmentasi record TLS ke opsi rute dan opsi TLS outbound **3**
* Menambahkan opsi sertifikat **4**
* Menambahkan endpoint dan server DNS Tailscale **5**
* Menghentikan dukungan untuk go1.22 **6**
* Menambahkan protokol AnyTLS **7**
* Beralih ke implementasi ECH pustaka standar **8**
* Menambahkan pendeteksi NTP **9**
* Menambahkan dukungan SNI wildcard untuk inbound ShadowTLS **10**
* Menyempurnakan `auto_redirect` **11**
* Menambahkan opsi kontrol untuk listener **12**
* Menambahkan layanan DERP **13**
* Menambahkan layanan dan server DNS Resolved **14**
* Menambahkan layanan SSM API **15**
* Menambahkan dukungan alamat loopback untuk tun **16**
* Meningkatkan performa tun di platform Apple **17**
* Memperbarui quic-go ke v0.52.0
* Memperbarui gVisor ke 20250319.0
* Memperbarui status klien grafis di toko aplikasi **18**

**1**:

Server DNS ditata ulang untuk meningkatkan performa dan skalabilitas.

Lihat [server DNS](/configuration/dns/server/).

Untuk migrasi, lihat [Migrasi ke format server DNS baru](/migration/#migrasi-ke-format-server-dns-baru-migrate-to-new-dns-server-formats).

Dukungan format lama akan dihapus di sing-box 1.14.0.

**2**:

Aturan DNS `outbound` lama sudah usang dan dapat digantikan oleh opsi baru `domain_resolver`.

Lihat [Field Dial](/configuration/shared/dial/#domain_resolver) dan [Rute](/configuration/route/#default_domain_resolver).

Untuk migrasi, lihat [Migrasi item aturan DNS outbound ke resolver domain](/migration/#migrasi-item-aturan-dns-outbound-ke-resolver-domain-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Lihat [Aksi Rute](/configuration/route/rule_action/#tls_fragment) dan [TLS](/configuration/shared/tls/).

**4**:

Opsi sertifikat baru memungkinkan Anda mengelola daftar default sertifikat CA X509 tepercaya.

Untuk daftar sertifikat sistem, kami memperbaiki masalah yang menyebabkan Go tidak membaca sertifikat tepercaya Android dengan benar.

Anda juga dapat menggunakan Mozilla Included List atau menambahkan sendiri sertifikat tepercaya.

Lihat [Sertifikat](/configuration/certificate/).

**5**:

Lihat [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Karena kendala pemeliharaan, kompilasi sing-box 1.12.0 memerlukan setidaknya Go 1.23.

Untuk pengguna Windows 7, berkas biner lama kini tetap dikompilasi dengan Go 1.23 dan patch dari [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Protokol AnyTLS yang baru diklaim dapat menyamarkan ciri khas lalu lintas proksi TLS dan dilengkapi skema multipleksing baru.

Lihat [Inbound AnyTLS](/configuration/inbound/anytls/) dan [Outbound AnyTLS](/configuration/outbound/anytls/).

**8**:

Lihat [TLS](/configuration/shared/tls).

Build tag `with_ech` tidak lagi diperlukan dan telah dihapus.

**9**:

Lihat [Deteksi Protokol](/configuration/route/sniff/).

**10**:

Lihat [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` kini mengatasi masalah kompatibilitas antara tun dan jaringan bridge Docker. Lihat [Tun](/configuration/inbound/tun/#auto_redirect).

**12**:

Kini Anda dapat mengatur `bind_interface`, `routing_mark`, dan `reuse_addr` di Field Listen.

Lihat [Field Listen](/configuration/shared/listen/).

**13**:

Layanan DERP adalah server DERP Tailscale yang mirip dengan [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Lihat [Layanan DERP](/configuration/service/derp/).

**14**:

Layanan Resolved meniru layanan DBus systemd-resolved untuk menerima pengaturan DNS dari program lain (misalnya NetworkManager) dan menyediakan resolusi DNS.

Lihat [Layanan Resolved](/configuration/service/resolved/) dan [Server DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Layanan SSM API adalah server API RESTful untuk mengelola server Shadowsocks.

Lihat [Layanan SSM API](/configuration/service/ssm-api/).

**16**:

TUN kini mengimplementasikan StosVPN dari SideStore.

Lihat [Tun](/configuration/inbound/tun/#loopback_address).

**17**:

Kami telah meningkatkan performa inbound tun secara signifikan di platform Apple, terutama pada stack gVisor.

Data berikut diperoleh dari pengujian menggunakan [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) di MacBook Pro M4.

| Versi | Stack | MTU | Unggah | Unduh |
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

Kami masih mengalami masalah saat memperbarui aplikasi sing-box di App Store dan Play Store. Kami menganggap aplikasi tersebut tidak dapat dipulihkan sampai kami menulis ulang dan mengajukannya kembali. Karena itu, setelah rilis ini kami hanya akan mengulang pemberitahuan ini jika ada informasi baru.

### 1.11.15

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.32

* Meningkatkan performa tun di platform Apple **1**
* Perbaikan dan penyempurnaan

**1**:

Kami telah meningkatkan performa inbound tun secara signifikan di platform Apple, terutama pada stack gVisor.

### 1.11.14

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.24

* Memungkinkan `tls_fragment` dan `tls_record_fragment` diaktifkan bersamaan **1**
* Menambahkan juga opsi fragmentasi untuk konfigurasi klien TLS **2**
* Perbaikan dan penyempurnaan

**1**:

Hanya untuk keperluan debug. Sebaiknya nonaktifkan jika fragmentasi record berfungsi.

Lihat [Aksi Rute](/configuration/route/rule_action/#tls_fragment).

**2**:

Lihat [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Menambahkan dukungan alamat loopback untuk tun **1**
* Menambahkan dukungan cache untuk ssm-api **2**
* Perbaikan dan penyempurnaan

**1**:

TUN kini mengimplementasikan StosVPN dari SideStore.

Lihat [Tun](/configuration/inbound/tun/#loopback_address).

**2**:

Lihat [Layanan SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Melengkapi opsi `home` yang hilang pada layanan DERP **1**
* Perbaikan dan penyempurnaan

**1**:

Anda kini dapat memilih konten halaman beranda DERP seperti saat menggunakan flag `-home` pada derper.

Lihat [DERP](/configuration/service/derp/#home).

### 1.11.13

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.17

* Memperbarui quic-go ke v0.52.0
* Perbaikan dan penyempurnaan

#### 1.12.0-beta.15

* Menambahkan layanan DERP **1**
* Menambahkan layanan dan server DNS Resolved **2**
* Menambahkan layanan SSM API **3**
* Perbaikan dan penyempurnaan

**1**:

Layanan DERP adalah server DERP Tailscale yang mirip dengan [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Lihat [Layanan DERP](/configuration/service/derp/).

**2**:

Layanan Resolved meniru layanan DBus systemd-resolved untuk menerima pengaturan DNS dari program lain (misalnya NetworkManager) dan menyediakan resolusi DNS.

Lihat [Layanan Resolved](/configuration/service/resolved/) dan [Server DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Layanan SSM API adalah server API RESTful untuk mengelola server Shadowsocks.

Lihat [Layanan SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.13

* Menambahkan opsi rute untuk fragmentasi record TLS **1**
* Menambahkan opsi `accept_routes` yang belum tersedia untuk Tailscale **2**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Aksi Rute](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Lihat [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Menambahkan opsi kontrol untuk listener **1**
* Perbaikan dan penyempurnaan

**1**:

Kini Anda dapat mengatur `bind_interface`, `routing_mark`, dan `reuse_addr` di Field Listen.

Lihat [Field Listen](/configuration/shared/listen/).

### 1.11.10

* Membatalkan penandaan outbound `block` sebagai usang **1**
* Perbaikan dan penyempurnaan

**1**:

Karena belum ada pengganti outbound `block` untuk digunakan di selector, kami memutuskan untuk sementara membatalkan penandaan outbound `block` sebagai usang hingga penggantinya tersedia.

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.9

* Memperbarui quic-go ke v0.51.0
* Perbaikan dan penyempurnaan

### 1.11.9

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.5

* Perbaikan dan penyempurnaan

### 1.11.8

* Menyempurnakan `auto_redirect` **1**
* Perbaikan dan penyempurnaan

**1**:

`auto_redirect` kini mengatasi masalah kompatibilitas antara TUN dan jaringan bridge Docker. Lihat [Tun](/configuration/inbound/tun/#auto_redirect).

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.3

* Perbaikan dan penyempurnaan

### 1.11.7

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-beta.1

* Perbaikan dan penyempurnaan

**1**:

`auto_redirect` kini mengatasi masalah kompatibilitas antara tun dan jaringan bridge Docker. Lihat [Tun](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-alpha.19

* Memperbarui gVisor ke 20250319.0
* Perbaikan dan penyempurnaan

#### 1.12.0-alpha.18

* Menambahkan dukungan SNI wildcard untuk inbound ShadowTLS **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Menambahkan pendeteksi NTP **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Deteksi Protokol](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Memperbarui perilaku `domain_resolver` **1**
* Perbaikan dan penyempurnaan

**1**:

`route.default_domain_resolver` atau `outbound.domain_resolver` kini bersifat opsional jika hanya satu server DNS yang dikonfigurasi.

Lihat [Field Dial](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Perbaikan dan penyempurnaan

_Untuk sementara, kami tidak dapat memperbarui aplikasi sing-box di App Store karena peninjau keliru menyimpulkan bahwa kami melanggar aturan. Pengguna TestFlight tidak terdampak._

#### 1.12.0-alpha.13

* Memindahkan server DNS `predefined` ke aksi aturan DNS **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Aksi Aturan DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Perbaikan dan penyempurnaan

#### 1.12.0-alpha.11

* Perbaikan dan penyempurnaan

#### 1.12.0-alpha.10

* Menambahkan protokol AnyTLS **1**
* Menyempurnakan aksi rute `resolve` **2**
* Beralih ke implementasi ECH pustaka standar **3**
* Perbaikan dan penyempurnaan

**1**:

Protokol AnyTLS yang baru diklaim dapat menyamarkan ciri khas lalu lintas proksi TLS dan dilengkapi skema multipleksing baru.

Lihat [Inbound AnyTLS](/configuration/inbound/anytls/) dan [Outbound AnyTLS](/configuration/outbound/anytls/).

**2**:

Aksi rute `resolve` kini menerima `disable_cache` dan opsi lain seperti pada aksi rute DNS. Lihat [Aksi Rute](/configuration/route/rule_action).

**3**:

Lihat [TLS](/configuration/shared/tls).

Build tag `with_ech` tidak lagi diperlukan dan telah dihapus.

#### 1.12.0-alpha.7

* Menambahkan server DNS Tailscale **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Menambahkan endpoint Tailscale **1**
* Menghentikan dukungan untuk go1.22 **2**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Karena kendala pemeliharaan, kompilasi sing-box 1.12.0 memerlukan setidaknya Go 1.23.

Untuk pengguna Windows 7, berkas biner lama kini tetap dikompilasi dengan Go 1.23 dan patch dari [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Perbaikan dan penyempurnaan

_Versi ini menggantikan 1.11.2 karena bug dalam proses integrasi berkelanjutan menyebabkan berkas biner yang keliru dirilis._

#### 1.12.0-alpha.5

* Perbaikan dan penyempurnaan

### 1.11.1

* Perbaikan dan penyempurnaan

#### 1.12.0-alpha.2

* Memperbarui quic-go ke v0.49.0
* Perbaikan dan penyempurnaan

#### 1.12.0-alpha.1

* Menata ulang server DNS **1**
* Menambahkan opsi resolver domain**2**
* Menambahkan opsi rute untuk fragmentasi TLS **3**
* Menambahkan opsi sertifikat **4**

**1**:

Server DNS ditata ulang untuk meningkatkan performa dan skalabilitas.

Lihat [server DNS](/configuration/dns/server/).

Untuk migrasi, lihat [Migrasi ke format server DNS baru](/migration/#migrasi-ke-format-server-dns-baru-migrate-to-new-dns-server-formats).

Dukungan format lama akan dihapus di sing-box 1.14.0.

**2**:

Aturan DNS `outbound` lama sudah usang dan dapat digantikan oleh opsi baru `domain_resolver`.

Lihat [Field Dial](/configuration/shared/dial/#domain_resolver) dan [Rute](/configuration/route/#default_domain_resolver).

Untuk migrasi, lihat [Migrasi item aturan DNS outbound ke resolver domain](/migration/#migrasi-item-aturan-dns-outbound-ke-resolver-domain-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Opsi rute fragmentasi TLS yang baru memungkinkan Anda memecah handshake TLS untuk melewati firewall.

Fitur ini ditujukan untuk melewati firewall sederhana yang menggunakan **pencocokan paket teks biasa** dan sebaiknya tidak digunakan untuk menghindari penyensoran yang sesungguhnya.

Karena fitur ini tidak dirancang untuk mengutamakan performa, gunakan hanya untuk nama server yang diketahui diblokir dan hindari penerapannya pada semua koneksi.

Lihat [Aksi Rute](/configuration/route/rule_action/#tls_fragment).

**4**:

Opsi sertifikat baru memungkinkan Anda mengelola daftar default sertifikat CA X509 tepercaya.

Untuk daftar sertifikat sistem, kami memperbaiki masalah yang menyebabkan Go tidak membaca sertifikat tepercaya Android dengan benar.

Anda juga dapat menggunakan Mozilla Included List atau menambahkan sendiri sertifikat tepercaya.

Lihat [Sertifikat](/configuration/certificate/).

### 1.11.0

Berikut perubahan penting sejak 1.10.

* Memperkenalkan aksi aturan **1**
* Meningkatkan kompatibilitas tun **3**
* Menggabungkan opsi rute ke dalam aksi rute **4**
* Menambahkan item aturan `network_type`, `network_is_expensive`, dan `network_is_constrainted` **5**
* Menambahkan dukungan penyambungan melalui beberapa jaringan **6**
* Menambahkan opsi DNS `cache_capacity` **7**
* Menambahkan opsi rute `override_address` dan `override_port` **8**
* Meningkatkan outbound WireGuard menjadi endpoint **9**
* Menambahkan dukungan GSO UDP untuk WireGuard
* Membuat GSO adaptif **10**
* Menambahkan opsi rute untuk batas waktu UDP **11**
* Menambahkan opsi penyamaran untuk Hysteria2 **12**
* Menambahkan perintah `rule-set merge`
* Menambahkan dukungan perpindahan port untuk Hysteria2 **13**
* Pembaruan perilaku `ignore_client_bandwidth` Hysteria2 **14**

**1**:

Aksi aturan baru menggantikan field inbound lama dan field outbound khusus serta dapat digunakan untuk pra-pencocokan **2**.

Lihat [Aturan](/configuration/route/rule/), [Aksi Aturan](/configuration/route/rule_action/), [Aturan DNS](/configuration/dns/rule/), dan [Aksi Aturan DNS](/configuration/dns/rule_action/).

Untuk migrasi, lihat [Migrasi outbound khusus lama ke aksi aturan](/migration/#migrasi-koneksi-keluar-khusus-lama-ke-aksi-aturan-migrate-legacy-special-outbounds-to-rule-actions), [Migrasi field inbound lama ke aksi aturan](/migration/#migrasi-field-koneksi-masuk-lama-ke-aksi-aturan-migrate-legacy-inbound-fields-to-rule-actions), dan [Migrasi opsi rute DNS lama ke aksi aturan](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Mirip dengan pra-pencocokan di Surge.

Secara khusus, aksi aturan baru memungkinkan Anda menolak koneksi sebelum tersambung dengan mengirim TCP RST (untuk koneksi TCP) dan ICMP port unreachable (untuk paket UDP) guna meningkatkan kompatibilitas tun.

Lihat [Aksi Aturan](/configuration/route/rule_action/).

**3**:

Saat stack tun `gvisor` aktif, permintaan yang lolos perutean pun tidak perlu menghasilkan koneksi masuk jika koneksi keluar gagal dibuat. Sebagai gantinya, TCP RST akan dikirim.

**4**:

Opsi rute dalam aksi rute DNS tidak lagi dianggap usang. Lihat [Aksi Rute DNS](/configuration/dns/rule_action/).

Selain itu, `udp_disable_domain_unmapping` dan `udp_connect` kini juga dapat dikonfigurasi dalam aksi rute. Lihat [Aksi Rute](/configuration/route/rule_action/).

**5**:

Di klien grafis, item aturan perutean baru memungkinkan Anda mencocokkan jenis jaringan (Wi-Fi, seluler, dan lainnya), apakah jaringan berbiaya tinggi, dan apakah Mode Data Rendah aktif.

Lihat [Aturan Rute](/configuration/route/rule/), [Aturan Rute DNS](/configuration/dns/rule/), dan [Aturan Headless](/configuration/rule-set/headless-rule/).

**6**:

Mirip dengan strategi Surge.

Opsi baru memungkinkan Anda terhubung melalui beberapa antarmuka jaringan, memprioritaskan atau hanya menggunakan satu jenis antarmuka, serta mengatur batas waktu sebelum beralih ke antarmuka lain.

Lihat [Field Dial](/configuration/shared/dial/#network_strategy), [Aksi Aturan](/configuration/route/rule_action/#network_strategy), dan [Rute](/configuration/route/#default_network_strategy).

**7**:

Lihat [DNS](/configuration/dns/#cache_capacity).

**8**:

Lihat [Aksi Aturan](/configuration/route/rule_action/#override_address) dan [Migrasi field penimpaan tujuan ke opsi rute](/migration/#migrasi-field-penimpaan-tujuan-ke-opsi-rute-migrate-destination-override-fields-to-route-options).

**9**:

Endpoint WireGuard baru menggabungkan kemampuan inbound dan outbound. Outbound lama akan dihapus di sing-box 1.13.0.

Lihat [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/), dan [Migrasi field outbound WireGuard ke opsi rute](/migration/#migrasi-koneksi-keluar-wireguard-ke-endpoint-migrate-wireguard-outbound-to-endpoint).

**10**:

Untuk outbound dan endpoint WireGuard, GSO akan otomatis diaktifkan jika tersedia. Lihat [Outbound WireGuard](/configuration/outbound/wireguard/#gso).

Untuk TUN, GSO telah dihapus. Lihat [Fitur Usang](/deprecated/#opsi-gso-di-tun).

**11**:

Lihat [Aksi Aturan](/configuration/route/rule_action/#udp_timeout).

**12**:

Lihat [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Lihat [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Jika `up_mbps` dan `down_mbps` diatur, `ignore_client_bandwidth` justru mencegah klien menggunakan kontrol kemacetan BBR.

### 1.10.7

* Perbaikan dan penyempurnaan

#### 1.11.0-beta.20

* Pembaruan perilaku `ignore_client_bandwidth` Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

Jika `up_mbps` dan `down_mbps` diatur, `ignore_client_bandwidth` justru mencegah klien menggunakan kontrol kemacetan BBR.

Lihat [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Menambahkan dukungan perpindahan port untuk Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Memungkinkan penambahan kumpulan alamat rute dan pengecualian ke rute **1**
* Perbaikan dan penyempurnaan

**1**:

Jika `auto_redirect` tidak aktif, `route[_exclude]_address_set` langsung ditambahkan ke rute tun (setara dengan `route[_exclude]_address`).

Perlu diperhatikan bahwa fitur ini **tidak berfungsi di klien grafis Android** karena VpnService Android tidak dapat menangani banyak rute (DeadSystemException). Fitur ini berfungsi dengan baik di semua klien baris perintah dan platform Apple.

Lihat [route_address_set](/configuration/inbound/tun/#route_address_set) dan [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Menambahkan perintah `rule-set merge`
* Perbaikan dan penyempurnaan

#### 1.11.0-beta.3

* Menambahkan opsi penyamaran untuk Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Memperbarui quic-go ke v0.48.2
* Perbaikan dan penyempurnaan

#### 1.11.0-alpha.22

* Menambahkan opsi rute untuk batas waktu UDP **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Aksi Aturan](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Menambahkan dukungan GSO UDP untuk WireGuard
* Membuat GSO adaptif **1**

**1**:

Untuk outbound dan endpoint WireGuard, GSO akan otomatis diaktifkan jika tersedia. Lihat [Outbound WireGuard](/configuration/outbound/wireguard/#gso).

Untuk TUN, GSO telah dihapus. Lihat [Fitur Usang](/deprecated/#opsi-gso-di-tun).

#### 1.11.0-alpha.19

* Meningkatkan outbound WireGuard menjadi endpoint **1**
* Perbaikan dan penyempurnaan

**1**:

Endpoint WireGuard baru menggabungkan kemampuan inbound dan outbound. Outbound lama akan dihapus di sing-box 1.13.0.

Lihat [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/), dan [Migrasi field outbound WireGuard ke opsi rute](/migration/#migrasi-koneksi-keluar-wireguard-ke-endpoint-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Menambahkan peringatan untuk fitur usang
* Memperbaiki penerusan koneksi WebSocket melalui proksi pada inbound HTTP/mixed
* Perbaikan dan penyempurnaan

#### 1.11.0-alpha.18

* Perbaikan dan penyempurnaan

#### 1.11.0-alpha.16

* Menambahkan opsi DNS `cache_capacity` **1**
* Menambahkan opsi rute `override_address` dan `override_port` **2**
* Perbaikan dan penyempurnaan

**1**:

Lihat [DNS](/configuration/dns/#cache_capacity).

**2**:

Lihat [Aksi Aturan](/configuration/route/rule_action/#override_address) dan [Migrasi field penimpaan tujuan ke opsi rute](/migration/#migrasi-field-penimpaan-tujuan-ke-opsi-rute-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Menyempurnakan penyambungan melalui beberapa jaringan **1**
* Perbaikan dan penyempurnaan

**1**:

Opsi baru memungkinkan Anda mengatur strategi jaringan secara fleksibel.

Lihat [Field Dial](/configuration/shared/dial/#network_strategy), [Aksi Aturan](/configuration/route/rule_action/#network_strategy), dan [Rute](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Menambahkan dukungan penyambungan melalui beberapa jaringan **1**
* Perbaikan dan penyempurnaan

**1**:

Mirip dengan strategi Surge.

Opsi baru memungkinkan Anda terhubung melalui beberapa antarmuka jaringan, memprioritaskan atau hanya menggunakan satu jenis antarmuka, serta mengatur batas waktu sebelum beralih ke antarmuka lain.

Lihat [Field Dial](/configuration/shared/dial/#network_strategy), [Aksi Aturan](/configuration/route/rule_action/#network_strategy), dan [Rute](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Perbaikan dan penyempurnaan

#### 1.11.0-alpha.12

* Menggabungkan opsi rute ke dalam aksi rute **1**
* Menambahkan item aturan `network_type`, `network_is_expensive`, dan `network_is_constrainted` **2**
* Perbaikan dan penyempurnaan

**1**:

Opsi rute dalam aksi rute DNS tidak lagi dianggap usang. Lihat [Aksi Rute DNS](/configuration/dns/rule_action/).

Selain itu, `udp_disable_domain_unmapping` dan `udp_connect` kini juga dapat dikonfigurasi dalam aksi rute. Lihat [Aksi Rute](/configuration/route/rule_action/).

**2**:

Di klien grafis, item aturan perutean baru memungkinkan Anda mencocokkan jenis jaringan (Wi-Fi, seluler, dan lainnya), apakah jaringan berbiaya tinggi, dan apakah Mode Data Rendah aktif.

Lihat [Aturan Rute](/configuration/route/rule/), [Aturan Rute DNS](/configuration/dns/rule/), dan [Aturan Headless](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Meningkatkan kompatibilitas tun **1**
* Perbaikan dan penyempurnaan

**1**:

Saat stack tun `gvisor` aktif, permintaan yang lolos perutean pun tidak perlu menghasilkan koneksi masuk jika koneksi keluar gagal dibuat. Sebagai gantinya, TCP RST akan dikirim.

#### 1.11.0-alpha.7

* Memperkenalkan aksi aturan **1**

**1**:

Aksi aturan baru menggantikan field inbound lama dan field outbound khusus serta dapat digunakan untuk pra-pencocokan **2**.

Lihat [Aturan](/configuration/route/rule/), [Aksi Aturan](/configuration/route/rule_action/), [Aturan DNS](/configuration/dns/rule/), dan [Aksi Aturan DNS](/configuration/dns/rule_action/).

Untuk migrasi, lihat [Migrasi outbound khusus lama ke aksi aturan](/migration/#migrasi-koneksi-keluar-khusus-lama-ke-aksi-aturan-migrate-legacy-special-outbounds-to-rule-actions), [Migrasi field inbound lama ke aksi aturan](/migration/#migrasi-field-koneksi-masuk-lama-ke-aksi-aturan-migrate-legacy-inbound-fields-to-rule-actions), dan [Migrasi opsi rute DNS lama ke aksi aturan](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Mirip dengan pra-pencocokan di Surge.

Secara khusus, aksi aturan baru memungkinkan Anda menolak koneksi sebelum tersambung dengan mengirim TCP RST (untuk koneksi TCP) dan ICMP port unreachable (untuk paket UDP) guna meningkatkan kompatibilitas tun.

Lihat [Aksi Aturan](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Memperbarui quic-go ke v0.48.1
* Memperbaiki pengaturan gateway untuk tun
* Perbaikan dan penyempurnaan

#### 1.11.0-alpha.2

* Menambahkan peringatan saat fitur usang digunakan
* Perbaikan dan penyempurnaan

#### 1.11.0-alpha.1

* Memperbarui quic-go ke v0.48.0
* Perbaikan dan penyempurnaan

### 1.10.1

* Perbaikan dan penyempurnaan

### 1.10.0

Berikut perubahan penting sejak 1.9.

* Memperkenalkan pengalihan otomatis **1**
* Menambahkan dukungan Filter DNS AdGuard **2**
* Menggabungkan field alamat TUN **3**
* Menambahkan opsi khusus untuk `auto-route` dan `auto-redirect` **4**
* Menghentikan dukungan untuk go1.18 dan go1.19 **5**
* Menambahkan dukungan koma di akhir daftar dan objek dalam konfigurasi JSON
* Menyempurnakan pendeteksi protokol **6**
* Menambahkan tipe rule-set baru `inline` **7**
* Menambahkan opsi kontrol akses untuk Clash API **8**
* Menambahkan item aturan filter alamat DNS `rule_set_ip_cidr_accept_empty` **9**
* Menambahkan dukungan pemuatan ulang otomatis untuk rule-set lokal
* Memperbarui penggunaan fsnotify **10**
* Menambahkan dukungan alamat IP untuk perintah `rule-set match`
* Menambahkan perintah `rule-set decompile`
* Menambahkan item aturan `process_path_regex`
* Memperbarui uTLS ke v1.6.7 **11**
* Mengoptimalkan penggunaan memori rule-set **12**

**1**:

Fitur pengalihan otomatis yang baru memungkinkan TUN mengatur pengalihan koneksi secara otomatis untuk meningkatkan performa proksi.

Saat pengalihan otomatis aktif, opsi kumpulan alamat rute yang baru memungkinkan Anda menerapkan aturan CIDR IP tujuan dari rule-set tertentu ke firewall secara otomatis.

Bergantung pada konfigurasi, lalu lintas ke tujuan yang tercantum atau yang tidak tercantum akan melewati jaringan tanpa melalui rute sing-box. Ini meningkatkan performa, misalnya dengan mempertahankan akselerasi perangkat keras untuk lalu lintas langsung di router.

Lihat [TUN](/configuration/inbound/tun).

**2**:

Fitur baru ini memungkinkan Anda menggunakan daftar Filter DNS AdGuard di sing-box tanpa AdGuard Home.

Lihat [Filter DNS AdGuard](/configuration/rule-set/adguard/).

**3**:

Lihat [Migrasi](/migration/#field-alamat-tun-digabungkan-tun-address-fields-are-merged).

**4**:

Lihat [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark), dan [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Karena kendala pemeliharaan, kompilasi sing-box 1.10.0 memerlukan setidaknya Go 1.20.

**6**:

Menambahkan pendeteksi BitTorrent, DTLS, RDP, dan SSH.

Pendeteksi QUIC kini dapat mengekstrak nama server dengan benar dari permintaan Chromium dan mengenali klien QUIC umum, termasuk Chromium, Safari, Firefox, dan quic-go (termasuk uquic yang menyamar sebagai Chrome).

**7**:

Tipe [rule-set](/configuration/rule-set/) baru, inline, yang kini juga menjadi tipe default, memungkinkan Anda menulis aturan headless secara langsung tanpa membuat berkas rule-set.

**8**:

Opsi kontrol akses baru memungkinkan Anda mengizinkan dasbor Clash mengakses Clash API di jaringan lokal serta membatasi secara manual situs web yang dapat mengakses API tanpa harus memberikan akses kepada semua pihak.

Lihat [Clash API](/configuration/experimental/clash-api/).

**9**:

Lihat [Aturan DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box kini menggunakan fsnotify dengan benar dan tetap memantau berkas target jika berkas tersebut dihapus atau dibuat ulang melalui penggantian nama (misalnya `mv`).

Perubahan ini memengaruhi semua opsi jalur yang mendukung pemuatan ulang, termasuk `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path`, dan `rule_set.path`.

**11**:

Beberapa sidik jari chrome lama telah dihapus dan akan otomatis beralih ke chrome. Lihat [utls](/configuration/shared/tls#utls).

**12**:

Lihat [Format Sumber](/configuration/rule-set/source-format/#version).

### 1.9.7

* Perbaikan dan penyempurnaan

#### 1.10.0-beta.11

* Memperbarui uTLS ke v1.6.7 **1**

**1**:

Beberapa sidik jari chrome lama telah dihapus dan akan otomatis beralih ke chrome. Lihat [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Menambahkan item aturan `process_path_regex`
* Perbaikan dan penyempurnaan

_Versi mandiri sing-box untuk macOS (>=1.9.5/<1.10.0-beta.11) kini gagal dimulai tanpa pesan kesalahan. Anda harus memberikan izin **Akses Disk Penuh** secara manual kepada ekstensi sistem agar aplikasi dapat dimulai. Hal ini mungkin disebabkan oleh perubahan kebijakan keamanan Apple. Kami akan memberi tahu pengguna tentang hal ini di versi mendatang._

### 1.9.6

* Perbaikan dan penyempurnaan

### 1.9.5

* Memperbarui quic-go ke v0.47.0
* Memperbaiki dialer direct yang gagal meresolusi domain
* Memperbaiki masalah tidak dikembalikannya kesalahan saat hasil pembacaan cache DNS kosong
* Memperbaiki kompilasi dengan go1.23
* Memperbaiki pendeteksi stream
* Memperbaiki pengalihan yang keliru di clash-api
* Memperbaiki kebocoran kanal peristiwa WireGuard
* Memperbaiki koneksi dalam cache yang mengabaikan tenggat pembacaan
* Memperbaiki masalah terpilihnya antarmuka yang terputus sebagai antarmuka default di Windows
* Memperbarui ID bundel untuk klien platform Apple **1**

**1**:

Lihat [Migrasi](/migration/#pembaruan-bundle-identifier-di-klien-platform-apple-bundle-identifier-updates-in-apple-platform-clients).

Kami masih berupaya mengembalikan semua aplikasi sing-box ke App Store dan memperkirakan prosesnya selesai dalam satu minggu. SFI sudah tersedia di App Store dan aplikasi lainnya di TestFlight.

#### 1.10.0-beta.8

* Perbaikan dan penyempurnaan

_Dengan bantuan seorang warganet, kami sedang mengupayakan kembalinya aplikasi sing-box ke App Store. Prosesnya diperkirakan selesai dalam satu bulan. Aplikasi sudah tersedia di TestFlight._

#### 1.10.0-beta.7

* Memperbarui quic-go ke v0.47.0
* Perbaikan dan penyempurnaan

#### 1.10.0-beta.6

* Menambahkan pendeteksi RDP
* Perbaikan dan penyempurnaan

#### 1.10.0-beta.5

* Menambahkan dukungan PNA untuk [Clash API](/configuration/experimental/clash-api/)
* Perbaikan dan penyempurnaan

#### 1.10.0-beta.3

* Menambahkan pendeteksi SSH
* Perbaikan dan penyempurnaan

#### 1.10.0-beta.2

* Mengompilasi dengan go1.23
* Perbaikan dan penyempurnaan

### 1.9.4

* Memperbarui quic-go ke v0.46.0
* Memperbarui kontrol kemacetan BBR Hysteria2
* Memfilter ipv4hint/ipv6hint pada record HTTPS berdasarkan strategi domain
* Memperbaiki masalah aplikasi tertutup tiba-tiba di Android saat menggunakan aturan proses
* Memperbaiki aturan filter alamat yang menerima kueri non-IP
* Memperbaiki server UDP untuk inbound Shadowsocks AEAD multipengguna
* Memperbaiki nilai default NextProtos untuk transpor QUIC V2Ray
* Memperbaiki nilai akhir default pada opsi konfigurasi rentang port
* Memperbaiki pengaturan ulang transpor V2Ray
* Memperbaiki panic akibat pembuatan kunci duplikat untuk `domain_suffix` oleh rule-set
* Memperbaiki kebocoran koneksi UDP saat mendeteksi protokol
* Perbaikan dan penyempurnaan

_Karena masalah pada akun pengembang Apple kami, aplikasi sing-box di platform Apple untuk sementara tidak dapat diunduh atau diperbarui. Jika perusahaan atau organisasi Anda bersedia membantu kami kembali ke App Store, silakan [hubungi kami](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Memperbarui quic-go ke v0.46.0
* Perbaikan dan penyempurnaan

#### 1.10.0-alpha.25

* Menambahkan dukungan Filter DNS AdGuard **1**

**1**:

Fitur baru ini memungkinkan Anda menggunakan daftar Filter DNS AdGuard di sing-box tanpa AdGuard Home.

Lihat [Filter DNS AdGuard](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Menambahkan dukungan Chromium untuk pendeteksi QUIC
* Menambahkan dukungan deteksi jenis klien pada pendeteksi QUIC **1**
* Perbaikan dan penyempurnaan

**1**:

Pendeteksi QUIC kini dapat mengekstrak nama server dengan benar dari permintaan Chromium dan mengenali klien QUIC umum, termasuk Chromium, Safari, Firefox, dan quic-go (termasuk uquic yang menyamar sebagai Chrome).

Lihat [Deteksi Protokol](/configuration/route/sniff/) dan [Aturan Rute](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Mengoptimalkan penggunaan memori rule-set **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Format Sumber](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Menambahkan pendeteksi DTLS
* Perbaikan dan penyempurnaan

#### 1.10.0-alpha.19

* Menambahkan perintah `rule-set decompile`
* Menambahkan dukungan alamat IP untuk perintah `rule-set match`
* Perbaikan dan penyempurnaan

#### 1.10.0-alpha.18

* Menambahkan tipe rule-set baru `inline` **1**
* Menambahkan dukungan pemuatan ulang otomatis untuk rule-set lokal
* Memperbarui penggunaan fsnotify **2**
* Perbaikan dan penyempurnaan

**1**:

Tipe [rule-set](/configuration/rule-set/) baru, inline, yang kini juga menjadi tipe default, memungkinkan Anda menulis aturan headless secara langsung tanpa membuat berkas rule-set.

**2**:

sing-box kini menggunakan fsnotify dengan benar dan tetap memantau berkas target jika berkas tersebut dihapus atau dibuat ulang melalui penggantian nama (misalnya `mv`).

Perubahan ini memengaruhi semua opsi jalur yang mendukung pemuatan ulang, termasuk `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path`, dan `rule_set.path`.

#### 1.10.0-alpha.17

* Beberapa perubahan yang agak kacau **1**
* Nama item aturan `rule_set_ipcidr_match_source` diubah **2**
* Menambahkan item aturan filter alamat DNS `rule_set_ip_cidr_accept_empty` **3**
* Memperbarui quic-go ke v0.45.1
* Perbaikan dan penyempurnaan

**1**:

Mungkin ada yang tidak berfungsi. Mohon laporkan setiap masalah yang Anda temukan di versi ini.

**2**:

Nama item aturan rute dan DNS `rule_set_ipcidr_match_source` diubah menjadi `rule_set_ip_cidr_match_source`. Nama lama akan dihapus di sing-box 1.11.0.

**3**:

Lihat [Aturan DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Menambahkan opsi khusus untuk `auto-route` dan `auto-redirect` **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark), dan [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Menggabungkan field alamat TUN **1**
* Menambahkan dukungan kumpulan alamat rute untuk pengalihan otomatis **2**

**1**:

Lihat [Migrasi](/migration/#field-alamat-tun-digabungkan-tun-address-fields-are-merged).

**2**:

Fitur baru ini memungkinkan Anda menerapkan aturan CIDR IP tujuan dalam rule-set yang ditentukan ke firewall secara otomatis.

Bergantung pada konfigurasi, lalu lintas ke tujuan yang tercantum atau yang tidak tercantum akan melewati jaringan tanpa melalui rute sing-box. Ini meningkatkan performa, misalnya dengan mempertahankan akselerasi perangkat keras untuk lalu lintas langsung di router.

Lihat [route_address_set](/configuration/inbound/tun/#route_address_set) dan [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Memperbaiki pengalihan otomatis yang salah mengonfigurasi rantai forward nftables
* Perbaikan dan penyempurnaan

### 1.9.3

* Perbaikan dan penyempurnaan

#### 1.10.0-alpha.10

* Perbaikan dan penyempurnaan

### 1.9.2

* Perbaikan dan penyempurnaan

#### 1.10.0-alpha.8

* Menghentikan dukungan untuk go1.18 dan go1.19 **1**
* Memperbarui quic-go ke v0.45.0
* Memperbarui kontrol kemacetan BBR Hysteria2
* Perbaikan dan penyempurnaan

**1**:

Karena kendala pemeliharaan, kompilasi sing-box 1.10.0 memerlukan setidaknya Go 1.20.

### 1.9.1

* Perbaikan dan penyempurnaan

#### 1.10.0-alpha.7

* Perbaikan dan penyempurnaan

#### 1.10.0-alpha.5

* Menyempurnakan pengalihan otomatis **1**

**1**:

Menambahkan dukungan nftables dan pengalihan DNS.

Inbound Tun dengan `auto_route` dan `auto_redirect` kini berfungsi sebagaimana mestinya di router **tanpa intervensi manual**.

#### 1.10.0-alpha.4

* Memperbaiki pengalihan otomatis **1**
* Menyempurnakan perutean otomatis di Linux **2**

**1**:

Inbound Tun dengan `auto_route` dan `auto_redirect` kini berfungsi sebagaimana mestinya di router.

**2**:

Inbound Tun dengan `auto_route` dan `strict_route` kini berfungsi sebagaimana mestinya di router dan server, tetapi penggunaan [exclude_interface](/configuration/inbound/tun/#exclude_interface) perlu diperbarui.

#### 1.10.0-alpha.2

* Memindahkan pengalihan otomatis ke Tun **1**
* Perbaikan dan penyempurnaan

**1**:

Menambahkan dukungan Linux.

Lihat [Tun](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Menambahkan dukungan koma di akhir daftar dan objek dalam konfigurasi JSON
* Menambahkan pengalihan otomatis sederhana untuk Android **1**
* Menambahkan pendeteksi BitTorrent **2**

**1**:

Fitur ini memungkinkan Anda menggunakan inbound redirect di klien Android sing-box dan secara otomatis mengatur pengalihan TCP IPv4 melalui su.

Ini mungkin meredakan gejala sebagian penderita OCD yang menganggap redirect lebih hemat daya daripada proksi HTTP sistem.

Lihat [Redirect](/configuration/inbound/redirect/).

**2**:

Lihat [Deteksi Protokol](/configuration/route/sniff/).

### 1.9.0

* Perbaikan dan penyempurnaan

Berikut perubahan penting sejak 1.8.

* Pembaruan perilaku `domain_suffix` **1**
* Pembaruan format `process_path` di Windows **2**
* Menambahkan item aturan DNS untuk filter alamat **3**
* Menambahkan dukungan opsi DNS `client-subnet` **4**
* Menambahkan dukungan cache untuk respons DNS yang ditolak **5**
* Menambahkan opsi proksi HTTP platform `bypass_domain` dan `search_domain` **6**
* Melengkapi item `rule_set_ipcidr_match_source` yang hilang dalam aturan DNS **7**
* Menangani peristiwa daya Windows
* Selalu menonaktifkan cache untuk transpor DNS fake-ip jika `dns.independent_cache` dinonaktifkan
* Menyempurnakan perilaku pemotongan respons DNS
* Memperbarui protokol Hysteria
* Memperbarui quic-go ke v0.43.1
* Memperbarui gVisor ke 20240422.0
* Memitigasi serangan TunnelVision **8**

**1**:

Lihat [Migrasi](/migration/#pembaruan-perilaku-domain_suffix-domain_suffix-behavior-update).

**2**:

Lihat [Migrasi](/migration/#pembaruan-format-process_path-di-windows-process_path-format-update-on-windows).

**3**:

Fitur DNS baru memungkinkan Anda mengecualikan situs web Tiongkok dari proksi dengan lebih tepat melalui **kebocoran DNS**. Jangan gunakan DNS lokal tanpa enkripsi jika menggunakan metode ini.

Lihat [Field Filter Alamat Lama](/configuration/dns/rule#field-filter-alamat-lama-legacy-address-filter-fields).

[Contoh klien](/manual/proxy/client#penggunaan-bypass-lalu-lintas-untuk-pengguna-tiongkok) telah diperbarui.

**4**:

Lihat [DNS](/configuration/dns), [Server DNS](/configuration/dns/server), dan [Aturan DNS](/configuration/dns/rule).

Karena fitur ini mencegah kebocoran permintaan DNS dalam skenario yang disebutkan di `alpha.1`, [contoh klien](/manual/proxy/client#penggunaan-bypass-lalu-lintas-untuk-pengguna-tiongkok) telah diperbarui.

**5**:

Fitur baru ini memungkinkan Anda menyimpan hasil pemeriksaan [Field Filter Alamat Lama](/configuration/dns/rule/#field-filter-alamat-lama-legacy-address-filter-fields) dalam cache hingga kedaluwarsa.

**6**:

Lihat inbound [TUN](/configuration/inbound/tun).

**7**:

Lihat [Aturan DNS](/configuration/dns/rule/).

**8**:

Lihat [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Perbaikan dan penyempurnaan

#### 1.9.0-rc.20

* Memprioritaskan `*_route_address` dalam perutean otomatis Linux
* Memperbaiki `*_route_address` dalam perutean otomatis Darwin

#### 1.8.14

* Memperbaiki panic di Hysteria2
* Perbaikan dan penyempurnaan

#### 1.9.0-rc.18

* Menambahkan dukungan prefiks khusus dalam opsi subnet klien EDNS0
* Memperbaiki masalah Hysteria2 yang berhenti tiba-tiba
* Memperbaiki kerusakan `store_rdrc`
* Memperbarui quic-go ke v0.43.1
* Perbaikan dan penyempurnaan

#### 1.9.0-rc.16

* Memitigasi serangan TunnelVision **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Perbaikan dan penyempurnaan

#### 1.8.13

* Memperbaiki pemetaan fake-ip
* Perbaikan dan penyempurnaan

#### 1.9.0-rc.14

* Perbaikan dan penyempurnaan

#### 1.9.0-rc.13

* Memperbarui protokol Hysteria
* Memperbarui quic-go ke v0.43.0
* Memperbarui gVisor ke 20240422.0
* Perbaikan dan penyempurnaan

#### 1.8.12

* Repositori resmi APT dan DNF kini tersedia **1**
* Memperbaiki MTU paket untuk protokol berbasis QUIC
* Perbaikan dan penyempurnaan

**1**:

Tersedia versi stabil dan beta. Lihat <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Perbaikan dan penyempurnaan

#### 1.8.11

* Perbaikan dan penyempurnaan

#### 1.8.10

* Perbaikan dan penyempurnaan

#### 1.9.0-beta.17

* Memperbarui `quic-go` ke v0.42.0
* Perbaikan dan penyempurnaan

#### 1.9.0-beta.16

* Perbaikan dan penyempurnaan

_Distribusi kami melalui TestFlight untuk sementara diblokir oleh Apple (mungkin karena terlalu banyak versi beta). Saat ini Anda tidak dapat bergabung dalam pengujian, memasang, atau memperbarui aplikasi sing-box beta. Mohon bersabar selama masalah ini ditangani._

#### 1.9.0-beta.14

* Memperbarui gVisor ke 20240212.0-65-g71212d503
* Perbaikan dan penyempurnaan

#### 1.8.9

* Perbaikan dan penyempurnaan

#### 1.8.8

* Perbaikan dan penyempurnaan

#### 1.9.0-beta.7

* Perbaikan dan penyempurnaan

#### 1.9.0-beta.6

* Memperbaiki item aturan DNS untuk filter alamat **1**
* Memperbaiki outbound DNS yang mengembalikan data keliru
* Perbaikan dan penyempurnaan

**1**:

Memperbaiki masalah yang menyebabkan aturan DNS untuk filter alamat keliru ditolak dalam kondisi tertentu. Jika Anda mengaktifkan `store_rdrc` untuk menyimpan hasil, pertimbangkan untuk mengosongkan berkas cache.

#### 1.8.7

* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.15

* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.14

* Menyempurnakan perilaku pemotongan respons DNS
* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.13

* Perbaikan dan penyempurnaan

#### 1.8.6

* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.12

* Menangani peristiwa daya Windows
* Selalu menonaktifkan cache untuk transpor DNS fake-ip jika `dns.independent_cache` dinonaktifkan
* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.11

* Melengkapi item `rule_set_ipcidr_match_source` yang hilang dalam aturan DNS **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [Aturan DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Menambahkan opsi proksi HTTP platform `bypass_domain` dan `search_domain` **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat inbound [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Menambahkan dukungan cache untuk respons DNS yang ditolak **1**
* Perbaikan dan penyempurnaan

**1**:

Fitur baru ini memungkinkan Anda menyimpan hasil pemeriksaan [Field Filter Alamat Lama](/configuration/dns/rule/#field-filter-alamat-lama-legacy-address-filter-fields) dalam cache hingga kedaluwarsa.

#### 1.9.0-alpha.7

* Memperbarui gVisor ke 20240206.0
* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.6

* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.3

* Memperbarui `quic-go` ke v0.41.0
* Perbaikan dan penyempurnaan

#### 1.9.0-alpha.2

* Menambahkan dukungan opsi DNS `client-subnet` **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [DNS](/configuration/dns), [Server DNS](/configuration/dns/server), dan [Aturan DNS](/configuration/dns/rule).

Karena fitur ini mencegah kebocoran permintaan DNS dalam skenario yang disebutkan di `alpha.1`, [contoh klien](/manual/proxy/client#penggunaan-bypass-lalu-lintas-untuk-pengguna-tiongkok) telah diperbarui.

#### 1.9.0-alpha.1

* Pembaruan perilaku `domain_suffix` **1**
* Pembaruan format `process_path` di Windows **2**
* Menambahkan item aturan DNS untuk filter alamat **3**

**1**:

Lihat [Migrasi](/migration/#pembaruan-perilaku-domain_suffix-domain_suffix-behavior-update).

**2**:

Lihat [Migrasi](/migration/#pembaruan-format-process_path-di-windows-process_path-format-update-on-windows).

**3**:

Fitur DNS baru memungkinkan Anda mengecualikan situs web Tiongkok dari proksi dengan lebih tepat melalui **kebocoran DNS**. Jangan gunakan DNS lokal tanpa enkripsi jika menggunakan metode ini.

Lihat [Field Filter Alamat Lama](/configuration/dns/rule#field-filter-alamat-lama-legacy-address-filter-fields).

[Contoh klien](/manual/proxy/client#penggunaan-bypass-lalu-lintas-untuk-pengguna-tiongkok) telah diperbarui.

#### 1.8.5

* Perbaikan dan penyempurnaan

#### 1.8.4

* Perbaikan dan penyempurnaan

#### 1.8.2

* Perbaikan dan penyempurnaan

#### 1.8.1

* Perbaikan dan penyempurnaan

### 1.8.0

* Perbaikan dan penyempurnaan

Berikut perubahan penting sejak 1.7.

* Memigrasikan berkas cache dari Clash API ke opsi terpisah **1**
* Memperkenalkan [rule-set](/configuration/rule-set/) **2**
* Menambahkan perintah `sing-box geoip`, `sing-box geosite`, dan `sing-box rule-set` **3**
* Mengizinkan aturan logis bertingkat **4**
* Memisahkan aturan `source_ip_is_private` dan `ip_is_private` **5**
* Menambahkan konteks pada pesan kesalahan dekode JSON **6**
* Menolak kueri fake-ip internal **7**
* Menambahkan dukungan GSO untuk TUN dan antarmuka sistem WireGuard **8**
* Menambahkan `idle_timeout` untuk outbound URLTest **9**
* Menambahkan deteksi loopback sederhana
* Mengoptimalkan penggunaan memori koneksi yang menganggur
* Memperbarui uTLS ke 1.5.4 **10**
* Memperbarui dependensi **11**

**1**:

Lihat [Berkas Cache](/configuration/experimental/cache-file/) dan [Migrasi](/migration/#migrasi-berkas-cache-dari-clash-api-ke-opsi-independen-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Rule-set adalah kumpulan aturan mandiri yang dapat dikompilasi ke format biner untuk meningkatkan performa. Dibandingkan dengan sumber daya GeoIP dan Geosite lama, rule-set dapat memuat lebih banyak jenis aturan, dimuat lebih cepat, menggunakan lebih sedikit memori, dan diperbarui secara otomatis.

Lihat [Rute#rule_set](/configuration/route/#rule_set), [Aturan Rute](/configuration/route/rule/), [Aturan DNS](/configuration/dns/rule/), [rule-set](/configuration/rule-set/), [Format Sumber](/configuration/rule-set/source-format/), dan [Aturan Headless](/configuration/rule-set/headless-rule/).

Untuk migrasi sumber daya GEO, lihat [Migrasi GeoIP ke rule-set](/migration/#migrasi-geoip-ke-set-aturan-migrate-geoip-to-rule-sets) dan [Migrasi Geosite ke rule-set](/migration/#migrasi-geosite-ke-set-aturan-migrate-geosite-to-rule-sets).

**3**:

Perintah baru mengelola sumber daya GeoIP, Geosite, dan rule-set serta membantu Anda memigrasikan sumber daya GEO ke rule-set.

**4**:

Aturan logis di dalam aturan rute, aturan DNS, dan aturan headless baru kini dapat berisi aturan logis lain.

**5**:

Kode negara `private` sebenarnya tidak pernah ada di GeoIP dan diimplementasikan secara internal di V2Ray. Karena GeoIP sudah usang, kami memisahkan aturan ini. Lihat [Migrasi](/migration/#migrasi-geoip-ke-set-aturan-migrate-geoip-to-rule-sets).

**6**:

Pesan kesalahan penguraian JSON kini menyertakan jalur kunci saat ini. Hanya berlaku jika dikompilasi dengan Go 1.21+.

**7**:

Semua kueri DNS internal kini melewati aturan DNS dengan `server` bertipe `fakeip`, dan `fakeip` tidak dapat lagi digunakan sebagai server DNS default.

Perubahan ini sengaja menghentikan penggunaan yang keliru dan pada dasarnya tidak memerlukan tindakan apa pun.

**8**:

Lihat inbound [TUN](/configuration/inbound/tun/) dan outbound [WireGuard](/configuration/outbound/wireguard/).

**9**:

Saat URLTest tidak aktif selama jangka waktu tertentu, pengujian latensi terjadwal akan dijeda.

**10**:

Menambahkan beberapa [sidik jari](/configuration/shared/tls#utls) baru. Selain itu, mulai rilis ini, uTLS memerlukan setidaknya Go 1.20.

**11**:

Memperbarui `cloudflare-tls`, `gomobile`, `smux`, `tfo-go`, dan `wireguard-go` ke versi terbaru, `quic-go` ke `0.40.1`, serta `gvisor` ke `20231204.0`

#### 1.8.0-rc.11

* Perbaikan dan penyempurnaan

#### 1.7.8

* Perbaikan dan penyempurnaan

#### 1.8.0-rc.10

* Perbaikan dan penyempurnaan

#### 1.7.7

* Memperbaiki perilaku validasi `path` pada transpor V2Ray **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [transpor V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Perbaikan dan penyempurnaan

#### 1.8.0-rc.3

* Memperbaiki perilaku validasi `path` pada transpor V2Ray **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [transpor V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Perbaikan dan penyempurnaan

#### 1.8.0-rc.1

* Perbaikan dan penyempurnaan

#### 1.8.0-beta.9

* Menambahkan deteksi loopback sederhana
* Perbaikan dan penyempurnaan

#### 1.7.5

* Perbaikan dan penyempurnaan

#### 1.8.0-alpha.17

* Menambahkan dukungan GSO untuk TUN dan antarmuka sistem WireGuard **1**
* Memperbarui uTLS ke 1.5.4 **2**
* Memperbarui dependensi **3**
* Perbaikan dan penyempurnaan

**1**:

Lihat inbound [TUN](/configuration/inbound/tun/) dan outbound [WireGuard](/configuration/outbound/wireguard/).

**2**:

Menambahkan beberapa [sidik jari](/configuration/shared/tls#utls) baru. Selain itu, mulai rilis ini, uTLS memerlukan setidaknya Go 1.20.

**3**:

Memperbarui `cloudflare-tls`, `gomobile`, `smux`, `tfo-go`, dan `wireguard-go` ke versi terbaru serta `gvisor` ke `20231204.0`

Mungkin ada yang tidak berfungsi. Semoga berhasil!

#### 1.7.4

* Perbaikan dan penyempurnaan

_Karena waktu tunggu yang lama, versi ini dirilis tanpa menunggu persetujuan App Store Apple sehingga pembaruan untuk platform Apple akan tertunda._

#### 1.8.0-alpha.16

* Perbaikan dan penyempurnaan

#### 1.8.0-alpha.15

* Beberapa perubahan yang agak kacau **1**
* Perbaikan dan penyempurnaan

**1**:

Pengoptimalan penggunaan memori koneksi yang menganggur ini mungkin berdampak pada protokol berikut.

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Server proksi HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksing | ✗ | ✓ |
| TLS biasa (Trojan/VLESS tanpa subprotokol tambahan) | ✓ | /                |
| Protokol lain | ✗ | ✗ |

Pada saat yang sama, semua fitur yang sudah ada mungkin saja bermasalah. Mohon laporkan setiap masalah yang Anda temukan di versi ini.

#### 1.8.0-alpha.13

* Perbaikan dan penyempurnaan

#### 1.8.0-alpha.10

* Menambahkan `idle_timeout` untuk outbound URLTest **1**
* Perbaikan dan penyempurnaan

**1**:

Saat URLTest tidak aktif selama jangka waktu tertentu, pengujian latensi terjadwal akan dijeda.

#### 1.7.2

* Perbaikan dan penyempurnaan

#### 1.8.0-alpha.8

* Menambahkan konteks pada pesan kesalahan dekode JSON **1**
* Menolak kueri fake-ip internal **2**
* Perbaikan dan penyempurnaan

**1**:

Pesan kesalahan penguraian JSON kini menyertakan jalur kunci saat ini. Hanya berlaku jika dikompilasi dengan Go 1.21+.

**2**:

Semua kueri DNS internal kini melewati aturan DNS dengan `server` bertipe `fakeip`, dan `fakeip` tidak dapat lagi digunakan sebagai server DNS default.

Perubahan ini sengaja menghentikan penggunaan yang keliru dan pada dasarnya tidak memerlukan tindakan apa pun.

#### 1.8.0-alpha.7

* Perbaikan dan penyempurnaan

#### 1.7.1

* Perbaikan dan penyempurnaan

#### 1.8.0-alpha.6

* Memperbaiki logika pencocokan rule-set **1**
* Perbaikan dan penyempurnaan

**1**:

Secara logis, aturan di item aturan `rule_set` kini dapat dianggap menyatu dengan aturan yang menggunakan rule-set, tanpa harus selalu mengikuti logika AND.

#### 1.8.0-alpha.5

* Menginisialisasi rule-set secara paralel
* Memisahkan aturan `source_ip_is_private` dan `ip_is_private` **1**

**1**:

Kode negara `private` sebenarnya tidak pernah ada di GeoIP dan diimplementasikan secara internal di V2Ray. Karena GeoIP sudah usang, kami memisahkan aturan ini. Lihat [Migrasi](/migration/#migrasi-geoip-ke-set-aturan-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Memigrasikan berkas cache dari Clash API ke opsi terpisah **1**
* Memperkenalkan [rule-set](/configuration/rule-set/) **2**
* Menambahkan perintah `sing-box geoip`, `sing-box geosite`, dan `sing-box rule-set` **3**
* Mengizinkan aturan logis bertingkat **4**

**1**:

Lihat [Berkas Cache](/configuration/experimental/cache-file/) dan [Migrasi](/migration/#migrasi-berkas-cache-dari-clash-api-ke-opsi-independen-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Rule-set adalah kumpulan aturan mandiri yang dapat dikompilasi ke format biner untuk meningkatkan performa. Dibandingkan dengan sumber daya GeoIP dan Geosite lama, rule-set dapat memuat lebih banyak jenis aturan, dimuat lebih cepat, menggunakan lebih sedikit memori, dan diperbarui secara otomatis.

Lihat [Rute#rule_set](/configuration/route/#rule_set), [Aturan Rute](/configuration/route/rule/), [Aturan DNS](/configuration/dns/rule/), [rule-set](/configuration/rule-set/), [Format Sumber](/configuration/rule-set/source-format/), dan [Aturan Headless](/configuration/rule-set/headless-rule/).

Untuk migrasi sumber daya GEO, lihat [Migrasi GeoIP ke rule-set](/migration/#migrasi-geoip-ke-set-aturan-migrate-geoip-to-rule-sets) dan [Migrasi Geosite ke rule-set](/migration/#migrasi-geosite-ke-set-aturan-migrate-geosite-to-rule-sets).

**3**:

Perintah baru mengelola sumber daya GeoIP, Geosite, dan rule-set serta membantu Anda memigrasikan sumber daya GEO ke rule-set.

**4**:

Aturan logis di dalam aturan rute, aturan DNS, dan aturan headless baru kini dapat berisi aturan logis lain.

### 1.7.0

* Perbaikan dan penyempurnaan

Berikut perubahan penting sejak 1.6.

* Menambahkan [dukungan pengecualian rute](/configuration/inbound/tun/) untuk inbound TUN
* Menambahkan [opsi listen inbound](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Menambahkan dukungan [transpor HTTPUpgrade V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Memindahkan server multipleksing dan UoT ke inbound **3**
* Menambahkan dukungan TCP Brutal untuk multipleksing **4**
* Menambahkan aturan rute dan DNS `wifi_ssid` dan `wifi_bssid` **5**
* Memperbarui quic-go ke v0.40.0
* Memperbarui gVisor ke 20231113.0

**1**:

Jika diaktifkan, untuk permintaan proksi UDP yang ditujukan ke domain, respons akan memuat alamat asli paket sebagai pengganti domain hasil pemetaan.

Opsi ini menjaga kompatibilitas dengan klien yang tidak mendukung penerimaan paket UDP beralamat domain, seperti Surge.

**2**:

Diperkenalkan di V2Ray 5.10.0.

Transport HTTPUpgrade yang baru memiliki performa lebih baik daripada WebSocket dan lebih cocok untuk penyalahgunaan CDN.

**3**:

Mulai 1.7.0, dukungan multipleksing tidak lagi aktif secara default dan harus diaktifkan secara eksplisit di opsi inbound.

**4**

Algoritma kontrol kemacetan Brutal milik Hysteria untuk TCP. Modul kernel perlu dipasang di server Linux. Lihat [TCP Brutal](/configuration/shared/tcp-brutal/) untuk detailnya.

**5**:

Hanya didukung di klien grafis pada Android dan platform Apple.

#### 1.7.0-rc.3

* Perbaikan dan penyempurnaan

#### 1.6.7

* macOS: Menambahkan tombol untuk mencopot pemasangan SystemExtension di klien grafis mandiri
* Memperbaiki masalah hilangnya konteks pengguna UDP pada inbound TUIC/Hysteria2
* Perbaikan dan penyempurnaan

#### 1.7.0-rc.2

* Memperbaiki masalah hilangnya konteks pengguna UDP pada inbound TUIC/Hysteria2
* macOS: Menambahkan tombol untuk mencopot pemasangan SystemExtension di klien grafis mandiri

#### 1.6.6

* Perbaikan dan penyempurnaan

#### 1.7.0-rc.1

* Perbaikan dan penyempurnaan

#### 1.7.0-beta.5

* Memperbarui gVisor ke 20231113.0
* Perbaikan dan penyempurnaan

#### 1.7.0-beta.4

* Menambahkan aturan rute dan DNS `wifi_ssid` dan `wifi_bssid` **1**
* Perbaikan dan penyempurnaan

**1**:

Hanya didukung di klien grafis pada Android dan platform Apple.

#### 1.7.0-beta.3

* Memperbaiki pengaturan ulang TTL bernilai nol yang tidak semestinya
* Perbaikan dan penyempurnaan

#### 1.6.5

* Memperbaiki masalah program berhenti tiba-tiba saat autentikasi inbound TUIC gagal
* Perbaikan dan penyempurnaan

#### 1.7.0-beta.2

* Memperbaiki masalah program berhenti tiba-tiba saat autentikasi inbound TUIC gagal
* Memperbarui quic-go ke v0.40.0
* Perbaikan dan penyempurnaan

#### 1.6.4

* Perbaikan dan penyempurnaan

#### 1.7.0-beta.1

* Perbaikan dan penyempurnaan

#### 1.6.3

* iOS/Android: Memperbaiki pembaruan profil otomatis
* Perbaikan dan penyempurnaan

#### 1.7.0-alpha.11

* iOS/Android: Memperbaiki pembaruan profil otomatis
* Perbaikan dan penyempurnaan

#### 1.7.0-alpha.10

* Memperbaiki tcp-brutal yang tidak berfungsi dengan TLS
* Memperbaiki klien Android yang tidak dapat ditutup dalam kondisi tertentu
* Perbaikan dan penyempurnaan

#### 1.6.2

* Perbaikan dan penyempurnaan

#### 1.6.1

* [Klien Android](/clients/android/) kami kini tersedia di Google Play Store ▶️
* Perbaikan dan penyempurnaan

#### 1.7.0-alpha.6

* Perbaikan dan penyempurnaan

#### 1.7.0-alpha.4

* Memindahkan server multipleksing dan UoT ke inbound **1**
* Menambahkan dukungan TCP Brutal untuk multipleksing **2**

**1**:

Mulai 1.7.0, dukungan multipleksing tidak lagi aktif secara default dan harus diaktifkan secara eksplisit di opsi inbound.

**2**

Algoritma kontrol kemacetan Brutal milik Hysteria untuk TCP. Modul kernel perlu dipasang di server Linux. Lihat [TCP Brutal](/configuration/shared/tcp-brutal/) untuk detailnya.

#### 1.7.0-alpha.3

* Menambahkan dukungan [transpor HTTPUpgrade V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Perbaikan dan penyempurnaan

**1**:

Diperkenalkan di V2Ray 5.10.0.

Transport HTTPUpgrade yang baru memiliki performa lebih baik daripada WebSocket dan lebih cocok untuk penyalahgunaan CDN.

### 1.6.0

* Perbaikan dan penyempurnaan

Berikut perubahan penting sejak 1.5.

* [Klien Apple tvOS](/clients/apple/) kami kini tersedia di App Store 🍎
* Memperbarui kontrol kemacetan BBR untuk TUIC dan Hysteria2 **1**
* Memperbarui kontrol kemacetan Brutal untuk Hysteria2
* Menambahkan opsi `brutal_debug` untuk Hysteria2
* Memperbarui protokol Hysteria lama **2**
* Menambahkan perintah untuk menghasilkan pasangan kunci TLS dengan sertifikat yang ditandatangani sendiri
* Menghapus [Fitur Usang](/deprecated/) sesuai jadwal yang disepakati

**1**:

Belum ada implementasi kontrol kemacetan BBR dalam Go yang telah ditinjau atau menjalani pengujian unit. Pembaruan ini bertujuan mengatasi masalah pengiriman berulang pada implementasi lama dan mungkin menimbulkan masalah baru.

**2**

Berdasarkan diskusi dengan penulis aslinya, kontrol kemacetan Brutal dan parameter protokol QUIC pada protokol lama (Hysteria 1) telah diperbarui agar selaras dengan Hysteria 2

#### 1.7.0-alpha.2

* Memperbaiki bug yang muncul di 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Menambahkan [dukungan pengecualian rute](/configuration/inbound/tun/) untuk inbound TUN
* Menambahkan [opsi listen inbound](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Perbaikan dan penyempurnaan

**1**:

Jika diaktifkan, untuk permintaan proksi UDP yang ditujukan ke domain, respons akan memuat alamat asli paket sebagai pengganti domain hasil pemetaan.

Opsi ini menjaga kompatibilitas dengan klien yang tidak mendukung penerimaan paket UDP beralamat domain, seperti Surge.

#### 1.5.5

* Memperbaiki `auto_route` IPv6 untuk Linux **1**
* Menambahkan build untuk sistem Windows dan macOS lama **2**
* Perbaikan dan penyempurnaan

**1**:

Saat `auto_route` aktif dan `strict_route` nonaktif, perangkat kini dapat dijangkau dari alamat IPv6 eksternal.

**2**:

Dikompilasi menggunakan Go 1.20, versi terakhir yang dapat berjalan di Windows 7, 8, Server 2008, Server 2012, serta macOS 10.13 High Sierra dan 10.14 Mojave.

#### 1.6.0-rc.4

* Perbaikan dan penyempurnaan

#### 1.6.0-rc.1

* Menambahkan build untuk sistem Windows dan macOS lama **1**
* Perbaikan dan penyempurnaan

**1**:

Dikompilasi menggunakan Go 1.20, versi terakhir yang dapat berjalan di Windows 7, 8, Server 2008, Server 2012, serta macOS 10.13 High Sierra dan 10.14 Mojave.

#### 1.6.0-beta.4

* Memperbaiki `auto_route` IPv6 untuk Linux **1**
* Perbaikan dan penyempurnaan

**1**:

Saat `auto_route` aktif dan `strict_route` nonaktif, perangkat kini dapat dijangkau dari alamat IPv6 eksternal.

#### 1.5.4

* Memperbaiki masalah cache Clash yang menyebabkan program berhenti tiba-tiba di perangkat arm32
* Perbaikan dan penyempurnaan

#### 1.6.0-beta.3

* Memperbarui protokol Hysteria lama **1**
* Perbaikan dan penyempurnaan

**1**

Berdasarkan diskusi dengan penulis aslinya, kontrol kemacetan Brutal dan parameter protokol QUIC pada protokol lama (Hysteria 1) telah diperbarui agar selaras dengan Hysteria 2

#### 1.6.0-beta.2

* Menambahkan perintah untuk menghasilkan pasangan kunci TLS dengan sertifikat yang ditandatangani sendiri
* Memperbarui kontrol kemacetan Brutal untuk Hysteria2
* Memperbaiki masalah cache Clash yang menyebabkan program berhenti tiba-tiba di perangkat arm32
* Memperbarui golang.org/x/net ke v0.17.0
* Perbaikan dan penyempurnaan

#### 1.6.0-beta.3

* Memperbarui protokol Hysteria lama **1**
* Perbaikan dan penyempurnaan

**1**

Berdasarkan diskusi dengan penulis aslinya, kontrol kemacetan Brutal dan parameter protokol QUIC pada protokol lama (Hysteria 1) telah diperbarui agar selaras dengan Hysteria 2

#### 1.6.0-beta.2

* Menambahkan perintah untuk menghasilkan pasangan kunci TLS dengan sertifikat yang ditandatangani sendiri
* Memperbarui kontrol kemacetan Brutal untuk Hysteria2
* Memperbaiki masalah cache Clash yang menyebabkan program berhenti tiba-tiba di perangkat arm32
* Memperbarui golang.org/x/net ke v0.17.0
* Perbaikan dan penyempurnaan

#### 1.5.3

* Memperbaiki kompatibilitas dengan Android 14
* Perbaikan dan penyempurnaan

#### 1.6.0-beta.1

* Perbaikan dan penyempurnaan

#### 1.6.0-alpha.5

* Memperbaiki kompatibilitas dengan Android 14
* Memperbarui kontrol kemacetan BBR untuk TUIC dan Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

Belum ada implementasi kontrol kemacetan BBR dalam Go yang telah ditinjau atau menjalani pengujian unit. Pembaruan ini bertujuan memperbaiki kebocoran memori pada implementasi baru yang diperkenalkan di 1.6.0-alpha.1 dan mungkin menimbulkan masalah baru.

#### 1.6.0-alpha.4

* Menambahkan opsi `brutal_debug` untuk Hysteria2
* Perbaikan dan penyempurnaan

#### 1.5.2

* [Klien Apple tvOS](/clients/apple/) kami kini tersedia di App Store 🍎
* Perbaikan dan penyempurnaan

#### 1.6.0-alpha.3

* Perbaikan dan penyempurnaan

#### 1.6.0-alpha.2

* Perbaikan dan penyempurnaan

#### 1.5.1

* Perbaikan dan penyempurnaan

#### 1.6.0-alpha.1

* Memperbarui kontrol kemacetan BBR untuk TUIC dan Hysteria2 **1**
* Memperbarui quic-go ke v0.39.0
* Memperbarui gVisor ke 20230814.0
* Menghapus [Fitur Usang](/deprecated/) sesuai jadwal yang disepakati
* Perbaikan dan penyempurnaan

**1**:

Belum ada implementasi kontrol kemacetan BBR dalam Go yang telah ditinjau atau menjalani pengujian unit. Pembaruan ini bertujuan mengatasi masalah pengiriman berulang pada implementasi lama dan mungkin menimbulkan masalah baru.

### 1.5.0

* Perbaikan dan penyempurnaan

Berikut perubahan penting sejak 1.4.

* Menambahkan dukungan [server ECH](/configuration/shared/tls/) untuk TLS
* Menyempurnakan konfigurasi klien ECH TLS
* Menambahkan generator pasangan kunci ECH TLS **1**
* Menambahkan dukungan ECH TLS untuk protokol berbasis QUIC **2**
* Menambahkan dukungan KDE untuk opsi `set_system_proxy` pada inbound HTTP
* Menambahkan dukungan protokol Hysteria2 **3**
* Menambahkan opsi `interrupt_exist_connections` untuk outbound `Selector` dan `URLTest` **4**
* Menambahkan dukungan tantangan DNS01 untuk penerbit sertifikat TLS ACME **5**
* Menambahkan perintah `merge` **6**
* Menandai [Fitur Usang](/deprecated/)

**1**:

Perintah `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Semua inbound dan outbound didukung, termasuk `Naiveproxy`, `Hysteria[/2]`, `TUIC`, dan `V2ray QUIC transport`.

**3**:

Lihat [inbound Hysteria2](/configuration/inbound/hysteria2/) dan [outbound Hysteria2](/configuration/outbound/hysteria2/)

Untuk deskripsi protokol, lihat [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Memutus koneksi yang ada ketika outbound yang dipilih berubah.

Pengaturan ini hanya memengaruhi koneksi masuk. Koneksi internal akan selalu diputus.

**5**:

Hanya `Alibaba Cloud DNS` dan `Cloudflare` yang didukung. Lihat [Field ACME](/configuration/shared/tls#field-acme-acme-fields) dan [Field Tantangan DNS01](/configuration/shared/dns01_challenge/).

**6**:

Perintah ini juga menguraikan sumber daya yang dirujuk melalui jalur dalam berkas konfigurasi dan menggantinya dengan konfigurasi tersemat, misalnya sertifikat TLS atau kunci privat SSH.

#### 1.5.0-rc.6

* Perbaikan dan penyempurnaan

#### 1.4.6

* Perbaikan dan penyempurnaan

#### 1.5.0-rc.5

* Memperbaiki kerentanan akibat autentikasi yang tidak tepat pada inbound SOCKS5
* Perbaikan dan penyempurnaan

**Peringatan Keamanan**

Pembaruan ini memperbaiki kerentanan akibat autentikasi yang tidak tepat pada inbound SOCKS sing-box. Kerentanan ini memungkinkan penyerang membuat permintaan khusus untuk melewati autentikasi pengguna. Semua pengguna yang membuka akses ke server SOCKS dengan autentikasi pengguna di lingkungan yang tidak aman disarankan untuk segera memperbarui sing-box.

#### 1.4.5

* Memperbaiki kerentanan akibat autentikasi yang tidak tepat pada inbound SOCKS5
* Perbaikan dan penyempurnaan

**Peringatan Keamanan**

Pembaruan ini memperbaiki kerentanan akibat autentikasi yang tidak tepat pada inbound SOCKS sing-box. Kerentanan ini memungkinkan penyerang membuat permintaan khusus untuk melewati autentikasi pengguna. Semua pengguna yang membuka akses ke server SOCKS dengan autentikasi pengguna di lingkungan yang tidak aman disarankan untuk segera memperbarui sing-box.

#### 1.5.0-rc.3

* Perbaikan dan penyempurnaan

#### 1.5.0-beta.12

* Menambahkan perintah `merge` **1**
* Perbaikan dan penyempurnaan

**1**:

Perintah ini juga menguraikan sumber daya yang dirujuk melalui jalur dalam berkas konfigurasi dan menggantinya dengan konfigurasi tersemat, misalnya sertifikat TLS atau kunci privat SSH.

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

* Menambahkan dukungan tantangan DNS01 untuk penerbit sertifikat TLS ACME **1**
* Perbaikan dan penyempurnaan

**1**:

Hanya `Alibaba Cloud DNS` dan `Cloudflare` yang didukung. Lihat [Field ACME](/configuration/shared/tls#field-acme-acme-fields) dan [Field Tantangan DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Menambahkan opsi `interrupt_exist_connections` untuk outbound `Selector` dan `URLTest` **1**
* Perbaikan dan penyempurnaan

**1**:

Memutus koneksi yang ada ketika outbound yang dipilih berubah.

Pengaturan ini hanya memengaruhi koneksi masuk. Koneksi internal akan selalu diputus.

#### 1.4.3

* Perbaikan dan penyempurnaan

#### 1.5.0-beta.8

* Perbaikan dan penyempurnaan

#### 1.4.2

* Perbaikan dan penyempurnaan

#### 1.5.0-beta.6

* Memperbaiki masalah kompatibilitas dengan server dan klien resmi Hysteria2
* Perbaikan dan penyempurnaan
* Menandai [fitur usang](/deprecated/)

#### 1.5.0-beta.3

* Perbaikan dan penyempurnaan
* Memperbarui dokumentasi Hysteria2 **1**

**1**:

Menambahkan catatan tentang masalah kompatibilitas dengan server dan klien resmi Hysteria2 saat menggunakan `fastOpen=false` atau MTU UDP >= 1200.

#### 1.5.0-beta.2

* Menambahkan dukungan protokol Hysteria2 **1**
* Perbaikan dan penyempurnaan

**1**:

Lihat [inbound Hysteria2](/configuration/inbound/hysteria2/) dan [outbound Hysteria2](/configuration/outbound/hysteria2/)

Untuk deskripsi protokol, lihat [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Menambahkan dukungan [server ECH](/configuration/shared/tls/) untuk TLS
* Menyempurnakan konfigurasi klien ECH TLS
* Menambahkan generator pasangan kunci ECH TLS **1**
* Menambahkan dukungan ECH TLS untuk protokol berbasis QUIC **2**
* Menambahkan dukungan KDE untuk opsi `set_system_proxy` pada inbound HTTP

**1**:

Perintah `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Semua inbound dan outbound didukung, termasuk `Naiveproxy`, `Hysteria`, `TUIC`, dan `V2ray QUIC transport`.

#### 1.4.1

* Perbaikan dan penyempurnaan

### 1.4.0

* Memperbaiki bug dan memperbarui dependensi

Berikut perubahan penting sejak 1.3.

* Menambahkan dukungan TUIC **1**
* Menambahkan opsi `udp_over_stream` untuk klien TUIC **2**
* Menambahkan dukungan MultiPath TCP **3**
* Menambahkan opsi `include_interface` dan `exclude_interface` untuk inbound tun
* Menjeda tugas berkala saat jaringan tidak tersedia atau perangkat menganggur
* Menyempurnakan klien Android dan platform Apple

*1*:

Lihat [inbound TUIC](/configuration/inbound/tuic/) dan [outbound TUIC](/configuration/outbound/tuic/)

**2**:

Ini adalah adaptasi [protokol UDP melalui TCP](/configuration/shared/udp-over-tcp/) untuk TUIC, yang dirancang untuk menyediakan mode relai UDP berbasis stream QUIC yang tidak tersedia di TUIC. Karena ini protokol tambahan, Anda perlu menggunakan sing-box atau program lain yang kompatibel dengan protokol ini sebagai server.

Mode ini tidak memberikan manfaat dalam penggunaan proksi UDP biasa dan sebaiknya hanya digunakan untuk meneruskan lalu lintas UDP berbentuk stream (pada dasarnya stream QUIC).

*3*:

sing-box harus dikompilasi dengan Go 1.21.

#### 1.4.0-rc.3

* Perbaikan dan penyempurnaan

#### 1.4.0-rc.2

* Perbaikan dan penyempurnaan

#### 1.4.0-rc.1

* Memperbaiki UDP pada TUIC

#### 1.4.0-beta.6

* Menambahkan opsi `udp_over_stream` untuk klien TUIC **1**
* Menambahkan opsi `include_interface` dan `exclude_interface` untuk inbound tun
* Perbaikan dan penyempurnaan

**1**:

Ini adalah adaptasi [protokol UDP melalui TCP](/configuration/shared/udp-over-tcp/) untuk TUIC, yang dirancang untuk menyediakan mode relai UDP berbasis stream QUIC yang tidak tersedia di TUIC. Karena ini protokol tambahan, Anda perlu menggunakan sing-box atau program lain yang kompatibel dengan protokol ini sebagai server.

Mode ini tidak memberikan manfaat dalam penggunaan proksi UDP biasa dan sebaiknya hanya digunakan untuk meneruskan lalu lintas UDP berbentuk stream (pada dasarnya stream QUIC).

#### 1.4.0-beta.5

* Perbaikan dan penyempurnaan

#### 1.4.0-beta.4

* Klien grafis: Menyimpan status grup yang diperluas atau diciutkan
* Perbaikan dan penyempurnaan

#### 1.4.0-beta.3

* Perbaikan dan penyempurnaan

#### 1.4.0-beta.2

* Menambahkan dukungan MultiPath TCP **1**
* Menghentikan dukungan QUIC untuk Go 1.18 dan 1.19 karena perubahan di proyek hulu
* Perbaikan dan penyempurnaan

*1*:

sing-box harus dikompilasi dengan Go 1.21.

#### 1.4.0-beta.1

* Menambahkan dukungan TUIC **1**
* Menjeda tugas berkala saat jaringan tidak tersedia atau perangkat menganggur
* Perbaikan dan penyempurnaan

*1*:

Lihat [inbound TUIC](/configuration/inbound/tuic/) dan [outbound TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Perbaikan dan penyempurnaan

#### 1.3.5

* Perbaikan dan penyempurnaan
* Memperkenalkan aplikasi klien [Apple tvOS](/clients/apple/) kami **1**
* Menambahkan dukungan proksi per aplikasi dan pemicu saat aplikasi dipasang atau diperbarui untuk klien Android
* Menambahkan dukungan berbagi profil untuk klien Android/iOS/macOS

**1**:

Karena memerlukan tvOS 17, untuk sementara aplikasi ini belum dapat diajukan ke App Store dan hanya dapat diunduh melalui TestFlight.

#### 1.3.4

* Perbaikan dan penyempurnaan
* Kami kini hadir di [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) dan akan selalu gratis! Karena peninjauan lebih ketat dan memakan waktu lebih lama, rilis versi App Store akan tertunda.
* Kami telah membuat versi mandiri klien macOS (Application Extension asli bergantung pada distribusi App Store). Anda dapat mengunduhnya sebagai SFM-version-universal.zip dari berkas rilis.

#### 1.3.3

* Perbaikan dan penyempurnaan

#### 1.3.1-rc.1

* Memperbaiki bug dan memperbarui dependensi

#### 1.3.1-beta.3

* Memperkenalkan aplikasi klien baru kami untuk [iOS](/clients/apple/) dan [macOS](/clients/apple/) **1**
* Perbaikan dan penyempurnaan

**1**:

Tautan TestFlight dan aplikasi lama tidak berlaku lagi.

#### 1.3.1-beta.2

* Memperbaiki bug dan memperbarui dependensi

#### 1.3.1-beta.1

* Perbaikan dan penyempurnaan

### 1.3.0

* Memperbaiki bug dan memperbarui dependensi

Berikut perubahan penting sejak 1.2.

* Menambahkan dukungan [FakeIP](/configuration/dns/fakeip/) **1**
* Menyempurnakan multipleksing **2**
* Menambahkan dukungan [pemetaan balik DNS](/configuration/dns#reverse_mapping)
* Menambahkan aksi aturan DNS `rewrite_ttl`
* Menambahkan opsi Clash API `store_fakeip`
* Menambahkan dukungan untuk beberapa peer pada outbound [WireGuard](/configuration/outbound/wireguard#peers)
* Menambahkan deteksi loopback
* Menambahkan kompatibilitas Clash.Meta API ke Clash API
* Mengunduh Yacd-meta secara default jika direktori `external_ui` Clash yang ditentukan kosong
* Menambahkan opsi jalur dan header untuk outbound HTTP
* Menjalankan ulang pemeriksaan URLTest setelah perubahan jaringan
* Memperbaiki stack tun `system` untuk iOS
* Memperbaiki pemantau jaringan untuk Android/iOS
* Memperbarui protokol VLESS dan XUDP
* Memungkinkan splice berfungsi dengan sistem statistik lalu lintas seperti Clash API
* Mengurangi penggunaan memori koneksi yang menganggur secara signifikan
* Menyempurnakan penyimpanan cache DNS
* Menambahkan [opsi](/configuration/dns#independent_cache) `independent_cache` untuk DNS
* Mengimplementasikan ulang klien Shadowsocks
* Menambahkan dukungan multipleksing untuk outbound VLESS
* Menambahkan aturan firewall Windows secara otomatis agar stack tun sistem dapat berfungsi
* Memperbaiki dukungan TLS 1.2 untuk klien ShadowTLS
* Menambahkan [opsi](/configuration/experimental/cache-file/#cache_id) `cache_id` untuk berkas cache Clash
* Memperbaiki transpor DNS `local` untuk Android

*1*:

Lihat [Pertanyaan Umum](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) untuk informasi lebih lanjut.

*2*:

Menambahkan protokol multipleksing baru `h2mux` dan opsi multipleksing `padding`. Lihat [Multipleksing](/configuration/shared/multiplex/).

#### 1.3-rc2

* Memperbaiki transpor DNS `local` untuk Android
* Memperbaiki bug dan memperbarui dependensi

#### 1.3-rc1

* Memperbaiki bug dan memperbarui dependensi

#### 1.3-beta14

* Perbaikan dan penyempurnaan

#### 1.3-beta13

* Memperbaiki resolusi domain fakeip  **1**
* Menandai perutean L3 sebagai usang
* Memperbaiki bug dan memperbarui dependensi

**1**:

Jika alamat tujuan koneksi diperoleh dari fakeip, aturan DNS dengan tipe server fakeip akan dilewati.

#### 1.3-beta12

* Menambahkan aturan firewall Windows secara otomatis agar stack tun sistem dapat berfungsi
* Memperbaiki dukungan TLS 1.2 untuk klien ShadowTLS
* Menambahkan [opsi](/configuration/experimental/cache-file/#cache_id) `cache_id` untuk berkas cache Clash
* Perbaikan dan penyempurnaan

#### 1.3-beta11

* Memperbaiki bug dan memperbarui dependensi

#### 1.3-beta10

* Menyempurnakan penyalinan langsung **1**
* Menyempurnakan penyimpanan cache DNS
* Menambahkan [opsi](/configuration/dns#independent_cache) `independent_cache` untuk DNS
* Mengimplementasikan ulang klien Shadowsocks **2**
* Menambahkan dukungan multipleksing untuk outbound VLESS
* Mengatur keepalive TCP untuk koneksi TCP gVisor WireGuard
* Perbaikan dan penyempurnaan

**1**:

* Memungkinkan splice berfungsi dengan sistem statistik lalu lintas seperti Clash API
* Mengurangi penggunaan memori koneksi yang menganggur secara signifikan

**2**:

Meningkatkan performa dan mengurangi penggunaan memori.

#### 1.3-beta9

* Menyempurnakan multipleksing **1**
* Perbaikan dan penyempurnaan

*1*:

Menambahkan protokol multipleksing baru `h2mux` dan opsi multipleksing `padding`. Lihat [Multipleksing](/configuration/shared/multiplex/).

#### 1.2.6

* Memperbaiki bug dan memperbarui dependensi

#### 1.3-beta8

* Memperbaiki stack tun `system` untuk iOS
* Memperbaiki pemantau jaringan untuk Android/iOS
* Memperbarui protokol VLESS dan XUDP **1**
* Perbaikan dan penyempurnaan

*1*:

Pembaruan ini memutus kompatibilitas XUDP pada VLESS jika flow vision diaktifkan.

#### 1.3-beta7

* Menambahkan opsi `path` dan `headers` untuk outbound HTTP
* Menambahkan dukungan multipengguna untuk inbound AEAD lama Shadowsocks
* Perbaikan dan penyempurnaan

#### 1.2.4

* Perbaikan dan penyempurnaan

#### 1.3-beta6

* Memperbaiki penyambungan ulang WireGuard
* Menjalankan ulang pemeriksaan URLTest setelah perubahan jaringan
* Memperbaiki bug dan memperbarui dependensi

#### 1.3-beta5

* Menambahkan kompatibilitas Clash.Meta API ke Clash API
* Mengunduh Yacd-meta secara default jika direktori `external_ui` Clash yang ditentukan kosong
* Menambahkan opsi jalur dan header untuk outbound HTTP
* Perbaikan dan penyempurnaan

#### 1.3-beta4

* Memperbaiki bug

#### 1.3-beta2

* Mengunduh clash-dashboard jika direktori `external_ui` Clash yang ditentukan kosong
* Memperbaiki bug dan memperbarui dependensi

#### 1.3-beta1

* Menambahkan dukungan [pemetaan balik DNS](/configuration/dns#reverse_mapping)
* Menambahkan dukungan [perutean L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Menambahkan aksi aturan DNS `rewrite_ttl`
* Menambahkan dukungan [FakeIP](/configuration/dns/fakeip/) **2**
* Menambahkan opsi Clash API `store_fakeip`
* Menambahkan dukungan untuk beberapa peer pada outbound [WireGuard](/configuration/outbound/wireguard#peers)
* Menambahkan deteksi loopback

*1*:

Saat ini fitur ini dapat digunakan untuk [merutekan koneksi langsung ke WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) atau memblokir koneksi di lapisan IP.

*2*:

Lihat [Pertanyaan Umum](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) untuk informasi lebih lanjut.

#### 1.2.3

* Memperkenalkan [aplikasi klien Android baru](/clients/android/) kami
* Menyempurnakan NAT untuk tujuan UDP berupa domain
* Memperbarui protokol reality
* Memperbaiki penghitungan TTL untuk respons DNS
* Memperbaiki kompatibilitas transpor HTTP V2Ray
* Memperbaiki bug dan memperbarui dependensi

#### 1.2.2

* Menerima outbound `any` dalam aturan DNS **1**
* Memperbaiki bug dan memperbarui dependensi

*1*:

Kini Anda dapat menggunakan aturan outbound `any` untuk mencocokkan kueri alamat server tanpa perlu mencantumkan semua domain server dalam aturan `domain`.

#### 1.2.1

* Memperbaiki masalah tidak adanya host default dalam permintaan transpor HTTP V2Ray
* Mengosongkan cache DNS macOS saat tun dimulai atau ditutup
* Memperbaiki kompatibilitas pengalihan DNS tun dengan systemd-resolved

### 1.2.0

* Memperbaiki bug dan memperbarui dependensi

Berikut perubahan penting sejak 1.1.

* Memperkenalkan [aplikasi klien iOS baru](/clients/apple/) kami
* Memperkenalkan [protokol UDP melalui TCP versi 2](/configuration/shared/udp-over-tcp/)
* Menambahkan [opsi platform](/configuration/inbound/tun#platform) untuk inbound tun
* Menambahkan [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Menambahkan dukungan [server VLESS](/configuration/inbound/vless/) dan [vision](/configuration/outbound/vless#flow)
* Menambahkan dukungan [TLS reality](/configuration/shared/tls/)
* Menambahkan [layanan NTP](/configuration/ntp/)
* Menambahkan dukungan [server DNS DHCP](/configuration/dns/server/)
* Menambahkan dukungan [validasi kunci host](/configuration/outbound/ssh/) SSH
* Menambahkan item aturan DNS [query_type](/configuration/dns/rule/)
* Menambahkan dukungan fallback untuk transpor V2Ray
* Menambahkan dukungan server TLS khusus untuk transpor V2Ray berbasis HTTP
* Menambahkan dukungan pemeriksaan kondisi untuk transpor V2Ray berbasis HTTP
* Menambahkan dukungan untuk beberapa konfigurasi

#### 1.2-rc1

* Memperbaiki bug dan memperbarui dependensi

#### 1.2-beta10

* Menambahkan dukungan untuk beberapa konfigurasi **1**
* Memperbaiki bug dan memperbarui dependensi

*1*:

Kini Anda dapat memberikan parameter `--config` atau `-c` beberapa kali, atau menggunakan parameter baru `--config-directory` atau `-C` untuk memuat semua berkas konfigurasi dalam satu direktori.

Berkas konfigurasi yang dimuat diurutkan berdasarkan nama. Untuk mengatur urutan penggabungan, tambahkan awalan angka pada nama berkas.

#### 1.1.7

* Meningkatkan stabilitas server VMess
* Memperbaiki `auto_detect_interface` yang keliru mengenali antarmuka default di Windows
* Memperbaiki bug dan memperbarui dependensi

#### 1.2-beta9

* Memperkenalkan [protokol UDP melalui TCP versi 2](/configuration/shared/udp-over-tcp/)
* Menambahkan dukungan pemeriksaan kondisi untuk transpor V2Ray berbasis HTTP
* Menghapus batas panjang short_id untuk konfigurasi TLS reality
* Memperbaiki bug dan memperbarui dependensi

#### 1.2-beta8

* Memperbarui pustaka reality dan uTLS
* Memperbaiki `auto_detect_interface` yang keliru mengenali antarmuka default di Windows

#### 1.2-beta7

* Memperbaiki masalah kompatibilitas antara subprotokol vision VLESS dan klien Xray-core
* Meningkatkan stabilitas server VMess

#### 1.2-beta6

* Memperkenalkan [aplikasi klien iOS baru](/clients/apple/) kami
* Menambahkan [opsi platform](/configuration/inbound/tun#platform) untuk inbound tun
* Menambahkan dukungan server TLS khusus untuk transpor V2Ray berbasis HTTP
* Menambahkan perintah generate
* Mengaktifkan XUDP secara default di VLESS
* Memperbarui server reality
* Memperbarui protokol vision
* Memperbaiki [flow pengguna di server VLESS](/configuration/inbound/vless#usersflow)
* Perbaikan bug
* Memperbarui dependensi

#### 1.2-beta5

* Menambahkan dukungan [server VLESS](/configuration/inbound/vless/) dan [vision](/configuration/outbound/vless#flow)
* Menambahkan dukungan [TLS reality](/configuration/shared/tls/)
* Memperbaiki pencocokan alamat privat

#### 1.1.6

* Menyempurnakan permintaan VMess
* Memperbaiki pengalihan IPv6 di Linux
* Memperbaiki pencocokan GeoIP private
* Memperbaiki penguraian pesan UDP Hysteria
* Memperbaiki respons CONNECT SOCKS
* Menonaktifkan perlindungan header VMess jika transpor diaktifkan
* Memperbarui nomor versi dan salt awal QUIC v2

#### 1.2-beta4

* Menambahkan [layanan NTP](/configuration/ntp/)
* Menambahkan dukungan beberapa nama server dan beberapa pengguna untuk ShadowTLS
* Menambahkan dukungan mode ketat untuk ShadowTLS v3
* Menambahkan dukungan uTLS untuk ShadowTLS v3

#### 1.2-beta3

* Memperbarui nomor versi dan salt awal QUIC v2
* Memperbaiki implementasi ShadowTLS v3

#### 1.2-beta2

* Menambahkan [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Menambahkan dukungan fallback untuk transpor V2Ray
* Memperbaiki penguraian pesan UDP Hysteria
* Memperbaiki respons CONNECT SOCKS
* Menonaktifkan perlindungan header VMess jika transpor diaktifkan

#### 1.2-beta1

* Menambahkan dukungan [server DNS DHCP](/configuration/dns/server/)
* Menambahkan dukungan [validasi kunci host](/configuration/outbound/ssh/) SSH
* Menambahkan item aturan DNS [query_type](/configuration/dns/rule/)
* Menambahkan API [statistik pengguna](/configuration/experimental/v2ray-api/#statsusers) V2Ray
* Menambahkan API kueri DNS Clash baru
* Menyempurnakan permintaan VMess
* Memperbaiki pengalihan IPv6 di Linux
* Memperbaiki pencocokan GeoIP private

#### 1.1.5

* Menambahkan dukungan Go 1.20
* Memperbaiki nilai default DF pada inbound
* Memperbaiki rute auth_user untuk inbound naive
* Memperbaiki header gRPC lite
* Mengabaikan perbedaan huruf besar dan kecil pada domain dalam aturan rute

#### 1.1.4

* Memperbaiki log DNS
* Memperbaiki masalah penulisan ke koneksi h2 yang sudah ditutup
* Memperbaiki pembuatan transpor DNS UDP dari alamat IPv6 biasa

#### 1.1.2

* Memperbaiki autentikasi proksi HTTP
* Memperbaiki pengambilan informasi pengguna dari koneksi paket berbasis stream
* Memperbaiki TTL respons DNS
* Memperbaiki penimpaan koneksi paket
* Mempertahankan daftar pengecualian proksi sistem
* Menyempurnakan log DNS

#### 1.1.1

* Memperbaiki konfigurasi ACME
* Memperbaiki koneksi paket VMess
* Menyembunyikan pesan kesalahan pengaturan DF di quic-go

#### 1.1

* Memperbaiki penutupan cache Clash

Berikut perubahan penting sejak 1.0.

* Menambahkan dukungan untuk penggunaan bersama VPNService Android
* Menambahkan dukungan tun untuk outbound WireGuard
* Menambahkan stack tun sistem
* Menambahkan filter komentar untuk konfigurasi
* Menambahkan opsi agar header PROXY protocol tidak wajib disertakan
* Menambahkan dukungan mode Clash dan penyimpanan pengaturan secara persisten
* Menambahkan dukungan ECH TLS dan uTLS ke opsi TLS outbound
* Menyertakan simple-obfs dan v2ray-plugin bawaan
* Menambahkan outbound ShadowsocksR
* Menambahkan outbound VLESS dan XUDP
* Tidak lagi menunggu respons handshake TCP Hysteria
* Menambahkan dukungan mux V2Ray untuk semua inbound
* Menambahkan dukungan XUDP untuk VMess
* Menyempurnakan penulisan WebSocket
* Menyempurnakan penulisan balik TProxy
* Memperbaiki kebocoran DNS akibat perilaku standar resolusi DNS Windows pada perangkat dengan beberapa antarmuka jaringan
* Menambahkan opsi listen sniff_timeout
* Menambahkan dukungan rute khusus untuk tun
* Menambahkan opsi untuk menyesuaikan byte cadangan WireGuard
* Memisahkan bind_address untuk IPv4 dan IPv6
* Menambahkan dukungan ShadowTLS v1 dan v2

#### 1.1-rc1

* Memperbaiki konfigurasi TLS untuk server h2
* Memperbaiki masalah program berhenti tiba-tiba saat metode yang tidak valid dimasukkan pada inbound Shadowsocks multipengguna
* Memperbaiki fungsi listen UDP
* Memperbaiki pemeriksaan paket tidak valid di macOS

#### 1.1-beta18

* Memperkuat perlindungan server ShadowTLS terhadap penyelidikan aktif **1**

**1**:

Opsi `fallback_after` telah dihapus.

#### 1.1-beta17

* Memperbaiki server ShadowTLS **1**

*1*:

Menambahkan opsi [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Menambahkan dukungan tenggat baru x/h2
* Memperbaiki penyalinan melalui pipe
* Memperbaiki dekripsi paket XPlus
* Memperbaiki pencocokan nama proses di macOS Ventura
* Memperbaiki keepalive smux
* Memperbaiki buffer permintaan VMess
* Memperbaiki transpor h2c
* Memperbaiki GeoIP Tor
* Memperbaiki penyambungan UDP untuk klien mux
* Memperbaiki strategi transpor DNS default

#### 1.1-beta16

* Menyempurnakan server ShadowTLS
* Memperbaiki strategi transpor DNS default
* Memperbarui uTLS ke v1.2.0

#### 1.1-beta15

* Menambahkan dukungan tenggat baru x/h2
* Memperbaiki penyambungan UDP untuk klien mux
* Memperbaiki buffer DNS
* Memperbaiki percobaan ulang DNS melalui QUIC
* Memperbaiki pembuatan konfigurasi TLS
* Memperbaiki ALPN WebSocket
* Memperbaiki GeoIP Tor

#### 1.1-beta14

* Menambahkan dukungan multipengguna untuk inbound Hysteria **1**
* Menambahkan dukungan klien TLS khusus untuk gRPC standar
* Memperbaiki keepalive smux
* Memperbaiki buffer permintaan VMess
* Memperbaiki perilaku default server DNS lokal
* Memperbaiki transpor h2c

*1*:

Field `auth` dan `auth_str` telah digantikan oleh field `users`.

#### 1.1-beta13

* Menambahkan opsi untuk mengatur jumlah worker pada outbound WireGuard
* Memisahkan bind_address untuk IPv4 dan IPv6
* Memindahkan pengelolaan WFP ke mode perutean ketat
* Memperbaiki panic saat outbound WireGuard ditutup
* Memperbaiki pencocokan nama proses di macOS Ventura
* Perbaikan migrasi koneksi QUIC oleh @HyNetwork
* Perbaikan penanganan SNI klien QUIC oleh @HyNetwork

#### 1.1-beta12

* Memperbaiki konfigurasi uTLS
* Memperbarui quic-go ke v0.30.0
* Memperbarui cloudflare-tls ke go1.18.7

#### 1.1-beta11

* Menambahkan opsi untuk menyesuaikan byte cadangan WireGuard
* Memperbaiki ShadowTLS v2
* Memperbaiki transpor DNS h3
* Memperbaiki penyalinan melalui pipe
* Memperbaiki dekripsi paket XPlus
* Memperbaiki API V2Ray
* Menyembunyikan pesan kesalahan saat jaringan tidak tersedia
* Menyempurnakan transpor DNS lokal

#### 1.1-beta10

* Menambahkan opsi listen [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Menambahkan dukungan [rute khusus](/configuration/inbound/tun#inet4_route_address) untuk tun **1**
* Memperbaiki pemantau antarmuka
* Memperbaiki ruang yang dicadangkan di awal buffer WebSocket
* Memperbaiki handshake uTLS
* Memperbaiki outbound SSH
* Memperbaiki deteksi ClientHello QUIC yang terfragmentasi
* Memperbaiki DF untuk Hysteria
* Memperbaiki luapan pada naive
* Memeriksa tujuan sebelum membuat koneksi UDP
* Memperbarui uTLS ke v1.1.5
* Memperbarui tfo-go ke v2.0.2
* Memperbarui fsnotify ke v1.6.0
* Memperbarui grpc ke v1.50.1

*1*:

`strict_route` di Windows telah dihapus.

#### 1.0.6

* Memperbaiki outbound SSH
* Memperbaiki deteksi ClientHello QUIC yang terfragmentasi
* Memperbaiki luapan pada naive
* Memeriksa tujuan sebelum membuat koneksi UDP

#### 1.1-beta9

* Memperbaiki perutean Windows **1**
* Menambahkan [API statistik V2Ray](/configuration/experimental/v2ray-api/)
* Menambahkan dukungan ShadowTLS v2 **2**
* Perbaikan dan penyempurnaan

**1**:

* Memperbaiki kebocoran DNS akibat [perilaku standar resolusi DNS Windows pada perangkat dengan beberapa antarmuka jaringan](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Mengosongkan cache DNS Windows saat program dimulai atau ditutup

**2**:

Lihat [inbound ShadowTLS](/configuration/inbound/shadowtls#version) dan [outbound ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Memperbaiki kebocoran saat penutupan
* Menyempurnakan penulisan WebSocket
* Menyempurnakan penulisan balik TProxy
* Menyempurnakan pemrosesan 4in6
* Memperbaiki plugin Shadowsocks
* Memperbaiki masalah hilangnya alamat sumber dari koneksi transport
* Memperbaiki koneksi outbound SOCKS5 dengan FQDN
* Memperbaiki pembacaan alamat sumber dari grpc-go

#### 1.0.5

* Memperbaiki masalah hilangnya alamat sumber dari koneksi transport
* Memperbaiki koneksi outbound SOCKS5 dengan FQDN
* Memperbaiki pembacaan alamat sumber dari grpc-go

#### 1.1-beta7

* Menambahkan dukungan mux V2Ray dan XUDP untuk inbound VMess
* Menambahkan dukungan XUDP untuk outbound VMess
* Menonaktifkan DF pada outbound direct secara default
* Memperbaiki bug di 1.1-beta6

#### 1.1-beta6

* Menambahkan [outbound URLTest](/configuration/outbound/urltest/)
* Memperbaiki bug di 1.1-beta5

#### 1.1-beta5

* Menampilkan tag dalam perintah version
* Mengalihkan halaman sambutan Clash ke UI eksternal
* Memindahkan implementasi ShadowsocksR ke Clash
* Menjadikan gVisor opsional **1**
* Menata ulang implementasi agar menggunakan miekg/dns
* Menata ulang kontrol pengikatan
* Memperbaiki kompilasi dengan go1.18
* Memperbaiki store-selected pada Clash
* Memperbaiki penutupan koneksi gRPC
* Memperbaiki logika pencocokan aturan port
* Memperbaiki tipe proksi di Clash API

*1*:

Build tag `no_gvisor` digantikan oleh `with_gvisor`.

Stack tun default diubah menjadi system.

#### 1.0.4

* Memperbaiki penutupan koneksi gRPC
* Memperbaiki logika pencocokan aturan port
* Memperbaiki tipe proksi di Clash API

#### 1.1-beta4

* Menambahkan [plugin Shadowsocks](/configuration/outbound/shadowsocks#plugin) bawaan simple-obfs dan v2ray-plugin
* Menambahkan [outbound ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Menambahkan [outbound VLESS dan XUDP](/configuration/outbound/vless/)
* Tidak lagi menunggu respons handshake TCP Hysteria
* Memperbaiki klien SOCKS4
* Memperbaiki inbound Hysteria
* Memperbaiki penulisan serentak

#### 1.0.3

* Memperbaiki klien SOCKS4
* Memperbaiki inbound Hysteria
* Memperbaiki penulisan serentak

#### 1.1-beta3

* Memperbaiki penggunaan klien TLS khusus dalam klien HTTP/2
* Memperbaiki bug di 1.1-beta2

#### 1.1-beta2

* Menambahkan dukungan mode Clash dan penyimpanan pengaturan secara persisten **1**
* Menambahkan dukungan ECH TLS dan uTLS ke opsi TLS outbound **2**
* Memperbaiki permintaan SOCKS4
* Memperbaiki pemrosesan hasil DNS kosong

*1*:

Peralihan mode melalui Clash API dan `store-selected` kini didukung. Lihat [Eksperimental](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) adalah ekstensi TLS yang memungkinkan klien mengenkripsi bagian pertama pesan ClientHello. Lihat [TLS#ECH](/configuration/shared/tls/#field-ech-ech-fields).

uTLS merupakan fork dari “crypto/tls” yang memberikan perlindungan terhadap identifikasi melalui sidik jari ClientHello. Lihat [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Memperbaiki permintaan SOCKS4
* Memperbaiki pemrosesan hasil DNS kosong

#### 1.1-beta1

* Menambahkan dukungan untuk penggunaan bersama VPNService Android **1**
* Menambahkan dukungan tun untuk outbound WireGuard **2**
* Menambahkan stack tun sistem **3**
* Menambahkan filter komentar untuk konfigurasi **4**
* Menambahkan opsi agar header PROXY protocol tidak wajib disertakan
* Menambahkan dukungan penutupan satu arah untuk smux
* Mengaktifkan DF untuk UDP secara default **5**
* Mengatur MTU default tun ke 9000
* Memperbarui gVisor ke 20220905.0

*1*:

Pada versi sebelumnya, VPN Android tidak berfungsi saat tun diaktifkan.

Penggunaan tun melalui VPN dan VPN melalui tun kini didukung. Lihat [Inbound Tun](/configuration/inbound/tun#auto_route).

*2*:

Pada rilis sebelumnya, dukungan outbound WireGuard mengandalkan antarmuka virtual gVisor yang performanya lebih rendah.

Dengan dukungan otomatis untuk antarmuka sistem, performanya kini setara dengan wireguard-go.

*3*:

Stack ini tidak bergantung pada gVisor dan memiliki performa lebih baik dalam beberapa kasus.

Kompatibilitasnya lebih terbatas dan mungkin tidak tersedia di lingkungan tertentu.

*4*:

Berkas konfigurasi JSON dengan komentar kini didukung.

*5*:

Fragmentasi UDP kini diblokir secara default.

shadowsocks-libev, shadowsocks-rust, dan quic-go juga menonaktifkan segmentasi secara default.

Lihat [Field Dial](/configuration/shared/dial#udp_fragment) dan [Field Listen](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Memperbaiki pencocokan alamat 4in6 dalam ip_cidr
* Memperbaiki kesalahan format tingkat log di Clash API
* Memperbaiki masalah tipe proksi yang tidak dikenal di Clash API

#### 1.0

* Memperbaiki penyambungan ulang WireGuard
* Memperbaiki inbound naive
* Memperbaiki pesan kesalahan format JSON
* Memperbaiki pemrosesan sinyal penghentian VMess
* Memperbaiki kesalahan stream Hysteria
* Memperbaiki masalah listener tertutup saat proxyproto gagal

#### 1.0-rc1

* Memperbaiki penulisan stempel waktu log
* Memperbaiki penulisan nol
* Memperbaiki penyambungan paralel pada outbound direct
* Memperbaiki penulisan UDP Trojan
* Memperbaiki perutean DNS
* Menambahkan dukungan atribut untuk Geosite
* Memperbarui dokumentasi [Field Dial](/configuration/shared/dial/)

#### 1.0-beta3

* Menambahkan dukungan [inbound berantai](/configuration/shared/listen#detour)
* Menambahkan item aturan process_path
* Menambahkan dukungan pengalihan di macOS
* Menambahkan [Inbound](/configuration/inbound/shadowtls/), [Outbound](/configuration/outbound/shadowtls/), dan [Contoh](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) untuk ShadowTLS
* Memperbaiki pencarian paket Android untuk pengguna selain pemilik
* Memperbaiki kondisi pemeriksaan tipe socksaddr
* Memperbaiki status sesi smux
* Menata ulang dokumentasi inbound dan outbound
* Perbaikan kecil

#### 1.0-beta2

* Menambahkan opsi strict_route untuk [inbound Tun](/configuration/inbound/tun#strict_route)
* Menambahkan dukungan packetaddr untuk [outbound VMess](/configuration/outbound/vmess/#packet_encoding)
* Menambahkan implementasi gRPC alternatif dengan performa lebih baik
* Menambahkan [image Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Memperbaiki penimpaan tujuan berdasarkan hasil deteksi protokol

#### 1.0-beta1

* Rilis perdana

##### 2022/08/26

* Memperbaiki rute IPv6 di Linux
* Memperbaiki pembacaan pesan DNS

##### 2022/08/25

* Mengatur VMess agar menggunakan zero sebagai pengganti auto jika TLS aktif
* Menambahkan fallback Trojan untuk ALPN
* Menyempurnakan aturan ip_cidr
* Memperbaiki format bind_address
* Memperbaiki proksi HTTP untuk respons terkompresi
* Memperbaiki perutean koneksi

##### 2022/08/24

* Memperbaiki padding naive
* Memperbaiki jalur pencarian Unix
* Memperbaiki penutupan koneksi nondupleks
* Menambahkan dukungan EAB ACME
* Memperbaiki penutupan prematur di Windows dan menangani semua kasus
* Terjemahan awal dokumentasi dalam bahasa Mandarin Sederhana (zh-CN)

##### 2022/08/23

* Menambahkan dukungan [Transpor V2Ray](/configuration/shared/v2ray-transport/) untuk VMess dan Trojan
* Mengizinkan permintaan HTTP tanpa enkripsi pada inbound Naive (kini dapat digunakan dengan nginx)
* Menambahkan dukungan PROXY protocol
* Membebaskan memori setelah startup
* Mengurai X-Forward-For dalam permintaan HTTP
* Menangani sinyal SIGHUP

##### 2022/08/22

* Menambahkan pengaturan strategi untuk setiap [server DNS](/configuration/dns/server/)
* Menambahkan alamat pengikatan ke opsi outbound

##### 2022/08/21

* Menambahkan [outbound Tor](/configuration/outbound/tor/)
* Menambahkan [outbound SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Mencoba mengekstrak alamat IP dari field FQDN pada socksaddr
* Memperbaiki pembacaan paket di Android 12
* Memperbaiki perutean di beberapa perangkat Android
* Menyempurnakan pencarian proses di Linux
* Memperbaiki penulisan permintaan autentikasi nama pengguna dan kata sandi SOCKS5
* Melewati pengikatan ke antarmuka untuk koneksi dengan tujuan privat
* Menambahkan [fallback koneksi Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Menambahkan [Inbound](/configuration/inbound/hysteria/) dan [Outbound](/configuration/outbound/hysteria/) Hysteria
* Menambahkan [penerbit sertifikat TLS ACME](/configuration/shared/tls/)
* Mengizinkan pembacaan konfigurasi dari stdin (-c stdin)
* Memperbarui gVisor ke 20220815.0

##### 2022/08/18

* Memperbaiki pencarian proses dengan stack lwIP
* Memperbaiki masalah server Shadowsocks yang berhenti tiba-tiba
* Memperbaiki masalah tun yang berhenti tiba-tiba di Darwin
* Memperbaiki penulisan log ke berkas

##### 2022/08/17

* Menyempurnakan transpor DNS asinkron

##### 2022/08/16

* Menambahkan item aturan ip_version (rute/DNS)
* Menambahkan outbound [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Menambahkan dukungan aturan UID, pengguna Android, dan paket dalam perutean [Tun](/configuration/inbound/tun/).

##### 2022/08/13

* Memperbaiki penulisan DNS serentak

##### 2022/08/12

* Peningkatan performa
* Menambahkan opsi UoT untuk outbound [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Menambahkan opsi UoT untuk outbound [Shadowsocks](/configuration/outbound/shadowsocks/) dan dukungan UoT untuk semua inbound

##### 2022/08/10

* Menambahkan inbound [Naive](/configuration/inbound/naive/) dengan fitur lengkap
* Perbaikan opsi server DNS default [#9] oleh iKirby

##### 2022/08/09

Belum ada catatan perubahan sebelum tanggal ini.

[#9]: https://github.com/SagerNet/sing-box/pull/9
