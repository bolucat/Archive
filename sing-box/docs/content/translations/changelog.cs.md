---
title: Seznam změn
---

#### 1.15.0-beta.1

* Podpora klienta a serveru IKEv2 **1**
* Lepší kompatibilita klienta MASQUE s různými servery **2**
* Opravy a vylepšení

**1**:

Nové koncové body [klient IKEv2](/configuration/endpoint/ikev2-client/) a [server IKEv2](/configuration/endpoint/ikev2-server/) přinášejí podporu VPN přes IKEv2/IPsec. Nový [DNS server IKEv2](/configuration/dns/server/ikev2/) používá nastavení DNS poskytnutá VPN serverem.

**2**:

[Klient MASQUE](/configuration/endpoint/masque-client/) nyní podporuje statické adresy tunelu a nové volby protokolu pro zajištění kompatibility s více servery.

#### 1.15.0-alpha.18

* Podpora opětovného ověření koncového bodu Tailscale **1**
* Opravy a vylepšení

**1**:

Koncový bod [Tailscale](/configuration/endpoint/tailscale/) teď můžete znovu ověřit bez odhlášení. Použijte grafického klienta, ovládací panel nebo příkaz `sing-box api tailscale reauthenticate`.

#### 1.14.9

* Sestavení pro iOS a tvOS z App Storu odmítají `tun.loopback_address`
* Opravy a vylepšení

#### 1.15.0-alpha.17

* Aktualizace tailscale na verzi v1.106.3
* Opravy a vylepšení

#### 1.14.8

* Opravy a vylepšení

#### 1.15.0-alpha.16

* Opravy a vylepšení

#### 1.14.7

* Opravy a vylepšení

#### 1.15.0-alpha.15

* Opravy a vylepšení

#### 1.14.6

* Opravy a vylepšení

#### 1.15.0-alpha.14

* Ukončení podpory go1.25 **1**
* Oprava konfliktu mezi balíčky desktopového klienta a klienta pro příkazový řádek na Linuxu **2**
* Aktualizace quic-go na verzi v0.66.0
* Aktualizace tailscale na verzi v1.106.1
* Opravy a vylepšení

**1**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.15.0 potřeba alespoň Go 1.26.11.

**2**:

Balíček [desktopového klienta](/clients/desktop/) pro Linux (`SFL`) byl přejmenován z `sing-box` na `sfl` a už neinstaluje `/usr/bin/sing-box`. Stávající uživatelé SFL musí před instalací nového balíčku jednorázově odinstalovat starý balíček `sing-box`. Data démona v `/var/lib/sing-box-daemon` zůstanou zachována.

#### 1.14.5

* Aktualizace NaiveProxy na verzi 154.0.8037.49-2
* Oprava konfliktu mezi balíčky desktopového klienta a klienta pro příkazový řádek na Linuxu **1**
* Opravy a vylepšení

**1**:

Balíček [desktopového klienta](/clients/desktop/) pro Linux (`SFL`) byl přejmenován z `sing-box` na `sfl` a už neinstaluje `/usr/bin/sing-box`. Stávající uživatelé SFL musí před instalací nového balíčku jednorázově odinstalovat starý balíček `sing-box`. Data démona v `/var/lib/sing-box-daemon` zůstanou zachována.

#### 1.15.0-alpha.13

* Opravy a vylepšení

#### 1.14.4

* Opravy a vylepšení

#### 1.15.0-alpha.12

* Opravy a vylepšení

#### 1.15.0-alpha.11

* Opravy a vylepšení

#### 1.14.3

* Opravy a vylepšení

#### 1.15.0-alpha.10

* Opravy a vylepšení

#### 1.15.0-alpha.9

* Aktualizace NaiveProxy na verzi 154.0.8037.49-2
* Opravy a vylepšení

#### 1.15.0-alpha.8

* Nové položky pravidel `dns_server_address` a `dns_search_domain` **1**
* Opravy a vylepšení

**1**:

Pravidla mohou porovnávat adresy serverů a vyhledávací domény, které DNS servery získají ze systému, přes DHCP nebo z VPN.

Viz [Pravidlo směrování](/configuration/route/rule/#dns_server_address) a [Pravidlo DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Opravy a vylepšení

#### 1.15.0-alpha.7

* Podpora klienta a serveru MASQUE **1**
* Podpora HTTP/2, HTTP/3 a UDP v HTTP proxy **2**
* Podpora připnutí celého certifikátu v TLS **3**
* Opravy a vylepšení

**1**:

Nové koncové body [klient MASQUE](/configuration/endpoint/masque-client/) a [server MASQUE](/configuration/endpoint/masque-server/) zprostředkovávají přenos IP paketů přes HTTP (CONNECT-IP). Podporují HTTP/1.1, HTTP/2 a HTTP/3, přidělování adres a oznamování tras. Mohou používat interní síťový zásobník nebo systémové rozhraní TUN.

**2**:

Přepracovaná implementace HTTP proxy přidává do příchozích a odchozích spojení HTTP podporu HTTP/2, HTTP/3 a přenosu UDP přes CONNECT-UDP.

Odchozí spojení HTTP nyní ve výchozím nastavení používají HTTP/2 s automatickým přechodem na HTTP/1.1 v případě potřeby. Konfigurace s volbou `path` nebo hlavičkou `Host` nadále používají HTTP/1.1. HTTP/3 můžete zapnout volbou `version`.

Pojmem „MASQUE VPN“ se obvykle míní CONNECT-IP. Kombinace CONNECT a CONNECT-UDP je rozšířením HTTP proxy. IETF souhrnně označuje CONNECT-UDP a CONNECT-IP jako [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Tradiční metoda CONNECT pro zprostředkování spojení TCP sama o sobě mezi protokoly MASQUE nepatří.

Viz [Příchozí spojení HTTP](/configuration/inbound/http/) a [Odchozí spojení HTTP](/configuration/outbound/http/).

**3**:

Nové volby TLS `certificate_sha256` a `client_certificate_sha256` umožňují připnout otisk SHA-256 celého certifikátu a doplňují stávající volby pro připnutí veřejného klíče.

Viz [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Opravy a vylepšení

#### 1.15.0-alpha.5

* Podpora protokolu Tailcat **1**
* Opravy a vylepšení

**1**:

[Tailcat](https://github.com/tailscale/tailcat) je datová rovina Tailscale bez řídicí roviny. Tvoří ji přímé tunely WireGuard mezi dvěma body, které se navazují přes DERP a podporují průchod přes NAT.

Viz [Příchozí spojení Tailcat](/configuration/inbound/tailcat/) a [Odchozí spojení Tailcat](/configuration/outbound/tailcat/).

Služba DERP může ověřovat klienty Tailcat pomocí nových voleb `verify_client_inbound` a `verify_client_key`. Viz [Služba DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Opravy a vylepšení

#### 1.14.1

* Opravy a vylepšení

#### 1.15.0-alpha.3

* Výrazné zvýšení výkonu TUN díky novému zásobníku TCP/IP **1**
* Opravy a vylepšení

**1**:

Od verze 1.15.0 používá sing-tun vlastní zásobník TCP/IP, který oproti všem předchozím implementacím výrazně zlepšuje špičkový výkon, energetickou účinnost i využití paměti. Chcete-li jej použít, odstraňte volbu `stack`.

Volba `stack` je zastaralá a v sing-box 1.17.0 bude odstraněna. Viz [Migrace](/migration/#migrace-zásobníku-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Plně funkční `auto_redirect` na Androidu **1**
* Nová volba `on_demand` pro koncové body **2**
* Vyrovnávací paměť pro zápis do souboru mezipaměti **3**
* Opravy a vylepšení

**1**:

Android nyní plně podporuje `auto_redirect` prostřednictvím služby grafického klienta s oprávněními uživatele root nebo příkazového řádku s těmito oprávněními.

Viz [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

V případě potřeby lze koncový bod odpojit.

Viz [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Klient OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) a [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Viz [Soubor mezipaměti](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Důležité změny od verze 1.13

* Klienti pro iOS a tvOS jsou opět k dispozici v obchodě [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Podpora klienta a serveru OpenVPN **2**
* Podpora klienta OpenConnect **3**
* Podpora protokolu Snell **4**
* Podpora předávání paketů na vrstvě L3 a odchozího spojení bridge **5**
* Podpora síťových jmenných prostorů **6**
* Nová služba API sing-box, ovládací panel a dálkové ovládání **7**
* Nový příkaz `api` **8**
* Nové služby USB/IP **9**
* Nová služba Hysteria Realm a podpora průchodu přes NAT pro Hysteria2 **10**
* Napodobení otisku QUIC prohlížeče Chrome, profil BBR, náhodné intervaly změn portu a maskování gecko pro Hysteria2 **11**
* Nová akce pravidla DNS `evaluate`, pole pro porovnávání odpovědí a paralelní vyhodnocování odpovědí DNS **12**
* `ip_version` a `query_type` se nyní uplatňují i při interním překladu jmen přes DNS **13**
* Oprava nedefinovaného chování při vyhodnocování sad pravidel **14**
* Optimistická mezipaměť DNS **15**
* Nové volby časového limitu dotazů DNS **16**
* Nový DNS server mDNS a položka pravidel DNS `preferred_by` **17**
* Nové položky pravidel `source_mac_address` a `source_hostname` **18**
* Možnost přizpůsobit režim DNS pro TUN a výchozí zachytávání dotazů na DNS servery rozhraní **19**
* Nové volby pro NAT u UDP **20**
* Podpora `sniff` při předběžném vyhodnocování pravidel **21**
* Sjednocení klienta HTTP **22**
* Sjednocení parametrů HTTP/2 a QUIC **23**
* Přepracování podpory ACME v rámci systému poskytovatelů certifikátů **24**
* Noví poskytovatelé certifikátů Cloudflare Origin CA a Tailscale **25**
* Podpora podvržení zprávy TLS ClientHello **26**
* Nové implementace TLS pro Windows a platformy Apple a implementace HTTP od Applu **27**
* Podpora serveru Tailscale SSH a funkce Taildrop **28**
* Podpora JSON Schema **29**
* Podpora více značek a volby `initial_path` u sad pravidel **30**
* Nová položka `package_name_regex` pro pravidla směrování, pravidla DNS a pravidla bez akce
* Nové položky pravidel DNS `query_client_subnet` a `query_dnssec` a volba `remove_client_subnet` pro akce pravidel DNS
* Nové volby šifer, ověřovacích kódů zpráv (MAC) a algoritmů výměny klíčů pro odchozí spojení SSH
* Nové příchozí spojení cloudflared
* Nové volby TUN `include_mac_address` a `exclude_mac_address`
* Nová volba TLS `handshake_timeout`
* Nové volby `listen_port` a `accept_search_domain` pro Tailscale
* Zachování komentářů při formátování
* Odstranění [zastaralých funkcí](/deprecated/) podle dohody
* Představujeme [sing-box pro počítače](/clients/desktop/) s Windows a Linuxem **31**
* Nové vydání pro iOS s jailbreakem **32**
* Grafičtí klienti pro platformy Apple, Android a počítače nově nabízejí doplňování v editoru JSON, přehled spotřeby energie, šifrování exportovaných hlášení a vylepšený aktualizační nástroj
* Nové distribuční kanály beta, testing a oldstable pro linuxové balíčky a Docker **33**
* Ukončení podpory go1.24 **34**
* Aktualizace quic-go na verzi v0.61.0
* Aktualizace gVisor na verzi 20260727.0
* Aktualizace Tailscale na verzi v1.102.1
* Aktualizace uTLS na verzi v1.8.7
* Aktualizace NaiveProxy na verzi v150.0.7871.63-2

**1**:

Klienti pro platformy Apple přešli na nový vývojářský účet Apple. Klienti pro iOS a tvOS jsou opět k dispozici v App Storu pod názvem sing-box MT. Uživatelé předchozí verze z App Storu (sing-box VT) si musí nainstalovat novou aplikaci.

Kvůli omezením oprávnění už SFM není k dispozici v App Storu pro macOS. Použijte [samostatnou verzi](/clients/apple/#stažení-samostatná-verze-pro-macos-download-macos-standalone-version). Profily a nastavení z předchozí aplikace se nepřenášejí. Viz [Migrace](/migration/#migrace-dat-samostatného-klienta-pro-macos-migrate-the-macos-standalone-client-data).

**2**:

Nové koncové body [klient OpenVPN](/configuration/endpoint/openvpn-client/) a [server OpenVPN](/configuration/endpoint/openvpn-server/) jsou kompatibilní se standardními klienty a servery OpenVPN. Podporují režim se statickým klíčem, starší šifry a hašovací funkce, kontroly certifikátů kompatibilní s OpenVPN i volby pro adresování tunelů, výpočet MSS, okna ochrany proti opakování paketů, časovače a opětovné vyjednávání TLS. Nový [DNS server OpenVPN](/configuration/dns/server/openvpn/) používá volby DNS zaslané servery OpenVPN. Klienta můžete interaktivně ověřit prostřednictvím grafických klientů sing-box a [ovládacího panelu](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Nový koncový bod [klient OpenConnect](/configuration/endpoint/openconnect/) podporuje VPN servery Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure a Juniper Network Connect. Nabízí jednotné přihlášení (SSO) pro AnyConnect, využití stávajících ověřených relací, ověřování pomocí tokenů Bearer OIDC, kompresi AnyConnect a kontrolu hostitele Fortinet prostřednictvím [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Nový [DNS server OpenConnect](/configuration/dns/server/openconnect/) používá překladače zaslané serverem pro jednotlivé domény (split DNS). Interaktivní ověření je dostupné v grafických klientech sing-box a na [ovládacím panelu](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Podle autorů aplikace Surge lze protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) udržet v utajení díky uzavřenému zdrojovému kódu a omezenému rozšíření. V roce 2026 už to však není možné. Snell má oproti ostatním protokolům s provozem připomínajícím náhodná data stále několik výhod, například podporu multiplexování s plnou sémantikou TCP a rozmanité charakteristiky provozu. Abychom znovu nevynalézali kolo, [implementovali jsme ho v Go](https://github.com/SagerNet/sing-snell). Naše implementace nabízí všechny funkce kromě QUIC proxy z verze 5, chováním se co nejvíce blíží té oficiální a dosahuje přinejmenším stejného výkonu.

Viz [Příchozí spojení Snell](/configuration/inbound/snell/) a [Odchozí spojení Snell](/configuration/outbound/snell/).

**5**:

Od verze sing-box 1.13.0 lze přes proxy přenášet požadavky ICMP. Nově lze provoz TCP a UDP z příchozích spojení na vrstvě L3 (TUN, WireGuard a Tailscale) předávat přímo koncovým bodům WireGuard a Tailscale na vrstvě L3 bez převodu z L3 na L4.

Nové odchozí spojení [`bridge`](/configuration/outbound/bridge/) je obdobou `direct` na vrstvě L3. Předává provoz L3 (TCP, UDP a ICMP) z rozhraní TUN nebo jiných koncových bodů L3 přímo do síťového rozhraní. Vyžaduje zvýšená oprávnění a funguje na Linuxu, macOS, Windows (přes WinDivert), Androidu s přístupem root a iOS s jailbreakem. Funguje i s položkou pravidel směrování [`preferred_by`](/configuration/route/rule/#preferred_by).

Viz [Předběžné vyhodnocování pravidel](/configuration/shared/pre-match/).

**6**:

Nová volba [`network_namespaces`](/configuration/network-namespace/) definuje linuxové síťové jmenné prostory pro příchozí a odchozí spojení. Na tyto prostory se lze odkazovat pomocí značky v novém poli [`netns`](/configuration/inbound/tun/#netns) pro TUN a ve stávajících polích `netns` v nastavení [naslouchání](/configuration/shared/listen/#netns) a [navazování spojení](/configuration/shared/dial/#netns).

Typ [`unshare`](/configuration/network-namespace/unshare/) vytvoří jmenný prostor při spuštění bez oprávnění uživatele root. I bez těchto oprávnění v něm tedy sing-box může poskytovat rozhraní TUN včetně `auto_route` a `auto_redirect`. Do jmenného prostoru vstoupíte příkazem `nsenter`.

**7**:

Nová [služba API sing-box](/configuration/service/api/) je server gRPC pro sledování a ovládání spuštěné instance sing-box. Zpřístupňuje stejné rozhraní, které místně používají grafičtí klienti. Nabízí přehled stavu služby, protokoly, skupiny odchozích spojení (výběr a testy URL), režim Clash, sledování spojení a nástroje pro testování kvality sítě, testy STUN a operace Tailscale. Volba [`dashboard`](/configuration/service/api/#dashboard) umožňuje službě také stahovat a aktualizovat [sing-box-dashboard](/configuration/service/api/#dashboard) a poskytovat jej přímo na portu, na kterém naslouchá.

Grafičtí klienti mohou ovládat vzdálené instance sing-box se spuštěnou službou API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) je nový webový klient této služby, který nabízí téměř stejné prostředí jako grafičtí klienti. Veřejná instance je k dispozici na adrese <http://sing-box-dashboard.sagernet.org> (zkráceně dash.sing-box.app).

**8**:

Nový příkaz `sing-box api` slouží jako klient [služby API](/configuration/service/api/) pro příkazový řádek. Nabízí stejné operace jako grafičtí klienti a ovládací panel.

**9**:

Nové služby [server USB/IP](/configuration/service/usbip-server/) a [klient USB/IP](/configuration/service/usbip-client/) exportují a importují USB zařízení přes protokol [USB/IP](https://usbip.sourceforge.net/). Využívají [sing-usbip](https://github.com/SagerNet/sing-usbip), který přidává podporu připojování zařízení za běhu a zachovává kompatibilitu se standardním USB/IP. Místní zařízení vybraná v konfiguraci (`provider: default`) se exportují z příkazového řádku na Linuxu, Windows a macOS. Export vyžaduje zvýšená oprávnění, v macOS navíc sestavení s CGO a vypnutou ochranu integrity systému (System Integrity Protection). Při nastavení `provider: dynamic` poskytují zařízení za běhu grafičtí klienti nebo [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) prostřednictvím služby API.

**10**:

Nová [služba Hysteria Realm](/configuration/service/hysteria-realm/) zprostředkovává navázání spojení Hysteria2 přes NAT. Servery Hysteria2 za NAT se ve službě Realm registrují pomocí nového pole [`realm`](/configuration/inbound/hysteria2/#realm) pro příchozí spojení. Klienti se k nim přes Realm připojují pomocí nového pole [`realm`](/configuration/outbound/hysteria2/#realm) pro odchozí spojení. Volba [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) omezuje spojení se službou Realm na jednu verzi protokolu IP a [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) udržuje mapování UDP portu na místní bráně přes UPnP nebo NAT-PMP.

**11**:

Klient Hysteria2 nyní ve výchozím nastavení napodobuje způsob, jakým Chrome navazuje spojení QUIC. Provoz je tak obtížnější rozpoznat podle otisku úvodní výměny zpráv. Protože Chrome neohlašuje podporu Ed25519, se servery používajícími certifikáty Ed25519 se spojení nepodaří navázat. Viz [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Přibyly také volby [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) a [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). Vedle stávajícího typu maskování provozu QUIC `salamander` je nyní k dispozici i `gecko` s nastavitelnými parametry [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) a [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Pole pro porovnávání odpovědí ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) a [`response_extra`](/configuration/dns/rule/#response_extra)) se vyhodnocují podle získané odpovědi DNS. Jejich použití řídí nové pole [`match_response`](/configuration/dns/rule/#match_response) a hodnoty jim poskytuje předchozí akce pravidla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Vyhodnocenou odpověď lze také přímo vrátit akcí [`respond`](/configuration/dns/rule_action/#respond).

Akce `evaluate` může každé odpovědi přiřadit značku `tag`. Lze tak uchovat několik vyhodnocených odpovědí současně a vybírat mezi nimi pomocí pravidel `match_response` se značkou. Nové pole [`race`](/configuration/dns/rule_action/#race) umožňuje souběžné vyhodnocování pravidel závislých na odpovědi. Použije se první vyhovující pravidlo a zbývající dotazy se zruší. Volba `speculative` umožňuje spustit dotazy `evaluate` a `route` už během čekání na výsledek souběžného vyhodnocování.

Tím se stávají zastaralými původní pole pravidel DNS pro filtrování adres (`ip_cidr` a `ip_is_private` bez `match_response`), původní volba `strategy` akcí pravidel DNS a původní položka pravidel DNS `rule_set_ip_cidr_accept_empty`. Všechny tři budou odstraněny v sing-box 1.16.0. Viz [Migrace](/migration/#migrace-polí-filtru-adres-na-shodu-s-odpovědí-migrate-address-filter-fields-to-response-matching).

**13**:

Pole `ip_version` a `query_type` v pravidlech DNS i pole `query_type` v odkazovaných sadách pravidel se nyní uplatňují při každém vyhodnocování pravidel DNS. To zahrnuje i interní překlad doménových jmen bez určení konkrétního DNS serveru (například při akci pravidla směrování `resolve` bez nastaveného pole `server`). V jedné konfiguraci DNS už tato pole nelze kombinovat s žádným z původních polí DNS označených v bodě **12** za zastaralá. Při spuštění sing-box takovou konfiguraci odmítne. Viz [Migrace](/migration/#změny-chování-ip_version-a-query_type-v-pravidlech-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Vyhodnocování sad pravidel jsme vždy popisovali jako sloučení polí pravidel v sadě s poli pravidla, které na ni odkazuje. Tento popis je však intuitivní jen tehdy, když sada obsahuje jediné pravidlo typu `default` bez `invert`. Vyhodnocování se sloučením se nyní omezuje právě na tento případ. Všechny ostatní odkazované sady se vyhodnocují jako `other field` a vyhoví, pokud samostatně vyhoví kterékoli jejich pravidlo. Původní chování bylo v opravených případech prakticky nedefinované, neintuitivní a těžko pochopitelné. Proto tuto změnu nepovažujeme za narušení zpětné kompatibility, s výjimkou konfigurací, které fungovaly, aniž jejich autor chápal proč.

**15**:

Optimistická mezipaměť DNS vrátí okamžitě i odpověď s prošlou platností a na pozadí ji obnoví. Zkrátí tak nejdelší doby odezvy u opakovaných dotazů. Zapnete ji volbou [`optimistic`](/configuration/dns/#optimistic) v nastavení DNS. Nová volba [`store_dns`](/configuration/experimental/cache-file/#store_dns) v nastavení souboru mezipaměti umožňuje zachovat její obsah i po restartu. U akcí pravidel DNS a akce pravidla směrování `resolve` je pro jednotlivé dotazy k dispozici také pole [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

Volba DNS `independent_cache` a volba souboru mezipaměti `store_rdrc` (nahrazená volbou `store_dns`) jsou tímto zastaralé. Obě budou odstraněny v sing-box 1.16.0. Viz [Migrace](/migration/#migrace-nezávislé-mezipaměti-dns-migrate-independent-dns-cache).

**16**:

Přibyla volba [`dns.timeout`](/configuration/dns/#timeout), kterou můžete pro jednotlivé dotazy přepsat pomocí [akce pravidla DNS](/configuration/dns/rule_action/#timeout) a [akce pravidla směrování `resolve`](/configuration/route/rule_action/#timeout). V [`domain_resolver`](/configuration/shared/dial/#domain_resolver) také přibylo pole `timeout`.

**17**:

Nový [DNS server mDNS](/configuration/dns/server/mdns/) odesílá dotazy v místní síti pomocí vícesměrového vysílání. Výchozí [místní DNS server](/configuration/dns/server/local/) překládá také jména v `*.local.` a obsluhuje reverzní zóny pro místní adresy linky IPv4 a IPv6. Nová volba [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) umožňuje odpovídat na dotazy na jednosložkové názvy hostitelů pomocí [překladače sousedních zařízení](/configuration/shared/neighbor/).

Nová položka pravidel DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) porovnává domény, jejichž názvy uvedené DNS servery považují za preferované. Podporované typy serverů jsou `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` a `resolved`.

**18**:

Nové položky pravidel umožňují rozpoznávat zařízení v místní síti podle MAC adresy a názvu hostitele pomocí [vyhledávání sousedních zařízení](/configuration/shared/neighbor/). Tato funkce je dostupná na Linuxu a macOS a v grafických klientech pro Android a macOS.

Viz [Pravidlo směrování](/configuration/route/rule/#source_mac_address) a [Pravidlo DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Příchozí spojení TUN má nová pole [`dns_mode`](/configuration/inbound/tun/#dns_mode) a [`dns_address`](/configuration/inbound/tun/#dns_address). Výchozí režim `hijack` nyní nastavuje DNS rozhraní prostředky dané platformy (`systemd-resolved` na Linuxu, DNS pro jednotlivá rozhraní na Windows a platformách Apple). Zároveň nastavuje zachytávání dotazů DNS na úrovni systému pomocí pravidla `iproute2` na Linuxu, DNAT v nftables při zapnuté volbě `auto_redirect` nebo filtrů WFP na Windows při zapnuté volbě `strict_route`.

**20**:

Nová pole [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) a [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) v nastavení [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) určují způsob mapování a filtrování NAT a maximální počet relací UDP NAT pro příchozí spojení TUN a TProxy a pro koncový bod WireGuard.

**21**:

Akce `sniff` nyní funguje i při předběžném vyhodnocování pravidel pro spojení UDP.

Viz [Předběžné vyhodnocování pravidel](/configuration/shared/pre-match/#sniff).

**22**:

Nová volba nejvyšší úrovně [`http_clients`](/configuration/shared/http-client/) definuje opakovaně použitelné klienty HTTP (implementaci, verzi, nastavení navazování spojení, TLS a parametry HTTP/2 a QUIC). Komponenty odesílající požadavky HTTP, tedy vzdálené sady pravidel, poskytovatelé certifikátů ACME a Cloudflare Origin CA a volba `verify_client_url` služby DERP, nyní přijímají přímo objekt klienta HTTP nebo značku položky v `http_clients`. Nahrazují tak pole pro navazování spojení a TLS dříve uváděná v každé komponentě zvlášť.

Volba [`route.default_http_client`](/configuration/route/#default_http_client) vybírá výchozího klienta pro vzdálené sady pravidel. Původní náhradní postup (použití výchozího odchozího spojení, pokud je `http_clients` zcela prázdné) je zastaralý a v sing-box 1.16.0 bude spolu s původní volbou `download_detour` pro vzdálené sady pravidel odstraněn.

**23**:

Parametry [HTTP/2](/configuration/shared/http2/) a [QUIC](/configuration/shared/quic/) nyní sdílejí odchozí spojení založená na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) a klienti HTTP používající HTTP/2 nebo HTTP/3.

Pole `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` a `disable_mtu_discovery` pro ladění Hysteria v1 jsou tímto zastaralá a v sing-box 1.16.0 budou odstraněna.

**24**:

Volby ACME uvedené přímo v nastavení TLS jsou zastaralé. Nahrazuje je systém [poskytovatelů certifikátů](/configuration/shared/certificate-provider/), na který odkazuje nové pole TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Poskytovatel [ACME](/configuration/shared/certificate-provider/acme/) nově nabízí volby `account_key`, `key_type`, `profile` (včetně certifikátů pro IP adresy) a `http_client`. Poskytovatelé [ověření DNS-01](/configuration/shared/dns01_challenge/) nově nabízejí volby `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` a `override_domain`. Viz [Migrace](/migration/#migrace-vloženého-acme-na-poskytovatele-certifikátů-migrate-inline-acme-to-certificate-provider).

**25**:

Viz [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) a [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Pro odchozí spojení TLS přibyla pole [`spoof`](/configuration/shared/tls/#spoof) a [`spoof_method`](/configuration/shared/tls/#spoof_method) a pro akce pravidel směrování pole [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) a [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Po zapnutí se před samotným navázáním spojení odešle podvržená zpráva ClientHello s povoleným SNI, která má oklamat síťová zařízení filtrující podle SNI. Na Linuxu a macOS jsou potřeba oprávnění `CAP_NET_RAW` a `CAP_NET_ADMIN` nebo přístup root, na Windows oprávnění správce (ARM64 není podporováno).

**27**:

S novou hodnotou `windows` volby [`engine`](/configuration/shared/tls/#engine) pro odchozí spojení TLS probíhá navazování spojení TLS ve Windows od sestavení 17763 prostřednictvím Schannel přes SSPI.

Nová hodnota `apple` volby `engine` pro odchozí spojení TLS zajišťuje navazování spojení TLS přes `Network.framework`. Při nastavení volby [`engine` klienta HTTP](/configuration/shared/http-client/#engine) na novou hodnotu `apple` se požadavky HTTP odesílají přes `NSURLSession`.

**28**:

Nové pole [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) spustí server Tailscale SSH na portu 22 v síti tailnet. Přístup řídí seznam přístupových práv SSH v konzole pro správu Tailscale.

Koncové body [Tailscale](/configuration/endpoint/tailscale/) nyní podporují také [Taildrop](https://tailscale.com/kb/1106/taildrop). Přijaté soubory se ukládají do adresáře určeného volbou [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Soubory můžete odesílat a spravovat prostřednictvím grafických klientů, ovládacího panelu nebo příkazu `sing-box api`.

**29**:

Pro konfiguraci sing-box je nyní k dispozici [JSON Schema](/configuration/schema/), které v kompatibilních editorech umožňuje automatické doplňování a kontrolu platnosti. Schéma zveřejněné s dokumentací můžete vybrat pomocí nového pole nejvyšší úrovně `$schema`. Nový příkaz `sing-box schema` vygeneruje schéma odpovídající aktuálnímu spustitelnému souboru a jeho značkám sestavení.

**30**:

Pole [`tag`](/configuration/rule-set/#tag) sady pravidel nyní přijímá seznam značek. Umožňuje tak najednou definovat několik sad pravidel se stejnými ostatními volbami. Zástupný výraz `{tag}` v poli `path` nebo `url` se nahradí příslušnou značkou. Nová volba [`initial_path`](/configuration/rule-set/#initial_path) určuje počáteční obsah vzdálených sad pravidel.

**31**:

Nový klient [sing-box pro počítače](/clients/desktop/) nabízí stejné prostředí jako ostatní standardní grafičtí klienti sing-box. Je k dispozici pro Windows 10 a novější (x64 / x86 / arm64) a Linux (x64 / arm64 / armv7l). Stáhnete si jej ze stránky [vydání na GitHubu](https://github.com/SagerNet/sing-box/releases).

**32**:

Nové sestavení klienta [sing-box pro platformy Apple](/clients/apple/) pro iOS s jailbreakem je k dispozici jako balíček `.deb` pro iOS 15.0 a novější s jailbreakem typu rootless. Stáhnete si ho ze stránky [vydání na GitHubu](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Oproti sestavením z App Storu a TestFlightu umožňuje na zařízení spustit [server Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) a podporuje [porovnávání procesů](/configuration/route/rule/#process_name) v pravidlech směrování a DNS.

**33**:

Linuxové balíčky a obrazy pro Docker nyní vycházejí ve čtyřech distribučních kanálech. Jsou to `sing-box` / `latest` (stabilní vydání), `sing-box-beta` / `latest-beta` (předběžné vydání stabilní verze), `sing-box-testing` / `latest-testing` (větev testing) a `sing-box-oldstable` / `latest-oldstable` (předchozí stabilní větev).

**34**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.14.0 potřeba alespoň Go 1.25.

#### 1.14.0-rc.5

* Opravy a vylepšení

#### 1.13.21

* Opravy a vylepšení

#### 1.14.0-rc.4

* Opravy a vylepšení

#### 1.13.20

* Opravy a vylepšení

#### 1.14.0-rc.2

* Převod klientů pro platformy Apple na nový vývojářský účet Apple **1**
* Opravy a vylepšení

**1**:

Do samostatného klienta pro macOS se profily a nastavení nepřenášejí. Viz [Migrace](/migration/#migrace-dat-samostatného-klienta-pro-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Opravy a vylepšení

#### 1.13.19

* Opravy a vylepšení

#### 1.14.0-beta.16

* Opravy a vylepšení

#### 1.14.0-beta.15

* Nový příkaz `api` **1**
* Podpora funkce Taildrop **2**
* Nová volba `listen_port` pro koncový bod Tailscale
* Opravy a vylepšení

**1**:

Nový příkaz `sing-box api` slouží jako klient [služby API](/configuration/service/api/) pro příkazový řádek. Nabízí stejné operace jako grafičtí klienti a ovládací panel.

**2**:

Koncové body [Tailscale](/configuration/endpoint/tailscale/) nyní podporují [Taildrop](https://tailscale.com/kb/1106/taildrop), funkci Tailscale pro sdílení souborů. Přijaté soubory se ukládají do adresáře určeného novou volbou [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (ve výchozím nastavení `Taildrop`). Soubory můžete odesílat a spravovat prostřednictvím grafických klientů, ovládacího panelu nebo nového příkazu `sing-box api`.

#### 1.14.0-beta.14

* Opravy a vylepšení

#### 1.13.18

* Aktualizace naiveproxy na verzi v150.0.7871.63-1
* Opravy a vylepšení

#### 1.14.0-beta.10

* Opravy a vylepšení

#### 1.14.0-beta.7

* Napodobení otisku QUIC prohlížeče Chrome v Hysteria2 **1**
* Aktualizace quic-go na verzi v0.61.0
* Aktualizace tailscale na verzi v1.102.1
* Aktualizace gvisor na verzi 20260727.0
* Opravy a vylepšení

**1**:

Klient Hysteria2 nyní ve výchozím nastavení napodobuje způsob, jakým Chrome navazuje spojení QUIC. Provoz je tak obtížnější rozpoznat podle otisku úvodní výměny zpráv. Protože Chrome neohlašuje podporu Ed25519, se servery používajícími certifikáty Ed25519 se spojení nepodaří navázat. Viz [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Požadavky AnyTLS ve výchozím nastavení neobsahují metadata klienta **1**
* Aktualizace naiveproxy na verzi v150.0.7871.63-1
* Opravy a vylepšení

**1**:

Zjistili jsme, že implementace klienta AnyTLS odesílá metadata, která **server s otevřeným zdrojovým kódem nevyužívá**. Objevila se také hlášení, že je někteří dodavatelé využívají k profilování a diskriminaci uživatelů. Ve výchozím nastavení proto nyní metadata necháváme prázdná a umožňujeme vám je upravit. Viz [Metadata klienta AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Požadavky AnyTLS ve výchozím nastavení neobsahují metadata klienta **1**
* Opravy a vylepšení

**1**:

Zjistili jsme, že implementace klienta AnyTLS odesílá metadata, která **server s otevřeným zdrojovým kódem nevyužívá**. Objevila se také hlášení, že je někteří dodavatelé využívají k profilování a diskriminaci uživatelů. Ve výchozím nastavení proto nyní metadata necháváme prázdná a umožňujeme vám je upravit. Viz [Metadata klienta AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Opravy a vylepšení

#### 1.13.15

* Opravy a vylepšení

#### 1.14.0-beta.2

* Podpora [JSON Schema](/configuration/schema/) **1**
* Opravy a vylepšení

**1**:

Pro konfiguraci sing-box je nyní k dispozici JSON Schema, které v kompatibilních editorech umožňuje automatické doplňování a kontrolu platnosti. Schéma zveřejněné s dokumentací můžete vybrat pomocí nového pole nejvyšší úrovně `$schema`. Nový příkaz `sing-box schema` vygeneruje schéma odpovídající aktuálnímu spustitelnému souboru a jeho značkám sestavení.

V grafických klientech pro macOS, Android, Windows a Linux jsme také vylepšili editor JSON a přidali podporu automatického doplňování podle schématu.

#### 1.14.0-beta.1

* Oprava nedefinovaného chování při vyhodnocování sad pravidel **1**
* Podpora paralelního vyhodnocování odpovědí DNS **2**
* Opravy a vylepšení

**1**:

Vyhodnocování sad pravidel jsme vždy popisovali jako sloučení polí pravidel v sadě s poli pravidla, které na ni odkazuje. Tento popis je však intuitivní jen tehdy, když sada obsahuje jediné pravidlo typu `default` bez `invert`. Vyhodnocování se sloučením se nyní omezuje právě na tento případ. Všechny ostatní odkazované sady se vyhodnocují jako `other field` a vyhoví, pokud samostatně vyhoví kterékoli jejich pravidlo. Původní chování bylo v opravených případech prakticky nedefinované, neintuitivní a těžko pochopitelné. Proto tuto změnu nepovažujeme za narušení zpětné kompatibility, s výjimkou konfigurací, které fungovaly, aniž jejich autor chápal proč.

**2**:

Akce [`evaluate`](/configuration/dns/rule_action/#evaluate) nyní může každé odpovědi přiřadit značku `tag`. Lze tak uchovat několik vyhodnocených odpovědí současně a vybírat mezi nimi pomocí pravidel [`match_response`](/configuration/dns/rule/#match_response) se značkou. Nové pole [`race`](/configuration/dns/rule_action/#race) umožňuje souběžné vyhodnocování pravidel závislých na odpovědi. Použije se první vyhovující pravidlo a zbývající dotazy se zruší. Nová volba `speculative` umožňuje spustit dotazy `evaluate` a `route` už během čekání na výsledek souběžného vyhodnocování. Zkrátí se tím doba odezvy za cenu možných nevyužitých dotazů.

#### 1.14.0-alpha.50

* Lepší kompatibilita s dalšími implementacemi OpenVPN **1**
* Lepší kompatibilita s dalšími implementacemi OpenConnect **2**
* Podpora kontroly hostitele Fortinet **3**
* Opravy a vylepšení

**1**:

Klient a server OpenVPN jsou nyní kompatibilní s více stávajícími instalacemi. Podporují režim se statickým klíčem, další starší šifry a hašovací funkce a stejně jako OpenVPN kontrolují účel certifikátu, použití klíče, rozšířené použití klíče a profil certifikátu. Podporují také další volby OpenVPN pro adresování tunelů, výpočet MSS, okna ochrany proti opakování paketů, časovače a opětovné vyjednávání TLS. Nový [DNS server OpenVPN](/configuration/dns/server/openvpn/) dokáže používat moderní i starší volby DNS zasílané servery OpenVPN. Server sing-box dokáže zasílat obě varianty.

**2**:

Klient OpenConnect nově podporuje stávající ověřené relace, ověřování pomocí tokenů Bearer OIDC, další pole pro identifikaci platformy a mobilního klienta AnyConnect a kompresi AnyConnect. Umožňuje nastavit MTU, časování DPD a opětovného připojení, udržování spojení TCP, důvěryhodnost v TLS a připnutí certifikátu. Nový [DNS server OpenConnect](/configuration/dns/server/openconnect/) může používat zaslané překladače DNS pro jednotlivé domény (split DNS) a po zapnutí příslušné volby také zaslané obecné překladače.

**3**:

Koncový bod [klient OpenConnect](/configuration/endpoint/openconnect/) nyní může pomocí nové volby [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) odesílat výsledky kontroly hostitele Fortinet.

#### 1.14.0-alpha.48

* Podpora jednotného přihlášení (SSO) pro AnyConnect **1**
* Podpora Linuxu v [desktopovém klientovi](/clients/desktop/) **2**
* Opravy a vylepšení

**1**:

Koncový bod [klient OpenConnect](/configuration/endpoint/openconnect/) nyní podporuje jednotné přihlášení (SSO) k serverům Cisco AnyConnect prostřednictvím grafických klientů sing-box.

**2**:

Klient [sing-box pro počítače](/clients/desktop/) je nyní k dispozici pro Linux (x64 / arm64 / armv7l) na stránce [vydání na GitHubu](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Podpora klienta a serveru OpenVPN **1**
* Podpora klienta OpenConnect **2**
* Opravy a vylepšení

**1**:

Nové koncové body [klient OpenVPN](/configuration/endpoint/openvpn-client/) a [server OpenVPN](/configuration/endpoint/openvpn-server/) jsou kompatibilní se standardními klienty a servery OpenVPN. Klienta můžete interaktivně ověřit prostřednictvím grafických klientů sing-box a [ovládacího panelu](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Nový koncový bod [klient OpenConnect](/configuration/endpoint/openconnect/) podporuje VPN servery Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure a Juniper Network Connect. Interaktivní ověření je dostupné v grafických klientech sing-box a na [ovládacím panelu](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Podpora více značek u sad pravidel **1**
* Nové volby pro NAT u UDP **2**
* Opravy a vylepšení

**1**:

Pole [`tag`](/configuration/rule-set/#tag) sady pravidel nyní přijímá seznam značek. Umožňuje tak najednou definovat několik sad pravidel se stejnými ostatními volbami. Zástupný výraz `{tag}` v poli `path` nebo `url` se nahradí příslušnou značkou.

**2**:

Nová pole [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) a [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) v nastavení [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) určují způsob mapování a filtrování NAT a maximální počet relací UDP NAT pro příchozí spojení TUN a TProxy a pro koncový bod WireGuard.

#### 1.14.0-alpha.45

* Vylepšení klienta pro Windows **1**
* Opravy a vylepšení

**1**:

[Klient pro Windows](/clients/desktop/) nyní obsahuje nástroj pro aktualizace, podporuje systémové sdílení profilů sing-box a souborů JSON ve Windows a má opravený terminál Tailscale SSH. [Server Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) může v grafickém klientovi nově otevírat relace pro libovolného místního uživatele. V klientovi pro příkazový řádek je to nadále možné jen pro uživatele, pod kterým běží sing-box. Konfigurace využívající oprávnění nesouvisející se sítí jsou nyní ve výchozím nastavení odmítány. Povolit je lze v nezabezpečeném režimu.

#### 1.14.0-alpha.44

* Představujeme našeho [nového klienta pro Windows](/clients/desktop/) **1**
* Opravy a vylepšení

**1**:

Nový [klient pro Windows](/clients/desktop/) nabízí stejné prostředí jako ostatní standardní grafičtí klienti sing-box. Je k dispozici pro Windows 10 a novější (x64 / x86 / arm64). Instalační program si stáhnete ze stránky [vydání na GitHubu](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Podpora síťových jmenných prostorů **1**
* Opravy a vylepšení

**1**:

Nová volba [`network_namespaces`](/configuration/network-namespace/) definuje linuxové síťové jmenné prostory pro příchozí a odchozí spojení. Na tyto prostory se lze odkazovat pomocí značky v novém poli [`netns`](/configuration/inbound/tun/#netns) pro TUN a ve stávajících polích `netns` v nastavení [naslouchání](/configuration/shared/listen/#netns) a [navazování spojení](/configuration/shared/dial/#netns).

Typ [`unshare`](/configuration/network-namespace/unshare/) vytvoří jmenný prostor při spuštění bez oprávnění uživatele root. I bez těchto oprávnění v něm tedy sing-box může poskytovat rozhraní TUN včetně `auto_route` a `auto_redirect`. Do jmenného prostoru vstoupíte příkazem `nsenter`.

#### 1.14.0-alpha.42

* Opravy a vylepšení

#### 1.14.0-alpha.41

* Podpora režimu bridge ve Windows **1**
* Podpora `preferred_by` pro odchozí spojení bridge **2**
* Možnost omezit verzi IP pro Hysteria2 Realm **3**
* Mapování portů pro Hysteria2 Realm **4**
* Opravy a vylepšení

**1**:

Odchozí spojení [`bridge`](/configuration/outbound/bridge/) je nyní dostupné také ve Windows. Využívá WinDivert a vyžaduje oprávnění správce.

**2**:

Odchozí spojení [`bridge`](/configuration/outbound/bridge/) nyní funguje s položkou pravidel směrování [`preferred_by`](/configuration/route/rule/#preferred_by). Doporučujeme použít `preferred_by` jako podmínku v pravidle `route`. Vyhoví pouze při [předběžném vyhodnocování pravidel](/configuration/shared/pre-match/) a vyloučí místní adresy, které nelze směrovat.

**3**:

Nové pole [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) pro příchozí a odchozí spojení omezuje spojení přes Realm (STUN, vytvoření průchodu přes NAT a výslednou cestu QUIC) na jedinou verzi IP.

**4**:

Nové pole [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) pro příchozí a odchozí spojení udržuje mapování UDP portu na místní bráně přes UPnP nebo NAT-PMP. U bran s touto podporou zvyšuje spolehlivost vytváření průchodu přes NAT.

#### 1.14.0-alpha.40

* Nové odchozí spojení bridge **1**
* Opravy a vylepšení

**1**:

Nové odchozí spojení `bridge` je obdobou `direct` na vrstvě L3. Předává provoz L3 (TCP, UDP a ICMP) z rozhraní TUN nebo jiných koncových bodů L3 přímo do síťového rozhraní bez převodu z L3 na L4. Vyžaduje zvýšená oprávnění a funguje na Linuxu, macOS, Androidu s přístupem root a iOS s jailbreakem.

Viz [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Podpora předávání paketů na vrstvě L3 **1**
* Opravy a vylepšení

**1**:

Od verze sing-box 1.13.0 lze přes proxy přenášet požadavky ICMP. Nově lze provoz TCP a UDP z příchozích spojení na vrstvě L3 (TUN, WireGuard a Tailscale) předávat přímo koncovým bodům WireGuard a Tailscale na vrstvě L3 bez převodu z L3 na L4.

Viz [Předběžné vyhodnocování pravidel](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Podpora protokolu Snell **1**
* Opravy a vylepšení

**1**:

Podle autorů aplikace Surge lze protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) udržet v utajení díky uzavřenému zdrojovému kódu a omezenému rozšíření. V roce 2026 už to však není možné. Snell má oproti ostatním protokolům s provozem připomínajícím náhodná data stále několik výhod, například podporu multiplexování s plnou sémantikou TCP a rozmanité charakteristiky provozu. Abychom znovu nevynalézali kolo, [implementovali jsme ho v Go](https://github.com/SagerNet/sing-snell). Naše implementace nabízí všechny funkce kromě QUIC proxy z verze 5, chováním se co nejvíce blíží té oficiální a dosahuje přinejmenším stejného výkonu.

Viz [Příchozí spojení Snell](/configuration/inbound/snell/) a [Odchozí spojení Snell](/configuration/outbound/snell/).

#### 1.13.14

* Opravy a vylepšení

#### 1.14.0-alpha.33

* Nové vydání pro iOS s jailbreakem **1**
* Opravy a vylepšení

**1**:

Nové sestavení klienta [sing-box pro platformy Apple](/clients/apple/) pro iOS s jailbreakem je k dispozici jako balíček `.deb` pro iOS 15.0 a novější s jailbreakem typu rootless. Stáhnete si ho ze stránky [vydání na GitHubu](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Oproti sestavením z App Storu a TestFlightu umožňuje na zařízení spustit [server Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) a podporuje [porovnávání procesů](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` a další) v pravidlech směrování a DNS.

#### 1.14.0-alpha.32

* Podpora ovládacího panelu ve službě API **1**
* Nová služba USB/IP **2**
* Opravy a vylepšení

**1**:

[Služba API sing-box](/configuration/service/api/) nyní může stahovat a aktualizovat [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) a poskytovat jej přímo na portu, na kterém naslouchá. Tuto funkci nastavíte novou volbou [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Nové služby [server USB/IP](/configuration/service/usbip-server/) a [klient USB/IP](/configuration/service/usbip-client/) exportují a importují USB zařízení přes protokol [USB/IP](https://usbip.sourceforge.net/). Využívají [sing-usbip](https://github.com/SagerNet/sing-usbip), který přidává podporu připojování zařízení za běhu a zachovává kompatibilitu se standardním USB/IP. Místní zařízení vybraná v konfiguraci (`provider: default`) se exportují z příkazového řádku na Linuxu, Windows a macOS. Export vyžaduje zvýšená oprávnění, v macOS navíc sestavení s CGO a vypnutou ochranu integrity systému (System Integrity Protection). Při nastavení `provider: dynamic` poskytují zařízení za běhu grafičtí klienti pro macOS a Android nebo [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) prostřednictvím služby API.

#### 1.14.0-alpha.31

* Opravy a vylepšení

#### 1.14.0-alpha.30

* Představujeme službu API sing-box **1**
* Nové dálkové ovládání pro platformy Apple a Android **2**
* Představujeme sing-box Dashboard **3**
* Opravy a vylepšení

**1**:

Nová [služba API sing-box](/configuration/service/api/) je server gRPC pro sledování a ovládání spuštěné instance sing-box. Zpřístupňuje stejné rozhraní, které místně používají grafičtí klienti. Nabízí přehled stavu služby, protokoly, skupiny odchozích spojení (výběr a testy URL), režim Clash, sledování spojení a nástroje pro testování kvality sítě, testy STUN a operace Tailscale.

**2**:

Grafičtí klienti pro platformy Apple a Android nyní mohou ovládat vzdálené instance sing-box se spuštěnou službou API. Vzdálené servery (URL a tajný klíč) spravujete v nastavení. Na stránkách ovládacího panelu, protokolů, spojení, skupin a nástrojů pak můžete přepínat mezi místní službou a vzdálenými instancemi.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) je nový webový klient této služby, který nabízí téměř stejné prostředí jako grafičtí klienti. Veřejná instance je k dispozici na adrese <http://sing-box-dashboard.sagernet.org> (zkráceně dash.sing-box.app).

#### 1.14.0-alpha.29

* Opravy a vylepšení

#### 1.13.13

* Opravy a vylepšení

#### 1.14.0-alpha.27

* Nový server Tailscale SSH **1**
* Opravy a vylepšení

**1**:

Koncové body [Tailscale](/configuration/endpoint/tailscale/#ssh_server) mají nové pole [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), které spustí server Tailscale SSH na portu 22 v síti tailnet. Přístup řídí seznam přístupových práv SSH v konzole pro správu Tailscale, který přiřazuje každé spojení místnímu uživateli. Chování se liší podle platformy, iOS a tvOS zatím nejsou podporovány. Hodnotou může být `true` (odpovídá `{ "enabled": true }`) nebo objekt, ve kterém lze navíc nastavit [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) a [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Maskování gecko pro Hysteria2 **1**
* Opravy a vylepšení

**1**:

Pro [příchozí](/configuration/inbound/hysteria2/#obfstype) a [odchozí](/configuration/outbound/hysteria2/#obfstype) spojení Hysteria2 je vedle stávajícího typu `salamander` nově dostupný typ maskování provozu QUIC `gecko`. Gecko podporuje nastavitelná pole [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (výchozí hodnota 512) a [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (výchozí hodnota 1200).

#### 1.14.0-alpha.25

* Zrušení označení polí pro navazování spojení koncového bodu Tailscale za zastaralá a odstranění `control_http_client` **1**
* Opravy a vylepšení

**1**:

Pole `control_http_client` zavedené pro koncové body [Tailscale](/configuration/endpoint/tailscale/) ve verzi `1.14.0-alpha.13` bylo odstraněno. [Pole pro navazování spojení](/configuration/endpoint/tailscale/#pole-vytáčení-dial-fields) už nejsou označena jako zastaralá.

#### 1.13.12

* Aktualizace naiveproxy na verzi v148.0.7778.96-1
* Opravy a vylepšení

#### 1.14.0-alpha.22

* Nová služba Hysteria Realm a podpora průchodu přes NAT pro Hysteria2 **1**
* Opravy a vylepšení

**1**:

Nová [služba Hysteria Realm](/configuration/service/hysteria-realm/) zprostředkovává navázání spojení Hysteria2 přes NAT. Servery Hysteria2 za NAT se ve službě Realm registrují pomocí nového pole [`realm`](/configuration/inbound/hysteria2/#realm) pro příchozí spojení. Klienti se k nim přes Realm připojují pomocí nového pole [`realm`](/configuration/outbound/hysteria2/#realm) pro odchozí spojení.

#### 1.14.0-alpha.21

* Možnost přizpůsobit režim DNS pro TUN a výchozí zachytávání dotazů na DNS servery rozhraní **1**
* Nový DNS server mDNS **2**
* Nová položka pravidel DNS `preferred_by` **3**
* Překlad názvů hostitelů podle sousedních zařízení na místním DNS serveru **4**
* Aktualizace NaiveProxy na verzi 148.0.7778.96-1
* Další metody podvržení zpráv TLS a podpora v akcích pravidel směrování **5**
* Opravy a vylepšení

**1**:

Příchozí spojení TUN má nová pole [`dns_mode`](/configuration/inbound/tun/#dns_mode) a [`dns_address`](/configuration/inbound/tun/#dns_address). Výchozí režim `hijack` nyní nastavuje DNS rozhraní prostředky dané platformy (`systemd-resolved` na Linuxu, DNS pro jednotlivá rozhraní na Windows a platformách Apple). Zároveň nastavuje zachytávání dotazů DNS na úrovni systému pomocí pravidla `iproute2` na Linuxu, DNAT v nftables při zapnuté volbě `auto_redirect` nebo filtrů WFP na Windows při zapnuté volbě `strict_route`.

**2**:

Nový [DNS server mDNS](/configuration/dns/server/mdns/) odesílá dotazy v místní síti pomocí vícesměrového vysílání. Výchozí [místní DNS server](/configuration/dns/server/local/) překládá také jména v `*.local.` a obsluhuje reverzní zóny pro místní adresy linky IPv4 a IPv6.

**3**:

Nová položka pravidel DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) porovnává domény, jejichž názvy uvedené DNS servery považují za preferované. Podporované typy serverů jsou `hosts`, `local`, `mdns`, `tailscale` a `resolved`. Příklady na stránkách [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) a [Resolved](/configuration/dns/server/resolved/) nyní používají tuto položku pravidel místo původní kombinace `evaluate` + `ip_accept_any` + `respond`.

**4**:

Místní DNS server má novou volbu [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Uvedete-li v ní přípony (každá začíná znakem `.`), bude na dotazy A/AAAA na jednosložkové názvy hostitelů s těmito příponami odpovídat [překladač sousedních zařízení](/configuration/shared/neighbor/) místo nadřazeného serveru (například `[".", ".lan"]`).

**5**:

Přibyly [metody podvržení](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` a `wrong-timestamp`. Pomocí nových polí [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) a [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) v akcích pravidel směrování lze podvržení zpráv TLS nastavit pro jednotlivá pravidla bez konfigurace TLS odchozího spojení.

#### 1.14.0-alpha.20

* Opravy a vylepšení

#### 1.14.0-alpha.19

* Zachování komentářů při formátování
* Nové volby šifer, ověřovacích kódů zpráv (MAC) a algoritmů výměny klíčů pro odchozí spojení SSH **1**
* Nové volby časového limitu dotazů DNS **2**
* Opravy a vylepšení

**1**:

Viz [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Přibyla volba [`dns.timeout`](/configuration/dns/#timeout), kterou můžete pro jednotlivé dotazy přepsat pomocí [akce pravidla DNS](/configuration/dns/rule_action/#timeout) a [akce pravidla směrování `resolve`](/configuration/route/rule_action/#timeout). V [`domain_resolver`](/configuration/shared/dial/#domain_resolver) také přibylo pole `timeout`.

#### 1.14.0-alpha.18

* Nová implementace TLS pro Windows **1**
* Opravy a vylepšení

**1**:

S novou hodnotou `windows` volby [`engine`](/configuration/shared/tls/#engine) pro odchozí spojení TLS probíhá navazování spojení TLS prostřednictvím Schannel přes SSPI. Tato funkce je dostupná pouze ve Windows od sestavení 17763 (Windows 10 verze 1809, Windows Server 2019 nebo novější). TLS 1.3 lze vyjednat pouze ve Windows 11, Windows Server 2022 a novějších verzích.

#### 1.13.11

* Oprava chyby vyhledávání procesů zavedené ve verzi 1.13.9
* Opravy a vylepšení

#### 1.14.0-alpha.16

* Podpora profilů ACME pro certifikáty IP adres **1**
* Opravy a vylepšení

**1**:

Viz [Poskytovatel certifikátů ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Oprava chyby vyhledávání procesů zavedené ve verzi 1.13.9

#### 1.14.0-alpha.15

* Podpora vyhledávacích domén v Tailscale DNS **1**
* Opravy a vylepšení

**1**:

Viz [DNS server Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Opravy a vylepšení

#### 1.14.0-alpha.13

* Sjednocení klienta HTTP **1**
* Nové implementace HTTP a TLS od Applu **2**
* Sjednocení parametrů HTTP/2 a QUIC **3**
* Podpora podvržení zprávy TLS ClientHello **4**
* Opravy a vylepšení

**1**:

Nová volba nejvyšší úrovně [`http_clients`](/configuration/shared/http-client/) definuje opakovaně použitelné klienty HTTP (implementaci, verzi, nastavení navazování spojení, TLS a parametry HTTP/2 a QUIC). Komponenty odesílající požadavky HTTP, tedy vzdálené sady pravidel, poskytovatelé certifikátů ACME a Cloudflare Origin CA, volba `verify_client_url` služby DERP a volba `control_http_client` pro Tailscale, nyní přijímají přímo objekt klienta HTTP nebo značku položky v `http_clients`. Nahrazují tak pole pro navazování spojení a TLS dříve uváděná v každé komponentě zvlášť.

Volba [`route.default_http_client`](/configuration/route/#default_http_client) vybírá výchozího klienta HTTP pro vzdálené sady pravidel. Je-li prázdná, použije se první položka z `http_clients`. Původní náhradní postup (použití výchozího odchozího spojení, pokud je `http_clients` zcela prázdné) je zastaralý a v sing-box 1.16.0 bude odstraněn spolu s původní volbou `download_detour` pro vzdálené sady pravidel a původními poli pro navazování spojení u koncových bodů Tailscale.

**2**:

Na platformách Apple je nová implementace `apple` dostupná na dvou nezávislých místech.

* Volba [`engine` klienta HTTP](/configuration/shared/http-client/#engine) směruje požadavky HTTP přes `NSURLSession`.
* Volba [`engine`](/configuration/shared/tls/#engine) pro odchozí spojení TLS zajišťuje navazování přímých klientských spojení TLS přes TCP pomocí `Network.framework`.

U obou implementací platí omezení daná platformou, která jsou popsána u příslušných polí.

**3**:

Parametry [HTTP/2](/configuration/shared/http2/) a [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) nyní sdílejí odchozí spojení založená na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) a klienti HTTP používající HTTP/2 nebo HTTP/3.

Pole `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` a `disable_mtu_discovery` pro ladění Hysteria v1 jsou tímto zastaralá a v sing-box 1.16.0 budou odstraněna.

**4**:

Pro odchozí spojení TLS přibyla pole [`spoof`](/configuration/shared/tls/#spoof) a [`spoof_method`](/configuration/shared/tls/#spoof_method). Po zapnutí se před samotným navázáním spojení odešle podvržená zpráva ClientHello s povoleným SNI, která má oklamat síťová zařízení filtrující podle SNI. Na Linuxu a macOS jsou potřeba oprávnění `CAP_NET_RAW` a `CAP_NET_ADMIN` nebo přístup root, na Windows oprávnění správce (ARM64 není podporováno). Jména serverů zadaná jako IP adresy se odmítají.

#### 1.14.0-alpha.12

* Oprava odpovědí DNS serveru fake-ip při nenastaveném typu adresy. Server nyní správně vrací SUCCESS
* Opravy a vylepšení

#### 1.13.8

* Aktualizace naiveproxy na verzi v147.0.7727.49-1
* Oprava odpovědí DNS serveru fake-ip při nenastaveném typu adresy. Server nyní správně vrací SUCCESS
* Opravy a vylepšení

#### 1.14.0-alpha.11

* Optimistická mezipaměť DNS **1**
* Aktualizace NaiveProxy na verzi 147.0.7727.49
* Opravy a vylepšení

**1**:

Optimistická mezipaměť DNS vrátí okamžitě i odpověď s prošlou platností a na pozadí ji obnoví. Zkrátí tak nejdelší doby odezvy u opakovaných dotazů. Zapnete ji volbou [`optimistic`](/configuration/dns/#optimistic) v nastavení DNS. Nová volba [`store_dns`](/configuration/experimental/cache-file/#store_dns) v nastavení souboru mezipaměti umožňuje zachovat její obsah i po restartu. U akcí pravidel DNS a akce pravidla směrování `resolve` je pro jednotlivé dotazy k dispozici také pole [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

Volba DNS `independent_cache` a volba souboru mezipaměti `store_rdrc` (nahrazená volbou `store_dns`) jsou tímto zastaralé. Obě budou odstraněny v sing-box 1.16.0. Viz [Migrace](/migration/#migrace-nezávislé-mezipaměti-dns-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Nová akce pravidla DNS `evaluate` a pole pro porovnávání odpovědí **1**
* `ip_version` a `query_type` se nyní uplatňují i při interním překladu jmen přes DNS **2**
* Nová položka `package_name_regex` pro pravidla směrování, pravidla DNS a pravidla bez akce **3**
* Nové příchozí spojení cloudflared **4**
* Opravy a vylepšení

**1**:

Pole pro porovnávání odpovědí ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) a [`response_extra`](/configuration/dns/rule/#response_extra)) se vyhodnocují podle získané odpovědi DNS. Jejich použití řídí nové pole [`match_response`](/configuration/dns/rule/#match_response) a hodnoty jim poskytuje předchozí akce pravidla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Vyhodnocenou odpověď lze také přímo vrátit akcí [`respond`](/configuration/dns/rule_action/#respond).

Tím se stávají zastaralými původní pole pravidel DNS pro filtrování adres (`ip_cidr` a `ip_is_private` bez `match_response`), původní volba `strategy` akcí pravidel DNS a původní položka pravidel DNS `rule_set_ip_cidr_accept_empty`. Všechny tři budou odstraněny v sing-box 1.16.0. Viz [Migrace](/migration/#migrace-polí-filtru-adres-na-shodu-s-odpovědí-migrate-address-filter-fields-to-response-matching).

**2**:

Pole `ip_version` a `query_type` v pravidlech DNS i pole `query_type` v odkazovaných sadách pravidel se nyní uplatňují při každém vyhodnocování pravidel DNS. To zahrnuje i interní překlad doménových jmen bez určení konkrétního DNS serveru (například při akci pravidla směrování `resolve` bez nastaveného pole `server`). V jedné konfiguraci DNS už tato pole nelze kombinovat s žádným z původních polí DNS označených v bodě **1** za zastaralá. Při spuštění sing-box takovou konfiguraci odmítne. Viz [Migrace](/migration/#změny-chování-ip_version-a-query_type-v-pravidlech-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Viz [Pravidlo směrování](/configuration/route/rule/#package_name_regex), [Pravidlo DNS](/configuration/dns/rule/#package_name_regex) a [Pravidlo bez akce](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Viz [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Opravy a vylepšení

#### 1.13.6

* Opravy a vylepšení

#### 1.14.0-alpha.8

* Profil BBR a náhodné intervaly změn portu pro Hysteria2 **1**
* Opravy a vylepšení

**1**:

Viz [Příchozí spojení Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) a [Odchozí spojení Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Opravy a vylepšení

#### 1.14.0-alpha.7

* Opravy a vylepšení

#### 1.13.4

* Opravy a vylepšení

#### 1.14.0-alpha.4

* Přepracování podpory ACME v rámci systému poskytovatelů certifikátů **1**
* Nový poskytovatel certifikátů Cloudflare Origin CA **2**
* Nový poskytovatel certifikátů Tailscale **3**
* Opravy a vylepšení

**1**:

Viz [Poskytovatel certifikátů](/configuration/shared/certificate-provider/) a [Migrace](/migration/#migrace-vloženého-acme-na-poskytovatele-certifikátů-migrate-inline-acme-to-certificate-provider).

**2**:

Viz [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Viz [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Vydání nově obsahují balíčky APK pro OpenWrt a Alpine **1**
* Zpětná podpora macOS 10.13 High Sierra **2**
* Podpora WebSocket pro Responses API ve službě OCM **3**
* Opravy a vylepšení

**1**:

Soubory APK pro Alpine mají v názvu `linux`, aby se odlišily od souborů APK pro OpenWrt s předponou `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binární soubory pro starší verze macOS (s příponou `-legacy-macos-10.13`) nyní podporují macOS 10.13 High Sierra. K jejich sestavení se používá Go 1.25 s opravami z [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Viz [OCM](/configuration/service/ocm).

#### 1.12.24

* Opravy a vylepšení

#### 1.14.0-alpha.2

* Vydání nově obsahují balíčky APK pro OpenWrt a Alpine **1**
* Zpětná podpora macOS 10.13 High Sierra **2**
* Podpora WebSocket pro Responses API ve službě OCM **3**
* Opravy a vylepšení

**1**:

Soubory APK pro Alpine mají v názvu `linux`, aby se odlišily od souborů APK pro OpenWrt s předponou `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binární soubory pro starší verze macOS (s příponou `-legacy-macos-10.13`) nyní podporují macOS 10.13 High Sierra. K jejich sestavení se používá Go 1.25 s opravami z [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Viz [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Nové položky pravidel `source_mac_address` a `source_hostname` **1**
* Nové volby TUN `include_mac_address` a `exclude_mac_address` **2**
* Aktualizace NaiveProxy na verzi 145.0.7632.159 **3**
* Opravy a vylepšení

**1**:

Nové položky pravidel umožňují rozpoznávat zařízení v místní síti podle MAC adresy a názvu hostitele pomocí vyhledávání sousedních zařízení. Tato funkce je dostupná na Linuxu a macOS a v grafických klientech pro Android a macOS.

Viz [Pravidlo směrování](/configuration/route/rule/#source_mac_address), [Pravidlo DNS](/configuration/dns/rule/#source_mac_address) a [Vyhledávání sousedních zařízení](/configuration/shared/neighbor/).

**2**:

Podle MAC adresy můžete vybrat zařízení, jejichž provoz se má směrovat přes TUN, nebo je ze směrování vyloučit. Tato funkce je dostupná pouze na Linuxu se zapnutými volbami `auto_route` a `auto_redirect`.

Viz [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Tuto aktualizaci zdrojového kódu Chromia spravuje Project S. Nejde o oficiální aktualizaci NaiveProxy.

#### 1.13.2

* Opravy a vylepšení

#### 1.13.1

* Opravy a vylepšení

#### 1.12.14

* Přenos oprav z novějších verzí

#### 1.13.0

Důležité změny od verze 1.12

* Nové odchozí spojení NaiveProxy **1**
* Podpora předběžného vyhodnocování pravidel pro `auto_redirect` **2**
* Vylepšení `auto_redirect` **3**
* Nová možnost používat úložiště certifikátů Chrome Root Store **4**
* Nové volby pro poskytovatele ověření ACME DNS-01 **5**
* Podpora sledování stavu Wi-Fi na Linuxu a Windows **6**
* Nové volby TLS pro preferované křivky, připnutí otisku SHA-256 veřejného klíče a mTLS a nová volba `query_server_name` pro ECH **7**
* Podpora kTLS **8**
* Podpora zprostředkování požadavků ICMP echo (ping) **9**
* Nové položky pravidel `interface_address`, `network_interface_address` a `default_interface_address` **10**
* Nová položka pravidel směrování `preferred_by` **11**
* Vylepšení DNS serveru `local` **12**
* Nové volby `disable_tcp_keep_alive`, `tcp_keep_alive` a `tcp_keep_alive_interval` pro naslouchání a navazování spojení **13**
* Nová volba `bind_address_no_port` pro navazování spojení **14**
* Nové volby systémového rozhraní, předávacího serveru a oznamování značek pro koncový bod Tailscale **15**
* Nová služba Claude Code Multiplexer **16**
* Nová služba OpenAI Codex Multiplexer **17**
* Přepracované grafické rozhraní pro platformy Apple a Android
* Podpora sdílení konfigurací přes [QRS](https://github.com/qifi-dev/qrs) na platformách Apple a Androidu
* Podpora ochrany před detekcí VPN pomocí Xposed na Androidu
* Ukončení podpory go1.23 **18**
* Ukončení podpory Androidu 5.0 **19**
* Aktualizace uTLS na verzi v1.8.2 **20**
* Aktualizace quic-go na verzi v0.59.0
* Aktualizace gVisor na verzi v20250811
* Aktualizace Tailscale na verzi v1.92.4

**1**:

Odchozí spojení NaiveProxy nyní podporuje QUIC, ECH, UDP přes TCP a nastavitelné řízení zahlcení QUIC.

K dispozici pouze na platformách Apple, Androidu, Windows a některých architekturách Linuxu. Každé vydání pro Windows obsahuje `libcronet.dll`. Zkontrolujte, zda se tento soubor nachází ve stejném adresáři jako `sing-box.exe` nebo v některém z adresářů uvedených v `PATH`.

Viz [Odchozí spojení NaiveProxy](/configuration/outbound/naive/).

**2**:

Pomocí `auto_redirect` nyní můžete podle pravidel směrování určit, která spojení mají sing-box obejít.

Pro tuto funkci přibyla nová akce pravidla `bypass`. Pokud pravidlo vyhoví při předběžném vyhodnocení, spojení se naváže přímo mimo sing-box.

Tato funkce vyžaduje Linux se zapnutou volbou `auto_redirect`.

Viz [Předběžné vyhodnocování pravidel](/configuration/shared/pre-match/) a [Akce pravidla](/configuration/route/rule_action/#bypass).

**3**:

Kvůli problémům s kompatibilitou nyní volba `auto_redirect` ve výchozím nastavení odmítá spojení MPTCP. Pomocí nové volby `exclude_mptcp` můžete nastavit, aby tato spojení obcházela sing-box.

Nové záložní pravidlo iproute2 se vyhodnocuje po výchozích systémových pravidlech (32766 pro main a 32767 pro default). Pokud se v systémových tabulkách nenajde žádná trasa, pravidlo nasměruje provoz do tabulky sing-box. Index pravidla můžete upravit pomocí `auto_redirect_iproute2_fallback_rule_index` (výchozí hodnota 32768).

Viz [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Vedle `mozilla` lze nyní jako úložiště certifikátů vybrat také `chrome`. Obě úložiště odfiltrují certifikáty certifikačních autorit se sídlem v Číně.

Viz [Certifikát](/configuration/certificate/#store).

**5**:

Viz [Ověření DNS-01](/configuration/shared/dns01_challenge/).

**6**:

Na Linuxu a Windows může nyní sing-box sledovat stav Wi-Fi a používat tak pravidla směrování založená na `wifi_ssid` a `wifi_bssid`.

Viz [Stav Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Viz [TLS](/configuration/shared/tls/).

**8**:

Pro příchozí spojení TLS přibyly volby `kernel_tx` a `kernel_rx`. Na Linuxu 5.1 a novějším s TLS 1.3 umožňují přesunout zpracování TLS do jádra pomocí `splice(2)`.

Viz [TLS](/configuration/shared/tls/).

**9**:

sing-box nyní dokáže zprostředkovat požadavky ICMP echo (ping). V pravidlech směrování je k dispozici nový typ sítě `icmp`. Požadavky lze předávat z příchozích spojení TUN, WireGuard a Tailscale na odchozí spojení Direct, WireGuard a Tailscale. Na požadavky ICMP echo může odpovídat i akce `reject`.

**10**:

Nové položky pro porovnávání podle IP adres rozhraní jsou dostupné v pravidlech směrování, pravidlech DNS a sadách pravidel.

**11**:

Porovnává preferované trasy odchozích spojení. U Tailscale jde o domény MagicDNS a povolené IP adresy protějšků, u WireGuardu o povolené IP adresy protějšků.

**12**:

DNS server `local` nyní využívá nativní překlad jmen dané platformy. Na platformách Apple používá `getaddrinfo`/libresolv a na Linuxu systemd-resolved přes D-Bus. Toto chování můžete vypnout novou volbou `prefer_go`.

Viz [Místní DNS](/configuration/dns/server/local/).

**13**:

Výchozí prodleva před první kontrolou aktivity spojení TCP se zkrátila z 10 minut na 5 minut.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Při výslovné vazbě na zdrojovou adresu lze nyní na Linuxu použít volbu soketu `IP_BIND_ADDRESS_NO_PORT`.

Jeden zdrojový port tak může využívat více spojení, což zlepšuje škálovatelnost proxy při velkém počtu souběžných spojení.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#bind_address_no_port).

**15**:

Koncový bod Tailscale nyní může vytvořit systémové rozhraní TUN a zpracovávat provoz přímo. Pro příchozí spojení přes předávací server přibyly volby `relay_server_port` a `relay_server_static_endpoints`. Nová volba `advertise_tags` slouží k oznamování značek ACL.

Viz [Koncový bod Tailscale](/configuration/endpoint/tailscale/).

**16**:

Služba CCM (Claude Code Multiplexer) umožňuje vzdálený přístup k místnímu předplatnému Claude Code pomocí vlastních tokenů. Vzdálení klienti se tak nemusí ověřovat přes OAuth.

Viz [CCM](/configuration/service/ccm).

**17**:

Viz [OCM](/configuration/service/ocm).

**18**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.13.0 potřeba alespoň Go 1.24.

**19**:

Kvůli obtížné údržbě bude sing-box 1.13.0 poslední verzí s podporou Androidu 5.0, a to pouze v samostatném sestavení pro starší systémy (s příponou `-legacy-android-5`).

Samostatné binární soubory nyní vyžadují alespoň Android 6.0, protože Termux vyžaduje Android 7.0 nebo novější.

**20**:

Tato aktualizace doplňuje chybějící rozšíření pro výplň u otisků Chromu 120 a novějších verzí.

Do dokumentace jsme také přidali upozornění na slabá místa uTLS při rozpoznávání podle otisku. Kvůli zásadním omezením architektury nedoporučujeme uTLS k obcházení cenzury. K ochraně před rozpoznáním podle otisku TLS použijte NaiveProxy.

#### 1.12.23

* Opravy a vylepšení

#### 1.13.0-rc.5

* Podpora architektur `mipsle`, `mips64le`, `riscv64` a `loong64` pro odchozí spojení NaiveProxy

#### 1.12.22

* Opravy a vylepšení

#### 1.13.0-rc.3

* Opravy a vylepšení

#### 1.12.21

* Opravy a vylepšení

#### 1.13.0-rc.2

* Opravy a vylepšení

#### 1.12.20

* Opravy a vylepšení

#### 1.13.0-rc.1

* Opravy a vylepšení

#### 1.12.19

* Opravy a vylepšení

#### 1.13.0-beta.8

* Záložní pravidlo směrování pro `auto_redirect` **1**
* Opravy a vylepšení

**1**:

Nové záložní pravidlo iproute2 se vyhodnocuje po výchozích systémových pravidlech (32766 pro main a 32767 pro default). Pokud se v systémových tabulkách nenajde žádná trasa, pravidlo nasměruje provoz do tabulky sing-box.

Index pravidla můžete upravit pomocí `auto_redirect_iproute2_fallback_rule_index` (výchozí hodnota 32768).

#### 1.12.18

* Záložní pravidlo směrování pro `auto_redirect` **1**
* Opravy a vylepšení

**1**:

Nové záložní pravidlo iproute2 se vyhodnocuje po výchozích systémových pravidlech (32766 pro main a 32767 pro default). Pokud se v systémových tabulkách nenajde žádná trasa, pravidlo nasměruje provoz do tabulky sing-box.

Index pravidla můžete upravit pomocí `auto_redirect_iproute2_fallback_rule_index` (výchozí hodnota 32768).

#### 1.13.0-beta.6

* Aktualizace uTLS na verzi v1.8.2 **1**
* Opravy a vylepšení

**1**:

Tato aktualizace doplňuje chybějící rozšíření pro výplň u otisků Chromu 120 a novějších verzí.

Do dokumentace jsme také přidali upozornění na slabá místa uTLS při rozpoznávání podle otisku. Kvůli zásadním omezením architektury nedoporučujeme uTLS k obcházení cenzury. K ochraně před rozpoznáním podle otisku TLS použijte NaiveProxy.

#### 1.12.17

* Aktualizace uTLS na verzi v1.8.2 **1**
* Opravy a vylepšení

**1**:

Tato aktualizace doplňuje chybějící rozšíření pro výplň u otisků Chromu 120 a novějších verzí.

Do dokumentace jsme také přidali upozornění na slabá místa uTLS při rozpoznávání podle otisku. Kvůli zásadním omezením architektury nedoporučujeme uTLS k obcházení cenzury. K ochraně před rozpoznáním podle otisku TLS použijte NaiveProxy.

#### 1.13.0-beta.5

* Opravy a vylepšení

#### 1.12.16

* Opravy a vylepšení

#### 1.13.0-beta.4

* Podpora sdílení konfigurací přes [QRS](https://github.com/qifi-dev/qrs) na platformách Apple a Androidu
* Podpora ochrany před detekcí VPN pomocí Xposed na Androidu
* Aktualizace quic-go na verzi v0.59.0
* Opravy a vylepšení

#### 1.13.0-beta.2

* Nová volba `bind_address_no_port` pro navazování spojení **1**
* Opravy a vylepšení

**1**:

Při výslovné vazbě na zdrojovou adresu lze nyní na Linuxu použít volbu soketu `IP_BIND_ADDRESS_NO_PORT`.

Jeden zdrojový port tak může využívat více spojení, což zlepšuje škálovatelnost proxy při velkém počtu souběžných spojení.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Podpora systémového rozhraní pro koncový bod Tailscale **1**
* Opravy a vylepšení

**1**:

Koncový bod Tailscale nyní může vytvořit systémové rozhraní TUN a zpracovávat provoz přímo.

Viz [Koncový bod Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Opravy a vylepšení

#### 1.13.0-alpha.36

* Návrat ke starší verzi quic-go v0.57.1
* Opravy a vylepšení

#### 1.13.0-alpha.35

* Podpora předběžného vyhodnocování pravidel pro `auto_redirect` **1**
* Opravy a vylepšení

**1**:

Pomocí `auto_redirect` nyní můžete podle pravidel směrování určit, která spojení mají sing-box obejít.

Pro tuto funkci přibyla nová akce pravidla `bypass`. Pokud pravidlo vyhoví při předběžném vyhodnocení, spojení se naváže přímo mimo sing-box.

Tato funkce vyžaduje Linux se zapnutou volbou `auto_redirect`.

Viz [Předběžné vyhodnocování pravidel](/configuration/shared/pre-match/) a [Akce pravidla](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Nová možnost používat úložiště certifikátů Chrome Root Store **1**
* Nové volby pro poskytovatele ověření ACME DNS-01 **2**
* Podpora sledování stavu Wi-Fi na Linuxu a Windows **3**
* Aktualizace naiveproxy na verzi 143.0.7499.109
* Aktualizace quic-go na verzi v0.58.0
* Aktualizace tailscale na verzi v1.92.4
* Ukončení podpory go1.23 **4**
* Ukončení podpory Androidu 5.0 **5**

**1**:

Vedle `mozilla` lze nyní jako úložiště certifikátů vybrat také `chrome`. Obě úložiště odfiltrují certifikáty certifikačních autorit se sídlem v Číně.

Viz [Certifikát](/configuration/certificate/#store).

**2**:

Viz [Ověření DNS-01](/configuration/shared/dns01_challenge/).

**3**:

Na Linuxu a Windows může nyní sing-box sledovat stav Wi-Fi a používat tak pravidla směrování založená na `wifi_ssid` a `wifi_bssid`.

Viz [Stav Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.13.0 potřeba alespoň Go 1.24.

**5**:

Kvůli obtížné údržbě bude sing-box 1.13.0 poslední verzí s podporou Androidu 5.0, a to pouze v samostatném sestavení pro starší systémy (s příponou `-legacy-android-5`).

Samostatné binární soubory nyní vyžadují alespoň Android 6.0, protože Termux vyžaduje Android 7.0 nebo novější.

#### 1.12.14

* Opravy a vylepšení

#### 1.13.0-alpha.33

* Opravy a vylepšení

#### 1.13.0-alpha.32

* Odstranění volby `certificate_public_key_sha256` pro odchozí spojení NaiveProxy **1**
* Opravy a vylepšení

**1**:

Certifikáty podepsané samy sebou výrazně mění charakter provozu, čímž maří snahu NaiveProxy odolat analýze provozu. Z tohoto důvodu a kvůli nákladům na údržbu už nemá smysl dále podporovat volbu `certificate_public_key_sha256`, která měla používání takových certifikátů usnadnit.

#### 1.13.0-alpha.31

* Podpora QUIC pro odchozí spojení NaiveProxy **1**
* Nová volba řízení zahlcení QUIC pro NaiveProxy **2**
* Opravy a vylepšení

**1**:

Odchozí spojení NaiveProxy nyní podporuje QUIC.

Viz [Odchozí spojení NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Pro příchozí i odchozí spojení NaiveProxy lze nyní nastavit algoritmus řízení zahlcení QUIC včetně BBR a BBRv2.

Viz [Příchozí spojení NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) a [Odchozí spojení NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Podpora ECH pro odchozí spojení NaiveProxy **1**
* Nová volba `tls.ech.query_server_name` **2**
* Oprava odchozího spojení NaiveProxy ve Windows **3**
* Nová služba OpenAI Codex Multiplexer **4**
* Opravy a vylepšení

**1**:

Viz [Odchozí spojení NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Viz [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Každé vydání pro Windows nyní obsahuje `libcronet.dll`. Zkontrolujte, zda se tento soubor nachází ve stejném adresáři jako `sing-box.exe` nebo v některém z adresářů uvedených v `PATH`.

**4**:

Viz [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Podpora UDP přes TCP pro odchozí spojení NaiveProxy **1**
* Opravy a vylepšení

**1**:

Viz [Odchozí spojení NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Nové odchozí spojení NaiveProxy **1**
* Nové volby `disable_tcp_keep_alive`, `tcp_keep_alive` a `tcp_keep_alive_interval` pro navazování spojení **2**
* Zkrácení výchozí prodlevy před první kontrolou aktivity spojení TCP z 10 minut na 5 minut
* Aktualizace quic-go na verzi v0.57.1
* Opravy a vylepšení

**1**:

K dispozici pouze na platformách Apple, Androidu, Windows a některých architekturách Linuxu.

Viz [Odchozí spojení NaiveProxy](/configuration/outbound/naive/).

**2**:

Viz [Pole pro navazování spojení](/configuration/shared/dial/#tcp_keep_alive).

* __Z netechnických důvodů bohužel momentálně nemůžeme zajistit notarizaci samostatné verze klienta pro macOS. Systémová rozšíření ke svému fungování potřebují podpis, a proto jsme museli vydávání této verze dočasně pozastavit.__

__Plánujeme vyřešit problém s vydáváním v App Storu a uvést nového samostatného desktopového klienta. Do té doby budou klienti k dispozici jen na TestFlightu. Členové programu Apple Developer Program si je také mohou sami zkompilovat ze zdrojového kódu.__

#### 1.12.13

* Oprava příchozího spojení Naive
* Opravy a vylepšení

__Z netechnických důvodů bohužel momentálně nemůžeme zajistit notarizaci samostatné verze klienta pro macOS. Systémová rozšíření ke svému fungování potřebují podpis, a proto jsme museli vydávání této verze dočasně pozastavit.__

__Plánujeme vyřešit problém s vydáváním v App Storu a uvést nového samostatného desktopového klienta. Do té doby budou klienti k dispozici jen na TestFlightu. Členové programu Apple Developer Program si je také mohou sami zkompilovat ze zdrojového kódu.__

#### 1.12.12

* Opravy a vylepšení

#### 1.13.0-alpha.26

* Aktualizace quic-go na verzi v0.55.0
* Oprava úniku paměti v Hysteria2
* Opravy a vylepšení

#### 1.12.11

* Opravy a vylepšení

#### 1.13.0-alpha.24

* Nová služba Claude Code Multiplexer **1**
* Opravy a vylepšení

**1**:

Služba CCM (Claude Code Multiplexer) umožňuje vzdálený přístup k místnímu předplatnému Claude Code pomocí vlastních tokenů. Vzdálení klienti se tak nemusí ověřovat přes OAuth.

Viz [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Oprava kompatibility s MPTCP **1**
* Opravy a vylepšení

**1**:

Kvůli problémům s kompatibilitou nyní volba `auto_redirect` ve výchozím nastavení odmítá spojení MPTCP. Pomocí nové volby `exclude_mptcp` můžete nastavit, aby tato spojení obcházela sing-box.

Viz [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Aktualizace uTLS na verzi v1.8.1 **1**
* Opravy a vylepšení

**1**:

Tato aktualizace opravuje závažnou chybu, která mohla vést k odhalení napodobených otisků Chromu. Viz <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Aktualizace uTLS na verzi v1.8.1 **1**
* Opravy a vylepšení

**1**:

Tato aktualizace opravuje závažnou chybu, která mohla vést k odhalení napodobených otisků Chromu. Viz <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Doplnění chybějící podpory mTLS do voleb klienta **1**
* Opravy a vylepšení

Viz [TLS](/configuration/shared/tls/).

#### 1.12.9

* Opravy a vylepšení

#### 1.13.0-alpha.16

* Nové volby TLS pro preferované křivky, připnutí otisku SHA-256 veřejného klíče a mTLS **1**
* Opravy a vylepšení

Viz [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Aktualizace quic-go na verzi v0.54.0
* Aktualizace gVisor na verzi v20250811
* Aktualizace Tailscale na verzi v1.86.5
* Opravy a vylepšení

#### 1.12.8

* Opravy a vylepšení

#### 1.13.0-alpha.11

* Opravy a vylepšení

#### 1.12.5

* Opravy a vylepšení

#### 1.13.0-alpha.10

* Vylepšení podpory kTLS **1**
* Opravy a vylepšení

**1**:

kTLS je nyní kompatibilní s vlastními implementacemi TLS s výjimkou uTLS.

#### 1.12.4

* Opravy a vylepšení

#### 1.12.3

* Opravy a vylepšení

#### 1.12.2

* Opravy a vylepšení

#### 1.12.1

* Opravy a vylepšení

#### 1.12.0

* Přepracování DNS serverů **1**
* Nové volby překladače domén**2**
* Podpora fragmentace TLS a záznamů TLS ve volbách směrování a volbách TLS pro odchozí spojení **3**
* Nové volby certifikátů **4**
* Nový koncový bod a DNS server Tailscale **5**
* Ukončení podpory go1.22 **6**
* Nový protokol AnyTLS **7**
* Přechod na implementaci ECH ze standardní knihovny **8**
* Rozpoznávání protokolu NTP **9**
* Podpora zástupných znaků v SNI pro příchozí spojení ShadowTLS **10**
* Vylepšení `auto_redirect` **11**
* Nové volby pro řízení naslouchání **12**
* Nová služba DERP **13**
* Nová služba a DNS server Resolved **14**
* Nová služba SSM API **15**
* Podpora adres zpětné smyčky pro TUN **16**
* Zvýšení výkonu TUN na platformách Apple **17**
* Aktualizace quic-go na verzi v0.52.0
* Aktualizace gVisor na verzi 20250319.0
* Aktuální informace o dostupnosti grafických klientů v obchodech **18**

**1**:

DNS servery jsme přepracovali s cílem zvýšit výkon a zlepšit škálovatelnost.

Viz [DNS server](/configuration/dns/server/).

Pokyny najdete v části [Migrace na nové formáty serverů DNS](/migration/#migrace-na-nové-formáty-serverů-dns-migrate-to-new-dns-server-formats).

Podpora starých formátů bude odstraněna v sing-box 1.14.0.

**2**:

Původní pravidla DNS s položkou `outbound` jsou zastaralá a lze je nahradit novou volbou `domain_resolver`.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#domain_resolver) a [Směrování](/configuration/route/#default_domain_resolver).

Pokyny najdete v části [Migrace položek pravidel DNS outbound na překladač domén](/migration/#migrace-položek-pravidel-dns-outbound-na-překladač-domén-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Viz [Akce směrování](/configuration/route/rule_action/#tls_fragment) a [TLS](/configuration/shared/tls/).

**4**:

Nové volby umožňují spravovat výchozí seznam důvěryhodných certifikátů certifikačních autorit ve formátu X.509.

Opravili jsme chybu, kvůli které Go nesprávně načítalo důvěryhodné certifikáty ze systémového seznamu na Androidu.

Můžete také použít seznam Mozilla Included List nebo přidat vlastní důvěryhodné certifikáty.

Viz [Certifikát](/configuration/certificate/).

**5**:

Viz [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.12.0 potřeba alespoň Go 1.23.

Pro uživatele Windows 7 se binární soubory pro starší systémy i nadále kompilují pomocí Go 1.23 s opravami z [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Nový protokol AnyTLS má podle svých autorů potlačit charakteristické znaky provozu TLS proxy a přináší nový způsob multiplexování.

Viz [Příchozí spojení AnyTLS](/configuration/inbound/anytls/) a [Odchozí spojení AnyTLS](/configuration/outbound/anytls/).

**8**:

Viz [TLS](/configuration/shared/tls).

Značka sestavení `with_ech` už není potřeba a byla odstraněna.

**9**:

Viz [Rozpoznávání protokolů](/configuration/route/sniff/).

**10**:

Viz [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Volba `auto_redirect` nyní řeší problémy s kompatibilitou mezi TUN a sítěmi Dockeru typu bridge. Viz [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

V polích pro naslouchání nyní můžete nastavit `bind_interface`, `routing_mark` a `reuse_addr`.

Viz [Pole pro naslouchání](/configuration/shared/listen/).

**13**:

Služba DERP je server Tailscale DERP podobný nástroji [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Viz [Služba DERP](/configuration/service/derp/).

**14**:

Služba Resolved napodobuje službu systemd-resolved na sběrnici D-Bus, aby mohla přijímat nastavení DNS od jiných programů (např. NetworkManageru) a zajišťovat překlad jmen přes DNS.

Viz [Služba Resolved](/configuration/service/resolved/) a [DNS server Resolved](/configuration/dns/server/resolved/).

**15**:

Služba SSM API je server s rozhraním REST API pro správu serverů Shadowsocks.

Viz [Služba SSM API](/configuration/service/ssm-api/).

**16**:

TUN nyní implementuje StosVPN od SideStore.

Viz [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Výrazně jsme zvýšili výkon příchozího spojení TUN na platformách Apple, zejména se zásobníkem gVisor.

Následující údaje jsme naměřili pomocí [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) na MacBooku Pro s čipem M4.

| Verze | Zásobník | MTU | Odesílání | Stahování |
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

Stále máme potíže s aktualizací aplikací sing-box v App Storu a obchodě Google Play. Neočekáváme, že se nám podaří distribuci obnovit, dokud aplikace nepřepíšeme a znovu neodešleme ke schválení. Po tomto vydání proto nebudeme upozornění opakovat, dokud nebudeme mít nové informace.

### 1.11.15

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.32

* Zvýšení výkonu TUN na platformách Apple **1**
* Opravy a vylepšení

**1**:

Výrazně jsme zvýšili výkon příchozího spojení TUN na platformách Apple, zejména se zásobníkem gVisor.

### 1.11.14

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.24

* Možnost současně zapnout `tls_fragment` a `tls_record_fragment` **1**
* Volby fragmentace nově i v konfiguraci klienta TLS **2**
* Opravy a vylepšení

**1**:

Pouze pro ladění. Pokud fragmentace záznamů funguje, doporučujeme tuto volbu vypnout.

Viz [Akce směrování](/configuration/route/rule_action/#tls_fragment).

**2**:

Viz [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Podpora adres zpětné smyčky pro TUN **1**
* Podpora mezipaměti pro ssm-api **2**
* Opravy a vylepšení

**1**:

TUN nyní implementuje StosVPN od SideStore.

Viz [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Viz [Služba SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Doplnění chybějící volby `home` pro službu DERP **1**
* Opravy a vylepšení

**1**:

Nyní si můžete zvolit obsah domovské stránky DERP stejně jako pomocí přepínače `-home` u nástroje derper.

Viz [DERP](/configuration/service/derp/#home).

### 1.11.13

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.17

* Aktualizace quic-go na verzi v0.52.0
* Opravy a vylepšení

#### 1.12.0-beta.15

* Nová služba DERP **1**
* Nová služba a DNS server Resolved **2**
* Nová služba SSM API **3**
* Opravy a vylepšení

**1**:

Služba DERP je server Tailscale DERP podobný nástroji [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Viz [Služba DERP](/configuration/service/derp/).

**2**:

Služba Resolved napodobuje službu systemd-resolved na sběrnici D-Bus, aby mohla přijímat nastavení DNS od jiných programů (např. NetworkManageru) a zajišťovat překlad jmen přes DNS.

Viz [Služba Resolved](/configuration/service/resolved/) a [DNS server Resolved](/configuration/dns/server/resolved/).

**3**:

Služba SSM API je server s rozhraním REST API pro správu serverů Shadowsocks.

Viz [Služba SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.13

* Nové volby směrování pro fragmentaci záznamů TLS **1**
* Doplnění chybějící volby `accept_routes` pro Tailscale **2**
* Opravy a vylepšení

**1**:

Viz [Akce směrování](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Viz [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Nové volby pro řízení naslouchání **1**
* Opravy a vylepšení

**1**:

V polích pro naslouchání nyní můžete nastavit `bind_interface`, `routing_mark` a `reuse_addr`.

Viz [Pole pro naslouchání](/configuration/shared/listen/).

### 1.11.10

* Zrušení označení odchozího spojení `block` za zastaralé **1**
* Opravy a vylepšení

**1**:

Pro použití odchozího spojení `block` v selektorech zatím nemáme náhradu. Rozhodli jsme se proto, že odchozí spojení `block` přestaneme označovat za zastaralé, dokud nebude náhrada k dispozici.

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.9

* Aktualizace quic-go na verzi v0.51.0
* Opravy a vylepšení

### 1.11.9

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.5

* Opravy a vylepšení

### 1.11.8

* Vylepšení `auto_redirect` **1**
* Opravy a vylepšení

**1**:

Volba `auto_redirect` nyní řeší problémy s kompatibilitou mezi TUN a sítěmi Dockeru typu bridge. Viz [TUN](/configuration/inbound/tun/#auto_redirect).

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.3

* Opravy a vylepšení

### 1.11.7

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-beta.1

* Opravy a vylepšení

**1**:

Volba `auto_redirect` nyní řeší problémy s kompatibilitou mezi TUN a sítěmi Dockeru typu bridge. Viz [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-alpha.19

* Aktualizace gVisor na verzi 20250319.0
* Opravy a vylepšení

#### 1.12.0-alpha.18

* Podpora zástupných znaků v SNI pro příchozí spojení ShadowTLS **1**
* Opravy a vylepšení

**1**:

Viz [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Rozpoznávání protokolu NTP **1**
* Opravy a vylepšení

**1**:

Viz [Rozpoznávání protokolů](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Změna chování `domain_resolver` **1**
* Opravy a vylepšení

**1**:

Pokud je nastaven jediný DNS server, není už nutné uvádět `route.default_domain_resolver` ani `outbound.domain_resolver`.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Opravy a vylepšení

_Aplikace sing-box v App Storu dočasně nemůžeme aktualizovat, protože posuzovatel mylně dospěl k závěru, že jsme porušili pravidla. Uživatelů TestFlightu se to netýká._

#### 1.12.0-alpha.13

* Přesun funkcí DNS serveru `predefined` do akce pravidla DNS **1**
* Opravy a vylepšení

**1**:

Viz [Akce pravidla DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Opravy a vylepšení

#### 1.12.0-alpha.11

* Opravy a vylepšení

#### 1.12.0-alpha.10

* Nový protokol AnyTLS **1**
* Vylepšení akce směrování `resolve` **2**
* Přechod na implementaci ECH ze standardní knihovny **3**
* Opravy a vylepšení

**1**:

Nový protokol AnyTLS má podle svých autorů potlačit charakteristické znaky provozu TLS proxy a přináší nový způsob multiplexování.

Viz [Příchozí spojení AnyTLS](/configuration/inbound/anytls/) a [Odchozí spojení AnyTLS](/configuration/outbound/anytls/).

**2**:

Akce směrování `resolve` nyní přijímá `disable_cache` a další volby stejně jako akce směrování DNS. Viz [Akce směrování](/configuration/route/rule_action).

**3**:

Viz [TLS](/configuration/shared/tls).

Značka sestavení `with_ech` už není potřeba a byla odstraněna.

#### 1.12.0-alpha.7

* Nový DNS server Tailscale **1**
* Opravy a vylepšení

**1**:

Viz [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Nový koncový bod Tailscale **1**
* Ukončení podpory go1.22 **2**
* Opravy a vylepšení

**1**:

Viz [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.12.0 potřeba alespoň Go 1.23.

Pro uživatele Windows 7 se binární soubory pro starší systémy i nadále kompilují pomocí Go 1.23 s opravami z [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Opravy a vylepšení

_Tato verze nahrazuje verzi 1.11.2, protože kvůli chybě v procesu průběžné integrace byly vydány nesprávné binární soubory._

#### 1.12.0-alpha.5

* Opravy a vylepšení

### 1.11.1

* Opravy a vylepšení

#### 1.12.0-alpha.2

* Aktualizace quic-go na verzi v0.49.0
* Opravy a vylepšení

#### 1.12.0-alpha.1

* Přepracování DNS serverů **1**
* Nové volby překladače domén**2**
* Nové volby směrování pro fragmentaci TLS **3**
* Nové volby certifikátů **4**

**1**:

DNS servery jsme přepracovali s cílem zvýšit výkon a zlepšit škálovatelnost.

Viz [DNS server](/configuration/dns/server/).

Pokyny najdete v části [Migrace na nové formáty serverů DNS](/migration/#migrace-na-nové-formáty-serverů-dns-migrate-to-new-dns-server-formats).

Podpora starých formátů bude odstraněna v sing-box 1.14.0.

**2**:

Původní pravidla DNS s položkou `outbound` jsou zastaralá a lze je nahradit novou volbou `domain_resolver`.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#domain_resolver) a [Směrování](/configuration/route/#default_domain_resolver).

Pokyny najdete v části [Migrace položek pravidel DNS outbound na překladač domén](/migration/#migrace-položek-pravidel-dns-outbound-na-překladač-domén-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Nové volby směrování pro fragmentaci TLS umožňují rozdělit zprávy při navazování spojení TLS na fragmenty a obejít tak firewally.

Tato funkce slouží k obcházení jednoduchých firewallů založených na **porovnávání nešifrovaného obsahu paketů** a neměla by se používat k obcházení skutečné cenzury.

Funkce není optimalizovaná na výkon. Používejte ji proto jen pro jména serverů, o kterých víte, že jsou blokována, nikoli pro všechna spojení.

Viz [Akce směrování](/configuration/route/rule_action/#tls_fragment).

**4**:

Nové volby umožňují spravovat výchozí seznam důvěryhodných certifikátů certifikačních autorit ve formátu X.509.

Opravili jsme chybu, kvůli které Go nesprávně načítalo důvěryhodné certifikáty ze systémového seznamu na Androidu.

Můžete také použít seznam Mozilla Included List nebo přidat vlastní důvěryhodné certifikáty.

Viz [Certifikát](/configuration/certificate/).

### 1.11.0

Důležité změny od verze 1.10

* Nové akce pravidel **1**
* Zlepšení kompatibility TUN **3**
* Začlenění voleb směrování do akcí směrování **4**
* Nové položky pravidel `network_type`, `network_is_expensive` a `network_is_constrainted` **5**
* Navazování spojení přes více sítí **6**
* Nová volba DNS `cache_capacity` **7**
* Nové volby směrování `override_address` a `override_port` **8**
* Převod odchozího spojení WireGuard na koncový bod **9**
* Podpora UDP GSO pro WireGuard
* Adaptivní GSO **10**
* Nová volba směrování pro časový limit UDP **11**
* Další volby maskování pro Hysteria2 **12**
* Nový příkaz `rule-set merge`
* Podpora střídání portů pro Hysteria2 **13**
* Změna chování `ignore_client_bandwidth` v Hysteria2 **14**

**1**:

Nové akce pravidel nahrazují původní pole příchozích spojení a pole speciálních odchozích spojení. Lze je použít i při předběžném vyhodnocování pravidel **2**.

Viz [Pravidlo](/configuration/route/rule/), [Akce pravidla](/configuration/route/rule_action/), [Pravidlo DNS](/configuration/dns/rule/) a [Akce pravidla DNS](/configuration/dns/rule_action/).

Pokyny najdete v částech [Migrace starších speciálních odchozích spojení na akce pravidel](/migration/#migrace-starších-speciálních-odchozích-spojení-na-akce-pravidel-migrate-legacy-special-outbounds-to-rule-actions), [Migrace starších polí příchozích spojení na akce pravidel](/migration/#migrace-starších-polí-příchozích-spojení-na-akce-pravidel-migrate-legacy-inbound-fields-to-rule-actions) a [Migrace starších voleb směrování DNS na akce pravidel](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Funguje podobně jako předběžné vyhodnocování pravidel v aplikaci Surge.

Nové akce pravidel konkrétně umožňují odmítnout spojení ještě před jeho navázáním. U spojení TCP se odešle TCP RST, u paketů UDP zpráva ICMP o nedostupnosti portu. Zlepšuje se tím kompatibilita TUN.

Viz [Akce pravidla](/configuration/route/rule_action/).

**3**:

Při zapnutém zásobníku TUN `gvisor` není nutné navázat příchozí spojení ani tehdy, když požadavek projde směrováním, ale odchozí spojení se nepodaří navázat. V takovém případě se odešle TCP RST.

**4**:

Volby směrování v akcích směrování DNS se již nepovažují za zastaralé. Viz [Akce směrování DNS](/configuration/dns/rule_action/).

V akci směrování lze nyní také nastavit `udp_disable_domain_unmapping` a `udp_connect`. Viz [Akce směrování](/configuration/route/rule_action/).

**5**:

V grafických klientech umožňují nové položky pravidel směrování rozlišit typ sítě (Wi-Fi, mobilní síť apod.), zjistit, zda je síť účtovaná podle objemu dat a zda je zapnutý režim malého objemu dat.

Viz [Pravidlo směrování](/configuration/route/rule/), [Pravidlo směrování DNS](/configuration/dns/rule/) a [Pravidlo bez akce](/configuration/rule-set/headless-rule/).

**6**:

Funguje podobně jako strategie v aplikaci Surge.

Nové volby umožňují připojit se přes více síťových rozhraní, upřednostnit určitý typ rozhraní nebo používat výhradně tento typ a nastavit časový limit pro přechod na jiná rozhraní.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#network_strategy), [Akce pravidla](/configuration/route/rule_action/#network_strategy) a [Směrování](/configuration/route/#default_network_strategy).

**7**:

Viz [DNS](/configuration/dns/#cache_capacity).

**8**:

Viz [Akce pravidla](/configuration/route/rule_action/#override_address) a [Migrace polí přepsání cíle na volby směrování](/migration/#migrace-polí-přepsání-cíle-na-volby-směrování-migrate-destination-override-fields-to-route-options).

**9**:

Nový koncový bod WireGuard spojuje funkce příchozího a odchozího spojení. Původní odchozí spojení bude odstraněno v sing-box 1.13.0.

Viz [Koncový bod](/configuration/endpoint/), [Koncový bod WireGuard](/configuration/endpoint/wireguard/) a [Migrace odchozího spojení WireGuard na koncový bod](/migration/#migrace-odchozího-spojení-wireguard-na-koncový-bod-migrate-wireguard-outbound-to-endpoint).

**10**:

U odchozího spojení a koncového bodu WireGuard se GSO zapne automaticky, pokud je k dispozici. Viz [Odchozí spojení WireGuard](/configuration/outbound/wireguard/#gso).

U TUN byla podpora GSO odstraněna. Viz [Zastaralé funkce](/deprecated/#volba-gso-v-tun-gso-option-in-tun).

**11**:

Viz [Akce pravidla](/configuration/route/rule_action/#udp_timeout).

**12**:

Viz [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Viz [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Pokud jsou nastaveny `up_mbps` a `down_mbps`, volba `ignore_client_bandwidth` naopak klientům zabrání používat řízení zahlcení BBR.

### 1.10.7

* Opravy a vylepšení

#### 1.11.0-beta.20

* Změna chování `ignore_client_bandwidth` v Hysteria2 **1**
* Opravy a vylepšení

**1**:

Pokud jsou nastaveny `up_mbps` a `down_mbps`, volba `ignore_client_bandwidth` naopak klientům zabrání používat řízení zahlcení BBR.

Viz [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Podpora střídání portů pro Hysteria2 **1**
* Opravy a vylepšení

**1**:

Viz [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Možnost přidávat do tras sady zahrnutých i vyloučených adres **1**
* Opravy a vylepšení

**1**:

Pokud není zapnuto `auto_redirect`, přidá se `route[_exclude]_address_set` přímo do tras TUN (odpovídá `route[_exclude]_address`).

Tato funkce **nefunguje v grafickém klientovi pro Android**, protože VpnService na Androidu nezvládá velký počet tras (DeadSystemException). Ve všech klientech pro příkazový řádek a na platformách Apple funguje bez problémů.

Viz [route_address_set](/configuration/inbound/tun/#route_address_set) a [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Nový příkaz `rule-set merge`
* Opravy a vylepšení

#### 1.11.0-beta.3

* Další volby maskování pro Hysteria2 **1**
* Opravy a vylepšení

**1**:

Viz [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Aktualizace quic-go na verzi v0.48.2
* Opravy a vylepšení

#### 1.11.0-alpha.22

* Nová volba směrování pro časový limit UDP **1**
* Opravy a vylepšení

**1**:

Viz [Akce pravidla](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Podpora UDP GSO pro WireGuard
* Adaptivní GSO **1**

**1**:

U odchozího spojení a koncového bodu WireGuard se GSO zapne automaticky, pokud je k dispozici. Viz [Odchozí spojení WireGuard](/configuration/outbound/wireguard/#gso).

U TUN byla podpora GSO odstraněna. Viz [Zastaralé funkce](/deprecated/#volba-gso-v-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Převod odchozího spojení WireGuard na koncový bod **1**
* Opravy a vylepšení

**1**:

Nový koncový bod WireGuard spojuje funkce příchozího a odchozího spojení. Původní odchozí spojení bude odstraněno v sing-box 1.13.0.

Viz [Koncový bod](/configuration/endpoint/), [Koncový bod WireGuard](/configuration/endpoint/wireguard/) a [Migrace odchozího spojení WireGuard na koncový bod](/migration/#migrace-odchozího-spojení-wireguard-na-koncový-bod-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Nová varování před zastaralými funkcemi
* Oprava zprostředkování spojení WebSocket v příchozích spojeních HTTP a mixed
* Opravy a vylepšení

#### 1.11.0-alpha.18

* Opravy a vylepšení

#### 1.11.0-alpha.16

* Nová volba DNS `cache_capacity` **1**
* Nové volby směrování `override_address` a `override_port` **2**
* Opravy a vylepšení

**1**:

Viz [DNS](/configuration/dns/#cache_capacity).

**2**:

Viz [Akce pravidla](/configuration/route/rule_action/#override_address) a [Migrace polí přepsání cíle na volby směrování](/migration/#migrace-polí-přepsání-cíle-na-volby-směrování-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Vylepšení navazování spojení přes více sítí **1**
* Opravy a vylepšení

**1**:

Nové volby umožňují pružně nastavit strategii výběru sítě.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#network_strategy), [Akce pravidla](/configuration/route/rule_action/#network_strategy) a [Směrování](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Navazování spojení přes více sítí **1**
* Opravy a vylepšení

**1**:

Funguje podobně jako strategie v aplikaci Surge.

Nové volby umožňují připojit se přes více síťových rozhraní, upřednostnit určitý typ rozhraní nebo používat výhradně tento typ a nastavit časový limit pro přechod na jiná rozhraní.

Viz [Pole pro navazování spojení](/configuration/shared/dial/#network_strategy), [Akce pravidla](/configuration/route/rule_action/#network_strategy) a [Směrování](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Opravy a vylepšení

#### 1.11.0-alpha.12

* Začlenění voleb směrování do akcí směrování **1**
* Nové položky pravidel `network_type`, `network_is_expensive` a `network_is_constrainted` **2**
* Opravy a vylepšení

**1**:

Volby směrování v akcích směrování DNS se již nepovažují za zastaralé. Viz [Akce směrování DNS](/configuration/dns/rule_action/).

V akci směrování lze nyní také nastavit `udp_disable_domain_unmapping` a `udp_connect`. Viz [Akce směrování](/configuration/route/rule_action/).

**2**:

V grafických klientech umožňují nové položky pravidel směrování rozlišit typ sítě (Wi-Fi, mobilní síť apod.), zjistit, zda je síť účtovaná podle objemu dat a zda je zapnutý režim malého objemu dat.

Viz [Pravidlo směrování](/configuration/route/rule/), [Pravidlo směrování DNS](/configuration/dns/rule/) a [Pravidlo bez akce](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Zlepšení kompatibility TUN **1**
* Opravy a vylepšení

**1**:

Při zapnutém zásobníku TUN `gvisor` není nutné navázat příchozí spojení ani tehdy, když požadavek projde směrováním, ale odchozí spojení se nepodaří navázat. V takovém případě se odešle TCP RST.

#### 1.11.0-alpha.7

* Nové akce pravidel **1**

**1**:

Nové akce pravidel nahrazují původní pole příchozích spojení a pole speciálních odchozích spojení. Lze je použít i při předběžném vyhodnocování pravidel **2**.

Viz [Pravidlo](/configuration/route/rule/), [Akce pravidla](/configuration/route/rule_action/), [Pravidlo DNS](/configuration/dns/rule/) a [Akce pravidla DNS](/configuration/dns/rule_action/).

Pokyny najdete v částech [Migrace starších speciálních odchozích spojení na akce pravidel](/migration/#migrace-starších-speciálních-odchozích-spojení-na-akce-pravidel-migrate-legacy-special-outbounds-to-rule-actions), [Migrace starších polí příchozích spojení na akce pravidel](/migration/#migrace-starších-polí-příchozích-spojení-na-akce-pravidel-migrate-legacy-inbound-fields-to-rule-actions) a [Migrace starších voleb směrování DNS na akce pravidel](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Funguje podobně jako předběžné vyhodnocování pravidel v aplikaci Surge.

Nové akce pravidel konkrétně umožňují odmítnout spojení ještě před jeho navázáním. U spojení TCP se odešle TCP RST, u paketů UDP zpráva ICMP o nedostupnosti portu. Zlepšuje se tím kompatibilita TUN.

Viz [Akce pravidla](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Aktualizace quic-go na verzi v0.48.1
* Oprava nastavení brány pro TUN
* Opravy a vylepšení

#### 1.11.0-alpha.2

* Nová varování při použití zastaralých funkcí
* Opravy a vylepšení

#### 1.11.0-alpha.1

* Aktualizace quic-go na verzi v0.48.0
* Opravy a vylepšení

### 1.10.1

* Opravy a vylepšení

### 1.10.0

Důležité změny od verze 1.9

* Nové automatické přesměrování **1**
* Podpora AdGuard DNS Filter **2**
* Sloučení polí adres TUN **3**
* Nové možnosti přizpůsobení `auto-route` a `auto-redirect` **4**
* Ukončení podpory go1.18 a go1.19 **5**
* Podpora koncových čárek v konfiguraci JSON
* Vylepšení rozpoznávání protokolů **6**
* Nový typ sady pravidel `inline` **7**
* Nové volby řízení přístupu ke Clash API **8**
* Nová položka `rule_set_ip_cidr_accept_empty` v pravidlech DNS pro filtrování adres **9**
* Podpora automatického opětovného načítání místních sad pravidel
* Úprava způsobu použití fsnotify **10**
* Podpora IP adres v příkazu `rule-set match`
* Nový příkaz `rule-set decompile`
* Nová položka pravidel `process_path_regex`
* Aktualizace uTLS na verzi v1.6.7 **11**
* Optimalizace využití paměti sadami pravidel **12**

**1**:

Nová funkce automatického přesměrování umožňuje rozhraní TUN automaticky nastavit přesměrování spojení a zvýšit tak výkon proxy.

Při zapnutém automatickém přesměrování umožňují nové volby sad adres pro směrování automaticky přenést do firewallu pravidla pro cílové IP adresy v zápisu CIDR ze zadané sady pravidel.

Podle nastavení provoz směřující k uvedeným nebo naopak neuvedeným cílům obejde trasy sing-box. Zvýší se tím výkon, například díky zachování hardwarového zpracování přímého provozu na směrovači.

Viz [TUN](/configuration/inbound/tun).

**2**:

Nová funkce umožňuje používat v sing-box seznamy AdGuard DNS Filter bez AdGuard Home.

Viz [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Viz [Migrace](/migration/#sloučení-polí-adres-tun-tun-address-fields-are-merged).

**4**:

Viz [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) a [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.10.0 potřeba alespoň Go 1.20.

**6**:

Přibyla podpora rozpoznávání protokolů BitTorrent, DTLS, RDP a SSH.

Při rozpoznávání QUIC lze nyní správně získat jméno serveru z požadavků Chromia a určit běžné klienty QUIC včetně Chromia, Safari, Firefoxu a quic-go (včetně uquic vydávajícího se za Chrome).

**7**:

Nový typ [sady pravidel](/configuration/rule-set/) inline, který je zároveň výchozí, umožňuje zapisovat pravidla bez akce přímo do konfigurace bez vytváření souboru se sadou pravidel.

**8**:

Nové volby řízení přístupu umožňují povolit ovládacím panelům Clash přístup ke Clash API v místní síti. Zároveň můžete ručně omezit přístup k API jen na vybrané weby.

Viz [Clash API](/configuration/experimental/clash-api/).

**9**:

Viz [Pravidlo DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box nyní správně používá fsnotify a nepřestane sledovat cílový soubor, pokud je smazán nebo znovu vytvořen přejmenováním (např. příkazem `mv`).

Změna se týká všech voleb cest, které podporují opětovné načtení, včetně `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` a `rule_set.path`.

**11**:

Některé starší otisky Chromu byly odstraněny. Místo nich se použije otisk chrome. Viz [uTLS](/configuration/shared/tls#utls).

**12**:

Viz [Zdrojový formát](/configuration/rule-set/source-format/#version).

### 1.9.7

* Opravy a vylepšení

#### 1.10.0-beta.11

* Aktualizace uTLS na verzi v1.6.7 **1**

**1**:

Některé starší otisky Chromu byly odstraněny. Místo nich se použije otisk chrome. Viz [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Nová položka pravidel `process_path_regex`
* Opravy a vylepšení

_Samostatné verze sing-box pro macOS (>=1.9.5/<1.10.0-beta.11) nyní selhávají bez chybové zprávy. Aby je bylo možné spustit, musíte systémovému rozšíření ručně udělit oprávnění **Úplný přístup k disku**. Příčinou je pravděpodobně změna bezpečnostních zásad společnosti Apple. V budoucích verzích na to uživatele upozorníme._

### 1.9.6

* Opravy a vylepšení

### 1.9.5

* Aktualizace quic-go na verzi v0.47.0
* Oprava chybějícího překladu domén při přímém navazování spojení
* Oprava chyby, kvůli které načtení prázdné mezipaměti DNS nevracelo chybu
* Oprava sestavení s go1.23
* Oprava rozpoznávání protokolu v datovém proudu
* Oprava chybného přesměrování v clash-api
* Oprava úniku kanálu událostí WireGuardu
* Oprava ztráty časových limitů čtení u spojení v mezipaměti
* Oprava výběru odpojeného rozhraní jako výchozího ve Windows
* Aktualizace identifikátorů aplikací (Bundle Identifier) klientů pro platformy Apple **1**

**1**:

Viz [Migrace](/migration/#změny-bundle-identifier-v-klientech-pro-platformy-apple-bundle-identifier-updates-in-apple-platform-clients).

Stále pracujeme na návratu všech aplikací sing-box do App Storu. Hotovo by mělo být do týdne. SFI je už v App Storu k dispozici a ostatní aplikace jsou dostupné na TestFlightu.

#### 1.10.0-beta.8

* Opravy a vylepšení

_S pomocí jednoho z uživatelů internetu pracujeme na návratu aplikací sing-box do App Storu. Hotovo by mělo být do měsíce. TestFlight je už k dispozici._

#### 1.10.0-beta.7

* Aktualizace quic-go na verzi v0.47.0
* Opravy a vylepšení

#### 1.10.0-beta.6

* Rozpoznávání protokolu RDP
* Opravy a vylepšení

#### 1.10.0-beta.5

* Podpora PNA v [Clash API](/configuration/experimental/clash-api/)
* Opravy a vylepšení

#### 1.10.0-beta.3

* Rozpoznávání protokolu SSH
* Opravy a vylepšení

#### 1.10.0-beta.2

* Sestavení pomocí go1.23
* Opravy a vylepšení

### 1.9.4

* Aktualizace quic-go na verzi v0.46.0
* Aktualizace řízení zahlcení BBR v Hysteria2
* Filtrování parametrů ipv4hint a ipv6hint v záznamech HTTPS podle strategie překladu domén
* Oprava pádu při použití pravidel pro procesy na Androidu
* Oprava pravidel filtrování adres, která přijímala i dotazy na jiné údaje než IP adresy
* Oprava UDP serveru pro víceuživatelská příchozí spojení Shadowsocks AEAD
* Oprava výchozího seznamu protokolů ALPN pro přenos V2Ray QUIC
* Oprava výchozí koncové hodnoty ve volbách rozsahu portů
* Oprava obnovení přenosů V2Ray
* Oprava pádu způsobeného vygenerováním duplicitních klíčů pro `domain_suffix` v sadě pravidel
* Oprava úniku spojení UDP při rozpoznávání protokolu
* Opravy a vylepšení

_Kvůli problémům s naším vývojářským účtem Apple dočasně nelze stahovat ani aktualizovat aplikace sing-box pro platformy Apple. Pokud je vaše společnost nebo organizace ochotna pomoci nám s návratem do App Storu, [kontaktujte nás](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Aktualizace quic-go na verzi v0.46.0
* Opravy a vylepšení

#### 1.10.0-alpha.25

* Podpora AdGuard DNS Filter **1**

**1**:

Nová funkce umožňuje používat v sing-box seznamy AdGuard DNS Filter bez AdGuard Home.

Viz [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Podpora Chromia při rozpoznávání QUIC
* Podpora rozpoznávání typu klienta QUIC **1**
* Opravy a vylepšení

**1**:

Při rozpoznávání QUIC lze nyní správně získat jméno serveru z požadavků Chromia a určit běžné klienty QUIC včetně Chromia, Safari, Firefoxu a quic-go (včetně uquic vydávajícího se za Chrome).

Viz [Rozpoznávání protokolů](/configuration/route/sniff/) a [Pravidlo směrování](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimalizace využití paměti sadami pravidel **1**
* Opravy a vylepšení

**1**:

Viz [Zdrojový formát](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Rozpoznávání protokolu DTLS
* Opravy a vylepšení

#### 1.10.0-alpha.19

* Nový příkaz `rule-set decompile`
* Podpora IP adres v příkazu `rule-set match`
* Opravy a vylepšení

#### 1.10.0-alpha.18

* Nový typ sady pravidel `inline` **1**
* Podpora automatického opětovného načítání místních sad pravidel
* Úprava způsobu použití fsnotify **2**
* Opravy a vylepšení

**1**:

Nový typ [sady pravidel](/configuration/rule-set/) inline, který je zároveň výchozí, umožňuje zapisovat pravidla bez akce přímo do konfigurace bez vytváření souboru se sadou pravidel.

**2**:

sing-box nyní správně používá fsnotify a nepřestane sledovat cílový soubor, pokud je smazán nebo znovu vytvořen přejmenováním (např. příkazem `mv`).

Změna se týká všech voleb cest, které podporují opětovné načtení, včetně `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` a `rule_set.path`.

#### 1.10.0-alpha.17

* Několik poněkud chaotických změn **1**
* Přejmenování položek pravidel `rule_set_ipcidr_match_source` **2**
* Nová položka `rule_set_ip_cidr_accept_empty` v pravidlech DNS pro filtrování adres **3**
* Aktualizace quic-go na verzi v0.45.1
* Opravy a vylepšení

**1**:

Něco možná přestalo fungovat. Hlaste nám prosím všechny problémy s touto verzí.

**2**:

Položky `rule_set_ipcidr_match_source` v pravidlech směrování a DNS se nově jmenují `rule_set_ip_cidr_match_source`. Původní název bude odstraněn v sing-box 1.11.0.

**3**:

Viz [Pravidlo DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Nové možnosti přizpůsobení `auto-route` a `auto-redirect` **1**
* Opravy a vylepšení

**1**:

Viz [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) a [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Sloučení polí adres TUN **1**
* Podpora sad adres pro směrování při automatickém přesměrování **2**

**1**:

Viz [Migrace](/migration/#sloučení-polí-adres-tun-tun-address-fields-are-merged).

**2**:

Nová funkce umožní automaticky nastavit ve firewallu pravidla pro cílové IP adresy v zápisu CIDR ze zadaných sad pravidel.

Podle nastavení provoz směřující k uvedeným nebo naopak neuvedeným cílům obejde trasy sing-box. Zvýší se tím výkon, například díky zachování hardwarového zpracování přímého provozu na směrovači.

Viz [route_address_set](/configuration/inbound/tun/#route_address_set) a [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Oprava nesprávného nastavení řetězce forward v nftables při automatickém přesměrování
* Opravy a vylepšení

### 1.9.3

* Opravy a vylepšení

#### 1.10.0-alpha.10

* Opravy a vylepšení

### 1.9.2

* Opravy a vylepšení

#### 1.10.0-alpha.8

* Ukončení podpory go1.18 a go1.19 **1**
* Aktualizace quic-go na verzi v0.45.0
* Aktualizace řízení zahlcení BBR v Hysteria2
* Opravy a vylepšení

**1**:

Kvůli obtížné údržbě je ke kompilaci sing-box 1.10.0 potřeba alespoň Go 1.20.

### 1.9.1

* Opravy a vylepšení

#### 1.10.0-alpha.7

* Opravy a vylepšení

#### 1.10.0-alpha.5

* Vylepšení automatického přesměrování **1**

**1**:

Přibyla podpora nftables a zachytávání dotazů DNS.

Příchozí spojení TUN s `auto_route` a `auto_redirect` nyní fungují na směrovačích podle očekávání **bez jakéhokoli zásahu**.

#### 1.10.0-alpha.4

* Oprava automatického přesměrování **1**
* Vylepšení automatického směrování na Linuxu **2**

**1**:

Příchozí spojení TUN s `auto_route` a `auto_redirect` nyní fungují na směrovačích podle očekávání.

**2**:

Příchozí spojení TUN s `auto_route` a `strict_route` nyní fungují na směrovačích a serverech podle očekávání. Je však třeba upravit způsob použití [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Přesun automatického přesměrování do TUN **1**
* Opravy a vylepšení

**1**:

Přibyla podpora Linuxu.

Viz [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Podpora koncových čárek v konfiguraci JSON
* Jednoduché automatické přesměrování pro Android **1**
* Rozpoznávání protokolu BitTorrent **2**

**1**:

V klientovi sing-box pro Android nyní můžete používat příchozí spojení redirect. Přesměrování TCP přes IPv4 se nastaví automaticky pomocí su.

Snad to zmírní příznaky u některých lidí s obsedantně-kompulzivní poruchou, kteří se domnívají, že redirect dokáže oproti systémové HTTP proxy výrazně šetřit energii.

Viz [Redirect](/configuration/inbound/redirect/).

**2**:

Viz [Rozpoznávání protokolů](/configuration/route/sniff/).

### 1.9.0

* Opravy a vylepšení

Důležité změny od verze 1.8

* Změna chování `domain_suffix` **1**
* Změna formátu `process_path` ve Windows **2**
* Nové položky pravidel DNS pro filtrování adres **3**
* Podpora voleb DNS `client-subnet` **4**
* Podpora ukládání odmítnutých odpovědí DNS do mezipaměti **5**
* Nové volby `bypass_domain` a `search_domain` pro systémovou HTTP proxy **6**
* Doplnění chybějící položky `rule_set_ipcidr_match_source` v pravidlech DNS **7**
* Zpracování událostí napájení ve Windows
* Při vypnuté volbě `dns.independent_cache` se mezipaměť přenosu DNS fake-ip vždy vypne
* Vylepšení zkracování odpovědí DNS
* Aktualizace protokolu Hysteria
* Aktualizace quic-go na verzi v0.43.1
* Aktualizace gVisor na verzi 20240422.0
* Omezení dopadů útoků TunnelVision **8**

**1**:

Viz [Migrace](/migration/#změna-chování-domain_suffix-domain_suffix-behavior-update).

**2**:

Viz [Migrace](/migration/#změna-formátu-process_path-ve-windows-process_path-format-update-on-windows).

**3**:

Nová funkce DNS umožňuje přesněji určit, u kterých čínských webů se má pomocí **úniků DNS** obejít proxy. Při použití této metody nepoužívejte nešifrované místní DNS.

Viz [Původní pole filtru adres](/configuration/dns/rule#starší-pole-filtrování-adres-legacy-address-filter-fields).

Aktualizovali jsme [příklad konfigurace klienta](/manual/proxy/client#obcházení-provozu-pro-uživatele-z-číny-traffic-bypass-usage-for-chinese-users).

**4**:

Viz [DNS](/configuration/dns), [DNS server](/configuration/dns/server) a [Pravidla DNS](/configuration/dns/rule).

Díky této funkci už v případě popsaném ve verzi `alpha.1` nedochází k úniku dotazů DNS. Aktualizovali jsme proto [příklad konfigurace klienta](/manual/proxy/client#obcházení-provozu-pro-uživatele-z-číny-traffic-bypass-usage-for-chinese-users).

**5**:

Nová funkce umožňuje ukládat výsledky kontroly [původních polí filtru adres](/configuration/dns/rule/#starší-pole-filtrování-adres-legacy-address-filter-fields) do mezipaměti až do vypršení jejich platnosti.

**6**:

Viz příchozí spojení [TUN](/configuration/inbound/tun).

**7**:

Viz [Pravidlo DNS](/configuration/dns/rule/).

**8**:

Viz [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Opravy a vylepšení

#### 1.9.0-rc.20

* Upřednostnění `*_route_address` při automatickém směrování na Linuxu
* Oprava `*_route_address` při automatickém směrování na platformě Darwin

#### 1.8.14

* Oprava pádu v Hysteria2
* Opravy a vylepšení

#### 1.9.0-rc.18

* Podpora vlastní předpony ve volbách podsítě klienta EDNS0
* Oprava pádu Hysteria2
* Oprava poškození dat `store_rdrc`
* Aktualizace quic-go na verzi v0.43.1
* Opravy a vylepšení

#### 1.9.0-rc.16

* Omezení dopadů útoků TunnelVision **1**
* Opravy a vylepšení

**1**:

Viz [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Opravy a vylepšení

#### 1.8.13

* Oprava mapování fake-ip
* Opravy a vylepšení

#### 1.9.0-rc.14

* Opravy a vylepšení

#### 1.9.0-rc.13

* Aktualizace protokolu Hysteria
* Aktualizace quic-go na verzi v0.43.0
* Aktualizace gVisor na verzi 20240422.0
* Opravy a vylepšení

#### 1.8.12

* Nyní máme oficiální repozitáře APT a DNF **1**
* Oprava MTU paketů u protokolů založených na QUIC
* Opravy a vylepšení

**1**:

Zahrnují stabilní i beta verze. Viz <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Opravy a vylepšení

#### 1.8.11

* Opravy a vylepšení

#### 1.8.10

* Opravy a vylepšení

#### 1.9.0-beta.17

* Aktualizace `quic-go` na verzi v0.42.0
* Opravy a vylepšení

#### 1.9.0-beta.16

* Opravy a vylepšení

_Apple nám dočasně zablokoval distribuci přes TestFlight (možná kvůli příliš mnoha beta verzím). Momentálně se nemůžete zapojit do testování ani nainstalovat či aktualizovat beta verzi aplikace sing-box. Prosíme o trpělivost, než se záležitost vyřeší._

#### 1.9.0-beta.14

* Aktualizace gVisor na verzi 20240212.0-65-g71212d503
* Opravy a vylepšení

#### 1.8.9

* Opravy a vylepšení

#### 1.8.8

* Opravy a vylepšení

#### 1.9.0-beta.7

* Opravy a vylepšení

#### 1.9.0-beta.6

* Oprava položek pravidel DNS pro filtrování adres **1**
* Oprava nesprávných dat v odpovědích odchozího spojení DNS
* Opravy a vylepšení

**1**:

Opravili jsme chybu, kvůli které bylo za určitých okolností nesprávně odmítnuto pravidlo DNS pro filtrování adres. Pokud jste pro ukládání výsledků zapnuli `store_rdrc`, zvažte vymazání souboru mezipaměti.

#### 1.8.7

* Opravy a vylepšení

#### 1.9.0-alpha.15

* Opravy a vylepšení

#### 1.9.0-alpha.14

* Vylepšení zkracování odpovědí DNS
* Opravy a vylepšení

#### 1.9.0-alpha.13

* Opravy a vylepšení

#### 1.8.6

* Opravy a vylepšení

#### 1.9.0-alpha.12

* Zpracování událostí napájení ve Windows
* Při vypnuté volbě `dns.independent_cache` se mezipaměť přenosu DNS fake-ip vždy vypne
* Opravy a vylepšení

#### 1.9.0-alpha.11

* Doplnění chybějící položky `rule_set_ipcidr_match_source` v pravidlech DNS **1**
* Opravy a vylepšení

**1**:

Viz [Pravidlo DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Nové volby `bypass_domain` a `search_domain` pro systémovou HTTP proxy **1**
* Opravy a vylepšení

**1**:

Viz příchozí spojení [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Podpora ukládání odmítnutých odpovědí DNS do mezipaměti **1**
* Opravy a vylepšení

**1**:

Nová funkce umožňuje ukládat výsledky kontroly [původních polí filtru adres](/configuration/dns/rule/#starší-pole-filtrování-adres-legacy-address-filter-fields) do mezipaměti až do vypršení jejich platnosti.

#### 1.9.0-alpha.7

* Aktualizace gVisor na verzi 20240206.0
* Opravy a vylepšení

#### 1.9.0-alpha.6

* Opravy a vylepšení

#### 1.9.0-alpha.3

* Aktualizace `quic-go` na verzi v0.41.0
* Opravy a vylepšení

#### 1.9.0-alpha.2

* Podpora voleb DNS `client-subnet` **1**
* Opravy a vylepšení

**1**:

Viz [DNS](/configuration/dns), [DNS server](/configuration/dns/server) a [Pravidla DNS](/configuration/dns/rule).

Díky této funkci už v případě popsaném ve verzi `alpha.1` nedochází k úniku dotazů DNS. Aktualizovali jsme proto [příklad konfigurace klienta](/manual/proxy/client#obcházení-provozu-pro-uživatele-z-číny-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Změna chování `domain_suffix` **1**
* Změna formátu `process_path` ve Windows **2**
* Nové položky pravidel DNS pro filtrování adres **3**

**1**:

Viz [Migrace](/migration/#změna-chování-domain_suffix-domain_suffix-behavior-update).

**2**:

Viz [Migrace](/migration/#změna-formátu-process_path-ve-windows-process_path-format-update-on-windows).

**3**:

Nová funkce DNS umožňuje přesněji určit, u kterých čínských webů se má pomocí **úniků DNS** obejít proxy. Při použití této metody nepoužívejte nešifrované místní DNS.

Viz [Původní pole filtru adres](/configuration/dns/rule#starší-pole-filtrování-adres-legacy-address-filter-fields).

Aktualizovali jsme [příklad konfigurace klienta](/manual/proxy/client#obcházení-provozu-pro-uživatele-z-číny-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Opravy a vylepšení

#### 1.8.4

* Opravy a vylepšení

#### 1.8.2

* Opravy a vylepšení

#### 1.8.1

* Opravy a vylepšení

### 1.8.0

* Opravy a vylepšení

Důležité změny od verze 1.7

* Migrace souboru mezipaměti z Clash API do samostatných voleb **1**
* Představujeme [sady pravidel](/configuration/rule-set/) **2**
* Nové příkazy `sing-box geoip`, `sing-box geosite` a `sing-box rule-set` **3**
* Podpora vnořených logických pravidel **4**
* Samostatná pravidla `source_ip_is_private` a `ip_is_private` **5**
* Doplnění kontextu do hlášení chyb při dekódování JSON **6**
* Odmítání interních dotazů fake-ip **7**
* Podpora GSO pro TUN a systémové rozhraní WireGuard **8**
* Nová volba `idle_timeout` pro odchozí spojení URLTest **9**
* Jednoduchá detekce zpětné smyčky
* Optimalizace využití paměti nečinnými spojeními
* Aktualizace uTLS na verzi 1.5.4 **10**
* Aktualizace závislostí **11**

**1**:

Viz [Soubor mezipaměti](/configuration/experimental/cache-file/) a [Migrace](/migration/#migrace-souboru-mezipaměti-z-clash-api-do-samostatných-voleb-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Sada pravidel je samostatná kolekce pravidel, kterou lze pro zvýšení výkonu zkompilovat do binární podoby. Oproti původním zdrojům GeoIP a Geosite může zahrnovat více typů pravidel, rychleji se načítá, zabírá méně paměti a může se automaticky aktualizovat.

Viz [Směrování#rule_set](/configuration/route/#rule_set), [Pravidlo směrování](/configuration/route/rule/), [Pravidlo DNS](/configuration/dns/rule/), [Sada pravidel](/configuration/rule-set/), [Zdrojový formát](/configuration/rule-set/source-format/) a [Pravidlo bez akce](/configuration/rule-set/headless-rule/).

Pokyny k migraci zdrojů GEO najdete v částech [Migrace GeoIP na sady pravidel](/migration/#migrace-geoip-na-sady-pravidel-migrate-geoip-to-rule-sets) a [Migrace Geosite na sady pravidel](/migration/#migrace-geosite-na-sady-pravidel-migrate-geosite-to-rule-sets).

**3**:

Nové příkazy slouží ke správě zdrojů GeoIP, Geosite a sad pravidel a pomohou vám převést zdroje GEO na sady pravidel.

**4**:

Do logických pravidel v pravidlech směrování, pravidlech DNS a nových pravidlech bez akce lze nyní vnořovat další logická pravidla.

**5**:

Země `private` v GeoIP nikdy neexistovala. Její funkci ve skutečnosti zajišťoval přímo V2Ray. Protože je GeoIP zastaralé, vyčlenili jsme ji do samostatného pravidla. Viz [Migrace](/migration/#migrace-geoip-na-sady-pravidel-migrate-geoip-to-rule-sets).

**6**:

Chybová hlášení při zpracování JSON nyní obsahují cestu k aktuálnímu klíči. Změna se projeví pouze při kompilaci pomocí Go 1.21 nebo novějšího.

**7**:

Všechny interní dotazy DNS nyní přeskakují pravidla DNS, u nichž je `server` typu `fakeip`. Výchozí DNS server už nemůže být typu `fakeip`.

Cílem této změny je záměrně znemožnit nesprávné použití. Za běžných okolností nemusíte nic dělat.

**8**:

Viz příchozí spojení [TUN](/configuration/inbound/tun/) a odchozí spojení [WireGuard](/configuration/outbound/wireguard/).

**9**:

Po určité době nečinnosti URLTest se pravidelné měření latence pozastaví.

**10**:

Přibylo několik nových [otisků](/configuration/shared/tls#utls). Od tohoto vydání navíc uTLS vyžaduje alespoň Go 1.20.

**11**:

Aktualizace `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` a `wireguard-go` na nejnovější verze, `quic-go` na `0.40.1` a `gvisor` na `20231204.0`

#### 1.8.0-rc.11

* Opravy a vylepšení

#### 1.7.8

* Opravy a vylepšení

#### 1.8.0-rc.10

* Opravy a vylepšení

#### 1.7.7

* Oprava ověřování `path` u přenosu V2Ray **1**
* Opravy a vylepšení

**1**:

Viz [Přenos V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Opravy a vylepšení

#### 1.8.0-rc.3

* Oprava ověřování `path` u přenosu V2Ray **1**
* Opravy a vylepšení

**1**:

Viz [Přenos V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Opravy a vylepšení

#### 1.8.0-rc.1

* Opravy a vylepšení

#### 1.8.0-beta.9

* Jednoduchá detekce zpětné smyčky
* Opravy a vylepšení

#### 1.7.5

* Opravy a vylepšení

#### 1.8.0-alpha.17

* Podpora GSO pro TUN a systémové rozhraní WireGuard **1**
* Aktualizace uTLS na verzi 1.5.4 **2**
* Aktualizace závislostí **3**
* Opravy a vylepšení

**1**:

Viz příchozí spojení [TUN](/configuration/inbound/tun/) a odchozí spojení [WireGuard](/configuration/outbound/wireguard/).

**2**:

Přibylo několik nových [otisků](/configuration/shared/tls#utls). Od tohoto vydání navíc uTLS vyžaduje alespoň Go 1.20.

**3**:

Aktualizace `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` a `wireguard-go` na nejnovější verze a `gvisor` na `20231204.0`

Možná něco přestane fungovat. Hodně štěstí!

#### 1.7.4

* Opravy a vylepšení

_Kvůli dlouhé čekací době už s vydáním této verze nečekáme na schválení v App Storu společnosti Apple. Aktualizace pro platformy Apple se proto opozdí._

#### 1.8.0-alpha.16

* Opravy a vylepšení

#### 1.8.0-alpha.15

* Několik poněkud chaotických změn **1**
* Opravy a vylepšení

**1**:

Cílem je optimalizovat využití paměti nečinnými spojeními. Změna se může projevit u následujících protokolů.

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Proxy server HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexování | ✗ | ✓ |
| Samotné TLS (Trojan/VLESS bez dalších dílčích protokolů) | ✓ | /                |
| Ostatní protokoly | ✗ | ✗ |

Zároveň může přestat fungovat cokoli z dosavadních funkcí. Hlaste nám prosím všechny problémy s touto verzí.

#### 1.8.0-alpha.13

* Opravy a vylepšení

#### 1.8.0-alpha.10

* Nová volba `idle_timeout` pro odchozí spojení URLTest **1**
* Opravy a vylepšení

**1**:

Po určité době nečinnosti URLTest se pravidelné měření latence pozastaví.

#### 1.7.2

* Opravy a vylepšení

#### 1.8.0-alpha.8

* Doplnění kontextu do hlášení chyb při dekódování JSON **1**
* Odmítání interních dotazů fake-ip **2**
* Opravy a vylepšení

**1**:

Chybová hlášení při zpracování JSON nyní obsahují cestu k aktuálnímu klíči. Změna se projeví pouze při kompilaci pomocí Go 1.21 nebo novějšího.

**2**:

Všechny interní dotazy DNS nyní přeskakují pravidla DNS, u nichž je `server` typu `fakeip`. Výchozí DNS server už nemůže být typu `fakeip`.

Cílem této změny je záměrně znemožnit nesprávné použití. Za běžných okolností nemusíte nic dělat.

#### 1.8.0-alpha.7

* Opravy a vylepšení

#### 1.7.1

* Opravy a vylepšení

#### 1.8.0-alpha.6

* Oprava logiky vyhodnocování sad pravidel **1**
* Opravy a vylepšení

**1**:

Pravidla v položce `rule_set` lze nyní z logického hlediska považovat za sloučená s pravidlem, které sady pravidel používá. Už se tedy vždy neuplatňuje striktní logika AND.

#### 1.8.0-alpha.5

* Paralelní inicializace sad pravidel
* Samostatná pravidla `source_ip_is_private` a `ip_is_private` **1**

**1**:

Země `private` v GeoIP nikdy neexistovala. Její funkci ve skutečnosti zajišťoval přímo V2Ray. Protože je GeoIP zastaralé, vyčlenili jsme ji do samostatného pravidla. Viz [Migrace](/migration/#migrace-geoip-na-sady-pravidel-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Migrace souboru mezipaměti z Clash API do samostatných voleb **1**
* Představujeme [sady pravidel](/configuration/rule-set/) **2**
* Nové příkazy `sing-box geoip`, `sing-box geosite` a `sing-box rule-set` **3**
* Podpora vnořených logických pravidel **4**

**1**:

Viz [Soubor mezipaměti](/configuration/experimental/cache-file/) a [Migrace](/migration/#migrace-souboru-mezipaměti-z-clash-api-do-samostatných-voleb-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Sada pravidel je samostatná kolekce pravidel, kterou lze pro zvýšení výkonu zkompilovat do binární podoby. Oproti původním zdrojům GeoIP a Geosite může zahrnovat více typů pravidel, rychleji se načítá, zabírá méně paměti a může se automaticky aktualizovat.

Viz [Směrování#rule_set](/configuration/route/#rule_set), [Pravidlo směrování](/configuration/route/rule/), [Pravidlo DNS](/configuration/dns/rule/), [Sada pravidel](/configuration/rule-set/), [Zdrojový formát](/configuration/rule-set/source-format/) a [Pravidlo bez akce](/configuration/rule-set/headless-rule/).

Pokyny k migraci zdrojů GEO najdete v částech [Migrace GeoIP na sady pravidel](/migration/#migrace-geoip-na-sady-pravidel-migrate-geoip-to-rule-sets) a [Migrace Geosite na sady pravidel](/migration/#migrace-geosite-na-sady-pravidel-migrate-geosite-to-rule-sets).

**3**:

Nové příkazy slouží ke správě zdrojů GeoIP, Geosite a sad pravidel a pomohou vám převést zdroje GEO na sady pravidel.

**4**:

Do logických pravidel v pravidlech směrování, pravidlech DNS a nových pravidlech bez akce lze nyní vnořovat další logická pravidla.

### 1.7.0

* Opravy a vylepšení

Důležité změny od verze 1.6

* Podpora [vyloučení tras](/configuration/inbound/tun/) pro příchozí spojení TUN
* Nová [volba naslouchání pro příchozí spojení](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Podpora [přenosu V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Přesun serverů pro multiplexování a UoT do příchozích spojení **3**
* Podpora TCP Brutal pro multiplexování **4**
* Nová pravidla směrování a DNS `wifi_ssid` a `wifi_bssid` **5**
* Aktualizace quic-go na verzi v0.40.0
* Aktualizace gVisor na verzi 20231113.0

**1**:

Pokud tuto volbu zapnete, v odpovědích na požadavky UDP proxy určené doméně se místo namapované domény odešle původní adresa paketu.

Tato volba zajišťuje kompatibilitu s klienty, kteří nepodporují příjem UDP paketů s doménovými adresami, například se Surge.

**2**:

Zavedeno ve V2Ray 5.10.0.

Nový přenos HTTPUpgrade má vyšší výkon než WebSocket a lépe se hodí ke zneužívání CDN.

**3**:

Od verze 1.7.0 už není podpora multiplexování ve výchozím nastavení zapnutá. Musíte ji výslovně zapnout ve volbách příchozího spojení.

**4**

Jde o algoritmus řízení zahlcení Brutal z protokolu Hysteria upravený pro TCP. Na linuxový server je nutné nainstalovat modul jádra. Podrobnosti najdete v části [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Podporováno pouze v grafických klientech pro Android a platformy Apple.

#### 1.7.0-rc.3

* Opravy a vylepšení

#### 1.6.7

* Nové tlačítko pro odinstalaci systémového rozšíření v samostatném grafickém klientovi pro macOS
* Doplnění chybějícího kontextu uživatele pro UDP u příchozích spojení TUIC a Hysteria2
* Opravy a vylepšení

#### 1.7.0-rc.2

* Doplnění chybějícího kontextu uživatele pro UDP u příchozích spojení TUIC a Hysteria2
* Nové tlačítko pro odinstalaci systémového rozšíření v samostatném grafickém klientovi pro macOS

#### 1.6.6

* Opravy a vylepšení

#### 1.7.0-rc.1

* Opravy a vylepšení

#### 1.7.0-beta.5

* Aktualizace gVisor na verzi 20231113.0
* Opravy a vylepšení

#### 1.7.0-beta.4

* Nová pravidla směrování a DNS `wifi_ssid` a `wifi_bssid` **1**
* Opravy a vylepšení

**1**:

Podporováno pouze v grafických klientech pro Android a platformy Apple.

#### 1.7.0-beta.3

* Oprava nesprávného přenastavení nulové hodnoty TTL
* Opravy a vylepšení

#### 1.6.5

* Oprava pádu při neúspěšném ověření příchozího spojení TUIC
* Opravy a vylepšení

#### 1.7.0-beta.2

* Oprava pádu při neúspěšném ověření příchozího spojení TUIC
* Aktualizace quic-go na verzi v0.40.0
* Opravy a vylepšení

#### 1.6.4

* Opravy a vylepšení

#### 1.7.0-beta.1

* Opravy a vylepšení

#### 1.6.3

* Oprava automatické aktualizace profilů na iOS a Androidu
* Opravy a vylepšení

#### 1.7.0-alpha.11

* Oprava automatické aktualizace profilů na iOS a Androidu
* Opravy a vylepšení

#### 1.7.0-alpha.10

* Oprava nefunkčnosti tcp-brutal s TLS
* Oprava chyby, která v některých případech bránila ukončení klienta pro Android
* Opravy a vylepšení

#### 1.6.2

* Opravy a vylepšení

#### 1.6.1

* Náš [klient pro Android](/clients/android/) je nyní dostupný v obchodě Google Play ▶️
* Opravy a vylepšení

#### 1.7.0-alpha.6

* Opravy a vylepšení

#### 1.7.0-alpha.4

* Přesun serverů pro multiplexování a UoT do příchozích spojení **1**
* Podpora TCP Brutal pro multiplexování **2**

**1**:

Od verze 1.7.0 už není podpora multiplexování ve výchozím nastavení zapnutá. Musíte ji výslovně zapnout ve volbách příchozího spojení.

**2**

Jde o algoritmus řízení zahlcení Brutal z protokolu Hysteria upravený pro TCP. Na linuxový server je nutné nainstalovat modul jádra. Podrobnosti najdete v části [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Podpora [přenosu V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Opravy a vylepšení

**1**:

Zavedeno ve V2Ray 5.10.0.

Nový přenos HTTPUpgrade má vyšší výkon než WebSocket a lépe se hodí ke zneužívání CDN.

### 1.6.0

* Opravy a vylepšení

Důležité změny od verze 1.5

* Náš [klient pro Apple tvOS](/clients/apple/) je nyní dostupný v App Storu 🍎
* Aktualizace řízení zahlcení BBR pro TUIC a Hysteria2 **1**
* Aktualizace řízení zahlcení Brutal pro Hysteria2
* Nová volba `brutal_debug` pro Hysteria2
* Aktualizace původního protokolu Hysteria **2**
* Nový příkaz pro vygenerování páru klíčů pro certifikát TLS podepsaný sám sebou
* Odstranění [zastaralých funkcí](/deprecated/) podle dohody

**1**:

Žádná ze stávajících implementací řízení zahlcení BBR v Go neprošla kontrolou kódu ani jednotkovými testy. Tato aktualizace má odstranit nedostatky původní implementace při vícenásobném odesílání a může přinést nové problémy.

**2**

Po konzultaci s původním autorem jsme upravili parametry řízení zahlcení Brutal a protokolu QUIC u staršího protokolu (Hysteria 1) tak, aby odpovídaly Hysteria 2

#### 1.7.0-alpha.2

* Oprava chyb zavedených ve verzi 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Podpora [vyloučení tras](/configuration/inbound/tun/) pro příchozí spojení TUN
* Nová [volba naslouchání pro příchozí spojení](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Opravy a vylepšení

**1**:

Pokud tuto volbu zapnete, v odpovědích na požadavky UDP proxy určené doméně se místo namapované domény odešle původní adresa paketu.

Tato volba zajišťuje kompatibilitu s klienty, kteří nepodporují příjem UDP paketů s doménovými adresami, například se Surge.

#### 1.5.5

* Oprava `auto_route` pro IPv6 na Linuxu **1**
* Nová sestavení pro starší verze Windows a macOS **2**
* Opravy a vylepšení

**1**:

Při zapnuté volbě `auto_route` a vypnuté volbě `strict_route` je nyní zařízení dostupné z vnějších IPv6 adres.

**2**:

K sestavení slouží Go 1.20, poslední verze, která funguje na Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra a macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Opravy a vylepšení

#### 1.6.0-rc.1

* Nová sestavení pro starší verze Windows a macOS **1**
* Opravy a vylepšení

**1**:

K sestavení slouží Go 1.20, poslední verze, která funguje na Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra a macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Oprava `auto_route` pro IPv6 na Linuxu **1**
* Opravy a vylepšení

**1**:

Při zapnuté volbě `auto_route` a vypnuté volbě `strict_route` je nyní zařízení dostupné z vnějších IPv6 adres.

#### 1.5.4

* Oprava pádu mezipaměti Clash na zařízeních arm32
* Opravy a vylepšení

#### 1.6.0-beta.3

* Aktualizace původního protokolu Hysteria **1**
* Opravy a vylepšení

**1**

Po konzultaci s původním autorem jsme upravili parametry řízení zahlcení Brutal a protokolu QUIC u staršího protokolu (Hysteria 1) tak, aby odpovídaly Hysteria 2

#### 1.6.0-beta.2

* Nový příkaz pro vygenerování páru klíčů pro certifikát TLS podepsaný sám sebou
* Aktualizace řízení zahlcení Brutal pro Hysteria2
* Oprava pádu mezipaměti Clash na zařízeních arm32
* Aktualizace golang.org/x/net na verzi v0.17.0
* Opravy a vylepšení

#### 1.6.0-beta.3

* Aktualizace původního protokolu Hysteria **1**
* Opravy a vylepšení

**1**

Po konzultaci s původním autorem jsme upravili parametry řízení zahlcení Brutal a protokolu QUIC u staršího protokolu (Hysteria 1) tak, aby odpovídaly Hysteria 2

#### 1.6.0-beta.2

* Nový příkaz pro vygenerování páru klíčů pro certifikát TLS podepsaný sám sebou
* Aktualizace řízení zahlcení Brutal pro Hysteria2
* Oprava pádu mezipaměti Clash na zařízeních arm32
* Aktualizace golang.org/x/net na verzi v0.17.0
* Opravy a vylepšení

#### 1.5.3

* Oprava kompatibility s Androidem 14
* Opravy a vylepšení

#### 1.6.0-beta.1

* Opravy a vylepšení

#### 1.6.0-alpha.5

* Oprava kompatibility s Androidem 14
* Aktualizace řízení zahlcení BBR pro TUIC a Hysteria2 **1**
* Opravy a vylepšení

**1**:

Žádná ze stávajících implementací řízení zahlcení BBR v Go neprošla kontrolou kódu ani jednotkovými testy. Tato aktualizace má opravit únik paměti v nové implementaci zavedené ve verzi 1.6.0-alpha.1 a může přinést nové problémy.

#### 1.6.0-alpha.4

* Nová volba `brutal_debug` pro Hysteria2
* Opravy a vylepšení

#### 1.5.2

* Náš [klient pro Apple tvOS](/clients/apple/) je nyní dostupný v App Storu 🍎
* Opravy a vylepšení

#### 1.6.0-alpha.3

* Opravy a vylepšení

#### 1.6.0-alpha.2

* Opravy a vylepšení

#### 1.5.1

* Opravy a vylepšení

#### 1.6.0-alpha.1

* Aktualizace řízení zahlcení BBR pro TUIC a Hysteria2 **1**
* Aktualizace quic-go na verzi v0.39.0
* Aktualizace gVisor na verzi 20230814.0
* Odstranění [zastaralých funkcí](/deprecated/) podle dohody
* Opravy a vylepšení

**1**:

Žádná ze stávajících implementací řízení zahlcení BBR v Go neprošla kontrolou kódu ani jednotkovými testy. Tato aktualizace má odstranit nedostatky původní implementace při vícenásobném odesílání a může přinést nové problémy.

### 1.5.0

* Opravy a vylepšení

Důležité změny od verze 1.4

* Podpora [serveru ECH](/configuration/shared/tls/) v TLS
* Vylepšení konfigurace klienta TLS ECH
* Nový generátor páru klíčů pro TLS ECH **1**
* Podpora TLS ECH pro protokoly založené na QUIC **2**
* Podpora KDE pro volbu `set_system_proxy` u příchozího spojení HTTP
* Podpora protokolu Hysteria2 **3**
* Nová volba `interrupt_exist_connections` pro odchozí spojení `Selector` a `URLTest` **4**
* Podpora ověření DNS01 při vydávání certifikátů TLS přes ACME **5**
* Nový příkaz `merge` **6**
* Označení [zastaralých funkcí](/deprecated/)

**1**:

Příkaz `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podporována jsou všechna příchozí i odchozí spojení včetně `Naiveproxy`, `Hysteria[/2]`, `TUIC` a `V2ray QUIC transport`.

**3**:

Viz [Příchozí spojení Hysteria2](/configuration/inbound/hysteria2/) a [Odchozí spojení Hysteria2](/configuration/outbound/hysteria2/)

Popis protokolu najdete na adrese [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Při změně vybraného odchozího spojení přeruší stávající spojení.

Toto nastavení se týká pouze příchozích spojení. Interní spojení se přeruší vždy.

**5**:

Podporovány jsou pouze služby `Alibaba Cloud DNS` a `Cloudflare`. Viz [Pole ACME](/configuration/shared/tls#pole-acme-acme-fields) a [Pole ověření DNS01](/configuration/shared/dns01_challenge/).

**6**:

Tento příkaz také zpracuje odkazy na soubory v konfiguraci a nahradí je přímo vloženým obsahem, například certifikáty TLS nebo soukromými klíči SSH.

#### 1.5.0-rc.6

* Opravy a vylepšení

#### 1.4.6

* Opravy a vylepšení

#### 1.5.0-rc.5

* Oprava bezpečnostní chyby v ověřování příchozích spojení SOCKS5
* Opravy a vylepšení

**Bezpečnostní upozornění**

Tato aktualizace opravuje bezpečnostní chybu v ověřování příchozích spojení SOCKS v sing-box. Chyba umožňuje útočníkovi obejít ověření uživatele pomocí speciálně vytvořených požadavků. Všem uživatelům, kteří zpřístupňují servery SOCKS s ověřováním uživatelů v nezabezpečeném prostředí, doporučujeme okamžitou aktualizaci.

#### 1.4.5

* Oprava bezpečnostní chyby v ověřování příchozích spojení SOCKS5
* Opravy a vylepšení

**Bezpečnostní upozornění**

Tato aktualizace opravuje bezpečnostní chybu v ověřování příchozích spojení SOCKS v sing-box. Chyba umožňuje útočníkovi obejít ověření uživatele pomocí speciálně vytvořených požadavků. Všem uživatelům, kteří zpřístupňují servery SOCKS s ověřováním uživatelů v nezabezpečeném prostředí, doporučujeme okamžitou aktualizaci.

#### 1.5.0-rc.3

* Opravy a vylepšení

#### 1.5.0-beta.12

* Nový příkaz `merge` **1**
* Opravy a vylepšení

**1**:

Tento příkaz také zpracuje odkazy na soubory v konfiguraci a nahradí je přímo vloženým obsahem, například certifikáty TLS nebo soukromými klíči SSH.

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

* Podpora ověření DNS01 při vydávání certifikátů TLS přes ACME **1**
* Opravy a vylepšení

**1**:

Podporovány jsou pouze služby `Alibaba Cloud DNS` a `Cloudflare`. Viz [Pole ACME](/configuration/shared/tls#pole-acme-acme-fields) a [Pole ověření DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Nová volba `interrupt_exist_connections` pro odchozí spojení `Selector` a `URLTest` **1**
* Opravy a vylepšení

**1**:

Při změně vybraného odchozího spojení přeruší stávající spojení.

Toto nastavení se týká pouze příchozích spojení. Interní spojení se přeruší vždy.

#### 1.4.3

* Opravy a vylepšení

#### 1.5.0-beta.8

* Opravy a vylepšení

#### 1.4.2

* Opravy a vylepšení

#### 1.5.0-beta.6

* Oprava problémů s kompatibilitou s oficiálním serverem a klientem Hysteria2
* Opravy a vylepšení
* Označení [zastaralých funkcí](/deprecated/)

#### 1.5.0-beta.3

* Opravy a vylepšení
* Aktualizace dokumentace Hysteria2 **1**

**1**:

Doplnili jsme poznámky o problémech s kompatibilitou s oficiálním serverem a klientem Hysteria2 při použití `fastOpen=false` nebo při hodnotě MTU pro UDP >= 1200.

#### 1.5.0-beta.2

* Podpora protokolu Hysteria2 **1**
* Opravy a vylepšení

**1**:

Viz [Příchozí spojení Hysteria2](/configuration/inbound/hysteria2/) a [Odchozí spojení Hysteria2](/configuration/outbound/hysteria2/)

Popis protokolu najdete na adrese [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Podpora [serveru ECH](/configuration/shared/tls/) v TLS
* Vylepšení konfigurace klienta TLS ECH
* Nový generátor páru klíčů pro TLS ECH **1**
* Podpora TLS ECH pro protokoly založené na QUIC **2**
* Podpora KDE pro volbu `set_system_proxy` u příchozího spojení HTTP

**1**:

Příkaz `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podporována jsou všechna příchozí i odchozí spojení včetně `Naiveproxy`, `Hysteria`, `TUIC` a `V2ray QUIC transport`.

#### 1.4.1

* Opravy a vylepšení

### 1.4.0

* Opravy chyb a aktualizace závislostí

Důležité změny od verze 1.3

* Podpora protokolu TUIC **1**
* Nová volba `udp_over_stream` pro klienta TUIC **2**
* Podpora MultiPath TCP **3**
* Nové volby `include_interface` a `exclude_interface` pro příchozí spojení TUN
* Pozastavení opakovaných úloh při nedostupnosti sítě nebo nečinnosti zařízení
* Vylepšení klientů pro Android a platformy Apple

*1*:

Viz [Příchozí spojení TUIC](/configuration/inbound/tuic/) a [Odchozí spojení TUIC](/configuration/outbound/tuic/)

**2**:

Jde o úpravu [protokolu UDP přes TCP](/configuration/shared/udp-over-tcp/) pro TUIC. Umožňuje předávat UDP pakety přes datový proud QUIC, což samotný TUIC nenabízí. Protože jde o doplňkový protokol, musíte na serveru použít sing-box nebo jiný program kompatibilní s tímto protokolem.

Při běžném použití UDP proxy tento režim nepřináší žádné výhody. Používejte ho jen k předávání proudových dat přes UDP (v podstatě datových proudů QUIC).

*3*:

Vyžaduje kompilaci sing-box pomocí Go 1.21.

#### 1.4.0-rc.3

* Opravy a vylepšení

#### 1.4.0-rc.2

* Opravy a vylepšení

#### 1.4.0-rc.1

* Oprava UDP v TUIC

#### 1.4.0-beta.6

* Nová volba `udp_over_stream` pro klienta TUIC **1**
* Nové volby `include_interface` a `exclude_interface` pro příchozí spojení TUN
* Opravy a vylepšení

**1**:

Jde o úpravu [protokolu UDP přes TCP](/configuration/shared/udp-over-tcp/) pro TUIC. Umožňuje předávat UDP pakety přes datový proud QUIC, což samotný TUIC nenabízí. Protože jde o doplňkový protokol, musíte na serveru použít sing-box nebo jiný program kompatibilní s tímto protokolem.

Při běžném použití UDP proxy tento režim nepřináší žádné výhody. Používejte ho jen k předávání proudových dat přes UDP (v podstatě datových proudů QUIC).

#### 1.4.0-beta.5

* Opravy a vylepšení

#### 1.4.0-beta.4

* Ukládání stavu rozbalení skupin v grafických klientech
* Opravy a vylepšení

#### 1.4.0-beta.3

* Opravy a vylepšení

#### 1.4.0-beta.2

* Podpora MultiPath TCP **1**
* Ukončení podpory QUIC pro Go 1.18 a 1.19 kvůli změnám v závislostech
* Opravy a vylepšení

*1*:

Vyžaduje kompilaci sing-box pomocí Go 1.21.

#### 1.4.0-beta.1

* Podpora protokolu TUIC **1**
* Pozastavení opakovaných úloh při nedostupnosti sítě nebo nečinnosti zařízení
* Opravy a vylepšení

*1*:

Viz [Příchozí spojení TUIC](/configuration/inbound/tuic/) a [Odchozí spojení TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Opravy a vylepšení

#### 1.3.5

* Opravy a vylepšení
* Představujeme naše klientské aplikace pro [Apple tvOS](/clients/apple/) **1**
* Podpora nastavení proxy pro jednotlivé aplikace a spouštění akcí při instalaci nebo aktualizaci aplikací v klientovi pro Android
* Podpora sdílení profilů v klientech pro Android, iOS a macOS

**1**:

Kvůli požadavku na tvOS 17 zatím nelze aplikaci odeslat do App Storu. Stáhnout ji lze pouze přes TestFlight.

#### 1.3.4

* Opravy a vylepšení
* Teď už nás najdete v obchodě [App Store](https://apps.apple.com/us/app/sing-box/id6451272673), jako vždy zdarma! Vzhledem k přísnějšímu a pomalejšímu schvalování budou verze v obchodě vycházet se zpožděním.
* Vytvořili jsme samostatnou verzi klienta pro macOS (původní rozšíření aplikace závisí na distribuci přes App Store). Mezi soubory vydání ji najdete ke stažení jako SFM-version-universal.zip.

#### 1.3.3

* Opravy a vylepšení

#### 1.3.1-rc.1

* Opravy chyb a aktualizace závislostí

#### 1.3.1-beta.3

* Představujeme naše nové klientské aplikace pro [iOS](/clients/apple/) a [macOS](/clients/apple/) **1**
* Opravy a vylepšení

**1**:

Původní odkaz na TestFlight i původní aplikace už neplatí.

#### 1.3.1-beta.2

* Opravy chyb a aktualizace závislostí

#### 1.3.1-beta.1

* Opravy a vylepšení

### 1.3.0

* Opravy chyb a aktualizace závislostí

Důležité změny od verze 1.2

* Podpora [FakeIP](/configuration/dns/fakeip/) **1**
* Vylepšení multiplexování **2**
* Podpora [zpětného mapování DNS](/configuration/dns#reverse_mapping)
* Nová akce pravidla DNS `rewrite_ttl`
* Nová volba `store_fakeip` pro Clash API
* Podpora více protějšků pro odchozí spojení [WireGuard](/configuration/outbound/wireguard#peers)
* Detekce zpětné smyčky
* Kompatibilita Clash API s rozhraním API Clash.Meta
* Automatické stažení Yacd-meta, pokud je zadaný adresář Clash `external_ui` prázdný
* Nové volby cesty a hlaviček pro odchozí spojení HTTP
* Opakování kontroly URLTest po změně sítě
* Oprava zásobníku TUN `system` pro iOS
* Oprava sledování sítě na Androidu a iOS
* Aktualizace protokolů VLESS a XUDP
* Podpora splice v systémech pro statistiky provozu, jako je Clash API
* Výrazné snížení paměťových nároků nečinných spojení
* Vylepšení mezipaměti DNS
* Nová [volba](/configuration/dns#independent_cache) `independent_cache` pro DNS
* Nová implementace klienta Shadowsocks
* Podpora multiplexování pro odchozí spojení VLESS
* Automatické přidávání pravidel firewallu ve Windows pro správnou funkci systémového zásobníku TUN
* Oprava podpory TLS 1.2 v klientovi ShadowTLS
* Nová [volba](/configuration/experimental/cache-file/#cache_id) `cache_id` pro soubor mezipaměti Clash
* Oprava přenosu DNS `local` pro Android

*1*:

Další informace najdete v [častých dotazech](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Přibyl nový protokol multiplexování `h2mux` a volba multiplexování `padding`. Viz [Multiplexování](/configuration/shared/multiplex/).

#### 1.3-rc2

* Oprava přenosu DNS `local` pro Android
* Opravy chyb a aktualizace závislostí

#### 1.3-rc1

* Opravy chyb a aktualizace závislostí

#### 1.3-beta14

* Opravy a vylepšení

#### 1.3-beta13

* Oprava překladu domén fakeip  **1**
* Označení směrování na vrstvě L3 za zastaralé
* Opravy chyb a aktualizace závislostí

**1**:

Pokud cílová adresa spojení pochází z fakeip, pravidla DNS se serverem typu fakeip se přeskočí.

#### 1.3-beta12

* Automatické přidávání pravidel firewallu ve Windows pro správnou funkci systémového zásobníku TUN
* Oprava podpory TLS 1.2 v klientovi ShadowTLS
* Nová [volba](/configuration/experimental/cache-file/#cache_id) `cache_id` pro soubor mezipaměti Clash
* Opravy a vylepšení

#### 1.3-beta11

* Opravy chyb a aktualizace závislostí

#### 1.3-beta10

* Vylepšení přímého kopírování **1**
* Vylepšení mezipaměti DNS
* Nová [volba](/configuration/dns#independent_cache) `independent_cache` pro DNS
* Nová implementace klienta Shadowsocks **2**
* Podpora multiplexování pro odchozí spojení VLESS
* Nastavení udržování spojení TCP pro WireGuard se zásobníkem gVisor
* Opravy a vylepšení

**1**:

* Podpora splice v systémech pro statistiky provozu, jako je Clash API
* Výrazné snížení paměťových nároků nečinných spojení

**2**:

Vyšší výkon a nižší spotřeba paměti.

#### 1.3-beta9

* Vylepšení multiplexování **1**
* Opravy a vylepšení

*1*:

Přibyl nový protokol multiplexování `h2mux` a volba multiplexování `padding`. Viz [Multiplexování](/configuration/shared/multiplex/).

#### 1.2.6

* Opravy chyb a aktualizace závislostí

#### 1.3-beta8

* Oprava zásobníku TUN `system` pro iOS
* Oprava sledování sítě na Androidu a iOS
* Aktualizace protokolů VLESS a XUDP **1**
* Opravy a vylepšení

*1*:

Při zapnutém režimu vision tato aktualizace narušuje zpětnou kompatibilitu XUDP ve VLESS.

#### 1.3-beta7

* Nové volby `path` a `headers` pro odchozí spojení HTTP
* Podpora více uživatelů pro původní příchozí spojení Shadowsocks AEAD
* Opravy a vylepšení

#### 1.2.4

* Opravy a vylepšení

#### 1.3-beta6

* Oprava opětovného připojení WireGuardu
* Opakování kontroly URLTest po změně sítě
* Opravy chyb a aktualizace závislostí

#### 1.3-beta5

* Kompatibilita Clash API s rozhraním API Clash.Meta
* Automatické stažení Yacd-meta, pokud je zadaný adresář Clash `external_ui` prázdný
* Nové volby cesty a hlaviček pro odchozí spojení HTTP
* Opravy a vylepšení

#### 1.3-beta4

* Opravy chyb

#### 1.3-beta2

* Stažení clash-dashboard, pokud je zadaný adresář Clash `external_ui` prázdný
* Opravy chyb a aktualizace závislostí

#### 1.3-beta1

* Podpora [zpětného mapování DNS](/configuration/dns#reverse_mapping)
* Podpora [směrování na vrstvě L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Nová akce pravidla DNS `rewrite_ttl`
* Podpora [FakeIP](/configuration/dns/fakeip/) **2**
* Nová volba `store_fakeip` pro Clash API
* Podpora více protějšků pro odchozí spojení [WireGuard](/configuration/outbound/wireguard#peers)
* Detekce zpětné smyčky

*1*:

V současnosti lze tuto funkci použít ke [směrování spojení přímo do WireGuardu](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) nebo k blokování spojení na vrstvě IP.

*2*:

Další informace najdete v [častých dotazech](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Představujeme našeho [nového klienta pro Android](/clients/android/)
* Vylepšení překladu cílových adres (NAT) u doménových jmen v UDP
* Aktualizace protokolu Reality
* Oprava výpočtu TTL odpovědi DNS
* Oprava kompatibility přenosu V2Ray HTTP
* Opravy chyb a aktualizace závislostí

#### 1.2.2

* Podpora odchozího spojení `any` v pravidle DNS **1**
* Opravy chyb a aktualizace závislostí

*1*:

Dotazy na adresy serverů nyní můžete rozpoznat pomocí pravidla pro odchozí spojení `any`. Už nemusíte uvádět všechny domény serverů v pravidle `domain`.

#### 1.2.1

* Oprava chybějícího výchozího názvu hostitele v požadavku přenosu V2Ray HTTP
* Vyprázdnění mezipaměti DNS v macOS při spuštění a ukončení TUN
* Oprava kompatibility zachytávání dotazů DNS v TUN se službou systemd-resolved

### 1.2.0

* Opravy chyb a aktualizace závislostí

Důležité změny od verze 1.1

* Představujeme našeho [nového klienta pro iOS](/clients/apple/)
* Představujeme [protokol UDP přes TCP verze 2](/configuration/shared/udp-over-tcp/)
* Nové [volby pro jednotlivé platformy](/configuration/inbound/tun#platform) u příchozího spojení TUN
* Podpora [protokolu ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Podpora [serveru VLESS](/configuration/inbound/vless/) a [vision](/configuration/outbound/vless#flow)
* Podpora [Reality TLS](/configuration/shared/tls/)
* Nová [služba NTP](/configuration/ntp/)
* Podpora [DNS serveru DHCP](/configuration/dns/server/)
* Podpora [ověření klíče hostitele](/configuration/outbound/ssh/) pro SSH
* Nová položka pravidel DNS [query_type](/configuration/dns/rule/)
* Podpora náhradního připojení pro přenos V2Ray
* Podpora vlastního serveru TLS pro přenosy V2Ray založené na HTTP
* Podpora kontrol dostupnosti pro přenosy V2Ray založené na HTTP
* Podpora více konfigurací

#### 1.2-rc1

* Opravy chyb a aktualizace závislostí

#### 1.2-beta10

* Podpora více konfigurací **1**
* Opravy chyb a aktualizace závislostí

*1*:

Parametr `--config` nebo `-c` nyní můžete zadat opakovaně. Pomocí nového parametru `--config-directory` nebo `-C` můžete také načíst všechny konfigurační soubory z adresáře.

Načtené konfigurační soubory se řadí podle názvu. Pokud chcete určit pořadí slučování, přidejte na začátek názvu souboru číslo.

#### 1.1.7

* Zvýšení stability serveru VMess
* Oprava nesprávného určení výchozího rozhraní volbou `auto_detect_interface` ve Windows
* Opravy chyb a aktualizace závislostí

#### 1.2-beta9

* Představujeme [protokol UDP přes TCP verze 2](/configuration/shared/udp-over-tcp/)
* Podpora kontrol dostupnosti pro přenosy V2Ray založené na HTTP
* Odstranění omezení délky short_id v konfiguraci Reality TLS
* Opravy chyb a aktualizace závislostí

#### 1.2-beta8

* Aktualizace knihoven Reality a uTLS
* Oprava nesprávného určení výchozího rozhraní volbou `auto_detect_interface` ve Windows

#### 1.2-beta7

* Oprava kompatibility dílčího protokolu vision ve VLESS s klientem Xray-core
* Zvýšení stability serveru VMess

#### 1.2-beta6

* Představujeme našeho [nového klienta pro iOS](/clients/apple/)
* Nové [volby pro jednotlivé platformy](/configuration/inbound/tun#platform) u příchozího spojení TUN
* Podpora vlastního serveru TLS pro přenosy V2Ray založené na HTTP
* Nové příkazy generate
* Výchozí zapnutí XUDP ve VLESS
* Aktualizace serveru Reality
* Aktualizace protokolu vision
* Oprava [nastavení flow uživatele na serveru VLESS](/configuration/inbound/vless#usersflow)
* Opravy chyb
* Aktualizace závislostí

#### 1.2-beta5

* Podpora [serveru VLESS](/configuration/inbound/vless/) a [vision](/configuration/outbound/vless#flow)
* Podpora [Reality TLS](/configuration/shared/tls/)
* Oprava porovnávání privátních adres

#### 1.1.6

* Vylepšení požadavků VMess
* Oprava přesměrování IPv6 na Linuxu
* Oprava porovnávání s kategorií private v GeoIP
* Oprava zpracování zpráv UDP protokolu Hysteria
* Oprava odpovědi na požadavek CONNECT v SOCKS
* Vypnutí ochrany hlavičky VMess při zapnutém přenosu
* Aktualizace čísla verze a počáteční soli pro QUIC v2

#### 1.2-beta4

* Nová [služba NTP](/configuration/ntp/)
* Podpora více jmen serveru a více uživatelů pro ShadowTLS
* Podpora přísného režimu pro ShadowTLS v3
* Podpora uTLS pro ShadowTLS v3

#### 1.2-beta3

* Aktualizace čísla verze a počáteční soli pro QUIC v2
* Oprava implementace ShadowTLS v3

#### 1.2-beta2

* Podpora [protokolu ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Podpora náhradního připojení pro přenos V2Ray
* Oprava zpracování zpráv UDP protokolu Hysteria
* Oprava odpovědi na požadavek CONNECT v SOCKS
* Vypnutí ochrany hlavičky VMess při zapnutém přenosu

#### 1.2-beta1

* Podpora [DNS serveru DHCP](/configuration/dns/server/)
* Podpora [ověření klíče hostitele](/configuration/outbound/ssh/) pro SSH
* Nová položka pravidel DNS [query_type](/configuration/dns/rule/)
* Nové rozhraní API V2Ray pro [statistiky uživatelů](/configuration/experimental/v2ray-api/#statsusers)
* Nové rozhraní API Clash pro dotazy DNS
* Vylepšení požadavků VMess
* Oprava přesměrování IPv6 na Linuxu
* Oprava porovnávání s kategorií private v GeoIP

#### 1.1.5

* Podpora Go 1.20
* Oprava výchozí hodnoty příznaku DF u příchozích spojení
* Oprava směrování podle auth_user pro příchozí spojení Naive
* Oprava hlavičky gRPC Lite
* Ignorování velikosti písmen v doménách v pravidlech směrování

#### 1.1.4

* Oprava protokolu událostí DNS
* Oprava zápisu do uzavřeného spojení HTTP/2
* Oprava vytváření přenosu DNS přes UDP ze samotné IPv6 adresy

#### 1.1.2

* Oprava ověřování u HTTP proxy
* Oprava určení uživatele u paketového spojení přes datový proud
* Oprava TTL odpovědí DNS
* Oprava přepsání paketového spojení
* Zachování stávajícího seznamu výjimek systémové proxy
* Vylepšení protokolu událostí DNS

#### 1.1.1

* Oprava konfigurace ACME
* Oprava paketového spojení VMess
* Potlačení chyby nastavení příznaku DF v quic-go

#### 1.1

* Oprava zavírání mezipaměti Clash

Důležité změny od verze 1.0

* Podpora použití se službou VpnService na Androidu
* Podpora TUN pro odchozí spojení WireGuard
* Nový systémový zásobník TUN
* Nový filtr komentářů v konfiguraci
* Nová volba umožňující nepovinnou hlavičku protokolu PROXY
* Podpora režimu Clash a trvalého ukládání stavu
* Podpora TLS ECH a uTLS ve volbách TLS pro odchozí spojení
* Vestavěná podpora simple-obfs a v2ray-plugin
* Nové odchozí spojení ShadowsocksR
* Nové odchozí spojení VLESS a podpora XUDP
* Vynechání čekání na odpověď při navazování spojení TCP v protokolu Hysteria
* Podpora multiplexování V2Ray pro všechna příchozí spojení
* Podpora XUDP pro VMess
* Vylepšení zápisu do spojení WebSocket
* Úprava zpětného zápisu v TProxy
* Oprava úniku DNS způsobeného běžným chováním Windows při překladu jmen přes DNS na zařízeních s více síťovými rozhraními
* Nová volba naslouchání sniff_timeout
* Podpora vlastních tras pro TUN
* Nová volba pro nastavení vyhrazených bajtů WireGuardu
* Rozdělení bind_address na samostatné volby pro IPv4 a IPv6
* Podpora ShadowTLS v1 a v2

#### 1.1-rc1

* Oprava konfigurace TLS pro server HTTP/2
* Oprava pádu při zadání neplatné metody pro víceuživatelské příchozí spojení Shadowsocks
* Oprava naslouchání na UDP
* Oprava kontroly neplatných paketů v macOS

#### 1.1-beta18

* Vylepšení ochrany serveru ShadowTLS před aktivním sondováním **1**

**1**:

Volba `fallback_after` byla odstraněna.

#### 1.1-beta17

* Oprava serveru ShadowTLS **1**

*1*:

Přibyla volba [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Podpora nových časových limitů v x/h2
* Oprava kopírování přes rouru
* Oprava dešifrování paketů xplus
* Oprava porovnávání názvů procesů v macOS Ventura
* Oprava udržování spojení smux
* Oprava vyrovnávací paměti požadavků VMess
* Oprava přenosu h2c
* Oprava GeoIP v Toru
* Oprava navazování spojení UDP v klientovi mux
* Oprava výchozí strategie přenosu DNS

#### 1.1-beta16

* Vylepšení serveru ShadowTLS
* Oprava výchozí strategie přenosu DNS
* Aktualizace uTLS na verzi v1.2.0

#### 1.1-beta15

* Podpora nových časových limitů v x/h2
* Oprava navazování spojení UDP v klientovi mux
* Oprava vyrovnávací paměti DNS
* Oprava opakování dotazů DNS přes QUIC
* Oprava vytváření konfigurace TLS
* Oprava ALPN pro WebSocket
* Oprava GeoIP v Toru

#### 1.1-beta14

* Podpora více uživatelů pro příchozí spojení Hysteria **1**
* Podpora vlastního klienta TLS pro standardní gRPC
* Oprava udržování spojení smux
* Oprava vyrovnávací paměti požadavků VMess
* Oprava výchozího chování místního DNS serveru
* Oprava přenosu h2c

*1*:

Pole `auth` a `auth_str` nahrazuje pole `users`.

#### 1.1-beta13

* Možnost nastavit počet pracovních vláken pro odchozí spojení WireGuard
* Rozdělení bind_address na samostatné volby pro IPv4 a IPv6
* Přesun operací s WFP do přísného směrování
* Oprava pádu při zavírání odchozího spojení WireGuard
* Oprava porovnávání názvů procesů v macOS Ventura
* Oprava migrace spojení QUIC od @HyNetwork
* Oprava zpracování SNI klienta QUIC od @HyNetwork

#### 1.1-beta12

* Oprava konfigurace uTLS
* Aktualizace quic-go na verzi v0.30.0
* Aktualizace cloudflare-tls na verzi go1.18.7

#### 1.1-beta11

* Nová volba pro nastavení vyhrazených bajtů WireGuardu
* Oprava ShadowTLS v2
* Oprava přenosu DNS přes HTTP/3
* Oprava kopírování přes rouru
* Oprava dešifrování paketů xplus
* Oprava rozhraní API V2Ray
* Potlačení chyby při nedostupnosti sítě
* Vylepšení místního přenosu DNS

#### 1.1-beta10

* Nová volba naslouchání [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Podpora [vlastních tras](/configuration/inbound/tun#inet4_route_address) pro TUN **1**
* Oprava sledování rozhraní
* Oprava velikosti vyhrazeného prostoru před daty pro WebSocket
* Oprava navazování spojení uTLS
* Oprava odchozího spojení SSH
* Oprava rozpoznávání fragmentované zprávy ClientHello v QUIC
* Oprava příznaku DF pro protokol Hysteria
* Oprava přetečení v Naive
* Kontrola cíle před navázáním spojení UDP
* Aktualizace uTLS na verzi v1.1.5
* Aktualizace tfo-go na verzi v2.0.2
* Aktualizace fsnotify na verzi v1.6.0
* Aktualizace grpc na verzi v1.50.1

*1*:

Ve Windows byla odstraněna volba `strict_route`.

#### 1.0.6

* Oprava odchozího spojení SSH
* Oprava rozpoznávání fragmentované zprávy ClientHello v QUIC
* Oprava přetečení v Naive
* Kontrola cíle před navázáním spojení UDP

#### 1.1-beta9

* Oprava směrování ve Windows **1**
* Nové [rozhraní API V2Ray pro statistiky](/configuration/experimental/v2ray-api/)
* Podpora ShadowTLS v2 **2**
* Opravy a vylepšení

**1**:

* Oprava úniku DNS způsobeného [běžným chováním Windows při překladu jmen přes DNS na zařízeních s více síťovými rozhraními](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Vyprázdnění mezipaměti DNS ve Windows při spuštění a ukončení

**2**:

Viz [Příchozí spojení ShadowTLS](/configuration/inbound/shadowtls#version) a [Odchozí spojení ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Oprava úniků prostředků při ukončení
* Vylepšení zápisu do spojení WebSocket
* Úprava zpětného zápisu v TProxy
* Úprava zpracování 4in6
* Oprava zásuvných modulů Shadowsocks
* Doplnění chybějící zdrojové adresy přenosového spojení
* Oprava odchozího spojení SOCKS5 s plně kvalifikovaným doménovým jménem
* Oprava načítání zdrojové adresy z grpc-go

#### 1.0.5

* Doplnění chybějící zdrojové adresy přenosového spojení
* Oprava odchozího spojení SOCKS5 s plně kvalifikovaným doménovým jménem
* Oprava načítání zdrojové adresy z grpc-go

#### 1.1-beta7

* Podpora multiplexování V2Ray a XUDP pro příchozí spojení VMess
* Podpora XUDP pro odchozí spojení VMess
* Výchozí vypnutí příznaku DF pro odchozí spojení direct
* Opravy chyb ve verzi 1.1-beta6

#### 1.1-beta6

* Nové [odchozí spojení URLTest](/configuration/outbound/urltest/)
* Opravy chyb ve verzi 1.1-beta5

#### 1.1-beta5

* Výpis značek v příkazu version
* Přesměrování úvodní odpovědi Clash na externí uživatelské rozhraní
* Přesun implementace ShadowsocksR do Clash
* Volitelná podpora gVisoru **1**
* Přechod na miekg/dns
* Přepracování řízení vazby soketů
* Oprava sestavení s go1.18
* Oprava volby store-selected v Clash
* Oprava zavírání spojení gRPC
* Oprava logiky vyhodnocování pravidel pro porty
* Oprava typu proxy v Clash API

*1*:

Značku sestavení `no_gvisor` nahrazuje `with_gvisor`.

Výchozí zásobník TUN se změnil na system.

#### 1.0.4

* Oprava zavírání spojení gRPC
* Oprava logiky vyhodnocování pravidel pro porty
* Oprava typu proxy v Clash API

#### 1.1-beta4

* Nové vestavěné [zásuvné moduly Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs a v2ray-plugin
* Nové [odchozí spojení ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Nové [odchozí spojení VLESS a podpora XUDP](/configuration/outbound/vless/)
* Vynechání čekání na odpověď při navazování spojení TCP v protokolu Hysteria
* Oprava klienta SOCKS4
* Oprava příchozího spojení Hysteria
* Oprava souběžného zápisu

#### 1.0.3

* Oprava klienta SOCKS4
* Oprava příchozího spojení Hysteria
* Oprava souběžného zápisu

#### 1.1-beta3

* Oprava použití vlastního klienta TLS v klientovi HTTP/2
* Opravy chyb ve verzi 1.1-beta2

#### 1.1-beta2

* Podpora režimu Clash a trvalého ukládání stavu **1**
* Podpora TLS ECH a uTLS ve volbách TLS pro odchozí spojení **2**
* Oprava požadavku SOCKS4
* Oprava zpracování prázdného výsledku DNS

*1*:

Nově lze přepínat režimy prostřednictvím Clash API a využívat `store-selected`. Viz [Experimentální funkce](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) je rozšíření TLS, které klientovi umožňuje zašifrovat první část zprávy ClientHello. Viz [TLS#ECH](/configuration/shared/tls/#pole-ech-ech-fields).

uTLS je odvozená verze knihovny „crypto/tls“, která poskytuje ochranu před rozpoznáním podle otisku zprávy ClientHello. Viz [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Oprava požadavku SOCKS4
* Oprava zpracování prázdného výsledku DNS

#### 1.1-beta1

* Podpora použití se službou VpnService na Androidu **1**
* Podpora TUN pro odchozí spojení WireGuard **2**
* Nový systémový zásobník TUN **3**
* Nový filtr komentářů v konfiguraci **4**
* Nová volba umožňující nepovinnou hlavičku protokolu PROXY
* Podpora jednostranného uzavření spojení pro smux
* Výchozí nastavení příznaku DF pro UDP **5**
* Změna výchozí hodnoty MTU pro TUN na 9000
* Aktualizace gVisor na verzi 20220905.0

*1*:

V předchozích verzích VPN na Androidu při zapnutém TUN nefungovala.

Nyní lze používat TUN přes VPN i VPN přes TUN. Viz [Příchozí spojení TUN](/configuration/inbound/tun#auto_route).

*2*:

V předchozích vydáních využívalo odchozí spojení WireGuard méně výkonné virtuální rozhraní gVisor.

Díky automatické podpoře systémového rozhraní nyní dosahuje stejného výkonu jako wireguard-go.

*3*:

Nezávisí na gVisoru a v některých případech má vyšší výkon.

Má však nižší kompatibilitu a v některých prostředích nemusí být k dispozici.

*4*:

Nyní jsou podporovány i konfigurační soubory JSON s komentáři.

*5*:

Fragmentace UDP je nyní ve výchozím nastavení zakázána.

Segmentaci mají ve výchozím nastavení vypnutou také shadowsocks-libev, shadowsocks-rust a quic-go.

Viz [Pole pro navazování spojení](/configuration/shared/dial#udp_fragment) a [Pole pro naslouchání](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Oprava porovnávání adres 4in6 v ip_cidr
* Oprava chybného formátu úrovně protokolování v Clash API
* Oprava neznámého typu proxy v Clash API

#### 1.0

* Oprava opětovného připojení WireGuardu
* Oprava příchozího spojení Naive
* Oprava chybového hlášení o formátu JSON
* Oprava zpracování signálu ukončení VMess
* Oprava chyby datového proudu Hysteria
* Oprava ukončení naslouchání při selhání proxyproto

#### 1.0-rc1

* Oprava zápisu časových razítek do protokolu
* Oprava zápisu nulové délky
* Oprava paralelního navazování spojení u odchozího spojení direct
* Oprava zápisu UDP paketů v protokolu Trojan
* Oprava směrování DNS
* Podpora atributů v Geosite
* Aktualizace dokumentace k [polím pro navazování spojení](/configuration/shared/dial/)

#### 1.0-beta3

* Podpora [řetězení příchozích spojení](/configuration/shared/listen#detour)
* Nová položka pravidel process_path
* Podpora přesměrování v macOS
* Nové [příchozí spojení](/configuration/inbound/shadowtls/), [odchozí spojení](/configuration/outbound/shadowtls/) a [příklady](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) pro ShadowTLS
* Oprava vyhledávání balíčků na Androidu u jiných uživatelů než vlastníka zařízení
* Oprava podmínky pro typ socksaddr
* Oprava stavu relace smux
* Přepracování dokumentace příchozích a odchozích spojení
* Drobné opravy

#### 1.0-beta2

* Nová volba strict_route pro [příchozí spojení TUN](/configuration/inbound/tun#strict_route)
* Podpora packetaddr pro [odchozí spojení VMess](/configuration/outbound/vmess/#packet_encoding)
* Nová výkonnější alternativní implementace gRPC
* Nový [obraz pro Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Oprava přepsání cíle při rozpoznávání protokolu

#### 1.0-beta1

* První vydání

##### 2022/08/26

* Oprava směrování IPv6 na Linuxu
* Oprava čtení zpráv DNS

##### 2022/08/25

* Použití zero místo auto ve VMess při zapnutém TLS
* Podpora náhradního cíle podle ALPN pro Trojan
* Vylepšení pravidla ip_cidr
* Oprava formátování bind_address
* Oprava HTTP proxy při zpracování komprimovaných odpovědí
* Oprava směrování spojení

##### 2022/08/24

* Oprava výplně v protokolu Naive
* Oprava vyhledávací cesty v unixových systémech
* Oprava zavírání spojení bez obousměrného přenosu
* Podpora ACME EAB
* Oprava předčasného uzavření ve Windows a zachytávání všech výjimek
* První překlad dokumentace do zjednodušené čínštiny (zh-CN)

##### 2022/08/23

* Podpora [přenosu V2Ray](/configuration/shared/v2ray-transport/) pro VMess a Trojan
* Povolení nešifrovaných požadavků HTTP u příchozího spojení Naive (nyní lze používat s nginx)
* Podpora protokolu PROXY
* Uvolnění paměti po spuštění
* Zpracování hlavičky X-Forward-For v požadavcích HTTP
* Zpracování signálu SIGHUP

##### 2022/08/22

* Možnost nastavit strategii pro každý [DNS server](/configuration/dns/server/)
* Nová volba adresy pro vazbu odchozího spojení

##### 2022/08/21

* Nové [odchozí spojení Tor](/configuration/outbound/tor/)
* Nové [odchozí spojení SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Pokus o získání IP adresy uložené v poli FQDN adresy socksaddr
* Oprava načítání balíčků v Androidu 12
* Oprava směrování na některých zařízeních s Androidem
* Vylepšení vyhledávání procesů na Linuxu
* Oprava zápisu požadavku SOCKS5 na ověření uživatelským jménem a heslem
* Vynechání vazby na rozhraní u spojení s privátní cílovou adresou
* Nový [náhradní cíl pro spojení Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Nové [příchozí](/configuration/inbound/hysteria/) a [odchozí](/configuration/outbound/hysteria/) spojení Hysteria
* Nový [vydavatel certifikátů TLS přes ACME](/configuration/shared/tls/)
* Možnost načíst konfiguraci ze standardního vstupu (-c stdin)
* Aktualizace gVisor na verzi 20220815.0

##### 2022/08/18

* Oprava vyhledávání procesů se zásobníkem lwIP
* Oprava pádu serveru Shadowsocks
* Oprava pádu TUN na platformě Darwin
* Oprava zápisu protokolu do souboru

##### 2022/08/17

* Vylepšení asynchronních přenosů DNS

##### 2022/08/16

* Nová položka ip_version pro pravidla směrování a DNS
* Nové odchozí spojení [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Podpora pravidel podle UID, uživatele Androidu a balíčku při směrování v [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Oprava souběžného zápisu v DNS

##### 2022/08/12

* Zvýšení výkonu
* Nová volba UoT pro odchozí spojení [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Nová volba UoT pro odchozí spojení [Shadowsocks](/configuration/outbound/shadowsocks/) a podpora UoT pro všechna příchozí spojení

##### 2022/08/10

* Nové plnohodnotné příchozí spojení [Naive](/configuration/inbound/naive/)
* Oprava volby výchozího DNS serveru [#9] od iKirby

##### 2022/08/09

Pro starší verze není přehled změn k dispozici.

[#9]: https://github.com/SagerNet/sing-box/pull/9
