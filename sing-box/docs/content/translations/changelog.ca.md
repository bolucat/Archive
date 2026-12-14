---
title: Registre de canvis
---

#### 1.15.0-beta.1

* Afegeix compatibilitat amb el client i el servidor IKEv2 **1**
* Millora la interoperabilitat del client MASQUE **2**
* Correccions i millores

**1**:

Els nous punts finals [Client IKEv2](/configuration/endpoint/ikev2-client/) i [Servidor IKEv2](/configuration/endpoint/ikev2-server/) proporcionen compatibilitat amb VPN IKEv2/IPsec. El nou [servidor DNS IKEv2](/configuration/dns/server/ikev2/) utilitza la configuració DNS proporcionada pel servidor VPN.

**2**:

El [client MASQUE](/configuration/endpoint/masque-client/) ara admet adreces de túnel estàtiques i noves opcions de protocol per funcionar amb més servidors.

#### 1.15.0-alpha.18

* Afegeix compatibilitat amb la reautenticació per al punt final Tailscale **1**
* Correccions i millores

**1**:

Ara pots tornar a autenticar un punt final [Tailscale](/configuration/endpoint/tailscale/) sense tancar la sessió des dels clients gràfics, el Dashboard o `sing-box api tailscale reauthenticate`.

#### 1.14.9

* Rebutja `tun.loopback_address` a les compilacions de l’App Store per a l’iOS i el tvOS
* Correccions i millores

#### 1.15.0-alpha.17

* Actualitza tailscale a v1.106.3
* Correccions i millores

#### 1.14.8

* Correccions i millores

#### 1.15.0-alpha.16

* Correccions i millores

#### 1.14.7

* Correccions i millores

#### 1.15.0-alpha.15

* Correccions i millores

#### 1.14.6

* Correccions i millores

#### 1.15.0-alpha.14

* Elimina la compatibilitat amb go1.25 **1**
* Corregeix el conflicte entre el paquet del client d’escriptori per al Linux i el paquet de la CLI **2**
* Actualitza quic-go a v0.66.0
* Actualitza tailscale a v1.106.1
* Correccions i millores

**1**:

A causa de dificultats de manteniment, sing-box 1.15.0 requereix com a mínim Go 1.26.11 per compilar-se.

**2**:

El paquet del [client d’escriptori](/clients/desktop/) per al Linux (`SFL`) ha passat d’anomenar-se `sing-box` a dir-se `sfl` i ja no instal·la `/usr/bin/sing-box`. Si ja utilitzes l’SFL, abans d’instal·lar el paquet nou has d’eliminar el paquet antic `sing-box` una sola vegada. Les dades del dimoni es conserven a `/var/lib/sing-box-daemon`.

#### 1.14.5

* Actualitza NaiveProxy a 154.0.8037.49-2
* Corregeix el conflicte entre el paquet del client d’escriptori per al Linux i el paquet de la CLI **1**
* Correccions i millores

**1**:

El paquet del [client d’escriptori](/clients/desktop/) per al Linux (`SFL`) ha passat d’anomenar-se `sing-box` a dir-se `sfl` i ja no instal·la `/usr/bin/sing-box`. Si ja utilitzes l’SFL, abans d’instal·lar el paquet nou has d’eliminar el paquet antic `sing-box` una sola vegada. Les dades del dimoni es conserven a `/var/lib/sing-box-daemon`.

#### 1.15.0-alpha.13

* Correccions i millores

#### 1.14.4

* Correccions i millores

#### 1.15.0-alpha.12

* Correccions i millores

#### 1.15.0-alpha.11

* Correccions i millores

#### 1.14.3

* Correccions i millores

#### 1.15.0-alpha.10

* Correccions i millores

#### 1.15.0-alpha.9

* Actualitza NaiveProxy a 154.0.8037.49-2
* Correccions i millores

#### 1.15.0-alpha.8

* Afegeix els elements de regla `dns_server_address` i `dns_search_domain` **1**
* Correccions i millores

**1**:

Comproven les adreces de servidor i els dominis de cerca que els servidors DNS obtenen del sistema, del DHCP o de la VPN.

Consulta [Regla d’encaminament](/configuration/route/rule/#dns_server_address) i [Regla DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Correccions i millores

#### 1.15.0-alpha.7

* Afegeix compatibilitat amb el client i el servidor MASQUE **1**
* Afegeix compatibilitat amb HTTP/2, HTTP/3 i UDP per al servidor intermediari HTTP **2**
* Admet la fixació del certificat complet a TLS **3**
* Correccions i millores

**1**:

Els nous punts finals [Client MASQUE](/configuration/endpoint/masque-client/) i [Servidor MASQUE](/configuration/endpoint/masque-server/) proporcionen intermediació IP sobre HTTP (CONNECT-IP), amb compatibilitat amb HTTP/1.1, HTTP/2 i HTTP/3, assignació d’adreces i anunci de rutes. Poden utilitzar la pila de xarxa interna o una interfície TUN del sistema.

**2**:

S’ha reescrit la implementació del servidor intermediari HTTP. Ara les entrades i sortides HTTP admeten HTTP/2, HTTP/3 i la intermediació UDP mitjançant CONNECT-UDP.

Les sortides HTTP ara utilitzen HTTP/2 per defecte amb retorn automàtic a HTTP/1.1. Les configuracions que utilitzen `path` o la capçalera `Host` continuen utilitzant HTTP/1.1. HTTP/3 es pot activar mitjançant l’opció `version`.

El terme “MASQUE VPN” sol referir-se a CONNECT-IP. La combinació de CONNECT i CONNECT-UDP és una millora de la intermediació HTTP. A l’IETF, CONNECT-UDP i CONNECT-IP es coneixen col·lectivament com a [MASQUE](https://datatracker.ietf.org/wg/masque/about/). El mètode CONNECT tradicional per a la intermediació TCP no és en si mateix un protocol MASQUE.

Consulta [Entrada HTTP](/configuration/inbound/http/) i [Sortida HTTP](/configuration/outbound/http/).

**3**:

Les noves opcions TLS `certificate_sha256` i `client_certificate_sha256` permeten fixar el resum SHA-256 de tot el certificat i complementen les opcions de fixació de clau pública existents.

Consulta [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Correccions i millores

#### 1.15.0-alpha.5

* Afegeix compatibilitat amb Tailcat **1**
* Correccions i millores

**1**:

[Tailcat](https://github.com/tailscale/tailcat) és el pla de dades de Tailscale sense el pla de control. Utilitza túnels WireGuard punt a punt iniciats a través de DERP, amb travessament de NAT.

Consulta [Entrada Tailcat](/configuration/inbound/tailcat/) i [Sortida Tailcat](/configuration/outbound/tailcat/).

El servei DERP pot verificar clients Tailcat amb les noves opcions `verify_client_inbound` i `verify_client_key`. Consulta [Servei DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Correccions i millores

#### 1.14.1

* Correccions i millores

#### 1.15.0-alpha.3

* Millora significativament el rendiment de TUN amb una nova pila TCP/IP **1**
* Correccions i millores

**1**:

Des de 1.15.0, sing-tun utilitza la seva pròpia pila TCP/IP, amb millores substancials respecte a totes les implementacions anteriors en rendiment màxim, eficiència energètica i ús de memòria. Elimina l’opció `stack` per utilitzar-la.

L’opció `stack` és obsoleta i s’eliminarà a sing-box 1.17.0. Consulta [Migració](/migration/#migració-de-la-pila-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Implementa totes les funcions de `auto_redirect` a l’Android **1**
* Afegeix l’opció de punt final `on_demand` **2**
* Afegeix una memòria intermèdia d’escriptura per al fitxer de memòria cau **3**
* Correccions i millores

**1**:

Ara `auto_redirect` funciona plenament a l’Android mitjançant el servei amb privilegis d’arrel del client gràfic o un intèrpret d’ordres amb aquests privilegis.

Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Permet desconnectar el punt final quan sigui necessari.

Consulta [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Client OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) i [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Consulta [Fitxer de memòria cau](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Canvis importants des de la versió 1.13

* Els clients per a l’iOS i el tvOS tornen a ser a l’[App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Afegeix compatibilitat amb el client i el servidor OpenVPN **2**
* Afegeix compatibilitat amb el client OpenConnect **3**
* Afegeix compatibilitat amb el protocol Snell **4**
* Afegeix el reenviament a la capa 3 i la sortida de pont **5**
* Afegeix compatibilitat amb espais de noms de xarxa **6**
* Presentem el servei de l’API de sing-box, el Dashboard i el control remot **7**
* Afegeix l’ordre `api` **8**
* Afegeix serveis USB/IP **9**
* Afegeix el servei Hysteria Realm i el travessament de NAT per a Hysteria2 **10**
* Afegeix la imitació de l’empremta QUIC del Chrome, el perfil BBR, la variació aleatòria de l’interval de salt i l’ofuscació gecko per a Hysteria2 **11**
* Afegeix l’acció de regla DNS `evaluate`, els camps de coincidència de resposta i l’avaluació en paral·lel de respostes DNS **12**
* Ara `ip_version` i `query_type` també s’apliquen a les consultes DNS internes **13**
* Corregeix la semàntica de coincidència indefinida dels conjunts de regles **14**
* Afegeix una memòria cau DNS optimista **15**
* Afegeix opcions de temps d’espera per a les consultes DNS **16**
* Afegeix el servidor DNS mDNS i l’element de regla DNS `preferred_by` **17**
* Afegeix els elements de regla `source_mac_address` i `source_hostname` **18**
* Permet personalitzar el mode DNS de TUN i intercepta per defecte el trànsit DNS de la interfície **19**
* Afegeix opcions noves de NAT per a UDP **20**
* Admet `sniff` en la comprovació prèvia de coincidències **21**
* Unifica el client HTTP **22**
* Unifica els paràmetres d’HTTP/2 i QUIC **23**
* Reestructura la implementació d’ACME per integrar-la al sistema de proveïdors de certificats **24**
* Afegeix els proveïdors de certificats Cloudflare Origin CA i Tailscale **25**
* Afegeix la suplantació TLS **26**
* Afegeix els motors TLS del Windows i d’Apple i el motor HTTP d’Apple **27**
* Afegeix el servidor SSH de Tailscale i la compatibilitat amb Taildrop **28**
* Afegeix compatibilitat amb JSON Schema **29**
* Admet diverses etiquetes i `initial_path` als conjunts de regles **30**
* Afegeix l’element `package_name_regex` a les regles d’encaminament, DNS i sense capçalera
* Afegeix els elements de regla DNS `query_client_subnet` i `query_dnssec` i l’opció d’acció de regla DNS `remove_client_subnet`
* Afegeix opcions d’algorismes de xifratge, MAC i intercanvi de claus a la sortida SSH
* Afegeix l’entrada cloudflared
* Afegeix les opcions de TUN `include_mac_address` i `exclude_mac_address`
* Afegeix l’opció TLS `handshake_timeout`
* Afegeix les opcions `listen_port` i `accept_search_domain` a Tailscale
* Conserva els comentaris en tornar a formatar
* Elimina les [funcions obsoletes](/deprecated/) tal com s’havia acordat
* Presentem [sing-box for Desktop](/clients/desktop/) per al Windows i el Linux **31**
* Afegeix una versió per a dispositius iOS amb jailbreak **32**
* Als clients per a Apple, Android i escriptori, afegeix la compleció automàtica a l’editor JSON, l’informe de consum energètic i el xifratge dels informes exportats, i millora l’actualitzador
* Afegeix els canals beta, testing i oldstable als paquets del Linux i a Docker **33**
* Elimina la compatibilitat amb go1.24 **34**
* Actualitza quic-go a v0.61.0
* Actualitza gVisor a 20260727.0
* Actualitza Tailscale a v1.102.1
* Actualitza uTLS a v1.8.7
* Actualitza NaiveProxy a v150.0.7871.63-2

**1**:

Els clients per a plataformes d’Apple han migrat a un compte de desenvolupador d’Apple nou. Els clients per a l’iOS i el tvOS tornen a estar disponibles a l’App Store amb el nom de sing-box MT. Si fas servir la versió anterior de l’App Store (sing-box VT), has d’instal·lar l’app nova.

A causa de les restriccions de permisos, l’SFM ja no està disponible a l’App Store del macOS. Utilitza la [versió independent](/clients/apple/#descàrrega-versió-independent-per-a-macos-download-macos-standalone-version). Els perfils i els ajustos de l’app anterior no es transfereixen. Consulta [Migració](/migration/#migració-de-les-dades-del-client-independent-del-macos-migrate-the-macos-standalone-client-data).

**2**:

Els nous punts finals [Client OpenVPN](/configuration/endpoint/openvpn-client/) i [Servidor OpenVPN](/configuration/endpoint/openvpn-server/) són compatibles amb els clients i servidors OpenVPN estàndard. Admeten el mode de clau estàtica, xifratges i resums antics, comprovacions de certificats compatibles amb OpenVPN i opcions d’adreçament del túnel, càlcul de l’MSS, finestres de protecció contra repeticions, temporitzadors i renegociació TLS. El nou [servidor DNS OpenVPN](/configuration/dns/server/openvpn/) utilitza les opcions DNS que envien els servidors OpenVPN. Els clients gràfics de sing-box i el [Dashboard](https://github.com/SagerNet/sing-box-dashboard) permeten autenticar el client de manera interactiva.

**3**:

El nou punt final [Client OpenConnect](/configuration/endpoint/openconnect/) admet servidors VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure i Juniper Network Connect. Admet l’inici de sessió únic (SSO) per a AnyConnect, sessions d’autenticació existents, autenticació amb testimonis de portador OIDC, compressió d’AnyConnect i verificació de l’amfitrió de Fortinet mitjançant [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). El nou [servidor DNS OpenConnect](/configuration/dns/server/openconnect/) fa servir els resolutors de DNS dividit que envia el servidor. Els clients gràfics de sing-box i el [Dashboard](https://github.com/SagerNet/sing-box-dashboard) permeten l’autenticació interactiva.

**4**:

Surge considera que mantenir el codi tancat i limitar-ne la difusió pot fer que [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) passi desapercebut, però el 2026 això ja és impossible. Snell encara ofereix avantatges que no tenen altres protocols de trànsit aleatori, com la multiplexació amb tota la semàntica de TCP i la diversitat de característiques del trànsit. Per això, per no reinventar la roda, [l’hem implementat en Go](https://github.com/SagerNet/sing-snell) amb totes les funcions tret del servidor intermediari QUIC de la v5, un comportament tan fidel com hem pogut a la implementació oficial i un rendiment com a mínim equivalent.

Consulta [Entrada Snell](/configuration/inbound/snell/) i [Sortida Snell](/configuration/outbound/snell/).

**5**:

Gràcies a la compatibilitat amb la intermediació ICMP introduïda a sing-box 1.13.0, ara es pot reenviar el trànsit TCP i UDP de les entrades de capa 3 (TUN, WireGuard i Tailscale) directament als punts finals WireGuard i Tailscale a la mateixa capa, sense convertir-lo a la capa 4.

La nova sortida [`bridge`](/configuration/outbound/bridge/) és l’equivalent de `direct` a la capa 3. Reenvia el trànsit de capa 3 (TCP, UDP i ICMP) d’una interfície TUN o d’altres punts finals de capa 3 directament a l’exterior per una interfície de xarxa. Requereix privilegis i funciona al Linux, al macOS, al Windows (mitjançant WinDivert), a l’Android amb accés d’arrel i a l’iOS amb jailbreak. També funciona amb l’element de regla d’encaminament [`preferred_by`](/configuration/route/rule/#preferred_by).

Consulta [Comprovació prèvia de coincidències](/configuration/shared/pre-match/).

**6**:

La nova opció [`network_namespaces`](/configuration/network-namespace/) defineix espais de noms de xarxa del Linux per a les entrades i sortides. S’hi fa referència per etiqueta des del camp nou [`netns`](/configuration/inbound/tun/#netns) de TUN i els camps `netns` existents d’[Escolta](/configuration/shared/listen/#netns) i [Connexió](/configuration/shared/dial/#netns).

El tipus [`unshare`](/configuration/network-namespace/unshare/) crea l’espai de noms a l’inici sense necessitat de privilegis d’arrel. Així, sing-box pot proporcionar sense aquests privilegis una interfície TUN (amb `auto_route` i `auto_redirect`) dins d’un espai de noms al qual pots accedir amb `nsenter`.

**7**:

El nou [servei de l’API de sing-box](/configuration/service/api/) és un servidor gRPC que permet supervisar i controlar la instància de sing-box en execució. Ofereix la mateixa interfície que fan servir localment els clients gràfics, amb l’estat del servei, registres, grups de sortides (selecció i proves d’URL), mode Clash, seguiment de connexions i eines com ara proves de qualitat de la xarxa, proves STUN i operacions de Tailscale. Amb l’opció [`dashboard`](/configuration/service/api/#dashboard) també pot baixar, actualitzar i servir [sing-box-dashboard](/configuration/service/api/#dashboard) directament des del seu port d’escolta.

Els clients gràfics poden controlar instàncies remotes de sing-box que executin el servei de l’API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) és un nou client web per a aquest servei que ofereix una experiència gairebé idèntica a la dels clients gràfics. Hi ha una instància pública a <http://sing-box-dashboard.sagernet.org> (drecera dash.sing-box.app).

**8**:

La nova ordre `sing-box api` és un client de línia d’ordres per al [servei de l’API](/configuration/service/api/) que permet fer les mateixes operacions que els clients gràfics i el Dashboard.

**9**:

Els nous serveis [Servidor USB/IP](/configuration/service/usbip-server/) i [Client USB/IP](/configuration/service/usbip-client/) exporten i importen dispositius USB mitjançant el protocol [USB/IP](https://usbip.sourceforge.net/). Es basen en [sing-usbip](https://github.com/SagerNet/sing-usbip), que afegeix la connexió en calent i manté la interoperabilitat amb l’USB/IP estàndard. Al Linux, al Windows i al macOS, els dispositius locals seleccionats a la configuració (`provider: default`) s’exporten des de la línia d’ordres amb privilegis elevats. Al macOS també cal una compilació amb CGO i tenir desactivada la protecció de la integritat del sistema. Amb `provider: dynamic`, els clients gràfics o el [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) proporcionen els dispositius en temps d’execució mitjançant el servei de l’API.

**10**:

El nou [servei Hysteria Realm](/configuration/service/hysteria-realm/) fa de punt de trobada per al travessament de NAT d’Hysteria2. Els servidors Hysteria2 darrere d’una NAT es registren al domini mitjançant el nou camp d’entrada [`realm`](/configuration/inbound/hysteria2/#realm) i els clients s’hi connecten a través del domini mitjançant el nou camp de sortida [`realm`](/configuration/outbound/hysteria2/#realm). L’opció [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) limita les connexions amb el domini a una sola versió d’IP i [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) manté una assignació de port UDP a la passarel·la local mitjançant UPnP o NAT-PMP.

**11**:

Ara les connexions del client Hysteria2 imiten per defecte la negociació QUIC del Chrome, cosa que dificulta identificar el trànsit per l’empremta de la negociació. Com que el Chrome no declara que admeti Ed25519, la negociació fallarà als servidors que facin servir certificats Ed25519. Consulta [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

També s’hi afegeixen [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) i un tipus nou d’ofuscació de trànsit QUIC, `gecko`, que se suma a `salamander` i permet configurar [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) i [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Els camps de coincidència de resposta ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) i [`response_extra`](/configuration/dns/rule/#response_extra)) es comparen amb la resposta DNS avaluada. El camp nou [`match_response`](/configuration/dns/rule/#match_response) els activa i una acció de regla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) anterior els emplena. També es pot tornar directament la resposta avaluada amb una acció [`respond`](/configuration/dns/rule_action/#respond).

L’acció `evaluate` pot assignar una etiqueta (`tag`) a cada resposta. Això permet mantenir diverses respostes avaluades alhora i seleccionar-les amb regles `match_response` etiquetades. El nou camp [`race`](/configuration/dns/rule_action/#race) permet que les regles que depenen de la resposta competeixin en paral·lel. S’aplica la primera que coincideix i es cancel·len les altres consultes. L’opció `speculative` permet iniciar consultes `evaluate` i `route` mentre hi ha regles que encara competeixen.

Queden obsolets els camps antics de filtre d’adreces de les regles DNS (`ip_cidr` i `ip_is_private` sense `match_response`), l’antiga opció d’acció de regla DNS `strategy` i l’antic element de regla DNS `rule_set_ip_cidr_accept_empty`. Tots tres s’eliminaran a sing-box 1.16.0. Consulta [Migració](/migration/#migració-dels-camps-de-filtre-dadreces-a-la-coincidència-de-respostes-migrate-address-filter-fields-to-response-matching).

**13**:

Ara `ip_version` i `query_type` a les regles DNS, juntament amb `query_type` als conjunts de regles referenciats, s’apliquen a cada avaluació de regles DNS, incloses les coincidències de resolucions internes de dominis que no van adreçades a cap servidor DNS concret (per exemple, una acció de regla d’encaminament `resolve` sense `server` definit). Ja no es poden combinar aquests camps amb cap dels camps DNS marcats com a obsolets a **12** dins d’una mateixa configuració DNS. Si es fa, es rebutja la configuració a l’inici. Consulta [Migració](/migration/#canvis-de-comportament-dip_version-i-query_type-a-les-regles-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Sempre hem descrit la coincidència amb un conjunt de regles com una fusió dels camps de les seves regles amb els de la regla que hi fa referència. Aquesta descripció, però, només resulta intuïtiva quan el conjunt conté una sola regla `default` sense `invert`. Ara la fusió es limita a aquest cas. Qualsevol altre conjunt referenciat es tracta com un `other field`, que coincideix si alguna de les seves regles coincideix per si sola. En els casos corregits, el comportament anterior era a la pràctica indefinit, poc intuïtiu i difícil d’entendre. Per això considerem que el canvi manté la compatibilitat, llevat de les configuracions que funcionaven sense que qui les havia creat entengués per què.

**15**:

La memòria cau DNS optimista torna de seguida una resposta caducada i l’actualitza en segon pla. Així es redueixen les latències més altes de les consultes repetides. S’activa amb [`optimistic`](/configuration/dns/#optimistic) a les opcions DNS i es pot conservar entre reinicis amb la nova opció [`store_dns`](/configuration/experimental/cache-file/#store_dns) del fitxer de memòria cau. Les accions de regla DNS i l’acció de regla d’encaminament `resolve` també disposen del camp [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) per a cada consulta.

Queden obsoletes l’opció DNS `independent_cache` i l’opció `store_rdrc` del fitxer de memòria cau (substituïda per `store_dns`). Totes dues s’eliminaran a sing-box 1.16.0. Consulta [Migració](/migration/#migració-de-la-memòria-cau-dns-independent-migrate-independent-dns-cache).

**16**:

Afegeix [`dns.timeout`](/configuration/dns/#timeout), que es pot redefinir per a cada consulta amb una [acció de regla DNS](/configuration/dns/rule_action/#timeout) o l’[acció de regla d’encaminament `resolve`](/configuration/route/rule_action/#timeout), i el camp `timeout` a [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

El nou [servidor DNS mDNS](/configuration/dns/server/mdns/) envia consultes per multidifusió a la xarxa local. El [servidor DNS local](/configuration/dns/server/local/) predeterminat també resol `*.local.` i les zones inverses d’adreces IPv4 i IPv6 locals d’enllaç. La nova opció [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) respon a consultes de noms d’amfitrió d’una sola etiqueta mitjançant el [resolutor de veïns](/configuration/shared/neighbor/).

El nou element de regla DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) coincideix amb els dominis que els servidors DNS indicats consideren noms preferents. Els tipus de servidor admesos són `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` i `resolved`.

**18**:

Nous elements de regla per identificar dispositius de la LAN per l’adreça MAC i el nom d’amfitrió mitjançant la [resolució de veïns](/configuration/shared/neighbor/). Disponibles al Linux, al macOS i als clients gràfics de l’Android i el macOS.

Consulta [Regla d’encaminament](/configuration/route/rule/#source_mac_address) i [Regla DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Afegeix [`dns_mode`](/configuration/inbound/tun/#dns_mode) i [`dns_address`](/configuration/inbound/tun/#dns_address) a l’entrada TUN. Ara el mode predeterminat `hijack` configura el DNS natiu de la interfície (`systemd-resolved` al Linux i DNS per interfície al Windows i a les plataformes d’Apple) i activa la intercepció de DNS al sistema (una regla `iproute2` al Linux, DNAT de nftables amb `auto_redirect` activat i filtres WFP al Windows amb `strict_route` activat).

**20**:

Els nous camps de [NAT per a UDP](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) i [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) configuren el comportament de l’assignació i el filtratge de NAT i el nombre màxim de sessions NAT per a UDP a les entrades TUN i TProxy i al punt final WireGuard.

**21**:

Ara l’acció `sniff` funciona en la comprovació prèvia de coincidències de les connexions UDP.

Consulta [Comprovació prèvia de coincidències](/configuration/shared/pre-match/#sniff).

**22**:

La nova opció de primer nivell [`http_clients`](/configuration/shared/http-client/) defineix clients HTTP reutilitzables (motor, versió, connector, TLS i paràmetres d’HTTP/2 i QUIC). Els components que fan peticions HTTP de sortida (conjunts de regles remots, proveïdors de certificats ACME i Cloudflare Origin CA i `verify_client_url` de DERP) ara accepten un objecte de client HTTP definit al mateix component o l’etiqueta d’una entrada de `http_clients`. Això substitueix els camps de connexió i TLS que abans es definien a cada component.

L’opció [`route.default_http_client`](/configuration/route/#default_http_client) selecciona el client predeterminat per als conjunts de regles remots. El comportament anterior de fer servir la sortida predeterminada quan `http_clients` és del tot buit queda obsolet i s’eliminarà a sing-box 1.16.0 juntament amb l’antiga opció `download_detour` dels conjunts de regles remots.

**23**:

Ara les sortides basades en QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) i [TUIC](/configuration/outbound/tuic/)) i els clients HTTP que fan servir HTTP/2 o HTTP/3 comparteixen els paràmetres d’[HTTP/2](/configuration/shared/http2/) i [QUIC](/configuration/shared/quic/).

Els camps d’ajust d’Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` i `disable_mtu_discovery` queden obsolets i s’eliminaran a sing-box 1.16.0.

**24**:

Les opcions d’ACME integrades a TLS queden obsoletes. Les substitueix el sistema de [proveïdors de certificats](/configuration/shared/certificate-provider/), al qual es fa referència amb el nou camp TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). El proveïdor [ACME](/configuration/shared/certificate-provider/acme/) incorpora les opcions `account_key`, `key_type`, `profile` (inclosos els certificats d’adreça IP) i `http_client`. Els proveïdors del [repte DNS-01](/configuration/shared/dns01_challenge/) incorporen les opcions `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` i `override_domain`. Consulta [Migració](/migration/#migració-dacme-integrat-al-proveïdor-de-certificats-migrate-inline-acme-to-certificate-provider).

**25**:

Consulta [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) i [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

S’han afegit els camps [`spoof`](/configuration/shared/tls/#spoof) i [`spoof_method`](/configuration/shared/tls/#spoof_method) al TLS de sortida i els camps [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) i [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) a les accions de regla d’encaminament. Quan s’activa aquesta funció, abans de la negociació real s’envia un ClientHello fals amb un SNI permès per enganyar els dispositius intermedis que filtren per SNI. Al Linux i al macOS calen `CAP_NET_RAW` i `CAP_NET_ADMIN` o accés d’arrel. Al Windows calen privilegis d’administrador (ARM64 no és compatible).

**27**:

El nou valor `windows` del camp [`engine`](/configuration/shared/tls/#engine) del TLS de sortida fa que la negociació TLS passi per Schannel mitjançant SSPI al Windows a partir de la compilació 17763.

El nou valor `apple` del camp `engine` del TLS de sortida fa que la negociació TLS passi per `Network.framework` i el nou valor `apple` del [camp `engine` del client HTTP](/configuration/shared/http-client/#engine) fa que les peticions HTTP passin per `NSURLSession`.

**28**:

El nou camp [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) executa un servidor SSH de Tailscale al port 22 de la xarxa tailnet. La llista de control d’accés SSH de la consola d’administració de Tailscale en controla l’accés.

Els punts finals [Tailscale](/configuration/endpoint/tailscale/) ara també admeten [Taildrop](https://tailscale.com/kb/1106/taildrop). Els fitxers rebuts es desen al directori configurat amb [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Pots enviar i gestionar fitxers des dels clients gràfics, el Dashboard o l’ordre `sing-box api`.

**29**:

Ara sing-box ofereix un [esquema JSON](/configuration/schema/) per a la configuració que permet la compleció automàtica i la validació als editors compatibles. Amb el nou camp de primer nivell `$schema` pots seleccionar l’esquema publicat amb la documentació. La nova ordre `sing-box schema` genera un esquema que correspon al binari actual i a les seves etiquetes de compilació.

**30**:

El camp [`tag`](/configuration/rule-set/#tag) dels conjunts de regles ara accepta una llista d’etiquetes per definir alhora diversos conjunts que comparteixen la resta d’opcions. Cada etiqueta substitueix el marcador `{tag}` de `path` o `url`. La nova opció [`initial_path`](/configuration/rule-set/#initial_path) proporciona el contingut inicial dels conjunts de regles remots.

**31**:

El nou client [sing-box for Desktop](/clients/desktop/) ofereix la mateixa experiència que la resta de clients gràfics estàndard de sing-box. Està disponible per al Windows 10 o posterior (x64 / x86 / arm64) i el Linux (x64 / arm64 / armv7l) i es distribueix a [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Hi ha una compilació nova del client [sing-box for Apple](/clients/apple/) per a l’iOS amb jailbreak. Es distribueix com a paquet `.deb` per a l’iOS 15.0 o posterior amb jailbreak sense arrel a [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). A diferència de les compilacions de l’App Store i el TestFlight, permet executar un [servidor SSH de Tailscale](/configuration/endpoint/tailscale/#ssh_server) al dispositiu i admet la [coincidència per procés](/configuration/route/rule/#process_name) a les regles d’encaminament i DNS.

**33**:

Ara els paquets del Linux i les imatges de Docker es publiquen en quatre canals, `sing-box` / `latest` (versió estable), `sing-box-beta` / `latest-beta` (versió preliminar de l’estable), `sing-box-testing` / `latest-testing` (branca de proves) i `sing-box-oldstable` / `latest-oldstable` (branca estable anterior).

**34**:

A causa de dificultats de manteniment, sing-box 1.14.0 requereix com a mínim Go 1.25 per compilar-se.

#### 1.14.0-rc.5

* Correccions i millores

#### 1.13.21

* Correccions i millores

#### 1.14.0-rc.4

* Correccions i millores

#### 1.13.20

* Correccions i millores

#### 1.14.0-rc.2

* Migra els clients de les plataformes d’Apple a un compte de desenvolupador d’Apple nou **1**
* Correccions i millores

**1**:

Al client independent del macOS no es transfereixen els perfils ni els ajustos. Consulta [Migració](/migration/#migració-de-les-dades-del-client-independent-del-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Correccions i millores

#### 1.13.19

* Correccions i millores

#### 1.14.0-beta.16

* Correccions i millores

#### 1.14.0-beta.15

* Afegeix l’ordre `api` **1**
* Afegeix compatibilitat amb Taildrop **2**
* Afegeix l’opció `listen_port` al punt final Tailscale
* Correccions i millores

**1**:

La nova ordre `sing-box api` és un client de línia d’ordres per al [servei de l’API](/configuration/service/api/) que permet fer les mateixes operacions que els clients gràfics i el Dashboard.

**2**:

Els punts finals [Tailscale](/configuration/endpoint/tailscale/) ara admeten [Taildrop](https://tailscale.com/kb/1106/taildrop), la funció de Tailscale per compartir fitxers. Els fitxers rebuts es desen al directori configurat amb la nova opció [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` per defecte). Pots enviar i gestionar fitxers des dels clients gràfics, el Dashboard o la nova ordre `sing-box api`.

#### 1.14.0-beta.14

* Correccions i millores

#### 1.13.18

* Actualitza naiveproxy a v150.0.7871.63-1
* Correccions i millores

#### 1.14.0-beta.10

* Correccions i millores

#### 1.14.0-beta.7

* Afegeix la imitació de l’empremta QUIC del Chrome a Hysteria2 **1**
* Actualitza quic-go a v0.61.0
* Actualitza tailscale a v1.102.1
* Actualitza gvisor a 20260727.0
* Correccions i millores

**1**:

Ara les connexions del client Hysteria2 imiten per defecte la negociació QUIC del Chrome, cosa que dificulta identificar el trànsit per l’empremta de la negociació. Com que el Chrome no declara que admeti Ed25519, la negociació fallarà als servidors que facin servir certificats Ed25519. Consulta [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Elimina per defecte les metadades del client de les peticions AnyTLS **1**
* Actualitza naiveproxy a v150.0.7871.63-1
* Correccions i millores

**1**:

Hem descobert que la implementació del client AnyTLS envia metadades que **el servidor de codi obert no utilitza**. Segons alguns informes, hi ha proveïdors que les fan servir per elaborar perfils dels usuaris i discriminar-los. Ara les deixem buides per defecte i et permetem personalitzar-les. Consulta [Metadades del client AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Elimina per defecte les metadades del client de les peticions AnyTLS **1**
* Correccions i millores

**1**:

Hem descobert que la implementació del client AnyTLS envia metadades que **el servidor de codi obert no utilitza**. Segons alguns informes, hi ha proveïdors que les fan servir per elaborar perfils dels usuaris i discriminar-los. Ara les deixem buides per defecte i et permetem personalitzar-les. Consulta [Metadades del client AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Correccions i millores

#### 1.13.15

* Correccions i millores

#### 1.14.0-beta.2

* Afegeix compatibilitat amb [JSON Schema](/configuration/schema/) **1**
* Correccions i millores

**1**:

Ara sing-box ofereix un esquema JSON per a la configuració que permet la compleció automàtica i la validació als editors compatibles. Amb el nou camp de primer nivell `$schema` pots seleccionar l’esquema publicat amb la documentació. La nova ordre `sing-box schema` genera un esquema que correspon al binari actual i a les seves etiquetes de compilació.

També hem millorat l’editor JSON dels clients gràfics del macOS, l’Android, el Windows i el Linux i hi hem afegit la compleció automàtica basada en l’esquema.

#### 1.14.0-beta.1

* Corregeix la semàntica de coincidència indefinida dels conjunts de regles **1**
* Admet l’avaluació en paral·lel de respostes DNS **2**
* Correccions i millores

**1**:

Sempre hem descrit la coincidència amb un conjunt de regles com una fusió dels camps de les seves regles amb els de la regla que hi fa referència. Aquesta descripció, però, només resulta intuïtiva quan el conjunt conté una sola regla `default` sense `invert`. Ara la fusió es limita a aquest cas. Qualsevol altre conjunt referenciat es tracta com un `other field`, que coincideix si alguna de les seves regles coincideix per si sola. En els casos corregits, el comportament anterior era a la pràctica indefinit, poc intuïtiu i difícil d’entendre. Per això considerem que el canvi manté la compatibilitat, llevat de les configuracions que funcionaven sense que qui les havia creat entengués per què.

**2**:

Ara l’acció [`evaluate`](/configuration/dns/rule_action/#evaluate) pot assignar una etiqueta (`tag`) a cada resposta. Això permet mantenir diverses respostes avaluades alhora i seleccionar-les amb regles [`match_response`](/configuration/dns/rule/#match_response) etiquetades. El nou camp [`race`](/configuration/dns/rule_action/#race) permet que les regles que depenen de la resposta competeixin en paral·lel. S’aplica la primera que coincideix i es cancel·len les altres consultes. La nova opció `speculative` permet iniciar consultes `evaluate` i `route` mentre hi ha regles que encara competeixen. Això redueix la latència, tot i que pot generar consultes que no s’arribin a utilitzar.

#### 1.14.0-alpha.50

* Millora la interoperabilitat d’OpenVPN **1**
* Millora la interoperabilitat d’OpenConnect **2**
* Admet la verificació de l’amfitrió de Fortinet **3**
* Correccions i millores

**1**:

El client i el servidor OpenVPN ara funcionen amb més instal·lacions existents gràcies al mode de clau estàtica, a més xifratges i resums antics i a comprovacions compatibles amb OpenVPN de la finalitat del certificat, l’ús de la clau, l’ús ampliat de la clau i el perfil del certificat. També admeten més opcions d’OpenVPN per a l’adreçament del túnel, el càlcul de l’MSS, les finestres de protecció contra repeticions, els temporitzadors i la renegociació TLS. El nou [servidor DNS OpenVPN](/configuration/dns/server/openvpn/) pot utilitzar tant les opcions DNS modernes com les antigues que envien els servidors OpenVPN i el servidor de sing-box pot enviar tots dos formats.

**2**:

Ara el client OpenConnect admet sessions d’autenticació existents, autenticació amb testimonis de portador OIDC, més camps de plataforma i d’identitat mòbil d’AnyConnect i compressió d’AnyConnect. També permet ajustar l’MTU, el DPD, els temps de reconnexió, el manteniment de les connexions TCP, la confiança TLS i la fixació de certificats. El nou [servidor DNS OpenConnect](/configuration/dns/server/openconnect/) pot utilitzar els resolutors de DNS dividit que envia el servidor i, si s’activa l’opció, també els resolutors generals.

**3**:

El punt final [Client OpenConnect](/configuration/endpoint/openconnect/) ara pot enviar els resultats de la verificació de l’amfitrió de Fortinet amb la nova opció [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Admet l’inici de sessió únic (SSO) a AnyConnect **1**
* Afegeix compatibilitat amb el Linux a l’[app client d’escriptori](/clients/desktop/) **2**
* Correccions i millores

**1**:

El punt final [Client OpenConnect](/configuration/endpoint/openconnect/) ara admet l’autenticació amb inici de sessió únic (SSO) per als servidors Cisco AnyConnect des dels clients gràfics de sing-box.

**2**:

Ara pots baixar el client [sing-box for Desktop](/clients/desktop/) per al Linux (x64 / arm64 / armv7l) des de [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Afegeix compatibilitat amb el client i el servidor OpenVPN **1**
* Afegeix compatibilitat amb el client OpenConnect **2**
* Correccions i millores

**1**:

Els nous punts finals [Client OpenVPN](/configuration/endpoint/openvpn-client/) i [Servidor OpenVPN](/configuration/endpoint/openvpn-server/) són compatibles amb els clients i servidors OpenVPN estàndard. Els clients gràfics de sing-box i el [Dashboard](https://github.com/SagerNet/sing-box-dashboard) permeten autenticar el client de manera interactiva.

**2**:

El nou punt final [Client OpenConnect](/configuration/endpoint/openconnect/) admet servidors VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure i Juniper Network Connect. Els clients gràfics de sing-box i el [Dashboard](https://github.com/SagerNet/sing-box-dashboard) permeten l’autenticació interactiva.

#### 1.14.0-alpha.46

* Admet diverses etiquetes als conjunts de regles **1**
* Afegeix opcions noves de NAT per a UDP **2**
* Correccions i millores

**1**:

El camp [`tag`](/configuration/rule-set/#tag) dels conjunts de regles ara accepta una llista d’etiquetes per definir alhora diversos conjunts que comparteixen la resta d’opcions. Cada etiqueta substitueix el marcador `{tag}` de `path` o `url`.

**2**:

Els nous camps de [NAT per a UDP](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) i [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) configuren el comportament de l’assignació i el filtratge de NAT i el nombre màxim de sessions NAT per a UDP a les entrades TUN i TProxy i al punt final WireGuard.

#### 1.14.0-alpha.45

* Millora l’app client del Windows **1**
* Correccions i millores

**1**:

El [client del Windows](/clients/desktop/) ara inclou un actualitzador, admet la funció nativa del Windows per compartir perfils de sing-box i fitxers JSON i corregeix el terminal SSH de Tailscale. Al client gràfic, el [servidor SSH de Tailscale](/configuration/endpoint/tailscale/#ssh_server) ara pot obrir sessions per a qualsevol usuari local. El client de línia d’ordres continua limitat a l’usuari que executa sing-box. A més, ara es rebutgen per defecte les configuracions que utilitzen privilegis aliens a la xarxa. Hi ha un mode insegur que permet utilitzar-les.

#### 1.14.0-alpha.44

* Presentem la nostra [nova app client del Windows](/clients/desktop/) **1**
* Correccions i millores

**1**:

El nou [client del Windows](/clients/desktop/) ofereix la mateixa experiència que la resta de clients gràfics estàndard de sing-box. Està disponible per al Windows 10 o posterior (x64 / x86 / arm64) i es distribueix com a instal·lador a [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Afegeix compatibilitat amb espais de noms de xarxa **1**
* Correccions i millores

**1**:

La nova opció [`network_namespaces`](/configuration/network-namespace/) defineix espais de noms de xarxa del Linux per a les entrades i sortides. S’hi fa referència per etiqueta des del camp nou [`netns`](/configuration/inbound/tun/#netns) de TUN i els camps `netns` existents d’[Escolta](/configuration/shared/listen/#netns) i [Connexió](/configuration/shared/dial/#netns).

El tipus [`unshare`](/configuration/network-namespace/unshare/) crea l’espai de noms a l’inici sense necessitat de privilegis d’arrel. Així, sing-box pot proporcionar sense aquests privilegis una interfície TUN (amb `auto_route` i `auto_redirect`) dins d’un espai de noms al qual pots accedir amb `nsenter`.

#### 1.14.0-alpha.42

* Correccions i millores

#### 1.14.0-alpha.41

* Afegeix el pont per al Windows **1**
* Admet `preferred_by` al pont **2**
* Permet restringir la versió d’IP al domini d’Hysteria2 **3**
* Afegeix l’assignació de ports al domini d’Hysteria2 **4**
* Correccions i millores

**1**:

La sortida [`bridge`](/configuration/outbound/bridge/) ara funciona al Windows mitjançant WinDivert i requereix privilegis d’administrador.

**2**:

La sortida [`bridge`](/configuration/outbound/bridge/) ara funciona amb l’element de regla d’encaminament [`preferred_by`](/configuration/route/rule/#preferred_by). Es recomana fer servir `preferred_by` com a condició a la regla `route`, ja que només coincideix durant la [comprovació prèvia de coincidències](/configuration/shared/pre-match/) i exclou les adreces locals que no es poden encaminar.

**3**:

El nou camp d’entrada i sortida [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) limita les connexions del domini (STUN, obertura de ports a la NAT i ruta QUIC resultant) a una sola versió d’IP.

**4**:

El nou camp d’entrada i sortida [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) manté una assignació de port UDP a la passarel·la local mitjançant UPnP o NAT-PMP. Això millora la fiabilitat de l’obertura de ports darrere de passarel·les compatibles.

#### 1.14.0-alpha.40

* Afegeix la sortida de pont **1**
* Correccions i millores

**1**:

La nova sortida `bridge` és l’equivalent de `direct` a la capa 3. Reenvia el trànsit de capa 3 (TCP, UDP i ICMP) d’una interfície TUN o d’altres punts finals de capa 3 directament a l’exterior per una interfície de xarxa, sense haver de passar de la capa 3 a la capa 4. Requereix privilegis i funciona al Linux, al macOS, a l’Android amb accés d’arrel i a l’iOS amb jailbreak.

Consulta [Pont](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Admet el reenviament a la capa 3 **1**
* Correccions i millores

**1**:

Gràcies a la compatibilitat amb la intermediació ICMP introduïda a sing-box 1.13.0, ara es pot reenviar el trànsit TCP i UDP de les entrades de capa 3 (TUN, WireGuard i Tailscale) directament als punts finals WireGuard i Tailscale a la mateixa capa, sense convertir-lo a la capa 4.

Consulta [Comprovació prèvia de coincidències](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Afegeix compatibilitat amb el protocol Snell **1**
* Correccions i millores

**1**:

Surge considera que mantenir el codi tancat i limitar-ne la difusió pot fer que [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) passi desapercebut, però el 2026 això ja és impossible. Snell encara ofereix avantatges que no tenen altres protocols de trànsit aleatori, com la multiplexació amb tota la semàntica de TCP i la diversitat de característiques del trànsit. Per això, per no reinventar la roda, [l’hem implementat en Go](https://github.com/SagerNet/sing-snell) amb totes les funcions tret del servidor intermediari QUIC de la v5, un comportament tan fidel com hem pogut a la implementació oficial i un rendiment com a mínim equivalent.

Consulta [Entrada Snell](/configuration/inbound/snell/) i [Sortida Snell](/configuration/outbound/snell/).

#### 1.13.14

* Correccions i millores

#### 1.14.0-alpha.33

* Afegeix una versió per a dispositius iOS amb jailbreak **1**
* Correccions i millores

**1**:

Hi ha una compilació nova del client [sing-box for Apple](/clients/apple/) per a l’iOS amb jailbreak. Es distribueix com a paquet `.deb` per a l’iOS 15.0 o posterior amb jailbreak sense arrel a [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). A diferència de les compilacions de l’App Store i el TestFlight, permet executar un [servidor SSH de Tailscale](/configuration/endpoint/tailscale/#ssh_server) al dispositiu i admet la [coincidència per procés](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`, etc.) a les regles d’encaminament i DNS.

#### 1.14.0-alpha.32

* Afegeix compatibilitat amb el Dashboard al servei de l’API **1**
* Afegeix el servei USB/IP **2**
* Correccions i millores

**1**:

El [servei de l’API de sing-box](/configuration/service/api/) ara pot baixar, actualitzar i servir [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) directament des del seu port d’escolta amb la nova opció [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Els nous serveis [Servidor USB/IP](/configuration/service/usbip-server/) i [Client USB/IP](/configuration/service/usbip-client/) exporten i importen dispositius USB mitjançant el protocol [USB/IP](https://usbip.sourceforge.net/). Es basen en [sing-usbip](https://github.com/SagerNet/sing-usbip), que afegeix la connexió en calent i manté la interoperabilitat amb l’USB/IP estàndard. Al Linux, al Windows i al macOS, els dispositius locals seleccionats a la configuració (`provider: default`) s’exporten des de la línia d’ordres amb privilegis elevats. Al macOS també cal una compilació amb CGO i tenir desactivada la protecció de la integritat del sistema. Amb `provider: dynamic`, els clients gràfics del macOS i l’Android o el [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) proporcionen els dispositius en temps d’execució mitjançant el servei de l’API.

#### 1.14.0-alpha.31

* Correccions i millores

#### 1.14.0-alpha.30

* Presentem el servei de l’API de sing-box **1**
* Presentem el control remot per a les plataformes d’Apple i l’Android **2**
* Presentem el sing-box Dashboard **3**
* Correccions i millores

**1**:

El nou [servei de l’API de sing-box](/configuration/service/api/) és un servidor gRPC que permet supervisar i controlar la instància de sing-box en execució. Ofereix la mateixa interfície que fan servir localment els clients gràfics, amb l’estat del servei, registres, grups de sortides (selecció i proves d’URL), mode Clash, seguiment de connexions i eines com ara proves de qualitat de la xarxa, proves STUN i operacions de Tailscale.

**2**:

Els clients gràfics per a les plataformes d’Apple i l’Android ara poden controlar instàncies remotes de sing-box que executin el servei de l’API. Pots gestionar els servidors remots (URL i secret) als ajustos. Després pots canviar entre el servei local i les instàncies remotes a les pàgines del tauler, els registres, les connexions, els grups i les eines.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) és un nou client web per a aquest servei que ofereix una experiència gairebé idèntica a la dels clients gràfics. Hi ha una instància pública a <http://sing-box-dashboard.sagernet.org> (drecera dash.sing-box.app).

#### 1.14.0-alpha.29

* Correccions i millores

#### 1.13.13

* Correccions i millores

#### 1.14.0-alpha.27

* Afegeix el servidor SSH de Tailscale **1**
* Correccions i millores

**1**:

Afegeix el camp [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) als punts finals [Tailscale](/configuration/endpoint/tailscale/) per executar un servidor SSH de Tailscale al port 22 de la xarxa tailnet. La llista de control d’accés SSH de la consola d’administració de Tailscale en controla l’accés i assigna cada connexió a un usuari local (el comportament varia segons la plataforma i encara no s’admeten l’iOS ni el tvOS). El valor pot ser `true` (equivalent a `{ "enabled": true }`) o un objecte que també defineixi [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) i [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Afegeix l’ofuscació gecko a Hysteria2 **1**
* Correccions i millores

**1**:

Afegeix `gecko` com a nou tipus d’ofuscació de trànsit QUIC per a l’[entrada](/configuration/inbound/hysteria2/#obfstype) i la [sortida](/configuration/outbound/hysteria2/#obfstype) Hysteria2, a més de `salamander`. Gecko permet configurar els camps [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (512 per defecte) i [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (1200 per defecte).

#### 1.14.0-alpha.25

* Retira la declaració d’obsolescència dels camps de connexió del punt final Tailscale i elimina `control_http_client` **1**
* Correccions i millores

**1**:

S’elimina el camp `control_http_client` dels punts finals [Tailscale](/configuration/endpoint/tailscale/) introduït a `1.14.0-alpha.13` i els [camps de connexió](/configuration/endpoint/tailscale/#camps-de-connexió-dial-fields) deixen de considerar-se obsolets.

#### 1.13.12

* Actualitza naiveproxy a v148.0.7778.96-1
* Correccions i millores

#### 1.14.0-alpha.22

* Afegeix el servei Hysteria Realm i el travessament de NAT per a Hysteria2 **1**
* Correccions i millores

**1**:

El nou [servei Hysteria Realm](/configuration/service/hysteria-realm/) fa de punt de trobada per al travessament de NAT d’Hysteria2. Els servidors Hysteria2 darrere d’una NAT es registren al domini mitjançant el nou camp d’entrada [`realm`](/configuration/inbound/hysteria2/#realm) i els clients s’hi connecten a través del domini mitjançant el nou camp de sortida [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Permet personalitzar el mode DNS de TUN i intercepta per defecte el trànsit DNS de la interfície **1**
* Afegeix el servidor DNS mDNS **2**
* Afegeix l’element de regla DNS `preferred_by` **3**
* Afegeix la resolució de noms d’amfitrió basada en veïns al servidor DNS local **4**
* Actualitza NaiveProxy a 148.0.7778.96-1
* Afegeix més mètodes de suplantació TLS i permet utilitzar-los en accions de regla d’encaminament **5**
* Correccions i millores

**1**:

Afegeix [`dns_mode`](/configuration/inbound/tun/#dns_mode) i [`dns_address`](/configuration/inbound/tun/#dns_address) a l’entrada TUN. Ara el mode predeterminat `hijack` configura el DNS natiu de la interfície (`systemd-resolved` al Linux i DNS per interfície al Windows i a les plataformes d’Apple) i activa la intercepció de DNS al sistema (una regla `iproute2` al Linux, DNAT de nftables amb `auto_redirect` activat i filtres WFP al Windows amb `strict_route` activat).

**2**:

El nou [servidor DNS mDNS](/configuration/dns/server/mdns/) envia consultes per multidifusió a la xarxa local. El [servidor DNS local](/configuration/dns/server/local/) predeterminat també resol `*.local.` i les zones inverses d’adreces IPv4 i IPv6 locals d’enllaç.

**3**:

El nou element de regla DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) coincideix amb els dominis que els servidors DNS indicats consideren noms preferents. Els tipus de servidor admesos són `hosts`, `local`, `mdns`, `tailscale` i `resolved`. S’han actualitzat les pàgines d’exemples de [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) i [Resolved](/configuration/dns/server/resolved/) per fer servir aquest element de regla en lloc del patró anterior `evaluate` + `ip_accept_any` + `respond`.

**4**:

Afegeix [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) al servidor DNS local. Per als sufixos indicats (cadascun començat per `.`), el [resolutor de veïns](/configuration/shared/neighbor/) respon a les consultes A/AAAA de noms d’amfitrió d’una sola etiqueta amb aquests sufixos en lloc del servidor DNS superior (per exemple, `[".", ".lan"]`).

**5**:

Afegeix els [mètodes de suplantació](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` i `wrong-timestamp`, i incorpora [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) i [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) a les accions de regla d’encaminament per permetre la suplantació TLS per regla sense configurar el TLS de sortida.

#### 1.14.0-alpha.20

* Correccions i millores

#### 1.14.0-alpha.19

* Conserva els comentaris en tornar a formatar
* Afegeix opcions d’algorismes de xifratge, MAC i intercanvi de claus a la sortida SSH **1**
* Afegeix opcions de temps d’espera per a les consultes DNS **2**
* Correccions i millores

**1**:

Consulta [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Afegeix [`dns.timeout`](/configuration/dns/#timeout), que es pot redefinir per a cada consulta amb una [acció de regla DNS](/configuration/dns/rule_action/#timeout) o l’[acció de regla d’encaminament `resolve`](/configuration/route/rule_action/#timeout), i el camp `timeout` a [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Afegeix el motor TLS del Windows **1**
* Correccions i millores

**1**:

El nou valor `windows` del camp [`engine`](/configuration/shared/tls/#engine) del TLS de sortida fa que la negociació TLS passi per Schannel mitjançant SSPI. Només està disponible a partir de la compilació 17763 del Windows (Windows 10 versió 1809, Windows Server 2019 o posteriors). Només es negocia TLS 1.3 a partir del Windows 11 o el Windows Server 2022.

#### 1.13.11

* Corregeix la fallada del cercador de processos introduïda a 1.13.9
* Correccions i millores

#### 1.14.0-alpha.16

* Admet perfils ACME per a certificats d’adreça IP **1**
* Correccions i millores

**1**:

Consulta [Proveïdor de certificats ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Corregeix la fallada del cercador de processos introduïda a 1.13.9

#### 1.14.0-alpha.15

* Admet dominis de cerca al DNS de Tailscale **1**
* Correccions i millores

**1**:

Consulta [Servidor DNS de Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Correccions i millores

#### 1.14.0-alpha.13

* Unifica el client HTTP **1**
* Afegeix els motors HTTP i TLS d’Apple **2**
* Unifica els paràmetres d’HTTP/2 i QUIC **3**
* Afegeix la suplantació TLS **4**
* Correccions i millores

**1**:

La nova opció de primer nivell [`http_clients`](/configuration/shared/http-client/) defineix clients HTTP reutilitzables (motor, versió, connector, TLS i paràmetres d’HTTP/2 i QUIC). Els components que fan peticions HTTP de sortida (conjunts de regles remots, proveïdors de certificats ACME i Cloudflare Origin CA, `verify_client_url` de DERP i `control_http_client` de Tailscale) ara accepten un objecte de client HTTP definit al mateix component o l’etiqueta d’una entrada de `http_clients`. Això substitueix els camps de connexió i TLS que abans es definien a cada component.

L’opció [`route.default_http_client`](/configuration/route/#default_http_client) selecciona el client HTTP predeterminat per als conjunts de regles remots. Si és buida, es fa servir la primera entrada de `http_clients`. El comportament anterior de fer servir la sortida predeterminada quan `http_clients` és del tot buit queda obsolet i s’eliminarà a sing-box 1.16.0 juntament amb l’antiga opció `download_detour` dels conjunts de regles remots i els antics camps de connexió dels punts finals Tailscale.

**2**:

Les plataformes d’Apple disposen d’un motor `apple` nou en dos àmbits independents

* El [camp `engine` del client HTTP](/configuration/shared/http-client/#engine) envia les peticions HTTP a través de `NSURLSession`.
* El camp [`engine`](/configuration/shared/tls/#engine) del TLS de sortida fa que la negociació TLS de les connexions TCP directes del client TLS passi per `Network.framework`.

Tots dos motors tenen restriccions de plataforma que es documenten a cada camp.

**3**:

Ara les sortides basades en QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) i [TUIC](/configuration/outbound/tuic/)) i els clients HTTP que fan servir HTTP/2 o HTTP/3 comparteixen els paràmetres d’[HTTP/2](/configuration/shared/http2/) i [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` i `disable_path_mtu_discovery`).

Els camps d’ajust d’Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` i `disable_mtu_discovery` queden obsolets i s’eliminaran a sing-box 1.16.0.

**4**:

S’han afegit els camps [`spoof`](/configuration/shared/tls/#spoof) i [`spoof_method`](/configuration/shared/tls/#spoof_method) al TLS de sortida. Quan s’activa aquesta funció, abans de la negociació real s’envia un ClientHello fals amb un SNI permès per enganyar els dispositius intermedis que filtren per SNI. Al Linux i al macOS calen `CAP_NET_RAW` i `CAP_NET_ADMIN` o accés d’arrel. Al Windows calen privilegis d’administrador (ARM64 no és compatible). Es rebutgen els noms de servidor que siguin adreces IP literals.

#### 1.14.0-alpha.12

* Corregeix el servidor DNS fake-ip perquè torni SUCCESS si no s’ha configurat el tipus d’adreça
* Correccions i millores

#### 1.13.8

* Actualitza naiveproxy a v147.0.7727.49-1
* Corregeix el servidor DNS fake-ip perquè torni SUCCESS si no s’ha configurat el tipus d’adreça
* Correccions i millores

#### 1.14.0-alpha.11

* Afegeix una memòria cau DNS optimista **1**
* Actualitza NaiveProxy a 147.0.7727.49
* Correccions i millores

**1**:

La memòria cau DNS optimista torna de seguida una resposta caducada i l’actualitza en segon pla. Així es redueixen les latències més altes de les consultes repetides. S’activa amb [`optimistic`](/configuration/dns/#optimistic) a les opcions DNS i es pot conservar entre reinicis amb la nova opció [`store_dns`](/configuration/experimental/cache-file/#store_dns) del fitxer de memòria cau. Les accions de regla DNS i l’acció de regla d’encaminament `resolve` també disposen del camp [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) per a cada consulta.

Queden obsoletes l’opció DNS `independent_cache` i l’opció `store_rdrc` del fitxer de memòria cau (substituïda per `store_dns`). Totes dues s’eliminaran a sing-box 1.16.0. Consulta [Migració](/migration/#migració-de-la-memòria-cau-dns-independent-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Afegeix l’acció de regla DNS `evaluate` i els camps de coincidència de resposta **1**
* Ara `ip_version` i `query_type` també s’apliquen a les consultes DNS internes **2**
* Afegeix l’element `package_name_regex` a les regles d’encaminament, DNS i sense capçalera **3**
* Afegeix l’entrada cloudflared **4**
* Correccions i millores

**1**:

Els camps de coincidència de resposta ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) i [`response_extra`](/configuration/dns/rule/#response_extra)) es comparen amb la resposta DNS avaluada. El camp nou [`match_response`](/configuration/dns/rule/#match_response) els activa i una acció de regla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) anterior els emplena. També es pot tornar directament la resposta avaluada amb una acció [`respond`](/configuration/dns/rule_action/#respond).

Queden obsolets els camps antics de filtre d’adreces de les regles DNS (`ip_cidr` i `ip_is_private` sense `match_response`), l’antiga opció d’acció de regla DNS `strategy` i l’antic element de regla DNS `rule_set_ip_cidr_accept_empty`. Tots tres s’eliminaran a sing-box 1.16.0. Consulta [Migració](/migration/#migració-dels-camps-de-filtre-dadreces-a-la-coincidència-de-respostes-migrate-address-filter-fields-to-response-matching).

**2**:

Ara `ip_version` i `query_type` a les regles DNS, juntament amb `query_type` als conjunts de regles referenciats, s’apliquen a cada avaluació de regles DNS, incloses les coincidències de resolucions internes de dominis que no van adreçades a cap servidor DNS concret (per exemple, una acció de regla d’encaminament `resolve` sense `server` definit). Ja no es poden combinar aquests camps amb cap dels camps DNS marcats com a obsolets a **1** dins d’una mateixa configuració DNS. Si es fa, es rebutja la configuració a l’inici. Consulta [Migració](/migration/#canvis-de-comportament-dip_version-i-query_type-a-les-regles-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Consulta [Regla d’encaminament](/configuration/route/rule/#package_name_regex), [Regla DNS](/configuration/dns/rule/#package_name_regex) i [Regla sense capçalera](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Consulta [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Correccions i millores

#### 1.13.6

* Correccions i millores

#### 1.14.0-alpha.8

* Afegeix el perfil BBR i la variació aleatòria de l’interval de salt a Hysteria2 **1**
* Correccions i millores

**1**:

Consulta [Entrada Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) i [Sortida Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Correccions i millores

#### 1.14.0-alpha.7

* Correccions i millores

#### 1.13.4

* Correccions i millores

#### 1.14.0-alpha.4

* Reestructura la implementació d’ACME per integrar-la al sistema de proveïdors de certificats **1**
* Afegeix el proveïdor de certificats Cloudflare Origin CA **2**
* Afegeix el proveïdor de certificats Tailscale **3**
* Correccions i millores

**1**:

Consulta [Proveïdor de certificats](/configuration/shared/certificate-provider/) i [Migració](/migration/#migració-dacme-integrat-al-proveïdor-de-certificats-migrate-inline-acme-to-certificate-provider).

**2**:

Consulta [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Consulta [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Inclou els paquets APK de l’OpenWrt i l’Alpine a la distribució **1**
* Adapta la versió al macOS 10.13 High Sierra **2**
* El servei OCM afegeix compatibilitat amb WebSocket a l’API Responses **3**
* Correccions i millores

**1**:

Els fitxers APK de l’Alpine inclouen `linux` al nom per distingir-los dels APK de l’OpenWrt, que porten el prefix `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Els binaris per a versions antigues del macOS (amb el sufix `-legacy-macos-10.13`) ara admeten el macOS 10.13 High Sierra. S’han compilat amb Go 1.25 i pedaços de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consulta [OCM](/configuration/service/ocm).

#### 1.12.24

* Correccions i millores

#### 1.14.0-alpha.2

* Inclou els paquets APK de l’OpenWrt i l’Alpine a la distribució **1**
* Adapta la versió al macOS 10.13 High Sierra **2**
* El servei OCM afegeix compatibilitat amb WebSocket a l’API Responses **3**
* Correccions i millores

**1**:

Els fitxers APK de l’Alpine inclouen `linux` al nom per distingir-los dels APK de l’OpenWrt, que porten el prefix `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Els binaris per a versions antigues del macOS (amb el sufix `-legacy-macos-10.13`) ara admeten el macOS 10.13 High Sierra. S’han compilat amb Go 1.25 i pedaços de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consulta [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Afegeix els elements de regla `source_mac_address` i `source_hostname` **1**
* Afegeix les opcions de TUN `include_mac_address` i `exclude_mac_address` **2**
* Actualitza NaiveProxy a 145.0.7632.159 **3**
* Correccions i millores

**1**:

Nous elements de regla per identificar dispositius de la LAN per l’adreça MAC i el nom d’amfitrió mitjançant la resolució de veïns. Disponibles al Linux, al macOS i als clients gràfics de l’Android i el macOS.

Consulta [Regla d’encaminament](/configuration/route/rule/#source_mac_address), [Regla DNS](/configuration/dns/rule/#source_mac_address) i [Resolució de veïns](/configuration/shared/neighbor/).

**2**:

Permet limitar l’encaminament de TUN a determinats dispositius o excloure’ls per adreça MAC. Només funciona al Linux amb `auto_route` i `auto_redirect` activats.

Consulta [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Aquesta actualització del codi base de Chromium la manté Project S i no és una actualització oficial de NaiveProxy.

#### 1.13.2

* Correccions i millores

#### 1.13.1

* Correccions i millores

#### 1.12.14

* Incorpora correccions de versions posteriors

#### 1.13.0

Canvis importants des de la versió 1.12

* Afegeix la sortida NaiveProxy **1**
* Admet la comprovació prèvia de coincidències amb `auto_redirect` **2**
* Millora `auto_redirect` **3**
* Afegeix l’opció de certificats de Chrome Root Store **4**
* Afegeix opcions noves als proveïdors del repte DNS-01 d’ACME **5**
* Admet la consulta de l’estat de la Wi-Fi al Linux i al Windows **6**
* Afegeix les preferències de corbes, la fixació de claus públiques amb SHA256, mTLS i `query_server_name` d’ECH a les opcions TLS **7**
* Afegeix compatibilitat amb kTLS **8**
* Admet la intermediació de peticions d’eco ICMP (ping) **9**
* Afegeix els elements de regla `interface_address`, `network_interface_address` i `default_interface_address` **10**
* Afegeix l’element de regla d’encaminament `preferred_by` **11**
* Millora el servidor DNS `local` **12**
* Afegeix les opcions `disable_tcp_keep_alive`, `tcp_keep_alive` i `tcp_keep_alive_interval` als camps d’escolta i de connexió **13**
* Afegeix l’opció `bind_address_no_port` als camps de connexió **14**
* Afegeix opcions d’interfície del sistema, servidor de retransmissió i anunci d’etiquetes al punt final Tailscale **15**
* Afegeix el servei Claude Code Multiplexer **16**
* Afegeix el servei OpenAI Codex Multiplexer **17**
* Reestructura la interfície gràfica dels clients d’Apple i Android
* Permet compartir configuracions mitjançant [QRS](https://github.com/qifi-dev/qrs) als clients d’Apple i Android
* A l’Android, permet evitar la detecció de la VPN mitjançant Xposed
* Elimina la compatibilitat amb go1.23 **18**
* Retira la compatibilitat amb l’Android 5.0 **19**
* Actualitza uTLS a v1.8.2 **20**
* Actualitza quic-go a v0.59.0
* Actualitza gVisor a v20250811
* Actualitza Tailscale a v1.92.4

**1**:

La sortida NaiveProxy ara admet QUIC, ECH, UDP sobre TCP i el control de congestió configurable de QUIC.

Només està disponible a les plataformes d’Apple, l’Android, el Windows i algunes arquitectures del Linux. Cada versió per al Windows inclou `libcronet.dll`. Assegura’t que aquest fitxer es trobi al mateix directori que `sing-box.exe` o en un directori inclòs a `PATH`.

Consulta [Sortida NaiveProxy](/configuration/outbound/naive/).

**2**:

Ara `auto_redirect` et permet decidir quines connexions no passen per sing-box segons les regles d’encaminament.

S’incorpora una nova acció de regla `bypass` per oferir aquesta funció. Si la regla coincideix durant la comprovació prèvia, la connexió s’estableix directament sense passar per sing-box.

Aquesta funció requereix el Linux amb `auto_redirect` activat.

Consulta [Comprovació prèvia de coincidències](/configuration/shared/pre-match/) i [Acció de regla](/configuration/route/rule_action/#bypass).

**3**:

Ara `auto_redirect` rebutja per defecte les connexions MPTCP per resoldre problemes de compatibilitat. Amb la nova opció `exclude_mptcp` pots fer que aquestes connexions no passin per sing-box.

Afegeix una regla alternativa d’iproute2 que es comprova després de les regles predeterminades del sistema (32766 main i 32767 default). Si les taules del sistema no contenen cap ruta, el trànsit s’encamina a la taula de sing-box. Pots personalitzar l’índex de la regla amb `auto_redirect_iproute2_fallback_rule_index` (32768 per defecte).

Consulta [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Afegeix `chrome` com a nova opció de magatzem de certificats a més de `mozilla`. Tots dos magatzems exclouen els certificats de les autoritats de certificació amb seu a la Xina.

Consulta [Certificat](/configuration/certificate/#store).

**5**:

Consulta [Repte DNS-01](/configuration/shared/dns01_challenge/).

**6**:

Ara sing-box pot supervisar l’estat de la Wi-Fi al Linux i al Windows per aplicar regles d’encaminament basades en `wifi_ssid` i `wifi_bssid`.

Consulta [Estat de la Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Consulta [TLS](/configuration/shared/tls/).

**8**:

Afegeix les opcions `kernel_tx` i `kernel_rx` a l’entrada TLS. Permet delegar el processament de TLS al nucli mitjançant `splice(2)` al Linux 5.1 o posterior amb TLS 1.3.

Consulta [TLS](/configuration/shared/tls/).

**9**:

Ara sing-box pot fer d’intermediari per a peticions d’eco ICMP (ping). Les regles d’encaminament disposen d’un nou tipus de xarxa `icmp`. Funciona des de les entrades TUN, WireGuard i Tailscale cap a les sortides Direct, WireGuard i Tailscale. L’acció `reject` també pot respondre a les peticions d’eco ICMP.

**10**:

Nous elements de regla per comprovar les adreces IP de les interfícies, disponibles a les regles d’encaminament, les regles DNS i els conjunts de regles.

**11**:

Coincideix amb les rutes preferents de les sortides. A Tailscale inclou els dominis MagicDNS i les IP permeses dels altres nodes. A WireGuard inclou les IP permeses dels altres nodes.

**12**:

Ara el servidor DNS `local` fa servir la resolució nativa de la plataforma, amb `getaddrinfo`/libresolv a les plataformes d’Apple i D-Bus de systemd-resolved al Linux. La nova opció `prefer_go` permet desactivar-la.

Consulta [DNS local](/configuration/dns/server/local/).

**13**:

El període inicial predeterminat de manteniment de les connexions TCP s’ha reduït de 10 a 5 minuts.

Consulta [Camps de connexió](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Admet l’opció de sòcol del Linux `IP_BIND_ADDRESS_NO_PORT` quan es vincula explícitament una adreça d’origen.

Això permet reutilitzar el mateix port d’origen per a diverses connexions i millora l’escalabilitat quan el servidor intermediari gestiona moltes connexions simultànies.

Consulta [Camps de connexió](/configuration/shared/dial/#bind_address_no_port).

**15**:

Ara el punt final Tailscale pot crear una interfície TUN del sistema per gestionar el trànsit directament. S’hi afegeixen les opcions `relay_server_port` i `relay_server_static_endpoints` per a les connexions de retransmissió entrants i `advertise_tags` per anunciar etiquetes ACL.

Consulta [Punt final Tailscale](/configuration/endpoint/tailscale/).

**16**:

El servei CCM (Claude Code Multiplexer) et permet accedir remotament a la subscripció local de Claude Code amb testimonis personalitzats sense haver d’autenticar-te amb OAuth als clients remots.

Consulta [CCM](/configuration/service/ccm).

**17**:

Consulta [OCM](/configuration/service/ocm).

**18**:

A causa de dificultats de manteniment, sing-box 1.13.0 requereix com a mínim Go 1.24 per compilar-se.

**19**:

Per dificultats de manteniment, sing-box 1.13.0 serà l’última versió compatible amb l’Android 5.0 i només ho serà amb una compilació independent per a versions antigues (amb el sufix `-legacy-android-5`).

Per als binaris independents, la versió mínima de l’Android ha passat a ser la 6.0, ja que el Termux requereix l’Android 7.0 o posterior.

**20**:

Aquesta actualització corregeix l’absència de l’extensió de farciment a les empremtes del Chrome 120 i posteriors.

També s’ha actualitzat la documentació amb un avís sobre les vulnerabilitats d’uTLS pel que fa a la identificació per empremta. Les limitacions fonamentals de la seva arquitectura fan desaconsellable l’ús d’uTLS per eludir la censura. Per evitar la identificació per empremta TLS, utilitza NaiveProxy.

#### 1.12.23

* Correccions i millores

#### 1.13.0-rc.5

* Admet `mipsle`, `mips64le`, `riscv64` i `loong64` a la sortida NaiveProxy

#### 1.12.22

* Correccions i millores

#### 1.13.0-rc.3

* Correccions i millores

#### 1.12.21

* Correccions i millores

#### 1.13.0-rc.2

* Correccions i millores

#### 1.12.20

* Correccions i millores

#### 1.13.0-rc.1

* Correccions i millores

#### 1.12.19

* Correccions i millores

#### 1.13.0-beta.8

* Afegeix una regla d’encaminament alternativa per a `auto_redirect` **1**
* Correccions i millores

**1**:

Afegeix una regla alternativa d’iproute2 que es comprova després de les regles predeterminades del sistema (32766 main i 32767 default). Si les taules del sistema no contenen cap ruta, el trànsit s’encamina a la taula de sing-box.

Pots personalitzar l’índex de la regla amb `auto_redirect_iproute2_fallback_rule_index` (32768 per defecte).

#### 1.12.18

* Afegeix una regla d’encaminament alternativa per a `auto_redirect` **1**
* Correccions i millores

**1**:

Afegeix una regla alternativa d’iproute2 que es comprova després de les regles predeterminades del sistema (32766 main i 32767 default). Si les taules del sistema no contenen cap ruta, el trànsit s’encamina a la taula de sing-box.

Pots personalitzar l’índex de la regla amb `auto_redirect_iproute2_fallback_rule_index` (32768 per defecte).

#### 1.13.0-beta.6

* Actualitza uTLS a v1.8.2 **1**
* Correccions i millores

**1**:

Aquesta actualització corregeix l’absència de l’extensió de farciment a les empremtes del Chrome 120 i posteriors.

També s’ha actualitzat la documentació amb un avís sobre les vulnerabilitats d’uTLS pel que fa a la identificació per empremta. Les limitacions fonamentals de la seva arquitectura fan desaconsellable l’ús d’uTLS per eludir la censura. Per evitar la identificació per empremta TLS, utilitza NaiveProxy.

#### 1.12.17

* Actualitza uTLS a v1.8.2 **1**
* Correccions i millores

**1**:

Aquesta actualització corregeix l’absència de l’extensió de farciment a les empremtes del Chrome 120 i posteriors.

També s’ha actualitzat la documentació amb un avís sobre les vulnerabilitats d’uTLS pel que fa a la identificació per empremta. Les limitacions fonamentals de la seva arquitectura fan desaconsellable l’ús d’uTLS per eludir la censura. Per evitar la identificació per empremta TLS, utilitza NaiveProxy.

#### 1.13.0-beta.5

* Correccions i millores

#### 1.12.16

* Correccions i millores

#### 1.13.0-beta.4

* Permet compartir configuracions mitjançant [QRS](https://github.com/qifi-dev/qrs) als clients d’Apple i Android
* A l’Android, permet evitar la detecció de la VPN mitjançant Xposed
* Actualitza quic-go a v0.59.0
* Correccions i millores

#### 1.13.0-beta.2

* Afegeix l’opció `bind_address_no_port` als camps de connexió **1**
* Correccions i millores

**1**:

Admet l’opció de sòcol del Linux `IP_BIND_ADDRESS_NO_PORT` quan es vincula explícitament una adreça d’origen.

Això permet reutilitzar el mateix port d’origen per a diverses connexions i millora l’escalabilitat quan el servidor intermediari gestiona moltes connexions simultànies.

Consulta [Camps de connexió](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Admet una interfície del sistema al punt final Tailscale **1**
* Correccions i millores

**1**:

Ara el punt final Tailscale pot crear una interfície TUN del sistema per gestionar el trànsit directament.

Consulta [Punt final Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Correccions i millores

#### 1.13.0-alpha.36

* Torna a la versió v0.57.1 de quic-go
* Correccions i millores

#### 1.13.0-alpha.35

* Admet la comprovació prèvia de coincidències amb `auto_redirect` **1**
* Correccions i millores

**1**:

Ara `auto_redirect` et permet decidir quines connexions no passen per sing-box segons les regles d’encaminament.

S’incorpora una nova acció de regla `bypass` per oferir aquesta funció. Si la regla coincideix durant la comprovació prèvia, la connexió s’estableix directament sense passar per sing-box.

Aquesta funció requereix el Linux amb `auto_redirect` activat.

Consulta [Comprovació prèvia de coincidències](/configuration/shared/pre-match/) i [Acció de regla](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Afegeix l’opció de certificats de Chrome Root Store **1**
* Afegeix opcions noves als proveïdors del repte DNS-01 d’ACME **2**
* Admet la consulta de l’estat de la Wi-Fi al Linux i al Windows **3**
* Actualitza naiveproxy a 143.0.7499.109
* Actualitza quic-go a v0.58.0
* Actualitza tailscale a v1.92.4
* Elimina la compatibilitat amb go1.23 **4**
* Retira la compatibilitat amb l’Android 5.0 **5**

**1**:

Afegeix `chrome` com a nova opció de magatzem de certificats a més de `mozilla`. Tots dos magatzems exclouen els certificats de les autoritats de certificació amb seu a la Xina.

Consulta [Certificat](/configuration/certificate/#store).

**2**:

Consulta [Repte DNS-01](/configuration/shared/dns01_challenge/).

**3**:

Ara sing-box pot supervisar l’estat de la Wi-Fi al Linux i al Windows per aplicar regles d’encaminament basades en `wifi_ssid` i `wifi_bssid`.

Consulta [Estat de la Wi-Fi](/configuration/shared/wifi-state/).

**4**:

A causa de dificultats de manteniment, sing-box 1.13.0 requereix com a mínim Go 1.24 per compilar-se.

**5**:

Per dificultats de manteniment, sing-box 1.13.0 serà l’última versió compatible amb l’Android 5.0 i només ho serà amb una compilació independent per a versions antigues (amb el sufix `-legacy-android-5`).

Per als binaris independents, la versió mínima de l’Android ha passat a ser la 6.0, ja que el Termux requereix l’Android 7.0 o posterior.

#### 1.12.14

* Correccions i millores

#### 1.13.0-alpha.33

* Correccions i millores

#### 1.13.0-alpha.32

* Elimina l’opció `certificate_public_key_sha256` de la sortida NaiveProxy **1**
* Correccions i millores

**1**:

Els certificats autosignats alteren significativament el comportament del trànsit. Això contradiu l’objectiu de NaiveProxy de resistir l’anàlisi del trànsit. Per aquest motiu i pel cost de manteniment, ja no té sentit mantenir la compatibilitat amb `certificate_public_key_sha256`, una opció pensada per simplificar l’ús de certificats autosignats.

#### 1.13.0-alpha.31

* Afegeix compatibilitat amb QUIC a la sortida NaiveProxy **1**
* Afegeix una opció de control de congestió de QUIC a NaiveProxy **2**
* Correccions i millores

**1**:

La sortida NaiveProxy ara admet QUIC.

Consulta [Sortida NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Ara l’entrada i la sortida NaiveProxy permeten configurar els algorismes de control de congestió de QUIC, inclosos BBR i BBRv2.

Consulta [Entrada NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) i [Sortida NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Afegeix compatibilitat amb ECH a la sortida NaiveProxy **1**
* Afegeix l’opció `tls.ech.query_server_name` **2**
* Corregeix la sortida NaiveProxy al Windows **3**
* Afegeix el servei OpenAI Codex Multiplexer **4**
* Correccions i millores

**1**:

Consulta [Sortida NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Consulta [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Ara cada versió per al Windows inclou `libcronet.dll`. Assegura’t que aquest fitxer es trobi al mateix directori que `sing-box.exe` o en un directori inclòs a `PATH`.

**4**:

Consulta [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Admet UDP sobre TCP a la sortida NaiveProxy **1**
* Correccions i millores

**1**:

Consulta [Sortida NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Afegeix la sortida NaiveProxy **1**
* Afegeix les opcions `disable_tcp_keep_alive`, `tcp_keep_alive` i `tcp_keep_alive_interval` als camps de connexió **2**
* Redueix de 10 a 5 minuts el període inicial predeterminat de manteniment de les connexions TCP
* Actualitza quic-go a v0.57.1
* Correccions i millores

**1**:

Només està disponible a les plataformes d’Apple, l’Android, el Windows i algunes arquitectures del Linux.

Consulta [Sortida NaiveProxy](/configuration/outbound/naive/).

**2**:

Consulta [Camps de connexió](/configuration/shared/dial/#tcp_keep_alive).

* __Malauradament, per motius aliens a la tecnologia, ara mateix no podem obtenir la notarització de la versió independent del client del macOS. Com que les extensions del sistema necessiten una signatura per funcionar, hem hagut de suspendre’n la publicació temporalment.__

__Tenim previst resoldre el problema de publicació a l’App Store i llançar un client d’escriptori independent nou. Fins aleshores, només hi haurà disponibles els clients del TestFlight, tret que formis part de l’Apple Developer Program i els compilis a partir del codi font.__

#### 1.12.13

* Corregeix l’entrada Naive
* Correccions i millores

__Malauradament, per motius aliens a la tecnologia, ara mateix no podem obtenir la notarització de la versió independent del client del macOS. Com que les extensions del sistema necessiten una signatura per funcionar, hem hagut de suspendre’n la publicació temporalment.__

__Tenim previst resoldre el problema de publicació a l’App Store i llançar un client d’escriptori independent nou. Fins aleshores, només hi haurà disponibles els clients del TestFlight, tret que formis part de l’Apple Developer Program i els compilis a partir del codi font.__

#### 1.12.12

* Correccions i millores

#### 1.13.0-alpha.26

* Actualitza quic-go a v0.55.0
* Corregeix una fuita de memòria a Hysteria2
* Correccions i millores

#### 1.12.11

* Correccions i millores

#### 1.13.0-alpha.24

* Afegeix el servei Claude Code Multiplexer **1**
* Correccions i millores

**1**:

El servei CCM (Claude Code Multiplexer) et permet accedir remotament a la subscripció local de Claude Code amb testimonis personalitzats sense haver d’autenticar-te amb OAuth als clients remots.

Consulta [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Corregeix la compatibilitat amb MPTCP **1**
* Correccions i millores

**1**:

Ara `auto_redirect` rebutja per defecte les connexions MPTCP per resoldre problemes de compatibilitat. Amb la nova opció `exclude_mptcp` pots fer que aquestes connexions no passin per sing-box.

Consulta [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Actualitza uTLS a v1.8.1 **1**
* Correccions i millores

**1**:

Aquesta actualització corregeix un problema crític que podia fer que es detectessin les empremtes simulades del Chrome. Consulta <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Actualitza uTLS a v1.8.1 **1**
* Correccions i millores

**1**:

Aquesta actualització corregeix un problema crític que podia fer que es detectessin les empremtes simulades del Chrome. Consulta <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Corregeix la manca de compatibilitat amb mTLS a les opcions del client **1**
* Correccions i millores

Consulta [TLS](/configuration/shared/tls/).

#### 1.12.9

* Correccions i millores

#### 1.13.0-alpha.16

* Afegeix les preferències de corbes, la fixació de claus públiques amb SHA256 i mTLS a les opcions TLS **1**
* Correccions i millores

Consulta [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Actualitza quic-go a v0.54.0
* Actualitza gVisor a v20250811
* Actualitza Tailscale a v1.86.5
* Correccions i millores

#### 1.12.8

* Correccions i millores

#### 1.13.0-alpha.11

* Correccions i millores

#### 1.12.5

* Correccions i millores

#### 1.13.0-alpha.10

* Millora la compatibilitat amb kTLS **1**
* Correccions i millores

**1**:

Ara kTLS és compatible amb implementacions TLS personalitzades diferents d’uTLS.

#### 1.12.4

* Correccions i millores

#### 1.12.3

* Correccions i millores

#### 1.12.2

* Correccions i millores

#### 1.12.1

* Correccions i millores

#### 1.12.0

* Reestructura els servidors DNS **1**
* Afegeix opcions de resolució de dominis**2**
* Admet la fragmentació de TLS i dels registres TLS a les opcions d’encaminament i del TLS de sortida **3**
* Afegeix opcions de certificats **4**
* Afegeix el punt final i el servidor DNS de Tailscale **5**
* Elimina la compatibilitat amb go1.22 **6**
* Afegeix el protocol AnyTLS **7**
* Migra a la implementació d’ECH de la biblioteca estàndard **8**
* Afegeix un detector d’NTP **9**
* Admet comodins a l’SNI de l’entrada ShadowTLS **10**
* Millora `auto_redirect` **11**
* Afegeix opcions de control als components d’escolta **12**
* Afegeix el servei DERP **13**
* Afegeix el servei i el servidor DNS de Resolved **14**
* Afegeix el servei de l’API SSM **15**
* Admet adreces de bucle local a TUN **16**
* Millora el rendiment de TUN a les plataformes d’Apple **17**
* Actualitza quic-go a v0.52.0
* Actualitza gVisor a 20250319.0
* Actualitza l’estat dels clients gràfics a les botigues d’apps **18**

**1**:

S’han reestructurat els servidors DNS per millorar-ne el rendiment i l’escalabilitat.

Consulta [Servidor DNS](/configuration/dns/server/).

Per fer la migració, consulta [Migració als nous formats de servidor DNS](/migration/#migració-als-nous-formats-de-servidor-dns-migrate-to-new-dns-server-formats).

La compatibilitat amb els formats antics s’eliminarà a sing-box 1.14.0.

**2**:

Les regles DNS antigues `outbound` queden obsoletes i es poden substituir per la nova opció `domain_resolver`.

Consulta [Camps de connexió](/configuration/shared/dial/#domain_resolver) i [Encaminament](/configuration/route/#default_domain_resolver).

Per fer la migració, consulta [Migració dels elements de regla DNS de sortida al resolutor de dominis](/migration/#migració-dels-elements-outbound-de-regles-dns-al-resolutor-de-dominis-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Consulta [Acció d’encaminament](/configuration/route/rule_action/#tls_fragment) i [TLS](/configuration/shared/tls/).

**4**:

Les noves opcions de certificats permeten gestionar la llista predeterminada de certificats X509 d’autoritats de certificació de confiança.

S’ha corregit un problema que impedia que Go llegís correctament els certificats de confiança de l’Android a la llista de certificats del sistema.

També pots utilitzar la llista d’inclusió de Mozilla o afegir certificats de confiança manualment.

Consulta [Certificat](/configuration/certificate/).

**5**:

Consulta [Tailscale](/configuration/endpoint/tailscale/).

**6**:

A causa de dificultats de manteniment, sing-box 1.12.0 requereix com a mínim Go 1.23 per compilar-se.

Per als usuaris del Windows 7, els binaris per a versions antigues es continuen compilant amb Go 1.23 i pedaços de [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

El nou protocol AnyTLS afirma reduir els trets distintius del trànsit dels servidors intermediaris TLS i incorpora un nou esquema de multiplexació.

Consulta [Entrada AnyTLS](/configuration/inbound/anytls/) i [Sortida AnyTLS](/configuration/outbound/anytls/).

**8**:

Consulta [TLS](/configuration/shared/tls).

L’etiqueta de compilació `with_ech` ja no cal i s’ha eliminat.

**9**:

Consulta [Detecció de protocols](/configuration/route/sniff/).

**10**:

Consulta [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Ara `auto_redirect` resol els problemes de compatibilitat entre TUN i les xarxes de pont de Docker. Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Ara pots definir `bind_interface`, `routing_mark` i `reuse_addr` als camps d’escolta.

Consulta [Camps d’escolta](/configuration/shared/listen/).

**13**:

El servei DERP és un servidor DERP de Tailscale semblant a [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consulta [Servei DERP](/configuration/service/derp/).

**14**:

El servei Resolved simula el servei D-Bus de systemd-resolved per rebre la configuració DNS d’altres programes (com ara NetworkManager) i oferir resolució DNS.

Consulta [Servei Resolved](/configuration/service/resolved/) i [Servidor DNS Resolved](/configuration/dns/server/resolved/).

**15**:

El servei de l’API SSM és un servidor d’API REST per gestionar servidors Shadowsocks.

Consulta [Servei de l’API SSM](/configuration/service/ssm-api/).

**16**:

Ara TUN implementa StosVPN de SideStore.

Consulta [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Hem millorat considerablement el rendiment de l’entrada TUN a les plataformes d’Apple, sobretot amb la pila gVisor.

Les dades següents s’han obtingut amb [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) en un MacBook Pro amb xip M4.

| Versió | Pila | MTU | Pujada | Baixada |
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

Continuem tenint problemes per actualitzar les apps de sing-box a l’App Store i a la Play Store. Les considerem irrecuperables fins que les tornem a escriure i les enviem de nou a revisió. Per tant, després d’aquesta versió, només repetirem l’avís si hi ha novetats.

### 1.11.15

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.32

* Millora el rendiment de TUN a les plataformes d’Apple **1**
* Correccions i millores

**1**:

Hem millorat considerablement el rendiment de l’entrada TUN a les plataformes d’Apple, sobretot amb la pila gVisor.

### 1.11.14

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.24

* Permet activar `tls_fragment` i `tls_record_fragment` alhora **1**
* Afegeix també opcions de fragmentació a la configuració del client TLS **2**
* Correccions i millores

**1**:

Només per a la depuració. Es recomana desactivar aquesta opció si funciona la fragmentació de registres.

Consulta [Acció d’encaminament](/configuration/route/rule_action/#tls_fragment).

**2**:

Consulta [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Admet adreces de bucle local a TUN **1**
* Admet la memòria cau a ssm-api **2**
* Correccions i millores

**1**:

Ara TUN implementa StosVPN de SideStore.

Consulta [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Consulta [Servei de l’API SSM](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Corregeix l’absència de l’opció `home` al servei DERP **1**
* Correccions i millores

**1**:

Ara pots triar què mostra la pàgina d’inici de DERP, igual que amb l’indicador `-home` de derper.

Consulta [DERP](/configuration/service/derp/#home).

### 1.11.13

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.17

* Actualitza quic-go a v0.52.0
* Correccions i millores

#### 1.12.0-beta.15

* Afegeix el servei DERP **1**
* Afegeix el servei i el servidor DNS de Resolved **2**
* Afegeix el servei de l’API SSM **3**
* Correccions i millores

**1**:

El servei DERP és un servidor DERP de Tailscale semblant a [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consulta [Servei DERP](/configuration/service/derp/).

**2**:

El servei Resolved simula el servei D-Bus de systemd-resolved per rebre la configuració DNS d’altres programes (com ara NetworkManager) i oferir resolució DNS.

Consulta [Servei Resolved](/configuration/service/resolved/) i [Servidor DNS Resolved](/configuration/dns/server/resolved/).

**3**:

El servei de l’API SSM és un servidor d’API REST per gestionar servidors Shadowsocks.

Consulta [Servei de l’API SSM](/configuration/service/ssm-api/).

### 1.11.11

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.13

* Afegeix opcions d’encaminament per a la fragmentació de registres TLS **1**
* Afegeix l’opció `accept_routes` que faltava a Tailscale **2**
* Correccions i millores

**1**:

Consulta [Acció d’encaminament](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Consulta [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Afegeix opcions de control als components d’escolta **1**
* Correccions i millores

**1**:

Ara pots definir `bind_interface`, `routing_mark` i `reuse_addr` als camps d’escolta.

Consulta [Camps d’escolta](/configuration/shared/listen/).

### 1.11.10

* La sortida `block` deixa de considerar-se obsoleta **1**
* Correccions i millores

**1**:

Com que encara no hi ha cap alternativa a la sortida `block` als selectors, hem decidit deixar de considerar obsoleta la sortida `block` fins que n’hi hagi una.

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.9

* Actualitza quic-go a v0.51.0
* Correccions i millores

### 1.11.9

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.5

* Correccions i millores

### 1.11.8

* Millora `auto_redirect` **1**
* Correccions i millores

**1**:

Ara `auto_redirect` resol els problemes de compatibilitat entre TUN i les xarxes de pont de Docker. Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.3

* Correccions i millores

### 1.11.7

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-beta.1

* Correccions i millores

**1**:

Ara `auto_redirect` resol els problemes de compatibilitat entre TUN i les xarxes de pont de Docker. Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-alpha.19

* Actualitza gVisor a 20250319.0
* Correccions i millores

#### 1.12.0-alpha.18

* Admet comodins a l’SNI de l’entrada ShadowTLS **1**
* Correccions i millores

**1**:

Consulta [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Afegeix un detector d’NTP **1**
* Correccions i millores

**1**:

Consulta [Detecció de protocols](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Actualitza el comportament de `domain_resolver` **1**
* Correccions i millores

**1**:

Si només hi ha un servidor DNS configurat, ara és opcional definir `route.default_domain_resolver` o `outbound.domain_resolver`.

Consulta [Camps de connexió](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Correccions i millores

_De moment no podem actualitzar les apps de sing-box a l’App Store perquè durant la revisió es va determinar per error que havíem infringit les normes. Això no afecta els usuaris del TestFlight._

#### 1.12.0-alpha.13

* Converteix el servidor DNS `predefined` en una acció de regla DNS **1**
* Correccions i millores

**1**:

Consulta [Acció de regla DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Correccions i millores

#### 1.12.0-alpha.11

* Correccions i millores

#### 1.12.0-alpha.10

* Afegeix el protocol AnyTLS **1**
* Millora l’acció d’encaminament `resolve` **2**
* Migra a la implementació d’ECH de la biblioteca estàndard **3**
* Correccions i millores

**1**:

El nou protocol AnyTLS afirma reduir els trets distintius del trànsit dels servidors intermediaris TLS i incorpora un nou esquema de multiplexació.

Consulta [Entrada AnyTLS](/configuration/inbound/anytls/) i [Sortida AnyTLS](/configuration/outbound/anytls/).

**2**:

L’acció d’encaminament `resolve` ara accepta `disable_cache` i altres opcions, com les accions d’encaminament DNS. Consulta [Acció d’encaminament](/configuration/route/rule_action).

**3**:

Consulta [TLS](/configuration/shared/tls).

L’etiqueta de compilació `with_ech` ja no cal i s’ha eliminat.

#### 1.12.0-alpha.7

* Afegeix el servidor DNS de Tailscale **1**
* Correccions i millores

**1**:

Consulta [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Afegeix el punt final Tailscale **1**
* Elimina la compatibilitat amb go1.22 **2**
* Correccions i millores

**1**:

Consulta [Tailscale](/configuration/endpoint/tailscale/).

**2**:

A causa de dificultats de manteniment, sing-box 1.12.0 requereix com a mínim Go 1.23 per compilar-se.

Per als usuaris del Windows 7, els binaris per a versions antigues es continuen compilant amb Go 1.23 i pedaços de [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Correccions i millores

_Aquesta versió substitueix la 1.11.2 perquè un error en el procés d’integració contínua va provocar que es publiquessin binaris incorrectes._

#### 1.12.0-alpha.5

* Correccions i millores

### 1.11.1

* Correccions i millores

#### 1.12.0-alpha.2

* Actualitza quic-go a v0.49.0
* Correccions i millores

#### 1.12.0-alpha.1

* Reestructura els servidors DNS **1**
* Afegeix opcions de resolució de dominis**2**
* Afegeix opcions d’encaminament per a la fragmentació TLS **3**
* Afegeix opcions de certificats **4**

**1**:

S’han reestructurat els servidors DNS per millorar-ne el rendiment i l’escalabilitat.

Consulta [Servidor DNS](/configuration/dns/server/).

Per fer la migració, consulta [Migració als nous formats de servidor DNS](/migration/#migració-als-nous-formats-de-servidor-dns-migrate-to-new-dns-server-formats).

La compatibilitat amb els formats antics s’eliminarà a sing-box 1.14.0.

**2**:

Les regles DNS antigues `outbound` queden obsoletes i es poden substituir per la nova opció `domain_resolver`.

Consulta [Camps de connexió](/configuration/shared/dial/#domain_resolver) i [Encaminament](/configuration/route/#default_domain_resolver).

Per fer la migració, consulta [Migració dels elements de regla DNS de sortida al resolutor de dominis](/migration/#migració-dels-elements-outbound-de-regles-dns-al-resolutor-de-dominis-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Les noves opcions d’encaminament de fragmentació TLS permeten fragmentar la negociació TLS per eludir tallafocs.

Aquesta funció està pensada per eludir tallafocs senzills basats en la **coincidència de paquets en text net** i no s’hauria de fer servir per eludir la censura real.

Com que no s’ha dissenyat per optimitzar el rendiment, només s’hauria d’aplicar als noms de servidor que se sap que estan blocats, no a totes les connexions.

Consulta [Acció d’encaminament](/configuration/route/rule_action/#tls_fragment).

**4**:

Les noves opcions de certificats permeten gestionar la llista predeterminada de certificats X509 d’autoritats de certificació de confiança.

S’ha corregit un problema que impedia que Go llegís correctament els certificats de confiança de l’Android a la llista de certificats del sistema.

També pots utilitzar la llista d’inclusió de Mozilla o afegir certificats de confiança manualment.

Consulta [Certificat](/configuration/certificate/).

### 1.11.0

Canvis importants des de la versió 1.10

* Presentem les accions de regla **1**
* Millora la compatibilitat de TUN **3**
* Integra les opcions d’encaminament a les accions d’encaminament **4**
* Afegeix els elements de regla `network_type`, `network_is_expensive` i `network_is_constrainted` **5**
* Permet establir connexions per diverses xarxes **6**
* Afegeix l’opció DNS `cache_capacity` **7**
* Afegeix les opcions d’encaminament `override_address` i `override_port` **8**
* Converteix la sortida WireGuard en un punt final **9**
* Admet GSO per a UDP a WireGuard
* Fa que GSO s’adapti automàticament **10**
* Afegeix una opció d’encaminament per al temps d’espera d’UDP **11**
* Afegeix més opcions d’emmascarament a Hysteria2 **12**
* Afegeix l’ordre `rule-set merge`
* Admet el salt de ports a Hysteria2 **13**
* Actualitza el comportament de `ignore_client_bandwidth` a Hysteria2 **14**

**1**:

Les noves accions de regla substitueixen els antics camps d’entrada i els camps de sortida especials i es poden utilitzar per a la comprovació prèvia de coincidències **2**.

Consulta [Regla](/configuration/route/rule/), [Acció de regla](/configuration/route/rule_action/), [Regla DNS](/configuration/dns/rule/) i [Acció de regla DNS](/configuration/dns/rule_action/).

Per fer la migració, consulta [Migració de les sortides especials antigues a accions de regla](/migration/#migració-de-les-sortides-especials-antigues-a-accions-de-regles-migrate-legacy-special-outbounds-to-rule-actions), [Migració dels camps d’entrada antics a accions de regla](/migration/#migració-dels-camps-dentrada-antics-a-accions-de-regles-migrate-legacy-inbound-fields-to-rule-actions) i [Migració de les opcions d’encaminament DNS antigues a accions de regla](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

És semblant a la comprovació prèvia de coincidències de Surge.

En concret, per millorar la compatibilitat de TUN, les noves accions de regla permeten rebutjar connexions abans d’establir-les amb un TCP RST (per a connexions TCP) o un missatge ICMP de port inaccessible (per a paquets UDP).

Consulta [Acció de regla](/configuration/route/rule_action/).

**3**:

Amb la pila `gvisor` de TUN activada, encara que la petició superi l’encaminament, si falla l’establiment de la connexió de sortida tampoc no cal establir la connexió d’entrada i es respon amb un TCP RST.

**4**:

Les opcions d’encaminament de les accions d’encaminament DNS deixen de considerar-se obsoletes. Consulta [Acció d’encaminament DNS](/configuration/dns/rule_action/).

A més, ara també es poden configurar `udp_disable_domain_unmapping` i `udp_connect` a l’acció d’encaminament. Consulta [Acció d’encaminament](/configuration/route/rule_action/).

**5**:

Als clients gràfics, els nous elements de regla d’encaminament permeten comprovar el tipus de xarxa (Wi-Fi, mòbil, etc.), si la xarxa té un cost elevat i si el mode de dades reduïdes està activat.

Consulta [Regla d’encaminament](/configuration/route/rule/), [Regla d’encaminament DNS](/configuration/dns/rule/) i [Regla sense capçalera](/configuration/rule-set/headless-rule/).

**6**:

És semblant a l’estratègia de Surge.

Les noves opcions permeten connectar-se per diverses interfícies de xarxa, donar preferència a un tipus d’interfície o utilitzar-lo en exclusiva i fixar un temps d’espera abans de recórrer a altres interfícies.

Consulta [Camps de connexió](/configuration/shared/dial/#network_strategy), [Acció de regla](/configuration/route/rule_action/#network_strategy) i [Encaminament](/configuration/route/#default_network_strategy).

**7**:

Consulta [DNS](/configuration/dns/#cache_capacity).

**8**:

Consulta [Acció de regla](/configuration/route/rule_action/#override_address) i [Migració dels camps de substitució de destinació a les opcions d’encaminament](/migration/#migració-dels-camps-de-substitució-de-destinació-a-opcions-dencaminament-migrate-destination-override-fields-to-route-options).

**9**:

El nou punt final WireGuard combina les funcions d’entrada i de sortida. La sortida antiga s’eliminarà a sing-box 1.13.0.

Consulta [Punt final](/configuration/endpoint/), [Punt final WireGuard](/configuration/endpoint/wireguard/) i [Migració dels camps de la sortida WireGuard a les opcions d’encaminament](/migration/#migració-de-la-sortida-wireguard-a-punt-final-migrate-wireguard-outbound-to-endpoint).

**10**:

A la sortida i al punt final WireGuard, GSO s’activarà automàticament quan estigui disponible. Consulta [Sortida WireGuard](/configuration/outbound/wireguard/#gso).

S’ha eliminat GSO de TUN. Consulta [Funcions obsoletes](/deprecated/#opció-gso-a-tun-gso-option-in-tun).

**11**:

Consulta [Acció de regla](/configuration/route/rule_action/#udp_timeout).

**12**:

Consulta [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Consulta [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Quan es defineixen `up_mbps` i `down_mbps`, l’opció `ignore_client_bandwidth` passa a impedir que els clients facin servir el control de congestió BBR.

### 1.10.7

* Correccions i millores

#### 1.11.0-beta.20

* Actualitza el comportament de `ignore_client_bandwidth` a Hysteria2 **1**
* Correccions i millores

**1**:

Quan es defineixen `up_mbps` i `down_mbps`, l’opció `ignore_client_bandwidth` passa a impedir que els clients facin servir el control de congestió BBR.

Consulta [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Admet el salt de ports a Hysteria2 **1**
* Correccions i millores

**1**:

Consulta [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Permet afegir conjunts d’adreces d’encaminament o d’exclusió a les rutes **1**
* Correccions i millores

**1**:

Si `auto_redirect` no està activat, afegeix `route[_exclude]_address_set` directament a les rutes de TUN (equivalent a `route[_exclude]_address`).

Tingues en compte que **no funciona al client gràfic de l’Android** perquè el VpnService de l’Android no pot gestionar un nombre elevat de rutes (DeadSystemException). Funciona correctament a tots els clients de línia d’ordres i a les plataformes d’Apple.

Consulta [route_address_set](/configuration/inbound/tun/#route_address_set) i [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Afegeix l’ordre `rule-set merge`
* Correccions i millores

#### 1.11.0-beta.3

* Afegeix més opcions d’emmascarament a Hysteria2 **1**
* Correccions i millores

**1**:

Consulta [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Actualitza quic-go a v0.48.2
* Correccions i millores

#### 1.11.0-alpha.22

* Afegeix una opció d’encaminament per al temps d’espera d’UDP **1**
* Correccions i millores

**1**:

Consulta [Acció de regla](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Admet GSO per a UDP a WireGuard
* Fa que GSO s’adapti automàticament **1**

**1**:

A la sortida i al punt final WireGuard, GSO s’activarà automàticament quan estigui disponible. Consulta [Sortida WireGuard](/configuration/outbound/wireguard/#gso).

S’ha eliminat GSO de TUN. Consulta [Funcions obsoletes](/deprecated/#opció-gso-a-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Converteix la sortida WireGuard en un punt final **1**
* Correccions i millores

**1**:

El nou punt final WireGuard combina les funcions d’entrada i de sortida. La sortida antiga s’eliminarà a sing-box 1.13.0.

Consulta [Punt final](/configuration/endpoint/), [Punt final WireGuard](/configuration/endpoint/wireguard/) i [Migració dels camps de la sortida WireGuard a les opcions d’encaminament](/migration/#migració-de-la-sortida-wireguard-a-punt-final-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Afegeix avisos d’obsolescència
* Corregeix la intermediació de connexions WebSocket a les entrades HTTP i mixed
* Correccions i millores

#### 1.11.0-alpha.18

* Correccions i millores

#### 1.11.0-alpha.16

* Afegeix l’opció DNS `cache_capacity` **1**
* Afegeix les opcions d’encaminament `override_address` i `override_port` **2**
* Correccions i millores

**1**:

Consulta [DNS](/configuration/dns/#cache_capacity).

**2**:

Consulta [Acció de regla](/configuration/route/rule_action/#override_address) i [Migració dels camps de substitució de destinació a les opcions d’encaminament](/migration/#migració-dels-camps-de-substitució-de-destinació-a-opcions-dencaminament-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Millora l’establiment de connexions per diverses xarxes **1**
* Correccions i millores

**1**:

Les noves opcions permeten configurar l’estratègia de xarxa amb flexibilitat.

Consulta [Camps de connexió](/configuration/shared/dial/#network_strategy), [Acció de regla](/configuration/route/rule_action/#network_strategy) i [Encaminament](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Permet establir connexions per diverses xarxes **1**
* Correccions i millores

**1**:

És semblant a l’estratègia de Surge.

Les noves opcions permeten connectar-se per diverses interfícies de xarxa, donar preferència a un tipus d’interfície o utilitzar-lo en exclusiva i fixar un temps d’espera abans de recórrer a altres interfícies.

Consulta [Camps de connexió](/configuration/shared/dial/#network_strategy), [Acció de regla](/configuration/route/rule_action/#network_strategy) i [Encaminament](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Correccions i millores

#### 1.11.0-alpha.12

* Integra les opcions d’encaminament a les accions d’encaminament **1**
* Afegeix els elements de regla `network_type`, `network_is_expensive` i `network_is_constrainted` **2**
* Correccions i millores

**1**:

Les opcions d’encaminament de les accions d’encaminament DNS deixen de considerar-se obsoletes. Consulta [Acció d’encaminament DNS](/configuration/dns/rule_action/).

A més, ara també es poden configurar `udp_disable_domain_unmapping` i `udp_connect` a l’acció d’encaminament. Consulta [Acció d’encaminament](/configuration/route/rule_action/).

**2**:

Als clients gràfics, els nous elements de regla d’encaminament permeten comprovar el tipus de xarxa (Wi-Fi, mòbil, etc.), si la xarxa té un cost elevat i si el mode de dades reduïdes està activat.

Consulta [Regla d’encaminament](/configuration/route/rule/), [Regla d’encaminament DNS](/configuration/dns/rule/) i [Regla sense capçalera](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Millora la compatibilitat de TUN **1**
* Correccions i millores

**1**:

Amb la pila `gvisor` de TUN activada, encara que la petició superi l’encaminament, si falla l’establiment de la connexió de sortida tampoc no cal establir la connexió d’entrada i es respon amb un TCP RST.

#### 1.11.0-alpha.7

* Presentem les accions de regla **1**

**1**:

Les noves accions de regla substitueixen els antics camps d’entrada i els camps de sortida especials i es poden utilitzar per a la comprovació prèvia de coincidències **2**.

Consulta [Regla](/configuration/route/rule/), [Acció de regla](/configuration/route/rule_action/), [Regla DNS](/configuration/dns/rule/) i [Acció de regla DNS](/configuration/dns/rule_action/).

Per fer la migració, consulta [Migració de les sortides especials antigues a accions de regla](/migration/#migració-de-les-sortides-especials-antigues-a-accions-de-regles-migrate-legacy-special-outbounds-to-rule-actions), [Migració dels camps d’entrada antics a accions de regla](/migration/#migració-dels-camps-dentrada-antics-a-accions-de-regles-migrate-legacy-inbound-fields-to-rule-actions) i [Migració de les opcions d’encaminament DNS antigues a accions de regla](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

És semblant a la comprovació prèvia de coincidències de Surge.

En concret, per millorar la compatibilitat de TUN, les noves accions de regla permeten rebutjar connexions abans d’establir-les amb un TCP RST (per a connexions TCP) o un missatge ICMP de port inaccessible (per a paquets UDP).

Consulta [Acció de regla](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Actualitza quic-go a v0.48.1
* Configura correctament la passarel·la de TUN
* Correccions i millores

#### 1.11.0-alpha.2

* Afegeix avisos quan s’utilitzen funcions obsoletes
* Correccions i millores

#### 1.11.0-alpha.1

* Actualitza quic-go a v0.48.0
* Correccions i millores

### 1.10.1

* Correccions i millores

### 1.10.0

Canvis importants des de la versió 1.9

* Presentem la redirecció automàtica **1**
* Afegeix compatibilitat amb AdGuard DNS Filter **2**
* Unifica els camps d’adreça de TUN **3**
* Afegeix opcions de personalització per a `auto-route` i `auto-redirect` **4**
* Retira la compatibilitat amb go1.18 i go1.19 **5**
* Admet comes finals a la configuració JSON
* Millora els detectors de protocols **6**
* Afegeix el nou tipus de conjunt de regles `inline` **7**
* Afegeix opcions de control d’accés a l’API de Clash **8**
* Afegeix l’element de regla de filtre d’adreces DNS `rule_set_ip_cidr_accept_empty` **9**
* Admet la recàrrega automàtica dels conjunts de regles locals
* Actualitza l’ús de fsnotify **10**
* Admet adreces IP a l’ordre `rule-set match`
* Afegeix l’ordre `rule-set decompile`
* Afegeix l’element de regla `process_path_regex`
* Actualitza uTLS a v1.6.7 **11**
* Optimitza l’ús de memòria dels conjunts de regles **12**

**1**:

La nova funció de redirecció automàtica permet que TUN configuri automàticament la redirecció de connexions per millorar el rendiment del servidor intermediari.

Amb la redirecció automàtica activada, les noves opcions de conjunts d’adreces d’encaminament permetran configurar automàticament al tallafoc les regles CIDR d’IP de destinació d’un conjunt de regles concret.

Segons com ho configuris, el trànsit cap a les destinacions indicades o cap a la resta evitarà les rutes de sing-box per millorar el rendiment (per exemple, per conservar l’acceleració per maquinari del trànsit directe a l’encaminador).

Consulta [TUN](/configuration/inbound/tun).

**2**:

La nova funció permet utilitzar llistes d’AdGuard DNS Filter a sing-box sense AdGuard Home.

Consulta [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Consulta [Migració](/migration/#els-camps-dadreça-tun-shan-fusionat-tun-address-fields-are-merged).

**4**:

Consulta [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) i [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

A causa de dificultats de manteniment, sing-box 1.10.0 requereix com a mínim Go 1.20 per compilar-se.

**6**:

S’han afegit detectors de BitTorrent, DTLS, RDP i SSH.

Ara el detector de QUIC pot extreure correctament el nom del servidor de les peticions de Chromium i identificar clients QUIC habituals com Chromium, Safari, Firefox i quic-go (inclòs uquic quan es fa passar pel Chrome).

**7**:

El nou tipus inline de [conjunt de regles](/configuration/rule-set/), que també passa a ser el predeterminat, permet escriure directament regles sense capçalera sense haver de crear un fitxer de conjunt de regles.

**8**:

Amb les noves opcions de control d’accés pots permetre que els taulers de Clash accedeixin a l’API de Clash a la xarxa local i limitar manualment els llocs web que hi tenen accés, sense haver-lo de concedir a tothom.

Consulta [API de Clash](/configuration/experimental/clash-api/).

**9**:

Consulta [Regla DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

Ara sing-box utilitza fsnotify correctament i manté la supervisió si s’elimina el fitxer de destinació o es torna a crear mitjançant un canvi de nom (per exemple, amb `mv`).

Això afecta totes les opcions de camí que admeten la recàrrega, incloses `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` i `rule_set.path`.

**11**:

S’han eliminat algunes empremtes antigues del Chrome i s’utilitzarà chrome en lloc seu. Consulta [utls](/configuration/shared/tls#utls).

**12**:

Consulta [Format d’origen](/configuration/rule-set/source-format/#version).

### 1.9.7

* Correccions i millores

#### 1.10.0-beta.11

* Actualitza uTLS a v1.6.7 **1**

**1**:

S’han eliminat algunes empremtes antigues del Chrome i s’utilitzarà chrome en lloc seu. Consulta [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Afegeix l’element de regla `process_path_regex`
* Correccions i millores

_Ara les versions independents de sing-box per al macOS (>=1.9.5/<1.10.0-beta.11) fallen sense mostrar cap error. Per iniciar-les, cal concedir manualment el permís **Accés total al disc** a l’extensió del sistema. Probablement es deu a un canvi en la política de seguretat d’Apple. En versions futures en donarem avís als usuaris._

### 1.9.6

* Correccions i millores

### 1.9.5

* Actualitza quic-go a v0.47.0
* Corregeix un problema que impedia al connector directe resoldre dominis
* Corregeix la manca d’un error en recuperar una memòria cau DNS buida
* Corregeix la compilació amb go1.23
* Corregeix el detector de fluxos
* Corregeix una redirecció incorrecta a clash-api
* Corregeix una fuita de canals d’esdeveniments de WireGuard
* Corregeix la pèrdua dels terminis de lectura en connexions en memòria cau
* Evita que al Windows se seleccioni una interfície desconnectada com a predeterminada
* Actualitza els identificadors de paquet dels clients per a plataformes d’Apple **1**

**1**:

Consulta [Migració](/migration/#actualitzacions-dels-bundle-identifier-als-clients-per-a-plataformes-dapple-bundle-identifier-updates-in-apple-platform-clients).

Continuem treballant perquè totes les apps de sing-box tornin a l’App Store. Esperem aconseguir-ho en una setmana (l’SFI ja està disponible a l’App Store i la resta, al TestFlight).

#### 1.10.0-beta.8

* Correccions i millores

_Amb l’ajuda d’un internauta, estem treballant perquè les apps de sing-box tornin a l’App Store. Esperem aconseguir-ho en un mes (ja estan disponibles al TestFlight)._

#### 1.10.0-beta.7

* Actualitza quic-go a v0.47.0
* Correccions i millores

#### 1.10.0-beta.6

* Afegeix un detector d’RDP
* Correccions i millores

#### 1.10.0-beta.5

* Admet PNA a l’[API de Clash](/configuration/experimental/clash-api/)
* Correccions i millores

#### 1.10.0-beta.3

* Afegeix un detector d’SSH
* Correccions i millores

#### 1.10.0-beta.2

* Compila amb go1.23
* Correccions i millores

### 1.9.4

* Actualitza quic-go a v0.46.0
* Actualitza el control de congestió BBR d’Hysteria2
* Filtra ipv4hint i ipv6hint dels registres HTTPS segons l’estratègia de domini
* Corregeix un tancament inesperat a l’Android en utilitzar regles de procés
* Evita que les regles de filtre d’adreces acceptin consultes que no siguin d’IP
* Corregeix el servidor UDP de les entrades multiusuari Shadowsocks AEAD
* Corregeix els valors predeterminats de NextProtos al transport QUIC de V2Ray
* Corregeix el valor final predeterminat de les opcions de configuració d’intervals de ports
* Corregeix el restabliment dels transports de V2Ray
* Corregeix un pànic en generar conjunts de regles amb claus duplicades per a `domain_suffix`
* Corregeix una fuita de connexions UDP durant la detecció de protocols
* Correccions i millores

_Per problemes amb el nostre compte de desenvolupador d’Apple, temporalment no es poden baixar ni actualitzar les apps de sing-box per a plataformes d’Apple. Si la teva empresa o organització ens vol ajudar a tornar a l’App Store, [posa’t en contacte amb nosaltres](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Actualitza quic-go a v0.46.0
* Correccions i millores

#### 1.10.0-alpha.25

* Afegeix compatibilitat amb AdGuard DNS Filter **1**

**1**:

La nova funció permet utilitzar llistes d’AdGuard DNS Filter a sing-box sense AdGuard Home.

Consulta [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Admet Chromium al detector de QUIC
* Permet identificar el tipus de client al detector de QUIC **1**
* Correccions i millores

**1**:

Ara el detector de QUIC pot extreure correctament el nom del servidor de les peticions de Chromium i identificar clients QUIC habituals com Chromium, Safari, Firefox i quic-go (inclòs uquic quan es fa passar pel Chrome).

Consulta [Detecció de protocols](/configuration/route/sniff/) i [Regla d’encaminament](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimitza l’ús de memòria dels conjunts de regles **1**
* Correccions i millores

**1**:

Consulta [Format d’origen](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Afegeix un detector de DTLS
* Correccions i millores

#### 1.10.0-alpha.19

* Afegeix l’ordre `rule-set decompile`
* Admet adreces IP a l’ordre `rule-set match`
* Correccions i millores

#### 1.10.0-alpha.18

* Afegeix el nou tipus de conjunt de regles `inline` **1**
* Admet la recàrrega automàtica dels conjunts de regles locals
* Actualitza l’ús de fsnotify **2**
* Correccions i millores

**1**:

El nou tipus inline de [conjunt de regles](/configuration/rule-set/), que també passa a ser el predeterminat, permet escriure directament regles sense capçalera sense haver de crear un fitxer de conjunt de regles.

**2**:

Ara sing-box utilitza fsnotify correctament i manté la supervisió si s’elimina el fitxer de destinació o es torna a crear mitjançant un canvi de nom (per exemple, amb `mv`).

Això afecta totes les opcions de camí que admeten la recàrrega, incloses `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` i `rule_set.path`.

#### 1.10.0-alpha.17

* Alguns canvis caòtics **1**
* Canvia el nom dels elements de regla `rule_set_ipcidr_match_source` **2**
* Afegeix l’element de regla de filtre d’adreces DNS `rule_set_ip_cidr_accept_empty` **3**
* Actualitza quic-go a v0.45.1
* Correccions i millores

**1**:

És possible que alguna cosa no funcioni. Comunica’ns qualsevol problema que trobis en aquesta versió.

**2**:

Els elements `rule_set_ipcidr_match_source` de les regles d’encaminament i DNS passen a anomenar-se `rule_set_ip_cidr_match_source`. El nom antic s’eliminarà a sing-box 1.11.0.

**3**:

Consulta [Regla DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Afegeix opcions de personalització per a `auto-route` i `auto-redirect` **1**
* Correccions i millores

**1**:

Consulta [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) i [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Unifica els camps d’adreça de TUN **1**
* Admet conjunts d’adreces d’encaminament a la redirecció automàtica **2**

**1**:

Consulta [Migració](/migration/#els-camps-dadreça-tun-shan-fusionat-tun-address-fields-are-merged).

**2**:

La nova funció permetrà configurar automàticament al tallafoc les regles CIDR d’IP de destinació dels conjunts de regles indicats.

Segons com ho configuris, el trànsit cap a les destinacions indicades o cap a la resta evitarà les rutes de sing-box per millorar el rendiment (per exemple, per conservar l’acceleració per maquinari del trànsit directe a l’encaminador).

Consulta [route_address_set](/configuration/inbound/tun/#route_address_set) i [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Corregeix la configuració incorrecta de la cadena forward de nftables en la redirecció automàtica
* Correccions i millores

### 1.9.3

* Correccions i millores

#### 1.10.0-alpha.10

* Correccions i millores

### 1.9.2

* Correccions i millores

#### 1.10.0-alpha.8

* Retira la compatibilitat amb go1.18 i go1.19 **1**
* Actualitza quic-go a v0.45.0
* Actualitza el control de congestió BBR d’Hysteria2
* Correccions i millores

**1**:

A causa de dificultats de manteniment, sing-box 1.10.0 requereix com a mínim Go 1.20 per compilar-se.

### 1.9.1

* Correccions i millores

#### 1.10.0-alpha.7

* Correccions i millores

#### 1.10.0-alpha.5

* Millora la redirecció automàtica **1**

**1**:

S’ha afegit compatibilitat amb nftables i la intercepció de DNS.

Les entrades TUN amb `auto_route` i `auto_redirect` ara funcionen com s’esperava als encaminadors **sense cap intervenció**.

#### 1.10.0-alpha.4

* Corregeix la redirecció automàtica **1**
* Millora l’encaminament automàtic al Linux **2**

**1**:

Les entrades TUN amb `auto_route` i `auto_redirect` ara funcionen com s’esperava als encaminadors.

**2**:

Les entrades TUN amb `auto_route` i `strict_route` ara funcionen com s’esperava als encaminadors i servidors, però cal actualitzar la manera d’utilitzar [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Trasllada la redirecció automàtica a TUN **1**
* Correccions i millores

**1**:

S’ha afegit compatibilitat amb el Linux.

Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Admet comes finals a la configuració JSON
* Afegeix una redirecció automàtica senzilla a l’Android **1**
* Afegeix un detector de BitTorrent **2**

**1**:

Permet utilitzar l’entrada redirect al client de sing-box per a l’Android i configura automàticament la redirecció TCP d’IPv4 mitjançant su.

Això pot alleujar els símptomes d’algunes persones amb TOC convençudes que la redirecció permet estalviar energia en comparació amb el servidor intermediari HTTP del sistema.

Consulta [Redirecció](/configuration/inbound/redirect/).

**2**:

Consulta [Detecció de protocols](/configuration/route/sniff/).

### 1.9.0

* Correccions i millores

Canvis importants des de la versió 1.8

* Actualitza el comportament de `domain_suffix` **1**
* Actualitza el format de `process_path` al Windows **2**
* Afegeix elements de regla DNS per filtrar adreces **3**
* Admet les opcions DNS `client-subnet` **4**
* Permet desar a la memòria cau les respostes DNS rebutjades **5**
* Afegeix les opcions `bypass_domain` i `search_domain` del servidor intermediari HTTP de la plataforma **6**
* Corregeix l’absència de l’element `rule_set_ipcidr_match_source` a les regles DNS **7**
* Gestiona els esdeveniments d’alimentació del Windows
* Desactiva sempre la memòria cau del transport DNS fake-ip si `dns.independent_cache` està desactivat
* Millora el truncament de respostes DNS
* Actualitza el protocol Hysteria
* Actualitza quic-go a v0.43.1
* Actualitza gVisor a 20240422.0
* Mitiga els atacs TunnelVision **8**

**1**:

Consulta [Migració](/migration/#actualització-del-comportament-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Consulta [Migració](/migration/#actualització-del-format-de-process_path-al-windows-process_path-format-update-on-windows).

**3**:

La nova funció DNS permet evitar amb més precisió que el trànsit cap als llocs web xinesos passi pel servidor intermediari mitjançant **fuites de DNS**. Si fas servir aquest mètode, no utilitzis DNS local sense xifrar.

Consulta [Camps antics de filtre d’adreces](/configuration/dns/rule#camps-antics-de-filtre-dadreces-legacy-address-filter-fields).

S’ha actualitzat l’[exemple de client](/manual/proxy/client#ús-de-derivació-de-trànsit-per-a-usuaris-xinesos-traffic-bypass-usage-for-chinese-users).

**4**:

Consulta [DNS](/configuration/dns), [Servidor DNS](/configuration/dns/server) i [Regles DNS](/configuration/dns/rule).

Com que aquesta funció evita que es filtrin peticions DNS en el cas descrit a `alpha.1`, s’ha actualitzat l’[exemple de client](/manual/proxy/client#ús-de-derivació-de-trànsit-per-a-usuaris-xinesos-traffic-bypass-usage-for-chinese-users).

**5**:

La nova funció permet conservar a la memòria cau els resultats de les comprovacions dels [camps antics de filtre d’adreces](/configuration/dns/rule/#camps-antics-de-filtre-dadreces-legacy-address-filter-fields) fins que caduquin.

**6**:

Consulta l’entrada [TUN](/configuration/inbound/tun).

**7**:

Consulta [Regla DNS](/configuration/dns/rule/).

**8**:

Consulta [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Correccions i millores

#### 1.9.0-rc.20

* Dona prioritat a `*_route_address` en l’encaminament automàtic del Linux
* Corregeix `*_route_address` en l’encaminament automàtic de Darwin

#### 1.8.14

* Corregeix un pànic a Hysteria2
* Correccions i millores

#### 1.9.0-rc.18

* Admet prefixos personalitzats a les opcions de subxarxa del client EDNS0
* Corregeix un tancament inesperat a Hysteria2
* Corregeix la corrupció de `store_rdrc`
* Actualitza quic-go a v0.43.1
* Correccions i millores

#### 1.9.0-rc.16

* Mitiga els atacs TunnelVision **1**
* Correccions i millores

**1**:

Consulta [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Correccions i millores

#### 1.8.13

* Corregeix l’assignació de fake-ip
* Correccions i millores

#### 1.9.0-rc.14

* Correccions i millores

#### 1.9.0-rc.13

* Actualitza el protocol Hysteria
* Actualitza quic-go a v0.43.0
* Actualitza gVisor a 20240422.0
* Correccions i millores

#### 1.8.12

* Ara tenim repositoris oficials d’APT i DNF **1**
* Corregeix l’MTU dels paquets dels protocols QUIC
* Correccions i millores

**1**:

Inclouen les versions estables i beta. Consulta <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Correccions i millores

#### 1.8.11

* Correccions i millores

#### 1.8.10

* Correccions i millores

#### 1.9.0-beta.17

* Actualitza `quic-go` a v0.42.0
* Correccions i millores

#### 1.9.0-beta.16

* Correccions i millores

_Apple ha blocat temporalment la distribució pel TestFlight (potser per l’excés de versions beta). Ara mateix no pots participar en les proves ni instal·lar o actualitzar l’app beta de sing-box. Tingues paciència mentre es resol el problema._

#### 1.9.0-beta.14

* Actualitza gVisor a 20240212.0-65-g71212d503
* Correccions i millores

#### 1.8.9

* Correccions i millores

#### 1.8.8

* Correccions i millores

#### 1.9.0-beta.7

* Correccions i millores

#### 1.9.0-beta.6

* Corregeix els elements de regla DNS de filtre d’adreces **1**
* Corregeix les respostes amb dades incorrectes de la sortida DNS
* Correccions i millores

**1**:

S’ha corregit un problema que feia que en alguns casos es rebutgés per error una regla DNS de filtre d’adreces. Si has activat `store_rdrc` per desar els resultats, considera la possibilitat de buidar el fitxer de memòria cau.

#### 1.8.7

* Correccions i millores

#### 1.9.0-alpha.15

* Correccions i millores

#### 1.9.0-alpha.14

* Millora el truncament de respostes DNS
* Correccions i millores

#### 1.9.0-alpha.13

* Correccions i millores

#### 1.8.6

* Correccions i millores

#### 1.9.0-alpha.12

* Gestiona els esdeveniments d’alimentació del Windows
* Desactiva sempre la memòria cau del transport DNS fake-ip si `dns.independent_cache` està desactivat
* Correccions i millores

#### 1.9.0-alpha.11

* Corregeix l’absència de l’element `rule_set_ipcidr_match_source` a les regles DNS **1**
* Correccions i millores

**1**:

Consulta [Regla DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Afegeix les opcions `bypass_domain` i `search_domain` del servidor intermediari HTTP de la plataforma **1**
* Correccions i millores

**1**:

Consulta l’entrada [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Permet desar a la memòria cau les respostes DNS rebutjades **1**
* Correccions i millores

**1**:

La nova funció permet conservar a la memòria cau els resultats de les comprovacions dels [camps antics de filtre d’adreces](/configuration/dns/rule/#camps-antics-de-filtre-dadreces-legacy-address-filter-fields) fins que caduquin.

#### 1.9.0-alpha.7

* Actualitza gVisor a 20240206.0
* Correccions i millores

#### 1.9.0-alpha.6

* Correccions i millores

#### 1.9.0-alpha.3

* Actualitza `quic-go` a v0.41.0
* Correccions i millores

#### 1.9.0-alpha.2

* Admet les opcions DNS `client-subnet` **1**
* Correccions i millores

**1**:

Consulta [DNS](/configuration/dns), [Servidor DNS](/configuration/dns/server) i [Regles DNS](/configuration/dns/rule).

Com que aquesta funció evita que es filtrin peticions DNS en el cas descrit a `alpha.1`, s’ha actualitzat l’[exemple de client](/manual/proxy/client#ús-de-derivació-de-trànsit-per-a-usuaris-xinesos-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Actualitza el comportament de `domain_suffix` **1**
* Actualitza el format de `process_path` al Windows **2**
* Afegeix elements de regla DNS per filtrar adreces **3**

**1**:

Consulta [Migració](/migration/#actualització-del-comportament-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Consulta [Migració](/migration/#actualització-del-format-de-process_path-al-windows-process_path-format-update-on-windows).

**3**:

La nova funció DNS permet evitar amb més precisió que el trànsit cap als llocs web xinesos passi pel servidor intermediari mitjançant **fuites de DNS**. Si fas servir aquest mètode, no utilitzis DNS local sense xifrar.

Consulta [Camps antics de filtre d’adreces](/configuration/dns/rule#camps-antics-de-filtre-dadreces-legacy-address-filter-fields).

S’ha actualitzat l’[exemple de client](/manual/proxy/client#ús-de-derivació-de-trànsit-per-a-usuaris-xinesos-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Correccions i millores

#### 1.8.4

* Correccions i millores

#### 1.8.2

* Correccions i millores

#### 1.8.1

* Correccions i millores

### 1.8.0

* Correccions i millores

Canvis importants des de la versió 1.7

* Trasllada la configuració del fitxer de memòria cau de l’API de Clash a opcions independents **1**
* Presentem els [conjunts de regles](/configuration/rule-set/) **2**
* Afegeix les ordres `sing-box geoip`, `sing-box geosite` i `sing-box rule-set` **3**
* Permet imbricar regles lògiques **4**
* Regles independents `source_ip_is_private` i `ip_is_private` **5**
* Afegeix context al missatge d’error de descodificació de JSON **6**
* Rebutja les consultes internes de fake-ip **7**
* Admet GSO a TUN i a la interfície del sistema de WireGuard **8**
* Afegeix `idle_timeout` a la sortida URLTest **9**
* Afegeix una detecció senzilla de bucles locals
* Optimitza l’ús de memòria de les connexions inactives
* Actualitza uTLS a 1.5.4 **10**
* Actualitza les dependències **11**

**1**:

Consulta [Fitxer de memòria cau](/configuration/experimental/cache-file/) i [Migració](/migration/#migració-del-fitxer-de-memòria-cau-de-clash-api-a-opcions-independents-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Els conjunts de regles són col·leccions independents de regles que es poden compilar en format binari per millorar el rendiment. En comparació amb els recursos antics de GeoIP i Geosite, poden incloure més tipus de regles, es carreguen més de pressa, consumeixen menys memòria i es poden actualitzar automàticament.

Consulta [Encaminament#rule_set](/configuration/route/#rule_set), [Regla d’encaminament](/configuration/route/rule/), [Regla DNS](/configuration/dns/rule/), [Conjunt de regles](/configuration/rule-set/), [Format d’origen](/configuration/rule-set/source-format/) i [Regla sense capçalera](/configuration/rule-set/headless-rule/).

Per migrar els recursos GEO, consulta [Migració de GeoIP a conjunts de regles](/migration/#migració-de-geoip-a-conjunts-de-regles-migrate-geoip-to-rule-sets) i [Migració de Geosite a conjunts de regles](/migration/#migració-de-geosite-a-conjunts-de-regles-migrate-geosite-to-rule-sets).

**3**:

Les noves ordres gestionen els recursos de GeoIP, Geosite i els conjunts de regles i t’ajuden a migrar els recursos GEO a conjunts de regles.

**4**:

Les regles lògiques de les regles d’encaminament, les regles DNS i la nova regla sense capçalera ara admeten altres regles lògiques imbricades.

**5**:

El país `private` no ha existit mai a GeoIP. En realitat, s’havia implementat dins de V2Ray. Com que GeoIP ha quedat obsolet, hem fet que aquesta regla sigui independent. Consulta [Migració](/migration/#migració-de-geoip-a-conjunts-de-regles-migrate-geoip-to-rule-sets).

**6**:

Els errors d’anàlisi de JSON ara inclouran el camí de la clau actual. Només té efecte en compilacions amb Go 1.21 o posterior.

**7**:

Ara totes les consultes DNS internes ometen les regles DNS amb `server` de tipus `fakeip` i el servidor DNS predeterminat ja no pot ser `fakeip`.

Aquest canvi pretén impedir els usos incorrectes i, en principi, no cal fer res.

**8**:

Consulta l’entrada [TUN](/configuration/inbound/tun/) i la sortida [WireGuard](/configuration/outbound/wireguard/).

**9**:

Quan URLTest estigui inactiu durant un temps determinat, es posarà en pausa la prova de latència programada.

**10**:

S’han afegit algunes [empremtes](/configuration/shared/tls#utls) noves. A més, a partir d’aquesta versió, uTLS requereix com a mínim Go 1.20.

**11**:

S’han actualitzat `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` i `wireguard-go` a l’última versió, `quic-go` a `0.40.1` i `gvisor` a `20231204.0`

#### 1.8.0-rc.11

* Correccions i millores

#### 1.7.8

* Correccions i millores

#### 1.8.0-rc.10

* Correccions i millores

#### 1.7.7

* Corregeix la validació de `path` al transport de V2Ray **1**
* Correccions i millores

**1**:

Consulta [Transport de V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Correccions i millores

#### 1.8.0-rc.3

* Corregeix la validació de `path` al transport de V2Ray **1**
* Correccions i millores

**1**:

Consulta [Transport de V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Correccions i millores

#### 1.8.0-rc.1

* Correccions i millores

#### 1.8.0-beta.9

* Afegeix una detecció senzilla de bucles locals
* Correccions i millores

#### 1.7.5

* Correccions i millores

#### 1.8.0-alpha.17

* Admet GSO a TUN i a la interfície del sistema de WireGuard **1**
* Actualitza uTLS a 1.5.4 **2**
* Actualitza les dependències **3**
* Correccions i millores

**1**:

Consulta l’entrada [TUN](/configuration/inbound/tun/) i la sortida [WireGuard](/configuration/outbound/wireguard/).

**2**:

S’han afegit algunes [empremtes](/configuration/shared/tls#utls) noves. A més, a partir d’aquesta versió, uTLS requereix com a mínim Go 1.20.

**3**:

S’han actualitzat `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` i `wireguard-go` a l’última versió i `gvisor` a `20231204.0`

Pot ser que alguna cosa deixi de funcionar. Bona sort!

#### 1.7.4

* Correccions i millores

_Després d’una espera tan llarga, publiquem aquesta versió sense esperar l’aprovació de l’App Store d’Apple. Per això, les actualitzacions per a les plataformes d’Apple arribaran més tard._

#### 1.8.0-alpha.16

* Correccions i millores

#### 1.8.0-alpha.15

* Alguns canvis caòtics **1**
* Correccions i millores

**1**:

Aquesta optimització de l’ús de memòria de les connexions inactives pot tenir efecte en els protocols següents.

| Protocol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Servidor intermediari HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexació | ✗ | ✓ |
| TLS simple (Trojan/VLESS sense subprotocols addicionals) | ✓ | /                |
| Altres protocols | ✗ | ✗ |

També és possible que deixi de funcionar qualsevol de les funcions existents. Comunica’ns tots els problemes que trobis en aquesta versió.

#### 1.8.0-alpha.13

* Correccions i millores

#### 1.8.0-alpha.10

* Afegeix `idle_timeout` a la sortida URLTest **1**
* Correccions i millores

**1**:

Quan URLTest estigui inactiu durant un temps determinat, es posarà en pausa la prova de latència programada.

#### 1.7.2

* Correccions i millores

#### 1.8.0-alpha.8

* Afegeix context al missatge d’error de descodificació de JSON **1**
* Rebutja les consultes internes de fake-ip **2**
* Correccions i millores

**1**:

Els errors d’anàlisi de JSON ara inclouran el camí de la clau actual. Només té efecte en compilacions amb Go 1.21 o posterior.

**2**:

Ara totes les consultes DNS internes ometen les regles DNS amb `server` de tipus `fakeip` i el servidor DNS predeterminat ja no pot ser `fakeip`.

Aquest canvi pretén impedir els usos incorrectes i, en principi, no cal fer res.

#### 1.8.0-alpha.7

* Correccions i millores

#### 1.7.1

* Correccions i millores

#### 1.8.0-alpha.6

* Corregeix la lògica de coincidència dels conjunts de regles **1**
* Correccions i millores

**1**:

Ara, des del punt de vista lògic, les regles de l’element `rule_set` es poden considerar integrades a la regla que utilitza els conjunts de regles, sense aplicar estrictament la lògica AND.

#### 1.8.0-alpha.5

* Inicialitza els conjunts de regles en paral·lel
* Regles independents `source_ip_is_private` i `ip_is_private` **1**

**1**:

El país `private` no ha existit mai a GeoIP. En realitat, s’havia implementat dins de V2Ray. Com que GeoIP ha quedat obsolet, hem fet que aquesta regla sigui independent. Consulta [Migració](/migration/#migració-de-geoip-a-conjunts-de-regles-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Trasllada la configuració del fitxer de memòria cau de l’API de Clash a opcions independents **1**
* Presentem els [conjunts de regles](/configuration/rule-set/) **2**
* Afegeix les ordres `sing-box geoip`, `sing-box geosite` i `sing-box rule-set` **3**
* Permet imbricar regles lògiques **4**

**1**:

Consulta [Fitxer de memòria cau](/configuration/experimental/cache-file/) i [Migració](/migration/#migració-del-fitxer-de-memòria-cau-de-clash-api-a-opcions-independents-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Els conjunts de regles són col·leccions independents de regles que es poden compilar en format binari per millorar el rendiment. En comparació amb els recursos antics de GeoIP i Geosite, poden incloure més tipus de regles, es carreguen més de pressa, consumeixen menys memòria i es poden actualitzar automàticament.

Consulta [Encaminament#rule_set](/configuration/route/#rule_set), [Regla d’encaminament](/configuration/route/rule/), [Regla DNS](/configuration/dns/rule/), [Conjunt de regles](/configuration/rule-set/), [Format d’origen](/configuration/rule-set/source-format/) i [Regla sense capçalera](/configuration/rule-set/headless-rule/).

Per migrar els recursos GEO, consulta [Migració de GeoIP a conjunts de regles](/migration/#migració-de-geoip-a-conjunts-de-regles-migrate-geoip-to-rule-sets) i [Migració de Geosite a conjunts de regles](/migration/#migració-de-geosite-a-conjunts-de-regles-migrate-geosite-to-rule-sets).

**3**:

Les noves ordres gestionen els recursos de GeoIP, Geosite i els conjunts de regles i t’ajuden a migrar els recursos GEO a conjunts de regles.

**4**:

Les regles lògiques de les regles d’encaminament, les regles DNS i la nova regla sense capçalera ara admeten altres regles lògiques imbricades.

### 1.7.0

* Correccions i millores

Canvis importants des de la versió 1.6

* Permet [excloure rutes](/configuration/inbound/tun/) a l’entrada TUN
* Afegeix l’[opció d’escolta d’entrada](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Admet el [transport HTTPUpgrade de V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Trasllada els servidors de multiplexació i UoT a l’entrada **3**
* Admet TCP Brutal a la multiplexació **4**
* Afegeix les regles d’encaminament i DNS `wifi_ssid` i `wifi_bssid` **5**
* Actualitza quic-go a v0.40.0
* Actualitza gVisor a 20231113.0

**1**:

Si s’activa, la resposta a les peticions d’intermediació UDP adreçades a un domini inclourà l’adreça original del paquet en lloc del domini assignat.

Aquesta opció permet la compatibilitat amb clients que no admeten la recepció de paquets UDP amb adreces de domini, com ara Surge.

**2**:

Introduït a V2Ray 5.10.0.

El nou transport HTTPUpgrade ofereix més rendiment que WebSocket i és més adequat per a l’ús abusiu de les xarxes de distribució de continguts (CDN).

**3**:

A partir de la versió 1.7.0, la multiplexació deixa d’estar activada per defecte i cal activar-la explícitament a les opcions d’entrada.

**4**

Algorisme de control de congestió Brutal d’Hysteria per a TCP. Cal instal·lar un mòdul del nucli al servidor Linux. Per a més informació, consulta [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Només està disponible als clients gràfics de l’Android i les plataformes d’Apple.

#### 1.7.0-rc.3

* Correccions i millores

#### 1.6.7

* Afegeix un botó per desinstal·lar SystemExtension al client gràfic independent del macOS
* Corregeix l’absència del context d’usuari UDP a les entrades TUIC i Hysteria2
* Correccions i millores

#### 1.7.0-rc.2

* Corregeix l’absència del context d’usuari UDP a les entrades TUIC i Hysteria2
* Afegeix un botó per desinstal·lar SystemExtension al client gràfic independent del macOS

#### 1.6.6

* Correccions i millores

#### 1.7.0-rc.1

* Correccions i millores

#### 1.7.0-beta.5

* Actualitza gVisor a 20231113.0
* Correccions i millores

#### 1.7.0-beta.4

* Afegeix les regles d’encaminament i DNS `wifi_ssid` i `wifi_bssid` **1**
* Correccions i millores

**1**:

Només està disponible als clients gràfics de l’Android i les plataformes d’Apple.

#### 1.7.0-beta.3

* Evita que es restableixi per error un TTL de zero
* Correccions i millores

#### 1.6.5

* Corregeix un tancament inesperat quan falla l’autenticació a l’entrada TUIC
* Correccions i millores

#### 1.7.0-beta.2

* Corregeix un tancament inesperat quan falla l’autenticació a l’entrada TUIC
* Actualitza quic-go a v0.40.0
* Correccions i millores

#### 1.6.4

* Correccions i millores

#### 1.7.0-beta.1

* Correccions i millores

#### 1.6.3

* Corregeix l’actualització automàtica dels perfils a l’iOS i l’Android
* Correccions i millores

#### 1.7.0-alpha.11

* Corregeix l’actualització automàtica dels perfils a l’iOS i l’Android
* Correccions i millores

#### 1.7.0-alpha.10

* Corregeix un problema que impedia que tcp-brutal funcionés amb TLS
* Corregeix un problema que en alguns casos impedia que es tanqués el client de l’Android
* Correccions i millores

#### 1.6.2

* Correccions i millores

#### 1.6.1

* El nostre [client per a l’Android](/clients/android/) ja està disponible a la Google Play Store ▶️
* Correccions i millores

#### 1.7.0-alpha.6

* Correccions i millores

#### 1.7.0-alpha.4

* Trasllada els servidors de multiplexació i UoT a l’entrada **1**
* Admet TCP Brutal a la multiplexació **2**

**1**:

A partir de la versió 1.7.0, la multiplexació deixa d’estar activada per defecte i cal activar-la explícitament a les opcions d’entrada.

**2**

Algorisme de control de congestió Brutal d’Hysteria per a TCP. Cal instal·lar un mòdul del nucli al servidor Linux. Per a més informació, consulta [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Admet el [transport HTTPUpgrade de V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Correccions i millores

**1**:

Introduït a V2Ray 5.10.0.

El nou transport HTTPUpgrade ofereix més rendiment que WebSocket i és més adequat per a l’ús abusiu de les xarxes de distribució de continguts (CDN).

### 1.6.0

* Correccions i millores

Canvis importants des de la versió 1.5

* El nostre [client per al tvOS d’Apple](/clients/apple/) ja està disponible a l’App Store 🍎
* Actualitza el control de congestió BBR de TUIC i Hysteria2 **1**
* Actualitza el control de congestió Brutal d’Hysteria2
* Afegeix l’opció `brutal_debug` a Hysteria2
* Actualitza el protocol Hysteria antic **2**
* Afegeix una ordre per generar un parell de claus TLS amb certificat autosignat
* Elimina les [funcions obsoletes](/deprecated/) tal com s’havia acordat

**1**:

Cap de les implementacions existents del control de congestió BBR en Go no ha passat per una revisió ni per proves unitàries. Aquesta actualització pretén corregir els defectes dels enviaments múltiples de la implementació antiga i pot introduir problemes nous.

**2**

Arran de les converses amb l’autor original, s’han actualitzat el control de congestió Brutal i els paràmetres de QUIC del protocol antic (Hysteria 1) per fer-los coherents amb Hysteria 2

#### 1.7.0-alpha.2

* Corregeix errors introduïts a 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Permet [excloure rutes](/configuration/inbound/tun/) a l’entrada TUN
* Afegeix l’[opció d’escolta d’entrada](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Correccions i millores

**1**:

Si s’activa, la resposta a les peticions d’intermediació UDP adreçades a un domini inclourà l’adreça original del paquet en lloc del domini assignat.

Aquesta opció permet la compatibilitat amb clients que no admeten la recepció de paquets UDP amb adreces de domini, com ara Surge.

#### 1.5.5

* Corregeix `auto_route` per a IPv6 al Linux **1**
* Afegeix compilacions per a versions antigues del Windows i el macOS **2**
* Correccions i millores

**1**:

Amb `auto_route` activat i `strict_route` desactivat, ara es pot accedir al dispositiu des d’adreces IPv6 externes.

**2**:

S’han compilat amb Go 1.20, l’última versió que funciona al Windows 7, 8, Server 2008 i Server 2012 i al macOS 10.13 High Sierra i 10.14 Mojave.

#### 1.6.0-rc.4

* Correccions i millores

#### 1.6.0-rc.1

* Afegeix compilacions per a versions antigues del Windows i el macOS **1**
* Correccions i millores

**1**:

S’han compilat amb Go 1.20, l’última versió que funciona al Windows 7, 8, Server 2008 i Server 2012 i al macOS 10.13 High Sierra i 10.14 Mojave.

#### 1.6.0-beta.4

* Corregeix `auto_route` per a IPv6 al Linux **1**
* Correccions i millores

**1**:

Amb `auto_route` activat i `strict_route` desactivat, ara es pot accedir al dispositiu des d’adreces IPv6 externes.

#### 1.5.4

* Corregeix un tancament inesperat de la memòria cau de Clash en dispositius arm32
* Correccions i millores

#### 1.6.0-beta.3

* Actualitza el protocol Hysteria antic **1**
* Correccions i millores

**1**

Arran de les converses amb l’autor original, s’han actualitzat el control de congestió Brutal i els paràmetres de QUIC del protocol antic (Hysteria 1) per fer-los coherents amb Hysteria 2

#### 1.6.0-beta.2

* Afegeix una ordre per generar un parell de claus TLS amb certificat autosignat
* Actualitza el control de congestió Brutal d’Hysteria2
* Corregeix un tancament inesperat de la memòria cau de Clash en dispositius arm32
* Actualitza golang.org/x/net a v0.17.0
* Correccions i millores

#### 1.6.0-beta.3

* Actualitza el protocol Hysteria antic **1**
* Correccions i millores

**1**

Arran de les converses amb l’autor original, s’han actualitzat el control de congestió Brutal i els paràmetres de QUIC del protocol antic (Hysteria 1) per fer-los coherents amb Hysteria 2

#### 1.6.0-beta.2

* Afegeix una ordre per generar un parell de claus TLS amb certificat autosignat
* Actualitza el control de congestió Brutal d’Hysteria2
* Corregeix un tancament inesperat de la memòria cau de Clash en dispositius arm32
* Actualitza golang.org/x/net a v0.17.0
* Correccions i millores

#### 1.5.3

* Corregeix la compatibilitat amb l’Android 14
* Correccions i millores

#### 1.6.0-beta.1

* Correccions i millores

#### 1.6.0-alpha.5

* Corregeix la compatibilitat amb l’Android 14
* Actualitza el control de congestió BBR de TUIC i Hysteria2 **1**
* Correccions i millores

**1**:

Cap de les implementacions existents del control de congestió BBR en Go no ha passat per una revisió ni per proves unitàries. Aquesta actualització pretén corregir una fuita de memòria a la nova implementació introduïda a 1.6.0-alpha.1 i pot introduir problemes nous.

#### 1.6.0-alpha.4

* Afegeix l’opció `brutal_debug` a Hysteria2
* Correccions i millores

#### 1.5.2

* El nostre [client per al tvOS d’Apple](/clients/apple/) ja està disponible a l’App Store 🍎
* Correccions i millores

#### 1.6.0-alpha.3

* Correccions i millores

#### 1.6.0-alpha.2

* Correccions i millores

#### 1.5.1

* Correccions i millores

#### 1.6.0-alpha.1

* Actualitza el control de congestió BBR de TUIC i Hysteria2 **1**
* Actualitza quic-go a v0.39.0
* Actualitza gVisor a 20230814.0
* Elimina les [funcions obsoletes](/deprecated/) tal com s’havia acordat
* Correccions i millores

**1**:

Cap de les implementacions existents del control de congestió BBR en Go no ha passat per una revisió ni per proves unitàries. Aquesta actualització pretén corregir els defectes dels enviaments múltiples de la implementació antiga i pot introduir problemes nous.

### 1.5.0

* Correccions i millores

Canvis importants des de la versió 1.4

* Admet el [servidor ECH](/configuration/shared/tls/) per a TLS
* Millora la configuració del client TLS ECH
* Afegeix un generador de parells de claus ECH per a TLS **1**
* Admet ECH de TLS als protocols basats en QUIC **2**
* Admet el KDE per a l’opció `set_system_proxy` de l’entrada HTTP
* Afegeix compatibilitat amb el protocol Hysteria2 **3**
* Afegeix l’opció `interrupt_exist_connections` a les sortides `Selector` i `URLTest` **4**
* Admet el repte DNS01 a l’emissor de certificats TLS d’ACME **5**
* Afegeix l’ordre `merge` **6**
* Marca les [funcions obsoletes](/deprecated/)

**1**:

L’ordre és `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

S’admeten totes les entrades i sortides, incloses `Naiveproxy`, `Hysteria[/2]`, `TUIC` i `V2ray QUIC transport`.

**3**:

Consulta [Entrada Hysteria2](/configuration/inbound/hysteria2/) i [Sortida Hysteria2](/configuration/outbound/hysteria2/)

Per a la descripció del protocol, consulta [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Interromp les connexions existents quan canvia la sortida seleccionada.

Aquest ajust només afecta les connexions d’entrada. Les connexions internes sempre s’interrompen.

**5**:

Només s’admeten `Alibaba Cloud DNS` i `Cloudflare`. Consulta [Camps d’ACME](/configuration/shared/tls#camps-acme-acme-fields) i [Camps del repte DNS01](/configuration/shared/dns01_challenge/).

**6**:

Aquesta ordre també analitza els recursos indicats mitjançant camins al fitxer de configuració i els substitueix per configuració integrada, com ara certificats TLS o claus privades SSH.

#### 1.5.0-rc.6

* Correccions i millores

#### 1.4.6

* Correccions i millores

#### 1.5.0-rc.5

* S’ha corregit una vulnerabilitat d’autenticació incorrecta a l’entrada SOCKS5
* Correccions i millores

**Avís de seguretat**

Aquesta actualització corregeix una vulnerabilitat d’autenticació incorrecta a l’entrada SOCKS de sing-box. La vulnerabilitat permet que un atacant prepari peticions especials per eludir l’autenticació d’usuari. Recomanem que tothom qui exposi servidors SOCKS amb autenticació d’usuari en un entorn insegur actualitzi sing-box immediatament.

#### 1.4.5

* S’ha corregit una vulnerabilitat d’autenticació incorrecta a l’entrada SOCKS5
* Correccions i millores

**Avís de seguretat**

Aquesta actualització corregeix una vulnerabilitat d’autenticació incorrecta a l’entrada SOCKS de sing-box. La vulnerabilitat permet que un atacant prepari peticions especials per eludir l’autenticació d’usuari. Recomanem que tothom qui exposi servidors SOCKS amb autenticació d’usuari en un entorn insegur actualitzi sing-box immediatament.

#### 1.5.0-rc.3

* Correccions i millores

#### 1.5.0-beta.12

* Afegeix l’ordre `merge` **1**
* Correccions i millores

**1**:

Aquesta ordre també analitza els recursos indicats mitjançant camins al fitxer de configuració i els substitueix per configuració integrada, com ara certificats TLS o claus privades SSH.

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

* Admet el repte DNS01 a l’emissor de certificats TLS d’ACME **1**
* Correccions i millores

**1**:

Només s’admeten `Alibaba Cloud DNS` i `Cloudflare`. Consulta [Camps d’ACME](/configuration/shared/tls#camps-acme-acme-fields) i [Camps del repte DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Afegeix l’opció `interrupt_exist_connections` a les sortides `Selector` i `URLTest` **1**
* Correccions i millores

**1**:

Interromp les connexions existents quan canvia la sortida seleccionada.

Aquest ajust només afecta les connexions d’entrada. Les connexions internes sempre s’interrompen.

#### 1.4.3

* Correccions i millores

#### 1.5.0-beta.8

* Correccions i millores

#### 1.4.2

* Correccions i millores

#### 1.5.0-beta.6

* Corregeix problemes de compatibilitat amb el servidor i el client oficials d’Hysteria2
* Correccions i millores
* Marca les [funcions obsoletes](/deprecated/)

#### 1.5.0-beta.3

* Correccions i millores
* S’ha actualitzat la documentació d’Hysteria2 **1**

**1**:

S’han afegit notes sobre problemes de compatibilitat amb el servidor i el client oficials d’Hysteria2 quan s’utilitza `fastOpen=false` o una MTU d’UDP >= 1200.

#### 1.5.0-beta.2

* Afegeix compatibilitat amb el protocol Hysteria2 **1**
* Correccions i millores

**1**:

Consulta [Entrada Hysteria2](/configuration/inbound/hysteria2/) i [Sortida Hysteria2](/configuration/outbound/hysteria2/)

Per a la descripció del protocol, consulta [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Admet el [servidor ECH](/configuration/shared/tls/) per a TLS
* Millora la configuració del client TLS ECH
* Afegeix un generador de parells de claus ECH per a TLS **1**
* Admet ECH de TLS als protocols basats en QUIC **2**
* Admet el KDE per a l’opció `set_system_proxy` de l’entrada HTTP

**1**:

L’ordre és `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

S’admeten totes les entrades i sortides, incloses `Naiveproxy`, `Hysteria`, `TUIC` i `V2ray QUIC transport`.

#### 1.4.1

* Correccions i millores

### 1.4.0

* Corregeix errors i actualitza les dependències

Canvis importants des de la versió 1.3

* Afegeix compatibilitat amb TUIC **1**
* Afegeix l’opció `udp_over_stream` al client TUIC **2**
* Afegeix compatibilitat amb MultiPath TCP **3**
* Afegeix les opcions `include_interface` i `exclude_interface` a l’entrada TUN
* Posa en pausa les tasques periòdiques quan no hi ha xarxa o el dispositiu està inactiu
* Millora els clients per a l’Android i les plataformes d’Apple

*1*:

Consulta [Entrada TUIC](/configuration/inbound/tuic/) i [Sortida TUIC](/configuration/outbound/tuic/)

**2**:

És una adaptació a TUIC del [protocol UDP sobre TCP](/configuration/shared/udp-over-tcp/) per oferir un mode de retransmissió UDP basat en fluxos QUIC que TUIC no ofereix. Com que és un protocol complementari, hauràs d’utilitzar sing-box o un altre programa compatible amb el protocol com a servidor.

Aquest mode no aporta cap benefici en un escenari convencional d’intermediació UDP i només s’hauria d’utilitzar per retransmetre trànsit UDP continu (bàsicament, fluxos QUIC).

*3*:

Cal compilar sing-box amb Go 1.21.

#### 1.4.0-rc.3

* Correccions i millores

#### 1.4.0-rc.2

* Correccions i millores

#### 1.4.0-rc.1

* Corregeix l’UDP de TUIC

#### 1.4.0-beta.6

* Afegeix l’opció `udp_over_stream` al client TUIC **1**
* Afegeix les opcions `include_interface` i `exclude_interface` a l’entrada TUN
* Correccions i millores

**1**:

És una adaptació a TUIC del [protocol UDP sobre TCP](/configuration/shared/udp-over-tcp/) per oferir un mode de retransmissió UDP basat en fluxos QUIC que TUIC no ofereix. Com que és un protocol complementari, hauràs d’utilitzar sing-box o un altre programa compatible amb el protocol com a servidor.

Aquest mode no aporta cap benefici en un escenari convencional d’intermediació UDP i només s’hauria d’utilitzar per retransmetre trànsit UDP continu (bàsicament, fluxos QUIC).

#### 1.4.0-beta.5

* Correccions i millores

#### 1.4.0-beta.4

* Els clients gràfics conserven l’estat d’expansió dels grups
* Correccions i millores

#### 1.4.0-beta.3

* Correccions i millores

#### 1.4.0-beta.2

* Afegeix compatibilitat amb MultiPath TCP **1**
* Retira la compatibilitat amb QUIC per a Go 1.18 i 1.19 a causa de canvis al projecte d’origen
* Correccions i millores

*1*:

Cal compilar sing-box amb Go 1.21.

#### 1.4.0-beta.1

* Afegeix compatibilitat amb TUIC **1**
* Posa en pausa les tasques periòdiques quan no hi ha xarxa o el dispositiu està inactiu
* Correccions i millores

*1*:

Consulta [Entrada TUIC](/configuration/inbound/tuic/) i [Sortida TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Correccions i millores

#### 1.3.5

* Correccions i millores
* Presentem les nostres apps client per a [Apple tvOS](/clients/apple/) **1**
* Admet la configuració del servidor intermediari per app i els activadors d’instal·lació i actualització d’apps al client de l’Android
* Permet compartir perfils als clients de l’Android, l’iOS i el macOS

**1**:

Com que l’app requereix el tvOS 17, de moment no es pot enviar a l’App Store i només es pot baixar des del TestFlight.

#### 1.3.4

* Correccions i millores
* Ja som a l’[App Store](https://apps.apple.com/us/app/sing-box/id6451272673) i sempre de franc! Tingues en compte que les versions de la botiga arribaran més tard perquè la revisió és més estricta i lenta.
* Hem creat una versió independent del client del macOS (l’extensió d’app original depèn de la distribució a través de l’App Store). Pots baixar-la amb el nom SFM-version-universal.zip entre els fitxers de la versió.

#### 1.3.3

* Correccions i millores

#### 1.3.1-rc.1

* Corregeix errors i actualitza les dependències

#### 1.3.1-beta.3

* Presentem les noves apps client per a [l’iOS](/clients/apple/) i el [macOS](/clients/apple/) **1**
* Correccions i millores

**1**:

L’enllaç antic del TestFlight i l’app anterior ja no són vàlids.

#### 1.3.1-beta.2

* Corregeix errors i actualitza les dependències

#### 1.3.1-beta.1

* Correccions i millores

### 1.3.0

* Corregeix errors i actualitza les dependències

Canvis importants des de la versió 1.2

* Afegeix compatibilitat amb [FakeIP](/configuration/dns/fakeip/) **1**
* Millora la multiplexació **2**
* Admet l’[assignació inversa de DNS](/configuration/dns#reverse_mapping)
* Afegeix l’acció de regla DNS `rewrite_ttl`
* Afegeix l’opció `store_fakeip` a l’API de Clash
* Admet diversos nodes remots a la sortida [WireGuard](/configuration/outbound/wireguard#peers)
* Afegeix la detecció de bucles locals
* Afegeix compatibilitat amb l’API de Clash.Meta a l’API de Clash
* Baixa Yacd-meta per defecte si el directori `external_ui` de Clash indicat és buit
* Afegeix opcions de camí i capçaleres a la sortida HTTP
* Repeteix la comprovació d’URLTest després dels canvis de xarxa
* Corregeix la pila `system` de TUN a l’iOS
* Corregeix el monitor de xarxa a l’Android i l’iOS
* Actualitza els protocols VLESS i XUDP
* Fa que splice funcioni amb sistemes d’estadístiques de trànsit com l’API de Clash
* Redueix considerablement l’ús de memòria de les connexions inactives
* Millora la memòria cau DNS
* Afegeix l’[opció](/configuration/dns#independent_cache) `independent_cache` al DNS
* S’ha reimplementat el client Shadowsocks
* Admet la multiplexació a la sortida VLESS
* Afegeix automàticament regles al tallafoc del Windows perquè funcioni la pila del sistema de TUN
* Corregeix la compatibilitat amb TLS 1.2 al client ShadowTLS
* Afegeix l’[opció](/configuration/experimental/cache-file/#cache_id) `cache_id` al fitxer de memòria cau de Clash
* Corregeix el transport DNS `local` a l’Android

*1*:

Per a més informació, consulta les [preguntes freqüents](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

S’han afegit el nou protocol de multiplexació `h2mux` i l’opció de multiplexació `padding`. Consulta [Multiplexació](/configuration/shared/multiplex/).

#### 1.3-rc2

* Corregeix el transport DNS `local` a l’Android
* Corregeix errors i actualitza les dependències

#### 1.3-rc1

* Corregeix errors i actualitza les dependències

#### 1.3-beta14

* Correccions i millores

#### 1.3-beta13

* Corregeix la resolució de dominis fakeip  **1**
* Marca com a obsolet l’encaminament de capa 3
* Corregeix errors i actualitza les dependències

**1**:

Si l’adreça de destinació de la connexió s’obté de fakeip, s’ometran les regles DNS amb servidor de tipus fakeip.

#### 1.3-beta12

* Afegeix automàticament regles al tallafoc del Windows perquè funcioni la pila del sistema de TUN
* Corregeix la compatibilitat amb TLS 1.2 al client ShadowTLS
* Afegeix l’[opció](/configuration/experimental/cache-file/#cache_id) `cache_id` al fitxer de memòria cau de Clash
* Correccions i millores

#### 1.3-beta11

* Corregeix errors i actualitza les dependències

#### 1.3-beta10

* Millora la còpia directa **1**
* Millora la memòria cau DNS
* Afegeix l’[opció](/configuration/dns#independent_cache) `independent_cache` al DNS
* S’ha reimplementat el client Shadowsocks **2**
* Admet la multiplexació a la sortida VLESS
* Configura el manteniment de les connexions TCP de WireGuard amb gVisor
* Correccions i millores

**1**:

* Fa que splice funcioni amb sistemes d’estadístiques de trànsit com l’API de Clash
* Redueix considerablement l’ús de memòria de les connexions inactives

**2**:

S’ha millorat el rendiment i s’ha reduït l’ús de memòria.

#### 1.3-beta9

* Millora la multiplexació **1**
* Correccions i millores

*1*:

S’han afegit el nou protocol de multiplexació `h2mux` i l’opció de multiplexació `padding`. Consulta [Multiplexació](/configuration/shared/multiplex/).

#### 1.2.6

* Corregeix errors i actualitza les dependències

#### 1.3-beta8

* Corregeix la pila `system` de TUN a l’iOS
* Corregeix el monitor de xarxa a l’Android i l’iOS
* Actualitza els protocols VLESS i XUDP **1**
* Correccions i millores

*1*:

Aquesta actualització trenca la compatibilitat d’XUDP a VLESS si el flux vision està activat.

#### 1.3-beta7

* Afegeix les opcions `path` i `headers` a la sortida HTTP
* Admet diversos usuaris a l’entrada AEAD antiga de Shadowsocks
* Correccions i millores

#### 1.2.4

* Correccions i millores

#### 1.3-beta6

* Corregeix la reconnexió de WireGuard
* Repeteix la comprovació d’URLTest després dels canvis de xarxa
* Corregeix errors i actualitza les dependències

#### 1.3-beta5

* Afegeix compatibilitat amb l’API de Clash.Meta a l’API de Clash
* Baixa Yacd-meta per defecte si el directori `external_ui` de Clash indicat és buit
* Afegeix opcions de camí i capçaleres a la sortida HTTP
* Correccions i millores

#### 1.3-beta4

* Corregeix errors

#### 1.3-beta2

* Baixa clash-dashboard si el directori `external_ui` de Clash indicat és buit
* Corregeix errors i actualitza les dependències

#### 1.3-beta1

* Admet l’[assignació inversa de DNS](/configuration/dns#reverse_mapping)
* Admet l’[encaminament de capa 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Afegeix l’acció de regla DNS `rewrite_ttl`
* Afegeix compatibilitat amb [FakeIP](/configuration/dns/fakeip/) **2**
* Afegeix l’opció `store_fakeip` a l’API de Clash
* Admet diversos nodes remots a la sortida [WireGuard](/configuration/outbound/wireguard#peers)
* Afegeix la detecció de bucles locals

*1*:

Ara es pot fer servir per [encaminar connexions directament a WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) o blocar connexions a la capa IP.

*2*:

Per a més informació, consulta les [preguntes freqüents](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Presentem la nostra [nova app client per a l’Android](/clients/android/)
* Millora la NAT de destinació per a dominis en connexions UDP
* Actualitza el protocol Reality
* Corregeix el càlcul del TTL de les respostes DNS
* Corregeix la compatibilitat del transport HTTP de V2Ray
* Corregeix errors i actualitza les dependències

#### 1.2.2

* Accepta la sortida `any` a les regles DNS **1**
* Corregeix errors i actualitza les dependències

*1*:

Ara pots utilitzar la regla de sortida `any` per detectar consultes d’adreces de servidor sense haver d’introduir tots els dominis dels servidors a la regla `domain`.

#### 1.2.1

* Corregeix l’absència de l’amfitrió predeterminat a les peticions del transport HTTP de V2Ray
* Buida la memòria cau DNS del macOS quan s’inicia o es tanca TUN
* Corregeix la compatibilitat de la intercepció de DNS de TUN amb systemd-resolved

### 1.2.0

* Corregeix errors i actualitza les dependències

Canvis importants des de la versió 1.1

* Presentem la nostra [nova app client per a l’iOS](/clients/apple/)
* Presentem la [versió 2 del protocol UDP sobre TCP](/configuration/shared/udp-over-tcp/)
* Afegeix [opcions de plataforma](/configuration/inbound/tun#platform) a l’entrada TUN
* Afegeix la [versió 3 del protocol ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Admet el [servidor VLESS](/configuration/inbound/vless/) i [vision](/configuration/outbound/vless#flow)
* Afegeix compatibilitat amb [TLS Reality](/configuration/shared/tls/)
* Afegeix el [servei NTP](/configuration/ntp/)
* Admet el [servidor DNS DHCP](/configuration/dns/server/)
* Admet la [validació de la clau de l’amfitrió](/configuration/outbound/ssh/) a SSH
* Afegeix l’element de regla DNS [query_type](/configuration/dns/rule/)
* Admet una alternativa en cas de fallada del transport de V2Ray
* Admet servidors TLS personalitzats als transports de V2Ray basats en HTTP
* Admet la comprovació de l’estat dels transports de V2Ray basats en HTTP
* Permet utilitzar diverses configuracions

#### 1.2-rc1

* Corregeix errors i actualitza les dependències

#### 1.2-beta10

* Permet utilitzar diverses configuracions **1**
* Corregeix errors i actualitza les dependències

*1*:

Ara pots passar el paràmetre `--config` o `-c` diverses vegades o fer servir el nou paràmetre `--config-directory` o `-C` per carregar tots els fitxers de configuració d’un directori.

Els fitxers de configuració carregats s’ordenen per nom. Si vols controlar l’ordre de fusió, afegeix un prefix numèric al nom del fitxer.

#### 1.1.7

* Millora l’estabilitat del servidor VMess
* Corregeix la identificació incorrecta de la interfície predeterminada per part de `auto_detect_interface` al Windows
* Corregeix errors i actualitza les dependències

#### 1.2-beta9

* Presentem la [versió 2 del protocol UDP sobre TCP](/configuration/shared/udp-over-tcp/)
* Admet la comprovació de l’estat dels transports de V2Ray basats en HTTP
* Elimina el límit de longitud de short_id a la configuració TLS de Reality
* Corregeix errors i actualitza les dependències

#### 1.2-beta8

* Actualitza les biblioteques Reality i uTLS
* Corregeix la identificació incorrecta de la interfície predeterminada per part de `auto_detect_interface` al Windows

#### 1.2-beta7

* Corregeix el problema de compatibilitat entre el subprotocol vision de VLESS i el client Xray-core
* Millora l’estabilitat del servidor VMess

#### 1.2-beta6

* Presentem la nostra [nova app client per a l’iOS](/clients/apple/)
* Afegeix [opcions de plataforma](/configuration/inbound/tun#platform) a l’entrada TUN
* Admet servidors TLS personalitzats als transports de V2Ray basats en HTTP
* Afegeix ordres de generació
* Activa XUDP per defecte a VLESS
* Actualitza el servidor Reality
* Actualitza el protocol vision
* S’ha corregit el [flux d’usuari al servidor VLESS](/configuration/inbound/vless#usersflow)
* Correccions d’errors
* Actualitza les dependències

#### 1.2-beta5

* Admet el [servidor VLESS](/configuration/inbound/vless/) i [vision](/configuration/outbound/vless#flow)
* Afegeix compatibilitat amb [TLS Reality](/configuration/shared/tls/)
* Corregeix la coincidència d’adreces privades

#### 1.1.6

* Millora les peticions de VMess
* Corregeix la redirecció IPv6 al Linux
* Corregeix la coincidència amb la categoria private de GeoIP
* Corregeix l’anàlisi de missatges UDP d’Hysteria
* Corregeix la resposta a CONNECT de SOCKS
* Desactiva la protecció de capçaleres de VMess si el transport està activat
* Actualitza el número de versió i la sal inicial de QUIC v2

#### 1.2-beta4

* Afegeix el [servei NTP](/configuration/ntp/)
* Admet diversos noms de servidor i diversos usuaris a ShadowTLS
* Admet el mode estricte a ShadowTLS v3
* Admet uTLS a ShadowTLS v3

#### 1.2-beta3

* Actualitza el número de versió i la sal inicial de QUIC v2
* Corregeix la implementació de ShadowTLS v3

#### 1.2-beta2

* Afegeix la [versió 3 del protocol ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Admet una alternativa en cas de fallada del transport de V2Ray
* Corregeix l’anàlisi de missatges UDP d’Hysteria
* Corregeix la resposta a CONNECT de SOCKS
* Desactiva la protecció de capçaleres de VMess si el transport està activat

#### 1.2-beta1

* Admet el [servidor DNS DHCP](/configuration/dns/server/)
* Admet la [validació de la clau de l’amfitrió](/configuration/outbound/ssh/) a SSH
* Afegeix l’element de regla DNS [query_type](/configuration/dns/rule/)
* Afegeix l’API d’[estadístiques d’usuari](/configuration/experimental/v2ray-api/#statsusers) de V2Ray
* Afegeix la nova API de consultes DNS de Clash
* Millora les peticions de VMess
* Corregeix la redirecció IPv6 al Linux
* Corregeix la coincidència amb la categoria private de GeoIP

#### 1.1.5

* Admet Go 1.20
* Corregeix el valor predeterminat de DF a les entrades
* Corregeix l’encaminament per auth_user a l’entrada Naive
* Corregeix la capçalera de gRPC lite
* Ignora les diferències entre majúscules i minúscules dels dominis a les regles d’encaminament

#### 1.1.4

* Corregeix el registre DNS
* Evita escriure en una connexió h2 després de tancar-la
* Corregeix la creació d’un transport DNS UDP a partir d’una adreça IPv6 sense format addicional

#### 1.1.2

* Corregeix l’autenticació del servidor intermediari HTTP
* Corregeix l’obtenció de l’usuari en connexions de paquets sobre fluxos
* Corregeix el TTL de les respostes DNS
* Corregeix la substitució de connexions de paquets
* Evita sobreescriure la llista d’exclusions del servidor intermediari del sistema
* Millora el registre DNS

#### 1.1.1

* Corregeix la configuració d’ACME
* Corregeix la connexió de paquets de VMess
* Silencia l’error de quic-go en definir DF

#### 1.1

* Corregeix el tancament de la memòria cau de Clash

Canvis importants des de la versió 1.0

* Admet l’ús amb VpnService de l’Android
* Admet TUN a la sortida WireGuard
* Afegeix la pila del sistema per a TUN
* Afegeix un filtre de comentaris per a la configuració
* Afegeix una opció per fer que la capçalera del protocol PROXY sigui opcional
* Afegeix el mode Clash i la persistència
* Admet ECH de TLS i uTLS a les opcions del TLS de sortida
* Incorpora simple-obfs i v2ray-plugin
* Afegeix la sortida ShadowsocksR
* Afegeix la sortida VLESS i XUDP
* Omet l’espera de la resposta de negociació TCP d’Hysteria
* Admet la multiplexació de V2Ray a totes les entrades
* Admet XUDP a VMess
* Millora l’escriptura de WebSocket
* Millora l’escriptura de respostes de TProxy
* Corregeix una fuita de DNS causada pel comportament habitual de la resolució DNS del Windows amb diverses interfícies de xarxa
* Afegeix l’opció d’escolta sniff_timeout
* Admet rutes personalitzades a TUN
* Afegeix una opció per personalitzar els bytes reservats de WireGuard
* Separa bind_address en dos camps per a IPv4 i IPv6
* Admet ShadowTLS v1 i v2

#### 1.1-rc1

* Corregeix la configuració TLS del servidor h2
* Corregeix un tancament inesperat en introduir un mètode incorrecte a l’entrada multiusuari de Shadowsocks
* Corregeix l’escolta UDP
* Corregeix la comprovació de paquets no vàlids al macOS

#### 1.1-beta18

* Reforça la defensa del servidor ShadowTLS contra el sondeig actiu **1**

**1**:

S’ha eliminat l’opció `fallback_after`.

#### 1.1-beta17

* Corregeix el servidor ShadowTLS **1**

*1*:

S’ha afegit l’opció [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Admet el nou termini d’x/h2
* Corregeix la còpia per canonada
* Corregeix el desxifratge de paquets xplus
* Corregeix la coincidència per nom de procés al macOS Ventura
* Corregeix el manteniment de les connexions de smux
* Corregeix la memòria intermèdia de les peticions de VMess
* Corregeix el transport h2c
* Corregeix GeoIP a Tor
* Corregeix la connexió UDP del client de multiplexació
* Corregeix l’estratègia predeterminada del transport DNS

#### 1.1-beta16

* Millora el servidor ShadowTLS
* Corregeix l’estratègia predeterminada del transport DNS
* Actualitza uTLS a v1.2.0

#### 1.1-beta15

* Admet el nou termini d’x/h2
* Corregeix la connexió UDP del client de multiplexació
* Corregeix la memòria intermèdia de DNS
* Corregeix els reintents de DNS sobre QUIC
* Corregeix la creació de la configuració TLS
* Corregeix l’ALPN de WebSocket
* Corregeix GeoIP a Tor

#### 1.1-beta14

* Admet diversos usuaris a l’entrada Hysteria **1**
* Admet clients TLS personalitzats al gRPC estàndard
* Corregeix el manteniment de les connexions de smux
* Corregeix la memòria intermèdia de les peticions de VMess
* Corregeix el comportament predeterminat del servidor DNS local
* Corregeix el transport h2c

*1*:

El camp `users` substitueix els camps `auth` i `auth_str`.

#### 1.1-beta13

* Afegeix una opció per personalitzar el nombre de processos de treball de la sortida WireGuard
* Separa bind_address en dos camps per a IPv4 i IPv6
* Trasllada la gestió de WFP a l’encaminament estricte
* Corregeix un pànic en tancar la sortida WireGuard
* Corregeix la coincidència per nom de procés al macOS Ventura
* Corregeix la migració de connexions QUIC gràcies a @HyNetwork
* Corregeix la gestió de l’SNI del client QUIC gràcies a @HyNetwork

#### 1.1-beta12

* Corregeix la configuració d’uTLS
* Actualitza quic-go a v0.30.0
* Actualitza cloudflare-tls a go1.18.7

#### 1.1-beta11

* Afegeix una opció per personalitzar els bytes reservats de WireGuard
* Corregeix ShadowTLS v2
* Corregeix el transport DNS h3
* Corregeix la còpia per canonada
* Corregeix el desxifratge de paquets xplus
* Corregeix l’API de V2Ray
* Silencia l’error de manca de xarxa
* Millora el transport DNS local

#### 1.1-beta10

* Afegeix l’opció d’escolta [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Admet [rutes personalitzades](/configuration/inbound/tun#inet4_route_address) a TUN **1**
* Corregeix el monitor d’interfícies
* Corregeix l’espai reservat per a les capçaleres de WebSocket
* Corregeix la negociació d’uTLS
* Corregeix la sortida SSH
* Corregeix la detecció de missatges ClientHello fragmentats de QUIC
* Corregeix DF a Hysteria
* Corregeix un desbordament a Naive
* Comprova la destinació abans d’establir la connexió UDP
* Actualitza uTLS a v1.1.5
* Actualitza tfo-go a v2.0.2
* Actualitza fsnotify a v1.6.0
* Actualitza grpc a v1.50.1

*1*:

S’ha eliminat `strict_route` al Windows.

#### 1.0.6

* Corregeix la sortida SSH
* Corregeix la detecció de missatges ClientHello fragmentats de QUIC
* Corregeix un desbordament a Naive
* Comprova la destinació abans d’establir la connexió UDP

#### 1.1-beta9

* Corregeix l’encaminament al Windows **1**
* Afegeix l’[API d’estadístiques de V2Ray](/configuration/experimental/v2ray-api/)
* Admet ShadowTLS v2 **2**
* Correccions i millores

**1**:

* Corregeix una fuita de DNS causada pel [comportament habitual de la resolució DNS amb diverses interfícies de xarxa](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) del Windows
* Buida la memòria cau DNS del Windows en iniciar i tancar el programa

**2**:

Consulta [Entrada ShadowTLS](/configuration/inbound/shadowtls#version) i [Sortida ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Corregeix fuites en tancar
* Millora l’escriptura de WebSocket
* Millora l’escriptura de respostes de TProxy
* Millora el processament de 4in6
* Corregeix els connectors de Shadowsocks
* Corregeix l’absència de l’adreça d’origen a la connexió de transport
* Corregeix la connexió de sortida SOCKS5 amb noms de domini complets
* Corregeix la lectura de l’adreça d’origen de grpc-go

#### 1.0.5

* Corregeix l’absència de l’adreça d’origen a la connexió de transport
* Corregeix la connexió de sortida SOCKS5 amb noms de domini complets
* Corregeix la lectura de l’adreça d’origen de grpc-go

#### 1.1-beta7

* Admet la multiplexació de V2Ray i XUDP a l’entrada VMess
* Admet XUDP a la sortida VMess
* Desactiva DF per defecte a la sortida directa
* Corregeix errors de la versió 1.1-beta6

#### 1.1-beta6

* Afegeix la [sortida URLTest](/configuration/outbound/urltest/)
* Corregeix errors de la versió 1.1-beta5

#### 1.1-beta5

* Mostra les etiquetes a l’ordre version
* Redirigeix la salutació de Clash a la interfície externa
* Trasllada la implementació de ShadowsocksR a Clash
* Fa que gVisor sigui opcional **1**
* Reestructura el codi per utilitzar miekg/dns
* Reestructura el control de vinculació
* Corregeix la compilació amb go1.18
* Corregeix store-selected de Clash
* Corregeix el tancament de connexions gRPC
* Corregeix la lògica de coincidència de les regles de port
* Corregeix el tipus de servidor intermediari a l’API de Clash

*1*:

L’etiqueta de compilació `with_gvisor` substitueix `no_gvisor`.

La pila predeterminada de TUN passa a ser system.

#### 1.0.4

* Corregeix el tancament de connexions gRPC
* Corregeix la lògica de coincidència de les regles de port
* Corregeix el tipus de servidor intermediari a l’API de Clash

#### 1.1-beta4

* Incorpora els [connectors de Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs i v2ray-plugin
* Afegeix la [sortida ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Afegeix la [sortida VLESS i XUDP](/configuration/outbound/vless/)
* Omet l’espera de la resposta de negociació TCP d’Hysteria
* Corregeix el client SOCKS4
* Corregeix l’entrada Hysteria
* Corregeix les escriptures simultànies

#### 1.0.3

* Corregeix el client SOCKS4
* Corregeix l’entrada Hysteria
* Corregeix les escriptures simultànies

#### 1.1-beta3

* Corregeix l’ús d’un client TLS personalitzat al client HTTP/2
* Corregeix errors de la versió 1.1-beta2

#### 1.1-beta2

* Afegeix el mode Clash i la persistència **1**
* Admet ECH de TLS i uTLS a les opcions del TLS de sortida **2**
* Corregeix les peticions SOCKS4
* Corregeix el processament de resultats DNS buits

*1*:

Ara es pot canviar de mode amb l’API de Clash i s’admet `store-selected`. Consulta [Experimental](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) és una extensió TLS que permet al client xifrar la primera part del missatge ClientHello. Consulta [TLS#ECH](/configuration/shared/tls/#camps-ech-ech-fields).

uTLS és una bifurcació de “crypto/tls” que protegeix contra la identificació per l’empremta del ClientHello. Consulta [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Corregeix les peticions SOCKS4
* Corregeix el processament de resultats DNS buits

#### 1.1-beta1

* Admet l’ús amb VpnService de l’Android **1**
* Admet TUN a la sortida WireGuard **2**
* Afegeix la pila del sistema per a TUN **3**
* Afegeix un filtre de comentaris per a la configuració **4**
* Afegeix una opció per fer que la capçalera del protocol PROXY sigui opcional
* Admet el tancament unidireccional a smux
* Activa DF per defecte a UDP **5**
* Estableix en 9000 l’MTU predeterminada de TUN
* Actualitza gVisor a 20220905.0

*1*:

En versions anteriors, la VPN de l’Android no funcionava amb TUN activat.

Ara es pot fer servir TUN sobre VPN i VPN sobre TUN. Consulta [Entrada TUN](/configuration/inbound/tun#auto_route).

*2*:

En versions anteriors, la sortida WireGuard es basava en la interfície virtual de gVisor, de rendiment inferior.

Gràcies a la compatibilitat automàtica amb la interfície del sistema, assoleix el mateix rendiment que wireguard-go.

*3*:

No depèn de gVisor i en alguns casos ofereix més rendiment.

És menys compatible i pot ser que no estigui disponible en alguns entorns.

*4*:

Ara s’admeten fitxers de configuració JSON amb comentaris.

*5*:

Ara es bloca per defecte la fragmentació UDP.

Tant shadowsocks-libev com shadowsocks-rust i quic-go desactiven la segmentació per defecte.

Consulta [Camps de connexió](/configuration/shared/dial#udp_fragment) i [Camps d’escolta](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Corregeix la coincidència d’adreces 4in6 a ip_cidr
* Corregeix un error de format del nivell de registre a l’API de Clash
* Corregeix un problema de tipus de servidor intermediari desconegut a l’API de Clash

#### 1.0

* Corregeix la reconnexió de WireGuard
* Corregeix l’entrada Naive
* Corregeix el missatge d’error de format JSON
* Corregeix el processament del senyal de finalització de VMess
* Corregeix un error de flux d’Hysteria
* Corregeix el tancament del component d’escolta quan falla proxyproto

#### 1.0-rc1

* Corregeix l’escriptura de la marca de temps al registre
* Corregeix l’escriptura de zeros
* Corregeix l’establiment de connexions en paral·lel a la sortida directa
* Corregeix l’escriptura UDP de Trojan
* Corregeix l’encaminament DNS
* Admet atributs a Geosite
* Actualitza la documentació dels [camps de connexió](/configuration/shared/dial/)

#### 1.0-beta3

* Admet [entrades encadenades](/configuration/shared/listen#detour)
* Afegeix l’element de regla process_path
* Admet la redirecció al macOS
* Afegeix l’[entrada](/configuration/inbound/shadowtls/), la [sortida](/configuration/outbound/shadowtls/) i [exemples](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) de ShadowTLS
* Corregeix la cerca de paquets de l’Android per a usuaris que no són el propietari
* Corregeix la condició del tipus de socksaddr
* Corregeix l’estat de les sessions de smux
* Reestructura la documentació de les entrades i sortides
* Correccions menors

#### 1.0-beta2

* Afegeix l’opció strict_route a l’[entrada TUN](/configuration/inbound/tun#strict_route)
* Admet packetaddr a la [sortida VMess](/configuration/outbound/vmess/#packet_encoding)
* Afegeix una implementació alternativa de gRPC amb més rendiment
* Afegeix una [imatge de Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Corregeix la substitució de la destinació durant la detecció de protocols

#### 1.0-beta1

* Primera versió

##### 2022/08/26

* Corregeix l’encaminament IPv6 al Linux
* Corregeix la lectura de missatges DNS

##### 2022/08/25

* Fa que VMess utilitzi zero en lloc d’auto quan TLS està activat
* Afegeix una alternativa per a l’ALPN a Trojan
* Millora la regla ip_cidr
* Corregeix el format de bind_address
* Corregeix la gestió de respostes comprimides al servidor intermediari HTTP
* Corregeix l’encaminament de connexions

##### 2022/08/24

* Corregeix el farciment de Naive
* Corregeix el camí de cerca a Unix
* Corregeix el tancament de connexions no dúplex
* Admet EAB a ACME
* Corregeix el tancament prematur al Windows i la captura de qualsevol error
* Primera traducció de la documentació al xinès simplificat (zh-CN)

##### 2022/08/23

* Admet el [transport de V2Ray](/configuration/shared/v2ray-transport/) a VMess i Trojan
* Permet peticions HTTP sense xifrar a l’entrada Naive (ara es pot utilitzar amb nginx)
* Admet el protocol PROXY
* Allibera memòria després de l’inici
* Analitza X-Forward-For a les peticions HTTP
* Gestiona el senyal SIGHUP

##### 2022/08/22

* Permet configurar l’estratègia de cada [servidor DNS](/configuration/dns/server/)
* Afegeix l’adreça de vinculació a les opcions de sortida

##### 2022/08/21

* Afegeix la [sortida Tor](/configuration/outbound/tor/)
* Afegeix la [sortida SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Intenta extreure l’adreça IP del camp FQDN de socksaddr
* Corregeix la lectura de paquets a l’Android 12
* Corregeix l’encaminament en alguns dispositius Android
* Millora el cercador de processos del Linux
* Corregeix l’escriptura de peticions d’autenticació SOCKS5 amb nom d’usuari i contrasenya
* Evita vincular a una interfície les connexions amb destinació privada
* Afegeix una [alternativa per a les connexions de Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Afegeix l’[entrada](/configuration/inbound/hysteria/) i la [sortida](/configuration/outbound/hysteria/) d’Hysteria
* Afegeix l’[emissor de certificats TLS d’ACME](/configuration/shared/tls/)
* Permet llegir la configuració de l’entrada estàndard (-c stdin)
* Actualitza gVisor a 20220815.0

##### 2022/08/18

* Corregeix la cerca de processos amb la pila lwIP
* Corregeix un tancament inesperat del servidor Shadowsocks
* Corregeix un tancament inesperat de TUN a Darwin
* Corregeix l’escriptura del registre en un fitxer

##### 2022/08/17

* Millora els transports DNS asíncrons

##### 2022/08/16

* Afegeix l’element ip_version a les regles d’encaminament i DNS
* Afegeix la sortida [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Admet regles d’UID, d’usuari de l’Android i de paquet a l’encaminament de [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Corregeix les escriptures DNS simultànies

##### 2022/08/12

* Millores de rendiment
* Afegeix l’opció UoT a la sortida [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Afegeix l’opció UoT a la sortida [Shadowsocks](/configuration/outbound/shadowsocks/) i admet UoT a totes les entrades

##### 2022/08/10

* Afegeix l’entrada [Naive](/configuration/inbound/naive/) amb totes les funcions
* Corregeix l’opció de servidor DNS predeterminat [#9] gràcies a iKirby

##### 2022/08/09

No hi ha cap registre de canvis anterior.

[#9]: https://github.com/SagerNet/sing-box/pull/9
