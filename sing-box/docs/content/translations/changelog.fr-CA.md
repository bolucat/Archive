---
title: Journal des modifications
---

#### 1.15.0-beta.1

* Prise en charge du client et du serveur IKEv2 **1**
* Amélioration de l’interopérabilité du client MASQUE **2**
* Corrections de bogues et améliorations

**1**:

Les nouveaux points de terminaison [Client IKEv2](/configuration/endpoint/ikev2-client/) et [Serveur IKEv2](/configuration/endpoint/ikev2-server/) prennent en charge les RPV IKEv2/IPsec. Le nouveau [serveur DNS IKEv2](/configuration/dns/server/ikev2/) utilise les réglages DNS fournis par le serveur RPV.

**2**:

Le [client MASQUE](/configuration/endpoint/masque-client/) accepte maintenant les adresses de tunnel statiques et offre de nouvelles options de protocole qui le rendent compatible avec un plus grand nombre de serveurs.

#### 1.15.0-alpha.18

* Prise en charge de la réauthentification du point de terminaison Tailscale **1**
* Corrections de bogues et améliorations

**1**:

Vous pouvez maintenant réauthentifier un point de terminaison [Tailscale](/configuration/endpoint/tailscale/) sans fermer votre session, à partir d’un client graphique ou du tableau de bord, ou encore en exécutant la commande `sing-box api tailscale reauthenticate`.

#### 1.14.9

* Rejet de `tun.loopback_address` dans les versions pour iOS et tvOS offertes dans l’App Store
* Corrections de bogues et améliorations

#### 1.15.0-alpha.17

* Mise à jour de tailscale à la version v1.106.3
* Corrections de bogues et améliorations

#### 1.14.8

* Corrections de bogues et améliorations

#### 1.15.0-alpha.16

* Corrections de bogues et améliorations

#### 1.14.7

* Corrections de bogues et améliorations

#### 1.15.0-alpha.15

* Corrections de bogues et améliorations

#### 1.14.6

* Corrections de bogues et améliorations

#### 1.15.0-alpha.14

* Fin de la prise en charge de go1.25 **1**
* Résolution du conflit entre le paquet du client de bureau pour Linux et celui de l’utilitaire en ligne de commande **2**
* Mise à jour de quic-go à la version v0.66.0
* Mise à jour de tailscale à la version v1.106.1
* Corrections de bogues et améliorations

**1**:

Pour faciliter la maintenance, la compilation de sing-box 1.15.0 requiert Go 1.26.11 ou une version ultérieure.

**2**:

Le paquet du [client de bureau](/clients/desktop/) pour Linux (`SFL`) porte désormais le nom `sfl` au lieu de `sing-box` et n’installe plus `/usr/bin/sing-box`. Si vous utilisez déjà SFL, vous devez retirer l’ancien paquet `sing-box` une seule fois avant d’installer le nouveau. Les données du démon dans `/var/lib/sing-box-daemon` sont conservées.

#### 1.14.5

* Mise à jour de NaiveProxy à la version 154.0.8037.49-2
* Résolution du conflit entre le paquet du client de bureau pour Linux et celui de l’utilitaire en ligne de commande **1**
* Corrections de bogues et améliorations

**1**:

Le paquet du [client de bureau](/clients/desktop/) pour Linux (`SFL`) porte désormais le nom `sfl` au lieu de `sing-box` et n’installe plus `/usr/bin/sing-box`. Si vous utilisez déjà SFL, vous devez retirer l’ancien paquet `sing-box` une seule fois avant d’installer le nouveau. Les données du démon dans `/var/lib/sing-box-daemon` sont conservées.

#### 1.15.0-alpha.13

* Corrections de bogues et améliorations

#### 1.14.4

* Corrections de bogues et améliorations

#### 1.15.0-alpha.12

* Corrections de bogues et améliorations

#### 1.15.0-alpha.11

* Corrections de bogues et améliorations

#### 1.14.3

* Corrections de bogues et améliorations

#### 1.15.0-alpha.10

* Corrections de bogues et améliorations

#### 1.15.0-alpha.9

* Mise à jour de NaiveProxy à la version 154.0.8037.49-2
* Corrections de bogues et améliorations

#### 1.15.0-alpha.8

* Ajout des critères de règle `dns_server_address` et `dns_search_domain` **1**
* Corrections de bogues et améliorations

**1**:

Ces critères portent sur les adresses de serveur et les domaines de recherche que les serveurs DNS reçoivent du système, du service DHCP ou du RPV.

Voir [Règle de routage](/configuration/route/rule/#dns_server_address) et [Règle DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Corrections de bogues et améliorations

#### 1.15.0-alpha.7

* Prise en charge du client et du serveur MASQUE **1**
* Prise en charge de HTTP/2, de HTTP/3 et d’UDP par le proxy HTTP **2**
* Ajout de l’épinglage du certificat complet pour TLS **3**
* Corrections de bogues et améliorations

**1**:

Les nouveaux points de terminaison [Client MASQUE](/configuration/endpoint/masque-client/) et [Serveur MASQUE](/configuration/endpoint/masque-server/) permettent de relayer le trafic IP via HTTP (CONNECT-IP). Ils prennent en charge HTTP/1.1, HTTP/2 et HTTP/3, l’attribution d’adresses et l’annonce de routes. Ils peuvent utiliser la pile réseau interne ou une interface TUN du système.

**2**:

La réécriture du proxy HTTP permet aux entrants et sortants HTTP d’utiliser HTTP/2 et HTTP/3 et de relayer le trafic UDP via CONNECT-UDP.

Les sortants HTTP utilisent désormais HTTP/2 par défaut et basculent automatiquement vers HTTP/1.1 si nécessaire. Les configurations qui utilisent `path` ou l’en-tête `Host` continuent d’utiliser HTTP/1.1. L’option `version` permet d’activer HTTP/3.

Le terme « RPV MASQUE » (MASQUE VPN) désigne généralement CONNECT-IP. L’association de CONNECT et CONNECT-UDP constitue quant à elle une extension du proxy HTTP. L’IETF regroupe CONNECT-UDP et CONNECT-IP sous le nom de [MASQUE](https://datatracker.ietf.org/wg/masque/about/). La méthode CONNECT classique, qui sert à relayer le trafic TCP, ne fait pas partie des protocoles MASQUE.

Voir [Entrant HTTP](/configuration/inbound/http/) et [Sortant HTTP](/configuration/outbound/http/).

**3**:

Les nouvelles options TLS `certificate_sha256` et `client_certificate_sha256` permettent d’épingler l’empreinte SHA-256 du certificat complet, en complément des options d’épinglage de la clé publique.

Voir [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Corrections de bogues et améliorations

#### 1.15.0-alpha.5

* Prise en charge de Tailcat **1**
* Corrections de bogues et améliorations

**1**:

[Tailcat](https://github.com/tailscale/tailcat) reprend le plan de données de Tailscale sans son plan de contrôle. Les tunnels WireGuard point à point sont établis via DERP et prennent en charge la traversée de NAT.

Voir [Entrant Tailcat](/configuration/inbound/tailcat/) et [Sortant Tailcat](/configuration/outbound/tailcat/).

Le service DERP peut vérifier les clients Tailcat à l’aide des nouvelles options `verify_client_inbound` et `verify_client_key`. Voir [Service DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Corrections de bogues et améliorations

#### 1.14.1

* Corrections de bogues et améliorations

#### 1.15.0-alpha.3

* Amélioration notable des performances de TUN grâce à une nouvelle pile TCP/IP **1**
* Corrections de bogues et améliorations

**1**:

Depuis la version 1.15.0, sing-tun utilise sa propre pile TCP/IP. Par rapport à toutes les implémentations antérieures, cette pile améliore considérablement les performances de pointe et l’efficacité énergétique tout en réduisant l’utilisation de la mémoire. Pour l’utiliser, retirez l’option `stack`.

L’option `stack` est obsolète et sera supprimée dans sing-box 1.17.0. Voir [Migration](/migration/#migrer-la-pile-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Prise en charge complète de `auto_redirect` sur Android **1**
* Ajout de l’option `on_demand` pour les points de terminaison **2**
* Mise en mémoire tampon des écritures dans le fichier de cache **3**
* Corrections de bogues et améliorations

**1**:

Sur Android, `auto_redirect` est maintenant entièrement pris en charge à l’aide du service root du client graphique ou d’un interpréteur de commandes disposant des privilèges root.

Voir [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Cette option permet de déconnecter le point de terminaison au besoin.

Voir [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Client OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) et [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Voir [Fichier de cache](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Principaux changements depuis la version 1.13

* Retour des clients iOS et tvOS dans l’[App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Prise en charge du client et du serveur OpenVPN **2**
* Prise en charge du client OpenConnect **3**
* Prise en charge du protocole Snell **4**
* Prise en charge du transfert de couche 3 et ajout du sortant bridge **5**
* Prise en charge des espaces de noms réseau **6**
* Présentation du service d’API de sing-box, du tableau de bord et du contrôle à distance **7**
* Ajout de la commande `api` **8**
* Ajout des services USB/IP **9**
* Ajout du service Hysteria Realm et prise en charge de la traversée de NAT pour Hysteria2 **10**
* Ajout de l’imitation de l’empreinte QUIC de Chrome, du profil BBR, d’intervalles aléatoires entre les sauts de port et du brouillage gecko pour Hysteria2 **11**
* Ajout de l’action de règle DNS `evaluate`, des champs de correspondance des réponses et de l’évaluation en parallèle des réponses DNS **12**
* Application des critères `ip_version` et `query_type` aux résolutions DNS internes également **13**
* Correction de la logique de correspondance des ensembles de règles dans les cas auparavant indéfinis **14**
* Ajout d’un cache DNS optimiste **15**
* Ajout d’options de délai d’attente des requêtes DNS **16**
* Ajout du serveur DNS mDNS et du critère de règle DNS `preferred_by` **17**
* Ajout des critères de règle `source_mac_address` et `source_hostname` **18**
* Personnalisation du mode DNS de TUN et interception par défaut du trafic DNS de l’interface **19**
* Ajout d’options de NAT pour UDP **20**
* Prise en charge de `sniff` lors de la pré-correspondance **21**
* Unification du client HTTP **22**
* Harmonisation des paramètres HTTP/2 et QUIC **23**
* Refonte de la prise en charge d’ACME autour d’un système de fournisseurs de certificats **24**
* Ajout des fournisseurs de certificats Cloudflare Origin CA et Tailscale **25**
* Ajout de la falsification du ClientHello TLS **26**
* Ajout des moteurs TLS de Windows et d’Apple et du moteur HTTP d’Apple **27**
* Ajout du serveur SSH de Tailscale et prise en charge de Taildrop **28**
* Prise en charge de JSON Schema **29**
* Prise en charge de plusieurs étiquettes et de `initial_path` dans les ensembles de règles **30**
* Ajout du critère `package_name_regex` aux règles de routage, aux règles DNS et aux règles headless
* Ajout des critères de règle DNS `query_client_subnet` et `query_dnssec` et de l’option d’action de règle DNS `remove_client_subnet`
* Ajout d’options de sélection des algorithmes de chiffrement, de MAC et d’échange de clés pour le sortant SSH
* Ajout de l’entrant cloudflared
* Ajout des options `include_mac_address` et `exclude_mac_address` à TUN
* Ajout de l’option TLS `handshake_timeout`
* Ajout des options `listen_port` et `accept_search_domain` pour Tailscale
* Conservation des commentaires lors du formatage
* Suppression comme prévu des [fonctionnalités obsolètes](/deprecated/)
* Présentation de [sing-box for Desktop](/clients/desktop/) pour Windows et Linux **31**
* Publication d’une version pour les appareils iOS débridés **32**
* Sur Android, les plateformes Apple et les ordinateurs, ajout de l’autocomplétion dans l’éditeur JSON, de rapports de consommation énergétique et du chiffrement des rapports exportés, et amélioration de l’outil de mise à jour
* Ajout des canaux de distribution beta, testing et oldstable pour les paquets Linux et Docker **33**
* Fin de la prise en charge de go1.24 **34**
* Mise à jour de quic-go à la version v0.61.0
* Mise à jour de gVisor à la version 20260727.0
* Mise à jour de Tailscale à la version v1.102.1
* Mise à jour d’uTLS à la version v1.8.7
* Mise à jour de NaiveProxy à la version v150.0.7871.63-2

**1**:

Les clients pour les plateformes Apple ont été transférés à un nouveau compte de développeur Apple. Les clients iOS et tvOS sont de nouveau offerts dans l’App Store sous le nom de sing-box MT. Si vous utilisez l’ancienne version de l’App Store (sing-box VT), vous devez installer la nouvelle application.

En raison de restrictions liées aux droits d’accès, SFM n’est plus offert dans le Mac App Store. Utilisez la [version autonome](/clients/apple/#téléchargement-version-autonome-macos-download-macos-standalone-version). Les profils et les réglages de l’ancienne application ne sont pas transférés. Voir [Migration](/migration/#migrer-les-données-du-client-autonome-macos-migrate-the-macos-standalone-client-data).

**2**:

Les nouveaux points de terminaison [Client OpenVPN](/configuration/endpoint/openvpn-client/) et [Serveur OpenVPN](/configuration/endpoint/openvpn-server/) sont compatibles avec les clients et serveurs OpenVPN standard. Ils prennent en charge le mode à clé statique, les anciens algorithmes de chiffrement et de hachage, les vérifications de certificats compatibles avec OpenVPN ainsi que les options d’adressage du tunnel, de calcul du MSS, de fenêtre anti-rejeu, de temporisation et de renégociation TLS. Le nouveau [serveur DNS OpenVPN](/configuration/dns/server/openvpn/) utilise les options DNS transmises par les serveurs OpenVPN. Les clients graphiques de sing-box et le [tableau de bord](https://github.com/SagerNet/sing-box-dashboard) permettent d’authentifier le client de manière interactive.

**3**:

Le nouveau point de terminaison [Client OpenConnect](/configuration/endpoint/openconnect/) prend en charge les serveurs RPV Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure et Juniper Network Connect. Il gère l’authentification unique (SSO) pour AnyConnect, les sessions d’authentification existantes, l’authentification par jeton au porteur OIDC, la compression AnyConnect et la vérification de l’hôte Fortinet via [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Le nouveau [serveur DNS OpenConnect](/configuration/dns/server/openconnect/) utilise les résolveurs transmis pour la résolution DNS fractionnée. L’authentification interactive est disponible dans les clients graphiques de sing-box et le [tableau de bord](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge estime que garder confidentiel le code source de [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) et limiter sa diffusion permet de préserver sa discrétion. En 2026, ce n’est déjà plus possible. Snell conserve toutefois des avantages que les autres protocoles à trafic aléatoire n’offrent pas, comme le multiplexage qui respecte toute la sémantique de TCP et la diversité des caractéristiques du trafic. Pour éviter de réinventer la roue, nous [l’avons implémenté en Go](https://github.com/SagerNet/sing-snell). Cette implémentation offre toutes les fonctionnalités sauf le proxy QUIC de la v5, un comportement aussi proche que possible de celui de l’implémentation officielle et des performances au moins équivalentes.

Voir [Entrant Snell](/configuration/inbound/snell/) et [Sortant Snell](/configuration/outbound/snell/).

**5**:

Depuis sing-box 1.13.0, il est possible de relayer le trafic ICMP. Le trafic TCP et UDP des entrants de couche 3 (TUN, WireGuard et Tailscale) peut désormais lui aussi être transmis directement aux points de terminaison WireGuard et Tailscale en couche 3, sans conversion vers la couche 4.

Le nouveau sortant [`bridge`](/configuration/outbound/bridge/) est l’équivalent de `direct` en couche 3. Il transmet le trafic de couche 3 (TCP, UDP et ICMP) d’un TUN ou d’autres points de terminaison de couche 3 directement sur une interface réseau. Il nécessite des privilèges élevés et fonctionne sous Linux, macOS, Windows (via WinDivert), Android avec accès root et iOS débridé. Il est également compatible avec le critère de règle de routage [`preferred_by`](/configuration/route/rule/#preferred_by).

Voir [Pré-correspondance](/configuration/shared/pre-match/).

**6**:

La nouvelle option [`network_namespaces`](/configuration/network-namespace/) définit des espaces de noms réseau Linux pour les entrants et les sortants. On les désigne par leur étiquette dans le nouveau champ [`netns`](/configuration/inbound/tun/#netns) de TUN et les champs `netns` existants des options d’[écoute](/configuration/shared/listen/#netns) et de [connexion](/configuration/shared/dial/#netns).

Le type [`unshare`](/configuration/network-namespace/unshare/) crée l’espace de noms au démarrage sans nécessiter les privilèges root. Une instance de sing-box sans accès root peut fournir une interface TUN (avec `auto_route` et `auto_redirect`) dans un espace de noms accessible à l’aide de `nsenter`.

**7**:

Le nouveau [service d’API de sing-box](/configuration/service/api/) est un serveur gRPC qui permet de surveiller et de contrôler l’instance de sing-box en cours d’exécution. Il propose la même interface que celle utilisée localement par les clients graphiques. Elle donne accès à l’état du service, aux journaux, aux groupes de sortants (sélection et tests d’URL), au mode Clash, au suivi des connexions et à des outils comme les tests de qualité du réseau, les tests STUN et les opérations Tailscale. L’option [`dashboard`](/configuration/service/api/#dashboard) permet aussi au service de télécharger, de mettre à jour et de servir [sing-box-dashboard](/configuration/service/api/#dashboard) directement sur son port d’écoute.

Les clients graphiques peuvent contrôler les instances distantes de sing-box qui exécutent le service d’API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) est un nouveau client Web pour ce service. Il offre une expérience très semblable à celle des clients graphiques. Une instance publique est accessible à l’adresse <http://sing-box-dashboard.sagernet.org> (raccourci : dash.sing-box.app).

**8**:

La nouvelle commande `sing-box api` est un client en ligne de commande du [service d’API](/configuration/service/api/). Elle donne accès aux mêmes opérations que les clients graphiques et le tableau de bord.

**9**:

Les nouveaux services [Serveur USB/IP](/configuration/service/usbip-server/) et [Client USB/IP](/configuration/service/usbip-client/) permettent d’exporter et d’importer des périphériques USB via le protocole [USB/IP](https://usbip.sourceforge.net/). Ils reposent sur [sing-usbip](https://github.com/SagerNet/sing-usbip), qui ajoute le branchement à chaud tout en restant compatible avec la norme USB/IP. L’exportation des périphériques locaux sélectionnés dans la configuration (`provider: default`) s’effectue en ligne de commande sous Linux, Windows et macOS et nécessite des privilèges élevés. Sous macOS, elle exige également une version compilée avec CGO et la désactivation de la protection de l’intégrité du système. Avec `provider: dynamic`, les clients graphiques ou [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) fournissent les périphériques en cours d’exécution via le service d’API.

**10**:

Le nouveau [service Hysteria Realm](/configuration/service/hysteria-realm/) sert de point de rendez-vous pour la traversée de NAT avec Hysteria2. Les serveurs Hysteria2 derrière un NAT s’enregistrent auprès du service Realm grâce au nouveau champ [`realm`](/configuration/inbound/hysteria2/#realm) de l’entrant. Les clients les rejoignent par l’intermédiaire de ce service grâce au nouveau champ [`realm`](/configuration/outbound/hysteria2/#realm) du sortant. Le champ [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) limite les connexions au service Realm à une seule version d’IP et [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) maintient un mappage de port UDP sur la passerelle locale via UPnP ou NAT-PMP.

**11**:

Par défaut, les connexions du client Hysteria2 imitent désormais la négociation QUIC de Chrome, ce qui rend le trafic plus difficile à identifier à partir de l’empreinte de la négociation. Chrome n’annonçant pas la prise en charge d’Ed25519, la négociation échoue avec les serveurs qui utilisent des certificats Ed25519. Voir [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Cette version ajoute aussi [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) et [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). Un nouveau type de brouillage du trafic QUIC, `gecko`, vient compléter `salamander`. Ses paramètres [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) et [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) sont configurables.

**12**:

Les champs de correspondance de la réponse ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) et [`response_extra`](/configuration/dns/rule/#response_extra)) portent sur la réponse DNS évaluée. Le nouveau champ [`match_response`](/configuration/dns/rule/#match_response) les active et une action de règle DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) préalable les renseigne. Une action [`respond`](/configuration/dns/rule_action/#respond) peut aussi renvoyer directement la réponse évaluée.

L’action `evaluate` peut attribuer une étiquette `tag` à chaque réponse. Plusieurs réponses évaluées peuvent ainsi coexister et être sélectionnées par des règles `match_response` portant une étiquette. Le nouveau champ [`race`](/configuration/dns/rule_action/#race) permet d’évaluer en parallèle plusieurs règles qui dépendent de la réponse. La première règle qui correspond s’applique et les autres requêtes sont annulées. L’option `speculative` permet de lancer des requêtes `evaluate` et `route` pendant que ces règles sont encore en attente.

Les anciens champs de filtrage d’adresse des règles DNS (`ip_cidr` et `ip_is_private` sans `match_response`), l’ancienne option d’action de règle DNS `strategy` et l’ancien critère de règle DNS `rule_set_ip_cidr_accept_empty` deviennent obsolètes. Ils seront supprimés dans sing-box 1.16.0. Voir [Migration](/migration/#migrer-les-champs-de-filtrage-dadresse-vers-la-correspondance-de-réponse-migrate-address-filter-fields-to-response-matching).

**13**:

Les champs `ip_version` et `query_type` des règles DNS ainsi que `query_type` dans les ensembles de règles référencés s’appliquent désormais à chaque évaluation des règles DNS. Cela inclut les résolutions internes de noms de domaine qui ne ciblent aucun serveur DNS précis, par exemple une action de règle de routage `resolve` sans valeur pour `server`. Il n’est plus possible de combiner ces champs avec l’un des anciens champs DNS déclarés obsolètes au point **12** dans une même configuration DNS. Une telle configuration est rejetée au démarrage. Voir [Migration](/migration/#changements-de-comportement-dip_version-et-de-query_type-dans-les-règles-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

La correspondance des ensembles de règles a toujours été décrite comme une fusion des champs de leurs règles avec ceux de la règle qui les référence. Cette description n’est toutefois intuitive que si l’ensemble contient une seule règle `default` sans `invert`. La fusion se limite désormais à ce cas précis. Tout autre ensemble référencé est traité comme un champ `other field` qui correspond dès que l’une de ses règles correspond à elle seule. Dans les cas corrigés, le comportement antérieur était de fait indéfini, contraire à l’intuition et difficile à comprendre. Nous estimons donc que ce changement préserve la compatibilité, sauf pour les configurations qui fonctionnaient sans que leurs auteurs sachent pourquoi.

**15**:

Le cache DNS optimiste renvoie immédiatement une réponse en cache même si elle a expiré, puis l’actualise en arrière-plan. Il réduit ainsi les latences les plus élevées pour les requêtes répétées. Activez-le avec [`optimistic`](/configuration/dns/#optimistic) dans les options DNS. La nouvelle option [`store_dns`](/configuration/experimental/cache-file/#store_dns) du fichier de cache permet de le conserver d’un redémarrage à l’autre. Le champ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) permet aussi de le désactiver pour une requête dans les actions de règle DNS et l’action de règle de routage `resolve`.

L’option DNS `independent_cache` et l’option `store_rdrc` du fichier de cache (remplacée par `store_dns`) deviennent obsolètes. Elles seront supprimées dans sing-box 1.16.0. Voir [Migration](/migration/#migrer-le-cache-dns-indépendant-migrate-independent-dns-cache).

**16**:

Le nouveau paramètre [`dns.timeout`](/configuration/dns/#timeout) peut être redéfini pour chaque requête au moyen d’une [action de règle DNS](/configuration/dns/rule_action/#timeout) ou de l’[action de règle de routage `resolve`](/configuration/route/rule_action/#timeout). Un champ `timeout` s’ajoute également à [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Le nouveau [serveur DNS mDNS](/configuration/dns/server/mdns/) envoie les requêtes en multidiffusion sur le réseau local. Le [serveur DNS local](/configuration/dns/server/local/) par défaut résout également `*.local.` et les zones inverses des adresses locales au lien IPv4 et IPv6. La nouvelle option [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) permet de répondre aux requêtes portant sur des noms d’hôte à une seule étiquette à l’aide du [résolveur de voisins](/configuration/shared/neighbor/).

Le nouveau critère de règle DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) correspond aux domaines que les serveurs DNS indiqués considèrent comme prioritaires. Les types de serveurs pris en charge sont `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` et `resolved`.

**18**:

De nouveaux critères permettent d’identifier les appareils du réseau local par leur adresse MAC et leur nom d’hôte grâce à la [résolution des voisins](/configuration/shared/neighbor/). Cette fonctionnalité est disponible sous Linux et macOS ainsi que dans les clients graphiques pour Android et macOS.

Voir [Règle de routage](/configuration/route/rule/#source_mac_address) et [Règle DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Ajout de [`dns_mode`](/configuration/inbound/tun/#dns_mode) et [`dns_address`](/configuration/inbound/tun/#dns_address) à l’entrant TUN. Le mode par défaut `hijack` configure désormais le DNS de l’interface à l’aide des mécanismes natifs du système (`systemd-resolved` sous Linux, DNS par interface sous Windows et sur les plateformes Apple). Il met aussi en place l’interception DNS au niveau du système (règle `iproute2` sous Linux, DNAT avec nftables lorsque `auto_redirect` est activé, filtres WFP sous Windows lorsque `strict_route` est activé).

**20**:

Les nouveaux champs [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) et [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) du [NAT UDP](/configuration/shared/udp-nat/#udp_nat_max) permettent de configurer les modes de mappage et de filtrage NAT ainsi que le nombre maximal de sessions NAT UDP pour les entrants TUN et TProxy et le point de terminaison WireGuard.

**21**:

L’action `sniff` fonctionne désormais lors de la pré-correspondance pour les connexions UDP.

Voir [Pré-correspondance](/configuration/shared/pre-match/#sniff).

**22**:

La nouvelle option de premier niveau [`http_clients`](/configuration/shared/http-client/) définit des clients HTTP réutilisables (moteur, version, connecteur, TLS et paramètres HTTP/2 et QUIC). Les composants qui effectuent des requêtes HTTP sortantes (ensembles de règles distants, fournisseurs de certificats ACME et Cloudflare Origin CA et option `verify_client_url` de DERP) acceptent désormais un objet client HTTP intégré ou l’étiquette d’une entrée de `http_clients`. Ces deux choix remplacent les champs de connexion et TLS auparavant intégrés à chaque composant.

Le champ [`route.default_http_client`](/configuration/route/#default_http_client) sélectionne le client par défaut des ensembles de règles distants. L’ancien comportement de repli, qui consiste à utiliser le sortant par défaut lorsque `http_clients` est entièrement vide, est obsolète. Il sera supprimé dans sing-box 1.16.0 en même temps que l’ancienne option `download_detour` des ensembles de règles distants.

**23**:

Les paramètres [HTTP/2](/configuration/shared/http2/) et [QUIC](/configuration/shared/quic/) sont désormais communs aux sortants fondés sur QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) et aux clients HTTP qui utilisent HTTP/2 ou HTTP/3.

Les champs de réglage de Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` et `disable_mtu_discovery` deviennent obsolètes. Ils seront supprimés dans sing-box 1.16.0.

**24**:

Les options ACME intégrées à TLS sont obsolètes. Le système de [fournisseurs de certificats](/configuration/shared/certificate-provider/), accessible via le nouveau champ TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider), les remplace. Le fournisseur [ACME](/configuration/shared/certificate-provider/acme/) propose de nouvelles options `account_key`, `key_type`, `profile` (y compris pour les certificats d’adresse IP) et `http_client`. Les fournisseurs de [défis DNS-01](/configuration/shared/dns01_challenge/) disposent désormais des options `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` et `override_domain`. Voir [Migration](/migration/#migrer-lacme-en-ligne-vers-un-fournisseur-de-certificats-migrate-inline-acme-to-certificate-provider).

**25**:

Voir [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) et [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Ajout des champs TLS sortants [`spoof`](/configuration/shared/tls/#spoof) et [`spoof_method`](/configuration/shared/tls/#spoof_method) et des champs d’action de règle de routage [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) et [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Lorsque cette fonctionnalité est activée, un faux ClientHello contenant un SNI autorisé est envoyé avant la véritable négociation pour tromper les équipements intermédiaires qui filtrent le SNI. Elle nécessite `CAP_NET_RAW` et `CAP_NET_ADMIN` ou les privilèges root sous Linux et macOS, et les droits d’administration sous Windows (ARM64 n’est pas pris en charge).

**27**:

À partir de la version 17763 de Windows, la nouvelle valeur `windows` du champ TLS sortant [`engine`](/configuration/shared/tls/#engine) confie la négociation TLS à Schannel via SSPI.

La nouvelle valeur `apple` du champ TLS sortant `engine` confie la négociation TLS à `Network.framework`. La nouvelle valeur `apple` du [champ `engine` du client HTTP](/configuration/shared/http-client/#engine) fait passer les requêtes HTTP par `NSURLSession`.

**28**:

Le nouveau champ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) lance un serveur SSH Tailscale sur le port 22 du tailnet. La liste de contrôle d’accès SSH de la console d’administration Tailscale en régit l’accès.

Les points de terminaison [Tailscale](/configuration/endpoint/tailscale/) prennent désormais aussi en charge [Taildrop](https://tailscale.com/kb/1106/taildrop). Les fichiers reçus sont enregistrés dans le dossier défini par [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Vous pouvez envoyer et gérer des fichiers au moyen des clients graphiques, du tableau de bord ou de la commande `sing-box api`.

**29**:

sing-box fournit désormais un [schéma JSON](/configuration/schema/) pour sa configuration, ce qui permet l’autocomplétion et la validation dans les éditeurs compatibles. Le nouveau champ de premier niveau `$schema` permet de sélectionner le schéma publié avec la documentation. La nouvelle commande `sing-box schema` génère un schéma adapté au binaire actuel et à ses étiquettes de compilation.

**30**:

Le champ [`tag`](/configuration/rule-set/#tag) des ensembles de règles accepte désormais une liste d’étiquettes pour définir en une fois plusieurs ensembles dont les autres options sont identiques. Chaque étiquette remplace la variable `{tag}` dans `path` ou `url`. La nouvelle option [`initial_path`](/configuration/rule-set/#initial_path) fournit le contenu initial des ensembles de règles distants.

**31**:

Le nouveau client [sing-box for Desktop](/clients/desktop/) offre les mêmes possibilités que les autres clients graphiques standard de sing-box. Il est offert pour Windows 10 et versions ultérieures (x64, x86 et arm64) et Linux (x64, arm64 et armv7l) sur [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Une nouvelle version du client iOS [sing-box for Apple](/clients/apple/) destinée aux appareils débridés est disponible sous forme de paquet `.deb` pour iOS 15.0 et versions ultérieures en mode rootless. Téléchargez-la sur [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Contrairement aux versions de l’App Store et de TestFlight, elle permet d’exécuter un [serveur SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) sur l’appareil et prend en charge le [filtrage par processus](/configuration/route/rule/#process_name) dans les règles de routage et les règles DNS.

**33**:

Les paquets Linux et les images Docker sont désormais publiés sur quatre canaux. Les canaux `sing-box` / `latest` et `sing-box-beta` / `latest-beta` correspondent respectivement à la version stable et à sa préversion, `sing-box-testing` / `latest-testing` à la branche d’essai et `sing-box-oldstable` / `latest-oldstable` à la branche stable antérieure.

**34**:

Pour faciliter la maintenance, la compilation de sing-box 1.14.0 requiert Go 1.25 ou une version ultérieure.

#### 1.14.0-rc.5

* Corrections de bogues et améliorations

#### 1.13.21

* Corrections de bogues et améliorations

#### 1.14.0-rc.4

* Corrections de bogues et améliorations

#### 1.13.20

* Corrections de bogues et améliorations

#### 1.14.0-rc.2

* Migration des clients pour les plateformes Apple vers un nouveau compte développeur Apple **1**
* Corrections de bogues et améliorations

**1**:

Les profils et les réglages ne sont pas transférés au client autonome pour macOS. Voir [Migration](/migration/#migrer-les-données-du-client-autonome-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Corrections de bogues et améliorations

#### 1.13.19

* Corrections de bogues et améliorations

#### 1.14.0-beta.16

* Corrections de bogues et améliorations

#### 1.14.0-beta.15

* Ajout de la commande `api` **1**
* Prise en charge de Taildrop **2**
* Ajout de l’option `listen_port` au point de terminaison Tailscale
* Corrections de bogues et améliorations

**1**:

La nouvelle commande `sing-box api` est un client en ligne de commande du [service d’API](/configuration/service/api/). Elle donne accès aux mêmes opérations que les clients graphiques et le tableau de bord.

**2**:

Les points de terminaison [Tailscale](/configuration/endpoint/tailscale/) prennent désormais en charge [Taildrop](https://tailscale.com/kb/1106/taildrop), la fonctionnalité de partage de fichiers de Tailscale. Les fichiers reçus sont enregistrés dans le dossier défini par la nouvelle option [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` par défaut). Vous pouvez envoyer et gérer des fichiers au moyen des clients graphiques, du tableau de bord ou de la nouvelle commande `sing-box api`.

#### 1.14.0-beta.14

* Corrections de bogues et améliorations

#### 1.13.18

* Mise à jour de naiveproxy à la version v150.0.7871.63-1
* Corrections de bogues et améliorations

#### 1.14.0-beta.10

* Corrections de bogues et améliorations

#### 1.14.0-beta.7

* Imitation de l’empreinte QUIC de Chrome par Hysteria2 **1**
* Mise à jour de quic-go à la version v0.61.0
* Mise à jour de tailscale à la version v1.102.1
* Mise à jour de gvisor à la version 20260727.0
* Corrections de bogues et améliorations

**1**:

Par défaut, les connexions du client Hysteria2 imitent désormais la négociation QUIC de Chrome, ce qui rend le trafic plus difficile à identifier à partir de l’empreinte de la négociation. Chrome n’annonçant pas la prise en charge d’Ed25519, la négociation échoue avec les serveurs qui utilisent des certificats Ed25519. Voir [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Suppression par défaut des métadonnées du client dans les requêtes AnyTLS **1**
* Mise à jour de naiveproxy à la version v150.0.7871.63-1
* Corrections de bogues et améliorations

**1**:

Nous avons constaté que le client AnyTLS téléverse des métadonnées que **le serveur à code source ouvert n’utilise pas**. D’après plusieurs signalements, des fournisseurs s’en servent à des fins de profilage et de discrimination. Nous laissons désormais ces métadonnées vides par défaut et vous permettons de les personnaliser. Voir [Métadonnées du client AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Suppression par défaut des métadonnées du client dans les requêtes AnyTLS **1**
* Corrections de bogues et améliorations

**1**:

Nous avons constaté que le client AnyTLS téléverse des métadonnées que **le serveur à code source ouvert n’utilise pas**. D’après plusieurs signalements, des fournisseurs s’en servent à des fins de profilage et de discrimination. Nous laissons désormais ces métadonnées vides par défaut et vous permettons de les personnaliser. Voir [Métadonnées du client AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Corrections de bogues et améliorations

#### 1.13.15

* Corrections de bogues et améliorations

#### 1.14.0-beta.2

* Prise en charge de [JSON Schema](/configuration/schema/) **1**
* Corrections de bogues et améliorations

**1**:

sing-box fournit désormais un schéma JSON pour sa configuration, ce qui permet l’autocomplétion et la validation dans les éditeurs compatibles. Le nouveau champ de premier niveau `$schema` permet de sélectionner le schéma publié avec la documentation. La nouvelle commande `sing-box schema` génère un schéma adapté au binaire actuel et à ses étiquettes de compilation.

Nous avons également amélioré l’éditeur JSON des clients graphiques pour macOS, Android, Windows et Linux et ajouté l’autocomplétion fondée sur le schéma.

#### 1.14.0-beta.1

* Correction de la logique de correspondance des ensembles de règles dans les cas auparavant indéfinis **1**
* Prise en charge de l’évaluation en parallèle des réponses DNS **2**
* Corrections de bogues et améliorations

**1**:

La correspondance des ensembles de règles a toujours été décrite comme une fusion des champs de leurs règles avec ceux de la règle qui les référence. Cette description n’est toutefois intuitive que si l’ensemble contient une seule règle `default` sans `invert`. La fusion se limite désormais à ce cas précis. Tout autre ensemble référencé est traité comme un champ `other field` qui correspond dès que l’une de ses règles correspond à elle seule. Dans les cas corrigés, le comportement antérieur était de fait indéfini, contraire à l’intuition et difficile à comprendre. Nous estimons donc que ce changement préserve la compatibilité, sauf pour les configurations qui fonctionnaient sans que leurs auteurs sachent pourquoi.

**2**:

L’action [`evaluate`](/configuration/dns/rule_action/#evaluate) peut désormais attribuer une étiquette `tag` à chaque réponse. Plusieurs réponses évaluées peuvent ainsi coexister et être sélectionnées par des règles [`match_response`](/configuration/dns/rule/#match_response) portant une étiquette. Le nouveau champ [`race`](/configuration/dns/rule_action/#race) permet d’évaluer en parallèle plusieurs règles qui dépendent de la réponse. La première règle qui correspond s’applique et les autres requêtes sont annulées. La nouvelle option `speculative` permet de lancer des requêtes `evaluate` et `route` pendant que ces règles sont encore en attente. La latence diminue, au prix de requêtes parfois inutiles.

#### 1.14.0-alpha.50

* Amélioration de l’interopérabilité d’OpenVPN **1**
* Amélioration de l’interopérabilité d’OpenConnect **2**
* Prise en charge de la vérification de l’hôte Fortinet **3**
* Corrections de bogues et améliorations

**1**:

Le client et le serveur OpenVPN sont désormais compatibles avec davantage d’installations existantes grâce au mode à clé statique, à la prise en charge d’autres anciens algorithmes de chiffrement et de hachage et à des vérifications compatibles avec OpenVPN portant sur la finalité du certificat, l’utilisation de la clé, son utilisation étendue et le profil du certificat. Ils gèrent aussi davantage d’options OpenVPN pour l’adressage du tunnel, le calcul du MSS, les fenêtres anti-rejeu, les temporisations et la renégociation TLS. Le nouveau [serveur DNS OpenVPN](/configuration/dns/server/openvpn/) peut utiliser les options DNS récentes et anciennes transmises par les serveurs OpenVPN. Le serveur sing-box peut transmettre ces deux formats.

**2**:

Le client OpenConnect prend désormais en charge les sessions d’authentification existantes, l’authentification par jeton au porteur OIDC, des champs supplémentaires pour la plateforme et l’identité mobile AnyConnect, ainsi que la compression AnyConnect. Il permet de régler la MTU, les délais de détection des pairs inactifs (DPD) et de reconnexion, le maintien des connexions TCP, les paramètres de confiance TLS et l’épinglage des certificats. Le nouveau [serveur DNS OpenConnect](/configuration/dns/server/openconnect/) peut utiliser les résolveurs transmis pour la résolution DNS fractionnée et, si l’option correspondante est activée, les résolveurs généraux transmis par le serveur.

**3**:

Le point de terminaison [Client OpenConnect](/configuration/endpoint/openconnect/) peut désormais transmettre les résultats de la vérification de l’hôte Fortinet à l’aide de la nouvelle option [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Prise en charge de l’authentification unique pour AnyConnect **1**
* Prise en charge de Linux par le [client de bureau](/clients/desktop/) **2**
* Corrections de bogues et améliorations

**1**:

Le point de terminaison [Client OpenConnect](/configuration/endpoint/openconnect/) prend désormais en charge l’authentification unique (SSO) auprès des serveurs Cisco AnyConnect dans les clients graphiques de sing-box.

**2**:

Le client [sing-box for Desktop](/clients/desktop/) est maintenant offert pour Linux (x64, arm64 et armv7l) sur [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Prise en charge du client et du serveur OpenVPN **1**
* Prise en charge du client OpenConnect **2**
* Corrections de bogues et améliorations

**1**:

Les nouveaux points de terminaison [Client OpenVPN](/configuration/endpoint/openvpn-client/) et [Serveur OpenVPN](/configuration/endpoint/openvpn-server/) sont compatibles avec les clients et serveurs OpenVPN standard. Les clients graphiques de sing-box et le [tableau de bord](https://github.com/SagerNet/sing-box-dashboard) permettent d’authentifier le client de manière interactive.

**2**:

Le nouveau point de terminaison [Client OpenConnect](/configuration/endpoint/openconnect/) prend en charge les serveurs RPV Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure et Juniper Network Connect. L’authentification interactive est disponible dans les clients graphiques de sing-box et le [tableau de bord](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Prise en charge de plusieurs étiquettes par ensemble de règles **1**
* Ajout d’options de NAT pour UDP **2**
* Corrections de bogues et améliorations

**1**:

Le champ [`tag`](/configuration/rule-set/#tag) des ensembles de règles accepte désormais une liste d’étiquettes pour définir en une fois plusieurs ensembles dont les autres options sont identiques. Chaque étiquette remplace la variable `{tag}` dans `path` ou `url`.

**2**:

Les nouveaux champs [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) et [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) du [NAT UDP](/configuration/shared/udp-nat/#udp_nat_max) permettent de configurer les modes de mappage et de filtrage NAT ainsi que le nombre maximal de sessions NAT UDP pour les entrants TUN et TProxy et le point de terminaison WireGuard.

#### 1.14.0-alpha.45

* Amélioration du client Windows **1**
* Corrections de bogues et améliorations

**1**:

Le [client Windows](/clients/desktop/) intègre désormais un outil de mise à jour et prend en charge le partage natif de profils sing-box et de fichiers JSON sous Windows. Le terminal SSH de Tailscale a été corrigé. Le [serveur SSH de Tailscale](/configuration/endpoint/tailscale/#ssh_server) peut désormais ouvrir des sessions pour n’importe quel utilisateur local dans le client graphique. En ligne de commande, il reste limité au compte sous lequel s’exécute sing-box. De plus, les configurations qui utilisent des privilèges sans rapport avec le réseau sont désormais rejetées par défaut. Un mode non sécurisé permet de les autoriser.

#### 1.14.0-alpha.44

* Présentation de notre [nouveau client Windows](/clients/desktop/) **1**
* Corrections de bogues et améliorations

**1**:

Le nouveau [client Windows](/clients/desktop/) offre les mêmes possibilités que les autres clients graphiques standard de sing-box. Il est offert pour Windows 10 et versions ultérieures (x64, x86 et arm64) sous forme de programme d’installation sur [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Prise en charge des espaces de noms réseau **1**
* Corrections de bogues et améliorations

**1**:

La nouvelle option [`network_namespaces`](/configuration/network-namespace/) définit des espaces de noms réseau Linux pour les entrants et les sortants. On les désigne par leur étiquette dans le nouveau champ [`netns`](/configuration/inbound/tun/#netns) de TUN et les champs `netns` existants des options d’[écoute](/configuration/shared/listen/#netns) et de [connexion](/configuration/shared/dial/#netns).

Le type [`unshare`](/configuration/network-namespace/unshare/) crée l’espace de noms au démarrage sans nécessiter les privilèges root. Une instance de sing-box sans accès root peut fournir une interface TUN (avec `auto_route` et `auto_redirect`) dans un espace de noms accessible à l’aide de `nsenter`.

#### 1.14.0-alpha.42

* Corrections de bogues et améliorations

#### 1.14.0-alpha.41

* Prise en charge du sortant bridge sous Windows **1**
* Prise en charge de `preferred_by` par le sortant bridge **2**
* Possibilité de limiter les connexions Hysteria2 Realm à une seule version d’IP **3**
* Ajout du mappage de ports pour Hysteria2 Realm **4**
* Corrections de bogues et améliorations

**1**:

Le sortant [`bridge`](/configuration/outbound/bridge/) est désormais pris en charge sous Windows grâce à WinDivert. Il nécessite les droits d’administration.

**2**:

Le sortant [`bridge`](/configuration/outbound/bridge/) fonctionne désormais avec le critère de règle de routage [`preferred_by`](/configuration/route/rule/#preferred_by). Nous recommandons d’utiliser `preferred_by` comme condition préalable dans la règle `route`. Ce critère ne s’applique que lors de la [pré-correspondance](/configuration/shared/pre-match/) et exclut les adresses locales non routables.

**3**:

Le nouveau champ [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) des entrants et sortants limite les connexions au service Realm (STUN, perforation du NAT et chemin QUIC qui en résulte) à une seule version d’IP.

**4**:

Le nouveau champ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) des entrants et sortants maintient un mappage de port UDP sur la passerelle locale via UPnP ou NAT-PMP. Il améliore la fiabilité de la perforation du NAT derrière les passerelles compatibles.

#### 1.14.0-alpha.40

* Ajout du sortant bridge **1**
* Corrections de bogues et améliorations

**1**:

Le nouveau sortant `bridge` est l’équivalent de `direct` en couche 3. Il transmet le trafic de couche 3 (TCP, UDP et ICMP) d’un TUN ou d’autres points de terminaison de couche 3 directement sur une interface réseau, sans conversion de la couche 3 vers la couche 4. Il nécessite des privilèges élevés et fonctionne sous Linux, macOS, Android avec accès root et iOS débridé.

Voir [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Prise en charge du transfert de couche 3 **1**
* Corrections de bogues et améliorations

**1**:

Depuis sing-box 1.13.0, il est possible de relayer le trafic ICMP. Le trafic TCP et UDP des entrants de couche 3 (TUN, WireGuard et Tailscale) peut désormais lui aussi être transmis directement aux points de terminaison WireGuard et Tailscale en couche 3, sans conversion vers la couche 4.

Voir [Pré-correspondance](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Prise en charge du protocole Snell **1**
* Corrections de bogues et améliorations

**1**:

Surge estime que garder confidentiel le code source de [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) et limiter sa diffusion permet de préserver sa discrétion. En 2026, ce n’est déjà plus possible. Snell conserve toutefois des avantages que les autres protocoles à trafic aléatoire n’offrent pas, comme le multiplexage qui respecte toute la sémantique de TCP et la diversité des caractéristiques du trafic. Pour éviter de réinventer la roue, nous [l’avons implémenté en Go](https://github.com/SagerNet/sing-snell). Cette implémentation offre toutes les fonctionnalités sauf le proxy QUIC de la v5, un comportement aussi proche que possible de celui de l’implémentation officielle et des performances au moins équivalentes.

Voir [Entrant Snell](/configuration/inbound/snell/) et [Sortant Snell](/configuration/outbound/snell/).

#### 1.13.14

* Corrections de bogues et améliorations

#### 1.14.0-alpha.33

* Publication d’une version pour les appareils iOS débridés **1**
* Corrections de bogues et améliorations

**1**:

Une nouvelle version du client iOS [sing-box for Apple](/clients/apple/) destinée aux appareils débridés est disponible sous forme de paquet `.deb` pour iOS 15.0 et versions ultérieures en mode rootless. Téléchargez-la sur [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Contrairement aux versions de l’App Store et de TestFlight, elle permet d’exécuter un [serveur SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) sur l’appareil et prend en charge le [filtrage par processus](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`, etc.) dans les règles de routage et les règles DNS.

#### 1.14.0-alpha.32

* Prise en charge du tableau de bord par le service d’API **1**
* Ajout du service USB/IP **2**
* Corrections de bogues et améliorations

**1**:

Le [service d’API de sing-box](/configuration/service/api/) peut désormais télécharger, mettre à jour et servir [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) directement sur son port d’écoute grâce à la nouvelle option [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Les nouveaux services [Serveur USB/IP](/configuration/service/usbip-server/) et [Client USB/IP](/configuration/service/usbip-client/) permettent d’exporter et d’importer des périphériques USB via le protocole [USB/IP](https://usbip.sourceforge.net/). Ils reposent sur [sing-usbip](https://github.com/SagerNet/sing-usbip), qui ajoute le branchement à chaud tout en restant compatible avec la norme USB/IP. L’exportation des périphériques locaux sélectionnés dans la configuration (`provider: default`) s’effectue en ligne de commande sous Linux, Windows et macOS et nécessite des privilèges élevés. Sous macOS, elle exige également une version compilée avec CGO et la désactivation de la protection de l’intégrité du système. Avec `provider: dynamic`, les clients graphiques pour macOS et Android ou [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) fournissent les périphériques en cours d’exécution via le service d’API.

#### 1.14.0-alpha.31

* Corrections de bogues et améliorations

#### 1.14.0-alpha.30

* Présentation du service d’API de sing-box **1**
* Présentation du contrôle à distance sur Android et les plateformes Apple **2**
* Présentation de sing-box Dashboard **3**
* Corrections de bogues et améliorations

**1**:

Le nouveau [service d’API de sing-box](/configuration/service/api/) est un serveur gRPC qui permet de surveiller et de contrôler l’instance de sing-box en cours d’exécution. Il propose la même interface que celle utilisée localement par les clients graphiques. Elle donne accès à l’état du service, aux journaux, aux groupes de sortants (sélection et tests d’URL), au mode Clash, au suivi des connexions et à des outils comme les tests de qualité du réseau, les tests STUN et les opérations Tailscale.

**2**:

Les clients graphiques pour les plateformes Apple et Android peuvent désormais contrôler les instances distantes de sing-box qui exécutent le service d’API. Les serveurs distants (URL et secret) se gèrent dans les réglages. Vous pouvez ensuite passer du service local aux instances distantes dans les pages du tableau de bord, des journaux, des connexions, des groupes et des outils.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) est un nouveau client Web pour le service d’API. Il offre une expérience très semblable à celle des clients graphiques. Une instance publique est accessible à l’adresse <http://sing-box-dashboard.sagernet.org> (raccourci : dash.sing-box.app).

#### 1.14.0-alpha.29

* Corrections de bogues et améliorations

#### 1.13.13

* Corrections de bogues et améliorations

#### 1.14.0-alpha.27

* Ajout d’un serveur SSH Tailscale **1**
* Corrections de bogues et améliorations

**1**:

Le nouveau champ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) des points de terminaison [Tailscale](/configuration/endpoint/tailscale/) lance un serveur SSH Tailscale sur le port 22 du tailnet. La liste de contrôle d’accès SSH de la console d’administration Tailscale régit l’accès et associe chaque connexion à un utilisateur local. Le comportement varie selon la plateforme. iOS et tvOS ne sont pas encore pris en charge. Le champ accepte `true` (équivalent à `{ "enabled": true }`) ou un objet qui permet aussi de définir [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) et [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Ajout du brouillage gecko pour Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Ajout de `gecko` comme nouveau type de brouillage du trafic QUIC pour l’[entrant Hysteria2](/configuration/inbound/hysteria2/#obfstype) et le [sortant Hysteria2](/configuration/outbound/hysteria2/#obfstype), en complément de `salamander`. Gecko permet de configurer les champs [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (512 par défaut) et [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (1 200 par défaut).

#### 1.14.0-alpha.25

* Retrait des champs de connexion du point de terminaison Tailscale de la liste des fonctionnalités obsolètes et suppression de `control_http_client` **1**
* Corrections de bogues et améliorations

**1**:

Le champ `control_http_client` des points de terminaison [Tailscale](/configuration/endpoint/tailscale/) introduit dans `1.14.0-alpha.13` a été supprimé. Les [champs de connexion](/configuration/endpoint/tailscale/#champs-de-connexion-dial-fields) ne sont plus obsolètes.

#### 1.13.12

* Mise à jour de naiveproxy à la version v148.0.7778.96-1
* Corrections de bogues et améliorations

#### 1.14.0-alpha.22

* Ajout du service Hysteria Realm et prise en charge de la traversée de NAT pour Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Le nouveau [service Hysteria Realm](/configuration/service/hysteria-realm/) sert de point de rendez-vous pour la traversée de NAT avec Hysteria2. Les serveurs Hysteria2 derrière un NAT s’enregistrent auprès du service Realm grâce au nouveau champ [`realm`](/configuration/inbound/hysteria2/#realm) de l’entrant. Les clients les rejoignent par l’intermédiaire de ce service grâce au nouveau champ [`realm`](/configuration/outbound/hysteria2/#realm) du sortant.

#### 1.14.0-alpha.21

* Personnalisation du mode DNS de TUN et interception par défaut du trafic DNS de l’interface **1**
* Ajout d’un serveur DNS mDNS **2**
* Ajout du critère de règle DNS `preferred_by` **3**
* Ajout de la résolution des noms d’hôte à partir des voisins pour le serveur DNS local **4**
* Mise à jour de NaiveProxy à la version 148.0.7778.96-1
* Ajout de méthodes de falsification du ClientHello TLS et prise en charge de cette fonctionnalité dans les actions de règle de routage **5**
* Corrections de bogues et améliorations

**1**:

Ajout de [`dns_mode`](/configuration/inbound/tun/#dns_mode) et [`dns_address`](/configuration/inbound/tun/#dns_address) à l’entrant TUN. Le mode par défaut `hijack` configure désormais le DNS de l’interface à l’aide des mécanismes natifs du système (`systemd-resolved` sous Linux, DNS par interface sous Windows et sur les plateformes Apple). Il met aussi en place l’interception DNS au niveau du système (règle `iproute2` sous Linux, DNAT avec nftables lorsque `auto_redirect` est activé, filtres WFP sous Windows lorsque `strict_route` est activé).

**2**:

Le nouveau [serveur DNS mDNS](/configuration/dns/server/mdns/) envoie les requêtes en multidiffusion sur le réseau local. Le [serveur DNS local](/configuration/dns/server/local/) par défaut résout également `*.local.` et les zones inverses des adresses locales au lien IPv4 et IPv6.

**3**:

Le nouveau critère de règle DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) correspond aux domaines que les serveurs DNS indiqués considèrent comme prioritaires. Les types de serveurs pris en charge sont `hosts`, `local`, `mdns`, `tailscale` et `resolved`. Les pages d’exemples [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) et [Resolved](/configuration/dns/server/resolved/) ont été mises à jour pour utiliser ce critère à la place de l’ancienne combinaison `evaluate` + `ip_accept_any` + `respond`.

**4**:

Ajout de [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) au serveur DNS local. Pour chacun des suffixes indiqués (commençant par `.`), les requêtes A/AAAA portant sur des hôtes dont le nom ne comporte qu’une seule étiquette avant le suffixe sont traitées par le [résolveur de voisins](/configuration/shared/neighbor/) au lieu du serveur en amont (exemple : `[".", ".lan"]`).

**5**:

Ajout des [méthodes de falsification](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` et `wrong-timestamp`. Les nouveaux champs [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) et [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) des actions de règle de routage permettent de falsifier le ClientHello TLS règle par règle sans configurer TLS sur le sortant.

#### 1.14.0-alpha.20

* Corrections de bogues et améliorations

#### 1.14.0-alpha.19

* Conservation des commentaires lors du formatage
* Ajout d’options de sélection des algorithmes de chiffrement, de MAC et d’échange de clés pour le sortant SSH **1**
* Ajout d’options de délai d’attente des requêtes DNS **2**
* Corrections de bogues et améliorations

**1**:

Voir [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Le nouveau paramètre [`dns.timeout`](/configuration/dns/#timeout) peut être redéfini pour chaque requête au moyen d’une [action de règle DNS](/configuration/dns/rule_action/#timeout) ou de l’[action de règle de routage `resolve`](/configuration/route/rule_action/#timeout). Un champ `timeout` s’ajoute également à [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Ajout du moteur TLS de Windows **1**
* Corrections de bogues et améliorations

**1**:

La nouvelle valeur `windows` du champ TLS sortant [`engine`](/configuration/shared/tls/#engine) confie la négociation TLS à Schannel via SSPI. Cette fonctionnalité nécessite au minimum la version 17763 de Windows (Windows 10 version 1809, Windows Server 2019 ou version ultérieure). La négociation de TLS 1.3 nécessite au minimum Windows 11 ou Windows Server 2022.

#### 1.13.11

* Correction d’une défaillance de la recherche de processus apparue dans la version 1.13.9
* Corrections de bogues et améliorations

#### 1.14.0-alpha.16

* Prise en charge des profils ACME pour les certificats d’adresse IP **1**
* Corrections de bogues et améliorations

**1**:

Voir [Fournisseur de certificats ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Correction d’une défaillance de la recherche de processus apparue dans la version 1.13.9

#### 1.14.0-alpha.15

* Prise en charge des domaines de recherche pour le DNS de Tailscale **1**
* Corrections de bogues et améliorations

**1**:

Voir [Serveur DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Corrections de bogues et améliorations

#### 1.14.0-alpha.13

* Unification du client HTTP **1**
* Ajout des moteurs HTTP et TLS d’Apple **2**
* Harmonisation des paramètres HTTP/2 et QUIC **3**
* Ajout de la falsification du ClientHello TLS **4**
* Corrections de bogues et améliorations

**1**:

La nouvelle option de premier niveau [`http_clients`](/configuration/shared/http-client/) définit des clients HTTP réutilisables (moteur, version, connecteur, TLS et paramètres HTTP/2 et QUIC). Les composants qui effectuent des requêtes HTTP sortantes (ensembles de règles distants, fournisseurs de certificats ACME et Cloudflare Origin CA, option `verify_client_url` de DERP et option `control_http_client` de Tailscale) acceptent désormais un objet client HTTP intégré ou l’étiquette d’une entrée de `http_clients`. Ces deux choix remplacent les champs de connexion et TLS auparavant intégrés à chaque composant.

Le champ [`route.default_http_client`](/configuration/route/#default_http_client) sélectionne le client HTTP par défaut des ensembles de règles distants. S’il est vide, la première entrée de `http_clients` est utilisée. L’ancien comportement de repli, qui consiste à utiliser le sortant par défaut lorsque `http_clients` est entièrement vide, est obsolète. Il sera supprimé dans sing-box 1.16.0 en même temps que l’ancienne option `download_detour` des ensembles de règles distants et les anciens champs de connexion des points de terminaison Tailscale.

**2**:

Sur les plateformes Apple, le nouveau moteur `apple` peut être utilisé indépendamment à deux endroits.

* Le [champ `engine` du client HTTP](/configuration/shared/http-client/#engine) fait passer les requêtes HTTP par `NSURLSession`.
* Le champ TLS sortant [`engine`](/configuration/shared/tls/#engine) confie la négociation TLS à `Network.framework` pour les connexions TCP directes des clients TLS.

Les restrictions liées à la plateforme pour chacun des deux moteurs sont décrites dans la documentation du champ correspondant.

**3**:

Les paramètres [HTTP/2](/configuration/shared/http2/) et [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) sont désormais communs aux sortants fondés sur QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) et aux clients HTTP qui utilisent HTTP/2 ou HTTP/3.

Les champs de réglage de Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` et `disable_mtu_discovery` deviennent obsolètes. Ils seront supprimés dans sing-box 1.16.0.

**4**:

Ajout des champs TLS sortants [`spoof`](/configuration/shared/tls/#spoof) et [`spoof_method`](/configuration/shared/tls/#spoof_method). Lorsque cette fonctionnalité est activée, un faux ClientHello contenant un SNI autorisé est envoyé avant la véritable négociation pour tromper les équipements intermédiaires qui filtrent le SNI. Elle nécessite `CAP_NET_RAW` et `CAP_NET_ADMIN` ou les privilèges root sous Linux et macOS, et les droits d’administration sous Windows (ARM64 n’est pas pris en charge). Les adresses IP littérales sont refusées comme noms de serveur.

#### 1.14.0-alpha.12

* Correction du serveur DNS fake-ip pour qu’il renvoie SUCCESS lorsque le type d’adresse n’est pas configuré
* Corrections de bogues et améliorations

#### 1.13.8

* Mise à jour de naiveproxy à la version v147.0.7727.49-1
* Correction du serveur DNS fake-ip pour qu’il renvoie SUCCESS lorsque le type d’adresse n’est pas configuré
* Corrections de bogues et améliorations

#### 1.14.0-alpha.11

* Ajout d’un cache DNS optimiste **1**
* Mise à jour de NaiveProxy à la version 147.0.7727.49
* Corrections de bogues et améliorations

**1**:

Le cache DNS optimiste renvoie immédiatement une réponse en cache même si elle a expiré, puis l’actualise en arrière-plan. Il réduit ainsi les latences les plus élevées pour les requêtes répétées. Activez-le avec [`optimistic`](/configuration/dns/#optimistic) dans les options DNS. La nouvelle option [`store_dns`](/configuration/experimental/cache-file/#store_dns) du fichier de cache permet de le conserver d’un redémarrage à l’autre. Le champ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) permet aussi de le désactiver pour une requête dans les actions de règle DNS et l’action de règle de routage `resolve`.

L’option DNS `independent_cache` et l’option `store_rdrc` du fichier de cache (remplacée par `store_dns`) deviennent obsolètes. Elles seront supprimées dans sing-box 1.16.0. Voir [Migration](/migration/#migrer-le-cache-dns-indépendant-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Ajout de l’action de règle DNS `evaluate` et des champs de correspondance des réponses **1**
* Application des critères `ip_version` et `query_type` aux résolutions DNS internes également **2**
* Ajout du critère `package_name_regex` aux règles de routage, aux règles DNS et aux règles headless **3**
* Ajout de l’entrant cloudflared **4**
* Corrections de bogues et améliorations

**1**:

Les champs de correspondance de la réponse ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) et [`response_extra`](/configuration/dns/rule/#response_extra)) portent sur la réponse DNS évaluée. Le nouveau champ [`match_response`](/configuration/dns/rule/#match_response) les active et une action de règle DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) préalable les renseigne. Une action [`respond`](/configuration/dns/rule_action/#respond) peut aussi renvoyer directement la réponse évaluée.

Les anciens champs de filtrage d’adresse des règles DNS (`ip_cidr` et `ip_is_private` sans `match_response`), l’ancienne option d’action de règle DNS `strategy` et l’ancien critère de règle DNS `rule_set_ip_cidr_accept_empty` deviennent obsolètes. Ils seront supprimés dans sing-box 1.16.0. Voir [Migration](/migration/#migrer-les-champs-de-filtrage-dadresse-vers-la-correspondance-de-réponse-migrate-address-filter-fields-to-response-matching).

**2**:

Les champs `ip_version` et `query_type` des règles DNS ainsi que `query_type` dans les ensembles de règles référencés s’appliquent désormais à chaque évaluation des règles DNS. Cela inclut les résolutions internes de noms de domaine qui ne ciblent aucun serveur DNS précis, par exemple une action de règle de routage `resolve` sans valeur pour `server`. Il n’est plus possible de combiner ces champs avec l’un des anciens champs DNS déclarés obsolètes au point **1** dans une même configuration DNS. Une telle configuration est rejetée au démarrage. Voir [Migration](/migration/#changements-de-comportement-dip_version-et-de-query_type-dans-les-règles-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Voir [Règle de routage](/configuration/route/rule/#package_name_regex), [Règle DNS](/configuration/dns/rule/#package_name_regex) et [Règle headless](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Voir [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Corrections de bogues et améliorations

#### 1.13.6

* Corrections de bogues et améliorations

#### 1.14.0-alpha.8

* Ajout du profil BBR et d’intervalles aléatoires entre les sauts de port pour Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Voir [Entrant Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) et [Sortant Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Corrections de bogues et améliorations

#### 1.14.0-alpha.7

* Corrections de bogues et améliorations

#### 1.13.4

* Corrections de bogues et améliorations

#### 1.14.0-alpha.4

* Refonte de la prise en charge d’ACME autour d’un système de fournisseurs de certificats **1**
* Ajout du fournisseur de certificats Cloudflare Origin CA **2**
* Ajout du fournisseur de certificats Tailscale **3**
* Corrections de bogues et améliorations

**1**:

Voir [Fournisseur de certificats](/configuration/shared/certificate-provider/) et [Migration](/migration/#migrer-lacme-en-ligne-vers-un-fournisseur-de-certificats-migrate-inline-acme-to-certificate-provider).

**2**:

Voir [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Voir [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Ajout de paquets APK pour OpenWrt et Alpine aux versions publiées **1**
* Rétroportage vers macOS 10.13 High Sierra **2**
* Prise en charge de WebSocket pour l’API Responses dans le service OCM **3**
* Corrections de bogues et améliorations

**1**:

Les noms des fichiers APK pour Alpine contiennent `linux` pour les distinguer des APK pour OpenWrt, qui portent le préfixe `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Les binaires destinés aux anciennes versions de macOS (suffixe `-legacy-macos-10.13`) prennent désormais en charge macOS 10.13 High Sierra. Ils sont compilés avec Go 1.25 et les correctifs de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Voir [OCM](/configuration/service/ocm).

#### 1.12.24

* Corrections de bogues et améliorations

#### 1.14.0-alpha.2

* Ajout de paquets APK pour OpenWrt et Alpine aux versions publiées **1**
* Rétroportage vers macOS 10.13 High Sierra **2**
* Prise en charge de WebSocket pour l’API Responses dans le service OCM **3**
* Corrections de bogues et améliorations

**1**:

Les noms des fichiers APK pour Alpine contiennent `linux` pour les distinguer des APK pour OpenWrt, qui portent le préfixe `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Les binaires destinés aux anciennes versions de macOS (suffixe `-legacy-macos-10.13`) prennent désormais en charge macOS 10.13 High Sierra. Ils sont compilés avec Go 1.25 et les correctifs de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Voir [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Ajout des critères de règle `source_mac_address` et `source_hostname` **1**
* Ajout des options `include_mac_address` et `exclude_mac_address` à TUN **2**
* Mise à jour de NaiveProxy à la version 145.0.7632.159 **3**
* Corrections de bogues et améliorations

**1**:

De nouveaux critères permettent d’identifier les appareils du réseau local par leur adresse MAC et leur nom d’hôte grâce à la résolution des voisins. Cette fonctionnalité est disponible sous Linux et macOS ainsi que dans les clients graphiques pour Android et macOS.

Voir [Règle de routage](/configuration/route/rule/#source_mac_address), [Règle DNS](/configuration/dns/rule/#source_mac_address) et [Résolution des voisins](/configuration/shared/neighbor/).

**2**:

Vous pouvez limiter le routage TUN à certains appareils ou en exclure d’autres selon leur adresse MAC. Cette fonctionnalité nécessite Linux avec `auto_route` et `auto_redirect` activés.

Voir [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Project S assure la maintenance de cette mise à jour du code de Chromium. Il ne s’agit pas d’une mise à jour officielle de NaiveProxy.

#### 1.13.2

* Corrections de bogues et améliorations

#### 1.13.1

* Corrections de bogues et améliorations

#### 1.12.14

* Rétroportage de correctifs

#### 1.13.0

Principaux changements depuis la version 1.12

* Ajout du sortant NaiveProxy **1**
* Prise en charge de la pré-correspondance pour `auto_redirect` **2**
* Amélioration de `auto_redirect` **3**
* Ajout d’une option pour utiliser le magasin de certificats racines de Chrome **4**
* Ajout d’options pour les fournisseurs de défis ACME DNS-01 **5**
* Prise en charge de l’état du Wi-Fi sous Linux et Windows **6**
* Ajout aux options TLS des préférences de courbes, de l’épinglage de l’empreinte SHA-256 de la clé publique, de mTLS et de l’option ECH `query_server_name` **7**
* Prise en charge de kTLS **8**
* Prise en charge du relais des requêtes d’écho ICMP (ping) **9**
* Ajout des critères de règle `interface_address`, `network_interface_address` et `default_interface_address` **10**
* Ajout du critère de règle de routage `preferred_by` **11**
* Amélioration du serveur DNS `local` **12**
* Ajout des options `disable_tcp_keep_alive`, `tcp_keep_alive` et `tcp_keep_alive_interval` aux champs d’écoute et de connexion **13**
* Ajout de l’option `bind_address_no_port` aux champs de connexion **14**
* Ajout d’options d’interface système, de serveur relais et d’annonce d’étiquettes pour le point de terminaison Tailscale **15**
* Ajout du service Claude Code Multiplexer **16**
* Ajout du service OpenAI Codex Multiplexer **17**
* Refonte de l’interface graphique sur Android et les plateformes Apple
* Prise en charge du partage de configurations via [QRS](https://github.com/qifi-dev/qrs) sur Android et les plateformes Apple
* Ajout d’une protection contre la détection du RPV via Xposed sur Android
* Fin de la prise en charge de go1.23 **18**
* Fin de la prise en charge d’Android 5.0 **19**
* Mise à jour d’uTLS à la version v1.8.2 **20**
* Mise à jour de quic-go à la version v0.59.0
* Mise à jour de gVisor à la version v20250811
* Mise à jour de Tailscale à la version v1.92.4

**1**:

Le sortant NaiveProxy prend désormais en charge QUIC, ECH, le transport d’UDP sur TCP et la configuration de la régulation de la congestion QUIC.

Cette fonctionnalité est offerte seulement sur les plateformes Apple, Android, Windows et certaines architectures Linux. Chaque version pour Windows inclut `libcronet.dll`. Assurez-vous que ce fichier se trouve dans le même dossier que `sing-box.exe` ou dans l’un des dossiers indiqués dans `PATH`.

Voir [Sortant NaiveProxy](/configuration/outbound/naive/).

**2**:

Le champ `auto_redirect` permet désormais à certaines connexions de contourner sing-box en fonction des règles de routage.

La nouvelle action de règle `bypass` permet d’utiliser cette fonctionnalité. Si la règle correspond lors de la pré-correspondance, la connexion s’établit directement, sans passer par sing-box.

Cette fonctionnalité nécessite Linux avec `auto_redirect` activé.

Voir [Pré-correspondance](/configuration/shared/pre-match/) et [Action de règle](/configuration/route/rule_action/#bypass).

**3**:

Pour résoudre des problèmes de compatibilité, `auto_redirect` rejette désormais les connexions MPTCP par défaut. La nouvelle option `exclude_mptcp` permet de les laisser contourner sing-box.

Ajout d’une règle de repli iproute2 vérifiée après les règles par défaut du système (32766 : main, 32767 : default). Elle dirige le trafic vers la table de sing-box lorsqu’aucune route n’est trouvée dans les tables du système. Vous pouvez personnaliser l’index de la règle avec `auto_redirect_iproute2_fallback_rule_index` (32768 par défaut).

Voir [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Ajout de `chrome` aux options de magasin de certificats, aux côtés de `mozilla`. Les deux magasins excluent les certificats des autorités de certification établies en Chine.

Voir [Certificat](/configuration/certificate/#store).

**5**:

Voir [Défi DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box peut désormais surveiller l’état du Wi-Fi sous Linux et Windows pour appliquer des règles de routage fondées sur `wifi_ssid` et `wifi_bssid`.

Voir [État du Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Voir [TLS](/configuration/shared/tls/).

**8**:

Ajout des options `kernel_tx` et `kernel_rx` pour TLS en entrée. Elles permettent de déléguer le traitement TLS au noyau via `splice(2)` sous Linux 5.1 ou version ultérieure avec TLS 1.3.

Voir [TLS](/configuration/shared/tls/).

**9**:

sing-box peut désormais relayer les requêtes d’écho ICMP (ping). Les règles de routage disposent d’un nouveau type de réseau `icmp`. Le relais fonctionne des entrants TUN, WireGuard et Tailscale vers les sortants Direct, WireGuard et Tailscale. L’action `reject` peut aussi répondre aux requêtes d’écho ICMP.

**10**:

De nouveaux critères portant sur les adresses IP des interfaces sont disponibles dans les règles de routage, les règles DNS et les ensembles de règles.

**11**:

Ce critère correspond aux routes privilégiées des sortants. Pour Tailscale, il s’agit des domaines MagicDNS et des adresses IP autorisées des pairs. Pour WireGuard, il s’agit des adresses IP autorisées des pairs.

**12**:

Le serveur DNS `local` utilise désormais la résolution native de la plateforme, avec `getaddrinfo`/libresolv sur les plateformes Apple et l’interface D-Bus de systemd-resolved sous Linux. La nouvelle option `prefer_go` permet de désactiver ce comportement.

Voir [DNS local](/configuration/dns/server/local/).

**13**:

Le délai initial par défaut du mécanisme de maintien des connexions TCP est ramené de 10 à 5 minutes.

Voir [Champs de connexion](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Prise en charge de l’option de socket Linux `IP_BIND_ADDRESS_NO_PORT` en cas de liaison explicite à une adresse source.

Cela permet de réutiliser le même port source pour plusieurs connexions et d’augmenter le nombre de connexions simultanées que le proxy peut gérer.

Voir [Champs de connexion](/configuration/shared/dial/#bind_address_no_port).

**15**:

Le point de terminaison Tailscale peut désormais créer une interface TUN système pour traiter directement le trafic. Les nouvelles options `relay_server_port` et `relay_server_static_endpoints` concernent les connexions de relais entrantes. La nouvelle option `advertise_tags` permet d’annoncer les étiquettes de contrôle d’accès.

Voir [Point de terminaison Tailscale](/configuration/endpoint/tailscale/).

**16**:

Le service CCM (Claude Code Multiplexer) vous permet d’accéder à distance à votre abonnement Claude Code local à l’aide de jetons personnalisés. Les clients distants n’ont donc pas besoin de s’authentifier via OAuth.

Voir [CCM](/configuration/service/ccm).

**17**:

Voir [OCM](/configuration/service/ocm).

**18**:

Pour faciliter la maintenance, la compilation de sing-box 1.13.0 requiert Go 1.24 ou une version ultérieure.

**19**:

Pour des raisons de maintenance, sing-box 1.13.0 sera la dernière version à prendre en charge Android 5.0, uniquement dans une version distincte pour les anciens appareils (suffixe `-legacy-android-5`).

Les binaires autonomes nécessitent désormais au minimum Android 6.0, car Termux exige Android 7.0 ou version ultérieure.

**20**:

Cette mise à jour rétablit l’extension de remplissage manquante dans les empreintes de Chrome 120 et versions ultérieures.

La documentation comporte également un avertissement sur les vulnérabilités d’uTLS liées à la reconnaissance des empreintes. Les limites fondamentales de son architecture nous conduisent à déconseiller uTLS pour contourner la censure. Utilisez NaiveProxy pour résister à l’identification par empreinte TLS.

#### 1.12.23

* Corrections de bogues et améliorations

#### 1.13.0-rc.5

* Prise en charge de `mipsle`, `mips64le`, `riscv64` et `loong64` par le sortant NaiveProxy

#### 1.12.22

* Corrections de bogues et améliorations

#### 1.13.0-rc.3

* Corrections de bogues et améliorations

#### 1.12.21

* Corrections de bogues et améliorations

#### 1.13.0-rc.2

* Corrections de bogues et améliorations

#### 1.12.20

* Corrections de bogues et améliorations

#### 1.13.0-rc.1

* Corrections de bogues et améliorations

#### 1.12.19

* Corrections de bogues et améliorations

#### 1.13.0-beta.8

* Ajout d’une règle de routage de repli pour `auto_redirect` **1**
* Corrections de bogues et améliorations

**1**:

Ajout d’une règle de repli iproute2 vérifiée après les règles par défaut du système (32766 : main, 32767 : default). Elle dirige le trafic vers la table de sing-box lorsqu’aucune route n’est trouvée dans les tables du système.

Vous pouvez personnaliser l’index de la règle avec `auto_redirect_iproute2_fallback_rule_index` (32768 par défaut).

#### 1.12.18

* Ajout d’une règle de routage de repli pour `auto_redirect` **1**
* Corrections de bogues et améliorations

**1**:

Ajout d’une règle de repli iproute2 vérifiée après les règles par défaut du système (32766 : main, 32767 : default). Elle dirige le trafic vers la table de sing-box lorsqu’aucune route n’est trouvée dans les tables du système.

Vous pouvez personnaliser l’index de la règle avec `auto_redirect_iproute2_fallback_rule_index` (32768 par défaut).

#### 1.13.0-beta.6

* Mise à jour d’uTLS à la version v1.8.2 **1**
* Corrections de bogues et améliorations

**1**:

Cette mise à jour rétablit l’extension de remplissage manquante dans les empreintes de Chrome 120 et versions ultérieures.

La documentation comporte également un avertissement sur les vulnérabilités d’uTLS liées à la reconnaissance des empreintes. Les limites fondamentales de son architecture nous conduisent à déconseiller uTLS pour contourner la censure. Utilisez NaiveProxy pour résister à l’identification par empreinte TLS.

#### 1.12.17

* Mise à jour d’uTLS à la version v1.8.2 **1**
* Corrections de bogues et améliorations

**1**:

Cette mise à jour rétablit l’extension de remplissage manquante dans les empreintes de Chrome 120 et versions ultérieures.

La documentation comporte également un avertissement sur les vulnérabilités d’uTLS liées à la reconnaissance des empreintes. Les limites fondamentales de son architecture nous conduisent à déconseiller uTLS pour contourner la censure. Utilisez NaiveProxy pour résister à l’identification par empreinte TLS.

#### 1.13.0-beta.5

* Corrections de bogues et améliorations

#### 1.12.16

* Corrections de bogues et améliorations

#### 1.13.0-beta.4

* Prise en charge du partage de configurations via [QRS](https://github.com/qifi-dev/qrs) sur Android et les plateformes Apple
* Ajout d’une protection contre la détection du RPV via Xposed sur Android
* Mise à jour de quic-go à la version v0.59.0
* Corrections de bogues et améliorations

#### 1.13.0-beta.2

* Ajout de l’option `bind_address_no_port` aux champs de connexion **1**
* Corrections de bogues et améliorations

**1**:

Prise en charge de l’option de socket Linux `IP_BIND_ADDRESS_NO_PORT` en cas de liaison explicite à une adresse source.

Cela permet de réutiliser le même port source pour plusieurs connexions et d’augmenter le nombre de connexions simultanées que le proxy peut gérer.

Voir [Champs de connexion](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Prise en charge des interfaces système par le point de terminaison Tailscale **1**
* Corrections de bogues et améliorations

**1**:

Le point de terminaison Tailscale peut désormais créer une interface TUN système pour traiter directement le trafic.

Voir [Point de terminaison Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Corrections de bogues et améliorations

#### 1.13.0-alpha.36

* Retour à la version v0.57.1 de quic-go
* Corrections de bogues et améliorations

#### 1.13.0-alpha.35

* Prise en charge de la pré-correspondance pour `auto_redirect` **1**
* Corrections de bogues et améliorations

**1**:

Le champ `auto_redirect` permet désormais à certaines connexions de contourner sing-box en fonction des règles de routage.

La nouvelle action de règle `bypass` permet d’utiliser cette fonctionnalité. Si la règle correspond lors de la pré-correspondance, la connexion s’établit directement, sans passer par sing-box.

Cette fonctionnalité nécessite Linux avec `auto_redirect` activé.

Voir [Pré-correspondance](/configuration/shared/pre-match/) et [Action de règle](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Ajout d’une option pour utiliser le magasin de certificats racines de Chrome **1**
* Ajout d’options pour les fournisseurs de défis ACME DNS-01 **2**
* Prise en charge de l’état du Wi-Fi sous Linux et Windows **3**
* Mise à jour de naiveproxy à la version 143.0.7499.109
* Mise à jour de quic-go à la version v0.58.0
* Mise à jour de tailscale à la version v1.92.4
* Fin de la prise en charge de go1.23 **4**
* Fin de la prise en charge d’Android 5.0 **5**

**1**:

Ajout de `chrome` aux options de magasin de certificats, aux côtés de `mozilla`. Les deux magasins excluent les certificats des autorités de certification établies en Chine.

Voir [Certificat](/configuration/certificate/#store).

**2**:

Voir [Défi DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box peut désormais surveiller l’état du Wi-Fi sous Linux et Windows pour appliquer des règles de routage fondées sur `wifi_ssid` et `wifi_bssid`.

Voir [État du Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Pour faciliter la maintenance, la compilation de sing-box 1.13.0 requiert Go 1.24 ou une version ultérieure.

**5**:

Pour des raisons de maintenance, sing-box 1.13.0 sera la dernière version à prendre en charge Android 5.0, uniquement dans une version distincte pour les anciens appareils (suffixe `-legacy-android-5`).

Les binaires autonomes nécessitent désormais au minimum Android 6.0, car Termux exige Android 7.0 ou version ultérieure.

#### 1.12.14

* Corrections de bogues et améliorations

#### 1.13.0-alpha.33

* Corrections de bogues et améliorations

#### 1.13.0-alpha.32

* Suppression de l’option `certificate_public_key_sha256` du sortant NaiveProxy **1**
* Corrections de bogues et améliorations

**1**:

Les certificats autosignés modifient considérablement le comportement du trafic, ce qui va à l’encontre de l’objectif de NaiveProxy de résister à l’analyse du trafic. Pour cette raison et compte tenu des coûts de maintenance, il n’y a plus lieu de prendre en charge `certificate_public_key_sha256`, conçu pour simplifier l’utilisation des certificats autosignés.

#### 1.13.0-alpha.31

* Prise en charge de QUIC par le sortant NaiveProxy **1**
* Ajout d’une option de régulation de la congestion QUIC pour NaiveProxy **2**
* Corrections de bogues et améliorations

**1**:

Le sortant NaiveProxy prend désormais en charge QUIC.

Voir [Sortant NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

L’entrant et le sortant NaiveProxy permettent désormais de configurer l’algorithme de régulation de la congestion QUIC, notamment BBR et BBRv2.

Voir [Entrant NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) et [Sortant NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Prise en charge d’ECH par le sortant NaiveProxy **1**
* Ajout de l’option `tls.ech.query_server_name` **2**
* Correction du sortant NaiveProxy sous Windows **3**
* Ajout du service OpenAI Codex Multiplexer **4**
* Corrections de bogues et améliorations

**1**:

Voir [Sortant NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Voir [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Chaque version pour Windows inclut désormais `libcronet.dll`. Assurez-vous que ce fichier se trouve dans le même dossier que `sing-box.exe` ou dans l’un des dossiers indiqués dans `PATH`.

**4**:

Voir [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Prise en charge du transport d’UDP sur TCP par le sortant NaiveProxy **1**
* Corrections de bogues et améliorations

**1**:

Voir [Sortant NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Ajout du sortant NaiveProxy **1**
* Ajout des options `disable_tcp_keep_alive`, `tcp_keep_alive` et `tcp_keep_alive_interval` aux champs de connexion **2**
* Réduction de 10 à 5 minutes du délai initial par défaut du mécanisme de maintien des connexions TCP
* Mise à jour de quic-go à la version v0.57.1
* Corrections de bogues et améliorations

**1**:

Cette fonctionnalité est offerte seulement sur les plateformes Apple, Android, Windows et certaines architectures Linux.

Voir [Sortant NaiveProxy](/configuration/outbound/naive/).

**2**:

Voir [Champs de connexion](/configuration/shared/dial/#tcp_keep_alive).

* __Malheureusement, pour des raisons non techniques, nous ne pouvons pas faire notarier la version autonome du client macOS pour le moment. Les extensions système devant être signées pour fonctionner, nous avons dû suspendre temporairement sa publication.__

__Nous prévoyons régler le problème de publication dans l’App Store et lancer un nouveau client de bureau autonome. Entre-temps, seuls les clients distribués par TestFlight seront offerts, à moins que vous ne fassiez partie de l’Apple Developer Program et compiliez le client à partir du code source.__

#### 1.12.13

* Correction de l’entrant Naive
* Corrections de bogues et améliorations

__Malheureusement, pour des raisons non techniques, nous ne pouvons pas faire notarier la version autonome du client macOS pour le moment. Les extensions système devant être signées pour fonctionner, nous avons dû suspendre temporairement sa publication.__

__Nous prévoyons régler le problème de publication dans l’App Store et lancer un nouveau client de bureau autonome. Entre-temps, seuls les clients distribués par TestFlight seront offerts, à moins que vous ne fassiez partie de l’Apple Developer Program et compiliez le client à partir du code source.__

#### 1.12.12

* Corrections de bogues et améliorations

#### 1.13.0-alpha.26

* Mise à jour de quic-go à la version v0.55.0
* Correction d’une fuite de mémoire dans Hysteria2
* Corrections de bogues et améliorations

#### 1.12.11

* Corrections de bogues et améliorations

#### 1.13.0-alpha.24

* Ajout du service Claude Code Multiplexer **1**
* Corrections de bogues et améliorations

**1**:

Le service CCM (Claude Code Multiplexer) vous permet d’accéder à distance à votre abonnement Claude Code local à l’aide de jetons personnalisés. Les clients distants n’ont donc pas besoin de s’authentifier via OAuth.

Voir [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Résolution de problèmes de compatibilité avec MPTCP **1**
* Corrections de bogues et améliorations

**1**:

Pour résoudre des problèmes de compatibilité, `auto_redirect` rejette désormais les connexions MPTCP par défaut. La nouvelle option `exclude_mptcp` permet de les laisser contourner sing-box.

Voir [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Mise à jour d’uTLS à la version v1.8.1 **1**
* Corrections de bogues et améliorations

**1**:

Cette mise à jour corrige un problème critique qui pouvait rendre détectables les empreintes simulées de Chrome. Voir <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Mise à jour d’uTLS à la version v1.8.1 **1**
* Corrections de bogues et améliorations

**1**:

Cette mise à jour corrige un problème critique qui pouvait rendre détectables les empreintes simulées de Chrome. Voir <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Rétablissement de la prise en charge de mTLS dans les options du client **1**
* Corrections de bogues et améliorations

Voir [TLS](/configuration/shared/tls/).

#### 1.12.9

* Corrections de bogues et améliorations

#### 1.13.0-alpha.16

* Ajout aux options TLS des préférences de courbes, de l’épinglage de l’empreinte SHA-256 de la clé publique et de mTLS **1**
* Corrections de bogues et améliorations

Voir [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Mise à jour de quic-go à la version v0.54.0
* Mise à jour de gVisor à la version v20250811
* Mise à jour de Tailscale à la version v1.86.5
* Corrections de bogues et améliorations

#### 1.12.8

* Corrections de bogues et améliorations

#### 1.13.0-alpha.11

* Corrections de bogues et améliorations

#### 1.12.5

* Corrections de bogues et améliorations

#### 1.13.0-alpha.10

* Amélioration de la prise en charge de kTLS **1**
* Corrections de bogues et améliorations

**1**:

kTLS est désormais compatible avec les implémentations TLS personnalisées autres qu’uTLS.

#### 1.12.4

* Corrections de bogues et améliorations

#### 1.12.3

* Corrections de bogues et améliorations

#### 1.12.2

* Corrections de bogues et améliorations

#### 1.12.1

* Corrections de bogues et améliorations

#### 1.12.0

* Refonte des serveurs DNS **1**
* Ajout d’options de résolution des noms de domaine**2**
* Prise en charge de la fragmentation TLS et de la fragmentation des enregistrements TLS dans les options de routage et les options TLS des sortants **3**
* Ajout d’options de certificat **4**
* Ajout du point de terminaison et du serveur DNS Tailscale **5**
* Fin de la prise en charge de go1.22 **6**
* Ajout du protocole AnyTLS **7**
* Migration vers l’implémentation d’ECH de la bibliothèque standard **8**
* Ajout de la détection du protocole NTP **9**
* Prise en charge des caractères génériques dans le SNI pour l’entrant ShadowTLS **10**
* Amélioration de `auto_redirect` **11**
* Ajout d’options de contrôle pour les sockets d’écoute **12**
* Ajout du service DERP **13**
* Ajout du service et du serveur DNS Resolved **14**
* Ajout du service d’API SSM **15**
* Prise en charge des adresses de bouclage pour TUN **16**
* Amélioration des performances de TUN sur les plateformes Apple **17**
* Mise à jour de quic-go à la version v0.52.0
* Mise à jour de gVisor à la version 20250319.0
* Point sur la disponibilité des clients graphiques dans les boutiques d’applications **18**

**1**:

La refonte des serveurs DNS améliore leurs performances et leur évolutivité.

Voir [Serveur DNS](/configuration/dns/server/).

Pour la migration, voir [Migrer vers les nouveaux formats de serveur DNS](/migration/#migrer-vers-les-nouveaux-formats-de-serveur-dns-migrate-to-new-dns-server-formats).

La prise en charge des anciens formats sera supprimée dans sing-box 1.14.0.

**2**:

Les anciennes règles DNS `outbound` sont obsolètes. Vous pouvez les remplacer par la nouvelle option `domain_resolver`.

Voir [Champs de connexion](/configuration/shared/dial/#domain_resolver) et [Routage](/configuration/route/#default_domain_resolver).

Pour la migration, voir [Migrer les critères de règle DNS portant sur les sortants vers le résolveur de domaine](/migration/#migrer-les-éléments-de-règle-dns-outbound-vers-le-résolveur-de-domaine-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Voir [Action de routage](/configuration/route/rule_action/#tls_fragment) et [TLS](/configuration/shared/tls/).

**4**:

Les nouvelles options de certificat permettent de gérer la liste par défaut des certificats d’autorités de certification X.509 de confiance.

Pour la liste des certificats du système, nous avons corrigé un problème qui empêchait Go de lire correctement les certificats de confiance d’Android.

Vous pouvez aussi utiliser la liste des certificats inclus par Mozilla ou ajouter vous-même des certificats de confiance.

Voir [Certificat](/configuration/certificate/).

**5**:

Voir [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Pour faciliter la maintenance, la compilation de sing-box 1.12.0 requiert Go 1.23 ou une version ultérieure.

Pour assurer la compatibilité avec Windows 7, nous continuons de compiler les binaires pour les systèmes plus anciens avec Go 1.23 et les correctifs de [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Le nouveau protocole AnyTLS affirme pouvoir atténuer les caractéristiques distinctives du trafic des proxys TLS et propose une nouvelle méthode de multiplexage.

Voir [Entrant AnyTLS](/configuration/inbound/anytls/) et [Sortant AnyTLS](/configuration/outbound/anytls/).

**8**:

Voir [TLS](/configuration/shared/tls).

L’étiquette de compilation `with_ech` n’est plus nécessaire et a été supprimée.

**9**:

Voir [Détection des protocoles](/configuration/route/sniff/).

**10**:

Voir [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Le champ `auto_redirect` résout désormais les problèmes de compatibilité entre TUN et les réseaux en pont de Docker. Voir [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Vous pouvez maintenant définir `bind_interface`, `routing_mark` et `reuse_addr` dans les champs d’écoute.

Voir [Champs d’écoute](/configuration/shared/listen/).

**13**:

Le service DERP est un serveur DERP Tailscale similaire à [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Voir [Service DERP](/configuration/service/derp/).

**14**:

Le service Resolved simule le service D-Bus de systemd-resolved pour recevoir les paramètres DNS d’autres programmes (comme NetworkManager) et assurer la résolution DNS.

Voir [Service Resolved](/configuration/service/resolved/) et [Serveur DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Le service d’API SSM est un serveur d’API REST qui permet de gérer les serveurs Shadowsocks.

Voir [Service d’API SSM](/configuration/service/ssm-api/).

**16**:

TUN implémente désormais StosVPN de SideStore.

Voir [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Nous avons considérablement amélioré les performances de l’entrant TUN sur les plateformes Apple, en particulier avec la pile gVisor.

Les mesures suivantes ont été réalisées avec [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) sur un MacBook Pro équipé d’une puce M4.

| Version | Pile | MTU | Téléversement | Téléchargement |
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

Nous avons toujours de la difficulté à mettre à jour les applications sing-box dans l’App Store et le Play Store. Nous considérons qu’il sera impossible de les récupérer tant que nous ne les aurons pas réécrites et soumises de nouveau. Après cette version, nous ne publierons cet avis de nouveau que si nous avons d’autres renseignements à communiquer.

### 1.11.15

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.32

* Amélioration des performances de TUN sur les plateformes Apple **1**
* Corrections de bogues et améliorations

**1**:

Nous avons considérablement amélioré les performances de l’entrant TUN sur les plateformes Apple, en particulier avec la pile gVisor.

### 1.11.14

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.24

* Possibilité d’activer simultanément `tls_fragment` et `tls_record_fragment` **1**
* Ajout des options de fragmentation à la configuration du client TLS **2**
* Corrections de bogues et améliorations

**1**:

Cette option est réservée au débogage. Nous recommandons de la désactiver si la fragmentation des enregistrements fonctionne.

Voir [Action de routage](/configuration/route/rule_action/#tls_fragment).

**2**:

Voir [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Prise en charge des adresses de bouclage pour TUN **1**
* Prise en charge du cache pour ssm-api **2**
* Corrections de bogues et améliorations

**1**:

TUN implémente désormais StosVPN de SideStore.

Voir [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Voir [Service d’API SSM](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Ajout de l’option manquante `home` au service DERP **1**
* Corrections de bogues et améliorations

**1**:

Vous pouvez maintenant choisir le contenu de la page d’accueil de DERP, comme avec l’option `-home` de derper.

Voir [DERP](/configuration/service/derp/#home).

### 1.11.13

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.17

* Mise à jour de quic-go à la version v0.52.0
* Corrections de bogues et améliorations

#### 1.12.0-beta.15

* Ajout du service DERP **1**
* Ajout du service et du serveur DNS Resolved **2**
* Ajout du service d’API SSM **3**
* Corrections de bogues et améliorations

**1**:

Le service DERP est un serveur DERP Tailscale similaire à [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Voir [Service DERP](/configuration/service/derp/).

**2**:

Le service Resolved simule le service D-Bus de systemd-resolved pour recevoir les paramètres DNS d’autres programmes (comme NetworkManager) et assurer la résolution DNS.

Voir [Service Resolved](/configuration/service/resolved/) et [Serveur DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Le service d’API SSM est un serveur d’API REST qui permet de gérer les serveurs Shadowsocks.

Voir [Service d’API SSM](/configuration/service/ssm-api/).

### 1.11.11

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.13

* Ajout d’options de routage pour la fragmentation des enregistrements TLS **1**
* Ajout de l’option manquante `accept_routes` pour Tailscale **2**
* Corrections de bogues et améliorations

**1**:

Voir [Action de routage](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Voir [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Ajout d’options de contrôle pour les sockets d’écoute **1**
* Corrections de bogues et améliorations

**1**:

Vous pouvez maintenant définir `bind_interface`, `routing_mark` et `reuse_addr` dans les champs d’écoute.

Voir [Champs d’écoute](/configuration/shared/listen/).

### 1.11.10

* Retrait du sortant `block` de la liste des fonctionnalités obsolètes **1**
* Corrections de bogues et améliorations

**1**:

Le sortant `block` n’a pas encore de substitut dans les sélecteurs. Nous avons donc retiré le sortant `block` de la liste des fonctionnalités obsolètes en attendant une solution de remplacement.

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.9

* Mise à jour de quic-go à la version v0.51.0
* Corrections de bogues et améliorations

### 1.11.9

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.5

* Corrections de bogues et améliorations

### 1.11.8

* Amélioration de `auto_redirect` **1**
* Corrections de bogues et améliorations

**1**:

Le champ `auto_redirect` résout désormais les problèmes de compatibilité entre TUN et les réseaux en pont de Docker. Voir [TUN](/configuration/inbound/tun/#auto_redirect).

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.3

* Corrections de bogues et améliorations

### 1.11.7

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-beta.1

* Corrections de bogues et améliorations

**1**:

Le champ `auto_redirect` résout désormais les problèmes de compatibilité entre TUN et les réseaux en pont de Docker. Voir [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-alpha.19

* Mise à jour de gVisor à la version 20250319.0
* Corrections de bogues et améliorations

#### 1.12.0-alpha.18

* Prise en charge des caractères génériques dans le SNI pour l’entrant ShadowTLS **1**
* Corrections de bogues et améliorations

**1**:

Voir [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Ajout de la détection du protocole NTP **1**
* Corrections de bogues et améliorations

**1**:

Voir [Détection des protocoles](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Modification du comportement de `domain_resolver` **1**
* Corrections de bogues et améliorations

**1**:

Lorsque vous configurez un seul serveur DNS, vous pouvez maintenant omettre `route.default_domain_resolver` ou `outbound.domain_resolver`.

Voir [Champs de connexion](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Corrections de bogues et améliorations

_Nous ne pouvons pas mettre à jour les applications sing-box dans l’App Store pour le moment, car la personne qui les a évaluées a conclu à tort que nous avions enfreint les règles. Ce problème ne touche pas les personnes qui utilisent TestFlight._

#### 1.12.0-alpha.13

* Conversion du serveur DNS `predefined` en action de règle DNS **1**
* Corrections de bogues et améliorations

**1**:

Voir [Action de règle DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Corrections de bogues et améliorations

#### 1.12.0-alpha.11

* Corrections de bogues et améliorations

#### 1.12.0-alpha.10

* Ajout du protocole AnyTLS **1**
* Amélioration de l’action de routage `resolve` **2**
* Migration vers l’implémentation d’ECH de la bibliothèque standard **3**
* Corrections de bogues et améliorations

**1**:

Le nouveau protocole AnyTLS affirme pouvoir atténuer les caractéristiques distinctives du trafic des proxys TLS et propose une nouvelle méthode de multiplexage.

Voir [Entrant AnyTLS](/configuration/inbound/anytls/) et [Sortant AnyTLS](/configuration/outbound/anytls/).

**2**:

L’action de routage `resolve` accepte désormais `disable_cache` et d’autres options, comme les actions de routage DNS. Voir [Action de routage](/configuration/route/rule_action).

**3**:

Voir [TLS](/configuration/shared/tls).

L’étiquette de compilation `with_ech` n’est plus nécessaire et a été supprimée.

#### 1.12.0-alpha.7

* Ajout du serveur DNS Tailscale **1**
* Corrections de bogues et améliorations

**1**:

Voir [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Ajout du point de terminaison Tailscale **1**
* Fin de la prise en charge de go1.22 **2**
* Corrections de bogues et améliorations

**1**:

Voir [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Pour faciliter la maintenance, la compilation de sing-box 1.12.0 requiert Go 1.23 ou une version ultérieure.

Pour assurer la compatibilité avec Windows 7, nous continuons de compiler les binaires pour les systèmes plus anciens avec Go 1.23 et les correctifs de [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Corrections de bogues et améliorations

_Cette version remplace 1.11.2, car une erreur dans le processus d’intégration continue a entraîné la publication de binaires incorrects._

#### 1.12.0-alpha.5

* Corrections de bogues et améliorations

### 1.11.1

* Corrections de bogues et améliorations

#### 1.12.0-alpha.2

* Mise à jour de quic-go à la version v0.49.0
* Corrections de bogues et améliorations

#### 1.12.0-alpha.1

* Refonte des serveurs DNS **1**
* Ajout d’options de résolution des noms de domaine**2**
* Ajout d’options de routage pour la fragmentation TLS **3**
* Ajout d’options de certificat **4**

**1**:

La refonte des serveurs DNS améliore leurs performances et leur évolutivité.

Voir [Serveur DNS](/configuration/dns/server/).

Pour la migration, voir [Migrer vers les nouveaux formats de serveur DNS](/migration/#migrer-vers-les-nouveaux-formats-de-serveur-dns-migrate-to-new-dns-server-formats).

La prise en charge des anciens formats sera supprimée dans sing-box 1.14.0.

**2**:

Les anciennes règles DNS `outbound` sont obsolètes. Vous pouvez les remplacer par la nouvelle option `domain_resolver`.

Voir [Champs de connexion](/configuration/shared/dial/#domain_resolver) et [Routage](/configuration/route/#default_domain_resolver).

Pour la migration, voir [Migrer les critères de règle DNS portant sur les sortants vers le résolveur de domaine](/migration/#migrer-les-éléments-de-règle-dns-outbound-vers-le-résolveur-de-domaine-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Les nouvelles options de routage pour la fragmentation TLS permettent de fragmenter les messages de négociation TLS pour contourner les pare-feu.

Cette fonctionnalité vise à contourner les pare-feu simples qui reposent sur **la comparaison des paquets en clair**. Elle ne doit pas servir à contourner de véritables dispositifs de censure.

Comme elle n’a pas été conçue pour les performances, réservez-la aux noms de serveur dont le blocage est avéré, sans l’appliquer à toutes les connexions.

Voir [Action de routage](/configuration/route/rule_action/#tls_fragment).

**4**:

Les nouvelles options de certificat permettent de gérer la liste par défaut des certificats d’autorités de certification X.509 de confiance.

Pour la liste des certificats du système, nous avons corrigé un problème qui empêchait Go de lire correctement les certificats de confiance d’Android.

Vous pouvez aussi utiliser la liste des certificats inclus par Mozilla ou ajouter vous-même des certificats de confiance.

Voir [Certificat](/configuration/certificate/).

### 1.11.0

Principaux changements depuis la version 1.10

* Présentation des actions de règle **1**
* Amélioration de la compatibilité de TUN **3**
* Intégration des options de routage aux actions de routage **4**
* Ajout des critères de règle `network_type`, `network_is_expensive` et `network_is_constrainted` **5**
* Ajout de la connexion via plusieurs réseaux **6**
* Ajout de l’option DNS `cache_capacity` **7**
* Ajout des options de routage `override_address` et `override_port` **8**
* Transformation du sortant WireGuard en point de terminaison **9**
* Prise en charge de GSO pour UDP dans WireGuard
* Activation adaptative de GSO **10**
* Ajout d’une option de routage pour le délai d’attente UDP **11**
* Ajout d’options de camouflage pour Hysteria2 **12**
* Ajout de la commande `rule-set merge`
* Prise en charge du saut de port pour Hysteria2 **13**
* Modification du comportement de `ignore_client_bandwidth` dans Hysteria2 **14**

**1**:

Les nouvelles actions de règle remplacent les anciens champs des entrants et les champs des sortants spéciaux. Elles peuvent servir à la pré-correspondance **2**.

Voir [Règle](/configuration/route/rule/), [Action de règle](/configuration/route/rule_action/), [Règle DNS](/configuration/dns/rule/) et [Action de règle DNS](/configuration/dns/rule_action/).

Pour la migration, voir [Migrer les anciens sortants spéciaux vers les actions de règle](/migration/#migrer-les-anciens-sortants-spéciaux-vers-les-actions-de-règle-migrate-legacy-special-outbounds-to-rule-actions), [Migrer les anciens champs d’entrant vers les actions de règle](/migration/#migrer-les-anciens-champs-dentrant-vers-les-actions-de-règle-migrate-legacy-inbound-fields-to-rule-actions) et [Migrer les anciennes options de routage DNS vers les actions de règle](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Le principe est similaire à celui de la pré-correspondance de Surge.

Pour améliorer la compatibilité de TUN, les nouvelles actions de règle permettent de refuser les connexions avant leur établissement en renvoyant un segment TCP RST pour les connexions TCP ou un message ICMP « Port inaccessible » pour les paquets UDP.

Voir [Action de règle](/configuration/route/rule_action/).

**3**:

Avec la pile TUN `gvisor`, si la connexion sortante échoue, sing-box renvoie un segment TCP RST sans avoir à établir la connexion entrante, même si les règles de routage ont autorisé la requête.

**4**:

Les options de routage des actions de routage DNS ne sont plus considérées comme obsolètes. Voir [Action de routage DNS](/configuration/dns/rule_action/).

Vous pouvez aussi configurer `udp_disable_domain_unmapping` et `udp_connect` dans l’action de routage. Voir [Action de routage](/configuration/route/rule_action/).

**5**:

Dans les clients graphiques, de nouveaux critères de routage permettent de tenir compte du type de réseau (Wi-Fi, réseau cellulaire, etc.), du fait qu’il est considéré ou non comme coûteux et de l’activation du mode Faibles données.

Voir [Règle de routage](/configuration/route/rule/), [Règle de routage DNS](/configuration/dns/rule/) et [Règle headless](/configuration/rule-set/headless-rule/).

**6**:

Le principe est similaire à la stratégie de Surge.

Les nouvelles options permettent de se connecter via plusieurs interfaces réseau, de privilégier un type d’interface ou de l’utiliser exclusivement, et de définir un délai avant de passer aux autres interfaces.

Voir [Champs de connexion](/configuration/shared/dial/#network_strategy), [Action de règle](/configuration/route/rule_action/#network_strategy) et [Routage](/configuration/route/#default_network_strategy).

**7**:

Voir [DNS](/configuration/dns/#cache_capacity).

**8**:

Voir [Action de règle](/configuration/route/rule_action/#override_address) et [Migrer les champs de remplacement de destination vers les options de routage](/migration/#migrer-les-champs-de-remplacement-de-destination-vers-les-options-de-routage-migrate-destination-override-fields-to-route-options).

**9**:

Le nouveau point de terminaison WireGuard réunit les fonctions d’un entrant et d’un sortant. L’ancien sortant sera supprimé dans sing-box 1.13.0.

Voir [Point de terminaison](/configuration/endpoint/), [Point de terminaison WireGuard](/configuration/endpoint/wireguard/) et [Migrer les champs du sortant WireGuard vers les options de routage](/migration/#migrer-le-sortant-wireguard-vers-un-point-de-terminaison-migrate-wireguard-outbound-to-endpoint).

**10**:

Pour le sortant et le point de terminaison WireGuard, GSO s’active automatiquement lorsqu’il est disponible. Voir [Sortant WireGuard](/configuration/outbound/wireguard/#gso).

La prise en charge de GSO a été supprimée pour TUN. Voir [Fonctionnalités obsolètes](/deprecated/#option-gso-de-tun-gso-option-in-tun).

**11**:

Voir [Action de règle](/configuration/route/rule_action/#udp_timeout).

**12**:

Voir [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Voir [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Lorsque `up_mbps` et `down_mbps` sont définis, `ignore_client_bandwidth` a pour effet d’interdire aux clients d’utiliser la régulation de la congestion BBR.

### 1.10.7

* Corrections de bogues et améliorations

#### 1.11.0-beta.20

* Modification du comportement de `ignore_client_bandwidth` dans Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Lorsque `up_mbps` et `down_mbps` sont définis, `ignore_client_bandwidth` a pour effet d’interdire aux clients d’utiliser la régulation de la congestion BBR.

Voir [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Prise en charge du saut de port pour Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Voir [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Possibilité d’ajouter aux routes des ensembles d’adresses à inclure ou à exclure **1**
* Corrections de bogues et améliorations

**1**:

Lorsque `auto_redirect` est désactivé, `route[_exclude]_address_set` est ajouté directement aux routes de TUN (équivalent à `route[_exclude]_address`).

Cette fonctionnalité **ne fonctionne pas dans le client graphique Android**, car VpnService d’Android ne peut pas gérer un grand nombre de routes (DeadSystemException). Elle fonctionne correctement avec tous les clients en ligne de commande et sur les plateformes Apple.

Voir [route_address_set](/configuration/inbound/tun/#route_address_set) et [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Ajout de la commande `rule-set merge`
* Corrections de bogues et améliorations

#### 1.11.0-beta.3

* Ajout d’options de camouflage pour Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Voir [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Mise à jour de quic-go à la version v0.48.2
* Corrections de bogues et améliorations

#### 1.11.0-alpha.22

* Ajout d’une option de routage pour le délai d’attente UDP **1**
* Corrections de bogues et améliorations

**1**:

Voir [Action de règle](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Prise en charge de GSO pour UDP dans WireGuard
* Activation adaptative de GSO **1**

**1**:

Pour le sortant et le point de terminaison WireGuard, GSO s’active automatiquement lorsqu’il est disponible. Voir [Sortant WireGuard](/configuration/outbound/wireguard/#gso).

La prise en charge de GSO a été supprimée pour TUN. Voir [Fonctionnalités obsolètes](/deprecated/#option-gso-de-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Transformation du sortant WireGuard en point de terminaison **1**
* Corrections de bogues et améliorations

**1**:

Le nouveau point de terminaison WireGuard réunit les fonctions d’un entrant et d’un sortant. L’ancien sortant sera supprimé dans sing-box 1.13.0.

Voir [Point de terminaison](/configuration/endpoint/), [Point de terminaison WireGuard](/configuration/endpoint/wireguard/) et [Migrer les champs du sortant WireGuard vers les options de routage](/migration/#migrer-le-sortant-wireguard-vers-un-point-de-terminaison-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Ajout d’avis d’obsolescence
* Correction du relais des connexions WebSocket dans les entrants HTTP et mixed
* Corrections de bogues et améliorations

#### 1.11.0-alpha.18

* Corrections de bogues et améliorations

#### 1.11.0-alpha.16

* Ajout de l’option DNS `cache_capacity` **1**
* Ajout des options de routage `override_address` et `override_port` **2**
* Corrections de bogues et améliorations

**1**:

Voir [DNS](/configuration/dns/#cache_capacity).

**2**:

Voir [Action de règle](/configuration/route/rule_action/#override_address) et [Migrer les champs de remplacement de destination vers les options de routage](/migration/#migrer-les-champs-de-remplacement-de-destination-vers-les-options-de-routage-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Amélioration de la connexion via plusieurs réseaux **1**
* Corrections de bogues et améliorations

**1**:

De nouvelles options permettent de configurer plus finement la stratégie de réseau.

Voir [Champs de connexion](/configuration/shared/dial/#network_strategy), [Action de règle](/configuration/route/rule_action/#network_strategy) et [Routage](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Ajout de la connexion via plusieurs réseaux **1**
* Corrections de bogues et améliorations

**1**:

Le principe est similaire à la stratégie de Surge.

Les nouvelles options permettent de se connecter via plusieurs interfaces réseau, de privilégier un type d’interface ou de l’utiliser exclusivement, et de définir un délai avant de passer aux autres interfaces.

Voir [Champs de connexion](/configuration/shared/dial/#network_strategy), [Action de règle](/configuration/route/rule_action/#network_strategy) et [Routage](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Corrections de bogues et améliorations

#### 1.11.0-alpha.12

* Intégration des options de routage aux actions de routage **1**
* Ajout des critères de règle `network_type`, `network_is_expensive` et `network_is_constrainted` **2**
* Corrections de bogues et améliorations

**1**:

Les options de routage des actions de routage DNS ne sont plus considérées comme obsolètes. Voir [Action de routage DNS](/configuration/dns/rule_action/).

Vous pouvez aussi configurer `udp_disable_domain_unmapping` et `udp_connect` dans l’action de routage. Voir [Action de routage](/configuration/route/rule_action/).

**2**:

Dans les clients graphiques, de nouveaux critères de routage permettent de tenir compte du type de réseau (Wi-Fi, réseau cellulaire, etc.), du fait qu’il est considéré ou non comme coûteux et de l’activation du mode Faibles données.

Voir [Règle de routage](/configuration/route/rule/), [Règle de routage DNS](/configuration/dns/rule/) et [Règle headless](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Amélioration de la compatibilité de TUN **1**
* Corrections de bogues et améliorations

**1**:

Avec la pile TUN `gvisor`, si la connexion sortante échoue, sing-box renvoie un segment TCP RST sans avoir à établir la connexion entrante, même si les règles de routage ont autorisé la requête.

#### 1.11.0-alpha.7

* Présentation des actions de règle **1**

**1**:

Les nouvelles actions de règle remplacent les anciens champs des entrants et les champs des sortants spéciaux. Elles peuvent servir à la pré-correspondance **2**.

Voir [Règle](/configuration/route/rule/), [Action de règle](/configuration/route/rule_action/), [Règle DNS](/configuration/dns/rule/) et [Action de règle DNS](/configuration/dns/rule_action/).

Pour la migration, voir [Migrer les anciens sortants spéciaux vers les actions de règle](/migration/#migrer-les-anciens-sortants-spéciaux-vers-les-actions-de-règle-migrate-legacy-special-outbounds-to-rule-actions), [Migrer les anciens champs d’entrant vers les actions de règle](/migration/#migrer-les-anciens-champs-dentrant-vers-les-actions-de-règle-migrate-legacy-inbound-fields-to-rule-actions) et [Migrer les anciennes options de routage DNS vers les actions de règle](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Le principe est similaire à celui de la pré-correspondance de Surge.

Pour améliorer la compatibilité de TUN, les nouvelles actions de règle permettent de refuser les connexions avant leur établissement en renvoyant un segment TCP RST pour les connexions TCP ou un message ICMP « Port inaccessible » pour les paquets UDP.

Voir [Action de règle](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Mise à jour de quic-go à la version v0.48.1
* Correction de la configuration de la passerelle TUN
* Corrections de bogues et améliorations

#### 1.11.0-alpha.2

* Ajout d’avis lors de l’utilisation de fonctionnalités obsolètes
* Corrections de bogues et améliorations

#### 1.11.0-alpha.1

* Mise à jour de quic-go à la version v0.48.0
* Corrections de bogues et améliorations

### 1.10.1

* Corrections de bogues et améliorations

### 1.10.0

Principaux changements depuis la version 1.9

* Présentation de la redirection automatique **1**
* Prise en charge des filtres DNS AdGuard **2**
* Fusion des champs d’adresse de TUN **3**
* Ajout d’options de personnalisation pour `auto-route` et `auto-redirect` **4**
* Fin de la prise en charge de go1.18 et go1.19 **5**
* Prise en charge des virgules finales dans la configuration JSON
* Amélioration des détecteurs de protocoles **6**
* Ajout du nouveau type d’ensemble de règles `inline` **7**
* Ajout d’options de contrôle d’accès pour l’API Clash **8**
* Ajout du critère `rule_set_ip_cidr_accept_empty` aux règles DNS de filtrage d’adresse **9**
* Prise en charge du rechargement automatique des ensembles de règles locaux
* Révision de l’utilisation de fsnotify **10**
* Prise en charge des adresses IP par la commande `rule-set match`
* Ajout de la commande `rule-set decompile`
* Ajout du critère de règle `process_path_regex`
* Mise à jour d’uTLS à la version v1.6.7 **11**
* Optimisation de l’utilisation de la mémoire par les ensembles de règles **12**

**1**:

La nouvelle fonctionnalité de redirection automatique permet à TUN de configurer automatiquement la redirection des connexions pour améliorer les performances du proxy.

Lorsque la redirection automatique est activée, les nouvelles options d’ensembles d’adresses de routage permettent d’appliquer automatiquement au pare-feu les règles CIDR portant sur les adresses IP de destination d’un ensemble de règles donné.

Selon le réglage, les destinations indiquées ou toutes les autres contournent les routes de sing-box pour améliorer les performances, par exemple en préservant l’accélération matérielle du trafic direct sur le routeur.

Voir [TUN](/configuration/inbound/tun).

**2**:

Cette nouvelle fonctionnalité permet d’utiliser les listes de filtrage DNS d’AdGuard dans sing-box sans AdGuard Home.

Voir [Filtre DNS AdGuard](/configuration/rule-set/adguard/).

**3**:

Voir [Migration](/migration/#fusion-des-champs-dadresse-de-tun-tun-address-fields-are-merged).

**4**:

Voir [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) et [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Pour faciliter la maintenance, la compilation de sing-box 1.10.0 requiert Go 1.20 ou une version ultérieure.

**6**:

Ajout de la détection des protocoles BitTorrent, DTLS, RDP et SSH.

Le détecteur QUIC peut désormais extraire correctement le nom du serveur des requêtes de Chromium et identifier les clients QUIC courants, dont Chromium, Safari, Firefox et quic-go (y compris uquic imitant Chrome).

**7**:

Le nouveau type d’[ensemble de règles](/configuration/rule-set/) inline, qui devient également le type par défaut, permet d’écrire directement des règles headless sans créer de fichier d’ensemble de règles.

**8**:

Les nouvelles options de contrôle d’accès permettent d’autoriser les tableaux de bord Clash à accéder à l’API Clash sur votre réseau local. Vous pouvez aussi limiter manuellement l’accès à l’API aux seuls sites Web de votre choix.

Voir [API Clash](/configuration/experimental/clash-api/).

**9**:

Voir [Règle DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box utilise désormais fsnotify correctement et continue de surveiller le fichier cible même s’il est supprimé ou recréé par renommage (par exemple avec `mv`).

Ce changement concerne toutes les options de chemin compatibles avec le rechargement, notamment `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` et `rule_set.path`.

**11**:

Certaines anciennes empreintes de Chrome ont été supprimées. L’empreinte chrome est utilisée à leur place. Voir [utls](/configuration/shared/tls#utls).

**12**:

Voir [Format source](/configuration/rule-set/source-format/#version).

### 1.9.7

* Corrections de bogues et améliorations

#### 1.10.0-beta.11

* Mise à jour d’uTLS à la version v1.6.7 **1**

**1**:

Certaines anciennes empreintes de Chrome ont été supprimées. L’empreinte chrome est utilisée à leur place. Voir [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Ajout du critère de règle `process_path_regex`
* Corrections de bogues et améliorations

_Les versions autonomes de sing-box pour macOS (>=1.9.5/<1.10.0-beta.11) échouent désormais au démarrage sans afficher d’erreur. Pour les lancer, vous devez accorder manuellement l’autorisation **Accès complet au disque** à l’extension système. Ce problème est probablement lié à une modification de la politique de sécurité d’Apple. Nous afficherons un message à ce sujet dans les prochaines versions._

### 1.9.6

* Corrections de bogues et améliorations

### 1.9.5

* Mise à jour de quic-go à la version v0.47.0
* Rétablissement de la résolution des noms de domaine par le connecteur direct
* Signalement d’une erreur lors de la récupération d’un cache DNS vide
* Correction de la compilation avec go1.23
* Correction du détecteur de protocoles de flux
* Correction d’une redirection erronée dans clash-api
* Correction d’une fuite du canal d’événements WireGuard
* Correction de la perte des échéances de lecture sur les connexions mises en cache
* Correction de la sélection par défaut d’une interface déconnectée sous Windows
* Mise à jour des identifiants de lot des clients pour les plateformes Apple **1**

**1**:

Voir [Migration](/migration/#mise-à-jour-des-bundle-identifiers-des-clients-pour-plateformes-apple-bundle-identifier-updates-in-apple-platform-clients).

Nous travaillons toujours au retour de toutes les applications sing-box dans l’App Store. Le tout devrait être terminé d’ici une semaine. SFI est déjà offert dans l’App Store et les autres applications le sont dans TestFlight.

#### 1.10.0-beta.8

* Corrections de bogues et améliorations

_Grâce à l’aide d’un internaute, nous préparons le retour des applications sing-box dans l’App Store. Le tout devrait être terminé d’ici un mois. Les applications sont déjà offertes dans TestFlight._

#### 1.10.0-beta.7

* Mise à jour de quic-go à la version v0.47.0
* Corrections de bogues et améliorations

#### 1.10.0-beta.6

* Ajout de la détection du protocole RDP
* Corrections de bogues et améliorations

#### 1.10.0-beta.5

* Prise en charge de PNA pour l’[API Clash](/configuration/experimental/clash-api/)
* Corrections de bogues et améliorations

#### 1.10.0-beta.3

* Ajout de la détection du protocole SSH
* Corrections de bogues et améliorations

#### 1.10.0-beta.2

* Compilation avec go1.23
* Corrections de bogues et améliorations

### 1.9.4

* Mise à jour de quic-go à la version v0.46.0
* Mise à jour de la régulation de la congestion BBR de Hysteria2
* Filtrage des paramètres ipv4hint et ipv6hint des enregistrements HTTPS selon la stratégie de domaine
* Correction d’un arrêt inattendu sous Android pendant l’utilisation de règles de processus
* Correction de l’acceptation erronée, par les règles de filtrage d’adresse, de requêtes DNS ne portant pas sur une adresse IP
* Correction du serveur UDP des entrants Shadowsocks AEAD multi-utilisateurs
* Correction des protocoles proposés par défaut lors de la négociation du transport QUIC de V2Ray
* Correction de la borne supérieure par défaut des options de plage de ports
* Correction de la réinitialisation des transports V2Ray
* Correction d’une erreur irrécupérable due à la génération de clés en double pour `domain_suffix` dans les ensembles de règles
* Correction d’une fuite de connexions UDP lors de la détection des protocoles
* Corrections de bogues et améliorations

_En raison de problèmes liés à notre compte de développeur Apple, vous ne pouvez pas télécharger ni mettre à jour les applications sing-box pour les plateformes Apple pour le moment. Si votre entreprise ou votre organisme souhaite nous aider à revenir dans l’App Store, veuillez [communiquer avec nous](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Mise à jour de quic-go à la version v0.46.0
* Corrections de bogues et améliorations

#### 1.10.0-alpha.25

* Prise en charge des filtres DNS AdGuard **1**

**1**:

Cette nouvelle fonctionnalité permet d’utiliser les listes de filtrage DNS d’AdGuard dans sing-box sans AdGuard Home.

Voir [Filtre DNS AdGuard](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Prise en charge de Chromium par le détecteur QUIC
* Ajout de l’identification du type de client au détecteur QUIC **1**
* Corrections de bogues et améliorations

**1**:

Le détecteur QUIC peut désormais extraire correctement le nom du serveur des requêtes de Chromium et identifier les clients QUIC courants, dont Chromium, Safari, Firefox et quic-go (y compris uquic imitant Chrome).

Voir [Détection des protocoles](/configuration/route/sniff/) et [Règle de routage](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimisation de l’utilisation de la mémoire par les ensembles de règles **1**
* Corrections de bogues et améliorations

**1**:

Voir [Format source](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Ajout de la détection du protocole DTLS
* Corrections de bogues et améliorations

#### 1.10.0-alpha.19

* Ajout de la commande `rule-set decompile`
* Prise en charge des adresses IP par la commande `rule-set match`
* Corrections de bogues et améliorations

#### 1.10.0-alpha.18

* Ajout du nouveau type d’ensemble de règles `inline` **1**
* Prise en charge du rechargement automatique des ensembles de règles locaux
* Révision de l’utilisation de fsnotify **2**
* Corrections de bogues et améliorations

**1**:

Le nouveau type d’[ensemble de règles](/configuration/rule-set/) inline, qui devient également le type par défaut, permet d’écrire directement des règles headless sans créer de fichier d’ensemble de règles.

**2**:

sing-box utilise désormais fsnotify correctement et continue de surveiller le fichier cible même s’il est supprimé ou recréé par renommage (par exemple avec `mv`).

Ce changement concerne toutes les options de chemin compatibles avec le rechargement, notamment `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` et `rule_set.path`.

#### 1.10.0-alpha.17

* Quelques changements un peu chaotiques **1**
* Changement de nom des critères de règle `rule_set_ipcidr_match_source` **2**
* Ajout du critère `rule_set_ip_cidr_accept_empty` aux règles DNS de filtrage d’adresse **3**
* Mise à jour de quic-go à la version v0.45.1
* Corrections de bogues et améliorations

**1**:

Certaines fonctionnalités pourraient ne plus fonctionner. Veuillez nous signaler tout problème que vous rencontrez avec cette version.

**2**:

Les critères `rule_set_ipcidr_match_source` des règles de routage et des règles DNS s’appellent désormais `rule_set_ip_cidr_match_source`. L’ancien nom sera supprimé dans sing-box 1.11.0.

**3**:

Voir [Règle DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Ajout d’options de personnalisation pour `auto-route` et `auto-redirect` **1**
* Corrections de bogues et améliorations

**1**:

Voir [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) et [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Fusion des champs d’adresse de TUN **1**
* Prise en charge des ensembles d’adresses de routage pour la redirection automatique **2**

**1**:

Voir [Migration](/migration/#fusion-des-champs-dadresse-de-tun-tun-address-fields-are-merged).

**2**:

Cette nouvelle fonctionnalité permet d’appliquer automatiquement au pare-feu les règles CIDR portant sur les adresses IP de destination des ensembles de règles indiqués.

Selon le réglage, les destinations indiquées ou toutes les autres contournent les routes de sing-box pour améliorer les performances, par exemple en préservant l’accélération matérielle du trafic direct sur le routeur.

Voir [route_address_set](/configuration/inbound/tun/#route_address_set) et [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Correction de la configuration de la chaîne forward de nftables par la redirection automatique
* Corrections de bogues et améliorations

### 1.9.3

* Corrections de bogues et améliorations

#### 1.10.0-alpha.10

* Corrections de bogues et améliorations

### 1.9.2

* Corrections de bogues et améliorations

#### 1.10.0-alpha.8

* Fin de la prise en charge de go1.18 et go1.19 **1**
* Mise à jour de quic-go à la version v0.45.0
* Mise à jour de la régulation de la congestion BBR de Hysteria2
* Corrections de bogues et améliorations

**1**:

Pour faciliter la maintenance, la compilation de sing-box 1.10.0 requiert Go 1.20 ou une version ultérieure.

### 1.9.1

* Corrections de bogues et améliorations

#### 1.10.0-alpha.7

* Corrections de bogues et améliorations

#### 1.10.0-alpha.5

* Amélioration de la redirection automatique **1**

**1**:

Ajout de la prise en charge de nftables et de l’interception DNS.

Les entrants TUN avec `auto_route` et `auto_redirect` fonctionnent désormais comme prévu sur les routeurs **sans intervention manuelle**.

#### 1.10.0-alpha.4

* Correction de la redirection automatique **1**
* Amélioration du routage automatique sous Linux **2**

**1**:

Les entrants TUN avec `auto_route` et `auto_redirect` fonctionnent désormais comme prévu sur les routeurs.

**2**:

Les entrants TUN avec `auto_route` et `strict_route` fonctionnent désormais comme prévu sur les routeurs et les serveurs, mais vous devez mettre à jour les configurations utilisant [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Intégration de la redirection automatique à TUN **1**
* Corrections de bogues et améliorations

**1**:

Ajout de la prise en charge de Linux.

Voir [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Prise en charge des virgules finales dans la configuration JSON
* Ajout d’une redirection automatique simple pour Android **1**
* Ajout de la détection du protocole BitTorrent **2**

**1**:

Cette fonctionnalité permet d’utiliser l’entrant redirect dans le client Android de sing-box et configure automatiquement la redirection TCP sur IPv4 via su.

Cela soulagera peut-être certaines personnes souffrant de TOC qui pensent que redirect consomme nettement moins d’énergie que le proxy HTTP du système.

Voir [Redirect](/configuration/inbound/redirect/).

**2**:

Voir [Détection des protocoles](/configuration/route/sniff/).

### 1.9.0

* Corrections de bogues et améliorations

Principaux changements depuis la version 1.8

* Modification du comportement de `domain_suffix` **1**
* Modification du format de `process_path` sous Windows **2**
* Ajout de critères de filtrage d’adresse aux règles DNS **3**
* Prise en charge des options DNS `client-subnet` **4**
* Prise en charge de la mise en cache des réponses DNS rejetées **5**
* Ajout des options `bypass_domain` et `search_domain` pour le proxy HTTP du système **6**
* Ajout du critère manquant `rule_set_ipcidr_match_source` aux règles DNS **7**
* Gestion des événements d’alimentation sous Windows
* Désactivation systématique du cache du transport DNS fake-ip lorsque `dns.independent_cache` est désactivé
* Amélioration de la troncature des réponses DNS
* Mise à jour du protocole Hysteria
* Mise à jour de quic-go à la version v0.43.1
* Mise à jour de gVisor à la version 20240422.0
* Atténuation des attaques TunnelVision **8**

**1**:

Voir [Migration](/migration/#mise-à-jour-du-comportement-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Voir [Migration](/migration/#mise-à-jour-du-format-de-process_path-sous-windows-process_path-format-update-on-windows).

**3**:

La nouvelle fonctionnalité DNS permet d’exclure plus précisément les sites chinois du proxy au moyen de **fuites DNS**. Si vous utilisez cette méthode, n’utilisez pas de DNS local en clair.

Voir [Anciens champs de filtrage d’adresse](/configuration/dns/rule#anciens-champs-de-filtrage-dadresse-legacy-address-filter-fields).

Mise à jour de l’[exemple de client](/manual/proxy/client#contournement-du-trafic-pour-les-utilisateurs-chinois-traffic-bypass-usage-for-chinese-users).

**4**:

Voir [DNS](/configuration/dns), [Serveur DNS](/configuration/dns/server) et [Règles DNS](/configuration/dns/rule).

Cette fonctionnalité élimine les fuites de requêtes DNS dans le cas décrit dans `alpha.1`. L’[exemple de client](/manual/proxy/client#contournement-du-trafic-pour-les-utilisateurs-chinois-traffic-bypass-usage-for-chinese-users) a donc été mis à jour.

**5**:

Cette nouvelle fonctionnalité permet de conserver en cache les résultats de la vérification des [anciens champs de filtrage d’adresse](/configuration/dns/rule/#anciens-champs-de-filtrage-dadresse-legacy-address-filter-fields) jusqu’à leur expiration.

**6**:

Voir l’entrant [TUN](/configuration/inbound/tun).

**7**:

Voir [Règle DNS](/configuration/dns/rule/).

**8**:

Voir [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Corrections de bogues et améliorations

#### 1.9.0-rc.20

* Priorité à `*_route_address` dans le routage automatique sous Linux
* Correction de `*_route_address` dans le routage automatique sous Darwin

#### 1.8.14

* Correction d’une erreur irrécupérable dans Hysteria2
* Corrections de bogues et améliorations

#### 1.9.0-rc.18

* Prise en charge des préfixes personnalisés dans les options de sous-réseau client EDNS0
* Correction d’un arrêt inattendu dans Hysteria2
* Correction d’une corruption de `store_rdrc`
* Mise à jour de quic-go à la version v0.43.1
* Corrections de bogues et améliorations

#### 1.9.0-rc.16

* Atténuation des attaques TunnelVision **1**
* Corrections de bogues et améliorations

**1**:

Voir [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Corrections de bogues et améliorations

#### 1.8.13

* Correction du mappage fake-ip
* Corrections de bogues et améliorations

#### 1.9.0-rc.14

* Corrections de bogues et améliorations

#### 1.9.0-rc.13

* Mise à jour du protocole Hysteria
* Mise à jour de quic-go à la version v0.43.0
* Mise à jour de gVisor à la version 20240422.0
* Corrections de bogues et améliorations

#### 1.8.12

* Mise en service de nos dépôts APT et DNF officiels **1**
* Correction de la MTU des paquets pour les protocoles fondés sur QUIC
* Corrections de bogues et améliorations

**1**:

Ces dépôts proposent les versions stables et bêta. Voir <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Corrections de bogues et améliorations

#### 1.8.11

* Corrections de bogues et améliorations

#### 1.8.10

* Corrections de bogues et améliorations

#### 1.9.0-beta.17

* Mise à jour de `quic-go` à la version v0.42.0
* Corrections de bogues et améliorations

#### 1.9.0-beta.16

* Corrections de bogues et améliorations

_Apple a temporairement bloqué la distribution de notre application par TestFlight, peut-être en raison d’un trop grand nombre de versions bêta. Pour le moment, vous ne pouvez pas participer à l’essai, installer la version bêta de sing-box ni la mettre à jour. Merci de patienter pendant le traitement du dossier._

#### 1.9.0-beta.14

* Mise à jour de gVisor à la version 20240212.0-65-g71212d503
* Corrections de bogues et améliorations

#### 1.8.9

* Corrections de bogues et améliorations

#### 1.8.8

* Corrections de bogues et améliorations

#### 1.9.0-beta.7

* Corrections de bogues et améliorations

#### 1.9.0-beta.6

* Correction des critères de filtrage d’adresse des règles DNS **1**
* Correction des données erronées renvoyées par le sortant DNS
* Corrections de bogues et améliorations

**1**:

Un problème qui entraînait parfois le rejet injustifié d’une règle DNS de filtrage d’adresse a été corrigé. Si vous avez activé `store_rdrc` pour enregistrer les résultats, envisagez de vider le fichier de cache.

#### 1.8.7

* Corrections de bogues et améliorations

#### 1.9.0-alpha.15

* Corrections de bogues et améliorations

#### 1.9.0-alpha.14

* Amélioration de la troncature des réponses DNS
* Corrections de bogues et améliorations

#### 1.9.0-alpha.13

* Corrections de bogues et améliorations

#### 1.8.6

* Corrections de bogues et améliorations

#### 1.9.0-alpha.12

* Gestion des événements d’alimentation sous Windows
* Désactivation systématique du cache du transport DNS fake-ip lorsque `dns.independent_cache` est désactivé
* Corrections de bogues et améliorations

#### 1.9.0-alpha.11

* Ajout du critère manquant `rule_set_ipcidr_match_source` aux règles DNS **1**
* Corrections de bogues et améliorations

**1**:

Voir [Règle DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Ajout des options `bypass_domain` et `search_domain` pour le proxy HTTP du système **1**
* Corrections de bogues et améliorations

**1**:

Voir l’entrant [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Prise en charge de la mise en cache des réponses DNS rejetées **1**
* Corrections de bogues et améliorations

**1**:

Cette nouvelle fonctionnalité permet de conserver en cache les résultats de la vérification des [anciens champs de filtrage d’adresse](/configuration/dns/rule/#anciens-champs-de-filtrage-dadresse-legacy-address-filter-fields) jusqu’à leur expiration.

#### 1.9.0-alpha.7

* Mise à jour de gVisor à la version 20240206.0
* Corrections de bogues et améliorations

#### 1.9.0-alpha.6

* Corrections de bogues et améliorations

#### 1.9.0-alpha.3

* Mise à jour de `quic-go` à la version v0.41.0
* Corrections de bogues et améliorations

#### 1.9.0-alpha.2

* Prise en charge des options DNS `client-subnet` **1**
* Corrections de bogues et améliorations

**1**:

Voir [DNS](/configuration/dns), [Serveur DNS](/configuration/dns/server) et [Règles DNS](/configuration/dns/rule).

Cette fonctionnalité élimine les fuites de requêtes DNS dans le cas décrit dans `alpha.1`. L’[exemple de client](/manual/proxy/client#contournement-du-trafic-pour-les-utilisateurs-chinois-traffic-bypass-usage-for-chinese-users) a donc été mis à jour.

#### 1.9.0-alpha.1

* Modification du comportement de `domain_suffix` **1**
* Modification du format de `process_path` sous Windows **2**
* Ajout de critères de filtrage d’adresse aux règles DNS **3**

**1**:

Voir [Migration](/migration/#mise-à-jour-du-comportement-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Voir [Migration](/migration/#mise-à-jour-du-format-de-process_path-sous-windows-process_path-format-update-on-windows).

**3**:

La nouvelle fonctionnalité DNS permet d’exclure plus précisément les sites chinois du proxy au moyen de **fuites DNS**. Si vous utilisez cette méthode, n’utilisez pas de DNS local en clair.

Voir [Anciens champs de filtrage d’adresse](/configuration/dns/rule#anciens-champs-de-filtrage-dadresse-legacy-address-filter-fields).

Mise à jour de l’[exemple de client](/manual/proxy/client#contournement-du-trafic-pour-les-utilisateurs-chinois-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Corrections de bogues et améliorations

#### 1.8.4

* Corrections de bogues et améliorations

#### 1.8.2

* Corrections de bogues et améliorations

#### 1.8.1

* Corrections de bogues et améliorations

### 1.8.0

* Corrections de bogues et améliorations

Principaux changements depuis la version 1.7

* Déplacement des paramètres du fichier de cache de l’API Clash vers des options indépendantes **1**
* Présentation des [ensembles de règles](/configuration/rule-set/) **2**
* Ajout des commandes `sing-box geoip`, `sing-box geosite` et `sing-box rule-set` **3**
* Possibilité d’imbriquer les règles logiques **4**
* Création de règles indépendantes `source_ip_is_private` et `ip_is_private` **5**
* Ajout du contexte au message d’erreur de décodage JSON **6**
* Rejet des requêtes fake-ip internes **7**
* Prise en charge de GSO pour TUN et l’interface système de WireGuard **8**
* Ajout de `idle_timeout` pour le sortant URLTest **9**
* Ajout d’un mécanisme simple de détection des boucles
* Optimisation de l’utilisation de la mémoire par les connexions inactives
* Mise à jour d’uTLS à la version 1.5.4 **10**
* Mise à jour des dépendances **11**

**1**:

Voir [Fichier de cache](/configuration/experimental/cache-file/) et [Migration](/migration/#migrer-le-fichier-de-cache-de-lapi-clash-vers-des-options-indépendantes-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Un ensemble de règles est une collection indépendante de règles que vous pouvez compiler au format binaire pour améliorer les performances. Par rapport aux anciennes ressources GeoIP et Geosite, il accepte davantage de types de règles, se charge plus vite, consomme moins de mémoire et peut se mettre à jour automatiquement.

Voir [Routage#rule_set](/configuration/route/#rule_set), [Règle de routage](/configuration/route/rule/), [Règle DNS](/configuration/dns/rule/), [Ensemble de règles](/configuration/rule-set/), [Format source](/configuration/rule-set/source-format/) et [Règle headless](/configuration/rule-set/headless-rule/).

Pour la migration des ressources GEO, voir [Migrer GeoIP vers des ensembles de règles](/migration/#migrer-geoip-vers-les-ensembles-de-règles-migrate-geoip-to-rule-sets) et [Migrer Geosite vers des ensembles de règles](/migration/#migrer-geosite-vers-les-ensembles-de-règles-migrate-geosite-to-rule-sets).

**3**:

Les nouvelles commandes gèrent les ressources GeoIP, Geosite et les ensembles de règles et vous aident à migrer les ressources GEO vers des ensembles de règles.

**4**:

Les règles logiques des règles de routage, des règles DNS et des nouvelles règles headless peuvent désormais contenir d’autres règles logiques.

**5**:

Le pays GeoIP `private` n’a jamais existé. C’est V2Ray qui gérait ce cas en interne. GeoIP étant devenu obsolète, nous en avons fait une règle indépendante. Voir [Migration](/migration/#migrer-geoip-vers-les-ensembles-de-règles-migrate-geoip-to-rule-sets).

**6**:

Les erreurs d’analyse JSON indiquent désormais le chemin de la clé en cours. Cette fonctionnalité nécessite une compilation avec Go 1.21 ou version ultérieure.

**7**:

Toutes les requêtes DNS internes ignorent désormais les règles DNS dont le champ `server` désigne un serveur de type `fakeip`. Le serveur DNS par défaut ne peut plus être de type `fakeip`.

Cette modification vise à empêcher les usages incorrects. En principe, aucune intervention n’est nécessaire.

**8**:

Voir l’entrant [TUN](/configuration/inbound/tun/) et le sortant [WireGuard](/configuration/outbound/wireguard/).

**9**:

Après un certain temps d’inactivité d’URLTest, les tests de latence planifiés sont suspendus.

**10**:

Ajout de nouvelles [empreintes](/configuration/shared/tls#utls). À compter de cette version, uTLS nécessite au minimum Go 1.20.

**11**:

Mise à jour de `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` et `wireguard-go` vers leur version la plus récente, de `quic-go` vers `0.40.1` et de `gvisor` vers `20231204.0`

#### 1.8.0-rc.11

* Corrections de bogues et améliorations

#### 1.7.8

* Corrections de bogues et améliorations

#### 1.8.0-rc.10

* Corrections de bogues et améliorations

#### 1.7.7

* Correction de la validation de `path` pour les transports V2Ray **1**
* Corrections de bogues et améliorations

**1**:

Voir [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Corrections de bogues et améliorations

#### 1.8.0-rc.3

* Correction de la validation de `path` pour les transports V2Ray **1**
* Corrections de bogues et améliorations

**1**:

Voir [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Corrections de bogues et améliorations

#### 1.8.0-rc.1

* Corrections de bogues et améliorations

#### 1.8.0-beta.9

* Ajout d’un mécanisme simple de détection des boucles
* Corrections de bogues et améliorations

#### 1.7.5

* Corrections de bogues et améliorations

#### 1.8.0-alpha.17

* Prise en charge de GSO pour TUN et l’interface système de WireGuard **1**
* Mise à jour d’uTLS à la version 1.5.4 **2**
* Mise à jour des dépendances **3**
* Corrections de bogues et améliorations

**1**:

Voir l’entrant [TUN](/configuration/inbound/tun/) et le sortant [WireGuard](/configuration/outbound/wireguard/).

**2**:

Ajout de nouvelles [empreintes](/configuration/shared/tls#utls). À compter de cette version, uTLS nécessite au minimum Go 1.20.

**3**:

Mise à jour de `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` et `wireguard-go` vers leur version la plus récente et de `gvisor` vers `20231204.0`

Il se peut que certaines choses ne fonctionnent plus. Bonne chance!

#### 1.7.4

* Corrections de bogues et améliorations

_Comme les délais d’approbation de l’App Store d’Apple sont très longs, nous n’attendrons pas l’approbation de cette version pour la publier. Les mises à jour pour les plateformes Apple seront donc retardées._

#### 1.8.0-alpha.16

* Corrections de bogues et améliorations

#### 1.8.0-alpha.15

* Quelques changements un peu chaotiques **1**
* Corrections de bogues et améliorations

**1**:

Cette optimisation vise à réduire la mémoire utilisée par les connexions inactives. Elle peut s’appliquer aux protocoles suivants.

| Protocole | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Serveur proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexage | ✗ | ✓ |
| TLS simple (Trojan/VLESS sans sous-protocole supplémentaire) | ✓ | /                |
| Autres protocoles | ✗ | ✗ |

Cette modification risque toutefois d’affecter toutes les fonctionnalités existantes. Veuillez nous signaler tout problème que vous rencontrez avec cette version.

#### 1.8.0-alpha.13

* Corrections de bogues et améliorations

#### 1.8.0-alpha.10

* Ajout de `idle_timeout` pour le sortant URLTest **1**
* Corrections de bogues et améliorations

**1**:

Après un certain temps d’inactivité d’URLTest, les tests de latence planifiés sont suspendus.

#### 1.7.2

* Corrections de bogues et améliorations

#### 1.8.0-alpha.8

* Ajout du contexte au message d’erreur de décodage JSON **1**
* Rejet des requêtes fake-ip internes **2**
* Corrections de bogues et améliorations

**1**:

Les erreurs d’analyse JSON indiquent désormais le chemin de la clé en cours. Cette fonctionnalité nécessite une compilation avec Go 1.21 ou version ultérieure.

**2**:

Toutes les requêtes DNS internes ignorent désormais les règles DNS dont le champ `server` désigne un serveur de type `fakeip`. Le serveur DNS par défaut ne peut plus être de type `fakeip`.

Cette modification vise à empêcher les usages incorrects. En principe, aucune intervention n’est nécessaire.

#### 1.8.0-alpha.7

* Corrections de bogues et améliorations

#### 1.7.1

* Corrections de bogues et améliorations

#### 1.8.0-alpha.6

* Correction de la logique de correspondance des ensembles de règles **1**
* Corrections de bogues et améliorations

**1**:

Les règles du critère `rule_set` peuvent désormais être considérées comme intégrées à la règle qui référence les ensembles. Elles ne sont donc plus systématiquement combinées par un ET logique.

#### 1.8.0-alpha.5

* Initialisation en parallèle des ensembles de règles
* Création de règles indépendantes `source_ip_is_private` et `ip_is_private` **1**

**1**:

Le pays GeoIP `private` n’a jamais existé. C’est V2Ray qui gérait ce cas en interne. GeoIP étant devenu obsolète, nous en avons fait une règle indépendante. Voir [Migration](/migration/#migrer-geoip-vers-les-ensembles-de-règles-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Déplacement des paramètres du fichier de cache de l’API Clash vers des options indépendantes **1**
* Présentation des [ensembles de règles](/configuration/rule-set/) **2**
* Ajout des commandes `sing-box geoip`, `sing-box geosite` et `sing-box rule-set` **3**
* Possibilité d’imbriquer les règles logiques **4**

**1**:

Voir [Fichier de cache](/configuration/experimental/cache-file/) et [Migration](/migration/#migrer-le-fichier-de-cache-de-lapi-clash-vers-des-options-indépendantes-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Un ensemble de règles est une collection indépendante de règles que vous pouvez compiler au format binaire pour améliorer les performances. Par rapport aux anciennes ressources GeoIP et Geosite, il accepte davantage de types de règles, se charge plus vite, consomme moins de mémoire et peut se mettre à jour automatiquement.

Voir [Routage#rule_set](/configuration/route/#rule_set), [Règle de routage](/configuration/route/rule/), [Règle DNS](/configuration/dns/rule/), [Ensemble de règles](/configuration/rule-set/), [Format source](/configuration/rule-set/source-format/) et [Règle headless](/configuration/rule-set/headless-rule/).

Pour la migration des ressources GEO, voir [Migrer GeoIP vers des ensembles de règles](/migration/#migrer-geoip-vers-les-ensembles-de-règles-migrate-geoip-to-rule-sets) et [Migrer Geosite vers des ensembles de règles](/migration/#migrer-geosite-vers-les-ensembles-de-règles-migrate-geosite-to-rule-sets).

**3**:

Les nouvelles commandes gèrent les ressources GeoIP, Geosite et les ensembles de règles et vous aident à migrer les ressources GEO vers des ensembles de règles.

**4**:

Les règles logiques des règles de routage, des règles DNS et des nouvelles règles headless peuvent désormais contenir d’autres règles logiques.

### 1.7.0

* Corrections de bogues et améliorations

Principaux changements depuis la version 1.6

* Ajout de la [prise en charge des exclusions de routes](/configuration/inbound/tun/) pour l’entrant TUN
* Ajout de l’[option d’écoute de l’entrant](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Prise en charge du [transport HTTPUpgrade de V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Transfert des serveurs de multiplexage et UoT vers l’entrant **3**
* Prise en charge de TCP Brutal pour le multiplexage **4**
* Ajout des règles de routage et des règles DNS `wifi_ssid` et `wifi_bssid` **5**
* Mise à jour de quic-go à la version v0.40.0
* Mise à jour de gVisor à la version 20231113.0

**1**:

Lorsque cette option est activée, pour les requêtes UDP adressées à un domaine via le proxy, la réponse contient l’adresse du paquet d’origine à la place du nom de domaine correspondant.

Cette option assure la compatibilité avec les clients tels que Surge qui ne peuvent pas recevoir de paquets UDP dont l’adresse est un nom de domaine.

**2**:

Introduit dans V2Ray 5.10.0.

Le nouveau transport HTTPUpgrade offre de meilleures performances que WebSocket et se prête mieux à un usage détourné des CDN.

**3**:

À partir de la version 1.7.0, le multiplexage est désactivé par défaut. Vous devez l’activer explicitement dans les options de l’entrant.

**4**

Il s’agit de l’algorithme de régulation de la congestion Brutal de Hysteria adapté à TCP. Vous devez installer un module du noyau sur le serveur Linux. Pour en savoir plus, voir [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Cette fonctionnalité est disponible uniquement dans les clients graphiques pour Android et les plateformes Apple.

#### 1.7.0-rc.3

* Corrections de bogues et améliorations

#### 1.6.7

* Ajout d’un bouton de désinstallation de l’extension système au client graphique autonome pour macOS
* Rétablissement du contexte utilisateur UDP manquant dans les entrants TUIC et Hysteria2
* Corrections de bogues et améliorations

#### 1.7.0-rc.2

* Rétablissement du contexte utilisateur UDP manquant dans les entrants TUIC et Hysteria2
* Ajout d’un bouton de désinstallation de l’extension système au client graphique autonome pour macOS

#### 1.6.6

* Corrections de bogues et améliorations

#### 1.7.0-rc.1

* Corrections de bogues et améliorations

#### 1.7.0-beta.5

* Mise à jour de gVisor à la version 20231113.0
* Corrections de bogues et améliorations

#### 1.7.0-beta.4

* Ajout des règles de routage et des règles DNS `wifi_ssid` et `wifi_bssid` **1**
* Corrections de bogues et améliorations

**1**:

Cette fonctionnalité est disponible uniquement dans les clients graphiques pour Android et les plateformes Apple.

#### 1.7.0-beta.3

* Correction de la réinitialisation injustifiée d’un TTL nul
* Corrections de bogues et améliorations

#### 1.6.5

* Correction d’un arrêt inattendu en cas d’échec de l’authentification de l’entrant TUIC
* Corrections de bogues et améliorations

#### 1.7.0-beta.2

* Correction d’un arrêt inattendu en cas d’échec de l’authentification de l’entrant TUIC
* Mise à jour de quic-go à la version v0.40.0
* Corrections de bogues et améliorations

#### 1.6.4

* Corrections de bogues et améliorations

#### 1.7.0-beta.1

* Corrections de bogues et améliorations

#### 1.6.3

* Correction de la mise à jour automatique des profils sur iOS et Android
* Corrections de bogues et améliorations

#### 1.7.0-alpha.11

* Correction de la mise à jour automatique des profils sur iOS et Android
* Corrections de bogues et améliorations

#### 1.7.0-alpha.10

* Rétablissement du fonctionnement de tcp-brutal avec TLS
* Correction d’un problème empêchant parfois la fermeture du client Android
* Corrections de bogues et améliorations

#### 1.6.2

* Corrections de bogues et améliorations

#### 1.6.1

* Notre [client Android](/clients/android/) est maintenant offert dans le Google Play Store ▶️
* Corrections de bogues et améliorations

#### 1.7.0-alpha.6

* Corrections de bogues et améliorations

#### 1.7.0-alpha.4

* Transfert des serveurs de multiplexage et UoT vers l’entrant **1**
* Prise en charge de TCP Brutal pour le multiplexage **2**

**1**:

À partir de la version 1.7.0, le multiplexage est désactivé par défaut. Vous devez l’activer explicitement dans les options de l’entrant.

**2**

Il s’agit de l’algorithme de régulation de la congestion Brutal de Hysteria adapté à TCP. Vous devez installer un module du noyau sur le serveur Linux. Pour en savoir plus, voir [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Prise en charge du [transport HTTPUpgrade de V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Corrections de bogues et améliorations

**1**:

Introduit dans V2Ray 5.10.0.

Le nouveau transport HTTPUpgrade offre de meilleures performances que WebSocket et se prête mieux à un usage détourné des CDN.

### 1.6.0

* Corrections de bogues et améliorations

Principaux changements depuis la version 1.5

* Notre [client pour Apple tvOS](/clients/apple/) est maintenant offert dans l’App Store 🍎
* Mise à jour de la régulation de la congestion BBR pour TUIC et Hysteria2 **1**
* Mise à jour de la régulation de la congestion Brutal pour Hysteria2
* Ajout de l’option `brutal_debug` pour Hysteria2
* Mise à jour de l’ancien protocole Hysteria **2**
* Ajout d’une commande de génération d’une paire de clés et d’un certificat TLS autosigné
* Suppression comme prévu des [fonctionnalités obsolètes](/deprecated/)

**1**:

Aucune des implémentations existantes de la régulation de la congestion BBR en Go n’a fait l’objet d’une révision du code ou de tests unitaires. Cette mise à jour vise à corriger les problèmes liés aux envois multiples de l’ancienne implémentation et risque d’introduire de nouveaux problèmes.

**2**

Après en avoir discuté avec l’auteur d’origine, nous avons aligné les paramètres de la régulation de la congestion Brutal et du protocole QUIC de Hysteria 1 sur ceux de Hysteria 2.

#### 1.7.0-alpha.2

* Correction de bogues apparus dans la version 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Ajout de la [prise en charge des exclusions de routes](/configuration/inbound/tun/) pour l’entrant TUN
* Ajout de l’[option d’écoute de l’entrant](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Corrections de bogues et améliorations

**1**:

Lorsque cette option est activée, pour les requêtes UDP adressées à un domaine via le proxy, la réponse contient l’adresse du paquet d’origine à la place du nom de domaine correspondant.

Cette option assure la compatibilité avec les clients tels que Surge qui ne peuvent pas recevoir de paquets UDP dont l’adresse est un nom de domaine.

#### 1.5.5

* Correction de `auto_route` pour IPv6 sous Linux **1**
* Ajout de versions compatibles avec les anciens systèmes Windows et macOS **2**
* Corrections de bogues et améliorations

**1**:

Lorsque `auto_route` est activé et `strict_route` désactivé, l’appareil est désormais accessible à partir d’adresses IPv6 externes.

**2**:

Ces binaires sont compilés avec Go 1.20, version la plus récente compatible avec Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra et macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Corrections de bogues et améliorations

#### 1.6.0-rc.1

* Ajout de versions compatibles avec les anciens systèmes Windows et macOS **1**
* Corrections de bogues et améliorations

**1**:

Ces binaires sont compilés avec Go 1.20, version la plus récente compatible avec Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra et macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Correction de `auto_route` pour IPv6 sous Linux **1**
* Corrections de bogues et améliorations

**1**:

Lorsque `auto_route` est activé et `strict_route` désactivé, l’appareil est désormais accessible à partir d’adresses IPv6 externes.

#### 1.5.4

* Correction d’un arrêt inattendu du cache Clash sur les appareils arm32
* Corrections de bogues et améliorations

#### 1.6.0-beta.3

* Mise à jour de l’ancien protocole Hysteria **1**
* Corrections de bogues et améliorations

**1**

Après en avoir discuté avec l’auteur d’origine, nous avons aligné les paramètres de la régulation de la congestion Brutal et du protocole QUIC de Hysteria 1 sur ceux de Hysteria 2.

#### 1.6.0-beta.2

* Ajout d’une commande de génération d’une paire de clés et d’un certificat TLS autosigné
* Mise à jour de la régulation de la congestion Brutal pour Hysteria2
* Correction d’un arrêt inattendu du cache Clash sur les appareils arm32
* Mise à jour de golang.org/x/net à la version v0.17.0
* Corrections de bogues et améliorations

#### 1.6.0-beta.3

* Mise à jour de l’ancien protocole Hysteria **1**
* Corrections de bogues et améliorations

**1**

Après en avoir discuté avec l’auteur d’origine, nous avons aligné les paramètres de la régulation de la congestion Brutal et du protocole QUIC de Hysteria 1 sur ceux de Hysteria 2.

#### 1.6.0-beta.2

* Ajout d’une commande de génération d’une paire de clés et d’un certificat TLS autosigné
* Mise à jour de la régulation de la congestion Brutal pour Hysteria2
* Correction d’un arrêt inattendu du cache Clash sur les appareils arm32
* Mise à jour de golang.org/x/net à la version v0.17.0
* Corrections de bogues et améliorations

#### 1.5.3

* Résolution de problèmes de compatibilité avec Android 14
* Corrections de bogues et améliorations

#### 1.6.0-beta.1

* Corrections de bogues et améliorations

#### 1.6.0-alpha.5

* Résolution de problèmes de compatibilité avec Android 14
* Mise à jour de la régulation de la congestion BBR pour TUIC et Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Aucune des implémentations existantes de la régulation de la congestion BBR en Go n’a fait l’objet d’une révision du code ou de tests unitaires. Cette mise à jour vise à corriger une fuite de mémoire dans la nouvelle implémentation introduite dans la version 1.6.0-alpha.1 et risque d’introduire de nouveaux problèmes.

#### 1.6.0-alpha.4

* Ajout de l’option `brutal_debug` pour Hysteria2
* Corrections de bogues et améliorations

#### 1.5.2

* Notre [client pour Apple tvOS](/clients/apple/) est maintenant offert dans l’App Store 🍎
* Corrections de bogues et améliorations

#### 1.6.0-alpha.3

* Corrections de bogues et améliorations

#### 1.6.0-alpha.2

* Corrections de bogues et améliorations

#### 1.5.1

* Corrections de bogues et améliorations

#### 1.6.0-alpha.1

* Mise à jour de la régulation de la congestion BBR pour TUIC et Hysteria2 **1**
* Mise à jour de quic-go à la version v0.39.0
* Mise à jour de gVisor à la version 20230814.0
* Suppression comme prévu des [fonctionnalités obsolètes](/deprecated/)
* Corrections de bogues et améliorations

**1**:

Aucune des implémentations existantes de la régulation de la congestion BBR en Go n’a fait l’objet d’une révision du code ou de tests unitaires. Cette mise à jour vise à corriger les problèmes liés aux envois multiples de l’ancienne implémentation et risque d’introduire de nouveaux problèmes.

### 1.5.0

* Corrections de bogues et améliorations

Principaux changements depuis la version 1.4

* Prise en charge du [serveur ECH](/configuration/shared/tls/) pour TLS
* Amélioration de la configuration du client TLS ECH
* Ajout d’un générateur de paires de clés ECH pour TLS **1**
* Prise en charge d’ECH pour TLS dans les protocoles fondés sur QUIC **2**
* Prise en charge de KDE pour l’option `set_system_proxy` de l’entrant HTTP
* Prise en charge du protocole Hysteria2 **3**
* Ajout de l’option `interrupt_exist_connections` pour les sortants `Selector` et `URLTest` **4**
* Prise en charge des défis DNS01 par l’émetteur de certificats TLS ACME **5**
* Ajout de la commande `merge` **6**
* Signalement des [fonctionnalités obsolètes](/deprecated/)

**1**:

Commande : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Tous les entrants et sortants sont pris en charge, y compris `Naiveproxy`, `Hysteria[/2]`, `TUIC` et `V2ray QUIC transport`.

**3**:

Voir [Entrant Hysteria2](/configuration/inbound/hysteria2/) et [Sortant Hysteria2](/configuration/outbound/hysteria2/)

Pour une description du protocole, consultez [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Cette option interrompt les connexions en cours lorsque le sortant sélectionné change.

Ce réglage ne concerne que les connexions entrantes. Les connexions internes sont toujours interrompues.

**5**:

Seuls `Alibaba Cloud DNS` et `Cloudflare` sont pris en charge. Voir [Champs ACME](/configuration/shared/tls#champs-acme-acme-fields) et [Champs des défis DNS01](/configuration/shared/dns01_challenge/).

**6**:

Cette commande analyse également les ressources référencées par un chemin dans le fichier de configuration, comme les certificats TLS ou les clés privées SSH, et intègre leur contenu directement dans la configuration.

#### 1.5.0-rc.6

* Corrections de bogues et améliorations

#### 1.4.6

* Corrections de bogues et améliorations

#### 1.5.0-rc.5

* Correction d’une faille d’authentification dans l’entrant SOCKS5
* Corrections de bogues et améliorations

**Avis de sécurité**

Cette mise à jour corrige une faille d’authentification dans l’entrant SOCKS de sing-box. Elle permettait à un attaquant de contourner l’authentification des utilisateurs à l’aide de requêtes spécialement conçues. Nous recommandons à toute personne qui rend accessible un serveur SOCKS avec authentification des utilisateurs dans un environnement non sécurisé d’effectuer immédiatement la mise à jour.

#### 1.4.5

* Correction d’une faille d’authentification dans l’entrant SOCKS5
* Corrections de bogues et améliorations

**Avis de sécurité**

Cette mise à jour corrige une faille d’authentification dans l’entrant SOCKS de sing-box. Elle permettait à un attaquant de contourner l’authentification des utilisateurs à l’aide de requêtes spécialement conçues. Nous recommandons à toute personne qui rend accessible un serveur SOCKS avec authentification des utilisateurs dans un environnement non sécurisé d’effectuer immédiatement la mise à jour.

#### 1.5.0-rc.3

* Corrections de bogues et améliorations

#### 1.5.0-beta.12

* Ajout de la commande `merge` **1**
* Corrections de bogues et améliorations

**1**:

Cette commande analyse également les ressources référencées par un chemin dans le fichier de configuration, comme les certificats TLS ou les clés privées SSH, et intègre leur contenu directement dans la configuration.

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

* Prise en charge des défis DNS01 par l’émetteur de certificats TLS ACME **1**
* Corrections de bogues et améliorations

**1**:

Seuls `Alibaba Cloud DNS` et `Cloudflare` sont pris en charge. Voir [Champs ACME](/configuration/shared/tls#champs-acme-acme-fields) et [Champs des défis DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Ajout de l’option `interrupt_exist_connections` pour les sortants `Selector` et `URLTest` **1**
* Corrections de bogues et améliorations

**1**:

Cette option interrompt les connexions en cours lorsque le sortant sélectionné change.

Ce réglage ne concerne que les connexions entrantes. Les connexions internes sont toujours interrompues.

#### 1.4.3

* Corrections de bogues et améliorations

#### 1.5.0-beta.8

* Corrections de bogues et améliorations

#### 1.4.2

* Corrections de bogues et améliorations

#### 1.5.0-beta.6

* Résolution de problèmes de compatibilité avec le serveur et le client Hysteria2 officiels
* Corrections de bogues et améliorations
* Signalement des [fonctionnalités obsolètes](/deprecated/)

#### 1.5.0-beta.3

* Corrections de bogues et améliorations
* Mise à jour de la documentation de Hysteria2 **1**

**1**:

Ajout de notes signalant des problèmes de compatibilité avec le serveur et le client Hysteria2 officiels en cas d’utilisation de `fastOpen=false` ou d’une MTU UDP égale ou supérieure à 1 200.

#### 1.5.0-beta.2

* Prise en charge du protocole Hysteria2 **1**
* Corrections de bogues et améliorations

**1**:

Voir [Entrant Hysteria2](/configuration/inbound/hysteria2/) et [Sortant Hysteria2](/configuration/outbound/hysteria2/)

Pour une description du protocole, consultez [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Prise en charge du [serveur ECH](/configuration/shared/tls/) pour TLS
* Amélioration de la configuration du client TLS ECH
* Ajout d’un générateur de paires de clés ECH pour TLS **1**
* Prise en charge d’ECH pour TLS dans les protocoles fondés sur QUIC **2**
* Prise en charge de KDE pour l’option `set_system_proxy` de l’entrant HTTP

**1**:

Commande : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Tous les entrants et sortants sont pris en charge, y compris `Naiveproxy`, `Hysteria`, `TUIC` et `V2ray QUIC transport`.

#### 1.4.1

* Corrections de bogues et améliorations

### 1.4.0

* Correction de bogues et mise à jour des dépendances

Principaux changements depuis la version 1.3

* Prise en charge de TUIC **1**
* Ajout de l’option `udp_over_stream` pour le client TUIC **2**
* Prise en charge de Multipath TCP **3**
* Ajout des options `include_interface` et `exclude_interface` pour l’entrant TUN
* Suspension des tâches périodiques en l’absence de réseau ou lorsque l’appareil est en veille
* Amélioration des clients pour Android et les plateformes Apple

*1*:

Voir [Entrant TUIC](/configuration/inbound/tuic/) et [Sortant TUIC](/configuration/outbound/tuic/)

**2**:

Il s’agit d’un portage du [protocole UDP sur TCP](/configuration/shared/udp-over-tcp/) vers TUIC qui ajoute un mode de relais UDP sur des flux QUIC absent de TUIC. Comme il s’agit d’une extension du protocole, vous devez utiliser sing-box ou un autre programme compatible comme serveur.

Ce mode n’apporte aucun avantage pour un usage classique du proxy UDP. Réservez-le au relais de trafic UDP en continu, essentiellement des flux QUIC.

*3*:

Cette fonctionnalité nécessite une compilation de sing-box avec Go 1.21.

#### 1.4.0-rc.3

* Corrections de bogues et améliorations

#### 1.4.0-rc.2

* Corrections de bogues et améliorations

#### 1.4.0-rc.1

* Correction du transport UDP de TUIC

#### 1.4.0-beta.6

* Ajout de l’option `udp_over_stream` pour le client TUIC **1**
* Ajout des options `include_interface` et `exclude_interface` pour l’entrant TUN
* Corrections de bogues et améliorations

**1**:

Il s’agit d’un portage du [protocole UDP sur TCP](/configuration/shared/udp-over-tcp/) vers TUIC qui ajoute un mode de relais UDP sur des flux QUIC absent de TUIC. Comme il s’agit d’une extension du protocole, vous devez utiliser sing-box ou un autre programme compatible comme serveur.

Ce mode n’apporte aucun avantage pour un usage classique du proxy UDP. Réservez-le au relais de trafic UDP en continu, essentiellement des flux QUIC.

#### 1.4.0-beta.5

* Corrections de bogues et améliorations

#### 1.4.0-beta.4

* Mémorisation de l’état déplié ou replié des groupes dans les clients graphiques
* Corrections de bogues et améliorations

#### 1.4.0-beta.3

* Corrections de bogues et améliorations

#### 1.4.0-beta.2

* Prise en charge de Multipath TCP **1**
* Fin de la prise en charge de QUIC avec Go 1.18 et 1.19 à la suite de changements en amont
* Corrections de bogues et améliorations

*1*:

Cette fonctionnalité nécessite une compilation de sing-box avec Go 1.21.

#### 1.4.0-beta.1

* Prise en charge de TUIC **1**
* Suspension des tâches périodiques en l’absence de réseau ou lorsque l’appareil est en veille
* Corrections de bogues et améliorations

*1*:

Voir [Entrant TUIC](/configuration/inbound/tuic/) et [Sortant TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Corrections de bogues et améliorations

#### 1.3.5

* Corrections de bogues et améliorations
* Présentation de nos applications clientes pour [Apple tvOS](/clients/apple/) **1**
* Ajout du proxy par application et des déclencheurs d’installation et de mise à jour d’applications au client Android
* Prise en charge du partage de profils dans les clients Android, iOS et macOS

**1**:

Comme l’application exige tvOS 17, nous ne pouvons pas encore la soumettre à l’App Store. Vous pouvez uniquement la télécharger à partir de TestFlight.

#### 1.3.4

* Corrections de bogues et améliorations
* Nous sommes maintenant dans l’[App Store](https://apps.apple.com/us/app/sing-box/id6451272673), et c’est toujours gratuit! Les évaluations étant plus strictes et plus longues, les versions distribuées dans l’App Store seront publiées plus tard.
* Nous avons créé une version autonome du client macOS, car l’extension d’application d’origine doit être distribuée dans l’App Store. Pour la télécharger, choisissez SFM-version-universal.zip parmi les fichiers de la version publiée.

#### 1.3.3

* Corrections de bogues et améliorations

#### 1.3.1-rc.1

* Correction de bogues et mise à jour des dépendances

#### 1.3.1-beta.3

* Présentation de nos nouveaux clients pour [iOS](/clients/apple/) et [macOS](/clients/apple/) **1**
* Corrections de bogues et améliorations

**1**:

L’ancien lien TestFlight et l’ancienne application ne sont plus valides.

#### 1.3.1-beta.2

* Correction de bogues et mise à jour des dépendances

#### 1.3.1-beta.1

* Corrections de bogues et améliorations

### 1.3.0

* Correction de bogues et mise à jour des dépendances

Principaux changements depuis la version 1.2

* Prise en charge de [FakeIP](/configuration/dns/fakeip/) **1**
* Amélioration du multiplexage **2**
* Prise en charge du [mappage DNS inverse](/configuration/dns#reverse_mapping)
* Ajout de l’action de règle DNS `rewrite_ttl`
* Ajout de l’option `store_fakeip` pour l’API Clash
* Prise en charge de plusieurs pairs pour le sortant [WireGuard](/configuration/outbound/wireguard#peers)
* Ajout de la détection des boucles
* Compatibilité de l’API Clash avec l’API Clash.Meta
* Téléchargement de Yacd-meta par défaut si le dossier `external_ui` indiqué pour Clash est vide
* Ajout d’options de chemin et d’en-têtes pour le sortant HTTP
* Nouvelle vérification URLTest après un changement de réseau
* Correction de la pile TUN `system` pour iOS
* Correction de la surveillance du réseau sur Android et iOS
* Mise à jour des protocoles VLESS et XUDP
* Compatibilité de splice avec les systèmes de statistiques de trafic comme l’API Clash
* Réduction considérable de la mémoire utilisée par les connexions inactives
* Amélioration de la mise en cache DNS
* Ajout de l’[option](/configuration/dns#independent_cache) `independent_cache` pour le DNS
* Nouvelle implémentation du client Shadowsocks
* Prise en charge du multiplexage pour le sortant VLESS
* Ajout automatique de règles au pare-feu Windows pour permettre le fonctionnement de la pile TUN système
* Correction de la prise en charge de TLS 1.2 par le client ShadowTLS
* Ajout de l’[option](/configuration/experimental/cache-file/#cache_id) `cache_id` pour le fichier de cache de Clash
* Correction du transport DNS `local` pour Android

*1*:

Pour en savoir plus, consultez la [foire aux questions](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Ajout du protocole de multiplexage `h2mux` et de l’option de multiplexage `padding`. Voir [Multiplexage](/configuration/shared/multiplex/).

#### 1.3-rc2

* Correction du transport DNS `local` pour Android
* Correction de bogues et mise à jour des dépendances

#### 1.3-rc1

* Correction de bogues et mise à jour des dépendances

#### 1.3-beta14

* Corrections de bogues et améliorations

#### 1.3-beta13

* Correction de la résolution des domaines fakeip  **1**
* Mise en obsolescence du routage de couche 3
* Correction de bogues et mise à jour des dépendances

**1**:

Si l’adresse de destination de la connexion provient de fakeip, les règles DNS dont le serveur est de type fakeip sont ignorées.

#### 1.3-beta12

* Ajout automatique de règles au pare-feu Windows pour permettre le fonctionnement de la pile TUN système
* Correction de la prise en charge de TLS 1.2 par le client ShadowTLS
* Ajout de l’[option](/configuration/experimental/cache-file/#cache_id) `cache_id` pour le fichier de cache de Clash
* Corrections de bogues et améliorations

#### 1.3-beta11

* Correction de bogues et mise à jour des dépendances

#### 1.3-beta10

* Amélioration de la copie directe **1**
* Amélioration de la mise en cache DNS
* Ajout de l’[option](/configuration/dns#independent_cache) `independent_cache` pour le DNS
* Nouvelle implémentation du client Shadowsocks **2**
* Prise en charge du multiplexage pour le sortant VLESS
* Activation du maintien des connexions TCP de WireGuard avec gVisor
* Corrections de bogues et améliorations

**1**:

* Compatibilité de splice avec les systèmes de statistiques de trafic comme l’API Clash
* Réduction considérable de la mémoire utilisée par les connexions inactives

**2**:

Amélioration des performances et réduction de l’utilisation de la mémoire.

#### 1.3-beta9

* Amélioration du multiplexage **1**
* Corrections de bogues et améliorations

*1*:

Ajout du protocole de multiplexage `h2mux` et de l’option de multiplexage `padding`. Voir [Multiplexage](/configuration/shared/multiplex/).

#### 1.2.6

* Correction de bogues et mise à jour des dépendances

#### 1.3-beta8

* Correction de la pile TUN `system` pour iOS
* Correction de la surveillance du réseau sur Android et iOS
* Mise à jour des protocoles VLESS et XUDP **1**
* Corrections de bogues et améliorations

*1*:

Cette mise à jour rompt la compatibilité de XUDP dans VLESS lorsque le mode de flux vision est activé.

#### 1.3-beta7

* Ajout des options `path` et `headers` pour le sortant HTTP
* Prise en charge de plusieurs utilisateurs pour l’ancien entrant AEAD de Shadowsocks
* Corrections de bogues et améliorations

#### 1.2.4

* Corrections de bogues et améliorations

#### 1.3-beta6

* Correction de la reconnexion de WireGuard
* Nouvelle vérification URLTest après un changement de réseau
* Correction de bogues et mise à jour des dépendances

#### 1.3-beta5

* Compatibilité de l’API Clash avec l’API Clash.Meta
* Téléchargement de Yacd-meta par défaut si le dossier `external_ui` indiqué pour Clash est vide
* Ajout d’options de chemin et d’en-têtes pour le sortant HTTP
* Corrections de bogues et améliorations

#### 1.3-beta4

* Correction de bogues

#### 1.3-beta2

* Téléchargement de clash-dashboard si le dossier `external_ui` indiqué pour Clash est vide
* Correction de bogues et mise à jour des dépendances

#### 1.3-beta1

* Prise en charge du [mappage DNS inverse](/configuration/dns#reverse_mapping)
* Prise en charge du [routage de couche 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Ajout de l’action de règle DNS `rewrite_ttl`
* Prise en charge de [FakeIP](/configuration/dns/fakeip/) **2**
* Ajout de l’option `store_fakeip` pour l’API Clash
* Prise en charge de plusieurs pairs pour le sortant [WireGuard](/configuration/outbound/wireguard#peers)
* Ajout de la détection des boucles

*1*:

Cette fonctionnalité permet actuellement d’[acheminer les connexions directement vers WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) ou de les bloquer au niveau de la couche IP.

*2*:

Pour en savoir plus, consultez la [foire aux questions](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Présentation de notre [nouveau client Android](/clients/android/)
* Amélioration du NAT de destination pour les noms de domaine en UDP
* Mise à jour du protocole Reality
* Correction du calcul du TTL des réponses DNS
* Résolution de problèmes de compatibilité du transport HTTP de V2Ray
* Correction de bogues et mise à jour des dépendances

#### 1.2.2

* Acceptation du sortant `any` dans les règles DNS **1**
* Correction de bogues et mise à jour des dépendances

*1*:

Vous pouvez maintenant utiliser la règle de sortant `any` pour identifier les requêtes d’adresse de serveur sans saisir tous les domaines des serveurs dans la règle `domain`.

#### 1.2.1

* Rétablissement de l’hôte par défaut manquant dans les requêtes du transport HTTP de V2Ray
* Vidage du cache DNS de macOS au démarrage et à l’arrêt de TUN
* Résolution de problèmes de compatibilité entre l’interception DNS de TUN et systemd-resolved

### 1.2.0

* Correction de bogues et mise à jour des dépendances

Principaux changements depuis la version 1.1

* Présentation de notre [nouveau client iOS](/clients/apple/)
* Présentation de la [version 2 du protocole UDP sur TCP](/configuration/shared/udp-over-tcp/)
* Ajout des [options de plateforme](/configuration/inbound/tun#platform) à l’entrant TUN
* Ajout de la [version 3 du protocole ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Prise en charge du [serveur VLESS](/configuration/inbound/vless/) et de [vision](/configuration/outbound/vless#flow)
* Prise en charge de [Reality TLS](/configuration/shared/tls/)
* Ajout du [service NTP](/configuration/ntp/)
* Prise en charge du [serveur DNS DHCP](/configuration/dns/server/)
* Prise en charge de la [validation de la clé d’hôte](/configuration/outbound/ssh/) pour SSH
* Ajout du critère de règle DNS [query_type](/configuration/dns/rule/)
* Ajout d’un mécanisme de repli pour les transports V2Ray
* Prise en charge de serveurs TLS personnalisés pour les transports V2Ray fondés sur HTTP
* Prise en charge des contrôles d’état pour les transports V2Ray fondés sur HTTP
* Prise en charge de plusieurs configurations

#### 1.2-rc1

* Correction de bogues et mise à jour des dépendances

#### 1.2-beta10

* Prise en charge de plusieurs configurations **1**
* Correction de bogues et mise à jour des dépendances

*1*:

Vous pouvez maintenant indiquer plusieurs fois le paramètre `--config` ou `-c`, ou utiliser le nouveau paramètre `--config-directory` ou `-C` pour charger tous les fichiers de configuration d’un dossier.

Les fichiers de configuration chargés sont triés par nom. Pour contrôler l’ordre de fusion, ajoutez un préfixe numérique au nom de chaque fichier.

#### 1.1.7

* Amélioration de la stabilité du serveur VMess
* Correction de l’identification erronée de l’interface par défaut par `auto_detect_interface` sous Windows
* Correction de bogues et mise à jour des dépendances

#### 1.2-beta9

* Présentation de la [version 2 du protocole UDP sur TCP](/configuration/shared/udp-over-tcp/)
* Prise en charge des contrôles d’état pour les transports V2Ray fondés sur HTTP
* Suppression de la limite de longueur de short_id dans la configuration de Reality TLS
* Correction de bogues et mise à jour des dépendances

#### 1.2-beta8

* Mise à jour des bibliothèques Reality et uTLS
* Correction de l’identification erronée de l’interface par défaut par `auto_detect_interface` sous Windows

#### 1.2-beta7

* Résolution du problème de compatibilité entre le sous-protocole vision de VLESS et le client Xray-core
* Amélioration de la stabilité du serveur VMess

#### 1.2-beta6

* Présentation de notre [nouveau client iOS](/clients/apple/)
* Ajout des [options de plateforme](/configuration/inbound/tun#platform) à l’entrant TUN
* Prise en charge de serveurs TLS personnalisés pour les transports V2Ray fondés sur HTTP
* Ajout des commandes de génération
* Activation de XUDP par défaut dans VLESS
* Mise à jour du serveur Reality
* Mise à jour du protocole vision
* Correction du [flux utilisateur dans le serveur VLESS](/configuration/inbound/vless#usersflow)
* Correction de bogues
* Mise à jour des dépendances

#### 1.2-beta5

* Prise en charge du [serveur VLESS](/configuration/inbound/vless/) et de [vision](/configuration/outbound/vless#flow)
* Prise en charge de [Reality TLS](/configuration/shared/tls/)
* Correction de la détection des adresses privées

#### 1.1.6

* Amélioration des requêtes VMess
* Correction de la redirection IPv6 sous Linux
* Correction de la correspondance des adresses privées dans GeoIP
* Correction de l’analyse des messages UDP de Hysteria
* Correction de la réponse à la commande CONNECT de SOCKS
* Désactivation de la protection de l’en-tête VMess lorsqu’un transport est activé
* Mise à jour du numéro de version et du sel initial de QUIC v2

#### 1.2-beta4

* Ajout du [service NTP](/configuration/ntp/)
* Prise en charge de plusieurs noms de serveur et de plusieurs utilisateurs pour ShadowTLS
* Prise en charge du mode strict pour ShadowTLS v3
* Prise en charge d’uTLS pour ShadowTLS v3

#### 1.2-beta3

* Mise à jour du numéro de version et du sel initial de QUIC v2
* Correction de l’implémentation de ShadowTLS v3

#### 1.2-beta2

* Ajout de la [version 3 du protocole ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Ajout d’un mécanisme de repli pour les transports V2Ray
* Correction de l’analyse des messages UDP de Hysteria
* Correction de la réponse à la commande CONNECT de SOCKS
* Désactivation de la protection de l’en-tête VMess lorsqu’un transport est activé

#### 1.2-beta1

* Prise en charge du [serveur DNS DHCP](/configuration/dns/server/)
* Prise en charge de la [validation de la clé d’hôte](/configuration/outbound/ssh/) pour SSH
* Ajout du critère de règle DNS [query_type](/configuration/dns/rule/)
* Ajout de l’API de [statistiques par utilisateur](/configuration/experimental/v2ray-api/#statsusers) de V2Ray
* Ajout d’une API de requêtes DNS pour Clash
* Amélioration des requêtes VMess
* Correction de la redirection IPv6 sous Linux
* Correction de la correspondance des adresses privées dans GeoIP

#### 1.1.5

* Prise en charge de Go 1.20
* Correction de la valeur par défaut du bit DF des entrants
* Correction du routage par auth_user pour l’entrant Naive
* Correction de l’en-tête gRPC lite
* Prise en compte des noms de domaine sans distinction entre majuscules et minuscules dans les règles de routage

#### 1.1.4

* Correction du journal DNS
* Correction d’une écriture sur une connexion HTTP/2 après sa fermeture
* Correction de la création d’un transport DNS UDP à partir d’une adresse IPv6 brute

#### 1.1.2

* Correction de l’authentification du proxy HTTP
* Correction de l’identification de l’utilisateur sur une connexion de paquets transportés par flux
* Correction du TTL des réponses DNS
* Correction du remplacement des connexions par paquets
* Conservation de la liste des exclusions du proxy système
* Amélioration du journal DNS

#### 1.1.1

* Correction de la configuration ACME
* Correction des connexions par paquets de VMess
* Masquage de l’erreur de configuration du bit DF dans quic-go

#### 1.1

* Correction de la fermeture du cache de Clash

Principaux changements depuis la version 1.0

* Prise en charge de l’utilisation avec VpnService d’Android
* Prise en charge de TUN pour le sortant WireGuard
* Ajout de la pile TUN système
* Ajout d’un filtre de commentaires pour la configuration
* Ajout d’une option pour rendre facultatif l’en-tête du protocole PROXY
* Prise en charge du mode Clash et de sa persistance
* Prise en charge d’ECH et d’uTLS dans les options TLS des sortants
* Intégration de simple-obfs et de v2ray-plugin
* Ajout du sortant ShadowsocksR
* Ajout du sortant VLESS et de XUDP
* Suppression de l’attente de la réponse de négociation TCP de Hysteria
* Prise en charge du multiplexage V2Ray pour tous les entrants
* Prise en charge de XUDP pour VMess
* Amélioration de l’écriture WebSocket
* Amélioration de l’écriture des réponses de TProxy
* Correction d’une fuite DNS due au fonctionnement normal de la résolution DNS de Windows sur les machines à plusieurs interfaces
* Ajout de l’option d’écoute sniff_timeout
* Prise en charge des routes personnalisées pour TUN
* Ajout d’une option de personnalisation des octets réservés de WireGuard
* Séparation de bind_address en deux champs pour IPv4 et IPv6
* Prise en charge de ShadowTLS v1 et v2

#### 1.1-rc1

* Correction de la configuration TLS du serveur HTTP/2
* Correction d’un arrêt inattendu à la saisie d’une méthode incorrecte dans l’entrant Shadowsocks multi-utilisateurs
* Correction de l’écoute UDP
* Correction de la vérification des paquets non valides sous macOS

#### 1.1-beta18

* Renforcement de la protection du serveur ShadowTLS contre le sondage actif **1**

**1**:

L’option `fallback_after` a été supprimée.

#### 1.1-beta17

* Correction du serveur ShadowTLS **1**

*1*:

Ajout de l’option [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Prise en charge des nouvelles échéances de x/h2
* Correction de la copie par tube
* Correction du déchiffrement des paquets xplus
* Correction de la correspondance des noms de processus sous macOS Ventura
* Correction du maintien des connexions smux
* Correction du tampon de requêtes VMess
* Correction du transport h2c
* Correction de GeoIP pour Tor
* Correction de la connexion UDP du client de multiplexage
* Correction de la stratégie par défaut du transport DNS

#### 1.1-beta16

* Amélioration du serveur ShadowTLS
* Correction de la stratégie par défaut du transport DNS
* Mise à jour d’uTLS à la version v1.2.0

#### 1.1-beta15

* Prise en charge des nouvelles échéances de x/h2
* Correction de la connexion UDP du client de multiplexage
* Correction du tampon DNS
* Correction des nouvelles tentatives de requête DNS via QUIC
* Correction de la création de la configuration TLS
* Correction de la négociation ALPN pour WebSocket
* Correction de GeoIP pour Tor

#### 1.1-beta14

* Prise en charge de plusieurs utilisateurs pour l’entrant Hysteria **1**
* Prise en charge d’un client TLS personnalisé pour l’implémentation standard de gRPC
* Correction du maintien des connexions smux
* Correction du tampon de requêtes VMess
* Correction du comportement par défaut du serveur DNS local
* Correction du transport h2c

*1*:

Les champs `auth` et `auth_str` ont été remplacés par le champ `users`.

#### 1.1-beta13

* Ajout d’une option pour définir le nombre de tâches parallèles du sortant WireGuard
* Séparation de bind_address en deux champs pour IPv4 et IPv6
* Déplacement de la gestion de WFP vers le mode de routage strict
* Correction d’une erreur irrécupérable à la fermeture du sortant WireGuard
* Correction de la correspondance des noms de processus sous macOS Ventura
* Correction de la migration des connexions QUIC par @HyNetwork
* Correction du traitement du SNI du client QUIC par @HyNetwork

#### 1.1-beta12

* Correction de la configuration d’uTLS
* Mise à jour de quic-go à la version v0.30.0
* Mise à jour de cloudflare-tls à la version go1.18.7

#### 1.1-beta11

* Ajout d’une option de personnalisation des octets réservés de WireGuard
* Correction de ShadowTLS v2
* Correction du transport DNS sur HTTP/3
* Correction de la copie par tube
* Correction du déchiffrement des paquets xplus
* Correction de l’API V2Ray
* Masquage de l’erreur d’absence de réseau
* Amélioration du transport DNS local

#### 1.1-beta10

* Ajout de l’option d’écoute [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Prise en charge des [routes personnalisées](/configuration/inbound/tun#inet4_route_address) pour TUN **1**
* Correction de la surveillance des interfaces
* Correction de l’espace réservé en tête des tampons WebSocket
* Correction de la négociation uTLS
* Correction du sortant SSH
* Correction de la détection des messages ClientHello QUIC fragmentés
* Correction du bit DF pour Hysteria
* Correction d’un dépassement de capacité dans Naive
* Vérification de la destination avant la connexion UDP
* Mise à jour d’uTLS à la version v1.1.5
* Mise à jour de tfo-go à la version v2.0.2
* Mise à jour de fsnotify à la version v1.6.0
* Mise à jour de grpc à la version v1.50.1

*1*:

L’option `strict_route` a été supprimée sous Windows.

#### 1.0.6

* Correction du sortant SSH
* Correction de la détection des messages ClientHello QUIC fragmentés
* Correction d’un dépassement de capacité dans Naive
* Vérification de la destination avant la connexion UDP

#### 1.1-beta9

* Correction du routage sous Windows **1**
* Ajout de l’[API de statistiques de V2Ray](/configuration/experimental/v2ray-api/)
* Prise en charge de ShadowTLS v2 **2**
* Corrections de bogues et améliorations

**1**:

* Correction d’une fuite DNS due au [fonctionnement normal de la résolution DNS sur les machines à plusieurs interfaces](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) sous Windows
* Vidage du cache DNS de Windows au démarrage et à l’arrêt

**2**:

Voir [Entrant ShadowTLS](/configuration/inbound/shadowtls#version) et [Sortant ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Correction de fuites à la fermeture
* Amélioration de l’écriture WebSocket
* Amélioration de l’écriture des réponses de TProxy
* Amélioration du traitement de 4in6
* Correction des modules d’extension de Shadowsocks
* Rétablissement de l’adresse source manquante dans la connexion de transport
* Correction de la connexion du sortant SOCKS5 avec un nom de domaine complet
* Correction de la lecture de l’adresse source dans grpc-go

#### 1.0.5

* Rétablissement de l’adresse source manquante dans la connexion de transport
* Correction de la connexion du sortant SOCKS5 avec un nom de domaine complet
* Correction de la lecture de l’adresse source dans grpc-go

#### 1.1-beta7

* Prise en charge du multiplexage V2Ray et de XUDP pour l’entrant VMess
* Prise en charge de XUDP pour le sortant VMess
* Désactivation par défaut du bit DF sur le sortant direct
* Correction de bogues dans la version 1.1-beta6

#### 1.1-beta6

* Ajout du [sortant URLTest](/configuration/outbound/urltest/)
* Correction de bogues dans la version 1.1-beta5

#### 1.1-beta5

* Affichage des étiquettes de compilation dans la commande version
* Redirection de la page d’accueil de Clash vers l’interface externe
* Transfert de l’implémentation de ShadowsocksR vers Clash
* Utilisation facultative de gVisor **1**
* Refonte autour de miekg/dns
* Refonte du contrôle de la liaison des sockets
* Correction de la compilation avec go1.18
* Correction de store-selected dans Clash
* Correction de la fermeture des connexions gRPC
* Correction de la logique de correspondance des règles de port
* Correction du type de proxy dans l’API Clash

*1*:

L’étiquette de compilation `no_gvisor` est remplacée par `with_gvisor`.

La pile TUN par défaut est désormais system.

#### 1.0.4

* Correction de la fermeture des connexions gRPC
* Correction de la logique de correspondance des règles de port
* Correction du type de proxy dans l’API Clash

#### 1.1-beta4

* Intégration des [modules d’extension Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs et v2ray-plugin
* Ajout du [sortant ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Ajout du [sortant VLESS et de XUDP](/configuration/outbound/vless/)
* Suppression de l’attente de la réponse de négociation TCP de Hysteria
* Correction du client SOCKS4
* Correction de l’entrant Hysteria
* Correction des écritures simultanées

#### 1.0.3

* Correction du client SOCKS4
* Correction de l’entrant Hysteria
* Correction des écritures simultanées

#### 1.1-beta3

* Correction de l’utilisation d’un client TLS personnalisé dans le client HTTP/2
* Correction de bogues dans la version 1.1-beta2

#### 1.1-beta2

* Prise en charge du mode Clash et de sa persistance **1**
* Prise en charge d’ECH et d’uTLS dans les options TLS des sortants **2**
* Correction des requêtes SOCKS4
* Correction du traitement des résultats DNS vides

*1*:

Vous pouvez maintenant changer de mode via l’API Clash et utiliser `store-selected`. Voir [Fonctionnalités expérimentales](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) est une extension de TLS qui permet au client de chiffrer la première partie de son message ClientHello. Voir [TLS#ECH](/configuration/shared/tls/#champs-ech-ech-fields).

uTLS est une version dérivée de « crypto/tls » qui protège contre l’identification par l’empreinte du ClientHello. Voir [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Correction des requêtes SOCKS4
* Correction du traitement des résultats DNS vides

#### 1.1-beta1

* Prise en charge de l’utilisation avec VpnService d’Android **1**
* Prise en charge de TUN pour le sortant WireGuard **2**
* Ajout de la pile TUN système **3**
* Ajout d’un filtre de commentaires pour la configuration **4**
* Ajout d’une option pour rendre facultatif l’en-tête du protocole PROXY
* Prise en charge de la fermeture unidirectionnelle pour smux
* Activation par défaut du bit DF pour UDP **5**
* Passage de la MTU par défaut de TUN à 9 000
* Mise à jour de gVisor à la version 20220905.0

*1*:

Dans les versions précédentes, le RPV Android ne fonctionnait pas lorsque TUN était activé.

Il est maintenant possible d’utiliser TUN sur un RPV et un RPV sur TUN. Voir [Entrant TUN](/configuration/inbound/tun#auto_route).

*2*:

Dans les versions précédentes, le sortant WireGuard reposait sur l’interface virtuelle de gVisor, moins performante.

La prise en charge automatique de l’interface système lui permet d’atteindre les mêmes performances que wireguard-go.

*3*:

Cette pile ne dépend pas de gVisor et offre de meilleures performances dans certains cas.

Sa compatibilité est plus limitée et elle peut être indisponible dans certains environnements.

*4*:

Les fichiers de configuration JSON avec commentaires sont désormais pris en charge.

*5*:

La fragmentation UDP est désormais bloquée par défaut.

La segmentation est désactivée par défaut, notamment dans shadowsocks-libev, shadowsocks-rust et quic-go.

Voir [Champs de connexion](/configuration/shared/dial#udp_fragment) et [Champs d’écoute](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Correction de la correspondance des adresses 4in6 dans ip_cidr
* Correction d’une erreur de format du niveau de journalisation dans l’API Clash
* Correction d’un problème de type de proxy inconnu dans l’API Clash

#### 1.0

* Correction de la reconnexion de WireGuard
* Correction de l’entrant Naive
* Correction du message d’erreur de format JSON
* Correction du traitement du signal de fin de VMess
* Correction d’une erreur de flux Hysteria
* Correction de la fermeture de la socket d’écoute en cas d’échec de proxyproto

#### 1.0-rc1

* Correction de l’écriture des horodatages dans les journaux
* Correction de l’écriture de zéro
* Correction des connexions en parallèle du sortant direct
* Correction des écritures UDP de Trojan
* Correction du routage DNS
* Prise en charge des attributs pour Geosite
* Mise à jour de la documentation des [champs de connexion](/configuration/shared/dial/)

#### 1.0-beta3

* Prise en charge des [entrants chaînés](/configuration/shared/listen#detour)
* Ajout du critère de règle process_path
* Prise en charge de la redirection sous macOS
* Ajout de l’[entrant](/configuration/inbound/shadowtls/) et du [sortant](/configuration/outbound/shadowtls/) ShadowTLS et d’[exemples](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Correction de la recherche de paquets Android pour les comptes autres que celui du propriétaire
* Correction de la condition sur le type de socksaddr
* Correction de l’état des sessions smux
* Réorganisation de la documentation des entrants et des sortants
* Corrections mineures

#### 1.0-beta2

* Ajout de l’option strict_route à l’[entrant TUN](/configuration/inbound/tun#strict_route)
* Prise en charge de packetaddr pour le [sortant VMess](/configuration/outbound/vmess/#packet_encoding)
* Ajout d’une autre implémentation de gRPC plus performante
* Ajout d’une [image Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Correction du remplacement de la destination lors de la détection du protocole

#### 1.0-beta1

* Version initiale

##### 2022/08/26

* Correction du routage IPv6 sous Linux
* Correction de la lecture des messages DNS

##### 2022/08/25

* Utilisation de zero à la place d’auto dans VMess lorsque TLS est activé
* Ajout d’un mécanisme de repli pour ALPN dans Trojan
* Amélioration de la règle ip_cidr
* Correction du format de bind_address
* Correction du traitement des réponses compressées par le proxy HTTP
* Correction du routage des connexions

##### 2022/08/24

* Correction du remplissage dans Naive
* Correction du chemin de recherche sous Unix
* Correction de la fermeture des connexions non duplex
* Prise en charge d’EAB pour ACME
* Correction des fermetures prématurées sous Windows et interception de toutes les erreurs
* Première traduction de la documentation en chinois simplifié (zh-CN)

##### 2022/08/23

* Prise en charge du [transport V2Ray](/configuration/shared/v2ray-transport/) pour VMess et Trojan
* Acceptation des requêtes HTTP en clair par l’entrant Naive, désormais utilisable avec nginx
* Prise en charge du protocole PROXY
* Libération de mémoire après le démarrage
* Analyse de X-Forward-For dans les requêtes HTTP
* Gestion du signal SIGHUP

##### 2022/08/22

* Ajout d’un réglage de stratégie pour chaque [serveur DNS](/configuration/dns/server/)
* Ajout de l’adresse de liaison aux options des sortants

##### 2022/08/21

* Ajout du [sortant Tor](/configuration/outbound/tor/)
* Ajout du [sortant SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Tentative d’extraction de l’adresse IP du champ FQDN de socksaddr
* Correction de la lecture des paquets sous Android 12
* Correction du routage sur certains appareils Android
* Amélioration de la recherche de processus sous Linux
* Correction de l’écriture de la requête d’authentification SOCKS5 par nom d’utilisateur et mot de passe
* Désactivation de la liaison à une interface pour les connexions à destination d’une adresse privée
* Ajout d’un [mécanisme de repli pour les connexions Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Ajout de l’[entrant](/configuration/inbound/hysteria/) et du [sortant](/configuration/outbound/hysteria/) Hysteria
* Ajout d’un [émetteur de certificats TLS ACME](/configuration/shared/tls/)
* Possibilité de lire la configuration à partir de l’entrée standard (-c stdin)
* Mise à jour de gVisor à la version 20220815.0

##### 2022/08/18

* Correction de la recherche de processus avec la pile lwIP
* Correction d’un arrêt inattendu du serveur Shadowsocks
* Correction d’un arrêt inattendu de TUN sous Darwin
* Correction de l’écriture des journaux dans un fichier

##### 2022/08/17

* Amélioration des transports DNS asynchrones

##### 2022/08/16

* Ajout du critère ip_version aux règles de routage et aux règles DNS
* Ajout du sortant [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Prise en charge des règles portant sur l’UID, l’utilisateur Android et le paquet dans le routage [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Correction des écritures DNS simultanées

##### 2022/08/12

* Amélioration des performances
* Ajout de l’option UoT au sortant [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Ajout de l’option UoT au sortant [Shadowsocks](/configuration/outbound/shadowsocks/) et prise en charge d’UoT par tous les entrants

##### 2022/08/10

* Ajout d’un entrant [Naive](/configuration/inbound/naive/) complet
* Correction par iKirby de l’option de serveur DNS par défaut [#9]

##### 2022/08/09

Aucun changement n’a été consigné avant cette date.

[#9]: https://github.com/SagerNet/sing-box/pull/9
