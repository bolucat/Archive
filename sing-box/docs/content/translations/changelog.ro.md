---
title: Jurnal de modificări
---

#### 1.15.0-beta.1

* Adăugarea suportului pentru clientul și serverul IKEv2 **1**
* Îmbunătățirea interoperabilității clientului MASQUE **2**
* Remedieri și îmbunătățiri

**1**:

Noile puncte finale [Client IKEv2](/configuration/endpoint/ikev2-client/) și [Server IKEv2](/configuration/endpoint/ikev2-server/) oferă suport pentru conexiuni VPN prin IKEv2/IPsec. Noul [server DNS IKEv2](/configuration/dns/server/ikev2/) utilizează configurările DNS furnizate de serverul VPN.

**2**:

[Clientul MASQUE](/configuration/endpoint/masque-client/) acceptă acum adrese statice pentru tunel și noi opțiuni de protocol pentru compatibilitate cu mai multe servere.

#### 1.15.0-alpha.18

* Adăugarea posibilității de reautentificare a punctului final Tailscale **1**
* Remedieri și îmbunătățiri

**1**:

Acum puteți reautentifica un punct final [Tailscale](/configuration/endpoint/tailscale/) fără a închide sesiunea, folosind clienții grafici, tabloul de bord sau comanda `sing-box api tailscale reauthenticate`.

#### 1.14.9

* Respingerea opțiunii `tun.loopback_address` în versiunile pentru iOS și tvOS distribuite prin App Store
* Remedieri și îmbunătățiri

#### 1.15.0-alpha.17

* Actualizarea tailscale la v1.106.3
* Remedieri și îmbunătățiri

#### 1.14.8

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.16

* Remedieri și îmbunătățiri

#### 1.14.7

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.15

* Remedieri și îmbunătățiri

#### 1.14.6

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.14

* Eliminarea suportului pentru go1.25 **1**
* Rezolvarea conflictului dintre pachetul clientului desktop pentru Linux și pachetul CLI **2**
* Actualizarea quic-go la v0.66.0
* Actualizarea tailscale la v1.106.1
* Remedieri și îmbunătățiri

**1**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.15.0 necesită cel puțin Go 1.26.11.

**2**:

Pachetul [clientului desktop](/clients/desktop/) pentru Linux (`SFL`) a fost redenumit din `sing-box` în `sfl` și nu mai instalează `/usr/bin/sing-box`. Utilizatorii care au deja SFL trebuie să elimine o singură dată vechiul pachet `sing-box` înainte de a instala noul pachet (datele serviciului din `/var/lib/sing-box-daemon` se păstrează).

#### 1.14.5

* Actualizarea NaiveProxy la 154.0.8037.49-2
* Rezolvarea conflictului dintre pachetul clientului desktop pentru Linux și pachetul CLI **1**
* Remedieri și îmbunătățiri

**1**:

Pachetul [clientului desktop](/clients/desktop/) pentru Linux (`SFL`) a fost redenumit din `sing-box` în `sfl` și nu mai instalează `/usr/bin/sing-box`. Utilizatorii care au deja SFL trebuie să elimine o singură dată vechiul pachet `sing-box` înainte de a instala noul pachet (datele serviciului din `/var/lib/sing-box-daemon` se păstrează).

#### 1.15.0-alpha.13

* Remedieri și îmbunătățiri

#### 1.14.4

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.12

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.11

* Remedieri și îmbunătățiri

#### 1.14.3

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.10

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.9

* Actualizarea NaiveProxy la 154.0.8037.49-2
* Remedieri și îmbunătățiri

#### 1.15.0-alpha.8

* Adăugarea criteriilor `dns_server_address` și `dns_search_domain` pentru reguli **1**
* Remedieri și îmbunătățiri

**1**:

Regulile pot verifica adresele serverelor și domeniile de căutare pe care serverele DNS le obțin de la sistem, prin DHCP sau prin VPN.

Consultați [Regulă de rutare](/configuration/route/rule/#dns_server_address) și [Regulă DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.7

* Adăugarea suportului pentru clientul și serverul MASQUE **1**
* Adăugarea suportului pentru HTTP/2, HTTP/3 și UDP în proxy-ul HTTP **2**
* Adăugarea posibilității de a fixa întregul certificat TLS **3**
* Remedieri și îmbunătățiri

**1**:

Noile puncte finale [Client MASQUE](/configuration/endpoint/masque-client/) și [Server MASQUE](/configuration/endpoint/masque-server/) permit transmiterea traficului IP printr-un proxy HTTP (CONNECT-IP) și acceptă HTTP/1.1, HTTP/2 și HTTP/3, alocarea adreselor și anunțarea rutelor. Pot utiliza stiva de rețea internă sau o interfață TUN a sistemului.

**2**:

Implementarea proxy-ului HTTP a fost rescrisă. Intrările și ieșirile HTTP acceptă acum HTTP/2, HTTP/3 și redirecționarea traficului UDP prin CONNECT-UDP.

Ieșirile HTTP utilizează acum implicit HTTP/2 și revin automat la HTTP/1.1 dacă este necesar. Configurațiile care folosesc `path` sau antetul `Host` continuă să utilizeze HTTP/1.1. Puteți activa HTTP/3 prin opțiunea `version`.

Termenul „VPN MASQUE” se referă de obicei la CONNECT-IP. Combinația dintre CONNECT și CONNECT-UDP este o extensie a funcționalității proxy-ului HTTP. IETF folosește denumirea colectivă [MASQUE](https://datatracker.ietf.org/wg/masque/about/) pentru CONNECT-UDP și CONNECT-IP. Metoda tradițională CONNECT pentru transmiterea traficului TCP prin proxy nu este în sine un protocol MASQUE.

Consultați [Intrare HTTP](/configuration/inbound/http/) și [Ieșire HTTP](/configuration/outbound/http/).

**3**:

Noile opțiuni TLS `certificate_sha256` și `client_certificate_sha256` permit fixarea amprentei SHA-256 a întregului certificat și completează opțiunile existente de fixare a cheii publice.

Consultați [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.5

* Adăugarea suportului pentru Tailcat **1**
* Remedieri și îmbunătățiri

**1**:

[Tailcat](https://github.com/tailscale/tailcat) oferă planul de date al Tailscale fără planul de control. Tunelurile WireGuard punct la punct se stabilesc prin DERP și permit traversarea NAT.

Consultați [Intrare Tailcat](/configuration/inbound/tailcat/) și [Ieșire Tailcat](/configuration/outbound/tailcat/).

Serviciul DERP poate verifica clienții Tailcat cu ajutorul noilor opțiuni `verify_client_inbound` și `verify_client_key`. Consultați [Serviciu DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Remedieri și îmbunătățiri

#### 1.14.1

* Remedieri și îmbunătățiri

#### 1.15.0-alpha.3

* Îmbunătățirea semnificativă a performanței TUN printr-o nouă stivă TCP/IP **1**
* Remedieri și îmbunătățiri

**1**:

Începând cu versiunea 1.15.0, sing-tun utilizează propria stivă TCP/IP, cu îmbunătățiri substanțiale față de toate implementările anterioare în ceea ce privește performanța de vârf, eficiența energetică și consumul de memorie. Eliminați opțiunea `stack` pentru a utiliza noua stivă.

Opțiunea `stack` este învechită și va fi eliminată în sing-box 1.17.0. Consultați [Migrare](/migration/#migrarea-stivei-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Implementarea integrală a funcționalității `auto_redirect` pe Android **1**
* Adăugarea opțiunii `on_demand` pentru punctele finale **2**
* Utilizarea unei memorii tampon la scrierea în fișierul cache **3**
* Remedieri și îmbunătățiri

**1**:

Android oferă acum suport complet pentru `auto_redirect` prin serviciul cu drepturi de root al clientului grafic sau printr-un shell cu drepturi de root.

Consultați [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Permite deconectarea punctului final atunci când este necesar.

Consultați [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Client OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) și [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Consultați [Fișier cache](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Modificări importante de la versiunea 1.13

* Clienții pentru iOS și tvOS sunt din nou disponibili în [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Adăugarea suportului pentru clientul și serverul OpenVPN **2**
* Adăugarea suportului pentru clientul OpenConnect **3**
* Adăugarea suportului pentru protocolul Snell **4**
* Adăugarea suportului pentru redirecționarea la nivelul 3 și a ieșirii de tip punte **5**
* Adăugarea suportului pentru spațiile de nume de rețea **6**
* Introducerea serviciului API sing-box, a tabloului de bord și a controlului de la distanță **7**
* Adăugarea comenzii `api` **8**
* Adăugarea serviciilor USB/IP **9**
* Adăugarea serviciului Hysteria Realm și a suportului pentru traversarea NAT în Hysteria2 **10**
* Adăugarea în Hysteria2 a imitării amprentei QUIC din Chrome, a profilului BBR, a variației aleatorii a intervalului de schimbare a portului și a ofuscării gecko **11**
* Adăugarea acțiunii `evaluate` pentru regulile DNS, a câmpurilor de verificare a răspunsurilor și a evaluării în paralel a răspunsurilor DNS **12**
* `ip_version` și `query_type` se aplică acum și interogărilor DNS interne **13**
* Clarificarea comportamentului nedefinit la verificarea corespondenței cu seturile de reguli **14**
* Adăugarea unui cache DNS optimist **15**
* Adăugarea opțiunilor pentru timpul de expirare a interogărilor DNS **16**
* Adăugarea serverului DNS mDNS și a criteriului `preferred_by` pentru regulile DNS **17**
* Adăugarea criteriilor `source_mac_address` și `source_hostname` pentru reguli **18**
* Personalizarea modului DNS pentru TUN și interceptarea implicită a traficului DNS al interfeței **19**
* Adăugarea unor opțiuni noi pentru NAT UDP **20**
* Adăugarea suportului pentru `sniff` la pre-potrivirea regulilor **21**
* Unificarea clientului HTTP **22**
* Unificarea parametrilor HTTP/2 și QUIC **23**
* Reorganizarea suportului ACME într-un sistem de furnizori de certificate **24**
* Adăugarea furnizorilor de certificate Cloudflare Origin CA și Tailscale **25**
* Adăugarea funcției de simulare a traficului TLS **26**
* Adăugarea motoarelor TLS pentru Windows și Apple și a motorului HTTP pentru Apple **27**
* Adăugarea suportului pentru serverul SSH Tailscale și Taildrop **28**
* Adăugarea suportului pentru JSON Schema **29**
* Adăugarea suportului pentru etichete multiple și `initial_path` în seturile de reguli **30**
* Adăugarea criteriului `package_name_regex` pentru regulile de rutare, regulile DNS și regulile fără antet
* Adăugarea criteriilor `query_client_subnet` și `query_dnssec` pentru regulile DNS și a opțiunii `remove_client_subnet` pentru acțiunile regulilor DNS
* Adăugarea opțiunilor pentru cifru, MAC și algoritmul de schimb de chei la ieșirea SSH
* Adăugarea intrării cloudflared
* Adăugarea opțiunilor TUN `include_mac_address` și `exclude_mac_address`
* Adăugarea opțiunii TLS `handshake_timeout`
* Adăugarea opțiunilor `listen_port` și `accept_search_domain` pentru Tailscale
* Păstrarea comentariilor la reformatare
* Eliminarea [funcționalităților învechite](/deprecated/) conform planului convenit
* Lansarea clientului [sing-box for Desktop](/clients/desktop/) pentru Windows și Linux **31**
* Adăugarea unei versiuni pentru dispozitive iOS cu jailbreak **32**
* Completare automată în editorul JSON, raport de consum energetic, criptarea rapoartelor exportate și îmbunătățiri ale programului de actualizare în clienții pentru platformele Apple, Android și desktop
* Adăugarea canalelor de distribuție beta, testing și oldstable pentru pachetele Linux și imaginile Docker **33**
* Eliminarea suportului pentru go1.24 **34**
* Actualizarea quic-go la v0.61.0
* Actualizarea gVisor la 20260727.0
* Actualizarea Tailscale la v1.102.1
* Actualizarea uTLS la v1.8.7
* Actualizarea NaiveProxy la v150.0.7871.63-2

**1**:

Clienții pentru platformele Apple au fost transferați într-un cont nou de dezvoltator Apple, iar clienții pentru iOS și tvOS sunt din nou disponibili în App Store sub numele sing-box MT. Utilizatorii versiunii anterioare din App Store (sing-box VT) trebuie să instaleze noua aplicație.

Din cauza restricțiilor privind drepturile acordate aplicației, SFM nu mai este disponibil în App Store pentru macOS. Utilizați [versiunea independentă](/clients/apple/#descărcare-versiunea-autonomă-pentru-macos). Aceasta nu preia profilurile și configurările aplicației anterioare. Consultați [Migrare](/migration/#migrarea-datelor-clientului-autonom-pentru-macos-migrate-the-macos-standalone-client-data).

**2**:

Noile puncte finale [Client OpenVPN](/configuration/endpoint/openvpn-client/) și [Server OpenVPN](/configuration/endpoint/openvpn-server/) sunt compatibile cu clienții și serverele OpenVPN standard. Acestea acceptă modul cu cheie statică, cifrurile și funcțiile hash vechi, verificările de certificat compatibile cu OpenVPN și opțiunile de adresare în tunel, de calcul al MSS, de configurare a ferestrelor de protecție împotriva retransmiterii și a temporizatoarelor și de renegociere TLS. Noul [server DNS OpenVPN](/configuration/dns/server/openvpn/) utilizează opțiunile DNS transmise de serverele OpenVPN. Autentificarea interactivă a clientului este disponibilă prin clienții grafici sing-box și prin [tabloul de bord](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Noul punct final [Client OpenConnect](/configuration/endpoint/openconnect/) acceptă servere VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure și Juniper Network Connect. Oferă autentificare unică (SSO) pentru AnyConnect, reutilizarea sesiunilor de autentificare existente, autentificare OIDC cu token Bearer, compresie AnyConnect și verificarea gazdei Fortinet prin [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Noul [server DNS OpenConnect](/configuration/dns/server/openconnect/) utilizează rezolvatoarele DNS furnizate de server pentru rezoluția diferențiată pe domenii (split DNS). Autentificarea interactivă este disponibilă prin clienții grafici sing-box și prin [tabloul de bord](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Echipa Surge consideră că păstrarea codului sursă închis și limitarea răspândirii protocolului [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) îl pot face să treacă neobservat, însă în 2026 acest lucru nu mai este posibil. Snell are în continuare avantaje pe care alte protocoale cu trafic aparent aleatoriu nu le oferă, precum multiplexarea cu păstrarea integrală a semanticii TCP și diversitatea caracteristicilor traficului. De aceea, în loc să reinventăm roata, [l-am implementat în Go](https://github.com/SagerNet/sing-snell) cu toate funcționalitățile, cu excepția proxy-ului QUIC din v5. Comportamentul este cât mai apropiat de cel al implementării oficiale, iar performanța este cel puțin la același nivel.

Consultați [Intrare Snell](/configuration/inbound/snell/) și [Ieșire Snell](/configuration/outbound/snell/).

**5**:

Pornind de la suportul pentru proxy ICMP introdus în sing-box 1.13.0, traficul TCP și UDP de la intrările de nivel 3 (TUN, WireGuard și Tailscale) poate fi acum redirecționat direct la nivelul 3 către punctele finale WireGuard și Tailscale, fără conversie de la nivelul 3 la nivelul 4.

Noua ieșire [`bridge`](/configuration/outbound/bridge/) este echivalentul la nivelul 3 al ieșirii `direct`. Aceasta transmite traficul de nivel 3 (TCP, UDP și ICMP) de la o interfață TUN sau de la alte puncte finale de nivel 3 direct printr-o interfață de rețea. Necesită privilegii speciale și este disponibilă pe Linux, macOS, Windows (prin WinDivert), Android cu acces root și iOS cu jailbreak. Funcționează și cu criteriul [`preferred_by`](/configuration/route/rule/#preferred_by) din regulile de rutare.

Consultați [Pre-potrivire](/configuration/shared/pre-match/).

**6**:

Noua opțiune [`network_namespaces`](/configuration/network-namespace/) definește spațiile de nume de rețea Linux pentru intrări și ieșiri. Acestea sunt referite prin etichetă în noul câmp [`netns`](/configuration/inbound/tun/#netns) al intrării TUN și în câmpurile `netns` existente pentru [ascultare](/configuration/shared/listen/#netns) și [conectare](/configuration/shared/dial/#netns).

Tipul [`unshare`](/configuration/network-namespace/unshare/) creează spațiul de nume la pornire fără a necesita drepturi de root. Astfel, sing-box poate furniza fără drepturi de root o interfață TUN (inclusiv `auto_route` și `auto_redirect`) într-un spațiu de nume pe care îl puteți accesa cu `nsenter`.

**7**:

Noul [serviciu API sing-box](/configuration/service/api/) este un server gRPC pentru monitorizarea și controlul instanței sing-box în curs de rulare. Acesta oferă aceeași interfață pe care clienții grafici o utilizează local pentru starea serviciului, jurnale, grupuri de ieșiri (selecție și teste URL), modul Clash, urmărirea conexiunilor și instrumente precum testele de calitate a rețelei, testele STUN și operațiile Tailscale. Prin opțiunea [`dashboard`](/configuration/service/api/#dashboard), serviciul poate și să descarce, să actualizeze și să pună la dispoziție [sing-box-dashboard](/configuration/service/api/#dashboard) direct pe portul pe care ascultă.

Clienții grafici pot controla de la distanță instanțele sing-box care rulează serviciul API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) este un nou client web pentru serviciul API care oferă aproape aceeași experiență ca aplicațiile cu interfață grafică. O instanță publică este disponibilă la <http://sing-box-dashboard.sagernet.org> (adresă scurtă – dash.sing-box.app).

**8**:

Noua comandă `sing-box api` este un client în linia de comandă pentru [serviciul API](/configuration/service/api/) și oferă aceleași operații disponibile în clienții grafici și în tabloul de bord.

**9**:

Noile servicii [Server USB/IP](/configuration/service/usbip-server/) și [Client USB/IP](/configuration/service/usbip-client/) exportă și importă dispozitive USB prin protocolul [USB/IP](https://usbip.sourceforge.net/). Acestea se bazează pe [sing-usbip](https://github.com/SagerNet/sing-usbip), care permite conectarea și deconectarea dispozitivelor în timpul funcționării și rămâne interoperabil cu protocolul USB/IP standard. Exportul dispozitivelor locale selectate în configurație (`provider: default`) se face din linia de comandă pe Linux, Windows și macOS și necesită privilegii ridicate (pe macOS mai sunt necesare o versiune compilată cu CGO și dezactivarea funcției System Integrity Protection). Cu `provider: dynamic`, clienții grafici sau [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) furnizează dispozitivele în timpul execuției prin serviciul API.

**10**:

Noul [serviciu Hysteria Realm](/configuration/service/hysteria-realm/) facilitează stabilirea conexiunilor Hysteria2 cu traversarea NAT. Serverele Hysteria2 aflate în spatele unui NAT se înregistrează în Realm prin noul câmp de intrare [`realm`](/configuration/inbound/hysteria2/#realm), iar clienții se conectează la ele prin Realm folosind noul câmp de ieșire [`realm`](/configuration/outbound/hysteria2/#realm). Opțiunea [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) limitează conexiunile la Realm la o singură versiune IP, iar [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) menține o mapare de port UDP pe gateway-ul local prin UPnP sau NAT-PMP.

**11**:

Conexiunile clienților Hysteria2 imită acum implicit negocierea QUIC din Chrome, ceea ce face traficul mai greu de identificat după amprenta negocierii. Deoarece Chrome nu declară că acceptă Ed25519, negocierea cu serverele care utilizează certificate Ed25519 va eșua. Consultați [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Au fost adăugate și [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) și un nou tip de ofuscare a traficului QUIC, `gecko`, alături de `salamander`. Pentru acesta se pot configura [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) și [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Câmpurile de verificare a răspunsului ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) și [`response_extra`](/configuration/dns/rule/#response_extra)) se aplică răspunsului DNS evaluat. Noul câmp [`match_response`](/configuration/dns/rule/#match_response) le activează, iar o acțiune [`evaluate`](/configuration/dns/rule_action/#evaluate) a unei reguli DNS anterioare le furnizează valorile. O acțiune [`respond`](/configuration/dns/rule_action/#respond) poate returna direct răspunsul evaluat.

Acțiunea `evaluate` poate atribui fiecărui răspuns o etichetă `tag`, astfel încât mai multe răspunsuri evaluate să poată coexista și să poată fi selectate prin reguli `match_response` cu etichete. Noul câmp [`race`](/configuration/dns/rule_action/#race) permite evaluarea în paralel a regulilor care depind de răspuns. Se aplică prima regulă îndeplinită, iar celelalte interogări sunt anulate. Opțiunea `speculative` poate lansa interogări `evaluate` și `route` cât timp regulile evaluate în paralel încă așteaptă un răspuns.

În consecință, sunt învechite câmpurile vechi de filtrare a adreselor din regulile DNS (`ip_cidr` și `ip_is_private` fără `match_response`), opțiunea veche `strategy` pentru acțiunile regulilor DNS și criteriul vechi `rule_set_ip_cidr_accept_empty` din regulile DNS. Toate trei vor fi eliminate în sing-box 1.16.0. Consultați [Migrare](/migration/#migrarea-câmpurilor-de-filtrare-a-adreselor-către-potrivirea-răspunsului-migrate-address-filter-fields-to-response-matching).

**13**:

Câmpurile `ip_version` și `query_type` din regulile DNS și `query_type` din seturile de reguli referite se aplică acum la fiecare evaluare a regulilor DNS, inclusiv la rezolvarea internă a numelor de domenii fără a specifica un server DNS (de exemplu, prin acțiunea de rutare `resolve` fără `server` configurat). Combinarea acestor câmpuri în aceeași configurație DNS cu oricare dintre câmpurile DNS vechi declarate învechite la punctul **12** nu mai este acceptată și este respinsă la pornire. Consultați [Migrare](/migration/#modificări-de-comportament-pentru-ip_version-și-query_type-în-regulile-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Până acum, verificarea unui set de reguli a fost descrisă ca o combinare a câmpurilor din regulile setului cu cele din regula care face referire la set. Această descriere este însă intuitivă doar când setul conține o singură regulă de tip `default` fără `invert`. Combinarea câmpurilor se limitează acum la acest caz. Orice alt set de reguli este tratat ca un câmp separat (`other field`). Condiția este îndeplinită dacă oricare dintre regulile din set se îndeplinește independent. În cazurile corectate, comportamentul anterior era practic nedefinit, contraintuitiv și greu de înțeles. Prin urmare, nu considerăm că modificarea afectează compatibilitatea, cu excepția configurațiilor care funcționau fără ca autorii lor să înțeleagă de ce.

**15**:

Cache-ul DNS optimist returnează imediat un răspuns expirat din cache și îl actualizează în fundal, reducând latențele cele mai mari la interogările repetate. Se activează prin [`optimistic`](/configuration/dns/#optimistic) în opțiunile DNS și poate fi păstrat între reporniri prin noua opțiune [`store_dns`](/configuration/experimental/cache-file/#store_dns) a fișierului cache. Câmpul [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) este disponibil și pentru fiecare interogare în acțiunile regulilor DNS și în acțiunea `resolve` a regulilor de rutare.

Opțiunea DNS `independent_cache` și opțiunea `store_rdrc` a fișierului cache (înlocuită cu `store_dns`) sunt acum învechite. Ambele vor fi eliminate în sing-box 1.16.0. Consultați [Migrare](/migration/#migrarea-cache-ului-dns-independent-migrate-independent-dns-cache).

**16**:

A fost adăugată opțiunea [`dns.timeout`](/configuration/dns/#timeout), a cărei valoare poate fi suprascrisă pentru fiecare interogare printr-o [acțiune a regulii DNS](/configuration/dns/rule_action/#timeout) sau prin [acțiunea `resolve` a regulii de rutare](/configuration/route/rule_action/#timeout). A fost adăugat și câmpul `timeout` în [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Noul [server DNS mDNS](/configuration/dns/server/mdns/) trimite interogări prin multicast în rețeaua locală. [Serverul DNS local](/configuration/dns/server/local/) implicit rezolvă acum și numele din `*.local.` și din zonele de rezoluție inversă pentru adresele IPv4 și IPv6 locale legăturii. Noua opțiune [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) permite obținerea răspunsurilor pentru numele de gazdă cu o singură etichetă prin [rezolvatorul de vecini](/configuration/shared/neighbor/).

Noul criteriu [`preferred_by`](/configuration/dns/rule/#preferred_by) din regulile DNS identifică domeniile pe care serverele DNS enumerate le consideră nume preferate. Sunt acceptate tipurile de server `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` și `resolved`.

**18**:

Noi criterii pentru identificarea dispozitivelor din rețeaua locală după adresa MAC și numele gazdei prin [rezolvarea vecinilor](/configuration/shared/neighbor/). Sunt disponibile pe Linux și macOS și în clienții grafici pentru Android și macOS.

Consultați [Regulă de rutare](/configuration/route/rule/#source_mac_address) și [Regulă DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Au fost adăugate opțiunile [`dns_mode`](/configuration/inbound/tun/#dns_mode) și [`dns_address`](/configuration/inbound/tun/#dns_address) pentru intrarea TUN. Modul implicit `hijack` configurează acum DNS-ul interfeței prin mecanismul nativ al platformei (`systemd-resolved` pe Linux, DNS per interfață pe Windows și pe platformele Apple) și activează interceptarea traficului DNS la nivelul platformei (o regulă `iproute2` pe Linux, DNAT prin nftables când este activată opțiunea `auto_redirect` și filtre WFP pe Windows când este activată opțiunea `strict_route`).

**20**:

Noile câmpuri [NAT UDP](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) și [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) configurează comportamentul de mapare și filtrare NAT și numărul maxim de sesiuni NAT UDP pentru intrările TUN și TProxy și pentru punctul final WireGuard.

**21**:

Acțiunea `sniff` funcționează acum la pre-potrivirea regulilor pentru conexiunile UDP.

Consultați [Pre-potrivire](/configuration/shared/pre-match/#sniff).

**22**:

Noua opțiune de nivel superior [`http_clients`](/configuration/shared/http-client/) definește clienți HTTP reutilizabili (motor, versiune, modul de conectare, TLS și parametri HTTP/2 și QUIC). Componentele care trimit cereri HTTP – seturile de reguli la distanță, furnizorii de certificate ACME și Cloudflare Origin CA și opțiunea `verify_client_url` a serviciului DERP – acceptă acum un obiect client HTTP definit local sau eticheta unei intrări din `http_clients`. Acestea înlocuiesc câmpurile de conectare și TLS definite anterior în fiecare componentă.

[`route.default_http_client`](/configuration/route/#default_http_client) selectează clientul implicit pentru seturile de reguli la distanță. Vechiul mecanism de rezervă (utilizarea ieșirii implicite când `http_clients` este complet gol) este învechit și va fi eliminat în sing-box 1.16.0 împreună cu vechea opțiune `download_detour` pentru seturile de reguli la distanță.

**23**:

Parametrii [HTTP/2](/configuration/shared/http2/) și [QUIC](/configuration/shared/quic/) sunt acum comuni ieșirilor bazate pe QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) și clienților HTTP care utilizează HTTP/2 sau HTTP/3.

Câmpurile de ajustare `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` și `disable_mtu_discovery` din Hysteria v1 sunt acum învechite și vor fi eliminate în sing-box 1.16.0.

**24**:

Opțiunile ACME definite direct în TLS sunt învechite și au fost înlocuite cu sistemul de [furnizori de certificate](/configuration/shared/certificate-provider/), referit prin noul câmp TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Furnizorul [ACME](/configuration/shared/certificate-provider/acme/) oferă în plus opțiunile `account_key`, `key_type`, `profile` (inclusiv certificate pentru adrese IP) și `http_client`, iar furnizorii de [validare DNS-01](/configuration/shared/dns01_challenge/) oferă în plus opțiunile `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` și `override_domain`. Consultați [Migrare](/migration/#migrarea-acme-integrat-către-furnizor-de-certificate-migrate-inline-acme-to-certificate-provider).

**25**:

Consultați [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) și [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Au fost adăugate câmpurile TLS de ieșire [`spoof`](/configuration/shared/tls/#spoof) și [`spoof_method`](/configuration/shared/tls/#spoof_method) și câmpurile [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) și [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) pentru acțiunile regulilor de rutare. Când funcția este activată, înaintea negocierii reale se trimite un mesaj ClientHello fals cu un SNI de pe lista de permisiuni pentru a induce în eroare echipamentele intermediare care filtrează după SNI. Sunt necesare `CAP_NET_RAW` și `CAP_NET_ADMIN` sau drepturi de root pe Linux și macOS și drepturi de administrator pe Windows (ARM64 nu este acceptat).

**27**:

Noua valoare `windows` a câmpului TLS de ieșire [`engine`](/configuration/shared/tls/#engine) efectuează negocierea TLS prin Schannel folosind SSPI pe Windows începând cu versiunea 17763.

Noua valoare `apple` a câmpului TLS de ieșire `engine` efectuează negocierea TLS prin `Network.framework`, iar noua valoare `apple` a [câmpului `engine` al clientului HTTP](/configuration/shared/http-client/#engine) direcționează cererile HTTP prin `NSURLSession`.

**28**:

Noul câmp [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) pornește un server SSH Tailscale pe portul 22 din tailnet. Accesul este controlat prin lista de control al accesului (ACL) pentru SSH din consola de administrare Tailscale.

Punctele finale [Tailscale](/configuration/endpoint/tailscale/) acceptă acum și [Taildrop](https://tailscale.com/kb/1106/taildrop). Fișierele primite sunt stocate în directorul configurat prin [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Puteți trimite și gestiona fișiere prin clienții grafici, prin tabloul de bord sau cu comanda `sing-box api`.

**29**:

sing-box oferă acum o [schemă JSON](/configuration/schema/) pentru configurație, care permite completarea automată și validarea în editoarele compatibile. Puteți selecta schema publicată împreună cu documentația prin noul câmp de nivel superior `$schema`, iar noua comandă `sing-box schema` generează o schemă corespunzătoare executabilului curent și etichetelor sale de compilare.

**30**:

Câmpul [`tag`](/configuration/rule-set/#tag) al seturilor de reguli acceptă acum o listă de etichete pentru a defini simultan mai multe seturi de reguli cu celelalte opțiuni comune. Fiecare etichetă înlocuiește substituentul `{tag}` din `path` sau `url`. Noua opțiune [`initial_path`](/configuration/rule-set/#initial_path) furnizează conținutul inițial al seturilor de reguli la distanță.

**31**:

Noul client [sing-box for Desktop](/clients/desktop/) oferă aceeași experiență ca ceilalți clienți grafici standard sing-box. Este disponibil pentru Windows 10 sau ulterior (x64 / x86 / arm64) și Linux (x64 / arm64 / armv7l) și se distribuie prin [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

O nouă versiune a clientului [sing-box for Apple](/clients/apple/) pentru iOS cu jailbreak este disponibilă ca pachet `.deb` pentru dispozitive cu jailbreak de tip rootless și iOS 15.0 sau ulterior, prin [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Spre deosebire de versiunile din App Store și TestFlight, aceasta poate rula un [server SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) pe dispozitiv și acceptă [identificarea proceselor](/configuration/route/rule/#process_name) în regulile de rutare și DNS.

**33**:

Pachetele Linux și imaginile Docker sunt publicate acum pe patru canale de distribuție – `sing-box` / `latest` (versiunea stabilă), `sing-box-beta` / `latest-beta` (versiunea preliminară a ramurii stabile), `sing-box-testing` / `latest-testing` (ramura de testare) și `sing-box-oldstable` / `latest-oldstable` (ramura stabilă anterioară).

**34**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.14.0 necesită cel puțin Go 1.25.

#### 1.14.0-rc.5

* Remedieri și îmbunătățiri

#### 1.13.21

* Remedieri și îmbunătățiri

#### 1.14.0-rc.4

* Remedieri și îmbunătățiri

#### 1.13.20

* Remedieri și îmbunătățiri

#### 1.14.0-rc.2

* Migrarea clienților pentru platformele Apple într-un cont nou de dezvoltator Apple **1**
* Remedieri și îmbunătățiri

**1**:

Clientul independent pentru macOS nu preia profilurile și configurările anterioare. Consultați [Migrare](/migration/#migrarea-datelor-clientului-autonom-pentru-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Remedieri și îmbunătățiri

#### 1.13.19

* Remedieri și îmbunătățiri

#### 1.14.0-beta.16

* Remedieri și îmbunătățiri

#### 1.14.0-beta.15

* Adăugarea comenzii `api` **1**
* Adăugarea suportului pentru Taildrop **2**
* Adăugarea opțiunii `listen_port` pentru punctul final Tailscale
* Remedieri și îmbunătățiri

**1**:

Noua comandă `sing-box api` este un client în linia de comandă pentru [serviciul API](/configuration/service/api/) și oferă aceleași operații disponibile în clienții grafici și în tabloul de bord.

**2**:

Punctele finale [Tailscale](/configuration/endpoint/tailscale/) acceptă acum [Taildrop](https://tailscale.com/kb/1106/taildrop), funcția de partajare a fișierelor din Tailscale. Fișierele primite sunt stocate în directorul configurat prin noua opțiune [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (implicit `Taildrop`). Puteți trimite și gestiona fișiere prin clienții grafici, prin tabloul de bord sau cu noua comandă `sing-box api`.

#### 1.14.0-beta.14

* Remedieri și îmbunătățiri

#### 1.13.18

* Actualizarea naiveproxy la v150.0.7871.63-1
* Remedieri și îmbunătățiri

#### 1.14.0-beta.10

* Remedieri și îmbunătățiri

#### 1.14.0-beta.7

* Adăugarea opțiunii de imitare a amprentei QUIC din Chrome în Hysteria2 **1**
* Actualizarea quic-go la v0.61.0
* Actualizarea tailscale la v1.102.1
* Actualizarea gvisor la 20260727.0
* Remedieri și îmbunătățiri

**1**:

Conexiunile clienților Hysteria2 imită acum implicit negocierea QUIC din Chrome, ceea ce face traficul mai greu de identificat după amprenta negocierii. Deoarece Chrome nu declară că acceptă Ed25519, negocierea cu serverele care utilizează certificate Ed25519 va eșua. Consultați [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Eliminarea implicită a metadatelor clientului din cererile AnyTLS **1**
* Actualizarea naiveproxy la v150.0.7871.63-1
* Remedieri și îmbunătățiri

**1**:

Am constatat că implementarea clientului AnyTLS trimite metadate pe care **serverul cu sursă deschisă nu le utilizează**. Există sesizări potrivit cărora unii furnizori le folosesc pentru a crea profiluri ale utilizatorilor și a-i discrimina. Acum, în mod implicit, nu se trimit astfel de date, iar conținutul lor poate fi personalizat. Consultați [Metadatele clientului AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Eliminarea implicită a metadatelor clientului din cererile AnyTLS **1**
* Remedieri și îmbunătățiri

**1**:

Am constatat că implementarea clientului AnyTLS trimite metadate pe care **serverul cu sursă deschisă nu le utilizează**. Există sesizări potrivit cărora unii furnizori le folosesc pentru a crea profiluri ale utilizatorilor și a-i discrimina. Acum, în mod implicit, nu se trimit astfel de date, iar conținutul lor poate fi personalizat. Consultați [Metadatele clientului AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Remedieri și îmbunătățiri

#### 1.13.15

* Remedieri și îmbunătățiri

#### 1.14.0-beta.2

* Adăugarea suportului pentru [JSON Schema](/configuration/schema/) **1**
* Remedieri și îmbunătățiri

**1**:

sing-box oferă acum o schemă JSON pentru configurație, care permite completarea automată și validarea în editoarele compatibile. Puteți selecta schema publicată împreună cu documentația prin noul câmp de nivel superior `$schema`, iar noua comandă `sing-box schema` generează o schemă corespunzătoare executabilului curent și etichetelor sale de compilare.

Am îmbunătățit și editorul JSON din clienții grafici pentru macOS, Android, Windows și Linux și am adăugat completarea automată pe baza schemei.

#### 1.14.0-beta.1

* Clarificarea comportamentului nedefinit la verificarea corespondenței cu seturile de reguli **1**
* Adăugarea suportului pentru evaluarea în paralel a răspunsurilor DNS **2**
* Remedieri și îmbunătățiri

**1**:

Până acum, verificarea unui set de reguli a fost descrisă ca o combinare a câmpurilor din regulile setului cu cele din regula care face referire la set. Această descriere este însă intuitivă doar când setul conține o singură regulă de tip `default` fără `invert`. Combinarea câmpurilor se limitează acum la acest caz. Orice alt set de reguli este tratat ca un câmp separat (`other field`). Condiția este îndeplinită dacă oricare dintre regulile din set se îndeplinește independent. În cazurile corectate, comportamentul anterior era practic nedefinit, contraintuitiv și greu de înțeles. Prin urmare, nu considerăm că modificarea afectează compatibilitatea, cu excepția configurațiilor care funcționau fără ca autorii lor să înțeleagă de ce.

**2**:

Acțiunea [`evaluate`](/configuration/dns/rule_action/#evaluate) poate acum atribui fiecărui răspuns o etichetă `tag`, astfel încât mai multe răspunsuri evaluate să poată coexista și să poată fi selectate prin reguli [`match_response`](/configuration/dns/rule/#match_response) cu etichete. Noul câmp [`race`](/configuration/dns/rule_action/#race) permite evaluarea în paralel a regulilor care depind de răspuns. Se aplică prima regulă îndeplinită, iar celelalte interogări sunt anulate. Noua opțiune `speculative` poate lansa interogări `evaluate` și `route` cât timp regulile evaluate în paralel încă așteaptă un răspuns, reducând latența cu prețul unor interogări ale căror rezultate ar putea rămâne neutilizate.

#### 1.14.0-alpha.50

* Îmbunătățirea interoperabilității OpenVPN **1**
* Îmbunătățirea interoperabilității OpenConnect **2**
* Adăugarea suportului pentru verificarea gazdei Fortinet **3**
* Remedieri și îmbunătățiri

**1**:

Clientul și serverul OpenVPN sunt acum interoperabile cu mai multe configurații existente datorită modului cu cheie statică, suportului pentru mai multe cifruri și funcții hash vechi și verificărilor compatibile cu OpenVPN privind scopul certificatului, utilizarea cheii, utilizarea extinsă a cheii și profilul certificatului. De asemenea, acceptă mai multe opțiuni OpenVPN pentru adresarea în tunel, calculul MSS, ferestrele de protecție împotriva retransmiterii, temporizatoare și renegocierea TLS. Noul [server DNS OpenVPN](/configuration/dns/server/openvpn/) poate utiliza atât opțiunile DNS moderne, cât și pe cele vechi transmise de serverele OpenVPN, iar serverul sing-box le poate transmite în ambele forme.

**2**:

Clientul OpenConnect acceptă acum sesiunile de autentificare existente, autentificarea OIDC cu token Bearer, câmpuri suplimentare pentru platformă și identitatea mobilă AnyConnect, compresia AnyConnect și opțiuni pentru MTU, intervalele DPD și de reconectare, menținerea conexiunilor TCP, stabilirea încrederii în certificatele TLS și fixarea acestora. Noul [server DNS OpenConnect](/configuration/dns/server/openconnect/) poate utiliza rezolvatoarele furnizate de server pentru rezoluția diferențiată pe domenii (split DNS) și, dacă opțiunea este activată, rezolvatoarele generale furnizate de server.

**3**:

Punctul final [Client OpenConnect](/configuration/endpoint/openconnect/) poate acum trimite rezultatele verificării gazdei Fortinet prin noua opțiune [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Adăugarea suportului pentru SSO în AnyConnect **1**
* Adăugarea suportului pentru Linux în [aplicația client pentru desktop](/clients/desktop/) **2**
* Remedieri și îmbunătățiri

**1**:

Punctul final [Client OpenConnect](/configuration/endpoint/openconnect/) acceptă acum autentificarea unică (SSO) pe serverele Cisco AnyConnect prin clienții grafici sing-box.

**2**:

Clientul [sing-box for Desktop](/clients/desktop/) este disponibil acum pentru Linux (x64 / arm64 / armv7l) în [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Adăugarea suportului pentru clientul și serverul OpenVPN **1**
* Adăugarea suportului pentru clientul OpenConnect **2**
* Remedieri și îmbunătățiri

**1**:

Noile puncte finale [Client OpenVPN](/configuration/endpoint/openvpn-client/) și [Server OpenVPN](/configuration/endpoint/openvpn-server/) sunt compatibile cu clienții și serverele OpenVPN standard. Autentificarea interactivă a clientului este disponibilă prin clienții grafici sing-box și prin [tabloul de bord](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Noul punct final [Client OpenConnect](/configuration/endpoint/openconnect/) acceptă servere VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure și Juniper Network Connect. Autentificarea interactivă este disponibilă prin clienții grafici sing-box și prin [tabloul de bord](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Adăugarea suportului pentru etichete multiple în seturile de reguli **1**
* Adăugarea unor opțiuni noi pentru NAT UDP **2**
* Remedieri și îmbunătățiri

**1**:

Câmpul [`tag`](/configuration/rule-set/#tag) al seturilor de reguli acceptă acum o listă de etichete pentru a defini simultan mai multe seturi de reguli cu celelalte opțiuni comune. Fiecare etichetă înlocuiește substituentul `{tag}` din `path` sau `url`.

**2**:

Noile câmpuri [NAT UDP](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) și [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) configurează comportamentul de mapare și filtrare NAT și numărul maxim de sesiuni NAT UDP pentru intrările TUN și TProxy și pentru punctul final WireGuard.

#### 1.14.0-alpha.45

* Îmbunătățirea aplicației client pentru Windows **1**
* Remedieri și îmbunătățiri

**1**:

[Clientul pentru Windows](/clients/desktop/) include acum un program de actualizare și acceptă partajarea nativă în Windows a profilurilor sing-box și a fișierelor JSON. De asemenea, a fost remediată problema terminalului SSH Tailscale. [Serverul SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) poate acum deschide sesiuni pentru orice utilizator local în clientul grafic, în timp ce clientul în linia de comandă rămâne limitat la utilizatorul sub care rulează sing-box. În plus, configurațiile care utilizează privilegii fără legătură cu rețeaua sunt acum respinse implicit. Pentru a le permite, este disponibil un mod nesigur.

#### 1.14.0-alpha.44

* Lansarea [noii noastre aplicații client pentru Windows](/clients/desktop/) **1**
* Remedieri și îmbunătățiri

**1**:

Noul [client pentru Windows](/clients/desktop/) oferă aceeași experiență ca ceilalți clienți grafici standard sing-box. Este disponibil pentru Windows 10 sau ulterior (x64 / x86 / arm64) și se distribuie sub forma unui program de instalare prin [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Adăugarea suportului pentru spațiile de nume de rețea **1**
* Remedieri și îmbunătățiri

**1**:

Noua opțiune [`network_namespaces`](/configuration/network-namespace/) definește spațiile de nume de rețea Linux pentru intrări și ieșiri. Acestea sunt referite prin etichetă în noul câmp [`netns`](/configuration/inbound/tun/#netns) al intrării TUN și în câmpurile `netns` existente pentru [ascultare](/configuration/shared/listen/#netns) și [conectare](/configuration/shared/dial/#netns).

Tipul [`unshare`](/configuration/network-namespace/unshare/) creează spațiul de nume la pornire fără a necesita drepturi de root. Astfel, sing-box poate furniza fără drepturi de root o interfață TUN (inclusiv `auto_route` și `auto_redirect`) într-un spațiu de nume pe care îl puteți accesa cu `nsenter`.

#### 1.14.0-alpha.42

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.41

* Adăugarea suportului pentru ieșirea de tip punte pe Windows **1**
* Adăugarea suportului pentru `preferred_by` la ieșirea de tip punte **2**
* Adăugarea posibilității de a limita versiunea IP pentru conexiunile Hysteria2 Realm **3**
* Adăugarea mapării porturilor pentru Hysteria2 Realm **4**
* Remedieri și îmbunătățiri

**1**:

Ieșirea [`bridge`](/configuration/outbound/bridge/) este acum disponibilă pe Windows prin WinDivert și necesită drepturi de administrator.

**2**:

Ieșirea [`bridge`](/configuration/outbound/bridge/) funcționează acum cu criteriul [`preferred_by`](/configuration/route/rule/#preferred_by) din regulile de rutare. Se recomandă utilizarea criteriului `preferred_by` drept condiție pentru aplicarea regulii `route`, deoarece acesta se îndeplinește doar la [pre-potrivire](/configuration/shared/pre-match/) și exclude adresele locale care nu pot fi rutate.

**3**:

Noul câmp [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) pentru intrări și ieșiri limitează conexiunile la Realm (STUN, deschiderea unei căi prin NAT și calea QUIC rezultată) la o singură versiune IP.

**4**:

Noul câmp [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) pentru intrări și ieșiri menține o mapare de port UDP pe gateway-ul local prin UPnP sau NAT-PMP și îmbunătățește fiabilitatea deschiderii unei căi prin NAT în spatele gateway-urilor compatibile.

#### 1.14.0-alpha.40

* Adăugarea ieșirii de tip punte **1**
* Remedieri și îmbunătățiri

**1**:

Noua ieșire `bridge` este echivalentul la nivelul 3 al ieșirii `direct`. Aceasta transmite traficul de nivel 3 (TCP, UDP și ICMP) de la o interfață TUN sau de la alte puncte finale de nivel 3 direct printr-o interfață de rețea, fără conversie de la nivelul 3 la nivelul 4. Necesită privilegii speciale și este disponibilă pe Linux, macOS, Android cu acces root și iOS cu jailbreak.

Consultați [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Adăugarea suportului pentru redirecționarea la nivelul 3 **1**
* Remedieri și îmbunătățiri

**1**:

Pornind de la suportul pentru proxy ICMP introdus în sing-box 1.13.0, traficul TCP și UDP de la intrările de nivel 3 (TUN, WireGuard și Tailscale) poate fi acum redirecționat direct la nivelul 3 către punctele finale WireGuard și Tailscale, fără conversie de la nivelul 3 la nivelul 4.

Consultați [Pre-potrivire](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Adăugarea suportului pentru protocolul Snell **1**
* Remedieri și îmbunătățiri

**1**:

Echipa Surge consideră că păstrarea codului sursă închis și limitarea răspândirii protocolului [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) îl pot face să treacă neobservat, însă în 2026 acest lucru nu mai este posibil. Snell are în continuare avantaje pe care alte protocoale cu trafic aparent aleatoriu nu le oferă, precum multiplexarea cu păstrarea integrală a semanticii TCP și diversitatea caracteristicilor traficului. De aceea, în loc să reinventăm roata, [l-am implementat în Go](https://github.com/SagerNet/sing-snell) cu toate funcționalitățile, cu excepția proxy-ului QUIC din v5. Comportamentul este cât mai apropiat de cel al implementării oficiale, iar performanța este cel puțin la același nivel.

Consultați [Intrare Snell](/configuration/inbound/snell/) și [Ieșire Snell](/configuration/outbound/snell/).

#### 1.13.14

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.33

* Adăugarea unei versiuni pentru dispozitive iOS cu jailbreak **1**
* Remedieri și îmbunătățiri

**1**:

O nouă versiune a clientului [sing-box for Apple](/clients/apple/) pentru iOS cu jailbreak este disponibilă ca pachet `.deb` pentru dispozitive cu jailbreak de tip rootless și iOS 15.0 sau ulterior, prin [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Spre deosebire de versiunile din App Store și TestFlight, aceasta poate rula un [server SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) pe dispozitiv și acceptă [identificarea proceselor](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` etc.) în regulile de rutare și DNS.

#### 1.14.0-alpha.32

* Adăugarea suportului pentru tabloul de bord în serviciul API **1**
* Adăugarea serviciului USB/IP **2**
* Remedieri și îmbunătățiri

**1**:

[Serviciul API sing-box](/configuration/service/api/) poate acum să descarce, să actualizeze și să pună la dispoziție [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) direct pe portul pe care ascultă, prin noua opțiune [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Noile servicii [Server USB/IP](/configuration/service/usbip-server/) și [Client USB/IP](/configuration/service/usbip-client/) exportă și importă dispozitive USB prin protocolul [USB/IP](https://usbip.sourceforge.net/). Acestea se bazează pe [sing-usbip](https://github.com/SagerNet/sing-usbip), care permite conectarea și deconectarea dispozitivelor în timpul funcționării și rămâne interoperabil cu protocolul USB/IP standard. Exportul dispozitivelor locale selectate în configurație (`provider: default`) se face din linia de comandă pe Linux, Windows și macOS și necesită privilegii ridicate (pe macOS mai sunt necesare o versiune compilată cu CGO și dezactivarea funcției System Integrity Protection). Cu `provider: dynamic`, clienții grafici pentru macOS și Android sau [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) furnizează dispozitivele în timpul execuției prin serviciul API.

#### 1.14.0-alpha.31

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.30

* Introducerea serviciului API sing-box **1**
* Introducerea controlului de la distanță pe platformele Apple și pe Android **2**
* Lansarea sing-box Dashboard **3**
* Remedieri și îmbunătățiri

**1**:

Noul [serviciu API sing-box](/configuration/service/api/) este un server gRPC pentru monitorizarea și controlul instanței sing-box în curs de rulare. Acesta oferă aceeași interfață pe care clienții grafici o utilizează local pentru starea serviciului, jurnale, grupuri de ieșiri (selecție și teste URL), modul Clash, urmărirea conexiunilor și instrumente precum testele de calitate a rețelei, testele STUN și operațiile Tailscale.

**2**:

Clienții grafici pentru platformele Apple și Android pot acum controla de la distanță instanțele sing-box care rulează serviciul API. Serverele la distanță (URL și secret) se gestionează din configurări. Apoi, din paginile pentru tabloul de bord, jurnale, conexiuni, grupuri și instrumente puteți comuta între serviciul local și instanțele la distanță.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) este un nou client web pentru serviciul API care oferă aproape aceeași experiență ca aplicațiile cu interfață grafică. O instanță publică este disponibilă la <http://sing-box-dashboard.sagernet.org> (adresă scurtă – dash.sing-box.app).

#### 1.14.0-alpha.29

* Remedieri și îmbunătățiri

#### 1.13.13

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.27

* Adăugarea serverului SSH Tailscale **1**
* Remedieri și îmbunătățiri

**1**:

A fost adăugat câmpul [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) pentru punctele finale [Tailscale](/configuration/endpoint/tailscale/), care pornește un server SSH Tailscale pe portul 22 din tailnet. Accesul este controlat prin lista de control al accesului (ACL) pentru SSH din consola de administrare Tailscale, care asociază fiecare conexiune unui utilizator local (comportamentul variază în funcție de platformă, iar iOS și tvOS nu sunt încă acceptate). Valoarea poate fi `true` (echivalentă cu `{ "enabled": true }`) sau un obiect care configurează suplimentar [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) și [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Adăugarea ofuscării gecko pentru Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

A fost adăugat `gecko` ca nou tip de ofuscare a traficului QUIC pentru [intrarea Hysteria2](/configuration/inbound/hysteria2/#obfstype) și [ieșirea corespunzătoare](/configuration/outbound/hysteria2/#obfstype), alături de opțiunea existentă `salamander`. Gecko permite configurarea câmpurilor [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (implicit 512) și [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (implicit 1200).

#### 1.14.0-alpha.25

* Anularea declarării câmpurilor de conectare ale punctului final Tailscale ca învechite și eliminarea câmpului `control_http_client` **1**
* Remedieri și îmbunătățiri

**1**:

Câmpul `control_http_client` al punctelor finale [Tailscale](/configuration/endpoint/tailscale/), introdus în `1.14.0-alpha.13`, a fost eliminat, iar [câmpurile de conectare](/configuration/endpoint/tailscale/#câmpuri-de-conectare-dial-fields) nu mai sunt considerate învechite.

#### 1.13.12

* Actualizarea naiveproxy la v148.0.7778.96-1
* Remedieri și îmbunătățiri

#### 1.14.0-alpha.22

* Adăugarea serviciului Hysteria Realm și a suportului pentru traversarea NAT în Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

Noul [serviciu Hysteria Realm](/configuration/service/hysteria-realm/) facilitează stabilirea conexiunilor Hysteria2 cu traversarea NAT. Serverele Hysteria2 aflate în spatele unui NAT se înregistrează în Realm prin noul câmp de intrare [`realm`](/configuration/inbound/hysteria2/#realm), iar clienții se conectează la ele prin Realm folosind noul câmp de ieșire [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Personalizarea modului DNS pentru TUN și interceptarea implicită a traficului DNS al interfeței **1**
* Adăugarea serverului DNS mDNS **2**
* Adăugarea criteriului `preferred_by` pentru regulile DNS **3**
* Adăugarea rezolvării numelor de gazdă pe baza vecinilor pentru serverul DNS local **4**
* Actualizarea NaiveProxy la 148.0.7778.96-1
* Adăugarea mai multor metode de simulare a traficului TLS și a suportului pentru acestea în acțiunile regulilor de rutare **5**
* Remedieri și îmbunătățiri

**1**:

Au fost adăugate opțiunile [`dns_mode`](/configuration/inbound/tun/#dns_mode) și [`dns_address`](/configuration/inbound/tun/#dns_address) pentru intrarea TUN. Modul implicit `hijack` configurează acum DNS-ul interfeței prin mecanismul nativ al platformei (`systemd-resolved` pe Linux, DNS per interfață pe Windows și pe platformele Apple) și activează interceptarea traficului DNS la nivelul platformei (o regulă `iproute2` pe Linux, DNAT prin nftables când este activată opțiunea `auto_redirect` și filtre WFP pe Windows când este activată opțiunea `strict_route`).

**2**:

Noul [server DNS mDNS](/configuration/dns/server/mdns/) trimite interogări prin multicast în rețeaua locală. [Serverul DNS local](/configuration/dns/server/local/) implicit rezolvă acum și numele din `*.local.` și din zonele de rezoluție inversă pentru adresele IPv4 și IPv6 locale legăturii.

**3**:

Noul criteriu [`preferred_by`](/configuration/dns/rule/#preferred_by) din regulile DNS identifică domeniile pe care serverele DNS enumerate le consideră nume preferate. Sunt acceptate tipurile de server `hosts`, `local`, `mdns`, `tailscale` și `resolved`. Paginile cu exemple pentru [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) și [Resolved](/configuration/dns/server/resolved/) au fost actualizate pentru a utiliza acest criteriu în locul combinației anterioare `evaluate` + `ip_accept_any` + `respond`.

**4**:

A fost adăugată opțiunea [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) pentru serverul DNS local. Pentru sufixele enumerate (fiecare începe cu `.`), interogările A/AAAA pentru gazdele cu o singură etichetă urmată de unul dintre aceste sufixe primesc răspuns de la [rezolvatorul de vecini](/configuration/shared/neighbor/) în locul serverului din amonte (de exemplu, `[".", ".lan"]`).

**5**:

Au fost adăugate [metodele de simulare](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` și `wrong-timestamp` și câmpurile [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) și [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) în acțiunile regulilor de rutare, astfel încât simularea traficului TLS să poată fi configurată pentru fiecare regulă fără configurarea TLS la ieșire.

#### 1.14.0-alpha.20

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.19

* Păstrarea comentariilor la reformatare
* Adăugarea opțiunilor pentru cifru, MAC și algoritmul de schimb de chei la ieșirea SSH **1**
* Adăugarea opțiunilor pentru timpul de expirare a interogărilor DNS **2**
* Remedieri și îmbunătățiri

**1**:

Consultați [SSH](/configuration/outbound/ssh/#cipher).

**2**:

A fost adăugată opțiunea [`dns.timeout`](/configuration/dns/#timeout), a cărei valoare poate fi suprascrisă pentru fiecare interogare printr-o [acțiune a regulii DNS](/configuration/dns/rule_action/#timeout) sau prin [acțiunea `resolve` a regulii de rutare](/configuration/route/rule_action/#timeout). A fost adăugat și câmpul `timeout` în [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Adăugarea motorului TLS pentru Windows **1**
* Remedieri și îmbunătățiri

**1**:

Noua valoare `windows` a câmpului TLS de ieșire [`engine`](/configuration/shared/tls/#engine) efectuează negocierea TLS prin Schannel folosind SSPI. Este disponibilă numai începând cu versiunea 17763 de Windows (Windows 10 versiunea 1809, Windows Server 2019 sau versiunile ulterioare). TLS 1.3 se negociază numai pe Windows 11, Windows Server 2022 sau versiuni ulterioare.

#### 1.13.11

* Remedierea problemei de căutare a proceselor apărute în 1.13.9
* Remedieri și îmbunătățiri

#### 1.14.0-alpha.16

* Adăugarea suportului pentru profiluri ACME pentru certificatele emise pentru adrese IP **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Furnizor de certificate ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Remedierea problemei de căutare a proceselor apărute în 1.13.9

#### 1.14.0-alpha.15

* Adăugarea suportului pentru domenii de căutare în DNS Tailscale **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Server DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.13

* Unificarea clientului HTTP **1**
* Adăugarea motoarelor HTTP și TLS pentru platformele Apple **2**
* Unificarea parametrilor HTTP/2 și QUIC **3**
* Adăugarea funcției de simulare a traficului TLS **4**
* Remedieri și îmbunătățiri

**1**:

Noua opțiune de nivel superior [`http_clients`](/configuration/shared/http-client/) definește clienți HTTP reutilizabili (motor, versiune, modul de conectare, TLS și parametri HTTP/2 și QUIC). Componentele care trimit cereri HTTP – seturile de reguli la distanță, furnizorii de certificate ACME și Cloudflare Origin CA, opțiunea `verify_client_url` a serviciului DERP și opțiunea `control_http_client` din Tailscale – acceptă acum un obiect client HTTP definit local sau eticheta unei intrări din `http_clients`. Acestea înlocuiesc câmpurile de conectare și TLS definite anterior în fiecare componentă.

[`route.default_http_client`](/configuration/route/#default_http_client) selectează clientul HTTP implicit pentru seturile de reguli la distanță. Dacă nu este completat, se utilizează prima intrare din `http_clients`. Vechiul mecanism de rezervă (utilizarea ieșirii implicite când `http_clients` este complet gol) este învechit și va fi eliminat în sing-box 1.16.0 împreună cu vechea opțiune `download_detour` pentru seturile de reguli la distanță și vechile câmpuri de conectare ale punctelor finale Tailscale.

**2**:

Pe platformele Apple este disponibil un nou motor `apple` în două locuri independente.

* [Câmpul `engine` al clientului HTTP](/configuration/shared/http-client/#engine) direcționează cererile HTTP prin `NSURLSession`.
* Câmpul TLS de ieșire [`engine`](/configuration/shared/tls/#engine) efectuează negocierea TLS prin `Network.framework` pentru conexiunile TLS directe ale clientului prin TCP.

Ambele motoare au restricții specifice platformei, descrise în documentația fiecărui câmp.

**3**:

Parametrii [HTTP/2](/configuration/shared/http2/) și [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) sunt acum comuni ieșirilor bazate pe QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) și clienților HTTP care utilizează HTTP/2 sau HTTP/3.

Câmpurile de ajustare `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` și `disable_mtu_discovery` din Hysteria v1 sunt acum învechite și vor fi eliminate în sing-box 1.16.0.

**4**:

Au fost adăugate câmpurile TLS de ieșire [`spoof`](/configuration/shared/tls/#spoof) și [`spoof_method`](/configuration/shared/tls/#spoof_method). Când funcția este activată, înaintea negocierii reale se trimite un mesaj ClientHello fals cu un SNI de pe lista de permisiuni pentru a induce în eroare echipamentele intermediare care filtrează după SNI. Sunt necesare `CAP_NET_RAW` și `CAP_NET_ADMIN` sau drepturi de root pe Linux și macOS și drepturi de administrator pe Windows (ARM64 nu este acceptat). Numele de server specificate ca adrese IP sunt respinse.

#### 1.14.0-alpha.12

* Corectarea serverului DNS fake-ip pentru a returna SUCCESS când tipul de adresă nu este configurat
* Remedieri și îmbunătățiri

#### 1.13.8

* Actualizarea naiveproxy la v147.0.7727.49-1
* Corectarea serverului DNS fake-ip pentru a returna SUCCESS când tipul de adresă nu este configurat
* Remedieri și îmbunătățiri

#### 1.14.0-alpha.11

* Adăugarea unui cache DNS optimist **1**
* Actualizarea NaiveProxy la 147.0.7727.49
* Remedieri și îmbunătățiri

**1**:

Cache-ul DNS optimist returnează imediat un răspuns expirat din cache și îl actualizează în fundal, reducând latențele cele mai mari la interogările repetate. Se activează prin [`optimistic`](/configuration/dns/#optimistic) în opțiunile DNS și poate fi păstrat între reporniri prin noua opțiune [`store_dns`](/configuration/experimental/cache-file/#store_dns) a fișierului cache. Câmpul [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) este disponibil și pentru fiecare interogare în acțiunile regulilor DNS și în acțiunea `resolve` a regulilor de rutare.

Opțiunea DNS `independent_cache` și opțiunea `store_rdrc` a fișierului cache (înlocuită cu `store_dns`) sunt acum învechite. Ambele vor fi eliminate în sing-box 1.16.0. Consultați [Migrare](/migration/#migrarea-cache-ului-dns-independent-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Adăugarea acțiunii `evaluate` pentru regulile DNS și a câmpurilor de verificare a răspunsului **1**
* `ip_version` și `query_type` se aplică acum și interogărilor DNS interne **2**
* Adăugarea criteriului `package_name_regex` pentru regulile de rutare, regulile DNS și regulile fără antet **3**
* Adăugarea intrării cloudflared **4**
* Remedieri și îmbunătățiri

**1**:

Câmpurile de verificare a răspunsului ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) și [`response_extra`](/configuration/dns/rule/#response_extra)) se aplică răspunsului DNS evaluat. Noul câmp [`match_response`](/configuration/dns/rule/#match_response) le activează, iar o acțiune [`evaluate`](/configuration/dns/rule_action/#evaluate) a unei reguli DNS anterioare le furnizează valorile. O acțiune [`respond`](/configuration/dns/rule_action/#respond) poate returna direct răspunsul evaluat.

În consecință, sunt învechite câmpurile vechi de filtrare a adreselor din regulile DNS (`ip_cidr` și `ip_is_private` fără `match_response`), opțiunea veche `strategy` pentru acțiunile regulilor DNS și criteriul vechi `rule_set_ip_cidr_accept_empty` din regulile DNS. Toate trei vor fi eliminate în sing-box 1.16.0. Consultați [Migrare](/migration/#migrarea-câmpurilor-de-filtrare-a-adreselor-către-potrivirea-răspunsului-migrate-address-filter-fields-to-response-matching).

**2**:

Câmpurile `ip_version` și `query_type` din regulile DNS și `query_type` din seturile de reguli referite se aplică acum la fiecare evaluare a regulilor DNS, inclusiv la rezolvarea internă a numelor de domenii fără a specifica un server DNS (de exemplu, prin acțiunea de rutare `resolve` fără `server` configurat). Combinarea acestor câmpuri în aceeași configurație DNS cu oricare dintre câmpurile DNS vechi declarate învechite la punctul **1** nu mai este acceptată și este respinsă la pornire. Consultați [Migrare](/migration/#modificări-de-comportament-pentru-ip_version-și-query_type-în-regulile-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Consultați [Regulă de rutare](/configuration/route/rule/#package_name_regex), [Regulă DNS](/configuration/dns/rule/#package_name_regex) și [Regulă fără antet](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Consultați [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Remedieri și îmbunătățiri

#### 1.13.6

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.8

* Adăugarea profilului BBR și a variației aleatorii a intervalului de schimbare a portului pentru Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Intrare Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) și [Ieșire Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.7

* Remedieri și îmbunătățiri

#### 1.13.4

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.4

* Reorganizarea suportului ACME într-un sistem de furnizori de certificate **1**
* Adăugarea furnizorului de certificate Cloudflare Origin CA **2**
* Adăugarea furnizorului de certificate Tailscale **3**
* Remedieri și îmbunătățiri

**1**:

Consultați [Furnizor de certificate](/configuration/shared/certificate-provider/) și [Migrare](/migration/#migrarea-acme-integrat-către-furnizor-de-certificate-migrate-inline-acme-to-certificate-provider).

**2**:

Consultați [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Consultați [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Includerea pachetelor APK pentru OpenWrt și Alpine în distribuție **1**
* Adaptarea pentru macOS 10.13 High Sierra **2**
* Adăugarea suportului WebSocket pentru Responses API în serviciul OCM **3**
* Remedieri și îmbunătățiri

**1**:

Fișierele APK pentru Alpine includ `linux` în numele fișierului pentru a se distinge de pachetele APK pentru OpenWrt, care utilizează prefixul `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Executabilele pentru versiunile mai vechi de macOS (cu sufixul `-legacy-macos-10.13`) acceptă acum macOS 10.13 High Sierra și sunt compilate cu Go 1.25 folosind corecțiile din [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consultați [OCM](/configuration/service/ocm).

#### 1.12.24

* Remedieri și îmbunătățiri

#### 1.14.0-alpha.2

* Includerea pachetelor APK pentru OpenWrt și Alpine în distribuție **1**
* Adaptarea pentru macOS 10.13 High Sierra **2**
* Adăugarea suportului WebSocket pentru Responses API în serviciul OCM **3**
* Remedieri și îmbunătățiri

**1**:

Fișierele APK pentru Alpine includ `linux` în numele fișierului pentru a se distinge de pachetele APK pentru OpenWrt, care utilizează prefixul `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Executabilele pentru versiunile mai vechi de macOS (cu sufixul `-legacy-macos-10.13`) acceptă acum macOS 10.13 High Sierra și sunt compilate cu Go 1.25 folosind corecțiile din [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consultați [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Adăugarea criteriilor `source_mac_address` și `source_hostname` pentru reguli **1**
* Adăugarea opțiunilor TUN `include_mac_address` și `exclude_mac_address` **2**
* Actualizarea NaiveProxy la 145.0.7632.159 **3**
* Remedieri și îmbunătățiri

**1**:

Noi criterii pentru identificarea dispozitivelor din rețeaua locală după adresa MAC și numele gazdei prin rezolvarea vecinilor. Sunt disponibile pe Linux și macOS și în clienții grafici pentru Android și macOS.

Consultați [Regulă de rutare](/configuration/route/rule/#source_mac_address), [Regulă DNS](/configuration/dns/rule/#source_mac_address) și [Rezolvarea vecinilor](/configuration/shared/neighbor/).

**2**:

Puteți limita rutarea prin TUN la anumite dispozitive sau puteți exclude dispozitive pe baza adresei MAC. Funcția este disponibilă numai pe Linux cu `auto_route` și `auto_redirect` activate.

Consultați [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Această actualizare a bazei de cod Chromium este întreținută de Project S și nu este o actualizare oficială NaiveProxy.

#### 1.13.2

* Remedieri și îmbunătățiri

#### 1.13.1

* Remedieri și îmbunătățiri

#### 1.12.14

* Integrarea remedierilor din versiunile mai noi

#### 1.13.0

Modificări importante de la versiunea 1.12

* Adăugarea ieșirii NaiveProxy **1**
* Adăugarea suportului pentru pre-potrivirea regulilor cu `auto_redirect` **2**
* Îmbunătățirea funcționalității `auto_redirect` **3**
* Adăugarea opțiunii de utilizare a depozitului de certificate Chrome Root Store **4**
* Adăugarea unor opțiuni noi pentru furnizorii de validare ACME DNS-01 **5**
* Adăugarea suportului pentru monitorizarea stării Wi-Fi pe Linux și Windows **6**
* Adăugarea preferințelor pentru curbe, a fixării amprentei SHA-256 a cheii publice, a mTLS și a câmpului ECH `query_server_name` în opțiunile TLS **7**
* Adăugarea suportului pentru kTLS **8**
* Adăugarea suportului pentru transmiterea cererilor ICMP echo (ping) prin proxy **9**
* Adăugarea criteriilor `interface_address`, `network_interface_address` și `default_interface_address` pentru reguli **10**
* Adăugarea criteriului `preferred_by` pentru regulile de rutare **11**
* Îmbunătățirea serverului DNS `local` **12**
* Adăugarea opțiunilor `disable_tcp_keep_alive`, `tcp_keep_alive` și `tcp_keep_alive_interval` în câmpurile de ascultare și de conectare **13**
* Adăugarea opțiunii `bind_address_no_port` în câmpurile de conectare **14**
* Adăugarea opțiunilor pentru interfața de sistem, serverul releu și anunțarea etichetelor la punctul final Tailscale **15**
* Adăugarea serviciului Claude Code Multiplexer **16**
* Adăugarea serviciului OpenAI Codex Multiplexer **17**
* Reorganizarea interfeței grafice pe platformele Apple și pe Android
* Adăugarea suportului pentru partajarea configurațiilor prin [QRS](https://github.com/qifi-dev/qrs) pe platformele Apple și pe Android
* Adăugarea pe Android a protecției împotriva detectării VPN-ului prin Xposed
* Eliminarea suportului pentru go1.23 **18**
* Eliminarea suportului pentru Android 5.0 **19**
* Actualizarea uTLS la v1.8.2 **20**
* Actualizarea quic-go la v0.59.0
* Actualizarea gVisor la v20250811
* Actualizarea Tailscale la v1.92.4

**1**:

Ieșirea NaiveProxy acceptă acum QUIC, ECH, UDP prin TCP și controlul configurabil al congestiei QUIC.

Disponibilă numai pe platformele Apple, Android, Windows și anumite arhitecturi Linux. Fiecare versiune pentru Windows include `libcronet.dll`. Asigurați-vă că acest fișier se află în același director cu `sing-box.exe` sau într-un director enumerat în `PATH`.

Consultați [Ieșire NaiveProxy](/configuration/outbound/naive/).

**2**:

Opțiunea `auto_redirect` vă permite acum să ocoliți sing-box pentru anumite conexiuni pe baza regulilor de rutare.

Pentru această funcționalitate a fost introdusă o nouă acțiune a regulilor, `bypass`. Dacă regula este îndeplinită în etapa de pre-potrivire, conexiunea se stabilește direct, ocolind sing-box.

Această funcționalitate necesită Linux cu opțiunea `auto_redirect` activată.

Consultați [Pre-potrivire](/configuration/shared/pre-match/) și [Acțiune de regulă](/configuration/route/rule_action/#bypass).

**3**:

Pentru a rezolva problemele de compatibilitate, `auto_redirect` respinge acum implicit conexiunile MPTCP. Puteți folosi noua opțiune `exclude_mptcp` pentru ca aceste conexiuni să ocolească sing-box.

A fost adăugată o regulă iproute2 de rezervă, verificată după regulile implicite ale sistemului (32766 – main, 32767 – default). Aceasta direcționează traficul către tabela sing-box când nu se găsește nicio rută în tabelele sistemului. Puteți personaliza indicele regulii prin `auto_redirect_iproute2_fallback_rule_index` (implicit 32768).

Consultați [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

A fost adăugată opțiunea `chrome` pentru depozitul de certificate, alături de `mozilla`. Ambele depozite exclud certificatele autorităților de certificare cu sediul în China.

Consultați [Certificat](/configuration/certificate/#store).

**5**:

Consultați [Validare DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box poate acum monitoriza starea Wi-Fi pe Linux și Windows pentru a permite utilizarea regulilor de rutare bazate pe `wifi_ssid` și `wifi_bssid`.

Consultați [Starea Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Consultați [TLS](/configuration/shared/tls/).

**8**:

Au fost adăugate opțiunile `kernel_tx` și `kernel_rx` pentru TLS la intrare. Acestea permit transferarea procesării TLS către nucleu prin `splice(2)` pe Linux 5.1 sau ulterior cu TLS 1.3.

Consultați [TLS](/configuration/shared/tls/).

**9**:

sing-box poate acum transmite prin proxy cereri ICMP echo (ping). Pentru regulile de rutare este disponibil un nou tip de rețea, `icmp`. Funcționalitatea este acceptată de la intrările TUN, WireGuard și Tailscale către ieșirile Direct, WireGuard și Tailscale. Acțiunea `reject` poate, de asemenea, să răspundă cererilor ICMP echo.

**10**:

Noi criterii bazate pe adresele IP ale interfețelor, disponibile în regulile de rutare, regulile DNS și seturile de reguli.

**11**:

Verifică rutele preferate ale ieșirilor. Pentru Tailscale se verifică domeniile MagicDNS și adresele IP permise ale nodurilor partenere. Pentru WireGuard se verifică adresele IP permise ale nodurilor partenere.

**12**:

Serverul DNS `local` utilizează acum mecanismul nativ de rezoluție al platformei, respectiv `getaddrinfo`/libresolv pe platformele Apple și systemd-resolved prin D-Bus pe Linux. Noua opțiune `prefer_go` permite dezactivarea acestui comportament.

Consultați [DNS local](/configuration/dns/server/local/).

**13**:

Perioada inițială implicită pentru menținerea conexiunilor TCP a fost redusă de la 10 minute la 5 minute.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#tcp_keep_alive).

**14**:

A fost adăugat suportul pentru opțiunea de socket Linux `IP_BIND_ADDRESS_NO_PORT` la asocierea explicită cu o adresă sursă.

Aceasta permite reutilizarea aceluiași port sursă pentru mai multe conexiuni, îmbunătățind scalabilitatea proxy-ului când există multe conexiuni simultane.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#bind_address_no_port).

**15**:

Punctul final Tailscale poate acum crea o interfață TUN de sistem pentru a gestiona traficul direct. Au fost adăugate opțiunile `relay_server_port` și `relay_server_static_endpoints` pentru conexiunile primite prin releu și opțiunea `advertise_tags` pentru anunțarea etichetelor ACL.

Consultați [Punct final Tailscale](/configuration/endpoint/tailscale/).

**16**:

Serviciul CCM (Claude Code Multiplexer) vă permite să accesați de la distanță abonamentul local Claude Code prin tokenuri personalizate, fără a fi necesară autentificarea OAuth pe clienții la distanță.

Consultați [CCM](/configuration/service/ccm).

**17**:

Consultați [OCM](/configuration/service/ocm).

**18**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.13.0 necesită cel puțin Go 1.24.

**19**:

Din cauza dificultăților de întreținere, sing-box 1.13.0 va fi ultima versiune compatibilă cu Android 5.0 și doar printr-o versiune separată pentru sisteme vechi (cu sufixul `-legacy-android-5`).

Pentru executabilele independente, versiunea minimă de Android a fost ridicată la Android 6.0, deoarece Termux necesită Android 7.0 sau o versiune ulterioară.

**20**:

Această actualizare remediază lipsa extensiei de umplere pentru amprentele Chrome 120 și ulterioare.

Documentația a fost, de asemenea, actualizată cu un avertisment privind vulnerabilitățile uTLS la identificarea pe baza amprentei. Din cauza unor limitări fundamentale ale arhitecturii, uTLS nu este recomandat pentru ocolirea cenzurii. Pentru protecție împotriva identificării pe baza amprentei TLS, utilizați NaiveProxy.

#### 1.12.23

* Remedieri și îmbunătățiri

#### 1.13.0-rc.5

* Adăugarea suportului pentru `mipsle`, `mips64le`, `riscv64` și `loong64` la ieșirea NaiveProxy

#### 1.12.22

* Remedieri și îmbunătățiri

#### 1.13.0-rc.3

* Remedieri și îmbunătățiri

#### 1.12.21

* Remedieri și îmbunătățiri

#### 1.13.0-rc.2

* Remedieri și îmbunătățiri

#### 1.12.20

* Remedieri și îmbunătățiri

#### 1.13.0-rc.1

* Remedieri și îmbunătățiri

#### 1.12.19

* Remedieri și îmbunătățiri

#### 1.13.0-beta.8

* Adăugarea unei reguli de rutare de rezervă pentru `auto_redirect` **1**
* Remedieri și îmbunătățiri

**1**:

A fost adăugată o regulă iproute2 de rezervă, verificată după regulile implicite ale sistemului (32766 – main, 32767 – default). Aceasta direcționează traficul către tabela sing-box când nu se găsește nicio rută în tabelele sistemului.

Puteți personaliza indicele regulii prin `auto_redirect_iproute2_fallback_rule_index` (implicit 32768).

#### 1.12.18

* Adăugarea unei reguli de rutare de rezervă pentru `auto_redirect` **1**
* Remedieri și îmbunătățiri

**1**:

A fost adăugată o regulă iproute2 de rezervă, verificată după regulile implicite ale sistemului (32766 – main, 32767 – default). Aceasta direcționează traficul către tabela sing-box când nu se găsește nicio rută în tabelele sistemului.

Puteți personaliza indicele regulii prin `auto_redirect_iproute2_fallback_rule_index` (implicit 32768).

#### 1.13.0-beta.6

* Actualizarea uTLS la v1.8.2 **1**
* Remedieri și îmbunătățiri

**1**:

Această actualizare remediază lipsa extensiei de umplere pentru amprentele Chrome 120 și ulterioare.

Documentația a fost, de asemenea, actualizată cu un avertisment privind vulnerabilitățile uTLS la identificarea pe baza amprentei. Din cauza unor limitări fundamentale ale arhitecturii, uTLS nu este recomandat pentru ocolirea cenzurii. Pentru protecție împotriva identificării pe baza amprentei TLS, utilizați NaiveProxy.

#### 1.12.17

* Actualizarea uTLS la v1.8.2 **1**
* Remedieri și îmbunătățiri

**1**:

Această actualizare remediază lipsa extensiei de umplere pentru amprentele Chrome 120 și ulterioare.

Documentația a fost, de asemenea, actualizată cu un avertisment privind vulnerabilitățile uTLS la identificarea pe baza amprentei. Din cauza unor limitări fundamentale ale arhitecturii, uTLS nu este recomandat pentru ocolirea cenzurii. Pentru protecție împotriva identificării pe baza amprentei TLS, utilizați NaiveProxy.

#### 1.13.0-beta.5

* Remedieri și îmbunătățiri

#### 1.12.16

* Remedieri și îmbunătățiri

#### 1.13.0-beta.4

* Adăugarea suportului pentru partajarea configurațiilor prin [QRS](https://github.com/qifi-dev/qrs) pe platformele Apple și pe Android
* Adăugarea pe Android a protecției împotriva detectării VPN-ului prin Xposed
* Actualizarea quic-go la v0.59.0
* Remedieri și îmbunătățiri

#### 1.13.0-beta.2

* Adăugarea opțiunii `bind_address_no_port` în câmpurile de conectare **1**
* Remedieri și îmbunătățiri

**1**:

A fost adăugat suportul pentru opțiunea de socket Linux `IP_BIND_ADDRESS_NO_PORT` la asocierea explicită cu o adresă sursă.

Aceasta permite reutilizarea aceluiași port sursă pentru mai multe conexiuni, îmbunătățind scalabilitatea proxy-ului când există multe conexiuni simultane.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Adăugarea suportului pentru interfața de sistem la punctul final Tailscale **1**
* Remedieri și îmbunătățiri

**1**:

Punctul final Tailscale poate acum crea o interfață TUN de sistem pentru a gestiona traficul direct.

Consultați [Punct final Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.36

* Revenirea la versiunea v0.57.1 a quic-go
* Remedieri și îmbunătățiri

#### 1.13.0-alpha.35

* Adăugarea suportului pentru pre-potrivirea regulilor cu `auto_redirect` **1**
* Remedieri și îmbunătățiri

**1**:

Opțiunea `auto_redirect` vă permite acum să ocoliți sing-box pentru anumite conexiuni pe baza regulilor de rutare.

Pentru această funcționalitate a fost introdusă o nouă acțiune a regulilor, `bypass`. Dacă regula este îndeplinită în etapa de pre-potrivire, conexiunea se stabilește direct, ocolind sing-box.

Această funcționalitate necesită Linux cu opțiunea `auto_redirect` activată.

Consultați [Pre-potrivire](/configuration/shared/pre-match/) și [Acțiune de regulă](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Adăugarea opțiunii de utilizare a depozitului de certificate Chrome Root Store **1**
* Adăugarea unor opțiuni noi pentru furnizorii de validare ACME DNS-01 **2**
* Adăugarea suportului pentru monitorizarea stării Wi-Fi pe Linux și Windows **3**
* Actualizarea naiveproxy la 143.0.7499.109
* Actualizarea quic-go la v0.58.0
* Actualizarea tailscale la v1.92.4
* Eliminarea suportului pentru go1.23 **4**
* Eliminarea suportului pentru Android 5.0 **5**

**1**:

A fost adăugată opțiunea `chrome` pentru depozitul de certificate, alături de `mozilla`. Ambele depozite exclud certificatele autorităților de certificare cu sediul în China.

Consultați [Certificat](/configuration/certificate/#store).

**2**:

Consultați [Validare DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box poate acum monitoriza starea Wi-Fi pe Linux și Windows pentru a permite utilizarea regulilor de rutare bazate pe `wifi_ssid` și `wifi_bssid`.

Consultați [Starea Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.13.0 necesită cel puțin Go 1.24.

**5**:

Din cauza dificultăților de întreținere, sing-box 1.13.0 va fi ultima versiune compatibilă cu Android 5.0 și doar printr-o versiune separată pentru sisteme vechi (cu sufixul `-legacy-android-5`).

Pentru executabilele independente, versiunea minimă de Android a fost ridicată la Android 6.0, deoarece Termux necesită Android 7.0 sau o versiune ulterioară.

#### 1.12.14

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.33

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.32

* Eliminarea opțiunii `certificate_public_key_sha256` pentru ieșirea NaiveProxy **1**
* Remedieri și îmbunătățiri

**1**:

Certificatele autosemnate schimbă semnificativ comportamentul traficului, ceea ce contravine scopului pentru care a fost conceput NaiveProxy, acela de a rezista analizei traficului. Din acest motiv și având în vedere costurile de întreținere, nu se mai justifică menținerea suportului pentru `certificate_public_key_sha256`, opțiune concepută pentru a simplifica utilizarea certificatelor autosemnate.

#### 1.13.0-alpha.31

* Adăugarea suportului pentru QUIC la ieșirea NaiveProxy **1**
* Adăugarea opțiunii de control al congestiei QUIC pentru NaiveProxy **2**
* Remedieri și îmbunătățiri

**1**:

Ieșirea NaiveProxy acceptă acum QUIC.

Consultați [Ieșire NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Intrarea și ieșirea NaiveProxy permit acum configurarea algoritmilor de control al congestiei QUIC, inclusiv BBR și BBRv2.

Consultați [Intrare NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) și [Ieșire NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Adăugarea suportului pentru ECH la ieșirea NaiveProxy **1**
* Adăugarea opțiunii `tls.ech.query_server_name` **2**
* Remedierea funcționării ieșirii NaiveProxy pe Windows **3**
* Adăugarea serviciului OpenAI Codex Multiplexer **4**
* Remedieri și îmbunătățiri

**1**:

Consultați [Ieșire NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Consultați [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Fiecare versiune pentru Windows include acum `libcronet.dll`. Asigurați-vă că acest fișier se află în același director cu `sing-box.exe` sau într-un director enumerat în `PATH`.

**4**:

Consultați [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Adăugarea suportului pentru UDP prin TCP la ieșirea NaiveProxy **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Ieșire NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Adăugarea ieșirii NaiveProxy **1**
* Adăugarea opțiunilor `disable_tcp_keep_alive`, `tcp_keep_alive` și `tcp_keep_alive_interval` în câmpurile de conectare **2**
* Reducerea perioadei inițiale implicite pentru menținerea conexiunilor TCP de la 10 minute la 5 minute
* Actualizarea quic-go la v0.57.1
* Remedieri și îmbunătățiri

**1**:

Disponibilă numai pe platformele Apple, Android, Windows și anumite arhitecturi Linux.

Consultați [Ieșire NaiveProxy](/configuration/outbound/naive/).

**2**:

Consultați [Câmpuri de conectare](/configuration/shared/dial/#tcp_keep_alive).

* __Din păcate, din motive de natură netehnică, în prezent nu putem obține notarizarea versiunii independente a clientului pentru macOS. Deoarece extensiile de sistem au nevoie de semnături pentru a funcționa, am fost nevoiți să suspendăm temporar distribuirea acestei versiuni.__

__Intenționăm să rezolvăm problema publicării în App Store și să lansăm un nou client desktop independent. Până atunci, clienții vor fi disponibili numai prin TestFlight (cu excepția cazului în care sunteți înscris în Apple Developer Program și compilați aplicația din codul sursă).__

#### 1.12.13

* Remedierea funcționării intrării Naive
* Remedieri și îmbunătățiri

__Din păcate, din motive de natură netehnică, în prezent nu putem obține notarizarea versiunii independente a clientului pentru macOS. Deoarece extensiile de sistem au nevoie de semnături pentru a funcționa, am fost nevoiți să suspendăm temporar distribuirea acestei versiuni.__

__Intenționăm să rezolvăm problema publicării în App Store și să lansăm un nou client desktop independent. Până atunci, clienții vor fi disponibili numai prin TestFlight (cu excepția cazului în care sunteți înscris în Apple Developer Program și compilați aplicația din codul sursă).__

#### 1.12.12

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.26

* Actualizarea quic-go la v0.55.0
* Remedierea unei pierderi de memorie în Hysteria2
* Remedieri și îmbunătățiri

#### 1.12.11

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.24

* Adăugarea serviciului Claude Code Multiplexer **1**
* Remedieri și îmbunătățiri

**1**:

Serviciul CCM (Claude Code Multiplexer) vă permite să accesați de la distanță abonamentul local Claude Code prin tokenuri personalizate, fără a fi necesară autentificarea OAuth pe clienții la distanță.

Consultați [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Remedierea problemelor de compatibilitate cu MPTCP **1**
* Remedieri și îmbunătățiri

**1**:

Pentru a rezolva problemele de compatibilitate, `auto_redirect` respinge acum implicit conexiunile MPTCP. Puteți folosi noua opțiune `exclude_mptcp` pentru ca aceste conexiuni să ocolească sing-box.

Consultați [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Actualizarea uTLS la v1.8.1 **1**
* Remedieri și îmbunătățiri

**1**:

Această actualizare remediază o problemă critică ce putea permite detectarea amprentelor Chrome simulate. Consultați <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Actualizarea uTLS la v1.8.1 **1**
* Remedieri și îmbunătățiri

**1**:

Această actualizare remediază o problemă critică ce putea permite detectarea amprentelor Chrome simulate. Consultați <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Restabilirea suportului pentru mTLS care lipsea din opțiunile clientului **1**
* Remedieri și îmbunătățiri

Consultați [TLS](/configuration/shared/tls/).

#### 1.12.9

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.16

* Adăugarea preferințelor pentru curbe, a fixării amprentei SHA-256 a cheii publice și a mTLS în opțiunile TLS **1**
* Remedieri și îmbunătățiri

Consultați [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Actualizarea quic-go la v0.54.0
* Actualizarea gVisor la v20250811
* Actualizarea Tailscale la v1.86.5
* Remedieri și îmbunătățiri

#### 1.12.8

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.11

* Remedieri și îmbunătățiri

#### 1.12.5

* Remedieri și îmbunătățiri

#### 1.13.0-alpha.10

* Îmbunătățirea suportului pentru kTLS **1**
* Remedieri și îmbunătățiri

**1**:

kTLS este acum compatibil cu alte implementări TLS personalizate în afară de uTLS.

#### 1.12.4

* Remedieri și îmbunătățiri

#### 1.12.3

* Remedieri și îmbunătățiri

#### 1.12.2

* Remedieri și îmbunătățiri

#### 1.12.1

* Remedieri și îmbunătățiri

#### 1.12.0

* Restructurarea serverelor DNS **1**
* Adăugarea opțiunilor pentru rezolvarea numelor de domenii**2**
* Adăugarea suportului pentru fragmentarea TLS și a înregistrărilor TLS în opțiunile de rutare și opțiunile TLS de ieșire **3**
* Adăugarea opțiunilor pentru certificate **4**
* Adăugarea punctului final și a serverului DNS Tailscale **5**
* Eliminarea suportului pentru go1.22 **6**
* Adăugarea protocolului AnyTLS **7**
* Migrarea la implementarea ECH din biblioteca standard **8**
* Adăugarea detectorului de protocol NTP **9**
* Adăugarea suportului pentru metacaractere în SNI la intrarea ShadowTLS **10**
* Îmbunătățirea funcționalității `auto_redirect` **11**
* Adăugarea opțiunilor de control pentru modulele de ascultare **12**
* Adăugarea serviciului DERP **13**
* Adăugarea serviciului și a serverului DNS Resolved **14**
* Adăugarea serviciului API SSM **15**
* Adăugarea suportului pentru adrese de buclă locală în TUN **16**
* Îmbunătățirea performanței TUN pe platformele Apple **17**
* Actualizarea quic-go la v0.52.0
* Actualizarea gVisor la 20250319.0
* Actualizarea informațiilor despre disponibilitatea clienților grafici în magazinele de aplicații **18**

**1**:

Serverele DNS au fost restructurate pentru a îmbunătăți performanța și scalabilitatea.

Consultați [Server DNS](/configuration/dns/server/).

Pentru migrare, consultați [Migrarea la noile formate de server DNS](/migration/#migrarea-la-noile-formate-de-servere-dns-migrate-to-new-dns-server-formats).

Compatibilitatea cu formatele vechi va fi eliminată în sing-box 1.14.0.

**2**:

Regulile DNS vechi bazate pe `outbound` sunt învechite și pot fi înlocuite cu noua opțiune `domain_resolver`.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#domain_resolver) și [Rutare](/configuration/route/#default_domain_resolver).

Pentru migrare, consultați [Migrarea criteriilor de ieșire din regulile DNS la rezolvatorul de domenii](/migration/#migrarea-elementelor-de-regulă-dns-outbound-către-rezolvator-de-domenii-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Consultați [Acțiune de rutare](/configuration/route/rule_action/#tls_fragment) și [TLS](/configuration/shared/tls/).

**4**:

Noile opțiuni pentru certificate vă permit să gestionați lista implicită a certificatelor X.509 ale autorităților de certificare de încredere.

Pentru lista de certificate a sistemului, a fost remediată o problemă din cauza căreia Go nu citea corect certificatele de încredere din Android.

De asemenea, puteți utiliza lista de certificate incluse de Mozilla sau puteți adăuga manual certificate de încredere.

Consultați [Certificat](/configuration/certificate/).

**5**:

Consultați [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.12.0 necesită cel puțin Go 1.23.

Pentru utilizatorii de Windows 7, executabilele pentru sisteme vechi sunt compilate în continuare cu Go 1.23 și cu corecțiile din [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Noul protocol AnyTLS își propune să atenueze caracteristicile distinctive ale traficului proxy TLS și include o nouă schemă de multiplexare.

Consultați [Intrare AnyTLS](/configuration/inbound/anytls/) și [Ieșire AnyTLS](/configuration/outbound/anytls/).

**8**:

Consultați [TLS](/configuration/shared/tls).

Eticheta de compilare `with_ech` nu mai este necesară și a fost eliminată.

**9**:

Consultați [Detectarea protocolului](/configuration/route/sniff/).

**10**:

Consultați [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Opțiunea `auto_redirect` rezolvă acum problemele de compatibilitate dintre TUN și rețelele Docker de tip punte. Consultați [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Acum puteți configura `bind_interface`, `routing_mark` și `reuse_addr` în câmpurile de ascultare.

Consultați [Câmpuri de ascultare](/configuration/shared/listen/).

**13**:

Serviciul DERP este un server DERP pentru Tailscale, similar cu [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consultați [Serviciu DERP](/configuration/service/derp/).

**14**:

Serviciul Resolved imită serviciul D-Bus al systemd-resolved pentru a primi configurări DNS de la alte programe (de exemplu, NetworkManager) și pentru a rezolva nume prin DNS.

Consultați [Serviciu Resolved](/configuration/service/resolved/) și [Server DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Serviciul API SSM este un server API REST pentru gestionarea serverelor Shadowsocks.

Consultați [Serviciu API SSM](/configuration/service/ssm-api/).

**16**:

TUN implementează acum StosVPN de la SideStore.

Consultați [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Am îmbunătățit semnificativ performanța intrării TUN pe platformele Apple, în special în stiva gVisor.

Datele de mai jos au fost obținute prin teste cu [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) pe un MacBook Pro cu cip M4.

| Versiune | Stivă | MTU | Încărcare | Descărcare |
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

Întâmpinăm în continuare probleme la actualizarea aplicațiilor sing-box în App Store și Play Store. Până când vom rescrie aplicațiile și le vom retrimite spre aprobare, considerăm că acestea nu mai pot fi recuperate. Prin urmare, după această versiune, vom repeta anunțul doar dacă apar informații noi.

### 1.11.15

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.32

* Îmbunătățirea performanței TUN pe platformele Apple **1**
* Remedieri și îmbunătățiri

**1**:

Am îmbunătățit semnificativ performanța intrării TUN pe platformele Apple, în special în stiva gVisor.

### 1.11.14

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.24

* Posibilitatea de a activa simultan `tls_fragment` și `tls_record_fragment` **1**
* Adăugarea opțiunilor de fragmentare și în configurația clientului TLS **2**
* Remedieri și îmbunătățiri

**1**:

Numai pentru depanare. Se recomandă dezactivarea dacă fragmentarea înregistrărilor funcționează.

Consultați [Acțiune de rutare](/configuration/route/rule_action/#tls_fragment).

**2**:

Consultați [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Adăugarea suportului pentru adrese de buclă locală în TUN **1**
* Adăugarea suportului pentru cache în ssm-api **2**
* Remedieri și îmbunătățiri

**1**:

TUN implementează acum StosVPN de la SideStore.

Consultați [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Consultați [Serviciu API SSM](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Adăugarea opțiunii `home` care lipsea din serviciul DERP **1**
* Remedieri și îmbunătățiri

**1**:

Acum puteți alege ce afișează pagina principală DERP, la fel ca în cazul opțiunii `-home` din derper.

Consultați [DERP](/configuration/service/derp/#home).

### 1.11.13

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.17

* Actualizarea quic-go la v0.52.0
* Remedieri și îmbunătățiri

#### 1.12.0-beta.15

* Adăugarea serviciului DERP **1**
* Adăugarea serviciului și a serverului DNS Resolved **2**
* Adăugarea serviciului API SSM **3**
* Remedieri și îmbunătățiri

**1**:

Serviciul DERP este un server DERP pentru Tailscale, similar cu [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consultați [Serviciu DERP](/configuration/service/derp/).

**2**:

Serviciul Resolved imită serviciul D-Bus al systemd-resolved pentru a primi configurări DNS de la alte programe (de exemplu, NetworkManager) și pentru a rezolva nume prin DNS.

Consultați [Serviciu Resolved](/configuration/service/resolved/) și [Server DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Serviciul API SSM este un server API REST pentru gestionarea serverelor Shadowsocks.

Consultați [Serviciu API SSM](/configuration/service/ssm-api/).

### 1.11.11

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.13

* Adăugarea opțiunilor de rutare pentru fragmentarea înregistrărilor TLS **1**
* Adăugarea opțiunii `accept_routes` care lipsea din Tailscale **2**
* Remedieri și îmbunătățiri

**1**:

Consultați [Acțiune de rutare](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Consultați [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Adăugarea opțiunilor de control pentru modulele de ascultare **1**
* Remedieri și îmbunătățiri

**1**:

Acum puteți configura `bind_interface`, `routing_mark` și `reuse_addr` în câmpurile de ascultare.

Consultați [Câmpuri de ascultare](/configuration/shared/listen/).

### 1.11.10

* Retragerea statutului de funcționalitate învechită pentru ieșirea `block` **1**
* Remedieri și îmbunătățiri

**1**:

Deoarece nu avem încă o alternativă la utilizarea ieșirii `block` în selectoare, am decis ca ieșirea `block` să nu mai fie considerată învechită până când va fi disponibilă o alternativă.

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.9

* Actualizarea quic-go la v0.51.0
* Remedieri și îmbunătățiri

### 1.11.9

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.5

* Remedieri și îmbunătățiri

### 1.11.8

* Îmbunătățirea funcționalității `auto_redirect` **1**
* Remedieri și îmbunătățiri

**1**:

Opțiunea `auto_redirect` rezolvă acum problemele de compatibilitate dintre TUN și rețelele Docker de tip punte. Consultați [TUN](/configuration/inbound/tun/#auto_redirect).

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.3

* Remedieri și îmbunătățiri

### 1.11.7

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-beta.1

* Remedieri și îmbunătățiri

**1**:

Opțiunea `auto_redirect` rezolvă acum problemele de compatibilitate dintre TUN și rețelele Docker de tip punte. Consultați [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-alpha.19

* Actualizarea gVisor la 20250319.0
* Remedieri și îmbunătățiri

#### 1.12.0-alpha.18

* Adăugarea suportului pentru metacaractere în SNI la intrarea ShadowTLS **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Adăugarea detectorului de protocol NTP **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Detectarea protocolului](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Actualizarea comportamentului opțiunii `domain_resolver` **1**
* Remedieri și îmbunătățiri

**1**:

Când este configurat un singur server DNS, specificarea câmpului `route.default_domain_resolver` sau `outbound.domain_resolver` este acum opțională.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Remedieri și îmbunătățiri

_În prezent nu putem actualiza aplicațiile sing-box în App Store, deoarece persoana care a evaluat aplicațiile a considerat în mod eronat că am încălcat regulile (utilizatorii TestFlight nu sunt afectați)._

#### 1.12.0-alpha.13

* Transformarea serverului DNS `predefined` într-o acțiune a regulilor DNS **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Acțiune de regulă DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Remedieri și îmbunătățiri

#### 1.12.0-alpha.11

* Remedieri și îmbunătățiri

#### 1.12.0-alpha.10

* Adăugarea protocolului AnyTLS **1**
* Îmbunătățirea acțiunii de rutare `resolve` **2**
* Migrarea la implementarea ECH din biblioteca standard **3**
* Remedieri și îmbunătățiri

**1**:

Noul protocol AnyTLS își propune să atenueze caracteristicile distinctive ale traficului proxy TLS și include o nouă schemă de multiplexare.

Consultați [Intrare AnyTLS](/configuration/inbound/anytls/) și [Ieșire AnyTLS](/configuration/outbound/anytls/).

**2**:

Acțiunea de rutare `resolve` acceptă acum `disable_cache` și alte opțiuni, la fel ca acțiunile de rutare DNS. Consultați [Acțiune de rutare](/configuration/route/rule_action).

**3**:

Consultați [TLS](/configuration/shared/tls).

Eticheta de compilare `with_ech` nu mai este necesară și a fost eliminată.

#### 1.12.0-alpha.7

* Adăugarea serverului DNS Tailscale **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Adăugarea punctului final Tailscale **1**
* Eliminarea suportului pentru go1.22 **2**
* Remedieri și îmbunătățiri

**1**:

Consultați [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.12.0 necesită cel puțin Go 1.23.

Pentru utilizatorii de Windows 7, executabilele pentru sisteme vechi sunt compilate în continuare cu Go 1.23 și cu corecțiile din [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Remedieri și îmbunătățiri

_Această versiune înlocuiește versiunea 1.11.2, deoarece o eroare în procesul de integrare continuă a dus la publicarea unor executabile incorecte._

#### 1.12.0-alpha.5

* Remedieri și îmbunătățiri

### 1.11.1

* Remedieri și îmbunătățiri

#### 1.12.0-alpha.2

* Actualizarea quic-go la v0.49.0
* Remedieri și îmbunătățiri

#### 1.12.0-alpha.1

* Restructurarea serverelor DNS **1**
* Adăugarea opțiunilor pentru rezolvarea numelor de domenii**2**
* Adăugarea opțiunilor de rutare pentru fragmentarea TLS **3**
* Adăugarea opțiunilor pentru certificate **4**

**1**:

Serverele DNS au fost restructurate pentru a îmbunătăți performanța și scalabilitatea.

Consultați [Server DNS](/configuration/dns/server/).

Pentru migrare, consultați [Migrarea la noile formate de server DNS](/migration/#migrarea-la-noile-formate-de-servere-dns-migrate-to-new-dns-server-formats).

Compatibilitatea cu formatele vechi va fi eliminată în sing-box 1.14.0.

**2**:

Regulile DNS vechi bazate pe `outbound` sunt învechite și pot fi înlocuite cu noua opțiune `domain_resolver`.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#domain_resolver) și [Rutare](/configuration/route/#default_domain_resolver).

Pentru migrare, consultați [Migrarea criteriilor de ieșire din regulile DNS la rezolvatorul de domenii](/migration/#migrarea-elementelor-de-regulă-dns-outbound-către-rezolvator-de-domenii-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Noile opțiuni de rutare pentru fragmentarea TLS vă permit să fragmentați mesajele de negociere TLS pentru a ocoli firewallurile.

Această funcționalitate este concepută pentru a ocoli firewallurile simple bazate pe **verificarea conținutului în clar al pachetelor** și nu ar trebui folosită pentru a ocoli sisteme reale de cenzură.

Deoarece nu este optimizată pentru performanță, funcționalitatea ar trebui aplicată numai pentru numele de server despre care se știe că sunt blocate, nu pentru toate conexiunile.

Consultați [Acțiune de rutare](/configuration/route/rule_action/#tls_fragment).

**4**:

Noile opțiuni pentru certificate vă permit să gestionați lista implicită a certificatelor X.509 ale autorităților de certificare de încredere.

Pentru lista de certificate a sistemului, a fost remediată o problemă din cauza căreia Go nu citea corect certificatele de încredere din Android.

De asemenea, puteți utiliza lista de certificate incluse de Mozilla sau puteți adăuga manual certificate de încredere.

Consultați [Certificat](/configuration/certificate/).

### 1.11.0

Modificări importante de la versiunea 1.10

* Introducerea acțiunilor pentru reguli **1**
* Îmbunătățirea compatibilității TUN **3**
* Integrarea opțiunilor de rutare în acțiunile de rutare **4**
* Adăugarea criteriilor `network_type`, `network_is_expensive` și `network_is_constrainted` pentru reguli **5**
* Adăugarea posibilității de conectare prin mai multe rețele **6**
* Adăugarea opțiunii DNS `cache_capacity` **7**
* Adăugarea opțiunilor de rutare `override_address` și `override_port` **8**
* Transformarea ieșirii WireGuard într-un punct final **9**
* Adăugarea suportului pentru GSO UDP în WireGuard
* Activarea adaptivă a GSO **10**
* Adăugarea unei opțiuni de rutare pentru timpul de expirare UDP **11**
* Adăugarea mai multor opțiuni de mascare pentru Hysteria2 **12**
* Adăugarea comenzii `rule-set merge`
* Adăugarea suportului pentru schimbarea periodică a portului în Hysteria2 **13**
* Actualizarea comportamentului opțiunii `ignore_client_bandwidth` din Hysteria2 **14**

**1**:

Noile acțiuni ale regulilor înlocuiesc vechile câmpuri de intrare și câmpurile speciale de ieșire și pot fi utilizate la pre-potrivire **2**.

Consultați [Regulă](/configuration/route/rule/), [Acțiune de regulă](/configuration/route/rule_action/), [Regulă DNS](/configuration/dns/rule/) și [Acțiune de regulă DNS](/configuration/dns/rule_action/).

Pentru migrare, consultați [Migrarea ieșirilor speciale vechi la acțiuni de reguli](/migration/#migrarea-ieșirilor-speciale-vechi-către-acțiuni-de-reguli-migrate-legacy-special-outbounds-to-rule-actions), [Migrarea câmpurilor vechi de intrare la acțiuni de reguli](/migration/#migrarea-câmpurilor-vechi-de-intrare-către-acțiuni-de-reguli-migrate-legacy-inbound-fields-to-rule-actions) și [Migrarea opțiunilor vechi de rutare DNS la acțiuni de reguli](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Funcționarea este similară pre-potrivirii din Surge.

Mai precis, pentru a îmbunătăți compatibilitatea TUN, noile acțiuni ale regulilor permit respingerea conexiunilor înainte de stabilirea lor, prin TCP RST (pentru conexiunile TCP) sau printr-un mesaj ICMP de port inaccesibil (pentru pachetele UDP).

Consultați [Acțiune de regulă](/configuration/route/rule_action/).

**3**:

Când este activată stiva TUN `gvisor`, chiar dacă cererea trece de regulile de rutare, o eventuală eroare la stabilirea conexiunii de ieșire permite trimiterea unui răspuns TCP RST fără a mai stabili conexiunea de intrare.

**4**:

Opțiunile de rutare din acțiunile de rutare DNS nu vor mai fi considerate învechite. Consultați [Acțiune de rutare DNS](/configuration/dns/rule_action/).

În plus, `udp_disable_domain_unmapping` și `udp_connect` pot fi acum configurate și în acțiunea de rutare. Consultați [Acțiune de rutare](/configuration/route/rule_action/).

**5**:

În clienții grafici, noile criterii ale regulilor de rutare vă permit să verificați tipul rețelei (Wi-Fi, rețea celulară etc.), dacă rețeaua are costuri ridicate și dacă este activat modul de consum redus de date.

Consultați [Regulă de rutare](/configuration/route/rule/), [Regulă de rutare DNS](/configuration/dns/rule/) și [Regulă fără antet](/configuration/rule-set/headless-rule/).

**6**:

Strategia este similară celei din Surge.

Noile opțiuni vă permit să vă conectați prin mai multe interfețe de rețea, să acordați prioritate unui tip de interfață sau să îl utilizați exclusiv și să configurați timpul de așteptare înainte de trecerea la alte interfețe.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#network_strategy), [Acțiune de regulă](/configuration/route/rule_action/#network_strategy) și [Rutare](/configuration/route/#default_network_strategy).

**7**:

Consultați [DNS](/configuration/dns/#cache_capacity).

**8**:

Consultați [Acțiune de regulă](/configuration/route/rule_action/#override_address) și [Migrarea câmpurilor de suprascriere a destinației la opțiuni de rutare](/migration/#migrarea-câmpurilor-de-suprascriere-a-destinației-către-opțiuni-de-rutare-migrate-destination-override-fields-to-route-options).

**9**:

Noul punct final WireGuard combină funcționalitățile de intrare și de ieșire, iar vechea ieșire va fi eliminată în sing-box 1.13.0.

Consultați [Punct final](/configuration/endpoint/), [Punct final WireGuard](/configuration/endpoint/wireguard/) și [Migrarea câmpurilor ieșirii WireGuard la opțiuni de rutare](/migration/#migrarea-ieșirii-wireguard-către-punct-final-migrate-wireguard-outbound-to-endpoint).

**10**:

Pentru ieșirea și punctul final WireGuard, GSO se va activa automat când este disponibil. Consultați [Ieșire WireGuard](/configuration/outbound/wireguard/#gso).

Suportul pentru GSO a fost eliminat din TUN. Consultați [Funcționalități învechite](/deprecated/#opțiunea-gso-în-tun-gso-option-in-tun).

**11**:

Consultați [Acțiune de regulă](/configuration/route/rule_action/#udp_timeout).

**12**:

Consultați [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Consultați [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Când `up_mbps` și `down_mbps` sunt configurate, `ignore_client_bandwidth` are efectul invers și împiedică utilizarea de către clienți a algoritmului BBR de control al congestiei.

### 1.10.7

* Remedieri și îmbunătățiri

#### 1.11.0-beta.20

* Actualizarea comportamentului opțiunii `ignore_client_bandwidth` din Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

Când `up_mbps` și `down_mbps` sunt configurate, `ignore_client_bandwidth` are efectul invers și împiedică utilizarea de către clienți a algoritmului BBR de control al congestiei.

Consultați [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Adăugarea suportului pentru schimbarea periodică a portului în Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Posibilitatea de a adăuga la rute seturi de adrese de inclus sau de exclus **1**
* Remedieri și îmbunătățiri

**1**:

Când `auto_redirect` nu este activată, `route[_exclude]_address_set` se adaugă direct la rutele TUN (echivalent cu `route[_exclude]_address`).

Rețineți că această funcționalitate **nu este disponibilă în clientul grafic pentru Android**, deoarece VpnService din Android nu poate gestiona un număr mare de rute (DeadSystemException). Funcționează însă corect în toți clienții în linia de comandă și pe platformele Apple.

Consultați [route_address_set](/configuration/inbound/tun/#route_address_set) și [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Adăugarea comenzii `rule-set merge`
* Remedieri și îmbunătățiri

#### 1.11.0-beta.3

* Adăugarea mai multor opțiuni de mascare pentru Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Actualizarea quic-go la v0.48.2
* Remedieri și îmbunătățiri

#### 1.11.0-alpha.22

* Adăugarea unei opțiuni de rutare pentru timpul de expirare UDP **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Acțiune de regulă](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Adăugarea suportului pentru GSO UDP în WireGuard
* Activarea adaptivă a GSO **1**

**1**:

Pentru ieșirea și punctul final WireGuard, GSO se va activa automat când este disponibil. Consultați [Ieșire WireGuard](/configuration/outbound/wireguard/#gso).

Suportul pentru GSO a fost eliminat din TUN. Consultați [Funcționalități învechite](/deprecated/#opțiunea-gso-în-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Transformarea ieșirii WireGuard într-un punct final **1**
* Remedieri și îmbunătățiri

**1**:

Noul punct final WireGuard combină funcționalitățile de intrare și de ieșire, iar vechea ieșire va fi eliminată în sing-box 1.13.0.

Consultați [Punct final](/configuration/endpoint/), [Punct final WireGuard](/configuration/endpoint/wireguard/) și [Migrarea câmpurilor ieșirii WireGuard la opțiuni de rutare](/migration/#migrarea-ieșirii-wireguard-către-punct-final-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Adăugarea avertismentelor privind funcționalitățile învechite
* Remedierea redirecționării prin proxy a conexiunilor WebSocket la intrările HTTP și mixte
* Remedieri și îmbunătățiri

#### 1.11.0-alpha.18

* Remedieri și îmbunătățiri

#### 1.11.0-alpha.16

* Adăugarea opțiunii DNS `cache_capacity` **1**
* Adăugarea opțiunilor de rutare `override_address` și `override_port` **2**
* Remedieri și îmbunătățiri

**1**:

Consultați [DNS](/configuration/dns/#cache_capacity).

**2**:

Consultați [Acțiune de regulă](/configuration/route/rule_action/#override_address) și [Migrarea câmpurilor de suprascriere a destinației la opțiuni de rutare](/migration/#migrarea-câmpurilor-de-suprascriere-a-destinației-către-opțiuni-de-rutare-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Îmbunătățirea conectării prin mai multe rețele **1**
* Remedieri și îmbunătățiri

**1**:

Noile opțiuni vă permit să configurați mai flexibil strategia de rețea.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#network_strategy), [Acțiune de regulă](/configuration/route/rule_action/#network_strategy) și [Rutare](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Adăugarea posibilității de conectare prin mai multe rețele **1**
* Remedieri și îmbunătățiri

**1**:

Strategia este similară celei din Surge.

Noile opțiuni vă permit să vă conectați prin mai multe interfețe de rețea, să acordați prioritate unui tip de interfață sau să îl utilizați exclusiv și să configurați timpul de așteptare înainte de trecerea la alte interfețe.

Consultați [Câmpuri de conectare](/configuration/shared/dial/#network_strategy), [Acțiune de regulă](/configuration/route/rule_action/#network_strategy) și [Rutare](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Remedieri și îmbunătățiri

#### 1.11.0-alpha.12

* Integrarea opțiunilor de rutare în acțiunile de rutare **1**
* Adăugarea criteriilor `network_type`, `network_is_expensive` și `network_is_constrainted` pentru reguli **2**
* Remedieri și îmbunătățiri

**1**:

Opțiunile de rutare din acțiunile de rutare DNS nu vor mai fi considerate învechite. Consultați [Acțiune de rutare DNS](/configuration/dns/rule_action/).

În plus, `udp_disable_domain_unmapping` și `udp_connect` pot fi acum configurate și în acțiunea de rutare. Consultați [Acțiune de rutare](/configuration/route/rule_action/).

**2**:

În clienții grafici, noile criterii ale regulilor de rutare vă permit să verificați tipul rețelei (Wi-Fi, rețea celulară etc.), dacă rețeaua are costuri ridicate și dacă este activat modul de consum redus de date.

Consultați [Regulă de rutare](/configuration/route/rule/), [Regulă de rutare DNS](/configuration/dns/rule/) și [Regulă fără antet](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Îmbunătățirea compatibilității TUN **1**
* Remedieri și îmbunătățiri

**1**:

Când este activată stiva TUN `gvisor`, chiar dacă cererea trece de regulile de rutare, o eventuală eroare la stabilirea conexiunii de ieșire permite trimiterea unui răspuns TCP RST fără a mai stabili conexiunea de intrare.

#### 1.11.0-alpha.7

* Introducerea acțiunilor pentru reguli **1**

**1**:

Noile acțiuni ale regulilor înlocuiesc vechile câmpuri de intrare și câmpurile speciale de ieșire și pot fi utilizate la pre-potrivire **2**.

Consultați [Regulă](/configuration/route/rule/), [Acțiune de regulă](/configuration/route/rule_action/), [Regulă DNS](/configuration/dns/rule/) și [Acțiune de regulă DNS](/configuration/dns/rule_action/).

Pentru migrare, consultați [Migrarea ieșirilor speciale vechi la acțiuni de reguli](/migration/#migrarea-ieșirilor-speciale-vechi-către-acțiuni-de-reguli-migrate-legacy-special-outbounds-to-rule-actions), [Migrarea câmpurilor vechi de intrare la acțiuni de reguli](/migration/#migrarea-câmpurilor-vechi-de-intrare-către-acțiuni-de-reguli-migrate-legacy-inbound-fields-to-rule-actions) și [Migrarea opțiunilor vechi de rutare DNS la acțiuni de reguli](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Funcționarea este similară pre-potrivirii din Surge.

Mai precis, pentru a îmbunătăți compatibilitatea TUN, noile acțiuni ale regulilor permit respingerea conexiunilor înainte de stabilirea lor, prin TCP RST (pentru conexiunile TCP) sau printr-un mesaj ICMP de port inaccesibil (pentru pachetele UDP).

Consultați [Acțiune de regulă](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Actualizarea quic-go la v0.48.1
* Configurarea corectă a gateway-ului pentru TUN
* Remedieri și îmbunătățiri

#### 1.11.0-alpha.2

* Adăugarea avertismentelor la utilizarea funcționalităților învechite
* Remedieri și îmbunătățiri

#### 1.11.0-alpha.1

* Actualizarea quic-go la v0.48.0
* Remedieri și îmbunătățiri

### 1.10.1

* Remedieri și îmbunătățiri

### 1.10.0

Modificări importante de la versiunea 1.9

* Introducerea redirecționării automate **1**
* Adăugarea suportului pentru AdGuard DNS Filter **2**
* Combinarea câmpurilor de adresă TUN **3**
* Adăugarea opțiunilor de personalizare pentru `auto-route` și `auto-redirect` **4**
* Eliminarea suportului pentru go1.18 și go1.19 **5**
* Acceptarea virgulei după ultimul element în configurația JSON
* Îmbunătățirea detectoarelor de protocol **6**
* Adăugarea noului tip de set de reguli `inline` **7**
* Adăugarea opțiunilor de control al accesului pentru API-ul Clash **8**
* Adăugarea criteriului `rule_set_ip_cidr_accept_empty` pentru filtrarea adreselor în regulile DNS **9**
* Adăugarea suportului pentru reîncărcarea automată a seturilor de reguli locale
* Actualizarea modului de utilizare a fsnotify **10**
* Adăugarea suportului pentru adrese IP în comanda `rule-set match`
* Adăugarea comenzii `rule-set decompile`
* Adăugarea criteriului `process_path_regex` pentru reguli
* Actualizarea uTLS la v1.6.7 **11**
* Optimizarea consumului de memorie al seturilor de reguli **12**

**1**:

Noua funcție de redirecționare automată permite intrării TUN să configureze automat redirecționarea conexiunilor pentru a îmbunătăți performanța proxy-ului.

Când redirecționarea automată este activată, noile opțiuni pentru seturile de adrese de rutare vă permit să configurați automat în firewall regulile CIDR pentru adresele IP de destinație dintr-un set de reguli specificat.

În funcție de configurație, destinațiile specificate sau cele nespecificate vor ocoli rutele sing-box pentru a îmbunătăți performanța (de exemplu, pentru a păstra accelerarea hardware a traficului direct pe router).

Consultați [TUN](/configuration/inbound/tun).

**2**:

Noua funcționalitate vă permite să utilizați listele AdGuard DNS Filter în sing-box fără AdGuard Home.

Consultați [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Consultați [Migrare](/migration/#câmpurile-de-adrese-tun-sunt-îmbinate-tun-address-fields-are-merged).

**4**:

Consultați [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) și [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.10.0 necesită cel puțin Go 1.20.

**6**:

Au fost adăugate detectoare pentru protocoalele BitTorrent, DTLS, RDP și SSH.

Detectorul QUIC poate acum extrage corect numele serverului din cererile Chromium și poate identifica clienții QUIC uzuali, printre care Chromium, Safari, Firefox și quic-go (inclusiv uquic care imită Chrome).

**7**:

Noul tip de [set de reguli](/configuration/rule-set/) inline, care devine și tipul implicit, vă permite să scrieți direct reguli fără antet, fără a crea un fișier pentru setul de reguli.

**8**:

Noile opțiuni de control al accesului vă permit să acordați tablourilor de bord Clash acces la API-ul Clash din rețeaua locală și să limitați manual accesul la API la anumite site-uri web, în loc să îl permiteți tuturor.

Consultați [API Clash](/configuration/experimental/clash-api/).

**9**:

Consultați [Regulă DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box utilizează acum corect fsnotify și continuă monitorizarea dacă fișierul vizat este șters sau recreat prin redenumire (de exemplu, cu `mv`).

Această modificare se aplică tuturor opțiunilor de cale care acceptă reîncărcarea, inclusiv `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` și `rule_set.path`.

**11**:

Unele amprente vechi Chrome au fost eliminate, iar în locul lor se va folosi amprenta chrome. Consultați [uTLS](/configuration/shared/tls#utls).

**12**:

Consultați [Format sursă](/configuration/rule-set/source-format/#version).

### 1.9.7

* Remedieri și îmbunătățiri

#### 1.10.0-beta.11

* Actualizarea uTLS la v1.6.7 **1**

**1**:

Unele amprente vechi Chrome au fost eliminate, iar în locul lor se va folosi amprenta chrome. Consultați [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Adăugarea criteriului `process_path_regex` pentru reguli
* Remedieri și îmbunătățiri

_Versiunile independente de sing-box pentru macOS (>=1.9.5/<1.10.0-beta.11) nu mai pornesc și nu afișează nicio eroare, probabil din cauza unei modificări a politicii de securitate Apple. Pentru a le porni, trebuie să acordați manual extensiei de sistem permisiunea **Acces complet la disc**. În versiunile viitoare vom afișa o notificare în acest sens._

### 1.9.6

* Remedieri și îmbunătățiri

### 1.9.5

* Actualizarea quic-go la v0.47.0
* Remedierea unei probleme din cauza căreia modulul de conectare directă nu rezolva numele de domenii
* Remedierea lipsei unei erori la obținerea unui rezultat gol din cache-ul DNS
* Remedierea compilării cu go1.23
* Remedierea detectorului de protocol pentru fluxuri
* Corectarea unei redirecționări greșite în clash-api
* Remedierea unei scurgeri de resurse în canalul de evenimente WireGuard
* Remedierea ignorării termenelor-limită de citire de către conexiunile cu date în cache
* Remedierea selectării unei interfețe deconectate ca interfață implicită pe Windows
* Actualizarea identificatorilor de pachet pentru clienții de pe platformele Apple **1**

**1**:

Consultați [Migrare](/migration/#actualizări-ale-bundle-identifier-în-clienții-pentru-platformele-apple-bundle-identifier-updates-in-apple-platform-clients).

Lucrăm în continuare la readucerea tuturor aplicațiilor sing-box în App Store și estimăm că vom încheia procesul în decurs de o săptămână (SFI este deja disponibilă în App Store, iar celelalte aplicații în TestFlight).

#### 1.10.0-beta.8

* Remedieri și îmbunătățiri

_Cu ajutorul unui utilizator de pe internet, lucrăm la readucerea aplicațiilor sing-box în App Store și estimăm că vom încheia procesul în decurs de o lună (aplicațiile sunt deja disponibile în TestFlight)._

#### 1.10.0-beta.7

* Actualizarea quic-go la v0.47.0
* Remedieri și îmbunătățiri

#### 1.10.0-beta.6

* Adăugarea detectorului de protocol RDP
* Remedieri și îmbunătățiri

#### 1.10.0-beta.5

* Adăugarea suportului pentru PNA în [API-ul Clash](/configuration/experimental/clash-api/)
* Remedieri și îmbunătățiri

#### 1.10.0-beta.3

* Adăugarea detectorului de protocol SSH
* Remedieri și îmbunătățiri

#### 1.10.0-beta.2

* Compilare cu go1.23
* Remedieri și îmbunătățiri

### 1.9.4

* Actualizarea quic-go la v0.46.0
* Actualizarea algoritmului BBR de control al congestiei din Hysteria2
* Filtrarea valorilor ipv4hint/ipv6hint din înregistrările HTTPS conform strategiei de rezolvare a domeniilor
* Remedierea unei opriri neașteptate pe Android la utilizarea regulilor bazate pe procese
* Remedierea acceptării de către regulile de filtrare a adreselor a interogărilor care nu solicită adrese IP
* Remedierea funcționării serverului UDP pentru intrările Shadowsocks AEAD cu mai mulți utilizatori
* Corectarea listei implicite de protocoale negociate pentru transportul QUIC V2Ray
* Corectarea valorii finale implicite a opțiunilor de configurare a intervalelor de porturi
* Remedierea resetării transporturilor V2Ray
* Remedierea unei erori de tip panic cauzate de generarea unor chei duplicate pentru `domain_suffix` în seturile de reguli
* Remedierea unei probleme care lăsa conexiuni UDP deschise la detectarea protocolului
* Remedieri și îmbunătățiri

_Din cauza unor probleme cu contul nostru de dezvoltator Apple, aplicațiile sing-box pentru platformele Apple nu pot fi descărcate sau actualizate temporar. Dacă firma sau organizația dvs. dorește să ne ajute să revenim în App Store, [contactați-ne](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Actualizarea quic-go la v0.46.0
* Remedieri și îmbunătățiri

#### 1.10.0-alpha.25

* Adăugarea suportului pentru AdGuard DNS Filter **1**

**1**:

Noua funcționalitate vă permite să utilizați listele AdGuard DNS Filter în sing-box fără AdGuard Home.

Consultați [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Adăugarea suportului pentru Chromium în detectorul QUIC
* Adăugarea posibilității de a identifica tipul de client în detectorul QUIC **1**
* Remedieri și îmbunătățiri

**1**:

Detectorul QUIC poate acum extrage corect numele serverului din cererile Chromium și poate identifica clienții QUIC uzuali, printre care Chromium, Safari, Firefox și quic-go (inclusiv uquic care imită Chrome).

Consultați [Detectarea protocolului](/configuration/route/sniff/) și [Regulă de rutare](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimizarea consumului de memorie al seturilor de reguli **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Format sursă](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Adăugarea detectorului de protocol DTLS
* Remedieri și îmbunătățiri

#### 1.10.0-alpha.19

* Adăugarea comenzii `rule-set decompile`
* Adăugarea suportului pentru adrese IP în comanda `rule-set match`
* Remedieri și îmbunătățiri

#### 1.10.0-alpha.18

* Adăugarea noului tip de set de reguli `inline` **1**
* Adăugarea suportului pentru reîncărcarea automată a seturilor de reguli locale
* Actualizarea modului de utilizare a fsnotify **2**
* Remedieri și îmbunătățiri

**1**:

Noul tip de [set de reguli](/configuration/rule-set/) inline, care devine și tipul implicit, vă permite să scrieți direct reguli fără antet, fără a crea un fișier pentru setul de reguli.

**2**:

sing-box utilizează acum corect fsnotify și continuă monitorizarea dacă fișierul vizat este șters sau recreat prin redenumire (de exemplu, cu `mv`).

Această modificare se aplică tuturor opțiunilor de cale care acceptă reîncărcarea, inclusiv `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` și `rule_set.path`.

#### 1.10.0-alpha.17

* Câteva modificări haotice **1**
* Redenumirea criteriilor `rule_set_ipcidr_match_source` din reguli **2**
* Adăugarea criteriului `rule_set_ip_cidr_accept_empty` pentru filtrarea adreselor în regulile DNS **3**
* Actualizarea quic-go la v0.45.1
* Remedieri și îmbunătățiri

**1**:

Este posibil ca unele funcții să nu mai meargă. Semnalați orice problemă întâmpinată în această versiune.

**2**:

Criteriul `rule_set_ipcidr_match_source` din regulile de rutare și DNS a fost redenumit în `rule_set_ip_cidr_match_source`. Vechea denumire va fi eliminată în sing-box 1.11.0.

**3**:

Consultați [Regulă DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Adăugarea opțiunilor de personalizare pentru `auto-route` și `auto-redirect` **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) și [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Combinarea câmpurilor de adresă TUN **1**
* Adăugarea suportului pentru seturi de adrese de rutare la redirecționarea automată **2**

**1**:

Consultați [Migrare](/migration/#câmpurile-de-adrese-tun-sunt-îmbinate-tun-address-fields-are-merged).

**2**:

Noua funcționalitate vă va permite să configurați automat în firewall regulile CIDR pentru adresele IP de destinație din seturile de reguli specificate.

În funcție de configurație, destinațiile specificate sau cele nespecificate vor ocoli rutele sing-box pentru a îmbunătăți performanța (de exemplu, pentru a păstra accelerarea hardware a traficului direct pe router).

Consultați [route_address_set](/configuration/inbound/tun/#route_address_set) și [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Remedierea configurării incorecte a lanțului forward din nftables la redirecționarea automată
* Remedieri și îmbunătățiri

### 1.9.3

* Remedieri și îmbunătățiri

#### 1.10.0-alpha.10

* Remedieri și îmbunătățiri

### 1.9.2

* Remedieri și îmbunătățiri

#### 1.10.0-alpha.8

* Eliminarea suportului pentru go1.18 și go1.19 **1**
* Actualizarea quic-go la v0.45.0
* Actualizarea algoritmului BBR de control al congestiei din Hysteria2
* Remedieri și îmbunătățiri

**1**:

Din cauza dificultăților de întreținere, compilarea sing-box 1.10.0 necesită cel puțin Go 1.20.

### 1.9.1

* Remedieri și îmbunătățiri

#### 1.10.0-alpha.7

* Remedieri și îmbunătățiri

#### 1.10.0-alpha.5

* Îmbunătățirea redirecționării automate **1**

**1**:

Au fost adăugate suportul pentru nftables și interceptarea traficului DNS.

Intrările TUN cu `auto_route` și `auto_redirect` funcționează acum conform așteptărilor pe routere, **fără intervenție manuală**.

#### 1.10.0-alpha.4

* Remedierea redirecționării automate **1**
* Îmbunătățirea rutării automate pe Linux **2**

**1**:

Intrările TUN cu `auto_route` și `auto_redirect` funcționează acum conform așteptărilor pe routere.

**2**:

Intrările TUN cu `auto_route` și `strict_route` funcționează acum conform așteptărilor pe routere și servere, dar trebuie actualizat modul de utilizare a opțiunii [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Mutarea redirecționării automate în TUN **1**
* Remedieri și îmbunătățiri

**1**:

A fost adăugat suportul pentru Linux.

Consultați [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Acceptarea virgulei după ultimul element în configurația JSON
* Adăugarea unei forme simple de redirecționare automată pentru Android **1**
* Adăugarea detectorului de protocol BitTorrent **2**

**1**:

Aceasta vă permite să utilizați intrarea de tip redirect în clientul sing-box pentru Android și configurează automat redirecționarea TCP pentru IPv4 prin su.

Aceasta ar putea atenua simptomele unor persoane cu tulburare obsesiv-compulsivă care cred că redirecționarea poate economisi energie față de proxy-ul HTTP al sistemului.

Consultați [Redirecționare](/configuration/inbound/redirect/).

**2**:

Consultați [Detectarea protocolului](/configuration/route/sniff/).

### 1.9.0

* Remedieri și îmbunătățiri

Modificări importante de la versiunea 1.8

* Actualizarea comportamentului câmpului `domain_suffix` **1**
* Actualizarea formatului câmpului `process_path` pe Windows **2**
* Adăugarea criteriilor de filtrare a adreselor pentru regulile DNS **3**
* Adăugarea suportului pentru opțiunile DNS `client-subnet` **4**
* Adăugarea suportului pentru păstrarea în cache a răspunsurilor DNS respinse **5**
* Adăugarea opțiunilor `bypass_domain` și `search_domain` pentru proxy-ul HTTP al platformei **6**
* Adăugarea criteriului `rule_set_ipcidr_match_source` care lipsea din regulile DNS **7**
* Gestionarea evenimentelor de alimentare pe Windows
* Dezactivarea permanentă a cache-ului pentru transportul DNS fake-ip când `dns.independent_cache` este dezactivată
* Îmbunătățirea modului de trunchiere a răspunsurilor DNS
* Actualizarea protocolului Hysteria
* Actualizarea quic-go la v0.43.1
* Actualizarea gVisor la 20240422.0
* Atenuarea efectelor atacurilor TunnelVision **8**

**1**:

Consultați [Migrare](/migration/#actualizarea-comportamentului-pentru-domain_suffix-domain_suffix-behavior-update).

**2**:

Consultați [Migrare](/migration/#actualizarea-formatului-process_path-pe-windows-process_path-format-update-on-windows).

**3**:

Noua funcționalitate DNS vă permite să ocoliți mai precis proxy-ul pentru site-urile chinezești prin **scurgeri de cereri DNS**. Dacă folosiți această metodă, nu utilizați DNS local necriptat.

Consultați [Câmpuri vechi de filtrare a adreselor](/configuration/dns/rule#câmpuri-vechi-de-filtrare-a-adreselor-legacy-address-filter-fields).

A fost actualizat [exemplul pentru client](/manual/proxy/client#ocolirea-traficului-pentru-utilizatorii-din-china-traffic-bypass-usage-for-chinese-users).

**4**:

Consultați [DNS](/configuration/dns), [Server DNS](/configuration/dns/server) și [Reguli DNS](/configuration/dns/rule).

Deoarece această funcționalitate elimină scurgerile de cereri DNS în situația menționată în `alpha.1`, a fost actualizat [exemplul pentru client](/manual/proxy/client#ocolirea-traficului-pentru-utilizatorii-din-china-traffic-bypass-usage-for-chinese-users).

**5**:

Noua funcționalitate vă permite să păstrați în cache până la expirare rezultatele verificărilor efectuate cu [câmpurile vechi de filtrare a adreselor](/configuration/dns/rule/#câmpuri-vechi-de-filtrare-a-adreselor-legacy-address-filter-fields).

**6**:

Consultați intrarea [TUN](/configuration/inbound/tun).

**7**:

Consultați [Regulă DNS](/configuration/dns/rule/).

**8**:

Consultați [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Remedieri și îmbunătățiri

#### 1.9.0-rc.20

* Acordarea priorității opțiunii `*_route_address` la rutarea automată pe Linux
* Remedierea funcționării opțiunii `*_route_address` la rutarea automată pe Darwin

#### 1.8.14

* Remedierea unei erori de tip panic în Hysteria2
* Remedieri și îmbunătățiri

#### 1.9.0-rc.18

* Adăugarea suportului pentru prefixe personalizate în opțiunile EDNS0 pentru subrețeaua clientului
* Remedierea unei opriri neașteptate în Hysteria2
* Remedierea coruperii datelor din `store_rdrc`
* Actualizarea quic-go la v0.43.1
* Remedieri și îmbunătățiri

#### 1.9.0-rc.16

* Atenuarea efectelor atacurilor TunnelVision **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Remedieri și îmbunătățiri

#### 1.8.13

* Corectarea mapării fake-ip
* Remedieri și îmbunătățiri

#### 1.9.0-rc.14

* Remedieri și îmbunătățiri

#### 1.9.0-rc.13

* Actualizarea protocolului Hysteria
* Actualizarea quic-go la v0.43.0
* Actualizarea gVisor la 20240422.0
* Remedieri și îmbunătățiri

#### 1.8.12

* Avem acum depozite oficiale APT și DNF **1**
* Corectarea valorii MTU pentru pachetele protocoalelor QUIC
* Remedieri și îmbunătățiri

**1**:

Sunt incluse versiunile stabile și beta. Consultați <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Remedieri și îmbunătățiri

#### 1.8.11

* Remedieri și îmbunătățiri

#### 1.8.10

* Remedieri și îmbunătățiri

#### 1.9.0-beta.17

* Actualizarea `quic-go` la v0.42.0
* Remedieri și îmbunătățiri

#### 1.9.0-beta.16

* Remedieri și îmbunătățiri

_Apple a blocat temporar distribuirea prin TestFlight (posibil din cauza numărului prea mare de versiuni beta). Momentan nu vă puteți înscrie la testare și nu puteți instala sau actualiza versiunea beta a aplicației sing-box. Așteptați până la soluționarea problemei._

#### 1.9.0-beta.14

* Actualizarea gVisor la 20240212.0-65-g71212d503
* Remedieri și îmbunătățiri

#### 1.8.9

* Remedieri și îmbunătățiri

#### 1.8.8

* Remedieri și îmbunătățiri

#### 1.9.0-beta.7

* Remedieri și îmbunătățiri

#### 1.9.0-beta.6

* Corectarea criteriilor de filtrare a adreselor din regulile DNS **1**
* Remedierea unei probleme din cauza căreia ieșirea DNS returna date incorecte
* Remedieri și îmbunătățiri

**1**:

A fost remediată o problemă din cauza căreia o regulă DNS de filtrare a adreselor era respinsă în mod eronat în anumite situații. Dacă ați activat `store_rdrc` pentru a salva rezultatele, luați în considerare golirea fișierului cache.

#### 1.8.7

* Remedieri și îmbunătățiri

#### 1.9.0-alpha.15

* Remedieri și îmbunătățiri

#### 1.9.0-alpha.14

* Îmbunătățirea modului de trunchiere a răspunsurilor DNS
* Remedieri și îmbunătățiri

#### 1.9.0-alpha.13

* Remedieri și îmbunătățiri

#### 1.8.6

* Remedieri și îmbunătățiri

#### 1.9.0-alpha.12

* Gestionarea evenimentelor de alimentare pe Windows
* Dezactivarea permanentă a cache-ului pentru transportul DNS fake-ip când `dns.independent_cache` este dezactivată
* Remedieri și îmbunătățiri

#### 1.9.0-alpha.11

* Adăugarea criteriului `rule_set_ipcidr_match_source` care lipsea din regulile DNS **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Regulă DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Adăugarea opțiunilor `bypass_domain` și `search_domain` pentru proxy-ul HTTP al platformei **1**
* Remedieri și îmbunătățiri

**1**:

Consultați intrarea [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Adăugarea suportului pentru păstrarea în cache a răspunsurilor DNS respinse **1**
* Remedieri și îmbunătățiri

**1**:

Noua funcționalitate vă permite să păstrați în cache până la expirare rezultatele verificărilor efectuate cu [câmpurile vechi de filtrare a adreselor](/configuration/dns/rule/#câmpuri-vechi-de-filtrare-a-adreselor-legacy-address-filter-fields).

#### 1.9.0-alpha.7

* Actualizarea gVisor la 20240206.0
* Remedieri și îmbunătățiri

#### 1.9.0-alpha.6

* Remedieri și îmbunătățiri

#### 1.9.0-alpha.3

* Actualizarea `quic-go` la v0.41.0
* Remedieri și îmbunătățiri

#### 1.9.0-alpha.2

* Adăugarea suportului pentru opțiunile DNS `client-subnet` **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [DNS](/configuration/dns), [Server DNS](/configuration/dns/server) și [Reguli DNS](/configuration/dns/rule).

Deoarece această funcționalitate elimină scurgerile de cereri DNS în situația menționată în `alpha.1`, a fost actualizat [exemplul pentru client](/manual/proxy/client#ocolirea-traficului-pentru-utilizatorii-din-china-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Actualizarea comportamentului câmpului `domain_suffix` **1**
* Actualizarea formatului câmpului `process_path` pe Windows **2**
* Adăugarea criteriilor de filtrare a adreselor pentru regulile DNS **3**

**1**:

Consultați [Migrare](/migration/#actualizarea-comportamentului-pentru-domain_suffix-domain_suffix-behavior-update).

**2**:

Consultați [Migrare](/migration/#actualizarea-formatului-process_path-pe-windows-process_path-format-update-on-windows).

**3**:

Noua funcționalitate DNS vă permite să ocoliți mai precis proxy-ul pentru site-urile chinezești prin **scurgeri de cereri DNS**. Dacă folosiți această metodă, nu utilizați DNS local necriptat.

Consultați [Câmpuri vechi de filtrare a adreselor](/configuration/dns/rule#câmpuri-vechi-de-filtrare-a-adreselor-legacy-address-filter-fields).

A fost actualizat [exemplul pentru client](/manual/proxy/client#ocolirea-traficului-pentru-utilizatorii-din-china-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Remedieri și îmbunătățiri

#### 1.8.4

* Remedieri și îmbunătățiri

#### 1.8.2

* Remedieri și îmbunătățiri

#### 1.8.1

* Remedieri și îmbunătățiri

### 1.8.0

* Remedieri și îmbunătățiri

Modificări importante de la versiunea 1.7

* Mutarea configurării fișierului cache din API-ul Clash în opțiuni independente **1**
* Introducerea [seturilor de reguli](/configuration/rule-set/) **2**
* Adăugarea comenzilor `sing-box geoip`, `sing-box geosite` și `sing-box rule-set` **3**
* Posibilitatea de a imbrica reguli logice **4**
* Reguli independente pentru `source_ip_is_private` și `ip_is_private` **5**
* Adăugarea contextului în mesajele de eroare la decodarea JSON **6**
* Respingerea interogărilor interne fake-ip **7**
* Adăugarea suportului pentru GSO în TUN și în interfața de sistem WireGuard **8**
* Adăugarea opțiunii `idle_timeout` pentru ieșirea URLTest **9**
* Adăugarea unui mecanism simplu de detectare a buclelor
* Optimizarea consumului de memorie al conexiunilor inactive
* Actualizarea uTLS la 1.5.4 **10**
* Actualizarea dependențelor **11**

**1**:

Consultați [Fișier cache](/configuration/experimental/cache-file/) și [Migrare](/migration/#migrarea-fișierului-cache-din-clash-api-către-opțiuni-independente-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Seturile de reguli sunt colecții independente de reguli care pot fi compilate în format binar pentru a îmbunătăți performanța. În comparație cu vechile resurse GeoIP și Geosite, acestea pot include mai multe tipuri de reguli, se încarcă mai repede, consumă mai puțină memorie și se pot actualiza automat.

Consultați [Rutare#rule_set](/configuration/route/#rule_set), [Regulă de rutare](/configuration/route/rule/), [Regulă DNS](/configuration/dns/rule/), [Set de reguli](/configuration/rule-set/), [Format sursă](/configuration/rule-set/source-format/) și [Regulă fără antet](/configuration/rule-set/headless-rule/).

Pentru migrarea resurselor GEO, consultați [Migrarea de la GeoIP la seturi de reguli](/migration/#migrarea-geoip-către-seturi-de-reguli-migrate-geoip-to-rule-sets) și [Migrarea de la Geosite la seturi de reguli](/migration/#migrarea-geosite-către-seturi-de-reguli-migrate-geosite-to-rule-sets).

**3**:

Noile comenzi gestionează resursele GeoIP, Geosite și seturile de reguli și vă ajută să migrați resursele GEO la seturi de reguli.

**4**:

Regulile logice din regulile de rutare, din regulile DNS și din noul tip de regulă fără antet pot acum să conțină alte reguli logice.

**5**:

Țara `private` nu a existat niciodată în GeoIP. Aceasta era de fapt implementată intern în V2Ray. Deoarece GeoIP a fost declarat învechit, am transformat această condiție într-o regulă independentă. Consultați [Migrare](/migration/#migrarea-geoip-către-seturi-de-reguli-migrate-geoip-to-rule-sets).

**6**:

Erorile de analiză JSON vor include acum calea cheii curente. Modificarea are efect numai la compilarea cu Go 1.21 sau ulterior.

**7**:

Toate interogările DNS interne omit acum regulile DNS cu un `server` de tip `fakeip`, iar serverul DNS implicit nu mai poate fi de tip `fakeip`.

Această modificare urmărește să împiedice utilizarea incorectă și, în general, nu necesită nicio intervenție.

**8**:

Consultați intrarea [TUN](/configuration/inbound/tun/) și ieșirea [WireGuard](/configuration/outbound/wireguard/).

**9**:

Când URLTest rămâne inactiv o anumită perioadă, testele de latență programate se suspendă.

**10**:

Au fost adăugate câteva [amprente](/configuration/shared/tls#utls) noi. De asemenea, începând cu această versiune, uTLS necesită cel puțin Go 1.20.

**11**:

Actualizarea `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` și `wireguard-go` la cele mai recente versiuni, a `quic-go` la `0.40.1` și a `gvisor` la `20231204.0`

#### 1.8.0-rc.11

* Remedieri și îmbunătățiri

#### 1.7.8

* Remedieri și îmbunătățiri

#### 1.8.0-rc.10

* Remedieri și îmbunătățiri

#### 1.7.7

* Corectarea modului de validare a câmpului `path` în transporturile V2Ray **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Remedieri și îmbunătățiri

#### 1.8.0-rc.3

* Corectarea modului de validare a câmpului `path` în transporturile V2Ray **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Remedieri și îmbunătățiri

#### 1.8.0-rc.1

* Remedieri și îmbunătățiri

#### 1.8.0-beta.9

* Adăugarea unui mecanism simplu de detectare a buclelor
* Remedieri și îmbunătățiri

#### 1.7.5

* Remedieri și îmbunătățiri

#### 1.8.0-alpha.17

* Adăugarea suportului pentru GSO în TUN și în interfața de sistem WireGuard **1**
* Actualizarea uTLS la 1.5.4 **2**
* Actualizarea dependențelor **3**
* Remedieri și îmbunătățiri

**1**:

Consultați intrarea [TUN](/configuration/inbound/tun/) și ieșirea [WireGuard](/configuration/outbound/wireguard/).

**2**:

Au fost adăugate câteva [amprente](/configuration/shared/tls#utls) noi. De asemenea, începând cu această versiune, uTLS necesită cel puțin Go 1.20.

**3**:

Actualizarea `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` și `wireguard-go` la cele mai recente versiuni și a `gvisor` la `20231204.0`

Este posibil ca unele lucruri să nu mai funcționeze. Mult noroc!

#### 1.7.4

* Remedieri și îmbunătățiri

_Din cauza timpului îndelungat de așteptare, publicăm această versiune fără a mai aștepta aprobarea în App Store. Prin urmare, actualizările pentru platformele Apple vor întârzia._

#### 1.8.0-alpha.16

* Remedieri și îmbunătățiri

#### 1.8.0-alpha.15

* Câteva modificări haotice **1**
* Remedieri și îmbunătățiri

**1**:

Optimizarea consumului de memorie al conexiunilor inactive poate avea efect asupra următoarelor protocoale.

| Protocol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Server proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexare | ✗ | ✓ |
| TLS simplu (Trojan/VLESS fără subprotocoale suplimentare) | ✓ | /                |
| Alte protocoale | ✗ | ✗ |

În același timp, este posibil ca orice funcționalitate existentă să nu mai meargă. Semnalați orice problemă întâmpinată în această versiune.

#### 1.8.0-alpha.13

* Remedieri și îmbunătățiri

#### 1.8.0-alpha.10

* Adăugarea opțiunii `idle_timeout` pentru ieșirea URLTest **1**
* Remedieri și îmbunătățiri

**1**:

Când URLTest rămâne inactiv o anumită perioadă, testele de latență programate se suspendă.

#### 1.7.2

* Remedieri și îmbunătățiri

#### 1.8.0-alpha.8

* Adăugarea contextului în mesajele de eroare la decodarea JSON **1**
* Respingerea interogărilor interne fake-ip **2**
* Remedieri și îmbunătățiri

**1**:

Erorile de analiză JSON vor include acum calea cheii curente. Modificarea are efect numai la compilarea cu Go 1.21 sau ulterior.

**2**:

Toate interogările DNS interne omit acum regulile DNS cu un `server` de tip `fakeip`, iar serverul DNS implicit nu mai poate fi de tip `fakeip`.

Această modificare urmărește să împiedice utilizarea incorectă și, în general, nu necesită nicio intervenție.

#### 1.8.0-alpha.7

* Remedieri și îmbunătățiri

#### 1.7.1

* Remedieri și îmbunătățiri

#### 1.8.0-alpha.6

* Corectarea logicii de verificare a corespondenței cu seturile de reguli **1**
* Remedieri și îmbunătățiri

**1**:

Regulile din criteriul `rule_set` pot fi acum considerate, din punct de vedere logic, parte a regulii care utilizează seturile de reguli, în loc să fie combinate strict prin operatorul ȘI.

#### 1.8.0-alpha.5

* Inițializarea în paralel a seturilor de reguli
* Reguli independente pentru `source_ip_is_private` și `ip_is_private` **1**

**1**:

Țara `private` nu a existat niciodată în GeoIP. Aceasta era de fapt implementată intern în V2Ray. Deoarece GeoIP a fost declarat învechit, am transformat această condiție într-o regulă independentă. Consultați [Migrare](/migration/#migrarea-geoip-către-seturi-de-reguli-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Mutarea configurării fișierului cache din API-ul Clash în opțiuni independente **1**
* Introducerea [seturilor de reguli](/configuration/rule-set/) **2**
* Adăugarea comenzilor `sing-box geoip`, `sing-box geosite` și `sing-box rule-set` **3**
* Posibilitatea de a imbrica reguli logice **4**

**1**:

Consultați [Fișier cache](/configuration/experimental/cache-file/) și [Migrare](/migration/#migrarea-fișierului-cache-din-clash-api-către-opțiuni-independente-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Seturile de reguli sunt colecții independente de reguli care pot fi compilate în format binar pentru a îmbunătăți performanța. În comparație cu vechile resurse GeoIP și Geosite, acestea pot include mai multe tipuri de reguli, se încarcă mai repede, consumă mai puțină memorie și se pot actualiza automat.

Consultați [Rutare#rule_set](/configuration/route/#rule_set), [Regulă de rutare](/configuration/route/rule/), [Regulă DNS](/configuration/dns/rule/), [Set de reguli](/configuration/rule-set/), [Format sursă](/configuration/rule-set/source-format/) și [Regulă fără antet](/configuration/rule-set/headless-rule/).

Pentru migrarea resurselor GEO, consultați [Migrarea de la GeoIP la seturi de reguli](/migration/#migrarea-geoip-către-seturi-de-reguli-migrate-geoip-to-rule-sets) și [Migrarea de la Geosite la seturi de reguli](/migration/#migrarea-geosite-către-seturi-de-reguli-migrate-geosite-to-rule-sets).

**3**:

Noile comenzi gestionează resursele GeoIP, Geosite și seturile de reguli și vă ajută să migrați resursele GEO la seturi de reguli.

**4**:

Regulile logice din regulile de rutare, din regulile DNS și din noul tip de regulă fără antet pot acum să conțină alte reguli logice.

### 1.7.0

* Remedieri și îmbunătățiri

Modificări importante de la versiunea 1.6

* Adăugarea [suportului pentru excluderea rutelor](/configuration/inbound/tun/) la intrarea TUN
* Adăugarea [opțiunii de ascultare la intrare](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Adăugarea suportului pentru [transportul HTTPUpgrade din V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Mutarea serverelor de multiplexare și UoT la intrare **3**
* Adăugarea suportului pentru TCP Brutal la multiplexare **4**
* Adăugarea regulilor de rutare și DNS bazate pe `wifi_ssid` și `wifi_bssid` **5**
* Actualizarea quic-go la v0.40.0
* Actualizarea gVisor la 20231113.0

**1**:

Când opțiunea este activată, pentru cererile proxy UDP adresate unui domeniu, răspunsul va conține adresa inițială a pachetului în locul domeniului asociat.

Această opțiune asigură compatibilitatea cu clienții care nu acceptă primirea de pachete UDP cu nume de domeniu ca adresă, cum ar fi Surge.

**2**:

Introdus în V2Ray 5.10.0.

Noul transport HTTPUpgrade oferă performanțe mai bune decât WebSocket și se pretează mai bine la utilizarea abuzivă a rețelelor CDN.

**3**:

Începând cu versiunea 1.7.0, multiplexarea nu mai este activată implicit și trebuie activată explicit în opțiunile de intrare.

**4**

Algoritmul Brutal de control al congestiei din Hysteria, implementat pentru TCP. Este necesară instalarea unui modul de nucleu pe serverul Linux. Pentru detalii, consultați [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Disponibil numai în clienții grafici pentru Android și platformele Apple.

#### 1.7.0-rc.3

* Remedieri și îmbunătățiri

#### 1.6.7

* Adăugarea unui buton pentru dezinstalarea extensiei de sistem în clientul grafic independent pentru macOS
* Restabilirea contextului de utilizator UDP care lipsea la intrările TUIC și Hysteria2
* Remedieri și îmbunătățiri

#### 1.7.0-rc.2

* Restabilirea contextului de utilizator UDP care lipsea la intrările TUIC și Hysteria2
* Adăugarea unui buton pentru dezinstalarea extensiei de sistem în clientul grafic independent pentru macOS

#### 1.6.6

* Remedieri și îmbunătățiri

#### 1.7.0-rc.1

* Remedieri și îmbunătățiri

#### 1.7.0-beta.5

* Actualizarea gVisor la 20231113.0
* Remedieri și îmbunătățiri

#### 1.7.0-beta.4

* Adăugarea regulilor de rutare și DNS bazate pe `wifi_ssid` și `wifi_bssid` **1**
* Remedieri și îmbunătățiri

**1**:

Disponibil numai în clienții grafici pentru Android și platformele Apple.

#### 1.7.0-beta.3

* Remedierea resetării incorecte a valorii TTL când aceasta era zero
* Remedieri și îmbunătățiri

#### 1.6.5

* Remedierea unei opriri neașteptate la eșecul autentificării la intrarea TUIC
* Remedieri și îmbunătățiri

#### 1.7.0-beta.2

* Remedierea unei opriri neașteptate la eșecul autentificării la intrarea TUIC
* Actualizarea quic-go la v0.40.0
* Remedieri și îmbunătățiri

#### 1.6.4

* Remedieri și îmbunătățiri

#### 1.7.0-beta.1

* Remedieri și îmbunătățiri

#### 1.6.3

* Remedierea actualizării automate a profilurilor pe iOS și Android
* Remedieri și îmbunătățiri

#### 1.7.0-alpha.11

* Remedierea actualizării automate a profilurilor pe iOS și Android
* Remedieri și îmbunătățiri

#### 1.7.0-alpha.10

* Remedierea incompatibilității dintre tcp-brutal și TLS
* Remedierea unei probleme care împiedica uneori închiderea clientului pentru Android
* Remedieri și îmbunătățiri

#### 1.6.2

* Remedieri și îmbunătățiri

#### 1.6.1

* [Clientul nostru pentru Android](/clients/android/) este disponibil acum în Google Play Store ▶️
* Remedieri și îmbunătățiri

#### 1.7.0-alpha.6

* Remedieri și îmbunătățiri

#### 1.7.0-alpha.4

* Mutarea serverelor de multiplexare și UoT la intrare **1**
* Adăugarea suportului pentru TCP Brutal la multiplexare **2**

**1**:

Începând cu versiunea 1.7.0, multiplexarea nu mai este activată implicit și trebuie activată explicit în opțiunile de intrare.

**2**

Algoritmul Brutal de control al congestiei din Hysteria, implementat pentru TCP. Este necesară instalarea unui modul de nucleu pe serverul Linux. Pentru detalii, consultați [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Adăugarea suportului pentru [transportul HTTPUpgrade din V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Remedieri și îmbunătățiri

**1**:

Introdus în V2Ray 5.10.0.

Noul transport HTTPUpgrade oferă performanțe mai bune decât WebSocket și se pretează mai bine la utilizarea abuzivă a rețelelor CDN.

### 1.6.0

* Remedieri și îmbunătățiri

Modificări importante de la versiunea 1.5

* [Clientul nostru pentru Apple tvOS](/clients/apple/) este disponibil acum în App Store 🍎
* Actualizarea algoritmului BBR de control al congestiei pentru TUIC și Hysteria2 **1**
* Actualizarea algoritmului Brutal de control al congestiei pentru Hysteria2
* Adăugarea opțiunii `brutal_debug` pentru Hysteria2
* Actualizarea vechiului protocol Hysteria **2**
* Adăugarea unei comenzi pentru generarea unei perechi de chei și a unui certificat TLS autosemnat
* Eliminarea [funcționalităților învechite](/deprecated/) conform planului convenit

**1**:

Niciuna dintre implementările existente în Go ale algoritmului BBR de control al congestiei nu a fost revizuită sau supusă testelor unitare. Această actualizare urmărește să rezolve problemele legate de trimiterile multiple din vechea implementare și poate introduce probleme noi.

**2**

În urma discuțiilor cu autorul inițial, parametrii algoritmului Brutal de control al congestiei și ai protocolului QUIC din vechiul protocol (Hysteria 1) au fost actualizați pentru a corespunde celor din Hysteria 2

#### 1.7.0-alpha.2

* Remedierea erorilor introduse în 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Adăugarea [suportului pentru excluderea rutelor](/configuration/inbound/tun/) la intrarea TUN
* Adăugarea [opțiunii de ascultare la intrare](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Remedieri și îmbunătățiri

**1**:

Când opțiunea este activată, pentru cererile proxy UDP adresate unui domeniu, răspunsul va conține adresa inițială a pachetului în locul domeniului asociat.

Această opțiune asigură compatibilitatea cu clienții care nu acceptă primirea de pachete UDP cu nume de domeniu ca adresă, cum ar fi Surge.

#### 1.5.5

* Remedierea funcționării opțiunii `auto_route` pentru IPv6 pe Linux **1**
* Adăugarea unor versiuni pentru sistemele Windows și macOS mai vechi **2**
* Remedieri și îmbunătățiri

**1**:

Când `auto_route` este activată și `strict_route` este dezactivată, dispozitivul este acum accesibil de la adrese IPv6 externe.

**2**:

Compilate cu Go 1.20, ultima versiune care rulează pe Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra și macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Remedieri și îmbunătățiri

#### 1.6.0-rc.1

* Adăugarea unor versiuni pentru sistemele Windows și macOS mai vechi **1**
* Remedieri și îmbunătățiri

**1**:

Compilate cu Go 1.20, ultima versiune care rulează pe Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra și macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Remedierea funcționării opțiunii `auto_route` pentru IPv6 pe Linux **1**
* Remedieri și îmbunătățiri

**1**:

Când `auto_route` este activată și `strict_route` este dezactivată, dispozitivul este acum accesibil de la adrese IPv6 externe.

#### 1.5.4

* Remedierea unei opriri neașteptate cauzate de cache-ul Clash pe dispozitivele arm32
* Remedieri și îmbunătățiri

#### 1.6.0-beta.3

* Actualizarea vechiului protocol Hysteria **1**
* Remedieri și îmbunătățiri

**1**

În urma discuțiilor cu autorul inițial, parametrii algoritmului Brutal de control al congestiei și ai protocolului QUIC din vechiul protocol (Hysteria 1) au fost actualizați pentru a corespunde celor din Hysteria 2

#### 1.6.0-beta.2

* Adăugarea unei comenzi pentru generarea unei perechi de chei și a unui certificat TLS autosemnat
* Actualizarea algoritmului Brutal de control al congestiei pentru Hysteria2
* Remedierea unei opriri neașteptate cauzate de cache-ul Clash pe dispozitivele arm32
* Actualizarea golang.org/x/net la v0.17.0
* Remedieri și îmbunătățiri

#### 1.6.0-beta.3

* Actualizarea vechiului protocol Hysteria **1**
* Remedieri și îmbunătățiri

**1**

În urma discuțiilor cu autorul inițial, parametrii algoritmului Brutal de control al congestiei și ai protocolului QUIC din vechiul protocol (Hysteria 1) au fost actualizați pentru a corespunde celor din Hysteria 2

#### 1.6.0-beta.2

* Adăugarea unei comenzi pentru generarea unei perechi de chei și a unui certificat TLS autosemnat
* Actualizarea algoritmului Brutal de control al congestiei pentru Hysteria2
* Remedierea unei opriri neașteptate cauzate de cache-ul Clash pe dispozitivele arm32
* Actualizarea golang.org/x/net la v0.17.0
* Remedieri și îmbunătățiri

#### 1.5.3

* Remedierea problemelor de compatibilitate cu Android 14
* Remedieri și îmbunătățiri

#### 1.6.0-beta.1

* Remedieri și îmbunătățiri

#### 1.6.0-alpha.5

* Remedierea problemelor de compatibilitate cu Android 14
* Actualizarea algoritmului BBR de control al congestiei pentru TUIC și Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

Niciuna dintre implementările existente în Go ale algoritmului BBR de control al congestiei nu a fost revizuită sau supusă testelor unitare. Această actualizare urmărește să remedieze o pierdere de memorie în noua implementare introdusă în 1.6.0-alpha.1 și poate introduce probleme noi.

#### 1.6.0-alpha.4

* Adăugarea opțiunii `brutal_debug` pentru Hysteria2
* Remedieri și îmbunătățiri

#### 1.5.2

* [Clientul nostru pentru Apple tvOS](/clients/apple/) este disponibil acum în App Store 🍎
* Remedieri și îmbunătățiri

#### 1.6.0-alpha.3

* Remedieri și îmbunătățiri

#### 1.6.0-alpha.2

* Remedieri și îmbunătățiri

#### 1.5.1

* Remedieri și îmbunătățiri

#### 1.6.0-alpha.1

* Actualizarea algoritmului BBR de control al congestiei pentru TUIC și Hysteria2 **1**
* Actualizarea quic-go la v0.39.0
* Actualizarea gVisor la 20230814.0
* Eliminarea [funcționalităților învechite](/deprecated/) conform planului convenit
* Remedieri și îmbunătățiri

**1**:

Niciuna dintre implementările existente în Go ale algoritmului BBR de control al congestiei nu a fost revizuită sau supusă testelor unitare. Această actualizare urmărește să rezolve problemele legate de trimiterile multiple din vechea implementare și poate introduce probleme noi.

### 1.5.0

* Remedieri și îmbunătățiri

Modificări importante de la versiunea 1.4

* Adăugarea suportului pentru [serverul ECH](/configuration/shared/tls/) în TLS
* Îmbunătățirea configurației clientului TLS ECH
* Adăugarea unui generator de perechi de chei TLS ECH **1**
* Adăugarea suportului pentru TLS ECH în protocoalele bazate pe QUIC **2**
* Adăugarea suportului pentru KDE la opțiunea `set_system_proxy` a intrării HTTP
* Adăugarea suportului pentru protocolul Hysteria2 **3**
* Adăugarea opțiunii `interrupt_exist_connections` pentru ieșirile `Selector` și `URLTest` **4**
* Adăugarea suportului pentru validarea DNS01 la emiterea certificatelor TLS prin ACME **5**
* Adăugarea comenzii `merge` **6**
* Marcarea [funcționalităților învechite](/deprecated/)

**1**:

Comanda este `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Sunt acceptate toate intrările și ieșirile, inclusiv `Naiveproxy`, `Hysteria[/2]`, `TUIC` și `V2ray QUIC transport`.

**3**:

Consultați [Intrare Hysteria2](/configuration/inbound/hysteria2/) și [Ieșire Hysteria2](/configuration/outbound/hysteria2/)

Pentru descrierea protocolului, consultați [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Întrerupe conexiunile existente când se schimbă ieșirea selectată.

Această configurare afectează numai conexiunile de intrare. Conexiunile interne sunt întotdeauna întrerupte.

**5**:

Sunt acceptate numai `Alibaba Cloud DNS` și `Cloudflare`. Consultați [Câmpuri ACME](/configuration/shared/tls#câmpuri-acme-acme-fields) și [Câmpuri de validare DNS01](/configuration/shared/dns01_challenge/).

**6**:

Această comandă analizează și resursele indicate prin căi în fișierul de configurare, precum certificatele TLS sau cheile private SSH, și le încorporează direct în configurație.

#### 1.5.0-rc.6

* Remedieri și îmbunătățiri

#### 1.4.6

* Remedieri și îmbunătățiri

#### 1.5.0-rc.5

* Remedierea unei vulnerabilități cauzate de autentificarea incorectă la intrarea SOCKS5
* Remedieri și îmbunătățiri

**Avertisment de securitate**

Această actualizare remediază o vulnerabilitate cauzată de autentificarea incorectă la intrarea SOCKS din sing-box. Vulnerabilitatea permite unui atacator să ocolească autentificarea utilizatorilor prin cereri special concepute. Le recomandăm tuturor celor care expun servere SOCKS cu autentificarea utilizatorilor într-un mediu nesigur să actualizeze imediat aplicația.

#### 1.4.5

* Remedierea unei vulnerabilități cauzate de autentificarea incorectă la intrarea SOCKS5
* Remedieri și îmbunătățiri

**Avertisment de securitate**

Această actualizare remediază o vulnerabilitate cauzată de autentificarea incorectă la intrarea SOCKS din sing-box. Vulnerabilitatea permite unui atacator să ocolească autentificarea utilizatorilor prin cereri special concepute. Le recomandăm tuturor celor care expun servere SOCKS cu autentificarea utilizatorilor într-un mediu nesigur să actualizeze imediat aplicația.

#### 1.5.0-rc.3

* Remedieri și îmbunătățiri

#### 1.5.0-beta.12

* Adăugarea comenzii `merge` **1**
* Remedieri și îmbunătățiri

**1**:

Această comandă analizează și resursele indicate prin căi în fișierul de configurare, precum certificatele TLS sau cheile private SSH, și le încorporează direct în configurație.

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

* Adăugarea suportului pentru validarea DNS01 la emiterea certificatelor TLS prin ACME **1**
* Remedieri și îmbunătățiri

**1**:

Sunt acceptate numai `Alibaba Cloud DNS` și `Cloudflare`. Consultați [Câmpuri ACME](/configuration/shared/tls#câmpuri-acme-acme-fields) și [Câmpuri de validare DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Adăugarea opțiunii `interrupt_exist_connections` pentru ieșirile `Selector` și `URLTest` **1**
* Remedieri și îmbunătățiri

**1**:

Întrerupe conexiunile existente când se schimbă ieșirea selectată.

Această configurare afectează numai conexiunile de intrare. Conexiunile interne sunt întotdeauna întrerupte.

#### 1.4.3

* Remedieri și îmbunătățiri

#### 1.5.0-beta.8

* Remedieri și îmbunătățiri

#### 1.4.2

* Remedieri și îmbunătățiri

#### 1.5.0-beta.6

* Remedierea problemelor de compatibilitate cu serverul și clientul oficial Hysteria2
* Remedieri și îmbunătățiri
* Marcarea [funcționalităților învechite](/deprecated/)

#### 1.5.0-beta.3

* Remedieri și îmbunătățiri
* Actualizarea documentației Hysteria2 **1**

**1**:

Au fost adăugate note privind problemele de compatibilitate cu serverul și clientul oficial Hysteria2 la utilizarea opțiunii `fastOpen=false` sau a unei valori MTU pentru UDP mai mari sau egale cu 1200.

#### 1.5.0-beta.2

* Adăugarea suportului pentru protocolul Hysteria2 **1**
* Remedieri și îmbunătățiri

**1**:

Consultați [Intrare Hysteria2](/configuration/inbound/hysteria2/) și [Ieșire Hysteria2](/configuration/outbound/hysteria2/)

Pentru descrierea protocolului, consultați [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Adăugarea suportului pentru [serverul ECH](/configuration/shared/tls/) în TLS
* Îmbunătățirea configurației clientului TLS ECH
* Adăugarea unui generator de perechi de chei TLS ECH **1**
* Adăugarea suportului pentru TLS ECH în protocoalele bazate pe QUIC **2**
* Adăugarea suportului pentru KDE la opțiunea `set_system_proxy` a intrării HTTP

**1**:

Comanda este `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Sunt acceptate toate intrările și ieșirile, inclusiv `Naiveproxy`, `Hysteria`, `TUIC` și `V2ray QUIC transport`.

#### 1.4.1

* Remedieri și îmbunătățiri

### 1.4.0

* Remedierea erorilor și actualizarea dependențelor

Modificări importante de la versiunea 1.3

* Adăugarea suportului pentru TUIC **1**
* Adăugarea opțiunii `udp_over_stream` pentru clientul TUIC **2**
* Adăugarea suportului pentru MultiPath TCP **3**
* Adăugarea opțiunilor `include_interface` și `exclude_interface` pentru intrarea TUN
* Suspendarea activităților recurente când nu există conexiune la rețea sau când dispozitivul este inactiv
* Îmbunătățirea clienților pentru Android și platformele Apple

*1*:

Consultați [Intrare TUIC](/configuration/inbound/tuic/) și [Ieșire TUIC](/configuration/outbound/tuic/)

**2**:

Aceasta este o adaptare pentru TUIC a [protocolului UDP prin TCP](/configuration/shared/udp-over-tcp/), concepută pentru a oferi un mod de retransmitere a traficului UDP prin fluxuri QUIC, pe care TUIC nu îl oferă. Fiind un protocol suplimentar, necesită utilizarea pe server a sing-box sau a unui alt program compatibil cu protocolul.

Acest mod nu aduce niciun beneficiu în utilizarea obișnuită a unui proxy UDP și ar trebui aplicat numai la retransmiterea traficului UDP continuu (în principal fluxuri QUIC).

*3*:

Este necesară compilarea sing-box cu Go 1.21.

#### 1.4.0-rc.3

* Remedieri și îmbunătățiri

#### 1.4.0-rc.2

* Remedieri și îmbunătățiri

#### 1.4.0-rc.1

* Remedierea funcționării UDP în TUIC

#### 1.4.0-beta.6

* Adăugarea opțiunii `udp_over_stream` pentru clientul TUIC **1**
* Adăugarea opțiunilor `include_interface` și `exclude_interface` pentru intrarea TUN
* Remedieri și îmbunătățiri

**1**:

Aceasta este o adaptare pentru TUIC a [protocolului UDP prin TCP](/configuration/shared/udp-over-tcp/), concepută pentru a oferi un mod de retransmitere a traficului UDP prin fluxuri QUIC, pe care TUIC nu îl oferă. Fiind un protocol suplimentar, necesită utilizarea pe server a sing-box sau a unui alt program compatibil cu protocolul.

Acest mod nu aduce niciun beneficiu în utilizarea obișnuită a unui proxy UDP și ar trebui aplicat numai la retransmiterea traficului UDP continuu (în principal fluxuri QUIC).

#### 1.4.0-beta.5

* Remedieri și îmbunătățiri

#### 1.4.0-beta.4

* Păstrarea stării extinse sau restrânse a grupurilor în clienții grafici
* Remedieri și îmbunătățiri

#### 1.4.0-beta.3

* Remedieri și îmbunătățiri

#### 1.4.0-beta.2

* Adăugarea suportului pentru MultiPath TCP **1**
* Eliminarea suportului pentru QUIC în Go 1.18 și 1.19 din cauza modificărilor din proiectul de origine
* Remedieri și îmbunătățiri

*1*:

Este necesară compilarea sing-box cu Go 1.21.

#### 1.4.0-beta.1

* Adăugarea suportului pentru TUIC **1**
* Suspendarea activităților recurente când nu există conexiune la rețea sau când dispozitivul este inactiv
* Remedieri și îmbunătățiri

*1*:

Consultați [Intrare TUIC](/configuration/inbound/tuic/) și [Ieșire TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Remedieri și îmbunătățiri

#### 1.3.5

* Remedieri și îmbunătățiri
* Lansarea aplicațiilor noastre client pentru [Apple tvOS](/clients/apple/) **1**
* Adăugarea suportului pentru configurarea proxy-ului per aplicație și pentru declanșarea acțiunilor la instalarea sau actualizarea aplicațiilor în clientul pentru Android
* Adăugarea suportului pentru partajarea profilurilor în clienții pentru Android, iOS și macOS

**1**:

Deoarece aplicația necesită tvOS 17, momentan nu poate fi trimisă spre aprobare în App Store și poate fi descărcată numai prin TestFlight.

#### 1.3.4

* Remedieri și îmbunătățiri
* Aplicația este disponibilă acum în [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) și va fi întotdeauna gratuită! Rețineți că, din cauza procesului de evaluare mai strict și mai lent, versiunile din magazin vor fi publicate cu întârziere.
* Am creat o versiune independentă a clientului pentru macOS (extensia aplicației originale depinde de distribuirea prin App Store). O puteți descărca sub numele SFM-version-universal.zip dintre fișierele publicate odată cu versiunea.

#### 1.3.3

* Remedieri și îmbunătățiri

#### 1.3.1-rc.1

* Remedierea erorilor și actualizarea dependențelor

#### 1.3.1-beta.3

* Lansarea noilor noastre aplicații client pentru [iOS](/clients/apple/) și [macOS](/clients/apple/) **1**
* Remedieri și îmbunătățiri

**1**:

Vechiul link TestFlight și vechea aplicație nu mai sunt valabile.

#### 1.3.1-beta.2

* Remedierea erorilor și actualizarea dependențelor

#### 1.3.1-beta.1

* Remedieri și îmbunătățiri

### 1.3.0

* Remedierea erorilor și actualizarea dependențelor

Modificări importante de la versiunea 1.2

* Adăugarea suportului pentru [FakeIP](/configuration/dns/fakeip/) **1**
* Îmbunătățirea multiplexării **2**
* Adăugarea suportului pentru [maparea DNS inversă](/configuration/dns#reverse_mapping)
* Adăugarea acțiunii `rewrite_ttl` pentru regulile DNS
* Adăugarea opțiunii `store_fakeip` pentru API-ul Clash
* Adăugarea suportului pentru mai multe noduri partenere la ieșirea [WireGuard](/configuration/outbound/wireguard#peers)
* Adăugarea detectării buclelor
* Adăugarea compatibilității cu API-ul Clash.Meta în API-ul Clash
* Descărcarea implicită a Yacd-meta când directorul Clash specificat prin `external_ui` este gol
* Adăugarea opțiunilor pentru cale și anteturi la ieșirea HTTP
* Repetarea verificării URLTest după modificări ale rețelei
* Remedierea funcționării stivei TUN `system` pe iOS
* Remedierea monitorizării rețelei pe Android și iOS
* Actualizarea protocoalelor VLESS și XUDP
* Asigurarea compatibilității splice cu sistemele de statistici de trafic precum API-ul Clash
* Reducerea semnificativă a consumului de memorie al conexiunilor inactive
* Îmbunătățirea stocării în cache a răspunsurilor DNS
* Adăugarea [opțiunii](/configuration/dns#independent_cache) `independent_cache` pentru DNS
* Reimplementarea clientului Shadowsocks
* Adăugarea suportului pentru multiplexare la ieșirea VLESS
* Adăugarea automată a regulilor de firewall Windows necesare funcționării stivei TUN de sistem
* Remedierea suportului pentru TLS 1.2 în clientul ShadowTLS
* Adăugarea [opțiunii](/configuration/experimental/cache-file/#cache_id) `cache_id` pentru fișierul cache Clash
* Remedierea funcționării transportului DNS `local` pe Android

*1*:

Pentru mai multe informații, consultați [Întrebări frecvente](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Au fost adăugate noul protocol de multiplexare `h2mux` și opțiunea de multiplexare `padding`. Consultați [Multiplexare](/configuration/shared/multiplex/).

#### 1.3-rc2

* Remedierea funcționării transportului DNS `local` pe Android
* Remedierea erorilor și actualizarea dependențelor

#### 1.3-rc1

* Remedierea erorilor și actualizarea dependențelor

#### 1.3-beta14

* Remedieri și îmbunătățiri

#### 1.3-beta13

* Remedierea rezolvării domeniilor fakeip  **1**
* Declararea rutării la nivelul 3 ca învechită
* Remedierea erorilor și actualizarea dependențelor

**1**:

Dacă adresa de destinație a conexiunii provine de la fakeip, regulile DNS cu un server de tip fakeip vor fi omise.

#### 1.3-beta12

* Adăugarea automată a regulilor de firewall Windows necesare funcționării stivei TUN de sistem
* Remedierea suportului pentru TLS 1.2 în clientul ShadowTLS
* Adăugarea [opțiunii](/configuration/experimental/cache-file/#cache_id) `cache_id` pentru fișierul cache Clash
* Remedieri și îmbunătățiri

#### 1.3-beta11

* Remedierea erorilor și actualizarea dependențelor

#### 1.3-beta10

* Îmbunătățirea copierii directe **1**
* Îmbunătățirea stocării în cache a răspunsurilor DNS
* Adăugarea [opțiunii](/configuration/dns#independent_cache) `independent_cache` pentru DNS
* Reimplementarea clientului Shadowsocks **2**
* Adăugarea suportului pentru multiplexare la ieșirea VLESS
* Configurarea mecanismului TCP keepalive pentru conexiunile TCP WireGuard prin gVisor
* Remedieri și îmbunătățiri

**1**:

* Asigurarea compatibilității splice cu sistemele de statistici de trafic precum API-ul Clash
* Reducerea semnificativă a consumului de memorie al conexiunilor inactive

**2**:

Îmbunătățirea performanței și reducerea consumului de memorie.

#### 1.3-beta9

* Îmbunătățirea multiplexării **1**
* Remedieri și îmbunătățiri

*1*:

Au fost adăugate noul protocol de multiplexare `h2mux` și opțiunea de multiplexare `padding`. Consultați [Multiplexare](/configuration/shared/multiplex/).

#### 1.2.6

* Remedierea erorilor și actualizarea dependențelor

#### 1.3-beta8

* Remedierea funcționării stivei TUN `system` pe iOS
* Remedierea monitorizării rețelei pe Android și iOS
* Actualizarea protocoalelor VLESS și XUDP **1**
* Remedieri și îmbunătățiri

*1*:

Această actualizare întrerupe compatibilitatea XUDP în VLESS dacă este activat fluxul vision.

#### 1.3-beta7

* Adăugarea opțiunilor `path` și `headers` pentru ieșirea HTTP
* Adăugarea suportului pentru mai mulți utilizatori la intrarea Shadowsocks AEAD veche
* Remedieri și îmbunătățiri

#### 1.2.4

* Remedieri și îmbunătățiri

#### 1.3-beta6

* Remedierea reconectării WireGuard
* Repetarea verificării URLTest după modificări ale rețelei
* Remedierea erorilor și actualizarea dependențelor

#### 1.3-beta5

* Adăugarea compatibilității cu API-ul Clash.Meta în API-ul Clash
* Descărcarea implicită a Yacd-meta când directorul Clash specificat prin `external_ui` este gol
* Adăugarea opțiunilor pentru cale și anteturi la ieșirea HTTP
* Remedieri și îmbunătățiri

#### 1.3-beta4

* Remedierea erorilor

#### 1.3-beta2

* Descărcarea clash-dashboard când directorul Clash specificat prin `external_ui` este gol
* Remedierea erorilor și actualizarea dependențelor

#### 1.3-beta1

* Adăugarea suportului pentru [maparea DNS inversă](/configuration/dns#reverse_mapping)
* Adăugarea suportului pentru [rutarea la nivelul 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Adăugarea acțiunii `rewrite_ttl` pentru regulile DNS
* Adăugarea suportului pentru [FakeIP](/configuration/dns/fakeip/) **2**
* Adăugarea opțiunii `store_fakeip` pentru API-ul Clash
* Adăugarea suportului pentru mai multe noduri partenere la ieșirea [WireGuard](/configuration/outbound/wireguard#peers)
* Adăugarea detectării buclelor

*1*:

În prezent, funcția poate fi utilizată pentru a [ruta conexiunile direct către WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) sau pentru a bloca conexiunile la nivelul IP.

*2*:

Pentru mai multe informații, consultați [Întrebări frecvente](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Lansarea [noii noastre aplicații client pentru Android](/clients/android/)
* Îmbunătățirea NAT pentru destinațiile UDP indicate prin nume de domeniu
* Actualizarea protocolului Reality
* Corectarea calculului TTL pentru răspunsurile DNS
* Remedierea problemelor de compatibilitate ale transportului HTTP V2Ray
* Remedierea erorilor și actualizarea dependențelor

#### 1.2.2

* Acceptarea ieșirii `any` în regulile DNS **1**
* Remedierea erorilor și actualizarea dependențelor

*1*:

Acum puteți utiliza criteriul de ieșire `any` pentru a identifica interogările privind adresele serverelor, fără a mai enumera toate domeniile serverelor în criteriul `domain`.

#### 1.2.1

* Adăugarea gazdei implicite care lipsea din cererile transportului HTTP V2Ray
* Golirea cache-ului DNS pe macOS la pornirea și închiderea interfeței TUN
* Remedierea incompatibilității dintre interceptarea DNS prin TUN și systemd-resolved

### 1.2.0

* Remedierea erorilor și actualizarea dependențelor

Modificări importante de la versiunea 1.1

* Lansarea [noii noastre aplicații client pentru iOS](/clients/apple/)
* Introducerea [versiunii 2 a protocolului UDP prin TCP](/configuration/shared/udp-over-tcp/)
* Adăugarea [opțiunilor specifice platformei](/configuration/inbound/tun#platform) pentru intrarea TUN
* Adăugarea [versiunii 3 a protocolului ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Adăugarea suportului pentru [serverul VLESS](/configuration/inbound/vless/) și [vision](/configuration/outbound/vless#flow)
* Adăugarea suportului pentru [Reality TLS](/configuration/shared/tls/)
* Adăugarea [serviciului NTP](/configuration/ntp/)
* Adăugarea suportului pentru [serverul DNS DHCP](/configuration/dns/server/)
* Adăugarea suportului pentru [validarea cheii gazdei](/configuration/outbound/ssh/) în SSH
* Adăugarea criteriului [query_type](/configuration/dns/rule/) pentru regulile DNS
* Adăugarea suportului pentru conexiuni de rezervă la transporturile V2Ray
* Adăugarea suportului pentru servere TLS personalizate la transporturile V2Ray bazate pe HTTP
* Adăugarea suportului pentru verificarea disponibilității transporturilor V2Ray bazate pe HTTP
* Adăugarea suportului pentru mai multe configurații

#### 1.2-rc1

* Remedierea erorilor și actualizarea dependențelor

#### 1.2-beta10

* Adăugarea suportului pentru mai multe configurații **1**
* Remedierea erorilor și actualizarea dependențelor

*1*:

Acum puteți specifica parametrul `--config` sau `-c` de mai multe ori sau puteți utiliza noul parametru `--config-directory` sau `-C` pentru a încărca toate fișierele de configurare dintr-un director.

Fișierele de configurare încărcate sunt sortate după nume. Pentru a controla ordinea de îmbinare, adăugați un prefix numeric la numele fișierului.

#### 1.1.7

* Îmbunătățirea stabilității serverului VMess
* Corectarea identificării greșite a interfeței implicite de către `auto_detect_interface` pe Windows
* Remedierea erorilor și actualizarea dependențelor

#### 1.2-beta9

* Introducerea [versiunii 2 a protocolului UDP prin TCP](/configuration/shared/udp-over-tcp/)
* Adăugarea suportului pentru verificarea disponibilității transporturilor V2Ray bazate pe HTTP
* Eliminarea limitei de lungime pentru short_id din configurația Reality TLS
* Remedierea erorilor și actualizarea dependențelor

#### 1.2-beta8

* Actualizarea bibliotecilor Reality și uTLS
* Corectarea identificării greșite a interfeței implicite de către `auto_detect_interface` pe Windows

#### 1.2-beta7

* Remedierea problemei de compatibilitate dintre subprotocolul vision din VLESS și clientul Xray-core
* Îmbunătățirea stabilității serverului VMess

#### 1.2-beta6

* Lansarea [noii noastre aplicații client pentru iOS](/clients/apple/)
* Adăugarea [opțiunilor specifice platformei](/configuration/inbound/tun#platform) pentru intrarea TUN
* Adăugarea suportului pentru servere TLS personalizate la transporturile V2Ray bazate pe HTTP
* Adăugarea comenzilor de generare
* Activarea implicită a XUDP în VLESS
* Actualizarea serverului Reality
* Actualizarea protocolului vision
* Corectarea [fluxului utilizatorului în serverul VLESS](/configuration/inbound/vless#usersflow)
* Remedieri de erori
* Actualizarea dependențelor

#### 1.2-beta5

* Adăugarea suportului pentru [serverul VLESS](/configuration/inbound/vless/) și [vision](/configuration/outbound/vless#flow)
* Adăugarea suportului pentru [Reality TLS](/configuration/shared/tls/)
* Corectarea identificării adreselor private

#### 1.1.6

* Îmbunătățirea cererilor VMess
* Remedierea redirecționării IPv6 pe Linux
* Corectarea identificării adreselor private în GeoIP
* Corectarea analizei mesajelor UDP din Hysteria
* Corectarea răspunsului la cererile de conectare SOCKS
* Dezactivarea protecției antetului VMess când este activat un transport
* Actualizarea numărului de versiune și a valorii salt inițiale pentru QUIC v2

#### 1.2-beta4

* Adăugarea [serviciului NTP](/configuration/ntp/)
* Adăugarea suportului pentru mai multe nume de server și mai mulți utilizatori în ShadowTLS
* Adăugarea suportului pentru modul strict în ShadowTLS v3
* Adăugarea suportului pentru uTLS în ShadowTLS v3

#### 1.2-beta3

* Actualizarea numărului de versiune și a valorii salt inițiale pentru QUIC v2
* Corectarea implementării ShadowTLS v3

#### 1.2-beta2

* Adăugarea [versiunii 3 a protocolului ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Adăugarea suportului pentru conexiuni de rezervă la transporturile V2Ray
* Corectarea analizei mesajelor UDP din Hysteria
* Corectarea răspunsului la cererile de conectare SOCKS
* Dezactivarea protecției antetului VMess când este activat un transport

#### 1.2-beta1

* Adăugarea suportului pentru [serverul DNS DHCP](/configuration/dns/server/)
* Adăugarea suportului pentru [validarea cheii gazdei](/configuration/outbound/ssh/) în SSH
* Adăugarea criteriului [query_type](/configuration/dns/rule/) pentru regulile DNS
* Adăugarea API-ului V2Ray pentru [statistici per utilizator](/configuration/experimental/v2ray-api/#statsusers)
* Adăugarea noului API Clash pentru interogări DNS
* Îmbunătățirea cererilor VMess
* Remedierea redirecționării IPv6 pe Linux
* Corectarea identificării adreselor private în GeoIP

#### 1.1.5

* Adăugarea suportului pentru Go 1.20
* Corectarea valorii DF implicite la intrare
* Corectarea rutării pe baza auth_user la intrarea Naive
* Corectarea antetului gRPC lite
* Ignorarea diferenței dintre majuscule și minuscule în numele de domenii din regulile de rutare

#### 1.1.4

* Corectarea jurnalului DNS
* Remedierea scrierilor pe conexiuni HTTP/2 deja închise
* Remedierea creării transportului DNS UDP dintr-o adresă IPv6 simplă

#### 1.1.2

* Remedierea autentificării la proxy-ul HTTP
* Corectarea identificării utilizatorului pentru conexiunile cu pachete transmise prin fluxuri
* Corectarea valorii TTL a răspunsurilor DNS
* Remedierea suprascrierii conexiunilor de tip pachet
* Păstrarea listei de excepții a proxy-ului de sistem
* Îmbunătățirea jurnalului DNS

#### 1.1.1

* Corectarea configurației ACME
* Remedierea conexiunilor de tip pachet VMess
* Suprimarea erorii quic-go la configurarea indicatorului DF

#### 1.1

* Remedierea închiderii cache-ului Clash

Modificări importante de la versiunea 1.0

* Adăugarea suportului pentru utilizarea împreună cu VpnService din Android
* Adăugarea suportului pentru TUN la ieșirea WireGuard
* Adăugarea stivei TUN de sistem
* Adăugarea unui filtru de comentarii pentru configurație
* Adăugarea unei opțiuni pentru a permite omiterea antetului Proxy Protocol
* Adăugarea suportului pentru modul Clash și pentru păstrarea stării între reporniri
* Adăugarea suportului pentru TLS ECH și uTLS în opțiunile TLS de ieșire
* Integrarea modulelor simple-obfs și v2ray-plugin
* Adăugarea ieșirii ShadowsocksR
* Adăugarea ieșirii VLESS și a XUDP
* Eliminarea așteptării răspunsului la negocierea TCP în Hysteria
* Adăugarea suportului pentru multiplexare V2Ray la toate intrările
* Adăugarea suportului pentru XUDP în VMess
* Îmbunătățirea scrierii în WebSocket
* Îmbunătățirea trimiterii răspunsurilor prin TProxy
* Remedierea scurgerilor de cereri DNS cauzate de comportamentul obișnuit al rezoluției DNS pe Windows cu mai multe interfețe de rețea
* Adăugarea opțiunii de ascultare sniff_timeout
* Adăugarea suportului pentru rute personalizate în TUN
* Adăugarea unei opțiuni pentru personalizarea octeților rezervați din WireGuard
* Separarea câmpului bind_address în câmpuri pentru IPv4 și IPv6
* Adăugarea suportului pentru ShadowTLS v1 și v2

#### 1.1-rc1

* Corectarea configurației TLS pentru serverul HTTP/2
* Remedierea unei opriri neașteptate la specificarea unei metode nevalide în intrarea Shadowsocks cu mai mulți utilizatori
* Remedierea ascultării pe UDP
* Corectarea verificării pachetelor nevalide pe macOS

#### 1.1-beta18

* Îmbunătățirea protecției serverului ShadowTLS împotriva sondării active **1**

**1**:

Opțiunea `fallback_after` a fost eliminată.

#### 1.1-beta17

* Remedierea funcționării serverului ShadowTLS **1**

*1*:

A fost adăugată opțiunea [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Adăugarea suportului pentru noul mecanism de stabilire a termenelor-limită din x/h2
* Remedierea copierii prin conducte
* Remedierea decriptării pachetelor xplus
* Corectarea identificării proceselor după nume pe macOS Ventura
* Remedierea mecanismului de menținere a conexiunilor smux
* Corectarea memoriei tampon pentru cererile VMess
* Remedierea transportului h2c
* Remedierea funcționării GeoIP în Tor
* Remedierea conectării prin UDP în clientul de multiplexare
* Corectarea strategiei implicite pentru transportul DNS

#### 1.1-beta16

* Îmbunătățirea serverului ShadowTLS
* Corectarea strategiei implicite pentru transportul DNS
* Actualizarea uTLS la v1.2.0

#### 1.1-beta15

* Adăugarea suportului pentru noul mecanism de stabilire a termenelor-limită din x/h2
* Remedierea conectării prin UDP în clientul de multiplexare
* Corectarea memoriei tampon DNS
* Remedierea reîncercării interogărilor DNS prin QUIC
* Remedierea creării configurației TLS
* Corectarea negocierii ALPN pentru WebSocket
* Remedierea funcționării GeoIP în Tor

#### 1.1-beta14

* Adăugarea suportului pentru mai mulți utilizatori la intrarea Hysteria **1**
* Adăugarea suportului pentru clienți TLS personalizați în implementarea standard gRPC
* Remedierea mecanismului de menținere a conexiunilor smux
* Corectarea memoriei tampon pentru cererile VMess
* Corectarea comportamentului implicit al serverului DNS local
* Remedierea transportului h2c

*1*:

Câmpurile `auth` și `auth_str` au fost înlocuite cu câmpul `users`.

#### 1.1-beta13

* Adăugarea unei opțiuni pentru personalizarea numărului de lucrători la ieșirea WireGuard
* Separarea câmpului bind_address în câmpuri pentru IPv4 și IPv6
* Mutarea operațiilor WFP în modul de rutare strictă
* Remedierea unei erori de tip panic la închiderea ieșirii WireGuard
* Corectarea identificării proceselor după nume pe macOS Ventura
* Remedierea migrării conexiunilor QUIC (contribuție de la @HyNetwork)
* Corectarea gestionării valorii SNI a clientului QUIC (contribuție de la @HyNetwork)

#### 1.1-beta12

* Corectarea configurației uTLS
* Actualizarea quic-go la v0.30.0
* Actualizarea cloudflare-tls la go1.18.7

#### 1.1-beta11

* Adăugarea unei opțiuni pentru personalizarea octeților rezervați din WireGuard
* Remedierea funcționării ShadowTLS v2
* Remedierea transportului DNS prin HTTP/3
* Remedierea copierii prin conducte
* Remedierea decriptării pachetelor xplus
* Remedierea funcționării API-ului V2Ray
* Suprimarea erorii de lipsă a conexiunii la rețea
* Îmbunătățirea transportului DNS local

#### 1.1-beta10

* Adăugarea opțiunii de ascultare [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Adăugarea suportului pentru [rute personalizate](/configuration/inbound/tun#inet4_route_address) în TUN **1**
* Remedierea monitorizării interfețelor
* Corectarea spațiului rezervat la începutul memoriei tampon pentru WebSocket
* Remedierea negocierii uTLS
* Remedierea funcționării ieșirii SSH
* Remedierea detectării mesajelor QUIC ClientHello fragmentate
* Corectarea indicatorului DF în Hysteria
* Remedierea unei depășiri de capacitate în Naive
* Verificarea destinației înainte de conectarea prin UDP
* Actualizarea uTLS la v1.1.5
* Actualizarea tfo-go la v2.0.2
* Actualizarea fsnotify la v1.6.0
* Actualizarea grpc la v1.50.1

*1*:

Opțiunea `strict_route` a fost eliminată pe Windows.

#### 1.0.6

* Remedierea funcționării ieșirii SSH
* Remedierea detectării mesajelor QUIC ClientHello fragmentate
* Remedierea unei depășiri de capacitate în Naive
* Verificarea destinației înainte de conectarea prin UDP

#### 1.1-beta9

* Corectarea rutării pe Windows **1**
* Adăugarea [API-ului de statistici V2Ray](/configuration/experimental/v2ray-api/)
* Adăugarea suportului pentru ShadowTLS v2 **2**
* Remedieri și îmbunătățiri

**1**:

* Remedierea scurgerilor de cereri DNS cauzate de [comportamentul obișnuit al rezoluției DNS cu mai multe interfețe de rețea](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) pe Windows
* Golirea cache-ului DNS din Windows la pornire și la închidere

**2**:

Consultați [Intrare ShadowTLS](/configuration/inbound/shadowtls#version) și [Ieșire ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Remedierea scurgerilor de resurse la închidere
* Îmbunătățirea scrierii în WebSocket
* Îmbunătățirea trimiterii răspunsurilor prin TProxy
* Îmbunătățirea procesării adreselor 4in6
* Remedierea modulelor suplimentare Shadowsocks
* Remedierea lipsei adresei sursă din conexiunea de transport
* Remedierea conexiunilor de ieșire SOCKS5 cu nume de domeniu complet calificat
* Remedierea citirii adresei sursă din grpc-go

#### 1.0.5

* Remedierea lipsei adresei sursă din conexiunea de transport
* Remedierea conexiunilor de ieșire SOCKS5 cu nume de domeniu complet calificat
* Remedierea citirii adresei sursă din grpc-go

#### 1.1-beta7

* Adăugarea suportului pentru multiplexare V2Ray și XUDP la intrarea VMess
* Adăugarea suportului pentru XUDP la ieșirea VMess
* Dezactivarea implicită a indicatorului DF la ieșirea directă
* Remedierea erorilor din 1.1-beta6

#### 1.1-beta6

* Adăugarea [ieșirii URLTest](/configuration/outbound/urltest/)
* Remedierea erorilor din 1.1-beta5

#### 1.1-beta5

* Afișarea etichetelor în rezultatul comenzii version
* Redirecționarea mesajului de întâmpinare Clash către interfața externă
* Mutarea implementării ShadowsocksR în Clash
* Utilizarea opțională a gVisor **1**
* Restructurarea implementării pentru a utiliza miekg/dns
* Restructurarea controlului asocierii la adrese
* Remedierea compilării cu go1.18
* Remedierea funcționării opțiunii store-selected din Clash
* Remedierea închiderii conexiunilor gRPC
* Corectarea logicii de verificare a regulilor pentru porturi
* Corectarea tipului de proxy în API-ul Clash

*1*:

Eticheta de compilare `no_gvisor` a fost înlocuită cu `with_gvisor`.

Stiva TUN implicită este acum system.

#### 1.0.4

* Remedierea închiderii conexiunilor gRPC
* Corectarea logicii de verificare a regulilor pentru porturi
* Corectarea tipului de proxy în API-ul Clash

#### 1.1-beta4

* Integrarea [modulelor suplimentare Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs și v2ray-plugin
* Adăugarea [ieșirii ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Adăugarea [ieșirii VLESS și a XUDP](/configuration/outbound/vless/)
* Eliminarea așteptării răspunsului la negocierea TCP în Hysteria
* Remedierea funcționării clientului SOCKS4
* Remedierea funcționării intrării Hysteria
* Remedierea scrierilor simultane

#### 1.0.3

* Remedierea funcționării clientului SOCKS4
* Remedierea funcționării intrării Hysteria
* Remedierea scrierilor simultane

#### 1.1-beta3

* Remedierea utilizării unui client TLS personalizat în clientul HTTP/2
* Remedierea erorilor din 1.1-beta2

#### 1.1-beta2

* Adăugarea suportului pentru modul Clash și pentru păstrarea stării între reporniri **1**
* Adăugarea suportului pentru TLS ECH și uTLS în opțiunile TLS de ieșire **2**
* Corectarea cererilor SOCKS4
* Corectarea procesării rezultatelor DNS goale

*1*:

Acum sunt acceptate comutarea între moduri prin API-ul Clash și opțiunea `store-selected`. Consultați [Funcționalități experimentale](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) este o extensie TLS care permite clientului să cripteze prima parte a mesajului ClientHello. Consultați [TLS#ECH](/configuration/shared/tls/#câmpuri-ech-ech-fields).

uTLS este o variantă derivată din „crypto/tls” care oferă protecție împotriva identificării pe baza amprentei ClientHello. Consultați [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Corectarea cererilor SOCKS4
* Corectarea procesării rezultatelor DNS goale

#### 1.1-beta1

* Adăugarea suportului pentru utilizarea împreună cu VpnService din Android **1**
* Adăugarea suportului pentru TUN la ieșirea WireGuard **2**
* Adăugarea stivei TUN de sistem **3**
* Adăugarea unui filtru de comentarii pentru configurație **4**
* Adăugarea unei opțiuni pentru a permite omiterea antetului Proxy Protocol
* Adăugarea suportului pentru închiderea unidirecțională a conexiunilor smux
* Activarea implicită a indicatorului DF pentru UDP **5**
* Stabilirea valorii MTU implicite pentru TUN la 9000
* Actualizarea gVisor la 20220905.0

*1*:

În versiunile anterioare, VPN-ul Android nu funcționa când TUN era activat.

Acum puteți utiliza TUN prin VPN și VPN prin TUN. Consultați [Intrare TUN](/configuration/inbound/tun#auto_route).

*2*:

În versiunile anterioare, ieșirea WireGuard se baza pe interfața virtuală gVisor, cu performanțe mai reduse.

Prin utilizarea automată a unei interfețe de sistem, aceasta atinge aceeași performanță ca wireguard-go.

*3*:

Nu depinde de gVisor și oferă performanțe mai bune în unele cazuri.

Are o compatibilitate mai redusă și este posibil să nu fie disponibilă în anumite medii.

*4*:

Acum sunt acceptate fișierele de configurare JSON cu comentarii.

*5*:

Fragmentarea UDP este acum blocată implicit.

Printre implementările care dezactivează implicit segmentarea se numără shadowsocks-libev, shadowsocks-rust și quic-go.

Consultați [Câmpuri de conectare](/configuration/shared/dial#udp_fragment) și [Câmpuri de ascultare](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Corectarea verificării adreselor 4in6 în ip_cidr
* Corectarea formatului nivelului de jurnalizare în API-ul Clash
* Remedierea raportării unui tip de proxy necunoscut în API-ul Clash

#### 1.0

* Remedierea reconectării WireGuard
* Remedierea funcționării intrării Naive
* Corectarea mesajului de eroare privind formatul JSON
* Corectarea procesării semnalului de terminare în VMess
* Remedierea unei erori de flux în Hysteria
* Remedierea închiderii modulului de ascultare la eșecul proxyproto

#### 1.0-rc1

* Corectarea scrierii marcajelor temporale în jurnal
* Remedierea scrierilor de lungime zero
* Remedierea conectării în paralel la ieșirea directă
* Remedierea scrierii datelor UDP în Trojan
* Corectarea rutării DNS
* Adăugarea suportului pentru atribute în Geosite
* Actualizarea documentației pentru [câmpurile de conectare](/configuration/shared/dial/)

#### 1.0-beta3

* Adăugarea suportului pentru [intrări înlănțuite](/configuration/shared/listen#detour)
* Adăugarea criteriului process_path pentru reguli
* Adăugarea suportului pentru redirecționare pe macOS
* Adăugarea [intrării](/configuration/inbound/shadowtls/), a [ieșirii](/configuration/outbound/shadowtls/) și a [exemplelor](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) pentru ShadowTLS
* Remedierea căutării pachetelor Android pentru utilizatorii care nu sunt proprietarii dispozitivului
* Corectarea condiției privind tipul socksaddr
* Corectarea stării sesiunii smux
* Restructurarea documentației pentru intrări și ieșiri
* Remedieri minore

#### 1.0-beta2

* Adăugarea opțiunii strict_route pentru [intrarea TUN](/configuration/inbound/tun#strict_route)
* Adăugarea suportului pentru packetaddr la [ieșirea VMess](/configuration/outbound/vmess/#packet_encoding)
* Adăugarea unei implementări gRPC alternative cu performanțe mai bune
* Adăugarea [imaginii Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Remedierea suprascrierii destinației la detectarea protocolului

#### 1.0-beta1

* Versiunea inițială

##### 2022/08/26

* Corectarea rutării IPv6 pe Linux
* Remedierea citirii mesajelor DNS

##### 2022/08/25

* Utilizarea modului zero în locul modului auto în VMess când TLS este activat
* Adăugarea unei destinații de rezervă în funcție de ALPN pentru Trojan
* Îmbunătățirea regulii ip_cidr
* Corectarea formatului câmpului bind_address
* Remedierea funcționării proxy-ului HTTP cu răspunsuri comprimate
* Corectarea rutării conexiunilor

##### 2022/08/24

* Corectarea umplerii pachetelor în Naive
* Corectarea căii de căutare pe Unix
* Remedierea închiderii conexiunilor care nu sunt duplex
* Adăugarea suportului pentru ACME EAB
* Remedierea închiderii premature pe Windows și capturarea tuturor erorilor
* Traducerea inițială a documentației în chineză simplificată (zh-CN)

##### 2022/08/23

* Adăugarea suportului pentru [transportul V2Ray](/configuration/shared/v2ray-transport/) în VMess și Trojan
* Acceptarea cererilor HTTP în clar la intrarea Naive (poate fi utilizată acum cu nginx)
* Adăugarea suportului pentru Proxy Protocol
* Eliberarea memoriei după pornire
* Analiza antetului X-Forward-For din cererile HTTP
* Gestionarea semnalului SIGHUP

##### 2022/08/22

* Adăugarea unei opțiuni de configurare a strategiei pentru fiecare [server DNS](/configuration/dns/server/)
* Adăugarea adresei de asociere în opțiunile de ieșire

##### 2022/08/21

* Adăugarea [ieșirii Tor](/configuration/outbound/tor/)
* Adăugarea [ieșirii SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Încercarea de a extrage adresa IP din câmpul FQDN al unei adrese socksaddr
* Remedierea citirii pachetelor pe Android 12
* Corectarea rutării pe anumite dispozitive Android
* Îmbunătățirea căutării proceselor pe Linux
* Corectarea scrierii cererilor de autentificare cu nume de utilizator și parolă în SOCKS5
* Omiterea asocierii la o interfață a conexiunilor cu destinație privată
* Adăugarea [mecanismului de rezervă pentru conexiunile Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Adăugarea [intrării](/configuration/inbound/hysteria/) și a [ieșirii](/configuration/outbound/hysteria/) Hysteria
* Adăugarea [emitentului de certificate TLS prin ACME](/configuration/shared/tls/)
* Posibilitatea de a citi configurația de la intrarea standard (-c stdin)
* Actualizarea gVisor la 20220815.0

##### 2022/08/18

* Remedierea căutării proceselor cu stiva lwIP
* Remedierea unei opriri neașteptate a serverului Shadowsocks
* Remedierea unei opriri neașteptate în TUN pe Darwin
* Remedierea scrierii jurnalului într-un fișier

##### 2022/08/17

* Îmbunătățirea transporturilor DNS asincrone

##### 2022/08/16

* Adăugarea criteriului ip_version pentru regulile de rutare și DNS
* Adăugarea ieșirii [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Adăugarea suportului pentru reguli bazate pe UID, utilizator Android și pachet în rutarea [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Remedierea scrierilor simultane în DNS

##### 2022/08/12

* Îmbunătățiri de performanță
* Adăugarea opțiunii UoT pentru ieșirea [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Adăugarea opțiunii UoT pentru ieșirea [Shadowsocks](/configuration/outbound/shadowsocks/) și a suportului pentru UoT la toate intrările

##### 2022/08/10

* Adăugarea intrării [Naive](/configuration/inbound/naive/) cu toate funcționalitățile
* Corectarea opțiunii pentru serverul DNS implicit [#9] (contribuție de la iKirby)

##### 2022/08/09

Nu există un jurnal al modificărilor anterioare.

[#9]: https://github.com/SagerNet/sing-box/pull/9
