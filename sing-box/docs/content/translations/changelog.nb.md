---
title: Endringslogg
---

#### 1.15.0-beta.1

* Lagt til støtte for IKEv2-klienter og -servere **1**
* Forbedret MASQUE-klientens kompatibilitet med ulike servere **2**
* Rettelser og forbedringer

**1**:

De nye endepunktene [IKEv2-klient](/configuration/endpoint/ikev2-client/) og [IKEv2-server](/configuration/endpoint/ikev2-server/) gir støtte for VPN med IKEv2/IPsec. Den nye [DNS-serveren for IKEv2](/configuration/dns/server/ikev2/) bruker DNS-innstillingene fra VPN-serveren.

**2**:

[MASQUE-klienten](/configuration/endpoint/masque-client/) støtter nå statiske tunneladresser og har fått nye protokollalternativer for å fungere med flere servere.

#### 1.15.0-alpha.18

* Lagt til støtte for ny autentisering av Tailscale-endepunkter **1**
* Rettelser og forbedringer

**1**:

Du kan nå bruke de grafiske klientene, Dashboard eller `sing-box api tailscale reauthenticate` til å autentisere et [Tailscale](/configuration/endpoint/tailscale/)-endepunkt på nytt uten å logge ut.

#### 1.14.9

* App Store-versjonene for iOS og tvOS avviser `tun.loopback_address`
* Rettelser og forbedringer

#### 1.15.0-alpha.17

* Oppdatert tailscale til v1.106.3
* Rettelser og forbedringer

#### 1.14.8

* Rettelser og forbedringer

#### 1.15.0-alpha.16

* Rettelser og forbedringer

#### 1.14.7

* Rettelser og forbedringer

#### 1.15.0-alpha.15

* Rettelser og forbedringer

#### 1.14.6

* Rettelser og forbedringer

#### 1.15.0-alpha.14

* Fjernet støtten for go1.25 **1**
* Løst en konflikt mellom pakken for skrivebordsklienten og CLI-pakken på Linux **2**
* Oppdatert quic-go til v0.66.0
* Oppdatert tailscale til v1.106.1
* Rettelser og forbedringer

**1**:

Av hensyn til vedlikeholdet kreves minst Go 1.26.11 for å kompilere sing-box 1.15.0.

**2**:

Pakken for [skrivebordsklienten](/clients/desktop/) (`SFL`) på Linux har endret navn fra `sing-box` til `sfl` og installerer ikke lenger `/usr/bin/sing-box`. Eksisterende SFL-brukere må fjerne den gamle pakken `sing-box` én gang før de installerer den nye. Dataene til bakgrunnstjenesten i `/var/lib/sing-box-daemon` beholdes.

#### 1.14.5

* Oppdatert NaiveProxy til 154.0.8037.49-2
* Løst en konflikt mellom pakken for skrivebordsklienten og CLI-pakken på Linux **1**
* Rettelser og forbedringer

**1**:

Pakken for [skrivebordsklienten](/clients/desktop/) (`SFL`) på Linux har endret navn fra `sing-box` til `sfl` og installerer ikke lenger `/usr/bin/sing-box`. Eksisterende SFL-brukere må fjerne den gamle pakken `sing-box` én gang før de installerer den nye. Dataene til bakgrunnstjenesten i `/var/lib/sing-box-daemon` beholdes.

#### 1.15.0-alpha.13

* Rettelser og forbedringer

#### 1.14.4

* Rettelser og forbedringer

#### 1.15.0-alpha.12

* Rettelser og forbedringer

#### 1.15.0-alpha.11

* Rettelser og forbedringer

#### 1.14.3

* Rettelser og forbedringer

#### 1.15.0-alpha.10

* Rettelser og forbedringer

#### 1.15.0-alpha.9

* Oppdatert NaiveProxy til 154.0.8037.49-2
* Rettelser og forbedringer

#### 1.15.0-alpha.8

* Lagt til regelelementene `dns_server_address` og `dns_search_domain` **1**
* Rettelser og forbedringer

**1**:

Matcher serveradresser og søkedomener som DNS-serverne får fra systemet, DHCP eller VPN.

Se [Rutingsregel](/configuration/route/rule/#dns_server_address) og [DNS-regel](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Rettelser og forbedringer

#### 1.15.0-alpha.7

* Lagt til støtte for MASQUE-klienter og -servere **1**
* Lagt til støtte for HTTP/2, HTTP/3 og UDP i HTTP-proxyen **2**
* Lagt til støtte for å låse TLS til hele sertifikatet **3**
* Rettelser og forbedringer

**1**:

De nye endepunktene [MASQUE-klient](/configuration/endpoint/masque-client/) og [MASQUE-server](/configuration/endpoint/masque-server/) gir støtte for IP-proxy over HTTP (CONNECT-IP) med HTTP/1.1, HTTP/2 og HTTP/3, adressetildeling og ruteannonsering. De kan bruke den interne nettverksstakken eller et TUN-grensesnitt i systemet.

**2**:

Vi har skrevet om HTTP-proxyen. Innkommende og utgående HTTP-tilkoblinger støtter nå HTTP/2, HTTP/3 og videresending av UDP via CONNECT-UDP.

Utgående HTTP-tilkoblinger bruker nå HTTP/2 som standard og faller automatisk tilbake til HTTP/1.1. Konfigurasjoner med `path` eller `Host`-hodefeltet bruker fortsatt HTTP/1.1. Du kan aktivere HTTP/3 med alternativet `version`.

«MASQUE VPN» viser vanligvis til CONNECT-IP. Kombinasjonen av CONNECT og CONNECT-UDP er en utvidelse av HTTP-proxyfunksjonen. IETF bruker [MASQUE](https://datatracker.ietf.org/wg/masque/about/) som fellesbetegnelse for CONNECT-UDP og CONNECT-IP. Den tradisjonelle CONNECT-metoden for TCP-proxyer er ikke i seg selv en MASQUE-protokoll.

Se [Innkommende HTTP](/configuration/inbound/http/) og [Utgående HTTP](/configuration/outbound/http/).

**3**:

Med de nye TLS-alternativene `certificate_sha256` og `client_certificate_sha256` kan du låse tilkoblingen til SHA-256-hashverdien av hele sertifikatet. Disse kommer i tillegg til alternativene for å låse tilkoblingen til den offentlige nøkkelen.

Se [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Rettelser og forbedringer

#### 1.15.0-alpha.5

* Lagt til støtte for Tailcat **1**
* Rettelser og forbedringer

**1**:

[Tailcat](https://github.com/tailscale/tailcat) er dataplanet i Tailscale uten kontrollplanet. Det bruker punkt-til-punkt-tunneler med WireGuard som opprettes via DERP og støtter NAT-traversering.

Se [Innkommende Tailcat](/configuration/inbound/tailcat/) og [Utgående Tailcat](/configuration/outbound/tailcat/).

DERP-tjenesten kan verifisere Tailcat-klienter med de nye alternativene `verify_client_inbound` og `verify_client_key`. Se [DERP-tjeneste](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Rettelser og forbedringer

#### 1.14.1

* Rettelser og forbedringer

#### 1.15.0-alpha.3

* Betydelig bedre TUN-ytelse med en ny TCP/IP-stakk **1**
* Rettelser og forbedringer

**1**:

Fra og med 1.15.0 bruker sing-tun sin egen TCP/IP-stakk. Den gir betydelig høyere toppytelse, bedre energieffektivitet og lavere minnebruk enn alle tidligere implementeringer. Fjern alternativet `stack` for å ta den i bruk.

Alternativet `stack` er avviklet og fjernes i sing-box 1.17.0. Se [Migrering](/migration/#migrer-tun-stakk-migrate-tun-stack).

#### 1.15.0-alpha.1

* Implementert full støtte for `auto_redirect` på Android **1**
* Lagt til alternativet `on_demand` for endepunkter **2**
* Lagt til bufring av skriving til hurtigbufferfilen **3**
* Rettelser og forbedringer

**1**:

Android har nå full støtte for `auto_redirect` via den grafiske klientens tjeneste med rottilgang eller via et rotskall.

Se [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Endepunktet kan nå kobles fra ved behov.

Se [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN-klient](/configuration/endpoint/openvpn-client/#on_demand) og [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Se [Hurtigbufferfil](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Viktige endringer siden 1.13

* Klientene for iOS og tvOS er tilbake i [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Lagt til støtte for OpenVPN-klienter og -servere **2**
* Lagt til støtte for OpenConnect-klienter **3**
* Lagt til støtte for Snell-protokollen **4**
* Lagt til støtte for videresending på lag 3 og en ny bridge-outbound **5**
* Lagt til støtte for nettverksnavnerom **6**
* Lansert API-tjenesten for sing-box, Dashboard og fjernstyring **7**
* Lagt til kommandoen `api` **8**
* Lagt til USB/IP-tjenester **9**
* Lagt til Hysteria Realm-tjenesten og støtte for NAT-traversering i Hysteria2 **10**
* Lagt til etterligning av QUIC-fingeravtrykket til Chrome, BBR-profil, tilfeldige intervaller mellom portbytter og gecko-obfuskering i Hysteria2 **11**
* Lagt til DNS-regelhandlingen `evaluate`, felt for å matche svar og parallell evaluering av DNS-svar **12**
* `ip_version` og `query_type` gjelder nå også for interne DNS-oppslag **13**
* Avklart hvordan regelsett matches i tilfeller der virkemåten var udefinert **14**
* Lagt til optimistisk DNS-hurtigbuffer **15**
* Lagt til alternativer for tidsavbrudd ved DNS-spørringer **16**
* Lagt til en DNS-server for mDNS og DNS-regelelementet `preferred_by` **17**
* Lagt til regelelementene `source_mac_address` og `source_hostname` **18**
* TUN har nå en konfigurerbar DNS-modus og fanger som standard opp DNS-trafikken på grensesnittet **19**
* Lagt til nye alternativer for UDP-NAT **20**
* Lagt til støtte for `sniff` ved forhåndsmatching **21**
* Samlet HTTP-klientene i én felles klient **22**
* Samordnet parametrene for HTTP/2 og QUIC **23**
* Omstrukturert ACME-støtten til et system med sertifikatleverandører **24**
* Lagt til sertifikatleverandører for Cloudflare Origin CA og Tailscale **25**
* Lagt til TLS-spoofing **26**
* Lagt til TLS-motorer for Windows og Apple og en HTTP-motor for Apple **27**
* Lagt til støtte for Tailscales SSH-server og Taildrop **28**
* Lagt til støtte for JSON Schema **29**
* Lagt til støtte for flere tagger og `initial_path` i regelsett **30**
* Lagt til regelelementet `package_name_regex` for rutingsregler, DNS-regler og hodeløse regler
* Lagt til DNS-regelelementene `query_client_subnet` og `query_dnssec` og alternativet `remove_client_subnet` for DNS-regelhandlinger
* Lagt til alternativer for chiffer, MAC og nøkkelutvekslingsalgoritme for utgående SSH
* Lagt til en inbound for cloudflared
* Lagt til TUN-alternativene `include_mac_address` og `exclude_mac_address`
* Lagt til TLS-alternativet `handshake_timeout`
* Lagt til alternativene `listen_port` og `accept_search_domain` for Tailscale
* Kommentarer beholdes ved formatering
* Fjernet [avviklede funksjoner](/deprecated/) som avtalt
* Lansert [sing-box for Desktop](/clients/desktop/) for Windows og Linux **31**
* Lagt til en versjon for iOS-enheter med jailbreak **32**
* Klientene for Apple, Android og datamaskiner har fått autofullføring i JSON-redigereren, rapporter om strømforbruk, kryptering ved eksport av rapporter og en forbedret oppdateringsfunksjon
* Lagt til utgivelseskanalene beta, testing og oldstable for Linux-pakker og Docker **33**
* Fjernet støtten for go1.24 **34**
* Oppdatert quic-go til v0.61.0
* Oppdatert gVisor til 20260727.0
* Oppdatert Tailscale til v1.102.1
* Oppdatert uTLS til v1.8.7
* Oppdatert NaiveProxy til v150.0.7871.63-2

**1**:

Klientene for Apple-plattformer er flyttet til en ny Apple-utviklerkonto. Klientene for iOS og tvOS er igjen tilgjengelige i App Store under navnet sing-box MT. Brukere av den forrige App Store-versjonen (sing-box VT) må installere den nye appen.

På grunn av begrensninger i apprettighetene tilbys ikke SFM lenger i App Store for macOS. Bruk [den frittstående versjonen](/clients/apple/#last-ned-frittstående-versjon-for-macos-download-macos-standalone-version) i stedet. Profiler og innstillinger fra den forrige appen overføres ikke. Se [Migrering](/migration/#migrer-data-for-den-frittstående-macos-klienten-migrate-the-macos-standalone-client-data).

**2**:

De nye endepunktene [OpenVPN-klient](/configuration/endpoint/openvpn-client/) og [OpenVPN-server](/configuration/endpoint/openvpn-server/) er kompatible med vanlige OpenVPN-klienter og -servere. De støtter statisk nøkkelmodus, eldre chiffere og hashfunksjoner, OpenVPN-kompatible sertifikatkontroller og alternativer for tunneladressering, MSS-beregning, repetisjonsvinduer, tidtakere og reforhandling av TLS. Den nye [DNS-serveren for OpenVPN](/configuration/dns/server/openvpn/) bruker DNS-alternativer som OpenVPN-serverne sender ut. Interaktiv klientautentisering er tilgjengelig i de grafiske klientene for sing-box og i [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Det nye endepunktet [OpenConnect-klient](/configuration/endpoint/openconnect/) støtter VPN-servere fra Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure og Juniper Network Connect. Det støtter også enkeltpålogging (SSO) for AnyConnect, eksisterende autentiseringsøkter, OIDC Bearer-autentisering, AnyConnect-komprimering og Fortinet-vertskontroll via [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Den nye [DNS-serveren for OpenConnect](/configuration/dns/server/openconnect/) bruker resolverne som serveren sender ut for delt DNS. Interaktiv autentisering er tilgjengelig i de grafiske klientene for sing-box og i [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge mener at lukket kildekode og begrenset utbredelse kan holde [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) skjult. I 2026 er det allerede umulig. Snell har fortsatt fordeler som andre protokoller med tilsynelatende tilfeldig trafikk mangler, blant annet multipleksing med full TCP-semantikk og mulighet til å variere trafikkmønsteret. For å slippe å finne opp hjulet på nytt har vi derfor [implementert Snell i Go](https://github.com/SagerNet/sing-snell). Vi støtter alle funksjoner unntatt QUIC-proxyen i v5, følger den offisielle implementasjonen så tett som mulig og leverer minst like god ytelse.

Se [Innkommende Snell](/configuration/inbound/snell/) og [Utgående Snell](/configuration/outbound/snell/).

**5**:

Vi har bygd videre på støtten for ICMP-proxyer fra sing-box 1.13.0. TCP- og UDP-trafikk fra inbounds på lag 3 (TUN, WireGuard og Tailscale) kan nå videresendes direkte til WireGuard- og Tailscale-endepunkter på lag 3 uten konvertering til lag 4.

Den nye [`bridge`](/configuration/outbound/bridge/)-outbounden tilsvarer `direct` på lag 3. Den videresender trafikk på lag 3 (TCP, UDP og ICMP) fra et TUN-grensesnitt eller andre endepunkter på lag 3 direkte ut via et nettverksgrensesnitt. Dette krever utvidede rettigheter og støttes på Linux, macOS, Windows (via WinDivert), Android med rottilgang og iOS med jailbreak. Den fungerer også med rutingsregelelementet [`preferred_by`](/configuration/route/rule/#preferred_by).

Se [Forhåndsmatching](/configuration/shared/pre-match/).

**6**:

Det nye alternativet [`network_namespaces`](/configuration/network-namespace/) definerer nettverksnavnerom på Linux for inbounds og outbounds. Du henviser til dem med en tagg i det nye TUN-feltet [`netns`](/configuration/inbound/tun/#netns) eller i de eksisterende `netns`-feltene under [Listen-felt](/configuration/shared/listen/#netns) og [Dial-felt](/configuration/shared/dial/#netns).

Typen [`unshare`](/configuration/network-namespace/unshare/) oppretter navnerommet ved oppstart uten å kreve rottilgang. En sing-box-instans uten rottilgang kan opprette et TUN-grensesnitt (med `auto_route` og `auto_redirect`) i et navnerom som du kan gå inn i med `nsenter`.

**7**:

Den nye [API-tjenesten for sing-box](/configuration/service/api/) er en gRPC-server som lar deg overvåke og styre sing-box-instansen som kjører. Den gir tilgang til samme grensesnitt som de grafiske klientene bruker lokalt, med tjenestestatus, logger, outbound-grupper (valg og URL-tester), Clash-modus, tilkoblingssporing og verktøy for blant annet testing av nettverkskvalitet, STUN-tester og Tailscale-operasjoner. Med alternativet [`dashboard`](/configuration/service/api/#dashboard) kan den også laste ned, oppdatere og tilby [sing-box-dashboard](/configuration/service/api/#dashboard) direkte på porten den lytter på.

De grafiske klientene kan fjernstyre sing-box-instanser som kjører API-tjenesten. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) er en ny nettklient for API-tjenesten med omtrent samme brukeropplevelse som de grafiske klientene. En offentlig instans er tilgjengelig på <http://sing-box-dashboard.sagernet.org> (snarvei via dash.sing-box.app).

**8**:

Den nye kommandoen `sing-box api` er en kommandolinjeklient for [API-tjenesten](/configuration/service/api/) og tilbyr de samme funksjonene som de grafiske klientene og Dashboard.

**9**:

De nye tjenestene [USB/IP-server](/configuration/service/usbip-server/) og [USB/IP-klient](/configuration/service/usbip-client/) eksporterer og importerer USB-enheter via [USB/IP-protokollen](https://usbip.sourceforge.net/). De bygger på [sing-usbip](https://github.com/SagerNet/sing-usbip), som gjør det mulig å koble til og fra enheter under drift og samtidig bevarer kompatibiliteten med standard USB/IP. Du kan eksportere lokale enheter valgt i konfigurasjonen (`provider: default`) fra kommandolinjen på Linux, Windows og macOS. Det krever utvidede rettigheter. På macOS må du i tillegg kompilere med CGO og deaktivere System Integrity Protection. Med `provider: dynamic` leverer de grafiske klientene eller [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) enhetene via API-tjenesten mens programmet kjører.

**10**:

Den nye [Hysteria Realm-tjenesten](/configuration/service/hysteria-realm/) formidler kontakt mellom klienter og servere for NAT-traversering i Hysteria2. Hysteria2-servere bak NAT registrerer seg hos tjenesten med det nye inbound-feltet [`realm`](/configuration/inbound/hysteria2/#realm). Klientene kobler seg til serverne via tjenesten med det nye outbound-feltet [`realm`](/configuration/outbound/hysteria2/#realm). [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) begrenser tilkoblingene til tjenesten til én IP-versjon, og [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) opprettholder en UDP-porttilordning på den lokale gatewayen via UPnP eller NAT-PMP.

**11**:

Hysteria2-klienter etterligner nå som standard QUIC-håndtrykket til Chrome. Det gjør det vanskeligere å identifisere trafikken ut fra håndtrykkets fingeravtrykk. Siden Chrome ikke oppgir støtte for Ed25519, vil håndtrykket mislykkes med servere som bruker Ed25519-sertifikater. Se [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Vi har også lagt til [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) og [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) samt `gecko` som et nytt alternativ til `salamander` for obfuskering av QUIC-trafikk. Du kan konfigurere [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) og [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Feltene for svarmatching ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) og [`response_extra`](/configuration/dns/rule/#response_extra)) sammenlignes med det evaluerte DNS-svaret. Det nye feltet [`match_response`](/configuration/dns/rule/#match_response) styrer om de brukes, og en foregående DNS-regelhandling av typen [`evaluate`](/configuration/dns/rule_action/#evaluate) fyller dem ut. En [`respond`](/configuration/dns/rule_action/#respond)-handling kan også returnere det evaluerte svaret direkte.

`evaluate` kan tilordne hvert svar en `tag` slik at flere evaluerte svar kan være tilgjengelige samtidig og velges med taggede `match_response`-regler. Med det nye feltet [`race`](/configuration/dns/rule_action/#race) kan regler som avhenger av svar, konkurrere parallelt. Den første regelen som matcher, trer i kraft, og de resterende spørringene avbrytes. Alternativet `speculative` kan starte `evaluate`- og `route`-spørringer mens reglene fortsatt venter på svar.

De eldre adressefilterfeltene (`ip_cidr` og `ip_is_private` uten `match_response`) i DNS-regler, det eldre alternativet `strategy` for DNS-regelhandlinger og det eldre DNS-regelelementet `rule_set_ip_cidr_accept_empty` er dermed avviklet. Alle tre fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-adressefilterfelt-til-svarmatching-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` og `query_type` i DNS-regler og `query_type` i regelsett de henviser til, gjelder nå hver gang en DNS-regel evalueres. Dette omfatter også interne domeneoppslag som ikke er rettet mot en bestemt DNS-server (for eksempel rutingsregelhandlingen `resolve` uten angitt `server`). Det er ikke lenger mulig å kombinere disse feltene i samme DNS-konfigurasjon med noen av de eldre DNS-feltene som ble avviklet i punkt **12**. Slike konfigurasjoner avvises ved oppstart. Se [Migrering](/migration/#endringer-i-virkemåte-for-ip_version-og-query_type-i-dns-regler-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Matching av regelsett har alltid vært beskrevet som en sammenslåing der feltene i regelsettets regler inngår i regelen som henviser til settet. Dette er bare intuitivt når regelsettet inneholder én enkelt `default`-regel uten `invert`. Sammenslåing er nå begrenset til akkurat dette tilfellet. Alle andre regelsett behandles som et `other field` som gir treff når minst én av reglene i settet gir treff på egen hånd. Den tidligere virkemåten i tilfellene vi har rettet, var i praksis udefinert, ulogisk og vanskelig å forstå. Vi anser derfor endringen som bakoverkompatibel, med unntak av konfigurasjoner som fungerte uten at den som skrev dem, forsto hvorfor.

**15**:

Den optimistiske DNS-hurtigbufferen returnerer et utløpt svar umiddelbart og oppdaterer det i bakgrunnen. Det forkorter de lengste svartidene ved gjentatte spørringer. Aktiver funksjonen med [`optimistic`](/configuration/dns/#optimistic) i DNS-alternativene. Det nye alternativet [`store_dns`](/configuration/experimental/cache-file/#store_dns) for hurtigbufferfilen lar deg beholde innholdet ved omstart. Du kan også angi [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) for hver spørring i DNS-regelhandlinger og rutingsregelhandlingen `resolve`.

DNS-alternativet `independent_cache` og hurtigbufferfilalternativet `store_rdrc` (erstattet av `store_dns`) er dermed avviklet. Begge fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-uavhengig-dns-hurtigbuffer-migrate-independent-dns-cache).

**16**:

Lagt til [`dns.timeout`](/configuration/dns/#timeout), som kan overstyres for hver spørring via en [DNS-regelhandling](/configuration/dns/rule_action/#timeout) eller [rutingsregelhandlingen `resolve`](/configuration/route/rule_action/#timeout), samt feltet `timeout` i [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Den nye [DNS-serveren for mDNS](/configuration/dns/server/mdns/) sender spørringer via multikasting på lokalnettet. Den [lokale DNS-serveren](/configuration/dns/server/local/) som brukes som standard, håndterer også oppslag for `*.local.` og omvendte oppslag for link-lokale IPv4- og IPv6-adresser. Med det nye alternativet [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) besvares oppslag for vertsnavn med én etikett via [naboresolveren](/configuration/shared/neighbor/).

Det nye DNS-regelelementet [`preferred_by`](/configuration/dns/rule/#preferred_by) matcher domener som de oppførte DNS-serverne foretrekker å slå opp. Servertypene `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` og `resolved` støttes.

**18**:

Nye regelelementer for å matche enheter på lokalnettet etter MAC-adresse og vertsnavn via [nabooppslag](/configuration/shared/neighbor/). Støttes på Linux og macOS samt i de grafiske klientene for Android og macOS.

Se [Rutingsregel](/configuration/route/rule/#source_mac_address) og [DNS-regel](/configuration/dns/rule/#source_mac_address).

**19**:

Lagt til [`dns_mode`](/configuration/inbound/tun/#dns_mode) og [`dns_address`](/configuration/inbound/tun/#dns_address) for TUN-inbound. Standardmodusen `hijack` bruker nå plattformens egen løsning for å angi DNS på grensesnittet (`systemd-resolved` på Linux og DNS per grensesnitt på Windows og Apple-plattformer). Den setter også opp avskjæring av DNS-trafikk på systemnivå med en `iproute2`-regel på Linux, DNAT i nftables når `auto_redirect` er aktivert, og WFP-filtre på Windows når `strict_route` er aktivert.

**20**:

De nye [UDP-NAT](/configuration/shared/udp-nat/)-feltene [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) og [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) styrer NAT-tilordning, filtrering og maksimalt antall UDP-NAT-økter for TUN- og TProxy-inbounds og WireGuard-endepunktet.

**21**:

Handlingen `sniff` fungerer nå ved forhåndsmatching av UDP-tilkoblinger.

Se [Forhåndsmatching](/configuration/shared/pre-match/#sniff).

**22**:

Det nye toppnivåalternativet [`http_clients`](/configuration/shared/http-client/) definerer gjenbrukbare HTTP-klienter med motor, versjon, tilkoblingsinnstillinger, TLS og parametere for HTTP/2 og QUIC. Komponenter som sender HTTP-forespørsler, godtar nå et innebygd HTTP-klientobjekt eller taggen til en oppføring i `http_clients`. Dette gjelder eksterne regelsett, sertifikatleverandørene ACME og Cloudflare Origin CA samt `verify_client_url` i DERP. Objektet eller taggen erstatter tilkoblings- og TLS-feltene som tidligere var innebygd i hver komponent.

[`route.default_http_client`](/configuration/route/#default_http_client) velger standardklienten for eksterne regelsett. Den eldre reserveløsningen, der standard-outbound brukes når `http_clients` er helt tom, er avviklet og fjernes i sing-box 1.16.0 sammen med det eldre alternativet `download_detour` for eksterne regelsett.

**23**:

Parametrene for [HTTP/2](/configuration/shared/http2/) og [QUIC](/configuration/shared/quic/) er nå felles for QUIC-baserte outbounds ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) og [TUIC](/configuration/outbound/tuic/)) og HTTP-klienter som bruker HTTP/2 eller HTTP/3.

Justeringsfeltene `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` og `disable_mtu_discovery` i Hysteria v1 er dermed avviklet og fjernes i sing-box 1.16.0.

**24**:

De innebygde ACME-alternativene i TLS er avviklet og erstattet av et system med [sertifikatleverandører](/configuration/shared/certificate-provider/) som du henviser til via det nye TLS-feltet [`certificate_provider`](/configuration/shared/tls/#certificate_provider). [ACME](/configuration/shared/certificate-provider/acme/)-leverandøren har fått alternativene `account_key`, `key_type`, `profile` (inkludert sertifikater for IP-adresser) og `http_client`. Leverandører av [DNS-01-utfordringer](/configuration/shared/dns01_challenge/) har fått alternativene `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` og `override_domain`. Se [Migrering](/migration/#migrer-innebygd-acme-til-sertifikatleverandør-migrate-inline-acme-to-certificate-provider).

**25**:

Se [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) og [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Lagt til feltene [`spoof`](/configuration/shared/tls/#spoof) og [`spoof_method`](/configuration/shared/tls/#spoof_method) for utgående TLS og feltene [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) og [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) for rutingsregelhandlinger. Når funksjonen er aktivert, sendes en falsk ClientHello med et tillatt SNI-navn før det ekte håndtrykket for å villede mellomliggende enheter som filtrerer på SNI. Dette krever `CAP_NET_RAW` og `CAP_NET_ADMIN` eller rottilgang på Linux og macOS og administratorrettigheter på Windows (ARM64 støttes ikke).

**27**:

Med den nye verdien `windows` for [`engine`](/configuration/shared/tls/#engine) i utgående TLS går TLS-håndtrykket gjennom Schannel via SSPI på Windows-bygg 17763 eller nyere.

Med den nye verdien `apple` for `engine` i utgående TLS går TLS-håndtrykket gjennom `Network.framework`. Med den nye verdien `apple` for [HTTP-klientens `engine`](/configuration/shared/http-client/#engine) går HTTP-forespørsler gjennom `NSURLSession`.

**28**:

Det nye feltet [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) starter en Tailscale SSH-server på port 22 i tailnettet. SSH-tilgangslisten i administrasjonskonsollen til Tailscale styrer tilgangen.

[Tailscale](/configuration/endpoint/tailscale/)-endepunkter støtter nå også [Taildrop](https://tailscale.com/kb/1106/taildrop). Mottatte filer lagres i mappen angitt i [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Du kan sende og administrere filer via de grafiske klientene, Dashboard eller kommandoen `sing-box api`.

**29**:

sing-box tilbyr nå et [JSON Schema](/configuration/schema/) for konfigurasjonen slik at kompatible redigeringsprogrammer kan tilby autofullføring og validering. Du kan velge skjemaet som følger med dokumentasjonen, med det nye toppnivåfeltet `$schema`. Den nye kommandoen `sing-box schema` genererer et skjema som samsvarer med den gjeldende binærfilen og byggetaggene.

**30**:

Feltet [`tag`](/configuration/rule-set/#tag) for regelsett godtar nå en liste med tagger slik at du kan definere flere regelsett med de samme øvrige alternativene på én gang. Plassholderen `{tag}` i `path` eller `url` erstattes med hver enkelt tagg. Det nye alternativet [`initial_path`](/configuration/rule-set/#initial_path) angir startinnholdet for eksterne regelsett.

**31**:

Den nye klienten [sing-box for Desktop](/clients/desktop/) gir samme brukeropplevelse som de andre offisielle grafiske klientene for sing-box. Den er tilgjengelig for Windows 10 og nyere (x64 / x86 / arm64) og Linux (x64 / arm64 / armv7l) via [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

En ny versjon av iOS-klienten [sing-box for Apple](/clients/apple/) for enheter med jailbreak er tilgjengelig som en `.deb`-pakke for iOS 15.0 og nyere med rootless jailbreak på [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Denne versjonen kan kjøre en [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) på enheten og støtter [prosessmatching](/configuration/route/rule/#process_name) i rutings- og DNS-regler. Disse funksjonene er ikke tilgjengelige i versjonene fra App Store og TestFlight.

**33**:

Linux-pakker og Docker-avbildninger publiseres nå i fire kanaler. `sing-box` / `latest` følger den stabile utgaven, `sing-box-beta` / `latest-beta` følger forhåndsutgaven av neste stabile versjon, `sing-box-testing` / `latest-testing` følger testgrenen og `sing-box-oldstable` / `latest-oldstable` følger den forrige stabile grenen.

**34**:

Av hensyn til vedlikeholdet kreves minst Go 1.25 for å kompilere sing-box 1.14.0.

#### 1.14.0-rc.5

* Rettelser og forbedringer

#### 1.13.21

* Rettelser og forbedringer

#### 1.14.0-rc.4

* Rettelser og forbedringer

#### 1.13.20

* Rettelser og forbedringer

#### 1.14.0-rc.2

* Flyttet klientene for Apple-plattformer til en ny Apple-utviklerkonto **1**
* Rettelser og forbedringer

**1**:

Profiler og innstillinger overføres ikke til den frittstående klienten for macOS. Se [Migrering](/migration/#migrer-data-for-den-frittstående-macos-klienten-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Rettelser og forbedringer

#### 1.13.19

* Rettelser og forbedringer

#### 1.14.0-beta.16

* Rettelser og forbedringer

#### 1.14.0-beta.15

* Lagt til kommandoen `api` **1**
* Lagt til støtte for Taildrop **2**
* Lagt til alternativet `listen_port` for Tailscale-endepunktet
* Rettelser og forbedringer

**1**:

Den nye kommandoen `sing-box api` er en kommandolinjeklient for [API-tjenesten](/configuration/service/api/) og tilbyr de samme funksjonene som de grafiske klientene og Dashboard.

**2**:

[Tailscale](/configuration/endpoint/tailscale/)-endepunkter støtter nå [Taildrop](https://tailscale.com/kb/1106/taildrop), fildelingsfunksjonen i Tailscale. Mottatte filer lagres i mappen angitt med det nye alternativet [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (som standard `Taildrop`). Du kan sende og administrere filer via de grafiske klientene, Dashboard eller den nye kommandoen `sing-box api`.

#### 1.14.0-beta.14

* Rettelser og forbedringer

#### 1.13.18

* Oppdatert naiveproxy til v150.0.7871.63-1
* Rettelser og forbedringer

#### 1.14.0-beta.10

* Rettelser og forbedringer

#### 1.14.0-beta.7

* Lagt til etterligning av QUIC-fingeravtrykket til Chrome i Hysteria2 **1**
* Oppdatert quic-go til v0.61.0
* Oppdatert tailscale til v1.102.1
* Oppdatert gvisor til 20260727.0
* Rettelser og forbedringer

**1**:

Hysteria2-klienter etterligner nå som standard QUIC-håndtrykket til Chrome. Det gjør det vanskeligere å identifisere trafikken ut fra håndtrykkets fingeravtrykk. Siden Chrome ikke oppgir støtte for Ed25519, vil håndtrykket mislykkes med servere som bruker Ed25519-sertifikater. Se [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Klientmetadata utelates nå som standard fra AnyTLS-forespørsler **1**
* Oppdatert naiveproxy til v150.0.7871.63-1
* Rettelser og forbedringer

**1**:

Vi har oppdaget at AnyTLS-klienten laster opp metadata som **serveren med åpen kildekode ikke bruker**. Det er meldt om leverandører som bruker disse opplysningene til å profilere og forskjellsbehandle brukere. Vi lar nå feltet stå tomt som standard, og du kan tilpasse det selv. Se [Klientmetadata for AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Klientmetadata utelates nå som standard fra AnyTLS-forespørsler **1**
* Rettelser og forbedringer

**1**:

Vi har oppdaget at AnyTLS-klienten laster opp metadata som **serveren med åpen kildekode ikke bruker**. Det er meldt om leverandører som bruker disse opplysningene til å profilere og forskjellsbehandle brukere. Vi lar nå feltet stå tomt som standard, og du kan tilpasse det selv. Se [Klientmetadata for AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Rettelser og forbedringer

#### 1.13.15

* Rettelser og forbedringer

#### 1.14.0-beta.2

* Lagt til støtte for [JSON Schema](/configuration/schema/) **1**
* Rettelser og forbedringer

**1**:

sing-box tilbyr nå et JSON Schema for konfigurasjonen slik at kompatible redigeringsprogrammer kan tilby autofullføring og validering. Du kan velge skjemaet som følger med dokumentasjonen, med det nye toppnivåfeltet `$schema`. Den nye kommandoen `sing-box schema` genererer et skjema som samsvarer med den gjeldende binærfilen og byggetaggene.

Vi har også forbedret JSON-redigereren i de grafiske klientene for macOS, Android, Windows og Linux og lagt til støtte for skjemabasert autofullføring.

#### 1.14.0-beta.1

* Avklart hvordan regelsett matches i tilfeller der virkemåten var udefinert **1**
* Lagt til støtte for parallell evaluering av DNS-svar **2**
* Rettelser og forbedringer

**1**:

Matching av regelsett har alltid vært beskrevet som en sammenslåing der feltene i regelsettets regler inngår i regelen som henviser til settet. Dette er bare intuitivt når regelsettet inneholder én enkelt `default`-regel uten `invert`. Sammenslåing er nå begrenset til akkurat dette tilfellet. Alle andre regelsett behandles som et `other field` som gir treff når minst én av reglene i settet gir treff på egen hånd. Den tidligere virkemåten i tilfellene vi har rettet, var i praksis udefinert, ulogisk og vanskelig å forstå. Vi anser derfor endringen som bakoverkompatibel, med unntak av konfigurasjoner som fungerte uten at den som skrev dem, forsto hvorfor.

**2**:

Handlingen [`evaluate`](/configuration/dns/rule_action/#evaluate) kan nå tilordne hvert svar en `tag` slik at flere evaluerte svar kan være tilgjengelige samtidig og velges med taggede [`match_response`](/configuration/dns/rule/#match_response)-regler. Med det nye feltet [`race`](/configuration/dns/rule_action/#race) kan regler som avhenger av svar, konkurrere parallelt. Den første regelen som matcher, trer i kraft, og de resterende spørringene avbrytes. Det nye alternativet `speculative` kan starte `evaluate`- og `route`-spørringer mens reglene fortsatt venter på svar. Dette reduserer ventetiden, men kan føre til at enkelte spørringer blir overflødige.

#### 1.14.0-alpha.50

* Forbedret kompatibiliteten med andre OpenVPN-implementeringer **1**
* Forbedret kompatibiliteten med andre OpenConnect-implementeringer **2**
* Lagt til støtte for Fortinet-vertskontroll **3**
* Rettelser og forbedringer

**1**:

OpenVPN-klienten og -serveren fungerer nå med flere eksisterende oppsett takket være støtte for statisk nøkkelmodus, flere eldre chiffere og hashfunksjoner samt OpenVPN-kompatible kontroller av sertifikatformål, nøkkelbruk, utvidet nøkkelbruk og sertifikatprofil. De støtter også flere OpenVPN-alternativer for tunneladressering, MSS-beregning, repetisjonsvinduer, tidtakere og reforhandling av TLS. Den nye [DNS-serveren for OpenVPN](/configuration/dns/server/openvpn/) kan bruke både moderne og eldre DNS-alternativer som OpenVPN-serverne sender ut. Serveren i sing-box kan sende ut begge variantene.

**2**:

OpenConnect-klienten støtter nå eksisterende autentiseringsøkter, OIDC Bearer-autentisering, flere identitetsfelt for plattformen og AnyConnect på mobil, AnyConnect-komprimering og innstillinger for MTU, DPD, tidspunkt for ny tilkobling, TCP-keepalive, TLS-tillit og sertifikatlåsing. Den nye [DNS-serveren for OpenConnect](/configuration/dns/server/openconnect/) kan bruke resolvere som serveren sender ut for delt DNS, og generelle resolvere når dette er aktivert.

**3**:

Endepunktet [OpenConnect-klient](/configuration/endpoint/openconnect/) kan nå sende inn resultatene av Fortinet-vertskontrollen med det nye alternativet [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Lagt til støtte for enkeltpålogging i AnyConnect **1**
* Lagt til støtte for Linux i [skrivebordsklienten](/clients/desktop/) **2**
* Rettelser og forbedringer

**1**:

Endepunktet [OpenConnect-klient](/configuration/endpoint/openconnect/) støtter nå enkeltpålogging (SSO) på Cisco AnyConnect-servere via de grafiske klientene for sing-box.

**2**:

Klienten [sing-box for Desktop](/clients/desktop/) er nå tilgjengelig for Linux (x64 / arm64 / armv7l) på [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Lagt til støtte for OpenVPN-klienter og -servere **1**
* Lagt til støtte for OpenConnect-klienter **2**
* Rettelser og forbedringer

**1**:

De nye endepunktene [OpenVPN-klient](/configuration/endpoint/openvpn-client/) og [OpenVPN-server](/configuration/endpoint/openvpn-server/) er kompatible med vanlige OpenVPN-klienter og -servere. Interaktiv klientautentisering er tilgjengelig i de grafiske klientene for sing-box og i [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Det nye endepunktet [OpenConnect-klient](/configuration/endpoint/openconnect/) støtter VPN-servere fra Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure og Juniper Network Connect. Interaktiv autentisering er tilgjengelig i de grafiske klientene for sing-box og i [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Lagt til støtte for flere tagger i regelsett **1**
* Lagt til nye alternativer for UDP-NAT **2**
* Rettelser og forbedringer

**1**:

Feltet [`tag`](/configuration/rule-set/#tag) for regelsett godtar nå en liste med tagger slik at du kan definere flere regelsett med de samme øvrige alternativene på én gang. Plassholderen `{tag}` i `path` eller `url` erstattes med hver enkelt tagg.

**2**:

De nye [UDP-NAT](/configuration/shared/udp-nat/)-feltene [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) og [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) styrer NAT-tilordning, filtrering og maksimalt antall UDP-NAT-økter for TUN- og TProxy-inbounds og WireGuard-endepunktet.

#### 1.14.0-alpha.45

* Forbedret Windows-klienten **1**
* Rettelser og forbedringer

**1**:

[Windows-klienten](/clients/desktop/) har nå en oppdateringsfunksjon og støtter deling av sing-box-profiler og JSON-filer via Windows. Vi har også rettet feil i Tailscale SSH-terminalen. [Tailscale SSH-serveren](/configuration/endpoint/tailscale/#ssh_server) kan nå åpne økter for alle lokale brukere i den grafiske klienten. Kommandolinjeklienten er fortsatt begrenset til brukeren som kjører sing-box. Konfigurasjoner som krever rettigheter uten tilknytning til nettverk, avvises nå som standard. De kan tillates ved å aktivere en usikker modus.

#### 1.14.0-alpha.44

* Lansert vår [nye Windows-klient](/clients/desktop/) **1**
* Rettelser og forbedringer

**1**:

Den nye [Windows-klienten](/clients/desktop/) gir samme brukeropplevelse som de andre offisielle grafiske klientene for sing-box. Den er tilgjengelig for Windows 10 og nyere (x64 / x86 / arm64) som et installasjonsprogram på [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Lagt til støtte for nettverksnavnerom **1**
* Rettelser og forbedringer

**1**:

Det nye alternativet [`network_namespaces`](/configuration/network-namespace/) definerer nettverksnavnerom på Linux for inbounds og outbounds. Du henviser til dem med en tagg i det nye TUN-feltet [`netns`](/configuration/inbound/tun/#netns) eller i de eksisterende `netns`-feltene under [Listen-felt](/configuration/shared/listen/#netns) og [Dial-felt](/configuration/shared/dial/#netns).

Typen [`unshare`](/configuration/network-namespace/unshare/) oppretter navnerommet ved oppstart uten å kreve rottilgang. En sing-box-instans uten rottilgang kan opprette et TUN-grensesnitt (med `auto_route` og `auto_redirect`) i et navnerom som du kan gå inn i med `nsenter`.

#### 1.14.0-alpha.42

* Rettelser og forbedringer

#### 1.14.0-alpha.41

* Lagt til støtte for bridge på Windows **1**
* Lagt til støtte for `preferred_by` i bridge **2**
* Lagt til mulighet for å begrense IP-versjonen for Hysteria2 Realm **3**
* Lagt til porttilordning for Hysteria2 Realm **4**
* Rettelser og forbedringer

**1**:

[`bridge`](/configuration/outbound/bridge/)-outbound støttes nå på Windows via WinDivert og krever administratorrettigheter.

**2**:

[`bridge`](/configuration/outbound/bridge/)-outbound fungerer nå med rutingsregelelementet [`preferred_by`](/configuration/route/rule/#preferred_by). Vi anbefaler å bruke `preferred_by` som vilkår i `route`-regelen. Det gir bare treff ved [forhåndsmatching](/configuration/shared/pre-match/) og utelukker lokale adresser som ikke kan rutes.

**3**:

Det nye feltet [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) for inbounds og outbounds begrenser tilkoblinger til Realm-tjenesten til én IP-versjon. Dette gjelder STUN, åpning av hull i NAT og den resulterende QUIC-stien.

**4**:

Det nye feltet [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) for inbounds og outbounds opprettholder en UDP-porttilordning på den lokale gatewayen via UPnP eller NAT-PMP. Dette gjør det mer pålitelig å åpne hull i NAT bak gatewayer som støtter funksjonen.

#### 1.14.0-alpha.40

* Lagt til en bridge-outbound **1**
* Rettelser og forbedringer

**1**:

Den nye `bridge`-outbounden tilsvarer `direct` på lag 3. Den videresender trafikk på lag 3 (TCP, UDP og ICMP) fra et TUN-grensesnitt eller andre endepunkter på lag 3 direkte ut via et nettverksgrensesnitt uten konvertering til lag 4. Dette krever utvidede rettigheter og støttes på Linux, macOS, Android med rottilgang og iOS med jailbreak.

Se [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Lagt til støtte for videresending på lag 3 **1**
* Rettelser og forbedringer

**1**:

Vi har bygd videre på støtten for ICMP-proxyer fra sing-box 1.13.0. TCP- og UDP-trafikk fra inbounds på lag 3 (TUN, WireGuard og Tailscale) kan nå videresendes direkte til WireGuard- og Tailscale-endepunkter på lag 3 uten konvertering til lag 4.

Se [Forhåndsmatching](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Lagt til støtte for Snell-protokollen **1**
* Rettelser og forbedringer

**1**:

Surge mener at lukket kildekode og begrenset utbredelse kan holde [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) skjult. I 2026 er det allerede umulig. Snell har fortsatt fordeler som andre protokoller med tilsynelatende tilfeldig trafikk mangler, blant annet multipleksing med full TCP-semantikk og mulighet til å variere trafikkmønsteret. For å slippe å finne opp hjulet på nytt har vi derfor [implementert Snell i Go](https://github.com/SagerNet/sing-snell). Vi støtter alle funksjoner unntatt QUIC-proxyen i v5, følger den offisielle implementasjonen så tett som mulig og leverer minst like god ytelse.

Se [Innkommende Snell](/configuration/inbound/snell/) og [Utgående Snell](/configuration/outbound/snell/).

#### 1.13.14

* Rettelser og forbedringer

#### 1.14.0-alpha.33

* Lagt til en versjon for iOS-enheter med jailbreak **1**
* Rettelser og forbedringer

**1**:

En ny versjon av iOS-klienten [sing-box for Apple](/clients/apple/) for enheter med jailbreak er tilgjengelig som en `.deb`-pakke for iOS 15.0 og nyere med rootless jailbreak på [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Denne versjonen kan kjøre en [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) på enheten og støtter [prosessmatching](/configuration/route/rule/#process_name) (blant annet `process_name`, `process_path` og `user`) i rutings- og DNS-regler. Disse funksjonene er ikke tilgjengelige i versjonene fra App Store og TestFlight.

#### 1.14.0-alpha.32

* Lagt til støtte for Dashboard i API-tjenesten **1**
* Lagt til en USB/IP-tjeneste **2**
* Rettelser og forbedringer

**1**:

[API-tjenesten for sing-box](/configuration/service/api/) kan nå laste ned, oppdatere og tilby [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) direkte på porten den lytter på. Dette konfigureres med det nye alternativet [`dashboard`](/configuration/service/api/#dashboard).

**2**:

De nye tjenestene [USB/IP-server](/configuration/service/usbip-server/) og [USB/IP-klient](/configuration/service/usbip-client/) eksporterer og importerer USB-enheter via [USB/IP-protokollen](https://usbip.sourceforge.net/). De bygger på [sing-usbip](https://github.com/SagerNet/sing-usbip), som gjør det mulig å koble til og fra enheter under drift og samtidig bevarer kompatibiliteten med standard USB/IP. Du kan eksportere lokale enheter valgt i konfigurasjonen (`provider: default`) fra kommandolinjen på Linux, Windows og macOS. Det krever utvidede rettigheter. På macOS må du i tillegg kompilere med CGO og deaktivere System Integrity Protection. Med `provider: dynamic` leverer de grafiske klientene for macOS og Android eller [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) enhetene via API-tjenesten mens programmet kjører.

#### 1.14.0-alpha.31

* Rettelser og forbedringer

#### 1.14.0-alpha.30

* Lansert API-tjenesten for sing-box **1**
* Lansert fjernstyring på Apple-plattformer og Android **2**
* Lansert sing-box Dashboard **3**
* Rettelser og forbedringer

**1**:

Den nye [API-tjenesten for sing-box](/configuration/service/api/) er en gRPC-server som lar deg overvåke og styre sing-box-instansen som kjører. Den gir tilgang til samme grensesnitt som de grafiske klientene bruker lokalt, med tjenestestatus, logger, outbound-grupper (valg og URL-tester), Clash-modus, tilkoblingssporing og verktøy for blant annet testing av nettverkskvalitet, STUN-tester og Tailscale-operasjoner.

**2**:

De grafiske klientene for Apple-plattformer og Android kan nå fjernstyre sing-box-instanser som kjører API-tjenesten. Du administrerer eksterne servere (URL og hemmelig nøkkel) i innstillingene. Deretter kan du bytte mellom den lokale tjenesten og eksterne instanser på sidene for oversikt, logger, tilkoblinger, grupper og verktøy.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) er en ny nettklient for API-tjenesten med omtrent samme brukeropplevelse som de grafiske klientene. En offentlig instans er tilgjengelig på <http://sing-box-dashboard.sagernet.org> (snarvei via dash.sing-box.app).

#### 1.14.0-alpha.29

* Rettelser og forbedringer

#### 1.13.13

* Rettelser og forbedringer

#### 1.14.0-alpha.27

* Lagt til en Tailscale SSH-server **1**
* Rettelser og forbedringer

**1**:

Lagt til feltet [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) for [Tailscale](/configuration/endpoint/tailscale/)-endepunkter. Det starter en Tailscale SSH-server på port 22 i tailnettet. SSH-tilgangslisten i administrasjonskonsollen til Tailscale styrer tilgangen og knytter hver tilkobling til en lokal bruker. Virkemåten varierer mellom plattformer, og iOS og tvOS støttes ennå ikke. Verdien kan være `true` (tilsvarer `{ "enabled": true }`) eller et objekt som i tillegg angir [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) og [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Lagt til gecko-obfuskering i Hysteria2 **1**
* Rettelser og forbedringer

**1**:

Lagt til `gecko` som et nytt alternativ til `salamander` for obfuskering av QUIC-trafikk i [innkommende Hysteria2](/configuration/inbound/hysteria2/#obfstype) og [utgående Hysteria2](/configuration/outbound/hysteria2/#obfstype). Gecko støtter de konfigurerbare feltene [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (standardverdi 512) og [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (standardverdi 1200).

#### 1.14.0-alpha.25

* Trukket tilbake avviklingen av tilkoblingsfeltene for Tailscale-endepunkter og fjernet `control_http_client` **1**
* Rettelser og forbedringer

**1**:

Feltet `control_http_client` for [Tailscale](/configuration/endpoint/tailscale/)-endepunkter som ble innført i `1.14.0-alpha.13`, er fjernet. Avviklingen av [tilkoblingsfeltene](/configuration/endpoint/tailscale/#dial-felt-dial-fields) er trukket tilbake.

#### 1.13.12

* Oppdatert naiveproxy til v148.0.7778.96-1
* Rettelser og forbedringer

#### 1.14.0-alpha.22

* Lagt til Hysteria Realm-tjenesten og støtte for NAT-traversering i Hysteria2 **1**
* Rettelser og forbedringer

**1**:

Den nye [Hysteria Realm-tjenesten](/configuration/service/hysteria-realm/) formidler kontakt mellom klienter og servere for NAT-traversering i Hysteria2. Hysteria2-servere bak NAT registrerer seg hos tjenesten med det nye inbound-feltet [`realm`](/configuration/inbound/hysteria2/#realm). Klientene kobler seg til serverne via tjenesten med det nye outbound-feltet [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* TUN har nå en konfigurerbar DNS-modus og fanger som standard opp DNS-trafikken på grensesnittet **1**
* Lagt til en DNS-server for mDNS **2**
* Lagt til DNS-regelelementet `preferred_by` **3**
* Lagt til støtte for å slå opp vertsnavn via naboer på den lokale DNS-serveren **4**
* Oppdatert NaiveProxy til 148.0.7778.96-1
* Lagt til flere metoder for TLS-spoofing og støtte for rutingsregelhandlinger **5**
* Rettelser og forbedringer

**1**:

Lagt til [`dns_mode`](/configuration/inbound/tun/#dns_mode) og [`dns_address`](/configuration/inbound/tun/#dns_address) for TUN-inbound. Standardmodusen `hijack` bruker nå plattformens egen løsning for å angi DNS på grensesnittet (`systemd-resolved` på Linux og DNS per grensesnitt på Windows og Apple-plattformer). Den setter også opp avskjæring av DNS-trafikk på systemnivå med en `iproute2`-regel på Linux, DNAT i nftables når `auto_redirect` er aktivert, og WFP-filtre på Windows når `strict_route` er aktivert.

**2**:

Den nye [DNS-serveren for mDNS](/configuration/dns/server/mdns/) sender spørringer via multikasting på lokalnettet. Den [lokale DNS-serveren](/configuration/dns/server/local/) som brukes som standard, håndterer også oppslag for `*.local.` og omvendte oppslag for link-lokale IPv4- og IPv6-adresser.

**3**:

Det nye DNS-regelelementet [`preferred_by`](/configuration/dns/rule/#preferred_by) matcher domener som de oppførte DNS-serverne foretrekker å slå opp. Servertypene `hosts`, `local`, `mdns`, `tailscale` og `resolved` støttes. Eksemplene for [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) og [Resolved](/configuration/dns/server/resolved/) bruker nå dette regelelementet i stedet for den tidligere kombinasjonen `evaluate` + `ip_accept_any` + `respond`.

**4**:

Lagt til [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) for den lokale DNS-serveren. For suffiksene i listen (hvert av dem starter med `.`) besvares A- og AAAA-spørringer for vertsnavn med én etikett foran suffikset via [naboresolveren](/configuration/shared/neighbor/) i stedet for den overordnede serveren. Et eksempel er `[".", ".lan"]`.

**5**:

Lagt til [spoofingmetodene](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` og `wrong-timestamp` samt [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) og [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) for rutingsregelhandlinger. Du kan dermed konfigurere TLS-spoofing per regel uten TLS-innstillinger for utgående tilkoblinger.

#### 1.14.0-alpha.20

* Rettelser og forbedringer

#### 1.14.0-alpha.19

* Kommentarer beholdes ved formatering
* Lagt til alternativer for chiffer, MAC og nøkkelutvekslingsalgoritme for utgående SSH **1**
* Lagt til alternativer for tidsavbrudd ved DNS-spørringer **2**
* Rettelser og forbedringer

**1**:

Se [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Lagt til [`dns.timeout`](/configuration/dns/#timeout), som kan overstyres for hver spørring via en [DNS-regelhandling](/configuration/dns/rule_action/#timeout) eller [rutingsregelhandlingen `resolve`](/configuration/route/rule_action/#timeout), samt feltet `timeout` i [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Lagt til en TLS-motor for Windows **1**
* Rettelser og forbedringer

**1**:

Med den nye verdien `windows` for [`engine`](/configuration/shared/tls/#engine) i utgående TLS går TLS-håndtrykket gjennom Schannel via SSPI. Dette er bare tilgjengelig på Windows-bygg 17763 eller nyere (Windows 10 versjon 1809, Windows Server 2019 eller nyere). TLS 1.3 kan bare forhandles frem på Windows 11, Windows Server 2022 eller nyere versjoner.

#### 1.13.11

* Rettet en feil i prosessoppslaget som oppsto i 1.13.9
* Rettelser og forbedringer

#### 1.14.0-alpha.16

* Lagt til støtte for ACME-profiler for IP-adressesertifikater **1**
* Rettelser og forbedringer

**1**:

Se [ACME-sertifikatleverandør](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Rettet en feil i prosessoppslaget som oppsto i 1.13.9

#### 1.14.0-alpha.15

* Lagt til støtte for søkedomener i Tailscale DNS **1**
* Rettelser og forbedringer

**1**:

Se [DNS-server for Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Rettelser og forbedringer

#### 1.14.0-alpha.13

* Samlet HTTP-klientene i én felles klient **1**
* Lagt til HTTP- og TLS-motorer for Apple-plattformer **2**
* Samordnet parametrene for HTTP/2 og QUIC **3**
* Lagt til TLS-spoofing **4**
* Rettelser og forbedringer

**1**:

Det nye toppnivåalternativet [`http_clients`](/configuration/shared/http-client/) definerer gjenbrukbare HTTP-klienter med motor, versjon, tilkoblingsinnstillinger, TLS og parametere for HTTP/2 og QUIC. Komponenter som sender HTTP-forespørsler, godtar nå et innebygd HTTP-klientobjekt eller taggen til en oppføring i `http_clients`. Dette gjelder eksterne regelsett, sertifikatleverandørene ACME og Cloudflare Origin CA samt `verify_client_url` i DERP og `control_http_client` i Tailscale. Objektet eller taggen erstatter tilkoblings- og TLS-feltene som tidligere var innebygd i hver komponent.

[`route.default_http_client`](/configuration/route/#default_http_client) velger standard HTTP-klient for eksterne regelsett. Hvis feltet er tomt, brukes den første oppføringen i `http_clients`. Den eldre reserveløsningen, der standard-outbound brukes når `http_clients` er helt tom, er avviklet og fjernes i sing-box 1.16.0 sammen med det eldre alternativet `download_detour` for eksterne regelsett og de eldre tilkoblingsfeltene for Tailscale-endepunkter.

**2**:

På Apple-plattformer er den nye motoren `apple` tilgjengelig på to steder uavhengig av hverandre.

* [HTTP-klientens `engine`](/configuration/shared/http-client/#engine) sender HTTP-forespørsler via `NSURLSession`.
* Feltet [`engine`](/configuration/shared/tls/#engine) for utgående TLS lar TLS-håndtrykket gå via `Network.framework` ved direkte TLS-klienttilkoblinger over TCP.

Begge motorene har plattformbegrensninger som er dokumentert under de respektive feltene.

**3**:

Parametrene for [HTTP/2](/configuration/shared/http2/) og [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` og `disable_path_mtu_discovery`) er nå felles for QUIC-baserte outbounds ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) og [TUIC](/configuration/outbound/tuic/)) og HTTP-klienter som bruker HTTP/2 eller HTTP/3.

Justeringsfeltene `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` og `disable_mtu_discovery` i Hysteria v1 er dermed avviklet og fjernes i sing-box 1.16.0.

**4**:

Lagt til feltene [`spoof`](/configuration/shared/tls/#spoof) og [`spoof_method`](/configuration/shared/tls/#spoof_method) for utgående TLS. Når funksjonen er aktivert, sendes en falsk ClientHello med et tillatt SNI-navn før det ekte håndtrykket for å villede mellomliggende enheter som filtrerer på SNI. Dette krever `CAP_NET_RAW` og `CAP_NET_ADMIN` eller rottilgang på Linux og macOS og administratorrettigheter på Windows (ARM64 støttes ikke). IP-adresser avvises som servernavn.

#### 1.14.0-alpha.12

* Rettet en feil som hindret DNS-serveren fake-ip i å returnere SUCCESS når adressetypen ikke var konfigurert
* Rettelser og forbedringer

#### 1.13.8

* Oppdatert naiveproxy til v147.0.7727.49-1
* Rettet en feil som hindret DNS-serveren fake-ip i å returnere SUCCESS når adressetypen ikke var konfigurert
* Rettelser og forbedringer

#### 1.14.0-alpha.11

* Lagt til optimistisk DNS-hurtigbuffer **1**
* Oppdatert NaiveProxy til 147.0.7727.49
* Rettelser og forbedringer

**1**:

Den optimistiske DNS-hurtigbufferen returnerer et utløpt svar umiddelbart og oppdaterer det i bakgrunnen. Det forkorter de lengste svartidene ved gjentatte spørringer. Aktiver funksjonen med [`optimistic`](/configuration/dns/#optimistic) i DNS-alternativene. Det nye alternativet [`store_dns`](/configuration/experimental/cache-file/#store_dns) for hurtigbufferfilen lar deg beholde innholdet ved omstart. Du kan også angi [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) for hver spørring i DNS-regelhandlinger og rutingsregelhandlingen `resolve`.

DNS-alternativet `independent_cache` og hurtigbufferfilalternativet `store_rdrc` (erstattet av `store_dns`) er dermed avviklet. Begge fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-uavhengig-dns-hurtigbuffer-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Lagt til DNS-regelhandlingen `evaluate` og felt for å matche svar **1**
* `ip_version` og `query_type` gjelder nå også for interne DNS-oppslag **2**
* Lagt til regelelementet `package_name_regex` for rutingsregler, DNS-regler og hodeløse regler **3**
* Lagt til en inbound for cloudflared **4**
* Rettelser og forbedringer

**1**:

Feltene for svarmatching ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) og [`response_extra`](/configuration/dns/rule/#response_extra)) sammenlignes med det evaluerte DNS-svaret. Det nye feltet [`match_response`](/configuration/dns/rule/#match_response) styrer om de brukes, og en foregående DNS-regelhandling av typen [`evaluate`](/configuration/dns/rule_action/#evaluate) fyller dem ut. En [`respond`](/configuration/dns/rule_action/#respond)-handling kan også returnere det evaluerte svaret direkte.

De eldre adressefilterfeltene (`ip_cidr` og `ip_is_private` uten `match_response`) i DNS-regler, det eldre alternativet `strategy` for DNS-regelhandlinger og det eldre DNS-regelelementet `rule_set_ip_cidr_accept_empty` er dermed avviklet. Alle tre fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-adressefilterfelt-til-svarmatching-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` og `query_type` i DNS-regler og `query_type` i regelsett de henviser til, gjelder nå hver gang en DNS-regel evalueres. Dette omfatter også interne domeneoppslag som ikke er rettet mot en bestemt DNS-server (for eksempel rutingsregelhandlingen `resolve` uten angitt `server`). Det er ikke lenger mulig å kombinere disse feltene i samme DNS-konfigurasjon med noen av de eldre DNS-feltene som ble avviklet i punkt **1**. Slike konfigurasjoner avvises ved oppstart. Se [Migrering](/migration/#endringer-i-virkemåte-for-ip_version-og-query_type-i-dns-regler-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Se [Rutingsregel](/configuration/route/rule/#package_name_regex), [DNS-regel](/configuration/dns/rule/#package_name_regex) og [Hodeløs regel](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Se [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Rettelser og forbedringer

#### 1.13.6

* Rettelser og forbedringer

#### 1.14.0-alpha.8

* Lagt til BBR-profil og tilfeldige intervaller mellom portbytter i Hysteria2 **1**
* Rettelser og forbedringer

**1**:

Se [Innkommende Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) og [Utgående Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Rettelser og forbedringer

#### 1.14.0-alpha.7

* Rettelser og forbedringer

#### 1.13.4

* Rettelser og forbedringer

#### 1.14.0-alpha.4

* Omstrukturert ACME-støtten til et system med sertifikatleverandører **1**
* Lagt til en sertifikatleverandør for Cloudflare Origin CA **2**
* Lagt til en sertifikatleverandør for Tailscale **3**
* Rettelser og forbedringer

**1**:

Se [Sertifikatleverandør](/configuration/shared/certificate-provider/) og [Migrering](/migration/#migrer-innebygd-acme-til-sertifikatleverandør-migrate-inline-acme-to-certificate-provider).

**2**:

Se [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Se [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Lagt til APK-pakker for OpenWrt og Alpine i utgivelsen **1**
* Utvidet støtten til å omfatte macOS 10.13 High Sierra **2**
* Lagt til støtte for WebSocket i Responses API i OCM-tjenesten **3**
* Rettelser og forbedringer

**1**:

APK-filer for Alpine har `linux` i filnavnet for å skille dem fra APK-filer for OpenWrt, som har prefikset `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binærfiler for eldre macOS-versjoner (med suffikset `-legacy-macos-10.13`) støtter nå macOS 10.13 High Sierra. De er kompilert med Go 1.25 med endringer fra [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Se [OCM](/configuration/service/ocm).

#### 1.12.24

* Rettelser og forbedringer

#### 1.14.0-alpha.2

* Lagt til APK-pakker for OpenWrt og Alpine i utgivelsen **1**
* Utvidet støtten til å omfatte macOS 10.13 High Sierra **2**
* Lagt til støtte for WebSocket i Responses API i OCM-tjenesten **3**
* Rettelser og forbedringer

**1**:

APK-filer for Alpine har `linux` i filnavnet for å skille dem fra APK-filer for OpenWrt, som har prefikset `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binærfiler for eldre macOS-versjoner (med suffikset `-legacy-macos-10.13`) støtter nå macOS 10.13 High Sierra. De er kompilert med Go 1.25 med endringer fra [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Se [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Lagt til regelelementene `source_mac_address` og `source_hostname` **1**
* Lagt til TUN-alternativene `include_mac_address` og `exclude_mac_address` **2**
* Oppdatert NaiveProxy til 145.0.7632.159 **3**
* Rettelser og forbedringer

**1**:

Nye regelelementer for å matche enheter på lokalnettet etter MAC-adresse og vertsnavn via nabooppslag. Støttes på Linux og macOS samt i de grafiske klientene for Android og macOS.

Se [Rutingsregel](/configuration/route/rule/#source_mac_address), [DNS-regel](/configuration/dns/rule/#source_mac_address) og [Nabooppslag](/configuration/shared/neighbor/).

**2**:

Du kan begrense TUN-ruting til bestemte enheter eller utelukke enheter ut fra MAC-adressen. Dette støttes bare på Linux når `auto_route` og `auto_redirect` er aktivert.

Se [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Dette er en oppdatering av Chromium-kodebasen som vedlikeholdes av Project S. Det er ingen offisiell oppdatering fra NaiveProxy.

#### 1.13.2

* Rettelser og forbedringer

#### 1.13.1

* Rettelser og forbedringer

#### 1.12.14

* Tilbakeført feilrettelser

#### 1.13.0

Viktige endringer siden 1.12

* Lagt til en NaiveProxy-outbound **1**
* Lagt til støtte for forhåndsmatching i `auto_redirect` **2**
* Forbedret `auto_redirect` **3**
* Lagt til Chrome Root Store som sertifikatalternativ **4**
* Lagt til nye alternativer for leverandører av ACME DNS-01-utfordringer **5**
* Lagt til støtte for Wi-Fi-status på Linux og Windows **6**
* Lagt til TLS-alternativer for kurvepreferanser, låsing til SHA-256-hashverdien av den offentlige nøkkelen, mTLS og `query_server_name` for ECH **7**
* Lagt til støtte for kTLS **8**
* Lagt til støtte for videresending av ICMP-ekko (ping) via proxy **9**
* Lagt til regelelementene `interface_address`, `network_interface_address` og `default_interface_address` **10**
* Lagt til rutingsregelelementet `preferred_by` **11**
* Forbedret DNS-serveren `local` **12**
* Lagt til alternativene `disable_tcp_keep_alive`, `tcp_keep_alive` og `tcp_keep_alive_interval` for lytte- og tilkoblingsfeltene **13**
* Lagt til alternativet `bind_address_no_port` for tilkoblingsfeltene **14**
* Lagt til alternativer for systemgrensesnitt, reléserver og annonsering av tagger for Tailscale-endepunktet **15**
* Lagt til tjenesten Claude Code Multiplexer **16**
* Lagt til tjenesten OpenAI Codex Multiplexer **17**
* Omstrukturert det grafiske grensesnittet på Apple-plattformer og Android
* Lagt til støtte for å dele konfigurasjoner via [QRS](https://github.com/qifi-dev/qrs) på Apple-plattformer og Android
* Lagt til støtte for å motvirke VPN-deteksjon via Xposed på Android
* Fjernet støtten for go1.23 **18**
* Fjernet støtten for Android 5.0 **19**
* Oppdatert uTLS til v1.8.2 **20**
* Oppdatert quic-go til v0.59.0
* Oppdatert gVisor til v20250811
* Oppdatert Tailscale til v1.92.4

**1**:

NaiveProxy-outbound støtter nå QUIC, ECH, UDP over TCP og konfigurerbar overbelastningskontroll for QUIC.

Bare tilgjengelig på Apple-plattformer, Android, Windows og enkelte Linux-arkitekturer. Alle Windows-utgivelser inkluderer `libcronet.dll`. Sørg for at filen ligger i samme mappe som `sing-box.exe` eller i en mappe som er oppført i `PATH`.

Se [Utgående NaiveProxy](/configuration/outbound/naive/).

**2**:

Med `auto_redirect` kan du nå bruke rutingsregler til å bestemme hvilke tilkoblinger som skal gå utenom sing-box.

Den nye regelhandlingen `bypass` gjør dette mulig. Ved treff under forhåndsmatching opprettes tilkoblingen direkte uten å gå via sing-box.

Funksjonen krever Linux med `auto_redirect` aktivert.

Se [Forhåndsmatching](/configuration/shared/pre-match/) og [Regelhandling](/configuration/route/rule_action/#bypass).

**3**:

`auto_redirect` avviser nå MPTCP-tilkoblinger som standard for å løse kompatibilitetsproblemer. Med det nye alternativet `exclude_mptcp` kan du la dem gå utenom sing-box.

Lagt til en reserveregel i iproute2 som sjekkes etter systemets standardregler (32766 for main og 32767 for default). Den sørger for at trafikken sendes til rutingtabellen for sing-box hvis systemtabellene ikke inneholder en passende rute. Du kan endre regelindeksen med `auto_redirect_iproute2_fallback_rule_index` (standardverdi 32768).

Se [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Lagt til `chrome` som et nytt alternativ for sertifikatlager ved siden av `mozilla`. Begge lagrene filtrerer ut sertifikater fra sertifikatutstedere i Kina.

Se [Sertifikat](/configuration/certificate/#store).

**5**:

Se [DNS-01-utfordring](/configuration/shared/dns01_challenge/).

**6**:

sing-box kan nå overvåke Wi-Fi-status på Linux og Windows slik at du kan bruke rutingsregler basert på `wifi_ssid` og `wifi_bssid`.

Se [Wi-Fi-status](/configuration/shared/wifi-state/).

**7**:

Se [TLS](/configuration/shared/tls/).

**8**:

Lagt til alternativene `kernel_tx` og `kernel_rx` for innkommende TLS. De gjør det mulig å overlate TLS-behandlingen til kjernen via `splice(2)` på Linux 5.1 og nyere med TLS 1.3.

Se [TLS](/configuration/shared/tls/).

**9**:

sing-box kan nå videresende ICMP-ekkoforespørsler (ping) via proxy. Den nye nettverkstypen `icmp` kan brukes i rutingsregler. Videresending støttes fra TUN-, WireGuard- og Tailscale-inbounds til Direct-, WireGuard- og Tailscale-outbounds. Handlingen `reject` kan også svare på ICMP-ekkoforespørsler.

**10**:

Nye regelelementer for matching basert på IP-adressene til nettverksgrensesnitt er tilgjengelige i rutingsregler, DNS-regler og regelsett.

**11**:

Matcher rutene en outbound foretrekker. For Tailscale gjelder dette MagicDNS-domener og tillatte IP-adresser for motparter. For WireGuard gjelder det tillatte IP-adresser for motparter.

**12**:

DNS-serveren `local` bruker nå plattformens egen navneoppløsning, `getaddrinfo`/libresolv på Apple-plattformer og D-Bus-grensesnittet til systemd-resolved på Linux. Du kan velge bort dette med det nye alternativet `prefer_go`.

Se [Lokal DNS](/configuration/dns/server/local/).

**13**:

Standard ventetid før første TCP-keepalive er redusert fra 10 til 5 minutter.

Se [Dial-felt](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Lagt til støtte for Linux-sokkelalternativet `IP_BIND_ADDRESS_NO_PORT` ved eksplisitt binding til en kildeadresse.

Dermed kan flere tilkoblinger bruke samme kildeport. Det gir bedre skalerbarhet når proxyen håndterer mange samtidige tilkoblinger.

Se [Dial-felt](/configuration/shared/dial/#bind_address_no_port).

**15**:

Tailscale-endepunktet kan nå opprette et TUN-grensesnitt i systemet for å håndtere trafikk direkte. De nye alternativene `relay_server_port` og `relay_server_static_endpoints` gjelder innkommende relétilkoblinger. Med det nye alternativet `advertise_tags` kan du annonsere ACL-tagger.

Se [Tailscale-endepunkt](/configuration/endpoint/tailscale/).

**16**:

Tjenesten CCM (Claude Code Multiplexer) gir deg ekstern tilgang til det lokale Claude Code-abonnementet via egendefinerte tokener. Eksterne klienter trenger dermed ikke OAuth-autentisering.

Se [CCM](/configuration/service/ccm).

**17**:

Se [OCM](/configuration/service/ocm).

**18**:

Av hensyn til vedlikeholdet kreves minst Go 1.24 for å kompilere sing-box 1.13.0.

**19**:

Av hensyn til vedlikeholdet blir sing-box 1.13.0 den siste versjonen med støtte for Android 5.0. Støtten finnes bare i en egen utgave for eldre enheter (med suffikset `-legacy-android-5`).

Frittstående binærfiler krever nå minst Android 6.0 siden Termux krever Android 7.0 eller nyere.

**20**:

Denne oppdateringen retter en feil der utvidelsen for utfylling manglet i fingeravtrykk for Chrome 120 og nyere.

Dokumentasjonen advarer nå også om svakheter som gjør det mulig å identifisere uTLS via fingeravtrykk. På grunn av grunnleggende begrensninger i arkitekturen fraråder vi å bruke uTLS til å omgå sensur. Bruk NaiveProxy for å motvirke identifisering via TLS-fingeravtrykk.

#### 1.12.23

* Rettelser og forbedringer

#### 1.13.0-rc.5

* Lagt til støtte for `mipsle`, `mips64le`, `riscv64` og `loong64` i NaiveProxy-outbound

#### 1.12.22

* Rettelser og forbedringer

#### 1.13.0-rc.3

* Rettelser og forbedringer

#### 1.12.21

* Rettelser og forbedringer

#### 1.13.0-rc.2

* Rettelser og forbedringer

#### 1.12.20

* Rettelser og forbedringer

#### 1.13.0-rc.1

* Rettelser og forbedringer

#### 1.12.19

* Rettelser og forbedringer

#### 1.13.0-beta.8

* Lagt til en reserveregel for ruting med `auto_redirect` **1**
* Rettelser og forbedringer

**1**:

Lagt til en reserveregel i iproute2 som sjekkes etter systemets standardregler (32766 for main og 32767 for default). Den sørger for at trafikken sendes til rutingtabellen for sing-box hvis systemtabellene ikke inneholder en passende rute.

Du kan endre regelindeksen med `auto_redirect_iproute2_fallback_rule_index` (standardverdi 32768).

#### 1.12.18

* Lagt til en reserveregel for ruting med `auto_redirect` **1**
* Rettelser og forbedringer

**1**:

Lagt til en reserveregel i iproute2 som sjekkes etter systemets standardregler (32766 for main og 32767 for default). Den sørger for at trafikken sendes til rutingtabellen for sing-box hvis systemtabellene ikke inneholder en passende rute.

Du kan endre regelindeksen med `auto_redirect_iproute2_fallback_rule_index` (standardverdi 32768).

#### 1.13.0-beta.6

* Oppdatert uTLS til v1.8.2 **1**
* Rettelser og forbedringer

**1**:

Denne oppdateringen retter en feil der utvidelsen for utfylling manglet i fingeravtrykk for Chrome 120 og nyere.

Dokumentasjonen advarer nå også om svakheter som gjør det mulig å identifisere uTLS via fingeravtrykk. På grunn av grunnleggende begrensninger i arkitekturen fraråder vi å bruke uTLS til å omgå sensur. Bruk NaiveProxy for å motvirke identifisering via TLS-fingeravtrykk.

#### 1.12.17

* Oppdatert uTLS til v1.8.2 **1**
* Rettelser og forbedringer

**1**:

Denne oppdateringen retter en feil der utvidelsen for utfylling manglet i fingeravtrykk for Chrome 120 og nyere.

Dokumentasjonen advarer nå også om svakheter som gjør det mulig å identifisere uTLS via fingeravtrykk. På grunn av grunnleggende begrensninger i arkitekturen fraråder vi å bruke uTLS til å omgå sensur. Bruk NaiveProxy for å motvirke identifisering via TLS-fingeravtrykk.

#### 1.13.0-beta.5

* Rettelser og forbedringer

#### 1.12.16

* Rettelser og forbedringer

#### 1.13.0-beta.4

* Lagt til støtte for å dele konfigurasjoner via [QRS](https://github.com/qifi-dev/qrs) på Apple-plattformer og Android
* Lagt til støtte for å motvirke VPN-deteksjon via Xposed på Android
* Oppdatert quic-go til v0.59.0
* Rettelser og forbedringer

#### 1.13.0-beta.2

* Lagt til alternativet `bind_address_no_port` for tilkoblingsfeltene **1**
* Rettelser og forbedringer

**1**:

Lagt til støtte for Linux-sokkelalternativet `IP_BIND_ADDRESS_NO_PORT` ved eksplisitt binding til en kildeadresse.

Dermed kan flere tilkoblinger bruke samme kildeport. Det gir bedre skalerbarhet når proxyen håndterer mange samtidige tilkoblinger.

Se [Dial-felt](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Lagt til støtte for systemgrensesnitt i Tailscale-endepunktet **1**
* Rettelser og forbedringer

**1**:

Tailscale-endepunktet kan nå opprette et TUN-grensesnitt i systemet for å håndtere trafikk direkte.

Se [Tailscale-endepunkt](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Rettelser og forbedringer

#### 1.13.0-alpha.36

* Nedgradert quic-go til v0.57.1
* Rettelser og forbedringer

#### 1.13.0-alpha.35

* Lagt til støtte for forhåndsmatching i `auto_redirect` **1**
* Rettelser og forbedringer

**1**:

Med `auto_redirect` kan du nå bruke rutingsregler til å bestemme hvilke tilkoblinger som skal gå utenom sing-box.

Den nye regelhandlingen `bypass` gjør dette mulig. Ved treff under forhåndsmatching opprettes tilkoblingen direkte uten å gå via sing-box.

Funksjonen krever Linux med `auto_redirect` aktivert.

Se [Forhåndsmatching](/configuration/shared/pre-match/) og [Regelhandling](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Lagt til Chrome Root Store som sertifikatalternativ **1**
* Lagt til nye alternativer for leverandører av ACME DNS-01-utfordringer **2**
* Lagt til støtte for Wi-Fi-status på Linux og Windows **3**
* Oppdatert naiveproxy til 143.0.7499.109
* Oppdatert quic-go til v0.58.0
* Oppdatert tailscale til v1.92.4
* Fjernet støtten for go1.23 **4**
* Fjernet støtten for Android 5.0 **5**

**1**:

Lagt til `chrome` som et nytt alternativ for sertifikatlager ved siden av `mozilla`. Begge lagrene filtrerer ut sertifikater fra sertifikatutstedere i Kina.

Se [Sertifikat](/configuration/certificate/#store).

**2**:

Se [DNS-01-utfordring](/configuration/shared/dns01_challenge/).

**3**:

sing-box kan nå overvåke Wi-Fi-status på Linux og Windows slik at du kan bruke rutingsregler basert på `wifi_ssid` og `wifi_bssid`.

Se [Wi-Fi-status](/configuration/shared/wifi-state/).

**4**:

Av hensyn til vedlikeholdet kreves minst Go 1.24 for å kompilere sing-box 1.13.0.

**5**:

Av hensyn til vedlikeholdet blir sing-box 1.13.0 den siste versjonen med støtte for Android 5.0. Støtten finnes bare i en egen utgave for eldre enheter (med suffikset `-legacy-android-5`).

Frittstående binærfiler krever nå minst Android 6.0 siden Termux krever Android 7.0 eller nyere.

#### 1.12.14

* Rettelser og forbedringer

#### 1.13.0-alpha.33

* Rettelser og forbedringer

#### 1.13.0-alpha.32

* Fjernet alternativet `certificate_public_key_sha256` for NaiveProxy-outbound **1**
* Rettelser og forbedringer

**1**:

Selvsignerte sertifikater endrer trafikkmønsteret så mye at det undergraver formålet med NaiveProxy, som er å motstå trafikkanalyse. Av den grunn og av hensyn til vedlikeholdskostnadene gir det ikke lenger mening å støtte `certificate_public_key_sha256`, som skulle gjøre det enklere å bruke selvsignerte sertifikater.

#### 1.13.0-alpha.31

* Lagt til støtte for QUIC i NaiveProxy-outbound **1**
* Lagt til et alternativ for overbelastningskontroll i QUIC for NaiveProxy **2**
* Rettelser og forbedringer

**1**:

NaiveProxy-outbound støtter nå QUIC.

Se [Utgående NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Du kan nå velge algoritme for overbelastningskontroll i QUIC for innkommende og utgående NaiveProxy, blant annet BBR og BBRv2.

Se [Innkommende NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) og [Utgående NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Lagt til støtte for ECH i NaiveProxy-outbound **1**
* Lagt til alternativet `tls.ech.query_server_name` **2**
* Rettet en feil i NaiveProxy-outbound på Windows **3**
* Lagt til tjenesten OpenAI Codex Multiplexer **4**
* Rettelser og forbedringer

**1**:

Se [Utgående NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Se [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Alle Windows-utgivelser inkluderer nå `libcronet.dll`. Sørg for at filen ligger i samme mappe som `sing-box.exe` eller i en mappe som er oppført i `PATH`.

**4**:

Se [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Lagt til støtte for UDP over TCP i NaiveProxy-outbound **1**
* Rettelser og forbedringer

**1**:

Se [Utgående NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Lagt til en NaiveProxy-outbound **1**
* Lagt til alternativene `disable_tcp_keep_alive`, `tcp_keep_alive` og `tcp_keep_alive_interval` for tilkoblingsfeltene **2**
* Redusert standard ventetid før første TCP-keepalive fra 10 til 5 minutter
* Oppdatert quic-go til v0.57.1
* Rettelser og forbedringer

**1**:

Bare tilgjengelig på Apple-plattformer, Android, Windows og enkelte Linux-arkitekturer.

Se [Utgående NaiveProxy](/configuration/outbound/naive/).

**2**:

Se [Dial-felt](/configuration/shared/dial/#tcp_keep_alive).

* __Av ikke-tekniske årsaker kan vi dessverre ikke få den frittstående macOS-klienten godkjent av Apples notartjeneste for øyeblikket. Siden systemutvidelser må være signert for å fungere, har vi måttet stanse utgivelsen midlertidig.__

__Vi planlegger å løse problemet med utgivelsen i App Store og lansere en ny frittstående skrivebordsklient. Frem til da er klientene bare tilgjengelige via TestFlight, med mindre du er med i Apple Developer Program og kompilerer fra kildekoden selv.__

#### 1.12.13

* Rettet en feil i Naive-inbound
* Rettelser og forbedringer

__Av ikke-tekniske årsaker kan vi dessverre ikke få den frittstående macOS-klienten godkjent av Apples notartjeneste for øyeblikket. Siden systemutvidelser må være signert for å fungere, har vi måttet stanse utgivelsen midlertidig.__

__Vi planlegger å løse problemet med utgivelsen i App Store og lansere en ny frittstående skrivebordsklient. Frem til da er klientene bare tilgjengelige via TestFlight, med mindre du er med i Apple Developer Program og kompilerer fra kildekoden selv.__

#### 1.12.12

* Rettelser og forbedringer

#### 1.13.0-alpha.26

* Oppdatert quic-go til v0.55.0
* Rettet en minnelekkasje i Hysteria2
* Rettelser og forbedringer

#### 1.12.11

* Rettelser og forbedringer

#### 1.13.0-alpha.24

* Lagt til tjenesten Claude Code Multiplexer **1**
* Rettelser og forbedringer

**1**:

Tjenesten CCM (Claude Code Multiplexer) gir deg ekstern tilgang til det lokale Claude Code-abonnementet via egendefinerte tokener. Eksterne klienter trenger dermed ikke OAuth-autentisering.

Se [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Rettet kompatibilitetsproblemer med MPTCP **1**
* Rettelser og forbedringer

**1**:

`auto_redirect` avviser nå MPTCP-tilkoblinger som standard for å løse kompatibilitetsproblemer. Med det nye alternativet `exclude_mptcp` kan du la dem gå utenom sing-box.

Se [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Oppdatert uTLS til v1.8.1 **1**
* Rettelser og forbedringer

**1**:

Denne oppdateringen retter en kritisk feil som kunne avsløre simulerte Chrome-fingeravtrykk. Se <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Oppdatert uTLS til v1.8.1 **1**
* Rettelser og forbedringer

**1**:

Denne oppdateringen retter en kritisk feil som kunne avsløre simulerte Chrome-fingeravtrykk. Se <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Rettet manglende støtte for mTLS i klientalternativene **1**
* Rettelser og forbedringer

Se [TLS](/configuration/shared/tls/).

#### 1.12.9

* Rettelser og forbedringer

#### 1.13.0-alpha.16

* Lagt til TLS-alternativer for kurvepreferanser, låsing til SHA-256-hashverdien av den offentlige nøkkelen og mTLS **1**
* Rettelser og forbedringer

Se [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Oppdatert quic-go til v0.54.0
* Oppdatert gVisor til v20250811
* Oppdatert Tailscale til v1.86.5
* Rettelser og forbedringer

#### 1.12.8

* Rettelser og forbedringer

#### 1.13.0-alpha.11

* Rettelser og forbedringer

#### 1.12.5

* Rettelser og forbedringer

#### 1.13.0-alpha.10

* Forbedret støtten for kTLS **1**
* Rettelser og forbedringer

**1**:

kTLS er nå kompatibelt med andre egendefinerte TLS-implementeringer enn uTLS.

#### 1.12.4

* Rettelser og forbedringer

#### 1.12.3

* Rettelser og forbedringer

#### 1.12.2

* Rettelser og forbedringer

#### 1.12.1

* Rettelser og forbedringer

#### 1.12.0

* Omstrukturert DNS-serverne **1**
* Lagt til alternativer for domeneresolveren**2**
* Lagt til støtte for fragmentering av TLS og TLS-poster i rutingsalternativene og alternativene for utgående TLS **3**
* Lagt til sertifikatalternativer **4**
* Lagt til et Tailscale-endepunkt og en DNS-server for Tailscale **5**
* Fjernet støtten for go1.22 **6**
* Lagt til AnyTLS-protokollen **7**
* Byttet til ECH-implementasjonen i standardbiblioteket **8**
* Lagt til gjenkjenning av NTP-trafikk **9**
* Lagt til støtte for jokertegn i SNI for ShadowTLS-inbound **10**
* Forbedret `auto_redirect` **11**
* Lagt til styringsalternativer for lyttere **12**
* Lagt til en DERP-tjeneste **13**
* Lagt til en Resolved-tjeneste og en DNS-server for Resolved **14**
* Lagt til en SSM API-tjeneste **15**
* Lagt til støtte for loopback-adresser i TUN **16**
* Forbedret TUN-ytelsen på Apple-plattformer **17**
* Oppdatert quic-go til v0.52.0
* Oppdatert gVisor til 20250319.0
* Oppdatert informasjonen om tilgjengeligheten av grafiske klienter i appbutikkene **18**

**1**:

Vi har omstrukturert DNS-serverne for å forbedre ytelsen og skalerbarheten.

Se [DNS-server](/configuration/dns/server/).

Du finner veiledning i [Migrer til nye DNS-serverformater](/migration/#migrer-til-nye-dns-serverformater-migrate-to-new-dns-server-formats).

Støtten for de gamle formatene fjernes i sing-box 1.14.0.

**2**:

Eldre DNS-regler med `outbound` er avviklet og kan erstattes med det nye alternativet `domain_resolver`.

Se [Dial-felt](/configuration/shared/dial/#domain_resolver) og [Ruting](/configuration/route/#default_domain_resolver).

Du finner veiledning i [Migrer utgående DNS-regelelementer til domeneresolver](/migration/#migrer-utgående-dns-regelelementer-til-domeneresolver-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Se [Rutingshandling](/configuration/route/rule_action/#tls_fragment) og [TLS](/configuration/shared/tls/).

**4**:

Med de nye sertifikatalternativene kan du administrere standardlisten over klarerte X.509-sertifikater fra sertifikatutstedere.

Vi har rettet en feil som gjorde at Go ikke leste klarerte Android-sertifikater riktig fra systemets sertifikatliste.

Du kan også bruke Mozilla Included List i stedet eller legge til klarerte sertifikater selv.

Se [Sertifikat](/configuration/certificate/).

**5**:

Se [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Av hensyn til vedlikeholdet kreves minst Go 1.23 for å kompilere sing-box 1.12.0.

For Windows 7-brukere fortsetter vi å kompilere binærfiler for eldre systemer med Go 1.23 og endringer fra [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Den nye AnyTLS-protokollen skal gjøre TLS-proxytrafikk mindre gjenkjennelig og har en ny metode for multipleksing.

Se [Innkommende AnyTLS](/configuration/inbound/anytls/) og [Utgående AnyTLS](/configuration/outbound/anytls/).

**8**:

Se [TLS](/configuration/shared/tls).

Byggetaggen `with_ech` er ikke lenger nødvendig og er fjernet.

**9**:

Se [Protokollavlytting](/configuration/route/sniff/).

**10**:

Se [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` løser nå kompatibilitetsproblemer mellom TUN og Docker-bronettverk. Se [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Du kan nå angi `bind_interface`, `routing_mark` og `reuse_addr` i lyttefeltene.

Se [Listen-felt](/configuration/shared/listen/).

**13**:

DERP-tjenesten er en Tailscale DERP-server som ligner på [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Se [DERP-tjeneste](/configuration/service/derp/).

**14**:

Resolved-tjenesten etterligner D-Bus-tjenesten til systemd-resolved for å motta DNS-innstillinger fra andre programmer (for eksempel NetworkManager) og utføre DNS-oppslag.

Se [Resolved-tjeneste](/configuration/service/resolved/) og [DNS-server for Resolved](/configuration/dns/server/resolved/).

**15**:

SSM API-tjenesten er en REST-basert API-server for å administrere Shadowsocks-servere.

Se [SSM API-tjeneste](/configuration/service/ssm-api/).

**16**:

TUN har nå en implementering av StosVPN fra SideStore.

Se [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Vi har forbedret ytelsen til TUN-inbound betraktelig på Apple-plattformer, særlig med gVisor-stakken.

Vi målte verdiene nedenfor med [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) på en MacBook Pro med M4.

| Versjon | Stakk | MTU | Opplasting | Nedlasting |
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

Vi har fortsatt problemer med å oppdatere sing-box-appene i App Store og Play Store. Vi regner med at vi først kan få dem tilbake når vi har skrevet dem om og sendt dem inn på nytt. Etter denne utgivelsen gjentar vi derfor bare meldingen hvis det kommer ny informasjon.

### 1.11.15

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.32

* Forbedret TUN-ytelsen på Apple-plattformer **1**
* Rettelser og forbedringer

**1**:

Vi har forbedret ytelsen til TUN-inbound betraktelig på Apple-plattformer, særlig med gVisor-stakken.

### 1.11.14

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.24

* `tls_fragment` og `tls_record_fragment` kan nå aktiveres samtidig **1**
* Lagt til fragmenteringsalternativer også i TLS-klientkonfigurasjonen **2**
* Rettelser og forbedringer

**1**:

Kun for feilsøking. Vi anbefaler å deaktivere dette hvis fragmentering av TLS-poster fungerer.

Se [Rutingshandling](/configuration/route/rule_action/#tls_fragment).

**2**:

Se [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Lagt til støtte for loopback-adresser i TUN **1**
* Lagt til støtte for hurtigbuffer i ssm-api **2**
* Rettelser og forbedringer

**1**:

TUN har nå en implementering av StosVPN fra SideStore.

Se [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Se [SSM API-tjeneste](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Rettet en feil som gjorde at alternativet `home` manglet i DERP-tjenesten **1**
* Rettelser og forbedringer

**1**:

Du kan nå velge hva startsiden for DERP skal vise, på samme måte som med flagget `-home` i derper.

Se [DERP](/configuration/service/derp/#home).

### 1.11.13

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.17

* Oppdatert quic-go til v0.52.0
* Rettelser og forbedringer

#### 1.12.0-beta.15

* Lagt til en DERP-tjeneste **1**
* Lagt til en Resolved-tjeneste og en DNS-server for Resolved **2**
* Lagt til en SSM API-tjeneste **3**
* Rettelser og forbedringer

**1**:

DERP-tjenesten er en Tailscale DERP-server som ligner på [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Se [DERP-tjeneste](/configuration/service/derp/).

**2**:

Resolved-tjenesten etterligner D-Bus-tjenesten til systemd-resolved for å motta DNS-innstillinger fra andre programmer (for eksempel NetworkManager) og utføre DNS-oppslag.

Se [Resolved-tjeneste](/configuration/service/resolved/) og [DNS-server for Resolved](/configuration/dns/server/resolved/).

**3**:

SSM API-tjenesten er en REST-basert API-server for å administrere Shadowsocks-servere.

Se [SSM API-tjeneste](/configuration/service/ssm-api/).

### 1.11.11

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.13

* Lagt til rutingsalternativer for fragmentering av TLS-poster **1**
* Lagt til det manglende alternativet `accept_routes` for Tailscale **2**
* Rettelser og forbedringer

**1**:

Se [Rutingshandling](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Se [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Lagt til styringsalternativer for lyttere **1**
* Rettelser og forbedringer

**1**:

Du kan nå angi `bind_interface`, `routing_mark` og `reuse_addr` i lyttefeltene.

Se [Listen-felt](/configuration/shared/listen/).

### 1.11.10

* Trukket tilbake avviklingen av `block`-outbound **1**
* Rettelser og forbedringer

**1**:

Siden vi ennå ikke har et alternativ til `block`-outbound i velgere, har vi besluttet å trekke tilbake avviklingen av `block`-outbound til vi har en erstatning.

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.9

* Oppdatert quic-go til v0.51.0
* Rettelser og forbedringer

### 1.11.9

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.5

* Rettelser og forbedringer

### 1.11.8

* Forbedret `auto_redirect` **1**
* Rettelser og forbedringer

**1**:

`auto_redirect` løser nå kompatibilitetsproblemer mellom TUN og Docker-bronettverk. Se [TUN](/configuration/inbound/tun/#auto_redirect).

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.3

* Rettelser og forbedringer

### 1.11.7

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-beta.1

* Rettelser og forbedringer

**1**:

`auto_redirect` løser nå kompatibilitetsproblemer mellom TUN og Docker-bronettverk. Se [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-alpha.19

* Oppdatert gVisor til 20250319.0
* Rettelser og forbedringer

#### 1.12.0-alpha.18

* Lagt til støtte for jokertegn i SNI for ShadowTLS-inbound **1**
* Rettelser og forbedringer

**1**:

Se [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Lagt til gjenkjenning av NTP-trafikk **1**
* Rettelser og forbedringer

**1**:

Se [Protokollavlytting](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Endret virkemåten til `domain_resolver` **1**
* Rettelser og forbedringer

**1**:

Du trenger ikke lenger å angi `route.default_domain_resolver` eller `outbound.domain_resolver` når bare én DNS-server er konfigurert.

Se [Dial-felt](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Rettelser og forbedringer

_Vi kan for øyeblikket ikke oppdatere sing-box-appene i App Store fordi den som vurderte appene, feilaktig konkluderte med at vi hadde brutt reglene. Dette berører ikke TestFlight-brukere._

#### 1.12.0-alpha.13

* Flyttet `predefined` fra DNS-server til DNS-regelhandling **1**
* Rettelser og forbedringer

**1**:

Se [DNS-regelhandling](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Rettelser og forbedringer

#### 1.12.0-alpha.11

* Rettelser og forbedringer

#### 1.12.0-alpha.10

* Lagt til AnyTLS-protokollen **1**
* Forbedret rutingshandlingen `resolve` **2**
* Byttet til ECH-implementasjonen i standardbiblioteket **3**
* Rettelser og forbedringer

**1**:

Den nye AnyTLS-protokollen skal gjøre TLS-proxytrafikk mindre gjenkjennelig og har en ny metode for multipleksing.

Se [Innkommende AnyTLS](/configuration/inbound/anytls/) og [Utgående AnyTLS](/configuration/outbound/anytls/).

**2**:

Rutingshandlingen `resolve` godtar nå `disable_cache` og andre alternativer på samme måte som DNS-rutingshandlinger. Se [Rutingshandling](/configuration/route/rule_action).

**3**:

Se [TLS](/configuration/shared/tls).

Byggetaggen `with_ech` er ikke lenger nødvendig og er fjernet.

#### 1.12.0-alpha.7

* Lagt til en DNS-server for Tailscale **1**
* Rettelser og forbedringer

**1**:

Se [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Lagt til et Tailscale-endepunkt **1**
* Fjernet støtten for go1.22 **2**
* Rettelser og forbedringer

**1**:

Se [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Av hensyn til vedlikeholdet kreves minst Go 1.23 for å kompilere sing-box 1.12.0.

For Windows 7-brukere fortsetter vi å kompilere binærfiler for eldre systemer med Go 1.23 og endringer fra [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Rettelser og forbedringer

_Denne versjonen erstatter 1.11.2 fordi en feil i prosessen for kontinuerlig integrasjon førte til at vi publiserte feil binærfiler._

#### 1.12.0-alpha.5

* Rettelser og forbedringer

### 1.11.1

* Rettelser og forbedringer

#### 1.12.0-alpha.2

* Oppdatert quic-go til v0.49.0
* Rettelser og forbedringer

#### 1.12.0-alpha.1

* Omstrukturert DNS-serverne **1**
* Lagt til alternativer for domeneresolveren**2**
* Lagt til rutingsalternativer for TLS-fragmentering **3**
* Lagt til sertifikatalternativer **4**

**1**:

Vi har omstrukturert DNS-serverne for å forbedre ytelsen og skalerbarheten.

Se [DNS-server](/configuration/dns/server/).

Du finner veiledning i [Migrer til nye DNS-serverformater](/migration/#migrer-til-nye-dns-serverformater-migrate-to-new-dns-server-formats).

Støtten for de gamle formatene fjernes i sing-box 1.14.0.

**2**:

Eldre DNS-regler med `outbound` er avviklet og kan erstattes med det nye alternativet `domain_resolver`.

Se [Dial-felt](/configuration/shared/dial/#domain_resolver) og [Ruting](/configuration/route/#default_domain_resolver).

Du finner veiledning i [Migrer utgående DNS-regelelementer til domeneresolver](/migration/#migrer-utgående-dns-regelelementer-til-domeneresolver-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Med de nye rutingsalternativene for TLS-fragmentering kan du dele opp TLS-håndtrykk for å omgå brannmurer.

Funksjonen er ment for å omgå enkle brannmurer basert på **matching av pakker i klartekst** og bør ikke brukes til å omgå reell sensur.

Funksjonen er ikke optimalisert for ytelse og bør bare brukes for servernavn som du vet er blokkert.

Se [Rutingshandling](/configuration/route/rule_action/#tls_fragment).

**4**:

Med de nye sertifikatalternativene kan du administrere standardlisten over klarerte X.509-sertifikater fra sertifikatutstedere.

Vi har rettet en feil som gjorde at Go ikke leste klarerte Android-sertifikater riktig fra systemets sertifikatliste.

Du kan også bruke Mozilla Included List i stedet eller legge til klarerte sertifikater selv.

Se [Sertifikat](/configuration/certificate/).

### 1.11.0

Viktige endringer siden 1.10

* Innførte regelhandlinger **1**
* Forbedret kompatibiliteten til TUN **3**
* Slått sammen rutingsalternativer og rutingshandlinger **4**
* Lagt til regelelementene `network_type`, `network_is_expensive` og `network_is_constrainted` **5**
* Lagt til støtte for tilkobling via flere nettverk **6**
* Lagt til DNS-alternativet `cache_capacity` **7**
* Lagt til rutingsalternativene `override_address` og `override_port` **8**
* Oppgradert WireGuard-outbound til et endepunkt **9**
* Lagt til støtte for UDP GSO i WireGuard
* GSO tilpasser seg nå automatisk **10**
* Lagt til et rutingsalternativ for tidsavbrudd for UDP **11**
* Lagt til flere maskeringsalternativer for Hysteria2 **12**
* Lagt til kommandoen `rule-set merge`
* Lagt til støtte for portbytte i Hysteria2 **13**
* Endret virkemåten til `ignore_client_bandwidth` i Hysteria2 **14**

**1**:

Nye regelhandlinger erstatter eldre inbound-felt og spesielle outbound-felt og kan brukes til forhåndsmatching **2**.

Se [Regel](/configuration/route/rule/), [Regelhandling](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) og [DNS-regelhandling](/configuration/dns/rule_action/).

Du finner veiledning i [Migrer eldre spesielle outbounds til regelhandlinger](/migration/#migrer-eldre-spesielle-outbounds-til-regelhandlinger-migrate-legacy-special-outbounds-to-rule-actions), [Migrer eldre inbound-felt til regelhandlinger](/migration/#migrer-eldre-inbound-felt-til-regelhandlinger-migrate-legacy-inbound-fields-to-rule-actions) og [Migrer eldre DNS-rutingsalternativer til regelhandlinger](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Dette ligner på forhåndsmatchingen i Surge.

De nye regelhandlingene gir bedre TUN-kompatibilitet ved å la deg avvise tilkoblinger før de opprettes, med TCP RST for TCP-tilkoblinger og ICMP «port utilgjengelig» for UDP-pakker.

Se [Regelhandling](/configuration/route/rule_action/).

**3**:

Når TUN-stakken `gvisor` er aktivert og den utgående tilkoblingen mislykkes, kan sing-box svare med TCP RST uten å opprette den innkommende tilkoblingen, selv om forespørselen ble godkjent av rutingsreglene.

**4**:

Rutingsalternativer i DNS-rutingshandlinger regnes ikke lenger som avviklet. Se [DNS-rutingshandling](/configuration/dns/rule_action/).

Du kan nå også konfigurere `udp_disable_domain_unmapping` og `udp_connect` i rutingshandlingen. Se [Rutingshandling](/configuration/route/rule_action/).

**5**:

I de grafiske klientene kan du nå bruke nye rutingsregelelementer til å matche nettverkstype (Wi-Fi, mobilnett osv.), om nettverket er kostbart å bruke, og om Lav databruk er aktivert.

Se [Rutingsregel](/configuration/route/rule/), [DNS-rutingsregel](/configuration/dns/rule/) og [Hodeløs regel](/configuration/rule-set/headless-rule/).

**6**:

Dette ligner på strategien i Surge.

Med de nye alternativene kan du koble til via flere nettverksgrensesnitt, foretrekke eller utelukkende bruke én type grensesnitt og angi hvor lenge det skal gå før andre grensesnitt prøves.

Se [Dial-felt](/configuration/shared/dial/#network_strategy), [Regelhandling](/configuration/route/rule_action/#network_strategy) og [Ruting](/configuration/route/#default_network_strategy).

**7**:

Se [DNS](/configuration/dns/#cache_capacity).

**8**:

Se [Regelhandling](/configuration/route/rule_action/#override_address) og [Migrer felt for overstyring av mål til rutingsalternativer](/migration/#migrer-felt-for-overstyring-av-mål-til-rutingsalternativer-migrate-destination-override-fields-to-route-options).

**9**:

Det nye WireGuard-endepunktet kombinerer funksjonene til en inbound og en outbound. Den gamle outbounden fjernes i sing-box 1.13.0.

Se [Endepunkt](/configuration/endpoint/), [WireGuard-endepunkt](/configuration/endpoint/wireguard/) og [Migrer WireGuard-outbound-felt til rutingsalternativer](/migration/#migrer-wireguard-outbound-til-endepunkt-migrate-wireguard-outbound-to-endpoint).

**10**:

For WireGuard aktiveres GSO automatisk når det er tilgjengelig, både for outbound og endepunkt. Se [Utgående WireGuard](/configuration/outbound/wireguard/#gso).

GSO er fjernet fra TUN. Se [Avviklede funksjoner](/deprecated/#gso-alternativet-i-tun-gso-option-in-tun).

**11**:

Se [Regelhandling](/configuration/route/rule_action/#udp_timeout).

**12**:

Se [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Se [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Når `up_mbps` og `down_mbps` er angitt, hindrer `ignore_client_bandwidth` i stedet klientene i å bruke BBR til overbelastningskontroll.

### 1.10.7

* Rettelser og forbedringer

#### 1.11.0-beta.20

* Endret virkemåten til `ignore_client_bandwidth` i Hysteria2 **1**
* Rettelser og forbedringer

**1**:

Når `up_mbps` og `down_mbps` er angitt, hindrer `ignore_client_bandwidth` i stedet klientene i å bruke BBR til overbelastningskontroll.

Se [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Lagt til støtte for portbytte i Hysteria2 **1**
* Rettelser og forbedringer

**1**:

Se [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Lagt til mulighet for å inkludere eller utelukke adressesett i ruter **1**
* Rettelser og forbedringer

**1**:

Når `auto_redirect` ikke er aktivert, legges `route[_exclude]_address_set` direkte til i TUN-rutene (tilsvarer `route[_exclude]_address`).

Merk at dette **ikke fungerer i den grafiske Android-klienten** fordi VpnService i Android ikke kan håndtere et stort antall ruter (DeadSystemException). Det fungerer fint i alle kommandolinjeklienter og på Apple-plattformer.

Se [route_address_set](/configuration/inbound/tun/#route_address_set) og [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Lagt til kommandoen `rule-set merge`
* Rettelser og forbedringer

#### 1.11.0-beta.3

* Lagt til flere maskeringsalternativer for Hysteria2 **1**
* Rettelser og forbedringer

**1**:

Se [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Oppdatert quic-go til v0.48.2
* Rettelser og forbedringer

#### 1.11.0-alpha.22

* Lagt til et rutingsalternativ for tidsavbrudd for UDP **1**
* Rettelser og forbedringer

**1**:

Se [Regelhandling](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Lagt til støtte for UDP GSO i WireGuard
* GSO tilpasser seg nå automatisk **1**

**1**:

For WireGuard aktiveres GSO automatisk når det er tilgjengelig, både for outbound og endepunkt. Se [Utgående WireGuard](/configuration/outbound/wireguard/#gso).

GSO er fjernet fra TUN. Se [Avviklede funksjoner](/deprecated/#gso-alternativet-i-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Oppgradert WireGuard-outbound til et endepunkt **1**
* Rettelser og forbedringer

**1**:

Det nye WireGuard-endepunktet kombinerer funksjonene til en inbound og en outbound. Den gamle outbounden fjernes i sing-box 1.13.0.

Se [Endepunkt](/configuration/endpoint/), [WireGuard-endepunkt](/configuration/endpoint/wireguard/) og [Migrer WireGuard-outbound-felt til rutingsalternativer](/migration/#migrer-wireguard-outbound-til-endepunkt-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Lagt til advarsler om avviklede funksjoner
* Rettet en feil ved videresending av WebSocket-tilkoblinger via HTTP- og mixed-inbounds
* Rettelser og forbedringer

#### 1.11.0-alpha.18

* Rettelser og forbedringer

#### 1.11.0-alpha.16

* Lagt til DNS-alternativet `cache_capacity` **1**
* Lagt til rutingsalternativene `override_address` og `override_port` **2**
* Rettelser og forbedringer

**1**:

Se [DNS](/configuration/dns/#cache_capacity).

**2**:

Se [Regelhandling](/configuration/route/rule_action/#override_address) og [Migrer felt for overstyring av mål til rutingsalternativer](/migration/#migrer-felt-for-overstyring-av-mål-til-rutingsalternativer-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Forbedret tilkobling via flere nettverk **1**
* Rettelser og forbedringer

**1**:

De nye alternativene gir deg større frihet til å konfigurere nettverksstrategien.

Se [Dial-felt](/configuration/shared/dial/#network_strategy), [Regelhandling](/configuration/route/rule_action/#network_strategy) og [Ruting](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Lagt til støtte for tilkobling via flere nettverk **1**
* Rettelser og forbedringer

**1**:

Dette ligner på strategien i Surge.

Med de nye alternativene kan du koble til via flere nettverksgrensesnitt, foretrekke eller utelukkende bruke én type grensesnitt og angi hvor lenge det skal gå før andre grensesnitt prøves.

Se [Dial-felt](/configuration/shared/dial/#network_strategy), [Regelhandling](/configuration/route/rule_action/#network_strategy) og [Ruting](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Rettelser og forbedringer

#### 1.11.0-alpha.12

* Slått sammen rutingsalternativer og rutingshandlinger **1**
* Lagt til regelelementene `network_type`, `network_is_expensive` og `network_is_constrainted` **2**
* Rettelser og forbedringer

**1**:

Rutingsalternativer i DNS-rutingshandlinger regnes ikke lenger som avviklet. Se [DNS-rutingshandling](/configuration/dns/rule_action/).

Du kan nå også konfigurere `udp_disable_domain_unmapping` og `udp_connect` i rutingshandlingen. Se [Rutingshandling](/configuration/route/rule_action/).

**2**:

I de grafiske klientene kan du nå bruke nye rutingsregelelementer til å matche nettverkstype (Wi-Fi, mobilnett osv.), om nettverket er kostbart å bruke, og om Lav databruk er aktivert.

Se [Rutingsregel](/configuration/route/rule/), [DNS-rutingsregel](/configuration/dns/rule/) og [Hodeløs regel](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Forbedret kompatibiliteten til TUN **1**
* Rettelser og forbedringer

**1**:

Når TUN-stakken `gvisor` er aktivert og den utgående tilkoblingen mislykkes, kan sing-box svare med TCP RST uten å opprette den innkommende tilkoblingen, selv om forespørselen ble godkjent av rutingsreglene.

#### 1.11.0-alpha.7

* Innførte regelhandlinger **1**

**1**:

Nye regelhandlinger erstatter eldre inbound-felt og spesielle outbound-felt og kan brukes til forhåndsmatching **2**.

Se [Regel](/configuration/route/rule/), [Regelhandling](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) og [DNS-regelhandling](/configuration/dns/rule_action/).

Du finner veiledning i [Migrer eldre spesielle outbounds til regelhandlinger](/migration/#migrer-eldre-spesielle-outbounds-til-regelhandlinger-migrate-legacy-special-outbounds-to-rule-actions), [Migrer eldre inbound-felt til regelhandlinger](/migration/#migrer-eldre-inbound-felt-til-regelhandlinger-migrate-legacy-inbound-fields-to-rule-actions) og [Migrer eldre DNS-rutingsalternativer til regelhandlinger](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Dette ligner på forhåndsmatchingen i Surge.

De nye regelhandlingene gir bedre TUN-kompatibilitet ved å la deg avvise tilkoblinger før de opprettes, med TCP RST for TCP-tilkoblinger og ICMP «port utilgjengelig» for UDP-pakker.

Se [Regelhandling](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Oppdatert quic-go til v0.48.1
* Rettet en feil ved angivelse av gateway for TUN
* Rettelser og forbedringer

#### 1.11.0-alpha.2

* Lagt til advarsler ved bruk av avviklede funksjoner
* Rettelser og forbedringer

#### 1.11.0-alpha.1

* Oppdatert quic-go til v0.48.0
* Rettelser og forbedringer

### 1.10.1

* Rettelser og forbedringer

### 1.10.0

Viktige endringer siden 1.9

* Innførte automatisk omdirigering **1**
* Lagt til støtte for AdGuard DNS Filter **2**
* Slått sammen adressefeltene for TUN **3**
* Lagt til tilpasningsmuligheter for `auto-route` og `auto-redirect` **4**
* Fjernet støtten for go1.18 og go1.19 **5**
* Lagt til støtte for avsluttende komma i JSON-konfigurasjonen
* Forbedret protokollgjenkjenningen **6**
* Lagt til `inline` som ny type regelsett **7**
* Lagt til alternativer for tilgangskontroll i Clash API **8**
* Lagt til regelelementet `rule_set_ip_cidr_accept_empty` for adressefiltrering i DNS **9**
* Lagt til støtte for automatisk ny innlasting av lokale regelsett
* Oppdatert bruken av fsnotify **10**
* Lagt til støtte for IP-adresser i kommandoen `rule-set match`
* Lagt til kommandoen `rule-set decompile`
* Lagt til regelelementet `process_path_regex`
* Oppdatert uTLS til v1.6.7 **11**
* Optimalisert minnebruken for regelsett **12**

**1**:

Med den nye funksjonen for automatisk omdirigering kan TUN selv konfigurere omdirigering av tilkoblinger for å forbedre proxyytelsen.

Når automatisk omdirigering er aktivert, kan de nye alternativene for ruteadressesett automatisk legge inn CIDR-regler for mål-IP-adresser fra et angitt regelsett i brannmuren.

Avhengig av innstillingen går trafikk til angitte eller ikke-angitte mål utenom rutene til sing-box for å gi bedre ytelse. Ruteren kan for eksempel fortsatt bruke maskinvareakselerasjon for direktetrafikk.

Se [TUN](/configuration/inbound/tun).

**2**:

Med den nye funksjonen kan du bruke AdGuard DNS Filter-lister i sing-box uten AdGuard Home.

Se [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Se [Migrering](/migration/#tun-adressefelt-er-slått-sammen-tun-address-fields-are-merged).

**4**:

Se [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) og [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Av hensyn til vedlikeholdet kreves minst Go 1.20 for å kompilere sing-box 1.10.0.

**6**:

Lagt til gjenkjenning av BitTorrent, DTLS, RDP og SSH.

QUIC-gjenkjenningen kan nå hente ut riktig servernavn fra Chromium-forespørsler og identifisere vanlige QUIC-klienter som Chromium, Safari, Firefox og quic-go (inkludert uquic som utgir seg for å være Chrome).

**7**:

Den nye typen [regelsett](/configuration/rule-set/), inline, er også den nye standardtypen. Den lar deg skrive hodeløse regler direkte i konfigurasjonen uten å opprette en regelsettfil.

**8**:

Med de nye alternativene for tilgangskontroll kan du gi Clash-kontrollpaneler tilgang til Clash API på lokalnettet. Du kan også selv velge hvilke nettsteder som skal ha tilgang til API-et, i stedet for å gi alle tilgang.

Se [Clash API](/configuration/experimental/clash-api/).

**9**:

Se [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box bruker nå fsnotify riktig og fortsetter å overvåke målfilen selv om den slettes eller opprettes på nytt ved navneendring (for eksempel med `mv`).

Dette gjelder alle stialternativer som støtter ny innlasting, inkludert `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` og `rule_set.path`.

**11**:

Enkelte eldre Chrome-fingeravtrykk er fjernet. I stedet brukes standardfingeravtrykket for Chrome. Se [utls](/configuration/shared/tls#utls).

**12**:

Se [Kildeformat](/configuration/rule-set/source-format/#version).

### 1.9.7

* Rettelser og forbedringer

#### 1.10.0-beta.11

* Oppdatert uTLS til v1.6.7 **1**

**1**:

Enkelte eldre Chrome-fingeravtrykk er fjernet. I stedet brukes standardfingeravtrykket for Chrome. Se [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Lagt til regelelementet `process_path_regex`
* Rettelser og forbedringer

_De frittstående versjonene av sing-box for macOS (>=1.9.5/<1.10.0-beta.11) mislykkes nå ved oppstart uten å vise noen feilmelding. For å starte dem må du manuelt gi systemutvidelsen **Full disktilgang**. Dette skyldes trolig en endring i Apples sikkerhetsregler. I kommende versjoner vil vi varsle brukerne om dette._

### 1.9.6

* Rettelser og forbedringer

### 1.9.5

* Oppdatert quic-go til v0.47.0
* Rettet en feil som hindret domeneoppslag ved direkte tilkobling
* Rettet en feil som gjorde at oppslag i en tom DNS-hurtigbuffer ikke returnerte noen feil
* Rettet en kompileringsfeil med go1.23
* Rettet en feil i protokollgjenkjenning for datastrømmer
* Rettet feil omdirigering i clash-api
* Rettet en lekkasje i hendelseskanalen for WireGuard
* Rettet en feil som gjorde at bufrede tilkoblinger ignorerte tidsfrister for lesing
* Rettet en feil der et frakoblet grensesnitt ble valgt som standard på Windows
* Oppdatert pakke-ID-ene for klientene på Apple-plattformer **1**

**1**:

Se [Migrering](/migration/#oppdateringer-av-bundle-identifier-i-klienter-for-apple-plattformer-bundle-identifier-updates-in-apple-platform-clients).

Vi jobber fortsatt med å få alle sing-box-appene tilbake i App Store og regner med å være i mål innen en uke. SFI er allerede tilgjengelig i App Store og de andre appene i TestFlight.

#### 1.10.0-beta.8

* Rettelser og forbedringer

_Med hjelp fra en nettbruker er vi i ferd med å få sing-box-appene tilbake i App Store. Vi regner med å være i mål innen en måned. Appene er allerede tilgjengelige i TestFlight._

#### 1.10.0-beta.7

* Oppdatert quic-go til v0.47.0
* Rettelser og forbedringer

#### 1.10.0-beta.6

* Lagt til gjenkjenning av RDP-trafikk
* Rettelser og forbedringer

#### 1.10.0-beta.5

* Lagt til støtte for PNA i [Clash API](/configuration/experimental/clash-api/)
* Rettelser og forbedringer

#### 1.10.0-beta.3

* Lagt til gjenkjenning av SSH-trafikk
* Rettelser og forbedringer

#### 1.10.0-beta.2

* Kompilert med go1.23
* Rettelser og forbedringer

### 1.9.4

* Oppdatert quic-go til v0.46.0
* Oppdatert BBR-overbelastningskontrollen i Hysteria2
* Filtrerer nå ipv4hint og ipv6hint i HTTPS-poster etter domenestrategien
* Rettet et krasj ved bruk av prosessregler på Android
* Rettet en feil der adressefilterregler godtok spørringer som ikke gjaldt IP-adresser
* Rettet en feil i UDP-serveren for Shadowsocks AEAD-inbounds med flere brukere
* Rettet standardlisten over protokoller for ALPN i QUIC-transporten til V2Ray
* Rettet standardverdien for slutten av portintervaller i konfigurasjonen
* Rettet en feil ved tilbakestilling av V2Ray-transporter
* Rettet en panikkfeil som oppsto når regelsett genererte dupliserte nøkler for `domain_suffix`
* Rettet en lekkasje av UDP-tilkoblinger ved protokollgjenkjenning
* Rettelser og forbedringer

_På grunn av problemer med Apple-utviklerkontoen vår er det for øyeblikket ikke mulig å laste ned eller oppdatere sing-box-appene på Apple-plattformer. [Ta kontakt med oss](mailto:contact@sagernet.org) hvis bedriften eller organisasjonen din vil hjelpe oss med å komme tilbake i App Store._

#### 1.10.0-alpha.29

* Oppdatert quic-go til v0.46.0
* Rettelser og forbedringer

#### 1.10.0-alpha.25

* Lagt til støtte for AdGuard DNS Filter **1**

**1**:

Med den nye funksjonen kan du bruke AdGuard DNS Filter-lister i sing-box uten AdGuard Home.

Se [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Lagt til støtte for Chromium i QUIC-gjenkjenningen
* Lagt til støtte for å identifisere klienttypen ved QUIC-gjenkjenning **1**
* Rettelser og forbedringer

**1**:

QUIC-gjenkjenningen kan nå hente ut riktig servernavn fra Chromium-forespørsler og identifisere vanlige QUIC-klienter som Chromium, Safari, Firefox og quic-go (inkludert uquic som utgir seg for å være Chrome).

Se [Protokollavlytting](/configuration/route/sniff/) og [Rutingsregel](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimalisert minnebruken for regelsett **1**
* Rettelser og forbedringer

**1**:

Se [Kildeformat](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Lagt til gjenkjenning av DTLS-trafikk
* Rettelser og forbedringer

#### 1.10.0-alpha.19

* Lagt til kommandoen `rule-set decompile`
* Lagt til støtte for IP-adresser i kommandoen `rule-set match`
* Rettelser og forbedringer

#### 1.10.0-alpha.18

* Lagt til `inline` som ny type regelsett **1**
* Lagt til støtte for automatisk ny innlasting av lokale regelsett
* Oppdatert bruken av fsnotify **2**
* Rettelser og forbedringer

**1**:

Den nye typen [regelsett](/configuration/rule-set/), inline, er også den nye standardtypen. Den lar deg skrive hodeløse regler direkte i konfigurasjonen uten å opprette en regelsettfil.

**2**:

sing-box bruker nå fsnotify riktig og fortsetter å overvåke målfilen selv om den slettes eller opprettes på nytt ved navneendring (for eksempel med `mv`).

Dette gjelder alle stialternativer som støtter ny innlasting, inkludert `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` og `rule_set.path`.

#### 1.10.0-alpha.17

* Noen kaotiske endringer **1**
* Regelelementene `rule_set_ipcidr_match_source` har fått nytt navn **2**
* Lagt til regelelementet `rule_set_ip_cidr_accept_empty` for adressefiltrering i DNS **3**
* Oppdatert quic-go til v0.45.1
* Rettelser og forbedringer

**1**:

Det kan være ting som ikke fungerer. Meld gjerne fra om problemer med denne versjonen.

**2**:

I rutings- og DNS-regler har `rule_set_ipcidr_match_source` fått det nye navnet `rule_set_ip_cidr_match_source`. Det gamle navnet fjernes i sing-box 1.11.0.

**3**:

Se [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Lagt til tilpasningsmuligheter for `auto-route` og `auto-redirect` **1**
* Rettelser og forbedringer

**1**:

Se [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) og [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Slått sammen adressefeltene for TUN **1**
* Lagt til støtte for ruteadressesett ved automatisk omdirigering **2**

**1**:

Se [Migrering](/migration/#tun-adressefelt-er-slått-sammen-tun-address-fields-are-merged).

**2**:

Den nye funksjonen kan automatisk legge inn CIDR-regler for mål-IP-adresser fra de angitte regelsettene i brannmuren.

Avhengig av innstillingen går trafikk til angitte eller ikke-angitte mål utenom rutene til sing-box for å gi bedre ytelse. Ruteren kan for eksempel fortsatt bruke maskinvareakselerasjon for direktetrafikk.

Se [route_address_set](/configuration/inbound/tun/#route_address_set) og [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Rettet en feil der automatisk omdirigering konfigurerte forward-kjeden i nftables feil
* Rettelser og forbedringer

### 1.9.3

* Rettelser og forbedringer

#### 1.10.0-alpha.10

* Rettelser og forbedringer

### 1.9.2

* Rettelser og forbedringer

#### 1.10.0-alpha.8

* Fjernet støtten for go1.18 og go1.19 **1**
* Oppdatert quic-go til v0.45.0
* Oppdatert BBR-overbelastningskontrollen i Hysteria2
* Rettelser og forbedringer

**1**:

Av hensyn til vedlikeholdet kreves minst Go 1.20 for å kompilere sing-box 1.10.0.

### 1.9.1

* Rettelser og forbedringer

#### 1.10.0-alpha.7

* Rettelser og forbedringer

#### 1.10.0-alpha.5

* Forbedret automatisk omdirigering **1**

**1**:

Lagt til støtte for nftables og avskjæring av DNS-trafikk.

TUN-inbounds med `auto_route` og `auto_redirect` fungerer nå som forventet på rutere **uten manuelle inngrep**.

#### 1.10.0-alpha.4

* Rettet en feil i automatisk omdirigering **1**
* Forbedret automatisk ruting på Linux **2**

**1**:

TUN-inbounds med `auto_route` og `auto_redirect` fungerer nå som forventet på rutere.

**2**:

TUN-inbounds med `auto_route` og `strict_route` fungerer nå som forventet på rutere og servere, men du må oppdatere bruken av [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Flyttet automatisk omdirigering til TUN **1**
* Rettelser og forbedringer

**1**:

Lagt til støtte for Linux.

Se [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Lagt til støtte for avsluttende komma i JSON-konfigurasjonen
* Lagt til enkel automatisk omdirigering på Android **1**
* Lagt til gjenkjenning av BitTorrent-trafikk **2**

**1**:

Dette lar deg bruke redirect-inbound i sing-box-klienten for Android og konfigurerer automatisk omdirigering av TCP over IPv4 via su.

Dette kan kanskje lindre symptomene hos enkelte med tvangslidelser som tror at omdirigering kan spare mye strøm sammenlignet med systemets HTTP-proxy.

Se [Redirect](/configuration/inbound/redirect/).

**2**:

Se [Protokollavlytting](/configuration/route/sniff/).

### 1.9.0

* Rettelser og forbedringer

Viktige endringer siden 1.8

* Endret virkemåten til `domain_suffix` **1**
* Oppdatert formatet for `process_path` på Windows **2**
* Lagt til DNS-regelelementer for adressefiltrering **3**
* Lagt til støtte for DNS-alternativene for `client-subnet` **4**
* Lagt til støtte for hurtigbufring av avviste DNS-svar **5**
* Lagt til alternativene `bypass_domain` og `search_domain` for plattformens HTTP-proxy **6**
* Lagt til det manglende elementet `rule_set_ipcidr_match_source` i DNS-regler **7**
* Lagt til håndtering av strømstyringshendelser på Windows
* Hurtigbufferen for DNS-transporten fake-ip er nå alltid deaktivert når `dns.independent_cache` er deaktivert
* Forbedret avkortingen av DNS-svar
* Oppdatert Hysteria-protokollen
* Oppdatert quic-go til v0.43.1
* Oppdatert gVisor til 20240422.0
* Redusert risikoen for TunnelVision-angrep **8**

**1**:

Se [Migrering](/migration/#oppdatering-av-virkemåte-for-domain_suffix-domain_suffix-behavior-update).

**2**:

Se [Migrering](/migration/#formatoppdatering-for-process_path-på-windows-process_path-format-update-on-windows).

**3**:

Med den nye DNS-funksjonen kan du mer presist la trafikk til kinesiske nettsteder gå utenom proxyen via **DNS-lekkasjer**. Ikke bruk ukryptert lokal DNS med denne metoden.

Se [Eldre adressefilterfelt](/configuration/dns/rule#eldre-adressefilterfelt-legacy-address-filter-fields).

Oppdatert [klienteksempelet](/manual/proxy/client#trafikkomgåelse-for-kinesiske-brukere-traffic-bypass-usage-for-chinese-users).

**4**:

Se [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) og [DNS-regler](/configuration/dns/rule).

Vi har oppdatert [klienteksempelet](/manual/proxy/client#trafikkomgåelse-for-kinesiske-brukere-traffic-bypass-usage-for-chinese-users) fordi den nye funksjonen hindrer lekkasje av DNS-forespørsler i situasjonen som er beskrevet i `alpha.1`.

**5**:

Med den nye funksjonen kan du hurtigbufre kontrollresultatene fra [eldre adressefilterfelt](/configuration/dns/rule/#eldre-adressefilterfelt-legacy-address-filter-fields) til de utløper.

**6**:

Se [TUN](/configuration/inbound/tun)-inbound.

**7**:

Se [DNS-regel](/configuration/dns/rule/).

**8**:

Se [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Rettelser og forbedringer

#### 1.9.0-rc.20

* Prioriterer `*_route_address` ved automatisk ruting på Linux
* Rettet en feil med `*_route_address` ved automatisk ruting på Darwin

#### 1.8.14

* Rettet en panikkfeil i Hysteria2
* Rettelser og forbedringer

#### 1.9.0-rc.18

* Lagt til støtte for egendefinerte prefikser i alternativene for EDNS0-klientsubnett
* Rettet et krasj i Hysteria2
* Rettet en feil som skadet dataene i `store_rdrc`
* Oppdatert quic-go til v0.43.1
* Rettelser og forbedringer

#### 1.9.0-rc.16

* Redusert risikoen for TunnelVision-angrep **1**
* Rettelser og forbedringer

**1**:

Se [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Rettelser og forbedringer

#### 1.8.13

* Rettet en feil i fake-ip-tilordningen
* Rettelser og forbedringer

#### 1.9.0-rc.14

* Rettelser og forbedringer

#### 1.9.0-rc.13

* Oppdatert Hysteria-protokollen
* Oppdatert quic-go til v0.43.0
* Oppdatert gVisor til 20240422.0
* Rettelser og forbedringer

#### 1.8.12

* Vi har nå offisielle pakkearkiver for APT og DNF **1**
* Rettet MTU-verdien for pakker i QUIC-baserte protokoller
* Rettelser og forbedringer

**1**:

Både stabile versjoner og betaversjoner er tilgjengelige. Se <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Rettelser og forbedringer

#### 1.8.11

* Rettelser og forbedringer

#### 1.8.10

* Rettelser og forbedringer

#### 1.9.0-beta.17

* Oppdatert `quic-go` til v0.42.0
* Rettelser og forbedringer

#### 1.9.0-beta.16

* Rettelser og forbedringer

_Apple har midlertidig blokkert distribusjonen vår via TestFlight, muligens på grunn av for mange betaversjoner. Du kan for øyeblikket verken bli med i testen eller installere eller oppdatere betaversjonen av sing-box-appen. Vi ber om tålmodighet mens saken behandles._

#### 1.9.0-beta.14

* Oppdatert gVisor til 20240212.0-65-g71212d503
* Rettelser og forbedringer

#### 1.8.9

* Rettelser og forbedringer

#### 1.8.8

* Rettelser og forbedringer

#### 1.9.0-beta.7

* Rettelser og forbedringer

#### 1.9.0-beta.6

* Rettet en feil i DNS-regelelementer for adressefiltrering **1**
* Rettet en feil der DNS-outbound svarte med feil data
* Rettelser og forbedringer

**1**:

Rettet en feil som førte til at en DNS-regel for adressefiltrering i noen tilfeller ble avvist på feil grunnlag. Hvis du har aktivert `store_rdrc` for å lagre resultater, bør du vurdere å tømme hurtigbufferfilen.

#### 1.8.7

* Rettelser og forbedringer

#### 1.9.0-alpha.15

* Rettelser og forbedringer

#### 1.9.0-alpha.14

* Forbedret avkortingen av DNS-svar
* Rettelser og forbedringer

#### 1.9.0-alpha.13

* Rettelser og forbedringer

#### 1.8.6

* Rettelser og forbedringer

#### 1.9.0-alpha.12

* Lagt til håndtering av strømstyringshendelser på Windows
* Hurtigbufferen for DNS-transporten fake-ip er nå alltid deaktivert når `dns.independent_cache` er deaktivert
* Rettelser og forbedringer

#### 1.9.0-alpha.11

* Lagt til det manglende elementet `rule_set_ipcidr_match_source` i DNS-regler **1**
* Rettelser og forbedringer

**1**:

Se [DNS-regel](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Lagt til alternativene `bypass_domain` og `search_domain` for plattformens HTTP-proxy **1**
* Rettelser og forbedringer

**1**:

Se [TUN](/configuration/inbound/tun)-inbound.

#### 1.9.0-alpha.8

* Lagt til støtte for hurtigbufring av avviste DNS-svar **1**
* Rettelser og forbedringer

**1**:

Med den nye funksjonen kan du hurtigbufre kontrollresultatene fra [eldre adressefilterfelt](/configuration/dns/rule/#eldre-adressefilterfelt-legacy-address-filter-fields) til de utløper.

#### 1.9.0-alpha.7

* Oppdatert gVisor til 20240206.0
* Rettelser og forbedringer

#### 1.9.0-alpha.6

* Rettelser og forbedringer

#### 1.9.0-alpha.3

* Oppdatert `quic-go` til v0.41.0
* Rettelser og forbedringer

#### 1.9.0-alpha.2

* Lagt til støtte for DNS-alternativene for `client-subnet` **1**
* Rettelser og forbedringer

**1**:

Se [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) og [DNS-regler](/configuration/dns/rule).

Vi har oppdatert [klienteksempelet](/manual/proxy/client#trafikkomgåelse-for-kinesiske-brukere-traffic-bypass-usage-for-chinese-users) fordi den nye funksjonen hindrer lekkasje av DNS-forespørsler i situasjonen som er beskrevet i `alpha.1`.

#### 1.9.0-alpha.1

* Endret virkemåten til `domain_suffix` **1**
* Oppdatert formatet for `process_path` på Windows **2**
* Lagt til DNS-regelelementer for adressefiltrering **3**

**1**:

Se [Migrering](/migration/#oppdatering-av-virkemåte-for-domain_suffix-domain_suffix-behavior-update).

**2**:

Se [Migrering](/migration/#formatoppdatering-for-process_path-på-windows-process_path-format-update-on-windows).

**3**:

Med den nye DNS-funksjonen kan du mer presist la trafikk til kinesiske nettsteder gå utenom proxyen via **DNS-lekkasjer**. Ikke bruk ukryptert lokal DNS med denne metoden.

Se [Eldre adressefilterfelt](/configuration/dns/rule#eldre-adressefilterfelt-legacy-address-filter-fields).

Oppdatert [klienteksempelet](/manual/proxy/client#trafikkomgåelse-for-kinesiske-brukere-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Rettelser og forbedringer

#### 1.8.4

* Rettelser og forbedringer

#### 1.8.2

* Rettelser og forbedringer

#### 1.8.1

* Rettelser og forbedringer

### 1.8.0

* Rettelser og forbedringer

Viktige endringer siden 1.7

* Flyttet innstillingene for hurtigbufferfilen fra Clash API til egne alternativer **1**
* Innførte [regelsett](/configuration/rule-set/) **2**
* Lagt til kommandoene `sing-box geoip`, `sing-box geosite` og `sing-box rule-set` **3**
* Lagt til støtte for nøstede logiske regler **4**
* Gjort `source_ip_is_private` og `ip_is_private` til selvstendige regler **5**
* Lagt til kontekst i feilmeldinger ved dekoding av JSON **6**
* Avviser nå interne fake-ip-spørringer **7**
* Lagt til støtte for GSO i TUN og systemgrensesnittet til WireGuard **8**
* Lagt til `idle_timeout` for URLTest-outbound **9**
* Lagt til enkel gjenkjenning av løkker
* Optimalisert minnebruken for inaktive tilkoblinger
* Oppdatert uTLS til 1.5.4 **10**
* Oppdatert avhengigheter **11**

**1**:

Se [Hurtigbufferfil](/configuration/experimental/cache-file/) og [Migrering](/migration/#migrer-hurtigbufferfil-fra-clash-api-til-uavhengige-alternativer-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Regelsett er selvstendige samlinger av regler som kan kompileres til binærfiler for bedre ytelse. Sammenlignet med eldre GeoIP- og Geosite-ressurser kan de inneholde flere regeltyper, lastes inn raskere, bruke mindre minne og oppdateres automatisk.

Se [Ruting#rule_set](/configuration/route/#rule_set), [Rutingsregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regelsett](/configuration/rule-set/), [Kildeformat](/configuration/rule-set/source-format/) og [Hodeløs regel](/configuration/rule-set/headless-rule/).

Du finner veiledning om migrering av GEO-ressurser i [Migrer GeoIP til regelsett](/migration/#migrer-geoip-til-regelsett-migrate-geoip-to-rule-sets) og [Migrer Geosite til regelsett](/migration/#migrer-geosite-til-regelsett-migrate-geosite-to-rule-sets).

**3**:

Med de nye kommandoene kan du administrere GeoIP-, Geosite- og regelsettressurser og migrere GEO-ressurser til regelsett.

**4**:

I rutingsregler, DNS-regler og de nye hodeløse reglene kan du nå nøste logiske regler i hverandre.

**5**:

Landkoden `private` har aldri eksistert i GeoIP. Den var implementert internt i V2Ray. Siden GeoIP er avviklet, har vi gjort regelen selvstendig. Se [Migrering](/migration/#migrer-geoip-til-regelsett-migrate-geoip-to-rule-sets).

**6**:

Feilmeldinger ved tolking av JSON inneholder nå stien til den aktuelle nøkkelen. Dette gjelder bare ved kompilering med Go 1.21 eller nyere.

**7**:

Alle interne DNS-spørringer hopper nå over DNS-regler der `server` er av typen `fakeip`. Standard DNS-server kan ikke lenger være av typen `fakeip`.

Endringen skal hindre feil bruk og krever normalt ingen tiltak.

**8**:

Se [TUN](/configuration/inbound/tun/)-inbound og [WireGuard](/configuration/outbound/wireguard/)-outbound.

**9**:

Når URLTest har vært inaktiv en viss tid, settes den planlagte målingen av forsinkelse på pause.

**10**:

Lagt til noen nye [fingeravtrykk](/configuration/shared/tls#utls). Fra og med denne utgivelsen krever uTLS også minst Go 1.20.

**11**:

Oppdatert `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` og `wireguard-go` til nyeste versjon, `quic-go` til `0.40.1` og `gvisor` til `20231204.0`

#### 1.8.0-rc.11

* Rettelser og forbedringer

#### 1.7.8

* Rettelser og forbedringer

#### 1.8.0-rc.10

* Rettelser og forbedringer

#### 1.7.7

* Rettet en feil ved validering av `path` i V2Ray-transporten **1**
* Rettelser og forbedringer

**1**:

Se [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Rettelser og forbedringer

#### 1.8.0-rc.3

* Rettet en feil ved validering av `path` i V2Ray-transporten **1**
* Rettelser og forbedringer

**1**:

Se [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Rettelser og forbedringer

#### 1.8.0-rc.1

* Rettelser og forbedringer

#### 1.8.0-beta.9

* Lagt til enkel gjenkjenning av løkker
* Rettelser og forbedringer

#### 1.7.5

* Rettelser og forbedringer

#### 1.8.0-alpha.17

* Lagt til støtte for GSO i TUN og systemgrensesnittet til WireGuard **1**
* Oppdatert uTLS til 1.5.4 **2**
* Oppdatert avhengigheter **3**
* Rettelser og forbedringer

**1**:

Se [TUN](/configuration/inbound/tun/)-inbound og [WireGuard](/configuration/outbound/wireguard/)-outbound.

**2**:

Lagt til noen nye [fingeravtrykk](/configuration/shared/tls#utls). Fra og med denne utgivelsen krever uTLS også minst Go 1.20.

**3**:

Oppdatert `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` og `wireguard-go` til nyeste versjon og `gvisor` til `20231204.0`

Det kan hende noe slutter å fungere. Lykke til!

#### 1.7.4

* Rettelser og forbedringer

_På grunn av den lange ventetiden gir vi ut denne versjonen uten å vente på godkjenning i Apples App Store. Oppdateringer for Apple-plattformer blir derfor forsinket._

#### 1.8.0-alpha.16

* Rettelser og forbedringer

#### 1.8.0-alpha.15

* Noen kaotiske endringer **1**
* Rettelser og forbedringer

**1**:

Endringen skal redusere minnebruken for inaktive tilkoblinger og kan ha effekt på protokollene i tabellen nedenfor.

| Protokoll | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-proxyserver | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksing | ✗ | ✓ |
| Vanlig TLS (Trojan/VLESS uten ekstra underprotokoller) | ✓ | /                |
| Andre protokoller | ✗ | ✗ |

Samtidig kan alt som har fungert til nå, ha sluttet å fungere. Meld gjerne fra om problemer med denne versjonen.

#### 1.8.0-alpha.13

* Rettelser og forbedringer

#### 1.8.0-alpha.10

* Lagt til `idle_timeout` for URLTest-outbound **1**
* Rettelser og forbedringer

**1**:

Når URLTest har vært inaktiv en viss tid, settes den planlagte målingen av forsinkelse på pause.

#### 1.7.2

* Rettelser og forbedringer

#### 1.8.0-alpha.8

* Lagt til kontekst i feilmeldinger ved dekoding av JSON **1**
* Avviser nå interne fake-ip-spørringer **2**
* Rettelser og forbedringer

**1**:

Feilmeldinger ved tolking av JSON inneholder nå stien til den aktuelle nøkkelen. Dette gjelder bare ved kompilering med Go 1.21 eller nyere.

**2**:

Alle interne DNS-spørringer hopper nå over DNS-regler der `server` er av typen `fakeip`. Standard DNS-server kan ikke lenger være av typen `fakeip`.

Endringen skal hindre feil bruk og krever normalt ingen tiltak.

#### 1.8.0-alpha.7

* Rettelser og forbedringer

#### 1.7.1

* Rettelser og forbedringer

#### 1.8.0-alpha.6

* Rettet logikken for matching av regelsett **1**
* Rettelser og forbedringer

**1**:

Reglene i regelelementet `rule_set` kan nå logisk sett regnes som en del av regelen som bruker regelsettene. Tidligere ble de alltid kombinert med logisk OG.

#### 1.8.0-alpha.5

* Regelsett initialiseres nå parallelt
* Gjort `source_ip_is_private` og `ip_is_private` til selvstendige regler **1**

**1**:

Landkoden `private` har aldri eksistert i GeoIP. Den var implementert internt i V2Ray. Siden GeoIP er avviklet, har vi gjort regelen selvstendig. Se [Migrering](/migration/#migrer-geoip-til-regelsett-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Flyttet innstillingene for hurtigbufferfilen fra Clash API til egne alternativer **1**
* Innførte [regelsett](/configuration/rule-set/) **2**
* Lagt til kommandoene `sing-box geoip`, `sing-box geosite` og `sing-box rule-set` **3**
* Lagt til støtte for nøstede logiske regler **4**

**1**:

Se [Hurtigbufferfil](/configuration/experimental/cache-file/) og [Migrering](/migration/#migrer-hurtigbufferfil-fra-clash-api-til-uavhengige-alternativer-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Regelsett er selvstendige samlinger av regler som kan kompileres til binærfiler for bedre ytelse. Sammenlignet med eldre GeoIP- og Geosite-ressurser kan de inneholde flere regeltyper, lastes inn raskere, bruke mindre minne og oppdateres automatisk.

Se [Ruting#rule_set](/configuration/route/#rule_set), [Rutingsregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regelsett](/configuration/rule-set/), [Kildeformat](/configuration/rule-set/source-format/) og [Hodeløs regel](/configuration/rule-set/headless-rule/).

Du finner veiledning om migrering av GEO-ressurser i [Migrer GeoIP til regelsett](/migration/#migrer-geoip-til-regelsett-migrate-geoip-to-rule-sets) og [Migrer Geosite til regelsett](/migration/#migrer-geosite-til-regelsett-migrate-geosite-to-rule-sets).

**3**:

Med de nye kommandoene kan du administrere GeoIP-, Geosite- og regelsettressurser og migrere GEO-ressurser til regelsett.

**4**:

I rutingsregler, DNS-regler og de nye hodeløse reglene kan du nå nøste logiske regler i hverandre.

### 1.7.0

* Rettelser og forbedringer

Viktige endringer siden 1.6

* Lagt til [støtte for å utelukke ruter](/configuration/inbound/tun/) i TUN-inbound
* Lagt til `udp_disable_domain_unmapping` som [lyttealternativ for inbounds](/configuration/shared/listen/) **1**
* Lagt til støtte for [V2Ray-transporten HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Flyttet serverne for multipleksing og UoT til inbound **3**
* Lagt til støtte for TCP Brutal ved multipleksing **4**
* Lagt til `wifi_ssid` og `wifi_bssid` i rutings- og DNS-regler **5**
* Oppdatert quic-go til v0.40.0
* Oppdatert gVisor til 20231113.0

**1**:

Når dette er aktivert, vil svar på UDP-proxyforespørsler til et domene inneholde pakkens opprinnelige adresse i stedet for domenet som adressen er tilordnet.

Alternativet gir kompatibilitet med klienter som ikke kan motta UDP-pakker med domeneadresser, for eksempel Surge.

**2**:

Innført i V2Ray 5.10.0.

Den nye HTTPUpgrade-transporten har bedre ytelse enn WebSocket og er bedre egnet til misbruk av CDN-er.

**3**:

Fra og med 1.7.0 er multipleksing deaktivert som standard og må aktiveres uttrykkelig i inbound-alternativene.

**4**

Dette er Hysterias algoritme for overbelastningskontroll, Brutal, implementert for TCP. Du må installere en kjernemodul på Linux-serveren. Se [TCP Brutal](/configuration/shared/tcp-brutal/) for mer informasjon.

**5**:

Støttes bare i de grafiske klientene på Android og Apple-plattformer.

#### 1.7.0-rc.3

* Rettelser og forbedringer

#### 1.6.7

* Lagt til en knapp for å avinstallere systemutvidelsen i den frittstående grafiske klienten for macOS
* Rettet en feil der brukerkonteksten manglet for UDP i TUIC- og Hysteria2-inbounds
* Rettelser og forbedringer

#### 1.7.0-rc.2

* Rettet en feil der brukerkonteksten manglet for UDP i TUIC- og Hysteria2-inbounds
* Lagt til en knapp for å avinstallere systemutvidelsen i den frittstående grafiske klienten for macOS

#### 1.6.6

* Rettelser og forbedringer

#### 1.7.0-rc.1

* Rettelser og forbedringer

#### 1.7.0-beta.5

* Oppdatert gVisor til 20231113.0
* Rettelser og forbedringer

#### 1.7.0-beta.4

* Lagt til `wifi_ssid` og `wifi_bssid` i rutings- og DNS-regler **1**
* Rettelser og forbedringer

**1**:

Støttes bare i de grafiske klientene på Android og Apple-plattformer.

#### 1.7.0-beta.3

* Rettet en feil der TTL med verdien null ble tilbakestilt
* Rettelser og forbedringer

#### 1.6.5

* Rettet et krasj ved mislykket autentisering i TUIC-inbound
* Rettelser og forbedringer

#### 1.7.0-beta.2

* Rettet et krasj ved mislykket autentisering i TUIC-inbound
* Oppdatert quic-go til v0.40.0
* Rettelser og forbedringer

#### 1.6.4

* Rettelser og forbedringer

#### 1.7.0-beta.1

* Rettelser og forbedringer

#### 1.6.3

* Rettet en feil ved automatisk oppdatering av profiler på iOS og Android
* Rettelser og forbedringer

#### 1.7.0-alpha.11

* Rettet en feil ved automatisk oppdatering av profiler på iOS og Android
* Rettelser og forbedringer

#### 1.7.0-alpha.10

* Rettet en feil som hindret tcp-brutal i å fungere med TLS
* Rettet en feil som i enkelte tilfeller hindret Android-klienten i å avslutte
* Rettelser og forbedringer

#### 1.6.2

* Rettelser og forbedringer

#### 1.6.1

* [Android-klienten](/clients/android/) vår er nå tilgjengelig i Google Play Store ▶️
* Rettelser og forbedringer

#### 1.7.0-alpha.6

* Rettelser og forbedringer

#### 1.7.0-alpha.4

* Flyttet serverne for multipleksing og UoT til inbound **1**
* Lagt til støtte for TCP Brutal ved multipleksing **2**

**1**:

Fra og med 1.7.0 er multipleksing deaktivert som standard og må aktiveres uttrykkelig i inbound-alternativene.

**2**

Dette er Hysterias algoritme for overbelastningskontroll, Brutal, implementert for TCP. Du må installere en kjernemodul på Linux-serveren. Se [TCP Brutal](/configuration/shared/tcp-brutal/) for mer informasjon.

#### 1.7.0-alpha.3

* Lagt til støtte for [V2Ray-transporten HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Rettelser og forbedringer

**1**:

Innført i V2Ray 5.10.0.

Den nye HTTPUpgrade-transporten har bedre ytelse enn WebSocket og er bedre egnet til misbruk av CDN-er.

### 1.6.0

* Rettelser og forbedringer

Viktige endringer siden 1.5

* [Klienten vår for Apple tvOS](/clients/apple/) er nå tilgjengelig i App Store 🍎
* Oppdatert BBR-overbelastningskontrollen for TUIC og Hysteria2 **1**
* Oppdatert Brutal-overbelastningskontrollen for Hysteria2
* Lagt til alternativet `brutal_debug` for Hysteria2
* Oppdatert den eldre Hysteria-protokollen **2**
* Lagt til en kommando for å generere et nøkkelpar med selvsignert TLS-sertifikat
* Fjernet [avviklede funksjoner](/deprecated/) som avtalt

**1**:

Ingen av de eksisterende Go-implementeringene av BBR-overbelastningskontroll er blitt gjennomgått eller enhetstestet. Denne oppdateringen skal rette feil ved flere samtidige sendinger i den gamle implementasjonen, men kan føre til nye problemer.

**2**

Etter samtaler med den opprinnelige utvikleren har vi oppdatert Brutal-overbelastningskontrollen og QUIC-parametrene i den gamle protokollen (Hysteria 1) slik at de samsvarer med Hysteria 2.

#### 1.7.0-alpha.2

* Rettet feil som oppsto i 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Lagt til [støtte for å utelukke ruter](/configuration/inbound/tun/) i TUN-inbound
* Lagt til `udp_disable_domain_unmapping` som [lyttealternativ for inbounds](/configuration/shared/listen/) **1**
* Rettelser og forbedringer

**1**:

Når dette er aktivert, vil svar på UDP-proxyforespørsler til et domene inneholde pakkens opprinnelige adresse i stedet for domenet som adressen er tilordnet.

Alternativet gir kompatibilitet med klienter som ikke kan motta UDP-pakker med domeneadresser, for eksempel Surge.

#### 1.5.5

* Rettet en feil i `auto_route` for IPv6 på Linux **1**
* Lagt til egne utgaver for eldre Windows- og macOS-systemer **2**
* Rettelser og forbedringer

**1**:

Når `auto_route` er aktivert og `strict_route` er deaktivert, er det nå mulig å nå enheten fra eksterne IPv6-adresser.

**2**:

Kompilert med Go 1.20, den siste versjonen som kjører på Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra og macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Rettelser og forbedringer

#### 1.6.0-rc.1

* Lagt til egne utgaver for eldre Windows- og macOS-systemer **1**
* Rettelser og forbedringer

**1**:

Kompilert med Go 1.20, den siste versjonen som kjører på Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra og macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Rettet en feil i `auto_route` for IPv6 på Linux **1**
* Rettelser og forbedringer

**1**:

Når `auto_route` er aktivert og `strict_route` er deaktivert, er det nå mulig å nå enheten fra eksterne IPv6-adresser.

#### 1.5.4

* Rettet et krasj i Clash-hurtigbufferen på arm32-enheter
* Rettelser og forbedringer

#### 1.6.0-beta.3

* Oppdatert den eldre Hysteria-protokollen **1**
* Rettelser og forbedringer

**1**

Etter samtaler med den opprinnelige utvikleren har vi oppdatert Brutal-overbelastningskontrollen og QUIC-parametrene i den gamle protokollen (Hysteria 1) slik at de samsvarer med Hysteria 2.

#### 1.6.0-beta.2

* Lagt til en kommando for å generere et nøkkelpar med selvsignert TLS-sertifikat
* Oppdatert Brutal-overbelastningskontrollen for Hysteria2
* Rettet et krasj i Clash-hurtigbufferen på arm32-enheter
* Oppdatert golang.org/x/net til v0.17.0
* Rettelser og forbedringer

#### 1.6.0-beta.3

* Oppdatert den eldre Hysteria-protokollen **1**
* Rettelser og forbedringer

**1**

Etter samtaler med den opprinnelige utvikleren har vi oppdatert Brutal-overbelastningskontrollen og QUIC-parametrene i den gamle protokollen (Hysteria 1) slik at de samsvarer med Hysteria 2.

#### 1.6.0-beta.2

* Lagt til en kommando for å generere et nøkkelpar med selvsignert TLS-sertifikat
* Oppdatert Brutal-overbelastningskontrollen for Hysteria2
* Rettet et krasj i Clash-hurtigbufferen på arm32-enheter
* Oppdatert golang.org/x/net til v0.17.0
* Rettelser og forbedringer

#### 1.5.3

* Rettet kompatibilitetsproblemer med Android 14
* Rettelser og forbedringer

#### 1.6.0-beta.1

* Rettelser og forbedringer

#### 1.6.0-alpha.5

* Rettet kompatibilitetsproblemer med Android 14
* Oppdatert BBR-overbelastningskontrollen for TUIC og Hysteria2 **1**
* Rettelser og forbedringer

**1**:

Ingen av de eksisterende Go-implementeringene av BBR-overbelastningskontroll er blitt gjennomgått eller enhetstestet. Denne oppdateringen skal rette en minnelekkasje i den nye implementasjonen som ble innført i 1.6.0-alpha.1, men kan føre til nye problemer.

#### 1.6.0-alpha.4

* Lagt til alternativet `brutal_debug` for Hysteria2
* Rettelser og forbedringer

#### 1.5.2

* [Klienten vår for Apple tvOS](/clients/apple/) er nå tilgjengelig i App Store 🍎
* Rettelser og forbedringer

#### 1.6.0-alpha.3

* Rettelser og forbedringer

#### 1.6.0-alpha.2

* Rettelser og forbedringer

#### 1.5.1

* Rettelser og forbedringer

#### 1.6.0-alpha.1

* Oppdatert BBR-overbelastningskontrollen for TUIC og Hysteria2 **1**
* Oppdatert quic-go til v0.39.0
* Oppdatert gVisor til 20230814.0
* Fjernet [avviklede funksjoner](/deprecated/) som avtalt
* Rettelser og forbedringer

**1**:

Ingen av de eksisterende Go-implementeringene av BBR-overbelastningskontroll er blitt gjennomgått eller enhetstestet. Denne oppdateringen skal rette feil ved flere samtidige sendinger i den gamle implementasjonen, men kan føre til nye problemer.

### 1.5.0

* Rettelser og forbedringer

Viktige endringer siden 1.4

* Lagt til støtte for [ECH på serversiden](/configuration/shared/tls/) i TLS
* Forbedret klientkonfigurasjonen for TLS ECH
* Lagt til en nøkkelpargenerator for TLS ECH **1**
* Lagt til støtte for TLS ECH i QUIC-baserte protokoller **2**
* Lagt til støtte for KDE i alternativet `set_system_proxy` for HTTP-inbound
* Lagt til støtte for Hysteria2-protokollen **3**
* Lagt til alternativet `interrupt_exist_connections` for `Selector`- og `URLTest`-outbounds **4**
* Lagt til støtte for DNS01-utfordringer hos ACME-utstederen av TLS-sertifikater **5**
* Lagt til kommandoen `merge` **6**
* Merket [avviklede funksjoner](/deprecated/)

**1**:

Bruk kommandoen `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alle inbounds og outbounds støttes, inkludert `Naiveproxy`, `Hysteria[/2]`, `TUIC` og `V2ray QUIC transport`.

**3**:

Se [Innkommende Hysteria2](/configuration/inbound/hysteria2/) og [Utgående Hysteria2](/configuration/outbound/hysteria2/)

Du finner protokollbeskrivelsen på [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Avbryt eksisterende tilkoblinger når valgt outbound endres.

Innstillingen gjelder bare innkommende tilkoblinger. Interne tilkoblinger avbrytes alltid.

**5**:

Bare `Alibaba Cloud DNS` og `Cloudflare` støttes. Se [ACME-felt](/configuration/shared/tls#acme-felt-acme-fields) og [Felt for DNS01-utfordringer](/configuration/shared/dns01_challenge/).

**6**:

Kommandoen leser også inn ressurser som konfigurasjonsfilen viser til med filstier, og bygger dem inn i konfigurasjonen. Dette gjelder for eksempel TLS-sertifikater og private SSH-nøkler.

#### 1.5.0-rc.6

* Rettelser og forbedringer

#### 1.4.6

* Rettelser og forbedringer

#### 1.5.0-rc.5

* Rettet en sårbarhet knyttet til feilaktig autentisering i SOCKS5-inbound
* Rettelser og forbedringer

**Sikkerhetsvarsel**

Denne oppdateringen retter en sårbarhet knyttet til feilaktig autentisering i SOCKS-inbound i sing-box. Sårbarheten gjør det mulig for en angriper å omgå brukerautentiseringen med spesialutformede forespørsler. Vi anbefaler alle som gjør SOCKS-servere med brukerautentisering tilgjengelige i usikre miljøer, å oppdatere umiddelbart.

#### 1.4.5

* Rettet en sårbarhet knyttet til feilaktig autentisering i SOCKS5-inbound
* Rettelser og forbedringer

**Sikkerhetsvarsel**

Denne oppdateringen retter en sårbarhet knyttet til feilaktig autentisering i SOCKS-inbound i sing-box. Sårbarheten gjør det mulig for en angriper å omgå brukerautentiseringen med spesialutformede forespørsler. Vi anbefaler alle som gjør SOCKS-servere med brukerautentisering tilgjengelige i usikre miljøer, å oppdatere umiddelbart.

#### 1.5.0-rc.3

* Rettelser og forbedringer

#### 1.5.0-beta.12

* Lagt til kommandoen `merge` **1**
* Rettelser og forbedringer

**1**:

Kommandoen leser også inn ressurser som konfigurasjonsfilen viser til med filstier, og bygger dem inn i konfigurasjonen. Dette gjelder for eksempel TLS-sertifikater og private SSH-nøkler.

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

* Lagt til støtte for DNS01-utfordringer hos ACME-utstederen av TLS-sertifikater **1**
* Rettelser og forbedringer

**1**:

Bare `Alibaba Cloud DNS` og `Cloudflare` støttes. Se [ACME-felt](/configuration/shared/tls#acme-felt-acme-fields) og [Felt for DNS01-utfordringer](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Lagt til alternativet `interrupt_exist_connections` for `Selector`- og `URLTest`-outbounds **1**
* Rettelser og forbedringer

**1**:

Avbryt eksisterende tilkoblinger når valgt outbound endres.

Innstillingen gjelder bare innkommende tilkoblinger. Interne tilkoblinger avbrytes alltid.

#### 1.4.3

* Rettelser og forbedringer

#### 1.5.0-beta.8

* Rettelser og forbedringer

#### 1.4.2

* Rettelser og forbedringer

#### 1.5.0-beta.6

* Rettet kompatibilitetsproblemer med den offisielle Hysteria2-serveren og -klienten
* Rettelser og forbedringer
* Merket [avviklede funksjoner](/deprecated/)

#### 1.5.0-beta.3

* Rettelser og forbedringer
* Oppdatert dokumentasjonen for Hysteria2 **1**

**1**:

Lagt til merknader om kompatibilitetsproblemer med den offisielle Hysteria2-serveren og -klienten ved bruk av `fastOpen=false` eller en UDP-MTU på minst 1200.

#### 1.5.0-beta.2

* Lagt til støtte for Hysteria2-protokollen **1**
* Rettelser og forbedringer

**1**:

Se [Innkommende Hysteria2](/configuration/inbound/hysteria2/) og [Utgående Hysteria2](/configuration/outbound/hysteria2/)

Du finner protokollbeskrivelsen på [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Lagt til støtte for [ECH på serversiden](/configuration/shared/tls/) i TLS
* Forbedret klientkonfigurasjonen for TLS ECH
* Lagt til en nøkkelpargenerator for TLS ECH **1**
* Lagt til støtte for TLS ECH i QUIC-baserte protokoller **2**
* Lagt til støtte for KDE i alternativet `set_system_proxy` for HTTP-inbound

**1**:

Bruk kommandoen `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alle inbounds og outbounds støttes, inkludert `Naiveproxy`, `Hysteria`, `TUIC` og `V2ray QUIC transport`.

#### 1.4.1

* Rettelser og forbedringer

### 1.4.0

* Rettet feil og oppdatert avhengigheter

Viktige endringer siden 1.3

* Lagt til støtte for TUIC **1**
* Lagt til alternativet `udp_over_stream` for TUIC-klienten **2**
* Lagt til støtte for Multipath TCP **3**
* Lagt til alternativene `include_interface` og `exclude_interface` for TUN-inbound
* Gjentakende oppgaver settes på pause når nettverk mangler eller enheten er inaktiv
* Forbedret klientene for Android og Apple-plattformer

*1*:

Se [Innkommende TUIC](/configuration/inbound/tuic/) og [Utgående TUIC](/configuration/outbound/tuic/)

**2**:

Dette er en tilpasning av [UDP over TCP-protokollen](/configuration/shared/udp-over-tcp/) til TUIC. Den gir en modus for videresending av UDP over QUIC-strømmer som TUIC mangler. Siden dette er en tilleggsprotokoll, må du bruke sing-box eller et annet program som støtter protokollen, som server.

Modusen gir ingen fordeler ved vanlig bruk av UDP-proxyer og bør bare brukes til å videresende strømmebasert UDP-trafikk (i praksis QUIC-strømmer).

*3*:

Krever at sing-box er kompilert med Go 1.21.

#### 1.4.0-rc.3

* Rettelser og forbedringer

#### 1.4.0-rc.2

* Rettelser og forbedringer

#### 1.4.0-rc.1

* Rettet en feil i UDP-håndteringen i TUIC

#### 1.4.0-beta.6

* Lagt til alternativet `udp_over_stream` for TUIC-klienten **1**
* Lagt til alternativene `include_interface` og `exclude_interface` for TUN-inbound
* Rettelser og forbedringer

**1**:

Dette er en tilpasning av [UDP over TCP-protokollen](/configuration/shared/udp-over-tcp/) til TUIC. Den gir en modus for videresending av UDP over QUIC-strømmer som TUIC mangler. Siden dette er en tilleggsprotokoll, må du bruke sing-box eller et annet program som støtter protokollen, som server.

Modusen gir ingen fordeler ved vanlig bruk av UDP-proxyer og bør bare brukes til å videresende strømmebasert UDP-trafikk (i praksis QUIC-strømmer).

#### 1.4.0-beta.5

* Rettelser og forbedringer

#### 1.4.0-beta.4

* De grafiske klientene husker nå hvilke grupper som er utvidet
* Rettelser og forbedringer

#### 1.4.0-beta.3

* Rettelser og forbedringer

#### 1.4.0-beta.2

* Lagt til støtte for Multipath TCP **1**
* Fjernet QUIC-støtten for Go 1.18 og 1.19 på grunn av endringer i oppstrømsprosjektet
* Rettelser og forbedringer

*1*:

Krever at sing-box er kompilert med Go 1.21.

#### 1.4.0-beta.1

* Lagt til støtte for TUIC **1**
* Gjentakende oppgaver settes på pause når nettverk mangler eller enheten er inaktiv
* Rettelser og forbedringer

*1*:

Se [Innkommende TUIC](/configuration/inbound/tuic/) og [Utgående TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Rettelser og forbedringer

#### 1.3.5

* Rettelser og forbedringer
* Lansert klientappene våre for [Apple tvOS](/clients/apple/) **1**
* Lagt til støtte for proxy per app og utløsere ved installasjon og oppdatering av apper i Android-klienten
* Lagt til støtte for profildeling i klientene for Android, iOS og macOS

**1**:

Siden appen krever tvOS 17, kan den foreløpig ikke sendes inn til App Store. Den kan bare lastes ned via TestFlight.

#### 1.3.4

* Rettelser og forbedringer
* Vi er nå i [App Store](https://apps.apple.com/us/app/sing-box/id6451272673), og det vil alltid være gratis! Merk at strengere og mer tidkrevende gjennomgang vil forsinke utgivelser i butikken.
* Vi har laget en frittstående versjon av macOS-klienten fordi den opprinnelige apputvidelsen krever distribusjon via App Store. Du kan laste den ned som SFM-version-universal.zip blant utgivelsesfilene.

#### 1.3.3

* Rettelser og forbedringer

#### 1.3.1-rc.1

* Rettet feil og oppdatert avhengigheter

#### 1.3.1-beta.3

* Lansert de nye klientappene våre for [iOS](/clients/apple/) og [macOS](/clients/apple/) **1**
* Rettelser og forbedringer

**1**:

Den gamle TestFlight-lenken og appen fungerer ikke lenger.

#### 1.3.1-beta.2

* Rettet feil og oppdatert avhengigheter

#### 1.3.1-beta.1

* Rettelser og forbedringer

### 1.3.0

* Rettet feil og oppdatert avhengigheter

Viktige endringer siden 1.2

* Lagt til støtte for [FakeIP](/configuration/dns/fakeip/) **1**
* Forbedret multipleksing **2**
* Lagt til støtte for [omvendt DNS-tilordning](/configuration/dns#reverse_mapping)
* Lagt til DNS-regelhandlingen `rewrite_ttl`
* Lagt til alternativet `store_fakeip` i Clash API
* Lagt til støtte for flere motparter i [WireGuard](/configuration/outbound/wireguard#peers)-outbound
* Lagt til gjenkjenning av løkker
* Lagt til kompatibilitet med Clash.Meta API i Clash API
* Laster som standard ned Yacd-meta hvis den angitte `external_ui`-mappen for Clash er tom
* Lagt til alternativer for sti og hodefelt i HTTP-outbound
* URLTest kjører en ny kontroll etter nettverksendringer
* Rettet en feil i TUN-stakken `system` på iOS
* Rettet en feil i nettverksovervåkingen på Android og iOS
* Oppdatert protokollene VLESS og XUDP
* Gjort splice kompatibelt med systemer for trafikkstatistikk som Clash API
* Redusert minnebruken for inaktive tilkoblinger betraktelig
* Forbedret hurtigbufringen av DNS-svar
* Lagt til [alternativet](/configuration/dns#independent_cache) `independent_cache` for DNS
* Implementert Shadowsocks-klienten på nytt
* Lagt til støtte for multipleksing i VLESS-outbound
* Legger automatisk til regler i Windows-brannmuren slik at TUN-stakken «system» fungerer
* Rettet støtten for TLS 1.2 i ShadowTLS-klienten
* Lagt til [alternativet](/configuration/experimental/cache-file/#cache_id) `cache_id` for hurtigbufferfilen til Clash
* Rettet en feil i DNS-transporten `local` på Android

*1*:

Se [Vanlige spørsmål](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) for mer informasjon.

*2*:

Lagt til den nye multipleksingsprotokollen `h2mux` og multipleksingsalternativet `padding`. Se [Multipleksing](/configuration/shared/multiplex/).

#### 1.3-rc2

* Rettet en feil i DNS-transporten `local` på Android
* Rettet feil og oppdatert avhengigheter

#### 1.3-rc1

* Rettet feil og oppdatert avhengigheter

#### 1.3-beta14

* Rettelser og forbedringer

#### 1.3-beta13

* Rettet en feil ved oppslag av fakeip-domener  **1**
* Avviklet ruting på lag 3
* Rettet feil og oppdatert avhengigheter

**1**:

Når måladressen for tilkoblingen kommer fra fakeip, ser sing-box bort fra DNS-regler med servertypen fakeip.

#### 1.3-beta12

* Legger automatisk til regler i Windows-brannmuren slik at TUN-stakken «system» fungerer
* Rettet støtten for TLS 1.2 i ShadowTLS-klienten
* Lagt til [alternativet](/configuration/experimental/cache-file/#cache_id) `cache_id` for hurtigbufferfilen til Clash
* Rettelser og forbedringer

#### 1.3-beta11

* Rettet feil og oppdatert avhengigheter

#### 1.3-beta10

* Forbedret direkte kopiering **1**
* Forbedret hurtigbufringen av DNS-svar
* Lagt til [alternativet](/configuration/dns#independent_cache) `independent_cache` for DNS
* Implementert Shadowsocks-klienten på nytt **2**
* Lagt til støtte for multipleksing i VLESS-outbound
* Aktivert TCP-keepalive for TCP-tilkoblinger via gVisor i WireGuard
* Rettelser og forbedringer

**1**:

* Gjort splice kompatibelt med systemer for trafikkstatistikk som Clash API
* Redusert minnebruken for inaktive tilkoblinger betraktelig

**2**:

Forbedret ytelsen og redusert minnebruken.

#### 1.3-beta9

* Forbedret multipleksing **1**
* Rettelser og forbedringer

*1*:

Lagt til den nye multipleksingsprotokollen `h2mux` og multipleksingsalternativet `padding`. Se [Multipleksing](/configuration/shared/multiplex/).

#### 1.2.6

* Rettet feil og oppdatert avhengigheter

#### 1.3-beta8

* Rettet en feil i TUN-stakken `system` på iOS
* Rettet en feil i nettverksovervåkingen på Android og iOS
* Oppdatert protokollene VLESS og XUDP **1**
* Rettelser og forbedringer

*1*:

Oppdateringen bryter kompatibiliteten for XUDP i VLESS når Vision er aktivert som flyt.

#### 1.3-beta7

* Lagt til alternativene `path` og `headers` for HTTP-outbound
* Lagt til støtte for flere brukere i den eldre AEAD-inbounden for Shadowsocks
* Rettelser og forbedringer

#### 1.2.4

* Rettelser og forbedringer

#### 1.3-beta6

* Rettet en feil ved ny tilkobling i WireGuard
* URLTest kjører en ny kontroll etter nettverksendringer
* Rettet feil og oppdatert avhengigheter

#### 1.3-beta5

* Lagt til kompatibilitet med Clash.Meta API i Clash API
* Laster som standard ned Yacd-meta hvis den angitte `external_ui`-mappen for Clash er tom
* Lagt til alternativer for sti og hodefelt i HTTP-outbound
* Rettelser og forbedringer

#### 1.3-beta4

* Rettet feil

#### 1.3-beta2

* Laster ned clash-dashboard hvis den angitte `external_ui`-mappen for Clash er tom
* Rettet feil og oppdatert avhengigheter

#### 1.3-beta1

* Lagt til støtte for [omvendt DNS-tilordning](/configuration/dns#reverse_mapping)
* Lagt til støtte for [ruting på lag 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Lagt til DNS-regelhandlingen `rewrite_ttl`
* Lagt til støtte for [FakeIP](/configuration/dns/fakeip/) **2**
* Lagt til alternativet `store_fakeip` i Clash API
* Lagt til støtte for flere motparter i [WireGuard](/configuration/outbound/wireguard#peers)-outbound
* Lagt til gjenkjenning av løkker

*1*:

Foreløpig kan du bruke dette til å [rute tilkoblinger direkte til WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) eller blokkere tilkoblinger på IP-laget.

*2*:

Se [Vanlige spørsmål](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) for mer informasjon.

#### 1.2.3

* Lansert vår [nye Android-klient](/clients/android/)
* Forbedret mål-NAT for UDP-trafikk til domener
* Oppdatert Reality-protokollen
* Rettet beregningen av TTL for DNS-svar
* Rettet kompatibilitetsproblemer i HTTP-transporten til V2Ray
* Rettet feil og oppdatert avhengigheter

#### 1.2.2

* DNS-regler godtar nå `any` som outbound **1**
* Rettet feil og oppdatert avhengigheter

*1*:

Du kan nå bruke outbound-regelen `any` til å matche oppslag av serveradresser i stedet for å oppgi alle serverdomenene i `domain`-regelen.

#### 1.2.1

* Rettet en feil der standardverten manglet i forespørsler fra HTTP-transporten til V2Ray
* Tømmer DNS-hurtigbufferen på macOS når TUN starter eller avsluttes
* Rettet kompatibilitetsproblemer mellom DNS-avskjæring i TUN og systemd-resolved

### 1.2.0

* Rettet feil og oppdatert avhengigheter

Viktige endringer siden 1.1

* Lansert vår [nye iOS-klient](/clients/apple/)
* Innførte [versjon 2 av UDP over TCP-protokollen](/configuration/shared/udp-over-tcp/)
* Lagt til [plattformalternativer](/configuration/inbound/tun#platform) for TUN-inbound
* Lagt til [versjon 3 av ShadowTLS-protokollen](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Lagt til støtte for [VLESS-server](/configuration/inbound/vless/) og [Vision](/configuration/outbound/vless#flow)
* Lagt til støtte for [Reality TLS](/configuration/shared/tls/)
* Lagt til en [NTP-tjeneste](/configuration/ntp/)
* Lagt til støtte for [DNS-server via DHCP](/configuration/dns/server/)
* Lagt til støtte for [validering av vertsnøkler](/configuration/outbound/ssh/) i SSH
* Lagt til DNS-regelelementet [query_type](/configuration/dns/rule/)
* Lagt til støtte for reserveløsninger i V2Ray-transport
* Lagt til støtte for egendefinerte TLS-servere i HTTP-baserte V2Ray-transporter
* Lagt til støtte for tilstandskontroller i HTTP-baserte V2Ray-transporter
* Lagt til støtte for flere konfigurasjoner

#### 1.2-rc1

* Rettet feil og oppdatert avhengigheter

#### 1.2-beta10

* Lagt til støtte for flere konfigurasjoner **1**
* Rettet feil og oppdatert avhengigheter

*1*:

Du kan nå angi parameteren `--config` eller `-c` flere ganger eller bruke den nye parameteren `--config-directory` eller `-C` for å laste inn alle konfigurasjonsfilene i en mappe.

Konfigurasjonsfilene som lastes inn, sorteres etter navn. Legg til et tallprefiks i filnavnet for å styre rekkefølgen filene slås sammen i.

#### 1.1.7

* Forbedret stabiliteten til VMess-serveren
* Rettet en feil der `auto_detect_interface` identifiserte feil standardgrensesnitt på Windows
* Rettet feil og oppdatert avhengigheter

#### 1.2-beta9

* Innførte [versjon 2 av UDP over TCP-protokollen](/configuration/shared/udp-over-tcp/)
* Lagt til støtte for tilstandskontroller i HTTP-baserte V2Ray-transporter
* Fjernet lengdegrensen for short_id i konfigurasjonen av Reality TLS
* Rettet feil og oppdatert avhengigheter

#### 1.2-beta8

* Oppdatert bibliotekene Reality og uTLS
* Rettet en feil der `auto_detect_interface` identifiserte feil standardgrensesnitt på Windows

#### 1.2-beta7

* Rettet et kompatibilitetsproblem mellom Vision-underprotokollen i VLESS og Xray-core-klienten
* Forbedret stabiliteten til VMess-serveren

#### 1.2-beta6

* Lansert vår [nye iOS-klient](/clients/apple/)
* Lagt til [plattformalternativer](/configuration/inbound/tun#platform) for TUN-inbound
* Lagt til støtte for egendefinerte TLS-servere i HTTP-baserte V2Ray-transporter
* Lagt til generate-kommandoer
* Aktivert XUDP som standard i VLESS
* Oppdatert Reality-serveren
* Oppdatert Vision-protokollen
* Rettet en feil i [flytinnstillingen for brukere på VLESS-serveren](/configuration/inbound/vless#usersflow)
* Feilrettinger
* Oppdatert avhengigheter

#### 1.2-beta5

* Lagt til støtte for [VLESS-server](/configuration/inbound/vless/) og [Vision](/configuration/outbound/vless#flow)
* Lagt til støtte for [Reality TLS](/configuration/shared/tls/)
* Rettet matching av private adresser

#### 1.1.6

* Forbedret VMess-forespørsler
* Rettet en feil ved omdirigering av IPv6 på Linux
* Rettet matching av private adresser i GeoIP
* Rettet en feil ved tolking av UDP-meldinger i Hysteria
* Rettet svaret på SOCKS-tilkoblingsforespørsler
* Deaktiverer beskyttelsen av VMess-hodet når transport er aktivert
* Oppdatert versjonsnummeret og det innledende saltet for QUIC v2

#### 1.2-beta4

* Lagt til en [NTP-tjeneste](/configuration/ntp/)
* Lagt til støtte for flere servernavn og brukere i ShadowTLS
* Lagt til støtte for streng modus i ShadowTLS v3
* Lagt til støtte for uTLS i ShadowTLS v3

#### 1.2-beta3

* Oppdatert versjonsnummeret og det innledende saltet for QUIC v2
* Rettet en feil i implementeringen av ShadowTLS v3

#### 1.2-beta2

* Lagt til [versjon 3 av ShadowTLS-protokollen](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Lagt til støtte for reserveløsninger i V2Ray-transport
* Rettet en feil ved tolking av UDP-meldinger i Hysteria
* Rettet svaret på SOCKS-tilkoblingsforespørsler
* Deaktiverer beskyttelsen av VMess-hodet når transport er aktivert

#### 1.2-beta1

* Lagt til støtte for [DNS-server via DHCP](/configuration/dns/server/)
* Lagt til støtte for [validering av vertsnøkler](/configuration/outbound/ssh/) i SSH
* Lagt til DNS-regelelementet [query_type](/configuration/dns/rule/)
* Lagt til V2Ray-API-et for [brukerstatistikk](/configuration/experimental/v2ray-api/#statsusers)
* Lagt til et nytt Clash-API for DNS-spørringer
* Forbedret VMess-forespørsler
* Rettet en feil ved omdirigering av IPv6 på Linux
* Rettet matching av private adresser i GeoIP

#### 1.1.5

* Lagt til støtte for Go 1.20
* Rettet standardverdien for DF i inbounds
* Rettet ruting med auth_user for Naive-inbound
* Rettet en feil i gRPC Lite-hodet
* Rutingsregler skiller ikke lenger mellom store og små bokstaver i domenenavn

#### 1.1.4

* Rettet en feil i DNS-loggen
* Rettet en feil der det ble skrevet til en lukket h2-tilkobling
* Rettet en feil ved oppretting av UDP-basert DNS-transport fra en ren IPv6-adresse

#### 1.1.2

* Rettet autentisering i HTTP-proxyen
* Rettet en feil ved henting av brukeren fra en strømbasert pakkeforbindelse
* Rettet TTL-verdien i DNS-svar
* Rettet en feil ved overstyring av pakkeforbindelser
* Unngår å overskrive listen over unntak for systemproxyen
* Forbedret DNS-loggen

#### 1.1.1

* Rettet en feil i ACME-konfigurasjonen
* Rettet en feil i pakkeforbindelser i VMess
* Undertrykker feilmeldingen fra quic-go ved angivelse av DF

#### 1.1

* Rettet en feil ved lukking av Clash-hurtigbufferen

Viktige endringer siden 1.0

* Lagt til støtte for bruk med VpnService på Android
* Lagt til støtte for TUN i WireGuard-outbound
* Lagt til TUN-stakken «system»
* Lagt til et kommentarfilter for konfigurasjonen
* Lagt til et alternativ for å gjøre Proxy Protocol-hodet valgfritt
* Lagt til støtte for Clash-modus og varig lagring av innstillinger
* Lagt til støtte for TLS ECH og uTLS i alternativene for utgående TLS
* Bygd inn simple-obfs og v2ray-plugin
* Lagt til en ShadowsocksR-outbound
* Lagt til VLESS-outbound og XUDP
* Venter ikke lenger på svar på TCP-håndtrykket i Hysteria
* Lagt til støtte for V2Ray-multipleksing i alle inbounds
* Lagt til støtte for XUDP i VMess
* Forbedret skriving til WebSocket
* Forbedret tilbakeskriving i TProxy
* Rettet en DNS-lekkasje som skyldtes måten Windows normalt utfører DNS-oppslag på når flere nettverksgrensesnitt er i bruk
* Lagt til lyttealternativet sniff_timeout
* Lagt til støtte for egendefinerte ruter i TUN
* Lagt til et alternativ for å tilpasse reserverte byte i WireGuard
* Delt bind_address i egne felt for IPv4 og IPv6
* Lagt til støtte for ShadowTLS v1 og v2

#### 1.1-rc1

* Rettet TLS-konfigurasjonen for h2-serveren
* Rettet et krasj ved angivelse av en ugyldig metode i Shadowsocks-inbound med flere brukere
* Rettet en feil ved lytting på UDP
* Rettet en feil ved kontroll av ugyldige pakker på macOS

#### 1.1-beta18

* Styrket beskyttelsen mot aktiv sondering på ShadowTLS-serveren **1**

**1**:

Alternativet `fallback_after` er fjernet.

#### 1.1-beta17

* Rettet en feil i ShadowTLS-serveren **1**

*1*:

Lagt til alternativet [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Lagt til støtte for den nye tidsfristen i x/h2
* Rettet en feil ved kopiering via rør
* Rettet en feil ved dekryptering av XPlus-pakker
* Rettet matching av prosessnavn på macOS Ventura
* Rettet en feil i keepalive for smux
* Rettet en feil i forespørselsbufferen for VMess
* Rettet en feil i h2c-transporten
* Rettet en feil i GeoIP for Tor
* Rettet en feil ved UDP-tilkobling i multipleksingsklienten
* Rettet standardstrategien for DNS-transport

#### 1.1-beta16

* Forbedret ShadowTLS-serveren
* Rettet standardstrategien for DNS-transport
* Oppdatert uTLS til v1.2.0

#### 1.1-beta15

* Lagt til støtte for den nye tidsfristen i x/h2
* Rettet en feil ved UDP-tilkobling i multipleksingsklienten
* Rettet en feil i DNS-bufferen
* Rettet en feil ved nye forsøk på DNS-oppslag over QUIC
* Rettet en feil ved oppretting av TLS-konfigurasjonen
* Rettet en feil i ALPN for WebSocket
* Rettet en feil i GeoIP for Tor

#### 1.1-beta14

* Lagt til støtte for flere brukere i Hysteria-inbound **1**
* Lagt til støtte for egendefinerte TLS-klienter i standardimplementasjonen av gRPC
* Rettet en feil i keepalive for smux
* Rettet en feil i forespørselsbufferen for VMess
* Rettet standardvirkemåten til den lokale DNS-serveren
* Rettet en feil i h2c-transporten

*1*:

Feltene `auth` og `auth_str` er erstattet av feltet `users`.

#### 1.1-beta13

* Lagt til et alternativ for å angi antall arbeidsprosesser i WireGuard-outbound
* Delt bind_address i egne felt for IPv4 og IPv6
* Flyttet håndteringen av WFP til streng ruting
* Rettet en panikkfeil ved lukking av WireGuard-outbound
* Rettet matching av prosessnavn på macOS Ventura
* @HyNetwork rettet en feil ved migrering av QUIC-tilkoblinger
* @HyNetwork rettet håndteringen av SNI i QUIC-klienten

#### 1.1-beta12

* Rettet en feil i uTLS-konfigurasjonen
* Oppdatert quic-go til v0.30.0
* Oppdatert cloudflare-tls til go1.18.7

#### 1.1-beta11

* Lagt til et alternativ for å tilpasse reserverte byte i WireGuard
* Rettet en feil i ShadowTLS v2
* Rettet en feil i DNS-transporten over h3
* Rettet en feil ved kopiering via rør
* Rettet en feil ved dekryptering av XPlus-pakker
* Rettet en feil i V2Ray-API-et
* Undertrykker feilmeldingen om manglende nettverk
* Forbedret den lokale DNS-transporten

#### 1.1-beta10

* Lagt til lyttealternativet [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Lagt til støtte for [egendefinerte ruter](/configuration/inbound/tun#inet4_route_address) i TUN **1**
* Rettet en feil i overvåkingen av nettverksgrensesnitt
* Rettet en feil i plassen som reserveres foran WebSocket-data
* Rettet en feil i uTLS-håndtrykket
* Rettet en feil i SSH-outbound
* Rettet gjenkjenningen av fragmenterte ClientHello-meldinger i QUIC
* Rettet håndteringen av DF i Hysteria
* Rettet en overløpsfeil i Naive
* Kontrollerer målet før en UDP-tilkobling opprettes
* Oppdatert uTLS til v1.1.5
* Oppdatert tfo-go til v2.0.2
* Oppdatert fsnotify til v1.6.0
* Oppdatert grpc til v1.50.1

*1*:

`strict_route` er fjernet på Windows.

#### 1.0.6

* Rettet en feil i SSH-outbound
* Rettet gjenkjenningen av fragmenterte ClientHello-meldinger i QUIC
* Rettet en overløpsfeil i Naive
* Kontrollerer målet før en UDP-tilkobling opprettes

#### 1.1-beta9

* Rettet en rutingsfeil på Windows **1**
* Lagt til [statistikk-API-et for V2Ray](/configuration/experimental/v2ray-api/)
* Lagt til støtte for ShadowTLS v2 **2**
* Rettelser og forbedringer

**1**:

* Rettet en DNS-lekkasje som skyldtes [måten Windows normalt utfører DNS-oppslag på når flere nettverksgrensesnitt er i bruk](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Tømmer DNS-hurtigbufferen i Windows ved oppstart og avslutning

**2**:

Se [Innkommende ShadowTLS](/configuration/inbound/shadowtls#version) og [Utgående ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Rettet lekkasjer ved avslutning
* Forbedret skriving til WebSocket
* Forbedret tilbakeskriving i TProxy
* Forbedret håndteringen av 4in6
* Rettet feil i Shadowsocks-programtillegg
* Rettet en feil der kildeadressen manglet i transporttilkoblingen
* Rettet en feil i utgående SOCKS5-tilkoblinger med fullstendig kvalifiserte domenenavn
* Rettet en feil ved lesing av kildeadressen fra grpc-go

#### 1.0.5

* Rettet en feil der kildeadressen manglet i transporttilkoblingen
* Rettet en feil i utgående SOCKS5-tilkoblinger med fullstendig kvalifiserte domenenavn
* Rettet en feil ved lesing av kildeadressen fra grpc-go

#### 1.1-beta7

* Lagt til støtte for V2Ray-multipleksing og XUDP i VMess-inbound
* Lagt til støtte for XUDP i VMess-outbound
* Deaktivert DF som standard i direct-outbound
* Rettet feil i 1.1-beta6

#### 1.1-beta6

* Lagt til [URLTest-outbound](/configuration/outbound/urltest/)
* Rettet feil i 1.1-beta5

#### 1.1-beta5

* Kommandoen version viser nå tagger
* Omdirigerer velkomstsiden til Clash til det eksterne brukergrensesnittet
* Flyttet ShadowsocksR-implementasjonen til Clash
* Gjort gVisor valgfritt **1**
* Omstrukturert DNS-håndteringen for å bruke miekg/dns
* Omstrukturert styringen av adressebinding
* Rettet en kompileringsfeil med go1.18
* Rettet en feil i store-selected i Clash
* Rettet en feil ved lukking av gRPC-tilkoblinger
* Rettet logikken for matching av portregler
* Rettet proxytypen i Clash API

*1*:

Byggetaggen `no_gvisor` er erstattet av `with_gvisor`.

Standard TUN-stakk er endret til «system».

#### 1.0.4

* Rettet en feil ved lukking av gRPC-tilkoblinger
* Rettet logikken for matching av portregler
* Rettet proxytypen i Clash API

#### 1.1-beta4

* Bygd inn [Shadowsocks-programtilleggene](/configuration/outbound/shadowsocks#plugin) simple-obfs og v2ray-plugin
* Lagt til [ShadowsocksR-outbound](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Lagt til [VLESS-outbound og XUDP](/configuration/outbound/vless/)
* Venter ikke lenger på svar på TCP-håndtrykket i Hysteria
* Rettet en feil i SOCKS4-klienten
* Rettet en feil i Hysteria-inbound
* Rettet en feil ved samtidig skriving

#### 1.0.3

* Rettet en feil i SOCKS4-klienten
* Rettet en feil i Hysteria-inbound
* Rettet en feil ved samtidig skriving

#### 1.1-beta3

* Rettet en feil ved bruk av en egendefinert TLS-klient i HTTP/2-klienten
* Rettet feil i 1.1-beta2

#### 1.1-beta2

* Lagt til støtte for Clash-modus og varig lagring av innstillinger **1**
* Lagt til støtte for TLS ECH og uTLS i alternativene for utgående TLS **2**
* Rettet en feil i SOCKS4-forespørsler
* Rettet håndteringen av tomme DNS-resultater

*1*:

Du kan nå bytte modus via Clash API og bruke `store-selected`. Se [Eksperimentelt](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) er en TLS-utvidelse som lar klienten kryptere den første delen av ClientHello-meldingen. Se [TLS#ECH](/configuration/shared/tls/#ech-felt-ech-fields).

uTLS er en forgrening av «crypto/tls» som motvirker identifisering via ClientHello-fingeravtrykk. Se [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Rettet en feil i SOCKS4-forespørsler
* Rettet håndteringen av tomme DNS-resultater

#### 1.1-beta1

* Lagt til støtte for bruk med VpnService på Android **1**
* Lagt til støtte for TUN i WireGuard-outbound **2**
* Lagt til TUN-stakken «system» **3**
* Lagt til et kommentarfilter for konfigurasjonen **4**
* Lagt til et alternativ for å gjøre Proxy Protocol-hodet valgfritt
* Lagt til støtte for å lukke én retning av en tilkobling i smux
* Aktivert DF for UDP som standard **5**
* Satt standard MTU for TUN til 9000
* Oppdatert gVisor til 20220905.0

*1*:

I tidligere versjoner fungerte ikke VPN på Android når TUN var aktivert.

Både TUN over VPN og VPN over TUN støttes nå. Se [TUN-inbound](/configuration/inbound/tun#auto_route).

*2*:

I tidligere utgivelser brukte WireGuard-outbound det virtuelle gVisor-grensesnittet, som hadde lavere ytelse.

Med automatisk støtte for systemgrensesnitt oppnår den samme ytelse som wireguard-go.

*3*:

Den er uavhengig av gVisor og gir i enkelte tilfeller bedre ytelse.

Kompatibiliteten er mer begrenset, og i enkelte miljøer kan den være utilgjengelig.

*4*:

JSON-konfigurasjonsfiler med kommentarer støttes nå.

*5*:

Fragmentering av UDP-pakker blokkeres nå som standard.

Blant annet shadowsocks-libev, shadowsocks-rust og quic-go deaktiverer segmentering som standard.

Se [Dial-felt](/configuration/shared/dial#udp_fragment) og [Listen-felt](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Rettet matching av 4in6-adresser i ip_cidr
* Rettet en formateringsfeil for loggnivået i Clash API
* Rettet en feil der Clash API viste ukjent proxytype

#### 1.0

* Rettet en feil ved ny tilkobling i WireGuard
* Rettet en feil i Naive-inbound
* Rettet feilmeldingen for ugyldig JSON-format
* Rettet håndteringen av avslutningssignalet i VMess
* Rettet en strømfeil i Hysteria
* Rettet en feil ved lukking av lytteren når proxyproto mislyktes

#### 1.0-rc1

* Rettet skriving av tidsstempler i loggen
* Rettet en feil ved skriving av null
* Rettet en feil ved parallell tilkobling i direct-outbound
* Rettet en feil ved skriving av UDP-pakker i Trojan
* Rettet en feil i DNS-rutingen
* Lagt til støtte for attributter i Geosite
* Oppdatert dokumentasjonen for [Dial-felt](/configuration/shared/dial/)

#### 1.0-beta3

* Lagt til støtte for [kjedede inbounds](/configuration/shared/listen#detour)
* Lagt til regelelementet process_path
* Lagt til støtte for omdirigering på macOS
* Lagt til [innkommende ShadowTLS](/configuration/inbound/shadowtls/), [utgående ShadowTLS](/configuration/outbound/shadowtls/) og [eksempler](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Rettet søk etter Android-pakker for andre brukere enn eieren
* Rettet typevilkåret for socksaddr
* Rettet øktstatusen i smux
* Omstrukturert dokumentasjonen for inbounds og outbounds
* Mindre rettelser

#### 1.0-beta2

* Lagt til alternativet strict_route for [TUN-inbound](/configuration/inbound/tun#strict_route)
* Lagt til støtte for packetaddr i [VMess-outbound](/configuration/outbound/vmess/#packet_encoding)
* Lagt til en alternativ gRPC-implementering med bedre ytelse
* Lagt til en [Docker-avbildning](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Rettet en feil ved overstyring av mål etter protokollgjenkjenning

#### 1.0-beta1

* Første utgivelse

##### 2022/08/26

* Rettet en feil i IPv6-rutingen på Linux
* Rettet en feil ved lesing av DNS-meldinger

##### 2022/08/25

* VMess bruker nå zero i stedet for auto når TLS er aktivert
* Lagt til en reserveløsning for ALPN i Trojan
* Forbedret regelen ip_cidr
* Rettet formateringen av bind_address
* Rettet en feil ved håndtering av komprimerte svar i HTTP-proxyen
* Rettet en feil ved ruting av tilkoblinger

##### 2022/08/24

* Rettet en feil i utfyllingen i Naive
* Rettet søkestien på Unix
* Rettet en feil ved lukking av tilkoblinger uten dupleks
* Lagt til støtte for ACME EAB
* Rettet for tidlig lukking på Windows og lagt til håndtering av alle feil
* Første oversettelse av dokumentasjonen til forenklet kinesisk (zh-CN)

##### 2022/08/23

* Lagt til støtte for [V2Ray-transport](/configuration/shared/v2ray-transport/) i VMess og Trojan
* Naive-inbound tillater nå ukrypterte HTTP-forespørsler og kan dermed brukes med nginx
* Lagt til støtte for Proxy Protocol
* Frigjør minne etter oppstart
* Tolker X-Forward-For i HTTP-forespørsler
* Håndterer signalet SIGHUP

##### 2022/08/22

* Lagt til en egen strategiinnstilling for hver [DNS-server](/configuration/dns/server/)
* Lagt til bindingsadresse i outbound-alternativene

##### 2022/08/21

* Lagt til [Tor-outbound](/configuration/outbound/tor/)
* Lagt til [SSH-outbound](/configuration/outbound/ssh/)

##### 2022/08/20

* Forsøker å hente ut IP-adresser som er angitt som domenenavn i socksaddr
* Rettet en feil ved lesing av pakker på Android 12
* Rettet en rutingsfeil på enkelte Android-enheter
* Forbedret prosessoppslag på Linux
* Rettet skriving av autentiseringsforespørsler med brukernavn og passord i SOCKS5
* Binder ikke lenger tilkoblinger med private måladresser til et grensesnitt
* Lagt til en [reserveløsning for Trojan-tilkoblinger](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Lagt til [innkommende Hysteria](/configuration/inbound/hysteria/) og [utgående Hysteria](/configuration/outbound/hysteria/)
* Lagt til en [ACME-utsteder av TLS-sertifikater](/configuration/shared/tls/)
* Konfigurasjonen kan nå leses fra standard inndata (-c stdin)
* Oppdatert gVisor til 20220815.0

##### 2022/08/18

* Rettet en feil ved prosessoppslag med lwIP-stakken
* Rettet et krasj på Shadowsocks-serveren
* Rettet et krasj i TUN på Darwin
* Rettet en feil ved skriving av loggen til fil

##### 2022/08/17

* Forbedret asynkrone DNS-transporter

##### 2022/08/16

* Lagt til regelelementet ip_version for rutings- og DNS-regler
* Lagt til en [WireGuard](/configuration/outbound/wireguard/)-outbound

##### 2022/08/15

* Lagt til støtte for regler basert på UID, Android-bruker og pakke ved ruting med [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Rettet en feil ved samtidig skriving i DNS

##### 2022/08/12

* Ytelsesforbedringer
* Lagt til et UoT-alternativ for [SOCKS](/configuration/outbound/socks/)-outbound

##### 2022/08/11

* Lagt til et UoT-alternativ for [Shadowsocks](/configuration/outbound/shadowsocks/)-outbound og støtte for UoT i alle inbounds

##### 2022/08/10

* Lagt til en [Naive](/configuration/inbound/naive/)-inbound med full funksjonalitet
* iKirby rettet en feil i alternativet for standard DNS-server [#9]

##### 2022/08/09

Det finnes ingen tidligere endringslogg.

[#9]: https://github.com/SagerNet/sing-box/pull/9
