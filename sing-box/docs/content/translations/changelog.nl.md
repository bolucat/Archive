---
title: Wijzigingslogboek
---

#### 1.15.0-beta.1

* Ondersteuning voor IKEv2-client en -server toegevoegd **1**
* Interoperabiliteit van de MASQUE-client verbeterd **2**
* Oplossingen en verbeteringen

**1**:

De nieuwe endpoints [IKEv2-client](/configuration/endpoint/ikev2-client/) en [IKEv2-server](/configuration/endpoint/ikev2-server/) ondersteunen VPN-verbindingen via IKEv2/IPsec. De nieuwe [IKEv2-DNS-server](/configuration/dns/server/ikev2/) gebruikt de DNS-instellingen die de VPN-server doorgeeft.

**2**:

De [MASQUE-client](/configuration/endpoint/masque-client/) ondersteunt nu statische tunneladressen en nieuwe protocolopties voor compatibiliteit met meer servers.

#### 1.15.0-alpha.18

* Ondersteuning voor het opnieuw authenticeren van het Tailscale-endpoint toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Via de grafische clients, het Dashboard of `sing-box api tailscale reauthenticate` kun je nu een [Tailscale](/configuration/endpoint/tailscale/)-endpoint opnieuw authenticeren zonder eerst uit te loggen.

#### 1.14.9

* `tun.loopback_address` wordt geweigerd in de App Store-versies voor iOS en tvOS
* Oplossingen en verbeteringen

#### 1.15.0-alpha.17

* tailscale bijgewerkt naar v1.106.3
* Oplossingen en verbeteringen

#### 1.14.8

* Oplossingen en verbeteringen

#### 1.15.0-alpha.16

* Oplossingen en verbeteringen

#### 1.14.7

* Oplossingen en verbeteringen

#### 1.15.0-alpha.15

* Oplossingen en verbeteringen

#### 1.14.6

* Oplossingen en verbeteringen

#### 1.15.0-alpha.14

* Ondersteuning voor go1.25 beëindigd **1**
* Conflict tussen het Linux-pakket voor de desktopclient en het CLI-pakket opgelost **2**
* quic-go bijgewerkt naar v0.66.0
* tailscale bijgewerkt naar v1.106.1
* Oplossingen en verbeteringen

**1**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.15.0 ten minste Go 1.26.11 nodig.

**2**:

Het Linux-pakket voor de [desktopclient](/clients/desktop/) (`SFL`) heet nu `sfl` in plaats van `sing-box` en installeert `/usr/bin/sing-box` niet meer. Als je SFL al gebruikt, moet je het oude pakket `sing-box` eenmalig verwijderen voordat je het nieuwe installeert. De gegevens van de daemon in `/var/lib/sing-box-daemon` blijven behouden.

#### 1.14.5

* NaiveProxy bijgewerkt naar 154.0.8037.49-2
* Conflict tussen het Linux-pakket voor de desktopclient en het CLI-pakket opgelost **1**
* Oplossingen en verbeteringen

**1**:

Het Linux-pakket voor de [desktopclient](/clients/desktop/) (`SFL`) heet nu `sfl` in plaats van `sing-box` en installeert `/usr/bin/sing-box` niet meer. Als je SFL al gebruikt, moet je het oude pakket `sing-box` eenmalig verwijderen voordat je het nieuwe installeert. De gegevens van de daemon in `/var/lib/sing-box-daemon` blijven behouden.

#### 1.15.0-alpha.13

* Oplossingen en verbeteringen

#### 1.14.4

* Oplossingen en verbeteringen

#### 1.15.0-alpha.12

* Oplossingen en verbeteringen

#### 1.15.0-alpha.11

* Oplossingen en verbeteringen

#### 1.14.3

* Oplossingen en verbeteringen

#### 1.15.0-alpha.10

* Oplossingen en verbeteringen

#### 1.15.0-alpha.9

* NaiveProxy bijgewerkt naar 154.0.8037.49-2
* Oplossingen en verbeteringen

#### 1.15.0-alpha.8

* Regelitems `dns_server_address` en `dns_search_domain` toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Deze regelitems komen overeen met de serveradressen en zoekdomeinen die DNS-servers van het systeem, via DHCP of van een VPN ontvangen.

Zie [Routeregel](/configuration/route/rule/#dns_server_address) en [DNS-regel](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Oplossingen en verbeteringen

#### 1.15.0-alpha.7

* Ondersteuning voor MASQUE-client en -server toegevoegd **1**
* Ondersteuning voor HTTP/2, HTTP/3 en UDP toegevoegd aan de HTTP-proxy **2**
* Pinning van volledige TLS-certificaten toegevoegd **3**
* Oplossingen en verbeteringen

**1**:

De nieuwe endpoints [MASQUE-client](/configuration/endpoint/masque-client/) en [MASQUE-server](/configuration/endpoint/masque-server/) maken het mogelijk IP-verkeer via HTTP door te sturen (CONNECT-IP). Ze ondersteunen HTTP/1.1, HTTP/2 en HTTP/3, adrestoewijzing en het aankondigen van routes. Ze kunnen de interne netwerkstack of een TUN-interface van het systeem gebruiken.

**2**:

De HTTP-proxy is herschreven. HTTP-inbounds en -outbounds ondersteunen nu HTTP/2, HTTP/3 en het doorsturen van UDP-verkeer via CONNECT-UDP.

HTTP-outbounds gebruiken nu standaard HTTP/2 met automatische terugval op HTTP/1.1. Configuraties die `path` of de `Host`-header gebruiken, blijven HTTP/1.1 gebruiken. HTTP/3 kan worden ingeschakeld via de optie `version`.

Met 'MASQUE VPN' wordt doorgaans CONNECT-IP bedoeld. De combinatie van CONNECT en CONNECT-UDP is een uitbreiding op de HTTP-proxy en valt meestal buiten die benaming. Binnen de IETF staan CONNECT-UDP en CONNECT-IP samen bekend als [MASQUE](https://datatracker.ietf.org/wg/masque/about/). De traditionele CONNECT-methode voor het doorsturen van TCP-verkeer is zelf geen MASQUE-protocol.

Zie [HTTP-inbound](/configuration/inbound/http/) en [HTTP-outbound](/configuration/outbound/http/).

**3**:

Met de nieuwe TLS-opties `certificate_sha256` en `client_certificate_sha256` leg je de SHA-256-hash van het volledige certificaat vast. Dit is een aanvulling op de bestaande opties voor pinning van de openbare sleutel.

Zie [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Oplossingen en verbeteringen

#### 1.15.0-alpha.5

* Ondersteuning voor Tailcat toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

[Tailcat](https://github.com/tailscale/tailcat) gebruikt het datavlak van Tailscale zonder het besturingsvlak. Het zet via DERP rechtstreekse WireGuard-tunnels tussen twee punten op en ondersteunt NAT-traversal.

Zie [Tailcat-inbound](/configuration/inbound/tailcat/) en [Tailcat-outbound](/configuration/outbound/tailcat/).

Met de nieuwe opties `verify_client_inbound` en `verify_client_key` kan de DERP-service Tailcat-clients verifiëren. Zie [DERP-service](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Oplossingen en verbeteringen

#### 1.14.1

* Oplossingen en verbeteringen

#### 1.15.0-alpha.3

* TUN-prestaties aanzienlijk verbeterd met een nieuwe TCP/IP-stack **1**
* Oplossingen en verbeteringen

**1**:

Sinds 1.15.0 gebruikt sing-tun zijn eigen TCP/IP-stack, met aanzienlijke verbeteringen ten opzichte van alle eerdere implementaties in piekprestaties, energie-efficiëntie en geheugengebruik. Verwijder de optie `stack` om deze te gebruiken.

De optie `stack` is verouderd en wordt verwijderd in sing-box 1.17.0. Zie [Migratie](/migration/#tun-stack-migreren-migrate-tun-stack).

#### 1.15.0-alpha.1

* Volledig functionele `auto_redirect` voor Android geïmplementeerd **1**
* Optie `on_demand` toegevoegd voor endpoints **2**
* Schrijfbuffer voor het cachebestand toegevoegd **3**
* Oplossingen en verbeteringen

**1**:

`auto_redirect` wordt nu volledig ondersteund op Android via de rootservice van de grafische client of een rootshell.

Zie [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Maakt het mogelijk het endpoint los te koppelen wanneer dat nodig is.

Zie [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN-client](/configuration/endpoint/openvpn-client/#on_demand) en [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Zie [Cachebestand](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Belangrijke wijzigingen sinds 1.13

* De clients voor iOS en tvOS zijn weer beschikbaar in de [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Ondersteuning voor OpenVPN-client en -server toegevoegd **2**
* Ondersteuning voor de OpenConnect-client toegevoegd **3**
* Ondersteuning voor het Snell-protocol toegevoegd **4**
* Ondersteuning voor doorsturen op laag 3 en de bridge-outbound toegevoegd **5**
* Ondersteuning voor netwerknaamruimten toegevoegd **6**
* Introductie van de sing-box API-service, het Dashboard en bediening op afstand **7**
* Opdracht `api` toegevoegd **8**
* USB/IP-services toegevoegd **9**
* Hysteria Realm-service en ondersteuning voor NAT-traversal in Hysteria2 toegevoegd **10**
* Nabootsing van de QUIC-vingerafdruk van Chrome, een BBR-profiel, willekeurige intervallen tussen poortwisselingen en gecko-obfuscatie toegevoegd aan Hysteria2 **11**
* DNS-regelactie `evaluate`, velden voor het vergelijken van antwoorden en parallelle evaluatie van DNS-antwoorden toegevoegd **12**
* `ip_version` en `query_type` gelden nu ook voor interne DNS-query’s **13**
* Gedrag bij het toetsen aan regelsets gecorrigeerd voor gevallen waarin dit niet was vastgelegd **14**
* Optimistische DNS-cache toegevoegd **15**
* Time-outopties voor DNS-query’s toegevoegd **16**
* mDNS-server en DNS-regelitem `preferred_by` toegevoegd **17**
* Regelitems `source_mac_address` en `source_hostname` toegevoegd **18**
* DNS-modus voor TUN instelbaar gemaakt en standaard onderschepping van DNS-verkeer op de interface ingeschakeld **19**
* Nieuwe opties voor UDP-NAT toegevoegd **20**
* Ondersteuning voor `sniff` bij de voorafgaande regelcontrole toegevoegd **21**
* Eén gemeenschappelijke HTTP-client ingevoerd **22**
* Parameters voor HTTP/2 en QUIC op elkaar afgestemd **23**
* ACME-ondersteuning ondergebracht in het systeem voor certificaatproviders **24**
* Certificaatproviders voor Cloudflare Origin CA en Tailscale toegevoegd **25**
* TLS-spoofing toegevoegd **26**
* TLS-engines van Windows en Apple en de HTTP-engine van Apple toegevoegd **27**
* Tailscale SSH-server en ondersteuning voor Taildrop toegevoegd **28**
* Ondersteuning voor JSON Schema toegevoegd **29**
* Ondersteuning voor meerdere tags en `initial_path` toegevoegd aan regelsets **30**
* Regelitem `package_name_regex` toegevoegd aan routeregels, DNS-regels en headless-regels
* DNS-regelitems `query_client_subnet` en `query_dnssec` en optie `remove_client_subnet` voor DNS-regelacties toegevoegd
* Opties voor versleutelings-, MAC- en sleuteluitwisselingsalgoritmen toegevoegd aan de SSH-outbound
* cloudflared-inbound toegevoegd
* TUN-opties `include_mac_address` en `exclude_mac_address` toegevoegd
* TLS-optie `handshake_timeout` toegevoegd
* Opties `listen_port` en `accept_search_domain` toegevoegd aan Tailscale
* Opmerkingen blijven behouden bij het opmaken
* [Verouderde functies](/deprecated/) volgens afspraak verwijderd
* Introductie van [sing-box for Desktop](/clients/desktop/) voor Windows en Linux **31**
* Versie voor iOS-apparaten met jailbreak toegevoegd **32**
* Automatische aanvulling in de JSON-editor, energierapporten en versleuteling van geëxporteerde rapporten toegevoegd en het updateprogramma verbeterd op Apple-platforms, Android en desktops
* Releasekanalen beta, testing en oldstable toegevoegd voor Linux-pakketten en Docker **33**
* Ondersteuning voor go1.24 beëindigd **34**
* quic-go bijgewerkt naar v0.61.0
* gVisor bijgewerkt naar 20260727.0
* Tailscale bijgewerkt naar v1.102.1
* uTLS bijgewerkt naar v1.8.7
* NaiveProxy bijgewerkt naar v150.0.7871.63-2

**1**:

De clients voor Apple-platforms zijn overgezet naar een nieuwe ontwikkelaarsaccount bij Apple. De clients voor iOS en tvOS zijn weer beschikbaar in de App Store onder de naam sing-box MT. Als je de vorige App Store-versie (sing-box VT) gebruikt, moet je de nieuwe app installeren.

Vanwege beperkingen op de toegestane bevoegdheden is SFM niet meer beschikbaar in de App Store voor macOS. Gebruik de [zelfstandige versie](/clients/apple/#downloaden-zelfstandige-macos-versie-download-macos-standalone-version). Profielen en instellingen van de vorige app worden niet overgenomen. Zie [Migratie](/migration/#gegevens-van-de-zelfstandige-macos-client-migreren-migrate-the-macos-standalone-client-data).

**2**:

De nieuwe endpoints [OpenVPN-client](/configuration/endpoint/openvpn-client/) en [OpenVPN-server](/configuration/endpoint/openvpn-server/) zijn compatibel met standaard OpenVPN-clients en -servers. Ze ondersteunen de modus met statische sleutels, oudere versleutelings- en hashalgoritmen, certificaatcontroles die compatibel zijn met OpenVPN en opties voor tunneladressering, MSS-berekening, replayvensters, timers en het opnieuw onderhandelen over TLS. De nieuwe [OpenVPN-DNS-server](/configuration/dns/server/openvpn/) gebruikt DNS-opties die OpenVPN-servers doorgeven. Interactieve clientauthenticatie is beschikbaar via de grafische clients van sing-box en het [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Het nieuwe endpoint [OpenConnect-client](/configuration/endpoint/openconnect/) ondersteunt VPN-servers van Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure en Juniper Network Connect. Het ondersteunt eenmalige aanmelding (SSO) voor AnyConnect, bestaande authenticatiesessies, OIDC Bearer-authenticatie, AnyConnect-compressie en de hostcontrole van Fortinet via [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). De nieuwe [OpenConnect-DNS-server](/configuration/dns/server/openconnect/) gebruikt de door de server doorgegeven split-DNS-resolvers. Interactieve authenticatie is beschikbaar via de grafische clients van sing-box en het [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge denkt dat [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) onopgemerkt kan blijven door de broncode gesloten te houden en de verspreiding te beperken, maar dat is in 2026 al onmogelijk. Snell heeft nog steeds voordelen die andere protocollen met willekeurig ogend verkeer missen, zoals multiplexing met volledige TCP-semantiek en variatie in verkeerskenmerken. Om het wiel niet opnieuw uit te vinden, hebben we [Snell in Go geïmplementeerd](https://github.com/SagerNet/sing-snell). Onze implementatie biedt alle functies behalve de QUIC-proxy van v5, gedraagt zich zo veel mogelijk als de officiële implementatie en presteert minstens even goed.

Zie [Snell-inbound](/configuration/inbound/snell/) en [Snell-outbound](/configuration/outbound/snell/).

**5**:

Voortbouwend op de ondersteuning voor ICMP-proxy’s uit sing-box 1.13.0 kan sing-box nu TCP- en UDP-verkeer van L3-inbounds (TUN, WireGuard en Tailscale) rechtstreeks op laag 3 doorsturen naar WireGuard- en Tailscale-endpoints, zonder omzetting van L3 naar L4.

De nieuwe outbound [`bridge`](/configuration/outbound/bridge/) is de L3-tegenhanger van `direct`. Deze stuurt L3-verkeer (TCP, UDP en ICMP) van een TUN-interface of andere L3-endpoints rechtstreeks via een netwerkinterface naar buiten. Hiervoor zijn verhoogde rechten nodig. Deze functie wordt ondersteund op Linux, macOS, Windows (via WinDivert), Android met roottoegang en iOS met jailbreak. De outbound werkt ook met het routeregelitem [`preferred_by`](/configuration/route/rule/#preferred_by).

Zie [Voorafgaande regelcontrole](/configuration/shared/pre-match/).

**6**:

Met de nieuwe optie [`network_namespaces`](/configuration/network-namespace/) definieer je Linux-netwerknaamruimten voor inbounds en outbounds. Je verwijst er met een tag naar vanuit het nieuwe TUN-veld [`netns`](/configuration/inbound/tun/#netns) en de bestaande velden `netns` van [Luistervelden](/configuration/shared/listen/#netns) en [Verbindingsvelden](/configuration/shared/dial/#netns).

Het type [`unshare`](/configuration/network-namespace/unshare/) maakt de naamruimte bij het opstarten aan zonder dat er rootrechten nodig zijn. Zo kan sing-box zonder rootrechten een TUN-interface (inclusief `auto_route` en `auto_redirect`) aanbieden in een naamruimte die je met `nsenter` kunt openen.

**7**:

De nieuwe [sing-box API-service](/configuration/service/api/) is een gRPC-server waarmee je de actieve sing-box-instantie kunt bewaken en bedienen. De service biedt dezelfde interface die de grafische clients lokaal gebruiken voor de servicestatus, logboeken, outboundgroepen (selectie en URL-tests), de Clash-modus, het volgen van verbindingen en hulpmiddelen zoals netwerkkwaliteitstests, STUN-tests en Tailscale-bewerkingen. Met de optie [`dashboard`](/configuration/service/api/#dashboard) kan de service ook [sing-box-dashboard](/configuration/service/api/#dashboard) downloaden, bijwerken en rechtstreeks via de eigen listener aanbieden.

Met de grafische clients kun je sing-box-instanties op afstand bedienen als de API-service daar actief is. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) is een nieuwe webclient voor de API-service die vrijwel dezelfde gebruikservaring biedt als de grafische clients. Er is een openbare instantie beschikbaar op <http://sing-box-dashboard.sagernet.org> (verkorte link dash.sing-box.app).

**8**:

De nieuwe opdracht `sing-box api` is een CLI-client voor de [API-service](/configuration/service/api/) en biedt dezelfde functies als de grafische clients en het Dashboard.

**9**:

Met de nieuwe services [USB/IP-server](/configuration/service/usbip-server/) en [USB/IP-client](/configuration/service/usbip-client/) kun je USB-apparaten exporteren en importeren via het [USB/IP](https://usbip.sourceforge.net/)-protocol. Ze zijn gebaseerd op [sing-usbip](https://github.com/SagerNet/sing-usbip), dat hotplugging toevoegt en compatibel blijft met standaard USB/IP. Lokale apparaten die je in de configuratie selecteert (`provider: default`), exporteer je via de CLI op Linux, Windows en macOS. Hiervoor zijn verhoogde rechten nodig. Op macOS heb je ook een CGO-build nodig en moet System Integrity Protection zijn uitgeschakeld. Bij `provider: dynamic` leveren de grafische clients of het [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) de apparaten tijdens de uitvoering aan via de API-service.

**10**:

De nieuwe [Hysteria Realm-service](/configuration/service/hysteria-realm/) brengt clients en servers met elkaar in contact voor NAT-traversal in Hysteria2. Hysteria2-servers achter NAT registreren zich bij de realm via het nieuwe inboundveld [`realm`](/configuration/inbound/hysteria2/#realm). Met het nieuwe outboundveld [`realm`](/configuration/outbound/hysteria2/#realm) maken clients via de realm verbinding met deze servers. Met [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) beperk je realmverbindingen tot één IP-versie. Met [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) houd je via UPnP of NAT-PMP een UDP-poorttoewijzing op de lokale gateway in stand.

**11**:

Hysteria2-clients bootsen nu standaard de QUIC-handshake van Chrome na. Daardoor is het verkeer moeilijker te herkennen aan de vingerafdruk van de handshake. Omdat Chrome geen ondersteuning voor Ed25519 meldt, mislukt de handshake met servers die Ed25519-certificaten gebruiken. Zie [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Ook [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) en [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) zijn toegevoegd. Naast `salamander` is er nu een nieuw obfuscatietype voor QUIC-verkeer, `gecko`, met instelbare [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) en [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

De velden [`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) en [`response_extra`](/configuration/dns/rule/#response_extra) toetsen het geëvalueerde DNS-antwoord aan de opgegeven criteria. Je schakelt ze in met het nieuwe veld [`match_response`](/configuration/dns/rule/#match_response). Een voorafgaande DNS-regelactie [`evaluate`](/configuration/dns/rule_action/#evaluate) vult de velden in. Een actie [`respond`](/configuration/dns/rule_action/#respond) kan het geëvalueerde antwoord ook rechtstreeks teruggeven.

Met `evaluate` kun je aan elk antwoord een `tag` toekennen. Zo kun je meerdere geëvalueerde antwoorden naast elkaar bewaren en er met een tag in een `match_response`-regel een kiezen. Met het nieuwe veld [`race`](/configuration/dns/rule_action/#race) kun je regels die van het antwoord afhangen parallel laten uitvoeren. De eerste regel die overeenkomt, wordt toegepast en de overige query’s worden geannuleerd. Met de optie `speculative` kun je al query’s voor `evaluate` en `route` starten terwijl de parallelle regels nog worden geëvalueerd.

De oude adresfiltervelden (`ip_cidr` en `ip_is_private` zonder `match_response`) in DNS-regels, de optie `strategy` voor DNS-regelacties en het DNS-regelitem `rule_set_ip_cidr_accept_empty` zijn hiermee verouderd. Alle drie worden in sing-box 1.16.0 verwijderd. Zie [Migratie](/migration/#velden-voor-adresfilters-migreren-naar-antwoordmatching-migrate-address-filter-fields-to-response-matching).

**13**:

De velden `ip_version` en `query_type` in DNS-regels en `query_type` in regelsets waarnaar wordt verwezen, gelden nu bij elke evaluatie van DNS-regels. Dit geldt ook voor interne domeinnaamomzettingen zonder specifieke DNS-server (bijvoorbeeld een routeregelactie `resolve` waarvoor `server` niet is ingesteld). Je kunt deze velden niet meer in dezelfde DNS-configuratie combineren met de oude DNS-velden die in **12** als verouderd zijn aangemerkt. Bij het opstarten wordt zo’n configuratie geweigerd. Zie [Migratie](/migration/#gedragswijzigingen-voor-ip_version-en-query_type-in-dns-regels-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

De documentatie heeft het toetsen aan een regelset altijd beschreven als een samenvoeging van de velden uit de regels van de regelset met de regel die ernaar verwijst. Dit is echter alleen intuïtief als de regelset precies één regel van het type `default` zonder `invert` bevat. Alleen in dat geval worden de velden nu samengevoegd. Elke andere regelset waarnaar wordt verwezen, wordt behandeld als een `other field`. Er is dan een overeenkomst zodra een van de regels op zichzelf overeenkomt. In de aangepaste gevallen lag het eerdere gedrag feitelijk niet vast, ging het tegen de intuïtie in en was het moeilijk te begrijpen. Daarom beschouwen we deze wijziging als achterwaarts compatibel, behalve voor configuraties die werkten zonder dat de maker begreep waarom.

**15**:

De optimistische DNS-cache geeft een verlopen antwoord uit de cache direct terug en vernieuwt het op de achtergrond. Zo nemen de langste wachttijden bij herhaalde query’s af. Je schakelt de functie in met [`optimistic`](/configuration/dns/#optimistic) in de DNS-opties. Met de nieuwe cachebestandsoptie [`store_dns`](/configuration/experimental/cache-file/#store_dns) blijft de cache ook na een herstart behouden. Bij DNS-regelacties en de routeregelactie `resolve` kun je ook per query het veld [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) instellen.

Hiermee zijn de DNS-optie `independent_cache` en de cachebestandsoptie `store_rdrc` (vervangen door `store_dns`) verouderd. Beide worden in sing-box 1.16.0 verwijderd. Zie [Migratie](/migration/#onafhankelijke-dns-cache-migreren-migrate-independent-dns-cache).

**16**:

[`dns.timeout`](/configuration/dns/#timeout) is toegevoegd. Je kunt de waarde per query overschrijven via de [DNS-regelactie](/configuration/dns/rule_action/#timeout) en de [routeregelactie `resolve`](/configuration/route/rule_action/#timeout). Ook heeft [`domain_resolver`](/configuration/shared/dial/#domain_resolver) nu een veld `timeout`.

**17**:

De nieuwe [mDNS-server](/configuration/dns/server/mdns/) verstuurt query’s via multicast op het lokale netwerk. De standaard [lokale DNS-server](/configuration/dns/server/local/) verwerkt ook `*.local.` en omgekeerde DNS-query’s voor link-localzones van IPv4 en IPv6. Met de nieuwe optie [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) worden query’s voor hostnamen met één label beantwoord via de [buurresolver](/configuration/shared/neighbor/).

Het nieuwe DNS-regelitem [`preferred_by`](/configuration/dns/rule/#preferred_by) komt overeen met domeinen die de vermelde DNS-servers als voorkeursnamen beschouwen. Ondersteunde servertypen zijn `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` en `resolved`.

**18**:

Nieuwe regelitems om LAN-apparaten op MAC-adres en hostnaam te herkennen via [buurresolutie](/configuration/shared/neighbor/). Dit wordt ondersteund op Linux en macOS en in de grafische clients voor Android en macOS.

Zie [Routeregel](/configuration/route/rule/#source_mac_address) en [DNS-regel](/configuration/dns/rule/#source_mac_address).

**19**:

De TUN-inbound heeft nu de opties [`dns_mode`](/configuration/inbound/tun/#dns_mode) en [`dns_address`](/configuration/inbound/tun/#dns_address). De standaardmodus `hijack` stelt nu de DNS van de interface in via het platform (`systemd-resolved` op Linux en DNS per interface op Windows en Apple-platforms). Ook wordt DNS-verkeer op platformniveau onderschept via een `iproute2`-regel op Linux, DNAT met nftables als `auto_redirect` is ingeschakeld en WFP-filters op Windows als `strict_route` is ingeschakeld.

**20**:

Met de nieuwe [UDP-NAT](/configuration/shared/udp-nat/)-velden [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) en [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) stel je het toewijzings- en filtergedrag van NAT en het maximale aantal UDP-NAT-sessies in voor de TUN- en TProxy-inbounds en het WireGuard-endpoint.

**21**:

De actie `sniff` werkt nu ook bij de voorafgaande regelcontrole voor UDP-verbindingen.

Zie [Voorafgaande regelcontrole](/configuration/shared/pre-match/#sniff).

**22**:

Met de nieuwe optie [`http_clients`](/configuration/shared/http-client/) op het hoogste niveau definieer je herbruikbare HTTP-clients (engine, versie, dialer, TLS en parameters voor HTTP/2 en QUIC). Onderdelen die uitgaande HTTP-verzoeken versturen, zoals externe regelsets, de certificaatproviders voor ACME en Cloudflare Origin CA en `verify_client_url` van DERP, accepteren nu een inline HTTP-clientobject of de tag van een vermelding in `http_clients`. Hiermee vervallen de afzonderlijke velden voor verbindingsopbouw en TLS in elk onderdeel.

Met [`route.default_http_client`](/configuration/route/#default_http_client) kies je de standaardclient voor externe regelsets. De oude terugvaloptie (de standaardoutbound gebruiken als `http_clients` helemaal leeg is) is verouderd en wordt in sing-box 1.16.0 verwijderd, samen met de oude optie `download_detour` voor externe regelsets.

**23**:

Outbounds op basis van QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) en [TUIC](/configuration/outbound/tuic/)) en HTTP-clients die HTTP/2 of HTTP/3 gebruiken, delen nu de parameters voor [HTTP/2](/configuration/shared/http2/) en [QUIC](/configuration/shared/quic/).

Hiermee zijn de velden `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` en `disable_mtu_discovery` voor het afstellen van Hysteria v1 verouderd. Ze worden in sing-box 1.16.0 verwijderd.

**24**:

De inline ACME-opties in TLS zijn verouderd. Ze zijn vervangen door het systeem van [certificaatproviders](/configuration/shared/certificate-provider/), waarnaar je verwijst via het nieuwe TLS-veld [`certificate_provider`](/configuration/shared/tls/#certificate_provider). De [ACME](/configuration/shared/certificate-provider/acme/)-provider heeft nu de opties `account_key`, `key_type`, `profile` (ook voor IP-adrescertificaten) en `http_client`. Providers voor de [DNS-01-challenge](/configuration/shared/dns01_challenge/) hebben nu de opties `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` en `override_domain`. Zie [Migratie](/migration/#inline-acme-migreren-naar-certificaatprovider-migrate-inline-acme-to-certificate-provider).

**25**:

Zie [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) en [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

De velden [`spoof`](/configuration/shared/tls/#spoof) en [`spoof_method`](/configuration/shared/tls/#spoof_method) voor uitgaande TLS-verbindingen en [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) en [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) voor routeregelacties zijn toegevoegd. Als de functie is ingeschakeld, wordt vóór de echte handshake een vervalst ClientHello-bericht met een toegestane SNI verstuurd om tussenliggende apparaten die op SNI filteren te misleiden. Op Linux en macOS heb je `CAP_NET_RAW` en `CAP_NET_ADMIN` of rootrechten nodig en op Windows beheerdersrechten (ARM64 wordt niet ondersteund).

**27**:

Met de nieuwe waarde `windows` voor [`engine`](/configuration/shared/tls/#engine) bij uitgaande TLS-verbindingen verloopt de TLS-handshake op Windows vanaf build 17763 via Schannel met SSPI.

Met de nieuwe waarde `apple` voor `engine` bij uitgaande TLS-verbindingen verloopt de TLS-handshake via `Network.framework`. Met de nieuwe waarde `apple` voor [`engine` van de HTTP-client](/configuration/shared/http-client/#engine) verlopen HTTP-verzoeken via `NSURLSession`.

**28**:

Met het nieuwe veld [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) start je een Tailscale SSH-server op poort 22 van het tailnet. De SSH-ACL in de beheerconsole van Tailscale bepaalt wie toegang heeft.

[Tailscale](/configuration/endpoint/tailscale/)-endpoints ondersteunen nu ook [Taildrop](https://tailscale.com/kb/1106/taildrop). Ontvangen bestanden worden opgeslagen in de map die je met [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) instelt. Je kunt bestanden verzenden en beheren via de grafische clients, het Dashboard of de opdracht `sing-box api`.

**29**:

sing-box biedt nu een [JSON Schema](/configuration/schema/) voor de configuratie, zodat compatibele editors automatisch kunnen aanvullen en valideren. Met het nieuwe veld `$schema` op het hoogste niveau kies je het schema dat bij de documentatie is gepubliceerd. Met de nieuwe opdracht `sing-box schema` genereer je een schema dat past bij het huidige uitvoerbare bestand en de bijbehorende buildtags.

**30**:

Het veld [`tag`](/configuration/rule-set/#tag) voor regelsets accepteert nu een lijst met tags. Zo kun je in één keer meerdere regelsets met dezelfde overige opties definiëren. In `path` of `url` wordt de plaatsaanduiding `{tag}` telkens vervangen door de betreffende tag. Met de nieuwe optie [`initial_path`](/configuration/rule-set/#initial_path) geef je de begininhoud van externe regelsets op.

**31**:

De nieuwe client [sing-box for Desktop](/clients/desktop/) biedt dezelfde gebruikservaring als de andere standaard grafische clients van sing-box. De client is beschikbaar voor Windows 10 en nieuwer (x64 / x86 / arm64) en Linux (x64 / arm64 / armv7l) via [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Er is een nieuwe versie van de iOS-client [sing-box for Apple](/clients/apple/) voor apparaten met een jailbreak. Je kunt deze als `.deb` downloaden via [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) voor iOS 15.0 en nieuwer met een rootless jailbreak. In tegenstelling tot de versies uit de App Store en TestFlight kan deze versie een [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) op het apparaat draaien en ondersteunt ze [selectie op proces](/configuration/route/rule/#process_name) in route- en DNS-regels.

**33**:

Linux-pakketten en Docker-images verschijnen nu via vier kanalen, namelijk `sing-box` / `latest` (stabiele versie), `sing-box-beta` / `latest-beta` (voorlopige versie van de stabiele tak), `sing-box-testing` / `latest-testing` (testing-tak) en `sing-box-oldstable` / `latest-oldstable` (vorige stabiele tak).

**34**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.14.0 ten minste Go 1.25 nodig.

#### 1.14.0-rc.5

* Oplossingen en verbeteringen

#### 1.13.21

* Oplossingen en verbeteringen

#### 1.14.0-rc.4

* Oplossingen en verbeteringen

#### 1.13.20

* Oplossingen en verbeteringen

#### 1.14.0-rc.2

* Clients voor Apple-platforms overgezet naar een nieuwe ontwikkelaarsaccount bij Apple **1**
* Oplossingen en verbeteringen

**1**:

De zelfstandige macOS-client neemt profielen en instellingen niet over. Zie [Migratie](/migration/#gegevens-van-de-zelfstandige-macos-client-migreren-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Oplossingen en verbeteringen

#### 1.13.19

* Oplossingen en verbeteringen

#### 1.14.0-beta.16

* Oplossingen en verbeteringen

#### 1.14.0-beta.15

* Opdracht `api` toegevoegd **1**
* Ondersteuning voor Taildrop toegevoegd **2**
* Optie `listen_port` toegevoegd aan het Tailscale-endpoint
* Oplossingen en verbeteringen

**1**:

De nieuwe opdracht `sing-box api` is een CLI-client voor de [API-service](/configuration/service/api/) en biedt dezelfde functies als de grafische clients en het Dashboard.

**2**:

[Tailscale](/configuration/endpoint/tailscale/)-endpoints ondersteunen nu [Taildrop](https://tailscale.com/kb/1106/taildrop), de functie van Tailscale voor het delen van bestanden. Ontvangen bestanden worden opgeslagen in de map die je met de nieuwe optie [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) instelt (standaard `Taildrop`). Je kunt bestanden verzenden en beheren via de grafische clients, het Dashboard of de nieuwe opdracht `sing-box api`.

#### 1.14.0-beta.14

* Oplossingen en verbeteringen

#### 1.13.18

* naiveproxy bijgewerkt naar v150.0.7871.63-1
* Oplossingen en verbeteringen

#### 1.14.0-beta.10

* Oplossingen en verbeteringen

#### 1.14.0-beta.7

* Nabootsing van de QUIC-vingerafdruk van Chrome toegevoegd aan Hysteria2 **1**
* quic-go bijgewerkt naar v0.61.0
* tailscale bijgewerkt naar v1.102.1
* gvisor bijgewerkt naar 20260727.0
* Oplossingen en verbeteringen

**1**:

Hysteria2-clients bootsen nu standaard de QUIC-handshake van Chrome na. Daardoor is het verkeer moeilijker te herkennen aan de vingerafdruk van de handshake. Omdat Chrome geen ondersteuning voor Ed25519 meldt, mislukt de handshake met servers die Ed25519-certificaten gebruiken. Zie [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Clientmetadata standaard weggelaten uit AnyTLS-verzoeken **1**
* naiveproxy bijgewerkt naar v150.0.7871.63-1
* Oplossingen en verbeteringen

**1**:

We hebben vastgesteld dat de AnyTLS-client metadata uploadt die **de opensourceserver niet gebruikt**. Volgens meldingen gebruiken sommige aanbieders deze gegevens om gebruikers te profileren en te discrimineren. We laten de metadata nu standaard leeg en je kunt ze zelf aanpassen. Zie [Clientmetadata van AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Clientmetadata standaard weggelaten uit AnyTLS-verzoeken **1**
* Oplossingen en verbeteringen

**1**:

We hebben vastgesteld dat de AnyTLS-client metadata uploadt die **de opensourceserver niet gebruikt**. Volgens meldingen gebruiken sommige aanbieders deze gegevens om gebruikers te profileren en te discrimineren. We laten de metadata nu standaard leeg en je kunt ze zelf aanpassen. Zie [Clientmetadata van AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Oplossingen en verbeteringen

#### 1.13.15

* Oplossingen en verbeteringen

#### 1.14.0-beta.2

* Ondersteuning voor [JSON Schema](/configuration/schema/) toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

sing-box biedt nu een JSON Schema voor de configuratie, zodat compatibele editors automatisch kunnen aanvullen en valideren. Met het nieuwe veld `$schema` op het hoogste niveau kies je het schema dat bij de documentatie is gepubliceerd. Met de nieuwe opdracht `sing-box schema` genereer je een schema dat past bij het huidige uitvoerbare bestand en de bijbehorende buildtags.

We hebben ook de JSON-editor in de grafische clients voor macOS, Android, Windows en Linux gebruiksvriendelijker gemaakt en automatische aanvulling op basis van het schema toegevoegd.

#### 1.14.0-beta.1

* Gedrag bij het toetsen aan regelsets gecorrigeerd voor gevallen waarin dit niet was vastgelegd **1**
* Ondersteuning voor parallelle evaluatie van DNS-antwoorden toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

De documentatie heeft het toetsen aan een regelset altijd beschreven als een samenvoeging van de velden uit de regels van de regelset met de regel die ernaar verwijst. Dit is echter alleen intuïtief als de regelset precies één regel van het type `default` zonder `invert` bevat. Alleen in dat geval worden de velden nu samengevoegd. Elke andere regelset waarnaar wordt verwezen, wordt behandeld als een `other field`. Er is dan een overeenkomst zodra een van de regels op zichzelf overeenkomt. In de aangepaste gevallen lag het eerdere gedrag feitelijk niet vast, ging het tegen de intuïtie in en was het moeilijk te begrijpen. Daarom beschouwen we deze wijziging als achterwaarts compatibel, behalve voor configuraties die werkten zonder dat de maker begreep waarom.

**2**:

Met de actie [`evaluate`](/configuration/dns/rule_action/#evaluate) kun je nu aan elk antwoord een `tag` toekennen. Zo kun je meerdere geëvalueerde antwoorden naast elkaar bewaren en er met een tag in een [`match_response`](/configuration/dns/rule/#match_response)-regel een kiezen. Met het nieuwe veld [`race`](/configuration/dns/rule_action/#race) kun je regels die van het antwoord afhangen parallel laten uitvoeren. De eerste regel die overeenkomt, wordt toegepast en de overige query’s worden geannuleerd. Met de nieuwe optie `speculative` kun je al query’s voor `evaluate` en `route` starten terwijl de parallelle regels nog worden geëvalueerd. Dat verkort de wachttijd, maar sommige query’s blijven mogelijk ongebruikt.

#### 1.14.0-alpha.50

* Interoperabiliteit van OpenVPN verbeterd **1**
* Interoperabiliteit van OpenConnect verbeterd **2**
* Ondersteuning voor de hostcontrole van Fortinet toegevoegd **3**
* Oplossingen en verbeteringen

**1**:

De OpenVPN-client en -server werken nu met meer bestaande installaties dankzij de modus met statische sleutels, extra oudere versleutelings- en hashalgoritmen en OpenVPN-compatibele controles op certificaatdoel, sleutelgebruik, uitgebreid sleutelgebruik en certificaatprofiel. Ze ondersteunen ook meer OpenVPN-opties voor tunneladressering, MSS-berekening, replayvensters, timers en het opnieuw onderhandelen over TLS. De nieuwe [OpenVPN-DNS-server](/configuration/dns/server/openvpn/) kan zowel moderne als oudere DNS-opties gebruiken die OpenVPN-servers doorgeven. De sing-box-server kan beide vormen doorgeven.

**2**:

De OpenConnect-client ondersteunt nu bestaande authenticatiesessies, OIDC Bearer-authenticatie, extra identiteitsvelden voor het platform en AnyConnect Mobile, en AnyConnect-compressie. Je kunt ook de MTU, DPD- en herverbindingsintervallen, TCP-keepalive, TLS-vertrouwensinstellingen en certificaatpinning instellen. De nieuwe [OpenConnect-DNS-server](/configuration/dns/server/openconnect/) kan doorgegeven split-DNS-resolvers gebruiken en, als je dit inschakelt, ook algemene resolvers die de server doorgeeft.

**3**:

Het endpoint [OpenConnect-client](/configuration/endpoint/openconnect/) kan nu via de nieuwe optie [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) resultaten van de hostcontrole van Fortinet indienen.

#### 1.14.0-alpha.48

* Ondersteuning voor SSO toegevoegd aan AnyConnect **1**
* Linux-ondersteuning toegevoegd aan de [desktopclient](/clients/desktop/) **2**
* Oplossingen en verbeteringen

**1**:

Het endpoint [OpenConnect-client](/configuration/endpoint/openconnect/) ondersteunt nu eenmalige aanmelding (SSO) bij Cisco AnyConnect-servers via de grafische clients van sing-box.

**2**:

De client [sing-box for Desktop](/clients/desktop/) is nu beschikbaar voor Linux (x64 / arm64 / armv7l) via [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Ondersteuning voor OpenVPN-client en -server toegevoegd **1**
* Ondersteuning voor de OpenConnect-client toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

De nieuwe endpoints [OpenVPN-client](/configuration/endpoint/openvpn-client/) en [OpenVPN-server](/configuration/endpoint/openvpn-server/) zijn compatibel met standaard OpenVPN-clients en -servers. Interactieve clientauthenticatie is beschikbaar via de grafische clients van sing-box en het [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Het nieuwe endpoint [OpenConnect-client](/configuration/endpoint/openconnect/) ondersteunt VPN-servers van Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure en Juniper Network Connect. Interactieve authenticatie is beschikbaar via de grafische clients van sing-box en het [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Ondersteuning voor meerdere tags toegevoegd aan regelsets **1**
* Nieuwe opties voor UDP-NAT toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

Het veld [`tag`](/configuration/rule-set/#tag) voor regelsets accepteert nu een lijst met tags. Zo kun je in één keer meerdere regelsets met dezelfde overige opties definiëren. In `path` of `url` wordt de plaatsaanduiding `{tag}` telkens vervangen door de betreffende tag.

**2**:

Met de nieuwe [UDP-NAT](/configuration/shared/udp-nat/)-velden [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) en [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) stel je het toewijzings- en filtergedrag van NAT en het maximale aantal UDP-NAT-sessies in voor de TUN- en TProxy-inbounds en het WireGuard-endpoint.

#### 1.14.0-alpha.45

* Windows-client verbeterd **1**
* Oplossingen en verbeteringen

**1**:

De [Windows-client](/clients/desktop/) heeft nu een updateprogramma en ondersteunt de ingebouwde deelfunctie van Windows voor sing-box-profielen en JSON-bestanden. De Tailscale SSH-terminal is gerepareerd. De [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) kan in de grafische client nu sessies voor elke lokale gebruiker openen. In de opdrachtregelclient blijft dit beperkt tot de gebruiker waaronder sing-box draait. Configuraties die rechten gebruiken die geen verband houden met netwerken, worden nu standaard geweigerd. Je kunt ze toestaan in de onveilige modus.

#### 1.14.0-alpha.44

* Introductie van onze [nieuwe Windows-client](/clients/desktop/) **1**
* Oplossingen en verbeteringen

**1**:

De nieuwe [Windows-client](/clients/desktop/) biedt dezelfde gebruikservaring als de andere standaard grafische clients van sing-box. De client is beschikbaar voor Windows 10 en nieuwer (x64 / x86 / arm64). Je kunt het installatieprogramma downloaden via [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Ondersteuning voor netwerknaamruimten toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Met de nieuwe optie [`network_namespaces`](/configuration/network-namespace/) definieer je Linux-netwerknaamruimten voor inbounds en outbounds. Je verwijst er met een tag naar vanuit het nieuwe TUN-veld [`netns`](/configuration/inbound/tun/#netns) en de bestaande velden `netns` van [Luistervelden](/configuration/shared/listen/#netns) en [Verbindingsvelden](/configuration/shared/dial/#netns).

Het type [`unshare`](/configuration/network-namespace/unshare/) maakt de naamruimte bij het opstarten aan zonder dat er rootrechten nodig zijn. Zo kan sing-box zonder rootrechten een TUN-interface (inclusief `auto_route` en `auto_redirect`) aanbieden in een naamruimte die je met `nsenter` kunt openen.

#### 1.14.0-alpha.42

* Oplossingen en verbeteringen

#### 1.14.0-alpha.41

* Ondersteuning voor de bridge-outbound toegevoegd op Windows **1**
* Ondersteuning voor `preferred_by` toegevoegd aan de bridge-outbound **2**
* Optie toegevoegd om de IP-versie voor Hysteria2-realmverbindingen te beperken **3**
* Poorttoewijzing toegevoegd voor Hysteria2-realmverbindingen **4**
* Oplossingen en verbeteringen

**1**:

De outbound [`bridge`](/configuration/outbound/bridge/) wordt nu op Windows ondersteund via WinDivert. Hiervoor heb je beheerdersrechten nodig.

**2**:

De outbound [`bridge`](/configuration/outbound/bridge/) werkt nu met het routeregelitem [`preferred_by`](/configuration/route/rule/#preferred_by). We raden aan `preferred_by` als voorwaarde te gebruiken in de regel `route`. Dit regelitem kan alleen bij de [voorafgaande regelcontrole](/configuration/shared/pre-match/) overeenkomen en sluit lokale adressen uit die niet routeerbaar zijn.

**3**:

Met het nieuwe inbound- en outboundveld [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) beperk je realmverbindingen (STUN, hole punching en het resulterende QUIC-pad) tot één IP-versie.

**4**:

Met het nieuwe inbound- en outboundveld [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) houd je via UPnP of NAT-PMP een UDP-poorttoewijzing op de lokale gateway in stand. Hierdoor werkt hole punching betrouwbaarder achter gateways die dit ondersteunen.

#### 1.14.0-alpha.40

* Bridge-outbound toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

De nieuwe outbound `bridge` is de L3-tegenhanger van `direct`. Deze stuurt L3-verkeer (TCP, UDP en ICMP) van een TUN-interface of andere L3-endpoints rechtstreeks via een netwerkinterface naar buiten, zonder omzetting van L3 naar L4. Hiervoor zijn verhoogde rechten nodig. Deze functie wordt ondersteund op Linux, macOS, Android met roottoegang en iOS met jailbreak.

Zie [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Ondersteuning voor doorsturen op laag 3 toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Voortbouwend op de ondersteuning voor ICMP-proxy’s uit sing-box 1.13.0 kan sing-box nu TCP- en UDP-verkeer van L3-inbounds (TUN, WireGuard en Tailscale) rechtstreeks op laag 3 doorsturen naar WireGuard- en Tailscale-endpoints, zonder omzetting van L3 naar L4.

Zie [Voorafgaande regelcontrole](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Ondersteuning voor het Snell-protocol toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Surge denkt dat [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) onopgemerkt kan blijven door de broncode gesloten te houden en de verspreiding te beperken, maar dat is in 2026 al onmogelijk. Snell heeft nog steeds voordelen die andere protocollen met willekeurig ogend verkeer missen, zoals multiplexing met volledige TCP-semantiek en variatie in verkeerskenmerken. Om het wiel niet opnieuw uit te vinden, hebben we [Snell in Go geïmplementeerd](https://github.com/SagerNet/sing-snell). Onze implementatie biedt alle functies behalve de QUIC-proxy van v5, gedraagt zich zo veel mogelijk als de officiële implementatie en presteert minstens even goed.

Zie [Snell-inbound](/configuration/inbound/snell/) en [Snell-outbound](/configuration/outbound/snell/).

#### 1.13.14

* Oplossingen en verbeteringen

#### 1.14.0-alpha.33

* Versie voor iOS-apparaten met jailbreak toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Er is een nieuwe versie van de iOS-client [sing-box for Apple](/clients/apple/) voor apparaten met een jailbreak. Je kunt deze als `.deb` downloaden via [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) voor iOS 15.0 en nieuwer met een rootless jailbreak. In tegenstelling tot de versies uit de App Store en TestFlight kan deze versie een [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) op het apparaat draaien en ondersteunt ze [selectie op proces](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` enzovoort) in route- en DNS-regels.

#### 1.14.0-alpha.32

* Ondersteuning voor het Dashboard toegevoegd aan de API-service **1**
* USB/IP-service toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

De [sing-box API-service](/configuration/service/api/) kan nu [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) downloaden, bijwerken en rechtstreeks via de eigen listener aanbieden. Je stelt dit in met de nieuwe optie [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Met de nieuwe services [USB/IP-server](/configuration/service/usbip-server/) en [USB/IP-client](/configuration/service/usbip-client/) kun je USB-apparaten exporteren en importeren via het [USB/IP](https://usbip.sourceforge.net/)-protocol. Ze zijn gebaseerd op [sing-usbip](https://github.com/SagerNet/sing-usbip), dat hotplugging toevoegt en compatibel blijft met standaard USB/IP. Lokale apparaten die je in de configuratie selecteert (`provider: default`), exporteer je via de CLI op Linux, Windows en macOS. Hiervoor zijn verhoogde rechten nodig. Op macOS heb je ook een CGO-build nodig en moet System Integrity Protection zijn uitgeschakeld. Bij `provider: dynamic` leveren de grafische clients voor macOS en Android of het [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) de apparaten tijdens de uitvoering aan via de API-service.

#### 1.14.0-alpha.31

* Oplossingen en verbeteringen

#### 1.14.0-alpha.30

* Introductie van de sing-box API-service **1**
* Bediening op afstand geïntroduceerd voor Apple-platforms en Android **2**
* Introductie van het sing-box Dashboard **3**
* Oplossingen en verbeteringen

**1**:

De nieuwe [sing-box API-service](/configuration/service/api/) is een gRPC-server waarmee je de actieve sing-box-instantie kunt bewaken en bedienen. De service biedt dezelfde interface die de grafische clients lokaal gebruiken voor de servicestatus, logboeken, outboundgroepen (selectie en URL-tests), de Clash-modus, het volgen van verbindingen en hulpmiddelen zoals netwerkkwaliteitstests, STUN-tests en Tailscale-bewerkingen.

**2**:

Met de grafische clients voor Apple-platforms en Android kun je nu sing-box-instanties op afstand bedienen als de API-service daar actief is. Je beheert de externe servers (URL en geheime sleutel) in de instellingen. Je kunt vervolgens op de pagina’s voor het dashboard, logboeken, verbindingen, groepen en hulpmiddelen schakelen tussen de lokale service en externe instanties.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) is een nieuwe webclient voor de API-service die vrijwel dezelfde gebruikservaring biedt als de grafische clients. Er is een openbare instantie beschikbaar op <http://sing-box-dashboard.sagernet.org> (verkorte link dash.sing-box.app).

#### 1.14.0-alpha.29

* Oplossingen en verbeteringen

#### 1.13.13

* Oplossingen en verbeteringen

#### 1.14.0-alpha.27

* Tailscale SSH-server toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Met het nieuwe veld [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) van [Tailscale](/configuration/endpoint/tailscale/)-endpoints start je een Tailscale SSH-server op poort 22 van het tailnet. De SSH-ACL in de beheerconsole van Tailscale regelt de toegang en koppelt elke verbinding aan een lokale gebruiker. Het gedrag verschilt per platform. iOS en tvOS worden nog niet ondersteund. De waarde kan `true` zijn (gelijk aan `{ "enabled": true }`) of een object waarmee je ook [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) en [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) instelt.

#### 1.14.0-alpha.26

* Gecko-obfuscatie toegevoegd aan Hysteria2 **1**
* Oplossingen en verbeteringen

**1**:

Naast het bestaande `salamander` is `gecko` toegevoegd als nieuw obfuscatietype voor QUIC-verkeer van de [Hysteria2-inbound](/configuration/inbound/hysteria2/#obfstype) en [-outbound](/configuration/outbound/hysteria2/#obfstype). Voor Gecko kun je de velden [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (standaard 512) en [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (standaard 1200) instellen.

#### 1.14.0-alpha.25

* Verbindingsvelden van Tailscale-endpoints niet langer verouderd en `control_http_client` verwijderd **1**
* Oplossingen en verbeteringen

**1**:

Het veld `control_http_client` dat in `1.14.0-alpha.13` aan [Tailscale](/configuration/endpoint/tailscale/)-endpoints is toegevoegd, is verwijderd. De [verbindingsvelden](/configuration/endpoint/tailscale/#verbindingsvelden-dial-fields) gelden niet meer als verouderd.

#### 1.13.12

* naiveproxy bijgewerkt naar v148.0.7778.96-1
* Oplossingen en verbeteringen

#### 1.14.0-alpha.22

* Hysteria Realm-service en ondersteuning voor NAT-traversal in Hysteria2 toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

De nieuwe [Hysteria Realm-service](/configuration/service/hysteria-realm/) brengt clients en servers met elkaar in contact voor NAT-traversal in Hysteria2. Hysteria2-servers achter NAT registreren zich bij de realm via het nieuwe inboundveld [`realm`](/configuration/inbound/hysteria2/#realm). Met het nieuwe outboundveld [`realm`](/configuration/outbound/hysteria2/#realm) maken clients via de realm verbinding met deze servers.

#### 1.14.0-alpha.21

* DNS-modus voor TUN instelbaar gemaakt en standaard onderschepping van DNS-verkeer op de interface ingeschakeld **1**
* mDNS-server toegevoegd **2**
* DNS-regelitem `preferred_by` toegevoegd **3**
* Hostnaamomzetting via de buurresolver toegevoegd aan de lokale DNS-server **4**
* NaiveProxy bijgewerkt naar 148.0.7778.96-1
* Meer methoden voor TLS-spoofing en ondersteuning voor routeregelacties toegevoegd **5**
* Oplossingen en verbeteringen

**1**:

De TUN-inbound heeft nu de opties [`dns_mode`](/configuration/inbound/tun/#dns_mode) en [`dns_address`](/configuration/inbound/tun/#dns_address). De standaardmodus `hijack` stelt nu de DNS van de interface in via het platform (`systemd-resolved` op Linux en DNS per interface op Windows en Apple-platforms). Ook wordt DNS-verkeer op platformniveau onderschept via een `iproute2`-regel op Linux, DNAT met nftables als `auto_redirect` is ingeschakeld en WFP-filters op Windows als `strict_route` is ingeschakeld.

**2**:

De nieuwe [mDNS-server](/configuration/dns/server/mdns/) verstuurt query’s via multicast op het lokale netwerk. De standaard [lokale DNS-server](/configuration/dns/server/local/) verwerkt ook `*.local.` en omgekeerde DNS-query’s voor link-localzones van IPv4 en IPv6.

**3**:

Het nieuwe DNS-regelitem [`preferred_by`](/configuration/dns/rule/#preferred_by) komt overeen met domeinen die de vermelde DNS-servers als voorkeursnamen beschouwen. Ondersteunde servertypen zijn `hosts`, `local`, `mdns`, `tailscale` en `resolved`. De voorbeeldpagina’s voor [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) en [Resolved](/configuration/dns/server/resolved/) gebruiken nu dit regelitem ter vervanging van de combinatie `evaluate` + `ip_accept_any` + `respond`.

**4**:

De lokale DNS-server heeft nu de optie [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Voor elk opgegeven achtervoegsel (beginnend met `.`) beantwoordt de [buurresolver](/configuration/shared/neighbor/) de A/AAAA-query’s voor hostnamen met één label onder dat achtervoegsel. Deze query’s gaan dan niet naar de upstreamserver. Een voorbeeld is `[".", ".lan"]`.

**5**:

De [spoofingmethoden](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` en `wrong-timestamp` zijn toegevoegd. Met de nieuwe velden [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) en [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) voor routeregelacties kun je TLS-spoofing per regel instellen zonder TLS-instellingen voor de outbound.

#### 1.14.0-alpha.20

* Oplossingen en verbeteringen

#### 1.14.0-alpha.19

* Opmerkingen blijven behouden bij het opmaken
* Opties voor versleutelings-, MAC- en sleuteluitwisselingsalgoritmen toegevoegd aan de SSH-outbound **1**
* Time-outopties voor DNS-query’s toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

Zie [SSH](/configuration/outbound/ssh/#cipher).

**2**:

[`dns.timeout`](/configuration/dns/#timeout) is toegevoegd. Je kunt de waarde per query overschrijven via de [DNS-regelactie](/configuration/dns/rule_action/#timeout) en de [routeregelactie `resolve`](/configuration/route/rule_action/#timeout). Ook heeft [`domain_resolver`](/configuration/shared/dial/#domain_resolver) nu een veld `timeout`.

#### 1.14.0-alpha.18

* TLS-engine van Windows toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Met de nieuwe waarde `windows` voor [`engine`](/configuration/shared/tls/#engine) bij uitgaande TLS-verbindingen verloopt de TLS-handshake via Schannel met SSPI. Dit is alleen beschikbaar vanaf Windows-build 17763 (Windows 10 versie 1809, Windows Server 2019 of nieuwer). Onderhandeling over TLS 1.3 is alleen mogelijk vanaf Windows 11 of Windows Server 2022.

#### 1.13.11

* Probleem met het opzoeken van processen sinds 1.13.9 opgelost
* Oplossingen en verbeteringen

#### 1.14.0-alpha.16

* Ondersteuning voor ACME-profielen voor IP-adrescertificaten toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Zie [ACME-certificaatprovider](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Probleem met het opzoeken van processen sinds 1.13.9 opgelost

#### 1.14.0-alpha.15

* Ondersteuning voor zoekdomeinen toegevoegd aan Tailscale DNS **1**
* Oplossingen en verbeteringen

**1**:

Zie [Tailscale-DNS-server](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Oplossingen en verbeteringen

#### 1.14.0-alpha.13

* Eén gemeenschappelijke HTTP-client ingevoerd **1**
* HTTP- en TLS-engines van Apple toegevoegd **2**
* Parameters voor HTTP/2 en QUIC op elkaar afgestemd **3**
* TLS-spoofing toegevoegd **4**
* Oplossingen en verbeteringen

**1**:

Met de nieuwe optie [`http_clients`](/configuration/shared/http-client/) op het hoogste niveau definieer je herbruikbare HTTP-clients (engine, versie, dialer, TLS en parameters voor HTTP/2 en QUIC). Onderdelen die uitgaande HTTP-verzoeken versturen, zoals externe regelsets, de certificaatproviders voor ACME en Cloudflare Origin CA `verify_client_url` van DERP en `control_http_client` van Tailscale, accepteren nu een inline HTTP-clientobject of de tag van een vermelding in `http_clients`. Hiermee vervallen de afzonderlijke velden voor verbindingsopbouw en TLS in elk onderdeel.

Met [`route.default_http_client`](/configuration/route/#default_http_client) kies je de standaard-HTTP-client voor externe regelsets. Laat je dit veld leeg, dan wordt de eerste vermelding in `http_clients` gebruikt. De oude terugvaloptie (de standaardoutbound gebruiken als `http_clients` helemaal leeg is) is verouderd en wordt in sing-box 1.16.0 verwijderd, samen met de oude optie `download_detour` voor externe regelsets en de oude verbindingsvelden van Tailscale-endpoints.

**2**:

Op Apple-platforms kun je de nieuwe engine `apple` op twee plaatsen onafhankelijk van elkaar gebruiken.

* Met [`engine` van de HTTP-client](/configuration/shared/http-client/#engine) verlopen HTTP-verzoeken via `NSURLSession`.
* Met [`engine`](/configuration/shared/tls/#engine) voor uitgaande TLS-verbindingen gebruikt de client `Network.framework` voor de TLS-handshake bij rechtstreekse TCP-verbindingen.

Voor beide engines gelden platformbeperkingen. Die staan bij de betreffende velden vermeld.

**3**:

Outbounds op basis van QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) en [TUIC](/configuration/outbound/tuic/)) en HTTP-clients die HTTP/2 of HTTP/3 gebruiken, delen nu de parameters (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` en `disable_path_mtu_discovery`) voor [HTTP/2](/configuration/shared/http2/) en [QUIC](/configuration/shared/quic/).

Hiermee zijn de velden `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` en `disable_mtu_discovery` voor het afstellen van Hysteria v1 verouderd. Ze worden in sing-box 1.16.0 verwijderd.

**4**:

De velden [`spoof`](/configuration/shared/tls/#spoof) en [`spoof_method`](/configuration/shared/tls/#spoof_method) voor uitgaande TLS-verbindingen zijn toegevoegd. Als de functie is ingeschakeld, wordt vóór de echte handshake een vervalst ClientHello-bericht met een toegestane SNI verstuurd om tussenliggende apparaten die op SNI filteren te misleiden. Op Linux en macOS heb je `CAP_NET_RAW` en `CAP_NET_ADMIN` of rootrechten nodig en op Windows beheerdersrechten (ARM64 wordt niet ondersteund). Een IP-adres als servernaam wordt geweigerd.

#### 1.14.0-alpha.12

* Fake-IP-DNS-server geeft nu SUCCESS terug als het adrestype niet is geconfigureerd
* Oplossingen en verbeteringen

#### 1.13.8

* naiveproxy bijgewerkt naar v147.0.7727.49-1
* Fake-IP-DNS-server geeft nu SUCCESS terug als het adrestype niet is geconfigureerd
* Oplossingen en verbeteringen

#### 1.14.0-alpha.11

* Optimistische DNS-cache toegevoegd **1**
* NaiveProxy bijgewerkt naar 147.0.7727.49
* Oplossingen en verbeteringen

**1**:

De optimistische DNS-cache geeft een verlopen antwoord uit de cache direct terug en vernieuwt het op de achtergrond. Zo nemen de langste wachttijden bij herhaalde query’s af. Je schakelt de functie in met [`optimistic`](/configuration/dns/#optimistic) in de DNS-opties. Met de nieuwe cachebestandsoptie [`store_dns`](/configuration/experimental/cache-file/#store_dns) blijft de cache ook na een herstart behouden. Bij DNS-regelacties en de routeregelactie `resolve` kun je ook per query het veld [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) instellen.

Hiermee zijn de DNS-optie `independent_cache` en de cachebestandsoptie `store_rdrc` (vervangen door `store_dns`) verouderd. Beide worden in sing-box 1.16.0 verwijderd. Zie [Migratie](/migration/#onafhankelijke-dns-cache-migreren-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* DNS-regelactie `evaluate` en velden voor het vergelijken van antwoorden toegevoegd **1**
* `ip_version` en `query_type` gelden nu ook voor interne DNS-query’s **2**
* Regelitem `package_name_regex` toegevoegd aan routeregels, DNS-regels en headless-regels **3**
* cloudflared-inbound toegevoegd **4**
* Oplossingen en verbeteringen

**1**:

De velden [`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) en [`response_extra`](/configuration/dns/rule/#response_extra) toetsen het geëvalueerde DNS-antwoord aan de opgegeven criteria. Je schakelt ze in met het nieuwe veld [`match_response`](/configuration/dns/rule/#match_response). Een voorafgaande DNS-regelactie [`evaluate`](/configuration/dns/rule_action/#evaluate) vult de velden in. Een actie [`respond`](/configuration/dns/rule_action/#respond) kan het geëvalueerde antwoord ook rechtstreeks teruggeven.

De oude adresfiltervelden (`ip_cidr` en `ip_is_private` zonder `match_response`) in DNS-regels, de optie `strategy` voor DNS-regelacties en het DNS-regelitem `rule_set_ip_cidr_accept_empty` zijn hiermee verouderd. Alle drie worden in sing-box 1.16.0 verwijderd. Zie [Migratie](/migration/#velden-voor-adresfilters-migreren-naar-antwoordmatching-migrate-address-filter-fields-to-response-matching).

**2**:

De velden `ip_version` en `query_type` in DNS-regels en `query_type` in regelsets waarnaar wordt verwezen, gelden nu bij elke evaluatie van DNS-regels. Dit geldt ook voor interne domeinnaamomzettingen zonder specifieke DNS-server (bijvoorbeeld een routeregelactie `resolve` waarvoor `server` niet is ingesteld). Je kunt deze velden niet meer in dezelfde DNS-configuratie combineren met de oude DNS-velden die in **1** als verouderd zijn aangemerkt. Bij het opstarten wordt zo’n configuratie geweigerd. Zie [Migratie](/migration/#gedragswijzigingen-voor-ip_version-en-query_type-in-dns-regels-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Zie [Routeregel](/configuration/route/rule/#package_name_regex), [DNS-regel](/configuration/dns/rule/#package_name_regex) en [Headless-regel](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Zie [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Oplossingen en verbeteringen

#### 1.13.6

* Oplossingen en verbeteringen

#### 1.14.0-alpha.8

* BBR-profiel en willekeurige intervallen tussen poortwisselingen toegevoegd aan Hysteria2 **1**
* Oplossingen en verbeteringen

**1**:

Zie [Hysteria2-inbound](/configuration/inbound/hysteria2/#bbr_profile) en [Hysteria2-outbound](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Oplossingen en verbeteringen

#### 1.14.0-alpha.7

* Oplossingen en verbeteringen

#### 1.13.4

* Oplossingen en verbeteringen

#### 1.14.0-alpha.4

* ACME-ondersteuning ondergebracht in het systeem voor certificaatproviders **1**
* Certificaatprovider voor Cloudflare Origin CA toegevoegd **2**
* Certificaatprovider voor Tailscale toegevoegd **3**
* Oplossingen en verbeteringen

**1**:

Zie [Certificaatprovider](/configuration/shared/certificate-provider/) en [Migratie](/migration/#inline-acme-migreren-naar-certificaatprovider-migrate-inline-acme-to-certificate-provider).

**2**:

Zie [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Zie [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* APK-pakketten voor OpenWrt en Alpine toegevoegd aan de release **1**
* Ondersteuning voor macOS 10.13 High Sierra teruggebracht **2**
* WebSocket-ondersteuning voor de Responses API toegevoegd aan de OCM-service **3**
* Oplossingen en verbeteringen

**1**:

APK-bestanden voor Alpine hebben `linux` in de bestandsnaam om ze te onderscheiden van OpenWrt-APK’s met het voorvoegsel `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

De uitvoerbare bestanden voor oudere macOS-versies (met het achtervoegsel `-legacy-macos-10.13`) ondersteunen nu macOS 10.13 High Sierra. Ze zijn gebouwd met Go 1.25 en patches van [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Zie [OCM](/configuration/service/ocm).

#### 1.12.24

* Oplossingen en verbeteringen

#### 1.14.0-alpha.2

* APK-pakketten voor OpenWrt en Alpine toegevoegd aan de release **1**
* Ondersteuning voor macOS 10.13 High Sierra teruggebracht **2**
* WebSocket-ondersteuning voor de Responses API toegevoegd aan de OCM-service **3**
* Oplossingen en verbeteringen

**1**:

APK-bestanden voor Alpine hebben `linux` in de bestandsnaam om ze te onderscheiden van OpenWrt-APK’s met het voorvoegsel `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

De uitvoerbare bestanden voor oudere macOS-versies (met het achtervoegsel `-legacy-macos-10.13`) ondersteunen nu macOS 10.13 High Sierra. Ze zijn gebouwd met Go 1.25 en patches van [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Zie [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Regelitems `source_mac_address` en `source_hostname` toegevoegd **1**
* TUN-opties `include_mac_address` en `exclude_mac_address` toegevoegd **2**
* NaiveProxy bijgewerkt naar 145.0.7632.159 **3**
* Oplossingen en verbeteringen

**1**:

Nieuwe regelitems om LAN-apparaten op MAC-adres en hostnaam te herkennen via buurresolutie. Dit wordt ondersteund op Linux en macOS en in de grafische clients voor Android en macOS.

Zie [Routeregel](/configuration/route/rule/#source_mac_address), [DNS-regel](/configuration/dns/rule/#source_mac_address) en [Buurresolutie](/configuration/shared/neighbor/).

**2**:

Je kunt TUN-routering op basis van het MAC-adres beperken tot bepaalde apparaten of apparaten ervan uitsluiten. Dit wordt alleen ondersteund op Linux als `auto_route` en `auto_redirect` zijn ingeschakeld.

Zie [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Deze update van de Chromium-code wordt onderhouden door Project S en is geen officiële update van NaiveProxy.

#### 1.13.2

* Oplossingen en verbeteringen

#### 1.13.1

* Oplossingen en verbeteringen

#### 1.12.14

* Oplossingen uit nieuwere versies overgenomen

#### 1.13.0

Belangrijke wijzigingen sinds 1.12

* NaiveProxy-outbound toegevoegd **1**
* Ondersteuning voor voorafgaande regelcontrole toegevoegd aan `auto_redirect` **2**
* `auto_redirect` verbeterd **3**
* Certificaatoptie voor Chrome Root Store toegevoegd **4**
* Nieuwe opties toegevoegd voor providers van ACME DNS-01-challenges **5**
* Ondersteuning voor wifistatus toegevoegd op Linux en Windows **6**
* TLS-opties toegevoegd voor curvevoorkeuren, pinning van de SHA-256-hash van de openbare sleutel, mTLS en `query_server_name` voor ECH **7**
* Ondersteuning voor kTLS toegevoegd **8**
* Proxyondersteuning voor ICMP-echoverzoeken (ping) toegevoegd **9**
* Regelitems `interface_address`, `network_interface_address` en `default_interface_address` toegevoegd **10**
* Routeregelitem `preferred_by` toegevoegd **11**
* DNS-server `local` verbeterd **12**
* Opties `disable_tcp_keep_alive`, `tcp_keep_alive` en `tcp_keep_alive_interval` toegevoegd aan de luister- en verbindingsvelden **13**
* Optie `bind_address_no_port` toegevoegd aan de verbindingsvelden **14**
* Opties voor de systeeminterface, relayserver en het aankondigen van tags toegevoegd aan het Tailscale-endpoint **15**
* Claude Code Multiplexer-service toegevoegd **16**
* OpenAI Codex Multiplexer-service toegevoegd **17**
* Grafische interface herzien op Apple-platforms en Android
* Ondersteuning voor het delen van configuraties via [QRS](https://github.com/qifi-dev/qrs) toegevoegd op Apple-platforms en Android
* Ondersteuning voor het tegengaan van VPN-detectie via Xposed toegevoegd op Android
* Ondersteuning voor go1.23 beëindigd **18**
* Ondersteuning voor Android 5.0 beëindigd **19**
* uTLS bijgewerkt naar v1.8.2 **20**
* quic-go bijgewerkt naar v0.59.0
* gVisor bijgewerkt naar v20250811
* Tailscale bijgewerkt naar v1.92.4

**1**:

De NaiveProxy-outbound ondersteunt nu QUIC, ECH, UDP over TCP en instelbare congestiecontrole voor QUIC.

Alleen beschikbaar op Apple-platforms, Android, Windows en enkele Linux-architecturen. Elke Windows-release bevat `libcronet.dll`. Zorg dat dit bestand in dezelfde map staat als `sing-box.exe` of in een map die in `PATH` staat.

Zie [NaiveProxy-outbound](/configuration/outbound/naive/).

**2**:

Met `auto_redirect` kun je verbindingen nu op basis van routeregels buiten sing-box om laten lopen.

Hiervoor is de nieuwe regelactie `bypass` toegevoegd. Als de regel bij de voorafgaande controle overeenkomt, wordt de verbinding rechtstreeks buiten sing-box om opgezet.

Deze functie vereist Linux met `auto_redirect` ingeschakeld.

Zie [Voorafgaande regelcontrole](/configuration/shared/pre-match/) en [Regelactie](/configuration/route/rule_action/#bypass).

**3**:

Om compatibiliteitsproblemen op te lossen, weigert `auto_redirect` nu standaard MPTCP-verbindingen. Met de nieuwe optie `exclude_mptcp` kun je deze verbindingen buiten sing-box om laten lopen.

Er is een terugvalregel voor iproute2 toegevoegd die na de standaardregels van het systeem (32766 voor main, 32767 voor default) wordt gecontroleerd. Als de systeemtabellen geen route bevatten, wordt het verkeer via de routeringstabel van sing-box geleid. Je kunt de regelindex aanpassen met `auto_redirect_iproute2_fallback_rule_index` (standaard 32768).

Zie [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Naast `mozilla` kun je nu `chrome` als certificaatarchief kiezen. Beide archieven filteren certificaten van in China gevestigde certificaatautoriteiten eruit.

Zie [Certificaat](/configuration/certificate/#store).

**5**:

Zie [DNS-01-challenge](/configuration/shared/dns01_challenge/).

**6**:

sing-box kan nu de wifistatus op Linux en Windows bijhouden voor routeregels op basis van `wifi_ssid` en `wifi_bssid`.

Zie [Wifistatus](/configuration/shared/wifi-state/).

**7**:

Zie [TLS](/configuration/shared/tls/).

**8**:

De opties `kernel_tx` en `kernel_rx` zijn toegevoegd voor inkomende TLS-verbindingen. Hiermee kun je op Linux 5.1 en nieuwer met TLS 1.3 de TLS-verwerking via `splice(2)` aan de kernel overlaten.

Zie [TLS](/configuration/shared/tls/).

**9**:

sing-box kan nu ICMP-echoverzoeken (ping) via een proxy doorsturen. Voor routeregels is het nieuwe netwerktype `icmp` beschikbaar. Dit werkt van TUN-, WireGuard- en Tailscale-inbounds naar Direct-, WireGuard- en Tailscale-outbounds. Ook de actie `reject` kan ICMP-echoverzoeken beantwoorden.

**10**:

Nieuwe regelitems om te filteren op IP-adressen van interfaces zijn beschikbaar in routeregels, DNS-regels en regelsets.

**11**:

Komt overeen met de voorkeursroutes van outbounds. Voor Tailscale zijn dit de MagicDNS-domeinen en toegestane IP-adressen van peers. Voor WireGuard zijn het de toegestane IP-adressen van peers.

**12**:

De DNS-server `local` gebruikt nu de ingebouwde naamomzetting van het platform, met `getaddrinfo`/libresolv op Apple-platforms en systemd-resolved via D-Bus op Linux. Met de nieuwe optie `prefer_go` schakel je dit uit.

Zie [Lokale DNS](/configuration/dns/server/local/).

**13**:

De standaardwachttijd voor het eerste TCP-keepalivepakket is verlaagd van 10 naar 5 minuten.

Zie [Verbindingsvelden](/configuration/shared/dial/#tcp_keep_alive).

**14**:

De Linux-socketoptie `IP_BIND_ADDRESS_NO_PORT` wordt nu ondersteund bij expliciete binding aan een bronadres.

Hierdoor kunnen meerdere verbindingen dezelfde bronpoort gebruiken. Zo schaalt de proxy beter bij veel gelijktijdige verbindingen.

Zie [Verbindingsvelden](/configuration/shared/dial/#bind_address_no_port).

**15**:

Het Tailscale-endpoint kan nu een TUN-interface op systeemniveau aanmaken om verkeer rechtstreeks af te handelen. Voor inkomende relayverbindingen zijn de nieuwe opties `relay_server_port` en `relay_server_static_endpoints` beschikbaar. Met de nieuwe optie `advertise_tags` kondig je ACL-tags aan.

Zie [Tailscale-endpoint](/configuration/endpoint/tailscale/).

**16**:

Met de service CCM (Claude Code Multiplexer) heb je via zelfgekozen tokens op afstand toegang tot je lokale Claude Code-abonnement. Externe clients hebben daardoor geen OAuth-authenticatie nodig.

Zie [CCM](/configuration/service/ccm).

**17**:

Zie [OCM](/configuration/service/ocm).

**18**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.13.0 ten minste Go 1.24 nodig.

**19**:

Vanwege onderhoudsproblemen is sing-box 1.13.0 de laatste versie die Android 5.0 ondersteunt, en dan alleen via een aparte build voor oudere apparaten (met het achtervoegsel `-legacy-android-5`).

Voor zelfstandige uitvoerbare bestanden is de minimale Android-versie verhoogd naar Android 6.0, omdat Termux Android 7.0 of nieuwer vereist.

**20**:

Deze update herstelt de ontbrekende padding-extensie in vingerafdrukken van Chrome 120 en nieuwer.

Ook is de documentatie bijgewerkt met een waarschuwing over zwakke plekken in uTLS die herkenning via vingerafdrukken mogelijk maken. Vanwege fundamentele beperkingen in de architectuur raden we uTLS af voor het omzeilen van censuur. Gebruik NaiveProxy om herkenning via TLS-vingerafdrukken tegen te gaan.

#### 1.12.23

* Oplossingen en verbeteringen

#### 1.13.0-rc.5

* Ondersteuning voor `mipsle`, `mips64le`, `riscv64` en `loong64` toegevoegd aan de NaiveProxy-outbound

#### 1.12.22

* Oplossingen en verbeteringen

#### 1.13.0-rc.3

* Oplossingen en verbeteringen

#### 1.12.21

* Oplossingen en verbeteringen

#### 1.13.0-rc.2

* Oplossingen en verbeteringen

#### 1.12.20

* Oplossingen en verbeteringen

#### 1.13.0-rc.1

* Oplossingen en verbeteringen

#### 1.12.19

* Oplossingen en verbeteringen

#### 1.13.0-beta.8

* Terugvalregel voor routering toegevoegd aan `auto_redirect` **1**
* Oplossingen en verbeteringen

**1**:

Er is een terugvalregel voor iproute2 toegevoegd die na de standaardregels van het systeem (32766 voor main, 32767 voor default) wordt gecontroleerd. Als de systeemtabellen geen route bevatten, wordt het verkeer via de routeringstabel van sing-box geleid.

Je kunt de regelindex aanpassen met `auto_redirect_iproute2_fallback_rule_index` (standaard 32768).

#### 1.12.18

* Terugvalregel voor routering toegevoegd aan `auto_redirect` **1**
* Oplossingen en verbeteringen

**1**:

Er is een terugvalregel voor iproute2 toegevoegd die na de standaardregels van het systeem (32766 voor main, 32767 voor default) wordt gecontroleerd. Als de systeemtabellen geen route bevatten, wordt het verkeer via de routeringstabel van sing-box geleid.

Je kunt de regelindex aanpassen met `auto_redirect_iproute2_fallback_rule_index` (standaard 32768).

#### 1.13.0-beta.6

* uTLS bijgewerkt naar v1.8.2 **1**
* Oplossingen en verbeteringen

**1**:

Deze update herstelt de ontbrekende padding-extensie in vingerafdrukken van Chrome 120 en nieuwer.

Ook is de documentatie bijgewerkt met een waarschuwing over zwakke plekken in uTLS die herkenning via vingerafdrukken mogelijk maken. Vanwege fundamentele beperkingen in de architectuur raden we uTLS af voor het omzeilen van censuur. Gebruik NaiveProxy om herkenning via TLS-vingerafdrukken tegen te gaan.

#### 1.12.17

* uTLS bijgewerkt naar v1.8.2 **1**
* Oplossingen en verbeteringen

**1**:

Deze update herstelt de ontbrekende padding-extensie in vingerafdrukken van Chrome 120 en nieuwer.

Ook is de documentatie bijgewerkt met een waarschuwing over zwakke plekken in uTLS die herkenning via vingerafdrukken mogelijk maken. Vanwege fundamentele beperkingen in de architectuur raden we uTLS af voor het omzeilen van censuur. Gebruik NaiveProxy om herkenning via TLS-vingerafdrukken tegen te gaan.

#### 1.13.0-beta.5

* Oplossingen en verbeteringen

#### 1.12.16

* Oplossingen en verbeteringen

#### 1.13.0-beta.4

* Ondersteuning voor het delen van configuraties via [QRS](https://github.com/qifi-dev/qrs) toegevoegd op Apple-platforms en Android
* Ondersteuning voor het tegengaan van VPN-detectie via Xposed toegevoegd op Android
* quic-go bijgewerkt naar v0.59.0
* Oplossingen en verbeteringen

#### 1.13.0-beta.2

* Optie `bind_address_no_port` toegevoegd aan de verbindingsvelden **1**
* Oplossingen en verbeteringen

**1**:

De Linux-socketoptie `IP_BIND_ADDRESS_NO_PORT` wordt nu ondersteund bij expliciete binding aan een bronadres.

Hierdoor kunnen meerdere verbindingen dezelfde bronpoort gebruiken. Zo schaalt de proxy beter bij veel gelijktijdige verbindingen.

Zie [Verbindingsvelden](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Ondersteuning voor een systeeminterface toegevoegd aan het Tailscale-endpoint **1**
* Oplossingen en verbeteringen

**1**:

Het Tailscale-endpoint kan nu een TUN-interface op systeemniveau aanmaken om verkeer rechtstreeks af te handelen.

Zie [Tailscale-endpoint](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Oplossingen en verbeteringen

#### 1.13.0-alpha.36

* quic-go teruggezet naar v0.57.1
* Oplossingen en verbeteringen

#### 1.13.0-alpha.35

* Ondersteuning voor voorafgaande regelcontrole toegevoegd aan `auto_redirect` **1**
* Oplossingen en verbeteringen

**1**:

Met `auto_redirect` kun je verbindingen nu op basis van routeregels buiten sing-box om laten lopen.

Hiervoor is de nieuwe regelactie `bypass` toegevoegd. Als de regel bij de voorafgaande controle overeenkomt, wordt de verbinding rechtstreeks buiten sing-box om opgezet.

Deze functie vereist Linux met `auto_redirect` ingeschakeld.

Zie [Voorafgaande regelcontrole](/configuration/shared/pre-match/) en [Regelactie](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Certificaatoptie voor Chrome Root Store toegevoegd **1**
* Nieuwe opties toegevoegd voor providers van ACME DNS-01-challenges **2**
* Ondersteuning voor wifistatus toegevoegd op Linux en Windows **3**
* naiveproxy bijgewerkt naar 143.0.7499.109
* quic-go bijgewerkt naar v0.58.0
* tailscale bijgewerkt naar v1.92.4
* Ondersteuning voor go1.23 beëindigd **4**
* Ondersteuning voor Android 5.0 beëindigd **5**

**1**:

Naast `mozilla` kun je nu `chrome` als certificaatarchief kiezen. Beide archieven filteren certificaten van in China gevestigde certificaatautoriteiten eruit.

Zie [Certificaat](/configuration/certificate/#store).

**2**:

Zie [DNS-01-challenge](/configuration/shared/dns01_challenge/).

**3**:

sing-box kan nu de wifistatus op Linux en Windows bijhouden voor routeregels op basis van `wifi_ssid` en `wifi_bssid`.

Zie [Wifistatus](/configuration/shared/wifi-state/).

**4**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.13.0 ten minste Go 1.24 nodig.

**5**:

Vanwege onderhoudsproblemen is sing-box 1.13.0 de laatste versie die Android 5.0 ondersteunt, en dan alleen via een aparte build voor oudere apparaten (met het achtervoegsel `-legacy-android-5`).

Voor zelfstandige uitvoerbare bestanden is de minimale Android-versie verhoogd naar Android 6.0, omdat Termux Android 7.0 of nieuwer vereist.

#### 1.12.14

* Oplossingen en verbeteringen

#### 1.13.0-alpha.33

* Oplossingen en verbeteringen

#### 1.13.0-alpha.32

* Optie `certificate_public_key_sha256` verwijderd uit de NaiveProxy-outbound **1**
* Oplossingen en verbeteringen

**1**:

Zelfondertekende certificaten veranderen de verkeerskenmerken aanzienlijk. Dat ondermijnt het doel van NaiveProxy om verkeersanalyse tegen te gaan. Daarom en vanwege de onderhoudskosten heeft het geen zin om `certificate_public_key_sha256` te blijven ondersteunen. Deze optie was bedoeld om het gebruik van zelfondertekende certificaten te vereenvoudigen.

#### 1.13.0-alpha.31

* Ondersteuning voor QUIC toegevoegd aan de NaiveProxy-outbound **1**
* Optie voor QUIC-congestiecontrole toegevoegd aan NaiveProxy **2**
* Oplossingen en verbeteringen

**1**:

De NaiveProxy-outbound ondersteunt nu QUIC.

Zie [NaiveProxy-outbound](/configuration/outbound/naive/#quic).

**2**:

Bij de NaiveProxy-inbound en -outbound kun je nu het algoritme voor QUIC-congestiecontrole instellen. Mogelijke keuzes zijn onder meer BBR en BBRv2.

Zie [NaiveProxy-inbound](/configuration/inbound/naive/#quic_congestion_control) en [NaiveProxy-outbound](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Ondersteuning voor ECH toegevoegd aan de NaiveProxy-outbound **1**
* Optie `tls.ech.query_server_name` toegevoegd **2**
* NaiveProxy-outbound op Windows gerepareerd **3**
* OpenAI Codex Multiplexer-service toegevoegd **4**
* Oplossingen en verbeteringen

**1**:

Zie [NaiveProxy-outbound](/configuration/outbound/naive/#tls).

**2**:

Zie [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Elke Windows-release bevat nu `libcronet.dll`. Zorg dat dit bestand in dezelfde map staat als `sing-box.exe` of in een map die in `PATH` staat.

**4**:

Zie [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Ondersteuning voor UDP over TCP toegevoegd aan de NaiveProxy-outbound **1**
* Oplossingen en verbeteringen

**1**:

Zie [NaiveProxy-outbound](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* NaiveProxy-outbound toegevoegd **1**
* Opties `disable_tcp_keep_alive`, `tcp_keep_alive` en `tcp_keep_alive_interval` toegevoegd aan de verbindingsvelden **2**
* Standaardwachttijd voor het eerste TCP-keepalivepakket verlaagd van 10 naar 5 minuten
* quic-go bijgewerkt naar v0.57.1
* Oplossingen en verbeteringen

**1**:

Alleen beschikbaar op Apple-platforms, Android, Windows en enkele Linux-architecturen.

Zie [NaiveProxy-outbound](/configuration/outbound/naive/).

**2**:

Zie [Verbindingsvelden](/configuration/shared/dial/#tcp_keep_alive).

* __Helaas kunnen we de zelfstandige versie van de macOS-client om niet-technische redenen momenteel niet door Apple laten notariseren. Omdat systeemextensies alleen werken met een geldige handtekening, hebben we de uitgave van deze versie tijdelijk moeten stopzetten.__

__We zijn van plan het publicatieprobleem in de App Store op te lossen en een nieuwe zelfstandige desktopclient uit te brengen. Tot die tijd zijn de clients alleen beschikbaar via TestFlight, tenzij je lid bent van het Apple Developer Program en zelf de broncode compileert.__

#### 1.12.13

* Naive-inbound gerepareerd
* Oplossingen en verbeteringen

__Helaas kunnen we de zelfstandige versie van de macOS-client om niet-technische redenen momenteel niet door Apple laten notariseren. Omdat systeemextensies alleen werken met een geldige handtekening, hebben we de uitgave van deze versie tijdelijk moeten stopzetten.__

__We zijn van plan het publicatieprobleem in de App Store op te lossen en een nieuwe zelfstandige desktopclient uit te brengen. Tot die tijd zijn de clients alleen beschikbaar via TestFlight, tenzij je lid bent van het Apple Developer Program en zelf de broncode compileert.__

#### 1.12.12

* Oplossingen en verbeteringen

#### 1.13.0-alpha.26

* quic-go bijgewerkt naar v0.55.0
* Geheugenlek in Hysteria2 verholpen
* Oplossingen en verbeteringen

#### 1.12.11

* Oplossingen en verbeteringen

#### 1.13.0-alpha.24

* Claude Code Multiplexer-service toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Met de service CCM (Claude Code Multiplexer) heb je via zelfgekozen tokens op afstand toegang tot je lokale Claude Code-abonnement. Externe clients hebben daardoor geen OAuth-authenticatie nodig.

Zie [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Compatibiliteit met MPTCP hersteld **1**
* Oplossingen en verbeteringen

**1**:

Om compatibiliteitsproblemen op te lossen, weigert `auto_redirect` nu standaard MPTCP-verbindingen. Met de nieuwe optie `exclude_mptcp` kun je deze verbindingen buiten sing-box om laten lopen.

Zie [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* uTLS bijgewerkt naar v1.8.1 **1**
* Oplossingen en verbeteringen

**1**:

Deze update verhelpt een kritiek probleem waardoor nagebootste Chrome-vingerafdrukken herkenbaar konden zijn. Zie <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* uTLS bijgewerkt naar v1.8.1 **1**
* Oplossingen en verbeteringen

**1**:

Deze update verhelpt een kritiek probleem waardoor nagebootste Chrome-vingerafdrukken herkenbaar konden zijn. Zie <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Ontbrekende mTLS-ondersteuning in de clientopties hersteld **1**
* Oplossingen en verbeteringen

Zie [TLS](/configuration/shared/tls/).

#### 1.12.9

* Oplossingen en verbeteringen

#### 1.13.0-alpha.16

* TLS-opties toegevoegd voor curvevoorkeuren, pinning van de SHA-256-hash van de openbare sleutel en mTLS **1**
* Oplossingen en verbeteringen

Zie [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* quic-go bijgewerkt naar v0.54.0
* gVisor bijgewerkt naar v20250811
* Tailscale bijgewerkt naar v1.86.5
* Oplossingen en verbeteringen

#### 1.12.8

* Oplossingen en verbeteringen

#### 1.13.0-alpha.11

* Oplossingen en verbeteringen

#### 1.12.5

* Oplossingen en verbeteringen

#### 1.13.0-alpha.10

* Ondersteuning voor kTLS verbeterd **1**
* Oplossingen en verbeteringen

**1**:

kTLS werkt nu met alle aangepaste TLS-implementaties behalve uTLS.

#### 1.12.4

* Oplossingen en verbeteringen

#### 1.12.3

* Oplossingen en verbeteringen

#### 1.12.2

* Oplossingen en verbeteringen

#### 1.12.1

* Oplossingen en verbeteringen

#### 1.12.0

* DNS-servers herzien **1**
* Opties voor domeinnaamomzetting toegevoegd**2**
* Ondersteuning voor fragmentatie van TLS-handshakes en -records toegevoegd aan de routeopties en de TLS-opties voor outbounds **3**
* Certificaatopties toegevoegd **4**
* Tailscale-endpoint en -DNS-server toegevoegd **5**
* Ondersteuning voor go1.22 beëindigd **6**
* AnyTLS-protocol toegevoegd **7**
* Overgestapt op de ECH-implementatie uit de standaardbibliotheek **8**
* NTP-sniffer toegevoegd **9**
* Ondersteuning voor jokertekens in SNI toegevoegd aan de ShadowTLS-inbound **10**
* `auto_redirect` verbeterd **11**
* Besturingsopties voor listeners toegevoegd **12**
* DERP-service toegevoegd **13**
* Resolved-service en -DNS-server toegevoegd **14**
* SSM API-service toegevoegd **15**
* Ondersteuning voor loopbackadressen toegevoegd aan TUN **16**
* TUN-prestaties verbeterd op Apple-platforms **17**
* quic-go bijgewerkt naar v0.52.0
* gVisor bijgewerkt naar 20250319.0
* Status van de grafische clients in de appstores bijgewerkt **18**

**1**:

De DNS-servers zijn herzien voor betere prestaties en schaalbaarheid.

Zie [DNS-server](/configuration/dns/server/).

Zie [Migreren naar nieuwe indelingen voor DNS-servers](/migration/#migreren-naar-nieuwe-indelingen-voor-dns-servers-migrate-to-new-dns-server-formats) voor de migratie.

De ondersteuning voor de oude indelingen vervalt in sing-box 1.14.0.

**2**:

De oude DNS-regels met `outbound` zijn verouderd. Je kunt ze vervangen door de nieuwe optie `domain_resolver`.

Zie [Verbindingsvelden](/configuration/shared/dial/#domain_resolver) en [Route](/configuration/route/#default_domain_resolver).

Zie [Outbound-DNS-regelitems migreren naar domeinresolver](/migration/#outbound-dns-regelitems-migreren-naar-domeinresolver-migrate-outbound-dns-rule-items-to-domain-resolver) voor de migratie.

**3**:

Zie [Routeactie](/configuration/route/rule_action/#tls_fragment) en [TLS](/configuration/shared/tls/).

**4**:

Met de nieuwe certificaatopties beheer je de standaardlijst met vertrouwde X.509-certificaten van certificaatautoriteiten.

Voor de lijst met systeemcertificaten is een probleem opgelost waardoor Go de vertrouwde certificaten van Android niet correct inlas.

Je kunt ook de Mozilla Included List gebruiken of zelf vertrouwde certificaten toevoegen.

Zie [Certificaat](/configuration/certificate/).

**5**:

Zie [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.12.0 ten minste Go 1.23 nodig.

Voor gebruikers van Windows 7 blijven we de uitvoerbare bestanden voor oudere systemen compileren met Go 1.23 en patches van [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Het nieuwe AnyTLS-protocol zou de herkenbaarheid van TLS-proxyverkeer verminderen en introduceert een nieuwe vorm van multiplexing.

Zie [AnyTLS-inbound](/configuration/inbound/anytls/) en [AnyTLS-outbound](/configuration/outbound/anytls/).

**8**:

Zie [TLS](/configuration/shared/tls).

De buildtag `with_ech` is niet meer nodig en is verwijderd.

**9**:

Zie [Protocolsniffing](/configuration/route/sniff/).

**10**:

Zie [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` verhelpt nu compatibiliteitsproblemen tussen TUN en Docker-bridgenetwerken. Zie [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Je kunt nu `bind_interface`, `routing_mark` en `reuse_addr` instellen in de luistervelden.

Zie [Luistervelden](/configuration/shared/listen/).

**13**:

De DERP-service is een Tailscale DERP-server die vergelijkbaar is met [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Zie [DERP-service](/configuration/service/derp/).

**14**:

De Resolved-service bootst de D-Bus-service van systemd-resolved na om DNS-instellingen van andere programma’s (zoals NetworkManager) te ontvangen en DNS-query’s te beantwoorden.

Zie [Resolved-service](/configuration/service/resolved/) en [Resolved-DNS-server](/configuration/dns/server/resolved/).

**15**:

De SSM API-service is een REST-API-server voor het beheer van Shadowsocks-servers.

Zie [SSM API-service](/configuration/service/ssm-api/).

**16**:

TUN implementeert nu StosVPN van SideStore.

Zie [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

We hebben de prestaties van de TUN-inbound op Apple-platforms aanzienlijk verbeterd, vooral bij gebruik van de gVisor-stack.

We hebben de volgende resultaten gemeten met [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) op een MacBook Pro met M4-chip.

| Versie | Netwerkstack | MTU | Uploadsnelheid | Downloadsnelheid |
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

We ondervinden nog steeds problemen bij het bijwerken van onze sing-box-apps in de App Store en de Play Store. We gaan ervan uit dat herstel pas mogelijk is nadat we de apps hebben herschreven en opnieuw hebben ingediend. Na deze release herhalen we deze mededeling daarom alleen als er nieuwe informatie is.

### 1.11.15

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.32

* TUN-prestaties verbeterd op Apple-platforms **1**
* Oplossingen en verbeteringen

**1**:

We hebben de prestaties van de TUN-inbound op Apple-platforms aanzienlijk verbeterd, vooral bij gebruik van de gVisor-stack.

### 1.11.14

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.24

* `tls_fragment` en `tls_record_fragment` kunnen nu tegelijk worden ingeschakeld **1**
* Fragmentatieopties ook toegevoegd aan de TLS-clientconfiguratie **2**
* Oplossingen en verbeteringen

**1**:

Alleen bedoeld voor foutopsporing. We raden aan dit uit te schakelen als recordfragmentatie werkt.

Zie [Routeactie](/configuration/route/rule_action/#tls_fragment).

**2**:

Zie [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Ondersteuning voor loopbackadressen toegevoegd aan TUN **1**
* Cacheondersteuning toegevoegd aan ssm-api **2**
* Oplossingen en verbeteringen

**1**:

TUN implementeert nu StosVPN van SideStore.

Zie [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Zie [SSM API-service](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Ontbrekende optie `home` voor de DERP-service hersteld **1**
* Oplossingen en verbeteringen

**1**:

Je kunt nu kiezen wat er op de startpagina van DERP staat, net als met de vlag `-home` van derper.

Zie [DERP](/configuration/service/derp/#home).

### 1.11.13

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.17

* quic-go bijgewerkt naar v0.52.0
* Oplossingen en verbeteringen

#### 1.12.0-beta.15

* DERP-service toegevoegd **1**
* Resolved-service en -DNS-server toegevoegd **2**
* SSM API-service toegevoegd **3**
* Oplossingen en verbeteringen

**1**:

De DERP-service is een Tailscale DERP-server die vergelijkbaar is met [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Zie [DERP-service](/configuration/service/derp/).

**2**:

De Resolved-service bootst de D-Bus-service van systemd-resolved na om DNS-instellingen van andere programma’s (zoals NetworkManager) te ontvangen en DNS-query’s te beantwoorden.

Zie [Resolved-service](/configuration/service/resolved/) en [Resolved-DNS-server](/configuration/dns/server/resolved/).

**3**:

De SSM API-service is een REST-API-server voor het beheer van Shadowsocks-servers.

Zie [SSM API-service](/configuration/service/ssm-api/).

### 1.11.11

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.13

* Routeopties voor fragmentatie van TLS-records toegevoegd **1**
* Ontbrekende optie `accept_routes` voor Tailscale toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

Zie [Routeactie](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Zie [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Besturingsopties voor listeners toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Je kunt nu `bind_interface`, `routing_mark` en `reuse_addr` instellen in de luistervelden.

Zie [Luistervelden](/configuration/shared/listen/).

### 1.11.10

* Outbound `block` niet langer als verouderd aangemerkt **1**
* Oplossingen en verbeteringen

**1**:

Omdat er nog geen alternatief is voor het gebruik van de outbound `block` in selectors, hebben we besloten de outbound `block` niet meer als verouderd aan te merken totdat er een alternatief beschikbaar is.

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.9

* quic-go bijgewerkt naar v0.51.0
* Oplossingen en verbeteringen

### 1.11.9

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.5

* Oplossingen en verbeteringen

### 1.11.8

* `auto_redirect` verbeterd **1**
* Oplossingen en verbeteringen

**1**:

`auto_redirect` verhelpt nu compatibiliteitsproblemen tussen TUN en Docker-bridgenetwerken. Zie [TUN](/configuration/inbound/tun/#auto_redirect).

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.3

* Oplossingen en verbeteringen

### 1.11.7

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-beta.1

* Oplossingen en verbeteringen

**1**:

`auto_redirect` verhelpt nu compatibiliteitsproblemen tussen TUN en Docker-bridgenetwerken. Zie [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-alpha.19

* gVisor bijgewerkt naar 20250319.0
* Oplossingen en verbeteringen

#### 1.12.0-alpha.18

* Ondersteuning voor jokertekens in SNI toegevoegd aan de ShadowTLS-inbound **1**
* Oplossingen en verbeteringen

**1**:

Zie [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* NTP-sniffer toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Zie [Protocolsniffing](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Werking van `domain_resolver` aangepast **1**
* Oplossingen en verbeteringen

**1**:

Als er maar één DNS-server is geconfigureerd, is `route.default_domain_resolver` of `outbound.domain_resolver` nu optioneel.

Zie [Verbindingsvelden](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Oplossingen en verbeteringen

_We kunnen de sing-box-apps tijdelijk niet bijwerken in de App Store omdat de beoordelaar ten onrechte heeft vastgesteld dat we de regels hebben overtreden. Dit heeft geen gevolgen voor TestFlight-gebruikers._

#### 1.12.0-alpha.13

* DNS-server `predefined` omgezet in een DNS-regelactie **1**
* Oplossingen en verbeteringen

**1**:

Zie [DNS-regelactie](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Oplossingen en verbeteringen

#### 1.12.0-alpha.11

* Oplossingen en verbeteringen

#### 1.12.0-alpha.10

* AnyTLS-protocol toegevoegd **1**
* Routeactie `resolve` verbeterd **2**
* Overgestapt op de ECH-implementatie uit de standaardbibliotheek **3**
* Oplossingen en verbeteringen

**1**:

Het nieuwe AnyTLS-protocol zou de herkenbaarheid van TLS-proxyverkeer verminderen en introduceert een nieuwe vorm van multiplexing.

Zie [AnyTLS-inbound](/configuration/inbound/anytls/) en [AnyTLS-outbound](/configuration/outbound/anytls/).

**2**:

De routeactie `resolve` accepteert nu `disable_cache` en andere opties die ook beschikbaar zijn voor DNS-routeacties. Zie [Routeactie](/configuration/route/rule_action).

**3**:

Zie [TLS](/configuration/shared/tls).

De buildtag `with_ech` is niet meer nodig en is verwijderd.

#### 1.12.0-alpha.7

* Tailscale-DNS-server toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Zie [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Tailscale-endpoint toegevoegd **1**
* Ondersteuning voor go1.22 beëindigd **2**
* Oplossingen en verbeteringen

**1**:

Zie [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.12.0 ten minste Go 1.23 nodig.

Voor gebruikers van Windows 7 blijven we de uitvoerbare bestanden voor oudere systemen compileren met Go 1.23 en patches van [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Oplossingen en verbeteringen

_Deze versie vervangt 1.11.2 omdat door een fout in het proces voor continue integratie de verkeerde uitvoerbare bestanden zijn gepubliceerd._

#### 1.12.0-alpha.5

* Oplossingen en verbeteringen

### 1.11.1

* Oplossingen en verbeteringen

#### 1.12.0-alpha.2

* quic-go bijgewerkt naar v0.49.0
* Oplossingen en verbeteringen

#### 1.12.0-alpha.1

* DNS-servers herzien **1**
* Opties voor domeinnaamomzetting toegevoegd**2**
* Routeopties voor TLS-fragmentatie toegevoegd **3**
* Certificaatopties toegevoegd **4**

**1**:

De DNS-servers zijn herzien voor betere prestaties en schaalbaarheid.

Zie [DNS-server](/configuration/dns/server/).

Zie [Migreren naar nieuwe indelingen voor DNS-servers](/migration/#migreren-naar-nieuwe-indelingen-voor-dns-servers-migrate-to-new-dns-server-formats) voor de migratie.

De ondersteuning voor de oude indelingen vervalt in sing-box 1.14.0.

**2**:

De oude DNS-regels met `outbound` zijn verouderd. Je kunt ze vervangen door de nieuwe optie `domain_resolver`.

Zie [Verbindingsvelden](/configuration/shared/dial/#domain_resolver) en [Route](/configuration/route/#default_domain_resolver).

Zie [Outbound-DNS-regelitems migreren naar domeinresolver](/migration/#outbound-dns-regelitems-migreren-naar-domeinresolver-migrate-outbound-dns-rule-items-to-domain-resolver) voor de migratie.

**3**:

Met de nieuwe routeopties voor TLS-fragmentatie kun je TLS-handshakes opsplitsen om firewalls te omzeilen.

Deze functie is bedoeld om eenvoudige firewalls te omzeilen die **onversleutelde pakketinhoud vergelijken**. Gebruik de functie niet om daadwerkelijke censuur te omzeilen.

Bij het ontwerp stonden prestaties niet voorop. Pas deze functie daarom alleen toe op servernamen waarvan bekend is dat ze worden geblokkeerd en niet op alle verbindingen.

Zie [Routeactie](/configuration/route/rule_action/#tls_fragment).

**4**:

Met de nieuwe certificaatopties beheer je de standaardlijst met vertrouwde X.509-certificaten van certificaatautoriteiten.

Voor de lijst met systeemcertificaten is een probleem opgelost waardoor Go de vertrouwde certificaten van Android niet correct inlas.

Je kunt ook de Mozilla Included List gebruiken of zelf vertrouwde certificaten toevoegen.

Zie [Certificaat](/configuration/certificate/).

### 1.11.0

Belangrijke wijzigingen sinds 1.10

* Introductie van regelacties **1**
* Compatibiliteit van TUN verbeterd **3**
* Routeopties ondergebracht bij routeacties **4**
* Regelitems `network_type`, `network_is_expensive` en `network_is_constrainted` toegevoegd **5**
* Verbindingsopbouw via meerdere netwerken toegevoegd **6**
* DNS-optie `cache_capacity` toegevoegd **7**
* Routeopties `override_address` en `override_port` toegevoegd **8**
* WireGuard-outbound omgezet in een endpoint **9**
* Ondersteuning voor UDP GSO toegevoegd aan WireGuard
* GSO past zich nu automatisch aan **10**
* Routeoptie voor UDP-time-out toegevoegd **11**
* Meer opties voor maskering toegevoegd aan Hysteria2 **12**
* Opdracht `rule-set merge` toegevoegd
* Ondersteuning voor poortwisselingen toegevoegd aan Hysteria2 **13**
* Werking van `ignore_client_bandwidth` in Hysteria2 aangepast **14**

**1**:

De nieuwe regelacties vervangen de oude inboundvelden en speciale outboundvelden en kunnen worden gebruikt voor de voorafgaande regelcontrole **2**.

Zie [Regel](/configuration/route/rule/), [Regelactie](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) en [DNS-regelactie](/configuration/dns/rule_action/).

Zie voor de migratie [Verouderde speciale outbounds migreren naar regelacties](/migration/#verouderde-speciale-outbounds-migreren-naar-regelacties-migrate-legacy-special-outbounds-to-rule-actions), [Verouderde inboundvelden migreren naar regelacties](/migration/#verouderde-inboundvelden-migreren-naar-regelacties-migrate-legacy-inbound-fields-to-rule-actions) en [Verouderde DNS-routeopties migreren naar regelacties](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Dit is vergelijkbaar met de voorafgaande regelcontrole van Surge.

Om de compatibiliteit van TUN te verbeteren, kun je met de nieuwe regelacties verbindingen al vóór de verbindingsopbouw weigeren met een TCP RST (voor TCP-verbindingen) of een ICMP-bericht 'poort onbereikbaar' (voor UDP-pakketten).

Zie [Regelactie](/configuration/route/rule_action/).

**3**:

Als de TUN-stack `gvisor` is ingeschakeld en het opzetten van de uitgaande verbinding mislukt, hoeft ook de inkomende verbinding niet te worden opgezet, zelfs als de routeregels het verzoek toestaan. Er wordt dan een TCP RST teruggestuurd.

**4**:

Routeopties in DNS-routeacties gelden niet langer als verouderd. Zie [DNS-routeactie](/configuration/dns/rule_action/).

Je kunt nu ook `udp_disable_domain_unmapping` en `udp_connect` instellen in de routeactie. Zie [Routeactie](/configuration/route/rule_action/).

**5**:

In de grafische clients kun je met nieuwe routeregelitems filteren op het netwerktype (wifi, mobiel enzovoort), of het netwerk als duur is aangemerkt en of de databesparingsmodus is ingeschakeld.

Zie [Routeregel](/configuration/route/rule/), [DNS-routeregel](/configuration/dns/rule/) en [Headless-regel](/configuration/rule-set/headless-rule/).

**6**:

Dit is vergelijkbaar met de strategie van Surge.

Met de nieuwe opties kun je via meerdere netwerkinterfaces verbinding maken, één type interface bij voorkeur of uitsluitend gebruiken en een time-out instellen om terug te vallen op andere interfaces.

Zie [Verbindingsvelden](/configuration/shared/dial/#network_strategy), [Regelactie](/configuration/route/rule_action/#network_strategy) en [Route](/configuration/route/#default_network_strategy).

**7**:

Zie [DNS](/configuration/dns/#cache_capacity).

**8**:

Zie [Regelactie](/configuration/route/rule_action/#override_address) en [Velden voor het overschrijven van de bestemming migreren naar routeopties](/migration/#velden-voor-bestemmingsoverschrijving-migreren-naar-routeopties-migrate-destination-override-fields-to-route-options).

**9**:

Het nieuwe WireGuard-endpoint combineert de functies van een inbound en een outbound. De oude outbound wordt in sing-box 1.13.0 verwijderd.

Zie [Endpoint](/configuration/endpoint/), [WireGuard-endpoint](/configuration/endpoint/wireguard/) en [WireGuard-outboundvelden migreren naar routeopties](/migration/#wireguard-outbound-migreren-naar-endpoint-migrate-wireguard-outbound-to-endpoint).

**10**:

Voor de WireGuard-outbound en het WireGuard-endpoint wordt GSO automatisch ingeschakeld als het beschikbaar is. Zie [WireGuard-outbound](/configuration/outbound/wireguard/#gso).

Voor TUN is GSO verwijderd. Zie [Verouderde functies](/deprecated/#gso-optie-in-tun-gso-option-in-tun).

**11**:

Zie [Regelactie](/configuration/route/rule_action/#udp_timeout).

**12**:

Zie [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Zie [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Als `up_mbps` en `down_mbps` zijn ingesteld, verhindert `ignore_client_bandwidth` nu dat clients BBR gebruiken voor congestiecontrole.

### 1.10.7

* Oplossingen en verbeteringen

#### 1.11.0-beta.20

* Werking van `ignore_client_bandwidth` in Hysteria2 aangepast **1**
* Oplossingen en verbeteringen

**1**:

Als `up_mbps` en `down_mbps` zijn ingesteld, verhindert `ignore_client_bandwidth` nu dat clients BBR gebruiken voor congestiecontrole.

Zie [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Ondersteuning voor poortwisselingen toegevoegd aan Hysteria2 **1**
* Oplossingen en verbeteringen

**1**:

Zie [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Adreslijsten kunnen nu worden gebruikt om routes toe te voegen of uit te sluiten **1**
* Oplossingen en verbeteringen

**1**:

Als `auto_redirect` is uitgeschakeld, wordt `route[_exclude]_address_set` rechtstreeks aan de TUN-routes toegevoegd (gelijk aan `route[_exclude]_address`).

Vanwege het grote aantal routes **werkt dit niet in de grafische Android-client**. VpnService van Android kan dit aantal niet verwerken (DeadSystemException). Het werkt wel in alle opdrachtregelclients en op Apple-platforms.

Zie [route_address_set](/configuration/inbound/tun/#route_address_set) en [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Opdracht `rule-set merge` toegevoegd
* Oplossingen en verbeteringen

#### 1.11.0-beta.3

* Meer opties voor maskering toegevoegd aan Hysteria2 **1**
* Oplossingen en verbeteringen

**1**:

Zie [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* quic-go bijgewerkt naar v0.48.2
* Oplossingen en verbeteringen

#### 1.11.0-alpha.22

* Routeoptie voor UDP-time-out toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Zie [Regelactie](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Ondersteuning voor UDP GSO toegevoegd aan WireGuard
* GSO past zich nu automatisch aan **1**

**1**:

Voor de WireGuard-outbound en het WireGuard-endpoint wordt GSO automatisch ingeschakeld als het beschikbaar is. Zie [WireGuard-outbound](/configuration/outbound/wireguard/#gso).

Voor TUN is GSO verwijderd. Zie [Verouderde functies](/deprecated/#gso-optie-in-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* WireGuard-outbound omgezet in een endpoint **1**
* Oplossingen en verbeteringen

**1**:

Het nieuwe WireGuard-endpoint combineert de functies van een inbound en een outbound. De oude outbound wordt in sing-box 1.13.0 verwijderd.

Zie [Endpoint](/configuration/endpoint/), [WireGuard-endpoint](/configuration/endpoint/wireguard/) en [WireGuard-outboundvelden migreren naar routeopties](/migration/#wireguard-outbound-migreren-naar-endpoint-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Waarschuwingen voor verouderde functies toegevoegd
* Doorsturen van WebSocket-verbindingen via de proxy in HTTP- en mixed-inbounds hersteld
* Oplossingen en verbeteringen

#### 1.11.0-alpha.18

* Oplossingen en verbeteringen

#### 1.11.0-alpha.16

* DNS-optie `cache_capacity` toegevoegd **1**
* Routeopties `override_address` en `override_port` toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

Zie [DNS](/configuration/dns/#cache_capacity).

**2**:

Zie [Regelactie](/configuration/route/rule_action/#override_address) en [Velden voor het overschrijven van de bestemming migreren naar routeopties](/migration/#velden-voor-bestemmingsoverschrijving-migreren-naar-routeopties-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Verbindingsopbouw via meerdere netwerken verbeterd **1**
* Oplossingen en verbeteringen

**1**:

Met de nieuwe opties kun je de netwerkstrategie flexibel instellen.

Zie [Verbindingsvelden](/configuration/shared/dial/#network_strategy), [Regelactie](/configuration/route/rule_action/#network_strategy) en [Route](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Verbindingsopbouw via meerdere netwerken toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Dit is vergelijkbaar met de strategie van Surge.

Met de nieuwe opties kun je via meerdere netwerkinterfaces verbinding maken, één type interface bij voorkeur of uitsluitend gebruiken en een time-out instellen om terug te vallen op andere interfaces.

Zie [Verbindingsvelden](/configuration/shared/dial/#network_strategy), [Regelactie](/configuration/route/rule_action/#network_strategy) en [Route](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Oplossingen en verbeteringen

#### 1.11.0-alpha.12

* Routeopties ondergebracht bij routeacties **1**
* Regelitems `network_type`, `network_is_expensive` en `network_is_constrainted` toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

Routeopties in DNS-routeacties gelden niet langer als verouderd. Zie [DNS-routeactie](/configuration/dns/rule_action/).

Je kunt nu ook `udp_disable_domain_unmapping` en `udp_connect` instellen in de routeactie. Zie [Routeactie](/configuration/route/rule_action/).

**2**:

In de grafische clients kun je met nieuwe routeregelitems filteren op het netwerktype (wifi, mobiel enzovoort), of het netwerk als duur is aangemerkt en of de databesparingsmodus is ingeschakeld.

Zie [Routeregel](/configuration/route/rule/), [DNS-routeregel](/configuration/dns/rule/) en [Headless-regel](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Compatibiliteit van TUN verbeterd **1**
* Oplossingen en verbeteringen

**1**:

Als de TUN-stack `gvisor` is ingeschakeld en het opzetten van de uitgaande verbinding mislukt, hoeft ook de inkomende verbinding niet te worden opgezet, zelfs als de routeregels het verzoek toestaan. Er wordt dan een TCP RST teruggestuurd.

#### 1.11.0-alpha.7

* Introductie van regelacties **1**

**1**:

De nieuwe regelacties vervangen de oude inboundvelden en speciale outboundvelden en kunnen worden gebruikt voor de voorafgaande regelcontrole **2**.

Zie [Regel](/configuration/route/rule/), [Regelactie](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) en [DNS-regelactie](/configuration/dns/rule_action/).

Zie voor de migratie [Verouderde speciale outbounds migreren naar regelacties](/migration/#verouderde-speciale-outbounds-migreren-naar-regelacties-migrate-legacy-special-outbounds-to-rule-actions), [Verouderde inboundvelden migreren naar regelacties](/migration/#verouderde-inboundvelden-migreren-naar-regelacties-migrate-legacy-inbound-fields-to-rule-actions) en [Verouderde DNS-routeopties migreren naar regelacties](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Dit is vergelijkbaar met de voorafgaande regelcontrole van Surge.

Om de compatibiliteit van TUN te verbeteren, kun je met de nieuwe regelacties verbindingen al vóór de verbindingsopbouw weigeren met een TCP RST (voor TCP-verbindingen) of een ICMP-bericht 'poort onbereikbaar' (voor UDP-pakketten).

Zie [Regelactie](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* quic-go bijgewerkt naar v0.48.1
* Gateway voor TUN wordt nu correct ingesteld
* Oplossingen en verbeteringen

#### 1.11.0-alpha.2

* Waarschuwingen toegevoegd bij gebruik van verouderde functies
* Oplossingen en verbeteringen

#### 1.11.0-alpha.1

* quic-go bijgewerkt naar v0.48.0
* Oplossingen en verbeteringen

### 1.10.1

* Oplossingen en verbeteringen

### 1.10.0

Belangrijke wijzigingen sinds 1.9

* Introductie van automatische omleiding **1**
* Ondersteuning voor AdGuard DNS Filter toegevoegd **2**
* Adresvelden voor TUN samengevoegd **3**
* Opties toegevoegd om `auto-route` en `auto-redirect` aan te passen **4**
* Ondersteuning voor go1.18 en go1.19 beëindigd **5**
* Afsluitende komma’s nu toegestaan in de JSON-configuratie
* Sniffers verbeterd **6**
* Nieuw regelsettype `inline` toegevoegd **7**
* Opties voor toegangsbeheer toegevoegd aan de Clash API **8**
* Regelitem `rule_set_ip_cidr_accept_empty` voor DNS-adresfiltering toegevoegd **9**
* Automatisch herladen van lokale regelsets toegevoegd
* Gebruik van fsnotify bijgewerkt **10**
* Ondersteuning voor IP-adressen toegevoegd aan de opdracht `rule-set match`
* Opdracht `rule-set decompile` toegevoegd
* Regelitem `process_path_regex` toegevoegd
* uTLS bijgewerkt naar v1.6.7 **11**
* Geheugengebruik van regelsets geoptimaliseerd **12**

**1**:

Met de nieuwe functie voor automatische omleiding kan TUN zelf de omleiding van verbindingen instellen om de prestaties van de proxy te verbeteren.

Als automatische omleiding is ingeschakeld, kun je met de nieuwe opties voor adreslijsten voor routering de IP-CIDR-regels voor bestemmingen uit een opgegeven regelset automatisch in de firewall instellen.

Voor betere prestaties kan verkeer naar de opgegeven of juist de overige bestemmingen buiten de routes van sing-box om lopen. Zo kan de router rechtstreeks verkeer bijvoorbeeld in de hardware blijven verwerken.

Zie [TUN](/configuration/inbound/tun).

**2**:

Met de nieuwe functie kun je filterlijsten van AdGuard DNS Filter in sing-box gebruiken zonder AdGuard Home.

Zie [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Zie [Migratie](/migration/#tun-adresvelden-zijn-samengevoegd-tun-address-fields-are-merged).

**4**:

Zie [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) en [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.10.0 ten minste Go 1.20 nodig.

**6**:

Er zijn sniffers voor BitTorrent, DTLS, RDP en SSH toegevoegd.

De QUIC-sniffer kan nu de servernaam correct uit Chromium-verzoeken halen en veelgebruikte QUIC-clients herkennen, waaronder Chromium, Safari, Firefox en quic-go (ook uquic dat zich voordoet als Chrome).

**7**:

Met het nieuwe [regelsettype](/configuration/rule-set/) inline, dat ook het standaardtype wordt, kun je direct headless-regels schrijven zonder een regelsetbestand aan te maken.

**8**:

Met de nieuwe opties voor toegangsbeheer kun je Clash-dashboards toegang geven tot de Clash API op je lokale netwerk. Je kunt ook zelf bepalen welke websites toegang tot de API krijgen, zodat je deze niet voor iedereen hoeft open te stellen.

Zie [Clash API](/configuration/experimental/clash-api/).

**9**:

Zie [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box gebruikt fsnotify nu correct en blijft het doelbestand volgen als het wordt verwijderd of door een naamswijziging opnieuw wordt aangemaakt (bijvoorbeeld met `mv`).

Dit geldt voor alle padopties die herladen ondersteunen, waaronder `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` en `rule_set.path`.

**11**:

Enkele oudere Chrome-vingerafdrukken zijn verwijderd. Bij gebruik daarvan wordt teruggevallen op chrome. Zie [uTLS](/configuration/shared/tls#utls).

**12**:

Zie [Bronindeling](/configuration/rule-set/source-format/#version).

### 1.9.7

* Oplossingen en verbeteringen

#### 1.10.0-beta.11

* uTLS bijgewerkt naar v1.6.7 **1**

**1**:

Enkele oudere Chrome-vingerafdrukken zijn verwijderd. Bij gebruik daarvan wordt teruggevallen op chrome. Zie [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Regelitem `process_path_regex` toegevoegd
* Oplossingen en verbeteringen

_De zelfstandige macOS-versies van sing-box (>=1.9.5/<1.10.0-beta.11) starten niet meer op en geven daarbij geen foutmelding. Dit komt waarschijnlijk door een wijziging in het beveiligingsbeleid van Apple. Om ze te starten moet je de systeemextensie handmatig **Volledige schijftoegang** geven. In toekomstige versies wijzen we gebruikers hierop._

### 1.9.6

* Oplossingen en verbeteringen

### 1.9.5

* quic-go bijgewerkt naar v0.47.0
* Probleem opgelost waardoor de directe dialer geen domeinnamen omzette
* Ontbrekende foutmelding bij het opvragen van een lege DNS-cache hersteld
* Build met go1.23 gerepareerd
* Streamsniffer gerepareerd
* Onjuiste omleiding in de Clash API verholpen
* Lek in het gebeurteniskanaal van WireGuard verholpen
* Probleem opgelost waardoor verbindingen uit de cache leesdeadlines negeerden
* Probleem opgelost waardoor Windows een interface zonder verbinding als standaard koos
* Bundel-ID’s van de clients voor Apple-platforms bijgewerkt **1**

**1**:

Zie [Migratie](/migration/#updates-van-de-bundle-identifier-in-clients-voor-apple-platforms-bundle-identifier-updates-in-apple-platform-clients).

We werken er nog aan om alle sing-box-apps weer in de App Store te krijgen. We verwachten dit binnen een week af te ronden. SFI is al beschikbaar in de App Store en de overige apps via TestFlight.

#### 1.10.0-beta.8

* Oplossingen en verbeteringen

_Met hulp van een internetgebruiker werken we eraan om de sing-box-apps weer in de App Store te krijgen. We verwachten dit binnen een maand af te ronden. TestFlight is al beschikbaar._

#### 1.10.0-beta.7

* quic-go bijgewerkt naar v0.47.0
* Oplossingen en verbeteringen

#### 1.10.0-beta.6

* RDP-sniffer toegevoegd
* Oplossingen en verbeteringen

#### 1.10.0-beta.5

* Ondersteuning voor PNA toegevoegd aan de [Clash API](/configuration/experimental/clash-api/)
* Oplossingen en verbeteringen

#### 1.10.0-beta.3

* SSH-sniffer toegevoegd
* Oplossingen en verbeteringen

#### 1.10.0-beta.2

* Gebouwd met go1.23
* Oplossingen en verbeteringen

### 1.9.4

* quic-go bijgewerkt naar v0.46.0
* BBR-congestiecontrole van Hysteria2 bijgewerkt
* ipv4hint en ipv6hint in HTTPS-records worden gefilterd op basis van de domeinstrategie
* Crash op Android bij gebruik van procesregels verholpen
* Probleem opgelost waardoor adresfilterregels query’s voor andere recordtypen dan IP-adressen accepteerden
* UDP-server voor Shadowsocks AEAD-inbounds met meerdere gebruikers gerepareerd
* Standaardlijst met protocollen voor ALPN bij V2Ray QUIC-transport gecorrigeerd
* Standaardeindwaarde van de configuratieopties voor poortbereiken gecorrigeerd
* Opnieuw instellen van V2Ray-transporten hersteld
* Panic verholpen bij het genereren van regelsets met dubbele sleutels voor `domain_suffix`
* Lek van UDP-verbindingen tijdens protocolherkenning verholpen
* Oplossingen en verbeteringen

_Door problemen met onze ontwikkelaarsaccount bij Apple kun je sing-box-apps op Apple-platforms tijdelijk niet downloaden of bijwerken. Wil je bedrijf of organisatie ons helpen terug te keren naar de App Store, neem dan [contact met ons op](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go bijgewerkt naar v0.46.0
* Oplossingen en verbeteringen

#### 1.10.0-alpha.25

* Ondersteuning voor AdGuard DNS Filter toegevoegd **1**

**1**:

Met de nieuwe functie kun je filterlijsten van AdGuard DNS Filter in sing-box gebruiken zonder AdGuard Home.

Zie [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Ondersteuning voor Chromium toegevoegd aan de QUIC-sniffer
* Herkenning van het clienttype toegevoegd aan de QUIC-sniffer **1**
* Oplossingen en verbeteringen

**1**:

De QUIC-sniffer kan nu de servernaam correct uit Chromium-verzoeken halen en veelgebruikte QUIC-clients herkennen, waaronder Chromium, Safari, Firefox en quic-go (ook uquic dat zich voordoet als Chrome).

Zie [Protocolsniffing](/configuration/route/sniff/) en [Routeregel](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Geheugengebruik van regelsets geoptimaliseerd **1**
* Oplossingen en verbeteringen

**1**:

Zie [Bronindeling](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* DTLS-sniffer toegevoegd
* Oplossingen en verbeteringen

#### 1.10.0-alpha.19

* Opdracht `rule-set decompile` toegevoegd
* Ondersteuning voor IP-adressen toegevoegd aan de opdracht `rule-set match`
* Oplossingen en verbeteringen

#### 1.10.0-alpha.18

* Nieuw regelsettype `inline` toegevoegd **1**
* Automatisch herladen van lokale regelsets toegevoegd
* Gebruik van fsnotify bijgewerkt **2**
* Oplossingen en verbeteringen

**1**:

Met het nieuwe [regelsettype](/configuration/rule-set/) inline, dat ook het standaardtype wordt, kun je direct headless-regels schrijven zonder een regelsetbestand aan te maken.

**2**:

sing-box gebruikt fsnotify nu correct en blijft het doelbestand volgen als het wordt verwijderd of door een naamswijziging opnieuw wordt aangemaakt (bijvoorbeeld met `mv`).

Dit geldt voor alle padopties die herladen ondersteunen, waaronder `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` en `rule_set.path`.

#### 1.10.0-alpha.17

* Enkele chaotische wijzigingen **1**
* Regelitems `rule_set_ipcidr_match_source` hernoemd **2**
* Regelitem `rule_set_ip_cidr_accept_empty` voor DNS-adresfiltering toegevoegd **3**
* quic-go bijgewerkt naar v0.45.1
* Oplossingen en verbeteringen

**1**:

Mogelijk werkt er iets niet meer. Meld problemen met deze versie vooral.

**2**:

Het regelitem `rule_set_ipcidr_match_source` voor routeregels en DNS-regels heet nu `rule_set_ip_cidr_match_source`. De oude naam wordt in sing-box 1.11.0 verwijderd.

**3**:

Zie [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Opties toegevoegd om `auto-route` en `auto-redirect` aan te passen **1**
* Oplossingen en verbeteringen

**1**:

Zie [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) en [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Adresvelden voor TUN samengevoegd **1**
* Ondersteuning voor adreslijsten voor routering toegevoegd aan automatische omleiding **2**

**1**:

Zie [Migratie](/migration/#tun-adresvelden-zijn-samengevoegd-tun-address-fields-are-merged).

**2**:

Met de nieuwe functie kun je de IP-CIDR-regels voor bestemmingen uit de opgegeven regelsets automatisch in de firewall instellen.

Voor betere prestaties kan verkeer naar de opgegeven of juist de overige bestemmingen buiten de routes van sing-box om lopen. Zo kan de router rechtstreeks verkeer bijvoorbeeld in de hardware blijven verwerken.

Zie [route_address_set](/configuration/inbound/tun/#route_address_set) en [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Onjuiste configuratie van de forward-keten van nftables bij automatische omleiding verholpen
* Oplossingen en verbeteringen

### 1.9.3

* Oplossingen en verbeteringen

#### 1.10.0-alpha.10

* Oplossingen en verbeteringen

### 1.9.2

* Oplossingen en verbeteringen

#### 1.10.0-alpha.8

* Ondersteuning voor go1.18 en go1.19 beëindigd **1**
* quic-go bijgewerkt naar v0.45.0
* BBR-congestiecontrole van Hysteria2 bijgewerkt
* Oplossingen en verbeteringen

**1**:

Vanwege onderhoudsproblemen heb je voor het compileren van sing-box 1.10.0 ten minste Go 1.20 nodig.

### 1.9.1

* Oplossingen en verbeteringen

#### 1.10.0-alpha.7

* Oplossingen en verbeteringen

#### 1.10.0-alpha.5

* Automatische omleiding verbeterd **1**

**1**:

Ondersteuning voor nftables en het onderscheppen van DNS-verkeer is toegevoegd.

TUN-inbounds met `auto_route` en `auto_redirect` werken nu **zonder handmatige ingrepen** naar behoren op routers.

#### 1.10.0-alpha.4

* Automatische omleiding gerepareerd **1**
* Automatische routering op Linux verbeterd **2**

**1**:

TUN-inbounds met `auto_route` en `auto_redirect` werken nu naar behoren op routers.

**2**:

TUN-inbounds met `auto_route` en `strict_route` werken nu naar behoren op routers en servers. Wel moet je het gebruik van [exclude_interface](/configuration/inbound/tun/#exclude_interface) aanpassen.

#### 1.10.0-alpha.2

* Automatische omleiding verplaatst naar TUN **1**
* Oplossingen en verbeteringen

**1**:

Ondersteuning voor Linux toegevoegd.

Zie [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Afsluitende komma’s nu toegestaan in de JSON-configuratie
* Eenvoudige automatische omleiding toegevoegd voor Android **1**
* BitTorrent-sniffer toegevoegd **2**

**1**:

Hiermee kun je de redirect-inbound in de Android-client van sing-box gebruiken. De omleiding van TCP-verkeer over IPv4 wordt automatisch ingesteld via su.

Misschien verlicht dit de klachten van sommige mensen met een dwangstoornis die denken dat omleiding flink wat stroom bespaart ten opzichte van de HTTP-proxy van het systeem.

Zie [Redirect](/configuration/inbound/redirect/).

**2**:

Zie [Protocolsniffing](/configuration/route/sniff/).

### 1.9.0

* Oplossingen en verbeteringen

Belangrijke wijzigingen sinds 1.8

* Werking van `domain_suffix` aangepast **1**
* Indeling van `process_path` op Windows bijgewerkt **2**
* DNS-regelitems voor adresfiltering toegevoegd **3**
* Ondersteuning voor de DNS-opties voor `client-subnet` toegevoegd **4**
* Ondersteuning voor het cachen van geweigerde DNS-antwoorden toegevoegd **5**
* Opties `bypass_domain` en `search_domain` toegevoegd aan de HTTP-proxy van het platform **6**
* Ontbrekend item `rule_set_ipcidr_match_source` in DNS-regels hersteld **7**
* Gebeurtenissen voor energiebeheer van Windows worden nu verwerkt
* Cache voor Fake-IP-DNS-transport altijd uitgeschakeld als `dns.independent_cache` is uitgeschakeld
* Afkappen van DNS-antwoorden verbeterd
* Hysteria-protocol bijgewerkt
* quic-go bijgewerkt naar v0.43.1
* gVisor bijgewerkt naar 20240422.0
* Maatregelen tegen TunnelVision-aanvallen genomen **8**

**1**:

Zie [Migratie](/migration/#gedragsupdate-voor-domain_suffix-domain_suffix-behavior-update).

**2**:

Zie [Migratie](/migration/#indelingsupdate-voor-process_path-in-windows-process_path-format-update-on-windows).

**3**:

Met de nieuwe DNS-functie kun je via **DNS-lekken** nauwkeuriger bepalen voor welke Chinese websites je de proxy overslaat. Gebruik bij deze methode geen onversleutelde lokale DNS.

Zie [Oude adresfiltervelden](/configuration/dns/rule#verouderde-velden-voor-adresfilters-legacy-address-filter-fields).

[Clientvoorbeeld](/manual/proxy/client#verkeersomleiding-voor-chinese-gebruikers-traffic-bypass-usage-for-chinese-users) bijgewerkt.

**4**:

Zie [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) en [DNS-regels](/configuration/dns/rule).

Dankzij deze functie lekken er in de situatie uit `alpha.1` geen DNS-verzoeken meer. Daarom is het [clientvoorbeeld](/manual/proxy/client#verkeersomleiding-voor-chinese-gebruikers-traffic-bypass-usage-for-chinese-users) bijgewerkt.

**5**:

Met de nieuwe functie kun je de resultaten van controles met de [oude adresfiltervelden](/configuration/dns/rule/#verouderde-velden-voor-adresfilters-legacy-address-filter-fields) in de cache bewaren totdat ze verlopen.

**6**:

Zie de [TUN](/configuration/inbound/tun)-inbound.

**7**:

Zie [DNS-regel](/configuration/dns/rule/).

**8**:

Zie [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Oplossingen en verbeteringen

#### 1.9.0-rc.20

* `*_route_address` krijgt voorrang bij automatische routering op Linux
* `*_route_address` bij automatische routering op Darwin gerepareerd

#### 1.8.14

* Panic in Hysteria2 verholpen
* Oplossingen en verbeteringen

#### 1.9.0-rc.18

* Ondersteuning voor aangepaste voorvoegsels toegevoegd aan de opties voor EDNS0 Client Subnet
* Crash in Hysteria2 verholpen
* Gegevensbeschadiging bij `store_rdrc` verholpen
* quic-go bijgewerkt naar v0.43.1
* Oplossingen en verbeteringen

#### 1.9.0-rc.16

* Maatregelen tegen TunnelVision-aanvallen genomen **1**
* Oplossingen en verbeteringen

**1**:

Zie [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Oplossingen en verbeteringen

#### 1.8.13

* Fake-IP-toewijzing hersteld
* Oplossingen en verbeteringen

#### 1.9.0-rc.14

* Oplossingen en verbeteringen

#### 1.9.0-rc.13

* Hysteria-protocol bijgewerkt
* quic-go bijgewerkt naar v0.43.0
* gVisor bijgewerkt naar 20240422.0
* Oplossingen en verbeteringen

#### 1.8.12

* Er zijn nu officiële APT- en DNF-pakketbronnen **1**
* Pakket-MTU voor QUIC-protocollen gecorrigeerd
* Oplossingen en verbeteringen

**1**:

Ze bevatten stabiele en bètaversies. Zie <https://sing-box.sagernet.org/installation/package-manager/>.

#### 1.9.0-rc.11

* Oplossingen en verbeteringen

#### 1.8.11

* Oplossingen en verbeteringen

#### 1.8.10

* Oplossingen en verbeteringen

#### 1.9.0-beta.17

* `quic-go` bijgewerkt naar v0.42.0
* Oplossingen en verbeteringen

#### 1.9.0-beta.16

* Oplossingen en verbeteringen

_Apple heeft onze distributie via TestFlight tijdelijk geblokkeerd, mogelijk vanwege het grote aantal bètaversies. Je kunt momenteel niet deelnemen aan de test of de bètaversie van sing-box installeren of bijwerken. Wacht geduldig tot dit is afgehandeld._

#### 1.9.0-beta.14

* gVisor bijgewerkt naar 20240212.0-65-g71212d503
* Oplossingen en verbeteringen

#### 1.8.9

* Oplossingen en verbeteringen

#### 1.8.8

* Oplossingen en verbeteringen

#### 1.9.0-beta.7

* Oplossingen en verbeteringen

#### 1.9.0-beta.6

* DNS-regelitems voor adresfiltering gerepareerd **1**
* Probleem opgelost waardoor de DNS-outbound onjuiste gegevens teruggaf
* Oplossingen en verbeteringen

**1**:

Er is een probleem opgelost waardoor een DNS-regel voor adresfiltering onder bepaalde omstandigheden ten onrechte werd afgewezen. Als je `store_rdrc` hebt ingeschakeld om de resultaten op te slaan, overweeg dan het cachebestand te wissen.

#### 1.8.7

* Oplossingen en verbeteringen

#### 1.9.0-alpha.15

* Oplossingen en verbeteringen

#### 1.9.0-alpha.14

* Afkappen van DNS-antwoorden verbeterd
* Oplossingen en verbeteringen

#### 1.9.0-alpha.13

* Oplossingen en verbeteringen

#### 1.8.6

* Oplossingen en verbeteringen

#### 1.9.0-alpha.12

* Gebeurtenissen voor energiebeheer van Windows worden nu verwerkt
* Cache voor Fake-IP-DNS-transport altijd uitgeschakeld als `dns.independent_cache` is uitgeschakeld
* Oplossingen en verbeteringen

#### 1.9.0-alpha.11

* Ontbrekend item `rule_set_ipcidr_match_source` in DNS-regels hersteld **1**
* Oplossingen en verbeteringen

**1**:

Zie [DNS-regel](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Opties `bypass_domain` en `search_domain` toegevoegd aan de HTTP-proxy van het platform **1**
* Oplossingen en verbeteringen

**1**:

Zie de [TUN](/configuration/inbound/tun)-inbound.

#### 1.9.0-alpha.8

* Ondersteuning voor het cachen van geweigerde DNS-antwoorden toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Met de nieuwe functie kun je de resultaten van controles met de [oude adresfiltervelden](/configuration/dns/rule/#verouderde-velden-voor-adresfilters-legacy-address-filter-fields) in de cache bewaren totdat ze verlopen.

#### 1.9.0-alpha.7

* gVisor bijgewerkt naar 20240206.0
* Oplossingen en verbeteringen

#### 1.9.0-alpha.6

* Oplossingen en verbeteringen

#### 1.9.0-alpha.3

* `quic-go` bijgewerkt naar v0.41.0
* Oplossingen en verbeteringen

#### 1.9.0-alpha.2

* Ondersteuning voor de DNS-opties voor `client-subnet` toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Zie [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) en [DNS-regels](/configuration/dns/rule).

Dankzij deze functie lekken er in de situatie uit `alpha.1` geen DNS-verzoeken meer. Daarom is het [clientvoorbeeld](/manual/proxy/client#verkeersomleiding-voor-chinese-gebruikers-traffic-bypass-usage-for-chinese-users) bijgewerkt.

#### 1.9.0-alpha.1

* Werking van `domain_suffix` aangepast **1**
* Indeling van `process_path` op Windows bijgewerkt **2**
* DNS-regelitems voor adresfiltering toegevoegd **3**

**1**:

Zie [Migratie](/migration/#gedragsupdate-voor-domain_suffix-domain_suffix-behavior-update).

**2**:

Zie [Migratie](/migration/#indelingsupdate-voor-process_path-in-windows-process_path-format-update-on-windows).

**3**:

Met de nieuwe DNS-functie kun je via **DNS-lekken** nauwkeuriger bepalen voor welke Chinese websites je de proxy overslaat. Gebruik bij deze methode geen onversleutelde lokale DNS.

Zie [Oude adresfiltervelden](/configuration/dns/rule#verouderde-velden-voor-adresfilters-legacy-address-filter-fields).

[Clientvoorbeeld](/manual/proxy/client#verkeersomleiding-voor-chinese-gebruikers-traffic-bypass-usage-for-chinese-users) bijgewerkt.

#### 1.8.5

* Oplossingen en verbeteringen

#### 1.8.4

* Oplossingen en verbeteringen

#### 1.8.2

* Oplossingen en verbeteringen

#### 1.8.1

* Oplossingen en verbeteringen

### 1.8.0

* Oplossingen en verbeteringen

Belangrijke wijzigingen sinds 1.7

* Instellingen voor het cachebestand verplaatst van de Clash API naar afzonderlijke opties **1**
* Introductie van [regelsets](/configuration/rule-set/) **2**
* Opdrachten `sing-box geoip`, `sing-box geosite` en `sing-box rule-set` toegevoegd **3**
* Geneste logische regels toegestaan **4**
* `source_ip_is_private` en `ip_is_private` zijn nu zelfstandige regels **5**
* Context toegevoegd aan foutmeldingen bij het decoderen van JSON **6**
* Interne Fake-IP-query’s worden geweigerd **7**
* Ondersteuning voor GSO toegevoegd aan de systeeminterfaces van TUN en WireGuard **8**
* `idle_timeout` toegevoegd aan de URLTest-outbound **9**
* Eenvoudige loopbackdetectie toegevoegd
* Geheugengebruik van inactieve verbindingen geoptimaliseerd
* uTLS bijgewerkt naar 1.5.4 **10**
* Afhankelijkheden bijgewerkt **11**

**1**:

Zie [Cachebestand](/configuration/experimental/cache-file/) en [Migratie](/migration/#cachebestand-migreren-van-clash-api-naar-onafhankelijke-opties-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Een regelset is een zelfstandige verzameling regels die je voor betere prestaties naar een binair bestand kunt compileren. Vergeleken met de oude GeoIP- en Geosite-bestanden kan een regelset meer soorten regels bevatten, sneller laden, minder geheugen gebruiken en automatisch worden bijgewerkt.

Zie [Route#rule_set](/configuration/route/#rule_set), [Routeregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regelset](/configuration/rule-set/), [Bronindeling](/configuration/rule-set/source-format/) en [Headless-regel](/configuration/rule-set/headless-rule/).

Zie [GeoIP migreren naar regelsets](/migration/#geoip-migreren-naar-regelsets-migrate-geoip-to-rule-sets) en [Geosite migreren naar regelsets](/migration/#geosite-migreren-naar-regelsets-migrate-geosite-to-rule-sets) voor de migratie van GEO-gegevens.

**3**:

Met de nieuwe opdrachten beheer je GeoIP-, Geosite- en regelsetbestanden en migreer je GEO-gegevens naar regelsets.

**4**:

In routeregels, DNS-regels en de nieuwe headless-regels kun je logische regels nu in elkaar nesten.

**5**:

GeoIP heeft nooit een land met de naam `private` gehad. V2Ray implementeerde dit intern. Omdat GeoIP is verouderd, hebben we hier een zelfstandige regel van gemaakt. Zie [Migratie](/migration/#geoip-migreren-naar-regelsets-migrate-geoip-to-rule-sets).

**6**:

Foutmeldingen bij het ontleden van JSON bevatten nu het volledige pad naar de huidige sleutel. Dit werkt alleen bij compilatie met Go 1.21 of nieuwer.

**7**:

Alle interne DNS-query’s slaan nu DNS-regels met een `server` van het type `fakeip` over. Ook kan de standaard-DNS-server niet meer van het type `fakeip` zijn.

Deze wijziging maakt onjuist gebruik bewust onmogelijk. Doorgaans hoef je niets te doen.

**8**:

Zie de [TUN](/configuration/inbound/tun/)-inbound en de [WireGuard](/configuration/outbound/wireguard/)-outbound.

**9**:

Als URLTest een bepaalde tijd inactief is, worden de geplande latentietests gepauzeerd.

**10**:

Er zijn enkele nieuwe [vingerafdrukken](/configuration/shared/tls#utls) toegevoegd. Vanaf deze versie vereist uTLS bovendien minimaal Go 1.20.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` en `wireguard-go` bijgewerkt naar de nieuwste versie, `quic-go` naar `0.40.1` en `gvisor` naar `20231204.0`

#### 1.8.0-rc.11

* Oplossingen en verbeteringen

#### 1.7.8

* Oplossingen en verbeteringen

#### 1.8.0-rc.10

* Oplossingen en verbeteringen

#### 1.7.7

* Validatie van `path` voor V2Ray-transport gecorrigeerd **1**
* Oplossingen en verbeteringen

**1**:

Zie [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Oplossingen en verbeteringen

#### 1.8.0-rc.3

* Validatie van `path` voor V2Ray-transport gecorrigeerd **1**
* Oplossingen en verbeteringen

**1**:

Zie [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Oplossingen en verbeteringen

#### 1.8.0-rc.1

* Oplossingen en verbeteringen

#### 1.8.0-beta.9

* Eenvoudige loopbackdetectie toegevoegd
* Oplossingen en verbeteringen

#### 1.7.5

* Oplossingen en verbeteringen

#### 1.8.0-alpha.17

* Ondersteuning voor GSO toegevoegd aan de systeeminterfaces van TUN en WireGuard **1**
* uTLS bijgewerkt naar 1.5.4 **2**
* Afhankelijkheden bijgewerkt **3**
* Oplossingen en verbeteringen

**1**:

Zie de [TUN](/configuration/inbound/tun/)-inbound en de [WireGuard](/configuration/outbound/wireguard/)-outbound.

**2**:

Er zijn enkele nieuwe [vingerafdrukken](/configuration/shared/tls#utls) toegevoegd. Vanaf deze versie vereist uTLS bovendien minimaal Go 1.20.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` en `wireguard-go` bijgewerkt naar de nieuwste versie en `gvisor` naar `20231204.0`

Hierdoor werkt er misschien iets niet meer. Succes.

#### 1.7.4

* Oplossingen en verbeteringen

_Vanwege de lange wachttijd brengen we deze versie uit zonder de goedkeuring van de App Store van Apple af te wachten. Updates voor Apple-platforms komen daardoor later._

#### 1.8.0-alpha.16

* Oplossingen en verbeteringen

#### 1.8.0-alpha.15

* Enkele chaotische wijzigingen **1**
* Oplossingen en verbeteringen

**1**:

Deze optimalisatie van het geheugengebruik van inactieve verbindingen kan gevolgen hebben voor de volgende protocollen.

| Protocol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-proxyserver | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplex | ✗ | ✓ |
| Gewone TLS (Trojan/VLESS zonder extra subprotocollen) | ✓ | /                |
| Overige protocollen | ✗ | ✗ |

Tegelijkertijd kan alles wat hiervoor werkte nu stuk zijn. Meld problemen met deze versie vooral.

#### 1.8.0-alpha.13

* Oplossingen en verbeteringen

#### 1.8.0-alpha.10

* `idle_timeout` toegevoegd aan de URLTest-outbound **1**
* Oplossingen en verbeteringen

**1**:

Als URLTest een bepaalde tijd inactief is, worden de geplande latentietests gepauzeerd.

#### 1.7.2

* Oplossingen en verbeteringen

#### 1.8.0-alpha.8

* Context toegevoegd aan foutmeldingen bij het decoderen van JSON **1**
* Interne Fake-IP-query’s worden geweigerd **2**
* Oplossingen en verbeteringen

**1**:

Foutmeldingen bij het ontleden van JSON bevatten nu het volledige pad naar de huidige sleutel. Dit werkt alleen bij compilatie met Go 1.21 of nieuwer.

**2**:

Alle interne DNS-query’s slaan nu DNS-regels met een `server` van het type `fakeip` over. Ook kan de standaard-DNS-server niet meer van het type `fakeip` zijn.

Deze wijziging maakt onjuist gebruik bewust onmogelijk. Doorgaans hoef je niets te doen.

#### 1.8.0-alpha.7

* Oplossingen en verbeteringen

#### 1.7.1

* Oplossingen en verbeteringen

#### 1.8.0-alpha.6

* Logica voor het toetsen aan regelsets gecorrigeerd **1**
* Oplossingen en verbeteringen

**1**:

De regels in het regelitem `rule_set` kun je nu beschouwen als logisch samengevoegd met de regel die de regelsets gebruikt. Er geldt dus geen strikte EN-logica meer.

#### 1.8.0-alpha.5

* Regelsets worden parallel geïnitialiseerd
* `source_ip_is_private` en `ip_is_private` zijn nu zelfstandige regels **1**

**1**:

GeoIP heeft nooit een land met de naam `private` gehad. V2Ray implementeerde dit intern. Omdat GeoIP is verouderd, hebben we hier een zelfstandige regel van gemaakt. Zie [Migratie](/migration/#geoip-migreren-naar-regelsets-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Instellingen voor het cachebestand verplaatst van de Clash API naar afzonderlijke opties **1**
* Introductie van [regelsets](/configuration/rule-set/) **2**
* Opdrachten `sing-box geoip`, `sing-box geosite` en `sing-box rule-set` toegevoegd **3**
* Geneste logische regels toegestaan **4**

**1**:

Zie [Cachebestand](/configuration/experimental/cache-file/) en [Migratie](/migration/#cachebestand-migreren-van-clash-api-naar-onafhankelijke-opties-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Een regelset is een zelfstandige verzameling regels die je voor betere prestaties naar een binair bestand kunt compileren. Vergeleken met de oude GeoIP- en Geosite-bestanden kan een regelset meer soorten regels bevatten, sneller laden, minder geheugen gebruiken en automatisch worden bijgewerkt.

Zie [Route#rule_set](/configuration/route/#rule_set), [Routeregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regelset](/configuration/rule-set/), [Bronindeling](/configuration/rule-set/source-format/) en [Headless-regel](/configuration/rule-set/headless-rule/).

Zie [GeoIP migreren naar regelsets](/migration/#geoip-migreren-naar-regelsets-migrate-geoip-to-rule-sets) en [Geosite migreren naar regelsets](/migration/#geosite-migreren-naar-regelsets-migrate-geosite-to-rule-sets) voor de migratie van GEO-gegevens.

**3**:

Met de nieuwe opdrachten beheer je GeoIP-, Geosite- en regelsetbestanden en migreer je GEO-gegevens naar regelsets.

**4**:

In routeregels, DNS-regels en de nieuwe headless-regels kun je logische regels nu in elkaar nesten.

### 1.7.0

* Oplossingen en verbeteringen

Belangrijke wijzigingen sinds 1.6

* [Ondersteuning voor het uitsluiten van routes](/configuration/inbound/tun/) toegevoegd aan de TUN-inbound
* [Luisteroptie voor inbounds](/configuration/shared/listen/) `udp_disable_domain_unmapping` toegevoegd **1**
* Ondersteuning voor [V2Ray-transport via HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) toegevoegd **2**
* Multiplex- en UoT-server verplaatst naar de inbound **3**
* Ondersteuning voor TCP Brutal toegevoegd aan multiplexing **4**
* `wifi_ssid` en `wifi_bssid` toegevoegd aan routeregels en DNS-regels **5**
* quic-go bijgewerkt naar v0.40.0
* gVisor bijgewerkt naar 20231113.0

**1**:

Als deze optie is ingeschakeld, bevat het antwoord op een UDP-proxyverzoek aan een domein het oorspronkelijke pakketadres in plaats van de daaraan gekoppelde domeinnaam.

Deze optie zorgt voor compatibiliteit met clients die geen UDP-pakketten met een domeinnaam als adres kunnen ontvangen, zoals Surge.

**2**:

Geïntroduceerd in V2Ray 5.10.0.

Het nieuwe HTTPUpgrade-transport presteert beter dan WebSocket en leent zich beter voor misbruik van CDN’s.

**3**:

Vanaf 1.7.0 is multiplexing niet meer standaard ingeschakeld. Je moet de functie expliciet inschakelen in de inboundopties.

**4**

Dit is het Brutal-algoritme voor congestiecontrole van Hysteria, toegepast op TCP. Je moet op de Linux-server een kernelmodule installeren. Zie [TCP Brutal](/configuration/shared/tcp-brutal/) voor meer informatie.

**5**:

Alleen ondersteund in de grafische clients voor Android en Apple-platforms.

#### 1.7.0-rc.3

* Oplossingen en verbeteringen

#### 1.6.7

* Knop toegevoegd aan de zelfstandige grafische macOS-client om de systeemextensie te verwijderen
* Ontbrekende gebruikerscontext voor UDP in TUIC- en Hysteria2-inbounds hersteld
* Oplossingen en verbeteringen

#### 1.7.0-rc.2

* Ontbrekende gebruikerscontext voor UDP in TUIC- en Hysteria2-inbounds hersteld
* Knop toegevoegd aan de zelfstandige grafische macOS-client om de systeemextensie te verwijderen

#### 1.6.6

* Oplossingen en verbeteringen

#### 1.7.0-rc.1

* Oplossingen en verbeteringen

#### 1.7.0-beta.5

* gVisor bijgewerkt naar 20231113.0
* Oplossingen en verbeteringen

#### 1.7.0-beta.4

* `wifi_ssid` en `wifi_bssid` toegevoegd aan routeregels en DNS-regels **1**
* Oplossingen en verbeteringen

**1**:

Alleen ondersteund in de grafische clients voor Android en Apple-platforms.

#### 1.7.0-beta.3

* Probleem opgelost waardoor een TTL van nul ten onrechte werd teruggezet
* Oplossingen en verbeteringen

#### 1.6.5

* Crash na mislukte authenticatie bij een TUIC-inbound verholpen
* Oplossingen en verbeteringen

#### 1.7.0-beta.2

* Crash na mislukte authenticatie bij een TUIC-inbound verholpen
* quic-go bijgewerkt naar v0.40.0
* Oplossingen en verbeteringen

#### 1.6.4

* Oplossingen en verbeteringen

#### 1.7.0-beta.1

* Oplossingen en verbeteringen

#### 1.6.3

* Automatisch bijwerken van profielen op iOS en Android hersteld
* Oplossingen en verbeteringen

#### 1.7.0-alpha.11

* Automatisch bijwerken van profielen op iOS en Android hersteld
* Oplossingen en verbeteringen

#### 1.7.0-alpha.10

* Probleem opgelost waardoor tcp-brutal niet werkte met TLS
* Probleem opgelost waardoor de Android-client soms niet afsloot
* Oplossingen en verbeteringen

#### 1.6.2

* Oplossingen en verbeteringen

#### 1.6.1

* Onze [Android-client](/clients/android/) is nu beschikbaar in de Google Play Store ▶️
* Oplossingen en verbeteringen

#### 1.7.0-alpha.6

* Oplossingen en verbeteringen

#### 1.7.0-alpha.4

* Multiplex- en UoT-server verplaatst naar de inbound **1**
* Ondersteuning voor TCP Brutal toegevoegd aan multiplexing **2**

**1**:

Vanaf 1.7.0 is multiplexing niet meer standaard ingeschakeld. Je moet de functie expliciet inschakelen in de inboundopties.

**2**

Dit is het Brutal-algoritme voor congestiecontrole van Hysteria, toegepast op TCP. Je moet op de Linux-server een kernelmodule installeren. Zie [TCP Brutal](/configuration/shared/tcp-brutal/) voor meer informatie.

#### 1.7.0-alpha.3

* Ondersteuning voor [V2Ray-transport via HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Geïntroduceerd in V2Ray 5.10.0.

Het nieuwe HTTPUpgrade-transport presteert beter dan WebSocket en leent zich beter voor misbruik van CDN’s.

### 1.6.0

* Oplossingen en verbeteringen

Belangrijke wijzigingen sinds 1.5

* Onze [client voor Apple tvOS](/clients/apple/) is nu beschikbaar in de App Store 🍎
* BBR-congestiecontrole voor TUIC en Hysteria2 bijgewerkt **1**
* Brutal-congestiecontrole voor Hysteria2 bijgewerkt
* Optie `brutal_debug` toegevoegd aan Hysteria2
* Oude Hysteria-protocol bijgewerkt **2**
* Opdracht toegevoegd om een zelfondertekend TLS-certificaat en sleutelpaar te genereren
* [Verouderde functies](/deprecated/) volgens afspraak verwijderd

**1**:

Geen van de bestaande Go-implementaties van BBR-congestiecontrole is beoordeeld of met unittests getest. Deze update is bedoeld om problemen met meervoudige verzending in de oude implementatie op te lossen en kan nieuwe problemen veroorzaken.

**2**

Na overleg met de oorspronkelijke auteur zijn de Brutal-congestiecontrole en QUIC-protocolparameters van het oude protocol (Hysteria 1) in overeenstemming gebracht met Hysteria 2.

#### 1.7.0-alpha.2

* Fouten uit 1.7.0-alpha.1 verholpen

#### 1.7.0-alpha.1

* [Ondersteuning voor het uitsluiten van routes](/configuration/inbound/tun/) toegevoegd aan de TUN-inbound
* [Luisteroptie voor inbounds](/configuration/shared/listen/) `udp_disable_domain_unmapping` toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Als deze optie is ingeschakeld, bevat het antwoord op een UDP-proxyverzoek aan een domein het oorspronkelijke pakketadres in plaats van de daaraan gekoppelde domeinnaam.

Deze optie zorgt voor compatibiliteit met clients die geen UDP-pakketten met een domeinnaam als adres kunnen ontvangen, zoals Surge.

#### 1.5.5

* `auto_route` voor IPv6 op Linux gerepareerd **1**
* Aparte builds voor oudere Windows- en macOS-systemen toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

Als `auto_route` is ingeschakeld en `strict_route` is uitgeschakeld, is het apparaat nu bereikbaar vanaf externe IPv6-adressen.

**2**:

Gebouwd met Go 1.20, de laatste versie die werkt op Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra en macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Oplossingen en verbeteringen

#### 1.6.0-rc.1

* Aparte builds voor oudere Windows- en macOS-systemen toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Gebouwd met Go 1.20, de laatste versie die werkt op Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra en macOS 10.14 Mojave.

#### 1.6.0-beta.4

* `auto_route` voor IPv6 op Linux gerepareerd **1**
* Oplossingen en verbeteringen

**1**:

Als `auto_route` is ingeschakeld en `strict_route` is uitgeschakeld, is het apparaat nu bereikbaar vanaf externe IPv6-adressen.

#### 1.5.4

* Crash van de Clash-cache op arm32-apparaten verholpen
* Oplossingen en verbeteringen

#### 1.6.0-beta.3

* Oude Hysteria-protocol bijgewerkt **1**
* Oplossingen en verbeteringen

**1**

Na overleg met de oorspronkelijke auteur zijn de Brutal-congestiecontrole en QUIC-protocolparameters van het oude protocol (Hysteria 1) in overeenstemming gebracht met Hysteria 2.

#### 1.6.0-beta.2

* Opdracht toegevoegd om een zelfondertekend TLS-certificaat en sleutelpaar te genereren
* Brutal-congestiecontrole voor Hysteria2 bijgewerkt
* Crash van de Clash-cache op arm32-apparaten verholpen
* golang.org/x/net bijgewerkt naar v0.17.0
* Oplossingen en verbeteringen

#### 1.6.0-beta.3

* Oude Hysteria-protocol bijgewerkt **1**
* Oplossingen en verbeteringen

**1**

Na overleg met de oorspronkelijke auteur zijn de Brutal-congestiecontrole en QUIC-protocolparameters van het oude protocol (Hysteria 1) in overeenstemming gebracht met Hysteria 2.

#### 1.6.0-beta.2

* Opdracht toegevoegd om een zelfondertekend TLS-certificaat en sleutelpaar te genereren
* Brutal-congestiecontrole voor Hysteria2 bijgewerkt
* Crash van de Clash-cache op arm32-apparaten verholpen
* golang.org/x/net bijgewerkt naar v0.17.0
* Oplossingen en verbeteringen

#### 1.5.3

* Compatibiliteit met Android 14 hersteld
* Oplossingen en verbeteringen

#### 1.6.0-beta.1

* Oplossingen en verbeteringen

#### 1.6.0-alpha.5

* Compatibiliteit met Android 14 hersteld
* BBR-congestiecontrole voor TUIC en Hysteria2 bijgewerkt **1**
* Oplossingen en verbeteringen

**1**:

Geen van de bestaande Go-implementaties van BBR-congestiecontrole is beoordeeld of met unittests getest. Deze update is bedoeld om een geheugenlek te verhelpen in de nieuwe implementatie uit 1.6.0-alpha.1 en kan nieuwe problemen veroorzaken.

#### 1.6.0-alpha.4

* Optie `brutal_debug` toegevoegd aan Hysteria2
* Oplossingen en verbeteringen

#### 1.5.2

* Onze [client voor Apple tvOS](/clients/apple/) is nu beschikbaar in de App Store 🍎
* Oplossingen en verbeteringen

#### 1.6.0-alpha.3

* Oplossingen en verbeteringen

#### 1.6.0-alpha.2

* Oplossingen en verbeteringen

#### 1.5.1

* Oplossingen en verbeteringen

#### 1.6.0-alpha.1

* BBR-congestiecontrole voor TUIC en Hysteria2 bijgewerkt **1**
* quic-go bijgewerkt naar v0.39.0
* gVisor bijgewerkt naar 20230814.0
* [Verouderde functies](/deprecated/) volgens afspraak verwijderd
* Oplossingen en verbeteringen

**1**:

Geen van de bestaande Go-implementaties van BBR-congestiecontrole is beoordeeld of met unittests getest. Deze update is bedoeld om problemen met meervoudige verzending in de oude implementatie op te lossen en kan nieuwe problemen veroorzaken.

### 1.5.0

* Oplossingen en verbeteringen

Belangrijke wijzigingen sinds 1.4

* Ondersteuning voor de [ECH-server](/configuration/shared/tls/) toegevoegd aan TLS
* Configuratie van de TLS ECH-client verbeterd
* Generator voor TLS ECH-sleutelparen toegevoegd **1**
* Ondersteuning voor TLS ECH toegevoegd aan protocollen op basis van QUIC **2**
* KDE-ondersteuning toegevoegd voor de optie `set_system_proxy` van de HTTP-inbound
* Ondersteuning voor het Hysteria2-protocol toegevoegd **3**
* Optie `interrupt_exist_connections` toegevoegd aan de outbounds `Selector` en `URLTest` **4**
* Ondersteuning voor de DNS01-challenge toegevoegd aan de ACME-uitgever van TLS-certificaten **5**
* Opdracht `merge` toegevoegd **6**
* [Verouderde functies](/deprecated/) gemarkeerd

**1**:

Gebruik de opdracht `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`.

**2**:

Alle inbounds en outbounds worden ondersteund, waaronder `Naiveproxy`, `Hysteria[/2]`, `TUIC` en `V2ray QUIC transport`.

**3**:

Zie [Hysteria2-inbound](/configuration/inbound/hysteria2/) en [Hysteria2-outbound](/configuration/outbound/hysteria2/).

Zie [https://v2.hysteria.network](https://v2.hysteria.network) voor een beschrijving van het protocol.

**4**:

Bestaande verbindingen verbreken zodra de geselecteerde outbound verandert.

Deze instelling geldt alleen voor inkomende verbindingen. Interne verbindingen worden altijd verbroken.

**5**:

Alleen `Alibaba Cloud DNS` en `Cloudflare` worden ondersteund. Zie [ACME-velden](/configuration/shared/tls#acme-velden-acme-fields) en [Velden voor de DNS01-challenge](/configuration/shared/dns01_challenge/).

**6**:

Deze opdracht verwerkt ook verwijzingen naar bestanden in de configuratie en neemt de inhoud ervan rechtstreeks in de configuratie op, bijvoorbeeld TLS-certificaten of persoonlijke SSH-sleutels.

#### 1.5.0-rc.6

* Oplossingen en verbeteringen

#### 1.4.6

* Oplossingen en verbeteringen

#### 1.5.0-rc.5

* Kwetsbaarheid door onjuiste authenticatie in de SOCKS5-inbound verholpen
* Oplossingen en verbeteringen

**Beveiligingsadvies**

Deze update verhelpt een kwetsbaarheid door onjuiste authenticatie in de SOCKS-inbound van sing-box. Door deze kwetsbaarheid kan een aanvaller met speciaal samengestelde verzoeken de gebruikersauthenticatie omzeilen. Stel je een SOCKS-server met gebruikersauthenticatie beschikbaar in een onveilige omgeving, dan raden we je aan onmiddellijk bij te werken.

#### 1.4.5

* Kwetsbaarheid door onjuiste authenticatie in de SOCKS5-inbound verholpen
* Oplossingen en verbeteringen

**Beveiligingsadvies**

Deze update verhelpt een kwetsbaarheid door onjuiste authenticatie in de SOCKS-inbound van sing-box. Door deze kwetsbaarheid kan een aanvaller met speciaal samengestelde verzoeken de gebruikersauthenticatie omzeilen. Stel je een SOCKS-server met gebruikersauthenticatie beschikbaar in een onveilige omgeving, dan raden we je aan onmiddellijk bij te werken.

#### 1.5.0-rc.3

* Oplossingen en verbeteringen

#### 1.5.0-beta.12

* Opdracht `merge` toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Deze opdracht verwerkt ook verwijzingen naar bestanden in de configuratie en neemt de inhoud ervan rechtstreeks in de configuratie op, bijvoorbeeld TLS-certificaten of persoonlijke SSH-sleutels.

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

* Ondersteuning voor de DNS01-challenge toegevoegd aan de ACME-uitgever van TLS-certificaten **1**
* Oplossingen en verbeteringen

**1**:

Alleen `Alibaba Cloud DNS` en `Cloudflare` worden ondersteund. Zie [ACME-velden](/configuration/shared/tls#acme-velden-acme-fields) en [Velden voor de DNS01-challenge](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Optie `interrupt_exist_connections` toegevoegd aan de outbounds `Selector` en `URLTest` **1**
* Oplossingen en verbeteringen

**1**:

Bestaande verbindingen verbreken zodra de geselecteerde outbound verandert.

Deze instelling geldt alleen voor inkomende verbindingen. Interne verbindingen worden altijd verbroken.

#### 1.4.3

* Oplossingen en verbeteringen

#### 1.5.0-beta.8

* Oplossingen en verbeteringen

#### 1.4.2

* Oplossingen en verbeteringen

#### 1.5.0-beta.6

* Compatibiliteitsproblemen met de officiële Hysteria2-server en -client verholpen
* Oplossingen en verbeteringen
* [Verouderde functies](/deprecated/) gemarkeerd

#### 1.5.0-beta.3

* Oplossingen en verbeteringen
* Hysteria2-documentatie bijgewerkt **1**

**1**:

Opmerkingen toegevoegd over compatibiliteitsproblemen met de officiële Hysteria2-server en -client bij gebruik van `fastOpen=false` of een UDP-MTU van 1200 of hoger.

#### 1.5.0-beta.2

* Ondersteuning voor het Hysteria2-protocol toegevoegd **1**
* Oplossingen en verbeteringen

**1**:

Zie [Hysteria2-inbound](/configuration/inbound/hysteria2/) en [Hysteria2-outbound](/configuration/outbound/hysteria2/).

Zie [https://v2.hysteria.network](https://v2.hysteria.network) voor een beschrijving van het protocol.

#### 1.5.0-beta.1

* Ondersteuning voor de [ECH-server](/configuration/shared/tls/) toegevoegd aan TLS
* Configuratie van de TLS ECH-client verbeterd
* Generator voor TLS ECH-sleutelparen toegevoegd **1**
* Ondersteuning voor TLS ECH toegevoegd aan protocollen op basis van QUIC **2**
* KDE-ondersteuning toegevoegd voor de optie `set_system_proxy` van de HTTP-inbound

**1**:

Gebruik de opdracht `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`.

**2**:

Alle inbounds en outbounds worden ondersteund, waaronder `Naiveproxy`, `Hysteria`, `TUIC` en `V2ray QUIC transport`.

#### 1.4.1

* Oplossingen en verbeteringen

### 1.4.0

* Fouten verholpen en afhankelijkheden bijgewerkt

Belangrijke wijzigingen sinds 1.3

* Ondersteuning voor TUIC toegevoegd **1**
* Optie `udp_over_stream` toegevoegd aan de TUIC-client **2**
* Ondersteuning voor Multipath TCP toegevoegd **3**
* Opties `include_interface` en `exclude_interface` toegevoegd aan de TUN-inbound
* Terugkerende taken worden gepauzeerd als er geen netwerk is of het apparaat inactief is
* Clients voor Android en Apple-platforms verbeterd

*1*:

Zie [TUIC-inbound](/configuration/inbound/tuic/) en [TUIC-outbound](/configuration/outbound/tuic/).

**2**:

Dit is een aanpassing van het [UDP-over-TCP-protocol](/configuration/shared/udp-over-tcp/) voor TUIC. Hiermee kun je UDP-verkeer doorsturen via QUIC-streams, een modus die TUIC zelf niet biedt. Omdat dit een aanvullend protocol is, moet je op de server sing-box of een ander programma gebruiken dat dit protocol ondersteunt.

Bij normaal gebruik van een UDP-proxy biedt deze modus geen voordeel. Gebruik de modus alleen voor het doorsturen van doorlopend UDP-verkeer (voornamelijk QUIC-streams).

*3*:

Hiervoor moet sing-box met Go 1.21 zijn gecompileerd.

#### 1.4.0-rc.3

* Oplossingen en verbeteringen

#### 1.4.0-rc.2

* Oplossingen en verbeteringen

#### 1.4.0-rc.1

* UDP in TUIC gerepareerd

#### 1.4.0-beta.6

* Optie `udp_over_stream` toegevoegd aan de TUIC-client **1**
* Opties `include_interface` en `exclude_interface` toegevoegd aan de TUN-inbound
* Oplossingen en verbeteringen

**1**:

Dit is een aanpassing van het [UDP-over-TCP-protocol](/configuration/shared/udp-over-tcp/) voor TUIC. Hiermee kun je UDP-verkeer doorsturen via QUIC-streams, een modus die TUIC zelf niet biedt. Omdat dit een aanvullend protocol is, moet je op de server sing-box of een ander programma gebruiken dat dit protocol ondersteunt.

Bij normaal gebruik van een UDP-proxy biedt deze modus geen voordeel. Gebruik de modus alleen voor het doorsturen van doorlopend UDP-verkeer (voornamelijk QUIC-streams).

#### 1.4.0-beta.5

* Oplossingen en verbeteringen

#### 1.4.0-beta.4

* Grafische clients onthouden nu welke groepen zijn uitgeklapt
* Oplossingen en verbeteringen

#### 1.4.0-beta.3

* Oplossingen en verbeteringen

#### 1.4.0-beta.2

* Ondersteuning voor Multipath TCP toegevoegd **1**
* Ondersteuning voor QUIC in Go 1.18 en 1.19 beëindigd vanwege wijzigingen in het bovenliggende project
* Oplossingen en verbeteringen

*1*:

Hiervoor moet sing-box met Go 1.21 zijn gecompileerd.

#### 1.4.0-beta.1

* Ondersteuning voor TUIC toegevoegd **1**
* Terugkerende taken worden gepauzeerd als er geen netwerk is of het apparaat inactief is
* Oplossingen en verbeteringen

*1*:

Zie [TUIC-inbound](/configuration/inbound/tuic/) en [TUIC-outbound](/configuration/outbound/tuic/).

#### 1.3.6

* Oplossingen en verbeteringen

#### 1.3.5

* Oplossingen en verbeteringen
* Introductie van onze clients voor [Apple tvOS](/clients/apple/) **1**
* Proxy per app en triggers bij installatie of bijwerken van apps toegevoegd aan de Android-client
* Ondersteuning voor het delen van profielen toegevoegd aan de clients voor Android, iOS en macOS

**1**:

Omdat de app tvOS 17 vereist, kunnen we deze voorlopig niet indienen bij de App Store. Je kunt de app alleen via TestFlight downloaden.

#### 1.3.4

* Oplossingen en verbeteringen
* We zijn nu beschikbaar in de [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) en blijven altijd gratis. Vanwege de strengere en tragere beoordeling verschijnen de versies voor de App Store later.
* We hebben een zelfstandige versie van de macOS-client gemaakt, omdat de oorspronkelijke appextensie afhankelijk is van distributie via de App Store. Je kunt deze versie bij de releasebestanden downloaden als SFM-version-universal.zip.

#### 1.3.3

* Oplossingen en verbeteringen

#### 1.3.1-rc.1

* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3.1-beta.3

* Introductie van onze nieuwe clients voor [iOS](/clients/apple/) en [macOS](/clients/apple/) **1**
* Oplossingen en verbeteringen

**1**:

De oude TestFlight-link en de oude app zijn niet meer geldig.

#### 1.3.1-beta.2

* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3.1-beta.1

* Oplossingen en verbeteringen

### 1.3.0

* Fouten verholpen en afhankelijkheden bijgewerkt

Belangrijke wijzigingen sinds 1.2

* Ondersteuning voor [FakeIP](/configuration/dns/fakeip/) toegevoegd **1**
* Multiplexing verbeterd **2**
* Ondersteuning voor [omgekeerde DNS-toewijzing](/configuration/dns#reverse_mapping) toegevoegd
* DNS-regelactie `rewrite_ttl` toegevoegd
* Optie `store_fakeip` toegevoegd aan de Clash API
* Ondersteuning voor meerdere peers toegevoegd aan de [WireGuard](/configuration/outbound/wireguard#peers)-outbound
* Loopbackdetectie toegevoegd
* Clash API compatibel gemaakt met de Clash.Meta API
* Yacd-meta wordt standaard gedownload als de opgegeven map `external_ui` van Clash leeg is
* Opties voor het pad en de headers toegevoegd aan de HTTP-outbound
* URLTest wordt na netwerkwijzigingen opnieuw uitgevoerd
* TUN-stack `system` voor iOS gerepareerd
* Netwerkmonitor voor Android en iOS gerepareerd
* VLESS- en XUDP-protocol bijgewerkt
* splice werkt nu samen met systemen voor verkeersstatistieken zoals de Clash API
* Geheugengebruik van inactieve verbindingen aanzienlijk verminderd
* DNS-caching verbeterd
* [Optie](/configuration/dns#independent_cache) `independent_cache` toegevoegd aan DNS
* Shadowsocks-client opnieuw geïmplementeerd
* Ondersteuning voor multiplexing toegevoegd aan de VLESS-outbound
* Windows-firewallregels worden automatisch toegevoegd om de TUN-stack van het systeem te laten werken
* Ondersteuning voor TLS 1.2 in de ShadowTLS-client hersteld
* [Optie](/configuration/experimental/cache-file/#cache_id) `cache_id` toegevoegd aan het Clash-cachebestand
* DNS-transport `local` op Android gerepareerd

*1*:

Zie [Veelgestelde vragen](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) voor meer informatie.

*2*:

Het nieuwe multiplexprotocol `h2mux` en de multiplexoptie `padding` zijn toegevoegd. Zie [Multiplexing](/configuration/shared/multiplex/).

#### 1.3-rc2

* DNS-transport `local` op Android gerepareerd
* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3-rc1

* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3-beta14

* Oplossingen en verbeteringen

#### 1.3-beta13

* Omzetting van FakeIP-domeinnamen hersteld  **1**
* L3-routering als verouderd aangemerkt
* Fouten verholpen en afhankelijkheden bijgewerkt

**1**:

Als het bestemmingsadres van de verbinding via FakeIP is verkregen, worden DNS-regels met het servertype fakeip overgeslagen.

#### 1.3-beta12

* Windows-firewallregels worden automatisch toegevoegd om de TUN-stack van het systeem te laten werken
* Ondersteuning voor TLS 1.2 in de ShadowTLS-client hersteld
* [Optie](/configuration/experimental/cache-file/#cache_id) `cache_id` toegevoegd aan het Clash-cachebestand
* Oplossingen en verbeteringen

#### 1.3-beta11

* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3-beta10

* Rechtstreeks kopiëren verbeterd **1**
* DNS-caching verbeterd
* [Optie](/configuration/dns#independent_cache) `independent_cache` toegevoegd aan DNS
* Shadowsocks-client opnieuw geïmplementeerd **2**
* Ondersteuning voor multiplexing toegevoegd aan de VLESS-outbound
* TCP-keepalive ingesteld voor TCP-verbindingen via de gVisor-stack van WireGuard
* Oplossingen en verbeteringen

**1**:

* splice werkt nu samen met systemen voor verkeersstatistieken zoals de Clash API
* Geheugengebruik van inactieve verbindingen aanzienlijk verminderd

**2**:

Prestaties verbeterd en geheugengebruik verminderd.

#### 1.3-beta9

* Multiplexing verbeterd **1**
* Oplossingen en verbeteringen

*1*:

Het nieuwe multiplexprotocol `h2mux` en de multiplexoptie `padding` zijn toegevoegd. Zie [Multiplexing](/configuration/shared/multiplex/).

#### 1.2.6

* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3-beta8

* TUN-stack `system` voor iOS gerepareerd
* Netwerkmonitor voor Android en iOS gerepareerd
* VLESS- en XUDP-protocol bijgewerkt **1**
* Oplossingen en verbeteringen

*1*:

Als de vision-flow is ingeschakeld, is deze update voor XUDP in VLESS niet achterwaarts compatibel.

#### 1.3-beta7

* Opties `path` en `headers` toegevoegd aan de HTTP-outbound
* Ondersteuning voor meerdere gebruikers toegevoegd aan de oudere Shadowsocks AEAD-inbound
* Oplossingen en verbeteringen

#### 1.2.4

* Oplossingen en verbeteringen

#### 1.3-beta6

* Opnieuw verbinden van WireGuard hersteld
* URLTest wordt na netwerkwijzigingen opnieuw uitgevoerd
* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3-beta5

* Clash API compatibel gemaakt met de Clash.Meta API
* Yacd-meta wordt standaard gedownload als de opgegeven map `external_ui` van Clash leeg is
* Opties voor het pad en de headers toegevoegd aan de HTTP-outbound
* Oplossingen en verbeteringen

#### 1.3-beta4

* Fouten verholpen

#### 1.3-beta2

* clash-dashboard wordt gedownload als de opgegeven map `external_ui` van Clash leeg is
* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.3-beta1

* Ondersteuning voor [omgekeerde DNS-toewijzing](/configuration/dns#reverse_mapping) toegevoegd
* Ondersteuning voor [L3-routering](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) toegevoegd **1**
* DNS-regelactie `rewrite_ttl` toegevoegd
* Ondersteuning voor [FakeIP](/configuration/dns/fakeip/) toegevoegd **2**
* Optie `store_fakeip` toegevoegd aan de Clash API
* Ondersteuning voor meerdere peers toegevoegd aan de [WireGuard](/configuration/outbound/wireguard#peers)-outbound
* Loopbackdetectie toegevoegd

*1*:

Je kunt hiermee momenteel [verbindingen rechtstreeks naar WireGuard routeren](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) of verbindingen op IP-niveau blokkeren.

*2*:

Zie [Veelgestelde vragen](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) voor meer informatie.

#### 1.2.3

* Introductie van onze [nieuwe Android-client](/clients/android/)
* Bestemmings-NAT voor UDP-verkeer naar domeinnamen verbeterd
* Reality-protocol bijgewerkt
* TTL-berekening voor DNS-antwoorden gecorrigeerd
* Compatibiliteit van het HTTP-transport van V2Ray hersteld
* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.2.2

* Outbound `any` nu toegestaan in DNS-regels **1**
* Fouten verholpen en afhankelijkheden bijgewerkt

*1*:

Je kunt nu de outboundregel `any` gebruiken om query’s voor serveradressen te herkennen. Je hoeft daardoor niet meer alle serverdomeinen in de regel `domain` op te geven.

#### 1.2.1

* Ontbrekende standaardhost in verzoeken van het HTTP-transport van V2Ray hersteld
* DNS-cache op macOS wordt gewist bij het starten en afsluiten van TUN
* Compatibiliteit met systemd-resolved hersteld bij het onderscheppen van DNS-verkeer door TUN

### 1.2.0

* Fouten verholpen en afhankelijkheden bijgewerkt

Belangrijke wijzigingen sinds 1.1

* Introductie van onze [nieuwe iOS-client](/clients/apple/)
* Introductie van [versie 2 van het UDP-over-TCP-protocol](/configuration/shared/udp-over-tcp/)
* [Platformopties](/configuration/inbound/tun#platform) toegevoegd aan de TUN-inbound
* [ShadowTLS-protocol v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) toegevoegd
* Ondersteuning voor de [VLESS-server](/configuration/inbound/vless/) en [vision](/configuration/outbound/vless#flow) toegevoegd
* Ondersteuning voor [Reality TLS](/configuration/shared/tls/) toegevoegd
* [NTP-service](/configuration/ntp/) toegevoegd
* Ondersteuning voor de [DHCP-DNS-server](/configuration/dns/server/) toegevoegd
* Ondersteuning voor [controle van de hostsleutel](/configuration/outbound/ssh/) toegevoegd aan SSH
* DNS-regelitem [query_type](/configuration/dns/rule/) toegevoegd
* Ondersteuning voor terugval toegevoegd aan V2Ray-transport
* Ondersteuning voor aangepaste TLS-servers toegevoegd aan V2Ray-transporten op basis van HTTP
* Ondersteuning voor statuscontroles toegevoegd aan V2Ray-transporten op basis van HTTP
* Ondersteuning voor meerdere configuraties toegevoegd

#### 1.2-rc1

* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.2-beta10

* Ondersteuning voor meerdere configuraties toegevoegd **1**
* Fouten verholpen en afhankelijkheden bijgewerkt

*1*:

Je kunt de parameter `--config` of `-c` nu meerdere keren opgeven. Met de nieuwe parameter `--config-directory` of `-C` laad je alle configuratiebestanden uit een map.

De geladen configuratiebestanden worden op naam gesorteerd. Wil je zelf bepalen in welke volgorde ze worden samengevoegd, zet dan een getal voor de bestandsnaam.

#### 1.1.7

* Stabiliteit van de VMess-server verbeterd
* Probleem opgelost waardoor `auto_detect_interface` op Windows de standaardinterface verkeerd herkende
* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.2-beta9

* Introductie van [versie 2 van het UDP-over-TCP-protocol](/configuration/shared/udp-over-tcp/)
* Ondersteuning voor statuscontroles toegevoegd aan V2Ray-transporten op basis van HTTP
* Lengtebeperking voor short_id in de Reality TLS-configuratie verwijderd
* Fouten verholpen en afhankelijkheden bijgewerkt

#### 1.2-beta8

* Bibliotheken voor Reality en uTLS bijgewerkt
* Probleem opgelost waardoor `auto_detect_interface` op Windows de standaardinterface verkeerd herkende

#### 1.2-beta7

* Compatibiliteitsprobleem tussen het vision-subprotocol van VLESS en de Xray-core-client verholpen
* Stabiliteit van de VMess-server verbeterd

#### 1.2-beta6

* Introductie van onze [nieuwe iOS-client](/clients/apple/)
* [Platformopties](/configuration/inbound/tun#platform) toegevoegd aan de TUN-inbound
* Ondersteuning voor aangepaste TLS-servers toegevoegd aan V2Ray-transporten op basis van HTTP
* Opdrachten voor het genereren van gegevens toegevoegd
* XUDP standaard ingeschakeld in VLESS
* Reality-server bijgewerkt
* Vision-protocol bijgewerkt
* [Gebruikersflow in de VLESS-server](/configuration/inbound/vless#usersflow) hersteld
* Fouten verholpen
* Afhankelijkheden bijgewerkt

#### 1.2-beta5

* Ondersteuning voor de [VLESS-server](/configuration/inbound/vless/) en [vision](/configuration/outbound/vless#flow) toegevoegd
* Ondersteuning voor [Reality TLS](/configuration/shared/tls/) toegevoegd
* Herkenning van privéadressen hersteld

#### 1.1.6

* VMess-verzoeken verbeterd
* IPv6-omleiding op Linux hersteld
* Herkenning van privéadressen in GeoIP hersteld
* Verwerking van UDP-berichten van Hysteria gecorrigeerd
* Antwoord op het SOCKS-verzoek CONNECT gecorrigeerd
* Bescherming van VMess-headers uitgeschakeld bij gebruik van een transport
* Versienummer en initiële salt van QUIC v2 bijgewerkt

#### 1.2-beta4

* [NTP-service](/configuration/ntp/) toegevoegd
* Ondersteuning voor meerdere servernamen en gebruikers toegevoegd aan ShadowTLS
* Ondersteuning voor de strikte modus toegevoegd aan ShadowTLS v3
* Ondersteuning voor uTLS toegevoegd aan ShadowTLS v3

#### 1.2-beta3

* Versienummer en initiële salt van QUIC v2 bijgewerkt
* Implementatie van ShadowTLS v3 gecorrigeerd

#### 1.2-beta2

* [ShadowTLS-protocol v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) toegevoegd
* Ondersteuning voor terugval toegevoegd aan V2Ray-transport
* Verwerking van UDP-berichten van Hysteria gecorrigeerd
* Antwoord op het SOCKS-verzoek CONNECT gecorrigeerd
* Bescherming van VMess-headers uitgeschakeld bij gebruik van een transport

#### 1.2-beta1

* Ondersteuning voor de [DHCP-DNS-server](/configuration/dns/server/) toegevoegd
* Ondersteuning voor [controle van de hostsleutel](/configuration/outbound/ssh/) toegevoegd aan SSH
* DNS-regelitem [query_type](/configuration/dns/rule/) toegevoegd
* V2Ray-API voor [gebruikersstatistieken](/configuration/experimental/v2ray-api/#statsusers) toegevoegd
* Nieuwe Clash-API voor DNS-query’s toegevoegd
* VMess-verzoeken verbeterd
* IPv6-omleiding op Linux hersteld
* Herkenning van privéadressen in GeoIP hersteld

#### 1.1.5

* Ondersteuning voor Go 1.20 toegevoegd
* Standaardwaarde van DF voor inbounds gecorrigeerd
* Routering op basis van auth_user voor de Naive-inbound hersteld
* Header van gRPC Lite gecorrigeerd
* Hoofdletters en kleine letters in domeinnamen worden bij routeregels gelijk behandeld

#### 1.1.4

* DNS-logboek gecorrigeerd
* Probleem opgelost waarbij na het sluiten van een HTTP/2-verbinding nog werd geschreven
* Aanmaken van UDP-DNS-transport met een los IPv6-adres hersteld

#### 1.1.2

* Authenticatie voor HTTP-proxy’s hersteld
* Bepaling van de gebruiker bij een pakketverbinding over een stream gecorrigeerd
* TTL van DNS-antwoorden gecorrigeerd
* Overschrijven van pakketverbindingen hersteld
* Uitzonderingenlijst van de systeemproxy wordt niet meer overschreven
* DNS-logboek verbeterd

#### 1.1.1

* ACME-configuratie gecorrigeerd
* VMess-pakketverbinding gerepareerd
* Foutmelding bij het instellen van DF door quic-go onderdrukt

#### 1.1

* Afsluiten van de Clash-cache hersteld

Belangrijke wijzigingen sinds 1.0

* Ondersteuning voor gebruik met VpnService van Android toegevoegd
* Ondersteuning voor TUN toegevoegd aan de WireGuard-outbound
* TUN-stack van het systeem toegevoegd
* Filter voor opmerkingen in de configuratie toegevoegd
* Optie toegevoegd om de PROXY-protocolheader optioneel te maken
* Ondersteuning voor de Clash-modus en het bewaren van instellingen toegevoegd
* Ondersteuning voor TLS ECH en uTLS toegevoegd aan de TLS-opties voor outbounds
* Ingebouwde ondersteuning voor simple-obfs en v2ray-plugin toegevoegd
* ShadowsocksR-outbound toegevoegd
* VLESS-outbound en XUDP toegevoegd
* Hysteria wacht niet meer op het antwoord op de TCP-handshake
* Ondersteuning voor V2Ray Mux toegevoegd aan alle inbounds
* Ondersteuning voor XUDP toegevoegd aan VMess
* Schrijven naar WebSocket-verbindingen verbeterd
* Terugschrijven via TProxy verbeterd
* DNS-lek verholpen dat ontstond door de standaardwerking van DNS-omzetting op Windows met meerdere netwerkinterfaces
* Luisteroptie sniff_timeout toegevoegd
* Ondersteuning voor aangepaste routes toegevoegd aan TUN
* Optie toegevoegd om de gereserveerde bytes van WireGuard aan te passen
* bind_address opgesplitst voor IPv4 en IPv6
* Ondersteuning voor ShadowTLS v1 en v2 toegevoegd

#### 1.1-rc1

* TLS-configuratie voor de HTTP/2-server gecorrigeerd
* Crash verholpen bij het invoeren van een ongeldige methode voor een Shadowsocks-inbound met meerdere gebruikers
* Luisteren op UDP hersteld
* Controle op ongeldige pakketten op macOS gecorrigeerd

#### 1.1-beta18

* Bescherming van de ShadowTLS-server tegen actieve detectie verbeterd **1**

**1**:

De optie `fallback_after` is verwijderd.

#### 1.1-beta17

* ShadowTLS-server gerepareerd **1**

*1*:

De optie [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) is toegevoegd.

#### 1.0.7

* Ondersteuning voor de nieuwe deadline van x/h2 toegevoegd
* Kopiëren via een pipe hersteld
* Ontsleuteling van XPlus-pakketten hersteld
* Herkenning van procesnamen op macOS Ventura hersteld
* Keepalive van smux gerepareerd
* Verzoekbuffer van VMess gecorrigeerd
* h2c-transport gerepareerd
* GeoIP voor Tor gerepareerd
* UDP-verbindingsopbouw voor de mux-client hersteld
* Standaardstrategie voor DNS-transport gecorrigeerd

#### 1.1-beta16

* ShadowTLS-server verbeterd
* Standaardstrategie voor DNS-transport gecorrigeerd
* uTLS bijgewerkt naar v1.2.0

#### 1.1-beta15

* Ondersteuning voor de nieuwe deadline van x/h2 toegevoegd
* UDP-verbindingsopbouw voor de mux-client hersteld
* DNS-buffer gecorrigeerd
* Opnieuw proberen van DNS-query’s via QUIC hersteld
* Aanmaken van de TLS-configuratie hersteld
* ALPN voor WebSocket gecorrigeerd
* GeoIP voor Tor gerepareerd

#### 1.1-beta14

* Ondersteuning voor meerdere gebruikers toegevoegd aan de Hysteria-inbound **1**
* Ondersteuning voor een aangepaste TLS-client toegevoegd aan de standaardimplementatie van gRPC
* Keepalive van smux gerepareerd
* Verzoekbuffer van VMess gecorrigeerd
* Standaardgedrag van de lokale DNS-server gecorrigeerd
* h2c-transport gerepareerd

*1*:

De velden `auth` en `auth_str` zijn vervangen door het veld `users`.

#### 1.1-beta13

* Optie toegevoegd om het aantal workers voor de WireGuard-outbound in te stellen
* bind_address opgesplitst voor IPv4 en IPv6
* WFP-aanpassingen verplaatst naar de modus voor strikte routering
* Panic bij het sluiten van de WireGuard-outbound verholpen
* Herkenning van procesnamen op macOS Ventura hersteld
* Migratie van QUIC-verbindingen hersteld door @HyNetwork
* Verwerking van de SNI van QUIC-clients gecorrigeerd door @HyNetwork

#### 1.1-beta12

* uTLS-configuratie gecorrigeerd
* quic-go bijgewerkt naar v0.30.0
* cloudflare-tls bijgewerkt naar go1.18.7

#### 1.1-beta11

* Optie toegevoegd om de gereserveerde bytes van WireGuard aan te passen
* ShadowTLS v2 gerepareerd
* DNS-transport via HTTP/3 gerepareerd
* Kopiëren via een pipe hersteld
* Ontsleuteling van XPlus-pakketten hersteld
* V2Ray-API gerepareerd
* Foutmelding bij het ontbreken van een netwerk onderdrukt
* Lokaal DNS-transport verbeterd

#### 1.1-beta10

* Luisteroptie [sniff_timeout](/configuration/shared/listen#sniff_timeout) toegevoegd
* Ondersteuning voor [aangepaste routes](/configuration/inbound/tun#inet4_route_address) toegevoegd aan TUN **1**
* Interfacemonitor gerepareerd
* Gereserveerde bufferruimte voor WebSocket-headers gecorrigeerd
* uTLS-handshake hersteld
* SSH-outbound gerepareerd
* Herkenning van gefragmenteerde QUIC ClientHello-berichten hersteld
* DF voor Hysteria gecorrigeerd
* Overloop in Naive verholpen
* Bestemming wordt gecontroleerd vóór het opzetten van een UDP-verbinding
* uTLS bijgewerkt naar v1.1.5
* tfo-go bijgewerkt naar v2.0.2
* fsnotify bijgewerkt naar v1.6.0
* grpc bijgewerkt naar v1.50.1

*1*:

`strict_route` is op Windows verwijderd.

#### 1.0.6

* SSH-outbound gerepareerd
* Herkenning van gefragmenteerde QUIC ClientHello-berichten hersteld
* Overloop in Naive verholpen
* Bestemming wordt gecontroleerd vóór het opzetten van een UDP-verbinding

#### 1.1-beta9

* Routering op Windows hersteld **1**
* [Statistieken-API van V2Ray](/configuration/experimental/v2ray-api/) toegevoegd
* Ondersteuning voor ShadowTLS v2 toegevoegd **2**
* Oplossingen en verbeteringen

**1**:

* DNS-lek verholpen dat ontstond door [de standaardwerking van DNS-omzetting met meerdere netwerkinterfaces](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) op Windows
* DNS-cache van Windows wordt bij het starten en afsluiten gewist

**2**:

Zie [ShadowTLS-inbound](/configuration/inbound/shadowtls#version) en [ShadowTLS-outbound](/configuration/outbound/shadowtls#version).

#### 1.1-beta8

* Lekken bij het afsluiten verholpen
* Schrijven naar WebSocket-verbindingen verbeterd
* Terugschrijven via TProxy verbeterd
* Verwerking van 4in6 verbeterd
* Shadowsocks-plug-ins gerepareerd
* Ontbrekend bronadres bij transportverbindingen hersteld
* Uitgaande SOCKS5-verbindingen met een volledig gekwalificeerde domeinnaam hersteld
* Uitlezen van het bronadres uit grpc-go hersteld

#### 1.0.5

* Ontbrekend bronadres bij transportverbindingen hersteld
* Uitgaande SOCKS5-verbindingen met een volledig gekwalificeerde domeinnaam hersteld
* Uitlezen van het bronadres uit grpc-go hersteld

#### 1.1-beta7

* Ondersteuning voor V2Ray Mux en XUDP toegevoegd aan de VMess-inbound
* Ondersteuning voor XUDP toegevoegd aan de VMess-outbound
* DF standaard uitgeschakeld voor de directe outbound
* Fouten in 1.1-beta6 verholpen

#### 1.1-beta6

* [URLTest-outbound](/configuration/outbound/urltest/) toegevoegd
* Fouten in 1.1-beta5 verholpen

#### 1.1-beta5

* De versieopdracht toont nu de tags
* Het welkomstbericht van Clash leidt nu door naar de externe gebruikersinterface
* ShadowsocksR-implementatie verplaatst naar Clash
* gVisor optioneel gemaakt **1**
* DNS-code herzien voor gebruik van miekg/dns
* Beheer van socketbindingen herzien
* Build met go1.18 gerepareerd
* store-selected van Clash gerepareerd
* Sluiten van gRPC-verbindingen hersteld
* Logica voor het toetsen van poortregels gecorrigeerd
* Proxytype in de Clash API gecorrigeerd

*1*:

De buildtag `no_gvisor` is vervangen door `with_gvisor`.

De standaard TUN-stack is nu system.

#### 1.0.4

* Sluiten van gRPC-verbindingen hersteld
* Logica voor het toetsen van poortregels gecorrigeerd
* Proxytype in de Clash API gecorrigeerd

#### 1.1-beta4

* Ingebouwde [Shadowsocks-plug-ins](/configuration/outbound/shadowsocks#plugin) simple-obfs en v2ray-plugin toegevoegd
* [ShadowsocksR-outbound](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) toegevoegd
* [VLESS-outbound en XUDP](/configuration/outbound/vless/) toegevoegd
* Hysteria wacht niet meer op het antwoord op de TCP-handshake
* SOCKS4-client gerepareerd
* Hysteria-inbound gerepareerd
* Probleem bij gelijktijdig schrijven opgelost

#### 1.0.3

* SOCKS4-client gerepareerd
* Hysteria-inbound gerepareerd
* Probleem bij gelijktijdig schrijven opgelost

#### 1.1-beta3

* Gebruik van een aangepaste TLS-client in de HTTP/2-client hersteld
* Fouten in 1.1-beta2 verholpen

#### 1.1-beta2

* Ondersteuning voor de Clash-modus en het bewaren van instellingen toegevoegd **1**
* Ondersteuning voor TLS ECH en uTLS toegevoegd aan de TLS-opties voor outbounds **2**
* SOCKS4-verzoek gecorrigeerd
* Verwerking van lege DNS-resultaten gecorrigeerd

*1*:

Je kunt nu via de Clash API van modus wisselen. Ook `store-selected` wordt nu ondersteund. Zie [Experimenteel](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) is een TLS-extensie waarmee een client het eerste gedeelte van het ClientHello-bericht kan versleutelen. Zie [TLS#ECH](/configuration/shared/tls/#ech-velden-ech-fields).

uTLS is een afsplitsing van 'crypto/tls' die herkenning via de vingerafdruk van ClientHello tegengaat. Zie [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* SOCKS4-verzoek gecorrigeerd
* Verwerking van lege DNS-resultaten gecorrigeerd

#### 1.1-beta1

* Ondersteuning voor gebruik met VpnService van Android toegevoegd **1**
* Ondersteuning voor TUN toegevoegd aan de WireGuard-outbound **2**
* TUN-stack van het systeem toegevoegd **3**
* Filter voor opmerkingen in de configuratie toegevoegd **4**
* Optie toegevoegd om de PROXY-protocolheader optioneel te maken
* Ondersteuning voor het half sluiten van verbindingen toegevoegd aan smux
* DF standaard ingeschakeld voor UDP **5**
* Standaard-MTU voor TUN ingesteld op 9000
* gVisor bijgewerkt naar 20220905.0

*1*:

In eerdere versies werkte de VPN van Android niet als TUN was ingeschakeld.

Je kunt nu zowel TUN via VPN als VPN via TUN gebruiken. Zie [TUN-inbound](/configuration/inbound/tun#auto_route).

*2*:

In eerdere versies gebruikte de WireGuard-outbound de tragere virtuele interface van gVisor.

Dankzij automatische ondersteuning voor de systeeminterface zijn de prestaties nu gelijk aan die van wireguard-go.

*3*:

Deze stack is onafhankelijk van gVisor en presteert in sommige gevallen beter.

De compatibiliteit is beperkter en de stack is mogelijk niet in alle omgevingen beschikbaar.

*4*:

JSON-configuratiebestanden met opmerkingen worden nu ondersteund.

*5*:

UDP-fragmentatie wordt nu standaard geblokkeerd.

Ook shadowsocks-libev, shadowsocks-rust en quic-go schakelen segmentatie standaard uit.

Zie [Verbindingsvelden](/configuration/shared/dial#udp_fragment) en [Luistervelden](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Herkenning van 4in6-adressen in ip_cidr hersteld
* Onjuiste indeling van het logniveau in de Clash API verholpen
* Probleem met onbekend proxytype in de Clash API opgelost

#### 1.0

* Opnieuw verbinden van WireGuard hersteld
* Naive-inbound gerepareerd
* Foutmelding over de JSON-indeling gecorrigeerd
* Verwerking van het beëindigingssignaal van VMess hersteld
* Streamfout in Hysteria verholpen
* Probleem met het sluiten van de listener bij een fout in proxyproto opgelost

#### 1.0-rc1

* Schrijven van tijdstempels in het logboek gecorrigeerd
* Probleem bij het schrijven van nul verholpen
* Parallelle verbindingsopbouw in de directe outbound hersteld
* Schrijven van UDP-pakketten in Trojan hersteld
* DNS-routering hersteld
* Ondersteuning voor attributen toegevoegd aan Geosite
* Documentatie van [verbindingsvelden](/configuration/shared/dial/) bijgewerkt

#### 1.0-beta3

* Ondersteuning voor [doorgeschakelde inbounds](/configuration/shared/listen#detour) toegevoegd
* Regelitem process_path toegevoegd
* Ondersteuning voor omleiding op macOS toegevoegd
* [Inbound](/configuration/inbound/shadowtls/), [outbound](/configuration/outbound/shadowtls/) en [voorbeelden](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) voor ShadowTLS toegevoegd
* Opzoeken van Android-pakketten voor andere gebruikers dan de eigenaar hersteld
* Voorwaarde voor het type van socksaddr gecorrigeerd
* Sessiestatus van smux gecorrigeerd
* Documentatie voor inbounds en outbounds herzien
* Kleine fouten verholpen

#### 1.0-beta2

* Optie strict_route toegevoegd aan de [TUN-inbound](/configuration/inbound/tun#strict_route)
* Ondersteuning voor packetaddr toegevoegd aan de [VMess-outbound](/configuration/outbound/vmess/#packet_encoding)
* Snellere alternatieve gRPC-implementatie toegevoegd
* [Docker-image](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) toegevoegd
* Overschrijven van de bestemming bij protocolherkenning hersteld

#### 1.0-beta1

* Eerste release

##### 2022/08/26

* IPv6-routering op Linux hersteld
* Lezen van DNS-berichten hersteld

##### 2022/08/25

* VMess gebruikt nu zero in plaats van auto als TLS is ingeschakeld
* Terugval op basis van ALPN toegevoegd aan Trojan
* Regel ip_cidr verbeterd
* Indeling van bind_address gecorrigeerd
* Probleem met gecomprimeerde antwoorden bij de HTTP-proxy opgelost
* Routering van verbindingen hersteld

##### 2022/08/24

* Padding van Naive gecorrigeerd
* Zoekpad op Unix gecorrigeerd
* Sluiten van niet-duplexverbindingen hersteld
* Ondersteuning voor ACME EAB toegevoegd
* Voortijdig sluiten op Windows verholpen en algemene foutafhandeling toegevoegd
* Eerste vertaling van de documentatie in vereenvoudigd Chinees (zh-CN)

##### 2022/08/23

* Ondersteuning voor [V2Ray-transport](/configuration/shared/v2ray-transport/) toegevoegd aan VMess en Trojan
* Onversleutelde HTTP-verzoeken toegestaan in de Naive-inbound (nu ook te gebruiken met nginx)
* Ondersteuning voor het PROXY-protocol toegevoegd
* Geheugen wordt na het opstarten vrijgegeven
* X-Forward-For wordt verwerkt in HTTP-verzoeken
* Het SIGHUP-signaal wordt afgehandeld

##### 2022/08/22

* Strategie per [DNS-server](/configuration/dns/server/) instelbaar gemaakt
* Bindadres toegevoegd aan de outboundopties

##### 2022/08/21

* [Tor-outbound](/configuration/outbound/tor/) toegevoegd
* [SSH-outbound](/configuration/outbound/ssh/) toegevoegd

##### 2022/08/20

* Er wordt geprobeerd het IP-adres uit het FQDN-veld van socksaddr te halen
* Lezen van pakketten op Android 12 hersteld
* Routering op sommige Android-apparaten hersteld
* Opzoeken van processen op Linux verbeterd
* Schrijven van SOCKS5-authenticatieverzoeken met gebruikersnaam en wachtwoord hersteld
* Verbindingen met een privébestemming worden niet aan een interface gebonden
* [Terugval voor Trojan-verbindingen](/configuration/inbound/trojan#fallback) toegevoegd

##### 2022/08/19

* [Inbound](/configuration/inbound/hysteria/) en [outbound](/configuration/outbound/hysteria/) voor Hysteria toegevoegd
* [ACME-uitgever van TLS-certificaten](/configuration/shared/tls/) toegevoegd
* Configuratie kan nu uit stdin worden gelezen (-c stdin)
* gVisor bijgewerkt naar 20220815.0

##### 2022/08/18

* Opzoeken van processen met de lwIP-stack hersteld
* Crash van de Shadowsocks-server verholpen
* Crash van TUN op Darwin verholpen
* Schrijven van logboekgegevens naar een bestand hersteld

##### 2022/08/17

* Asynchrone DNS-transporten verbeterd

##### 2022/08/16

* Regelitem ip_version toegevoegd aan routeregels en DNS-regels
* [WireGuard](/configuration/outbound/wireguard/)-outbound toegevoegd

##### 2022/08/15

* Ondersteuning voor regels op basis van UID, Android-gebruiker en pakket toegevoegd aan [TUN](/configuration/inbound/tun/)-routering.

##### 2022/08/13

* Probleem met gelijktijdig schrijven in DNS opgelost

##### 2022/08/12

* Prestaties verbeterd
* UoT-optie toegevoegd aan de [SOCKS](/configuration/outbound/socks/)-outbound

##### 2022/08/11

* UoT-optie toegevoegd aan de [Shadowsocks](/configuration/outbound/shadowsocks/)-outbound en UoT-ondersteuning toegevoegd aan alle inbounds

##### 2022/08/10

* Volledig functionele [Naive](/configuration/inbound/naive/)-inbound toegevoegd
* Optie voor de standaard-DNS-server gecorrigeerd door iKirby [#9]

##### 2022/08/09

Er zijn geen eerdere wijzigingen vastgelegd.

[#9]: https://github.com/SagerNet/sing-box/pull/9
