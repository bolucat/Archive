---
title: Registro delle modifiche
---

#### 1.15.0-beta.1

* Aggiunto il supporto per client e server IKEv2 **1**
* Migliorata l’interoperabilità del client MASQUE **2**
* Correzioni e miglioramenti

**1**:

I nuovi endpoint [Client IKEv2](/configuration/endpoint/ikev2-client/) e [Server IKEv2](/configuration/endpoint/ikev2-server/) consentono di usare VPN IKEv2/IPsec. Il nuovo [server DNS IKEv2](/configuration/dns/server/ikev2/) usa le impostazioni DNS fornite dal server VPN.

**2**:

Il [client MASQUE](/configuration/endpoint/masque-client/) ora supporta indirizzi statici per il tunnel e nuove opzioni di protocollo per la compatibilità con un maggior numero di server.

#### 1.15.0-alpha.18

* Aggiunto il supporto per la riautenticazione dell’endpoint Tailscale **1**
* Correzioni e miglioramenti

**1**:

Ora puoi autenticare di nuovo un endpoint [Tailscale](/configuration/endpoint/tailscale/) senza disconnetterti, tramite i client grafici, la Dashboard o il comando `sing-box api tailscale reauthenticate`.

#### 1.14.9

* Le build per iOS e tvOS distribuite tramite l’App Store ora rifiutano `tun.loopback_address`
* Correzioni e miglioramenti

#### 1.15.0-alpha.17

* Aggiornato tailscale alla versione v1.106.3
* Correzioni e miglioramenti

#### 1.14.8

* Correzioni e miglioramenti

#### 1.15.0-alpha.16

* Correzioni e miglioramenti

#### 1.14.7

* Correzioni e miglioramenti

#### 1.15.0-alpha.15

* Correzioni e miglioramenti

#### 1.14.6

* Correzioni e miglioramenti

#### 1.15.0-alpha.14

* Rimosso il supporto per go1.25 **1**
* Risolto il conflitto tra il pacchetto del client desktop per Linux e quello della CLI **2**
* Aggiornato quic-go alla versione v0.66.0
* Aggiornato tailscale alla versione v1.106.1
* Correzioni e miglioramenti

**1**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.15.0 è necessario almeno Go 1.26.11.

**2**:

Il pacchetto del [client desktop](/clients/desktop/) per Linux (`SFL`) è stato rinominato da `sing-box` a `sfl` e non installa più `/usr/bin/sing-box`. Se usi già SFL, devi rimuovere il vecchio pacchetto `sing-box` una sola volta prima di installare quello nuovo (i dati del demone in `/var/lib/sing-box-daemon` vengono conservati).

#### 1.14.5

* Aggiornato NaiveProxy alla versione 154.0.8037.49-2
* Risolto il conflitto tra il pacchetto del client desktop per Linux e quello della CLI **1**
* Correzioni e miglioramenti

**1**:

Il pacchetto del [client desktop](/clients/desktop/) per Linux (`SFL`) è stato rinominato da `sing-box` a `sfl` e non installa più `/usr/bin/sing-box`. Se usi già SFL, devi rimuovere il vecchio pacchetto `sing-box` una sola volta prima di installare quello nuovo (i dati del demone in `/var/lib/sing-box-daemon` vengono conservati).

#### 1.15.0-alpha.13

* Correzioni e miglioramenti

#### 1.14.4

* Correzioni e miglioramenti

#### 1.15.0-alpha.12

* Correzioni e miglioramenti

#### 1.15.0-alpha.11

* Correzioni e miglioramenti

#### 1.14.3

* Correzioni e miglioramenti

#### 1.15.0-alpha.10

* Correzioni e miglioramenti

#### 1.15.0-alpha.9

* Aggiornato NaiveProxy alla versione 154.0.8037.49-2
* Correzioni e miglioramenti

#### 1.15.0-alpha.8

* Aggiunti gli elementi di regola `dns_server_address` e `dns_search_domain` **1**
* Correzioni e miglioramenti

**1**:

Consentono di verificare la corrispondenza degli indirizzi dei server e dei domini di ricerca che i server DNS ottengono dal sistema, da DHCP o dalla VPN.

Vedi [Regola di instradamento](/configuration/route/rule/#dns_server_address) e [Regola DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Correzioni e miglioramenti

#### 1.15.0-alpha.7

* Aggiunto il supporto per client e server MASQUE **1**
* Aggiunto il supporto per HTTP/2, HTTP/3 e UDP al proxy HTTP **2**
* Aggiunto il supporto per il pinning dell’intero certificato in TLS **3**
* Correzioni e miglioramenti

**1**:

I nuovi endpoint [Client MASQUE](/configuration/endpoint/masque-client/) e [Server MASQUE](/configuration/endpoint/masque-server/) offrono funzionalità di proxy IP su HTTP (CONNECT-IP) con supporto per HTTP/1.1, HTTP/2 e HTTP/3, l’assegnazione degli indirizzi e l’annuncio delle rotte. Possono usare lo stack di rete interno o un’interfaccia TUN di sistema.

**2**:

L’implementazione del proxy HTTP è stata riscritta. Gli inbound e gli outbound HTTP ora supportano HTTP/2, HTTP/3 e il proxy UDP tramite CONNECT-UDP.

Gli outbound HTTP ora usano HTTP/2 per impostazione predefinita e passano automaticamente a HTTP/1.1 se necessario. Le configurazioni che usano `path` o l’intestazione `Host` continuano a usare HTTP/1.1. Puoi abilitare HTTP/3 con l’opzione `version`.

Il termine “VPN MASQUE” indica in genere CONNECT-IP. La combinazione di CONNECT e CONNECT-UDP è invece un’estensione delle funzionalità del proxy HTTP. L’IETF raggruppa CONNECT-UDP e CONNECT-IP sotto il nome di [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Il metodo CONNECT tradizionale per il proxy TCP non è di per sé un protocollo MASQUE.

Vedi [Inbound HTTP](/configuration/inbound/http/) e [Outbound HTTP](/configuration/outbound/http/).

**3**:

Le nuove opzioni TLS `certificate_sha256` e `client_certificate_sha256` consentono di fissare l’hash SHA-256 dell’intero certificato e si aggiungono alle opzioni di pinning della chiave pubblica già disponibili.

Vedi [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Correzioni e miglioramenti

#### 1.15.0-alpha.5

* Aggiunto il supporto per Tailcat **1**
* Correzioni e miglioramenti

**1**:

[Tailcat](https://github.com/tailscale/tailcat) usa il piano dati di Tailscale senza il relativo piano di controllo. I tunnel WireGuard punto a punto vengono stabiliti tramite DERP e supportano l’attraversamento del NAT.

Vedi [Inbound Tailcat](/configuration/inbound/tailcat/) e [Outbound Tailcat](/configuration/outbound/tailcat/).

Il servizio DERP può verificare i client Tailcat con le nuove opzioni `verify_client_inbound` e `verify_client_key`. Vedi [Servizio DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Correzioni e miglioramenti

#### 1.14.1

* Correzioni e miglioramenti

#### 1.15.0-alpha.3

* Prestazioni di TUN notevolmente migliorate grazie a un nuovo stack TCP/IP **1**
* Correzioni e miglioramenti

**1**:

A partire da sing-box 1.15.0, sing-tun usa il proprio stack TCP/IP, con notevoli miglioramenti rispetto a tutte le implementazioni precedenti in termini di prestazioni di picco, efficienza energetica e utilizzo della memoria. Rimuovi l’opzione `stack` per usarlo.

L’opzione `stack` è deprecata e verrà rimossa in sing-box 1.17.0. Vedi [Migrazione](/migration/#migrazione-dello-stack-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Implementato il supporto completo per `auto_redirect` su Android **1**
* Aggiunta l’opzione `on_demand` per gli endpoint **2**
* Aggiunto il buffering delle scritture nel file di cache **3**
* Correzioni e miglioramenti

**1**:

Android ora supporta pienamente `auto_redirect` tramite il servizio root del client grafico o una shell con privilegi di root.

Vedi [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Consente di disconnettere l’endpoint quando necessario.

Vedi [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Client OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) e [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Vedi [File di cache](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Modifiche principali dalla versione 1.13

* I client per iOS e tvOS sono di nuovo disponibili sull’[App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Aggiunto il supporto per client e server OpenVPN **2**
* Aggiunto il supporto per il client OpenConnect **3**
* Aggiunto il supporto per il protocollo Snell **4**
* Aggiunto il supporto per l’inoltro a livello 3 e l’outbound bridge **5**
* Aggiunto il supporto per gli spazi dei nomi di rete **6**
* Introdotti il servizio API di sing-box, la Dashboard e il controllo remoto **7**
* Aggiunto il comando `api` **8**
* Aggiunti i servizi USB/IP **9**
* Aggiunti il servizio Hysteria Realm e il supporto per l’attraversamento del NAT in Hysteria2 **10**
* Aggiunti a Hysteria2 l’imitazione dell’impronta QUIC di Chrome, il profilo BBR, la variazione casuale dell’intervallo di cambio porta e l’offuscamento gecko **11**
* Aggiunti l’azione `evaluate` per le regole DNS, i campi di corrispondenza della risposta e la valutazione in parallelo delle risposte DNS **12**
* `ip_version` e `query_type` ora si applicano anche alle risoluzioni DNS interne **13**
* Corretta la gestione dei casi in cui i criteri di corrispondenza dei set di regole erano indefiniti **14**
* Aggiunta la cache DNS ottimistica **15**
* Aggiunte opzioni per il timeout delle query DNS **16**
* Aggiunti il server DNS mDNS e l’elemento `preferred_by` delle regole DNS **17**
* Aggiunti gli elementi di regola `source_mac_address` e `source_hostname` **18**
* Resa configurabile la modalità DNS di TUN e abilitata per impostazione predefinita l’intercettazione delle richieste DNS dell’interfaccia **19**
* Aggiunte nuove opzioni per il NAT UDP **20**
* Aggiunto il supporto per `sniff` in fase di pre-match **21**
* Unificato il client HTTP **22**
* Unificati i parametri HTTP/2 e QUIC **23**
* Riorganizzato il supporto per ACME integrandolo nel sistema dei provider di certificati **24**
* Aggiunti i provider di certificati Cloudflare Origin CA e Tailscale **25**
* Aggiunto lo spoofing TLS **26**
* Aggiunti i motori TLS di Windows e Apple e il motore HTTP di Apple **27**
* Aggiunto il supporto per il server SSH di Tailscale e per Taildrop **28**
* Aggiunto il supporto per JSON Schema **29**
* Aggiunto il supporto per più tag e per `initial_path` nei set di regole **30**
* Aggiunto l’elemento `package_name_regex` alle regole di instradamento, DNS e headless
* Aggiunti gli elementi `query_client_subnet` e `query_dnssec` alle regole DNS e l’opzione `remove_client_subnet` alle relative azioni
* Aggiunte opzioni per gli algoritmi di cifratura, MAC e scambio di chiavi dell’outbound SSH
* Aggiunto l’inbound cloudflared
* Aggiunte le opzioni `include_mac_address` e `exclude_mac_address` per TUN
* Aggiunta l’opzione TLS `handshake_timeout`
* Aggiunte le opzioni `listen_port` e `accept_search_domain` per Tailscale
* I commenti vengono mantenuti durante la formattazione
* Rimosse le [funzionalità deprecate](/deprecated/) come concordato
* Introdotto [sing-box per desktop](/clients/desktop/) per Windows e Linux **31**
* Aggiunta una versione per dispositivi iOS con jailbreak **32**
* Migliorato il sistema di aggiornamento e aggiunti il completamento nell’editor JSON, il resoconto sui consumi energetici e la crittografia dei resoconti esportati nei client per le piattaforme Apple, Android e desktop
* Aggiunti i canali di rilascio beta, testing e oldstable per i pacchetti Linux e Docker **33**
* Rimosso il supporto per go1.24 **34**
* Aggiornato quic-go alla versione v0.61.0
* Aggiornato gVisor alla versione 20260727.0
* Aggiornato Tailscale alla versione v1.102.1
* Aggiornato uTLS alla versione v1.8.7
* Aggiornato NaiveProxy alla versione v150.0.7871.63-2

**1**:

I client per le piattaforme Apple sono stati trasferiti a un nuovo account sviluppatore Apple. I client per iOS e tvOS sono di nuovo disponibili sull’App Store con il nome sing-box MT. Se usi la versione precedente dell’App Store (sing-box VT), devi installare la nuova app.

A causa delle restrizioni sulle autorizzazioni, SFM non è più disponibile sul Mac App Store. Usa la [versione autonoma](/clients/apple/#download-versione-standalone-per-macos-download-macos-standalone-version). I profili e le impostazioni dell’app precedente non vengono trasferiti. Vedi [Migrazione](/migration/#migrazione-dei-dati-del-client-standalone-macos-migrate-the-macos-standalone-client-data).

**2**:

I nuovi endpoint [Client OpenVPN](/configuration/endpoint/openvpn-client/) e [Server OpenVPN](/configuration/endpoint/openvpn-server/) sono compatibili con i client e i server OpenVPN standard. Supportano la modalità con chiave statica, i cifrari e gli algoritmi di digest legacy, le verifiche dei certificati compatibili con OpenVPN e le opzioni per l’indirizzamento dei tunnel, il calcolo dell’MSS, le finestre di protezione dagli attacchi replay, i timer e la rinegoziazione TLS. Il nuovo [server DNS OpenVPN](/configuration/dns/server/openvpn/) usa le opzioni DNS inviate dai server OpenVPN. L’autenticazione interattiva del client è disponibile tramite i client grafici di sing-box e la [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Il nuovo endpoint [Client OpenConnect](/configuration/endpoint/openconnect/) supporta i server VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure e Juniper Network Connect. Supporta inoltre l’accesso Single Sign-On (SSO) per AnyConnect, le sessioni di autenticazione esistenti, l’autenticazione Bearer OIDC, la compressione AnyConnect e la verifica dell’host Fortinet tramite [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Il nuovo [server DNS OpenConnect](/configuration/dns/server/openconnect/) usa i resolver per lo split DNS inviati dal server. L’autenticazione interattiva è disponibile tramite i client grafici di sing-box e la [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge ritiene che mantenere chiuso il codice sorgente di [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) e limitarne la diffusione possa renderlo irriconoscibile, ma nel 2026 questo è ormai impossibile. Snell conserva vantaggi che altri protocolli con traffico apparentemente casuale non offrono, come il supporto per il multiplexing con semantica TCP completa e la varietà delle caratteristiche del traffico. Per evitare di reinventare la ruota, [lo abbiamo implementato in Go](https://github.com/SagerNet/sing-snell) con tutte le funzionalità tranne il proxy QUIC della v5, un comportamento il più possibile fedele all’implementazione ufficiale e prestazioni almeno equivalenti.

Vedi [Inbound Snell](/configuration/inbound/snell/) e [Outbound Snell](/configuration/outbound/snell/).

**5**:

Grazie al supporto per il proxy ICMP introdotto in sing-box 1.13.0, ora è possibile inoltrare il traffico TCP e UDP dagli inbound di livello 3 (TUN, WireGuard e Tailscale) direttamente agli endpoint WireGuard e Tailscale a livello 3, senza conversione dal livello 3 al livello 4.

Il nuovo outbound [`bridge`](/configuration/outbound/bridge/) è l’equivalente di `direct` a livello 3. Inoltra il traffico di livello 3 (TCP, UDP e ICMP) da un’interfaccia TUN o da altri endpoint di livello 3 direttamente su un’interfaccia di rete. Richiede privilegi elevati ed è supportato su Linux, macOS, Windows (tramite WinDivert), Android con accesso root e iOS con jailbreak. Funziona anche con l’elemento [`preferred_by`](/configuration/route/rule/#preferred_by) delle regole di instradamento.

Vedi [Corrispondenza preliminare (pre-match)](/configuration/shared/pre-match/).

**6**:

La nuova opzione [`network_namespaces`](/configuration/network-namespace/) definisce gli spazi dei nomi di rete Linux per gli inbound e gli outbound. Puoi farvi riferimento tramite tag nel nuovo campo [`netns`](/configuration/inbound/tun/#netns) di TUN e nei campi `netns` già disponibili nelle opzioni di [ascolto](/configuration/shared/listen/#netns) e di [connessione](/configuration/shared/dial/#netns).

Il tipo [`unshare`](/configuration/network-namespace/unshare/) crea lo spazio dei nomi all’avvio senza richiedere privilegi di root. Un’istanza di sing-box senza privilegi di root può fornire un’interfaccia TUN (con `auto_route` e `auto_redirect`) all’interno di uno spazio dei nomi a cui puoi accedere con `nsenter`.

**7**:

Il nuovo [servizio API di sing-box](/configuration/service/api/) è un server gRPC che consente di monitorare e controllare l’istanza di sing-box in esecuzione. Espone la stessa interfaccia usata in locale dai client grafici per lo stato del servizio, i log, i gruppi di outbound (selezione e test degli URL), la modalità Clash, il monitoraggio delle connessioni e strumenti come i test di qualità della rete, i test STUN e le operazioni di Tailscale. Con l’opzione [`dashboard`](/configuration/service/api/#dashboard) può anche scaricare, aggiornare e distribuire [sing-box-dashboard](/configuration/service/api/#dashboard) direttamente sulla propria porta di ascolto.

I client grafici possono controllare istanze remote di sing-box che eseguono il servizio API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) è un nuovo client web per il servizio API che offre un’esperienza d’uso pressoché identica a quella dei client grafici. Un’istanza pubblica è disponibile all’indirizzo <http://sing-box-dashboard.sagernet.org> (indirizzo breve dash.sing-box.app).

**8**:

Il nuovo comando `sing-box api` è un client da riga di comando per il [servizio API](/configuration/service/api/) e offre le stesse operazioni disponibili nei client grafici e nella Dashboard.

**9**:

I nuovi servizi [Server USB/IP](/configuration/service/usbip-server/) e [Client USB/IP](/configuration/service/usbip-client/) esportano e importano dispositivi USB tramite il protocollo [USB/IP](https://usbip.sourceforge.net/). Si basano su [sing-usbip](https://github.com/SagerNet/sing-usbip), che aggiunge il collegamento a caldo mantenendo l’interoperabilità con lo standard USB/IP. L’esportazione dei dispositivi locali selezionati nella configurazione (`provider: default`) avviene tramite la CLI su Linux, Windows e macOS e richiede privilegi elevati (su macOS occorre anche una build con CGO e la disattivazione di System Integrity Protection). Con `provider: dynamic`, i client grafici o la [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) forniscono i dispositivi in fase di esecuzione tramite il servizio API.

**10**:

Il nuovo [servizio Hysteria Realm](/configuration/service/hysteria-realm/) è un servizio di rendezvous per l’attraversamento del NAT con Hysteria2. I server Hysteria2 dietro NAT si registrano nel realm tramite il nuovo campo [`realm`](/configuration/inbound/hysteria2/#realm) dell’inbound e i client si connettono ai server attraverso il realm tramite il nuovo campo [`realm`](/configuration/outbound/hysteria2/#realm) dell’outbound. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) limita le connessioni al realm a un’unica versione di IP e [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mantiene una mappatura delle porte UDP sul gateway locale tramite UPnP o NAT-PMP.

**11**:

Per impostazione predefinita, le connessioni del client Hysteria2 ora imitano l’handshake QUIC di Chrome, rendendo più difficile identificare il traffico dall’impronta dell’handshake. Poiché Chrome non dichiara di supportare Ed25519, l’handshake con i server che usano certificati Ed25519 non riesce. Vedi [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Aggiunti anche [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) e un nuovo tipo di offuscamento del traffico QUIC, `gecko`, che affianca `salamander` e consente di configurare [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) e [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

I campi di corrispondenza della risposta ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) e [`response_extra`](/configuration/dns/rule/#response_extra)) verificano la risposta DNS valutata. Il nuovo campo [`match_response`](/configuration/dns/rule/#match_response) ne abilita l’uso e una precedente azione [`evaluate`](/configuration/dns/rule_action/#evaluate) di una regola DNS li popola. Un’azione [`respond`](/configuration/dns/rule_action/#respond) può anche restituire direttamente la risposta valutata.

`evaluate` può assegnare un `tag` a ciascuna risposta, consentendo di conservare più risposte valutate e selezionarle con regole `match_response` che specificano il tag. Il nuovo campo [`race`](/configuration/dns/rule_action/#race) consente di valutare in parallelo le regole che dipendono dalle risposte. Si applica la prima regola che trova una corrispondenza e le altre query vengono annullate. L’opzione `speculative` può avviare le query `evaluate` e `route` mentre la valutazione delle regole in parallelo è ancora in corso.

Sono quindi deprecati i campi legacy di filtro degli indirizzi nelle regole DNS (`ip_cidr` e `ip_is_private` senza `match_response`), l’opzione legacy `strategy` delle azioni delle regole DNS e l’elemento legacy `rule_set_ip_cidr_accept_empty` delle regole DNS. Queste funzionalità verranno rimosse in sing-box 1.16.0. Vedi [Migrazione](/migration/#migrazione-dei-campi-di-filtro-degli-indirizzi-alla-corrispondenza-delle-risposte-migrate-address-filter-fields-to-response-matching).

**13**:

I campi `ip_version` e `query_type` delle regole DNS, insieme a `query_type` nei set di regole a cui fanno riferimento, ora si applicano a ogni valutazione delle regole DNS. Sono incluse le risoluzioni interne di domini che non specificano un server DNS (ad esempio l’azione `resolve` di una regola di instradamento senza `server` impostato). L’uso di questi campi insieme a uno dei campi DNS legacy deprecati al punto **12** nella stessa configurazione DNS non è più supportato e viene rifiutato all’avvio. Vedi [Migrazione](/migration/#modifiche-al-comportamento-di-ip_version-e-query_type-nelle-regole-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

La verifica delle corrispondenze nei set di regole è sempre stata descritta come una verifica congiunta, in cui i campi delle regole del set vengono considerati parte della regola che lo richiama. Questa descrizione è però intuitiva solo quando il set contiene un’unica regola `default` senza `invert`. La verifica congiunta è ora limitata a questo caso. Ogni altro set richiamato viene trattato come un campo di tipo `other field` e dà esito positivo quando almeno una delle sue regole trova autonomamente una corrispondenza. Poiché nei casi interessati dalla correzione il comportamento precedente era di fatto indefinito, controintuitivo e difficile da capire, non riteniamo che la modifica interrompa la compatibilità, salvo per le configurazioni che funzionavano senza che chi le aveva scritte sapesse perché.

**15**:

La cache DNS ottimistica restituisce subito una risposta scaduta presente nella cache e la aggiorna in background, riducendo i picchi di latenza per le query ripetute. Si abilita con [`optimistic`](/configuration/dns/#optimistic) nelle opzioni DNS e può essere mantenuta tra un riavvio e l’altro con la nuova opzione [`store_dns`](/configuration/experimental/cache-file/#store_dns) del file di cache. Le azioni delle regole DNS e l’azione `resolve` delle regole di instradamento dispongono anche del campo [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) per le singole query.

Sono quindi deprecate l’opzione DNS `independent_cache` e l’opzione `store_rdrc` del file di cache (sostituita da `store_dns`). Entrambe verranno rimosse in sing-box 1.16.0. Vedi [Migrazione](/migration/#migrazione-della-cache-dns-indipendente-migrate-independent-dns-cache).

**16**:

Aggiunti [`dns.timeout`](/configuration/dns/#timeout), che puoi ridefinire per ogni query tramite l’[azione di una regola DNS](/configuration/dns/rule_action/#timeout) e l’[azione `resolve` di una regola di instradamento](/configuration/route/rule_action/#timeout), e il campo `timeout` in [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Il nuovo [server DNS mDNS](/configuration/dns/server/mdns/) invia le query in multicast sulla rete locale. Il [server DNS locale](/configuration/dns/server/local/) predefinito risolve anche `*.local.` e le zone di risoluzione inversa per gli indirizzi link-local IPv4 e IPv6. La nuova opzione [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) usa il [resolver dei dispositivi vicini](/configuration/shared/neighbor/) per rispondere alle query sui nomi host con una sola etichetta.

Il nuovo elemento [`preferred_by`](/configuration/dns/rule/#preferred_by) delle regole DNS verifica se il dominio rientra tra i nomi preferiti dai server DNS elencati. I tipi di server supportati sono `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` e `resolved`.

**18**:

Nuovi elementi di regola per identificare i dispositivi della LAN in base all’indirizzo MAC e al nome host tramite la [risoluzione dei dispositivi vicini](/configuration/shared/neighbor/). Sono supportati su Linux e macOS e nei client grafici per Android e macOS.

Vedi [Regola di instradamento](/configuration/route/rule/#source_mac_address) e [Regola DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Aggiunti [`dns_mode`](/configuration/inbound/tun/#dns_mode) e [`dns_address`](/configuration/inbound/tun/#dns_address) all’inbound TUN. La modalità predefinita `hijack` ora configura il DNS dell’interfaccia con le funzioni native della piattaforma (`systemd-resolved` su Linux, DNS per interfaccia su Windows e sulle piattaforme Apple) e attiva l’intercettazione DNS a livello di sistema (una regola `iproute2` su Linux, DNAT con nftables quando è abilitato `auto_redirect` e filtri WFP su Windows quando è abilitato `strict_route`).

**20**:

I nuovi campi [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) e [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) per il [NAT UDP](/configuration/shared/udp-nat/#udp_nat_max) configurano il comportamento della mappatura e del filtraggio NAT e il numero massimo di sessioni NAT UDP per gli inbound TUN e TProxy e per l’endpoint WireGuard.

**21**:

L’azione `sniff` ora funziona in fase di pre-match per le connessioni UDP.

Vedi [Corrispondenza preliminare (pre-match)](/configuration/shared/pre-match/#sniff).

**22**:

La nuova opzione di primo livello [`http_clients`](/configuration/shared/http-client/) definisce client HTTP riutilizzabili (motore, versione, dialer e parametri TLS, HTTP/2 e QUIC). I componenti che inviano richieste HTTP in uscita (set di regole remoti, provider di certificati ACME e Cloudflare Origin CA e `verify_client_url` di DERP) ora accettano un oggetto client HTTP inline o il tag di una voce di `http_clients` al posto dei campi di connessione e TLS definiti in precedenza in ogni componente.

[`route.default_http_client`](/configuration/route/#default_http_client) seleziona il client predefinito per i set di regole remoti. Il precedente comportamento di ripiego (uso dell’outbound predefinito quando `http_clients` è del tutto vuoto) è deprecato e verrà rimosso in sing-box 1.16.0 insieme all’opzione legacy `download_detour` dei set di regole remoti.

**23**:

I parametri [HTTP/2](/configuration/shared/http2/) e [QUIC](/configuration/shared/quic/) ora sono condivisi tra gli outbound basati su QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) e i client HTTP che usano HTTP/2 o HTTP/3.

Sono quindi deprecati i campi di ottimizzazione `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` e `disable_mtu_discovery` di Hysteria v1, che verranno rimossi in sing-box 1.16.0.

**24**:

Le opzioni ACME inline di TLS sono deprecate e sostituite dal sistema dei [provider di certificati](/configuration/shared/certificate-provider/), a cui puoi fare riferimento tramite il nuovo campo TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Il provider [ACME](/configuration/shared/certificate-provider/acme/) aggiunge le opzioni `account_key`, `key_type`, `profile` (inclusi i certificati per indirizzi IP) e `http_client`. I provider per la [challenge DNS-01](/configuration/shared/dns01_challenge/) aggiungono le opzioni `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` e `override_domain`. Vedi [Migrazione](/migration/#migrazione-di-acme-inline-al-provider-di-certificati-migrate-inline-acme-to-certificate-provider).

**25**:

Vedi [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) e [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Aggiunti i campi TLS [`spoof`](/configuration/shared/tls/#spoof) e [`spoof_method`](/configuration/shared/tls/#spoof_method) degli outbound e i campi [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) e [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) delle azioni delle regole di instradamento. Quando la funzione è abilitata, prima dell’handshake effettivo viene inviato un ClientHello fittizio con un SNI consentito per ingannare i dispositivi intermedi che filtrano il traffico in base all’SNI. Su Linux e macOS sono necessari `CAP_NET_RAW` e `CAP_NET_ADMIN` o i privilegi di root, su Windows i privilegi di amministratore (ARM64 non è supportato).

**27**:

Il nuovo valore `windows` del campo TLS [`engine`](/configuration/shared/tls/#engine) degli outbound consente di eseguire l’handshake TLS con Schannel tramite SSPI su Windows dalla build 17763 in poi.

Il nuovo valore `apple` del campo TLS `engine` degli outbound consente di eseguire l’handshake TLS tramite `Network.framework`. Il nuovo valore `apple` del [campo `engine` del client HTTP](/configuration/shared/http-client/#engine) consente di inviare le richieste HTTP tramite `NSURLSession`.

**28**:

Il nuovo campo [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) avvia un server SSH di Tailscale sulla porta 22 della tailnet. L’accesso è regolato dall’ACL SSH nella console di amministrazione di Tailscale.

Gli endpoint [Tailscale](/configuration/endpoint/tailscale/) ora supportano anche [Taildrop](https://tailscale.com/kb/1106/taildrop). I file ricevuti vengono salvati nella directory configurata con [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Puoi inviare e gestire i file tramite i client grafici, la Dashboard o il comando `sing-box api`.

**29**:

sing-box ora offre uno [schema JSON](/configuration/schema/) per la configurazione che consente il completamento e la convalida negli editor compatibili. Puoi selezionare lo schema pubblicato con la documentazione tramite il nuovo campo di primo livello `$schema`. Il nuovo comando `sing-box schema` genera uno schema corrispondente al binario corrente e ai suoi tag di compilazione.

**30**:

Il campo [`tag`](/configuration/rule-set/#tag) dei set di regole ora accetta un elenco di tag per definire contemporaneamente più set di regole che condividono le altre opzioni. Il segnaposto `{tag}` in `path` o `url` viene sostituito di volta in volta con il tag corrispondente. La nuova opzione [`initial_path`](/configuration/rule-set/#initial_path) fornisce il contenuto iniziale dei set di regole remoti.

**31**:

Il nuovo client [sing-box per desktop](/clients/desktop/) offre la stessa esperienza degli altri client grafici standard di sing-box. È disponibile per Windows 10 e versioni successive (x64 / x86 / arm64) e Linux (x64 / arm64 / armv7l) ed è distribuito tramite [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

È disponibile una nuova build del client [sing-box per Apple](/clients/apple/) per dispositivi iOS con jailbreak. È distribuita come pacchetto `.deb` per iOS 15.0 e versioni successive con jailbreak rootless su [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). A differenza delle build dell’App Store e di TestFlight, può eseguire un [server SSH di Tailscale](/configuration/endpoint/tailscale/#ssh_server) sul dispositivo e supporta la [corrispondenza per processo](/configuration/route/rule/#process_name) nelle regole di instradamento e DNS.

**33**:

I pacchetti Linux e le immagini Docker ora vengono pubblicati su quattro canali, `sing-box` / `latest` (versione stabile), `sing-box-beta` / `latest-beta` (versione preliminare del ramo stabile), `sing-box-testing` / `latest-testing` (ramo di test) e `sing-box-oldstable` / `latest-oldstable` (ramo stabile precedente).

**34**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.14.0 è necessario almeno Go 1.25.

#### 1.14.0-rc.5

* Correzioni e miglioramenti

#### 1.13.21

* Correzioni e miglioramenti

#### 1.14.0-rc.4

* Correzioni e miglioramenti

#### 1.13.20

* Correzioni e miglioramenti

#### 1.14.0-rc.2

* Trasferiti i client per le piattaforme Apple a un nuovo account sviluppatore Apple **1**
* Correzioni e miglioramenti

**1**:

Per il client autonomo per macOS, i profili e le impostazioni non vengono trasferiti. Vedi [Migrazione](/migration/#migrazione-dei-dati-del-client-standalone-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Correzioni e miglioramenti

#### 1.13.19

* Correzioni e miglioramenti

#### 1.14.0-beta.16

* Correzioni e miglioramenti

#### 1.14.0-beta.15

* Aggiunto il comando `api` **1**
* Aggiunto il supporto per Taildrop **2**
* Aggiunta l’opzione `listen_port` all’endpoint Tailscale
* Correzioni e miglioramenti

**1**:

Il nuovo comando `sing-box api` è un client da riga di comando per il [servizio API](/configuration/service/api/) e offre le stesse operazioni disponibili nei client grafici e nella Dashboard.

**2**:

Gli endpoint [Tailscale](/configuration/endpoint/tailscale/) ora supportano [Taildrop](https://tailscale.com/kb/1106/taildrop), la funzione di condivisione dei file di Tailscale. I file ricevuti vengono salvati nella directory configurata con la nuova opzione [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` per impostazione predefinita). Puoi inviare e gestire i file tramite i client grafici, la Dashboard o il nuovo comando `sing-box api`.

#### 1.14.0-beta.14

* Correzioni e miglioramenti

#### 1.13.18

* Aggiornato naiveproxy alla versione v150.0.7871.63-1
* Correzioni e miglioramenti

#### 1.14.0-beta.10

* Correzioni e miglioramenti

#### 1.14.0-beta.7

* Aggiunta a Hysteria2 l’imitazione dell’impronta QUIC di Chrome **1**
* Aggiornato quic-go alla versione v0.61.0
* Aggiornato tailscale alla versione v1.102.1
* Aggiornato gvisor alla versione 20260727.0
* Correzioni e miglioramenti

**1**:

Per impostazione predefinita, le connessioni del client Hysteria2 ora imitano l’handshake QUIC di Chrome, rendendo più difficile identificare il traffico dall’impronta dell’handshake. Poiché Chrome non dichiara di supportare Ed25519, l’handshake con i server che usano certificati Ed25519 non riesce. Vedi [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Per impostazione predefinita, le richieste AnyTLS non includono più i metadati del client **1**
* Aggiornato naiveproxy alla versione v150.0.7871.63-1
* Correzioni e miglioramenti

**1**:

Abbiamo scoperto che l’implementazione del client AnyTLS invia metadati che **il server open source non usa**. Ci è stato segnalato che alcuni fornitori li usano per profilare e discriminare gli utenti. Ora li lasciamo vuoti per impostazione predefinita e ti permettiamo di personalizzarli. Vedi [Metadati del client AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Per impostazione predefinita, le richieste AnyTLS non includono più i metadati del client **1**
* Correzioni e miglioramenti

**1**:

Abbiamo scoperto che l’implementazione del client AnyTLS invia metadati che **il server open source non usa**. Ci è stato segnalato che alcuni fornitori li usano per profilare e discriminare gli utenti. Ora li lasciamo vuoti per impostazione predefinita e ti permettiamo di personalizzarli. Vedi [Metadati del client AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Correzioni e miglioramenti

#### 1.13.15

* Correzioni e miglioramenti

#### 1.14.0-beta.2

* Aggiunto il supporto per [JSON Schema](/configuration/schema/) **1**
* Correzioni e miglioramenti

**1**:

sing-box ora offre uno schema JSON per la configurazione che consente il completamento e la convalida negli editor compatibili. Puoi selezionare lo schema pubblicato con la documentazione tramite il nuovo campo di primo livello `$schema`. Il nuovo comando `sing-box schema` genera uno schema corrispondente al binario corrente e ai suoi tag di compilazione.

Abbiamo anche migliorato l’esperienza d’uso dell’editor JSON nei client grafici per macOS, Android, Windows e Linux e aggiunto il supporto per il completamento basato sullo schema.

#### 1.14.0-beta.1

* Corretta la gestione dei casi in cui i criteri di corrispondenza dei set di regole erano indefiniti **1**
* Aggiunto il supporto per la valutazione in parallelo delle risposte DNS **2**
* Correzioni e miglioramenti

**1**:

La verifica delle corrispondenze nei set di regole è sempre stata descritta come una verifica congiunta, in cui i campi delle regole del set vengono considerati parte della regola che lo richiama. Questa descrizione è però intuitiva solo quando il set contiene un’unica regola `default` senza `invert`. La verifica congiunta è ora limitata a questo caso. Ogni altro set richiamato viene trattato come un campo di tipo `other field` e dà esito positivo quando almeno una delle sue regole trova autonomamente una corrispondenza. Poiché nei casi interessati dalla correzione il comportamento precedente era di fatto indefinito, controintuitivo e difficile da capire, non riteniamo che la modifica interrompa la compatibilità, salvo per le configurazioni che funzionavano senza che chi le aveva scritte sapesse perché.

**2**:

L’azione [`evaluate`](/configuration/dns/rule_action/#evaluate) ora può assegnare un `tag` a ciascuna risposta, consentendo di conservare più risposte valutate e selezionarle con regole [`match_response`](/configuration/dns/rule/#match_response) che specificano il tag. Il nuovo campo [`race`](/configuration/dns/rule_action/#race) consente di valutare in parallelo le regole che dipendono dalle risposte. Si applica la prima regola che trova una corrispondenza e le altre query vengono annullate. La nuova opzione `speculative` può avviare le query `evaluate` e `route` mentre la valutazione delle regole in parallelo è ancora in corso, riducendo la latenza a costo di eseguire query potenzialmente inutili.

#### 1.14.0-alpha.50

* Migliorata l’interoperabilità di OpenVPN **1**
* Migliorata l’interoperabilità di OpenConnect **2**
* Aggiunto il supporto per la verifica dell’host Fortinet **3**
* Correzioni e miglioramenti

**1**:

Il client e il server OpenVPN ora sono compatibili con un maggior numero di installazioni esistenti grazie alla modalità con chiave statica, a ulteriori cifrari e algoritmi di digest legacy e ai controlli compatibili con OpenVPN su scopo del certificato, utilizzo della chiave, utilizzo esteso della chiave e profilo del certificato. Supportano inoltre più opzioni OpenVPN per l’indirizzamento dei tunnel, il calcolo dell’MSS, le finestre di protezione dagli attacchi replay, i timer e la rinegoziazione TLS. Il nuovo [server DNS OpenVPN](/configuration/dns/server/openvpn/) può usare le opzioni DNS sia moderne sia legacy inviate dai server OpenVPN e il server di sing-box può inviarle in entrambi i formati.

**2**:

Il client OpenConnect ora supporta le sessioni di autenticazione esistenti, l’autenticazione Bearer OIDC, ulteriori campi per l’identità della piattaforma e dei dispositivi mobili AnyConnect, la compressione AnyConnect e le impostazioni per MTU, DPD, tempi di riconnessione, keepalive TCP, attendibilità TLS e pinning dei certificati. Il nuovo [server DNS OpenConnect](/configuration/dns/server/openconnect/) può usare i resolver per lo split DNS inviati dal server e, se abilitati, anche i resolver generici forniti dal server.

**3**:

L’endpoint [Client OpenConnect](/configuration/endpoint/openconnect/) ora può inviare i risultati della verifica dell’host Fortinet tramite la nuova opzione [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Aggiunto il supporto per SSO in AnyConnect **1**
* Aggiunto il supporto per Linux al [client desktop](/clients/desktop/) **2**
* Correzioni e miglioramenti

**1**:

L’endpoint [Client OpenConnect](/configuration/endpoint/openconnect/) ora supporta l’autenticazione Single Sign-On (SSO) per i server Cisco AnyConnect tramite i client grafici di sing-box.

**2**:

Il client [sing-box per desktop](/clients/desktop/) ora è disponibile per Linux (x64 / arm64 / armv7l) su [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Aggiunto il supporto per client e server OpenVPN **1**
* Aggiunto il supporto per il client OpenConnect **2**
* Correzioni e miglioramenti

**1**:

I nuovi endpoint [Client OpenVPN](/configuration/endpoint/openvpn-client/) e [Server OpenVPN](/configuration/endpoint/openvpn-server/) sono compatibili con i client e i server OpenVPN standard. L’autenticazione interattiva del client è disponibile tramite i client grafici di sing-box e la [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Il nuovo endpoint [Client OpenConnect](/configuration/endpoint/openconnect/) supporta i server VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure e Juniper Network Connect. L’autenticazione interattiva è disponibile tramite i client grafici di sing-box e la [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Aggiunto il supporto per più tag nei set di regole **1**
* Aggiunte nuove opzioni per il NAT UDP **2**
* Correzioni e miglioramenti

**1**:

Il campo [`tag`](/configuration/rule-set/#tag) dei set di regole ora accetta un elenco di tag per definire contemporaneamente più set di regole che condividono le altre opzioni. Il segnaposto `{tag}` in `path` o `url` viene sostituito di volta in volta con il tag corrispondente.

**2**:

I nuovi campi [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) e [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) per il [NAT UDP](/configuration/shared/udp-nat/#udp_nat_max) configurano il comportamento della mappatura e del filtraggio NAT e il numero massimo di sessioni NAT UDP per gli inbound TUN e TProxy e per l’endpoint WireGuard.

#### 1.14.0-alpha.45

* Migliorato il client per Windows **1**
* Correzioni e miglioramenti

**1**:

Il [client per Windows](/clients/desktop/) ora include uno strumento di aggiornamento, supporta la condivisione nativa di Windows per i profili di sing-box e i file JSON e corregge un problema del terminale SSH di Tailscale. Nel client grafico il [server SSH di Tailscale](/configuration/endpoint/tailscale/#ssh_server) ora può aprire sessioni per qualsiasi utente locale, mentre nel client da riga di comando può farlo solo per l’utente che esegue sing-box. Inoltre, le configurazioni che usano privilegi estranei alle funzioni di rete ora vengono rifiutate per impostazione predefinita. Per consentirle è disponibile una modalità non sicura.

#### 1.14.0-alpha.44

* Presentiamo il nostro [nuovo client per Windows](/clients/desktop/) **1**
* Correzioni e miglioramenti

**1**:

Il nuovo [client per Windows](/clients/desktop/) offre la stessa esperienza degli altri client grafici standard di sing-box. È disponibile per Windows 10 e versioni successive (x64 / x86 / arm64) ed è distribuito come programma di installazione su [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Aggiunto il supporto per gli spazi dei nomi di rete **1**
* Correzioni e miglioramenti

**1**:

La nuova opzione [`network_namespaces`](/configuration/network-namespace/) definisce gli spazi dei nomi di rete Linux per gli inbound e gli outbound. Puoi farvi riferimento tramite tag nel nuovo campo [`netns`](/configuration/inbound/tun/#netns) di TUN e nei campi `netns` già disponibili nelle opzioni di [ascolto](/configuration/shared/listen/#netns) e di [connessione](/configuration/shared/dial/#netns).

Il tipo [`unshare`](/configuration/network-namespace/unshare/) crea lo spazio dei nomi all’avvio senza richiedere privilegi di root. Un’istanza di sing-box senza privilegi di root può fornire un’interfaccia TUN (con `auto_route` e `auto_redirect`) all’interno di uno spazio dei nomi a cui puoi accedere con `nsenter`.

#### 1.14.0-alpha.42

* Correzioni e miglioramenti

#### 1.14.0-alpha.41

* Aggiunto il supporto per l’outbound bridge su Windows **1**
* Aggiunto il supporto per `preferred_by` all’outbound bridge **2**
* Aggiunta la possibilità di limitare la versione IP per il realm di Hysteria2 **3**
* Aggiunta la mappatura delle porte per il realm di Hysteria2 **4**
* Correzioni e miglioramenti

**1**:

L’outbound [`bridge`](/configuration/outbound/bridge/) ora è supportato su Windows tramite WinDivert e richiede privilegi di amministratore.

**2**:

L’outbound [`bridge`](/configuration/outbound/bridge/) ora funziona con l’elemento [`preferred_by`](/configuration/route/rule/#preferred_by) delle regole di instradamento. Si consiglia di usare `preferred_by` come condizione nella regola `route` perché trova corrispondenze solo in fase di [pre-match](/configuration/shared/pre-match/) ed esclude gli indirizzi locali che non possono essere instradati.

**3**:

Il nuovo campo [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) degli inbound e degli outbound limita le connessioni al realm (STUN, hole punching e il percorso QUIC risultante) a un’unica versione di IP.

**4**:

Il nuovo campo [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) degli inbound e degli outbound mantiene una mappatura delle porte UDP sul gateway locale tramite UPnP o NAT-PMP, rendendo più affidabile l’hole punching dietro i gateway che lo supportano.

#### 1.14.0-alpha.40

* Aggiunto l’outbound bridge **1**
* Correzioni e miglioramenti

**1**:

Il nuovo outbound `bridge` è l’equivalente di `direct` a livello 3. Inoltra il traffico di livello 3 (TCP, UDP e ICMP) da un’interfaccia TUN o da altri endpoint di livello 3 direttamente su un’interfaccia di rete, senza conversione dal livello 3 al livello 4. Richiede privilegi elevati ed è supportato su Linux, macOS, Android con accesso root e iOS con jailbreak.

Vedi [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Aggiunto il supporto per l’inoltro a livello 3 **1**
* Correzioni e miglioramenti

**1**:

Grazie al supporto per il proxy ICMP introdotto in sing-box 1.13.0, ora è possibile inoltrare il traffico TCP e UDP dagli inbound di livello 3 (TUN, WireGuard e Tailscale) direttamente agli endpoint WireGuard e Tailscale a livello 3, senza conversione dal livello 3 al livello 4.

Vedi [Corrispondenza preliminare (pre-match)](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Aggiunto il supporto per il protocollo Snell **1**
* Correzioni e miglioramenti

**1**:

Surge ritiene che mantenere chiuso il codice sorgente di [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) e limitarne la diffusione possa renderlo irriconoscibile, ma nel 2026 questo è ormai impossibile. Snell conserva vantaggi che altri protocolli con traffico apparentemente casuale non offrono, come il supporto per il multiplexing con semantica TCP completa e la varietà delle caratteristiche del traffico. Per evitare di reinventare la ruota, [lo abbiamo implementato in Go](https://github.com/SagerNet/sing-snell) con tutte le funzionalità tranne il proxy QUIC della v5, un comportamento il più possibile fedele all’implementazione ufficiale e prestazioni almeno equivalenti.

Vedi [Inbound Snell](/configuration/inbound/snell/) e [Outbound Snell](/configuration/outbound/snell/).

#### 1.13.14

* Correzioni e miglioramenti

#### 1.14.0-alpha.33

* Aggiunta una versione per dispositivi iOS con jailbreak **1**
* Correzioni e miglioramenti

**1**:

È disponibile una nuova build del client [sing-box per Apple](/clients/apple/) per dispositivi iOS con jailbreak. È distribuita come pacchetto `.deb` per iOS 15.0 e versioni successive con jailbreak rootless su [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). A differenza delle build dell’App Store e di TestFlight, può eseguire un [server SSH di Tailscale](/configuration/endpoint/tailscale/#ssh_server) sul dispositivo e supporta la [corrispondenza per processo](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` e così via) nelle regole di instradamento e DNS.

#### 1.14.0-alpha.32

* Aggiunto il supporto per la Dashboard nel servizio API **1**
* Aggiunto il servizio USB/IP **2**
* Correzioni e miglioramenti

**1**:

Il [servizio API di sing-box](/configuration/service/api/) ora può scaricare, aggiornare e distribuire [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) direttamente sulla propria porta di ascolto tramite la nuova opzione [`dashboard`](/configuration/service/api/#dashboard).

**2**:

I nuovi servizi [Server USB/IP](/configuration/service/usbip-server/) e [Client USB/IP](/configuration/service/usbip-client/) esportano e importano dispositivi USB tramite il protocollo [USB/IP](https://usbip.sourceforge.net/). Si basano su [sing-usbip](https://github.com/SagerNet/sing-usbip), che aggiunge il collegamento a caldo mantenendo l’interoperabilità con lo standard USB/IP. L’esportazione dei dispositivi locali selezionati nella configurazione (`provider: default`) avviene tramite la CLI su Linux, Windows e macOS e richiede privilegi elevati (su macOS occorre anche una build con CGO e la disattivazione di System Integrity Protection). Con `provider: dynamic`, i client grafici per macOS e Android o la [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) forniscono i dispositivi in fase di esecuzione tramite il servizio API.

#### 1.14.0-alpha.31

* Correzioni e miglioramenti

#### 1.14.0-alpha.30

* Introdotto il servizio API di sing-box **1**
* Introdotto il controllo remoto su piattaforme Apple e Android **2**
* Introdotta la Dashboard di sing-box **3**
* Correzioni e miglioramenti

**1**:

Il nuovo [servizio API di sing-box](/configuration/service/api/) è un server gRPC che consente di monitorare e controllare l’istanza di sing-box in esecuzione. Espone la stessa interfaccia usata in locale dai client grafici per lo stato del servizio, i log, i gruppi di outbound (selezione e test degli URL), la modalità Clash, il monitoraggio delle connessioni e strumenti come i test di qualità della rete, i test STUN e le operazioni di Tailscale.

**2**:

I client grafici per le piattaforme Apple e Android ora possono controllare istanze remote di sing-box che eseguono il servizio API. Puoi gestire i server remoti (URL e segreto) nelle impostazioni e passare dal servizio locale alle istanze remote nelle pagine della dashboard, dei log, delle connessioni, dei gruppi e degli strumenti.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) è un nuovo client web per il servizio API che offre un’esperienza d’uso pressoché identica a quella dei client grafici. Un’istanza pubblica è disponibile all’indirizzo <http://sing-box-dashboard.sagernet.org> (indirizzo breve dash.sing-box.app).

#### 1.14.0-alpha.29

* Correzioni e miglioramenti

#### 1.13.13

* Correzioni e miglioramenti

#### 1.14.0-alpha.27

* Aggiunto il server SSH di Tailscale **1**
* Correzioni e miglioramenti

**1**:

Aggiunto agli endpoint [Tailscale](/configuration/endpoint/tailscale/#ssh_server) il campo [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), che avvia un server SSH di Tailscale sulla porta 22 della tailnet. L’accesso è regolato dall’ACL SSH nella console di amministrazione di Tailscale, che associa ogni connessione a un utente locale (il comportamento varia in base alla piattaforma e iOS e tvOS non sono ancora supportati). Il valore può essere `true` (equivalente a `{ "enabled": true }`) o un oggetto che imposta anche [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) e [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Aggiunto l’offuscamento gecko per Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Aggiunto `gecko` come nuovo tipo di offuscamento del traffico QUIC per l’[inbound Hysteria2](/configuration/inbound/hysteria2/#obfstype) e il relativo [outbound](/configuration/outbound/hysteria2/#obfstype), accanto a `salamander`. Gecko supporta i campi configurabili [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (valore predefinito 512) e [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (valore predefinito 1200).

#### 1.14.0-alpha.25

* Annullata la deprecazione dei campi di connessione dell’endpoint Tailscale e rimosso `control_http_client` **1**
* Correzioni e miglioramenti

**1**:

Il campo `control_http_client` degli endpoint [Tailscale](/configuration/endpoint/tailscale/) introdotto in `1.14.0-alpha.13` è stato rimosso ed è stata annullata la deprecazione dei [campi di connessione](/configuration/endpoint/tailscale/#campi-di-connessione-dial-fields).

#### 1.13.12

* Aggiornato naiveproxy alla versione v148.0.7778.96-1
* Correzioni e miglioramenti

#### 1.14.0-alpha.22

* Aggiunti il servizio Hysteria Realm e il supporto per l’attraversamento del NAT in Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Il nuovo [servizio Hysteria Realm](/configuration/service/hysteria-realm/) è un servizio di rendezvous per l’attraversamento del NAT con Hysteria2. I server Hysteria2 dietro NAT si registrano nel realm tramite il nuovo campo [`realm`](/configuration/inbound/hysteria2/#realm) dell’inbound e i client si connettono ai server attraverso il realm tramite il nuovo campo [`realm`](/configuration/outbound/hysteria2/#realm) dell’outbound.

#### 1.14.0-alpha.21

* Resa configurabile la modalità DNS di TUN e abilitata per impostazione predefinita l’intercettazione delle richieste DNS dell’interfaccia **1**
* Aggiunto il server DNS mDNS **2**
* Aggiunto l’elemento `preferred_by` alle regole DNS **3**
* Aggiunta al server DNS locale la risoluzione dei nomi host tramite i dispositivi vicini **4**
* Aggiornato NaiveProxy alla versione 148.0.7778.96-1
* Aggiunti altri metodi di spoofing TLS e il supporto per lo spoofing nelle azioni delle regole di instradamento **5**
* Correzioni e miglioramenti

**1**:

Aggiunti [`dns_mode`](/configuration/inbound/tun/#dns_mode) e [`dns_address`](/configuration/inbound/tun/#dns_address) all’inbound TUN. La modalità predefinita `hijack` ora configura il DNS dell’interfaccia con le funzioni native della piattaforma (`systemd-resolved` su Linux, DNS per interfaccia su Windows e sulle piattaforme Apple) e attiva l’intercettazione DNS a livello di sistema (una regola `iproute2` su Linux, DNAT con nftables quando è abilitato `auto_redirect` e filtri WFP su Windows quando è abilitato `strict_route`).

**2**:

Il nuovo [server DNS mDNS](/configuration/dns/server/mdns/) invia le query in multicast sulla rete locale. Il [server DNS locale](/configuration/dns/server/local/) predefinito risolve anche `*.local.` e le zone di risoluzione inversa per gli indirizzi link-local IPv4 e IPv6.

**3**:

Il nuovo elemento [`preferred_by`](/configuration/dns/rule/#preferred_by) delle regole DNS verifica se il dominio rientra tra i nomi preferiti dai server DNS elencati. I tipi di server supportati sono `hosts`, `local`, `mdns`, `tailscale` e `resolved`. Le pagine degli esempi di [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) e [Resolved](/configuration/dns/server/resolved/) sono state aggiornate per usare questo elemento di regola al posto della precedente combinazione `evaluate` + `ip_accept_any` + `respond`.

**4**:

Aggiunta l’opzione [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) al server DNS locale. Specifica un elenco di suffissi che iniziano con `.` (ad esempio `[".", ".lan"]`). Per i nomi host composti da una sola etichetta seguita da uno di questi suffissi, alle query A/AAAA risponde il [resolver dei dispositivi vicini](/configuration/shared/neighbor/) anziché il server a monte.

**5**:

Aggiunti i [metodi di spoofing](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` e `wrong-timestamp` e i campi [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) e [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) alle azioni delle regole di instradamento per configurare lo spoofing TLS per singola regola anche senza impostazioni TLS nell’outbound.

#### 1.14.0-alpha.20

* Correzioni e miglioramenti

#### 1.14.0-alpha.19

* I commenti vengono mantenuti durante la formattazione
* Aggiunte opzioni per gli algoritmi di cifratura, MAC e scambio di chiavi dell’outbound SSH **1**
* Aggiunte opzioni per il timeout delle query DNS **2**
* Correzioni e miglioramenti

**1**:

Vedi [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Aggiunti [`dns.timeout`](/configuration/dns/#timeout), che puoi ridefinire per ogni query tramite l’[azione di una regola DNS](/configuration/dns/rule_action/#timeout) e l’[azione `resolve` di una regola di instradamento](/configuration/route/rule_action/#timeout), e il campo `timeout` in [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Aggiunto il motore TLS di Windows **1**
* Correzioni e miglioramenti

**1**:

Il nuovo valore `windows` del campo TLS [`engine`](/configuration/shared/tls/#engine) degli outbound consente di eseguire l’handshake TLS con Schannel tramite SSPI. È disponibile solo a partire dalla build 17763 di Windows (Windows 10 versione 1809, Windows Server 2019 o versioni successive). TLS 1.3 viene negoziato solo su Windows 11, Windows Server 2022 e versioni successive.

#### 1.13.11

* Risolto il problema della ricerca dei processi introdotto nella versione 1.13.9
* Correzioni e miglioramenti

#### 1.14.0-alpha.16

* Aggiunto il supporto per i profili ACME con certificati per indirizzi IP **1**
* Correzioni e miglioramenti

**1**:

Vedi [Provider di certificati ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Risolto il problema della ricerca dei processi introdotto nella versione 1.13.9

#### 1.14.0-alpha.15

* Aggiunto il supporto per i domini di ricerca nel DNS di Tailscale **1**
* Correzioni e miglioramenti

**1**:

Vedi [Server DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Correzioni e miglioramenti

#### 1.14.0-alpha.13

* Unificato il client HTTP **1**
* Aggiunti i motori HTTP e TLS di Apple **2**
* Unificati i parametri HTTP/2 e QUIC **3**
* Aggiunto lo spoofing TLS **4**
* Correzioni e miglioramenti

**1**:

La nuova opzione di primo livello [`http_clients`](/configuration/shared/http-client/) definisce client HTTP riutilizzabili (motore, versione, dialer e parametri TLS, HTTP/2 e QUIC). I componenti che inviano richieste HTTP in uscita (set di regole remoti, provider di certificati ACME e Cloudflare Origin CA, `verify_client_url` di DERP e `control_http_client` di Tailscale) ora accettano un oggetto client HTTP inline o il tag di una voce di `http_clients` al posto dei campi di connessione e TLS definiti in precedenza in ogni componente.

[`route.default_http_client`](/configuration/route/#default_http_client) seleziona il client HTTP predefinito per i set di regole remoti. Se il campo è vuoto viene usata la prima voce di `http_clients`. Il precedente comportamento di ripiego (uso dell’outbound predefinito quando `http_clients` è del tutto vuoto) è deprecato e verrà rimosso in sing-box 1.16.0 insieme all’opzione legacy `download_detour` dei set di regole remoti e ai campi di connessione legacy degli endpoint Tailscale.

**2**:

Sulle piattaforme Apple il nuovo motore `apple` è disponibile in due ambiti indipendenti.

* Il [campo `engine` del client HTTP](/configuration/shared/http-client/#engine) consente di inviare le richieste HTTP tramite `NSURLSession`.
* Il campo TLS [`engine`](/configuration/shared/tls/#engine) degli outbound consente di eseguire l’handshake TLS tramite `Network.framework` per le connessioni TCP dirette dei client TLS.

Entrambi i motori sono soggetti a restrizioni di piattaforma documentate nei rispettivi campi.

**3**:

I parametri [HTTP/2](/configuration/shared/http2/) e [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) ora sono condivisi tra gli outbound basati su QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) e i client HTTP che usano HTTP/2 o HTTP/3.

Sono quindi deprecati i campi di ottimizzazione `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` e `disable_mtu_discovery` di Hysteria v1, che verranno rimossi in sing-box 1.16.0.

**4**:

Aggiunti i campi TLS [`spoof`](/configuration/shared/tls/#spoof) e [`spoof_method`](/configuration/shared/tls/#spoof_method) degli outbound. Quando la funzione è abilitata, prima dell’handshake effettivo viene inviato un ClientHello fittizio con un SNI consentito per ingannare i dispositivi intermedi che filtrano il traffico in base all’SNI. Su Linux e macOS sono necessari `CAP_NET_RAW` e `CAP_NET_ADMIN` o i privilegi di root, su Windows i privilegi di amministratore (ARM64 non è supportato). I nomi dei server espressi come indirizzi IP letterali vengono rifiutati.

#### 1.14.0-alpha.12

* Corretto il server DNS fake-ip affinché restituisca SUCCESS quando il tipo di indirizzo non è configurato
* Correzioni e miglioramenti

#### 1.13.8

* Aggiornato naiveproxy alla versione v147.0.7727.49-1
* Corretto il server DNS fake-ip affinché restituisca SUCCESS quando il tipo di indirizzo non è configurato
* Correzioni e miglioramenti

#### 1.14.0-alpha.11

* Aggiunta la cache DNS ottimistica **1**
* Aggiornato NaiveProxy alla versione 147.0.7727.49
* Correzioni e miglioramenti

**1**:

La cache DNS ottimistica restituisce subito una risposta scaduta presente nella cache e la aggiorna in background, riducendo i picchi di latenza per le query ripetute. Si abilita con [`optimistic`](/configuration/dns/#optimistic) nelle opzioni DNS e può essere mantenuta tra un riavvio e l’altro con la nuova opzione [`store_dns`](/configuration/experimental/cache-file/#store_dns) del file di cache. Le azioni delle regole DNS e l’azione `resolve` delle regole di instradamento dispongono anche del campo [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) per le singole query.

Sono quindi deprecate l’opzione DNS `independent_cache` e l’opzione `store_rdrc` del file di cache (sostituita da `store_dns`). Entrambe verranno rimosse in sing-box 1.16.0. Vedi [Migrazione](/migration/#migrazione-della-cache-dns-indipendente-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Aggiunti l’azione `evaluate` per le regole DNS e i campi di corrispondenza della risposta **1**
* `ip_version` e `query_type` ora si applicano anche alle risoluzioni DNS interne **2**
* Aggiunto l’elemento `package_name_regex` alle regole di instradamento, DNS e headless **3**
* Aggiunto l’inbound cloudflared **4**
* Correzioni e miglioramenti

**1**:

I campi di corrispondenza della risposta ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) e [`response_extra`](/configuration/dns/rule/#response_extra)) verificano la risposta DNS valutata. Il nuovo campo [`match_response`](/configuration/dns/rule/#match_response) ne abilita l’uso e una precedente azione [`evaluate`](/configuration/dns/rule_action/#evaluate) di una regola DNS li popola. Un’azione [`respond`](/configuration/dns/rule_action/#respond) può anche restituire direttamente la risposta valutata.

Sono quindi deprecati i campi legacy di filtro degli indirizzi nelle regole DNS (`ip_cidr` e `ip_is_private` senza `match_response`), l’opzione legacy `strategy` delle azioni delle regole DNS e l’elemento legacy `rule_set_ip_cidr_accept_empty` delle regole DNS. Queste funzionalità verranno rimosse in sing-box 1.16.0. Vedi [Migrazione](/migration/#migrazione-dei-campi-di-filtro-degli-indirizzi-alla-corrispondenza-delle-risposte-migrate-address-filter-fields-to-response-matching).

**2**:

I campi `ip_version` e `query_type` delle regole DNS, insieme a `query_type` nei set di regole a cui fanno riferimento, ora si applicano a ogni valutazione delle regole DNS. Sono incluse le risoluzioni interne di domini che non specificano un server DNS (ad esempio l’azione `resolve` di una regola di instradamento senza `server` impostato). L’uso di questi campi insieme a uno dei campi DNS legacy deprecati al punto **1** nella stessa configurazione DNS non è più supportato e viene rifiutato all’avvio. Vedi [Migrazione](/migration/#modifiche-al-comportamento-di-ip_version-e-query_type-nelle-regole-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Vedi [Regola di instradamento](/configuration/route/rule/#package_name_regex), [Regola DNS](/configuration/dns/rule/#package_name_regex) e [Regola headless](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Vedi [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Correzioni e miglioramenti

#### 1.13.6

* Correzioni e miglioramenti

#### 1.14.0-alpha.8

* Aggiunti il profilo BBR e la variazione casuale dell’intervallo di cambio porta per Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Vedi [Inbound Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) e [Outbound Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Correzioni e miglioramenti

#### 1.14.0-alpha.7

* Correzioni e miglioramenti

#### 1.13.4

* Correzioni e miglioramenti

#### 1.14.0-alpha.4

* Riorganizzato il supporto per ACME integrandolo nel sistema dei provider di certificati **1**
* Aggiunto il provider di certificati Cloudflare Origin CA **2**
* Aggiunto il provider di certificati Tailscale **3**
* Correzioni e miglioramenti

**1**:

Vedi [Provider di certificati](/configuration/shared/certificate-provider/) e [Migrazione](/migration/#migrazione-di-acme-inline-al-provider-di-certificati-migrate-inline-acme-to-certificate-provider).

**2**:

Vedi [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Vedi [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Aggiunti i pacchetti APK per OpenWrt e Alpine ai file di rilascio **1**
* Esteso il supporto a macOS 10.13 High Sierra **2**
* Aggiunto al servizio OCM il supporto per WebSocket nell’API Responses **3**
* Correzioni e miglioramenti

**1**:

I file APK per Alpine contengono `linux` nel nome per distinguerli dagli APK per OpenWrt, che usano il prefisso `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

I binari legacy per macOS (con suffisso `-legacy-macos-10.13`) ora supportano macOS 10.13 High Sierra e sono compilati con Go 1.25 e le patch di [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Vedi [OCM](/configuration/service/ocm).

#### 1.12.24

* Correzioni e miglioramenti

#### 1.14.0-alpha.2

* Aggiunti i pacchetti APK per OpenWrt e Alpine ai file di rilascio **1**
* Esteso il supporto a macOS 10.13 High Sierra **2**
* Aggiunto al servizio OCM il supporto per WebSocket nell’API Responses **3**
* Correzioni e miglioramenti

**1**:

I file APK per Alpine contengono `linux` nel nome per distinguerli dagli APK per OpenWrt, che usano il prefisso `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

I binari legacy per macOS (con suffisso `-legacy-macos-10.13`) ora supportano macOS 10.13 High Sierra e sono compilati con Go 1.25 e le patch di [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Vedi [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Aggiunti gli elementi di regola `source_mac_address` e `source_hostname` **1**
* Aggiunte le opzioni `include_mac_address` e `exclude_mac_address` per TUN **2**
* Aggiornato NaiveProxy alla versione 145.0.7632.159 **3**
* Correzioni e miglioramenti

**1**:

Nuovi elementi di regola per identificare i dispositivi della LAN in base all’indirizzo MAC e al nome host tramite la risoluzione dei dispositivi vicini. Sono supportati su Linux e macOS e nei client grafici per Android e macOS.

Vedi [Regola di instradamento](/configuration/route/rule/#source_mac_address), [Regola DNS](/configuration/dns/rule/#source_mac_address) e [Risoluzione dei dispositivi vicini](/configuration/shared/neighbor/).

**2**:

Consente di limitare l’instradamento TUN a determinati dispositivi o di escluderli in base all’indirizzo MAC. Supportato solo su Linux con `auto_route` e `auto_redirect` abilitati.

Vedi [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Si tratta di un aggiornamento del codice di Chromium a cura di Project S, non di un aggiornamento ufficiale di NaiveProxy.

#### 1.13.2

* Correzioni e miglioramenti

#### 1.13.1

* Correzioni e miglioramenti

#### 1.12.14

* Riportate le correzioni dalle versioni successive

#### 1.13.0

Modifiche principali dalla versione 1.12

* Aggiunto l’outbound NaiveProxy **1**
* Aggiunto il supporto per il pre-match con `auto_redirect` **2**
* Migliorato `auto_redirect` **3**
* Aggiunta un’opzione per i certificati del Chrome Root Store **4**
* Aggiunte nuove opzioni per i provider della challenge DNS-01 di ACME **5**
* Aggiunto il supporto per lo stato del Wi‑Fi su Linux e Windows **6**
* Aggiunte alle opzioni TLS le preferenze per le curve e il supporto per il pinning della chiave pubblica tramite SHA-256, mTLS e `query_server_name` per ECH **7**
* Aggiunto il supporto per kTLS **8**
* Aggiunto il supporto per il proxy delle richieste echo ICMP (ping) **9**
* Aggiunti gli elementi di regola `interface_address`, `network_interface_address` e `default_interface_address` **10**
* Aggiunto l’elemento `preferred_by` alle regole di instradamento **11**
* Migliorato il server DNS `local` **12**
* Aggiunte le opzioni `disable_tcp_keep_alive`, `tcp_keep_alive` e `tcp_keep_alive_interval` ai campi di ascolto e di connessione **13**
* Aggiunta l’opzione `bind_address_no_port` ai campi di connessione **14**
* Aggiunte all’endpoint Tailscale le opzioni per l’interfaccia di sistema, il server di inoltro e l’annuncio dei tag **15**
* Aggiunto il servizio Claude Code Multiplexer **16**
* Aggiunto il servizio OpenAI Codex Multiplexer **17**
* Riorganizzata l’interfaccia grafica sulle piattaforme Apple e Android
* Aggiunto il supporto per la condivisione delle configurazioni tramite [QRS](https://github.com/qifi-dev/qrs) sulle piattaforme Apple e Android
* Aggiunta su Android la possibilità di contrastare il rilevamento della VPN tramite Xposed
* Rimosso il supporto per go1.23 **18**
* Rimosso il supporto per Android 5.0 **19**
* Aggiornato uTLS alla versione v1.8.2 **20**
* Aggiornato quic-go alla versione v0.59.0
* Aggiornato gVisor alla versione v20250811
* Aggiornato Tailscale alla versione v1.92.4

**1**:

L’outbound NaiveProxy ora supporta QUIC, ECH, UDP su TCP e il controllo della congestione QUIC configurabile.

Disponibile solo sulle piattaforme Apple, su Android, su Windows e su alcune architetture Linux. Ogni versione per Windows include `libcronet.dll`. Assicurati che il file si trovi nella stessa directory di `sing-box.exe` o in una directory elencata in `PATH`.

Vedi [Outbound NaiveProxy](/configuration/outbound/naive/).

**2**:

`auto_redirect` ora consente di escludere alcune connessioni da sing-box in base alle regole di instradamento.

Per questa funzionalità è stata introdotta la nuova azione di regola `bypass`. Se la regola trova una corrispondenza in fase di pre-match, la connessione viene stabilita direttamente senza passare da sing-box.

Questa funzionalità richiede Linux con `auto_redirect` abilitato.

Vedi [Pre-match](/configuration/shared/pre-match/) e [Azione della regola](/configuration/route/rule_action/#bypass).

**3**:

Per risolvere problemi di compatibilità, `auto_redirect` ora rifiuta le connessioni MPTCP per impostazione predefinita. Con la nuova opzione `exclude_mptcp` puoi fare in modo che queste connessioni aggirino sing-box.

Aggiunta una regola di ripiego di iproute2 che viene verificata dopo le regole predefinite di sistema (32766: main, 32767: default). Se le tabelle di sistema non contengono una rotta, il traffico viene così indirizzato alla tabella di sing-box. Puoi personalizzare l’indice della regola con `auto_redirect_iproute2_fallback_rule_index` (valore predefinito 32768).

Vedi [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Aggiunto `chrome` come nuovo archivio di certificati accanto a `mozilla`. Entrambi gli archivi escludono i certificati delle autorità di certificazione con sede in Cina.

Vedi [Certificato](/configuration/certificate/#store).

**5**:

Vedi [Challenge DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box ora può monitorare lo stato del Wi‑Fi su Linux e Windows per consentire l’uso di regole di instradamento basate su `wifi_ssid` e `wifi_bssid`.

Vedi [Stato Wi‑Fi](/configuration/shared/wifi-state/).

**7**:

Vedi [TLS](/configuration/shared/tls/).

**8**:

Aggiunte le opzioni `kernel_tx` e `kernel_rx` per TLS negli inbound. Consentono di delegare al kernel l’elaborazione TLS tramite `splice(2)` su Linux 5.1 e versioni successive con TLS 1.3.

Vedi [TLS](/configuration/shared/tls/).

**9**:

sing-box ora può inoltrare le richieste echo ICMP (ping) tramite proxy. Per le regole di instradamento è disponibile il nuovo tipo di rete `icmp`. L’inoltro è supportato dagli inbound TUN, WireGuard e Tailscale verso gli outbound Direct, WireGuard e Tailscale. Anche l’azione `reject` può rispondere alle richieste echo ICMP.

**10**:

Nuovi elementi per verificare le corrispondenze in base agli indirizzi IP delle interfacce, disponibili nelle regole di instradamento, nelle regole DNS e nei set di regole.

**11**:

Verifica la corrispondenza con le rotte preferite dagli outbound. Per Tailscale considera i domini MagicDNS e gli IP consentiti dei peer. Per WireGuard considera gli IP consentiti dei peer.

**12**:

Il server DNS `local` ora usa la risoluzione nativa della piattaforma, ossia `getaddrinfo`/libresolv sulle piattaforme Apple e D-Bus di systemd-resolved su Linux. Puoi disabilitarla con la nuova opzione `prefer_go`.

Vedi [DNS locale](/configuration/dns/server/local/).

**13**:

L’intervallo iniziale predefinito del keepalive TCP è stato ridotto da 10 a 5 minuti.

Vedi [Campi di connessione](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Aggiunto il supporto per l’opzione socket `IP_BIND_ADDRESS_NO_PORT` di Linux quando si specifica esplicitamente l’indirizzo di origine a cui associare il socket.

Questo consente di riutilizzare la stessa porta di origine per più connessioni, migliorando la scalabilità dei proxy che gestiscono molte connessioni simultanee.

Vedi [Campi di connessione](/configuration/shared/dial/#bind_address_no_port).

**15**:

L’endpoint Tailscale ora può creare un’interfaccia TUN di sistema per gestire direttamente il traffico. Aggiunte le opzioni `relay_server_port` e `relay_server_static_endpoints` per le connessioni di inoltro in entrata e l’opzione `advertise_tags` per l’annuncio dei tag ACL.

Vedi [Endpoint Tailscale](/configuration/endpoint/tailscale/).

**16**:

Il servizio CCM (Claude Code Multiplexer) consente di accedere da remoto all’abbonamento locale a Claude Code tramite token personalizzati, senza richiedere l’autenticazione OAuth sui client remoti.

Vedi [CCM](/configuration/service/ccm).

**17**:

Vedi [OCM](/configuration/service/ocm).

**18**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.13.0 è necessario almeno Go 1.24.

**19**:

A causa di difficoltà di manutenzione, sing-box 1.13.0 sarà l’ultima versione a supportare Android 5.0 e solo tramite una build legacy separata (con suffisso `-legacy-android-5`).

Per i binari autonomi, la versione minima di Android è stata portata ad Android 6.0, poiché Termux richiede Android 7.0 o versioni successive.

**20**:

Questo aggiornamento ripristina l’estensione di padding mancante nelle impronte di Chrome 120 e versioni successive.

Abbiamo inoltre aggiornato la documentazione con un avviso sulle vulnerabilità di uTLS al riconoscimento tramite impronta. A causa di limiti architetturali di fondo, sconsigliamo di usare uTLS per aggirare la censura. Usa NaiveProxy per contrastare il riconoscimento tramite impronta TLS.

#### 1.12.23

* Correzioni e miglioramenti

#### 1.13.0-rc.5

* Aggiunto il supporto per `mipsle`, `mips64le`, `riscv64` e `loong64` all’outbound NaiveProxy

#### 1.12.22

* Correzioni e miglioramenti

#### 1.13.0-rc.3

* Correzioni e miglioramenti

#### 1.12.21

* Correzioni e miglioramenti

#### 1.13.0-rc.2

* Correzioni e miglioramenti

#### 1.12.20

* Correzioni e miglioramenti

#### 1.13.0-rc.1

* Correzioni e miglioramenti

#### 1.12.19

* Correzioni e miglioramenti

#### 1.13.0-beta.8

* Aggiunta una regola di instradamento di ripiego per `auto_redirect` **1**
* Correzioni e miglioramenti

**1**:

Aggiunta una regola di ripiego di iproute2 che viene verificata dopo le regole predefinite di sistema (32766: main, 32767: default). Se le tabelle di sistema non contengono una rotta, il traffico viene così indirizzato alla tabella di sing-box.

Puoi personalizzare l’indice della regola con `auto_redirect_iproute2_fallback_rule_index` (valore predefinito 32768).

#### 1.12.18

* Aggiunta una regola di instradamento di ripiego per `auto_redirect` **1**
* Correzioni e miglioramenti

**1**:

Aggiunta una regola di ripiego di iproute2 che viene verificata dopo le regole predefinite di sistema (32766: main, 32767: default). Se le tabelle di sistema non contengono una rotta, il traffico viene così indirizzato alla tabella di sing-box.

Puoi personalizzare l’indice della regola con `auto_redirect_iproute2_fallback_rule_index` (valore predefinito 32768).

#### 1.13.0-beta.6

* Aggiornato uTLS alla versione v1.8.2 **1**
* Correzioni e miglioramenti

**1**:

Questo aggiornamento ripristina l’estensione di padding mancante nelle impronte di Chrome 120 e versioni successive.

Abbiamo inoltre aggiornato la documentazione con un avviso sulle vulnerabilità di uTLS al riconoscimento tramite impronta. A causa di limiti architetturali di fondo, sconsigliamo di usare uTLS per aggirare la censura. Usa NaiveProxy per contrastare il riconoscimento tramite impronta TLS.

#### 1.12.17

* Aggiornato uTLS alla versione v1.8.2 **1**
* Correzioni e miglioramenti

**1**:

Questo aggiornamento ripristina l’estensione di padding mancante nelle impronte di Chrome 120 e versioni successive.

Abbiamo inoltre aggiornato la documentazione con un avviso sulle vulnerabilità di uTLS al riconoscimento tramite impronta. A causa di limiti architetturali di fondo, sconsigliamo di usare uTLS per aggirare la censura. Usa NaiveProxy per contrastare il riconoscimento tramite impronta TLS.

#### 1.13.0-beta.5

* Correzioni e miglioramenti

#### 1.12.16

* Correzioni e miglioramenti

#### 1.13.0-beta.4

* Aggiunto il supporto per la condivisione delle configurazioni tramite [QRS](https://github.com/qifi-dev/qrs) sulle piattaforme Apple e Android
* Aggiunta su Android la possibilità di contrastare il rilevamento della VPN tramite Xposed
* Aggiornato quic-go alla versione v0.59.0
* Correzioni e miglioramenti

#### 1.13.0-beta.2

* Aggiunta l’opzione `bind_address_no_port` ai campi di connessione **1**
* Correzioni e miglioramenti

**1**:

Aggiunto il supporto per l’opzione socket `IP_BIND_ADDRESS_NO_PORT` di Linux quando si specifica esplicitamente l’indirizzo di origine a cui associare il socket.

Questo consente di riutilizzare la stessa porta di origine per più connessioni, migliorando la scalabilità dei proxy che gestiscono molte connessioni simultanee.

Vedi [Campi di connessione](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Aggiunto il supporto per l’interfaccia di sistema all’endpoint Tailscale **1**
* Correzioni e miglioramenti

**1**:

L’endpoint Tailscale ora può creare un’interfaccia TUN di sistema per gestire direttamente il traffico.

Vedi [Endpoint Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Correzioni e miglioramenti

#### 1.13.0-alpha.36

* Ripristinata la versione v0.57.1 di quic-go
* Correzioni e miglioramenti

#### 1.13.0-alpha.35

* Aggiunto il supporto per il pre-match con `auto_redirect` **1**
* Correzioni e miglioramenti

**1**:

`auto_redirect` ora consente di escludere alcune connessioni da sing-box in base alle regole di instradamento.

Per questa funzionalità è stata introdotta la nuova azione di regola `bypass`. Se la regola trova una corrispondenza in fase di pre-match, la connessione viene stabilita direttamente senza passare da sing-box.

Questa funzionalità richiede Linux con `auto_redirect` abilitato.

Vedi [Pre-match](/configuration/shared/pre-match/) e [Azione della regola](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Aggiunta un’opzione per i certificati del Chrome Root Store **1**
* Aggiunte nuove opzioni per i provider della challenge DNS-01 di ACME **2**
* Aggiunto il supporto per lo stato del Wi‑Fi su Linux e Windows **3**
* Aggiornato naiveproxy alla versione 143.0.7499.109
* Aggiornato quic-go alla versione v0.58.0
* Aggiornato tailscale alla versione v1.92.4
* Rimosso il supporto per go1.23 **4**
* Rimosso il supporto per Android 5.0 **5**

**1**:

Aggiunto `chrome` come nuovo archivio di certificati accanto a `mozilla`. Entrambi gli archivi escludono i certificati delle autorità di certificazione con sede in Cina.

Vedi [Certificato](/configuration/certificate/#store).

**2**:

Vedi [Challenge DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box ora può monitorare lo stato del Wi‑Fi su Linux e Windows per consentire l’uso di regole di instradamento basate su `wifi_ssid` e `wifi_bssid`.

Vedi [Stato Wi‑Fi](/configuration/shared/wifi-state/).

**4**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.13.0 è necessario almeno Go 1.24.

**5**:

A causa di difficoltà di manutenzione, sing-box 1.13.0 sarà l’ultima versione a supportare Android 5.0 e solo tramite una build legacy separata (con suffisso `-legacy-android-5`).

Per i binari autonomi, la versione minima di Android è stata portata ad Android 6.0, poiché Termux richiede Android 7.0 o versioni successive.

#### 1.12.14

* Correzioni e miglioramenti

#### 1.13.0-alpha.33

* Correzioni e miglioramenti

#### 1.13.0-alpha.32

* Rimossa l’opzione `certificate_public_key_sha256` dall’outbound NaiveProxy **1**
* Correzioni e miglioramenti

**1**:

I certificati autofirmati modificano significativamente il comportamento del traffico, vanificando l’obiettivo di NaiveProxy di resistere all’analisi del traffico. Per questo motivo, e visti i costi di manutenzione, non ha più senso supportare `certificate_public_key_sha256`, progettato per semplificare l’uso di certificati autofirmati.

#### 1.13.0-alpha.31

* Aggiunto il supporto per QUIC all’outbound NaiveProxy **1**
* Aggiunta un’opzione per il controllo della congestione QUIC in NaiveProxy **2**
* Correzioni e miglioramenti

**1**:

L’outbound NaiveProxy ora supporta QUIC.

Vedi [Outbound NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

L’inbound e l’outbound NaiveProxy ora consentono di configurare l’algoritmo di controllo della congestione QUIC, con supporto per BBR e BBRv2.

Vedi [Inbound NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) e [Outbound NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Aggiunto il supporto per ECH all’outbound NaiveProxy **1**
* Aggiunta l’opzione `tls.ech.query_server_name` **2**
* Corretto il funzionamento dell’outbound NaiveProxy su Windows **3**
* Aggiunto il servizio OpenAI Codex Multiplexer **4**
* Correzioni e miglioramenti

**1**:

Vedi [Outbound NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Vedi [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Ogni versione per Windows ora include `libcronet.dll`. Assicurati che il file si trovi nella stessa directory di `sing-box.exe` o in una directory elencata in `PATH`.

**4**:

Vedi [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Aggiunto il supporto per UDP su TCP all’outbound NaiveProxy **1**
* Correzioni e miglioramenti

**1**:

Vedi [Outbound NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Aggiunto l’outbound NaiveProxy **1**
* Aggiunte le opzioni `disable_tcp_keep_alive`, `tcp_keep_alive` e `tcp_keep_alive_interval` ai campi di connessione **2**
* Ridotto da 10 a 5 minuti l’intervallo iniziale predefinito del keepalive TCP
* Aggiornato quic-go alla versione v0.57.1
* Correzioni e miglioramenti

**1**:

Disponibile solo sulle piattaforme Apple, su Android, su Windows e su alcune architetture Linux.

Vedi [Outbound NaiveProxy](/configuration/outbound/naive/).

**2**:

Vedi [Campi di connessione](/configuration/shared/dial/#tcp_keep_alive).

* __Purtroppo, per ragioni non tecniche, al momento non possiamo ottenere la notarizzazione della versione autonoma del client per macOS. Poiché le estensioni di sistema richiedono una firma per funzionare, abbiamo dovuto sospenderne temporaneamente la distribuzione.__

__Prevediamo di risolvere il problema della pubblicazione sull’App Store e di lanciare un nuovo client desktop autonomo. Fino ad allora saranno disponibili solo i client su TestFlight (a meno che tu non faccia parte dell’Apple Developer Program e compili il client dal codice sorgente).__

#### 1.12.13

* Corretto il funzionamento dell’inbound Naive
* Correzioni e miglioramenti

__Purtroppo, per ragioni non tecniche, al momento non possiamo ottenere la notarizzazione della versione autonoma del client per macOS. Poiché le estensioni di sistema richiedono una firma per funzionare, abbiamo dovuto sospenderne temporaneamente la distribuzione.__

__Prevediamo di risolvere il problema della pubblicazione sull’App Store e di lanciare un nuovo client desktop autonomo. Fino ad allora saranno disponibili solo i client su TestFlight (a meno che tu non faccia parte dell’Apple Developer Program e compili il client dal codice sorgente).__

#### 1.12.12

* Correzioni e miglioramenti

#### 1.13.0-alpha.26

* Aggiornato quic-go alla versione v0.55.0
* Risolta una perdita di memoria in Hysteria2
* Correzioni e miglioramenti

#### 1.12.11

* Correzioni e miglioramenti

#### 1.13.0-alpha.24

* Aggiunto il servizio Claude Code Multiplexer **1**
* Correzioni e miglioramenti

**1**:

Il servizio CCM (Claude Code Multiplexer) consente di accedere da remoto all’abbonamento locale a Claude Code tramite token personalizzati, senza richiedere l’autenticazione OAuth sui client remoti.

Vedi [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Risolti i problemi di compatibilità con MPTCP **1**
* Correzioni e miglioramenti

**1**:

Per risolvere problemi di compatibilità, `auto_redirect` ora rifiuta le connessioni MPTCP per impostazione predefinita. Con la nuova opzione `exclude_mptcp` puoi fare in modo che queste connessioni aggirino sing-box.

Vedi [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Aggiornato uTLS alla versione v1.8.1 **1**
* Correzioni e miglioramenti

**1**:

Questo aggiornamento risolve un problema critico che poteva rendere riconoscibili le impronte simulate di Chrome. Vedi <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Aggiornato uTLS alla versione v1.8.1 **1**
* Correzioni e miglioramenti

**1**:

Questo aggiornamento risolve un problema critico che poteva rendere riconoscibili le impronte simulate di Chrome. Vedi <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Ripristinato il supporto mancante per mTLS nelle opzioni del client **1**
* Correzioni e miglioramenti

Vedi [TLS](/configuration/shared/tls/).

#### 1.12.9

* Correzioni e miglioramenti

#### 1.13.0-alpha.16

* Aggiunte alle opzioni TLS le preferenze per le curve e il supporto per il pinning della chiave pubblica tramite SHA-256 e per mTLS **1**
* Correzioni e miglioramenti

Vedi [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Aggiornato quic-go alla versione v0.54.0
* Aggiornato gVisor alla versione v20250811
* Aggiornato Tailscale alla versione v1.86.5
* Correzioni e miglioramenti

#### 1.12.8

* Correzioni e miglioramenti

#### 1.13.0-alpha.11

* Correzioni e miglioramenti

#### 1.12.5

* Correzioni e miglioramenti

#### 1.13.0-alpha.10

* Migliorato il supporto per kTLS **1**
* Correzioni e miglioramenti

**1**:

kTLS ora è compatibile anche con implementazioni TLS personalizzate diverse da uTLS.

#### 1.12.4

* Correzioni e miglioramenti

#### 1.12.3

* Correzioni e miglioramenti

#### 1.12.2

* Correzioni e miglioramenti

#### 1.12.1

* Correzioni e miglioramenti

#### 1.12.0

* Riprogettati i server DNS **1**
* Aggiunte opzioni per il resolver dei domini**2**
* Aggiunto il supporto per la frammentazione TLS e dei record TLS alle opzioni di instradamento e alle opzioni TLS degli outbound **3**
* Aggiunte opzioni per i certificati **4**
* Aggiunti l’endpoint e il server DNS Tailscale **5**
* Rimosso il supporto per go1.22 **6**
* Aggiunto il protocollo AnyTLS **7**
* Adottata l’implementazione di ECH della libreria standard **8**
* Aggiunto il rilevamento del protocollo NTP **9**
* Aggiunto il supporto per i caratteri jolly nell’SNI dell’inbound ShadowTLS **10**
* Migliorato `auto_redirect` **11**
* Aggiunte opzioni di controllo per i socket di ascolto **12**
* Aggiunto il servizio DERP **13**
* Aggiunti il servizio e il server DNS Resolved **14**
* Aggiunto il servizio API SSM **15**
* Aggiunto il supporto per gli indirizzi di loopback in TUN **16**
* Migliorate le prestazioni di TUN sulle piattaforme Apple **17**
* Aggiornato quic-go alla versione v0.52.0
* Aggiornato gVisor alla versione 20250319.0
* Aggiornamenti sulla disponibilità dei client grafici negli store **18**

**1**:

I server DNS sono stati riprogettati per migliorare le prestazioni e la scalabilità.

Vedi [Server DNS](/configuration/dns/server/).

Per la migrazione, vedi [Passaggio ai nuovi formati dei server DNS](/migration/#migrazione-ai-nuovi-formati-di-server-dns-migrate-to-new-dns-server-formats).

La compatibilità con i vecchi formati verrà rimossa in sing-box 1.14.0.

**2**:

Le regole DNS legacy `outbound` sono deprecate e possono essere sostituite dalla nuova opzione `domain_resolver`.

Vedi [Campi di connessione](/configuration/shared/dial/#domain_resolver) e [Instradamento](/configuration/route/#default_domain_resolver).

Per la migrazione, vedi [Migrazione degli elementi outbound delle regole DNS al resolver dei domini](/migration/#migrazione-degli-elementi-outbound-delle-regole-dns-al-risolutore-di-domini-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Vedi [Azione di instradamento](/configuration/route/rule_action/#tls_fragment) e [TLS](/configuration/shared/tls/).

**4**:

Le nuove opzioni per i certificati consentono di gestire l’elenco predefinito dei certificati X.509 delle CA attendibili.

Per l’elenco dei certificati di sistema è stato risolto un problema che impediva a Go di leggere correttamente i certificati attendibili di Android.

In alternativa, puoi usare la Mozilla Included List o aggiungere manualmente i certificati attendibili.

Vedi [Certificato](/configuration/certificate/).

**5**:

Vedi [Tailscale](/configuration/endpoint/tailscale/).

**6**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.12.0 è necessario almeno Go 1.23.

Per chi usa Windows 7, i binari legacy continuano a essere compilati con Go 1.23 e le patch di [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Il nuovo protocollo AnyTLS si propone di attenuare le caratteristiche distintive del traffico proxy TLS e introduce un nuovo schema di multiplexing.

Vedi [Inbound AnyTLS](/configuration/inbound/anytls/) e [Outbound AnyTLS](/configuration/outbound/anytls/).

**8**:

Vedi [TLS](/configuration/shared/tls).

Il tag di compilazione `with_ech` non è più necessario ed è stato rimosso.

**9**:

Vedi [Rilevamento del protocollo](/configuration/route/sniff/).

**10**:

Vedi [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` ora risolve i problemi di compatibilità tra TUN e le reti bridge di Docker. Vedi [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Ora puoi impostare `bind_interface`, `routing_mark` e `reuse_addr` nei campi di ascolto.

Vedi [Campi di ascolto](/configuration/shared/listen/).

**13**:

Il servizio DERP è un server DERP di Tailscale simile a [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Vedi [Servizio DERP](/configuration/service/derp/).

**14**:

Il servizio Resolved simula il servizio D-Bus di systemd-resolved per ricevere le impostazioni DNS da altri programmi (ad esempio NetworkManager) e fornire la risoluzione DNS.

Vedi [Servizio Resolved](/configuration/service/resolved/) e [Server DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Il servizio API SSM è un server API RESTful per la gestione dei server Shadowsocks.

Vedi [Servizio API SSM](/configuration/service/ssm-api/).

**16**:

TUN ora implementa StosVPN di SideStore.

Vedi [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Abbiamo migliorato notevolmente le prestazioni dell’inbound TUN sulle piattaforme Apple, soprattutto con lo stack gVisor.

I dati seguenti sono stati ottenuti con [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) su un MacBook Pro con chip M4.

| Versione | Stack | MTU | Caricamento | Scaricamento |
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

Continuiamo a riscontrare problemi nell’aggiornare le app di sing-box sull’App Store e sul Play Store. Riteniamo impossibile recuperarle finché non le avremo riscritte e sottoposte nuovamente a revisione. Dopo questa versione non ripeteremo più l’avviso, salvo novità.

### 1.11.15

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.32

* Migliorate le prestazioni di TUN sulle piattaforme Apple **1**
* Correzioni e miglioramenti

**1**:

Abbiamo migliorato notevolmente le prestazioni dell’inbound TUN sulle piattaforme Apple, soprattutto con lo stack gVisor.

### 1.11.14

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.24

* Ora è possibile abilitare contemporaneamente `tls_fragment` e `tls_record_fragment` **1**
* Aggiunte le opzioni di frammentazione anche alla configurazione del client TLS **2**
* Correzioni e miglioramenti

**1**:

Solo per il debug. Se la frammentazione dei record funziona, si consiglia di disabilitare questa opzione.

Vedi [Azione di instradamento](/configuration/route/rule_action/#tls_fragment).

**2**:

Vedi [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Aggiunto il supporto per gli indirizzi di loopback in TUN **1**
* Aggiunto il supporto per la cache in ssm-api **2**
* Correzioni e miglioramenti

**1**:

TUN ora implementa StosVPN di SideStore.

Vedi [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Vedi [Servizio API SSM](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Ripristinata l’opzione `home` mancante nel servizio DERP **1**
* Correzioni e miglioramenti

**1**:

Ora puoi scegliere cosa mostrare nella pagina iniziale di DERP, come con il flag `-home` di derper.

Vedi [DERP](/configuration/service/derp/#home).

### 1.11.13

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.17

* Aggiornato quic-go alla versione v0.52.0
* Correzioni e miglioramenti

#### 1.12.0-beta.15

* Aggiunto il servizio DERP **1**
* Aggiunti il servizio e il server DNS Resolved **2**
* Aggiunto il servizio API SSM **3**
* Correzioni e miglioramenti

**1**:

Il servizio DERP è un server DERP di Tailscale simile a [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Vedi [Servizio DERP](/configuration/service/derp/).

**2**:

Il servizio Resolved simula il servizio D-Bus di systemd-resolved per ricevere le impostazioni DNS da altri programmi (ad esempio NetworkManager) e fornire la risoluzione DNS.

Vedi [Servizio Resolved](/configuration/service/resolved/) e [Server DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Il servizio API SSM è un server API RESTful per la gestione dei server Shadowsocks.

Vedi [Servizio API SSM](/configuration/service/ssm-api/).

### 1.11.11

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.13

* Aggiunte opzioni di instradamento per la frammentazione dei record TLS **1**
* Aggiunta l’opzione `accept_routes` mancante per Tailscale **2**
* Correzioni e miglioramenti

**1**:

Vedi [Azione di instradamento](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Vedi [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Aggiunte opzioni di controllo per i socket di ascolto **1**
* Correzioni e miglioramenti

**1**:

Ora puoi impostare `bind_interface`, `routing_mark` e `reuse_addr` nei campi di ascolto.

Vedi [Campi di ascolto](/configuration/shared/listen/).

### 1.11.10

* Annullata la deprecazione dell’outbound `block` **1**
* Correzioni e miglioramenti

**1**:

Poiché non abbiamo ancora un’alternativa all’uso dell’outbound `block` nei selettori, abbiamo deciso di revocare temporaneamente la deprecazione dell’outbound `block` finché non sarà disponibile un’alternativa.

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.9

* Aggiornato quic-go alla versione v0.51.0
* Correzioni e miglioramenti

### 1.11.9

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.5

* Correzioni e miglioramenti

### 1.11.8

* Migliorato `auto_redirect` **1**
* Correzioni e miglioramenti

**1**:

`auto_redirect` ora risolve i problemi di compatibilità tra TUN e le reti bridge di Docker. Vedi [TUN](/configuration/inbound/tun/#auto_redirect).

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.3

* Correzioni e miglioramenti

### 1.11.7

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-beta.1

* Correzioni e miglioramenti

**1**:

`auto_redirect` ora risolve i problemi di compatibilità tra TUN e le reti bridge di Docker. Vedi [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-alpha.19

* Aggiornato gVisor alla versione 20250319.0
* Correzioni e miglioramenti

#### 1.12.0-alpha.18

* Aggiunto il supporto per i caratteri jolly nell’SNI dell’inbound ShadowTLS **1**
* Correzioni e miglioramenti

**1**:

Vedi [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Aggiunto il rilevamento del protocollo NTP **1**
* Correzioni e miglioramenti

**1**:

Vedi [Rilevamento del protocollo](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Aggiornato il comportamento di `domain_resolver` **1**
* Correzioni e miglioramenti

**1**:

Quando è configurato un solo server DNS, ora è facoltativo specificare `route.default_domain_resolver` o `outbound.domain_resolver`.

Vedi [Campi di connessione](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Correzioni e miglioramenti

_Per il momento non possiamo aggiornare le app di sing-box sull’App Store perché in fase di revisione ci è stata erroneamente contestata una violazione delle regole (il problema non riguarda chi usa TestFlight)._

#### 1.12.0-alpha.13

* Trasformato il server DNS `predefined` in un’azione delle regole DNS **1**
* Correzioni e miglioramenti

**1**:

Vedi [Azione della regola DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Correzioni e miglioramenti

#### 1.12.0-alpha.11

* Correzioni e miglioramenti

#### 1.12.0-alpha.10

* Aggiunto il protocollo AnyTLS **1**
* Migliorata l’azione di instradamento `resolve` **2**
* Adottata l’implementazione di ECH della libreria standard **3**
* Correzioni e miglioramenti

**1**:

Il nuovo protocollo AnyTLS si propone di attenuare le caratteristiche distintive del traffico proxy TLS e introduce un nuovo schema di multiplexing.

Vedi [Inbound AnyTLS](/configuration/inbound/anytls/) e [Outbound AnyTLS](/configuration/outbound/anytls/).

**2**:

L’azione di instradamento `resolve` ora accetta `disable_cache` e altre opzioni come le azioni di instradamento DNS. Vedi [Azione di instradamento](/configuration/route/rule_action).

**3**:

Vedi [TLS](/configuration/shared/tls).

Il tag di compilazione `with_ech` non è più necessario ed è stato rimosso.

#### 1.12.0-alpha.7

* Aggiunto il server DNS Tailscale **1**
* Correzioni e miglioramenti

**1**:

Vedi [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Aggiunto l’endpoint Tailscale **1**
* Rimosso il supporto per go1.22 **2**
* Correzioni e miglioramenti

**1**:

Vedi [Tailscale](/configuration/endpoint/tailscale/).

**2**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.12.0 è necessario almeno Go 1.23.

Per chi usa Windows 7, i binari legacy continuano a essere compilati con Go 1.23 e le patch di [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Correzioni e miglioramenti

_Questa versione sostituisce la 1.11.2 perché un errore nel processo di integrazione continua ha causato la pubblicazione di binari errati._

#### 1.12.0-alpha.5

* Correzioni e miglioramenti

### 1.11.1

* Correzioni e miglioramenti

#### 1.12.0-alpha.2

* Aggiornato quic-go alla versione v0.49.0
* Correzioni e miglioramenti

#### 1.12.0-alpha.1

* Riprogettati i server DNS **1**
* Aggiunte opzioni per il resolver dei domini**2**
* Aggiunte opzioni di instradamento per la frammentazione TLS **3**
* Aggiunte opzioni per i certificati **4**

**1**:

I server DNS sono stati riprogettati per migliorare le prestazioni e la scalabilità.

Vedi [Server DNS](/configuration/dns/server/).

Per la migrazione, vedi [Passaggio ai nuovi formati dei server DNS](/migration/#migrazione-ai-nuovi-formati-di-server-dns-migrate-to-new-dns-server-formats).

La compatibilità con i vecchi formati verrà rimossa in sing-box 1.14.0.

**2**:

Le regole DNS legacy `outbound` sono deprecate e possono essere sostituite dalla nuova opzione `domain_resolver`.

Vedi [Campi di connessione](/configuration/shared/dial/#domain_resolver) e [Instradamento](/configuration/route/#default_domain_resolver).

Per la migrazione, vedi [Migrazione degli elementi outbound delle regole DNS al resolver dei domini](/migration/#migrazione-degli-elementi-outbound-delle-regole-dns-al-risolutore-di-domini-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Le nuove opzioni di instradamento per la frammentazione TLS consentono di frammentare gli handshake TLS per aggirare i firewall.

Questa funzionalità è pensata per aggirare firewall semplici basati sul **confronto dei pacchetti in chiaro** e non va usata per eludere sistemi di censura veri e propri.

Poiché non è ottimizzata per le prestazioni, va applicata solo ai nomi dei server di cui è noto il blocco e non a tutte le connessioni.

Vedi [Azione di instradamento](/configuration/route/rule_action/#tls_fragment).

**4**:

Le nuove opzioni per i certificati consentono di gestire l’elenco predefinito dei certificati X.509 delle CA attendibili.

Per l’elenco dei certificati di sistema è stato risolto un problema che impediva a Go di leggere correttamente i certificati attendibili di Android.

In alternativa, puoi usare la Mozilla Included List o aggiungere manualmente i certificati attendibili.

Vedi [Certificato](/configuration/certificate/).

### 1.11.0

Modifiche principali dalla versione 1.10

* Introdotte le azioni delle regole **1**
* Migliorata la compatibilità di TUN **3**
* Integrate le opzioni di instradamento nelle azioni di instradamento **4**
* Aggiunti gli elementi di regola `network_type`, `network_is_expensive` e `network_is_constrainted` **5**
* Aggiunto il supporto per le connessioni su più reti **6**
* Aggiunta l’opzione DNS `cache_capacity` **7**
* Aggiunte le opzioni di instradamento `override_address` e `override_port` **8**
* Convertito l’outbound WireGuard in un endpoint **9**
* Aggiunto il supporto per GSO UDP in WireGuard
* Reso adattivo l’uso di GSO **10**
* Aggiunta un’opzione di instradamento per il timeout UDP **11**
* Aggiunte altre opzioni di mascheramento per Hysteria2 **12**
* Aggiunto il comando `rule-set merge`
* Aggiunto il supporto per il cambio periodico di porta in Hysteria2 **13**
* Aggiornato il comportamento di `ignore_client_bandwidth` in Hysteria2 **14**

**1**:

Le nuove azioni delle regole sostituiscono i campi legacy degli inbound e i campi degli outbound speciali e possono essere usate per il pre-match **2**.

Vedi [Regola](/configuration/route/rule/), [Azione della regola](/configuration/route/rule_action/), [Regola DNS](/configuration/dns/rule/) e [Azione della regola DNS](/configuration/dns/rule_action/).

Per la migrazione, vedi [Migrazione degli outbound speciali legacy alle azioni delle regole](/migration/#migrazione-degli-outbound-speciali-legacy-alle-azioni-delle-regole-migrate-legacy-special-outbounds-to-rule-actions), [Migrazione dei campi legacy degli inbound alle azioni delle regole](/migration/#migrazione-dei-campi-inbound-legacy-alle-azioni-delle-regole-migrate-legacy-inbound-fields-to-rule-actions) e [Migrazione delle opzioni legacy di instradamento DNS alle azioni delle regole](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Simile al pre-match di Surge.

In particolare, per migliorare la compatibilità di TUN, le nuove azioni delle regole consentono di rifiutare le connessioni prima che vengano stabilite, inviando un TCP RST per le connessioni TCP o un messaggio ICMP di porta irraggiungibile per i pacchetti UDP.

Vedi [Azione della regola](/configuration/route/rule_action/).

**3**:

Quando è abilitato lo stack TUN `gvisor`, anche se la richiesta supera la fase di instradamento, in caso di errore durante l’apertura della connessione in uscita non è necessario stabilire la connessione in entrata e viene restituito un TCP RST.

**4**:

Le opzioni di instradamento nelle azioni di instradamento DNS non saranno più considerate deprecate. Vedi [Azione di instradamento DNS](/configuration/dns/rule_action/).

Ora puoi configurare anche `udp_disable_domain_unmapping` e `udp_connect` nell’azione di instradamento. Vedi [Azione di instradamento](/configuration/route/rule_action/).

**5**:

Nei client grafici i nuovi elementi delle regole di instradamento consentono di verificare il tipo di rete (Wi‑Fi, rete cellulare e così via), se la rete è a consumo e se è attiva la modalità “Consumo limitato di dati”.

Vedi [Regola di instradamento](/configuration/route/rule/), [Regola di instradamento DNS](/configuration/dns/rule/) e [Regola headless](/configuration/rule-set/headless-rule/).

**6**:

Simile alla strategia di Surge.

Le nuove opzioni consentono di connettersi tramite più interfacce di rete, di preferire un tipo di interfaccia o di usarlo in esclusiva e di configurare un timeout per il passaggio ad altre interfacce.

Vedi [Campi di connessione](/configuration/shared/dial/#network_strategy), [Azione della regola](/configuration/route/rule_action/#network_strategy) e [Instradamento](/configuration/route/#default_network_strategy).

**7**:

Vedi [DNS](/configuration/dns/#cache_capacity).

**8**:

Vedi [Azione della regola](/configuration/route/rule_action/#override_address) e [Migrazione dei campi di sostituzione della destinazione alle opzioni di instradamento](/migration/#migrazione-dei-campi-di-sovrascrittura-della-destinazione-alle-opzioni-di-instradamento-migrate-destination-override-fields-to-route-options).

**9**:

Il nuovo endpoint WireGuard combina le funzionalità di inbound e outbound. Il vecchio outbound verrà rimosso in sing-box 1.13.0.

Vedi [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/) e [Migrazione dei campi dell’outbound WireGuard alle opzioni di instradamento](/migration/#migrazione-delloutbound-wireguard-a-endpoint-migrate-wireguard-outbound-to-endpoint).

**10**:

Per l’outbound e l’endpoint WireGuard, GSO verrà abilitato automaticamente ove disponibile. Vedi [Outbound WireGuard](/configuration/outbound/wireguard/#gso).

Il supporto per GSO è stato rimosso da TUN. Vedi [Funzionalità deprecate](/deprecated/#opzione-gso-in-tun-gso-option-in-tun).

**11**:

Vedi [Azione della regola](/configuration/route/rule_action/#udp_timeout).

**12**:

Vedi [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Vedi [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Quando `up_mbps` e `down_mbps` sono impostati, `ignore_client_bandwidth` impedisce invece ai client di usare il controllo della congestione BBR.

### 1.10.7

* Correzioni e miglioramenti

#### 1.11.0-beta.20

* Aggiornato il comportamento di `ignore_client_bandwidth` in Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Quando `up_mbps` e `down_mbps` sono impostati, `ignore_client_bandwidth` impedisce invece ai client di usare il controllo della congestione BBR.

Vedi [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Aggiunto il supporto per il cambio periodico di porta in Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Vedi [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Ora è possibile aggiungere alle rotte set di indirizzi da includere o escludere **1**
* Correzioni e miglioramenti

**1**:

Quando `auto_redirect` non è abilitato, `route[_exclude]_address_set` viene aggiunto direttamente alle rotte TUN (equivale a `route[_exclude]_address`).

La funzionalità **non è disponibile nel client grafico per Android** perché VpnService di Android non riesce a gestire un gran numero di rotte (DeadSystemException). Funziona regolarmente in tutti i client da riga di comando e sulle piattaforme Apple.

Vedi [route_address_set](/configuration/inbound/tun/#route_address_set) e [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Aggiunto il comando `rule-set merge`
* Correzioni e miglioramenti

#### 1.11.0-beta.3

* Aggiunte altre opzioni di mascheramento per Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Vedi [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Aggiornato quic-go alla versione v0.48.2
* Correzioni e miglioramenti

#### 1.11.0-alpha.22

* Aggiunta un’opzione di instradamento per il timeout UDP **1**
* Correzioni e miglioramenti

**1**:

Vedi [Azione della regola](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Aggiunto il supporto per GSO UDP in WireGuard
* Reso adattivo l’uso di GSO **1**

**1**:

Per l’outbound e l’endpoint WireGuard, GSO verrà abilitato automaticamente ove disponibile. Vedi [Outbound WireGuard](/configuration/outbound/wireguard/#gso).

Il supporto per GSO è stato rimosso da TUN. Vedi [Funzionalità deprecate](/deprecated/#opzione-gso-in-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Convertito l’outbound WireGuard in un endpoint **1**
* Correzioni e miglioramenti

**1**:

Il nuovo endpoint WireGuard combina le funzionalità di inbound e outbound. Il vecchio outbound verrà rimosso in sing-box 1.13.0.

Vedi [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/) e [Migrazione dei campi dell’outbound WireGuard alle opzioni di instradamento](/migration/#migrazione-delloutbound-wireguard-a-endpoint-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Aggiunti avvisi di deprecazione
* Corretto l’inoltro tramite proxy delle connessioni WebSocket negli inbound HTTP e mixed
* Correzioni e miglioramenti

#### 1.11.0-alpha.18

* Correzioni e miglioramenti

#### 1.11.0-alpha.16

* Aggiunta l’opzione DNS `cache_capacity` **1**
* Aggiunte le opzioni di instradamento `override_address` e `override_port` **2**
* Correzioni e miglioramenti

**1**:

Vedi [DNS](/configuration/dns/#cache_capacity).

**2**:

Vedi [Azione della regola](/configuration/route/rule_action/#override_address) e [Migrazione dei campi di sostituzione della destinazione alle opzioni di instradamento](/migration/#migrazione-dei-campi-di-sovrascrittura-della-destinazione-alle-opzioni-di-instradamento-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Migliorato il supporto per le connessioni su più reti **1**
* Correzioni e miglioramenti

**1**:

Le nuove opzioni consentono di configurare in modo flessibile la strategia di rete.

Vedi [Campi di connessione](/configuration/shared/dial/#network_strategy), [Azione della regola](/configuration/route/rule_action/#network_strategy) e [Instradamento](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Aggiunto il supporto per le connessioni su più reti **1**
* Correzioni e miglioramenti

**1**:

Simile alla strategia di Surge.

Le nuove opzioni consentono di connettersi tramite più interfacce di rete, di preferire un tipo di interfaccia o di usarlo in esclusiva e di configurare un timeout per il passaggio ad altre interfacce.

Vedi [Campi di connessione](/configuration/shared/dial/#network_strategy), [Azione della regola](/configuration/route/rule_action/#network_strategy) e [Instradamento](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Correzioni e miglioramenti

#### 1.11.0-alpha.12

* Integrate le opzioni di instradamento nelle azioni di instradamento **1**
* Aggiunti gli elementi di regola `network_type`, `network_is_expensive` e `network_is_constrainted` **2**
* Correzioni e miglioramenti

**1**:

Le opzioni di instradamento nelle azioni di instradamento DNS non saranno più considerate deprecate. Vedi [Azione di instradamento DNS](/configuration/dns/rule_action/).

Ora puoi configurare anche `udp_disable_domain_unmapping` e `udp_connect` nell’azione di instradamento. Vedi [Azione di instradamento](/configuration/route/rule_action/).

**2**:

Nei client grafici i nuovi elementi delle regole di instradamento consentono di verificare il tipo di rete (Wi‑Fi, rete cellulare e così via), se la rete è a consumo e se è attiva la modalità “Consumo limitato di dati”.

Vedi [Regola di instradamento](/configuration/route/rule/), [Regola di instradamento DNS](/configuration/dns/rule/) e [Regola headless](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Migliorata la compatibilità di TUN **1**
* Correzioni e miglioramenti

**1**:

Quando è abilitato lo stack TUN `gvisor`, anche se la richiesta supera la fase di instradamento, in caso di errore durante l’apertura della connessione in uscita non è necessario stabilire la connessione in entrata e viene restituito un TCP RST.

#### 1.11.0-alpha.7

* Introdotte le azioni delle regole **1**

**1**:

Le nuove azioni delle regole sostituiscono i campi legacy degli inbound e i campi degli outbound speciali e possono essere usate per il pre-match **2**.

Vedi [Regola](/configuration/route/rule/), [Azione della regola](/configuration/route/rule_action/), [Regola DNS](/configuration/dns/rule/) e [Azione della regola DNS](/configuration/dns/rule_action/).

Per la migrazione, vedi [Migrazione degli outbound speciali legacy alle azioni delle regole](/migration/#migrazione-degli-outbound-speciali-legacy-alle-azioni-delle-regole-migrate-legacy-special-outbounds-to-rule-actions), [Migrazione dei campi legacy degli inbound alle azioni delle regole](/migration/#migrazione-dei-campi-inbound-legacy-alle-azioni-delle-regole-migrate-legacy-inbound-fields-to-rule-actions) e [Migrazione delle opzioni legacy di instradamento DNS alle azioni delle regole](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Simile al pre-match di Surge.

In particolare, per migliorare la compatibilità di TUN, le nuove azioni delle regole consentono di rifiutare le connessioni prima che vengano stabilite, inviando un TCP RST per le connessioni TCP o un messaggio ICMP di porta irraggiungibile per i pacchetti UDP.

Vedi [Azione della regola](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Aggiornato quic-go alla versione v0.48.1
* Corretta l’impostazione del gateway per TUN
* Correzioni e miglioramenti

#### 1.11.0-alpha.2

* Aggiunti avvisi per l’uso di funzionalità deprecate
* Correzioni e miglioramenti

#### 1.11.0-alpha.1

* Aggiornato quic-go alla versione v0.48.0
* Correzioni e miglioramenti

### 1.10.1

* Correzioni e miglioramenti

### 1.10.0

Modifiche principali dalla versione 1.9

* Introdotto il reindirizzamento automatico **1**
* Aggiunto il supporto per AdGuard DNS Filter **2**
* Unificati i campi degli indirizzi TUN **3**
* Aggiunte opzioni di personalizzazione per `auto-route` e `auto-redirect` **4**
* Rimosso il supporto per go1.18 e go1.19 **5**
* Aggiunto il supporto per le virgole finali nella configurazione JSON
* Migliorato il rilevamento dei protocolli **6**
* Aggiunto il nuovo tipo `inline` per i set di regole **7**
* Aggiunte opzioni di controllo degli accessi per l’API Clash **8**
* Aggiunto l’elemento `rule_set_ip_cidr_accept_empty` alle regole di filtro degli indirizzi DNS **9**
* Aggiunto il supporto per il ricaricamento automatico dei set di regole locali
* Aggiornato l’uso di fsnotify **10**
* Aggiunto il supporto per gli indirizzi IP al comando `rule-set match`
* Aggiunto il comando `rule-set decompile`
* Aggiunto l’elemento di regola `process_path_regex`
* Aggiornato uTLS alla versione v1.6.7 **11**
* Ottimizzato l’uso della memoria da parte dei set di regole **12**

**1**:

La nuova funzione di reindirizzamento automatico consente a TUN di configurare automaticamente il reindirizzamento delle connessioni per migliorare le prestazioni del proxy.

Quando il reindirizzamento automatico è abilitato, le nuove opzioni per i set di indirizzi di instradamento consentono di configurare automaticamente nel firewall le regole CIDR degli IP di destinazione contenute nel set di regole specificato.

A seconda della configurazione, il traffico diretto alle destinazioni specificate o a quelle non specificate evita le rotte di sing-box per migliorare le prestazioni (ad esempio per mantenere l’accelerazione hardware del traffico diretto sul router).

Vedi [TUN](/configuration/inbound/tun).

**2**:

La nuova funzionalità consente di usare gli elenchi di AdGuard DNS Filter in sing-box senza AdGuard Home.

Vedi [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Vedi [Migrazione](/migration/#i-campi-di-indirizzo-tun-sono-stati-unificati-tun-address-fields-are-merged).

**4**:

Vedi [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) e [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.10.0 è necessario almeno Go 1.20.

**6**:

Aggiunto il rilevamento dei protocolli BitTorrent, DTLS, RDP e SSH.

Il rilevatore QUIC ora estrae correttamente il nome del server dalle richieste di Chromium e riconosce i client QUIC più comuni, tra cui Chromium, Safari, Firefox e quic-go (incluso uquic che si presenta come Chrome).

**7**:

Il nuovo tipo inline dei [set di regole](/configuration/rule-set/), ora anche predefinito, consente di scrivere direttamente regole headless senza creare un file per il set di regole.

**8**:

Con le nuove opzioni di controllo degli accessi puoi consentire alle dashboard di Clash di accedere all’API Clash sulla rete locale e limitare manualmente l’accesso all’API a determinati siti web anziché consentirlo a tutti.

Vedi [API Clash](/configuration/experimental/clash-api/).

**9**:

Vedi [Regola DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box ora usa correttamente fsnotify e continua a monitorare il file di destinazione anche se viene eliminato o ricreato tramite una ridenominazione (ad esempio con `mv`).

La modifica riguarda tutte le opzioni di percorso che supportano il ricaricamento, tra cui `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` e `rule_set.path`.

**11**:

Alcune impronte legacy di Chrome sono state rimosse. Al loro posto verrà usata l’impronta chrome. Vedi [utls](/configuration/shared/tls#utls).

**12**:

Vedi [Formato sorgente](/configuration/rule-set/source-format/#version).

### 1.9.7

* Correzioni e miglioramenti

#### 1.10.0-beta.11

* Aggiornato uTLS alla versione v1.6.7 **1**

**1**:

Alcune impronte legacy di Chrome sono state rimosse. Al loro posto verrà usata l’impronta chrome. Vedi [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Aggiunto l’elemento di regola `process_path_regex`
* Correzioni e miglioramenti

_Le versioni autonome di sing-box per macOS (>=1.9.5/<1.10.0-beta.11) ora non si avviano e non mostrano alcun errore. Per avviarle è necessario concedere manualmente all’estensione di sistema l’autorizzazione **Accesso completo al disco**, probabilmente a causa di una modifica dei criteri di sicurezza di Apple. Nelle prossime versioni mostreremo un avviso._

### 1.9.6

* Correzioni e miglioramenti

### 1.9.5

* Aggiornato quic-go alla versione v0.47.0
* Risolto un problema che impediva al dialer diretto di risolvere i nomi di dominio
* Risolto un problema per cui il recupero di una cache DNS vuota non restituiva un errore
* Corretta la compilazione con go1.23
* Corretto il rilevamento dei protocolli nei flussi
* Corretto un reindirizzamento errato in clash-api
* Risolta una perdita di risorse nel canale degli eventi di WireGuard
* Risolto un problema per cui le connessioni nella cache ignoravano le scadenze di lettura
* Corretta la selezione di un’interfaccia disconnessa come predefinita su Windows
* Aggiornati gli identificatori dei bundle dei client per le piattaforme Apple **1**

**1**:

Vedi [Migrazione](/migration/#aggiornamento-dei-bundle-identifier-nei-client-per-piattaforme-apple-bundle-identifier-updates-in-apple-platform-clients).

Stiamo ancora lavorando per rendere di nuovo disponibili tutte le app di sing-box sull’App Store. Contiamo di riuscirci entro una settimana (SFI è già disponibile sull’App Store e le altre app su TestFlight).

#### 1.10.0-beta.8

* Correzioni e miglioramenti

_Con l’aiuto di un utente della rete, stiamo lavorando per rendere di nuovo disponibili le app di sing-box sull’App Store. Contiamo di riuscirci entro un mese (sono già disponibili su TestFlight)._

#### 1.10.0-beta.7

* Aggiornato quic-go alla versione v0.47.0
* Correzioni e miglioramenti

#### 1.10.0-beta.6

* Aggiunto il rilevamento del protocollo RDP
* Correzioni e miglioramenti

#### 1.10.0-beta.5

* Aggiunto il supporto per PNA all’[API Clash](/configuration/experimental/clash-api/)
* Correzioni e miglioramenti

#### 1.10.0-beta.3

* Aggiunto il rilevamento del protocollo SSH
* Correzioni e miglioramenti

#### 1.10.0-beta.2

* Compilato con go1.23
* Correzioni e miglioramenti

### 1.9.4

* Aggiornato quic-go alla versione v0.46.0
* Aggiornato il controllo della congestione BBR di Hysteria2
* Applicata la strategia di dominio al filtraggio di ipv4hint e ipv6hint nei record HTTPS
* Risolto un arresto anomalo su Android durante l’uso delle regole per i processi
* Corretto il problema per cui le regole di filtro degli indirizzi accettavano query diverse da quelle per gli indirizzi IP
* Corretto il server UDP degli inbound Shadowsocks AEAD multiutente
* Corretti i protocolli predefiniti per la negoziazione nel trasporto QUIC di V2Ray
* Corretto il valore finale predefinito delle opzioni di configurazione degli intervalli di porte
* Corretto il ripristino dei trasporti V2Ray
* Risolto un panic causato dalla generazione di chiavi duplicate per `domain_suffix` nei set di regole
* Risolta una perdita di connessioni UDP durante il rilevamento dei protocolli
* Correzioni e miglioramenti

_A causa di problemi con il nostro account sviluppatore Apple, temporaneamente non è possibile scaricare o aggiornare le app di sing-box sulle piattaforme Apple. Se la tua azienda o organizzazione vuole aiutarci a tornare sull’App Store, [contattaci](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Aggiornato quic-go alla versione v0.46.0
* Correzioni e miglioramenti

#### 1.10.0-alpha.25

* Aggiunto il supporto per AdGuard DNS Filter **1**

**1**:

La nuova funzionalità consente di usare gli elenchi di AdGuard DNS Filter in sing-box senza AdGuard Home.

Vedi [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Aggiunto il supporto per Chromium al rilevatore QUIC
* Aggiunto il riconoscimento del tipo di client al rilevatore QUIC **1**
* Correzioni e miglioramenti

**1**:

Il rilevatore QUIC ora estrae correttamente il nome del server dalle richieste di Chromium e riconosce i client QUIC più comuni, tra cui Chromium, Safari, Firefox e quic-go (incluso uquic che si presenta come Chrome).

Vedi [Rilevamento del protocollo](/configuration/route/sniff/) e [Regola di instradamento](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Ottimizzato l’uso della memoria da parte dei set di regole **1**
* Correzioni e miglioramenti

**1**:

Vedi [Formato sorgente](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Aggiunto il rilevamento del protocollo DTLS
* Correzioni e miglioramenti

#### 1.10.0-alpha.19

* Aggiunto il comando `rule-set decompile`
* Aggiunto il supporto per gli indirizzi IP al comando `rule-set match`
* Correzioni e miglioramenti

#### 1.10.0-alpha.18

* Aggiunto il nuovo tipo `inline` per i set di regole **1**
* Aggiunto il supporto per il ricaricamento automatico dei set di regole locali
* Aggiornato l’uso di fsnotify **2**
* Correzioni e miglioramenti

**1**:

Il nuovo tipo inline dei [set di regole](/configuration/rule-set/), ora anche predefinito, consente di scrivere direttamente regole headless senza creare un file per il set di regole.

**2**:

sing-box ora usa correttamente fsnotify e continua a monitorare il file di destinazione anche se viene eliminato o ricreato tramite una ridenominazione (ad esempio con `mv`).

La modifica riguarda tutte le opzioni di percorso che supportano il ricaricamento, tra cui `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` e `rule_set.path`.

#### 1.10.0-alpha.17

* Alcune modifiche un po’ caotiche **1**
* Rinominati gli elementi di regola `rule_set_ipcidr_match_source` **2**
* Aggiunto l’elemento `rule_set_ip_cidr_accept_empty` alle regole di filtro degli indirizzi DNS **3**
* Aggiornato quic-go alla versione v0.45.1
* Correzioni e miglioramenti

**1**:

Qualcosa potrebbe non funzionare. Segnalaci tutti i problemi che riscontri con questa versione.

**2**:

Gli elementi `rule_set_ipcidr_match_source` delle regole di instradamento e DNS sono stati rinominati in `rule_set_ip_cidr_match_source`. Il vecchio nome verrà rimosso in sing-box 1.11.0.

**3**:

Vedi [Regola DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Aggiunte opzioni di personalizzazione per `auto-route` e `auto-redirect` **1**
* Correzioni e miglioramenti

**1**:

Vedi [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) e [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Unificati i campi degli indirizzi TUN **1**
* Aggiunto il supporto per i set di indirizzi di instradamento nel reindirizzamento automatico **2**

**1**:

Vedi [Migrazione](/migration/#i-campi-di-indirizzo-tun-sono-stati-unificati-tun-address-fields-are-merged).

**2**:

La nuova funzionalità consentirà di configurare automaticamente nel firewall le regole CIDR degli IP di destinazione contenute nei set di regole specificati.

A seconda della configurazione, il traffico diretto alle destinazioni specificate o a quelle non specificate evita le rotte di sing-box per migliorare le prestazioni (ad esempio per mantenere l’accelerazione hardware del traffico diretto sul router).

Vedi [route_address_set](/configuration/inbound/tun/#route_address_set) e [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Corretta la configurazione della catena forward di nftables da parte del reindirizzamento automatico
* Correzioni e miglioramenti

### 1.9.3

* Correzioni e miglioramenti

#### 1.10.0-alpha.10

* Correzioni e miglioramenti

### 1.9.2

* Correzioni e miglioramenti

#### 1.10.0-alpha.8

* Rimosso il supporto per go1.18 e go1.19 **1**
* Aggiornato quic-go alla versione v0.45.0
* Aggiornato il controllo della congestione BBR di Hysteria2
* Correzioni e miglioramenti

**1**:

A causa di difficoltà di manutenzione, per compilare sing-box 1.10.0 è necessario almeno Go 1.20.

### 1.9.1

* Correzioni e miglioramenti

#### 1.10.0-alpha.7

* Correzioni e miglioramenti

#### 1.10.0-alpha.5

* Migliorato il reindirizzamento automatico **1**

**1**:

Aggiunti il supporto per nftables e l’intercettazione delle richieste DNS.

Gli inbound TUN con `auto_route` e `auto_redirect` ora funzionano come previsto sui router **senza interventi manuali**.

#### 1.10.0-alpha.4

* Corretto il reindirizzamento automatico **1**
* Migliorato l’instradamento automatico su Linux **2**

**1**:

Gli inbound TUN con `auto_route` e `auto_redirect` ora funzionano come previsto sui router.

**2**:

Gli inbound TUN con `auto_route` e `strict_route` ora funzionano come previsto su router e server, ma occorre aggiornare la configurazione di [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Spostato il reindirizzamento automatico in TUN **1**
* Correzioni e miglioramenti

**1**:

Aggiunto il supporto per Linux.

Vedi [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Aggiunto il supporto per le virgole finali nella configurazione JSON
* Aggiunto un sistema semplice di reindirizzamento automatico per Android **1**
* Aggiunto il rilevamento del protocollo BitTorrent **2**

**1**:

Consente di usare l’inbound redirect nel client sing-box per Android e configura automaticamente il reindirizzamento TCP su IPv4 tramite su.

Questo potrebbe alleviare i sintomi di chi soffre di disturbo ossessivo-compulsivo ed è convinto che redirect consenta di risparmiare energia rispetto al proxy HTTP di sistema.

Vedi [Redirect](/configuration/inbound/redirect/).

**2**:

Vedi [Rilevamento del protocollo](/configuration/route/sniff/).

### 1.9.0

* Correzioni e miglioramenti

Modifiche principali dalla versione 1.8

* Aggiornato il comportamento di `domain_suffix` **1**
* Aggiornato il formato di `process_path` su Windows **2**
* Aggiunti elementi per il filtro degli indirizzi nelle regole DNS **3**
* Aggiunto il supporto per le opzioni DNS `client-subnet` **4**
* Aggiunto il supporto per la cache delle risposte DNS rifiutate **5**
* Aggiunte le opzioni `bypass_domain` e `search_domain` per il proxy HTTP della piattaforma **6**
* Ripristinato l’elemento `rule_set_ipcidr_match_source` mancante nelle regole DNS **7**
* Aggiunta la gestione degli eventi di alimentazione di Windows
* La cache del trasporto DNS fake-ip ora è sempre disabilitata quando `dns.independent_cache` è disabilitato
* Migliorato il troncamento delle risposte DNS
* Aggiornato il protocollo Hysteria
* Aggiornato quic-go alla versione v0.43.1
* Aggiornato gVisor alla versione 20240422.0
* Mitigati gli attacchi TunnelVision **8**

**1**:

Vedi [Migrazione](/migration/#aggiornamento-del-comportamento-di-domain_suffix-domain_suffix-behavior-update).

**2**:

Vedi [Migrazione](/migration/#aggiornamento-del-formato-di-process_path-su-windows-process_path-format-update-on-windows).

**3**:

La nuova funzionalità DNS permette di escludere dal proxy i siti web cinesi con maggiore precisione tramite **fughe di dati DNS**. Se usi questo metodo, evita di usare il DNS locale in chiaro.

Vedi [Campi legacy di filtro degli indirizzi](/configuration/dns/rule#campi-legacy-di-filtro-degli-indirizzi-legacy-address-filter-fields).

Aggiornato l’[esempio di configurazione del client](/manual/proxy/client#uso-del-bypass-del-traffico-per-gli-utenti-cinesi-traffic-bypass-usage-for-chinese-users).

**4**:

Vedi [DNS](/configuration/dns), [Server DNS](/configuration/dns/server) e [Regole DNS](/configuration/dns/rule).

Poiché questa funzionalità evita la fuga di richieste DNS nel caso descritto in `alpha.1`, abbiamo aggiornato l’[esempio di configurazione del client](/manual/proxy/client#uso-del-bypass-del-traffico-per-gli-utenti-cinesi-traffic-bypass-usage-for-chinese-users).

**5**:

La nuova funzionalità consente di memorizzare nella cache fino alla scadenza i risultati della verifica dei [campi legacy di filtro degli indirizzi](/configuration/dns/rule/#campi-legacy-di-filtro-degli-indirizzi-legacy-address-filter-fields).

**6**:

Vedi l’inbound [TUN](/configuration/inbound/tun).

**7**:

Vedi [Regola DNS](/configuration/dns/rule/).

**8**:

Vedi [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Correzioni e miglioramenti

#### 1.9.0-rc.20

* Assegnata priorità a `*_route_address` nell’instradamento automatico su Linux
* Corretto il funzionamento di `*_route_address` nell’instradamento automatico su Darwin

#### 1.8.14

* Risolto un panic in Hysteria2
* Correzioni e miglioramenti

#### 1.9.0-rc.18

* Aggiunto il supporto per prefissi personalizzati nelle opzioni della sottorete del client EDNS0
* Risolto un arresto anomalo in Hysteria2
* Risolto il problema di danneggiamento di `store_rdrc`
* Aggiornato quic-go alla versione v0.43.1
* Correzioni e miglioramenti

#### 1.9.0-rc.16

* Mitigati gli attacchi TunnelVision **1**
* Correzioni e miglioramenti

**1**:

Vedi [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Correzioni e miglioramenti

#### 1.8.13

* Corretta la mappatura degli IP fittizi
* Correzioni e miglioramenti

#### 1.9.0-rc.14

* Correzioni e miglioramenti

#### 1.9.0-rc.13

* Aggiornato il protocollo Hysteria
* Aggiornato quic-go alla versione v0.43.0
* Aggiornato gVisor alla versione 20240422.0
* Correzioni e miglioramenti

#### 1.8.12

* Ora sono disponibili i repository ufficiali APT e DNF **1**
* Corretta la MTU dei pacchetti per i protocolli QUIC
* Correzioni e miglioramenti

**1**:

Sono incluse le versioni stabili e beta. Vedi <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Correzioni e miglioramenti

#### 1.8.11

* Correzioni e miglioramenti

#### 1.8.10

* Correzioni e miglioramenti

#### 1.9.0-beta.17

* Aggiornato `quic-go` alla versione v0.42.0
* Correzioni e miglioramenti

#### 1.9.0-beta.16

* Correzioni e miglioramenti

_Apple ha temporaneamente bloccato la distribuzione tramite TestFlight (forse per il numero eccessivo di versioni beta). Al momento non puoi partecipare al test, installare o aggiornare l’app beta di sing-box. Ti chiediamo di pazientare mentre la questione viene esaminata._

#### 1.9.0-beta.14

* Aggiornato gVisor alla versione 20240212.0-65-g71212d503
* Correzioni e miglioramenti

#### 1.8.9

* Correzioni e miglioramenti

#### 1.8.8

* Correzioni e miglioramenti

#### 1.9.0-beta.7

* Correzioni e miglioramenti

#### 1.9.0-beta.6

* Corretti gli elementi di filtro degli indirizzi nelle regole DNS **1**
* Corretto un problema per cui l’outbound DNS rispondeva con dati errati
* Correzioni e miglioramenti

**1**:

Risolto un problema per cui in alcune circostanze una regola DNS di filtro degli indirizzi veniva erroneamente rifiutata. Se hai abilitato `store_rdrc` per salvare i risultati, valuta la possibilità di svuotare il file di cache.

#### 1.8.7

* Correzioni e miglioramenti

#### 1.9.0-alpha.15

* Correzioni e miglioramenti

#### 1.9.0-alpha.14

* Migliorato il troncamento delle risposte DNS
* Correzioni e miglioramenti

#### 1.9.0-alpha.13

* Correzioni e miglioramenti

#### 1.8.6

* Correzioni e miglioramenti

#### 1.9.0-alpha.12

* Aggiunta la gestione degli eventi di alimentazione di Windows
* La cache del trasporto DNS fake-ip ora è sempre disabilitata quando `dns.independent_cache` è disabilitato
* Correzioni e miglioramenti

#### 1.9.0-alpha.11

* Ripristinato l’elemento `rule_set_ipcidr_match_source` mancante nelle regole DNS **1**
* Correzioni e miglioramenti

**1**:

Vedi [Regola DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Aggiunte le opzioni `bypass_domain` e `search_domain` per il proxy HTTP della piattaforma **1**
* Correzioni e miglioramenti

**1**:

Vedi l’inbound [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Aggiunto il supporto per la cache delle risposte DNS rifiutate **1**
* Correzioni e miglioramenti

**1**:

La nuova funzionalità consente di memorizzare nella cache fino alla scadenza i risultati della verifica dei [campi legacy di filtro degli indirizzi](/configuration/dns/rule/#campi-legacy-di-filtro-degli-indirizzi-legacy-address-filter-fields).

#### 1.9.0-alpha.7

* Aggiornato gVisor alla versione 20240206.0
* Correzioni e miglioramenti

#### 1.9.0-alpha.6

* Correzioni e miglioramenti

#### 1.9.0-alpha.3

* Aggiornato `quic-go` alla versione v0.41.0
* Correzioni e miglioramenti

#### 1.9.0-alpha.2

* Aggiunto il supporto per le opzioni DNS `client-subnet` **1**
* Correzioni e miglioramenti

**1**:

Vedi [DNS](/configuration/dns), [Server DNS](/configuration/dns/server) e [Regole DNS](/configuration/dns/rule).

Poiché questa funzionalità evita la fuga di richieste DNS nel caso descritto in `alpha.1`, abbiamo aggiornato l’[esempio di configurazione del client](/manual/proxy/client#uso-del-bypass-del-traffico-per-gli-utenti-cinesi-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Aggiornato il comportamento di `domain_suffix` **1**
* Aggiornato il formato di `process_path` su Windows **2**
* Aggiunti elementi per il filtro degli indirizzi nelle regole DNS **3**

**1**:

Vedi [Migrazione](/migration/#aggiornamento-del-comportamento-di-domain_suffix-domain_suffix-behavior-update).

**2**:

Vedi [Migrazione](/migration/#aggiornamento-del-formato-di-process_path-su-windows-process_path-format-update-on-windows).

**3**:

La nuova funzionalità DNS permette di escludere dal proxy i siti web cinesi con maggiore precisione tramite **fughe di dati DNS**. Se usi questo metodo, evita di usare il DNS locale in chiaro.

Vedi [Campi legacy di filtro degli indirizzi](/configuration/dns/rule#campi-legacy-di-filtro-degli-indirizzi-legacy-address-filter-fields).

Aggiornato l’[esempio di configurazione del client](/manual/proxy/client#uso-del-bypass-del-traffico-per-gli-utenti-cinesi-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Correzioni e miglioramenti

#### 1.8.4

* Correzioni e miglioramenti

#### 1.8.2

* Correzioni e miglioramenti

#### 1.8.1

* Correzioni e miglioramenti

### 1.8.0

* Correzioni e miglioramenti

Modifiche principali dalla versione 1.7

* Spostata la configurazione del file di cache dall’API Clash a opzioni indipendenti **1**
* Introdotti i [set di regole](/configuration/rule-set/) **2**
* Aggiunti i comandi `sing-box geoip`, `sing-box geosite` e `sing-box rule-set` **3**
* Ora è possibile annidare le regole logiche **4**
* Rese indipendenti le regole `source_ip_is_private` e `ip_is_private` **5**
* Aggiunto il contesto ai messaggi di errore di decodifica JSON **6**
* Rifiutate le query interne per IP fittizi **7**
* Aggiunto il supporto per GSO alle interfacce di sistema TUN e WireGuard **8**
* Aggiunto `idle_timeout` all’outbound URLTest **9**
* Aggiunto un semplice meccanismo di rilevamento del loopback
* Ottimizzato l’uso della memoria delle connessioni inattive
* Aggiornato uTLS alla versione 1.5.4 **10**
* Aggiornate le dipendenze **11**

**1**:

Vedi [File di cache](/configuration/experimental/cache-file/) e [Migrazione](/migration/#migrazione-del-file-di-cache-da-clash-api-alle-opzioni-indipendenti-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

I set di regole sono raccolte indipendenti di regole che possono essere compilate in formato binario per migliorare le prestazioni. Rispetto alle risorse legacy GeoIP e Geosite, possono contenere più tipi di regole, si caricano più velocemente, usano meno memoria e possono aggiornarsi automaticamente.

Vedi [Instradamento, campo rule_set](/configuration/route/#rule_set), [Regola di instradamento](/configuration/route/rule/), [Regola DNS](/configuration/dns/rule/), [Set di regole](/configuration/rule-set/), [Formato sorgente](/configuration/rule-set/source-format/) e [Regola headless](/configuration/rule-set/headless-rule/).

Per la migrazione delle risorse GEO, vedi [Migrazione da GeoIP ai set di regole](/migration/#migrazione-di-geoip-ai-set-di-regole-migrate-geoip-to-rule-sets) e [Migrazione da Geosite ai set di regole](/migration/#migrazione-di-geosite-ai-set-di-regole-migrate-geosite-to-rule-sets).

**3**:

I nuovi comandi consentono di gestire le risorse GeoIP, Geosite e i set di regole e aiutano a migrare le risorse GEO ai set di regole.

**4**:

Le regole logiche nelle regole di instradamento, nelle regole DNS e nella nuova regola headless ora possono contenere altre regole logiche.

**5**:

Il paese `private` non è mai esistito in GeoIP. Era implementato internamente in V2Ray. Con la deprecazione di GeoIP abbiamo reso indipendente questa regola. Vedi [Migrazione](/migration/#migrazione-di-geoip-ai-set-di-regole-migrate-geoip-to-rule-sets).

**6**:

Gli errori di analisi JSON ora includono il percorso della chiave corrente. La modifica ha effetto solo se la compilazione avviene con Go 1.21 o versioni successive.

**7**:

Tutte le query DNS interne ora ignorano le regole DNS con `server` di tipo `fakeip` e il server DNS predefinito non può più essere di tipo `fakeip`.

Questa modifica mira a impedire un uso scorretto e di norma non richiede alcun intervento.

**8**:

Vedi l’inbound [TUN](/configuration/inbound/tun/) e l’outbound [WireGuard](/configuration/outbound/wireguard/).

**9**:

Quando URLTest rimane inattivo per un certo periodo, i test di latenza pianificati vengono sospesi.

**10**:

Aggiunte alcune nuove [impronte](/configuration/shared/tls#utls). Inoltre, a partire da questa versione, uTLS richiede almeno Go 1.20.

**11**:

Aggiornati `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` e `wireguard-go` all’ultima versione, `quic-go` alla versione `0.40.1` e `gvisor` alla versione `20231204.0`

#### 1.8.0-rc.11

* Correzioni e miglioramenti

#### 1.7.8

* Correzioni e miglioramenti

#### 1.8.0-rc.10

* Correzioni e miglioramenti

#### 1.7.7

* Corretta la convalida di `path` nel trasporto V2Ray **1**
* Correzioni e miglioramenti

**1**:

Vedi [Trasporto V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Correzioni e miglioramenti

#### 1.8.0-rc.3

* Corretta la convalida di `path` nel trasporto V2Ray **1**
* Correzioni e miglioramenti

**1**:

Vedi [Trasporto V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Correzioni e miglioramenti

#### 1.8.0-rc.1

* Correzioni e miglioramenti

#### 1.8.0-beta.9

* Aggiunto un semplice meccanismo di rilevamento del loopback
* Correzioni e miglioramenti

#### 1.7.5

* Correzioni e miglioramenti

#### 1.8.0-alpha.17

* Aggiunto il supporto per GSO alle interfacce di sistema TUN e WireGuard **1**
* Aggiornato uTLS alla versione 1.5.4 **2**
* Aggiornate le dipendenze **3**
* Correzioni e miglioramenti

**1**:

Vedi l’inbound [TUN](/configuration/inbound/tun/) e l’outbound [WireGuard](/configuration/outbound/wireguard/).

**2**:

Aggiunte alcune nuove [impronte](/configuration/shared/tls#utls). Inoltre, a partire da questa versione, uTLS richiede almeno Go 1.20.

**3**:

Aggiornati `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` e `wireguard-go` all’ultima versione e `gvisor` alla versione `20231204.0`

Qualcosa potrebbe smettere di funzionare. Buona fortuna!

#### 1.7.4

* Correzioni e miglioramenti

_Visti i lunghi tempi di attesa, pubblichiamo questa versione senza attendere oltre l’approvazione dell’App Store di Apple. Gli aggiornamenti per le piattaforme Apple arriveranno quindi in ritardo._

#### 1.8.0-alpha.16

* Correzioni e miglioramenti

#### 1.8.0-alpha.15

* Alcune modifiche un po’ caotiche **1**
* Correzioni e miglioramenti

**1**:

L’ottimizzazione dell’uso della memoria delle connessioni inattive può interessare i protocolli elencati nella tabella.

| Protocollo | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Server proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexing | ✗ | ✓ |
| TLS semplice (Trojan/VLESS senza sottoprotocolli aggiuntivi) | ✓ | /                |
| Altri protocolli | ✗ | ✗ |

Al tempo stesso, qualsiasi funzionalità esistente potrebbe smettere di funzionare. Segnalaci tutti i problemi che riscontri con questa versione.

#### 1.8.0-alpha.13

* Correzioni e miglioramenti

#### 1.8.0-alpha.10

* Aggiunto `idle_timeout` all’outbound URLTest **1**
* Correzioni e miglioramenti

**1**:

Quando URLTest rimane inattivo per un certo periodo, i test di latenza pianificati vengono sospesi.

#### 1.7.2

* Correzioni e miglioramenti

#### 1.8.0-alpha.8

* Aggiunto il contesto ai messaggi di errore di decodifica JSON **1**
* Rifiutate le query interne per IP fittizi **2**
* Correzioni e miglioramenti

**1**:

Gli errori di analisi JSON ora includono il percorso della chiave corrente. La modifica ha effetto solo se la compilazione avviene con Go 1.21 o versioni successive.

**2**:

Tutte le query DNS interne ora ignorano le regole DNS con `server` di tipo `fakeip` e il server DNS predefinito non può più essere di tipo `fakeip`.

Questa modifica mira a impedire un uso scorretto e di norma non richiede alcun intervento.

#### 1.8.0-alpha.7

* Correzioni e miglioramenti

#### 1.7.1

* Correzioni e miglioramenti

#### 1.8.0-alpha.6

* Corretta la logica di corrispondenza dei set di regole **1**
* Correzioni e miglioramenti

**1**:

Ora le regole nell’elemento `rule_set` si possono considerare logicamente integrate nella regola che usa i set di regole, anziché essere sempre combinate con un AND logico.

#### 1.8.0-alpha.5

* Inizializzazione in parallelo dei set di regole
* Rese indipendenti le regole `source_ip_is_private` e `ip_is_private` **1**

**1**:

Il paese `private` non è mai esistito in GeoIP. Era implementato internamente in V2Ray. Con la deprecazione di GeoIP abbiamo reso indipendente questa regola. Vedi [Migrazione](/migration/#migrazione-di-geoip-ai-set-di-regole-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Spostata la configurazione del file di cache dall’API Clash a opzioni indipendenti **1**
* Introdotti i [set di regole](/configuration/rule-set/) **2**
* Aggiunti i comandi `sing-box geoip`, `sing-box geosite` e `sing-box rule-set` **3**
* Ora è possibile annidare le regole logiche **4**

**1**:

Vedi [File di cache](/configuration/experimental/cache-file/) e [Migrazione](/migration/#migrazione-del-file-di-cache-da-clash-api-alle-opzioni-indipendenti-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

I set di regole sono raccolte indipendenti di regole che possono essere compilate in formato binario per migliorare le prestazioni. Rispetto alle risorse legacy GeoIP e Geosite, possono contenere più tipi di regole, si caricano più velocemente, usano meno memoria e possono aggiornarsi automaticamente.

Vedi [Instradamento, campo rule_set](/configuration/route/#rule_set), [Regola di instradamento](/configuration/route/rule/), [Regola DNS](/configuration/dns/rule/), [Set di regole](/configuration/rule-set/), [Formato sorgente](/configuration/rule-set/source-format/) e [Regola headless](/configuration/rule-set/headless-rule/).

Per la migrazione delle risorse GEO, vedi [Migrazione da GeoIP ai set di regole](/migration/#migrazione-di-geoip-ai-set-di-regole-migrate-geoip-to-rule-sets) e [Migrazione da Geosite ai set di regole](/migration/#migrazione-di-geosite-ai-set-di-regole-migrate-geosite-to-rule-sets).

**3**:

I nuovi comandi consentono di gestire le risorse GeoIP, Geosite e i set di regole e aiutano a migrare le risorse GEO ai set di regole.

**4**:

Le regole logiche nelle regole di instradamento, nelle regole DNS e nella nuova regola headless ora possono contenere altre regole logiche.

### 1.7.0

* Correzioni e miglioramenti

Modifiche principali dalla versione 1.6

* Aggiunto il [supporto per l’esclusione delle rotte](/configuration/inbound/tun/) all’inbound TUN
* Aggiunta l’[opzione di ascolto degli inbound](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Aggiunto il supporto per il [trasporto HTTPUpgrade di V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Spostati i server per il multiplexing e UoT negli inbound **3**
* Aggiunto il supporto per TCP Brutal nel multiplexing **4**
* Aggiunte le regole di instradamento e DNS `wifi_ssid` e `wifi_bssid` **5**
* Aggiornato quic-go alla versione v0.40.0
* Aggiornato gVisor alla versione 20231113.0

**1**:

Se l’opzione è abilitata, per le richieste proxy UDP destinate a un dominio, la risposta contiene l’indirizzo originale del pacchetto anziché il dominio associato.

Questa opzione garantisce la compatibilità con i client che non supportano la ricezione di pacchetti UDP con nomi di dominio come indirizzi, ad esempio Surge.

**2**:

Introdotto in V2Ray 5.10.0.

Il nuovo trasporto HTTPUpgrade offre prestazioni migliori di WebSocket e si presta meglio all’uso improprio delle CDN.

**3**:

A partire dalla versione 1.7.0, il supporto per il multiplexing non è più abilitato per impostazione predefinita e va attivato esplicitamente nelle opzioni degli inbound.

**4**

L’algoritmo di controllo della congestione Brutal di Hysteria applicato a TCP. Sul server Linux occorre installare un modulo del kernel. Per i dettagli, vedi [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Disponibile solo nei client grafici per Android e per le piattaforme Apple.

#### 1.7.0-rc.3

* Correzioni e miglioramenti

#### 1.6.7

* Aggiunto al client grafico autonomo per macOS un pulsante per disinstallare l’estensione di sistema
* Ripristinato il contesto utente mancante per UDP negli inbound TUIC e Hysteria2
* Correzioni e miglioramenti

#### 1.7.0-rc.2

* Ripristinato il contesto utente mancante per UDP negli inbound TUIC e Hysteria2
* Aggiunto al client grafico autonomo per macOS un pulsante per disinstallare l’estensione di sistema

#### 1.6.6

* Correzioni e miglioramenti

#### 1.7.0-rc.1

* Correzioni e miglioramenti

#### 1.7.0-beta.5

* Aggiornato gVisor alla versione 20231113.0
* Correzioni e miglioramenti

#### 1.7.0-beta.4

* Aggiunte le regole di instradamento e DNS `wifi_ssid` e `wifi_bssid` **1**
* Correzioni e miglioramenti

**1**:

Disponibile solo nei client grafici per Android e per le piattaforme Apple.

#### 1.7.0-beta.3

* Corretto il ripristino errato del TTL quando il valore era zero
* Correzioni e miglioramenti

#### 1.6.5

* Risolto un arresto anomalo in caso di autenticazione non riuscita nell’inbound TUIC
* Correzioni e miglioramenti

#### 1.7.0-beta.2

* Risolto un arresto anomalo in caso di autenticazione non riuscita nell’inbound TUIC
* Aggiornato quic-go alla versione v0.40.0
* Correzioni e miglioramenti

#### 1.6.4

* Correzioni e miglioramenti

#### 1.7.0-beta.1

* Correzioni e miglioramenti

#### 1.6.3

* Corretto l’aggiornamento automatico dei profili su iOS e Android
* Correzioni e miglioramenti

#### 1.7.0-alpha.11

* Corretto l’aggiornamento automatico dei profili su iOS e Android
* Correzioni e miglioramenti

#### 1.7.0-alpha.10

* Risolto un problema che impediva a tcp-brutal di funzionare con TLS
* Risolto un problema che in alcuni casi impediva la chiusura del client Android
* Correzioni e miglioramenti

#### 1.6.2

* Correzioni e miglioramenti

#### 1.6.1

* Il nostro [client per Android](/clients/android/) ora è disponibile sul Google Play Store ▶️
* Correzioni e miglioramenti

#### 1.7.0-alpha.6

* Correzioni e miglioramenti

#### 1.7.0-alpha.4

* Spostati i server per il multiplexing e UoT negli inbound **1**
* Aggiunto il supporto per TCP Brutal nel multiplexing **2**

**1**:

A partire dalla versione 1.7.0, il supporto per il multiplexing non è più abilitato per impostazione predefinita e va attivato esplicitamente nelle opzioni degli inbound.

**2**

L’algoritmo di controllo della congestione Brutal di Hysteria applicato a TCP. Sul server Linux occorre installare un modulo del kernel. Per i dettagli, vedi [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Aggiunto il supporto per il [trasporto HTTPUpgrade di V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Correzioni e miglioramenti

**1**:

Introdotto in V2Ray 5.10.0.

Il nuovo trasporto HTTPUpgrade offre prestazioni migliori di WebSocket e si presta meglio all’uso improprio delle CDN.

### 1.6.0

* Correzioni e miglioramenti

Modifiche principali dalla versione 1.5

* Il nostro [client per Apple tvOS](/clients/apple/) ora è disponibile sull’App Store 🍎
* Aggiornato il controllo della congestione BBR per TUIC e Hysteria2 **1**
* Aggiornato il controllo della congestione Brutal per Hysteria2
* Aggiunta l’opzione `brutal_debug` per Hysteria2
* Aggiornato il protocollo Hysteria legacy **2**
* Aggiunto un comando per generare una coppia di chiavi TLS con certificato autofirmato
* Rimosse le [funzionalità deprecate](/deprecated/) come concordato

**1**:

Nessuna delle implementazioni esistenti del controllo della congestione BBR in Go è stata sottoposta a revisione o a test unitari. Questo aggiornamento mira a correggere i difetti dell’invio multiplo nella vecchia implementazione e potrebbe introdurre nuovi problemi.

**2**

In seguito alle discussioni con l’autore originale, i parametri di Hysteria 1 per il controllo della congestione Brutal e per il protocollo QUIC sono stati allineati a quelli di Hysteria 2.

#### 1.7.0-alpha.2

* Corretti gli errori introdotti nella versione 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Aggiunto il [supporto per l’esclusione delle rotte](/configuration/inbound/tun/) all’inbound TUN
* Aggiunta l’[opzione di ascolto degli inbound](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Correzioni e miglioramenti

**1**:

Se l’opzione è abilitata, per le richieste proxy UDP destinate a un dominio, la risposta contiene l’indirizzo originale del pacchetto anziché il dominio associato.

Questa opzione garantisce la compatibilità con i client che non supportano la ricezione di pacchetti UDP con nomi di dominio come indirizzi, ad esempio Surge.

#### 1.5.5

* Corretto il funzionamento di `auto_route` con IPv6 su Linux **1**
* Aggiunte build legacy per le versioni meno recenti di Windows e macOS **2**
* Correzioni e miglioramenti

**1**:

Quando `auto_route` è abilitato e `strict_route` è disabilitato, il dispositivo ora è raggiungibile da indirizzi IPv6 esterni.

**2**:

Compilate con Go 1.20, l’ultima versione che funziona su Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra e macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Correzioni e miglioramenti

#### 1.6.0-rc.1

* Aggiunte build legacy per le versioni meno recenti di Windows e macOS **1**
* Correzioni e miglioramenti

**1**:

Compilate con Go 1.20, l’ultima versione che funziona su Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra e macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Corretto il funzionamento di `auto_route` con IPv6 su Linux **1**
* Correzioni e miglioramenti

**1**:

Quando `auto_route` è abilitato e `strict_route` è disabilitato, il dispositivo ora è raggiungibile da indirizzi IPv6 esterni.

#### 1.5.4

* Risolto un arresto anomalo della cache di Clash sui dispositivi arm32
* Correzioni e miglioramenti

#### 1.6.0-beta.3

* Aggiornato il protocollo Hysteria legacy **1**
* Correzioni e miglioramenti

**1**

In seguito alle discussioni con l’autore originale, i parametri di Hysteria 1 per il controllo della congestione Brutal e per il protocollo QUIC sono stati allineati a quelli di Hysteria 2.

#### 1.6.0-beta.2

* Aggiunto un comando per generare una coppia di chiavi TLS con certificato autofirmato
* Aggiornato il controllo della congestione Brutal per Hysteria2
* Risolto un arresto anomalo della cache di Clash sui dispositivi arm32
* Aggiornato golang.org/x/net alla versione v0.17.0
* Correzioni e miglioramenti

#### 1.6.0-beta.3

* Aggiornato il protocollo Hysteria legacy **1**
* Correzioni e miglioramenti

**1**

In seguito alle discussioni con l’autore originale, i parametri di Hysteria 1 per il controllo della congestione Brutal e per il protocollo QUIC sono stati allineati a quelli di Hysteria 2.

#### 1.6.0-beta.2

* Aggiunto un comando per generare una coppia di chiavi TLS con certificato autofirmato
* Aggiornato il controllo della congestione Brutal per Hysteria2
* Risolto un arresto anomalo della cache di Clash sui dispositivi arm32
* Aggiornato golang.org/x/net alla versione v0.17.0
* Correzioni e miglioramenti

#### 1.5.3

* Risolti i problemi di compatibilità con Android 14
* Correzioni e miglioramenti

#### 1.6.0-beta.1

* Correzioni e miglioramenti

#### 1.6.0-alpha.5

* Risolti i problemi di compatibilità con Android 14
* Aggiornato il controllo della congestione BBR per TUIC e Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Nessuna delle implementazioni esistenti del controllo della congestione BBR in Go è stata sottoposta a revisione o a test unitari. Questo aggiornamento mira a correggere una perdita di memoria nella nuova implementazione introdotta nella versione 1.6.0-alpha.1 e potrebbe introdurre nuovi problemi.

#### 1.6.0-alpha.4

* Aggiunta l’opzione `brutal_debug` per Hysteria2
* Correzioni e miglioramenti

#### 1.5.2

* Il nostro [client per Apple tvOS](/clients/apple/) ora è disponibile sull’App Store 🍎
* Correzioni e miglioramenti

#### 1.6.0-alpha.3

* Correzioni e miglioramenti

#### 1.6.0-alpha.2

* Correzioni e miglioramenti

#### 1.5.1

* Correzioni e miglioramenti

#### 1.6.0-alpha.1

* Aggiornato il controllo della congestione BBR per TUIC e Hysteria2 **1**
* Aggiornato quic-go alla versione v0.39.0
* Aggiornato gVisor alla versione 20230814.0
* Rimosse le [funzionalità deprecate](/deprecated/) come concordato
* Correzioni e miglioramenti

**1**:

Nessuna delle implementazioni esistenti del controllo della congestione BBR in Go è stata sottoposta a revisione o a test unitari. Questo aggiornamento mira a correggere i difetti dell’invio multiplo nella vecchia implementazione e potrebbe introdurre nuovi problemi.

### 1.5.0

* Correzioni e miglioramenti

Modifiche principali dalla versione 1.4

* Aggiunto il supporto per il [server ECH](/configuration/shared/tls/) in TLS
* Migliorata la configurazione del client ECH per TLS
* Aggiunto un generatore di coppie di chiavi ECH per TLS **1**
* Aggiunto il supporto per ECH di TLS nei protocolli basati su QUIC **2**
* Aggiunto il supporto per KDE all’opzione `set_system_proxy` dell’inbound HTTP
* Aggiunto il supporto per il protocollo Hysteria2 **3**
* Aggiunta l’opzione `interrupt_exist_connections` agli outbound `Selector` e `URLTest` **4**
* Aggiunto il supporto per la challenge DNS01 all’emittente di certificati TLS ACME **5**
* Aggiunto il comando `merge` **6**
* Contrassegnate le [funzionalità deprecate](/deprecated/)

**1**:

Usa il comando `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Sono supportati tutti gli inbound e gli outbound, inclusi `Naiveproxy`, `Hysteria[/2]`, `TUIC` e `V2ray QUIC transport`.

**3**:

Vedi [Inbound Hysteria2](/configuration/inbound/hysteria2/) e [Outbound Hysteria2](/configuration/outbound/hysteria2/)

Per la descrizione del protocollo, consulta [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Interrompe le connessioni esistenti quando cambia l’outbound selezionato.

Questa impostazione riguarda solo le connessioni in entrata. Le connessioni interne vengono sempre interrotte.

**5**:

Sono supportati solo `Alibaba Cloud DNS` e `Cloudflare`. Vedi [Campi ACME](/configuration/shared/tls#campi-acme-acme-fields) e [Campi della challenge DNS01](/configuration/shared/dns01_challenge/).

**6**:

Questo comando analizza anche i percorsi delle risorse presenti nel file di configurazione e li sostituisce con il contenuto delle risorse stesse, ad esempio certificati TLS o chiavi private SSH.

#### 1.5.0-rc.6

* Correzioni e miglioramenti

#### 1.4.6

* Correzioni e miglioramenti

#### 1.5.0-rc.5

* Corretta una vulnerabilità dovuta a un’autenticazione impropria nell’inbound SOCKS5
* Correzioni e miglioramenti

**Avviso di sicurezza**

Questo aggiornamento corregge una vulnerabilità dovuta a un’autenticazione impropria nell’inbound SOCKS di sing-box. La vulnerabilità consente a un malintenzionato di creare richieste apposite per aggirare l’autenticazione degli utenti. Consigliamo a chiunque esponga server SOCKS con autenticazione degli utenti in un ambiente non sicuro di eseguire subito l’aggiornamento.

#### 1.4.5

* Corretta una vulnerabilità dovuta a un’autenticazione impropria nell’inbound SOCKS5
* Correzioni e miglioramenti

**Avviso di sicurezza**

Questo aggiornamento corregge una vulnerabilità dovuta a un’autenticazione impropria nell’inbound SOCKS di sing-box. La vulnerabilità consente a un malintenzionato di creare richieste apposite per aggirare l’autenticazione degli utenti. Consigliamo a chiunque esponga server SOCKS con autenticazione degli utenti in un ambiente non sicuro di eseguire subito l’aggiornamento.

#### 1.5.0-rc.3

* Correzioni e miglioramenti

#### 1.5.0-beta.12

* Aggiunto il comando `merge` **1**
* Correzioni e miglioramenti

**1**:

Questo comando analizza anche i percorsi delle risorse presenti nel file di configurazione e li sostituisce con il contenuto delle risorse stesse, ad esempio certificati TLS o chiavi private SSH.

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

* Aggiunto il supporto per la challenge DNS01 all’emittente di certificati TLS ACME **1**
* Correzioni e miglioramenti

**1**:

Sono supportati solo `Alibaba Cloud DNS` e `Cloudflare`. Vedi [Campi ACME](/configuration/shared/tls#campi-acme-acme-fields) e [Campi della challenge DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Aggiunta l’opzione `interrupt_exist_connections` agli outbound `Selector` e `URLTest` **1**
* Correzioni e miglioramenti

**1**:

Interrompe le connessioni esistenti quando cambia l’outbound selezionato.

Questa impostazione riguarda solo le connessioni in entrata. Le connessioni interne vengono sempre interrotte.

#### 1.4.3

* Correzioni e miglioramenti

#### 1.5.0-beta.8

* Correzioni e miglioramenti

#### 1.4.2

* Correzioni e miglioramenti

#### 1.5.0-beta.6

* Risolti problemi di compatibilità con il server e il client ufficiali di Hysteria2
* Correzioni e miglioramenti
* Contrassegnate le [funzionalità deprecate](/deprecated/)

#### 1.5.0-beta.3

* Correzioni e miglioramenti
* Aggiornata la documentazione di Hysteria2 **1**

**1**:

Aggiunte note sui problemi di compatibilità con il server e il client ufficiali di Hysteria2 quando si usa `fastOpen=false` o una MTU UDP >= 1200.

#### 1.5.0-beta.2

* Aggiunto il supporto per il protocollo Hysteria2 **1**
* Correzioni e miglioramenti

**1**:

Vedi [Inbound Hysteria2](/configuration/inbound/hysteria2/) e [Outbound Hysteria2](/configuration/outbound/hysteria2/)

Per la descrizione del protocollo, consulta [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Aggiunto il supporto per il [server ECH](/configuration/shared/tls/) in TLS
* Migliorata la configurazione del client ECH per TLS
* Aggiunto un generatore di coppie di chiavi ECH per TLS **1**
* Aggiunto il supporto per ECH di TLS nei protocolli basati su QUIC **2**
* Aggiunto il supporto per KDE all’opzione `set_system_proxy` dell’inbound HTTP

**1**:

Usa il comando `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Sono supportati tutti gli inbound e gli outbound, inclusi `Naiveproxy`, `Hysteria`, `TUIC` e `V2ray QUIC transport`.

#### 1.4.1

* Correzioni e miglioramenti

### 1.4.0

* Corretti errori e aggiornate le dipendenze

Modifiche principali dalla versione 1.3

* Aggiunto il supporto per TUIC **1**
* Aggiunta l’opzione `udp_over_stream` per il client TUIC **2**
* Aggiunto il supporto per Multipath TCP **3**
* Aggiunte le opzioni `include_interface` e `exclude_interface` all’inbound TUN
* Sospese le attività periodiche quando la rete non è disponibile o il dispositivo è inattivo
* Migliorati i client per Android e per le piattaforme Apple

*1*:

Vedi [Inbound TUIC](/configuration/inbound/tuic/) e [Outbound TUIC](/configuration/outbound/tuic/)

**2**:

È un adattamento del [protocollo UDP su TCP](/configuration/shared/udp-over-tcp/) a TUIC, progettato per offrire una modalità di inoltro UDP basata sui flussi QUIC che TUIC non prevede. Essendo un protocollo aggiuntivo, richiede sing-box o un altro programma compatibile con il protocollo come server.

Questa modalità non offre vantaggi nel normale utilizzo di un proxy UDP e va impiegata solo per inoltrare traffico UDP in streaming (essenzialmente flussi QUIC).

*3*:

Richiede che sing-box sia compilato con Go 1.21.

#### 1.4.0-rc.3

* Correzioni e miglioramenti

#### 1.4.0-rc.2

* Correzioni e miglioramenti

#### 1.4.0-rc.1

* Corretto il funzionamento di UDP in TUIC

#### 1.4.0-beta.6

* Aggiunta l’opzione `udp_over_stream` per il client TUIC **1**
* Aggiunte le opzioni `include_interface` e `exclude_interface` all’inbound TUN
* Correzioni e miglioramenti

**1**:

È un adattamento del [protocollo UDP su TCP](/configuration/shared/udp-over-tcp/) a TUIC, progettato per offrire una modalità di inoltro UDP basata sui flussi QUIC che TUIC non prevede. Essendo un protocollo aggiuntivo, richiede sing-box o un altro programma compatibile con il protocollo come server.

Questa modalità non offre vantaggi nel normale utilizzo di un proxy UDP e va impiegata solo per inoltrare traffico UDP in streaming (essenzialmente flussi QUIC).

#### 1.4.0-beta.5

* Correzioni e miglioramenti

#### 1.4.0-beta.4

* I client grafici ora ricordano quali gruppi sono espansi
* Correzioni e miglioramenti

#### 1.4.0-beta.3

* Correzioni e miglioramenti

#### 1.4.0-beta.2

* Aggiunto il supporto per Multipath TCP **1**
* Rimosso il supporto per QUIC con Go 1.18 e 1.19 a seguito di modifiche a monte
* Correzioni e miglioramenti

*1*:

Richiede che sing-box sia compilato con Go 1.21.

#### 1.4.0-beta.1

* Aggiunto il supporto per TUIC **1**
* Sospese le attività periodiche quando la rete non è disponibile o il dispositivo è inattivo
* Correzioni e miglioramenti

*1*:

Vedi [Inbound TUIC](/configuration/inbound/tuic/) e [Outbound TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Correzioni e miglioramenti

#### 1.3.5

* Correzioni e miglioramenti
* Presentiamo le nostre app client per [Apple tvOS](/clients/apple/) **1**
* Aggiunti al client Android il proxy per singola app e il supporto per l’attivazione all’installazione o all’aggiornamento di un’app
* Aggiunto il supporto per la condivisione dei profili nei client per Android, iOS e macOS

**1**:

Poiché richiede tvOS 17, al momento l’app non può essere inviata all’App Store ed è scaricabile solo tramite TestFlight.

#### 1.3.4

* Correzioni e miglioramenti
* Ora siamo sull’[App Store](https://apps.apple.com/us/app/sing-box/id6451272673), sempre gratis! Poiché la revisione è più rigorosa e richiede più tempo, le versioni per lo store verranno pubblicate con un certo ritardo.
* Abbiamo creato una versione autonoma del client per macOS (l’estensione originale dell’app dipende dalla distribuzione tramite App Store). Puoi scaricarla dai file di rilascio con il nome SFM-version-universal.zip.

#### 1.3.3

* Correzioni e miglioramenti

#### 1.3.1-rc.1

* Corretti errori e aggiornate le dipendenze

#### 1.3.1-beta.3

* Presentiamo le nostre nuove app client per [iOS](/clients/apple/) e [macOS](/clients/apple/) **1**
* Correzioni e miglioramenti

**1**:

Il vecchio link di TestFlight e la vecchia app non sono più validi.

#### 1.3.1-beta.2

* Corretti errori e aggiornate le dipendenze

#### 1.3.1-beta.1

* Correzioni e miglioramenti

### 1.3.0

* Corretti errori e aggiornate le dipendenze

Modifiche principali dalla versione 1.2

* Aggiunto il supporto per [FakeIP](/configuration/dns/fakeip/) **1**
* Migliorato il multiplexing **2**
* Aggiunto il supporto per la [mappatura inversa DNS](/configuration/dns#reverse_mapping)
* Aggiunta l’azione `rewrite_ttl` alle regole DNS
* Aggiunta l’opzione `store_fakeip` all’API Clash
* Aggiunto il supporto per più peer all’outbound [WireGuard](/configuration/outbound/wireguard#peers)
* Aggiunto il rilevamento del loopback
* Aggiunta la compatibilità con l’API di Clash.Meta all’API Clash
* Per impostazione predefinita viene scaricato Yacd-meta se la directory specificata in `external_ui` di Clash è vuota
* Aggiunte le opzioni per il percorso e le intestazioni all’outbound HTTP
* URLTest ripete il controllo dopo le modifiche alla rete
* Corretto lo stack TUN `system` su iOS
* Corretto il monitoraggio della rete su Android e iOS
* Aggiornati i protocolli VLESS e XUDP
* Reso splice compatibile con i sistemi di raccolta delle statistiche sul traffico come l’API Clash
* Ridotto notevolmente l’uso della memoria delle connessioni inattive
* Migliorata la cache DNS
* Aggiunta l’[opzione](/configuration/dns#independent_cache) `independent_cache` per il DNS
* Reimplementato il client Shadowsocks
* Aggiunto il supporto per il multiplexing all’outbound VLESS
* Aggiunta automatica delle regole del firewall di Windows necessarie al funzionamento dello stack TUN di sistema
* Corretto il supporto per TLS 1.2 nel client ShadowTLS
* Aggiunta l’[opzione](/configuration/experimental/cache-file/#cache_id) `cache_id` per il file di cache di Clash
* Corretto il trasporto DNS `local` su Android

*1*:

Per ulteriori informazioni, vedi le [domande frequenti](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Aggiunti il nuovo protocollo di multiplexing `h2mux` e l’opzione di multiplexing `padding`. Vedi [Multiplexing](/configuration/shared/multiplex/).

#### 1.3-rc2

* Corretto il trasporto DNS `local` su Android
* Corretti errori e aggiornate le dipendenze

#### 1.3-rc1

* Corretti errori e aggiornate le dipendenze

#### 1.3-beta14

* Correzioni e miglioramenti

#### 1.3-beta13

* Corretta la risoluzione dei domini FakeIP  **1**
* Deprecato l’instradamento a livello 3
* Corretti errori e aggiornate le dipendenze

**1**:

Se l’indirizzo di destinazione della connessione è stato ottenuto tramite FakeIP, le regole DNS con server di tipo fakeip vengono ignorate.

#### 1.3-beta12

* Aggiunta automatica delle regole del firewall di Windows necessarie al funzionamento dello stack TUN di sistema
* Corretto il supporto per TLS 1.2 nel client ShadowTLS
* Aggiunta l’[opzione](/configuration/experimental/cache-file/#cache_id) `cache_id` per il file di cache di Clash
* Correzioni e miglioramenti

#### 1.3-beta11

* Corretti errori e aggiornate le dipendenze

#### 1.3-beta10

* Migliorata la copia diretta **1**
* Migliorata la cache DNS
* Aggiunta l’[opzione](/configuration/dns#independent_cache) `independent_cache` per il DNS
* Reimplementato il client Shadowsocks **2**
* Aggiunto il supporto per il multiplexing all’outbound VLESS
* Configurato il keepalive TCP per le connessioni TCP di WireGuard con gVisor
* Correzioni e miglioramenti

**1**:

* Reso splice compatibile con i sistemi di raccolta delle statistiche sul traffico come l’API Clash
* Ridotto notevolmente l’uso della memoria delle connessioni inattive

**2**:

Migliorate le prestazioni e ridotto l’uso della memoria.

#### 1.3-beta9

* Migliorato il multiplexing **1**
* Correzioni e miglioramenti

*1*:

Aggiunti il nuovo protocollo di multiplexing `h2mux` e l’opzione di multiplexing `padding`. Vedi [Multiplexing](/configuration/shared/multiplex/).

#### 1.2.6

* Corretti errori e aggiornate le dipendenze

#### 1.3-beta8

* Corretto lo stack TUN `system` su iOS
* Corretto il monitoraggio della rete su Android e iOS
* Aggiornati i protocolli VLESS e XUDP **1**
* Correzioni e miglioramenti

*1*:

Questo aggiornamento interrompe la compatibilità di XUDP in VLESS quando è abilitato il flusso vision.

#### 1.3-beta7

* Aggiunte le opzioni `path` e `headers` all’outbound HTTP
* Aggiunto il supporto multiutente all’inbound Shadowsocks AEAD legacy
* Correzioni e miglioramenti

#### 1.2.4

* Correzioni e miglioramenti

#### 1.3-beta6

* Corretta la riconnessione di WireGuard
* URLTest ripete il controllo dopo le modifiche alla rete
* Corretti errori e aggiornate le dipendenze

#### 1.3-beta5

* Aggiunta la compatibilità con l’API di Clash.Meta all’API Clash
* Per impostazione predefinita viene scaricato Yacd-meta se la directory specificata in `external_ui` di Clash è vuota
* Aggiunte le opzioni per il percorso e le intestazioni all’outbound HTTP
* Correzioni e miglioramenti

#### 1.3-beta4

* Corretti vari errori

#### 1.3-beta2

* Viene scaricato clash-dashboard se la directory specificata in `external_ui` di Clash è vuota
* Corretti errori e aggiornate le dipendenze

#### 1.3-beta1

* Aggiunto il supporto per la [mappatura inversa DNS](/configuration/dns#reverse_mapping)
* Aggiunto il supporto per l’[instradamento a livello 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Aggiunta l’azione `rewrite_ttl` alle regole DNS
* Aggiunto il supporto per [FakeIP](/configuration/dns/fakeip/) **2**
* Aggiunta l’opzione `store_fakeip` all’API Clash
* Aggiunto il supporto per più peer all’outbound [WireGuard](/configuration/outbound/wireguard#peers)
* Aggiunto il rilevamento del loopback

*1*:

Al momento puoi usarlo per [instradare le connessioni direttamente verso WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) o bloccarle a livello IP.

*2*:

Per ulteriori informazioni, vedi le [domande frequenti](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Presentiamo il nostro [nuovo client per Android](/clients/android/)
* Migliorato il NAT di destinazione per i nomi di dominio in UDP
* Aggiornato il protocollo Reality
* Corretto il calcolo del TTL delle risposte DNS
* Migliorata la compatibilità del trasporto HTTP di V2Ray
* Corretti errori e aggiornate le dipendenze

#### 1.2.2

* Ora le regole DNS accettano l’outbound `any` **1**
* Corretti errori e aggiornate le dipendenze

*1*:

Ora puoi usare la regola outbound `any` per intercettare le query sugli indirizzi dei server senza dover inserire tutti i domini dei server nella regola `domain`.

#### 1.2.1

* Ripristinato l’host predefinito mancante nelle richieste del trasporto HTTP di V2Ray
* Svuotata la cache DNS su macOS all’avvio e alla chiusura di TUN
* Risolti i problemi di compatibilità tra l’intercettazione DNS di TUN e systemd-resolved

### 1.2.0

* Corretti errori e aggiornate le dipendenze

Modifiche principali dalla versione 1.1

* Presentiamo il nostro [nuovo client per iOS](/clients/apple/)
* Introdotta la [versione 2 del protocollo UDP su TCP](/configuration/shared/udp-over-tcp/)
* Aggiunte [opzioni di piattaforma](/configuration/inbound/tun#platform) per l’inbound TUN
* Aggiunta la [versione 3 del protocollo ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Aggiunto il supporto per il [server VLESS](/configuration/inbound/vless/) e per [vision](/configuration/outbound/vless#flow)
* Aggiunto il supporto per [Reality TLS](/configuration/shared/tls/)
* Aggiunto il [servizio NTP](/configuration/ntp/)
* Aggiunto il supporto per il [server DNS DHCP](/configuration/dns/server/)
* Aggiunto il supporto per la [convalida della chiave host](/configuration/outbound/ssh/) SSH
* Aggiunto l’elemento [query_type](/configuration/dns/rule/) alle regole DNS
* Aggiunto il supporto per il fallback al trasporto V2Ray
* Aggiunto il supporto per server TLS personalizzati nei trasporti V2Ray basati su HTTP
* Aggiunto il supporto per il controllo dello stato dei trasporti V2Ray basati su HTTP
* Aggiunto il supporto per più configurazioni

#### 1.2-rc1

* Corretti errori e aggiornate le dipendenze

#### 1.2-beta10

* Aggiunto il supporto per più configurazioni **1**
* Corretti errori e aggiornate le dipendenze

*1*:

Ora puoi passare più volte il parametro `--config` o `-c` oppure usare il nuovo parametro `--config-directory` o `-C` per caricare tutti i file di configurazione di una directory.

I file di configurazione caricati vengono ordinati per nome. Per controllare l’ordine di unione, aggiungi un prefisso numerico al nome del file.

#### 1.1.7

* Migliorata la stabilità del server VMess
* Corretto il rilevamento errato dell’interfaccia predefinita da parte di `auto_detect_interface` su Windows
* Corretti errori e aggiornate le dipendenze

#### 1.2-beta9

* Introdotta la [versione 2 del protocollo UDP su TCP](/configuration/shared/udp-over-tcp/)
* Aggiunto il supporto per il controllo dello stato dei trasporti V2Ray basati su HTTP
* Rimosso il limite di lunghezza di short_id nella configurazione di Reality TLS
* Corretti errori e aggiornate le dipendenze

#### 1.2-beta8

* Aggiornate le librerie Reality e uTLS
* Corretto il rilevamento errato dell’interfaccia predefinita da parte di `auto_detect_interface` su Windows

#### 1.2-beta7

* Risolto il problema di compatibilità tra il sottoprotocollo vision di VLESS e il client Xray-core
* Migliorata la stabilità del server VMess

#### 1.2-beta6

* Presentiamo il nostro [nuovo client per iOS](/clients/apple/)
* Aggiunte [opzioni di piattaforma](/configuration/inbound/tun#platform) per l’inbound TUN
* Aggiunto il supporto per server TLS personalizzati nei trasporti V2Ray basati su HTTP
* Aggiunti i comandi di generazione
* XUDP è ora abilitato per impostazione predefinita in VLESS
* Aggiornato il server Reality
* Aggiornato il protocollo vision
* Corretto il [flusso utente nel server VLESS](/configuration/inbound/vless#usersflow)
* Correzioni di errori
* Aggiornate le dipendenze

#### 1.2-beta5

* Aggiunto il supporto per il [server VLESS](/configuration/inbound/vless/) e per [vision](/configuration/outbound/vless#flow)
* Aggiunto il supporto per [Reality TLS](/configuration/shared/tls/)
* Corretta la corrispondenza degli indirizzi privati

#### 1.1.6

* Migliorata la gestione delle richieste VMess
* Corretto il reindirizzamento IPv6 su Linux
* Corretta la corrispondenza degli indirizzi privati in GeoIP
* Corretta l’analisi dei messaggi UDP di Hysteria
* Corretta la risposta al comando CONNECT di SOCKS
* Disabilitata la protezione delle intestazioni VMess quando è abilitato un trasporto
* Aggiornati il numero di versione e il salt iniziale di QUIC v2

#### 1.2-beta4

* Aggiunto il [servizio NTP](/configuration/ntp/)
* Aggiunto il supporto per più nomi di server e più utenti in ShadowTLS
* Aggiunto il supporto per la modalità rigorosa in ShadowTLS v3
* Aggiunto il supporto per uTLS in ShadowTLS v3

#### 1.2-beta3

* Aggiornati il numero di versione e il salt iniziale di QUIC v2
* Corretta l’implementazione di ShadowTLS v3

#### 1.2-beta2

* Aggiunta la [versione 3 del protocollo ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Aggiunto il supporto per il fallback al trasporto V2Ray
* Corretta l’analisi dei messaggi UDP di Hysteria
* Corretta la risposta al comando CONNECT di SOCKS
* Disabilitata la protezione delle intestazioni VMess quando è abilitato un trasporto

#### 1.2-beta1

* Aggiunto il supporto per il [server DNS DHCP](/configuration/dns/server/)
* Aggiunto il supporto per la [convalida della chiave host](/configuration/outbound/ssh/) SSH
* Aggiunto l’elemento [query_type](/configuration/dns/rule/) alle regole DNS
* Aggiunta l’API V2Ray per le [statistiche degli utenti](/configuration/experimental/v2ray-api/#statsusers)
* Aggiunta la nuova API di Clash per le query DNS
* Migliorata la gestione delle richieste VMess
* Corretto il reindirizzamento IPv6 su Linux
* Corretta la corrispondenza degli indirizzi privati in GeoIP

#### 1.1.5

* Aggiunto il supporto per Go 1.20
* Corretto il valore DF predefinito degli inbound
* Corretto l’instradamento per auth_user nell’inbound Naive
* Corretta l’intestazione di gRPC Lite
* Le regole di instradamento ora ignorano le differenze tra maiuscole e minuscole nei nomi di dominio

#### 1.1.4

* Corretto il log DNS
* Corretta una scrittura su una connessione HTTP/2 già chiusa
* Corretta la creazione di un trasporto DNS UDP a partire da un semplice indirizzo IPv6

#### 1.1.2

* Corretta l’autenticazione del proxy HTTP
* Corretto il recupero dell’utente dalle connessioni a pacchetti su flusso
* Corretto il TTL delle risposte DNS
* Corretta la sostituzione delle connessioni a pacchetti
* L’elenco delle esclusioni del proxy di sistema non viene più sovrascritto
* Migliorato il log DNS

#### 1.1.1

* Corretta la configurazione ACME
* Corrette le connessioni a pacchetti di VMess
* Soppresso l’errore di quic-go durante l’impostazione del flag DF

#### 1.1

* Corretta la chiusura della cache di Clash

Modifiche principali dalla versione 1.0

* Aggiunto il supporto per l’uso con VpnService di Android
* Aggiunto il supporto per TUN all’outbound WireGuard
* Aggiunto lo stack TUN di sistema
* Aggiunto un filtro per i commenti nella configurazione
* Aggiunta un’opzione per rendere facoltativa l’intestazione del protocollo PROXY
* Aggiunto il supporto per la modalità Clash e per la persistenza
* Aggiunto il supporto per ECH e uTLS alle opzioni TLS degli outbound
* Integrati simple-obfs e v2ray-plugin
* Aggiunto l’outbound ShadowsocksR
* Aggiunti l’outbound VLESS e XUDP
* Non si attende più la risposta all’handshake TCP di Hysteria
* Aggiunto il supporto per il multiplexing di V2Ray a tutti gli inbound
* Aggiunto il supporto per XUDP in VMess
* Migliorata la scrittura su WebSocket
* Migliorato l’invio delle risposte in TProxy
* Risolta una fuga di richieste DNS causata dal normale comportamento di Windows nella risoluzione DNS su sistemi con più interfacce di rete
* Aggiunta l’opzione di ascolto sniff_timeout
* Aggiunto il supporto per le rotte personalizzate in TUN
* Aggiunta un’opzione per personalizzare i byte riservati di WireGuard
* Suddivisa l’opzione bind_address in due opzioni distinte per IPv4 e IPv6
* Aggiunto il supporto per ShadowTLS v1 e v2

#### 1.1-rc1

* Corretta la configurazione TLS del server HTTP/2
* Risolto un arresto anomalo dovuto a un metodo non valido nell’inbound Shadowsocks multiutente
* Corretto l’ascolto UDP
* Corretta la verifica dei pacchetti non validi su macOS

#### 1.1-beta18

* Rafforzata la protezione del server ShadowTLS dai tentativi di rilevamento attivo **1**

**1**:

L’opzione `fallback_after` è stata rimossa.

#### 1.1-beta17

* Corretto il funzionamento del server ShadowTLS **1**

*1*:

Aggiunta l’opzione [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Aggiunto il supporto per le nuove scadenze di x/h2
* Corretta la copia tramite pipe
* Corretta la decifratura dei pacchetti XPlus
* Corretta la corrispondenza dei nomi dei processi su macOS Ventura
* Corretto il keepalive di smux
* Corretto il buffer delle richieste VMess
* Corretto il trasporto h2c
* Corretto il funzionamento di GeoIP in Tor
* Corretta la connessione UDP del client mux
* Corretta la strategia predefinita del trasporto DNS

#### 1.1-beta16

* Migliorato il server ShadowTLS
* Corretta la strategia predefinita del trasporto DNS
* Aggiornato uTLS alla versione v1.2.0

#### 1.1-beta15

* Aggiunto il supporto per le nuove scadenze di x/h2
* Corretta la connessione UDP del client mux
* Corretto il buffer DNS
* Corretti i tentativi di ripetizione delle query DNS su QUIC
* Corretta la creazione della configurazione TLS
* Corretta la negoziazione ALPN per WebSocket
* Corretto il funzionamento di GeoIP in Tor

#### 1.1-beta14

* Aggiunto il supporto multiutente all’inbound Hysteria **1**
* Aggiunto il supporto per client TLS personalizzati nell’implementazione standard di gRPC
* Corretto il keepalive di smux
* Corretto il buffer delle richieste VMess
* Corretto il comportamento predefinito del server DNS locale
* Corretto il trasporto h2c

*1*:

I campi `auth` e `auth_str` sono stati sostituiti dal campo `users`.

#### 1.1-beta13

* Aggiunta un’opzione per personalizzare il numero di worker dell’outbound WireGuard
* Suddivisa l’opzione bind_address in due opzioni distinte per IPv4 e IPv6
* Spostata la gestione di WFP nell’instradamento rigoroso
* Risolto un panic alla chiusura dell’outbound WireGuard
* Corretta la corrispondenza dei nomi dei processi su macOS Ventura
* Corretta la migrazione delle connessioni QUIC (contributo di @HyNetwork)
* Corretta la gestione dell’SNI del client QUIC (contributo di @HyNetwork)

#### 1.1-beta12

* Corretta la configurazione di uTLS
* Aggiornato quic-go alla versione v0.30.0
* Aggiornato cloudflare-tls alla versione go1.18.7

#### 1.1-beta11

* Aggiunta un’opzione per personalizzare i byte riservati di WireGuard
* Corretto il funzionamento di ShadowTLS v2
* Corretto il trasporto DNS su HTTP/3
* Corretta la copia tramite pipe
* Corretta la decifratura dei pacchetti XPlus
* Corretta l’API V2Ray
* Soppresso l’errore di rete non disponibile
* Migliorato il trasporto DNS locale

#### 1.1-beta10

* Aggiunta l’opzione di ascolto [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Aggiunto il supporto per le [rotte personalizzate](/configuration/inbound/tun#inet4_route_address) in TUN **1**
* Corretto il monitoraggio delle interfacce
* Corretto lo spazio riservato alle intestazioni WebSocket
* Corretto l’handshake uTLS
* Corretto il funzionamento dell’outbound SSH
* Corretto il rilevamento dei messaggi ClientHello QUIC frammentati
* Corretta la gestione del flag DF in Hysteria
* Corretto un overflow in Naive
* Aggiunta la verifica della destinazione prima della connessione UDP
* Aggiornato uTLS alla versione v1.1.5
* Aggiornato tfo-go alla versione v2.0.2
* Aggiornato fsnotify alla versione v1.6.0
* Aggiornato grpc alla versione v1.50.1

*1*:

L’opzione `strict_route` è stata rimossa su Windows.

#### 1.0.6

* Corretto il funzionamento dell’outbound SSH
* Corretto il rilevamento dei messaggi ClientHello QUIC frammentati
* Corretto un overflow in Naive
* Aggiunta la verifica della destinazione prima della connessione UDP

#### 1.1-beta9

* Corretto l’instradamento su Windows **1**
* Aggiunta l’[API per le statistiche di V2Ray](/configuration/experimental/v2ray-api/)
* Aggiunto il supporto per ShadowTLS v2 **2**
* Correzioni e miglioramenti

**1**:

* Risolta una fuga di richieste DNS causata dal [normale comportamento di Windows nella risoluzione DNS su sistemi con più interfacce di rete](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Svuotata la cache DNS di Windows all’avvio e alla chiusura

**2**:

Vedi [Inbound ShadowTLS](/configuration/inbound/shadowtls#version) e [Outbound ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Risolte perdite di risorse alla chiusura
* Migliorata la scrittura su WebSocket
* Migliorato l’invio delle risposte in TProxy
* Migliorata la gestione di 4in6
* Corretti i plugin di Shadowsocks
* Ripristinato l’indirizzo di origine mancante nella connessione di trasporto
* Corretta la connessione dell’outbound SOCKS5 con FQDN
* Corretta la lettura dell’indirizzo di origine da grpc-go

#### 1.0.5

* Ripristinato l’indirizzo di origine mancante nella connessione di trasporto
* Corretta la connessione dell’outbound SOCKS5 con FQDN
* Corretta la lettura dell’indirizzo di origine da grpc-go

#### 1.1-beta7

* Aggiunto il supporto per il multiplexing di V2Ray e XUDP all’inbound VMess
* Aggiunto il supporto per XUDP all’outbound VMess
* Disabilitato per impostazione predefinita il flag DF nell’outbound direct
* Corretti errori nella versione 1.1-beta6

#### 1.1-beta6

* Aggiunto l’[outbound URLTest](/configuration/outbound/urltest/)
* Corretti errori nella versione 1.1-beta5

#### 1.1-beta5

* Il comando version ora mostra i tag
* Reindirizzata la pagina di benvenuto di Clash all’interfaccia esterna
* Spostata in Clash l’implementazione di ShadowsocksR
* Reso facoltativo gVisor **1**
* Riorganizzata la gestione del DNS per usare miekg/dns
* Riorganizzato il controllo dell’associazione dei socket
* Corretta la compilazione con go1.18
* Corretto il funzionamento di store-selected in Clash
* Corretta la chiusura delle connessioni gRPC
* Corretta la logica di corrispondenza delle regole sulle porte
* Corretto il tipo di proxy nell’API Clash

*1*:

Il tag di compilazione `no_gvisor` è stato sostituito da `with_gvisor`.

Lo stack TUN predefinito ora è system.

#### 1.0.4

* Corretta la chiusura delle connessioni gRPC
* Corretta la logica di corrispondenza delle regole sulle porte
* Corretto il tipo di proxy nell’API Clash

#### 1.1-beta4

* Integrati i [plugin Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs e v2ray-plugin
* Aggiunto l’[outbound ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Aggiunti l’[outbound VLESS e XUDP](/configuration/outbound/vless/)
* Non si attende più la risposta all’handshake TCP di Hysteria
* Corretto il client SOCKS4
* Corretto il funzionamento dell’inbound Hysteria
* Corrette le scritture concorrenti

#### 1.0.3

* Corretto il client SOCKS4
* Corretto il funzionamento dell’inbound Hysteria
* Corrette le scritture concorrenti

#### 1.1-beta3

* Corretto l’uso di un client TLS personalizzato nel client HTTP/2
* Corretti errori nella versione 1.1-beta2

#### 1.1-beta2

* Aggiunto il supporto per la modalità Clash e per la persistenza **1**
* Aggiunto il supporto per ECH e uTLS alle opzioni TLS degli outbound **2**
* Corretta la richiesta SOCKS4
* Corretta la gestione dei risultati DNS vuoti

*1*:

Ora sono supportati il cambio di modalità tramite l’API Clash e `store-selected`. Vedi [Funzionalità sperimentali](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) è un’estensione TLS che consente al client di cifrare la prima parte del messaggio ClientHello. Vedi [TLS#ECH](/configuration/shared/tls/#campi-ech-ech-fields).

uTLS è un fork di “crypto/tls” che ostacola il riconoscimento tramite l’impronta del ClientHello. Vedi [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Corretta la richiesta SOCKS4
* Corretta la gestione dei risultati DNS vuoti

#### 1.1-beta1

* Aggiunto il supporto per l’uso con VpnService di Android **1**
* Aggiunto il supporto per TUN all’outbound WireGuard **2**
* Aggiunto lo stack TUN di sistema **3**
* Aggiunto un filtro per i commenti nella configurazione **4**
* Aggiunta un’opzione per rendere facoltativa l’intestazione del protocollo PROXY
* Aggiunto il supporto per la chiusura unidirezionale in smux
* Abilitato per impostazione predefinita il flag DF per UDP **5**
* Impostata a 9000 la MTU predefinita di TUN
* Aggiornato gVisor alla versione 20220905.0

*1*:

Nelle versioni precedenti, la VPN di Android non funzionava quando TUN era abilitato.

Ora sono supportati sia TUN su VPN sia VPN su TUN. Vedi [Inbound TUN](/configuration/inbound/tun#auto_route).

*2*:

Nelle versioni precedenti, l’outbound WireGuard si basava sull’interfaccia virtuale di gVisor, meno performante.

Grazie al supporto automatico per l’interfaccia di sistema, raggiunge le stesse prestazioni di wireguard-go.

*3*:

Non dipende da gVisor e in alcuni casi offre prestazioni migliori.

È meno compatibile e potrebbe non essere disponibile in alcuni ambienti.

*4*:

Ora sono supportati i file di configurazione JSON con commenti.

*5*:

La frammentazione UDP ora è bloccata per impostazione predefinita.

Anche shadowsocks-libev, shadowsocks-rust e quic-go disabilitano la segmentazione per impostazione predefinita.

Vedi [Campi di connessione](/configuration/shared/dial#udp_fragment) e [Campi di ascolto](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Corretta la corrispondenza degli indirizzi 4in6 in ip_cidr
* Corretto un errore di formato del livello di log nell’API Clash
* Risolto il problema del tipo di proxy sconosciuto nell’API Clash

#### 1.0

* Corretta la riconnessione di WireGuard
* Corretto il funzionamento dell’inbound Naive
* Corretto il messaggio di errore relativo al formato JSON
* Corretta la gestione del segnale di terminazione di VMess
* Corretto un errore nei flussi di Hysteria
* Corretta la chiusura del socket di ascolto in caso di errore di proxyproto

#### 1.0-rc1

* Corretta la scrittura dei timestamp nei log
* Corretta la scrittura di valori zero
* Corretta l’apertura di connessioni in parallelo nell’outbound direct
* Corretta la scrittura UDP in Trojan
* Corretto l’instradamento DNS
* Aggiunto il supporto per gli attributi in Geosite
* Aggiornata la documentazione dei [campi di connessione](/configuration/shared/dial/)

#### 1.0-beta3

* Aggiunto il supporto per gli [inbound concatenati](/configuration/shared/listen#detour)
* Aggiunto l’elemento di regola process_path
* Aggiunto il supporto per il reindirizzamento su macOS
* Aggiunti [inbound](/configuration/inbound/shadowtls/), [outbound](/configuration/outbound/shadowtls/) ed [esempi](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) per ShadowTLS
* Corretta la ricerca dei pacchetti Android per gli utenti diversi dal proprietario
* Corretta la condizione sul tipo di socksaddr
* Corretto lo stato delle sessioni smux
* Riorganizzata la documentazione degli inbound e degli outbound
* Correzioni minori

#### 1.0-beta2

* Aggiunta l’opzione strict_route per l’[inbound TUN](/configuration/inbound/tun#strict_route)
* Aggiunto il supporto per packetaddr all’[outbound VMess](/configuration/outbound/vmess/#packet_encoding)
* Aggiunta un’implementazione alternativa di gRPC con prestazioni migliori
* Aggiunta l’[immagine Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Corretta la sostituzione della destinazione durante il rilevamento del protocollo

#### 1.0-beta1

* Prima versione

##### 2022/08/26

* Corretto l’instradamento IPv6 su Linux
* Corretta la lettura dei messaggi DNS

##### 2022/08/25

* VMess ora usa zero al posto di auto quando TLS è abilitato
* Aggiunto il fallback di Trojan per ALPN
* Migliorata la regola ip_cidr
* Corretta la formattazione di bind_address
* Corretto il funzionamento del proxy HTTP con risposte compresse
* Corretto l’instradamento delle connessioni

##### 2022/08/24

* Corretto il padding di Naive
* Corretto il percorso di ricerca su Unix
* Corretta la chiusura delle connessioni non duplex
* Aggiunto il supporto per EAB in ACME
* Corretta la chiusura anticipata su Windows e aggiunta la gestione di tutti gli errori
* Prima traduzione della documentazione in cinese semplificato (zh-CN)

##### 2022/08/23

* Aggiunto il supporto per il [trasporto V2Ray](/configuration/shared/v2ray-transport/) a VMess e Trojan
* Ora l’inbound Naive accetta richieste HTTP in chiaro (può quindi essere usato con nginx)
* Aggiunto il supporto per il protocollo PROXY
* Liberata memoria dopo l’avvio
* Aggiunta l’analisi di X-Forward-For nelle richieste HTTP
* Aggiunta la gestione del segnale SIGHUP

##### 2022/08/22

* Aggiunta un’impostazione della strategia per ogni [server DNS](/configuration/dns/server/)
* Aggiunto l’indirizzo di associazione alle opzioni degli outbound

##### 2022/08/21

* Aggiunto l’[outbound Tor](/configuration/outbound/tor/)
* Aggiunto l’[outbound SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Aggiunto un tentativo di estrazione dell’indirizzo IP dal campo FQDN di socksaddr
* Corretta la lettura dei pacchetti su Android 12
* Corretto l’instradamento su alcuni dispositivi Android
* Migliorata la ricerca dei processi su Linux
* Corretta la scrittura della richiesta di autenticazione SOCKS5 con nome utente e password
* Le connessioni con destinazione privata non vengono più associate all’interfaccia
* Aggiunto il [fallback delle connessioni Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Aggiunti l’[inbound](/configuration/inbound/hysteria/) e l’[outbound](/configuration/outbound/hysteria/) Hysteria
* Aggiunto l’[emittente di certificati TLS ACME](/configuration/shared/tls/)
* Ora è possibile leggere la configurazione da stdin (-c stdin)
* Aggiornato gVisor alla versione 20220815.0

##### 2022/08/18

* Corretta la ricerca dei processi con lo stack lwIP
* Risolto un arresto anomalo del server Shadowsocks
* Risolto un arresto anomalo di TUN su Darwin
* Corretta la scrittura dei log su file

##### 2022/08/17

* Migliorati i trasporti DNS asincroni

##### 2022/08/16

* Aggiunto l’elemento ip_version alle regole di instradamento e DNS
* Aggiunto l’outbound [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Aggiunto il supporto per le regole basate su UID, utente Android e pacchetto nell’instradamento di [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Corrette le scritture DNS concorrenti

##### 2022/08/12

* Miglioramenti delle prestazioni
* Aggiunta l’opzione UoT per l’outbound [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Aggiunti l’opzione UoT per l’outbound [Shadowsocks](/configuration/outbound/shadowsocks/) e il supporto per UoT in tutti gli inbound

##### 2022/08/10

* Aggiunto un inbound [Naive](/configuration/inbound/naive/) completo di tutte le funzionalità
* Corretta l’opzione del server DNS predefinito ([#9], contributo di iKirby)

##### 2022/08/09

Non sono disponibili registri delle modifiche precedenti.

[#9]: https://github.com/SagerNet/sing-box/pull/9
