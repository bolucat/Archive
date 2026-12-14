---
title: Registro de cambios
---

#### 1.15.0-beta.1

* Agregar soporte para el cliente y el servidor IKEv2 **1**
* Mejorar la interoperabilidad del cliente MASQUE **2**
* Correcciones y mejoras

**1**:

Los nuevos endpoints [Cliente IKEv2](/configuration/endpoint/ikev2-client/) y [Servidor IKEv2](/configuration/endpoint/ikev2-server/) permiten establecer conexiones VPN mediante IKEv2/IPsec. El nuevo [servidor DNS IKEv2](/configuration/dns/server/ikev2/) usa la configuración DNS del servidor VPN.

**2**:

El [cliente MASQUE](/configuration/endpoint/masque-client/) ahora admite direcciones de túnel estáticas y nuevas opciones de protocolo para funcionar con más servidores.

#### 1.15.0-alpha.18

* Agregar soporte de reautenticación para el endpoint Tailscale **1**
* Correcciones y mejoras

**1**:

Ahora puedes volver a autenticar un endpoint [Tailscale](/configuration/endpoint/tailscale/) desde los clientes gráficos, el Dashboard o `sing-box api tailscale reauthenticate` sin cerrar la sesión.

#### 1.14.9

* iOS/tvOS: Rechazar `tun.loopback_address` en compilaciones de App Store
* Correcciones y mejoras

#### 1.15.0-alpha.17

* Actualizar tailscale a v1.106.3
* Correcciones y mejoras

#### 1.14.8

* Correcciones y mejoras

#### 1.15.0-alpha.16

* Correcciones y mejoras

#### 1.14.7

* Correcciones y mejoras

#### 1.15.0-alpha.15

* Correcciones y mejoras

#### 1.14.6

* Correcciones y mejoras

#### 1.15.0-alpha.14

* Eliminar el soporte para go1.25 **1**
* Corregir el conflicto entre el paquete del cliente de escritorio para Linux y el de la CLI **2**
* Actualizar quic-go a v0.66.0
* Actualizar tailscale a v1.106.1
* Correcciones y mejoras

**1**:

Debido a dificultades de mantenimiento, sing-box 1.15.0 requiere al menos Go 1.26.11 para compilarse.

**2**:

El paquete del [cliente de escritorio](/clients/desktop/) para Linux (`SFL`) cambió de nombre de `sing-box` a `sfl` y ya no instala `/usr/bin/sing-box`. Si ya usas SFL, elimina el paquete anterior `sing-box` una sola vez antes de instalar el nuevo. Se conservan los datos del daemon en `/var/lib/sing-box-daemon`.

#### 1.14.5

* Actualizar NaiveProxy a 154.0.8037.49-2
* Corregir el conflicto entre el paquete del cliente de escritorio para Linux y el de la CLI **1**
* Correcciones y mejoras

**1**:

El paquete del [cliente de escritorio](/clients/desktop/) para Linux (`SFL`) cambió de nombre de `sing-box` a `sfl` y ya no instala `/usr/bin/sing-box`. Si ya usas SFL, elimina el paquete anterior `sing-box` una sola vez antes de instalar el nuevo. Se conservan los datos del daemon en `/var/lib/sing-box-daemon`.

#### 1.15.0-alpha.13

* Correcciones y mejoras

#### 1.14.4

* Correcciones y mejoras

#### 1.15.0-alpha.12

* Correcciones y mejoras

#### 1.15.0-alpha.11

* Correcciones y mejoras

#### 1.14.3

* Correcciones y mejoras

#### 1.15.0-alpha.10

* Correcciones y mejoras

#### 1.15.0-alpha.9

* Actualizar NaiveProxy a 154.0.8037.49-2
* Correcciones y mejoras

#### 1.15.0-alpha.8

* Agregar los elementos de regla `dns_server_address` y `dns_search_domain` **1**
* Correcciones y mejoras

**1**:

Permiten verificar las direcciones de servidor y los dominios de búsqueda que los servidores DNS obtienen del sistema, de DHCP o de una VPN.

Consulta [Regla de enrutamiento](/configuration/route/rule/#dns_server_address) y [Regla DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Correcciones y mejoras

#### 1.15.0-alpha.7

* Agregar soporte para el cliente y el servidor MASQUE **1**
* Agregar soporte para HTTP/2, HTTP/3 y UDP en el proxy HTTP **2**
* Agregar la fijación de certificados completos en TLS **3**
* Correcciones y mejoras

**1**:

Los nuevos endpoints [Cliente MASQUE](/configuration/endpoint/masque-client/) y [Servidor MASQUE](/configuration/endpoint/masque-server/) permiten usar un proxy IP sobre HTTP (CONNECT-IP). Admiten HTTP/1.1, HTTP/2 y HTTP/3, la asignación de direcciones y el anuncio de rutas. Pueden usar la pila de red interna o una interfaz TUN del sistema.

**2**:

Se reescribió el proxy HTTP. Ahora los entrantes y salientes HTTP admiten HTTP/2, HTTP/3 y el envío de tráfico UDP mediante CONNECT-UDP.

De forma predeterminada, los salientes HTTP ahora usan HTTP/2 y cambian automáticamente a HTTP/1.1 si es necesario. Las configuraciones que usan `path` o el encabezado `Host` siguen usando HTTP/1.1. Puedes habilitar HTTP/3 con la opción `version`.

El término “MASQUE VPN” suele referirse a CONNECT-IP. La combinación de CONNECT y CONNECT-UDP es una ampliación de las funciones del proxy HTTP. El IETF denomina [MASQUE](https://datatracker.ietf.org/wg/masque/about/) al conjunto de CONNECT-UDP y CONNECT-IP. El método CONNECT tradicional para el tráfico TCP no es en sí mismo un protocolo MASQUE.

Consulta [Entrante HTTP](/configuration/inbound/http/) y [Saliente HTTP](/configuration/outbound/http/).

**3**:

Las nuevas opciones de TLS `certificate_sha256` y `client_certificate_sha256` permiten fijar el hash SHA-256 del certificado completo y complementan las opciones de fijación de claves públicas existentes.

Consulta [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Correcciones y mejoras

#### 1.15.0-alpha.5

* Agregar soporte para Tailcat **1**
* Correcciones y mejoras

**1**:

[Tailcat](https://github.com/tailscale/tailcat) es el plano de datos de Tailscale sin su plano de control. Usa túneles WireGuard punto a punto que se establecen mediante DERP y admiten el cruce de NAT.

Consulta [Entrante Tailcat](/configuration/inbound/tailcat/) y [Saliente Tailcat](/configuration/outbound/tailcat/).

El servicio DERP puede verificar los clientes Tailcat mediante las nuevas opciones `verify_client_inbound` y `verify_client_key`. Consulta [Servicio DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Correcciones y mejoras

#### 1.14.1

* Correcciones y mejoras

#### 1.15.0-alpha.3

* Mejorar considerablemente el rendimiento de TUN con una nueva pila TCP/IP **1**
* Correcciones y mejoras

**1**:

Desde 1.15.0, sing-tun usa su propia pila TCP/IP, con mejoras sustanciales respecto a todas las implementaciones anteriores en rendimiento máximo, eficiencia energética y uso de memoria. Elimina la opción `stack` para usarla.

La opción `stack` está obsoleta y se eliminará en sing-box 1.17.0. Consulta [Migración](/migration/#migrar-la-pila-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Implementar todas las funciones de `auto_redirect` en Android **1**
* Agregar la opción de endpoint `on_demand` **2**
* Agregar almacenamiento en búfer para las escrituras en el archivo de caché **3**
* Correcciones y mejoras

**1**:

En Android ya puedes usar todas las funciones de `auto_redirect` a través del servicio root del cliente gráfico o una shell con privilegios de root.

Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Permite desconectar el endpoint cuando sea necesario.

Consulta [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Cliente OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) y [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Consulta [Archivo de caché](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Cambios importantes desde 1.13:

* Los clientes de iOS y tvOS están disponibles de nuevo en [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Agregar soporte para el cliente y el servidor OpenVPN **2**
* Agregar soporte para el cliente OpenConnect **3**
* Agregar soporte para el protocolo Snell **4**
* Agregar el reenvío de capa 3 y el saliente bridge **5**
* Agregar soporte para espacios de nombres de red **6**
* Presentamos el servicio de API de sing-box, el Dashboard y el control remoto **7**
* Agregar el comando `api` **8**
* Agregar los servicios USB/IP **9**
* Agregar el servicio Hysteria Realm y la compatibilidad con el cruce de NAT en Hysteria2 **10**
* Agregar a Hysteria2 la imitación de la huella QUIC de Chrome, el perfil BBR, la aleatorización del intervalo entre saltos y la ofuscación gecko **11**
* Agregar la acción de regla DNS `evaluate`, los campos de coincidencia de respuestas y la evaluación en paralelo de respuestas DNS **12**
* `ip_version` y `query_type` ahora también se aplican a las consultas DNS internas **13**
* Corregir el comportamiento indefinido de la coincidencia de conjuntos de reglas **14**
* Agregar una caché DNS optimista **15**
* Agregar opciones de tiempo de espera para las consultas DNS **16**
* Agregar un servidor DNS mDNS y el elemento de regla DNS `preferred_by` **17**
* Agregar los elementos de regla `source_mac_address` y `source_hostname` **18**
* Permitir personalizar el modo DNS de TUN e interceptar de manera predeterminada las consultas DNS de la interfaz **19**
* Agregar nuevas opciones de UDP NAT **20**
* Agregar soporte para `sniff` en la coincidencia previa **21**
* Unificar el cliente HTTP **22**
* Unificar los parámetros de HTTP/2 y QUIC **23**
* Adaptar la implementación de ACME al sistema de proveedores de certificados **24**
* Agregar los proveedores de certificados Cloudflare Origin CA y Tailscale **25**
* Agregar suplantación de TLS **26**
* Agregar los motores TLS de Windows y Apple y el motor HTTP de Apple **27**
* Agregar el servidor SSH de Tailscale y la compatibilidad con Taildrop **28**
* Agregar soporte para JSON Schema **29**
* Permitir el uso de varias etiquetas y de `initial_path` en los conjuntos de reglas **30**
* Agregar el elemento `package_name_regex` a las reglas de enrutamiento, a las reglas DNS y a las reglas headless
* Agregar los elementos de regla DNS `query_client_subnet` y `query_dnssec` y la opción `remove_client_subnet` para las acciones de reglas DNS
* Agregar opciones de algoritmos de cifrado, MAC e intercambio de claves al saliente SSH
* Agregar el entrante cloudflared
* Agregar las opciones `include_mac_address` y `exclude_mac_address` de TUN
* Agregar la opción `handshake_timeout` de TLS
* Agregar las opciones `listen_port` y `accept_search_domain` de Tailscale
* Conservar los comentarios al aplicar formato
* Eliminar las [funciones obsoletas](/deprecated/) según lo acordado
* Presentamos [sing-box for Desktop](/clients/desktop/) para Windows y Linux **31**
* Agregar una versión para iOS con jailbreak **32**
* Apple/Android/Escritorio: Agregar autocompletado al editor JSON, informes de consumo energético, cifrado al exportar informes y mejoras en el actualizador
* Agregar los canales de distribución beta, testing y oldstable para los paquetes de Linux y Docker **33**
* Eliminar el soporte para go1.24 **34**
* Actualizar quic-go a v0.61.0
* Actualizar gVisor a 20260727.0
* Actualizar Tailscale a v1.102.1
* Actualizar uTLS a v1.8.7
* Actualizar NaiveProxy a v150.0.7871.63-2

**1**:

Los clientes de las plataformas de Apple se migraron a una nueva cuenta de desarrollador de Apple. Los clientes de iOS y tvOS ya están disponibles de nuevo en App Store como sing-box MT. Si usas la versión anterior de App Store (sing-box VT), debes instalar la nueva aplicación.

Debido a restricciones en los permisos de la aplicación, SFM ya no está disponible en App Store para macOS. Usa la [versión independiente](/clients/apple/#descarga-versión-independiente-para-macos). Los perfiles y la configuración de la aplicación anterior no se transfieren automáticamente. Consulta [Migración](/migration/#migrar-los-datos-del-cliente-independiente-de-macos-migrate-the-macos-standalone-client-data).

**2**:

Los nuevos endpoints [Cliente OpenVPN](/configuration/endpoint/openvpn-client/) y [Servidor OpenVPN](/configuration/endpoint/openvpn-server/) son compatibles con los clientes y servidores OpenVPN estándar. Admiten el modo de clave estática, cifrados y algoritmos de resumen heredados, verificaciones de certificados compatibles con OpenVPN y opciones de direccionamiento del túnel, cálculo del MSS, ventanas de protección contra repeticiones, temporizadores y renegociación de TLS. El nuevo [servidor DNS OpenVPN](/configuration/dns/server/openvpn/) usa las opciones DNS que envían los servidores OpenVPN. Los clientes gráficos de sing-box y el [Dashboard](https://github.com/SagerNet/sing-box-dashboard) permiten la autenticación interactiva del cliente.

**3**:

El nuevo endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) admite servidores VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure y Juniper Network Connect. Ofrece inicio de sesión único (SSO) para AnyConnect, reutilización de sesiones de autenticación, autenticación con tokens Bearer de OIDC, compresión de AnyConnect y verificación de host de Fortinet mediante [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). El nuevo [servidor DNS OpenConnect](/configuration/dns/server/openconnect/) usa los resolvedores de DNS dividido que envía el servidor. Los clientes gráficos de sing-box y el [Dashboard](https://github.com/SagerNet/sing-box-dashboard) permiten la autenticación interactiva.

**4**:

Surge considera que mantener cerrado el código de [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) y limitar su difusión permite que pase inadvertido, pero en 2026 eso ya es imposible. Snell aún tiene ventajas frente a otros protocolos de tráfico aleatorio, como la multiplexación con semántica TCP completa y la diversidad de características del tráfico. Por eso, en vez de reinventar la rueda, [lo implementamos en Go](https://github.com/SagerNet/sing-snell) con todas las funciones salvo el proxy QUIC de la versión 5, un comportamiento lo más parecido posible al de la implementación oficial y un rendimiento al menos equivalente.

Consulta [Entrante Snell](/configuration/inbound/snell/) y [Saliente Snell](/configuration/outbound/snell/).

**5**:

Gracias a la compatibilidad con el proxy ICMP introducida en sing-box 1.13.0, ahora se puede reenviar el tráfico TCP y UDP de los entrantes de capa 3 (TUN, WireGuard y Tailscale) directamente a los endpoints WireGuard y Tailscale en esa misma capa, sin conversión de la capa 3 a la 4.

El nuevo saliente [`bridge`](/configuration/outbound/bridge/) es el equivalente de `direct` en la capa 3. Reenvía el tráfico de capa 3 (TCP, UDP e ICMP) de una interfaz TUN u otros endpoints de esa capa directamente a través de una interfaz de red. Requiere privilegios y funciona en Linux, macOS, Windows (mediante WinDivert), Android con acceso root y iOS con jailbreak. También admite el elemento de regla de enrutamiento [`preferred_by`](/configuration/route/rule/#preferred_by).

Consulta [Coincidencia previa](/configuration/shared/pre-match/).

**6**:

La nueva opción [`network_namespaces`](/configuration/network-namespace/) define espacios de nombres de red de Linux para entrantes y salientes. Puedes hacer referencia a ellos por su etiqueta desde el nuevo campo [`netns`](/configuration/inbound/tun/#netns) de TUN y desde los campos `netns` ya disponibles en [Escucha](/configuration/shared/listen/#netns) y [Marcación](/configuration/shared/dial/#netns).

El tipo [`unshare`](/configuration/network-namespace/unshare/) crea el espacio de nombres al iniciar sin requerir privilegios de root. De esta forma, sing-box puede ofrecer una interfaz TUN (con `auto_route` y `auto_redirect`) sin privilegios de root dentro de un espacio de nombres al que puedes ingresar con `nsenter`.

**7**:

El nuevo [servicio de API de sing-box](/configuration/service/api/) es un servidor gRPC para monitorear y controlar la instancia de sing-box en ejecución. Ofrece la misma interfaz que usan localmente los clientes gráficos, con acceso al estado del servicio, los registros, los grupos de salientes (selección y pruebas de URL), el modo Clash, el seguimiento de conexiones y herramientas como las pruebas de calidad de red, las pruebas STUN y las operaciones de Tailscale. La opción [`dashboard`](/configuration/service/api/#dashboard) también permite descargar, actualizar y servir [sing-box-dashboard](/configuration/service/api/#dashboard) directamente desde el mismo puerto de escucha.

Los clientes gráficos permiten controlar instancias remotas de sing-box que ejecuten el servicio de API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) es un nuevo cliente web de este servicio que ofrece una experiencia casi idéntica a la de los clientes gráficos. Hay una instancia pública en <http://sing-box-dashboard.sagernet.org> (acceso directo en dash.sing-box.app).

**8**:

El nuevo comando `sing-box api` es un cliente de línea de comandos del [servicio de API](/configuration/service/api/) que ofrece las mismas operaciones que los clientes gráficos y el Dashboard.

**9**:

Los nuevos servicios [Servidor USB/IP](/configuration/service/usbip-server/) y [Cliente USB/IP](/configuration/service/usbip-client/) permiten exportar e importar dispositivos USB mediante el protocolo [USB/IP](https://usbip.sourceforge.net/). Se basan en [sing-usbip](https://github.com/SagerNet/sing-usbip), que agrega la conexión en caliente y mantiene la interoperabilidad con USB/IP estándar. Para exportar los dispositivos locales seleccionados en la configuración (`provider: default`) se usa la CLI en Linux, Windows y macOS con privilegios elevados. En macOS también se requiere una compilación con CGO y que la protección de integridad del sistema esté deshabilitada. Con `provider: dynamic`, los clientes gráficos o el [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) proporcionan los dispositivos en tiempo de ejecución a través del servicio de API.

**10**:

El nuevo [servicio Hysteria Realm](/configuration/service/hysteria-realm/) sirve de punto de encuentro para el cruce de NAT de Hysteria2. Los servidores Hysteria2 situados detrás de una NAT se registran en el realm mediante el nuevo campo [`realm`](/configuration/inbound/hysteria2/#realm) del entrante. Los clientes se conectan a ellos a través del realm mediante el nuevo campo [`realm`](/configuration/outbound/hysteria2/#realm) del saliente. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) limita las conexiones del realm a una sola versión de IP y [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mantiene una asignación de puertos UDP en la puerta de enlace local mediante UPnP o NAT-PMP.

**11**:

Las conexiones del cliente Hysteria2 imitan ahora de manera predeterminada la negociación QUIC de Chrome, lo que dificulta identificar el tráfico por la huella de la negociación. Como Chrome no anuncia compatibilidad con Ed25519, la negociación fallará con servidores que usen certificados Ed25519. Consulta [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

También se agregan [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) y [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max), así como `gecko`, un nuevo tipo de ofuscación del tráfico QUIC que se suma a `salamander` y permite configurar [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) y [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Los campos de coincidencia de respuestas ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) y [`response_extra`](/configuration/dns/rule/#response_extra)) verifican la respuesta DNS evaluada. Se habilitan con el nuevo campo [`match_response`](/configuration/dns/rule/#match_response) y reciben sus valores de una acción de regla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) anterior. Una acción [`respond`](/configuration/dns/rule_action/#respond) también puede devolver directamente la respuesta evaluada.

`evaluate` permite asignar un valor de `tag` a cada respuesta para mantener varias respuestas evaluadas a la vez y seleccionar una mediante reglas `match_response` etiquetadas. El nuevo campo [`race`](/configuration/dns/rule_action/#race) permite evaluar en paralelo las reglas que dependen de la respuesta. Se aplica la primera que coincida y se cancelan las consultas restantes. La opción `speculative` permite iniciar consultas `evaluate` y `route` mientras se resuelven las reglas que compiten entre sí.

Quedan obsoletos los campos heredados de filtrado de direcciones en las reglas DNS (`ip_cidr` o `ip_is_private` sin `match_response`), la opción heredada `strategy` de las acciones de reglas DNS y el elemento heredado `rule_set_ip_cidr_accept_empty` de las reglas DNS. Los tres se eliminarán en sing-box 1.16.0. Consulta [Migración](/migration/#migrar-los-campos-de-filtrado-de-direcciones-a-coincidencia-de-respuestas-migrate-address-filter-fields-to-response-matching).

**13**:

Los campos `ip_version` y `query_type` de las reglas DNS y `query_type` de los conjuntos de reglas referenciados se aplican ahora cada vez que se evalúan las reglas DNS. Esto incluye la resolución interna de dominios sin un servidor DNS específico, por ejemplo, mediante una acción de regla de enrutamiento `resolve` sin `server`. Ya no se pueden combinar estos campos en una misma configuración DNS con ninguno de los campos heredados que se declaran obsoletos en **12**. Si se combinan, se rechaza la configuración al iniciar. Consulta [Migración](/migration/#cambios-de-comportamiento-de-ip_version-y-query_type-en-reglas-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Hasta ahora se decía que la coincidencia de conjuntos de reglas era combinada, es decir, que los campos de las reglas del conjunto se integraban en la regla que hacía referencia a él. Esa descripción solo resulta intuitiva si el conjunto contiene una única regla `default` sin `invert`. La coincidencia combinada se limita ahora a ese caso. Cualquier otro conjunto referenciado se evalúa como `other field` y basta con que una de sus reglas coincida por sí sola. En los casos corregidos, el comportamiento anterior era en la práctica indefinido, poco intuitivo y difícil de entender. Por eso consideramos que el cambio solo rompe la compatibilidad de aquellas configuraciones que funcionaban sin que su autor supiera por qué.

**15**:

La caché DNS optimista devuelve de inmediato una respuesta vencida mientras la actualiza en segundo plano, lo que reduce los picos de latencia de las consultas repetidas. Se habilita con [`optimistic`](/configuration/dns/#optimistic) en las opciones DNS y se puede conservar entre reinicios con la nueva opción [`store_dns`](/configuration/experimental/cache-file/#store_dns) del archivo de caché. El campo [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) también permite configurarla por consulta en las acciones de reglas DNS y en la acción de regla de enrutamiento `resolve`.

Quedan obsoletas la opción DNS `independent_cache` y la opción `store_rdrc` del archivo de caché (reemplazada por `store_dns`). Ambas se eliminarán en sing-box 1.16.0. Consulta [Migración](/migration/#migrar-la-caché-dns-independiente-migrate-independent-dns-cache).

**16**:

Se agrega [`dns.timeout`](/configuration/dns/#timeout), que se puede modificar para cada consulta mediante la [acción de regla DNS](/configuration/dns/rule_action/#timeout) y la [acción de regla de enrutamiento `resolve`](/configuration/route/rule_action/#timeout). También se agrega el campo `timeout` a [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

El nuevo [servidor DNS mDNS](/configuration/dns/server/mdns/) envía consultas por multidifusión en la red local. El [servidor DNS local](/configuration/dns/server/local/) predeterminado también resuelve `*.local.` y las zonas de resolución inversa de direcciones IPv4 e IPv6 de enlace local. La nueva opción [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) permite responder a las consultas de nombres de host de una sola etiqueta mediante el [resolvedor de vecinos](/configuration/shared/neighbor/).

El nuevo elemento de regla DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) coincide con los dominios que los servidores DNS indicados consideran nombres preferentes. Los tipos de servidor compatibles son `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` y `resolved`.

**18**:

Nuevos elementos de regla para identificar dispositivos de la LAN por su dirección MAC y nombre de host mediante la [resolución de vecinos](/configuration/shared/neighbor/). Disponibles en Linux y macOS y en los clientes gráficos de Android y macOS.

Consulta [Regla de enrutamiento](/configuration/route/rule/#source_mac_address) y [Regla DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Se agregan [`dns_mode`](/configuration/inbound/tun/#dns_mode) y [`dns_address`](/configuration/inbound/tun/#dns_address) al entrante TUN. El modo predeterminado `hijack` ahora configura el DNS de la interfaz mediante los mecanismos nativos de cada plataforma (`systemd-resolved` en Linux y DNS por interfaz en Windows y Apple). También intercepta las consultas DNS en el sistema mediante una regla de `iproute2` en Linux, DNAT de nftables si se habilita `auto_redirect` y filtros WFP en Windows si se habilita `strict_route`.

**20**:

Los nuevos campos [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) y [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) de [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) permiten configurar la asignación y el filtrado de NAT y el número máximo de sesiones UDP NAT para los entrantes TUN y TProxy y el endpoint WireGuard.

**21**:

La acción `sniff` ya funciona en la coincidencia previa de las conexiones UDP.

Consulta [Coincidencia previa](/configuration/shared/pre-match/#sniff).

**22**:

La nueva opción de nivel superior [`http_clients`](/configuration/shared/http-client/) define clientes HTTP reutilizables con parámetros de motor, versión, marcación, TLS, HTTP/2 y QUIC. Los componentes que realizan solicitudes HTTP salientes (conjuntos de reglas remotos, proveedores de certificados ACME y Cloudflare Origin CA y `verify_client_url` de DERP) ahora aceptan un objeto de cliente HTTP definido en el propio componente o la etiqueta de una entrada de `http_clients`. Esto reemplaza los campos de marcación y TLS que antes se definían en cada componente.

[`route.default_http_client`](/configuration/route/#default_http_client) selecciona el cliente predeterminado para los conjuntos de reglas remotos. El comportamiento anterior de recurrir al saliente predeterminado si `http_clients` está totalmente vacío queda obsoleto y se eliminará en sing-box 1.16.0 junto con la opción heredada `download_detour` de los conjuntos de reglas remotos.

**23**:

Los salientes basados en QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) y [TUIC](/configuration/outbound/tuic/)) y los clientes HTTP que usan HTTP/2 o HTTP/3 ahora comparten los parámetros de [HTTP/2](/configuration/shared/http2/) y [QUIC](/configuration/shared/quic/).

Los campos de ajuste `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` y `disable_mtu_discovery` de Hysteria v1 quedan obsoletos y se eliminarán en sing-box 1.16.0.

**24**:

Las opciones de ACME integradas en TLS quedan obsoletas. Las reemplaza el sistema de [proveedores de certificados](/configuration/shared/certificate-provider/), al que se hace referencia mediante el nuevo campo TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). El proveedor [ACME](/configuration/shared/certificate-provider/acme/) incorpora las opciones `account_key`, `key_type`, `profile` (incluidos los certificados para direcciones IP) y `http_client`. Los proveedores del [desafío DNS-01](/configuration/shared/dns01_challenge/) incorporan las opciones `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` y `override_domain`. Consulta [Migración](/migration/#migrar-acme-en-línea-al-proveedor-de-certificados-migrate-inline-acme-to-certificate-provider).

**25**:

Consulta [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) y [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Se agregaron los campos [`spoof`](/configuration/shared/tls/#spoof) y [`spoof_method`](/configuration/shared/tls/#spoof_method) de TLS saliente y los campos [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) y [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) de las acciones de reglas de enrutamiento. Al habilitar esta función, antes de la negociación real se envía un ClientHello falso con un SNI permitido para engañar a los dispositivos intermedios que filtran por SNI. En Linux y macOS se requieren `CAP_NET_RAW` y `CAP_NET_ADMIN` o acceso root. En Windows se requieren privilegios de administrador y no se admite ARM64.

**27**:

El nuevo valor `windows` de la opción [`engine`](/configuration/shared/tls/#engine) de TLS saliente delega la negociación TLS en Schannel a través de SSPI en Windows a partir de la compilación 17763.

El nuevo valor `apple` de la opción `engine` de TLS saliente delega la negociación TLS en `Network.framework`. El nuevo valor `apple` de la [opción `engine` del cliente HTTP](/configuration/shared/http-client/#engine) dirige las solicitudes HTTP a través de `NSURLSession`.

**28**:

El nuevo campo [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) inicia un servidor SSH de Tailscale en el puerto 22 de la tailnet. La lista de control de acceso (ACL) de SSH de la consola de administración de Tailscale controla el acceso.

Los endpoints [Tailscale](/configuration/endpoint/tailscale/) ahora también admiten [Taildrop](https://tailscale.com/kb/1106/taildrop). Los archivos recibidos se guardan en el directorio configurado mediante [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Puedes enviar y administrar archivos desde los clientes gráficos, el Dashboard o el comando `sing-box api`.

**29**:

sing-box ahora ofrece un [JSON Schema](/configuration/schema/) para su configuración, lo que permite el autocompletado y la validación en editores compatibles. El nuevo campo de nivel superior `$schema` permite seleccionar el esquema publicado con la documentación. El nuevo comando `sing-box schema` genera un esquema que coincide con el binario actual y sus etiquetas de compilación.

**30**:

El campo [`tag`](/configuration/rule-set/#tag) de los conjuntos de reglas ahora admite una lista de etiquetas para definir a la vez varios conjuntos que comparten las demás opciones. Cada etiqueta reemplaza el marcador `{tag}` en `path` o `url`. La nueva opción [`initial_path`](/configuration/rule-set/#initial_path) proporciona el contenido inicial de los conjuntos de reglas remotos.

**31**:

El nuevo cliente [sing-box for Desktop](/clients/desktop/) ofrece una experiencia equivalente a la de los demás clientes gráficos estándar de sing-box. Está disponible para Windows 10 o posterior (x64, x86 y arm64) y Linux (x64, arm64 y armv7l) y se distribuye a través de [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Ya está disponible una nueva compilación del cliente de iOS [sing-box for Apple](/clients/apple/) para dispositivos con jailbreak. Se distribuye en [GitHub Releases](https://github.com/SagerNet/sing-box/releases) como paquete `.deb` para iOS 15.0 o posterior con jailbreak de tipo rootless (`SFI-iphoneos-arm64.deb`). A diferencia de las versiones de App Store y TestFlight, permite ejecutar un [servidor SSH de Tailscale](/configuration/endpoint/tailscale/#ssh_server) en el dispositivo y admite la [coincidencia por proceso](/configuration/route/rule/#process_name) en las reglas de enrutamiento y DNS.

**33**:

Los paquetes de Linux y las imágenes de Docker se publican ahora en cuatro canales de distribución, `sing-box` y `latest` (versión estable), `sing-box-beta` y `latest-beta` (versión preliminar de la rama estable), `sing-box-testing` y `latest-testing` (rama de pruebas) y `sing-box-oldstable` y `latest-oldstable` (rama estable anterior).

**34**:

Debido a dificultades de mantenimiento, sing-box 1.14.0 requiere al menos Go 1.25 para compilarse.

#### 1.14.0-rc.5

* Correcciones y mejoras

#### 1.13.21

* Correcciones y mejoras

#### 1.14.0-rc.4

* Correcciones y mejoras

#### 1.13.20

* Correcciones y mejoras

#### 1.14.0-rc.2

* Migrar los clientes de plataformas Apple a una nueva cuenta de desarrollador de Apple **1**
* Correcciones y mejoras

**1**:

El cliente independiente de macOS no hereda los perfiles ni la configuración. Consulta [Migración](/migration/#migrar-los-datos-del-cliente-independiente-de-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Correcciones y mejoras

#### 1.13.19

* Correcciones y mejoras

#### 1.14.0-beta.16

* Correcciones y mejoras

#### 1.14.0-beta.15

* Agregar el comando `api` **1**
* Agregar soporte para Taildrop **2**
* Agregar la opción `listen_port` al endpoint Tailscale
* Correcciones y mejoras

**1**:

El nuevo comando `sing-box api` es un cliente de línea de comandos del [servicio de API](/configuration/service/api/) que ofrece las mismas operaciones que los clientes gráficos y el Dashboard.

**2**:

Los endpoints [Tailscale](/configuration/endpoint/tailscale/) ahora admiten [Taildrop](https://tailscale.com/kb/1106/taildrop), la función de Tailscale para compartir archivos. Los archivos recibidos se guardan en el directorio configurado mediante la nueva opción [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` de manera predeterminada). Puedes enviar y administrar archivos desde los clientes gráficos, el Dashboard o el nuevo comando `sing-box api`.

#### 1.14.0-beta.14

* Correcciones y mejoras

#### 1.13.18

* Actualizar naiveproxy a v150.0.7871.63-1
* Correcciones y mejoras

#### 1.14.0-beta.10

* Correcciones y mejoras

#### 1.14.0-beta.7

* Agregar a Hysteria2 la imitación de la huella QUIC de Chrome **1**
* Actualizar quic-go a v0.61.0
* Actualizar tailscale a v1.102.1
* Actualizar gvisor a 20260727.0
* Correcciones y mejoras

**1**:

Las conexiones del cliente Hysteria2 imitan ahora de manera predeterminada la negociación QUIC de Chrome, lo que dificulta identificar el tráfico por la huella de la negociación. Como Chrome no anuncia compatibilidad con Ed25519, la negociación fallará con servidores que usen certificados Ed25519. Consulta [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Eliminar los metadatos del cliente de las solicitudes AnyTLS de manera predeterminada **1**
* Actualizar naiveproxy a v150.0.7871.63-1
* Correcciones y mejoras

**1**:

Descubrimos que la implementación del cliente AnyTLS envía metadatos que **el servidor de código abierto no usa**. Según algunos informes, hay proveedores que los usan para elaborar perfiles de los usuarios y discriminarlos. Ahora dejamos esos campos vacíos de manera predeterminada y puedes personalizarlos. Consulta [Metadatos del cliente AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Eliminar los metadatos del cliente de las solicitudes AnyTLS de manera predeterminada **1**
* Correcciones y mejoras

**1**:

Descubrimos que la implementación del cliente AnyTLS envía metadatos que **el servidor de código abierto no usa**. Según algunos informes, hay proveedores que los usan para elaborar perfiles de los usuarios y discriminarlos. Ahora dejamos esos campos vacíos de manera predeterminada y puedes personalizarlos. Consulta [Metadatos del cliente AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Correcciones y mejoras

#### 1.13.15

* Correcciones y mejoras

#### 1.14.0-beta.2

* Agregar soporte para [JSON Schema](/configuration/schema/) **1**
* Correcciones y mejoras

**1**:

sing-box ahora ofrece un JSON Schema para su configuración, lo que permite el autocompletado y la validación en editores compatibles. El nuevo campo de nivel superior `$schema` permite seleccionar el esquema publicado con la documentación. El nuevo comando `sing-box schema` genera un esquema que coincide con el binario actual y sus etiquetas de compilación.

También mejoramos el editor JSON de los clientes gráficos para macOS, Android, Windows y Linux y agregamos autocompletado basado en esquemas.

#### 1.14.0-beta.1

* Corregir el comportamiento indefinido de la coincidencia de conjuntos de reglas **1**
* Agregar soporte para la evaluación en paralelo de respuestas DNS **2**
* Correcciones y mejoras

**1**:

Hasta ahora se decía que la coincidencia de conjuntos de reglas era combinada, es decir, que los campos de las reglas del conjunto se integraban en la regla que hacía referencia a él. Esa descripción solo resulta intuitiva si el conjunto contiene una única regla `default` sin `invert`. La coincidencia combinada se limita ahora a ese caso. Cualquier otro conjunto referenciado se evalúa como `other field` y basta con que una de sus reglas coincida por sí sola. En los casos corregidos, el comportamiento anterior era en la práctica indefinido, poco intuitivo y difícil de entender. Por eso consideramos que el cambio solo rompe la compatibilidad de aquellas configuraciones que funcionaban sin que su autor supiera por qué.

**2**:

La acción [`evaluate`](/configuration/dns/rule_action/#evaluate) ya permite asignar un valor de `tag` a cada respuesta para mantener varias respuestas evaluadas a la vez y seleccionar una mediante reglas [`match_response`](/configuration/dns/rule/#match_response) etiquetadas. El nuevo campo [`race`](/configuration/dns/rule_action/#race) permite evaluar en paralelo las reglas que dependen de la respuesta. Se aplica la primera que coincida y se cancelan las consultas restantes. La nueva opción `speculative` permite iniciar consultas `evaluate` y `route` mientras se resuelven las reglas que compiten entre sí. Esto reduce la latencia, aunque es posible que algunas consultas no lleguen a usarse.

#### 1.14.0-alpha.50

* Mejorar la interoperabilidad de OpenVPN **1**
* Mejorar la interoperabilidad de OpenConnect **2**
* Agregar soporte para la verificación de host de Fortinet **3**
* Correcciones y mejoras

**1**:

El cliente y el servidor OpenVPN ahora interoperan con más instalaciones existentes gracias al modo de clave estática, a nuevos cifrados y algoritmos de resumen heredados y a las verificaciones compatibles con OpenVPN de la finalidad del certificado, el uso de clave, el uso extendido de clave y el perfil del certificado. También admiten más opciones de OpenVPN para el direccionamiento del túnel, el cálculo del MSS, las ventanas de protección contra repeticiones, los temporizadores y la renegociación de TLS. El nuevo [servidor DNS OpenVPN](/configuration/dns/server/openvpn/) puede usar tanto las opciones DNS modernas como las heredadas que envían los servidores OpenVPN. El servidor de sing-box puede enviar ambos formatos.

**2**:

El cliente OpenConnect ya admite sesiones de autenticación existentes, autenticación con tokens Bearer de OIDC, campos adicionales de plataforma e identidad móvil de AnyConnect y compresión de AnyConnect. Permite configurar la MTU, los tiempos de DPD y de reconexión, el keep-alive de TCP, la confianza TLS y la fijación de certificados. El nuevo [servidor DNS OpenConnect](/configuration/dns/server/openconnect/) puede usar los resolvedores de DNS dividido enviados por el servidor y, si se habilita esta función, también los resolvedores generales que envíe.

**3**:

El endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) ahora puede enviar los resultados de la verificación de host de Fortinet mediante la nueva opción [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Agregar soporte para SSO a AnyConnect **1**
* Agregar soporte para Linux a la [aplicación cliente de escritorio](/clients/desktop/) **2**
* Correcciones y mejoras

**1**:

El endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) ya admite el inicio de sesión único (SSO) en servidores Cisco AnyConnect a través de los clientes gráficos de sing-box.

**2**:

El cliente [sing-box for Desktop](/clients/desktop/) ahora está disponible para Linux (x64, arm64 y armv7l) en [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Agregar soporte para el cliente y el servidor OpenVPN **1**
* Agregar soporte para el cliente OpenConnect **2**
* Correcciones y mejoras

**1**:

Los nuevos endpoints [Cliente OpenVPN](/configuration/endpoint/openvpn-client/) y [Servidor OpenVPN](/configuration/endpoint/openvpn-server/) son compatibles con clientes y servidores OpenVPN estándar. La autenticación interactiva de clientes está disponible a través de los clientes gráficos de sing-box y el [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

El nuevo endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) admite servidores VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure y Juniper Network Connect. La autenticación interactiva está disponible a través de los clientes gráficos de sing-box y el [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Agregar soporte para varias etiquetas a los conjuntos de reglas **1**
* Agregar nuevas opciones de UDP NAT **2**
* Correcciones y mejoras

**1**:

El campo [`tag`](/configuration/rule-set/#tag) de los conjuntos de reglas ahora admite una lista de etiquetas para definir a la vez varios conjuntos que comparten las demás opciones. Cada etiqueta reemplaza el marcador `{tag}` en `path` o `url`.

**2**:

Los nuevos campos [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) y [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) de [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) permiten configurar la asignación y el filtrado de NAT y el número máximo de sesiones UDP NAT para los entrantes TUN y TProxy y el endpoint WireGuard.

#### 1.14.0-alpha.45

* Mejorar la aplicación cliente de Windows **1**
* Correcciones y mejoras

**1**:

El [cliente de Windows](/clients/desktop/) ahora incluye un actualizador y permite compartir perfiles de sing-box y archivos JSON mediante la función nativa de Windows. También se corrigió un problema del terminal SSH de Tailscale. En el cliente gráfico, el [servidor SSH de Tailscale](/configuration/endpoint/tailscale/#ssh_server) ya puede abrir sesiones para cualquier usuario local. En el cliente de línea de comandos sigue limitado al usuario que ejecuta sing-box. Además, las configuraciones que usan privilegios ajenos a la red se rechazan de manera predeterminada. Hay un modo inseguro que permite usarlas.

#### 1.14.0-alpha.44

* Presentamos nuestra [nueva aplicación cliente de Windows](/clients/desktop/) **1**
* Correcciones y mejoras

**1**:

El nuevo [cliente de Windows](/clients/desktop/) ofrece una experiencia equivalente a la de los demás clientes gráficos estándar de sing-box. Está disponible para Windows 10 o posterior (x64, x86 y arm64) y se distribuye como instalador en [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Agregar soporte para espacios de nombres de red **1**
* Correcciones y mejoras

**1**:

La nueva opción [`network_namespaces`](/configuration/network-namespace/) define espacios de nombres de red de Linux para entrantes y salientes. Puedes hacer referencia a ellos por su etiqueta desde el nuevo campo [`netns`](/configuration/inbound/tun/#netns) de TUN y desde los campos `netns` ya disponibles en [Escucha](/configuration/shared/listen/#netns) y [Marcación](/configuration/shared/dial/#netns).

El tipo [`unshare`](/configuration/network-namespace/unshare/) crea el espacio de nombres al iniciar sin requerir privilegios de root. De esta forma, sing-box puede ofrecer una interfaz TUN (con `auto_route` y `auto_redirect`) sin privilegios de root dentro de un espacio de nombres al que puedes ingresar con `nsenter`.

#### 1.14.0-alpha.42

* Correcciones y mejoras

#### 1.14.0-alpha.41

* Agregar el saliente bridge a Windows **1**
* Agregar soporte para `preferred_by` a bridge **2**
* Permitir limitar la versión de IP en el realm de Hysteria2 **3**
* Agregar la asignación de puertos al realm de Hysteria2 **4**
* Correcciones y mejoras

**1**:

El saliente [`bridge`](/configuration/outbound/bridge/) ya está disponible en Windows mediante WinDivert y requiere privilegios de administrador.

**2**:

El saliente [`bridge`](/configuration/outbound/bridge/) ya funciona con el elemento de regla de enrutamiento [`preferred_by`](/configuration/route/rule/#preferred_by). Se recomienda usar `preferred_by` como filtro en la regla `route`, ya que solo se aplica durante la [coincidencia previa](/configuration/shared/pre-match/) y excluye las direcciones locales que no se pueden enrutar.

**3**:

El nuevo campo [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) de los entrantes y salientes limita las conexiones del realm (STUN, perforación de NAT y la ruta QUIC resultante) a una sola versión de IP.

**4**:

El nuevo campo [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) de los entrantes y salientes mantiene una asignación de puertos UDP en la puerta de enlace local mediante UPnP o NAT-PMP. Esto mejora la confiabilidad de la perforación de NAT cuando la puerta de enlace es compatible.

#### 1.14.0-alpha.40

* Agregar el saliente bridge **1**
* Correcciones y mejoras

**1**:

El nuevo saliente `bridge` es el equivalente de `direct` en la capa 3. Reenvía el tráfico de capa 3 (TCP, UDP e ICMP) de una interfaz TUN u otros endpoints de esa capa directamente a través de una interfaz de red, sin conversión de la capa 3 a la 4. Requiere privilegios y funciona en Linux, macOS, Android con acceso root y iOS con jailbreak.

Consulta [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Agregar soporte para el reenvío de capa 3 **1**
* Correcciones y mejoras

**1**:

Gracias a la compatibilidad con el proxy ICMP introducida en sing-box 1.13.0, ahora se puede reenviar el tráfico TCP y UDP de los entrantes de capa 3 (TUN, WireGuard y Tailscale) directamente a los endpoints WireGuard y Tailscale en esa misma capa, sin conversión de la capa 3 a la 4.

Consulta [Coincidencia previa](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Agregar soporte para el protocolo Snell **1**
* Correcciones y mejoras

**1**:

Surge considera que mantener cerrado el código de [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) y limitar su difusión permite que pase inadvertido, pero en 2026 eso ya es imposible. Snell aún tiene ventajas frente a otros protocolos de tráfico aleatorio, como la multiplexación con semántica TCP completa y la diversidad de características del tráfico. Por eso, en vez de reinventar la rueda, [lo implementamos en Go](https://github.com/SagerNet/sing-snell) con todas las funciones salvo el proxy QUIC de la versión 5, un comportamiento lo más parecido posible al de la implementación oficial y un rendimiento al menos equivalente.

Consulta [Entrante Snell](/configuration/inbound/snell/) y [Saliente Snell](/configuration/outbound/snell/).

#### 1.13.14

* Correcciones y mejoras

#### 1.14.0-alpha.33

* Agregar una versión para iOS con jailbreak **1**
* Correcciones y mejoras

**1**:

Ya está disponible una nueva compilación del cliente de iOS [sing-box for Apple](/clients/apple/) para dispositivos con jailbreak. Se distribuye en [GitHub Releases](https://github.com/SagerNet/sing-box/releases) como paquete `.deb` para iOS 15.0 o posterior con jailbreak de tipo rootless (`SFI-iphoneos-arm64.deb`). A diferencia de las versiones de App Store y TestFlight, permite ejecutar un [servidor SSH de Tailscale](/configuration/endpoint/tailscale/#ssh_server) en el dispositivo y admite la [coincidencia por proceso](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`, etc.) en las reglas de enrutamiento y DNS.

#### 1.14.0-alpha.32

* Agregar soporte para el Dashboard al servicio de API **1**
* Agregar el servicio USB/IP **2**
* Correcciones y mejoras

**1**:

El [servicio de API de sing-box](/configuration/service/api/) ahora puede descargar, actualizar y servir [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) directamente desde su puerto de escucha mediante la nueva opción [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Los nuevos servicios [Servidor USB/IP](/configuration/service/usbip-server/) y [Cliente USB/IP](/configuration/service/usbip-client/) permiten exportar e importar dispositivos USB mediante el protocolo [USB/IP](https://usbip.sourceforge.net/). Se basan en [sing-usbip](https://github.com/SagerNet/sing-usbip), que agrega la conexión en caliente y mantiene la interoperabilidad con USB/IP estándar. Para exportar los dispositivos locales seleccionados en la configuración (`provider: default`) se usa la CLI en Linux, Windows y macOS con privilegios elevados. En macOS también se requiere una compilación con CGO y que la protección de integridad del sistema esté deshabilitada. Con `provider: dynamic`, los clientes gráficos de macOS y Android o el [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) proporcionan los dispositivos en tiempo de ejecución a través del servicio de API.

#### 1.14.0-alpha.31

* Correcciones y mejoras

#### 1.14.0-alpha.30

* Presentamos el servicio de API de sing-box **1**
* Apple/Android: Presentamos el control remoto **2**
* Presentamos sing-box Dashboard **3**
* Correcciones y mejoras

**1**:

El nuevo [servicio de API de sing-box](/configuration/service/api/) es un servidor gRPC para monitorear y controlar la instancia de sing-box en ejecución. Ofrece la misma interfaz que usan localmente los clientes gráficos, con acceso al estado del servicio, los registros, los grupos de salientes (selección y pruebas de URL), el modo Clash, el seguimiento de conexiones y herramientas como las pruebas de calidad de red, las pruebas STUN y las operaciones de Tailscale.

**2**:

Los clientes gráficos para las plataformas de Apple y Android ya pueden controlar instancias remotas de sing-box que ejecuten el servicio de API. En la configuración puedes administrar los servidores remotos (URL y secreto). Después puedes alternar entre el servicio local y las instancias remotas en las páginas del panel, los registros, las conexiones, los grupos y las herramientas.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) es un nuevo cliente web del servicio de API que ofrece una experiencia casi idéntica a la de los clientes gráficos. Hay una instancia pública en <http://sing-box-dashboard.sagernet.org> (acceso directo en dash.sing-box.app).

#### 1.14.0-alpha.29

* Correcciones y mejoras

#### 1.13.13

* Correcciones y mejoras

#### 1.14.0-alpha.27

* Agregar el servidor SSH de Tailscale **1**
* Correcciones y mejoras

**1**:

Se agrega a los endpoints [Tailscale](/configuration/endpoint/tailscale/#ssh_server) el campo [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), que inicia un servidor SSH de Tailscale en el puerto 22 de la tailnet. La ACL de SSH de la consola de administración de Tailscale controla el acceso y asigna cada conexión a un usuario local. El comportamiento varía según la plataforma y aún no se admiten iOS ni tvOS. El valor puede ser `true` (equivalente a `{ "enabled": true }`) o un objeto que también configure [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) y [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Agregar ofuscación gecko a Hysteria2 **1**
* Correcciones y mejoras

**1**:

Se agrega `gecko` como nuevo tipo de ofuscación del tráfico QUIC para el [entrante](/configuration/inbound/hysteria2/#obfstype) y el [saliente Hysteria2](/configuration/outbound/hysteria2/#obfstype), junto con `salamander`. Gecko permite configurar los campos [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) y [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size), cuyos valores predeterminados son 512 y 1200, respectivamente.

#### 1.14.0-alpha.25

* Revertir la declaración de obsolescencia de los campos de marcación del endpoint Tailscale y eliminar `control_http_client` **1**
* Correcciones y mejoras

**1**:

Se elimina el campo `control_http_client` de los endpoints [Tailscale](/configuration/endpoint/tailscale/) introducido en `1.14.0-alpha.13`. Los [campos de marcación](/configuration/endpoint/tailscale/#campos-de-marcación) dejan de considerarse obsoletos.

#### 1.13.12

* Actualizar naiveproxy a v148.0.7778.96-1
* Correcciones y mejoras

#### 1.14.0-alpha.22

* Agregar el servicio Hysteria Realm y la compatibilidad con el cruce de NAT en Hysteria2 **1**
* Correcciones y mejoras

**1**:

El nuevo [servicio Hysteria Realm](/configuration/service/hysteria-realm/) sirve de punto de encuentro para el cruce de NAT de Hysteria2. Los servidores Hysteria2 situados detrás de una NAT se registran en el realm mediante el nuevo campo [`realm`](/configuration/inbound/hysteria2/#realm) del entrante. Los clientes se conectan a ellos a través del realm mediante el nuevo campo [`realm`](/configuration/outbound/hysteria2/#realm) del saliente.

#### 1.14.0-alpha.21

* Permitir personalizar el modo DNS de TUN e interceptar de manera predeterminada las consultas DNS de la interfaz **1**
* Agregar un servidor DNS mDNS **2**
* Agregar el elemento de regla DNS `preferred_by` **3**
* Agregar la resolución de nombres de host mediante vecinos al servidor DNS local **4**
* Actualizar NaiveProxy a 148.0.7778.96-1
* Agregar más métodos de suplantación de TLS y compatibilidad con las acciones de reglas de enrutamiento **5**
* Correcciones y mejoras

**1**:

Se agregan [`dns_mode`](/configuration/inbound/tun/#dns_mode) y [`dns_address`](/configuration/inbound/tun/#dns_address) al entrante TUN. El modo predeterminado `hijack` ahora configura el DNS de la interfaz mediante los mecanismos nativos de cada plataforma (`systemd-resolved` en Linux y DNS por interfaz en Windows y Apple). También intercepta las consultas DNS en el sistema mediante una regla de `iproute2` en Linux, DNAT de nftables si se habilita `auto_redirect` y filtros WFP en Windows si se habilita `strict_route`.

**2**:

El nuevo [servidor DNS mDNS](/configuration/dns/server/mdns/) envía consultas por multidifusión en la red local. El [servidor DNS local](/configuration/dns/server/local/) predeterminado también resuelve `*.local.` y las zonas de resolución inversa de direcciones IPv4 e IPv6 de enlace local.

**3**:

El nuevo elemento de regla DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) coincide con los dominios que los servidores DNS indicados consideran nombres preferentes. Los tipos de servidor compatibles son `hosts`, `local`, `mdns`, `tailscale` y `resolved`. Se actualizaron los ejemplos de [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) y [Resolved](/configuration/dns/server/resolved/) para usar este elemento en lugar de la combinación anterior de `evaluate`, `ip_accept_any` y `respond`.

**4**:

Se agrega [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) al servidor DNS local. Para los nombres de host de una sola etiqueta con alguno de los sufijos indicados (cada uno empieza por `.`, por ejemplo, `[".", ".lan"]`), el [resolvedor de vecinos](/configuration/shared/neighbor/) responde a las consultas A y AAAA en lugar del servidor DNS ascendente.

**5**:

Se agregan los [métodos de suplantación](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` y `wrong-timestamp`. También se agregan [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) y [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) a las acciones de reglas de enrutamiento para configurar la suplantación de TLS por regla sin tener que configurar el TLS saliente.

#### 1.14.0-alpha.20

* Correcciones y mejoras

#### 1.14.0-alpha.19

* Conservar los comentarios al aplicar formato
* Agregar opciones de algoritmos de cifrado, MAC e intercambio de claves al saliente SSH **1**
* Agregar opciones de tiempo de espera para las consultas DNS **2**
* Correcciones y mejoras

**1**:

Consulta [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Se agrega [`dns.timeout`](/configuration/dns/#timeout), que se puede modificar para cada consulta mediante la [acción de regla DNS](/configuration/dns/rule_action/#timeout) y la [acción de regla de enrutamiento `resolve`](/configuration/route/rule_action/#timeout). También se agrega el campo `timeout` a [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Agregar el motor TLS de Windows **1**
* Correcciones y mejoras

**1**:

El nuevo valor `windows` de la opción [`engine`](/configuration/shared/tls/#engine) de TLS saliente delega la negociación TLS en Schannel a través de SSPI. Solo está disponible a partir de la compilación 17763 de Windows (Windows 10 versión 1809, Windows Server 2019 o posteriores). TLS 1.3 solo se negocia en Windows 11, Windows Server 2022 y versiones posteriores.

#### 1.13.11

* Corregir un error en la búsqueda de procesos introducido en 1.13.9
* Correcciones y mejoras

#### 1.14.0-alpha.16

* Agregar soporte para perfiles ACME en los certificados de direcciones IP **1**
* Correcciones y mejoras

**1**:

Consulta [Proveedor de certificados ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Corregir un error en la búsqueda de procesos introducido en 1.13.9

#### 1.14.0-alpha.15

* Agregar soporte para dominios de búsqueda al DNS de Tailscale **1**
* Correcciones y mejoras

**1**:

Consulta [Servidor DNS de Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Correcciones y mejoras

#### 1.14.0-alpha.13

* Unificar el cliente HTTP **1**
* Agregar los motores HTTP y TLS de Apple **2**
* Unificar los parámetros de HTTP/2 y QUIC **3**
* Agregar suplantación de TLS **4**
* Correcciones y mejoras

**1**:

La nueva opción de nivel superior [`http_clients`](/configuration/shared/http-client/) define clientes HTTP reutilizables con parámetros de motor, versión, marcación, TLS, HTTP/2 y QUIC. Los componentes que realizan solicitudes HTTP salientes (conjuntos de reglas remotos, proveedores de certificados ACME y Cloudflare Origin CA, `verify_client_url` de DERP y `control_http_client` de Tailscale) ahora aceptan un objeto de cliente HTTP definido en el propio componente o la etiqueta de una entrada de `http_clients`. Esto reemplaza los campos de marcación y TLS que antes se definían en cada componente.

[`route.default_http_client`](/configuration/route/#default_http_client) selecciona el cliente HTTP predeterminado para los conjuntos de reglas remotos. Si se deja vacío, se usa la primera entrada de `http_clients`. El comportamiento anterior de recurrir al saliente predeterminado si `http_clients` está totalmente vacío queda obsoleto y se eliminará en sing-box 1.16.0 junto con la opción heredada `download_detour` de los conjuntos de reglas remotos y los campos de marcación heredados de los endpoints Tailscale.

**2**:

En las plataformas de Apple, el nuevo motor `apple` se puede usar de forma independiente en dos componentes:

* La [opción `engine` del cliente HTTP](/configuration/shared/http-client/#engine) dirige las solicitudes HTTP a través de `NSURLSession`.
* La opción [`engine`](/configuration/shared/tls/#engine) de TLS saliente delega en `Network.framework` la negociación TLS de las conexiones directas del cliente TLS por TCP.

Las restricciones de plataforma de cada motor se detallan en la documentación del campo correspondiente.

**3**:

Los salientes basados en QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) y [TUIC](/configuration/outbound/tuic/)) y los clientes HTTP que usan HTTP/2 o HTTP/3 ahora comparten los parámetros de [HTTP/2](/configuration/shared/http2/) y [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` y `disable_path_mtu_discovery`).

Los campos de ajuste `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` y `disable_mtu_discovery` de Hysteria v1 quedan obsoletos y se eliminarán en sing-box 1.16.0.

**4**:

Se agregaron los campos [`spoof`](/configuration/shared/tls/#spoof) y [`spoof_method`](/configuration/shared/tls/#spoof_method) de TLS saliente. Al habilitar esta función, antes de la negociación real se envía un ClientHello falso con un SNI permitido para engañar a los dispositivos intermedios que filtran por SNI. En Linux y macOS se requieren `CAP_NET_RAW` y `CAP_NET_ADMIN` o acceso root. En Windows se requieren privilegios de administrador y no se admite ARM64. Se rechazan los nombres de servidor que sean direcciones IP literales.

#### 1.14.0-alpha.12

* Corregir el servidor DNS fake-ip para que devuelva SUCCESS cuando no esté configurado el tipo de dirección
* Correcciones y mejoras

#### 1.13.8

* Actualizar naiveproxy a v147.0.7727.49-1
* Corregir el servidor DNS fake-ip para que devuelva SUCCESS cuando no esté configurado el tipo de dirección
* Correcciones y mejoras

#### 1.14.0-alpha.11

* Agregar una caché DNS optimista **1**
* Actualizar NaiveProxy a 147.0.7727.49
* Correcciones y mejoras

**1**:

La caché DNS optimista devuelve de inmediato una respuesta vencida mientras la actualiza en segundo plano, lo que reduce los picos de latencia de las consultas repetidas. Se habilita con [`optimistic`](/configuration/dns/#optimistic) en las opciones DNS y se puede conservar entre reinicios con la nueva opción [`store_dns`](/configuration/experimental/cache-file/#store_dns) del archivo de caché. El campo [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) también permite configurarla por consulta en las acciones de reglas DNS y en la acción de regla de enrutamiento `resolve`.

Quedan obsoletas la opción DNS `independent_cache` y la opción `store_rdrc` del archivo de caché (reemplazada por `store_dns`). Ambas se eliminarán en sing-box 1.16.0. Consulta [Migración](/migration/#migrar-la-caché-dns-independiente-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Agregar la acción de regla DNS `evaluate` y los campos de coincidencia de respuestas **1**
* `ip_version` y `query_type` ahora también se aplican a las consultas DNS internas **2**
* Agregar el elemento `package_name_regex` a las reglas de enrutamiento, a las reglas DNS y a las reglas headless **3**
* Agregar el entrante cloudflared **4**
* Correcciones y mejoras

**1**:

Los campos de coincidencia de respuestas ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) y [`response_extra`](/configuration/dns/rule/#response_extra)) verifican la respuesta DNS evaluada. Se habilitan con el nuevo campo [`match_response`](/configuration/dns/rule/#match_response) y reciben sus valores de una acción de regla DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) anterior. Una acción [`respond`](/configuration/dns/rule_action/#respond) también puede devolver directamente la respuesta evaluada.

Quedan obsoletos los campos heredados de filtrado de direcciones en las reglas DNS (`ip_cidr` o `ip_is_private` sin `match_response`), la opción heredada `strategy` de las acciones de reglas DNS y el elemento heredado `rule_set_ip_cidr_accept_empty` de las reglas DNS. Los tres se eliminarán en sing-box 1.16.0. Consulta [Migración](/migration/#migrar-los-campos-de-filtrado-de-direcciones-a-coincidencia-de-respuestas-migrate-address-filter-fields-to-response-matching).

**2**:

Los campos `ip_version` y `query_type` de las reglas DNS y `query_type` de los conjuntos de reglas referenciados se aplican ahora cada vez que se evalúan las reglas DNS. Esto incluye la resolución interna de dominios sin un servidor DNS específico, por ejemplo, mediante una acción de regla de enrutamiento `resolve` sin `server`. Ya no se pueden combinar estos campos en una misma configuración DNS con ninguno de los campos heredados que se declaran obsoletos en **1**. Si se combinan, se rechaza la configuración al iniciar. Consulta [Migración](/migration/#cambios-de-comportamiento-de-ip_version-y-query_type-en-reglas-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Consulta [Regla de enrutamiento](/configuration/route/rule/#package_name_regex), [Regla DNS](/configuration/dns/rule/#package_name_regex) y [Regla headless](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Consulta [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Correcciones y mejoras

#### 1.13.6

* Correcciones y mejoras

#### 1.14.0-alpha.8

* Agregar el perfil BBR y la aleatorización del intervalo entre saltos a Hysteria2 **1**
* Correcciones y mejoras

**1**:

Consulta [Entrante Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) y [Saliente Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Correcciones y mejoras

#### 1.14.0-alpha.7

* Correcciones y mejoras

#### 1.13.4

* Correcciones y mejoras

#### 1.14.0-alpha.4

* Adaptar la implementación de ACME al sistema de proveedores de certificados **1**
* Agregar el proveedor de certificados Cloudflare Origin CA **2**
* Agregar el proveedor de certificados Tailscale **3**
* Correcciones y mejoras

**1**:

Consulta [Proveedor de certificados](/configuration/shared/certificate-provider/) y [Migración](/migration/#migrar-acme-en-línea-al-proveedor-de-certificados-migrate-inline-acme-to-certificate-provider).

**2**:

Consulta [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Consulta [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Incluir los paquetes APK de OpenWrt y Alpine en la distribución **1**
* Adaptar la versión a macOS 10.13 High Sierra **2**
* Servicio OCM: Agregar compatibilidad con WebSocket para la API Responses **3**
* Correcciones y mejoras

**1**:

Los archivos APK de Alpine llevan `linux` en el nombre para distinguirlos de los de OpenWrt, que usan el prefijo `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Los binarios para versiones antiguas de macOS (con el sufijo `-legacy-macos-10.13`) ahora son compatibles con macOS 10.13 High Sierra. Se compilan con Go 1.25 y parches de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consulta [OCM](/configuration/service/ocm).

#### 1.12.24

* Correcciones y mejoras

#### 1.14.0-alpha.2

* Incluir los paquetes APK de OpenWrt y Alpine en la distribución **1**
* Adaptar la versión a macOS 10.13 High Sierra **2**
* Servicio OCM: Agregar compatibilidad con WebSocket para la API Responses **3**
* Correcciones y mejoras

**1**:

Los archivos APK de Alpine llevan `linux` en el nombre para distinguirlos de los de OpenWrt, que usan el prefijo `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Los binarios para versiones antiguas de macOS (con el sufijo `-legacy-macos-10.13`) ahora son compatibles con macOS 10.13 High Sierra. Se compilan con Go 1.25 y parches de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consulta [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Agregar los elementos de regla `source_mac_address` y `source_hostname` **1**
* Agregar las opciones `include_mac_address` y `exclude_mac_address` de TUN **2**
* Actualizar NaiveProxy a 145.0.7632.159 **3**
* Correcciones y mejoras

**1**:

Nuevos elementos de regla para identificar dispositivos de la LAN por su dirección MAC y nombre de host mediante la resolución de vecinos. Disponibles en Linux y macOS y en los clientes gráficos de Android y macOS.

Consulta [Regla de enrutamiento](/configuration/route/rule/#source_mac_address), [Regla DNS](/configuration/dns/rule/#source_mac_address) y [Resolución de vecinos](/configuration/shared/neighbor/).

**2**:

Permite limitar el enrutamiento de TUN a determinados dispositivos o excluirlos según su dirección MAC. Solo se admite en Linux con `auto_route` y `auto_redirect` habilitados.

Consulta [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Esta actualización del código base de Chromium la mantiene Project S y no es una actualización oficial de NaiveProxy.

#### 1.13.2

* Correcciones y mejoras

#### 1.13.1

* Correcciones y mejoras

#### 1.12.14

* Incorporar correcciones de versiones posteriores

#### 1.13.0

Cambios importantes desde 1.12:

* Agregar el saliente NaiveProxy **1**
* Agregar soporte para la coincidencia previa a `auto_redirect` **2**
* Mejorar `auto_redirect` **3**
* Agregar la opción de usar el almacén de certificados Chrome Root Store **4**
* Agregar nuevas opciones para los proveedores del desafío DNS-01 de ACME **5**
* Agregar soporte para el estado de la red Wi-Fi en Linux y Windows **6**
* Agregar a las opciones TLS las preferencias de curvas, la fijación de claves públicas mediante SHA-256, mTLS y `query_server_name` de ECH **7**
* Agregar soporte para kTLS **8**
* Agregar soporte para el proxy de solicitudes de eco ICMP (ping) **9**
* Agregar los elementos de regla `interface_address`, `network_interface_address` y `default_interface_address` **10**
* Agregar el elemento de regla de enrutamiento `preferred_by` **11**
* Mejorar el servidor DNS `local` **12**
* Agregar las opciones `disable_tcp_keep_alive`, `tcp_keep_alive` y `tcp_keep_alive_interval` a los campos de escucha y marcación **13**
* Agregar la opción `bind_address_no_port` a los campos de marcación **14**
* Agregar opciones de interfaz del sistema, servidor de retransmisión y anuncio de etiquetas al endpoint Tailscale **15**
* Agregar el servicio Claude Code Multiplexer **16**
* Agregar el servicio OpenAI Codex Multiplexer **17**
* Apple/Android: Refactorizar la GUI
* Apple/Android: Permitir compartir configuraciones mediante [QRS](https://github.com/qifi-dev/qrs)
* Android: Agregar protección frente a la detección de VPN mediante Xposed
* Eliminar el soporte para go1.23 **18**
* Retirar la compatibilidad con Android 5.0 **19**
* Actualizar uTLS a v1.8.2 **20**
* Actualizar quic-go a v0.59.0
* Actualizar gVisor a v20250811
* Actualizar Tailscale a v1.92.4

**1**:

El saliente NaiveProxy ahora admite QUIC, ECH, UDP sobre TCP y control de congestión QUIC configurable.

Solo está disponible en las plataformas de Apple, Android, Windows y algunas arquitecturas de Linux. Cada versión para Windows incluye `libcronet.dll`. Asegúrate de que el archivo se encuentre en el mismo directorio que `sing-box.exe` o en uno de los directorios de `PATH`.

Consulta [Saliente NaiveProxy](/configuration/outbound/naive/).

**2**:

`auto_redirect` ahora permite evitar que determinadas conexiones pasen por sing-box según las reglas de enrutamiento.

Para ello se introdujo la nueva acción de regla `bypass`. Si la regla coincide durante la coincidencia previa, la conexión se establece directamente sin pasar por sing-box.

Esta función requiere Linux con `auto_redirect` habilitado.

Consulta [Coincidencia previa](/configuration/shared/pre-match/) y [Acción de regla](/configuration/route/rule_action/#bypass).

**3**:

`auto_redirect` ahora rechaza de manera predeterminada las conexiones MPTCP para resolver problemas de compatibilidad. La nueva opción `exclude_mptcp` permite que estas conexiones eviten pasar por sing-box.

Se agrega una regla de respaldo de iproute2 que se verifica después de las reglas predeterminadas del sistema (32766: main, 32767: default). Si las tablas del sistema no contienen ninguna ruta válida, el tráfico se dirige a la tabla de sing-box. Puedes personalizar el índice de la regla mediante `auto_redirect_iproute2_fallback_rule_index` (32768 de manera predeterminada).

Consulta [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Se agrega `chrome` como opción de almacén de certificados junto a `mozilla`. Ambos almacenes excluyen los certificados de las autoridades de certificación con sede en China.

Consulta [Certificado](/configuration/certificate/#store).

**5**:

Consulta [Desafío DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box ya puede monitorear el estado de Wi-Fi en Linux y Windows para aplicar reglas de enrutamiento basadas en `wifi_ssid` y `wifi_bssid`.

Consulta [Estado de Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Consulta [TLS](/configuration/shared/tls/).

**8**:

Se agregan las opciones `kernel_tx` y `kernel_rx` para el TLS entrante. Permiten delegar el procesamiento de TLS en el kernel mediante `splice(2)` en Linux 5.1 o posterior con TLS 1.3.

Consulta [TLS](/configuration/shared/tls/).

**9**:

sing-box ya puede actuar como proxy para las solicitudes de eco ICMP (ping). Las reglas de enrutamiento disponen de un nuevo tipo de red, `icmp`. Se admite el tráfico de los entrantes TUN, WireGuard y Tailscale hacia los salientes Direct, WireGuard y Tailscale. La acción `reject` también puede responder a las solicitudes de eco ICMP.

**10**:

Nuevos elementos para verificar las direcciones IP de las interfaces en las reglas de enrutamiento, las reglas DNS y los conjuntos de reglas.

**11**:

Coincide con las rutas preferidas de los salientes. En Tailscale se verifican los dominios de MagicDNS y las IP permitidas de los pares. En WireGuard se verifican las IP permitidas de los pares.

**12**:

El servidor DNS `local` ahora usa la resolución nativa de la plataforma mediante `getaddrinfo`/libresolv en las plataformas de Apple y D-Bus de systemd-resolved en Linux. La nueva opción `prefer_go` permite deshabilitar esta función.

Consulta [DNS local](/configuration/dns/server/local/).

**13**:

El período inicial predeterminado de TCP keep-alive se actualizó de 10 minutos a 5 minutos.

Consulta [Campos de marcación](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Se agrega compatibilidad con la opción de socket `IP_BIND_ADDRESS_NO_PORT` de Linux al vincular explícitamente el socket a una dirección de origen.

Así se puede reutilizar el mismo puerto de origen en varias conexiones, lo que mejora la escalabilidad de los proxies con muchas conexiones simultáneas.

Consulta [Campos de marcación](/configuration/shared/dial/#bind_address_no_port).

**15**:

El endpoint Tailscale ahora puede crear una interfaz TUN del sistema para manejar el tráfico directamente. Se agregan las opciones `relay_server_port` y `relay_server_static_endpoints` para las conexiones de retransmisión entrantes y la opción `advertise_tags` para anunciar etiquetas de ACL.

Consulta [Endpoint Tailscale](/configuration/endpoint/tailscale/).

**16**:

El servicio CCM (Claude Code Multiplexer) permite acceder a distancia a tu suscripción local de Claude Code mediante tokens personalizados, sin necesidad de autenticación OAuth en los clientes remotos.

Consulta [CCM](/configuration/service/ccm).

**17**:

Consulta [OCM](/configuration/service/ocm).

**18**:

Debido a dificultades de mantenimiento, sing-box 1.13.0 requiere al menos Go 1.24 para compilarse.

**19**:

Debido a las dificultades de mantenimiento, sing-box 1.13.0 será la última versión compatible con Android 5.0 y solo lo será mediante una compilación independiente para sistemas antiguos (con el sufijo `-legacy-android-5`).

La versión mínima de Android para los binarios independientes se elevó a Android 6.0 porque Termux requiere Android 7.0 o posterior.

**20**:

Esta actualización corrige la ausencia de la extensión de relleno en las huellas de Chrome 120 y versiones posteriores.

También se actualizó la documentación para advertir de los problemas de uTLS que permiten identificar el tráfico por su huella. Debido a limitaciones fundamentales de su arquitectura, no se recomienda usar uTLS para sortear la censura. Para protegerte frente a la identificación por huella TLS, usa NaiveProxy.

#### 1.12.23

* Correcciones y mejoras

#### 1.13.0-rc.5

* Agregar soporte para `mipsle`, `mips64le`, `riscv64` y `loong64` al saliente NaiveProxy

#### 1.12.22

* Correcciones y mejoras

#### 1.13.0-rc.3

* Correcciones y mejoras

#### 1.12.21

* Correcciones y mejoras

#### 1.13.0-rc.2

* Correcciones y mejoras

#### 1.12.20

* Correcciones y mejoras

#### 1.13.0-rc.1

* Correcciones y mejoras

#### 1.12.19

* Correcciones y mejoras

#### 1.13.0-beta.8

* Agregar una regla de enrutamiento de respaldo para `auto_redirect` **1**
* Correcciones y mejoras

**1**:

Se agrega una regla de respaldo de iproute2 que se verifica después de las reglas predeterminadas del sistema (32766: main, 32767: default). Si las tablas del sistema no contienen ninguna ruta válida, el tráfico se dirige a la tabla de sing-box.

Puedes personalizar el índice de la regla mediante `auto_redirect_iproute2_fallback_rule_index` (32768 de manera predeterminada).

#### 1.12.18

* Agregar una regla de enrutamiento de respaldo para `auto_redirect` **1**
* Correcciones y mejoras

**1**:

Se agrega una regla de respaldo de iproute2 que se verifica después de las reglas predeterminadas del sistema (32766: main, 32767: default). Si las tablas del sistema no contienen ninguna ruta válida, el tráfico se dirige a la tabla de sing-box.

Puedes personalizar el índice de la regla mediante `auto_redirect_iproute2_fallback_rule_index` (32768 de manera predeterminada).

#### 1.13.0-beta.6

* Actualizar uTLS a v1.8.2 **1**
* Correcciones y mejoras

**1**:

Esta actualización corrige la ausencia de la extensión de relleno en las huellas de Chrome 120 y versiones posteriores.

También se actualizó la documentación para advertir de los problemas de uTLS que permiten identificar el tráfico por su huella. Debido a limitaciones fundamentales de su arquitectura, no se recomienda usar uTLS para sortear la censura. Para protegerte frente a la identificación por huella TLS, usa NaiveProxy.

#### 1.12.17

* Actualizar uTLS a v1.8.2 **1**
* Correcciones y mejoras

**1**:

Esta actualización corrige la ausencia de la extensión de relleno en las huellas de Chrome 120 y versiones posteriores.

También se actualizó la documentación para advertir de los problemas de uTLS que permiten identificar el tráfico por su huella. Debido a limitaciones fundamentales de su arquitectura, no se recomienda usar uTLS para sortear la censura. Para protegerte frente a la identificación por huella TLS, usa NaiveProxy.

#### 1.13.0-beta.5

* Correcciones y mejoras

#### 1.12.16

* Correcciones y mejoras

#### 1.13.0-beta.4

* Apple/Android: Permitir compartir configuraciones mediante [QRS](https://github.com/qifi-dev/qrs)
* Android: Agregar protección frente a la detección de VPN mediante Xposed
* Actualizar quic-go a v0.59.0
* Correcciones y mejoras

#### 1.13.0-beta.2

* Agregar la opción `bind_address_no_port` a los campos de marcación **1**
* Correcciones y mejoras

**1**:

Se agrega compatibilidad con la opción de socket `IP_BIND_ADDRESS_NO_PORT` de Linux al vincular explícitamente el socket a una dirección de origen.

Así se puede reutilizar el mismo puerto de origen en varias conexiones, lo que mejora la escalabilidad de los proxies con muchas conexiones simultáneas.

Consulta [Campos de marcación](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Agregar soporte para la interfaz del sistema al endpoint Tailscale **1**
* Correcciones y mejoras

**1**:

El endpoint Tailscale ahora puede crear una interfaz TUN del sistema para manejar el tráfico directamente.

Consulta [Endpoint Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Correcciones y mejoras

#### 1.13.0-alpha.36

* Volver a la versión v0.57.1 de quic-go
* Correcciones y mejoras

#### 1.13.0-alpha.35

* Agregar soporte para la coincidencia previa a `auto_redirect` **1**
* Correcciones y mejoras

**1**:

`auto_redirect` ahora permite evitar que determinadas conexiones pasen por sing-box según las reglas de enrutamiento.

Para ello se introdujo la nueva acción de regla `bypass`. Si la regla coincide durante la coincidencia previa, la conexión se establece directamente sin pasar por sing-box.

Esta función requiere Linux con `auto_redirect` habilitado.

Consulta [Coincidencia previa](/configuration/shared/pre-match/) y [Acción de regla](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Agregar la opción de usar el almacén de certificados Chrome Root Store **1**
* Agregar nuevas opciones para los proveedores del desafío DNS-01 de ACME **2**
* Agregar soporte para el estado de la red Wi-Fi en Linux y Windows **3**
* Actualizar naiveproxy a 143.0.7499.109
* Actualizar quic-go a v0.58.0
* Actualizar tailscale a v1.92.4
* Eliminar el soporte para go1.23 **4**
* Retirar la compatibilidad con Android 5.0 **5**

**1**:

Se agrega `chrome` como opción de almacén de certificados junto a `mozilla`. Ambos almacenes excluyen los certificados de las autoridades de certificación con sede en China.

Consulta [Certificado](/configuration/certificate/#store).

**2**:

Consulta [Desafío DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box ya puede monitorear el estado de Wi-Fi en Linux y Windows para aplicar reglas de enrutamiento basadas en `wifi_ssid` y `wifi_bssid`.

Consulta [Estado de Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Debido a dificultades de mantenimiento, sing-box 1.13.0 requiere al menos Go 1.24 para compilarse.

**5**:

Debido a las dificultades de mantenimiento, sing-box 1.13.0 será la última versión compatible con Android 5.0 y solo lo será mediante una compilación independiente para sistemas antiguos (con el sufijo `-legacy-android-5`).

La versión mínima de Android para los binarios independientes se elevó a Android 6.0 porque Termux requiere Android 7.0 o posterior.

#### 1.12.14

* Correcciones y mejoras

#### 1.13.0-alpha.33

* Correcciones y mejoras

#### 1.13.0-alpha.32

* Eliminar la opción `certificate_public_key_sha256` del saliente NaiveProxy **1**
* Correcciones y mejoras

**1**:

Los certificados autofirmados alteran considerablemente el comportamiento del tráfico, lo que frustra el objetivo de NaiveProxy de resistir el análisis de tráfico. Por ello y por los costos de mantenimiento, carece de sentido seguir admitiendo `certificate_public_key_sha256`, una opción diseñada para simplificar el uso de certificados autofirmados.

#### 1.13.0-alpha.31

* Agregar soporte para QUIC al saliente NaiveProxy **1**
* Agregar una opción de control de congestión de QUIC a NaiveProxy **2**
* Correcciones y mejoras

**1**:

El saliente NaiveProxy ya admite QUIC.

Consulta [Saliente NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

El entrante y el saliente NaiveProxy ya permiten configurar el algoritmo de control de congestión de QUIC, incluidos BBR y BBRv2.

Consulta [Entrante NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) y [Saliente NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Agregar soporte para ECH al saliente NaiveProxy **1**
* Agregar la opción `tls.ech.query_server_name` **2**
* Corregir el saliente NaiveProxy en Windows **3**
* Agregar el servicio OpenAI Codex Multiplexer **4**
* Correcciones y mejoras

**1**:

Consulta [Saliente NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Consulta [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Cada versión para Windows incluye ahora `libcronet.dll`. Asegúrate de que el archivo se encuentre en el mismo directorio que `sing-box.exe` o en uno de los directorios de `PATH`.

**4**:

Consulta [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Agregar soporte para UDP sobre TCP al saliente NaiveProxy **1**
* Correcciones y mejoras

**1**:

Consulta [Saliente NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Agregar el saliente NaiveProxy **1**
* Agregar las opciones `disable_tcp_keep_alive`, `tcp_keep_alive` y `tcp_keep_alive_interval` a los campos de marcación **2**
* Reducir de 10 a 5 minutos el período inicial predeterminado de keep-alive de TCP
* Actualizar quic-go a v0.57.1
* Correcciones y mejoras

**1**:

Solo está disponible en las plataformas de Apple, Android, Windows y algunas arquitecturas de Linux.

Consulta [Saliente NaiveProxy](/configuration/outbound/naive/).

**2**:

Consulta [Campos de marcación](/configuration/shared/dial/#tcp_keep_alive).

* __Lamentablemente, por motivos no técnicos, por el momento no podemos obtener la certificación de Apple para la versión independiente del cliente de macOS. Las extensiones del sistema necesitan una firma para funcionar, por lo que tuvimos que suspender temporalmente la distribución de esta versión.__

__Tenemos previsto resolver el problema de publicación en App Store y lanzar un nuevo cliente de escritorio independiente. Hasta entonces, solo estarán disponibles los clientes de TestFlight, a menos que formes parte del Apple Developer Program y compiles el cliente a partir del código fuente.__

#### 1.12.13

* Corregir el entrante Naive
* Correcciones y mejoras

__Lamentablemente, por motivos no técnicos, por el momento no podemos obtener la certificación de Apple para la versión independiente del cliente de macOS. Las extensiones del sistema necesitan una firma para funcionar, por lo que tuvimos que suspender temporalmente la distribución de esta versión.__

__Tenemos previsto resolver el problema de publicación en App Store y lanzar un nuevo cliente de escritorio independiente. Hasta entonces, solo estarán disponibles los clientes de TestFlight, a menos que formes parte del Apple Developer Program y compiles el cliente a partir del código fuente.__

#### 1.12.12

* Correcciones y mejoras

#### 1.13.0-alpha.26

* Actualizar quic-go a v0.55.0
* Corregir una fuga de memoria en Hysteria2
* Correcciones y mejoras

#### 1.12.11

* Correcciones y mejoras

#### 1.13.0-alpha.24

* Agregar el servicio Claude Code Multiplexer **1**
* Correcciones y mejoras

**1**:

El servicio CCM (Claude Code Multiplexer) permite acceder a distancia a tu suscripción local de Claude Code mediante tokens personalizados, sin necesidad de autenticación OAuth en los clientes remotos.

Consulta [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Corregir la compatibilidad con MPTCP **1**
* Correcciones y mejoras

**1**:

`auto_redirect` ahora rechaza de manera predeterminada las conexiones MPTCP para resolver problemas de compatibilidad. La nueva opción `exclude_mptcp` permite que estas conexiones eviten pasar por sing-box.

Consulta [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Actualizar uTLS a v1.8.1 **1**
* Correcciones y mejoras

**1**:

Esta actualización corrige un problema crítico que podía delatar las huellas simuladas de Chrome. Consulta <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Actualizar uTLS a v1.8.1 **1**
* Correcciones y mejoras

**1**:

Esta actualización corrige un problema crítico que podía delatar las huellas simuladas de Chrome. Consulta <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Corregir la falta de compatibilidad con mTLS en las opciones del cliente **1**
* Correcciones y mejoras

Consulta [TLS](/configuration/shared/tls/).

#### 1.12.9

* Correcciones y mejoras

#### 1.13.0-alpha.16

* Agregar a las opciones TLS las preferencias de curvas, la fijación de claves públicas mediante SHA-256 y mTLS **1**
* Correcciones y mejoras

Consulta [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Actualizar quic-go a v0.54.0
* Actualizar gVisor a v20250811
* Actualizar Tailscale a v1.86.5
* Correcciones y mejoras

#### 1.12.8

* Correcciones y mejoras

#### 1.13.0-alpha.11

* Correcciones y mejoras

#### 1.12.5

* Correcciones y mejoras

#### 1.13.0-alpha.10

* Mejorar la compatibilidad con kTLS **1**
* Correcciones y mejoras

**1**:

kTLS ya es compatible con implementaciones de TLS personalizadas distintas de uTLS.

#### 1.12.4

* Correcciones y mejoras

#### 1.12.3

* Correcciones y mejoras

#### 1.12.2

* Correcciones y mejoras

#### 1.12.1

* Correcciones y mejoras

#### 1.12.0

* Refactorizar los servidores DNS **1**
* Agregar opciones del resolvedor de dominios**2**
* Agregar soporte para la fragmentación de TLS y de registros TLS a las opciones de ruta y de TLS saliente **3**
* Agregar opciones de certificados **4**
* Agregar el endpoint y el servidor DNS de Tailscale **5**
* Eliminar el soporte para go1.22 **6**
* Agregar el protocolo AnyTLS **7**
* Migrar a la implementación de ECH de la biblioteca estándar **8**
* Agregar un detector de NTP **9**
* Agregar soporte para comodines en el SNI del entrante ShadowTLS **10**
* Mejorar `auto_redirect` **11**
* Agregar opciones de control para los sockets de escucha **12**
* Agregar el servicio DERP **13**
* Agregar el servicio y el servidor DNS de Resolved **14**
* Agregar el servicio de API de SSM **15**
* Agregar soporte para direcciones de bucle local a TUN **16**
* Mejorar el rendimiento de TUN en las plataformas de Apple **17**
* Actualizar quic-go a v0.52.0
* Actualizar gVisor a 20250319.0
* Actualizar el estado de los clientes gráficos en las tiendas de aplicaciones **18**

**1**:

Se refactorizaron los servidores DNS para mejorar el rendimiento y la escalabilidad.

Consulta [Servidor DNS](/configuration/dns/server/).

Para la migración, consulta [Migrar a los nuevos formatos de servidor DNS](/migration/#migrar-a-los-nuevos-formatos-de-servidor-dns-migrate-to-new-dns-server-formats).

La compatibilidad con los formatos antiguos se eliminará en sing-box 1.14.0.

**2**:

Las reglas DNS heredadas `outbound` están obsoletas y pueden reemplazarse por la nueva opción `domain_resolver`.

Consulta [Campos de marcación](/configuration/shared/dial/#domain_resolver) y [Enrutamiento](/configuration/route/#default_domain_resolver).

Para la migración, consulta [Migrar los elementos de regla DNS de salientes al resolvedor de dominios](/migration/#migrar-los-elementos-outbound-de-reglas-dns-al-resolvedor-de-dominios-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Consulta [Acción de enrutamiento](/configuration/route/rule_action/#tls_fragment) y [TLS](/configuration/shared/tls/).

**4**:

Las nuevas opciones de certificados permiten administrar la lista predeterminada de certificados de CA X.509 de confianza.

En cuanto a la lista de certificados del sistema, se corrigió un error que impedía a Go leer correctamente los certificados de confianza de Android.

También puedes usar la lista de certificados incluidos de Mozilla o agregar certificados de confianza por tu cuenta.

Consulta [Certificado](/configuration/certificate/).

**5**:

Consulta [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Debido a dificultades de mantenimiento, sing-box 1.12.0 requiere al menos Go 1.23 para compilarse.

Para los usuarios de Windows 7 se siguen compilando los binarios heredados con Go 1.23 y parches de [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

El nuevo protocolo AnyTLS afirma reducir los rasgos identificables del tráfico de los proxies TLS e incorpora un nuevo sistema de multiplexación.

Consulta [Entrante AnyTLS](/configuration/inbound/anytls/) y [Saliente AnyTLS](/configuration/outbound/anytls/).

**8**:

Consulta [TLS](/configuration/shared/tls).

La etiqueta de compilación `with_ech` ya no es necesaria y se eliminó.

**9**:

Consulta [Detección de protocolo](/configuration/route/sniff/).

**10**:

Consulta [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` ahora resuelve los problemas de compatibilidad entre TUN y las redes de puente de Docker. Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Ya puedes configurar `bind_interface`, `routing_mark` y `reuse_addr` en los campos de escucha.

Consulta [Campos de escucha](/configuration/shared/listen/).

**13**:

El servicio DERP es un servidor DERP de Tailscale similar a [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consulta [Servicio DERP](/configuration/service/derp/).

**14**:

El servicio Resolved emula el servicio D-Bus de systemd-resolved para recibir la configuración DNS de otros programas (como NetworkManager) y ofrecer resolución DNS.

Consulta [Servicio Resolved](/configuration/service/resolved/) y [Servidor DNS Resolved](/configuration/dns/server/resolved/).

**15**:

El servicio de API de SSM es un servidor de API REST para administrar servidores Shadowsocks.

Consulta [Servicio de API de SSM](/configuration/service/ssm-api/).

**16**:

TUN ahora implementa StosVPN de SideStore.

Consulta [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Mejoramos considerablemente el rendimiento del entrante TUN en las plataformas de Apple, sobre todo con la pila gVisor.

Los siguientes resultados se obtuvieron con [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) en una MacBook Pro con chip M4.

| Versión | Pila | MTU | Subida | Descarga |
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

Seguimos teniendo problemas para actualizar nuestras aplicaciones de sing-box en App Store y Play Store. Las damos por irrecuperables hasta que las reescribamos y volvamos a enviarlas a revisión. Por ello, después de esta versión solo repetiremos este aviso si hay novedades.

### 1.11.15

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.32

* Mejorar el rendimiento de TUN en las plataformas de Apple **1**
* Correcciones y mejoras

**1**:

Mejoramos considerablemente el rendimiento del entrante TUN en las plataformas de Apple, sobre todo con la pila gVisor.

### 1.11.14

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.24

* Permitir habilitar `tls_fragment` y `tls_record_fragment` a la vez **1**
* Agregar también opciones de fragmentación a la configuración del cliente TLS **2**
* Correcciones y mejoras

**1**:

Solo para depuración. Se recomienda deshabilitar esta opción si funciona la fragmentación de registros.

Consulta [Acción de enrutamiento](/configuration/route/rule_action/#tls_fragment).

**2**:

Consulta [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Agregar soporte para direcciones de bucle local a TUN **1**
* Agregar soporte para la caché a ssm-api **2**
* Correcciones y mejoras

**1**:

TUN ahora implementa StosVPN de SideStore.

Consulta [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Consulta [Servicio de API de SSM](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Corregir la ausencia de la opción `home` en el servicio DERP **1**
* Correcciones y mejoras

**1**:

Ahora puedes elegir qué se muestra en la página de inicio de DERP, al igual que con la opción `-home` de derper.

Consulta [DERP](/configuration/service/derp/#home).

### 1.11.13

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.17

* Actualizar quic-go a v0.52.0
* Correcciones y mejoras

#### 1.12.0-beta.15

* Agregar el servicio DERP **1**
* Agregar el servicio y el servidor DNS de Resolved **2**
* Agregar el servicio de API de SSM **3**
* Correcciones y mejoras

**1**:

El servicio DERP es un servidor DERP de Tailscale similar a [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consulta [Servicio DERP](/configuration/service/derp/).

**2**:

El servicio Resolved emula el servicio D-Bus de systemd-resolved para recibir la configuración DNS de otros programas (como NetworkManager) y ofrecer resolución DNS.

Consulta [Servicio Resolved](/configuration/service/resolved/) y [Servidor DNS Resolved](/configuration/dns/server/resolved/).

**3**:

El servicio de API de SSM es un servidor de API REST para administrar servidores Shadowsocks.

Consulta [Servicio de API de SSM](/configuration/service/ssm-api/).

### 1.11.11

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.13

* Agregar opciones de ruta para la fragmentación de registros TLS **1**
* Agregar la opción `accept_routes` que faltaba en Tailscale **2**
* Correcciones y mejoras

**1**:

Consulta [Acción de enrutamiento](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Consulta [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Agregar opciones de control para los sockets de escucha **1**
* Correcciones y mejoras

**1**:

Ya puedes configurar `bind_interface`, `routing_mark` y `reuse_addr` en los campos de escucha.

Consulta [Campos de escucha](/configuration/shared/listen/).

### 1.11.10

* Retirar la declaración de obsolescencia del saliente `block` **1**
* Correcciones y mejoras

**1**:

Como aún no hay una alternativa al uso del saliente `block` en los selectores, decidimos dejar de considerar obsoleto el saliente `block` hasta que dispongamos de una.

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.9

* Actualizar quic-go a v0.51.0
* Correcciones y mejoras

### 1.11.9

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.5

* Correcciones y mejoras

### 1.11.8

* Mejorar `auto_redirect` **1**
* Correcciones y mejoras

**1**:

`auto_redirect` ahora resuelve los problemas de compatibilidad entre TUN y las redes de puente de Docker. Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.3

* Correcciones y mejoras

### 1.11.7

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-beta.1

* Correcciones y mejoras

**1**:

`auto_redirect` ahora resuelve los problemas de compatibilidad entre TUN y las redes de puente de Docker. Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-alpha.19

* Actualizar gVisor a 20250319.0
* Correcciones y mejoras

#### 1.12.0-alpha.18

* Agregar soporte para comodines en el SNI del entrante ShadowTLS **1**
* Correcciones y mejoras

**1**:

Consulta [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Agregar un detector de NTP **1**
* Correcciones y mejoras

**1**:

Consulta [Detección de protocolo](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Actualizar el comportamiento de `domain_resolver` **1**
* Correcciones y mejoras

**1**:

Cuando solo hay un servidor DNS configurado, ya no es obligatorio especificar `route.default_domain_resolver` o `outbound.domain_resolver`.

Consulta [Campos de marcación](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Correcciones y mejoras

_Por el momento no podemos actualizar las aplicaciones de sing-box en App Store porque el revisor determinó por error que incumplíamos las normas. Esto no afecta a los usuarios de TestFlight._

#### 1.12.0-alpha.13

* Convertir el servidor DNS `predefined` en una acción de regla DNS **1**
* Correcciones y mejoras

**1**:

Consulta [Acción de regla DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Correcciones y mejoras

#### 1.12.0-alpha.11

* Correcciones y mejoras

#### 1.12.0-alpha.10

* Agregar el protocolo AnyTLS **1**
* Mejorar la acción de enrutamiento `resolve` **2**
* Migrar a la implementación de ECH de la biblioteca estándar **3**
* Correcciones y mejoras

**1**:

El nuevo protocolo AnyTLS afirma reducir los rasgos identificables del tráfico de los proxies TLS e incorpora un nuevo sistema de multiplexación.

Consulta [Entrante AnyTLS](/configuration/inbound/anytls/) y [Saliente AnyTLS](/configuration/outbound/anytls/).

**2**:

La acción de enrutamiento `resolve` ahora acepta `disable_cache` y otras opciones al igual que las acciones de enrutamiento DNS. Consulta [Acción de enrutamiento](/configuration/route/rule_action).

**3**:

Consulta [TLS](/configuration/shared/tls).

La etiqueta de compilación `with_ech` ya no es necesaria y se eliminó.

#### 1.12.0-alpha.7

* Agregar el servidor DNS de Tailscale **1**
* Correcciones y mejoras

**1**:

Consulta [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Agregar el endpoint Tailscale **1**
* Eliminar el soporte para go1.22 **2**
* Correcciones y mejoras

**1**:

Consulta [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Debido a dificultades de mantenimiento, sing-box 1.12.0 requiere al menos Go 1.23 para compilarse.

Para los usuarios de Windows 7 se siguen compilando los binarios heredados con Go 1.23 y parches de [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Correcciones y mejoras

_Esta versión reemplaza a 1.11.2 porque se publicaron binarios incorrectos debido a un error en el proceso de integración continua._

#### 1.12.0-alpha.5

* Correcciones y mejoras

### 1.11.1

* Correcciones y mejoras

#### 1.12.0-alpha.2

* Actualizar quic-go a v0.49.0
* Correcciones y mejoras

#### 1.12.0-alpha.1

* Refactorizar los servidores DNS **1**
* Agregar opciones del resolvedor de dominios**2**
* Agregar opciones de ruta para la fragmentación de TLS **3**
* Agregar opciones de certificados **4**

**1**:

Se refactorizaron los servidores DNS para mejorar el rendimiento y la escalabilidad.

Consulta [Servidor DNS](/configuration/dns/server/).

Para la migración, consulta [Migrar a los nuevos formatos de servidor DNS](/migration/#migrar-a-los-nuevos-formatos-de-servidor-dns-migrate-to-new-dns-server-formats).

La compatibilidad con los formatos antiguos se eliminará en sing-box 1.14.0.

**2**:

Las reglas DNS heredadas `outbound` están obsoletas y pueden reemplazarse por la nueva opción `domain_resolver`.

Consulta [Campos de marcación](/configuration/shared/dial/#domain_resolver) y [Enrutamiento](/configuration/route/#default_domain_resolver).

Para la migración, consulta [Migrar los elementos de regla DNS de salientes al resolvedor de dominios](/migration/#migrar-los-elementos-outbound-de-reglas-dns-al-resolvedor-de-dominios-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Las nuevas opciones de ruta permiten fragmentar la negociación TLS para eludir firewalls.

Esta función está pensada para eludir firewalls sencillos basados en la **coincidencia de paquetes en texto sin formato** y no debe usarse para sortear mecanismos de censura reales.

Como el rendimiento no fue una prioridad en su diseño, solo debe aplicarse a los nombres de servidor que se sabe que están bloqueados, sin extender su uso a todas las conexiones.

Consulta [Acción de enrutamiento](/configuration/route/rule_action/#tls_fragment).

**4**:

Las nuevas opciones de certificados permiten administrar la lista predeterminada de certificados de CA X.509 de confianza.

En cuanto a la lista de certificados del sistema, se corrigió un error que impedía a Go leer correctamente los certificados de confianza de Android.

También puedes usar la lista de certificados incluidos de Mozilla o agregar certificados de confianza por tu cuenta.

Consulta [Certificado](/configuration/certificate/).

### 1.11.0

Cambios importantes desde 1.10:

* Presentamos las acciones de reglas **1**
* Mejorar la compatibilidad de TUN **3**
* Integrar las opciones de ruta en las acciones de enrutamiento **4**
* Agregar los elementos de regla `network_type`, `network_is_expensive` y `network_is_constrainted` **5**
* Agregar marcación a través de varias redes **6**
* Agregar la opción DNS `cache_capacity` **7**
* Agregar las opciones de ruta `override_address` y `override_port` **8**
* Convertir el saliente WireGuard en un endpoint **9**
* Agregar soporte para GSO de UDP a WireGuard
* Hacer que GSO se adapte automáticamente **10**
* Agregar una opción de ruta para el tiempo de espera de UDP **11**
* Agregar más opciones de enmascaramiento a Hysteria2 **12**
* Agregar el comando `rule-set merge`
* Agregar soporte para el salto de puertos a Hysteria2 **13**
* Actualizar el comportamiento de `ignore_client_bandwidth` en Hysteria2 **14**

**1**:

Las nuevas acciones de reglas reemplazan los campos heredados de los entrantes y los campos de los salientes especiales. También se pueden usar para la coincidencia previa **2**.

Consulta [Regla](/configuration/route/rule/), [Acción de regla](/configuration/route/rule_action/), [Regla DNS](/configuration/dns/rule/) y [Acción de regla DNS](/configuration/dns/rule_action/).

Para la migración, consulta [Migrar los salientes especiales heredados a acciones de reglas](/migration/#migrar-los-salientes-especiales-heredados-a-acciones-de-reglas-migrate-legacy-special-outbounds-to-rule-actions), [Migrar los campos de entrante heredados a acciones de reglas](/migration/#migrar-los-campos-de-entrante-heredados-a-acciones-de-reglas-migrate-legacy-inbound-fields-to-rule-actions) y [Migrar las opciones de ruta DNS heredadas a acciones de reglas](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Es similar a la coincidencia previa de Surge.

En concreto, para mejorar la compatibilidad de TUN, las nuevas acciones de reglas permiten rechazar las conexiones antes de que se establezcan mediante un paquete TCP RST (para conexiones TCP) o un mensaje ICMP de puerto inaccesible (para paquetes UDP).

Consulta [Acción de regla](/configuration/route/rule_action/).

**3**:

Con la pila `gvisor` de TUN habilitada, si falla el establecimiento de la conexión saliente, se responde con un TCP RST sin necesidad de establecer la conexión entrante, aunque la solicitud haya superado las reglas de enrutamiento.

**4**:

Las opciones de ruta de las acciones de enrutamiento DNS dejan de considerarse obsoletas. Consulta [Acción de enrutamiento DNS](/configuration/dns/rule_action/).

Ahora también puedes configurar `udp_disable_domain_unmapping` y `udp_connect` en la acción de enrutamiento. Consulta [Acción de enrutamiento](/configuration/route/rule_action/).

**5**:

En los clientes gráficos, los nuevos elementos de las reglas de enrutamiento permiten verificar el tipo de red (Wi-Fi, datos celulares, etc.), si el costo de la red es alto y si está habilitado el modo de ahorro de datos.

Consulta [Regla de enrutamiento](/configuration/route/rule/), [Regla de enrutamiento DNS](/configuration/dns/rule/) y [Regla headless](/configuration/rule-set/headless-rule/).

**6**:

Es similar a la estrategia de Surge.

Las nuevas opciones permiten conectarte a través de varias interfaces de red, dar preferencia a un tipo de interfaz o usarlo en exclusiva y configurar un tiempo de espera para recurrir a otras interfaces.

Consulta [Campos de marcación](/configuration/shared/dial/#network_strategy), [Acción de regla](/configuration/route/rule_action/#network_strategy) y [Enrutamiento](/configuration/route/#default_network_strategy).

**7**:

Consulta [DNS](/configuration/dns/#cache_capacity).

**8**:

Consulta [Acción de regla](/configuration/route/rule_action/#override_address) y [Migrar los campos de reemplazo de destino a opciones de ruta](/migration/#migrar-los-campos-de-reemplazo-de-destino-a-opciones-de-ruta-migrate-destination-override-fields-to-route-options).

**9**:

El nuevo endpoint WireGuard combina las funciones de entrante y saliente. El antiguo saliente se eliminará en sing-box 1.13.0.

Consulta [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/) y [Migrar los campos del saliente WireGuard a opciones de ruta](/migration/#migrar-el-saliente-wireguard-a-endpoint-migrate-wireguard-outbound-to-endpoint).

**10**:

En el saliente y el endpoint WireGuard, GSO se habilitará automáticamente cuando esté disponible. Consulta [Saliente WireGuard](/configuration/outbound/wireguard/#gso).

Se eliminó GSO de TUN. Consulta [Funciones obsoletas](/deprecated/#opción-gso-en-tun-gso-option-in-tun).

**11**:

Consulta [Acción de regla](/configuration/route/rule_action/#udp_timeout).

**12**:

Consulta [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Consulta [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Cuando se configuran `up_mbps` y `down_mbps`, `ignore_client_bandwidth` pasa a impedir que los clientes usen el control de congestión BBR.

### 1.10.7

* Correcciones y mejoras

#### 1.11.0-beta.20

* Actualizar el comportamiento de `ignore_client_bandwidth` en Hysteria2 **1**
* Correcciones y mejoras

**1**:

Cuando se configuran `up_mbps` y `down_mbps`, `ignore_client_bandwidth` pasa a impedir que los clientes usen el control de congestión BBR.

Consulta [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Agregar soporte para el salto de puertos a Hysteria2 **1**
* Correcciones y mejoras

**1**:

Consulta [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Permitir agregar a las rutas conjuntos de direcciones de inclusión y exclusión **1**
* Correcciones y mejoras

**1**:

Si `auto_redirect` no está habilitado, se agrega `route[_exclude]_address_set` directamente a las rutas de TUN (equivale a `route[_exclude]_address`).

Ten en cuenta que **no funciona en el cliente gráfico de Android** porque VpnService de Android no puede manejar un gran número de rutas (DeadSystemException). Funciona correctamente en todos los clientes de línea de comandos y en las plataformas de Apple.

Consulta [route_address_set](/configuration/inbound/tun/#route_address_set) y [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Agregar el comando `rule-set merge`
* Correcciones y mejoras

#### 1.11.0-beta.3

* Agregar más opciones de enmascaramiento a Hysteria2 **1**
* Correcciones y mejoras

**1**:

Consulta [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Actualizar quic-go a v0.48.2
* Correcciones y mejoras

#### 1.11.0-alpha.22

* Agregar una opción de ruta para el tiempo de espera de UDP **1**
* Correcciones y mejoras

**1**:

Consulta [Acción de regla](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Agregar soporte para GSO de UDP a WireGuard
* Hacer que GSO se adapte automáticamente **1**

**1**:

En el saliente y el endpoint WireGuard, GSO se habilitará automáticamente cuando esté disponible. Consulta [Saliente WireGuard](/configuration/outbound/wireguard/#gso).

Se eliminó GSO de TUN. Consulta [Funciones obsoletas](/deprecated/#opción-gso-en-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Convertir el saliente WireGuard en un endpoint **1**
* Correcciones y mejoras

**1**:

El nuevo endpoint WireGuard combina las funciones de entrante y saliente. El antiguo saliente se eliminará en sing-box 1.13.0.

Consulta [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/) y [Migrar los campos del saliente WireGuard a opciones de ruta](/migration/#migrar-el-saliente-wireguard-a-endpoint-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Agregar advertencias de obsolescencia
* Corregir el uso del proxy para conexiones WebSocket en los entrantes HTTP y mixed
* Correcciones y mejoras

#### 1.11.0-alpha.18

* Correcciones y mejoras

#### 1.11.0-alpha.16

* Agregar la opción DNS `cache_capacity` **1**
* Agregar las opciones de ruta `override_address` y `override_port` **2**
* Correcciones y mejoras

**1**:

Consulta [DNS](/configuration/dns/#cache_capacity).

**2**:

Consulta [Acción de regla](/configuration/route/rule_action/#override_address) y [Migrar los campos de reemplazo de destino a opciones de ruta](/migration/#migrar-los-campos-de-reemplazo-de-destino-a-opciones-de-ruta-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Mejorar la marcación a través de varias redes **1**
* Correcciones y mejoras

**1**:

Las nuevas opciones ofrecen mayor flexibilidad al configurar la estrategia de red.

Consulta [Campos de marcación](/configuration/shared/dial/#network_strategy), [Acción de regla](/configuration/route/rule_action/#network_strategy) y [Enrutamiento](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Agregar marcación a través de varias redes **1**
* Correcciones y mejoras

**1**:

Es similar a la estrategia de Surge.

Las nuevas opciones permiten conectarte a través de varias interfaces de red, dar preferencia a un tipo de interfaz o usarlo en exclusiva y configurar un tiempo de espera para recurrir a otras interfaces.

Consulta [Campos de marcación](/configuration/shared/dial/#network_strategy), [Acción de regla](/configuration/route/rule_action/#network_strategy) y [Enrutamiento](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Correcciones y mejoras

#### 1.11.0-alpha.12

* Integrar las opciones de ruta en las acciones de enrutamiento **1**
* Agregar los elementos de regla `network_type`, `network_is_expensive` y `network_is_constrainted` **2**
* Correcciones y mejoras

**1**:

Las opciones de ruta de las acciones de enrutamiento DNS dejan de considerarse obsoletas. Consulta [Acción de enrutamiento DNS](/configuration/dns/rule_action/).

Ahora también puedes configurar `udp_disable_domain_unmapping` y `udp_connect` en la acción de enrutamiento. Consulta [Acción de enrutamiento](/configuration/route/rule_action/).

**2**:

En los clientes gráficos, los nuevos elementos de las reglas de enrutamiento permiten verificar el tipo de red (Wi-Fi, datos celulares, etc.), si el costo de la red es alto y si está habilitado el modo de ahorro de datos.

Consulta [Regla de enrutamiento](/configuration/route/rule/), [Regla de enrutamiento DNS](/configuration/dns/rule/) y [Regla headless](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Mejorar la compatibilidad de TUN **1**
* Correcciones y mejoras

**1**:

Con la pila `gvisor` de TUN habilitada, si falla el establecimiento de la conexión saliente, se responde con un TCP RST sin necesidad de establecer la conexión entrante, aunque la solicitud haya superado las reglas de enrutamiento.

#### 1.11.0-alpha.7

* Presentamos las acciones de reglas **1**

**1**:

Las nuevas acciones de reglas reemplazan los campos heredados de los entrantes y los campos de los salientes especiales. También se pueden usar para la coincidencia previa **2**.

Consulta [Regla](/configuration/route/rule/), [Acción de regla](/configuration/route/rule_action/), [Regla DNS](/configuration/dns/rule/) y [Acción de regla DNS](/configuration/dns/rule_action/).

Para la migración, consulta [Migrar los salientes especiales heredados a acciones de reglas](/migration/#migrar-los-salientes-especiales-heredados-a-acciones-de-reglas-migrate-legacy-special-outbounds-to-rule-actions), [Migrar los campos de entrante heredados a acciones de reglas](/migration/#migrar-los-campos-de-entrante-heredados-a-acciones-de-reglas-migrate-legacy-inbound-fields-to-rule-actions) y [Migrar las opciones de ruta DNS heredadas a acciones de reglas](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Es similar a la coincidencia previa de Surge.

En concreto, para mejorar la compatibilidad de TUN, las nuevas acciones de reglas permiten rechazar las conexiones antes de que se establezcan mediante un paquete TCP RST (para conexiones TCP) o un mensaje ICMP de puerto inaccesible (para paquetes UDP).

Consulta [Acción de regla](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Actualizar quic-go a v0.48.1
* Configurar correctamente la puerta de enlace de TUN
* Correcciones y mejoras

#### 1.11.0-alpha.2

* Agregar advertencias al usar funciones obsoletas
* Correcciones y mejoras

#### 1.11.0-alpha.1

* Actualizar quic-go a v0.48.0
* Correcciones y mejoras

### 1.10.1

* Correcciones y mejoras

### 1.10.0

Cambios importantes desde 1.9:

* Presentamos auto-redirect **1**
* Agregar soporte para AdGuard DNS Filter **2**
* Se fusionaron los campos de dirección de TUN **3**
* Agregar opciones personalizadas para `auto-route` y `auto-redirect` **4**
* Eliminar la compatibilidad con go1.18 y go1.19 **5**
* Agregar soporte para comas finales en la configuración JSON
* Mejorar los detectores de protocolos **6**
* Agregar el nuevo tipo de conjunto de reglas `inline` **7**
* Agregar opciones de control de acceso a la API de Clash **8**
* Agregar el elemento de regla DNS `rule_set_ip_cidr_accept_empty` para el filtrado de direcciones **9**
* Agregar la recarga automática de los conjuntos de reglas locales
* Actualizar el uso de fsnotify **10**
* Agregar soporte para direcciones IP en el comando `rule-set match`
* Agregar el comando `rule-set decompile`
* Agregar el elemento de regla `process_path_regex`
* Actualizar uTLS a v1.6.7 **11**
* Optimizar el uso de memoria de los conjuntos de reglas **12**

**1**:

La nueva función de auto-redirect permite a TUN configurar automáticamente la redirección de conexiones para mejorar el rendimiento del proxy.

Con auto-redirect habilitado, las nuevas opciones de conjuntos de direcciones de ruta permiten configurar automáticamente en el firewall las reglas de destino IP en formato CIDR de un conjunto de reglas determinado.

Según la configuración, los destinos incluidos o excluidos evitarán las rutas de sing-box para mejorar el rendimiento (por ejemplo, para conservar la aceleración por hardware del tráfico directo en el router).

Consulta [TUN](/configuration/inbound/tun).

**2**:

La nueva función te permite usar listas de AdGuard DNS Filter en sing-box sin AdGuard Home.

Consulta [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Consulta [Migración](/migration/#fusión-de-los-campos-de-dirección-de-tun-tun-address-fields-are-merged).

**4**:

Consulta [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) y [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Debido a dificultades de mantenimiento, sing-box 1.10.0 requiere al menos Go 1.20 para compilarse.

**6**:

Se agregaron detectores de BitTorrent, DTLS, RDP y SSH.

El detector de QUIC ya puede extraer correctamente el nombre del servidor de las solicitudes de Chromium e identificar clientes QUIC habituales como Chromium, Safari, Firefox y quic-go (incluido uquic cuando se hace pasar por Chrome).

**7**:

El nuevo tipo de [conjunto de reglas](/configuration/rule-set/) inline, que pasa a ser el predeterminado, permite escribir reglas headless directamente sin crear un archivo independiente.

**8**:

Las nuevas opciones de control de acceso te permiten dar acceso a la API de Clash a los paneles de Clash de tu red local y limitar manualmente qué sitios web pueden acceder a la API en lugar de permitir el acceso a todos.

Consulta [API de Clash](/configuration/experimental/clash-api/).

**9**:

Consulta [Regla DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box ahora usa fsnotify correctamente y no cancelará la monitoreo si el archivo de destino se elimina o se vuelve a crear mediante un cambio de nombre (p. ej., `mv`).

Esto afecta a todas las opciones de ruta que admiten recarga, incluidas `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` y `rule_set.path`.

**11**:

Se eliminaron algunas huellas antiguas de chrome. Ahora se usará la huella chrome como alternativa. Consulta [uTLS](/configuration/shared/tls#utls).

**12**:

Consulta [Formato de origen](/configuration/rule-set/source-format/#version).

### 1.9.7

* Correcciones y mejoras

#### 1.10.0-beta.11

* Actualizar uTLS a v1.6.7 **1**

**1**:

Se eliminaron algunas huellas antiguas de chrome. Ahora se usará la huella chrome como alternativa. Consulta [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Agregar el elemento de regla `process_path_regex`
* Correcciones y mejoras

_Las versiones independientes de sing-box para macOS (>=1.9.5/<1.10.0-beta.11) ahora fallan sin mostrar ningún error, probablemente debido a un cambio en la política de seguridad de Apple. Para que se inicien, hay que conceder manualmente el permiso de **Acceso total al disco** a la extensión del sistema. Lo indicaremos a los usuarios en futuras versiones._

### 1.9.6

* Correcciones y mejoras

### 1.9.5

* Actualizar quic-go a v0.47.0
* Corregir un error que impedía resolver el dominio en la marcación directa
* Corregir la ausencia de un error al recuperar una caché DNS vacía
* Corregir la compilación con go1.23
* Corregir la detección de protocolos en flujos
* Corregir una redirección incorrecta en clash-api
* Corregir una fuga de recursos en el canal de eventos de WireGuard
* Corregir la pérdida de los plazos de lectura en conexiones almacenadas en caché
* Corregir que se seleccionara una interfaz desconectada como predeterminada en Windows
* Actualizar los identificadores de paquete de los clientes de las plataformas de Apple **1**

**1**:

Consulta [Migración](/migration/#actualizaciones-del-bundle-identifier-en-clientes-para-plataformas-de-apple-bundle-identifier-updates-in-apple-platform-clients).

Seguimos trabajando para que todas las aplicaciones de sing-box vuelvan a App Store en el transcurso de una semana. SFI ya está disponible en App Store y las demás, en TestFlight.

#### 1.10.0-beta.8

* Correcciones y mejoras

_Con la ayuda de un miembro de la comunidad, estamos trabajando para que las aplicaciones de sing-box vuelvan a App Store en el transcurso de un mes. Ya están disponibles en TestFlight._

#### 1.10.0-beta.7

* Actualizar quic-go a v0.47.0
* Correcciones y mejoras

#### 1.10.0-beta.6

* Agregar un detector de RDP
* Correcciones y mejoras

#### 1.10.0-beta.5

* Agregar soporte para PNA a la [API de Clash](/configuration/experimental/clash-api/)
* Correcciones y mejoras

#### 1.10.0-beta.3

* Agregar un detector de SSH
* Correcciones y mejoras

#### 1.10.0-beta.2

* Compilar con go1.23
* Correcciones y mejoras

### 1.9.4

* Actualizar quic-go a v0.46.0
* Actualizar el control de congestión BBR de Hysteria2
* Filtrar ipv4hint e ipv6hint de los registros HTTPS según la estrategia de dominio
* Corregir un cierre inesperado en Android al usar reglas de procesos
* Corregir la aceptación de consultas ajenas a direcciones IP por las reglas de filtrado de direcciones
* Corregir el servidor UDP para los entrantes multiusuario de Shadowsocks AEAD
* Corregir la lista predeterminada de protocolos de negociación ALPN del transporte QUIC de V2Ray
* Corregir el valor final predeterminado de las opciones de configuración de rango de puertos
* Corregir el restablecimiento de los transportes de V2Ray
* Corregir un error de tipo panic al generar claves duplicadas para `domain_suffix` en un conjunto de reglas
* Corregir una fuga de conexiones UDP durante la detección de protocolos
* Correcciones y mejoras

_Debido a problemas con nuestra cuenta de desarrollador de Apple, temporalmente no se pueden descargar ni actualizar las aplicaciones de sing-box para las plataformas de Apple. Si tu empresa u organización puede ayudarnos a volver a App Store, [contáctanos](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Actualizar quic-go a v0.46.0
* Correcciones y mejoras

#### 1.10.0-alpha.25

* Agregar soporte para AdGuard DNS Filter **1**

**1**:

La nueva función te permite usar listas de AdGuard DNS Filter en sing-box sin AdGuard Home.

Consulta [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Agregar soporte para Chromium al detector de QUIC
* Agregar la identificación del tipo de cliente al detector de QUIC **1**
* Correcciones y mejoras

**1**:

El detector de QUIC ya puede extraer correctamente el nombre del servidor de las solicitudes de Chromium e identificar clientes QUIC habituales como Chromium, Safari, Firefox y quic-go (incluido uquic cuando se hace pasar por Chrome).

Consulta [Detección de protocolo](/configuration/route/sniff/) y [Regla de enrutamiento](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimizar el uso de memoria de los conjuntos de reglas **1**
* Correcciones y mejoras

**1**:

Consulta [Formato de origen](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Agregar un detector de DTLS
* Correcciones y mejoras

#### 1.10.0-alpha.19

* Agregar el comando `rule-set decompile`
* Agregar soporte para direcciones IP en el comando `rule-set match`
* Correcciones y mejoras

#### 1.10.0-alpha.18

* Agregar el nuevo tipo de conjunto de reglas `inline` **1**
* Agregar la recarga automática de los conjuntos de reglas locales
* Actualizar el uso de fsnotify **2**
* Correcciones y mejoras

**1**:

El nuevo tipo de [conjunto de reglas](/configuration/rule-set/) inline, que pasa a ser el predeterminado, permite escribir reglas headless directamente sin crear un archivo independiente.

**2**:

sing-box ahora usa fsnotify correctamente y no cancelará la monitoreo si el archivo de destino se elimina o se vuelve a crear mediante un cambio de nombre (p. ej., `mv`).

Esto afecta a todas las opciones de ruta que admiten recarga, incluidas `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` y `rule_set.path`.

#### 1.10.0-alpha.17

* Algunos cambios caóticos **1**
* Se cambió el nombre de los elementos de regla `rule_set_ipcidr_match_source` **2**
* Agregar el elemento de regla DNS `rule_set_ip_cidr_accept_empty` para el filtrado de direcciones **3**
* Actualizar quic-go a v0.45.1
* Correcciones y mejoras

**1**:

Es posible que algo haya dejado de funcionar. Te invitamos a reportar cualquier problema que encuentres en esta versión.

**2**:

Los elementos `rule_set_ipcidr_match_source` de las reglas de enrutamiento y DNS ahora se llaman `rule_set_ip_cidr_match_source`. El nombre anterior se eliminará en sing-box 1.11.0.

**3**:

Consulta [Regla DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Agregar opciones personalizadas para `auto-route` y `auto-redirect` **1**
* Correcciones y mejoras

**1**:

Consulta [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) y [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Se fusionaron los campos de dirección de TUN **1**
* Agregar soporte para conjuntos de direcciones de ruta en auto-redirect **2**

**1**:

Consulta [Migración](/migration/#fusión-de-los-campos-de-dirección-de-tun-tun-address-fields-are-merged).

**2**:

La nueva función te permitirá configurar automáticamente en el firewall las reglas CIDR de IP de destino de los conjuntos de reglas especificados.

Según la configuración, los destinos incluidos o excluidos evitarán las rutas de sing-box para mejorar el rendimiento (por ejemplo, para conservar la aceleración por hardware del tráfico directo en el router).

Consulta [route_address_set](/configuration/inbound/tun/#route_address_set) y [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Corregir un error de auto-redirect al configurar la cadena forward de nftables
* Correcciones y mejoras

### 1.9.3

* Correcciones y mejoras

#### 1.10.0-alpha.10

* Correcciones y mejoras

### 1.9.2

* Correcciones y mejoras

#### 1.10.0-alpha.8

* Eliminar la compatibilidad con go1.18 y go1.19 **1**
* Actualizar quic-go a v0.45.0
* Actualizar el control de congestión BBR de Hysteria2
* Correcciones y mejoras

**1**:

Debido a dificultades de mantenimiento, sing-box 1.10.0 requiere al menos Go 1.20 para compilarse.

### 1.9.1

* Correcciones y mejoras

#### 1.10.0-alpha.7

* Correcciones y mejoras

#### 1.10.0-alpha.5

* Mejorar auto-redirect **1**

**1**:

Ahora se admiten nftables y la interceptación de consultas DNS.

Los entrantes TUN con `auto_route` y `auto_redirect` ahora funcionan como se espera en routers **sin intervención**.

#### 1.10.0-alpha.4

* Corregir auto-redirect **1**
* Mejorar auto-route en Linux **2**

**1**:

Los entrantes TUN con `auto_route` y `auto_redirect` ahora funcionan como se espera en routers.

**2**:

Los entrantes TUN con `auto_route` y `strict_route` ya funcionan como se espera en routers y servidores, pero hay que actualizar la forma de usar [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Trasladar auto-redirect a TUN **1**
* Correcciones y mejoras

**1**:

Se agregó compatibilidad con Linux.

Consulta [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Agregar soporte para comas finales en la configuración JSON
* Agregar una versión sencilla de auto-redirect para Android **1**
* Agregar un detector de BitTorrent **2**

**1**:

Permite usar el entrante redirect en el cliente de sing-box para Android y configura automáticamente la redirección TCP de IPv4 mediante el comando su.

Esto quizá alivie los síntomas de algunas personas con TOC convencidas de que redirect ahorra energía frente al proxy HTTP del sistema.

Consulta [Redirect](/configuration/inbound/redirect/).

**2**:

Consulta [Detección de protocolo](/configuration/route/sniff/).

### 1.9.0

* Correcciones y mejoras

Cambios importantes desde 1.8:

* Actualizar el comportamiento de `domain_suffix` **1**
* Actualizar el formato de `process_path` en Windows **2**
* Agregar elementos de regla DNS para el filtrado de direcciones **3**
* Agregar soporte para las opciones DNS `client-subnet` **4**
* Agregar una caché para las respuestas DNS rechazadas **5**
* Agregar las opciones `bypass_domain` y `search_domain` del proxy HTTP de la plataforma **6**
* Corregir la ausencia del elemento `rule_set_ipcidr_match_source` en las reglas DNS **7**
* Procesar los eventos de energía de Windows
* Deshabilitar siempre la caché del transporte DNS fake-ip si `dns.independent_cache` está deshabilitado
* Mejorar el truncamiento de las respuestas DNS
* Actualizar el protocolo Hysteria
* Actualizar quic-go a v0.43.1
* Actualizar gVisor a 20240422.0
* Mitigar los ataques TunnelVision **8**

**1**:

Consulta [Migración](/migration/#actualización-del-comportamiento-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Consulta [Migración](/migration/#actualización-del-formato-de-process_path-en-windows-process_path-format-update-on-windows).

**3**:

La nueva función de DNS permite excluir del proxy los sitios web chinos con mayor precisión mediante **fugas de DNS**. Si usas este método, evita el DNS local sin cifrar.

Consulta [Campos heredados de filtrado de direcciones](/configuration/dns/rule#campos-heredados-de-filtrado-de-direcciones-legacy-address-filter-fields).

Se actualizó el [ejemplo de cliente](/manual/proxy/client#uso-de-derivación-de-tráfico-para-usuarios-en-china-traffic-bypass-usage-for-chinese-users).

**4**:

Consulta [DNS](/configuration/dns), [Servidor DNS](/configuration/dns/server) y [Reglas DNS](/configuration/dns/rule).

Como esta función evita la fuga de consultas DNS en el caso descrito en `alpha.1`, se actualizó el [ejemplo de cliente](/manual/proxy/client#uso-de-derivación-de-tráfico-para-usuarios-en-china-traffic-bypass-usage-for-chinese-users).

**5**:

La nueva función permite guardar en caché los resultados de las verificaciones de los [campos heredados de filtrado de direcciones](/configuration/dns/rule/#campos-heredados-de-filtrado-de-direcciones-legacy-address-filter-fields) hasta que venzan.

**6**:

Consulta el entrante [TUN](/configuration/inbound/tun).

**7**:

Consulta [Regla DNS](/configuration/dns/rule/).

**8**:

Consulta [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Correcciones y mejoras

#### 1.9.0-rc.20

* Dar prioridad a `*_route_address` en auto-route en Linux
* Corregir `*_route_address` en auto-route en Darwin

#### 1.8.14

* Corregir un error de tipo panic en Hysteria2
* Correcciones y mejoras

#### 1.9.0-rc.18

* Agregar soporte para prefijos personalizados a las opciones de subred del cliente de EDNS0
* Corregir un cierre inesperado de Hysteria2
* Corregir la corrupción de datos de `store_rdrc`
* Actualizar quic-go a v0.43.1
* Correcciones y mejoras

#### 1.9.0-rc.16

* Mitigar los ataques TunnelVision **1**
* Correcciones y mejoras

**1**:

Consulta [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Correcciones y mejoras

#### 1.8.13

* Corregir la asignación de direcciones fake-ip
* Correcciones y mejoras

#### 1.9.0-rc.14

* Correcciones y mejoras

#### 1.9.0-rc.13

* Actualizar el protocolo Hysteria
* Actualizar quic-go a v0.43.0
* Actualizar gVisor a 20240422.0
* Correcciones y mejoras

#### 1.8.12

* Ya disponemos de repositorios oficiales de APT y DNF **1**
* Corregir la MTU de los paquetes de los protocolos QUIC
* Correcciones y mejoras

**1**:

Incluyen las versiones estables y beta. Consulta <https://sing-box.sagernet.org/installation/package-manager/>.

#### 1.9.0-rc.11

* Correcciones y mejoras

#### 1.8.11

* Correcciones y mejoras

#### 1.8.10

* Correcciones y mejoras

#### 1.9.0-beta.17

* Actualizar `quic-go` a v0.42.0
* Correcciones y mejoras

#### 1.9.0-beta.16

* Correcciones y mejoras

_Apple bloqueó temporalmente la distribución a través de TestFlight, posiblemente por el elevado número de versiones beta. Por ahora no puedes unirte a las pruebas ni instalar o actualizar la aplicación beta de sing-box. Gracias por tu paciencia mientras se resuelve el problema._

#### 1.9.0-beta.14

* Actualizar gVisor a 20240212.0-65-g71212d503
* Correcciones y mejoras

#### 1.8.9

* Correcciones y mejoras

#### 1.8.8

* Correcciones y mejoras

#### 1.9.0-beta.7

* Correcciones y mejoras

#### 1.9.0-beta.6

* Corregir los elementos de regla DNS de filtrado de direcciones **1**
* Corregir un error que hacía que el saliente DNS respondiera con datos incorrectos
* Correcciones y mejoras

**1**:

Se corrigió un problema que provocaba que, en algunos casos, se rechazara por error una regla DNS de filtrado de direcciones. Si habilitaste `store_rdrc` para guardar los resultados, considera borrar el contenido del archivo de caché.

#### 1.8.7

* Correcciones y mejoras

#### 1.9.0-alpha.15

* Correcciones y mejoras

#### 1.9.0-alpha.14

* Mejorar el truncamiento de las respuestas DNS
* Correcciones y mejoras

#### 1.9.0-alpha.13

* Correcciones y mejoras

#### 1.8.6

* Correcciones y mejoras

#### 1.9.0-alpha.12

* Procesar los eventos de energía de Windows
* Deshabilitar siempre la caché del transporte DNS fake-ip si `dns.independent_cache` está deshabilitado
* Correcciones y mejoras

#### 1.9.0-alpha.11

* Corregir la ausencia del elemento `rule_set_ipcidr_match_source` en las reglas DNS **1**
* Correcciones y mejoras

**1**:

Consulta [Regla DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Agregar las opciones `bypass_domain` y `search_domain` del proxy HTTP de la plataforma **1**
* Correcciones y mejoras

**1**:

Consulta el entrante [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Agregar una caché para las respuestas DNS rechazadas **1**
* Correcciones y mejoras

**1**:

La nueva función permite guardar en caché los resultados de las verificaciones de los [campos heredados de filtrado de direcciones](/configuration/dns/rule/#campos-heredados-de-filtrado-de-direcciones-legacy-address-filter-fields) hasta que venzan.

#### 1.9.0-alpha.7

* Actualizar gVisor a 20240206.0
* Correcciones y mejoras

#### 1.9.0-alpha.6

* Correcciones y mejoras

#### 1.9.0-alpha.3

* Actualizar `quic-go` a v0.41.0
* Correcciones y mejoras

#### 1.9.0-alpha.2

* Agregar soporte para las opciones DNS `client-subnet` **1**
* Correcciones y mejoras

**1**:

Consulta [DNS](/configuration/dns), [Servidor DNS](/configuration/dns/server) y [Reglas DNS](/configuration/dns/rule).

Como esta función evita la fuga de consultas DNS en el caso descrito en `alpha.1`, se actualizó el [ejemplo de cliente](/manual/proxy/client#uso-de-derivación-de-tráfico-para-usuarios-en-china-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Actualizar el comportamiento de `domain_suffix` **1**
* Actualizar el formato de `process_path` en Windows **2**
* Agregar elementos de regla DNS para el filtrado de direcciones **3**

**1**:

Consulta [Migración](/migration/#actualización-del-comportamiento-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Consulta [Migración](/migration/#actualización-del-formato-de-process_path-en-windows-process_path-format-update-on-windows).

**3**:

La nueva función de DNS permite excluir del proxy los sitios web chinos con mayor precisión mediante **fugas de DNS**. Si usas este método, evita el DNS local sin cifrar.

Consulta [Campos heredados de filtrado de direcciones](/configuration/dns/rule#campos-heredados-de-filtrado-de-direcciones-legacy-address-filter-fields).

Se actualizó el [ejemplo de cliente](/manual/proxy/client#uso-de-derivación-de-tráfico-para-usuarios-en-china-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Correcciones y mejoras

#### 1.8.4

* Correcciones y mejoras

#### 1.8.2

* Correcciones y mejoras

#### 1.8.1

* Correcciones y mejoras

### 1.8.0

* Correcciones y mejoras

Cambios importantes desde 1.7:

* Trasladar la configuración del archivo de caché de la API de Clash a opciones independientes **1**
* Presentamos los [conjuntos de reglas](/configuration/rule-set/) **2**
* Agregar los comandos `sing-box geoip`, `sing-box geosite` y `sing-box rule-set` **3**
* Permitir anidar reglas lógicas **4**
* Hacer independientes las reglas `source_ip_is_private` y `ip_is_private` **5**
* Agregar contexto a los mensajes de error de decodificación de JSON **6**
* Rechazar las consultas internas de fake-ip **7**
* Agregar soporte para GSO a TUN y a la interfaz de sistema de WireGuard **8**
* Agregar `idle_timeout` al saliente URLTest **9**
* Agregar una detección básica de bucles
* Optimizar el uso de memoria de las conexiones inactivas
* Actualizar uTLS a 1.5.4 **10**
* Actualizar las dependencias **11**

**1**:

Consulta [Archivo de caché](/configuration/experimental/cache-file/) y [Migración](/migration/#migrar-el-archivo-de-caché-de-clash-api-a-opciones-independientes-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Un conjunto de reglas es una colección independiente de reglas que se puede compilar en formato binario para mejorar el rendimiento. En comparación con los recursos heredados de GeoIP y Geosite, permite incluir más tipos de reglas, se carga más rápido, consume menos memoria y puede actualizarse automáticamente.

Consulta [Enrutamiento#rule_set](/configuration/route/#rule_set), [Regla de enrutamiento](/configuration/route/rule/), [Regla DNS](/configuration/dns/rule/), [Conjunto de reglas](/configuration/rule-set/), [Formato de origen](/configuration/rule-set/source-format/) y [Regla headless](/configuration/rule-set/headless-rule/).

Para migrar los recursos GEO, consulta [Migrar GeoIP a conjuntos de reglas](/migration/#migrar-geoip-a-conjuntos-de-reglas-migrate-geoip-to-rule-sets) y [Migrar Geosite a conjuntos de reglas](/migration/#migrar-geosite-a-conjuntos-de-reglas-migrate-geosite-to-rule-sets).

**3**:

Los nuevos comandos permiten administrar los recursos de GeoIP, Geosite y los conjuntos de reglas, y te ayudan a migrar los recursos GEO a conjuntos de reglas.

**4**:

Las reglas lógicas de las reglas de enrutamiento, las reglas DNS y la nueva regla headless ahora admiten otras reglas lógicas anidadas.

**5**:

El país `private` nunca existió en GeoIP. En realidad, se implementaba en el propio V2Ray. Como GeoIP quedó obsoleto, independizamos esta regla. Consulta [Migración](/migration/#migrar-geoip-a-conjuntos-de-reglas-migrate-geoip-to-rule-sets).

**6**:

Los errores de análisis de JSON ahora incluyen la ruta de la clave actual. Esto solo se aplica a las compilaciones con Go 1.21 o posterior.

**7**:

Todas las consultas DNS internas omiten ahora las reglas DNS cuyo `server` sea de tipo `fakeip` y el servidor DNS predeterminado ya no puede ser de tipo `fakeip`.

Este cambio busca impedir los usos incorrectos y, en general, no requiere ninguna intervención.

**8**:

Consulta el entrante [TUN](/configuration/inbound/tun/) y el saliente [WireGuard](/configuration/outbound/wireguard/).

**9**:

Cuando URLTest permanece inactivo durante cierto tiempo, se pausa la prueba de latencia programada.

**10**:

Se agregaron nuevas [huellas digitales](/configuration/shared/tls#utls). Además, a partir de esta versión, uTLS requiere como mínimo Go 1.20.

**11**:

Se actualizaron `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` y `wireguard-go` a la última versión, `quic-go` a `0.40.1` y `gvisor` a `20231204.0`

#### 1.8.0-rc.11

* Correcciones y mejoras

#### 1.7.8

* Correcciones y mejoras

#### 1.8.0-rc.10

* Correcciones y mejoras

#### 1.7.7

* Corregir la validación de `path` en el transporte de V2Ray **1**
* Correcciones y mejoras

**1**:

Consulta [Transporte de V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Correcciones y mejoras

#### 1.8.0-rc.3

* Corregir la validación de `path` en el transporte de V2Ray **1**
* Correcciones y mejoras

**1**:

Consulta [Transporte de V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Correcciones y mejoras

#### 1.8.0-rc.1

* Correcciones y mejoras

#### 1.8.0-beta.9

* Agregar una detección básica de bucles
* Correcciones y mejoras

#### 1.7.5

* Correcciones y mejoras

#### 1.8.0-alpha.17

* Agregar soporte para GSO a TUN y a la interfaz de sistema de WireGuard **1**
* Actualizar uTLS a 1.5.4 **2**
* Actualizar las dependencias **3**
* Correcciones y mejoras

**1**:

Consulta el entrante [TUN](/configuration/inbound/tun/) y el saliente [WireGuard](/configuration/outbound/wireguard/).

**2**:

Se agregaron nuevas [huellas digitales](/configuration/shared/tls#utls). Además, a partir de esta versión, uTLS requiere como mínimo Go 1.20.

**3**:

Se actualizaron `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` y `wireguard-go` a la última versión y `gvisor` a `20231204.0`

Puede que algo deje de funcionar. ¡Suerte!

#### 1.7.4

* Correcciones y mejoras

_Debido a la larga espera, decidimos publicar esta versión sin esperar la aprobación de App Store de Apple. Las actualizaciones para las plataformas de Apple se retrasarán._

#### 1.8.0-alpha.16

* Correcciones y mejoras

#### 1.8.0-alpha.15

* Algunos cambios caóticos **1**
* Correcciones y mejoras

**1**:

Esta optimización del uso de memoria de las conexiones inactivas puede afectar a los siguientes protocolos:

| Protocolo | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Servidor proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexación | ✗ | ✓ |
| TLS básico (Trojan/VLESS sin subprotocolos adicionales) | ✓ | /                |
| Otros protocolos | ✗ | ✗ |

Al mismo tiempo, cualquier función existente podría dejar de funcionar. Te invitamos a reportar los problemas que encuentres en esta versión.

#### 1.8.0-alpha.13

* Correcciones y mejoras

#### 1.8.0-alpha.10

* Agregar `idle_timeout` al saliente URLTest **1**
* Correcciones y mejoras

**1**:

Cuando URLTest permanece inactivo durante cierto tiempo, se pausa la prueba de latencia programada.

#### 1.7.2

* Correcciones y mejoras

#### 1.8.0-alpha.8

* Agregar contexto a los mensajes de error de decodificación de JSON **1**
* Rechazar las consultas internas de fake-ip **2**
* Correcciones y mejoras

**1**:

Los errores de análisis de JSON ahora incluyen la ruta de la clave actual. Esto solo se aplica a las compilaciones con Go 1.21 o posterior.

**2**:

Todas las consultas DNS internas omiten ahora las reglas DNS cuyo `server` sea de tipo `fakeip` y el servidor DNS predeterminado ya no puede ser de tipo `fakeip`.

Este cambio busca impedir los usos incorrectos y, en general, no requiere ninguna intervención.

#### 1.8.0-alpha.7

* Correcciones y mejoras

#### 1.7.1

* Correcciones y mejoras

#### 1.8.0-alpha.6

* Corregir la lógica de coincidencia de los conjuntos de reglas **1**
* Correcciones y mejoras

**1**:

Las reglas del elemento `rule_set` ahora pueden considerarse integradas en la regla que hace referencia a los conjuntos de reglas, sin aplicar estrictamente la lógica AND.

#### 1.8.0-alpha.5

* Inicializar los conjuntos de reglas en paralelo
* Hacer independientes las reglas `source_ip_is_private` y `ip_is_private` **1**

**1**:

El país `private` nunca existió en GeoIP. En realidad, se implementaba en el propio V2Ray. Como GeoIP quedó obsoleto, independizamos esta regla. Consulta [Migración](/migration/#migrar-geoip-a-conjuntos-de-reglas-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Trasladar la configuración del archivo de caché de la API de Clash a opciones independientes **1**
* Presentamos los [conjuntos de reglas](/configuration/rule-set/) **2**
* Agregar los comandos `sing-box geoip`, `sing-box geosite` y `sing-box rule-set` **3**
* Permitir anidar reglas lógicas **4**

**1**:

Consulta [Archivo de caché](/configuration/experimental/cache-file/) y [Migración](/migration/#migrar-el-archivo-de-caché-de-clash-api-a-opciones-independientes-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Un conjunto de reglas es una colección independiente de reglas que se puede compilar en formato binario para mejorar el rendimiento. En comparación con los recursos heredados de GeoIP y Geosite, permite incluir más tipos de reglas, se carga más rápido, consume menos memoria y puede actualizarse automáticamente.

Consulta [Enrutamiento#rule_set](/configuration/route/#rule_set), [Regla de enrutamiento](/configuration/route/rule/), [Regla DNS](/configuration/dns/rule/), [Conjunto de reglas](/configuration/rule-set/), [Formato de origen](/configuration/rule-set/source-format/) y [Regla headless](/configuration/rule-set/headless-rule/).

Para migrar los recursos GEO, consulta [Migrar GeoIP a conjuntos de reglas](/migration/#migrar-geoip-a-conjuntos-de-reglas-migrate-geoip-to-rule-sets) y [Migrar Geosite a conjuntos de reglas](/migration/#migrar-geosite-a-conjuntos-de-reglas-migrate-geosite-to-rule-sets).

**3**:

Los nuevos comandos permiten administrar los recursos de GeoIP, Geosite y los conjuntos de reglas, y te ayudan a migrar los recursos GEO a conjuntos de reglas.

**4**:

Las reglas lógicas de las reglas de enrutamiento, las reglas DNS y la nueva regla headless ahora admiten otras reglas lógicas anidadas.

### 1.7.0

* Correcciones y mejoras

Cambios importantes desde 1.6:

* Agregar [compatibilidad con la exclusión de rutas](/configuration/inbound/tun/) al entrante TUN
* Agregar la [opción de escucha del entrante](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Agregar compatibilidad con el [transporte HTTPUpgrade de V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Migrar el servidor de multiplexación y UoT al entrante **3**
* Agregar compatibilidad con TCP Brutal a la multiplexación **4**
* Agregar las reglas de enrutamiento y DNS `wifi_ssid` y `wifi_bssid` **5**
* Actualizar quic-go a v0.40.0
* Actualizar gVisor a 20231113.0

**1**:

Si se habilita esta opción, las respuestas a solicitudes de proxy UDP dirigidas a un dominio incluirán la dirección original del paquete en lugar del dominio asignado.

Esta opción permite usar clientes como Surge, que no admiten paquetes UDP con un nombre de dominio como dirección.

**2**:

Introducido en V2Ray 5.10.0.

El nuevo transporte HTTPUpgrade ofrece un mejor rendimiento que WebSocket y es más adecuado para el uso abusivo de CDN.

**3**:

A partir de 1.7.0, la multiplexación deja de estar habilitada de manera predeterminada. Hay que habilitarla explícitamente en las opciones del entrante.

**4**

Es el algoritmo de control de congestión Brutal de Hysteria aplicado a TCP. Hay que instalar un módulo del kernel en el servidor Linux. Consulta [TCP Brutal](/configuration/shared/tcp-brutal/) para obtener más información.

**5**:

Solo se admite en los clientes gráficos de Android y de las plataformas de Apple.

#### 1.7.0-rc.3

* Correcciones y mejoras

#### 1.6.7

* macOS: Agregar al cliente gráfico independiente un botón para desinstalar la extensión del sistema
* Corregir la falta de contexto de usuario para UDP en los entrantes TUIC y Hysteria2
* Correcciones y mejoras

#### 1.7.0-rc.2

* Corregir la falta de contexto de usuario para UDP en los entrantes TUIC y Hysteria2
* macOS: Agregar al cliente gráfico independiente un botón para desinstalar la extensión del sistema

#### 1.6.6

* Correcciones y mejoras

#### 1.7.0-rc.1

* Correcciones y mejoras

#### 1.7.0-beta.5

* Actualizar gVisor a 20231113.0
* Correcciones y mejoras

#### 1.7.0-beta.4

* Agregar las reglas de enrutamiento y DNS `wifi_ssid` y `wifi_bssid` **1**
* Correcciones y mejoras

**1**:

Solo se admite en los clientes gráficos de Android y de las plataformas de Apple.

#### 1.7.0-beta.3

* Corregir el restablecimiento indebido del TTL cuando su valor era cero
* Correcciones y mejoras

#### 1.6.5

* Corregir un cierre inesperado si falla la autenticación del entrante TUIC
* Correcciones y mejoras

#### 1.7.0-beta.2

* Corregir un cierre inesperado si falla la autenticación del entrante TUIC
* Actualizar quic-go a v0.40.0
* Correcciones y mejoras

#### 1.6.4

* Correcciones y mejoras

#### 1.7.0-beta.1

* Correcciones y mejoras

#### 1.6.3

* iOS/Android: Corregir la actualización automática de perfiles
* Correcciones y mejoras

#### 1.7.0-alpha.11

* iOS/Android: Corregir la actualización automática de perfiles
* Correcciones y mejoras

#### 1.7.0-alpha.10

* Corregir un error que impedía que tcp-brutal funcionara con TLS
* Corregir un error que impedía cerrar el cliente de Android en algunos casos
* Correcciones y mejoras

#### 1.6.2

* Correcciones y mejoras

#### 1.6.1

* Nuestro [cliente de Android](/clients/android/) ya está disponible en Google Play Store ▶️
* Correcciones y mejoras

#### 1.7.0-alpha.6

* Correcciones y mejoras

#### 1.7.0-alpha.4

* Migrar el servidor de multiplexación y UoT al entrante **1**
* Agregar compatibilidad con TCP Brutal a la multiplexación **2**

**1**:

A partir de 1.7.0, la multiplexación deja de estar habilitada de manera predeterminada. Hay que habilitarla explícitamente en las opciones del entrante.

**2**

Es el algoritmo de control de congestión Brutal de Hysteria aplicado a TCP. Hay que instalar un módulo del kernel en el servidor Linux. Consulta [TCP Brutal](/configuration/shared/tcp-brutal/) para obtener más información.

#### 1.7.0-alpha.3

* Agregar compatibilidad con el [transporte HTTPUpgrade de V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Correcciones y mejoras

**1**:

Introducido en V2Ray 5.10.0.

El nuevo transporte HTTPUpgrade ofrece un mejor rendimiento que WebSocket y es más adecuado para el uso abusivo de CDN.

### 1.6.0

* Correcciones y mejoras

Cambios importantes desde 1.5:

* Nuestro [cliente de Apple tvOS](/clients/apple/) ya está disponible en App Store 🍎
* Actualizar el control de congestión BBR para TUIC y Hysteria2 **1**
* Actualizar el control de congestión Brutal de Hysteria2
* Agregar la opción `brutal_debug` para Hysteria2
* Actualizar el protocolo Hysteria heredado **2**
* Agregar un comando para generar pares de claves TLS autofirmados
* Eliminar las [funciones obsoletas](/deprecated/) según lo acordado

**1**:

Ninguna de las implementaciones existentes del control de congestión BBR en Go se revisó ni cuenta con pruebas unitarias. Esta actualización busca corregir los defectos de envío múltiple de la implementación anterior y podría introducir nuevos problemas.

**2**

Después de hablar con el autor original, actualizamos los parámetros del control de congestión Brutal y de QUIC del protocolo anterior (Hysteria 1) para que coincidan con los de Hysteria 2.

#### 1.7.0-alpha.2

* Corregir errores introducidos en 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Agregar [compatibilidad con la exclusión de rutas](/configuration/inbound/tun/) al entrante TUN
* Agregar la [opción de escucha del entrante](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Correcciones y mejoras

**1**:

Si se habilita esta opción, las respuestas a solicitudes de proxy UDP dirigidas a un dominio incluirán la dirección original del paquete en lugar del dominio asignado.

Esta opción permite usar clientes como Surge, que no admiten paquetes UDP con un nombre de dominio como dirección.

#### 1.5.5

* Corregir `auto_route` para IPv6 en Linux **1**
* Agregar compilaciones para versiones antiguas de Windows y macOS **2**
* Correcciones y mejoras

**1**:

Cuando `auto_route` está habilitado y `strict_route` está deshabilitado, ahora se puede acceder al dispositivo desde direcciones IPv6 externas.

**2**:

Compilado con Go 1.20, la última versión compatible con Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra y macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Correcciones y mejoras

#### 1.6.0-rc.1

* Agregar compilaciones para versiones antiguas de Windows y macOS **1**
* Correcciones y mejoras

**1**:

Compilado con Go 1.20, la última versión compatible con Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra y macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Corregir `auto_route` para IPv6 en Linux **1**
* Correcciones y mejoras

**1**:

Cuando `auto_route` está habilitado y `strict_route` está deshabilitado, ahora se puede acceder al dispositivo desde direcciones IPv6 externas.

#### 1.5.4

* Corregir un cierre inesperado de la caché de Clash en dispositivos arm32
* Correcciones y mejoras

#### 1.6.0-beta.3

* Actualizar el protocolo Hysteria heredado **1**
* Correcciones y mejoras

**1**

Después de hablar con el autor original, actualizamos los parámetros del control de congestión Brutal y de QUIC del protocolo anterior (Hysteria 1) para que coincidan con los de Hysteria 2.

#### 1.6.0-beta.2

* Agregar un comando para generar pares de claves TLS autofirmados
* Actualizar el control de congestión Brutal de Hysteria2
* Corregir un cierre inesperado de la caché de Clash en dispositivos arm32
* Actualizar golang.org/x/net a v0.17.0
* Correcciones y mejoras

#### 1.6.0-beta.3

* Actualizar el protocolo Hysteria heredado **1**
* Correcciones y mejoras

**1**

Después de hablar con el autor original, actualizamos los parámetros del control de congestión Brutal y de QUIC del protocolo anterior (Hysteria 1) para que coincidan con los de Hysteria 2.

#### 1.6.0-beta.2

* Agregar un comando para generar pares de claves TLS autofirmados
* Actualizar el control de congestión Brutal de Hysteria2
* Corregir un cierre inesperado de la caché de Clash en dispositivos arm32
* Actualizar golang.org/x/net a v0.17.0
* Correcciones y mejoras

#### 1.5.3

* Corregir la compatibilidad con Android 14
* Correcciones y mejoras

#### 1.6.0-beta.1

* Correcciones y mejoras

#### 1.6.0-alpha.5

* Corregir la compatibilidad con Android 14
* Actualizar el control de congestión BBR para TUIC y Hysteria2 **1**
* Correcciones y mejoras

**1**:

Ninguna de las implementaciones existentes del control de congestión BBR en Go se revisó ni cuenta con pruebas unitarias. Esta actualización busca corregir una fuga de memoria de la nueva implementación introducida en 1.6.0-alpha.1 y podría introducir nuevos problemas.

#### 1.6.0-alpha.4

* Agregar la opción `brutal_debug` para Hysteria2
* Correcciones y mejoras

#### 1.5.2

* Nuestro [cliente de Apple tvOS](/clients/apple/) ya está disponible en App Store 🍎
* Correcciones y mejoras

#### 1.6.0-alpha.3

* Correcciones y mejoras

#### 1.6.0-alpha.2

* Correcciones y mejoras

#### 1.5.1

* Correcciones y mejoras

#### 1.6.0-alpha.1

* Actualizar el control de congestión BBR para TUIC y Hysteria2 **1**
* Actualizar quic-go a v0.39.0
* Actualizar gVisor a 20230814.0
* Eliminar las [funciones obsoletas](/deprecated/) según lo acordado
* Correcciones y mejoras

**1**:

Ninguna de las implementaciones existentes del control de congestión BBR en Go se revisó ni cuenta con pruebas unitarias. Esta actualización busca corregir los defectos de envío múltiple de la implementación anterior y podría introducir nuevos problemas.

### 1.5.0

* Correcciones y mejoras

Cambios importantes desde 1.4:

* Agregar compatibilidad con el [servidor ECH](/configuration/shared/tls/) de TLS
* Mejorar la configuración del cliente TLS ECH
* Agregar un generador de pares de claves ECH para TLS **1**
* Agregar compatibilidad con TLS ECH para protocolos basados en QUIC **2**
* Agregar compatibilidad con KDE para la opción `set_system_proxy` en el entrante HTTP
* Agregar compatibilidad con el protocolo Hysteria2 **3**
* Agregar la opción `interrupt_exist_connections` para los salientes `Selector` y `URLTest` **4**
* Agregar compatibilidad con el desafío DNS01 para el emisor de certificados TLS ACME **5**
* Agregar el comando `merge` **6**
* Marcar las [funciones obsoletas](/deprecated/)

**1**:

Comando: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Todos los entrantes y salientes son compatibles, incluidos `Naiveproxy`, `Hysteria[/2]`, `TUIC` y `V2ray QUIC transport`.

**3**:

Consulta el [entrante Hysteria2](/configuration/inbound/hysteria2/) y el [saliente Hysteria2](/configuration/outbound/hysteria2/).

Para consultar la descripción del protocolo, visita [https://v2.hysteria.network](https://v2.hysteria.network).

**4**:

Interrumpe las conexiones existentes cuando cambia el saliente seleccionado.

Esta opción solo afecta a las conexiones entrantes. Las conexiones internas siempre se interrumpen.

**5**:

Solo se admiten `Alibaba Cloud DNS` y `Cloudflare`. Consulta [Campos de ACME](/configuration/shared/tls#campos-de-acme-acme-fields) y [Campos del desafío DNS01](/configuration/shared/dns01_challenge/).

**6**:

Este comando también analiza los recursos especificados mediante rutas en el archivo de configuración, como los certificados TLS o las claves privadas SSH, y los reemplaza por su contenido integrado en la configuración.

#### 1.5.0-rc.6

* Correcciones y mejoras

#### 1.4.6

* Correcciones y mejoras

#### 1.5.0-rc.5

* Se corrigió una vulnerabilidad de autenticación incorrecta en el entrante SOCKS5
* Correcciones y mejoras

**Aviso de seguridad**

Esta actualización corrige una vulnerabilidad de autenticación incorrecta en el entrante SOCKS de sing-box. La vulnerabilidad permite a un atacante enviar solicitudes especialmente diseñadas para eludir la autenticación de usuarios. Si expones un servidor SOCKS con autenticación de usuarios en un entorno inseguro, te recomendamos que actualices de inmediato.

#### 1.4.5

* Se corrigió una vulnerabilidad de autenticación incorrecta en el entrante SOCKS5
* Correcciones y mejoras

**Aviso de seguridad**

Esta actualización corrige una vulnerabilidad de autenticación incorrecta en el entrante SOCKS de sing-box. La vulnerabilidad permite a un atacante enviar solicitudes especialmente diseñadas para eludir la autenticación de usuarios. Si expones un servidor SOCKS con autenticación de usuarios en un entorno inseguro, te recomendamos que actualices de inmediato.

#### 1.5.0-rc.3

* Correcciones y mejoras

#### 1.5.0-beta.12

* Agregar el comando `merge` **1**
* Correcciones y mejoras

**1**:

Este comando también analiza los recursos especificados mediante rutas en el archivo de configuración, como los certificados TLS o las claves privadas SSH, y los reemplaza por su contenido integrado en la configuración.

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

* Agregar compatibilidad con el desafío DNS01 para el emisor de certificados TLS ACME **1**
* Correcciones y mejoras

**1**:

Solo se admiten `Alibaba Cloud DNS` y `Cloudflare`. Consulta [Campos de ACME](/configuration/shared/tls#campos-de-acme-acme-fields) y [Campos del desafío DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Agregar la opción `interrupt_exist_connections` para los salientes `Selector` y `URLTest` **1**
* Correcciones y mejoras

**1**:

Interrumpe las conexiones existentes cuando cambia el saliente seleccionado.

Esta opción solo afecta a las conexiones entrantes. Las conexiones internas siempre se interrumpen.

#### 1.4.3

* Correcciones y mejoras

#### 1.5.0-beta.8

* Correcciones y mejoras

#### 1.4.2

* Correcciones y mejoras

#### 1.5.0-beta.6

* Corregir problemas de compatibilidad con el servidor y el cliente oficiales de Hysteria2
* Correcciones y mejoras
* Marcar las [funciones obsoletas](/deprecated/)

#### 1.5.0-beta.3

* Correcciones y mejoras
* Se actualizó la documentación de Hysteria2 **1**

**1**:

Se agregaron notas sobre problemas de compatibilidad con el servidor y el cliente oficiales de Hysteria2 al usar `fastOpen=false` o una MTU de UDP igual o superior a 1200.

#### 1.5.0-beta.2

* Agregar compatibilidad con el protocolo Hysteria2 **1**
* Correcciones y mejoras

**1**:

Consulta el [entrante Hysteria2](/configuration/inbound/hysteria2/) y el [saliente Hysteria2](/configuration/outbound/hysteria2/).

Para consultar la descripción del protocolo, visita [https://v2.hysteria.network](https://v2.hysteria.network).

#### 1.5.0-beta.1

* Agregar compatibilidad con el [servidor ECH](/configuration/shared/tls/) de TLS
* Mejorar la configuración del cliente TLS ECH
* Agregar un generador de pares de claves ECH para TLS **1**
* Agregar compatibilidad con TLS ECH para protocolos basados en QUIC **2**
* Agregar compatibilidad con KDE para la opción `set_system_proxy` en el entrante HTTP

**1**:

Comando: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Todos los entrantes y salientes son compatibles, incluidos `Naiveproxy`, `Hysteria`, `TUIC` y `V2ray QUIC transport`.

#### 1.4.1

* Correcciones y mejoras

### 1.4.0

* Corregir errores y actualizar las dependencias

Cambios importantes desde 1.3:

* Agregar soporte para TUIC **1**
* Agregar la opción `udp_over_stream` al cliente TUIC **2**
* Agregar soporte para Multipath TCP **3**
* Agregar las opciones `include_interface` y `exclude_interface` al entrante TUN
* Pausar las tareas periódicas cuando no haya red o el dispositivo esté inactivo
* Mejorar los clientes de Android y las plataformas de Apple

*1*:

Consulta [Entrante TUIC](/configuration/inbound/tuic/) y [Saliente TUIC](/configuration/outbound/tuic/).

**2**:

Se trata de una adaptación del [protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/) a TUIC. Ofrece un modo de retransmisión de UDP mediante flujos QUIC del que carece TUIC. Al ser un protocolo complementario, tendrás que usar como servidor sing-box u otro programa compatible con este protocolo.

Este modo no aporta ventajas en un uso normal del proxy UDP y solo debe usarse para retransmitir tráfico UDP continuo (básicamente, flujos QUIC).

*3*:

Requiere que sing-box se compile con Go 1.21.

#### 1.4.0-rc.3

* Correcciones y mejoras

#### 1.4.0-rc.2

* Correcciones y mejoras

#### 1.4.0-rc.1

* Corregir el funcionamiento de UDP en TUIC

#### 1.4.0-beta.6

* Agregar la opción `udp_over_stream` al cliente TUIC **1**
* Agregar las opciones `include_interface` y `exclude_interface` al entrante TUN
* Correcciones y mejoras

**1**:

Se trata de una adaptación del [protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/) a TUIC. Ofrece un modo de retransmisión de UDP mediante flujos QUIC del que carece TUIC. Al ser un protocolo complementario, tendrás que usar como servidor sing-box u otro programa compatible con este protocolo.

Este modo no aporta ventajas en un uso normal del proxy UDP y solo debe usarse para retransmitir tráfico UDP continuo (básicamente, flujos QUIC).

#### 1.4.0-beta.5

* Correcciones y mejoras

#### 1.4.0-beta.4

* Clientes gráficos: Conservar el estado de expansión de los grupos
* Correcciones y mejoras

#### 1.4.0-beta.3

* Correcciones y mejoras

#### 1.4.0-beta.2

* Agregar soporte para Multipath TCP **1**
* Retirar la compatibilidad con QUIC en Go 1.18 y 1.19 debido a cambios en el proyecto original
* Correcciones y mejoras

*1*:

Requiere que sing-box se compile con Go 1.21.

#### 1.4.0-beta.1

* Agregar soporte para TUIC **1**
* Pausar las tareas periódicas cuando no haya red o el dispositivo esté inactivo
* Correcciones y mejoras

*1*:

Consulta [Entrante TUIC](/configuration/inbound/tuic/) y [Saliente TUIC](/configuration/outbound/tuic/).

#### 1.3.6

* Correcciones y mejoras

#### 1.3.5

* Correcciones y mejoras
* Presentamos nuestras aplicaciones cliente para [Apple tvOS](/clients/apple/) **1**
* Agregar al cliente de Android un proxy por aplicación y activadores para la instalación y actualización de aplicaciones
* Agregar la posibilidad de compartir perfiles en los clientes de Android, iOS y macOS

**1**:

Como la aplicación requiere tvOS 17, por ahora no podemos enviarla a App Store y solo puede descargarse a través de TestFlight.

#### 1.3.4

* Correcciones y mejoras
* ¡Ya estamos en [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) y siempre será gratis! Ten en cuenta que las versiones de la tienda se publicarán con retraso porque el proceso de revisión es más estricto y lento.
* Creamos una versión independiente del cliente de macOS (la extensión de la aplicación original depende de la distribución a través de App Store). Puedes descargarla como SFM-version-universal.zip entre los archivos de la versión.

#### 1.3.3

* Correcciones y mejoras

#### 1.3.1-rc.1

* Corregir errores y actualizar las dependencias

#### 1.3.1-beta.3

* Presentamos nuestras nuevas aplicaciones cliente para [iOS](/clients/apple/) y [macOS](/clients/apple/) **1**
* Correcciones y mejoras

**1**:

La aplicación y el enlace anteriores de TestFlight ya no son válidos.

#### 1.3.1-beta.2

* Corregir errores y actualizar las dependencias

#### 1.3.1-beta.1

* Correcciones y mejoras

### 1.3.0

* Corregir errores y actualizar las dependencias

Cambios importantes desde 1.2:

* Agregar soporte para [FakeIP](/configuration/dns/fakeip/) **1**
* Mejorar la multiplexación **2**
* Agregar soporte para la [asignación inversa de DNS](/configuration/dns#reverse_mapping)
* Agregar la acción de regla DNS `rewrite_ttl`
* Agregar la opción `store_fakeip` de la API de Clash
* Agregar soporte para varios pares al saliente [WireGuard](/configuration/outbound/wireguard#peers)
* Agregar detección de bucles
* Hacer que la API de Clash sea compatible con la API de Clash.Meta
* Descargar Yacd-meta de manera predeterminada si el directorio `external_ui` indicado para Clash está vacío
* Agregar opciones de ruta y encabezados al saliente HTTP
* Repetir la verificación de URLTest tras los cambios de red
* Corregir la pila `system` de TUN en iOS
* Corregir el monitor de red en Android e iOS
* Actualizar los protocolos VLESS y XUDP
* Hacer que splice funcione con sistemas de estadísticas de tráfico como la API de Clash
* Reducir considerablemente el uso de memoria de las conexiones inactivas
* Mejorar la caché DNS
* Agregar la [opción](/configuration/dns#independent_cache) `independent_cache` para DNS
* Se reimplementó el cliente Shadowsocks
* Agregar soporte para la multiplexación al saliente VLESS
* Agregar automáticamente reglas al firewall de Windows para que funcione la pila de sistema de TUN
* Corregir la compatibilidad con TLS 1.2 en el cliente ShadowTLS
* Agregar la [opción](/configuration/experimental/cache-file/#cache_id) `cache_id` al archivo de caché de Clash
* Corregir el transporte DNS `local` en Android

*1*:

Consulta las [preguntas frecuentes](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) para obtener más información.

*2*:

Se agregaron el protocolo de multiplexación `h2mux` y la opción de multiplexación `padding`. Consulta [Multiplexación](/configuration/shared/multiplex/).

#### 1.3-rc2

* Corregir el transporte DNS `local` en Android
* Corregir errores y actualizar las dependencias

#### 1.3-rc1

* Corregir errores y actualizar las dependencias

#### 1.3-beta14

* Correcciones y mejoras

#### 1.3-beta13

* Corregir la resolución de dominios de FakeIP  **1**
* Declarar obsoleto el enrutamiento de capa 3
* Corregir errores y actualizar las dependencias

**1**:

Si la dirección de destino de la conexión procede de FakeIP, se omitirán las reglas DNS cuyo tipo de servidor sea fakeip.

#### 1.3-beta12

* Agregar automáticamente reglas al firewall de Windows para que funcione la pila de sistema de TUN
* Corregir la compatibilidad con TLS 1.2 en el cliente ShadowTLS
* Agregar la [opción](/configuration/experimental/cache-file/#cache_id) `cache_id` al archivo de caché de Clash
* Correcciones y mejoras

#### 1.3-beta11

* Corregir errores y actualizar las dependencias

#### 1.3-beta10

* Mejorar la copia directa **1**
* Mejorar la caché DNS
* Agregar la [opción](/configuration/dns#independent_cache) `independent_cache` para DNS
* Se reimplementó el cliente Shadowsocks **2**
* Agregar soporte para la multiplexación al saliente VLESS
* Configurar el keep-alive de TCP en las conexiones TCP de WireGuard con gVisor
* Correcciones y mejoras

**1**:

* Hacer que splice funcione con sistemas de estadísticas de tráfico como la API de Clash
* Reducir considerablemente el uso de memoria de las conexiones inactivas

**2**:

Se mejoró el rendimiento y se redujo el uso de memoria.

#### 1.3-beta9

* Mejorar la multiplexación **1**
* Correcciones y mejoras

*1*:

Se agregaron el protocolo de multiplexación `h2mux` y la opción de multiplexación `padding`. Consulta [Multiplexación](/configuration/shared/multiplex/).

#### 1.2.6

* Corregir errores y actualizar las dependencias

#### 1.3-beta8

* Corregir la pila `system` de TUN en iOS
* Corregir el monitor de red en Android e iOS
* Actualizar los protocolos VLESS y XUDP **1**
* Correcciones y mejoras

*1*:

Esta actualización rompe la compatibilidad de XUDP en VLESS cuando está habilitado el flujo vision.

#### 1.3-beta7

* Agregar las opciones `path` y `headers` al saliente HTTP
* Agregar soporte para varios usuarios al entrante AEAD heredado de Shadowsocks
* Correcciones y mejoras

#### 1.2.4

* Correcciones y mejoras

#### 1.3-beta6

* Corregir la reconexión de WireGuard
* Repetir la verificación de URLTest tras los cambios de red
* Corregir errores y actualizar las dependencias

#### 1.3-beta5

* Hacer que la API de Clash sea compatible con la API de Clash.Meta
* Descargar Yacd-meta de manera predeterminada si el directorio `external_ui` indicado para Clash está vacío
* Agregar opciones de ruta y encabezados al saliente HTTP
* Correcciones y mejoras

#### 1.3-beta4

* Corregir errores

#### 1.3-beta2

* Descargar clash-dashboard si el directorio `external_ui` indicado para Clash está vacío
* Corregir errores y actualizar las dependencias

#### 1.3-beta1

* Agregar soporte para la [asignación inversa de DNS](/configuration/dns#reverse_mapping)
* Agregar soporte para el [enrutamiento de capa 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Agregar la acción de regla DNS `rewrite_ttl`
* Agregar soporte para [FakeIP](/configuration/dns/fakeip/) **2**
* Agregar la opción `store_fakeip` de la API de Clash
* Agregar soporte para varios pares al saliente [WireGuard](/configuration/outbound/wireguard#peers)
* Agregar detección de bucles

*1*:

Por ahora se puede usar para [enrutar conexiones directamente a WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) o bloquear conexiones en la capa IP.

*2*:

Consulta las [preguntas frecuentes](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) para obtener más información.

#### 1.2.3

* Presentamos nuestra [nueva aplicación cliente para Android](/clients/android/)
* Mejorar la NAT de destino de UDP para nombres de dominio
* Actualizar el protocolo Reality
* Corregir el cálculo del TTL de las respuestas DNS
* Corregir la compatibilidad del transporte HTTP de V2Ray
* Corregir errores y actualizar las dependencias

#### 1.2.2

* Aceptar el saliente `any` en las reglas DNS **1**
* Corregir errores y actualizar las dependencias

*1*:

Ahora puedes usar la regla de saliente `any` para identificar las consultas de direcciones de servidores sin tener que introducir todos los dominios de los servidores en la regla `domain`.

#### 1.2.1

* Corregir la ausencia del host predeterminado en las solicitudes del transporte HTTP de V2Ray
* Vaciar la caché DNS de macOS al iniciar o cerrar TUN
* Corregir la compatibilidad de la interceptación de DNS de TUN con systemd-resolved

### 1.2.0

* Corregir errores y actualizar las dependencias

Cambios importantes desde 1.1:

* Presentamos nuestra [nueva aplicación cliente para iOS](/clients/apple/)
* Presentamos la [versión 2 del protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/)
* Agregar [opciones de plataforma](/configuration/inbound/tun#platform) al entrante TUN
* Agregar la [versión 3 del protocolo ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Agregar soporte para el [servidor VLESS](/configuration/inbound/vless/) y [vision](/configuration/outbound/vless#flow)
* Agregar soporte para [Reality TLS](/configuration/shared/tls/)
* Agregar el [servicio NTP](/configuration/ntp/)
* Agregar soporte para el [servidor DNS DHCP](/configuration/dns/server/)
* Agregar soporte para la [validación de claves de host](/configuration/outbound/ssh/) en SSH
* Agregar el elemento de regla DNS [query_type](/configuration/dns/rule/)
* Agregar un mecanismo de respaldo al transporte de V2Ray
* Agregar soporte para servidores TLS personalizados a los transportes de V2Ray basados en HTTP
* Agregar verificaciones de estado a los transportes de V2Ray basados en HTTP
* Agregar soporte para varias configuraciones

#### 1.2-rc1

* Corregir errores y actualizar las dependencias

#### 1.2-beta10

* Agregar soporte para varias configuraciones **1**
* Corregir errores y actualizar las dependencias

*1*:

Ahora puedes pasar el parámetro `--config` o `-c` varias veces, o usar el nuevo parámetro `--config-directory` o `-C` para cargar todos los archivos de configuración de un directorio.

Los archivos de configuración se ordenan por nombre al cargarlos. Si quieres controlar el orden de combinación, agrega un prefijo numérico al nombre de cada archivo.

#### 1.1.7

* Mejorar la estabilidad del servidor VMess
* Corregir la identificación incorrecta de la interfaz predeterminada por parte de `auto_detect_interface` en Windows
* Corregir errores y actualizar las dependencias

#### 1.2-beta9

* Presentamos la [versión 2 del protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/)
* Agregar verificaciones de estado a los transportes de V2Ray basados en HTTP
* Eliminar el límite de longitud de short_id en la configuración de Reality TLS
* Corregir errores y actualizar las dependencias

#### 1.2-beta8

* Actualizar las bibliotecas de Reality y uTLS
* Corregir la identificación incorrecta de la interfaz predeterminada por parte de `auto_detect_interface` en Windows

#### 1.2-beta7

* Corregir un problema de compatibilidad entre el subprotocolo vision de VLESS y el cliente Xray-core
* Mejorar la estabilidad del servidor VMess

#### 1.2-beta6

* Presentamos nuestra [nueva aplicación cliente para iOS](/clients/apple/)
* Agregar [opciones de plataforma](/configuration/inbound/tun#platform) al entrante TUN
* Agregar soporte para servidores TLS personalizados a los transportes de V2Ray basados en HTTP
* Agregar comandos de generación
* Habilitar XUDP de manera predeterminada en VLESS
* Actualizar el servidor Reality
* Actualizar el protocolo vision
* Se corrigió el [flujo de usuario del servidor VLESS](/configuration/inbound/vless#usersflow)
* Correcciones de errores
* Actualizar las dependencias

#### 1.2-beta5

* Agregar soporte para el [servidor VLESS](/configuration/inbound/vless/) y [vision](/configuration/outbound/vless#flow)
* Agregar soporte para [Reality TLS](/configuration/shared/tls/)
* Corregir la coincidencia de direcciones privadas

#### 1.1.6

* Mejorar las solicitudes de VMess
* Corregir la redirección de IPv6 en Linux
* Corregir la coincidencia de direcciones privadas de GeoIP
* Corregir el análisis de mensajes UDP de Hysteria
* Corregir la respuesta a las solicitudes CONNECT de SOCKS
* Deshabilitar la protección de los encabezados de VMess cuando se habilite un transporte
* Actualizar el número de versión y la sal inicial de QUIC v2

#### 1.2-beta4

* Agregar el [servicio NTP](/configuration/ntp/)
* Agregar soporte para varios nombres de servidor y varios usuarios a ShadowTLS
* Agregar soporte para el modo estricto a ShadowTLS v3
* Agregar soporte para uTLS a ShadowTLS v3

#### 1.2-beta3

* Actualizar el número de versión y la sal inicial de QUIC v2
* Corregir la implementación de ShadowTLS v3

#### 1.2-beta2

* Agregar la [versión 3 del protocolo ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Agregar un mecanismo de respaldo al transporte de V2Ray
* Corregir el análisis de mensajes UDP de Hysteria
* Corregir la respuesta a las solicitudes CONNECT de SOCKS
* Deshabilitar la protección de los encabezados de VMess cuando se habilite un transporte

#### 1.2-beta1

* Agregar soporte para el [servidor DNS DHCP](/configuration/dns/server/)
* Agregar soporte para la [validación de claves de host](/configuration/outbound/ssh/) en SSH
* Agregar el elemento de regla DNS [query_type](/configuration/dns/rule/)
* Agregar la API de [estadísticas de usuarios](/configuration/experimental/v2ray-api/#statsusers) de V2Ray
* Agregar la nueva API de consultas DNS de Clash
* Mejorar las solicitudes de VMess
* Corregir la redirección de IPv6 en Linux
* Corregir la coincidencia de direcciones privadas de GeoIP

#### 1.1.5

* Agregar soporte para Go 1.20
* Corregir el valor predeterminado de DF de los entrantes
* Corregir el enrutamiento por auth_user en el entrante Naive
* Corregir el encabezado de gRPC lite
* Ignorar las diferencias entre mayúsculas y minúsculas de los dominios en las reglas de enrutamiento

#### 1.1.4

* Corregir el registro de DNS
* Corregir un error que permitía escribir en una conexión HTTP/2 ya cerrada
* Corregir la creación de un transporte DNS UDP a partir de una dirección IPv6 sin formato adicional

#### 1.1.2

* Corregir la autenticación del proxy HTTP
* Corregir la obtención del usuario en las conexiones de paquetes sobre flujos
* Corregir el TTL de las respuestas DNS
* Corregir el reemplazo de conexiones de paquetes
* Evitar sobrescribir la lista de exclusiones del proxy del sistema
* Mejorar el registro de DNS

#### 1.1.1

* Corregir la configuración de ACME
* Corregir las conexiones de paquetes de VMess
* Silenciar el error de quic-go al configurar DF

#### 1.1

* Corregir el cierre de la caché de Clash

Cambios importantes desde 1.0:

* Agregar soporte para VpnService de Android
* Agregar soporte para TUN al saliente WireGuard
* Agregar la pila de sistema de TUN
* Agregar un filtro de comentarios para la configuración
* Agregar una opción para admitir encabezados opcionales del protocolo PROXY
* Agregar soporte para el modo Clash y la persistencia de datos
* Agregar soporte para TLS ECH y uTLS a las opciones de TLS saliente
* Integrar simple-obfs y v2ray-plugin
* Agregar el saliente ShadowsocksR
* Agregar el saliente VLESS y XUDP
* Omitir la espera de la respuesta de negociación TCP de Hysteria
* Agregar soporte para la multiplexación de V2Ray a todos los entrantes
* Agregar soporte para XUDP a VMess
* Mejorar la escritura en WebSocket
* Mejorar el envío de respuestas de TProxy
* Corregir una fuga de DNS causada por el comportamiento habitual de la resolución DNS de Windows con varias interfaces de red
* Agregar la opción de escucha sniff_timeout
* Agregar soporte para rutas personalizadas a TUN
* Agregar una opción para personalizar los bytes reservados de WireGuard
* Separar bind_address en dos opciones para IPv4 e IPv6
* Agregar soporte para ShadowTLS v1 y v2

#### 1.1-rc1

* Corregir la configuración TLS del servidor HTTP/2
* Corregir un cierre inesperado al introducir un método incorrecto en el entrante multiusuario de Shadowsocks
* Corregir la escucha de UDP
* Corregir la verificación de paquetes no válidos en macOS

#### 1.1-beta18

* Reforzar la protección del servidor ShadowTLS frente a sondeos activos **1**

**1**:

Se eliminó la opción `fallback_after`.

#### 1.1-beta17

* Corregir el servidor ShadowTLS **1**

*1*:

Se agregó la opción [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Agregar soporte para el nuevo plazo límite de x/h2
* Corregir la copia a través de tuberías
* Corregir el descifrado de paquetes XPlus
* Corregir la coincidencia por nombre de proceso en macOS Ventura
* Corregir el mantenimiento de conexiones activas de smux
* Corregir el búfer de solicitudes de VMess
* Corregir el transporte h2c
* Corregir GeoIP en Tor
* Corregir la conexión UDP del cliente de multiplexación
* Corregir la estrategia predeterminada del transporte DNS

#### 1.1-beta16

* Mejorar el servidor ShadowTLS
* Corregir la estrategia predeterminada del transporte DNS
* Actualizar uTLS a v1.2.0

#### 1.1-beta15

* Agregar soporte para el nuevo plazo límite de x/h2
* Corregir la conexión UDP del cliente de multiplexación
* Corregir el búfer de DNS
* Corregir los reintentos de DNS sobre QUIC
* Corregir la creación de la configuración TLS
* Corregir ALPN en WebSocket
* Corregir GeoIP en Tor

#### 1.1-beta14

* Agregar soporte para varios usuarios al entrante Hysteria **1**
* Agregar soporte para clientes TLS personalizados a la implementación estándar de gRPC
* Corregir el mantenimiento de conexiones activas de smux
* Corregir el búfer de solicitudes de VMess
* Corregir el comportamiento predeterminado del servidor DNS local
* Corregir el transporte h2c

*1*:

Se reemplazaron los campos `auth` y `auth_str` por el campo `users`.

#### 1.1-beta13

* Permitir configurar la cantidad de tareas simultáneas del saliente WireGuard
* Separar bind_address en dos opciones para IPv4 e IPv6
* Trasladar la administración de WFP al enrutamiento estricto
* Corregir un error de tipo panic al cerrar el saliente WireGuard
* Corregir la coincidencia por nombre de proceso en macOS Ventura
* Corregir la migración de conexiones QUIC (aportación de @HyNetwork)
* Corregir el tratamiento del SNI del cliente QUIC (aportación de @HyNetwork)

#### 1.1-beta12

* Corregir la configuración de uTLS
* Actualizar quic-go a v0.30.0
* Actualizar cloudflare-tls a go1.18.7

#### 1.1-beta11

* Agregar una opción para personalizar los bytes reservados de WireGuard
* Corregir ShadowTLS v2
* Corregir el transporte DNS sobre HTTP/3
* Corregir la copia a través de tuberías
* Corregir el descifrado de paquetes XPlus
* Corregir la API de V2Ray
* Silenciar el error de falta de red
* Mejorar el transporte DNS local

#### 1.1-beta10

* Agregar la opción de escucha [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Agregar soporte para [rutas personalizadas](/configuration/inbound/tun#inet4_route_address) a TUN **1**
* Corregir el monitor de interfaces
* Corregir el espacio reservado para los encabezados de WebSocket
* Corregir la negociación de uTLS
* Corregir el saliente SSH
* Corregir la detección de mensajes ClientHello fragmentados de QUIC
* Corregir el indicador DF en Hysteria
* Corregir un desbordamiento en Naive
* Verificar el destino antes de establecer la conexión UDP
* Actualizar uTLS a v1.1.5
* Actualizar tfo-go a v2.0.2
* Actualizar fsnotify a v1.6.0
* Actualizar grpc a v1.50.1

*1*:

Se eliminó `strict_route` en Windows.

#### 1.0.6

* Corregir el saliente SSH
* Corregir la detección de mensajes ClientHello fragmentados de QUIC
* Corregir un desbordamiento en Naive
* Verificar el destino antes de establecer la conexión UDP

#### 1.1-beta9

* Corregir el enrutamiento en Windows **1**
* Agregar la [API de estadísticas de V2Ray](/configuration/experimental/v2ray-api/)
* Agregar soporte para ShadowTLS v2 **2**
* Correcciones y mejoras

**1**:

* Corregir una fuga de DNS causada por el [comportamiento habitual de la resolución DNS de Windows con varias interfaces de red](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Vaciar la caché DNS de Windows al iniciar y cerrar

**2**:

Consulta [Entrante ShadowTLS](/configuration/inbound/shadowtls#version) y [Saliente ShadowTLS](/configuration/outbound/shadowtls#version).

#### 1.1-beta8

* Corregir fugas de recursos al cerrar
* Mejorar la escritura en WebSocket
* Mejorar el envío de respuestas de TProxy
* Mejorar el tratamiento de 4in6
* Corregir los complementos de Shadowsocks
* Corregir la ausencia de la dirección de origen en la conexión de transporte
* Corregir la conexión saliente SOCKS5 con un nombre de dominio completo
* Corregir la lectura de la dirección de origen en grpc-go

#### 1.0.5

* Corregir la ausencia de la dirección de origen en la conexión de transporte
* Corregir la conexión saliente SOCKS5 con un nombre de dominio completo
* Corregir la lectura de la dirección de origen en grpc-go

#### 1.1-beta7

* Agregar soporte para la multiplexación de V2Ray y XUDP al entrante VMess
* Agregar soporte para XUDP al saliente VMess
* Deshabilitar DF de manera predeterminada en el saliente direct
* Corregir errores de 1.1-beta6

#### 1.1-beta6

* Agregar el [saliente URLTest](/configuration/outbound/urltest/)
* Corregir errores de 1.1-beta5

#### 1.1-beta5

* Mostrar las etiquetas en el comando version
* Redirigir la página de bienvenida de Clash a la interfaz externa
* Trasladar la implementación de ShadowsocksR a Clash
* Hacer que gVisor sea opcional **1**
* Adaptar la implementación para usar miekg/dns
* Refactorizar el control de vinculación de sockets
* Corregir la compilación con go1.18
* Corregir store-selected de Clash
* Corregir el cierre de conexiones gRPC
* Corregir la lógica de coincidencia de las reglas de puertos
* Corregir el tipo de proxy en la API de Clash

*1*:

La etiqueta de compilación `no_gvisor` se reemplazó por `with_gvisor`.

La pila predeterminada de TUN pasa a ser system.

#### 1.0.4

* Corregir el cierre de conexiones gRPC
* Corregir la lógica de coincidencia de las reglas de puertos
* Corregir el tipo de proxy en la API de Clash

#### 1.1-beta4

* Integrar los [complementos de Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs y v2ray-plugin
* Agregar el [saliente ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Agregar el [saliente VLESS y XUDP](/configuration/outbound/vless/)
* Omitir la espera de la respuesta de negociación TCP de Hysteria
* Corregir el cliente SOCKS4
* Corregir el entrante Hysteria
* Corregir la escritura simultánea

#### 1.0.3

* Corregir el cliente SOCKS4
* Corregir el entrante Hysteria
* Corregir la escritura simultánea

#### 1.1-beta3

* Corregir el uso de un cliente TLS personalizado en el cliente HTTP/2
* Corregir errores de 1.1-beta2

#### 1.1-beta2

* Agregar soporte para el modo Clash y la persistencia de datos **1**
* Agregar soporte para TLS ECH y uTLS a las opciones de TLS saliente **2**
* Corregir las solicitudes SOCKS4
* Corregir el tratamiento de resultados DNS vacíos

*1*:

Ahora se admite el cambio de modo mediante la API de Clash y la opción `store-selected`. Consulta [Experimental](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) es una extensión de TLS que permite al cliente cifrar la primera parte de su mensaje ClientHello. Consulta [TLS#ECH](/configuration/shared/tls/#campos-de-ech-ech-fields).

uTLS es una bifurcación de “crypto/tls” que ofrece protección frente a la identificación por huella de ClientHello. Consulta [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Corregir las solicitudes SOCKS4
* Corregir el tratamiento de resultados DNS vacíos

#### 1.1-beta1

* Agregar soporte para VpnService de Android **1**
* Agregar soporte para TUN al saliente WireGuard **2**
* Agregar la pila de sistema de TUN **3**
* Agregar un filtro de comentarios para la configuración **4**
* Agregar una opción para admitir encabezados opcionales del protocolo PROXY
* Agregar soporte para el cierre unidireccional a smux
* Habilitar DF para UDP de manera predeterminada **5**
* Establecer en 9000 la MTU predeterminada de TUN
* Actualizar gVisor a 20220905.0

*1*:

En versiones anteriores, la VPN de Android no funcionaba con TUN habilitado.

Ya se admite el uso de TUN sobre una VPN y de una VPN sobre TUN. Consulta [Entrante TUN](/configuration/inbound/tun#auto_route).

*2*:

En versiones anteriores, el saliente WireGuard dependía de la interfaz virtual de gVisor, de menor rendimiento.

La compatibilidad automática con la interfaz del sistema permite alcanzar el mismo rendimiento que wireguard-go.

*3*:

No depende de gVisor y ofrece un rendimiento superior en algunos casos.

Es menos compatible y puede que no esté disponible en algunos entornos.

*4*:

Ahora se admiten comentarios en los archivos de configuración JSON.

*5*:

Ahora se bloquea la fragmentación de UDP de manera predeterminada.

Tanto shadowsocks-libev como shadowsocks-rust y quic-go deshabilitan la segmentación de manera predeterminada.

Consulta [Campos de marcación](/configuration/shared/dial#udp_fragment) y [Campos de escucha](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Corregir la coincidencia de direcciones 4in6 en ip_cidr
* Corregir un error de formato del nivel de registro en la API de Clash
* Corregir el tipo de proxy desconocido en la API de Clash

#### 1.0

* Corregir la reconexión de WireGuard
* Corregir el entrante Naive
* Corregir el mensaje de error de formato JSON
* Corregir el tratamiento de la señal de terminación de VMess
* Corregir un error de flujo de Hysteria
* Corregir el cierre del socket de escucha cuando falla proxyproto

#### 1.0-rc1

* Corregir la escritura de marcas de tiempo en el registro
* Corregir la escritura de cero
* Corregir la marcación en paralelo en el saliente direct
* Corregir la escritura de paquetes UDP en Trojan
* Corregir el enrutamiento DNS
* Agregar soporte para atributos a Geosite
* Actualizar la documentación de los [campos de marcación](/configuration/shared/dial/)

#### 1.0-beta3

* Agregar soporte para [entrantes encadenados](/configuration/shared/listen#detour)
* Agregar el elemento de regla process_path
* Agregar soporte para la redirección en macOS
* Agregar el [entrante](/configuration/inbound/shadowtls/), el [saliente](/configuration/outbound/shadowtls/) y los [ejemplos](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) de ShadowTLS
* Corregir la búsqueda de paquetes de Android para usuarios distintos del propietario
* Corregir la verificación del tipo de socksaddr
* Corregir el estado de las sesiones de smux
* Reorganizar la documentación de entrantes y salientes
* Correcciones menores

#### 1.0-beta2

* Agregar la opción strict_route al [entrante TUN](/configuration/inbound/tun#strict_route)
* Agregar soporte para packetaddr al [saliente VMess](/configuration/outbound/vmess/#packet_encoding)
* Agregar una implementación alternativa de gRPC con mejor rendimiento
* Agregar una [imagen de Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Corregir el reemplazo del destino durante la detección de protocolos

#### 1.0-beta1

* Versión inicial

##### 2022/08/26

* Corregir el enrutamiento IPv6 en Linux
* Corregir la lectura de mensajes DNS

##### 2022/08/25

* Hacer que VMess use zero en lugar de auto cuando TLS esté habilitado
* Agregar un mecanismo de respaldo para ALPN en Trojan
* Mejorar la regla ip_cidr
* Corregir el formato de bind_address
* Corregir el funcionamiento del proxy HTTP con respuestas comprimidas
* Corregir el enrutamiento de conexiones

##### 2022/08/24

* Corregir el relleno de Naive
* Corregir la ruta de búsqueda en Unix
* Corregir el cierre de conexiones no dúplex
* Agregar soporte para EAB en ACME
* Corregir el cierre prematuro en Windows y la captura de excepciones
* Primera traducción de la documentación al chino simplificado (zh-CN)

##### 2022/08/23

* Agregar soporte para el [transporte de V2Ray](/configuration/shared/v2ray-transport/) a VMess y Trojan
* Permitir solicitudes HTTP sin cifrar en el entrante Naive (ya se puede usar con nginx)
* Agregar soporte para el protocolo PROXY
* Liberar memoria tras el inicio
* Analizar X-Forward-For en las solicitudes HTTP
* Procesar la señal SIGHUP

##### 2022/08/22

* Agregar una opción de estrategia para cada [servidor DNS](/configuration/dns/server/)
* Agregar la dirección de vinculación a las opciones de los salientes

##### 2022/08/21

* Agregar el [saliente Tor](/configuration/outbound/tor/)
* Agregar el [saliente SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Intentar extraer la dirección IP del campo FQDN de socksaddr
* Corregir la lectura de paquetes en Android 12
* Corregir el enrutamiento en algunos dispositivos Android
* Mejorar la búsqueda de procesos en Linux
* Corregir la escritura de solicitudes de autenticación con usuario y contraseña en SOCKS5
* Evitar vincular a una interfaz las conexiones con destino privado
* Agregar el [mecanismo de respaldo para conexiones Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Agregar el [entrante](/configuration/inbound/hysteria/) y el [saliente](/configuration/outbound/hysteria/) de Hysteria
* Agregar el [emisor de certificados TLS de ACME](/configuration/shared/tls/)
* Permitir leer la configuración desde la entrada estándar (-c stdin)
* Actualizar gVisor a 20220815.0

##### 2022/08/18

* Corregir la búsqueda de procesos con la pila lwIP
* Corregir un cierre inesperado del servidor Shadowsocks
* Corregir un cierre inesperado de TUN en Darwin
* Corregir la escritura del registro en un archivo

##### 2022/08/17

* Mejorar los transportes DNS asíncronos

##### 2022/08/16

* Agregar el elemento ip_version a las reglas de enrutamiento y DNS
* Agregar el saliente [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Agregar soporte para reglas de UID, usuario de Android y paquete al enrutamiento de [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Corregir la escritura simultánea en DNS

##### 2022/08/12

* Mejoras de rendimiento
* Agregar la opción UoT al saliente [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Agregar la opción UoT al saliente [Shadowsocks](/configuration/outbound/shadowsocks/) y compatibilidad con UoT a todos los entrantes

##### 2022/08/10

* Agregar un entrante [Naive](/configuration/inbound/naive/) con todas las funciones
* Corregir la opción del servidor DNS predeterminado [#9] (aportación de iKirby)

##### 2022/08/09

No hay registro de cambios anterior.

[#9]: https://github.com/SagerNet/sing-box/pull/9
