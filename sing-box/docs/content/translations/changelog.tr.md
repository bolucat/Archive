---
title: Değişiklik Günlüğü
---

#### 1.15.0-beta.1

* IKEv2 istemci ve sunucu desteği eklendi **1**
* MASQUE istemcisinin diğer sunucularla uyumluluğu iyileştirildi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni [IKEv2 İstemcisi](/configuration/endpoint/ikev2-client/) ve [IKEv2 Sunucusu](/configuration/endpoint/ikev2-server/) uç noktaları IKEv2/IPsec VPN desteği sağlar. Yeni [IKEv2 DNS sunucusu](/configuration/dns/server/ikev2/), VPN sunucusunun sağladığı DNS ayarlarını kullanır.

**2**:

[MASQUE İstemcisi](/configuration/endpoint/masque-client/) artık daha fazla sunucuyla uyumluluk için statik tünel adreslerini ve yeni protokol seçeneklerini destekliyor.

#### 1.15.0-alpha.18

* Tailscale uç noktasına yeniden kimlik doğrulama desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Artık grafik arayüzlü istemciler, Dashboard veya `sing-box api tailscale reauthenticate` aracılığıyla oturumu kapatmadan bir [Tailscale](/configuration/endpoint/tailscale/) uç noktası için yeniden kimlik doğrulayabilirsiniz.

#### 1.14.9

* iOS ve tvOS için App Store derlemelerinde artık `tun.loopback_address` reddediliyor
* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.17

* tailscale, v1.106.3 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.14.8

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.16

* Düzeltmeler ve iyileştirmeler

#### 1.14.7

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.15

* Düzeltmeler ve iyileştirmeler

#### 1.14.6

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.14

* go1.25 desteği kaldırıldı **1**
* Linux masaüstü istemcisi paketinin komut satırı istemcisi paketiyle çakışması giderildi **2**
* quic-go, v0.66.0 sürümüne güncellendi
* tailscale, v1.106.1 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

**1**:

Bakım zorlukları nedeniyle sing-box 1.15.0 sürümünü derlemek için en az Go 1.26.11 gerekir.

**2**:

Linux [masaüstü istemcisi](/clients/desktop/) (`SFL`) paketinin adı `sing-box` iken `sfl` olarak değiştirildi. Paket artık `/usr/bin/sing-box` dosyasını yüklemiyor. Mevcut SFL kullanıcılarının yeni paketi yüklemeden önce eski `sing-box` paketini bir defaya mahsus kaldırması gerekir (`/var/lib/sing-box-daemon` dizinindeki arka plan hizmeti verileri korunur).

#### 1.14.5

* NaiveProxy, 154.0.8037.49-2 sürümüne güncellendi
* Linux masaüstü istemcisi paketinin komut satırı istemcisi paketiyle çakışması giderildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Linux [masaüstü istemcisi](/clients/desktop/) (`SFL`) paketinin adı `sing-box` iken `sfl` olarak değiştirildi. Paket artık `/usr/bin/sing-box` dosyasını yüklemiyor. Mevcut SFL kullanıcılarının yeni paketi yüklemeden önce eski `sing-box` paketini bir defaya mahsus kaldırması gerekir (`/var/lib/sing-box-daemon` dizinindeki arka plan hizmeti verileri korunur).

#### 1.15.0-alpha.13

* Düzeltmeler ve iyileştirmeler

#### 1.14.4

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.12

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.11

* Düzeltmeler ve iyileştirmeler

#### 1.14.3

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.10

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.9

* NaiveProxy, 154.0.8037.49-2 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.8

* `dns_server_address` ve `dns_search_domain` kural öğeleri eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

DNS sunucularının sistemden, DHCP’den veya VPN’den aldığı sunucu adreslerini ve arama alan adlarını eşleştirir.

[Yönlendirme Kuralı](/configuration/route/rule/#dns_server_address) ve [DNS Kuralı](/configuration/dns/rule/#dns_server_address) bölümlerine bakın.

#### 1.14.2

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.7

* MASQUE istemci ve sunucu desteği eklendi **1**
* HTTP vekil sunucusuna HTTP/2, HTTP/3 ve UDP desteği eklendi **2**
* TLS için sertifikanın tamamını sabitleme desteği eklendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni [MASQUE İstemcisi](/configuration/endpoint/masque-client/) ve [MASQUE Sunucusu](/configuration/endpoint/masque-server/) uç noktaları, HTTP üzerinden IP trafiğine aracılık eder (CONNECT-IP). HTTP/1.1, HTTP/2 ve HTTP/3 ile adres atamayı ve rota duyurularını destekler. Dâhilî ağ yığınını veya sistemin TUN arayüzünü kullanabilirler.

**2**:

HTTP vekil sunucusu uygulaması yeniden yazıldı. Gelen ve giden HTTP bağlantılarına HTTP/2 ve HTTP/3 desteğinin yanı sıra CONNECT-UDP aracılığıyla UDP trafiğini iletme desteği eklendi.

Giden HTTP bağlantıları artık varsayılan olarak HTTP/2 kullanıyor ve gerektiğinde otomatik olarak HTTP/1.1 sürümüne dönüyor. `path` seçeneğini veya `Host` üst bilgisini kullanan yapılandırmalar HTTP/1.1 kullanmaya devam ediyor. HTTP/3, `version` seçeneğiyle etkinleştirilebilir.

“MASQUE VPN” terimi genellikle CONNECT-IP’yi ifade eder. CONNECT ile CONNECT-UDP’nin birlikte kullanılması ise HTTP vekil sunucularının işlevlerini genişletir. IETF, CONNECT-UDP ve CONNECT-IP’yi topluca [MASQUE](https://datatracker.ietf.org/wg/masque/about/) olarak adlandırır. TCP trafiğini vekil sunucu üzerinden iletmek için kullanılan geleneksel CONNECT yöntemi kendi başına bir MASQUE protokolü değildir.

[Gelen HTTP Bağlantısı](/configuration/inbound/http/) ve [Giden HTTP Bağlantısı](/configuration/outbound/http/) bölümlerine bakın.

**3**:

Yeni `certificate_sha256` ve `client_certificate_sha256` TLS seçenekleri, mevcut açık anahtar sabitleme seçeneklerini tamamlayarak sertifikanın tamamının SHA-256 özetini sabitler.

[TLS](/configuration/shared/tls/) bölümüne bakın.

#### 1.15.0-alpha.6

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.5

* Tailcat desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Tailcat](https://github.com/tailscale/tailcat), Tailscale’in denetim düzlemi olmadan çalışan veri düzlemidir. NAT geçişini destekleyen noktadan noktaya WireGuard tünellerini DERP aracılığıyla kurar.

[Gelen Tailcat Bağlantısı](/configuration/inbound/tailcat/) ve [Giden Tailcat Bağlantısı](/configuration/outbound/tailcat/) bölümlerine bakın.

DERP hizmeti, yeni `verify_client_inbound` ve `verify_client_key` seçenekleriyle Tailcat istemcilerini doğrulayabilir. [DERP Hizmeti](/configuration/service/derp/#verify_client_inbound) bölümüne bakın.

#### 1.15.0-alpha.4

* Düzeltmeler ve iyileştirmeler

#### 1.14.1

* Düzeltmeler ve iyileştirmeler

#### 1.15.0-alpha.3

* Yeni TCP/IP yığınıyla TUN performansı önemli ölçüde artırıldı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

1.15.0 sürümünden itibaren sing-tun kendi TCP/IP yığınını kullanıyor. Yeni yığın, önceki tüm uygulamalara kıyasla en yüksek performans, enerji verimliliği ve bellek kullanımı açısından önemli iyileştirmeler sunuyor. Kullanmak için `stack` seçeneğini kaldırın.

`stack` seçeneği kullanımdan kaldırıldı ve sing-box 1.17.0 sürümünde kaldırılacak. [Geçiş](/migration/#tun-yığınını-geçirme-migrate-tun-stack) bölümüne bakın.

#### 1.15.0-alpha.1

* Android’e tam işlevli `auto_redirect` desteği eklendi **1**
* Uç noktalara `on_demand` seçeneği eklendi **2**
* Önbellek dosyasına yazma işlemleri için arabelleğe alma desteği eklendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Android’de grafik arayüzlü istemcinin root hizmeti veya root yetkili bir kabuk üzerinden artık `auto_redirect` tam olarak destekleniyor.

[TUN](/configuration/inbound/tun/#auto_redirect) bölümüne bakın.

**2**:

Gerektiğinde uç noktanın bağlantısının kesilmesine izin verir.

[WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN İstemcisi](/configuration/endpoint/openvpn-client/#on_demand) ve [OpenConnect](/configuration/endpoint/openconnect/#on_demand) bölümlerine bakın.

**3**:

[Önbellek Dosyası](/configuration/experimental/cache-file/#buffer_size) bölümüne bakın.

#### 1.14.0

1.13 sürümünden bu yana yapılan önemli değişiklikler

* iOS ve tvOS istemcileri yeniden [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793)’da **1**
* OpenVPN istemci ve sunucu desteği eklendi **2**
* OpenConnect istemci desteği eklendi **3**
* Snell protokolü desteği eklendi **4**
* L3 iletme desteği ve köprü türünde giden bağlantı eklendi **5**
* Ağ ad alanı desteği eklendi **6**
* sing-box API hizmeti, Dashboard ve uzaktan denetim kullanıma sunuldu **7**
* `api` komutu eklendi **8**
* USB/IP hizmetleri eklendi **9**
* Hysteria Realm hizmeti ve Hysteria2 için NAT geçişi desteği eklendi **10**
* Hysteria2’ye Chrome QUIC parmak izi taklidi, BBR profili, rastgele atlama aralıkları ve gecko gizleme desteği eklendi **11**
* `evaluate` DNS kuralı eylemi, Yanıt Eşleştirme Alanları ve DNS yanıtlarını paralel değerlendirme desteği eklendi **12**
* `ip_version` ve `query_type` artık dâhilî DNS sorgularında da geçerli **13**
* Kural setlerinin nasıl eşleştirileceğinin belirsiz olduğu durumlar düzeltildi **14**
* İyimser DNS önbelleği eklendi **15**
* DNS sorguları için zaman aşımı seçenekleri eklendi **16**
* mDNS sunucusu ve `preferred_by` DNS kuralı öğesi eklendi **17**
* `source_mac_address` ve `source_hostname` kural öğeleri eklendi **18**
* TUN DNS modu özelleştirilebilir hâle getirildi ve arayüzün DNS sorguları varsayılan olarak yakalanmaya başladı **19**
* Yeni UDP NAT seçenekleri eklendi **20**
* Ön eşlemeye `sniff` desteği eklendi **21**
* HTTP istemcileri birleştirildi **22**
* HTTP/2 ve QUIC parametreleri birleştirildi **23**
* ACME desteği sertifika sağlayıcı sistemine taşındı **24**
* Cloudflare Origin CA ve Tailscale sertifika sağlayıcıları eklendi **25**
* TLS taklidi desteği eklendi **26**
* Windows ve Apple TLS motorları ile Apple HTTP motoru eklendi **27**
* Tailscale SSH sunucusu ve Taildrop desteği eklendi **28**
* JSON Schema desteği eklendi **29**
* Kural setlerine birden çok etiket ve `initial_path` desteği eklendi **30**
* Yönlendirme, DNS ve başlıksız kurallara `package_name_regex` öğesi eklendi
* `query_client_subnet` ve `query_dnssec` DNS kuralı öğeleri ile `remove_client_subnet` DNS kuralı eylem seçeneği eklendi
* Giden SSH bağlantılarında şifreleme, MAC ve anahtar değişimi algoritmaları artık seçilebiliyor
* Gelen cloudflared bağlantısı eklendi
* TUN’a `include_mac_address` ve `exclude_mac_address` seçenekleri eklendi
* TLS’ye `handshake_timeout` seçeneği eklendi
* Tailscale’e `listen_port` ve `accept_search_domain` seçenekleri eklendi
* Yorumlar artık biçimlendirme sırasında korunuyor
* Kararlaştırıldığı üzere [Kullanımdan Kaldırılan Özellikler](/deprecated/) kaldırıldı
* Windows ve Linux için [sing-box for Desktop](/clients/desktop/) kullanıma sunuldu **31**
* iOS için jailbreak sürümü eklendi **32**
* Apple, Android ve masaüstü istemcilerine JSON düzenleyicisinde otomatik tamamlama, güç raporu ve dışa aktarılan raporları şifreleme özellikleri eklendi. Güncelleyici iyileştirildi
* Linux paketleri ve Docker için beta, testing ve oldstable yayın kanalları eklendi **33**
* go1.24 desteği kaldırıldı **34**
* quic-go, v0.61.0 sürümüne güncellendi
* gVisor, 20260727.0 sürümüne güncellendi
* Tailscale, v1.102.1 sürümüne güncellendi
* uTLS, v1.8.7 sürümüne güncellendi
* NaiveProxy, v150.0.7871.63-2 sürümüne güncellendi

**1**:

Apple platformlarındaki istemciler yeni bir Apple geliştirici hesabına taşındı. iOS ve tvOS istemcileri sing-box MT adıyla yeniden App Store’da. Önceki App Store sürümünü (sing-box VT) kullananların yeni uygulamayı yüklemesi gerekiyor.

Yetki kısıtlamaları nedeniyle SFM artık macOS App Store’da sunulmuyor. [Bağımsız sürümü](/clients/apple/#i̇ndirme-bağımsız-macos-sürümü-download-macos-standalone-version) kullanın. Önceki uygulamadaki profiller ve ayarlar bu sürüme aktarılmaz. [Geçiş](/migration/#macos-bağımsız-istemci-verilerini-geçirme-migrate-the-macos-standalone-client-data) bölümüne bakın.

**2**:

Yeni [OpenVPN İstemcisi](/configuration/endpoint/openvpn-client/) ve [OpenVPN Sunucusu](/configuration/endpoint/openvpn-server/) uç noktaları standart OpenVPN istemci ve sunucularıyla uyumludur. Sabit anahtar modunu, eski şifreleme ve özet algoritmalarını, OpenVPN uyumlu sertifika denetimlerini ve tünel adresleme, MSS hesaplama, yeniden oynatma pencereleri, zamanlayıcılar ve TLS parametrelerini yeniden belirleme seçeneklerini destekler. Yeni [OpenVPN DNS sunucusu](/configuration/dns/server/openvpn/), OpenVPN sunucularının gönderdiği DNS seçeneklerini kullanır. sing-box’ın grafik arayüzlü istemcileri ve [Dashboard](https://github.com/SagerNet/sing-box-dashboard) üzerinden etkileşimli istemci kimlik doğrulaması yapılabilir.

**3**:

Yeni [OpenConnect İstemcisi](/configuration/endpoint/openconnect/) uç noktası Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ve Juniper Network Connect VPN sunucularını destekler. AnyConnect için tek oturum açma (SSO) ve sıkıştırma, mevcut kimlik doğrulama oturumları, OIDC Bearer kimlik doğrulaması ve [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) aracılığıyla Fortinet ana makine denetimi de desteklenir. Yeni [OpenConnect DNS sunucusu](/configuration/dns/server/openconnect/), sunucunun gönderdiği bölünmüş DNS çözümleyicilerini kullanır. sing-box’ın grafik arayüzlü istemcileri ve [Dashboard](https://github.com/SagerNet/sing-box-dashboard) üzerinden etkileşimli kimlik doğrulaması yapılabilir.

**4**:

Surge, kaynak kodunu kapalı tutarak ve yaygınlaşmasını önleyerek [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) protokolünün gizli kalabileceğini düşünüyor. Ancak 2026’da bu artık mümkün değil. Snell, TCP davranışını eksiksiz koruyan çoklama desteği ve trafik özelliklerinin çeşitliliği gibi diğer rastgele trafik protokollerinde bulunmayan avantajlara hâlâ sahip. Bu nedenle tekerleği yeniden icat etmek yerine [Snell’i Go ile uyguladık](https://github.com/SagerNet/sing-snell). v5 QUIC vekil sunucusu dışında tüm özellikleri destekliyoruz. Davranışını resmî uygulamayla olabildiğince tutarlı tuttuk ve en az onun kadar yüksek performans elde ettik.

[Gelen Snell Bağlantısı](/configuration/inbound/snell/) ve [Giden Snell Bağlantısı](/configuration/outbound/snell/) bölümlerine bakın.

**5**:

sing-box 1.13.0 sürümünde sunulan ICMP vekil sunucu desteğini genişlettik. Gelen L3 bağlantılarından (TUN, WireGuard ve Tailscale) alınan TCP ve UDP trafiği artık L3’ten L4’e dönüştürülmeden doğrudan L3 düzeyinde WireGuard ve Tailscale uç noktalarına iletilebilir.

Yeni [`bridge`](/configuration/outbound/bridge/) giden bağlantısı, `direct` türünün L3 karşılığıdır. TUN’dan veya diğer L3 uç noktalarından gelen L3 trafiğini (TCP, UDP ve ICMP) doğrudan bir ağ arayüzünden dışarı iletir. Yükseltilmiş yetkiler gerektirir. Linux, macOS, Windows (WinDivert aracılığıyla), root erişimli Android ve jailbreak uygulanmış iOS’te desteklenir. [`preferred_by`](/configuration/route/rule/#preferred_by) yönlendirme kuralı öğesiyle de çalışır.

[Ön Eşleme](/configuration/shared/pre-match/) bölümüne bakın.

**6**:

Yeni [`network_namespaces`](/configuration/network-namespace/) seçeneği, gelen ve giden bağlantılar için Linux ağ ad alanları tanımlar. Bu ad alanlarına TUN’un yeni [`netns`](/configuration/inbound/tun/#netns) alanı ile [Listen](/configuration/shared/listen/#netns) ve [Dial](/configuration/shared/dial/#netns) ayarlarındaki mevcut `netns` alanları üzerinden etiketle başvurulur.

[`unshare`](/configuration/network-namespace/unshare/) türü başlangıçta root yetkileri gerekmeden ad alanını oluşturur. Böylece root yetkisi olmadan çalışan sing-box, `nsenter` ile girilebilen bir ad alanında tun arayüzü sağlayabilir (`auto_route` ve `auto_redirect` dâhil).

**7**:

Yeni [sing-box API hizmeti](/configuration/service/api/), çalışan sing-box örneğini izlemeye ve denetlemeye yarayan bir gRPC sunucusudur. Grafik arayüzlü istemcilerin yerel olarak kullandığı arayüzü sunar. Hizmet durumuna, günlüklere, giden bağlantı gruplarına (seçim ve URL testleri), Clash moduna, bağlantı takibine ve ağ kalitesi testleri, STUN testleri ve Tailscale işlemleri gibi araçlara erişim sağlar. Ayrıca [`dashboard`](/configuration/service/api/#dashboard) seçeneğiyle [sing-box-dashboard](/configuration/service/api/#dashboard) uygulamasını indirip güncelleyebilir ve doğrudan kendi dinleyicisi üzerinden sunabilir.

Grafik arayüzlü istemciler, API hizmetini çalıştıran uzak sing-box örneklerini denetleyebilir. API hizmetinin yeni web istemcisi [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard), grafik arayüzlü istemcilerle neredeyse aynı deneyimi sunar. Herkese açık örneğe <http://sing-box-dashboard.sagernet.org> adresinden veya dash.sing-box.app kısayolundan ulaşabilirsiniz.

**8**:

Yeni `sing-box api` komutu, [API hizmeti](/configuration/service/api/) için bir komut satırı istemcisidir. Grafik arayüzlü istemcilerde ve Dashboard’da bulunan işlemlerin aynısını sunar.

**9**:

Yeni [USB/IP Sunucusu](/configuration/service/usbip-server/) ve [USB/IP İstemcisi](/configuration/service/usbip-client/) hizmetleri, USB aygıtlarını [USB/IP](https://usbip.sourceforge.net/) protokolü üzerinden dışa ve içe aktarır. Bu hizmetler, standart USB/IP ile uyumlu olup sistem çalışırken aygıt takıp çıkarmayı destekleyen [sing-usbip](https://github.com/SagerNet/sing-usbip) üzerine kuruludur. Yapılandırmada seçilen yerel aygıtları dışa aktarma işlemi (`provider: default`) Linux, Windows ve macOS’te komut satırından yapılır ve yükseltilmiş yetkiler gerektirir (macOS’te ayrıca CGO ile derleme yapılması ve Sistem Bütünlüğü Koruması’nın devre dışı bırakılması gerekir). `provider: dynamic` kullanıldığında aygıtlar çalışma zamanında grafik arayüzlü istemciler veya [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) tarafından API hizmeti üzerinden sağlanır.

**10**:

Yeni [Hysteria Realm hizmeti](/configuration/service/hysteria-realm/), Hysteria2 NAT geçişi için bir buluşma noktası sağlar. NAT arkasındaki Hysteria2 sunucuları yeni [`realm`](/configuration/inbound/hysteria2/#realm) gelen bağlantı alanıyla Realm hizmetine kaydolur. İstemciler de yeni [`realm`](/configuration/outbound/hysteria2/#realm) giden bağlantı alanıyla bu hizmet üzerinden sunuculara bağlanır. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version), Realm bağlantılarını tek bir IP sürümüyle sınırlar. [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ise UPnP veya NAT-PMP aracılığıyla yerel ağ geçidinde bir UDP bağlantı noktası eşlemesini etkin tutar.

**11**:

Hysteria2 istemci bağlantıları artık varsayılan olarak Chrome’un QUIC el sıkışmasını taklit ediyor. Bu, el sıkışma parmak izinden trafiği tanımayı zorlaştırıyor. Chrome, Ed25519 desteği bildirmediğinden Ed25519 sertifikası kullanan sunucularda el sıkışma başarısız olur. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) seçeneğine bakın.

Ayrıca [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) ve [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) seçenekleri eklendi. QUIC trafiğini gizlemek için artık `salamander` seçeneğinin yanı sıra [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) ve [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) değerleri ayarlanabilen yeni `gecko` türü de kullanılabilir.

**12**:

Yanıt Eşleştirme Alanları ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ve [`response_extra`](/configuration/dns/rule/#response_extra)) değerlendirilen DNS yanıtını eşleştirir. Yeni [`match_response`](/configuration/dns/rule/#match_response) alanıyla etkinleştirilen bu alanları daha önce çalışan bir [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS kuralı eylemi doldurur. Değerlendirilen yanıt bir [`respond`](/configuration/dns/rule_action/#respond) eylemiyle doğrudan da döndürülebilir.

`evaluate` her yanıta bir `tag` atayabilir. Böylece değerlendirilen birden çok yanıt bir arada tutulabilir ve etiketli `match_response` kurallarıyla aralarından seçim yapılabilir. Yeni [`race`](/configuration/dns/rule_action/#race) alanı, yanıta bağlı kuralların paralel olarak yarışmasına olanak tanır. İlk eşleşen kural uygulanır ve kalan sorgular iptal edilir. `speculative` seçeneği, yarışan kuralların sonucu henüz beklenirken `evaluate` ve `route` sorgularını başlatabilir.

Bu değişiklikle DNS kurallarındaki Eski Adres Filtresi Alanları (`match_response` olmadan `ip_cidr` ve `ip_is_private`), eski `strategy` DNS kuralı eylem seçeneği ve eski `rule_set_ip_cidr_accept_empty` DNS kuralı öğesi kullanımdan kaldırıldı. Üçü de sing-box 1.16.0 sürümünde kaldırılacak. [Geçiş](/migration/#adres-filtresi-alanlarını-yanıt-eşleştirmeye-geçirme-migrate-address-filter-fields-to-response-matching) bölümüne bakın.

**13**:

DNS kurallarındaki `ip_version` ve `query_type` ile başvurulan kural setlerindeki `query_type` artık DNS kurallarının her değerlendirilmesinde geçerli. Buna belirli bir DNS sunucusunu hedeflemeyen dâhilî alan adı çözümlemelerinden kaynaklanan eşleşmeler de dâhildir (örneğin `server` ayarlanmamış bir `resolve` yönlendirme kuralı eylemi). Bu alanların **12** numaralı maddede kullanımdan kaldırılan eski DNS alanlarından herhangi biriyle aynı DNS yapılandırmasında kullanılması artık desteklenmiyor ve başlangıçta reddediliyor. [Geçiş](/migration/#dns-kurallarında-ip_version-ve-query_type-davranış-değişiklikleri-ip_version-and-query_type-behavior-changes-in-dns-rules) bölümüne bakın.

**14**:

Kural seti eşleştirmesini hep birleştirilmiş eşleştirme olarak tanımladık. Buna göre kural setindeki kuralların alanları, sete başvuran kuralla birleştirilmiş sayılır. Ancak bu açıklama yalnızca kural setinde `invert` içermeyen tek bir `default` kuralı bulunduğunda sezgiseldir. Birleştirilmiş eşleştirme artık yalnızca bu durumla sınırlı. Başvurulan diğer tüm kural setleri birer `other field` olarak değerlendirilir ve kurallarından herhangi biri tek başına eşleştiğinde eşleşir. Düzeltilen durumlarda önceki davranış fiilen tanımsız, beklentilere aykırı ve anlaşılması güçtü. Bu nedenle değişikliğin geriye dönük uyumluluğu bozduğunu düşünmüyoruz. Tek istisna, hazırlayan kişinin bile nasıl çalıştığını bilmediği yapılandırmalar.

**15**:

İyimser DNS önbelleği, süresi dolmuş bir yanıtı arka planda yenilerken hemen döndürür. Böylece yinelenen sorgularda en uzun bekleme süreleri kısalır. DNS seçeneklerindeki [`optimistic`](/configuration/dns/#optimistic) ile etkinleştirilir ve yeni [`store_dns`](/configuration/experimental/cache-file/#store_dns) önbellek dosyası seçeneğiyle yeniden başlatmalar arasında korunabilir. DNS kuralı eylemlerinde ve `resolve` yönlendirme kuralı eyleminde sorgu başına ayarlanabilen bir [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) alanı da vardır.

Bu değişiklikle `independent_cache` DNS seçeneği ve yerini `store_dns` seçeneğine bırakan `store_rdrc` önbellek dosyası seçeneği kullanımdan kaldırıldı. İkisi de sing-box 1.16.0 sürümünde kaldırılacak. [Geçiş](/migration/#bağımsız-dns-önbelleğini-geçirme-migrate-independent-dns-cache) bölümüne bakın.

**16**:

[`dns.timeout`](/configuration/dns/#timeout) eklendi. Bu değer [DNS kuralı eylemi](/configuration/dns/rule_action/#timeout) ve [`resolve` yönlendirme kuralı eylemi](/configuration/route/rule_action/#timeout) aracılığıyla her sorgu için ayrı ayrı değiştirilebilir. Ayrıca [`domain_resolver`](/configuration/shared/dial/#domain_resolver) için bir `timeout` alanı eklendi.

**17**:

Yeni [mDNS sunucusu](/configuration/dns/server/mdns/), yerel ağda çok noktaya yayın yoluyla sorgu gönderir. Varsayılan [yerel DNS sunucusu](/configuration/dns/server/local/) artık `*.local.` alanını ve IPv4/IPv6 bağlantı yerel adreslerinin ters arama bölgelerini de çözümler. Yeni [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) seçeneği tek etiketli ana makine adlarına ilişkin sorguları [komşu çözümleyicisini](/configuration/shared/neighbor/) kullanarak yanıtlar.

Yeni [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS kuralı öğesi, listelenen DNS sunucularının tercih ettiği alan adlarını eşleştirir. `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` ve `resolved` türündeki sunucular desteklenir.

**18**:

[Komşu çözümlemesi](/configuration/shared/neighbor/) aracılığıyla yerel ağdaki aygıtları MAC adresine ve ana makine adına göre eşleştiren yeni kural öğeleri eklendi. Linux ve macOS’in yanı sıra Android ve macOS için geliştirilen grafik arayüzlü istemcilerde de desteklenir.

[Yönlendirme Kuralı](/configuration/route/rule/#source_mac_address) ve [DNS Kuralı](/configuration/dns/rule/#source_mac_address) bölümlerine bakın.

**19**:

Gelen TUN bağlantısına [`dns_mode`](/configuration/inbound/tun/#dns_mode) ve [`dns_address`](/configuration/inbound/tun/#dns_address) eklendi. Varsayılan `hijack` modu artık platformun yerleşik arayüz DNS ayarlarını yapılandırıyor (Linux’ta `systemd-resolved`, Windows ve Apple’da arayüz başına DNS). Ayrıca platform düzeyinde DNS sorgularını yakalamak için Linux’ta bir `iproute2` kuralı, `auto_redirect` etkinse nftables DNAT, Windows’ta ise `strict_route` etkinse WFP filtreleri kuruyor.

**20**:

Yeni [UDP NAT](/configuration/shared/udp-nat/) alanları [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ve [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max), gelen TUN ve TProxy bağlantılarıyla WireGuard uç noktasında NAT eşleme ve filtreleme davranışlarını ve UDP NAT oturum sayısının üst sınırını yapılandırır.

**21**:

`sniff` eylemi artık UDP bağlantılarının ön eşlemesinde çalışıyor.

[Ön Eşleme](/configuration/shared/pre-match/#sniff) bölümüne bakın.

**22**:

Yeni üst düzey [`http_clients`](/configuration/shared/http-client/) seçeneği, yeniden kullanılabilir HTTP istemcilerini tanımlar (motor, sürüm, bağlantı kurucu, TLS, HTTP/2 ve QUIC parametreleri). Dışarıya HTTP isteği gönderen bileşenler (uzak kural setleri, ACME ve Cloudflare Origin CA sertifika sağlayıcıları ve DERP `verify_client_url`) artık her bileşende ayrı ayrı tanımlanan bağlantı kurma ve TLS alanları yerine doğrudan bir HTTP istemcisi nesnesi veya bir `http_clients` girdisinin etiketini kabul ediyor.

[`route.default_http_client`](/configuration/route/#default_http_client), uzak kural setleri için varsayılan istemciyi seçer. `http_clients` tamamen boş olduğunda varsayılan giden bağlantıyı kullanan eski davranış kullanımdan kaldırıldı. Bu davranış eski `download_detour` uzak kural seti seçeneğiyle birlikte sing-box 1.16.0 sürümünde kaldırılacak.

**23**:

[HTTP/2](/configuration/shared/http2/) ve [QUIC](/configuration/shared/quic/) parametreleri artık QUIC tabanlı giden bağlantılar ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ve HTTP/2 veya HTTP/3 kullanan HTTP istemcileri arasında paylaşılıyor.

Bu değişiklikle Hysteria v1’in `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ve `disable_mtu_discovery` ayar alanları kullanımdan kaldırıldı. Bu alanlar sing-box 1.16.0 sürümünde kaldırılacak.

**24**:

Doğrudan TLS içinde tanımlanan ACME seçenekleri kullanımdan kaldırıldı. Yerine yeni [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS alanıyla başvurulan [sertifika sağlayıcı](/configuration/shared/tls/#certificate_provider) sistemi getirildi. [ACME](/configuration/shared/certificate-provider/acme/) sağlayıcısına `account_key`, `key_type`, `profile` (IP adresi sertifikaları dâhil) ve `http_client` seçenekleri eklendi. [DNS-01 doğrulaması](/configuration/shared/dns01_challenge/) sağlayıcılarına ise `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` ve `override_domain` seçenekleri eklendi. [Geçiş](/migration/#satır-içi-acmeyi-sertifika-sağlayıcıya-geçirme-migrate-inline-acme-to-certificate-provider) bölümüne bakın.

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) ve [Tailscale](/configuration/shared/certificate-provider/tailscale/) bölümlerine bakın.

**26**:

Giden TLS bağlantılarına [`spoof`](/configuration/shared/tls/#spoof) ve [`spoof_method`](/configuration/shared/tls/#spoof_method) alanları, yönlendirme kuralı eylemlerine [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) ve [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) alanları eklendi. Etkinleştirildiğinde SNI filtreleyen ara ağ aygıtlarını yanıltmak için gerçek el sıkışmasından önce izin listesindeki bir SNI değerini taşıyan sahte bir ClientHello gönderilir. Linux ve macOS’te `CAP_NET_RAW` + `CAP_NET_ADMIN` veya root yetkileri, Windows’ta ise yönetici yetkileri gerekir (ARM64 desteklenmez).

**27**:

Giden TLS bağlantılarındaki [`engine`](/configuration/shared/tls/#engine) alanının yeni `windows` değeri, Windows 17763 ve sonraki derlemelerde TLS el sıkışmasını SSPI aracılığıyla Schannel üzerinden gerçekleştirir.

Giden TLS bağlantılarındaki `engine` alanının yeni `apple` değeri TLS el sıkışmasını `Network.framework` üzerinden gerçekleştirir. [HTTP istemcisinin `engine` alanı](/configuration/shared/http-client/#engine) için yeni `apple` değeri ise HTTP isteklerini `NSURLSession` üzerinden gönderir.

**28**:

Yeni [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) alanı, tailnet üzerinde 22 numaralı bağlantı noktasında bir Tailscale SSH sunucusu çalıştırır. Erişim, Tailscale yönetim konsolundaki SSH erişim denetim listesiyle (ACL) yönetilir.

[Tailscale](/configuration/endpoint/tailscale/) uç noktaları artık [Taildrop](https://tailscale.com/kb/1106/taildrop) özelliğini de destekliyor. Alınan dosyalar [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ile yapılandırılan dizinde saklanır. Dosyalar grafik arayüzlü istemciler, Dashboard veya `sing-box api` komutu aracılığıyla gönderilebilir ve yönetilebilir.

**29**:

sing-box artık yapılandırması için bir [JSON Schema](/configuration/schema/) sunuyor. Böylece uyumlu düzenleyicilerde otomatik tamamlama ve doğrulama yapılabiliyor. Belgelerle birlikte yayımlanan şema yeni üst düzey `$schema` alanıyla seçilebilir. Yeni `sing-box schema` komutu ise mevcut ikili dosyayla ve derleme etiketleriyle eşleşen bir şema oluşturur.

**30**:

Kural setinin [`tag`](/configuration/rule-set/#tag) alanı artık diğer seçenekleri ortak olan birden çok kural setini tek seferde tanımlamak için bir etiket listesi kabul ediyor. `path` veya `url` içindeki `{tag}` yer tutucusu her etiket için ilgili etiketle değiştirilir. Yeni [`initial_path`](/configuration/rule-set/#initial_path) seçeneği uzak kural setlerinin başlangıç içeriğini sağlar.

**31**:

Yeni [sing-box for Desktop](/clients/desktop/) istemcisi, diğer standart grafik arayüzlü sing-box istemcileriyle aynı deneyimi sunar. Windows 10 ve üzeri (x64 / x86 / arm64) ile Linux (x64 / arm64 / armv7l) için [GitHub Releases](https://github.com/SagerNet/sing-box/releases) üzerinden dağıtılır.

**32**:

iOS için [sing-box for Apple](/clients/apple/) istemcisinin yeni jailbreak derlemesi kullanıma sunuldu. Rootless jailbreak uygulanmış iOS 15.0 ve üzeri için [GitHub Releases](https://github.com/SagerNet/sing-box/releases) üzerinden `.deb` paketi olarak dağıtılır (`SFI-iphoneos-arm64.deb`). App Store ve TestFlight derlemelerinden farklı olarak aygıtta bir [Tailscale SSH sunucusu](/configuration/endpoint/tailscale/#ssh_server) çalıştırabilir. Ayrıca yönlendirme ve DNS kurallarında [süreç eşleştirmeyi](/configuration/route/rule/#process_name) destekler.

**33**:

Linux paketleri ve Docker kalıpları artık dört kanalda yayımlanıyor. Bunlar `sing-box` / `latest` (kararlı sürüm), `sing-box-beta` / `latest-beta` (kararlı dalın ön sürümü), `sing-box-testing` / `latest-testing` (test dalı) ve `sing-box-oldstable` / `latest-oldstable` (önceki kararlı dal).

**34**:

Bakım zorlukları nedeniyle sing-box 1.14.0 sürümünü derlemek için en az Go 1.25 gerekir.

#### 1.14.0-rc.5

* Düzeltmeler ve iyileştirmeler

#### 1.13.21

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-rc.4

* Düzeltmeler ve iyileştirmeler

#### 1.13.20

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-rc.2

* Apple platformlarındaki istemciler yeni bir Apple geliştirici hesabına taşındı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Bağımsız macOS istemcisinde önceki profiller ve ayarlar aktarılmaz. [Geçiş](/migration/#macos-bağımsız-istemci-verilerini-geçirme-migrate-the-macos-standalone-client-data) bölümüne bakın.

#### 1.14.0-rc.1

* Düzeltmeler ve iyileştirmeler

#### 1.13.19

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-beta.16

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-beta.15

* `api` komutu eklendi **1**
* Taildrop desteği eklendi **2**
* Tailscale uç noktasına `listen_port` seçeneği eklendi
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni `sing-box api` komutu, [API hizmeti](/configuration/service/api/) için bir komut satırı istemcisidir. Grafik arayüzlü istemcilerde ve Dashboard’da bulunan işlemlerin aynısını sunar.

**2**:

[Tailscale](/configuration/endpoint/tailscale/) uç noktaları artık Tailscale’in [Taildrop](https://tailscale.com/kb/1106/taildrop) dosya paylaşım özelliğini destekliyor. Alınan dosyalar yeni [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) seçeneğiyle yapılandırılan dizinde (varsayılan olarak `Taildrop`) saklanır. Dosyalar grafik arayüzlü istemciler, Dashboard veya yeni `sing-box api` komutu aracılığıyla gönderilebilir ve yönetilebilir.

#### 1.14.0-beta.14

* Düzeltmeler ve iyileştirmeler

#### 1.13.18

* naiveproxy, v150.0.7871.63-1 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.14.0-beta.10

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-beta.7

* Hysteria2’ye Chrome QUIC parmak izi taklidi eklendi **1**
* quic-go, v0.61.0 sürümüne güncellendi
* tailscale, v1.102.1 sürümüne güncellendi
* gvisor, 20260727.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

**1**:

Hysteria2 istemci bağlantıları artık varsayılan olarak Chrome’un QUIC el sıkışmasını taklit ediyor. Bu, el sıkışma parmak izinden trafiği tanımayı zorlaştırıyor. Chrome, Ed25519 desteği bildirmediğinden Ed25519 sertifikası kullanan sunucularda el sıkışma başarısız olur. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) seçeneğine bakın.

#### 1.14.0-beta.5

* AnyTLS isteklerinden istemci meta verileri artık varsayılan olarak çıkarılıyor **1**
* naiveproxy, v150.0.7871.63-1 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

**1**:

AnyTLS istemcisinin **açık kaynaklı sunucunun kullanmadığı** meta verileri gönderdiğini tespit ettik. Bazı sağlayıcıların bu verileri kullanıcıların profilini çıkarmak ve kullanıcılara ayrımcılık yapmak için kullandığı bildirildi. Artık bu alanı varsayılan olarak boş bırakıyor ve özelleştirmenize olanak tanıyoruz. [AnyTLS istemci meta verileri](/manual/misc/anytls-client-metadata/) bölümüne bakın.

#### 1.13.16

* AnyTLS isteklerinden istemci meta verileri artık varsayılan olarak çıkarılıyor **1**
* Düzeltmeler ve iyileştirmeler

**1**:

AnyTLS istemcisinin **açık kaynaklı sunucunun kullanmadığı** meta verileri gönderdiğini tespit ettik. Bazı sağlayıcıların bu verileri kullanıcıların profilini çıkarmak ve kullanıcılara ayrımcılık yapmak için kullandığı bildirildi. Artık bu alanı varsayılan olarak boş bırakıyor ve özelleştirmenize olanak tanıyoruz. [AnyTLS istemci meta verileri](/manual/misc/anytls-client-metadata/) bölümüne bakın.

#### 1.14.0-beta.4

* Düzeltmeler ve iyileştirmeler

#### 1.13.15

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

sing-box artık yapılandırması için bir JSON Schema sunuyor. Böylece uyumlu düzenleyicilerde otomatik tamamlama ve doğrulama yapılabiliyor. Belgelerle birlikte yayımlanan şema yeni üst düzey `$schema` alanıyla seçilebilir. Yeni `sing-box schema` komutu ise mevcut ikili dosyayla ve derleme etiketleriyle eşleşen bir şema oluşturur.

Ayrıca macOS, Android, Windows ve Linux’taki grafik arayüzlü istemcilerde JSON düzenleyicisini iyileştirdik ve şema tabanlı otomatik tamamlama desteği ekledik.

#### 1.14.0-beta.1

* Kural setlerinin nasıl eşleştirileceğinin belirsiz olduğu durumlar düzeltildi **1**
* DNS yanıtlarını paralel değerlendirme desteği eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

Kural seti eşleştirmesini hep birleştirilmiş eşleştirme olarak tanımladık. Buna göre kural setindeki kuralların alanları, sete başvuran kuralla birleştirilmiş sayılır. Ancak bu açıklama yalnızca kural setinde `invert` içermeyen tek bir `default` kuralı bulunduğunda sezgiseldir. Birleştirilmiş eşleştirme artık yalnızca bu durumla sınırlı. Başvurulan diğer tüm kural setleri birer `other field` olarak değerlendirilir ve kurallarından herhangi biri tek başına eşleştiğinde eşleşir. Düzeltilen durumlarda önceki davranış fiilen tanımsız, beklentilere aykırı ve anlaşılması güçtü. Bu nedenle değişikliğin geriye dönük uyumluluğu bozduğunu düşünmüyoruz. Tek istisna, hazırlayan kişinin bile nasıl çalıştığını bilmediği yapılandırmalar.

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) eylemi artık her yanıta bir `tag` atayabilir. Böylece değerlendirilen birden çok yanıt bir arada tutulabilir ve etiketli [`match_response`](/configuration/dns/rule/#match_response) kurallarıyla aralarından seçim yapılabilir. Yeni [`race`](/configuration/dns/rule_action/#race) alanı, yanıta bağlı kuralların paralel olarak yarışmasına olanak tanır. İlk eşleşen kural uygulanır ve kalan sorgular iptal edilir. Yeni `speculative` seçeneği, yarışan kuralların sonucu henüz beklenirken `evaluate` ve `route` sorgularını başlatabilir. Bu, bazı sorguların kullanılmaması pahasına gecikmeyi azaltır.

#### 1.14.0-alpha.50

* OpenVPN uyumluluğu iyileştirildi **1**
* OpenConnect uyumluluğu iyileştirildi **2**
* Fortinet ana makine denetimi desteği eklendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

OpenVPN istemcisi ve sunucusu artık sabit anahtar modu, ek eski şifreleme ve özet algoritmaları ve OpenVPN uyumlu sertifika amacı, anahtar kullanımı, genişletilmiş anahtar kullanımı ve sertifika profili denetimleri sayesinde daha fazla mevcut kurulumla birlikte çalışabiliyor. Ayrıca tünel adresleme, MSS hesaplama, yeniden oynatma pencereleri, zamanlayıcılar ve TLS parametrelerini yeniden belirleme için daha fazla OpenVPN seçeneğini destekliyor. Yeni [OpenVPN DNS sunucusu](/configuration/dns/server/openvpn/), OpenVPN sunucularının gönderdiği hem yeni hem de eski DNS seçeneklerini kullanabilir. sing-box sunucusu da her iki biçimi gönderebilir.

**2**:

OpenConnect istemcisi artık mevcut kimlik doğrulama oturumlarını, OIDC Bearer kimlik doğrulamasını, ek platform ve AnyConnect mobil kimlik alanlarını ve AnyConnect sıkıştırmasını destekliyor. MTU, DPD ve yeniden bağlanma zamanlaması, TCP bağlantısını etkin tutma, TLS güveni ve sertifika sabitleme ayarlarını da destekliyor. Yeni [OpenConnect DNS sunucusu](/configuration/dns/server/openconnect/), sunucunun gönderdiği bölünmüş DNS çözümleyicilerini ve etkinleştirildiğinde genel çözümleyicileri kullanabilir.

**3**:

[OpenConnect İstemcisi](/configuration/endpoint/openconnect/) uç noktası artık yeni [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) seçeneğiyle Fortinet ana makine denetimi sonuçlarını gönderebilir.

#### 1.14.0-alpha.48

* AnyConnect için tek oturum açma (SSO) desteği eklendi **1**
* [Masaüstü istemci uygulamasına](/clients/desktop/) Linux desteği eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

[OpenConnect İstemcisi](/configuration/endpoint/openconnect/) uç noktası artık Cisco AnyConnect sunucularında tek oturum açmayı (SSO) destekliyor. Bu özellik sing-box’ın grafik arayüzlü istemcilerinde kullanılabilir.

**2**:

[sing-box for Desktop](/clients/desktop/) istemcisi artık Linux (x64 / arm64 / armv7l) için [GitHub Releases](https://github.com/SagerNet/sing-box/releases) üzerinden indirilebilir.

#### 1.14.0-alpha.47

* OpenVPN istemci ve sunucu desteği eklendi **1**
* OpenConnect istemci desteği eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni [OpenVPN İstemcisi](/configuration/endpoint/openvpn-client/) ve [OpenVPN Sunucusu](/configuration/endpoint/openvpn-server/) uç noktaları standart OpenVPN istemci ve sunucularıyla uyumludur. sing-box’ın grafik arayüzlü istemcileri ve [Dashboard](https://github.com/SagerNet/sing-box-dashboard) üzerinden etkileşimli istemci kimlik doğrulaması yapılabilir.

**2**:

Yeni [OpenConnect İstemcisi](/configuration/endpoint/openconnect/) uç noktası Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ve Juniper Network Connect VPN sunucularını destekler. sing-box’ın grafik arayüzlü istemcileri ve [Dashboard](https://github.com/SagerNet/sing-box-dashboard) üzerinden etkileşimli kimlik doğrulaması yapılabilir.

#### 1.14.0-alpha.46

* Kural setlerine birden çok etiket desteği eklendi **1**
* Yeni UDP NAT seçenekleri eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

Kural setinin [`tag`](/configuration/rule-set/#tag) alanı artık diğer seçenekleri ortak olan birden çok kural setini tek seferde tanımlamak için bir etiket listesi kabul ediyor. `path` veya `url` içindeki `{tag}` yer tutucusu her etiket için ilgili etiketle değiştirilir.

**2**:

Yeni [UDP NAT](/configuration/shared/udp-nat/) alanları [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ve [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max), gelen TUN ve TProxy bağlantılarıyla WireGuard uç noktasında NAT eşleme ve filtreleme davranışlarını ve UDP NAT oturum sayısının üst sınırını yapılandırır.

#### 1.14.0-alpha.45

* Windows istemci uygulaması iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Windows istemcisine](/clients/desktop/) güncelleyici ve sing-box profil ve JSON dosyalarını Windows’un yerleşik paylaşım özelliğiyle paylaşma desteği eklendi. Tailscale SSH terminali düzeltildi. [Tailscale SSH sunucusu](/configuration/endpoint/tailscale/#ssh_server) artık grafik arayüzlü istemcide herhangi bir yerel kullanıcı için oturum açabilir. Komut satırı istemcisinde ise yalnızca sing-box’ı çalıştıran kullanıcı için oturum açılabilir. Ayrıca ağla ilgisi olmayan yetkileri kullanan yapılandırmalar artık varsayılan olarak reddediliyor. Bu yapılandırmalara izin vermek için güvenli olmayan mod kullanılabilir.

#### 1.14.0-alpha.44

* [Yeni Windows istemci uygulamamız](/clients/desktop/) kullanıma sunuldu **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni [Windows istemcisi](/clients/desktop/), diğer standart grafik arayüzlü sing-box istemcileriyle aynı deneyimi sunar. Windows 10 ve üzeri (x64 / x86 / arm64) için [GitHub Releases](https://github.com/SagerNet/sing-box/releases) üzerinden yükleyici olarak dağıtılır (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Ağ ad alanı desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni [`network_namespaces`](/configuration/network-namespace/) seçeneği, gelen ve giden bağlantılar için Linux ağ ad alanları tanımlar. Bu ad alanlarına TUN’un yeni [`netns`](/configuration/inbound/tun/#netns) alanı ile [Listen](/configuration/shared/listen/#netns) ve [Dial](/configuration/shared/dial/#netns) ayarlarındaki mevcut `netns` alanları üzerinden etiketle başvurulur.

[`unshare`](/configuration/network-namespace/unshare/) türü başlangıçta root yetkileri gerekmeden ad alanını oluşturur. Böylece root yetkisi olmadan çalışan sing-box, `nsenter` ile girilebilen bir ad alanında tun arayüzü sağlayabilir (`auto_route` ve `auto_redirect` dâhil).

#### 1.14.0-alpha.42

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.41

* Windows için köprü desteği eklendi **1**
* Köprüye `preferred_by` desteği eklendi **2**
* Hysteria2 Realm bağlantılarını IP sürümüne göre sınırlama desteği eklendi **3**
* Hysteria2 Realm için bağlantı noktası eşleme desteği eklendi **4**
* Düzeltmeler ve iyileştirmeler

**1**:

[`bridge`](/configuration/outbound/bridge/) giden bağlantısı artık Windows’ta destekleniyor. WinDivert aracılığıyla çalışır ve yönetici yetkileri gerektirir.

**2**:

[`bridge`](/configuration/outbound/bridge/) giden bağlantısı artık [`preferred_by`](/configuration/route/rule/#preferred_by) yönlendirme kuralı öğesiyle çalışıyor. `route` kuralında ön koşul olarak `preferred_by` kullanılması önerilir. Bu öğe yalnızca [ön eşleme](/configuration/shared/pre-match/) aşamasında eşleşir ve yönlendirilemeyen yerel adresleri dışarıda bırakır.

**3**:

Gelen ve giden bağlantılardaki yeni [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) alanı, Realm bağlantılarını (STUN, NAT delme ve bunun sonucunda oluşan QUIC yolu) tek bir IP sürümüyle sınırlar.

**4**:

Gelen ve giden bağlantılardaki yeni [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) alanı, UPnP veya NAT-PMP aracılığıyla yerel ağ geçidinde bir UDP bağlantı noktası eşlemesini etkin tutar. Böylece bu özelliği destekleyen ağ geçitlerinin arkasında NAT delme işlemi daha güvenilir hâle gelir.

#### 1.14.0-alpha.40

* Köprü türünde giden bağlantı eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni `bridge` giden bağlantısı, `direct` türünün L3 karşılığıdır. TUN’dan veya diğer L3 uç noktalarından gelen L3 trafiğini (TCP, UDP ve ICMP) L3’ten L4’e dönüştürmeden doğrudan bir ağ arayüzünden dışarı iletir. Yükseltilmiş yetkiler gerektirir. Linux, macOS, root erişimli Android ve jailbreak uygulanmış iOS’te desteklenir.

[Köprü](/configuration/outbound/bridge/) bölümüne bakın.

#### 1.14.0-alpha.39

* L3 iletme desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

sing-box 1.13.0 sürümünde sunulan ICMP vekil sunucu desteğini genişlettik. Gelen L3 bağlantılarından (TUN, WireGuard ve Tailscale) alınan TCP ve UDP trafiği artık L3’ten L4’e dönüştürülmeden doğrudan L3 düzeyinde WireGuard ve Tailscale uç noktalarına iletilebilir.

[Ön Eşleme](/configuration/shared/pre-match/) bölümüne bakın.

#### 1.14.0-alpha.38

* Snell protokolü desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Surge, kaynak kodunu kapalı tutarak ve yaygınlaşmasını önleyerek [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) protokolünün gizli kalabileceğini düşünüyor. Ancak 2026’da bu artık mümkün değil. Snell, TCP davranışını eksiksiz koruyan çoklama desteği ve trafik özelliklerinin çeşitliliği gibi diğer rastgele trafik protokollerinde bulunmayan avantajlara hâlâ sahip. Bu nedenle tekerleği yeniden icat etmek yerine [Snell’i Go ile uyguladık](https://github.com/SagerNet/sing-snell). v5 QUIC vekil sunucusu dışında tüm özellikleri destekliyoruz. Davranışını resmî uygulamayla olabildiğince tutarlı tuttuk ve en az onun kadar yüksek performans elde ettik.

[Gelen Snell Bağlantısı](/configuration/inbound/snell/) ve [Giden Snell Bağlantısı](/configuration/outbound/snell/) bölümlerine bakın.

#### 1.13.14

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.33

* iOS için jailbreak sürümü eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

iOS için [sing-box for Apple](/clients/apple/) istemcisinin yeni jailbreak derlemesi kullanıma sunuldu. Rootless jailbreak uygulanmış iOS 15.0 ve üzeri için [GitHub Releases](https://github.com/SagerNet/sing-box/releases) üzerinden `.deb` paketi olarak dağıtılır (`SFI-iphoneos-arm64.deb`). App Store ve TestFlight derlemelerinden farklı olarak aygıtta bir [Tailscale SSH sunucusu](/configuration/endpoint/tailscale/#ssh_server) çalıştırabilir. Ayrıca yönlendirme ve DNS kurallarında [süreç eşleştirmeyi](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` vb.) destekler.

#### 1.14.0-alpha.32

* API hizmetine Dashboard desteği eklendi **1**
* USB/IP hizmeti eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

[sing-box API hizmeti](/configuration/service/api/) artık yeni [`dashboard`](/configuration/service/api/#dashboard) seçeneğiyle [sing-box-dashboard](/configuration/service/api/#dashboard) uygulamasını indirip güncelleyebilir ve doğrudan kendi dinleyicisi üzerinden sunabilir.

**2**:

Yeni [USB/IP Sunucusu](/configuration/service/usbip-server/) ve [USB/IP İstemcisi](/configuration/service/usbip-client/) hizmetleri, USB aygıtlarını [USB/IP](https://usbip.sourceforge.net/) protokolü üzerinden dışa ve içe aktarır. Bu hizmetler, standart USB/IP ile uyumlu olup sistem çalışırken aygıt takıp çıkarmayı destekleyen [sing-usbip](https://github.com/SagerNet/sing-usbip) üzerine kuruludur. Yapılandırmada seçilen yerel aygıtları dışa aktarma işlemi (`provider: default`) Linux, Windows ve macOS’te komut satırından yapılır ve yükseltilmiş yetkiler gerektirir (macOS’te ayrıca CGO ile derleme yapılması ve Sistem Bütünlüğü Koruması’nın devre dışı bırakılması gerekir). `provider: dynamic` kullanıldığında aygıtlar çalışma zamanında macOS ve Android’deki grafik arayüzlü istemciler veya [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) tarafından API hizmeti üzerinden sağlanır.

#### 1.14.0-alpha.31

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.30

* sing-box API hizmeti kullanıma sunuldu **1**
* Apple ve Android’de uzaktan denetim kullanıma sunuldu **2**
* sing-box Dashboard kullanıma sunuldu **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni [sing-box API hizmeti](/configuration/service/api/), çalışan sing-box örneğini izlemeye ve denetlemeye yarayan bir gRPC sunucusudur. Grafik arayüzlü istemcilerin yerel olarak kullandığı arayüzü sunar. Hizmet durumuna, günlüklere, giden bağlantı gruplarına (seçim ve URL testleri), Clash moduna, bağlantı takibine ve ağ kalitesi testleri, STUN testleri ve Tailscale işlemleri gibi araçlara erişim sağlar.

**2**:

Apple platformları ve Android için grafik arayüzlü istemciler artık API hizmetini çalıştıran uzak sing-box örneklerini denetleyebilir. Uzak sunucular (URL ve gizli anahtar) ayarlardan yönetilir. Ardından pano, günlükler, bağlantılar, gruplar ve araçlar sayfalarında yerel hizmetle uzak örnekler arasında geçiş yapılabilir.

**3**:

API hizmetinin yeni web istemcisi [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard), grafik arayüzlü istemcilerle neredeyse aynı deneyimi sunar. Herkese açık örneğe <http://sing-box-dashboard.sagernet.org> adresinden veya dash.sing-box.app kısayolundan ulaşabilirsiniz.

#### 1.14.0-alpha.29

* Düzeltmeler ve iyileştirmeler

#### 1.13.13

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.27

* Tailscale SSH sunucusu eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) uç noktalarına, tailnet üzerinde 22 numaralı bağlantı noktasında bir Tailscale SSH sunucusu çalıştıran [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) alanı eklendi. Erişim, Tailscale yönetim konsolunda her bağlantıyı bir yerel kullanıcıyla eşleyen SSH erişim denetim listesiyle (ACL) yönetilir (davranış platforma göre değişir, iOS ve tvOS henüz desteklenmez). Değer `true` (`{ "enabled": true }` ile eşdeğer) veya ayrıca [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) ve [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) alanlarını ayarlayan bir nesne olabilir.

#### 1.14.0-alpha.26

* Hysteria2’ye gecko gizleme desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Gelen Hysteria2 bağlantılarında](/configuration/inbound/hysteria2/#obfstype) ve [giden bağlantılarda](/configuration/outbound/hysteria2/#obfstype) QUIC trafiğini gizlemek için mevcut `salamander` türünün yanı sıra yeni `gecko` türü eklendi. Gecko, yapılandırılabilir [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (varsayılan 512) ve [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (varsayılan 1200) alanlarını destekler.

#### 1.14.0-alpha.25

* Tailscale uç noktasının bağlantı kurma alanlarını kullanımdan kaldırma kararı geri alındı ve `control_http_client` kaldırıldı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`1.14.0-alpha.13` sürümünde [Tailscale](/configuration/endpoint/tailscale/) uç noktalarına eklenen `control_http_client` alanı kaldırıldı ve [Dial Alanlarını](/configuration/endpoint/tailscale/#dial-alanları-dial-fields) kullanımdan kaldırma kararı geri alındı.

#### 1.13.12

* naiveproxy, v148.0.7778.96-1 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.22

* Hysteria Realm hizmeti ve Hysteria2 için NAT geçişi desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni [Hysteria Realm hizmeti](/configuration/service/hysteria-realm/), Hysteria2 NAT geçişi için bir buluşma noktası sağlar. NAT arkasındaki Hysteria2 sunucuları yeni [`realm`](/configuration/inbound/hysteria2/#realm) gelen bağlantı alanıyla Realm hizmetine kaydolur. İstemciler de yeni [`realm`](/configuration/outbound/hysteria2/#realm) giden bağlantı alanıyla bu hizmet üzerinden sunuculara bağlanır.

#### 1.14.0-alpha.21

* TUN DNS modu özelleştirilebilir hâle getirildi ve arayüzün DNS sorguları varsayılan olarak yakalanmaya başladı **1**
* mDNS sunucusu eklendi **2**
* `preferred_by` DNS kuralı öğesi eklendi **3**
* Yerel DNS sunucusuna komşu bilgilerini kullanarak ana makine adlarını çözümleme desteği eklendi **4**
* NaiveProxy, 148.0.7778.96-1 sürümüne güncellendi
* Yeni TLS taklidi yöntemleri ve yönlendirme kuralı eylemi desteği eklendi **5**
* Düzeltmeler ve iyileştirmeler

**1**:

Gelen TUN bağlantısına [`dns_mode`](/configuration/inbound/tun/#dns_mode) ve [`dns_address`](/configuration/inbound/tun/#dns_address) eklendi. Varsayılan `hijack` modu artık platformun yerleşik arayüz DNS ayarlarını yapılandırıyor (Linux’ta `systemd-resolved`, Windows ve Apple’da arayüz başına DNS). Ayrıca platform düzeyinde DNS sorgularını yakalamak için Linux’ta bir `iproute2` kuralı, `auto_redirect` etkinse nftables DNAT, Windows’ta ise `strict_route` etkinse WFP filtreleri kuruyor.

**2**:

Yeni [mDNS sunucusu](/configuration/dns/server/mdns/), yerel ağda çok noktaya yayın yoluyla sorgu gönderir. Varsayılan [yerel DNS sunucusu](/configuration/dns/server/local/) artık `*.local.` alanını ve IPv4/IPv6 bağlantı yerel adreslerinin ters arama bölgelerini de çözümler.

**3**:

Yeni [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS kuralı öğesi, listelenen DNS sunucularının tercih ettiği alan adlarını eşleştirir. `hosts`, `local`, `mdns`, `tailscale` ve `resolved` türündeki sunucular desteklenir. [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) ve [Resolved](/configuration/dns/server/resolved/) örnek sayfaları önceki `evaluate` + `ip_accept_any` + `respond` kalıbı yerine bu kural öğesini kullanacak şekilde güncellendi.

**4**:

Yerel DNS sunucusuna [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) eklendi. Listelenen son eklerin (her biri `.` ile başlar) altındaki tek etiketli ana makine adlarına ilişkin A/AAAA sorgularını üst DNS sunucusu yerine [komşu çözümleyicisi](/configuration/shared/neighbor/) yanıtlar (örneğin `[".", ".lan"]`).

**5**:

`wrong-ack`, `wrong-md5` ve `wrong-timestamp` [taklit yöntemleri](/configuration/shared/tls/#spoof_method) eklendi. Giden bağlantıda TLS ayarı gerektirmeden kural başına TLS taklidi yapılabilmesi için yönlendirme kuralı eylemlerine [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) ve [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) eklendi.

#### 1.14.0-alpha.20

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.19

* Yorumlar artık biçimlendirme sırasında korunuyor
* Giden SSH bağlantılarında şifreleme, MAC ve anahtar değişimi algoritmaları artık seçilebiliyor **1**
* DNS sorguları için zaman aşımı seçenekleri eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

[SSH](/configuration/outbound/ssh/#cipher) bölümüne bakın.

**2**:

[`dns.timeout`](/configuration/dns/#timeout) eklendi. Bu değer [DNS kuralı eylemi](/configuration/dns/rule_action/#timeout) ve [`resolve` yönlendirme kuralı eylemi](/configuration/route/rule_action/#timeout) aracılığıyla her sorgu için ayrı ayrı değiştirilebilir. Ayrıca [`domain_resolver`](/configuration/shared/dial/#domain_resolver) için bir `timeout` alanı eklendi.

#### 1.14.0-alpha.18

* Windows TLS motoru eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Giden TLS bağlantılarındaki [`engine`](/configuration/shared/tls/#engine) alanının yeni `windows` değeri, TLS el sıkışmasını SSPI aracılığıyla Schannel üzerinden gerçekleştirir. Yalnızca Windows 17763 ve sonraki derlemelerde (Windows 10 sürüm 1809, Windows Server 2019 veya üzeri) kullanılabilir. TLS 1.3 yalnızca Windows 11, Windows Server 2022 ve sonraki sürümlerde kullanılabilir.

#### 1.13.11

* 1.13.9 sürümünde ortaya çıkan süreç arama hatası düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.16

* IP adresi sertifikaları için ACME profili desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[ACME Sertifika Sağlayıcısı](/configuration/shared/certificate-provider/acme/#profile) bölümüne bakın.

#### 1.13.10

* 1.13.9 sürümünde ortaya çıkan süreç arama hatası düzeltildi

#### 1.14.0-alpha.15

* Tailscale DNS’e arama alan adı desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Tailscale DNS Sunucusu](/configuration/dns/server/tailscale/#accept_search_domain) bölümüne bakın.

#### 1.13.9

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.13

* HTTP istemcileri birleştirildi **1**
* Apple HTTP ve TLS motorları eklendi **2**
* HTTP/2 ve QUIC parametreleri birleştirildi **3**
* TLS taklidi desteği eklendi **4**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni üst düzey [`http_clients`](/configuration/shared/http-client/) seçeneği, yeniden kullanılabilir HTTP istemcilerini tanımlar (motor, sürüm, bağlantı kurucu, TLS, HTTP/2 ve QUIC parametreleri). Dışarıya HTTP isteği gönderen bileşenler (uzak kural setleri, ACME ve Cloudflare Origin CA sertifika sağlayıcıları, DERP `verify_client_url` ve Tailscale `control_http_client`) artık her bileşende ayrı ayrı tanımlanan bağlantı kurma ve TLS alanları yerine doğrudan bir HTTP istemcisi nesnesi veya bir `http_clients` girdisinin etiketini kabul ediyor.

[`route.default_http_client`](/configuration/route/#default_http_client), uzak kural setleri için varsayılan HTTP istemcisini seçer. Boş bırakılırsa ilk `http_clients` girdisi kullanılır. `http_clients` tamamen boş olduğunda varsayılan giden bağlantıyı kullanan eski davranış kullanımdan kaldırıldı. Bu davranış eski `download_detour` uzak kural seti seçeneği ve Tailscale uç noktalarındaki eski bağlantı kurma alanlarıyla birlikte sing-box 1.16.0 sürümünde kaldırılacak.

**2**:

Apple platformlarında yeni `apple` motoru birbirinden bağımsız iki yerde kullanılabilir.

* [HTTP istemcisinin `engine` alanı](/configuration/shared/http-client/#engine) HTTP isteklerini `NSURLSession` üzerinden gönderir.
* Giden TLS bağlantılarındaki [`engine`](/configuration/shared/tls/#engine) alanı, doğrudan TCP kullanan TLS istemci bağlantılarında el sıkışmayı `Network.framework` üzerinden gerçekleştirir.

Her iki motorun da platform kısıtlamaları ilgili alanların belgelerinde açıklanmıştır.

**3**:

[HTTP/2](/configuration/shared/http2/) ve [QUIC](/configuration/shared/quic/) parametreleri (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) artık QUIC tabanlı giden bağlantılar ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ve HTTP/2 veya HTTP/3 kullanan HTTP istemcileri arasında paylaşılıyor.

Bu değişiklikle Hysteria v1’in `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ve `disable_mtu_discovery` ayar alanları kullanımdan kaldırıldı. Bu alanlar sing-box 1.16.0 sürümünde kaldırılacak.

**4**:

Giden TLS bağlantılarına [`spoof`](/configuration/shared/tls/#spoof) ve [`spoof_method`](/configuration/shared/tls/#spoof_method) alanları eklendi. Etkinleştirildiğinde SNI filtreleyen ara ağ aygıtlarını yanıltmak için gerçek el sıkışmasından önce izin listesindeki bir SNI değerini taşıyan sahte bir ClientHello gönderilir. Linux ve macOS’te `CAP_NET_RAW` + `CAP_NET_ADMIN` veya root yetkileri, Windows’ta ise yönetici yetkileri gerekir (ARM64 desteklenmez). IP adresi biçimindeki sunucu adları reddedilir.

#### 1.14.0-alpha.12

* Adres türü yapılandırılmadığında fake-ip DNS sunucusunun SUCCESS döndürmemesi düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.13.8

* naiveproxy, v147.0.7727.49-1 sürümüne güncellendi
* Adres türü yapılandırılmadığında fake-ip DNS sunucusunun SUCCESS döndürmemesi düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.11

* İyimser DNS önbelleği eklendi **1**
* NaiveProxy, 147.0.7727.49 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

**1**:

İyimser DNS önbelleği, süresi dolmuş bir yanıtı arka planda yenilerken hemen döndürür. Böylece yinelenen sorgularda en uzun bekleme süreleri kısalır. DNS seçeneklerindeki [`optimistic`](/configuration/dns/#optimistic) ile etkinleştirilir ve yeni [`store_dns`](/configuration/experimental/cache-file/#store_dns) önbellek dosyası seçeneğiyle yeniden başlatmalar arasında korunabilir. DNS kuralı eylemlerinde ve `resolve` yönlendirme kuralı eyleminde sorgu başına ayarlanabilen bir [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) alanı da vardır.

Bu değişiklikle `independent_cache` DNS seçeneği ve yerini `store_dns` seçeneğine bırakan `store_rdrc` önbellek dosyası seçeneği kullanımdan kaldırıldı. İkisi de sing-box 1.16.0 sürümünde kaldırılacak. [Geçiş](/migration/#bağımsız-dns-önbelleğini-geçirme-migrate-independent-dns-cache) bölümüne bakın.

#### 1.14.0-alpha.10

* `evaluate` DNS kuralı eylemi ve Yanıt Eşleştirme Alanları eklendi **1**
* `ip_version` ve `query_type` artık dâhilî DNS sorgularında da geçerli **2**
* Yönlendirme, DNS ve başlıksız kurallara `package_name_regex` öğesi eklendi **3**
* Gelen cloudflared bağlantısı eklendi **4**
* Düzeltmeler ve iyileştirmeler

**1**:

Yanıt Eşleştirme Alanları ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ve [`response_extra`](/configuration/dns/rule/#response_extra)) değerlendirilen DNS yanıtını eşleştirir. Yeni [`match_response`](/configuration/dns/rule/#match_response) alanıyla etkinleştirilen bu alanları daha önce çalışan bir [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS kuralı eylemi doldurur. Değerlendirilen yanıt bir [`respond`](/configuration/dns/rule_action/#respond) eylemiyle doğrudan da döndürülebilir.

Bu değişiklikle DNS kurallarındaki Eski Adres Filtresi Alanları (`match_response` olmadan `ip_cidr` ve `ip_is_private`), eski `strategy` DNS kuralı eylem seçeneği ve eski `rule_set_ip_cidr_accept_empty` DNS kuralı öğesi kullanımdan kaldırıldı. Üçü de sing-box 1.16.0 sürümünde kaldırılacak. [Geçiş](/migration/#adres-filtresi-alanlarını-yanıt-eşleştirmeye-geçirme-migrate-address-filter-fields-to-response-matching) bölümüne bakın.

**2**:

DNS kurallarındaki `ip_version` ve `query_type` ile başvurulan kural setlerindeki `query_type` artık DNS kurallarının her değerlendirilmesinde geçerli. Buna belirli bir DNS sunucusunu hedeflemeyen dâhilî alan adı çözümlemelerinden kaynaklanan eşleşmeler de dâhildir (örneğin `server` ayarlanmamış bir `resolve` yönlendirme kuralı eylemi). Bu alanların **1** numaralı maddede kullanımdan kaldırılan eski DNS alanlarından herhangi biriyle aynı DNS yapılandırmasında kullanılması artık desteklenmiyor ve başlangıçta reddediliyor. [Geçiş](/migration/#dns-kurallarında-ip_version-ve-query_type-davranış-değişiklikleri-ip_version-and-query_type-behavior-changes-in-dns-rules) bölümüne bakın.

**3**:

[Yönlendirme Kuralı](/configuration/route/rule/#package_name_regex), [DNS Kuralı](/configuration/dns/rule/#package_name_regex) ve [Başlıksız Kural](/configuration/rule-set/headless-rule/#package_name_regex) bölümlerine bakın.

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) bölümüne bakın.

#### 1.13.7

* Düzeltmeler ve iyileştirmeler

#### 1.13.6

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.8

* Hysteria2’ye BBR profili ve rastgele atlama aralıkları eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Gelen Hysteria2 Bağlantısı](/configuration/inbound/hysteria2/#bbr_profile) ve [Giden Hysteria2 Bağlantısı](/configuration/outbound/hysteria2/#bbr_profile) bölümlerine bakın.

#### 1.13.5

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.7

* Düzeltmeler ve iyileştirmeler

#### 1.13.4

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.4

* ACME desteği sertifika sağlayıcı sistemine taşındı **1**
* Cloudflare Origin CA sertifika sağlayıcısı eklendi **2**
* Tailscale sertifika sağlayıcısı eklendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

[Sertifika Sağlayıcısı](/configuration/shared/certificate-provider/) ve [Geçiş](/migration/#satır-içi-acmeyi-sertifika-sağlayıcıya-geçirme-migrate-inline-acme-to-certificate-provider) bölümlerine bakın.

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) bölümüne bakın.

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) bölümüne bakın.

#### 1.13.3

* Sürüm dosyalarına OpenWrt ve Alpine APK paketleri eklendi **1**
* macOS 10.13 High Sierra desteği geri getirildi **2**
* OCM hizmetinde Responses API için WebSocket desteği eklendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Alpine APK dosyalarını `openwrt` ön ekini kullanan OpenWrt APK dosyalarından ayırt etmek için dosya adında `linux` kullanılır.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Eski macOS sürümlerine yönelik ikili dosyalar (`-legacy-macos-10.13` son ekli) artık macOS 10.13 High Sierra’yı destekliyor. Bu dosyalar [SagerNet/go](https://github.com/SagerNet/go) yamaları uygulanmış Go 1.25 ile derlenir.

**3**:

[OCM](/configuration/service/ocm) bölümüne bakın.

#### 1.12.24

* Düzeltmeler ve iyileştirmeler

#### 1.14.0-alpha.2

* Sürüm dosyalarına OpenWrt ve Alpine APK paketleri eklendi **1**
* macOS 10.13 High Sierra desteği geri getirildi **2**
* OCM hizmetinde Responses API için WebSocket desteği eklendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Alpine APK dosyalarını `openwrt` ön ekini kullanan OpenWrt APK dosyalarından ayırt etmek için dosya adında `linux` kullanılır.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Eski macOS sürümlerine yönelik ikili dosyalar (`-legacy-macos-10.13` son ekli) artık macOS 10.13 High Sierra’yı destekliyor. Bu dosyalar [SagerNet/go](https://github.com/SagerNet/go) yamaları uygulanmış Go 1.25 ile derlenir.

**3**:

[OCM](/configuration/service/ocm) bölümüne bakın.

#### 1.14.0-alpha.1

* `source_mac_address` ve `source_hostname` kural öğeleri eklendi **1**
* TUN’a `include_mac_address` ve `exclude_mac_address` seçenekleri eklendi **2**
* NaiveProxy, 145.0.7632.159 sürümüne güncellendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Komşu çözümlemesi aracılığıyla yerel ağdaki aygıtları MAC adresine ve ana makine adına göre eşleştiren yeni kural öğeleri eklendi. Linux ve macOS’in yanı sıra Android ve macOS için geliştirilen grafik arayüzlü istemcilerde de desteklenir.

[Yönlendirme Kuralı](/configuration/route/rule/#source_mac_address), [DNS Kuralı](/configuration/dns/rule/#source_mac_address) ve [Komşu Çözümlemesi](/configuration/shared/neighbor/) bölümlerine bakın.

**2**:

TUN yönlendirmesini MAC adresine göre belirli aygıtlarla sınırlar veya belirli aygıtları yönlendirme dışında tutar. Yalnızca `auto_route` ve `auto_redirect` etkinleştirilmiş Linux sistemlerinde desteklenir.

[TUN](/configuration/inbound/tun/#include_mac_address) bölümüne bakın.

**3**:

Bu, Project S’in sürdürdüğü Chromium kod tabanının bir güncellemesidir. NaiveProxy’nin resmî güncellemesi değildir.

#### 1.13.2

* Düzeltmeler ve iyileştirmeler

#### 1.13.1

* Düzeltmeler ve iyileştirmeler

#### 1.12.14

* Düzeltmeler önceki sürüme aktarıldı

#### 1.13.0

1.12 sürümünden bu yana yapılan önemli değişiklikler

* Giden NaiveProxy bağlantısı eklendi **1**
* `auto_redirect` için ön eşleme desteği eklendi **2**
* `auto_redirect` iyileştirildi **3**
* Chrome Root Store sertifika seçeneği eklendi **4**
* ACME DNS-01 doğrulama sağlayıcılarına yeni seçenekler eklendi **5**
* Linux ve Windows’a Wi‑Fi durumu desteği eklendi **6**
* TLS seçeneklerine eğri tercihleri, SHA256 ile açık anahtar sabitleme, mTLS ve ECH için `query_server_name` eklendi **7**
* kTLS desteği eklendi **8**
* ICMP yankı (ping) trafiğini vekil sunucu üzerinden iletme desteği eklendi **9**
* `interface_address`, `network_interface_address` ve `default_interface_address` kural öğeleri eklendi **10**
* `preferred_by` yönlendirme kuralı öğesi eklendi **11**
* `local` DNS sunucusu iyileştirildi **12**
* Dinleme ve bağlantı kurma alanlarına `disable_tcp_keep_alive`, `tcp_keep_alive` ve `tcp_keep_alive_interval` seçenekleri eklendi **13**
* Bağlantı kurma alanlarına `bind_address_no_port` seçeneği eklendi **14**
* Tailscale uç noktasına sistem arayüzü, aktarma sunucusu ve etiket duyurma seçenekleri eklendi **15**
* Claude Code Multiplexer hizmeti eklendi **16**
* OpenAI Codex Multiplexer hizmeti eklendi **17**
* Apple ve Android istemcilerinin grafik arayüzü yeniden düzenlendi
* Apple ve Android’de [QRS](https://github.com/qifi-dev/qrs) aracılığıyla yapılandırma paylaşma desteği eklendi
* Android’de Xposed aracılığıyla VPN algılamasını önleme desteği eklendi
* go1.23 desteği kaldırıldı **18**
* Android 5.0 desteği kaldırıldı **19**
* uTLS, v1.8.2 sürümüne güncellendi **20**
* quic-go, v0.59.0 sürümüne güncellendi
* gVisor, v20250811 sürümüne güncellendi
* Tailscale, v1.92.4 sürümüne güncellendi

**1**:

Giden NaiveProxy bağlantısı artık QUIC, ECH, TCP üzerinden UDP ve yapılandırılabilir QUIC tıkanıklık denetimini destekliyor.

Yalnızca Apple platformlarında, Android’de, Windows’ta ve bazı Linux mimarilerinde kullanılabilir. Her Windows sürümü `libcronet.dll` dosyasını içerir. Bu dosyanın `sing-box.exe` ile aynı dizinde veya `PATH` içinde listelenen bir dizinde olduğundan emin olun.

[Giden NaiveProxy bağlantısı](/configuration/outbound/naive/) bölümüne bakın.

**2**:

`auto_redirect` artık yönlendirme kurallarına göre bağlantıların sing-box’ı atlamasına olanak tanıyor.

Bu özelliği desteklemek için yeni bir `bypass` kural eylemi eklendi. Ön eşleme sırasında eşleşme olursa bağlantı sing-box’ı atlayıp doğrudan kurulur.

Bu özellik için `auto_redirect` etkinleştirilmiş bir Linux sistemi gerekir.

[Ön Eşleme](/configuration/shared/pre-match/) ve [Kural Eylemi](/configuration/route/rule_action/#bypass) bölümlerine bakın.

**3**:

`auto_redirect`, uyumluluk sorunlarını gidermek için artık varsayılan olarak MPTCP bağlantılarını reddediyor. Yeni `exclude_mptcp` seçeneğiyle bu bağlantıların sing-box’ı atlamasını sağlayabilirsiniz.

Sistemin varsayılan kurallarından (32766: main, 32767: default) sonra denetlenen bir yedek iproute2 kuralı eklendi. Böylece sistem tablolarında rota bulunamadığında trafik sing-box tablosuna yönlendirilir. Kuralın dizini `auto_redirect_iproute2_fallback_rule_index` ile özelleştirilebilir (varsayılan 32768).

[TUN](/configuration/inbound/tun/#exclude_mptcp) bölümüne bakın.

**4**:

`mozilla` seçeneğinin yanına yeni bir sertifika deposu seçeneği olarak `chrome` eklendi. Her iki depo da Çin merkezli sertifika yetkililerinin sertifikalarını filtreleyerek kapsam dışında bırakır.

[Sertifika](/configuration/certificate/#store) bölümüne bakın.

**5**:

[DNS-01 Doğrulaması](/configuration/shared/dns01_challenge/) bölümüne bakın.

**6**:

sing-box artık Linux ve Windows’ta Wi‑Fi durumunu izleyerek `wifi_ssid` ve `wifi_bssid` tabanlı yönlendirme kurallarını uygulayabilir.

[Wi‑Fi Durumu](/configuration/shared/wifi-state/) bölümüne bakın.

**7**:

[TLS](/configuration/shared/tls/) bölümüne bakın.

**8**:

Gelen TLS bağlantılarına `kernel_tx` ve `kernel_rx` seçenekleri eklendi. Linux 5.1 ve üzerindeki sürümlerde TLS 1.3 kullanıldığında TLS işlemleri `splice(2)` aracılığıyla çekirdeğe aktarılabilir.

[TLS](/configuration/shared/tls/) bölümüne bakın.

**9**:

sing-box artık ICMP yankı (ping) isteklerini vekil sunucu üzerinden iletebilir. Yönlendirme kurallarına yeni `icmp` ağ türü eklendi. Gelen TUN, WireGuard ve Tailscale bağlantılarından giden Direct, WireGuard ve Tailscale bağlantılarına iletim desteklenir. `reject` eylemi de ICMP yankı isteklerini yanıtlayabilir.

**10**:

Yönlendirme kurallarında, DNS kurallarında ve kural setlerinde arayüz IP adreslerine göre eşleştirme yapan yeni kural öğeleri eklendi.

**11**:

Giden bağlantıların tercih ettiği rotaları eşleştirir. Tailscale için MagicDNS alan adları ve eşlerin izin verilen IP adresleri, WireGuard için ise eşlerin izin verilen IP adresleri eşleştirilir.

**12**:

`local` DNS sunucusu artık platformun yerleşik çözümleme yöntemini kullanıyor. Apple platformlarında `getaddrinfo`/libresolv, Linux’ta systemd-resolved D-Bus kullanılıyor. Bu davranışı devre dışı bırakmak için yeni `prefer_go` seçeneği eklendi.

[Yerel DNS](/configuration/dns/server/local/) bölümüne bakın.

**13**:

TCP bağlantısını etkin tutmak için ilk yoklamadan önceki varsayılan bekleme süresi 10 dakikadan 5 dakikaya indirildi.

[Dial Alanları](/configuration/shared/dial/#tcp_keep_alive) bölümüne bakın.

**14**:

Açıkça bir kaynak adresine bağlanıldığında Linux’un `IP_BIND_ADDRESS_NO_PORT` soket seçeneğini kullanma desteği eklendi.

Böylece aynı kaynak bağlantı noktası birden çok bağlantıda yeniden kullanılabilir. Bu da vekil sunucuda çok sayıda eşzamanlı bağlantı olduğunda ölçeklenebilirliği artırır.

[Dial Alanları](/configuration/shared/dial/#bind_address_no_port) bölümüne bakın.

**15**:

Tailscale uç noktası artık trafiği doğrudan işlemek için sistemde bir TUN arayüzü oluşturabilir. Gelen aktarma bağlantıları için `relay_server_port` ve `relay_server_static_endpoints`, ACL etiketlerini duyurmak için `advertise_tags` seçenekleri eklendi.

[Tailscale uç noktası](/configuration/endpoint/tailscale/) bölümüne bakın.

**16**:

CCM (Claude Code Multiplexer) hizmeti, özel belirteçlerle yerel Claude Code aboneliğinize uzaktan erişmenizi sağlar. Böylece uzak istemcilerde OAuth ile kimlik doğrulamaya gerek kalmaz.

[CCM](/configuration/service/ccm) bölümüne bakın.

**17**:

[OCM](/configuration/service/ocm) bölümüne bakın.

**18**:

Bakım zorlukları nedeniyle sing-box 1.13.0 sürümünü derlemek için en az Go 1.24 gerekir.

**19**:

Bakım zorlukları nedeniyle sing-box 1.13.0, Android 5.0 desteği sunan son sürüm olacak. Bu destek yalnızca eski sistemler için ayrı bir derlemede (`-legacy-android-5` son ekli) sunulacak.

Termux, Android 7.0 veya üzerini gerektirdiğinden bağımsız ikili dosyalar için gereken en düşük Android sürümü Android 6.0 olarak güncellendi.

**20**:

Bu güncelleme, Chrome 120 ve sonraki sürümlerin parmak izlerinde eksik olan dolgu uzantısını düzeltir.

Ayrıca belgelere uTLS’nin parmak iziyle tanınabilmesine ilişkin bir uyarı eklendi. Mimarisindeki temel kısıtlamalar nedeniyle sansürü aşmak için uTLS kullanılması önerilmez. TLS parmak iziyle tanınmaya karşı NaiveProxy kullanın.

#### 1.12.23

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-rc.5

* Giden NaiveProxy bağlantısına `mipsle`, `mips64le`, `riscv64` ve `loong64` desteği eklendi

#### 1.12.22

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-rc.3

* Düzeltmeler ve iyileştirmeler

#### 1.12.21

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-rc.2

* Düzeltmeler ve iyileştirmeler

#### 1.12.20

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-rc.1

* Düzeltmeler ve iyileştirmeler

#### 1.12.19

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-beta.8

* `auto_redirect` için yedek yönlendirme kuralı eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Sistemin varsayılan kurallarından (32766: main, 32767: default) sonra denetlenen bir yedek iproute2 kuralı eklendi. Böylece sistem tablolarında rota bulunamadığında trafik sing-box tablosuna yönlendirilir.

Kuralın dizini `auto_redirect_iproute2_fallback_rule_index` ile özelleştirilebilir (varsayılan 32768).

#### 1.12.18

* `auto_redirect` için yedek yönlendirme kuralı eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Sistemin varsayılan kurallarından (32766: main, 32767: default) sonra denetlenen bir yedek iproute2 kuralı eklendi. Böylece sistem tablolarında rota bulunamadığında trafik sing-box tablosuna yönlendirilir.

Kuralın dizini `auto_redirect_iproute2_fallback_rule_index` ile özelleştirilebilir (varsayılan 32768).

#### 1.13.0-beta.6

* uTLS, v1.8.2 sürümüne güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Bu güncelleme, Chrome 120 ve sonraki sürümlerin parmak izlerinde eksik olan dolgu uzantısını düzeltir.

Ayrıca belgelere uTLS’nin parmak iziyle tanınabilmesine ilişkin bir uyarı eklendi. Mimarisindeki temel kısıtlamalar nedeniyle sansürü aşmak için uTLS kullanılması önerilmez. TLS parmak iziyle tanınmaya karşı NaiveProxy kullanın.

#### 1.12.17

* uTLS, v1.8.2 sürümüne güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Bu güncelleme, Chrome 120 ve sonraki sürümlerin parmak izlerinde eksik olan dolgu uzantısını düzeltir.

Ayrıca belgelere uTLS’nin parmak iziyle tanınabilmesine ilişkin bir uyarı eklendi. Mimarisindeki temel kısıtlamalar nedeniyle sansürü aşmak için uTLS kullanılması önerilmez. TLS parmak iziyle tanınmaya karşı NaiveProxy kullanın.

#### 1.13.0-beta.5

* Düzeltmeler ve iyileştirmeler

#### 1.12.16

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-beta.4

* Apple ve Android’de [QRS](https://github.com/qifi-dev/qrs) aracılığıyla yapılandırma paylaşma desteği eklendi
* Android’de Xposed aracılığıyla VPN algılamasını önleme desteği eklendi
* quic-go, v0.59.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.13.0-beta.2

* Bağlantı kurma alanlarına `bind_address_no_port` seçeneği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Açıkça bir kaynak adresine bağlanıldığında Linux’un `IP_BIND_ADDRESS_NO_PORT` soket seçeneğini kullanma desteği eklendi.

Böylece aynı kaynak bağlantı noktası birden çok bağlantıda yeniden kullanılabilir. Bu da vekil sunucuda çok sayıda eşzamanlı bağlantı olduğunda ölçeklenebilirliği artırır.

[Dial Alanları](/configuration/shared/dial/#bind_address_no_port) bölümüne bakın.

#### 1.13.0-beta.1

* Tailscale uç noktasına sistem arayüzü desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Tailscale uç noktası artık trafiği doğrudan işlemek için sistemde bir TUN arayüzü oluşturabilir.

[Tailscale uç noktası](/configuration/endpoint/tailscale/#system_interface) bölümüne bakın.

#### 1.12.15

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.36

* quic-go için v0.57.1 sürümüne geri dönüldü
* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.35

* `auto_redirect` için ön eşleme desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`auto_redirect` artık yönlendirme kurallarına göre bağlantıların sing-box’ı atlamasına olanak tanıyor.

Bu özelliği desteklemek için yeni bir `bypass` kural eylemi eklendi. Ön eşleme sırasında eşleşme olursa bağlantı sing-box’ı atlayıp doğrudan kurulur.

Bu özellik için `auto_redirect` etkinleştirilmiş bir Linux sistemi gerekir.

[Ön Eşleme](/configuration/shared/pre-match/) ve [Kural Eylemi](/configuration/route/rule_action/#bypass) bölümlerine bakın.

#### 1.13.0-alpha.34

* Chrome Root Store sertifika seçeneği eklendi **1**
* ACME DNS-01 doğrulama sağlayıcılarına yeni seçenekler eklendi **2**
* Linux ve Windows’a Wi‑Fi durumu desteği eklendi **3**
* naiveproxy, 143.0.7499.109 sürümüne güncellendi
* quic-go, v0.58.0 sürümüne güncellendi
* tailscale, v1.92.4 sürümüne güncellendi
* go1.23 desteği kaldırıldı **4**
* Android 5.0 desteği kaldırıldı **5**

**1**:

`mozilla` seçeneğinin yanına yeni bir sertifika deposu seçeneği olarak `chrome` eklendi. Her iki depo da Çin merkezli sertifika yetkililerinin sertifikalarını filtreleyerek kapsam dışında bırakır.

[Sertifika](/configuration/certificate/#store) bölümüne bakın.

**2**:

[DNS-01 Doğrulaması](/configuration/shared/dns01_challenge/) bölümüne bakın.

**3**:

sing-box artık Linux ve Windows’ta Wi‑Fi durumunu izleyerek `wifi_ssid` ve `wifi_bssid` tabanlı yönlendirme kurallarını uygulayabilir.

[Wi‑Fi Durumu](/configuration/shared/wifi-state/) bölümüne bakın.

**4**:

Bakım zorlukları nedeniyle sing-box 1.13.0 sürümünü derlemek için en az Go 1.24 gerekir.

**5**:

Bakım zorlukları nedeniyle sing-box 1.13.0, Android 5.0 desteği sunan son sürüm olacak. Bu destek yalnızca eski sistemler için ayrı bir derlemede (`-legacy-android-5` son ekli) sunulacak.

Termux, Android 7.0 veya üzerini gerektirdiğinden bağımsız ikili dosyalar için gereken en düşük Android sürümü Android 6.0 olarak güncellendi.

#### 1.12.14

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.33

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.32

* Giden NaiveProxy bağlantısından `certificate_public_key_sha256` seçeneği kaldırıldı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Kendinden imzalı sertifikalar trafiğin davranışını önemli ölçüde değiştirir. Bu da NaiveProxy’nin trafik analizine karşı koyma amacını boşa çıkarır. Bakım maliyetlerini de göz önüne aldığımızda kendinden imzalı sertifikaların kullanımını kolaylaştırmak için tasarlanan `certificate_public_key_sha256` seçeneğini desteklemeye devam etmek için bir neden kalmıyor.

#### 1.13.0-alpha.31

* Giden NaiveProxy bağlantısına QUIC desteği eklendi **1**
* NaiveProxy’ye QUIC tıkanıklık denetimi seçeneği eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

Giden NaiveProxy bağlantısı artık QUIC’i destekliyor.

[Giden NaiveProxy bağlantısı](/configuration/outbound/naive/#quic) bölümüne bakın.

**2**:

Gelen ve giden NaiveProxy bağlantıları artık BBR ve BBRv2 dâhil olmak üzere yapılandırılabilir QUIC tıkanıklık denetimi algoritmalarını destekliyor.

[Gelen NaiveProxy bağlantısı](/configuration/inbound/naive/#quic_congestion_control) ve [Giden NaiveProxy bağlantısı](/configuration/outbound/naive/#quic_congestion_control) bölümlerine bakın.

#### 1.13.0-alpha.30

* Giden NaiveProxy bağlantısına ECH desteği eklendi **1**
* `tls.ech.query_server_name` seçeneği eklendi **2**
* Windows’ta giden NaiveProxy bağlantısı düzeltildi **3**
* OpenAI Codex Multiplexer hizmeti eklendi **4**
* Düzeltmeler ve iyileştirmeler

**1**:

[Giden NaiveProxy bağlantısı](/configuration/outbound/naive/#tls) bölümüne bakın.

**2**:

[TLS](/configuration/shared/tls/#query_server_name) bölümüne bakın.

**3**:

Artık her Windows sürümü `libcronet.dll` dosyasını içerir. Bu dosyanın `sing-box.exe` ile aynı dizinde veya `PATH` içinde listelenen bir dizinde olduğundan emin olun.

**4**:

[OCM](/configuration/service/ocm) bölümüne bakın.

#### 1.13.0-alpha.29

* Giden NaiveProxy bağlantısına TCP üzerinden UDP desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Giden NaiveProxy bağlantısı](/configuration/outbound/naive/#udp_over_tcp) bölümüne bakın.

#### 1.13.0-alpha.28

* Giden NaiveProxy bağlantısı eklendi **1**
* Bağlantı kurma alanlarına `disable_tcp_keep_alive`, `tcp_keep_alive` ve `tcp_keep_alive_interval` seçenekleri eklendi **2**
* TCP bağlantısını etkin tutmak için ilk yoklamadan önceki varsayılan bekleme süresi 10 dakikadan 5 dakikaya indirildi
* quic-go, v0.57.1 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

**1**:

Yalnızca Apple platformlarında, Android’de, Windows’ta ve bazı Linux mimarilerinde kullanılabilir.

[Giden NaiveProxy bağlantısı](/configuration/outbound/naive/) bölümüne bakın.

**2**:

[Dial Alanları](/configuration/shared/dial/#tcp_keep_alive) bölümüne bakın.

* __Ne yazık ki teknik olmayan nedenlerle macOS istemcisinin bağımsız sürümünü şu anda Apple’a onaylatamıyoruz. Sistem genişletmelerinin çalışması için imza gerektiğinden bu sürümün yayımlanmasını geçici olarak durdurmak zorunda kaldık.__

__App Store’da yayımlama sorununu çözmeyi ve yeni bir bağımsız masaüstü istemcisi sunmayı planlıyoruz. O zamana kadar yalnızca TestFlight’taki istemciler kullanılabilecek (Apple Developer Program üyeliğiniz varsa kaynak koddan kendiniz de derleyebilirsiniz).__

#### 1.12.13

* Gelen Naive bağlantısı düzeltildi
* Düzeltmeler ve iyileştirmeler

__Ne yazık ki teknik olmayan nedenlerle macOS istemcisinin bağımsız sürümünü şu anda Apple’a onaylatamıyoruz. Sistem genişletmelerinin çalışması için imza gerektiğinden bu sürümün yayımlanmasını geçici olarak durdurmak zorunda kaldık.__

__App Store’da yayımlama sorununu çözmeyi ve yeni bir bağımsız masaüstü istemcisi sunmayı planlıyoruz. O zamana kadar yalnızca TestFlight’taki istemciler kullanılabilecek (Apple Developer Program üyeliğiniz varsa kaynak koddan kendiniz de derleyebilirsiniz).__

#### 1.12.12

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.26

* quic-go, v0.55.0 sürümüne güncellendi
* Hysteria2’deki bellek sızıntısı giderildi
* Düzeltmeler ve iyileştirmeler

#### 1.12.11

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.24

* Claude Code Multiplexer hizmeti eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

CCM (Claude Code Multiplexer) hizmeti, özel belirteçlerle yerel Claude Code aboneliğinize uzaktan erişmenizi sağlar. Böylece uzak istemcilerde OAuth ile kimlik doğrulamaya gerek kalmaz.

[CCM](/configuration/service/ccm) bölümüne bakın.

#### 1.13.0-alpha.23

* MPTCP uyumluluk sorunları giderildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`auto_redirect`, uyumluluk sorunlarını gidermek için artık varsayılan olarak MPTCP bağlantılarını reddediyor. Yeni `exclude_mptcp` seçeneğiyle bu bağlantıların sing-box’ı atlamasını sağlayabilirsiniz.

[TUN](/configuration/inbound/tun/#exclude_mptcp) bölümüne bakın.

#### 1.13.0-alpha.22

* uTLS, v1.8.1 sürümüne güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Bu güncelleme, taklit edilen Chrome parmak izlerinin algılanmasına yol açabilecek kritik bir sorunu giderir. Ayrıntılar için <https://github.com/refraction-networking/utls/pull/375> adresine bakın.

#### 1.12.10

* uTLS, v1.8.1 sürümüne güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Bu güncelleme, taklit edilen Chrome parmak izlerinin algılanmasına yol açabilecek kritik bir sorunu giderir. Ayrıntılar için <https://github.com/refraction-networking/utls/pull/375> adresine bakın.

#### 1.13.0-alpha.21

* İstemci seçeneklerindeki eksik mTLS desteği tamamlandı **1**
* Düzeltmeler ve iyileştirmeler

[TLS](/configuration/shared/tls/) bölümüne bakın.

#### 1.12.9

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.16

* TLS seçeneklerine eğri tercihleri, SHA256 ile açık anahtar sabitleme ve mTLS eklendi **1**
* Düzeltmeler ve iyileştirmeler

[TLS](/configuration/shared/tls/) bölümüne bakın.

#### 1.13.0-alpha.15

* quic-go, v0.54.0 sürümüne güncellendi
* gVisor, v20250811 sürümüne güncellendi
* Tailscale, v1.86.5 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.12.8

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.11

* Düzeltmeler ve iyileştirmeler

#### 1.12.5

* Düzeltmeler ve iyileştirmeler

#### 1.13.0-alpha.10

* kTLS desteği iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

kTLS artık uTLS dışındaki özel TLS uygulamalarıyla da uyumlu.

#### 1.12.4

* Düzeltmeler ve iyileştirmeler

#### 1.12.3

* Düzeltmeler ve iyileştirmeler

#### 1.12.2

* Düzeltmeler ve iyileştirmeler

#### 1.12.1

* Düzeltmeler ve iyileştirmeler

#### 1.12.0

* DNS sunucuları yeniden düzenlendi **1**
* Alan adı çözümleyici seçenekleri eklendi**2**
* Yönlendirme ve giden TLS bağlantısı seçeneklerine TLS parçalama ve TLS kaydı parçalama desteği eklendi **3**
* Sertifika seçenekleri eklendi **4**
* Tailscale uç noktası ve DNS sunucusu eklendi **5**
* go1.22 desteği kaldırıldı **6**
* AnyTLS protokolü eklendi **7**
* Standart kitaplıktaki ECH uygulamasına geçildi **8**
* NTP algılayıcısı eklendi **9**
* Gelen ShadowTLS bağlantısına joker karakterli SNI desteği eklendi **10**
* `auto_redirect` iyileştirildi **11**
* Dinleyicilere denetim seçenekleri eklendi **12**
* DERP hizmeti eklendi **13**
* Resolved hizmeti ve DNS sunucusu eklendi **14**
* SSM API hizmeti eklendi **15**
* TUN’a geri döngü adresi desteği eklendi **16**
* Apple platformlarında TUN performansı iyileştirildi **17**
* quic-go, v0.52.0 sürümüne güncellendi
* gVisor, 20250319.0 sürümüne güncellendi
* Grafik arayüzlü istemcilerin mağazalardaki durumu güncellendi **18**

**1**:

DNS sunucuları performansı ve ölçeklenebilirliği artırmak için yeniden düzenlendi.

[DNS sunucusu](/configuration/dns/server/) bölümüne bakın.

Geçiş için [Yeni DNS sunucusu biçimlerine geçirme](/migration/#yeni-dns-sunucusu-biçimlerine-geçirme-migrate-to-new-dns-server-formats) bölümüne bakın.

Eski biçimlerle uyumluluk sing-box 1.14.0 sürümünde kaldırılacak.

**2**:

Eski `outbound` DNS kuralları kullanımdan kaldırıldı. Bunların yerine yeni `domain_resolver` seçeneği kullanılabilir.

[Dial Alanları](/configuration/shared/dial/#domain_resolver) ve [Yönlendirme](/configuration/route/#default_domain_resolver) bölümlerine bakın.

Geçiş için [Giden DNS kuralı öğelerini alan adı çözümleyiciye geçirme](/migration/#giden-dns-kuralı-öğelerini-alan-adı-çözümleyiciye-geçirme-migrate-outbound-dns-rule-items-to-domain-resolver) bölümüne bakın.

**3**:

[Yönlendirme Eylemi](/configuration/route/rule_action/#tls_fragment) ve [TLS](/configuration/shared/tls/) bölümlerine bakın.

**4**:

Yeni sertifika seçenekleri, güvenilen X509 CA sertifikalarının varsayılan listesini yönetmenize olanak tanır.

Go’nun sistem sertifika listesindeki güvenilen Android sertifikalarını doğru okuyamaması sorunu giderildi.

Ayrıca Mozilla’nın güvenilen sertifikalar listesini kullanabilir veya güvenilen sertifikaları kendiniz ekleyebilirsiniz.

[Sertifika](/configuration/certificate/) bölümüne bakın.

**5**:

[Tailscale](/configuration/endpoint/tailscale/) bölümüne bakın.

**6**:

Bakım zorlukları nedeniyle sing-box 1.12.0 sürümünü derlemek için en az Go 1.23 gerekir.

Windows 7 kullanıcılarına yönelik eski sistemlerle uyumlu ikili dosyalar Go 1.23 ve [MetaCubeX/go](https://github.com/MetaCubeX/go) yamalarıyla derlenmeye devam ediyor.

**7**:

Yeni AnyTLS protokolü, TLS vekil sunucu trafiğinin ayırt edici özelliklerini azalttığını öne sürüyor ve yeni bir çoklama yöntemi sunuyor.

[Gelen AnyTLS Bağlantısı](/configuration/inbound/anytls/) ve [Giden AnyTLS Bağlantısı](/configuration/outbound/anytls/) bölümlerine bakın.

**8**:

[TLS](/configuration/shared/tls) bölümüne bakın.

`with_ech` derleme etiketi artık gerekmediğinden kaldırıldı.

**9**:

[Protokol Algılama](/configuration/route/sniff/) bölümüne bakın.

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) bölümüne bakın.

**11**:

`auto_redirect` artık TUN ile Docker köprü ağları arasındaki uyumluluk sorunlarını gideriyor. [Tun](/configuration/inbound/tun/#auto_redirect) bölümüne bakın.

**12**:

Artık Listen Alanlarında `bind_interface`, `routing_mark` ve `reuse_addr` değerlerini ayarlayabilirsiniz.

[Listen Alanları](/configuration/shared/listen/) bölümüne bakın.

**13**:

DERP hizmeti, [derper](https://pkg.go.dev/tailscale.com/cmd/derper) benzeri bir Tailscale DERP sunucusudur.

[DERP Hizmeti](/configuration/service/derp/) bölümüne bakın.

**14**:

Resolved hizmeti, diğer programlardan (örneğin NetworkManager) DNS ayarlarını almak ve DNS çözümleme hizmeti sunmak için systemd-resolved D-Bus hizmetini taklit eder.

[Resolved Hizmeti](/configuration/service/resolved/) ve [Resolved DNS Sunucusu](/configuration/dns/server/resolved/) bölümlerine bakın.

**15**:

SSM API hizmeti, Shadowsocks sunucularını yönetmeye yarayan bir RESTful API sunucusudur.

[SSM API Hizmeti](/configuration/service/ssm-api/) bölümüne bakın.

**16**:

TUN artık SideStore’un StosVPN özelliğini destekliyor.

[Tun](/configuration/inbound/tun/#loopback_address) bölümüne bakın.

**17**:

Apple platformlarında gelen TUN bağlantılarının performansını özellikle gVisor yığınında önemli ölçüde artırdık.

Aşağıdaki sonuçlar M4 çipli bir MacBook Pro’da [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) ile yapılan testlerden elde edildi.

| Sürüm | Yığın | MTU | Yükleme | İndirme |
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

App Store ve Play Store’daki sing-box uygulamalarımızı güncellerken sorun yaşamaya devam ediyoruz. Uygulamaları yeniden yazıp göndermeden bu sorunu çözebileceğimizi düşünmüyoruz. Bu nedenle yeni bir gelişme olmadıkça bu sürümden sonra bu duyuruyu tekrarlamayacağız.

### 1.11.15

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.32

* Apple platformlarında TUN performansı iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Apple platformlarında gelen TUN bağlantılarının performansını özellikle gVisor yığınında önemli ölçüde artırdık.

### 1.11.14

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.24

* `tls_fragment` ve `tls_record_fragment` artık birlikte etkinleştirilebiliyor **1**
* TLS istemci yapılandırmasına da parçalama seçenekleri eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

Yalnızca hata ayıklama amaçlıdır. Kayıt parçalama çalışıyorsa devre dışı bırakılması önerilir.

[Yönlendirme Eylemi](/configuration/route/rule_action/#tls_fragment) bölümüne bakın.

**2**:

[TLS](/configuration/shared/tls/) bölümüne bakın.

#### 1.12.0-beta.23

* TUN’a geri döngü adresi desteği eklendi **1**
* ssm-api için önbellek desteği eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

TUN artık SideStore’un StosVPN özelliğini destekliyor.

[Tun](/configuration/inbound/tun/#loopback_address) bölümüne bakın.

**2**:

[SSM API Hizmeti](/configuration/service/ssm-api/#cache_path) bölümüne bakın.

#### 1.12.0-beta.21

* DERP hizmetinde eksik olan `home` seçeneği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Artık derper’ın `-home` bayrağında olduğu gibi DERP ana sayfasında ne gösterileceğini seçebilirsiniz.

[DERP](/configuration/service/derp/#home) bölümüne bakın.

### 1.11.13

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.17

* quic-go, v0.52.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.12.0-beta.15

* DERP hizmeti eklendi **1**
* Resolved hizmeti ve DNS sunucusu eklendi **2**
* SSM API hizmeti eklendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

DERP hizmeti, [derper](https://pkg.go.dev/tailscale.com/cmd/derper) benzeri bir Tailscale DERP sunucusudur.

[DERP Hizmeti](/configuration/service/derp/) bölümüne bakın.

**2**:

Resolved hizmeti, diğer programlardan (örneğin NetworkManager) DNS ayarlarını almak ve DNS çözümleme hizmeti sunmak için systemd-resolved D-Bus hizmetini taklit eder.

[Resolved Hizmeti](/configuration/service/resolved/) ve [Resolved DNS Sunucusu](/configuration/dns/server/resolved/) bölümlerine bakın.

**3**:

SSM API hizmeti, Shadowsocks sunucularını yönetmeye yarayan bir RESTful API sunucusudur.

[SSM API Hizmeti](/configuration/service/ssm-api/) bölümüne bakın.

### 1.11.11

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.13

* TLS kayıtlarını parçalamak için yönlendirme seçenekleri eklendi **1**
* Tailscale’de eksik olan `accept_routes` seçeneği eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

[Yönlendirme Eylemi](/configuration/route/rule_action/#tls_record_fragment) bölümüne bakın.

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) bölümüne bakın.

#### 1.12.0-beta.10

* Dinleyicilere denetim seçenekleri eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Artık Listen Alanlarında `bind_interface`, `routing_mark` ve `reuse_addr` değerlerini ayarlayabilirsiniz.

[Listen Alanları](/configuration/shared/listen/) bölümüne bakın.

### 1.11.10

* `block` giden bağlantısını kullanımdan kaldırma kararı geri alındı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Seçicilerde `block` giden bağlantısının yerini tutacak bir seçeneğimiz henüz yok. Bu nedenle bir alternatif sunana kadar `block` giden bağlantısını kullanımdan kaldırma kararını geçici olarak geri aldık.

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.9

* quic-go, v0.51.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

### 1.11.9

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.5

* Düzeltmeler ve iyileştirmeler

### 1.11.8

* `auto_redirect` iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`auto_redirect` artık TUN ile Docker köprü ağları arasındaki uyumluluk sorunlarını gideriyor. [Tun](/configuration/inbound/tun/#auto_redirect) bölümüne bakın.

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.3

* Düzeltmeler ve iyileştirmeler

### 1.11.7

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-beta.1

* Düzeltmeler ve iyileştirmeler

**1**:

`auto_redirect` artık TUN ile Docker köprü ağları arasındaki uyumluluk sorunlarını gideriyor. [Tun](/configuration/inbound/tun/#auto_redirect) bölümüne bakın.

### 1.11.6

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-alpha.19

* gVisor, 20250319.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.12.0-alpha.18

* Gelen ShadowTLS bağlantısına joker karakterli SNI desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) bölümüne bakın.

#### 1.12.0-alpha.17

* NTP algılayıcısı eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Protokol Algılama](/configuration/route/sniff/) bölümüne bakın.

#### 1.12.0-alpha.16

* `domain_resolver` davranışı güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yalnızca bir DNS sunucusu yapılandırıldığında `route.default_domain_resolver` veya `outbound.domain_resolver` belirtmek artık isteğe bağlıdır.

[Dial Alanları](/configuration/shared/dial/#domain_resolver) bölümüne bakın.

### 1.11.5

* Düzeltmeler ve iyileştirmeler

_İncelemeyi yapan kişi yanlışlıkla kuralları ihlal ettiğimiz sonucuna vardığı için App Store’daki sing-box uygulamalarını geçici olarak güncelleyemiyoruz (TestFlight kullanıcıları etkilenmiyor)._

#### 1.12.0-alpha.13

* `predefined` DNS sunucusu DNS kuralı eylemlerine taşındı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[DNS Kuralı Eylemi](/configuration/dns/rule_action/#predefined) bölümüne bakın.

### 1.11.4

* Düzeltmeler ve iyileştirmeler

#### 1.12.0-alpha.11

* Düzeltmeler ve iyileştirmeler

#### 1.12.0-alpha.10

* AnyTLS protokolü eklendi **1**
* `resolve` yönlendirme eylemi iyileştirildi **2**
* Standart kitaplıktaki ECH uygulamasına geçildi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni AnyTLS protokolü, TLS vekil sunucu trafiğinin ayırt edici özelliklerini azalttığını öne sürüyor ve yeni bir çoklama yöntemi sunuyor.

[Gelen AnyTLS Bağlantısı](/configuration/inbound/anytls/) ve [Giden AnyTLS Bağlantısı](/configuration/outbound/anytls/) bölümlerine bakın.

**2**:

`resolve` yönlendirme eylemi artık DNS yönlendirme eylemlerinde olduğu gibi `disable_cache` ve diğer seçenekleri kabul ediyor. [Yönlendirme Eylemi](/configuration/route/rule_action) bölümüne bakın.

**3**:

[TLS](/configuration/shared/tls) bölümüne bakın.

`with_ech` derleme etiketi artık gerekmediğinden kaldırıldı.

#### 1.12.0-alpha.7

* Tailscale DNS sunucusu eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Tailscale](/configuration/dns/server/tailscale/) bölümüne bakın.

#### 1.12.0-alpha.6

* Tailscale uç noktası eklendi **1**
* go1.22 desteği kaldırıldı **2**
* Düzeltmeler ve iyileştirmeler

**1**:

[Tailscale](/configuration/endpoint/tailscale/) bölümüne bakın.

**2**:

Bakım zorlukları nedeniyle sing-box 1.12.0 sürümünü derlemek için en az Go 1.23 gerekir.

Windows 7 kullanıcılarına yönelik eski sistemlerle uyumlu ikili dosyalar Go 1.23 ve [MetaCubeX/go](https://github.com/MetaCubeX/go) yamalarıyla derlenmeye devam ediyor.

### 1.11.3

* Düzeltmeler ve iyileştirmeler

_Sürekli entegrasyon sürecindeki bir hata nedeniyle yanlış ikili dosyalar yayımlandığından bu sürüm 1.11.2 sürümünün üzerine yazılır._

#### 1.12.0-alpha.5

* Düzeltmeler ve iyileştirmeler

### 1.11.1

* Düzeltmeler ve iyileştirmeler

#### 1.12.0-alpha.2

* quic-go, v0.49.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.12.0-alpha.1

* DNS sunucuları yeniden düzenlendi **1**
* Alan adı çözümleyici seçenekleri eklendi**2**
* TLS parçalama için yönlendirme seçenekleri eklendi **3**
* Sertifika seçenekleri eklendi **4**

**1**:

DNS sunucuları performansı ve ölçeklenebilirliği artırmak için yeniden düzenlendi.

[DNS sunucusu](/configuration/dns/server/) bölümüne bakın.

Geçiş için [Yeni DNS sunucusu biçimlerine geçirme](/migration/#yeni-dns-sunucusu-biçimlerine-geçirme-migrate-to-new-dns-server-formats) bölümüne bakın.

Eski biçimlerle uyumluluk sing-box 1.14.0 sürümünde kaldırılacak.

**2**:

Eski `outbound` DNS kuralları kullanımdan kaldırıldı. Bunların yerine yeni `domain_resolver` seçeneği kullanılabilir.

[Dial Alanları](/configuration/shared/dial/#domain_resolver) ve [Yönlendirme](/configuration/route/#default_domain_resolver) bölümlerine bakın.

Geçiş için [Giden DNS kuralı öğelerini alan adı çözümleyiciye geçirme](/migration/#giden-dns-kuralı-öğelerini-alan-adı-çözümleyiciye-geçirme-migrate-outbound-dns-rule-items-to-domain-resolver) bölümüne bakın.

**3**:

Yeni TLS parçalama seçenekleri, güvenlik duvarlarını aşmak için TLS el sıkışmalarını parçalamanıza olanak tanır.

Bu özellik **açık metin paketlerini eşleştirmeye** dayalı basit güvenlik duvarlarını aşmak için tasarlanmıştır ve gerçek sansürü aşmak için kullanılmamalıdır.

Performans gözetilerek tasarlanmadığından yalnızca engellendiği bilinen sunucu adlarına uygulanmalıdır. Tüm bağlantılara uygulamayın.

[Yönlendirme Eylemi](/configuration/route/rule_action/#tls_fragment) bölümüne bakın.

**4**:

Yeni sertifika seçenekleri, güvenilen X509 CA sertifikalarının varsayılan listesini yönetmenize olanak tanır.

Go’nun sistem sertifika listesindeki güvenilen Android sertifikalarını doğru okuyamaması sorunu giderildi.

Ayrıca Mozilla’nın güvenilen sertifikalar listesini kullanabilir veya güvenilen sertifikaları kendiniz ekleyebilirsiniz.

[Sertifika](/configuration/certificate/) bölümüne bakın.

### 1.11.0

1.10 sürümünden bu yana yapılan önemli değişiklikler

* Kural eylemleri kullanıma sunuldu **1**
* TUN uyumluluğu iyileştirildi **3**
* Yönlendirme seçenekleri yönlendirme eylemleriyle birleştirildi **4**
* `network_type`, `network_is_expensive` ve `network_is_constrainted` kural öğeleri eklendi **5**
* Birden çok ağ üzerinden bağlantı kurma desteği eklendi **6**
* `cache_capacity` DNS seçeneği eklendi **7**
* `override_address` ve `override_port` yönlendirme seçenekleri eklendi **8**
* Giden WireGuard bağlantısı uç noktaya dönüştürüldü **9**
* WireGuard’a UDP GSO desteği eklendi
* GSO uyarlanabilir hâle getirildi **10**
* UDP zaman aşımı için yönlendirme seçeneği eklendi **11**
* Hysteria2’ye daha fazla maskeleme seçeneği eklendi **12**
* `rule-set merge` komutu eklendi
* Hysteria2’ye bağlantı noktası atlama desteği eklendi **13**
* Hysteria2’nin `ignore_client_bandwidth` davranışı güncellendi **14**

**1**:

Yeni kural eylemleri, eski gelen bağlantı alanlarının ve özel giden bağlantı alanlarının yerini alır ve ön eşleme **2** için kullanılabilir.

[Kural](/configuration/route/rule/), [Kural Eylemi](/configuration/route/rule_action/), [DNS Kuralı](/configuration/dns/rule/) ve [DNS Kuralı Eylemi](/configuration/dns/rule_action/) bölümlerine bakın.

Geçiş için [Eski özel giden bağlantıları kural eylemlerine geçirme](/migration/#eski-özel-giden-bağlantıları-kural-eylemlerine-geçirme-migrate-legacy-special-outbounds-to-rule-actions), [Eski gelen bağlantı alanlarını kural eylemlerine geçirme](/migration/#eski-gelen-bağlantı-alanlarını-kural-eylemlerine-geçirme-migrate-legacy-inbound-fields-to-rule-actions) ve [Eski DNS yönlendirme seçeneklerini kural eylemlerine geçirme](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) bölümlerine bakın.

**2**:

Surge’ün ön eşleme özelliğine benzer.

Yeni kural eylemleri, TUN uyumluluğunu artırmak için bağlantıları daha kurulmadan TCP RST (TCP bağlantıları için) veya ICMP bağlantı noktasına ulaşılamıyor yanıtıyla (UDP paketleri için) reddetmenize olanak tanır.

[Kural Eylemi](/configuration/route/rule_action/) bölümüne bakın.

**3**:

`gvisor` TUN yığını etkinken istek yönlendirme aşamasını geçse bile giden bağlantı kurulamazsa gelen bağlantı kurulmadan TCP RST yanıtı gönderilir.

**4**:

DNS yönlendirme eylemlerindeki yönlendirme seçenekleri artık kullanımdan kaldırılmış sayılmayacak. [DNS Yönlendirme Eylemi](/configuration/dns/rule_action/) bölümüne bakın.

Ayrıca `udp_disable_domain_unmapping` ve `udp_connect` artık yönlendirme eyleminde de yapılandırılabilir. [Yönlendirme Eylemi](/configuration/route/rule_action/) bölümüne bakın.

**5**:

Grafik arayüzlü istemcilerde yeni yönlendirme kuralı öğeleri ağ türüne (Wi‑Fi, hücresel vb.), ağın maliyetli olup olmadığına ve Düşük Veri Modu’nun etkin olup olmadığına göre eşleştirme yapmanızı sağlar.

[Yönlendirme Kuralı](/configuration/route/rule/), [DNS Yönlendirme Kuralı](/configuration/dns/rule/) ve [Başlıksız Kural](/configuration/rule-set/headless-rule/) bölümlerine bakın.

**6**:

Surge’ün stratejisine benzer.

Yeni seçeneklerle birden çok ağ arayüzü üzerinden bağlanabilir, bir arayüz türüne öncelik verebilir veya yalnızca o türü kullanabilir ve diğer arayüzlere geçiş için zaman aşımı belirleyebilirsiniz.

[Dial Alanları](/configuration/shared/dial/#network_strategy), [Kural Eylemi](/configuration/route/rule_action/#network_strategy) ve [Yönlendirme](/configuration/route/#default_network_strategy) bölümlerine bakın.

**7**:

[DNS](/configuration/dns/#cache_capacity) bölümüne bakın.

**8**:

[Kural Eylemi](/configuration/route/rule_action/#override_address) ve [Hedef geçersiz kılma alanlarını yönlendirme seçeneklerine geçirme](/migration/#hedef-geçersiz-kılma-alanlarını-yönlendirme-seçeneklerine-geçirme-migrate-destination-override-fields-to-route-options) bölümlerine bakın.

**9**:

Yeni WireGuard uç noktası gelen ve giden bağlantı işlevlerini birleştirir. Eski giden bağlantı sing-box 1.13.0 sürümünde kaldırılacak.

[Uç Nokta](/configuration/endpoint/), [WireGuard Uç Noktası](/configuration/endpoint/wireguard/) ve [Giden WireGuard bağlantısı alanlarını yönlendirme seçeneklerine geçirme](/migration/#wireguard-giden-bağlantısını-uç-noktaya-geçirme-migrate-wireguard-outbound-to-endpoint) bölümlerine bakın.

**10**:

Giden WireGuard bağlantısında ve WireGuard uç noktasında GSO kullanılabildiğinde otomatik olarak etkinleştirilir. [Giden WireGuard Bağlantısı](/configuration/outbound/wireguard/#gso) bölümüne bakın.

TUN için GSO kaldırıldı. [Kullanımdan Kaldırılan Özellikler](/deprecated/#tun-içinde-gso-seçeneği-gso-option-in-tun) bölümüne bakın.

**11**:

[Kural Eylemi](/configuration/route/rule_action/#udp_timeout) bölümüne bakın.

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) bölümüne bakın.

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) bölümüne bakın.

**14**:

`up_mbps` ve `down_mbps` ayarlandığında `ignore_client_bandwidth` seçeneği istemcilerin BBR tıkanıklık denetimini kullanmasını engeller.

### 1.10.7

* Düzeltmeler ve iyileştirmeler

#### 1.11.0-beta.20

* Hysteria2’nin `ignore_client_bandwidth` davranışı güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`up_mbps` ve `down_mbps` ayarlandığında `ignore_client_bandwidth` seçeneği istemcilerin BBR tıkanıklık denetimini kullanmasını engeller.

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) bölümüne bakın.

#### 1.11.0-beta.17

* Hysteria2’ye bağlantı noktası atlama desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) bölümüne bakın.

#### 1.11.0-beta.14

* Rotalara dâhil edilecek veya rotalardan hariç tutulacak adres kümeleri eklenebiliyor **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`auto_redirect` etkin değilse `route[_exclude]_address_set` doğrudan TUN rotalarına eklenir (`route[_exclude]_address` ile eşdeğer).

Android VpnService çok sayıda rotayı işleyemediğinden (DeadSystemException) bu özellik **grafik arayüzlü Android istemcisinde çalışmaz**. Tüm komut satırı istemcilerinde ve Apple platformlarında sorunsuz çalışır.

[route_address_set](/configuration/inbound/tun/#route_address_set) ve [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) bölümlerine bakın.

#### 1.11.0-beta.12

* `rule-set merge` komutu eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.11.0-beta.3

* Hysteria2’ye daha fazla maskeleme seçeneği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) bölümüne bakın.

#### 1.11.0-alpha.25

* quic-go, v0.48.2 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.11.0-alpha.22

* UDP zaman aşımı için yönlendirme seçeneği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Kural Eylemi](/configuration/route/rule_action/#udp_timeout) bölümüne bakın.

#### 1.11.0-alpha.20

* WireGuard’a UDP GSO desteği eklendi
* GSO uyarlanabilir hâle getirildi **1**

**1**:

Giden WireGuard bağlantısında ve WireGuard uç noktasında GSO kullanılabildiğinde otomatik olarak etkinleştirilir. [Giden WireGuard Bağlantısı](/configuration/outbound/wireguard/#gso) bölümüne bakın.

TUN için GSO kaldırıldı. [Kullanımdan Kaldırılan Özellikler](/deprecated/#tun-içinde-gso-seçeneği-gso-option-in-tun) bölümüne bakın.

#### 1.11.0-alpha.19

* Giden WireGuard bağlantısı uç noktaya dönüştürüldü **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni WireGuard uç noktası gelen ve giden bağlantı işlevlerini birleştirir. Eski giden bağlantı sing-box 1.13.0 sürümünde kaldırılacak.

[Uç Nokta](/configuration/endpoint/), [WireGuard Uç Noktası](/configuration/endpoint/wireguard/) ve [Giden WireGuard bağlantısı alanlarını yönlendirme seçeneklerine geçirme](/migration/#wireguard-giden-bağlantısını-uç-noktaya-geçirme-migrate-wireguard-outbound-to-endpoint) bölümlerine bakın.

### 1.10.2

* Kullanımdan kaldırma uyarıları eklendi
* Gelen HTTP ve mixed bağlantılarında WebSocket trafiğinin vekil sunucu üzerinden iletilmesi düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.11.0-alpha.18

* Düzeltmeler ve iyileştirmeler

#### 1.11.0-alpha.16

* `cache_capacity` DNS seçeneği eklendi **1**
* `override_address` ve `override_port` yönlendirme seçenekleri eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

[DNS](/configuration/dns/#cache_capacity) bölümüne bakın.

**2**:

[Kural Eylemi](/configuration/route/rule_action/#override_address) ve [Hedef geçersiz kılma alanlarını yönlendirme seçeneklerine geçirme](/migration/#hedef-geçersiz-kılma-alanlarını-yönlendirme-seçeneklerine-geçirme-migrate-destination-override-fields-to-route-options) bölümlerine bakın.

#### 1.11.0-alpha.15

* Birden çok ağ üzerinden bağlantı kurma özelliği iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni seçenekler ağ stratejisini esnek biçimde yapılandırmanıza olanak tanır.

[Dial Alanları](/configuration/shared/dial/#network_strategy), [Kural Eylemi](/configuration/route/rule_action/#network_strategy) ve [Yönlendirme](/configuration/route/#default_network_strategy) bölümlerine bakın.

#### 1.11.0-alpha.14

* Birden çok ağ üzerinden bağlantı kurma desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Surge’ün stratejisine benzer.

Yeni seçeneklerle birden çok ağ arayüzü üzerinden bağlanabilir, bir arayüz türüne öncelik verebilir veya yalnızca o türü kullanabilir ve diğer arayüzlere geçiş için zaman aşımı belirleyebilirsiniz.

[Dial Alanları](/configuration/shared/dial/#network_strategy), [Kural Eylemi](/configuration/route/rule_action/#network_strategy) ve [Yönlendirme](/configuration/route/#default_network_strategy) bölümlerine bakın.

#### 1.11.0-alpha.13

* Düzeltmeler ve iyileştirmeler

#### 1.11.0-alpha.12

* Yönlendirme seçenekleri yönlendirme eylemleriyle birleştirildi **1**
* `network_type`, `network_is_expensive` ve `network_is_constrainted` kural öğeleri eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

DNS yönlendirme eylemlerindeki yönlendirme seçenekleri artık kullanımdan kaldırılmış sayılmayacak. [DNS Yönlendirme Eylemi](/configuration/dns/rule_action/) bölümüne bakın.

Ayrıca `udp_disable_domain_unmapping` ve `udp_connect` artık yönlendirme eyleminde de yapılandırılabilir. [Yönlendirme Eylemi](/configuration/route/rule_action/) bölümüne bakın.

**2**:

Grafik arayüzlü istemcilerde yeni yönlendirme kuralı öğeleri ağ türüne (Wi‑Fi, hücresel vb.), ağın maliyetli olup olmadığına ve Düşük Veri Modu’nun etkin olup olmadığına göre eşleştirme yapmanızı sağlar.

[Yönlendirme Kuralı](/configuration/route/rule/), [DNS Yönlendirme Kuralı](/configuration/dns/rule/) ve [Başlıksız Kural](/configuration/rule-set/headless-rule/) bölümlerine bakın.

#### 1.11.0-alpha.9

* TUN uyumluluğu iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`gvisor` TUN yığını etkinken istek yönlendirme aşamasını geçse bile giden bağlantı kurulamazsa gelen bağlantı kurulmadan TCP RST yanıtı gönderilir.

#### 1.11.0-alpha.7

* Kural eylemleri kullanıma sunuldu **1**

**1**:

Yeni kural eylemleri, eski gelen bağlantı alanlarının ve özel giden bağlantı alanlarının yerini alır ve ön eşleme **2** için kullanılabilir.

[Kural](/configuration/route/rule/), [Kural Eylemi](/configuration/route/rule_action/), [DNS Kuralı](/configuration/dns/rule/) ve [DNS Kuralı Eylemi](/configuration/dns/rule_action/) bölümlerine bakın.

Geçiş için [Eski özel giden bağlantıları kural eylemlerine geçirme](/migration/#eski-özel-giden-bağlantıları-kural-eylemlerine-geçirme-migrate-legacy-special-outbounds-to-rule-actions), [Eski gelen bağlantı alanlarını kural eylemlerine geçirme](/migration/#eski-gelen-bağlantı-alanlarını-kural-eylemlerine-geçirme-migrate-legacy-inbound-fields-to-rule-actions) ve [Eski DNS yönlendirme seçeneklerini kural eylemlerine geçirme](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) bölümlerine bakın.

**2**:

Surge’ün ön eşleme özelliğine benzer.

Yeni kural eylemleri, TUN uyumluluğunu artırmak için bağlantıları daha kurulmadan TCP RST (TCP bağlantıları için) veya ICMP bağlantı noktasına ulaşılamıyor yanıtıyla (UDP paketleri için) reddetmenize olanak tanır.

[Kural Eylemi](/configuration/route/rule_action/) bölümüne bakın.

#### 1.11.0-alpha.6

* quic-go, v0.48.1 sürümüne güncellendi
* TUN için ağ geçidinin doğru ayarlanması sağlandı
* Düzeltmeler ve iyileştirmeler

#### 1.11.0-alpha.2

* Kullanımdan kaldırılan özellikler kullanıldığında gösterilen uyarılar eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.11.0-alpha.1

* quic-go, v0.48.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

### 1.10.1

* Düzeltmeler ve iyileştirmeler

### 1.10.0

1.9 sürümünden bu yana yapılan önemli değişiklikler

* Otomatik yeniden yönlendirme kullanıma sunuldu **1**
* AdGuard DNS Filtresi desteği eklendi **2**
* TUN adres alanları birleştirildi **3**
* `auto-route` ve `auto-redirect` için özelleştirme seçenekleri eklendi **4**
* go1.18 ve go1.19 desteği kaldırıldı **5**
* JSON yapılandırmasında son öğeden sonra virgül kullanımına izin verildi
* Protokol algılayıcıları iyileştirildi **6**
* Yeni `inline` kural seti türü eklendi **7**
* Clash API’ye erişim denetimi seçenekleri eklendi **8**
* `rule_set_ip_cidr_accept_empty` DNS adres filtresi kural öğesi eklendi **9**
* Yerel kural setlerine otomatik yeniden yükleme desteği eklendi
* fsnotify kullanımı güncellendi **10**
* `rule-set match` komutuna IP adresi desteği eklendi
* `rule-set decompile` komutu eklendi
* `process_path_regex` kural öğesi eklendi
* uTLS, v1.6.7 sürümüne güncellendi **11**
* Kural setlerinin bellek kullanımı iyileştirildi **12**

**1**:

Yeni otomatik yeniden yönlendirme özelliği, vekil sunucu performansını artırmak için TUN’un bağlantı yönlendirmesini otomatik olarak yapılandırmasına olanak tanır.

Otomatik yeniden yönlendirme etkinleştirildiğinde yeni rota adres kümesi seçenekleri, belirtilen kural setindeki hedef IP CIDR kurallarını güvenlik duvarına otomatik olarak eklemenizi sağlar.

Daha iyi performans için belirtilen veya belirtilmeyen hedefler sing-box rotalarını atlar (örneğin yönlendiricinin doğrudan trafiği donanımda işlemeye devam etmesi sağlanır).

[TUN](/configuration/inbound/tun) bölümüne bakın.

**2**:

Bu yeni özellik sayesinde AdGuard Home olmadan sing-box içinde AdGuard DNS Filtresi listelerini kullanabilirsiniz.

[AdGuard DNS Filtresi](/configuration/rule-set/adguard/) bölümüne bakın.

**3**:

[Geçiş](/migration/#tun-adres-alanları-birleştirildi-tun-address-fields-are-merged) bölümüne bakın.

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ve [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) bölümlerine bakın.

**5**:

Bakım zorlukları nedeniyle sing-box 1.10.0 sürümünü derlemek için en az Go 1.20 gerekir.

**6**:

BitTorrent, DTLS, RDP ve SSH algılayıcıları eklendi.

QUIC algılayıcısı artık Chromium isteklerinden sunucu adını doğru şekilde çıkarabiliyor. Ayrıca Chromium, Safari, Firefox ve quic-go (Chrome gibi görünen uquic dâhil) gibi yaygın QUIC istemcilerini tanıyabiliyor.

**7**:

Yeni ve aynı zamanda varsayılan [kural seti](/configuration/rule-set/) türü olan inline, kural seti dosyası oluşturmadan doğrudan başlıksız kurallar yazmanıza olanak tanır.

**8**:

Yeni erişim denetimi seçenekleriyle Clash panolarının yerel ağınızdaki Clash API’ye erişmesine izin verebilir ve API’ye erişebilecek web sitelerini tek tek belirleyerek erişimi sınırlayabilirsiniz.

[Clash API](/configuration/experimental/clash-api/) bölümüne bakın.

**9**:

[DNS Kuralı](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) bölümüne bakın.

**10**:

sing-box artık fsnotify’ı doğru kullanıyor. Hedef dosya silindiğinde veya yeniden adlandırma yoluyla (örneğin `mv` ile) yeniden oluşturulduğunda izlemeyi durdurmuyor.

Bu değişiklik `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ve `rule_set.path` dâhil yeniden yüklemeyi destekleyen tüm dosya yolu seçeneklerini etkiler.

**11**:

Bazı eski Chrome parmak izleri kaldırıldı. Bunların yerine chrome kullanılacak. [utls](/configuration/shared/tls#utls) bölümüne bakın.

**12**:

[Kaynak Biçimi](/configuration/rule-set/source-format/#version) bölümüne bakın.

### 1.9.7

* Düzeltmeler ve iyileştirmeler

#### 1.10.0-beta.11

* uTLS, v1.6.7 sürümüne güncellendi **1**

**1**:

Bazı eski Chrome parmak izleri kaldırıldı. Bunların yerine chrome kullanılacak. [utls](/configuration/shared/tls#utls) bölümüne bakın.

#### 1.10.0-beta.10

* `process_path_regex` kural öğesi eklendi
* Düzeltmeler ve iyileştirmeler

_sing-box’ın bağımsız macOS sürümleri (>=1.9.5/<1.10.0-beta.11) artık başlatılamıyor ve herhangi bir hata iletisi gösterilmiyor. Başlatmak için sistem genişletmesine elle **Tam Disk Erişimi** izni vermek gerekiyor. Bunun nedeni muhtemelen Apple’ın güvenlik politikasındaki değişiklik. Gelecek sürümlerde kullanıcıları bu konuda bilgilendireceğiz._

### 1.9.6

* Düzeltmeler ve iyileştirmeler

### 1.9.5

* quic-go, v0.47.0 sürümüne güncellendi
* Doğrudan bağlantı kurucunun alan adlarını çözümleyememesi düzeltildi
* DNS önbelleğinden boş sonuç alındığında hata döndürülmemesi düzeltildi
* go1.23 ile derleme sorunu giderildi
* Akış algılayıcısı düzeltildi
* clash-api’deki hatalı yeniden yönlendirme düzeltildi
* WireGuard olay kanalındaki kaynak sızıntısı giderildi
* Önbelleğe alınan bağlantının okuma süresi sınırlarını yok sayması düzeltildi
* Windows’ta bağlantısı kesilmiş bir arayüzün varsayılan olarak seçilmesi düzeltildi
* Apple platformlarındaki istemcilerin paket kimlikleri güncellendi **1**

**1**:

[Geçiş](/migration/#apple-platform-istemcilerinde-bundle-identifier-güncellemeleri-bundle-identifier-updates-in-apple-platform-clients) bölümüne bakın.

Tüm sing-box uygulamalarını yeniden App Store’a getirmek için çalışmalarımız sürüyor. Bir hafta içinde tamamlamayı bekliyoruz (SFI hâlihazırda App Store’da, diğerleri TestFlight’ta kullanılabilir).

#### 1.10.0-beta.8

* Düzeltmeler ve iyileştirmeler

_Topluluktan birinin yardımıyla sing-box uygulamalarını yeniden App Store’a getiriyoruz. Bir ay içinde tamamlamayı bekliyoruz (TestFlight şimdiden kullanılabilir)._

#### 1.10.0-beta.7

* quic-go, v0.47.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.10.0-beta.6

* RDP algılayıcısı eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) için PNA desteği eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.10.0-beta.3

* SSH algılayıcısı eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.10.0-beta.2

* go1.23 ile derlendi
* Düzeltmeler ve iyileştirmeler

### 1.9.4

* quic-go, v0.46.0 sürümüne güncellendi
* Hysteria2’nin BBR tıkanıklık denetimi güncellendi
* HTTPS kayıtlarındaki ipv4hint/ipv6hint değerleri alan adı stratejisine göre filtreleniyor
* Android’de süreç kuralları kullanıldığında oluşan çökme giderildi
* Adres filtresi kurallarının IP dışındaki sorguları kabul etmesi düzeltildi
* Çok kullanıcılı gelen Shadowsocks AEAD bağlantılarında UDP sunucusu düzeltildi
* V2Ray QUIC taşıma katmanının varsayılan protokol listesi düzeltildi
* Bağlantı noktası aralığı seçeneklerinin varsayılan bitiş değeri düzeltildi
* V2Ray taşıma katmanlarının sıfırlanması düzeltildi
* Kural setinin `domain_suffix` için yinelenen anahtarlar oluşturmasından kaynaklanan panik hatası giderildi
* Protokol algılama sırasında oluşan UDP bağlantısı sızıntısı giderildi
* Düzeltmeler ve iyileştirmeler

_Apple geliştirici hesabımızdaki sorunlar nedeniyle Apple platformlarındaki sing-box uygulamaları geçici olarak indirilemiyor veya güncellenemiyor. Şirketiniz veya kuruluşunuz App Store’a dönmemize yardımcı olmak isterse lütfen [bizimle iletişime geçin](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go, v0.46.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.10.0-alpha.25

* AdGuard DNS Filtresi desteği eklendi **1**

**1**:

Bu yeni özellik sayesinde AdGuard Home olmadan sing-box içinde AdGuard DNS Filtresi listelerini kullanabilirsiniz.

[AdGuard DNS Filtresi](/configuration/rule-set/adguard/) bölümüne bakın.

#### 1.10.0-alpha.23

* QUIC algılayıcısına Chromium desteği eklendi
* QUIC algılayıcısına istemci türünü belirleme desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

QUIC algılayıcısı artık Chromium isteklerinden sunucu adını doğru şekilde çıkarabiliyor. Ayrıca Chromium, Safari, Firefox ve quic-go (Chrome gibi görünen uquic dâhil) gibi yaygın QUIC istemcilerini tanıyabiliyor.

[Protokol Algılama](/configuration/route/sniff/) ve [Yönlendirme Kuralı](/configuration/route/rule/#client) bölümlerine bakın.

#### 1.10.0-alpha.22

* Kural setlerinin bellek kullanımı iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Kaynak Biçimi](/configuration/rule-set/source-format/#version) bölümüne bakın.

#### 1.10.0-alpha.20

* DTLS algılayıcısı eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.10.0-alpha.19

* `rule-set decompile` komutu eklendi
* `rule-set match` komutuna IP adresi desteği eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.10.0-alpha.18

* Yeni `inline` kural seti türü eklendi **1**
* Yerel kural setlerine otomatik yeniden yükleme desteği eklendi
* fsnotify kullanımı güncellendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni ve aynı zamanda varsayılan [kural seti](/configuration/rule-set/) türü olan inline, kural seti dosyası oluşturmadan doğrudan başlıksız kurallar yazmanıza olanak tanır.

**2**:

sing-box artık fsnotify’ı doğru kullanıyor. Hedef dosya silindiğinde veya yeniden adlandırma yoluyla (örneğin `mv` ile) yeniden oluşturulduğunda izlemeyi durdurmuyor.

Bu değişiklik `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ve `rule_set.path` dâhil yeniden yüklemeyi destekleyen tüm dosya yolu seçeneklerini etkiler.

#### 1.10.0-alpha.17

* Biraz karmaşık birkaç değişiklik yapıldı **1**
* `rule_set_ipcidr_match_source` kural öğeleri yeniden adlandırıldı **2**
* `rule_set_ip_cidr_accept_empty` DNS adres filtresi kural öğesi eklendi **3**
* quic-go, v0.45.1 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

**1**:

Bazı özellikler bozulmuş olabilir. Lütfen bu sürümde karşılaştığınız sorunları bildirin.

**2**:

Yönlendirme ve DNS kurallarındaki `rule_set_ipcidr_match_source` öğelerinin adı `rule_set_ip_cidr_match_source` olarak değiştirildi. Eski ad sing-box 1.11.0 sürümünde kaldırılacak.

**3**:

[DNS Kuralı](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) bölümüne bakın.

#### 1.10.0-alpha.16

* `auto-route` ve `auto-redirect` için özelleştirme seçenekleri eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ve [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) bölümlerine bakın.

#### 1.10.0-alpha.13

* TUN adres alanları birleştirildi **1**
* Otomatik yeniden yönlendirmeye rota adres kümesi desteği eklendi **2**

**1**:

[Geçiş](/migration/#tun-adres-alanları-birleştirildi-tun-address-fields-are-merged) bölümüne bakın.

**2**:

Yeni özellik, belirtilen kural setlerindeki hedef IP CIDR kurallarını güvenlik duvarına otomatik olarak eklemenizi sağlar.

Daha iyi performans için belirtilen veya belirtilmeyen hedefler sing-box rotalarını atlar (örneğin yönlendiricinin doğrudan trafiği donanımda işlemeye devam etmesi sağlanır).

[route_address_set](/configuration/inbound/tun/#route_address_set) ve [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) bölümlerine bakın.

#### 1.10.0-alpha.12

* Otomatik yeniden yönlendirmenin nftables forward zincirini yanlış yapılandırması düzeltildi
* Düzeltmeler ve iyileştirmeler

### 1.9.3

* Düzeltmeler ve iyileştirmeler

#### 1.10.0-alpha.10

* Düzeltmeler ve iyileştirmeler

### 1.9.2

* Düzeltmeler ve iyileştirmeler

#### 1.10.0-alpha.8

* go1.18 ve go1.19 desteği kaldırıldı **1**
* quic-go, v0.45.0 sürümüne güncellendi
* Hysteria2’nin BBR tıkanıklık denetimi güncellendi
* Düzeltmeler ve iyileştirmeler

**1**:

Bakım zorlukları nedeniyle sing-box 1.10.0 sürümünü derlemek için en az Go 1.20 gerekir.

### 1.9.1

* Düzeltmeler ve iyileştirmeler

#### 1.10.0-alpha.7

* Düzeltmeler ve iyileştirmeler

#### 1.10.0-alpha.5

* Otomatik yeniden yönlendirme iyileştirildi **1**

**1**:

nftables ve DNS sorgularını yakalama desteği eklendi.

`auto_route` ve `auto_redirect` kullanan gelen TUN bağlantıları artık yönlendiricilerde **müdahale gerektirmeden** beklendiği gibi çalışıyor.

#### 1.10.0-alpha.4

* Otomatik yeniden yönlendirme düzeltildi **1**
* Linux’ta otomatik rota yapılandırması iyileştirildi **2**

**1**:

`auto_route` ve `auto_redirect` kullanan gelen TUN bağlantıları artık yönlendiricilerde beklendiği gibi çalışıyor.

**2**:

`auto_route` ve `strict_route` kullanan gelen TUN bağlantıları artık yönlendiricilerde ve sunucularda beklendiği gibi çalışıyor. Ancak [exclude_interface](/configuration/inbound/tun/#exclude_interface) seçeneğinin kullanıldığı yerlerin güncellenmesi gerekiyor.

#### 1.10.0-alpha.2

* Otomatik yeniden yönlendirme TUN’a taşındı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Linux desteği eklendi.

[Tun](/configuration/inbound/tun/#auto_redirect) bölümüne bakın.

#### 1.10.0-alpha.1

* JSON yapılandırmasında son öğeden sonra virgül kullanımına izin verildi
* Android için basit otomatik yeniden yönlendirme desteği eklendi **1**
* BitTorrent algılayıcısı eklendi **2**

**1**:

Bu özellik sing-box Android istemcisinde redirect türünde gelen bağlantı kullanmanıza olanak tanır ve su aracılığıyla IPv4 TCP yeniden yönlendirmesini otomatik olarak yapılandırır.

Bu, yeniden yönlendirmenin sistemin HTTP vekil sunucusuna kıyasla kayda değer ölçüde enerji tasarrufu sağladığını düşünen bazı obsesif kompulsif bozukluk hastalarının belirtilerini hafifletebilir.

[Yeniden Yönlendirme](/configuration/inbound/redirect/) bölümüne bakın.

**2**:

[Protokol Algılama](/configuration/route/sniff/) bölümüne bakın.

### 1.9.0

* Düzeltmeler ve iyileştirmeler

1.8 sürümünden bu yana yapılan önemli değişiklikler

* `domain_suffix` davranışı güncellendi **1**
* Windows’ta `process_path` biçimi güncellendi **2**
* DNS kurallarına adres filtresi öğeleri eklendi **3**
* `client-subnet` DNS seçenekleri için destek eklendi **4**
* Reddedilen DNS yanıtlarını önbelleğe alma desteği eklendi **5**
* Platformun HTTP vekil sunucusuna `bypass_domain` ve `search_domain` seçenekleri eklendi **6**
* DNS kurallarında eksik olan `rule_set_ipcidr_match_source` öğesi eklendi **7**
* Windows güç olayları artık işleniyor
* `dns.independent_cache` devre dışıysa fake-ip DNS taşıma katmanında önbellek her zaman devre dışı bırakılıyor
* DNS yanıtlarının kısaltılması iyileştirildi
* Hysteria protokolü güncellendi
* quic-go, v0.43.1 sürümüne güncellendi
* gVisor, 20240422.0 sürümüne güncellendi
* TunnelVision saldırılarının etkisi azaltıldı **8**

**1**:

[Geçiş](/migration/#domain_suffix-davranış-güncellemesi-domain_suffix-behavior-update) bölümüne bakın.

**2**:

[Geçiş](/migration/#windowsta-process_path-biçim-güncellemesi-process_path-format-update-on-windows) bölümüne bakın.

**3**:

Yeni DNS özelliği, **DNS sızıntıları** aracılığıyla Çin’deki web sitelerini daha hassas biçimde seçerek vekil sunucu dışında tutmanıza olanak tanır. Bu yöntemi kullanıyorsanız şifrelenmemiş yerel DNS kullanmayın.

[Eski Adres Filtresi Alanları](/configuration/dns/rule#eski-adres-filtreleme-alanları-legacy-address-filter-fields) bölümüne bakın.

[İstemci örneği](/manual/proxy/client#çinli-kullanıcılar-için-trafik-atlama-kullanımı-traffic-bypass-usage-for-chinese-users) güncellendi.

**4**:

[DNS](/configuration/dns), [DNS Sunucusu](/configuration/dns/server) ve [DNS Kuralları](/configuration/dns/rule) bölümlerine bakın.

Bu özellik sayesinde `alpha.1` sürümünde bahsedilen senaryoda DNS istekleri artık sızmadığından [istemci örneği](/manual/proxy/client#çinli-kullanıcılar-için-trafik-atlama-kullanımı-traffic-bypass-usage-for-chinese-users) güncellendi.

**5**:

Yeni özellik, [Eski Adres Filtresi Alanlarının](/configuration/dns/rule/#eski-adres-filtreleme-alanları-legacy-address-filter-fields) denetim sonuçlarını süreleri dolana kadar önbellekte tutmanızı sağlar.

**6**:

Gelen [TUN](/configuration/inbound/tun) bağlantısı bölümüne bakın.

**7**:

[DNS Kuralı](/configuration/dns/rule/) bölümüne bakın.

**8**:

[TunnelVision](/manual/misc/tunnelvision) bölümüne bakın.

#### 1.9.0-rc.22

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-rc.20

* Linux’ta otomatik rota yapılandırmasında `*_route_address` öncelikli hâle getirildi
* Darwin’de otomatik rota yapılandırmasındaki `*_route_address` düzeltildi

#### 1.8.14

* Hysteria2’deki panik hatası giderildi
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-rc.18

* EDNS0 istemci alt ağı seçeneklerine özel ön ek desteği eklendi
* Hysteria2’deki çökme giderildi
* `store_rdrc` verilerinin bozulması düzeltildi
* quic-go, v0.43.1 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-rc.16

* TunnelVision saldırılarının etkisi azaltıldı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[TunnelVision](/manual/misc/tunnelvision) bölümüne bakın.

#### 1.9.0-rc.15

* Düzeltmeler ve iyileştirmeler

#### 1.8.13

* Sahte IP eşlemesi düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-rc.14

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-rc.13

* Hysteria protokolü güncellendi
* quic-go, v0.43.0 sürümüne güncellendi
* gVisor, 20240422.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.8.12

* Artık resmî APT ve DNF depolarımız var **1**
* QUIC protokollerinde paket MTU değeri düzeltildi
* Düzeltmeler ve iyileştirmeler

**1**:

Kararlı sürümler ve beta sürümleri dâhildir. Ayrıntılar için <https://sing-box.sagernet.org/installation/package-manager/> adresine bakın

#### 1.9.0-rc.11

* Düzeltmeler ve iyileştirmeler

#### 1.8.11

* Düzeltmeler ve iyileştirmeler

#### 1.8.10

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-beta.17

* `quic-go`, v0.42.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-beta.16

* Düzeltmeler ve iyileştirmeler

_Apple, TestFlight üzerinden dağıtımımızı geçici olarak engelledi (muhtemelen çok fazla beta sürümü yayımladığımız için). Şu anda teste katılamaz, sing-box beta uygulamasını yükleyemez veya güncelleyemezsiniz. Lütfen işlemin tamamlanmasını bekleyin._

#### 1.9.0-beta.14

* gVisor, 20240212.0-65-g71212d503 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.8.9

* Düzeltmeler ve iyileştirmeler

#### 1.8.8

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-beta.7

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-beta.6

* DNS kurallarındaki adres filtresi öğeleri düzeltildi **1**
* Giden DNS bağlantısının yanlış veri döndürmesi düzeltildi
* Düzeltmeler ve iyileştirmeler

**1**:

Adres filtresi içeren DNS kuralının bazı durumlarda yanlışlıkla reddedilmesi düzeltildi. Sonuçları kaydetmek için `store_rdrc` seçeneğini etkinleştirdiyseniz önbellek dosyasını temizlemeyi düşünebilirsiniz.

#### 1.8.7

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.15

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.14

* DNS yanıtlarının kısaltılması iyileştirildi
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.13

* Düzeltmeler ve iyileştirmeler

#### 1.8.6

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.12

* Windows güç olayları artık işleniyor
* `dns.independent_cache` devre dışıysa fake-ip DNS taşıma katmanında önbellek her zaman devre dışı bırakılıyor
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.11

* DNS kurallarında eksik olan `rule_set_ipcidr_match_source` öğesi eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[DNS Kuralı](/configuration/dns/rule/) bölümüne bakın.

#### 1.9.0-alpha.10

* Platformun HTTP vekil sunucusuna `bypass_domain` ve `search_domain` seçenekleri eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Gelen [TUN](/configuration/inbound/tun) bağlantısı bölümüne bakın.

#### 1.9.0-alpha.8

* Reddedilen DNS yanıtlarını önbelleğe alma desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yeni özellik, [Eski Adres Filtresi Alanlarının](/configuration/dns/rule/#eski-adres-filtreleme-alanları-legacy-address-filter-fields) denetim sonuçlarını süreleri dolana kadar önbellekte tutmanızı sağlar.

#### 1.9.0-alpha.7

* gVisor, 20240206.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.6

* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.3

* `quic-go`, v0.41.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.9.0-alpha.2

* `client-subnet` DNS seçenekleri için destek eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[DNS](/configuration/dns), [DNS Sunucusu](/configuration/dns/server) ve [DNS Kuralları](/configuration/dns/rule) bölümlerine bakın.

Bu özellik sayesinde `alpha.1` sürümünde bahsedilen senaryoda DNS istekleri artık sızmadığından [istemci örneği](/manual/proxy/client#çinli-kullanıcılar-için-trafik-atlama-kullanımı-traffic-bypass-usage-for-chinese-users) güncellendi.

#### 1.9.0-alpha.1

* `domain_suffix` davranışı güncellendi **1**
* Windows’ta `process_path` biçimi güncellendi **2**
* DNS kurallarına adres filtresi öğeleri eklendi **3**

**1**:

[Geçiş](/migration/#domain_suffix-davranış-güncellemesi-domain_suffix-behavior-update) bölümüne bakın.

**2**:

[Geçiş](/migration/#windowsta-process_path-biçim-güncellemesi-process_path-format-update-on-windows) bölümüne bakın.

**3**:

Yeni DNS özelliği, **DNS sızıntıları** aracılığıyla Çin’deki web sitelerini daha hassas biçimde seçerek vekil sunucu dışında tutmanıza olanak tanır. Bu yöntemi kullanıyorsanız şifrelenmemiş yerel DNS kullanmayın.

[Eski Adres Filtresi Alanları](/configuration/dns/rule#eski-adres-filtreleme-alanları-legacy-address-filter-fields) bölümüne bakın.

[İstemci örneği](/manual/proxy/client#çinli-kullanıcılar-için-trafik-atlama-kullanımı-traffic-bypass-usage-for-chinese-users) güncellendi.

#### 1.8.5

* Düzeltmeler ve iyileştirmeler

#### 1.8.4

* Düzeltmeler ve iyileştirmeler

#### 1.8.2

* Düzeltmeler ve iyileştirmeler

#### 1.8.1

* Düzeltmeler ve iyileştirmeler

### 1.8.0

* Düzeltmeler ve iyileştirmeler

1.7 sürümünden bu yana yapılan önemli değişiklikler

* Önbellek dosyası ayarları Clash API’den bağımsız seçeneklere taşındı **1**
* [Kural setleri](/configuration/rule-set/) kullanıma sunuldu **2**
* `sing-box geoip`, `sing-box geosite` ve `sing-box rule-set` komutları eklendi **3**
* Mantıksal kuralların iç içe kullanılmasına izin verildi **4**
* `source_ip_is_private` ve `ip_is_private` kuralları birbirinden bağımsız hâle getirildi **5**
* JSON çözümleme hata iletisine bağlam bilgisi eklendi **6**
* Dâhilî fake-ip sorguları reddediliyor **7**
* TUN ve WireGuard sistem arayüzüne GSO desteği eklendi **8**
* Giden URLTest bağlantısına `idle_timeout` eklendi **9**
* Basit geri döngü algılama desteği eklendi
* Boştaki bağlantıların bellek kullanımı iyileştirildi
* uTLS, 1.5.4 sürümüne güncellendi **10**
* Bağımlılıklar güncellendi **11**

**1**:

[Önbellek Dosyası](/configuration/experimental/cache-file/) ve [Geçiş](/migration/#önbellek-dosyasını-clash-apiden-bağımsız-seçeneklere-geçirme-migrate-cache-file-from-clash-api-to-independent-options) bölümlerine bakın.

**2**:

Kural seti, performansı artırmak için ikili biçime derlenebilen bağımsız bir kural koleksiyonudur. Eski GeoIP ve Geosite kaynaklarına kıyasla daha fazla kural türü içerebilir, daha hızlı yüklenir, daha az bellek kullanır ve otomatik olarak güncellenebilir.

[Yönlendirme#rule_set](/configuration/route/#rule_set), [Yönlendirme Kuralı](/configuration/route/rule/), [DNS Kuralı](/configuration/dns/rule/), [Kural Seti](/configuration/rule-set/), [Kaynak Biçimi](/configuration/rule-set/source-format/) ve [Başlıksız Kural](/configuration/rule-set/headless-rule/) bölümlerine bakın.

GEO kaynaklarını taşımak için [GeoIP’yi kural setlerine geçirme](/migration/#geoipyi-kural-setlerine-geçirme-migrate-geoip-to-rule-sets) ve [Geosite’ı kural setlerine geçirme](/migration/#geositeı-kural-setlerine-geçirme-migrate-geosite-to-rule-sets) bölümlerine bakın.

**3**:

Yeni komutlar GeoIP, Geosite ve kural seti kaynaklarını yönetir ve GEO kaynaklarını kural setlerine taşımanıza yardımcı olur.

**4**:

Yönlendirme kurallarındaki, DNS kurallarındaki ve yeni başlıksız kurallardaki mantıksal kurallar artık iç içe kullanılabilir.

**5**:

GeoIP’de `private` adında bir ülke hiçbir zaman olmadı. Bu işlev aslında V2Ray içinde uygulanmıştı. GeoIP kullanımdan kaldırıldığından bu kuralı bağımsız hâle getirdik. [Geçiş](/migration/#geoipyi-kural-setlerine-geçirme-migrate-geoip-to-rule-sets) bölümüne bakın.

**6**:

JSON ayrıştırma hataları artık geçerli anahtarın yolunu da içerecek. Bu özellik yalnızca Go 1.21 veya üzeriyle derlendiğinde çalışır.

**7**:

Artık tüm dâhilî DNS sorguları, `server` türü `fakeip` olan DNS kurallarını atlıyor. Varsayılan DNS sunucusu artık `fakeip` olamaz.

Bu değişiklik hatalı kullanımları engellemeyi amaçlar ve normalde herhangi bir işlem gerektirmez.

**8**:

Gelen [TUN](/configuration/inbound/tun/) ve giden [WireGuard](/configuration/outbound/wireguard/) bağlantısı bölümlerine bakın.

**9**:

URLTest belirli bir süre boşta kaldığında zamanlanmış gecikme testi duraklatılır.

**10**:

Birkaç yeni [parmak izi](/configuration/shared/tls#utls) eklendi. Ayrıca bu sürümden itibaren uTLS için en az Go 1.20 gerekir.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ve `wireguard-go` en son sürümlerine, `quic-go` ise `0.40.1` sürümüne ve `gvisor` de `20231204.0` sürümüne güncellendi

#### 1.8.0-rc.11

* Düzeltmeler ve iyileştirmeler

#### 1.7.8

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-rc.10

* Düzeltmeler ve iyileştirmeler

#### 1.7.7

* V2Ray taşıma katmanındaki `path` doğrulama davranışı düzeltildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[V2Ray taşıma katmanı](/configuration/shared/v2ray-transport/) bölümüne bakın.

#### 1.8.0-rc.7

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-rc.3

* V2Ray taşıma katmanındaki `path` doğrulama davranışı düzeltildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[V2Ray taşıma katmanı](/configuration/shared/v2ray-transport/) bölümüne bakın.

#### 1.7.6

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-rc.1

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-beta.9

* Basit geri döngü algılama desteği eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.7.5

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-alpha.17

* TUN ve WireGuard sistem arayüzüne GSO desteği eklendi **1**
* uTLS, 1.5.4 sürümüne güncellendi **2**
* Bağımlılıklar güncellendi **3**
* Düzeltmeler ve iyileştirmeler

**1**:

Gelen [TUN](/configuration/inbound/tun/) ve giden [WireGuard](/configuration/outbound/wireguard/) bağlantısı bölümlerine bakın.

**2**:

Birkaç yeni [parmak izi](/configuration/shared/tls#utls) eklendi. Ayrıca bu sürümden itibaren uTLS için en az Go 1.20 gerekir.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ve `wireguard-go` en son sürümlerine, `gvisor` ise `20231204.0` sürümüne güncellendi

Bazı şeyler bozulabilir, bol şans!

#### 1.7.4

* Düzeltmeler ve iyileştirmeler

_Bekleme süresi çok uzadığı için bu sürümü Apple App Store onayını beklemeden yayımlıyoruz. Bu nedenle Apple platformlarındaki güncellemeler gecikecek._

#### 1.8.0-alpha.16

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-alpha.15

* Biraz karmaşık birkaç değişiklik yapıldı **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Boştaki bağlantıların bellek kullanımını iyileştirmek için tasarlanan bu değişiklik aşağıdaki protokolleri etkileyebilir.

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP vekil sunucusu | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Çoklama | ✗ | ✓ |
| Yalın TLS (ek alt protokol kullanmayan Trojan/VLESS) | ✓ | /                |
| Diğer protokoller | ✗ | ✗ |

Öte yandan mevcut her şey bozulmuş olabilir. Lütfen bu sürümde karşılaştığınız sorunları bildirin.

#### 1.8.0-alpha.13

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-alpha.10

* Giden URLTest bağlantısına `idle_timeout` eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

URLTest belirli bir süre boşta kaldığında zamanlanmış gecikme testi duraklatılır.

#### 1.7.2

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-alpha.8

* JSON çözümleme hata iletisine bağlam bilgisi eklendi **1**
* Dâhilî fake-ip sorguları reddediliyor **2**
* Düzeltmeler ve iyileştirmeler

**1**:

JSON ayrıştırma hataları artık geçerli anahtarın yolunu da içerecek. Bu özellik yalnızca Go 1.21 veya üzeriyle derlendiğinde çalışır.

**2**:

Artık tüm dâhilî DNS sorguları, `server` türü `fakeip` olan DNS kurallarını atlıyor. Varsayılan DNS sunucusu artık `fakeip` olamaz.

Bu değişiklik hatalı kullanımları engellemeyi amaçlar ve normalde herhangi bir işlem gerektirmez.

#### 1.8.0-alpha.7

* Düzeltmeler ve iyileştirmeler

#### 1.7.1

* Düzeltmeler ve iyileştirmeler

#### 1.8.0-alpha.6

* Kural seti eşleştirme mantığı düzeltildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`rule_set` öğesindeki kurallar artık katı bir VE mantığıyla değerlendirilmek yerine mantıksal olarak kural setlerini kullanan kuralla birleştirilmiş sayılabilir.

#### 1.8.0-alpha.5

* Kural setleri paralel olarak başlatılıyor
* `source_ip_is_private` ve `ip_is_private` kuralları birbirinden bağımsız hâle getirildi **1**

**1**:

GeoIP’de `private` adında bir ülke hiçbir zaman olmadı. Bu işlev aslında V2Ray içinde uygulanmıştı. GeoIP kullanımdan kaldırıldığından bu kuralı bağımsız hâle getirdik. [Geçiş](/migration/#geoipyi-kural-setlerine-geçirme-migrate-geoip-to-rule-sets) bölümüne bakın.

#### 1.8.0-alpha.1

* Önbellek dosyası ayarları Clash API’den bağımsız seçeneklere taşındı **1**
* [Kural setleri](/configuration/rule-set/) kullanıma sunuldu **2**
* `sing-box geoip`, `sing-box geosite` ve `sing-box rule-set` komutları eklendi **3**
* Mantıksal kuralların iç içe kullanılmasına izin verildi **4**

**1**:

[Önbellek Dosyası](/configuration/experimental/cache-file/) ve [Geçiş](/migration/#önbellek-dosyasını-clash-apiden-bağımsız-seçeneklere-geçirme-migrate-cache-file-from-clash-api-to-independent-options) bölümlerine bakın.

**2**:

Kural seti, performansı artırmak için ikili biçime derlenebilen bağımsız bir kural koleksiyonudur. Eski GeoIP ve Geosite kaynaklarına kıyasla daha fazla kural türü içerebilir, daha hızlı yüklenir, daha az bellek kullanır ve otomatik olarak güncellenebilir.

[Yönlendirme#rule_set](/configuration/route/#rule_set), [Yönlendirme Kuralı](/configuration/route/rule/), [DNS Kuralı](/configuration/dns/rule/), [Kural Seti](/configuration/rule-set/), [Kaynak Biçimi](/configuration/rule-set/source-format/) ve [Başlıksız Kural](/configuration/rule-set/headless-rule/) bölümlerine bakın.

GEO kaynaklarını taşımak için [GeoIP’yi kural setlerine geçirme](/migration/#geoipyi-kural-setlerine-geçirme-migrate-geoip-to-rule-sets) ve [Geosite’ı kural setlerine geçirme](/migration/#geositeı-kural-setlerine-geçirme-migrate-geosite-to-rule-sets) bölümlerine bakın.

**3**:

Yeni komutlar GeoIP, Geosite ve kural seti kaynaklarını yönetir ve GEO kaynaklarını kural setlerine taşımanıza yardımcı olur.

**4**:

Yönlendirme kurallarındaki, DNS kurallarındaki ve yeni başlıksız kurallardaki mantıksal kurallar artık iç içe kullanılabilir.

### 1.7.0

* Düzeltmeler ve iyileştirmeler

1.6 sürümünden bu yana yapılan önemli değişiklikler

* Gelen TUN bağlantısına [rotaları hariç tutma desteği](/configuration/inbound/tun/) eklendi
* [Gelen bağlantı dinleme seçeneklerine](/configuration/shared/listen/) `udp_disable_domain_unmapping` eklendi **1**
* [HTTPUpgrade V2Ray taşıma katmanı](/configuration/shared/v2ray-transport/#httpupgrade) desteği eklendi **2**
* Çoklama ve UoT sunucusu gelen bağlantılara taşındı **3**
* Çoklama için TCP Brutal desteği eklendi **4**
* `wifi_ssid` ve `wifi_bssid` yönlendirme ve DNS kuralları eklendi **5**
* quic-go, v0.40.0 sürümüne güncellendi
* gVisor, 20231113.0 sürümüne güncellendi

**1**:

Etkinleştirildiğinde bir alan adına gönderilen UDP vekil sunucu isteklerine verilen yanıtta eşlenen alan adı yerine paketin özgün adresi gönderilir.

Bu seçenek, adres olarak alan adı içeren UDP paketlerini almayı desteklemeyen Surge gibi istemcilerle uyumluluk sağlar.

**2**:

V2Ray 5.10.0 sürümünde kullanıma sunuldu.

Yeni HTTPUpgrade taşıma katmanı WebSocket’ten daha yüksek performans sunar ve CDN’lerin amacı dışında kullanılmasına daha elverişlidir.

**3**:

1.7.0 sürümünden itibaren çoklama desteği varsayılan olarak etkin değildir. Gelen bağlantı seçeneklerinde açıkça etkinleştirilmesi gerekir.

**4**

Hysteria’nın Brutal tıkanıklık denetimi algoritmasının TCP uygulamasıdır. Linux sunucusuna bir çekirdek modülü yüklenmesi gerekir. Ayrıntılar için [TCP Brutal](/configuration/shared/tcp-brutal/) bölümüne bakın.

**5**:

Yalnızca Android ve Apple platformlarındaki grafik arayüzlü istemcilerde desteklenir.

#### 1.7.0-rc.3

* Düzeltmeler ve iyileştirmeler

#### 1.6.7

* macOS’te bağımsız grafik arayüzlü istemciye sistem genişletmesini kaldırma düğmesi eklendi
* Gelen TUIC/Hysteria2 bağlantılarında eksik olan UDP kullanıcı bağlamı düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.7.0-rc.2

* Gelen TUIC/Hysteria2 bağlantılarında eksik olan UDP kullanıcı bağlamı düzeltildi
* macOS’te bağımsız grafik arayüzlü istemciye sistem genişletmesini kaldırma düğmesi eklendi

#### 1.6.6

* Düzeltmeler ve iyileştirmeler

#### 1.7.0-rc.1

* Düzeltmeler ve iyileştirmeler

#### 1.7.0-beta.5

* gVisor, 20231113.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.7.0-beta.4

* `wifi_ssid` ve `wifi_bssid` yönlendirme ve DNS kuralları eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yalnızca Android ve Apple platformlarındaki grafik arayüzlü istemcilerde desteklenir.

#### 1.7.0-beta.3

* Sıfır değerli TTL’nin yanlışlıkla yeniden ayarlanması düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.6.5

* Gelen TUIC bağlantısında kimlik doğrulama başarısız olduğunda oluşan çökme giderildi
* Düzeltmeler ve iyileştirmeler

#### 1.7.0-beta.2

* Gelen TUIC bağlantısında kimlik doğrulama başarısız olduğunda oluşan çökme giderildi
* quic-go, v0.40.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.6.4

* Düzeltmeler ve iyileştirmeler

#### 1.7.0-beta.1

* Düzeltmeler ve iyileştirmeler

#### 1.6.3

* iOS ve Android’de otomatik profil güncelleme düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.7.0-alpha.11

* iOS ve Android’de otomatik profil güncelleme düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.7.0-alpha.10

* tcp-brutal’ın TLS ile çalışmaması düzeltildi
* Android istemcisinin bazı durumlarda kapanmaması düzeltildi
* Düzeltmeler ve iyileştirmeler

#### 1.6.2

* Düzeltmeler ve iyileştirmeler

#### 1.6.1

* [Android istemcimiz](/clients/android/) artık Google Play Store’da ▶️
* Düzeltmeler ve iyileştirmeler

#### 1.7.0-alpha.6

* Düzeltmeler ve iyileştirmeler

#### 1.7.0-alpha.4

* Çoklama ve UoT sunucusu gelen bağlantılara taşındı **1**
* Çoklama için TCP Brutal desteği eklendi **2**

**1**:

1.7.0 sürümünden itibaren çoklama desteği varsayılan olarak etkin değildir. Gelen bağlantı seçeneklerinde açıkça etkinleştirilmesi gerekir.

**2**

Hysteria’nın Brutal tıkanıklık denetimi algoritmasının TCP uygulamasıdır. Linux sunucusuna bir çekirdek modülü yüklenmesi gerekir. Ayrıntılar için [TCP Brutal](/configuration/shared/tcp-brutal/) bölümüne bakın.

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray taşıma katmanı](/configuration/shared/v2ray-transport/#httpupgrade) desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

V2Ray 5.10.0 sürümünde kullanıma sunuldu.

Yeni HTTPUpgrade taşıma katmanı WebSocket’ten daha yüksek performans sunar ve CDN’lerin amacı dışında kullanılmasına daha elverişlidir.

### 1.6.0

* Düzeltmeler ve iyileştirmeler

1.5 sürümünden bu yana yapılan önemli değişiklikler

* [Apple tvOS istemcimiz](/clients/apple/) artık App Store’da 🍎
* TUIC ve Hysteria2 için BBR tıkanıklık denetimi güncellendi **1**
* Hysteria2 için Brutal tıkanıklık denetimi güncellendi
* Hysteria2’ye `brutal_debug` seçeneği eklendi
* Eski Hysteria protokolü güncellendi **2**
* Kendinden imzalı TLS anahtar çifti oluşturma komutu eklendi
* Kararlaştırıldığı üzere [Kullanımdan Kaldırılan Özellikler](/deprecated/) kaldırıldı

**1**:

Go dilindeki mevcut BBR tıkanıklık denetimi uygulamalarının hiçbiri incelemeden veya birim testlerinden geçmedi. Bu güncelleme eski uygulamadaki çoklu gönderim hatalarını gidermeyi amaçlıyor ve yeni sorunlara yol açabilir.

**2**

Özgün protokolün yazarıyla yapılan görüşmeler sonucunda eski protokolün (Hysteria 1) Brutal tıkanıklık denetimi ve QUIC protokolü parametreleri Hysteria 2 ile tutarlı olacak şekilde güncellendi

#### 1.7.0-alpha.2

* 1.7.0-alpha.1 sürümünde ortaya çıkan hatalar düzeltildi

#### 1.7.0-alpha.1

* Gelen TUN bağlantısına [rotaları hariç tutma desteği](/configuration/inbound/tun/) eklendi
* [Gelen bağlantı dinleme seçeneklerine](/configuration/shared/listen/) `udp_disable_domain_unmapping` eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Etkinleştirildiğinde bir alan adına gönderilen UDP vekil sunucu isteklerine verilen yanıtta eşlenen alan adı yerine paketin özgün adresi gönderilir.

Bu seçenek, adres olarak alan adı içeren UDP paketlerini almayı desteklemeyen Surge gibi istemcilerle uyumluluk sağlar.

#### 1.5.5

* Linux’ta IPv6 için `auto_route` düzeltildi **1**
* Eski Windows ve macOS sistemleri için uyumlu derlemeler eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

`auto_route` etkin ve `strict_route` devre dışıyken artık aygıta dış IPv6 adreslerinden ulaşılabilir.

**2**:

Windows 7, 8, Server 2008, Server 2012 ve macOS 10.13 High Sierra ile 10.14 Mojave üzerinde çalışan son Go sürümü olan Go 1.20 ile derlendi.

#### 1.6.0-rc.4

* Düzeltmeler ve iyileştirmeler

#### 1.6.0-rc.1

* Eski Windows ve macOS sistemleri için uyumlu derlemeler eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Windows 7, 8, Server 2008, Server 2012 ve macOS 10.13 High Sierra ile 10.14 Mojave üzerinde çalışan son Go sürümü olan Go 1.20 ile derlendi.

#### 1.6.0-beta.4

* Linux’ta IPv6 için `auto_route` düzeltildi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

`auto_route` etkin ve `strict_route` devre dışıyken artık aygıta dış IPv6 adreslerinden ulaşılabilir.

#### 1.5.4

* arm32 aygıtlarda Clash önbelleğinden kaynaklanan çökme giderildi
* Düzeltmeler ve iyileştirmeler

#### 1.6.0-beta.3

* Eski Hysteria protokolü güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**

Özgün protokolün yazarıyla yapılan görüşmeler sonucunda eski protokolün (Hysteria 1) Brutal tıkanıklık denetimi ve QUIC protokolü parametreleri Hysteria 2 ile tutarlı olacak şekilde güncellendi

#### 1.6.0-beta.2

* Kendinden imzalı TLS anahtar çifti oluşturma komutu eklendi
* Hysteria2 için Brutal tıkanıklık denetimi güncellendi
* arm32 aygıtlarda Clash önbelleğinden kaynaklanan çökme giderildi
* golang.org/x/net, v0.17.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.6.0-beta.3

* Eski Hysteria protokolü güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**

Özgün protokolün yazarıyla yapılan görüşmeler sonucunda eski protokolün (Hysteria 1) Brutal tıkanıklık denetimi ve QUIC protokolü parametreleri Hysteria 2 ile tutarlı olacak şekilde güncellendi

#### 1.6.0-beta.2

* Kendinden imzalı TLS anahtar çifti oluşturma komutu eklendi
* Hysteria2 için Brutal tıkanıklık denetimi güncellendi
* arm32 aygıtlarda Clash önbelleğinden kaynaklanan çökme giderildi
* golang.org/x/net, v0.17.0 sürümüne güncellendi
* Düzeltmeler ve iyileştirmeler

#### 1.5.3

* Android 14 ile uyumluluk sorunları giderildi
* Düzeltmeler ve iyileştirmeler

#### 1.6.0-beta.1

* Düzeltmeler ve iyileştirmeler

#### 1.6.0-alpha.5

* Android 14 ile uyumluluk sorunları giderildi
* TUIC ve Hysteria2 için BBR tıkanıklık denetimi güncellendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Go dilindeki mevcut BBR tıkanıklık denetimi uygulamalarının hiçbiri incelemeden veya birim testlerinden geçmedi. Bu güncelleme 1.6.0-alpha.1 sürümüyle gelen yeni uygulamadaki bir bellek sızıntısını gidermeyi amaçlıyor ve yeni sorunlara yol açabilir.

#### 1.6.0-alpha.4

* Hysteria2’ye `brutal_debug` seçeneği eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.5.2

* [Apple tvOS istemcimiz](/clients/apple/) artık App Store’da 🍎
* Düzeltmeler ve iyileştirmeler

#### 1.6.0-alpha.3

* Düzeltmeler ve iyileştirmeler

#### 1.6.0-alpha.2

* Düzeltmeler ve iyileştirmeler

#### 1.5.1

* Düzeltmeler ve iyileştirmeler

#### 1.6.0-alpha.1

* TUIC ve Hysteria2 için BBR tıkanıklık denetimi güncellendi **1**
* quic-go, v0.39.0 sürümüne güncellendi
* gVisor, 20230814.0 sürümüne güncellendi
* Kararlaştırıldığı üzere [Kullanımdan Kaldırılan Özellikler](/deprecated/) kaldırıldı
* Düzeltmeler ve iyileştirmeler

**1**:

Go dilindeki mevcut BBR tıkanıklık denetimi uygulamalarının hiçbiri incelemeden veya birim testlerinden geçmedi. Bu güncelleme eski uygulamadaki çoklu gönderim hatalarını gidermeyi amaçlıyor ve yeni sorunlara yol açabilir.

### 1.5.0

* Düzeltmeler ve iyileştirmeler

1.4 sürümünden bu yana yapılan önemli değişiklikler

* TLS için [ECH sunucusu](/configuration/shared/tls/) desteği eklendi
* TLS ECH istemci yapılandırması iyileştirildi
* TLS ECH anahtar çifti oluşturucu eklendi **1**
* QUIC tabanlı protokollere TLS ECH desteği eklendi **2**
* Gelen HTTP bağlantısındaki `set_system_proxy` seçeneğine KDE desteği eklendi
* Hysteria2 protokolü desteği eklendi **3**
* `Selector` ve `URLTest` türündeki giden bağlantılara `interrupt_exist_connections` seçeneği eklendi **4**
* ACME TLS sertifika düzenleyicisine DNS01 doğrulama desteği eklendi **5**
* `merge` komutu eklendi **6**
* [Kullanımdan Kaldırılan Özellikler](/deprecated/) işaretlendi

**1**:

`sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]` komutu

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC` ve `V2ray QUIC transport` dâhil tüm gelen ve giden bağlantılar desteklenir.

**3**:

[Gelen Hysteria2 bağlantısı](/configuration/inbound/hysteria2/) ve [Giden Hysteria2 bağlantısı](/configuration/outbound/hysteria2/) bölümlerine bakın

Protokolün açıklaması için [https://v2.hysteria.network](https://v2.hysteria.network) adresine bakın

**4**:

Seçilen giden bağlantı değiştiğinde mevcut bağlantıları keser.

Bu ayar yalnızca gelen bağlantıları etkiler. Dâhilî bağlantılar her zaman kesilir.

**5**:

Yalnızca `Alibaba Cloud DNS` ve `Cloudflare` desteklenir. [ACME Alanları](/configuration/shared/tls#acme-alanları-acme-fields) ve [DNS01 Doğrulama Alanları](/configuration/shared/dns01_challenge/) bölümlerine bakın.

**6**:

Bu komut ayrıca yapılandırma dosyasındaki yolların işaret ettiği TLS sertifikaları veya SSH özel anahtarları gibi kaynakları ayrıştırır ve bunları doğrudan yapılandırmaya gömer.

#### 1.5.0-rc.6

* Düzeltmeler ve iyileştirmeler

#### 1.4.6

* Düzeltmeler ve iyileştirmeler

#### 1.5.0-rc.5

* Gelen SOCKS5 bağlantısında hatalı kimlik doğrulamadan kaynaklanan bir güvenlik açığı giderildi
* Düzeltmeler ve iyileştirmeler

**Güvenlik Duyurusu**

Bu güncelleme, sing-box’ın gelen SOCKS bağlantısında hatalı kimlik doğrulamadan kaynaklanan bir güvenlik açığını giderir. Bu açık, bir saldırganın özel istekler hazırlayarak kullanıcı kimlik doğrulamasını atlamasına olanak tanır. Kullanıcı kimlik doğrulaması kullanan SOCKS sunucularını güvenli olmayan bir ortamda erişime açan tüm kullanıcıların hemen güncelleme yapması önerilir.

#### 1.4.5

* Gelen SOCKS5 bağlantısında hatalı kimlik doğrulamadan kaynaklanan bir güvenlik açığı giderildi
* Düzeltmeler ve iyileştirmeler

**Güvenlik Duyurusu**

Bu güncelleme, sing-box’ın gelen SOCKS bağlantısında hatalı kimlik doğrulamadan kaynaklanan bir güvenlik açığını giderir. Bu açık, bir saldırganın özel istekler hazırlayarak kullanıcı kimlik doğrulamasını atlamasına olanak tanır. Kullanıcı kimlik doğrulaması kullanan SOCKS sunucularını güvenli olmayan bir ortamda erişime açan tüm kullanıcıların hemen güncelleme yapması önerilir.

#### 1.5.0-rc.3

* Düzeltmeler ve iyileştirmeler

#### 1.5.0-beta.12

* `merge` komutu eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Bu komut ayrıca yapılandırma dosyasındaki yolların işaret ettiği TLS sertifikaları veya SSH özel anahtarları gibi kaynakları ayrıştırır ve bunları doğrudan yapılandırmaya gömer.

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

* ACME TLS sertifika düzenleyicisine DNS01 doğrulama desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Yalnızca `Alibaba Cloud DNS` ve `Cloudflare` desteklenir. [ACME Alanları](/configuration/shared/tls#acme-alanları-acme-fields) ve [DNS01 Doğrulama Alanları](/configuration/shared/dns01_challenge/) bölümlerine bakın.

#### 1.5.0-beta.10

* `Selector` ve `URLTest` türündeki giden bağlantılara `interrupt_exist_connections` seçeneği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Seçilen giden bağlantı değiştiğinde mevcut bağlantıları keser.

Bu ayar yalnızca gelen bağlantıları etkiler. Dâhilî bağlantılar her zaman kesilir.

#### 1.4.3

* Düzeltmeler ve iyileştirmeler

#### 1.5.0-beta.8

* Düzeltmeler ve iyileştirmeler

#### 1.4.2

* Düzeltmeler ve iyileştirmeler

#### 1.5.0-beta.6

* Resmî Hysteria2 sunucusu ve istemcisiyle uyumluluk sorunları giderildi
* Düzeltmeler ve iyileştirmeler
* [Kullanımdan kaldırılan özellikler](/deprecated/) işaretlendi

#### 1.5.0-beta.3

* Düzeltmeler ve iyileştirmeler
* Hysteria2 belgeleri güncellendi **1**

**1**:

`fastOpen=false` kullanıldığında veya UDP MTU değeri 1200 ya da üzeri olduğunda resmî Hysteria2 sunucusu ve istemcisiyle yaşanan uyumluluk sorunları hakkında notlar eklendi.

#### 1.5.0-beta.2

* Hysteria2 protokolü desteği eklendi **1**
* Düzeltmeler ve iyileştirmeler

**1**:

[Gelen Hysteria2 bağlantısı](/configuration/inbound/hysteria2/) ve [Giden Hysteria2 bağlantısı](/configuration/outbound/hysteria2/) bölümlerine bakın

Protokolün açıklaması için [https://v2.hysteria.network](https://v2.hysteria.network) adresine bakın

#### 1.5.0-beta.1

* TLS için [ECH sunucusu](/configuration/shared/tls/) desteği eklendi
* TLS ECH istemci yapılandırması iyileştirildi
* TLS ECH anahtar çifti oluşturucu eklendi **1**
* QUIC tabanlı protokollere TLS ECH desteği eklendi **2**
* Gelen HTTP bağlantısındaki `set_system_proxy` seçeneğine KDE desteği eklendi

**1**:

`sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]` komutu

**2**:

`Naiveproxy`, `Hysteria`, `TUIC` ve `V2ray QUIC transport` dâhil tüm gelen ve giden bağlantılar desteklenir.

#### 1.4.1

* Düzeltmeler ve iyileştirmeler

### 1.4.0

* Hatalar düzeltildi ve bağımlılıklar güncellendi

1.3 sürümünden bu yana yapılan önemli değişiklikler

* TUIC desteği eklendi **1**
* TUIC istemcisine `udp_over_stream` seçeneği eklendi **2**
* MultiPath TCP desteği eklendi **3**
* Gelen TUN bağlantısına `include_interface` ve `exclude_interface` seçenekleri eklendi
* Ağ bağlantısı olmadığında veya aygıt boştayken yinelenen görevler duraklatılıyor
* Android ve Apple platformlarındaki istemciler iyileştirildi

*1*:

[Gelen TUIC bağlantısı](/configuration/inbound/tuic/) ve [Giden TUIC bağlantısı](/configuration/outbound/tuic/) bölümlerine bakın

**2**:

Bu, [TCP üzerinden UDP protokolünün](/configuration/shared/udp-over-tcp/) TUIC’e uyarlanmış sürümüdür. TUIC’te bulunmayan, QUIC akışına dayalı bir UDP aktarma modu sunmak için tasarlanmıştır. Ek bir protokol olduğundan sunucu olarak sing-box veya protokolle uyumlu başka bir program kullanmanız gerekir.

Bu mod normal UDP vekil sunucu kullanımında yarar sağlamaz. Yalnızca akış hâlindeki UDP trafiğini (temelde QUIC akışlarını) aktarmak için kullanılmalıdır.

*3*:

sing-box’ın Go 1.21 ile derlenmesi gerekir.

#### 1.4.0-rc.3

* Düzeltmeler ve iyileştirmeler

#### 1.4.0-rc.2

* Düzeltmeler ve iyileştirmeler

#### 1.4.0-rc.1

* TUIC UDP düzeltildi

#### 1.4.0-beta.6

* TUIC istemcisine `udp_over_stream` seçeneği eklendi **1**
* Gelen TUN bağlantısına `include_interface` ve `exclude_interface` seçenekleri eklendi
* Düzeltmeler ve iyileştirmeler

**1**:

Bu, [TCP üzerinden UDP protokolünün](/configuration/shared/udp-over-tcp/) TUIC’e uyarlanmış sürümüdür. TUIC’te bulunmayan, QUIC akışına dayalı bir UDP aktarma modu sunmak için tasarlanmıştır. Ek bir protokol olduğundan sunucu olarak sing-box veya protokolle uyumlu başka bir program kullanmanız gerekir.

Bu mod normal UDP vekil sunucu kullanımında yarar sağlamaz. Yalnızca akış hâlindeki UDP trafiğini (temelde QUIC akışlarını) aktarmak için kullanılmalıdır.

#### 1.4.0-beta.5

* Düzeltmeler ve iyileştirmeler

#### 1.4.0-beta.4

* Grafik arayüzlü istemcilerde grupların genişletilmiş durumu artık kaydediliyor
* Düzeltmeler ve iyileştirmeler

#### 1.4.0-beta.3

* Düzeltmeler ve iyileştirmeler

#### 1.4.0-beta.2

* MultiPath TCP desteği eklendi **1**
* Üst projedeki değişiklikler nedeniyle Go 1.18 ve 1.19 için QUIC desteği kaldırıldı
* Düzeltmeler ve iyileştirmeler

*1*:

sing-box’ın Go 1.21 ile derlenmesi gerekir.

#### 1.4.0-beta.1

* TUIC desteği eklendi **1**
* Ağ bağlantısı olmadığında veya aygıt boştayken yinelenen görevler duraklatılıyor
* Düzeltmeler ve iyileştirmeler

*1*:

[Gelen TUIC bağlantısı](/configuration/inbound/tuic/) ve [Giden TUIC bağlantısı](/configuration/outbound/tuic/) bölümlerine bakın

#### 1.3.6

* Düzeltmeler ve iyileştirmeler

#### 1.3.5

* Düzeltmeler ve iyileştirmeler
* [Apple tvOS](/clients/apple/) istemci uygulamalarımız kullanıma sunuldu **1**
* Android istemcisine uygulama başına vekil sunucu ve uygulama yükleme veya güncellemeyle tetikleme desteği eklendi
* Android, iOS ve macOS istemcilerine profil paylaşma desteği eklendi

**1**:

tvOS 17 gereksinimi nedeniyle uygulama şimdilik App Store’a gönderilemiyor ve yalnızca TestFlight üzerinden indirilebiliyor.

#### 1.3.4

* Düzeltmeler ve iyileştirmeler
* Artık [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)’dayız ve her zaman ücretsiziz! Daha sıkı ve yavaş ilerleyen inceleme süreci nedeniyle mağaza sürümlerinin yayımlanması gecikecek.
* macOS istemcisinin bağımsız bir sürümünü hazırladık (özgün uygulama genişletmesi App Store üzerinden dağıtıma bağlı). Bu sürümü yayın dosyalarından SFM-version-universal.zip adıyla indirebilirsiniz.

#### 1.3.3

* Düzeltmeler ve iyileştirmeler

#### 1.3.1-rc.1

* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3.1-beta.3

* [Yeni iOS](/clients/apple/) ve [macOS](/clients/apple/) istemci uygulamalarımız kullanıma sunuldu **1**
* Düzeltmeler ve iyileştirmeler

**1**:

Eski TestFlight bağlantısı ve uygulaması artık geçerli değil.

#### 1.3.1-beta.2

* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3.1-beta.1

* Düzeltmeler ve iyileştirmeler

### 1.3.0

* Hatalar düzeltildi ve bağımlılıklar güncellendi

1.2 sürümünden bu yana yapılan önemli değişiklikler

* [FakeIP](/configuration/dns/fakeip/) desteği eklendi **1**
* Çoklama iyileştirildi **2**
* [DNS ters eşleme](/configuration/dns#reverse_mapping) desteği eklendi
* `rewrite_ttl` DNS kuralı eylemi eklendi
* Clash API’ye `store_fakeip` seçeneği eklendi
* Giden [WireGuard](/configuration/outbound/wireguard#peers) bağlantısına birden çok eş desteği eklendi
* Geri döngü algılama desteği eklendi
* Clash API’ye Clash.Meta API uyumluluğu eklendi
* Belirtilen Clash `external_ui` dizini boşsa varsayılan olarak Yacd-meta indiriliyor
* Giden HTTP bağlantısına yol ve üst bilgi seçenekleri eklendi
* Ağ değişikliklerinden sonra URLTest denetimi yineleniyor
* iOS’te `system` TUN yığını düzeltildi
* Android ve iOS’te ağ izleyicisi düzeltildi
* VLESS ve XUDP protokolleri güncellendi
* splice’ın Clash API gibi trafik istatistiği sistemleriyle çalışması sağlandı
* Boştaki bağlantıların bellek kullanımı önemli ölçüde azaltıldı
* DNS önbelleğe alma işlemi iyileştirildi
* DNS’e `independent_cache` [seçeneği](/configuration/dns#independent_cache) eklendi
* Shadowsocks istemcisi yeniden yazıldı
* Giden VLESS bağlantısına çoklama desteği eklendi
* Sistem TUN yığınının çalışması için Windows güvenlik duvarı kuralları otomatik olarak ekleniyor
* ShadowTLS istemcisinde TLS 1.2 desteği düzeltildi
* Clash önbellek dosyasına `cache_id` [seçeneği](/configuration/experimental/cache-file/#cache_id) eklendi
* Android’de `local` DNS taşıma katmanı düzeltildi

*1*:

Daha fazla bilgi için [Sık Sorulan Sorular](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) bölümüne bakın.

*2*:

Yeni `h2mux` çoklama protokolü ve `padding` çoklama seçeneği eklendi. [Çoklama](/configuration/shared/multiplex/) bölümüne bakın.

#### 1.3-rc2

* Android’de `local` DNS taşıma katmanı düzeltildi
* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3-rc1

* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3-beta14

* Düzeltmeler ve iyileştirmeler

#### 1.3-beta13

* FakeIP alan adlarının çözümlenmesi düzeltildi  **1**
* L3 yönlendirme kullanımdan kaldırıldı
* Hatalar düzeltildi ve bağımlılıklar güncellendi

**1**:

Bağlantının hedef adresi fakeip üzerinden alındıysa sunucu türü fakeip olan DNS kuralları atlanır.

#### 1.3-beta12

* Sistem TUN yığınının çalışması için Windows güvenlik duvarı kuralları otomatik olarak ekleniyor
* ShadowTLS istemcisinde TLS 1.2 desteği düzeltildi
* Clash önbellek dosyasına `cache_id` [seçeneği](/configuration/experimental/cache-file/#cache_id) eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.3-beta11

* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3-beta10

* Doğrudan kopyalama iyileştirildi **1**
* DNS önbelleğe alma işlemi iyileştirildi
* DNS’e `independent_cache` [seçeneği](/configuration/dns#independent_cache) eklendi
* Shadowsocks istemcisi yeniden yazıldı **2**
* Giden VLESS bağlantısına çoklama desteği eklendi
* WireGuard gVisor TCP bağlantılarında TCP bağlantısını etkin tutma ayarlandı
* Düzeltmeler ve iyileştirmeler

**1**:

* splice’ın Clash API gibi trafik istatistiği sistemleriyle çalışması sağlandı
* Boştaki bağlantıların bellek kullanımı önemli ölçüde azaltıldı

**2**:

Performans artırıldı ve bellek kullanımı azaltıldı.

#### 1.3-beta9

* Çoklama iyileştirildi **1**
* Düzeltmeler ve iyileştirmeler

*1*:

Yeni `h2mux` çoklama protokolü ve `padding` çoklama seçeneği eklendi. [Çoklama](/configuration/shared/multiplex/) bölümüne bakın.

#### 1.2.6

* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3-beta8

* iOS’te `system` TUN yığını düzeltildi
* Android ve iOS’te ağ izleyicisi düzeltildi
* VLESS ve XUDP protokolleri güncellendi **1**
* Düzeltmeler ve iyileştirmeler

*1*:

Bu güncelleme, vision akışı etkinleştirildiğinde VLESS’te XUDP için geriye dönük uyumluluğu bozar.

#### 1.3-beta7

* Giden HTTP bağlantısına `path` ve `headers` seçenekleri eklendi
* Eski Shadowsocks AEAD gelen bağlantısına çoklu kullanıcı desteği eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.2.4

* Düzeltmeler ve iyileştirmeler

#### 1.3-beta6

* WireGuard’ın yeniden bağlanması düzeltildi
* Ağ değişikliklerinden sonra URLTest denetimi yineleniyor
* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3-beta5

* Clash API’ye Clash.Meta API uyumluluğu eklendi
* Belirtilen Clash `external_ui` dizini boşsa varsayılan olarak Yacd-meta indiriliyor
* Giden HTTP bağlantısına yol ve üst bilgi seçenekleri eklendi
* Düzeltmeler ve iyileştirmeler

#### 1.3-beta4

* Hatalar düzeltildi

#### 1.3-beta2

* Belirtilen Clash `external_ui` dizini boşsa clash-dashboard indiriliyor
* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.3-beta1

* [DNS ters eşleme](/configuration/dns#reverse_mapping) desteği eklendi
* [L3 yönlendirme](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) desteği eklendi **1**
* `rewrite_ttl` DNS kuralı eylemi eklendi
* [FakeIP](/configuration/dns/fakeip/) desteği eklendi **2**
* Clash API’ye `store_fakeip` seçeneği eklendi
* Giden [WireGuard](/configuration/outbound/wireguard#peers) bağlantısına birden çok eş desteği eklendi
* Geri döngü algılama desteği eklendi

*1*:

Şu anda [bağlantıları doğrudan WireGuard’a yönlendirmek](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) veya IP katmanında engellemek için kullanılabilir.

*2*:

Daha fazla bilgi için [Sık Sorulan Sorular](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) bölümüne bakın.

#### 1.2.3

* [Yeni Android istemci uygulamamız](/clients/android/) kullanıma sunuldu
* Hedefi alan adı olan UDP trafiği için NAT iyileştirildi
* Reality protokolü güncellendi
* DNS yanıtlarında TTL hesaplaması düzeltildi
* V2Ray HTTP taşıma katmanının uyumluluk sorunu giderildi
* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.2.2

* DNS kurallarında `any` giden bağlantısına izin verildi **1**
* Hatalar düzeltildi ve bağımlılıklar güncellendi

*1*:

Artık tüm sunucu alan adlarını `domain` kuralına girmek yerine sunucu adresi sorgularını eşleştirmek için `any` giden bağlantı kuralını kullanabilirsiniz.

#### 1.2.1

* V2Ray’in HTTP taşıma katmanı isteklerinde varsayılan ana makine adının eksik olması düzeltildi
* macOS’te TUN başlatılırken ve kapatılırken DNS önbelleği temizleniyor
* TUN’un DNS sorgularını yakalama özelliğinin systemd-resolved ile uyumluluk sorunu giderildi

### 1.2.0

* Hatalar düzeltildi ve bağımlılıklar güncellendi

1.1 sürümünden bu yana yapılan önemli değişiklikler

* [Yeni iOS istemci uygulamamız](/clients/apple/) kullanıma sunuldu
* [TCP üzerinden UDP protokolünün 2. sürümü](/configuration/shared/udp-over-tcp/) kullanıma sunuldu
* Gelen TUN bağlantısına [platform seçenekleri](/configuration/inbound/tun#platform) eklendi
* [ShadowTLS protokolünün 3. sürümü](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) eklendi
* [VLESS sunucusu](/configuration/inbound/vless/) ve [vision](/configuration/outbound/vless#flow) desteği eklendi
* [Reality TLS](/configuration/shared/tls/) desteği eklendi
* [NTP hizmeti](/configuration/ntp/) eklendi
* [DHCP DNS sunucusu](/configuration/dns/server/) desteği eklendi
* SSH için [ana makine anahtarı doğrulama](/configuration/outbound/ssh/) desteği eklendi
* [query_type](/configuration/dns/rule/) DNS kuralı öğesi eklendi
* V2Ray taşıma katmanına yedek bağlantı desteği eklendi
* HTTP tabanlı V2Ray taşıma katmanlarına özel TLS sunucusu desteği eklendi
* HTTP tabanlı V2Ray taşıma katmanlarına durum denetimi desteği eklendi
* Birden çok yapılandırma desteği eklendi

#### 1.2-rc1

* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.2-beta10

* Birden çok yapılandırma desteği eklendi **1**
* Hatalar düzeltildi ve bağımlılıklar güncellendi

*1*:

Artık `--config` veya `-c` parametresini birden çok kez belirtebilir ya da bir dizindeki tüm yapılandırma dosyalarını yüklemek için yeni `--config-directory` veya `-C` parametresini kullanabilirsiniz.

Yüklenen yapılandırma dosyaları ada göre sıralanır. Birleştirme sırasını belirlemek istiyorsanız dosya adının başına bir sayı ekleyin.

#### 1.1.7

* VMess sunucusunun kararlılığı iyileştirildi
* Windows’ta `auto_detect_interface` seçeneğinin varsayılan arayüzü yanlış belirlemesi düzeltildi
* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.2-beta9

* [TCP üzerinden UDP protokolünün 2. sürümü](/configuration/shared/udp-over-tcp/) kullanıma sunuldu
* HTTP tabanlı V2Ray taşıma katmanlarına durum denetimi desteği eklendi
* Reality TLS yapılandırmasındaki short_id uzunluk sınırı kaldırıldı
* Hatalar düzeltildi ve bağımlılıklar güncellendi

#### 1.2-beta8

* Reality ve uTLS kitaplıkları güncellendi
* Windows’ta `auto_detect_interface` seçeneğinin varsayılan arayüzü yanlış belirlemesi düzeltildi

#### 1.2-beta7

* VLESS’in vision alt protokolüyle Xray-core istemcisi arasındaki uyumluluk sorunu giderildi
* VMess sunucusunun kararlılığı iyileştirildi

#### 1.2-beta6

* [Yeni iOS istemci uygulamamız](/clients/apple/) kullanıma sunuldu
* Gelen TUN bağlantısına [platform seçenekleri](/configuration/inbound/tun#platform) eklendi
* HTTP tabanlı V2Ray taşıma katmanlarına özel TLS sunucusu desteği eklendi
* generate komutları eklendi
* VLESS’te XUDP varsayılan olarak etkinleştirildi
* Reality sunucusu güncellendi
* vision protokolü güncellendi
* [VLESS sunucusunda kullanıcı akışı](/configuration/inbound/vless#usersflow) düzeltildi
* Hata düzeltmeleri
* Bağımlılıklar güncellendi

#### 1.2-beta5

* [VLESS sunucusu](/configuration/inbound/vless/) ve [vision](/configuration/outbound/vless#flow) desteği eklendi
* [Reality TLS](/configuration/shared/tls/) desteği eklendi
* Özel adres eşleştirmesi düzeltildi

#### 1.1.6

* VMess isteği iyileştirildi
* Linux’ta IPv6 yeniden yönlendirmesi düzeltildi
* GeoIP private eşleştirmesi düzeltildi
* Hysteria UDP iletilerinin ayrıştırılması düzeltildi
* SOCKS bağlantı yanıtı düzeltildi
* Taşıma katmanı etkinse VMess üst bilgi koruması devre dışı bırakılıyor
* QUIC v2 sürüm numarası ve başlangıç tuzu güncellendi

#### 1.2-beta4

* [NTP hizmeti](/configuration/ntp/) eklendi
* ShadowTLS’ye birden çok sunucu adı ve çoklu kullanıcı desteği eklendi
* ShadowTLS v3’e katı mod desteği eklendi
* ShadowTLS v3’e uTLS desteği eklendi

#### 1.2-beta3

* QUIC v2 sürüm numarası ve başlangıç tuzu güncellendi
* ShadowTLS v3 uygulaması düzeltildi

#### 1.2-beta2

* [ShadowTLS protokolünün 3. sürümü](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) eklendi
* V2Ray taşıma katmanına yedek bağlantı desteği eklendi
* Hysteria UDP iletilerinin ayrıştırılması düzeltildi
* SOCKS bağlantı yanıtı düzeltildi
* Taşıma katmanı etkinse VMess üst bilgi koruması devre dışı bırakılıyor

#### 1.2-beta1

* [DHCP DNS sunucusu](/configuration/dns/server/) desteği eklendi
* SSH için [ana makine anahtarı doğrulama](/configuration/outbound/ssh/) desteği eklendi
* [query_type](/configuration/dns/rule/) DNS kuralı öğesi eklendi
* V2Ray [kullanıcı istatistikleri](/configuration/experimental/v2ray-api/#statsusers) API’si eklendi
* Yeni Clash DNS sorgu API’si eklendi
* VMess isteği iyileştirildi
* Linux’ta IPv6 yeniden yönlendirmesi düzeltildi
* GeoIP private eşleştirmesi düzeltildi

#### 1.1.5

* Go 1.20 desteği eklendi
* Gelen bağlantılarda varsayılan DF değeri düzeltildi
* Gelen Naive bağlantısında auth_user yönlendirmesi düzeltildi
* gRPC lite üst bilgisi düzeltildi
* Yönlendirme kurallarında alan adlarının büyük ve küçük harf ayrımı göz ardı ediliyor

#### 1.1.4

* DNS günlüğü düzeltildi
* Kapatılmış h2 bağlantısına yazma sorunu giderildi
* Yalın IPv6 adresinden UDP DNS taşıma katmanı oluşturma işlemi düzeltildi

#### 1.1.2

* HTTP vekil sunucusunda kimlik doğrulama düzeltildi
* Akış tabanlı paket bağlantısından kullanıcı bilgisinin alınması düzeltildi
* DNS yanıtının TTL değeri düzeltildi
* Paket bağlantısını geçersiz kılma işlemi düzeltildi
* Sistem vekil sunucusunun istisna listesinin üzerine yazılması önlendi
* DNS günlüğü iyileştirildi

#### 1.1.1

* ACME yapılandırması düzeltildi
* VMess paket bağlantısı düzeltildi
* quic-go’nun DF ayarlama hatası bastırıldı

#### 1.1

* Clash önbelleğinin kapatılması düzeltildi

1.0 sürümünden bu yana yapılan önemli değişiklikler

* Android VpnService ile kullanım desteği eklendi
* Giden WireGuard bağlantısına TUN desteği eklendi
* Sistem TUN yığını eklendi
* Yapılandırma için yorum filtresi eklendi
* Proxy Protocol üst bilgisini isteğe bağlı hâle getiren seçenek eklendi
* Clash modu ve kalıcı depolama desteği eklendi
* Giden TLS bağlantısı seçeneklerine TLS ECH ve uTLS desteği eklendi
* Yerleşik simple-obfs ve v2ray-plugin eklendi
* Giden ShadowsocksR bağlantısı eklendi
* Giden VLESS bağlantısı ve XUDP eklendi
* Hysteria TCP el sıkışma yanıtı artık beklenmiyor
* Tüm gelen bağlantılara V2Ray mux desteği eklendi
* VMess’e XUDP desteği eklendi
* WebSocket yazıcısı iyileştirildi
* TProxy’de geri yazma işlemi iyileştirildi
* Windows’un birden çok ağ arayüzünde uyguladığı olağan DNS çözümleme davranışından kaynaklanan DNS sızıntısı giderildi
* sniff_timeout dinleme seçeneği eklendi
* TUN’a özel rota desteği eklendi
* WireGuard için ayrılmış baytları özelleştirme seçeneği eklendi
* bind_address, IPv4 ve IPv6 için iki ayrı alana bölündü
* ShadowTLS v1 ve v2 desteği eklendi

#### 1.1-rc1

* h2 sunucusunun TLS yapılandırması düzeltildi
* Çok kullanıcılı gelen Shadowsocks bağlantısında geçersiz yöntem girildiğinde oluşan çökme giderildi
* UDP dinleme işlemi düzeltildi
* macOS’te geçersiz paket denetimi düzeltildi

#### 1.1-beta18

* ShadowTLS sunucusunun etkin yoklamalara karşı koruması güçlendirildi **1**

**1**:

`fallback_after` seçeneği kaldırıldı.

#### 1.1-beta17

* ShadowTLS sunucusu düzeltildi **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) seçeneği eklendi.

#### 1.0.7

* x/h2’nin yeni süre sınırı desteği eklendi
* Boru hattında kopyalama düzeltildi
* XPlus paketlerinin şifresinin çözülmesi düzeltildi
* macOS Ventura’da süreç adı eşleştirmesi düzeltildi
* smux bağlantısını etkin tutma işlemi düzeltildi
* VMess istek arabelleği düzeltildi
* h2c taşıma katmanı düzeltildi
* Tor GeoIP düzeltildi
* mux istemcisinde UDP bağlantısı düzeltildi
* Varsayılan DNS taşıma stratejisi düzeltildi

#### 1.1-beta16

* ShadowTLS sunucusu iyileştirildi
* Varsayılan DNS taşıma stratejisi düzeltildi
* uTLS, v1.2.0 sürümüne güncellendi

#### 1.1-beta15

* x/h2’nin yeni süre sınırı desteği eklendi
* mux istemcisinde UDP bağlantısı düzeltildi
* DNS arabelleği düzeltildi
* QUIC DNS yeniden deneme işlemi düzeltildi
* TLS yapılandırması oluşturma işlemi düzeltildi
* WebSocket ALPN düzeltildi
* Tor GeoIP düzeltildi

#### 1.1-beta14

* Gelen Hysteria bağlantısına çoklu kullanıcı desteği eklendi **1**
* Standart gRPC’ye özel TLS istemcisi desteği eklendi
* smux bağlantısını etkin tutma işlemi düzeltildi
* VMess istek arabelleği düzeltildi
* Varsayılan yerel DNS sunucusunun davranışı düzeltildi
* h2c taşıma katmanı düzeltildi

*1*:

`auth` ve `auth_str` alanlarının yerini `users` alanı aldı.

#### 1.1-beta13

* Giden WireGuard bağlantısına çalışan sayısını özelleştirme seçeneği eklendi
* bind_address, IPv4 ve IPv6 için iki ayrı alana bölündü
* WFP işlemleri katı yönlendirmeye taşındı
* Giden WireGuard bağlantısı kapatıldığında oluşan panik hatası giderildi
* macOS Ventura’da süreç adı eşleştirmesi düzeltildi
* QUIC bağlantı geçişi @HyNetwork tarafından düzeltildi
* QUIC istemcisinde SNI işleme @HyNetwork tarafından düzeltildi

#### 1.1-beta12

* uTLS yapılandırması düzeltildi
* quic-go, v0.30.0 sürümüne güncellendi
* cloudflare-tls, go1.18.7 sürümüne güncellendi

#### 1.1-beta11

* WireGuard için ayrılmış baytları özelleştirme seçeneği eklendi
* ShadowTLS v2 düzeltildi
* h3 DNS taşıma katmanı düzeltildi
* Boru hattında kopyalama düzeltildi
* XPlus paketlerinin şifresinin çözülmesi düzeltildi
* V2Ray API düzeltildi
* Ağ bağlantısı yok hatası bastırıldı
* Yerel DNS taşıma katmanı iyileştirildi

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) dinleme seçeneği eklendi
* TUN’a [özel rota](/configuration/inbound/tun#inet4_route_address) desteği eklendi **1**
* Arayüz izleyicisi düzeltildi
* WebSocket başlığı için ayrılan alan düzeltildi
* uTLS el sıkışması düzeltildi
* Giden SSH bağlantısı düzeltildi
* Parçalanmış QUIC ClientHello iletilerinin algılanması düzeltildi
* Hysteria için DF düzeltildi
* Naive’deki taşma hatası giderildi
* UDP bağlantısı kurulmadan önce hedef denetleniyor
* uTLS, v1.1.5 sürümüne güncellendi
* tfo-go, v2.0.2 sürümüne güncellendi
* fsnotify, v1.6.0 sürümüne güncellendi
* grpc, v1.50.1 sürümüne güncellendi

*1*:

Windows’ta `strict_route` kaldırıldı.

#### 1.0.6

* Giden SSH bağlantısı düzeltildi
* Parçalanmış QUIC ClientHello iletilerinin algılanması düzeltildi
* Naive’deki taşma hatası giderildi
* UDP bağlantısı kurulmadan önce hedef denetleniyor

#### 1.1-beta9

* Windows yönlendirmesi düzeltildi **1**
* [V2Ray istatistik API’si](/configuration/experimental/v2ray-api/) eklendi
* ShadowTLS v2 desteği eklendi **2**
* Düzeltmeler ve iyileştirmeler

**1**:

* Windows’un [birden çok ağ arayüzünde uyguladığı olağan DNS çözümleme davranışından](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) kaynaklanan DNS sızıntısı giderildi
* Başlatma ve kapatma sırasında Windows DNS önbelleği temizleniyor

**2**:

[Gelen ShadowTLS bağlantısı](/configuration/inbound/shadowtls#version) ve [Giden ShadowTLS bağlantısı](/configuration/outbound/shadowtls#version) bölümlerine bakın

#### 1.1-beta8

* Kapatma sırasında oluşan kaynak sızıntıları giderildi
* WebSocket yazıcısı iyileştirildi
* TProxy’de geri yazma işlemi iyileştirildi
* 4in6 adreslerinin işlenmesi iyileştirildi
* Shadowsocks eklentileri düzeltildi
* Taşıma bağlantısında kaynak adresinin eksik olması düzeltildi
* Tam nitelikli alan adı kullanan giden SOCKS5 bağlantısı düzeltildi
* grpc-go’dan kaynak adresinin okunması düzeltildi

#### 1.0.5

* Taşıma bağlantısında kaynak adresinin eksik olması düzeltildi
* Tam nitelikli alan adı kullanan giden SOCKS5 bağlantısı düzeltildi
* grpc-go’dan kaynak adresinin okunması düzeltildi

#### 1.1-beta7

* Gelen VMess bağlantısına V2Ray mux ve XUDP desteği eklendi
* Giden VMess bağlantısına XUDP desteği eklendi
* Doğrudan giden bağlantıda DF varsayılan olarak devre dışı bırakıldı
* 1.1-beta6 sürümündeki hatalar düzeltildi

#### 1.1-beta6

* [Giden URLTest bağlantısı](/configuration/outbound/urltest/) eklendi
* 1.1-beta5 sürümündeki hatalar düzeltildi

#### 1.1-beta5

* version komutu artık etiketleri yazdırıyor
* Clash karşılama sayfası haricî kullanıcı arayüzüne yönlendirildi
* ShadowsocksR uygulaması Clash’e taşındı
* gVisor isteğe bağlı hâle getirildi **1**
* DNS işleme miekg/dns kullanacak şekilde yeniden düzenlendi
* Bağlama denetimi yeniden düzenlendi
* go1.18 ile derleme sorunu giderildi
* Clash store-selected düzeltildi
* gRPC bağlantısının kapatılması düzeltildi
* Bağlantı noktası kuralının eşleştirme mantığı düzeltildi
* Clash API’de vekil sunucu türü düzeltildi

*1*:

`no_gvisor` derleme etiketinin yerini `with_gvisor` aldı.

Varsayılan TUN yığını system olarak değiştirildi.

#### 1.0.4

* gRPC bağlantısının kapatılması düzeltildi
* Bağlantı noktası kuralının eşleştirme mantığı düzeltildi
* Clash API’de vekil sunucu türü düzeltildi

#### 1.1-beta4

* Yerleşik simple-obfs ve v2ray-plugin [Shadowsocks eklentileri](/configuration/outbound/shadowsocks#plugin) eklendi
* [Giden ShadowsocksR bağlantısı](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) eklendi
* [Giden VLESS bağlantısı ve XUDP](/configuration/outbound/vless/) eklendi
* Hysteria TCP el sıkışma yanıtı artık beklenmiyor
* SOCKS4 istemcisi düzeltildi
* Gelen Hysteria bağlantısı düzeltildi
* Eşzamanlı yazma işlemi düzeltildi

#### 1.0.3

* SOCKS4 istemcisi düzeltildi
* Gelen Hysteria bağlantısı düzeltildi
* Eşzamanlı yazma işlemi düzeltildi

#### 1.1-beta3

* HTTP/2 istemcisinde özel TLS istemcisi kullanımı düzeltildi
* 1.1-beta2 sürümündeki hatalar düzeltildi

#### 1.1-beta2

* Clash modu ve kalıcı depolama desteği eklendi **1**
* Giden TLS bağlantısı seçeneklerine TLS ECH ve uTLS desteği eklendi **2**
* SOCKS4 isteği düzeltildi
* Boş DNS sonuçlarının işlenmesi düzeltildi

*1*:

Clash API üzerinden mod değiştirme ve `store-selected` artık destekleniyor. [Deneysel](/configuration/experimental/) bölümüne bakın.

*2*:

ECH (Encrypted Client Hello), istemcinin ClientHello iletisinin ilk bölümünü şifrelemesini sağlayan bir TLS uzantısıdır. [TLS#ECH](/configuration/shared/tls/#ech-alanları-ech-fields) bölümüne bakın.

uTLS, ClientHello parmak iziyle tanınmaya karşı koruma sağlayan bir “crypto/tls” çatalıdır. [TLS#uTLS](/configuration/shared/tls#utls) bölümüne bakın.

#### 1.0.2

* SOCKS4 isteği düzeltildi
* Boş DNS sonuçlarının işlenmesi düzeltildi

#### 1.1-beta1

* Android VpnService ile kullanım desteği eklendi **1**
* Giden WireGuard bağlantısına TUN desteği eklendi **2**
* Sistem TUN yığını eklendi **3**
* Yapılandırma için yorum filtresi eklendi **4**
* Proxy Protocol üst bilgisini isteğe bağlı hâle getiren seçenek eklendi
* smux için bağlantıyı tek yönde kapatma desteği eklendi
* UDP için DF varsayılan olarak etkinleştirildi **5**
* Varsayılan TUN MTU değeri 9000 olarak ayarlandı
* gVisor, 20220905.0 sürümüne güncellendi

*1*:

Önceki sürümlerde TUN etkinken Android VPN çalışmıyordu.

Artık VPN üzerinden TUN ve TUN üzerinden VPN kullanımı destekleniyor. [Gelen TUN Bağlantısı](/configuration/inbound/tun#auto_route) bölümüne bakın.

*2*:

Önceki sürümlerde giden WireGuard bağlantısı daha düşük performanslı gVisor sanal arayüzünü kullanıyordu.

Otomatik sistem arayüzü desteği sayesinde wireguard-go ile aynı performansı sunar.

*3*:

gVisor’a bağımlı değildir ve bazı durumlarda daha yüksek performans sunar.

Uyumluluğu daha düşüktür ve bazı ortamlarda kullanılamayabilir.

*4*:

Yorum içeren JSON yapılandırma dosyaları artık destekleniyor.

*5*:

UDP parçalama artık varsayılan olarak engelleniyor.

shadowsocks-libev, shadowsocks-rust ve quic-go da bölümlemeyi varsayılan olarak devre dışı bırakır.

[Dial Alanları](/configuration/shared/dial#udp_fragment) ve [Listen Alanları](/configuration/shared/listen#udp_fragment) bölümlerine bakın.

#### 1.0.1

* ip_cidr içinde 4in6 adreslerinin eşleştirilmesi düzeltildi
* Clash API’de günlük düzeyi biçim hatası giderildi
* Clash API’de bilinmeyen vekil sunucu türü sorunu giderildi

#### 1.0

* WireGuard’ın yeniden bağlanması düzeltildi
* Gelen Naive bağlantısı düzeltildi
* JSON biçim hatası iletisi düzeltildi
* VMess sonlandırma sinyalinin işlenmesi düzeltildi
* Hysteria akış hatası giderildi
* proxyproto başarısız olduğunda dinleyicinin kapanması düzeltildi

#### 1.0-rc1

* Günlüğe zaman damgası yazma işlemi düzeltildi
* Sıfır yazma işlemi düzeltildi
* Doğrudan giden bağlantıda paralel bağlantı kurma işlemi düzeltildi
* Trojan UDP yazma işlemi düzeltildi
* DNS yönlendirmesi düzeltildi
* Geosite’a öznitelik desteği eklendi
* [Dial Alanları](/configuration/shared/dial/) belgeleri güncellendi

#### 1.0-beta3

* [Zincirleme gelen bağlantı](/configuration/shared/listen#detour) desteği eklendi
* process_path kural öğesi eklendi
* macOS’e yeniden yönlendirme desteği eklendi
* ShadowTLS için [Gelen Bağlantı](/configuration/inbound/shadowtls/), [Giden Bağlantı](/configuration/outbound/shadowtls/) ve [Örnekler](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) eklendi
* Android’de aygıt sahibi dışındaki kullanıcılar için paket arama düzeltildi
* socksaddr tür koşulu düzeltildi
* smux oturum durumu düzeltildi
* Gelen ve giden bağlantı belgeleri yeniden düzenlendi
* Küçük düzeltmeler

#### 1.0-beta2

* [Gelen TUN bağlantısına](/configuration/inbound/tun#strict_route) strict_route seçeneği eklendi
* [Giden VMess bağlantısına](/configuration/outbound/vmess/#packet_encoding) packetaddr desteği eklendi
* Daha yüksek performanslı alternatif bir gRPC uygulaması eklendi
* [Docker kalıbı](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) eklendi
* Protokol algılama sırasında hedefin geçersiz kılınması düzeltildi

#### 1.0-beta1

* İlk sürüm

##### 2022/08/26

* Linux’ta IPv6 yönlendirmesi düzeltildi
* DNS iletilerinin okunması düzeltildi

##### 2022/08/25

* TLS etkinse VMess artık auto yerine zero kullanıyor
* Trojan’a ALPN için yedek bağlantı desteği eklendi
* ip_cidr kuralı iyileştirildi
* bind_address biçimlendirmesi düzeltildi
* Sıkıştırılmış yanıtlarda HTTP vekil sunucusu düzeltildi
* Bağlantıların yönlendirilmesi düzeltildi

##### 2022/08/24

* Naive dolgu işlemi düzeltildi
* Unix arama yolu düzeltildi
* Çift yönlü olmayan bağlantıların kapatılması düzeltildi
* ACME EAB desteği eklendi
* Windows’ta erken kapatma ve tüm durumları yakalama sorunları giderildi
* Belgelerin ilk Basitleştirilmiş Çince (zh-CN) çevirisi eklendi

##### 2022/08/23

* VMess ve Trojan’a [V2Ray Taşıma Katmanı](/configuration/shared/v2ray-transport/) desteği eklendi
* Gelen Naive bağlantısında düz HTTP isteklerine izin verildi (artık nginx ile kullanılabilir)
* Proxy Protocol desteği eklendi
* Başlatma sonrasında bellek serbest bırakılıyor
* HTTP isteklerinde X-Forward-For ayrıştırılıyor
* SIGHUP sinyali işleniyor

##### 2022/08/22

* Her [DNS sunucusu](/configuration/dns/server/) için ayrı strateji ayarı eklendi
* Giden bağlantı seçeneklerine bağlanılacak adres eklendi

##### 2022/08/21

* [Giden Tor bağlantısı](/configuration/outbound/tor/) eklendi
* [Giden SSH bağlantısı](/configuration/outbound/ssh/) eklendi

##### 2022/08/20

* socksaddr içindeki tam nitelikli alan adından IP adresi çıkarılmaya çalışılıyor
* Android 12’de paketlerin okunması düzeltildi
* Bazı Android aygıtlarda yönlendirme düzeltildi
* Linux süreç arama özelliği iyileştirildi
* SOCKS5 kullanıcı adı ve parola doğrulama isteğinin yazılması düzeltildi
* Hedefi özel adres olan bağlantılar artık arayüze bağlanmıyor
* [Trojan için yedek bağlantı](/configuration/inbound/trojan#fallback) eklendi

##### 2022/08/19

* Hysteria için [Gelen Bağlantı](/configuration/inbound/hysteria/) ve [Giden Bağlantı](/configuration/outbound/hysteria/) eklendi
* [ACME TLS sertifika düzenleyicisi](/configuration/shared/tls/) eklendi
* Yapılandırmanın standart girdiden okunmasına izin verildi (-c stdin)
* gVisor, 20220815.0 sürümüne güncellendi

##### 2022/08/18

* lwIP yığınında süreç bulma işlemi düzeltildi
* Shadowsocks sunucusundaki çökme giderildi
* Darwin’de TUN kullanılırken oluşan çökme giderildi
* Günlüğün dosyaya yazılması düzeltildi

##### 2022/08/17

* Zaman uyumsuz DNS taşıma katmanları iyileştirildi

##### 2022/08/16

* Yönlendirme ve DNS kurallarına ip_version öğesi eklendi
* Giden [WireGuard](/configuration/outbound/wireguard/) bağlantısı eklendi

##### 2022/08/15

* [Tun](/configuration/inbound/tun/) yönlendirmesine UID, Android kullanıcısı ve paket kuralları için destek eklendi.

##### 2022/08/13

* DNS’te eşzamanlı yazma sorunu giderildi

##### 2022/08/12

* Performans iyileştirmeleri
* Giden [SOCKS](/configuration/outbound/socks/) bağlantısına UoT seçeneği eklendi

##### 2022/08/11

* Giden [Shadowsocks](/configuration/outbound/shadowsocks/) bağlantısına UoT seçeneği, tüm gelen bağlantılara UoT desteği eklendi

##### 2022/08/10

* Tam işlevli gelen [Naive](/configuration/inbound/naive/) bağlantısı eklendi
* Varsayılan DNS sunucusu seçeneği iKirby tarafından düzeltildi [#9]

##### 2022/08/09

Daha önce değişiklik günlüğü tutulmuyordu.

[#9]: https://github.com/SagerNet/sing-box/pull/9
