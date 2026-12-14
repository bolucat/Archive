---
title: Ændringslog
---

#### 1.15.0-beta.1

* Tilføjet understøttelse af IKEv2-klienter og -servere **1**
* Forbedret MASQUE-klientens kompatibilitet med andre implementeringer **2**
* Fejlrettelser og forbedringer

**1**:

De nye slutpunkter [IKEv2-klient](/configuration/endpoint/ikev2-client/) og [IKEv2-server](/configuration/endpoint/ikev2-server/) understøtter VPN via IKEv2/IPsec. Den nye [IKEv2-DNS-server](/configuration/dns/server/ikev2/) bruger de DNS-indstillinger, som VPN-serveren angiver.

**2**:

[MASQUE-klienten](/configuration/endpoint/masque-client/) understøtter nu statiske tunneladresser og nye protokolindstillinger, så den kan bruges med flere servere.

#### 1.15.0-alpha.18

* Tilføjet mulighed for at godkende Tailscale-slutpunktet igen **1**
* Fejlrettelser og forbedringer

**1**:

Du kan nu godkende et [Tailscale](/configuration/endpoint/tailscale/)-slutpunkt igen uden at logge ud. Det kan du gøre via de grafiske klienter, Dashboard eller `sing-box api tailscale reauthenticate`.

#### 1.14.9

* iOS/tvOS – `tun.loopback_address` afvises nu i App Store-versioner
* Fejlrettelser og forbedringer

#### 1.15.0-alpha.17

* Opdateret tailscale til v1.106.3
* Fejlrettelser og forbedringer

#### 1.14.8

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.16

* Fejlrettelser og forbedringer

#### 1.14.7

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.15

* Fejlrettelser og forbedringer

#### 1.14.6

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.14

* Fjernet understøttelsen af go1.25 **1**
* Rettet en konflikt mellem Linux-pakkerne til skrivebordsklienten og kommandolinjeklienten **2**
* Opdateret quic-go til v0.66.0
* Opdateret tailscale til v1.106.1
* Fejlrettelser og forbedringer

**1**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.15.0 mindst Go 1.26.11.

**2**:

[Linux-skrivebordsklientens](/clients/desktop/) pakke (`SFL`) har skiftet navn fra `sing-box` til `sfl` og installerer ikke længere `/usr/bin/sing-box`. Hvis du allerede bruger SFL, skal du fjerne den gamle `sing-box`-pakke én gang, før du installerer den nye pakke. Baggrundstjenestens data i `/var/lib/sing-box-daemon` bevares.

#### 1.14.5

* Opdateret NaiveProxy til 154.0.8037.49-2
* Rettet en konflikt mellem Linux-pakkerne til skrivebordsklienten og kommandolinjeklienten **1**
* Fejlrettelser og forbedringer

**1**:

[Linux-skrivebordsklientens](/clients/desktop/) pakke (`SFL`) har skiftet navn fra `sing-box` til `sfl` og installerer ikke længere `/usr/bin/sing-box`. Hvis du allerede bruger SFL, skal du fjerne den gamle `sing-box`-pakke én gang, før du installerer den nye pakke. Baggrundstjenestens data i `/var/lib/sing-box-daemon` bevares.

#### 1.15.0-alpha.13

* Fejlrettelser og forbedringer

#### 1.14.4

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.12

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.11

* Fejlrettelser og forbedringer

#### 1.14.3

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.10

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.9

* Opdateret NaiveProxy til 154.0.8037.49-2
* Fejlrettelser og forbedringer

#### 1.15.0-alpha.8

* Tilføjet regelelementerne `dns_server_address` og `dns_search_domain` **1**
* Fejlrettelser og forbedringer

**1**:

Match de serveradresser og søgedomæner, som DNS-servere får fra systemet, DHCP eller VPN.

Se [Routingregel](/configuration/route/rule/#dns_server_address) og [DNS-regel](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.7

* Tilføjet understøttelse af MASQUE-klienter og -servere **1**
* Tilføjet understøttelse af HTTP/2, HTTP/3 og UDP i HTTP-proxyen **2**
* Tilføjet mulighed for at fastlåse hele certifikatet i TLS **3**
* Fejlrettelser og forbedringer

**1**:

De nye slutpunkter [MASQUE-klient](/configuration/endpoint/masque-client/) og [MASQUE-server](/configuration/endpoint/masque-server/) gør det muligt at videresende IP-trafik via HTTP (CONNECT-IP). De understøtter HTTP/1.1, HTTP/2 og HTTP/3, adressetildeling og annoncering af ruter. De kan bruge den interne netværksstak eller en TUN-grænseflade på systemet.

**2**:

Implementeringen af HTTP-proxyen er skrevet om. Indgående og udgående HTTP-forbindelser understøtter nu HTTP/2, HTTP/3 og videresendelse af UDP-trafik via CONNECT-UDP.

Udgående HTTP-forbindelser bruger nu HTTP/2 som standard og skifter automatisk til HTTP/1.1, hvis det er nødvendigt. Konfigurationer med `path` eller headeren `Host` bruger fortsat HTTP/1.1. Du kan aktivere HTTP/3 med indstillingen `version`.

Betegnelsen “MASQUE VPN” henviser normalt til CONNECT-IP. Kombinationen af CONNECT og CONNECT-UDP er en udvidelse af HTTP-proxyfunktionen. IETF bruger [MASQUE](https://datatracker.ietf.org/wg/masque/about/) som fællesbetegnelse for CONNECT-UDP og CONNECT-IP. Den traditionelle CONNECT-metode til videresendelse af TCP-trafik er ikke i sig selv en MASQUE-protokol.

Se [Indgående HTTP](/configuration/inbound/http/) og [Udgående HTTP](/configuration/outbound/http/).

**3**:

Med de nye TLS-indstillinger `certificate_sha256` og `client_certificate_sha256` kan du fastlåse SHA-256-hashværdien for hele certifikatet som supplement til de eksisterende indstillinger for fastlåsning af offentlige nøgler.

Se [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.5

* Tilføjet understøttelse af Tailcat **1**
* Fejlrettelser og forbedringer

**1**:

[Tailcat](https://github.com/tailscale/tailcat) består af Tailscales dataplan uden kontrolplanet. Det bruger punkt til punkt-tunneler med WireGuard, der etableres via DERP og understøtter NAT-traversering.

Se [Indgående Tailcat](/configuration/inbound/tailcat/) og [Udgående Tailcat](/configuration/outbound/tailcat/).

DERP-tjenesten kan verificere Tailcat-klienter med de nye indstillinger `verify_client_inbound` og `verify_client_key`. Se [DERP-tjeneste](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Fejlrettelser og forbedringer

#### 1.14.1

* Fejlrettelser og forbedringer

#### 1.15.0-alpha.3

* Forbedret TUN-ydeevnen markant med en ny TCP/IP-stak **1**
* Fejlrettelser og forbedringer

**1**:

Fra og med 1.15.0 bruger sing-tun sin egen TCP/IP-stak. Den giver markant højere maksimal ydeevne, bedre energieffektivitet og lavere hukommelsesforbrug end alle tidligere implementeringer. Fjern indstillingen `stack` for at bruge den.

Indstillingen `stack` er forældet og fjernes i sing-box 1.17.0. Se [Migrering](/migration/#migrer-tun-stak-migrate-tun-stack).

#### 1.15.0-alpha.1

* Implementeret fuld understøttelse af `auto_redirect` på Android **1**
* Tilføjet indstillingen `on_demand` for slutpunkter **2**
* Tilføjet buffering af skrivninger til cachefilen **3**
* Fejlrettelser og forbedringer

**1**:

Android understøtter nu `auto_redirect` fuldt ud via den grafiske klients root-tjeneste eller en shell med root-rettigheder.

Se [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Gør det muligt at afbryde forbindelsen til slutpunktet efter behov.

Se [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN-klient](/configuration/endpoint/openvpn-client/#on_demand) og [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Se [Cachefil](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Vigtige ændringer siden 1.13

* Klienterne til iOS og tvOS er tilbage i [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Tilføjet understøttelse af OpenVPN-klienter og -servere **2**
* Tilføjet understøttelse af OpenConnect-klienter **3**
* Tilføjet understøttelse af Snell-protokollen **4**
* Tilføjet understøttelse af videresendelse på lag 3 og en udgående broforbindelse **5**
* Tilføjet understøttelse af netværksnavneområder **6**
* Introduceret sing-box API-tjenesten, Dashboard og fjernstyring **7**
* Tilføjet kommandoen `api` **8**
* Tilføjet USB/IP-tjenester **9**
* Tilføjet Hysteria Realm-tjenesten og understøttelse af NAT-traversering i Hysteria2 **10**
* Tilføjet efterligning af Chromes QUIC-fingeraftryk, BBR-profil, tilfældige intervaller mellem portskift og gecko-sløring i Hysteria2 **11**
* Tilføjet DNS-regelhandlingen `evaluate`, felter til svarmatchning og parallel evaluering af DNS-svar **12**
* `ip_version` og `query_type` træder nu også i kraft ved interne DNS-opslag **13**
* Præciseret, hvordan regelsæt matches i hidtil udefinerede tilfælde **14**
* Tilføjet optimistisk DNS-cache **15**
* Tilføjet indstillinger for timeout ved DNS-forespørgsler **16**
* Tilføjet en mDNS-server og DNS-regelelementet `preferred_by` **17**
* Tilføjet regelelementerne `source_mac_address` og `source_hostname` **18**
* Gjort DNS-tilstanden for TUN konfigurerbar og aktiveret omdirigering af grænsefladens DNS-trafik som standard **19**
* Tilføjet nye indstillinger for UDP-NAT **20**
* Tilføjet understøttelse af `sniff` ved præmatch **21**
* Ensrettet HTTP-klienten **22**
* Ensrettet parametrene for HTTP/2 og QUIC **23**
* Flyttet ACME-understøttelsen til systemet med certifikatudbydere **24**
* Tilføjet Cloudflare Origin CA og Tailscale som certifikatudbydere **25**
* Tilføjet TLS-spoofing **26**
* Tilføjet TLS-motorer til Windows og Apple-platforme samt en HTTP-motor til Apple-platforme **27**
* Tilføjet en Tailscale SSH-server og understøttelse af Taildrop **28**
* Tilføjet understøttelse af JSON Schema **29**
* Tilføjet understøttelse af flere tags og `initial_path` i regelsæt **30**
* Tilføjet regelelementet `package_name_regex` i routing-, DNS- og headless-regler
* Tilføjet DNS-regelelementerne `query_client_subnet` og `query_dnssec` samt indstillingen `remove_client_subnet` for DNS-regelhandlinger
* Tilføjet valg af krypteringsmetode, MAC-algoritme og nøgleudvekslingsalgoritme for udgående SSH-forbindelser
* Tilføjet indgående cloudflared-forbindelser
* Tilføjet TUN-indstillingerne `include_mac_address` og `exclude_mac_address`
* Tilføjet TLS-indstillingen `handshake_timeout`
* Tilføjet indstillingerne `listen_port` og `accept_search_domain` for Tailscale
* Kommentarer bevares nu ved formatering
* Fjernet [forældede funktioner](/deprecated/) som aftalt
* Introduceret [sing-box for Desktop](/clients/desktop/) til Windows og Linux **31**
* Tilføjet en udgave til iOS-enheder med jailbreak **32**
* Apple, Android og computer – Tilføjet autofuldførelse i JSON-editoren, en rapport om strømforbrug og kryptering ved eksport af rapporter samt forbedret opdateringsfunktionen
* Tilføjet udgivelseskanalerne beta, testing og oldstable for Linux-pakker og Docker **33**
* Fjernet understøttelsen af go1.24 **34**
* Opdateret quic-go til v0.61.0
* Opdateret gVisor til 20260727.0
* Opdateret Tailscale til v1.102.1
* Opdateret uTLS til v1.8.7
* Opdateret NaiveProxy til v150.0.7871.63-2

**1**:

Klienterne til Apple-platforme er flyttet til en ny Apple-udviklerkonto. Klienterne til iOS og tvOS er igen tilgængelige i App Store under navnet sing-box MT. Hvis du bruger den tidligere App Store-version (sing-box VT), skal du installere den nye app.

På grund af begrænsninger i appens rettigheder er SFM ikke længere tilgængelig i App Store til macOS. Brug i stedet [den selvstændige version](/clients/apple/#download-selvstændig-version-til-macos-download-macos-standalone-version). Profiler og indstillinger fra den tidligere app overføres ikke. Se [Migrering](/migration/#migrer-data-for-den-selvstændige-macos-klient-migrate-the-macos-standalone-client-data).

**2**:

De nye slutpunkter [OpenVPN-klient](/configuration/endpoint/openvpn-client/) og [OpenVPN-server](/configuration/endpoint/openvpn-server/) er kompatible med almindelige OpenVPN-klienter og -servere. De understøtter bl.a. statiske nøgler, ældre krypterings- og hashalgoritmer, OpenVPN-kompatible certifikatkontroller og indstillinger for tunneladressering, MSS-beregning, replay-vinduer, timere og genforhandling af TLS. Den nye [OpenVPN-DNS-server](/configuration/dns/server/openvpn/) bruger de DNS-indstillinger, som OpenVPN-serverne sender. Interaktiv klientgodkendelse er tilgængelig via de grafiske sing-box-klienter og [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Det nye slutpunkt [OpenConnect-klient](/configuration/endpoint/openconnect/) understøtter VPN-servere fra Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure og Juniper Network Connect. Det understøtter også fælleslogin (SSO) til AnyConnect, eksisterende godkendelsessessioner, OIDC-godkendelse med Bearer-tokens, AnyConnect-komprimering og Fortinets værtskontrol via [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Den nye [OpenConnect-DNS-server](/configuration/dns/server/openconnect/) bruger de navneservere, der anvises til opdelt DNS. Interaktiv godkendelse er tilgængelig via de grafiske sing-box-klienter og [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge mener, at [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) kan holdes skjult ved at holde kildekoden lukket og begrænse udbredelsen, men i 2026 er det allerede umuligt. Snell har stadig fordele, som andre protokoller med tilfældig trafik mangler, bl.a. multipleksing med fuld TCP-semantik og varierede trafikmønstre. Derfor har vi [implementeret Snell i Go](https://github.com/SagerNet/sing-snell) i stedet for at opfinde den dybe tallerken. Implementeringen har alle funktioner undtagen QUIC-proxyen fra v5, følger den officielle implementerings adfærd så tæt som muligt og er mindst lige så hurtig.

Se [Indgående Snell](/configuration/inbound/snell/) og [Udgående Snell](/configuration/outbound/snell/).

**5**:

Vi har bygget videre på understøttelsen af ICMP-proxyer fra sing-box 1.13.0. TCP- og UDP-trafik fra indgående L3-forbindelser (TUN, WireGuard og Tailscale) kan nu videresendes direkte til WireGuard- og Tailscale-slutpunkter på lag 3 uden oversættelse til lag 4.

Den nye udgående forbindelse [`bridge`](/configuration/outbound/bridge/) svarer til `direct` på lag 3. Den videresender L3-trafik (TCP, UDP og ICMP) fra en TUN-grænseflade eller andre L3-slutpunkter direkte ud gennem en netværksgrænseflade. Den kræver udvidede rettigheder og understøttes på Linux, macOS, Windows (via WinDivert), Android med root-adgang og iOS med jailbreak. Den fungerer også med routingregelelementet [`preferred_by`](/configuration/route/rule/#preferred_by).

Se [Præmatch](/configuration/shared/pre-match/).

**6**:

Den nye indstilling [`network_namespaces`](/configuration/network-namespace/) definerer Linux-netværksnavneområder for indgående og udgående forbindelser. Du kan henvise til dem med tags i det nye TUN-felt [`netns`](/configuration/inbound/tun/#netns) og i de eksisterende `netns`-felter under [Lytning](/configuration/shared/listen/#netns) og [Opkald](/configuration/shared/dial/#netns).

Typen [`unshare`](/configuration/network-namespace/unshare/) opretter navneområdet ved start uden at kræve root-rettigheder. Dermed kan sing-box køre uden root-rettigheder og stille en TUN-grænseflade (inklusive `auto_route` og `auto_redirect`) til rådighed i et navneområde, som du kan tilgå med `nsenter`.

**7**:

Den nye [sing-box API-tjeneste](/configuration/service/api/) er en gRPC-server til overvågning og styring af den kørende sing-box-instans. Den stiller samme grænseflade til rådighed, som de grafiske klienter bruger lokalt. Den giver adgang til tjenestestatus, logge, grupper af udgående forbindelser (valg og URL-test), Clash-tilstand, forbindelsessporing og værktøjer som test af netværkskvalitet, STUN-test og Tailscale-handlinger. Med indstillingen [`dashboard`](/configuration/service/api/#dashboard) kan den også hente, opdatere og udstille [sing-box-dashboard](/configuration/service/api/#dashboard) direkte på den adresse, den lytter på.

De grafiske klienter kan fjernstyre sing-box-instanser, der kører API-tjenesten. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) er en ny webklient til API-tjenesten, der giver stort set samme oplevelse som de grafiske klienter. Der findes en offentlig instans på <http://sing-box-dashboard.sagernet.org> (genvej via dash.sing-box.app).

**8**:

Den nye kommando `sing-box api` er en kommandolinjeklient til [API-tjenesten](/configuration/service/api/) med de samme funktioner som de grafiske klienter og Dashboard.

**9**:

De nye tjenester [USB/IP-server](/configuration/service/usbip-server/) og [USB/IP-klient](/configuration/service/usbip-client/) eksporterer og importerer USB-enheder via [USB/IP](https://usbip.sourceforge.net/)-protokollen. De bygger på [sing-usbip](https://github.com/SagerNet/sing-usbip), der understøtter tilslutning og frakobling under drift og bevarer kompatibiliteten med standarden for USB/IP. Eksport af lokale enheder valgt i konfigurationen (`provider: default`) sker via kommandolinjen på Linux, Windows og macOS og kræver udvidede rettigheder. På macOS kræves desuden en version bygget med CGO, og System Integrity Protection skal være slået fra. Med `provider: dynamic` stiller de grafiske klienter eller [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) i stedet enhederne til rådighed via API-tjenesten under drift.

**10**:

Den nye [Hysteria Realm-tjeneste](/configuration/service/hysteria-realm/) formidler kontakt mellem klienter og servere ved NAT-traversering i Hysteria2. Hysteria2-servere bag NAT registrerer sig hos tjenesten via det nye indgående felt [`realm`](/configuration/inbound/hysteria2/#realm), og klienter opretter forbindelse til dem gennem tjenesten via det nye udgående felt [`realm`](/configuration/outbound/hysteria2/#realm). [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) begrænser forbindelser til tjenesten til én IP-version, og [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) opretholder en UDP-porttilknytning på den lokale gateway via UPnP eller NAT-PMP.

**11**:

Hysteria2-klientforbindelser efterligner nu som standard Chromes QUIC-håndtryk, så det bliver sværere at identificere trafikken ud fra håndtrykkets fingeraftryk. Da Chrome ikke angiver, at det understøtter Ed25519, mislykkes håndtrykket med servere, der bruger Ed25519-certifikater. Se [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Der er også tilføjet [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) og en ny metode til sløring af QUIC-trafik, `gecko`, som supplerer `salamander` og har indstillingerne [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) og [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Felterne til svarmatchning ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) og [`response_extra`](/configuration/dns/rule/#response_extra)) matcher det evaluerede DNS-svar. Det nye felt [`match_response`](/configuration/dns/rule/#match_response) styrer, om de anvendes, og en forudgående DNS-regelhandling af typen [`evaluate`](/configuration/dns/rule_action/#evaluate) udfylder dem. En [`respond`](/configuration/dns/rule_action/#respond)-handling kan også returnere det evaluerede svar direkte.

`evaluate` kan tildele hvert svar et `tag`, så flere evaluerede svar kan gemmes samtidig og vælges med `match_response`-regler med tags. Med det nye felt [`race`](/configuration/dns/rule_action/#race) kan regler, der afhænger af svar, konkurrere parallelt. Den første regel, der matcher, træder i kraft, og de resterende forespørgsler annulleres. Indstillingen `speculative` kan starte `evaluate`- og `route`-forespørgsler, mens de konkurrerende regler stadig afventer svar.

De ældre felter til adressefiltrering i DNS-regler (`ip_cidr` og `ip_is_private` uden `match_response`), den ældre indstilling `strategy` for DNS-regelhandlinger og det ældre DNS-regelelement `rule_set_ip_cidr_accept_empty` er dermed forældede. Alle tre fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-adressefilterfelter-til-svarmatchning-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` og `query_type` i DNS-regler samt `query_type` i de regelsæt, der henvises til, anvendes nu ved hver evaluering af DNS-regler. Det gælder også interne domæneopslag uden en bestemt DNS-server som mål (f.eks. routingregelhandlingen `resolve` uden angivelse af `server`). Disse felter kan ikke længere kombineres med de ældre DNS-felter, der er markeret som forældede i **12**, i samme DNS-konfiguration. Sådanne konfigurationer afvises ved start. Se [Migrering](/migration/#adfærdsændringer-for-ip_version-og-query_type-i-dns-regler-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Matchning af regelsæt er altid blevet beskrevet som en sammenlægning, hvor felterne fra regelsættets regler betragtes som en del af den regel, der henviser til sættet. Det giver dog kun umiddelbart mening, når regelsættet indeholder en enkelt `default`-regel uden `invert`. Sammenlægning bruges nu kun i dette tilfælde. Alle andre regelsæt, der henvises til, behandles som et `other field`, der matcher, hvis en af reglerne i sættet matcher alene. Den tidligere adfærd i de rettede tilfælde var reelt udefineret, ulogisk og svær at forstå. Derfor anser vi ændringen for bagudkompatibel, medmindre en konfiguration virkede, uden at ophavsmanden vidste hvorfor.

**15**:

Optimistisk DNS-cache returnerer straks et udløbet svar fra cachen og opdaterer det i baggrunden. Det forkorter de længste svartider ved gentagne forespørgsler. Aktivér funktionen med [`optimistic`](/configuration/dns/#optimistic) i DNS-indstillingerne. Med den nye cachefilindstilling [`store_dns`](/configuration/experimental/cache-file/#store_dns) kan du bevare cachen på tværs af genstarter. Feltet [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) kan også angives for den enkelte forespørgsel i DNS-regelhandlinger og routingregelhandlingen `resolve`.

DNS-indstillingen `independent_cache` og cachefilindstillingen `store_rdrc` (erstattet af `store_dns`) er dermed forældede. Begge fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-uafhængig-dns-cache-migrate-independent-dns-cache).

**16**:

Tilføjet [`dns.timeout`](/configuration/dns/#timeout), som kan tilsidesættes for den enkelte forespørgsel via en [DNS-regelhandling](/configuration/dns/rule_action/#timeout) eller [routingregelhandlingen `resolve`](/configuration/route/rule_action/#timeout), samt feltet `timeout` i [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Den nye [mDNS-server](/configuration/dns/server/mdns/) sender forespørgsler via multicast på lokalnetværket. Den [lokale DNS-server](/configuration/dns/server/local/), der bruges som standard, håndterer også opslag i `*.local.` og omvendte opslag for linklokale IPv4- og IPv6-adresser. Med den nye indstilling [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) kan den besvare forespørgsler om værtsnavne uden punktummer via [naboopslag](/configuration/shared/neighbor/).

Det nye DNS-regelelement [`preferred_by`](/configuration/dns/rule/#preferred_by) matcher de domæner, som de angivne DNS-servere betragter som deres foretrukne navne. De understøttede servertyper er `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` og `resolved`.

**18**:

Nye regelelementer til matchning af enheder på lokalnetværket efter MAC-adresse og værtsnavn via [naboopslag](/configuration/shared/neighbor/). Understøttes på Linux og macOS samt i de grafiske klienter på Android og macOS.

Se [Routingregel](/configuration/route/rule/#source_mac_address) og [DNS-regel](/configuration/dns/rule/#source_mac_address).

**19**:

Tilføjet [`dns_mode`](/configuration/inbound/tun/#dns_mode) og [`dns_address`](/configuration/inbound/tun/#dns_address) for indgående TUN-forbindelser. Standardtilstanden `hijack` konfigurerer nu DNS for grænsefladen via platformens egne funktioner (`systemd-resolved` på Linux og DNS pr. grænseflade på Windows og Apple-platforme). Den opsætter også omdirigering af DNS-trafik på systemniveau med en `iproute2`-regel på Linux, DNAT via nftables, når `auto_redirect` er aktiveret, og WFP-filtre på Windows, når `strict_route` er aktiveret.

**20**:

De nye [UDP-NAT](/configuration/shared/udp-nat/)-felter [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) og [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) styrer NAT-adressetilknytning, filtrering og det maksimale antal UDP-NAT-sessioner for indgående TUN- og TProxy-forbindelser og WireGuard-slutpunktet.

**21**:

Handlingen `sniff` fungerer nu ved præmatch af UDP-forbindelser.

Se [Præmatch](/configuration/shared/pre-match/#sniff).

**22**:

Den nye indstilling [`http_clients`](/configuration/shared/http-client/) på øverste niveau definerer HTTP-klienter, der kan genbruges (motor, version, dialer, TLS og parametre for HTTP/2 og QUIC). Komponenter, der sender udgående HTTP-anmodninger, herunder eksterne regelsæt, certifikatudbyderne ACME og Cloudflare Origin CA samt `verify_client_url` i DERP, accepterer nu et indlejret HTTP-klientobjekt eller tagget for en post i `http_clients`. Det erstatter de felter til opkald og TLS, der tidligere var indlejret i hver komponent.

[`route.default_http_client`](/configuration/route/#default_http_client) vælger standardklienten til eksterne regelsæt. Den hidtidige løsning, hvor standardforbindelsen til udgående trafik bruges, når `http_clients` er helt tom, er forældet og fjernes i sing-box 1.16.0 sammen med den ældre indstilling `download_detour` for eksterne regelsæt.

**23**:

Udgående QUIC-baserede forbindelser ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) og HTTP-klienter, der bruger HTTP/2 eller HTTP/3, deler nu parametrene for [HTTP/2](/configuration/shared/http2/) og [QUIC](/configuration/shared/quic/).

Felterne `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` og `disable_mtu_discovery` til finjustering af Hysteria v1 er dermed forældede. De fjernes i sing-box 1.16.0.

**24**:

De indlejrede ACME-indstillinger i TLS er forældede og erstattet af systemet med [certifikatudbydere](/configuration/shared/certificate-provider/), som det nye TLS-felt [`certificate_provider`](/configuration/shared/tls/#certificate_provider) henviser til. [ACME](/configuration/shared/certificate-provider/acme/)-udbyderen har fået indstillingerne `account_key`, `key_type`, `profile` (inklusive certifikater til IP-adresser) og `http_client`, og udbydere af [DNS-01-udfordringer](/configuration/shared/dns01_challenge/) har fået indstillingerne `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` og `override_domain`. Se [Migrering](/migration/#migrer-indlejret-acme-til-certifikatudbyder-migrate-inline-acme-to-certificate-provider).

**25**:

Se [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) og [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Tilføjet felterne [`spoof`](/configuration/shared/tls/#spoof) og [`spoof_method`](/configuration/shared/tls/#spoof_method) for udgående TLS og felterne [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) og [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) for routingregelhandlinger. Når funktionen er aktiveret, sendes en forfalsket ClientHello med et tilladt SNI før det egentlige håndtryk for at narre netværksudstyr, der filtrerer efter SNI. Det kræver `CAP_NET_RAW` og `CAP_NET_ADMIN` eller root-rettigheder på Linux og macOS samt administratorrettigheder på Windows (ARM64 understøttes ikke).

**27**:

Med den nye værdi `windows` for [`engine`](/configuration/shared/tls/#engine) i udgående TLS håndterer Schannel TLS-håndtrykket via SSPI på Windows build 17763 eller nyere.

Med den nye værdi `apple` for `engine` i udgående TLS håndteres TLS-håndtrykket af `Network.framework`. Med den nye værdi `apple` for [HTTP-klientens `engine`](/configuration/shared/http-client/#engine) håndteres HTTP-anmodninger af `NSURLSession`.

**28**:

Det nye felt [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) starter en Tailscale SSH-server på port 22 i tailnettet. Adgangen styres af SSH-adgangslisten i Tailscales administrationskonsol.

[Tailscale](/configuration/endpoint/tailscale/)-slutpunkter understøtter nu også [Taildrop](https://tailscale.com/kb/1106/taildrop). Modtagne filer gemmes i den mappe, der er angivet i [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Du kan sende og administrere filer via de grafiske klienter, Dashboard eller kommandoen `sing-box api`.

**29**:

sing-box har nu et [JSON Schema](/configuration/schema/) til konfigurationen, så kompatible editorer kan tilbyde autofuldførelse og validering. Med det nye felt `$schema` på øverste niveau kan du vælge det skema, der udgives sammen med dokumentationen. Den nye kommando `sing-box schema` genererer et skema, der passer til den aktuelle binærfil og de tags, den er bygget med.

**30**:

Feltet [`tag`](/configuration/rule-set/#tag) i et regelsæt accepterer nu en liste over tags, så du kan definere flere regelsæt med de samme øvrige indstillinger på én gang. Pladsholderen `{tag}` i `path` eller `url` erstattes med det enkelte tag. Den nye indstilling [`initial_path`](/configuration/rule-set/#initial_path) angiver startindholdet for eksterne regelsæt.

**31**:

Den nye klient [sing-box for Desktop](/clients/desktop/) giver samme oplevelse som de øvrige grafiske standardklienter til sing-box. Den fås til Windows 10 og nyere (x64 / x86 / arm64) og Linux (x64 / arm64 / armv7l) via [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Der er nu en ny version af iOS-klienten [sing-box for Apple](/clients/apple/) til enheder med jailbreak. Den fås som en `.deb`-pakke til iOS 15.0 og nyere med rootless jailbreak via [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). I modsætning til versionerne i App Store og TestFlight kan den køre en [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) på enheden og understøtter [procesmatchning](/configuration/route/rule/#process_name) i routing- og DNS-regler.

**33**:

Linux-pakker og Docker-images udgives nu via fire kanaler – `sing-box` / `latest` (stabil udgivelse), `sing-box-beta` / `latest-beta` (foreløbig udgave af den stabile version), `sing-box-testing` / `latest-testing` (testgrenen) og `sing-box-oldstable` / `latest-oldstable` (den tidligere stabile gren).

**34**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.14.0 mindst Go 1.25.

#### 1.14.0-rc.5

* Fejlrettelser og forbedringer

#### 1.13.21

* Fejlrettelser og forbedringer

#### 1.14.0-rc.4

* Fejlrettelser og forbedringer

#### 1.13.20

* Fejlrettelser og forbedringer

#### 1.14.0-rc.2

* Flyttet klienterne til Apple-platforme til en ny Apple-udviklerkonto **1**
* Fejlrettelser og forbedringer

**1**:

Profiler og indstillinger overføres ikke til den selvstændige macOS-klient. Se [Migrering](/migration/#migrer-data-for-den-selvstændige-macos-klient-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Fejlrettelser og forbedringer

#### 1.13.19

* Fejlrettelser og forbedringer

#### 1.14.0-beta.16

* Fejlrettelser og forbedringer

#### 1.14.0-beta.15

* Tilføjet kommandoen `api` **1**
* Tilføjet understøttelse af Taildrop **2**
* Tilføjet indstillingen `listen_port` for Tailscale-slutpunkter
* Fejlrettelser og forbedringer

**1**:

Den nye kommando `sing-box api` er en kommandolinjeklient til [API-tjenesten](/configuration/service/api/) med de samme funktioner som de grafiske klienter og Dashboard.

**2**:

[Tailscale](/configuration/endpoint/tailscale/)-slutpunkter understøtter nu [Taildrop](https://tailscale.com/kb/1106/taildrop), Tailscales funktion til fildeling. Modtagne filer gemmes i den mappe, der er angivet med den nye indstilling [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (som standard `Taildrop`). Du kan sende og administrere filer via de grafiske klienter, Dashboard eller den nye kommando `sing-box api`.

#### 1.14.0-beta.14

* Fejlrettelser og forbedringer

#### 1.13.18

* Opdateret naiveproxy til v150.0.7871.63-1
* Fejlrettelser og forbedringer

#### 1.14.0-beta.10

* Fejlrettelser og forbedringer

#### 1.14.0-beta.7

* Tilføjet efterligning af Chromes QUIC-fingeraftryk i Hysteria2 **1**
* Opdateret quic-go til v0.61.0
* Opdateret tailscale til v1.102.1
* Opdateret gvisor til 20260727.0
* Fejlrettelser og forbedringer

**1**:

Hysteria2-klientforbindelser efterligner nu som standard Chromes QUIC-håndtryk, så det bliver sværere at identificere trafikken ud fra håndtrykkets fingeraftryk. Da Chrome ikke angiver, at det understøtter Ed25519, mislykkes håndtrykket med servere, der bruger Ed25519-certifikater. Se [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Klientmetadata udelades nu som standard i AnyTLS-anmodninger **1**
* Opdateret naiveproxy til v150.0.7871.63-1
* Fejlrettelser og forbedringer

**1**:

Vi har opdaget, at AnyTLS-klienten sender metadata, som **open source-serveren ikke bruger**. Der er meldinger om, at leverandører bruger dem til at profilere og forskelsbehandle brugere. Vi lader nu feltet være tomt som standard, og du kan selv tilpasse det. Se [Klientmetadata for AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Klientmetadata udelades nu som standard i AnyTLS-anmodninger **1**
* Fejlrettelser og forbedringer

**1**:

Vi har opdaget, at AnyTLS-klienten sender metadata, som **open source-serveren ikke bruger**. Der er meldinger om, at leverandører bruger dem til at profilere og forskelsbehandle brugere. Vi lader nu feltet være tomt som standard, og du kan selv tilpasse det. Se [Klientmetadata for AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Fejlrettelser og forbedringer

#### 1.13.15

* Fejlrettelser og forbedringer

#### 1.14.0-beta.2

* Tilføjet understøttelse af [JSON Schema](/configuration/schema/) **1**
* Fejlrettelser og forbedringer

**1**:

sing-box har nu et JSON Schema til konfigurationen, så kompatible editorer kan tilbyde autofuldførelse og validering. Med det nye felt `$schema` på øverste niveau kan du vælge det skema, der udgives sammen med dokumentationen. Den nye kommando `sing-box schema` genererer et skema, der passer til den aktuelle binærfil og de tags, den er bygget med.

Vi har også forbedret JSON-editoren i de grafiske klienter på macOS, Android, Windows og Linux og tilføjet skemabaseret autofuldførelse.

#### 1.14.0-beta.1

* Præciseret, hvordan regelsæt matches i hidtil udefinerede tilfælde **1**
* Tilføjet understøttelse af parallel evaluering af DNS-svar **2**
* Fejlrettelser og forbedringer

**1**:

Matchning af regelsæt er altid blevet beskrevet som en sammenlægning, hvor felterne fra regelsættets regler betragtes som en del af den regel, der henviser til sættet. Det giver dog kun umiddelbart mening, når regelsættet indeholder en enkelt `default`-regel uden `invert`. Sammenlægning bruges nu kun i dette tilfælde. Alle andre regelsæt, der henvises til, behandles som et `other field`, der matcher, hvis en af reglerne i sættet matcher alene. Den tidligere adfærd i de rettede tilfælde var reelt udefineret, ulogisk og svær at forstå. Derfor anser vi ændringen for bagudkompatibel, medmindre en konfiguration virkede, uden at ophavsmanden vidste hvorfor.

**2**:

Handlingen [`evaluate`](/configuration/dns/rule_action/#evaluate) kan nu tildele hvert svar et `tag`, så flere evaluerede svar kan gemmes samtidig og vælges med [`match_response`](/configuration/dns/rule/#match_response)-regler med tags. Med det nye felt [`race`](/configuration/dns/rule_action/#race) kan regler, der afhænger af svar, konkurrere parallelt. Den første regel, der matcher, træder i kraft, og de resterende forespørgsler annulleres. Den nye indstilling `speculative` kan starte `evaluate`- og `route`-forespørgsler, mens de konkurrerende regler stadig afventer svar. Det reducerer svartiden, men kan medføre overflødige forespørgsler.

#### 1.14.0-alpha.50

* Forbedret kompatibiliteten med andre OpenVPN-implementeringer **1**
* Forbedret kompatibiliteten med andre OpenConnect-implementeringer **2**
* Tilføjet understøttelse af Fortinets værtskontrol **3**
* Fejlrettelser og forbedringer

**1**:

OpenVPN-klienten og -serveren fungerer nu med flere eksisterende installationer. De understøtter statiske nøgler, flere ældre krypterings- og hashalgoritmer samt OpenVPN-kompatible kontroller af certifikatformål, nøglebrug, udvidet nøglebrug og certifikatprofil. De understøtter også flere OpenVPN-indstillinger for tunneladressering, MSS-beregning, replay-vinduer, timere og genforhandling af TLS. Den nye [OpenVPN-DNS-server](/configuration/dns/server/openvpn/) kan bruge både nye og ældre DNS-indstillinger fra OpenVPN-servere, og sing-box-serveren kan sende begge former.

**2**:

OpenConnect-klienten understøtter nu eksisterende godkendelsessessioner, OIDC-godkendelse med Bearer-tokens, flere identitetsfelter for platforme og AnyConnect-mobilklienter, AnyConnect-komprimering samt indstillinger for MTU, DPD, tid til genoprettelse af forbindelsen, TCP-keepalive, TLS-tillid og fastlåsning af certifikater. Den nye [OpenConnect-DNS-server](/configuration/dns/server/openconnect/) kan bruge de anviste navneservere til opdelt DNS og, hvis funktionen er aktiveret, også de anviste generelle navneservere.

**3**:

Slutpunktet [OpenConnect-klient](/configuration/endpoint/openconnect/) kan nu indsende resultaterne af Fortinets værtskontrol via den nye indstilling [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Tilføjet understøttelse af fælleslogin (SSO) i AnyConnect **1**
* Tilføjet Linux-understøttelse i [skrivebordsklienten](/clients/desktop/) **2**
* Fejlrettelser og forbedringer

**1**:

Slutpunktet [OpenConnect-klient](/configuration/endpoint/openconnect/) understøtter nu fælleslogin (SSO) på Cisco AnyConnect-servere via de grafiske sing-box-klienter.

**2**:

Klienten [sing-box for Desktop](/clients/desktop/) fås nu til Linux (x64 / arm64 / armv7l) via [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Tilføjet understøttelse af OpenVPN-klienter og -servere **1**
* Tilføjet understøttelse af OpenConnect-klienter **2**
* Fejlrettelser og forbedringer

**1**:

De nye slutpunkter [OpenVPN-klient](/configuration/endpoint/openvpn-client/) og [OpenVPN-server](/configuration/endpoint/openvpn-server/) er kompatible med almindelige OpenVPN-klienter og -servere. Interaktiv klientgodkendelse er tilgængelig via de grafiske sing-box-klienter og [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Det nye slutpunkt [OpenConnect-klient](/configuration/endpoint/openconnect/) understøtter VPN-servere fra Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure og Juniper Network Connect. Interaktiv godkendelse er tilgængelig via de grafiske sing-box-klienter og [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Tilføjet understøttelse af flere tags i regelsæt **1**
* Tilføjet nye indstillinger for UDP-NAT **2**
* Fejlrettelser og forbedringer

**1**:

Feltet [`tag`](/configuration/rule-set/#tag) i et regelsæt accepterer nu en liste over tags, så du kan definere flere regelsæt med de samme øvrige indstillinger på én gang. Pladsholderen `{tag}` i `path` eller `url` erstattes med det enkelte tag.

**2**:

De nye [UDP-NAT](/configuration/shared/udp-nat/)-felter [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) og [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) styrer NAT-adressetilknytning, filtrering og det maksimale antal UDP-NAT-sessioner for indgående TUN- og TProxy-forbindelser og WireGuard-slutpunktet.

#### 1.14.0-alpha.45

* Forbedret Windows-klienten **1**
* Fejlrettelser og forbedringer

**1**:

[Windows-klienten](/clients/desktop/) har nu en opdateringsfunktion og understøtter deling af sing-box-profiler og JSON-filer via Windows’ indbyggede delingsfunktion. Tailscale SSH-terminalen er også rettet. [Tailscale SSH-serveren](/configuration/endpoint/tailscale/#ssh_server) kan nu åbne sessioner for alle lokale brugere i den grafiske klient. Kommandolinjeklienten er fortsat begrænset til den bruger, som sing-box kører under. Desuden afvises konfigurationer, der bruger rettigheder uden relation til netværk, nu som standard. Du kan tillade dem ved at aktivere en usikker tilstand.

#### 1.14.0-alpha.44

* Introduceret vores [nye Windows-klient](/clients/desktop/) **1**
* Fejlrettelser og forbedringer

**1**:

Den nye [Windows-klient](/clients/desktop/) giver samme oplevelse som de øvrige grafiske standardklienter til sing-box. Den fås til Windows 10 og nyere (x64 / x86 / arm64) som et installationsprogram på [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Tilføjet understøttelse af netværksnavneområder **1**
* Fejlrettelser og forbedringer

**1**:

Den nye indstilling [`network_namespaces`](/configuration/network-namespace/) definerer Linux-netværksnavneområder for indgående og udgående forbindelser. Du kan henvise til dem med tags i det nye TUN-felt [`netns`](/configuration/inbound/tun/#netns) og i de eksisterende `netns`-felter under [Lytning](/configuration/shared/listen/#netns) og [Opkald](/configuration/shared/dial/#netns).

Typen [`unshare`](/configuration/network-namespace/unshare/) opretter navneområdet ved start uden at kræve root-rettigheder. Dermed kan sing-box køre uden root-rettigheder og stille en TUN-grænseflade (inklusive `auto_route` og `auto_redirect`) til rådighed i et navneområde, som du kan tilgå med `nsenter`.

#### 1.14.0-alpha.42

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.41

* Tilføjet brofunktion på Windows **1**
* Tilføjet understøttelse af `preferred_by` i brofunktionen **2**
* Tilføjet mulighed for at begrænse IP-versionen i Hysteria2 Realm **3**
* Tilføjet porttilknytning i Hysteria2 Realm **4**
* Fejlrettelser og forbedringer

**1**:

Den udgående forbindelse [`bridge`](/configuration/outbound/bridge/) understøttes nu på Windows via WinDivert og kræver administratorrettigheder.

**2**:

Den udgående forbindelse [`bridge`](/configuration/outbound/bridge/) fungerer nu med routingregelelementet [`preferred_by`](/configuration/route/rule/#preferred_by). Vi anbefaler at bruge `preferred_by` som betingelse i `route`-reglen, da det kun matcher ved [præmatch](/configuration/shared/pre-match/) og udelukker lokale adresser, der ikke kan routes.

**3**:

Det nye indgående og udgående felt [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) begrænser forbindelser via Realm (STUN, hole punching og den resulterende QUIC-sti) til én IP-version.

**4**:

Det nye indgående og udgående felt [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) opretholder en UDP-porttilknytning på den lokale gateway via UPnP eller NAT-PMP. Det gør hole punching mere pålidelig bag gateways, som understøtter det.

#### 1.14.0-alpha.40

* Tilføjet en udgående broforbindelse **1**
* Fejlrettelser og forbedringer

**1**:

Den nye udgående forbindelse `bridge` svarer til `direct` på lag 3. Den videresender L3-trafik (TCP, UDP og ICMP) fra en TUN-grænseflade eller andre L3-slutpunkter direkte ud gennem en netværksgrænseflade uden oversættelse fra lag 3 til lag 4. Den kræver udvidede rettigheder og understøttes på Linux, macOS, Android med root-adgang og iOS med jailbreak.

Se [Bro](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Tilføjet understøttelse af videresendelse på lag 3 **1**
* Fejlrettelser og forbedringer

**1**:

Vi har bygget videre på understøttelsen af ICMP-proxyer fra sing-box 1.13.0. TCP- og UDP-trafik fra indgående L3-forbindelser (TUN, WireGuard og Tailscale) kan nu videresendes direkte til WireGuard- og Tailscale-slutpunkter på lag 3 uden oversættelse til lag 4.

Se [Præmatch](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Tilføjet understøttelse af Snell-protokollen **1**
* Fejlrettelser og forbedringer

**1**:

Surge mener, at [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) kan holdes skjult ved at holde kildekoden lukket og begrænse udbredelsen, men i 2026 er det allerede umuligt. Snell har stadig fordele, som andre protokoller med tilfældig trafik mangler, bl.a. multipleksing med fuld TCP-semantik og varierede trafikmønstre. Derfor har vi [implementeret Snell i Go](https://github.com/SagerNet/sing-snell) i stedet for at opfinde den dybe tallerken. Implementeringen har alle funktioner undtagen QUIC-proxyen fra v5, følger den officielle implementerings adfærd så tæt som muligt og er mindst lige så hurtig.

Se [Indgående Snell](/configuration/inbound/snell/) og [Udgående Snell](/configuration/outbound/snell/).

#### 1.13.14

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.33

* Tilføjet en udgave til iOS-enheder med jailbreak **1**
* Fejlrettelser og forbedringer

**1**:

Der er nu en ny version af iOS-klienten [sing-box for Apple](/clients/apple/) til enheder med jailbreak. Den fås som en `.deb`-pakke til iOS 15.0 og nyere med rootless jailbreak via [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). I modsætning til versionerne i App Store og TestFlight kan den køre en [Tailscale SSH-server](/configuration/endpoint/tailscale/#ssh_server) på enheden og understøtter [procesmatchning](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` osv.) i routing- og DNS-regler.

#### 1.14.0-alpha.32

* Tilføjet understøttelse af Dashboard i API-tjenesten **1**
* Tilføjet en USB/IP-tjeneste **2**
* Fejlrettelser og forbedringer

**1**:

Med den nye indstilling [`dashboard`](/configuration/service/api/#dashboard) kan [sing-box API-tjenesten](/configuration/service/api/) nu hente, opdatere og udstille [sing-box-dashboard](/configuration/service/api/#dashboard) direkte på den adresse, den lytter på.

**2**:

De nye tjenester [USB/IP-server](/configuration/service/usbip-server/) og [USB/IP-klient](/configuration/service/usbip-client/) eksporterer og importerer USB-enheder via [USB/IP](https://usbip.sourceforge.net/)-protokollen. De bygger på [sing-usbip](https://github.com/SagerNet/sing-usbip), der understøtter tilslutning og frakobling under drift og bevarer kompatibiliteten med standarden for USB/IP. Eksport af lokale enheder valgt i konfigurationen (`provider: default`) sker via kommandolinjen på Linux, Windows og macOS og kræver udvidede rettigheder. På macOS kræves desuden en version bygget med CGO, og System Integrity Protection skal være slået fra. Med `provider: dynamic` stiller de grafiske klienter på macOS og Android eller [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) i stedet enhederne til rådighed via API-tjenesten under drift.

#### 1.14.0-alpha.31

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.30

* Introduceret sing-box API-tjenesten **1**
* Apple og Android – Introduceret fjernstyring **2**
* Introduceret sing-box Dashboard **3**
* Fejlrettelser og forbedringer

**1**:

Den nye [sing-box API-tjeneste](/configuration/service/api/) er en gRPC-server til overvågning og styring af den kørende sing-box-instans. Den stiller samme grænseflade til rådighed, som de grafiske klienter bruger lokalt. Den giver adgang til tjenestestatus, logge, grupper af udgående forbindelser (valg og URL-test), Clash-tilstand, forbindelsessporing og værktøjer som test af netværkskvalitet, STUN-test og Tailscale-handlinger.

**2**:

De grafiske klienter til Apple-platforme og Android kan nu fjernstyre sing-box-instanser, der kører API-tjenesten. Du administrerer fjernserverne (URL og hemmelig nøgle) i indstillingerne. Derefter kan du skifte mellem den lokale tjeneste og eksterne instanser på siderne for kontrolpanel, logge, forbindelser, grupper og værktøjer.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) er en ny webklient til API-tjenesten, der giver stort set samme oplevelse som de grafiske klienter. Der findes en offentlig instans på <http://sing-box-dashboard.sagernet.org> (genvej via dash.sing-box.app).

#### 1.14.0-alpha.29

* Fejlrettelser og forbedringer

#### 1.13.13

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.27

* Tilføjet en Tailscale SSH-server **1**
* Fejlrettelser og forbedringer

**1**:

Tilføjet feltet [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) for [Tailscale](/configuration/endpoint/tailscale/)-slutpunkter, så du kan køre en Tailscale SSH-server på port 22 i tailnettet. Adgangen styres af SSH-adgangslisten i Tailscales administrationskonsol, som knytter hver forbindelse til en lokal bruger. Adfærden afhænger af platformen, og iOS og tvOS understøttes endnu ikke. Værdien kan være `true` (svarer til `{ "enabled": true }`) eller et objekt, der også angiver [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) og [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Tilføjet gecko-sløring i Hysteria2 **1**
* Fejlrettelser og forbedringer

**1**:

Tilføjet `gecko` som ny metode til sløring af QUIC-trafik for [indgående](/configuration/inbound/hysteria2/#obfstype) og [udgående](/configuration/outbound/hysteria2/#obfstype) Hysteria2-forbindelser som supplement til `salamander`. Gecko har de konfigurerbare felter [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (standardværdi 512) og [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (standardværdi 1200).

#### 1.14.0-alpha.25

* Ophævet udfasningen af opkaldsfelter på Tailscale-slutpunkter og fjernet `control_http_client` **1**
* Fejlrettelser og forbedringer

**1**:

Feltet `control_http_client`, der blev indført for [Tailscale](/configuration/endpoint/tailscale/)-slutpunkter i `1.14.0-alpha.13`, er fjernet, og [opkaldsfelterne](/configuration/endpoint/tailscale/#dial-felter-dial-fields) er ikke længere markeret som forældede.

#### 1.13.12

* Opdateret naiveproxy til v148.0.7778.96-1
* Fejlrettelser og forbedringer

#### 1.14.0-alpha.22

* Tilføjet Hysteria Realm-tjenesten og understøttelse af NAT-traversering i Hysteria2 **1**
* Fejlrettelser og forbedringer

**1**:

Den nye [Hysteria Realm-tjeneste](/configuration/service/hysteria-realm/) formidler kontakt mellem klienter og servere ved NAT-traversering i Hysteria2. Hysteria2-servere bag NAT registrerer sig hos tjenesten via det nye indgående felt [`realm`](/configuration/inbound/hysteria2/#realm), og klienter opretter forbindelse til dem gennem tjenesten via det nye udgående felt [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Gjort DNS-tilstanden for TUN konfigurerbar og aktiveret omdirigering af grænsefladens DNS-trafik som standard **1**
* Tilføjet en mDNS-server **2**
* Tilføjet DNS-regelelementet `preferred_by` **3**
* Tilføjet opslag af værtsnavne via naboer på den lokale DNS-server **4**
* Opdateret NaiveProxy til 148.0.7778.96-1
* Tilføjet flere metoder til TLS-spoofing og understøttelse i routingregelhandlinger **5**
* Fejlrettelser og forbedringer

**1**:

Tilføjet [`dns_mode`](/configuration/inbound/tun/#dns_mode) og [`dns_address`](/configuration/inbound/tun/#dns_address) for indgående TUN-forbindelser. Standardtilstanden `hijack` konfigurerer nu DNS for grænsefladen via platformens egne funktioner (`systemd-resolved` på Linux og DNS pr. grænseflade på Windows og Apple-platforme). Den opsætter også omdirigering af DNS-trafik på systemniveau med en `iproute2`-regel på Linux, DNAT via nftables, når `auto_redirect` er aktiveret, og WFP-filtre på Windows, når `strict_route` er aktiveret.

**2**:

Den nye [mDNS-server](/configuration/dns/server/mdns/) sender forespørgsler via multicast på lokalnetværket. Den [lokale DNS-server](/configuration/dns/server/local/), der bruges som standard, håndterer også opslag i `*.local.` og omvendte opslag for linklokale IPv4- og IPv6-adresser.

**3**:

Det nye DNS-regelelement [`preferred_by`](/configuration/dns/rule/#preferred_by) matcher de domæner, som de angivne DNS-servere betragter som deres foretrukne navne. De understøttede servertyper er `hosts`, `local`, `mdns`, `tailscale` og `resolved`. Eksempelsiderne for [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) og [Resolved](/configuration/dns/server/resolved/) er opdateret, så de bruger dette regelelement i stedet for den tidligere kombination af `evaluate`, `ip_accept_any` og `respond`.

**4**:

Tilføjet [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) på den lokale DNS-server. For hvert angivet suffiks (som skal begynde med `.`) besvares A- og AAAA-forespørgsler om værtsnavne med én etiket foran suffikset via [naboopslag](/configuration/shared/neighbor/) i stedet for den overordnede DNS-server (f.eks. `[".", ".lan"]`).

**5**:

Tilføjet [metoderne til spoofing](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` og `wrong-timestamp` samt felterne [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) og [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) i routingregelhandlinger, så TLS-spoofing kan konfigureres pr. regel uden udgående TLS-indstillinger.

#### 1.14.0-alpha.20

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.19

* Kommentarer bevares nu ved formatering
* Tilføjet valg af krypteringsmetode, MAC-algoritme og nøgleudvekslingsalgoritme for udgående SSH-forbindelser **1**
* Tilføjet indstillinger for timeout ved DNS-forespørgsler **2**
* Fejlrettelser og forbedringer

**1**:

Se [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Tilføjet [`dns.timeout`](/configuration/dns/#timeout), som kan tilsidesættes for den enkelte forespørgsel via en [DNS-regelhandling](/configuration/dns/rule_action/#timeout) eller [routingregelhandlingen `resolve`](/configuration/route/rule_action/#timeout), samt feltet `timeout` i [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Tilføjet en TLS-motor til Windows **1**
* Fejlrettelser og forbedringer

**1**:

Med den nye værdi `windows` for [`engine`](/configuration/shared/tls/#engine) i udgående TLS håndterer Schannel TLS-håndtrykket via SSPI. Funktionen er kun tilgængelig på Windows build 17763 eller nyere (Windows 10 version 1809, Windows Server 2019 eller nyere). TLS 1.3 kan kun forhandles på Windows 11, Windows Server 2022 eller nyere.

#### 1.13.11

* Rettet en fejl i procesopslag, der blev indført i 1.13.9
* Fejlrettelser og forbedringer

#### 1.14.0-alpha.16

* Tilføjet understøttelse af ACME-profiler til IP-adressecertifikater **1**
* Fejlrettelser og forbedringer

**1**:

Se [ACME-certifikatudbyder](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Rettet en fejl i procesopslag, der blev indført i 1.13.9

#### 1.14.0-alpha.15

* Tilføjet understøttelse af søgedomæner i Tailscale DNS **1**
* Fejlrettelser og forbedringer

**1**:

Se [Tailscale DNS-server](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.13

* Ensrettet HTTP-klienten **1**
* Tilføjet HTTP- og TLS-motorer til Apple-platforme **2**
* Ensrettet parametrene for HTTP/2 og QUIC **3**
* Tilføjet TLS-spoofing **4**
* Fejlrettelser og forbedringer

**1**:

Den nye indstilling [`http_clients`](/configuration/shared/http-client/) på øverste niveau definerer HTTP-klienter, der kan genbruges (motor, version, dialer, TLS og parametre for HTTP/2 og QUIC). Komponenter, der sender udgående HTTP-anmodninger, herunder eksterne regelsæt, certifikatudbyderne ACME og Cloudflare Origin CA, `verify_client_url` i DERP og `control_http_client` i Tailscale, accepterer nu et indlejret HTTP-klientobjekt eller tagget for en post i `http_clients`. Det erstatter de felter til opkald og TLS, der tidligere var indlejret i hver komponent.

[`route.default_http_client`](/configuration/route/#default_http_client) vælger standard-HTTP-klienten til eksterne regelsæt. Hvis feltet er tomt, bruges den første post i `http_clients`. Den hidtidige løsning, hvor standardforbindelsen til udgående trafik bruges, når `http_clients` er helt tom, er forældet. Den fjernes i sing-box 1.16.0 sammen med den ældre indstilling `download_detour` for eksterne regelsæt og de ældre opkaldsfelter på Tailscale-slutpunkter.

**2**:

Den nye motor `apple` er tilgængelig to steder på Apple-platforme og kan vælges uafhængigt hvert sted.

* [HTTP-klientens `engine`](/configuration/shared/http-client/#engine) sender HTTP-anmodninger via `NSURLSession`.
* Ved direkte TLS-klientforbindelser over TCP sender [`engine`](/configuration/shared/tls/#engine) i udgående TLS håndtrykket via `Network.framework`.

Begge motorer har platformsbegrænsninger, der er beskrevet under de enkelte felter.

**3**:

Udgående QUIC-baserede forbindelser ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) og HTTP-klienter, der bruger HTTP/2 eller HTTP/3, deler nu parametrene for [HTTP/2](/configuration/shared/http2/) og [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` og `disable_path_mtu_discovery`).

Felterne `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` og `disable_mtu_discovery` til finjustering af Hysteria v1 er dermed forældede. De fjernes i sing-box 1.16.0.

**4**:

Tilføjet felterne [`spoof`](/configuration/shared/tls/#spoof) og [`spoof_method`](/configuration/shared/tls/#spoof_method) for udgående TLS. Når funktionen er aktiveret, sendes en forfalsket ClientHello med et tilladt SNI før det egentlige håndtryk for at narre netværksudstyr, der filtrerer efter SNI. Det kræver `CAP_NET_RAW` og `CAP_NET_ADMIN` eller root-rettigheder på Linux og macOS samt administratorrettigheder på Windows (ARM64 understøttes ikke). Servernavne angivet som IP-adresser afvises.

#### 1.14.0-alpha.12

* Rettet DNS-serveren fake-ip, så den returnerer SUCCESS, når adressetypen ikke er konfigureret
* Fejlrettelser og forbedringer

#### 1.13.8

* Opdateret naiveproxy til v147.0.7727.49-1
* Rettet DNS-serveren fake-ip, så den returnerer SUCCESS, når adressetypen ikke er konfigureret
* Fejlrettelser og forbedringer

#### 1.14.0-alpha.11

* Tilføjet optimistisk DNS-cache **1**
* Opdateret NaiveProxy til 147.0.7727.49
* Fejlrettelser og forbedringer

**1**:

Optimistisk DNS-cache returnerer straks et udløbet svar fra cachen og opdaterer det i baggrunden. Det forkorter de længste svartider ved gentagne forespørgsler. Aktivér funktionen med [`optimistic`](/configuration/dns/#optimistic) i DNS-indstillingerne. Med den nye cachefilindstilling [`store_dns`](/configuration/experimental/cache-file/#store_dns) kan du bevare cachen på tværs af genstarter. Feltet [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) kan også angives for den enkelte forespørgsel i DNS-regelhandlinger og routingregelhandlingen `resolve`.

DNS-indstillingen `independent_cache` og cachefilindstillingen `store_rdrc` (erstattet af `store_dns`) er dermed forældede. Begge fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-uafhængig-dns-cache-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Tilføjet DNS-regelhandlingen `evaluate` og felter til svarmatchning **1**
* `ip_version` og `query_type` træder nu også i kraft ved interne DNS-opslag **2**
* Tilføjet regelelementet `package_name_regex` i routing-, DNS- og headless-regler **3**
* Tilføjet indgående cloudflared-forbindelser **4**
* Fejlrettelser og forbedringer

**1**:

Felterne til svarmatchning ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) og [`response_extra`](/configuration/dns/rule/#response_extra)) matcher det evaluerede DNS-svar. Det nye felt [`match_response`](/configuration/dns/rule/#match_response) styrer, om de anvendes, og en forudgående DNS-regelhandling af typen [`evaluate`](/configuration/dns/rule_action/#evaluate) udfylder dem. En [`respond`](/configuration/dns/rule_action/#respond)-handling kan også returnere det evaluerede svar direkte.

De ældre felter til adressefiltrering i DNS-regler (`ip_cidr` og `ip_is_private` uden `match_response`), den ældre indstilling `strategy` for DNS-regelhandlinger og det ældre DNS-regelelement `rule_set_ip_cidr_accept_empty` er dermed forældede. Alle tre fjernes i sing-box 1.16.0. Se [Migrering](/migration/#migrer-adressefilterfelter-til-svarmatchning-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` og `query_type` i DNS-regler samt `query_type` i de regelsæt, der henvises til, anvendes nu ved hver evaluering af DNS-regler. Det gælder også interne domæneopslag uden en bestemt DNS-server som mål (f.eks. routingregelhandlingen `resolve` uden angivelse af `server`). Disse felter kan ikke længere kombineres med de ældre DNS-felter, der er markeret som forældede i **1**, i samme DNS-konfiguration. Sådanne konfigurationer afvises ved start. Se [Migrering](/migration/#adfærdsændringer-for-ip_version-og-query_type-i-dns-regler-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Se [Routingregel](/configuration/route/rule/#package_name_regex), [DNS-regel](/configuration/dns/rule/#package_name_regex) og [Headless-regel](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Se [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Fejlrettelser og forbedringer

#### 1.13.6

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.8

* Tilføjet BBR-profil og tilfældige intervaller mellem portskift i Hysteria2 **1**
* Fejlrettelser og forbedringer

**1**:

Se [Indgående Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) og [Udgående Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.7

* Fejlrettelser og forbedringer

#### 1.13.4

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.4

* Flyttet ACME-understøttelsen til systemet med certifikatudbydere **1**
* Tilføjet Cloudflare Origin CA som certifikatudbyder **2**
* Tilføjet Tailscale som certifikatudbyder **3**
* Fejlrettelser og forbedringer

**1**:

Se [Certifikatudbyder](/configuration/shared/certificate-provider/) og [Migrering](/migration/#migrer-indlejret-acme-til-certifikatudbyder-migrate-inline-acme-to-certificate-provider).

**2**:

Se [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Se [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Tilføjet APK-pakker til OpenWrt og Alpine i udgivelsen **1**
* Tilpasset til macOS 10.13 High Sierra **2**
* OCM-tjenesten understøtter nu WebSocket i Responses API **3**
* Fejlrettelser og forbedringer

**1**:

APK-filer til Alpine har `linux` i filnavnet, så de kan skelnes fra APK-filer til OpenWrt, som har præfikset `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binærfiler til ældre macOS-versioner (med suffikset `-legacy-macos-10.13`) understøtter nu macOS 10.13 High Sierra. De er kompileret med Go 1.25 og rettelser fra [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Se [OCM](/configuration/service/ocm).

#### 1.12.24

* Fejlrettelser og forbedringer

#### 1.14.0-alpha.2

* Tilføjet APK-pakker til OpenWrt og Alpine i udgivelsen **1**
* Tilpasset til macOS 10.13 High Sierra **2**
* OCM-tjenesten understøtter nu WebSocket i Responses API **3**
* Fejlrettelser og forbedringer

**1**:

APK-filer til Alpine har `linux` i filnavnet, så de kan skelnes fra APK-filer til OpenWrt, som har præfikset `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Binærfiler til ældre macOS-versioner (med suffikset `-legacy-macos-10.13`) understøtter nu macOS 10.13 High Sierra. De er kompileret med Go 1.25 og rettelser fra [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Se [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Tilføjet regelelementerne `source_mac_address` og `source_hostname` **1**
* Tilføjet TUN-indstillingerne `include_mac_address` og `exclude_mac_address` **2**
* Opdateret NaiveProxy til 145.0.7632.159 **3**
* Fejlrettelser og forbedringer

**1**:

Nye regelelementer til matchning af enheder på lokalnetværket efter MAC-adresse og værtsnavn via naboopslag. Understøttes på Linux og macOS samt i de grafiske klienter på Android og macOS.

Se [Routingregel](/configuration/route/rule/#source_mac_address), [DNS-regel](/configuration/dns/rule/#source_mac_address) og [Naboopslag](/configuration/shared/neighbor/).

**2**:

Begræns eller udeluk enheder fra TUN-routing efter MAC-adresse. Understøttes kun på Linux med `auto_route` og `auto_redirect` aktiveret.

Se [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Dette er en opdatering af Chromium-kodebasen, som Project S vedligeholder. Det er ikke en officiel opdatering fra NaiveProxy.

#### 1.13.2

* Fejlrettelser og forbedringer

#### 1.13.1

* Fejlrettelser og forbedringer

#### 1.12.14

* Overført rettelser fra nyere versioner

#### 1.13.0

Vigtige ændringer siden 1.12

* Tilføjet udgående NaiveProxy-forbindelser **1**
* Tilføjet understøttelse af præmatch i `auto_redirect` **2**
* Forbedret `auto_redirect` **3**
* Tilføjet Chrome Root Store som valgfrit certifikatlager **4**
* Tilføjet nye indstillinger for udbydere af ACME DNS-01-udfordringer **5**
* Tilføjet understøttelse af Wi-Fi-status på Linux og Windows **6**
* Tilføjet kurvepræferencer, fastlåsning af den offentlige nøgles SHA-256-hashværdi, mTLS og `query_server_name` for ECH i TLS-indstillingerne **7**
* Tilføjet understøttelse af kTLS **8**
* Tilføjet understøttelse af videresendelse af ICMP-ekko (ping) via proxy **9**
* Tilføjet regelelementerne `interface_address`, `network_interface_address` og `default_interface_address` **10**
* Tilføjet routingregelelementet `preferred_by` **11**
* Forbedret DNS-serveren `local` **12**
* Tilføjet indstillingerne `disable_tcp_keep_alive`, `tcp_keep_alive` og `tcp_keep_alive_interval` i lytte- og opkaldsfelterne **13**
* Tilføjet indstillingen `bind_address_no_port` i opkaldsfelterne **14**
* Tilføjet indstillinger for systemgrænseflade, relæserver og annoncering af tags på Tailscale-slutpunkter **15**
* Tilføjet tjenesten Claude Code Multiplexer **16**
* Tilføjet tjenesten OpenAI Codex Multiplexer **17**
* Apple og Android – Omstruktureret den grafiske brugergrænseflade
* Apple og Android – Tilføjet understøttelse af deling af konfigurationer via [QRS](https://github.com/qifi-dev/qrs)
* Android – Tilføjet mulighed for at modvirke registrering af VPN-brug via Xposed
* Fjernet understøttelsen af go1.23 **18**
* Fjernet understøttelsen af Android 5.0 **19**
* Opdateret uTLS til v1.8.2 **20**
* Opdateret quic-go til v0.59.0
* Opdateret gVisor til v20250811
* Opdateret Tailscale til v1.92.4

**1**:

Udgående NaiveProxy-forbindelser understøtter nu QUIC, ECH, UDP over TCP og konfigurerbar overbelastningskontrol for QUIC.

Kun tilgængelig på Apple-platforme, Android, Windows og visse Linux-arkitekturer. Hver Windows-udgivelse indeholder `libcronet.dll` — sørg for, at denne fil ligger i samme mappe som `sing-box.exe` eller i en mappe, der er angivet i `PATH`.

Se [Udgående NaiveProxy](/configuration/outbound/naive/).

**2**:

Med `auto_redirect` kan du nu bruge routingregler til at lade forbindelser gå uden om sing-box.

Den nye regelhandling `bypass` understøtter denne funktion. Hvis reglen matcher ved præmatch, oprettes forbindelsen direkte uden om sing-box.

Denne funktion kræver Linux med `auto_redirect` aktiveret.

Se [Præmatch](/configuration/shared/pre-match/) og [Regelhandling](/configuration/route/rule_action/#bypass).

**3**:

`auto_redirect` afviser nu MPTCP-forbindelser som standard for at løse kompatibilitetsproblemer. Med den nye indstilling `exclude_mptcp` kan du i stedet lade dem gå uden om sing-box.

Tilføjet en reserveregel i iproute2, der kontrolleres efter systemets standardregler (32766 main, 32767 default). Den sikrer, at trafikken sendes til sing-box-tabellen, når der ikke findes en rute i systemtabellerne. Du kan tilpasse regelindekset med `auto_redirect_iproute2_fallback_rule_index` (standardværdi 32768).

Se [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Tilføjet `chrome` som et nyt valg af certifikatlager ved siden af `mozilla`. Begge lagre frasorterer certifikater fra certifikatudstedere med base i Kina.

Se [Certifikat](/configuration/certificate/#store).

**5**:

Se [DNS-01-udfordring](/configuration/shared/dns01_challenge/).

**6**:

sing-box kan nu overvåge Wi-Fi-status på Linux og Windows, så du kan bruge routingregler baseret på `wifi_ssid` og `wifi_bssid`.

Se [Wi-Fi-status](/configuration/shared/wifi-state/).

**7**:

Se [TLS](/configuration/shared/tls/).

**8**:

Tilføjet indstillingerne `kernel_tx` og `kernel_rx` for indgående TLS. De gør det muligt at overlade TLS-behandlingen til kernen via `splice(2)` på Linux 5.1 og nyere med TLS 1.3.

Se [TLS](/configuration/shared/tls/).

**9**:

sing-box kan nu videresende ICMP-ekkoanmodninger (ping) via proxy. Den nye netværkstype `icmp` kan bruges i routingregler. Funktionen understøttes fra indgående TUN-, WireGuard- og Tailscale-forbindelser til udgående Direct-, WireGuard- og Tailscale-forbindelser. Handlingen `reject` kan også besvare ICMP-ekkoanmodninger.

**10**:

Nye regelelementer til matchning baseret på grænsefladers IP-adresser, tilgængelige i routingregler, DNS-regler og regelsæt.

**11**:

Matcher de foretrukne ruter for udgående forbindelser. For Tailscale gælder det MagicDNS-domæner og de tilladte IP-adresser for hver peer. For WireGuard gælder det de tilladte IP-adresser for hver peer.

**12**:

DNS-serveren `local` bruger nu platformens egen funktion til navneopslag, dvs. `getaddrinfo`/libresolv på Apple-platforme og systemd-resolved via D-Bus på Linux. Med den nye indstilling `prefer_go` kan du fravælge dette.

Se [Lokal DNS](/configuration/dns/server/local/).

**13**:

Standardtiden før første TCP-keepalive er ændret fra 10 minutter til 5 minutter.

Se [Opkaldsfelter](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Tilføjet understøttelse af Linux-socketindstillingen `IP_BIND_ADDRESS_NO_PORT` ved eksplicit binding til en kildeadresse.

Det gør det muligt at genbruge samme kildeport til flere forbindelser og forbedrer skalerbarheden, når proxyen håndterer mange samtidige forbindelser.

Se [Opkaldsfelter](/configuration/shared/dial/#bind_address_no_port).

**15**:

Tailscale-slutpunktet kan nu oprette en system-TUN-grænseflade til at håndtere trafik direkte. Nye indstillinger `relay_server_port` og `relay_server_static_endpoints` til indgående relæforbindelser. Ny indstilling `advertise_tags` til annoncering af ACL-tags.

Se [Tailscale-slutpunkt](/configuration/endpoint/tailscale/).

**16**:

CCM-tjenesten (Claude Code Multiplexer) giver dig mulighed for at tilgå dit lokale Claude Code-abonnement eksternt via brugerdefinerede tokens, hvilket fjerner behovet for OAuth-godkendelse på eksterne klienter.

Se [CCM](/configuration/service/ccm).

**17**:

Se [OCM](/configuration/service/ocm).

**18**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.13.0 mindst Go 1.24.

**19**:

Af hensyn til vedligeholdelsen bliver sing-box 1.13.0 den sidste version med understøttelse af Android 5.0, og understøttelsen er begrænset til en særskilt udgave til ældre systemer (med suffikset `-legacy-android-5`).

For enkeltstående binærfiler er den mindste understøttede Android-version hævet til Android 6.0, da Termux kræver Android 7.0 eller nyere.

**20**:

Denne opdatering tilføjer den manglende padding-udvidelse til fingeraftryk for Chrome 120 og nyere.

Dokumentationen er også opdateret med en advarsel om svagheder ved uTLS-fingeraftryk. På grund af grundlæggende begrænsninger i arkitekturen frarådes brug af uTLS til at omgå censur. Brug i stedet NaiveProxy for at modvirke identifikation ud fra TLS-fingeraftryk.

#### 1.12.23

* Fejlrettelser og forbedringer

#### 1.13.0-rc.5

* Tilføjet understøttelse af `mipsle`, `mips64le`, `riscv64` og `loong64` for udgående NaiveProxy-forbindelser

#### 1.12.22

* Fejlrettelser og forbedringer

#### 1.13.0-rc.3

* Fejlrettelser og forbedringer

#### 1.12.21

* Fejlrettelser og forbedringer

#### 1.13.0-rc.2

* Fejlrettelser og forbedringer

#### 1.12.20

* Fejlrettelser og forbedringer

#### 1.13.0-rc.1

* Fejlrettelser og forbedringer

#### 1.12.19

* Fejlrettelser og forbedringer

#### 1.13.0-beta.8

* Tilføjet en reserveregel for routing med `auto_redirect` **1**
* Fejlrettelser og forbedringer

**1**:

Tilføjet en reserveregel i iproute2, der kontrolleres efter systemets standardregler (32766 main, 32767 default). Den sikrer, at trafikken sendes til sing-box-tabellen, når der ikke findes en rute i systemtabellerne.

Du kan tilpasse regelindekset med `auto_redirect_iproute2_fallback_rule_index` (standardværdi 32768).

#### 1.12.18

* Tilføjet en reserveregel for routing med `auto_redirect` **1**
* Fejlrettelser og forbedringer

**1**:

Tilføjet en reserveregel i iproute2, der kontrolleres efter systemets standardregler (32766 main, 32767 default). Den sikrer, at trafikken sendes til sing-box-tabellen, når der ikke findes en rute i systemtabellerne.

Du kan tilpasse regelindekset med `auto_redirect_iproute2_fallback_rule_index` (standardværdi 32768).

#### 1.13.0-beta.6

* Opdateret uTLS til v1.8.2 **1**
* Fejlrettelser og forbedringer

**1**:

Denne opdatering tilføjer den manglende padding-udvidelse til fingeraftryk for Chrome 120 og nyere.

Dokumentationen er også opdateret med en advarsel om svagheder ved uTLS-fingeraftryk. På grund af grundlæggende begrænsninger i arkitekturen frarådes brug af uTLS til at omgå censur. Brug i stedet NaiveProxy for at modvirke identifikation ud fra TLS-fingeraftryk.

#### 1.12.17

* Opdateret uTLS til v1.8.2 **1**
* Fejlrettelser og forbedringer

**1**:

Denne opdatering tilføjer den manglende padding-udvidelse til fingeraftryk for Chrome 120 og nyere.

Dokumentationen er også opdateret med en advarsel om svagheder ved uTLS-fingeraftryk. På grund af grundlæggende begrænsninger i arkitekturen frarådes brug af uTLS til at omgå censur. Brug i stedet NaiveProxy for at modvirke identifikation ud fra TLS-fingeraftryk.

#### 1.13.0-beta.5

* Fejlrettelser og forbedringer

#### 1.12.16

* Fejlrettelser og forbedringer

#### 1.13.0-beta.4

* Apple og Android – Tilføjet understøttelse af deling af konfigurationer via [QRS](https://github.com/qifi-dev/qrs)
* Android – Tilføjet mulighed for at modvirke registrering af VPN-brug via Xposed
* Opdateret quic-go til v0.59.0
* Fejlrettelser og forbedringer

#### 1.13.0-beta.2

* Tilføjet indstillingen `bind_address_no_port` i opkaldsfelterne **1**
* Fejlrettelser og forbedringer

**1**:

Tilføjet understøttelse af Linux-socketindstillingen `IP_BIND_ADDRESS_NO_PORT` ved eksplicit binding til en kildeadresse.

Det gør det muligt at genbruge samme kildeport til flere forbindelser og forbedrer skalerbarheden, når proxyen håndterer mange samtidige forbindelser.

Se [Opkaldsfelter](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Tilføjet understøttelse af en systemgrænseflade for Tailscale-slutpunkter **1**
* Fejlrettelser og forbedringer

**1**:

Tailscale-slutpunktet kan nu oprette en system-TUN-grænseflade til at håndtere trafik direkte.

Se [Tailscale-slutpunkt](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.36

* Nedgraderet quic-go til v0.57.1
* Fejlrettelser og forbedringer

#### 1.13.0-alpha.35

* Tilføjet understøttelse af præmatch i `auto_redirect` **1**
* Fejlrettelser og forbedringer

**1**:

Med `auto_redirect` kan du nu bruge routingregler til at lade forbindelser gå uden om sing-box.

Den nye regelhandling `bypass` understøtter denne funktion. Hvis reglen matcher ved præmatch, oprettes forbindelsen direkte uden om sing-box.

Denne funktion kræver Linux med `auto_redirect` aktiveret.

Se [Præmatch](/configuration/shared/pre-match/) og [Regelhandling](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Tilføjet Chrome Root Store som valgfrit certifikatlager **1**
* Tilføjet nye indstillinger for udbydere af ACME DNS-01-udfordringer **2**
* Tilføjet understøttelse af Wi-Fi-status på Linux og Windows **3**
* Opdateret naiveproxy til 143.0.7499.109
* Opdateret quic-go til v0.58.0
* Opdateret tailscale til v1.92.4
* Fjernet understøttelsen af go1.23 **4**
* Fjernet understøttelsen af Android 5.0 **5**

**1**:

Tilføjet `chrome` som et nyt valg af certifikatlager ved siden af `mozilla`. Begge lagre frasorterer certifikater fra certifikatudstedere med base i Kina.

Se [Certifikat](/configuration/certificate/#store).

**2**:

Se [DNS-01-udfordring](/configuration/shared/dns01_challenge/).

**3**:

sing-box kan nu overvåge Wi-Fi-status på Linux og Windows, så du kan bruge routingregler baseret på `wifi_ssid` og `wifi_bssid`.

Se [Wi-Fi-status](/configuration/shared/wifi-state/).

**4**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.13.0 mindst Go 1.24.

**5**:

Af hensyn til vedligeholdelsen bliver sing-box 1.13.0 den sidste version med understøttelse af Android 5.0, og understøttelsen er begrænset til en særskilt udgave til ældre systemer (med suffikset `-legacy-android-5`).

For enkeltstående binærfiler er den mindste understøttede Android-version hævet til Android 6.0, da Termux kræver Android 7.0 eller nyere.

#### 1.12.14

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.33

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.32

* Fjernet indstillingen `certificate_public_key_sha256` for udgående NaiveProxy-forbindelser **1**
* Fejlrettelser og forbedringer

**1**:

Selvsignerede certifikater ændrer trafikmønsteret markant og modarbejder dermed NaiveProxys formål om at modstå trafikanalyse. Af den grund og af hensyn til vedligeholdelsesomkostningerne er der ikke længere grund til at understøtte `certificate_public_key_sha256`, der skulle gøre det lettere at bruge selvsignerede certifikater.

#### 1.13.0-alpha.31

* Tilføjet QUIC-understøttelse for udgående NaiveProxy-forbindelser **1**
* Tilføjet en indstilling for overbelastningskontrol i QUIC til NaiveProxy **2**
* Fejlrettelser og forbedringer

**1**:

Udgående NaiveProxy-forbindelser understøtter nu QUIC.

Se [Udgående NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Du kan nu vælge algoritme til overbelastningskontrol i QUIC for indgående og udgående NaiveProxy-forbindelser, herunder BBR og BBRv2.

Se [Indgående NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) og [Udgående NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Tilføjet ECH-understøttelse for udgående NaiveProxy-forbindelser **1**
* Tilføjet indstillingen `tls.ech.query_server_name` **2**
* Rettet udgående NaiveProxy-forbindelser på Windows **3**
* Tilføjet tjenesten OpenAI Codex Multiplexer **4**
* Fejlrettelser og forbedringer

**1**:

Se [Udgående NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Se [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Hver Windows-udgivelse indeholder nu `libcronet.dll`. Sørg for, at denne fil ligger i samme mappe som `sing-box.exe` eller i en mappe, der er angivet i `PATH`.

**4**:

Se [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Tilføjet understøttelse af UDP over TCP for udgående NaiveProxy-forbindelser **1**
* Fejlrettelser og forbedringer

**1**:

Se [Udgående NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Tilføjet udgående NaiveProxy-forbindelser **1**
* Tilføjet indstillingerne `disable_tcp_keep_alive`, `tcp_keep_alive` og `tcp_keep_alive_interval` i opkaldsfelterne **2**
* Ændret standardtiden før første TCP-keepalive fra 10 minutter til 5 minutter
* Opdateret quic-go til v0.57.1
* Fejlrettelser og forbedringer

**1**:

Kun tilgængelig på Apple-platforme, Android, Windows og visse Linux-arkitekturer.

Se [Udgående NaiveProxy](/configuration/outbound/naive/).

**2**:

Se [Opkaldsfelter](/configuration/shared/dial/#tcp_keep_alive).

* __Af ikke-tekniske årsager kan vi desværre ikke få den selvstændige macOS-klient notariseret i øjeblikket. Da systemudvidelser skal være signeret for at fungere, har vi midlertidigt måttet indstille udgivelsen af den.__

__Vi planlægger at løse problemet med udgivelse i App Store og lancere en ny, selvstændig skrivebordsklient. Indtil da er klienterne kun tilgængelige via TestFlight, medmindre du er medlem af Apple Developer Program og selv kompilerer kildekoden.__

#### 1.12.13

* Rettet indgående Naive-forbindelser
* Fejlrettelser og forbedringer

__Af ikke-tekniske årsager kan vi desværre ikke få den selvstændige macOS-klient notariseret i øjeblikket. Da systemudvidelser skal være signeret for at fungere, har vi midlertidigt måttet indstille udgivelsen af den.__

__Vi planlægger at løse problemet med udgivelse i App Store og lancere en ny, selvstændig skrivebordsklient. Indtil da er klienterne kun tilgængelige via TestFlight, medmindre du er medlem af Apple Developer Program og selv kompilerer kildekoden.__

#### 1.12.12

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.26

* Opdateret quic-go til v0.55.0
* Rettet en hukommelseslækage i Hysteria2
* Fejlrettelser og forbedringer

#### 1.12.11

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.24

* Tilføjet tjenesten Claude Code Multiplexer **1**
* Fejlrettelser og forbedringer

**1**:

CCM-tjenesten (Claude Code Multiplexer) giver dig mulighed for at tilgå dit lokale Claude Code-abonnement eksternt via brugerdefinerede tokens, hvilket fjerner behovet for OAuth-godkendelse på eksterne klienter.

Se [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Rettet kompatibilitetsproblemer med MPTCP **1**
* Fejlrettelser og forbedringer

**1**:

`auto_redirect` afviser nu MPTCP-forbindelser som standard for at løse kompatibilitetsproblemer. Med den nye indstilling `exclude_mptcp` kan du i stedet lade dem gå uden om sing-box.

Se [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Opdateret uTLS til v1.8.1 **1**
* Fejlrettelser og forbedringer

**1**:

Denne opdatering retter en kritisk fejl, der kunne gøre det muligt at genkende simulerede Chrome-fingeraftryk. Se <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Opdateret uTLS til v1.8.1 **1**
* Fejlrettelser og forbedringer

**1**:

Denne opdatering retter en kritisk fejl, der kunne gøre det muligt at genkende simulerede Chrome-fingeraftryk. Se <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Rettet manglende understøttelse af mTLS i klientindstillingerne **1**
* Fejlrettelser og forbedringer

Se [TLS](/configuration/shared/tls/).

#### 1.12.9

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.16

* Tilføjet kurvepræferencer, fastlåsning af den offentlige nøgles SHA-256-hashværdi og mTLS i TLS-indstillingerne **1**
* Fejlrettelser og forbedringer

Se [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Opdateret quic-go til v0.54.0
* Opdateret gVisor til v20250811
* Opdateret Tailscale til v1.86.5
* Fejlrettelser og forbedringer

#### 1.12.8

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.11

* Fejlrettelser og forbedringer

#### 1.12.5

* Fejlrettelser og forbedringer

#### 1.13.0-alpha.10

* Forbedret understøttelsen af kTLS **1**
* Fejlrettelser og forbedringer

**1**:

kTLS er nu kompatibel med andre tilpassede TLS-implementeringer end uTLS.

#### 1.12.4

* Fejlrettelser og forbedringer

#### 1.12.3

* Fejlrettelser og forbedringer

#### 1.12.2

* Fejlrettelser og forbedringer

#### 1.12.1

* Fejlrettelser og forbedringer

#### 1.12.0

* Omstruktureret DNS-serverne **1**
* Tilføjet indstillinger for domæneopslag**2**
* Tilføjet understøttelse af TLS-fragmentering og fragmentering af TLS-poster i routingindstillingerne og indstillingerne for udgående TLS **3**
* Tilføjet certifikatindstillinger **4**
* Tilføjet et Tailscale-slutpunkt og en Tailscale-DNS-server **5**
* Fjernet understøttelsen af go1.22 **6**
* Tilføjet AnyTLS-protokollen **7**
* Skiftet til standardbibliotekets ECH-implementering **8**
* Tilføjet registrering af NTP-trafik **9**
* Tilføjet understøttelse af jokertegn i SNI for indgående ShadowTLS-forbindelser **10**
* Forbedret `auto_redirect` **11**
* Tilføjet indstillinger til styring af lyttende sockets **12**
* Tilføjet en DERP-tjeneste **13**
* Tilføjet en Resolved-tjeneste og en Resolved-DNS-server **14**
* Tilføjet en SSM API-tjeneste **15**
* Tilføjet understøttelse af loopbackadresser i TUN **16**
* Forbedret TUN-ydeevnen på Apple-platforme **17**
* Opdateret quic-go til v0.52.0
* Opdateret gVisor til 20250319.0
* Opdateret status for de grafiske klienter i appbutikkerne **18**

**1**:

DNS-serverne er omstruktureret, så de yder bedre og er lettere at skalere.

Se [DNS-server](/configuration/dns/server/).

Se [Migrer til de nye DNS-serverformater](/migration/#migrer-til-nye-dns-serverformater-migrate-to-new-dns-server-formats) for at få hjælp til migrering.

Understøttelsen af de gamle formater fjernes i sing-box 1.14.0.

**2**:

De ældre DNS-regler med `outbound` er forældede og kan erstattes af den nye indstilling `domain_resolver`.

Se [Opkaldsfelter](/configuration/shared/dial/#domain_resolver) og [Routing](/configuration/route/#default_domain_resolver).

Se [Migrer DNS-regelelementer for udgående forbindelser til domæneopslag](/migration/#migrer-udgående-dns-regelelementer-til-domæneresolver-migrate-outbound-dns-rule-items-to-domain-resolver) for at få hjælp til migrering.

**3**:

Se [Routinghandling](/configuration/route/rule_action/#tls_fragment) og [TLS](/configuration/shared/tls/).

**4**:

Med de nye certifikatindstillinger kan du administrere standardlisten over betroede X.509-CA-certifikater.

Rettet en fejl, der forhindrede Go i at læse betroede Android-certifikater korrekt fra systemets certifikatliste.

Du kan også bruge Mozillas liste over inkluderede certifikater eller selv tilføje betroede certifikater.

Se [Certifikat](/configuration/certificate/).

**5**:

Se [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.12.0 mindst Go 1.23.

Af hensyn til Windows 7-brugere kompileres binærfilerne til ældre systemer fortsat med Go 1.23 og rettelser fra [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Den nye AnyTLS-protokol hævdes at gøre TLS-proxytrafik mindre genkendelig og indeholder en ny metode til multipleksing.

Se [Indgående AnyTLS](/configuration/inbound/anytls/) og [Udgående AnyTLS](/configuration/outbound/anytls/).

**8**:

Se [TLS](/configuration/shared/tls).

Byggetagget `with_ech` er ikke længere nødvendigt og er blevet fjernet.

**9**:

Se [Protokolregistrering](/configuration/route/sniff/).

**10**:

Se [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` løser nu kompatibilitetsproblemer mellem TUN og Dockers bronetværk. Se [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Du kan nu angive `bind_interface`, `routing_mark` og `reuse_addr` i lyttefelterne.

Se [Lyttefelter](/configuration/shared/listen/).

**13**:

DERP-tjenesten er en Tailscale DERP-server, der minder om [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Se [DERP-tjeneste](/configuration/service/derp/).

**14**:

Resolved-tjenesten efterligner D-Bus-tjenesten systemd-resolved, så den kan modtage DNS-indstillinger fra andre programmer (f.eks. NetworkManager) og håndtere DNS-opslag.

Se [Resolved-tjeneste](/configuration/service/resolved/) og [Resolved-DNS-server](/configuration/dns/server/resolved/).

**15**:

SSM API-tjenesten er en REST-baseret API-server til administration af Shadowsocks-servere.

Se [SSM API-tjeneste](/configuration/service/ssm-api/).

**16**:

TUN implementerer nu SideStores StosVPN.

Se [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Vi har forbedret ydeevnen for indgående TUN-forbindelser markant på Apple-platforme, især med gVisor-stakken.

Følgende målinger blev foretaget med [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) på en MacBook Pro med M4.

| Version | Netværksstack | MTU | Upload | Download |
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

Vi har stadig problemer med at opdatere vores sing-box-apps i App Store og Play Butik. Vi regner ikke med at kunne få dem tilbage, før vi har skrevet dem om og indsendt dem igen. Efter denne udgivelse gentager vi derfor kun denne meddelelse, hvis der er nyt.

### 1.11.15

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.32

* Forbedret TUN-ydeevnen på Apple-platforme **1**
* Fejlrettelser og forbedringer

**1**:

Vi har forbedret ydeevnen for indgående TUN-forbindelser markant på Apple-platforme, især med gVisor-stakken.

### 1.11.14

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.24

* Gjort det muligt at aktivere `tls_fragment` og `tls_record_fragment` samtidig **1**
* Tilføjet fragmenteringsindstillinger også i TLS-klientkonfigurationen **2**
* Fejlrettelser og forbedringer

**1**:

Kun til fejlfinding. Vi anbefaler at slå funktionen fra, hvis fragmentering af TLS-poster virker.

Se [Routinghandling](/configuration/route/rule_action/#tls_fragment).

**2**:

Se [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Tilføjet understøttelse af loopbackadresser i TUN **1**
* Tilføjet understøttelse af cache i ssm-api **2**
* Fejlrettelser og forbedringer

**1**:

TUN implementerer nu SideStores StosVPN.

Se [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Se [SSM API-tjeneste](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Rettet manglende indstilling `home` i DERP-tjenesten **1**
* Fejlrettelser og forbedringer

**1**:

Du kan nu vælge, hvad DERP-startsiden skal vise, ligesom med flaget `-home` i derper.

Se [DERP](/configuration/service/derp/#home).

### 1.11.13

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.17

* Opdateret quic-go til v0.52.0
* Fejlrettelser og forbedringer

#### 1.12.0-beta.15

* Tilføjet en DERP-tjeneste **1**
* Tilføjet en Resolved-tjeneste og en Resolved-DNS-server **2**
* Tilføjet en SSM API-tjeneste **3**
* Fejlrettelser og forbedringer

**1**:

DERP-tjenesten er en Tailscale DERP-server, der minder om [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Se [DERP-tjeneste](/configuration/service/derp/).

**2**:

Resolved-tjenesten efterligner D-Bus-tjenesten systemd-resolved, så den kan modtage DNS-indstillinger fra andre programmer (f.eks. NetworkManager) og håndtere DNS-opslag.

Se [Resolved-tjeneste](/configuration/service/resolved/) og [Resolved-DNS-server](/configuration/dns/server/resolved/).

**3**:

SSM API-tjenesten er en REST-baseret API-server til administration af Shadowsocks-servere.

Se [SSM API-tjeneste](/configuration/service/ssm-api/).

### 1.11.11

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.13

* Tilføjet routingindstillinger for fragmentering af TLS-poster **1**
* Tilføjet den manglende indstilling `accept_routes` for Tailscale **2**
* Fejlrettelser og forbedringer

**1**:

Se [Routinghandling](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Se [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Tilføjet indstillinger til styring af lyttende sockets **1**
* Fejlrettelser og forbedringer

**1**:

Du kan nu angive `bind_interface`, `routing_mark` og `reuse_addr` i lyttefelterne.

Se [Lyttefelter](/configuration/shared/listen/).

### 1.11.10

* Ophævet udfasningen af den udgående forbindelse `block` **1**
* Fejlrettelser og forbedringer

**1**:

Vi har endnu ingen erstatning for den udgående forbindelse `block` i vælgere. Derfor har vi besluttet midlertidigt at ophæve udfasningen af `block`, indtil der er en erstatning.

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.9

* Opdateret quic-go til v0.51.0
* Fejlrettelser og forbedringer

### 1.11.9

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.5

* Fejlrettelser og forbedringer

### 1.11.8

* Forbedret `auto_redirect` **1**
* Fejlrettelser og forbedringer

**1**:

`auto_redirect` løser nu kompatibilitetsproblemer mellem TUN og Dockers bronetværk. Se [TUN](/configuration/inbound/tun/#auto_redirect).

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.3

* Fejlrettelser og forbedringer

### 1.11.7

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-beta.1

* Fejlrettelser og forbedringer

**1**:

`auto_redirect` løser nu kompatibilitetsproblemer mellem TUN og Dockers bronetværk. Se [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-alpha.19

* Opdateret gVisor til 20250319.0
* Fejlrettelser og forbedringer

#### 1.12.0-alpha.18

* Tilføjet understøttelse af jokertegn i SNI for indgående ShadowTLS-forbindelser **1**
* Fejlrettelser og forbedringer

**1**:

Se [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Tilføjet registrering af NTP-trafik **1**
* Fejlrettelser og forbedringer

**1**:

Se [Protokolregistrering](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Ændret, hvordan `domain_resolver` fungerer **1**
* Fejlrettelser og forbedringer

**1**:

Det er nu valgfrit at angive `route.default_domain_resolver` eller `outbound.domain_resolver`, når der kun er konfigureret én DNS-server.

Se [Opkaldsfelter](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Fejlrettelser og forbedringer

_Vi kan midlertidigt ikke opdatere sing-box-apps i App Store, fordi en kontrollant fejlagtigt vurderede, at vi havde overtrådt reglerne. Det berører ikke TestFlight-brugere._

#### 1.12.0-alpha.13

* Flyttet DNS-serveren `predefined` til en DNS-regelhandling **1**
* Fejlrettelser og forbedringer

**1**:

Se [DNS-regelhandling](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Fejlrettelser og forbedringer

#### 1.12.0-alpha.11

* Fejlrettelser og forbedringer

#### 1.12.0-alpha.10

* Tilføjet AnyTLS-protokollen **1**
* Forbedret routinghandlingen `resolve` **2**
* Skiftet til standardbibliotekets ECH-implementering **3**
* Fejlrettelser og forbedringer

**1**:

Den nye AnyTLS-protokol hævdes at gøre TLS-proxytrafik mindre genkendelig og indeholder en ny metode til multipleksing.

Se [Indgående AnyTLS](/configuration/inbound/anytls/) og [Udgående AnyTLS](/configuration/outbound/anytls/).

**2**:

Routinghandlingen `resolve` accepterer nu `disable_cache` og andre indstillinger på samme måde som DNS-routinghandlinger. Se [Routinghandling](/configuration/route/rule_action).

**3**:

Se [TLS](/configuration/shared/tls).

Byggetagget `with_ech` er ikke længere nødvendigt og er blevet fjernet.

#### 1.12.0-alpha.7

* Tilføjet en Tailscale-DNS-server **1**
* Fejlrettelser og forbedringer

**1**:

Se [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Tilføjet et Tailscale-slutpunkt **1**
* Fjernet understøttelsen af go1.22 **2**
* Fejlrettelser og forbedringer

**1**:

Se [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.12.0 mindst Go 1.23.

Af hensyn til Windows 7-brugere kompileres binærfilerne til ældre systemer fortsat med Go 1.23 og rettelser fra [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Fejlrettelser og forbedringer

_Denne version erstatter 1.11.2, da en fejl i processen for kontinuerlig integration medførte, at der blev udgivet forkerte binærfiler._

#### 1.12.0-alpha.5

* Fejlrettelser og forbedringer

### 1.11.1

* Fejlrettelser og forbedringer

#### 1.12.0-alpha.2

* Opdateret quic-go til v0.49.0
* Fejlrettelser og forbedringer

#### 1.12.0-alpha.1

* Omstruktureret DNS-serverne **1**
* Tilføjet indstillinger for domæneopslag**2**
* Tilføjet routingindstillinger for TLS-fragmentering **3**
* Tilføjet certifikatindstillinger **4**

**1**:

DNS-serverne er omstruktureret, så de yder bedre og er lettere at skalere.

Se [DNS-server](/configuration/dns/server/).

Se [Migrer til de nye DNS-serverformater](/migration/#migrer-til-nye-dns-serverformater-migrate-to-new-dns-server-formats) for at få hjælp til migrering.

Understøttelsen af de gamle formater fjernes i sing-box 1.14.0.

**2**:

De ældre DNS-regler med `outbound` er forældede og kan erstattes af den nye indstilling `domain_resolver`.

Se [Opkaldsfelter](/configuration/shared/dial/#domain_resolver) og [Routing](/configuration/route/#default_domain_resolver).

Se [Migrer DNS-regelelementer for udgående forbindelser til domæneopslag](/migration/#migrer-udgående-dns-regelelementer-til-domæneresolver-migrate-outbound-dns-rule-items-to-domain-resolver) for at få hjælp til migrering.

**3**:

Med de nye routingindstillinger for TLS-fragmentering kan du opdele TLS-håndtryk i fragmenter for at omgå firewalls.

Funktionen er beregnet til at omgå simple firewalls baseret på **matchning af pakker i klartekst** og bør ikke bruges til at omgå egentlig censur.

Da funktionen ikke er optimeret til høj ydeevne, bør den kun anvendes på servernavne, der vides at være blokeret, og ikke på alle forbindelser.

Se [Routinghandling](/configuration/route/rule_action/#tls_fragment).

**4**:

Med de nye certifikatindstillinger kan du administrere standardlisten over betroede X.509-CA-certifikater.

Rettet en fejl, der forhindrede Go i at læse betroede Android-certifikater korrekt fra systemets certifikatliste.

Du kan også bruge Mozillas liste over inkluderede certifikater eller selv tilføje betroede certifikater.

Se [Certifikat](/configuration/certificate/).

### 1.11.0

Vigtige ændringer siden 1.10

* Introduceret regelhandlinger **1**
* Forbedret kompatibiliteten med TUN **3**
* Integreret routingindstillinger i routinghandlinger **4**
* Tilføjet regelelementerne `network_type`, `network_is_expensive` og `network_is_constrainted` **5**
* Tilføjet mulighed for at oprette forbindelser via flere netværk **6**
* Tilføjet DNS-indstillingen `cache_capacity` **7**
* Tilføjet routingindstillingerne `override_address` og `override_port` **8**
* Opgraderet den udgående WireGuard-forbindelse til et slutpunkt **9**
* Tilføjet understøttelse af UDP GSO i WireGuard
* Gjort GSO adaptiv **10**
* Tilføjet en routingindstilling for UDP-timeout **11**
* Tilføjet flere indstillinger for maskering i Hysteria2 **12**
* Tilføjet kommandoen `rule-set merge`
* Tilføjet understøttelse af portskift i Hysteria2 **13**
* Ændret, hvordan `ignore_client_bandwidth` fungerer i Hysteria2 **14**

**1**:

De nye regelhandlinger erstatter ældre felter for indgående forbindelser og særlige felter for udgående forbindelser og kan bruges til præmatch **2**.

Se [Regel](/configuration/route/rule/), [Regelhandling](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) og [DNS-regelhandling](/configuration/dns/rule_action/).

Se [Migrer ældre særlige udgående forbindelser til regelhandlinger](/migration/#migrer-ældre-særlige-outbounds-til-regelhandlinger-migrate-legacy-special-outbounds-to-rule-actions), [Migrer ældre felter for indgående forbindelser til regelhandlinger](/migration/#migrer-ældre-inbound-felter-til-regelhandlinger-migrate-legacy-inbound-fields-to-rule-actions) og [Migrer ældre DNS-routingindstillinger til regelhandlinger](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) for at få hjælp til migrering.

**2**:

Det minder om præmatch i Surge.

Med de nye regelhandlinger kan du afvise forbindelser, før de etableres, med TCP RST (for TCP-forbindelser) eller ICMP “port unreachable” (for UDP-pakker). Det forbedrer kompatibiliteten med TUN.

Se [Regelhandling](/configuration/route/rule_action/).

**3**:

Når TUN-stakken `gvisor` er aktiveret, behøver den indgående forbindelse heller ikke at blive etableret, hvis den udgående forbindelse mislykkes, selv om anmodningen har passeret routingreglerne. Der svares i stedet med TCP RST.

**4**:

Routingindstillinger i DNS-routinghandlinger betragtes ikke længere som forældede. Se [DNS-routinghandling](/configuration/dns/rule_action/).

Du kan nu også konfigurere `udp_disable_domain_unmapping` og `udp_connect` i routinghandlingen. Se [Routinghandling](/configuration/route/rule_action/).

**5**:

I de grafiske klienter kan de nye routingregelelementer matche på netværkstypen (Wi-Fi, mobilnetværk osv.), om netværket er takseret efter forbrug, og om Lav datafunktion er slået til.

Se [Routingregel](/configuration/route/rule/), [DNS-routingregel](/configuration/dns/rule/) og [Headless-regel](/configuration/rule-set/headless-rule/).

**6**:

Det minder om strategien i Surge.

Med de nye indstillinger kan du oprette forbindelser via flere netværksgrænseflader, foretrække eller udelukkende bruge én type grænseflade og angive, hvor længe der skal gå, før der skiftes til andre grænseflader.

Se [Opkaldsfelter](/configuration/shared/dial/#network_strategy), [Regelhandling](/configuration/route/rule_action/#network_strategy) og [Routing](/configuration/route/#default_network_strategy).

**7**:

Se [DNS](/configuration/dns/#cache_capacity).

**8**:

Se [Regelhandling](/configuration/route/rule_action/#override_address) og [Migrer felter til tilsidesættelse af destinationen til routingindstillinger](/migration/#migrer-felter-til-tilsidesættelse-af-destination-til-routingindstillinger-migrate-destination-override-fields-to-route-options).

**9**:

Det nye WireGuard-slutpunkt kombinerer funktionerne til indgående og udgående trafik. Den gamle udgående forbindelse fjernes i sing-box 1.13.0.

Se [Slutpunkt](/configuration/endpoint/), [WireGuard-slutpunkt](/configuration/endpoint/wireguard/) og [Migrer felter for udgående WireGuard-forbindelser til routingindstillinger](/migration/#migrer-wireguard-outbound-til-slutpunkt-migrate-wireguard-outbound-to-endpoint).

**10**:

GSO aktiveres automatisk for udgående WireGuard-forbindelser og WireGuard-slutpunkter, når funktionen er tilgængelig. Se [Udgående WireGuard](/configuration/outbound/wireguard/#gso).

GSO er fjernet fra TUN. Se [Forældede funktioner](/deprecated/#gso-indstillingen-i-tun-gso-option-in-tun).

**11**:

Se [Regelhandling](/configuration/route/rule_action/#udp_timeout).

**12**:

Se [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Se [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Når `up_mbps` og `down_mbps` er angivet, forhindrer `ignore_client_bandwidth` i stedet klienter i at bruge BBR til overbelastningskontrol.

### 1.10.7

* Fejlrettelser og forbedringer

#### 1.11.0-beta.20

* Ændret, hvordan `ignore_client_bandwidth` fungerer i Hysteria2 **1**
* Fejlrettelser og forbedringer

**1**:

Når `up_mbps` og `down_mbps` er angivet, forhindrer `ignore_client_bandwidth` i stedet klienter i at bruge BBR til overbelastningskontrol.

Se [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Tilføjet understøttelse af portskift i Hysteria2 **1**
* Fejlrettelser og forbedringer

**1**:

Se [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Gjort det muligt at føje adressesæt til ruter for at medtage eller udelukke adresser **1**
* Fejlrettelser og forbedringer

**1**:

Når `auto_redirect` ikke er aktiveret, føjes `route[_exclude]_address_set` direkte til TUN-ruterne (svarer til `route[_exclude]_address`).

Bemærk, at funktionen **ikke virker i den grafiske Android-klient**, da Androids VpnService ikke kan håndtere et stort antal ruter (DeadSystemException). Den fungerer i alle kommandolinjeklienter og på Apple-platforme.

Se [route_address_set](/configuration/inbound/tun/#route_address_set) og [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Tilføjet kommandoen `rule-set merge`
* Fejlrettelser og forbedringer

#### 1.11.0-beta.3

* Tilføjet flere indstillinger for maskering i Hysteria2 **1**
* Fejlrettelser og forbedringer

**1**:

Se [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Opdateret quic-go til v0.48.2
* Fejlrettelser og forbedringer

#### 1.11.0-alpha.22

* Tilføjet en routingindstilling for UDP-timeout **1**
* Fejlrettelser og forbedringer

**1**:

Se [Regelhandling](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Tilføjet understøttelse af UDP GSO i WireGuard
* Gjort GSO adaptiv **1**

**1**:

GSO aktiveres automatisk for udgående WireGuard-forbindelser og WireGuard-slutpunkter, når funktionen er tilgængelig. Se [Udgående WireGuard](/configuration/outbound/wireguard/#gso).

GSO er fjernet fra TUN. Se [Forældede funktioner](/deprecated/#gso-indstillingen-i-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Opgraderet den udgående WireGuard-forbindelse til et slutpunkt **1**
* Fejlrettelser og forbedringer

**1**:

Det nye WireGuard-slutpunkt kombinerer funktionerne til indgående og udgående trafik. Den gamle udgående forbindelse fjernes i sing-box 1.13.0.

Se [Slutpunkt](/configuration/endpoint/), [WireGuard-slutpunkt](/configuration/endpoint/wireguard/) og [Migrer felter for udgående WireGuard-forbindelser til routingindstillinger](/migration/#migrer-wireguard-outbound-til-slutpunkt-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Tilføjet advarsler om forældede funktioner
* Rettet videresendelse af WebSocket-forbindelser via indgående HTTP- og mixed-forbindelser
* Fejlrettelser og forbedringer

#### 1.11.0-alpha.18

* Fejlrettelser og forbedringer

#### 1.11.0-alpha.16

* Tilføjet DNS-indstillingen `cache_capacity` **1**
* Tilføjet routingindstillingerne `override_address` og `override_port` **2**
* Fejlrettelser og forbedringer

**1**:

Se [DNS](/configuration/dns/#cache_capacity).

**2**:

Se [Regelhandling](/configuration/route/rule_action/#override_address) og [Migrer felter til tilsidesættelse af destinationen til routingindstillinger](/migration/#migrer-felter-til-tilsidesættelse-af-destination-til-routingindstillinger-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Forbedret oprettelse af forbindelser via flere netværk **1**
* Fejlrettelser og forbedringer

**1**:

De nye indstillinger giver dig mere fleksibilitet, når du konfigurerer netværksstrategien.

Se [Opkaldsfelter](/configuration/shared/dial/#network_strategy), [Regelhandling](/configuration/route/rule_action/#network_strategy) og [Routing](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Tilføjet mulighed for at oprette forbindelser via flere netværk **1**
* Fejlrettelser og forbedringer

**1**:

Det minder om strategien i Surge.

Med de nye indstillinger kan du oprette forbindelser via flere netværksgrænseflader, foretrække eller udelukkende bruge én type grænseflade og angive, hvor længe der skal gå, før der skiftes til andre grænseflader.

Se [Opkaldsfelter](/configuration/shared/dial/#network_strategy), [Regelhandling](/configuration/route/rule_action/#network_strategy) og [Routing](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Fejlrettelser og forbedringer

#### 1.11.0-alpha.12

* Integreret routingindstillinger i routinghandlinger **1**
* Tilføjet regelelementerne `network_type`, `network_is_expensive` og `network_is_constrainted` **2**
* Fejlrettelser og forbedringer

**1**:

Routingindstillinger i DNS-routinghandlinger betragtes ikke længere som forældede. Se [DNS-routinghandling](/configuration/dns/rule_action/).

Du kan nu også konfigurere `udp_disable_domain_unmapping` og `udp_connect` i routinghandlingen. Se [Routinghandling](/configuration/route/rule_action/).

**2**:

I de grafiske klienter kan de nye routingregelelementer matche på netværkstypen (Wi-Fi, mobilnetværk osv.), om netværket er takseret efter forbrug, og om Lav datafunktion er slået til.

Se [Routingregel](/configuration/route/rule/), [DNS-routingregel](/configuration/dns/rule/) og [Headless-regel](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Forbedret kompatibiliteten med TUN **1**
* Fejlrettelser og forbedringer

**1**:

Når TUN-stakken `gvisor` er aktiveret, behøver den indgående forbindelse heller ikke at blive etableret, hvis den udgående forbindelse mislykkes, selv om anmodningen har passeret routingreglerne. Der svares i stedet med TCP RST.

#### 1.11.0-alpha.7

* Introduceret regelhandlinger **1**

**1**:

De nye regelhandlinger erstatter ældre felter for indgående forbindelser og særlige felter for udgående forbindelser og kan bruges til præmatch **2**.

Se [Regel](/configuration/route/rule/), [Regelhandling](/configuration/route/rule_action/), [DNS-regel](/configuration/dns/rule/) og [DNS-regelhandling](/configuration/dns/rule_action/).

Se [Migrer ældre særlige udgående forbindelser til regelhandlinger](/migration/#migrer-ældre-særlige-outbounds-til-regelhandlinger-migrate-legacy-special-outbounds-to-rule-actions), [Migrer ældre felter for indgående forbindelser til regelhandlinger](/migration/#migrer-ældre-inbound-felter-til-regelhandlinger-migrate-legacy-inbound-fields-to-rule-actions) og [Migrer ældre DNS-routingindstillinger til regelhandlinger](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) for at få hjælp til migrering.

**2**:

Det minder om præmatch i Surge.

Med de nye regelhandlinger kan du afvise forbindelser, før de etableres, med TCP RST (for TCP-forbindelser) eller ICMP “port unreachable” (for UDP-pakker). Det forbedrer kompatibiliteten med TUN.

Se [Regelhandling](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Opdateret quic-go til v0.48.1
* Rettet indstillingen af gatewayen til TUN
* Fejlrettelser og forbedringer

#### 1.11.0-alpha.2

* Tilføjet advarsler ved brug af forældede funktioner
* Fejlrettelser og forbedringer

#### 1.11.0-alpha.1

* Opdateret quic-go til v0.48.0
* Fejlrettelser og forbedringer

### 1.10.1

* Fejlrettelser og forbedringer

### 1.10.0

Vigtige ændringer siden 1.9

* Introduceret automatisk omdirigering **1**
* Tilføjet understøttelse af AdGuard DNS Filter **2**
* Samlet adressefelterne for TUN **3**
* Tilføjet mulighed for at tilpasse `auto-route` og `auto-redirect` **4**
* Fjernet understøttelsen af go1.18 og go1.19 **5**
* Tilføjet understøttelse af afsluttende kommaer i JSON-konfigurationen
* Forbedret protokolregistreringen **6**
* Tilføjet den nye regelsættype `inline` **7**
* Tilføjet indstillinger for adgangskontrol til Clash API **8**
* Tilføjet regelelementet `rule_set_ip_cidr_accept_empty` til filtrering af DNS-adresser **9**
* Tilføjet understøttelse af automatisk genindlæsning af lokale regelsæt
* Opdateret brugen af fsnotify **10**
* Tilføjet understøttelse af IP-adresser i kommandoen `rule-set match`
* Tilføjet kommandoen `rule-set decompile`
* Tilføjet regelelementet `process_path_regex`
* Opdateret uTLS til v1.6.7 **11**
* Optimeret hukommelsesforbruget for regelsæt **12**

**1**:

Med den nye funktion til automatisk omdirigering kan TUN selv konfigurere omdirigering af forbindelser for at forbedre proxyens ydeevne.

Når automatisk omdirigering er aktiveret, kan de nye indstillinger for ruteadressesæt automatisk føje CIDR-regler for destinationens IP-adresse fra et bestemt regelsæt til firewallen.

Afhængigt af indstillingerne går trafik til angivne eller ikke-angivne destinationer uden om sing-box-ruterne for at forbedre ydeevnen (f.eks. ved at bevare routerens hardwareaflastning af direkte trafik).

Se [TUN](/configuration/inbound/tun).

**2**:

Med den nye funktion kan du bruge filterlister fra AdGuard DNS Filter i sing-box uden AdGuard Home.

Se [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Se [Migrering](/migration/#tun-adressefelter-er-flettet-sammen-tun-address-fields-are-merged).

**4**:

Se [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) og [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.10.0 mindst Go 1.20.

**6**:

Tilføjet registrering af BitTorrent, DTLS, RDP og SSH.

QUIC-registreringen kan nu udtrække servernavnet korrekt fra Chromium-anmodninger og genkende almindelige QUIC-klienter, herunder Chromium, Safari, Firefox og quic-go (inklusive uquic, der udgiver sig for at være Chrome).

**7**:

Med den nye [regelsættype](/configuration/rule-set/) inline, som også er blevet standardtypen, kan du skrive headless-regler direkte uden at oprette en regelsætfil.

**8**:

Med de nye indstillinger for adgangskontrol kan du give Clash-kontrolpaneler adgang til Clash API på lokalnetværket. Du kan også selv vælge, hvilke websteder der må tilgå API’et, i stedet for at give alle adgang.

Se [Clash API](/configuration/experimental/clash-api/).

**9**:

Se [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box bruger nu fsnotify korrekt og fortsætter overvågningen, hvis målfilen slettes eller genskabes ved omdøbning (f.eks. med `mv`).

Det gælder alle stiindstillinger, der understøtter genindlæsning, herunder `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` og `rule_set.path`.

**11**:

Nogle ældre Chrome-fingeraftryk er fjernet. I stedet bruges standardfingeraftrykket for Chrome. Se [uTLS](/configuration/shared/tls#utls).

**12**:

Se [Kildeformat](/configuration/rule-set/source-format/#version).

### 1.9.7

* Fejlrettelser og forbedringer

#### 1.10.0-beta.11

* Opdateret uTLS til v1.6.7 **1**

**1**:

Nogle ældre Chrome-fingeraftryk er fjernet. I stedet bruges standardfingeraftrykket for Chrome. Se [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Tilføjet regelelementet `process_path_regex`
* Fejlrettelser og forbedringer

_De selvstændige macOS-versioner af sing-box (>=1.9.5/<1.10.0-beta.11) fejler nu uden fejlmeddelelse. For at de kan starte, skal du manuelt give systemudvidelsen **Fuld adgang til disk**. Det skyldes sandsynligvis en ændring i Apples sikkerhedspolitik. Vi vil gøre brugerne opmærksomme på det i kommende versioner._

### 1.9.6

* Fejlrettelser og forbedringer

### 1.9.5

* Opdateret quic-go til v0.47.0
* Rettet manglende domæneopslag ved oprettelse af direkte forbindelser
* Rettet manglende fejlmelding ved læsning af en tom DNS-cache
* Rettet kompilering med go1.23
* Rettet protokolregistrering i datastrømme
* Rettet forkert omdirigering i clash-api
* Rettet en lækage af hændelseskanaler i WireGuard
* Rettet en fejl, hvor cachelagrede forbindelser ignorerede tidsfrister for læsning
* Rettet en fejl, hvor Windows valgte en afbrudt netværksgrænseflade som standard
* Opdateret pakke-id’er for klienterne til Apple-platforme **1**

**1**:

Se [Migrering](/migration/#opdateringer-af-bundle-identifier-i-klienter-til-apple-platforme-bundle-identifier-updates-in-apple-platform-clients).

Vi arbejder stadig på at få alle sing-box-apps tilbage i App Store og forventer at være færdige inden for en uge. SFI er allerede tilgængelig i App Store og de øvrige apps i TestFlight.

#### 1.10.0-beta.8

* Fejlrettelser og forbedringer

_Med hjælp fra en bruger på nettet er vi ved at få sing-box-apps tilbage i App Store. Vi forventer at være færdige inden for en måned. TestFlight er allerede tilgængelig._

#### 1.10.0-beta.7

* Opdateret quic-go til v0.47.0
* Fejlrettelser og forbedringer

#### 1.10.0-beta.6

* Tilføjet registrering af RDP-trafik
* Fejlrettelser og forbedringer

#### 1.10.0-beta.5

* Tilføjet understøttelse af PNA i [Clash API](/configuration/experimental/clash-api/)
* Fejlrettelser og forbedringer

#### 1.10.0-beta.3

* Tilføjet registrering af SSH-trafik
* Fejlrettelser og forbedringer

#### 1.10.0-beta.2

* Kompileret med go1.23
* Fejlrettelser og forbedringer

### 1.9.4

* Opdateret quic-go til v0.46.0
* Opdateret BBR-overbelastningskontrol i Hysteria2
* Filtrerer nu ipv4hint og ipv6hint i HTTPS-poster efter domænestrategien
* Rettet et nedbrud ved brug af procesregler på Android
* Rettet en fejl, hvor adressefiltreringsregler accepterede forespørgsler, der ikke gjaldt IP-adresser
* Rettet UDP-serveren for indgående Shadowsocks AEAD-forbindelser med flere brugere
* Rettet standardlisten over protokoller til forhandling i V2Ray QUIC-transporten
* Rettet standardværdien for slutporten i indstillinger for portintervaller
* Rettet nulstilling af V2Ray-transporter
* Rettet en panikfejl, der opstod, når et regelsæt genererede dubletter af nøgler for `domain_suffix`
* Rettet en lækage af UDP-forbindelser ved protokolregistrering
* Fejlrettelser og forbedringer

_På grund af problemer med vores Apple-udviklerkonto kan sing-box-apps til Apple-platforme midlertidigt hverken hentes eller opdateres. Hvis din virksomhed eller organisation vil hjælpe os tilbage i App Store, så [kontakt os](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Opdateret quic-go til v0.46.0
* Fejlrettelser og forbedringer

#### 1.10.0-alpha.25

* Tilføjet understøttelse af AdGuard DNS Filter **1**

**1**:

Med den nye funktion kan du bruge filterlister fra AdGuard DNS Filter i sing-box uden AdGuard Home.

Se [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Tilføjet understøttelse af Chromium ved registrering af QUIC-trafik
* Tilføjet identifikation af klienttypen ved registrering af QUIC-trafik **1**
* Fejlrettelser og forbedringer

**1**:

QUIC-registreringen kan nu udtrække servernavnet korrekt fra Chromium-anmodninger og genkende almindelige QUIC-klienter, herunder Chromium, Safari, Firefox og quic-go (inklusive uquic, der udgiver sig for at være Chrome).

Se [Protokolregistrering](/configuration/route/sniff/) og [Routingregel](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimeret hukommelsesforbruget for regelsæt **1**
* Fejlrettelser og forbedringer

**1**:

Se [Kildeformat](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Tilføjet registrering af DTLS-trafik
* Fejlrettelser og forbedringer

#### 1.10.0-alpha.19

* Tilføjet kommandoen `rule-set decompile`
* Tilføjet understøttelse af IP-adresser i kommandoen `rule-set match`
* Fejlrettelser og forbedringer

#### 1.10.0-alpha.18

* Tilføjet den nye regelsættype `inline` **1**
* Tilføjet understøttelse af automatisk genindlæsning af lokale regelsæt
* Opdateret brugen af fsnotify **2**
* Fejlrettelser og forbedringer

**1**:

Med den nye [regelsættype](/configuration/rule-set/) inline, som også er blevet standardtypen, kan du skrive headless-regler direkte uden at oprette en regelsætfil.

**2**:

sing-box bruger nu fsnotify korrekt og fortsætter overvågningen, hvis målfilen slettes eller genskabes ved omdøbning (f.eks. med `mv`).

Det gælder alle stiindstillinger, der understøtter genindlæsning, herunder `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` og `rule_set.path`.

#### 1.10.0-alpha.17

* En række kaotiske ændringer **1**
* Omdøbt regelelementerne `rule_set_ipcidr_match_source` **2**
* Tilføjet regelelementet `rule_set_ip_cidr_accept_empty` til filtrering af DNS-adresser **3**
* Opdateret quic-go til v0.45.1
* Fejlrettelser og forbedringer

**1**:

Der kan være funktioner, der er gået i stykker. Meld gerne de problemer, du støder på i denne version.

**2**:

Regelelementet `rule_set_ipcidr_match_source` i routing- og DNS-regler er omdøbt til `rule_set_ip_cidr_match_source`. Det gamle navn fjernes i sing-box 1.11.0.

**3**:

Se [DNS-regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Tilføjet mulighed for at tilpasse `auto-route` og `auto-redirect` **1**
* Fejlrettelser og forbedringer

**1**:

Se [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) og [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Samlet adressefelterne for TUN **1**
* Tilføjet understøttelse af ruteadressesæt ved automatisk omdirigering **2**

**1**:

Se [Migrering](/migration/#tun-adressefelter-er-flettet-sammen-tun-address-fields-are-merged).

**2**:

Den nye funktion gør det muligt automatisk at føje CIDR-regler for destinationens IP-adresse fra de angivne regelsæt til firewallen.

Afhængigt af indstillingerne går trafik til angivne eller ikke-angivne destinationer uden om sing-box-ruterne for at forbedre ydeevnen (f.eks. ved at bevare routerens hardwareaflastning af direkte trafik).

Se [route_address_set](/configuration/inbound/tun/#route_address_set) og [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Rettet en fejl, hvor automatisk omdirigering konfigurerede forward-kæden i nftables forkert
* Fejlrettelser og forbedringer

### 1.9.3

* Fejlrettelser og forbedringer

#### 1.10.0-alpha.10

* Fejlrettelser og forbedringer

### 1.9.2

* Fejlrettelser og forbedringer

#### 1.10.0-alpha.8

* Fjernet understøttelsen af go1.18 og go1.19 **1**
* Opdateret quic-go til v0.45.0
* Opdateret BBR-overbelastningskontrol i Hysteria2
* Fejlrettelser og forbedringer

**1**:

Af hensyn til vedligeholdelsen kræver kompilering af sing-box 1.10.0 mindst Go 1.20.

### 1.9.1

* Fejlrettelser og forbedringer

#### 1.10.0-alpha.7

* Fejlrettelser og forbedringer

#### 1.10.0-alpha.5

* Forbedret automatisk omdirigering **1**

**1**:

Tilføjet understøttelse af nftables og omdirigering af DNS-trafik.

Indgående TUN-forbindelser med `auto_route` og `auto_redirect` fungerer nu som forventet på routere **uden manuel indgriben**.

#### 1.10.0-alpha.4

* Rettet automatisk omdirigering **1**
* Forbedret automatisk routing på Linux **2**

**1**:

Indgående TUN-forbindelser med `auto_route` og `auto_redirect` fungerer nu som forventet på routere.

**2**:

Indgående TUN-forbindelser med `auto_route` og `strict_route` fungerer nu som forventet på routere og servere, men brugen af [exclude_interface](/configuration/inbound/tun/#exclude_interface) skal opdateres.

#### 1.10.0-alpha.2

* Flyttet automatisk omdirigering til TUN **1**
* Fejlrettelser og forbedringer

**1**:

Tilføjet understøttelse af Linux.

Se [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Tilføjet understøttelse af afsluttende kommaer i JSON-konfigurationen
* Tilføjet enkel automatisk omdirigering på Android **1**
* Tilføjet registrering af BitTorrent-trafik **2**

**1**:

Det gør det muligt at bruge indgående redirect-forbindelser i sing-box-klienten til Android og konfigurerer automatisk omdirigering af TCP over IPv4 via su.

Det kan måske lindre symptomerne hos nogle af de personer med OCD, der mener, at omdirigering sparer strøm i forhold til systemets HTTP-proxy.

Se [Omdirigering](/configuration/inbound/redirect/).

**2**:

Se [Protokolregistrering](/configuration/route/sniff/).

### 1.9.0

* Fejlrettelser og forbedringer

Vigtige ændringer siden 1.8

* Ændret, hvordan `domain_suffix` fungerer **1**
* Ændret formatet for `process_path` på Windows **2**
* Tilføjet DNS-regelelementer til adressefiltrering **3**
* Tilføjet understøttelse af DNS-indstillinger for `client-subnet` **4**
* Tilføjet understøttelse af cachelagring af afviste DNS-svar **5**
* Tilføjet indstillingerne `bypass_domain` og `search_domain` for platformens HTTP-proxy **6**
* Tilføjet det manglende element `rule_set_ipcidr_match_source` i DNS-regler **7**
* Tilføjet håndtering af strømstyringshændelser på Windows
* Cachen for DNS-transporten fake-ip er nu altid slået fra, når `dns.independent_cache` er deaktiveret
* Forbedret afkortning af DNS-svar
* Opdateret Hysteria-protokollen
* Opdateret quic-go til v0.43.1
* Opdateret gVisor til 20240422.0
* Begrænset virkningen af TunnelVision-angreb **8**

**1**:

Se [Migrering](/migration/#opdatering-af-adfærd-for-domain_suffix-domain_suffix-behavior-update).

**2**:

Se [Migrering](/migration/#formatopdatering-for-process_path-på-windows-process_path-format-update-on-windows).

**3**:

Med den nye DNS-funktion kan du mere præcist lade trafik til kinesiske websteder gå uden om proxyen ved hjælp af **DNS-lækager**. Brug ikke ukrypteret lokal DNS med denne metode.

Se [Ældre felter til adressefiltrering](/configuration/dns/rule#ældre-adressefilterfelter-legacy-address-filter-fields).

[Klienteksemplet](/manual/proxy/client#trafikomgåelse-til-kinesiske-brugere-traffic-bypass-usage-for-chinese-users) er opdateret.

**4**:

Se [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) og [DNS-regler](/configuration/dns/rule).

Med denne funktion lækkes der ikke længere DNS-forespørgsler i det scenarie, der blev beskrevet i `alpha.1`. Derfor er [klienteksemplet](/manual/proxy/client#trafikomgåelse-til-kinesiske-brugere-traffic-bypass-usage-for-chinese-users) opdateret.

**5**:

Med den nye funktion kan du gemme resultaterne af kontroller med [ældre felter til adressefiltrering](/configuration/dns/rule/#ældre-adressefilterfelter-legacy-address-filter-fields) i cachen, indtil de udløber.

**6**:

Se indgående [TUN](/configuration/inbound/tun)-forbindelser.

**7**:

Se [DNS-regel](/configuration/dns/rule/).

**8**:

Se [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Fejlrettelser og forbedringer

#### 1.9.0-rc.20

* Prioriteret `*_route_address` ved automatisk routing på Linux
* Rettet `*_route_address` ved automatisk routing på Darwin

#### 1.8.14

* Rettet en panikfejl i Hysteria2
* Fejlrettelser og forbedringer

#### 1.9.0-rc.18

* Tilføjet understøttelse af brugerdefinerede præfikser i indstillingerne for EDNS0-klientundernet
* Rettet et nedbrud i Hysteria2
* Rettet en fejl, hvor data i `store_rdrc` blev beskadiget
* Opdateret quic-go til v0.43.1
* Fejlrettelser og forbedringer

#### 1.9.0-rc.16

* Begrænset virkningen af TunnelVision-angreb **1**
* Fejlrettelser og forbedringer

**1**:

Se [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Fejlrettelser og forbedringer

#### 1.8.13

* Rettet adressetilknytning i fake-ip
* Fejlrettelser og forbedringer

#### 1.9.0-rc.14

* Fejlrettelser og forbedringer

#### 1.9.0-rc.13

* Opdateret Hysteria-protokollen
* Opdateret quic-go til v0.43.0
* Opdateret gVisor til 20240422.0
* Fejlrettelser og forbedringer

#### 1.8.12

* Vi har nu officielle pakkearkiver til APT og DNF **1**
* Rettet pakkernes MTU for QUIC-protokoller
* Fejlrettelser og forbedringer

**1**:

Både stabile versioner og betaversioner er inkluderet. Se <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Fejlrettelser og forbedringer

#### 1.8.11

* Fejlrettelser og forbedringer

#### 1.8.10

* Fejlrettelser og forbedringer

#### 1.9.0-beta.17

* Opdateret `quic-go` til v0.42.0
* Fejlrettelser og forbedringer

#### 1.9.0-beta.16

* Fejlrettelser og forbedringer

_Apple har midlertidigt blokeret vores distribution via TestFlight (muligvis på grund af for mange betaversioner). Du kan derfor i øjeblikket hverken tilmelde dig testen eller installere eller opdatere betaversionen af sing-box-appen. Vent, mens sagen behandles._

#### 1.9.0-beta.14

* Opdateret gVisor til 20240212.0-65-g71212d503
* Fejlrettelser og forbedringer

#### 1.8.9

* Fejlrettelser og forbedringer

#### 1.8.8

* Fejlrettelser og forbedringer

#### 1.9.0-beta.7

* Fejlrettelser og forbedringer

#### 1.9.0-beta.6

* Rettet DNS-regelelementer til adressefiltrering **1**
* Rettet en fejl, hvor den udgående DNS-forbindelse svarede med forkerte data
* Fejlrettelser og forbedringer

**1**:

Rettet en fejl, hvor en DNS-regel til adressefiltrering i visse tilfælde førte til en fejlagtig afvisning. Hvis du har aktiveret `store_rdrc` for at gemme resultater, bør du overveje at rydde cachefilen.

#### 1.8.7

* Fejlrettelser og forbedringer

#### 1.9.0-alpha.15

* Fejlrettelser og forbedringer

#### 1.9.0-alpha.14

* Forbedret afkortning af DNS-svar
* Fejlrettelser og forbedringer

#### 1.9.0-alpha.13

* Fejlrettelser og forbedringer

#### 1.8.6

* Fejlrettelser og forbedringer

#### 1.9.0-alpha.12

* Tilføjet håndtering af strømstyringshændelser på Windows
* Cachen for DNS-transporten fake-ip er nu altid slået fra, når `dns.independent_cache` er deaktiveret
* Fejlrettelser og forbedringer

#### 1.9.0-alpha.11

* Tilføjet det manglende element `rule_set_ipcidr_match_source` i DNS-regler **1**
* Fejlrettelser og forbedringer

**1**:

Se [DNS-regel](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Tilføjet indstillingerne `bypass_domain` og `search_domain` for platformens HTTP-proxy **1**
* Fejlrettelser og forbedringer

**1**:

Se indgående [TUN](/configuration/inbound/tun)-forbindelser.

#### 1.9.0-alpha.8

* Tilføjet understøttelse af cachelagring af afviste DNS-svar **1**
* Fejlrettelser og forbedringer

**1**:

Med den nye funktion kan du gemme resultaterne af kontroller med [ældre felter til adressefiltrering](/configuration/dns/rule/#ældre-adressefilterfelter-legacy-address-filter-fields) i cachen, indtil de udløber.

#### 1.9.0-alpha.7

* Opdateret gVisor til 20240206.0
* Fejlrettelser og forbedringer

#### 1.9.0-alpha.6

* Fejlrettelser og forbedringer

#### 1.9.0-alpha.3

* Opdateret `quic-go` til v0.41.0
* Fejlrettelser og forbedringer

#### 1.9.0-alpha.2

* Tilføjet understøttelse af DNS-indstillinger for `client-subnet` **1**
* Fejlrettelser og forbedringer

**1**:

Se [DNS](/configuration/dns), [DNS-server](/configuration/dns/server) og [DNS-regler](/configuration/dns/rule).

Med denne funktion lækkes der ikke længere DNS-forespørgsler i det scenarie, der blev beskrevet i `alpha.1`. Derfor er [klienteksemplet](/manual/proxy/client#trafikomgåelse-til-kinesiske-brugere-traffic-bypass-usage-for-chinese-users) opdateret.

#### 1.9.0-alpha.1

* Ændret, hvordan `domain_suffix` fungerer **1**
* Ændret formatet for `process_path` på Windows **2**
* Tilføjet DNS-regelelementer til adressefiltrering **3**

**1**:

Se [Migrering](/migration/#opdatering-af-adfærd-for-domain_suffix-domain_suffix-behavior-update).

**2**:

Se [Migrering](/migration/#formatopdatering-for-process_path-på-windows-process_path-format-update-on-windows).

**3**:

Med den nye DNS-funktion kan du mere præcist lade trafik til kinesiske websteder gå uden om proxyen ved hjælp af **DNS-lækager**. Brug ikke ukrypteret lokal DNS med denne metode.

Se [Ældre felter til adressefiltrering](/configuration/dns/rule#ældre-adressefilterfelter-legacy-address-filter-fields).

[Klienteksemplet](/manual/proxy/client#trafikomgåelse-til-kinesiske-brugere-traffic-bypass-usage-for-chinese-users) er opdateret.

#### 1.8.5

* Fejlrettelser og forbedringer

#### 1.8.4

* Fejlrettelser og forbedringer

#### 1.8.2

* Fejlrettelser og forbedringer

#### 1.8.1

* Fejlrettelser og forbedringer

### 1.8.0

* Fejlrettelser og forbedringer

Vigtige ændringer siden 1.7

* Flyttet cachefilens indstillinger fra Clash API til en selvstændig sektion **1**
* Introduceret [regelsæt](/configuration/rule-set/) **2**
* Tilføjet kommandoerne `sing-box geoip`, `sing-box geosite` og `sing-box rule-set` **3**
* Gjort det muligt at indlejre logiske regler **4**
* Gjort `source_ip_is_private` og `ip_is_private` til selvstændige regler **5**
* Tilføjet kontekst til fejlmeddelelser ved afkodning af JSON **6**
* Afviser nu interne fake-ip-forespørgsler **7**
* Tilføjet understøttelse af GSO i systemgrænsefladerne for TUN og WireGuard **8**
* Tilføjet `idle_timeout` for udgående URLTest-forbindelser **9**
* Tilføjet enkel registrering af loopback
* Optimeret hukommelsesforbruget for inaktive forbindelser
* Opdateret uTLS til 1.5.4 **10**
* Opdateret afhængigheder **11**

**1**:

Se [Cachefil](/configuration/experimental/cache-file/) og [Migrering](/migration/#migrer-cachefil-fra-clash-api-til-selvstændige-indstillinger-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Regelsæt er selvstændige samlinger af regler, der kan kompileres til binærfiler for at forbedre ydeevnen. Sammenlignet med de ældre GeoIP- og Geosite-ressourcer kan de indeholde flere typer regler, indlæses hurtigere, bruge mindre hukommelse og opdateres automatisk.

Se [Routing#rule_set](/configuration/route/#rule_set), [Routingregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regelsæt](/configuration/rule-set/), [Kildeformat](/configuration/rule-set/source-format/) og [Headless-regel](/configuration/rule-set/headless-rule/).

Se [Migrer GeoIP til regelsæt](/migration/#migrer-geoip-til-regelsæt-migrate-geoip-to-rule-sets) og [Migrer Geosite til regelsæt](/migration/#migrer-geosite-til-regelsæt-migrate-geosite-to-rule-sets) for at få hjælp til migrering af GEO-ressourcer.

**3**:

De nye kommandoer administrerer GeoIP-, Geosite- og regelsætressourcer og hjælper dig med at migrere GEO-ressourcer til regelsæt.

**4**:

Logiske regler kan nu indlejres i hinanden i routingregler, DNS-regler og den nye headless-regel.

**5**:

Landet `private` har aldrig eksisteret i GeoIP. Funktionen var implementeret internt i V2Ray. Da GeoIP er forældet, har vi gjort denne regel selvstændig. Se [Migrering](/migration/#migrer-geoip-til-regelsæt-migrate-geoip-to-rule-sets).

**6**:

Fejl ved fortolkning af JSON indeholder nu stien til den aktuelle nøgle. Det gælder kun ved kompilering med Go 1.21 eller nyere.

**7**:

Alle interne DNS-forespørgsler springer nu DNS-regler over, hvor `server` er af typen `fakeip`, og standard-DNS-serveren kan ikke længere være `fakeip`.

Ændringen skal forhindre forkert brug og kræver normalt ingen handling.

**8**:

Se indgående [TUN](/configuration/inbound/tun/)- og udgående [WireGuard](/configuration/outbound/wireguard/)-forbindelser.

**9**:

Når URLTest har været inaktiv i et vist tidsrum, sættes den planlagte måling af svartiden på pause.

**10**:

Tilføjet flere nye [fingeraftryk](/configuration/shared/tls#utls). Fra og med denne udgivelse kræver uTLS desuden mindst Go 1.20.

**11**:

Opdateret `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` og `wireguard-go` til de nyeste versioner, `quic-go` til `0.40.1` og `gvisor` til `20231204.0`

#### 1.8.0-rc.11

* Fejlrettelser og forbedringer

#### 1.7.8

* Fejlrettelser og forbedringer

#### 1.8.0-rc.10

* Fejlrettelser og forbedringer

#### 1.7.7

* Rettet valideringen af `path` i V2Ray-transporter **1**
* Fejlrettelser og forbedringer

**1**:

Se [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Fejlrettelser og forbedringer

#### 1.8.0-rc.3

* Rettet valideringen af `path` i V2Ray-transporter **1**
* Fejlrettelser og forbedringer

**1**:

Se [V2Ray-transport](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Fejlrettelser og forbedringer

#### 1.8.0-rc.1

* Fejlrettelser og forbedringer

#### 1.8.0-beta.9

* Tilføjet enkel registrering af loopback
* Fejlrettelser og forbedringer

#### 1.7.5

* Fejlrettelser og forbedringer

#### 1.8.0-alpha.17

* Tilføjet understøttelse af GSO i systemgrænsefladerne for TUN og WireGuard **1**
* Opdateret uTLS til 1.5.4 **2**
* Opdateret afhængigheder **3**
* Fejlrettelser og forbedringer

**1**:

Se indgående [TUN](/configuration/inbound/tun/)- og udgående [WireGuard](/configuration/outbound/wireguard/)-forbindelser.

**2**:

Tilføjet flere nye [fingeraftryk](/configuration/shared/tls#utls). Fra og med denne udgivelse kræver uTLS desuden mindst Go 1.20.

**3**:

Opdateret `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` og `wireguard-go` til de nyeste versioner og `gvisor` til `20231204.0`

Det kan få noget til at gå i stykker. Held og lykke!

#### 1.7.4

* Fejlrettelser og forbedringer

_På grund af den lange ventetid udgiver vi denne version uden at afvente godkendelse i Apples App Store. Opdateringer til Apple-platforme bliver derfor forsinkede._

#### 1.8.0-alpha.16

* Fejlrettelser og forbedringer

#### 1.8.0-alpha.15

* En række kaotiske ændringer **1**
* Fejlrettelser og forbedringer

**1**:

Ændringen skal optimere hukommelsesforbruget for inaktive forbindelser og kan påvirke følgende protokoller.

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-proxyserver | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksing | ✗ | ✓ |
| Almindelig TLS (Trojan/VLESS uden ekstra underprotokoller) | ✓ | /                |
| Andre protokoller | ✗ | ✗ |

Samtidig kan alt, hvad der hidtil har virket, være gået i stykker. Meld gerne de problemer, du støder på i denne version.

#### 1.8.0-alpha.13

* Fejlrettelser og forbedringer

#### 1.8.0-alpha.10

* Tilføjet `idle_timeout` for udgående URLTest-forbindelser **1**
* Fejlrettelser og forbedringer

**1**:

Når URLTest har været inaktiv i et vist tidsrum, sættes den planlagte måling af svartiden på pause.

#### 1.7.2

* Fejlrettelser og forbedringer

#### 1.8.0-alpha.8

* Tilføjet kontekst til fejlmeddelelser ved afkodning af JSON **1**
* Afviser nu interne fake-ip-forespørgsler **2**
* Fejlrettelser og forbedringer

**1**:

Fejl ved fortolkning af JSON indeholder nu stien til den aktuelle nøgle. Det gælder kun ved kompilering med Go 1.21 eller nyere.

**2**:

Alle interne DNS-forespørgsler springer nu DNS-regler over, hvor `server` er af typen `fakeip`, og standard-DNS-serveren kan ikke længere være `fakeip`.

Ændringen skal forhindre forkert brug og kræver normalt ingen handling.

#### 1.8.0-alpha.7

* Fejlrettelser og forbedringer

#### 1.7.1

* Fejlrettelser og forbedringer

#### 1.8.0-alpha.6

* Rettet logikken for matchning af regelsæt **1**
* Fejlrettelser og forbedringer

**1**:

Reglerne i regelelementet `rule_set` kan nu logisk betragtes som en del af den regel, der bruger regelsættene, i stedet for altid at følge en streng OG-logik.

#### 1.8.0-alpha.5

* Parallel initialisering af regelsæt
* Gjort `source_ip_is_private` og `ip_is_private` til selvstændige regler **1**

**1**:

Landet `private` har aldrig eksisteret i GeoIP. Funktionen var implementeret internt i V2Ray. Da GeoIP er forældet, har vi gjort denne regel selvstændig. Se [Migrering](/migration/#migrer-geoip-til-regelsæt-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Flyttet cachefilens indstillinger fra Clash API til en selvstændig sektion **1**
* Introduceret [regelsæt](/configuration/rule-set/) **2**
* Tilføjet kommandoerne `sing-box geoip`, `sing-box geosite` og `sing-box rule-set` **3**
* Gjort det muligt at indlejre logiske regler **4**

**1**:

Se [Cachefil](/configuration/experimental/cache-file/) og [Migrering](/migration/#migrer-cachefil-fra-clash-api-til-selvstændige-indstillinger-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Regelsæt er selvstændige samlinger af regler, der kan kompileres til binærfiler for at forbedre ydeevnen. Sammenlignet med de ældre GeoIP- og Geosite-ressourcer kan de indeholde flere typer regler, indlæses hurtigere, bruge mindre hukommelse og opdateres automatisk.

Se [Routing#rule_set](/configuration/route/#rule_set), [Routingregel](/configuration/route/rule/), [DNS-regel](/configuration/dns/rule/), [Regelsæt](/configuration/rule-set/), [Kildeformat](/configuration/rule-set/source-format/) og [Headless-regel](/configuration/rule-set/headless-rule/).

Se [Migrer GeoIP til regelsæt](/migration/#migrer-geoip-til-regelsæt-migrate-geoip-to-rule-sets) og [Migrer Geosite til regelsæt](/migration/#migrer-geosite-til-regelsæt-migrate-geosite-to-rule-sets) for at få hjælp til migrering af GEO-ressourcer.

**3**:

De nye kommandoer administrerer GeoIP-, Geosite- og regelsætressourcer og hjælper dig med at migrere GEO-ressourcer til regelsæt.

**4**:

Logiske regler kan nu indlejres i hinanden i routingregler, DNS-regler og den nye headless-regel.

### 1.7.0

* Fejlrettelser og forbedringer

Vigtige ændringer siden 1.6

* Tilføjet [understøttelse af at udelukke ruter](/configuration/inbound/tun/) for indgående TUN-forbindelser
* Tilføjet [lytteindstillingen](/configuration/shared/listen/) `udp_disable_domain_unmapping` for indgående forbindelser **1**
* Tilføjet understøttelse af [V2Ray-transporten HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Flyttet serverne til multipleksing og UoT til den indgående side **3**
* Tilføjet understøttelse af TCP Brutal ved multipleksing **4**
* Tilføjet routing- og DNS-reglerne `wifi_ssid` og `wifi_bssid` **5**
* Opdateret quic-go til v0.40.0
* Opdateret gVisor til 20231113.0

**1**:

Når funktionen er aktiveret, indeholder svaret på UDP-proxyanmodninger til et domæne pakkens oprindelige adresse i stedet for det tilknyttede domæne.

Indstillingen sikrer kompatibilitet med klienter som Surge, der ikke kan modtage UDP-pakker med domæneadresser.

**2**:

Indført i V2Ray 5.10.0.

Den nye HTTPUpgrade-transport har bedre ydeevne end WebSocket og egner sig bedre til misbrug af CDN’er.

**3**:

Fra og med 1.7.0 er multipleksing ikke længere aktiveret som standard og skal slås til udtrykkeligt i indstillingerne for indgående forbindelser.

**4**

Hysterias Brutal-algoritme til overbelastningskontrol i TCP. Der skal installeres et kernemodul på Linux-serveren. Læs mere under [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Understøttes kun i de grafiske klienter på Android og Apple-platforme.

#### 1.7.0-rc.3

* Fejlrettelser og forbedringer

#### 1.6.7

* macOS – Tilføjet en knap til at afinstallere systemudvidelsen i den selvstændige grafiske klient
* Rettet manglende brugerkontekst for UDP på indgående TUIC- og Hysteria2-forbindelser
* Fejlrettelser og forbedringer

#### 1.7.0-rc.2

* Rettet manglende brugerkontekst for UDP på indgående TUIC- og Hysteria2-forbindelser
* macOS – Tilføjet en knap til at afinstallere systemudvidelsen i den selvstændige grafiske klient

#### 1.6.6

* Fejlrettelser og forbedringer

#### 1.7.0-rc.1

* Fejlrettelser og forbedringer

#### 1.7.0-beta.5

* Opdateret gVisor til 20231113.0
* Fejlrettelser og forbedringer

#### 1.7.0-beta.4

* Tilføjet routing- og DNS-reglerne `wifi_ssid` og `wifi_bssid` **1**
* Fejlrettelser og forbedringer

**1**:

Understøttes kun i de grafiske klienter på Android og Apple-platforme.

#### 1.7.0-beta.3

* Rettet en fejl, hvor en TTL på nul fejlagtigt blev nulstillet
* Fejlrettelser og forbedringer

#### 1.6.5

* Rettet et nedbrud ved mislykket godkendelse af indgående TUIC-forbindelser
* Fejlrettelser og forbedringer

#### 1.7.0-beta.2

* Rettet et nedbrud ved mislykket godkendelse af indgående TUIC-forbindelser
* Opdateret quic-go til v0.40.0
* Fejlrettelser og forbedringer

#### 1.6.4

* Fejlrettelser og forbedringer

#### 1.7.0-beta.1

* Fejlrettelser og forbedringer

#### 1.6.3

* iOS og Android – Rettet automatisk opdatering af profiler
* Fejlrettelser og forbedringer

#### 1.7.0-alpha.11

* iOS og Android – Rettet automatisk opdatering af profiler
* Fejlrettelser og forbedringer

#### 1.7.0-alpha.10

* Rettet en fejl, der forhindrede tcp-brutal i at fungere med TLS
* Rettet en fejl, hvor Android-klienten i visse tilfælde ikke lukkede
* Fejlrettelser og forbedringer

#### 1.6.2

* Fejlrettelser og forbedringer

#### 1.6.1

* Vores [Android-klient](/clients/android/) fås nu i Google Play Butik ▶️
* Fejlrettelser og forbedringer

#### 1.7.0-alpha.6

* Fejlrettelser og forbedringer

#### 1.7.0-alpha.4

* Flyttet serverne til multipleksing og UoT til den indgående side **1**
* Tilføjet understøttelse af TCP Brutal ved multipleksing **2**

**1**:

Fra og med 1.7.0 er multipleksing ikke længere aktiveret som standard og skal slås til udtrykkeligt i indstillingerne for indgående forbindelser.

**2**

Hysterias Brutal-algoritme til overbelastningskontrol i TCP. Der skal installeres et kernemodul på Linux-serveren. Læs mere under [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Tilføjet understøttelse af [V2Ray-transporten HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Fejlrettelser og forbedringer

**1**:

Indført i V2Ray 5.10.0.

Den nye HTTPUpgrade-transport har bedre ydeevne end WebSocket og egner sig bedre til misbrug af CDN’er.

### 1.6.0

* Fejlrettelser og forbedringer

Vigtige ændringer siden 1.5

* Vores [klient til Apple tvOS](/clients/apple/) fås nu i App Store 🍎
* Opdateret BBR-overbelastningskontrol i TUIC og Hysteria2 **1**
* Opdateret Brutal-overbelastningskontrol i Hysteria2
* Tilføjet indstillingen `brutal_debug` for Hysteria2
* Opdateret den ældre Hysteria-protokol **2**
* Tilføjet en kommando til at generere et nøglepar og et selvsigneret TLS-certifikat
* Fjernet [forældede funktioner](/deprecated/) som aftalt

**1**:

Ingen af de eksisterende Go-implementeringer af BBR-overbelastningskontrol er blevet gennemgået eller enhedstestet. Denne opdatering skal løse problemerne med gentagne afsendelser i den gamle implementering og kan medføre nye problemer.

**2**

Efter drøftelser med den oprindelige udvikler er parametrene for Brutal-overbelastningskontrol og QUIC-protokollen i den gamle protokol (Hysteria 1) opdateret, så de svarer til Hysteria 2

#### 1.7.0-alpha.2

* Rettet fejl, der blev indført i 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Tilføjet [understøttelse af at udelukke ruter](/configuration/inbound/tun/) for indgående TUN-forbindelser
* Tilføjet [lytteindstillingen](/configuration/shared/listen/) `udp_disable_domain_unmapping` for indgående forbindelser **1**
* Fejlrettelser og forbedringer

**1**:

Når funktionen er aktiveret, indeholder svaret på UDP-proxyanmodninger til et domæne pakkens oprindelige adresse i stedet for det tilknyttede domæne.

Indstillingen sikrer kompatibilitet med klienter som Surge, der ikke kan modtage UDP-pakker med domæneadresser.

#### 1.5.5

* Rettet `auto_route` for IPv6 på Linux **1**
* Tilføjet særskilte udgaver til ældre Windows- og macOS-systemer **2**
* Fejlrettelser og forbedringer

**1**:

Når `auto_route` er aktiveret og `strict_route` er deaktiveret, kan enheden nu nås fra eksterne IPv6-adresser.

**2**:

Kompileret med Go 1.20, den sidste version, der kan køre på Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra og macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Fejlrettelser og forbedringer

#### 1.6.0-rc.1

* Tilføjet særskilte udgaver til ældre Windows- og macOS-systemer **1**
* Fejlrettelser og forbedringer

**1**:

Kompileret med Go 1.20, den sidste version, der kan køre på Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra og macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Rettet `auto_route` for IPv6 på Linux **1**
* Fejlrettelser og forbedringer

**1**:

Når `auto_route` er aktiveret og `strict_route` er deaktiveret, kan enheden nu nås fra eksterne IPv6-adresser.

#### 1.5.4

* Rettet et nedbrud i Clash-cachen på arm32-enheder
* Fejlrettelser og forbedringer

#### 1.6.0-beta.3

* Opdateret den ældre Hysteria-protokol **1**
* Fejlrettelser og forbedringer

**1**

Efter drøftelser med den oprindelige udvikler er parametrene for Brutal-overbelastningskontrol og QUIC-protokollen i den gamle protokol (Hysteria 1) opdateret, så de svarer til Hysteria 2

#### 1.6.0-beta.2

* Tilføjet en kommando til at generere et nøglepar og et selvsigneret TLS-certifikat
* Opdateret Brutal-overbelastningskontrol i Hysteria2
* Rettet et nedbrud i Clash-cachen på arm32-enheder
* Opdateret golang.org/x/net til v0.17.0
* Fejlrettelser og forbedringer

#### 1.6.0-beta.3

* Opdateret den ældre Hysteria-protokol **1**
* Fejlrettelser og forbedringer

**1**

Efter drøftelser med den oprindelige udvikler er parametrene for Brutal-overbelastningskontrol og QUIC-protokollen i den gamle protokol (Hysteria 1) opdateret, så de svarer til Hysteria 2

#### 1.6.0-beta.2

* Tilføjet en kommando til at generere et nøglepar og et selvsigneret TLS-certifikat
* Opdateret Brutal-overbelastningskontrol i Hysteria2
* Rettet et nedbrud i Clash-cachen på arm32-enheder
* Opdateret golang.org/x/net til v0.17.0
* Fejlrettelser og forbedringer

#### 1.5.3

* Rettet kompatibilitetsproblemer med Android 14
* Fejlrettelser og forbedringer

#### 1.6.0-beta.1

* Fejlrettelser og forbedringer

#### 1.6.0-alpha.5

* Rettet kompatibilitetsproblemer med Android 14
* Opdateret BBR-overbelastningskontrol i TUIC og Hysteria2 **1**
* Fejlrettelser og forbedringer

**1**:

Ingen af de eksisterende Go-implementeringer af BBR-overbelastningskontrol er blevet gennemgået eller enhedstestet. Denne opdatering skal rette en hukommelseslækage i den nye implementering, der blev indført i 1.6.0-alpha.1, og kan medføre nye problemer.

#### 1.6.0-alpha.4

* Tilføjet indstillingen `brutal_debug` for Hysteria2
* Fejlrettelser og forbedringer

#### 1.5.2

* Vores [klient til Apple tvOS](/clients/apple/) fås nu i App Store 🍎
* Fejlrettelser og forbedringer

#### 1.6.0-alpha.3

* Fejlrettelser og forbedringer

#### 1.6.0-alpha.2

* Fejlrettelser og forbedringer

#### 1.5.1

* Fejlrettelser og forbedringer

#### 1.6.0-alpha.1

* Opdateret BBR-overbelastningskontrol i TUIC og Hysteria2 **1**
* Opdateret quic-go til v0.39.0
* Opdateret gVisor til 20230814.0
* Fjernet [forældede funktioner](/deprecated/) som aftalt
* Fejlrettelser og forbedringer

**1**:

Ingen af de eksisterende Go-implementeringer af BBR-overbelastningskontrol er blevet gennemgået eller enhedstestet. Denne opdatering skal løse problemerne med gentagne afsendelser i den gamle implementering og kan medføre nye problemer.

### 1.5.0

* Fejlrettelser og forbedringer

Vigtige ændringer siden 1.4

* Tilføjet understøttelse af en TLS-[ECH-server](/configuration/shared/tls/)
* Forbedret konfigurationen af TLS ECH-klienten
* Tilføjet en generator til TLS ECH-nøglepar **1**
* Tilføjet understøttelse af TLS ECH i QUIC-baserede protokoller **2**
* Tilføjet KDE-understøttelse af indstillingen `set_system_proxy` for indgående HTTP-forbindelser
* Tilføjet understøttelse af Hysteria2-protokollen **3**
* Tilføjet indstillingen `interrupt_exist_connections` for udgående forbindelser af typen `Selector` og `URLTest` **4**
* Tilføjet understøttelse af DNS01-udfordringer i ACME-udstederen af TLS-certifikater **5**
* Tilføjet kommandoen `merge` **6**
* Markeret [forældede funktioner](/deprecated/)

**1**:

Brug kommandoen `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alle indgående og udgående forbindelser understøttes, herunder `Naiveproxy`, `Hysteria[/2]`, `TUIC` og `V2ray QUIC transport`.

**3**:

Se [Indgående Hysteria2](/configuration/inbound/hysteria2/) og [Udgående Hysteria2](/configuration/outbound/hysteria2/)

Se protokolbeskrivelsen på [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Afbryd eksisterende forbindelser, når den valgte udgående forbindelse ændres.

Indstillingen påvirker kun indgående forbindelser. Interne forbindelser afbrydes altid.

**5**:

Kun `Alibaba Cloud DNS` og `Cloudflare` understøttes. Se [ACME-felter](/configuration/shared/tls#acme-felter-acme-fields) og [Felter til DNS01-udfordringer](/configuration/shared/dns01_challenge/).

**6**:

Kommandoen behandler også ressourcer, der er angivet med en sti i konfigurationsfilen, og indlejrer dem direkte i konfigurationen. Det gælder f.eks. TLS-certifikater og private SSH-nøgler.

#### 1.5.0-rc.6

* Fejlrettelser og forbedringer

#### 1.4.6

* Fejlrettelser og forbedringer

#### 1.5.0-rc.5

* Rettet en sårbarhed i godkendelsen af indgående SOCKS5-forbindelser
* Fejlrettelser og forbedringer

**Sikkerhedsmeddelelse**

Denne opdatering retter en sårbarhed i godkendelsen af indgående SOCKS-forbindelser i sing-box. Sårbarheden gør det muligt for en angriber at omgå brugergodkendelsen med særligt udformede anmodninger. Vi anbefaler alle, der gør SOCKS-servere med brugergodkendelse tilgængelige i et usikkert miljø, at opdatere straks.

#### 1.4.5

* Rettet en sårbarhed i godkendelsen af indgående SOCKS5-forbindelser
* Fejlrettelser og forbedringer

**Sikkerhedsmeddelelse**

Denne opdatering retter en sårbarhed i godkendelsen af indgående SOCKS-forbindelser i sing-box. Sårbarheden gør det muligt for en angriber at omgå brugergodkendelsen med særligt udformede anmodninger. Vi anbefaler alle, der gør SOCKS-servere med brugergodkendelse tilgængelige i et usikkert miljø, at opdatere straks.

#### 1.5.0-rc.3

* Fejlrettelser og forbedringer

#### 1.5.0-beta.12

* Tilføjet kommandoen `merge` **1**
* Fejlrettelser og forbedringer

**1**:

Kommandoen behandler også ressourcer, der er angivet med en sti i konfigurationsfilen, og indlejrer dem direkte i konfigurationen. Det gælder f.eks. TLS-certifikater og private SSH-nøgler.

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

* Tilføjet understøttelse af DNS01-udfordringer i ACME-udstederen af TLS-certifikater **1**
* Fejlrettelser og forbedringer

**1**:

Kun `Alibaba Cloud DNS` og `Cloudflare` understøttes. Se [ACME-felter](/configuration/shared/tls#acme-felter-acme-fields) og [Felter til DNS01-udfordringer](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Tilføjet indstillingen `interrupt_exist_connections` for udgående forbindelser af typen `Selector` og `URLTest` **1**
* Fejlrettelser og forbedringer

**1**:

Afbryd eksisterende forbindelser, når den valgte udgående forbindelse ændres.

Indstillingen påvirker kun indgående forbindelser. Interne forbindelser afbrydes altid.

#### 1.4.3

* Fejlrettelser og forbedringer

#### 1.5.0-beta.8

* Fejlrettelser og forbedringer

#### 1.4.2

* Fejlrettelser og forbedringer

#### 1.5.0-beta.6

* Rettet kompatibilitetsproblemer med den officielle Hysteria2-server og -klient
* Fejlrettelser og forbedringer
* Markeret [forældede funktioner](/deprecated/)

#### 1.5.0-beta.3

* Fejlrettelser og forbedringer
* Opdateret dokumentationen til Hysteria2 **1**

**1**:

Tilføjet bemærkninger om kompatibilitetsproblemer med den officielle Hysteria2-server og -klient ved brug af `fastOpen=false` eller en UDP-MTU på mindst 1200.

#### 1.5.0-beta.2

* Tilføjet understøttelse af Hysteria2-protokollen **1**
* Fejlrettelser og forbedringer

**1**:

Se [Indgående Hysteria2](/configuration/inbound/hysteria2/) og [Udgående Hysteria2](/configuration/outbound/hysteria2/)

Se protokolbeskrivelsen på [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Tilføjet understøttelse af en TLS-[ECH-server](/configuration/shared/tls/)
* Forbedret konfigurationen af TLS ECH-klienten
* Tilføjet en generator til TLS ECH-nøglepar **1**
* Tilføjet understøttelse af TLS ECH i QUIC-baserede protokoller **2**
* Tilføjet KDE-understøttelse af indstillingen `set_system_proxy` for indgående HTTP-forbindelser

**1**:

Brug kommandoen `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alle indgående og udgående forbindelser understøttes, herunder `Naiveproxy`, `Hysteria`, `TUIC` og `V2ray QUIC transport`.

#### 1.4.1

* Fejlrettelser og forbedringer

### 1.4.0

* Rettet fejl og opdateret afhængigheder

Vigtige ændringer siden 1.3

* Tilføjet understøttelse af TUIC **1**
* Tilføjet indstillingen `udp_over_stream` for TUIC-klienten **2**
* Tilføjet understøttelse af Multipath TCP **3**
* Tilføjet indstillingerne `include_interface` og `exclude_interface` for indgående TUN-forbindelser
* Tilbagevendende opgaver sættes nu på pause, når der ikke er netværksforbindelse, eller enheden er inaktiv
* Forbedret klienterne til Android og Apple-platforme

*1*:

Se [Indgående TUIC](/configuration/inbound/tuic/) og [Udgående TUIC](/configuration/outbound/tuic/)

**2**:

Dette er en tilpasning af [protokollen UDP over TCP](/configuration/shared/udp-over-tcp/) til TUIC. Den gør det muligt at videresende UDP-trafik via QUIC-strømme, hvilket TUIC ikke selv understøtter. Da det er en tillægsprotokol, skal du bruge sing-box eller et andet program, der understøtter protokollen, som server.

Denne tilstand giver ingen fordele ved almindelig brug af en UDP-proxy og bør kun bruges til at videresende UDP-trafik i strømme (primært QUIC-strømme).

*3*:

Kræver, at sing-box er kompileret med Go 1.21.

#### 1.4.0-rc.3

* Fejlrettelser og forbedringer

#### 1.4.0-rc.2

* Fejlrettelser og forbedringer

#### 1.4.0-rc.1

* Rettet UDP i TUIC

#### 1.4.0-beta.6

* Tilføjet indstillingen `udp_over_stream` for TUIC-klienten **1**
* Tilføjet indstillingerne `include_interface` og `exclude_interface` for indgående TUN-forbindelser
* Fejlrettelser og forbedringer

**1**:

Dette er en tilpasning af [protokollen UDP over TCP](/configuration/shared/udp-over-tcp/) til TUIC. Den gør det muligt at videresende UDP-trafik via QUIC-strømme, hvilket TUIC ikke selv understøtter. Da det er en tillægsprotokol, skal du bruge sing-box eller et andet program, der understøtter protokollen, som server.

Denne tilstand giver ingen fordele ved almindelig brug af en UDP-proxy og bør kun bruges til at videresende UDP-trafik i strømme (primært QUIC-strømme).

#### 1.4.0-beta.5

* Fejlrettelser og forbedringer

#### 1.4.0-beta.4

* Grafiske klienter husker nu, hvilke grupper der er foldet ud
* Fejlrettelser og forbedringer

#### 1.4.0-beta.3

* Fejlrettelser og forbedringer

#### 1.4.0-beta.2

* Tilføjet understøttelse af Multipath TCP **1**
* Fjernet QUIC-understøttelsen i Go 1.18 og 1.19 på grund af ændringer i de underliggende biblioteker
* Fejlrettelser og forbedringer

*1*:

Kræver, at sing-box er kompileret med Go 1.21.

#### 1.4.0-beta.1

* Tilføjet understøttelse af TUIC **1**
* Tilbagevendende opgaver sættes nu på pause, når der ikke er netværksforbindelse, eller enheden er inaktiv
* Fejlrettelser og forbedringer

*1*:

Se [Indgående TUIC](/configuration/inbound/tuic/) og [Udgående TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Fejlrettelser og forbedringer

#### 1.3.5

* Fejlrettelser og forbedringer
* Introduceret vores klienter til [Apple tvOS](/clients/apple/) **1**
* Tilføjet proxy pr. app og mulighed for at udløse handlinger ved installation eller opdatering af apps i Android-klienten
* Tilføjet understøttelse af profildeling i klienterne til Android, iOS og macOS

**1**:

På grund af kravet om tvOS 17 kan appen indtil videre ikke indsendes til App Store. Den kan kun hentes via TestFlight.

#### 1.3.4

* Fejlrettelser og forbedringer
* Vi er nu i [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) og er som altid gratis! Bemærk, at udgivelser i butikken bliver forsinkede på grund af en strengere og langsommere godkendelsesproces.
* Vi har lavet en selvstændig version af macOS-klienten, da den oprindelige appudvidelse kræver distribution via App Store. Du kan hente den som SFM-version-universal.zip blandt udgivelsens filer.

#### 1.3.3

* Fejlrettelser og forbedringer

#### 1.3.1-rc.1

* Rettet fejl og opdateret afhængigheder

#### 1.3.1-beta.3

* Introduceret vores [nye klienter til iOS](/clients/apple/) og [macOS](/clients/apple/) **1**
* Fejlrettelser og forbedringer

**1**:

Det gamle TestFlight-link og den gamle app er ikke længere gyldige.

#### 1.3.1-beta.2

* Rettet fejl og opdateret afhængigheder

#### 1.3.1-beta.1

* Fejlrettelser og forbedringer

### 1.3.0

* Rettet fejl og opdateret afhængigheder

Vigtige ændringer siden 1.2

* Tilføjet understøttelse af [FakeIP](/configuration/dns/fakeip/) **1**
* Forbedret multipleksing **2**
* Tilføjet understøttelse af [omvendt DNS-tilknytning](/configuration/dns#reverse_mapping)
* Tilføjet DNS-regelhandlingen `rewrite_ttl`
* Tilføjet indstillingen `store_fakeip` i Clash API
* Tilføjet understøttelse af flere peers for udgående [WireGuard](/configuration/outbound/wireguard#peers)-forbindelser
* Tilføjet registrering af loopback
* Gjort Clash API kompatibelt med Clash.Meta API
* Yacd-meta hentes nu som standard, hvis den angivne `external_ui`-mappe til Clash er tom
* Tilføjet indstillinger for sti og headere på udgående HTTP-forbindelser
* URLTest gentages nu efter netværksændringer
* Rettet TUN-stakken `system` på iOS
* Rettet netværksovervågning på Android og iOS
* Opdateret VLESS- og XUDP-protokollerne
* Gjort splice kompatibel med systemer til trafikstatistik som Clash API
* Reduceret hukommelsesforbruget for inaktive forbindelser markant
* Forbedret DNS-cachelagring
* Tilføjet [indstillingen](/configuration/dns#independent_cache) `independent_cache` for DNS
* Implementeret Shadowsocks-klienten på ny
* Tilføjet understøttelse af multipleksing for udgående VLESS-forbindelser
* Windows-firewallregler tilføjes nu automatisk, så TUN-stakken system kan fungere
* Rettet understøttelse af TLS 1.2 i ShadowTLS-klienten
* Tilføjet [indstillingen](/configuration/experimental/cache-file/#cache_id) `cache_id` for Clash-cachefilen
* Rettet DNS-transporten `local` på Android

*1*:

Læs mere under [Ofte stillede spørgsmål](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Tilføjet den nye multipleksingsprotokol `h2mux` og indstillingen `padding` for multipleksing. Se [Multipleksing](/configuration/shared/multiplex/).

#### 1.3-rc2

* Rettet DNS-transporten `local` på Android
* Rettet fejl og opdateret afhængigheder

#### 1.3-rc1

* Rettet fejl og opdateret afhængigheder

#### 1.3-beta14

* Fejlrettelser og forbedringer

#### 1.3-beta13

* Rettet opslag af fakeip-domæner  **1**
* Markeret routing på lag 3 som forældet
* Rettet fejl og opdateret afhængigheder

**1**:

Hvis forbindelsens destinationsadresse kommer fra fakeip, springes DNS-regler med servertypen fakeip over.

#### 1.3-beta12

* Windows-firewallregler tilføjes nu automatisk, så TUN-stakken system kan fungere
* Rettet understøttelse af TLS 1.2 i ShadowTLS-klienten
* Tilføjet [indstillingen](/configuration/experimental/cache-file/#cache_id) `cache_id` for Clash-cachefilen
* Fejlrettelser og forbedringer

#### 1.3-beta11

* Rettet fejl og opdateret afhængigheder

#### 1.3-beta10

* Forbedret direkte kopiering **1**
* Forbedret DNS-cachelagring
* Tilføjet [indstillingen](/configuration/dns#independent_cache) `independent_cache` for DNS
* Implementeret Shadowsocks-klienten på ny **2**
* Tilføjet understøttelse af multipleksing for udgående VLESS-forbindelser
* Aktiveret TCP-keepalive for TCP-forbindelser via gVisor i WireGuard
* Fejlrettelser og forbedringer

**1**:

* Gjort splice kompatibel med systemer til trafikstatistik som Clash API
* Reduceret hukommelsesforbruget for inaktive forbindelser markant

**2**:

Forbedret ydeevnen og reduceret hukommelsesforbruget.

#### 1.3-beta9

* Forbedret multipleksing **1**
* Fejlrettelser og forbedringer

*1*:

Tilføjet den nye multipleksingsprotokol `h2mux` og indstillingen `padding` for multipleksing. Se [Multipleksing](/configuration/shared/multiplex/).

#### 1.2.6

* Rettet fejl og opdateret afhængigheder

#### 1.3-beta8

* Rettet TUN-stakken `system` på iOS
* Rettet netværksovervågning på Android og iOS
* Opdateret VLESS- og XUDP-protokollerne **1**
* Fejlrettelser og forbedringer

*1*:

Denne opdatering er ikke bagudkompatibel med XUDP i VLESS, når vision-flowet er aktiveret.

#### 1.3-beta7

* Tilføjet indstillingerne `path` og `headers` for udgående HTTP-forbindelser
* Tilføjet understøttelse af flere brugere for indgående forbindelser med den ældre Shadowsocks AEAD-protokol
* Fejlrettelser og forbedringer

#### 1.2.4

* Fejlrettelser og forbedringer

#### 1.3-beta6

* Rettet genoprettelse af WireGuard-forbindelser
* URLTest gentages nu efter netværksændringer
* Rettet fejl og opdateret afhængigheder

#### 1.3-beta5

* Gjort Clash API kompatibelt med Clash.Meta API
* Yacd-meta hentes nu som standard, hvis den angivne `external_ui`-mappe til Clash er tom
* Tilføjet indstillinger for sti og headere på udgående HTTP-forbindelser
* Fejlrettelser og forbedringer

#### 1.3-beta4

* Rettet fejl

#### 1.3-beta2

* Henter nu clash-dashboard, hvis den angivne `external_ui`-mappe til Clash er tom
* Rettet fejl og opdateret afhængigheder

#### 1.3-beta1

* Tilføjet understøttelse af [omvendt DNS-tilknytning](/configuration/dns#reverse_mapping)
* Tilføjet understøttelse af [routing på lag 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Tilføjet DNS-regelhandlingen `rewrite_ttl`
* Tilføjet understøttelse af [FakeIP](/configuration/dns/fakeip/) **2**
* Tilføjet indstillingen `store_fakeip` i Clash API
* Tilføjet understøttelse af flere peers for udgående [WireGuard](/configuration/outbound/wireguard#peers)-forbindelser
* Tilføjet registrering af loopback

*1*:

Funktionen kan i øjeblikket bruges til at [route forbindelser direkte til WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) eller blokere forbindelser på IP-laget.

*2*:

Læs mere under [Ofte stillede spørgsmål](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Introduceret vores [nye Android-klient](/clients/android/)
* Forbedret destinations-NAT for UDP-forbindelser til domæner
* Opdateret reality-protokollen
* Rettet beregningen af TTL for DNS-svar
* Rettet kompatibilitetsproblemer med V2Ray HTTP-transporten
* Rettet fejl og opdateret afhængigheder

#### 1.2.2

* DNS-regler accepterer nu den udgående forbindelse `any` **1**
* Rettet fejl og opdateret afhængigheder

*1*:

Du kan nu bruge reglen `any` for udgående forbindelser til at matche forespørgsler om serveradresser i stedet for at angive alle serverdomæner i reglen `domain`.

#### 1.2.1

* Rettet manglende standardværtsnavn i anmodninger fra V2Ray HTTP-transporten
* DNS-cachen på macOS ryddes nu, når TUN starter eller lukker
* Rettet kompatibilitetsproblemer mellem omdirigering af DNS-trafik i TUN og systemd-resolved

### 1.2.0

* Rettet fejl og opdateret afhængigheder

Vigtige ændringer siden 1.1

* Introduceret vores [nye iOS-klient](/clients/apple/)
* Introduceret [version 2 af protokollen UDP over TCP](/configuration/shared/udp-over-tcp/)
* Tilføjet [platformsindstillinger](/configuration/inbound/tun#platform) for indgående TUN-forbindelser
* Tilføjet [version 3 af ShadowTLS-protokollen](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Tilføjet understøttelse af en [VLESS-server](/configuration/inbound/vless/) og [vision](/configuration/outbound/vless#flow)
* Tilføjet understøttelse af [reality TLS](/configuration/shared/tls/)
* Tilføjet en [NTP-tjeneste](/configuration/ntp/)
* Tilføjet understøttelse af en [DHCP-DNS-server](/configuration/dns/server/)
* Tilføjet understøttelse af [validering af værtsnøgler](/configuration/outbound/ssh/) i SSH
* Tilføjet DNS-regelelementet [query_type](/configuration/dns/rule/)
* Tilføjet understøttelse af reserveforbindelser i V2Ray-transporter
* Tilføjet understøttelse af brugerdefinerede TLS-servere i HTTP-baserede V2Ray-transporter
* Tilføjet understøttelse af tilstandskontrol i HTTP-baserede V2Ray-transporter
* Tilføjet understøttelse af flere konfigurationer

#### 1.2-rc1

* Rettet fejl og opdateret afhængigheder

#### 1.2-beta10

* Tilføjet understøttelse af flere konfigurationer **1**
* Rettet fejl og opdateret afhængigheder

*1*:

Du kan nu angive parameteren `--config` eller `-c` flere gange eller bruge den nye parameter `--config-directory` eller `-C` til at indlæse alle konfigurationsfiler i en mappe.

De indlæste konfigurationsfiler sorteres efter navn. Du kan styre rækkefølgen ved sammenlægning ved at sætte et tal foran filnavnet.

#### 1.1.7

* Forbedret stabiliteten af VMess-serveren
* Rettet en fejl, hvor `auto_detect_interface` identificerede den forkerte standardgrænseflade på Windows
* Rettet fejl og opdateret afhængigheder

#### 1.2-beta9

* Introduceret [version 2 af protokollen UDP over TCP](/configuration/shared/udp-over-tcp/)
* Tilføjet understøttelse af tilstandskontrol i HTTP-baserede V2Ray-transporter
* Fjernet længdebegrænsningen for short_id i konfigurationen af reality TLS
* Rettet fejl og opdateret afhængigheder

#### 1.2-beta8

* Opdateret bibliotekerne til reality og uTLS
* Rettet en fejl, hvor `auto_detect_interface` identificerede den forkerte standardgrænseflade på Windows

#### 1.2-beta7

* Rettet et kompatibilitetsproblem mellem VLESS-underprotokollen vision og Xray-core-klienten
* Forbedret stabiliteten af VMess-serveren

#### 1.2-beta6

* Introduceret vores [nye iOS-klient](/clients/apple/)
* Tilføjet [platformsindstillinger](/configuration/inbound/tun#platform) for indgående TUN-forbindelser
* Tilføjet understøttelse af brugerdefinerede TLS-servere i HTTP-baserede V2Ray-transporter
* Tilføjet generate-kommandoer
* Aktiveret XUDP som standard i VLESS
* Opdateret reality-serveren
* Opdateret vision-protokollen
* Rettet [brugerflowet i VLESS-serveren](/configuration/inbound/vless#usersflow)
* Fejlrettelser
* Opdateret afhængigheder

#### 1.2-beta5

* Tilføjet understøttelse af en [VLESS-server](/configuration/inbound/vless/) og [vision](/configuration/outbound/vless#flow)
* Tilføjet understøttelse af [reality TLS](/configuration/shared/tls/)
* Rettet matchning af private adresser

#### 1.1.6

* Forbedret VMess-anmodninger
* Rettet IPv6-omdirigering på Linux
* Rettet matchning af private adresser i GeoIP
* Rettet fortolkning af UDP-meddelelser i Hysteria
* Rettet svaret på SOCKS CONNECT
* Deaktiveret beskyttelse af VMess-headeren, når en transport er aktiveret
* Opdateret versionsnummeret og den indledende saltværdi for QUIC v2

#### 1.2-beta4

* Tilføjet en [NTP-tjeneste](/configuration/ntp/)
* Tilføjet understøttelse af flere servernavne og brugere i ShadowTLS
* Tilføjet understøttelse af streng tilstand i ShadowTLS v3
* Tilføjet understøttelse af uTLS i ShadowTLS v3

#### 1.2-beta3

* Opdateret versionsnummeret og den indledende saltværdi for QUIC v2
* Rettet implementeringen af ShadowTLS v3

#### 1.2-beta2

* Tilføjet [version 3 af ShadowTLS-protokollen](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Tilføjet understøttelse af reserveforbindelser i V2Ray-transporter
* Rettet fortolkning af UDP-meddelelser i Hysteria
* Rettet svaret på SOCKS CONNECT
* Deaktiveret beskyttelse af VMess-headeren, når en transport er aktiveret

#### 1.2-beta1

* Tilføjet understøttelse af en [DHCP-DNS-server](/configuration/dns/server/)
* Tilføjet understøttelse af [validering af værtsnøgler](/configuration/outbound/ssh/) i SSH
* Tilføjet DNS-regelelementet [query_type](/configuration/dns/rule/)
* Tilføjet V2Ray-API’et til [brugerstatistik](/configuration/experimental/v2ray-api/#statsusers)
* Tilføjet et nyt Clash-API til DNS-forespørgsler
* Forbedret VMess-anmodninger
* Rettet IPv6-omdirigering på Linux
* Rettet matchning af private adresser i GeoIP

#### 1.1.5

* Tilføjet understøttelse af Go 1.20
* Rettet standardværdien for DF på indgående forbindelser
* Rettet routing efter auth_user for indgående Naive-forbindelser
* Rettet headeren i gRPC Lite
* Routingregler ignorerer nu forskellen på store og små bogstaver i domænenavne

#### 1.1.4

* Rettet DNS-loggen
* Rettet en fejl, hvor der blev skrevet til en lukket HTTP/2-forbindelse
* Rettet oprettelse af UDP-transport til DNS ud fra en IPv6-adresse uden yderligere angivelser

#### 1.1.2

* Rettet godkendelse i HTTP-proxyen
* Rettet identifikation af brugeren på en strømbaseret pakkeforbindelse
* Rettet TTL for DNS-svar
* Rettet tilsidesættelse af pakkeforbindelser
* Systemproxyens undtagelsesliste overskrives ikke længere
* Forbedret DNS-loggen

#### 1.1.1

* Rettet ACME-konfigurationen
* Rettet VMess-pakkeforbindelser
* Undertrykt fejl ved indstilling af DF i quic-go

#### 1.1

* Rettet lukning af Clash-cachen

Vigtige ændringer siden 1.0

* Tilføjet understøttelse af Androids VpnService
* Tilføjet TUN-understøttelse for udgående WireGuard-forbindelser
* Tilføjet systemets TUN-stak
* Tilføjet et kommentarfilter til konfigurationen
* Tilføjet en indstilling, der gør Proxy Protocol-headeren valgfri
* Tilføjet understøttelse af Clash-tilstand og lagring på tværs af genstarter
* Tilføjet understøttelse af TLS ECH og uTLS i indstillingerne for udgående TLS
* Tilføjet indbygget understøttelse af simple-obfs og v2ray-plugin
* Tilføjet udgående ShadowsocksR-forbindelser
* Tilføjet udgående VLESS-forbindelser og XUDP
* Venter ikke længere på svar på TCP-håndtrykket i Hysteria
* Tilføjet understøttelse af V2Ray-multipleksing for alle indgående forbindelser
* Tilføjet understøttelse af XUDP i VMess
* Forbedret skrivning til WebSocket-forbindelser
* Forbedret tilbageskrivning i TProxy
* Rettet en DNS-lækage, der skyldtes Windows’ normale DNS-opslag via flere netværksgrænseflader
* Tilføjet lytteindstillingen sniff_timeout
* Tilføjet understøttelse af brugerdefinerede ruter i TUN
* Tilføjet en indstilling til at tilpasse de reserverede byte i WireGuard
* Opdelt bind_address i ipv4 og ipv6
* Tilføjet understøttelse af ShadowTLS v1 og v2

#### 1.1-rc1

* Rettet TLS-konfigurationen for HTTP/2-serveren
* Rettet et nedbrud ved angivelse af en ugyldig metode for indgående Shadowsocks-forbindelser med flere brugere
* Rettet lytning på UDP
* Rettet kontrollen for ugyldige pakker på macOS

#### 1.1-beta18

* Forbedret ShadowTLS-serverens beskyttelse mod aktiv sondering **1**

**1**:

Indstillingen `fallback_after` er fjernet.

#### 1.1-beta17

* Rettet ShadowTLS-serveren **1**

*1*:

Tilføjet indstillingen [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Tilføjet understøttelse af den nye tidsfrist i x/h2
* Rettet kopiering via pipes
* Rettet dekryptering af XPlus-pakker
* Rettet matchning af procesnavne i macOS Ventura
* Rettet keepalive i smux
* Rettet bufferen til VMess-anmodninger
* Rettet h2c-transporten
* Rettet GeoIP i Tor
* Rettet oprettelse af UDP-forbindelser i klienten til multipleksing
* Rettet standardstrategien for DNS-transport

#### 1.1-beta16

* Forbedret ShadowTLS-serveren
* Rettet standardstrategien for DNS-transport
* Opdateret uTLS til v1.2.0

#### 1.1-beta15

* Tilføjet understøttelse af den nye tidsfrist i x/h2
* Rettet oprettelse af UDP-forbindelser i klienten til multipleksing
* Rettet DNS-bufferen
* Rettet gentagne forsøg på DNS-opslag via QUIC
* Rettet oprettelse af TLS-konfigurationer
* Rettet ALPN for WebSocket
* Rettet GeoIP i Tor

#### 1.1-beta14

* Tilføjet understøttelse af flere brugere for indgående Hysteria-forbindelser **1**
* Tilføjet understøttelse af brugerdefinerede TLS-klienter i standardimplementeringen af gRPC
* Rettet keepalive i smux
* Rettet bufferen til VMess-anmodninger
* Rettet standardadfærden for den lokale DNS-server
* Rettet h2c-transporten

*1*:

Felterne `auth` og `auth_str` er erstattet af feltet `users`.

#### 1.1-beta13

* Tilføjet en indstilling til at tilpasse antallet af arbejdstråde for udgående WireGuard-forbindelser
* Opdelt bind_address i ipv4 og ipv6
* Flyttet styringen af WFP til streng routing
* Rettet en panikfejl ved lukning af udgående WireGuard-forbindelser
* Rettet matchning af procesnavne i macOS Ventura
* @HyNetwork har rettet migrering af QUIC-forbindelser
* @HyNetwork har rettet håndteringen af SNI fra QUIC-klienter

#### 1.1-beta12

* Rettet uTLS-konfigurationen
* Opdateret quic-go til v0.30.0
* Opdateret cloudflare-tls til go1.18.7

#### 1.1-beta11

* Tilføjet en indstilling til at tilpasse de reserverede byte i WireGuard
* Rettet ShadowTLS v2
* Rettet DNS-transport via HTTP/3
* Rettet kopiering via pipes
* Rettet dekryptering af XPlus-pakker
* Rettet V2Ray-API’et
* Undertrykt fejl ved manglende netværksforbindelse
* Forbedret den lokale DNS-transport

#### 1.1-beta10

* Tilføjet lytteindstillingen [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Tilføjet understøttelse af [brugerdefinerede ruter](/configuration/inbound/tun#inet4_route_address) i TUN **1**
* Rettet overvågning af netværksgrænseflader
* Rettet den reserverede plads foran WebSocket-data
* Rettet uTLS-håndtrykket
* Rettet udgående SSH-forbindelser
* Rettet registrering af fragmenterede ClientHello-meddelelser i QUIC
* Rettet DF i Hysteria
* Rettet et overløb i Naive
* Destinationen kontrolleres nu inden oprettelse af en UDP-forbindelse
* Opdateret uTLS til v1.1.5
* Opdateret tfo-go til v2.0.2
* Opdateret fsnotify til v1.6.0
* Opdateret grpc til v1.50.1

*1*:

`strict_route` er fjernet på Windows.

#### 1.0.6

* Rettet udgående SSH-forbindelser
* Rettet registrering af fragmenterede ClientHello-meddelelser i QUIC
* Rettet et overløb i Naive
* Destinationen kontrolleres nu inden oprettelse af en UDP-forbindelse

#### 1.1-beta9

* Rettet routing på Windows **1**
* Tilføjet [V2Ray-API’et til statistik](/configuration/experimental/v2ray-api/)
* Tilføjet understøttelse af ShadowTLS v2 **2**
* Fejlrettelser og forbedringer

**1**:

* Rettet en DNS-lækage, der skyldtes Windows’ [normale DNS-opslag via flere netværksgrænseflader](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Windows’ DNS-cache ryddes nu ved start og lukning

**2**:

Se [Indgående ShadowTLS](/configuration/inbound/shadowtls#version) og [Udgående ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Rettet ressourcelækager ved lukning
* Forbedret skrivning til WebSocket-forbindelser
* Forbedret tilbageskrivning i TProxy
* Forbedret håndteringen af 4in6
* Rettet Shadowsocks-plugins
* Rettet manglende kildeadresse fra transportforbindelsen
* Rettet udgående SOCKS5-forbindelser med fuldt kvalificerede domænenavne
* Rettet læsning af kildeadressen fra grpc-go

#### 1.0.5

* Rettet manglende kildeadresse fra transportforbindelsen
* Rettet udgående SOCKS5-forbindelser med fuldt kvalificerede domænenavne
* Rettet læsning af kildeadressen fra grpc-go

#### 1.1-beta7

* Tilføjet understøttelse af V2Ray-multipleksing og XUDP for indgående VMess-forbindelser
* Tilføjet understøttelse af XUDP for udgående VMess-forbindelser
* Deaktiveret DF som standard for direkte udgående forbindelser
* Rettet fejl i 1.1-beta6

#### 1.1-beta6

* Tilføjet [udgående URLTest-forbindelser](/configuration/outbound/urltest/)
* Rettet fejl i 1.1-beta5

#### 1.1-beta5

* Kommandoen version viser nu tags
* Omdirigeret Clash-velkomstsiden til den eksterne brugergrænseflade
* Flyttet ShadowsocksR-implementeringen til Clash
* Gjort gVisor valgfri **1**
* Omlagt til miekg/dns
* Omstruktureret styringen af adressebinding
* Rettet kompilering med go1.18
* Rettet store-selected i Clash
* Rettet lukning af gRPC-forbindelser
* Rettet logikken for matchning af portregler
* Rettet proxytypen i Clash API

*1*:

Byggetagget `no_gvisor` er erstattet af `with_gvisor`.

Standardstakken for TUN er ændret til system.

#### 1.0.4

* Rettet lukning af gRPC-forbindelser
* Rettet logikken for matchning af portregler
* Rettet proxytypen i Clash API

#### 1.1-beta4

* Tilføjet simple-obfs og v2ray-plugin som indbyggede [Shadowsocks-plugins](/configuration/outbound/shadowsocks#plugin)
* Tilføjet [udgående ShadowsocksR-forbindelser](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Tilføjet [udgående VLESS-forbindelser og XUDP](/configuration/outbound/vless/)
* Venter ikke længere på svar på TCP-håndtrykket i Hysteria
* Rettet SOCKS4-klienten
* Rettet indgående Hysteria-forbindelser
* Rettet samtidige skrivninger

#### 1.0.3

* Rettet SOCKS4-klienten
* Rettet indgående Hysteria-forbindelser
* Rettet samtidige skrivninger

#### 1.1-beta3

* Rettet brugen af en brugerdefineret TLS-klient i HTTP/2-klienten
* Rettet fejl i 1.1-beta2

#### 1.1-beta2

* Tilføjet understøttelse af Clash-tilstand og lagring på tværs af genstarter **1**
* Tilføjet understøttelse af TLS ECH og uTLS i indstillingerne for udgående TLS **2**
* Rettet SOCKS4-anmodninger
* Rettet håndteringen af tomme DNS-resultater

*1*:

Det er nu muligt at skifte tilstand via Clash API og bruge `store-selected`. Se [Eksperimentelt](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) er en TLS-udvidelse, der gør det muligt for klienten at kryptere den første del af sin ClientHello-meddelelse. Se [TLS#ECH](/configuration/shared/tls/#ech-felter-ech-fields).

uTLS er en forgrening af “crypto/tls”, der gør det sværere at identificere klienten ud fra ClientHello-fingeraftrykket. Se [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Rettet SOCKS4-anmodninger
* Rettet håndteringen af tomme DNS-resultater

#### 1.1-beta1

* Tilføjet understøttelse af Androids VpnService **1**
* Tilføjet TUN-understøttelse for udgående WireGuard-forbindelser **2**
* Tilføjet systemets TUN-stak **3**
* Tilføjet et kommentarfilter til konfigurationen **4**
* Tilføjet en indstilling, der gør Proxy Protocol-headeren valgfri
* Tilføjet understøttelse af halvlukning i smux
* Aktiveret DF som standard for UDP **5**
* Ændret standard-MTU for TUN til 9000
* Opdateret gVisor til 20220905.0

*1*:

I tidligere versioner fungerede VPN på Android ikke, når TUN var aktiveret.

Både TUN over VPN og VPN over TUN understøttes nu. Se [Indgående TUN](/configuration/inbound/tun#auto_route).

*2*:

I tidligere versioner brugte udgående WireGuard-forbindelser den virtuelle gVisor-grænseflade, der havde lavere ydeevne.

Med automatisk understøttelse af systemgrænseflader er ydeevnen nu på niveau med wireguard-go.

*3*:

Den er uafhængig af gVisor og giver i nogle tilfælde bedre ydeevne.

Kompatibiliteten er mere begrænset, og den kan muligvis ikke bruges i alle miljøer.

*4*:

JSON-konfigurationsfiler med kommentarer understøttes nu.

*5*:

Fragmentering af UDP-pakker er nu blokeret som standard.

Blandt andre shadowsocks-libev, shadowsocks-rust og quic-go har også segmentering slået fra som standard.

Se [Opkaldsfelter](/configuration/shared/dial#udp_fragment) og [Lyttefelter](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Rettet matchning af 4in6-adresser i ip_cidr
* Rettet en fejl i formatet for logniveauet i Clash API
* Rettet en fejl med ukendt proxytype i Clash API

#### 1.0

* Rettet genoprettelse af WireGuard-forbindelser
* Rettet indgående Naive-forbindelser
* Rettet fejlmeddelelsen ved ugyldigt JSON-format
* Rettet håndteringen af afslutningssignalet i VMess
* Rettet en fejl i Hysteria-strømme
* Rettet lukning af den lyttende socket, når proxyproto mislykkedes

#### 1.0-rc1

* Rettet skrivning af tidsstempler i loggen
* Rettet skrivning af nul
* Rettet parallel oprettelse af direkte udgående forbindelser
* Rettet skrivning af UDP-pakker i Trojan
* Rettet DNS-routing
* Tilføjet understøttelse af attributter i Geosite
* Opdateret dokumentationen til [opkaldsfelter](/configuration/shared/dial/)

#### 1.0-beta3

* Tilføjet understøttelse af [sammenkædede indgående forbindelser](/configuration/shared/listen#detour)
* Tilføjet regelelementet process_path
* Tilføjet understøttelse af omdirigering på macOS
* Tilføjet [indgående](/configuration/inbound/shadowtls/) og [udgående](/configuration/outbound/shadowtls/) ShadowTLS-forbindelser samt [eksempler](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Rettet søgning efter Android-pakker for andre brugere end enhedens ejer
* Rettet betingelsen for typen socksaddr
* Rettet sessionsstatus i smux
* Omstruktureret dokumentationen til indgående og udgående forbindelser
* Mindre rettelser

#### 1.0-beta2

* Tilføjet indstillingen strict_route for [indgående TUN-forbindelser](/configuration/inbound/tun#strict_route)
* Tilføjet understøttelse af packetaddr for [udgående VMess-forbindelser](/configuration/outbound/vmess/#packet_encoding)
* Tilføjet en alternativ gRPC-implementering med bedre ydeevne
* Tilføjet et [Docker-image](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Rettet tilsidesættelse af destinationen ved protokolregistrering

#### 1.0-beta1

* Første udgivelse

##### 2022/08/26

* Rettet IPv6-routing på Linux
* Rettet læsning af DNS-meddelelser

##### 2022/08/25

* VMess bruger nu zero i stedet for auto, når TLS er aktiveret
* Tilføjet mulighed for at vælge reserveforbindelse efter ALPN i Trojan
* Forbedret reglen ip_cidr
* Rettet formateringen af bind_address
* Rettet håndtering af komprimerede svar i HTTP-proxyen
* Rettet routing af forbindelser

##### 2022/08/24

* Rettet udfyldningsdata i Naive
* Rettet søgestien på Unix
* Rettet lukning af forbindelser uden dupleks
* Tilføjet understøttelse af EAB i ACME
* Rettet for tidlig lukning på Windows og håndtering af catch-all
* Første oversættelse af dokumentationen til forenklet kinesisk (zh-CN)

##### 2022/08/23

* Tilføjet understøttelse af [V2Ray-transport](/configuration/shared/v2ray-transport/) i VMess og Trojan
* Tilladt ukrypterede HTTP-anmodninger på indgående Naive-forbindelser (kan nu bruges med nginx)
* Tilføjet understøttelse af Proxy Protocol
* Frigiver nu hukommelse efter start
* Fortolker nu X-Forward-For i HTTP-anmodninger
* Tilføjet håndtering af signalet SIGHUP

##### 2022/08/22

* Tilføjet en strategiindstilling for hver [DNS-server](/configuration/dns/server/)
* Tilføjet bindingsadresse i indstillingerne for udgående forbindelser

##### 2022/08/21

* Tilføjet [udgående Tor-forbindelser](/configuration/outbound/tor/)
* Tilføjet [udgående SSH-forbindelser](/configuration/outbound/ssh/)

##### 2022/08/20

* Forsøger nu at udtrække IP-adresser fra FQDN-feltet i socksaddr
* Rettet læsning af pakker i Android 12
* Rettet routing på visse Android-enheder
* Forbedret procesopslag på Linux
* Rettet skrivning af SOCKS5-anmodninger om godkendelse med brugernavn og adgangskode
* Forbindelser til private destinationer bindes ikke længere til en bestemt grænseflade
* Tilføjet [reserveforbindelse for Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Tilføjet [indgående](/configuration/inbound/hysteria/) og [udgående](/configuration/outbound/hysteria/) Hysteria-forbindelser
* Tilføjet en [ACME-udsteder af TLS-certifikater](/configuration/shared/tls/)
* Gjort det muligt at læse konfigurationen fra standardinput (-c stdin)
* Opdateret gVisor til 20220815.0

##### 2022/08/18

* Rettet procesopslag med lwIP-stakken
* Rettet et nedbrud i Shadowsocks-serveren
* Rettet et nedbrud i TUN på Darwin
* Rettet skrivning af loggen til en fil

##### 2022/08/17

* Forbedret asynkrone DNS-transporter

##### 2022/08/16

* Tilføjet regelelementet ip_version til routing- og DNS-regler
* Tilføjet udgående [WireGuard](/configuration/outbound/wireguard/)-forbindelser

##### 2022/08/15

* Tilføjet understøttelse af regler for uid, Android-brugere og pakker i [TUN](/configuration/inbound/tun/)-routing.

##### 2022/08/13

* Rettet samtidige skrivninger i DNS

##### 2022/08/12

* Forbedret ydeevnen
* Tilføjet en UoT-indstilling for udgående [SOCKS](/configuration/outbound/socks/)-forbindelser

##### 2022/08/11

* Tilføjet en UoT-indstilling for udgående [Shadowsocks](/configuration/outbound/shadowsocks/)-forbindelser og understøttelse af UoT for alle indgående forbindelser

##### 2022/08/10

* Tilføjet fuld understøttelse af indgående [Naive](/configuration/inbound/naive/)-forbindelser
* iKirby har rettet indstillingen for standard-DNS-serveren [#9]

##### 2022/08/09

Der findes ingen tidligere ændringslog.

[#9]: https://github.com/SagerNet/sing-box/pull/9
