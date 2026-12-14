---
title: Változásnapló
---

#### 1.15.0-beta.1

* IKEv2-kliens és -szerver támogatása **1**
* A MASQUE-kliens kompatibilitásának javítása **2**
* Javítások és fejlesztések

**1**:

Az új [IKEv2-kliens](/configuration/endpoint/ikev2-client/) és [IKEv2-szerver](/configuration/endpoint/ikev2-server/) végpontok lehetővé teszik az IKEv2/IPsec alapú VPN használatát. Az új [IKEv2 DNS-szerver](/configuration/dns/server/ikev2/) a VPN-szervertől kapott DNS-beállításokat használja.

**2**:

A [MASQUE-kliens](/configuration/endpoint/masque-client/) mostantól statikus alagútcímeket és új protokollbeállításokat is támogat, így több szerverrel kompatibilis.

#### 1.15.0-alpha.18

* Újrahitelesítés támogatása a Tailscale-végponton **1**
* Javítások és fejlesztések

**1**:

A [Tailscale](/configuration/endpoint/tailscale/)-végpontot mostantól kijelentkezés nélkül is újrahitelesítheti a grafikus kliensekben, a Dashboardon vagy a `sing-box api tailscale reauthenticate` paranccsal.

#### 1.14.9

* Az iOS és a tvOS App Store-ból elérhető kiadásai elutasítják a `tun.loopback_address` beállítást
* Javítások és fejlesztések

#### 1.15.0-alpha.17

* tailscale frissítése (v1.106.3)
* Javítások és fejlesztések

#### 1.14.8

* Javítások és fejlesztések

#### 1.15.0-alpha.16

* Javítások és fejlesztések

#### 1.14.7

* Javítások és fejlesztések

#### 1.15.0-alpha.15

* Javítások és fejlesztések

#### 1.14.6

* Javítások és fejlesztések

#### 1.15.0-alpha.14

* A go1.25 támogatásának megszüntetése **1**
* A linuxos asztali kliens és a parancssori kliens csomagjai közötti ütközés javítása **2**
* quic-go frissítése (v0.66.0)
* tailscale frissítése (v1.106.1)
* Javítások és fejlesztések

**1**:

Karbantartási nehézségek miatt a sing-box 1.15.0 fordításához legalább a Go 1.26.11 szükséges.

**2**:

A linuxos [asztali kliens](/clients/desktop/) (`SFL`) csomagjának neve `sing-box` helyett mostantól `sfl`, és a csomag már nem telepíti a `/usr/bin/sing-box` fájlt. Ha már használja az SFL-t, az új csomag telepítése előtt egyszer el kell távolítania a régi `sing-box` csomagot. A démon adatai megmaradnak a `/var/lib/sing-box-daemon` könyvtárban.

#### 1.14.5

* NaiveProxy frissítése (154.0.8037.49-2)
* A linuxos asztali kliens és a parancssori kliens csomagjai közötti ütközés javítása **1**
* Javítások és fejlesztések

**1**:

A linuxos [asztali kliens](/clients/desktop/) (`SFL`) csomagjának neve `sing-box` helyett mostantól `sfl`, és a csomag már nem telepíti a `/usr/bin/sing-box` fájlt. Ha már használja az SFL-t, az új csomag telepítése előtt egyszer el kell távolítania a régi `sing-box` csomagot. A démon adatai megmaradnak a `/var/lib/sing-box-daemon` könyvtárban.

#### 1.15.0-alpha.13

* Javítások és fejlesztések

#### 1.14.4

* Javítások és fejlesztések

#### 1.15.0-alpha.12

* Javítások és fejlesztések

#### 1.15.0-alpha.11

* Javítások és fejlesztések

#### 1.14.3

* Javítások és fejlesztések

#### 1.15.0-alpha.10

* Javítások és fejlesztések

#### 1.15.0-alpha.9

* NaiveProxy frissítése (154.0.8037.49-2)
* Javítások és fejlesztések

#### 1.15.0-alpha.8

* Új szabályelemek: `dns_server_address` és `dns_search_domain` **1**
* Javítások és fejlesztések

**1**:

A szabályokkal ellenőrizhetők a DNS-szerverek által a rendszertől, DHCP-n vagy VPN-en keresztül kapott szervercímek és keresési tartományok.

Lásd az [Útválasztási szabály](/configuration/route/rule/#dns_server_address) és a [DNS-szabály](/configuration/dns/rule/#dns_server_address) leírását.

#### 1.14.2

* Javítások és fejlesztések

#### 1.15.0-alpha.7

* MASQUE-kliens és -szerver támogatása **1**
* HTTP/2, HTTP/3 és UDP támogatása a HTTP-proxyban **2**
* A teljes tanúsítvány rögzítésének támogatása TLS esetén **3**
* Javítások és fejlesztések

**1**:

Az új [MASQUE-kliens](/configuration/endpoint/masque-client/) és [MASQUE-szerver](/configuration/endpoint/masque-server/) végpontok HTTP-n keresztül továbbítják az IP-forgalmat (CONNECT-IP). Támogatják a HTTP/1.1, a HTTP/2 és a HTTP/3 protokollt, a címkiosztást és az útvonalak hirdetését. A belső hálózati vermet és a rendszer TUN-interfészét egyaránt használhatják.

**2**:

Újraírtuk a HTTP-proxyt. A HTTP inboundok és outboundok mostantól támogatják a HTTP/2 és a HTTP/3 protokollt, valamint az UDP-forgalom továbbítását a CONNECT-UDP metódussal.

A HTTP outboundok alapértelmezés szerint mostantól HTTP/2-t használnak, és szükség esetén automatikusan visszaváltanak HTTP/1.1-re. A `path` beállítást vagy a `Host` fejlécet használó konfigurációkban továbbra is a HTTP/1.1 marad érvényben. A HTTP/3 a `version` beállítással engedélyezhető.

A „MASQUE VPN” kifejezés általában a CONNECT-IP-t jelöli. A CONNECT és a CONNECT-UDP együttes használata a HTTP-proxy képességeit bővíti. Az IETF a CONNECT-UDP és a CONNECT-IP protokollt összefoglalóan [MASQUE](https://datatracker.ietf.org/wg/masque/about/) néven említi. A TCP-forgalom továbbítására használt hagyományos CONNECT metódus önmagában nem MASQUE-protokoll.

Lásd a [HTTP inbound](/configuration/inbound/http/) és a [HTTP outbound](/configuration/outbound/http/) leírását.

**3**:

Az új `certificate_sha256` és `client_certificate_sha256` TLS-beállításokkal a teljes tanúsítvány SHA-256-kivonata rögzíthető a nyilvános kulcs rögzítésére szolgáló meglévő beállítások mellett.

Lásd a [TLS](/configuration/shared/tls/) leírását.

#### 1.15.0-alpha.6

* Javítások és fejlesztések

#### 1.15.0-alpha.5

* A Tailcat támogatása **1**
* Javítások és fejlesztések

**1**:

A [Tailcat](https://github.com/tailscale/tailcat) a Tailscale adatsíkját biztosítja a vezérlősík nélkül. A két végpont közötti WireGuard-alagutak a DERP segítségével épülnek fel, és támogatják a NAT-átjárást.

Lásd a [Tailcat inbound](/configuration/inbound/tailcat/) és a [Tailcat outbound](/configuration/outbound/tailcat/) leírását.

A DERP szolgáltatás az új `verify_client_inbound` és `verify_client_key` beállításokkal ellenőrizheti a Tailcat-klienseket. Lásd a [DERP szolgáltatás](/configuration/service/derp/#verify_client_inbound) leírását.

#### 1.15.0-alpha.4

* Javítások és fejlesztések

#### 1.14.1

* Javítások és fejlesztések

#### 1.15.0-alpha.3

* A TUN teljesítményének jelentős javítása új TCP/IP-veremmel **1**
* Javítások és fejlesztések

**1**:

Az 1.15.0 verziótól a sing-tun saját TCP/IP-vermet használ, amely csúcsteljesítmény, energiahatékonyság és memóriahasználat terén egyaránt jelentősen felülmúlja az összes korábbi megvalósítást. Használatához távolítsa el a `stack` beállítást.

A `stack` beállítás elavult, és a sing-box 1.17.0 verziójában megszűnik. Lásd a [Migráció](/migration/#áttérés-az-új-tun-veremre-migrate-tun-stack) című útmutatót.

#### 1.15.0-alpha.1

* Az `auto_redirect` teljes körű megvalósítása Androidon **1**
* Új végpontbeállítás: `on_demand` **2**
* A gyorsítótárfájl írásának pufferelése **3**
* Javítások és fejlesztések

**1**:

Az `auto_redirect` Androidon mostantól teljes körűen használható a grafikus kliens root jogosultságú szolgáltatásán vagy egy root jogosultságú parancsértelmezőn keresztül.

Lásd a [TUN](/configuration/inbound/tun/#auto_redirect) leírását.

**2**:

Szükség esetén mostantól bontható a végpont kapcsolata.

Lásd a [WireGuard](/configuration/endpoint/wireguard/#on_demand), a [Tailscale](/configuration/endpoint/tailscale/#on_demand), az [OpenVPN-kliens](/configuration/endpoint/openvpn-client/#on_demand) és az [OpenConnect](/configuration/endpoint/openconnect/#on_demand) leírását.

**3**:

Lásd a [Gyorsítótárfájl](/configuration/experimental/cache-file/#buffer_size) leírását.

#### 1.14.0

Fontos változások az 1.13 verzió óta:

* Az iOS- és tvOS-kliensek ismét elérhetők az [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793)-ban **1**
* OpenVPN-kliens és -szerver támogatása **2**
* Az OpenConnect-kliens támogatása **3**
* A Snell protokoll támogatása **4**
* A harmadik rétegbeli (L3) továbbítás támogatása és új bridge outbound **5**
* Hálózati névterek támogatása **6**
* Bemutatkozik a sing-box API szolgáltatás, a Dashboard és a távvezérlés **7**
* Új parancs: `api` **8**
* USB/IP-szolgáltatások **9**
* Hysteria Realm szolgáltatás és a NAT-átjárás támogatása a Hysteria2-ben **10**
* A Chrome QUIC-ujjlenyomatának utánzása, BBR-profil, véletlenszerű portváltási időköz és gecko forgalomálcázás a Hysteria2-ben **11**
* Új `evaluate` DNS-szabályművelet, válaszillesztési mezők és a DNS-válaszok párhuzamos kiértékelése **12**
* Az `ip_version` és a `query_type` mostantól a belső DNS-lekérdezésekre is érvényes **13**
* A szabálykészletek eddig meghatározatlan illesztési viselkedésének javítása **14**
* Optimista DNS-gyorsítótárazás **15**
* Időkorlát beállítása a DNS-lekérdezésekhez **16**
* Új mDNS-szerver és `preferred_by` DNS-szabályelem **17**
* Új szabályelemek: `source_mac_address` és `source_hostname` **18**
* Testreszabható TUN DNS-mód és az interfész DNS-forgalmának alapértelmezett átirányítása **19**
* Új UDP NAT-beállítások **20**
* A `sniff` támogatása az előzetes illesztés során **21**
* A HTTP-kliensek egységesítése **22**
* A HTTP/2 és a QUIC paramétereinek egységesítése **23**
* Az ACME-támogatás átszervezése a tanúsítványszolgáltatók rendszerébe **24**
* Cloudflare Origin CA és Tailscale tanúsítványszolgáltatók **25**
* A TLS spoof támogatása **26**
* A Windows és az Apple TLS-motorjának, valamint az Apple HTTP-motorjának támogatása **27**
* A Tailscale SSH-szerver és a Taildrop támogatása **28**
* A JSON Schema támogatása **29**
* Több címke és az `initial_path` támogatása a szabálykészletekben **30**
* Új `package_name_regex` szabályelem az útválasztási, a DNS- és a fejléc nélküli szabályokban
* Új DNS-szabályelemek (`query_client_subnet` és `query_dnssec`) és új beállítás a DNS-szabályműveletekhez (`remove_client_subnet`)
* Választható titkosítási, MAC- és kulcscsere-algoritmus az SSH outboundhoz
* Új cloudflared inbound
* Új TUN-beállítások: `include_mac_address` és `exclude_mac_address`
* Új TLS-beállítás: `handshake_timeout`
* Új Tailscale-beállítások: `listen_port` és `accept_search_domain`
* Megjegyzések megőrzése formázáskor
* Az [elavult funkciók](/deprecated/) eltávolítása a megállapodás szerint
* Bemutatkozik a [sing-box for Desktop](/clients/desktop/) Windowsra és Linuxra **31**
* Új kiadás jailbreakelt iOS-eszközökhöz **32**
* Apple, Android és asztali gépek – automatikus kiegészítés a JSON-szerkesztőben, energiafogyasztási jelentés, az exportált jelentések titkosítása és a frissítő fejlesztései
* Új beta, testing és oldstable kiadási csatornák a Linux-csomagokhoz és a Dockerhez **33**
* A go1.24 támogatásának megszüntetése **34**
* quic-go frissítése (v0.61.0)
* gVisor frissítése (20260727.0)
* Tailscale frissítése (v1.102.1)
* uTLS frissítése (v1.8.7)
* NaiveProxy frissítése (v150.0.7871.63-2)

**1**:

Az Apple-platformok kliensei új Apple fejlesztői fiókba költöztek. Az iOS- és tvOS-kliensek sing-box MT néven ismét elérhetők az App Store-ban. Ha a korábbi áruházi verziót (sing-box VT) használja, telepítenie kell az új alkalmazást.

Jogosultsági korlátozások miatt az SFM már nem érhető el a macOS App Store-ban. Használja az [önálló verziót](/clients/apple/#letöltés-önálló-macos-verzió-download-macos-standalone-version). A korábbi alkalmazás profiljai és beállításai nem kerülnek át automatikusan. Lásd a [Migráció](/migration/#az-önálló-macos-kliens-adatainak-átköltöztetése-migrate-the-macos-standalone-client-data) című útmutatót.

**2**:

Az új [OpenVPN-kliens](/configuration/endpoint/openvpn-client/) és [OpenVPN-szerver](/configuration/endpoint/openvpn-server/) végpontok kompatibilisek a szabványos OpenVPN-kliensekkel és -szerverekkel. Támogatják a statikus kulcsos módot, a régi titkosítási és kivonatoló algoritmusokat, valamint az OpenVPN-nel kompatibilis tanúsítvány-ellenőrzést. Beállítható az alagút címzése, az MSS kiszámítása, a visszajátszás elleni védelem ablaka, az időzítők és a TLS újratárgyalása. Az új [OpenVPN DNS-szerver](/configuration/dns/server/openvpn/) az OpenVPN-szerverektől kapott DNS-beállításokat használja. Az interaktív klienshitelesítés a sing-box grafikus klienseiben és a [Dashboardon](https://github.com/SagerNet/sing-box-dashboard) érhető el.

**3**:

Az új [OpenConnect-kliens](/configuration/endpoint/openconnect/) végpont támogatja a Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure és Juniper Network Connect VPN-szervereket. Használható az AnyConnect egyszeri bejelentkezése (SSO) és tömörítése, a meglévő hitelesítési munkamenetek, az OIDC Bearer-hitelesítés, valamint a Fortinet gépellenőrzése a [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) beállítással. Az új [OpenConnect DNS-szerver](/configuration/dns/server/openconnect/) a szervertől kapott osztott DNS-feloldókat használja. Az interaktív hitelesítés a sing-box grafikus klienseiben és a [Dashboardon](https://github.com/SagerNet/sing-box-dashboard) érhető el.

**4**:

A Surge szerint a [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) rejtve maradhat, ha a forráskódja zárt, és a protokoll nem terjed el széles körben. Ez 2026-ban már lehetetlen. A Snellnek azonban továbbra is vannak olyan előnyei, amelyekkel a véletlenszerű forgalmat generáló többi protokoll nem rendelkezik. Ilyen a TCP teljes működését megőrző multiplexelés és a forgalmi jellemzők változatossága. Ezért ahelyett, hogy újra feltaláltuk volna a kereket, [megvalósítottuk Go nyelven](https://github.com/SagerNet/sing-snell). A v5 QUIC-proxy kivételével minden funkciót támogat, működése a lehető legpontosabban követi a hivatalos megvalósításét, teljesítménye pedig legalább olyan jó.

Lásd a [Snell inbound](/configuration/inbound/snell/) és a [Snell outbound](/configuration/outbound/snell/) leírását.

**5**:

A sing-box 1.13.0 verziójában bevezetett ICMP-proxy támogatására építve az L3 inboundok (TUN, WireGuard és Tailscale) TCP- és UDP-forgalma mostantól közvetlenül az L3 rétegben továbbítható a WireGuard- és Tailscale-végpontoknak, L3–L4 átalakítás nélkül.

Az új [`bridge`](/configuration/outbound/bridge/) outbound a `direct` L3 rétegbeli megfelelője. A TUN vagy más L3-végpontok L3-forgalmát (TCP, UDP és ICMP) közvetlenül egy hálózati interfészen küldi ki. Használatához emelt szintű jogosultság szükséges. Linuxon, macOS-en, Windowson (WinDiverttel), rootolt Androidon és jailbreakelt iOS-en támogatott. A [`preferred_by`](/configuration/route/rule/#preferred_by) útválasztási szabályelemmel is működik.

Lásd az [Előzetes illesztés](/configuration/shared/pre-match/) leírását.

**6**:

Az új [`network_namespaces`](/configuration/network-namespace/) beállítással linuxos hálózati névterek határozhatók meg az inboundok és outboundok számára. A névterekre címkével lehet hivatkozni a tun új [`netns`](/configuration/inbound/tun/#netns) mezőjében, valamint a [Listen](/configuration/shared/listen/#netns) és a [Dial](/configuration/shared/dial/#netns) meglévő `netns` mezőiben.

Az [`unshare`](/configuration/network-namespace/unshare/) típus indításkor root jogosultság nélkül hozza létre a névteret. Így a root jogosultság nélkül futó sing-box is biztosíthat tun interfészt a névtéren belül, az `auto_route` és az `auto_redirect` támogatásával együtt. A névtérbe az `nsenter` paranccsal lehet belépni.

**7**:

Az új [sing-box API szolgáltatás](/configuration/service/api/) egy gRPC-szerver a futó sing-box-példány megfigyeléséhez és vezérléséhez. Ugyanazt a felületet biztosítja, amelyet a grafikus kliensek helyben használnak. Elérhető a szolgáltatás állapota, a naplók, az outboundcsoportok kezelése (kiválasztás és URL-tesztek), a Clash mód, a kapcsolatkövetés, valamint többek között a hálózatminőség vizsgálata, a STUN-tesztek és a Tailscale-műveletek. A [`dashboard`](/configuration/service/api/#dashboard) beállítással a szolgáltatás a [sing-box-dashboard](/configuration/service/api/#dashboard) alkalmazást is letöltheti, frissítheti és közvetlenül a saját figyelőportján szolgálhatja ki.

A grafikus kliensekkel távoli, az API szolgáltatást futtató sing-box-példányokat is vezérelhet. A [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) az API szolgáltatás új webes kliense, amely szinte ugyanazt a felhasználói élményt nyújtja, mint a grafikus kliensek. Nyilvános példánya a <http://sing-box-dashboard.sagernet.org> címen érhető el (rövid cím: dash.sing-box.app).

**8**:

Az új `sing-box api` parancs az [API szolgáltatás](/configuration/service/api/) parancssori kliense. Ugyanazokat a műveleteket kínálja, mint a grafikus kliensek és a Dashboard.

**9**:

Az új [USB/IP-szerver](/configuration/service/usbip-server/) és [USB/IP-kliens](/configuration/service/usbip-client/) szolgáltatások az [USB/IP](https://usbip.sourceforge.net/) protokollon keresztül exportálnak és importálnak USB-eszközöket. Alapjuk a [sing-usbip](https://github.com/SagerNet/sing-usbip), amely az eszközök menet közbeni csatlakoztatását is támogatja, és megőrzi a kompatibilitást a szabványos USB/IP-vel. A konfigurációban kiválasztott helyi eszközök (`provider: default`) exportálása Linuxon, Windowson és macOS-en parancssorból végezhető, és emelt szintű jogosultságot igényel. macOS-en emellett CGO-val fordított változat szükséges, és a System Integrity Protection funkciót is ki kell kapcsolni. A `provider: dynamic` beállítás esetén az eszközöket futás közben a grafikus kliensek vagy a [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) adják át az API szolgáltatáson keresztül.

**10**:

Az új [Hysteria Realm szolgáltatás](/configuration/service/hysteria-realm/) a Hysteria2 NAT-átjárásához szükséges kapcsolatfelvételt segíti. A NAT mögötti Hysteria2-szerverek az új [`realm`](/configuration/inbound/hysteria2/#realm) inboundmezővel regisztrálnak a realmnél, a kliensek pedig az új [`realm`](/configuration/outbound/hysteria2/#realm) outboundmezővel csatlakoznak hozzájuk a realmen keresztül. A [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) egyetlen IP-verzióra korlátozza a realmhez létesített kapcsolatokat, a [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) pedig UPnP vagy NAT-PMP segítségével tart fenn UDP-portleképezést a helyi átjárón.

**11**:

A Hysteria2-kliensek a kapcsolatok felépítésekor alapértelmezés szerint a Chrome QUIC-kézfogását utánozzák, így a kézfogás ujjlenyomata alapján nehezebb azonosítani a forgalmat. Mivel a Chrome nem jelzi az Ed25519 támogatását, az Ed25519-tanúsítványt használó szerverekkel meghiúsul a kézfogás. Lásd a [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) beállítást.

Új beállítás a [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) és a [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). A QUIC-forgalom álcázásához a `salamander` mellett mostantól a `gecko` típus is használható, amelynél a [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) és a [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) is beállítható.

**12**:

A válaszillesztési mezők ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) és [`response_extra`](/configuration/dns/rule/#response_extra)) a kiértékelt DNS-válaszra illeszkednek. Használatukat az új [`match_response`](/configuration/dns/rule/#match_response) mező engedélyezi, értéküket egy korábbi [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS-szabályművelet adja meg. A kiértékelt válasz a [`respond`](/configuration/dns/rule_action/#respond) művelettel közvetlenül is visszaadható.

Az `evaluate` művelet minden válaszhoz külön címkét (`tag`) rendelhet. Így több kiértékelt válasz is megőrizhető egyszerre, és címkével ellátott `match_response` szabályokkal választhat közülük. Az új [`race`](/configuration/dns/rule_action/#race) mezővel a választól függő szabályok párhuzamosan versenyezhetnek. Az első illeszkedő szabály lép érvénybe, a többi lekérdezés megszakad. A `speculative` beállítással már a verseny lezárulta előtt elindíthatók az `evaluate` és a `route` lekérdezések.

Ezzel elavulttá váltak a DNS-szabályok régi címszűrő mezői (`ip_cidr` és `ip_is_private` a `match_response` nélkül), a DNS-szabályműveletek régi `strategy` beállítása és a régi `rule_set_ip_cidr_accept_empty` DNS-szabályelem. Mindhárom megszűnik a sing-box 1.16.0 verziójában. Lásd a [Migráció](/migration/#a-címszűrő-mezők-átállítása-válaszillesztésre-migrate-address-filter-fields-to-response-matching) című útmutatót.

**13**:

A DNS-szabályok `ip_version` és `query_type` mezője, valamint a hivatkozott szabálykészletek `query_type` mezője mostantól a DNS-szabályok minden kiértékelésekor érvényesül. Ez azokra a belső tartományfeloldásokra is vonatkozik, amelyek nem céloznak meg konkrét DNS-szervert (például a `resolve` útválasztási szabályművelet, ha nincs megadva a `server`). Ezek a mezők már nem használhatók egy DNS-konfigurációban a **12**. pontban elavultnak jelölt DNS-mezők egyikével sem. A sing-box indításkor elutasítja az ilyen konfigurációt. Lásd a [Migráció](/migration/#az-ip_version-és-query_type-viselkedésének-változásai-a-dns-szabályokban-ip_version-and-query_type-behavior-changes-in-dns-rules) című útmutatót.

**14**:

A szabálykészletek illesztését eddig összevont illesztésként írtuk le, vagyis a szabálykészlet szabályainak mezőit úgy kezeltük, mintha a hivatkozó szabály részei lennének. Ez az értelmezés azonban csak akkor kézenfekvő, ha a szabálykészlet egyetlen `default` típusú szabályt tartalmaz `invert` nélkül. Az összevont illesztés mostantól kizárólag erre az esetre vonatkozik. Minden más hivatkozott szabálykészlet `other field` típusú mezőként viselkedik, és akkor illeszkedik, ha bármelyik szabálya önmagában illeszkedik. Mivel a javított esetekben a korábbi működés gyakorlatilag meghatározatlan volt, ellentmondott a várakozásoknak és nehezen volt érthető, ezt a módosítást nem tekintjük a kompatibilitást megtörő változásnak – kivéve azokat a konfigurációkat, amelyeknek a készítője sem értette, hogy miért működnek.

**15**:

Az optimista DNS-gyorsítótár azonnal visszaadja a lejárt választ, miközben a háttérben frissíti azt. Így ismételt lekérdezéseknél csökkennek a kiugróan hosszú válaszidők. A DNS-beállítások között az [`optimistic`](/configuration/dns/#optimistic) kapcsolóval engedélyezhető, az új [`store_dns`](/configuration/experimental/cache-file/#store_dns) gyorsítótárfájl-beállítással pedig újraindítás után is megőrizhető a tartalma. A DNS-szabályműveletekben és a `resolve` útválasztási szabályműveletben a [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) mezővel lekérdezésenként is kikapcsolható.

Ezzel elavulttá vált az `independent_cache` DNS-beállítás és a `store_rdrc` gyorsítótárfájl-beállítás (utóbbit a `store_dns` váltja fel). Mindkettő megszűnik a sing-box 1.16.0 verziójában. Lásd a [Migráció](/migration/#a-független-dns-gyorsítótár-átállítása-migrate-independent-dns-cache) című útmutatót.

**16**:

Az új [`dns.timeout`](/configuration/dns/#timeout) beállítás lekérdezésenként felülbírálható a [DNS-szabályművelettel](/configuration/dns/rule_action/#timeout) és a [`resolve` útválasztási szabályművelettel](/configuration/route/rule_action/#timeout). A [`domain_resolver`](/configuration/shared/dial/#domain_resolver) új `timeout` mezőt kapott.

**17**:

Az új [mDNS-szerver](/configuration/dns/server/mdns/) csoportos küldéssel továbbítja a lekérdezéseket a helyi hálózaton. Az alapértelmezett [helyi DNS-szerver](/configuration/dns/server/local/) a `*.local.` neveket és az IPv4/IPv6 kapcsolati hatókörű címek fordított zónáit is feloldja. Az új [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) beállítással az egyetlen címkéből álló gépnevekre a [szomszédfeloldó](/configuration/shared/neighbor/) adatai alapján válaszol.

Az új [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS-szabályelem azokra a tartományokra illeszkedik, amelyeket a felsorolt DNS-szerverek előnyben részesítenek. Támogatott szervertípusok: `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` és `resolved`.

**18**:

Új szabályelemekkel MAC-cím és gépnév alapján azonosíthatók a helyi hálózat eszközei a [szomszédok feloldása](/configuration/shared/neighbor/) révén. Linuxon és macOS-en, valamint az androidos és a macOS-es grafikus kliensekben támogatott.

Lásd az [Útválasztási szabály](/configuration/route/rule/#source_mac_address) és a [DNS-szabály](/configuration/dns/rule/#source_mac_address) leírását.

**19**:

A TUN inbound két új beállítást kapott ([`dns_mode`](/configuration/inbound/tun/#dns_mode) és [`dns_address`](/configuration/inbound/tun/#dns_address)). Az alapértelmezett `hijack` mód mostantól a platform saját eszközeivel állítja be az interfész DNS-szerverét (Linuxon a `systemd-resolved` segítségével, Windowson és az Apple platformjain interfészenként), és rendszerszinten átirányítja a DNS-forgalmat. Ehhez Linuxon `iproute2` szabályt, az `auto_redirect` engedélyezésekor nftables DNAT-ot, Windowson pedig a `strict_route` engedélyezésekor WFP-szűrőket használ.

**20**:

Az [UDP NAT](/configuration/shared/udp-nat/) új mezőivel ([`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) és [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max)) a NAT leképezési és szűrési módja, valamint az UDP NAT-munkamenetek maximális száma állítható be a TUN és a TProxy inboundoknál, illetve a WireGuard-végpontnál.

**21**:

A `sniff` művelet mostantól az UDP-kapcsolatok előzetes illesztésekor is működik.

Lásd az [Előzetes illesztés](/configuration/shared/pre-match/#sniff) leírását.

**22**:

Az új, legfelső szintű [`http_clients`](/configuration/shared/http-client/) beállításban újrafelhasználható HTTP-kliensek adhatók meg a motor, a verzió, a kapcsolatfelépítő, a TLS, a HTTP/2 és a QUIC paramétereivel. A kimenő HTTP-kéréseket küldő összetevők – a távoli szabálykészletek, az ACME és a Cloudflare Origin CA tanúsítványszolgáltatók, valamint a DERP `verify_client_url` beállítása – mostantól beágyazott HTTP-kliensobjektumot vagy egy `http_clients` bejegyzés címkéjét fogadják el. Ezek váltják fel a korábban összetevőnként megadott kapcsolatfelépítési és TLS-mezőket.

A [`route.default_http_client`](/configuration/route/#default_http_client) választja ki a távoli szabálykészletek alapértelmezett kliensét. Elavult a korábbi tartalékmegoldás, amely üres `http_clients` esetén az alapértelmezett outboundot használta. Ez a távoli szabálykészletek régi `download_detour` beállításával együtt megszűnik a sing-box 1.16.0 verziójában.

**23**:

A QUIC-alapú outboundok ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) és a HTTP/2-t vagy HTTP/3-at használó HTTP-kliensek mostantól közös [HTTP/2](/configuration/shared/http2/)- és [QUIC](/configuration/shared/quic/)-paramétereket használnak.

Ezzel elavultak a Hysteria v1 finomhangolására szolgáló `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` és `disable_mtu_discovery` mezők. A sing-box 1.16.0 verziójában megszűnnek.

**24**:

A TLS beágyazott ACME-beállításai elavultak. Helyüket a [tanúsítványszolgáltatók](/configuration/shared/certificate-provider/) rendszere veszi át, amelyre az új [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS-mezővel lehet hivatkozni. Az [ACME](/configuration/shared/certificate-provider/acme/) szolgáltató új beállításai az `account_key`, a `key_type`, a `profile` (IP-címekhez kiállított tanúsítványokhoz is) és a `http_client`. A [DNS-01 ellenőrzés](/configuration/shared/dns01_challenge/) szolgáltatóinál mostantól a `ttl`, a `propagation_delay`, a `propagation_timeout`, a `resolvers` és az `override_domain` is beállítható. Lásd a [Migráció](/migration/#a-beágyazott-acme-átállítása-tanúsítványszolgáltatóra-migrate-inline-acme-to-certificate-provider) című útmutatót.

**25**:

Lásd a [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) és a [Tailscale](/configuration/shared/certificate-provider/tailscale/) leírását.

**26**:

A kimenő TLS-beállítások az új [`spoof`](/configuration/shared/tls/#spoof) és [`spoof_method`](/configuration/shared/tls/#spoof_method) mezőkkel, az útválasztási szabályműveletek pedig a [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) és [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) mezőkkel bővültek. Engedélyezésük esetén a kliens a valódi kézfogás előtt egy engedélyezett SNI-t tartalmazó hamis ClientHello üzenetet küld az SNI alapján szűrő köztes eszközök megtévesztésére. Linuxon és macOS-en `CAP_NET_RAW` és `CAP_NET_ADMIN` vagy root jogosultság, Windowson rendszergazdai jogosultság szükséges (az ARM64 nem támogatott).

**27**:

A kimenő TLS [`engine`](/configuration/shared/tls/#engine) mezőjének új `windows` értékével a TLS-kézfogást az SSPI-n keresztül a Schannel végzi a Windows 17763-as és újabb buildjein.

A kimenő TLS `engine` mezőjének új `apple` értékével a TLS-kézfogást a `Network.framework` végzi, a [HTTP-kliens `engine` mezőjének](/configuration/shared/http-client/#engine) új `apple` értékével pedig a HTTP-kéréseket az `NSURLSession` kezeli.

**28**:

Az új [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) mezővel Tailscale SSH-szerver indítható a tailnet 22-es portján. A hozzáférést a Tailscale felügyeleti konzoljának SSH-hozzáférési listája (ACL) szabályozza.

A [Tailscale](/configuration/endpoint/tailscale/)-végpontok mostantól a [Taildrop](https://tailscale.com/kb/1106/taildrop) funkciót is támogatják. A fogadott fájlok a [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) beállításban megadott könyvtárba kerülnek. A fájlok a grafikus kliensekben, a Dashboardon vagy a `sing-box api` paranccsal küldhetők és kezelhetők.

**29**:

A sing-box konfigurációjához mostantól [JSON Schema](/configuration/schema/) is rendelkezésre áll, így a kompatibilis szerkesztőkben automatikus kiegészítés és ellenőrzés is használható. A dokumentációval közzétett séma az új, legfelső szintű `$schema` mezővel választható ki. Az új `sing-box schema` parancs az aktuális futtatható állománynak és fordítási címkéinek megfelelő sémát állít elő.

**30**:

A szabálykészlet [`tag`](/configuration/rule-set/#tag) mezője mostantól címkelistát is elfogad, így egyszerre több olyan szabálykészletet határozhat meg, amelyeknek a többi beállítása azonos. A `path` vagy `url` mezőben a `{tag}` helyőrző helyére mindig a megfelelő címke kerül. Az új [`initial_path`](/configuration/rule-set/#initial_path) beállítással megadható a távoli szabálykészletek kezdeti tartalma.

**31**:

Az új [sing-box for Desktop](/clients/desktop/) kliens a többi szabványos sing-box grafikus klienssel azonos felhasználói élményt nyújt. Windows 10 és újabb rendszerekre (x64 / x86 / arm64), valamint Linuxra (x64 / arm64 / armv7l) tölthető le a [GitHub kiadási oldaláról](https://github.com/SagerNet/sing-box/releases).

**32**:

Az iOS-es [sing-box for Apple](/clients/apple/) kliensnek új kiadása érhető el rootless jailbreaket használó, iOS 15.0 vagy újabb rendszert futtató eszközökhöz. A `.deb` csomag a [GitHub kiadási oldaláról](https://github.com/SagerNet/sing-box/releases) tölthető le (`SFI-iphoneos-arm64.deb`). Az App Store- és TestFlight-kiadásokhoz képest ezen a változaton [Tailscale SSH-szerver](/configuration/endpoint/tailscale/#ssh_server) is futtatható az eszközön, az útválasztási és DNS-szabályokban pedig használható a [folyamatok szerinti illesztés](/configuration/route/rule/#process_name).

**33**:

A Linux-csomagok és a Docker-lemezképek mostantól négy csatornán jelennek meg: `sing-box` / `latest` (stabil kiadás), `sing-box-beta` / `latest-beta` (a stabil ág előzetes kiadása), `sing-box-testing` / `latest-testing` (tesztelési ág) és `sing-box-oldstable` / `latest-oldstable` (előző stabil ág).

**34**:

Karbantartási nehézségek miatt a sing-box 1.14.0 fordításához legalább a Go 1.25 szükséges.

#### 1.14.0-rc.5

* Javítások és fejlesztések

#### 1.13.21

* Javítások és fejlesztések

#### 1.14.0-rc.4

* Javítások és fejlesztések

#### 1.13.20

* Javítások és fejlesztések

#### 1.14.0-rc.2

* Az Apple-platformok klienseinek átköltöztetése új Apple fejlesztői fiókba **1**
* Javítások és fejlesztések

**1**:

Az önálló macOS-kliens profiljai és beállításai nem kerülnek át automatikusan. Lásd a [Migráció](/migration/#az-önálló-macos-kliens-adatainak-átköltöztetése-migrate-the-macos-standalone-client-data) című útmutatót.

#### 1.14.0-rc.1

* Javítások és fejlesztések

#### 1.13.19

* Javítások és fejlesztések

#### 1.14.0-beta.16

* Javítások és fejlesztések

#### 1.14.0-beta.15

* Új parancs: `api` **1**
* A Taildrop támogatása **2**
* A Tailscale-végpont új `listen_port` beállítása
* Javítások és fejlesztések

**1**:

Az új `sing-box api` parancs az [API szolgáltatás](/configuration/service/api/) parancssori kliense. Ugyanazokat a műveleteket kínálja, mint a grafikus kliensek és a Dashboard.

**2**:

A [Tailscale](/configuration/endpoint/tailscale/)-végpontok mostantól támogatják a Tailscale fájlmegosztó funkcióját, a [Taildropot](https://tailscale.com/kb/1106/taildrop). A fogadott fájlok az új [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) beállítással megadott könyvtárba kerülnek (alapértelmezés szerint `Taildrop`). A fájlok a grafikus kliensekben, a Dashboardon vagy az új `sing-box api` paranccsal küldhetők és kezelhetők.

#### 1.14.0-beta.14

* Javítások és fejlesztések

#### 1.13.18

* naiveproxy frissítése (v150.0.7871.63-1)
* Javítások és fejlesztések

#### 1.14.0-beta.10

* Javítások és fejlesztések

#### 1.14.0-beta.7

* A Chrome QUIC-ujjlenyomatának utánzása a Hysteria2-ben **1**
* quic-go frissítése (v0.61.0)
* tailscale frissítése (v1.102.1)
* gvisor frissítése (20260727.0)
* Javítások és fejlesztések

**1**:

A Hysteria2-kliensek a kapcsolatok felépítésekor alapértelmezés szerint a Chrome QUIC-kézfogását utánozzák, így a kézfogás ujjlenyomata alapján nehezebb azonosítani a forgalmat. Mivel a Chrome nem jelzi az Ed25519 támogatását, az Ed25519-tanúsítványt használó szerverekkel meghiúsul a kézfogás. Lásd a [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) beállítást.

#### 1.14.0-beta.5

* A kliens metaadatainak alapértelmezett elhagyása az AnyTLS-kérésekből **1**
* naiveproxy frissítése (v150.0.7871.63-1)
* Javítások és fejlesztések

**1**:

Észrevettük, hogy az AnyTLS-kliens olyan metaadatokat tölt fel, amelyeket **a nyílt forráskódú szerver nem használ**. Beszámolók szerint egyes szolgáltatók ezek alapján profilozzák és hátrányosan megkülönböztetik a felhasználókat. A mezőt mostantól alapértelmezés szerint üresen hagyjuk, és a tartalmát Ön is megadhatja. Lásd [az AnyTLS-kliens metaadatait](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* A kliens metaadatainak alapértelmezett elhagyása az AnyTLS-kérésekből **1**
* Javítások és fejlesztések

**1**:

Észrevettük, hogy az AnyTLS-kliens olyan metaadatokat tölt fel, amelyeket **a nyílt forráskódú szerver nem használ**. Beszámolók szerint egyes szolgáltatók ezek alapján profilozzák és hátrányosan megkülönböztetik a felhasználókat. A mezőt mostantól alapértelmezés szerint üresen hagyjuk, és a tartalmát Ön is megadhatja. Lásd [az AnyTLS-kliens metaadatait](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Javítások és fejlesztések

#### 1.13.15

* Javítások és fejlesztések

#### 1.14.0-beta.2

* A [JSON Schema](/configuration/schema/) támogatása **1**
* Javítások és fejlesztések

**1**:

A sing-box konfigurációjához mostantól JSON Schema is rendelkezésre áll, így a kompatibilis szerkesztőkben automatikus kiegészítés és ellenőrzés is használható. A dokumentációval közzétett séma az új, legfelső szintű `$schema` mezővel választható ki. Az új `sing-box schema` parancs az aktuális futtatható állománynak és fordítási címkéinek megfelelő sémát állít elő.

A macOS, Android, Windows és Linux grafikus klienseiben a JSON-szerkesztő használatát is kényelmesebbé tettük, és bevezettük a séma alapján működő automatikus kiegészítést.

#### 1.14.0-beta.1

* A szabálykészletek eddig meghatározatlan illesztési viselkedésének javítása **1**
* A DNS-válaszok párhuzamos kiértékelésének támogatása **2**
* Javítások és fejlesztések

**1**:

A szabálykészletek illesztését eddig összevont illesztésként írtuk le, vagyis a szabálykészlet szabályainak mezőit úgy kezeltük, mintha a hivatkozó szabály részei lennének. Ez az értelmezés azonban csak akkor kézenfekvő, ha a szabálykészlet egyetlen `default` típusú szabályt tartalmaz `invert` nélkül. Az összevont illesztés mostantól kizárólag erre az esetre vonatkozik. Minden más hivatkozott szabálykészlet `other field` típusú mezőként viselkedik, és akkor illeszkedik, ha bármelyik szabálya önmagában illeszkedik. Mivel a javított esetekben a korábbi működés gyakorlatilag meghatározatlan volt, ellentmondott a várakozásoknak és nehezen volt érthető, ezt a módosítást nem tekintjük a kompatibilitást megtörő változásnak – kivéve azokat a konfigurációkat, amelyeknek a készítője sem értette, hogy miért működnek.

**2**:

Az [`evaluate`](/configuration/dns/rule_action/#evaluate) művelet mostantól minden válaszhoz külön címkét (`tag`) rendelhet. Így több kiértékelt válasz is megőrizhető egyszerre, és címkével ellátott [`match_response`](/configuration/dns/rule/#match_response) szabályokkal választhat közülük. Az új [`race`](/configuration/dns/rule_action/#race) mezővel a választól függő szabályok párhuzamosan versenyezhetnek. Az első illeszkedő szabály lép érvénybe, a többi lekérdezés megszakad. Az új `speculative` beállítással már a verseny lezárulta előtt elindíthatók az `evaluate` és a `route` lekérdezések, ami csökkenti a késleltetést, de előfordulhat, hogy egyes lekérdezések eredményére nem lesz szükség.

#### 1.14.0-alpha.50

* Az OpenVPN kompatibilitásának javítása **1**
* Az OpenConnect kompatibilitásának javítása **2**
* A Fortinet gépellenőrzésének támogatása **3**
* Javítások és fejlesztések

**1**:

Az OpenVPN-kliens és -szerver több meglévő rendszerrel működik együtt a statikus kulcsos módnak, további régi titkosítási és kivonatoló algoritmusoknak, valamint az OpenVPN-nel kompatibilis ellenőrzéseknek köszönhetően. Ezek a tanúsítvány rendeltetésére, a kulcshasználatra, a kiterjesztett kulcshasználatra és a tanúsítványprofilra terjednek ki. További OpenVPN-beállítások érhetők el az alagút címzéséhez, az MSS kiszámításához, a visszajátszás elleni védelem ablakához, az időzítőkhöz és a TLS újratárgyalásához. Az új [OpenVPN DNS-szerver](/configuration/dns/server/openvpn/) az OpenVPN-szerverektől kapott új és régi DNS-beállításokat is használhatja, a sing-box szervere pedig mindkét formában elküldheti őket.

**2**:

Az OpenConnect-kliens mostantól támogatja a meglévő hitelesítési munkameneteket, az OIDC Bearer-hitelesítést, a platform és az AnyConnect-mobileszköz azonosítására szolgáló további mezőket és az AnyConnect tömörítését. Beállítható az MTU, a DPD és az újracsatlakozás időzítése, a TCP-kapcsolat életben tartása, a TLS bizalmi beállításai és a tanúsítvány rögzítése. Az új [OpenConnect DNS-szerver](/configuration/dns/server/openconnect/) a szervertől kapott osztott DNS-feloldókat és külön engedélyezés esetén az általános feloldókat is használhatja.

**3**:

Az [OpenConnect-kliens](/configuration/endpoint/openconnect/) végpont az új [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) beállítással mostantól elküldheti a Fortinet gépellenőrzésének eredményeit.

#### 1.14.0-alpha.48

* Az egyszeri bejelentkezés (SSO) támogatása az AnyConnectben **1**
* Az [asztali kliensalkalmazás](/clients/desktop/) már Linuxon is elérhető **2**
* Javítások és fejlesztések

**1**:

Az [OpenConnect-kliens](/configuration/endpoint/openconnect/) végpont mostantól támogatja az egyszeri bejelentkezést (SSO) a Cisco AnyConnect-szervereken. A funkció a sing-box grafikus klienseiben érhető el.

**2**:

A [sing-box for Desktop](/clients/desktop/) kliens mostantól Linuxra (x64 / arm64 / armv7l) is letölthető a [GitHub kiadási oldaláról](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* OpenVPN-kliens és -szerver támogatása **1**
* Az OpenConnect-kliens támogatása **2**
* Javítások és fejlesztések

**1**:

Az új [OpenVPN-kliens](/configuration/endpoint/openvpn-client/) és [OpenVPN-szerver](/configuration/endpoint/openvpn-server/) végpontok kompatibilisek a szabványos OpenVPN-kliensekkel és -szerverekkel. Az interaktív klienshitelesítés a sing-box grafikus klienseiben és a [Dashboardon](https://github.com/SagerNet/sing-box-dashboard) érhető el.

**2**:

Az új [OpenConnect-kliens](/configuration/endpoint/openconnect/) végpont támogatja a Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure és Juniper Network Connect VPN-szervereket. Az interaktív hitelesítés a sing-box grafikus klienseiben és a [Dashboardon](https://github.com/SagerNet/sing-box-dashboard) érhető el.

#### 1.14.0-alpha.46

* Több címke támogatása a szabálykészletekben **1**
* Új UDP NAT-beállítások **2**
* Javítások és fejlesztések

**1**:

A szabálykészlet [`tag`](/configuration/rule-set/#tag) mezője mostantól címkelistát is elfogad, így egyszerre több olyan szabálykészletet határozhat meg, amelyeknek a többi beállítása azonos. A `path` vagy `url` mezőben a `{tag}` helyőrző helyére mindig a megfelelő címke kerül.

**2**:

Az [UDP NAT](/configuration/shared/udp-nat/) új mezőivel ([`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) és [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max)) a NAT leképezési és szűrési módja, valamint az UDP NAT-munkamenetek maximális száma állítható be a TUN és a TProxy inboundoknál, illetve a WireGuard-végpontnál.

#### 1.14.0-alpha.45

* A Windows-kliens fejlesztései **1**
* Javítások és fejlesztések

**1**:

A [Windows-kliens](/clients/desktop/) beépített frissítőt kapott, támogatja a sing-box-profilok és JSON-fájlok megosztását a Windows saját megosztási funkciójával, és javítottuk a Tailscale SSH-terminált. A [Tailscale SSH-szerver](/configuration/endpoint/tailscale/#ssh_server) a grafikus kliensben mostantól bármely helyi felhasználó számára nyithat munkamenetet. A parancssori kliensben ez továbbra is csak annak a felhasználónak lehetséges, akinek a nevében a sing-box fut. A kliens alapértelmezés szerint elutasítja a hálózatkezeléshez nem kapcsolódó jogosultságokat használó konfigurációkat. Ezek használata a nem biztonságos módban engedélyezhető.

#### 1.14.0-alpha.44

* Bemutatkozik [új Windows-kliensünk](/clients/desktop/) **1**
* Javítások és fejlesztések

**1**:

Az új [Windows-kliens](/clients/desktop/) a többi szabványos sing-box grafikus klienssel azonos felhasználói élményt nyújt. Windows 10 és újabb rendszerekhez (x64 / x86 / arm64) érhető el, telepítője a [GitHub kiadási oldaláról](https://github.com/SagerNet/sing-box/releases) tölthető le (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Hálózati névterek támogatása **1**
* Javítások és fejlesztések

**1**:

Az új [`network_namespaces`](/configuration/network-namespace/) beállítással linuxos hálózati névterek határozhatók meg az inboundok és outboundok számára. A névterekre címkével lehet hivatkozni a tun új [`netns`](/configuration/inbound/tun/#netns) mezőjében, valamint a [Listen](/configuration/shared/listen/#netns) és a [Dial](/configuration/shared/dial/#netns) meglévő `netns` mezőiben.

Az [`unshare`](/configuration/network-namespace/unshare/) típus indításkor root jogosultság nélkül hozza létre a névteret. Így a root jogosultság nélkül futó sing-box is biztosíthat tun interfészt a névtéren belül, az `auto_route` és az `auto_redirect` támogatásával együtt. A névtérbe az `nsenter` paranccsal lehet belépni.

#### 1.14.0-alpha.42

* Javítások és fejlesztések

#### 1.14.0-alpha.41

* A bridge támogatása Windowson **1**
* A `preferred_by` támogatása a bridge outboundban **2**
* A Hysteria2 realm IP-verziójának korlátozása **3**
* Portleképezés a Hysteria2 realmhez **4**
* Javítások és fejlesztések

**1**:

A [`bridge`](/configuration/outbound/bridge/) outbound mostantól Windowson is támogatott. A WinDivert segítségével működik, és rendszergazdai jogosultságot igényel.

**2**:

A [`bridge`](/configuration/outbound/bridge/) outbound mostantól a [`preferred_by`](/configuration/route/rule/#preferred_by) útválasztási szabályelemmel is működik. A `route` szabályban célszerű feltételként használni a `preferred_by` elemet, mert csak [előzetes illesztéskor](/configuration/shared/pre-match/) illeszkedik, és kizárja az útválasztásra alkalmatlan helyi címeket.

**3**:

Az inboundok és outboundok új [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) mezője egyetlen IP-verzióra korlátozza a realm kapcsolatait (STUN, NAT-átjárás és az így létrejövő QUIC-útvonal).

**4**:

Az inboundok és outboundok új [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mezője UPnP vagy NAT-PMP segítségével UDP-portleképezést tart fenn a helyi átjárón, így az ezt támogató átjárók mögött megbízhatóbbá válik a NAT-átjárás.

#### 1.14.0-alpha.40

* Új bridge outbound **1**
* Javítások és fejlesztések

**1**:

Az új `bridge` outbound a `direct` L3 rétegbeli megfelelője. A TUN vagy más L3-végpontok L3-forgalmát (TCP, UDP és ICMP) közvetlenül egy hálózati interfészen küldi ki, L3–L4 átalakítás nélkül. Használatához emelt szintű jogosultság szükséges. Linuxon, macOS-en, rootolt Androidon és jailbreakelt iOS-en támogatott.

Lásd a [Bridge](/configuration/outbound/bridge/) leírását.

#### 1.14.0-alpha.39

* A harmadik rétegbeli (L3) továbbítás támogatása **1**
* Javítások és fejlesztések

**1**:

A sing-box 1.13.0 verziójában bevezetett ICMP-proxy támogatására építve az L3 inboundok (TUN, WireGuard és Tailscale) TCP- és UDP-forgalma mostantól közvetlenül az L3 rétegben továbbítható a WireGuard- és Tailscale-végpontoknak, L3–L4 átalakítás nélkül.

Lásd az [Előzetes illesztés](/configuration/shared/pre-match/) leírását.

#### 1.14.0-alpha.38

* A Snell protokoll támogatása **1**
* Javítások és fejlesztések

**1**:

A Surge szerint a [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) rejtve maradhat, ha a forráskódja zárt, és a protokoll nem terjed el széles körben. Ez 2026-ban már lehetetlen. A Snellnek azonban továbbra is vannak olyan előnyei, amelyekkel a véletlenszerű forgalmat generáló többi protokoll nem rendelkezik. Ilyen a TCP teljes működését megőrző multiplexelés és a forgalmi jellemzők változatossága. Ezért ahelyett, hogy újra feltaláltuk volna a kereket, [megvalósítottuk Go nyelven](https://github.com/SagerNet/sing-snell). A v5 QUIC-proxy kivételével minden funkciót támogat, működése a lehető legpontosabban követi a hivatalos megvalósításét, teljesítménye pedig legalább olyan jó.

Lásd a [Snell inbound](/configuration/inbound/snell/) és a [Snell outbound](/configuration/outbound/snell/) leírását.

#### 1.13.14

* Javítások és fejlesztések

#### 1.14.0-alpha.33

* Új kiadás jailbreakelt iOS-eszközökhöz **1**
* Javítások és fejlesztések

**1**:

Az iOS-es [sing-box for Apple](/clients/apple/) kliensnek új kiadása érhető el rootless jailbreaket használó, iOS 15.0 vagy újabb rendszert futtató eszközökhöz. A `.deb` csomag a [GitHub kiadási oldaláról](https://github.com/SagerNet/sing-box/releases) tölthető le (`SFI-iphoneos-arm64.deb`). Az App Store- és TestFlight-kiadásokhoz képest ezen a változaton [Tailscale SSH-szerver](/configuration/endpoint/tailscale/#ssh_server) is futtatható az eszközön, az útválasztási és DNS-szabályokban pedig használható a [folyamatok szerinti illesztés](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` stb.).

#### 1.14.0-alpha.32

* A Dashboard támogatása az API szolgáltatásban **1**
* Új USB/IP-szolgáltatás **2**
* Javítások és fejlesztések

**1**:

A [sing-box API szolgáltatás](/configuration/service/api/) az új [`dashboard`](/configuration/service/api/#dashboard) beállítással mostantól letöltheti, frissítheti és közvetlenül a saját figyelőportján szolgálhatja ki a [sing-box-dashboard](/configuration/service/api/#dashboard) alkalmazást.

**2**:

Az új [USB/IP-szerver](/configuration/service/usbip-server/) és [USB/IP-kliens](/configuration/service/usbip-client/) szolgáltatások az [USB/IP](https://usbip.sourceforge.net/) protokollon keresztül exportálnak és importálnak USB-eszközöket. Alapjuk a [sing-usbip](https://github.com/SagerNet/sing-usbip), amely az eszközök menet közbeni csatlakoztatását is támogatja, és megőrzi a kompatibilitást a szabványos USB/IP-vel. A konfigurációban kiválasztott helyi eszközök (`provider: default`) exportálása Linuxon, Windowson és macOS-en parancssorból végezhető, és emelt szintű jogosultságot igényel. macOS-en emellett CGO-val fordított változat szükséges, és a System Integrity Protection funkciót is ki kell kapcsolni. A `provider: dynamic` beállítás esetén az eszközöket futás közben a macOS-es és androidos grafikus kliensek vagy a [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) adják át az API szolgáltatáson keresztül.

#### 1.14.0-alpha.31

* Javítások és fejlesztések

#### 1.14.0-alpha.30

* Bemutatkozik a sing-box API szolgáltatás **1**
* Apple és Android – bemutatkozik a távvezérlés **2**
* Bemutatkozik a sing-box Dashboard **3**
* Javítások és fejlesztések

**1**:

Az új [sing-box API szolgáltatás](/configuration/service/api/) egy gRPC-szerver a futó sing-box-példány megfigyeléséhez és vezérléséhez. Ugyanazt a felületet biztosítja, amelyet a grafikus kliensek helyben használnak. Elérhető a szolgáltatás állapota, a naplók, az outboundcsoportok kezelése (kiválasztás és URL-tesztek), a Clash mód, a kapcsolatkövetés, valamint többek között a hálózatminőség vizsgálata, a STUN-tesztek és a Tailscale-műveletek.

**2**:

Az Apple-platformokra és Androidra készült grafikus kliensekkel mostantól távoli, az API szolgáltatást futtató sing-box-példányokat is vezérelhet. A távoli szerverek URL-címét és titkát a beállításokban kezelheti. Ezután az áttekintés, a naplók, a kapcsolatok, a csoportok és az eszközök oldalán válthat a helyi szolgáltatás és a távoli példányok között.

**3**:

A [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) az API szolgáltatás új webes kliense, amely szinte ugyanazt a felhasználói élményt nyújtja, mint a grafikus kliensek. Nyilvános példánya a <http://sing-box-dashboard.sagernet.org> címen érhető el (rövid cím: dash.sing-box.app).

#### 1.14.0-alpha.29

* Javítások és fejlesztések

#### 1.13.13

* Javítások és fejlesztések

#### 1.14.0-alpha.27

* Új Tailscale SSH-szerver **1**
* Javítások és fejlesztések

**1**:

A [Tailscale](/configuration/endpoint/tailscale/#ssh_server)-végpontok új [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) mezőjével Tailscale SSH-szerver indítható a tailnet 22-es portján. A hozzáférést a Tailscale felügyeleti konzoljában megadott SSH-hozzáférési lista (ACL) szabályozza, amely minden kapcsolatot helyi felhasználóhoz rendel. A működés platformonként eltér, az iOS és a tvOS még nem támogatott. A mező értéke lehet `true` (ami megegyezik a `{ "enabled": true }` beállítással), vagy olyan objektum, amelyben a [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), a [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) és a [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) is megadható.

#### 1.14.0-alpha.26

* A gecko forgalomálcázás támogatása a Hysteria2-ben **1**
* Javítások és fejlesztések

**1**:

A [Hysteria2 inbound](/configuration/inbound/hysteria2/#obfstype) és [outbound](/configuration/outbound/hysteria2/#obfstype) a meglévő `salamander` mellett mostantól a `gecko` típust is támogatja a QUIC-forgalom álcázására. A Gecko esetén a [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (alapértelmezés szerint 512) és a [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (alapértelmezés szerint 1200) mező állítható be.

#### 1.14.0-alpha.25

* A Tailscale-végpont kapcsolatfelépítési mezői már nem számítanak elavultnak, a `control_http_client` mező megszűnt **1**
* Javítások és fejlesztések

**1**:

Eltávolítottuk a [Tailscale](/configuration/endpoint/tailscale/)-végpontok `1.14.0-alpha.13` verzióban bevezetett `control_http_client` mezőjét. A [kapcsolatfelépítési mezők](/configuration/endpoint/tailscale/#dial-mezők-dial-fields) ismét támogatottak, és már nem számítanak elavultnak.

#### 1.13.12

* naiveproxy frissítése (v148.0.7778.96-1)
* Javítások és fejlesztések

#### 1.14.0-alpha.22

* Hysteria Realm szolgáltatás és a NAT-átjárás támogatása a Hysteria2-ben **1**
* Javítások és fejlesztések

**1**:

Az új [Hysteria Realm szolgáltatás](/configuration/service/hysteria-realm/) a Hysteria2 NAT-átjárásához szükséges kapcsolatfelvételt segíti. A NAT mögötti Hysteria2-szerverek az új [`realm`](/configuration/inbound/hysteria2/#realm) inboundmezővel regisztrálnak a realmnél, a kliensek pedig az új [`realm`](/configuration/outbound/hysteria2/#realm) outboundmezővel csatlakoznak hozzájuk a realmen keresztül.

#### 1.14.0-alpha.21

* Testreszabható TUN DNS-mód és az interfész DNS-forgalmának alapértelmezett átirányítása **1**
* Új mDNS-szerver **2**
* Új DNS-szabályelem: `preferred_by` **3**
* Gépnévfeloldás a szomszédok adatai alapján a helyi DNS-szerveren **4**
* NaiveProxy frissítése (148.0.7778.96-1)
* További TLS spoof módszerek és az útválasztási szabályműveletek támogatása **5**
* Javítások és fejlesztések

**1**:

A TUN inbound két új beállítást kapott ([`dns_mode`](/configuration/inbound/tun/#dns_mode) és [`dns_address`](/configuration/inbound/tun/#dns_address)). Az alapértelmezett `hijack` mód mostantól a platform saját eszközeivel állítja be az interfész DNS-szerverét (Linuxon a `systemd-resolved` segítségével, Windowson és az Apple platformjain interfészenként), és rendszerszinten átirányítja a DNS-forgalmat. Ehhez Linuxon `iproute2` szabályt, az `auto_redirect` engedélyezésekor nftables DNAT-ot, Windowson pedig a `strict_route` engedélyezésekor WFP-szűrőket használ.

**2**:

Az új [mDNS-szerver](/configuration/dns/server/mdns/) csoportos küldéssel továbbítja a lekérdezéseket a helyi hálózaton. Az alapértelmezett [helyi DNS-szerver](/configuration/dns/server/local/) a `*.local.` neveket és az IPv4/IPv6 kapcsolati hatókörű címek fordított zónáit is feloldja.

**3**:

Az új [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS-szabályelem azokra a tartományokra illeszkedik, amelyeket a felsorolt DNS-szerverek előnyben részesítenek. Támogatott szervertípusok: `hosts`, `local`, `mdns`, `tailscale` és `resolved`. A [Tailscale](/configuration/dns/server/tailscale/), a [Hosts](/configuration/dns/server/hosts/) és a [Resolved](/configuration/dns/server/resolved/) példaoldalait is frissítettük. A korábbi `evaluate` + `ip_accept_any` + `respond` minta helyett ezt a szabályelemet használják.

**4**:

A helyi DNS-szerver új [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) beállításában utótagokat sorolhat fel, amelyek mindegyike `.` karakterrel kezdődik (például `[".", ".lan"]`). Ha egy ilyen utótag előtt egyetlen címkéből álló gépnév szerepel, a szerver az A/AAAA lekérdezésekre a [szomszédfeloldó](/configuration/shared/neighbor/) adataiból válaszol, és nem továbbítja a lekérdezést a felsőbb szintű szervernek.

**5**:

Új [hamisítási módszerek](/configuration/shared/tls/#spoof_method) érhetők el (`wrong-ack`, `wrong-md5` és `wrong-timestamp`). Az útválasztási szabályműveletek [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) és [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) mezőjével szabályonként, kimenő TLS-beállítások nélkül is használható a TLS spoof.

#### 1.14.0-alpha.20

* Javítások és fejlesztések

#### 1.14.0-alpha.19

* Megjegyzések megőrzése formázáskor
* Választható titkosítási, MAC- és kulcscsere-algoritmus az SSH outboundhoz **1**
* Időkorlát beállítása a DNS-lekérdezésekhez **2**
* Javítások és fejlesztések

**1**:

Lásd még: [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Az új [`dns.timeout`](/configuration/dns/#timeout) beállítás lekérdezésenként felülbírálható a [DNS-szabályművelettel](/configuration/dns/rule_action/#timeout) és a [`resolve` útválasztási szabályművelettel](/configuration/route/rule_action/#timeout). A [`domain_resolver`](/configuration/shared/dial/#domain_resolver) új `timeout` mezőt kapott.

#### 1.14.0-alpha.18

* A Windows TLS-motorjának támogatása **1**
* Javítások és fejlesztések

**1**:

A kimenő TLS [`engine`](/configuration/shared/tls/#engine) mezőjének új `windows` értékével a TLS-kézfogást az SSPI-n keresztül a Schannel végzi. Csak a Windows 17763-as és újabb buildjein érhető el (Windows 10 1809-es verzió, Windows Server 2019 vagy újabb rendszer). A TLS 1.3 csak Windows 11, Windows Server 2022 és újabb rendszereken használható.

#### 1.13.11

* Az 1.13.9 verzióban megjelent folyamatkeresési hiba javítása
* Javítások és fejlesztések

#### 1.14.0-alpha.16

* ACME-profil támogatása IP-címekhez kiállított tanúsítványokhoz **1**
* Javítások és fejlesztések

**1**:

Lásd az [ACME tanúsítványszolgáltató](/configuration/shared/certificate-provider/acme/#profile) leírását.

#### 1.13.10

* Az 1.13.9 verzióban megjelent folyamatkeresési hiba javítása

#### 1.14.0-alpha.15

* Keresési tartományok támogatása a Tailscale DNS-ben **1**
* Javítások és fejlesztések

**1**:

Lásd a [Tailscale DNS-szerver](/configuration/dns/server/tailscale/#accept_search_domain) leírását.

#### 1.13.9

* Javítások és fejlesztések

#### 1.14.0-alpha.13

* A HTTP-kliensek egységesítése **1**
* Az Apple HTTP- és TLS-motorjának támogatása **2**
* A HTTP/2 és a QUIC paramétereinek egységesítése **3**
* A TLS spoof támogatása **4**
* Javítások és fejlesztések

**1**:

Az új, legfelső szintű [`http_clients`](/configuration/shared/http-client/) beállításban újrafelhasználható HTTP-kliensek adhatók meg a motor, a verzió, a kapcsolatfelépítő, a TLS, a HTTP/2 és a QUIC paramétereivel. A kimenő HTTP-kéréseket küldő összetevők – a távoli szabálykészletek, az ACME és a Cloudflare Origin CA tanúsítványszolgáltatók, a DERP `verify_client_url` és a Tailscale `control_http_client` beállítása – mostantól beágyazott HTTP-kliensobjektumot vagy egy `http_clients` bejegyzés címkéjét fogadják el. Ezek váltják fel a korábban összetevőnként megadott kapcsolatfelépítési és TLS-mezőket.

A [`route.default_http_client`](/configuration/route/#default_http_client) választja ki a távoli szabálykészletek alapértelmezett HTTP-kliensét. Ha üres, az első `http_clients` bejegyzés lép érvénybe. Elavult a korábbi tartalékmegoldás, amely üres `http_clients` esetén az alapértelmezett outboundot használta. Ez a távoli szabálykészletek régi `download_detour` beállításával és a Tailscale-végpontok régi kapcsolatfelépítési mezőivel együtt megszűnik a sing-box 1.16.0 verziójában.

**2**:

Az Apple platformjain két külön helyen is kiválasztható az új `apple` motor.

* A [HTTP-kliens `engine` mezője](/configuration/shared/http-client/#engine) – a HTTP-kéréseket az `NSURLSession` kezeli.
* A kimenő TLS [`engine`](/configuration/shared/tls/#engine) mezője – közvetlen TCP-kapcsolatot használó TLS-klienseknél a TLS-kézfogást a `Network.framework` végzi.

Mindkét motorra platformfüggő korlátozások vonatkoznak, amelyeket az adott mező leírásában talál.

**3**:

A QUIC-alapú outboundok ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) és a HTTP/2-t vagy HTTP/3-at használó HTTP-kliensek mostantól közös [HTTP/2](/configuration/shared/http2/)- és [QUIC](/configuration/shared/quic/)-paramétereket használnak (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` és `disable_path_mtu_discovery`).

Ezzel elavultak a Hysteria v1 finomhangolására szolgáló `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` és `disable_mtu_discovery` mezők. A sing-box 1.16.0 verziójában megszűnnek.

**4**:

A kimenő TLS-beállítások az új [`spoof`](/configuration/shared/tls/#spoof) és [`spoof_method`](/configuration/shared/tls/#spoof_method) mezőkkel bővültek. Engedélyezésük esetén a kliens a valódi kézfogás előtt egy engedélyezett SNI-t tartalmazó hamis ClientHello üzenetet küld az SNI alapján szűrő köztes eszközök megtévesztésére. Linuxon és macOS-en `CAP_NET_RAW` és `CAP_NET_ADMIN` vagy root jogosultság, Windowson rendszergazdai jogosultság szükséges (az ARM64 nem támogatott). A kliens elutasítja az IP-címként megadott szerverneveket.

#### 1.14.0-alpha.12

* A fake-ip DNS-szerver mostantól helyesen SUCCESS választ ad, ha a címtípus nincs beállítva
* Javítások és fejlesztések

#### 1.13.8

* naiveproxy frissítése (v147.0.7727.49-1)
* A fake-ip DNS-szerver mostantól helyesen SUCCESS választ ad, ha a címtípus nincs beállítva
* Javítások és fejlesztések

#### 1.14.0-alpha.11

* Optimista DNS-gyorsítótárazás **1**
* NaiveProxy frissítése (147.0.7727.49)
* Javítások és fejlesztések

**1**:

Az optimista DNS-gyorsítótár azonnal visszaadja a lejárt választ, miközben a háttérben frissíti azt. Így ismételt lekérdezéseknél csökkennek a kiugróan hosszú válaszidők. A DNS-beállítások között az [`optimistic`](/configuration/dns/#optimistic) kapcsolóval engedélyezhető, az új [`store_dns`](/configuration/experimental/cache-file/#store_dns) gyorsítótárfájl-beállítással pedig újraindítás után is megőrizhető a tartalma. A DNS-szabályműveletekben és a `resolve` útválasztási szabályműveletben a [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) mezővel lekérdezésenként is kikapcsolható.

Ezzel elavulttá vált az `independent_cache` DNS-beállítás és a `store_rdrc` gyorsítótárfájl-beállítás (utóbbit a `store_dns` váltja fel). Mindkettő megszűnik a sing-box 1.16.0 verziójában. Lásd a [Migráció](/migration/#a-független-dns-gyorsítótár-átállítása-migrate-independent-dns-cache) című útmutatót.

#### 1.14.0-alpha.10

* Új `evaluate` DNS-szabályművelet és válaszillesztési mezők **1**
* Az `ip_version` és a `query_type` mostantól a belső DNS-lekérdezésekre is érvényes **2**
* Új `package_name_regex` szabályelem az útválasztási, a DNS- és a fejléc nélküli szabályokban **3**
* Új cloudflared inbound **4**
* Javítások és fejlesztések

**1**:

A válaszillesztési mezők ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) és [`response_extra`](/configuration/dns/rule/#response_extra)) a kiértékelt DNS-válaszra illeszkednek. Használatukat az új [`match_response`](/configuration/dns/rule/#match_response) mező engedélyezi, értéküket egy korábbi [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS-szabályművelet adja meg. A kiértékelt válasz a [`respond`](/configuration/dns/rule_action/#respond) művelettel közvetlenül is visszaadható.

Ezzel elavulttá váltak a DNS-szabályok régi címszűrő mezői (`ip_cidr` és `ip_is_private` a `match_response` nélkül), a DNS-szabályműveletek régi `strategy` beállítása és a régi `rule_set_ip_cidr_accept_empty` DNS-szabályelem. Mindhárom megszűnik a sing-box 1.16.0 verziójában. Lásd a [Migráció](/migration/#a-címszűrő-mezők-átállítása-válaszillesztésre-migrate-address-filter-fields-to-response-matching) című útmutatót.

**2**:

A DNS-szabályok `ip_version` és `query_type` mezője, valamint a hivatkozott szabálykészletek `query_type` mezője mostantól a DNS-szabályok minden kiértékelésekor érvényesül. Ez azokra a belső tartományfeloldásokra is vonatkozik, amelyek nem céloznak meg konkrét DNS-szervert (például a `resolve` útválasztási szabályművelet, ha nincs megadva a `server`). Ezek a mezők már nem használhatók egy DNS-konfigurációban a **1**. pontban elavultnak jelölt DNS-mezők egyikével sem. A sing-box indításkor elutasítja az ilyen konfigurációt. Lásd a [Migráció](/migration/#az-ip_version-és-query_type-viselkedésének-változásai-a-dns-szabályokban-ip_version-and-query_type-behavior-changes-in-dns-rules) című útmutatót.

**3**:

Lásd az [Útválasztási szabály](/configuration/route/rule/#package_name_regex), a [DNS-szabály](/configuration/dns/rule/#package_name_regex) és a [Fejléc nélküli szabály](/configuration/rule-set/headless-rule/#package_name_regex) leírását.

**4**:

Lásd a [Cloudflared](/configuration/inbound/cloudflared/) leírását.

#### 1.13.7

* Javítások és fejlesztések

#### 1.13.6

* Javítások és fejlesztések

#### 1.14.0-alpha.8

* BBR-profil és véletlenszerű portváltási időköz a Hysteria2-ben **1**
* Javítások és fejlesztések

**1**:

Lásd a [Hysteria2 inbound](/configuration/inbound/hysteria2/#bbr_profile) és a [Hysteria2 outbound](/configuration/outbound/hysteria2/#bbr_profile) leírását.

#### 1.13.5

* Javítások és fejlesztések

#### 1.14.0-alpha.7

* Javítások és fejlesztések

#### 1.13.4

* Javítások és fejlesztések

#### 1.14.0-alpha.4

* Az ACME-támogatás átszervezése a tanúsítványszolgáltatók rendszerébe **1**
* Új Cloudflare Origin CA tanúsítványszolgáltató **2**
* Új Tailscale tanúsítványszolgáltató **3**
* Javítások és fejlesztések

**1**:

Lásd a [Tanúsítványszolgáltató](/configuration/shared/certificate-provider/) leírását és a [Migráció](/migration/#a-beágyazott-acme-átállítása-tanúsítványszolgáltatóra-migrate-inline-acme-to-certificate-provider) című útmutatót.

**2**:

Lásd a [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) leírását.

**3**:

Lásd még: [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Új APK-csomagok OpenWrt és Alpine rendszerekhez **1**
* A macOS 10.13 High Sierra támogatásának visszaállítása **2**
* WebSocket-támogatás a Responses API-hoz az OCM szolgáltatásban **3**
* Javítások és fejlesztések

**1**:

Az Alpine APK-fájlok nevében `linux` szerepel, így megkülönböztethetők az `openwrt` előtagú OpenWrt APK-fájloktól.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

A régebbi macOS-verziókhoz készült, `-legacy-macos-10.13` utótagú binárisok mostantól a macOS 10.13 High Sierrát is támogatják. A fordításhoz a Go 1.25 verzióját használtuk a [SagerNet/go](https://github.com/SagerNet/go) javításaival.

**3**:

Lásd az [OCM](/configuration/service/ocm) leírását.

#### 1.12.24

* Javítások és fejlesztések

#### 1.14.0-alpha.2

* Új APK-csomagok OpenWrt és Alpine rendszerekhez **1**
* A macOS 10.13 High Sierra támogatásának visszaállítása **2**
* WebSocket-támogatás a Responses API-hoz az OCM szolgáltatásban **3**
* Javítások és fejlesztések

**1**:

Az Alpine APK-fájlok nevében `linux` szerepel, így megkülönböztethetők az `openwrt` előtagú OpenWrt APK-fájloktól.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

A régebbi macOS-verziókhoz készült, `-legacy-macos-10.13` utótagú binárisok mostantól a macOS 10.13 High Sierrát is támogatják. A fordításhoz a Go 1.25 verzióját használtuk a [SagerNet/go](https://github.com/SagerNet/go) javításaival.

**3**:

Lásd az [OCM](/configuration/service/ocm) leírását.

#### 1.14.0-alpha.1

* Új szabályelemek: `source_mac_address` és `source_hostname` **1**
* Új TUN-beállítások: `include_mac_address` és `exclude_mac_address` **2**
* NaiveProxy frissítése (145.0.7632.159) **3**
* Javítások és fejlesztések

**1**:

Új szabályelemekkel MAC-cím és gépnév alapján azonosíthatók a helyi hálózat eszközei a szomszédok feloldása révén. Linuxon és macOS-en, valamint az androidos és a macOS-es grafikus kliensekben támogatott.

Lásd az [Útválasztási szabály](/configuration/route/rule/#source_mac_address), a [DNS-szabály](/configuration/dns/rule/#source_mac_address) és a [Szomszédok feloldása](/configuration/shared/neighbor/) leírását.

**2**:

MAC-cím alapján korlátozható, hogy mely eszközökre terjedjen ki a TUN útválasztása, illetve melyeket zárja ki. Csak Linuxon támogatott, ha az `auto_route` és az `auto_redirect` is engedélyezve van.

Lásd a [TUN](/configuration/inbound/tun/#include_mac_address) leírását.

**3**:

A Chromium kódbázisának ezt a frissítését a Project S tartja karban. Nem hivatalos NaiveProxy-frissítés.

#### 1.13.2

* Javítások és fejlesztések

#### 1.13.1

* Javítások és fejlesztések

#### 1.12.14

* Javítások átültetése korábbi verziókra

#### 1.13.0

Fontos változások az 1.12 verzió óta:

* Új NaiveProxy outbound **1**
* Az előzetes illesztés támogatása az `auto_redirect` használatakor **2**
* Az `auto_redirect` továbbfejlesztése **3**
* A Chrome Root Store választható tanúsítványtárként **4**
* Új beállítások az ACME DNS-01 ellenőrzés szolgáltatóihoz **5**
* A Wi-Fi állapotának lekérdezése Linuxon és Windowson **6**
* Új TLS-beállítások a görbék sorrendjéhez, a nyilvános kulcs SHA-256-kivonatának rögzítéséhez, az mTLS-hez és az ECH `query_server_name` mezőjéhez **7**
* A kTLS támogatása **8**
* Az ICMP echo (ping) proxyzása **9**
* Új szabályelemek: `interface_address`, `network_interface_address` és `default_interface_address` **10**
* Új útválasztási szabályelem: `preferred_by` **11**
* A `local` DNS-szerver fejlesztései **12**
* Új beállítások a figyelési és kapcsolatfelépítési mezőkhöz: `disable_tcp_keep_alive`, `tcp_keep_alive` és `tcp_keep_alive_interval` **13**
* Új `bind_address_no_port` beállítás a kapcsolatfelépítési mezők között **14**
* A rendszerinterfész, a közvetítőszerver és a meghirdetett címkék beállítása a Tailscale-végponton **15**
* Új Claude Code Multiplexer szolgáltatás **16**
* Új OpenAI Codex Multiplexer szolgáltatás **17**
* Az Apple-platformok és az Android grafikus felületének átdolgozása
* A konfigurációk megosztása [QRS](https://github.com/qifi-dev/qrs) segítségével Apple-platformokon és Androidon
* A VPN észlelésének megakadályozása Xposeddel Androidon
* A go1.23 támogatásának megszüntetése **18**
* Az Android 5.0 támogatásának megszüntetése **19**
* uTLS frissítése (v1.8.2) **20**
* quic-go frissítése (v0.59.0)
* gVisor frissítése (v20250811)
* Tailscale frissítése (v1.92.4)

**1**:

A NaiveProxy outbound mostantól támogatja a QUIC-ot, az ECH-t, az UDP TCP-n keresztüli továbbítását és a QUIC torlódásvezérlésének beállítását.

Csak az Apple platformjain, Androidon, Windowson és néhány Linux-architektúrán érhető el. Minden Windows-kiadás tartalmazza a `libcronet.dll` fájlt. Győződjön meg arról, hogy ez a fájl a `sing-box.exe` fájllal azonos könyvtárban vagy a `PATH` változóban felsorolt könyvtárak egyikében található.

Lásd a [NaiveProxy outbound](/configuration/outbound/naive/) leírását.

**2**:

Az `auto_redirect` mostantól lehetővé teszi, hogy az útválasztási szabályok alapján egyes kapcsolatok megkerüljék a sing-boxot.

Ehhez bevezettük az új `bypass` szabályműveletet. Ha a szabály már az előzetes illesztés során illeszkedik, a kapcsolat közvetlenül, a sing-box megkerülésével jön létre.

A funkcióhoz Linux és engedélyezett `auto_redirect` szükséges.

Lásd az [Előzetes illesztés](/configuration/shared/pre-match/) és a [Szabályművelet](/configuration/route/rule_action/#bypass) leírását.

**3**:

A kompatibilitási problémák megoldására az `auto_redirect` mostantól alapértelmezés szerint elutasítja az MPTCP-kapcsolatokat. Az új `exclude_mptcp` beállítással ehelyett engedélyezheti, hogy ezek a kapcsolatok megkerüljék a sing-boxot.

Az új tartalék iproute2-szabályt a rendszer az alapértelmezett szabályai (32766: main, 32767: default) után vizsgálja. Ha a rendszer útválasztási tábláiban nincs megfelelő útvonal, a forgalom így a sing-box táblájához kerül. A szabály indexe az `auto_redirect_iproute2_fallback_rule_index` beállítással módosítható (alapértéke 32768).

Lásd a [TUN](/configuration/inbound/tun/#exclude_mptcp) leírását.

**4**:

A `mozilla` mellett mostantól a `chrome` is választható tanúsítványtárként. Mindkét tár kiszűri a kínai székhelyű hitelesítésszolgáltatók tanúsítványait.

Lásd a [Tanúsítvány](/configuration/certificate/#store) leírását.

**5**:

Lásd a [DNS-01 ellenőrzés](/configuration/shared/dns01_challenge/) leírását.

**6**:

A sing-box mostantól Linuxon és Windowson is figyelheti a Wi-Fi állapotát, így a `wifi_ssid` és a `wifi_bssid` alapján is megadhatók útválasztási szabályok.

Lásd [A Wi-Fi állapota](/configuration/shared/wifi-state/) című részt.

**7**:

Lásd a [TLS](/configuration/shared/tls/) leírását.

**8**:

A TLS inbound új beállításai a `kernel_tx` és a `kernel_rx`. Linux 5.1 vagy újabb rendszeren TLS 1.3 használatakor a `splice(2)` segítségével a rendszermag veheti át a TLS-feldolgozást.

Lásd a [TLS](/configuration/shared/tls/) leírását.

**9**:

A sing-box mostantól ICMP echo (ping) kéréseket is továbbíthat proxyn keresztül. Az útválasztási szabályokban új hálózattípus érhető el (`icmp`). A továbbítás TUN, WireGuard és Tailscale inboundokból Direct, WireGuard és Tailscale outboundokba támogatott. A `reject` művelet is képes válaszolni az ICMP echo kérésekre.

**10**:

Új szabályelemekkel az interfészek IP-címei alapján is végezhető illesztés az útválasztási szabályokban, a DNS-szabályokban és a szabálykészletekben.

**11**:

Az outboundok által előnyben részesített útvonalakra illeszkedik. A Tailscale esetében ezek a MagicDNS-tartományok és a társak engedélyezett IP-címei, a WireGuard esetében a társak engedélyezett IP-címei.

**12**:

A `local` DNS-szerver mostantól a platform saját névfeloldását használja. Az Apple platformjain ez a `getaddrinfo`/libresolv, Linuxon a systemd-resolved D-Bus-felülete. Az új `prefer_go` beállítással kikapcsolható ez a viselkedés.

Lásd a [Helyi DNS](/configuration/dns/server/local/) leírását.

**13**:

A TCP-kapcsolatok életben tartásának alapértelmezett kezdeti várakozási ideje 10 percről 5 percre csökkent.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#tcp_keep_alive) leírását.

**14**:

A forráscím kifejezett megadásakor mostantól használható a Linux `IP_BIND_ADDRESS_NO_PORT` socketbeállítása.

Így több kapcsolat is használhatja ugyanazt a forrásportot, ami sok egyidejű proxykapcsolat esetén javítja a skálázhatóságot.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#bind_address_no_port) leírását.

**15**:

A Tailscale-végpont mostantól TUN-interfészt hozhat létre a rendszerben a forgalom közvetlen kezeléséhez. A bejövő közvetítőkapcsolatokhoz két új beállítás érhető el (`relay_server_port` és `relay_server_static_endpoints`). Az új `advertise_tags` beállítással ACL-címkék hirdethetők meg.

Lásd a [Tailscale-végpont](/configuration/endpoint/tailscale/) leírását.

**16**:

A CCM (Claude Code Multiplexer) szolgáltatással egyéni tokenek révén távolról is hozzáférhet helyi Claude Code-előfizetéséhez, így a távoli klienseken nincs szükség OAuth-hitelesítésre.

Lásd a [CCM](/configuration/service/ccm) leírását.

**17**:

Lásd az [OCM](/configuration/service/ocm) leírását.

**18**:

Karbantartási nehézségek miatt a sing-box 1.13.0 fordításához legalább a Go 1.24 szükséges.

**19**:

Karbantartási nehézségek miatt a sing-box 1.13.0 lesz az utolsó verzió, amely támogatja az Android 5.0 rendszert, és ez is csak külön, régi rendszerekhez készült kiadásban (`-legacy-android-5` utótaggal).

Az önálló binárisok futtatásához mostantól legalább Android 6.0 szükséges, mivel a Termux Android 7.0 vagy újabb rendszert igényel.

**20**:

Ez a frissítés pótolja a Chrome 120 és újabb verziók ujjlenyomatából hiányzó kitöltési bővítményt.

A dokumentációt is kiegészítettük az uTLS ujjlenyomat alapján történő azonosíthatóságára vonatkozó figyelmeztetéssel. Alapvető felépítésbeli korlátai miatt az uTLS használatát nem javasoljuk a cenzúra megkerülésére. A TLS-ujjlenyomat alapján történő azonosítás ellen használja a NaiveProxyt.

#### 1.12.23

* Javítások és fejlesztések

#### 1.13.0-rc.5

* A NaiveProxy outbound támogatása `mipsle`, `mips64le`, `riscv64` és `loong64` architektúrákon

#### 1.12.22

* Javítások és fejlesztések

#### 1.13.0-rc.3

* Javítások és fejlesztések

#### 1.12.21

* Javítások és fejlesztések

#### 1.13.0-rc.2

* Javítások és fejlesztések

#### 1.12.20

* Javítások és fejlesztések

#### 1.13.0-rc.1

* Javítások és fejlesztések

#### 1.12.19

* Javítások és fejlesztések

#### 1.13.0-beta.8

* Tartalék útválasztási szabály az `auto_redirect` beállításhoz **1**
* Javítások és fejlesztések

**1**:

Az új tartalék iproute2-szabályt a rendszer az alapértelmezett szabályai (32766: main, 32767: default) után vizsgálja. Ha a rendszer útválasztási tábláiban nincs megfelelő útvonal, a forgalom így a sing-box táblájához kerül.

A szabály indexe az `auto_redirect_iproute2_fallback_rule_index` beállítással módosítható (alapértéke 32768).

#### 1.12.18

* Tartalék útválasztási szabály az `auto_redirect` beállításhoz **1**
* Javítások és fejlesztések

**1**:

Az új tartalék iproute2-szabályt a rendszer az alapértelmezett szabályai (32766: main, 32767: default) után vizsgálja. Ha a rendszer útválasztási tábláiban nincs megfelelő útvonal, a forgalom így a sing-box táblájához kerül.

A szabály indexe az `auto_redirect_iproute2_fallback_rule_index` beállítással módosítható (alapértéke 32768).

#### 1.13.0-beta.6

* uTLS frissítése (v1.8.2) **1**
* Javítások és fejlesztések

**1**:

Ez a frissítés pótolja a Chrome 120 és újabb verziók ujjlenyomatából hiányzó kitöltési bővítményt.

A dokumentációt is kiegészítettük az uTLS ujjlenyomat alapján történő azonosíthatóságára vonatkozó figyelmeztetéssel. Alapvető felépítésbeli korlátai miatt az uTLS használatát nem javasoljuk a cenzúra megkerülésére. A TLS-ujjlenyomat alapján történő azonosítás ellen használja a NaiveProxyt.

#### 1.12.17

* uTLS frissítése (v1.8.2) **1**
* Javítások és fejlesztések

**1**:

Ez a frissítés pótolja a Chrome 120 és újabb verziók ujjlenyomatából hiányzó kitöltési bővítményt.

A dokumentációt is kiegészítettük az uTLS ujjlenyomat alapján történő azonosíthatóságára vonatkozó figyelmeztetéssel. Alapvető felépítésbeli korlátai miatt az uTLS használatát nem javasoljuk a cenzúra megkerülésére. A TLS-ujjlenyomat alapján történő azonosítás ellen használja a NaiveProxyt.

#### 1.13.0-beta.5

* Javítások és fejlesztések

#### 1.12.16

* Javítások és fejlesztések

#### 1.13.0-beta.4

* A konfigurációk megosztása [QRS](https://github.com/qifi-dev/qrs) segítségével Apple-platformokon és Androidon
* A VPN észlelésének megakadályozása Xposeddel Androidon
* quic-go frissítése (v0.59.0)
* Javítások és fejlesztések

#### 1.13.0-beta.2

* Új `bind_address_no_port` beállítás a kapcsolatfelépítési mezők között **1**
* Javítások és fejlesztések

**1**:

A forráscím kifejezett megadásakor mostantól használható a Linux `IP_BIND_ADDRESS_NO_PORT` socketbeállítása.

Így több kapcsolat is használhatja ugyanazt a forrásportot, ami sok egyidejű proxykapcsolat esetén javítja a skálázhatóságot.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#bind_address_no_port) leírását.

#### 1.13.0-beta.1

* Rendszerinterfész támogatása a Tailscale-végponton **1**
* Javítások és fejlesztések

**1**:

A Tailscale-végpont mostantól TUN-interfészt hozhat létre a rendszerben a forgalom közvetlen kezeléséhez.

Lásd a [Tailscale-végpont](/configuration/endpoint/tailscale/#system_interface) leírását.

#### 1.12.15

* Javítások és fejlesztések

#### 1.13.0-alpha.36

* A quic-go visszaállítása a v0.57.1 verzióra
* Javítások és fejlesztések

#### 1.13.0-alpha.35

* Az előzetes illesztés támogatása az `auto_redirect` használatakor **1**
* Javítások és fejlesztések

**1**:

Az `auto_redirect` mostantól lehetővé teszi, hogy az útválasztási szabályok alapján egyes kapcsolatok megkerüljék a sing-boxot.

Ehhez bevezettük az új `bypass` szabályműveletet. Ha a szabály már az előzetes illesztés során illeszkedik, a kapcsolat közvetlenül, a sing-box megkerülésével jön létre.

A funkcióhoz Linux és engedélyezett `auto_redirect` szükséges.

Lásd az [Előzetes illesztés](/configuration/shared/pre-match/) és a [Szabályművelet](/configuration/route/rule_action/#bypass) leírását.

#### 1.13.0-alpha.34

* A Chrome Root Store választható tanúsítványtárként **1**
* Új beállítások az ACME DNS-01 ellenőrzés szolgáltatóihoz **2**
* A Wi-Fi állapotának lekérdezése Linuxon és Windowson **3**
* naiveproxy frissítése (143.0.7499.109)
* quic-go frissítése (v0.58.0)
* tailscale frissítése (v1.92.4)
* A go1.23 támogatásának megszüntetése **4**
* Az Android 5.0 támogatásának megszüntetése **5**

**1**:

A `mozilla` mellett mostantól a `chrome` is választható tanúsítványtárként. Mindkét tár kiszűri a kínai székhelyű hitelesítésszolgáltatók tanúsítványait.

Lásd a [Tanúsítvány](/configuration/certificate/#store) leírását.

**2**:

Lásd a [DNS-01 ellenőrzés](/configuration/shared/dns01_challenge/) leírását.

**3**:

A sing-box mostantól Linuxon és Windowson is figyelheti a Wi-Fi állapotát, így a `wifi_ssid` és a `wifi_bssid` alapján is megadhatók útválasztási szabályok.

Lásd [A Wi-Fi állapota](/configuration/shared/wifi-state/) című részt.

**4**:

Karbantartási nehézségek miatt a sing-box 1.13.0 fordításához legalább a Go 1.24 szükséges.

**5**:

Karbantartási nehézségek miatt a sing-box 1.13.0 lesz az utolsó verzió, amely támogatja az Android 5.0 rendszert, és ez is csak külön, régi rendszerekhez készült kiadásban (`-legacy-android-5` utótaggal).

Az önálló binárisok futtatásához mostantól legalább Android 6.0 szükséges, mivel a Termux Android 7.0 vagy újabb rendszert igényel.

#### 1.12.14

* Javítások és fejlesztések

#### 1.13.0-alpha.33

* Javítások és fejlesztések

#### 1.13.0-alpha.32

* A NaiveProxy outbound `certificate_public_key_sha256` beállításának eltávolítása **1**
* Javítások és fejlesztések

**1**:

Az önaláírt tanúsítványok jelentősen megváltoztatják a forgalom jellemzőit, ami meghiúsítja a NaiveProxy tervezésének egyik fő célját, a forgalomelemzés elleni védelmet. Emiatt és a karbantartási költségek miatt indokolatlan az önaláírt tanúsítványok használatát egyszerűsítő `certificate_public_key_sha256` beállítás további támogatása.

#### 1.13.0-alpha.31

* QUIC-támogatás a NaiveProxy outboundban **1**
* Beállítható QUIC-torlódásvezérlés a NaiveProxyban **2**
* Javítások és fejlesztések

**1**:

A NaiveProxy outbound mostantól támogatja a QUIC-ot.

Lásd a [NaiveProxy outbound](/configuration/outbound/naive/#quic) leírását.

**2**:

A NaiveProxy inbound és outbound esetén mostantól kiválasztható a QUIC torlódásvezérlési algoritmusa, többek között a BBR és a BBRv2 is.

Lásd a [NaiveProxy inbound](/configuration/inbound/naive/#quic_congestion_control) és a [NaiveProxy outbound](/configuration/outbound/naive/#quic_congestion_control) leírását.

#### 1.13.0-alpha.30

* ECH-támogatás a NaiveProxy outboundban **1**
* Új beállítás: `tls.ech.query_server_name` **2**
* A NaiveProxy outbound javítása Windowson **3**
* Új OpenAI Codex Multiplexer szolgáltatás **4**
* Javítások és fejlesztések

**1**:

Lásd a [NaiveProxy outbound](/configuration/outbound/naive/#tls) leírását.

**2**:

Lásd a [TLS](/configuration/shared/tls/#query_server_name) leírását.

**3**:

Minden Windows-kiadás tartalmazza a `libcronet.dll` fájlt. Győződjön meg arról, hogy ez a fájl a `sing-box.exe` fájllal azonos könyvtárban vagy a `PATH` változóban felsorolt könyvtárak egyikében található.

**4**:

Lásd az [OCM](/configuration/service/ocm) leírását.

#### 1.13.0-alpha.29

* UDP továbbítása TCP-n keresztül a NaiveProxy outboundban **1**
* Javítások és fejlesztések

**1**:

Lásd a [NaiveProxy outbound](/configuration/outbound/naive/#udp_over_tcp) leírását.

#### 1.13.0-alpha.28

* Új NaiveProxy outbound **1**
* Új kapcsolatfelépítési beállítások: `disable_tcp_keep_alive`, `tcp_keep_alive` és `tcp_keep_alive_interval` **2**
* A TCP-kapcsolatok életben tartásának alapértelmezett kezdeti várakozási ideje 10 percről 5 percre csökkent
* quic-go frissítése (v0.57.1)
* Javítások és fejlesztések

**1**:

Csak az Apple platformjain, Androidon, Windowson és néhány Linux-architektúrán érhető el.

Lásd a [NaiveProxy outbound](/configuration/outbound/naive/) leírását.

**2**:

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#tcp_keep_alive) leírását.

* __Sajnos egy nem műszaki jellegű akadály miatt jelenleg nem tudjuk elvégeztetni az Apple-lel az önálló macOS-kliens hitelesítését. Mivel a rendszerbővítmények működéséhez aláírás szükséges, átmenetileg fel kellett függesztenünk a kiadását.__

__Tervezzük az App Store-os közzétételi probléma megoldását és egy új, önálló asztali kliens kiadását. Addig csak a TestFlighton érhetők el a kliensek, kivéve, ha Ön az Apple Developer Program tagja, és forráskódból fordítja le őket.__

#### 1.12.13

* A Naive inbound javítása
* Javítások és fejlesztések

__Sajnos egy nem műszaki jellegű akadály miatt jelenleg nem tudjuk elvégeztetni az Apple-lel az önálló macOS-kliens hitelesítését. Mivel a rendszerbővítmények működéséhez aláírás szükséges, átmenetileg fel kellett függesztenünk a kiadását.__

__Tervezzük az App Store-os közzétételi probléma megoldását és egy új, önálló asztali kliens kiadását. Addig csak a TestFlighton érhetők el a kliensek, kivéve, ha Ön az Apple Developer Program tagja, és forráskódból fordítja le őket.__

#### 1.12.12

* Javítások és fejlesztések

#### 1.13.0-alpha.26

* quic-go frissítése (v0.55.0)
* Memóriaszivárgás javítása a Hysteria2-ben
* Javítások és fejlesztések

#### 1.12.11

* Javítások és fejlesztések

#### 1.13.0-alpha.24

* Új Claude Code Multiplexer szolgáltatás **1**
* Javítások és fejlesztések

**1**:

A CCM (Claude Code Multiplexer) szolgáltatással egyéni tokenek révén távolról is hozzáférhet helyi Claude Code-előfizetéséhez, így a távoli klienseken nincs szükség OAuth-hitelesítésre.

Lásd a [CCM](/configuration/service/ccm) leírását.

#### 1.13.0-alpha.23

* Az MPTCP-kompatibilitás javítása **1**
* Javítások és fejlesztések

**1**:

A kompatibilitási problémák megoldására az `auto_redirect` mostantól alapértelmezés szerint elutasítja az MPTCP-kapcsolatokat, de az új `exclude_mptcp` beállítással engedélyezheti, hogy ezek a kapcsolatok megkerüljék a sing-boxot.

Lásd a [TUN](/configuration/inbound/tun/#exclude_mptcp) leírását.

#### 1.13.0-alpha.22

* uTLS frissítése (v1.8.1) **1**
* Javítások és fejlesztések

**1**:

Ez a frissítés egy kritikus hibát javít, amely felismerhetővé tehette az utánzott Chrome-ujjlenyomatokat. Részletek: <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* uTLS frissítése (v1.8.1) **1**
* Javítások és fejlesztések

**1**:

Ez a frissítés egy kritikus hibát javít, amely felismerhetővé tehette az utánzott Chrome-ujjlenyomatokat. Részletek: <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* A hiányzó mTLS-támogatás pótlása a kliensbeállításokban **1**
* Javítások és fejlesztések

Lásd a [TLS](/configuration/shared/tls/) leírását.

#### 1.12.9

* Javítások és fejlesztések

#### 1.13.0-alpha.16

* Új TLS-beállítások a görbék sorrendjéhez, a nyilvános kulcs SHA-256-kivonatának rögzítéséhez és az mTLS-hez **1**
* Javítások és fejlesztések

Lásd a [TLS](/configuration/shared/tls/) leírását.

#### 1.13.0-alpha.15

* quic-go frissítése (v0.54.0)
* gVisor frissítése (v20250811)
* Tailscale frissítése (v1.86.5)
* Javítások és fejlesztések

#### 1.12.8

* Javítások és fejlesztések

#### 1.13.0-alpha.11

* Javítások és fejlesztések

#### 1.12.5

* Javítások és fejlesztések

#### 1.13.0-alpha.10

* A kTLS-támogatás fejlesztése **1**
* Javítások és fejlesztések

**1**:

A kTLS mostantól az uTLS kivételével az egyedi TLS-megvalósításokkal is kompatibilis.

#### 1.12.4

* Javítások és fejlesztések

#### 1.12.3

* Javítások és fejlesztések

#### 1.12.2

* Javítások és fejlesztések

#### 1.12.1

* Javítások és fejlesztések

#### 1.12.0

* A DNS-szerverek átdolgozása **1**
* Új tartományfeloldási beállítások**2**
* A TLS-üzenetek és TLS-rekordok darabolásának támogatása az útválasztási és kimenő TLS-beállításokban **3**
* Új tanúsítványbeállítások **4**
* Új Tailscale-végpont és Tailscale DNS-szerver **5**
* A go1.22 támogatásának megszüntetése **6**
* Az AnyTLS protokoll támogatása **7**
* Áttérés a szabványos könyvtár ECH-megvalósítására **8**
* Az NTP protokoll felismerése **9**
* Helyettesítő karakterek támogatása az SNI-ben a ShadowTLS inboundnál **10**
* Az `auto_redirect` továbbfejlesztése **11**
* Új vezérlési beállítások a figyelőkhöz **12**
* Új DERP szolgáltatás **13**
* Új Resolved szolgáltatás és DNS-szerver **14**
* Új SSM API szolgáltatás **15**
* Visszacsatolási cím támogatása a TUN-ban **16**
* A TUN teljesítményének javítása az Apple platformjain **17**
* quic-go frissítése (v0.52.0)
* gVisor frissítése (20250319.0)
* A grafikus kliensek áruházi elérhetőségének frissítése **18**

**1**:

Átdolgoztuk a DNS-szervereket a jobb teljesítmény és skálázhatóság érdekében.

Lásd a [DNS-szerver](/configuration/dns/server/) leírását.

Az átálláshoz lásd az [Áttérés az új DNS-szerverformátumokra](/migration/#áttérés-az-új-dns-kiszolgáló-formátumokra-migrate-to-new-dns-server-formats) című részt.

A régi formátumok támogatása a sing-box 1.14.0 verziójában megszűnik.

**2**:

A régi `outbound` DNS-szabályok elavultak, és az új `domain_resolver` beállítással válthatók ki.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#domain_resolver) és az [Útválasztás](/configuration/route/#default_domain_resolver) leírását.

Az átálláshoz lásd [Az outbound DNS-szabályelemek átállítása tartományfeloldóra](/migration/#az-outbound-dns-szabályelemek-átállítása-tartományfeloldóra-migrate-outbound-dns-rule-items-to-domain-resolver) című részt.

**3**:

Lásd az [Útválasztási művelet](/configuration/route/rule_action/#tls_fragment) és a [TLS](/configuration/shared/tls/) leírását.

**4**:

Az új tanúsítványbeállításokkal kezelheti a megbízható X.509-es hitelesítésszolgáltatói tanúsítványok alapértelmezett listáját.

Javítottuk azt a hibát, amely miatt a Go helytelenül olvasta be az Android megbízható tanúsítványait a rendszer tanúsítványlistájából.

Használhatja helyette a Mozilla tanúsítványlistáját (Mozilla Included List), vagy saját maga is hozzáadhat megbízható tanúsítványokat.

Lásd a [Tanúsítvány](/configuration/certificate/) leírását.

**5**:

Lásd még: [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Karbantartási nehézségek miatt a sing-box 1.12.0 fordításához legalább a Go 1.23 szükséges.

A Windows 7 felhasználóinak szánt binárisokat továbbra is a Go 1.23 verziójával és a [MetaCubeX/go](https://github.com/MetaCubeX/go) javításaival fordítjuk.

**7**:

Az új AnyTLS protokoll a készítői szerint kevésbé felismerhetővé teszi a TLS-proxyk forgalmát, és új multiplexelési eljárást is kínál.

Lásd az [AnyTLS inbound](/configuration/inbound/anytls/) és az [AnyTLS outbound](/configuration/outbound/anytls/) leírását.

**8**:

Lásd a [TLS](/configuration/shared/tls) leírását.

A `with_ech` fordítási címkére már nincs szükség, ezért eltávolítottuk.

**9**:

Lásd a [Protokollfelismerés](/configuration/route/sniff/) leírását.

**10**:

Lásd még: [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Az `auto_redirect` mostantól megoldja a TUN és a Docker bridge hálózatai közötti kompatibilitási problémákat. Lásd a [TUN](/configuration/inbound/tun/#auto_redirect) leírását.

**12**:

A figyelési mezők között mostantól a `bind_interface`, a `routing_mark` és a `reuse_addr` is megadható.

Lásd a [Figyelési mezők](/configuration/shared/listen/) leírását.

**13**:

A DERP szolgáltatás a [derperhez](https://pkg.go.dev/tailscale.com/cmd/derper) hasonló Tailscale DERP-szerver.

Lásd a [DERP szolgáltatás](/configuration/service/derp/) leírását.

**14**:

A Resolved szolgáltatás a systemd-resolved D-Bus-szolgáltatását utánozza, hogy más programoktól (például a NetworkManagertől) DNS-beállításokat fogadhasson és DNS-feloldást biztosítson.

Lásd a [Resolved szolgáltatás](/configuration/service/resolved/) és a [Resolved DNS-szerver](/configuration/dns/server/resolved/) leírását.

**15**:

Az SSM API szolgáltatás egy REST-alapú API-szerver a Shadowsocks-szerverek kezeléséhez.

Lásd az [SSM API szolgáltatás](/configuration/service/ssm-api/) leírását.

**16**:

A TUN mostantól megvalósítja a SideStore StosVPN funkcióját.

Lásd a [TUN](/configuration/inbound/tun/#loopback_address) leírását.

**17**:

Jelentősen javítottuk a TUN inbound teljesítményét az Apple platformjain, különösen a gVisor verem használatakor.

Az alábbi adatokat egy M4-es MacBook Prón mértük a [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) segítségével.

| Verzió | Verem | MTU | Feltöltés | Letöltés |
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

Továbbra is gondot okoz a sing-box alkalmazások frissítése az App Store-ban és a Play Áruházban. Az alkalmazások újraírásáig és újbóli benyújtásáig úgy tekintjük, hogy a jelenlegi áruházi kiadások nem állíthatók helyre. Ezért e kiadás után csak akkor térünk vissza erre a témára, ha új információ áll rendelkezésünkre.

### 1.11.15

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.32

* A TUN teljesítményének javítása az Apple platformjain **1**
* Javítások és fejlesztések

**1**:

Jelentősen javítottuk a TUN inbound teljesítményét az Apple platformjain, különösen a gVisor verem használatakor.

### 1.11.14

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.24

* A `tls_fragment` és a `tls_record_fragment` együttes engedélyezése **1**
* Darabolási beállítások a TLS-kliens konfigurációjában is **2**
* Javítások és fejlesztések

**1**:

Csak hibakeresésre szolgál. Ha a rekordok darabolása működik, javasoljuk a kikapcsolását.

Lásd az [Útválasztási művelet](/configuration/route/rule_action/#tls_fragment) leírását.

**2**:

Lásd a [TLS](/configuration/shared/tls/) leírását.

#### 1.12.0-beta.23

* Visszacsatolási cím támogatása a TUN-ban **1**
* Gyorsítótárazás az ssm-api szolgáltatásban **2**
* Javítások és fejlesztések

**1**:

A TUN mostantól megvalósítja a SideStore StosVPN funkcióját.

Lásd a [TUN](/configuration/inbound/tun/#loopback_address) leírását.

**2**:

Lásd az [SSM API szolgáltatás](/configuration/service/ssm-api/#cache_path) leírását.

#### 1.12.0-beta.21

* A DERP szolgáltatás hiányzó `home` beállításának pótlása **1**
* Javítások és fejlesztések

**1**:

Mostantól kiválaszthatja, hogy mi jelenjen meg a DERP kezdőlapján, akárcsak a derper `-home` kapcsolójával.

Lásd a [DERP](/configuration/service/derp/#home) leírását.

### 1.11.13

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.17

* quic-go frissítése (v0.52.0)
* Javítások és fejlesztések

#### 1.12.0-beta.15

* Új DERP szolgáltatás **1**
* Új Resolved szolgáltatás és DNS-szerver **2**
* Új SSM API szolgáltatás **3**
* Javítások és fejlesztések

**1**:

A DERP szolgáltatás a [derperhez](https://pkg.go.dev/tailscale.com/cmd/derper) hasonló Tailscale DERP-szerver.

Lásd a [DERP szolgáltatás](/configuration/service/derp/) leírását.

**2**:

A Resolved szolgáltatás a systemd-resolved D-Bus-szolgáltatását utánozza, hogy más programoktól (például a NetworkManagertől) DNS-beállításokat fogadhasson és DNS-feloldást biztosítson.

Lásd a [Resolved szolgáltatás](/configuration/service/resolved/) és a [Resolved DNS-szerver](/configuration/dns/server/resolved/) leírását.

**3**:

Az SSM API szolgáltatás egy REST-alapú API-szerver a Shadowsocks-szerverek kezeléséhez.

Lásd az [SSM API szolgáltatás](/configuration/service/ssm-api/) leírását.

### 1.11.11

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.13

* Új útválasztási beállítások a TLS-rekordok darabolásához **1**
* A Tailscale hiányzó `accept_routes` beállításának pótlása **2**
* Javítások és fejlesztések

**1**:

Lásd az [Útválasztási művelet](/configuration/route/rule_action/#tls_record_fragment) leírását.

**2**:

Lásd még: [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Új vezérlési beállítások a figyelőkhöz **1**
* Javítások és fejlesztések

**1**:

A figyelési mezők között mostantól a `bind_interface`, a `routing_mark` és a `reuse_addr` is megadható.

Lásd a [Figyelési mezők](/configuration/shared/listen/) leírását.

### 1.11.10

* A `block` outbound elavulttá nyilvánításának visszavonása **1**
* Javítások és fejlesztések

**1**:

A választókban egyelőre nincs mivel helyettesíteni a `block` outboundot. Amíg erre nem lesz megoldás, a `block` outboundot ismét támogatjuk, és nem tekintjük elavultnak.

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.9

* quic-go frissítése (v0.51.0)
* Javítások és fejlesztések

### 1.11.9

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.5

* Javítások és fejlesztések

### 1.11.8

* Az `auto_redirect` továbbfejlesztése **1**
* Javítások és fejlesztések

**1**:

Az `auto_redirect` mostantól megoldja a TUN és a Docker bridge hálózatai közötti kompatibilitási problémákat. Lásd a [TUN](/configuration/inbound/tun/#auto_redirect) leírását.

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.3

* Javítások és fejlesztések

### 1.11.7

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-beta.1

* Javítások és fejlesztések

**1**:

Az `auto_redirect` mostantól megoldja a TUN és a Docker bridge hálózatai közötti kompatibilitási problémákat. Lásd a [TUN](/configuration/inbound/tun/#auto_redirect) leírását.

### 1.11.6

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-alpha.19

* gVisor frissítése (20250319.0)
* Javítások és fejlesztések

#### 1.12.0-alpha.18

* Helyettesítő karakterek támogatása az SNI-ben a ShadowTLS inboundnál **1**
* Javítások és fejlesztések

**1**:

Lásd még: [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Az NTP protokoll felismerése **1**
* Javítások és fejlesztések

**1**:

Lásd a [Protokollfelismerés](/configuration/route/sniff/) leírását.

#### 1.12.0-alpha.16

* A `domain_resolver` működésének módosítása **1**
* Javítások és fejlesztések

**1**:

Ha csak egy DNS-szerver van beállítva, mostantól elhagyható a `route.default_domain_resolver` vagy az `outbound.domain_resolver` megadása.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#domain_resolver) leírását.

### 1.11.5

* Javítások és fejlesztések

_Átmenetileg nem tudjuk frissíteni a sing-box alkalmazásokat az App Store-ban, mert az ellenőr tévesen szabálysértést állapított meg. Ez a TestFlight felhasználóit nem érinti._

#### 1.12.0-alpha.13

* A `predefined` DNS-szerver áthelyezése a DNS-szabályműveletek közé **1**
* Javítások és fejlesztések

**1**:

Lásd a [DNS-szabályművelet](/configuration/dns/rule_action/#predefined) leírását.

### 1.11.4

* Javítások és fejlesztések

#### 1.12.0-alpha.11

* Javítások és fejlesztések

#### 1.12.0-alpha.10

* Az AnyTLS protokoll támogatása **1**
* A `resolve` útválasztási művelet továbbfejlesztése **2**
* Áttérés a szabványos könyvtár ECH-megvalósítására **3**
* Javítások és fejlesztések

**1**:

Az új AnyTLS protokoll a készítői szerint kevésbé felismerhetővé teszi a TLS-proxyk forgalmát, és új multiplexelési eljárást is kínál.

Lásd az [AnyTLS inbound](/configuration/inbound/anytls/) és az [AnyTLS outbound](/configuration/outbound/anytls/) leírását.

**2**:

A `resolve` útválasztási művelet mostantól a DNS-útválasztási műveletekhez hasonlóan elfogadja a `disable_cache` és más beállításokat. Lásd az [Útválasztási művelet](/configuration/route/rule_action) leírását.

**3**:

Lásd a [TLS](/configuration/shared/tls) leírását.

A `with_ech` fordítási címkére már nincs szükség, ezért eltávolítottuk.

#### 1.12.0-alpha.7

* Új Tailscale DNS-szerver **1**
* Javítások és fejlesztések

**1**:

Lásd még: [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Új Tailscale-végpont **1**
* A go1.22 támogatásának megszüntetése **2**
* Javítások és fejlesztések

**1**:

Lásd még: [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Karbantartási nehézségek miatt a sing-box 1.12.0 fordításához legalább a Go 1.23 szükséges.

A Windows 7 felhasználóinak szánt binárisokat továbbra is a Go 1.23 verziójával és a [MetaCubeX/go](https://github.com/MetaCubeX/go) javításaival fordítjuk.

### 1.11.3

* Javítások és fejlesztések

_Ez a verzió felülírja az 1.11.2 kiadást, mert a folyamatos integráció hibája miatt nem a megfelelő binárisok jelentek meg._

#### 1.12.0-alpha.5

* Javítások és fejlesztések

### 1.11.1

* Javítások és fejlesztések

#### 1.12.0-alpha.2

* quic-go frissítése (v0.49.0)
* Javítások és fejlesztések

#### 1.12.0-alpha.1

* A DNS-szerverek átdolgozása **1**
* Új tartományfeloldási beállítások**2**
* Új útválasztási beállítások a TLS-kézfogás darabolásához **3**
* Új tanúsítványbeállítások **4**

**1**:

Átdolgoztuk a DNS-szervereket a jobb teljesítmény és skálázhatóság érdekében.

Lásd a [DNS-szerver](/configuration/dns/server/) leírását.

Az átálláshoz lásd az [Áttérés az új DNS-szerverformátumokra](/migration/#áttérés-az-új-dns-kiszolgáló-formátumokra-migrate-to-new-dns-server-formats) című részt.

A régi formátumok támogatása a sing-box 1.14.0 verziójában megszűnik.

**2**:

A régi `outbound` DNS-szabályok elavultak, és az új `domain_resolver` beállítással válthatók ki.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#domain_resolver) és az [Útválasztás](/configuration/route/#default_domain_resolver) leírását.

Az átálláshoz lásd [Az outbound DNS-szabályelemek átállítása tartományfeloldóra](/migration/#az-outbound-dns-szabályelemek-átállítása-tartományfeloldóra-migrate-outbound-dns-rule-items-to-domain-resolver) című részt.

**3**:

Az új útválasztási beállításokkal a tűzfalak megkerüléséhez részekre bontható a TLS-kézfogás.

A funkció a **titkosítatlan csomagtartalom illesztésén** alapuló egyszerű tűzfalak megkerülésére szolgál. Tényleges cenzúra megkerülésére ne használja.

Mivel a funkciót nem teljesítményre optimalizáltuk, csak az ismerten letiltott szervernevekre alkalmazza, ne az összes kapcsolatra.

Lásd az [Útválasztási művelet](/configuration/route/rule_action/#tls_fragment) leírását.

**4**:

Az új tanúsítványbeállításokkal kezelheti a megbízható X.509-es hitelesítésszolgáltatói tanúsítványok alapértelmezett listáját.

Javítottuk azt a hibát, amely miatt a Go helytelenül olvasta be az Android megbízható tanúsítványait a rendszer tanúsítványlistájából.

Használhatja helyette a Mozilla tanúsítványlistáját (Mozilla Included List), vagy saját maga is hozzáadhat megbízható tanúsítványokat.

Lásd a [Tanúsítvány](/configuration/certificate/) leírását.

### 1.11.0

Fontos változások az 1.10 verzió óta:

* Bemutatkoznak a szabályműveletek **1**
* A TUN kompatibilitásának javítása **3**
* Az útválasztási beállítások beépítése az útválasztási műveletekbe **4**
* Új szabályelemek: `network_type`, `network_is_expensive` és `network_is_constrainted` **5**
* Kapcsolatfelépítés több hálózaton **6**
* Új DNS-beállítás: `cache_capacity` **7**
* Új útválasztási beállítások: `override_address` és `override_port` **8**
* A WireGuard outbound továbbfejlesztése végponttá **9**
* UDP GSO támogatása a WireGuardban
* A GSO automatikus igazítása a környezethez **10**
* Új útválasztási beállítás az UDP időkorlátjához **11**
* További álcázási beállítások a Hysteria2-höz **12**
* Új parancs: `rule-set merge`
* Portváltás támogatása a Hysteria2-ben **13**
* A Hysteria2 `ignore_client_bandwidth` beállításának módosítása **14**

**1**:

Az új szabályműveletek a régi inboundmezőket és a speciális outboundmezőket váltják fel, és előzetes illesztésre is használhatók **2**.

Lásd a [Szabály](/configuration/route/rule/), a [Szabályművelet](/configuration/route/rule_action/), a [DNS-szabály](/configuration/dns/rule/) és a [DNS-szabályművelet](/configuration/dns/rule_action/) leírását.

Az átálláshoz lásd [A régi speciális outboundok átállítása szabályműveletekre](/migration/#a-régi-speciális-outboundok-átállítása-szabályműveletekre-migrate-legacy-special-outbounds-to-rule-actions), [A régi inbound mezők átállítása szabályműveletekre](/migration/#a-régi-inbound-mezők-átállítása-szabályműveletekre-migrate-legacy-inbound-fields-to-rule-actions) és [A régi DNS-útválasztási beállítások átállítása szabályműveletekre](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) című részeket.

**2**:

Hasonló a Surge előzetes illesztéséhez.

Az új szabályműveletekkel már a kapcsolat felépítése előtt elutasíthatók a TCP-kapcsolatok TCP RST válasszal, az UDP-csomagok pedig a port elérhetetlenségét jelző ICMP-üzenettel. Ez javítja a TUN kompatibilitását.

Lásd a [Szabályművelet](/configuration/route/rule_action/) leírását.

**3**:

A `gvisor` TUN-verem használatakor akkor sem kell felépíteni a bejövő kapcsolatot, ha a kérés átjut az útválasztáson, de a kimenő kapcsolat felépítése meghiúsul. Ilyenkor a válasz TCP RST.

**4**:

A DNS-útválasztási műveletek útválasztási beállításai már nem számítanak elavultnak. Lásd a [DNS-útválasztási művelet](/configuration/dns/rule_action/) leírását.

Mostantól az útválasztási műveletben is beállítható az `udp_disable_domain_unmapping` és az `udp_connect`. Lásd az [Útválasztási művelet](/configuration/route/rule_action/) leírását.

**5**:

A grafikus kliensekben az új útválasztási szabályelemekkel vizsgálható a hálózat típusa (Wi-Fi, mobilhálózat stb.), a használat költségessége és az adattakarékos mód állapota.

Lásd az [Útválasztási szabály](/configuration/route/rule/), a [DNS-útválasztási szabály](/configuration/dns/rule/) és a [Fejléc nélküli szabály](/configuration/rule-set/headless-rule/) leírását.

**6**:

Hasonló a Surge stratégiájához.

Az új beállításokkal több hálózati interfészen keresztül is csatlakozhat, előnyben részesíthet egy interfésztípust vagy kizárólag azt használhatja, és megadhatja, mennyi idő után váltson át a kliens más interfészekre.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#network_strategy), a [Szabályművelet](/configuration/route/rule_action/#network_strategy) és az [Útválasztás](/configuration/route/#default_network_strategy) leírását.

**7**:

Lásd a [DNS](/configuration/dns/#cache_capacity) leírását.

**8**:

Lásd a [Szabályművelet](/configuration/route/rule_action/#override_address) leírását és [A célt felülbíráló mezők átállítása útválasztási beállításokra](/migration/#a-cél-felülbírálási-mezők-átállítása-route-options-beállításokra-migrate-destination-override-fields-to-route-options) című részt.

**9**:

Az új WireGuard-végpont az inbound és az outbound funkcióit egyesíti. A régi outbound a sing-box 1.13.0 verziójában megszűnik.

Lásd a [Végpont](/configuration/endpoint/) és a [WireGuard-végpont](/configuration/endpoint/wireguard/) leírását, valamint [A WireGuard outbound mezőinek átállítása útválasztási beállításokra](/migration/#a-wireguard-outbound-átállítása-endpointra-migrate-wireguard-outbound-to-endpoint) című részt.

**10**:

A WireGuard outbound és végpont automatikusan engedélyezi a GSO-t, ha elérhető. Lásd a [WireGuard outbound](/configuration/outbound/wireguard/#gso) leírását.

A TUN-ból eltávolítottuk a GSO-t. Lásd az [Elavult funkciók](/deprecated/#gso-beállítás-a-tun-ban-gso-option-in-tun) listáját.

**11**:

Lásd a [Szabályművelet](/configuration/route/rule_action/#udp_timeout) leírását.

**12**:

Lásd még: [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Lásd még: [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Ha az `up_mbps` és a `down_mbps` is meg van adva, az `ignore_client_bandwidth` megakadályozza, hogy a kliensek BBR-t használjanak torlódásvezérlésre.

### 1.10.7

* Javítások és fejlesztések

#### 1.11.0-beta.20

* A Hysteria2 `ignore_client_bandwidth` beállításának módosítása **1**
* Javítások és fejlesztések

**1**:

Ha az `up_mbps` és a `down_mbps` is meg van adva, az `ignore_client_bandwidth` megakadályozza, hogy a kliensek BBR-t használjanak torlódásvezérlésre.

Lásd még: [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Portváltás támogatása a Hysteria2-ben **1**
* Javítások és fejlesztések

**1**:

Lásd még: [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Bevonandó és kizárandó címkészletek hozzáadása az útvonalakhoz **1**
* Javítások és fejlesztések

**1**:

Ha az `auto_redirect` nincs engedélyezve, a `route[_exclude]_address_set` közvetlenül a TUN útvonalaihoz kerül (ez egyenértékű a `route[_exclude]_address` beállítással).

Ez a funkció **az androidos grafikus kliensben nem működik**, mert az Android VpnService nem tud nagy számú útvonalat kezelni (DeadSystemException). Minden parancssori kliensben és az Apple platformjain is megfelelően működik.

Lásd a [route_address_set](/configuration/inbound/tun/#route_address_set) és a [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) leírását.

#### 1.11.0-beta.12

* Új parancs: `rule-set merge`
* Javítások és fejlesztések

#### 1.11.0-beta.3

* További álcázási beállítások a Hysteria2-höz **1**
* Javítások és fejlesztések

**1**:

Lásd még: [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* quic-go frissítése (v0.48.2)
* Javítások és fejlesztések

#### 1.11.0-alpha.22

* Új útválasztási beállítás az UDP időkorlátjához **1**
* Javítások és fejlesztések

**1**:

Lásd a [Szabályművelet](/configuration/route/rule_action/#udp_timeout) leírását.

#### 1.11.0-alpha.20

* UDP GSO támogatása a WireGuardban
* A GSO automatikus igazítása a környezethez **1**

**1**:

A WireGuard outbound és végpont automatikusan engedélyezi a GSO-t, ha elérhető. Lásd a [WireGuard outbound](/configuration/outbound/wireguard/#gso) leírását.

A TUN-ból eltávolítottuk a GSO-t. Lásd az [Elavult funkciók](/deprecated/#gso-beállítás-a-tun-ban-gso-option-in-tun) listáját.

#### 1.11.0-alpha.19

* A WireGuard outbound továbbfejlesztése végponttá **1**
* Javítások és fejlesztések

**1**:

Az új WireGuard-végpont az inbound és az outbound funkcióit egyesíti. A régi outbound a sing-box 1.13.0 verziójában megszűnik.

Lásd a [Végpont](/configuration/endpoint/) és a [WireGuard-végpont](/configuration/endpoint/wireguard/) leírását, valamint [A WireGuard outbound mezőinek átállítása útválasztási beállításokra](/migration/#a-wireguard-outbound-átállítása-endpointra-migrate-wireguard-outbound-to-endpoint) című részt.

### 1.10.2

* Figyelmeztetések az elavult funkciókról
* A WebSocket-kapcsolatok proxyzásának javítása HTTP és mixed inboundokban
* Javítások és fejlesztések

#### 1.11.0-alpha.18

* Javítások és fejlesztések

#### 1.11.0-alpha.16

* Új DNS-beállítás: `cache_capacity` **1**
* Új útválasztási beállítások: `override_address` és `override_port` **2**
* Javítások és fejlesztések

**1**:

Lásd a [DNS](/configuration/dns/#cache_capacity) leírását.

**2**:

Lásd a [Szabályművelet](/configuration/route/rule_action/#override_address) leírását és [A célt felülbíráló mezők átállítása útválasztási beállításokra](/migration/#a-cél-felülbírálási-mezők-átállítása-route-options-beállításokra-migrate-destination-override-fields-to-route-options) című részt.

#### 1.11.0-alpha.15

* A több hálózaton történő kapcsolatfelépítés javítása **1**
* Javítások és fejlesztések

**1**:

Az új beállításokkal rugalmasan alakítható a hálózati stratégia.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#network_strategy), a [Szabályművelet](/configuration/route/rule_action/#network_strategy) és az [Útválasztás](/configuration/route/#default_network_strategy) leírását.

#### 1.11.0-alpha.14

* Kapcsolatfelépítés több hálózaton **1**
* Javítások és fejlesztések

**1**:

Hasonló a Surge stratégiájához.

Az új beállításokkal több hálózati interfészen keresztül is csatlakozhat, előnyben részesíthet egy interfésztípust vagy kizárólag azt használhatja, és megadhatja, mennyi idő után váltson át a kliens más interfészekre.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial/#network_strategy), a [Szabályművelet](/configuration/route/rule_action/#network_strategy) és az [Útválasztás](/configuration/route/#default_network_strategy) leírását.

#### 1.11.0-alpha.13

* Javítások és fejlesztések

#### 1.11.0-alpha.12

* Az útválasztási beállítások beépítése az útválasztási műveletekbe **1**
* Új szabályelemek: `network_type`, `network_is_expensive` és `network_is_constrainted` **2**
* Javítások és fejlesztések

**1**:

A DNS-útválasztási műveletek útválasztási beállításai már nem számítanak elavultnak. Lásd a [DNS-útválasztási művelet](/configuration/dns/rule_action/) leírását.

Mostantól az útválasztási műveletben is beállítható az `udp_disable_domain_unmapping` és az `udp_connect`. Lásd az [Útválasztási művelet](/configuration/route/rule_action/) leírását.

**2**:

A grafikus kliensekben az új útválasztási szabályelemekkel vizsgálható a hálózat típusa (Wi-Fi, mobilhálózat stb.), a használat költségessége és az adattakarékos mód állapota.

Lásd az [Útválasztási szabály](/configuration/route/rule/), a [DNS-útválasztási szabály](/configuration/dns/rule/) és a [Fejléc nélküli szabály](/configuration/rule-set/headless-rule/) leírását.

#### 1.11.0-alpha.9

* A TUN kompatibilitásának javítása **1**
* Javítások és fejlesztések

**1**:

A `gvisor` TUN-verem használatakor akkor sem kell felépíteni a bejövő kapcsolatot, ha a kérés átjut az útválasztáson, de a kimenő kapcsolat felépítése meghiúsul. Ilyenkor a válasz TCP RST.

#### 1.11.0-alpha.7

* Bemutatkoznak a szabályműveletek **1**

**1**:

Az új szabályműveletek a régi inboundmezőket és a speciális outboundmezőket váltják fel, és előzetes illesztésre is használhatók **2**.

Lásd a [Szabály](/configuration/route/rule/), a [Szabályművelet](/configuration/route/rule_action/), a [DNS-szabály](/configuration/dns/rule/) és a [DNS-szabályművelet](/configuration/dns/rule_action/) leírását.

Az átálláshoz lásd [A régi speciális outboundok átállítása szabályműveletekre](/migration/#a-régi-speciális-outboundok-átállítása-szabályműveletekre-migrate-legacy-special-outbounds-to-rule-actions), [A régi inbound mezők átállítása szabályműveletekre](/migration/#a-régi-inbound-mezők-átállítása-szabályműveletekre-migrate-legacy-inbound-fields-to-rule-actions) és [A régi DNS-útválasztási beállítások átállítása szabályműveletekre](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) című részeket.

**2**:

Hasonló a Surge előzetes illesztéséhez.

Az új szabályműveletekkel már a kapcsolat felépítése előtt elutasíthatók a TCP-kapcsolatok TCP RST válasszal, az UDP-csomagok pedig a port elérhetetlenségét jelző ICMP-üzenettel. Ez javítja a TUN kompatibilitását.

Lásd a [Szabályművelet](/configuration/route/rule_action/) leírását.

#### 1.11.0-alpha.6

* quic-go frissítése (v0.48.1)
* A TUN átjárójának helyes beállítása
* Javítások és fejlesztések

#### 1.11.0-alpha.2

* Figyelmeztetés elavult funkciók használatakor
* Javítások és fejlesztések

#### 1.11.0-alpha.1

* quic-go frissítése (v0.48.0)
* Javítások és fejlesztések

### 1.10.1

* Javítások és fejlesztések

### 1.10.0

Fontos változások az 1.9 verzió óta:

* Bemutatkozik az automatikus átirányítás **1**
* Az AdGuard DNS Filter támogatása **2**
* A TUN címmezőinek összevonása **3**
* Egyéni beállítások az `auto-route` és az `auto-redirect` funkcióhoz **4**
* A go1.18 és a go1.19 támogatásának megszüntetése **5**
* Záró vesszők támogatása a JSON-konfigurációban
* A protokollfelismerés javítása **6**
* Új szabálykészlettípus: `inline` **7**
* Hozzáférés-vezérlési beállítások a Clash API-hoz **8**
* Új DNS-címszűrő szabályelem: `rule_set_ip_cidr_accept_empty` **9**
* A helyi szabálykészletek automatikus újratöltése
* Az fsnotify használatának korszerűsítése **10**
* IP-címek támogatása a `rule-set match` parancsban
* Új parancs: `rule-set decompile`
* Új szabályelem: `process_path_regex`
* uTLS frissítése (v1.6.7) **11**
* A szabálykészletek memóriahasználatának optimalizálása **12**

**1**:

Az új automatikus átirányítási funkcióval a TUN maga állíthatja be a kapcsolatok átirányítását a proxy teljesítményének javítása érdekében.

Ha az automatikus átirányítás engedélyezve van, az útválasztási címkészletek új beállításaival a megadott szabálykészlet cél-IP-címekre vonatkozó CIDR-szabályai automatikusan érvényesíthetők a tűzfalon.

A beállítástól függően a megadott vagy a fel nem sorolt célok forgalma a jobb teljesítmény érdekében megkerüli a sing-box útvonalait. Így például az útválasztón megmaradhat a közvetlen forgalom hardveres gyorsítása.

Lásd a [TUN](/configuration/inbound/tun) leírását.

**2**:

Az új funkcióval az AdGuard DNS Filter listái az AdGuard Home nélkül is használhatók a sing-boxban.

Lásd az [AdGuard DNS Filter](/configuration/rule-set/adguard/) leírását.

**3**:

Lásd a [Migráció](/migration/#a-tun-címmezői-egyesítésre-kerültek-tun-address-fields-are-merged) című útmutatót.

**4**:

Lásd az [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), az [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), az [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) és az [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) leírását.

**5**:

Karbantartási nehézségek miatt a sing-box 1.10.0 fordításához legalább a Go 1.20 szükséges.

**6**:

A protokollfelismerés a BitTorrent, a DTLS, az RDP és az SSH támogatásával bővült.

A QUIC protokollfelismerő mostantól helyesen olvassa ki a szervernevet a Chromium kéréseiből, és képes azonosítani az elterjedt QUIC-klienseket, köztük a Chromiumot, a Safarit, a Firefoxot és a quic-go-t (a Chrome-nak álcázott uquic változatot is).

**7**:

Az új, egyben alapértelmezett inline [szabálykészlettípus](/configuration/rule-set/) lehetővé teszi a fejléc nélküli szabályok közvetlen megadását külön szabálykészletfájl létrehozása nélkül.

**8**:

Az új hozzáférés-vezérlési beállításokkal engedélyezheti, hogy a Clash vezérlőpultjai a helyi hálózaton hozzáférjenek a Clash API-hoz. Azt is megadhatja, hogy az összes webhely helyett pontosan melyek érhessék el az API-t.

Lásd a [Clash API](/configuration/experimental/clash-api/) leírását.

**9**:

Lásd a [DNS-szabály](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) leírását.

**10**:

A sing-box mostantól helyesen használja az fsnotify könyvtárat, és akkor is folytatja a figyelést, ha a célfájlt törlik vagy átnevezéssel (például az `mv` paranccsal) újra létrehozzák.

Ez az újratöltést támogató összes elérésiút-beállítást érinti, köztük a `tls.certificate_path`, a `tls.key_path`, a `tls.ech.key_path` és a `rule_set.path` mezőt.

**11**:

Eltávolítottunk néhány régi Chrome-ujjlenyomatot. Ezek helyett a rendszer a chrome ujjlenyomatot használja. Lásd az [utls](/configuration/shared/tls#utls) leírását.

**12**:

Lásd a [Forrásformátum](/configuration/rule-set/source-format/#version) leírását.

### 1.9.7

* Javítások és fejlesztések

#### 1.10.0-beta.11

* uTLS frissítése (v1.6.7) **1**

**1**:

Eltávolítottunk néhány régi Chrome-ujjlenyomatot. Ezek helyett a rendszer a chrome ujjlenyomatot használja. Lásd az [utls](/configuration/shared/tls#utls) leírását.

#### 1.10.0-beta.10

* Új szabályelem: `process_path_regex`
* Javítások és fejlesztések

_A sing-box önálló macOS-verziói (>=1.9.5/<1.10.0-beta.11) mostantól hibaüzenet nélkül leállnak. Az indításhoz kézzel kell megadni a rendszerbővítménynek a **Teljes lemezhozzáférés** jogosultságot, valószínűleg az Apple biztonsági szabályzatának változása miatt. A későbbi verziókban erre figyelmeztetni fogjuk a felhasználókat._

### 1.9.6

* Javítások és fejlesztések

### 1.9.5

* quic-go frissítése (v0.47.0)
* A közvetlen kapcsolatfelépítéskor elmaradó tartományfeloldás javítása
* A hiányzó hibajelzés pótlása üres DNS-gyorsítótár lekérésekor
* A go1.23 használatakor fellépő fordítási hiba javítása
* Az adatfolyamok protokollfelismerésének javítása
* Hibás átirányítás javítása a clash-api szolgáltatásban
* A WireGuard eseménycsatornájának felszabadításával kapcsolatos hiba javítása
* A gyorsítótárazott kapcsolatok mostantól betartják az olvasási határidőket
* A leválasztott interfész téves alapértelmezetté választásának javítása Windowson
* Az Apple-platformok klienseinek frissített csomagazonosítói **1**

**1**:

Lásd a [Migráció](/migration/#bundle-identifier-frissítések-az-apple-platformok-klienseiben-bundle-identifier-updates-in-apple-platform-clients) című útmutatót.

Továbbra is dolgozunk azon, hogy az összes sing-box alkalmazás visszakerüljön az App Store-ba. Ez várhatóan egy héten belül megtörténik. Az SFI már elérhető az App Store-ban, a többi alkalmazás pedig a TestFlighton.

#### 1.10.0-beta.8

* Javítások és fejlesztések

_Egy internetező segítségével azon dolgozunk, hogy a sing-box alkalmazások visszakerüljenek az App Store-ba. Ez várhatóan egy hónapon belül megtörténik. A TestFlighton már elérhetők._

#### 1.10.0-beta.7

* quic-go frissítése (v0.47.0)
* Javítások és fejlesztések

#### 1.10.0-beta.6

* Az RDP protokoll felismerése
* Javítások és fejlesztések

#### 1.10.0-beta.5

* PNA-támogatás a [Clash API-ban](/configuration/experimental/clash-api/)
* Javítások és fejlesztések

#### 1.10.0-beta.3

* Az SSH protokoll felismerése
* Javítások és fejlesztések

#### 1.10.0-beta.2

* Fordítás a go1.23 használatával
* Javítások és fejlesztések

### 1.9.4

* quic-go frissítése (v0.46.0)
* A Hysteria2 BBR-torlódásvezérlésének frissítése
* A HTTPS-rekordok ipv4hint és ipv6hint mezőinek szűrése a tartományfeloldási stratégia szerint
* Folyamatszabályok használatakor fellépő összeomlás javítása Androidon
* A nem IP-címre irányuló lekérdezések téves elfogadásának javítása a címszűrő szabályokban
* Az UDP-szerver javítása többfelhasználós Shadowsocks AEAD inboundoknál
* Az alapértelmezett protokollista javítása a V2Ray QUIC-átvitelben
* A porttartományok alapértelmezett záróértékének javítása
* A V2Ray-átviteli módok alaphelyzetbe állításának javítása
* A `domain_suffix` mezőhöz létrehozott ismétlődő kulcsok miatt a szabálykészlet előállításakor fellépő pánik javítása
* UDP-kapcsolatok szivárgásának javítása protokollfelismeréskor
* Javítások és fejlesztések

_Az Apple fejlesztői fiókunkkal kapcsolatos problémák miatt a sing-box alkalmazások átmenetileg nem tölthetők le és nem frissíthetők az Apple platformjain. Ha cége vagy szervezete segítene visszatérnünk az App Store-ba, kérjük, [lépjen kapcsolatba velünk](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go frissítése (v0.46.0)
* Javítások és fejlesztések

#### 1.10.0-alpha.25

* Az AdGuard DNS Filter támogatása **1**

**1**:

Az új funkcióval az AdGuard DNS Filter listái az AdGuard Home nélkül is használhatók a sing-boxban.

Lásd az [AdGuard DNS Filter](/configuration/rule-set/adguard/) leírását.

#### 1.10.0-alpha.23

* Chromium-támogatás a QUIC protokollfelismerőben
* A kliens típusának azonosítása a QUIC protokollfelismerőben **1**
* Javítások és fejlesztések

**1**:

A QUIC protokollfelismerő mostantól helyesen olvassa ki a szervernevet a Chromium kéréseiből, és képes azonosítani az elterjedt QUIC-klienseket, köztük a Chromiumot, a Safarit, a Firefoxot és a quic-go-t (a Chrome-nak álcázott uquic változatot is).

Lásd a [Protokollfelismerés](/configuration/route/sniff/) és az [Útválasztási szabály](/configuration/route/rule/#client) leírását.

#### 1.10.0-alpha.22

* A szabálykészletek memóriahasználatának optimalizálása **1**
* Javítások és fejlesztések

**1**:

Lásd a [Forrásformátum](/configuration/rule-set/source-format/#version) leírását.

#### 1.10.0-alpha.20

* A DTLS protokoll felismerése
* Javítások és fejlesztések

#### 1.10.0-alpha.19

* Új parancs: `rule-set decompile`
* IP-címek támogatása a `rule-set match` parancsban
* Javítások és fejlesztések

#### 1.10.0-alpha.18

* Új szabálykészlettípus: `inline` **1**
* A helyi szabálykészletek automatikus újratöltése
* Az fsnotify használatának korszerűsítése **2**
* Javítások és fejlesztések

**1**:

Az új, egyben alapértelmezett inline [szabálykészlettípus](/configuration/rule-set/) lehetővé teszi a fejléc nélküli szabályok közvetlen megadását külön szabálykészletfájl létrehozása nélkül.

**2**:

A sing-box mostantól helyesen használja az fsnotify könyvtárat, és akkor is folytatja a figyelést, ha a célfájlt törlik vagy átnevezéssel (például az `mv` paranccsal) újra létrehozzák.

Ez az újratöltést támogató összes elérésiút-beállítást érinti, köztük a `tls.certificate_path`, a `tls.key_path`, a `tls.ech.key_path` és a `rule_set.path` mezőt.

#### 1.10.0-alpha.17

* Néhány kaotikus változtatás **1**
* A `rule_set_ipcidr_match_source` szabályelemek átnevezése **2**
* Új DNS-címszűrő szabályelem: `rule_set_ip_cidr_accept_empty` **3**
* quic-go frissítése (v0.45.1)
* Javítások és fejlesztések

**1**:

Előfordulhat, hogy valami elromlott. Kérjük, jelezze az ebben a verzióban tapasztalt problémákat.

**2**:

Az útválasztási és DNS-szabályok `rule_set_ipcidr_match_source` elemeinek új neve `rule_set_ip_cidr_match_source`. A régi név a sing-box 1.11.0 verziójában megszűnik.

**3**:

Lásd a [DNS-szabály](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) leírását.

#### 1.10.0-alpha.16

* Egyéni beállítások az `auto-route` és az `auto-redirect` funkcióhoz **1**
* Javítások és fejlesztések

**1**:

Lásd az [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), az [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), az [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) és az [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) leírását.

#### 1.10.0-alpha.13

* A TUN címmezőinek összevonása **1**
* Útválasztási címkészletek támogatása az automatikus átirányításnál **2**

**1**:

Lásd a [Migráció](/migration/#a-tun-címmezői-egyesítésre-kerültek-tun-address-fields-are-merged) című útmutatót.

**2**:

Az új funkcióval a megadott szabálykészletek cél-IP-címekre vonatkozó CIDR-szabályai automatikusan beállíthatók a tűzfalon.

A beállítástól függően a megadott vagy a fel nem sorolt célok forgalma a jobb teljesítmény érdekében megkerüli a sing-box útvonalait. Így például az útválasztón megmaradhat a közvetlen forgalom hardveres gyorsítása.

Lásd a [route_address_set](/configuration/inbound/tun/#route_address_set) és a [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) leírását.

#### 1.10.0-alpha.12

* Az nftables forward láncának hibás beállítását javítottuk az automatikus átirányításnál
* Javítások és fejlesztések

### 1.9.3

* Javítások és fejlesztések

#### 1.10.0-alpha.10

* Javítások és fejlesztések

### 1.9.2

* Javítások és fejlesztések

#### 1.10.0-alpha.8

* A go1.18 és a go1.19 támogatásának megszüntetése **1**
* quic-go frissítése (v0.45.0)
* A Hysteria2 BBR-torlódásvezérlésének frissítése
* Javítások és fejlesztések

**1**:

Karbantartási nehézségek miatt a sing-box 1.10.0 fordításához legalább a Go 1.20 szükséges.

### 1.9.1

* Javítások és fejlesztések

#### 1.10.0-alpha.7

* Javítások és fejlesztések

#### 1.10.0-alpha.5

* Az automatikus átirányítás fejlesztése **1**

**1**:

Bevezettük az nftables támogatását és a DNS-forgalom átirányítását.

Az `auto_route` és az `auto_redirect` beállítást használó TUN inboundok mostantól **beavatkozás nélkül** is az elvárt módon működnek az útválasztókon.

#### 1.10.0-alpha.4

* Az automatikus átirányítás javítása **1**
* Az automatikus útválasztás fejlesztése Linuxon **2**

**1**:

Az `auto_route` és az `auto_redirect` beállítást használó TUN inboundok mostantól az elvárt módon működnek az útválasztókon.

**2**:

Az `auto_route` és a `strict_route` beállítást használó TUN inboundok mostantól az elvárt módon működnek az útválasztókon és a szervereken, de az [exclude_interface](/configuration/inbound/tun/#exclude_interface) használatát módosítani kell.

#### 1.10.0-alpha.2

* Az automatikus átirányítás áthelyezése a TUN-ba **1**
* Javítások és fejlesztések

**1**:

A funkció már Linuxon is használható.

Lásd a [TUN](/configuration/inbound/tun/#auto_redirect) leírását.

#### 1.10.0-alpha.1

* Záró vesszők támogatása a JSON-konfigurációban
* Egyszerű automatikus átirányítás Androidon **1**
* A BitTorrent protokoll felismerése **2**

**1**:

A funkció lehetővé teszi a redirect inbound használatát a sing-box androidos kliensében, és su segítségével automatikusan beállítja az IPv4-es TCP-forgalom átirányítását.

Ez talán enyhíti azoknak a kényszerbetegeknek a tüneteit, akik szerint az átirányítás a rendszer HTTP-proxyjához képest számottevő energiamegtakarítást eredményez.

Lásd a [Redirect](/configuration/inbound/redirect/) leírását.

**2**:

Lásd a [Protokollfelismerés](/configuration/route/sniff/) leírását.

### 1.9.0

* Javítások és fejlesztések

Fontos változások az 1.8 verzió óta:

* A `domain_suffix` működésének módosítása **1**
* A `process_path` formátumának módosítása Windowson **2**
* Új címszűrő DNS-szabályelemek **3**
* A `client-subnet` DNS-beállítások támogatása **4**
* Az elutasított DNS-válaszok gyorsítótárazása **5**
* Új beállítások a platform HTTP-proxyjához: `bypass_domain` és `search_domain` **6**
* A DNS-szabályok hiányzó `rule_set_ipcidr_match_source` elemének pótlása **7**
* A Windows energiagazdálkodási eseményeinek kezelése
* A gyorsítótárazás teljes letiltása a fake-ip DNS-átvitelnél, ha a `dns.independent_cache` ki van kapcsolva
* A DNS-válaszok csonkolásának javítása
* A Hysteria protokoll frissítése
* quic-go frissítése (v0.43.1)
* gVisor frissítése (20240422.0)
* A TunnelVision-támadások hatásának mérséklése **8**

**1**:

Lásd a [Migráció](/migration/#a-domain_suffix-viselkedésének-frissítése-domain_suffix-behavior-update) című útmutatót.

**2**:

Lásd a [Migráció](/migration/#a-process_path-formátumának-frissítése-windowson-process_path-format-update-on-windows) című útmutatót.

**3**:

Az új DNS-funkcióval **DNS-szivárgás** révén pontosabban határozhatja meg, mely kínai webhelyek forgalma kerülje meg a proxyt. E módszer alkalmazásakor ne használjon titkosítatlan helyi DNS-t.

Lásd a [Régi címszűrő mezők](/configuration/dns/rule#régi-címszűrő-mezők-legacy-address-filter-fields) leírását.

Frissült a [kliens mintakonfigurációja](/manual/proxy/client#forgalommegkerülés-kínai-felhasználóknak-traffic-bypass-usage-for-chinese-users).

**4**:

Lásd a [DNS](/configuration/dns), a [DNS-szerver](/configuration/dns/server) és a [DNS-szabályok](/configuration/dns/rule) leírását.

Mivel az új funkcióval az `alpha.1` verzióban említett esetben már nem szivárognak ki DNS-lekérdezések, frissítettük a [kliens mintakonfigurációját](/manual/proxy/client#forgalommegkerülés-kínai-felhasználóknak-traffic-bypass-usage-for-chinese-users).

**5**:

Az új funkcióval a [régi címszűrő mezők](/configuration/dns/rule/#régi-címszűrő-mezők-legacy-address-filter-fields) ellenőrzésének eredményei a lejáratukig gyorsítótárazhatók.

**6**:

Lásd a [TUN](/configuration/inbound/tun) inbound leírását.

**7**:

Lásd a [DNS-szabály](/configuration/dns/rule/) leírását.

**8**:

Lásd a [TunnelVision](/manual/misc/tunnelvision) leírását.

#### 1.9.0-rc.22

* Javítások és fejlesztések

#### 1.9.0-rc.20

* A `*_route_address` előnyben részesítése a linuxos automatikus útválasztásnál
* A `*_route_address` javítása a Darwin automatikus útválasztásánál

#### 1.8.14

* A Hysteria2-ben fellépő pánik javítása
* Javítások és fejlesztések

#### 1.9.0-rc.18

* Egyéni előtag támogatása az EDNS0 kliensalhálózati beállításaiban
* A Hysteria2 összeomlásának javítása
* A `store_rdrc` adatsérülésének javítása
* quic-go frissítése (v0.43.1)
* Javítások és fejlesztések

#### 1.9.0-rc.16

* A TunnelVision-támadások hatásának mérséklése **1**
* Javítások és fejlesztések

**1**:

Lásd a [TunnelVision](/manual/misc/tunnelvision) leírását.

#### 1.9.0-rc.15

* Javítások és fejlesztések

#### 1.8.13

* A fake-ip címleképezés javítása
* Javítások és fejlesztések

#### 1.9.0-rc.14

* Javítások és fejlesztések

#### 1.9.0-rc.13

* A Hysteria protokoll frissítése
* quic-go frissítése (v0.43.0)
* gVisor frissítése (20240422.0)
* Javítások és fejlesztések

#### 1.8.12

* Már hivatalos APT- és DNF-tárolóink is vannak **1**
* A csomagok MTU-értékének javítása a QUIC-alapú protokollokban
* Javítások és fejlesztések

**1**:

A stabil és a béta verziók is elérhetők. Részletek: <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Javítások és fejlesztések

#### 1.8.11

* Javítások és fejlesztések

#### 1.8.10

* Javítások és fejlesztések

#### 1.9.0-beta.17

* `quic-go` frissítése (v0.42.0)
* Javítások és fejlesztések

#### 1.9.0-beta.16

* Javítások és fejlesztések

_Az Apple átmenetileg letiltotta a TestFlighton keresztüli terjesztést (valószínűleg a túl sok béta verzió miatt). Jelenleg nem lehet csatlakozni a teszteléshez, illetve telepíteni vagy frissíteni a sing-box béta alkalmazást. Kérjük, várjon türelemmel az ügy rendezéséig._

#### 1.9.0-beta.14

* gVisor frissítése (20240212.0-65-g71212d503)
* Javítások és fejlesztések

#### 1.8.9

* Javítások és fejlesztések

#### 1.8.8

* Javítások és fejlesztések

#### 1.9.0-beta.7

* Javítások és fejlesztések

#### 1.9.0-beta.6

* A címszűrő DNS-szabályelemek javítása **1**
* A DNS outbound hibás válaszadatainak javítása
* Javítások és fejlesztések

**1**:

Javítottuk azt a hibát, amely miatt bizonyos esetekben a rendszer tévesen elutasította a címszűrő DNS-szabályt. Ha bekapcsolta az eredmények mentését a `store_rdrc` beállítással, érdemes törölnie a gyorsítótárfájlt.

#### 1.8.7

* Javítások és fejlesztések

#### 1.9.0-alpha.15

* Javítások és fejlesztések

#### 1.9.0-alpha.14

* A DNS-válaszok csonkolásának javítása
* Javítások és fejlesztések

#### 1.9.0-alpha.13

* Javítások és fejlesztések

#### 1.8.6

* Javítások és fejlesztések

#### 1.9.0-alpha.12

* A Windows energiagazdálkodási eseményeinek kezelése
* A gyorsítótárazás teljes letiltása a fake-ip DNS-átvitelnél, ha a `dns.independent_cache` ki van kapcsolva
* Javítások és fejlesztések

#### 1.9.0-alpha.11

* A DNS-szabályok hiányzó `rule_set_ipcidr_match_source` elemének pótlása **1**
* Javítások és fejlesztések

**1**:

Lásd a [DNS-szabály](/configuration/dns/rule/) leírását.

#### 1.9.0-alpha.10

* Új beállítások a platform HTTP-proxyjához: `bypass_domain` és `search_domain` **1**
* Javítások és fejlesztések

**1**:

Lásd a [TUN](/configuration/inbound/tun) inbound leírását.

#### 1.9.0-alpha.8

* Az elutasított DNS-válaszok gyorsítótárazása **1**
* Javítások és fejlesztések

**1**:

Az új funkcióval a [régi címszűrő mezők](/configuration/dns/rule/#régi-címszűrő-mezők-legacy-address-filter-fields) ellenőrzésének eredményei a lejáratukig gyorsítótárazhatók.

#### 1.9.0-alpha.7

* gVisor frissítése (20240206.0)
* Javítások és fejlesztések

#### 1.9.0-alpha.6

* Javítások és fejlesztések

#### 1.9.0-alpha.3

* `quic-go` frissítése (v0.41.0)
* Javítások és fejlesztések

#### 1.9.0-alpha.2

* A `client-subnet` DNS-beállítások támogatása **1**
* Javítások és fejlesztések

**1**:

Lásd a [DNS](/configuration/dns), a [DNS-szerver](/configuration/dns/server) és a [DNS-szabályok](/configuration/dns/rule) leírását.

Mivel az új funkcióval az `alpha.1` verzióban említett esetben már nem szivárognak ki DNS-lekérdezések, frissítettük a [kliens mintakonfigurációját](/manual/proxy/client#forgalommegkerülés-kínai-felhasználóknak-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* A `domain_suffix` működésének módosítása **1**
* A `process_path` formátumának módosítása Windowson **2**
* Új címszűrő DNS-szabályelemek **3**

**1**:

Lásd a [Migráció](/migration/#a-domain_suffix-viselkedésének-frissítése-domain_suffix-behavior-update) című útmutatót.

**2**:

Lásd a [Migráció](/migration/#a-process_path-formátumának-frissítése-windowson-process_path-format-update-on-windows) című útmutatót.

**3**:

Az új DNS-funkcióval **DNS-szivárgás** révén pontosabban határozhatja meg, mely kínai webhelyek forgalma kerülje meg a proxyt. E módszer alkalmazásakor ne használjon titkosítatlan helyi DNS-t.

Lásd a [Régi címszűrő mezők](/configuration/dns/rule#régi-címszűrő-mezők-legacy-address-filter-fields) leírását.

Frissült a [kliens mintakonfigurációja](/manual/proxy/client#forgalommegkerülés-kínai-felhasználóknak-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Javítások és fejlesztések

#### 1.8.4

* Javítások és fejlesztések

#### 1.8.2

* Javítások és fejlesztések

#### 1.8.1

* Javítások és fejlesztések

### 1.8.0

* Javítások és fejlesztések

Fontos változások az 1.7 verzió óta:

* A gyorsítótárfájl beállításainak leválasztása a Clash API-ról **1**
* Bemutatkozik a [szabálykészlet](/configuration/rule-set/) **2**
* Új parancsok: `sing-box geoip`, `sing-box geosite` és `sing-box rule-set` **3**
* Logikai szabályok egymásba ágyazása **4**
* Önálló `source_ip_is_private` és `ip_is_private` szabályok **5**
* A JSON-dekódolási hibák üzeneteinek kiegészítése a hiba környezetével **6**
* Belső fake-ip lekérdezések elutasítása **7**
* GSO-támogatás a TUN és a WireGuard rendszerinterfészéhez **8**
* Új `idle_timeout` beállítás az URLTest outboundhoz **9**
* Egyszerű hurokészlelés
* A tétlen kapcsolatok memóriahasználatának optimalizálása
* uTLS frissítése (1.5.4) **10**
* Függőségek frissítése **11**

**1**:

Lásd a [Gyorsítótárfájl](/configuration/experimental/cache-file/) leírását és a [Migráció](/migration/#a-gyorsítótárfájl-átállítása-a-clash-api-ból-önálló-beállításokba-migrate-cache-file-from-clash-api-to-independent-options) című útmutatót.

**2**:

A szabálykészlet szabályok önálló gyűjteménye, amely a jobb teljesítmény érdekében bináris formátumra fordítható. A régi GeoIP- és Geosite-erőforrásokhoz képest többféle szabályt tartalmazhat, gyorsabban töltődik be, kevesebb memóriát használ és automatikusan frissíthető.

Lásd az [Útválasztás#rule_set](/configuration/route/#rule_set), az [Útválasztási szabály](/configuration/route/rule/), a [DNS-szabály](/configuration/dns/rule/), a [Szabálykészlet](/configuration/rule-set/), a [Forrásformátum](/configuration/rule-set/source-format/) és a [Fejléc nélküli szabály](/configuration/rule-set/headless-rule/) leírását.

A GEO-erőforrások átállításához lásd a [GeoIP átállítása szabálykészletekre](/migration/#a-geoip-átállítása-szabálykészletekre-migrate-geoip-to-rule-sets) és a [Geosite átállítása szabálykészletekre](/migration/#a-geosite-átállítása-szabálykészletekre-migrate-geosite-to-rule-sets) című részt.

**3**:

Az új parancsokkal kezelhetők a GeoIP-, Geosite- és szabálykészlet-erőforrások, és a GEO-erőforrások szabálykészletekké alakíthatók.

**4**:

Az útválasztási és DNS-szabályokban, valamint az új fejléc nélküli szabályokban a logikai szabályok mostantól további logikai szabályokat is tartalmazhatnak.

**5**:

A `private` ország soha nem létezett a GeoIP-ben, valójában a V2Ray belső megvalósítása volt. A GeoIP elavulttá válásával ezt a szabályt önállóvá tettük. Lásd a [Migráció](/migration/#a-geoip-átállítása-szabálykészletekre-migrate-geoip-to-rule-sets) című útmutatót.

**6**:

A JSON-feldolgozási hibák üzenetei mostantól az aktuális kulcs elérési útját is tartalmazzák. Csak Go 1.21 vagy újabb verzióval fordítva működik.

**7**:

A belső DNS-lekérdezések mostantól kihagyják azokat a DNS-szabályokat, amelyek `server` mezője `fakeip` típusú szerverre mutat. Az alapértelmezett DNS-szerver sem lehet `fakeip` típusú.

A módosítás szándékosan megakadályozza a helytelen használatot, és általában nem igényel beavatkozást.

**8**:

Lásd a [TUN](/configuration/inbound/tun/) inbound és a [WireGuard](/configuration/outbound/wireguard/) outbound leírását.

**9**:

Ha az URLTest egy ideig tétlen, az ütemezett késleltetésmérés szünetel.

**10**:

Néhány új [ujjlenyomattal](/configuration/shared/tls#utls) bővült a választék. Ettől a kiadástól az uTLS használatához legalább Go 1.20 szükséges.

**11**:

A `cloudflare-tls`, a `gomobile`, az `smux`, a `tfo-go` és a `wireguard-go` frissítése a legújabb verzióra, valamint a `quic-go` (`0.40.1`) és a `gvisor` (`20231204.0`) frissítése

#### 1.8.0-rc.11

* Javítások és fejlesztések

#### 1.7.8

* Javítások és fejlesztések

#### 1.8.0-rc.10

* Javítások és fejlesztések

#### 1.7.7

* A V2Ray-átvitel `path` mezőjének ellenőrzését érintő hiba javítása **1**
* Javítások és fejlesztések

**1**:

Lásd a [V2Ray-átvitel](/configuration/shared/v2ray-transport/) leírását.

#### 1.8.0-rc.7

* Javítások és fejlesztések

#### 1.8.0-rc.3

* A V2Ray-átvitel `path` mezőjének ellenőrzését érintő hiba javítása **1**
* Javítások és fejlesztések

**1**:

Lásd a [V2Ray-átvitel](/configuration/shared/v2ray-transport/) leírását.

#### 1.7.6

* Javítások és fejlesztések

#### 1.8.0-rc.1

* Javítások és fejlesztések

#### 1.8.0-beta.9

* Egyszerű hurokészlelés
* Javítások és fejlesztések

#### 1.7.5

* Javítások és fejlesztések

#### 1.8.0-alpha.17

* GSO-támogatás a TUN és a WireGuard rendszerinterfészéhez **1**
* uTLS frissítése (1.5.4) **2**
* Függőségek frissítése **3**
* Javítások és fejlesztések

**1**:

Lásd a [TUN](/configuration/inbound/tun/) inbound és a [WireGuard](/configuration/outbound/wireguard/) outbound leírását.

**2**:

Néhány új [ujjlenyomattal](/configuration/shared/tls#utls) bővült a választék. Ettől a kiadástól az uTLS használatához legalább Go 1.20 szükséges.

**3**:

A `cloudflare-tls`, a `gomobile`, az `smux`, a `tfo-go` és a `wireguard-go` frissítése a legújabb verzióra, valamint a `gvisor` frissítése (`20231204.0`)

Ettől elromolhat néhány dolog. Sok szerencsét!

#### 1.7.4

* Javítások és fejlesztések

_A hosszú várakozási idő miatt ezzel a kiadással már nem várjuk meg az Apple App Store jóváhagyását, így az Apple platformjaira később érkeznek a frissítések._

#### 1.8.0-alpha.16

* Javítások és fejlesztések

#### 1.8.0-alpha.15

* Néhány kaotikus változtatás **1**
* Javítások és fejlesztések

**1**:

A tétlen kapcsolatok memóriahasználatát optimalizáló módosítás a következő protokollokra lehet hatással.

| Protokoll | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-proxyszerver | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexelés | ✗ | ✓ |
| Egyszerű TLS (Trojan/VLESS további alprotokollok nélkül) | ✓ | /                |
| Egyéb protokollok | ✗ | ✗ |

Ezzel együtt bármi elromolhatott, ami eddig működött. Kérjük, jelezze az ebben a verzióban tapasztalt problémákat.

#### 1.8.0-alpha.13

* Javítások és fejlesztések

#### 1.8.0-alpha.10

* Új `idle_timeout` beállítás az URLTest outboundhoz **1**
* Javítások és fejlesztések

**1**:

Ha az URLTest egy ideig tétlen, az ütemezett késleltetésmérés szünetel.

#### 1.7.2

* Javítások és fejlesztések

#### 1.8.0-alpha.8

* A JSON-dekódolási hibák üzeneteinek kiegészítése a hiba környezetével **1**
* Belső fake-ip lekérdezések elutasítása **2**
* Javítások és fejlesztések

**1**:

A JSON-feldolgozási hibák üzenetei mostantól az aktuális kulcs elérési útját is tartalmazzák. Csak Go 1.21 vagy újabb verzióval fordítva működik.

**2**:

A belső DNS-lekérdezések mostantól kihagyják azokat a DNS-szabályokat, amelyek `server` mezője `fakeip` típusú szerverre mutat. Az alapértelmezett DNS-szerver sem lehet `fakeip` típusú.

A módosítás szándékosan megakadályozza a helytelen használatot, és általában nem igényel beavatkozást.

#### 1.8.0-alpha.7

* Javítások és fejlesztések

#### 1.7.1

* Javítások és fejlesztések

#### 1.8.0-alpha.6

* A szabálykészletek illesztési logikájának javítása **1**
* Javítások és fejlesztések

**1**:

A `rule_set` szabályelemben szereplő szabályok mostantól logikailag összevonhatók a szabálykészleteket használó szabállyal, így nem minden esetben érvényesül szigorú ÉS kapcsolat.

#### 1.8.0-alpha.5

* Szabálykészletek párhuzamos inicializálása
* Önálló `source_ip_is_private` és `ip_is_private` szabályok **1**

**1**:

A `private` ország soha nem létezett a GeoIP-ben, valójában a V2Ray belső megvalósítása volt. A GeoIP elavulttá válásával ezt a szabályt önállóvá tettük. Lásd a [Migráció](/migration/#a-geoip-átállítása-szabálykészletekre-migrate-geoip-to-rule-sets) című útmutatót.

#### 1.8.0-alpha.1

* A gyorsítótárfájl beállításainak leválasztása a Clash API-ról **1**
* Bemutatkozik a [szabálykészlet](/configuration/rule-set/) **2**
* Új parancsok: `sing-box geoip`, `sing-box geosite` és `sing-box rule-set` **3**
* Logikai szabályok egymásba ágyazása **4**

**1**:

Lásd a [Gyorsítótárfájl](/configuration/experimental/cache-file/) leírását és a [Migráció](/migration/#a-gyorsítótárfájl-átállítása-a-clash-api-ból-önálló-beállításokba-migrate-cache-file-from-clash-api-to-independent-options) című útmutatót.

**2**:

A szabálykészlet szabályok önálló gyűjteménye, amely a jobb teljesítmény érdekében bináris formátumra fordítható. A régi GeoIP- és Geosite-erőforrásokhoz képest többféle szabályt tartalmazhat, gyorsabban töltődik be, kevesebb memóriát használ és automatikusan frissíthető.

Lásd az [Útválasztás#rule_set](/configuration/route/#rule_set), az [Útválasztási szabály](/configuration/route/rule/), a [DNS-szabály](/configuration/dns/rule/), a [Szabálykészlet](/configuration/rule-set/), a [Forrásformátum](/configuration/rule-set/source-format/) és a [Fejléc nélküli szabály](/configuration/rule-set/headless-rule/) leírását.

A GEO-erőforrások átállításához lásd a [GeoIP átállítása szabálykészletekre](/migration/#a-geoip-átállítása-szabálykészletekre-migrate-geoip-to-rule-sets) és a [Geosite átállítása szabálykészletekre](/migration/#a-geosite-átállítása-szabálykészletekre-migrate-geosite-to-rule-sets) című részt.

**3**:

Az új parancsokkal kezelhetők a GeoIP-, Geosite- és szabálykészlet-erőforrások, és a GEO-erőforrások szabálykészletekké alakíthatók.

**4**:

Az útválasztási és DNS-szabályokban, valamint az új fejléc nélküli szabályokban a logikai szabályok mostantól további logikai szabályokat is tartalmazhatnak.

### 1.7.0

* Javítások és fejlesztések

Fontos változások az 1.6 verzió óta:

* [Útvonalak kizárásának támogatása](/configuration/inbound/tun/) a TUN inboundban
* Új [figyelési beállítás az inboundokhoz](/configuration/shared/listen/): `udp_disable_domain_unmapping` **1**
* A [HTTPUpgrade V2Ray-átvitel](/configuration/shared/v2ray-transport/#httpupgrade) támogatása **2**
* A multiplexelést és az UoT-t kezelő szerver áthelyezése az inboundba **3**
* TCP Brutal támogatása multiplexeléskor **4**
* Új útválasztási és DNS-szabályok: `wifi_ssid` és `wifi_bssid` **5**
* quic-go frissítése (v0.40.0)
* gVisor frissítése (20231113.0)

**1**:

Ha engedélyezi, a tartománynévre címzett UDP-proxykérésekre adott válaszban a leképezett tartománynév helyett a csomag eredeti címe szerepel.

Ez a beállítás azokkal a kliensekkel biztosítja a kompatibilitást, amelyek nem tudnak tartománynévvel címzett UDP-csomagokat fogadni. Ilyen például a Surge.

**2**:

A V2Ray 5.10.0 verziójában jelent meg.

Az új HTTPUpgrade-átvitel teljesítménye jobb a WebSocketénél, és alkalmasabb a CDN-ek rendeltetéstől eltérő használatára.

**3**:

Az 1.7.0 verziótól a multiplexelés alapértelmezés szerint ki van kapcsolva. Az inbound beállításai között külön engedélyezni kell.

**4**

A Hysteria Brutal torlódásvezérlési algoritmusa TCP-hez. A Linux-szerveren egy kernelmodult kell telepíteni. A részletekért lásd a [TCP Brutal](/configuration/shared/tcp-brutal/) leírását.

**5**:

Csak az Androidra és az Apple platformjaira készült grafikus kliensekben támogatott.

#### 1.7.0-rc.3

* Javítások és fejlesztések

#### 1.6.7

* Új gomb a SystemExtension eltávolításához az önálló macOS-es grafikus kliensben
* A hiányzó UDP-felhasználói környezet pótlása a TUIC és Hysteria2 inboundokban
* Javítások és fejlesztések

#### 1.7.0-rc.2

* A hiányzó UDP-felhasználói környezet pótlása a TUIC és Hysteria2 inboundokban
* Új gomb a SystemExtension eltávolításához az önálló macOS-es grafikus kliensben

#### 1.6.6

* Javítások és fejlesztések

#### 1.7.0-rc.1

* Javítások és fejlesztések

#### 1.7.0-beta.5

* gVisor frissítése (20231113.0)
* Javítások és fejlesztések

#### 1.7.0-beta.4

* Új útválasztási és DNS-szabályok: `wifi_ssid` és `wifi_bssid` **1**
* Javítások és fejlesztések

**1**:

Csak az Androidra és az Apple platformjaira készült grafikus kliensekben támogatott.

#### 1.7.0-beta.3

* A nulla TTL-érték téves visszaállításának javítása
* Javítások és fejlesztések

#### 1.6.5

* A TUIC inbound sikertelen hitelesítésekor fellépő összeomlás javítása
* Javítások és fejlesztések

#### 1.7.0-beta.2

* A TUIC inbound sikertelen hitelesítésekor fellépő összeomlás javítása
* quic-go frissítése (v0.40.0)
* Javítások és fejlesztések

#### 1.6.4

* Javítások és fejlesztések

#### 1.7.0-beta.1

* Javítások és fejlesztések

#### 1.6.3

* A profilok automatikus frissítésének javítása iOS-en és Androidon
* Javítások és fejlesztések

#### 1.7.0-alpha.11

* A profilok automatikus frissítésének javítása iOS-en és Androidon
* Javítások és fejlesztések

#### 1.7.0-alpha.10

* A tcp-brutal és a TLS együttes használatakor fellépő hiba javítása
* Az androidos kliens bezárását bizonyos esetekben megakadályozó hiba javítása
* Javítások és fejlesztések

#### 1.6.2

* Javítások és fejlesztések

#### 1.6.1

* [Androidos kliensünk](/clients/android/) már elérhető a Google Play Áruházban ▶️
* Javítások és fejlesztések

#### 1.7.0-alpha.6

* Javítások és fejlesztések

#### 1.7.0-alpha.4

* A multiplexelést és az UoT-t kezelő szerver áthelyezése az inboundba **1**
* TCP Brutal támogatása multiplexeléskor **2**

**1**:

Az 1.7.0 verziótól a multiplexelés alapértelmezés szerint ki van kapcsolva. Az inbound beállításai között külön engedélyezni kell.

**2**

A Hysteria Brutal torlódásvezérlési algoritmusa TCP-hez. A Linux-szerveren egy kernelmodult kell telepíteni. A részletekért lásd a [TCP Brutal](/configuration/shared/tcp-brutal/) leírását.

#### 1.7.0-alpha.3

* A [HTTPUpgrade V2Ray-átvitel](/configuration/shared/v2ray-transport/#httpupgrade) támogatása **1**
* Javítások és fejlesztések

**1**:

A V2Ray 5.10.0 verziójában jelent meg.

Az új HTTPUpgrade-átvitel teljesítménye jobb a WebSocketénél, és alkalmasabb a CDN-ek rendeltetéstől eltérő használatára.

### 1.6.0

* Javítások és fejlesztések

Fontos változások az 1.5 verzió óta:

* [Apple tvOS-kliensünk](/clients/apple/) már elérhető az App Store-ban 🍎
* A BBR-torlódásvezérlés frissítése a TUIC és a Hysteria2 protokollban **1**
* A Brutal torlódásvezérlés frissítése a Hysteria2-ben
* Új `brutal_debug` beállítás a Hysteria2-höz
* A régi Hysteria protokoll frissítése **2**
* Új parancs önaláírt TLS-tanúsítvány és kulcspár előállításához
* Az [elavult funkciók](/deprecated/) eltávolítása a megállapodás szerint

**1**:

A BBR-torlódásvezérlés meglévő Go-megvalósításainak egyikét sem vizsgálták felül vagy ellenőrizték egységtesztekkel. A frissítés célja a régi megvalósítás többszörös küldési hibáinak javítása, de új problémákat is okozhat.

**2**

Az eredeti szerzővel folytatott egyeztetések alapján a régi protokoll (Hysteria 1) Brutal torlódásvezérlésének és QUIC protokolljának paramétereit a Hysteria 2 beállításaihoz igazítottuk

#### 1.7.0-alpha.2

* Az 1.7.0-alpha.1 verzióban megjelent hibák javítása

#### 1.7.0-alpha.1

* [Útvonalak kizárásának támogatása](/configuration/inbound/tun/) a TUN inboundban
* Új [figyelési beállítás az inboundokhoz](/configuration/shared/listen/): `udp_disable_domain_unmapping` **1**
* Javítások és fejlesztések

**1**:

Ha engedélyezi, a tartománynévre címzett UDP-proxykérésekre adott válaszban a leképezett tartománynév helyett a csomag eredeti címe szerepel.

Ez a beállítás azokkal a kliensekkel biztosítja a kompatibilitást, amelyek nem tudnak tartománynévvel címzett UDP-csomagokat fogadni. Ilyen például a Surge.

#### 1.5.5

* Az IPv6-os `auto_route` javítása Linuxon **1**
* Külön kiadások a régi Windows- és macOS-rendszerekhez **2**
* Javítások és fejlesztések

**1**:

Ha az `auto_route` engedélyezve van, a `strict_route` pedig le van tiltva, az eszköz mostantól külső IPv6-címekről is elérhető.

**2**:

A fordításhoz a Go 1.20 verzióját használtuk. Ez az utolsó verzió, amely Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra és macOS 10.14 Mojave rendszereken is fut.

#### 1.6.0-rc.4

* Javítások és fejlesztések

#### 1.6.0-rc.1

* Külön kiadások a régi Windows- és macOS-rendszerekhez **1**
* Javítások és fejlesztések

**1**:

A fordításhoz a Go 1.20 verzióját használtuk. Ez az utolsó verzió, amely Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra és macOS 10.14 Mojave rendszereken is fut.

#### 1.6.0-beta.4

* Az IPv6-os `auto_route` javítása Linuxon **1**
* Javítások és fejlesztések

**1**:

Ha az `auto_route` engedélyezve van, a `strict_route` pedig le van tiltva, az eszköz mostantól külső IPv6-címekről is elérhető.

#### 1.5.4

* A Clash gyorsítótára miatti összeomlás javítása arm32-es eszközökön
* Javítások és fejlesztések

#### 1.6.0-beta.3

* A régi Hysteria protokoll frissítése **1**
* Javítások és fejlesztések

**1**

Az eredeti szerzővel folytatott egyeztetések alapján a régi protokoll (Hysteria 1) Brutal torlódásvezérlésének és QUIC protokolljának paramétereit a Hysteria 2 beállításaihoz igazítottuk

#### 1.6.0-beta.2

* Új parancs önaláírt TLS-tanúsítvány és kulcspár előállításához
* A Brutal torlódásvezérlés frissítése a Hysteria2-ben
* A Clash gyorsítótára miatti összeomlás javítása arm32-es eszközökön
* golang.org/x/net frissítése (v0.17.0)
* Javítások és fejlesztések

#### 1.6.0-beta.3

* A régi Hysteria protokoll frissítése **1**
* Javítások és fejlesztések

**1**

Az eredeti szerzővel folytatott egyeztetések alapján a régi protokoll (Hysteria 1) Brutal torlódásvezérlésének és QUIC protokolljának paramétereit a Hysteria 2 beállításaihoz igazítottuk

#### 1.6.0-beta.2

* Új parancs önaláírt TLS-tanúsítvány és kulcspár előállításához
* A Brutal torlódásvezérlés frissítése a Hysteria2-ben
* A Clash gyorsítótára miatti összeomlás javítása arm32-es eszközökön
* golang.org/x/net frissítése (v0.17.0)
* Javítások és fejlesztések

#### 1.5.3

* Az Android 14-gyel való kompatibilitás javítása
* Javítások és fejlesztések

#### 1.6.0-beta.1

* Javítások és fejlesztések

#### 1.6.0-alpha.5

* Az Android 14-gyel való kompatibilitás javítása
* A BBR-torlódásvezérlés frissítése a TUIC és a Hysteria2 protokollban **1**
* Javítások és fejlesztések

**1**:

A BBR-torlódásvezérlés meglévő Go-megvalósításainak egyikét sem vizsgálták felül vagy ellenőrizték egységtesztekkel. A frissítés célja az 1.6.0-alpha.1 verzióban bevezetett új megvalósítás memóriaszivárgásának javítása, de új problémákat is okozhat.

#### 1.6.0-alpha.4

* Új `brutal_debug` beállítás a Hysteria2-höz
* Javítások és fejlesztések

#### 1.5.2

* [Apple tvOS-kliensünk](/clients/apple/) már elérhető az App Store-ban 🍎
* Javítások és fejlesztések

#### 1.6.0-alpha.3

* Javítások és fejlesztések

#### 1.6.0-alpha.2

* Javítások és fejlesztések

#### 1.5.1

* Javítások és fejlesztések

#### 1.6.0-alpha.1

* A BBR-torlódásvezérlés frissítése a TUIC és a Hysteria2 protokollban **1**
* quic-go frissítése (v0.39.0)
* gVisor frissítése (20230814.0)
* Az [elavult funkciók](/deprecated/) eltávolítása a megállapodás szerint
* Javítások és fejlesztések

**1**:

A BBR-torlódásvezérlés meglévő Go-megvalósításainak egyikét sem vizsgálták felül vagy ellenőrizték egységtesztekkel. A frissítés célja a régi megvalósítás többszörös küldési hibáinak javítása, de új problémákat is okozhat.

### 1.5.0

* Javítások és fejlesztések

Fontos változások az 1.4 verzió óta:

* TLS [ECH-szerver](/configuration/shared/tls/) támogatása
* A TLS ECH-kliens beállításainak fejlesztése
* Kulcspár-előállító a TLS ECH-hoz **1**
* TLS ECH támogatása a QUIC-alapú protokollokban **2**
* KDE-támogatás a HTTP inbound `set_system_proxy` beállításához
* A Hysteria2 protokoll támogatása **3**
* Új `interrupt_exist_connections` beállítás a `Selector` és az `URLTest` outboundokhoz **4**
* DNS01 ellenőrzés támogatása a TLS-tanúsítványok ACME-alapú kiállításakor **5**
* Új parancs: `merge` **6**
* Az [elavult funkciók](/deprecated/) megjelölése

**1**:

Parancs: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Az összes inbound és outbound támogatott, beleértve a `Naiveproxy`, a `Hysteria[/2]`, a `TUIC` és a `V2ray QUIC transport` típust is.

**3**:

Lásd a [Hysteria2 inbound](/configuration/inbound/hysteria2/) és a [Hysteria2 outbound](/configuration/outbound/hysteria2/) leírását.

A protokoll leírását a [https://v2.hysteria.network](https://v2.hysteria.network) oldalon találja.

**4**:

A meglévő kapcsolatok megszakítása a kiválasztott outbound változásakor.

Ez a beállítás csak a bejövő kapcsolatokat érinti. A belső kapcsolatok mindig megszakadnak.

**5**:

Csak az `Alibaba Cloud DNS` és a `Cloudflare` támogatott. Lásd az [ACME-mezők](/configuration/shared/tls#acme-mezők-acme-fields) és a [DNS01 ellenőrzés mezői](/configuration/shared/dns01_challenge/) leírását.

**6**:

Ez a parancs a konfigurációs fájlban elérési úttal megadott erőforrásokat is feldolgozza, és tartalmukat beágyazza a konfigurációba. Ilyenek például a TLS-tanúsítványok és az SSH privát kulcsai.

#### 1.5.0-rc.6

* Javítások és fejlesztések

#### 1.4.6

* Javítások és fejlesztések

#### 1.5.0-rc.5

* Hibás hitelesítésből eredő sérülékenység javítása a SOCKS5 inboundban
* Javítások és fejlesztések

**Biztonsági közlemény**

Ez a frissítés a sing-box SOCKS inbound hibás hitelesítésből eredő sérülékenységét javítja. A hiba lehetővé teszi a támadóknak, hogy speciálisan összeállított kérésekkel megkerüljék a felhasználók hitelesítését. Mindenkinek azonnali frissítést javaslunk, aki felhasználói hitelesítést alkalmazó SOCKS-szervert tesz elérhetővé nem biztonságos környezetben.

#### 1.4.5

* Hibás hitelesítésből eredő sérülékenység javítása a SOCKS5 inboundban
* Javítások és fejlesztések

**Biztonsági közlemény**

Ez a frissítés a sing-box SOCKS inbound hibás hitelesítésből eredő sérülékenységét javítja. A hiba lehetővé teszi a támadóknak, hogy speciálisan összeállított kérésekkel megkerüljék a felhasználók hitelesítését. Mindenkinek azonnali frissítést javaslunk, aki felhasználói hitelesítést alkalmazó SOCKS-szervert tesz elérhetővé nem biztonságos környezetben.

#### 1.5.0-rc.3

* Javítások és fejlesztések

#### 1.5.0-beta.12

* Új parancs: `merge` **1**
* Javítások és fejlesztések

**1**:

Ez a parancs a konfigurációs fájlban elérési úttal megadott erőforrásokat is feldolgozza, és tartalmukat beágyazza a konfigurációba. Ilyenek például a TLS-tanúsítványok és az SSH privát kulcsai.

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

* DNS01 ellenőrzés támogatása a TLS-tanúsítványok ACME-alapú kiállításakor **1**
* Javítások és fejlesztések

**1**:

Csak az `Alibaba Cloud DNS` és a `Cloudflare` támogatott. Lásd az [ACME-mezők](/configuration/shared/tls#acme-mezők-acme-fields) és a [DNS01 ellenőrzés mezői](/configuration/shared/dns01_challenge/) leírását.

#### 1.5.0-beta.10

* Új `interrupt_exist_connections` beállítás a `Selector` és az `URLTest` outboundokhoz **1**
* Javítások és fejlesztések

**1**:

A meglévő kapcsolatok megszakítása a kiválasztott outbound változásakor.

Ez a beállítás csak a bejövő kapcsolatokat érinti. A belső kapcsolatok mindig megszakadnak.

#### 1.4.3

* Javítások és fejlesztések

#### 1.5.0-beta.8

* Javítások és fejlesztések

#### 1.4.2

* Javítások és fejlesztések

#### 1.5.0-beta.6

* A hivatalos Hysteria2-szerverrel és -klienssel kapcsolatos kompatibilitási problémák javítása
* Javítások és fejlesztések
* Az [elavult funkciók](/deprecated/) megjelölése

#### 1.5.0-beta.3

* Javítások és fejlesztések
* A Hysteria2 dokumentációjának frissítése **1**

**1**:

A dokumentációban jeleztük a hivatalos Hysteria2-szerverrel és -klienssel fellépő kompatibilitási problémákat a `fastOpen=false` beállítás vagy legalább 1200-as UDP MTU használatakor.

#### 1.5.0-beta.2

* A Hysteria2 protokoll támogatása **1**
* Javítások és fejlesztések

**1**:

Lásd a [Hysteria2 inbound](/configuration/inbound/hysteria2/) és a [Hysteria2 outbound](/configuration/outbound/hysteria2/) leírását.

A protokoll leírását a [https://v2.hysteria.network](https://v2.hysteria.network) oldalon találja.

#### 1.5.0-beta.1

* TLS [ECH-szerver](/configuration/shared/tls/) támogatása
* A TLS ECH-kliens beállításainak fejlesztése
* Kulcspár-előállító a TLS ECH-hoz **1**
* TLS ECH támogatása a QUIC-alapú protokollokban **2**
* KDE-támogatás a HTTP inbound `set_system_proxy` beállításához

**1**:

Parancs: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Az összes inbound és outbound támogatott, beleértve a `Naiveproxy`, a `Hysteria`, a `TUIC` és a `V2ray QUIC transport` típust is.

#### 1.4.1

* Javítások és fejlesztések

### 1.4.0

* Hibajavítások és a függőségek frissítése

Fontos változások az 1.3 verzió óta:

* A TUIC támogatása **1**
* Új `udp_over_stream` beállítás a TUIC-klienshez **2**
* A MultiPath TCP támogatása **3**
* Új beállítások a TUN inboundhoz: `include_interface` és `exclude_interface`
* Ismétlődő feladatok szüneteltetése hálózat hiányában vagy az eszköz tétlenségekor
* Az Androidra és az Apple platformjaira készült kliensek fejlesztése

*1*:

Lásd a [TUIC inbound](/configuration/inbound/tuic/) és a [TUIC outbound](/configuration/outbound/tuic/) leírását.

**2**:

Ez az [UDP over TCP protokoll](/configuration/shared/udp-over-tcp/) TUIC-ra átültetett változata. Olyan, QUIC-adatfolyamon alapuló UDP-továbbítási módot biztosít, amelyet maga a TUIC nem kínál. Mivel kiegészítő protokollról van szó, szerverként a sing-boxot vagy egy másik, a protokollal kompatibilis programot kell használnia.

Ez a mód a szokásos UDP-proxyzás során nem jár előnnyel. Csak folyamatos UDP-forgalom (lényegében QUIC-adatfolyamok) továbbítására használja.

*3*:

A sing-boxot ehhez a Go 1.21 verziójával kell lefordítani.

#### 1.4.0-rc.3

* Javítások és fejlesztések

#### 1.4.0-rc.2

* Javítások és fejlesztések

#### 1.4.0-rc.1

* Az UDP-kezelés javítása a TUIC-ban

#### 1.4.0-beta.6

* Új `udp_over_stream` beállítás a TUIC-klienshez **1**
* Új beállítások a TUN inboundhoz: `include_interface` és `exclude_interface`
* Javítások és fejlesztések

**1**:

Ez az [UDP over TCP protokoll](/configuration/shared/udp-over-tcp/) TUIC-ra átültetett változata. Olyan, QUIC-adatfolyamon alapuló UDP-továbbítási módot biztosít, amelyet maga a TUIC nem kínál. Mivel kiegészítő protokollról van szó, szerverként a sing-boxot vagy egy másik, a protokollal kompatibilis programot kell használnia.

Ez a mód a szokásos UDP-proxyzás során nem jár előnnyel. Csak folyamatos UDP-forgalom (lényegében QUIC-adatfolyamok) továbbítására használja.

#### 1.4.0-beta.5

* Javítások és fejlesztések

#### 1.4.0-beta.4

* A csoportok kibontott állapotának megőrzése a grafikus kliensekben
* Javítások és fejlesztések

#### 1.4.0-beta.3

* Javítások és fejlesztések

#### 1.4.0-beta.2

* A MultiPath TCP támogatása **1**
* A QUIC-támogatás megszüntetése a Go 1.18 és 1.19 verziójában a függőségek változásai miatt
* Javítások és fejlesztések

*1*:

A sing-boxot ehhez a Go 1.21 verziójával kell lefordítani.

#### 1.4.0-beta.1

* A TUIC támogatása **1**
* Ismétlődő feladatok szüneteltetése hálózat hiányában vagy az eszköz tétlenségekor
* Javítások és fejlesztések

*1*:

Lásd a [TUIC inbound](/configuration/inbound/tuic/) és a [TUIC outbound](/configuration/outbound/tuic/) leírását.

#### 1.3.6

* Javítások és fejlesztések

#### 1.3.5

* Javítások és fejlesztések
* Bemutatkoznak az [Apple tvOS](/clients/apple/) platformra készült kliensalkalmazásaink **1**
* Alkalmazásonkénti proxybeállítások és telepítéskor vagy frissítéskor aktiválódó eseményindítók az androidos kliensben
* Profilmegosztás az Android-, iOS- és macOS-kliensekben

**1**:

Mivel az alkalmazáshoz tvOS 17 szükséges, egyelőre nem nyújtható be az App Store-ba, és csak a TestFlighton keresztül tölthető le.

#### 1.3.4

* Javítások és fejlesztések
* Már az [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)-ban is elérhetők vagyunk, és mindig ingyenesek maradunk! A szigorúbb és lassabb ellenőrzés miatt az áruházi verziók később jelennek meg.
* Elkészítettük a macOS-kliens önálló változatát, mivel az eredeti alkalmazásbővítmény az App Store-on keresztüli terjesztéstől függ. Az önálló változat a kiadás fájljai közül SFM-version-universal.zip néven tölthető le.

#### 1.3.3

* Javítások és fejlesztések

#### 1.3.1-rc.1

* Hibajavítások és a függőségek frissítése

#### 1.3.1-beta.3

* Bemutatkoznak [új iOS](/clients/apple/)- és [macOS](/clients/apple/)-kliensalkalmazásaink **1**
* Javítások és fejlesztések

**1**:

A régi TestFlight-link és alkalmazás már nem használható.

#### 1.3.1-beta.2

* Hibajavítások és a függőségek frissítése

#### 1.3.1-beta.1

* Javítások és fejlesztések

### 1.3.0

* Hibajavítások és a függőségek frissítése

Fontos változások az 1.2 verzió óta:

* A [FakeIP](/configuration/dns/fakeip/) támogatása **1**
* A multiplexelés fejlesztése **2**
* A [fordított DNS-leképezés](/configuration/dns#reverse_mapping) támogatása
* Új DNS-szabályművelet: `rewrite_ttl`
* Új Clash API-beállítás: `store_fakeip`
* Több társ támogatása a [WireGuard](/configuration/outbound/wireguard#peers) outboundban
* Hurokészlelés
* A Clash API kompatibilissé tétele a Clash.Meta API-val
* A Yacd-meta alapértelmezett letöltése, ha a Clash megadott `external_ui` könyvtára üres
* Útvonal és fejlécek beállítása a HTTP outboundban
* Az URLTest ellenőrzésének megismétlése hálózatváltás után
* A `system` TUN-verem javítása iOS-en
* A hálózatfigyelő javítása Androidon és iOS-en
* A VLESS és az XUDP protokoll frissítése
* A splice együttműködése a forgalmi statisztikákat gyűjtő rendszerekkel, például a Clash API-val
* A tétlen kapcsolatok memóriahasználatának jelentős csökkentése
* A DNS-gyorsítótárazás javítása
* Új `independent_cache` [beállítás](/configuration/dns#independent_cache) a DNS-hez
* A Shadowsocks-kliens újraírása
* A multiplexelés támogatása a VLESS outboundban
* A rendszer TUN-vermének működéséhez szükséges Windows-tűzfalszabályok automatikus hozzáadása
* A TLS 1.2 támogatásának javítása a ShadowTLS-kliensben
* Új `cache_id` [beállítás](/configuration/experimental/cache-file/#cache_id) a Clash gyorsítótárfájljához
* A `local` DNS-átvitel javítása Androidon

*1*:

További információt a [gyakori kérdések](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) között talál.

*2*:

A multiplexelés új protokollal (`h2mux`) és beállítással (`padding`) bővült. Lásd a [Multiplexelés](/configuration/shared/multiplex/) leírását.

#### 1.3-rc2

* A `local` DNS-átvitel javítása Androidon
* Hibajavítások és a függőségek frissítése

#### 1.3-rc1

* Hibajavítások és a függőségek frissítése

#### 1.3-beta14

* Javítások és fejlesztések

#### 1.3-beta13

* A fakeip-tartományok feloldásának javítása  **1**
* Az L3-útválasztás elavulttá nyilvánítása
* Hibajavítások és a függőségek frissítése

**1**:

Ha a kapcsolat célcíme a fakeip szolgáltatásból származik, a rendszer kihagyja a fakeip típusú szervert használó DNS-szabályokat.

#### 1.3-beta12

* A rendszer TUN-vermének működéséhez szükséges Windows-tűzfalszabályok automatikus hozzáadása
* A TLS 1.2 támogatásának javítása a ShadowTLS-kliensben
* Új `cache_id` [beállítás](/configuration/experimental/cache-file/#cache_id) a Clash gyorsítótárfájljához
* Javítások és fejlesztések

#### 1.3-beta11

* Hibajavítások és a függőségek frissítése

#### 1.3-beta10

* A közvetlen másolás javítása **1**
* A DNS-gyorsítótárazás javítása
* Új `independent_cache` [beállítás](/configuration/dns#independent_cache) a DNS-hez
* A Shadowsocks-kliens újraírása **2**
* A multiplexelés támogatása a VLESS outboundban
* A TCP-kapcsolatok életben tartásának beállítása a WireGuard gVisor vermében
* Javítások és fejlesztések

**1**:

* A splice együttműködése a forgalmi statisztikákat gyűjtő rendszerekkel, például a Clash API-val
* A tétlen kapcsolatok memóriahasználatának jelentős csökkentése

**2**:

Javult a teljesítmény és csökkent a memóriahasználat.

#### 1.3-beta9

* A multiplexelés fejlesztése **1**
* Javítások és fejlesztések

*1*:

A multiplexelés új protokollal (`h2mux`) és beállítással (`padding`) bővült. Lásd a [Multiplexelés](/configuration/shared/multiplex/) leírását.

#### 1.2.6

* Hibajavítások és a függőségek frissítése

#### 1.3-beta8

* A `system` TUN-verem javítása iOS-en
* A hálózatfigyelő javítása Androidon és iOS-en
* A VLESS és az XUDP protokoll frissítése **1**
* Javítások és fejlesztések

*1*:

Ha a vision adatfolyam engedélyezve van, ez a frissítés megszakítja a kompatibilitást az XUDP korábbi VLESS-megvalósításával.

#### 1.3-beta7

* Új beállítások a HTTP outboundhoz: `path` és `headers`
* Több felhasználó támogatása a régi Shadowsocks AEAD inboundban
* Javítások és fejlesztések

#### 1.2.4

* Javítások és fejlesztések

#### 1.3-beta6

* A WireGuard újracsatlakozásának javítása
* Az URLTest ellenőrzésének megismétlése hálózatváltás után
* Hibajavítások és a függőségek frissítése

#### 1.3-beta5

* A Clash API kompatibilissé tétele a Clash.Meta API-val
* A Yacd-meta alapértelmezett letöltése, ha a Clash megadott `external_ui` könyvtára üres
* Útvonal és fejlécek beállítása a HTTP outboundban
* Javítások és fejlesztések

#### 1.3-beta4

* Hibajavítások

#### 1.3-beta2

* A clash-dashboard letöltése, ha a Clash megadott `external_ui` könyvtára üres
* Hibajavítások és a függőségek frissítése

#### 1.3-beta1

* A [fordított DNS-leképezés](/configuration/dns#reverse_mapping) támogatása
* Az [L3-útválasztás](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) támogatása **1**
* Új DNS-szabályművelet: `rewrite_ttl`
* A [FakeIP](/configuration/dns/fakeip/) támogatása **2**
* Új Clash API-beállítás: `store_fakeip`
* Több társ támogatása a [WireGuard](/configuration/outbound/wireguard#peers) outboundban
* Hurokészlelés

*1*:

Jelenleg [a kapcsolatok közvetlenül a WireGuardhoz irányíthatók](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) vele, illetve az IP-rétegben letilthatók.

*2*:

További információt a [gyakori kérdések](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) között talál.

#### 1.2.3

* Bemutatkozik [új androidos kliensalkalmazásunk](/clients/android/)
* A tartománynevekre irányuló UDP-forgalom célcímfordításának javítása
* A reality protokoll frissítése
* A DNS-válaszok TTL-értékének kiszámítását érintő hiba javítása
* A V2Ray HTTP-átvitel kompatibilitásának javítása
* Hibajavítások és a függőségek frissítése

#### 1.2.2

* Az `any` outbound elfogadása a DNS-szabályokban **1**
* Hibajavítások és a függőségek frissítése

*1*:

Az `any` outboundszabállyal mostantól illeszthetők a szervercímekre vonatkozó lekérdezések, így nem kell az összes szerver tartománynevét felsorolni a `domain` szabályban.

#### 1.2.1

* A V2Ray HTTP-átvitel kéréseiből hiányzó alapértelmezett gépnév pótlása
* A DNS-gyorsítótár ürítése macOS-en a TUN indításakor és leállításakor
* A TUN DNS-átirányítása és a systemd-resolved közötti kompatibilitás javítása

### 1.2.0

* Hibajavítások és a függőségek frissítése

Fontos változások az 1.1 verzió óta:

* Bemutatkozik [új iOS-kliensalkalmazásunk](/clients/apple/)
* Bemutatkozik [az UDP over TCP protokoll 2-es verziója](/configuration/shared/udp-over-tcp/)
* Új [platformbeállítások](/configuration/inbound/tun#platform) a TUN inboundhoz
* A [ShadowTLS protokoll 3-as verziója](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* A [VLESS-szerver](/configuration/inbound/vless/) és a [vision](/configuration/outbound/vless#flow) támogatása
* A [reality TLS](/configuration/shared/tls/) támogatása
* Új [NTP szolgáltatás](/configuration/ntp/)
* A [DHCP DNS-szerver](/configuration/dns/server/) támogatása
* A [gépkulcs ellenőrzésének](/configuration/outbound/ssh/) támogatása SSH esetén
* Új DNS-szabályelem: [query_type](/configuration/dns/rule/)
* Tartalékmegoldás támogatása a V2Ray-átvitelhez
* Egyéni TLS-szerver támogatása a HTTP-alapú V2Ray-átviteli módokhoz
* Állapotellenőrzés a HTTP-alapú V2Ray-átviteli módokhoz
* Több konfiguráció támogatása

#### 1.2-rc1

* Hibajavítások és a függőségek frissítése

#### 1.2-beta10

* Több konfiguráció támogatása **1**
* Hibajavítások és a függőségek frissítése

*1*:

A `--config` vagy a `-c` paraméter mostantól többször is megadható. Az új `--config-directory` vagy `-C` paraméterrel egy könyvtár összes konfigurációs fájlját betöltheti.

A betöltött konfigurációs fájlokat a rendszer név szerint rendezi. Az összevonás sorrendjét a fájlnevek elé írt számokkal szabályozhatja.

#### 1.1.7

* A VMess-szerver stabilitásának javítása
* Az alapértelmezett interfész hibás azonosításának javítása Windowson az `auto_detect_interface` használatakor
* Hibajavítások és a függőségek frissítése

#### 1.2-beta9

* Bemutatkozik [az UDP over TCP protokoll 2-es verziója](/configuration/shared/udp-over-tcp/)
* Állapotellenőrzés a HTTP-alapú V2Ray-átviteli módokhoz
* A short_id hosszkorlátjának eltávolítása a reality TLS-beállításaiból
* Hibajavítások és a függőségek frissítése

#### 1.2-beta8

* A reality és az uTLS könyvtár frissítése
* Az alapértelmezett interfész hibás azonosításának javítása Windowson az `auto_detect_interface` használatakor

#### 1.2-beta7

* A VLESS vision alprotokollja és az Xray-core kliens közötti kompatibilitási hiba javítása
* A VMess-szerver stabilitásának javítása

#### 1.2-beta6

* Bemutatkozik [új iOS-kliensalkalmazásunk](/clients/apple/)
* Új [platformbeállítások](/configuration/inbound/tun#platform) a TUN inboundhoz
* Egyéni TLS-szerver támogatása a HTTP-alapú V2Ray-átviteli módokhoz
* Új generate parancsok
* Az XUDP alapértelmezett engedélyezése a VLESS-ben
* A reality szerver frissítése
* A vision protokoll frissítése
* [A felhasználó flow beállításának javítása a VLESS-szerveren](/configuration/inbound/vless#usersflow)
* Hibajavítások
* Függőségek frissítése

#### 1.2-beta5

* A [VLESS-szerver](/configuration/inbound/vless/) és a [vision](/configuration/outbound/vless#flow) támogatása
* A [reality TLS](/configuration/shared/tls/) támogatása
* A privát címek illesztésének javítása

#### 1.1.6

* A VMess-kérések továbbfejlesztése
* Az IPv6-átirányítás javítása Linuxon
* A GeoIP private szabály illesztésének javítása
* A Hysteria UDP-üzeneteinek feldolgozását érintő hiba javítása
* A SOCKS CONNECT válasz javítása
* A VMess fejlécvédelmének kikapcsolása engedélyezett átviteli mód esetén
* A QUIC v2 verziószámának és kezdeti sóértékének frissítése

#### 1.2-beta4

* Új [NTP szolgáltatás](/configuration/ntp/)
* Több szervernév és felhasználó támogatása a ShadowTLS-ben
* Szigorú mód támogatása a ShadowTLS v3-ban
* uTLS-támogatás a ShadowTLS v3-ban

#### 1.2-beta3

* A QUIC v2 verziószámának és kezdeti sóértékének frissítése
* A ShadowTLS v3 megvalósításának javítása

#### 1.2-beta2

* A [ShadowTLS protokoll 3-as verziója](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Tartalékmegoldás támogatása a V2Ray-átvitelhez
* A Hysteria UDP-üzeneteinek feldolgozását érintő hiba javítása
* A SOCKS CONNECT válasz javítása
* A VMess fejlécvédelmének kikapcsolása engedélyezett átviteli mód esetén

#### 1.2-beta1

* A [DHCP DNS-szerver](/configuration/dns/server/) támogatása
* A [gépkulcs ellenőrzésének](/configuration/outbound/ssh/) támogatása SSH esetén
* Új DNS-szabályelem: [query_type](/configuration/dns/rule/)
* V2Ray API a [felhasználói statisztikákhoz](/configuration/experimental/v2ray-api/#statsusers)
* Új Clash API a DNS-lekérdezésekhez
* A VMess-kérések továbbfejlesztése
* Az IPv6-átirányítás javítása Linuxon
* A GeoIP private szabály illesztésének javítása

#### 1.1.5

* A Go 1.20 támogatása
* Az inbound alapértelmezett DF-értékének javítása
* Az auth_user alapú útválasztás javítása a Naive inboundban
* A gRPC lite fejlécének javítása
* A kis- és nagybetűk azonos kezelése a tartománynevek illesztésekor az útválasztási szabályokban

#### 1.1.4

* A DNS-napló javítása
* A lezárt h2-kapcsolatra történő írás hibájának javítása
* Az UDP-alapú DNS-átvitel létrehozásának javítása önmagában megadott IPv6-címből

#### 1.1.2

* A HTTP-proxy hitelesítésének javítása
* A felhasználó azonosításának javítása adatfolyam-alapú csomagkapcsolatoknál
* A DNS-válaszok TTL-értékének javítása
* A csomagkapcsolatok felülbírálásának javítása
* A rendszerproxy kivétellistájának megőrzése
* A DNS-naplózás fejlesztése

#### 1.1.1

* Az ACME-konfiguráció javítása
* A VMess csomagkapcsolatainak javítása
* A quic-go DF-beállítási hibaüzenetének elnémítása

#### 1.1

* A Clash gyorsítótára lezárásának javítása

Fontos változások az 1.0 verzió óta:

* Az Android VpnService szolgáltatásával való együttműködés támogatása
* TUN-támogatás a WireGuard outboundban
* A rendszer TUN-vermének támogatása
* Megjegyzések kiszűrése a konfigurációból
* A Proxy Protocol fejléc választhatóvá tétele
* A Clash mód és a tartós állapotmentés támogatása
* TLS ECH és uTLS támogatása a kimenő TLS-beállításokban
* Beépített simple-obfs és v2ray-plugin
* Új ShadowsocksR outbound
* Új VLESS outbound és XUDP-támogatás
* A Hysteria TCP-kapcsolatainál már nem kell megvárni a kézfogásra adott választ
* A V2Ray mux támogatása minden inboundban
* XUDP-támogatás a VMessben
* A WebSocket írási műveleteinek fejlesztése
* A TProxy válaszküldésének finomítása
* A Windows több hálózati kapcsolaton végzett alapértelmezett DNS-feloldása miatti DNS-szivárgás javítása
* Új sniff_timeout figyelési beállítás
* Egyéni útvonalak támogatása a TUN-ban
* A WireGuard fenntartott bájtjainak testreszabása
* A bind_address szétválasztása IPv4- és IPv6-beállításokra
* A ShadowTLS v1 és v2 támogatása

#### 1.1-rc1

* A h2-szerver TLS-beállításainak javítása
* A többfelhasználós Shadowsocks inboundban hibás titkosítási módszer megadásakor fellépő összeomlás javítása
* Az UDP-figyelés javítása
* Az érvénytelen csomagok ellenőrzésének javítása macOS-en

#### 1.1-beta18

* A ShadowTLS-szerver aktív szondázás elleni védelmének erősítése **1**

**1**:

A `fallback_after` beállítást eltávolítottuk.

#### 1.1-beta17

* A ShadowTLS-szerver javítása **1**

*1*:

Új beállítás: [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Az x/h2 új határidő-kezelésének támogatása
* A csővezetéken keresztüli másolás javítása
* Az XPlus-csomagok visszafejtésének javítása
* A folyamatnév szerinti illesztés javítása macOS Ventura rendszeren
* Az smux-kapcsolatok életben tartásának javítása
* A VMess-kérések pufferének javítása
* A h2c-átvitel javítása
* A Tor GeoIP-kezelésének javítása
* Az UDP-kapcsolat felépítésének javítása a mux kliensben
* Az alapértelmezett DNS-átviteli stratégia javítása

#### 1.1-beta16

* A ShadowTLS-szerver fejlesztése
* Az alapértelmezett DNS-átviteli stratégia javítása
* uTLS frissítése (v1.2.0)

#### 1.1-beta15

* Az x/h2 új határidő-kezelésének támogatása
* Az UDP-kapcsolat felépítésének javítása a mux kliensben
* A DNS-puffer javítása
* A QUIC-alapú DNS-lekérdezések újrapróbálásának javítása
* A TLS-konfiguráció létrehozásának javítása
* A WebSocket ALPN-kezelésének javítása
* A Tor GeoIP-kezelésének javítása

#### 1.1-beta14

* Több felhasználó támogatása a Hysteria inboundban **1**
* Egyéni TLS-kliens támogatása a szabványos gRPC-hez
* Az smux-kapcsolatok életben tartásának javítása
* A VMess-kérések pufferének javítása
* A helyi DNS-szerver alapértelmezett működésének javítása
* A h2c-átvitel javítása

*1*:

Az `auth` és az `auth_str` mezőt a `users` mező váltotta fel.

#### 1.1-beta13

* A feldolgozók számának beállítása a WireGuard outboundban
* A bind_address szétválasztása IPv4- és IPv6-beállításokra
* A WFP kezelésének áthelyezése a szigorú útválasztásba
* A WireGuard outbound lezárásakor fellépő pánik javítása
* A folyamatnév szerinti illesztés javítása macOS Ventura rendszeren
* A QUIC-kapcsolatok áttelepítésének javítása (@HyNetwork)
* A QUIC-kliens SNI-kezelésének javítása (@HyNetwork)

#### 1.1-beta12

* Az uTLS-konfiguráció javítása
* quic-go frissítése (v0.30.0)
* cloudflare-tls frissítése (go1.18.7)

#### 1.1-beta11

* A WireGuard fenntartott bájtjainak testreszabása
* A ShadowTLS v2 javítása
* A h3-alapú DNS-átvitel javítása
* A csővezetéken keresztüli másolás javítása
* Az XPlus-csomagok visszafejtésének javítása
* A V2Ray API javítása
* A hálózat hiányát jelző hibaüzenet elnémítása
* A helyi DNS-átvitel fejlesztése

#### 1.1-beta10

* Új [sniff_timeout](/configuration/shared/listen#sniff_timeout) figyelési beállítás
* [Egyéni útvonalak](/configuration/inbound/tun#inet4_route_address) támogatása a TUN-ban **1**
* Az interfészfigyelő javítása
* A WebSocket-fejléc számára fenntartott pufferterület javítása
* Az uTLS-kézfogás javítása
* Az SSH outbound javítása
* A töredezett QUIC ClientHello üzenetek felismerésének javítása
* A Hysteria DF-kezelésének javítása
* Túlcsordulás javítása a Naive-ban
* A cél ellenőrzése az UDP-kapcsolat felépítése előtt
* uTLS frissítése (v1.1.5)
* tfo-go frissítése (v2.0.2)
* fsnotify frissítése (v1.6.0)
* grpc frissítése (v1.50.1)

*1*:

Windowson eltávolítottuk a `strict_route` beállítást.

#### 1.0.6

* Az SSH outbound javítása
* A töredezett QUIC ClientHello üzenetek felismerésének javítása
* Túlcsordulás javítása a Naive-ban
* A cél ellenőrzése az UDP-kapcsolat felépítése előtt

#### 1.1-beta9

* Az útválasztás javítása Windowson **1**
* Új [V2Ray statisztikai API](/configuration/experimental/v2ray-api/)
* A ShadowTLS v2 támogatása **2**
* Javítások és fejlesztések

**1**:

* A Windows [több hálózati kapcsolaton végzett alapértelmezett DNS-feloldása](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) miatti DNS-szivárgás javítása
* A Windows DNS-gyorsítótárának ürítése indításkor és leállításkor

**2**:

Lásd a [ShadowTLS inbound](/configuration/inbound/shadowtls#version) és a [ShadowTLS outbound](/configuration/outbound/shadowtls#version) leírását.

#### 1.1-beta8

* A lezáráskor fellépő erőforrás-szivárgások javítása
* A WebSocket írási műveleteinek fejlesztése
* A TProxy válaszküldésének finomítása
* A 4in6 feldolgozásának finomítása
* A Shadowsocks-bővítmények javítása
* Az átviteli kapcsolatból hiányzó forráscím pótlása
* A teljes tartománynévvel (FQDN) létrehozott kimenő SOCKS5-kapcsolatok javítása
* A forráscím kiolvasásának javítása a grpc-go esetén

#### 1.0.5

* Az átviteli kapcsolatból hiányzó forráscím pótlása
* A teljes tartománynévvel (FQDN) létrehozott kimenő SOCKS5-kapcsolatok javítása
* A forráscím kiolvasásának javítása a grpc-go esetén

#### 1.1-beta7

* A V2Ray mux és az XUDP támogatása a VMess inboundban
* XUDP-támogatás a VMess outboundban
* A DF alapértelmezett letiltása a direct outboundban
* Az 1.1-beta6 verzió hibáinak javítása

#### 1.1-beta6

* Új [URLTest outbound](/configuration/outbound/urltest/)
* Az 1.1-beta5 verzió hibáinak javítása

#### 1.1-beta5

* A címkék megjelenítése a version parancs kimenetében
* A Clash üdvözlőoldalának átirányítása a külső felületre
* A ShadowsocksR megvalósításának áthelyezése a Clashbe
* A gVisor választhatóvá tétele **1**
* Áttérés a miekg/dns könyvtárra
* A címhez kötés vezérlésének átdolgozása
* A go1.18 használatakor fellépő fordítási hiba javítása
* A Clash store-selected beállításának javítása
* A gRPC-kapcsolatok lezárásának javítása
* A portszabályok illesztési logikájának javítása
* A proxytípus javítása a Clash API-ban

*1*:

A `no_gvisor` fordítási címkét a `with_gvisor` váltotta fel.

A TUN alapértelmezett verme mostantól a system.

#### 1.0.4

* A gRPC-kapcsolatok lezárásának javítása
* A portszabályok illesztési logikájának javítása
* A proxytípus javítása a Clash API-ban

#### 1.1-beta4

* Beépített simple-obfs és v2ray-plugin [Shadowsocks-bővítmények](/configuration/outbound/shadowsocks#plugin)
* Új [ShadowsocksR outbound](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* A [VLESS outbound és az XUDP](/configuration/outbound/vless/) támogatása
* A Hysteria TCP-kapcsolatainál már nem kell megvárni a kézfogásra adott választ
* A SOCKS4-kliens javítása
* A Hysteria inbound javítása
* Az egyidejű írás hibájának javítása

#### 1.0.3

* A SOCKS4-kliens javítása
* A Hysteria inbound javítása
* Az egyidejű írás hibájának javítása

#### 1.1-beta3

* Egyéni TLS-kliens használatának javítása a HTTP/2-kliensben
* Az 1.1-beta2 verzió hibáinak javítása

#### 1.1-beta2

* A Clash mód és a tartós állapotmentés támogatása **1**
* TLS ECH és uTLS támogatása a kimenő TLS-beállításokban **2**
* A SOCKS4-kérés javítása
* Az üres DNS-eredmények feldolgozásának javítása

*1*:

Mostantól támogatott a módváltás a Clash API-n keresztül, valamint a `store-selected` beállítás. Lásd a [Kísérleti funkciók](/configuration/experimental/) leírását.

*2*:

Az ECH (Encrypted Client Hello) olyan TLS-bővítmény, amellyel a kliens titkosíthatja a ClientHello üzenetének első részét. Lásd a [TLS#ECH](/configuration/shared/tls/#ech-mezők-ech-fields) leírását.

Az uTLS a „crypto/tls” könyvtár elágazása, amely védelmet nyújt a ClientHello ujjlenyomata alapján történő azonosítás ellen. Lásd a [TLS#uTLS](/configuration/shared/tls#utls) leírását.

#### 1.0.2

* A SOCKS4-kérés javítása
* Az üres DNS-eredmények feldolgozásának javítása

#### 1.1-beta1

* Az Android VpnService szolgáltatásával való együttműködés támogatása **1**
* TUN-támogatás a WireGuard outboundban **2**
* A rendszer TUN-vermének támogatása **3**
* Megjegyzések kiszűrése a konfigurációból **4**
* A Proxy Protocol fejléc választhatóvá tétele
* Az egyirányú lezárás támogatása az smuxban
* A DF alapértelmezett beállítása UDP esetén **5**
* A TUN alapértelmezett MTU-értékének beállítása 9000-re
* gVisor frissítése (20220905.0)

*1*:

A korábbi verziókban az Android VPN-je nem működött bekapcsolt TUN mellett.

Mostantól a TUN VPN-en keresztül és a VPN TUN-on keresztül is használható. Lásd a [TUN inbound](/configuration/inbound/tun#auto_route) leírását.

*2*:

A korábbi kiadásokban a WireGuard outbound a kisebb teljesítményű virtuális gVisor-interfészt használta.

A rendszerinterfész automatikus támogatásával a wireguard-go teljesítményét éri el.

*3*:

Nem függ a gVisortól, és egyes esetekben jobb teljesítményt nyújt.

A kompatibilitása korlátozottabb, ezért egyes környezetekben előfordulhat, hogy nem használható.

*4*:

A JSON-konfigurációs fájlok mostantól megjegyzéseket is tartalmazhatnak.

*5*:

Az UDP-csomagok töredezése alapértelmezés szerint mostantól le van tiltva.

Többek között a shadowsocks-libev, a shadowsocks-rust és a quic-go is alapértelmezés szerint letiltja a szegmentálást.

Lásd a [Kapcsolatfelépítési mezők](/configuration/shared/dial#udp_fragment) és a [Figyelési mezők](/configuration/shared/listen#udp_fragment) leírását.

#### 1.0.1

* A 4in6-címek illesztésének javítása az ip_cidr mezőben
* A naplózási szint formátumhibájának javítása a Clash API-ban
* Az ismeretlen proxytípus hibájának javítása a Clash API-ban

#### 1.0

* A WireGuard újracsatlakozásának javítása
* A Naive inbound javítása
* A JSON-formátumhibák hibaüzenetének javítása
* A VMess leállítási jelzésének feldolgozását érintő hiba javítása
* A Hysteria adatfolyamhibájának javítása
* A figyelő lezárásának javítása a proxyproto hibája esetén

#### 1.0-rc1

* A napló időbélyegeinek kiírását érintő hiba javítása
* A nulla érték írásának javítása
* A párhuzamos kapcsolatfelépítés javítása a direct outboundban
* Az UDP-csomagok írásának javítása a Trojanban
* A DNS-útválasztás javítása
* Attribútumok támogatása a Geosite-ban
* A [kapcsolatfelépítési mezők](/configuration/shared/dial/) dokumentációjának frissítése

#### 1.0-beta3

* [Láncba kapcsolt inboundok](/configuration/shared/listen#detour) támogatása
* Új process_path szabályelem
* Átirányítás támogatása macOS-en
* ShadowTLS [inbound](/configuration/inbound/shadowtls/), [outbound](/configuration/outbound/shadowtls/) és [példák](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Az androidos csomagkeresés javítása a tulajdonostól eltérő felhasználóknál
* A socksaddr típusfeltételének javítása
* Az smux-munkamenet állapotának javítása
* Az inboundok és outboundok dokumentációjának átdolgozása
* Kisebb javítások

#### 1.0-beta2

* Új strict_route beállítás a [TUN inboundhoz](/configuration/inbound/tun#strict_route)
* A packetaddr támogatása a [VMess outboundban](/configuration/outbound/vmess/#packet_encoding)
* Új, jobb teljesítményű alternatív gRPC-megvalósítás
* Új [Docker-lemezkép](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* A cél felülbírálásának javítása protokollfelismeréskor

#### 1.0-beta1

* Első kiadás

##### 2022/08/26

* Az IPv6-útválasztás javítása Linuxon
* A DNS-üzenetek olvasásának javítása

##### 2022/08/25

* Engedélyezett TLS esetén a VMess az auto helyett a zero beállítást használja
* ALPN-alapú tartalék cél a Trojanhoz
* Az ip_cidr szabály fejlesztése
* A bind_address formázásának javítása
* A HTTP-proxy javítása tömörített válaszok esetén
* A kapcsolatok útválasztásának javítása

##### 2022/08/24

* A Naive kitöltésének javítása
* A Unix keresési útvonalának javítása
* A nem kétirányú kapcsolatok lezárásának javítása
* Az ACME EAB támogatása
* A túl korai lezárás javítása Windowson és az összes kivétel kezelése
* A dokumentáció első egyszerűsített kínai (zh-CN) fordítása

##### 2022/08/23

* A [V2Ray-átvitel](/configuration/shared/v2ray-transport/) támogatása a VMess és a Trojan protokollban
* Titkosítatlan HTTP-kérések engedélyezése a Naive inboundban (így nginxszel is használható)
* A Proxy Protocol támogatása
* Memória felszabadítása indítás után
* Az X-Forward-For fejléc feldolgozása HTTP-kérésekben
* A SIGHUP jelzés kezelése

##### 2022/08/22

* Külön stratégia beállítása az egyes [DNS-szerverekhez](/configuration/dns/server/)
* A kötési cím megadása az outbound beállításaiban

##### 2022/08/21

* Új [Tor outbound](/configuration/outbound/tor/)
* Új [SSH outbound](/configuration/outbound/ssh/)

##### 2022/08/20

* Kísérlet az IP-cím kinyerésére a socksaddr FQDN-mezőjéből
* A csomagok beolvasásának javítása Android 12-n
* Az útválasztás javítása egyes androidos eszközökön
* A linuxos folyamatkereső fejlesztése
* A felhasználónevet és jelszót tartalmazó SOCKS5-hitelesítési kérés írásának javítása
* Az interfészhez kötés kihagyása privát célcímű kapcsolatoknál
* [Tartalék cél a Trojan-kapcsolatokhoz](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Hysteria [inbound](/configuration/inbound/hysteria/) és [outbound](/configuration/outbound/hysteria/)
* Új [ACME-alapú TLS-tanúsítványkiállító](/configuration/shared/tls/)
* Konfiguráció beolvasása a szabványos bemenetről (-c stdin)
* gVisor frissítése (20220815.0)

##### 2022/08/18

* A folyamatkeresés javítása az lwIP verem használatakor
* A Shadowsocks-szerver összeomlásának javítása
* A TUN összeomlásának javítása Darwinon
* A napló fájlba írásának javítása

##### 2022/08/17

* Az aszinkron DNS-átviteli módok fejlesztése

##### 2022/08/16

* Új ip_version szabályelem az útválasztási és DNS-szabályokban
* Új [WireGuard](/configuration/outbound/wireguard/) outbound

##### 2022/08/15

* UID, Android-felhasználó és csomag szerinti szabályok támogatása a [TUN](/configuration/inbound/tun/) útválasztásában.

##### 2022/08/13

* Az egyidejű DNS-írások hibájának javítása

##### 2022/08/12

* Teljesítményjavítások
* UoT-beállítás a [SOCKS](/configuration/outbound/socks/) outboundhoz

##### 2022/08/11

* UoT-beállítás a [Shadowsocks](/configuration/outbound/shadowsocks/) outboundhoz és UoT-támogatás az összes inboundban

##### 2022/08/10

* Teljes funkcionalitású [Naive](/configuration/inbound/naive/) inbound
* Az alapértelmezett DNS-szerver beállításának javítása [#9] (iKirby)

##### 2022/08/09

A korábbi kiadásokhoz nem készült változásnapló.

[#9]: https://github.com/SagerNet/sing-box/pull/9
