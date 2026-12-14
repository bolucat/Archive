---
title: Seznam sprememb
---

#### 1.15.0-beta.1

* Dodana podpora za odjemalca in strežnik IKEv2 **1**
* Izboljšana združljivost odjemalca MASQUE z drugimi izvedbami **2**
* Popravki in izboljšave

**1**:

Novi končni točki [odjemalec IKEv2](/configuration/endpoint/ikev2-client/) in [strežnik IKEv2](/configuration/endpoint/ikev2-server/) omogočata povezave VPN prek IKEv2/IPsec. Novi [strežnik DNS za IKEv2](/configuration/dns/server/ikev2/) uporablja nastavitve DNS, ki jih posreduje strežnik VPN.

**2**:

[Odjemalec MASQUE](/configuration/endpoint/masque-client/) zdaj podpira statične naslove predora in nove možnosti protokola za združljivost z več strežniki.

#### 1.15.0-alpha.18

* Dodana podpora za ponovno preverjanje pristnosti končne točke Tailscale **1**
* Popravki in izboljšave

**1**:

Pristnost končne točke [Tailscale](/configuration/endpoint/tailscale/) lahko zdaj brez odjave znova preverite v grafičnih odjemalcih, na nadzorni plošči ali z ukazom `sing-box api tailscale reauthenticate`.

#### 1.14.9

* Različice za iOS in tvOS iz trgovine App Store zavračajo možnost `tun.loopback_address`
* Popravki in izboljšave

#### 1.15.0-alpha.17

* Posodobitev tailscale na različico v1.106.3
* Popravki in izboljšave

#### 1.14.8

* Popravki in izboljšave

#### 1.15.0-alpha.16

* Popravki in izboljšave

#### 1.14.7

* Popravki in izboljšave

#### 1.15.0-alpha.15

* Popravki in izboljšave

#### 1.14.6

* Popravki in izboljšave

#### 1.15.0-alpha.14

* Ukinjena podpora za go1.25 **1**
* Odpravljen spor med paketom namiznega odjemalca in paketom odjemalca za ukazno vrstico v sistemu Linux **2**
* Posodobitev quic-go na različico v0.66.0
* Posodobitev tailscale na različico v1.106.1
* Popravki in izboljšave

**1**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.15.0 potreben vsaj Go 1.26.11.

**2**:

Paket [namiznega odjemalca](/clients/desktop/) za Linux (`SFL`) se je preimenoval iz `sing-box` v `sfl` in ne namešča več datoteke `/usr/bin/sing-box`. Obstoječi uporabniki odjemalca SFL morajo pred namestitvijo novega paketa enkrat odstraniti stari paket `sing-box` (podatki demona v `/var/lib/sing-box-daemon` se ohranijo).

#### 1.14.5

* Posodobitev NaiveProxy na različico 154.0.8037.49-2
* Odpravljen spor med paketom namiznega odjemalca in paketom odjemalca za ukazno vrstico v sistemu Linux **1**
* Popravki in izboljšave

**1**:

Paket [namiznega odjemalca](/clients/desktop/) za Linux (`SFL`) se je preimenoval iz `sing-box` v `sfl` in ne namešča več datoteke `/usr/bin/sing-box`. Obstoječi uporabniki odjemalca SFL morajo pred namestitvijo novega paketa enkrat odstraniti stari paket `sing-box` (podatki demona v `/var/lib/sing-box-daemon` se ohranijo).

#### 1.15.0-alpha.13

* Popravki in izboljšave

#### 1.14.4

* Popravki in izboljšave

#### 1.15.0-alpha.12

* Popravki in izboljšave

#### 1.15.0-alpha.11

* Popravki in izboljšave

#### 1.14.3

* Popravki in izboljšave

#### 1.15.0-alpha.10

* Popravki in izboljšave

#### 1.15.0-alpha.9

* Posodobitev NaiveProxy na različico 154.0.8037.49-2
* Popravki in izboljšave

#### 1.15.0-alpha.8

* Dodani postavki pravil `dns_server_address` in `dns_search_domain` **1**
* Popravki in izboljšave

**1**:

Omogočeno preverjanje ujemanja z naslovi strežnikov in iskalnimi domenami, ki jih strežniki DNS pridobijo iz sistema ali prek DHCP ali VPN.

Glejte [Pravilo usmerjanja](/configuration/route/rule/#dns_server_address) in [Pravilo DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Popravki in izboljšave

#### 1.15.0-alpha.7

* Dodana podpora za odjemalca in strežnik MASQUE **1**
* Dodana podpora za HTTP/2, HTTP/3 in UDP v proxyju HTTP **2**
* Dodana podpora za pripenjanje celotnega potrdila TLS **3**
* Popravki in izboljšave

**1**:

Novi končni točki [odjemalec MASQUE](/configuration/endpoint/masque-client/) in [strežnik MASQUE](/configuration/endpoint/masque-server/) omogočata posredovanje prometa IP prek HTTP (CONNECT-IP). Podpirata HTTP/1.1, HTTP/2 in HTTP/3, dodeljevanje naslovov in oglaševanje poti. Uporabljata lahko notranji omrežni sklad ali sistemski vmesnik TUN.

**2**:

Na novo napisana izvedba proxyja HTTP za dohodne in odhodne povezave HTTP omogoča uporabo HTTP/2 in HTTP/3 ter posredovanje prometa UDP prek CONNECT-UDP.

Odhodne povezave HTTP zdaj privzeto uporabljajo HTTP/2 s samodejnim preklopom na HTTP/1.1, če je to potrebno. Konfiguracije z možnostjo `path` ali glavo `Host` še naprej uporabljajo HTTP/1.1. HTTP/3 lahko omogočite z možnostjo `version`.

Izraz »MASQUE VPN« običajno označuje CONNECT-IP. Kombinacija CONNECT in CONNECT-UDP je razširitev posredovanja prometa prek proxyja HTTP. IETF uporablja skupno ime [MASQUE](https://datatracker.ietf.org/wg/masque/about/) za CONNECT-UDP in CONNECT-IP. Tradicionalna metoda CONNECT za posredovanje prometa TCP sama po sebi ni protokol MASQUE.

Glejte [Dohodna povezava HTTP](/configuration/inbound/http/) in [Odhodna povezava HTTP](/configuration/outbound/http/).

**3**:

Novi možnosti TLS `certificate_sha256` in `client_certificate_sha256` omogočata pripenjanje zgoščene vrednosti SHA-256 celotnega potrdila in dopolnjujeta obstoječe možnosti pripenjanja javnega ključa.

Glejte [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Popravki in izboljšave

#### 1.15.0-alpha.5

* Dodana podpora za Tailcat **1**
* Popravki in izboljšave

**1**:

[Tailcat](https://github.com/tailscale/tailcat) uporablja podatkovno ravnino omrežja Tailscale brez njegove nadzorne ravnine. Predori WireGuard med dvema točkama se vzpostavijo prek DERP in omogočajo prehajanje skozi NAT.

Glejte [Dohodna povezava Tailcat](/configuration/inbound/tailcat/) in [Odhodna povezava Tailcat](/configuration/outbound/tailcat/).

Storitev DERP lahko z novima možnostma `verify_client_inbound` in `verify_client_key` preveri pristnost odjemalcev Tailcat. Glejte [Storitev DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Popravki in izboljšave

#### 1.14.1

* Popravki in izboljšave

#### 1.15.0-alpha.3

* Z novim skladom TCP/IP se je občutno izboljšala zmogljivost vmesnika TUN **1**
* Popravki in izboljšave

**1**:

Od različice 1.15.0 sing-tun uporablja lasten sklad TCP/IP, ki v primerjavi z vsemi prejšnjimi izvedbami občutno izboljša največjo zmogljivost in energetsko učinkovitost ter zmanjša porabo pomnilnika. Če ga želite uporabljati, odstranite možnost `stack`.

Možnost `stack` je opuščena in bo odstranjena v različici sing-box 1.17.0. Glejte [Selitev](/migration/#selitev-sklada-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* V sistemu Android je možnost `auto_redirect` zdaj v celoti podprta **1**
* Dodana možnost `on_demand` za končne točke **2**
* Dodano medpomnjenje pri zapisovanju v datoteko predpomnilnika **3**
* Popravki in izboljšave

**1**:

V sistemu Android je možnost `auto_redirect` zdaj v celoti podprta prek storitve grafičnega odjemalca s korenskimi pravicami ali lupine s korenskimi pravicami.

Glejte [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Po potrebi je mogoče prekiniti povezavo s končno točko.

Glejte [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Odjemalec OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) in [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Glejte [Datoteka predpomnilnika](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Pomembne spremembe od različice 1.13

* Odjemalca za iOS in tvOS sta znova na voljo v trgovini [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Dodana podpora za odjemalca in strežnik OpenVPN **2**
* Dodana podpora za odjemalca OpenConnect **3**
* Dodana podpora za protokol Snell **4**
* Dodani sta podpora za posredovanje na tretjem sloju in odhodna povezava bridge **5**
* Dodana podpora za omrežne imenske prostore **6**
* Predstavljamo storitev API za sing-box, nadzorno ploščo in oddaljeno upravljanje **7**
* Dodan ukaz `api` **8**
* Dodane storitve USB/IP **9**
* Dodani storitev Hysteria Realm in podpora za prehajanje skozi NAT v protokolu Hysteria2 **10**
* Hysteria2 zdaj podpira posnemanje prstnega odtisa QUIC brskalnika Chrome, profil BBR, naključne časovne razmike med menjavami vrat in prikrivanje gecko **11**
* Dodani dejanje pravila DNS `evaluate`, polja za ujemanje odgovorov in vzporedno vrednotenje odgovorov DNS **12**
* `ip_version` in `query_type` zdaj veljata tudi za notranje poizvedbe DNS **13**
* Popravljeno prej nedoločeno vedenje pri preverjanju ujemanja z nabori pravil **14**
* Dodano optimistično predpomnjenje DNS **15**
* Dodane možnosti za nastavitev časovne omejitve poizvedb DNS **16**
* Dodana strežnik DNS tipa mDNS in postavka pravila DNS `preferred_by` **17**
* Dodani postavki pravil `source_mac_address` in `source_hostname` **18**
* Omogočena prilagoditev načina DNS za TUN in privzeto prestrezanje prometa DNS na vmesniku **19**
* Dodane nove možnosti za NAT pri prometu UDP **20**
* Dodana podpora za `sniff` pri predhodnem preverjanju ujemanja **21**
* Poenoten odjemalec HTTP **22**
* Poenoteni parametri za HTTP/2 in QUIC **23**
* Podpora za ACME je prenovljena in vključena v sistem ponudnikov potrdil **24**
* Dodana ponudnika potrdil Cloudflare Origin CA in Tailscale **25**
* Dodana možnost ponarejanja prometa TLS **26**
* Dodani pogoni TLS za Windows in Apple ter pogon HTTP za Apple **27**
* Dodana podpora za strežnik Tailscale SSH in Taildrop **28**
* Dodana podpora za JSON Schema **29**
* Nabori pravil zdaj podpirajo več oznak in možnost `initial_path` **30**
* Dodana postavka `package_name_regex` za pravila usmerjanja, pravila DNS in pravila brez glave
* Dodani postavki pravil DNS `query_client_subnet` in `query_dnssec` ter možnost `remove_client_subnet` za dejanja pravil DNS
* Dodane možnosti izbire šifre, algoritma MAC in algoritma za izmenjavo ključev za odhodne povezave SSH
* Dodana dohodna povezava cloudflared
* Dodani možnosti `include_mac_address` in `exclude_mac_address` za TUN
* Dodana možnost `handshake_timeout` za TLS
* Dodani možnosti `listen_port` in `accept_search_domain` za Tailscale
* Pri oblikovanju se komentarji ohranijo
* Po dogovoru so bile odstranjene [opuščene funkcije](/deprecated/)
* Predstavljamo [sing-box for Desktop](/clients/desktop/) za Windows in Linux **31**
* Dodana izdaja za naprave iOS z odstranjenimi sistemskimi omejitvami (jailbreak) **32**
* Odjemalci za Apple, Android in namizne sisteme so dobili dopolnjevanje v urejevalniku JSON, poročilo o porabi energije, šifriranje izvoženih poročil in izboljšan program za posodabljanje
* Dodani kanali izdaj beta, testing in oldstable za pakete za Linux in slike Docker **33**
* Ukinjena podpora za go1.24 **34**
* Posodobitev quic-go na različico v0.61.0
* Posodobitev gVisor na različico 20260727.0
* Posodobitev Tailscale na različico v1.102.1
* Posodobitev uTLS na različico v1.8.7
* Posodobitev NaiveProxy na različico v150.0.7871.63-2

**1**:

Odjemalce za platforme Apple smo preselili na nov razvijalski račun Apple. Odjemalca za iOS in tvOS sta znova na voljo v trgovini App Store pod imenom sing-box MT. Uporabniki prejšnje različice iz trgovine App Store (sing-box VT) morajo namestiti novo aplikacijo.

Zaradi omejitev pravic SFM ni več na voljo v trgovini App Store za macOS. Uporabite [samostojno različico](/clients/apple/#prenos-samostojna-različica-za-macos). Profili in nastavitve se iz prejšnje aplikacije ne prenesejo samodejno. Glejte [Selitev](/migration/#selitev-podatkov-samostojnega-odjemalca-za-macos-migrate-the-macos-standalone-client-data).

**2**:

Novi končni točki [odjemalec OpenVPN](/configuration/endpoint/openvpn-client/) in [strežnik OpenVPN](/configuration/endpoint/openvpn-server/) sta združljivi s standardnimi odjemalci in strežniki OpenVPN. Podpirata način s statičnim ključem, starejše šifre in zgoščevalne algoritme, preverjanje potrdil po pravilih OpenVPN, ter možnosti za naslavljanje v predoru, izračun MSS, okna za zaščito pred ponovitvami, časovnike in ponovno pogajanje TLS. Novi [strežnik DNS za OpenVPN](/configuration/dns/server/openvpn/) uporablja možnosti DNS, ki jih posredujejo strežniki OpenVPN. Interaktivno preverjanje pristnosti odjemalca je na voljo v grafičnih odjemalcih sing-box in na [nadzorni plošči](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Nova končna točka [odjemalec OpenConnect](/configuration/endpoint/openconnect/) podpira strežnike VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure in Juniper Network Connect. Podpira enotno prijavo (SSO) za AnyConnect, obstoječe seje preverjanja pristnosti, preverjanje pristnosti z žetonom OIDC Bearer, stiskanje za AnyConnect in preverjanje gostitelja Fortinet prek [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Novi [strežnik DNS za OpenConnect](/configuration/dns/server/openconnect/) uporablja posredovane razreševalnike za razdeljeni DNS. Interaktivno preverjanje pristnosti je na voljo v grafičnih odjemalcih sing-box in na [nadzorni plošči](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Pri Surge menijo, da lahko z zaprto izvorno kodo in omejeno razširjenostjo ohranijo protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) neopazen, vendar leta 2026 to ni več mogoče. Snell ima še vedno prednosti, ki jih drugi protokoli z navidezno naključnim prometom nimajo. Omogoča multipleksiranje s popolno semantiko TCP in raznolike značilnosti prometa. Da ne bi znova izumljali kolesa, smo ga [implementirali v jeziku Go](https://github.com/SagerNet/sing-snell). Podprte so vse funkcije razen proxyja QUIC iz različice v5. Delovanje je čim bolj usklajeno z uradno izvedbo, zmogljivost pa je vsaj enaka.

Glejte [Dohodna povezava Snell](/configuration/inbound/snell/) in [Odhodna povezava Snell](/configuration/outbound/snell/).

**5**:

Na podlagi podpore za posredovanje prometa ICMP, uvedene v različici sing-box 1.13.0, je zdaj mogoče promet TCP in UDP iz dohodnih povezav na tretjem sloju (TUN, WireGuard in Tailscale) neposredno posredovati končnim točkam WireGuard in Tailscale na istem sloju, brez pretvorbe s tretjega na četrti sloj.

Nova odhodna povezava [`bridge`](/configuration/outbound/bridge/) je ustreznica povezave `direct` na tretjem sloju. Promet tretjega sloja (TCP, UDP in ICMP) iz vmesnika TUN ali drugih končnih točk tretjega sloja posreduje neposredno prek omrežnega vmesnika. Zahteva posebne pravice in je podprta v sistemih Linux, macOS, Windows (prek WinDivert), Android s korenskim dostopom in iOS z odstranjenimi sistemskimi omejitvami. Deluje tudi s postavko pravila usmerjanja [`preferred_by`](/configuration/route/rule/#preferred_by).

Glejte [Predhodno preverjanje ujemanja](/configuration/shared/pre-match/).

**6**:

Nova možnost [`network_namespaces`](/configuration/network-namespace/) določa omrežne imenske prostore sistema Linux za dohodne in odhodne povezave. Nanje se lahko z oznako sklicujete v novem polju [`netns`](/configuration/inbound/tun/#netns) za TUN in obstoječih poljih `netns` za [poslušanje](/configuration/shared/listen/#netns) in [povezovanje](/configuration/shared/dial/#netns).

Vrsta [`unshare`](/configuration/network-namespace/unshare/) ob zagonu ustvari imenski prostor brez korenskih pravic. Tako lahko sing-box brez korenskih pravic zagotovi vmesnik TUN (vključno z `auto_route` in `auto_redirect`) v imenskem prostoru, v katerega lahko vstopite z ukazom `nsenter`.

**7**:

Nova [storitev API za sing-box](/configuration/service/api/) je strežnik gRPC za spremljanje in upravljanje delujočega primerka sing-box. Ponuja enak vmesnik, kot ga lokalno uporabljajo grafični odjemalci. Omogoča pregled stanja storitve in dnevnikov, upravljanje skupin odhodnih povezav (izbiro in preizkuse URL-jev), nastavitev načina Clash in sledenje povezavam. Na voljo so tudi orodja za preizkušanje kakovosti omrežja, preizkuse STUN in opravila Tailscale. Z možnostjo [`dashboard`](/configuration/service/api/#dashboard) lahko storitev tudi prenese in posodobi [sing-box-dashboard](/configuration/service/api/#dashboard) ter ga ponudi neposredno na istih vratih, na katerih posluša.

Grafični odjemalci lahko upravljajo oddaljene primerke sing-box, v katerih deluje storitev API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) je nov spletni odjemalec za storitev API, ki ponuja skoraj enako uporabniško izkušnjo kot grafični odjemalci. Javni primerek je na voljo na naslovu <http://sing-box-dashboard.sagernet.org> (krajši naslov je dash.sing-box.app).

**8**:

Novi ukaz `sing-box api` je odjemalec za [storitev API](/configuration/service/api/) v ukazni vrstici. Omogoča enaka opravila kot grafični odjemalci in nadzorna plošča.

**9**:

Novi storitvi [strežnik USB/IP](/configuration/service/usbip-server/) in [odjemalec USB/IP](/configuration/service/usbip-client/) omogočata izvoz in uvoz naprav USB prek protokola [USB/IP](https://usbip.sourceforge.net/). Temeljita na knjižnici [sing-usbip](https://github.com/SagerNet/sing-usbip), ki dodaja podporo za priklop med delovanjem in ohranja združljivost s standardnim protokolom USB/IP. Izvoz lokalnih naprav, izbranih v konfiguraciji (`provider: default`), poteka prek ukazne vrstice v sistemih Linux, Windows in macOS ter zahteva skrbniške pravice (v sistemu macOS še različico, zgrajeno s CGO, in izklopljeno zaščito celovitosti sistema). Pri nastavitvi `provider: dynamic` naprave med delovanjem prek storitve API zagotovijo grafični odjemalci ali [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**10**:

Nova [storitev Hysteria Realm](/configuration/service/hysteria-realm/) pomaga vzpostaviti povezave Hysteria2 skozi NAT. Strežniki Hysteria2 za NAT se prijavijo v storitev Realm prek novega polja dohodne povezave [`realm`](/configuration/inbound/hysteria2/#realm), odjemalci pa se z njimi povežejo prek storitve Realm z novim poljem odhodne povezave [`realm`](/configuration/outbound/hysteria2/#realm). Možnost [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) omeji povezave s storitvijo Realm na eno različico IP, [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) pa prek UPnP ali NAT-PMP vzdržuje preslikavo vrat UDP na lokalnem prehodu.

**11**:

Odjemalci Hysteria2 pri povezovanju zdaj privzeto posnemajo rokovanje QUIC brskalnika Chrome, kar otežuje prepoznavanje prometa po prstnem odtisu rokovanja. Ker Chrome ne oglašuje podpore za Ed25519, rokovanje s strežniki s potrdili Ed25519 ne bo uspelo. Glejte [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Dodani sta tudi možnosti [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) in [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). Poleg vrste `salamander` je za prikrivanje prometa QUIC zdaj na voljo še vrsta `gecko` z nastavljivima možnostma [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) in [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Polja za ujemanje odgovorov ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) in [`response_extra`](/configuration/dns/rule/#response_extra)) preverjajo ujemanje z ovrednotenim odgovorom DNS. Omogoča jih novo polje [`match_response`](/configuration/dns/rule/#match_response), izpolni pa jih predhodno dejanje pravila DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Dejanje [`respond`](/configuration/dns/rule_action/#respond) lahko ovrednoteni odgovor tudi neposredno vrne.

Dejanje `evaluate` lahko vsakemu odgovoru dodeli oznako `tag`. Tako je lahko hkrati na voljo več ovrednotenih odgovorov, med katerimi lahko izbirate s pravili `match_response` z ustreznimi oznakami. Novo polje [`race`](/configuration/dns/rule_action/#race) omogoča vzporedno preverjanje pravil, odvisnih od odgovora. Uveljavi se prvo ujemajoče se pravilo, preostale poizvedbe pa se prekličejo. Možnost `speculative` lahko zažene poizvedbe `evaluate` in `route`, še preden se vzporedno preverjanje pravil konča.

V pravilih DNS smo opustili stara polja za filtriranje naslovov (`ip_cidr` in `ip_is_private` brez `match_response`), staro možnost `strategy` za dejanja pravil DNS in staro postavko `rule_set_ip_cidr_accept_empty`. Vse tri funkcije bodo odstranjene v različici sing-box 1.16.0. Glejte [Selitev](/migration/#selitev-polj-filtra-naslovov-na-ujemanje-odgovorov-migrate-address-filter-fields-to-response-matching).

**13**:

Polji `ip_version` in `query_type` v pravilih DNS ter polje `query_type` v naborih pravil, na katere se pravila sklicujejo, zdaj veljajo pri vsakem vrednotenju pravil DNS. To vključuje tudi notranje razreševanje domen brez določenega ciljnega strežnika DNS (na primer dejanje pravila usmerjanja `resolve` brez nastavitve `server`). Kombiniranje teh polj s katerim koli starim poljem DNS, opuščenim v točki **12**, v isti konfiguraciji DNS ni več podprto in se ob zagonu zavrne. Glejte [Selitev](/migration/#spremembe-vedenja-polj-ip_version-in-query_type-v-pravilih-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Preverjanje ujemanja z nabori pravil je bilo vedno opisano kot združeno preverjanje, pri katerem se polja pravil iz nabora obravnavajo kot del pravila, ki se nanj sklicuje. Ta opis je intuitiven le, če nabor vsebuje eno samo pravilo `default` brez `invert`. Združeno preverjanje je zdaj omejeno na ta primer. Vsak drug nabor, na katerega se sklicuje pravilo, se obravnava kot `other field` in se ujema, če se samostojno ujema katero koli njegovo pravilo. Ker je bilo prejšnje vedenje v popravljenih primerih dejansko nedoločeno, nepričakovano in težko razumljivo, menimo, da sprememba ne krši združljivosti s prejšnjimi različicami. Izjema so konfiguracije, ki so delovale, ne da bi njihovi avtorji vedeli, zakaj.

**15**:

Optimistični predpomnilnik DNS takoj vrne odgovor iz predpomnilnika, ki mu je veljavnost že potekla, in ga v ozadju osveži. S tem skrajša najdaljše odzivne čase pri ponavljajočih se poizvedbah. Omogočite ga z možnostjo [`optimistic`](/configuration/dns/#optimistic) v nastavitvah DNS, z novo možnostjo datoteke predpomnilnika [`store_dns`](/configuration/experimental/cache-file/#store_dns) pa se lahko ohrani tudi po ponovnem zagonu. Pri dejanjih pravil DNS in dejanju pravila usmerjanja `resolve` je za posamezne poizvedbe na voljo tudi polje [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

Možnost DNS `independent_cache` in možnost datoteke predpomnilnika `store_rdrc` (nadomešča jo `store_dns`) sta s tem opuščeni. Obe bosta odstranjeni v različici sing-box 1.16.0. Glejte [Selitev](/migration/#selitev-neodvisnega-predpomnilnika-dns-migrate-independent-dns-cache).

**16**:

Dodana je možnost [`dns.timeout`](/configuration/dns/#timeout), ki jo lahko za posamezno poizvedbo preglasite z [dejanjem pravila DNS](/configuration/dns/rule_action/#timeout) ali [dejanjem pravila usmerjanja `resolve`](/configuration/route/rule_action/#timeout). V [`domain_resolver`](/configuration/shared/dial/#domain_resolver) je dodano polje `timeout`.

**17**:

Novi [strežnik DNS tipa mDNS](/configuration/dns/server/mdns/) pošilja poizvedbe prek večvrstnega oddajanja v lokalnem omrežju. Privzeti [lokalni strežnik DNS](/configuration/dns/server/local/) razrešuje tudi `*.local.` in območja za povratno razreševanje lokalnih naslovov povezave IPv4/IPv6. Nova možnost [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) pri imenih gostiteljev z eno samo oznako odgovarja s podatki [razreševalnika sosedov](/configuration/shared/neighbor/).

Nova postavka pravila DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) se ujema z domenami, ki jih navedeni strežniki DNS štejejo med prednostna imena. Podprte vrste strežnikov so `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` in `resolved`.

**18**:

Nove postavke pravil omogočajo prepoznavanje naprav v lokalnem omrežju po naslovu MAC in imenu gostitelja prek [razreševanja sosedov](/configuration/shared/neighbor/). Podprte so v sistemih Linux in macOS ter v grafičnih odjemalcih za Android in macOS.

Glejte [Pravilo usmerjanja](/configuration/route/rule/#source_mac_address) in [Pravilo DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Za dohodno povezavo TUN sta dodani možnosti [`dns_mode`](/configuration/inbound/tun/#dns_mode) in [`dns_address`](/configuration/inbound/tun/#dns_address). Privzeti način `hijack` zdaj nastavi DNS vmesnika s sistemskim mehanizmom (`systemd-resolved` v sistemu Linux in DNS za posamezen vmesnik v sistemih Windows in Apple) ter vzpostavi sistemsko prestrezanje prometa DNS (pravilo `iproute2` v sistemu Linux, DNAT prek nftables ob omogočeni možnosti `auto_redirect` in filtre WFP v sistemu Windows ob omogočeni možnosti `strict_route`).

**20**:

Nova polja [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) in [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) v nastavitvah [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) določajo način preslikave in filtriranja NAT ter največje število sej UDP NAT za dohodne povezave TUN in TProxy ter končno točko WireGuard.

**21**:

Dejanje `sniff` zdaj deluje pri predhodnem preverjanju ujemanja za povezave UDP.

Glejte [Predhodno preverjanje ujemanja](/configuration/shared/pre-match/#sniff).

**22**:

Nova možnost najvišje ravni [`http_clients`](/configuration/shared/http-client/) določa odjemalce HTTP za večkratno uporabo (pogon, različico, način povezovanja, TLS ter parametre HTTP/2 in QUIC). Komponente, ki pošiljajo zahteve HTTP, zdaj sprejemajo vdelan objekt odjemalca HTTP ali oznako vnosa v `http_clients`. To velja za oddaljene nabore pravil, ponudnika potrdil ACME in Cloudflare Origin CA ter `verify_client_url` storitve DERP. S tem se nadomestijo polja za povezovanje in TLS, ki so bila prej vdelana v vsako komponento.

Možnost [`route.default_http_client`](/configuration/route/#default_http_client) izbere privzetega odjemalca za oddaljene nabore pravil. Stari način uporabe privzete odhodne povezave, kadar je `http_clients` povsem prazen, je opuščen. Skupaj s staro možnostjo `download_detour` za oddaljene nabore pravil bo odstranjen v različici sing-box 1.16.0.

**23**:

Parametri za [HTTP/2](/configuration/shared/http2/) in [QUIC](/configuration/shared/quic/) so zdaj skupni odhodnim povezavam, ki temeljijo na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)), in odjemalcem HTTP, ki uporabljajo HTTP/2 ali HTTP/3.

S tem so opuščena polja `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` in `disable_mtu_discovery` za prilagajanje delovanja protokola Hysteria v1. Odstranjena bodo v različici sing-box 1.16.0.

**24**:

Vdelane možnosti ACME v nastavitvah TLS so opuščene. Nadomešča jih sistem [ponudnikov potrdil](/configuration/shared/certificate-provider/), na katerega se sklicujete z novim poljem TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Ponudnik [ACME](/configuration/shared/certificate-provider/acme/) ima nove možnosti `account_key`, `key_type`, `profile` (vključno s potrdili za naslove IP) in `http_client`, ponudniki [izziva DNS-01](/configuration/shared/dns01_challenge/) pa možnosti `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` in `override_domain`. Glejte [Selitev](/migration/#selitev-vdelanega-acme-na-ponudnika-potrdil-migrate-inline-acme-to-certificate-provider).

**25**:

Glejte [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) in [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Dodani sta polji [`spoof`](/configuration/shared/tls/#spoof) in [`spoof_method`](/configuration/shared/tls/#spoof_method) za odhodne povezave TLS ter polji [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) in [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) za dejanja pravil usmerjanja. Ko je funkcija omogočena, se pred pravim rokovanjem pošlje ponarejeno sporočilo ClientHello z dovoljenim imenom SNI, da zavede vmesne naprave, ki filtrirajo promet po SNI. V sistemih Linux in macOS potrebujete pravici `CAP_NET_RAW` in `CAP_NET_ADMIN` ali korenski dostop, v sistemu Windows pa skrbniške pravice (ARM64 ni podprt).

**27**:

Nova vrednost `windows` polja [`engine`](/configuration/shared/tls/#engine) za odhodne povezave TLS v sistemu Windows z gradnjo 17763 ali novejšo usmeri rokovanje TLS prek vmesnika SSPI v Schannel.

Nova vrednost `apple` polja `engine` za odhodne povezave TLS usmeri rokovanje TLS prek `Network.framework`, nova vrednost `apple` [polja `engine` odjemalca HTTP](/configuration/shared/http-client/#engine) pa zahteve HTTP prek `NSURLSession`.

**28**:

Novo polje [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) zažene strežnik Tailscale SSH na vratih 22 omrežja tailnet. Dostop nadzoruje seznam ACL za SSH v skrbniški konzoli Tailscale.

Končne točke [Tailscale](/configuration/endpoint/tailscale/) zdaj podpirajo tudi [Taildrop](https://tailscale.com/kb/1106/taildrop). Prejete datoteke se shranijo v imenik, določen z možnostjo [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Datoteke lahko pošiljate in upravljate v grafičnih odjemalcih, na nadzorni plošči ali z ukazom `sing-box api`.

**29**:

Za konfiguracijo sing-box je zdaj na voljo [shema JSON](/configuration/schema/), ki omogoča dopolnjevanje in preverjanje veljavnosti v združljivih urejevalnikih. Z novim poljem najvišje ravni `$schema` lahko izberete shemo, objavljeno z dokumentacijo, novi ukaz `sing-box schema` pa ustvari shemo, ki ustreza trenutni izvršljivi datoteki in oznakam njene gradnje.

**30**:

Polje [`tag`](/configuration/rule-set/#tag) nabora pravil zdaj sprejme seznam oznak, s katerim lahko hkrati določite več naborov pravil z enakimi preostalimi nastavitvami. Ograda `{tag}` v polju `path` ali `url` se nadomesti z vsako posamezno oznako. Nova možnost [`initial_path`](/configuration/rule-set/#initial_path) zagotavlja začetno vsebino za oddaljene nabore pravil.

**31**:

Novi odjemalec [sing-box for Desktop](/clients/desktop/) ponuja enako izkušnjo kot drugi standardni grafični odjemalci sing-box. Na voljo je za Windows 10 ali novejši (x64/x86/arm64) in Linux (x64/arm64/armv7l). Prenesete ga lahko s strani [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Na voljo je nova različica odjemalca [sing-box for Apple](/clients/apple/) za naprave iOS z odstranjenimi sistemskimi omejitvami. Na strani [GitHub Releases](https://github.com/SagerNet/sing-box/releases) jo lahko prenesete kot paket `.deb` za iOS 15.0 ali novejši z načinom rootless jailbreak (`SFI-iphoneos-arm64.deb`). V primerjavi z različicama iz trgovine App Store in programa TestFlight omogoča tudi zagon [strežnika Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) v napravi in [preverjanje ujemanja procesov](/configuration/route/rule/#process_name) v pravilih usmerjanja in DNS.

**33**:

Paketi za Linux in slike Docker so zdaj objavljeni v štirih kanalih. To so `sing-box`/`latest` (stabilna izdaja), `sing-box-beta`/`latest-beta` (predizdaja stabilne različice), `sing-box-testing`/`latest-testing` (preizkusna veja) in `sing-box-oldstable`/`latest-oldstable` (prejšnja stabilna veja).

**34**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.14.0 potreben vsaj Go 1.25.

#### 1.14.0-rc.5

* Popravki in izboljšave

#### 1.13.21

* Popravki in izboljšave

#### 1.14.0-rc.4

* Popravki in izboljšave

#### 1.13.20

* Popravki in izboljšave

#### 1.14.0-rc.2

* Odjemalci za platforme Apple so preseljeni na nov razvijalski račun Apple **1**
* Popravki in izboljšave

**1**:

Pri samostojnem odjemalcu za macOS se profili in nastavitve ne prenesejo samodejno. Glejte [Selitev](/migration/#selitev-podatkov-samostojnega-odjemalca-za-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Popravki in izboljšave

#### 1.13.19

* Popravki in izboljšave

#### 1.14.0-beta.16

* Popravki in izboljšave

#### 1.14.0-beta.15

* Dodan ukaz `api` **1**
* Dodana podpora za Taildrop **2**
* Dodana možnost `listen_port` za končno točko Tailscale
* Popravki in izboljšave

**1**:

Novi ukaz `sing-box api` je odjemalec za [storitev API](/configuration/service/api/) v ukazni vrstici. Omogoča enaka opravila kot grafični odjemalci in nadzorna plošča.

**2**:

Končne točke [Tailscale](/configuration/endpoint/tailscale/) zdaj podpirajo [Taildrop](https://tailscale.com/kb/1106/taildrop), funkcijo omrežja Tailscale za skupno rabo datotek. Prejete datoteke se shranijo v imenik, določen z novo možnostjo [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (privzeto `Taildrop`). Datoteke lahko pošiljate in upravljate v grafičnih odjemalcih, na nadzorni plošči ali z novim ukazom `sing-box api`.

#### 1.14.0-beta.14

* Popravki in izboljšave

#### 1.13.18

* Posodobitev naiveproxy na različico v150.0.7871.63-1
* Popravki in izboljšave

#### 1.14.0-beta.10

* Popravki in izboljšave

#### 1.14.0-beta.7

* Dodano posnemanje prstnega odtisa QUIC brskalnika Chrome za Hysteria2 **1**
* Posodobitev quic-go na različico v0.61.0
* Posodobitev tailscale na različico v1.102.1
* Posodobitev gvisor na različico 20260727.0
* Popravki in izboljšave

**1**:

Odjemalci Hysteria2 pri povezovanju zdaj privzeto posnemajo rokovanje QUIC brskalnika Chrome, kar otežuje prepoznavanje prometa po prstnem odtisu rokovanja. Ker Chrome ne oglašuje podpore za Ed25519, rokovanje s strežniki s potrdili Ed25519 ne bo uspelo. Glejte [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Zahteve AnyTLS privzeto ne vsebujejo več metapodatkov odjemalca **1**
* Posodobitev naiveproxy na različico v150.0.7871.63-1
* Popravki in izboljšave

**1**:

Ugotovili smo, da odjemalec AnyTLS pošilja metapodatke, ki jih **odprtokodni strežnik ne uporablja**. Po nekaterih poročilih jih ponudniki uporabljajo za profiliranje in diskriminacijo uporabnikov. Privzeto zdaj ta polja pustimo prazna, njihovo vsebino pa lahko prilagodite. Glejte [Metapodatki odjemalca AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Zahteve AnyTLS privzeto ne vsebujejo več metapodatkov odjemalca **1**
* Popravki in izboljšave

**1**:

Ugotovili smo, da odjemalec AnyTLS pošilja metapodatke, ki jih **odprtokodni strežnik ne uporablja**. Po nekaterih poročilih jih ponudniki uporabljajo za profiliranje in diskriminacijo uporabnikov. Privzeto zdaj ta polja pustimo prazna, njihovo vsebino pa lahko prilagodite. Glejte [Metapodatki odjemalca AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Popravki in izboljšave

#### 1.13.15

* Popravki in izboljšave

#### 1.14.0-beta.2

* Dodana podpora za [shemo JSON](/configuration/schema/) **1**
* Popravki in izboljšave

**1**:

Za konfiguracijo sing-box je zdaj na voljo shema JSON, ki omogoča dopolnjevanje in preverjanje veljavnosti v združljivih urejevalnikih. Z novim poljem najvišje ravni `$schema` lahko izberete shemo, objavljeno z dokumentacijo, novi ukaz `sing-box schema` pa ustvari shemo, ki ustreza trenutni izvršljivi datoteki in oznakam njene gradnje.

Izboljšali smo tudi urejevalnik JSON v grafičnih odjemalcih za macOS, Android, Windows in Linux ter dodali podporo za dopolnjevanje na podlagi sheme.

#### 1.14.0-beta.1

* Popravljeno prej nedoločeno vedenje pri preverjanju ujemanja z nabori pravil **1**
* Dodana podpora za vzporedno vrednotenje odgovorov DNS **2**
* Popravki in izboljšave

**1**:

Preverjanje ujemanja z nabori pravil je bilo vedno opisano kot združeno preverjanje, pri katerem se polja pravil iz nabora obravnavajo kot del pravila, ki se nanj sklicuje. Ta opis je intuitiven le, če nabor vsebuje eno samo pravilo `default` brez `invert`. Združeno preverjanje je zdaj omejeno na ta primer. Vsak drug nabor, na katerega se sklicuje pravilo, se obravnava kot `other field` in se ujema, če se samostojno ujema katero koli njegovo pravilo. Ker je bilo prejšnje vedenje v popravljenih primerih dejansko nedoločeno, nepričakovano in težko razumljivo, menimo, da sprememba ne krši združljivosti s prejšnjimi različicami. Izjema so konfiguracije, ki so delovale, ne da bi njihovi avtorji vedeli, zakaj.

**2**:

Dejanje [`evaluate`](/configuration/dns/rule_action/#evaluate) lahko zdaj vsakemu odgovoru dodeli oznako `tag`. Tako je lahko hkrati na voljo več ovrednotenih odgovorov, med katerimi lahko izbirate s pravili [`match_response`](/configuration/dns/rule/#match_response) z ustreznimi oznakami. Novo polje [`race`](/configuration/dns/rule_action/#race) omogoča vzporedno preverjanje pravil, odvisnih od odgovora. Uveljavi se prvo ujemajoče se pravilo, preostale poizvedbe pa se prekličejo. Nova možnost `speculative` lahko zažene poizvedbe `evaluate` in `route`, še preden se vzporedno preverjanje pravil konča. Tako se zmanjša zakasnitev, vendar lahko nekatere poizvedbe ostanejo neizkoriščene.

#### 1.14.0-alpha.50

* Izboljšana združljivost z drugimi izvedbami OpenVPN **1**
* Izboljšana združljivost z drugimi izvedbami OpenConnect **2**
* Dodana podpora za preverjanje gostitelja Fortinet **3**
* Popravki in izboljšave

**1**:

Odjemalec in strežnik OpenVPN sta zdaj združljiva z več obstoječimi namestitvami. Podpirata način s statičnim ključem, dodatne starejše šifre in zgoščevalne algoritme ter preverjanje namena potrdila, uporabe ključa, razširjene uporabe ključa in profila potrdila po pravilih OpenVPN. Podpirata tudi več možnosti OpenVPN za naslavljanje v predoru, izračun MSS, okna za zaščito pred ponovitvami, časovnike in ponovno pogajanje TLS. Novi [strežnik DNS za OpenVPN](/configuration/dns/server/openvpn/) lahko uporablja sodobne in starejše možnosti DNS, ki jih posredujejo strežniki OpenVPN. Strežnik sing-box lahko posreduje obe obliki.

**2**:

Odjemalec OpenConnect zdaj podpira obstoječe seje preverjanja pristnosti, preverjanje pristnosti z žetonom OIDC Bearer, dodatna polja za identiteto platforme in mobilnih naprav AnyConnect, stiskanje za AnyConnect ter nastavitve za MTU, DPD, čas ponovne povezave, ohranjanje povezave TCP, zaupanje pri TLS in pripenjanje potrdil. Novi [strežnik DNS za OpenConnect](/configuration/dns/server/openconnect/) lahko uporablja posredovane razreševalnike za razdeljeni DNS in po želji tudi posredovane splošne razreševalnike.

**3**:

Končna točka [odjemalec OpenConnect](/configuration/endpoint/openconnect/) lahko zdaj z novo možnostjo [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) pošlje rezultate preverjanja gostitelja Fortinet.

#### 1.14.0-alpha.48

* Dodana podpora za enotno prijavo v AnyConnect **1**
* Dodana podpora za Linux v [namiznem odjemalcu](/clients/desktop/) **2**
* Popravki in izboljšave

**1**:

Končna točka [odjemalec OpenConnect](/configuration/endpoint/openconnect/) zdaj podpira enotno prijavo (SSO) za strežnike Cisco AnyConnect prek grafičnih odjemalcev sing-box.

**2**:

Odjemalec [sing-box for Desktop](/clients/desktop/) je zdaj na voljo za Linux (x64/arm64/armv7l) na strani [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Dodana podpora za odjemalca in strežnik OpenVPN **1**
* Dodana podpora za odjemalca OpenConnect **2**
* Popravki in izboljšave

**1**:

Novi končni točki [odjemalec OpenVPN](/configuration/endpoint/openvpn-client/) in [strežnik OpenVPN](/configuration/endpoint/openvpn-server/) sta združljivi s standardnimi odjemalci in strežniki OpenVPN. Interaktivno preverjanje pristnosti odjemalca je na voljo v grafičnih odjemalcih sing-box in na [nadzorni plošči](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Nova končna točka [odjemalec OpenConnect](/configuration/endpoint/openconnect/) podpira strežnike VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure in Juniper Network Connect. Interaktivno preverjanje pristnosti je na voljo v grafičnih odjemalcih sing-box in na [nadzorni plošči](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Dodana podpora za več oznak v naborih pravil **1**
* Dodane nove možnosti za NAT pri prometu UDP **2**
* Popravki in izboljšave

**1**:

Polje [`tag`](/configuration/rule-set/#tag) nabora pravil zdaj sprejme seznam oznak, s katerim lahko hkrati določite več naborov pravil z enakimi preostalimi nastavitvami. Ograda `{tag}` v polju `path` ali `url` se nadomesti z vsako posamezno oznako.

**2**:

Nova polja [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) in [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) v nastavitvah [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) določajo način preslikave in filtriranja NAT ter največje število sej UDP NAT za dohodne povezave TUN in TProxy ter končno točko WireGuard.

#### 1.14.0-alpha.45

* Izboljšan odjemalec za Windows **1**
* Popravki in izboljšave

**1**:

[Odjemalec za Windows](/clients/desktop/) zdaj vključuje program za posodabljanje in podpira skupno rabo profilov sing-box in datotek JSON prek sistemske funkcije Windows. Popravljen je tudi terminal Tailscale SSH. [Strežnik Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) lahko v grafičnem odjemalcu zdaj odpre seje za katerega koli lokalnega uporabnika. V ukazni vrstici je še vedno omejen na uporabnika, pod katerim se izvaja sing-box. Konfiguracije, ki uporabljajo pravice, nepovezane z omrežjem, se zdaj privzeto zavrnejo. Dovolite jih lahko v nevarnem načinu.

#### 1.14.0-alpha.44

* Predstavljamo [novega odjemalca za Windows](/clients/desktop/) **1**
* Popravki in izboljšave

**1**:

Novi [odjemalec za Windows](/clients/desktop/) ponuja enako izkušnjo kot drugi standardni grafični odjemalci sing-box. Na voljo je za Windows 10 ali novejši (x64/x86/arm64). Namestitveni program lahko prenesete s strani [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Dodana podpora za omrežne imenske prostore **1**
* Popravki in izboljšave

**1**:

Nova možnost [`network_namespaces`](/configuration/network-namespace/) določa omrežne imenske prostore sistema Linux za dohodne in odhodne povezave. Nanje se lahko z oznako sklicujete v novem polju [`netns`](/configuration/inbound/tun/#netns) za TUN in obstoječih poljih `netns` za [poslušanje](/configuration/shared/listen/#netns) in [povezovanje](/configuration/shared/dial/#netns).

Vrsta [`unshare`](/configuration/network-namespace/unshare/) ob zagonu ustvari imenski prostor brez korenskih pravic. Tako lahko sing-box brez korenskih pravic zagotovi vmesnik TUN (vključno z `auto_route` in `auto_redirect`) v imenskem prostoru, v katerega lahko vstopite z ukazom `nsenter`.

#### 1.14.0-alpha.42

* Popravki in izboljšave

#### 1.14.0-alpha.41

* Dodana podpora za povezavo bridge v sistemu Windows **1**
* Dodana podpora za `preferred_by` pri povezavi bridge **2**
* Dodana možnost omejitve različice IP za Hysteria2 Realm **3**
* Dodana preslikava vrat za Hysteria2 Realm **4**
* Popravki in izboljšave

**1**:

Odhodna povezava [`bridge`](/configuration/outbound/bridge/) je zdaj podprta v sistemu Windows. Uporablja WinDivert in zahteva skrbniške pravice.

**2**:

Odhodna povezava [`bridge`](/configuration/outbound/bridge/) zdaj deluje s postavko pravila usmerjanja [`preferred_by`](/configuration/route/rule/#preferred_by). Priporočamo, da v pravilu `route` uporabite `preferred_by` kot pogoj, saj se ujema le pri [predhodnem preverjanju ujemanja](/configuration/shared/pre-match/) in izključuje lokalne naslove, ki jih ni mogoče usmerjati.

**3**:

Novo polje [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) za dohodne in odhodne povezave omeji povezave prek storitve Realm (STUN, prebijanje NAT in tako vzpostavljeno pot QUIC) na eno različico IP.

**4**:

Novo polje [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) za dohodne in odhodne povezave prek UPnP ali NAT-PMP vzdržuje preslikavo vrat UDP na lokalnem prehodu. S tem izboljša zanesljivost prebijanja NAT za prehodi, ki to podpirajo.

#### 1.14.0-alpha.40

* Dodana odhodna povezava bridge **1**
* Popravki in izboljšave

**1**:

Nova odhodna povezava `bridge` je ustreznica povezave `direct` na tretjem sloju. Promet tretjega sloja (TCP, UDP in ICMP) iz vmesnika TUN ali drugih končnih točk tretjega sloja posreduje neposredno prek omrežnega vmesnika brez pretvorbe s tretjega na četrti sloj. Zahteva posebne pravice in je podprta v sistemih Linux, macOS, Android s korenskim dostopom in iOS z odstranjenimi sistemskimi omejitvami.

Glejte [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Dodana podpora za posredovanje na tretjem sloju **1**
* Popravki in izboljšave

**1**:

Na podlagi podpore za posredovanje prometa ICMP, uvedene v različici sing-box 1.13.0, je zdaj mogoče promet TCP in UDP iz dohodnih povezav na tretjem sloju (TUN, WireGuard in Tailscale) neposredno posredovati končnim točkam WireGuard in Tailscale na istem sloju, brez pretvorbe s tretjega na četrti sloj.

Glejte [Predhodno preverjanje ujemanja](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Dodana podpora za protokol Snell **1**
* Popravki in izboljšave

**1**:

Pri Surge menijo, da lahko z zaprto izvorno kodo in omejeno razširjenostjo ohranijo protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) neopazen, vendar leta 2026 to ni več mogoče. Snell ima še vedno prednosti, ki jih drugi protokoli z navidezno naključnim prometom nimajo. Omogoča multipleksiranje s popolno semantiko TCP in raznolike značilnosti prometa. Da ne bi znova izumljali kolesa, smo ga [implementirali v jeziku Go](https://github.com/SagerNet/sing-snell). Podprte so vse funkcije razen proxyja QUIC iz različice v5. Delovanje je čim bolj usklajeno z uradno izvedbo, zmogljivost pa je vsaj enaka.

Glejte [Dohodna povezava Snell](/configuration/inbound/snell/) in [Odhodna povezava Snell](/configuration/outbound/snell/).

#### 1.13.14

* Popravki in izboljšave

#### 1.14.0-alpha.33

* Dodana izdaja za naprave iOS z odstranjenimi sistemskimi omejitvami (jailbreak) **1**
* Popravki in izboljšave

**1**:

Na voljo je nova različica odjemalca [sing-box for Apple](/clients/apple/) za naprave iOS z odstranjenimi sistemskimi omejitvami. Na strani [GitHub Releases](https://github.com/SagerNet/sing-box/releases) jo lahko prenesete kot paket `.deb` za iOS 15.0 ali novejši z načinom rootless jailbreak (`SFI-iphoneos-arm64.deb`). V primerjavi z različicama iz trgovine App Store in programa TestFlight omogoča tudi zagon [strežnika Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) v napravi in [preverjanje ujemanja procesov](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` in podobno) v pravilih usmerjanja in DNS.

#### 1.14.0-alpha.32

* Dodana podpora za nadzorno ploščo v storitvi API **1**
* Dodana storitev USB/IP **2**
* Popravki in izboljšave

**1**:

[Storitev API za sing-box](/configuration/service/api/) lahko zdaj z novo možnostjo [`dashboard`](/configuration/service/api/#dashboard) prenese in posodobi [sing-box-dashboard](/configuration/service/api/#dashboard) ter ga ponudi neposredno na istih vratih, na katerih posluša.

**2**:

Novi storitvi [strežnik USB/IP](/configuration/service/usbip-server/) in [odjemalec USB/IP](/configuration/service/usbip-client/) omogočata izvoz in uvoz naprav USB prek protokola [USB/IP](https://usbip.sourceforge.net/). Temeljita na knjižnici [sing-usbip](https://github.com/SagerNet/sing-usbip), ki dodaja podporo za priklop med delovanjem in ohranja združljivost s standardnim protokolom USB/IP. Izvoz lokalnih naprav, izbranih v konfiguraciji (`provider: default`), poteka prek ukazne vrstice v sistemih Linux, Windows in macOS ter zahteva skrbniške pravice (v sistemu macOS še različico, zgrajeno s CGO, in izklopljeno zaščito celovitosti sistema). Pri nastavitvi `provider: dynamic` naprave med delovanjem prek storitve API zagotovijo grafični odjemalci za macOS in Android ali [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.31

* Popravki in izboljšave

#### 1.14.0-alpha.30

* Predstavljamo storitev API za sing-box **1**
* Predstavljamo oddaljeno upravljanje v odjemalcih za Apple in Android **2**
* Predstavljamo sing-box Dashboard **3**
* Popravki in izboljšave

**1**:

Nova [storitev API za sing-box](/configuration/service/api/) je strežnik gRPC za spremljanje in upravljanje delujočega primerka sing-box. Ponuja enak vmesnik, kot ga lokalno uporabljajo grafični odjemalci. Omogoča pregled stanja storitve in dnevnikov, upravljanje skupin odhodnih povezav (izbiro in preizkuse URL-jev), nastavitev načina Clash in sledenje povezavam. Na voljo so tudi orodja za preizkušanje kakovosti omrežja, preizkuse STUN in opravila Tailscale.

**2**:

Grafični odjemalci za platforme Apple in Android lahko zdaj upravljajo oddaljene primerke sing-box, v katerih deluje storitev API. Oddaljene strežnike (URL in skrivnost) upravljate v nastavitvah. Nato lahko na nadzorni plošči in straneh z dnevniki, povezavami, skupinami in orodji preklapljate med lokalno storitvijo in oddaljenimi primerki.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) je nov spletni odjemalec za storitev API, ki ponuja skoraj enako uporabniško izkušnjo kot grafični odjemalci. Javni primerek je na voljo na naslovu <http://sing-box-dashboard.sagernet.org> (krajši naslov je dash.sing-box.app).

#### 1.14.0-alpha.29

* Popravki in izboljšave

#### 1.13.13

* Popravki in izboljšave

#### 1.14.0-alpha.27

* Dodan strežnik Tailscale SSH **1**
* Popravki in izboljšave

**1**:

Končnim točkam [Tailscale](/configuration/endpoint/tailscale/#ssh_server) je dodano polje [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), ki zažene strežnik Tailscale SSH na vratih 22 omrežja tailnet. Dostop nadzoruje seznam ACL za SSH v skrbniški konzoli Tailscale, ki vsako povezavo preslika na lokalnega uporabnika (delovanje je odvisno od platforme, iOS in tvOS še nista podprta). Vrednost je lahko `true` (enakovredno `{ "enabled": true }`) ali objekt, ki dodatno določa [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) in [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Dodano prikrivanje gecko za Hysteria2 **1**
* Popravki in izboljšave

**1**:

Za [dohodne](/configuration/inbound/hysteria2/#obfstype) in [odhodne povezave Hysteria2](/configuration/outbound/hysteria2/#obfstype) je poleg obstoječe vrste `salamander` na voljo nova vrsta prikrivanja prometa QUIC `gecko`. Gecko podpira nastavljivi polji [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (privzeto 512) in [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (privzeto 1200).

#### 1.14.0-alpha.25

* Preklicana opustitev polj za povezovanje pri končnih točkah Tailscale in odstranjeno polje `control_http_client` **1**
* Popravki in izboljšave

**1**:

Polje `control_http_client` za končne točke [Tailscale](/configuration/endpoint/tailscale/), uvedeno v različici `1.14.0-alpha.13`, je odstranjeno. Opustitev [polj za povezovanje](/configuration/endpoint/tailscale/#polja-za-povezovanje-dial-fields) je preklicana.

#### 1.13.12

* Posodobitev naiveproxy na različico v148.0.7778.96-1
* Popravki in izboljšave

#### 1.14.0-alpha.22

* Dodani storitev Hysteria Realm in podpora za prehajanje skozi NAT v protokolu Hysteria2 **1**
* Popravki in izboljšave

**1**:

Nova [storitev Hysteria Realm](/configuration/service/hysteria-realm/) pomaga vzpostaviti povezave Hysteria2 skozi NAT. Strežniki Hysteria2 za NAT se prijavijo v storitev Realm prek novega polja dohodne povezave [`realm`](/configuration/inbound/hysteria2/#realm), odjemalci pa se z njimi povežejo prek storitve Realm z novim poljem odhodne povezave [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Omogočena prilagoditev načina DNS za TUN in privzeto prestrezanje prometa DNS na vmesniku **1**
* Dodan strežnik DNS tipa mDNS **2**
* Dodana postavka pravila DNS `preferred_by` **3**
* Lokalni strežnik DNS zdaj podpira razreševanje imen gostiteljev na podlagi sosedov **4**
* Posodobitev NaiveProxy na različico 148.0.7778.96-1
* Več metod ponarejanja prometa TLS in podpora za dejanja pravil usmerjanja **5**
* Popravki in izboljšave

**1**:

Za dohodno povezavo TUN sta dodani možnosti [`dns_mode`](/configuration/inbound/tun/#dns_mode) in [`dns_address`](/configuration/inbound/tun/#dns_address). Privzeti način `hijack` zdaj nastavi DNS vmesnika s sistemskim mehanizmom (`systemd-resolved` v sistemu Linux in DNS za posamezen vmesnik v sistemih Windows in Apple) ter vzpostavi sistemsko prestrezanje prometa DNS (pravilo `iproute2` v sistemu Linux, DNAT prek nftables ob omogočeni možnosti `auto_redirect` in filtre WFP v sistemu Windows ob omogočeni možnosti `strict_route`).

**2**:

Novi [strežnik DNS tipa mDNS](/configuration/dns/server/mdns/) pošilja poizvedbe prek večvrstnega oddajanja v lokalnem omrežju. Privzeti [lokalni strežnik DNS](/configuration/dns/server/local/) razrešuje tudi `*.local.` in območja za povratno razreševanje lokalnih naslovov povezave IPv4/IPv6.

**3**:

Nova postavka pravila DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) se ujema z domenami, ki jih navedeni strežniki DNS štejejo med prednostna imena. Podprte vrste strežnikov so `hosts`, `local`, `mdns`, `tailscale` in `resolved`. Na straneh s primeri za [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) in [Resolved](/configuration/dns/server/resolved/) se zdaj uporablja ta postavka pravila namesto prejšnjega vzorca `evaluate` + `ip_accept_any` + `respond`.

**4**:

Lokalnemu strežniku DNS je dodana možnost [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Za gostitelje z eno oznako pred eno od navedenih pripon (vsaka se začne z `.`) se na poizvedbe A/AAAA odgovarja s podatki [razreševalnika sosedov](/configuration/shared/neighbor/) namesto nadrejenega strežnika (na primer `[".", ".lan"]`).

**5**:

Dodane so [metode ponarejanja](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` in `wrong-timestamp` ter polji [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) in [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) za dejanja pravil usmerjanja. Tako lahko ponarejanje prometa TLS nastavite za posamezno pravilo brez nastavitev TLS za odhodne povezave.

#### 1.14.0-alpha.20

* Popravki in izboljšave

#### 1.14.0-alpha.19

* Pri oblikovanju se komentarji ohranijo
* Dodane možnosti izbire šifre, algoritma MAC in algoritma za izmenjavo ključev za odhodne povezave SSH **1**
* Dodane možnosti za nastavitev časovne omejitve poizvedb DNS **2**
* Popravki in izboljšave

**1**:

Glejte [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Dodana je možnost [`dns.timeout`](/configuration/dns/#timeout), ki jo lahko za posamezno poizvedbo preglasite z [dejanjem pravila DNS](/configuration/dns/rule_action/#timeout) ali [dejanjem pravila usmerjanja `resolve`](/configuration/route/rule_action/#timeout). V [`domain_resolver`](/configuration/shared/dial/#domain_resolver) je dodano polje `timeout`.

#### 1.14.0-alpha.18

* Dodan pogon TLS za Windows **1**
* Popravki in izboljšave

**1**:

Nova vrednost `windows` polja [`engine`](/configuration/shared/tls/#engine) za odhodne povezave TLS usmeri rokovanje TLS prek vmesnika SSPI v Schannel. Na voljo je samo v sistemu Windows z gradnjo 17763 ali novejšo (Windows 10 različice 1809, Windows Server 2019 ali novejši). Pogajanje za TLS 1.3 je podprto šele od Windows 11 in Windows Server 2022.

#### 1.13.11

* Odpravljena napaka pri iskanju procesov, uvedena v različici 1.13.9
* Popravki in izboljšave

#### 1.14.0-alpha.16

* Dodana podpora za profile ACME za potrdila za naslove IP **1**
* Popravki in izboljšave

**1**:

Glejte [Ponudnik potrdil ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Odpravljena napaka pri iskanju procesov, uvedena v različici 1.13.9

#### 1.14.0-alpha.15

* Dodana podpora za iskalne domene v Tailscale DNS **1**
* Popravki in izboljšave

**1**:

Glejte [Strežnik DNS za Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Popravki in izboljšave

#### 1.14.0-alpha.13

* Poenoten odjemalec HTTP **1**
* Dodana pogona HTTP in TLS za platforme Apple **2**
* Poenoteni parametri za HTTP/2 in QUIC **3**
* Dodana možnost ponarejanja prometa TLS **4**
* Popravki in izboljšave

**1**:

Nova možnost najvišje ravni [`http_clients`](/configuration/shared/http-client/) določa odjemalce HTTP za večkratno uporabo (pogon, različico, način povezovanja, TLS ter parametre HTTP/2 in QUIC). Komponente, ki pošiljajo zahteve HTTP, zdaj sprejemajo vdelan objekt odjemalca HTTP ali oznako vnosa v `http_clients`. To velja za oddaljene nabore pravil, ponudnika potrdil ACME in Cloudflare Origin CA, `verify_client_url` storitve DERP in `control_http_client` za Tailscale. S tem se nadomestijo polja za povezovanje in TLS, ki so bila prej vdelana v vsako komponento.

Možnost [`route.default_http_client`](/configuration/route/#default_http_client) izbere privzetega odjemalca HTTP za oddaljene nabore pravil. Če je prazna, se uporabi prvi vnos v `http_clients`. Stari način uporabe privzete odhodne povezave, kadar je `http_clients` povsem prazen, je opuščen. Skupaj s staro možnostjo `download_detour` za oddaljene nabore pravil in starimi polji za povezovanje pri končnih točkah Tailscale bo odstranjen v različici sing-box 1.16.0.

**2**:

Na platformah Apple je novi pogon `apple` na voljo na dveh neodvisnih mestih.

* [Polje `engine` odjemalca HTTP](/configuration/shared/http-client/#engine) usmeri zahteve HTTP prek `NSURLSession`.
* Polje [`engine`](/configuration/shared/tls/#engine) za odhodne povezave TLS usmeri rokovanje TLS pri neposrednih povezavah odjemalca TLS prek TCP skozi `Network.framework`.

Omejitve platform za oba pogona so opisane pri posameznem polju.

**3**:

Parametri za [HTTP/2](/configuration/shared/http2/) in [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) so zdaj skupni odhodnim povezavam, ki temeljijo na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)), in odjemalcem HTTP, ki uporabljajo HTTP/2 ali HTTP/3.

S tem so opuščena polja `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` in `disable_mtu_discovery` za prilagajanje delovanja protokola Hysteria v1. Odstranjena bodo v različici sing-box 1.16.0.

**4**:

Dodani sta polji [`spoof`](/configuration/shared/tls/#spoof) in [`spoof_method`](/configuration/shared/tls/#spoof_method) za odhodne povezave TLS. Ko je funkcija omogočena, se pred pravim rokovanjem pošlje ponarejeno sporočilo ClientHello z dovoljenim imenom SNI, da zavede vmesne naprave, ki filtrirajo promet po SNI. V sistemih Linux in macOS sta potrebni pravici `CAP_NET_RAW` in `CAP_NET_ADMIN` ali korenski dostop, v sistemu Windows pa skrbniške pravice (ARM64 ni podprt). Imena strežnikov, navedena v obliki naslova IP, se zavrnejo.

#### 1.14.0-alpha.12

* Strežnik DNS fake-ip zdaj pravilno vrne SUCCESS, kadar vrsta naslova ni nastavljena
* Popravki in izboljšave

#### 1.13.8

* Posodobitev naiveproxy na različico v147.0.7727.49-1
* Strežnik DNS fake-ip zdaj pravilno vrne SUCCESS, kadar vrsta naslova ni nastavljena
* Popravki in izboljšave

#### 1.14.0-alpha.11

* Dodano optimistično predpomnjenje DNS **1**
* Posodobitev NaiveProxy na različico 147.0.7727.49
* Popravki in izboljšave

**1**:

Optimistični predpomnilnik DNS takoj vrne odgovor iz predpomnilnika, ki mu je veljavnost že potekla, in ga v ozadju osveži. S tem skrajša najdaljše odzivne čase pri ponavljajočih se poizvedbah. Omogočite ga z možnostjo [`optimistic`](/configuration/dns/#optimistic) v nastavitvah DNS, z novo možnostjo datoteke predpomnilnika [`store_dns`](/configuration/experimental/cache-file/#store_dns) pa se lahko ohrani tudi po ponovnem zagonu. Pri dejanjih pravil DNS in dejanju pravila usmerjanja `resolve` je za posamezne poizvedbe na voljo tudi polje [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

Možnost DNS `independent_cache` in možnost datoteke predpomnilnika `store_rdrc` (nadomešča jo `store_dns`) sta s tem opuščeni. Obe bosta odstranjeni v različici sing-box 1.16.0. Glejte [Selitev](/migration/#selitev-neodvisnega-predpomnilnika-dns-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Dodani dejanje pravila DNS `evaluate` in polja za ujemanje odgovorov **1**
* `ip_version` in `query_type` zdaj veljata tudi za notranje poizvedbe DNS **2**
* Dodana postavka `package_name_regex` za pravila usmerjanja, pravila DNS in pravila brez glave **3**
* Dodana dohodna povezava cloudflared **4**
* Popravki in izboljšave

**1**:

Polja za ujemanje odgovorov ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) in [`response_extra`](/configuration/dns/rule/#response_extra)) preverjajo ujemanje z ovrednotenim odgovorom DNS. Omogoča jih novo polje [`match_response`](/configuration/dns/rule/#match_response), izpolni pa jih predhodno dejanje pravila DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Dejanje [`respond`](/configuration/dns/rule_action/#respond) lahko ovrednoteni odgovor tudi neposredno vrne.

V pravilih DNS smo opustili stara polja za filtriranje naslovov (`ip_cidr` in `ip_is_private` brez `match_response`), staro možnost `strategy` za dejanja pravil DNS in staro postavko `rule_set_ip_cidr_accept_empty`. Vse tri funkcije bodo odstranjene v različici sing-box 1.16.0. Glejte [Selitev](/migration/#selitev-polj-filtra-naslovov-na-ujemanje-odgovorov-migrate-address-filter-fields-to-response-matching).

**2**:

Polji `ip_version` in `query_type` v pravilih DNS ter polje `query_type` v naborih pravil, na katere se pravila sklicujejo, zdaj veljajo pri vsakem vrednotenju pravil DNS. To vključuje tudi notranje razreševanje domen brez določenega ciljnega strežnika DNS (na primer dejanje pravila usmerjanja `resolve` brez nastavitve `server`). Kombiniranje teh polj s katerim koli starim poljem DNS, opuščenim v točki **1**, v isti konfiguraciji DNS ni več podprto in se ob zagonu zavrne. Glejte [Selitev](/migration/#spremembe-vedenja-polj-ip_version-in-query_type-v-pravilih-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Glejte [Pravilo usmerjanja](/configuration/route/rule/#package_name_regex), [Pravilo DNS](/configuration/dns/rule/#package_name_regex) in [Pravilo brez glave](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Glejte [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Popravki in izboljšave

#### 1.13.6

* Popravki in izboljšave

#### 1.14.0-alpha.8

* Dodana profil BBR in naključno spreminjanje časa med menjavami vrat za Hysteria2 **1**
* Popravki in izboljšave

**1**:

Glejte [Dohodna povezava Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) in [Odhodna povezava Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Popravki in izboljšave

#### 1.14.0-alpha.7

* Popravki in izboljšave

#### 1.13.4

* Popravki in izboljšave

#### 1.14.0-alpha.4

* Podpora za ACME je prenovljena in vključena v sistem ponudnikov potrdil **1**
* Dodan ponudnik potrdil Cloudflare Origin CA **2**
* Dodan ponudnik potrdil Tailscale **3**
* Popravki in izboljšave

**1**:

Glejte [Ponudnik potrdil](/configuration/shared/certificate-provider/) in [Selitev](/migration/#selitev-vdelanega-acme-na-ponudnika-potrdil-migrate-inline-acme-to-certificate-provider).

**2**:

Glejte [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Glejte [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Izdaji so dodani paketi APK za OpenWrt in Alpine **1**
* Podpora razširjena na macOS 10.13 High Sierra **2**
* V storitvi OCM je dodana podpora za WebSocket v vmesniku Responses API **3**
* Popravki in izboljšave

**1**:

Datoteke APK za Alpine imajo v imenu `linux`, da se razlikujejo od paketov APK za OpenWrt s predpono `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Izvršljive datoteke za starejše različice macOS (s pripono `-legacy-macos-10.13`) zdaj podpirajo macOS 10.13 High Sierra. Zgrajene so z različico Go 1.25 s popravki iz [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Glejte [OCM](/configuration/service/ocm).

#### 1.12.24

* Popravki in izboljšave

#### 1.14.0-alpha.2

* Izdaji so dodani paketi APK za OpenWrt in Alpine **1**
* Podpora razširjena na macOS 10.13 High Sierra **2**
* V storitvi OCM je dodana podpora za WebSocket v vmesniku Responses API **3**
* Popravki in izboljšave

**1**:

Datoteke APK za Alpine imajo v imenu `linux`, da se razlikujejo od paketov APK za OpenWrt s predpono `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Izvršljive datoteke za starejše različice macOS (s pripono `-legacy-macos-10.13`) zdaj podpirajo macOS 10.13 High Sierra. Zgrajene so z različico Go 1.25 s popravki iz [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Glejte [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Dodani postavki pravil `source_mac_address` in `source_hostname` **1**
* Dodani možnosti `include_mac_address` in `exclude_mac_address` za TUN **2**
* Posodobitev NaiveProxy na različico 145.0.7632.159 **3**
* Popravki in izboljšave

**1**:

Nove postavke pravil omogočajo prepoznavanje naprav v lokalnem omrežju po naslovu MAC in imenu gostitelja prek razreševanja sosedov. Podprte so v sistemih Linux in macOS ter v grafičnih odjemalcih za Android in macOS.

Glejte [Pravilo usmerjanja](/configuration/route/rule/#source_mac_address), [Pravilo DNS](/configuration/dns/rule/#source_mac_address) in [Razreševanje sosedov](/configuration/shared/neighbor/).

**2**:

Usmerjanje prek TUN lahko omejite na določene naprave ali jih izključite na podlagi naslova MAC. Podprto je samo v sistemu Linux z omogočenima možnostma `auto_route` in `auto_redirect`.

Glejte [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

To je posodobitev izvorne kode Chromium, ki jo vzdržuje Project S. Ne gre za uradno posodobitev projekta NaiveProxy.

#### 1.13.2

* Popravki in izboljšave

#### 1.13.1

* Popravki in izboljšave

#### 1.12.14

* Preneseni popravki iz novejših različic

#### 1.13.0

Pomembne spremembe od različice 1.12

* Dodana odhodna povezava NaiveProxy **1**
* Dodana podpora za predhodno preverjanje ujemanja pri `auto_redirect` **2**
* Izboljšano delovanje možnosti `auto_redirect` **3**
* Dodana možnost uporabe shrambe potrdil Chrome Root Store **4**
* Dodane nove možnosti za ponudnike izziva ACME DNS-01 **5**
* Dodana podpora za spremljanje stanja omrežja Wi-Fi v sistemih Linux in Windows **6**
* Dodane možnosti TLS za prednostne krivulje, pripenjanje zgoščene vrednosti SHA-256 javnega ključa, mTLS in polje `query_server_name` za ECH **7**
* Dodana podpora za kTLS **8**
* Dodana podpora za posredovanje odmevnih zahtev ICMP (ping) **9**
* Dodane postavke pravil `interface_address`, `network_interface_address` in `default_interface_address` **10**
* Dodana postavka pravila usmerjanja `preferred_by` **11**
* Izboljšan strežnik DNS vrste `local` **12**
* Poljem za poslušanje in povezovanje so dodane možnosti `disable_tcp_keep_alive`, `tcp_keep_alive` in `tcp_keep_alive_interval` **13**
* Poljem za povezovanje je dodana možnost `bind_address_no_port` **14**
* Končni točki Tailscale so dodane možnosti za sistemski vmesnik, posredovalni strežnik in oglaševanje oznak **15**
* Dodana storitev Claude Code Multiplexer **16**
* Dodana storitev OpenAI Codex Multiplexer **17**
* Prenovljen grafični vmesnik za platforme Apple in Android
* V odjemalcih za platforme Apple in Android je dodana podpora za skupno rabo konfiguracij prek [QRS](https://github.com/qifi-dev/qrs)
* V sistemu Android je dodana podpora za preprečevanje zaznavanja VPN prek ogrodja Xposed
* Ukinjena podpora za go1.23 **18**
* Ukinjena podpora za Android 5.0 **19**
* Posodobitev uTLS na različico v1.8.2 **20**
* Posodobitev quic-go na različico v0.59.0
* Posodobitev gVisor na različico v20250811
* Posodobitev Tailscale na različico v1.92.4

**1**:

Odhodna povezava NaiveProxy zdaj podpira QUIC, ECH, UDP prek TCP in nastavljivo obvladovanje zasičenosti pri QUIC.

Na voljo samo na platformah Apple, v sistemih Android in Windows ter na nekaterih arhitekturah sistema Linux. Vsaka izdaja za Windows vključuje `libcronet.dll`. Poskrbite, da bo ta datoteka v istem imeniku kot `sing-box.exe` ali v enem od imenikov, navedenih v `PATH`.

Glejte [Odhodna povezava NaiveProxy](/configuration/outbound/naive/).

**2**:

Z možnostjo `auto_redirect` lahko zdaj na podlagi pravil usmerjanja za posamezne povezave obidete sing-box.

V ta namen je uvedeno novo dejanje pravila `bypass`. Če se pravilo ujema pri predhodnem preverjanju ujemanja, se povezava vzpostavi neposredno in obide sing-box.

Za to funkcijo potrebujete Linux z omogočeno možnostjo `auto_redirect`.

Glejte [Predhodno preverjanje ujemanja](/configuration/shared/pre-match/) in [Dejanje pravila](/configuration/route/rule_action/#bypass).

**3**:

Za boljšo združljivost možnost `auto_redirect` zdaj privzeto zavrača povezave MPTCP. Z novo možnostjo `exclude_mptcp` lahko nastavite, da te povezave obidejo sing-box.

Dodano je nadomestno pravilo iproute2, ki se preveri po privzetih sistemskih pravilih (32766 za main in 32767 za default). Če v sistemskih tabelah ni ustrezne poti, se promet usmeri v tabelo sing-box. Indeks pravila lahko prilagodite z možnostjo `auto_redirect_iproute2_fallback_rule_index` (privzeto 32768).

Glejte [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Poleg možnosti `mozilla` je dodana nova možnost shrambe potrdil `chrome`. Obe shrambi izločita potrdila overiteljev s sedežem na Kitajskem.

Glejte [Potrdila](/configuration/certificate/#store).

**5**:

Glejte [Izziv DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box lahko zdaj v sistemih Linux in Windows spremlja stanje omrežja Wi-Fi, kar omogoča uporabo pravil usmerjanja na podlagi `wifi_ssid` in `wifi_bssid`.

Glejte [Stanje omrežja Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Glejte [TLS](/configuration/shared/tls/).

**8**:

Dohodnim povezavam TLS sta dodani možnosti `kernel_tx` in `kernel_rx`. V sistemu Linux 5.1 ali novejšem s TLS 1.3 omogočata prenos obdelave TLS v jedro prek `splice(2)`.

Glejte [TLS](/configuration/shared/tls/).

**9**:

sing-box lahko zdaj posreduje odmevne zahteve ICMP (ping). V pravilih usmerjanja je na voljo nova vrsta omrežja `icmp`. Podprto je posredovanje iz dohodnih povezav TUN, WireGuard in Tailscale v odhodne povezave Direct, WireGuard in Tailscale. Na odmevne zahteve ICMP lahko odgovarja tudi dejanje `reject`.

**10**:

Nove postavke za preverjanje ujemanja na podlagi naslovov IP vmesnikov so na voljo v pravilih usmerjanja, pravilih DNS in naborih pravil.

**11**:

Preverja ujemanje s prednostnimi potmi odhodnih povezav. Pri Tailscale so to domene MagicDNS in dovoljeni naslovi IP vrstnikov, pri WireGuard pa dovoljeni naslovi IP vrstnikov.

**12**:

Strežnik DNS vrste `local` zdaj uporablja sistemsko razreševanje imen. Na platformah Apple uporablja `getaddrinfo`/libresolv, v sistemu Linux pa systemd-resolved prek vodila D-Bus. To lahko izklopite z novo možnostjo `prefer_go`.

Glejte [Lokalni DNS](/configuration/dns/server/local/).

**13**:

Privzeti začetni interval za ohranjanje povezave TCP je skrajšan z desetih na pet minut.

Glejte [Polja za povezovanje](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Pri izrecni vezavi na izvorni naslov je v sistemu Linux dodana podpora za možnost vtičnice `IP_BIND_ADDRESS_NO_PORT`.

Tako lahko več povezav uporablja ista izvorna vrata, kar proxyju omogoča obdelavo večjega števila sočasnih povezav.

Glejte [Polja za povezovanje](/configuration/shared/dial/#bind_address_no_port).

**15**:

Končna točka Tailscale lahko zdaj ustvari sistemski vmesnik TUN za neposredno obdelavo prometa. Za dohodne povezave prek posrednika sta na voljo novi možnosti `relay_server_port` in `relay_server_static_endpoints`, za oglaševanje oznak ACL pa nova možnost `advertise_tags`.

Glejte [Končna točka Tailscale](/configuration/endpoint/tailscale/).

**16**:

Storitev CCM (Claude Code Multiplexer) omogoča oddaljen dostop do lokalne naročnine na Claude Code z žetoni po meri, zato v oddaljenih odjemalcih ni potrebno preverjanje pristnosti prek OAuth.

Glejte [CCM](/configuration/service/ccm).

**17**:

Glejte [OCM](/configuration/service/ocm).

**18**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.13.0 potreben vsaj Go 1.24.

**19**:

Zaradi težav pri vzdrževanju bo sing-box 1.13.0 zadnja različica s podporo za Android 5.0, pa še ta bo na voljo le v ločeni izdaji za starejše sisteme (s pripono `-legacy-android-5`).

Za samostojne izvršljive datoteke je najnižja zahtevana različica sistema Android zdaj 6.0, saj Termux zahteva Android 7.0 ali novejši.

**20**:

Ta posodobitev odpravlja manjkajočo razširitev za polnjenje pri prstnih odtisih brskalnika Chrome 120 in novejših različic.

V dokumentacijo smo dodali tudi opozorilo o ranljivostih uTLS pri prepoznavanju po prstnem odtisu. Zaradi temeljnih omejitev arhitekture uporabe uTLS za izogibanje cenzuri ne priporočamo. Za zaščito pred prepoznavanjem po prstnem odtisu TLS uporabite NaiveProxy.

#### 1.12.23

* Popravki in izboljšave

#### 1.13.0-rc.5

* Dodana podpora za `mipsle`, `mips64le`, `riscv64` in `loong64` pri odhodnih povezavah NaiveProxy

#### 1.12.22

* Popravki in izboljšave

#### 1.13.0-rc.3

* Popravki in izboljšave

#### 1.12.21

* Popravki in izboljšave

#### 1.13.0-rc.2

* Popravki in izboljšave

#### 1.12.20

* Popravki in izboljšave

#### 1.13.0-rc.1

* Popravki in izboljšave

#### 1.12.19

* Popravki in izboljšave

#### 1.13.0-beta.8

* Dodano nadomestno pravilo usmerjanja za `auto_redirect` **1**
* Popravki in izboljšave

**1**:

Dodano je nadomestno pravilo iproute2, ki se preveri po privzetih sistemskih pravilih (32766 za main in 32767 za default). Če v sistemskih tabelah ni ustrezne poti, se promet usmeri v tabelo sing-box.

Indeks pravila lahko prilagodite z možnostjo `auto_redirect_iproute2_fallback_rule_index` (privzeto 32768).

#### 1.12.18

* Dodano nadomestno pravilo usmerjanja za `auto_redirect` **1**
* Popravki in izboljšave

**1**:

Dodano je nadomestno pravilo iproute2, ki se preveri po privzetih sistemskih pravilih (32766 za main in 32767 za default). Če v sistemskih tabelah ni ustrezne poti, se promet usmeri v tabelo sing-box.

Indeks pravila lahko prilagodite z možnostjo `auto_redirect_iproute2_fallback_rule_index` (privzeto 32768).

#### 1.13.0-beta.6

* Posodobitev uTLS na različico v1.8.2 **1**
* Popravki in izboljšave

**1**:

Ta posodobitev odpravlja manjkajočo razširitev za polnjenje pri prstnih odtisih brskalnika Chrome 120 in novejših različic.

V dokumentacijo smo dodali tudi opozorilo o ranljivostih uTLS pri prepoznavanju po prstnem odtisu. Zaradi temeljnih omejitev arhitekture uporabe uTLS za izogibanje cenzuri ne priporočamo. Za zaščito pred prepoznavanjem po prstnem odtisu TLS uporabite NaiveProxy.

#### 1.12.17

* Posodobitev uTLS na različico v1.8.2 **1**
* Popravki in izboljšave

**1**:

Ta posodobitev odpravlja manjkajočo razširitev za polnjenje pri prstnih odtisih brskalnika Chrome 120 in novejših različic.

V dokumentacijo smo dodali tudi opozorilo o ranljivostih uTLS pri prepoznavanju po prstnem odtisu. Zaradi temeljnih omejitev arhitekture uporabe uTLS za izogibanje cenzuri ne priporočamo. Za zaščito pred prepoznavanjem po prstnem odtisu TLS uporabite NaiveProxy.

#### 1.13.0-beta.5

* Popravki in izboljšave

#### 1.12.16

* Popravki in izboljšave

#### 1.13.0-beta.4

* V odjemalcih za platforme Apple in Android je dodana podpora za skupno rabo konfiguracij prek [QRS](https://github.com/qifi-dev/qrs)
* V sistemu Android je dodana podpora za preprečevanje zaznavanja VPN prek ogrodja Xposed
* Posodobitev quic-go na različico v0.59.0
* Popravki in izboljšave

#### 1.13.0-beta.2

* Poljem za povezovanje je dodana možnost `bind_address_no_port` **1**
* Popravki in izboljšave

**1**:

Pri izrecni vezavi na izvorni naslov je v sistemu Linux dodana podpora za možnost vtičnice `IP_BIND_ADDRESS_NO_PORT`.

Tako lahko več povezav uporablja ista izvorna vrata, kar proxyju omogoča obdelavo večjega števila sočasnih povezav.

Glejte [Polja za povezovanje](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Dodana podpora za sistemski vmesnik pri končni točki Tailscale **1**
* Popravki in izboljšave

**1**:

Končna točka Tailscale lahko zdaj ustvari sistemski vmesnik TUN za neposredno obdelavo prometa.

Glejte [Končna točka Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Popravki in izboljšave

#### 1.13.0-alpha.36

* Vrnitev na starejšo različico quic-go v0.57.1
* Popravki in izboljšave

#### 1.13.0-alpha.35

* Dodana podpora za predhodno preverjanje ujemanja pri `auto_redirect` **1**
* Popravki in izboljšave

**1**:

Z možnostjo `auto_redirect` lahko zdaj na podlagi pravil usmerjanja za posamezne povezave obidete sing-box.

V ta namen je uvedeno novo dejanje pravila `bypass`. Če se pravilo ujema pri predhodnem preverjanju ujemanja, se povezava vzpostavi neposredno in obide sing-box.

Za to funkcijo potrebujete Linux z omogočeno možnostjo `auto_redirect`.

Glejte [Predhodno preverjanje ujemanja](/configuration/shared/pre-match/) in [Dejanje pravila](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Dodana možnost uporabe shrambe potrdil Chrome Root Store **1**
* Dodane nove možnosti za ponudnike izziva ACME DNS-01 **2**
* Dodana podpora za spremljanje stanja omrežja Wi-Fi v sistemih Linux in Windows **3**
* Posodobitev naiveproxy na različico 143.0.7499.109
* Posodobitev quic-go na različico v0.58.0
* Posodobitev tailscale na različico v1.92.4
* Ukinjena podpora za go1.23 **4**
* Ukinjena podpora za Android 5.0 **5**

**1**:

Poleg možnosti `mozilla` je dodana nova možnost shrambe potrdil `chrome`. Obe shrambi izločita potrdila overiteljev s sedežem na Kitajskem.

Glejte [Potrdila](/configuration/certificate/#store).

**2**:

Glejte [Izziv DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box lahko zdaj v sistemih Linux in Windows spremlja stanje omrežja Wi-Fi, kar omogoča uporabo pravil usmerjanja na podlagi `wifi_ssid` in `wifi_bssid`.

Glejte [Stanje omrežja Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.13.0 potreben vsaj Go 1.24.

**5**:

Zaradi težav pri vzdrževanju bo sing-box 1.13.0 zadnja različica s podporo za Android 5.0, pa še ta bo na voljo le v ločeni izdaji za starejše sisteme (s pripono `-legacy-android-5`).

Za samostojne izvršljive datoteke je najnižja zahtevana različica sistema Android zdaj 6.0, saj Termux zahteva Android 7.0 ali novejši.

#### 1.12.14

* Popravki in izboljšave

#### 1.13.0-alpha.33

* Popravki in izboljšave

#### 1.13.0-alpha.32

* Odstranjena možnost `certificate_public_key_sha256` za odhodne povezave NaiveProxy **1**
* Popravki in izboljšave

**1**:

Samopodpisana potrdila občutno spremenijo značilnosti prometa, s čimer izničijo namen zasnove NaiveProxy, ki je odporna proti analizi prometa. Zaradi tega in stroškov vzdrževanja ni več smiselno podpirati možnosti `certificate_public_key_sha256`, ki je bila namenjena lažji uporabi samopodpisanih potrdil.

#### 1.13.0-alpha.31

* Dodana podpora za QUIC pri odhodnih povezavah NaiveProxy **1**
* Dodana možnost obvladovanja zasičenosti pri QUIC za NaiveProxy **2**
* Popravki in izboljšave

**1**:

Odhodna povezava NaiveProxy zdaj podpira QUIC.

Glejte [Odhodna povezava NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Za dohodne in odhodne povezave NaiveProxy lahko zdaj izberete algoritem za obvladovanje zasičenosti pri QUIC, vključno z BBR in BBRv2.

Glejte [Dohodna povezava NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) in [Odhodna povezava NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Dodana podpora za ECH pri odhodnih povezavah NaiveProxy **1**
* Dodana možnost `tls.ech.query_server_name` **2**
* Popravljeno delovanje odhodne povezave NaiveProxy v sistemu Windows **3**
* Dodana storitev OpenAI Codex Multiplexer **4**
* Popravki in izboljšave

**1**:

Glejte [Odhodna povezava NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Glejte [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Vsaka izdaja za Windows zdaj vključuje `libcronet.dll`. Poskrbite, da bo ta datoteka v istem imeniku kot `sing-box.exe` ali v enem od imenikov, navedenih v `PATH`.

**4**:

Glejte [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Dodana podpora za UDP prek TCP pri odhodnih povezavah NaiveProxy **1**
* Popravki in izboljšave

**1**:

Glejte [Odhodna povezava NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Dodana odhodna povezava NaiveProxy **1**
* Poljem za povezovanje so dodane možnosti `disable_tcp_keep_alive`, `tcp_keep_alive` in `tcp_keep_alive_interval` **2**
* Privzeti začetni interval za ohranjanje povezave TCP skrajšan z desetih na pet minut
* Posodobitev quic-go na različico v0.57.1
* Popravki in izboljšave

**1**:

Na voljo samo na platformah Apple, v sistemih Android in Windows ter na nekaterih arhitekturah sistema Linux.

Glejte [Odhodna povezava NaiveProxy](/configuration/outbound/naive/).

**2**:

Glejte [Polja za povezovanje](/configuration/shared/dial/#tcp_keep_alive).

* __Žal zaradi netehničnih razlogov trenutno ne moremo pridobiti Applove overitve za samostojno različico odjemalca za macOS. Ker sistemske razširitve za delovanje potrebujejo podpis, smo morali izdajanje te različice začasno ustaviti.__

__Težavo z objavo v trgovini App Store nameravamo odpraviti in izdati novega samostojnega namiznega odjemalca. Do takrat bodo odjemalci na voljo samo prek programa TestFlight (razen če ste vključeni v Apple Developer Program in jih zgradite iz izvorne kode).__

#### 1.12.13

* Popravljena dohodna povezava Naive
* Popravki in izboljšave

__Žal zaradi netehničnih razlogov trenutno ne moremo pridobiti Applove overitve za samostojno različico odjemalca za macOS. Ker sistemske razširitve za delovanje potrebujejo podpis, smo morali izdajanje te različice začasno ustaviti.__

__Težavo z objavo v trgovini App Store nameravamo odpraviti in izdati novega samostojnega namiznega odjemalca. Do takrat bodo odjemalci na voljo samo prek programa TestFlight (razen če ste vključeni v Apple Developer Program in jih zgradite iz izvorne kode).__

#### 1.12.12

* Popravki in izboljšave

#### 1.13.0-alpha.26

* Posodobitev quic-go na različico v0.55.0
* Odpravljeno uhajanje pomnilnika v Hysteria2
* Popravki in izboljšave

#### 1.12.11

* Popravki in izboljšave

#### 1.13.0-alpha.24

* Dodana storitev Claude Code Multiplexer **1**
* Popravki in izboljšave

**1**:

Storitev CCM (Claude Code Multiplexer) omogoča oddaljen dostop do lokalne naročnine na Claude Code z žetoni po meri, zato v oddaljenih odjemalcih ni potrebno preverjanje pristnosti prek OAuth.

Glejte [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Odpravljene težave pri uporabi MPTCP **1**
* Popravki in izboljšave

**1**:

Za boljšo združljivost možnost `auto_redirect` zdaj privzeto zavrača povezave MPTCP. Z novo možnostjo `exclude_mptcp` lahko nastavite, da te povezave obidejo sing-box.

Glejte [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Posodobitev uTLS na različico v1.8.1 **1**
* Popravki in izboljšave

**1**:

Ta posodobitev odpravlja kritično težavo, zaradi katere je bilo mogoče prepoznati posnemane prstne odtise brskalnika Chrome. Glejte <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Posodobitev uTLS na različico v1.8.1 **1**
* Popravki in izboljšave

**1**:

Ta posodobitev odpravlja kritično težavo, zaradi katere je bilo mogoče prepoznati posnemane prstne odtise brskalnika Chrome. Glejte <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* V možnosti odjemalca dodana manjkajoča podpora za mTLS **1**
* Popravki in izboljšave

Glejte [TLS](/configuration/shared/tls/).

#### 1.12.9

* Popravki in izboljšave

#### 1.13.0-alpha.16

* Dodane možnosti TLS za prednostne krivulje, pripenjanje zgoščene vrednosti SHA-256 javnega ključa in mTLS **1**
* Popravki in izboljšave

Glejte [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Posodobitev quic-go na različico v0.54.0
* Posodobitev gVisor na različico v20250811
* Posodobitev Tailscale na različico v1.86.5
* Popravki in izboljšave

#### 1.12.8

* Popravki in izboljšave

#### 1.13.0-alpha.11

* Popravki in izboljšave

#### 1.12.5

* Popravki in izboljšave

#### 1.13.0-alpha.10

* Izboljšana podpora za kTLS **1**
* Popravki in izboljšave

**1**:

kTLS je zdaj združljiv s prilagojenimi izvedbami TLS z izjemo uTLS.

#### 1.12.4

* Popravki in izboljšave

#### 1.12.3

* Popravki in izboljšave

#### 1.12.2

* Popravki in izboljšave

#### 1.12.1

* Popravki in izboljšave

#### 1.12.0

* Prenovljeni strežniki DNS **1**
* Dodane možnosti razreševalnika domen**2**
* Možnostim usmerjanja in TLS za odhodne povezave je dodana podpora za razdrobljevanje prometa in zapisov TLS **3**
* Dodane možnosti za potrdila **4**
* Dodana sta končna točka in strežnik DNS za Tailscale **5**
* Ukinjena podpora za go1.22 **6**
* Dodan protokol AnyTLS **7**
* Prehod na izvedbo ECH iz standardne knjižnice **8**
* Dodano zaznavanje protokola NTP **9**
* Dodana podpora za nadomestne znake v SNI pri dohodnih povezavah ShadowTLS **10**
* Izboljšano delovanje možnosti `auto_redirect` **11**
* Dodane možnosti za nadzor poslušalcev **12**
* Dodana storitev DERP **13**
* Dodana sta storitev in strežnik DNS Resolved **14**
* Dodana storitev SSM API **15**
* Dodana podpora za naslove povratne zanke pri TUN **16**
* Izboljšana zmogljivost TUN na platformah Apple **17**
* Posodobitev quic-go na različico v0.52.0
* Posodobitev gVisor na različico 20250319.0
* Posodobljene informacije o stanju grafičnih odjemalcev v trgovinah **18**

**1**:

Strežnike DNS smo prenovili za večjo zmogljivost in boljšo prilagodljivost obremenitvam.

Glejte [Strežnik DNS](/configuration/dns/server/).

Za navodila glejte [Selitev na nove oblike zapisov strežnikov DNS](/migration/#selitev-na-nove-oblike-strežnikov-dns-migrate-to-new-dns-server-formats).

Podpora za stare oblike zapisov bo odstranjena v različici sing-box 1.14.0.

**2**:

Stara pravila DNS s poljem `outbound` so opuščena in jih lahko nadomestite z novo možnostjo `domain_resolver`.

Glejte [Polja za povezovanje](/configuration/shared/dial/#domain_resolver) in [Usmerjanje](/configuration/route/#default_domain_resolver).

Za navodila glejte [Selitev postavk pravil DNS za odhodne povezave na razreševalnik domen](/migration/#selitev-postavk-pravil-dns-outbound-na-razreševalnik-domen-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Glejte [Dejanje usmerjanja](/configuration/route/rule_action/#tls_fragment) in [TLS](/configuration/shared/tls/).

**4**:

Nove možnosti za potrdila omogočajo upravljanje privzetega seznama zaupanja vrednih potrdil X.509 overiteljev.

Pri sistemskem seznamu potrdil smo odpravili napako, zaradi katere Go ni pravilno prebral zaupanja vrednih potrdil sistema Android.

Uporabite lahko tudi seznam Mozilla Included List ali sami dodate zaupanja vredna potrdila.

Glejte [Potrdila](/configuration/certificate/).

**5**:

Glejte [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.12.0 potreben vsaj Go 1.23.

Za uporabnike sistema Windows 7 se izvršljive datoteke za starejše sisteme še naprej gradijo z različico Go 1.23 in popravki iz [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Novi protokol AnyTLS naj bi zmanjšal prepoznavnost prometa proxyja TLS in uvaja nov način multipleksiranja.

Glejte [Dohodna povezava AnyTLS](/configuration/inbound/anytls/) in [Odhodna povezava AnyTLS](/configuration/outbound/anytls/).

**8**:

Glejte [TLS](/configuration/shared/tls).

Oznaka gradnje `with_ech` ni več potrebna in je odstranjena.

**9**:

Glejte [Zaznavanje protokola](/configuration/route/sniff/).

**10**:

Glejte [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Možnost `auto_redirect` zdaj odpravlja težave z združljivostjo vmesnika TUN z omrežji Docker v načinu mostu. Glejte [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

V poljih za poslušanje lahko zdaj nastavite `bind_interface`, `routing_mark` in `reuse_addr`.

Glejte [Polja za poslušanje](/configuration/shared/listen/).

**13**:

Storitev DERP je strežnik Tailscale DERP, podoben strežniku [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Glejte [Storitev DERP](/configuration/service/derp/).

**14**:

Storitev Resolved posnema storitev D-Bus za systemd-resolved, da lahko sprejema nastavitve DNS iz drugih programov (na primer NetworkManager) in zagotavlja razreševanje imen DNS.

Glejte [Storitev Resolved](/configuration/service/resolved/) in [Strežnik DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Storitev SSM API je strežnik z vmesnikom REST za upravljanje strežnikov Shadowsocks.

Glejte [Storitev SSM API](/configuration/service/ssm-api/).

**16**:

TUN zdaj vključuje izvedbo StosVPN projekta SideStore.

Glejte [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Občutno smo izboljšali zmogljivost dohodne povezave TUN na platformah Apple, zlasti pri uporabi sklada gVisor.

Spodnje rezultate smo izmerili z orodjem [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) na računalniku MacBook Pro s čipom M4.

| Različica | Sklad | MTU | Pošiljanje | Prejemanje |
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

Pri posodabljanju aplikacij sing-box v trgovinah App Store in Play Store imamo še vedno težave. Menimo, da aplikacij ne bo mogoče obnoviti, dokler jih ne napišemo na novo in znova pošljemo v pregled. Po tej izdaji bomo zato to obvestilo ponovili le, če bomo imeli nove informacije.

### 1.11.15

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.32

* Izboljšana zmogljivost TUN na platformah Apple **1**
* Popravki in izboljšave

**1**:

Občutno smo izboljšali zmogljivost dohodne povezave TUN na platformah Apple, zlasti pri uporabi sklada gVisor.

### 1.11.14

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.24

* Možnosti `tls_fragment` in `tls_record_fragment` je zdaj mogoče omogočiti hkrati **1**
* Možnosti razdrobljevanja so dodane tudi v konfiguracijo odjemalca TLS **2**
* Popravki in izboljšave

**1**:

Samo za odpravljanje napak. Če razdrobljevanje zapisov deluje, priporočamo, da to možnost onemogočite.

Glejte [Dejanje usmerjanja](/configuration/route/rule_action/#tls_fragment).

**2**:

Glejte [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Dodana podpora za naslove povratne zanke pri TUN **1**
* Dodana podpora za predpomnjenje v ssm-api **2**
* Popravki in izboljšave

**1**:

TUN zdaj vključuje izvedbo StosVPN projekta SideStore.

Glejte [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Glejte [Storitev SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Dodana manjkajoča možnost `home` za storitev DERP **1**
* Popravki in izboljšave

**1**:

Zdaj lahko izberete vsebino domače strani DERP, podobno kot z zastavico `-home` v programu derper.

Glejte [DERP](/configuration/service/derp/#home).

### 1.11.13

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.17

* Posodobitev quic-go na različico v0.52.0
* Popravki in izboljšave

#### 1.12.0-beta.15

* Dodana storitev DERP **1**
* Dodana sta storitev in strežnik DNS Resolved **2**
* Dodana storitev SSM API **3**
* Popravki in izboljšave

**1**:

Storitev DERP je strežnik Tailscale DERP, podoben strežniku [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Glejte [Storitev DERP](/configuration/service/derp/).

**2**:

Storitev Resolved posnema storitev D-Bus za systemd-resolved, da lahko sprejema nastavitve DNS iz drugih programov (na primer NetworkManager) in zagotavlja razreševanje imen DNS.

Glejte [Storitev Resolved](/configuration/service/resolved/) in [Strežnik DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Storitev SSM API je strežnik z vmesnikom REST za upravljanje strežnikov Shadowsocks.

Glejte [Storitev SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.13

* Dodane možnosti usmerjanja za razdrobljevanje zapisov TLS **1**
* Dodana manjkajoča možnost `accept_routes` za Tailscale **2**
* Popravki in izboljšave

**1**:

Glejte [Dejanje usmerjanja](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Glejte [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Dodane možnosti za nadzor poslušalcev **1**
* Popravki in izboljšave

**1**:

V poljih za poslušanje lahko zdaj nastavite `bind_interface`, `routing_mark` in `reuse_addr`.

Glejte [Polja za poslušanje](/configuration/shared/listen/).

### 1.11.10

* Preklicana opustitev odhodne povezave `block` **1**
* Popravki in izboljšave

**1**:

Ker za uporabo odhodne povezave `block` v izbirnikih še nimamo nadomestila, smo se odločili začasno preklicati opustitev odhodne povezave `block`, dokler nadomestilo ne bo na voljo.

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.9

* Posodobitev quic-go na različico v0.51.0
* Popravki in izboljšave

### 1.11.9

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.5

* Popravki in izboljšave

### 1.11.8

* Izboljšano delovanje možnosti `auto_redirect` **1**
* Popravki in izboljšave

**1**:

Možnost `auto_redirect` zdaj odpravlja težave z združljivostjo vmesnika TUN z omrežji Docker v načinu mostu. Glejte [TUN](/configuration/inbound/tun/#auto_redirect).

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.3

* Popravki in izboljšave

### 1.11.7

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-beta.1

* Popravki in izboljšave

**1**:

Možnost `auto_redirect` zdaj odpravlja težave z združljivostjo vmesnika TUN z omrežji Docker v načinu mostu. Glejte [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-alpha.19

* Posodobitev gVisor na različico 20250319.0
* Popravki in izboljšave

#### 1.12.0-alpha.18

* Dodana podpora za nadomestne znake v SNI pri dohodnih povezavah ShadowTLS **1**
* Popravki in izboljšave

**1**:

Glejte [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Dodano zaznavanje protokola NTP **1**
* Popravki in izboljšave

**1**:

Glejte [Zaznavanje protokola](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Spremenjeno delovanje možnosti `domain_resolver` **1**
* Popravki in izboljšave

**1**:

Če je nastavljen le en strežnik DNS, je nastavitev `route.default_domain_resolver` ali `outbound.domain_resolver` zdaj neobvezna.

Glejte [Polja za povezovanje](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Popravki in izboljšave

_Začasno ne moremo posodabljati aplikacij sing-box v trgovini App Store, ker je pregledovalec zmotno presodil, da smo kršili pravila (to ne vpliva na uporabnike programa TestFlight)._

#### 1.12.0-alpha.13

* Strežnik DNS vrste `predefined` je prestavljen med dejanja pravil DNS **1**
* Popravki in izboljšave

**1**:

Glejte [Dejanje pravila DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Popravki in izboljšave

#### 1.12.0-alpha.11

* Popravki in izboljšave

#### 1.12.0-alpha.10

* Dodan protokol AnyTLS **1**
* Izboljšano dejanje usmerjanja `resolve` **2**
* Prehod na izvedbo ECH iz standardne knjižnice **3**
* Popravki in izboljšave

**1**:

Novi protokol AnyTLS naj bi zmanjšal prepoznavnost prometa proxyja TLS in uvaja nov način multipleksiranja.

Glejte [Dohodna povezava AnyTLS](/configuration/inbound/anytls/) in [Odhodna povezava AnyTLS](/configuration/outbound/anytls/).

**2**:

Dejanje usmerjanja `resolve` zdaj sprejema `disable_cache` in druge možnosti, ki so na voljo pri dejanjih usmerjanja DNS. Glejte [Dejanje usmerjanja](/configuration/route/rule_action).

**3**:

Glejte [TLS](/configuration/shared/tls).

Oznaka gradnje `with_ech` ni več potrebna in je odstranjena.

#### 1.12.0-alpha.7

* Dodan strežnik DNS za Tailscale **1**
* Popravki in izboljšave

**1**:

Glejte [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Dodana končna točka Tailscale **1**
* Ukinjena podpora za go1.22 **2**
* Popravki in izboljšave

**1**:

Glejte [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.12.0 potreben vsaj Go 1.23.

Za uporabnike sistema Windows 7 se izvršljive datoteke za starejše sisteme še naprej gradijo z različico Go 1.23 in popravki iz [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Popravki in izboljšave

_Ta različica prepiše različico 1.11.2, saj so bile zaradi napake v postopku neprekinjene integracije izdane napačne izvršljive datoteke._

#### 1.12.0-alpha.5

* Popravki in izboljšave

### 1.11.1

* Popravki in izboljšave

#### 1.12.0-alpha.2

* Posodobitev quic-go na različico v0.49.0
* Popravki in izboljšave

#### 1.12.0-alpha.1

* Prenovljeni strežniki DNS **1**
* Dodane možnosti razreševalnika domen**2**
* Dodane možnosti usmerjanja za razdrobljevanje prometa TLS **3**
* Dodane možnosti za potrdila **4**

**1**:

Strežnike DNS smo prenovili za večjo zmogljivost in boljšo prilagodljivost obremenitvam.

Glejte [Strežnik DNS](/configuration/dns/server/).

Za navodila glejte [Selitev na nove oblike zapisov strežnikov DNS](/migration/#selitev-na-nove-oblike-strežnikov-dns-migrate-to-new-dns-server-formats).

Podpora za stare oblike zapisov bo odstranjena v različici sing-box 1.14.0.

**2**:

Stara pravila DNS s poljem `outbound` so opuščena in jih lahko nadomestite z novo možnostjo `domain_resolver`.

Glejte [Polja za povezovanje](/configuration/shared/dial/#domain_resolver) in [Usmerjanje](/configuration/route/#default_domain_resolver).

Za navodila glejte [Selitev postavk pravil DNS za odhodne povezave na razreševalnik domen](/migration/#selitev-postavk-pravil-dns-outbound-na-razreševalnik-domen-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Nove možnosti usmerjanja za razdrobljevanje prometa TLS omogočajo razdelitev rokovanja TLS na dele za obhod požarnih zidov.

Funkcija je namenjena obhodu preprostih požarnih zidov, ki temeljijo na **preverjanju ujemanja nešifrirane vsebine paketov**, in je ne uporabljajte za izogibanje dejanski cenzuri.

Ker funkcija ni zasnovana za visoko zmogljivost, jo uporabite le za imena strežnikov, za katera veste, da so blokirana. Ne uporabljajte je za vse povezave.

Glejte [Dejanje usmerjanja](/configuration/route/rule_action/#tls_fragment).

**4**:

Nove možnosti za potrdila omogočajo upravljanje privzetega seznama zaupanja vrednih potrdil X.509 overiteljev.

Pri sistemskem seznamu potrdil smo odpravili napako, zaradi katere Go ni pravilno prebral zaupanja vrednih potrdil sistema Android.

Uporabite lahko tudi seznam Mozilla Included List ali sami dodate zaupanja vredna potrdila.

Glejte [Potrdila](/configuration/certificate/).

### 1.11.0

Pomembne spremembe od različice 1.10

* Predstavljamo dejanja pravil **1**
* Izboljšana združljivost vmesnika TUN **3**
* Možnosti usmerjanja so združene z dejanji usmerjanja **4**
* Dodane postavke pravil `network_type`, `network_is_expensive` in `network_is_constrainted` **5**
* Dodano povezovanje prek več omrežij **6**
* Dodana možnost DNS `cache_capacity` **7**
* Dodani možnosti usmerjanja `override_address` in `override_port` **8**
* Odhodna povezava WireGuard je nadgrajena v končno točko **9**
* Dodana podpora za UDP GSO za WireGuard
* GSO se zdaj samodejno prilagaja **10**
* Dodana možnost usmerjanja za časovno omejitev UDP **11**
* Več možnosti maskiranja za Hysteria2 **12**
* Dodan ukaz `rule-set merge`
* Dodana podpora za menjavanje vrat pri Hysteria2 **13**
* Spremenjeno delovanje možnosti `ignore_client_bandwidth` v Hysteria2 **14**

**1**:

Nova dejanja pravil nadomeščajo stara polja dohodnih povezav in posebna polja odhodnih povezav ter se lahko uporabijo za predhodno preverjanje ujemanja **2**.

Glejte [Pravilo](/configuration/route/rule/), [Dejanje pravila](/configuration/route/rule_action/), [Pravilo DNS](/configuration/dns/rule/) in [Dejanje pravila DNS](/configuration/dns/rule_action/).

Za navodila glejte [Selitev starih posebnih odhodnih povezav na dejanja pravil](/migration/#selitev-starih-posebnih-odhodnih-povezav-na-dejanja-pravil-migrate-legacy-special-outbounds-to-rule-actions), [Selitev starih polj dohodnih povezav na dejanja pravil](/migration/#selitev-starih-polj-dohodnih-povezav-na-dejanja-pravil-migrate-legacy-inbound-fields-to-rule-actions) in [Selitev starih možnosti usmerjanja DNS na dejanja pravil](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Podobno kot predhodno preverjanje ujemanja v programu Surge.

Za boljšo združljivost vmesnika TUN lahko z novimi dejanji pravil povezave zavrnete še pred vzpostavitvijo, in sicer s TCP RST (za povezave TCP) ali sporočilom ICMP o nedosegljivih vratih (za pakete UDP).

Glejte [Dejanje pravila](/configuration/route/rule_action/).

**3**:

Ko je omogočen sklad TUN `gvisor` in vzpostavitev odhodne povezave ne uspe, dohodne povezave ni treba vzpostaviti, tudi če je zahteva prestala preverjanje pravil usmerjanja. Kot odgovor se pošlje TCP RST.

**4**:

Možnosti usmerjanja v dejanjih usmerjanja DNS ne veljajo več za opuščene. Glejte [Dejanje usmerjanja DNS](/configuration/dns/rule_action/).

V dejanju usmerjanja lahko zdaj nastavite tudi `udp_disable_domain_unmapping` in `udp_connect`. Glejte [Dejanje usmerjanja](/configuration/route/rule_action/).

**5**:

V grafičnih odjemalcih lahko z novimi postavkami pravil usmerjanja preverjate vrsto omrežja (Wi-Fi, mobilno omrežje in podobno), ali je uporaba omrežja draga in ali je omogočen način manjše porabe podatkov.

Glejte [Pravilo usmerjanja](/configuration/route/rule/), [Pravilo usmerjanja DNS](/configuration/dns/rule/) in [Pravilo brez glave](/configuration/rule-set/headless-rule/).

**6**:

Podobno kot strategija v programu Surge.

Nove možnosti omogočajo povezovanje prek več omrežnih vmesnikov, prednostno ali izključno uporabo ene vrste vmesnika in nastavitev časovne omejitve za preklop na druge vmesnike.

Glejte [Polja za povezovanje](/configuration/shared/dial/#network_strategy), [Dejanje pravila](/configuration/route/rule_action/#network_strategy) in [Usmerjanje](/configuration/route/#default_network_strategy).

**7**:

Glejte [DNS](/configuration/dns/#cache_capacity).

**8**:

Glejte [Dejanje pravila](/configuration/route/rule_action/#override_address) in [Selitev polj za preglasitev cilja v možnosti usmerjanja](/migration/#selitev-polj-preglasitve-cilja-na-možnosti-usmerjanja-migrate-destination-override-fields-to-route-options).

**9**:

Nova končna točka WireGuard združuje funkcije dohodnih in odhodnih povezav. Stara odhodna povezava bo odstranjena v različici sing-box 1.13.0.

Glejte [Končna točka](/configuration/endpoint/), [Končna točka WireGuard](/configuration/endpoint/wireguard/) in [Selitev polj odhodne povezave WireGuard v možnosti usmerjanja](/migration/#selitev-odhodne-povezave-wireguard-na-končno-točko-migrate-wireguard-outbound-to-endpoint).

**10**:

Za odhodno povezavo in končno točko WireGuard se GSO samodejno omogoči, če je na voljo. Glejte [Odhodna povezava WireGuard](/configuration/outbound/wireguard/#gso).

Za TUN je GSO odstranjen. Glejte [Opuščene funkcije](/deprecated/#možnost-gso-v-tun-gso-option-in-tun).

**11**:

Glejte [Dejanje pravila](/configuration/route/rule_action/#udp_timeout).

**12**:

Glejte [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Glejte [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Ko sta nastavljeni možnosti `up_mbps` in `down_mbps`, možnost `ignore_client_bandwidth` odjemalcem prepreči uporabo algoritma BBR za obvladovanje zasičenosti.

### 1.10.7

* Popravki in izboljšave

#### 1.11.0-beta.20

* Spremenjeno delovanje možnosti `ignore_client_bandwidth` v Hysteria2 **1**
* Popravki in izboljšave

**1**:

Ko sta nastavljeni možnosti `up_mbps` in `down_mbps`, možnost `ignore_client_bandwidth` odjemalcem prepreči uporabo algoritma BBR za obvladovanje zasičenosti.

Glejte [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Dodana podpora za menjavanje vrat pri Hysteria2 **1**
* Popravki in izboljšave

**1**:

Glejte [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Omogočeno dodajanje naborov vključenih in izključenih naslovov v usmerjevalno tabelo **1**
* Popravki in izboljšave

**1**:

Če možnost `auto_redirect` ni omogočena, se `route[_exclude]_address_set` doda neposredno med poti TUN (enakovredno `route[_exclude]_address`).

Upoštevajte, da to **ne deluje v grafičnem odjemalcu za Android**, ker storitev VpnService v sistemu Android ne zmore obdelati velikega števila poti (DeadSystemException). V vseh odjemalcih za ukazno vrstico in na platformah Apple deluje brez težav.

Glejte [route_address_set](/configuration/inbound/tun/#route_address_set) in [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Dodan ukaz `rule-set merge`
* Popravki in izboljšave

#### 1.11.0-beta.3

* Več možnosti maskiranja za Hysteria2 **1**
* Popravki in izboljšave

**1**:

Glejte [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Posodobitev quic-go na različico v0.48.2
* Popravki in izboljšave

#### 1.11.0-alpha.22

* Dodana možnost usmerjanja za časovno omejitev UDP **1**
* Popravki in izboljšave

**1**:

Glejte [Dejanje pravila](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Dodana podpora za UDP GSO za WireGuard
* GSO se zdaj samodejno prilagaja **1**

**1**:

Za odhodno povezavo in končno točko WireGuard se GSO samodejno omogoči, če je na voljo. Glejte [Odhodna povezava WireGuard](/configuration/outbound/wireguard/#gso).

Za TUN je GSO odstranjen. Glejte [Opuščene funkcije](/deprecated/#možnost-gso-v-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Odhodna povezava WireGuard je nadgrajena v končno točko **1**
* Popravki in izboljšave

**1**:

Nova končna točka WireGuard združuje funkcije dohodnih in odhodnih povezav. Stara odhodna povezava bo odstranjena v različici sing-box 1.13.0.

Glejte [Končna točka](/configuration/endpoint/), [Končna točka WireGuard](/configuration/endpoint/wireguard/) in [Selitev polj odhodne povezave WireGuard v možnosti usmerjanja](/migration/#selitev-odhodne-povezave-wireguard-na-končno-točko-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Dodana opozorila o opustitvi
* Popravljeno posredovanje povezav WebSocket pri dohodnih povezavah HTTP in mixed
* Popravki in izboljšave

#### 1.11.0-alpha.18

* Popravki in izboljšave

#### 1.11.0-alpha.16

* Dodana možnost DNS `cache_capacity` **1**
* Dodani možnosti usmerjanja `override_address` in `override_port` **2**
* Popravki in izboljšave

**1**:

Glejte [DNS](/configuration/dns/#cache_capacity).

**2**:

Glejte [Dejanje pravila](/configuration/route/rule_action/#override_address) in [Selitev polj za preglasitev cilja v možnosti usmerjanja](/migration/#selitev-polj-preglasitve-cilja-na-možnosti-usmerjanja-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Izboljšano povezovanje prek več omrežij **1**
* Popravki in izboljšave

**1**:

Nove možnosti omogočajo prilagodljivo nastavitev omrežne strategije.

Glejte [Polja za povezovanje](/configuration/shared/dial/#network_strategy), [Dejanje pravila](/configuration/route/rule_action/#network_strategy) in [Usmerjanje](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Dodano povezovanje prek več omrežij **1**
* Popravki in izboljšave

**1**:

Podobno kot strategija v programu Surge.

Nove možnosti omogočajo povezovanje prek več omrežnih vmesnikov, prednostno ali izključno uporabo ene vrste vmesnika in nastavitev časovne omejitve za preklop na druge vmesnike.

Glejte [Polja za povezovanje](/configuration/shared/dial/#network_strategy), [Dejanje pravila](/configuration/route/rule_action/#network_strategy) in [Usmerjanje](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Popravki in izboljšave

#### 1.11.0-alpha.12

* Možnosti usmerjanja so združene z dejanji usmerjanja **1**
* Dodane postavke pravil `network_type`, `network_is_expensive` in `network_is_constrainted` **2**
* Popravki in izboljšave

**1**:

Možnosti usmerjanja v dejanjih usmerjanja DNS ne veljajo več za opuščene. Glejte [Dejanje usmerjanja DNS](/configuration/dns/rule_action/).

V dejanju usmerjanja lahko zdaj nastavite tudi `udp_disable_domain_unmapping` in `udp_connect`. Glejte [Dejanje usmerjanja](/configuration/route/rule_action/).

**2**:

V grafičnih odjemalcih lahko z novimi postavkami pravil usmerjanja preverjate vrsto omrežja (Wi-Fi, mobilno omrežje in podobno), ali je uporaba omrežja draga in ali je omogočen način manjše porabe podatkov.

Glejte [Pravilo usmerjanja](/configuration/route/rule/), [Pravilo usmerjanja DNS](/configuration/dns/rule/) in [Pravilo brez glave](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Izboljšana združljivost vmesnika TUN **1**
* Popravki in izboljšave

**1**:

Ko je omogočen sklad TUN `gvisor` in vzpostavitev odhodne povezave ne uspe, dohodne povezave ni treba vzpostaviti, tudi če je zahteva prestala preverjanje pravil usmerjanja. Kot odgovor se pošlje TCP RST.

#### 1.11.0-alpha.7

* Predstavljamo dejanja pravil **1**

**1**:

Nova dejanja pravil nadomeščajo stara polja dohodnih povezav in posebna polja odhodnih povezav ter se lahko uporabijo za predhodno preverjanje ujemanja **2**.

Glejte [Pravilo](/configuration/route/rule/), [Dejanje pravila](/configuration/route/rule_action/), [Pravilo DNS](/configuration/dns/rule/) in [Dejanje pravila DNS](/configuration/dns/rule_action/).

Za navodila glejte [Selitev starih posebnih odhodnih povezav na dejanja pravil](/migration/#selitev-starih-posebnih-odhodnih-povezav-na-dejanja-pravil-migrate-legacy-special-outbounds-to-rule-actions), [Selitev starih polj dohodnih povezav na dejanja pravil](/migration/#selitev-starih-polj-dohodnih-povezav-na-dejanja-pravil-migrate-legacy-inbound-fields-to-rule-actions) in [Selitev starih možnosti usmerjanja DNS na dejanja pravil](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Podobno kot predhodno preverjanje ujemanja v programu Surge.

Za boljšo združljivost vmesnika TUN lahko z novimi dejanji pravil povezave zavrnete še pred vzpostavitvijo, in sicer s TCP RST (za povezave TCP) ali sporočilom ICMP o nedosegljivih vratih (za pakete UDP).

Glejte [Dejanje pravila](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Posodobitev quic-go na različico v0.48.1
* Popravljena nastavitev prehoda za TUN
* Popravki in izboljšave

#### 1.11.0-alpha.2

* Dodana opozorila ob uporabi opuščenih funkcij
* Popravki in izboljšave

#### 1.11.0-alpha.1

* Posodobitev quic-go na različico v0.48.0
* Popravki in izboljšave

### 1.10.1

* Popravki in izboljšave

### 1.10.0

Pomembne spremembe od različice 1.9

* Predstavljamo samodejno preusmerjanje **1**
* Dodana podpora za AdGuard DNS Filter **2**
* Polja za naslove TUN so združena **3**
* Dodane možnosti po meri za `auto-route` in `auto-redirect` **4**
* Ukinjena podpora za go1.18 in go1.19 **5**
* Dodana podpora za končno vejico v konfiguraciji JSON
* Izboljšano zaznavanje protokolov **6**
* Dodana nova vrsta nabora pravil `inline` **7**
* Dodane možnosti nadzora dostopa do vmesnika Clash API **8**
* Dodana postavka `rule_set_ip_cidr_accept_empty` za pravila filtriranja naslovov DNS **9**
* Dodana podpora za samodejno ponovno nalaganje lokalnih naborov pravil
* Posodobljena uporaba knjižnice fsnotify **10**
* Ukazu `rule-set match` je dodana podpora za naslove IP
* Dodan ukaz `rule-set decompile`
* Dodana postavka pravila `process_path_regex`
* Posodobitev uTLS na različico v1.6.7 **11**
* Optimizirana poraba pomnilnika pri naborih pravil **12**

**1**:

Nova funkcija samodejnega preusmerjanja omogoča, da TUN samodejno nastavi preusmerjanje povezav in s tem izboljša zmogljivost proxyja.

Ko je omogočeno samodejno preusmerjanje, nove možnosti za nabore naslovov poti omogočajo samodejno nastavitev pravil CIDR za ciljne naslove IP iz izbranega nabora pravil v požarnem zidu.

Za večjo zmogljivost promet do navedenih ali nenavedenih ciljev obide poti sing-box (tako lahko na primer usmerjevalnik še naprej strojno obdeluje neposredni promet).

Glejte [TUN](/configuration/inbound/tun).

**2**:

Nova funkcija omogoča uporabo seznamov AdGuard DNS Filter v programu sing-box brez programa AdGuard Home.

Glejte [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Glejte [Selitev](/migration/#polja-naslovov-tun-so-združena-tun-address-fields-are-merged).

**4**:

Glejte [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) in [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.10.0 potreben vsaj Go 1.20.

**6**:

Dodano je zaznavanje protokolov BitTorrent, DTLS, RDP in SSH.

Pri zaznavanju protokola QUIC se zdaj iz zahtev brskalnika Chromium pravilno pridobi ime strežnika. Prepoznati je mogoče tudi pogoste odjemalce QUIC, med njimi Chromium, Safari, Firefox in quic-go (vključno z uquic, ki se predstavlja kot Chrome).

**7**:

Nova vrsta [nabora pravil](/configuration/rule-set/) inline, ki je tudi privzeta, omogoča neposreden vnos pravil brez glave, ne da bi morali ustvariti datoteko z naborom pravil.

**8**:

Z novimi možnostmi nadzora dostopa lahko nadzornim ploščam Clash omogočite dostop do vmesnika Clash API v lokalnem omrežju. Dostop do vmesnika lahko tudi ročno omejite na izbrana spletna mesta.

Glejte [Clash API](/configuration/experimental/clash-api/).

**9**:

Glejte [Pravilo DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box zdaj pravilno uporablja knjižnico fsnotify in ne preneha spremljati ciljne datoteke, če jo izbrišete ali znova ustvarite s preimenovanjem (na primer z ukazom `mv`).

To vpliva na vse možnosti poti, ki podpirajo ponovno nalaganje, vključno z `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` in `rule_set.path`.

**11**:

Nekateri starejši prstni odtisi brskalnika Chrome so odstranjeni. Namesto njih se uporabi chrome. Glejte [utls](/configuration/shared/tls#utls).

**12**:

Glejte [Izvorna oblika zapisa](/configuration/rule-set/source-format/#version).

### 1.9.7

* Popravki in izboljšave

#### 1.10.0-beta.11

* Posodobitev uTLS na različico v1.6.7 **1**

**1**:

Nekateri starejši prstni odtisi brskalnika Chrome so odstranjeni. Namesto njih se uporabi chrome. Glejte [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Dodana postavka pravila `process_path_regex`
* Popravki in izboljšave

_Samostojne različice sing-box za macOS (>=1.9.5/<1.10.0-beta.11) se zdaj ob zagonu ustavijo brez sporočila o napaki. Za zagon morate sistemski razširitvi ročno dodeliti dovoljenje **Polni dostop do diska**. Verjetni razlog je sprememba Applove varnostne politike. V prihodnjih različicah bomo uporabnike na to opozorili._

### 1.9.6

* Popravki in izboljšave

### 1.9.5

* Posodobitev quic-go na različico v0.47.0
* Odpravljena napaka pri razreševanju domen pri neposrednem povezovanju
* Pridobitev praznega predpomnilnika DNS zdaj pravilno vrne napako
* Popravljena gradnja z go1.23
* Popravljeno zaznavanje protokola v podatkovnih tokovih
* Popravljena napačna preusmeritev v clash-api
* Odpravljeno uhajanje sredstev zaradi nezaprtih kanalov za dogodke WireGuard
* Odpravljena težava, zaradi katere se pri predpomnjenih povezavah niso upoštevali roki za branje
* V sistemu Windows odpravljen izbor nepovezanega vmesnika kot privzetega
* Posodobljeni identifikatorji svežnjev odjemalcev za platforme Apple **1**

**1**:

Glejte [Selitev](/migration/#posodobitve-identifikatorja-paketa-bundle-identifier-v-odjemalcih-za-platforme-apple-bundle-identifier-updates-in-apple-platform-clients).

Še vedno si prizadevamo, da bi bile vse aplikacije sing-box znova na voljo v trgovini App Store. Pričakujemo, da bo postopek končan v enem tednu (SFI je že na voljo v trgovini App Store, druge aplikacije pa v programu TestFlight).

#### 1.10.0-beta.8

* Popravki in izboljšave

_S pomočjo enega od uporabnikov spleta vračamo aplikacije sing-box v trgovino App Store. Pričakujemo, da bo postopek končan v enem mesecu (v programu TestFlight so že na voljo)._

#### 1.10.0-beta.7

* Posodobitev quic-go na različico v0.47.0
* Popravki in izboljšave

#### 1.10.0-beta.6

* Dodano zaznavanje protokola RDP
* Popravki in izboljšave

#### 1.10.0-beta.5

* Dodana podpora za PNA v vmesniku [Clash API](/configuration/experimental/clash-api/)
* Popravki in izboljšave

#### 1.10.0-beta.3

* Dodano zaznavanje protokola SSH
* Popravki in izboljšave

#### 1.10.0-beta.2

* Gradnja z go1.23
* Popravki in izboljšave

### 1.9.4

* Posodobitev quic-go na različico v0.46.0
* Posodobljeno obvladovanje zasičenosti z algoritmom BBR v Hysteria2
* Filtriranje namigov ipv4hint/ipv6hint v zapisih HTTPS glede na strategijo razreševanja domen
* Odpravljeno sesutje ob uporabi pravil za procese v sistemu Android
* Odpravljena napaka, zaradi katere so pravila filtriranja naslovov sprejemala tudi poizvedbe, ki niso bile za naslove IP
* Popravljen strežnik UDP za večuporabniške dohodne povezave Shadowsocks AEAD
* Popravljen privzeti seznam protokolov za pogajanje pri transportu V2Ray QUIC
* Popravljena privzeta končna vrednost v nastavitvah obsega vrat
* Popravljena ponastavitev transportov V2Ray
* Odpravljena napaka panic, do katere je prišlo, ko je nabor pravil ustvaril podvojene ključe za `domain_suffix`
* Odpravljeno uhajanje povezav UDP med zaznavanjem protokolov
* Popravki in izboljšave

_Zaradi težav z našim razvijalskim računom Apple aplikacij sing-box za platforme Apple začasno ni mogoče prenesti ali posodobiti. Če nam je vaše podjetje ali organizacija pripravljena pomagati pri vrnitvi v trgovino App Store, [stopite v stik z nami](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Posodobitev quic-go na različico v0.46.0
* Popravki in izboljšave

#### 1.10.0-alpha.25

* Dodana podpora za AdGuard DNS Filter **1**

**1**:

Nova funkcija omogoča uporabo seznamov AdGuard DNS Filter v programu sing-box brez programa AdGuard Home.

Glejte [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Dodana podpora za Chromium pri zaznavanju protokola QUIC
* Dodano prepoznavanje vrste odjemalca pri zaznavanju protokola QUIC **1**
* Popravki in izboljšave

**1**:

Pri zaznavanju protokola QUIC se zdaj iz zahtev brskalnika Chromium pravilno pridobi ime strežnika. Prepoznati je mogoče tudi pogoste odjemalce QUIC, med njimi Chromium, Safari, Firefox in quic-go (vključno z uquic, ki se predstavlja kot Chrome).

Glejte [Zaznavanje protokola](/configuration/route/sniff/) in [Pravilo usmerjanja](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimizirana poraba pomnilnika pri naborih pravil **1**
* Popravki in izboljšave

**1**:

Glejte [Izvorna oblika zapisa](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Dodano zaznavanje protokola DTLS
* Popravki in izboljšave

#### 1.10.0-alpha.19

* Dodan ukaz `rule-set decompile`
* Ukazu `rule-set match` je dodana podpora za naslove IP
* Popravki in izboljšave

#### 1.10.0-alpha.18

* Dodana nova vrsta nabora pravil `inline` **1**
* Dodana podpora za samodejno ponovno nalaganje lokalnih naborov pravil
* Posodobljena uporaba knjižnice fsnotify **2**
* Popravki in izboljšave

**1**:

Nova vrsta [nabora pravil](/configuration/rule-set/) inline, ki je tudi privzeta, omogoča neposreden vnos pravil brez glave, ne da bi morali ustvariti datoteko z naborom pravil.

**2**:

sing-box zdaj pravilno uporablja knjižnico fsnotify in ne preneha spremljati ciljne datoteke, če jo izbrišete ali znova ustvarite s preimenovanjem (na primer z ukazom `mv`).

To vpliva na vse možnosti poti, ki podpirajo ponovno nalaganje, vključno z `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` in `rule_set.path`.

#### 1.10.0-alpha.17

* Nekaj kaotičnih sprememb **1**
* Preimenovane postavke pravil `rule_set_ipcidr_match_source` **2**
* Dodana postavka `rule_set_ip_cidr_accept_empty` za pravila filtriranja naslovov DNS **3**
* Posodobitev quic-go na različico v0.45.1
* Popravki in izboljšave

**1**:

Nekatere stvari morda ne delujejo. Prosimo, sproti poročajte o težavah s to različico.

**2**:

Postavke `rule_set_ipcidr_match_source` v pravilih usmerjanja in DNS so preimenovane v `rule_set_ip_cidr_match_source`. Staro ime bo odstranjeno v različici sing-box 1.11.0.

**3**:

Glejte [Pravilo DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Dodane možnosti po meri za `auto-route` in `auto-redirect` **1**
* Popravki in izboljšave

**1**:

Glejte [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) in [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Polja za naslove TUN so združena **1**
* Dodana podpora za nabore naslovov poti pri samodejnem preusmerjanju **2**

**1**:

Glejte [Selitev](/migration/#polja-naslovov-tun-so-združena-tun-address-fields-are-merged).

**2**:

Nova funkcija omogoča samodejno nastavitev pravil CIDR za ciljne naslove IP iz izbranih naborov pravil v požarnem zidu.

Za večjo zmogljivost promet do navedenih ali nenavedenih ciljev obide poti sing-box (tako lahko na primer usmerjevalnik še naprej strojno obdeluje neposredni promet).

Glejte [route_address_set](/configuration/inbound/tun/#route_address_set) in [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Popravljena nepravilna nastavitev verige forward v nftables pri samodejnem preusmerjanju
* Popravki in izboljšave

### 1.9.3

* Popravki in izboljšave

#### 1.10.0-alpha.10

* Popravki in izboljšave

### 1.9.2

* Popravki in izboljšave

#### 1.10.0-alpha.8

* Ukinjena podpora za go1.18 in go1.19 **1**
* Posodobitev quic-go na različico v0.45.0
* Posodobljeno obvladovanje zasičenosti z algoritmom BBR v Hysteria2
* Popravki in izboljšave

**1**:

Zaradi težav pri vzdrževanju je za prevajanje različice sing-box 1.10.0 potreben vsaj Go 1.20.

### 1.9.1

* Popravki in izboljšave

#### 1.10.0-alpha.7

* Popravki in izboljšave

#### 1.10.0-alpha.5

* Izboljšano samodejno preusmerjanje **1**

**1**:

Dodani sta podpora za nftables in možnost prestrezanja prometa DNS.

Dohodne povezave TUN z možnostma `auto_route` in `auto_redirect` zdaj na usmerjevalnikih delujejo po pričakovanjih **brez dodatnih posegov**.

#### 1.10.0-alpha.4

* Popravljeno samodejno preusmerjanje **1**
* Izboljšano samodejno usmerjanje v sistemu Linux **2**

**1**:

Dohodne povezave TUN z možnostma `auto_route` in `auto_redirect` zdaj na usmerjevalnikih delujejo po pričakovanjih.

**2**:

Dohodne povezave TUN z možnostma `auto_route` in `strict_route` zdaj na usmerjevalnikih in strežnikih delujejo po pričakovanjih, vendar je treba posodobiti način uporabe možnosti [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Samodejno preusmerjanje je prestavljeno v TUN **1**
* Popravki in izboljšave

**1**:

Dodana je podpora za Linux.

Glejte [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Dodana podpora za končno vejico v konfiguraciji JSON
* Dodano preprosto samodejno preusmerjanje za Android **1**
* Dodano zaznavanje protokola BitTorrent **2**

**1**:

V odjemalcu sing-box za Android lahko uporabite dohodno povezavo redirect, ki prek ukaza su samodejno nastavi preusmerjanje prometa TCP za IPv4.

To lahko ublaži simptome pri nekaterih ljudeh z obsesivno-kompulzivno motnjo, ki menijo, da je mogoče s preusmerjanjem v primerjavi s sistemskim proxyjem HTTP občutno prihraniti pri porabi energije.

Glejte [Preusmerjanje](/configuration/inbound/redirect/).

**2**:

Glejte [Zaznavanje protokola](/configuration/route/sniff/).

### 1.9.0

* Popravki in izboljšave

Pomembne spremembe od različice 1.8

* Spremenjeno delovanje `domain_suffix` **1**
* Spremenjena oblika zapisa `process_path` v sistemu Windows **2**
* Dodane postavke pravil DNS za filtriranje naslovov **3**
* Dodana podpora za možnosti DNS `client-subnet` **4**
* Dodana podpora za predpomnjenje zavrnjenih odgovorov DNS **5**
* Dodani možnosti `bypass_domain` in `search_domain` za sistemski proxy HTTP **6**
* V pravila DNS dodana manjkajoča postavka `rule_set_ipcidr_match_source` **7**
* Dodana obravnava dogodkov napajanja v sistemu Windows
* Predpomnjenje za transport DNS fake-ip je vedno onemogočeno, če je `dns.independent_cache` onemogočen
* Izboljšano krajšanje odgovorov DNS
* Posodobljen protokol Hysteria
* Posodobitev quic-go na različico v0.43.1
* Posodobitev gVisor na različico 20240422.0
* Zaščita pred napadi TunnelVision **8**

**1**:

Glejte [Selitev](/migration/#posodobitev-vedenja-polja-domain_suffix-domain_suffix-behavior-update).

**2**:

Glejte [Selitev](/migration/#posodobitev-oblike-polja-process_path-v-sistemu-windows-process_path-format-update-on-windows).

**3**:

Nova funkcija DNS omogoča natančnejšo izbiro kitajskih spletnih mest, za katera se proxy obide s pomočjo **uhajanja poizvedb DNS**. Pri tej metodi ne uporabljajte nešifriranega lokalnega DNS.

Glejte [Stara polja za filtriranje naslovov](/configuration/dns/rule#stara-polja-filtra-naslovov-legacy-address-filter-fields).

Posodobljen je [primer odjemalca](/manual/proxy/client#obvoz-prometa-za-kitajske-uporabnike-traffic-bypass-usage-for-chinese-users).

**4**:

Glejte [DNS](/configuration/dns), [Strežnik DNS](/configuration/dns/server) in [Pravila DNS](/configuration/dns/rule).

Ker s to funkcijo v primeru, opisanem v različici `alpha.1`, poizvedbe DNS ne uhajajo več, smo posodobili [primer odjemalca](/manual/proxy/client#obvoz-prometa-za-kitajske-uporabnike-traffic-bypass-usage-for-chinese-users).

**5**:

Nova funkcija omogoča, da rezultate preverjanja [starih polj za filtriranje naslovov](/configuration/dns/rule/#stara-polja-filtra-naslovov-legacy-address-filter-fields) hranite v predpomnilniku do izteka veljavnosti.

**6**:

Glejte dohodno povezavo [TUN](/configuration/inbound/tun).

**7**:

Glejte [Pravilo DNS](/configuration/dns/rule/).

**8**:

Glejte [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Popravki in izboljšave

#### 1.9.0-rc.20

* Pri samodejnem usmerjanju v sistemu Linux ima prednost `*_route_address`
* Popravljeno delovanje `*_route_address` pri samodejnem usmerjanju v sistemu Darwin

#### 1.8.14

* Odpravljena napaka panic v Hysteria2
* Popravki in izboljšave

#### 1.9.0-rc.18

* Dodana podpora za predpone po meri v možnostih podomrežja odjemalca EDNS0
* Odpravljeno sesutje v Hysteria2
* Odpravljena težava s poškodovanimi podatki pri `store_rdrc`
* Posodobitev quic-go na različico v0.43.1
* Popravki in izboljšave

#### 1.9.0-rc.16

* Zaščita pred napadi TunnelVision **1**
* Popravki in izboljšave

**1**:

Glejte [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Popravki in izboljšave

#### 1.8.13

* Popravljena preslikava fake-ip
* Popravki in izboljšave

#### 1.9.0-rc.14

* Popravki in izboljšave

#### 1.9.0-rc.13

* Posodobljen protokol Hysteria
* Posodobitev quic-go na različico v0.43.0
* Posodobitev gVisor na različico 20240422.0
* Popravki in izboljšave

#### 1.8.12

* Zdaj imamo uradna repozitorija APT in DNF **1**
* Popravljen MTU paketov za protokole QUIC
* Popravki in izboljšave

**1**:

Na voljo so stabilne različice in različice beta. Glejte <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Popravki in izboljšave

#### 1.8.11

* Popravki in izboljšave

#### 1.8.10

* Popravki in izboljšave

#### 1.9.0-beta.17

* Posodobitev `quic-go` na različico v0.42.0
* Popravki in izboljšave

#### 1.9.0-beta.16

* Popravki in izboljšave

_Apple je začasno blokiral našo distribucijo prek programa TestFlight (morda zaradi prevelikega števila različic beta). Trenutno se ne morete pridružiti preizkušanju, namestiti ali posodobiti različice beta aplikacije sing-box. Prosimo za potrpežljivost, dokler se zadeva ne razreši._

#### 1.9.0-beta.14

* Posodobitev gVisor na različico 20240212.0-65-g71212d503
* Popravki in izboljšave

#### 1.8.9

* Popravki in izboljšave

#### 1.8.8

* Popravki in izboljšave

#### 1.9.0-beta.7

* Popravki in izboljšave

#### 1.9.0-beta.6

* Popravljene postavke pravil DNS za filtriranje naslovov **1**
* Odpravljena napaka, zaradi katere je odhodna povezava DNS vračala napačne podatke
* Popravki in izboljšave

**1**:

Odpravljena je težava, zaradi katere je bilo pravilo DNS za filtriranje naslovov v nekaterih okoliščinah neupravičeno zavrnjeno. Če ste omogočili `store_rdrc` za shranjevanje rezultatov, razmislite o čiščenju datoteke predpomnilnika.

#### 1.8.7

* Popravki in izboljšave

#### 1.9.0-alpha.15

* Popravki in izboljšave

#### 1.9.0-alpha.14

* Izboljšano krajšanje odgovorov DNS
* Popravki in izboljšave

#### 1.9.0-alpha.13

* Popravki in izboljšave

#### 1.8.6

* Popravki in izboljšave

#### 1.9.0-alpha.12

* Dodana obravnava dogodkov napajanja v sistemu Windows
* Predpomnjenje za transport DNS fake-ip je vedno onemogočeno, če je `dns.independent_cache` onemogočen
* Popravki in izboljšave

#### 1.9.0-alpha.11

* V pravila DNS dodana manjkajoča postavka `rule_set_ipcidr_match_source` **1**
* Popravki in izboljšave

**1**:

Glejte [Pravilo DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Dodani možnosti `bypass_domain` in `search_domain` za sistemski proxy HTTP **1**
* Popravki in izboljšave

**1**:

Glejte dohodno povezavo [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Dodana podpora za predpomnjenje zavrnjenih odgovorov DNS **1**
* Popravki in izboljšave

**1**:

Nova funkcija omogoča, da rezultate preverjanja [starih polj za filtriranje naslovov](/configuration/dns/rule/#stara-polja-filtra-naslovov-legacy-address-filter-fields) hranite v predpomnilniku do izteka veljavnosti.

#### 1.9.0-alpha.7

* Posodobitev gVisor na različico 20240206.0
* Popravki in izboljšave

#### 1.9.0-alpha.6

* Popravki in izboljšave

#### 1.9.0-alpha.3

* Posodobitev `quic-go` na različico v0.41.0
* Popravki in izboljšave

#### 1.9.0-alpha.2

* Dodana podpora za možnosti DNS `client-subnet` **1**
* Popravki in izboljšave

**1**:

Glejte [DNS](/configuration/dns), [Strežnik DNS](/configuration/dns/server) in [Pravila DNS](/configuration/dns/rule).

Ker s to funkcijo v primeru, opisanem v različici `alpha.1`, poizvedbe DNS ne uhajajo več, smo posodobili [primer odjemalca](/manual/proxy/client#obvoz-prometa-za-kitajske-uporabnike-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Spremenjeno delovanje `domain_suffix` **1**
* Spremenjena oblika zapisa `process_path` v sistemu Windows **2**
* Dodane postavke pravil DNS za filtriranje naslovov **3**

**1**:

Glejte [Selitev](/migration/#posodobitev-vedenja-polja-domain_suffix-domain_suffix-behavior-update).

**2**:

Glejte [Selitev](/migration/#posodobitev-oblike-polja-process_path-v-sistemu-windows-process_path-format-update-on-windows).

**3**:

Nova funkcija DNS omogoča natančnejšo izbiro kitajskih spletnih mest, za katera se proxy obide s pomočjo **uhajanja poizvedb DNS**. Pri tej metodi ne uporabljajte nešifriranega lokalnega DNS.

Glejte [Stara polja za filtriranje naslovov](/configuration/dns/rule#stara-polja-filtra-naslovov-legacy-address-filter-fields).

Posodobljen je [primer odjemalca](/manual/proxy/client#obvoz-prometa-za-kitajske-uporabnike-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Popravki in izboljšave

#### 1.8.4

* Popravki in izboljšave

#### 1.8.2

* Popravki in izboljšave

#### 1.8.1

* Popravki in izboljšave

### 1.8.0

* Popravki in izboljšave

Pomembne spremembe od različice 1.7

* Nastavitve datoteke predpomnilnika so iz vmesnika Clash API prestavljene med samostojne možnosti **1**
* Predstavljamo [nabore pravil](/configuration/rule-set/) **2**
* Dodani ukazi `sing-box geoip`, `sing-box geosite` in `sing-box rule-set` **3**
* Omogočeno gnezdenje logičnih pravil **4**
* Pravili `source_ip_is_private` in `ip_is_private` sta zdaj samostojni **5**
* Sporočila o napakah pri dekodiranju JSON zdaj vključujejo kontekst **6**
* Notranje poizvedbe fake-ip se zavrnejo **7**
* Dodana podpora za GSO pri TUN in sistemskem vmesniku WireGuard **8**
* Dodana možnost `idle_timeout` za odhodno povezavo URLTest **9**
* Dodano preprosto zaznavanje povratne zanke
* Optimizirana poraba pomnilnika za nedejavne povezave
* Posodobitev uTLS na različico 1.5.4 **10**
* Posodobljene odvisnosti **11**

**1**:

Glejte [Datoteka predpomnilnika](/configuration/experimental/cache-file/) in [Selitev](/migration/#selitev-datoteke-predpomnilnika-iz-clash-api-v-samostojne-možnosti-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Nabori pravil so samostojne zbirke pravil, ki jih lahko za večjo zmogljivost prevedete v binarno obliko. V primerjavi s starimi viri GeoIP in Geosite lahko vsebujejo več vrst pravil, se hitreje naložijo, porabijo manj pomnilnika in se samodejno posodabljajo.

Glejte [Usmerjanje#rule_set](/configuration/route/#rule_set), [Pravilo usmerjanja](/configuration/route/rule/), [Pravilo DNS](/configuration/dns/rule/), [Nabor pravil](/configuration/rule-set/), [Izvorna oblika zapisa](/configuration/rule-set/source-format/) in [Pravilo brez glave](/configuration/rule-set/headless-rule/).

Za selitev virov GEO glejte [Selitev GeoIP na nabore pravil](/migration/#selitev-geoip-na-nabore-pravil-migrate-geoip-to-rule-sets) in [Selitev Geosite na nabore pravil](/migration/#selitev-geosite-na-nabore-pravil-migrate-geosite-to-rule-sets).

**3**:

Z novimi ukazi lahko upravljate vire GeoIP, Geosite in nabore pravil ter preselite vire GEO v nabore pravil.

**4**:

Logična pravila v pravilih usmerjanja, pravilih DNS in novem pravilu brez glave lahko zdaj vsebujejo ugnezdena logična pravila.

**5**:

Država `private` v GeoIP ni nikoli obstajala. To možnost je zagotavljal sam V2Ray. Ker je GeoIP opuščen, je to pravilo zdaj samostojno. Glejte [Selitev](/migration/#selitev-geoip-na-nabore-pravil-migrate-geoip-to-rule-sets).

**6**:

Napake pri razčlenjevanju JSON zdaj vključujejo pot do trenutnega ključa. To velja le za gradnje z različico Go 1.21 ali novejšo.

**7**:

Vse notranje poizvedbe DNS zdaj preskočijo pravila DNS, pri katerih je `server` vrste `fakeip`. Privzeti strežnik DNS ne more več biti vrste `fakeip`.

Sprememba namenoma preprečuje napačno uporabo in praviloma ne zahteva nobenega ukrepanja.

**8**:

Glejte dohodno povezavo [TUN](/configuration/inbound/tun/) in odhodno povezavo [WireGuard](/configuration/outbound/wireguard/).

**9**:

Ko je URLTest določen čas nedejaven, se načrtovano preverjanje zakasnitve začasno ustavi.

**10**:

Dodanih je nekaj novih [prstnih odtisov](/configuration/shared/tls#utls). Od te izdaje naprej uTLS zahteva vsaj Go 1.20.

**11**:

Posodobljeni `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` in `wireguard-go` na najnovejše različice, `quic-go` na `0.40.1` in `gvisor` na `20231204.0`

#### 1.8.0-rc.11

* Popravki in izboljšave

#### 1.7.8

* Popravki in izboljšave

#### 1.8.0-rc.10

* Popravki in izboljšave

#### 1.7.7

* Popravljeno preverjanje veljavnosti polja `path` pri transportu V2Ray **1**
* Popravki in izboljšave

**1**:

Glejte [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Popravki in izboljšave

#### 1.8.0-rc.3

* Popravljeno preverjanje veljavnosti polja `path` pri transportu V2Ray **1**
* Popravki in izboljšave

**1**:

Glejte [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Popravki in izboljšave

#### 1.8.0-rc.1

* Popravki in izboljšave

#### 1.8.0-beta.9

* Dodano preprosto zaznavanje povratne zanke
* Popravki in izboljšave

#### 1.7.5

* Popravki in izboljšave

#### 1.8.0-alpha.17

* Dodana podpora za GSO pri TUN in sistemskem vmesniku WireGuard **1**
* Posodobitev uTLS na različico 1.5.4 **2**
* Posodobljene odvisnosti **3**
* Popravki in izboljšave

**1**:

Glejte dohodno povezavo [TUN](/configuration/inbound/tun/) in odhodno povezavo [WireGuard](/configuration/outbound/wireguard/).

**2**:

Dodanih je nekaj novih [prstnih odtisov](/configuration/shared/tls#utls). Od te izdaje naprej uTLS zahteva vsaj Go 1.20.

**3**:

Posodobljeni `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` in `wireguard-go` na najnovejše različice ter `gvisor` na `20231204.0`

Morda bo kaj prenehalo delovati. Srečno!

#### 1.7.4

* Popravki in izboljšave

_Zaradi dolgega čakanja bomo to različico izdali, ne da bi čakali na odobritev v trgovini Apple App Store. Posodobitve za platforme Apple bodo zato na voljo z zamudo._

#### 1.8.0-alpha.16

* Popravki in izboljšave

#### 1.8.0-alpha.15

* Nekaj kaotičnih sprememb **1**
* Popravki in izboljšave

**1**:

Optimizacija porabe pomnilnika pri nedejavnih povezavah lahko vpliva na naslednje protokole.

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Strežnik proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksiranje | ✗ | ✓ |
| Običajni TLS (Trojan/VLESS brez dodatnih podprotokolov) | ✓ | /                |
| Drugi protokoli | ✗ | ✗ |

Hkrati lahko preneha delovati kar koli od obstoječih funkcij, zato prosimo, da sproti poročate o težavah s to različico.

#### 1.8.0-alpha.13

* Popravki in izboljšave

#### 1.8.0-alpha.10

* Dodana možnost `idle_timeout` za odhodno povezavo URLTest **1**
* Popravki in izboljšave

**1**:

Ko je URLTest določen čas nedejaven, se načrtovano preverjanje zakasnitve začasno ustavi.

#### 1.7.2

* Popravki in izboljšave

#### 1.8.0-alpha.8

* Sporočila o napakah pri dekodiranju JSON zdaj vključujejo kontekst **1**
* Notranje poizvedbe fake-ip se zavrnejo **2**
* Popravki in izboljšave

**1**:

Napake pri razčlenjevanju JSON zdaj vključujejo pot do trenutnega ključa. To velja le za gradnje z različico Go 1.21 ali novejšo.

**2**:

Vse notranje poizvedbe DNS zdaj preskočijo pravila DNS, pri katerih je `server` vrste `fakeip`. Privzeti strežnik DNS ne more več biti vrste `fakeip`.

Sprememba namenoma preprečuje napačno uporabo in praviloma ne zahteva nobenega ukrepanja.

#### 1.8.0-alpha.7

* Popravki in izboljšave

#### 1.7.1

* Popravki in izboljšave

#### 1.8.0-alpha.6

* Popravljena logika preverjanja ujemanja z nabori pravil **1**
* Popravki in izboljšave

**1**:

Pravila v postavki `rule_set` je zdaj mogoče logično obravnavati kot del pravila, ki uporablja nabore pravil. Ni več nujno, da zanje v celoti velja logična operacija IN.

#### 1.8.0-alpha.5

* Vzporedna inicializacija naborov pravil
* Pravili `source_ip_is_private` in `ip_is_private` sta zdaj samostojni **1**

**1**:

Država `private` v GeoIP ni nikoli obstajala. To možnost je zagotavljal sam V2Ray. Ker je GeoIP opuščen, je to pravilo zdaj samostojno. Glejte [Selitev](/migration/#selitev-geoip-na-nabore-pravil-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Nastavitve datoteke predpomnilnika so iz vmesnika Clash API prestavljene med samostojne možnosti **1**
* Predstavljamo [nabore pravil](/configuration/rule-set/) **2**
* Dodani ukazi `sing-box geoip`, `sing-box geosite` in `sing-box rule-set` **3**
* Omogočeno gnezdenje logičnih pravil **4**

**1**:

Glejte [Datoteka predpomnilnika](/configuration/experimental/cache-file/) in [Selitev](/migration/#selitev-datoteke-predpomnilnika-iz-clash-api-v-samostojne-možnosti-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Nabori pravil so samostojne zbirke pravil, ki jih lahko za večjo zmogljivost prevedete v binarno obliko. V primerjavi s starimi viri GeoIP in Geosite lahko vsebujejo več vrst pravil, se hitreje naložijo, porabijo manj pomnilnika in se samodejno posodabljajo.

Glejte [Usmerjanje#rule_set](/configuration/route/#rule_set), [Pravilo usmerjanja](/configuration/route/rule/), [Pravilo DNS](/configuration/dns/rule/), [Nabor pravil](/configuration/rule-set/), [Izvorna oblika zapisa](/configuration/rule-set/source-format/) in [Pravilo brez glave](/configuration/rule-set/headless-rule/).

Za selitev virov GEO glejte [Selitev GeoIP na nabore pravil](/migration/#selitev-geoip-na-nabore-pravil-migrate-geoip-to-rule-sets) in [Selitev Geosite na nabore pravil](/migration/#selitev-geosite-na-nabore-pravil-migrate-geosite-to-rule-sets).

**3**:

Z novimi ukazi lahko upravljate vire GeoIP, Geosite in nabore pravil ter preselite vire GEO v nabore pravil.

**4**:

Logična pravila v pravilih usmerjanja, pravilih DNS in novem pravilu brez glave lahko zdaj vsebujejo ugnezdena logična pravila.

### 1.7.0

* Popravki in izboljšave

Pomembne spremembe od različice 1.6

* Dodana [podpora za izključitev poti](/configuration/inbound/tun/) pri dohodni povezavi TUN
* Dodana [možnost poslušanja za dohodne povezave](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Dodana podpora za [transport V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Strežnika za multipleksiranje in UoT sta prestavljena v dohodno povezavo **3**
* Dodana podpora za TCP Brutal pri multipleksiranju **4**
* Dodani pravili usmerjanja in DNS za `wifi_ssid` in `wifi_bssid` **5**
* Posodobitev quic-go na različico v0.40.0
* Posodobitev gVisor na različico 20231113.0

**1**:

Če je možnost omogočena, se pri zahtevah za posredovanje prometa UDP, naslovljenih na domeno, v odgovoru namesto preslikane domene pošlje prvotni naslov paketa.

Ta možnost zagotavlja združljivost z odjemalci, ki ne podpirajo prejemanja paketov UDP z domenskimi naslovi, na primer s programom Surge.

**2**:

Uvedeno v različici V2Ray 5.10.0.

Novi transport HTTPUpgrade je zmogljivejši od WebSocket in primernejši za zlorabo omrežij CDN.

**3**:

Od različice 1.7.0 podpora za multipleksiranje ni več privzeto omogočena. Izrecno jo morate vklopiti v možnostih dohodne povezave.

**4**

Algoritem Hysteria Brutal za obvladovanje zasičenosti v protokolu TCP. Na strežniku Linux je treba namestiti modul jedra. Za podrobnosti glejte [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Podprto samo v grafičnih odjemalcih za Android in platforme Apple.

#### 1.7.0-rc.3

* Popravki in izboljšave

#### 1.6.7

* Samostojnemu grafičnemu odjemalcu za macOS dodan gumb za odstranitev sistemske razširitve
* Dodan manjkajoči uporabniški kontekst za UDP pri dohodnih povezavah TUIC in Hysteria2
* Popravki in izboljšave

#### 1.7.0-rc.2

* Dodan manjkajoči uporabniški kontekst za UDP pri dohodnih povezavah TUIC in Hysteria2
* Samostojnemu grafičnemu odjemalcu za macOS dodan gumb za odstranitev sistemske razširitve

#### 1.6.6

* Popravki in izboljšave

#### 1.7.0-rc.1

* Popravki in izboljšave

#### 1.7.0-beta.5

* Posodobitev gVisor na različico 20231113.0
* Popravki in izboljšave

#### 1.7.0-beta.4

* Dodani pravili usmerjanja in DNS za `wifi_ssid` in `wifi_bssid` **1**
* Popravki in izboljšave

**1**:

Podprto samo v grafičnih odjemalcih za Android in platforme Apple.

#### 1.7.0-beta.3

* Odpravljena nepravilna ponastavitev ničelne vrednosti TTL
* Popravki in izboljšave

#### 1.6.5

* Odpravljeno sesutje ob neuspešnem preverjanju pristnosti dohodne povezave TUIC
* Popravki in izboljšave

#### 1.7.0-beta.2

* Odpravljeno sesutje ob neuspešnem preverjanju pristnosti dohodne povezave TUIC
* Posodobitev quic-go na različico v0.40.0
* Popravki in izboljšave

#### 1.6.4

* Popravki in izboljšave

#### 1.7.0-beta.1

* Popravki in izboljšave

#### 1.6.3

* Popravljeno samodejno posodabljanje profilov v sistemih iOS in Android
* Popravki in izboljšave

#### 1.7.0-alpha.11

* Popravljeno samodejno posodabljanje profilov v sistemih iOS in Android
* Popravki in izboljšave

#### 1.7.0-alpha.10

* Odpravljena težava z delovanjem tcp-brutal s TLS
* Odpravljena težava, zaradi katere se odjemalec za Android v nekaterih primerih ni zaprl
* Popravki in izboljšave

#### 1.6.2

* Popravki in izboljšave

#### 1.6.1

* Naš [odjemalec za Android](/clients/android/) je zdaj na voljo v trgovini Google Play ▶️
* Popravki in izboljšave

#### 1.7.0-alpha.6

* Popravki in izboljšave

#### 1.7.0-alpha.4

* Strežnika za multipleksiranje in UoT sta prestavljena v dohodno povezavo **1**
* Dodana podpora za TCP Brutal pri multipleksiranju **2**

**1**:

Od različice 1.7.0 podpora za multipleksiranje ni več privzeto omogočena. Izrecno jo morate vklopiti v možnostih dohodne povezave.

**2**

Algoritem Hysteria Brutal za obvladovanje zasičenosti v protokolu TCP. Na strežniku Linux je treba namestiti modul jedra. Za podrobnosti glejte [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Dodana podpora za [transport V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Popravki in izboljšave

**1**:

Uvedeno v različici V2Ray 5.10.0.

Novi transport HTTPUpgrade je zmogljivejši od WebSocket in primernejši za zlorabo omrežij CDN.

### 1.6.0

* Popravki in izboljšave

Pomembne spremembe od različice 1.5

* Naš [odjemalec za Apple tvOS](/clients/apple/) je zdaj na voljo v trgovini App Store 🍎
* Posodobljeno obvladovanje zasičenosti z algoritmom BBR za TUIC in Hysteria2 **1**
* Posodobljeno obvladovanje zasičenosti z algoritmom Brutal za Hysteria2
* Dodana možnost `brutal_debug` za Hysteria2
* Posodobljen starejši protokol Hysteria **2**
* Dodan ukaz za ustvarjanje para ključev za samopodpisano potrdilo TLS
* Po dogovoru so bile odstranjene [opuščene funkcije](/deprecated/)

**1**:

Nobena od obstoječih izvedb algoritma BBR za obvladovanje zasičenosti v jeziku Go ni bila pregledana ali preverjena s preizkusi enot. Namen te posodobitve je odpraviti pomanjkljivosti stare izvedbe pri večkratnem pošiljanju, lahko pa povzroči nove težave.

**2**

Po pogovoru s prvotnim avtorjem smo parametre algoritma Brutal za obvladovanje zasičenosti in protokola QUIC v starem protokolu (Hysteria 1) uskladili s protokolom Hysteria 2

#### 1.7.0-alpha.2

* Odpravljene napake, uvedene v različici 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Dodana [podpora za izključitev poti](/configuration/inbound/tun/) pri dohodni povezavi TUN
* Dodana [možnost poslušanja za dohodne povezave](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Popravki in izboljšave

**1**:

Če je možnost omogočena, se pri zahtevah za posredovanje prometa UDP, naslovljenih na domeno, v odgovoru namesto preslikane domene pošlje prvotni naslov paketa.

Ta možnost zagotavlja združljivost z odjemalci, ki ne podpirajo prejemanja paketov UDP z domenskimi naslovi, na primer s programom Surge.

#### 1.5.5

* Popravljeno delovanje možnosti `auto_route` za IPv6 v sistemu Linux **1**
* Dodane gradnje za starejše različice sistemov Windows in macOS **2**
* Popravki in izboljšave

**1**:

Če je `auto_route` omogočen in `strict_route` onemogočen, je naprava zdaj dosegljiva z zunanjih naslovov IPv6.

**2**:

Zgrajeno z različico Go 1.20, zadnjo, ki deluje v sistemih Windows 7, 8, Server 2008, Server 2012 ter macOS 10.13 High Sierra in 10.14 Mojave.

#### 1.6.0-rc.4

* Popravki in izboljšave

#### 1.6.0-rc.1

* Dodane gradnje za starejše različice sistemov Windows in macOS **1**
* Popravki in izboljšave

**1**:

Zgrajeno z različico Go 1.20, zadnjo, ki deluje v sistemih Windows 7, 8, Server 2008, Server 2012 ter macOS 10.13 High Sierra in 10.14 Mojave.

#### 1.6.0-beta.4

* Popravljeno delovanje možnosti `auto_route` za IPv6 v sistemu Linux **1**
* Popravki in izboljšave

**1**:

Če je `auto_route` omogočen in `strict_route` onemogočen, je naprava zdaj dosegljiva z zunanjih naslovov IPv6.

#### 1.5.4

* Odpravljeno sesutje predpomnilnika Clash v napravah arm32
* Popravki in izboljšave

#### 1.6.0-beta.3

* Posodobljen starejši protokol Hysteria **1**
* Popravki in izboljšave

**1**

Po pogovoru s prvotnim avtorjem smo parametre algoritma Brutal za obvladovanje zasičenosti in protokola QUIC v starem protokolu (Hysteria 1) uskladili s protokolom Hysteria 2

#### 1.6.0-beta.2

* Dodan ukaz za ustvarjanje para ključev za samopodpisano potrdilo TLS
* Posodobljeno obvladovanje zasičenosti z algoritmom Brutal za Hysteria2
* Odpravljeno sesutje predpomnilnika Clash v napravah arm32
* Posodobitev golang.org/x/net na različico v0.17.0
* Popravki in izboljšave

#### 1.6.0-beta.3

* Posodobljen starejši protokol Hysteria **1**
* Popravki in izboljšave

**1**

Po pogovoru s prvotnim avtorjem smo parametre algoritma Brutal za obvladovanje zasičenosti in protokola QUIC v starem protokolu (Hysteria 1) uskladili s protokolom Hysteria 2

#### 1.6.0-beta.2

* Dodan ukaz za ustvarjanje para ključev za samopodpisano potrdilo TLS
* Posodobljeno obvladovanje zasičenosti z algoritmom Brutal za Hysteria2
* Odpravljeno sesutje predpomnilnika Clash v napravah arm32
* Posodobitev golang.org/x/net na različico v0.17.0
* Popravki in izboljšave

#### 1.5.3

* Odpravljene težave pri uporabi sistema Android 14
* Popravki in izboljšave

#### 1.6.0-beta.1

* Popravki in izboljšave

#### 1.6.0-alpha.5

* Odpravljene težave pri uporabi sistema Android 14
* Posodobljeno obvladovanje zasičenosti z algoritmom BBR za TUIC in Hysteria2 **1**
* Popravki in izboljšave

**1**:

Nobena od obstoječih izvedb algoritma BBR za obvladovanje zasičenosti v jeziku Go ni bila pregledana ali preverjena s preizkusi enot. Namen te posodobitve je odpraviti uhajanje pomnilnika v novi izvedbi, uvedeni v različici 1.6.0-alpha.1, lahko pa povzroči nove težave.

#### 1.6.0-alpha.4

* Dodana možnost `brutal_debug` za Hysteria2
* Popravki in izboljšave

#### 1.5.2

* Naš [odjemalec za Apple tvOS](/clients/apple/) je zdaj na voljo v trgovini App Store 🍎
* Popravki in izboljšave

#### 1.6.0-alpha.3

* Popravki in izboljšave

#### 1.6.0-alpha.2

* Popravki in izboljšave

#### 1.5.1

* Popravki in izboljšave

#### 1.6.0-alpha.1

* Posodobljeno obvladovanje zasičenosti z algoritmom BBR za TUIC in Hysteria2 **1**
* Posodobitev quic-go na različico v0.39.0
* Posodobitev gVisor na različico 20230814.0
* Po dogovoru so bile odstranjene [opuščene funkcije](/deprecated/)
* Popravki in izboljšave

**1**:

Nobena od obstoječih izvedb algoritma BBR za obvladovanje zasičenosti v jeziku Go ni bila pregledana ali preverjena s preizkusi enot. Namen te posodobitve je odpraviti pomanjkljivosti stare izvedbe pri večkratnem pošiljanju, lahko pa povzroči nove težave.

### 1.5.0

* Popravki in izboljšave

Pomembne spremembe od različice 1.4

* Dodana podpora za [strežnik ECH](/configuration/shared/tls/) pri TLS
* Izboljšana konfiguracija odjemalca TLS ECH
* Dodan generator parov ključev TLS ECH **1**
* Dodana podpora za TLS ECH pri protokolih, ki temeljijo na QUIC **2**
* Dodana podpora za KDE pri možnosti `set_system_proxy` za dohodno povezavo HTTP
* Dodana podpora za protokol Hysteria2 **3**
* Dodana možnost `interrupt_exist_connections` za odhodni povezavi `Selector` in `URLTest` **4**
* Dodana podpora za izziv DNS01 pri izdajatelju potrdil TLS ACME **5**
* Dodan ukaz `merge` **6**
* Označene [opuščene funkcije](/deprecated/)

**1**:

Ukaz `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podprte so vse dohodne in odhodne povezave, vključno z `Naiveproxy`, `Hysteria[/2]`, `TUIC` in `V2ray QUIC transport`.

**3**:

Glejte [Dohodna povezava Hysteria2](/configuration/inbound/hysteria2/) in [Odhodna povezava Hysteria2](/configuration/outbound/hysteria2/).

Opis protokola je na voljo na [https://v2.hysteria.network](https://v2.hysteria.network).

**4**:

Ob spremembi izbrane odhodne povezave prekine obstoječe povezave.

Ta nastavitev vpliva samo na dohodne povezave. Notranje povezave se vedno prekinejo.

**5**:

Podprta sta samo `Alibaba Cloud DNS` in `Cloudflare`. Glejte [Polja ACME](/configuration/shared/tls#polja-acme-acme-fields) in [Polja izziva DNS01](/configuration/shared/dns01_challenge/).

**6**:

Ukaz tudi razčleni vire, navedene s potmi v konfiguracijski datoteki, in jih nadomesti z vdelano konfiguracijo. Med take vire spadajo potrdila TLS in zasebni ključi SSH.

#### 1.5.0-rc.6

* Popravki in izboljšave

#### 1.4.6

* Popravki in izboljšave

#### 1.5.0-rc.5

* Odpravljena ranljivost zaradi nepravilnega preverjanja pristnosti pri dohodni povezavi SOCKS5
* Popravki in izboljšave

**Varnostno obvestilo**

Ta posodobitev odpravlja ranljivost zaradi nepravilnega preverjanja pristnosti pri dohodni povezavi SOCKS v programu sing-box. Napadalec je lahko s posebej oblikovanimi zahtevami obšel preverjanje pristnosti uporabnikov. Vsem, ki imajo strežnike SOCKS s preverjanjem pristnosti uporabnikov izpostavljene v nezavarovanem okolju, priporočamo takojšnjo posodobitev.

#### 1.4.5

* Odpravljena ranljivost zaradi nepravilnega preverjanja pristnosti pri dohodni povezavi SOCKS5
* Popravki in izboljšave

**Varnostno obvestilo**

Ta posodobitev odpravlja ranljivost zaradi nepravilnega preverjanja pristnosti pri dohodni povezavi SOCKS v programu sing-box. Napadalec je lahko s posebej oblikovanimi zahtevami obšel preverjanje pristnosti uporabnikov. Vsem, ki imajo strežnike SOCKS s preverjanjem pristnosti uporabnikov izpostavljene v nezavarovanem okolju, priporočamo takojšnjo posodobitev.

#### 1.5.0-rc.3

* Popravki in izboljšave

#### 1.5.0-beta.12

* Dodan ukaz `merge` **1**
* Popravki in izboljšave

**1**:

Ukaz tudi razčleni vire, navedene s potmi v konfiguracijski datoteki, in jih nadomesti z vdelano konfiguracijo. Med take vire spadajo potrdila TLS in zasebni ključi SSH.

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

* Dodana podpora za izziv DNS01 pri izdajatelju potrdil TLS ACME **1**
* Popravki in izboljšave

**1**:

Podprta sta samo `Alibaba Cloud DNS` in `Cloudflare`. Glejte [Polja ACME](/configuration/shared/tls#polja-acme-acme-fields) in [Polja izziva DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Dodana možnost `interrupt_exist_connections` za odhodni povezavi `Selector` in `URLTest` **1**
* Popravki in izboljšave

**1**:

Ob spremembi izbrane odhodne povezave prekine obstoječe povezave.

Ta nastavitev vpliva samo na dohodne povezave. Notranje povezave se vedno prekinejo.

#### 1.4.3

* Popravki in izboljšave

#### 1.5.0-beta.8

* Popravki in izboljšave

#### 1.4.2

* Popravki in izboljšave

#### 1.5.0-beta.6

* Izboljšana združljivost z uradnim strežnikom in odjemalcem Hysteria2
* Popravki in izboljšave
* Označene [opuščene funkcije](/deprecated/)

#### 1.5.0-beta.3

* Popravki in izboljšave
* Posodobljena dokumentacija za Hysteria2 **1**

**1**:

Dodane so opombe o težavah pri uporabi uradnega strežnika in odjemalca Hysteria2, kadar je nastavljeno `fastOpen=false` ali je MTU za UDP vsaj 1200.

#### 1.5.0-beta.2

* Dodana podpora za protokol Hysteria2 **1**
* Popravki in izboljšave

**1**:

Glejte [Dohodna povezava Hysteria2](/configuration/inbound/hysteria2/) in [Odhodna povezava Hysteria2](/configuration/outbound/hysteria2/).

Opis protokola je na voljo na [https://v2.hysteria.network](https://v2.hysteria.network).

#### 1.5.0-beta.1

* Dodana podpora za [strežnik ECH](/configuration/shared/tls/) pri TLS
* Izboljšana konfiguracija odjemalca TLS ECH
* Dodan generator parov ključev TLS ECH **1**
* Dodana podpora za TLS ECH pri protokolih, ki temeljijo na QUIC **2**
* Dodana podpora za KDE pri možnosti `set_system_proxy` za dohodno povezavo HTTP

**1**:

Ukaz `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podprte so vse dohodne in odhodne povezave, vključno z `Naiveproxy`, `Hysteria`, `TUIC` in `V2ray QUIC transport`.

#### 1.4.1

* Popravki in izboljšave

### 1.4.0

* Odpravljene napake in posodobljene odvisnosti

Pomembne spremembe od različice 1.3

* Dodana podpora za TUIC **1**
* Dodana možnost `udp_over_stream` za odjemalca TUIC **2**
* Dodana podpora za MultiPath TCP **3**
* Dodani možnosti `include_interface` in `exclude_interface` za dohodno povezavo TUN
* Ponavljajoča se opravila se začasno ustavijo, ko ni omrežja ali je naprava nedejavna
* Izboljšani odjemalci za Android in platforme Apple

*1*:

Glejte [Dohodna povezava TUIC](/configuration/inbound/tuic/) in [Odhodna povezava TUIC](/configuration/outbound/tuic/).

**2**:

To je prilagoditev [protokola UDP prek TCP](/configuration/shared/udp-over-tcp/) za TUIC, ki omogoča posredovanje prometa UDP prek tokov QUIC. Sam TUIC tega načina ne ponuja. Ker gre za dodatni protokol, morate kot strežnik uporabiti sing-box ali drug program, združljiv s tem protokolom.

Pri običajnem posredovanju prometa UDP ta način ne prinaša koristi. Uporabite ga le za posredovanje pretočnega prometa UDP (predvsem tokov QUIC).

*3*:

sing-box mora biti preveden z različico Go 1.21.

#### 1.4.0-rc.3

* Popravki in izboljšave

#### 1.4.0-rc.2

* Popravki in izboljšave

#### 1.4.0-rc.1

* Popravljeno delovanje UDP v TUIC

#### 1.4.0-beta.6

* Dodana možnost `udp_over_stream` za odjemalca TUIC **1**
* Dodani možnosti `include_interface` in `exclude_interface` za dohodno povezavo TUN
* Popravki in izboljšave

**1**:

To je prilagoditev [protokola UDP prek TCP](/configuration/shared/udp-over-tcp/) za TUIC, ki omogoča posredovanje prometa UDP prek tokov QUIC. Sam TUIC tega načina ne ponuja. Ker gre za dodatni protokol, morate kot strežnik uporabiti sing-box ali drug program, združljiv s tem protokolom.

Pri običajnem posredovanju prometa UDP ta način ne prinaša koristi. Uporabite ga le za posredovanje pretočnega prometa UDP (predvsem tokov QUIC).

#### 1.4.0-beta.5

* Popravki in izboljšave

#### 1.4.0-beta.4

* Grafični odjemalci si zapomnijo, katere skupine so razširjene
* Popravki in izboljšave

#### 1.4.0-beta.3

* Popravki in izboljšave

#### 1.4.0-beta.2

* Dodana podpora za MultiPath TCP **1**
* Zaradi sprememb v izvornih projektih je ukinjena podpora za QUIC v različicah Go 1.18 in 1.19
* Popravki in izboljšave

*1*:

sing-box mora biti preveden z različico Go 1.21.

#### 1.4.0-beta.1

* Dodana podpora za TUIC **1**
* Ponavljajoča se opravila se začasno ustavijo, ko ni omrežja ali je naprava nedejavna
* Popravki in izboljšave

*1*:

Glejte [Dohodna povezava TUIC](/configuration/inbound/tuic/) in [Odhodna povezava TUIC](/configuration/outbound/tuic/).

#### 1.3.6

* Popravki in izboljšave

#### 1.3.5

* Popravki in izboljšave
* Predstavljamo naše odjemalske aplikacije za [Apple tvOS](/clients/apple/) **1**
* Odjemalcu za Android dodana podpora za nastavitve proxyja po aplikacijah in sprožilce ob namestitvi ali posodobitvi aplikacije
* Odjemalcem za Android, iOS in macOS dodana podpora za skupno rabo profilov

**1**:

Ker aplikacija zahteva tvOS 17, je za zdaj ni mogoče oddati v trgovino App Store. Prenesete jo lahko le prek programa TestFlight.

#### 1.3.4

* Popravki in izboljšave
* Zdaj smo v trgovini [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) in vedno bomo brezplačni! Zaradi strožjega in počasnejšega postopka pregleda bodo različice za trgovino izhajale z zamudo.
* Pripravili smo samostojno različico odjemalca za macOS (prvotna razširitev aplikacije je odvisna od distribucije prek trgovine App Store). Med datotekami izdaje jo lahko prenesete kot SFM-version-universal.zip.

#### 1.3.3

* Popravki in izboljšave

#### 1.3.1-rc.1

* Odpravljene napake in posodobljene odvisnosti

#### 1.3.1-beta.3

* Predstavljamo naši [novi odjemalski aplikaciji za iOS](/clients/apple/) in [macOS](/clients/apple/) **1**
* Popravki in izboljšave

**1**:

Stara povezava za TestFlight in stara aplikacija nista več veljavni.

#### 1.3.1-beta.2

* Odpravljene napake in posodobljene odvisnosti

#### 1.3.1-beta.1

* Popravki in izboljšave

### 1.3.0

* Odpravljene napake in posodobljene odvisnosti

Pomembne spremembe od različice 1.2

* Dodana podpora za [FakeIP](/configuration/dns/fakeip/) **1**
* Izboljšano multipleksiranje **2**
* Dodana podpora za [povratno preslikavo DNS](/configuration/dns#reverse_mapping)
* Dodano dejanje pravila DNS `rewrite_ttl`
* Dodana možnost `store_fakeip` za Clash API
* Dodana podpora za več vrstnikov pri odhodni povezavi [WireGuard](/configuration/outbound/wireguard#peers)
* Dodano zaznavanje povratne zanke
* Vmesnik Clash API je zdaj združljiv z vmesnikom Clash.Meta API
* Če je navedeni imenik `external_ui` za Clash prazen, se privzeto prenese Yacd-meta
* Za odhodno povezavo HTTP dodani možnosti za pot in glave
* Po spremembi omrežja se znova izvede URLTest
* Popravljeno delovanje sklada TUN `system` v sistemu iOS
* Popravljeno spremljanje omrežja v sistemih Android in iOS
* Posodobljena protokola VLESS in XUDP
* Funkcija splice zdaj deluje s sistemi za statistiko prometa, kot je Clash API
* Občutno zmanjšana poraba pomnilnika za nedejavne povezave
* Izboljšano predpomnjenje DNS
* Dodana [možnost](/configuration/dns#independent_cache) `independent_cache` za DNS
* Na novo napisan odjemalec Shadowsocks
* Dodana podpora za multipleksiranje pri odhodni povezavi VLESS
* Za delovanje sistemskega sklada TUN se samodejno dodajo pravila požarnega zidu Windows
* Popravljena podpora za TLS 1.2 v odjemalcu ShadowTLS
* Dodana [možnost](/configuration/experimental/cache-file/#cache_id) `cache_id` za datoteko predpomnilnika Clash
* Popravljeno delovanje transporta DNS `local` v sistemu Android

*1*:

Več informacij najdete v [pogostih vprašanjih](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Dodana sta nov protokol multipleksiranja `h2mux` in možnost multipleksiranja `padding`. Glejte [Multipleksiranje](/configuration/shared/multiplex/).

#### 1.3-rc2

* Popravljeno delovanje transporta DNS `local` v sistemu Android
* Odpravljene napake in posodobljene odvisnosti

#### 1.3-rc1

* Odpravljene napake in posodobljene odvisnosti

#### 1.3-beta14

* Popravki in izboljšave

#### 1.3-beta13

* Popravljeno razreševanje domen fakeip  **1**
* Usmerjanje na tretjem sloju je opuščeno
* Odpravljene napake in posodobljene odvisnosti

**1**:

Če je ciljni naslov povezave pridobljen prek fakeip, se pravila DNS s strežnikom vrste fakeip preskočijo.

#### 1.3-beta12

* Za delovanje sistemskega sklada TUN se samodejno dodajo pravila požarnega zidu Windows
* Popravljena podpora za TLS 1.2 v odjemalcu ShadowTLS
* Dodana [možnost](/configuration/experimental/cache-file/#cache_id) `cache_id` za datoteko predpomnilnika Clash
* Popravki in izboljšave

#### 1.3-beta11

* Odpravljene napake in posodobljene odvisnosti

#### 1.3-beta10

* Izboljšano neposredno kopiranje **1**
* Izboljšano predpomnjenje DNS
* Dodana [možnost](/configuration/dns#independent_cache) `independent_cache` za DNS
* Na novo napisan odjemalec Shadowsocks **2**
* Dodana podpora za multipleksiranje pri odhodni povezavi VLESS
* Za povezave TCP sklada gVisor v WireGuard je nastavljeno ohranjanje povezave TCP
* Popravki in izboljšave

**1**:

* Funkcija splice zdaj deluje s sistemi za statistiko prometa, kot je Clash API
* Občutno zmanjšana poraba pomnilnika za nedejavne povezave

**2**:

Izboljšana zmogljivost in zmanjšana poraba pomnilnika.

#### 1.3-beta9

* Izboljšano multipleksiranje **1**
* Popravki in izboljšave

*1*:

Dodana sta nov protokol multipleksiranja `h2mux` in možnost multipleksiranja `padding`. Glejte [Multipleksiranje](/configuration/shared/multiplex/).

#### 1.2.6

* Odpravljene napake in posodobljene odvisnosti

#### 1.3-beta8

* Popravljeno delovanje sklada TUN `system` v sistemu iOS
* Popravljeno spremljanje omrežja v sistemih Android in iOS
* Posodobljena protokola VLESS in XUDP **1**
* Popravki in izboljšave

*1*:

Ta posodobitev ni združljiva s prejšnjo različico XUDP v VLESS, če je omogočen način pretoka vision.

#### 1.3-beta7

* Dodani možnosti `path` in `headers` za odhodno povezavo HTTP
* Dodana podpora za več uporabnikov pri starejši dohodni povezavi Shadowsocks AEAD
* Popravki in izboljšave

#### 1.2.4

* Popravki in izboljšave

#### 1.3-beta6

* Popravljeno ponovno povezovanje WireGuard
* Po spremembi omrežja se znova izvede URLTest
* Odpravljene napake in posodobljene odvisnosti

#### 1.3-beta5

* Vmesnik Clash API je zdaj združljiv z vmesnikom Clash.Meta API
* Če je navedeni imenik `external_ui` za Clash prazen, se privzeto prenese Yacd-meta
* Za odhodno povezavo HTTP dodani možnosti za pot in glave
* Popravki in izboljšave

#### 1.3-beta4

* Odpravljene napake

#### 1.3-beta2

* Če je navedeni imenik `external_ui` za Clash prazen, se prenese clash-dashboard
* Odpravljene napake in posodobljene odvisnosti

#### 1.3-beta1

* Dodana podpora za [povratno preslikavo DNS](/configuration/dns#reverse_mapping)
* Dodana podpora za [usmerjanje na tretjem sloju](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Dodano dejanje pravila DNS `rewrite_ttl`
* Dodana podpora za [FakeIP](/configuration/dns/fakeip/) **2**
* Dodana možnost `store_fakeip` za Clash API
* Dodana podpora za več vrstnikov pri odhodni povezavi [WireGuard](/configuration/outbound/wireguard#peers)
* Dodano zaznavanje povratne zanke

*1*:

Trenutno omogoča [usmerjanje povezav neposredno v WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) ali blokiranje povezav na ravni IP.

*2*:

Več informacij najdete v [pogostih vprašanjih](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Predstavljamo našo [novo odjemalsko aplikacijo za Android](/clients/android/)
* Izboljšana preslikava ciljnih naslovov NAT pri prometu UDP, namenjenem domenam
* Posodobljen protokol Reality
* Popravljen izračun TTL za odgovor DNS
* Popravljena združljivost transporta V2Ray HTTP
* Odpravljene napake in posodobljene odvisnosti

#### 1.2.2

* Pravilo DNS zdaj sprejme odhodno povezavo `any` **1**
* Odpravljene napake in posodobljene odvisnosti

*1*:

S pravilom za odhodno povezavo `any` lahko zdaj preverite ujemanje poizvedb za naslove strežnikov, ne da bi morali v pravilo `domain` vnesti vse domene strežnikov.

#### 1.2.1

* Dodan manjkajoči privzeti gostitelj v zahtevi transporta V2Ray HTTP
* Ob zagonu ali zaprtju vmesnika TUN se v sistemu macOS počisti predpomnilnik DNS
* Popravljena združljivost prestrezanja prometa DNS v vmesniku TUN s storitvijo systemd-resolved

### 1.2.0

* Odpravljene napake in posodobljene odvisnosti

Pomembne spremembe od različice 1.1

* Predstavljamo našo [novo odjemalsko aplikacijo za iOS](/clients/apple/)
* Predstavljamo [drugo različico protokola UDP prek TCP](/configuration/shared/udp-over-tcp/)
* Dohodni povezavi TUN dodane [možnosti platforme](/configuration/inbound/tun#platform)
* Dodana [tretja različica protokola ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Dodana podpora za [strežnik VLESS](/configuration/inbound/vless/) in [vision](/configuration/outbound/vless#flow)
* Dodana podpora za [Reality TLS](/configuration/shared/tls/)
* Dodana [storitev NTP](/configuration/ntp/)
* Dodana podpora za [strežnik DNS prek DHCP](/configuration/dns/server/)
* Dodana podpora za [preverjanje ključa gostitelja](/configuration/outbound/ssh/) pri SSH
* Dodana postavka pravila DNS [query_type](/configuration/dns/rule/)
* Dodana podpora za nadomestni način delovanja pri transportu V2Ray
* Dodana podpora za strežnik TLS po meri pri transportih V2Ray, ki temeljijo na HTTP
* Dodana podpora za preverjanje delovanja pri transportih V2Ray, ki temeljijo na HTTP
* Dodana podpora za več konfiguracij

#### 1.2-rc1

* Odpravljene napake in posodobljene odvisnosti

#### 1.2-beta10

* Dodana podpora za več konfiguracij **1**
* Odpravljene napake in posodobljene odvisnosti

*1*:

Parameter `--config` ali `-c` lahko zdaj podate večkrat ali pa z novim parametrom `--config-directory` ali `-C` naložite vse konfiguracijske datoteke iz imenika.

Naložene konfiguracijske datoteke se razvrstijo po imenu. Če želite določiti vrstni red združevanja, imenom datotek dodajte številsko predpono.

#### 1.1.7

* Izboljšana stabilnost strežnika VMess
* Odpravljena napaka, zaradi katere je `auto_detect_interface` v sistemu Windows napačno prepoznal privzeti vmesnik
* Odpravljene napake in posodobljene odvisnosti

#### 1.2-beta9

* Predstavljamo [drugo različico protokola UDP prek TCP](/configuration/shared/udp-over-tcp/)
* Dodana podpora za preverjanje delovanja pri transportih V2Ray, ki temeljijo na HTTP
* Odstranjena omejitev dolžine short_id v konfiguraciji Reality TLS
* Odpravljene napake in posodobljene odvisnosti

#### 1.2-beta8

* Posodobljeni knjižnici Reality in uTLS
* Odpravljena napaka, zaradi katere je `auto_detect_interface` v sistemu Windows napačno prepoznal privzeti vmesnik

#### 1.2-beta7

* Odpravljena težava z združljivostjo podprotokola vision za VLESS z odjemalcem Xray-core
* Izboljšana stabilnost strežnika VMess

#### 1.2-beta6

* Predstavljamo našo [novo odjemalsko aplikacijo za iOS](/clients/apple/)
* Dohodni povezavi TUN dodane [možnosti platforme](/configuration/inbound/tun#platform)
* Dodana podpora za strežnik TLS po meri pri transportih V2Ray, ki temeljijo na HTTP
* Dodani ukazi generate
* XUDP je v VLESS privzeto omogočen
* Posodobljen strežnik Reality
* Posodobljen protokol vision
* Popravljena [nastavitev pretoka za uporabnika na strežniku VLESS](/configuration/inbound/vless#usersflow)
* Popravki napak
* Posodobljene odvisnosti

#### 1.2-beta5

* Dodana podpora za [strežnik VLESS](/configuration/inbound/vless/) in [vision](/configuration/outbound/vless#flow)
* Dodana podpora za [Reality TLS](/configuration/shared/tls/)
* Popravljeno preverjanje ujemanja z zasebnimi naslovi

#### 1.1.6

* Izboljšana zahteva VMess
* Popravljeno preusmerjanje IPv6 v sistemu Linux
* Popravljeno preverjanje ujemanja s kategorijo private v GeoIP
* Popravljeno razčlenjevanje sporočil UDP v Hysteria
* Popravljen odgovor na zahtevo SOCKS CONNECT
* Zaščita glave VMess se onemogoči, če je omogočen transport
* Posodobljeni številka različice in začetna sol za QUIC v2

#### 1.2-beta4

* Dodana [storitev NTP](/configuration/ntp/)
* Dodana podpora za več imen strežnikov in več uporabnikov pri ShadowTLS
* Dodana podpora za strogi način v ShadowTLS v3
* Dodana podpora za uTLS v ShadowTLS v3

#### 1.2-beta3

* Posodobljeni številka različice in začetna sol za QUIC v2
* Popravljena izvedba ShadowTLS v3

#### 1.2-beta2

* Dodana [tretja različica protokola ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Dodana podpora za nadomestni način delovanja pri transportu V2Ray
* Popravljeno razčlenjevanje sporočil UDP v Hysteria
* Popravljen odgovor na zahtevo SOCKS CONNECT
* Zaščita glave VMess se onemogoči, če je omogočen transport

#### 1.2-beta1

* Dodana podpora za [strežnik DNS prek DHCP](/configuration/dns/server/)
* Dodana podpora za [preverjanje ključa gostitelja](/configuration/outbound/ssh/) pri SSH
* Dodana postavka pravila DNS [query_type](/configuration/dns/rule/)
* Dodan vmesnik API za [statistiko uporabnikov](/configuration/experimental/v2ray-api/#statsusers) v V2Ray
* Dodan nov vmesnik API za poizvedbe DNS v Clash
* Izboljšana zahteva VMess
* Popravljeno preusmerjanje IPv6 v sistemu Linux
* Popravljeno preverjanje ujemanja s kategorijo private v GeoIP

#### 1.1.5

* Dodana podpora za Go 1.20
* Popravljena privzeta vrednost DF za dohodne povezave
* Popravljeno usmerjanje po auth_user za dohodno povezavo Naive
* Popravljena glava gRPC lite
* Pravila usmerjanja pri domenah ne razlikujejo med velikimi in malimi črkami

#### 1.1.4

* Popravljen dnevnik DNS
* Odpravljeno zapisovanje v že zaprto povezavo HTTP/2
* Popravljeno ustvarjanje transporta UDP za DNS iz samega naslova IPv6

#### 1.1.2

* Popravljeno preverjanje pristnosti za proxy HTTP
* Popravljeno pridobivanje uporabnika iz paketne povezave prek toka
* Popravljen TTL odgovora DNS
* Popravljena preglasitev paketne povezave
* Seznam izjem sistemskega proxyja se ne prepiše več
* Izboljšan dnevnik DNS

#### 1.1.1

* Popravljena konfiguracija ACME
* Popravljena paketna povezava VMess
* Prikrito sporočilo o napaki pri nastavitvi DF v quic-go

#### 1.1

* Popravljeno zapiranje predpomnilnika Clash

Pomembne spremembe od različice 1.0

* Dodana podpora za uporabo s storitvijo VpnService v sistemu Android
* Dodana podpora za TUN pri odhodni povezavi WireGuard
* Dodan sistemski sklad TUN
* Dodan filter komentarjev v konfiguraciji
* Dodana možnost za sprejem povezav z neobvezno glavo protokola PROXY
* Dodana podpora za način Clash in trajno shranjevanje
* Možnostim TLS za odhodne povezave dodana podpora za TLS ECH in uTLS
* Dodani vgrajeni izvedbi simple-obfs in v2ray-plugin
* Dodana odhodna povezava ShadowsocksR
* Dodana sta odhodna povezava VLESS in XUDP
* Pri Hysteria se ne čaka več na odgovor na rokovanje TCP
* Dodana podpora za multipleksiranje V2Ray pri vseh dohodnih povezavah
* Dodana podpora za XUDP pri VMess
* Izboljšano zapisovanje v povezave WebSocket
* Izboljšano povratno zapisovanje v TProxy
* Odpravljeno uhajanje poizvedb DNS zaradi običajnega načina razreševanja DNS v sistemu Windows z več omrežnimi vmesniki
* Dodana možnost poslušanja sniff_timeout
* Dodana podpora za poti po meri pri TUN
* Dodana možnost nastavitve rezerviranih bajtov po meri za WireGuard
* Nastavitev bind_address je razdeljena na nastavitvi za IPv4 in IPv6
* Dodana podpora za ShadowTLS v1 in v2

#### 1.1-rc1

* Popravljena konfiguracija TLS za strežnik HTTP/2
* Odpravljeno sesutje ob vnosu napačne metode pri večuporabniški dohodni povezavi Shadowsocks
* Popravljeno poslušanje na vratih UDP
* Popravljeno preverjanje neveljavnih paketov v sistemu macOS

#### 1.1-beta18

* Izboljšana zaščita strežnika ShadowTLS pred aktivnim sondiranjem **1**

**1**:

Možnost `fallback_after` je odstranjena.

#### 1.1-beta17

* Popravljen strežnik ShadowTLS **1**

*1*:

Dodana je možnost [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Dodana podpora za nove časovne omejitve v x/h2
* Popravljeno kopiranje prek cevi
* Popravljeno dešifriranje paketov XPlus
* Popravljeno preverjanje ujemanja imen procesov v sistemu macOS Ventura
* Popravljeno ohranjanje povezave v smux
* Popravljen medpomnilnik zahtev VMess
* Popravljen transport h2c
* Popravljen GeoIP za Tor
* Popravljeno povezovanje prek UDP v odjemalcu za multipleksiranje
* Popravljena privzeta strategija transporta DNS

#### 1.1-beta16

* Izboljšan strežnik ShadowTLS
* Popravljena privzeta strategija transporta DNS
* Posodobitev uTLS na različico v1.2.0

#### 1.1-beta15

* Dodana podpora za nove časovne omejitve v x/h2
* Popravljeno povezovanje prek UDP v odjemalcu za multipleksiranje
* Popravljen medpomnilnik DNS
* Popravljeno ponovno pošiljanje poizvedb DNS prek QUIC
* Popravljeno ustvarjanje konfiguracije TLS
* Popravljen ALPN pri WebSocket
* Popravljen GeoIP za Tor

#### 1.1-beta14

* Dodana podpora za več uporabnikov pri dohodni povezavi Hysteria **1**
* Dodana podpora za odjemalca TLS po meri pri standardnem gRPC
* Popravljeno ohranjanje povezave v smux
* Popravljen medpomnilnik zahtev VMess
* Popravljeno delovanje privzetega lokalnega strežnika DNS
* Popravljen transport h2c

*1*:

Polji `auth` in `auth_str` je nadomestilo polje `users`.

#### 1.1-beta13

* Dodana možnost nastavitve števila delovnih niti za odhodno povezavo WireGuard
* Nastavitev bind_address je razdeljena na nastavitvi za IPv4 in IPv6
* Upravljanje WFP je prestavljeno v strogo usmerjanje
* Odpravljena napaka panic pri zapiranju odhodne povezave WireGuard
* Popravljeno preverjanje ujemanja imen procesov v sistemu macOS Ventura
* Popravljena selitev povezave QUIC (prispevek @HyNetwork)
* Popravljena obravnava SNI odjemalca QUIC (prispevek @HyNetwork)

#### 1.1-beta12

* Popravljena konfiguracija uTLS
* Posodobitev quic-go na različico v0.30.0
* Posodobitev cloudflare-tls na različico go1.18.7

#### 1.1-beta11

* Dodana možnost nastavitve rezerviranih bajtov po meri za WireGuard
* Popravljen ShadowTLS v2
* Popravljen transport DNS prek HTTP/3
* Popravljeno kopiranje prek cevi
* Popravljeno dešifriranje paketov XPlus
* Popravljen V2Ray API
* Prikrito sporočilo o napaki ob odsotnosti omrežja
* Izboljšan lokalni transport DNS

#### 1.1-beta10

* Dodana možnost poslušanja [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Dodana podpora za [poti po meri](/configuration/inbound/tun#inet4_route_address) pri TUN **1**
* Popravljeno spremljanje vmesnikov
* Popravljen rezervirani prostor za glavo WebSocket
* Popravljeno rokovanje uTLS
* Popravljena odhodna povezava SSH
* Popravljeno zaznavanje razdrobljenega sporočila ClientHello pri QUIC
* Popravljena nastavitev DF za Hysteria
* Odpravljeno prelivanje v Naive
* Pred vzpostavitvijo povezave UDP se preveri cilj
* Posodobitev uTLS na različico v1.1.5
* Posodobitev tfo-go na različico v2.0.2
* Posodobitev fsnotify na različico v1.6.0
* Posodobitev grpc na različico v1.50.1

*1*:

V sistemu Windows je možnost `strict_route` odstranjena.

#### 1.0.6

* Popravljena odhodna povezava SSH
* Popravljeno zaznavanje razdrobljenega sporočila ClientHello pri QUIC
* Odpravljeno prelivanje v Naive
* Pred vzpostavitvijo povezave UDP se preveri cilj

#### 1.1-beta9

* Popravljeno usmerjanje v sistemu Windows **1**
* Dodan [vmesnik API za statistiko V2Ray](/configuration/experimental/v2ray-api/)
* Dodana podpora za ShadowTLS v2 **2**
* Popravki in izboljšave

**1**:

* Odpravljeno uhajanje poizvedb DNS zaradi [običajnega načina razreševanja DNS pri več omrežnih vmesnikih](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) v sistemu Windows
* Ob zagonu in zaprtju se počisti predpomnilnik DNS sistema Windows

**2**:

Glejte [Dohodna povezava ShadowTLS](/configuration/inbound/shadowtls#version) in [Odhodna povezava ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Odpravljeno uhajanje virov ob zapiranju
* Izboljšano zapisovanje v povezave WebSocket
* Izboljšano povratno zapisovanje v TProxy
* Izboljšana obdelava naslovov 4in6
* Popravljeni vtičniki Shadowsocks
* Obnovljen manjkajoči izvorni naslov transportne povezave
* Popravljena odhodna povezava SOCKS5 s polnim domenskim imenom
* Popravljeno branje izvornega naslova iz grpc-go

#### 1.0.5

* Obnovljen manjkajoči izvorni naslov transportne povezave
* Popravljena odhodna povezava SOCKS5 s polnim domenskim imenom
* Popravljeno branje izvornega naslova iz grpc-go

#### 1.1-beta7

* Dodana podpora za multipleksiranje V2Ray in XUDP pri dohodni povezavi VMess
* Dodana podpora za XUDP pri odhodni povezavi VMess
* DF je pri neposredni odhodni povezavi privzeto onemogočen
* Odpravljene napake v različici 1.1-beta6

#### 1.1-beta6

* Dodana [odhodna povezava URLTest](/configuration/outbound/urltest/)
* Odpravljene napake v različici 1.1-beta5

#### 1.1-beta5

* Ukaz za prikaz različice zdaj izpiše oznake
* Pozdravna stran Clash je preusmerjena na zunanji uporabniški vmesnik
* Izvedba ShadowsocksR je prestavljena v Clash
* gVisor je zdaj neobvezen **1**
* Prehod na knjižnico miekg/dns
* Prenovljen nadzor vezave
* Popravljena gradnja z go1.18
* Popravljeno delovanje store-selected v Clash
* Popravljeno zapiranje povezave gRPC
* Popravljena logika preverjanja ujemanja pravil za vrata
* Popravljena vrsta proxyja v vmesniku Clash API

*1*:

Oznako gradnje `no_gvisor` je nadomestila `with_gvisor`.

Privzeti sklad TUN je zdaj system.

#### 1.0.4

* Popravljeno zapiranje povezave gRPC
* Popravljena logika preverjanja ujemanja pravil za vrata
* Popravljena vrsta proxyja v vmesniku Clash API

#### 1.1-beta4

* Dodana vgrajena [vtičnika Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs in v2ray-plugin
* Dodana [odhodna povezava ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Dodana sta [odhodna povezava VLESS in XUDP](/configuration/outbound/vless/)
* Pri Hysteria se ne čaka več na odgovor na rokovanje TCP
* Popravljen odjemalec SOCKS4
* Popravljena dohodna povezava Hysteria
* Popravljeno sočasno zapisovanje

#### 1.0.3

* Popravljen odjemalec SOCKS4
* Popravljena dohodna povezava Hysteria
* Popravljeno sočasno zapisovanje

#### 1.1-beta3

* Popravljena uporaba odjemalca TLS po meri v odjemalcu HTTP/2
* Odpravljene napake v različici 1.1-beta2

#### 1.1-beta2

* Dodana podpora za način Clash in trajno shranjevanje **1**
* Možnostim TLS za odhodne povezave dodana podpora za TLS ECH in uTLS **2**
* Popravljena zahteva SOCKS4
* Popravljena obdelava praznega rezultata DNS

*1*:

Zdaj sta podprta preklapljanje med načini prek vmesnika Clash API in možnost `store-selected`. Glejte [Poskusne funkcije](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) je razširitev TLS, ki odjemalcu omogoča šifriranje prvega dela sporočila ClientHello. Glejte [TLS#ECH](/configuration/shared/tls/#polja-ech-ech-fields).

uTLS je izpeljanka knjižnice »crypto/tls«, ki zagotavlja zaščito pred prepoznavanjem po prstnem odtisu sporočila ClientHello. Glejte [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Popravljena zahteva SOCKS4
* Popravljena obdelava praznega rezultata DNS

#### 1.1-beta1

* Dodana podpora za uporabo s storitvijo VpnService v sistemu Android **1**
* Dodana podpora za TUN pri odhodni povezavi WireGuard **2**
* Dodan sistemski sklad TUN **3**
* Dodan filter komentarjev v konfiguraciji **4**
* Dodana možnost za sprejem povezav z neobvezno glavo protokola PROXY
* Dodana podpora za enostransko zapiranje povezave v smux
* Za UDP je privzeto nastavljena zastavica DF **5**
* Privzeti MTU vmesnika TUN je nastavljen na 9000
* Posodobitev gVisor na različico 20220905.0

*1*:

V prejšnjih različicah VPN v sistemu Android ob omogočenem vmesniku TUN ni deloval.

Zdaj sta podprta TUN prek VPN in VPN prek TUN. Glejte [Dohodna povezava TUN](/configuration/inbound/tun#auto_route).

*2*:

V prejšnjih izdajah je odhodna povezava WireGuard uporabljala manj zmogljiv navidezni vmesnik gVisor.

Samodejna podpora za sistemski vmesnik omogoča enako zmogljivost kot pri wireguard-go.

*3*:

Deluje neodvisno od sklada gVisor in je v nekaterih primerih zmogljivejši.

Združljivost je slabša in v nekaterih okoljih morda ni na voljo.

*4*:

Zdaj so podprte konfiguracijske datoteke JSON s komentarji.

*5*:

Razdrobljevanje paketov UDP je zdaj privzeto blokirano.

Segmentacija je privzeto onemogočena tudi v shadowsocks-libev, shadowsocks-rust in quic-go.

Glejte [Polja za povezovanje](/configuration/shared/dial#udp_fragment) in [Polja za poslušanje](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Popravljeno preverjanje ujemanja naslovov 4in6 v ip_cidr
* Popravljena napaka v obliki zapisa ravni beleženja v vmesniku Clash API
* Odpravljena težava z neznano vrsto proxyja v vmesniku Clash API

#### 1.0

* Popravljeno ponovno povezovanje WireGuard
* Popravljena dohodna povezava Naive
* Popravljeno sporočilo o napaki v obliki zapisa JSON
* Popravljena obdelava signala za končanje povezave VMess
* Odpravljena napaka v toku Hysteria
* Popravljeno zapiranje poslušalca ob napaki proxyproto

#### 1.0-rc1

* Popravljeno zapisovanje časovnih žigov v dnevnik
* Popravljeno zapisovanje ničel
* Popravljeno vzporedno povezovanje pri neposredni odhodni povezavi
* Popravljeno zapisovanje paketov UDP v Trojan
* Popravljeno usmerjanje DNS
* Dodana podpora za atribute Geosite
* Posodobljena dokumentacija za [polja za povezovanje](/configuration/shared/dial/)

#### 1.0-beta3

* Dodana podpora za [veriženje dohodnih povezav](/configuration/shared/listen#detour)
* Dodana postavka pravila process_path
* Dodana podpora za preusmerjanje v sistemu macOS
* Za ShadowTLS dodani [dohodna povezava](/configuration/inbound/shadowtls/), [odhodna povezava](/configuration/outbound/shadowtls/) in [primeri](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Popravljeno iskanje paketov za uporabnike sistema Android, ki niso lastniki naprave
* Popravljen pogoj za vrsto socksaddr
* Popravljeno stanje seje smux
* Prenovljena dokumentacija za dohodne in odhodne povezave
* Manjši popravki

#### 1.0-beta2

* Dodana možnost strict_route za [dohodno povezavo TUN](/configuration/inbound/tun#strict_route)
* Dodana podpora za packetaddr pri [odhodni povezavi VMess](/configuration/outbound/vmess/#packet_encoding)
* Dodana zmogljivejša alternativna izvedba gRPC
* Dodana [slika Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Popravljena preglasitev cilja pri zaznavanju protokola

#### 1.0-beta1

* Prva izdaja

##### 2022/08/26

* Popravljeno usmerjanje IPv6 v sistemu Linux
* Popravljeno branje sporočil DNS

##### 2022/08/25

* Ko je omogočen TLS, VMess namesto auto uporablja zero
* Dodana podpora za nadomestno povezavo Trojan glede na ALPN
* Izboljšano pravilo ip_cidr
* Popravljeno oblikovanje bind_address
* Popravljeno delovanje proxyja HTTP pri stisnjenih odgovorih
* Popravljeno usmerjanje povezav

##### 2022/08/24

* Popravljeno polnjenje v Naive
* Popravljena iskalna pot v sistemih Unix
* Popravljeno zapiranje povezav, ki ne omogočajo dvosmerne komunikacije
* Dodana podpora za ACME EAB
* Popravljeno prezgodnje zapiranje v sistemu Windows in prestrezanje vseh napak
* Prvi prevod dokumentacije v poenostavljeno kitajščino (zh-CN)

##### 2022/08/23

* Dodana podpora za [transport V2Ray](/configuration/shared/v2ray-transport/) pri VMess in Trojan
* Dohodna povezava Naive sprejema nešifrirane zahteve HTTP (zdaj jo lahko uporabljate z nginx)
* Dodana podpora za protokol PROXY
* Po zagonu se sprosti pomnilnik
* Dodano razčlenjevanje glave X-Forward-For v zahtevah HTTP
* Dodana obravnava signala SIGHUP

##### 2022/08/22

* Dodana nastavitev strategije za vsak [strežnik DNS](/configuration/dns/server/)
* Možnostim odhodne povezave dodan naslov za vezavo

##### 2022/08/21

* Dodana [odhodna povezava Tor](/configuration/outbound/tor/)
* Dodana [odhodna povezava SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Poskus pridobitve naslova IP iz polja FQDN v socksaddr
* Popravljeno branje paketov v sistemu Android 12
* Popravljeno usmerjanje v nekaterih napravah Android
* Izboljšano iskanje procesov v sistemu Linux
* Popravljeno zapisovanje zahteve SOCKS5 za preverjanje pristnosti z uporabniškim imenom in geslom
* Povezave z zasebnim ciljnim naslovom se ne vežejo na vmesnik
* Dodana [nadomestna povezava za Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Dodani [dohodna](/configuration/inbound/hysteria/) in [odhodna povezava](/configuration/outbound/hysteria/) Hysteria
* Dodan [izdajatelj potrdil TLS ACME](/configuration/shared/tls/)
* Omogočeno branje konfiguracije s standardnega vhoda (-c stdin)
* Posodobitev gVisor na različico 20220815.0

##### 2022/08/18

* Popravljeno iskanje procesov pri uporabi sklada lwIP
* Odpravljeno sesutje strežnika Shadowsocks
* Odpravljeno sesutje vmesnika TUN v sistemu Darwin
* Popravljeno zapisovanje dnevnika v datoteko

##### 2022/08/17

* Izboljšani asinhroni transporti DNS

##### 2022/08/16

* Dodana postavka ip_version za pravila usmerjanja in DNS
* Dodana odhodna povezava [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Pri usmerjanju [TUN](/configuration/inbound/tun/) je dodana podpora za pravila na podlagi UID, uporabnika sistema Android in paketa.

##### 2022/08/13

* Popravljeno sočasno zapisovanje v DNS

##### 2022/08/12

* Izboljšave zmogljivosti
* Dodana možnost UoT za odhodno povezavo [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Dodana sta možnost UoT za odhodno povezavo [Shadowsocks](/configuration/outbound/shadowsocks/) in podpora za UoT pri vseh dohodnih povezavah

##### 2022/08/10

* Dodana dohodna povezava [Naive](/configuration/inbound/naive/) z vsemi funkcijami
* Popravljena možnost privzetega strežnika DNS [#9] (prispevek iKirby)

##### 2022/08/09

Za starejše različice ni dnevnika sprememb.

[#9]: https://github.com/SagerNet/sing-box/pull/9
