---
title: Список изменений
---

#### 1.15.0-beta.1

* Добавлена поддержка клиента и сервера IKEv2 **1**
* Улучшена совместимость клиента MASQUE **2**
* Исправления и улучшения

**1**:

Новые конечные точки [Клиент IKEv2](/configuration/endpoint/ikev2-client/) и [Сервер IKEv2](/configuration/endpoint/ikev2-server/) обеспечивают поддержку VPN на основе IKEv2/IPsec. Новый [DNS-сервер IKEv2](/configuration/dns/server/ikev2/) использует настройки DNS, полученные от VPN-сервера.

**2**:

[Клиент MASQUE](/configuration/endpoint/masque-client/) теперь поддерживает статические адреса туннеля и новые параметры протокола для совместимости с большим числом серверов.

#### 1.15.0-alpha.18

* Добавлена поддержка повторной аутентификации для конечной точки Tailscale **1**
* Исправления и улучшения

**1**:

Через графические клиенты, панель управления или команду `sing-box api tailscale reauthenticate` теперь можно повторно пройти аутентификацию для конечной точки [Tailscale](/configuration/endpoint/tailscale/) без выхода из учётной записи.

#### 1.14.9

* В сборках для iOS и tvOS из App Store параметр `tun.loopback_address` теперь отклоняется
* Исправления и улучшения

#### 1.15.0-alpha.17

* Версия tailscale обновлена до v1.106.3
* Исправления и улучшения

#### 1.14.8

* Исправления и улучшения

#### 1.15.0-alpha.16

* Исправления и улучшения

#### 1.14.7

* Исправления и улучшения

#### 1.15.0-alpha.15

* Исправления и улучшения

#### 1.14.6

* Исправления и улучшения

#### 1.15.0-alpha.14

* Прекращена поддержка go1.25 **1**
* Исправлен конфликт пакета настольного клиента для Linux с пакетом CLI **2**
* Версия quic-go обновлена до v0.66.0
* Версия tailscale обновлена до v1.106.1
* Исправления и улучшения

**1**:

Из-за сложностей с сопровождением для сборки sing-box 1.15.0 требуется Go версии 1.26.11 или новее.

**2**:

Пакет [настольного клиента](/clients/desktop/) (`SFL`) для Linux переименован из `sing-box` в `sfl` и больше не устанавливает `/usr/bin/sing-box`. Перед первой установкой нового пакета пользователям SFL нужно удалить старый пакет `sing-box`. Данные демона в `/var/lib/sing-box-daemon` сохранятся.

#### 1.14.5

* Версия NaiveProxy обновлена до 154.0.8037.49-2
* Исправлен конфликт пакета настольного клиента для Linux с пакетом CLI **1**
* Исправления и улучшения

**1**:

Пакет [настольного клиента](/clients/desktop/) (`SFL`) для Linux переименован из `sing-box` в `sfl` и больше не устанавливает `/usr/bin/sing-box`. Перед первой установкой нового пакета пользователям SFL нужно удалить старый пакет `sing-box`. Данные демона в `/var/lib/sing-box-daemon` сохранятся.

#### 1.15.0-alpha.13

* Исправления и улучшения

#### 1.14.4

* Исправления и улучшения

#### 1.15.0-alpha.12

* Исправления и улучшения

#### 1.15.0-alpha.11

* Исправления и улучшения

#### 1.14.3

* Исправления и улучшения

#### 1.15.0-alpha.10

* Исправления и улучшения

#### 1.15.0-alpha.9

* Версия NaiveProxy обновлена до 154.0.8037.49-2
* Исправления и улучшения

#### 1.15.0-alpha.8

* Добавлены элементы правил `dns_server_address` и `dns_search_domain` **1**
* Исправления и улучшения

**1**:

Новые элементы позволяют сопоставлять адреса серверов и домены поиска, которые DNS-серверы получают от системы, по DHCP или через VPN.

См. [Правило маршрутизации](/configuration/route/rule/#dns_server_address) и [Правило DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Исправления и улучшения

#### 1.15.0-alpha.7

* Добавлена поддержка клиента и сервера MASQUE **1**
* Добавлена поддержка HTTP/2, HTTP/3 и UDP для HTTP-прокси **2**
* Добавлено закрепление полного сертификата для TLS **3**
* Исправления и улучшения

**1**:

Новые конечные точки [Клиент MASQUE](/configuration/endpoint/masque-client/) и [Сервер MASQUE](/configuration/endpoint/masque-server/) обеспечивают проксирование IP поверх HTTP (CONNECT-IP) с поддержкой HTTP/1.1, HTTP/2 и HTTP/3, назначения адресов и объявления маршрутов. Они могут использовать внутренний сетевой стек или системный интерфейс TUN.

**2**:

Реализация HTTP-прокси переписана. Входящие и исходящие HTTP теперь поддерживают HTTP/2, HTTP/3 и проксирование UDP через CONNECT-UDP.

Исходящие HTTP теперь используют HTTP/2 по умолчанию с автоматическим откатом к HTTP/1.1. Конфигурации, использующие `path` или заголовок `Host`, продолжают использовать HTTP/1.1. HTTP/3 можно включить с помощью параметра `version`.

Под «MASQUE VPN» обычно подразумевают CONNECT-IP. Сочетание CONNECT и CONNECT-UDP расширяет возможности HTTP-прокси. В IETF протоколы CONNECT-UDP и CONNECT-IP вместе называют [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Традиционный метод CONNECT для проксирования TCP сам по себе к протоколам MASQUE не относится.

См. [Входящий HTTP](/configuration/inbound/http/) и [Исходящий HTTP](/configuration/outbound/http/).

**3**:

Новые параметры TLS `certificate_sha256` и `client_certificate_sha256` закрепляют хеш SHA-256 всего сертификата, дополняя существующие параметры закрепления открытого ключа.

См. [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Исправления и улучшения

#### 1.15.0-alpha.5

* Добавлена поддержка Tailcat **1**
* Исправления и улучшения

**1**:

[Tailcat](https://github.com/tailscale/tailcat) — это плоскость данных Tailscale без плоскости управления. Туннели WireGuard типа «точка — точка» устанавливаются через DERP с поддержкой обхода NAT.

См. [Входящий Tailcat](/configuration/inbound/tailcat/) и [Исходящий Tailcat](/configuration/outbound/tailcat/).

Служба DERP может проверять клиентов Tailcat с помощью новых параметров `verify_client_inbound` и `verify_client_key`, см. [Служба DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Исправления и улучшения

#### 1.14.1

* Исправления и улучшения

#### 1.15.0-alpha.3

* Новый стек TCP/IP значительно повысил производительность TUN **1**
* Исправления и улучшения

**1**:

Начиная с версии 1.15.0 sing-tun использует собственный стек TCP/IP. По сравнению со всеми предыдущими реализациями он обеспечивает значительно более высокую пиковую производительность и энергоэффективность и потребляет меньше памяти. Чтобы использовать его, удалите параметр `stack`.

Параметр `stack` устарел и будет удалён в sing-box 1.17.0. См. [Миграция](/migration/#миграция-стека-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Реализована полнофункциональная поддержка `auto_redirect` для Android **1**
* Добавлен параметр конечной точки `on_demand` **2**
* Добавлена буферизация записи файла кэша **3**
* Исправления и улучшения

**1**:

`auto_redirect` теперь полностью поддерживается на Android через root-службу графического клиента или root-оболочку.

См. [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Этот параметр позволяет при необходимости отключать конечную точку.

См. [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Клиент OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) и [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

См. [Файл кэша](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Основные изменения с версии 1.13

* Клиенты для iOS и tvOS снова доступны в [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Добавлена поддержка клиента и сервера OpenVPN **2**
* Добавлена поддержка клиента OpenConnect **3**
* Добавлена поддержка протокола Snell **4**
* Добавлены пересылка трафика на уровне L3 и исходящий bridge **5**
* Добавлена поддержка сетевых пространств имён **6**
* Представляем службу API sing-box, панель управления sing-box Dashboard и удалённое управление **7**
* Добавлена команда `api` **8**
* Добавлены службы USB/IP **9**
* Добавлена служба Hysteria Realm и поддержка обхода NAT для Hysteria2 **10**
* Для Hysteria2 добавлены имитация отпечатка QUIC в Chrome, настройка профиля BBR, случайный выбор интервала смены порта и обфускация gecko **11**
* В правила DNS добавлены действие `evaluate`, поля сопоставления ответа и параллельная проверка DNS-ответов **12**
* `ip_version` и `query_type` теперь также действуют при внутренних DNS-запросах **13**
* Устранена неоднозначность при сопоставлении наборов правил **14**
* Добавлен оптимистичный кэш DNS **15**
* Добавлены параметры тайм-аута DNS-запросов **16**
* Добавлены DNS-сервер mDNS и элемент правил DNS `preferred_by` **17**
* Добавлены элементы правил `source_mac_address` и `source_hostname` **18**
* Режим DNS для TUN теперь можно настроить, а DNS-запросы интерфейса перехватываются по умолчанию **19**
* Добавлены новые параметры UDP NAT **20**
* Добавлена поддержка `sniff` при предварительном сопоставлении **21**
* Унифицирован HTTP-клиент **22**
* Унифицированы параметры HTTP/2 и QUIC **23**
* Поддержка ACME переведена на систему поставщиков сертификатов **24**
* Добавлены поставщики сертификатов Cloudflare Origin CA и Tailscale **25**
* Добавлена подмена TLS **26**
* Добавлены движки TLS для Windows и платформ Apple, а также движок HTTP для платформ Apple **27**
* Добавлены SSH-сервер Tailscale и поддержка Taildrop **28**
* Добавлена поддержка JSON Schema **29**
* Для наборов правил добавлена поддержка нескольких тегов и параметра `initial_path` **30**
* В правила маршрутизации, правила DNS и автономные правила добавлен элемент `package_name_regex`
* В правила DNS добавлены элементы `query_client_subnet` и `query_dnssec`, а в параметры действий этих правил — `remove_client_subnet`
* Добавлены параметры алгоритмов шифрования, MAC и обмена ключами для исходящего SSH
* Добавлен входящий cloudflared
* Добавлены параметры TUN `include_mac_address` и `exclude_mac_address`
* Добавлен параметр TLS `handshake_timeout`
* Для Tailscale добавлены параметры `listen_port` и `accept_search_domain`
* При форматировании теперь сохраняются комментарии
* Как и планировалось, удалены [устаревшие функции](/deprecated/)
* Представляем [sing-box for Desktop](/clients/desktop/) для Windows и Linux **31**
* Добавлена сборка для iOS с джейлбрейком **32**
* В клиентах для платформ Apple, Android и настольных систем добавлены автодополнение в редакторе JSON, отчёт об энергопотреблении и шифрование экспортируемых отчётов, а также улучшен механизм обновления
* Добавлены каналы выпуска beta, testing и oldstable для пакетов Linux и образов Docker **33**
* Прекращена поддержка go1.24 **34**
* Версия quic-go обновлена до v0.61.0
* Версия gVisor обновлена до 20260727.0
* Версия Tailscale обновлена до v1.102.1
* Версия uTLS обновлена до v1.8.7
* Версия NaiveProxy обновлена до v150.0.7871.63-2

**1**:

Клиенты для платформ Apple перешли на новую учётную запись разработчика Apple. Клиенты для iOS и tvOS снова доступны в App Store под названием sing-box MT. Пользователям прежней версии из App Store (sing-box VT) нужно установить новое приложение.

Из-за ограничений на права приложений SFM больше не распространяется через App Store для macOS. Используйте [автономную версию](/clients/apple/#загрузка-автономная-версия-для-macos-download-macos-standalone-version). Профили и настройки из прежнего приложения автоматически не переносятся. См. раздел [Миграция](/migration/#миграция-данных-автономного-клиента-macos-migrate-the-macos-standalone-client-data).

**2**:

Новые конечные точки [Клиент OpenVPN](/configuration/endpoint/openvpn-client/) и [Сервер OpenVPN](/configuration/endpoint/openvpn-server/) совместимы со стандартными клиентами и серверами OpenVPN. Они поддерживают режим со статическим ключом, устаревшие шифры и алгоритмы хеширования, а также проверку сертификатов по правилам OpenVPN. Можно настроить адресацию в туннеле, расчёт MSS, размер окна защиты от повторного воспроизведения пакетов, таймеры и повторное согласование TLS. Новый [DNS-сервер OpenVPN](/configuration/dns/server/openvpn/) использует настройки DNS, переданные сервером OpenVPN. Пройти интерактивную аутентификацию на стороне клиента можно в графических клиентах sing-box и на [панели управления](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Новая конечная точка [Клиент OpenConnect](/configuration/endpoint/openconnect/) поддерживает VPN-серверы Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure и Juniper Network Connect. Доступны единый вход (SSO) для AnyConnect, использование существующих сеансов аутентификации, аутентификация с помощью токена Bearer по OIDC, сжатие AnyConnect и проверка хоста Fortinet через [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Новый [DNS-сервер OpenConnect](/configuration/dns/server/openconnect/) использует переданные сервером резолверы для раздельного разрешения DNS-имён. Пройти интерактивную аутентификацию можно в графических клиентах sing-box и на [панели управления](https://github.com/SagerNet/sing-box-dashboard).

**4**:

В Surge считают, что закрытый исходный код и ограниченное распространение помогут сохранить незаметность [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell), но в 2026 году это уже невозможно. При этом у Snell по-прежнему есть преимущества перед другими протоколами со случайным трафиком, в том числе мультиплексирование с полной семантикой TCP и разнообразие характеристик трафика. Поэтому мы решили не изобретать велосипед и [реализовали Snell на Go](https://github.com/SagerNet/sing-snell). Поддерживаются все возможности, кроме QUIC-прокси v5. По поведению наша реализация максимально близка к официальной, а по производительности как минимум не уступает ей.

См. [Входящий Snell](/configuration/inbound/snell/) и [Исходящий Snell](/configuration/outbound/snell/).

**5**:

В sing-box 1.13.0 появилась поддержка проксирования ICMP. Теперь трафик TCP и UDP от входящих уровня L3 (TUN, WireGuard и Tailscale) также можно пересылать напрямую на конечные точки WireGuard и Tailscale на уровне L3, без преобразования из L3 в L4.

Новый исходящий [`bridge`](/configuration/outbound/bridge/) — аналог `direct` на уровне L3. Он пересылает трафик L3 (TCP, UDP и ICMP) из TUN или других конечных точек L3 напрямую через сетевой интерфейс. Для работы нужны повышенные привилегии. Поддерживаются Linux, macOS, Windows (через WinDivert), Android с правами root и iOS с джейлбрейком. С этим исходящим также работает элемент правил маршрутизации [`preferred_by`](/configuration/route/rule/#preferred_by).

См. [Предварительное сопоставление](/configuration/shared/pre-match/).

**6**:

Новый параметр [`network_namespaces`](/configuration/network-namespace/) определяет сетевые пространства имён Linux для входящих и исходящих. На пространство имён можно сослаться по тегу в новом поле [`netns`](/configuration/inbound/tun/#netns) для TUN и в существующих полях `netns` в настройках [прослушивания](/configuration/shared/listen/#netns) и [подключения](/configuration/shared/dial/#netns).

При выборе типа [`unshare`](/configuration/network-namespace/unshare/) пространство имён создаётся при запуске без прав root. Даже без этих прав sing-box может создать внутри него интерфейс TUN с поддержкой `auto_route` и `auto_redirect`. Войти в пространство имён можно с помощью `nsenter`.

**7**:

Новая [служба API sing-box](/configuration/service/api/) — это gRPC-сервер для наблюдения за работающим экземпляром sing-box и управления им. Он предоставляет тот же интерфейс, которым локально пользуются графические клиенты. Доступны состояние службы, журналы, группы исходящих (выбор и проверка по URL), режим Clash, отслеживание соединений, а также инструменты для проверки качества сети, тестирования STUN и работы с Tailscale. С помощью параметра [`dashboard`](/configuration/service/api/#dashboard) служба также может загружать и обновлять [sing-box-dashboard](/configuration/service/api/#dashboard) и предоставлять доступ к панели управления прямо через свой порт.

Графические клиенты могут управлять удалёнными экземплярами sing-box, в которых запущена служба API. Новый веб-клиент [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) для этой службы предоставляет почти те же возможности, что и графические клиенты. Общедоступный экземпляр находится по адресу <http://sing-box-dashboard.sagernet.org> (короткий адрес — dash.sing-box.app).

**8**:

Новая команда `sing-box api` — клиент командной строки для [службы API](/configuration/service/api/). Она поддерживает те же операции, что и графические клиенты и панель управления.

**9**:

Новые службы [Сервер USB/IP](/configuration/service/usbip-server/) и [Клиент USB/IP](/configuration/service/usbip-client/) позволяют экспортировать и импортировать USB-устройства по протоколу [USB/IP](https://usbip.sourceforge.net/). В их основе лежит [sing-usbip](https://github.com/SagerNet/sing-usbip) с поддержкой горячего подключения и совместимостью со стандартным USB/IP. Локальные устройства, выбранные в конфигурации (`provider: default`), экспортируются через командную строку в Linux, Windows и macOS. Для этого нужны повышенные привилегии, а в macOS также потребуется сборка с CGO и отключённая защита целостности системы (System Integrity Protection). При использовании `provider: dynamic` устройства во время работы предоставляют графические клиенты или [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) через службу API.

**10**:

Новая [служба Hysteria Realm](/configuration/service/hysteria-realm/) помогает клиентам и серверам Hysteria2 устанавливать соединения через NAT. Серверы Hysteria2 за NAT регистрируются в службе с помощью нового поля [`realm`](/configuration/inbound/hysteria2/#realm) во входящем, а клиенты подключаются к ним через эту службу с помощью нового поля [`realm`](/configuration/outbound/hysteria2/#realm) в исходящем. Параметр [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ограничивает подключения к службе одной версией IP, а [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) поддерживает проброс UDP-порта на локальном шлюзе с помощью UPnP или NAT-PMP.

**11**:

По умолчанию клиенты Hysteria2 теперь имитируют рукопожатие QUIC в Chrome. Это затрудняет распознавание трафика по отпечатку рукопожатия. Поскольку Chrome не заявляет о поддержке Ed25519, при подключении к серверам с сертификатами Ed25519 рукопожатие завершается ошибкой. См. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Также добавлены параметры [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) и [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). Помимо `salamander`, для обфускации трафика QUIC теперь доступен новый метод `gecko` с настраиваемыми параметрами [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) и [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Поля сопоставления ответа ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) и [`response_extra`](/configuration/dns/rule/#response_extra)) позволяют проверять содержимое DNS-ответа. Эти поля действуют при включённом новом параметре [`match_response`](/configuration/dns/rule/#match_response). Ответ сохраняет предшествующее действие [`evaluate`](/configuration/dns/rule_action/#evaluate) в правиле DNS. Его также можно вернуть напрямую с помощью действия [`respond`](/configuration/dns/rule_action/#respond).

Действие `evaluate` может присвоить каждому ответу тег `tag`. Это позволяет хранить сразу несколько проверенных ответов и выбирать нужный с помощью правил `match_response` с соответствующими тегами. Новое поле [`race`](/configuration/dns/rule_action/#race) позволяет параллельно проверять правила, зависящие от ответа. Применяется первое сработавшее правило, а остальные запросы отменяются. Параметр `speculative` позволяет запускать запросы `evaluate` и `route` ещё до завершения параллельной проверки правил.

В правилах DNS устарели прежние поля фильтрации адресов (`ip_cidr` и `ip_is_private` без `match_response`), параметр действия `strategy` и элемент правила `rule_set_ip_cidr_accept_empty`. Все три устаревшие возможности будут удалены в sing-box 1.16.0. См. раздел [Миграция](/migration/#миграция-полей-фильтрации-адресов-на-сопоставление-ответов-migrate-address-filter-fields-to-response-matching).

**13**:

Теперь поля `ip_version` и `query_type` в правилах DNS, а также поле `query_type` в подключённых наборах правил учитываются при каждой проверке правил DNS. Это касается и внутренних запросов на разрешение доменов без указания конкретного DNS-сервера (например, при действии `resolve` в правиле маршрутизации без указания `server`). В одной конфигурации DNS эти поля больше нельзя сочетать с полями, объявленными устаревшими в пункте **12**. При запуске такая конфигурация отклоняется. См. раздел [Миграция](/migration/#изменения-поведения-ip_version-и-query_type-в-правилах-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

До сих пор сопоставление наборов правил описывалось как объединение полей правил из набора с полями правила, которое на этот набор ссылается. Однако такое описание интуитивно понятно лишь в том случае, когда набор содержит единственное правило `default` без `invert`. Теперь поля объединяются только в этом случае. Любой другой подключённый набор проверяется как `other field` и даёт совпадение, если хотя бы одно из его правил срабатывает самостоятельно. Раньше поведение в этих случаях было фактически неопределённым, неочевидным и трудным для понимания. Поэтому мы не считаем, что изменение нарушает совместимость, за исключением конфигураций, которые работали, хотя их авторы и сами не понимали почему.

**15**:

Оптимистичный кэш DNS сразу возвращает ответ с истёкшим сроком действия и обновляет его в фоновом режиме. Это сокращает задержку самых медленных повторных запросов. Кэш включается параметром [`optimistic`](/configuration/dns/#optimistic) в настройках DNS. Чтобы сохранять его между перезапусками, используйте новый параметр файла кэша [`store_dns`](/configuration/experimental/cache-file/#store_dns). Для отдельных запросов можно задать поле [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) в действиях правил DNS и в действии `resolve` правил маршрутизации.

Параметр DNS `independent_cache` и параметр файла кэша `store_rdrc` (его заменяет `store_dns`) устарели. Оба будут удалены в sing-box 1.16.0. См. раздел [Миграция](/migration/#миграция-независимого-кэша-dns-migrate-independent-dns-cache).

**16**:

Добавлен параметр [`dns.timeout`](/configuration/dns/#timeout). Его можно переопределить для отдельных запросов в [действии правила DNS](/configuration/dns/rule_action/#timeout) и [действии `resolve` правила маршрутизации](/configuration/route/rule_action/#timeout). В [`domain_resolver`](/configuration/shared/dial/#domain_resolver) также добавлено поле `timeout`.

**17**:

Новый [DNS-сервер mDNS](/configuration/dns/server/mdns/) отправляет запросы по локальной сети с помощью многоадресной рассылки. Стандартный [локальный DNS-сервер](/configuration/dns/server/local/) теперь также разрешает имена `*.local.` и обрабатывает запросы к обратным зонам адресов IPv4 и IPv6 типа link-local. Новый параметр [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) позволяет отвечать на запросы об именах хостов из одной метки по данным [резолвера соседей](/configuration/shared/neighbor/).

Новый элемент правил DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) сопоставляет домены, которые указанные DNS-серверы считают предпочтительными. Поддерживаются серверы типов `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` и `resolved`.

**18**:

Добавлены элементы правил для сопоставления устройств в локальной сети по MAC-адресу и имени хоста с помощью [разрешения соседей](/configuration/shared/neighbor/). Поддерживаются Linux и macOS, а также графические клиенты для Android и macOS.

См. [Правило маршрутизации](/configuration/route/rule/#source_mac_address) и [Правило DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Во входящий TUN добавлены параметры [`dns_mode`](/configuration/inbound/tun/#dns_mode) и [`dns_address`](/configuration/inbound/tun/#dns_address). В режиме `hijack`, который используется по умолчанию, теперь задаются системные настройки DNS интерфейса (через `systemd-resolved` в Linux и отдельно для каждого интерфейса в Windows и на платформах Apple). Также настраивается перехват DNS на уровне системы. В Linux используются правило `iproute2` и, при включённом `auto_redirect`, DNAT в nftables. В Windows при включённом `strict_route` применяются фильтры WFP.

**20**:

Новые поля [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) и [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) в настройках [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) задают режимы сопоставления и фильтрации NAT и максимальное число сеансов UDP NAT для входящих TUN и TProxy и конечной точки WireGuard.

**21**:

Действие `sniff` теперь работает при предварительном сопоставлении UDP-соединений.

См. [Предварительное сопоставление](/configuration/shared/pre-match/#sniff).

**22**:

Новый параметр верхнего уровня [`http_clients`](/configuration/shared/http-client/) позволяет определять HTTP-клиенты для многократного использования, задавая движок, версию, параметры подключения, TLS, HTTP/2 и QUIC. Компоненты, отправляющие исходящие HTTP-запросы (удалённые наборы правил, поставщики сертификатов ACME и Cloudflare Origin CA, а также `verify_client_url` службы DERP), теперь принимают встроенный объект HTTP-клиента или тег записи из `http_clients`. Они заменяют поля подключения и TLS, которые раньше задавались отдельно в каждом компоненте.

Параметр [`route.default_http_client`](/configuration/route/#default_http_client) задаёт HTTP-клиент по умолчанию для удалённых наборов правил. Прежний механизм выбора исходящего по умолчанию при полностью пустом `http_clients` устарел. Его и устаревший параметр `download_detour` удалённых наборов правил удалят в sing-box 1.16.0.

**23**:

Параметры [HTTP/2](/configuration/shared/http2/) и [QUIC](/configuration/shared/quic/) теперь общие для исходящих на базе QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) и HTTP-клиентов, использующих HTTP/2 или HTTP/3.

Поля настройки Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` и `disable_mtu_discovery` устарели и будут удалены в sing-box 1.16.0.

**24**:

Встроенные параметры ACME в TLS устарели. Их заменяет система [поставщиков сертификатов](/configuration/shared/certificate-provider/). Ссылка на поставщика задаётся в новом поле TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). У поставщика [ACME](/configuration/shared/certificate-provider/acme/) появились параметры `account_key`, `key_type`, `profile` (в том числе для сертификатов на IP-адреса) и `http_client`, а у поставщиков для [проверки DNS-01](/configuration/shared/dns01_challenge/) — параметры `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` и `override_domain`. См. раздел [Миграция](/migration/#миграция-встроенного-acme-на-поставщика-сертификатов-migrate-inline-acme-to-certificate-provider).

**25**:

См. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) и [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

В настройки исходящего TLS добавлены поля [`spoof`](/configuration/shared/tls/#spoof) и [`spoof_method`](/configuration/shared/tls/#spoof_method), а в действия правил маршрутизации — поля [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) и [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Если включить эту функцию, перед началом настоящего рукопожатия отправляется поддельный ClientHello с разрешённым значением SNI, чтобы ввести в заблуждение промежуточные устройства, фильтрующие трафик по SNI. В Linux и macOS требуются привилегии `CAP_NET_RAW` и `CAP_NET_ADMIN` либо права root, в Windows — права администратора (ARM64 не поддерживается).

**27**:

В Windows начиная со сборки 17763 новое значение `windows` параметра [`engine`](/configuration/shared/tls/#engine) для исходящего TLS позволяет выполнять рукопожатие TLS с помощью Schannel через SSPI.

Новое значение `apple` параметра `engine` для исходящего TLS позволяет выполнять рукопожатие TLS через `Network.framework`, а значение `apple` [параметра `engine` HTTP-клиента](/configuration/shared/http-client/#engine) — отправлять HTTP-запросы через `NSURLSession`.

**28**:

Новое поле [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) запускает SSH-сервер Tailscale на порту 22 в сети tailnet. Доступ регулируется списком контроля доступа SSH в консоли администратора Tailscale.

Конечные точки [Tailscale](/configuration/endpoint/tailscale/) теперь также поддерживают [Taildrop](https://tailscale.com/kb/1106/taildrop). Полученные файлы сохраняются в каталоге, заданном параметром [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Отправлять файлы и управлять ими можно через графические клиенты, панель управления или команду `sing-box api`.

**29**:

Для конфигурации sing-box теперь доступна [JSON Schema](/configuration/schema/), которая позволяет использовать автодополнение и проверку конфигурации в совместимых редакторах. Новое поле верхнего уровня `$schema` позволяет выбрать схему, опубликованную вместе с документацией, а новая команда `sing-box schema` создаёт схему для текущего исполняемого файла с учётом тегов сборки.

**30**:

В поле [`tag`](/configuration/rule-set/#tag) набора правил теперь можно указать список тегов, чтобы сразу определить несколько наборов с одинаковыми остальными параметрами. Вместо `{tag}` в поле `path` или `url` поочерёдно подставляется каждый тег. Новый параметр [`initial_path`](/configuration/rule-set/#initial_path) задаёт начальное содержимое удалённых наборов правил.

**31**:

Новый клиент [sing-box for Desktop](/clients/desktop/) предоставляет те же возможности, что и другие стандартные графические клиенты sing-box. Он доступен для Windows 10 и новее (x64 / x86 / arm64) и Linux (x64 / arm64 / armv7l). Скачать его можно на странице [релизов GitHub](https://github.com/SagerNet/sing-box/releases).

**32**:

В [релизах GitHub](https://github.com/SagerNet/sing-box/releases) доступна новая сборка клиента [sing-box for Apple](/clients/apple/) для iOS с джейлбрейком. Она распространяется в виде пакета `.deb` для iOS 15.0 и новее с джейлбрейком типа rootless (`SFI-iphoneos-arm64.deb`). В отличие от сборок из App Store и TestFlight, эта сборка позволяет запускать на устройстве [SSH-сервер Tailscale](/configuration/endpoint/tailscale/#ssh_server) и поддерживает [сопоставление по процессу](/configuration/route/rule/#process_name) в правилах маршрутизации и DNS.

**33**:

Пакеты для Linux и образы Docker теперь публикуются по четырём каналам. `sing-box` / `latest` — стабильный выпуск, `sing-box-beta` / `latest-beta` — предварительный выпуск стабильной ветки, `sing-box-testing` / `latest-testing` — тестовая ветка, `sing-box-oldstable` / `latest-oldstable` — предыдущая стабильная ветка.

**34**:

Из-за сложностей с сопровождением для сборки sing-box 1.14.0 требуется Go версии 1.25 или новее.

#### 1.14.0-rc.5

* Исправления и улучшения

#### 1.13.21

* Исправления и улучшения

#### 1.14.0-rc.4

* Исправления и улучшения

#### 1.13.20

* Исправления и улучшения

#### 1.14.0-rc.2

* Клиенты для платформ Apple переведены на новую учётную запись разработчика Apple **1**
* Исправления и улучшения

**1**:

В автономный клиент для macOS профили и настройки автоматически не переносятся. См. раздел [Миграция](/migration/#миграция-данных-автономного-клиента-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Исправления и улучшения

#### 1.13.19

* Исправления и улучшения

#### 1.14.0-beta.16

* Исправления и улучшения

#### 1.14.0-beta.15

* Добавлена команда `api` **1**
* Добавлена поддержка Taildrop **2**
* Добавлен параметр `listen_port` для конечной точки Tailscale
* Исправления и улучшения

**1**:

Новая команда `sing-box api` — клиент командной строки для [службы API](/configuration/service/api/). Она поддерживает те же операции, что и графические клиенты и панель управления.

**2**:

Конечные точки [Tailscale](/configuration/endpoint/tailscale/) теперь поддерживают [Taildrop](https://tailscale.com/kb/1106/taildrop) — функцию обмена файлами Tailscale. Полученные файлы сохраняются в каталоге, заданном новым параметром [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (по умолчанию `Taildrop`). Отправлять файлы и управлять ими можно через графические клиенты, панель управления или новую команду `sing-box api`.

#### 1.14.0-beta.14

* Исправления и улучшения

#### 1.13.18

* Версия naiveproxy обновлена до v150.0.7871.63-1
* Исправления и улучшения

#### 1.14.0-beta.10

* Исправления и улучшения

#### 1.14.0-beta.7

* Добавлена имитация QUIC-отпечатка Chrome в Hysteria2 **1**
* Версия quic-go обновлена до v0.61.0
* Версия tailscale обновлена до v1.102.1
* Версия gvisor обновлена до 20260727.0
* Исправления и улучшения

**1**:

По умолчанию клиенты Hysteria2 теперь имитируют рукопожатие QUIC в Chrome. Это затрудняет распознавание трафика по отпечатку рукопожатия. Поскольку Chrome не заявляет о поддержке Ed25519, при подключении к серверам с сертификатами Ed25519 рукопожатие завершается ошибкой. См. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Метаданные клиента по умолчанию удаляются из запросов AnyTLS **1**
* Версия naiveproxy обновлена до v150.0.7871.63-1
* Исправления и улучшения

**1**:

Мы обнаружили, что клиент AnyTLS отправляет метаданные, которые **сервер с открытым исходным кодом не использует**. По имеющимся сообщениям, некоторые поставщики используют их для профилирования и дискриминации пользователей. Теперь по умолчанию эти поля пусты, а при необходимости их можно настроить. См. раздел [Метаданные клиента AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Метаданные клиента по умолчанию удаляются из запросов AnyTLS **1**
* Исправления и улучшения

**1**:

Мы обнаружили, что клиент AnyTLS отправляет метаданные, которые **сервер с открытым исходным кодом не использует**. По имеющимся сообщениям, некоторые поставщики используют их для профилирования и дискриминации пользователей. Теперь по умолчанию эти поля пусты, а при необходимости их можно настроить. См. раздел [Метаданные клиента AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Исправления и улучшения

#### 1.13.15

* Исправления и улучшения

#### 1.14.0-beta.2

* Добавлена поддержка [JSON Schema](/configuration/schema/) **1**
* Исправления и улучшения

**1**:

Для конфигурации sing-box теперь доступна JSON Schema, которая позволяет использовать автодополнение и проверку конфигурации в совместимых редакторах. Новое поле верхнего уровня `$schema` позволяет выбрать схему, опубликованную вместе с документацией, а новая команда `sing-box schema` создаёт схему для текущего исполняемого файла с учётом тегов сборки.

Мы также улучшили работу редактора JSON в графических клиентах для macOS, Android, Windows и Linux и добавили поддержку автодополнения на основе схемы.

#### 1.14.0-beta.1

* Устранена неоднозначность при сопоставлении наборов правил **1**
* Добавлена поддержка параллельной проверки DNS-ответов **2**
* Исправления и улучшения

**1**:

До сих пор сопоставление наборов правил описывалось как объединение полей правил из набора с полями правила, которое на этот набор ссылается. Однако такое описание интуитивно понятно лишь в том случае, когда набор содержит единственное правило `default` без `invert`. Теперь поля объединяются только в этом случае. Любой другой подключённый набор проверяется как `other field` и даёт совпадение, если хотя бы одно из его правил срабатывает самостоятельно. Раньше поведение в этих случаях было фактически неопределённым, неочевидным и трудным для понимания. Поэтому мы не считаем, что изменение нарушает совместимость, за исключением конфигураций, которые работали, хотя их авторы и сами не понимали почему.

**2**:

Действие [`evaluate`](/configuration/dns/rule_action/#evaluate) теперь может присвоить каждому ответу тег `tag`. Это позволяет хранить сразу несколько проверенных ответов и выбирать нужный с помощью правил [`match_response`](/configuration/dns/rule/#match_response) с соответствующими тегами. Новое поле [`race`](/configuration/dns/rule_action/#race) позволяет параллельно проверять правила, зависящие от ответа. Применяется первое сработавшее правило, а остальные запросы отменяются. Параметр `speculative` позволяет запускать запросы `evaluate` и `route` ещё до завершения параллельной проверки правил. Это сокращает задержку, но результаты части запросов могут не пригодиться.

#### 1.14.0-alpha.50

* Улучшена совместимость с OpenVPN **1**
* Улучшена совместимость с OpenConnect **2**
* Добавлена поддержка проверки хоста Fortinet **3**
* Исправления и улучшения

**1**:

Клиент и сервер OpenVPN теперь совместимы с большим числом существующих конфигураций. Добавлены режим со статическим ключом, дополнительные устаревшие шифры и алгоритмы хеширования, а также совместимые с OpenVPN проверки назначения и профиля сертификата, использования и расширенного использования ключа. Поддерживается больше параметров OpenVPN для адресации в туннеле, расчёта MSS, настройки окна защиты от повторного воспроизведения пакетов, таймеров и повторного согласования TLS. Новый [DNS-сервер OpenVPN](/configuration/dns/server/openvpn/) может использовать как современные, так и устаревшие параметры DNS, передаваемые серверами OpenVPN. Сервер sing-box может передавать параметры в обоих форматах.

**2**:

Клиент OpenConnect теперь поддерживает существующие сеансы аутентификации, аутентификацию по OIDC с токеном Bearer, дополнительные поля платформы и идентификации мобильных устройств AnyConnect, а также сжатие AnyConnect. Можно настроить MTU, интервалы DPD и повторного подключения, TCP keep-alive, параметры доверия TLS и закрепление сертификатов. Новый [DNS-сервер OpenConnect](/configuration/dns/server/openconnect/) может использовать переданные сервером резолверы split-DNS, а при включении соответствующего параметра — и резолверы общего назначения.

**3**:

Конечная точка [Клиент OpenConnect](/configuration/endpoint/openconnect/) теперь может отправлять результаты проверки хоста Fortinet с помощью нового параметра [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Добавлена поддержка SSO для AnyConnect **1**
* Добавлена поддержка Linux в [настольном клиентском приложении](/clients/desktop/) **2**
* Исправления и улучшения

**1**:

Конечная точка [Клиент OpenConnect](/configuration/endpoint/openconnect/) теперь поддерживает единый вход (SSO) на серверы Cisco AnyConnect через графические клиенты sing-box.

**2**:

Клиент [sing-box for Desktop](/clients/desktop/) для Linux (x64 / arm64 / armv7l) теперь можно скачать на странице [релизов GitHub](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Добавлена поддержка клиента и сервера OpenVPN **1**
* Добавлена поддержка клиента OpenConnect **2**
* Исправления и улучшения

**1**:

Новые конечные точки [Клиент OpenVPN](/configuration/endpoint/openvpn-client/) и [Сервер OpenVPN](/configuration/endpoint/openvpn-server/) совместимы со стандартными клиентами и серверами OpenVPN. Пройти интерактивную аутентификацию на стороне клиента можно в графических клиентах sing-box и на [панели управления](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Новая конечная точка [Клиент OpenConnect](/configuration/endpoint/openconnect/) поддерживает VPN-серверы Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure и Juniper Network Connect. Пройти интерактивную аутентификацию можно в графических клиентах sing-box и на [панели управления](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Добавлена поддержка нескольких тегов для наборов правил **1**
* Добавлены новые параметры UDP NAT **2**
* Исправления и улучшения

**1**:

В поле [`tag`](/configuration/rule-set/#tag) набора правил теперь можно указать список тегов, чтобы сразу определить несколько наборов с одинаковыми остальными параметрами. Вместо `{tag}` в поле `path` или `url` поочерёдно подставляется каждый тег.

**2**:

Новые поля [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) и [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) в настройках [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) задают режимы сопоставления и фильтрации NAT и максимальное число сеансов UDP NAT для входящих TUN и TProxy и конечной точки WireGuard.

#### 1.14.0-alpha.45

* Улучшено клиентское приложение для Windows **1**
* Исправления и улучшения

**1**:

В [клиент для Windows](/clients/desktop/) добавлены средство обновления и поддержка встроенной в Windows функции обмена профилями sing-box и файлами JSON. Исправлена работа терминала Tailscale SSH. В графическом клиенте [SSH-сервер Tailscale](/configuration/endpoint/tailscale/#ssh_server) теперь может открывать сеансы для любого локального пользователя. В клиенте командной строки сеансы по-прежнему доступны только пользователю, от имени которого запущен sing-box. Кроме того, теперь по умолчанию отклоняются конфигурации, использующие привилегии, не связанные с сетью. Чтобы разрешить такие конфигурации, можно включить небезопасный режим.

#### 1.14.0-alpha.44

* Представляем наше [новое клиентское приложение для Windows](/clients/desktop/) **1**
* Исправления и улучшения

**1**:

Новый [клиент для Windows](/clients/desktop/) предоставляет те же возможности, что и другие стандартные графические клиенты sing-box. Он доступен для Windows 10 и новее (x64 / x86 / arm64). Установщик можно скачать на странице [релизов GitHub](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Добавлена поддержка сетевых пространств имён **1**
* Исправления и улучшения

**1**:

Новый параметр [`network_namespaces`](/configuration/network-namespace/) определяет сетевые пространства имён Linux для входящих и исходящих. На пространство имён можно сослаться по тегу в новом поле [`netns`](/configuration/inbound/tun/#netns) для TUN и в существующих полях `netns` в настройках [прослушивания](/configuration/shared/listen/#netns) и [подключения](/configuration/shared/dial/#netns).

При выборе типа [`unshare`](/configuration/network-namespace/unshare/) пространство имён создаётся при запуске без прав root. Даже без этих прав sing-box может создать внутри него интерфейс TUN с поддержкой `auto_route` и `auto_redirect`. Войти в пространство имён можно с помощью `nsenter`.

#### 1.14.0-alpha.42

* Исправления и улучшения

#### 1.14.0-alpha.41

* Добавлена поддержка bridge на Windows **1**
* Добавлена поддержка `preferred_by` для bridge **2**
* Добавлено ограничение версии IP для realm в Hysteria2 **3**
* Добавлен проброс портов для realm в Hysteria2 **4**
* Исправления и улучшения

**1**:

Исходящий [`bridge`](/configuration/outbound/bridge/) теперь поддерживается в Windows, реализован через WinDivert и требует прав администратора.

**2**:

Исходящий [`bridge`](/configuration/outbound/bridge/) теперь работает с элементом правил маршрутизации [`preferred_by`](/configuration/route/rule/#preferred_by). Рекомендуем использовать `preferred_by` как условие в правиле `route`. Этот элемент срабатывает только при [предварительном сопоставлении](/configuration/shared/pre-match/) и исключает локальные адреса, которые нельзя маршрутизировать.

**3**:

Новое поле [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) во входящем и исходящем ограничивает подключения к службе Realm одной версией IP. Это касается STUN, пробивки NAT и установленного в результате пути QUIC.

**4**:

Новое поле [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) во входящем и исходящем поддерживает проброс UDP-порта на локальном шлюзе через UPnP или NAT-PMP. На шлюзах с поддержкой этих протоколов это повышает надёжность пробивки NAT.

#### 1.14.0-alpha.40

* Добавлен исходящий bridge **1**
* Исправления и улучшения

**1**:

Новый исходящий `bridge` — аналог `direct` на уровне L3. Он пересылает трафик L3 (TCP, UDP и ICMP) из TUN или других конечных точек L3 напрямую через сетевой интерфейс без преобразования из L3 в L4. Для работы нужны повышенные привилегии. Поддерживаются Linux, macOS, Android с правами root и iOS с джейлбрейком.

См. [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Добавлена поддержка пересылки на уровне L3 **1**
* Исправления и улучшения

**1**:

В sing-box 1.13.0 появилась поддержка проксирования ICMP. Теперь трафик TCP и UDP от входящих уровня L3 (TUN, WireGuard и Tailscale) также можно пересылать напрямую на конечные точки WireGuard и Tailscale на уровне L3, без преобразования из L3 в L4.

См. [Предварительное сопоставление](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Добавлена поддержка протокола Snell **1**
* Исправления и улучшения

**1**:

В Surge считают, что закрытый исходный код и ограниченное распространение помогут сохранить незаметность [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell), но в 2026 году это уже невозможно. При этом у Snell по-прежнему есть преимущества перед другими протоколами со случайным трафиком, в том числе мультиплексирование с полной семантикой TCP и разнообразие характеристик трафика. Поэтому мы решили не изобретать велосипед и [реализовали Snell на Go](https://github.com/SagerNet/sing-snell). Поддерживаются все возможности, кроме QUIC-прокси v5. По поведению наша реализация максимально близка к официальной, а по производительности как минимум не уступает ей.

См. [Входящий Snell](/configuration/inbound/snell/) и [Исходящий Snell](/configuration/outbound/snell/).

#### 1.13.14

* Исправления и улучшения

#### 1.14.0-alpha.33

* Добавлена сборка для iOS с джейлбрейком **1**
* Исправления и улучшения

**1**:

В [релизах GitHub](https://github.com/SagerNet/sing-box/releases) доступна новая сборка клиента [sing-box for Apple](/clients/apple/) для iOS с джейлбрейком. Она распространяется в виде пакета `.deb` для iOS 15.0 и новее с джейлбрейком типа rootless (`SFI-iphoneos-arm64.deb`). В отличие от сборок из App Store и TestFlight, эта сборка позволяет запускать на устройстве [SSH-сервер Tailscale](/configuration/endpoint/tailscale/#ssh_server) и поддерживает [сопоставление по процессу](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` и т. д.) в правилах маршрутизации и DNS.

#### 1.14.0-alpha.32

* Добавлена поддержка панели управления для службы API **1**
* Добавлена служба USB/IP **2**
* Исправления и улучшения

**1**:

С помощью нового параметра [`dashboard`](/configuration/service/api/#dashboard) [служба API sing-box](/configuration/service/api/) теперь может загружать и обновлять [sing-box-dashboard](/configuration/service/api/#dashboard) и предоставлять доступ к панели управления прямо через свой порт.

**2**:

Новые службы [Сервер USB/IP](/configuration/service/usbip-server/) и [Клиент USB/IP](/configuration/service/usbip-client/) позволяют экспортировать и импортировать USB-устройства по протоколу [USB/IP](https://usbip.sourceforge.net/). В их основе лежит [sing-usbip](https://github.com/SagerNet/sing-usbip) с поддержкой горячего подключения и совместимостью со стандартным USB/IP. Локальные устройства, выбранные в конфигурации (`provider: default`), экспортируются через командную строку в Linux, Windows и macOS. Для этого нужны повышенные привилегии, а в macOS также потребуется сборка с CGO и отключённая защита целостности системы (System Integrity Protection). При использовании `provider: dynamic` устройства во время работы предоставляют графические клиенты для macOS и Android или [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) через службу API.

#### 1.14.0-alpha.31

* Исправления и улучшения

#### 1.14.0-alpha.30

* Представляем службу API sing-box **1**
* Представляем удалённое управление в клиентах для платформ Apple и Android **2**
* Представляем sing-box Dashboard **3**
* Исправления и улучшения

**1**:

Новая [служба API sing-box](/configuration/service/api/) — это gRPC-сервер для наблюдения за работающим экземпляром sing-box и управления им. Он предоставляет тот же интерфейс, которым локально пользуются графические клиенты. Доступны состояние службы, журналы, группы исходящих (выбор и проверка по URL), режим Clash, отслеживание соединений, а также инструменты для проверки качества сети, тестирования STUN и работы с Tailscale.

**2**:

Графические клиенты для платформ Apple и Android теперь могут управлять удалёнными экземплярами sing-box, в которых запущена служба API. В настройках можно указать URL и секрет каждого удалённого сервера. После этого на панели управления и на страницах журналов, соединений, групп и инструментов можно переключаться между локальной службой и удалёнными экземплярами.

**3**:

Новый веб-клиент [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) для службы API предоставляет почти те же возможности, что и графические клиенты. Общедоступный экземпляр находится по адресу <http://sing-box-dashboard.sagernet.org> (короткий адрес — dash.sing-box.app).

#### 1.14.0-alpha.29

* Исправления и улучшения

#### 1.13.13

* Исправления и улучшения

#### 1.14.0-alpha.27

* Добавлен SSH-сервер Tailscale **1**
* Исправления и улучшения

**1**:

В конечные точки [Tailscale](/configuration/endpoint/tailscale/#ssh_server) добавлено поле [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) для запуска SSH-сервера Tailscale на порту 22 в сети tailnet. Доступ регулируется списком контроля доступа SSH в консоли администратора Tailscale, который сопоставляет каждое соединение с локальным пользователем. Поведение зависит от платформы, iOS и tvOS пока не поддерживаются. В качестве значения можно указать `true` (равнозначно `{ "enabled": true }`) или объект с дополнительными параметрами [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) и [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Добавлена обфускация gecko для Hysteria2 **1**
* Исправления и улучшения

**1**:

Помимо `salamander`, во [входящем Hysteria2](/configuration/inbound/hysteria2/#obfstype) и [исходящем](/configuration/outbound/hysteria2/#obfstype) теперь доступен новый метод обфускации трафика QUIC — `gecko`. Для Gecko можно настроить поля [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (по умолчанию 512) и [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (по умолчанию 1200).

#### 1.14.0-alpha.25

* Поля подключения конечной точки Tailscale больше не считаются устаревшими, поле `control_http_client` удалено **1**
* Исправления и улучшения

**1**:

Поле `control_http_client`, добавленное в конечные точки [Tailscale](/configuration/endpoint/tailscale/) в версии `1.14.0-alpha.13`, удалено. [Поля подключения](/configuration/endpoint/tailscale/#поля-подключения-dial-fields) больше не считаются устаревшими.

#### 1.13.12

* Версия naiveproxy обновлена до v148.0.7778.96-1
* Исправления и улучшения

#### 1.14.0-alpha.22

* Добавлена служба Hysteria Realm и поддержка обхода NAT для Hysteria2 **1**
* Исправления и улучшения

**1**:

Новая [служба Hysteria Realm](/configuration/service/hysteria-realm/) помогает клиентам и серверам Hysteria2 устанавливать соединения через NAT. Серверы Hysteria2 за NAT регистрируются в службе с помощью нового поля [`realm`](/configuration/inbound/hysteria2/#realm) во входящем, а клиенты подключаются к ним через эту службу с помощью нового поля [`realm`](/configuration/outbound/hysteria2/#realm) в исходящем.

#### 1.14.0-alpha.21

* Режим DNS для TUN теперь можно настроить, а DNS-запросы интерфейса перехватываются по умолчанию **1**
* Добавлен DNS-сервер mDNS **2**
* Добавлен элемент правила DNS `preferred_by` **3**
* В локальный DNS-сервер добавлено разрешение имён хостов по данным о соседних узлах **4**
* Версия NaiveProxy обновлена до 148.0.7778.96-1
* Добавлены дополнительные методы подмены TLS и поддержка действий правил маршрутизации **5**
* Исправления и улучшения

**1**:

Во входящий TUN добавлены параметры [`dns_mode`](/configuration/inbound/tun/#dns_mode) и [`dns_address`](/configuration/inbound/tun/#dns_address). В режиме `hijack`, который используется по умолчанию, теперь задаются системные настройки DNS интерфейса (через `systemd-resolved` в Linux и отдельно для каждого интерфейса в Windows и на платформах Apple). Также настраивается перехват DNS на уровне системы. В Linux используются правило `iproute2` и, при включённом `auto_redirect`, DNAT в nftables. В Windows при включённом `strict_route` применяются фильтры WFP.

**2**:

Новый [DNS-сервер mDNS](/configuration/dns/server/mdns/) отправляет запросы по локальной сети с помощью многоадресной рассылки. Стандартный [локальный DNS-сервер](/configuration/dns/server/local/) теперь также разрешает имена `*.local.` и обрабатывает запросы к обратным зонам адресов IPv4 и IPv6 типа link-local.

**3**:

Новый элемент правил DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) сопоставляет домены, которые указанные DNS-серверы считают предпочтительными. Поддерживаются серверы типов `hosts`, `local`, `mdns`, `tailscale` и `resolved`. В примерах для [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) и [Resolved](/configuration/dns/server/resolved/) этот элемент заменил прежнюю комбинацию `evaluate` + `ip_accept_any` + `respond`.

**4**:

В локальный DNS-сервер добавлен параметр [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Если после имени хоста из одной метки стоит один из указанных суффиксов (каждый начинается с `.`), ответ на запрос A или AAAA берётся из [резолвера соседей](/configuration/shared/neighbor/) без обращения к вышестоящему серверу. Пример списка суффиксов — `[".", ".lan"]`.

**5**:

Добавлены [методы подмены](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` и `wrong-timestamp`. Новые параметры [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) и [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) в действиях правил маршрутизации позволяют настроить подмену TLS для отдельных правил без настройки TLS в исходящем.

#### 1.14.0-alpha.20

* Исправления и улучшения

#### 1.14.0-alpha.19

* При форматировании теперь сохраняются комментарии
* Добавлены параметры алгоритмов шифрования, MAC и обмена ключами для исходящего SSH **1**
* Добавлены параметры тайм-аута DNS-запросов **2**
* Исправления и улучшения

**1**:

См. [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Добавлен параметр [`dns.timeout`](/configuration/dns/#timeout). Его можно переопределить для отдельных запросов в [действии правила DNS](/configuration/dns/rule_action/#timeout) и [действии `resolve` правила маршрутизации](/configuration/route/rule_action/#timeout). В [`domain_resolver`](/configuration/shared/dial/#domain_resolver) также добавлено поле `timeout`.

#### 1.14.0-alpha.18

* Добавлен движок TLS для Windows **1**
* Исправления и улучшения

**1**:

Новое значение `windows` параметра [`engine`](/configuration/shared/tls/#engine) для исходящего TLS позволяет выполнять рукопожатие TLS с помощью Schannel через SSPI. Требуется Windows со сборкой 17763 или новее (Windows 10 версии 1809, Windows Server 2019 или более поздние версии). Согласование TLS 1.3 поддерживается только начиная с Windows 11 и Windows Server 2022.

#### 1.13.11

* Исправлен сбой средства поиска процессов, появившийся в 1.13.9
* Исправления и улучшения

#### 1.14.0-alpha.16

* Добавлена поддержка профилей ACME для сертификатов IP-адресов **1**
* Исправления и улучшения

**1**:

См. [Поставщик сертификатов ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Исправлен сбой средства поиска процессов, появившийся в 1.13.9

#### 1.14.0-alpha.15

* Добавлена поддержка доменов поиска в DNS Tailscale **1**
* Исправления и улучшения

**1**:

См. [DNS-сервер Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Исправления и улучшения

#### 1.14.0-alpha.13

* Унифицирован HTTP-клиент **1**
* Добавлены движки HTTP и TLS для платформ Apple **2**
* Унифицированы параметры HTTP/2 и QUIC **3**
* Добавлена подмена TLS **4**
* Исправления и улучшения

**1**:

Новый параметр верхнего уровня [`http_clients`](/configuration/shared/http-client/) позволяет определять HTTP-клиенты для многократного использования, задавая движок, версию, параметры подключения, TLS, HTTP/2 и QUIC. Компоненты, отправляющие исходящие HTTP-запросы (удалённые наборы правил, поставщики сертификатов ACME и Cloudflare Origin CA, `verify_client_url` службы DERP и `control_http_client` для Tailscale), теперь принимают встроенный объект HTTP-клиента или тег записи из `http_clients`. Они заменяют поля подключения и TLS, которые раньше задавались отдельно в каждом компоненте.

Параметр [`route.default_http_client`](/configuration/route/#default_http_client) задаёт HTTP-клиент по умолчанию для удалённых наборов правил. Если параметр пуст, используется первая запись из `http_clients`. Прежний механизм выбора исходящего по умолчанию при полностью пустом `http_clients` устарел. В sing-box 1.16.0 его удалят вместе с устаревшим параметром `download_detour` удалённых наборов правил и устаревшими полями подключения конечных точек Tailscale.

**2**:

На платформах Apple новый движок `apple` можно независимо выбрать в двух настройках.

* [Параметр `engine` HTTP-клиента](/configuration/shared/http-client/#engine) позволяет отправлять HTTP-запросы через `NSURLSession`.
* Параметр [`engine`](/configuration/shared/tls/#engine) исходящего TLS позволяет выполнять рукопожатие TLS через `Network.framework` при прямом подключении клиента по TLS поверх TCP.

Ограничения платформы для каждого движка приведены в описании соответствующего поля.

**3**:

Параметры [HTTP/2](/configuration/shared/http2/) и [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) теперь являются общими для исходящих на основе QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) и HTTP-клиентов, работающих по HTTP/2 или HTTP/3.

Поля настройки Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` и `disable_mtu_discovery` устарели и будут удалены в sing-box 1.16.0.

**4**:

В настройки исходящего TLS добавлены поля [`spoof`](/configuration/shared/tls/#spoof) и [`spoof_method`](/configuration/shared/tls/#spoof_method). Если включить эту функцию, перед началом настоящего рукопожатия отправляется поддельный ClientHello с разрешённым значением SNI, чтобы ввести в заблуждение промежуточные устройства, фильтрующие трафик по SNI. В Linux и macOS требуются привилегии `CAP_NET_RAW` и `CAP_NET_ADMIN` либо права root, в Windows — права администратора (ARM64 не поддерживается). Имена серверов, указанные в виде IP-адресов, отклоняются.

#### 1.14.0-alpha.12

* DNS-сервер fake-ip теперь корректно возвращает SUCCESS, если тип адреса не настроен
* Исправления и улучшения

#### 1.13.8

* Версия naiveproxy обновлена до v147.0.7727.49-1
* DNS-сервер fake-ip теперь корректно возвращает SUCCESS, если тип адреса не настроен
* Исправления и улучшения

#### 1.14.0-alpha.11

* Добавлен оптимистичный кэш DNS **1**
* Версия NaiveProxy обновлена до 147.0.7727.49
* Исправления и улучшения

**1**:

Оптимистичный кэш DNS сразу возвращает ответ с истёкшим сроком действия и обновляет его в фоновом режиме. Это сокращает задержку самых медленных повторных запросов. Кэш включается параметром [`optimistic`](/configuration/dns/#optimistic) в настройках DNS. Чтобы сохранять его между перезапусками, используйте новый параметр файла кэша [`store_dns`](/configuration/experimental/cache-file/#store_dns). Для отдельных запросов можно задать поле [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) в действиях правил DNS и в действии `resolve` правил маршрутизации.

Параметр DNS `independent_cache` и параметр файла кэша `store_rdrc` (его заменяет `store_dns`) устарели. Оба будут удалены в sing-box 1.16.0. См. раздел [Миграция](/migration/#миграция-независимого-кэша-dns-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* В правила DNS добавлены действие `evaluate` и поля сопоставления ответа **1**
* `ip_version` и `query_type` теперь также действуют при внутренних DNS-запросах **2**
* В правила маршрутизации, правила DNS и автономные правила добавлен элемент `package_name_regex` **3**
* Добавлен входящий cloudflared **4**
* Исправления и улучшения

**1**:

Поля сопоставления ответа ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) и [`response_extra`](/configuration/dns/rule/#response_extra)) позволяют проверять содержимое DNS-ответа. Эти поля действуют при включённом новом параметре [`match_response`](/configuration/dns/rule/#match_response). Ответ сохраняет предшествующее действие [`evaluate`](/configuration/dns/rule_action/#evaluate) в правиле DNS. Его также можно вернуть напрямую с помощью действия [`respond`](/configuration/dns/rule_action/#respond).

В правилах DNS устарели прежние поля фильтрации адресов (`ip_cidr` и `ip_is_private` без `match_response`), параметр действия `strategy` и элемент правила `rule_set_ip_cidr_accept_empty`. Все три устаревшие возможности будут удалены в sing-box 1.16.0. См. раздел [Миграция](/migration/#миграция-полей-фильтрации-адресов-на-сопоставление-ответов-migrate-address-filter-fields-to-response-matching).

**2**:

Теперь поля `ip_version` и `query_type` в правилах DNS, а также поле `query_type` в подключённых наборах правил учитываются при каждой проверке правил DNS. Это касается и внутренних запросов на разрешение доменов без указания конкретного DNS-сервера (например, при действии `resolve` в правиле маршрутизации без указания `server`). В одной конфигурации DNS эти поля больше нельзя сочетать с полями, объявленными устаревшими в пункте **1**. При запуске такая конфигурация отклоняется. См. раздел [Миграция](/migration/#изменения-поведения-ip_version-и-query_type-в-правилах-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

См. [Правило маршрутизации](/configuration/route/rule/#package_name_regex), [Правило DNS](/configuration/dns/rule/#package_name_regex) и [Автономное правило](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

См. [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Исправления и улучшения

#### 1.13.6

* Исправления и улучшения

#### 1.14.0-alpha.8

* Для Hysteria2 добавлены настройка профиля BBR и случайный выбор интервала смены порта **1**
* Исправления и улучшения

**1**:

См. [Входящий Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) и [Исходящий Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Исправления и улучшения

#### 1.14.0-alpha.7

* Исправления и улучшения

#### 1.13.4

* Исправления и улучшения

#### 1.14.0-alpha.4

* Поддержка ACME переведена на систему поставщиков сертификатов **1**
* Добавлен поставщик сертификатов Cloudflare Origin CA **2**
* Добавлен поставщик сертификатов Tailscale **3**
* Исправления и улучшения

**1**:

См. [Поставщик сертификатов](/configuration/shared/certificate-provider/) и [Миграция](/migration/#миграция-встроенного-acme-на-поставщика-сертификатов-migrate-inline-acme-to-certificate-provider).

**2**:

См. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

См. [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* В выпуск включены пакеты APK для OpenWrt и Alpine **1**
* Восстановлена поддержка macOS 10.13 High Sierra **2**
* В службу OCM добавлена поддержка WebSocket для Responses API **3**
* Исправления и улучшения

**1**:

Чтобы отличать APK для Alpine от APK для OpenWrt с префиксом `openwrt`, в именах файлов для Alpine используется `linux`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Сборки для старых версий macOS (с суффиксом `-legacy-macos-10.13`) теперь поддерживают macOS 10.13 High Sierra. Для их сборки используется Go 1.25 с исправлениями из [SagerNet/go](https://github.com/SagerNet/go).

**3**:

См. [OCM](/configuration/service/ocm).

#### 1.12.24

* Исправления и улучшения

#### 1.14.0-alpha.2

* В выпуск включены пакеты APK для OpenWrt и Alpine **1**
* Восстановлена поддержка macOS 10.13 High Sierra **2**
* В службу OCM добавлена поддержка WebSocket для Responses API **3**
* Исправления и улучшения

**1**:

Чтобы отличать APK для Alpine от APK для OpenWrt с префиксом `openwrt`, в именах файлов для Alpine используется `linux`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Сборки для старых версий macOS (с суффиксом `-legacy-macos-10.13`) теперь поддерживают macOS 10.13 High Sierra. Для их сборки используется Go 1.25 с исправлениями из [SagerNet/go](https://github.com/SagerNet/go).

**3**:

См. [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Добавлены элементы правил `source_mac_address` и `source_hostname` **1**
* Добавлены параметры TUN `include_mac_address` и `exclude_mac_address` **2**
* Версия NaiveProxy обновлена до 145.0.7632.159 **3**
* Исправления и улучшения

**1**:

Добавлены элементы правил для сопоставления устройств в локальной сети по MAC-адресу и имени хоста с помощью разрешения соседей. Поддерживаются Linux и macOS, а также графические клиенты для Android и macOS.

См. [Правило маршрутизации](/configuration/route/rule/#source_mac_address), [Правило DNS](/configuration/dns/rule/#source_mac_address) и [Разрешение соседей](/configuration/shared/neighbor/).

**2**:

Устройства можно включать в маршрутизацию через TUN или исключать из неё по MAC-адресу. Поддерживается только в Linux при включённых `auto_route` и `auto_redirect`.

См. [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Это не официальное обновление от NaiveProxy, а обновление кодовой базы Chromium, поддерживаемое Project S.

#### 1.13.2

* Исправления и улучшения

#### 1.13.1

* Исправления и улучшения

#### 1.12.14

* Перенесены исправления из более новой ветки

#### 1.13.0

Основные изменения с версии 1.12

* Добавлен исходящий NaiveProxy **1**
* Добавлена поддержка предварительного сопоставления для `auto_redirect` **2**
* Улучшен `auto_redirect` **3**
* Добавлен параметр сертификатов Chrome Root Store **4**
* Добавлены параметры для поставщиков проверки ACME DNS-01 **5**
* Добавлена поддержка состояния Wi-Fi для Linux и Windows **6**
* В настройки TLS добавлены список предпочтительных кривых, закрепление хеша SHA-256 открытого ключа, поддержка mTLS и параметр `query_server_name` для ECH **7**
* Добавлена поддержка kTLS **8**
* Добавлена поддержка проксирования ICMP echo (ping) **9**
* Добавлены элементы правил `interface_address`, `network_interface_address` и `default_interface_address` **10**
* Добавлен элемент правил маршрутизации `preferred_by` **11**
* Улучшен DNS-сервер `local` **12**
* Добавлены параметры `disable_tcp_keep_alive`, `tcp_keep_alive` и `tcp_keep_alive_interval` для полей прослушивания и подключения **13**
* Добавлен параметр `bind_address_no_port` для полей подключения **14**
* Добавлены параметры системного интерфейса, ретрансляционного сервера и объявления тегов для конечной точки Tailscale **15**
* Добавлена служба Claude Code Multiplexer **16**
* Добавлена служба OpenAI Codex Multiplexer **17**
* Переработан графический интерфейс клиентов для платформ Apple и Android
* В клиенты для платформ Apple и Android добавлена поддержка обмена конфигурациями через [QRS](https://github.com/qifi-dev/qrs)
* В Android добавлена защита от обнаружения VPN с помощью Xposed
* Прекращена поддержка go1.23 **18**
* Прекращена поддержка Android 5.0 **19**
* Версия uTLS обновлена до v1.8.2 **20**
* Версия quic-go обновлена до v0.59.0
* Версия gVisor обновлена до v20250811
* Версия Tailscale обновлена до v1.92.4

**1**:

Исходящий NaiveProxy теперь поддерживает QUIC, ECH, UDP over TCP и настраиваемое управление перегрузкой QUIC.

Доступно только на платформах Apple, в Android, Windows и в Linux на некоторых архитектурах. В каждый выпуск для Windows входит `libcronet.dll`. Убедитесь, что этот файл находится в одном каталоге с `sing-box.exe` или в одном из каталогов, перечисленных в `PATH`.

См. [Исходящий NaiveProxy](/configuration/outbound/naive/).

**2**:

`auto_redirect` теперь позволяет пропускать соединения в обход sing-box на основе правил маршрутизации.

Для этого добавлено действие правила `bypass`. Если правило срабатывает при предварительном сопоставлении, соединение устанавливается напрямую в обход sing-box.

Для этой функции требуется Linux с включённым `auto_redirect`.

См. [Предварительное сопоставление](/configuration/shared/pre-match/) и [Действие правила](/configuration/route/rule_action/#bypass).

**3**:

Для устранения проблем совместимости `auto_redirect` теперь по умолчанию отклоняет соединения MPTCP. Новый параметр `exclude_mptcp` позволяет направлять такие соединения в обход sing-box.

Добавлено резервное правило iproute2. Оно проверяется после стандартных системных правил (32766 — main, 32767 — default) и направляет трафик в таблицу sing-box, если в системных таблицах маршрут не найден. Индекс правила можно задать с помощью `auto_redirect_iproute2_fallback_rule_index` (по умолчанию 32768).

См. [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

При выборе хранилища сертификатов помимо `mozilla` теперь доступен вариант `chrome`. Из обоих хранилищ исключены сертификаты удостоверяющих центров из Китая.

См. [Сертификат](/configuration/certificate/#store).

**5**:

См. [Проверка DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box теперь может отслеживать состояние Wi-Fi в Linux и Windows для работы правил маршрутизации на основе `wifi_ssid` и `wifi_bssid`.

См. [Состояние Wi-Fi](/configuration/shared/wifi-state/).

**7**:

См. [TLS](/configuration/shared/tls/).

**8**:

Для входящего TLS добавлены параметры `kernel_tx` и `kernel_rx`. В Linux начиная с версии 5.1 при использовании TLS 1.3 они позволяют передать обработку TLS ядру с помощью `splice(2)`.

См. [TLS](/configuration/shared/tls/).

**9**:

sing-box теперь может проксировать эхо-запросы ICMP (ping). В правилах маршрутизации доступен новый тип сети `icmp`. Запросы можно пересылать от входящих TUN, WireGuard и Tailscale к исходящим Direct, WireGuard и Tailscale. Действие `reject` также может отвечать на эхо-запросы ICMP.

**10**:

Новые элементы правил для сопоставления по IP-адресам интерфейсов, доступные в правилах маршрутизации, правилах DNS и наборах правил.

**11**:

Сопоставляет предпочтительные маршруты исходящих. В Tailscale учитываются домены MagicDNS и разрешённые IP-адреса пиров, а в WireGuard — разрешённые IP-адреса пиров.

**12**:

DNS-сервер `local` теперь использует системные механизмы разрешения имён — `getaddrinfo`/libresolv на платформах Apple и systemd-resolved через D-Bus в Linux. Отключить их можно с помощью нового параметра `prefer_go`.

См. [Локальный DNS](/configuration/dns/server/local/).

**13**:

Время ожидания до первой проверки TCP keep-alive по умолчанию сокращено с 10 до 5 минут.

См. [Поля подключения](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Добавлена поддержка параметра сокета Linux `IP_BIND_ADDRESS_NO_PORT` при явной привязке к исходному адресу.

Это позволяет использовать один исходный порт для нескольких соединений и повышает масштабируемость прокси при большом числе одновременных соединений.

См. [Поля подключения](/configuration/shared/dial/#bind_address_no_port).

**15**:

Конечная точка Tailscale теперь может создавать системный интерфейс TUN для прямой обработки трафика. Для входящих соединений через ретранслятор добавлены параметры `relay_server_port` и `relay_server_static_endpoints`, а для объявления тегов ACL — параметр `advertise_tags`.

См. [Конечная точка Tailscale](/configuration/endpoint/tailscale/).

**16**:

Служба CCM (Claude Code Multiplexer) позволяет удалённо пользоваться локальной подпиской Claude Code с помощью собственных токенов. При этом удалённым клиентам не требуется аутентификация по OAuth.

См. [CCM](/configuration/service/ccm).

**17**:

См. [OCM](/configuration/service/ocm).

**18**:

Из-за сложностей с сопровождением для сборки sing-box 1.13.0 требуется Go версии 1.24 или новее.

**19**:

Из-за сложностей с сопровождением sing-box 1.13.0 станет последней версией с поддержкой Android 5.0, и только в виде отдельной сборки для старых версий (с суффиксом `-legacy-android-5`).

Для автономных бинарных файлов минимальная версия Android повышена до Android 6.0, поскольку Termux требует Android 7.0 или новее.

**20**:

В этом обновлении исправлена ошибка, из-за которой в отпечатках Chrome 120 и новее отсутствовало расширение padding.

В документацию также добавлено предупреждение об уязвимостях uTLS, позволяющих распознать его по отпечатку. Из-за фундаментальных ограничений архитектуры использовать uTLS для обхода цензуры не рекомендуется. Для защиты от распознавания по отпечатку TLS используйте NaiveProxy.

#### 1.12.23

* Исправления и улучшения

#### 1.13.0-rc.5

* Добавлена поддержка `mipsle`, `mips64le`, `riscv64` и `loong64` для исходящего NaiveProxy

#### 1.12.22

* Исправления и улучшения

#### 1.13.0-rc.3

* Исправления и улучшения

#### 1.12.21

* Исправления и улучшения

#### 1.13.0-rc.2

* Исправления и улучшения

#### 1.12.20

* Исправления и улучшения

#### 1.13.0-rc.1

* Исправления и улучшения

#### 1.12.19

* Исправления и улучшения

#### 1.13.0-beta.8

* Добавлено резервное правило маршрутизации для `auto_redirect` **1**
* Исправления и улучшения

**1**:

Добавлено резервное правило iproute2. Оно проверяется после стандартных системных правил (32766 — main, 32767 — default) и направляет трафик в таблицу sing-box, если в системных таблицах маршрут не найден.

Индекс правила можно задать с помощью `auto_redirect_iproute2_fallback_rule_index` (по умолчанию 32768).

#### 1.12.18

* Добавлено резервное правило маршрутизации для `auto_redirect` **1**
* Исправления и улучшения

**1**:

Добавлено резервное правило iproute2. Оно проверяется после стандартных системных правил (32766 — main, 32767 — default) и направляет трафик в таблицу sing-box, если в системных таблицах маршрут не найден.

Индекс правила можно задать с помощью `auto_redirect_iproute2_fallback_rule_index` (по умолчанию 32768).

#### 1.13.0-beta.6

* Версия uTLS обновлена до v1.8.2 **1**
* Исправления и улучшения

**1**:

В этом обновлении исправлена ошибка, из-за которой в отпечатках Chrome 120 и новее отсутствовало расширение padding.

В документацию также добавлено предупреждение об уязвимостях uTLS, позволяющих распознать его по отпечатку. Из-за фундаментальных ограничений архитектуры использовать uTLS для обхода цензуры не рекомендуется. Для защиты от распознавания по отпечатку TLS используйте NaiveProxy.

#### 1.12.17

* Версия uTLS обновлена до v1.8.2 **1**
* Исправления и улучшения

**1**:

В этом обновлении исправлена ошибка, из-за которой в отпечатках Chrome 120 и новее отсутствовало расширение padding.

В документацию также добавлено предупреждение об уязвимостях uTLS, позволяющих распознать его по отпечатку. Из-за фундаментальных ограничений архитектуры использовать uTLS для обхода цензуры не рекомендуется. Для защиты от распознавания по отпечатку TLS используйте NaiveProxy.

#### 1.13.0-beta.5

* Исправления и улучшения

#### 1.12.16

* Исправления и улучшения

#### 1.13.0-beta.4

* В клиенты для платформ Apple и Android добавлена поддержка обмена конфигурациями через [QRS](https://github.com/qifi-dev/qrs)
* В Android добавлена защита от обнаружения VPN с помощью Xposed
* Версия quic-go обновлена до v0.59.0
* Исправления и улучшения

#### 1.13.0-beta.2

* Добавлен параметр `bind_address_no_port` для полей подключения **1**
* Исправления и улучшения

**1**:

Добавлена поддержка параметра сокета Linux `IP_BIND_ADDRESS_NO_PORT` при явной привязке к исходному адресу.

Это позволяет использовать один исходный порт для нескольких соединений и повышает масштабируемость прокси при большом числе одновременных соединений.

См. [Поля подключения](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Добавлена поддержка системного интерфейса для конечной точки Tailscale **1**
* Исправления и улучшения

**1**:

Конечная точка Tailscale теперь может создавать системный интерфейс TUN для прямой обработки трафика.

См. [Конечная точка Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Исправления и улучшения

#### 1.13.0-alpha.36

* Понижена версия quic-go до v0.57.1
* Исправления и улучшения

#### 1.13.0-alpha.35

* Добавлена поддержка предварительного сопоставления для `auto_redirect` **1**
* Исправления и улучшения

**1**:

`auto_redirect` теперь позволяет пропускать соединения в обход sing-box на основе правил маршрутизации.

Для этого добавлено действие правила `bypass`. Если правило срабатывает при предварительном сопоставлении, соединение устанавливается напрямую в обход sing-box.

Для этой функции требуется Linux с включённым `auto_redirect`.

См. [Предварительное сопоставление](/configuration/shared/pre-match/) и [Действие правила](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Добавлен параметр сертификатов Chrome Root Store **1**
* Добавлены параметры для поставщиков проверки ACME DNS-01 **2**
* Добавлена поддержка состояния Wi-Fi для Linux и Windows **3**
* Версия naiveproxy обновлена до 143.0.7499.109
* Версия quic-go обновлена до v0.58.0
* Версия tailscale обновлена до v1.92.4
* Прекращена поддержка go1.23 **4**
* Прекращена поддержка Android 5.0 **5**

**1**:

При выборе хранилища сертификатов помимо `mozilla` теперь доступен вариант `chrome`. Из обоих хранилищ исключены сертификаты удостоверяющих центров из Китая.

См. [Сертификат](/configuration/certificate/#store).

**2**:

См. [Проверка DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box теперь может отслеживать состояние Wi-Fi в Linux и Windows для работы правил маршрутизации на основе `wifi_ssid` и `wifi_bssid`.

См. [Состояние Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Из-за сложностей с сопровождением для сборки sing-box 1.13.0 требуется Go версии 1.24 или новее.

**5**:

Из-за сложностей с сопровождением sing-box 1.13.0 станет последней версией с поддержкой Android 5.0, и только в виде отдельной сборки для старых версий (с суффиксом `-legacy-android-5`).

Для автономных бинарных файлов минимальная версия Android повышена до Android 6.0, поскольку Termux требует Android 7.0 или новее.

#### 1.12.14

* Исправления и улучшения

#### 1.13.0-alpha.33

* Исправления и улучшения

#### 1.13.0-alpha.32

* Удалён параметр `certificate_public_key_sha256` для исходящего NaiveProxy **1**
* Исправления и улучшения

**1**:

Самоподписанные сертификаты существенно меняют характеристики трафика и тем самым сводят на нет защиту NaiveProxy от анализа трафика. С учётом этого и затрат на сопровождение мы решили прекратить поддержку параметра `certificate_public_key_sha256`, который упрощал использование самоподписанных сертификатов.

#### 1.13.0-alpha.31

* Добавлена поддержка QUIC для исходящего NaiveProxy **1**
* Добавлен параметр управления перегрузкой QUIC для NaiveProxy **2**
* Исправления и улучшения

**1**:

Исходящий NaiveProxy теперь поддерживает QUIC.

См. [Исходящий NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Входящий и исходящий NaiveProxy теперь поддерживают настраиваемые алгоритмы управления перегрузкой QUIC, включая BBR и BBRv2.

См. [Входящий NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) и [Исходящий NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Добавлена поддержка ECH для исходящего NaiveProxy **1**
* Добавлен параметр `tls.ech.query_server_name` **2**
* Исправлена работа исходящего NaiveProxy в Windows **3**
* Добавлена служба OpenAI Codex Multiplexer **4**
* Исправления и улучшения

**1**:

См. [Исходящий NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

См. [TLS](/configuration/shared/tls/#query_server_name).

**3**:

В каждый выпуск для Windows теперь входит `libcronet.dll`. Убедитесь, что этот файл находится в одном каталоге с `sing-box.exe` или в одном из каталогов, перечисленных в `PATH`.

**4**:

См. [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Добавлена поддержка UDP поверх TCP для исходящего NaiveProxy **1**
* Исправления и улучшения

**1**:

См. [Исходящий NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Добавлен исходящий NaiveProxy **1**
* В поля подключения добавлены параметры `disable_tcp_keep_alive`, `tcp_keep_alive` и `tcp_keep_alive_interval` **2**
* Время ожидания до первой проверки TCP keep-alive по умолчанию сокращено с 10 до 5 минут
* Версия quic-go обновлена до v0.57.1
* Исправления и улучшения

**1**:

Доступно только на платформах Apple, в Android, Windows и в Linux на некоторых архитектурах.

См. [Исходящий NaiveProxy](/configuration/outbound/naive/).

**2**:

См. [Поля подключения](/configuration/shared/dial/#tcp_keep_alive).

* __К сожалению, по нетехническим причинам мы пока не можем пройти нотарификацию автономной версии клиента для macOS. Системные расширения работают только при наличии подписи, поэтому нам пришлось временно приостановить выпуск этой версии.__

__Мы планируем решить проблему с публикацией в App Store и выпустить новый автономный клиент для настольных систем. До тех пор клиенты будут доступны только в TestFlight. Участники Apple Developer Program также могут собрать их из исходного кода.__

#### 1.12.13

* Исправлен входящий Naive
* Исправления и улучшения

__К сожалению, по нетехническим причинам мы пока не можем пройти нотарификацию автономной версии клиента для macOS. Системные расширения работают только при наличии подписи, поэтому нам пришлось временно приостановить выпуск этой версии.__

__Мы планируем решить проблему с публикацией в App Store и выпустить новый автономный клиент для настольных систем. До тех пор клиенты будут доступны только в TestFlight. Участники Apple Developer Program также могут собрать их из исходного кода.__

#### 1.12.12

* Исправления и улучшения

#### 1.13.0-alpha.26

* Версия quic-go обновлена до v0.55.0
* Устранена утечка памяти в Hysteria2
* Исправления и улучшения

#### 1.12.11

* Исправления и улучшения

#### 1.13.0-alpha.24

* Добавлена служба Claude Code Multiplexer **1**
* Исправления и улучшения

**1**:

Служба CCM (Claude Code Multiplexer) позволяет удалённо пользоваться локальной подпиской Claude Code с помощью собственных токенов. При этом удалённым клиентам не требуется аутентификация по OAuth.

См. [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Исправлены проблемы совместимости с MPTCP **1**
* Исправления и улучшения

**1**:

Для устранения проблем совместимости `auto_redirect` теперь по умолчанию отклоняет соединения MPTCP. Новый параметр `exclude_mptcp` позволяет направлять такие соединения в обход sing-box.

См. [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Версия uTLS обновлена до v1.8.1 **1**
* Исправления и улучшения

**1**:

В этом обновлении исправлена критическая ошибка, из-за которой можно было распознать имитацию отпечатков Chrome. См. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Версия uTLS обновлена до v1.8.1 **1**
* Исправления и улучшения

**1**:

В этом обновлении исправлена критическая ошибка, из-за которой можно было распознать имитацию отпечатков Chrome. См. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* В параметры клиента добавлена недостающая поддержка mTLS **1**
* Исправления и улучшения

См. [TLS](/configuration/shared/tls/).

#### 1.12.9

* Исправления и улучшения

#### 1.13.0-alpha.16

* В настройки TLS добавлены список предпочтительных кривых, закрепление хеша SHA-256 открытого ключа и поддержка mTLS **1**
* Исправления и улучшения

См. [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Версия quic-go обновлена до v0.54.0
* Версия gVisor обновлена до v20250811
* Версия Tailscale обновлена до v1.86.5
* Исправления и улучшения

#### 1.12.8

* Исправления и улучшения

#### 1.13.0-alpha.11

* Исправления и улучшения

#### 1.12.5

* Исправления и улучшения

#### 1.13.0-alpha.10

* Улучшена поддержка kTLS **1**
* Исправления и улучшения

**1**:

Теперь kTLS совместим и с нестандартными реализациями TLS, за исключением uTLS.

#### 1.12.4

* Исправления и улучшения

#### 1.12.3

* Исправления и улучшения

#### 1.12.2

* Исправления и улучшения

#### 1.12.1

* Исправления и улучшения

#### 1.12.0

* Переработаны DNS-серверы **1**
* Добавлены параметры резолвера доменов**2**
* В параметры маршрутизации и настройки исходящего TLS добавлена поддержка фрагментации рукопожатия и записей TLS **3**
* Добавлены параметры сертификатов **4**
* Добавлены конечная точка и DNS-сервер Tailscale **5**
* Прекращена поддержка go1.22 **6**
* Добавлен протокол AnyTLS **7**
* Выполнен переход на реализацию ECH из стандартной библиотеки **8**
* Добавлен анализатор NTP **9**
* Добавлена поддержка шаблонов SNI с подстановочными знаками для входящего ShadowTLS **10**
* Улучшен `auto_redirect` **11**
* Добавлены параметры управления прослушивающими сокетами **12**
* Добавлена служба DERP **13**
* Добавлены служба и DNS-сервер Resolved **14**
* Добавлена служба SSM API **15**
* В TUN добавлена поддержка адресов обратной петли **16**
* Повышена производительность TUN на платформах Apple **17**
* Версия quic-go обновлена до v0.52.0
* Версия gVisor обновлена до 20250319.0
* Обновлена информация о доступности графических клиентов в магазинах приложений **18**

**1**:

DNS-серверы были переработаны для повышения производительности и масштабируемости.

См. [DNS-сервер](/configuration/dns/server/).

Инструкции по переходу см. в разделе [Миграция на новые форматы DNS-серверов](/migration/#миграция-на-новые-форматы-dns-серверов-migrate-to-new-dns-server-formats).

В sing-box 1.14.0 поддержка старых форматов будет прекращена.

**2**:

Правила DNS с элементом `outbound` устарели. Вместо них можно использовать новый параметр `domain_resolver`.

См. [Поля подключения](/configuration/shared/dial/#domain_resolver) и [Маршрутизация](/configuration/route/#default_domain_resolver).

Инструкции по переходу см. в разделе [Миграция элементов outbound в правилах DNS на резолвер доменов](/migration/#миграция-элементов-правил-dns-outbound-на-domain_resolver-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

См. [Действие маршрутизации](/configuration/route/rule_action/#tls_fragment) и [TLS](/configuration/shared/tls/).

**4**:

Новые параметры позволяют управлять используемым по умолчанию списком доверенных сертификатов X.509 удостоверяющих центров.

Для системного списка сертификатов исправлена проблема, из-за которой Go некорректно считывал доверенные сертификаты Android.

Вы также можете использовать вместо него Mozilla Included List или добавить доверенные сертификаты самостоятельно.

См. [Сертификат](/configuration/certificate/).

**5**:

См. [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Из-за сложностей с сопровождением для сборки sing-box 1.12.0 требуется Go версии 1.23 или новее.

Для пользователей Windows 7 по-прежнему выпускаются отдельные сборки на Go 1.23 с исправлениями из [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Новый протокол AnyTLS призван скрывать характеристики трафика TLS-прокси и включает новую схему мультиплексирования.

См. [Входящий AnyTLS](/configuration/inbound/anytls/) и [Исходящий AnyTLS](/configuration/outbound/anytls/).

**8**:

См. [TLS](/configuration/shared/tls).

Тег сборки `with_ech` больше не требуется и был удалён.

**9**:

См. [Анализ протоколов](/configuration/route/sniff/).

**10**:

См. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Теперь `auto_redirect` исправляет проблемы совместимости между TUN и мостовыми сетями Docker, см. [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

В полях прослушивания теперь можно задать `bind_interface`, `routing_mark` и `reuse_addr`.

См. [Поля прослушивания](/configuration/shared/listen/).

**13**:

Служба DERP — это сервер DERP для Tailscale, аналогичный [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

См. [Служба DERP](/configuration/service/derp/).

**14**:

Служба Resolved имитирует службу D-Bus systemd-resolved, чтобы получать настройки DNS от других программ (например, NetworkManager) и разрешать DNS-имена.

См. [Служба Resolved](/configuration/service/resolved/) и [DNS-сервер Resolved](/configuration/dns/server/resolved/).

**15**:

Служба SSM API — это сервер REST API для управления серверами Shadowsocks.

См. [Служба SSM API](/configuration/service/ssm-api/).

**16**:

В TUN теперь реализована поддержка StosVPN от SideStore.

См. [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Мы значительно повысили производительность входящего TUN на платформах Apple, особенно при использовании стека gVisor.

Приведённые ниже результаты получены с помощью [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) на MacBook Pro с чипом M4.

| Версия | Стек | MTU | Отправка | Загрузка |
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

У нас по-прежнему возникают проблемы с обновлением приложений sing-box в App Store и Google Play. Мы считаем, что восстановить публикацию приложений удастся только после того, как мы их перепишем и повторно отправим на проверку. Поэтому после этого выпуска мы будем возвращаться к теме только при появлении новой информации.

### 1.11.15

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.32

* Повышена производительность TUN на платформах Apple **1**
* Исправления и улучшения

**1**:

Мы значительно повысили производительность входящего TUN на платформах Apple, особенно при использовании стека gVisor.

### 1.11.14

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.24

* Теперь `tls_fragment` и `tls_record_fragment` можно включить одновременно **1**
* Параметры фрагментации также добавлены в настройки клиента TLS **2**
* Исправления и улучшения

**1**:

Эта функция предназначена только для отладки. Если фрагментация записей работает, рекомендуем отключить эту функцию.

См. [Действие маршрутизации](/configuration/route/rule_action/#tls_fragment).

**2**:

См. [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* В TUN добавлена поддержка адресов обратной петли **1**
* Добавлена поддержка кэширования для SSM API **2**
* Исправления и улучшения

**1**:

В TUN теперь реализована поддержка StosVPN от SideStore.

См. [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

См. [Служба SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* В службу DERP добавлен недостающий параметр `home` **1**
* Исправления и улучшения

**1**:

Теперь можно выбрать, что показывать на главной странице DERP, как и при использовании флага `-home` в derper.

См. [DERP](/configuration/service/derp/#home).

### 1.11.13

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.17

* Версия quic-go обновлена до v0.52.0
* Исправления и улучшения

#### 1.12.0-beta.15

* Добавлена служба DERP **1**
* Добавлены служба и DNS-сервер Resolved **2**
* Добавлена служба SSM API **3**
* Исправления и улучшения

**1**:

Служба DERP — это сервер DERP для Tailscale, аналогичный [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

См. [Служба DERP](/configuration/service/derp/).

**2**:

Служба Resolved имитирует службу D-Bus systemd-resolved, чтобы получать настройки DNS от других программ (например, NetworkManager) и разрешать DNS-имена.

См. [Служба Resolved](/configuration/service/resolved/) и [DNS-сервер Resolved](/configuration/dns/server/resolved/).

**3**:

Служба SSM API — это сервер REST API для управления серверами Shadowsocks.

См. [Служба SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.13

* В параметры маршрутизации добавлена фрагментация записей TLS **1**
* Для Tailscale добавлен недостающий параметр `accept_routes` **2**
* Исправления и улучшения

**1**:

См. [Действие маршрутизации](/configuration/route/rule_action/#tls_record_fragment).

**2**:

См. [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Добавлены параметры управления прослушивающими сокетами **1**
* Исправления и улучшения

**1**:

В полях прослушивания теперь можно задать `bind_interface`, `routing_mark` и `reuse_addr`.

См. [Поля прослушивания](/configuration/shared/listen/).

### 1.11.10

* Исходящий `block` больше не считается устаревшим **1**
* Исправления и улучшения

**1**:

Пока у нас нет замены исходящему `block` в селекторах, поэтому мы решили временно исключить исходящий `block` из списка устаревших до появления такой замены.

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.9

* Версия quic-go обновлена до v0.51.0
* Исправления и улучшения

### 1.11.9

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.5

* Исправления и улучшения

### 1.11.8

* Улучшен `auto_redirect` **1**
* Исправления и улучшения

**1**:

Теперь `auto_redirect` исправляет проблемы совместимости между TUN и мостовыми сетями Docker, см. [TUN](/configuration/inbound/tun/#auto_redirect).

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.3

* Исправления и улучшения

### 1.11.7

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-beta.1

* Исправления и улучшения

**1**:

Теперь `auto_redirect` исправляет проблемы совместимости между TUN и мостовыми сетями Docker, см. [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-alpha.19

* Версия gVisor обновлена до 20250319.0
* Исправления и улучшения

#### 1.12.0-alpha.18

* Добавлена поддержка шаблонов SNI с подстановочными знаками для входящего ShadowTLS **1**
* Исправления и улучшения

**1**:

См. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Добавлен анализатор NTP **1**
* Исправления и улучшения

**1**:

См. [Анализ протоколов](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Обновлено поведение `domain_resolver` **1**
* Исправления и улучшения

**1**:

`route.default_domain_resolver` или `outbound.domain_resolver` теперь необязательны, если настроен только один DNS-сервер.

См. [Поля подключения](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Исправления и улучшения

_Мы временно не можем обновлять приложения sing-box в App Store, поскольку при проверке нам ошибочно приписали нарушение правил. Пользователей TestFlight это не затрагивает._

#### 1.12.0-alpha.13

* DNS-сервер `predefined` перенесён в действие правила DNS **1**
* Исправления и улучшения

**1**:

См. [Действие правила DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Исправления и улучшения

#### 1.12.0-alpha.11

* Исправления и улучшения

#### 1.12.0-alpha.10

* Добавлен протокол AnyTLS **1**
* Улучшено действие маршрутизации `resolve` **2**
* Выполнен переход на реализацию ECH из стандартной библиотеки **3**
* Исправления и улучшения

**1**:

Новый протокол AnyTLS призван скрывать характеристики трафика TLS-прокси и включает новую схему мультиплексирования.

См. [Входящий AnyTLS](/configuration/inbound/anytls/) и [Исходящий AnyTLS](/configuration/outbound/anytls/).

**2**:

Действие маршрутизации `resolve` теперь принимает `disable_cache` и другие параметры, как в действиях маршрутизации DNS, см. [Действие маршрутизации](/configuration/route/rule_action).

**3**:

См. [TLS](/configuration/shared/tls).

Тег сборки `with_ech` больше не требуется и был удалён.

#### 1.12.0-alpha.7

* Добавлен DNS-сервер Tailscale **1**
* Исправления и улучшения

**1**:

См. [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Добавлена конечная точка Tailscale **1**
* Прекращена поддержка go1.22 **2**
* Исправления и улучшения

**1**:

См. [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Из-за сложностей с сопровождением для сборки sing-box 1.12.0 требуется Go версии 1.23 или новее.

Для пользователей Windows 7 по-прежнему выпускаются отдельные сборки на Go 1.23 с исправлениями из [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Исправления и улучшения

_Эта версия заменяет 1.11.2, так как из-за ошибки в процессе непрерывной интеграции были выпущены некорректные бинарные файлы._

#### 1.12.0-alpha.5

* Исправления и улучшения

### 1.11.1

* Исправления и улучшения

#### 1.12.0-alpha.2

* Версия quic-go обновлена до v0.49.0
* Исправления и улучшения

#### 1.12.0-alpha.1

* Переработаны DNS-серверы **1**
* Добавлены параметры резолвера доменов**2**
* В параметры маршрутизации добавлена фрагментация TLS **3**
* Добавлены параметры сертификатов **4**

**1**:

DNS-серверы были переработаны для повышения производительности и масштабируемости.

См. [DNS-сервер](/configuration/dns/server/).

Инструкции по переходу см. в разделе [Миграция на новые форматы DNS-серверов](/migration/#миграция-на-новые-форматы-dns-серверов-migrate-to-new-dns-server-formats).

В sing-box 1.14.0 поддержка старых форматов будет прекращена.

**2**:

Правила DNS с элементом `outbound` устарели. Вместо них можно использовать новый параметр `domain_resolver`.

См. [Поля подключения](/configuration/shared/dial/#domain_resolver) и [Маршрутизация](/configuration/route/#default_domain_resolver).

Инструкции по переходу см. в разделе [Миграция элементов outbound в правилах DNS на резолвер доменов](/migration/#миграция-элементов-правил-dns-outbound-на-domain_resolver-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Новые параметры маршрутизации позволяют разбивать рукопожатие TLS на фрагменты для обхода межсетевых экранов.

Эта функция предназначена для обхода простых межсетевых экранов, использующих **сопоставление открытого текста в пакетах**. Для обхода реальной цензуры её использовать не следует.

Поскольку она не рассчитана на высокую производительность, её не следует применять ко всем подключениям, а только к именам серверов, которые, как известно, заблокированы.

См. [Действие маршрутизации](/configuration/route/rule_action/#tls_fragment).

**4**:

Новые параметры позволяют управлять используемым по умолчанию списком доверенных сертификатов X.509 удостоверяющих центров.

Для системного списка сертификатов исправлена проблема, из-за которой Go некорректно считывал доверенные сертификаты Android.

Вы также можете использовать вместо него Mozilla Included List или добавить доверенные сертификаты самостоятельно.

См. [Сертификат](/configuration/certificate/).

### 1.11.0

Основные изменения с версии 1.10

* Представлены действия правил **1**
* Улучшена совместимость TUN **3**
* Параметры маршрутизации объединены с действиями маршрутизации **4**
* Добавлены элементы правил `network_type`, `network_is_expensive` и `network_is_constrainted` **5**
* Добавлено подключение через несколько сетей **6**
* Добавлен параметр DNS `cache_capacity` **7**
* Добавлены параметры маршрутизации `override_address` и `override_port` **8**
* Исходящий WireGuard преобразован в конечную точку **9**
* Добавлена поддержка UDP GSO для WireGuard
* Реализовано адаптивное включение GSO **10**
* В параметры маршрутизации добавлен тайм-аут UDP **11**
* Добавлены дополнительные параметры маскировки для Hysteria2 **12**
* Добавлена команда `rule-set merge`
* Добавлена поддержка переключения портов для Hysteria2 **13**
* Обновлено поведение `ignore_client_bandwidth` в Hysteria2 **14**

**1**:

Новые действия правил заменяют устаревшие поля входящих и поля специальных исходящих. Их можно использовать для предварительного сопоставления **2**.

См. [Правило](/configuration/route/rule/), [Действие правила](/configuration/route/rule_action/), [Правило DNS](/configuration/dns/rule/) и [Действие правила DNS](/configuration/dns/rule_action/).

Для миграции см. [Миграция устаревших специальных исходящих на действия правил](/migration/#миграция-устаревших-специальных-исходящих-на-действия-правил-migrate-legacy-special-outbounds-to-rule-actions), [Миграция устаревших полей входящих на действия правил](/migration/#миграция-устаревших-полей-входящих-на-действия-правил-migrate-legacy-inbound-fields-to-rule-actions) и [Миграция устаревших параметров маршрутизации DNS на действия правил](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Аналогично предварительному сопоставлению в Surge.

В частности, для улучшения совместимости TUN новые действия правил позволяют отклонять запросы ещё до установления соединения. Для TCP отправляется TCP RST, для UDP-пакетов — сообщение ICMP о недоступности порта.

См. [Действие правила](/configuration/route/rule_action/).

**3**:

При использовании стека TUN `gvisor`, если исходящее соединение установить не удалось, входящее соединение также не устанавливается и в ответ отправляется TCP RST, даже если запрос прошёл проверку правил маршрутизации.

**4**:

Параметры маршрутизации в действиях маршрутизации DNS больше не считаются устаревшими, см. [Действие маршрутизации DNS](/configuration/dns/rule_action/).

Кроме того, теперь `udp_disable_domain_unmapping` и `udp_connect` также можно настраивать в действии маршрутизации, см. [Действие маршрутизации](/configuration/route/rule_action/).

**5**:

В графических клиентах новые элементы правил маршрутизации позволяют учитывать тип сети (Wi-Fi, сотовая связь и т. д.), тарификацию трафика и состояние режима экономии данных.

См. [Правило маршрутизации](/configuration/route/rule/), [Правило маршрутизации DNS](/configuration/dns/rule/) и [Автономное правило](/configuration/rule-set/headless-rule/).

**6**:

Аналогично стратегии в Surge.

Новые параметры позволяют подключаться через несколько сетевых интерфейсов, отдавать предпочтение одному типу интерфейса или использовать только его, а также задавать время ожидания перед переключением на другие интерфейсы.

См. [Поля подключения](/configuration/shared/dial/#network_strategy), [Действие правила](/configuration/route/rule_action/#network_strategy) и [Маршрутизация](/configuration/route/#default_network_strategy).

**7**:

См. [DNS](/configuration/dns/#cache_capacity).

**8**:

См. [Действие правила](/configuration/route/rule_action/#override_address) и [Миграция полей переопределения назначения на параметры маршрута](/migration/#миграция-полей-переопределения-назначения-на-параметры-маршрута-migrate-destination-override-fields-to-route-options).

**9**:

Новая конечная точка WireGuard объединяет возможности входящего и исходящего, а старый исходящий будет удалён в sing-box 1.13.0.

См. [Конечная точка](/configuration/endpoint/), [Конечная точка WireGuard](/configuration/endpoint/wireguard/) и [Миграция исходящего WireGuard на конечную точку](/migration/#миграция-исходящего-wireguard-на-конечную-точку-migrate-wireguard-outbound-to-endpoint).

**10**:

Для исходящего и конечной точки WireGuard GSO будет включаться автоматически при наличии поддержки, см. [Исходящий WireGuard](/configuration/outbound/wireguard/#gso).

Для TUN поддержка GSO была удалена, см. [Устаревшие функции](/deprecated/#параметр-gso-в-tun-gso-option-in-tun).

**11**:

См. [Действие правила](/configuration/route/rule_action/#udp_timeout).

**12**:

См. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

См. [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Если заданы `up_mbps` и `down_mbps`, параметр `ignore_client_bandwidth` теперь запрещает клиентам использовать алгоритм управления перегрузкой BBR.

### 1.10.7

* Исправления и улучшения

#### 1.11.0-beta.20

* Обновлено поведение `ignore_client_bandwidth` в Hysteria2 **1**
* Исправления и улучшения

**1**:

Если заданы `up_mbps` и `down_mbps`, параметр `ignore_client_bandwidth` теперь запрещает клиентам использовать алгоритм управления перегрузкой BBR.

См. [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Добавлена поддержка переключения портов для Hysteria2 **1**
* Исправления и улучшения

**1**:

См. [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* В маршруты можно добавлять наборы адресов для включения и исключения **1**
* Исправления и улучшения

**1**:

Когда `auto_redirect` не включён, `route[_exclude]_address_set` напрямую добавляется в маршруты TUN (эквивалентно `route[_exclude]_address`).

Эта функция **не работает в графическом клиенте для Android**, поскольку служба Android VpnService не справляется с большим количеством маршрутов (DeadSystemException). Во всех клиентах командной строки и на платформах Apple она работает без проблем.

См. [route_address_set](/configuration/inbound/tun/#route_address_set) и [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Добавлена команда `rule-set merge`
* Исправления и улучшения

#### 1.11.0-beta.3

* Добавлены дополнительные параметры маскировки для Hysteria2 **1**
* Исправления и улучшения

**1**:

См. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Версия quic-go обновлена до v0.48.2
* Исправления и улучшения

#### 1.11.0-alpha.22

* В параметры маршрутизации добавлен тайм-аут UDP **1**
* Исправления и улучшения

**1**:

См. [Действие правила](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Добавлена поддержка UDP GSO для WireGuard
* Реализовано адаптивное включение GSO **1**

**1**:

Для исходящего и конечной точки WireGuard GSO будет включаться автоматически при наличии поддержки, см. [Исходящий WireGuard](/configuration/outbound/wireguard/#gso).

Для TUN поддержка GSO была удалена, см. [Устаревшие функции](/deprecated/#параметр-gso-в-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Исходящий WireGuard преобразован в конечную точку **1**
* Исправления и улучшения

**1**:

Новая конечная точка WireGuard объединяет возможности входящего и исходящего, а старый исходящий будет удалён в sing-box 1.13.0.

См. [Конечная точка](/configuration/endpoint/), [Конечная точка WireGuard](/configuration/endpoint/wireguard/) и [Миграция исходящего WireGuard на конечную точку](/migration/#миграция-исходящего-wireguard-на-конечную-точку-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Добавлены предупреждения об устаревании
* Исправлено проксирование WebSocket-подключений во входящих HTTP/mixed
* Исправления и улучшения

#### 1.11.0-alpha.18

* Исправления и улучшения

#### 1.11.0-alpha.16

* Добавлен параметр DNS `cache_capacity` **1**
* Добавлены параметры маршрутизации `override_address` и `override_port` **2**
* Исправления и улучшения

**1**:

См. [DNS](/configuration/dns/#cache_capacity).

**2**:

См. [Действие правила](/configuration/route/rule_action/#override_address) и [Миграция полей переопределения назначения на параметры маршрута](/migration/#миграция-полей-переопределения-назначения-на-параметры-маршрута-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Улучшено подключение через несколько сетей **1**
* Исправления и улучшения

**1**:

Новые параметры позволяют гибко настраивать сетевую стратегию.

См. [Поля подключения](/configuration/shared/dial/#network_strategy), [Действие правила](/configuration/route/rule_action/#network_strategy) и [Маршрутизация](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Добавлено подключение через несколько сетей **1**
* Исправления и улучшения

**1**:

Аналогично стратегии в Surge.

Новые параметры позволяют подключаться через несколько сетевых интерфейсов, отдавать предпочтение одному типу интерфейса или использовать только его, а также задавать время ожидания перед переключением на другие интерфейсы.

См. [Поля подключения](/configuration/shared/dial/#network_strategy), [Действие правила](/configuration/route/rule_action/#network_strategy) и [Маршрутизация](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Исправления и улучшения

#### 1.11.0-alpha.12

* Параметры маршрутизации объединены с действиями маршрутизации **1**
* Добавлены элементы правил `network_type`, `network_is_expensive` и `network_is_constrainted` **2**
* Исправления и улучшения

**1**:

Параметры маршрутизации в действиях маршрутизации DNS больше не считаются устаревшими, см. [Действие маршрутизации DNS](/configuration/dns/rule_action/).

Кроме того, теперь `udp_disable_domain_unmapping` и `udp_connect` также можно настраивать в действии маршрутизации, см. [Действие маршрутизации](/configuration/route/rule_action/).

**2**:

В графических клиентах новые элементы правил маршрутизации позволяют учитывать тип сети (Wi-Fi, сотовая связь и т. д.), тарификацию трафика и состояние режима экономии данных.

См. [Правило маршрутизации](/configuration/route/rule/), [Правило маршрутизации DNS](/configuration/dns/rule/) и [Автономное правило](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Улучшена совместимость TUN **1**
* Исправления и улучшения

**1**:

При использовании стека TUN `gvisor`, если исходящее соединение установить не удалось, входящее соединение также не устанавливается и в ответ отправляется TCP RST, даже если запрос прошёл проверку правил маршрутизации.

#### 1.11.0-alpha.7

* Представлены действия правил **1**

**1**:

Новые действия правил заменяют устаревшие поля входящих и поля специальных исходящих. Их можно использовать для предварительного сопоставления **2**.

См. [Правило](/configuration/route/rule/), [Действие правила](/configuration/route/rule_action/), [Правило DNS](/configuration/dns/rule/) и [Действие правила DNS](/configuration/dns/rule_action/).

Для миграции см. [Миграция устаревших специальных исходящих на действия правил](/migration/#миграция-устаревших-специальных-исходящих-на-действия-правил-migrate-legacy-special-outbounds-to-rule-actions), [Миграция устаревших полей входящих на действия правил](/migration/#миграция-устаревших-полей-входящих-на-действия-правил-migrate-legacy-inbound-fields-to-rule-actions) и [Миграция устаревших параметров маршрутизации DNS на действия правил](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Аналогично предварительному сопоставлению в Surge.

В частности, для улучшения совместимости TUN новые действия правил позволяют отклонять запросы ещё до установления соединения. Для TCP отправляется TCP RST, для UDP-пакетов — сообщение ICMP о недоступности порта.

См. [Действие правила](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Версия quic-go обновлена до v0.48.1
* Исправлена настройка шлюза для TUN
* Исправления и улучшения

#### 1.11.0-alpha.2

* Добавлены предупреждения об использовании устаревших функций
* Исправления и улучшения

#### 1.11.0-alpha.1

* Версия quic-go обновлена до v0.48.0
* Исправления и улучшения

### 1.10.1

* Исправления и улучшения

### 1.10.0

Основные изменения с версии 1.9

* Представляем автоматическое перенаправление (auto-redirect) **1**
* Добавлена поддержка AdGuard DNS Filter **2**
* Поля адресов TUN объединены **3**
* Добавлены параметры настройки `auto-route` и `auto-redirect` **4**
* Прекращена поддержка go1.18 и go1.19 **5**
* В конфигурации JSON теперь допускается запятая после последнего элемента
* Улучшены анализаторы протоколов **6**
* Добавлен новый тип наборов правил `inline` **7**
* Добавлены параметры управления доступом к Clash API **8**
* В правила DNS добавлен элемент `rule_set_ip_cidr_accept_empty` для фильтрации адресов **9**
* Добавлена автоматическая перезагрузка локальных наборов правил
* Обновлён механизм отслеживания изменений файлов через fsnotify **10**
* В команду `rule-set match` добавлена поддержка IP-адресов
* Добавлена команда `rule-set decompile`
* Добавлен элемент правил `process_path_regex`
* Версия uTLS обновлена до v1.6.7 **11**
* Оптимизировано потребление памяти наборами правил **12**

**1**:

Новая функция auto-redirect позволяет TUN автоматически настраивать перенаправление соединений для повышения производительности прокси.

Если включена функция auto-redirect, новые параметры наборов адресов маршрутизации позволяют автоматически добавлять в межсетевой экран правила для целевых IP-подсетей (CIDR) из заданного набора правил.

В зависимости от настроек трафик к указанным или, наоборот, ко всем остальным адресам пойдёт в обход маршрутов sing-box. Это повышает производительность, например позволяет сохранить аппаратное ускорение прямого трафика на маршрутизаторе.

См. [TUN](/configuration/inbound/tun).

**2**:

Новая функция позволяет использовать списки AdGuard DNS Filter в sing-box без AdGuard Home.

См. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

См. [Миграция](/migration/#объединение-адресных-полей-tun-tun-address-fields-are-merged).

**4**:

См. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) и [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Из-за сложностей с сопровождением для сборки sing-box 1.10.0 требуется Go версии 1.20 или новее.

**6**:

Добавлены анализаторы протоколов BitTorrent, DTLS, RDP и SSH.

Анализатор QUIC теперь корректно извлекает имя сервера из запросов Chromium и распознаёт распространённые клиенты QUIC, включая Chromium, Safari, Firefox и quic-go (в том числе uquic, имитирующий Chrome).

**7**:

Новый тип [набора правил](/configuration/rule-set/) inline теперь используется по умолчанию. Он позволяет записывать автономные правила прямо в конфигурации, не создавая отдельный файл набора правил.

**8**:

Новые параметры управления доступом позволяют разрешить панелям управления Clash обращаться к Clash API в локальной сети и вручную ограничить список сайтов, которым доступен API.

См. [Clash API](/configuration/experimental/clash-api/).

**9**:

См. [Правило DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box теперь корректно использует fsnotify и продолжает отслеживать файл, даже если тот удалён или создан заново путём переименования (например, командой `mv`).

Изменение касается всех параметров пути с поддержкой перезагрузки, в том числе `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` и `rule_set.path`.

**11**:

Некоторые устаревшие отпечатки Chrome удалены. Вместо них будет использоваться отпечаток chrome. См. [uTLS](/configuration/shared/tls#utls).

**12**:

См. [Исходный формат](/configuration/rule-set/source-format/#version).

### 1.9.7

* Исправления и улучшения

#### 1.10.0-beta.11

* Версия uTLS обновлена до v1.6.7 **1**

**1**:

Некоторые устаревшие отпечатки Chrome удалены. Вместо них будет использоваться отпечаток chrome. См. [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Добавлен элемент правил `process_path_regex`
* Исправления и улучшения

_Автономные версии sing-box для macOS (от 1.9.5 до 1.10.0-beta.11, не включая последнюю) теперь не запускаются и не выводят сообщения об ошибке. Для запуска нужно вручную предоставить системному расширению разрешение **Полный доступ к диску**. Вероятно, это связано с изменением политики безопасности Apple. В следующих версиях мы добавим соответствующую подсказку._

### 1.9.6

* Исправления и улучшения

### 1.9.5

* Версия quic-go обновлена до v0.47.0
* Исправлена ошибка, из-за которой при прямом подключении не разрешались доменные имена
* При пустом результате поиска в кэше DNS теперь возвращается ошибка
* Исправлена сборка с go1.23
* Исправлена работа анализатора потоков
* Исправлено некорректное перенаправление в Clash API
* Устранена утечка каналов событий WireGuard
* Исправлена потеря тайм-аутов чтения в кэшированных соединениях
* Исправлена ошибка, из-за которой в Windows отключённый интерфейс выбирался по умолчанию
* Обновлены идентификаторы пакетов приложений для платформ Apple **1**

**1**:

См. [Миграция](/migration/#изменение-bundle-identifier-в-клиентах-для-платформ-apple-bundle-identifier-updates-in-apple-platform-clients).

Мы продолжаем работать над возвращением всех приложений sing-box в App Store и рассчитываем завершить работу в течение недели. SFI уже доступен в App Store, а остальные приложения — в TestFlight.

#### 1.10.0-beta.8

* Исправления и улучшения

_С помощью одного из пользователей мы возвращаем приложения sing-box в App Store и рассчитываем завершить работу в течение месяца. В TestFlight приложения уже доступны._

#### 1.10.0-beta.7

* Версия quic-go обновлена до v0.47.0
* Исправления и улучшения

#### 1.10.0-beta.6

* Добавлен анализатор RDP
* Исправления и улучшения

#### 1.10.0-beta.5

* В [Clash API](/configuration/experimental/clash-api/) добавлена поддержка PNA
* Исправления и улучшения

#### 1.10.0-beta.3

* Добавлен анализатор SSH
* Исправления и улучшения

#### 1.10.0-beta.2

* Для сборки используется go1.23
* Исправления и улучшения

### 1.9.4

* Версия quic-go обновлена до v0.46.0
* Обновлён алгоритм управления перегрузкой BBR в Hysteria2
* Значения ipv4hint и ipv6hint в записях HTTPS теперь фильтруются в соответствии со стратегией разрешения доменов
* Устранён сбой в Android при использовании правил сопоставления по процессу
* Исправлена ошибка, из-за которой правила фильтрации адресов принимали запросы, не относящиеся к IP-адресам
* Исправлена работа UDP-сервера для многопользовательских входящих Shadowsocks AEAD
* Исправлен список протоколов, предлагаемых по умолчанию транспортом QUIC в V2Ray
* Исправлено значение по умолчанию для верхней границы диапазона портов в конфигурации
* Исправлен сброс транспортов V2Ray
* Устранено аварийное завершение при создании в наборе правил повторяющихся ключей для `domain_suffix`
* Устранена утечка UDP-соединений при анализе протокола
* Исправления и улучшения

_Из-за проблем с нашей учётной записью разработчика Apple приложения sing-box для платформ Apple временно нельзя скачать или обновить. Если ваша компания или организация готова помочь нам вернуться в App Store, [свяжитесь с нами](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Версия quic-go обновлена до v0.46.0
* Исправления и улучшения

#### 1.10.0-alpha.25

* Добавлена поддержка AdGuard DNS Filter **1**

**1**:

Новая функция позволяет использовать списки AdGuard DNS Filter в sing-box без AdGuard Home.

См. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* В анализатор QUIC добавлена поддержка Chromium
* Анализатор QUIC теперь определяет тип клиента **1**
* Исправления и улучшения

**1**:

Анализатор QUIC теперь корректно извлекает имя сервера из запросов Chromium и распознаёт распространённые клиенты QUIC, включая Chromium, Safari, Firefox и quic-go (в том числе uquic, имитирующий Chrome).

См. [Анализ протоколов](/configuration/route/sniff/) и [Правило маршрутизации](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Оптимизировано потребление памяти наборами правил **1**
* Исправления и улучшения

**1**:

См. [Исходный формат](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Добавлен анализатор DTLS
* Исправления и улучшения

#### 1.10.0-alpha.19

* Добавлена команда `rule-set decompile`
* В команду `rule-set match` добавлена поддержка IP-адресов
* Исправления и улучшения

#### 1.10.0-alpha.18

* Добавлен новый тип наборов правил `inline` **1**
* Добавлена автоматическая перезагрузка локальных наборов правил
* Обновлён механизм отслеживания изменений файлов через fsnotify **2**
* Исправления и улучшения

**1**:

Новый тип [набора правил](/configuration/rule-set/) inline теперь используется по умолчанию. Он позволяет записывать автономные правила прямо в конфигурации, не создавая отдельный файл набора правил.

**2**:

sing-box теперь корректно использует fsnotify и продолжает отслеживать файл, даже если тот удалён или создан заново путём переименования (например, командой `mv`).

Изменение касается всех параметров пути с поддержкой перезагрузки, в том числе `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` и `rule_set.path`.

#### 1.10.0-alpha.17

* Несколько разрозненных изменений **1**
* Элементы правил `rule_set_ipcidr_match_source` переименованы **2**
* В правила DNS добавлен элемент `rule_set_ip_cidr_accept_empty` для фильтрации адресов **3**
* Версия quic-go обновлена до v0.45.1
* Исправления и улучшения

**1**:

Что-то могло сломаться. Сообщайте обо всех проблемах с этой версией.

**2**:

В правилах маршрутизации и DNS элемент `rule_set_ipcidr_match_source` переименован в `rule_set_ip_cidr_match_source`. Старое имя будет удалено в sing-box 1.11.0.

**3**:

См. [Правило DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Добавлены параметры настройки `auto-route` и `auto-redirect` **1**
* Исправления и улучшения

**1**:

См. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) и [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Поля адресов TUN объединены **1**
* В auto-redirect добавлена поддержка наборов адресов маршрутизации **2**

**1**:

См. [Миграция](/migration/#объединение-адресных-полей-tun-tun-address-fields-are-merged).

**2**:

Новая функция позволяет автоматически добавлять в межсетевой экран правила для целевых IP-подсетей (CIDR) из указанных наборов правил.

В зависимости от настроек трафик к указанным или, наоборот, ко всем остальным адресам пойдёт в обход маршрутов sing-box. Это повышает производительность, например позволяет сохранить аппаратное ускорение прямого трафика на маршрутизаторе.

См. [route_address_set](/configuration/inbound/tun/#route_address_set) и [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Исправлена ошибка настройки цепочки forward в nftables при использовании auto-redirect
* Исправления и улучшения

### 1.9.3

* Исправления и улучшения

#### 1.10.0-alpha.10

* Исправления и улучшения

### 1.9.2

* Исправления и улучшения

#### 1.10.0-alpha.8

* Прекращена поддержка go1.18 и go1.19 **1**
* Версия quic-go обновлена до v0.45.0
* Обновлён алгоритм управления перегрузкой BBR в Hysteria2
* Исправления и улучшения

**1**:

Из-за сложностей с сопровождением для сборки sing-box 1.10.0 требуется Go версии 1.20 или новее.

### 1.9.1

* Исправления и улучшения

#### 1.10.0-alpha.7

* Исправления и улучшения

#### 1.10.0-alpha.5

* Улучшена работа auto-redirect **1**

**1**:

Добавлены поддержка nftables и перехват DNS-запросов.

Входящие TUN с параметрами `auto_route` и `auto_redirect` теперь корректно работают на маршрутизаторах **без вмешательства пользователя**.

#### 1.10.0-alpha.4

* Исправлена работа auto-redirect **1**
* Улучшена работа auto-route в Linux **2**

**1**:

Входящие TUN с параметрами `auto_route` и `auto_redirect` теперь корректно работают на маршрутизаторах.

**2**:

Входящие TUN с параметрами `auto_route` и `strict_route` теперь корректно работают на маршрутизаторах и серверах, но нужно обновить настройки [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Функция auto-redirect перенесена в TUN **1**
* Исправления и улучшения

**1**:

Добавлена поддержка Linux.

См. [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* В конфигурации JSON теперь допускается запятая после последнего элемента
* Добавлена базовая поддержка auto-redirect для Android **1**
* Добавлен анализатор BitTorrent **2**

**1**:

Теперь в клиенте sing-box для Android можно использовать входящий redirect. Перенаправление TCP-трафика IPv4 автоматически настраивается через su.

Возможно, это немного облегчит симптомы у тех, кто страдает ОКР и считает, что redirect помогает заметно экономить заряд по сравнению с системным HTTP-прокси.

См. [Redirect](/configuration/inbound/redirect/).

**2**:

См. [Анализ протоколов](/configuration/route/sniff/).

### 1.9.0

* Исправления и улучшения

Основные изменения с версии 1.8

* Изменено поведение `domain_suffix` **1**
* Изменён формат `process_path` в Windows **2**
* Добавлены элементы правил DNS для фильтрации адресов **3**
* Добавлена поддержка параметров DNS `client-subnet` **4**
* Добавлена поддержка кэширования отклонённых ответов DNS **5**
* Добавлены параметры HTTP-прокси платформы `bypass_domain` и `search_domain` **6**
* В правила DNS добавлен недостающий элемент `rule_set_ipcidr_match_source` **7**
* Добавлена обработка событий управления питанием в Windows
* При отключённом `dns.independent_cache` кэш для DNS-транспорта fake-ip теперь всегда отключён
* Улучшена обработка усечённых DNS-ответов
* Обновлён протокол Hysteria
* Версия quic-go обновлена до v0.43.1
* Версия gVisor обновлена до 20240422.0
* Противодействие атакам TunnelVision **8**

**1**:

См. [Миграция](/migration/#изменение-поведения-domain_suffix-domain_suffix-behavior-update).

**2**:

См. [Миграция](/migration/#изменение-формата-process_path-в-windows-process_path-format-update-on-windows).

**3**:

Новая функция DNS позволяет точнее определять, к каким китайским сайтам подключаться в обход прокси, за счёт **утечек DNS-запросов**. При таком подходе не используйте локальный DNS без шифрования.

См. [Устаревшие поля фильтрации адресов](/configuration/dns/rule#устаревшие-поля-фильтрации-адресов-legacy-address-filter-fields).

[Пример клиента](/manual/proxy/client#обход-прокси-для-трафика-пользователей-в-китае-traffic-bypass-usage-for-chinese-users) обновлён.

**4**:

См. [DNS](/configuration/dns), [DNS-сервер](/configuration/dns/server) и [Правила DNS](/configuration/dns/rule).

Новая функция устраняет утечку DNS-запросов в сценарии, описанном в `alpha.1`. Мы обновили [пример клиента](/manual/proxy/client#обход-прокси-для-трафика-пользователей-в-китае-traffic-bypass-usage-for-chinese-users) с учётом этого изменения.

**5**:

Новая функция позволяет кэшировать результаты проверки по [устаревшим полям фильтрации адресов](/configuration/dns/rule/#устаревшие-поля-фильтрации-адресов-legacy-address-filter-fields) до истечения срока их действия.

**6**:

См. входящий [TUN](/configuration/inbound/tun).

**7**:

См. [Правило DNS](/configuration/dns/rule/).

**8**:

См. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Исправления и улучшения

#### 1.9.0-rc.20

* При использовании auto-route в Linux приоритет отдаётся `*_route_address`
* Исправлена работа `*_route_address` при использовании auto-route в Darwin

#### 1.8.14

* Устранено аварийное завершение в Hysteria2
* Исправления и улучшения

#### 1.9.0-rc.18

* В настройки EDNS0 Client Subnet добавлена поддержка произвольного префикса
* Исправлен сбой в Hysteria2
* Устранено повреждение данных `store_rdrc`
* Версия quic-go обновлена до v0.43.1
* Исправления и улучшения

#### 1.9.0-rc.16

* Противодействие атакам TunnelVision **1**
* Исправления и улучшения

**1**:

См. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Исправления и улучшения

#### 1.8.13

* Исправлено сопоставление fake-ip
* Исправления и улучшения

#### 1.9.0-rc.14

* Исправления и улучшения

#### 1.9.0-rc.13

* Обновлён протокол Hysteria
* Версия quic-go обновлена до v0.43.0
* Версия gVisor обновлена до 20240422.0
* Исправления и улучшения

#### 1.8.12

* Теперь у нас есть официальные репозитории APT и DNF **1**
* Исправлен MTU пакетов для протоколов QUIC
* Исправления и улучшения

**1**:

Включая стабильные и бета-версии, см. <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Исправления и улучшения

#### 1.8.11

* Исправления и улучшения

#### 1.8.10

* Исправления и улучшения

#### 1.9.0-beta.17

* Версия `quic-go` обновлена до v0.42.0
* Исправления и улучшения

#### 1.9.0-beta.16

* Исправления и улучшения

_Apple временно заблокировала распространение наших приложений через TestFlight, возможно, из-за слишком большого числа бета-версий. Сейчас нельзя присоединиться к тестированию, установить или обновить бета-версию sing-box. Дождитесь окончания рассмотрения._

#### 1.9.0-beta.14

* Версия gVisor обновлена до 20240212.0-65-g71212d503
* Исправления и улучшения

#### 1.8.9

* Исправления и улучшения

#### 1.8.8

* Исправления и улучшения

#### 1.9.0-beta.7

* Исправления и улучшения

#### 1.9.0-beta.6

* Исправлены элементы правил DNS для фильтрации адресов **1**
* Исправлена ошибка, из-за которой исходящий DNS возвращал неверные данные
* Исправления и улучшения

**1**:

Исправлена проблема, при которой правило DNS для фильтрации адресов при определённых обстоятельствах ошибочно отклонялось. Если вы включили `store_rdrc` для сохранения результатов, рекомендуется очистить файл кэша.

#### 1.8.7

* Исправления и улучшения

#### 1.9.0-alpha.15

* Исправления и улучшения

#### 1.9.0-alpha.14

* Улучшена обработка усечённых DNS-ответов
* Исправления и улучшения

#### 1.9.0-alpha.13

* Исправления и улучшения

#### 1.8.6

* Исправления и улучшения

#### 1.9.0-alpha.12

* Добавлена обработка событий управления питанием в Windows
* При отключённом `dns.independent_cache` кэш для DNS-транспорта fake-ip теперь всегда отключён
* Исправления и улучшения

#### 1.9.0-alpha.11

* В правила DNS добавлен недостающий элемент `rule_set_ipcidr_match_source` **1**
* Исправления и улучшения

**1**:

См. [Правило DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Добавлены параметры HTTP-прокси платформы `bypass_domain` и `search_domain` **1**
* Исправления и улучшения

**1**:

См. входящий [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Добавлена поддержка кэширования отклонённых ответов DNS **1**
* Исправления и улучшения

**1**:

Новая функция позволяет кэшировать результаты проверки по [устаревшим полям фильтрации адресов](/configuration/dns/rule/#устаревшие-поля-фильтрации-адресов-legacy-address-filter-fields) до истечения срока их действия.

#### 1.9.0-alpha.7

* Версия gVisor обновлена до 20240206.0
* Исправления и улучшения

#### 1.9.0-alpha.6

* Исправления и улучшения

#### 1.9.0-alpha.3

* Версия `quic-go` обновлена до v0.41.0
* Исправления и улучшения

#### 1.9.0-alpha.2

* Добавлена поддержка параметров DNS `client-subnet` **1**
* Исправления и улучшения

**1**:

См. [DNS](/configuration/dns), [DNS-сервер](/configuration/dns/server) и [Правила DNS](/configuration/dns/rule).

Новая функция устраняет утечку DNS-запросов в сценарии, описанном в `alpha.1`. Мы обновили [пример клиента](/manual/proxy/client#обход-прокси-для-трафика-пользователей-в-китае-traffic-bypass-usage-for-chinese-users) с учётом этого изменения.

#### 1.9.0-alpha.1

* Изменено поведение `domain_suffix` **1**
* Изменён формат `process_path` в Windows **2**
* Добавлены элементы правил DNS для фильтрации адресов **3**

**1**:

См. [Миграция](/migration/#изменение-поведения-domain_suffix-domain_suffix-behavior-update).

**2**:

См. [Миграция](/migration/#изменение-формата-process_path-в-windows-process_path-format-update-on-windows).

**3**:

Новая функция DNS позволяет точнее определять, к каким китайским сайтам подключаться в обход прокси, за счёт **утечек DNS-запросов**. При таком подходе не используйте локальный DNS без шифрования.

См. [Устаревшие поля фильтрации адресов](/configuration/dns/rule#устаревшие-поля-фильтрации-адресов-legacy-address-filter-fields).

[Пример клиента](/manual/proxy/client#обход-прокси-для-трафика-пользователей-в-китае-traffic-bypass-usage-for-chinese-users) обновлён.

#### 1.8.5

* Исправления и улучшения

#### 1.8.4

* Исправления и улучшения

#### 1.8.2

* Исправления и улучшения

#### 1.8.1

* Исправления и улучшения

### 1.8.0

* Исправления и улучшения

Основные изменения с версии 1.7

* Настройки файла кэша вынесены из Clash API в отдельный раздел **1**
* Представляем [набор правил](/configuration/rule-set/) **2**
* Добавлены команды `sing-box geoip`, `sing-box geosite` и `sing-box rule-set` **3**
* Разрешены вложенные логические правила **4**
* Независимые правила `source_ip_is_private` и `ip_is_private` **5**
* Добавлен контекст в сообщение об ошибке декодирования JSON **6**
* Внутренние запросы fake-ip теперь отклоняются **7**
* Добавлена поддержка GSO для системных интерфейсов TUN и WireGuard **8**
* Добавлен параметр `idle_timeout` для исходящего URLTest **9**
* Добавлено простое обнаружение петель (loopback)
* Оптимизировано потребление памяти неактивными соединениями
* Версия uTLS обновлена до 1.5.4 **10**
* Обновлены зависимости **11**

**1**:

См. [Файл кэша](/configuration/experimental/cache-file/) и [Миграция](/migration/#миграция-файла-кэша-из-clash-api-в-независимые-параметры-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Набор правил (rule-set) — это самостоятельная коллекция правил. Для повышения производительности её можно скомпилировать в двоичный формат. По сравнению с устаревшими ресурсами GeoIP и Geosite набор правил поддерживает больше типов правил, быстрее загружается, потребляет меньше памяти и может обновляться автоматически.

См. [Маршрутизация#rule_set](/configuration/route/#rule_set), [Правило маршрутизации](/configuration/route/rule/), [Правило DNS](/configuration/dns/rule/), [Набор правил](/configuration/rule-set/), [Исходный формат](/configuration/rule-set/source-format/) и [Автономное правило](/configuration/rule-set/headless-rule/).

Для миграции GEO-ресурсов см. [Миграция GeoIP на наборы правил](/migration/#миграция-с-geoip-на-наборы-правил-migrate-geoip-to-rule-sets) и [Миграция Geosite на наборы правил](/migration/#миграция-с-geosite-на-наборы-правил-migrate-geosite-to-rule-sets).

**3**:

Новые команды позволяют управлять ресурсами GeoIP и Geosite и наборами правил, а также переносить данные из ресурсов GEO в наборы правил.

**4**:

В правилах маршрутизации, правилах DNS и новых автономных правилах теперь можно вкладывать логические правила друг в друга.

**5**:

В GeoIP никогда не было страны с кодом `private`. На самом деле это правило было реализовано в самом V2Ray. Поскольку GeoIP устарел, мы выделили правило в самостоятельное. См. раздел [Миграция](/migration/#миграция-с-geoip-на-наборы-правил-migrate-geoip-to-rule-sets).

**6**:

Сообщения об ошибках разбора JSON теперь содержат путь к текущему ключу. Требуется сборка с Go 1.21 или новее.

**7**:

Все внутренние DNS-запросы теперь пропускают правила DNS, в которых `server` указывает на сервер типа `fakeip`. Сервер типа `fakeip` больше нельзя выбрать DNS-сервером по умолчанию.

Это изменение призвано пресечь некорректное использование и по сути не требует никаких действий.

**8**:

См. входящий [TUN](/configuration/inbound/tun/) и исходящий [WireGuard](/configuration/outbound/wireguard/).

**9**:

Когда URLTest неактивен в течение определённого периода времени, запланированная проверка задержки будет приостановлена.

**10**:

Добавлены новые [отпечатки](/configuration/shared/tls#utls). Кроме того, начиная с этого выпуска uTLS требует как минимум Go 1.20.

**11**:

Обновлены `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` и `wireguard-go` до последних версий, `quic-go` до `0.40.1` и `gvisor` до `20231204.0`

#### 1.8.0-rc.11

* Исправления и улучшения

#### 1.7.8

* Исправления и улучшения

#### 1.8.0-rc.10

* Исправления и улучшения

#### 1.7.7

* Исправлена проверка `path` в транспорте V2Ray **1**
* Исправления и улучшения

**1**:

См. [Транспорт V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Исправления и улучшения

#### 1.8.0-rc.3

* Исправлена проверка `path` в транспорте V2Ray **1**
* Исправления и улучшения

**1**:

См. [Транспорт V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Исправления и улучшения

#### 1.8.0-rc.1

* Исправления и улучшения

#### 1.8.0-beta.9

* Добавлено простое обнаружение петель (loopback)
* Исправления и улучшения

#### 1.7.5

* Исправления и улучшения

#### 1.8.0-alpha.17

* Добавлена поддержка GSO для системных интерфейсов TUN и WireGuard **1**
* Версия uTLS обновлена до 1.5.4 **2**
* Обновлены зависимости **3**
* Исправления и улучшения

**1**:

См. входящий [TUN](/configuration/inbound/tun/) и исходящий [WireGuard](/configuration/outbound/wireguard/).

**2**:

Добавлены новые [отпечатки](/configuration/shared/tls#utls). Кроме того, начиная с этого выпуска uTLS требует как минимум Go 1.20.

**3**:

Обновлены `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` и `wireguard-go` до последних версий, а также `gvisor` до `20231204.0`

Это может что-нибудь сломать, удачи!

#### 1.7.4

* Исправления и улучшения

_Проверка в App Store затянулась, поэтому мы выпускаем эту версию, не дожидаясь одобрения Apple. Обновления для платформ Apple выйдут позже._

#### 1.8.0-alpha.16

* Исправления и улучшения

#### 1.8.0-alpha.15

* Несколько разрозненных изменений **1**
* Исправления и улучшения

**1**:

Изменение призвано сократить потребление памяти неактивными соединениями. Протоколы, для которых оно может дать эффект, приведены в таблице.

| Протокол | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-прокси | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Мультиплексирование | ✗ | ✓ |
| Обычный TLS (Trojan/VLESS без дополнительных подпротоколов) | ✓ | /                |
| Другие протоколы | ✗ | ✗ |

При этом могло сломаться что угодно. Сообщайте обо всех проблемах с этой версией.

#### 1.8.0-alpha.13

* Исправления и улучшения

#### 1.8.0-alpha.10

* Добавлен параметр `idle_timeout` для исходящего URLTest **1**
* Исправления и улучшения

**1**:

Когда URLTest неактивен в течение определённого периода времени, запланированная проверка задержки будет приостановлена.

#### 1.7.2

* Исправления и улучшения

#### 1.8.0-alpha.8

* Добавлен контекст в сообщение об ошибке декодирования JSON **1**
* Внутренние запросы fake-ip теперь отклоняются **2**
* Исправления и улучшения

**1**:

Сообщения об ошибках разбора JSON теперь содержат путь к текущему ключу. Требуется сборка с Go 1.21 или новее.

**2**:

Все внутренние DNS-запросы теперь пропускают правила DNS, в которых `server` указывает на сервер типа `fakeip`. Сервер типа `fakeip` больше нельзя выбрать DNS-сервером по умолчанию.

Это изменение призвано пресечь некорректное использование и по сути не требует никаких действий.

#### 1.8.0-alpha.7

* Исправления и улучшения

#### 1.7.1

* Исправления и улучшения

#### 1.8.0-alpha.6

* Исправлена логика сопоставления наборов правил **1**
* Исправления и улучшения

**1**:

Теперь правила из элемента `rule_set` логически объединяются с правилом, которое ссылается на набор. Раньше к ним безусловно применялась операция И (AND).

#### 1.8.0-alpha.5

* Параллельная инициализация наборов правил
* Независимые правила `source_ip_is_private` и `ip_is_private` **1**

**1**:

В GeoIP никогда не было страны с кодом `private`. На самом деле это правило было реализовано в самом V2Ray. Поскольку GeoIP устарел, мы выделили правило в самостоятельное. См. раздел [Миграция](/migration/#миграция-с-geoip-на-наборы-правил-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Настройки файла кэша вынесены из Clash API в отдельный раздел **1**
* Представляем [набор правил](/configuration/rule-set/) **2**
* Добавлены команды `sing-box geoip`, `sing-box geosite` и `sing-box rule-set` **3**
* Разрешены вложенные логические правила **4**

**1**:

См. [Файл кэша](/configuration/experimental/cache-file/) и [Миграция](/migration/#миграция-файла-кэша-из-clash-api-в-независимые-параметры-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Набор правил (rule-set) — это самостоятельная коллекция правил. Для повышения производительности её можно скомпилировать в двоичный формат. По сравнению с устаревшими ресурсами GeoIP и Geosite набор правил поддерживает больше типов правил, быстрее загружается, потребляет меньше памяти и может обновляться автоматически.

См. [Маршрутизация#rule_set](/configuration/route/#rule_set), [Правило маршрутизации](/configuration/route/rule/), [Правило DNS](/configuration/dns/rule/), [Набор правил](/configuration/rule-set/), [Исходный формат](/configuration/rule-set/source-format/) и [Автономное правило](/configuration/rule-set/headless-rule/).

Для миграции GEO-ресурсов см. [Миграция GeoIP на наборы правил](/migration/#миграция-с-geoip-на-наборы-правил-migrate-geoip-to-rule-sets) и [Миграция Geosite на наборы правил](/migration/#миграция-с-geosite-на-наборы-правил-migrate-geosite-to-rule-sets).

**3**:

Новые команды позволяют управлять ресурсами GeoIP и Geosite и наборами правил, а также переносить данные из ресурсов GEO в наборы правил.

**4**:

В правилах маршрутизации, правилах DNS и новых автономных правилах теперь можно вкладывать логические правила друг в друга.

### 1.7.0

* Исправления и улучшения

Основные изменения с версии 1.6

* Добавлена [поддержка исключающих маршрутов](/configuration/inbound/tun/) для входящего TUN
* В [настройки прослушивания входящего](/configuration/shared/listen/) добавлен параметр `udp_disable_domain_unmapping` **1**
* Добавлена поддержка [транспорта V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Серверы мультиплексирования и UoT перенесены во входящие **3**
* Добавлена поддержка TCP Brutal для мультиплексирования **4**
* Добавлены правила маршрутизации и DNS `wifi_ssid` и `wifi_bssid` **5**
* Версия quic-go обновлена до v0.40.0
* Версия gVisor обновлена до 20231113.0

**1**:

Если эта функция включена и в запросе на проксирование UDP указан домен, в ответ передаётся исходный адрес пакета вместо сопоставленного с ним доменного имени.

Параметр обеспечивает совместимость с такими клиентами, как Surge, которые не поддерживают приём UDP-пакетов с доменными именами в качестве адресов.

**2**:

Представлен в V2Ray 5.10.0.

Новый транспорт HTTPUpgrade производительнее WebSocket и лучше подходит для использования CDN не по назначению.

**3**:

Начиная с версии 1.7.0 мультиплексирование по умолчанию отключено. Его нужно явно включить в настройках входящего.

**4**

Алгоритм управления перегрузкой Hysteria Brutal для TCP. На сервере Linux необходимо установить модуль ядра, подробнее см. [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Поддерживается только в графических клиентах на Android и платформах Apple.

#### 1.7.0-rc.3

* Исправления и улучшения

#### 1.6.7

* В автономный графический клиент для macOS добавлена кнопка удаления системного расширения
* Исправлена потеря контекста пользователя для UDP во входящих TUIC и Hysteria2
* Исправления и улучшения

#### 1.7.0-rc.2

* Исправлена потеря контекста пользователя для UDP во входящих TUIC и Hysteria2
* В автономный графический клиент для macOS добавлена кнопка удаления системного расширения

#### 1.6.6

* Исправления и улучшения

#### 1.7.0-rc.1

* Исправления и улучшения

#### 1.7.0-beta.5

* Версия gVisor обновлена до 20231113.0
* Исправления и улучшения

#### 1.7.0-beta.4

* Добавлены правила маршрутизации и DNS `wifi_ssid` и `wifi_bssid` **1**
* Исправления и улучшения

**1**:

Поддерживается только в графических клиентах на Android и платформах Apple.

#### 1.7.0-beta.3

* Исправлена ошибка, из-за которой нулевой TTL сбрасывался некорректно
* Исправления и улучшения

#### 1.6.5

* Исправлен сбой при неудачной аутентификации во входящем TUIC
* Исправления и улучшения

#### 1.7.0-beta.2

* Исправлен сбой при неудачной аутентификации во входящем TUIC
* Версия quic-go обновлена до v0.40.0
* Исправления и улучшения

#### 1.6.4

* Исправления и улучшения

#### 1.7.0-beta.1

* Исправления и улучшения

#### 1.6.3

* В клиентах для iOS и Android исправлено автоматическое обновление профиля
* Исправления и улучшения

#### 1.7.0-alpha.11

* В клиентах для iOS и Android исправлено автоматическое обновление профиля
* Исправления и улучшения

#### 1.7.0-alpha.10

* Исправлена работа tcp-brutal с TLS
* Исправлена проблема, при которой клиент Android в некоторых случаях не закрывался
* Исправления и улучшения

#### 1.6.2

* Исправления и улучшения

#### 1.6.1

* Наш [клиент для Android](/clients/android/) теперь доступен в Google Play Store ▶️
* Исправления и улучшения

#### 1.7.0-alpha.6

* Исправления и улучшения

#### 1.7.0-alpha.4

* Серверы мультиплексирования и UoT перенесены во входящие **1**
* Добавлена поддержка TCP Brutal для мультиплексирования **2**

**1**:

Начиная с версии 1.7.0 мультиплексирование по умолчанию отключено. Его нужно явно включить в настройках входящего.

**2**

Алгоритм управления перегрузкой Hysteria Brutal для TCP. На сервере Linux необходимо установить модуль ядра, подробнее см. [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Добавлена поддержка [транспорта V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Исправления и улучшения

**1**:

Представлен в V2Ray 5.10.0.

Новый транспорт HTTPUpgrade производительнее WebSocket и лучше подходит для использования CDN не по назначению.

### 1.6.0

* Исправления и улучшения

Основные изменения с версии 1.5

* Наш [клиент для Apple tvOS](/clients/apple/) теперь доступен в App Store 🍎
* Обновлено управление перегрузкой BBR для TUIC и Hysteria2 **1**
* Обновлён алгоритм управления перегрузкой Brutal в Hysteria2
* Добавлен параметр `brutal_debug` для Hysteria2
* Обновлён протокол Hysteria прежней версии **2**
* Добавлена команда для создания самоподписанного сертификата TLS и ключа
* Как и планировалось, удалены [устаревшие функции](/deprecated/)

**1**:

Ни одна из существующих реализаций алгоритма управления перегрузкой BBR на Go не прошла проверку кода или модульное тестирование. Это обновление призвано устранить проблемы с многократной отправкой данных в прежней реализации, но может вызвать новые ошибки.

**2**

После обсуждения с автором протокола мы привели параметры алгоритма управления перегрузкой Brutal и протокола QUIC в Hysteria 1 в соответствие с Hysteria 2

#### 1.7.0-alpha.2

* Исправлены ошибки, появившиеся в 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Добавлена [поддержка исключающих маршрутов](/configuration/inbound/tun/) для входящего TUN
* В [настройки прослушивания входящего](/configuration/shared/listen/) добавлен параметр `udp_disable_domain_unmapping` **1**
* Исправления и улучшения

**1**:

Если эта функция включена и в запросе на проксирование UDP указан домен, в ответ передаётся исходный адрес пакета вместо сопоставленного с ним доменного имени.

Параметр обеспечивает совместимость с такими клиентами, как Surge, которые не поддерживают приём UDP-пакетов с доменными именами в качестве адресов.

#### 1.5.5

* Исправлена работа `auto_route` для IPv6 в Linux **1**
* Добавлены отдельные сборки для старых версий Windows и macOS **2**
* Исправления и улучшения

**1**:

Когда `auto_route` включён, а `strict_route` выключен, устройство теперь доступно с внешних IPv6-адресов.

**2**:

Для сборки используется Go 1.20 — последняя версия, работающая в Windows 7 и 8, Windows Server 2008 и 2012, а также в macOS 10.13 High Sierra и 10.14 Mojave.

#### 1.6.0-rc.4

* Исправления и улучшения

#### 1.6.0-rc.1

* Добавлены отдельные сборки для старых версий Windows и macOS **1**
* Исправления и улучшения

**1**:

Для сборки используется Go 1.20 — последняя версия, работающая в Windows 7 и 8, Windows Server 2008 и 2012, а также в macOS 10.13 High Sierra и 10.14 Mojave.

#### 1.6.0-beta.4

* Исправлена работа `auto_route` для IPv6 в Linux **1**
* Исправления и улучшения

**1**:

Когда `auto_route` включён, а `strict_route` выключен, устройство теперь доступно с внешних IPv6-адресов.

#### 1.5.4

* Исправлен сбой кэша Clash на устройствах arm32
* Исправления и улучшения

#### 1.6.0-beta.3

* Обновлён протокол Hysteria прежней версии **1**
* Исправления и улучшения

**1**

После обсуждения с автором протокола мы привели параметры алгоритма управления перегрузкой Brutal и протокола QUIC в Hysteria 1 в соответствие с Hysteria 2

#### 1.6.0-beta.2

* Добавлена команда для создания самоподписанного сертификата TLS и ключа
* Обновлён алгоритм управления перегрузкой Brutal в Hysteria2
* Исправлен сбой кэша Clash на устройствах arm32
* Версия golang.org/x/net обновлена до v0.17.0
* Исправления и улучшения

#### 1.6.0-beta.3

* Обновлён протокол Hysteria прежней версии **1**
* Исправления и улучшения

**1**

После обсуждения с автором протокола мы привели параметры алгоритма управления перегрузкой Brutal и протокола QUIC в Hysteria 1 в соответствие с Hysteria 2

#### 1.6.0-beta.2

* Добавлена команда для создания самоподписанного сертификата TLS и ключа
* Обновлён алгоритм управления перегрузкой Brutal в Hysteria2
* Исправлен сбой кэша Clash на устройствах arm32
* Версия golang.org/x/net обновлена до v0.17.0
* Исправления и улучшения

#### 1.5.3

* Исправлена совместимость с Android 14
* Исправления и улучшения

#### 1.6.0-beta.1

* Исправления и улучшения

#### 1.6.0-alpha.5

* Исправлена совместимость с Android 14
* Обновлено управление перегрузкой BBR для TUIC и Hysteria2 **1**
* Исправления и улучшения

**1**:

Ни одна из существующих реализаций алгоритма управления перегрузкой BBR на Go не прошла проверку кода или модульное тестирование. Это обновление призвано устранить утечку памяти в новой реализации, появившейся в 1.6.0-alpha.1, но может вызвать новые ошибки.

#### 1.6.0-alpha.4

* Добавлен параметр `brutal_debug` для Hysteria2
* Исправления и улучшения

#### 1.5.2

* Наш [клиент для Apple tvOS](/clients/apple/) теперь доступен в App Store 🍎
* Исправления и улучшения

#### 1.6.0-alpha.3

* Исправления и улучшения

#### 1.6.0-alpha.2

* Исправления и улучшения

#### 1.5.1

* Исправления и улучшения

#### 1.6.0-alpha.1

* Обновлено управление перегрузкой BBR для TUIC и Hysteria2 **1**
* Версия quic-go обновлена до v0.39.0
* Версия gVisor обновлена до 20230814.0
* Как и планировалось, удалены [устаревшие функции](/deprecated/)
* Исправления и улучшения

**1**:

Ни одна из существующих реализаций алгоритма управления перегрузкой BBR на Go не прошла проверку кода или модульное тестирование. Это обновление призвано устранить проблемы с многократной отправкой данных в прежней реализации, но может вызвать новые ошибки.

### 1.5.0

* Исправления и улучшения

Основные изменения с версии 1.4

* Добавлена поддержка [ECH на стороне сервера](/configuration/shared/tls/) для TLS
* Улучшена конфигурация клиента TLS ECH
* Добавлен генератор пар ключей TLS ECH **1**
* Добавлена поддержка TLS ECH для протоколов на основе QUIC **2**
* Добавлена поддержка KDE для параметра `set_system_proxy` во входящем HTTP
* Добавлена поддержка протокола Hysteria2 **3**
* Добавлен параметр `interrupt_exist_connections` для исходящих `Selector` и `URLTest` **4**
* Добавлена поддержка проверки DNS-01 при выпуске TLS-сертификатов через ACME **5**
* Добавлена команда `merge` **6**
* Отмечены [устаревшие функции](/deprecated/)

**1**:

Используйте команду `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Поддерживаются все входящие и исходящие, включая `Naiveproxy`, `Hysteria[/2]`, `TUIC` и `V2ray QUIC transport`.

**3**:

См. [входящий Hysteria2](/configuration/inbound/hysteria2/) и [исходящий Hysteria2](/configuration/outbound/hysteria2/)

Описание протокола см. на сайте [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Прерывать существующие соединения при изменении выбранного исходящего.

Эта настройка влияет только на входящие соединения. Внутренние соединения прерываются всегда.

**5**:

Поддерживаются только `Alibaba Cloud DNS` и `Cloudflare`, см. [Поля ACME](/configuration/shared/tls#поля-acme-acme-fields) и [Поля проверки DNS01](/configuration/shared/dns01_challenge/).

**6**:

Команда также обрабатывает пути к ресурсам в файле конфигурации и встраивает в него сами ресурсы, например сертификаты TLS и закрытые ключи SSH.

#### 1.5.0-rc.6

* Исправления и улучшения

#### 1.4.6

* Исправления и улучшения

#### 1.5.0-rc.5

* Во входящем SOCKS5 устранена уязвимость, связанная с ошибкой аутентификации
* Исправления и улучшения

**Уведомление о безопасности**

В этом обновлении устранена уязвимость во входящем SOCKS в sing-box, связанная с ошибкой аутентификации. Она позволяла злоумышленнику обходить проверку подлинности пользователя с помощью специально сформированных запросов. Всем, чьи SOCKS-серверы с аутентификацией пользователей доступны из недоверенных сетей, рекомендуется немедленно обновиться.

#### 1.4.5

* Во входящем SOCKS5 устранена уязвимость, связанная с ошибкой аутентификации
* Исправления и улучшения

**Уведомление о безопасности**

В этом обновлении устранена уязвимость во входящем SOCKS в sing-box, связанная с ошибкой аутентификации. Она позволяла злоумышленнику обходить проверку подлинности пользователя с помощью специально сформированных запросов. Всем, чьи SOCKS-серверы с аутентификацией пользователей доступны из недоверенных сетей, рекомендуется немедленно обновиться.

#### 1.5.0-rc.3

* Исправления и улучшения

#### 1.5.0-beta.12

* Добавлена команда `merge` **1**
* Исправления и улучшения

**1**:

Команда также обрабатывает пути к ресурсам в файле конфигурации и встраивает в него сами ресурсы, например сертификаты TLS и закрытые ключи SSH.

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

* Добавлена поддержка проверки DNS-01 при выпуске TLS-сертификатов через ACME **1**
* Исправления и улучшения

**1**:

Поддерживаются только `Alibaba Cloud DNS` и `Cloudflare`, см. [Поля ACME](/configuration/shared/tls#поля-acme-acme-fields) и [Поля проверки DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Добавлен параметр `interrupt_exist_connections` для исходящих `Selector` и `URLTest` **1**
* Исправления и улучшения

**1**:

Прерывать существующие соединения при изменении выбранного исходящего.

Эта настройка влияет только на входящие соединения. Внутренние соединения прерываются всегда.

#### 1.4.3

* Исправления и улучшения

#### 1.5.0-beta.8

* Исправления и улучшения

#### 1.4.2

* Исправления и улучшения

#### 1.5.0-beta.6

* Исправлены проблемы совместимости с официальным сервером и клиентом Hysteria2
* Исправления и улучшения
* Отмечены [устаревшие функции](/deprecated/)

#### 1.5.0-beta.3

* Исправления и улучшения
* Обновлена документация Hysteria2 **1**

**1**:

Добавлены примечания о проблемах совместимости с официальным сервером и клиентом Hysteria2 при использовании `fastOpen=false` или UDP MTU >= 1200.

#### 1.5.0-beta.2

* Добавлена поддержка протокола Hysteria2 **1**
* Исправления и улучшения

**1**:

См. [входящий Hysteria2](/configuration/inbound/hysteria2/) и [исходящий Hysteria2](/configuration/outbound/hysteria2/)

Описание протокола см. на сайте [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Добавлена поддержка [ECH на стороне сервера](/configuration/shared/tls/) для TLS
* Улучшена конфигурация клиента TLS ECH
* Добавлен генератор пар ключей TLS ECH **1**
* Добавлена поддержка TLS ECH для протоколов на основе QUIC **2**
* Добавлена поддержка KDE для параметра `set_system_proxy` во входящем HTTP

**1**:

Используйте команду `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Поддерживаются все входящие и исходящие, включая `Naiveproxy`, `Hysteria`, `TUIC` и `V2ray QUIC transport`.

#### 1.4.1

* Исправления и улучшения

### 1.4.0

* Исправлены ошибки и обновлены зависимости

Основные изменения с версии 1.3

* Добавлена поддержка TUIC **1**
* Добавлен параметр `udp_over_stream` для клиента TUIC **2**
* Добавлена поддержка MultiPath TCP **3**
* Добавлены параметры `include_interface` и `exclude_interface` для входящего TUN
* При отсутствии сети или простое устройства периодические задачи приостанавливаются
* Улучшены клиенты для Android и платформ Apple

*1*:

См. [входящий TUIC](/configuration/inbound/tuic/) и [исходящий TUIC](/configuration/outbound/tuic/)

**2**:

Это адаптация [протокола UDP поверх TCP](/configuration/shared/udp-over-tcp/) для TUIC. Она позволяет ретранслировать UDP по потокам QUIC, чего нет в самом TUIC. Поскольку это дополнение к протоколу, на сервере нужно использовать sing-box или другую программу с поддержкой этого дополнения.

При обычном проксировании UDP этот режим не даёт преимуществ. Его следует использовать только для ретрансляции потокового UDP-трафика (в основном потоков QUIC).

*3*:

Требуется компиляция sing-box с Go 1.21.

#### 1.4.0-rc.3

* Исправления и улучшения

#### 1.4.0-rc.2

* Исправления и улучшения

#### 1.4.0-rc.1

* Исправлена работа UDP в TUIC

#### 1.4.0-beta.6

* Добавлен параметр `udp_over_stream` для клиента TUIC **1**
* Добавлены параметры `include_interface` и `exclude_interface` для входящего TUN
* Исправления и улучшения

**1**:

Это адаптация [протокола UDP поверх TCP](/configuration/shared/udp-over-tcp/) для TUIC. Она позволяет ретранслировать UDP по потокам QUIC, чего нет в самом TUIC. Поскольку это дополнение к протоколу, на сервере нужно использовать sing-box или другую программу с поддержкой этого дополнения.

При обычном проксировании UDP этот режим не даёт преимуществ. Его следует использовать только для ретрансляции потокового UDP-трафика (в основном потоков QUIC).

#### 1.4.0-beta.5

* Исправления и улучшения

#### 1.4.0-beta.4

* Графические клиенты теперь запоминают, какие группы раскрыты
* Исправления и улучшения

#### 1.4.0-beta.3

* Исправления и улучшения

#### 1.4.0-beta.2

* Добавлена поддержка MultiPath TCP **1**
* Из-за изменений в зависимостях прекращена поддержка QUIC для Go 1.18 и 1.19
* Исправления и улучшения

*1*:

Требуется компиляция sing-box с Go 1.21.

#### 1.4.0-beta.1

* Добавлена поддержка TUIC **1**
* При отсутствии сети или простое устройства периодические задачи приостанавливаются
* Исправления и улучшения

*1*:

См. [входящий TUIC](/configuration/inbound/tuic/) и [исходящий TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Исправления и улучшения

#### 1.3.5

* Исправления и улучшения
* Представляем наши клиентские приложения для [Apple tvOS](/clients/apple/) **1**
* В клиент для Android добавлены настройка прокси для отдельных приложений и поддержка триггеров установки и обновления приложений
* Добавлена поддержка обмена профилями для клиентов Android/iOS/macOS

**1**:

Поскольку приложению требуется tvOS 17, пока его нельзя отправить в App Store. Скачать его можно только через TestFlight.

#### 1.3.4

* Исправления и улучшения
* Мы теперь в [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) и всегда будем распространять приложение бесплатно! Из-за более строгой и длительной проверки версии для магазина будут выходить с задержкой.
* Мы подготовили автономную версию клиента для macOS. Исходное расширение приложения можно распространять только через App Store. Автономную версию можно скачать в составе выпуска в виде файла SFM-version-universal.zip.

#### 1.3.3

* Исправления и улучшения

#### 1.3.1-rc.1

* Исправлены ошибки и обновлены зависимости

#### 1.3.1-beta.3

* Представляем наши новые клиентские приложения для [iOS](/clients/apple/) и [macOS](/clients/apple/) **1**
* Исправления и улучшения

**1**:

Старая ссылка на TestFlight и прежняя версия приложения больше не работают.

#### 1.3.1-beta.2

* Исправлены ошибки и обновлены зависимости

#### 1.3.1-beta.1

* Исправления и улучшения

### 1.3.0

* Исправлены ошибки и обновлены зависимости

Основные изменения с версии 1.2

* Добавлена поддержка [FakeIP](/configuration/dns/fakeip/) **1**
* Улучшено мультиплексирование **2**
* Добавлена поддержка [обратного сопоставления DNS](/configuration/dns#reverse_mapping)
* Добавлено действие правила DNS `rewrite_ttl`
* Добавлен параметр Clash API `store_fakeip`
* Добавлена поддержка нескольких пиров для исходящего [WireGuard](/configuration/outbound/wireguard#peers)
* Добавлено обнаружение петель (loopback)
* В Clash API добавлена совместимость с API Clash.Meta
* Если указанный каталог `external_ui` для Clash пуст, по умолчанию загружается Yacd-meta
* Добавлены параметры path и headers для исходящего HTTP
* После смены сети URLTest выполняет повторную проверку
* Исправлен стек TUN `system` для iOS
* Исправлен монитор сети для Android/iOS
* Обновлены протоколы VLESS и XUDP
* Реализована поддержка splice в системах сбора статистики трафика, таких как Clash API
* Значительно снижено потребление памяти неактивными соединениями
* Улучшено кэширование DNS
* Добавлен [параметр](/configuration/dns#independent_cache) `independent_cache` для DNS
* Переработан клиент Shadowsocks
* Добавлена поддержка мультиплексирования для исходящего VLESS
* Правила брандмауэра Windows, необходимые для работы системного стека TUN, теперь добавляются автоматически
* Исправлена поддержка TLS 1.2 для клиента ShadowTLS
* Добавлен [параметр](/configuration/experimental/cache-file/#cache_id) `cache_id` для файла кэша Clash
* Исправлен DNS-транспорт `local` для Android

*1*:

Дополнительную информацию см. в [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Добавлены новый протокол мультиплексирования `h2mux` и параметр мультиплексирования `padding`, см. [Мультиплексирование](/configuration/shared/multiplex/).

#### 1.3-rc2

* Исправлен DNS-транспорт `local` для Android
* Исправлены ошибки и обновлены зависимости

#### 1.3-rc1

* Исправлены ошибки и обновлены зависимости

#### 1.3-beta14

* Исправления и улучшения

#### 1.3-beta13

* Исправлено разрешение доменов FakeIP  **1**
* Маршрутизация L3 признана устаревшей
* Исправлены ошибки и обновлены зависимости

**1**:

Если адрес назначения соединения получен из FakeIP, правила DNS с типом сервера FakeIP будут пропущены.

#### 1.3-beta12

* Правила брандмауэра Windows, необходимые для работы системного стека TUN, теперь добавляются автоматически
* Исправлена поддержка TLS 1.2 для клиента ShadowTLS
* Добавлен [параметр](/configuration/experimental/cache-file/#cache_id) `cache_id` для файла кэша Clash
* Исправления и улучшения

#### 1.3-beta11

* Исправлены ошибки и обновлены зависимости

#### 1.3-beta10

* Улучшено прямое копирование **1**
* Улучшено кэширование DNS
* Добавлен [параметр](/configuration/dns#independent_cache) `independent_cache` для DNS
* Переработан клиент Shadowsocks **2**
* Добавлена поддержка мультиплексирования для исходящего VLESS
* Включён TCP keepalive для TCP-соединений WireGuard gVisor
* Исправления и улучшения

**1**:

* Реализована поддержка splice в системах сбора статистики трафика, таких как Clash API
* Значительно снижено потребление памяти неактивными соединениями

**2**:

Повышена производительность и снижено потребление памяти.

#### 1.3-beta9

* Улучшено мультиплексирование **1**
* Исправления и улучшения

*1*:

Добавлены новый протокол мультиплексирования `h2mux` и параметр мультиплексирования `padding`, см. [Мультиплексирование](/configuration/shared/multiplex/).

#### 1.2.6

* Исправлены ошибки и обновлены зависимости

#### 1.3-beta8

* Исправлен стек TUN `system` для iOS
* Исправлен монитор сети для Android/iOS
* Обновлены протоколы VLESS и XUDP **1**
* Исправления и улучшения

*1*:

Если в VLESS выбран режим vision, это обновление нарушает обратную совместимость XUDP.

#### 1.3-beta7

* Добавлены параметры `path` и `headers` для исходящего HTTP
* Добавлена поддержка нескольких пользователей для входящего Shadowsocks legacy AEAD
* Исправления и улучшения

#### 1.2.4

* Исправления и улучшения

#### 1.3-beta6

* Исправлено переподключение WireGuard
* После смены сети URLTest выполняет повторную проверку
* Исправлены ошибки и обновлены зависимости

#### 1.3-beta5

* В Clash API добавлена совместимость с API Clash.Meta
* Если указанный каталог `external_ui` для Clash пуст, по умолчанию загружается Yacd-meta
* Добавлены параметры path и headers для исходящего HTTP
* Исправления и улучшения

#### 1.3-beta4

* Исправлены ошибки

#### 1.3-beta2

* Если указанный каталог `external_ui` для Clash пуст, загружается clash-dashboard
* Исправлены ошибки и обновлены зависимости

#### 1.3-beta1

* Добавлена поддержка [обратного сопоставления DNS](/configuration/dns#reverse_mapping)
* Добавлена поддержка [маршрутизации L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Добавлено действие правила DNS `rewrite_ttl`
* Добавлена поддержка [FakeIP](/configuration/dns/fakeip/) **2**
* Добавлен параметр Clash API `store_fakeip`
* Добавлена поддержка нескольких пиров для исходящего [WireGuard](/configuration/outbound/wireguard#peers)
* Добавлено обнаружение петель (loopback)

*1*:

Сейчас с её помощью можно [направлять соединения напрямую в WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) или блокировать их на уровне IP.

*2*:

Дополнительную информацию см. в [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Представляем наше [новое клиентское приложение для Android](/clients/android/)
* Улучшено преобразование адресов назначения для UDP-пакетов, адресованных доменам
* Обновлён протокол Reality
* Исправлен расчёт TTL для ответа DNS
* Исправлена совместимость HTTP-транспорта V2Ray
* Исправлены ошибки и обновлены зависимости

#### 1.2.2

* В правилах DNS теперь можно указать `any` в качестве исходящего **1**
* Исправлены ошибки и обновлены зависимости

*1*:

Теперь запросы адресов серверов можно сопоставлять по значению `any` в правиле для исходящих. Перечислять все домены серверов в правиле `domain` больше не нужно.

#### 1.2.1

* В запросы HTTP-транспорта V2Ray теперь корректно подставляется имя хоста по умолчанию
* В macOS при запуске и остановке TUN очищается кэш DNS
* Исправлена совместимость перехвата DNS в TUN с systemd-resolved

### 1.2.0

* Исправлены ошибки и обновлены зависимости

Основные изменения с версии 1.1

* Представляем наше [новое клиентское приложение для iOS](/clients/apple/)
* Представляем [протокол UDP over TCP версии 2](/configuration/shared/udp-over-tcp/)
* Добавлены [параметры платформы](/configuration/inbound/tun#platform) для входящего TUN
* Добавлен [протокол ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Добавлена поддержка [сервера VLESS](/configuration/inbound/vless/) и [vision](/configuration/outbound/vless#flow)
* Добавлена поддержка [Reality TLS](/configuration/shared/tls/)
* Добавлена [служба NTP](/configuration/ntp/)
* Добавлена поддержка [DHCP DNS-сервера](/configuration/dns/server/)
* В SSH добавлена поддержка [проверки ключа хоста](/configuration/outbound/ssh/)
* Добавлен элемент правила DNS [query_type](/configuration/dns/rule/)
* Для транспорта V2Ray добавлена поддержка резервного подключения
* Добавлена поддержка пользовательского TLS-сервера для HTTP-транспортов V2Ray
* Добавлена поддержка проверки работоспособности HTTP-транспортов V2Ray
* Добавлена поддержка нескольких конфигураций

#### 1.2-rc1

* Исправлены ошибки и обновлены зависимости

#### 1.2-beta10

* Добавлена поддержка нескольких конфигураций **1**
* Исправлены ошибки и обновлены зависимости

*1*:

Теперь можно передавать параметр `--config` или `-c` несколько раз или использовать новый параметр `--config-directory` или `-C` для загрузки всех файлов конфигурации в каталоге.

Загруженные файлы конфигурации сортируются по имени. Если нужно управлять порядком объединения, добавьте числовой префикс к имени файла.

#### 1.1.7

* Улучшена стабильность сервера VMess
* Исправлено некорректное определение интерфейса по умолчанию параметром `auto_detect_interface` в Windows
* Исправлены ошибки и обновлены зависимости

#### 1.2-beta9

* Представляем [протокол UDP over TCP версии 2](/configuration/shared/udp-over-tcp/)
* Добавлена поддержка проверки работоспособности HTTP-транспортов V2Ray
* Удалено ограничение длины short_id для конфигурации Reality TLS
* Исправлены ошибки и обновлены зависимости

#### 1.2-beta8

* Обновлены библиотеки Reality и uTLS
* Исправлено некорректное определение интерфейса по умолчанию параметром `auto_detect_interface` в Windows

#### 1.2-beta7

* Исправлена проблема совместимости между подпротоколом vision в VLESS и клиентом Xray-core
* Улучшена стабильность сервера VMess

#### 1.2-beta6

* Представляем наше [новое клиентское приложение для iOS](/clients/apple/)
* Добавлены [параметры платформы](/configuration/inbound/tun#platform) для входящего TUN
* Добавлена поддержка пользовательского TLS-сервера для HTTP-транспортов V2Ray
* Добавлены команды generate
* XUDP включён по умолчанию в VLESS
* Обновлён сервер Reality
* Обновлён протокол vision
* Исправлена [настройка flow для пользователей на сервере VLESS](/configuration/inbound/vless#usersflow)
* Исправления ошибок
* Обновлены зависимости

#### 1.2-beta5

* Добавлена поддержка [сервера VLESS](/configuration/inbound/vless/) и [vision](/configuration/outbound/vless#flow)
* Добавлена поддержка [Reality TLS](/configuration/shared/tls/)
* Исправлено сопоставление частных адресов

#### 1.1.6

* Улучшен запрос VMess
* Исправлено перенаправление IPv6 в Linux
* Исправлено сопоставление частных адресов в GeoIP
* Исправлен разбор UDP-сообщений Hysteria
* Исправлен ответ на запрос CONNECT в SOCKS
* Отключена защита заголовка VMess при включённом транспорте
* Обновлены номер версии QUIC v2 и начальная соль

#### 1.2-beta4

* Добавлена [служба NTP](/configuration/ntp/)
* Добавлена поддержка нескольких имён серверов и нескольких пользователей для ShadowTLS
* Добавлена поддержка строгого режима для ShadowTLS v3
* Добавлена поддержка uTLS для ShadowTLS v3

#### 1.2-beta3

* Обновлены номер версии QUIC v2 и начальная соль
* Исправлена реализация ShadowTLS v3

#### 1.2-beta2

* Добавлен [протокол ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Для транспорта V2Ray добавлена поддержка резервного подключения
* Исправлен разбор UDP-сообщений Hysteria
* Исправлен ответ на запрос CONNECT в SOCKS
* Отключена защита заголовка VMess при включённом транспорте

#### 1.2-beta1

* Добавлена поддержка [DHCP DNS-сервера](/configuration/dns/server/)
* В SSH добавлена поддержка [проверки ключа хоста](/configuration/outbound/ssh/)
* Добавлен элемент правила DNS [query_type](/configuration/dns/rule/)
* В API V2Ray добавлена [статистика пользователей](/configuration/experimental/v2ray-api/#statsusers)
* Добавлен новый API DNS-запросов Clash
* Улучшен запрос VMess
* Исправлено перенаправление IPv6 в Linux
* Исправлено сопоставление частных адресов в GeoIP

#### 1.1.5

* Добавлена поддержка Go 1.20
* Исправлено значение DF по умолчанию для входящего
* Исправлена маршрутизация по auth_user для входящего Naive
* Исправлен заголовок gRPC lite
* При сопоставлении доменов в правилах маршрутизации регистр больше не учитывается

#### 1.1.4

* Исправлен журнал DNS
* Исправлена запись в соединение h2 после закрытия
* Исправлено создание DNS-транспорта UDP при указании IPv6-адреса без порта

#### 1.1.2

* Исправлена аутентификация HTTP-прокси
* Исправлено получение пользователя из потокового пакетного соединения
* Исправлен TTL в ответе DNS
* Исправлено переопределение пакетного соединения
* Список исключений системного прокси больше не перезаписывается
* Улучшен журнал DNS

#### 1.1.1

* Исправлена конфигурация ACME
* Исправлено пакетное соединение VMess
* В quic-go подавлено сообщение об ошибке установки флага DF

#### 1.1

* Исправлено закрытие кэша Clash

Основные изменения с версии 1.0

* Добавлена поддержка совместной работы с VpnService в Android
* Добавлена поддержка TUN для исходящего WireGuard
* Добавлен системный стек TUN
* Добавлен фильтр комментариев для конфигурации
* Добавлен параметр, позволяющий сделать заголовок Proxy Protocol необязательным
* Добавлена поддержка режимов Clash и их сохранения
* В настройки исходящего TLS добавлена поддержка ECH и uTLS
* Добавлены встроенные simple-obfs и v2ray-plugin
* Добавлен исходящий ShadowsocksR
* Добавлены исходящий VLESS и XUDP
* Hysteria больше не ожидает ответа на рукопожатие TCP
* Добавлена поддержка V2Ray mux для всех входящих
* Добавлена поддержка XUDP для VMess
* Улучшена запись данных в WebSocket
* Улучшена отправка ответов в TProxy
* Устранена утечка DNS-запросов, вызванная стандартным механизмом разрешения имён Windows при наличии нескольких сетевых интерфейсов
* Добавлен параметр прослушивания sniff_timeout
* Добавлена поддержка пользовательских маршрутов для TUN
* Добавлен параметр для настройки значений зарезервированных байтов WireGuard
* Параметр bind_address разделён на отдельные параметры для IPv4 и IPv6
* Добавлена поддержка ShadowTLS v1 и v2

#### 1.1-rc1

* Исправлена конфигурация TLS для сервера h2
* Исправлен сбой при вводе некорректного метода в многопользовательском входящем Shadowsocks
* Исправлено прослушивание UDP
* Исправлена проверка некорректного пакета на macOS

#### 1.1-beta18

* Усилена защита от активного зондирования для сервера ShadowTLS **1**

**1**:

Параметр `fallback_after` был удалён.

#### 1.1-beta17

* Исправлен сервер ShadowTLS **1**

*1*:

Добавлен параметр [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Добавлена поддержка нового механизма ограничения времени ожидания в x/h2
* Исправлено копирование данных через канал
* Исправлена расшифровка пакетов xplus
* Исправлено сопоставление имени процесса в macOS Ventura
* Исправлен keepalive в smux
* Исправлен буфер запросов VMess
* Исправлен транспорт h2c
* Исправлен GeoIP для Tor
* Исправлено UDP-соединение для клиента mux
* Исправлена стратегия DNS-транспорта по умолчанию

#### 1.1-beta16

* Улучшен сервер ShadowTLS
* Исправлена стратегия DNS-транспорта по умолчанию
* Версия uTLS обновлена до v1.2.0

#### 1.1-beta15

* Добавлена поддержка нового механизма ограничения времени ожидания в x/h2
* Исправлено UDP-соединение для клиента mux
* Исправлен буфер DNS
* Исправлены повторные DNS-запросы через QUIC
* Исправлено создание конфигурации TLS
* Исправлен ALPN для WebSocket
* Исправлен GeoIP для Tor

#### 1.1-beta14

* Добавлена поддержка нескольких пользователей для входящего Hysteria **1**
* Добавлена поддержка пользовательского TLS-клиента для стандартного gRPC
* Исправлен keepalive в smux
* Исправлен буфер запросов VMess
* Исправлено поведение локального DNS-сервера по умолчанию
* Исправлен транспорт h2c

*1*:

Поля `auth` и `auth_str` заменены полем `users`.

#### 1.1-beta13

* Для исходящего WireGuard добавлена возможность задать число обработчиков
* Параметр bind_address разделён на отдельные параметры для IPv4 и IPv6
* Управление WFP перенесено в режим строгой маршрутизации
* Устранено аварийное завершение при закрытии исходящего WireGuard
* Исправлено сопоставление имени процесса в macOS Ventura
* Исправлена миграция соединений QUIC (автор исправления — @HyNetwork)
* Исправлена обработка SNI клиента QUIC (автор исправления — @HyNetwork)

#### 1.1-beta12

* Исправлена конфигурация uTLS
* Версия quic-go обновлена до v0.30.0
* Версия cloudflare-tls обновлена до go1.18.7

#### 1.1-beta11

* Добавлен параметр для настройки значений зарезервированных байтов WireGuard
* Исправлен ShadowTLS v2
* Исправлен DNS-транспорт h3
* Исправлено копирование данных через канал
* Исправлена расшифровка пакетов xplus
* Исправлен API V2Ray
* Подавлено сообщение об ошибке при отсутствии сети
* Улучшен локальный DNS-транспорт

#### 1.1-beta10

* Добавлен параметр прослушивания [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Добавлена поддержка [пользовательских маршрутов](/configuration/inbound/tun#inet4_route_address) для TUN **1**
* Исправлен монитор интерфейсов
* Исправлен расчёт запаса места в начале буфера WebSocket
* Исправлено рукопожатие uTLS
* Исправлен исходящий SSH
* Исправлено распознавание фрагментированного сообщения ClientHello в QUIC
* Исправлен флаг DF для Hysteria
* Исправлено переполнение в Naive
* Адрес назначения теперь проверяется до подключения по UDP
* Версия uTLS обновлена до v1.1.5
* Версия tfo-go обновлена до v2.0.2
* Версия fsnotify обновлена до v1.6.0
* Версия grpc обновлена до v1.50.1

*1*:

Параметр `strict_route` на Windows удалён.

#### 1.0.6

* Исправлен исходящий SSH
* Исправлено распознавание фрагментированного сообщения ClientHello в QUIC
* Исправлено переполнение в Naive
* Адрес назначения теперь проверяется до подключения по UDP

#### 1.1-beta9

* Исправлена маршрутизация в Windows **1**
* Добавлен [API статистики V2Ray](/configuration/experimental/v2ray-api/)
* Добавлена поддержка ShadowTLS v2 **2**
* Исправления и улучшения

**1**:

* Устранена утечка DNS-запросов, вызванная [стандартным механизмом разрешения имён Windows при наличии нескольких сетевых интерфейсов](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* При запуске и остановке очищается кэш DNS в Windows

**2**:

См. [входящий ShadowTLS](/configuration/inbound/shadowtls#version) и [исходящий ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Исправлены утечки при закрытии
* Улучшена запись данных в WebSocket
* Улучшена отправка ответов в TProxy
* Доработана обработка 4in6
* Исправлены плагины Shadowsocks
* Исправлено отсутствие адреса источника в транспортном соединении
* Исправлено установление исходящего соединения SOCKS5 по полному доменному имени
* Исправлено чтение адреса источника из grpc-go

#### 1.0.5

* Исправлено отсутствие адреса источника в транспортном соединении
* Исправлено установление исходящего соединения SOCKS5 по полному доменному имени
* Исправлено чтение адреса источника из grpc-go

#### 1.1-beta7

* Добавлена поддержка V2Ray mux и XUDP для входящего VMess
* Добавлена поддержка XUDP для исходящего VMess
* Отключён флаг DF для исходящего direct по умолчанию
* Исправлены ошибки в 1.1-beta6

#### 1.1-beta6

* Добавлен [исходящий URLTest](/configuration/outbound/urltest/)
* Исправлены ошибки в 1.1-beta5

#### 1.1-beta5

* Команда version теперь выводит теги сборки
* Стартовая страница Clash теперь перенаправляет на внешний веб-интерфейс
* Реализация ShadowsocksR перенесена в Clash
* Использование gVisor стало необязательным **1**
* Выполнен переход на miekg/dns
* Переработано управление привязкой сокетов
* Исправлена сборка на go1.18
* Исправлен store-selected в Clash
* Исправлено закрытие соединения gRPC
* Исправлена логика сопоставления правил по порту
* Исправлен тип прокси в Clash API

*1*:

Тег сборки `no_gvisor` заменён на `with_gvisor`.

Стек TUN по умолчанию изменён на system.

#### 1.0.4

* Исправлено закрытие соединения gRPC
* Исправлена логика сопоставления правил по порту
* Исправлен тип прокси в Clash API

#### 1.1-beta4

* Добавлены встроенные [плагины Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs и v2ray-plugin
* Добавлен [исходящий ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Добавлены [исходящий VLESS и XUDP](/configuration/outbound/vless/)
* Hysteria больше не ожидает ответа на рукопожатие TCP
* Исправлен клиент SOCKS4
* Исправлен входящий Hysteria
* Исправлена одновременная запись из нескольких потоков

#### 1.0.3

* Исправлен клиент SOCKS4
* Исправлен входящий Hysteria
* Исправлена одновременная запись из нескольких потоков

#### 1.1-beta3

* Исправлено использование пользовательского TLS-клиента в клиенте HTTP/2
* Исправлены ошибки в 1.1-beta2

#### 1.1-beta2

* Добавлена поддержка режимов Clash и их сохранения **1**
* В настройки исходящего TLS добавлена поддержка ECH и uTLS **2**
* Исправлен запрос SOCKS4
* Исправлена обработка пустого результата DNS

*1*:

Теперь поддерживаются переключение режимов через Clash API и параметр `store-selected`. См. раздел [Экспериментальные функции](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) — расширение TLS, позволяющее клиенту шифровать первую часть сообщения ClientHello. См. [TLS#ECH](/configuration/shared/tls/#поля-ech-ech-fields).

uTLS — ответвление библиотеки crypto/tls, которое помогает защититься от распознавания по отпечатку ClientHello. См. [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Исправлен запрос SOCKS4
* Исправлена обработка пустого результата DNS

#### 1.1-beta1

* Добавлена поддержка совместной работы с VpnService в Android **1**
* Добавлена поддержка TUN для исходящего WireGuard **2**
* Добавлен системный стек TUN **3**
* Добавлен фильтр комментариев для конфигурации **4**
* Добавлен параметр, позволяющий сделать заголовок Proxy Protocol необязательным
* Добавлена поддержка одностороннего закрытия соединений в smux
* Флаг UDP DF устанавливается по умолчанию **5**
* Значение MTU по умолчанию для TUN установлено на 9000
* Версия gVisor обновлена до 20220905.0

*1*:

В предыдущих версиях при включённом TUN не работал VPN в Android.

Теперь поддерживается использование TUN поверх VPN и VPN поверх TUN, см. [Входящий TUN](/configuration/inbound/tun#auto_route).

*2*:

В предыдущих версиях исходящий WireGuard использовал менее производительный виртуальный интерфейс gVisor.

Благодаря автоматическому использованию системного интерфейса производительность теперь на уровне wireguard-go.

*3*:

Не зависит от gVisor и в некоторых случаях обеспечивает более высокую производительность.

Однако его совместимость ниже, и в некоторых средах он может быть недоступен.

*4*:

Теперь поддерживаются файлы конфигурации JSON с комментариями.

*5*:

Фрагментация UDP теперь заблокирована по умолчанию.

В shadowsocks-libev, shadowsocks-rust и quic-go сегментация также по умолчанию отключена.

См. [Поля подключения](/configuration/shared/dial#udp_fragment) и [Поля прослушивания](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Исправлено сопоставление адресов 4in6 в ip_cidr
* Исправлен формат уровня журналирования в Clash API
* Исправлена ошибка с неизвестным типом прокси в Clash API

#### 1.0

* Исправлено переподключение WireGuard
* Исправлен входящий Naive
* Исправлено сообщение об ошибке формата JSON
* Исправлена обработка сигнала завершения VMess
* Исправлена ошибка потока Hysteria
* Исправлено закрытие прослушивающего сокета при сбое proxyproto

#### 1.0-rc1

* Исправлена запись метки времени в журнал
* Исправлена запись данных нулевой длины
* Исправлено параллельное подключение в исходящем direct
* Исправлена отправка UDP-пакетов через Trojan
* Исправлена маршрутизация DNS
* Добавлена поддержка атрибутов для geosite
* Обновлена документация по [полям подключения](/configuration/shared/dial/)

#### 1.0-beta3

* Добавлена поддержка [цепочки входящих](/configuration/shared/listen#detour)
* Добавлен элемент правила process_path
* Добавлена поддержка перенаправления на macOS
* Для ShadowTLS добавлены [входящий](/configuration/inbound/shadowtls/), [исходящий](/configuration/outbound/shadowtls/) и [примеры](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Исправлен поиск пакетов в Android для пользователей, отличных от владельца устройства
* Исправлено условие типа socksaddr
* Исправлено определение состояния сеанса smux
* Переработана документация входящих и исходящих
* Незначительные исправления

#### 1.0-beta2

* Добавлен параметр strict_route для [входящего TUN](/configuration/inbound/tun#strict_route)
* Добавлена поддержка packetaddr для [исходящего VMess](/configuration/outbound/vmess/#packet_encoding)
* Добавлена более производительная альтернативная реализация gRPC
* Добавлен [Docker-образ](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Исправлено переопределение адреса назначения при анализе протокола

#### 1.0-beta1

* Первый выпуск

##### 2022/08/26

* Исправлена маршрутизация IPv6 на Linux
* Исправлено чтение DNS-сообщения

##### 2022/08/25

* VMess использует zero вместо auto при включённом TLS
* В Trojan добавлена поддержка резервного подключения по ALPN
* Улучшено правило ip_cidr
* Исправлено форматирование bind_address
* Исправлена обработка сжатых ответов в HTTP-прокси
* Исправлена маршрутизация соединений

##### 2022/08/24

* Исправлено дополнение данных в Naive
* Исправлен путь поиска Unix
* Исправлено закрытие недуплексных соединений
* Добавлена поддержка ACME EAB
* Исправлены преждевременное закрытие в Windows и перехват ошибок
* Документация впервые переведена на упрощённый китайский язык (zh-CN)

##### 2022/08/23

* Добавлена поддержка [транспорта V2Ray](/configuration/shared/v2ray-transport/) для VMess и Trojan
* Разрешены обычные HTTP-запросы во входящем Naive (теперь можно использовать с nginx)
* Добавлена поддержка Proxy Protocol
* После запуска освобождается память
* Добавлен разбор заголовка X-Forward-For в HTTP-запросах
* Добавлена обработка сигнала SIGHUP

##### 2022/08/22

* Добавлена настройка стратегии для каждого [DNS-сервера](/configuration/dns/server/)
* В параметры исходящих добавлен адрес привязки

##### 2022/08/21

* Добавлен [исходящий Tor](/configuration/outbound/tor/)
* Добавлен [исходящий SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Добавлена попытка извлечь IP-адрес из поля FQDN в socksaddr
* Исправлено чтение пакетов в Android 12
* Исправлена маршрутизация на некоторых устройствах Android
* Улучшен поиск процессов в Linux
* Исправлена запись запроса аутентификации SOCKS5 по имени пользователя и паролю
* Соединения с частным адресом назначения больше не привязываются к интерфейсу
* Добавлена поддержка [резервного подключения в Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Добавлены [входящий](/configuration/inbound/hysteria/) и [исходящий](/configuration/outbound/hysteria/) Hysteria
* Добавлена поддержка [выпуска сертификатов TLS через ACME](/configuration/shared/tls/)
* Разрешено чтение конфигурации из stdin (-c stdin)
* Версия gVisor обновлена до 20220815.0

##### 2022/08/18

* Исправлен поиск процессов при использовании стека lwIP
* Исправлен сбой на сервере Shadowsocks
* Исправлен сбой TUN на Darwin
* Исправлена запись журнала в файл

##### 2022/08/17

* Улучшены асинхронные DNS-транспорты

##### 2022/08/16

* В правила маршрутизации и DNS добавлен элемент ip_version
* Добавлен исходящий [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* В маршрутизацию [TUN](/configuration/inbound/tun/) добавлена поддержка правил по UID, пользователю Android и имени пакета.

##### 2022/08/13

* Исправлена одновременная запись данных DNS

##### 2022/08/12

* Улучшения производительности
* Добавлен параметр UoT для исходящего [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Добавлены параметр UoT для исходящего [Shadowsocks](/configuration/outbound/shadowsocks/) и поддержка UoT для всех входящих

##### 2022/08/10

* Добавлен полнофункциональный входящий [Naive](/configuration/inbound/naive/)
* Исправлен параметр DNS-сервера по умолчанию [#9] (автор исправления — iKirby)

##### 2022/08/09

До этой даты список изменений не велся.

[#9]: https://github.com/SagerNet/sing-box/pull/9
