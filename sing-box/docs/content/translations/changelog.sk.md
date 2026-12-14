---
title: Zoznam zmien
---

#### 1.15.0-beta.1

* Pridaná podpora klienta a servera IKEv2 **1**
* Zlepšená interoperabilita klienta MASQUE **2**
* Opravy a vylepšenia

**1**:

Nové koncové body [Klient IKEv2](/configuration/endpoint/ikev2-client/) a [Server IKEv2](/configuration/endpoint/ikev2-server/) podporujú VPN cez IKEv2/IPsec. Nový [server DNS pre IKEv2](/configuration/dns/server/ikev2/) používa nastavenia DNS poskytnuté serverom VPN.

**2**:

[Klient MASQUE](/configuration/endpoint/masque-client/) teraz podporuje statické adresy tunela a nové voľby protokolu na zaistenie kompatibility s väčším počtom serverov.

#### 1.15.0-alpha.18

* Pridaná podpora opätovného overenia koncového bodu Tailscale **1**
* Opravy a vylepšenia

**1**:

V grafických klientoch, na ovládacom paneli alebo príkazom `sing-box api tailscale reauthenticate` môžete znova overiť koncový bod [Tailscale](/configuration/endpoint/tailscale/) bez toho, aby ste sa museli odhlásiť.

#### 1.14.9

* Zostavenia pre App Store v systémoch iOS a tvOS odmietajú `tun.loopback_address`
* Opravy a vylepšenia

#### 1.15.0-alpha.17

* Aktualizácia tailscale na verziu v1.106.3
* Opravy a vylepšenia

#### 1.14.8

* Opravy a vylepšenia

#### 1.15.0-alpha.16

* Opravy a vylepšenia

#### 1.14.7

* Opravy a vylepšenia

#### 1.15.0-alpha.15

* Opravy a vylepšenia

#### 1.14.6

* Opravy a vylepšenia

#### 1.15.0-alpha.14

* Ukončená podpora go1.25 **1**
* Odstránený konflikt balíka počítačového klienta pre Linux s balíkom CLI **2**
* Aktualizácia quic-go na verziu v0.66.0
* Aktualizácia tailscale na verziu v1.106.1
* Opravy a vylepšenia

**1**:

Pre náročnú údržbu sa na zostavenie sing-box 1.15.0 vyžaduje aspoň Go 1.26.11.

**2**:

Balík [počítačového klienta](/clients/desktop/) pre Linux (`SFL`) sa premenoval z `sing-box` na `sfl` a už neinštaluje `/usr/bin/sing-box`. Doterajší používatelia SFL musia pred prvou inštaláciou nového balíka odstrániť starý balík `sing-box` (údaje démona v `/var/lib/sing-box-daemon` sa zachovajú).

#### 1.14.5

* Aktualizácia NaiveProxy na verziu 154.0.8037.49-2
* Odstránený konflikt balíka počítačového klienta pre Linux s balíkom CLI **1**
* Opravy a vylepšenia

**1**:

Balík [počítačového klienta](/clients/desktop/) pre Linux (`SFL`) sa premenoval z `sing-box` na `sfl` a už neinštaluje `/usr/bin/sing-box`. Doterajší používatelia SFL musia pred prvou inštaláciou nového balíka odstrániť starý balík `sing-box` (údaje démona v `/var/lib/sing-box-daemon` sa zachovajú).

#### 1.15.0-alpha.13

* Opravy a vylepšenia

#### 1.14.4

* Opravy a vylepšenia

#### 1.15.0-alpha.12

* Opravy a vylepšenia

#### 1.15.0-alpha.11

* Opravy a vylepšenia

#### 1.14.3

* Opravy a vylepšenia

#### 1.15.0-alpha.10

* Opravy a vylepšenia

#### 1.15.0-alpha.9

* Aktualizácia NaiveProxy na verziu 154.0.8037.49-2
* Opravy a vylepšenia

#### 1.15.0-alpha.8

* Pridané položky pravidiel `dns_server_address` a `dns_search_domain` **1**
* Opravy a vylepšenia

**1**:

Pravidlá môžu vyhodnocovať adresy serverov a vyhľadávacie domény, ktoré servery DNS získavajú zo systému, cez DHCP alebo z VPN.

Pozrite si [Pravidlo smerovania](/configuration/route/rule/#dns_server_address) a [Pravidlo DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Opravy a vylepšenia

#### 1.15.0-alpha.7

* Pridaná podpora klienta a servera MASQUE **1**
* Pridaná podpora HTTP/2, HTTP/3 a UDP pre HTTP proxy **2**
* Pridaná možnosť pripnúť celý certifikát v TLS **3**
* Opravy a vylepšenia

**1**:

Nové koncové body [Klient MASQUE](/configuration/endpoint/masque-client/) a [Server MASQUE](/configuration/endpoint/masque-server/) sprostredkúvajú prenos IP cez HTTP (CONNECT-IP). Podporujú HTTP/1.1, HTTP/2 a HTTP/3, prideľovanie adries a oznamovanie trás. Môžu používať interný sieťový zásobník alebo systémové rozhranie TUN.

**2**:

Implementáciu HTTP proxy sme prepísali. Prichádzajúce aj odchádzajúce spojenia HTTP tak podporujú HTTP/2, HTTP/3 a sprostredkovanie prenosu UDP cez CONNECT-UDP.

Odchádzajúce spojenia HTTP predvolene používajú HTTP/2 s automatickým prechodom na HTTP/1.1 v prípade potreby. Konfigurácie s voľbou `path` alebo hlavičkou `Host` naďalej používajú HTTP/1.1. HTTP/3 môžete zapnúť voľbou `version`.

Pojmom „MASQUE VPN“ sa zvyčajne označuje CONNECT-IP. Kombinácia CONNECT a CONNECT-UDP je rozšírením funkcií HTTP proxy. IETF používa pre CONNECT-UDP a CONNECT-IP spoločný názov [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Tradičná metóda CONNECT na sprostredkovanie prenosu TCP sama osebe nepatrí medzi protokoly MASQUE.

Pozrite si [Prichádzajúce spojenie HTTP](/configuration/inbound/http/) a [Odchádzajúce spojenie HTTP](/configuration/outbound/http/).

**3**:

Nové voľby TLS `certificate_sha256` a `client_certificate_sha256` umožňujú pripnúť odtlačok SHA-256 celého certifikátu a dopĺňajú tak existujúce voľby na pripnutie verejného kľúča.

Pozrite si [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Opravy a vylepšenia

#### 1.15.0-alpha.5

* Pridaná podpora Tailcat **1**
* Opravy a vylepšenia

**1**:

[Tailcat](https://github.com/tailscale/tailcat) je dátová rovina Tailscale bez riadiacej roviny. Tvorí ju sieť priamych tunelov WireGuard nadviazaných cez DERP s podporou prechodu cez NAT.

Pozrite si [Prichádzajúce spojenie Tailcat](/configuration/inbound/tailcat/) a [Odchádzajúce spojenie Tailcat](/configuration/outbound/tailcat/).

Služba DERP môže overovať klientov Tailcat pomocou nových volieb `verify_client_inbound` a `verify_client_key`. Pozrite si [Službu DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Opravy a vylepšenia

#### 1.14.1

* Opravy a vylepšenia

#### 1.15.0-alpha.3

* Výrazne vyšší výkon TUN vďaka novému zásobníku TCP/IP **1**
* Opravy a vylepšenia

**1**:

Od verzie 1.15.0 používa sing-tun vlastný zásobník TCP/IP, ktorý oproti všetkým predchádzajúcim implementáciám výrazne zlepšuje špičkový výkon, energetickú efektivitu aj využitie pamäte. Ak ho chcete použiť, odstráňte voľbu `stack`.

Voľba `stack` je zastaraná a v sing-box 1.17.0 bude odstránená. Pozrite si [Migráciu](/migration/#migrácia-zásobníka-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Plne funkčná implementácia `auto_redirect` pre Android **1**
* Pridaná voľba `on_demand` pre koncové body **2**
* Pri zápise do súboru vyrovnávacej pamäte sa teraz používa medzipamäť **3**
* Opravy a vylepšenia

**1**:

V Androide je teraz `auto_redirect` plne podporované cez službu grafického klienta s oprávneniami root alebo cez shell s týmito oprávneniami.

Pozrite si [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Koncový bod možno v prípade potreby odpojiť.

Pozrite si [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Klienta OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) a [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Pozrite si [Súbor vyrovnávacej pamäte](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Dôležité zmeny od verzie 1.13

* Klienti pre iOS a tvOS sú opäť dostupní v obchode [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Pridaná podpora klienta a servera OpenVPN **2**
* Pridaná podpora klienta OpenConnect **3**
* Pridaná podpora protokolu Snell **4**
* Pridané odchádzajúce spojenie bridge a podpora preposielania na vrstve L3 **5**
* Pridaná podpora sieťových menných priestorov **6**
* Predstavujeme službu sing-box API, ovládací panel a diaľkové ovládanie **7**
* Pridaný príkaz `api` **8**
* Pridané služby USB/IP **9**
* Pridaná služba Hysteria Realm a podpora prechodu cez NAT pre Hysteria2 **10**
* Pre Hysteria2 pribudlo napodobňovanie odtlačku QUIC prehliadača Chrome, profil BBR, náhodné intervaly zmeny portu a maskovanie gecko **11**
* Pridaná akcia pravidla DNS `evaluate`, polia na porovnávanie odpovedí a paralelné vyhodnocovanie odpovedí DNS **12**
* `ip_version` a `query_type` sa teraz uplatňujú aj pri interných dopytoch DNS **13**
* Spresnené doteraz nedefinované správanie pri vyhodnocovaní sád pravidiel **14**
* Pridaná optimistická vyrovnávacia pamäť DNS **15**
* Pridané voľby časového limitu dopytov DNS **16**
* Pridaný server DNS typu mDNS a položka pravidla DNS `preferred_by` **17**
* Pridané položky pravidiel `source_mac_address` a `source_hostname` **18**
* Režim DNS pre TUN možno prispôsobiť a zachytávanie dopytov DNS na rozhraní je predvolene zapnuté **19**
* Pridané nové voľby NAT pre UDP **20**
* Pridaná podpora `sniff` pri predbežnom vyhodnocovaní pravidiel **21**
* Zjednotený klient HTTP **22**
* Zjednotené parametre HTTP/2 a QUIC **23**
* Podpora ACME presunutá do systému poskytovateľov certifikátov **24**
* Pridaní poskytovatelia certifikátov Cloudflare Origin CA a Tailscale **25**
* Pridaná podpora podvrhnutia TLS **26**
* Pridané implementácie TLS pre Windows a platformy Apple a implementácia HTTP pre platformy Apple **27**
* Pridaný server SSH pre Tailscale a podpora Taildrop **28**
* Pridaná podpora JSON Schema **29**
* Pridaná podpora viacerých značiek a voľby `initial_path` pre sady pravidiel **30**
* Pridaná položka `package_name_regex` pre pravidlá smerovania, pravidlá DNS a pravidlá bez hlavičky
* Pridané položky pravidiel DNS `query_client_subnet` a `query_dnssec` a voľba `remove_client_subnet` pre akcie pravidiel DNS
* Pridané voľby šifry, MAC a algoritmu výmeny kľúčov pre odchádzajúce spojenia SSH
* Pridané prichádzajúce spojenie cloudflared
* Pridané voľby `include_mac_address` a `exclude_mac_address` pre TUN
* Pridaná voľba `handshake_timeout` pre TLS
* Pridané voľby `listen_port` a `accept_search_domain` pre Tailscale
* Pri formátovaní sa zachovávajú komentáre
* Podľa dohody boli odstránené [zastarané funkcie](/deprecated/)
* Predstavujeme [sing-box for Desktop](/clients/desktop/) pre Windows a Linux **31**
* Pridané vydanie pre iOS s jailbreakom **32**
* V klientoch pre platformy Apple, Android a počítače pribudlo dopĺňanie v editore JSON, správa o spotrebe energie, šifrovanie exportovaných správ a vylepšenia aktualizačného nástroja
* Pridané distribučné kanály beta, testing a oldstable pre balíky Linuxu a obrazy Docker **33**
* Ukončená podpora go1.24 **34**
* Aktualizácia quic-go na verziu v0.61.0
* Aktualizácia gVisor na verziu 20260727.0
* Aktualizácia Tailscale na verziu v1.102.1
* Aktualizácia uTLS na verziu v1.8.7
* Aktualizácia NaiveProxy na verziu v150.0.7871.63-2

**1**:

Klientov pre platformy Apple sme presunuli na nový vývojársky účet Apple. Klienti pre iOS a tvOS sú opäť dostupní v App Store pod názvom sing-box MT. Používatelia predchádzajúcej verzie z App Store (sing-box VT) si musia nainštalovať novú aplikáciu.

Pre obmedzenia oprávnení už SFM nie je dostupný v App Store pre macOS. Použite [samostatnú verziu](/clients/apple/#stiahnutie-samostatná-verzia-pre-macos-download-macos-standalone-version). Profily ani nastavenia sa z predchádzajúcej aplikácie nepreberajú. Pozrite si [Migráciu](/migration/#migrácia-údajov-samostatného-klienta-pre-macos-migrate-the-macos-standalone-client-data).

**2**:

Nové koncové body [Klient OpenVPN](/configuration/endpoint/openvpn-client/) a [Server OpenVPN](/configuration/endpoint/openvpn-server/) sú kompatibilné so štandardnými klientmi a servermi OpenVPN. Podporujú režim so statickým kľúčom, staršie šifry a hašovacie funkcie, kontroly certifikátov kompatibilné s OpenVPN a voľby pre adresovanie tunela, výpočet MSS, okná ochrany pred opakovaním paketov, časovače a opätovné vyjednávanie TLS. Nový [server DNS pre OpenVPN](/configuration/dns/server/openvpn/) používa voľby DNS odoslané servermi OpenVPN. Interaktívne overenie klienta je dostupné v grafických klientoch sing-box a na [ovládacom paneli](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Nový koncový bod [Klient OpenConnect](/configuration/endpoint/openconnect/) podporuje servery VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure a Juniper Network Connect. Podporuje aj jednotné prihlásenie (SSO) pre AnyConnect, existujúce overené relácie, overovanie pomocou tokenu OIDC Bearer, kompresiu AnyConnect a kontrolu hostiteľa Fortinet cez [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Nový [server DNS pre OpenConnect](/configuration/dns/server/openconnect/) používa prekladače pre delené DNS poskytnuté serverom. Interaktívne overenie je dostupné v grafických klientoch sing-box a na [ovládacom paneli](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Tím Surge sa domnieva, že uzavretý zdrojový kód a obmedzené rozšírenie udržia protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) v utajení. V roku 2026 to už nie je možné. Snell má oproti iným protokolom, ktorých prevádzka vyzerá náhodne, stále výhody, napríklad podporu multiplexovania s úplnou sémantikou TCP a rozmanité charakteristiky prevádzky. Aby sme znovu nevynachádzali koleso, [implementovali sme ho v jazyku Go](https://github.com/SagerNet/sing-snell). Podporujeme všetky funkcie okrem proxy QUIC v5. Správanie sa čo najviac zhoduje s oficiálnou implementáciou a výkon je prinajmenšom porovnateľný.

Pozrite si [Prichádzajúce spojenie Snell](/configuration/inbound/snell/) a [Odchádzajúce spojenie Snell](/configuration/outbound/snell/).

**5**:

V sing-box 1.13.0 sme pridali podporu sprostredkovania prenosu ICMP. Teraz možno aj prevádzku TCP a UDP z prichádzajúcich spojení na vrstve L3 (TUN, WireGuard a Tailscale) preposielať priamo koncovým bodom WireGuard a Tailscale na vrstve L3 bez prevodu z L3 na L4.

Nové odchádzajúce spojenie [`bridge`](/configuration/outbound/bridge/) je obdobou `direct` na vrstve L3. Preposiela prevádzku L3 (TCP, UDP a ICMP) z rozhrania TUN alebo iných koncových bodov L3 priamo cez sieťové rozhranie. Vyžaduje zvýšené oprávnenia a funguje v systémoch Linux, macOS, Windows (cez WinDivert), Android s prístupom root a iOS s jailbreakom. Funguje aj s položkou pravidla smerovania [`preferred_by`](/configuration/route/rule/#preferred_by).

Pozrite si [Predbežné vyhodnocovanie pravidiel](/configuration/shared/pre-match/).

**6**:

Nová voľba [`network_namespaces`](/configuration/network-namespace/) definuje sieťové menné priestory Linuxu pre prichádzajúce a odchádzajúce spojenia. Na tieto priestory sa odkazuje značkou v novom poli [`netns`](/configuration/inbound/tun/#netns) pre TUN a v existujúcich poliach `netns` v nastaveniach [počúvania](/configuration/shared/listen/#netns) a [nadväzovania spojení](/configuration/shared/dial/#netns).

Typ [`unshare`](/configuration/network-namespace/unshare/) vytvorí menný priestor pri spustení bez potreby oprávnení root. Aj bez týchto oprávnení môže sing-box poskytnúť rozhranie TUN (vrátane `auto_route` a `auto_redirect`) v mennom priestore, do ktorého možno vstúpiť pomocou `nsenter`.

**7**:

Nová [služba sing-box API](/configuration/service/api/) je server gRPC na sledovanie a ovládanie spustenej inštancie sing-box. Sprístupňuje rovnaké rozhranie, aké lokálne používajú grafickí klienti. Umožňuje sledovať stav služby a denníky, spravovať skupiny odchádzajúcich spojení (výber a testy URL), meniť režim Clash, sledovať spojenia a používať nástroje na testovanie kvality siete, testy STUN a operácie Tailscale. Pomocou voľby [`dashboard`](/configuration/service/api/#dashboard) môže aj stiahnuť a aktualizovať [sing-box-dashboard](/configuration/service/api/#dashboard) a sprístupniť ho priamo na porte, na ktorom počúva.

Grafickí klienti môžu ovládať vzdialené inštancie sing-box so spustenou službou API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) je nový webový klient služby API, ktorý sa používa takmer rovnako ako grafickí klienti. Verejná inštancia je dostupná na adrese <http://sing-box-dashboard.sagernet.org> (skrátená adresa dash.sing-box.app).

**8**:

Nový príkaz `sing-box api` je klient [služby API](/configuration/service/api/) pre príkazový riadok. Poskytuje rovnaké operácie ako grafickí klienti a ovládací panel.

**9**:

Nové služby [Server USB/IP](/configuration/service/usbip-server/) a [Klient USB/IP](/configuration/service/usbip-client/) umožňujú exportovať a importovať zariadenia USB cez protokol [USB/IP](https://usbip.sourceforge.net/). Využívajú [sing-usbip](https://github.com/SagerNet/sing-usbip), ktorý pridáva podporu pripájania za chodu a zachováva kompatibilitu so štandardným USB/IP. Export lokálnych zariadení vybraných v konfigurácii (`provider: default`) prebieha cez príkazový riadok v systémoch Linux, Windows a macOS a vyžaduje zvýšené oprávnenia (v macOS aj zostavenie s CGO a vypnutú funkciu System Integrity Protection). Pri nastavení `provider: dynamic` poskytujú zariadenia za chodu grafickí klienti alebo [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) prostredníctvom služby API.

**10**:

Nová [služba Hysteria Realm](/configuration/service/hysteria-realm/) sprostredkúva nadviazanie spojenia Hysteria2 cez NAT. Servery Hysteria2 za NAT sa v službe registrujú pomocou nového poľa [`realm`](/configuration/inbound/hysteria2/#realm) prichádzajúceho spojenia a klienti sa k nim cez službu pripájajú pomocou nového poľa [`realm`](/configuration/outbound/hysteria2/#realm) odchádzajúceho spojenia. Voľba [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) obmedzuje spojenia so službou na jedinú verziu IP a [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) udržiava mapovanie portu UDP na lokálnej bráne cez UPnP alebo NAT-PMP.

**11**:

Klientské spojenia Hysteria2 teraz predvolene napodobňujú úvodnú výmenu správ QUIC prehliadača Chrome, čo sťažuje identifikáciu prevádzky podľa odtlačku tejto výmeny. Keďže Chrome neoznamuje podporu Ed25519, nadviazanie spojenia so servermi s certifikátmi Ed25519 zlyhá. Pozrite si [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Pribudli aj voľby [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) a [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). Okrem `salamander` je dostupný nový typ maskovania prevádzky QUIC `gecko` s nastaviteľnými voľbami [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) a [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Pomocou polí [`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) a [`response_extra`](/configuration/dns/rule/#response_extra) možno overiť, či vyhodnotená odpoveď DNS spĺňa zadané podmienky. Tieto polia sa zapínajú novým poľom [`match_response`](/configuration/dns/rule/#match_response) a údaje pre ne poskytuje predchádzajúca akcia pravidla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Vyhodnotenú odpoveď môže priamo vrátiť aj akcia [`respond`](/configuration/dns/rule_action/#respond).

Akcia `evaluate` môže každej odpovedi priradiť značku `tag`. Vďaka tomu možno uchovávať viac vyhodnotených odpovedí súčasne a vyberať medzi nimi pomocou pravidiel `match_response` so značkou. Nové pole [`race`](/configuration/dns/rule_action/#race) umožňuje súbežne vyhodnocovať pravidlá závislé od odpovedí. Uplatní sa prvé vyhovujúce pravidlo a ostatné dopyty sa zrušia. Voľba `speculative` umožňuje spustiť dopyty `evaluate` a `route` ešte počas čakania na výsledok súbežného vyhodnocovania.

Staršie polia filtra adries (`ip_cidr`, `ip_is_private` bez `match_response`) v pravidlách DNS, staršia voľba `strategy` akcie pravidla DNS a staršia položka pravidla DNS `rule_set_ip_cidr_accept_empty` sú týmto zastarané. Všetky tri budú odstránené v sing-box 1.16.0. Pozrite si [Migráciu](/migration/#migrácia-polí-filtra-adries-na-zhodu-s-odpoveďou-migrate-address-filter-fields-to-response-matching).

**13**:

Polia `ip_version` a `query_type` v pravidlách DNS aj pole `query_type` v odkazovaných sadách pravidiel sa teraz uplatňujú pri každom vyhodnotení pravidiel DNS vrátane interného prekladu domén bez určeného servera DNS (napríklad pri akcii pravidla smerovania `resolve` bez nastaveného poľa `server`). V rámci jednej konfigurácie DNS už tieto polia nemožno kombinovať so žiadnym zo starších polí DNS označených v bode **12** ako zastarané. Takáto konfigurácia sa pri spustení odmietne. Pozrite si [Migráciu](/migration/#zmeny-správania-ip_version-a-query_type-v-pravidlách-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Vyhodnocovanie sád pravidiel sme vždy opisovali ako zlúčené vyhodnocovanie. Polia pravidiel zo sady sa považovali za súčasť pravidla, ktoré na sadu odkazuje. Tento opis je však intuitívny len vtedy, keď sada obsahuje jediné pravidlo typu `default` bez `invert`. Zlúčené vyhodnocovanie sa preto obmedzuje práve na tento prípad. Každá iná odkazovaná sada pravidiel sa vyhodnocuje ako `other field` a vyhovuje vtedy, keď samostatne vyhovuje aspoň jedno z jej pravidiel. Keďže predchádzajúce správanie v opravených prípadoch bolo v podstate nedefinované, neintuitívne a ťažko pochopiteľné, nepovažujeme túto zmenu za narušenie spätnej kompatibility. Výnimkou sú konfigurácie, ktoré fungovali bez toho, aby ich autor vedel prečo.

**15**:

Optimistická vyrovnávacia pamäť DNS okamžite vráti uloženú odpoveď po uplynutí jej platnosti a na pozadí ju obnoví. Pri opakovaných dopytoch sa tak skracujú najdlhšie časy odozvy. Zapnete ju voľbou [`optimistic`](/configuration/dns/#optimistic) v nastaveniach DNS a nová voľba [`store_dns`](/configuration/experimental/cache-file/#store_dns) súboru vyrovnávacej pamäte umožňuje zachovať jej obsah aj po reštarte. Pre jednotlivé dopyty je v akciách pravidiel DNS a v akcii pravidla smerovania `resolve` dostupné aj pole [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

Voľba DNS `independent_cache` a voľba súboru vyrovnávacej pamäte `store_rdrc` (nahradená voľbou `store_dns`) sú týmto zastarané. Obe budú odstránené v sing-box 1.16.0. Pozrite si [Migráciu](/migration/#migrácia-nezávislej-vyrovnávacej-pamäte-dns-migrate-independent-dns-cache).

**16**:

Pribudla voľba [`dns.timeout`](/configuration/dns/#timeout), ktorú možno pre jednotlivé dopyty prepísať pomocou [akcie pravidla DNS](/configuration/dns/rule_action/#timeout) alebo [akcie pravidla smerovania `resolve`](/configuration/route/rule_action/#timeout), a pole `timeout` v [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Nový [server DNS typu mDNS](/configuration/dns/server/mdns/) odosiela dopyty v lokálnej sieti pomocou multicastu. Predvolený [lokálny server DNS](/configuration/dns/server/local/) prekladá aj názvy `*.local.` a obsluhuje reverzné zóny pre adresy s platnosťou lokálneho prepojenia IPv4 a IPv6. Vďaka novej voľbe [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) odpovedá na dopyty na jednodielne názvy hostiteľov pomocou údajov z [prekladača susedných zariadení](/configuration/shared/neighbor/).

Nová položka pravidla DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) vyhovuje doménam, ktoré uvedené servery DNS považujú za svoje preferované názvy. Podporované typy serverov sú `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` a `resolved`.

**18**:

Nové položky pravidiel umožňujú rozpoznať zariadenia v sieti LAN podľa adresy MAC a názvu hostiteľa pomocou [zisťovania susedných zariadení](/configuration/shared/neighbor/). Podporované v systémoch Linux a macOS a v grafických klientoch pre Android a macOS.

Pozrite si [Pravidlo smerovania](/configuration/route/rule/#source_mac_address) a [Pravidlo DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Pre prichádzajúce spojenia TUN pribudli voľby [`dns_mode`](/configuration/inbound/tun/#dns_mode) a [`dns_address`](/configuration/inbound/tun/#dns_address). Predvolený režim `hijack` teraz nastavuje DNS rozhrania natívnymi prostriedkami platformy (`systemd-resolved` v Linuxe, DNS pre jednotlivé rozhrania vo Windows a na platformách Apple) a zapína zachytávanie dopytov DNS na úrovni platformy (pravidlo `iproute2` v Linuxe, DNAT cez nftables pri zapnutej voľbe `auto_redirect` a filtre WFP vo Windows pri zapnutej voľbe `strict_route`).

**20**:

Nové polia [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) a [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) v nastaveniach [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) určujú spôsob mapovania a filtrovania NAT a maximálny počet relácií UDP NAT pre prichádzajúce spojenia TUN a TProxy a koncový bod WireGuard.

**21**:

Akcia `sniff` teraz funguje aj pri predbežnom vyhodnocovaní pravidiel pre spojenia UDP.

Pozrite si [Predbežné vyhodnocovanie pravidiel](/configuration/shared/pre-match/#sniff).

**22**:

Nová voľba [`http_clients`](/configuration/shared/http-client/) na najvyššej úrovni definuje opakovane použiteľných klientov HTTP (implementáciu, verziu, nastavenia nadväzovania spojení, TLS a parametre HTTP/2 a QUIC). Komponenty odosielajúce požiadavky HTTP, teda vzdialené sady pravidiel, poskytovatelia certifikátov ACME a Cloudflare Origin CA a voľba `verify_client_url` služby DERP, teraz prijímajú vložený objekt klienta HTTP alebo značku položky zo zoznamu `http_clients`. Nahrádzajú sa tým polia nadväzovania spojení a TLS, ktoré sa predtým vkladali do každého komponentu osobitne.

Voľba [`route.default_http_client`](/configuration/route/#default_http_client) určuje predvoleného klienta pre vzdialené sady pravidiel. Starší náhradný postup (použitie predvoleného odchádzajúceho spojenia, ak je `http_clients` úplne prázdne) je zastaraný a v sing-box 1.16.0 bude odstránený spolu so staršou voľbou `download_detour` vzdialenej sady pravidiel.

**23**:

Parametre [HTTP/2](/configuration/shared/http2/) a [QUIC](/configuration/shared/quic/) sú teraz spoločné pre odchádzajúce spojenia založené na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) a klientov HTTP používajúcich HTTP/2 alebo HTTP/3.

Polia `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` a `disable_mtu_discovery` na ladenie Hysteria v1 sú týmto zastarané a v sing-box 1.16.0 budú odstránené.

**24**:

Vložené voľby ACME v TLS sú zastarané a nahrádza ich systém [poskytovateľov certifikátov](/configuration/shared/certificate-provider/), na ktorý sa odkazuje novým poľom TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Poskytovateľ [ACME](/configuration/shared/certificate-provider/acme/) získal voľby `account_key`, `key_type`, `profile` (vrátane certifikátov pre adresy IP) a `http_client`. Poskytovateľom [overenia DNS-01](/configuration/shared/dns01_challenge/) pribudli voľby `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` a `override_domain`. Pozrite si [Migráciu](/migration/#migrácia-vloženého-acme-na-poskytovateľa-certifikátov-migrate-inline-acme-to-certificate-provider).

**25**:

Pozrite si [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) a [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Pribudli polia [`spoof`](/configuration/shared/tls/#spoof) a [`spoof_method`](/configuration/shared/tls/#spoof_method) pre odchádzajúce spojenia TLS a polia [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) a [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) pre akcie pravidiel smerovania. Po zapnutí sa pred skutočným nadviazaním spojenia odošle podvrhnutá správa ClientHello s povoleným SNI, ktorá má zmiasť medziľahlé zariadenia filtrujúce podľa SNI. V systémoch Linux a macOS sa vyžadujú oprávnenia `CAP_NET_RAW` a `CAP_NET_ADMIN` alebo prístup root, vo Windows oprávnenia správcu (ARM64 nie je podporované).

**27**:

Nová hodnota `windows` poľa [`engine`](/configuration/shared/tls/#engine) pre odchádzajúce spojenia TLS zabezpečuje vyjednávanie TLS cez Schannel pomocou SSPI vo Windows od zostavenia 17763.

Nová hodnota `apple` poľa `engine` pre odchádzajúce spojenia TLS zabezpečuje vyjednávanie TLS cez `Network.framework` a nová hodnota `apple` [poľa `engine` klienta HTTP](/configuration/shared/http-client/#engine) smeruje požiadavky HTTP cez `NSURLSession`.

**28**:

Nové pole [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) spúšťa server SSH pre Tailscale na porte 22 v sieti tailnet. Prístup riadi zoznam ACL pre SSH v konzole správcu Tailscale.

Koncové body [Tailscale](/configuration/endpoint/tailscale/) teraz podporujú aj [Taildrop](https://tailscale.com/kb/1106/taildrop). Prijaté súbory sa ukladajú do adresára nastaveného voľbou [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Súbory možno odosielať a spravovať v grafických klientoch, na ovládacom paneli alebo príkazom `sing-box api`.

**29**:

sing-box teraz poskytuje pre svoju konfiguráciu [JSON Schema](/configuration/schema/), čo umožňuje dopĺňanie a overovanie v kompatibilných editoroch. Schému zverejnenú s dokumentáciou možno vybrať pomocou nového poľa `$schema` na najvyššej úrovni. Nový príkaz `sing-box schema` vygeneruje schému zodpovedajúcu aktuálnemu binárnemu súboru a jeho značkám zostavenia.

**30**:

Pole [`tag`](/configuration/rule-set/#tag) sady pravidiel teraz prijíma zoznam značiek, čo umožňuje naraz definovať viacero sád pravidiel so spoločnými voľbami. Zástupný symbol `{tag}` v poli `path` alebo `url` sa nahradí príslušnou značkou. Nová voľba [`initial_path`](/configuration/rule-set/#initial_path) poskytuje počiatočný obsah vzdialených sád pravidiel.

**31**:

Nový klient [sing-box for Desktop](/clients/desktop/) sa používa rovnako ako ostatní štandardní grafickí klienti sing-box. Je dostupný pre Windows 10 a novší (x64 / x86 / arm64) a Linux (x64 / arm64 / armv7l) a možno si ho stiahnuť zo stránky [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Na stránke [GitHub Releases](https://github.com/SagerNet/sing-box/releases) je dostupné nové zostavenie klienta [sing-box for Apple](/clients/apple/) pre iOS 15.0 a novší s jailbreakom typu rootless vo forme balíka `.deb` (`SFI-iphoneos-arm64.deb`). Oproti zostaveniam z App Store a TestFlight dokáže na zariadení spustiť [server SSH pre Tailscale](/configuration/endpoint/tailscale/#ssh_server) a podporuje [porovnávanie procesov](/configuration/route/rule/#process_name) v pravidlách smerovania a DNS.

**33**:

Balíky pre Linux a obrazy Docker teraz vydávame v štyroch kanáloch. Sú to `sing-box` / `latest` (stabilné vydanie), `sing-box-beta` / `latest-beta` (predbežné stabilné vydanie), `sing-box-testing` / `latest-testing` (testovacia vetva) a `sing-box-oldstable` / `latest-oldstable` (predchádzajúca stabilná vetva).

**34**:

Pre náročnú údržbu sa na zostavenie sing-box 1.14.0 vyžaduje aspoň Go 1.25.

#### 1.14.0-rc.5

* Opravy a vylepšenia

#### 1.13.21

* Opravy a vylepšenia

#### 1.14.0-rc.4

* Opravy a vylepšenia

#### 1.13.20

* Opravy a vylepšenia

#### 1.14.0-rc.2

* Klienti pre platformy Apple presunutí na nový vývojársky účet Apple **1**
* Opravy a vylepšenia

**1**:

Samostatný klient pre macOS nepreberá profily ani nastavenia. Pozrite si [Migráciu](/migration/#migrácia-údajov-samostatného-klienta-pre-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Opravy a vylepšenia

#### 1.13.19

* Opravy a vylepšenia

#### 1.14.0-beta.16

* Opravy a vylepšenia

#### 1.14.0-beta.15

* Pridaný príkaz `api` **1**
* Pridaná podpora Taildrop **2**
* Pridaná voľba `listen_port` pre koncový bod Tailscale
* Opravy a vylepšenia

**1**:

Nový príkaz `sing-box api` je klient [služby API](/configuration/service/api/) pre príkazový riadok. Poskytuje rovnaké operácie ako grafickí klienti a ovládací panel.

**2**:

Koncové body [Tailscale](/configuration/endpoint/tailscale/) teraz podporujú [Taildrop](https://tailscale.com/kb/1106/taildrop), funkciu zdieľania súborov v Tailscale. Prijaté súbory sa ukladajú do adresára nastaveného novou voľbou [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (predvolene `Taildrop`). Súbory možno odosielať a spravovať v grafických klientoch, na ovládacom paneli alebo novým príkazom `sing-box api`.

#### 1.14.0-beta.14

* Opravy a vylepšenia

#### 1.13.18

* Aktualizácia naiveproxy na verziu v150.0.7871.63-1
* Opravy a vylepšenia

#### 1.14.0-beta.10

* Opravy a vylepšenia

#### 1.14.0-beta.7

* Pridané napodobňovanie odtlačku QUIC prehliadača Chrome v Hysteria2 **1**
* Aktualizácia quic-go na verziu v0.61.0
* Aktualizácia tailscale na verziu v1.102.1
* Aktualizácia gvisor na verziu 20260727.0
* Opravy a vylepšenia

**1**:

Klientské spojenia Hysteria2 teraz predvolene napodobňujú úvodnú výmenu správ QUIC prehliadača Chrome, čo sťažuje identifikáciu prevádzky podľa odtlačku tejto výmeny. Keďže Chrome neoznamuje podporu Ed25519, nadviazanie spojenia so servermi s certifikátmi Ed25519 zlyhá. Pozrite si [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Požiadavky AnyTLS predvolene neobsahujú metadáta klienta **1**
* Aktualizácia naiveproxy na verziu v150.0.7871.63-1
* Opravy a vylepšenia

**1**:

Zistili sme, že implementácia klienta AnyTLS odosiela metadáta, ktoré **server s otvoreným zdrojovým kódom nepoužíva**. Podľa niektorých hlásení ich dodávatelia používajú na profilovanie a diskrimináciu používateľov. Predvolene ich teraz nechávame prázdne a umožňujeme vám ich prispôsobiť. Pozrite si [Metadáta klienta AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Požiadavky AnyTLS predvolene neobsahujú metadáta klienta **1**
* Opravy a vylepšenia

**1**:

Zistili sme, že implementácia klienta AnyTLS odosiela metadáta, ktoré **server s otvoreným zdrojovým kódom nepoužíva**. Podľa niektorých hlásení ich dodávatelia používajú na profilovanie a diskrimináciu používateľov. Predvolene ich teraz nechávame prázdne a umožňujeme vám ich prispôsobiť. Pozrite si [Metadáta klienta AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Opravy a vylepšenia

#### 1.13.15

* Opravy a vylepšenia

#### 1.14.0-beta.2

* Pridaná podpora [JSON Schema](/configuration/schema/) **1**
* Opravy a vylepšenia

**1**:

sing-box teraz poskytuje pre svoju konfiguráciu JSON Schema, čo umožňuje dopĺňanie a overovanie v kompatibilných editoroch. Schému zverejnenú s dokumentáciou možno vybrať pomocou nového poľa `$schema` na najvyššej úrovni. Nový príkaz `sing-box schema` vygeneruje schému zodpovedajúcu aktuálnemu binárnemu súboru a jeho značkám zostavenia.

Vylepšili sme aj prácu s editorom JSON v grafických klientoch pre macOS, Android, Windows a Linux a pridali sme podporu dopĺňania podľa schémy.

#### 1.14.0-beta.1

* Spresnené doteraz nedefinované správanie pri vyhodnocovaní sád pravidiel **1**
* Pridaná podpora paralelného vyhodnocovania odpovedí DNS **2**
* Opravy a vylepšenia

**1**:

Vyhodnocovanie sád pravidiel sme vždy opisovali ako zlúčené vyhodnocovanie. Polia pravidiel zo sady sa považovali za súčasť pravidla, ktoré na sadu odkazuje. Tento opis je však intuitívny len vtedy, keď sada obsahuje jediné pravidlo typu `default` bez `invert`. Zlúčené vyhodnocovanie sa preto obmedzuje práve na tento prípad. Každá iná odkazovaná sada pravidiel sa vyhodnocuje ako `other field` a vyhovuje vtedy, keď samostatne vyhovuje aspoň jedno z jej pravidiel. Keďže predchádzajúce správanie v opravených prípadoch bolo v podstate nedefinované, neintuitívne a ťažko pochopiteľné, nepovažujeme túto zmenu za narušenie spätnej kompatibility. Výnimkou sú konfigurácie, ktoré fungovali bez toho, aby ich autor vedel prečo.

**2**:

Akcia [`evaluate`](/configuration/dns/rule_action/#evaluate) teraz môže každej odpovedi priradiť značku `tag`. Vďaka tomu možno uchovávať viac vyhodnotených odpovedí súčasne a vyberať medzi nimi pomocou pravidiel [`match_response`](/configuration/dns/rule/#match_response) so značkou. Nové pole [`race`](/configuration/dns/rule_action/#race) umožňuje súbežne vyhodnocovať pravidlá závislé od odpovedí. Uplatní sa prvé vyhovujúce pravidlo a ostatné dopyty sa zrušia. Nová voľba `speculative` umožňuje spustiť dopyty `evaluate` a `route` ešte počas čakania na výsledok súbežného vyhodnocovania. Skracuje sa tým čas odozvy za cenu možného odoslania nevyužitých dopytov.

#### 1.14.0-alpha.50

* Zlepšená interoperabilita OpenVPN **1**
* Zlepšená interoperabilita OpenConnect **2**
* Pridaná podpora kontroly hostiteľa Fortinet **3**
* Opravy a vylepšenia

**1**:

Klient a server OpenVPN teraz spolupracujú s väčším počtom existujúcich nasadení vďaka režimu so statickým kľúčom, ďalším starším šifrám a hašovacím funkciám a kontrolám účelu certifikátu, použitia kľúča, rozšíreného použitia kľúča a profilu certifikátu kompatibilným s OpenVPN. Podporujú aj viac volieb OpenVPN pre adresovanie tunela, výpočet MSS, okná ochrany pred opakovaním paketov, časovače a opätovné vyjednávanie TLS. Nový [server DNS pre OpenVPN](/configuration/dns/server/openvpn/) dokáže použiť moderné aj staršie voľby DNS odoslané servermi OpenVPN a server sing-box dokáže odoslať oba formáty.

**2**:

Klient OpenConnect teraz podporuje existujúce overené relácie, overovanie pomocou tokenu OIDC Bearer, ďalšie polia platformy a mobilnej identity AnyConnect, kompresiu AnyConnect a nastavenia MTU, DPD, časovania opätovného pripojenia, udržiavania spojenia TCP, dôveryhodnosti TLS a pripnutia certifikátu. Nový [server DNS pre OpenConnect](/configuration/dns/server/openconnect/) dokáže používať prekladače pre delené DNS poskytnuté serverom a po zapnutí príslušnej voľby aj všeobecné prekladače poskytnuté serverom.

**3**:

Koncový bod [Klient OpenConnect](/configuration/endpoint/openconnect/) teraz môže odosielať výsledky kontroly hostiteľa Fortinet pomocou novej voľby [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Pridaná podpora jednotného prihlásenia pre AnyConnect **1**
* Pridaná podpora Linuxu pre [počítačového klienta](/clients/desktop/) **2**
* Opravy a vylepšenia

**1**:

Koncový bod [Klient OpenConnect](/configuration/endpoint/openconnect/) teraz podporuje jednotné prihlásenie (SSO) na servery Cisco AnyConnect prostredníctvom grafických klientov sing-box.

**2**:

Klient [sing-box for Desktop](/clients/desktop/) je teraz dostupný pre Linux (x64 / arm64 / armv7l) na stránke [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Pridaná podpora klienta a servera OpenVPN **1**
* Pridaná podpora klienta OpenConnect **2**
* Opravy a vylepšenia

**1**:

Nové koncové body [Klient OpenVPN](/configuration/endpoint/openvpn-client/) a [Server OpenVPN](/configuration/endpoint/openvpn-server/) sú kompatibilné so štandardnými klientmi a servermi OpenVPN. Interaktívne overenie klienta je dostupné v grafických klientoch sing-box a na [ovládacom paneli](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Nový koncový bod [Klient OpenConnect](/configuration/endpoint/openconnect/) podporuje servery VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure a Juniper Network Connect. Interaktívne overenie je dostupné v grafických klientoch sing-box a na [ovládacom paneli](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Pridaná podpora viacerých značiek pre sady pravidiel **1**
* Pridané nové voľby NAT pre UDP **2**
* Opravy a vylepšenia

**1**:

Pole [`tag`](/configuration/rule-set/#tag) sady pravidiel teraz prijíma zoznam značiek, čo umožňuje naraz definovať viacero sád pravidiel so spoločnými voľbami. Zástupný symbol `{tag}` v poli `path` alebo `url` sa nahradí príslušnou značkou.

**2**:

Nové polia [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) a [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) v nastaveniach [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) určujú spôsob mapovania a filtrovania NAT a maximálny počet relácií UDP NAT pre prichádzajúce spojenia TUN a TProxy a koncový bod WireGuard.

#### 1.14.0-alpha.45

* Vylepšený klient pre Windows **1**
* Opravy a vylepšenia

**1**:

[Klient pre Windows](/clients/desktop/) teraz obsahuje nástroj na aktualizáciu, podporuje natívne zdieľanie profilov sing-box a súborov JSON vo Windows a má opravený terminál SSH pre Tailscale. [Server SSH pre Tailscale](/configuration/endpoint/tailscale/#ssh_server) v grafickom klientovi teraz dokáže otvárať relácie pre ľubovoľného lokálneho používateľa. Klient pre príkazový riadok je naďalej obmedzený na používateľa, pod ktorým beží sing-box. Konfigurácie využívajúce oprávnenia nesúvisiace so sieťou sa navyše predvolene odmietajú. Povoliť ich možno v nezabezpečenom režime.

#### 1.14.0-alpha.44

* Predstavujeme nášho [nového klienta pre Windows](/clients/desktop/) **1**
* Opravy a vylepšenia

**1**:

Nový [klient pre Windows](/clients/desktop/) sa používa rovnako ako ostatní štandardní grafickí klienti sing-box. Je dostupný pre Windows 10 a novší (x64 / x86 / arm64) vo forme inštalačného programu na stránke [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Pridaná podpora sieťových menných priestorov **1**
* Opravy a vylepšenia

**1**:

Nová voľba [`network_namespaces`](/configuration/network-namespace/) definuje sieťové menné priestory Linuxu pre prichádzajúce a odchádzajúce spojenia. Na tieto priestory sa odkazuje značkou v novom poli [`netns`](/configuration/inbound/tun/#netns) pre TUN a v existujúcich poliach `netns` v nastaveniach [počúvania](/configuration/shared/listen/#netns) a [nadväzovania spojení](/configuration/shared/dial/#netns).

Typ [`unshare`](/configuration/network-namespace/unshare/) vytvorí menný priestor pri spustení bez potreby oprávnení root. Aj bez týchto oprávnení môže sing-box poskytnúť rozhranie TUN (vrátane `auto_route` a `auto_redirect`) v mennom priestore, do ktorého možno vstúpiť pomocou `nsenter`.

#### 1.14.0-alpha.42

* Opravy a vylepšenia

#### 1.14.0-alpha.41

* Pridaná podpora bridge vo Windows **1**
* Pridaná podpora `preferred_by` pre bridge **2**
* Pridaná možnosť obmedziť verziu IP pre službu Realm v Hysteria2 **3**
* Pridané mapovanie portov pre službu Realm v Hysteria2 **4**
* Opravy a vylepšenia

**1**:

Odchádzajúce spojenie [`bridge`](/configuration/outbound/bridge/) je teraz podporované aj vo Windows. Využíva WinDivert a vyžaduje oprávnenia správcu.

**2**:

Odchádzajúce spojenie [`bridge`](/configuration/outbound/bridge/) teraz funguje s položkou pravidla smerovania [`preferred_by`](/configuration/route/rule/#preferred_by). Odporúčame použiť `preferred_by` ako podmienku v pravidle `route`. Podmienka je splnená len pri [predbežnom vyhodnocovaní pravidiel](/configuration/shared/pre-match/) a vylučuje lokálne adresy, ktoré nemožno smerovať.

**3**:

Nové pole [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) pre prichádzajúce aj odchádzajúce spojenia obmedzuje spojenia so službou Realm (STUN, vytvorenie priechodu cez NAT a výslednú cestu QUIC) na jedinú verziu IP.

**4**:

Nové pole [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) pre prichádzajúce aj odchádzajúce spojenia udržiava mapovanie portu UDP na lokálnej bráne cez UPnP alebo NAT-PMP. Za bránami, ktoré to podporujú, sa tak zvyšuje spoľahlivosť vytvárania priechodov cez NAT.

#### 1.14.0-alpha.40

* Pridané odchádzajúce spojenie bridge **1**
* Opravy a vylepšenia

**1**:

Nové odchádzajúce spojenie `bridge` je obdobou `direct` na vrstve L3. Preposiela prevádzku L3 (TCP, UDP a ICMP) z rozhrania TUN alebo iných koncových bodov L3 priamo cez sieťové rozhranie bez prevodu z L3 na L4. Vyžaduje zvýšené oprávnenia a funguje v systémoch Linux, macOS, Android s prístupom root a iOS s jailbreakom.

Pozrite si [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Pridaná podpora preposielania na vrstve L3 **1**
* Opravy a vylepšenia

**1**:

V sing-box 1.13.0 sme pridali podporu sprostredkovania prenosu ICMP. Teraz možno aj prevádzku TCP a UDP z prichádzajúcich spojení na vrstve L3 (TUN, WireGuard a Tailscale) preposielať priamo koncovým bodom WireGuard a Tailscale na vrstve L3 bez prevodu z L3 na L4.

Pozrite si [Predbežné vyhodnocovanie pravidiel](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Pridaná podpora protokolu Snell **1**
* Opravy a vylepšenia

**1**:

Tím Surge sa domnieva, že uzavretý zdrojový kód a obmedzené rozšírenie udržia protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) v utajení. V roku 2026 to už nie je možné. Snell má oproti iným protokolom, ktorých prevádzka vyzerá náhodne, stále výhody, napríklad podporu multiplexovania s úplnou sémantikou TCP a rozmanité charakteristiky prevádzky. Aby sme znovu nevynachádzali koleso, [implementovali sme ho v jazyku Go](https://github.com/SagerNet/sing-snell). Podporujeme všetky funkcie okrem proxy QUIC v5. Správanie sa čo najviac zhoduje s oficiálnou implementáciou a výkon je prinajmenšom porovnateľný.

Pozrite si [Prichádzajúce spojenie Snell](/configuration/inbound/snell/) a [Odchádzajúce spojenie Snell](/configuration/outbound/snell/).

#### 1.13.14

* Opravy a vylepšenia

#### 1.14.0-alpha.33

* Pridané vydanie pre iOS s jailbreakom **1**
* Opravy a vylepšenia

**1**:

Na stránke [GitHub Releases](https://github.com/SagerNet/sing-box/releases) je dostupné nové zostavenie klienta [sing-box for Apple](/clients/apple/) pre iOS 15.0 a novší s jailbreakom typu rootless vo forme balíka `.deb` (`SFI-iphoneos-arm64.deb`). Oproti zostaveniam z App Store a TestFlight dokáže na zariadení spustiť [server SSH pre Tailscale](/configuration/endpoint/tailscale/#ssh_server) a podporuje [porovnávanie procesov](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` a ďalšie) v pravidlách smerovania a DNS.

#### 1.14.0-alpha.32

* Pridaná podpora ovládacieho panela pre službu API **1**
* Pridaná služba USB/IP **2**
* Opravy a vylepšenia

**1**:

[Služba sing-box API](/configuration/service/api/) teraz môže pomocou novej voľby [`dashboard`](/configuration/service/api/#dashboard) stiahnuť a aktualizovať [sing-box-dashboard](/configuration/service/api/#dashboard) a sprístupniť ho priamo na porte, na ktorom počúva.

**2**:

Nové služby [Server USB/IP](/configuration/service/usbip-server/) a [Klient USB/IP](/configuration/service/usbip-client/) umožňujú exportovať a importovať zariadenia USB cez protokol [USB/IP](https://usbip.sourceforge.net/). Využívajú [sing-usbip](https://github.com/SagerNet/sing-usbip), ktorý pridáva podporu pripájania za chodu a zachováva kompatibilitu so štandardným USB/IP. Export lokálnych zariadení vybraných v konfigurácii (`provider: default`) prebieha cez príkazový riadok v systémoch Linux, Windows a macOS a vyžaduje zvýšené oprávnenia (v macOS aj zostavenie s CGO a vypnutú funkciu System Integrity Protection). Pri nastavení `provider: dynamic` poskytujú zariadenia za chodu grafickí klienti pre macOS a Android alebo [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) prostredníctvom služby API.

#### 1.14.0-alpha.31

* Opravy a vylepšenia

#### 1.14.0-alpha.30

* Predstavujeme službu sing-box API **1**
* Predstavujeme diaľkové ovládanie pre platformy Apple a Android **2**
* Predstavujeme sing-box Dashboard **3**
* Opravy a vylepšenia

**1**:

Nová [služba sing-box API](/configuration/service/api/) je server gRPC na sledovanie a ovládanie spustenej inštancie sing-box. Sprístupňuje rovnaké rozhranie, aké lokálne používajú grafickí klienti. Umožňuje sledovať stav služby a denníky, spravovať skupiny odchádzajúcich spojení (výber a testy URL), meniť režim Clash, sledovať spojenia a používať nástroje na testovanie kvality siete, testy STUN a operácie Tailscale.

**2**:

Grafickí klienti pre platformy Apple a Android teraz môžu ovládať vzdialené inštancie sing-box so spustenou službou API. Vzdialené servery (adresu URL a tajný kľúč) môžete spravovať v nastaveniach. Na stránkach ovládacieho panela, denníkov, spojení, skupín a nástrojov potom možno prepínať medzi lokálnou službou a vzdialenými inštanciami.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) je nový webový klient služby API, ktorý sa používa takmer rovnako ako grafickí klienti. Verejná inštancia je dostupná na adrese <http://sing-box-dashboard.sagernet.org> (skrátená adresa dash.sing-box.app).

#### 1.14.0-alpha.29

* Opravy a vylepšenia

#### 1.13.13

* Opravy a vylepšenia

#### 1.14.0-alpha.27

* Pridaný server SSH pre Tailscale **1**
* Opravy a vylepšenia

**1**:

Koncovým bodom [Tailscale](/configuration/endpoint/tailscale/#ssh_server) pribudlo pole [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), ktoré spúšťa server SSH pre Tailscale na porte 22 v sieti tailnet. Prístup riadi zoznam ACL pre SSH v konzole správcu Tailscale, ktorý každé spojenie priraďuje lokálnemu používateľovi (správanie závisí od platformy, iOS a tvOS zatiaľ nie sú podporované). Hodnotou môže byť `true` (zodpovedá `{ "enabled": true }`) alebo objekt, ktorý navyše nastavuje [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) a [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Pridané maskovanie gecko pre Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Popri existujúcom type `salamander` pribudol nový typ maskovania prevádzky QUIC `gecko` pre [prichádzajúce](/configuration/inbound/hysteria2/#obfstype) aj [odchádzajúce](/configuration/outbound/hysteria2/#obfstype) spojenia Hysteria2. Gecko podporuje nastaviteľné polia [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (predvolene 512) a [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (predvolene 1200).

#### 1.14.0-alpha.25

* Zrušené označenie polí nadväzovania spojení koncového bodu Tailscale ako zastaraných a odstránené pole `control_http_client` **1**
* Opravy a vylepšenia

**1**:

Pole `control_http_client` koncových bodov [Tailscale](/configuration/endpoint/tailscale/) zavedené vo verzii `1.14.0-alpha.13` bolo odstránené a [polia nadväzovania spojení](/configuration/endpoint/tailscale/#polia-vytáčania-dial-fields) sa opäť nepovažujú za zastarané.

#### 1.13.12

* Aktualizácia naiveproxy na verziu v148.0.7778.96-1
* Opravy a vylepšenia

#### 1.14.0-alpha.22

* Pridaná služba Hysteria Realm a podpora prechodu cez NAT pre Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Nová [služba Hysteria Realm](/configuration/service/hysteria-realm/) sprostredkúva nadviazanie spojenia Hysteria2 cez NAT. Servery Hysteria2 za NAT sa v službe registrujú pomocou nového poľa [`realm`](/configuration/inbound/hysteria2/#realm) prichádzajúceho spojenia a klienti sa k nim cez službu pripájajú pomocou nového poľa [`realm`](/configuration/outbound/hysteria2/#realm) odchádzajúceho spojenia.

#### 1.14.0-alpha.21

* Režim DNS pre TUN možno prispôsobiť a zachytávanie dopytov DNS na rozhraní je predvolene zapnuté **1**
* Pridaný server DNS typu mDNS **2**
* Pridaná položka pravidla DNS `preferred_by` **3**
* Pridaný preklad názvov hostiteľov podľa susedných zariadení pre lokálny server DNS **4**
* Aktualizácia NaiveProxy na verziu 148.0.7778.96-1
* Pridané ďalšie metódy podvrhnutia TLS a podpora akcií pravidiel smerovania **5**
* Opravy a vylepšenia

**1**:

Pre prichádzajúce spojenia TUN pribudli voľby [`dns_mode`](/configuration/inbound/tun/#dns_mode) a [`dns_address`](/configuration/inbound/tun/#dns_address). Predvolený režim `hijack` teraz nastavuje DNS rozhrania natívnymi prostriedkami platformy (`systemd-resolved` v Linuxe, DNS pre jednotlivé rozhrania vo Windows a na platformách Apple) a zapína zachytávanie dopytov DNS na úrovni platformy (pravidlo `iproute2` v Linuxe, DNAT cez nftables pri zapnutej voľbe `auto_redirect` a filtre WFP vo Windows pri zapnutej voľbe `strict_route`).

**2**:

Nový [server DNS typu mDNS](/configuration/dns/server/mdns/) odosiela dopyty v lokálnej sieti pomocou multicastu. Predvolený [lokálny server DNS](/configuration/dns/server/local/) prekladá aj názvy `*.local.` a obsluhuje reverzné zóny pre adresy s platnosťou lokálneho prepojenia IPv4 a IPv6.

**3**:

Nová položka pravidla DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) vyhovuje doménam, ktoré uvedené servery DNS považujú za svoje preferované názvy. Podporované typy serverov sú `hosts`, `local`, `mdns`, `tailscale` a `resolved`. Príklady na stránkach [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) a [Resolved](/configuration/dns/server/resolved/) sme upravili tak, aby používali túto položku namiesto doterajšej kombinácie `evaluate` + `ip_accept_any` + `respond`.

**4**:

Lokálnemu serveru DNS pribudla voľba [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Na dopyty A/AAAA na jednodielne názvy hostiteľov s uvedenými príponami (každá sa začína znakom `.`, napríklad `[".", ".lan"]`) sa odpovedá podľa údajov z [prekladača susedných zariadení](/configuration/shared/neighbor/) bez dopytu na nadradený server.

**5**:

Pribudli [metódy podvrhnutia](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` a `wrong-timestamp` a v akciách pravidiel smerovania aj polia [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) a [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) na podvrhnutie TLS podľa jednotlivých pravidiel bez nastavovania TLS pre odchádzajúce spojenia.

#### 1.14.0-alpha.20

* Opravy a vylepšenia

#### 1.14.0-alpha.19

* Pri formátovaní sa zachovávajú komentáre
* Pridané voľby šifry, MAC a algoritmu výmeny kľúčov pre odchádzajúce spojenia SSH **1**
* Pridané voľby časového limitu dopytov DNS **2**
* Opravy a vylepšenia

**1**:

Pozrite si [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Pribudla voľba [`dns.timeout`](/configuration/dns/#timeout), ktorú možno pre jednotlivé dopyty prepísať pomocou [akcie pravidla DNS](/configuration/dns/rule_action/#timeout) alebo [akcie pravidla smerovania `resolve`](/configuration/route/rule_action/#timeout), a pole `timeout` v [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Pridaná implementácia TLS pre Windows **1**
* Opravy a vylepšenia

**1**:

Nová hodnota `windows` poľa [`engine`](/configuration/shared/tls/#engine) pre odchádzajúce spojenia TLS zabezpečuje vyjednávanie TLS cez Schannel pomocou SSPI. Dostupná je len vo Windows od zostavenia 17763 (Windows 10 verzie 1809, Windows Server 2019 alebo novšie). TLS 1.3 sa vyjednáva len vo Windows 11, Windows Server 2022 a novších verziách.

#### 1.13.11

* Opravené zlyhanie vyhľadávania procesov zavedené vo verzii 1.13.9
* Opravy a vylepšenia

#### 1.14.0-alpha.16

* Pridaná podpora profilov ACME pre certifikáty adries IP **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Poskytovateľa certifikátov ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Opravené zlyhanie vyhľadávania procesov zavedené vo verzii 1.13.9

#### 1.14.0-alpha.15

* Pridaná podpora vyhľadávacích domén pre DNS v Tailscale **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Server DNS pre Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Opravy a vylepšenia

#### 1.14.0-alpha.13

* Zjednotený klient HTTP **1**
* Pridané implementácie HTTP a TLS pre platformy Apple **2**
* Zjednotené parametre HTTP/2 a QUIC **3**
* Pridaná podpora podvrhnutia TLS **4**
* Opravy a vylepšenia

**1**:

Nová voľba [`http_clients`](/configuration/shared/http-client/) na najvyššej úrovni definuje opakovane použiteľných klientov HTTP (implementáciu, verziu, nastavenia nadväzovania spojení, TLS a parametre HTTP/2 a QUIC). Komponenty odosielajúce požiadavky HTTP, teda vzdialené sady pravidiel, poskytovatelia certifikátov ACME a Cloudflare Origin CA, voľba `verify_client_url` služby DERP a voľba `control_http_client` pre Tailscale, teraz prijímajú vložený objekt klienta HTTP alebo značku položky zo zoznamu `http_clients`. Nahrádzajú sa tým polia nadväzovania spojení a TLS, ktoré sa predtým vkladali do každého komponentu osobitne.

Voľba [`route.default_http_client`](/configuration/route/#default_http_client) určuje predvoleného klienta HTTP pre vzdialené sady pravidiel. Ak nie je nastavená, použije sa prvá položka zo zoznamu `http_clients`. Starší náhradný postup (použitie predvoleného odchádzajúceho spojenia, ak je `http_clients` úplne prázdne) je zastaraný a v sing-box 1.16.0 bude odstránený spolu so staršou voľbou `download_detour` vzdialenej sady pravidiel a staršími poľami nadväzovania spojení koncových bodov Tailscale.

**2**:

Na platformách Apple je nová implementácia `apple` dostupná nezávisle na dvoch miestach

* [Pole `engine` klienta HTTP](/configuration/shared/http-client/#engine) smeruje požiadavky HTTP cez `NSURLSession`.
* Pole [`engine`](/configuration/shared/tls/#engine) pre odchádzajúce spojenia TLS zabezpečuje vyjednávanie TLS cez `Network.framework` pri priamych klientskych spojeniach TLS cez TCP.

Obe implementácie majú obmedzenia dané platformou, ktoré sú opísané pri príslušných poliach.

**3**:

Parametre [HTTP/2](/configuration/shared/http2/) a [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) sú teraz spoločné pre odchádzajúce spojenia založené na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) a klientov HTTP používajúcich HTTP/2 alebo HTTP/3.

Polia `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` a `disable_mtu_discovery` na ladenie Hysteria v1 sú týmto zastarané a v sing-box 1.16.0 budú odstránené.

**4**:

Pribudli polia [`spoof`](/configuration/shared/tls/#spoof) a [`spoof_method`](/configuration/shared/tls/#spoof_method) pre odchádzajúce spojenia TLS. Po zapnutí sa pred skutočným nadviazaním spojenia odošle podvrhnutá správa ClientHello s povoleným SNI, ktorá má zmiasť medziľahlé zariadenia filtrujúce podľa SNI. V systémoch Linux a macOS sa vyžadujú oprávnenia `CAP_NET_RAW` a `CAP_NET_ADMIN` alebo prístup root, vo Windows oprávnenia správcu (ARM64 nie je podporované). Názvy serverov zadané ako adresy IP sa odmietajú.

#### 1.14.0-alpha.12

* Opravené správanie servera DNS typu fake-ip, ktorý má pri nenastavenom type adresy vrátiť SUCCESS
* Opravy a vylepšenia

#### 1.13.8

* Aktualizácia naiveproxy na verziu v147.0.7727.49-1
* Opravené správanie servera DNS typu fake-ip, ktorý má pri nenastavenom type adresy vrátiť SUCCESS
* Opravy a vylepšenia

#### 1.14.0-alpha.11

* Pridaná optimistická vyrovnávacia pamäť DNS **1**
* Aktualizácia NaiveProxy na verziu 147.0.7727.49
* Opravy a vylepšenia

**1**:

Optimistická vyrovnávacia pamäť DNS okamžite vráti uloženú odpoveď po uplynutí jej platnosti a na pozadí ju obnoví. Pri opakovaných dopytoch sa tak skracujú najdlhšie časy odozvy. Zapnete ju voľbou [`optimistic`](/configuration/dns/#optimistic) v nastaveniach DNS a nová voľba [`store_dns`](/configuration/experimental/cache-file/#store_dns) súboru vyrovnávacej pamäte umožňuje zachovať jej obsah aj po reštarte. Pre jednotlivé dopyty je v akciách pravidiel DNS a v akcii pravidla smerovania `resolve` dostupné aj pole [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

Voľba DNS `independent_cache` a voľba súboru vyrovnávacej pamäte `store_rdrc` (nahradená voľbou `store_dns`) sú týmto zastarané. Obe budú odstránené v sing-box 1.16.0. Pozrite si [Migráciu](/migration/#migrácia-nezávislej-vyrovnávacej-pamäte-dns-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Pridaná akcia pravidla DNS `evaluate` a polia na porovnávanie odpovedí **1**
* `ip_version` a `query_type` sa teraz uplatňujú aj pri interných dopytoch DNS **2**
* Pridaná položka `package_name_regex` pre pravidlá smerovania, pravidlá DNS a pravidlá bez hlavičky **3**
* Pridané prichádzajúce spojenie cloudflared **4**
* Opravy a vylepšenia

**1**:

Pomocou polí [`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) a [`response_extra`](/configuration/dns/rule/#response_extra) možno overiť, či vyhodnotená odpoveď DNS spĺňa zadané podmienky. Tieto polia sa zapínajú novým poľom [`match_response`](/configuration/dns/rule/#match_response) a údaje pre ne poskytuje predchádzajúca akcia pravidla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Vyhodnotenú odpoveď môže priamo vrátiť aj akcia [`respond`](/configuration/dns/rule_action/#respond).

Staršie polia filtra adries (`ip_cidr`, `ip_is_private` bez `match_response`) v pravidlách DNS, staršia voľba `strategy` akcie pravidla DNS a staršia položka pravidla DNS `rule_set_ip_cidr_accept_empty` sú týmto zastarané. Všetky tri budú odstránené v sing-box 1.16.0. Pozrite si [Migráciu](/migration/#migrácia-polí-filtra-adries-na-zhodu-s-odpoveďou-migrate-address-filter-fields-to-response-matching).

**2**:

Polia `ip_version` a `query_type` v pravidlách DNS aj pole `query_type` v odkazovaných sadách pravidiel sa teraz uplatňujú pri každom vyhodnotení pravidiel DNS vrátane interného prekladu domén bez určeného servera DNS (napríklad pri akcii pravidla smerovania `resolve` bez nastaveného poľa `server`). V rámci jednej konfigurácie DNS už tieto polia nemožno kombinovať so žiadnym zo starších polí DNS označených v bode **1** ako zastarané. Takáto konfigurácia sa pri spustení odmietne. Pozrite si [Migráciu](/migration/#zmeny-správania-ip_version-a-query_type-v-pravidlách-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Pozrite si [Pravidlo smerovania](/configuration/route/rule/#package_name_regex), [Pravidlo DNS](/configuration/dns/rule/#package_name_regex) a [Pravidlo bez hlavičky](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Pozrite si [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Opravy a vylepšenia

#### 1.13.6

* Opravy a vylepšenia

#### 1.14.0-alpha.8

* Pridaný profil BBR a náhodné intervaly zmeny portu pre Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Prichádzajúce spojenie Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) a [Odchádzajúce spojenie Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Opravy a vylepšenia

#### 1.14.0-alpha.7

* Opravy a vylepšenia

#### 1.13.4

* Opravy a vylepšenia

#### 1.14.0-alpha.4

* Podpora ACME presunutá do systému poskytovateľov certifikátov **1**
* Pridaný poskytovateľ certifikátov Cloudflare Origin CA **2**
* Pridaný poskytovateľ certifikátov Tailscale **3**
* Opravy a vylepšenia

**1**:

Pozrite si [Poskytovateľa certifikátov](/configuration/shared/certificate-provider/) a [Migráciu](/migration/#migrácia-vloženého-acme-na-poskytovateľa-certifikátov-migrate-inline-acme-to-certificate-provider).

**2**:

Pozrite si [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Pozrite si [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Do vydania pridané balíky APK pre OpenWrt a Alpine **1**
* Doplnená spätná podpora macOS 10.13 High Sierra **2**
* V službe OCM pribudla podpora WebSocket pre Responses API **3**
* Opravy a vylepšenia

**1**:

Súbory APK pre Alpine obsahujú v názve `linux`, aby sa odlíšili od balíkov APK pre OpenWrt s predponou `openwrt`

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binárne súbory pre staršie verzie macOS (s príponou `-legacy-macos-10.13`) teraz podporujú macOS 10.13 High Sierra. Sú zostavené pomocou Go 1.25 s opravami z [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Pozrite si [OCM](/configuration/service/ocm).

#### 1.12.24

* Opravy a vylepšenia

#### 1.14.0-alpha.2

* Do vydania pridané balíky APK pre OpenWrt a Alpine **1**
* Doplnená spätná podpora macOS 10.13 High Sierra **2**
* V službe OCM pribudla podpora WebSocket pre Responses API **3**
* Opravy a vylepšenia

**1**:

Súbory APK pre Alpine obsahujú v názve `linux`, aby sa odlíšili od balíkov APK pre OpenWrt s predponou `openwrt`

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binárne súbory pre staršie verzie macOS (s príponou `-legacy-macos-10.13`) teraz podporujú macOS 10.13 High Sierra. Sú zostavené pomocou Go 1.25 s opravami z [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Pozrite si [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Pridané položky pravidiel `source_mac_address` a `source_hostname` **1**
* Pridané voľby `include_mac_address` a `exclude_mac_address` pre TUN **2**
* Aktualizácia NaiveProxy na verziu 145.0.7632.159 **3**
* Opravy a vylepšenia

**1**:

Nové položky pravidiel umožňujú rozpoznať zariadenia v sieti LAN podľa adresy MAC a názvu hostiteľa pomocou zisťovania susedných zariadení. Podporované v systémoch Linux a macOS a v grafických klientoch pre Android a macOS.

Pozrite si [Pravidlo smerovania](/configuration/route/rule/#source_mac_address), [Pravidlo DNS](/configuration/dns/rule/#source_mac_address) a [Zisťovanie susedných zariadení](/configuration/shared/neighbor/).

**2**:

Smerovanie cez TUN môžete obmedziť na konkrétne zariadenia alebo z neho zariadenia vylúčiť podľa adresy MAC. Podporované len v Linuxe so zapnutými voľbami `auto_route` a `auto_redirect`.

Pozrite si [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Ide o aktualizáciu zdrojového kódu Chromium, ktorú spravuje Project S. Nejde o oficiálnu aktualizáciu NaiveProxy.

#### 1.13.2

* Opravy a vylepšenia

#### 1.13.1

* Opravy a vylepšenia

#### 1.12.14

* Opravy prenesené z novšej verzie

#### 1.13.0

Dôležité zmeny od verzie 1.12

* Pridané odchádzajúce spojenie NaiveProxy **1**
* Pridaná podpora predbežného vyhodnocovania pravidiel pre `auto_redirect` **2**
* Vylepšenie `auto_redirect` **3**
* Pridaná možnosť používať certifikáty z Chrome Root Store **4**
* Pridané nové voľby pre poskytovateľov overenia ACME DNS-01 **5**
* Pridaná podpora sledovania stavu Wi-Fi pre Linux a Windows **6**
* V nastaveniach TLS pribudli preferencie kriviek, pripnutie odtlačku SHA-256 verejného kľúča, mTLS a voľba `query_server_name` pre ECH **7**
* Pridaná podpora kTLS **8**
* Pridaná podpora sprostredkovania požiadaviek ICMP echo (ping) **9**
* Pridané položky pravidiel `interface_address`, `network_interface_address` a `default_interface_address` **10**
* Pridaná položka pravidla smerovania `preferred_by` **11**
* Vylepšený server DNS typu `local` **12**
* Pridané voľby `disable_tcp_keep_alive`, `tcp_keep_alive` a `tcp_keep_alive_interval` do polí počúvania a nadväzovania spojení **13**
* Pridaná voľba `bind_address_no_port` do polí nadväzovania spojení **14**
* Pre koncový bod Tailscale pribudli voľby systémového rozhrania, prenosového servera a oznamovania značiek **15**
* Pridaná služba Claude Code Multiplexer **16**
* Pridaná služba OpenAI Codex Multiplexer **17**
* Prepracované grafické rozhranie pre platformy Apple a Android
* Na platformách Apple a v Androide pribudla podpora zdieľania konfigurácií cez [QRS](https://github.com/qifi-dev/qrs)
* V Androide pribudla možnosť zabrániť detekcii VPN pomocou Xposed
* Ukončená podpora go1.23 **18**
* Ukončená podpora systému Android 5.0 **19**
* Aktualizácia uTLS na verziu v1.8.2 **20**
* Aktualizácia quic-go na verziu v0.59.0
* Aktualizácia gVisor na verziu v20250811
* Aktualizácia Tailscale na verziu v1.92.4

**1**:

Odchádzajúce spojenie NaiveProxy teraz podporuje QUIC, ECH, UDP cez TCP a nastaviteľné riadenie zahltenia QUIC.

Dostupné len na platformách Apple, v Androide, vo Windows a na niektorých architektúrach Linuxu. Každé vydanie pre Windows obsahuje súbor `libcronet.dll`. Uistite sa, že je v rovnakom adresári ako `sing-box.exe` alebo v niektorom z adresárov uvedených v `PATH`.

Pozrite si [Odchádzajúce spojenie NaiveProxy](/configuration/outbound/naive/).

**2**:

Voľba `auto_redirect` teraz umožňuje na základe pravidiel smerovania viesť spojenia mimo sing-box.

Na tento účel pribudla nová akcia pravidla `bypass`. Ak pravidlo vyhovuje pri predbežnom vyhodnocovaní, spojenie sa nadviaže priamo mimo sing-box.

Táto funkcia vyžaduje Linux so zapnutou voľbou `auto_redirect`.

Pozrite si [Predbežné vyhodnocovanie pravidiel](/configuration/shared/pre-match/) a [Akciu pravidla](/configuration/route/rule_action/#bypass).

**3**:

Na vyriešenie problémov s kompatibilitou teraz `auto_redirect` predvolene odmieta spojenia MPTCP. Novou voľbou `exclude_mptcp` ich môžete nasmerovať mimo sing-box.

Pribudlo záložné pravidlo iproute2, ktoré sa vyhodnocuje po predvolených systémových pravidlách (32766: main, 32767: default). Ak sa v systémových tabuľkách nenájde trasa, prevádzka sa nasmeruje do tabuľky sing-box. Index pravidla môžete upraviť voľbou `auto_redirect_iproute2_fallback_rule_index` (predvolene 32768).

Pozrite si [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Popri `mozilla` je teraz ako úložisko certifikátov k dispozícii aj `chrome`. Obe úložiská odfiltrujú certifikáty certifikačných autorít so sídlom v Číne.

Pozrite si [Certifikát](/configuration/certificate/#store).

**5**:

Pozrite si [Overenie DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box teraz dokáže v Linuxe a vo Windows sledovať stav Wi-Fi, čo umožňuje používať pravidlá smerovania založené na `wifi_ssid` a `wifi_bssid`.

Pozrite si [Stav Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Pozrite si [TLS](/configuration/shared/tls/).

**8**:

Pre prichádzajúce spojenia TLS pribudli voľby `kernel_tx` a `kernel_rx`. V Linuxe od verzie 5.1 s TLS 1.3 umožňujú presunúť spracovanie TLS do jadra pomocou `splice(2)`.

Pozrite si [TLS](/configuration/shared/tls/).

**9**:

sing-box teraz dokáže sprostredkovať požiadavky ICMP echo (ping). Pre pravidlá smerovania je dostupný nový typ siete `icmp`. Podporovaný je prenos z prichádzajúcich spojení TUN, WireGuard a Tailscale do odchádzajúcich spojení Direct, WireGuard a Tailscale. Na požiadavky ICMP echo môže odpovedať aj akcia `reject`.

**10**:

Nové položky na porovnávanie podľa adries IP rozhraní sú dostupné v pravidlách smerovania, pravidlách DNS a sadách pravidiel.

**11**:

Porovnáva preferované trasy odchádzajúcich spojení. V prípade Tailscale ide o domény MagicDNS a povolené adresy IP partnerských uzlov, v prípade WireGuard o povolené adresy IP partnerských uzlov.

**12**:

Server DNS typu `local` teraz využíva natívny preklad názvov danej platformy. Na platformách Apple používa `getaddrinfo`/libresolv a v Linuxe rozhranie D-Bus služby systemd-resolved. Toto správanie možno vypnúť novou voľbou `prefer_go`.

Pozrite si [Lokálny server DNS](/configuration/dns/server/local/).

**13**:

Predvolený počiatočný interval udržiavania spojenia TCP sa skrátil z 10 minút na 5 minút.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Pri explicitnom naviazaní na zdrojovú adresu pribudla podpora voľby soketu `IP_BIND_ADDRESS_NO_PORT` v Linuxe.

Umožňuje to opätovne použiť rovnaký zdrojový port pre viacero spojení, čo zlepšuje škálovateľnosť proxy pri veľkom počte súbežných spojení.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#bind_address_no_port).

**15**:

Koncový bod Tailscale teraz môže vytvoriť systémové rozhranie TUN na priame spracovanie prevádzky. Pribudli voľby `relay_server_port` a `relay_server_static_endpoints` pre prichádzajúce spojenia cez prenosový server a voľba `advertise_tags` na oznamovanie značiek ACL.

Pozrite si [Koncový bod Tailscale](/configuration/endpoint/tailscale/).

**16**:

Služba CCM (Claude Code Multiplexer) umožňuje vzdialený prístup k lokálnemu predplatnému Claude Code pomocou vlastných tokenov. Vzdialení klienti sa tak nemusia overovať cez OAuth.

Pozrite si [CCM](/configuration/service/ccm).

**17**:

Pozrite si [OCM](/configuration/service/ocm).

**18**:

Pre náročnú údržbu sa na zostavenie sing-box 1.13.0 vyžaduje aspoň Go 1.24.

**19**:

Pre náročnú údržbu bude sing-box 1.13.0 poslednou verziou s podporou systému Android 5.0, a to len v samostatnom zostavení pre staršie systémy (s príponou `-legacy-android-5`).

Pre samostatné binárne súbory sa minimálna verzia Androidu zvýšila na Android 6.0, pretože Termux vyžaduje Android 7.0 alebo novší.

**20**:

Táto aktualizácia dopĺňa chýbajúce rozšírenie padding pre odtlačky prehliadača Chrome od verzie 120.

Do dokumentácie sme doplnili aj upozornenie na slabiny uTLS pri identifikácii podľa odtlačku. Pre zásadné obmedzenia architektúry neodporúčame používať uTLS na obchádzanie cenzúry. Na ochranu pred identifikáciou podľa odtlačku TLS použite NaiveProxy.

#### 1.12.23

* Opravy a vylepšenia

#### 1.13.0-rc.5

* Pridaná podpora `mipsle`, `mips64le`, `riscv64` a `loong64` pre odchádzajúce spojenie NaiveProxy

#### 1.12.22

* Opravy a vylepšenia

#### 1.13.0-rc.3

* Opravy a vylepšenia

#### 1.12.21

* Opravy a vylepšenia

#### 1.13.0-rc.2

* Opravy a vylepšenia

#### 1.12.20

* Opravy a vylepšenia

#### 1.13.0-rc.1

* Opravy a vylepšenia

#### 1.12.19

* Opravy a vylepšenia

#### 1.13.0-beta.8

* Pridané záložné pravidlo smerovania pre `auto_redirect` **1**
* Opravy a vylepšenia

**1**:

Pribudlo záložné pravidlo iproute2, ktoré sa vyhodnocuje po predvolených systémových pravidlách (32766: main, 32767: default). Ak sa v systémových tabuľkách nenájde trasa, prevádzka sa nasmeruje do tabuľky sing-box.

Index pravidla môžete upraviť voľbou `auto_redirect_iproute2_fallback_rule_index` (predvolene 32768).

#### 1.12.18

* Pridané záložné pravidlo smerovania pre `auto_redirect` **1**
* Opravy a vylepšenia

**1**:

Pribudlo záložné pravidlo iproute2, ktoré sa vyhodnocuje po predvolených systémových pravidlách (32766: main, 32767: default). Ak sa v systémových tabuľkách nenájde trasa, prevádzka sa nasmeruje do tabuľky sing-box.

Index pravidla môžete upraviť voľbou `auto_redirect_iproute2_fallback_rule_index` (predvolene 32768).

#### 1.13.0-beta.6

* Aktualizácia uTLS na verziu v1.8.2 **1**
* Opravy a vylepšenia

**1**:

Táto aktualizácia dopĺňa chýbajúce rozšírenie padding pre odtlačky prehliadača Chrome od verzie 120.

Do dokumentácie sme doplnili aj upozornenie na slabiny uTLS pri identifikácii podľa odtlačku. Pre zásadné obmedzenia architektúry neodporúčame používať uTLS na obchádzanie cenzúry. Na ochranu pred identifikáciou podľa odtlačku TLS použite NaiveProxy.

#### 1.12.17

* Aktualizácia uTLS na verziu v1.8.2 **1**
* Opravy a vylepšenia

**1**:

Táto aktualizácia dopĺňa chýbajúce rozšírenie padding pre odtlačky prehliadača Chrome od verzie 120.

Do dokumentácie sme doplnili aj upozornenie na slabiny uTLS pri identifikácii podľa odtlačku. Pre zásadné obmedzenia architektúry neodporúčame používať uTLS na obchádzanie cenzúry. Na ochranu pred identifikáciou podľa odtlačku TLS použite NaiveProxy.

#### 1.13.0-beta.5

* Opravy a vylepšenia

#### 1.12.16

* Opravy a vylepšenia

#### 1.13.0-beta.4

* Na platformách Apple a v Androide pribudla podpora zdieľania konfigurácií cez [QRS](https://github.com/qifi-dev/qrs)
* V Androide pribudla možnosť zabrániť detekcii VPN pomocou Xposed
* Aktualizácia quic-go na verziu v0.59.0
* Opravy a vylepšenia

#### 1.13.0-beta.2

* Pridaná voľba `bind_address_no_port` do polí nadväzovania spojení **1**
* Opravy a vylepšenia

**1**:

Pri explicitnom naviazaní na zdrojovú adresu pribudla podpora voľby soketu `IP_BIND_ADDRESS_NO_PORT` v Linuxe.

Umožňuje to opätovne použiť rovnaký zdrojový port pre viacero spojení, čo zlepšuje škálovateľnosť proxy pri veľkom počte súbežných spojení.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Pridaná podpora systémového rozhrania pre koncový bod Tailscale **1**
* Opravy a vylepšenia

**1**:

Koncový bod Tailscale teraz môže vytvoriť systémové rozhranie TUN na priame spracovanie prevádzky.

Pozrite si [Koncový bod Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Opravy a vylepšenia

#### 1.13.0-alpha.36

* Návrat k staršej verzii quic-go v0.57.1
* Opravy a vylepšenia

#### 1.13.0-alpha.35

* Pridaná podpora predbežného vyhodnocovania pravidiel pre `auto_redirect` **1**
* Opravy a vylepšenia

**1**:

Voľba `auto_redirect` teraz umožňuje na základe pravidiel smerovania viesť spojenia mimo sing-box.

Na tento účel pribudla nová akcia pravidla `bypass`. Ak pravidlo vyhovuje pri predbežnom vyhodnocovaní, spojenie sa nadviaže priamo mimo sing-box.

Táto funkcia vyžaduje Linux so zapnutou voľbou `auto_redirect`.

Pozrite si [Predbežné vyhodnocovanie pravidiel](/configuration/shared/pre-match/) a [Akciu pravidla](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Pridaná možnosť používať certifikáty z Chrome Root Store **1**
* Pridané nové voľby pre poskytovateľov overenia ACME DNS-01 **2**
* Pridaná podpora sledovania stavu Wi-Fi pre Linux a Windows **3**
* Aktualizácia naiveproxy na verziu 143.0.7499.109
* Aktualizácia quic-go na verziu v0.58.0
* Aktualizácia tailscale na verziu v1.92.4
* Ukončená podpora go1.23 **4**
* Ukončená podpora systému Android 5.0 **5**

**1**:

Popri `mozilla` je teraz ako úložisko certifikátov k dispozícii aj `chrome`. Obe úložiská odfiltrujú certifikáty certifikačných autorít so sídlom v Číne.

Pozrite si [Certifikát](/configuration/certificate/#store).

**2**:

Pozrite si [Overenie DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box teraz dokáže v Linuxe a vo Windows sledovať stav Wi-Fi, čo umožňuje používať pravidlá smerovania založené na `wifi_ssid` a `wifi_bssid`.

Pozrite si [Stav Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Pre náročnú údržbu sa na zostavenie sing-box 1.13.0 vyžaduje aspoň Go 1.24.

**5**:

Pre náročnú údržbu bude sing-box 1.13.0 poslednou verziou s podporou systému Android 5.0, a to len v samostatnom zostavení pre staršie systémy (s príponou `-legacy-android-5`).

Pre samostatné binárne súbory sa minimálna verzia Androidu zvýšila na Android 6.0, pretože Termux vyžaduje Android 7.0 alebo novší.

#### 1.12.14

* Opravy a vylepšenia

#### 1.13.0-alpha.33

* Opravy a vylepšenia

#### 1.13.0-alpha.32

* Odstránená voľba `certificate_public_key_sha256` pre odchádzajúce spojenie NaiveProxy **1**
* Opravy a vylepšenia

**1**:

Certifikáty s vlastným podpisom výrazne menia charakter prevádzky, čím maria zámer NaiveProxy odolávať analýze prevádzky. Z tohto dôvodu a pre náklady na údržbu nemá zmysel ďalej podporovať voľbu `certificate_public_key_sha256` určenú na zjednodušenie používania certifikátov s vlastným podpisom.

#### 1.13.0-alpha.31

* Pridaná podpora QUIC pre odchádzajúce spojenie NaiveProxy **1**
* Pridaná voľba riadenia zahltenia QUIC pre NaiveProxy **2**
* Opravy a vylepšenia

**1**:

Odchádzajúce spojenie NaiveProxy teraz podporuje QUIC.

Pozrite si [Odchádzajúce spojenie NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Prichádzajúce aj odchádzajúce spojenia NaiveProxy teraz podporujú nastaviteľné algoritmy riadenia zahltenia QUIC vrátane BBR a BBRv2.

Pozrite si [Prichádzajúce spojenie NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) a [Odchádzajúce spojenie NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Pridaná podpora ECH pre odchádzajúce spojenie NaiveProxy **1**
* Pridaná voľba `tls.ech.query_server_name` **2**
* Opravené odchádzajúce spojenie NaiveProxy vo Windows **3**
* Pridaná služba OpenAI Codex Multiplexer **4**
* Opravy a vylepšenia

**1**:

Pozrite si [Odchádzajúce spojenie NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Pozrite si [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Každé vydanie pre Windows teraz obsahuje súbor `libcronet.dll`. Uistite sa, že je v rovnakom adresári ako `sing-box.exe` alebo v niektorom z adresárov uvedených v `PATH`.

**4**:

Pozrite si [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Pridaná podpora UDP cez TCP pre odchádzajúce spojenie NaiveProxy **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Odchádzajúce spojenie NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Pridané odchádzajúce spojenie NaiveProxy **1**
* Pridané voľby `disable_tcp_keep_alive`, `tcp_keep_alive` a `tcp_keep_alive_interval` do polí nadväzovania spojení **2**
* Predvolený počiatočný interval udržiavania spojenia TCP skrátený z 10 minút na 5 minút
* Aktualizácia quic-go na verziu v0.57.1
* Opravy a vylepšenia

**1**:

Dostupné len na platformách Apple, v Androide, vo Windows a na niektorých architektúrach Linuxu.

Pozrite si [Odchádzajúce spojenie NaiveProxy](/configuration/outbound/naive/).

**2**:

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#tcp_keep_alive).

* __Žiaľ, z netechnických dôvodov momentálne nemôžeme zabezpečiť notarizáciu samostatnej verzie klienta pre macOS. Keďže systémové rozšírenia vyžadujú na fungovanie podpis, museli sme jej vydávanie dočasne pozastaviť.__

__Plánujeme vyriešiť problém s vydávaním v App Store a uviesť nového samostatného klienta pre počítače. Dovtedy budú klienti dostupní len cez TestFlight (pokiaľ nie ste členom Apple Developer Program a nezostavíte si ich zo zdrojového kódu).__

#### 1.12.13

* Opravené prichádzajúce spojenie naive
* Opravy a vylepšenia

__Žiaľ, z netechnických dôvodov momentálne nemôžeme zabezpečiť notarizáciu samostatnej verzie klienta pre macOS. Keďže systémové rozšírenia vyžadujú na fungovanie podpis, museli sme jej vydávanie dočasne pozastaviť.__

__Plánujeme vyriešiť problém s vydávaním v App Store a uviesť nového samostatného klienta pre počítače. Dovtedy budú klienti dostupní len cez TestFlight (pokiaľ nie ste členom Apple Developer Program a nezostavíte si ich zo zdrojového kódu).__

#### 1.12.12

* Opravy a vylepšenia

#### 1.13.0-alpha.26

* Aktualizácia quic-go na verziu v0.55.0
* Opravený únik pamäte v Hysteria2
* Opravy a vylepšenia

#### 1.12.11

* Opravy a vylepšenia

#### 1.13.0-alpha.24

* Pridaná služba Claude Code Multiplexer **1**
* Opravy a vylepšenia

**1**:

Služba CCM (Claude Code Multiplexer) umožňuje vzdialený prístup k lokálnemu predplatnému Claude Code pomocou vlastných tokenov. Vzdialení klienti sa tak nemusia overovať cez OAuth.

Pozrite si [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Opravená kompatibilita s MPTCP **1**
* Opravy a vylepšenia

**1**:

Na vyriešenie problémov s kompatibilitou teraz `auto_redirect` predvolene odmieta spojenia MPTCP. Novou voľbou `exclude_mptcp` ich môžete nasmerovať mimo sing-box.

Pozrite si [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Aktualizácia uTLS na verziu v1.8.1 **1**
* Opravy a vylepšenia

**1**:

Táto aktualizácia opravuje závažnú chybu, ktorá mohla viesť k odhaleniu simulovaných odtlačkov prehliadača Chrome. Pozrite si <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Aktualizácia uTLS na verziu v1.8.1 **1**
* Opravy a vylepšenia

**1**:

Táto aktualizácia opravuje závažnú chybu, ktorá mohla viesť k odhaleniu simulovaných odtlačkov prehliadača Chrome. Pozrite si <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Doplnená chýbajúca podpora mTLS v nastaveniach klienta **1**
* Opravy a vylepšenia

Pozrite si [TLS](/configuration/shared/tls/).

#### 1.12.9

* Opravy a vylepšenia

#### 1.13.0-alpha.16

* V nastaveniach TLS pribudli preferencie kriviek, pripnutie odtlačku SHA-256 verejného kľúča a mTLS **1**
* Opravy a vylepšenia

Pozrite si [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Aktualizácia quic-go na verziu v0.54.0
* Aktualizácia gVisor na verziu v20250811
* Aktualizácia Tailscale na verziu v1.86.5
* Opravy a vylepšenia

#### 1.12.8

* Opravy a vylepšenia

#### 1.13.0-alpha.11

* Opravy a vylepšenia

#### 1.12.5

* Opravy a vylepšenia

#### 1.13.0-alpha.10

* Vylepšená podpora kTLS **1**
* Opravy a vylepšenia

**1**:

kTLS je teraz kompatibilné aj s vlastnými implementáciami TLS s výnimkou uTLS.

#### 1.12.4

* Opravy a vylepšenia

#### 1.12.3

* Opravy a vylepšenia

#### 1.12.2

* Opravy a vylepšenia

#### 1.12.1

* Opravy a vylepšenia

#### 1.12.0

* Prepracované servery DNS **1**
* Pridané voľby prekladača domén**2**
* Do volieb smerovania a nastavení TLS pre odchádzajúce spojenia pribudla podpora fragmentácie TLS a fragmentácie záznamov TLS **3**
* Pridané voľby certifikátov **4**
* Pridaný koncový bod a server DNS pre Tailscale **5**
* Ukončená podpora go1.22 **6**
* Pridaný protokol AnyTLS **7**
* Prechod na implementáciu ECH zo štandardnej knižnice **8**
* Pridané rozpoznávanie protokolu NTP **9**
* Pridaná podpora zástupných znakov v SNI pre prichádzajúce spojenia ShadowTLS **10**
* Vylepšenie `auto_redirect` **11**
* Pridané voľby na riadenie počúvajúcich soketov **12**
* Pridaná služba DERP **13**
* Pridaná služba a server DNS typu Resolved **14**
* Pridaná služba SSM API **15**
* Pridaná podpora adresy spätnej slučky pre TUN **16**
* Zlepšený výkon TUN na platformách Apple **17**
* Aktualizácia quic-go na verziu v0.52.0
* Aktualizácia gVisor na verziu 20250319.0
* Aktualizované informácie o dostupnosti grafických klientov v obchodoch **18**

**1**:

Servery DNS sme prepracovali s cieľom zvýšiť výkon a zlepšiť škálovateľnosť.

Pozrite si [Server DNS](/configuration/dns/server/).

Postup migrácie nájdete v časti [Migrácia na nové formáty serverov DNS](/migration/#migrácia-na-nové-formáty-serverov-dns-migrate-to-new-dns-server-formats).

Podpora starých formátov bude odstránená v sing-box 1.14.0.

**2**:

Staršie pravidlá DNS s položkou `outbound` sú zastarané a možno ich nahradiť novou voľbou `domain_resolver`.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#domain_resolver) a [Smerovanie](/configuration/route/#default_domain_resolver).

Postup migrácie nájdete v časti [Migrácia položiek outbound v pravidlách DNS na prekladač domén](/migration/#migrácia-položiek-pravidiel-dns-outbound-na-prekladač-domén-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Pozrite si [Akciu smerovania](/configuration/route/rule_action/#tls_fragment) a [TLS](/configuration/shared/tls/).

**4**:

Nové voľby certifikátov umožňujú spravovať predvolený zoznam dôveryhodných certifikátov X.509 certifikačných autorít.

Opravili sme chybu v Go, pre ktorú sa dôveryhodné certifikáty Androidu nesprávne načítavali zo systémového zoznamu certifikátov.

Môžete použiť aj zoznam Mozilla Included List alebo pridať vlastné dôveryhodné certifikáty.

Pozrite si [Certifikát](/configuration/certificate/).

**5**:

Pozrite si [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Pre náročnú údržbu sa na zostavenie sing-box 1.12.0 vyžaduje aspoň Go 1.23.

Pre používateľov Windows 7 naďalej zostavujeme binárne súbory pre staršie systémy pomocou Go 1.23 a opráv z [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Nový protokol AnyTLS má podľa autorov potláčať charakteristické znaky prevádzky TLS proxy a prináša nový spôsob multiplexovania.

Pozrite si [Prichádzajúce spojenie AnyTLS](/configuration/inbound/anytls/) a [Odchádzajúce spojenie AnyTLS](/configuration/outbound/anytls/).

**8**:

Pozrite si [TLS](/configuration/shared/tls).

Značka zostavenia `with_ech` už nie je potrebná a bola odstránená.

**9**:

Pozrite si [Rozpoznávanie protokolu](/configuration/route/sniff/).

**10**:

Pozrite si [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Voľba `auto_redirect` teraz rieši problémy s kompatibilitou TUN a sietí typu bridge v Dockeri. Pozrite si [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

V poliach počúvania teraz môžete nastaviť `bind_interface`, `routing_mark` a `reuse_addr`.

Pozrite si [Polia počúvania](/configuration/shared/listen/).

**13**:

Služba DERP je server Tailscale DERP podobný serveru [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Pozrite si [Službu DERP](/configuration/service/derp/).

**14**:

Služba Resolved napodobňuje službu D-Bus systemd-resolved, aby mohla prijímať nastavenia DNS od iných programov (napríklad NetworkManager) a poskytovať preklad názvov cez DNS.

Pozrite si [Službu Resolved](/configuration/service/resolved/) a [Server DNS typu Resolved](/configuration/dns/server/resolved/).

**15**:

Služba SSM API je server s rozhraním REST API na správu serverov Shadowsocks.

Pozrite si [Službu SSM API](/configuration/service/ssm-api/).

**16**:

TUN teraz implementuje StosVPN od SideStore.

Pozrite si [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Na platformách Apple sme výrazne zlepšili výkon prichádzajúceho spojenia TUN, najmä pri použití zásobníka gVisor.

Nasledujúce údaje sme namerali pomocou [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) na MacBooku Pro s čipom M4.

| Verzia | Zásobník | MTU | Odosielanie | Sťahovanie |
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

Naďalej máme problémy s aktualizáciou aplikácií sing-box v App Store a Obchode Play. Kým aplikácie neprepíšeme a znova neodošleme na schválenie, považujeme ich za neobnoviteľné. Po tomto vydaní preto už toto oznámenie nebudeme opakovať, pokiaľ sa neobjavia nové informácie.

### 1.11.15

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.32

* Zlepšený výkon TUN na platformách Apple **1**
* Opravy a vylepšenia

**1**:

Na platformách Apple sme výrazne zlepšili výkon prichádzajúceho spojenia TUN, najmä pri použití zásobníka gVisor.

### 1.11.14

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.24

* Voľby `tls_fragment` a `tls_record_fragment` možno zapnúť súčasne **1**
* Voľby fragmentácie pridané aj do konfigurácie klienta TLS **2**
* Opravy a vylepšenia

**1**:

Určené len na ladenie. Ak fragmentácia záznamov funguje, odporúčame túto voľbu vypnúť.

Pozrite si [Akciu smerovania](/configuration/route/rule_action/#tls_fragment).

**2**:

Pozrite si [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Pridaná podpora adresy spätnej slučky pre TUN **1**
* Pridaná podpora vyrovnávacej pamäte pre ssm-api **2**
* Opravy a vylepšenia

**1**:

TUN teraz implementuje StosVPN od SideStore.

Pozrite si [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Pozrite si [Službu SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Doplnená chýbajúca voľba `home` pre službu DERP **1**
* Opravy a vylepšenia

**1**:

Teraz môžete vybrať, čo sa zobrazí na domovskej stránke DERP, rovnako ako pomocou prepínača `-home` v programe derper.

Pozrite si [DERP](/configuration/service/derp/#home).

### 1.11.13

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.17

* Aktualizácia quic-go na verziu v0.52.0
* Opravy a vylepšenia

#### 1.12.0-beta.15

* Pridaná služba DERP **1**
* Pridaná služba a server DNS typu Resolved **2**
* Pridaná služba SSM API **3**
* Opravy a vylepšenia

**1**:

Služba DERP je server Tailscale DERP podobný serveru [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Pozrite si [Službu DERP](/configuration/service/derp/).

**2**:

Služba Resolved napodobňuje službu D-Bus systemd-resolved, aby mohla prijímať nastavenia DNS od iných programov (napríklad NetworkManager) a poskytovať preklad názvov cez DNS.

Pozrite si [Službu Resolved](/configuration/service/resolved/) a [Server DNS typu Resolved](/configuration/dns/server/resolved/).

**3**:

Služba SSM API je server s rozhraním REST API na správu serverov Shadowsocks.

Pozrite si [Službu SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.13

* Pridané voľby smerovania pre fragmentáciu záznamov TLS **1**
* Doplnená chýbajúca voľba `accept_routes` pre Tailscale **2**
* Opravy a vylepšenia

**1**:

Pozrite si [Akciu smerovania](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Pozrite si [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Pridané voľby na riadenie počúvajúcich soketov **1**
* Opravy a vylepšenia

**1**:

V poliach počúvania teraz môžete nastaviť `bind_interface`, `routing_mark` a `reuse_addr`.

Pozrite si [Polia počúvania](/configuration/shared/listen/).

### 1.11.10

* Odchádzajúce spojenie `block` už nie je označené ako zastarané **1**
* Opravy a vylepšenia

**1**:

Keďže zatiaľ nemáme náhradu za používanie odchádzajúceho spojenia `block` v selektoroch, rozhodli sme sa dočasne zrušiť označenie odchádzajúceho spojenia `block` ako zastaraného, kým nebude dostupná náhrada.

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.9

* Aktualizácia quic-go na verziu v0.51.0
* Opravy a vylepšenia

### 1.11.9

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.5

* Opravy a vylepšenia

### 1.11.8

* Vylepšenie `auto_redirect` **1**
* Opravy a vylepšenia

**1**:

Voľba `auto_redirect` teraz rieši problémy s kompatibilitou TUN a sietí typu bridge v Dockeri. Pozrite si [TUN](/configuration/inbound/tun/#auto_redirect).

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.3

* Opravy a vylepšenia

### 1.11.7

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-beta.1

* Opravy a vylepšenia

**1**:

Voľba `auto_redirect` teraz rieši problémy s kompatibilitou TUN a sietí typu bridge v Dockeri. Pozrite si [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-alpha.19

* Aktualizácia gVisor na verziu 20250319.0
* Opravy a vylepšenia

#### 1.12.0-alpha.18

* Pridaná podpora zástupných znakov v SNI pre prichádzajúce spojenia ShadowTLS **1**
* Opravy a vylepšenia

**1**:

Pozrite si [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Pridané rozpoznávanie protokolu NTP **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Rozpoznávanie protokolu](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Upravené správanie `domain_resolver` **1**
* Opravy a vylepšenia

**1**:

Ak je nakonfigurovaný iba jeden server DNS, nastavenie `route.default_domain_resolver` alebo `outbound.domain_resolver` je teraz voliteľné.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Opravy a vylepšenia

_Dočasne nemôžeme aktualizovať aplikácie sing-box v App Store, pretože kontrolór sa mylne domnieval, že sme porušili pravidlá (používateľov TestFlight sa to netýka)._

#### 1.12.0-alpha.13

* Server DNS typu `predefined` presunutý medzi akcie pravidiel DNS **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Akciu pravidla DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Opravy a vylepšenia

#### 1.12.0-alpha.11

* Opravy a vylepšenia

#### 1.12.0-alpha.10

* Pridaný protokol AnyTLS **1**
* Vylepšená akcia smerovania `resolve` **2**
* Prechod na implementáciu ECH zo štandardnej knižnice **3**
* Opravy a vylepšenia

**1**:

Nový protokol AnyTLS má podľa autorov potláčať charakteristické znaky prevádzky TLS proxy a prináša nový spôsob multiplexovania.

Pozrite si [Prichádzajúce spojenie AnyTLS](/configuration/inbound/anytls/) a [Odchádzajúce spojenie AnyTLS](/configuration/outbound/anytls/).

**2**:

Akcia smerovania `resolve` teraz prijíma `disable_cache` a ďalšie voľby rovnako ako akcie smerovania DNS. Pozrite si [Akciu smerovania](/configuration/route/rule_action).

**3**:

Pozrite si [TLS](/configuration/shared/tls).

Značka zostavenia `with_ech` už nie je potrebná a bola odstránená.

#### 1.12.0-alpha.7

* Pridaný server DNS pre Tailscale **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Pridaný koncový bod Tailscale **1**
* Ukončená podpora go1.22 **2**
* Opravy a vylepšenia

**1**:

Pozrite si [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Pre náročnú údržbu sa na zostavenie sing-box 1.12.0 vyžaduje aspoň Go 1.23.

Pre používateľov Windows 7 naďalej zostavujeme binárne súbory pre staršie systémy pomocou Go 1.23 a opráv z [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Opravy a vylepšenia

_Táto verzia nahrádza verziu 1.11.2, pretože pre chybu v procese priebežnej integrácie boli vydané nesprávne binárne súbory._

#### 1.12.0-alpha.5

* Opravy a vylepšenia

### 1.11.1

* Opravy a vylepšenia

#### 1.12.0-alpha.2

* Aktualizácia quic-go na verziu v0.49.0
* Opravy a vylepšenia

#### 1.12.0-alpha.1

* Prepracované servery DNS **1**
* Pridané voľby prekladača domén**2**
* Pridané voľby smerovania pre fragmentáciu TLS **3**
* Pridané voľby certifikátov **4**

**1**:

Servery DNS sme prepracovali s cieľom zvýšiť výkon a zlepšiť škálovateľnosť.

Pozrite si [Server DNS](/configuration/dns/server/).

Postup migrácie nájdete v časti [Migrácia na nové formáty serverov DNS](/migration/#migrácia-na-nové-formáty-serverov-dns-migrate-to-new-dns-server-formats).

Podpora starých formátov bude odstránená v sing-box 1.14.0.

**2**:

Staršie pravidlá DNS s položkou `outbound` sú zastarané a možno ich nahradiť novou voľbou `domain_resolver`.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#domain_resolver) a [Smerovanie](/configuration/route/#default_domain_resolver).

Postup migrácie nájdete v časti [Migrácia položiek outbound v pravidlách DNS na prekladač domén](/migration/#migrácia-položiek-pravidiel-dns-outbound-na-prekladač-domén-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Nové voľby smerovania pre fragmentáciu TLS umožňujú rozdeliť úvodnú výmenu správ TLS na fragmenty s cieľom obísť firewall.

Táto funkcia je určená na obchádzanie jednoduchých firewallov založených na **porovnávaní nešifrovaného obsahu paketov**. Nemala by sa používať na obchádzanie skutočnej cenzúry.

Keďže funkcia nebola navrhnutá s ohľadom na výkon, používajte ju len pre názvy serverov, o ktorých viete, že sú blokované. Nezapínajte ju pre všetky spojenia.

Pozrite si [Akciu smerovania](/configuration/route/rule_action/#tls_fragment).

**4**:

Nové voľby certifikátov umožňujú spravovať predvolený zoznam dôveryhodných certifikátov X.509 certifikačných autorít.

Opravili sme chybu v Go, pre ktorú sa dôveryhodné certifikáty Androidu nesprávne načítavali zo systémového zoznamu certifikátov.

Môžete použiť aj zoznam Mozilla Included List alebo pridať vlastné dôveryhodné certifikáty.

Pozrite si [Certifikát](/configuration/certificate/).

### 1.11.0

Dôležité zmeny od verzie 1.10

* Predstavujeme akcie pravidiel **1**
* Zlepšená kompatibilita TUN **3**
* Voľby smerovania začlenené do akcií smerovania **4**
* Pridané položky pravidiel `network_type`, `network_is_expensive` a `network_is_constrainted` **5**
* Pridané nadväzovanie spojení cez viacero sietí **6**
* Pridaná voľba DNS `cache_capacity` **7**
* Pridané voľby smerovania `override_address` a `override_port` **8**
* Odchádzajúce spojenie WireGuard rozšírené na koncový bod **9**
* Pridaná podpora UDP GSO pre WireGuard
* GSO sa teraz prispôsobuje automaticky **10**
* Pridaná voľba smerovania pre časový limit UDP **11**
* Pridané ďalšie voľby maskovania pre Hysteria2 **12**
* Pridaný príkaz `rule-set merge`
* Pridaná podpora striedania portov pre Hysteria2 **13**
* Upravené správanie voľby `ignore_client_bandwidth` v Hysteria2 **14**

**1**:

Nové akcie pravidiel nahrádzajú staršie polia prichádzajúcich spojení a polia špeciálnych odchádzajúcich spojení. Možno ich použiť na predbežné vyhodnocovanie pravidiel **2**.

Pozrite si [Pravidlo](/configuration/route/rule/), [Akciu pravidla](/configuration/route/rule_action/), [Pravidlo DNS](/configuration/dns/rule/) a [Akciu pravidla DNS](/configuration/dns/rule_action/).

Postup migrácie nájdete v častiach [Migrácia starších špeciálnych odchádzajúcich spojení na akcie pravidiel](/migration/#migrácia-starších-špeciálnych-odchádzajúcich-spojení-na-akcie-pravidiel-migrate-legacy-special-outbounds-to-rule-actions), [Migrácia starších polí prichádzajúcich spojení na akcie pravidiel](/migration/#migrácia-starších-polí-prichádzajúcich-spojení-na-akcie-pravidiel-migrate-legacy-inbound-fields-to-rule-actions) a [Migrácia starších volieb smerovania DNS na akcie pravidiel](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Funguje podobne ako predbežné vyhodnocovanie pravidiel v Surge.

Nové akcie pravidiel umožňujú odmietnuť spojenie ešte pred jeho nadviazaním pomocou TCP RST (pri spojeniach TCP) alebo správy ICMP o nedostupnosti portu (pri paketoch UDP). Zlepšuje sa tým kompatibilita TUN.

Pozrite si [Akciu pravidla](/configuration/route/rule_action/).

**3**:

Ak je zapnutý zásobník TUN `gvisor` a nadviazanie odchádzajúceho spojenia zlyhá, prichádzajúce spojenie sa nemusí nadviazať ani vtedy, keď požiadavka prejde smerovaním. Ako odpoveď sa odošle TCP RST.

**4**:

Voľby smerovania v akciách smerovania DNS sa už nebudú považovať za zastarané. Pozrite si [Akciu smerovania DNS](/configuration/dns/rule_action/).

V akcii smerovania teraz možno nastaviť aj `udp_disable_domain_unmapping` a `udp_connect`. Pozrite si [Akciu smerovania](/configuration/route/rule_action/).

**5**:

V grafických klientoch môžete pomocou nových položiek pravidiel smerovania rozlišovať typ siete (Wi-Fi, mobilná sieť a podobne) a zisťovať, či je sieť spoplatnená a či je zapnutý režim šetrenia dát.

Pozrite si [Pravidlo smerovania](/configuration/route/rule/), [Pravidlo smerovania DNS](/configuration/dns/rule/) a [Pravidlo bez hlavičky](/configuration/rule-set/headless-rule/).

**6**:

Funguje podobne ako stratégia v Surge.

Nové voľby umožňujú pripojiť sa cez viacero sieťových rozhraní, uprednostniť určitý typ rozhrania alebo ho používať výlučne a nastaviť časový limit pre prechod na iné rozhrania.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#network_strategy), [Akciu pravidla](/configuration/route/rule_action/#network_strategy) a [Smerovanie](/configuration/route/#default_network_strategy).

**7**:

Pozrite si [DNS](/configuration/dns/#cache_capacity).

**8**:

Pozrite si [Akciu pravidla](/configuration/route/rule_action/#override_address) a [Migráciu polí prepísania cieľa na voľby smerovania](/migration/#migrácia-polí-prepísania-cieľa-na-voľby-smerovania-migrate-destination-override-fields-to-route-options).

**9**:

Nový koncový bod WireGuard spája funkcie prichádzajúcich a odchádzajúcich spojení. Staré odchádzajúce spojenie bude odstránené v sing-box 1.13.0.

Pozrite si [Koncový bod](/configuration/endpoint/), [Koncový bod WireGuard](/configuration/endpoint/wireguard/) a [Migráciu polí odchádzajúceho spojenia WireGuard na voľby smerovania](/migration/#migrácia-odchádzajúceho-spojenia-wireguard-na-koncový-bod-migrate-wireguard-outbound-to-endpoint).

**10**:

Pri odchádzajúcom spojení a koncovom bode WireGuard sa GSO zapne automaticky, ak je dostupné. Pozrite si [Odchádzajúce spojenie WireGuard](/configuration/outbound/wireguard/#gso).

Podpora GSO pre TUN bola odstránená. Pozrite si [Zoznam zastaraných funkcií](/deprecated/#voľba-gso-v-tun-gso-option-in-tun).

**11**:

Pozrite si [Akciu pravidla](/configuration/route/rule_action/#udp_timeout).

**12**:

Pozrite si [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Pozrite si [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Ak sú nastavené `up_mbps` a `down_mbps`, voľba `ignore_client_bandwidth` naopak zabráni klientom používať riadenie zahltenia BBR.

### 1.10.7

* Opravy a vylepšenia

#### 1.11.0-beta.20

* Upravené správanie voľby `ignore_client_bandwidth` v Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Ak sú nastavené `up_mbps` a `down_mbps`, voľba `ignore_client_bandwidth` naopak zabráni klientom používať riadenie zahltenia BBR.

Pozrite si [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Pridaná podpora striedania portov pre Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Pridaná možnosť pridať do trás sady zahrnutých alebo vylúčených adries **1**
* Opravy a vylepšenia

**1**:

Ak nie je zapnutá voľba `auto_redirect`, do trás TUN sa priamo pridá `route[_exclude]_address_set` (zodpovedá `route[_exclude]_address`).

Upozorňujeme, že táto funkcia **nefunguje v grafickom klientovi pre Android**, pretože služba VpnService v Androide nedokáže spracovať veľké množstvo trás (DeadSystemException). Vo všetkých klientoch pre príkazový riadok a na platformách Apple funguje bez problémov.

Pozrite si [route_address_set](/configuration/inbound/tun/#route_address_set) a [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Pridaný príkaz `rule-set merge`
* Opravy a vylepšenia

#### 1.11.0-beta.3

* Pridané ďalšie voľby maskovania pre Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Aktualizácia quic-go na verziu v0.48.2
* Opravy a vylepšenia

#### 1.11.0-alpha.22

* Pridaná voľba smerovania pre časový limit UDP **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Akciu pravidla](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Pridaná podpora UDP GSO pre WireGuard
* GSO sa teraz prispôsobuje automaticky **1**

**1**:

Pri odchádzajúcom spojení a koncovom bode WireGuard sa GSO zapne automaticky, ak je dostupné. Pozrite si [Odchádzajúce spojenie WireGuard](/configuration/outbound/wireguard/#gso).

Podpora GSO pre TUN bola odstránená. Pozrite si [Zoznam zastaraných funkcií](/deprecated/#voľba-gso-v-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Odchádzajúce spojenie WireGuard rozšírené na koncový bod **1**
* Opravy a vylepšenia

**1**:

Nový koncový bod WireGuard spája funkcie prichádzajúcich a odchádzajúcich spojení. Staré odchádzajúce spojenie bude odstránené v sing-box 1.13.0.

Pozrite si [Koncový bod](/configuration/endpoint/), [Koncový bod WireGuard](/configuration/endpoint/wireguard/) a [Migráciu polí odchádzajúceho spojenia WireGuard na voľby smerovania](/migration/#migrácia-odchádzajúceho-spojenia-wireguard-na-koncový-bod-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Pridané upozornenia na zastarané funkcie
* Opravené sprostredkovanie spojení WebSocket v prichádzajúcich spojeniach HTTP a mixed
* Opravy a vylepšenia

#### 1.11.0-alpha.18

* Opravy a vylepšenia

#### 1.11.0-alpha.16

* Pridaná voľba DNS `cache_capacity` **1**
* Pridané voľby smerovania `override_address` a `override_port` **2**
* Opravy a vylepšenia

**1**:

Pozrite si [DNS](/configuration/dns/#cache_capacity).

**2**:

Pozrite si [Akciu pravidla](/configuration/route/rule_action/#override_address) a [Migráciu polí prepísania cieľa na voľby smerovania](/migration/#migrácia-polí-prepísania-cieľa-na-voľby-smerovania-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Vylepšené nadväzovanie spojení cez viacero sietí **1**
* Opravy a vylepšenia

**1**:

Nové voľby umožňujú pružne nastaviť stratégiu výberu siete.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#network_strategy), [Akciu pravidla](/configuration/route/rule_action/#network_strategy) a [Smerovanie](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Pridané nadväzovanie spojení cez viacero sietí **1**
* Opravy a vylepšenia

**1**:

Funguje podobne ako stratégia v Surge.

Nové voľby umožňujú pripojiť sa cez viacero sieťových rozhraní, uprednostniť určitý typ rozhrania alebo ho používať výlučne a nastaviť časový limit pre prechod na iné rozhrania.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial/#network_strategy), [Akciu pravidla](/configuration/route/rule_action/#network_strategy) a [Smerovanie](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Opravy a vylepšenia

#### 1.11.0-alpha.12

* Voľby smerovania začlenené do akcií smerovania **1**
* Pridané položky pravidiel `network_type`, `network_is_expensive` a `network_is_constrainted` **2**
* Opravy a vylepšenia

**1**:

Voľby smerovania v akciách smerovania DNS sa už nebudú považovať za zastarané. Pozrite si [Akciu smerovania DNS](/configuration/dns/rule_action/).

V akcii smerovania teraz možno nastaviť aj `udp_disable_domain_unmapping` a `udp_connect`. Pozrite si [Akciu smerovania](/configuration/route/rule_action/).

**2**:

V grafických klientoch môžete pomocou nových položiek pravidiel smerovania rozlišovať typ siete (Wi-Fi, mobilná sieť a podobne) a zisťovať, či je sieť spoplatnená a či je zapnutý režim šetrenia dát.

Pozrite si [Pravidlo smerovania](/configuration/route/rule/), [Pravidlo smerovania DNS](/configuration/dns/rule/) a [Pravidlo bez hlavičky](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Zlepšená kompatibilita TUN **1**
* Opravy a vylepšenia

**1**:

Ak je zapnutý zásobník TUN `gvisor` a nadviazanie odchádzajúceho spojenia zlyhá, prichádzajúce spojenie sa nemusí nadviazať ani vtedy, keď požiadavka prejde smerovaním. Ako odpoveď sa odošle TCP RST.

#### 1.11.0-alpha.7

* Predstavujeme akcie pravidiel **1**

**1**:

Nové akcie pravidiel nahrádzajú staršie polia prichádzajúcich spojení a polia špeciálnych odchádzajúcich spojení. Možno ich použiť na predbežné vyhodnocovanie pravidiel **2**.

Pozrite si [Pravidlo](/configuration/route/rule/), [Akciu pravidla](/configuration/route/rule_action/), [Pravidlo DNS](/configuration/dns/rule/) a [Akciu pravidla DNS](/configuration/dns/rule_action/).

Postup migrácie nájdete v častiach [Migrácia starších špeciálnych odchádzajúcich spojení na akcie pravidiel](/migration/#migrácia-starších-špeciálnych-odchádzajúcich-spojení-na-akcie-pravidiel-migrate-legacy-special-outbounds-to-rule-actions), [Migrácia starších polí prichádzajúcich spojení na akcie pravidiel](/migration/#migrácia-starších-polí-prichádzajúcich-spojení-na-akcie-pravidiel-migrate-legacy-inbound-fields-to-rule-actions) a [Migrácia starších volieb smerovania DNS na akcie pravidiel](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Funguje podobne ako predbežné vyhodnocovanie pravidiel v Surge.

Nové akcie pravidiel umožňujú odmietnuť spojenie ešte pred jeho nadviazaním pomocou TCP RST (pri spojeniach TCP) alebo správy ICMP o nedostupnosti portu (pri paketoch UDP). Zlepšuje sa tým kompatibilita TUN.

Pozrite si [Akciu pravidla](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Aktualizácia quic-go na verziu v0.48.1
* Opravené nastavenie brány pre TUN
* Opravy a vylepšenia

#### 1.11.0-alpha.2

* Pridané upozornenia na používanie zastaraných funkcií
* Opravy a vylepšenia

#### 1.11.0-alpha.1

* Aktualizácia quic-go na verziu v0.48.0
* Opravy a vylepšenia

### 1.10.1

* Opravy a vylepšenia

### 1.10.0

Dôležité zmeny od verzie 1.9

* Predstavujeme automatické presmerovanie **1**
* Pridaná podpora AdGuard DNS Filter **2**
* Zlúčené polia adries TUN **3**
* Pridané možnosti prispôsobenia `auto-route` a `auto-redirect` **4**
* Ukončená podpora go1.18 a go1.19 **5**
* Pridaná podpora čiarky za poslednou položkou v konfigurácii JSON
* Vylepšené rozpoznávanie protokolov **6**
* Pridaný nový typ sady pravidiel `inline` **7**
* Pridané voľby riadenia prístupu pre Clash API **8**
* Pridaná položka `rule_set_ip_cidr_accept_empty` pre pravidlá filtrovania adries DNS **9**
* Pridaná podpora automatického opätovného načítania lokálnej sady pravidiel
* Upravené používanie fsnotify **10**
* Pridaná podpora adries IP pre príkaz `rule-set match`
* Pridaný príkaz `rule-set decompile`
* Pridaná položka pravidla `process_path_regex`
* Aktualizácia uTLS na verziu v1.6.7 **11**
* Optimalizované využitie pamäte sadami pravidiel **12**

**1**:

Nová funkcia automatického presmerovania umožňuje rozhraniu TUN automaticky nastaviť presmerovanie spojení na zvýšenie výkonu proxy.

Pri zapnutom automatickom presmerovaní umožňujú nové voľby sád adries pre smerovanie automaticky nastaviť vo firewalle pravidlá pre cieľové adresy IP v zápise CIDR zo zadanej sady pravidiel.

Prevádzka do uvedených alebo neuvedených cieľov obíde trasy sing-box, čím sa zvýši výkon (napríklad sa na smerovači zachová hardvérová akcelerácia priamej prevádzky).

Pozrite si [TUN](/configuration/inbound/tun).

**2**:

Nová funkcia umožňuje používať zoznamy AdGuard DNS Filter v sing-box aj bez AdGuard Home.

Pozrite si [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Pozrite si [Migráciu](/migration/#zlúčenie-polí-adries-tun-tun-address-fields-are-merged).

**4**:

Pozrite si [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) a [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Pre náročnú údržbu sa na zostavenie sing-box 1.10.0 vyžaduje aspoň Go 1.20.

**6**:

Pribudlo rozpoznávanie protokolov BitTorrent, DTLS, RDP a SSH.

Pri rozpoznávaní QUIC teraz dokáže sing-box správne získať názov servera z požiadaviek prehliadača Chromium a identifikovať bežných klientov QUIC vrátane prehliadačov Chromium, Safari a Firefox a knižnice quic-go (vrátane uquic vydávajúceho sa za Chrome).

**7**:

Nový typ [sady pravidiel](/configuration/rule-set/) inline (zároveň nový predvolený typ) umožňuje zapisovať pravidlá bez hlavičky priamo bez vytvárania súboru sady pravidiel.

**8**:

Nové voľby riadenia prístupu umožňujú povoliť ovládacím panelom Clash prístup k rozhraniu Clash API v lokálnej sieti. Môžete tiež ručne obmedziť prístup k rozhraniu API len na vybrané webové stránky.

Pozrite si [Clash API](/configuration/experimental/clash-api/).

**9**:

Pozrite si [Pravidlo DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box teraz správne používa fsnotify a neprestane sledovať cieľový súbor, ak sa odstráni alebo znova vytvorí premenovaním (napríklad pomocou `mv`).

Týka sa to všetkých volieb ciest s podporou opätovného načítania vrátane `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` a `rule_set.path`.

**11**:

Niektoré staršie odtlačky prehliadača Chrome boli odstránené. Namiesto nich sa použije odtlačok chrome. Pozrite si [utls](/configuration/shared/tls#utls).

**12**:

Pozrite si [Zdrojový formát](/configuration/rule-set/source-format/#version).

### 1.9.7

* Opravy a vylepšenia

#### 1.10.0-beta.11

* Aktualizácia uTLS na verziu v1.6.7 **1**

**1**:

Niektoré staršie odtlačky prehliadača Chrome boli odstránené. Namiesto nich sa použije odtlačok chrome. Pozrite si [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Pridaná položka pravidla `process_path_regex`
* Opravy a vylepšenia

_Samostatné verzie sing-box pre macOS (>=1.9.5/<1.10.0-beta.11) teraz zlyhávajú bez hlásenia chyby. Na ich spustenie treba systémovému rozšíreniu ručne udeliť oprávnenie **Úplný prístup k disku**, pravdepodobne v dôsledku zmeny bezpečnostných pravidiel spoločnosti Apple. V budúcich verziách na to používateľov upozorníme._

### 1.9.6

* Opravy a vylepšenia

### 1.9.5

* Aktualizácia quic-go na verziu v0.47.0
* Opravená chyba, pri ktorej sa pri priamom nadväzovaní spojenia nepreložil názov domény
* Pri načítaní prázdnej vyrovnávacej pamäte DNS sa teraz správne vráti chyba
* Opravené zostavenie pomocou go1.23
* Opravené rozpoznávanie protokolu v dátovom prúde
* Opravené nesprávne presmerovanie v clash-api
* Opravený únik kanálov udalostí WireGuard
* Opravená strata časových limitov čítania pri spojeniach vo vyrovnávacej pamäti
* Opravený výber odpojeného rozhrania ako predvoleného vo Windows
* Aktualizované identifikátory balíkov aplikácií klientov pre platformy Apple **1**

**1**:

Pozrite si [Migráciu](/migration/#zmeny-bundle-identifier-v-klientoch-pre-platformy-apple-bundle-identifier-updates-in-apple-platform-clients).

Naďalej pracujeme na návrate všetkých aplikácií sing-box do App Store. Malo by sa to podariť do týždňa (SFI je už dostupný v App Store a ostatné aplikácie cez TestFlight).

#### 1.10.0-beta.8

* Opravy a vylepšenia

_S pomocou jedného z používateľov internetu pracujeme na návrate aplikácií sing-box do App Store. Malo by sa to podariť do mesiaca (TestFlight je už dostupný)._

#### 1.10.0-beta.7

* Aktualizácia quic-go na verziu v0.47.0
* Opravy a vylepšenia

#### 1.10.0-beta.6

* Pridané rozpoznávanie protokolu RDP
* Opravy a vylepšenia

#### 1.10.0-beta.5

* Pridaná podpora PNA pre [Clash API](/configuration/experimental/clash-api/)
* Opravy a vylepšenia

#### 1.10.0-beta.3

* Pridané rozpoznávanie protokolu SSH
* Opravy a vylepšenia

#### 1.10.0-beta.2

* Zostavené pomocou go1.23
* Opravy a vylepšenia

### 1.9.4

* Aktualizácia quic-go na verziu v0.46.0
* Aktualizované riadenie zahltenia BBR v Hysteria2
* Filtrovanie ipv4hint a ipv6hint v záznamoch HTTPS podľa doménovej stratégie
* Opravený pád v Androide pri používaní pravidiel pre procesy
* Opravená chyba, pri ktorej pravidlá filtrovania adries prijímali aj dopyty na iné údaje ako adresy IP
* Opravený server UDP pre prichádzajúce spojenia Shadowsocks AEAD s viacerými používateľmi
* Opravený predvolený zoznam protokolov na vyjednávanie pre transport V2Ray QUIC
* Opravená predvolená koncová hodnota vo voľbách rozsahu portov
* Opravená opätovná inicializácia transportov V2Ray
* Opravený pád pri generovaní duplicitných kľúčov pre `domain_suffix` v sade pravidiel
* Opravený únik spojení UDP pri rozpoznávaní protokolu
* Opravy a vylepšenia

_Pre problémy s naším vývojárskym účtom Apple momentálne nemožno sťahovať ani aktualizovať aplikácie sing-box na platformách Apple. Ak nám vaša spoločnosť alebo organizácia môže pomôcť s návratom do App Store, [kontaktujte nás](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Aktualizácia quic-go na verziu v0.46.0
* Opravy a vylepšenia

#### 1.10.0-alpha.25

* Pridaná podpora AdGuard DNS Filter **1**

**1**:

Nová funkcia umožňuje používať zoznamy AdGuard DNS Filter v sing-box aj bez AdGuard Home.

Pozrite si [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Pridaná podpora prehliadača Chromium pri rozpoznávaní QUIC
* Pridaná detekcia typu klienta pri rozpoznávaní QUIC **1**
* Opravy a vylepšenia

**1**:

Pri rozpoznávaní QUIC teraz dokáže sing-box správne získať názov servera z požiadaviek prehliadača Chromium a identifikovať bežných klientov QUIC vrátane prehliadačov Chromium, Safari a Firefox a knižnice quic-go (vrátane uquic vydávajúceho sa za Chrome).

Pozrite si [Rozpoznávanie protokolu](/configuration/route/sniff/) a [Pravidlo smerovania](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimalizované využitie pamäte sadami pravidiel **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Zdrojový formát](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Pridané rozpoznávanie protokolu DTLS
* Opravy a vylepšenia

#### 1.10.0-alpha.19

* Pridaný príkaz `rule-set decompile`
* Pridaná podpora adries IP pre príkaz `rule-set match`
* Opravy a vylepšenia

#### 1.10.0-alpha.18

* Pridaný nový typ sady pravidiel `inline` **1**
* Pridaná podpora automatického opätovného načítania lokálnej sady pravidiel
* Upravené používanie fsnotify **2**
* Opravy a vylepšenia

**1**:

Nový typ [sady pravidiel](/configuration/rule-set/) inline (zároveň nový predvolený typ) umožňuje zapisovať pravidlá bez hlavičky priamo bez vytvárania súboru sady pravidiel.

**2**:

sing-box teraz správne používa fsnotify a neprestane sledovať cieľový súbor, ak sa odstráni alebo znova vytvorí premenovaním (napríklad pomocou `mv`).

Týka sa to všetkých volieb ciest s podporou opätovného načítania vrátane `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` a `rule_set.path`.

#### 1.10.0-alpha.17

* Niekoľko chaotických zmien **1**
* Premenované položky pravidiel `rule_set_ipcidr_match_source` **2**
* Pridaná položka `rule_set_ip_cidr_accept_empty` pre pravidlá filtrovania adries DNS **3**
* Aktualizácia quic-go na verziu v0.45.1
* Opravy a vylepšenia

**1**:

Niektoré funkcie nemusia fungovať. Hláste nám všetky problémy s touto verziou.

**2**:

Položky `rule_set_ipcidr_match_source` v pravidlách smerovania a DNS boli premenované na `rule_set_ip_cidr_match_source`. Starý názov bude odstránený v sing-box 1.11.0.

**3**:

Pozrite si [Pravidlo DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Pridané možnosti prispôsobenia `auto-route` a `auto-redirect` **1**
* Opravy a vylepšenia

**1**:

Pozrite si [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) a [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Zlúčené polia adries TUN **1**
* Pridaná podpora sád adries trás pre automatické presmerovanie **2**

**1**:

Pozrite si [Migráciu](/migration/#zlúčenie-polí-adries-tun-tun-address-fields-are-merged).

**2**:

Nová funkcia umožní automaticky nastaviť vo firewalle pravidlá pre cieľové adresy IP v zápise CIDR zo zadaných sád pravidiel.

Prevádzka do uvedených alebo neuvedených cieľov obíde trasy sing-box, čím sa zvýši výkon (napríklad sa na smerovači zachová hardvérová akcelerácia priamej prevádzky).

Pozrite si [route_address_set](/configuration/inbound/tun/#route_address_set) a [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Opravené nesprávne nastavenie reťazca forward v nftables pri automatickom presmerovaní
* Opravy a vylepšenia

### 1.9.3

* Opravy a vylepšenia

#### 1.10.0-alpha.10

* Opravy a vylepšenia

### 1.9.2

* Opravy a vylepšenia

#### 1.10.0-alpha.8

* Ukončená podpora go1.18 a go1.19 **1**
* Aktualizácia quic-go na verziu v0.45.0
* Aktualizované riadenie zahltenia BBR v Hysteria2
* Opravy a vylepšenia

**1**:

Pre náročnú údržbu sa na zostavenie sing-box 1.10.0 vyžaduje aspoň Go 1.20.

### 1.9.1

* Opravy a vylepšenia

#### 1.10.0-alpha.7

* Opravy a vylepšenia

#### 1.10.0-alpha.5

* Vylepšené automatické presmerovanie **1**

**1**:

Pribudla podpora nftables a zachytávania dopytov DNS.

Prichádzajúce spojenia TUN s voľbami `auto_route` a `auto_redirect` teraz na smerovačoch fungujú podľa očakávania **bez ďalšieho zásahu**.

#### 1.10.0-alpha.4

* Opravené automatické presmerovanie **1**
* Vylepšené automatické smerovanie v Linuxe **2**

**1**:

Prichádzajúce spojenia TUN s voľbami `auto_route` a `auto_redirect` teraz na smerovačoch fungujú podľa očakávania.

**2**:

Prichádzajúce spojenia TUN s voľbami `auto_route` a `strict_route` teraz na smerovačoch a serveroch fungujú podľa očakávania. Treba však upraviť spôsob používania voľby [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Automatické presmerovanie presunuté do TUN **1**
* Opravy a vylepšenia

**1**:

Pribudla podpora Linuxu.

Pozrite si [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Pridaná podpora čiarky za poslednou položkou v konfigurácii JSON
* Pridané jednoduché automatické presmerovanie pre Android **1**
* Pridané rozpoznávanie protokolu BitTorrent **2**

**1**:

Táto funkcia umožňuje používať prichádzajúce spojenie redirect v klientovi sing-box pre Android a automaticky nastavuje presmerovanie TCP cez IPv4 pomocou su.

Možno to trochu uľaví ľuďom s obsedantno-kompulzívnou poruchou, ktorí sú presvedčení, že presmerovanie dokáže oproti systémovému HTTP proxy výrazne šetriť energiu.

Pozrite si [Redirect](/configuration/inbound/redirect/).

**2**:

Pozrite si [Rozpoznávanie protokolu](/configuration/route/sniff/).

### 1.9.0

* Opravy a vylepšenia

Dôležité zmeny od verzie 1.8

* Upravené správanie `domain_suffix` **1**
* Aktualizovaný formát `process_path` vo Windows **2**
* Pridané položky pravidiel DNS na filtrovanie adries **3**
* Pridaná podpora volieb DNS `client-subnet` **4**
* Pridaná podpora ukladania odmietnutých odpovedí DNS do vyrovnávacej pamäte **5**
* Pridané voľby `bypass_domain` a `search_domain` pre systémový HTTP proxy **6**
* Doplnená chýbajúca položka `rule_set_ipcidr_match_source` v pravidlách DNS **7**
* Pridaná obsluha udalostí napájania vo Windows
* Pri vypnutej voľbe `dns.independent_cache` je vyrovnávacia pamäť pre transport DNS typu fake-ip vždy vypnutá
* Vylepšené skracovanie odpovedí DNS
* Aktualizovaný protokol Hysteria
* Aktualizácia quic-go na verziu v0.43.1
* Aktualizácia gVisor na verziu 20240422.0
* Zmiernenie účinkov útokov TunnelVision **8**

**1**:

Pozrite si [Migráciu](/migration/#zmena-správania-domain_suffix-domain_suffix-behavior-update).

**2**:

Pozrite si [Migráciu](/migration/#zmena-formátu-process_path-vo-windows-process_path-format-update-on-windows).

**3**:

Nová funkcia DNS umožňuje presnejšie obchádzať proxy pri prístupe na čínske webové stránky pomocou **únikov dopytov DNS**. Pri tejto metóde nepoužívajte nešifrované lokálne DNS.

Pozrite si [Staršie polia filtra adries](/configuration/dns/rule#staršie-polia-filtrovania-adries-legacy-address-filter-fields).

Aktualizovaný [príklad konfigurácie klienta](/manual/proxy/client#obchádzanie-prevádzky-pre-používateľov-z-číny-traffic-bypass-usage-for-chinese-users).

**4**:

Pozrite si [DNS](/configuration/dns), [Server DNS](/configuration/dns/server) a [Pravidlá DNS](/configuration/dns/rule).

Keďže vďaka tejto funkcii už v situácii opísanej vo verzii `alpha.1` nedochádza k úniku dopytov DNS, aktualizovali sme [príklad konfigurácie klienta](/manual/proxy/client#obchádzanie-prevádzky-pre-používateľov-z-číny-traffic-bypass-usage-for-chinese-users).

**5**:

Nová funkcia umožňuje uchovávať výsledky kontroly [starších polí filtra adries](/configuration/dns/rule/#staršie-polia-filtrovania-adries-legacy-address-filter-fields) vo vyrovnávacej pamäti až do uplynutia ich platnosti.

**6**:

Pozrite si prichádzajúce spojenie [TUN](/configuration/inbound/tun).

**7**:

Pozrite si [Pravidlo DNS](/configuration/dns/rule/).

**8**:

Pozrite si [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Opravy a vylepšenia

#### 1.9.0-rc.20

* Pri automatickom smerovaní v Linuxe má prednosť `*_route_address`
* Opravené `*_route_address` pri automatickom smerovaní v systéme Darwin

#### 1.8.14

* Opravený pád v Hysteria2
* Opravy a vylepšenia

#### 1.9.0-rc.18

* Pridaná podpora vlastnej predpony v nastaveniach podsiete klienta EDNS0
* Opravený pád Hysteria2
* Opravené poškodenie údajov `store_rdrc`
* Aktualizácia quic-go na verziu v0.43.1
* Opravy a vylepšenia

#### 1.9.0-rc.16

* Zmiernenie účinkov útokov TunnelVision **1**
* Opravy a vylepšenia

**1**:

Pozrite si [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Opravy a vylepšenia

#### 1.8.13

* Opravené mapovanie fake-ip
* Opravy a vylepšenia

#### 1.9.0-rc.14

* Opravy a vylepšenia

#### 1.9.0-rc.13

* Aktualizovaný protokol Hysteria
* Aktualizácia quic-go na verziu v0.43.0
* Aktualizácia gVisor na verziu 20240422.0
* Opravy a vylepšenia

#### 1.8.12

* Teraz máme oficiálne repozitáre APT a DNF **1**
* Opravená hodnota MTU paketov pre protokoly založené na QUIC
* Opravy a vylepšenia

**1**:

Zahŕňajú stabilné aj beta verzie. Pozrite si <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Opravy a vylepšenia

#### 1.8.11

* Opravy a vylepšenia

#### 1.8.10

* Opravy a vylepšenia

#### 1.9.0-beta.17

* Aktualizácia `quic-go` na verziu v0.42.0
* Opravy a vylepšenia

#### 1.9.0-beta.16

* Opravy a vylepšenia

_Spoločnosť Apple dočasne zablokovala našu distribúciu cez TestFlight (pravdepodobne pre príliš veľa beta verzií). Momentálne sa nemôžete zapojiť do testovania ani nainštalovať či aktualizovať beta verziu aplikácie sing-box. Ďakujeme za trpezlivosť, kým sa situácia vyrieši._

#### 1.9.0-beta.14

* Aktualizácia gVisor na verziu 20240212.0-65-g71212d503
* Opravy a vylepšenia

#### 1.8.9

* Opravy a vylepšenia

#### 1.8.8

* Opravy a vylepšenia

#### 1.9.0-beta.7

* Opravy a vylepšenia

#### 1.9.0-beta.6

* Opravené položky pravidiel DNS na filtrovanie adries **1**
* Opravená chyba, pri ktorej odchádzajúce spojenie DNS vracalo nesprávne údaje
* Opravy a vylepšenia

**1**:

Opravili sme chybu, pri ktorej sa za určitých okolností nesprávne odmietlo pravidlo DNS na filtrovanie adries. Ak ste zapli ukladanie výsledkov pomocou `store_rdrc`, zvážte vymazanie súboru vyrovnávacej pamäte.

#### 1.8.7

* Opravy a vylepšenia

#### 1.9.0-alpha.15

* Opravy a vylepšenia

#### 1.9.0-alpha.14

* Vylepšené skracovanie odpovedí DNS
* Opravy a vylepšenia

#### 1.9.0-alpha.13

* Opravy a vylepšenia

#### 1.8.6

* Opravy a vylepšenia

#### 1.9.0-alpha.12

* Pridaná obsluha udalostí napájania vo Windows
* Pri vypnutej voľbe `dns.independent_cache` je vyrovnávacia pamäť pre transport DNS typu fake-ip vždy vypnutá
* Opravy a vylepšenia

#### 1.9.0-alpha.11

* Doplnená chýbajúca položka `rule_set_ipcidr_match_source` v pravidlách DNS **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Pravidlo DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Pridané voľby `bypass_domain` a `search_domain` pre systémový HTTP proxy **1**
* Opravy a vylepšenia

**1**:

Pozrite si prichádzajúce spojenie [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Pridaná podpora ukladania odmietnutých odpovedí DNS do vyrovnávacej pamäte **1**
* Opravy a vylepšenia

**1**:

Nová funkcia umožňuje uchovávať výsledky kontroly [starších polí filtra adries](/configuration/dns/rule/#staršie-polia-filtrovania-adries-legacy-address-filter-fields) vo vyrovnávacej pamäti až do uplynutia ich platnosti.

#### 1.9.0-alpha.7

* Aktualizácia gVisor na verziu 20240206.0
* Opravy a vylepšenia

#### 1.9.0-alpha.6

* Opravy a vylepšenia

#### 1.9.0-alpha.3

* Aktualizácia `quic-go` na verziu v0.41.0
* Opravy a vylepšenia

#### 1.9.0-alpha.2

* Pridaná podpora volieb DNS `client-subnet` **1**
* Opravy a vylepšenia

**1**:

Pozrite si [DNS](/configuration/dns), [Server DNS](/configuration/dns/server) a [Pravidlá DNS](/configuration/dns/rule).

Keďže vďaka tejto funkcii už v situácii opísanej vo verzii `alpha.1` nedochádza k úniku dopytov DNS, aktualizovali sme [príklad konfigurácie klienta](/manual/proxy/client#obchádzanie-prevádzky-pre-používateľov-z-číny-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Upravené správanie `domain_suffix` **1**
* Aktualizovaný formát `process_path` vo Windows **2**
* Pridané položky pravidiel DNS na filtrovanie adries **3**

**1**:

Pozrite si [Migráciu](/migration/#zmena-správania-domain_suffix-domain_suffix-behavior-update).

**2**:

Pozrite si [Migráciu](/migration/#zmena-formátu-process_path-vo-windows-process_path-format-update-on-windows).

**3**:

Nová funkcia DNS umožňuje presnejšie obchádzať proxy pri prístupe na čínske webové stránky pomocou **únikov dopytov DNS**. Pri tejto metóde nepoužívajte nešifrované lokálne DNS.

Pozrite si [Staršie polia filtra adries](/configuration/dns/rule#staršie-polia-filtrovania-adries-legacy-address-filter-fields).

Aktualizovaný [príklad konfigurácie klienta](/manual/proxy/client#obchádzanie-prevádzky-pre-používateľov-z-číny-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Opravy a vylepšenia

#### 1.8.4

* Opravy a vylepšenia

#### 1.8.2

* Opravy a vylepšenia

#### 1.8.1

* Opravy a vylepšenia

### 1.8.0

* Opravy a vylepšenia

Dôležité zmeny od verzie 1.7

* Nastavenia súboru vyrovnávacej pamäte presunuté z Clash API do samostatných volieb **1**
* Predstavujeme [sady pravidiel](/configuration/rule-set/) **2**
* Pridané príkazy `sing-box geoip`, `sing-box geosite` a `sing-box rule-set` **3**
* Povolené vnáranie logických pravidiel **4**
* Samostatné pravidlá `source_ip_is_private` a `ip_is_private` **5**
* Do chybového hlásenia pri dekódovaní JSON doplnený kontext **6**
* Odmietanie interných dopytov fake-ip **7**
* Pridaná podpora GSO pre TUN a systémové rozhranie WireGuard **8**
* Pridaná voľba `idle_timeout` pre odchádzajúce spojenie URLTest **9**
* Pridaná jednoduchá detekcia spätnej slučky
* Optimalizované využitie pamäte pri nečinných spojeniach
* Aktualizácia uTLS na verziu 1.5.4 **10**
* Aktualizované závislosti **11**

**1**:

Pozrite si [Súbor vyrovnávacej pamäte](/configuration/experimental/cache-file/) a [Migráciu](/migration/#migrácia-súboru-vyrovnávacej-pamäte-z-clash-api-do-samostatných-volieb-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Sada pravidiel je samostatná kolekcia pravidiel, ktorú možno pre vyšší výkon skompilovať do binárnej podoby. Oproti starším zdrojom GeoIP a Geosite môže obsahovať viac typov pravidiel, načítava sa rýchlejšie, využíva menej pamäte a dokáže sa automaticky aktualizovať.

Pozrite si [Smerovanie#rule_set](/configuration/route/#rule_set), [Pravidlo smerovania](/configuration/route/rule/), [Pravidlo DNS](/configuration/dns/rule/), [Sadu pravidiel](/configuration/rule-set/), [Zdrojový formát](/configuration/rule-set/source-format/) a [Pravidlo bez hlavičky](/configuration/rule-set/headless-rule/).

Postup migrácie zdrojov GEO nájdete v častiach [Migrácia GeoIP na sady pravidiel](/migration/#migrácia-geoip-na-sady-pravidiel-migrate-geoip-to-rule-sets) a [Migrácia Geosite na sady pravidiel](/migration/#migrácia-geosite-na-sady-pravidiel-migrate-geosite-to-rule-sets).

**3**:

Nové príkazy slúžia na správu zdrojov GeoIP, Geosite a sád pravidiel a pomôžu vám preniesť zdroje GEO do sád pravidiel.

**4**:

Logické pravidlá v pravidlách smerovania, pravidlách DNS a novom pravidle bez hlavičky teraz môžu obsahovať vnorené logické pravidlá.

**5**:

Krajina `private` v GeoIP nikdy neexistovala. V skutočnosti bola implementovaná priamo vo V2Ray. Keďže GeoIP je zastarané, vyčlenili sme toto pravidlo ako samostatné. Pozrite si [Migráciu](/migration/#migrácia-geoip-na-sady-pravidiel-migrate-geoip-to-rule-sets).

**6**:

Chyby pri analýze JSON teraz obsahujú cestu k aktuálnemu kľúču. Platí len pre zostavenia s Go 1.21 alebo novším.

**7**:

Všetky interné dopyty DNS teraz preskakujú pravidlá DNS, v ktorých je `server` typu `fakeip`. Predvolený server DNS už nemôže byť typu `fakeip`.

Cieľom zmeny je zabrániť nesprávnemu používaniu. Spravidla nemusíte nič robiť.

**8**:

Pozrite si prichádzajúce spojenie [TUN](/configuration/inbound/tun/) a odchádzajúce spojenie [WireGuard](/configuration/outbound/wireguard/).

**9**:

Po určitom čase nečinnosti URLTest sa plánované testovanie latencie pozastaví.

**10**:

Pribudlo niekoľko nových [odtlačkov](/configuration/shared/tls#utls). Od tohto vydania navyše uTLS vyžaduje aspoň Go 1.20.

**11**:

Aktualizované `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` a `wireguard-go` na najnovšiu verziu, `quic-go` na `0.40.1` a `gvisor` na `20231204.0`

#### 1.8.0-rc.11

* Opravy a vylepšenia

#### 1.7.8

* Opravy a vylepšenia

#### 1.8.0-rc.10

* Opravy a vylepšenia

#### 1.7.7

* Opravené overovanie poľa `path` v transporte V2Ray **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Opravy a vylepšenia

#### 1.8.0-rc.3

* Opravené overovanie poľa `path` v transporte V2Ray **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Opravy a vylepšenia

#### 1.8.0-rc.1

* Opravy a vylepšenia

#### 1.8.0-beta.9

* Pridaná jednoduchá detekcia spätnej slučky
* Opravy a vylepšenia

#### 1.7.5

* Opravy a vylepšenia

#### 1.8.0-alpha.17

* Pridaná podpora GSO pre TUN a systémové rozhranie WireGuard **1**
* Aktualizácia uTLS na verziu 1.5.4 **2**
* Aktualizované závislosti **3**
* Opravy a vylepšenia

**1**:

Pozrite si prichádzajúce spojenie [TUN](/configuration/inbound/tun/) a odchádzajúce spojenie [WireGuard](/configuration/outbound/wireguard/).

**2**:

Pribudlo niekoľko nových [odtlačkov](/configuration/shared/tls#utls). Od tohto vydania navyše uTLS vyžaduje aspoň Go 1.20.

**3**:

Aktualizované `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` a `wireguard-go` na najnovšiu verziu a `gvisor` na `20231204.0`

Niečo môže prestať fungovať. Veľa šťastia!

#### 1.7.4

* Opravy a vylepšenia

_Keďže schvaľovanie v App Store trvá príliš dlho, túto verziu vydávame ešte pred schválením. Aktualizácie pre platformy Apple preto budú meškať._

#### 1.8.0-alpha.16

* Opravy a vylepšenia

#### 1.8.0-alpha.15

* Niekoľko chaotických zmien **1**
* Opravy a vylepšenia

**1**:

Cieľom je optimalizovať využitie pamäte pri nečinných spojeniach. Zmena sa môže prejaviť pri nasledujúcich protokoloch.

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Server HTTP proxy | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexovanie | ✗ | ✓ |
| Samotné TLS (Trojan/VLESS bez ďalších podprotokolov) | ✓ | /                |
| Ostatné protokoly | ✗ | ✗ |

Zároveň môže prestať fungovať čokoľvek z doterajších funkcií. Hláste nám všetky problémy s touto verziou.

#### 1.8.0-alpha.13

* Opravy a vylepšenia

#### 1.8.0-alpha.10

* Pridaná voľba `idle_timeout` pre odchádzajúce spojenie URLTest **1**
* Opravy a vylepšenia

**1**:

Po určitom čase nečinnosti URLTest sa plánované testovanie latencie pozastaví.

#### 1.7.2

* Opravy a vylepšenia

#### 1.8.0-alpha.8

* Do chybového hlásenia pri dekódovaní JSON doplnený kontext **1**
* Odmietanie interných dopytov fake-ip **2**
* Opravy a vylepšenia

**1**:

Chyby pri analýze JSON teraz obsahujú cestu k aktuálnemu kľúču. Platí len pre zostavenia s Go 1.21 alebo novším.

**2**:

Všetky interné dopyty DNS teraz preskakujú pravidlá DNS, v ktorých je `server` typu `fakeip`. Predvolený server DNS už nemôže byť typu `fakeip`.

Cieľom zmeny je zabrániť nesprávnemu používaniu. Spravidla nemusíte nič robiť.

#### 1.8.0-alpha.7

* Opravy a vylepšenia

#### 1.7.1

* Opravy a vylepšenia

#### 1.8.0-alpha.6

* Opravená logika vyhodnocovania sád pravidiel **1**
* Opravy a vylepšenia

**1**:

Pravidlá v položke `rule_set` teraz možno chápať ako zlúčené s pravidlom, ktoré na sady pravidiel odkazuje. Už sa teda nekombinujú výlučne pomocou logického operátora AND.

#### 1.8.0-alpha.5

* Paralelná inicializácia sád pravidiel
* Samostatné pravidlá `source_ip_is_private` a `ip_is_private` **1**

**1**:

Krajina `private` v GeoIP nikdy neexistovala. V skutočnosti bola implementovaná priamo vo V2Ray. Keďže GeoIP je zastarané, vyčlenili sme toto pravidlo ako samostatné. Pozrite si [Migráciu](/migration/#migrácia-geoip-na-sady-pravidiel-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Nastavenia súboru vyrovnávacej pamäte presunuté z Clash API do samostatných volieb **1**
* Predstavujeme [sady pravidiel](/configuration/rule-set/) **2**
* Pridané príkazy `sing-box geoip`, `sing-box geosite` a `sing-box rule-set` **3**
* Povolené vnáranie logických pravidiel **4**

**1**:

Pozrite si [Súbor vyrovnávacej pamäte](/configuration/experimental/cache-file/) a [Migráciu](/migration/#migrácia-súboru-vyrovnávacej-pamäte-z-clash-api-do-samostatných-volieb-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Sada pravidiel je samostatná kolekcia pravidiel, ktorú možno pre vyšší výkon skompilovať do binárnej podoby. Oproti starším zdrojom GeoIP a Geosite môže obsahovať viac typov pravidiel, načítava sa rýchlejšie, využíva menej pamäte a dokáže sa automaticky aktualizovať.

Pozrite si [Smerovanie#rule_set](/configuration/route/#rule_set), [Pravidlo smerovania](/configuration/route/rule/), [Pravidlo DNS](/configuration/dns/rule/), [Sadu pravidiel](/configuration/rule-set/), [Zdrojový formát](/configuration/rule-set/source-format/) a [Pravidlo bez hlavičky](/configuration/rule-set/headless-rule/).

Postup migrácie zdrojov GEO nájdete v častiach [Migrácia GeoIP na sady pravidiel](/migration/#migrácia-geoip-na-sady-pravidiel-migrate-geoip-to-rule-sets) a [Migrácia Geosite na sady pravidiel](/migration/#migrácia-geosite-na-sady-pravidiel-migrate-geosite-to-rule-sets).

**3**:

Nové príkazy slúžia na správu zdrojov GeoIP, Geosite a sád pravidiel a pomôžu vám preniesť zdroje GEO do sád pravidiel.

**4**:

Logické pravidlá v pravidlách smerovania, pravidlách DNS a novom pravidle bez hlavičky teraz môžu obsahovať vnorené logické pravidlá.

### 1.7.0

* Opravy a vylepšenia

Dôležité zmeny od verzie 1.6

* Pridaná [podpora vylúčenia trás](/configuration/inbound/tun/) pre prichádzajúce spojenie TUN
* Pridaná [voľba počúvania pre prichádzajúce spojenia](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Pridaná podpora [transportu HTTPUpgrade pre V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Servery multiplexovania a UoT presunuté do prichádzajúcich spojení **3**
* Pridaná podpora TCP Brutal pre multiplexovanie **4**
* Pridané pravidlá smerovania a DNS pre `wifi_ssid` a `wifi_bssid` **5**
* Aktualizácia quic-go na verziu v0.40.0
* Aktualizácia gVisor na verziu 20231113.0

**1**:

Ak je táto voľba zapnutá, pri požiadavkách UDP proxy adresovaných doméne sa v odpovedi odošle pôvodná adresa paketu namiesto priradenej domény.

Táto voľba zaisťuje kompatibilitu s klientmi, ktorí nepodporujú prijímanie paketov UDP s doménovou adresou, napríklad so Surge.

**2**:

Zavedené vo V2Ray 5.10.0.

Nový transport HTTPUpgrade má vyšší výkon ako WebSocket a lepšie sa hodí na zneužívanie CDN.

**3**:

Od verzie 1.7.0 už podpora multiplexovania nie je predvolene zapnutá. Treba ju výslovne zapnúť v nastaveniach prichádzajúceho spojenia.

**4**

Algoritmus riadenia zahltenia Hysteria Brutal pre TCP. Na serveri s Linuxom treba nainštalovať modul jadra. Podrobnosti nájdete v časti [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Podporované len v grafických klientoch pre Android a platformy Apple.

#### 1.7.0-rc.3

* Opravy a vylepšenia

#### 1.6.7

* Do samostatného grafického klienta pre macOS pribudlo tlačidlo na odinštalovanie systémového rozšírenia
* Doplnený chýbajúci kontext používateľa UDP v prichádzajúcich spojeniach TUIC a Hysteria2
* Opravy a vylepšenia

#### 1.7.0-rc.2

* Doplnený chýbajúci kontext používateľa UDP v prichádzajúcich spojeniach TUIC a Hysteria2
* Do samostatného grafického klienta pre macOS pribudlo tlačidlo na odinštalovanie systémového rozšírenia

#### 1.6.6

* Opravy a vylepšenia

#### 1.7.0-rc.1

* Opravy a vylepšenia

#### 1.7.0-beta.5

* Aktualizácia gVisor na verziu 20231113.0
* Opravy a vylepšenia

#### 1.7.0-beta.4

* Pridané pravidlá smerovania a DNS pre `wifi_ssid` a `wifi_bssid` **1**
* Opravy a vylepšenia

**1**:

Podporované len v grafických klientoch pre Android a platformy Apple.

#### 1.7.0-beta.3

* Opravené nesprávne prepisovanie nulovej hodnoty TTL
* Opravy a vylepšenia

#### 1.6.5

* Opravený pád pri zlyhaní overenia prichádzajúceho spojenia TUIC
* Opravy a vylepšenia

#### 1.7.0-beta.2

* Opravený pád pri zlyhaní overenia prichádzajúceho spojenia TUIC
* Aktualizácia quic-go na verziu v0.40.0
* Opravy a vylepšenia

#### 1.6.4

* Opravy a vylepšenia

#### 1.7.0-beta.1

* Opravy a vylepšenia

#### 1.6.3

* V iOS a Androide opravená automatická aktualizácia profilov
* Opravy a vylepšenia

#### 1.7.0-alpha.11

* V iOS a Androide opravená automatická aktualizácia profilov
* Opravy a vylepšenia

#### 1.7.0-alpha.10

* Opravená nefunkčnosť tcp-brutal s TLS
* Opravená chyba, pre ktorú sa klient pre Android v niektorých prípadoch nezatvoril
* Opravy a vylepšenia

#### 1.6.2

* Opravy a vylepšenia

#### 1.6.1

* Náš [klient pre Android](/clients/android/) je už dostupný v Obchode Google Play ▶️
* Opravy a vylepšenia

#### 1.7.0-alpha.6

* Opravy a vylepšenia

#### 1.7.0-alpha.4

* Servery multiplexovania a UoT presunuté do prichádzajúcich spojení **1**
* Pridaná podpora TCP Brutal pre multiplexovanie **2**

**1**:

Od verzie 1.7.0 už podpora multiplexovania nie je predvolene zapnutá. Treba ju výslovne zapnúť v nastaveniach prichádzajúceho spojenia.

**2**

Algoritmus riadenia zahltenia Hysteria Brutal pre TCP. Na serveri s Linuxom treba nainštalovať modul jadra. Podrobnosti nájdete v časti [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Pridaná podpora [transportu HTTPUpgrade pre V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Opravy a vylepšenia

**1**:

Zavedené vo V2Ray 5.10.0.

Nový transport HTTPUpgrade má vyšší výkon ako WebSocket a lepšie sa hodí na zneužívanie CDN.

### 1.6.0

* Opravy a vylepšenia

Dôležité zmeny od verzie 1.5

* Náš [klient pre Apple tvOS](/clients/apple/) je už dostupný v App Store 🍎
* Aktualizované riadenie zahltenia BBR pre TUIC a Hysteria2 **1**
* Aktualizované riadenie zahltenia Brutal pre Hysteria2
* Pridaná voľba `brutal_debug` pre Hysteria2
* Aktualizovaný starší protokol Hysteria **2**
* Pridaný príkaz na generovanie páru kľúčov TLS pre certifikát s vlastným podpisom
* Podľa dohody boli odstránené [zastarané funkcie](/deprecated/)

**1**:

Žiadna z existujúcich implementácií riadenia zahltenia BBR v jazyku Go neprešla kontrolou kódu ani jednotkovými testami. Táto aktualizácia má odstrániť chyby pri viacnásobnom odosielaní v starej implementácii a môže priniesť nové problémy.

**2**

Po diskusii s pôvodným autorom sme v staršom protokole (Hysteria 1) upravili parametre riadenia zahltenia Brutal a protokolu QUIC tak, aby zodpovedali Hysteria 2

#### 1.7.0-alpha.2

* Opravené chyby zavedené vo verzii 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Pridaná [podpora vylúčenia trás](/configuration/inbound/tun/) pre prichádzajúce spojenie TUN
* Pridaná [voľba počúvania pre prichádzajúce spojenia](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Opravy a vylepšenia

**1**:

Ak je táto voľba zapnutá, pri požiadavkách UDP proxy adresovaných doméne sa v odpovedi odošle pôvodná adresa paketu namiesto priradenej domény.

Táto voľba zaisťuje kompatibilitu s klientmi, ktorí nepodporujú prijímanie paketov UDP s doménovou adresou, napríklad so Surge.

#### 1.5.5

* Opravené fungovanie `auto_route` s IPv6 v Linuxe **1**
* Pridané zostavenia pre staršie verzie Windows a macOS **2**
* Opravy a vylepšenia

**1**:

Pri zapnutej voľbe `auto_route` a vypnutej voľbe `strict_route` je teraz zariadenie dostupné z externých adries IPv6.

**2**:

Zostavené pomocou Go 1.20, poslednej verzie, ktorá funguje v systémoch Windows 7 a 8, Windows Server 2008 a 2012 a macOS 10.13 High Sierra a 10.14 Mojave.

#### 1.6.0-rc.4

* Opravy a vylepšenia

#### 1.6.0-rc.1

* Pridané zostavenia pre staršie verzie Windows a macOS **1**
* Opravy a vylepšenia

**1**:

Zostavené pomocou Go 1.20, poslednej verzie, ktorá funguje v systémoch Windows 7 a 8, Windows Server 2008 a 2012 a macOS 10.13 High Sierra a 10.14 Mojave.

#### 1.6.0-beta.4

* Opravené fungovanie `auto_route` s IPv6 v Linuxe **1**
* Opravy a vylepšenia

**1**:

Pri zapnutej voľbe `auto_route` a vypnutej voľbe `strict_route` je teraz zariadenie dostupné z externých adries IPv6.

#### 1.5.4

* Opravený pád vyrovnávacej pamäte Clash na zariadeniach arm32
* Opravy a vylepšenia

#### 1.6.0-beta.3

* Aktualizovaný starší protokol Hysteria **1**
* Opravy a vylepšenia

**1**

Po diskusii s pôvodným autorom sme v staršom protokole (Hysteria 1) upravili parametre riadenia zahltenia Brutal a protokolu QUIC tak, aby zodpovedali Hysteria 2

#### 1.6.0-beta.2

* Pridaný príkaz na generovanie páru kľúčov TLS pre certifikát s vlastným podpisom
* Aktualizované riadenie zahltenia Brutal pre Hysteria2
* Opravený pád vyrovnávacej pamäte Clash na zariadeniach arm32
* Aktualizácia golang.org/x/net na verziu v0.17.0
* Opravy a vylepšenia

#### 1.6.0-beta.3

* Aktualizovaný starší protokol Hysteria **1**
* Opravy a vylepšenia

**1**

Po diskusii s pôvodným autorom sme v staršom protokole (Hysteria 1) upravili parametre riadenia zahltenia Brutal a protokolu QUIC tak, aby zodpovedali Hysteria 2

#### 1.6.0-beta.2

* Pridaný príkaz na generovanie páru kľúčov TLS pre certifikát s vlastným podpisom
* Aktualizované riadenie zahltenia Brutal pre Hysteria2
* Opravený pád vyrovnávacej pamäte Clash na zariadeniach arm32
* Aktualizácia golang.org/x/net na verziu v0.17.0
* Opravy a vylepšenia

#### 1.5.3

* Opravená kompatibilita s Androidom 14
* Opravy a vylepšenia

#### 1.6.0-beta.1

* Opravy a vylepšenia

#### 1.6.0-alpha.5

* Opravená kompatibilita s Androidom 14
* Aktualizované riadenie zahltenia BBR pre TUIC a Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Žiadna z existujúcich implementácií riadenia zahltenia BBR v jazyku Go neprešla kontrolou kódu ani jednotkovými testami. Táto aktualizácia má odstrániť únik pamäte v novej implementácii zavedenej vo verzii 1.6.0-alpha.1 a môže priniesť nové problémy.

#### 1.6.0-alpha.4

* Pridaná voľba `brutal_debug` pre Hysteria2
* Opravy a vylepšenia

#### 1.5.2

* Náš [klient pre Apple tvOS](/clients/apple/) je už dostupný v App Store 🍎
* Opravy a vylepšenia

#### 1.6.0-alpha.3

* Opravy a vylepšenia

#### 1.6.0-alpha.2

* Opravy a vylepšenia

#### 1.5.1

* Opravy a vylepšenia

#### 1.6.0-alpha.1

* Aktualizované riadenie zahltenia BBR pre TUIC a Hysteria2 **1**
* Aktualizácia quic-go na verziu v0.39.0
* Aktualizácia gVisor na verziu 20230814.0
* Podľa dohody boli odstránené [zastarané funkcie](/deprecated/)
* Opravy a vylepšenia

**1**:

Žiadna z existujúcich implementácií riadenia zahltenia BBR v jazyku Go neprešla kontrolou kódu ani jednotkovými testami. Táto aktualizácia má odstrániť chyby pri viacnásobnom odosielaní v starej implementácii a môže priniesť nové problémy.

### 1.5.0

* Opravy a vylepšenia

Dôležité zmeny od verzie 1.4

* Pridaná podpora [servera ECH](/configuration/shared/tls/) pre TLS
* Vylepšená konfigurácia klienta TLS ECH
* Pridaný generátor párov kľúčov TLS ECH **1**
* Pridaná podpora TLS ECH pre protokoly založené na QUIC **2**
* Pridaná podpora KDE pre voľbu `set_system_proxy` v prichádzajúcom spojení HTTP
* Pridaná podpora protokolu Hysteria2 **3**
* Pridaná voľba `interrupt_exist_connections` pre odchádzajúce spojenia `Selector` a `URLTest` **4**
* Pridaná podpora overenia DNS01 pre vydavateľa certifikátov TLS cez ACME **5**
* Pridaný príkaz `merge` **6**
* Označené [zastarané funkcie](/deprecated/)

**1**:

Príkaz `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podporované sú všetky prichádzajúce aj odchádzajúce spojenia vrátane `Naiveproxy`, `Hysteria[/2]`, `TUIC` a `V2ray QUIC transport`.

**3**:

Pozrite si [Prichádzajúce spojenie Hysteria2](/configuration/inbound/hysteria2/) a [Odchádzajúce spojenie Hysteria2](/configuration/outbound/hysteria2/)

Opis protokolu nájdete na stránke [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Pri zmene vybraného odchádzajúceho spojenia sa prerušia existujúce spojenia.

Toto nastavenie sa vzťahuje len na prichádzajúce spojenia. Interné spojenia sa prerušia vždy.

**5**:

Podporované sú len `Alibaba Cloud DNS` a `Cloudflare`. Pozrite si [Polia ACME](/configuration/shared/tls#polia-acme-acme-fields) a [Polia overenia DNS01](/configuration/shared/dns01_challenge/).

**6**:

Tento príkaz spracuje aj zdroje uvedené v konfiguračnom súbore pomocou ciest, napríklad certifikáty TLS alebo súkromné kľúče SSH, a ich obsah vloží priamo do konfigurácie.

#### 1.5.0-rc.6

* Opravy a vylepšenia

#### 1.4.6

* Opravy a vylepšenia

#### 1.5.0-rc.5

* Opravená zraniteľnosť spôsobená nesprávnym overovaním v prichádzajúcom spojení SOCKS5
* Opravy a vylepšenia

**Bezpečnostné upozornenie**

Táto aktualizácia opravuje zraniteľnosť spôsobenú nesprávnym overovaním v prichádzajúcom spojení SOCKS v sing-box. Útočník mohol pomocou špeciálne vytvorených požiadaviek obísť overenie používateľa. Všetkým používateľom, ktorí v nezabezpečenom prostredí sprístupňujú servery SOCKS s overovaním používateľov, odporúčame okamžitú aktualizáciu.

#### 1.4.5

* Opravená zraniteľnosť spôsobená nesprávnym overovaním v prichádzajúcom spojení SOCKS5
* Opravy a vylepšenia

**Bezpečnostné upozornenie**

Táto aktualizácia opravuje zraniteľnosť spôsobenú nesprávnym overovaním v prichádzajúcom spojení SOCKS v sing-box. Útočník mohol pomocou špeciálne vytvorených požiadaviek obísť overenie používateľa. Všetkým používateľom, ktorí v nezabezpečenom prostredí sprístupňujú servery SOCKS s overovaním používateľov, odporúčame okamžitú aktualizáciu.

#### 1.5.0-rc.3

* Opravy a vylepšenia

#### 1.5.0-beta.12

* Pridaný príkaz `merge` **1**
* Opravy a vylepšenia

**1**:

Tento príkaz spracuje aj zdroje uvedené v konfiguračnom súbore pomocou ciest, napríklad certifikáty TLS alebo súkromné kľúče SSH, a ich obsah vloží priamo do konfigurácie.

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

* Pridaná podpora overenia DNS01 pre vydavateľa certifikátov TLS cez ACME **1**
* Opravy a vylepšenia

**1**:

Podporované sú len `Alibaba Cloud DNS` a `Cloudflare`. Pozrite si [Polia ACME](/configuration/shared/tls#polia-acme-acme-fields) a [Polia overenia DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Pridaná voľba `interrupt_exist_connections` pre odchádzajúce spojenia `Selector` a `URLTest` **1**
* Opravy a vylepšenia

**1**:

Pri zmene vybraného odchádzajúceho spojenia sa prerušia existujúce spojenia.

Toto nastavenie sa vzťahuje len na prichádzajúce spojenia. Interné spojenia sa prerušia vždy.

#### 1.4.3

* Opravy a vylepšenia

#### 1.5.0-beta.8

* Opravy a vylepšenia

#### 1.4.2

* Opravy a vylepšenia

#### 1.5.0-beta.6

* Opravené problémy s kompatibilitou s oficiálnym serverom a klientom Hysteria2
* Opravy a vylepšenia
* Označené [zastarané funkcie](/deprecated/)

#### 1.5.0-beta.3

* Opravy a vylepšenia
* Aktualizovaná dokumentácia Hysteria2 **1**

**1**:

Doplnené poznámky o problémoch s kompatibilitou s oficiálnym serverom a klientom Hysteria2 pri použití `fastOpen=false` alebo MTU pre UDP >= 1200.

#### 1.5.0-beta.2

* Pridaná podpora protokolu Hysteria2 **1**
* Opravy a vylepšenia

**1**:

Pozrite si [Prichádzajúce spojenie Hysteria2](/configuration/inbound/hysteria2/) a [Odchádzajúce spojenie Hysteria2](/configuration/outbound/hysteria2/)

Opis protokolu nájdete na stránke [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Pridaná podpora [servera ECH](/configuration/shared/tls/) pre TLS
* Vylepšená konfigurácia klienta TLS ECH
* Pridaný generátor párov kľúčov TLS ECH **1**
* Pridaná podpora TLS ECH pre protokoly založené na QUIC **2**
* Pridaná podpora KDE pre voľbu `set_system_proxy` v prichádzajúcom spojení HTTP

**1**:

Príkaz `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podporované sú všetky prichádzajúce aj odchádzajúce spojenia vrátane `Naiveproxy`, `Hysteria`, `TUIC` a `V2ray QUIC transport`.

#### 1.4.1

* Opravy a vylepšenia

### 1.4.0

* Opravené chyby a aktualizované závislosti

Dôležité zmeny od verzie 1.3

* Pridaná podpora TUIC **1**
* Pridaná voľba `udp_over_stream` pre klienta TUIC **2**
* Pridaná podpora MultiPath TCP **3**
* Pridané voľby `include_interface` a `exclude_interface` pre prichádzajúce spojenie TUN
* Pozastavenie opakovaných úloh pri nedostupnosti siete alebo nečinnosti zariadenia
* Vylepšení klienti pre Android a platformy Apple

*1*:

Pozrite si [Prichádzajúce spojenie TUIC](/configuration/inbound/tuic/) a [Odchádzajúce spojenie TUIC](/configuration/outbound/tuic/)

**2**:

Ide o úpravu [protokolu UDP cez TCP](/configuration/shared/udp-over-tcp/) pre TUIC. Poskytuje režim prenosu UDP cez dátové prúdy QUIC, ktorý samotný TUIC neponúka. Keďže ide o doplnkový protokol, ako server musíte použiť sing-box alebo iný program kompatibilný s týmto protokolom.

Pri bežnom používaní UDP proxy tento režim neprináša žiadnu výhodu. Používajte ho len na sprostredkovanie prúdovej prevádzky UDP (v zásade dátových prúdov QUIC).

*3*:

Vyžaduje zostavenie sing-box pomocou Go 1.21.

#### 1.4.0-rc.3

* Opravy a vylepšenia

#### 1.4.0-rc.2

* Opravy a vylepšenia

#### 1.4.0-rc.1

* Opravený prenos UDP v TUIC

#### 1.4.0-beta.6

* Pridaná voľba `udp_over_stream` pre klienta TUIC **1**
* Pridané voľby `include_interface` a `exclude_interface` pre prichádzajúce spojenie TUN
* Opravy a vylepšenia

**1**:

Ide o úpravu [protokolu UDP cez TCP](/configuration/shared/udp-over-tcp/) pre TUIC. Poskytuje režim prenosu UDP cez dátové prúdy QUIC, ktorý samotný TUIC neponúka. Keďže ide o doplnkový protokol, ako server musíte použiť sing-box alebo iný program kompatibilný s týmto protokolom.

Pri bežnom používaní UDP proxy tento režim neprináša žiadnu výhodu. Používajte ho len na sprostredkovanie prúdovej prevádzky UDP (v zásade dátových prúdov QUIC).

#### 1.4.0-beta.5

* Opravy a vylepšenia

#### 1.4.0-beta.4

* Grafickí klienti si pamätajú stav rozbalenia skupín
* Opravy a vylepšenia

#### 1.4.0-beta.3

* Opravy a vylepšenia

#### 1.4.0-beta.2

* Pridaná podpora MultiPath TCP **1**
* Pre zmeny v závislostiach bola ukončená podpora QUIC pre Go 1.18 a 1.19
* Opravy a vylepšenia

*1*:

Vyžaduje zostavenie sing-box pomocou Go 1.21.

#### 1.4.0-beta.1

* Pridaná podpora TUIC **1**
* Pozastavenie opakovaných úloh pri nedostupnosti siete alebo nečinnosti zariadenia
* Opravy a vylepšenia

*1*:

Pozrite si [Prichádzajúce spojenie TUIC](/configuration/inbound/tuic/) a [Odchádzajúce spojenie TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Opravy a vylepšenia

#### 1.3.5

* Opravy a vylepšenia
* Predstavujeme naše klientske aplikácie pre [Apple tvOS](/clients/apple/) **1**
* V klientovi pre Android pribudla podpora proxy pre jednotlivé aplikácie a spúšťania akcií pri inštalácii alebo aktualizácii aplikácie
* Pridaná podpora zdieľania profilov v klientoch pre Android, iOS a macOS

**1**:

Pre požiadavku na tvOS 17 zatiaľ nemožno aplikáciu odoslať do App Store. Stiahnuť sa dá len cez TestFlight.

#### 1.3.4

* Opravy a vylepšenia
* Už sme v obchode [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) a navždy zadarmo! Pre prísnejšie a pomalšie schvaľovanie budú vydania v obchode vychádzať s oneskorením.
* Vytvorili sme samostatnú verziu klienta pre macOS (pôvodné rozšírenie aplikácie závisí od distribúcie cez App Store). Môžete si ju stiahnuť zo súborov vydania pod názvom SFM-version-universal.zip.

#### 1.3.3

* Opravy a vylepšenia

#### 1.3.1-rc.1

* Opravené chyby a aktualizované závislosti

#### 1.3.1-beta.3

* Predstavujeme naše nové klientske aplikácie [pre iOS](/clients/apple/) a [macOS](/clients/apple/) **1**
* Opravy a vylepšenia

**1**:

Pôvodný odkaz na TestFlight ani pôvodná aplikácia už neplatia.

#### 1.3.1-beta.2

* Opravené chyby a aktualizované závislosti

#### 1.3.1-beta.1

* Opravy a vylepšenia

### 1.3.0

* Opravené chyby a aktualizované závislosti

Dôležité zmeny od verzie 1.2

* Pridaná podpora [FakeIP](/configuration/dns/fakeip/) **1**
* Vylepšené multiplexovanie **2**
* Pridaná podpora [spätného mapovania DNS](/configuration/dns#reverse_mapping)
* Pridaná akcia pravidla DNS `rewrite_ttl`
* Pridaná voľba `store_fakeip` pre Clash API
* Pridaná podpora viacerých partnerských uzlov pre odchádzajúce spojenie [WireGuard](/configuration/outbound/wireguard#peers)
* Pridaná detekcia spätnej slučky
* Pridaná kompatibilita Clash API s rozhraním Clash.Meta API
* Ak je zadaný adresár `external_ui` pre Clash prázdny, predvolene sa stiahne Yacd-meta
* Pridané voľby cesty a hlavičiek pre odchádzajúce spojenie HTTP
* Po zmene siete sa zopakuje kontrola URLTest
* Opravený zásobník TUN `system` v iOS
* Opravené sledovanie siete v Androide a iOS
* Aktualizované protokoly VLESS a XUDP
* Funkcia splice teraz funguje so systémami na zber štatistík prevádzky, ako je Clash API
* Výrazne znížená spotreba pamäte pri nečinných spojeniach
* Vylepšené ukladanie odpovedí DNS do vyrovnávacej pamäte
* Pridaná [voľba](/configuration/dns#independent_cache) `independent_cache` pre DNS
* Nová implementácia klienta Shadowsocks
* Pridaná podpora multiplexovania pre odchádzajúce spojenie VLESS
* Automatické pridávanie pravidiel do firewallu Windows potrebných na fungovanie systémového zásobníka TUN
* Opravená podpora TLS 1.2 v klientovi ShadowTLS
* Pridaná [voľba](/configuration/experimental/cache-file/#cache_id) `cache_id` pre súbor vyrovnávacej pamäte Clash
* Opravený transport DNS typu `local` v Androide

*1*:

Ďalšie informácie nájdete v časti [Časté otázky](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Pribudol nový protokol multiplexovania `h2mux` a voľba multiplexovania `padding`. Pozrite si [Multiplexovanie](/configuration/shared/multiplex/).

#### 1.3-rc2

* Opravený transport DNS typu `local` v Androide
* Opravené chyby a aktualizované závislosti

#### 1.3-rc1

* Opravené chyby a aktualizované závislosti

#### 1.3-beta14

* Opravy a vylepšenia

#### 1.3-beta13

* Opravený preklad domén fakeip  **1**
* Smerovanie na vrstve L3 označené ako zastarané
* Opravené chyby a aktualizované závislosti

**1**:

Ak cieľová adresa spojenia pochádza z fakeip, pravidlá DNS so serverom typu fakeip sa preskočia.

#### 1.3-beta12

* Automatické pridávanie pravidiel do firewallu Windows potrebných na fungovanie systémového zásobníka TUN
* Opravená podpora TLS 1.2 v klientovi ShadowTLS
* Pridaná [voľba](/configuration/experimental/cache-file/#cache_id) `cache_id` pre súbor vyrovnávacej pamäte Clash
* Opravy a vylepšenia

#### 1.3-beta11

* Opravené chyby a aktualizované závislosti

#### 1.3-beta10

* Vylepšené priame kopírovanie **1**
* Vylepšené ukladanie odpovedí DNS do vyrovnávacej pamäte
* Pridaná [voľba](/configuration/dns#independent_cache) `independent_cache` pre DNS
* Nová implementácia klienta Shadowsocks **2**
* Pridaná podpora multiplexovania pre odchádzajúce spojenie VLESS
* Zapnuté udržiavanie spojení TCP v zásobníku gVisor pre WireGuard
* Opravy a vylepšenia

**1**:

* Funkcia splice teraz funguje so systémami na zber štatistík prevádzky, ako je Clash API
* Výrazne znížená spotreba pamäte pri nečinných spojeniach

**2**:

Zvýšený výkon a znížená spotreba pamäte.

#### 1.3-beta9

* Vylepšené multiplexovanie **1**
* Opravy a vylepšenia

*1*:

Pribudol nový protokol multiplexovania `h2mux` a voľba multiplexovania `padding`. Pozrite si [Multiplexovanie](/configuration/shared/multiplex/).

#### 1.2.6

* Opravené chyby a aktualizované závislosti

#### 1.3-beta8

* Opravený zásobník TUN `system` v iOS
* Opravené sledovanie siete v Androide a iOS
* Aktualizované protokoly VLESS a XUDP **1**
* Opravy a vylepšenia

*1*:

Ak je zapnutý režim toku vision, táto aktualizácia narúša spätnú kompatibilitu XUDP vo VLESS.

#### 1.3-beta7

* Pridané voľby `path` a `headers` pre odchádzajúce spojenie HTTP
* Pridaná podpora viacerých používateľov pre staršie prichádzajúce spojenie Shadowsocks AEAD
* Opravy a vylepšenia

#### 1.2.4

* Opravy a vylepšenia

#### 1.3-beta6

* Opravené opätovné pripojenie WireGuard
* Po zmene siete sa zopakuje kontrola URLTest
* Opravené chyby a aktualizované závislosti

#### 1.3-beta5

* Pridaná kompatibilita Clash API s rozhraním Clash.Meta API
* Ak je zadaný adresár `external_ui` pre Clash prázdny, predvolene sa stiahne Yacd-meta
* Pridané voľby cesty a hlavičiek pre odchádzajúce spojenie HTTP
* Opravy a vylepšenia

#### 1.3-beta4

* Opravené chyby

#### 1.3-beta2

* Ak je zadaný adresár `external_ui` pre Clash prázdny, stiahne sa clash-dashboard
* Opravené chyby a aktualizované závislosti

#### 1.3-beta1

* Pridaná podpora [spätného mapovania DNS](/configuration/dns#reverse_mapping)
* Pridaná podpora [smerovania na vrstve L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Pridaná akcia pravidla DNS `rewrite_ttl`
* Pridaná podpora [FakeIP](/configuration/dns/fakeip/) **2**
* Pridaná voľba `store_fakeip` pre Clash API
* Pridaná podpora viacerých partnerských uzlov pre odchádzajúce spojenie [WireGuard](/configuration/outbound/wireguard#peers)
* Pridaná detekcia spätnej slučky

*1*:

V súčasnosti možno túto funkciu použiť na [smerovanie spojení priamo do WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) alebo na blokovanie spojení na vrstve IP.

*2*:

Ďalšie informácie nájdete v časti [Časté otázky](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Predstavujeme našu [novú klientsku aplikáciu pre Android](/clients/android/)
* Vylepšený preklad cieľových adries (NAT) pri prenose UDP na adresy zadané doménou
* Aktualizovaný protokol reality
* Opravený výpočet TTL odpovede DNS
* Opravená kompatibilita transportu HTTP pre V2Ray
* Opravené chyby a aktualizované závislosti

#### 1.2.2

* V pravidle DNS možno zadať odchádzajúce spojenie `any` **1**
* Opravené chyby a aktualizované závislosti

*1*:

Dopyty na adresy serverov teraz môžete rozpoznať pomocou pravidla pre odchádzajúce spojenie `any` bez zadávania všetkých domén serverov do pravidla `domain`.

#### 1.2.1

* Doplnený chýbajúci predvolený hostiteľ v požiadavke transportu HTTP pre V2Ray
* V macOS sa pri spustení a ukončení TUN vyprázdni vyrovnávacia pamäť DNS
* Opravená kompatibilita zachytávania dopytov DNS v TUN so službou systemd-resolved

### 1.2.0

* Opravené chyby a aktualizované závislosti

Dôležité zmeny od verzie 1.1

* Predstavujeme našu [novú klientsku aplikáciu pre iOS](/clients/apple/)
* Predstavujeme [verziu 2 protokolu UDP cez TCP](/configuration/shared/udp-over-tcp/)
* Pridané [voľby platformy](/configuration/inbound/tun#platform) pre prichádzajúce spojenie TUN
* Pridaný [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Pridaná podpora [servera VLESS](/configuration/inbound/vless/) a [vision](/configuration/outbound/vless#flow)
* Pridaná podpora [reality TLS](/configuration/shared/tls/)
* Pridaná [služba NTP](/configuration/ntp/)
* Pridaná podpora [servera DNS typu DHCP](/configuration/dns/server/)
* Pridaná podpora [overovania kľúča hostiteľa](/configuration/outbound/ssh/) pre SSH
* Pridaná položka pravidla DNS [query_type](/configuration/dns/rule/)
* Pridaná podpora náhradného spojenia pre transport V2Ray
* Pridaná podpora vlastného servera TLS pre transporty V2Ray založené na HTTP
* Pridaná podpora kontroly dostupnosti pre transporty V2Ray založené na HTTP
* Pridaná podpora viacerých konfigurácií

#### 1.2-rc1

* Opravené chyby a aktualizované závislosti

#### 1.2-beta10

* Pridaná podpora viacerých konfigurácií **1**
* Opravené chyby a aktualizované závislosti

*1*:

Parameter `--config` alebo `-c` teraz môžete zadať viackrát. Pomocou nového parametra `--config-directory` alebo `-C` môžete načítať všetky konfiguračné súbory v adresári.

Načítané konfiguračné súbory sa zoradia podľa názvu. Ak chcete určiť poradie zlučovania, pridajte na začiatok názvu súboru číselnú predponu.

#### 1.1.7

* Zlepšená stabilita servera VMess
* Opravená nesprávna identifikácia predvoleného rozhrania vo Windows pri použití `auto_detect_interface`
* Opravené chyby a aktualizované závislosti

#### 1.2-beta9

* Predstavujeme [verziu 2 protokolu UDP cez TCP](/configuration/shared/udp-over-tcp/)
* Pridaná podpora kontroly dostupnosti pre transporty V2Ray založené na HTTP
* Odstránené obmedzenie dĺžky short_id v konfigurácii reality TLS
* Opravené chyby a aktualizované závislosti

#### 1.2-beta8

* Aktualizované knižnice reality a uTLS
* Opravená nesprávna identifikácia predvoleného rozhrania vo Windows pri použití `auto_detect_interface`

#### 1.2-beta7

* Opravený problém s kompatibilitou podprotokolu vision vo VLESS s klientom Xray-core
* Zlepšená stabilita servera VMess

#### 1.2-beta6

* Predstavujeme našu [novú klientsku aplikáciu pre iOS](/clients/apple/)
* Pridané [voľby platformy](/configuration/inbound/tun#platform) pre prichádzajúce spojenie TUN
* Pridaná podpora vlastného servera TLS pre transporty V2Ray založené na HTTP
* Pridané príkazy na generovanie
* Vo VLESS je predvolene zapnuté XUDP
* Aktualizovaný server reality
* Aktualizovaný protokol vision
* Opravené [nastavenie toku používateľa na serveri VLESS](/configuration/inbound/vless#usersflow)
* Opravy chýb
* Aktualizované závislosti

#### 1.2-beta5

* Pridaná podpora [servera VLESS](/configuration/inbound/vless/) a [vision](/configuration/outbound/vless#flow)
* Pridaná podpora [reality TLS](/configuration/shared/tls/)
* Opravené porovnávanie súkromných adries

#### 1.1.6

* Vylepšené požiadavky VMess
* Opravené presmerovanie IPv6 v Linuxe
* Opravené vyhodnocovanie pravidla GeoIP pre súkromné adresy
* Opravená analýza správ UDP v Hysteria
* Opravená odpoveď na požiadavku SOCKS CONNECT
* Pri zapnutom transporte sa vypne ochrana hlavičky VMess
* Aktualizované číslo verzie a počiatočná soľ QUIC v2

#### 1.2-beta4

* Pridaná [služba NTP](/configuration/ntp/)
* Pridaná podpora viacerých názvov servera a viacerých používateľov pre ShadowTLS
* Pridaná podpora prísneho režimu pre ShadowTLS v3
* Pridaná podpora uTLS pre ShadowTLS v3

#### 1.2-beta3

* Aktualizované číslo verzie a počiatočná soľ QUIC v2
* Opravená implementácia ShadowTLS v3

#### 1.2-beta2

* Pridaný [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Pridaná podpora náhradného spojenia pre transport V2Ray
* Opravená analýza správ UDP v Hysteria
* Opravená odpoveď na požiadavku SOCKS CONNECT
* Pri zapnutom transporte sa vypne ochrana hlavičky VMess

#### 1.2-beta1

* Pridaná podpora [servera DNS typu DHCP](/configuration/dns/server/)
* Pridaná podpora [overovania kľúča hostiteľa](/configuration/outbound/ssh/) pre SSH
* Pridaná položka pravidla DNS [query_type](/configuration/dns/rule/)
* Pridané rozhranie API pre [štatistiky používateľov](/configuration/experimental/v2ray-api/#statsusers) V2Ray
* Pridané nové rozhranie API na dopyty DNS pre Clash
* Vylepšené požiadavky VMess
* Opravené presmerovanie IPv6 v Linuxe
* Opravené vyhodnocovanie pravidla GeoIP pre súkromné adresy

#### 1.1.5

* Pridaná podpora Go 1.20
* Opravená predvolená hodnota príznaku DF pre prichádzajúce spojenia
* Opravené smerovanie podľa auth_user pre prichádzajúce spojenie naive
* Opravená hlavička gRPC lite
* Pri porovnávaní domén v pravidlách smerovania sa nerozlišujú veľké a malé písmená

#### 1.1.4

* Opravený denník DNS
* Opravený zápis do už zatvoreného spojenia h2
* Opravené vytváranie transportu DNS cez UDP zo samotnej adresy IPv6

#### 1.1.2

* Opravené overovanie v HTTP proxy
* Opravené získavanie používateľa z paketového spojenia cez dátový prúd
* Opravená hodnota TTL odpovede DNS
* Opravené prepisovanie paketového spojenia
* Pri nastavení systémového proxy sa zachová zoznam výnimiek
* Vylepšený denník DNS

#### 1.1.1

* Opravená konfigurácia ACME
* Opravené paketové spojenie VMess
* Potlačená chyba pri nastavovaní príznaku DF v quic-go

#### 1.1

* Opravené zatváranie vyrovnávacej pamäte Clash

Dôležité zmeny od verzie 1.0

* Pridaná podpora používania so službou VpnService v Androide
* Pridaná podpora TUN pre odchádzajúce spojenie WireGuard
* Pridaný systémový zásobník TUN
* Pridané filtrovanie komentárov v konfigurácii
* Pridaná možnosť akceptovať spojenia s hlavičkou protokolu PROXY aj bez nej
* Pridaná podpora režimu Clash a trvalého ukladania stavu
* Pridaná podpora TLS ECH a uTLS v nastaveniach TLS pre odchádzajúce spojenia
* Pridané vstavané pluginy simple-obfs a v2ray-plugin
* Pridané odchádzajúce spojenie ShadowsocksR
* Pridané odchádzajúce spojenie VLESS a XUDP
* Vynechané čakanie na odpoveď pri nadväzovaní spojenia TCP v Hysteria
* Pridaná podpora multiplexovania V2Ray pre všetky prichádzajúce spojenia
* Pridaná podpora XUDP pre VMess
* Vylepšený zápis do spojení WebSocket
* Vylepšený spätný zápis v TProxy
* Odstránený únik dopytov DNS spôsobený bežným správaním Windows pri preklade názvov cez DNS s viacerými sieťovými rozhraniami
* Pridaná voľba počúvania sniff_timeout
* Pridaná podpora vlastných trás pre TUN
* Pridaná možnosť nastaviť vlastné hodnoty rezervovaných bajtov WireGuard
* Voľba bind_address rozdelená na samostatné voľby pre IPv4 a IPv6
* Pridaná podpora ShadowTLS v1 a v2

#### 1.1-rc1

* Opravená konfigurácia TLS pre server h2
* Opravený pád pri zadaní neplatnej metódy v prichádzajúcom spojení Shadowsocks s viacerými používateľmi
* Opravené počúvanie na UDP
* Opravená kontrola neplatných paketov v macOS

#### 1.1-beta18

* Posilnená ochrana servera ShadowTLS pred aktívnym sondovaním **1**

**1**:

Voľba `fallback_after` bola odstránená.

#### 1.1-beta17

* Opravený server ShadowTLS **1**

*1*:

Pribudla voľba [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Pridaná podpora nového časového limitu x/h2
* Opravené kopírovanie cez rúru
* Opravené dešifrovanie paketov xplus
* Opravené porovnávanie názvov procesov v macOS Ventura
* Opravené udržiavanie spojenia smux
* Opravená vyrovnávacia pamäť požiadaviek VMess
* Opravený transport h2c
* Opravené GeoIP pre Tor
* Opravené nadväzovanie spojení UDP v klientovi mux
* Opravená predvolená stratégia transportu DNS

#### 1.1-beta16

* Vylepšený server ShadowTLS
* Opravená predvolená stratégia transportu DNS
* Aktualizácia uTLS na verziu v1.2.0

#### 1.1-beta15

* Pridaná podpora nového časového limitu x/h2
* Opravené nadväzovanie spojení UDP v klientovi mux
* Opravená vyrovnávacia pamäť správ DNS
* Opravené opakovanie dopytov DNS cez QUIC
* Opravené vytváranie konfigurácie TLS
* Opravené ALPN pre WebSocket
* Opravené GeoIP pre Tor

#### 1.1-beta14

* Pridaná podpora viacerých používateľov pre prichádzajúce spojenie Hysteria **1**
* Pridaná podpora vlastného klienta TLS pre štandardné gRPC
* Opravené udržiavanie spojenia smux
* Opravená vyrovnávacia pamäť požiadaviek VMess
* Opravené predvolené správanie lokálneho servera DNS
* Opravený transport h2c

*1*:

Polia `auth` a `auth_str` boli nahradené poľom `users`.

#### 1.1-beta13

* Pridaná možnosť nastaviť počet pracovných vlákien pre odchádzajúce spojenie WireGuard
* Voľba bind_address rozdelená na samostatné voľby pre IPv4 a IPv6
* Správa WFP presunutá do režimu prísneho smerovania
* Opravený pád pri zatváraní odchádzajúceho spojenia WireGuard
* Opravené porovnávanie názvov procesov v macOS Ventura
* Opravená migrácia spojení QUIC vďaka @HyNetwork
* Opravené spracovanie SNI klienta QUIC vďaka @HyNetwork

#### 1.1-beta12

* Opravená konfigurácia uTLS
* Aktualizácia quic-go na verziu v0.30.0
* Aktualizácia cloudflare-tls na verziu go1.18.7

#### 1.1-beta11

* Pridaná možnosť nastaviť vlastné hodnoty rezervovaných bajtov WireGuard
* Opravené ShadowTLS v2
* Opravený transport DNS cez h3
* Opravené kopírovanie cez rúru
* Opravené dešifrovanie paketov xplus
* Opravené V2Ray API
* Potlačené chybové hlásenie o nedostupnosti siete
* Vylepšený lokálny transport DNS

#### 1.1-beta10

* Pridaná voľba počúvania [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Pridaná podpora [vlastných trás](/configuration/inbound/tun#inet4_route_address) pre TUN **1**
* Opravené sledovanie rozhraní
* Opravená veľkosť priestoru vyhradeného pred údajmi pre WebSocket
* Opravené vyjednávanie uTLS
* Opravené odchádzajúce spojenie SSH
* Opravené rozpoznávanie fragmentovanej správy ClientHello v QUIC
* Opravený príznak DF pre Hysteria
* Opravené pretečenie v naive
* Pred nadviazaním spojenia UDP sa kontroluje cieľ
* Aktualizácia uTLS na verziu v1.1.5
* Aktualizácia tfo-go na verziu v2.0.2
* Aktualizácia fsnotify na verziu v1.6.0
* Aktualizácia grpc na verziu v1.50.1

*1*:

Vo Windows bola odstránená voľba `strict_route`.

#### 1.0.6

* Opravené odchádzajúce spojenie SSH
* Opravené rozpoznávanie fragmentovanej správy ClientHello v QUIC
* Opravené pretečenie v naive
* Pred nadviazaním spojenia UDP sa kontroluje cieľ

#### 1.1-beta9

* Opravené smerovanie vo Windows **1**
* Pridané [rozhranie API pre štatistiky V2Ray](/configuration/experimental/v2ray-api/)
* Pridaná podpora ShadowTLS v2 **2**
* Opravy a vylepšenia

**1**:

* Odstránený únik dopytov DNS spôsobený [bežným správaním pri preklade názvov cez DNS s viacerými sieťovými rozhraniami](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) vo Windows
* Pri spustení a ukončení sa vyprázdni vyrovnávacia pamäť DNS vo Windows

**2**:

Pozrite si [Prichádzajúce spojenie ShadowTLS](/configuration/inbound/shadowtls#version) a [Odchádzajúce spojenie ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Odstránené úniky prostriedkov pri ukončení
* Vylepšený zápis do spojení WebSocket
* Vylepšený spätný zápis v TProxy
* Vylepšené spracovanie adries 4in6
* Opravené pluginy Shadowsocks
* Doplnená chýbajúca zdrojová adresa transportného spojenia
* Opravené odchádzajúce spojenie SOCKS5 s úplným názvom domény
* Opravené čítanie zdrojovej adresy z grpc-go

#### 1.0.5

* Doplnená chýbajúca zdrojová adresa transportného spojenia
* Opravené odchádzajúce spojenie SOCKS5 s úplným názvom domény
* Opravené čítanie zdrojovej adresy z grpc-go

#### 1.1-beta7

* Pridaná podpora multiplexovania V2Ray a XUDP pre prichádzajúce spojenie VMess
* Pridaná podpora XUDP pre odchádzajúce spojenie VMess
* Príznak DF je pri odchádzajúcom spojení direct predvolene vypnutý
* Opravené chyby vo verzii 1.1-beta6

#### 1.1-beta6

* Pridané [odchádzajúce spojenie URLTest](/configuration/outbound/urltest/)
* Opravené chyby vo verzii 1.1-beta5

#### 1.1-beta5

* Príkaz version vypisuje značky zostavenia
* Úvodná stránka Clash presmerovaná na externé používateľské rozhranie
* Implementácia ShadowsocksR presunutá do Clash
* gVisor je teraz voliteľný **1**
* Prechod na knižnicu miekg/dns
* Prepracované riadenie väzby soketov
* Opravené zostavenie pomocou go1.18
* Opravená voľba store-selected v Clash
* Opravené zatváranie spojenia gRPC
* Opravená logika vyhodnocovania pravidiel pre porty
* Opravený typ proxy v Clash API

*1*:

Značka zostavenia `no_gvisor` bola nahradená značkou `with_gvisor`.

Predvoleným zásobníkom TUN je teraz system.

#### 1.0.4

* Opravené zatváranie spojenia gRPC
* Opravená logika vyhodnocovania pravidiel pre porty
* Opravený typ proxy v Clash API

#### 1.1-beta4

* Pridané vstavané [pluginy Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs a v2ray-plugin
* Pridané [odchádzajúce spojenie ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Pridané [odchádzajúce spojenie VLESS a XUDP](/configuration/outbound/vless/)
* Vynechané čakanie na odpoveď pri nadväzovaní spojenia TCP v Hysteria
* Opravený klient SOCKS4
* Opravené prichádzajúce spojenie Hysteria
* Opravený súbežný zápis

#### 1.0.3

* Opravený klient SOCKS4
* Opravené prichádzajúce spojenie Hysteria
* Opravený súbežný zápis

#### 1.1-beta3

* Opravené používanie vlastného klienta TLS v klientovi HTTP/2
* Opravené chyby vo verzii 1.1-beta2

#### 1.1-beta2

* Pridaná podpora režimu Clash a trvalého ukladania stavu **1**
* Pridaná podpora TLS ECH a uTLS v nastaveniach TLS pre odchádzajúce spojenia **2**
* Opravená požiadavka SOCKS4
* Opravené spracovanie prázdneho výsledku DNS

*1*:

Teraz je podporované prepínanie režimov pomocou Clash API aj voľba `store-selected`. Pozrite si [Experimentálne funkcie](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) je rozšírenie TLS, ktoré umožňuje klientovi zašifrovať prvú časť správy ClientHello. Pozrite si [TLS#ECH](/configuration/shared/tls/#polia-ech-ech-fields).

uTLS je odnož knižnice „crypto/tls“, ktorá poskytuje ochranu pred identifikáciou podľa odtlačku správy ClientHello. Pozrite si [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Opravená požiadavka SOCKS4
* Opravené spracovanie prázdneho výsledku DNS

#### 1.1-beta1

* Pridaná podpora používania so službou VpnService v Androide **1**
* Pridaná podpora TUN pre odchádzajúce spojenie WireGuard **2**
* Pridaný systémový zásobník TUN **3**
* Pridané filtrovanie komentárov v konfigurácii **4**
* Pridaná možnosť akceptovať spojenia s hlavičkou protokolu PROXY aj bez nej
* Pridaná podpora zatvorenia jedného smeru spojenia pre smux
* Pre UDP sa predvolene nastavuje príznak DF **5**
* Predvolená hodnota MTU pre TUN nastavená na 9000
* Aktualizácia gVisor na verziu 20220905.0

*1*:

V predchádzajúcich verziách VPN v Androide pri zapnutom TUN nefungovala.

Teraz je podporované použitie TUN cez VPN aj VPN cez TUN. Pozrite si [Prichádzajúce spojenie TUN](/configuration/inbound/tun#auto_route).

*2*:

V predchádzajúcich vydaniach využívalo odchádzajúce spojenie WireGuard menej výkonné virtuálne rozhranie gVisor.

Vďaka automatickej podpore systémového rozhrania dosahuje rovnaký výkon ako wireguard-go.

*3*:

Tento zásobník nezávisí od gVisor a v niektorých prípadoch má vyšší výkon.

Má obmedzenejšiu kompatibilitu a v niektorých prostrediach nemusí byť dostupný.

*4*:

Teraz sú podporované konfiguračné súbory JSON s komentármi.

*5*:

Fragmentácia UDP je teraz predvolene blokovaná.

Segmentáciu predvolene vypínajú aj shadowsocks-libev, shadowsocks-rust a quic-go.

Pozrite si [Polia nadväzovania spojení](/configuration/shared/dial#udp_fragment) a [Polia počúvania](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Opravené porovnávanie adries 4in6 v ip_cidr
* Opravená chyba formátu úrovne protokolovania v Clash API
* Opravený neznámy typ proxy v Clash API

#### 1.0

* Opravené opätovné pripojenie WireGuard
* Opravené prichádzajúce spojenie naive
* Opravené hlásenie o chybe formátu JSON
* Opravené spracovanie signálu ukončenia VMess
* Opravená chyba dátového prúdu Hysteria
* Opravené zatváranie počúvajúceho soketu pri zlyhaní proxyproto

#### 1.0-rc1

* Opravený zápis časovej pečiatky do denníka
* Opravený zápis nulovej dĺžky
* Opravené paralelné nadväzovanie spojení pri odchádzajúcom spojení direct
* Opravený zápis UDP v Trojan
* Opravené smerovanie DNS
* Pridaná podpora atribútov pre Geosite
* Aktualizovaná dokumentácia k [poliam nadväzovania spojení](/configuration/shared/dial/)

#### 1.0-beta3

* Pridaná podpora [reťazenia prichádzajúcich spojení](/configuration/shared/listen#detour)
* Pridaná položka pravidla process_path
* Pridaná podpora presmerovania v macOS
* Pre ShadowTLS pribudli [prichádzajúce spojenie](/configuration/inbound/shadowtls/), [odchádzajúce spojenie](/configuration/outbound/shadowtls/) a [príklady](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Opravené vyhľadávanie balíkov v Androide pre používateľov, ktorí nie sú vlastníkmi zariadenia
* Opravená podmienka pre typ socksaddr
* Opravený stav relácie smux
* Prepracovaná dokumentácia prichádzajúcich a odchádzajúcich spojení
* Drobné opravy

#### 1.0-beta2

* Pridaná voľba strict_route pre [prichádzajúce spojenie TUN](/configuration/inbound/tun#strict_route)
* Pridaná podpora packetaddr pre [odchádzajúce spojenie VMess](/configuration/outbound/vmess/#packet_encoding)
* Pridaná výkonnejšia alternatívna implementácia gRPC
* Pridaný [obraz Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Opravené prepísanie cieľa pri rozpoznávaní protokolu

#### 1.0-beta1

* Prvé vydanie

##### 2022/08/26

* Opravené smerovanie IPv6 v Linuxe
* Opravené čítanie správ DNS

##### 2022/08/25

* Pri zapnutom TLS používa VMess namiesto auto hodnotu zero
* Pridaná podpora náhradného spojenia Trojan podľa ALPN
* Vylepšené pravidlo ip_cidr
* Opravené formátovanie bind_address
* Opravené spracovanie komprimovaných odpovedí v HTTP proxy
* Opravené smerovanie spojení

##### 2022/08/24

* Opravená výplň v naive
* Opravená cesta vyhľadávania v systémoch Unix
* Opravené zatváranie spojení bez duplexného prenosu
* Pridaná podpora ACME EAB
* Opravené predčasné zatváranie vo Windows a zachytávanie ľubovoľných hodnôt
* Prvý preklad dokumentácie do zjednodušenej čínštiny (zh-CN)

##### 2022/08/23

* Pridaná podpora [transportu V2Ray](/configuration/shared/v2ray-transport/) pre VMess a Trojan
* V prichádzajúcom spojení Naive sú povolené nešifrované požiadavky HTTP (teraz ho možno použiť s nginx)
* Pridaná podpora protokolu PROXY
* Uvoľnenie pamäte po spustení
* Spracovanie hlavičky X-Forward-For v požiadavkách HTTP
* Pridaná obsluha signálu SIGHUP

##### 2022/08/22

* Pridané nastavenie stratégie pre každý [server DNS](/configuration/dns/server/)
* Do volieb odchádzajúcich spojení pridaná adresa na naviazanie

##### 2022/08/21

* Pridané [odchádzajúce spojenie Tor](/configuration/outbound/tor/)
* Pridané [odchádzajúce spojenie SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Pokus o získanie adresy IP z poľa FQDN v socksaddr
* Opravené čítanie balíkov v Androide 12
* Opravené smerovanie na niektorých zariadeniach s Androidom
* Vylepšené vyhľadávanie procesov v Linuxe
* Opravený zápis požiadavky SOCKS5 na overenie používateľským menom a heslom
* Spojenia so súkromnou cieľovou adresou sa nenaviažu na rozhranie
* Pridaná [podpora náhradného spojenia Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Pre Hysteria pribudli [prichádzajúce](/configuration/inbound/hysteria/) a [odchádzajúce spojenie](/configuration/outbound/hysteria/)
* Pridaný [vydavateľ certifikátov TLS cez ACME](/configuration/shared/tls/)
* Konfiguráciu možno načítať zo štandardného vstupu (-c stdin)
* Aktualizácia gVisor na verziu 20220815.0

##### 2022/08/18

* Opravené vyhľadávanie procesov so zásobníkom lwIP
* Opravený pád servera Shadowsocks
* Opravený pád TUN v systéme Darwin
* Opravený zápis denníka do súboru

##### 2022/08/17

* Vylepšené asynchrónne transporty DNS

##### 2022/08/16

* Pridaná položka ip_version pre pravidlá smerovania a DNS
* Pridané odchádzajúce spojenie [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Pridaná podpora pravidiel podľa UID, používateľa Androidu a balíka pri smerovaní v [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Opravený súbežný zápis v DNS

##### 2022/08/12

* Zlepšenie výkonu
* Pridaná voľba UoT pre odchádzajúce spojenie [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Pridaná voľba UoT pre odchádzajúce spojenie [Shadowsocks](/configuration/outbound/shadowsocks/) a podpora UoT pre všetky prichádzajúce spojenia

##### 2022/08/10

* Pridané plnohodnotné prichádzajúce spojenie [Naive](/configuration/inbound/naive/)
* iKirby opravil voľbu predvoleného servera DNS [#9]

##### 2022/08/09

Pre staršie verzie nie je k dispozícii zoznam zmien.

[#9]: https://github.com/SagerNet/sing-box/pull/9
