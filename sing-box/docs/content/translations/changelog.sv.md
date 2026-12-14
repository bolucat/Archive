---
title: Ändringslogg
---

#### 1.15.0-beta.1

* Lägg till stöd för IKEv2-klient och -server **1**
* Förbättra MASQUE-klientens kompatibilitet med andra implementationer **2**
* Buggfixar och förbättringar

**1**:

De nya slutpunkterna [IKEv2-klient](/configuration/endpoint/ikev2-client/) och [IKEv2-server](/configuration/endpoint/ikev2-server/) ger stöd för VPN via IKEv2/IPsec. Den nya [DNS-servern för IKEv2](/configuration/dns/server/ikev2/) använder DNS-inställningarna från VPN-servern.

**2**:

[MASQUE-klienten](/configuration/endpoint/masque-client/) har nu stöd för statiska tunneladresser och nya protokollalternativ som gör den kompatibel med fler servrar.

#### 1.15.0-alpha.18

* Lägg till stöd för förnyad autentisering av Tailscale-slutpunkten **1**
* Buggfixar och förbättringar

**1**:

Via de grafiska klienterna, Dashboard eller `sing-box api tailscale reauthenticate` kan du nu autentisera en [Tailscale](/configuration/endpoint/tailscale/)-slutpunkt på nytt utan att först logga ut.

#### 1.14.9

* Avvisa `tun.loopback_address` i App Store-versionerna för iOS och tvOS
* Buggfixar och förbättringar

#### 1.15.0-alpha.17

* Uppdatera tailscale till v1.106.3
* Buggfixar och förbättringar

#### 1.14.8

* Buggfixar och förbättringar

#### 1.15.0-alpha.16

* Buggfixar och förbättringar

#### 1.14.7

* Buggfixar och förbättringar

#### 1.15.0-alpha.15

* Buggfixar och förbättringar

#### 1.14.6

* Buggfixar och förbättringar

#### 1.15.0-alpha.14

* Ta bort stödet för go1.25 **1**
* Åtgärda en konflikt mellan paketen för skrivbordsklienten och kommandoradsverktyget i Linux **2**
* Uppdatera quic-go till v0.66.0
* Uppdatera tailscale till v1.106.1
* Buggfixar och förbättringar

**1**:

På grund av svårigheter med underhållet krävs minst Go 1.26.11 för att kompilera sing-box 1.15.0.

**2**:

Linux-paketet för [skrivbordsklienten](/clients/desktop/) (`SFL`) har bytt namn från `sing-box` till `sfl` och installerar inte längre `/usr/bin/sing-box`. Om du redan använder SFL måste du ta bort det gamla paketet `sing-box` en gång innan du installerar det nya. Bakgrundstjänstens data i `/var/lib/sing-box-daemon` bevaras.

#### 1.14.5

* Uppdatera NaiveProxy till 154.0.8037.49-2
* Åtgärda en konflikt mellan paketen för skrivbordsklienten och kommandoradsverktyget i Linux **1**
* Buggfixar och förbättringar

**1**:

Linux-paketet för [skrivbordsklienten](/clients/desktop/) (`SFL`) har bytt namn från `sing-box` till `sfl` och installerar inte längre `/usr/bin/sing-box`. Om du redan använder SFL måste du ta bort det gamla paketet `sing-box` en gång innan du installerar det nya. Bakgrundstjänstens data i `/var/lib/sing-box-daemon` bevaras.

#### 1.15.0-alpha.13

* Buggfixar och förbättringar

#### 1.14.4

* Buggfixar och förbättringar

#### 1.15.0-alpha.12

* Buggfixar och förbättringar

#### 1.15.0-alpha.11

* Buggfixar och förbättringar

#### 1.14.3

* Buggfixar och förbättringar

#### 1.15.0-alpha.10

* Buggfixar och förbättringar

#### 1.15.0-alpha.9

* Uppdatera NaiveProxy till 154.0.8037.49-2
* Buggfixar och förbättringar

#### 1.15.0-alpha.8

* Lägg till regelvillkoren `dns_server_address` och `dns_search_domain` **1**
* Buggfixar och förbättringar

**1**:

Matcha de serveradresser och sökdomäner som DNS-servrar hämtar från systemet, DHCP eller VPN.

Se [Routningsregel](/configuration/route/rule/#dns_server_address) och [DNS-regel](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Buggfixar och förbättringar

#### 1.15.0-alpha.7

* Lägg till stöd för MASQUE-klient och -server **1**
* Lägg till stöd för HTTP/2, HTTP/3 och UDP i HTTP-proxyn **2**
* Lägg till stöd för låsning till hela certifikatet i TLS **3**
* Buggfixar och förbättringar

**1**:

De nya slutpunkterna [MASQUE-klient](/configuration/endpoint/masque-client/) och [MASQUE-server](/configuration/endpoint/masque-server/) förmedlar IP-trafik över HTTP (CONNECT-IP) med stöd för HTTP/1.1, HTTP/2, HTTP/3, adresstilldelning och annonsering av rutter. De kan använda den interna nätverksstacken eller ett TUN-gränssnitt i systemet.

**2**:

HTTP-proxyn har skrivits om. Inkommande och utgående HTTP-anslutningar har nu stöd för HTTP/2, HTTP/3 och förmedling av UDP-trafik via CONNECT-UDP.

Utgående HTTP-anslutningar använder nu HTTP/2 som standard och växlar automatiskt till HTTP/1.1 vid behov. Konfigurationer som använder `path` eller rubrikfältet `Host` fortsätter att använda HTTP/1.1. Du kan aktivera HTTP/3 med alternativet `version`.

Termen ”MASQUE VPN” syftar vanligtvis på CONNECT-IP. Kombinationen av CONNECT och CONNECT-UDP är en utökning av HTTP-proxyn. Inom IETF går CONNECT-UDP och CONNECT-IP under samlingsnamnet [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Den traditionella CONNECT-metoden för förmedling av TCP-trafik är i sig inget MASQUE-protokoll.

Se [HTTP-inkommande](/configuration/inbound/http/) och [HTTP-utgående](/configuration/outbound/http/).

**3**:

De nya TLS-alternativen `certificate_sha256` och `client_certificate_sha256` låser anslutningen till hela certifikatets SHA-256-hash och kompletterar de befintliga alternativen för låsning till en publik nyckel.

Se [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Buggfixar och förbättringar

#### 1.15.0-alpha.5

* Lägg till stöd för Tailcat **1**
* Buggfixar och förbättringar

**1**:

[Tailcat](https://github.com/tailscale/tailcat) är Tailscales dataplan utan dess kontrollplan. Det består av punkt-till-punkt-tunnlar med WireGuard som upprättas via DERP och stöder NAT-genomgång.

Se [Tailcat-inkommande](/configuration/inbound/tailcat/) och [Tailcat-utgående](/configuration/outbound/tailcat/).

DERP-tjänsten kan verifiera Tailcat-klienter med de nya alternativen `verify_client_inbound` och `verify_client_key`. Se [DERP-tjänst](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Buggfixar och förbättringar

#### 1.14.1

* Buggfixar och förbättringar

#### 1.15.0-alpha.3

* Förbättra TUN-prestandan avsevärt med en ny TCP/IP-stack **1**
* Buggfixar och förbättringar

**1**:

Sedan 1.15.0 använder sing-tun sin egen TCP/IP-stack. Den ger betydligt bättre topprestanda, högre energieffektivitet och lägre minnesanvändning än alla tidigare implementationer. Ta bort alternativet `stack` för att använda den.

Alternativet `stack` är föråldrat och tas bort i sing-box 1.17.0. Se [Migrering](/migration/#migrera-tun-stack-migrate-tun-stack).

#### 1.15.0-alpha.1

* Inför fullständigt stöd för `auto_redirect` på Android **1**
* Lägg till alternativet `on_demand` för slutpunkter **2**
* Buffra skrivningar till cachefilen **3**
* Buggfixar och förbättringar

**1**:

Android har nu fullständigt stöd för `auto_redirect` via den grafiska klientens root-tjänst eller ett kommandoskal med root-behörighet.

Se [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Tillåt att slutpunkten kopplas från vid behov.

Se [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN-klient](/configuration/endpoint/openvpn-client/#on_demand) och [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Se [Cachefil](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Viktiga ändringar sedan 1.13

* Klienterna för iOS och tvOS finns åter på [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Lägg till stöd för OpenVPN-klient och -server **2**
* Lägg till stöd för OpenConnect-klient **3**
* Lägg till stöd för Snell-protokollet **4**
* Lägg till stöd för vidarebefordran på L3 och utgående anslutningar av typen bridge **5**
* Lägg till stöd för nätverksnamnrymder **6**
* Introduktion av API-tjänsten för sing-box, Dashboard och fjärrstyrning **7**
* Lägg till kommandot `api` **8**
* Lägg till USB/IP-tjänster **9**
* Lägg till tjänsten Hysteria Realm och stöd för NAT-genomgång i Hysteria2 **10**
* Lägg till efterlikning av Chromes QUIC-fingeravtryck, BBR-profil, slumpmässiga intervall för portbyten och gecko-obfuskering för Hysteria2 **11**
* Lägg till DNS-regelåtgärden `evaluate`, fält för svarsmatchning och parallell utvärdering av DNS-svar **12**
* `ip_version` och `query_type` gäller nu även vid interna DNS-uppslag **13**
* Korrigera odefinierad matchningssemantik för regeluppsättningar **14**
* Lägg till optimistisk DNS-cache **15**
* Lägg till tidsgränsalternativ för DNS-förfrågningar **16**
* Lägg till en DNS-server för mDNS och DNS-regelvillkoret `preferred_by` **17**
* Lägg till regelvillkoren `source_mac_address` och `source_hostname` **18**
* Gör DNS-läget för TUN konfigurerbart och aktivera DNS-kapning för gränssnittet som standard **19**
* Lägg till nya UDP NAT-alternativ **20**
* Lägg till stöd för `sniff` vid förmatchning **21**
* Inför en gemensam HTTP-klient **22**
* Samordna parametrarna för HTTP/2 och QUIC **23**
* Flytta ACME-stödet till ett system med certifikatleverantörer **24**
* Lägg till certifikatleverantörer för Cloudflare Origin CA och Tailscale **25**
* Lägg till stöd för TLS-spoofing **26**
* Lägg till TLS-motorer för Windows och Apple samt en HTTP-motor för Apple **27**
* Lägg till stöd för Tailscales SSH-server och Taildrop **28**
* Lägg till stöd för JSON Schema **29**
* Lägg till stöd för flera taggar och `initial_path` i regeluppsättningar **30**
* Lägg till villkoret `package_name_regex` i routningsregler, DNS-regler och fristående regler
* Lägg till DNS-regelvillkoren `query_client_subnet` och `query_dnssec` samt alternativet `remove_client_subnet` för DNS-regelåtgärder
* Lägg till alternativ för chiffer, MAC och nyckelutbytesalgoritmer för utgående SSH-anslutningar
* Lägg till inkommande anslutningar via cloudflared
* Lägg till TUN-alternativen `include_mac_address` och `exclude_mac_address`
* Lägg till TLS-alternativet `handshake_timeout`
* Lägg till alternativen `listen_port` och `accept_search_domain` för Tailscale
* Bevara kommentarer vid formatering
* Ta bort [föråldrade funktioner](/deprecated/) enligt överenskommelse
* Introduktion av [sing-box for Desktop](/clients/desktop/) för Windows och Linux **31**
* Lägg till en utgåva för iOS-enheter med jailbreak **32**
* Lägg till autokomplettering i JSON-redigeraren, energirapporter och kryptering av exporterade rapporter samt förbättra uppdateringsfunktionen för Apple-plattformar, Android och datorer
* Lägg till utgivningskanalerna beta, testing och oldstable för Linux-paket och Docker **33**
* Ta bort stödet för go1.24 **34**
* Uppdatera quic-go till v0.61.0
* Uppdatera gVisor till 20260727.0
* Uppdatera Tailscale till v1.102.1
* Uppdatera uTLS till v1.8.7
* Uppdatera NaiveProxy till v150.0.7871.63-2

**1**:

Klienterna för Apple-plattformar har flyttats till ett nytt Apple-utvecklarkonto. Klienterna för iOS och tvOS finns åter på App Store under namnet sing-box MT. Om du använder den tidigare App Store-versionen (sing-box VT) behöver du installera den nya appen.

På grund av begränsningar i appbehörigheterna finns SFM inte längre på App Store för macOS. Använd [den fristående versionen](/clients/apple/#hämta-fristående-version-för-macos-download-macos-standalone-version) i stället. Profiler och inställningar från den tidigare appen överförs inte automatiskt. Se [Migrering](/migration/#migrera-data-för-den-fristående-macos-klienten-migrate-the-macos-standalone-client-data).

**2**:

De nya slutpunkterna [OpenVPN-klient](/configuration/endpoint/openvpn-client/) och [OpenVPN-server](/configuration/endpoint/openvpn-server/) är kompatibla med vanliga OpenVPN-klienter och -servrar. De stöder läget med statisk nyckel, äldre chiffer och hashalgoritmer, OpenVPN-kompatibla certifikatkontroller samt alternativ för tunneladressering, MSS-beräkning, fönster för skydd mot återuppspelning, tidsstyrning och omförhandling av TLS. Den nya [DNS-servern för OpenVPN](/configuration/dns/server/openvpn/) använder DNS-alternativ som OpenVPN-servrar skickar till klienten. Interaktiv klientautentisering är tillgänglig via de grafiska klienterna för sing-box och [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Den nya slutpunkten [OpenConnect-klient](/configuration/endpoint/openconnect/) stöder VPN-servrar för Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure och Juniper Network Connect. Den stöder även enkel inloggning (SSO) för AnyConnect, befintliga autentiseringssessioner, OIDC Bearer-autentisering, AnyConnect-komprimering och värdkontroll för Fortinet via [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Den nya [DNS-servern för OpenConnect](/configuration/dns/server/openconnect/) använder de namnupplösare för delad DNS som servern skickar. Interaktiv autentisering är tillgänglig via de grafiska klienterna för sing-box och [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge anser att det går att hålla [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) dolt genom att hålla källkoden stängd och begränsa spridningen, men 2026 är det redan omöjligt. Snell har fortfarande fördelar som andra protokoll med slumpmässiga trafikmönster saknar, bland annat multiplexering med fullständig TCP-semantik och varierande trafikegenskaper. I stället för att uppfinna hjulet på nytt [implementerade vi därför Snell i Go](https://github.com/SagerNet/sing-snell). Alla funktioner utom QUIC-proxyn i v5 ingår. Beteendet ligger så nära den officiella implementationen som möjligt och prestandan är minst lika bra.

Se [Snell-inkommande](/configuration/inbound/snell/) och [Snell-utgående](/configuration/outbound/snell/).

**5**:

Vi har byggt vidare på stödet för ICMP-proxy som infördes i sing-box 1.13.0. Inkommande TCP- och UDP-trafik på L3 (TUN, WireGuard och Tailscale) kan nu vidarebefordras direkt till WireGuard- och Tailscale-slutpunkter på L3 utan översättning från L3 till L4.

Den nya utgående anslutningstypen [`bridge`](/configuration/outbound/bridge/) motsvarar `direct` på L3. Den vidarebefordrar L3-trafik (TCP, UDP och ICMP) från ett TUN-gränssnitt eller andra L3-slutpunkter direkt via ett nätverksgränssnitt. Det kräver förhöjd behörighet och stöds på Linux, macOS, Windows (via WinDivert), Android med root-åtkomst och iOS med jailbreak. Det fungerar också med routningsregelvillkoret [`preferred_by`](/configuration/route/rule/#preferred_by).

Se [Förmatchning](/configuration/shared/pre-match/).

**6**:

Det nya alternativet [`network_namespaces`](/configuration/network-namespace/) definierar nätverksnamnrymder i Linux för inkommande och utgående anslutningar. Du hänvisar till dem med en tagg i det nya TUN-fältet [`netns`](/configuration/inbound/tun/#netns) eller i de befintliga `netns`-fälten för [lyssning](/configuration/shared/listen/#netns) och [anslutning](/configuration/shared/dial/#netns).

Typen [`unshare`](/configuration/network-namespace/unshare/) skapar namnrymden vid start utan att kräva root-behörighet. Det gör att sing-box kan tillhandahålla ett TUN-gränssnitt (inklusive `auto_route` och `auto_redirect`) i en namnrymd även när det körs utan root-behörighet. Du kan gå in i namnrymden med `nsenter`.

**7**:

Den nya [API-tjänsten för sing-box](/configuration/service/api/) är en gRPC-server för övervakning och styrning av den aktiva sing-box-instansen. Den tillhandahåller samma gränssnitt som de grafiska klienterna använder lokalt för tjänstestatus, loggar, utgående grupper (val och URL-tester), Clash-läge, anslutningsspårning samt verktyg som nätverkskvalitetstester, STUN-tester och Tailscale-åtgärder. Med alternativet [`dashboard`](/configuration/service/api/#dashboard) kan tjänsten också hämta, uppdatera och tillhandahålla [sing-box-dashboard](/configuration/service/api/#dashboard) direkt via sin lyssningsport.

De grafiska klienterna kan fjärrstyra sing-box-instanser som kör API-tjänsten. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) är en ny webbklient för API-tjänsten som ger nästan samma upplevelse som de grafiska klienterna. En offentlig instans finns på <http://sing-box-dashboard.sagernet.org> (kortadress dash.sing-box.app).

**8**:

Det nya kommandot `sing-box api` är en CLI-klient för [API-tjänsten](/configuration/service/api/) och erbjuder samma åtgärder som finns i de grafiska klienterna och Dashboard.

**9**:

De nya tjänsterna [USB/IP-server](/configuration/service/usbip-server/) och [USB/IP-klient](/configuration/service/usbip-client/) exporterar och importerar USB-enheter via [USB/IP](https://usbip.sourceforge.net/). De bygger på [sing-usbip](https://github.com/SagerNet/sing-usbip), som gör det möjligt att ansluta enheter under drift och bibehåller kompatibiliteten med standardprotokollet USB/IP. Lokala enheter som valts i konfigurationen (`provider: default`) exporteras via kommandoraden i Linux, Windows och macOS. Det kräver förhöjd behörighet och på macOS även ett CGO-bygge och inaktiverat System Integrity Protection. Med `provider: dynamic` tillhandahåller de grafiska klienterna eller [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) i stället enheterna under körning via API-tjänsten.

**10**:

Den nya [tjänsten Hysteria Realm](/configuration/service/hysteria-realm/) förmedlar kontakt mellan parter vid NAT-genomgång i Hysteria2. Hysteria2-servrar bakom NAT registrerar sig hos tjänsten via det nya fältet [`realm`](/configuration/inbound/hysteria2/#realm) för inkommande anslutningar. Klienter ansluter till servrarna genom tjänsten via det nya fältet [`realm`](/configuration/outbound/hysteria2/#realm) för utgående anslutningar. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) begränsar anslutningarna till tjänsten till en enda IP-version och [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) upprätthåller en UDP-portmappning på den lokala gatewayen via UPnP eller NAT-PMP.

**11**:

Hysteria2-klienter efterliknar nu Chromes QUIC-handskakning som standard. Det gör trafiken svårare att identifiera med hjälp av handskakningens fingeravtryck. Eftersom Chrome inte uppger att det stöder Ed25519 misslyckas handskakningen med servrar som använder Ed25519-certifikat. Se [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Dessutom tillkommer [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) och en ny typ av obfuskering för QUIC-trafik, `gecko`, som kompletterar `salamander` och har konfigurerbara fält för [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) och [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Fälten för svarsmatchning ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) och [`response_extra`](/configuration/dns/rule/#response_extra)) matchar det utvärderade DNS-svaret. De aktiveras med det nya fältet [`match_response`](/configuration/dns/rule/#match_response) och fylls i av en föregående DNS-regelåtgärd av typen [`evaluate`](/configuration/dns/rule_action/#evaluate). En [`respond`](/configuration/dns/rule_action/#respond)-åtgärd kan också returnera det utvärderade svaret direkt.

`evaluate` kan tilldela varje svar en `tag` så att flera utvärderade svar kan finnas samtidigt och väljas med taggade `match_response`-regler. Med det nya fältet [`race`](/configuration/dns/rule_action/#race) kan svarsberoende regler utvärderas parallellt. Den första regeln som matchar tillämpas och övriga förfrågningar avbryts. Alternativet `speculative` kan starta förfrågningar för `evaluate` och `route` medan reglerna fortfarande utvärderas.

Därmed blir de äldre adressfilterfälten (`ip_cidr` och `ip_is_private` utan `match_response`) i DNS-regler, det äldre alternativet `strategy` för DNS-regelåtgärder och det äldre DNS-regelvillkoret `rule_set_ip_cidr_accept_empty` föråldrade. Alla tre tas bort i sing-box 1.16.0. Se [Migrering](/migration/#migrera-adressfilterfält-till-svarsmatchning-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` och `query_type` i DNS-regler samt `query_type` i refererade regeluppsättningar gäller nu varje gång DNS-regler utvärderas. Det omfattar även matchningar vid intern domännamnsupplösning utan någon specifik DNS-server som mål (t.ex. routningsregelåtgärden `resolve` utan angivet `server`). Det går inte längre att kombinera dessa fält med något av de äldre DNS-fält som anges som föråldrade i **12** i samma DNS-konfiguration. Sådana konfigurationer avvisas vid start. Se [Migrering](/migration/#beteendeändringar-för-ip_version-och-query_type-i-dns-regler-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Vi har alltid beskrivit matchning av regeluppsättningar som sammanslagen matchning. Det innebär att fälten i regeluppsättningens regler betraktas som en del av den regel som hänvisar till uppsättningen. Den beskrivningen är dock bara intuitiv när uppsättningen innehåller en enda `default`-regel utan `invert`. Sammanslagen matchning är nu begränsad till just det fallet. Alla andra regeluppsättningar som en regel hänvisar till behandlas som ett `other field` och ger träff om någon av reglerna i uppsättningen matchar på egen hand. Det tidigare beteendet i de fall vi har rättat var i praktiken odefinierat, ologiskt och svårt att förstå. Därför anser vi att ändringen bara bryter kompatibiliteten med konfigurationer som fungerade utan att den som skrev dem förstod varför.

**15**:

Den optimistiska DNS-cachen returnerar omedelbart ett cachelagrat svar vars giltighetstid har gått ut och uppdaterar det i bakgrunden. Det minskar de längsta svarstiderna vid upprepade förfrågningar. Funktionen aktiveras med [`optimistic`](/configuration/dns/#optimistic) i DNS-inställningarna. Det nya cachefilsalternativet [`store_dns`](/configuration/experimental/cache-file/#store_dns) gör att cachen kan sparas mellan omstarter. Med fältet [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) kan du också styra funktionen per förfrågan i DNS-regelåtgärder och routningsregelåtgärden `resolve`.

Därmed blir DNS-alternativet `independent_cache` och cachefilsalternativet `store_rdrc` (som ersätts av `store_dns`) föråldrade. Båda tas bort i sing-box 1.16.0. Se [Migrering](/migration/#migrera-oberoende-dns-cache-migrate-independent-dns-cache).

**16**:

Det nya alternativet [`dns.timeout`](/configuration/dns/#timeout) kan åsidosättas för enskilda förfrågningar via [DNS-regelåtgärder](/configuration/dns/rule_action/#timeout) och [routningsregelåtgärden `resolve`](/configuration/route/rule_action/#timeout). Dessutom har [`domain_resolver`](/configuration/shared/dial/#domain_resolver) fått fältet `timeout`.

**17**:

Den nya [DNS-servern för mDNS](/configuration/dns/server/mdns/) skickar förfrågningar via multicast i det lokala nätverket. Den [lokala DNS-servern](/configuration/dns/server/local/) som används som standard hanterar även `*.local.` och omvända zoner för länklokala IPv4- och IPv6-adresser. Med det nya alternativet [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) besvaras förfrågningar om värdnamn med en enda etikett via [grannupplösaren](/configuration/shared/neighbor/).

Det nya DNS-regelvillkoret [`preferred_by`](/configuration/dns/rule/#preferred_by) matchar domäner som de angivna DNS-servrarna betraktar som sina föredragna namn. Servertyperna `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` och `resolved` stöds.

**18**:

Nya regelvillkor matchar enheter i det lokala nätverket efter MAC-adress och värdnamn via [grannupplösning](/configuration/shared/neighbor/). Funktionen stöds på Linux och macOS samt i de grafiska klienterna på Android och macOS.

Se [Routningsregel](/configuration/route/rule/#source_mac_address) och [DNS-regel](/configuration/dns/rule/#source_mac_address).

**19**:

Alternativen [`dns_mode`](/configuration/inbound/tun/#dns_mode) och [`dns_address`](/configuration/inbound/tun/#dns_address) har lagts till för inkommande TUN-anslutningar. Standardläget `hijack` använder nu plattformens inbyggda DNS-inställningar för gränssnitt (`systemd-resolved` på Linux och DNS per gränssnitt på Windows och Apple-plattformar). Det aktiverar även DNS-kapning på plattformsnivå med en `iproute2`-regel på Linux, DNAT i nftables när `auto_redirect` är aktiverat och WFP-filter på Windows när `strict_route` är aktiverat.

**20**:

De nya [UDP NAT](/configuration/shared/udp-nat/)-fälten [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) och [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) styr NAT-mappning, filtrering och det maximala antalet UDP NAT-sessioner för inkommande TUN- och TProxy-anslutningar samt för WireGuard-slutpunkten.

**21**:

Åtgärden `sniff` fungerar nu vid förmatchning av UDP-anslutningar.

Se [Förmatchning](/configuration/shared/pre-match/#sniff).

**22**:

Det nya alternativet [`http_clients`](/configuration/shared/http-client/) på toppnivå definierar återanvändbara HTTP-klienter med inställningar för motor, version, anslutning, TLS, HTTP/2 och QUIC. Komponenter som skickar utgående HTTP-förfrågningar (fjärrregeluppsättningar, certifikatleverantörerna ACME och Cloudflare Origin CA samt `verify_client_url` för DERP) godtar nu ett inbäddat HTTP-klientobjekt eller taggen för en post i `http_clients`. Det ersätter de anslutnings- och TLS-fält som tidigare angavs direkt i varje komponent.

[`route.default_http_client`](/configuration/route/#default_http_client) väljer standardklient för fjärrregeluppsättningar. Den äldre reservlösningen som använder den utgående standardanslutningen när `http_clients` är helt tomt är föråldrad. Den tas bort i sing-box 1.16.0 tillsammans med det äldre alternativet `download_detour` för fjärrregeluppsättningar.

**23**:

Parametrarna för [HTTP/2](/configuration/shared/http2/) och [QUIC](/configuration/shared/quic/) är nu gemensamma för QUIC-baserade utgående anslutningar ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) och [TUIC](/configuration/outbound/tuic/)) och HTTP-klienter som använder HTTP/2 eller HTTP/3.

Därmed blir fälten `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` och `disable_mtu_discovery` för finjustering av Hysteria v1 föråldrade. De tas bort i sing-box 1.16.0.

**24**:

Infogade ACME-alternativ i TLS är föråldrade och ersätts av systemet med [certifikatleverantörer](/configuration/shared/certificate-provider/) som du hänvisar till via det nya TLS-fältet [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Leverantören [ACME](/configuration/shared/certificate-provider/acme/) får alternativen `account_key`, `key_type`, `profile` (inklusive certifikat för IP-adresser) och `http_client`. Leverantörer av [DNS-01-utmaningar](/configuration/shared/dns01_challenge/) får alternativen `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` och `override_domain`. Se [Migrering](/migration/#migrera-infogad-acme-till-certifikatleverantör-migrate-inline-acme-to-certificate-provider).

**25**:

Se [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) och [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Fälten [`spoof`](/configuration/shared/tls/#spoof) och [`spoof_method`](/configuration/shared/tls/#spoof_method) har lagts till för utgående TLS och [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) och [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) för routningsregelåtgärder. När funktionen är aktiverad skickas ett förfalskat ClientHello med ett tillåtet SNI före den riktiga handskakningen för att vilseleda mellanliggande nätverksenheter som filtrerar på SNI. På Linux och macOS krävs `CAP_NET_RAW` och `CAP_NET_ADMIN` eller root-behörighet. På Windows krävs administratörsbehörighet (ARM64 stöds inte).

**27**:

Med det nya värdet `windows` för [`engine`](/configuration/shared/tls/#engine) i utgående TLS sker TLS-handskakningen genom Schannel via SSPI på Windows från och med version 17763.

Med det nya värdet `apple` för `engine` i utgående TLS sker TLS-handskakningen via `Network.framework`. Med det nya värdet `apple` för [HTTP-klientens `engine`](/configuration/shared/http-client/#engine) skickas HTTP-förfrågningar via `NSURLSession`.

**28**:

Det nya fältet [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) startar en Tailscale SSH-server på port 22 i ditt tailnet. Åtkomsten styrs av åtkomstlistan för SSH i Tailscales administrationskonsol.

[Tailscale](/configuration/endpoint/tailscale/)-slutpunkter stöder nu även [Taildrop](https://tailscale.com/kb/1106/taildrop). Mottagna filer sparas i katalogen som anges med [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Du kan skicka och hantera filer via de grafiska klienterna, Dashboard eller kommandot `sing-box api`.

**29**:

sing-box tillhandahåller nu ett [JSON-schema](/configuration/schema/) för sin konfiguration, vilket möjliggör autokomplettering och validering i kompatibla redigerare. Det nya fältet `$schema` på toppnivå väljer schemat som publiceras med dokumentationen. Det nya kommandot `sing-box schema` genererar ett schema som motsvarar den aktuella binärfilen och dess byggtaggar.

**30**:

Fältet [`tag`](/configuration/rule-set/#tag) i regeluppsättningar godtar nu en lista med taggar. Du kan därmed definiera flera regeluppsättningar med samma övriga inställningar på en gång. Platshållaren `{tag}` i `path` eller `url` ersätts med respektive tagg. Det nya alternativet [`initial_path`](/configuration/rule-set/#initial_path) anger det ursprungliga innehållet för fjärrregeluppsättningar.

**31**:

Den nya klienten [sing-box for Desktop](/clients/desktop/) ger samma användarupplevelse som övriga officiella grafiska klienter för sing-box. Den finns för Windows 10 och senare (x64, x86 och arm64) samt Linux (x64, arm64 och armv7l) och distribueras via [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

En ny version av iOS-klienten [sing-box for Apple](/clients/apple/) för enheter med jailbreak finns nu som `.deb`-paket för iOS 15.0 och senare med rootless-jailbreak på [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Till skillnad från versionerna på App Store och TestFlight kan den köra en [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) på enheten och stöder [processmatchning](/configuration/route/rule/#process_name) i routnings- och DNS-regler.

**33**:

Linux-paket och Docker-avbilder publiceras nu i fyra kanaler med namnen `sing-box` / `latest` (stabil utgåva), `sing-box-beta` / `latest-beta` (förhandsversion av stabil utgåva), `sing-box-testing` / `latest-testing` (testgrenen) och `sing-box-oldstable` / `latest-oldstable` (föregående stabila gren).

**34**:

På grund av svårigheter med underhållet krävs minst Go 1.25 för att kompilera sing-box 1.14.0.

#### 1.14.0-rc.5

* Buggfixar och förbättringar

#### 1.13.21

* Buggfixar och förbättringar

#### 1.14.0-rc.4

* Buggfixar och förbättringar

#### 1.13.20

* Buggfixar och förbättringar

#### 1.14.0-rc.2

* Migrera klienter för Apple-plattformar till ett nytt Apple-utvecklarkonto **1**
* Buggfixar och förbättringar

**1**:

För den fristående macOS-klienten ärvs inte profiler och inställningar, se [Migrering](/migration/#migrera-data-för-den-fristående-macos-klienten-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Buggfixar och förbättringar

#### 1.13.19

* Buggfixar och förbättringar

#### 1.14.0-beta.16

* Buggfixar och förbättringar

#### 1.14.0-beta.15

* Lägg till kommandot `api` **1**
* Lägg till stöd för Taildrop **2**
* Lägg till alternativet `listen_port` för Tailscale-slutpunkten
* Buggfixar och förbättringar

**1**:

Det nya kommandot `sing-box api` är en CLI-klient för [API-tjänsten](/configuration/service/api/) och erbjuder samma åtgärder som finns i de grafiska klienterna och Dashboard.

**2**:

[Tailscale](/configuration/endpoint/tailscale/)-slutpunkter stöder nu [Taildrop](https://tailscale.com/kb/1106/taildrop), fildelningsfunktionen i Tailscale. Mottagna filer lagras i den katalog som anges med det nya alternativet [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` som standard). Filer kan skickas och hanteras via de grafiska klienterna, Dashboard eller det nya kommandot `sing-box api`.

#### 1.14.0-beta.14

* Buggfixar och förbättringar

#### 1.13.18

* Uppdatera naiveproxy till v150.0.7871.63-1
* Buggfixar och förbättringar

#### 1.14.0-beta.10

* Buggfixar och förbättringar

#### 1.14.0-beta.7

* Lägg till efterlikning av Chromes QUIC-fingeravtryck för Hysteria2 **1**
* Uppdatera quic-go till v0.61.0
* Uppdatera tailscale till v1.102.1
* Uppdatera gvisor till 20260727.0
* Buggfixar och förbättringar

**1**:

Hysteria2-klienter efterliknar nu Chromes QUIC-handskakning som standard. Det gör trafiken svårare att identifiera med hjälp av handskakningens fingeravtryck. Eftersom Chrome inte uppger att det stöder Ed25519 misslyckas handskakningen med servrar som använder Ed25519-certifikat. Se [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Ta bort klientmetadata från AnyTLS-förfrågningar som standard **1**
* Uppdatera naiveproxy till v150.0.7871.63-1
* Buggfixar och förbättringar

**1**:

Vi upptäckte att AnyTLS-klienten laddar upp metadata som **inte används av servern med öppen källkod**. Enligt rapporter använder vissa leverantörer dessa uppgifter för att profilera och diskriminera användare. Vi lämnar nu metadatafältet tomt som standard och låter dig anpassa det. Se [klientmetadata för AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Ta bort klientmetadata från AnyTLS-förfrågningar som standard **1**
* Buggfixar och förbättringar

**1**:

Vi upptäckte att AnyTLS-klienten laddar upp metadata som **inte används av servern med öppen källkod**. Enligt rapporter använder vissa leverantörer dessa uppgifter för att profilera och diskriminera användare. Vi lämnar nu metadatafältet tomt som standard och låter dig anpassa det. Se [klientmetadata för AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Buggfixar och förbättringar

#### 1.13.15

* Buggfixar och förbättringar

#### 1.14.0-beta.2

* Lägg till stöd för [JSON Schema](/configuration/schema/) **1**
* Buggfixar och förbättringar

**1**:

sing-box tillhandahåller nu ett JSON-schema för sin konfiguration, vilket möjliggör autokomplettering och validering i kompatibla redigerare. Schemat som publiceras tillsammans med dokumentationen kan väljas med det nya toppnivåfältet `$schema`, medan det nya kommandot `sing-box schema` genererar ett schema som matchar den aktuella binären och dess byggtaggar.

Vi har även förbättrat JSON-redigeraren i de grafiska klienterna på macOS, Android, Windows och Linux, samt lagt till stöd för schemabaserad autokomplettering.

#### 1.14.0-beta.1

* Korrigera odefinierad matchningssemantik för regeluppsättningar **1**
* Lägg till stöd för parallell utvärdering av DNS-svar **2**
* Buggfixar och förbättringar

**1**:

Vi har alltid beskrivit matchning av regeluppsättningar som sammanslagen matchning. Det innebär att fälten i regeluppsättningens regler betraktas som en del av den regel som hänvisar till uppsättningen. Den beskrivningen är dock bara intuitiv när uppsättningen innehåller en enda `default`-regel utan `invert`. Sammanslagen matchning är nu begränsad till just det fallet. Alla andra regeluppsättningar som en regel hänvisar till behandlas som ett `other field` och ger träff om någon av reglerna i uppsättningen matchar på egen hand. Det tidigare beteendet i de fall vi har rättat var i praktiken odefinierat, ologiskt och svårt att förstå. Därför anser vi att ändringen bara bryter kompatibiliteten med konfigurationer som fungerade utan att den som skrev dem förstod varför.

**2**:

Åtgärden [`evaluate`](/configuration/dns/rule_action/#evaluate) kan nu tilldela varje svar en `tag` så att flera utvärderade svar kan finnas samtidigt och väljas med taggade [`match_response`](/configuration/dns/rule/#match_response)-regler. Med det nya fältet [`race`](/configuration/dns/rule_action/#race) kan svarsberoende regler utvärderas parallellt. Den första regeln som matchar tillämpas och övriga förfrågningar avbryts. Det nya alternativet `speculative` kan starta förfrågningar för `evaluate` och `route` medan reglerna fortfarande utvärderas. Det minskar svarstiden men kan leda till att vissa förfrågningar aldrig används.

#### 1.14.0-alpha.50

* Förbättra interoperabiliteten med OpenVPN **1**
* Förbättra interoperabiliteten med OpenConnect **2**
* Lägg till stöd för Fortinet-värdkontroll **3**
* Buggfixar och förbättringar

**1**:

OpenVPN-klienten och -servern samverkar nu med fler befintliga miljöer genom läge med statisk nyckel, ytterligare äldre chiffer och kontrollsummor samt OpenVPN-kompatibla kontroller av certifikatsyfte, nyckelanvändning, utökad nyckelanvändning och certifikatprofiler. De stöder också fler OpenVPN-alternativ för tunneladressering, MSS-beräkning, återspelningsfönster, timers och TLS-omförhandling. Den nya [OpenVPN DNS-servern](/configuration/dns/server/openvpn/) kan använda både moderna och äldre DNS-alternativ som skickas av OpenVPN-servrar, medan sing-box-servern kan skicka båda formerna.

**2**:

OpenConnect-klienten stöder nu befintliga autentiseringssessioner, OIDC Bearer-autentisering, fler fält för plattform och mobilidentitet i AnyConnect, AnyConnect-komprimering samt inställningar för MTU, DPD, tid till återanslutning, TCP-keepalive, betrodda TLS-certifikat och certifikatlåsning. Den nya [DNS-servern för OpenConnect](/configuration/dns/server/openconnect/) kan använda de namnupplösare för delad DNS som servern skickar och, om alternativet är aktiverat, även de allmänna namnupplösare som den skickar.

**3**:

Slutpunkten [OpenConnect-klient](/configuration/endpoint/openconnect/) kan nu skicka resultat från Fortinet-värdkontroll med hjälp av det nya alternativet [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Lägg till stöd för SSO i AnyConnect **1**
* Lägg till Linux-stöd för [skrivbordsklienten](/clients/desktop/) **2**
* Buggfixar och förbättringar

**1**:

Slutpunkten [OpenConnect-klient](/configuration/endpoint/openconnect/) stöder nu SSO-autentisering (enkel inloggning) för Cisco AnyConnect-servrar, tillgänglig via de grafiska sing-box-klienterna.

**2**:

Klienten [sing-box for Desktop](/clients/desktop/) finns nu tillgänglig för Linux (x64 / arm64 / armv7l) via [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Lägg till stöd för OpenVPN-klient och -server **1**
* Lägg till stöd för OpenConnect-klient **2**
* Buggfixar och förbättringar

**1**:

De nya slutpunkterna [OpenVPN-klient](/configuration/endpoint/openvpn-client/) och [OpenVPN-server](/configuration/endpoint/openvpn-server/) är kompatibla med vanliga OpenVPN-klienter och -servrar. Interaktiv klientautentisering är tillgänglig via de grafiska sing-box-klienterna och [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Den nya slutpunkten [OpenConnect-klient](/configuration/endpoint/openconnect/) stöder VPN-servrar för Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure och Juniper Network Connect. Interaktiv autentisering är tillgänglig via de grafiska sing-box-klienterna och [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Lägg till stöd för flera taggar i regeluppsättningar **1**
* Lägg till nya UDP NAT-alternativ **2**
* Buggfixar och förbättringar

**1**:

Fältet [`tag`](/configuration/rule-set/#tag) i regeluppsättningar godtar nu en lista med taggar. Du kan därmed definiera flera regeluppsättningar med samma övriga inställningar på en gång. Platshållaren `{tag}` i `path` eller `url` ersätts med respektive tagg.

**2**:

De nya [UDP NAT](/configuration/shared/udp-nat/)-fälten [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) och [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) styr NAT-mappning, filtrering och det maximala antalet UDP NAT-sessioner för inkommande TUN- och TProxy-anslutningar samt för WireGuard-slutpunkten.

#### 1.14.0-alpha.45

* Förbättra Windows-klienten **1**
* Buggfixar och förbättringar

**1**:

[Windows-klienten](/clients/desktop/) har nu en uppdateringsfunktion och stöd för att dela sing-box-profiler och JSON-filer via Windows inbyggda delningsfunktion. Vi har också åtgärdat problem med SSH-terminalen för Tailscale. [Tailscale SSH-servern](/configuration/endpoint/tailscale/#ssh_server) kan nu öppna sessioner för valfri lokal användare i den grafiska klienten. Kommandoradsklienten är fortfarande begränsad till den användare som kör sing-box. Konfigurationer som använder behörigheter utan koppling till nätverket avvisas nu som standard. Du kan tillåta dem genom att aktivera ett osäkert läge.

#### 1.14.0-alpha.44

* Introduktion av vår [nya Windows-klient](/clients/desktop/) **1**
* Buggfixar och förbättringar

**1**:

Den nya [Windows-klienten](/clients/desktop/) ger en upplevelse likvärdig med andra vanliga grafiska sing-box-klienter, finns tillgänglig för Windows 10+ (x64 / x86 / arm64) och distribueras som ett installationsprogram från [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Lägg till stöd för nätverksnamnrymder **1**
* Buggfixar och förbättringar

**1**:

Det nya alternativet [`network_namespaces`](/configuration/network-namespace/) definierar nätverksnamnrymder i Linux för inkommande och utgående anslutningar. Du hänvisar till dem med en tagg i det nya TUN-fältet [`netns`](/configuration/inbound/tun/#netns) eller i de befintliga `netns`-fälten för [lyssning](/configuration/shared/listen/#netns) och [anslutning](/configuration/shared/dial/#netns).

Typen [`unshare`](/configuration/network-namespace/unshare/) skapar namnrymden vid start utan att kräva root-behörighet. Det gör att sing-box kan tillhandahålla ett TUN-gränssnitt (inklusive `auto_route` och `auto_redirect`) i en namnrymd även när det körs utan root-behörighet. Du kan gå in i namnrymden med `nsenter`.

#### 1.14.0-alpha.42

* Buggfixar och förbättringar

#### 1.14.0-alpha.41

* Lägg till stöd för bridge på Windows **1**
* Lägg till stöd för `preferred_by` för bridge **2**
* Lägg till begränsning av IP-version för Hysteria2-realm **3**
* Lägg till portmappning för Hysteria2-realm **4**
* Buggfixar och förbättringar

**1**:

Utgående anslutningar av typen [`bridge`](/configuration/outbound/bridge/) stöds nu i Windows via WinDivert och kräver administratörsbehörighet.

**2**:

Den utgående anslutningstypen [`bridge`](/configuration/outbound/bridge/) fungerar nu med routningsregelvillkoret [`preferred_by`](/configuration/route/rule/#preferred_by). Vi rekommenderar att du använder `preferred_by` som villkor i `route`-regeln. Det ger bara träff vid [förmatchning](/configuration/shared/pre-match/) och utesluter lokala adresser som inte kan routas.

**3**:

Det nya fältet [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) för inkommande och utgående anslutningar begränsar anslutningar via Hysteria Realm till en enda IP-version. Det gäller STUN, håltagning genom NAT och den resulterande QUIC-sökvägen.

**4**:

Det nya fältet [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) för inkommande och utgående anslutningar upprätthåller en UDP-portmappning på den lokala gatewayen via UPnP eller NAT-PMP. Det gör håltagning genom NAT mer tillförlitlig bakom gatewayer som stöder funktionen.

#### 1.14.0-alpha.40

* Lägg till utgående anslutningar av typen bridge **1**
* Buggfixar och förbättringar

**1**:

Den nya utgående anslutningstypen `bridge` motsvarar `direct` på L3. Den vidarebefordrar L3-trafik (TCP, UDP och ICMP) från ett TUN-gränssnitt eller andra L3-slutpunkter direkt via ett nätverksgränssnitt, utan översättning från L3 till L4. Det kräver förhöjd behörighet och stöds på Linux, macOS, Android med root-åtkomst och iOS med jailbreak.

Se [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Lägg till stöd för L3-vidarebefordran **1**
* Buggfixar och förbättringar

**1**:

Vi har byggt vidare på stödet för ICMP-proxy som infördes i sing-box 1.13.0. Inkommande TCP- och UDP-trafik på L3 (TUN, WireGuard och Tailscale) kan nu vidarebefordras direkt till WireGuard- och Tailscale-slutpunkter på L3 utan översättning från L3 till L4.

Se [Förmatchning](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Lägg till stöd för Snell-protokollet **1**
* Buggfixar och förbättringar

**1**:

Surge anser att det går att hålla [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) dolt genom att hålla källkoden stängd och begränsa spridningen, men 2026 är det redan omöjligt. Snell har fortfarande fördelar som andra protokoll med slumpmässiga trafikmönster saknar, bland annat multiplexering med fullständig TCP-semantik och varierande trafikegenskaper. I stället för att uppfinna hjulet på nytt [implementerade vi därför Snell i Go](https://github.com/SagerNet/sing-snell). Alla funktioner utom QUIC-proxyn i v5 ingår. Beteendet ligger så nära den officiella implementationen som möjligt och prestandan är minst lika bra.

Se [Snell-inkommande](/configuration/inbound/snell/) och [Snell-utgående](/configuration/outbound/snell/).

#### 1.13.14

* Buggfixar och förbättringar

#### 1.14.0-alpha.33

* Lägg till en utgåva för iOS-enheter med jailbreak **1**
* Buggfixar och förbättringar

**1**:

En ny version av iOS-klienten [sing-box for Apple](/clients/apple/) för enheter med jailbreak finns nu som `.deb`-paket för iOS 15.0 och senare med rootless-jailbreak på [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Till skillnad från versionerna på App Store och TestFlight kan den köra en [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) på enheten och stöder [processmatchning](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` med flera) i routnings- och DNS-regler.

#### 1.14.0-alpha.32

* Lägg till stöd för Dashboard i API-tjänsten **1**
* Lägg till USB/IP-tjänst **2**
* Buggfixar och förbättringar

**1**:

Med det nya alternativet [`dashboard`](/configuration/service/api/#dashboard) kan [API-tjänsten för sing-box](/configuration/service/api/) nu hämta, uppdatera och tillhandahålla [sing-box-dashboard](/configuration/service/api/#dashboard) direkt via sin lyssningsport.

**2**:

De nya tjänsterna [USB/IP-server](/configuration/service/usbip-server/) och [USB/IP-klient](/configuration/service/usbip-client/) exporterar och importerar USB-enheter via [USB/IP](https://usbip.sourceforge.net/). De bygger på [sing-usbip](https://github.com/SagerNet/sing-usbip), som gör det möjligt att ansluta enheter under drift och bibehåller kompatibiliteten med standardprotokollet USB/IP. Lokala enheter som valts i konfigurationen (`provider: default`) exporteras via kommandoraden i Linux, Windows och macOS. Det kräver förhöjd behörighet och på macOS även ett CGO-bygge och inaktiverat System Integrity Protection. Med `provider: dynamic` tillhandahåller de grafiska klienterna på macOS och Android eller [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) i stället enheterna under körning via API-tjänsten.

#### 1.14.0-alpha.31

* Buggfixar och förbättringar

#### 1.14.0-alpha.30

* Introduktion av API-tjänsten för sing-box **1**
* Introduktion av fjärrstyrning på Apple-plattformar och Android **2**
* Introduktion av sing-box Dashboard **3**
* Buggfixar och förbättringar

**1**:

Den nya [API-tjänsten för sing-box](/configuration/service/api/) är en gRPC-server för övervakning och styrning av den aktiva sing-box-instansen. Den tillhandahåller samma gränssnitt som de grafiska klienterna använder lokalt för tjänstestatus, loggar, utgående grupper (val och URL-tester), Clash-läge, anslutningsspårning samt verktyg som nätverkskvalitetstester, STUN-tester och Tailscale-åtgärder.

**2**:

De grafiska klienterna för Apple-plattformar och Android kan nu fjärrstyra sing-box-instanser som kör API-tjänsten. Du hanterar fjärrservrarna (URL och hemlig nyckel) i inställningarna. Sedan kan du växla mellan den lokala tjänsten och fjärrinstanserna på sidorna för översikt, loggar, anslutningar, grupper och verktyg.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) är en ny webbklient för API-tjänsten som ger nästan samma upplevelse som de grafiska klienterna. En offentlig instans finns på <http://sing-box-dashboard.sagernet.org> (kortadress dash.sing-box.app).

#### 1.14.0-alpha.29

* Buggfixar och förbättringar

#### 1.13.13

* Buggfixar och förbättringar

#### 1.14.0-alpha.27

* Lägg till Tailscale SSH-server **1**
* Buggfixar och förbättringar

**1**:

Med det nya fältet [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) för [Tailscale](/configuration/endpoint/tailscale/)-slutpunkter kan du köra en Tailscale SSH-server på port 22 i ditt tailnet. Åtkomsten styrs av åtkomstlistan för SSH i Tailscales administrationskonsol, som kopplar varje anslutning till en lokal användare. Beteendet varierar mellan plattformar. iOS och tvOS stöds ännu inte. Värdet kan vara `true` (motsvarar `{ "enabled": true }`) eller ett objekt som dessutom anger [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) och [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Lägg till gecko-obfuskering för Hysteria2 **1**
* Buggfixar och förbättringar

**1**:

Lägger till `gecko` som en ny typ av obfuskering för QUIC-trafik i [Hysteria2-inkommande](/configuration/inbound/hysteria2/#obfstype) och [utgående](/configuration/outbound/hysteria2/#obfstype), vid sidan av befintliga `salamander`. Gecko stöder konfigurerbara fält för [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (standard 512) och [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (standard 1200).

#### 1.14.0-alpha.25

* Sluta markera Tailscale-slutpunktens anslutningsfält som föråldrade och ta bort `control_http_client` **1**
* Buggfixar och förbättringar

**1**:

Fältet `control_http_client` som infördes i `1.14.0-alpha.13` för [Tailscale](/configuration/endpoint/tailscale/)-slutpunkter tas bort. [Anslutningsfälten](/configuration/endpoint/tailscale/#dial-fält-dial-fields) betraktas inte längre som föråldrade.

#### 1.13.12

* Uppdatera naiveproxy till v148.0.7778.96-1
* Buggfixar och förbättringar

#### 1.14.0-alpha.22

* Lägg till tjänsten Hysteria Realm och stöd för NAT-genomgång i Hysteria2 **1**
* Buggfixar och förbättringar

**1**:

Den nya tjänsten [Hysteria Realm](/configuration/service/hysteria-realm/) förmedlar kontakt mellan parter vid NAT-genomgång i Hysteria2. Hysteria2-servrar bakom NAT registrerar sig hos tjänsten via det nya fältet [`realm`](/configuration/inbound/hysteria2/#realm) för inkommande anslutningar. Klienter ansluter till servrarna genom tjänsten via det nya fältet [`realm`](/configuration/outbound/hysteria2/#realm) för utgående anslutningar.

#### 1.14.0-alpha.21

* Gör DNS-läget för TUN konfigurerbart och aktivera DNS-kapning för gränssnittet som standard **1**
* Lägg till en DNS-server för mDNS **2**
* Lägg till DNS-regelvillkoret `preferred_by` **3**
* Lägg till grannbaserad värdnamnsupplösning för den lokala DNS-servern **4**
* Uppdatera NaiveProxy till 148.0.7778.96-1
* Lägg till fler metoder för TLS-spoofing samt stöd för dem i routningsregelåtgärder **5**
* Buggfixar och förbättringar

**1**:

Alternativen [`dns_mode`](/configuration/inbound/tun/#dns_mode) och [`dns_address`](/configuration/inbound/tun/#dns_address) har lagts till för inkommande TUN-anslutningar. Standardläget `hijack` använder nu plattformens inbyggda DNS-inställningar för gränssnitt (`systemd-resolved` på Linux och DNS per gränssnitt på Windows och Apple-plattformar). Det aktiverar även DNS-kapning på plattformsnivå med en `iproute2`-regel på Linux, DNAT i nftables när `auto_redirect` är aktiverat och WFP-filter på Windows när `strict_route` är aktiverat.

**2**:

Den nya [DNS-servern för mDNS](/configuration/dns/server/mdns/) skickar förfrågningar via multicast i det lokala nätverket. Den [lokala DNS-servern](/configuration/dns/server/local/) som används som standard hanterar även `*.local.` och omvända zoner för länklokala IPv4- och IPv6-adresser.

**3**:

Det nya DNS-regelvillkoret [`preferred_by`](/configuration/dns/rule/#preferred_by) matchar domäner som de angivna DNS-servrarna betraktar som sina föredragna namn. Servertyperna `hosts`, `local`, `mdns`, `tailscale` och `resolved` stöds. Exemplen för [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) och [Resolved](/configuration/dns/server/resolved/) har uppdaterats och använder nu detta villkor i stället för den tidigare kombinationen `evaluate` + `ip_accept_any` + `respond`.

**4**:

Lägger till [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) på den lokala DNS-servern. Angivna suffix (som vart och ett börjar med `.`) gör att A/AAAA-förfrågningar för värdar med en enda etikett under dessa suffix besvaras av [grannupplösaren](/configuration/shared/neighbor/) i stället för uppströmsservern (till exempel `[".", ".lan"]`).

**5**:

`wrong-ack`, `wrong-md5` och `wrong-timestamp` har lagts till som [spoofingmetoder](/configuration/shared/tls/#spoof_method). Med de nya fälten [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) och [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) i routningsregelåtgärder kan du konfigurera TLS-spoofing per regel utan TLS-inställningar för utgående anslutningar.

#### 1.14.0-alpha.20

* Buggfixar och förbättringar

#### 1.14.0-alpha.19

* Bevara kommentarer vid formatering
* Lägg till alternativ för chiffer, MAC och nyckelutbytesalgoritmer för utgående SSH-anslutningar **1**
* Lägg till tidsgränsalternativ för DNS-förfrågningar **2**
* Buggfixar och förbättringar

**1**:

Se [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Det nya alternativet [`dns.timeout`](/configuration/dns/#timeout) kan åsidosättas för enskilda förfrågningar via [DNS-regelåtgärder](/configuration/dns/rule_action/#timeout) och [routningsregelåtgärden `resolve`](/configuration/route/rule_action/#timeout). Dessutom har [`domain_resolver`](/configuration/shared/dial/#domain_resolver) fått fältet `timeout`.

#### 1.14.0-alpha.18

* Lägg till Windows TLS-motor **1**
* Buggfixar och förbättringar

**1**:

Med det nya värdet `windows` för [`engine`](/configuration/shared/tls/#engine) i utgående TLS sker TLS-handskakningen genom Schannel via SSPI. Detta kräver Windows med versionsnummer 17763 eller senare (Windows 10 version 1809, Windows Server 2019 eller senare). TLS 1.3 förhandlas endast i Windows 11, Windows Server 2022 och senare versioner.

#### 1.13.11

* Åtgärda fel i processökningen som introducerades i 1.13.9
* Buggfixar och förbättringar

#### 1.14.0-alpha.16

* Lägg till stöd för ACME-profiler för IP-adresscertifikat **1**
* Buggfixar och förbättringar

**1**:

Se [ACME-certifikatleverantör](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Åtgärda fel i processökningen som introducerades i 1.13.9

#### 1.14.0-alpha.15

* Lägg till stöd för sökdomäner i Tailscale DNS **1**
* Buggfixar och förbättringar

**1**:

Se [Tailscale DNS-server](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Buggfixar och förbättringar

#### 1.14.0-alpha.13

* Inför en gemensam HTTP-klient **1**
* Lägg till HTTP- och TLS-motorer för Apple-plattformar **2**
* Samordna parametrarna för HTTP/2 och QUIC **3**
* Lägg till stöd för TLS-spoofing **4**
* Buggfixar och förbättringar

**1**:

Det nya alternativet [`http_clients`](/configuration/shared/http-client/) på toppnivå definierar återanvändbara HTTP-klienter med inställningar för motor, version, anslutning, TLS, HTTP/2 och QUIC. Komponenter som skickar utgående HTTP-förfrågningar (fjärrregeluppsättningar, certifikatleverantörerna ACME och Cloudflare Origin CA, `verify_client_url` för DERP samt `control_http_client` för Tailscale) godtar nu ett inbäddat HTTP-klientobjekt eller taggen för en post i `http_clients`. Det ersätter de anslutnings- och TLS-fält som tidigare angavs direkt i varje komponent.

[`route.default_http_client`](/configuration/route/#default_http_client) väljer HTTP-standardklienten för fjärrregeluppsättningar. Om fältet är tomt används den första posten i `http_clients`. Den äldre reservlösningen som använder den utgående standardanslutningen när `http_clients` är helt tomt är föråldrad. Den tas bort i sing-box 1.16.0 tillsammans med det äldre alternativet `download_detour` för fjärrregeluppsättningar och de äldre anslutningsfälten för Tailscale-slutpunkter.

**2**:

På Apple-plattformar kan den nya motorn `apple` väljas på två ställen oberoende av varandra.

* [HTTP-klientens `engine`](/configuration/shared/http-client/#engine) skickar HTTP-förfrågningar via `NSURLSession`.
* [`engine`](/configuration/shared/tls/#engine) för utgående TLS utför TLS-handskakningen via `Network.framework` vid direkta TLS-klientanslutningar över TCP.

Båda motorerna har plattformsbegränsningar som beskrivs under respektive fält.

**3**:

Parametrarna för [HTTP/2](/configuration/shared/http2/) och [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` och `disable_path_mtu_discovery`) är nu gemensamma för QUIC-baserade utgående anslutningar ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) och [TUIC](/configuration/outbound/tuic/)) och HTTP-klienter som använder HTTP/2 eller HTTP/3.

Därmed blir fälten `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` och `disable_mtu_discovery` för finjustering av Hysteria v1 föråldrade. De tas bort i sing-box 1.16.0.

**4**:

Fälten [`spoof`](/configuration/shared/tls/#spoof) och [`spoof_method`](/configuration/shared/tls/#spoof_method) har lagts till för utgående TLS. När funktionen är aktiverad skickas ett förfalskat ClientHello med ett tillåtet SNI före den riktiga handskakningen för att vilseleda mellanliggande nätverksenheter som filtrerar på SNI. På Linux och macOS krävs `CAP_NET_RAW` och `CAP_NET_ADMIN` eller root-behörighet. På Windows krävs administratörsbehörighet (ARM64 stöds inte). IP-adresser i klartext godtas inte som servernamn.

#### 1.14.0-alpha.12

* Åtgärda ett fel så att DNS-servern för fake-ip returnerar SUCCESS när adresstypen inte har konfigurerats
* Buggfixar och förbättringar

#### 1.13.8

* Uppdatera naiveproxy till v147.0.7727.49-1
* Åtgärda ett fel så att DNS-servern för fake-ip returnerar SUCCESS när adresstypen inte har konfigurerats
* Buggfixar och förbättringar

#### 1.14.0-alpha.11

* Lägg till optimistisk DNS-cache **1**
* Uppdatera NaiveProxy till 147.0.7727.49
* Buggfixar och förbättringar

**1**:

Den optimistiska DNS-cachen returnerar omedelbart ett cachelagrat svar vars giltighetstid har gått ut och uppdaterar det i bakgrunden. Det minskar de längsta svarstiderna vid upprepade förfrågningar. Funktionen aktiveras med [`optimistic`](/configuration/dns/#optimistic) i DNS-inställningarna. Det nya cachefilsalternativet [`store_dns`](/configuration/experimental/cache-file/#store_dns) gör att cachen kan sparas mellan omstarter. Med fältet [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) kan du också styra funktionen per förfrågan i DNS-regelåtgärder och routningsregelåtgärden `resolve`.

Därmed blir DNS-alternativet `independent_cache` och cachefilsalternativet `store_rdrc` (som ersätts av `store_dns`) föråldrade. Båda tas bort i sing-box 1.16.0. Se [Migrering](/migration/#migrera-oberoende-dns-cache-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Lägg till DNS-regelåtgärden `evaluate` och fält för svarsmatchning **1**
* `ip_version` och `query_type` gäller nu även vid interna DNS-uppslag **2**
* Lägg till villkoret `package_name_regex` i routningsregler, DNS-regler och fristående regler **3**
* Lägg till inkommande anslutningar via cloudflared **4**
* Buggfixar och förbättringar

**1**:

Fälten för svarsmatchning ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) och [`response_extra`](/configuration/dns/rule/#response_extra)) matchar det utvärderade DNS-svaret. De aktiveras med det nya fältet [`match_response`](/configuration/dns/rule/#match_response) och fylls i av en föregående DNS-regelåtgärd av typen [`evaluate`](/configuration/dns/rule_action/#evaluate). En [`respond`](/configuration/dns/rule_action/#respond)-åtgärd kan också returnera det utvärderade svaret direkt.

Därmed blir de äldre adressfilterfälten (`ip_cidr` och `ip_is_private` utan `match_response`) i DNS-regler, det äldre alternativet `strategy` för DNS-regelåtgärder och det äldre DNS-regelvillkoret `rule_set_ip_cidr_accept_empty` föråldrade. Alla tre tas bort i sing-box 1.16.0. Se [Migrering](/migration/#migrera-adressfilterfält-till-svarsmatchning-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` och `query_type` i DNS-regler samt `query_type` i refererade regeluppsättningar gäller nu varje gång DNS-regler utvärderas. Det omfattar även matchningar vid intern domännamnsupplösning utan någon specifik DNS-server som mål (t.ex. routningsregelåtgärden `resolve` utan angivet `server`). Det går inte längre att kombinera dessa fält med något av de äldre DNS-fält som anges som föråldrade i **1** i samma DNS-konfiguration. Sådana konfigurationer avvisas vid start. Se [Migrering](/migration/#beteendeändringar-för-ip_version-och-query_type-i-dns-regler-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Se [Routningsregel](/configuration/route/rule/#package_name_regex), [DNS-regel](/configuration/dns/rule/#package_name_regex) och [Fristående regel](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Se [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Buggfixar och förbättringar

#### 1.13.6

* Buggfixar och förbättringar

#### 1.14.0-alpha.8

* Lägg till BBR-profil och slumpmässiga intervall för portbyten i Hysteria2 **1**
* Buggfixar och förbättringar

**1**:

Se [Hysteria2-inkommande](/configuration/inbound/hysteria2/#bbr_profile) och [Hysteria2-utgående](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Buggfixar och förbättringar

#### 1.14.0-alpha.7

* Buggfixar och förbättringar

#### 1.13.4

* Buggfixar och förbättringar

#### 1.14.0-alpha.4

* Flytta ACME-stödet till ett system med certifikatleverantörer **1**
* Lägg till en certifikatleverantör för Cloudflare Origin CA **2**
* Lägg till en certifikatleverantör för Tailscale **3**
* Buggfixar och förbättringar

**1**:

Se [Certifikatleverantör](/configuration/shared/certificate-provider/) och [Migrering](/migration/#migrera-infogad-acme-till-certifikatleverantör-migrate-inline-acme-to-certificate-provider).

**2**:

Se [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Se [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Inkludera APK-paket för OpenWrt och Alpine i utgåvan **1**
* Anpassa för macOS 10.13 High Sierra **2**
* Lägg till stöd för WebSocket för Responses API i OCM-tjänsten **3**
* Buggfixar och förbättringar

**1**:

APK-filer för Alpine har `linux` i filnamnet för att skilja dem från APK-filer för OpenWrt, som har prefixet `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binärfiler för äldre macOS-versioner (med suffixet `-legacy-macos-10.13`) stöder nu macOS 10.13 High Sierra. De byggs med Go 1.25 och ändringar från [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Se [OCM](/configuration/service/ocm).

#### 1.12.24

* Buggfixar och förbättringar

#### 1.14.0-alpha.2

* Inkludera APK-paket för OpenWrt och Alpine i utgåvan **1**
* Anpassa för macOS 10.13 High Sierra **2**
* Lägg till stöd för WebSocket för Responses API i OCM-tjänsten **3**
* Buggfixar och förbättringar

**1**:

APK-filer för Alpine har `linux` i filnamnet för att skilja dem från APK-filer för OpenWrt, som har prefixet `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binärfiler för äldre macOS-versioner (med suffixet `-legacy-macos-10.13`) stöder nu macOS 10.13 High Sierra. De byggs med Go 1.25 och ändringar från [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Se [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Lägg till regelvillkoren `source_mac_address` och `source_hostname` **1**
* Lägg till TUN-alternativen `include_mac_address` och `exclude_mac_address` **2**
* Uppdatera NaiveProxy till 145.0.7632.159 **3**
* Buggfixar och förbättringar

**1**:

Nya regelvillkor matchar enheter i det lokala nätverket efter MAC-adress och värdnamn via grannupplösning. Funktionen stöds på Linux och macOS samt i de grafiska klienterna på Android och macOS.

Se [Routningsregel](/configuration/route/rule/#source_mac_address), [DNS-regel](/configuration/dns/rule/#source_mac_address) och [Grannupplösning](/configuration/shared/neighbor/).

**2**:

Använd MAC-adresser för att begränsa TUN-routningen till vissa enheter eller utesluta enheter från den. Stöds endast på Linux när `auto_route` och `auto_redirect` är aktiverade.

Se [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Det här är en uppdatering av Chromium-kodbasen som underhålls av Project S. Det är ingen officiell uppdatering från NaiveProxy.

#### 1.13.2

* Buggfixar och förbättringar

#### 1.13.1

* Buggfixar och förbättringar

#### 1.12.14

* Överför rättningar till äldre versioner

#### 1.13.0

Viktiga ändringar sedan 1.12

* Lägg till utgående anslutningar via NaiveProxy **1**
* Lägg till stöd för förmatchning för `auto_redirect` **2**
* Förbättra `auto_redirect` **3**
* Lägg till Chrome Root Store som alternativt certifikatlager **4**
* Lägg till nya alternativ för leverantörer av DNS-01-utmaningar i ACME **5**
* Lägg till stöd för Wi-Fi-status i Linux och Windows **6**
* Lägg till TLS-alternativ för kurvpreferenser, låsning till den publika nyckelns SHA-256-hash, mTLS och `query_server_name` för ECH **7**
* Lägg till stöd för kTLS **8**
* Lägg till stöd för förmedling av ICMP-eko (ping) **9**
* Lägg till regelvillkoren `interface_address`, `network_interface_address` och `default_interface_address` **10**
* Lägg till routningsregelvillkoret `preferred_by` **11**
* Förbättra DNS-servern av typen `local` **12**
* Lägg till alternativen `disable_tcp_keep_alive`, `tcp_keep_alive` och `tcp_keep_alive_interval` för lyssnings- och anslutningsfält **13**
* Lägg till alternativet `bind_address_no_port` för anslutningsfält **14**
* Lägg till alternativ för systemgränssnitt, reläserver och annonsering av taggar för Tailscale-slutpunkten **15**
* Lägg till tjänsten Claude Code Multiplexer **16**
* Lägg till tjänsten OpenAI Codex Multiplexer **17**
* Omarbeta det grafiska gränssnittet på Apple-plattformar och Android
* Lägg till stöd för att dela konfigurationer via [QRS](https://github.com/qifi-dev/qrs) på Apple-plattformar och Android
* Lägg till stöd för att motverka VPN-identifiering via Xposed på Android
* Ta bort stödet för go1.23 **18**
* Ta bort stödet för Android 5.0 **19**
* Uppdatera uTLS till v1.8.2 **20**
* Uppdatera quic-go till v0.59.0
* Uppdatera gVisor till v20250811
* Uppdatera Tailscale till v1.92.4

**1**:

Utgående anslutningar via NaiveProxy stöder nu QUIC, ECH, UDP över TCP och konfigurerbar överbelastningskontroll för QUIC.

Endast tillgängligt på Apple-plattformar, Android, Windows och vissa Linux-arkitekturer. I varje Windows-utgåva ingår `libcronet.dll`. Se till att filen finns i samma katalog som `sing-box.exe` eller i en katalog som anges i `PATH`.

Se [NaiveProxy-utgående](/configuration/outbound/naive/).

**2**:

Med `auto_redirect` kan du nu låta anslutningar gå förbi sing-box utifrån routningsregler.

Den nya regelåtgärden `bypass` ger stöd för den här funktionen. Vid en träff under förmatchningen går anslutningen direkt till målet utan att passera sing-box.

Funktionen kräver Linux med `auto_redirect` aktiverat.

Se [Förmatchning](/configuration/shared/pre-match/) och [Regelåtgärd](/configuration/route/rule_action/#bypass).

**3**:

För att lösa kompatibilitetsproblem avvisar `auto_redirect` nu MPTCP-anslutningar som standard. Med det nya alternativet `exclude_mptcp` kan du i stället låta dem gå förbi sing-box.

En reservregel för iproute2 kontrolleras efter systemets standardregler (32766 för main och 32767 för default). Den dirigerar trafiken till routningstabellen för sing-box när det saknas en rutt i systemtabellerna. Du kan ändra regelns index med `auto_redirect_iproute2_fallback_rule_index` (standardvärde 32768).

Se [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

`chrome` har lagts till som ett nytt alternativ för certifikatlager vid sidan av `mozilla`. Båda lagren filtrerar bort certifikat från certifikatutfärdare baserade i Kina.

Se [Certifikat](/configuration/certificate/#store).

**5**:

Se [DNS-01-utmaning](/configuration/shared/dns01_challenge/).

**6**:

sing-box kan nu övervaka Wi-Fi-status i Linux och Windows så att routningsregler kan baseras på `wifi_ssid` och `wifi_bssid`.

Se [Wi-Fi-status](/configuration/shared/wifi-state/).

**7**:

Se [TLS](/configuration/shared/tls/).

**8**:

Alternativen `kernel_tx` och `kernel_rx` har lagts till för inkommande TLS. Med dem kan TLS-bearbetningen flyttas till kärnan via `splice(2)` på Linux 5.1 och senare med TLS 1.3.

Se [TLS](/configuration/shared/tls/).

**9**:

sing-box kan nu förmedla ICMP-ekoförfrågningar (ping). Den nya nätverkstypen `icmp` kan användas i routningsregler. Funktionen stöds från inkommande TUN-, WireGuard- och Tailscale-anslutningar till utgående Direct-, WireGuard- och Tailscale-anslutningar. Även åtgärden `reject` kan besvara ICMP-ekoförfrågningar.

**10**:

Nya villkor för matchning baserat på nätverksgränssnittens IP-adresser kan användas i routningsregler, DNS-regler och regeluppsättningar.

**11**:

Matchar de rutter som utgående anslutningar föredrar. För Tailscale omfattar det MagicDNS-domäner och motparternas tillåtna IP-adresser. För WireGuard omfattar det motparternas tillåtna IP-adresser.

**12**:

DNS-servern av typen `local` använder nu plattformens inbyggda namnupplösning via `getaddrinfo`/libresolv på Apple-plattformar och systemd-resolved via D-Bus på Linux. Du kan välja bort detta med det nya alternativet `prefer_go`.

Se [Lokal DNS](/configuration/dns/server/local/).

**13**:

Den förvalda väntetiden före den första TCP-keepalive-signalen har sänkts från 10 minuter till 5 minuter.

Se [Anslutningsfält](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Linux-socketalternativet `IP_BIND_ADDRESS_NO_PORT` stöds nu vid uttrycklig bindning till en källadress.

Därmed kan samma källport återanvändas för flera anslutningar, vilket ger bättre skalbarhet för proxyservrar med många samtidiga anslutningar.

Se [Anslutningsfält](/configuration/shared/dial/#bind_address_no_port).

**15**:

Tailscale-slutpunkten kan nu skapa ett TUN-gränssnitt i systemet för att hantera trafik direkt. De nya alternativen `relay_server_port` och `relay_server_static_endpoints` gäller inkommande reläanslutningar. Med det nya alternativet `advertise_tags` kan du annonsera ACL-taggar.

Se [Tailscale-slutpunkt](/configuration/endpoint/tailscale/).

**16**:

Med tjänsten CCM (Claude Code Multiplexer) kan du komma åt din lokala Claude Code-prenumeration på distans med egna åtkomsttoken. Då behövs ingen OAuth-autentisering på fjärrklienterna.

Se [CCM](/configuration/service/ccm).

**17**:

Se [OCM](/configuration/service/ocm).

**18**:

På grund av svårigheter med underhållet krävs minst Go 1.24 för att kompilera sing-box 1.13.0.

**19**:

På grund av svårigheter med underhållet blir sing-box 1.13.0 den sista versionen som stöder Android 5.0, och då endast i en separat utgåva för äldre enheter (med suffixet `-legacy-android-5`).

För fristående binärfiler har den lägsta Android-versionen höjts till Android 6.0 eftersom Termux kräver Android 7.0 eller senare.

**20**:

Den här uppdateringen åtgärdar att utfyllnadstillägget saknades i fingeravtryck för Chrome 120 och senare.

Dokumentationen har även uppdaterats med en varning om svagheter i uTLS som gör det möjligt att identifiera trafiken med hjälp av fingeravtryck. På grund av grundläggande begränsningar i arkitekturen rekommenderas inte uTLS för att kringgå censur. Använd i stället NaiveProxy som skydd mot identifiering via TLS-fingeravtryck.

#### 1.12.23

* Buggfixar och förbättringar

#### 1.13.0-rc.5

* Lägg till stöd för `mipsle`, `mips64le`, `riscv64` och `loong64` för utgående anslutningar via NaiveProxy

#### 1.12.22

* Buggfixar och förbättringar

#### 1.13.0-rc.3

* Buggfixar och förbättringar

#### 1.12.21

* Buggfixar och förbättringar

#### 1.13.0-rc.2

* Buggfixar och förbättringar

#### 1.12.20

* Buggfixar och förbättringar

#### 1.13.0-rc.1

* Buggfixar och förbättringar

#### 1.12.19

* Buggfixar och förbättringar

#### 1.13.0-beta.8

* Lägg till en reservregel för routning med `auto_redirect` **1**
* Buggfixar och förbättringar

**1**:

En reservregel för iproute2 kontrolleras efter systemets standardregler (32766 för main och 32767 för default). Den dirigerar trafiken till routningstabellen för sing-box när det saknas en rutt i systemtabellerna.

Du kan ändra regelns index med `auto_redirect_iproute2_fallback_rule_index` (standardvärde 32768).

#### 1.12.18

* Lägg till en reservregel för routning med `auto_redirect` **1**
* Buggfixar och förbättringar

**1**:

En reservregel för iproute2 kontrolleras efter systemets standardregler (32766 för main och 32767 för default). Den dirigerar trafiken till routningstabellen för sing-box när det saknas en rutt i systemtabellerna.

Du kan ändra regelns index med `auto_redirect_iproute2_fallback_rule_index` (standardvärde 32768).

#### 1.13.0-beta.6

* Uppdatera uTLS till v1.8.2 **1**
* Buggfixar och förbättringar

**1**:

Den här uppdateringen åtgärdar att utfyllnadstillägget saknades i fingeravtryck för Chrome 120 och senare.

Dokumentationen har även uppdaterats med en varning om svagheter i uTLS som gör det möjligt att identifiera trafiken med hjälp av fingeravtryck. På grund av grundläggande begränsningar i arkitekturen rekommenderas inte uTLS för att kringgå censur. Använd i stället NaiveProxy som skydd mot identifiering via TLS-fingeravtryck.

#### 1.12.17

* Uppdatera uTLS till v1.8.2 **1**
* Buggfixar och förbättringar

**1**:

Den här uppdateringen åtgärdar att utfyllnadstillägget saknades i fingeravtryck för Chrome 120 och senare.

Dokumentationen har även uppdaterats med en varning om svagheter i uTLS som gör det möjligt att identifiera trafiken med hjälp av fingeravtryck. På grund av grundläggande begränsningar i arkitekturen rekommenderas inte uTLS för att kringgå censur. Använd i stället NaiveProxy som skydd mot identifiering via TLS-fingeravtryck.

#### 1.13.0-beta.5

* Buggfixar och förbättringar

#### 1.12.16

* Buggfixar och förbättringar

#### 1.13.0-beta.4

* Lägg till stöd för att dela konfigurationer via [QRS](https://github.com/qifi-dev/qrs) på Apple-plattformar och Android
* Lägg till stöd för att motverka VPN-identifiering via Xposed på Android
* Uppdatera quic-go till v0.59.0
* Buggfixar och förbättringar

#### 1.13.0-beta.2

* Lägg till alternativet `bind_address_no_port` för anslutningsfält **1**
* Buggfixar och förbättringar

**1**:

Linux-socketalternativet `IP_BIND_ADDRESS_NO_PORT` stöds nu vid uttrycklig bindning till en källadress.

Därmed kan samma källport återanvändas för flera anslutningar, vilket ger bättre skalbarhet för proxyservrar med många samtidiga anslutningar.

Se [Anslutningsfält](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Lägg till stöd för systemgränssnitt för Tailscale-slutpunkten **1**
* Buggfixar och förbättringar

**1**:

Tailscale-slutpunkten kan nu skapa ett TUN-gränssnitt i systemet för att hantera trafik direkt.

Se [Tailscale-slutpunkt](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Buggfixar och förbättringar

#### 1.13.0-alpha.36

* Nedgradera quic-go till v0.57.1
* Buggfixar och förbättringar

#### 1.13.0-alpha.35

* Lägg till stöd för förmatchning för `auto_redirect` **1**
* Buggfixar och förbättringar

**1**:

Med `auto_redirect` kan du nu låta anslutningar gå förbi sing-box utifrån routningsregler.

Den nya regelåtgärden `bypass` ger stöd för den här funktionen. Vid en träff under förmatchningen går anslutningen direkt till målet utan att passera sing-box.

Funktionen kräver Linux med `auto_redirect` aktiverat.

Se [Förmatchning](/configuration/shared/pre-match/) och [Regelåtgärd](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Lägg till Chrome Root Store som alternativt certifikatlager **1**
* Lägg till nya alternativ för leverantörer av DNS-01-utmaningar i ACME **2**
* Lägg till stöd för Wi-Fi-status i Linux och Windows **3**
* Uppdatera naiveproxy till 143.0.7499.109
* Uppdatera quic-go till v0.58.0
* Uppdatera tailscale till v1.92.4
* Ta bort stödet för go1.23 **4**
* Ta bort stödet för Android 5.0 **5**

**1**:

`chrome` har lagts till som ett nytt alternativ för certifikatlager vid sidan av `mozilla`. Båda lagren filtrerar bort certifikat från certifikatutfärdare baserade i Kina.

Se [Certifikat](/configuration/certificate/#store).

**2**:

Se [DNS-01-utmaning](/configuration/shared/dns01_challenge/).

**3**:

sing-box kan nu övervaka Wi-Fi-status i Linux och Windows så att routningsregler kan baseras på `wifi_ssid` och `wifi_bssid`.

Se [Wi-Fi-status](/configuration/shared/wifi-state/).

**4**:

På grund av svårigheter med underhållet krävs minst Go 1.24 för att kompilera sing-box 1.13.0.

**5**:

På grund av svårigheter med underhållet blir sing-box 1.13.0 den sista versionen som stöder Android 5.0, och då endast i en separat utgåva för äldre enheter (med suffixet `-legacy-android-5`).

För fristående binärfiler har den lägsta Android-versionen höjts till Android 6.0 eftersom Termux kräver Android 7.0 eller senare.

#### 1.12.14

* Buggfixar och förbättringar

#### 1.13.0-alpha.33

* Buggfixar och förbättringar

#### 1.13.0-alpha.32

* Ta bort alternativet `certificate_public_key_sha256` för utgående anslutningar via NaiveProxy **1**
* Buggfixar och förbättringar

**1**:

Självsignerade certifikat ändrar trafikmönstret avsevärt. Det motverkar syftet med NaiveProxy, som är utformat för att stå emot trafikanalys. Med tanke på detta och underhållskostnaderna finns det ingen anledning att fortsätta stödja `certificate_public_key_sha256`, som infördes för att förenkla användningen av självsignerade certifikat.

#### 1.13.0-alpha.31

* Lägg till stöd för QUIC för utgående anslutningar via NaiveProxy **1**
* Lägg till ett alternativ för överbelastningskontroll i QUIC för NaiveProxy **2**
* Buggfixar och förbättringar

**1**:

Utgående anslutningar via NaiveProxy stöder nu QUIC.

Se [NaiveProxy-utgående](/configuration/outbound/naive/#quic).

**2**:

För inkommande och utgående anslutningar via NaiveProxy kan du nu välja algoritm för överbelastningskontroll i QUIC, däribland BBR och BBRv2.

Se [NaiveProxy-inkommande](/configuration/inbound/naive/#quic_congestion_control) och [NaiveProxy-utgående](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Lägg till stöd för ECH för utgående anslutningar via NaiveProxy **1**
* Lägg till alternativet `tls.ech.query_server_name` **2**
* Åtgärda utgående anslutningar via NaiveProxy på Windows **3**
* Lägg till tjänsten OpenAI Codex Multiplexer **4**
* Buggfixar och förbättringar

**1**:

Se [NaiveProxy-utgående](/configuration/outbound/naive/#tls).

**2**:

Se [TLS](/configuration/shared/tls/#query_server_name).

**3**:

I varje Windows-utgåva ingår nu `libcronet.dll`. Se till att filen finns i samma katalog som `sing-box.exe` eller i en katalog som anges i `PATH`.

**4**:

Se [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Lägg till stöd för UDP över TCP för utgående anslutningar via NaiveProxy **1**
* Buggfixar och förbättringar

**1**:

Se [NaiveProxy-utgående](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Lägg till utgående anslutningar via NaiveProxy **1**
* Lägg till alternativen `disable_tcp_keep_alive`, `tcp_keep_alive` och `tcp_keep_alive_interval` för anslutningsfält **2**
* Sänk den förvalda väntetiden före den första TCP-keepalive-signalen från 10 minuter till 5 minuter
* Uppdatera quic-go till v0.57.1
* Buggfixar och förbättringar

**1**:

Endast tillgängligt på Apple-plattformar, Android, Windows och vissa Linux-arkitekturer.

Se [NaiveProxy-utgående](/configuration/outbound/naive/).

**2**:

Se [Anslutningsfält](/configuration/shared/dial/#tcp_keep_alive).

* __Av icke-tekniska skäl kan vi tyvärr inte få den fristående versionen av macOS-klienten attesterad för närvarande. Eftersom systemtillägg måste vara signerade för att fungera har vi tillfälligt behövt pausa utgivningen.__

__Vi planerar att lösa problemet med publiceringen på App Store och lansera en ny fristående skrivbordsklient. Fram till dess finns klienterna bara på TestFlight, såvida du inte är medlem i Apple Developer Program och kompilerar från källkoden.__

#### 1.12.13

* Åtgärda inkommande anslutningar via Naive
* Buggfixar och förbättringar

__Av icke-tekniska skäl kan vi tyvärr inte få den fristående versionen av macOS-klienten attesterad för närvarande. Eftersom systemtillägg måste vara signerade för att fungera har vi tillfälligt behövt pausa utgivningen.__

__Vi planerar att lösa problemet med publiceringen på App Store och lansera en ny fristående skrivbordsklient. Fram till dess finns klienterna bara på TestFlight, såvida du inte är medlem i Apple Developer Program och kompilerar från källkoden.__

#### 1.12.12

* Buggfixar och förbättringar

#### 1.13.0-alpha.26

* Uppdatera quic-go till v0.55.0
* Åtgärda en minnesläcka i Hysteria2
* Buggfixar och förbättringar

#### 1.12.11

* Buggfixar och förbättringar

#### 1.13.0-alpha.24

* Lägg till tjänsten Claude Code Multiplexer **1**
* Buggfixar och förbättringar

**1**:

Med tjänsten CCM (Claude Code Multiplexer) kan du komma åt din lokala Claude Code-prenumeration på distans med egna åtkomsttoken. Då behövs ingen OAuth-autentisering på fjärrklienterna.

Se [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Åtgärda kompatibilitetsproblem med MPTCP **1**
* Buggfixar och förbättringar

**1**:

För att lösa kompatibilitetsproblem avvisar `auto_redirect` nu MPTCP-anslutningar som standard. Med det nya alternativet `exclude_mptcp` kan du i stället låta dem gå förbi sing-box.

Se [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Uppdatera uTLS till v1.8.1 **1**
* Buggfixar och förbättringar

**1**:

Den här uppdateringen åtgärdar ett kritiskt fel som kunde göra att simulerade Chrome-fingeravtryck upptäcktes. Se <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Uppdatera uTLS till v1.8.1 **1**
* Buggfixar och förbättringar

**1**:

Den här uppdateringen åtgärdar ett kritiskt fel som kunde göra att simulerade Chrome-fingeravtryck upptäcktes. Se <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Åtgärda att stöd för mTLS saknades i klientalternativen **1**
* Buggfixar och förbättringar

Se [TLS](/configuration/shared/tls/).

#### 1.12.9

* Buggfixar och förbättringar

#### 1.13.0-alpha.16

* Lägg till TLS-alternativ för kurvpreferenser, låsning till den publika nyckelns SHA-256-hash och mTLS **1**
* Buggfixar och förbättringar

Se [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Uppdatera quic-go till v0.54.0
* Uppdatera gVisor till v20250811
* Uppdatera Tailscale till v1.86.5
* Buggfixar och förbättringar

#### 1.12.8

* Buggfixar och förbättringar

#### 1.13.0-alpha.11

* Buggfixar och förbättringar

#### 1.12.5

* Buggfixar och förbättringar

#### 1.13.0-alpha.10

* Förbättra stödet för kTLS **1**
* Buggfixar och förbättringar

**1**:

kTLS är nu kompatibelt med andra anpassade TLS-implementationer än uTLS.

#### 1.12.4

* Buggfixar och förbättringar

#### 1.12.3

* Buggfixar och förbättringar

#### 1.12.2

* Buggfixar och förbättringar

#### 1.12.1

* Buggfixar och förbättringar

#### 1.12.0

* Omarbeta DNS-servrarna **1**
* Lägg till alternativ för domännamnsupplösning**2**
* Lägg till stöd för TLS-fragmentering och fragmentering av TLS-poster i routningsalternativ och alternativ för utgående TLS **3**
* Lägg till certifikatalternativ **4**
* Lägg till en slutpunkt och en DNS-server för Tailscale **5**
* Ta bort stödet för go1.22 **6**
* Lägg till protokollet AnyTLS **7**
* Byt till standardbibliotekets ECH-implementation **8**
* Lägg till protokollidentifiering för NTP **9**
* Lägg till stöd för jokertecken i SNI för inkommande ShadowTLS-anslutningar **10**
* Förbättra `auto_redirect` **11**
* Lägg till styralternativ för lyssnare **12**
* Lägg till en DERP-tjänst **13**
* Lägg till en tjänst och en DNS-server för Resolved **14**
* Lägg till en tjänst för SSM API **15**
* Lägg till stöd för loopback-adresser i TUN **16**
* Förbättra TUN-prestandan på Apple-plattformar **17**
* Uppdatera quic-go till v0.52.0
* Uppdatera gVisor till 20250319.0
* Uppdatera informationen om de grafiska klienternas tillgänglighet i appbutikerna **18**

**1**:

DNS-servrarna har omarbetats för bättre prestanda och skalbarhet.

Se [DNS-server](/configuration/dns/server/).

Se [Migrera till de nya DNS-serverformaten](/migration/#migrera-till-nya-dns-serverformat-migrate-to-new-dns-server-formats) för migreringsanvisningar.

Stödet för äldre format tas bort i sing-box 1.14.0.

**2**:

Äldre DNS-regler med `outbound` är föråldrade och kan ersättas med det nya alternativet `domain_resolver`.

Se [Anslutningsfält](/configuration/shared/dial/#domain_resolver) och [Routning](/configuration/route/#default_domain_resolver).

Se [Migrera villkor för utgående anslutningar i DNS-regler till domännamnsupplösare](/migration/#migrera-utgående-dns-regelobjekt-till-domänresolver-migrate-outbound-dns-rule-items-to-domain-resolver) för migreringsanvisningar.

**3**:

Se [Routningsåtgärd](/configuration/route/rule_action/#tls_fragment) och [TLS](/configuration/shared/tls/).

**4**:

Med de nya certifikatalternativen kan du hantera standardlistan över betrodda X509-certifikat från certifikatutfärdare.

Ett fel där Go inte läste betrodda Android-certifikat korrekt från systemets certifikatlista har åtgärdats.

Du kan också använda Mozillas lista över betrodda certifikat eller lägga till betrodda certifikat själv.

Se [Certifikat](/configuration/certificate/).

**5**:

Se [Tailscale](/configuration/endpoint/tailscale/).

**6**:

På grund av svårigheter med underhållet krävs minst Go 1.23 för att kompilera sing-box 1.12.0.

För användare av Windows 7 fortsätter vi att kompilera binärfiler för äldre system med Go 1.23 och ändringar från [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Det nya protokollet AnyTLS uppges göra TLS-proxytrafik mindre igenkännbar och har en ny metod för multiplexering.

Se [AnyTLS-inkommande](/configuration/inbound/anytls/) och [AnyTLS-utgående](/configuration/outbound/anytls/).

**8**:

Se [TLS](/configuration/shared/tls).

Byggtaggen `with_ech` behövs inte längre och har tagits bort.

**9**:

Se [Protokollidentifiering](/configuration/route/sniff/).

**10**:

Se [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` löser nu kompatibilitetsproblem mellan TUN och bryggnätverk i Docker. Se [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Du kan nu ange `bind_interface`, `routing_mark` och `reuse_addr` i lyssningsfälten.

Se [Lyssningsfält](/configuration/shared/listen/).

**13**:

DERP-tjänsten är en Tailscale DERP-server som liknar [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Se [DERP-tjänst](/configuration/service/derp/).

**14**:

Tjänsten Resolved efterliknar D-Bus-tjänsten systemd-resolved för att ta emot DNS-inställningar från andra program (t.ex. NetworkManager) och tillhandahålla DNS-upplösning.

Se [Tjänsten Resolved](/configuration/service/resolved/) och [DNS-servern Resolved](/configuration/dns/server/resolved/).

**15**:

Tjänsten SSM API är en REST-baserad API-server för hantering av Shadowsocks-servrar.

Se [Tjänsten SSM API](/configuration/service/ssm-api/).

**16**:

TUN har nu stöd för SideStores StosVPN.

Se [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Vi har förbättrat prestandan för inkommande TUN-anslutningar på Apple-plattformar avsevärt, särskilt med gVisor-stacken.

Följande mätvärden kommer från tester med [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) på en MacBook Pro med M4.

| Version | Stack | MTU | Uppladdning | Nedladdning |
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

Vi har fortfarande problem med att uppdatera våra sing-box-appar på App Store och Play Store. Vi räknar inte med att kunna återställa dem förrän vi har skrivit om dem och skickat in dem på nytt. Efter den här utgåvan kommer vi därför bara att ta upp frågan igen om det finns ny information.

### 1.11.15

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.32

* Förbättra TUN-prestandan på Apple-plattformar **1**
* Buggfixar och förbättringar

**1**:

Vi har förbättrat prestandan för inkommande TUN-anslutningar på Apple-plattformar avsevärt, särskilt med gVisor-stacken.

### 1.11.14

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.24

* Tillåt att `tls_fragment` och `tls_record_fragment` aktiveras samtidigt **1**
* Lägg även till fragmenteringsalternativ i TLS-klientens konfiguration **2**
* Buggfixar och förbättringar

**1**:

Endast för felsökning. Vi rekommenderar att du inaktiverar funktionen om fragmentering av TLS-poster fungerar.

Se [Routningsåtgärd](/configuration/route/rule_action/#tls_fragment).

**2**:

Se [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Lägg till stöd för loopback-adresser i TUN **1**
* Lägg till stöd för cachelagring i ssm-api **2**
* Buggfixar och förbättringar

**1**:

TUN har nu stöd för SideStores StosVPN.

Se [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Se [Tjänsten SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Lägg till alternativet `home` som saknades för DERP-tjänsten **1**
* Buggfixar och förbättringar

**1**:

Du kan nu välja vad som visas på DERP-startsidan, precis som med flaggan `-home` i derper.

Se [DERP](/configuration/service/derp/#home).

### 1.11.13

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.17

* Uppdatera quic-go till v0.52.0
* Buggfixar och förbättringar

#### 1.12.0-beta.15

* Lägg till en DERP-tjänst **1**
* Lägg till en tjänst och en DNS-server för Resolved **2**
* Lägg till en tjänst för SSM API **3**
* Buggfixar och förbättringar

**1**:

DERP-tjänsten är en Tailscale DERP-server som liknar [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Se [DERP-tjänst](/configuration/service/derp/).

**2**:

Tjänsten Resolved efterliknar D-Bus-tjänsten systemd-resolved för att ta emot DNS-inställningar från andra program (t.ex. NetworkManager) och tillhandahålla DNS-upplösning.

Se [Tjänsten Resolved](/configuration/service/resolved/) och [DNS-servern Resolved](/configuration/dns/server/resolved/).

**3**:

Tjänsten SSM API är en REST-baserad API-server för hantering av Shadowsocks-servrar.

Se [Tjänsten SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.13

* Lägg till routningsalternativ för fragmentering av TLS-poster **1**
* Lägg till alternativet `accept_routes` som saknades för Tailscale **2**
* Buggfixar och förbättringar

**1**:

Se [Routningsåtgärd](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Se [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Lägg till styralternativ för lyssnare **1**
* Buggfixar och förbättringar

**1**:

Du kan nu ange `bind_interface`, `routing_mark` och `reuse_addr` i lyssningsfälten.

Se [Lyssningsfält](/configuration/shared/listen/).

### 1.11.10

* Ta bort markeringen som föråldrad för den utgående anslutningstypen `block` **1**
* Buggfixar och förbättringar

**1**:

Vi har ännu ingen ersättning för `block` i väljare. Därför har vi beslutat att tillfälligt sluta betrakta den utgående anslutningstypen `block` som föråldrad tills en ersättning finns.

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.9

* Uppdatera quic-go till v0.51.0
* Buggfixar och förbättringar

### 1.11.9

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.5

* Buggfixar och förbättringar

### 1.11.8

* Förbättra `auto_redirect` **1**
* Buggfixar och förbättringar

**1**:

`auto_redirect` löser nu kompatibilitetsproblem mellan TUN och bryggnätverk i Docker. Se [TUN](/configuration/inbound/tun/#auto_redirect).

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.3

* Buggfixar och förbättringar

### 1.11.7

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-beta.1

* Buggfixar och förbättringar

**1**:

`auto_redirect` löser nu kompatibilitetsproblem mellan TUN och bryggnätverk i Docker. Se [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-alpha.19

* Uppdatera gVisor till 20250319.0
* Buggfixar och förbättringar

#### 1.12.0-alpha.18

* Lägg till stöd för jokertecken i SNI för inkommande ShadowTLS-anslutningar **1**
* Buggfixar och förbättringar

**1**:

Se [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Lägg till protokollidentifiering för NTP **1**
* Buggfixar och förbättringar

**1**:

Se [Protokollidentifiering](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Ändra hur `domain_resolver` fungerar **1**
* Buggfixar och förbättringar

**1**:

När bara en DNS-server har konfigurerats är det nu valfritt att ange `route.default_domain_resolver` eller `outbound.domain_resolver`.

Se [Anslutningsfält](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Buggfixar och förbättringar

_Vi kan för närvarande inte uppdatera sing-box-apparna på App Store eftersom granskaren felaktigt bedömde att vi bröt mot reglerna. Användare av TestFlight påverkas inte._

#### 1.12.0-alpha.13

* Flytta `predefined` från DNS-servrar till DNS-regelåtgärder **1**
* Buggfixar och förbättringar

**1**:

Se [DNS-regelåtgärd](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Buggfixar och förbättringar

#### 1.12.0-alpha.11

* Buggfixar och förbättringar

#### 1.12.0-alpha.10

* Lägg till protokollet AnyTLS **1**
* Förbättra routningsåtgärden `resolve` **2**
* Byt till standardbibliotekets ECH-implementation **3**
* Buggfixar och förbättringar

**1**:

Det nya protokollet AnyTLS uppges göra TLS-proxytrafik mindre igenkännbar och har en ny metod för multiplexering.

Se [AnyTLS-inkommande](/configuration/inbound/anytls/) och [AnyTLS-utgående](/configuration/outbound/anytls/).

**2**:

Routningsåtgärden `resolve` godtar nu `disable_cache` och andra alternativ på samma sätt som DNS-routningsåtgärder. Se [Routningsåtgärd](/configuration/route/rule_action).

**3**:

Se [TLS](/configuration/shared/tls).

Byggtaggen `with_ech` behövs inte längre och har tagits bort.

#### 1.12.0-alpha.7

* Lägg till en DNS-server för Tailscale **1**
* Buggfixar och förbättringar

**1**:

Se [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Lägg till en Tailscale-slutpunkt **1**
* Ta bort stödet för go1.22 **2**
* Buggfixar och förbättringar

**1**:

Se [Tailscale](/configuration/endpoint/tailscale/).

**2**:

På grund av svårigheter med underhållet krävs minst Go 1.23 för att kompilera sing-box 1.12.0.

För användare av Windows 7 fortsätter vi att kompilera binärfiler för äldre system med Go 1.23 och ändringar från [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Buggfixar och förbättringar

_Den här versionen ersätter 1.11.2 eftersom ett fel i processen för kontinuerlig integration ledde till att felaktiga binärfiler publicerades._

#### 1.12.0-alpha.5

* Buggfixar och förbättringar

### 1.11.1

* Buggfixar och förbättringar

#### 1.12.0-alpha.2

* Uppdatera quic-go till v0.49.0
* Buggfixar och förbättringar

#### 1.12.0-alpha.1

* Omarbeta DNS-servrarna **1**
* Lägg till alternativ för domännamnsupplösning**2**
* Lägg till routningsalternativ för TLS-fragmentering **3**
* Lägg till certifikatalternativ **4**

**1**:

DNS-servrarna har omarbetats för bättre prestanda och skalbarhet.

Se [DNS-server](/configuration/dns/server/).

Se [Migrera till de nya DNS-serverformaten](/migration/#migrera-till-nya-dns-serverformat-migrate-to-new-dns-server-formats) för migreringsanvisningar.

Stödet för äldre format tas bort i sing-box 1.14.0.

**2**:

Äldre DNS-regler med `outbound` är föråldrade och kan ersättas med det nya alternativet `domain_resolver`.

Se [Anslutningsfält](/configuration/shared/dial/#domain_resolver) och [Routning](/configuration/route/#default_domain_resolver).

Se [Migrera villkor för utgående anslutningar i DNS-regler till domännamnsupplösare](/migration/#migrera-utgående-dns-regelobjekt-till-domänresolver-migrate-outbound-dns-rule-items-to-domain-resolver) för migreringsanvisningar.

**3**:

Med de nya routningsalternativen för TLS-fragmentering kan du dela upp TLS-handskakningar för att kringgå brandväggar.

Funktionen är avsedd för att kringgå enkla brandväggar som bygger på **matchning av paket i klartext** och bör inte användas för att kringgå faktisk censur.

Funktionen är inte optimerad för prestanda. Använd den därför bara för servernamn som du vet är blockerade och undvik att tillämpa den på alla anslutningar.

Se [Routningsåtgärd](/configuration/route/rule_action/#tls_fragment).

**4**:

Med de nya certifikatalternativen kan du hantera standardlistan över betrodda X509-certifikat från certifikatutfärdare.

Ett fel där Go inte läste betrodda Android-certifikat korrekt från systemets certifikatlista har åtgärdats.

Du kan också använda Mozillas lista över betrodda certifikat eller lägga till betrodda certifikat själv.

Se [Certifikat](/configuration/certificate/).

### 1.11.0

Viktiga ändringar sedan 1.10

* Introduktion av regelåtgärder **1**
* Förbättra kompatibiliteten för TUN **3**
* Integrera routningsalternativ i routningsåtgärder **4**
* Lägg till regelvillkoren `network_type`, `network_is_expensive` och `network_is_constrainted` **5**
* Lägg till stöd för anslutning via flera nätverk **6**
* Lägg till DNS-alternativet `cache_capacity` **7**
* Lägg till routningsalternativen `override_address` och `override_port` **8**
* Uppgradera utgående WireGuard-anslutningar till en slutpunkt **9**
* Lägg till stöd för UDP GSO för WireGuard
* Gör GSO adaptivt **10**
* Lägg till ett routningsalternativ för tidsgränsen för UDP **11**
* Lägg till fler maskeringsalternativ för Hysteria2 **12**
* Lägg till kommandot `rule-set merge`
* Lägg till stöd för portbyten i Hysteria2 **13**
* Ändra hur `ignore_client_bandwidth` fungerar i Hysteria2 **14**

**1**:

De nya regelåtgärderna ersätter äldre fält för inkommande anslutningar och särskilda fält för utgående anslutningar. De kan användas för förmatchning **2**.

Se [Regel](/configuration/route/rule/), [Regelåtgärd](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) och [DNS-regelåtgärd](/configuration/dns/rule_action/).

Se [Migrera äldre särskilda utgående anslutningar till regelåtgärder](/migration/#migrera-äldre-särskilda-outbounds-till-regelåtgärder-migrate-legacy-special-outbounds-to-rule-actions), [Migrera äldre fält för inkommande anslutningar till regelåtgärder](/migration/#migrera-äldre-inbound-fält-till-regelåtgärder-migrate-legacy-inbound-fields-to-rule-actions) och [Migrera äldre DNS-routningsalternativ till regelåtgärder](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) för migreringsanvisningar.

**2**:

Liknar förmatchningen i Surge.

Med de nya regelåtgärderna kan du avvisa anslutningar innan de upprättas genom att svara med TCP RST för TCP-anslutningar eller ICMP Port Unreachable för UDP-paket. Det förbättrar kompatibiliteten för TUN.

Se [Regelåtgärd](/configuration/route/rule_action/).

**3**:

När TUN-stacken `gvisor` används behöver anslutningen inte upprättas om den utgående anslutningen misslyckas, även om förfrågan godkändes vid routningen. Då skickas TCP RST som svar.

**4**:

Routningsalternativ i DNS-routningsåtgärder betraktas inte längre som föråldrade. Se [DNS-routningsåtgärd](/configuration/dns/rule_action/).

Du kan nu också ange `udp_disable_domain_unmapping` och `udp_connect` i routningsåtgärden. Se [Routningsåtgärd](/configuration/route/rule_action/).

**5**:

I de grafiska klienterna kan du med nya routningsregelvillkor matcha nätverkstyp (Wi-Fi, mobilnät osv.), om nätverket är kostsamt och om läget för låg dataförbrukning är aktiverat.

Se [Routningsregel](/configuration/route/rule/), [DNS-routningsregel](/configuration/dns/rule/) och [Fristående regel](/configuration/rule-set/headless-rule/).

**6**:

Liknar strategin i Surge.

Med de nya alternativen kan du ansluta via flera nätverksgränssnitt, prioritera eller enbart använda en viss typ av gränssnitt och ange en tidsgräns för övergång till andra gränssnitt.

Se [Anslutningsfält](/configuration/shared/dial/#network_strategy), [Regelåtgärd](/configuration/route/rule_action/#network_strategy) och [Routning](/configuration/route/#default_network_strategy).

**7**:

Se [DNS](/configuration/dns/#cache_capacity).

**8**:

Se [Regelåtgärd](/configuration/route/rule_action/#override_address) och [Migrera fält för åsidosättning av destination till routningsalternativ](/migration/#migrera-fält-för-åsidosättande-av-mål-till-routningsalternativ-migrate-destination-override-fields-to-route-options).

**9**:

Den nya WireGuard-slutpunkten kombinerar funktioner för inkommande och utgående anslutningar. Den tidigare utgående anslutningstypen tas bort i sing-box 1.13.0.

Se [Slutpunkt](/configuration/endpoint/), [WireGuard-slutpunkt](/configuration/endpoint/wireguard/) och [Migrera fält för utgående WireGuard-anslutningar till routningsalternativ](/migration/#migrera-wireguard-outbound-till-slutpunkt-migrate-wireguard-outbound-to-endpoint).

**10**:

För utgående WireGuard-anslutningar och WireGuard-slutpunkter aktiveras GSO automatiskt när det är tillgängligt. Se [WireGuard-utgående](/configuration/outbound/wireguard/#gso).

För TUN har GSO tagits bort. Se [Föråldrade funktioner](/deprecated/#gso-alternativet-i-tun-gso-option-in-tun).

**11**:

Se [Regelåtgärd](/configuration/route/rule_action/#udp_timeout).

**12**:

Se [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Se [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

När `up_mbps` och `down_mbps` är angivna hindrar `ignore_client_bandwidth` i stället klienter från att använda BBR för överbelastningskontroll.

### 1.10.7

* Buggfixar och förbättringar

#### 1.11.0-beta.20

* Ändra hur `ignore_client_bandwidth` fungerar i Hysteria2 **1**
* Buggfixar och förbättringar

**1**:

När `up_mbps` och `down_mbps` är angivna hindrar `ignore_client_bandwidth` i stället klienter från att använda BBR för överbelastningskontroll.

Se [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Lägg till stöd för portbyten i Hysteria2 **1**
* Buggfixar och förbättringar

**1**:

Se [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Tillåt att adressuppsättningar för inkludering och undantag läggs till i rutter **1**
* Buggfixar och förbättringar

**1**:

När `auto_redirect` inte är aktiverat läggs `route[_exclude]_address_set` till direkt i TUN-rutterna (motsvarar `route[_exclude]_address`).

Observera att funktionen **inte fungerar i den grafiska Android-klienten** eftersom VpnService i Android inte kan hantera ett stort antal rutter (DeadSystemException). Den fungerar däremot i alla kommandoradsklienter och på Apple-plattformar.

Se [route_address_set](/configuration/inbound/tun/#route_address_set) och [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Lägg till kommandot `rule-set merge`
* Buggfixar och förbättringar

#### 1.11.0-beta.3

* Lägg till fler maskeringsalternativ för Hysteria2 **1**
* Buggfixar och förbättringar

**1**:

Se [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Uppdatera quic-go till v0.48.2
* Buggfixar och förbättringar

#### 1.11.0-alpha.22

* Lägg till ett routningsalternativ för tidsgränsen för UDP **1**
* Buggfixar och förbättringar

**1**:

Se [Regelåtgärd](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Lägg till stöd för UDP GSO för WireGuard
* Gör GSO adaptivt **1**

**1**:

För utgående WireGuard-anslutningar och WireGuard-slutpunkter aktiveras GSO automatiskt när det är tillgängligt. Se [WireGuard-utgående](/configuration/outbound/wireguard/#gso).

För TUN har GSO tagits bort. Se [Föråldrade funktioner](/deprecated/#gso-alternativet-i-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Uppgradera utgående WireGuard-anslutningar till en slutpunkt **1**
* Buggfixar och förbättringar

**1**:

Den nya WireGuard-slutpunkten kombinerar funktioner för inkommande och utgående anslutningar. Den tidigare utgående anslutningstypen tas bort i sing-box 1.13.0.

Se [Slutpunkt](/configuration/endpoint/), [WireGuard-slutpunkt](/configuration/endpoint/wireguard/) och [Migrera fält för utgående WireGuard-anslutningar till routningsalternativ](/migration/#migrera-wireguard-outbound-till-slutpunkt-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Lägg till varningar om föråldrade funktioner
* Åtgärda förmedling av WebSocket-anslutningar för inkommande anslutningar av typen HTTP och mixed
* Buggfixar och förbättringar

#### 1.11.0-alpha.18

* Buggfixar och förbättringar

#### 1.11.0-alpha.16

* Lägg till DNS-alternativet `cache_capacity` **1**
* Lägg till routningsalternativen `override_address` och `override_port` **2**
* Buggfixar och förbättringar

**1**:

Se [DNS](/configuration/dns/#cache_capacity).

**2**:

Se [Regelåtgärd](/configuration/route/rule_action/#override_address) och [Migrera fält för åsidosättning av destination till routningsalternativ](/migration/#migrera-fält-för-åsidosättande-av-mål-till-routningsalternativ-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Förbättra anslutning via flera nätverk **1**
* Buggfixar och förbättringar

**1**:

De nya alternativen gör att du kan anpassa nätverksstrategin efter behov.

Se [Anslutningsfält](/configuration/shared/dial/#network_strategy), [Regelåtgärd](/configuration/route/rule_action/#network_strategy) och [Routning](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Lägg till stöd för anslutning via flera nätverk **1**
* Buggfixar och förbättringar

**1**:

Liknar strategin i Surge.

Med de nya alternativen kan du ansluta via flera nätverksgränssnitt, prioritera eller enbart använda en viss typ av gränssnitt och ange en tidsgräns för övergång till andra gränssnitt.

Se [Anslutningsfält](/configuration/shared/dial/#network_strategy), [Regelåtgärd](/configuration/route/rule_action/#network_strategy) och [Routning](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Buggfixar och förbättringar

#### 1.11.0-alpha.12

* Integrera routningsalternativ i routningsåtgärder **1**
* Lägg till regelvillkoren `network_type`, `network_is_expensive` och `network_is_constrainted` **2**
* Buggfixar och förbättringar

**1**:

Routningsalternativ i DNS-routningsåtgärder betraktas inte längre som föråldrade. Se [DNS-routningsåtgärd](/configuration/dns/rule_action/).

Du kan nu också ange `udp_disable_domain_unmapping` och `udp_connect` i routningsåtgärden. Se [Routningsåtgärd](/configuration/route/rule_action/).

**2**:

I de grafiska klienterna kan du med nya routningsregelvillkor matcha nätverkstyp (Wi-Fi, mobilnät osv.), om nätverket är kostsamt och om läget för låg dataförbrukning är aktiverat.

Se [Routningsregel](/configuration/route/rule/), [DNS-routningsregel](/configuration/dns/rule/) och [Fristående regel](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Förbättra kompatibiliteten för TUN **1**
* Buggfixar och förbättringar

**1**:

När TUN-stacken `gvisor` används behöver anslutningen inte upprättas om den utgående anslutningen misslyckas, även om förfrågan godkändes vid routningen. Då skickas TCP RST som svar.

#### 1.11.0-alpha.7

* Introduktion av regelåtgärder **1**

**1**:

De nya regelåtgärderna ersätter äldre fält för inkommande anslutningar och särskilda fält för utgående anslutningar. De kan användas för förmatchning **2**.

Se [Regel](/configuration/route/rule/), [Regelåtgärd](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) och [DNS-regelåtgärd](/configuration/dns/rule_action/).

Se [Migrera äldre särskilda utgående anslutningar till regelåtgärder](/migration/#migrera-äldre-särskilda-outbounds-till-regelåtgärder-migrate-legacy-special-outbounds-to-rule-actions), [Migrera äldre fält för inkommande anslutningar till regelåtgärder](/migration/#migrera-äldre-inbound-fält-till-regelåtgärder-migrate-legacy-inbound-fields-to-rule-actions) och [Migrera äldre DNS-routningsalternativ till regelåtgärder](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) för migreringsanvisningar.

**2**:

Liknar förmatchningen i Surge.

Med de nya regelåtgärderna kan du avvisa anslutningar innan de upprättas genom att svara med TCP RST för TCP-anslutningar eller ICMP Port Unreachable för UDP-paket. Det förbättrar kompatibiliteten för TUN.

Se [Regelåtgärd](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Uppdatera quic-go till v0.48.1
* Ange rätt gateway för TUN
* Buggfixar och förbättringar

#### 1.11.0-alpha.2

* Lägg till varningar när föråldrade funktioner används
* Buggfixar och förbättringar

#### 1.11.0-alpha.1

* Uppdatera quic-go till v0.48.0
* Buggfixar och förbättringar

### 1.10.1

* Buggfixar och förbättringar

### 1.10.0

Viktiga ändringar sedan 1.9

* Introduktion av automatisk omdirigering **1**
* Lägg till stöd för AdGuard DNS Filter **2**
* Slå ihop adressfälten för TUN **3**
* Lägg till anpassningsalternativ för `auto-route` och `auto-redirect` **4**
* Ta bort stödet för go1.18 och go1.19 **5**
* Tillåt avslutande kommatecken i JSON-konfigurationen
* Förbättra protokollidentifieringen **6**
* Lägg till den nya typen `inline` för regeluppsättningar **7**
* Lägg till alternativ för åtkomstkontroll i Clash API **8**
* Lägg till DNS-regelvillkoret `rule_set_ip_cidr_accept_empty` för adressfiltrering **9**
* Lägg till stöd för automatisk omladdning av lokala regeluppsättningar
* Uppdatera användningen av fsnotify **10**
* Lägg till stöd för IP-adresser i kommandot `rule-set match`
* Lägg till kommandot `rule-set decompile`
* Lägg till regelvillkoret `process_path_regex`
* Uppdatera uTLS till v1.6.7 **11**
* Optimera minnesanvändningen för regeluppsättningar **12**

**1**:

Med den nya funktionen för automatisk omdirigering kan TUN konfigurera omdirigering av anslutningar automatiskt för att förbättra proxyns prestanda.

När automatisk omdirigering är aktiverad kan de nya alternativen för ruttadressuppsättningar automatiskt lägga in CIDR-regler för destinationsadresser från en angiven regeluppsättning i brandväggen.

Beroende på inställningarna går antingen de angivna eller de övriga destinationerna förbi rutterna för sing-box för att förbättra prestandan. På så sätt kan exempelvis routern fortsätta att avlasta direkttrafik till hårdvaran.

Se [TUN](/configuration/inbound/tun).

**2**:

Med den nya funktionen kan du använda listor för AdGuard DNS Filter i sing-box utan AdGuard Home.

Se [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Se [Migrering](/migration/#tun-adressfält-har-slagits-samman-tun-address-fields-are-merged).

**4**:

Se [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) och [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

På grund av svårigheter med underhållet krävs minst Go 1.20 för att kompilera sing-box 1.10.0.

**6**:

Protokollidentifiering har lagts till för BitTorrent, DTLS, RDP och SSH.

QUIC-identifieringen kan nu extrahera servernamnet korrekt från Chromium-förfrågningar och känna igen vanliga QUIC-klienter som Chromium, Safari, Firefox och quic-go (inklusive uquic som utger sig för att vara Chrome).

**7**:

Med den nya typen inline för [regeluppsättningar](/configuration/rule-set/), som också blir standard, kan du skriva fristående regler direkt utan att skapa en separat fil för regeluppsättningen.

**8**:

Med de nya alternativen för åtkomstkontroll kan du ge Clash-paneler i det lokala nätverket åtkomst till Clash API. Du kan också begränsa åtkomsten till vissa webbplatser i stället för att tillåta alla.

Se [Clash API](/configuration/experimental/clash-api/).

**9**:

Se [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box använder nu fsnotify korrekt och fortsätter att bevaka målfilen även om den tas bort eller återskapas genom ett namnbyte (t.ex. med `mv`).

Detta gäller alla sökvägsalternativ med stöd för omladdning, inklusive `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` och `rule_set.path`.

**11**:

Vissa äldre Chrome-fingeravtryck har tagits bort. I stället används chrome. Se [uTLS](/configuration/shared/tls#utls).

**12**:

Se [Källformat](/configuration/rule-set/source-format/#version).

### 1.9.7

* Buggfixar och förbättringar

#### 1.10.0-beta.11

* Uppdatera uTLS till v1.6.7 **1**

**1**:

Vissa äldre Chrome-fingeravtryck har tagits bort. I stället används chrome. Se [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Lägg till regelvillkoret `process_path_regex`
* Buggfixar och förbättringar

_De fristående versionerna av sing-box för macOS (>=1.9.5/<1.10.0-beta.11) startar nu inte och visar inget felmeddelande. För att de ska starta måste du manuellt ge systemtillägget behörigheten **Full skivåtkomst**. Det beror troligen på en ändring i Apples säkerhetspolicy. I kommande versioner kommer vi att uppmärksamma användarna på detta._

### 1.9.6

* Buggfixar och förbättringar

### 1.9.5

* Uppdatera quic-go till v0.47.0
* Åtgärda utebliven domännamnsupplösning vid direktanslutning
* Åtgärda att inget fel returnerades vid hämtning av en tom DNS-cache
* Åtgärda byggfel med go1.23
* Åtgärda protokollidentifiering för strömmar
* Åtgärda felaktig omdirigering i clash-api
* Åtgärda en läcka i händelsekanalen för WireGuard
* Åtgärda att cachelagrade anslutningar ignorerade tidsgränser för läsning
* Åtgärda att ett frånkopplat nätverksgränssnitt valdes som standard i Windows
* Uppdatera paketidentifierare för klienter på Apple-plattformar **1**

**1**:

Se [Migrering](/migration/#uppdateringar-av-paket-id-i-klienter-för-apple-plattformar-bundle-identifier-updates-in-apple-platform-clients).

Vi arbetar fortfarande med att få tillbaka alla sing-box-appar på App Store och räknar med att bli klara inom en vecka. SFI finns redan på App Store och övriga appar på TestFlight.

#### 1.10.0-beta.8

* Buggfixar och förbättringar

_Med hjälp av en person på nätet arbetar vi på att få tillbaka sing-box-apparna på App Store. Vi räknar med att bli klara inom en månad. Apparna finns redan på TestFlight._

#### 1.10.0-beta.7

* Uppdatera quic-go till v0.47.0
* Buggfixar och förbättringar

#### 1.10.0-beta.6

* Lägg till protokollidentifiering för RDP
* Buggfixar och förbättringar

#### 1.10.0-beta.5

* Lägg till stöd för PNA i [Clash API](/configuration/experimental/clash-api/)
* Buggfixar och förbättringar

#### 1.10.0-beta.3

* Lägg till protokollidentifiering för SSH
* Buggfixar och förbättringar

#### 1.10.0-beta.2

* Bygg med go1.23
* Buggfixar och förbättringar

### 1.9.4

* Uppdatera quic-go till v0.46.0
* Uppdatera BBR-kontrollen av överbelastning i Hysteria2
* Filtrera ipv4hint och ipv6hint i HTTPS-poster enligt domänstrategin
* Åtgärda en krasch vid användning av processregler på Android
* Åtgärda att adressfilterregler godtog förfrågningar som inte gällde IP-adresser
* Åtgärda UDP-servern för inkommande Shadowsocks AEAD-anslutningar med flera användare
* Åtgärda standardvärdet för nästa protokoll i V2Ray-transporten över QUIC
* Åtgärda standardvärdet för slutporten i inställningar för portintervall
* Åtgärda återställning av V2Ray-transporter
* Åtgärda ett panikfel som uppstod när regeluppsättningar genererade dubbla nycklar för `domain_suffix`
* Åtgärda en läcka av UDP-anslutningar vid protokollidentifiering
* Buggfixar och förbättringar

_På grund av problem med vårt Apple-utvecklarkonto går det för närvarande inte att hämta eller uppdatera sing-box-apparna på Apple-plattformar. [Kontakta oss](mailto:contact@sagernet.org) gärna om ditt företag eller din organisation vill hjälpa oss att komma tillbaka till App Store._

#### 1.10.0-alpha.29

* Uppdatera quic-go till v0.46.0
* Buggfixar och förbättringar

#### 1.10.0-alpha.25

* Lägg till stöd för AdGuard DNS Filter **1**

**1**:

Med den nya funktionen kan du använda listor för AdGuard DNS Filter i sing-box utan AdGuard Home.

Se [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Lägg till stöd för Chromium i QUIC-identifieringen
* Lägg till stöd för identifiering av klienttyp i QUIC-identifieringen **1**
* Buggfixar och förbättringar

**1**:

QUIC-identifieringen kan nu extrahera servernamnet korrekt från Chromium-förfrågningar och känna igen vanliga QUIC-klienter som Chromium, Safari, Firefox och quic-go (inklusive uquic som utger sig för att vara Chrome).

Se [Protokollidentifiering](/configuration/route/sniff/) och [Routningsregel](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimera minnesanvändningen för regeluppsättningar **1**
* Buggfixar och förbättringar

**1**:

Se [Källformat](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Lägg till protokollidentifiering för DTLS
* Buggfixar och förbättringar

#### 1.10.0-alpha.19

* Lägg till kommandot `rule-set decompile`
* Lägg till stöd för IP-adresser i kommandot `rule-set match`
* Buggfixar och förbättringar

#### 1.10.0-alpha.18

* Lägg till den nya typen `inline` för regeluppsättningar **1**
* Lägg till stöd för automatisk omladdning av lokala regeluppsättningar
* Uppdatera användningen av fsnotify **2**
* Buggfixar och förbättringar

**1**:

Med den nya typen inline för [regeluppsättningar](/configuration/rule-set/), som också blir standard, kan du skriva fristående regler direkt utan att skapa en separat fil för regeluppsättningen.

**2**:

sing-box använder nu fsnotify korrekt och fortsätter att bevaka målfilen även om den tas bort eller återskapas genom ett namnbyte (t.ex. med `mv`).

Detta gäller alla sökvägsalternativ med stöd för omladdning, inklusive `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` och `rule_set.path`.

#### 1.10.0-alpha.17

* Några kaotiska ändringar **1**
* Regelvillkoren `rule_set_ipcidr_match_source` har bytt namn **2**
* Lägg till DNS-regelvillkoret `rule_set_ip_cidr_accept_empty` för adressfiltrering **3**
* Uppdatera quic-go till v0.45.1
* Buggfixar och förbättringar

**1**:

Något kan ha gått sönder. Rapportera gärna alla problem du stöter på i den här versionen.

**2**:

Villkoret `rule_set_ipcidr_match_source` i routnings- och DNS-regler har bytt namn till `rule_set_ip_cidr_match_source`. Det gamla namnet tas bort i sing-box 1.11.0.

**3**:

Se [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Lägg till anpassningsalternativ för `auto-route` och `auto-redirect` **1**
* Buggfixar och förbättringar

**1**:

Se [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) och [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Slå ihop adressfälten för TUN **1**
* Lägg till stöd för ruttadressuppsättningar vid automatisk omdirigering **2**

**1**:

Se [Migrering](/migration/#tun-adressfält-har-slagits-samman-tun-address-fields-are-merged).

**2**:

Med den nya funktionen kan du automatiskt lägga in CIDR-regler för destinationsadresser från de angivna regeluppsättningarna i brandväggen.

Beroende på inställningarna går antingen de angivna eller de övriga destinationerna förbi rutterna för sing-box för att förbättra prestandan. På så sätt kan exempelvis routern fortsätta att avlasta direkttrafik till hårdvaran.

Se [route_address_set](/configuration/inbound/tun/#route_address_set) och [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Åtgärda felaktig konfiguration av forward-kedjan i nftables vid automatisk omdirigering
* Buggfixar och förbättringar

### 1.9.3

* Buggfixar och förbättringar

#### 1.10.0-alpha.10

* Buggfixar och förbättringar

### 1.9.2

* Buggfixar och förbättringar

#### 1.10.0-alpha.8

* Ta bort stödet för go1.18 och go1.19 **1**
* Uppdatera quic-go till v0.45.0
* Uppdatera BBR-kontrollen av överbelastning i Hysteria2
* Buggfixar och förbättringar

**1**:

På grund av svårigheter med underhållet krävs minst Go 1.20 för att kompilera sing-box 1.10.0.

### 1.9.1

* Buggfixar och förbättringar

#### 1.10.0-alpha.7

* Buggfixar och förbättringar

#### 1.10.0-alpha.5

* Förbättra automatisk omdirigering **1**

**1**:

Stöd för nftables och DNS-kapning har lagts till.

Inkommande TUN-anslutningar med `auto_route` och `auto_redirect` fungerar nu som väntat på routrar **utan manuella åtgärder**.

#### 1.10.0-alpha.4

* Åtgärda automatisk omdirigering **1**
* Förbättra automatisk routning på Linux **2**

**1**:

Inkommande TUN-anslutningar med `auto_route` och `auto_redirect` fungerar nu som väntat på routrar.

**2**:

Inkommande TUN-anslutningar med `auto_route` och `strict_route` fungerar nu som väntat på routrar och servrar, men du behöver uppdatera hur du använder [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Flytta automatisk omdirigering till TUN **1**
* Buggfixar och förbättringar

**1**:

Stöd för Linux har lagts till.

Se [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Tillåt avslutande kommatecken i JSON-konfigurationen
* Lägg till enkel automatisk omdirigering för Android **1**
* Lägg till protokollidentifiering för BitTorrent **2**

**1**:

Du kan använda inkommande anslutningar av typen redirect i Android-klienten för sing-box. Omdirigering av TCP-trafik över IPv4 konfigureras automatiskt via su.

Det kanske lindrar symtomen hos vissa personer med tvångssyndrom som tror att omdirigering sparar mycket ström jämfört med systemets HTTP-proxy.

Se [Omdirigering](/configuration/inbound/redirect/).

**2**:

Se [Protokollidentifiering](/configuration/route/sniff/).

### 1.9.0

* Buggfixar och förbättringar

Viktiga ändringar sedan 1.8

* Ändra hur `domain_suffix` fungerar **1**
* Uppdatera formatet för `process_path` i Windows **2**
* Lägg till villkor för adressfiltrering i DNS-regler **3**
* Lägg till stöd för DNS-alternativen för `client-subnet` **4**
* Lägg till stöd för cachelagring av avvisade DNS-svar **5**
* Lägg till alternativen `bypass_domain` och `search_domain` för plattformens HTTP-proxy **6**
* Lägg till villkoret `rule_set_ipcidr_match_source` som saknades i DNS-regler **7**
* Hantera energihändelser i Windows
* Inaktivera alltid cachelagring för DNS-transporten fake-ip när `dns.independent_cache` är inaktiverat
* Förbättra hanteringen av trunkerade DNS-svar
* Uppdatera Hysteria-protokollet
* Uppdatera quic-go till v0.43.1
* Uppdatera gVisor till 20240422.0
* Begränsa effekterna av TunnelVision-attacker **8**

**1**:

Se [Migrering](/migration/#uppdaterat-beteende-för-domain_suffix-domain_suffix-behavior-update).

**2**:

Se [Migrering](/migration/#formatuppdatering-för-process_path-på-windows-process_path-format-update-on-windows).

**3**:

Med den nya DNS-funktionen kan du låta kinesiska webbplatser gå förbi proxyn med större precision via **DNS-läckor**. Använd inte okrypterad lokal DNS med den här metoden.

Se [Äldre adressfilterfält](/configuration/dns/rule#äldre-adressfilterfält-legacy-address-filter-fields).

[Klientexemplet](/manual/proxy/client#trafikförbigång-för-kinesiska-användare-traffic-bypass-usage-for-chinese-users) har uppdaterats.

**4**:

Se [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) och [DNS-regler](/configuration/dns/rule).

Eftersom den nya funktionen gör att DNS-förfrågningar inte längre läcker i det fall som beskrivs i `alpha.1` har [klientexemplet](/manual/proxy/client#trafikförbigång-för-kinesiska-användare-traffic-bypass-usage-for-chinese-users) uppdaterats.

**5**:

Med den nya funktionen kan du cachelagra resultaten av kontroller med [äldre adressfilterfält](/configuration/dns/rule/#äldre-adressfilterfält-legacy-address-filter-fields) tills giltighetstiden går ut.

**6**:

Se inkommande anslutningar av typen [TUN](/configuration/inbound/tun).

**7**:

Se [DNS-regel](/configuration/dns/rule/).

**8**:

Se [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Buggfixar och förbättringar

#### 1.9.0-rc.20

* Prioritera `*_route_address` vid automatisk routning på Linux
* Åtgärda `*_route_address` vid automatisk routning på Darwin

#### 1.8.14

* Åtgärda ett panikfel i Hysteria2
* Buggfixar och förbättringar

#### 1.9.0-rc.18

* Lägg till stöd för anpassade prefix i alternativen för EDNS0-klientundernät
* Åtgärda en krasch i Hysteria2
* Åtgärda skadade data i `store_rdrc`
* Uppdatera quic-go till v0.43.1
* Buggfixar och förbättringar

#### 1.9.0-rc.16

* Begränsa effekterna av TunnelVision-attacker **1**
* Buggfixar och förbättringar

**1**:

Se [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Buggfixar och förbättringar

#### 1.8.13

* Åtgärda mappningen för fake-ip
* Buggfixar och förbättringar

#### 1.9.0-rc.14

* Buggfixar och förbättringar

#### 1.9.0-rc.13

* Uppdatera Hysteria-protokollet
* Uppdatera quic-go till v0.43.0
* Uppdatera gVisor till 20240422.0
* Buggfixar och förbättringar

#### 1.8.12

* Vi har nu officiella paketförråd för APT och DNF **1**
* Åtgärda MTU för paket i QUIC-baserade protokoll
* Buggfixar och förbättringar

**1**:

Både stabila versioner och betaversioner ingår. Se <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Buggfixar och förbättringar

#### 1.8.11

* Buggfixar och förbättringar

#### 1.8.10

* Buggfixar och förbättringar

#### 1.9.0-beta.17

* Uppdatera `quic-go` till v0.42.0
* Buggfixar och förbättringar

#### 1.9.0-beta.16

* Buggfixar och förbättringar

_Apple har tillfälligt blockerat vår distribution via TestFlight, möjligen på grund av för många betaversioner. Just nu går det inte att gå med i testet eller installera eller uppdatera betaversionen av sing-box-appen. Vi ber om tålamod medan ärendet behandlas._

#### 1.9.0-beta.14

* Uppdatera gVisor till 20240212.0-65-g71212d503
* Buggfixar och förbättringar

#### 1.8.9

* Buggfixar och förbättringar

#### 1.8.8

* Buggfixar och förbättringar

#### 1.9.0-beta.7

* Buggfixar och förbättringar

#### 1.9.0-beta.6

* Åtgärda villkor för adressfiltrering i DNS-regler **1**
* Åtgärda att utgående DNS-anslutningar svarade med felaktiga data
* Buggfixar och förbättringar

**1**:

Ett fel som gjorde att en DNS-regel för adressfiltrering ibland avvisades felaktigt har åtgärdats. Om du har aktiverat `store_rdrc` för att spara resultaten kan det vara bra att rensa cachefilen.

#### 1.8.7

* Buggfixar och förbättringar

#### 1.9.0-alpha.15

* Buggfixar och förbättringar

#### 1.9.0-alpha.14

* Förbättra hanteringen av trunkerade DNS-svar
* Buggfixar och förbättringar

#### 1.9.0-alpha.13

* Buggfixar och förbättringar

#### 1.8.6

* Buggfixar och förbättringar

#### 1.9.0-alpha.12

* Hantera energihändelser i Windows
* Inaktivera alltid cachelagring för DNS-transporten fake-ip när `dns.independent_cache` är inaktiverat
* Buggfixar och förbättringar

#### 1.9.0-alpha.11

* Lägg till villkoret `rule_set_ipcidr_match_source` som saknades i DNS-regler **1**
* Buggfixar och förbättringar

**1**:

Se [DNS-regel](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Lägg till alternativen `bypass_domain` och `search_domain` för plattformens HTTP-proxy **1**
* Buggfixar och förbättringar

**1**:

Se inkommande anslutningar av typen [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Lägg till stöd för cachelagring av avvisade DNS-svar **1**
* Buggfixar och förbättringar

**1**:

Med den nya funktionen kan du cachelagra resultaten av kontroller med [äldre adressfilterfält](/configuration/dns/rule/#äldre-adressfilterfält-legacy-address-filter-fields) tills giltighetstiden går ut.

#### 1.9.0-alpha.7

* Uppdatera gVisor till 20240206.0
* Buggfixar och förbättringar

#### 1.9.0-alpha.6

* Buggfixar och förbättringar

#### 1.9.0-alpha.3

* Uppdatera `quic-go` till v0.41.0
* Buggfixar och förbättringar

#### 1.9.0-alpha.2

* Lägg till stöd för DNS-alternativen för `client-subnet` **1**
* Buggfixar och förbättringar

**1**:

Se [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) och [DNS-regler](/configuration/dns/rule).

Eftersom den nya funktionen gör att DNS-förfrågningar inte längre läcker i det fall som beskrivs i `alpha.1` har [klientexemplet](/manual/proxy/client#trafikförbigång-för-kinesiska-användare-traffic-bypass-usage-for-chinese-users) uppdaterats.

#### 1.9.0-alpha.1

* Ändra hur `domain_suffix` fungerar **1**
* Uppdatera formatet för `process_path` i Windows **2**
* Lägg till villkor för adressfiltrering i DNS-regler **3**

**1**:

Se [Migrering](/migration/#uppdaterat-beteende-för-domain_suffix-domain_suffix-behavior-update).

**2**:

Se [Migrering](/migration/#formatuppdatering-för-process_path-på-windows-process_path-format-update-on-windows).

**3**:

Med den nya DNS-funktionen kan du låta kinesiska webbplatser gå förbi proxyn med större precision via **DNS-läckor**. Använd inte okrypterad lokal DNS med den här metoden.

Se [Äldre adressfilterfält](/configuration/dns/rule#äldre-adressfilterfält-legacy-address-filter-fields).

[Klientexemplet](/manual/proxy/client#trafikförbigång-för-kinesiska-användare-traffic-bypass-usage-for-chinese-users) har uppdaterats.

#### 1.8.5

* Buggfixar och förbättringar

#### 1.8.4

* Buggfixar och förbättringar

#### 1.8.2

* Buggfixar och förbättringar

#### 1.8.1

* Buggfixar och förbättringar

### 1.8.0

* Buggfixar och förbättringar

Viktiga ändringar sedan 1.7

* Flytta cachefilen från Clash API till separata inställningar **1**
* Introduktion av [regeluppsättningar](/configuration/rule-set/) **2**
* Lägg till kommandona `sing-box geoip`, `sing-box geosite` och `sing-box rule-set` **3**
* Tillåt nästlade logiska regler **4**
* Gör reglerna `source_ip_is_private` och `ip_is_private` oberoende av varandra **5**
* Lägg till sammanhang i felmeddelanden vid JSON-avkodning **6**
* Avvisa interna förfrågningar om fake-ip **7**
* Lägg till stöd för GSO för TUN och WireGuards systemgränssnitt **8**
* Lägg till `idle_timeout` för utgående anslutningar av typen URLTest **9**
* Lägg till enkel identifiering av anslutningsslingor
* Optimera minnesanvändningen för inaktiva anslutningar
* Uppdatera uTLS till 1.5.4 **10**
* Uppdatera beroenden **11**

**1**:

Se [Cachefil](/configuration/experimental/cache-file/) och [Migrering](/migration/#migrera-cachefil-från-clash-api-till-fristående-alternativ-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

En regeluppsättning är en fristående samling regler som kan kompileras till en binärfil för bättre prestanda. Jämfört med de äldre GeoIP- och Geosite-resurserna kan regeluppsättningar innehålla fler typer av regler, läsas in snabbare, använda mindre minne och uppdateras automatiskt.

Se [Routning#rule_set](/configuration/route/#rule_set), [Routningsregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regeluppsättning](/configuration/rule-set/), [Källformat](/configuration/rule-set/source-format/) och [Fristående regel](/configuration/rule-set/headless-rule/).

För migrering av GEO-resurser, se [Migrera GeoIP till regeluppsättningar](/migration/#migrera-geoip-till-regeluppsättningar-migrate-geoip-to-rule-sets) och [Migrera Geosite till regeluppsättningar](/migration/#migrera-geosite-till-regeluppsättningar-migrate-geosite-to-rule-sets).

**3**:

Med de nya kommandona kan du hantera GeoIP, Geosite och regeluppsättningar samt migrera GEO-resurser till regeluppsättningar.

**4**:

Logiska regler kan nu nästlas i andra logiska regler i routningsregler, DNS-regler och den nya fristående regeltypen.

**5**:

Landet `private` har aldrig funnits i GeoIP. Funktionen var i själva verket inbyggd i V2Ray. Eftersom GeoIP är föråldrat har vi gjort regeln fristående. Se [Migrering](/migration/#migrera-geoip-till-regeluppsättningar-migrate-geoip-to-rule-sets).

**6**:

Felmeddelanden vid tolkning av JSON innehåller nu sökvägen till den aktuella nyckeln. Detta gäller endast vid kompilering med Go 1.21 eller senare.

**7**:

Alla interna DNS-förfrågningar hoppar nu över DNS-regler där `server` är av typen `fakeip`. Standardservern för DNS kan inte längre vara av typen `fakeip`.

Ändringen är avsedd att förhindra felaktig användning och kräver normalt ingen åtgärd.

**8**:

Se inkommande anslutningar via [TUN](/configuration/inbound/tun/) och utgående anslutningar via [WireGuard](/configuration/outbound/wireguard/).

**9**:

När URLTest har varit inaktivt en viss tid pausas de schemalagda mätningarna av svarstiden.

**10**:

Några nya [fingeravtryck](/configuration/shared/tls#utls) har lagts till. Från och med den här versionen kräver uTLS dessutom minst Go 1.20.

**11**:

Uppdatera `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` och `wireguard-go` till de senaste versionerna, `quic-go` till `0.40.1` och `gvisor` till `20231204.0`

#### 1.8.0-rc.11

* Buggfixar och förbättringar

#### 1.7.8

* Buggfixar och förbättringar

#### 1.8.0-rc.10

* Buggfixar och förbättringar

#### 1.7.7

* Åtgärda valideringen av `path` för V2Ray-transporter **1**
* Buggfixar och förbättringar

**1**:

Se [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Buggfixar och förbättringar

#### 1.8.0-rc.3

* Åtgärda valideringen av `path` för V2Ray-transporter **1**
* Buggfixar och förbättringar

**1**:

Se [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Buggfixar och förbättringar

#### 1.8.0-rc.1

* Buggfixar och förbättringar

#### 1.8.0-beta.9

* Lägg till enkel identifiering av anslutningsslingor
* Buggfixar och förbättringar

#### 1.7.5

* Buggfixar och förbättringar

#### 1.8.0-alpha.17

* Lägg till stöd för GSO för TUN och WireGuards systemgränssnitt **1**
* Uppdatera uTLS till 1.5.4 **2**
* Uppdatera beroenden **3**
* Buggfixar och förbättringar

**1**:

Se inkommande anslutningar via [TUN](/configuration/inbound/tun/) och utgående anslutningar via [WireGuard](/configuration/outbound/wireguard/).

**2**:

Några nya [fingeravtryck](/configuration/shared/tls#utls) har lagts till. Från och med den här versionen kräver uTLS dessutom minst Go 1.20.

**3**:

Uppdatera `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` och `wireguard-go` till de senaste versionerna och `gvisor` till `20231204.0`

Det här kan få något att sluta fungera. Lycka till!

#### 1.7.4

* Buggfixar och förbättringar

_På grund av den långa väntetiden släpper vi den här versionen utan att invänta godkännande från Apples App Store. Uppdateringar för Apple-plattformar blir därför försenade._

#### 1.8.0-alpha.16

* Buggfixar och förbättringar

#### 1.8.0-alpha.15

* Några kaotiska ändringar **1**
* Buggfixar och förbättringar

**1**:

Ändringen är avsedd att optimera minnesanvändningen för inaktiva anslutningar och kan påverka följande protokoll.

| Protokoll | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-proxyserver | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexering | ✗ | ✓ |
| Vanlig TLS (Trojan/VLESS utan extra underprotokoll) | ✓ | /                |
| Övriga protokoll | ✗ | ✗ |

Samtidigt kan allt som redan finns ha gått sönder. Rapportera gärna alla problem du stöter på i den här versionen.

#### 1.8.0-alpha.13

* Buggfixar och förbättringar

#### 1.8.0-alpha.10

* Lägg till `idle_timeout` för utgående anslutningar av typen URLTest **1**
* Buggfixar och förbättringar

**1**:

När URLTest har varit inaktivt en viss tid pausas de schemalagda mätningarna av svarstiden.

#### 1.7.2

* Buggfixar och förbättringar

#### 1.8.0-alpha.8

* Lägg till sammanhang i felmeddelanden vid JSON-avkodning **1**
* Avvisa interna förfrågningar om fake-ip **2**
* Buggfixar och förbättringar

**1**:

Felmeddelanden vid tolkning av JSON innehåller nu sökvägen till den aktuella nyckeln. Detta gäller endast vid kompilering med Go 1.21 eller senare.

**2**:

Alla interna DNS-förfrågningar hoppar nu över DNS-regler där `server` är av typen `fakeip`. Standardservern för DNS kan inte längre vara av typen `fakeip`.

Ändringen är avsedd att förhindra felaktig användning och kräver normalt ingen åtgärd.

#### 1.8.0-alpha.7

* Buggfixar och förbättringar

#### 1.7.1

* Buggfixar och förbättringar

#### 1.8.0-alpha.6

* Åtgärda matchningslogiken för regeluppsättningar **1**
* Buggfixar och förbättringar

**1**:

Reglerna i villkoret `rule_set` kan nu logiskt betraktas som en del av den regel som använder regeluppsättningarna, i stället för att strikt följa OCH-logik.

#### 1.8.0-alpha.5

* Initiera regeluppsättningar parallellt
* Gör reglerna `source_ip_is_private` och `ip_is_private` oberoende av varandra **1**

**1**:

Landet `private` har aldrig funnits i GeoIP. Funktionen var i själva verket inbyggd i V2Ray. Eftersom GeoIP är föråldrat har vi gjort regeln fristående. Se [Migrering](/migration/#migrera-geoip-till-regeluppsättningar-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Flytta cachefilen från Clash API till separata inställningar **1**
* Introduktion av [regeluppsättningar](/configuration/rule-set/) **2**
* Lägg till kommandona `sing-box geoip`, `sing-box geosite` och `sing-box rule-set` **3**
* Tillåt nästlade logiska regler **4**

**1**:

Se [Cachefil](/configuration/experimental/cache-file/) och [Migrering](/migration/#migrera-cachefil-från-clash-api-till-fristående-alternativ-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

En regeluppsättning är en fristående samling regler som kan kompileras till en binärfil för bättre prestanda. Jämfört med de äldre GeoIP- och Geosite-resurserna kan regeluppsättningar innehålla fler typer av regler, läsas in snabbare, använda mindre minne och uppdateras automatiskt.

Se [Routning#rule_set](/configuration/route/#rule_set), [Routningsregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regeluppsättning](/configuration/rule-set/), [Källformat](/configuration/rule-set/source-format/) och [Fristående regel](/configuration/rule-set/headless-rule/).

För migrering av GEO-resurser, se [Migrera GeoIP till regeluppsättningar](/migration/#migrera-geoip-till-regeluppsättningar-migrate-geoip-to-rule-sets) och [Migrera Geosite till regeluppsättningar](/migration/#migrera-geosite-till-regeluppsättningar-migrate-geosite-to-rule-sets).

**3**:

Med de nya kommandona kan du hantera GeoIP, Geosite och regeluppsättningar samt migrera GEO-resurser till regeluppsättningar.

**4**:

Logiska regler kan nu nästlas i andra logiska regler i routningsregler, DNS-regler och den nya fristående regeltypen.

### 1.7.0

* Buggfixar och förbättringar

Viktiga ändringar sedan 1.6

* Lägg till [stöd för att undanta rutter](/configuration/inbound/tun/) för inkommande TUN-anslutningar
* Lägg till [lyssningsalternativet](/configuration/shared/listen/) `udp_disable_domain_unmapping` för inkommande anslutningar **1**
* Lägg till stöd för [V2Ray-transporten HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Flytta servrarna för multiplexering och UoT till den inkommande sidan **3**
* Lägg till stöd för TCP Brutal vid multiplexering **4**
* Lägg till routnings- och DNS-regler för `wifi_ssid` och `wifi_bssid` **5**
* Uppdatera quic-go till v0.40.0
* Uppdatera gVisor till 20231113.0

**1**:

Om alternativet är aktiverat besvaras UDP-proxyförfrågningar som är adresserade till en domän med den ursprungliga paketadressen i stället för den mappade domänen.

Alternativet ger kompatibilitet med klienter som inte kan ta emot UDP-paket med domänadresser, t.ex. Surge.

**2**:

Infördes i V2Ray 5.10.0.

Den nya transporten HTTPUpgrade ger bättre prestanda än WebSocket och lämpar sig bättre för missbruk av CDN-tjänster.

**3**:

Från och med 1.7.0 är multiplexering inte längre aktiverad som standard. Du måste aktivera den uttryckligen i inställningarna för inkommande anslutningar.

**4**

Hysterias algoritm Brutal för överbelastningskontroll i TCP. En kärnmodul måste installeras på Linux-servern. Mer information finns i [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Stöds endast i grafiska klienter på Android och Apple-plattformar.

#### 1.7.0-rc.3

* Buggfixar och förbättringar

#### 1.6.7

* Lägg till en knapp för att avinstallera systemtillägget i den fristående grafiska klienten för macOS
* Åtgärda att användarkontext för UDP saknades vid inkommande TUIC- och Hysteria2-anslutningar
* Buggfixar och förbättringar

#### 1.7.0-rc.2

* Åtgärda att användarkontext för UDP saknades vid inkommande TUIC- och Hysteria2-anslutningar
* Lägg till en knapp för att avinstallera systemtillägget i den fristående grafiska klienten för macOS

#### 1.6.6

* Buggfixar och förbättringar

#### 1.7.0-rc.1

* Buggfixar och förbättringar

#### 1.7.0-beta.5

* Uppdatera gVisor till 20231113.0
* Buggfixar och förbättringar

#### 1.7.0-beta.4

* Lägg till routnings- och DNS-regler för `wifi_ssid` och `wifi_bssid` **1**
* Buggfixar och förbättringar

**1**:

Stöds endast i grafiska klienter på Android och Apple-plattformar.

#### 1.7.0-beta.3

* Åtgärda att TTL-värdet noll återställdes felaktigt
* Buggfixar och förbättringar

#### 1.6.5

* Åtgärda en krasch när autentiseringen av inkommande TUIC-anslutningar misslyckades
* Buggfixar och förbättringar

#### 1.7.0-beta.2

* Åtgärda en krasch när autentiseringen av inkommande TUIC-anslutningar misslyckades
* Uppdatera quic-go till v0.40.0
* Buggfixar och förbättringar

#### 1.6.4

* Buggfixar och förbättringar

#### 1.7.0-beta.1

* Buggfixar och förbättringar

#### 1.6.3

* Åtgärda automatisk profiluppdatering på iOS och Android
* Buggfixar och förbättringar

#### 1.7.0-alpha.11

* Åtgärda automatisk profiluppdatering på iOS och Android
* Buggfixar och förbättringar

#### 1.7.0-alpha.10

* Åtgärda att tcp-brutal inte fungerade med TLS
* Åtgärda att Android-klienten ibland inte stängdes
* Buggfixar och förbättringar

#### 1.6.2

* Buggfixar och förbättringar

#### 1.6.1

* Vår [Android-klient](/clients/android/) finns nu på Google Play ▶️
* Buggfixar och förbättringar

#### 1.7.0-alpha.6

* Buggfixar och förbättringar

#### 1.7.0-alpha.4

* Flytta servrarna för multiplexering och UoT till den inkommande sidan **1**
* Lägg till stöd för TCP Brutal vid multiplexering **2**

**1**:

Från och med 1.7.0 är multiplexering inte längre aktiverad som standard. Du måste aktivera den uttryckligen i inställningarna för inkommande anslutningar.

**2**

Hysterias algoritm Brutal för överbelastningskontroll i TCP. En kärnmodul måste installeras på Linux-servern. Mer information finns i [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Lägg till stöd för [V2Ray-transporten HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Buggfixar och förbättringar

**1**:

Infördes i V2Ray 5.10.0.

Den nya transporten HTTPUpgrade ger bättre prestanda än WebSocket och lämpar sig bättre för missbruk av CDN-tjänster.

### 1.6.0

* Buggfixar och förbättringar

Viktiga ändringar sedan 1.5

* Vår [klient för Apple tvOS](/clients/apple/) finns nu på App Store 🍎
* Uppdatera överbelastningskontrollen BBR för TUIC och Hysteria2 **1**
* Uppdatera överbelastningskontrollen Brutal för Hysteria2
* Lägg till alternativet `brutal_debug` för Hysteria2
* Uppdatera det äldre Hysteria-protokollet **2**
* Lägg till ett kommando för att generera ett nyckelpar för självsignerade TLS-certifikat
* Ta bort [föråldrade funktioner](/deprecated/) enligt överenskommelse

**1**:

Ingen av de befintliga Go-implementationerna av överbelastningskontrollen BBR har granskats eller enhetstestats. Den här uppdateringen är avsedd att åtgärda problem med upprepade sändningar i den äldre implementationen och kan medföra nya problem.

**2**

Efter diskussioner med den ursprungliga utvecklaren har parametrarna för överbelastningskontrollen Brutal och QUIC-protokollet i det äldre protokollet (Hysteria 1) uppdaterats så att de överensstämmer med Hysteria 2

#### 1.7.0-alpha.2

* Åtgärda fel som infördes i 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Lägg till [stöd för att undanta rutter](/configuration/inbound/tun/) för inkommande TUN-anslutningar
* Lägg till [lyssningsalternativet](/configuration/shared/listen/) `udp_disable_domain_unmapping` för inkommande anslutningar **1**
* Buggfixar och förbättringar

**1**:

Om alternativet är aktiverat besvaras UDP-proxyförfrågningar som är adresserade till en domän med den ursprungliga paketadressen i stället för den mappade domänen.

Alternativet ger kompatibilitet med klienter som inte kan ta emot UDP-paket med domänadresser, t.ex. Surge.

#### 1.5.5

* Åtgärda `auto_route` för IPv6 på Linux **1**
* Lägg till utgåvor för äldre versioner av Windows och macOS **2**
* Buggfixar och förbättringar

**1**:

När `auto_route` är aktiverat och `strict_route` är inaktiverat går det nu att nå enheten från externa IPv6-adresser.

**2**:

Byggda med Go 1.20, den sista versionen som fungerar på Windows 7, 8, Server 2008 och Server 2012 samt macOS 10.13 High Sierra och 10.14 Mojave.

#### 1.6.0-rc.4

* Buggfixar och förbättringar

#### 1.6.0-rc.1

* Lägg till utgåvor för äldre versioner av Windows och macOS **1**
* Buggfixar och förbättringar

**1**:

Byggda med Go 1.20, den sista versionen som fungerar på Windows 7, 8, Server 2008 och Server 2012 samt macOS 10.13 High Sierra och 10.14 Mojave.

#### 1.6.0-beta.4

* Åtgärda `auto_route` för IPv6 på Linux **1**
* Buggfixar och förbättringar

**1**:

När `auto_route` är aktiverat och `strict_route` är inaktiverat går det nu att nå enheten från externa IPv6-adresser.

#### 1.5.4

* Åtgärda en krasch i Clash-cachen på arm32-enheter
* Buggfixar och förbättringar

#### 1.6.0-beta.3

* Uppdatera det äldre Hysteria-protokollet **1**
* Buggfixar och förbättringar

**1**

Efter diskussioner med den ursprungliga utvecklaren har parametrarna för överbelastningskontrollen Brutal och QUIC-protokollet i det äldre protokollet (Hysteria 1) uppdaterats så att de överensstämmer med Hysteria 2

#### 1.6.0-beta.2

* Lägg till ett kommando för att generera ett nyckelpar för självsignerade TLS-certifikat
* Uppdatera överbelastningskontrollen Brutal för Hysteria2
* Åtgärda en krasch i Clash-cachen på arm32-enheter
* Uppdatera golang.org/x/net till v0.17.0
* Buggfixar och förbättringar

#### 1.6.0-beta.3

* Uppdatera det äldre Hysteria-protokollet **1**
* Buggfixar och förbättringar

**1**

Efter diskussioner med den ursprungliga utvecklaren har parametrarna för överbelastningskontrollen Brutal och QUIC-protokollet i det äldre protokollet (Hysteria 1) uppdaterats så att de överensstämmer med Hysteria 2

#### 1.6.0-beta.2

* Lägg till ett kommando för att generera ett nyckelpar för självsignerade TLS-certifikat
* Uppdatera överbelastningskontrollen Brutal för Hysteria2
* Åtgärda en krasch i Clash-cachen på arm32-enheter
* Uppdatera golang.org/x/net till v0.17.0
* Buggfixar och förbättringar

#### 1.5.3

* Åtgärda kompatibilitetsproblem med Android 14
* Buggfixar och förbättringar

#### 1.6.0-beta.1

* Buggfixar och förbättringar

#### 1.6.0-alpha.5

* Åtgärda kompatibilitetsproblem med Android 14
* Uppdatera överbelastningskontrollen BBR för TUIC och Hysteria2 **1**
* Buggfixar och förbättringar

**1**:

Ingen av de befintliga Go-implementationerna av överbelastningskontrollen BBR har granskats eller enhetstestats. Den här uppdateringen är avsedd att åtgärda en minnesläcka i den nya implementation som infördes i 1.6.0-alpha.1 och kan medföra nya problem.

#### 1.6.0-alpha.4

* Lägg till alternativet `brutal_debug` för Hysteria2
* Buggfixar och förbättringar

#### 1.5.2

* Vår [klient för Apple tvOS](/clients/apple/) finns nu på App Store 🍎
* Buggfixar och förbättringar

#### 1.6.0-alpha.3

* Buggfixar och förbättringar

#### 1.6.0-alpha.2

* Buggfixar och förbättringar

#### 1.5.1

* Buggfixar och förbättringar

#### 1.6.0-alpha.1

* Uppdatera överbelastningskontrollen BBR för TUIC och Hysteria2 **1**
* Uppdatera quic-go till v0.39.0
* Uppdatera gVisor till 20230814.0
* Ta bort [föråldrade funktioner](/deprecated/) enligt överenskommelse
* Buggfixar och förbättringar

**1**:

Ingen av de befintliga Go-implementationerna av överbelastningskontrollen BBR har granskats eller enhetstestats. Den här uppdateringen är avsedd att åtgärda problem med upprepade sändningar i den äldre implementationen och kan medföra nya problem.

### 1.5.0

* Buggfixar och förbättringar

Viktiga ändringar sedan 1.4

* Lägg till stöd för [ECH-server](/configuration/shared/tls/) i TLS
* Förbättra klientkonfigurationen för TLS ECH
* Lägg till en generator för TLS ECH-nyckelpar **1**
* Lägg till stöd för TLS ECH i QUIC-baserade protokoll **2**
* Lägg till KDE-stöd för alternativet `set_system_proxy` för inkommande HTTP-anslutningar
* Lägg till stöd för Hysteria2-protokollet **3**
* Lägg till alternativet `interrupt_exist_connections` för utgående anslutningar av typerna `Selector` och `URLTest` **4**
* Lägg till stöd för DNS01-utmaningar för ACME-utfärdaren av TLS-certifikat **5**
* Lägg till kommandot `merge` **6**
* Markera [föråldrade funktioner](/deprecated/)

**1**:

Använd kommandot `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alla typer av inkommande och utgående anslutningar stöds, inklusive `Naiveproxy`, `Hysteria[/2]`, `TUIC` och `V2ray QUIC transport`.

**3**:

Se [Hysteria2-inkommande](/configuration/inbound/hysteria2/) och [Hysteria2-utgående](/configuration/outbound/hysteria2/)

En beskrivning av protokollet finns på [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Avbryt befintliga anslutningar när valet av utgående anslutning ändras.

Inställningen påverkar bara inkommande anslutningar. Interna anslutningar avbryts alltid.

**5**:

Endast `Alibaba Cloud DNS` och `Cloudflare` stöds. Se [ACME-fält](/configuration/shared/tls#acme-fält-acme-fields) och [Fält för DNS01-utmaningar](/configuration/shared/dns01_challenge/).

**6**:

Kommandot tolkar även sökvägar till resurser i konfigurationsfilen och ersätter dem med inbäddade konfigurationsdata, t.ex. TLS-certifikat eller privata SSH-nycklar.

#### 1.5.0-rc.6

* Buggfixar och förbättringar

#### 1.4.6

* Buggfixar och förbättringar

#### 1.5.0-rc.5

* Åtgärda en sårbarhet som berodde på felaktig autentisering av inkommande SOCKS5-anslutningar
* Buggfixar och förbättringar

**Säkerhetsmeddelande**

Den här uppdateringen åtgärdar en sårbarhet i autentiseringen av inkommande SOCKS-anslutningar i sing-box. Sårbarheten gör det möjligt för en angripare att kringgå användarautentiseringen med särskilt utformade förfrågningar. Alla som gör SOCKS-servrar med användarautentisering tillgängliga i en osäker miljö rekommenderas att uppdatera omedelbart.

#### 1.4.5

* Åtgärda en sårbarhet som berodde på felaktig autentisering av inkommande SOCKS5-anslutningar
* Buggfixar och förbättringar

**Säkerhetsmeddelande**

Den här uppdateringen åtgärdar en sårbarhet i autentiseringen av inkommande SOCKS-anslutningar i sing-box. Sårbarheten gör det möjligt för en angripare att kringgå användarautentiseringen med särskilt utformade förfrågningar. Alla som gör SOCKS-servrar med användarautentisering tillgängliga i en osäker miljö rekommenderas att uppdatera omedelbart.

#### 1.5.0-rc.3

* Buggfixar och förbättringar

#### 1.5.0-beta.12

* Lägg till kommandot `merge` **1**
* Buggfixar och förbättringar

**1**:

Kommandot tolkar även sökvägar till resurser i konfigurationsfilen och ersätter dem med inbäddade konfigurationsdata, t.ex. TLS-certifikat eller privata SSH-nycklar.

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

* Lägg till stöd för DNS01-utmaningar för ACME-utfärdaren av TLS-certifikat **1**
* Buggfixar och förbättringar

**1**:

Endast `Alibaba Cloud DNS` och `Cloudflare` stöds. Se [ACME-fält](/configuration/shared/tls#acme-fält-acme-fields) och [Fält för DNS01-utmaningar](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Lägg till alternativet `interrupt_exist_connections` för utgående anslutningar av typerna `Selector` och `URLTest` **1**
* Buggfixar och förbättringar

**1**:

Avbryt befintliga anslutningar när valet av utgående anslutning ändras.

Inställningen påverkar bara inkommande anslutningar. Interna anslutningar avbryts alltid.

#### 1.4.3

* Buggfixar och förbättringar

#### 1.5.0-beta.8

* Buggfixar och förbättringar

#### 1.4.2

* Buggfixar och förbättringar

#### 1.5.0-beta.6

* Åtgärda kompatibilitetsproblem med den officiella Hysteria2-servern och -klienten
* Buggfixar och förbättringar
* Markera [föråldrade funktioner](/deprecated/)

#### 1.5.0-beta.3

* Buggfixar och förbättringar
* Uppdatera dokumentationen för Hysteria2 **1**

**1**:

Lägg till information om kompatibilitetsproblem med den officiella Hysteria2-servern och -klienten vid användning av `fastOpen=false` eller ett MTU-värde för UDP på minst 1200.

#### 1.5.0-beta.2

* Lägg till stöd för Hysteria2-protokollet **1**
* Buggfixar och förbättringar

**1**:

Se [Hysteria2-inkommande](/configuration/inbound/hysteria2/) och [Hysteria2-utgående](/configuration/outbound/hysteria2/)

En beskrivning av protokollet finns på [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Lägg till stöd för [ECH-server](/configuration/shared/tls/) i TLS
* Förbättra klientkonfigurationen för TLS ECH
* Lägg till en generator för TLS ECH-nyckelpar **1**
* Lägg till stöd för TLS ECH i QUIC-baserade protokoll **2**
* Lägg till KDE-stöd för alternativet `set_system_proxy` för inkommande HTTP-anslutningar

**1**:

Använd kommandot `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alla typer av inkommande och utgående anslutningar stöds, inklusive `Naiveproxy`, `Hysteria`, `TUIC` och `V2ray QUIC transport`.

#### 1.4.1

* Buggfixar och förbättringar

### 1.4.0

* Åtgärda fel och uppdatera beroenden

Viktiga ändringar sedan 1.3

* Lägg till stöd för TUIC **1**
* Lägg till alternativet `udp_over_stream` för TUIC-klienten **2**
* Lägg till stöd för MultiPath TCP **3**
* Lägg till alternativen `include_interface` och `exclude_interface` för inkommande TUN-anslutningar
* Pausa återkommande uppgifter när nätverk saknas eller enheten är inaktiv
* Förbättra klienterna för Android och Apple-plattformar

*1*:

Se [TUIC-inkommande](/configuration/inbound/tuic/) och [TUIC-utgående](/configuration/outbound/tuic/)

**2**:

Det här är en anpassning av [protokollet UDP över TCP](/configuration/shared/udp-over-tcp/) till TUIC. Den gör det möjligt att vidarebefordra UDP via QUIC-strömmar, ett läge som saknas i TUIC. Eftersom det är ett tilläggsprotokoll behöver du använda sing-box eller ett annat program som stöder protokollet som server.

Det här läget ger ingen fördel vid vanlig förmedling av UDP-trafik och bör bara användas för att vidarebefordra strömmande UDP-trafik (i praktiken QUIC-strömmar).

*3*:

Kräver att sing-box kompileras med Go 1.21.

#### 1.4.0-rc.3

* Buggfixar och förbättringar

#### 1.4.0-rc.2

* Buggfixar och förbättringar

#### 1.4.0-rc.1

* Åtgärda UDP i TUIC

#### 1.4.0-beta.6

* Lägg till alternativet `udp_over_stream` för TUIC-klienten **1**
* Lägg till alternativen `include_interface` och `exclude_interface` för inkommande TUN-anslutningar
* Buggfixar och förbättringar

**1**:

Det här är en anpassning av [protokollet UDP över TCP](/configuration/shared/udp-over-tcp/) till TUIC. Den gör det möjligt att vidarebefordra UDP via QUIC-strömmar, ett läge som saknas i TUIC. Eftersom det är ett tilläggsprotokoll behöver du använda sing-box eller ett annat program som stöder protokollet som server.

Det här läget ger ingen fördel vid vanlig förmedling av UDP-trafik och bör bara användas för att vidarebefordra strömmande UDP-trafik (i praktiken QUIC-strömmar).

#### 1.4.0-beta.5

* Buggfixar och förbättringar

#### 1.4.0-beta.4

* Spara vilka grupper som är utfällda i de grafiska klienterna
* Buggfixar och förbättringar

#### 1.4.0-beta.3

* Buggfixar och förbättringar

#### 1.4.0-beta.2

* Lägg till stöd för MultiPath TCP **1**
* Ta bort QUIC-stödet för Go 1.18 och 1.19 på grund av ändringar i uppströmsprojektet
* Buggfixar och förbättringar

*1*:

Kräver att sing-box kompileras med Go 1.21.

#### 1.4.0-beta.1

* Lägg till stöd för TUIC **1**
* Pausa återkommande uppgifter när nätverk saknas eller enheten är inaktiv
* Buggfixar och förbättringar

*1*:

Se [TUIC-inkommande](/configuration/inbound/tuic/) och [TUIC-utgående](/configuration/outbound/tuic/)

#### 1.3.6

* Buggfixar och förbättringar

#### 1.3.5

* Buggfixar och förbättringar
* Introduktion av våra klientappar för [Apple tvOS](/clients/apple/) **1**
* Lägg till stöd för proxy per app och utlösare vid installation eller uppdatering av appar i Android-klienten
* Lägg till stöd för profildelning i klienterna för Android, iOS och macOS

**1**:

Eftersom appen kräver tvOS 17 kan den för närvarande inte skickas in till App Store och går bara att hämta via TestFlight.

#### 1.3.4

* Buggfixar och förbättringar
* Nu finns vi på [App Store](https://apps.apple.com/us/app/sing-box/id6451272673), alltid gratis! Observera att granskningen är striktare och tar längre tid, så versionerna på App Store kommer att släppas med viss fördröjning.
* Vi har tagit fram en fristående version av macOS-klienten eftersom det ursprungliga apptillägget kräver distribution via App Store. Du kan hämta den som SFM-version-universal.zip bland utgåvans filer.

#### 1.3.3

* Buggfixar och förbättringar

#### 1.3.1-rc.1

* Åtgärda fel och uppdatera beroenden

#### 1.3.1-beta.3

* Introduktion av våra nya klientappar för [iOS](/clients/apple/) och [macOS](/clients/apple/) **1**
* Buggfixar och förbättringar

**1**:

Den gamla TestFlight-länken och appen fungerar inte längre.

#### 1.3.1-beta.2

* Åtgärda fel och uppdatera beroenden

#### 1.3.1-beta.1

* Buggfixar och förbättringar

### 1.3.0

* Åtgärda fel och uppdatera beroenden

Viktiga ändringar sedan 1.2

* Lägg till stöd för [FakeIP](/configuration/dns/fakeip/) **1**
* Förbättra multiplexering **2**
* Lägg till stöd för [omvänd DNS-mappning](/configuration/dns#reverse_mapping)
* Lägg till DNS-regelåtgärden `rewrite_ttl`
* Lägg till alternativet `store_fakeip` för Clash API
* Lägg till stöd för flera motparter för utgående anslutningar via [WireGuard](/configuration/outbound/wireguard#peers)
* Lägg till identifiering av anslutningsslingor
* Gör Clash API kompatibelt med Clash.Meta API
* Hämta Yacd-meta som standard om katalogen som anges med `external_ui` för Clash är tom
* Lägg till alternativ för sökväg och rubrikfält för utgående HTTP-anslutningar
* Kör URLTest på nytt efter nätverksändringar
* Åtgärda TUN-stacken `system` på iOS
* Åtgärda nätverksövervakningen på Android och iOS
* Uppdatera protokollen VLESS och XUDP
* Gör splice kompatibelt med system för trafikstatistik som Clash API
* Minska minnesanvändningen för inaktiva anslutningar avsevärt
* Förbättra DNS-cachelagring
* Lägg till [alternativet](/configuration/dns#independent_cache) `independent_cache` för DNS
* Implementera om Shadowsocks-klienten
* Lägg till stöd för multiplexering för utgående VLESS-anslutningar
* Lägg automatiskt till regler i Windows-brandväggen så att systemets TUN-stack fungerar
* Åtgärda stödet för TLS 1.2 i ShadowTLS-klienten
* Lägg till [alternativet](/configuration/experimental/cache-file/#cache_id) `cache_id` för Clash-cachefilen
* Åtgärda DNS-transporten `local` på Android

*1*:

Mer information finns i [Vanliga frågor](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Det nya multiplexeringsprotokollet `h2mux` och multiplexeringsalternativet `padding` har lagts till. Se [Multiplexering](/configuration/shared/multiplex/).

#### 1.3-rc2

* Åtgärda DNS-transporten `local` på Android
* Åtgärda fel och uppdatera beroenden

#### 1.3-rc1

* Åtgärda fel och uppdatera beroenden

#### 1.3-beta14

* Buggfixar och förbättringar

#### 1.3-beta13

* Åtgärda namnupplösning för fakeip-domäner  **1**
* Markera L3-routning som föråldrad
* Åtgärda fel och uppdatera beroenden

**1**:

Om anslutningens destinationsadress kommer från fakeip hoppas DNS-regler med servertypen fakeip över.

#### 1.3-beta12

* Lägg automatiskt till regler i Windows-brandväggen så att systemets TUN-stack fungerar
* Åtgärda stödet för TLS 1.2 i ShadowTLS-klienten
* Lägg till [alternativet](/configuration/experimental/cache-file/#cache_id) `cache_id` för Clash-cachefilen
* Buggfixar och förbättringar

#### 1.3-beta11

* Åtgärda fel och uppdatera beroenden

#### 1.3-beta10

* Förbättra direktkopiering **1**
* Förbättra DNS-cachelagring
* Lägg till [alternativet](/configuration/dns#independent_cache) `independent_cache` för DNS
* Implementera om Shadowsocks-klienten **2**
* Lägg till stöd för multiplexering för utgående VLESS-anslutningar
* Aktivera TCP-keepalive för TCP-anslutningar via gVisor i WireGuard
* Buggfixar och förbättringar

**1**:

* Gör splice kompatibelt med system för trafikstatistik som Clash API
* Minska minnesanvändningen för inaktiva anslutningar avsevärt

**2**:

Förbättrade prestanda och minskad minnesanvändning.

#### 1.3-beta9

* Förbättra multiplexering **1**
* Buggfixar och förbättringar

*1*:

Det nya multiplexeringsprotokollet `h2mux` och multiplexeringsalternativet `padding` har lagts till. Se [Multiplexering](/configuration/shared/multiplex/).

#### 1.2.6

* Åtgärda fel och uppdatera beroenden

#### 1.3-beta8

* Åtgärda TUN-stacken `system` på iOS
* Åtgärda nätverksövervakningen på Android och iOS
* Uppdatera protokollen VLESS och XUDP **1**
* Buggfixar och förbättringar

*1*:

Den här uppdateringen är inte bakåtkompatibel med XUDP i VLESS när flödet vision är aktiverat.

#### 1.3-beta7

* Lägg till alternativen `path` och `headers` för utgående HTTP-anslutningar
* Lägg till stöd för flera användare för inkommande anslutningar med äldre Shadowsocks AEAD
* Buggfixar och förbättringar

#### 1.2.4

* Buggfixar och förbättringar

#### 1.3-beta6

* Åtgärda återanslutning i WireGuard
* Kör URLTest på nytt efter nätverksändringar
* Åtgärda fel och uppdatera beroenden

#### 1.3-beta5

* Gör Clash API kompatibelt med Clash.Meta API
* Hämta Yacd-meta som standard om katalogen som anges med `external_ui` för Clash är tom
* Lägg till alternativ för sökväg och rubrikfält för utgående HTTP-anslutningar
* Buggfixar och förbättringar

#### 1.3-beta4

* Åtgärda fel

#### 1.3-beta2

* Hämta clash-dashboard om katalogen som anges med `external_ui` för Clash är tom
* Åtgärda fel och uppdatera beroenden

#### 1.3-beta1

* Lägg till stöd för [omvänd DNS-mappning](/configuration/dns#reverse_mapping)
* Lägg till stöd för [L3-routning](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Lägg till DNS-regelåtgärden `rewrite_ttl`
* Lägg till stöd för [FakeIP](/configuration/dns/fakeip/) **2**
* Lägg till alternativet `store_fakeip` för Clash API
* Lägg till stöd för flera motparter för utgående anslutningar via [WireGuard](/configuration/outbound/wireguard#peers)
* Lägg till identifiering av anslutningsslingor

*1*:

För närvarande kan du använda funktionen för att [dirigera anslutningar direkt till WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) eller blockera anslutningar på IP-nivå.

*2*:

Mer information finns i [Vanliga frågor](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Introduktion av vår [nya klientapp för Android](/clients/android/)
* Förbättra destinations-NAT för UDP med domännamn
* Uppdatera Reality-protokollet
* Åtgärda beräkningen av TTL för DNS-svar
* Åtgärda kompatibilitetsproblem med HTTP-transporten i V2Ray
* Åtgärda fel och uppdatera beroenden

#### 1.2.2

* Tillåt `any` som utgående anslutning i DNS-regler **1**
* Åtgärda fel och uppdatera beroenden

*1*:

Du kan nu matcha frågor om serveradresser med regeln `any` för utgående anslutningar i stället för att ange alla serverdomäner i regeln `domain`.

#### 1.2.1

* Åtgärda att förfrågningar via HTTP-transporten i V2Ray saknade en förvald värd
* Töm DNS-cachen på macOS när TUN startas eller stängs
* Åtgärda kompatibilitetsproblem mellan DNS-kapning i TUN och systemd-resolved

### 1.2.0

* Åtgärda fel och uppdatera beroenden

Viktiga ändringar sedan 1.1

* Introduktion av vår [nya klientapp för iOS](/clients/apple/)
* Introduktion av [version 2 av protokollet UDP över TCP](/configuration/shared/udp-over-tcp/)
* Lägg till [plattformsalternativ](/configuration/inbound/tun#platform) för inkommande TUN-anslutningar
* Lägg till [ShadowTLS-protokollet v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Lägg till stöd för [VLESS-server](/configuration/inbound/vless/) och [vision](/configuration/outbound/vless#flow)
* Lägg till stöd för [Reality TLS](/configuration/shared/tls/)
* Lägg till en [NTP-tjänst](/configuration/ntp/)
* Lägg till stöd för [DNS-server via DHCP](/configuration/dns/server/)
* Lägg till stöd för [verifiering av värdnycklar](/configuration/outbound/ssh/) i SSH
* Lägg till DNS-regelvillkoret [query_type](/configuration/dns/rule/)
* Lägg till stöd för reservlösningar för V2Ray-transporter
* Lägg till stöd för en anpassad TLS-server för HTTP-baserade V2Ray-transporter
* Lägg till stöd för hälsokontroller för HTTP-baserade V2Ray-transporter
* Lägg till stöd för flera konfigurationer

#### 1.2-rc1

* Åtgärda fel och uppdatera beroenden

#### 1.2-beta10

* Lägg till stöd för flera konfigurationer **1**
* Åtgärda fel och uppdatera beroenden

*1*:

Du kan nu ange parametern `--config` eller `-c` flera gånger eller använda den nya parametern `--config-directory` eller `-C` för att läsa in alla konfigurationsfiler i en katalog.

Konfigurationsfilerna som läses in sorteras efter namn. Lägg till ett numeriskt prefix i filnamnet om du vill styra i vilken ordning de slås ihop.

#### 1.1.7

* Förbättra VMess-serverns stabilitet
* Åtgärda att `auto_detect_interface` identifierade fel standardgränssnitt i Windows
* Åtgärda fel och uppdatera beroenden

#### 1.2-beta9

* Introduktion av [version 2 av protokollet UDP över TCP](/configuration/shared/udp-over-tcp/)
* Lägg till stöd för hälsokontroller för HTTP-baserade V2Ray-transporter
* Ta bort längdbegränsningen för short_id i konfigurationen av Reality TLS
* Åtgärda fel och uppdatera beroenden

#### 1.2-beta8

* Uppdatera biblioteken Reality och uTLS
* Åtgärda att `auto_detect_interface` identifierade fel standardgränssnitt i Windows

#### 1.2-beta7

* Åtgärda kompatibilitetsproblemet mellan underprotokollet vision i VLESS och Xray-core-klienten
* Förbättra VMess-serverns stabilitet

#### 1.2-beta6

* Introduktion av vår [nya klientapp för iOS](/clients/apple/)
* Lägg till [plattformsalternativ](/configuration/inbound/tun#platform) för inkommande TUN-anslutningar
* Lägg till stöd för en anpassad TLS-server för HTTP-baserade V2Ray-transporter
* Lägg till kommandon för generering
* Aktivera XUDP som standard i VLESS
* Uppdatera Reality-servern
* Uppdatera vision-protokollet
* Åtgärda [användarflödet i VLESS-servern](/configuration/inbound/vless#usersflow)
* Buggfixar
* Uppdatera beroenden

#### 1.2-beta5

* Lägg till stöd för [VLESS-server](/configuration/inbound/vless/) och [vision](/configuration/outbound/vless#flow)
* Lägg till stöd för [Reality TLS](/configuration/shared/tls/)
* Åtgärda matchning av privata adresser

#### 1.1.6

* Förbättra VMess-förfrågningar
* Åtgärda omdirigering av IPv6 på Linux
* Åtgärda matchning av privata adresser i GeoIP
* Åtgärda tolkning av UDP-meddelanden i Hysteria
* Åtgärda svaret på SOCKS CONNECT
* Inaktivera skydd av VMess-huvudet när en transport är aktiverad
* Uppdatera versionsnumret och det ursprungliga saltet för QUIC v2

#### 1.2-beta4

* Lägg till en [NTP-tjänst](/configuration/ntp/)
* Lägg till stöd för flera servernamn och användare i ShadowTLS
* Lägg till stöd för strikt läge i ShadowTLS v3
* Lägg till stöd för uTLS i ShadowTLS v3

#### 1.2-beta3

* Uppdatera versionsnumret och det ursprungliga saltet för QUIC v2
* Åtgärda implementationen av ShadowTLS v3

#### 1.2-beta2

* Lägg till [ShadowTLS-protokollet v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Lägg till stöd för reservlösningar för V2Ray-transporter
* Åtgärda tolkning av UDP-meddelanden i Hysteria
* Åtgärda svaret på SOCKS CONNECT
* Inaktivera skydd av VMess-huvudet när en transport är aktiverad

#### 1.2-beta1

* Lägg till stöd för [DNS-server via DHCP](/configuration/dns/server/)
* Lägg till stöd för [verifiering av värdnycklar](/configuration/outbound/ssh/) i SSH
* Lägg till DNS-regelvillkoret [query_type](/configuration/dns/rule/)
* Lägg till ett API för [användarstatistik](/configuration/experimental/v2ray-api/#statsusers) i V2Ray
* Lägg till ett nytt API för DNS-frågor i Clash
* Förbättra VMess-förfrågningar
* Åtgärda omdirigering av IPv6 på Linux
* Åtgärda matchning av privata adresser i GeoIP

#### 1.1.5

* Lägg till stöd för Go 1.20
* Åtgärda standardvärdet för DF för inkommande anslutningar
* Åtgärda routning med auth_user för inkommande Naive-anslutningar
* Åtgärda rubrikfältet för gRPC lite
* Ignorera skillnader mellan stora och små bokstäver i domännamn i routningsregler

#### 1.1.4

* Åtgärda DNS-loggen
* Åtgärda skrivning till en stängd HTTP/2-anslutning
* Åtgärda skapandet av en DNS-transport över UDP från en ren IPv6-adress

#### 1.1.2

* Åtgärda autentisering i HTTP-proxyn
* Åtgärda hämtning av användare från paketanslutningar över strömmar
* Åtgärda TTL för DNS-svar
* Åtgärda åsidosättning av paketanslutningar
* Låt systemproxyns undantagslista vara oförändrad
* Förbättra DNS-loggen

#### 1.1.1

* Åtgärda ACME-konfigurationen
* Åtgärda paketanslutningar i VMess
* Dölj felmeddelandet när quic-go inte kan ange DF

#### 1.1

* Åtgärda stängning av Clash-cachen

Viktiga ändringar sedan 1.0

* Lägg till stöd för användning med VpnService i Android
* Lägg till stöd för TUN för utgående WireGuard-anslutningar
* Lägg till systemets TUN-stack
* Lägg till ett filter för kommentarer i konfigurationen
* Lägg till ett alternativ för att göra PROXY-protokollets huvud valfritt
* Lägg till stöd för Clash-läge och beständig lagring
* Lägg till stöd för TLS ECH och uTLS i alternativen för utgående TLS
* Lägg till inbyggda versioner av simple-obfs och v2ray-plugin
* Lägg till utgående anslutningar via ShadowsocksR
* Lägg till utgående anslutningar via VLESS och stöd för XUDP
* Hoppa över väntan på svar vid TCP-handskakning i Hysteria
* Lägg till stöd för V2Ray-multiplexering för alla inkommande anslutningar
* Lägg till stöd för XUDP i VMess
* Förbättra skrivning till WebSocket
* Förbättra återskrivning i TProxy
* Åtgärda en DNS-läcka som orsakades av hur Windows normalt hanterar DNS-uppslag med flera nätverksanslutningar
* Lägg till lyssningsalternativet sniff_timeout
* Lägg till stöd för anpassade rutter i TUN
* Lägg till ett alternativ för att anpassa reserverade byte i WireGuard
* Dela upp bind_address i IPv4 och IPv6
* Lägg till stöd för ShadowTLS v1 och v2

#### 1.1-rc1

* Åtgärda TLS-konfigurationen för HTTP/2-servern
* Åtgärda en krasch när en ogiltig metod anges för inkommande Shadowsocks-anslutningar med flera användare
* Åtgärda lyssning på UDP
* Åtgärda kontrollen av ogiltiga paket på macOS

#### 1.1-beta18

* Förbättra ShadowTLS-serverns skydd mot aktiv sondering **1**

**1**:

Alternativet `fallback_after` har tagits bort.

#### 1.1-beta17

* Åtgärda ShadowTLS-servern **1**

*1*:

Alternativet [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) har lagts till.

#### 1.0.7

* Lägg till stöd för den nya tidsgränsen i x/h2
* Åtgärda kopiering via rörledningar
* Åtgärda dekryptering av XPlus-paket
* Åtgärda matchning av processnamn på macOS Ventura
* Åtgärda keepalive i smux
* Åtgärda bufferten för VMess-förfrågningar
* Åtgärda h2c-transporten
* Åtgärda GeoIP i Tor
* Åtgärda UDP-anslutningar för multiplexeringsklienten
* Åtgärda standardstrategin för DNS-transport

#### 1.1-beta16

* Förbättra ShadowTLS-servern
* Åtgärda standardstrategin för DNS-transport
* Uppdatera uTLS till v1.2.0

#### 1.1-beta15

* Lägg till stöd för den nya tidsgränsen i x/h2
* Åtgärda UDP-anslutningar för multiplexeringsklienten
* Åtgärda DNS-bufferten
* Åtgärda nya försök vid DNS-frågor över QUIC
* Åtgärda skapandet av TLS-konfigurationer
* Åtgärda ALPN för WebSocket
* Åtgärda GeoIP i Tor

#### 1.1-beta14

* Lägg till stöd för flera användare för inkommande Hysteria-anslutningar **1**
* Lägg till stöd för en anpassad TLS-klient i standardversionen av gRPC
* Åtgärda keepalive i smux
* Åtgärda bufferten för VMess-förfrågningar
* Åtgärda den lokala DNS-serverns standardbeteende
* Åtgärda h2c-transporten

*1*:

Fälten `auth` och `auth_str` har ersatts av fältet `users`.

#### 1.1-beta13

* Lägg till ett alternativ för att ange antalet arbetstrådar för utgående WireGuard-anslutningar
* Dela upp bind_address i IPv4 och IPv6
* Flytta WFP-hanteringen till strikt routning
* Åtgärda ett panikfel när utgående WireGuard-anslutningar stängs
* Åtgärda matchning av processnamn på macOS Ventura
* Åtgärda migrering av QUIC-anslutningar (av @HyNetwork)
* Åtgärda hanteringen av SNI för QUIC-klienter (av @HyNetwork)

#### 1.1-beta12

* Åtgärda uTLS-konfigurationen
* Uppdatera quic-go till v0.30.0
* Uppdatera cloudflare-tls till go1.18.7

#### 1.1-beta11

* Lägg till ett alternativ för att anpassa reserverade byte i WireGuard
* Åtgärda ShadowTLS v2
* Åtgärda DNS-transporten över HTTP/3
* Åtgärda kopiering via rörledningar
* Åtgärda dekryptering av XPlus-paket
* Åtgärda V2Ray API
* Dölj felmeddelandet när nätverk saknas
* Förbättra den lokala DNS-transporten

#### 1.1-beta10

* Lägg till lyssningsalternativet [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Lägg till stöd för [anpassade rutter](/configuration/inbound/tun#inet4_route_address) i TUN **1**
* Åtgärda övervakningen av nätverksgränssnitt
* Åtgärda det reserverade utrymmet före WebSocket-data
* Åtgärda uTLS-handskakningen
* Åtgärda utgående SSH-anslutningar
* Åtgärda identifieringen av fragmenterade ClientHello-meddelanden i QUIC
* Åtgärda DF för Hysteria
* Åtgärda ett spillfel i Naive
* Kontrollera destinationen innan en UDP-anslutning upprättas
* Uppdatera uTLS till v1.1.5
* Uppdatera tfo-go till v2.0.2
* Uppdatera fsnotify till v1.6.0
* Uppdatera grpc till v1.50.1

*1*:

`strict_route` har tagits bort i Windows.

#### 1.0.6

* Åtgärda utgående SSH-anslutningar
* Åtgärda identifieringen av fragmenterade ClientHello-meddelanden i QUIC
* Åtgärda ett spillfel i Naive
* Kontrollera destinationen innan en UDP-anslutning upprättas

#### 1.1-beta9

* Åtgärda routning i Windows **1**
* Lägg till [statistik-API för V2Ray](/configuration/experimental/v2ray-api/)
* Lägg till stöd för ShadowTLS v2 **2**
* Buggfixar och förbättringar

**1**:

* Åtgärda en DNS-läcka som orsakades av [hur Windows normalt hanterar DNS-uppslag med flera nätverksanslutningar](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Töm DNS-cachen i Windows vid start och avslut

**2**:

Se [ShadowTLS-inkommande](/configuration/inbound/shadowtls#version) och [ShadowTLS-utgående](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Åtgärda läckor vid stängning
* Förbättra skrivning till WebSocket
* Förbättra återskrivning i TProxy
* Förbättra hanteringen av 4in6
* Åtgärda Shadowsocks-tillägg
* Åtgärda att källadressen saknades i transportanslutningen
* Åtgärda utgående SOCKS5-anslutningar med fullständiga domännamn
* Åtgärda läsning av källadressen från grpc-go

#### 1.0.5

* Åtgärda att källadressen saknades i transportanslutningen
* Åtgärda utgående SOCKS5-anslutningar med fullständiga domännamn
* Åtgärda läsning av källadressen från grpc-go

#### 1.1-beta7

* Lägg till stöd för V2Ray-multiplexering och XUDP för inkommande VMess-anslutningar
* Lägg till stöd för XUDP för utgående VMess-anslutningar
* Inaktivera DF som standard för direkta utgående anslutningar
* Åtgärda fel i 1.1-beta6

#### 1.1-beta6

* Lägg till [utgående anslutningar av typen URLTest](/configuration/outbound/urltest/)
* Åtgärda fel i 1.1-beta5

#### 1.1-beta5

* Visa taggar i versionskommandot
* Omdirigera Clash-hälsningen till det externa användargränssnittet
* Flytta implementationen av ShadowsocksR till Clash
* Gör gVisor valfritt **1**
* Byt till miekg/dns
* Omarbeta styrningen av adressbindning
* Åtgärda byggfel med go1.18
* Åtgärda store-selected i Clash
* Åtgärda stängning av gRPC-anslutningar
* Åtgärda matchningslogiken för portregler
* Åtgärda proxytypen i Clash API

*1*:

Byggtaggen `no_gvisor` har ersatts av `with_gvisor`.

Standardstacken för TUN har ändrats till system.

#### 1.0.4

* Åtgärda stängning av gRPC-anslutningar
* Åtgärda matchningslogiken för portregler
* Åtgärda proxytypen i Clash API

#### 1.1-beta4

* Lägg till inbyggda [Shadowsocks-tillägg](/configuration/outbound/shadowsocks#plugin) för simple-obfs och v2ray-plugin
* Lägg till [utgående anslutningar via ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Lägg till [utgående anslutningar via VLESS och stöd för XUDP](/configuration/outbound/vless/)
* Hoppa över väntan på svar vid TCP-handskakning i Hysteria
* Åtgärda SOCKS4-klienten
* Åtgärda inkommande Hysteria-anslutningar
* Åtgärda samtidiga skrivningar

#### 1.0.3

* Åtgärda SOCKS4-klienten
* Åtgärda inkommande Hysteria-anslutningar
* Åtgärda samtidiga skrivningar

#### 1.1-beta3

* Åtgärda användning av en anpassad TLS-klient i HTTP/2-klienten
* Åtgärda fel i 1.1-beta2

#### 1.1-beta2

* Lägg till stöd för Clash-läge och beständig lagring **1**
* Lägg till stöd för TLS ECH och uTLS i alternativen för utgående TLS **2**
* Åtgärda SOCKS4-förfrågningar
* Åtgärda hanteringen av tomma DNS-resultat

*1*:

Det går nu att byta läge via Clash API och använda `store-selected`. Se [Experimentella funktioner](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) är ett TLS-tillägg som gör det möjligt för en klient att kryptera den första delen av sitt ClientHello-meddelande. Se [TLS#ECH](/configuration/shared/tls/#ech-fält-ech-fields).

uTLS är en förgrening av ”crypto/tls” som skyddar mot identifiering via ClientHello-fingeravtryck. Se [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Åtgärda SOCKS4-förfrågningar
* Åtgärda hanteringen av tomma DNS-resultat

#### 1.1-beta1

* Lägg till stöd för användning med VpnService i Android **1**
* Lägg till stöd för TUN för utgående WireGuard-anslutningar **2**
* Lägg till systemets TUN-stack **3**
* Lägg till ett filter för kommentarer i konfigurationen **4**
* Lägg till ett alternativ för att göra PROXY-protokollets huvud valfritt
* Lägg till stöd för halvstängning av anslutningar i smux
* Aktivera DF som standard för UDP **5**
* Ange 9000 som standardvärde för MTU i TUN
* Uppdatera gVisor till 20220905.0

*1*:

I tidigare versioner fungerade inte VPN på Android när TUN var aktiverat.

Nu stöds både TUN över VPN och VPN över TUN. Se [TUN-inkommande](/configuration/inbound/tun#auto_route).

*2*:

I tidigare versioner använde utgående WireGuard-anslutningar det virtuella gränssnittet i gVisor, som hade lägre prestanda.

Automatiskt stöd för systemgränssnitt ger samma prestanda som wireguard-go.

*3*:

Den är oberoende av gVisor och ger i vissa fall bättre prestanda.

Kompatibiliteten är sämre och den kanske inte är tillgänglig i vissa miljöer.

*4*:

Nu stöds JSON-konfigurationsfiler med kommentarer.

*5*:

Fragmentering av UDP-paket blockeras nu som standard.

Även shadowsocks-libev, shadowsocks-rust och quic-go har segmentering inaktiverad som standard.

Se [Anslutningsfält](/configuration/shared/dial#udp_fragment) och [Lyssningsfält](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Åtgärda matchning av 4in6-adresser i ip_cidr
* Åtgärda felaktigt format för loggnivån i Clash API
* Åtgärda okänd proxytyp i Clash API

#### 1.0

* Åtgärda återanslutning i WireGuard
* Åtgärda inkommande anslutningar via Naive
* Åtgärda felmeddelandet för ogiltigt JSON-format
* Åtgärda hanteringen av avslutningssignalen i VMess
* Åtgärda strömfel i Hysteria
* Åtgärda att lyssnaren stängdes när proxyproto misslyckades

#### 1.0-rc1

* Åtgärda skrivning av tidsstämplar i loggen
* Åtgärda skrivning av noll byte
* Åtgärda parallell uppkoppling för direkta utgående anslutningar
* Åtgärda skrivning av UDP-paket i Trojan
* Åtgärda DNS-routning
* Lägg till stöd för attribut i Geosite
* Uppdatera dokumentationen för [anslutningsfält](/configuration/shared/dial/)

#### 1.0-beta3

* Lägg till stöd för [kedjade inkommande anslutningar](/configuration/shared/listen#detour)
* Lägg till regelvillkoret process_path
* Lägg till stöd för omdirigering på macOS
* Lägg till [inkommande anslutningar](/configuration/inbound/shadowtls/), [utgående anslutningar](/configuration/outbound/shadowtls/) och [exempel](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) för ShadowTLS
* Åtgärda sökning efter Android-paket för andra användare än enhetens ägare
* Åtgärda typvillkoret för socksaddr
* Åtgärda sessionsstatus i smux
* Omarbeta dokumentationen för inkommande och utgående anslutningar
* Mindre rättningar

#### 1.0-beta2

* Lägg till alternativet strict_route för [inkommande TUN-anslutningar](/configuration/inbound/tun#strict_route)
* Lägg till stöd för packetaddr för [utgående VMess-anslutningar](/configuration/outbound/vmess/#packet_encoding)
* Lägg till en alternativ gRPC-implementation med bättre prestanda
* Lägg till en [Docker-avbild](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Åtgärda åsidosättning av destination vid protokollidentifiering

#### 1.0-beta1

* Första utgåvan

##### 2022/08/26

* Åtgärda IPv6-routning på Linux
* Åtgärda läsning av DNS-meddelanden

##### 2022/08/25

* Låt VMess använda zero i stället för auto när TLS är aktiverat
* Lägg till stöd för reservanslutningar baserat på ALPN i Trojan
* Förbättra regeln ip_cidr
* Åtgärda formateringen av bind_address
* Åtgärda hanteringen av komprimerade svar i HTTP-proxyn
* Åtgärda routning av anslutningar

##### 2022/08/24

* Åtgärda utfyllnad i Naive
* Åtgärda sökvägen i Unix
* Åtgärda stängning av anslutningar utan duplexstöd
* Lägg till stöd för ACME EAB
* Åtgärda för tidig stängning i Windows och fånga upp alla fel
* Första översättningen av dokumentationen till förenklad kinesiska (zh-CN)

##### 2022/08/23

* Lägg till stöd för [V2Ray-transport](/configuration/shared/v2ray-transport/) för VMess och Trojan
* Tillåt okrypterade HTTP-förfrågningar för inkommande Naive-anslutningar (kan nu användas med nginx)
* Lägg till stöd för PROXY-protokollet
* Frigör minne efter start
* Tolka X-Forward-For i HTTP-förfrågningar
* Hantera signalen SIGHUP

##### 2022/08/22

* Lägg till en strategiinställning för varje [DNS-server](/configuration/dns/server/)
* Lägg till bindningsadress i alternativen för utgående anslutningar

##### 2022/08/21

* Lägg till [utgående anslutningar via Tor](/configuration/outbound/tor/)
* Lägg till [utgående anslutningar via SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Försök extrahera IP-adressen när den anges som ett fullständigt domännamn i socksaddr
* Åtgärda läsning av paket i Android 12
* Åtgärda routning på vissa Android-enheter
* Förbättra processökning på Linux
* Åtgärda skrivning av SOCKS5-förfrågningar för autentisering med användarnamn och lösenord
* Undvik att binda anslutningar med privat destinationsadress till ett nätverksgränssnitt
* Lägg till [reservanslutning för Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Lägg till [inkommande](/configuration/inbound/hysteria/) och [utgående](/configuration/outbound/hysteria/) anslutningar för Hysteria
* Lägg till en [ACME-utfärdare av TLS-certifikat](/configuration/shared/tls/)
* Tillåt inläsning av konfigurationen från standardindata (-c stdin)
* Uppdatera gVisor till 20220815.0

##### 2022/08/18

* Åtgärda processökning med lwIP-stacken
* Åtgärda en krasch i Shadowsocks-servern
* Åtgärda en krasch i TUN på Darwin
* Åtgärda loggning till fil

##### 2022/08/17

* Förbättra asynkrona DNS-transporter

##### 2022/08/16

* Lägg till villkoret ip_version i routnings- och DNS-regler
* Lägg till utgående anslutningar via [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Lägg till stöd för regler för UID, Android-användare och paket vid [TUN](/configuration/inbound/tun/)-routning.

##### 2022/08/13

* Åtgärda samtidiga skrivningar i DNS

##### 2022/08/12

* Prestandaförbättringar
* Lägg till ett UoT-alternativ för utgående anslutningar via [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Lägg till ett UoT-alternativ för utgående anslutningar via [Shadowsocks](/configuration/outbound/shadowsocks/) samt stöd för UoT för alla inkommande anslutningar

##### 2022/08/10

* Lägg till fullständigt stöd för inkommande anslutningar via [Naive](/configuration/inbound/naive/)
* Åtgärda alternativet för standardserver för DNS [#9] (av iKirby)

##### 2022/08/09

Det finns ingen tidigare ändringslogg.

[#9]: https://github.com/SagerNet/sing-box/pull/9
