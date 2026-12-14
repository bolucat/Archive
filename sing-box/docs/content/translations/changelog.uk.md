---
title: Список змін
---

#### 1.15.0-beta.1

* Додано підтримку клієнта та сервера IKEv2 **1**
* Покращено сумісність клієнта MASQUE **2**
* Виправлення та покращення

**1**:

Нові кінцеві точки [Клієнт IKEv2](/configuration/endpoint/ikev2-client/) та [Сервер IKEv2](/configuration/endpoint/ikev2-server/) забезпечують підтримку IKEv2/IPsec VPN. Новий [DNS-сервер IKEv2](/configuration/dns/server/ikev2/) використовує параметри DNS, надані VPN-сервером.

**2**:

[Клієнт MASQUE](/configuration/endpoint/masque-client/) тепер підтримує статичні адреси тунелю та нові параметри протоколу для сумісності з більшою кількістю серверів.

#### 1.15.0-alpha.18

* Додано підтримку повторної автентифікації для кінцевої точки Tailscale **1**
* Виправлення та покращення

**1**:

Тепер за допомогою графічних клієнтів, Dashboard або команди `sing-box api tailscale reauthenticate` можна повторно автентифікувати кінцеву точку [Tailscale](/configuration/endpoint/tailscale/), не виходячи з облікового запису.

#### 1.14.9

* У збірках для iOS і tvOS з App Store заборонено `tun.loopback_address`
* Виправлення та покращення

#### 1.15.0-alpha.17

* Оновлено tailscale до v1.106.3
* Виправлення та покращення

#### 1.14.8

* Виправлення та покращення

#### 1.15.0-alpha.16

* Виправлення та покращення

#### 1.14.7

* Виправлення та покращення

#### 1.15.0-alpha.15

* Виправлення та покращення

#### 1.14.6

* Виправлення та покращення

#### 1.15.0-alpha.14

* Припинено підтримку go1.25 **1**
* Виправлено конфлікт пакета настільного клієнта Linux із пакетом CLI **2**
* Оновлено quic-go до v0.66.0
* Оновлено tailscale до v1.106.1
* Виправлення та покращення

**1**:

Через труднощі з підтримкою для компіляції sing-box 1.15.0 потрібен щонайменше Go 1.26.11.

**2**:

Пакет [настільного клієнта](/clients/desktop/) для Linux (`SFL`) було перейменовано з `sing-box` на `sfl`, і він більше не встановлює `/usr/bin/sing-box`. Наявним користувачам SFL потрібно один раз видалити старий пакет `sing-box` перед встановленням нового пакета (дані демона в `/var/lib/sing-box-daemon` зберігаються).

#### 1.14.5

* Оновлено NaiveProxy до 154.0.8037.49-2
* Виправлено конфлікт пакета настільного клієнта Linux із пакетом CLI **1**
* Виправлення та покращення

**1**:

Пакет [настільного клієнта](/clients/desktop/) для Linux (`SFL`) було перейменовано з `sing-box` на `sfl`, і він більше не встановлює `/usr/bin/sing-box`. Наявним користувачам SFL потрібно один раз видалити старий пакет `sing-box` перед встановленням нового пакета (дані демона в `/var/lib/sing-box-daemon` зберігаються).

#### 1.15.0-alpha.13

* Виправлення та покращення

#### 1.14.4

* Виправлення та покращення

#### 1.15.0-alpha.12

* Виправлення та покращення

#### 1.15.0-alpha.11

* Виправлення та покращення

#### 1.14.3

* Виправлення та покращення

#### 1.15.0-alpha.10

* Виправлення та покращення

#### 1.15.0-alpha.9

* Оновлено NaiveProxy до 154.0.8037.49-2
* Виправлення та покращення

#### 1.15.0-alpha.8

* Додано елементи правил `dns_server_address` та `dns_search_domain` **1**
* Виправлення та покращення

**1**:

Ці елементи зіставляють адреси серверів і домени пошуку, які DNS-сервери отримують від системи, DHCP або VPN.

Див. [Правило маршрутизації](/configuration/route/rule/#dns_server_address) та [Правило DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Виправлення та покращення

#### 1.15.0-alpha.7

* Додано підтримку клієнта та сервера MASQUE **1**
* Додано підтримку HTTP/2, HTTP/3 та UDP для HTTP-проксі **2**
* Додано закріплення повного сертифіката для TLS **3**
* Виправлення та покращення

**1**:

Нові кінцеві точки [Клієнт MASQUE](/configuration/endpoint/masque-client/) та [Сервер MASQUE](/configuration/endpoint/masque-server/) забезпечують проксіювання IP через HTTP (CONNECT-IP) із підтримкою HTTP/1.1, HTTP/2 та HTTP/3, призначення адрес і оголошення маршрутів. Вони можуть використовувати внутрішній мережевий стек або системний інтерфейс TUN.

**2**:

Реалізацію HTTP-проксі переписано. Вхідні та вихідні обробники HTTP тепер підтримують HTTP/2, HTTP/3 та проксіювання UDP через CONNECT-UDP.

Вихідні обробники HTTP тепер за замовчуванням використовують HTTP/2 з автоматичним переходом на HTTP/1.1. У конфігураціях із `path` або заголовком `Host` і надалі використовується HTTP/1.1. HTTP/3 можна ввімкнути за допомогою параметра `version`.

Термін «MASQUE VPN» зазвичай означає CONNECT-IP. Поєднання CONNECT і CONNECT-UDP розширює можливості HTTP-проксі. В IETF протоколи CONNECT-UDP і CONNECT-IP мають спільну назву [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Традиційний метод CONNECT для проксіювання TCP сам по собі не належить до протоколів MASQUE.

Див. [Вхідний обробник HTTP](/configuration/inbound/http/) та [Вихідний обробник HTTP](/configuration/outbound/http/).

**3**:

Нові параметри TLS `certificate_sha256` та `client_certificate_sha256` закріплюють геш SHA-256 усього сертифіката, доповнюючи наявні параметри закріплення відкритого ключа.

Див. [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Виправлення та покращення

#### 1.15.0-alpha.5

* Додано підтримку Tailcat **1**
* Виправлення та покращення

**1**:

[Tailcat](https://github.com/tailscale/tailcat) — це площина даних Tailscale без площини керування. Вона складається з тунелів WireGuard типу «точка — точка», які встановлюються через DERP і підтримують проходження NAT.

Див. [Вхідний обробник Tailcat](/configuration/inbound/tailcat/) та [Вихідний обробник Tailcat](/configuration/outbound/tailcat/).

Служба DERP може перевіряти клієнтів Tailcat за допомогою нових параметрів `verify_client_inbound` та `verify_client_key`, див. [Служба DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Виправлення та покращення

#### 1.14.1

* Виправлення та покращення

#### 1.15.0-alpha.3

* Суттєво покращено продуктивність TUN завдяки новому стеку TCP/IP **1**
* Виправлення та покращення

**1**:

Починаючи з версії 1.15.0, sing-tun використовує власний стек TCP/IP. Порівняно з усіма попередніми реалізаціями значно зросли пікова продуктивність і енергоефективність та зменшилося використання памʼяті. Щоб перейти на новий стек, видаліть параметр `stack`.

Параметр `stack` застарів і буде видалений у sing-box 1.17.0. Див. [Міграція](/migration/#міграція-стека-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Реалізовано повнофункціональний `auto_redirect` для Android **1**
* Додано параметр кінцевої точки `on_demand` **2**
* Додано буферизацію запису до файлу кешу **3**
* Виправлення та покращення

**1**:

`auto_redirect` тепер повністю підтримується на Android через root-службу графічного клієнта або root-оболонку.

Див. [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Дає змогу відʼєднувати кінцеву точку за потреби.

Див. [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Клієнт OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) та [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Див. [Файл кешу](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Основні зміни з версії 1.13

* Клієнти для iOS та tvOS повернулися в [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Додано підтримку клієнта та сервера OpenVPN **2**
* Додано підтримку клієнта OpenConnect **3**
* Додано підтримку протоколу Snell **4**
* Додано підтримку пересилання трафіку на рівні L3 та вихідний обробник bridge **5**
* Додано підтримку мережевих просторів імен **6**
* Представлено службу API sing-box, Dashboard і віддалене керування **7**
* Додано команду `api` **8**
* Додано служби USB/IP **9**
* Додано службу Hysteria Realm та підтримку проходження NAT для Hysteria2 **10**
* Для Hysteria2 додано імітацію відбитка QUIC у Chrome, профіль BBR, випадковий вибір інтервалу зміни портів та обфускацію gecko **11**
* Додано дію правила DNS `evaluate`, поля зіставлення відповіді та паралельне оцінювання відповідей DNS **12**
* `ip_version` та `query_type` тепер також діють для внутрішніх DNS-запитів **13**
* Уточнено раніше невизначену логіку зіставлення наборів правил **14**
* Додано оптимістичний кеш DNS **15**
* Додано параметри тайм-ауту DNS-запитів **16**
* Додано DNS-сервер mDNS та елемент правила DNS `preferred_by` **17**
* Додано елементи правил `source_mac_address` та `source_hostname` **18**
* Додано можливість налаштовувати режим DNS для TUN і ввімкнено перехоплення DNS-запитів інтерфейсу за замовчуванням **19**
* Додано нові параметри UDP NAT **20**
* Додано підтримку `sniff` для попереднього зіставлення **21**
* Уніфіковано HTTP-клієнт **22**
* Уніфіковано параметри HTTP/2 та QUIC **23**
* Підтримку ACME перенесено до системи постачальників сертифікатів **24**
* Додано постачальників сертифікатів Cloudflare Origin CA та Tailscale **25**
* Додано підміну TLS **26**
* Додано рушії TLS для Windows та Apple і рушій HTTP для Apple **27**
* Додано підтримку сервера Tailscale SSH та Taildrop **28**
* Додано підтримку JSON Schema **29**
* Додано підтримку кількох тегів та `initial_path` для наборів правил **30**
* Додано елемент `package_name_regex` для правил маршрутизації, правил DNS та автономних правил
* Додано елементи правил DNS `query_client_subnet` і `query_dnssec` та параметр дії правила DNS `remove_client_subnet`
* Додано можливість обирати шифри, алгоритми MAC та обміну ключами для вихідного обробника SSH
* Додано вхідний обробник cloudflared
* Додано параметри TUN `include_mac_address` та `exclude_mac_address`
* Додано параметр TLS `handshake_timeout`
* Додано параметри `listen_port` та `accept_search_domain` для Tailscale
* Під час форматування тепер зберігаються коментарі
* За домовленістю вилучено [застарілі функції](/deprecated/)
* Представлено [sing-box for Desktop](/clients/desktop/) для Windows та Linux **31**
* Додано збірку для iOS із джейлбрейком **32**
* У клієнтах для платформ Apple, Android і компʼютерів додано автодоповнення в редакторі JSON, звіт про енергоспоживання та шифрування звітів під час експорту, а також покращено механізм оновлення
* Додано канали випусків beta, testing та oldstable для пакетів Linux і Docker **33**
* Припинено підтримку go1.24 **34**
* Оновлено quic-go до v0.61.0
* Оновлено gVisor до 20260727.0
* Оновлено Tailscale до v1.102.1
* Оновлено uTLS до v1.8.7
* Оновлено NaiveProxy до v150.0.7871.63-2

**1**:

Клієнти для платформ Apple перенесено до нового облікового запису розробника Apple. Клієнти для iOS та tvOS знову доступні в App Store під назвою sing-box MT. Користувачам попередньої версії з App Store (sing-box VT) потрібно встановити нову програму.

Через обмеження прав доступу (entitlements) SFM більше не поширюється через App Store для macOS. Використовуйте [автономну версію](/clients/apple/#завантаження-автономна-версія-для-macos-download-macos-standalone-version). Профілі й налаштування з попередньої програми автоматично не переносяться. Див. [Міграція](/migration/#міграція-даних-автономного-клієнта-macos-migrate-the-macos-standalone-client-data).

**2**:

Нові кінцеві точки [Клієнт OpenVPN](/configuration/endpoint/openvpn-client/) та [Сервер OpenVPN](/configuration/endpoint/openvpn-server/) сумісні зі стандартними клієнтами та серверами OpenVPN, включно з режимом статичного ключа, застарілими шифрами та дайджестами, OpenVPN-сумісною перевіркою сертифікатів, а також параметрами адресації тунелю, обчислення MSS, вікон захисту від повторного відтворення, таймерів і повторного узгодження TLS. Новий [DNS-сервер OpenVPN](/configuration/dns/server/openvpn/) використовує параметри DNS, передані серверами OpenVPN. Інтерактивна автентифікація клієнта доступна через графічні клієнти sing-box та [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Нова кінцева точка [Клієнт OpenConnect](/configuration/endpoint/openconnect/) підтримує VPN-сервери Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure та Juniper Network Connect, включно з SSO (єдиний вхід) для AnyConnect, наявними сеансами автентифікації, автентифікацією OIDC Bearer, стисненням AnyConnect і перевіркою хоста Fortinet через [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Новий [DNS-сервер OpenConnect](/configuration/dns/server/openconnect/) використовує передані сервером роздільні DNS-резолвери (split-DNS). Інтерактивна автентифікація доступна через графічні клієнти sing-box та [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

У Surge вважають, що закритий вихідний код і обмежене поширення можуть зробити [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) непомітним, але у 2026 році це вже неможливо. Snell досі має переваги, яких бракує іншим протоколам із випадковим трафіком, зокрема мультиплексування з повною семантикою TCP та різноманітні характеристики трафіку. Тож ми вирішили не винаходити велосипед і [реалізували його мовою Go](https://github.com/SagerNet/sing-snell). Реалізація підтримує всі функції, крім QUIC-проксі версії 5, за поведінкою максимально наближена до офіційної й не поступається їй продуктивністю.

Див. [Вхідний обробник Snell](/configuration/inbound/snell/) та [Вихідний обробник Snell](/configuration/outbound/snell/).

**5**:

У sing-box 1.13.0 зʼявилася підтримка проксіювання ICMP. Тепер TCP- та UDP-трафік із вхідних обробників рівня L3 (TUN, WireGuard і Tailscale) також можна пересилати безпосередньо до кінцевих точок WireGuard і Tailscale на рівні L3 без перетворення з L3 на L4.

Новий вихідний обробник [`bridge`](/configuration/outbound/bridge/) — це аналог `direct` на рівні L3. Він пересилає трафік L3 (TCP, UDP та ICMP) із TUN або інших кінцевих точок L3 безпосередньо через мережевий інтерфейс. Для його роботи потрібні підвищені привілеї. Підтримуються Linux, macOS, Windows (через WinDivert), Android із правами root та iOS із джейлбрейком. Обробник також працює з елементом правила маршрутизації [`preferred_by`](/configuration/route/rule/#preferred_by).

Див. [Попереднє зіставлення](/configuration/shared/pre-match/).

**6**:

Новий параметр [`network_namespaces`](/configuration/network-namespace/) визначає мережеві простори імен Linux для вхідних і вихідних обробників. На ці простори можна посилатися за тегом у новому полі [`netns`](/configuration/inbound/tun/#netns) для TUN і в наявних полях `netns` у параметрах [прослуховування](/configuration/shared/listen/#netns) та [підключення](/configuration/shared/dial/#netns).

Тип [`unshare`](/configuration/network-namespace/unshare/) дає змогу створити простір імен під час запуску без прав root. Так sing-box може без прав root створити інтерфейс TUN (з підтримкою `auto_route` та `auto_redirect`) усередині простору імен, до якого можна увійти за допомогою `nsenter`.

**7**:

Нова [служба API sing-box](/configuration/service/api/) — це gRPC-сервер для моніторингу запущеного екземпляра sing-box і керування ним. Вона надає той самий інтерфейс, який локально використовують графічні клієнти. Через нього доступні стан служби, журнали, групи вихідних обробників (вибір і перевірка за URL), режим Clash, відстеження зʼєднань, перевірки якості мережі, тести STUN та операції Tailscale. Параметр [`dashboard`](/configuration/service/api/#dashboard) також дає змогу завантажувати, оновлювати й надавати доступ до [sing-box-dashboard](/configuration/service/api/#dashboard) безпосередньо через порт служби.

Графічні клієнти можуть керувати віддаленими екземплярами sing-box із запущеною службою API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) — це новий вебклієнт служби API, який має майже ті самі можливості, що й графічні клієнти. Публічний екземпляр доступний за адресою <http://sing-box-dashboard.sagernet.org> або за короткою адресою dash.sing-box.app.

**8**:

Нова команда `sing-box api` — це CLI-клієнт для [служби API](/configuration/service/api/), що надає ті самі операції, які доступні в графічних клієнтах і Dashboard.

**9**:

Нові служби [Сервер USB/IP](/configuration/service/usbip-server/) та [Клієнт USB/IP](/configuration/service/usbip-client/) експортують та імпортують USB-пристрої за протоколом [USB/IP](https://usbip.sourceforge.net/). Служби побудовано на базі [sing-usbip](https://github.com/SagerNet/sing-usbip), що додає підтримку гарячого підключення й зберігає сумісність зі стандартним USB/IP. У Linux, Windows і macOS локальні пристрої, обрані в конфігурації (`provider: default`), експортуються через CLI з підвищеними привілеями. У macOS також потрібна збірка з CGO та вимкнений захист цілісності системи (System Integrity Protection). Якщо задано `provider: dynamic`, під час роботи пристрої надають через службу API графічні клієнти або [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**10**:

Нова [служба Hysteria Realm](/configuration/service/hysteria-realm/) координує встановлення зʼєднань через NAT у Hysteria2. Сервери Hysteria2 за NAT реєструються в службі за допомогою нового поля [`realm`](/configuration/inbound/hysteria2/#realm) вхідного обробника, а клієнти підключаються до них через цю службу за допомогою нового поля [`realm`](/configuration/outbound/hysteria2/#realm) вихідного обробника. Параметр [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) обмежує зʼєднання через службу однією версією IP, а [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) підтримує перенаправлення UDP-порту на локальному шлюзі через UPnP або NAT-PMP.

**11**:

Клієнти Hysteria2 тепер за замовчуванням імітують рукостискання QUIC у Chrome, що ускладнює ідентифікацію трафіку за відбитком рукостискання. Оскільки Chrome не заявляє про підтримку Ed25519, рукостискання із серверами, що використовують сертифікати Ed25519, завершиться помилкою. Див. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Також додано параметри [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) і [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) та новий тип обфускації трафіку QUIC `gecko` на додачу до `salamander`. Для нього можна налаштувати [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) та [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Поля зіставлення відповіді ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) та [`response_extra`](/configuration/dns/rule/#response_extra)) дають змогу перевіряти отриману відповідь DNS. Їх вмикає нове поле [`match_response`](/configuration/dns/rule/#match_response), а дані для перевірки надає попередня дія правила DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Дія [`respond`](/configuration/dns/rule_action/#respond) може безпосередньо повернути перевірену відповідь.

Дія `evaluate` може призначати кожній відповіді `tag`. Так можна зберігати одночасно кілька перевірених відповідей і вибирати потрібну за допомогою правил `match_response` із тегами. Нове поле [`race`](/configuration/dns/rule_action/#race) дає змогу паралельно перевіряти правила, що залежать від відповіді. Застосовується перше правило, умови якого виконано, а решта запитів скасовується. Параметр `speculative` дає змогу запускати запити `evaluate` та `route`, поки ще триває паралельна перевірка правил.

У правилах DNS оголошено застарілими поля фільтрації адрес (`ip_cidr`, `ip_is_private` без `match_response`), параметр дії `strategy` та елемент правила `rule_set_ip_cidr_accept_empty`. Усі три буде вилучено в sing-box 1.16.0. Див. [Міграція](/migration/#міграція-полів-фільтрації-адрес-на-зіставлення-відповідей-migrate-address-filter-fields-to-response-matching).

**13**:

Поля `ip_version` та `query_type` у правилах DNS, а також `query_type` у наборах правил, на які вони посилаються, тепер враховуються під час кожної перевірки правил DNS. Це стосується й внутрішніх запитів на визначення адреси домену без зазначення конкретного DNS-сервера (наприклад, коли для дії правила маршрутизації `resolve` не задано `server`). Поєднання цих полів в одній конфігурації DNS з будь-яким із полів DNS, оголошених застарілими в пункті **12**, більше не підтримується. Під час запуску таку конфігурацію буде відхилено. Див. [Міграція](/migration/#зміни-поведінки-ip_version-і-query_type-у-правилах-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Зіставлення наборів правил завжди описували як обʼєднане. Вважалося, що поля правил із набору обʼєднуються з полями правила, яке на нього посилається. Однак такий опис інтуїтивно зрозумілий лише тоді, коли набір містить одне правило `default` без `invert`. Тепер обʼєднане зіставлення застосовується лише в цьому випадку. Будь-який інший набір, на який посилається правило, зіставляється як `other field` і спрацьовує, якщо окремо виконується хоча б одне правило з набору. У виправлених випадках попередня поведінка була фактично невизначеною, суперечила інтуїції та була складною для розуміння. Тож ми не вважаємо, що ця зміна порушує сумісність, за винятком конфігурацій, автори яких і самі не розуміли, чому вони працювали.

**15**:

Оптимістичний кеш DNS негайно повертає кешовану відповідь, строк дії якої минув, і оновлює її у фоновому режимі. Це скорочує час очікування для найповільніших повторних запитів. Кеш можна ввімкнути за допомогою [`optimistic`](/configuration/dns/#optimistic) у параметрах DNS, а завдяки новому параметру файлу кешу [`store_dns`](/configuration/experimental/cache-file/#store_dns) його вміст зберігатиметься між перезапусками. Для окремих запитів також доступне поле [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) у діях правил DNS і в дії правила маршрутизації `resolve`.

Параметр DNS `independent_cache` та параметр файлу кешу `store_rdrc` (його замінено на `store_dns`) оголошено застарілими. Обидва буде вилучено в sing-box 1.16.0. Див. [Міграція](/migration/#міграція-незалежного-кешу-dns-migrate-independent-dns-cache).

**16**:

Додано параметр [`dns.timeout`](/configuration/dns/#timeout), який можна перевизначати для окремих запитів через [дію правила DNS](/configuration/dns/rule_action/#timeout) і [дію правила маршрутизації `resolve`](/configuration/route/rule_action/#timeout), а також поле `timeout` у [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Новий [DNS-сервер mDNS](/configuration/dns/server/mdns/) надсилає групові запити в локальній мережі. Стандартний [локальний DNS-сервер](/configuration/dns/server/local/) також обробляє запити для `*.local.` і зон зворотного пошуку локальних адрес каналу IPv4 та IPv6. Новий параметр [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) дає змогу відповідати на запити щодо однокомпонентних імен хостів за даними [служби визначення сусідніх пристроїв](/configuration/shared/neighbor/).

Новий елемент правила DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) зіставляє домени, які перелічені DNS-сервери вважають пріоритетними. Підтримуються сервери типів `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` і `resolved`.

**18**:

Нові елементи правил дають змогу зіставляти пристрої локальної мережі за MAC-адресою та іменем хоста завдяки [визначенню сусідніх пристроїв](/configuration/shared/neighbor/). Функція підтримується в Linux і macOS, а також у графічних клієнтах для Android і macOS.

Див. [Правило маршрутизації](/configuration/route/rule/#source_mac_address) та [Правило DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Для вхідного обробника TUN додано [`dns_mode`](/configuration/inbound/tun/#dns_mode) та [`dns_address`](/configuration/inbound/tun/#dns_address). У стандартному режимі `hijack` тепер налаштовується системний DNS для інтерфейсу (`systemd-resolved` у Linux, окремий DNS для кожного інтерфейсу у Windows та на платформах Apple) і вмикається перехоплення DNS-запитів на рівні системи (правило `iproute2` у Linux, DNAT у nftables за ввімкненого `auto_redirect`, фільтри WFP у Windows за ввімкненого `strict_route`).

**20**:

Нові поля [UDP NAT](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) та [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) дають змогу налаштувати правила зіставлення адрес і фільтрації NAT, а також максимальну кількість сеансів UDP NAT для вхідних обробників TUN і TProxy та кінцевої точки WireGuard.

**21**:

Дія `sniff` тепер працює під час попереднього зіставлення UDP-зʼєднань.

Див. [Попереднє зіставлення](/configuration/shared/pre-match/#sniff).

**22**:

Новий параметр верхнього рівня [`http_clients`](/configuration/shared/http-client/) дає змогу визначити HTTP-клієнти для повторного використання, указавши рушій, версію, засіб встановлення зʼєднання й параметри TLS, HTTP/2 та QUIC. Компоненти, що надсилають вихідні HTTP-запити (віддалені набори правил, постачальники сертифікатів ACME та Cloudflare Origin CA і параметр `verify_client_url` служби DERP), тепер приймають обʼєкт HTTP-клієнта безпосередньо або тег запису в `http_clients`. Це замінює поля підключення й TLS, які раніше задавали окремо в кожному компоненті.

Параметр [`route.default_http_client`](/configuration/route/#default_http_client) визначає стандартний клієнт для віддалених наборів правил. Попередній механізм, за якого в разі повністю порожнього списку `http_clients` використовувався стандартний вихідний обробник, застарів. Його буде вилучено в sing-box 1.16.0 разом із застарілим параметром `download_detour` віддалених наборів правил.

**23**:

Вихідні обробники на основі QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) та HTTP-клієнти, що використовують HTTP/2 або HTTP/3, тепер мають спільні параметри [HTTP/2](/configuration/shared/http2/) і [QUIC](/configuration/shared/quic/).

Поля налаштування Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` і `disable_mtu_discovery` оголошено застарілими. Їх буде вилучено в sing-box 1.16.0.

**24**:

Вбудовані параметри ACME в налаштуваннях TLS застаріли. Їх замінила система [постачальників сертифікатів](/configuration/shared/certificate-provider/), на яких можна посилатися через нове поле TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Для постачальника [ACME](/configuration/shared/certificate-provider/acme/) додано параметри `account_key`, `key_type`, `profile` (зокрема для сертифікатів IP-адрес) і `http_client`, а для постачальників [перевірки DNS-01](/configuration/shared/dns01_challenge/) — параметри `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` і `override_domain`. Див. [Міграція](/migration/#міграція-вбудованого-acme-на-постачальника-сертифікатів-migrate-inline-acme-to-certificate-provider).

**25**:

Див. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) та [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Для вихідних зʼєднань TLS додано поля [`spoof`](/configuration/shared/tls/#spoof) та [`spoof_method`](/configuration/shared/tls/#spoof_method), а для дій правил маршрутизації — поля [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) і [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Коли цю функцію ввімкнено, перед справжнім рукостисканням надсилається підроблене повідомлення ClientHello зі значенням SNI зі списку дозволених, щоб ввести в оману проміжні пристрої, які фільтрують трафік за SNI. У Linux і macOS потрібні повноваження `CAP_NET_RAW` та `CAP_NET_ADMIN` або права root, а у Windows — права адміністратора (ARM64 не підтримується).

**27**:

Нове значення `windows` параметра [`engine`](/configuration/shared/tls/#engine) для вихідних зʼєднань TLS дає змогу виконувати рукостискання TLS за допомогою Schannel через SSPI у Windows, починаючи зі збірки 17763.

Нове значення `apple` параметра `engine` для вихідних зʼєднань TLS дає змогу виконувати рукостискання TLS через `Network.framework`, а нове значення `apple` [параметра `engine` HTTP-клієнта](/configuration/shared/http-client/#engine) — надсилати HTTP-запити через `NSURLSession`.

**28**:

Нове поле [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) запускає сервер Tailscale SSH на порту 22 мережі tailnet. Доступ регулюється списком контролю доступу SSH у консолі адміністрування Tailscale.

Кінцеві точки [Tailscale](/configuration/endpoint/tailscale/) тепер також підтримують [Taildrop](https://tailscale.com/kb/1106/taildrop). Отримані файли зберігаються в каталозі, заданому параметром [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Надсилати файли й керувати ними можна через графічні клієнти, Dashboard або команду `sing-box api`.

**29**:

Для конфігурації sing-box тепер доступна схема [JSON Schema](/configuration/schema/), яка забезпечує автодоповнення й перевірку в сумісних редакторах. Нове поле верхнього рівня `$schema` дає змогу обрати схему, опубліковану разом із документацією, а нова команда `sing-box schema` генерує схему для поточного виконуваного файлу з урахуванням тегів збірки.

**30**:

Поле [`tag`](/configuration/rule-set/#tag) набору правил тепер приймає список тегів. Це дає змогу одночасно визначити кілька наборів правил зі спільними параметрами. Для кожного набору замість `{tag}` у полі `path` або `url` підставляється відповідний тег. Новий параметр [`initial_path`](/configuration/rule-set/#initial_path) задає початковий вміст віддалених наборів правил.

**31**:

Новий клієнт [sing-box for Desktop](/clients/desktop/) має ті самі можливості, що й інші стандартні графічні клієнти sing-box. Він доступний для Windows 10 і новіших версій (x64 / x86 / arm64) та Linux (x64 / arm64 / armv7l). Завантажити його можна з [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Нова збірка клієнта [sing-box for Apple](/clients/apple/) для iOS із джейлбрейком без доступу до кореневого розділу (rootless) доступна на [GitHub Releases](https://github.com/SagerNet/sing-box/releases) у форматі `.deb` для iOS 15.0 і новіших версій (`SFI-iphoneos-arm64.deb`). На відміну від збірок з App Store і TestFlight, вона дає змогу запускати на пристрої [сервер Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) і підтримує [зіставлення за процесом](/configuration/route/rule/#process_name) у правилах маршрутизації та DNS.

**33**:

Пакети Linux і образи Docker тепер публікуються в чотирьох каналах — `sing-box` / `latest` (стабільний випуск), `sing-box-beta` / `latest-beta` (попередній випуск стабільної гілки), `sing-box-testing` / `latest-testing` (тестова гілка) та `sing-box-oldstable` / `latest-oldstable` (попередня стабільна гілка).

**34**:

Через труднощі з підтримкою для компіляції sing-box 1.14.0 потрібен щонайменше Go 1.25.

#### 1.14.0-rc.5

* Виправлення та покращення

#### 1.13.21

* Виправлення та покращення

#### 1.14.0-rc.4

* Виправлення та покращення

#### 1.13.20

* Виправлення та покращення

#### 1.14.0-rc.2

* Клієнти для платформ Apple перенесено до нового облікового запису розробника Apple **1**
* Виправлення та покращення

**1**:

Для автономного клієнта macOS профілі та налаштування не успадковуються, див. [Міграція](/migration/#міграція-даних-автономного-клієнта-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Виправлення та покращення

#### 1.13.19

* Виправлення та покращення

#### 1.14.0-beta.16

* Виправлення та покращення

#### 1.14.0-beta.15

* Додано команду `api` **1**
* Додано підтримку Taildrop **2**
* Додано параметр `listen_port` до кінцевої точки Tailscale
* Виправлення та покращення

**1**:

Нова команда `sing-box api` — це CLI-клієнт для [служби API](/configuration/service/api/), що надає ті самі операції, які доступні в графічних клієнтах і Dashboard.

**2**:

Кінцеві точки [Tailscale](/configuration/endpoint/tailscale/) тепер підтримують [Taildrop](https://tailscale.com/kb/1106/taildrop) — функцію обміну файлами Tailscale. Отримані файли зберігаються в каталозі, налаштованому за допомогою нового параметра [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (за замовчуванням `Taildrop`). Файлами можна керувати та надсилати їх через графічні клієнти, Dashboard або нову команду `sing-box api`.

#### 1.14.0-beta.14

* Виправлення та покращення

#### 1.13.18

* Оновлено naiveproxy до v150.0.7871.63-1
* Виправлення та покращення

#### 1.14.0-beta.10

* Виправлення та покращення

#### 1.14.0-beta.7

* У Hysteria2 додано імітацію відбитка QUIC у Chrome **1**
* Оновлено quic-go до v0.61.0
* Оновлено tailscale до v1.102.1
* Оновлено gvisor до 20260727.0
* Виправлення та покращення

**1**:

Клієнти Hysteria2 тепер за замовчуванням імітують рукостискання QUIC у Chrome, що ускладнює ідентифікацію трафіку за відбитком рукостискання. Оскільки Chrome не заявляє про підтримку Ed25519, рукостискання із серверами, що використовують сертифікати Ed25519, завершиться помилкою. Див. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Клієнт AnyTLS тепер за замовчуванням не додає свої метадані до запитів **1**
* Оновлено naiveproxy до v150.0.7871.63-1
* Виправлення та покращення

**1**:

Ми виявили, що клієнт AnyTLS надсилає метадані, які **сервер із відкритим вихідним кодом не використовує**. За деякими повідомленнями, постачальники послуг використовують ці дані для профілювання та дискримінації користувачів. Тепер за замовчуванням ці поля порожні, але їх можна налаштувати. Див. [Метадані клієнта AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Клієнт AnyTLS тепер за замовчуванням не додає свої метадані до запитів **1**
* Виправлення та покращення

**1**:

Ми виявили, що клієнт AnyTLS надсилає метадані, які **сервер із відкритим вихідним кодом не використовує**. За деякими повідомленнями, постачальники послуг використовують ці дані для профілювання та дискримінації користувачів. Тепер за замовчуванням ці поля порожні, але їх можна налаштувати. Див. [Метадані клієнта AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Виправлення та покращення

#### 1.13.15

* Виправлення та покращення

#### 1.14.0-beta.2

* Додано підтримку [JSON Schema](/configuration/schema/) **1**
* Виправлення та покращення

**1**:

Для конфігурації sing-box тепер доступна схема JSON Schema, яка забезпечує автодоповнення й перевірку в сумісних редакторах. Нове поле верхнього рівня `$schema` дає змогу обрати схему, опубліковану разом із документацією, а нова команда `sing-box schema` генерує схему для поточного виконуваного файлу з урахуванням тегів збірки.

Ми також покращили роботу JSON-редактора в графічних клієнтах на macOS, Android, Windows і Linux та додали підтримку автодоповнення на основі схеми.

#### 1.14.0-beta.1

* Уточнено раніше невизначену логіку зіставлення наборів правил **1**
* Додано підтримку паралельного оцінювання відповідей DNS **2**
* Виправлення та покращення

**1**:

Зіставлення наборів правил завжди описували як обʼєднане. Вважалося, що поля правил із набору обʼєднуються з полями правила, яке на нього посилається. Однак такий опис інтуїтивно зрозумілий лише тоді, коли набір містить одне правило `default` без `invert`. Тепер обʼєднане зіставлення застосовується лише в цьому випадку. Будь-який інший набір, на який посилається правило, зіставляється як `other field` і спрацьовує, якщо окремо виконується хоча б одне правило з набору. У виправлених випадках попередня поведінка була фактично невизначеною, суперечила інтуїції та була складною для розуміння. Тож ми не вважаємо, що ця зміна порушує сумісність, за винятком конфігурацій, автори яких і самі не розуміли, чому вони працювали.

**2**:

Дія [`evaluate`](/configuration/dns/rule_action/#evaluate) тепер може призначати кожній відповіді `tag`. Так можна зберігати одночасно кілька перевірених відповідей і вибирати потрібну за допомогою правил [`match_response`](/configuration/dns/rule/#match_response) із тегами. Нове поле [`race`](/configuration/dns/rule_action/#race) дає змогу паралельно перевіряти правила, що залежать від відповіді. Застосовується перше правило, умови якого виконано, а решта запитів скасовується. Новий параметр `speculative` дає змогу запускати запити `evaluate` та `route`, поки ще триває паралельна перевірка правил. Це скорочує час очікування, але результати деяких запитів можуть не знадобитися.

#### 1.14.0-alpha.50

* Покращено сумісність із OpenVPN **1**
* Покращено сумісність із OpenConnect **2**
* Додано підтримку перевірки хоста Fortinet **3**
* Виправлення та покращення

**1**:

Клієнт і сервер OpenVPN тепер сумісні з більшою кількістю наявних розгортань завдяки режиму статичного ключа, додатковим застарілим шифрам і дайджестам, а також сумісним із OpenVPN перевіркам призначення сертифіката, використання ключа, розширеного використання ключа та профілю сертифіката. Вони також підтримують більше параметрів OpenVPN для адресації тунелю, обчислення MSS, вікон захисту від повторного відтворення, таймерів і повторного узгодження TLS. Новий [DNS-сервер OpenVPN](/configuration/dns/server/openvpn/) може використовувати як сучасні, так і застарілі параметри DNS, передані серверами OpenVPN, тоді як сервер sing-box може передавати обидва варіанти.

**2**:

Клієнт OpenConnect тепер підтримує наявні сеанси автентифікації, автентифікацію OIDC Bearer, додаткові поля для ідентифікації платформи та мобільного клієнта AnyConnect, а також стиснення AnyConnect. Можна налаштовувати MTU, часові інтервали DPD і повторного підключення, TCP keepalive, довіру до сертифікатів TLS та їх закріплення. Новий [DNS-сервер OpenConnect](/configuration/dns/server/openconnect/) може використовувати передані сервером резолвери для split-DNS, а за відповідного налаштування — і резолвери загального призначення.

**3**:

Кінцева точка [Клієнт OpenConnect](/configuration/endpoint/openconnect/) тепер може надсилати результати перевірки хоста Fortinet за допомогою нового параметра [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Додано підтримку SSO для AnyConnect **1**
* Додано підтримку Linux у [настільному клієнті](/clients/desktop/) **2**
* Виправлення та покращення

**1**:

Кінцева точка [Клієнт OpenConnect](/configuration/endpoint/openconnect/) тепер підтримує автентифікацію SSO (єдиний вхід) для серверів Cisco AnyConnect, доступну через графічні клієнти sing-box.

**2**:

Клієнт [sing-box for Desktop](/clients/desktop/) тепер доступний для Linux (x64 / arm64 / armv7l) на [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Додано підтримку клієнта та сервера OpenVPN **1**
* Додано підтримку клієнта OpenConnect **2**
* Виправлення та покращення

**1**:

Нові кінцеві точки [Клієнт OpenVPN](/configuration/endpoint/openvpn-client/) та [Сервер OpenVPN](/configuration/endpoint/openvpn-server/) сумісні зі стандартними клієнтами та серверами OpenVPN. Інтерактивна автентифікація клієнта доступна через графічні клієнти sing-box та [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Нова кінцева точка [Клієнт OpenConnect](/configuration/endpoint/openconnect/) підтримує VPN-сервери Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure та Juniper Network Connect. Інтерактивна автентифікація доступна через графічні клієнти sing-box та [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Додано підтримку кількох тегів для наборів правил **1**
* Додано нові параметри UDP NAT **2**
* Виправлення та покращення

**1**:

Поле [`tag`](/configuration/rule-set/#tag) набору правил тепер приймає список тегів. Це дає змогу одночасно визначити кілька наборів правил зі спільними параметрами. Для кожного набору замість `{tag}` у полі `path` або `url` підставляється відповідний тег.

**2**:

Нові поля [UDP NAT](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) та [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) дають змогу налаштувати правила зіставлення адрес і фільтрації NAT, а також максимальну кількість сеансів UDP NAT для вхідних обробників TUN і TProxy та кінцевої точки WireGuard.

#### 1.14.0-alpha.45

* Удосконалено клієнт для Windows **1**
* Виправлення та покращення

**1**:

У [клієнті для Windows](/clients/desktop/) зʼявився засіб оновлення, додано можливість ділитися профілями sing-box і файлами JSON засобами Windows та виправлено роботу термінала Tailscale SSH. У графічному клієнті [сервер Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) тепер може відкривати сеанси для будь-якого локального користувача. У клієнті командного рядка це, як і раніше, можливо лише для користувача, від імені якого запущено sing-box. Конфігурації, що використовують привілеї, не повʼязані з мережею, тепер за замовчуванням відхиляються. Дозволити їх можна в небезпечному режимі.

#### 1.14.0-alpha.44

* Представлено наш [новий клієнт для Windows](/clients/desktop/) **1**
* Виправлення та покращення

**1**:

Новий [клієнт для Windows](/clients/desktop/) має ті самі можливості, що й інші стандартні графічні клієнти sing-box. Він доступний для Windows 10 і новіших версій (x64 / x86 / arm64). Інсталятор можна завантажити з [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Додано підтримку мережевих просторів імен **1**
* Виправлення та покращення

**1**:

Новий параметр [`network_namespaces`](/configuration/network-namespace/) визначає мережеві простори імен Linux для вхідних і вихідних обробників. На ці простори можна посилатися за тегом у новому полі [`netns`](/configuration/inbound/tun/#netns) для TUN і в наявних полях `netns` у параметрах [прослуховування](/configuration/shared/listen/#netns) та [підключення](/configuration/shared/dial/#netns).

Тип [`unshare`](/configuration/network-namespace/unshare/) дає змогу створити простір імен під час запуску без прав root. Так sing-box може без прав root створити інтерфейс TUN (з підтримкою `auto_route` та `auto_redirect`) усередині простору імен, до якого можна увійти за допомогою `nsenter`.

#### 1.14.0-alpha.42

* Виправлення та покращення

#### 1.14.0-alpha.41

* Додано bridge для Windows **1**
* Додано підтримку `preferred_by` для bridge **2**
* Додано можливість обмежити версію IP для Hysteria2 Realm **3**
* Додано перенаправлення портів для Hysteria2 Realm **4**
* Виправлення та покращення

**1**:

Вихідний обробник [`bridge`](/configuration/outbound/bridge/) тепер підтримується у Windows. Його реалізовано за допомогою WinDivert, і для роботи потрібні права адміністратора.

**2**:

Вихідний обробник [`bridge`](/configuration/outbound/bridge/) тепер працює з елементом правила маршрутизації [`preferred_by`](/configuration/route/rule/#preferred_by). Радимо використовувати `preferred_by` як умову відбору в правилі `route`. Цей елемент спрацьовує лише під час [попереднього зіставлення](/configuration/shared/pre-match/) та виключає локальні адреси, які неможливо маршрутизувати.

**3**:

Нове поле [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) у вхідних і вихідних обробниках обмежує зʼєднання через Realm (STUN, пробиття NAT і створений у такий спосіб шлях QUIC) однією версією IP.

**4**:

Нове поле [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) у вхідних і вихідних обробниках підтримує перенаправлення UDP-порту на локальному шлюзі через UPnP або NAT-PMP. Це підвищує надійність пробиття NAT за шлюзами, які підтримують ці протоколи.

#### 1.14.0-alpha.40

* Додано вихідний обробник bridge **1**
* Виправлення та покращення

**1**:

Новий вихідний обробник `bridge` — це аналог `direct` на рівні L3. Він пересилає трафік L3 (TCP, UDP та ICMP) із TUN або інших кінцевих точок L3 безпосередньо через мережевий інтерфейс без перетворення з L3 на L4. Для його роботи потрібні підвищені привілеї. Підтримуються Linux, macOS, Android із правами root та iOS із джейлбрейком.

Див. [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Додано підтримку пересилання трафіку на рівні L3 **1**
* Виправлення та покращення

**1**:

У sing-box 1.13.0 зʼявилася підтримка проксіювання ICMP. Тепер TCP- та UDP-трафік із вхідних обробників рівня L3 (TUN, WireGuard і Tailscale) також можна пересилати безпосередньо до кінцевих точок WireGuard і Tailscale на рівні L3 без перетворення з L3 на L4.

Див. [Попереднє зіставлення](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Додано підтримку протоколу Snell **1**
* Виправлення та покращення

**1**:

У Surge вважають, що закритий вихідний код і обмежене поширення можуть зробити [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) непомітним, але у 2026 році це вже неможливо. Snell досі має переваги, яких бракує іншим протоколам із випадковим трафіком, зокрема мультиплексування з повною семантикою TCP та різноманітні характеристики трафіку. Тож ми вирішили не винаходити велосипед і [реалізували його мовою Go](https://github.com/SagerNet/sing-snell). Реалізація підтримує всі функції, крім QUIC-проксі версії 5, за поведінкою максимально наближена до офіційної й не поступається їй продуктивністю.

Див. [Вхідний обробник Snell](/configuration/inbound/snell/) та [Вихідний обробник Snell](/configuration/outbound/snell/).

#### 1.13.14

* Виправлення та покращення

#### 1.14.0-alpha.33

* Додано збірку для iOS із джейлбрейком **1**
* Виправлення та покращення

**1**:

Нова збірка клієнта [sing-box for Apple](/clients/apple/) для iOS із джейлбрейком без доступу до кореневого розділу (rootless) доступна на [GitHub Releases](https://github.com/SagerNet/sing-box/releases) у форматі `.deb` для iOS 15.0 і новіших версій (`SFI-iphoneos-arm64.deb`). На відміну від збірок з App Store і TestFlight, вона дає змогу запускати на пристрої [сервер Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) і підтримує [зіставлення за процесом](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` тощо) у правилах маршрутизації та DNS.

#### 1.14.0-alpha.32

* Додано підтримку панелі керування для служби API **1**
* Додано службу USB/IP **2**
* Виправлення та покращення

**1**:

[Служба API sing-box](/configuration/service/api/) тепер може завантажувати, оновлювати й надавати доступ до [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) безпосередньо через порт служби. Для цього призначено новий параметр [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Нові служби [Сервер USB/IP](/configuration/service/usbip-server/) та [Клієнт USB/IP](/configuration/service/usbip-client/) експортують та імпортують USB-пристрої за протоколом [USB/IP](https://usbip.sourceforge.net/). Служби побудовано на базі [sing-usbip](https://github.com/SagerNet/sing-usbip), що додає підтримку гарячого підключення й зберігає сумісність зі стандартним USB/IP. У Linux, Windows і macOS локальні пристрої, обрані в конфігурації (`provider: default`), експортуються через CLI з підвищеними привілеями. У macOS також потрібна збірка з CGO та вимкнений захист цілісності системи (System Integrity Protection). Якщо задано `provider: dynamic`, під час роботи пристрої надають через службу API графічні клієнти для macOS і Android або [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.31

* Виправлення та покращення

#### 1.14.0-alpha.30

* Представлено службу API sing-box **1**
* У клієнтах для платформ Apple та Android зʼявилося віддалене керування **2**
* Представлено sing-box Dashboard **3**
* Виправлення та покращення

**1**:

Нова [служба API sing-box](/configuration/service/api/) — це gRPC-сервер для моніторингу запущеного екземпляра sing-box і керування ним. Вона надає той самий інтерфейс, який локально використовують графічні клієнти. Через нього доступні стан служби, журнали, групи вихідних обробників (вибір і перевірка за URL), режим Clash, відстеження зʼєднань, перевірки якості мережі, тести STUN та операції Tailscale.

**2**:

Графічні клієнти для платформ Apple та Android тепер можуть керувати віддаленими екземплярами sing-box із запущеною службою API. У налаштуваннях можна вказати URL-адресу й секрет для кожного віддаленого сервера. Після цього на сторінках панелі керування, журналів, зʼєднань, груп та інструментів можна перемикатися між локальною службою та віддаленими екземплярами.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) — це новий вебклієнт служби API, який має майже ті самі можливості, що й графічні клієнти. Публічний екземпляр доступний за адресою <http://sing-box-dashboard.sagernet.org> або за короткою адресою dash.sing-box.app.

#### 1.14.0-alpha.29

* Виправлення та покращення

#### 1.13.13

* Виправлення та покращення

#### 1.14.0-alpha.27

* Додано SSH-сервер Tailscale **1**
* Виправлення та покращення

**1**:

Для кінцевих точок [Tailscale](/configuration/endpoint/tailscale/#ssh_server) додано поле [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), яке запускає сервер Tailscale SSH на порту 22 мережі tailnet. Доступ регулюється списком контролю доступу SSH у консолі адміністрування Tailscale. Цей список зіставляє кожне зʼєднання з локальним користувачем. Поведінка залежить від платформи, а iOS і tvOS поки що не підтримуються. Значенням поля може бути `true` (еквівалентно `{ "enabled": true }`) або обʼєкт, у якому додатково задано [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) і [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Додано обфускацію gecko для Hysteria2 **1**
* Виправлення та покращення

**1**:

Для [вхідного обробника Hysteria2](/configuration/inbound/hysteria2/#obfstype) та [вихідного обробника](/configuration/outbound/hysteria2/#obfstype) додано новий тип обфускації трафіку QUIC `gecko` на додачу до наявного `salamander`. Для Gecko можна налаштувати поля [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (стандартно 512) та [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (стандартно 1200).

#### 1.14.0-alpha.25

* Поля підключення кінцевої точки Tailscale більше не вважаються застарілими, а `control_http_client` вилучено **1**
* Виправлення та покращення

**1**:

Поле `control_http_client` кінцевих точок [Tailscale](/configuration/endpoint/tailscale/), додане у версії `1.14.0-alpha.13`, вилучено. [Поля підключення](/configuration/endpoint/tailscale/#поля-підключення-dial-fields) більше не вважаються застарілими.

#### 1.13.12

* Оновлено naiveproxy до v148.0.7778.96-1
* Виправлення та покращення

#### 1.14.0-alpha.22

* Додано службу Hysteria Realm та підтримку проходження NAT для Hysteria2 **1**
* Виправлення та покращення

**1**:

Нова [служба Hysteria Realm](/configuration/service/hysteria-realm/) координує встановлення зʼєднань через NAT у Hysteria2. Сервери Hysteria2 за NAT реєструються в службі за допомогою нового поля [`realm`](/configuration/inbound/hysteria2/#realm) вхідного обробника, а клієнти підключаються до них через цю службу за допомогою нового поля [`realm`](/configuration/outbound/hysteria2/#realm) вихідного обробника.

#### 1.14.0-alpha.21

* Додано можливість налаштовувати режим DNS для TUN і ввімкнено перехоплення DNS-запитів інтерфейсу за замовчуванням **1**
* Додано DNS-сервер mDNS **2**
* Додано елемент правила DNS `preferred_by` **3**
* Локальний DNS-сервер тепер може визначати імена хостів за даними про сусідні пристрої **4**
* Оновлено NaiveProxy до 148.0.7778.96-1
* Додано нові методи підміни TLS та їх підтримку в діях правил маршрутизації **5**
* Виправлення та покращення

**1**:

Для вхідного обробника TUN додано [`dns_mode`](/configuration/inbound/tun/#dns_mode) та [`dns_address`](/configuration/inbound/tun/#dns_address). У стандартному режимі `hijack` тепер налаштовується системний DNS для інтерфейсу (`systemd-resolved` у Linux, окремий DNS для кожного інтерфейсу у Windows та на платформах Apple) і вмикається перехоплення DNS-запитів на рівні системи (правило `iproute2` у Linux, DNAT у nftables за ввімкненого `auto_redirect`, фільтри WFP у Windows за ввімкненого `strict_route`).

**2**:

Новий [DNS-сервер mDNS](/configuration/dns/server/mdns/) надсилає групові запити в локальній мережі. Стандартний [локальний DNS-сервер](/configuration/dns/server/local/) також обробляє запити для `*.local.` і зон зворотного пошуку локальних адрес каналу IPv4 та IPv6.

**3**:

Новий елемент правила DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) зіставляє домени, які перелічені DNS-сервери вважають пріоритетними. Підтримуються сервери типів `hosts`, `local`, `mdns`, `tailscale` та `resolved`. У прикладах для [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) та [Resolved](/configuration/dns/server/resolved/) цей елемент правила тепер замінює попередню комбінацію `evaluate` + `ip_accept_any` + `respond`.

**4**:

Для локального DNS-сервера додано параметр [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Він задає список суфіксів, кожен із яких починається з `.` (наприклад, `[".", ".lan"]`). Для запитів A/AAAA щодо однокомпонентних імен хостів із цими суфіксами відповіді надає [служба визначення сусідніх пристроїв](/configuration/shared/neighbor/) замість вищого за ієрархією DNS-сервера.

**5**:

Додано [методи підміни](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` і `wrong-timestamp`, а до дій правил маршрутизації — поля [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) та [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Це дає змогу вмикати підміну TLS для окремого правила без налаштування TLS у вихідному обробнику.

#### 1.14.0-alpha.20

* Виправлення та покращення

#### 1.14.0-alpha.19

* Під час форматування тепер зберігаються коментарі
* Додано можливість обирати шифри, алгоритми MAC та обміну ключами для вихідного обробника SSH **1**
* Додано параметри тайм-ауту DNS-запитів **2**
* Виправлення та покращення

**1**:

Див. [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Додано параметр [`dns.timeout`](/configuration/dns/#timeout), який можна перевизначати для окремих запитів через [дію правила DNS](/configuration/dns/rule_action/#timeout) і [дію правила маршрутизації `resolve`](/configuration/route/rule_action/#timeout), а також поле `timeout` у [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Додано рушій TLS для Windows **1**
* Виправлення та покращення

**1**:

Нове значення `windows` параметра [`engine`](/configuration/shared/tls/#engine) для вихідних зʼєднань TLS дає змогу виконувати рукостискання TLS за допомогою Schannel через SSPI. Ця можливість доступна лише у Windows, починаючи зі збірки 17763 (Windows 10 версії 1809, Windows Server 2019 або новіші версії). Узгодження TLS 1.3 підтримується лише у Windows 11, Windows Server 2022 та новіших версіях.

#### 1.13.11

* Виправлено збій пошуку процесів, що зʼявився в 1.13.9
* Виправлення та покращення

#### 1.14.0-alpha.16

* Додано підтримку профілів ACME для сертифікатів IP-адрес **1**
* Виправлення та покращення

**1**:

Див. [Постачальник сертифікатів ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Виправлено збій пошуку процесів, що зʼявився в 1.13.9

#### 1.14.0-alpha.15

* Додано підтримку доменів пошуку для DNS Tailscale **1**
* Виправлення та покращення

**1**:

Див. [DNS-сервер Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Виправлення та покращення

#### 1.14.0-alpha.13

* Уніфіковано HTTP-клієнт **1**
* Додано рушії HTTP і TLS від Apple **2**
* Уніфіковано параметри HTTP/2 та QUIC **3**
* Додано підміну TLS **4**
* Виправлення та покращення

**1**:

Новий параметр верхнього рівня [`http_clients`](/configuration/shared/http-client/) дає змогу визначити HTTP-клієнти для повторного використання, указавши рушій, версію, засіб встановлення зʼєднання й параметри TLS, HTTP/2 та QUIC. Компоненти, що надсилають вихідні HTTP-запити (віддалені набори правил, постачальники сертифікатів ACME та Cloudflare Origin CA, параметр `verify_client_url` служби DERP і `control_http_client` у Tailscale), тепер приймають обʼєкт HTTP-клієнта безпосередньо або тег запису в `http_clients`. Це замінює поля підключення й TLS, які раніше задавали окремо в кожному компоненті.

Параметр [`route.default_http_client`](/configuration/route/#default_http_client) визначає стандартний HTTP-клієнт для віддалених наборів правил. Якщо поле порожнє, використовується перший запис `http_clients`. Попередній механізм, за якого в разі повністю порожнього списку `http_clients` використовувався стандартний вихідний обробник, застарів. Його буде вилучено в sing-box 1.16.0 разом із застарілим параметром `download_detour` віддалених наборів правил та застарілими полями підключення кінцевих точок Tailscale.

**2**:

На платформах Apple новий рушій `apple` можна незалежно ввімкнути у двох компонентах.

* [Параметр `engine` HTTP-клієнта](/configuration/shared/http-client/#engine) спрямовує HTTP-запити через `NSURLSession`.
* Параметр [`engine`](/configuration/shared/tls/#engine) для вихідних зʼєднань TLS дає змогу виконувати рукостискання TLS через `Network.framework` для прямих клієнтських зʼєднань TLS поверх TCP.

Для обох рушіїв діють обмеження платформи, описані в документації до відповідних полів.

**3**:

Параметри [HTTP/2](/configuration/shared/http2/) і [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) тепер є спільними для вихідних обробників на основі QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) та HTTP-клієнтів, які працюють через HTTP/2 або HTTP/3.

Поля налаштування Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` і `disable_mtu_discovery` оголошено застарілими. Їх буде вилучено в sing-box 1.16.0.

**4**:

Для вихідних зʼєднань TLS додано поля [`spoof`](/configuration/shared/tls/#spoof) та [`spoof_method`](/configuration/shared/tls/#spoof_method). Коли цю функцію ввімкнено, перед справжнім рукостисканням надсилається підроблене повідомлення ClientHello зі значенням SNI зі списку дозволених, щоб ввести в оману проміжні пристрої, які фільтрують трафік за SNI. У Linux і macOS потрібні повноваження `CAP_NET_RAW` та `CAP_NET_ADMIN` або права root, а у Windows — права адміністратора (ARM64 не підтримується). Імена серверів у вигляді IP-адрес відхиляються.

#### 1.14.0-alpha.12

* DNS-сервер fake-ip тепер коректно повертає SUCCESS, якщо тип адреси не налаштовано
* Виправлення та покращення

#### 1.13.8

* Оновлено naiveproxy до v147.0.7727.49-1
* DNS-сервер fake-ip тепер коректно повертає SUCCESS, якщо тип адреси не налаштовано
* Виправлення та покращення

#### 1.14.0-alpha.11

* Додано оптимістичний кеш DNS **1**
* Оновлено NaiveProxy до 147.0.7727.49
* Виправлення та покращення

**1**:

Оптимістичний кеш DNS негайно повертає кешовану відповідь, строк дії якої минув, і оновлює її у фоновому режимі. Це скорочує час очікування для найповільніших повторних запитів. Кеш можна ввімкнути за допомогою [`optimistic`](/configuration/dns/#optimistic) у параметрах DNS, а завдяки новому параметру файлу кешу [`store_dns`](/configuration/experimental/cache-file/#store_dns) його вміст зберігатиметься між перезапусками. Для окремих запитів також доступне поле [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) у діях правил DNS і в дії правила маршрутизації `resolve`.

Параметр DNS `independent_cache` та параметр файлу кешу `store_rdrc` (його замінено на `store_dns`) оголошено застарілими. Обидва буде вилучено в sing-box 1.16.0. Див. [Міграція](/migration/#міграція-незалежного-кешу-dns-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Додано дію правила DNS `evaluate` та поля зіставлення відповідей **1**
* `ip_version` та `query_type` тепер також діють для внутрішніх DNS-запитів **2**
* Додано елемент `package_name_regex` для правил маршрутизації, правил DNS та автономних правил **3**
* Додано вхідний обробник cloudflared **4**
* Виправлення та покращення

**1**:

Поля зіставлення відповіді ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) та [`response_extra`](/configuration/dns/rule/#response_extra)) дають змогу перевіряти отриману відповідь DNS. Їх вмикає нове поле [`match_response`](/configuration/dns/rule/#match_response), а дані для перевірки надає попередня дія правила DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Дія [`respond`](/configuration/dns/rule_action/#respond) може безпосередньо повернути перевірену відповідь.

У правилах DNS оголошено застарілими поля фільтрації адрес (`ip_cidr`, `ip_is_private` без `match_response`), параметр дії `strategy` та елемент правила `rule_set_ip_cidr_accept_empty`. Усі три буде вилучено в sing-box 1.16.0. Див. [Міграція](/migration/#міграція-полів-фільтрації-адрес-на-зіставлення-відповідей-migrate-address-filter-fields-to-response-matching).

**2**:

Поля `ip_version` та `query_type` у правилах DNS, а також `query_type` у наборах правил, на які вони посилаються, тепер враховуються під час кожної перевірки правил DNS. Це стосується й внутрішніх запитів на визначення адреси домену без зазначення конкретного DNS-сервера (наприклад, коли для дії правила маршрутизації `resolve` не задано `server`). Поєднання цих полів в одній конфігурації DNS з будь-яким із полів DNS, оголошених застарілими в пункті **1**, більше не підтримується. Під час запуску таку конфігурацію буде відхилено. Див. [Міграція](/migration/#зміни-поведінки-ip_version-і-query_type-у-правилах-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Див. [Правило маршрутизації](/configuration/route/rule/#package_name_regex), [Правило DNS](/configuration/dns/rule/#package_name_regex) та [Автономне правило](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Див. [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Виправлення та покращення

#### 1.13.6

* Виправлення та покращення

#### 1.14.0-alpha.8

* Для Hysteria2 додано профіль BBR і випадковий вибір інтервалу зміни портів **1**
* Виправлення та покращення

**1**:

Див. [Вхідний обробник Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) та [Вихідний обробник Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Виправлення та покращення

#### 1.14.0-alpha.7

* Виправлення та покращення

#### 1.13.4

* Виправлення та покращення

#### 1.14.0-alpha.4

* Підтримку ACME перенесено до системи постачальників сертифікатів **1**
* Додано постачальника сертифікатів Cloudflare Origin CA **2**
* Додано постачальника сертифікатів Tailscale **3**
* Виправлення та покращення

**1**:

Див. [Постачальник сертифікатів](/configuration/shared/certificate-provider/) та [Міграція](/migration/#міграція-вбудованого-acme-на-постачальника-сертифікатів-migrate-inline-acme-to-certificate-provider).

**2**:

Див. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Див. [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Додано APK-пакети OpenWrt та Alpine до випуску **1**
* Адаптовано для macOS 10.13 High Sierra **2**
* У службі OCM додано підтримку WebSocket для Responses API **3**
* Виправлення та покращення

**1**:

Назви APK-файлів для Alpine містять `linux`, щоб їх можна було відрізнити від APK-файлів для OpenWrt із префіксом `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Збірки для старих версій macOS (із суфіксом `-legacy-macos-10.13`) тепер підтримують macOS 10.13 High Sierra. Їх зібрано за допомогою Go 1.25 із виправленнями з [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Див. [OCM](/configuration/service/ocm).

#### 1.12.24

* Виправлення та покращення

#### 1.14.0-alpha.2

* Додано APK-пакети OpenWrt та Alpine до випуску **1**
* Адаптовано для macOS 10.13 High Sierra **2**
* У службі OCM додано підтримку WebSocket для Responses API **3**
* Виправлення та покращення

**1**:

Назви APK-файлів для Alpine містять `linux`, щоб їх можна було відрізнити від APK-файлів для OpenWrt із префіксом `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Збірки для старих версій macOS (із суфіксом `-legacy-macos-10.13`) тепер підтримують macOS 10.13 High Sierra. Їх зібрано за допомогою Go 1.25 із виправленнями з [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Див. [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Додано елементи правил `source_mac_address` та `source_hostname` **1**
* Додано параметри TUN `include_mac_address` та `exclude_mac_address` **2**
* Оновлено NaiveProxy до 145.0.7632.159 **3**
* Виправлення та покращення

**1**:

Нові елементи правил дають змогу зіставляти пристрої локальної мережі за MAC-адресою та іменем хоста завдяки визначенню сусідніх пристроїв. Функція підтримується в Linux і macOS, а також у графічних клієнтах для Android і macOS.

Див. [Правило маршрутизації](/configuration/route/rule/#source_mac_address), [Правило DNS](/configuration/dns/rule/#source_mac_address) та [Визначення сусідніх пристроїв](/configuration/shared/neighbor/).

**2**:

За MAC-адресою можна обмежити маршрутизацію через TUN лише певними пристроями або виключити з неї окремі пристрої. Функція підтримується лише в Linux, коли ввімкнено `auto_route` та `auto_redirect`.

Див. [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Оновлення кодової бази Chromium підтримує Project S. Воно не є офіційним оновленням NaiveProxy.

#### 1.13.2

* Виправлення та покращення

#### 1.13.1

* Виправлення та покращення

#### 1.12.14

* Перенесено виправлення з новіших версій

#### 1.13.0

Основні зміни з версії 1.12

* Додано вихідний обробник NaiveProxy **1**
* Додано підтримку попереднього зіставлення для `auto_redirect` **2**
* Покращено `auto_redirect` **3**
* Додано параметр сертифікатів Chrome Root Store **4**
* Додано нові параметри для постачальників перевірки ACME DNS-01 **5**
* Додано підтримку стану Wi-Fi для Linux та Windows **6**
* До параметрів TLS додано пріоритети еліптичних кривих, закріплення гешу SHA-256 відкритого ключа, mTLS та параметр `query_server_name` для ECH **7**
* Додано підтримку kTLS **8**
* Додано підтримку проксіювання ICMP echo (ping) **9**
* Додано елементи правил `interface_address`, `network_interface_address` та `default_interface_address` **10**
* Додано елемент правила маршрутизації `preferred_by` **11**
* Покращено DNS-сервер `local` **12**
* Додано параметри `disable_tcp_keep_alive`, `tcp_keep_alive` та `tcp_keep_alive_interval` для полів прослуховування та підключення **13**
* Додано параметр `bind_address_no_port` для полів підключення **14**
* Для кінцевої точки Tailscale додано параметри системного інтерфейсу, сервера ретрансляції та оголошення тегів **15**
* Додано службу Claude Code Multiplexer **16**
* Додано службу OpenAI Codex Multiplexer **17**
* Перероблено графічний інтерфейс на платформах Apple та Android
* У клієнтах для платформ Apple та Android додано можливість ділитися конфігураціями через [QRS](https://github.com/qifi-dev/qrs)
* В Android додано підтримку протидії виявленню VPN за допомогою Xposed
* Припинено підтримку go1.23 **18**
* Припинено підтримку Android 5.0 **19**
* Оновлено uTLS до v1.8.2 **20**
* Оновлено quic-go до v0.59.0
* Оновлено gVisor до v20250811
* Оновлено Tailscale до v1.92.4

**1**:

Вихідний обробник NaiveProxy тепер підтримує QUIC, ECH, UDP через TCP і налаштування алгоритму керування перевантаженням QUIC.

Доступно лише на платформах Apple, Android, Windows і деяких архітектурах Linux. Кожен випуск для Windows містить `libcronet.dll` — переконайтеся, що цей файл знаходиться в тому самому каталозі, що й `sing-box.exe`, або в каталозі зі списку `PATH`.

Див. [Вихідний обробник NaiveProxy](/configuration/outbound/naive/).

**2**:

Параметр `auto_redirect` тепер дає змогу спрямовувати зʼєднання в обхід sing-box відповідно до правил маршрутизації.

Для цього додано нову дію правила `bypass`. Якщо правило спрацьовує під час попереднього зіставлення, зʼєднання встановлюється напряму в обхід sing-box.

Для цієї функції потрібен Linux з увімкненим `auto_redirect`.

Див. [Попереднє зіставлення](/configuration/shared/pre-match/) та [Дія правила](/configuration/route/rule_action/#bypass).

**3**:

Щоб усунути проблеми сумісності, `auto_redirect` тепер за замовчуванням відхиляє зʼєднання MPTCP. Новий параметр `exclude_mptcp` дає змогу спрямовувати їх в обхід sing-box.

Додано резервне правило iproute2, яке перевіряється після стандартних системних правил (32766: main, 32767: default). Якщо в системних таблицях немає відповідного маршруту, трафік спрямовується до таблиці sing-box. Індекс правила можна задати за допомогою `auto_redirect_iproute2_fallback_rule_index` (стандартно 32768).

Див. [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Додано `chrome` як новий параметр сховища сертифікатів поряд із `mozilla`. Обидва сховища відфільтровують сертифікати центрів сертифікації (CA), розташованих у Китаї.

Див. [Сертифікат](/configuration/certificate/#store).

**5**:

Див. [Перевірка DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box тепер може відстежувати стан Wi-Fi у Linux та Windows, щоб використовувати правила маршрутизації на основі `wifi_ssid` та `wifi_bssid`.

Див. [Стан Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Див. [TLS](/configuration/shared/tls/).

**8**:

Для вхідних зʼєднань TLS додано параметри `kernel_tx` і `kernel_rx`. Вони дають змогу передати обробку TLS 1.3 ядру через `splice(2)` у Linux версії 5.1 або новішої.

Див. [TLS](/configuration/shared/tls/).

**9**:

sing-box тепер може проксіювати ехо-запити ICMP (ping). Для правил маршрутизації додано новий тип мережі `icmp`. Запити з вхідних обробників TUN, WireGuard і Tailscale можна спрямовувати до вихідних обробників Direct, WireGuard і Tailscale. Дія `reject` також може відповідати на ехо-запити ICMP.

**10**:

Нові елементи правил для зіставлення за IP-адресами інтерфейсів, доступні в правилах маршрутизації, правилах DNS і наборах правил.

**11**:

Зіставляє пріоритетні маршрути вихідних обробників. Для Tailscale це домени MagicDNS та дозволені IP-адреси вузлів, а для WireGuard — дозволені IP-адреси вузлів.

**12**:

DNS-сервер `local` тепер визначає адреси за іменами системними засобами — через `getaddrinfo`/libresolv на платформах Apple та інтерфейс D-Bus служби systemd-resolved у Linux. Вимкнути цю функцію можна новим параметром `prefer_go`.

Див. [Локальний DNS](/configuration/dns/server/local/).

**13**:

Стандартний час очікування до першої перевірки TCP keepalive скорочено з 10 до 5 хвилин.

Див. [Поля підключення](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Додано підтримку параметра сокета Linux `IP_BIND_ADDRESS_NO_PORT` під час явної привʼязки до адреси джерела.

Це дає змогу використовувати той самий порт джерела для кількох зʼєднань і покращує масштабованість проксі за великої кількості одночасних зʼєднань.

Див. [Поля підключення](/configuration/shared/dial/#bind_address_no_port).

**15**:

Кінцева точка Tailscale тепер може створювати системний інтерфейс TUN для безпосередньої обробки трафіку. Додано параметри `relay_server_port` та `relay_server_static_endpoints` для вхідних зʼєднань ретрансляції й параметр `advertise_tags` для оголошення тегів ACL.

Див. [Кінцева точка Tailscale](/configuration/endpoint/tailscale/).

**16**:

Служба CCM (Claude Code Multiplexer) дозволяє віддалено отримувати доступ до вашої локальної підписки Claude Code через власні токени, усуваючи потребу в автентифікації OAuth на віддалених клієнтах.

Див. [CCM](/configuration/service/ccm).

**17**:

Див. [OCM](/configuration/service/ocm).

**18**:

Через труднощі з підтримкою для компіляції sing-box 1.13.0 потрібен щонайменше Go 1.24.

**19**:

Через складнощі з супроводом sing-box 1.13.0 стане останньою версією з підтримкою Android 5.0. Підтримка буде доступна лише в окремій збірці для старих систем (із суфіксом `-legacy-android-5`).

Для автономних виконуваних файлів мінімальну версію Android підвищено до 6.0, оскільки для Termux потрібен Android 7.0 або новішої версії.

**20**:

У цьому оновленні відновлено відсутнє розширення padding у відбитках Chrome версії 120 та новіших.

До документації також додано попередження про вразливості uTLS, повʼязані з ідентифікацією за відбитками. Через фундаментальні архітектурні обмеження ми не рекомендуємо використовувати uTLS для обходу цензури. Для протидії ідентифікації за відбитками TLS використовуйте NaiveProxy.

#### 1.12.23

* Виправлення та покращення

#### 1.13.0-rc.5

* Додано підтримку `mipsle`, `mips64le`, `riscv64` та `loong64` для вихідного обробника NaiveProxy

#### 1.12.22

* Виправлення та покращення

#### 1.13.0-rc.3

* Виправлення та покращення

#### 1.12.21

* Виправлення та покращення

#### 1.13.0-rc.2

* Виправлення та покращення

#### 1.12.20

* Виправлення та покращення

#### 1.13.0-rc.1

* Виправлення та покращення

#### 1.12.19

* Виправлення та покращення

#### 1.13.0-beta.8

* Додано резервне правило маршрутизації для `auto_redirect` **1**
* Виправлення та покращення

**1**:

Додано резервне правило iproute2, яке перевіряється після стандартних системних правил (32766: main, 32767: default). Якщо в системних таблицях немає відповідного маршруту, трафік спрямовується до таблиці sing-box.

Індекс правила можна задати за допомогою `auto_redirect_iproute2_fallback_rule_index` (стандартно 32768).

#### 1.12.18

* Додано резервне правило маршрутизації для `auto_redirect` **1**
* Виправлення та покращення

**1**:

Додано резервне правило iproute2, яке перевіряється після стандартних системних правил (32766: main, 32767: default). Якщо в системних таблицях немає відповідного маршруту, трафік спрямовується до таблиці sing-box.

Індекс правила можна задати за допомогою `auto_redirect_iproute2_fallback_rule_index` (стандартно 32768).

#### 1.13.0-beta.6

* Оновлено uTLS до v1.8.2 **1**
* Виправлення та покращення

**1**:

У цьому оновленні відновлено відсутнє розширення padding у відбитках Chrome версії 120 та новіших.

До документації також додано попередження про вразливості uTLS, повʼязані з ідентифікацією за відбитками. Через фундаментальні архітектурні обмеження ми не рекомендуємо використовувати uTLS для обходу цензури. Для протидії ідентифікації за відбитками TLS використовуйте NaiveProxy.

#### 1.12.17

* Оновлено uTLS до v1.8.2 **1**
* Виправлення та покращення

**1**:

У цьому оновленні відновлено відсутнє розширення padding у відбитках Chrome версії 120 та новіших.

До документації також додано попередження про вразливості uTLS, повʼязані з ідентифікацією за відбитками. Через фундаментальні архітектурні обмеження ми не рекомендуємо використовувати uTLS для обходу цензури. Для протидії ідентифікації за відбитками TLS використовуйте NaiveProxy.

#### 1.13.0-beta.5

* Виправлення та покращення

#### 1.12.16

* Виправлення та покращення

#### 1.13.0-beta.4

* У клієнтах для платформ Apple та Android додано можливість ділитися конфігураціями через [QRS](https://github.com/qifi-dev/qrs)
* В Android додано підтримку протидії виявленню VPN за допомогою Xposed
* Оновлено quic-go до v0.59.0
* Виправлення та покращення

#### 1.13.0-beta.2

* Додано параметр `bind_address_no_port` для полів підключення **1**
* Виправлення та покращення

**1**:

Додано підтримку параметра сокета Linux `IP_BIND_ADDRESS_NO_PORT` під час явної привʼязки до адреси джерела.

Це дає змогу використовувати той самий порт джерела для кількох зʼєднань і покращує масштабованість проксі за великої кількості одночасних зʼєднань.

Див. [Поля підключення](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Додано підтримку системного інтерфейсу для кінцевої точки Tailscale **1**
* Виправлення та покращення

**1**:

Кінцева точка Tailscale тепер може створювати системний інтерфейс TUN для безпосередньої обробки трафіку.

Див. [Кінцева точка Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Виправлення та покращення

#### 1.13.0-alpha.36

* Знижено версію quic-go до v0.57.1
* Виправлення та покращення

#### 1.13.0-alpha.35

* Додано підтримку попереднього зіставлення для `auto_redirect` **1**
* Виправлення та покращення

**1**:

Параметр `auto_redirect` тепер дає змогу спрямовувати зʼєднання в обхід sing-box відповідно до правил маршрутизації.

Для цього додано нову дію правила `bypass`. Якщо правило спрацьовує під час попереднього зіставлення, зʼєднання встановлюється напряму в обхід sing-box.

Для цієї функції потрібен Linux з увімкненим `auto_redirect`.

Див. [Попереднє зіставлення](/configuration/shared/pre-match/) та [Дія правила](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Додано параметр сертифікатів Chrome Root Store **1**
* Додано нові параметри для постачальників перевірки ACME DNS-01 **2**
* Додано підтримку стану Wi-Fi для Linux та Windows **3**
* Оновлено naiveproxy до 143.0.7499.109
* Оновлено quic-go до v0.58.0
* Оновлено tailscale до v1.92.4
* Припинено підтримку go1.23 **4**
* Припинено підтримку Android 5.0 **5**

**1**:

Додано `chrome` як новий параметр сховища сертифікатів поряд із `mozilla`. Обидва сховища відфільтровують сертифікати центрів сертифікації (CA), розташованих у Китаї.

Див. [Сертифікат](/configuration/certificate/#store).

**2**:

Див. [Перевірка DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box тепер може відстежувати стан Wi-Fi у Linux та Windows, щоб використовувати правила маршрутизації на основі `wifi_ssid` та `wifi_bssid`.

Див. [Стан Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Через труднощі з підтримкою для компіляції sing-box 1.13.0 потрібен щонайменше Go 1.24.

**5**:

Через складнощі з супроводом sing-box 1.13.0 стане останньою версією з підтримкою Android 5.0. Підтримка буде доступна лише в окремій збірці для старих систем (із суфіксом `-legacy-android-5`).

Для автономних виконуваних файлів мінімальну версію Android підвищено до 6.0, оскільки для Termux потрібен Android 7.0 або новішої версії.

#### 1.12.14

* Виправлення та покращення

#### 1.13.0-alpha.33

* Виправлення та покращення

#### 1.13.0-alpha.32

* Видалено параметр `certificate_public_key_sha256` для вихідного обробника NaiveProxy **1**
* Виправлення та покращення

**1**:

Самопідписані сертифікати суттєво змінюють характеристики трафіку, що суперечить меті NaiveProxy — протидіяти аналізу трафіку. З огляду на це та витрати на супровід немає сенсу й далі підтримувати параметр `certificate_public_key_sha256`, створений для спрощення використання самопідписаних сертифікатів.

#### 1.13.0-alpha.31

* Додано підтримку QUIC для вихідного обробника NaiveProxy **1**
* Додано параметр керування перевантаженням QUIC для NaiveProxy **2**
* Виправлення та покращення

**1**:

Вихідний обробник NaiveProxy тепер підтримує QUIC.

Див. [Вихідний обробник NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Для вхідного та вихідного обробників NaiveProxy тепер можна налаштовувати алгоритми керування перевантаженням QUIC, зокрема BBR та BBRv2.

Див. [Вхідний обробник NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) та [Вихідний обробник NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Додано підтримку ECH для вихідного обробника NaiveProxy **1**
* Додано параметр `tls.ech.query_server_name` **2**
* Виправлено вихідний обробник NaiveProxy у Windows **3**
* Додано службу OpenAI Codex Multiplexer **4**
* Виправлення та покращення

**1**:

Див. [Вихідний обробник NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Див. [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Кожен випуск для Windows тепер містить `libcronet.dll`. Переконайтеся, що цей файл знаходиться в тому самому каталозі, що й `sing-box.exe`, або в каталозі, вказаному в `PATH`.

**4**:

Див. [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Додано підтримку UDP через TCP для вихідного обробника NaiveProxy **1**
* Виправлення та покращення

**1**:

Див. [Вихідний обробник NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Додано вихідний обробник NaiveProxy **1**
* Додано параметри `disable_tcp_keep_alive`, `tcp_keep_alive` та `tcp_keep_alive_interval` для полів підключення **2**
* Стандартний час очікування до першої перевірки TCP keepalive скорочено з 10 до 5 хвилин
* Оновлено quic-go до v0.57.1
* Виправлення та покращення

**1**:

Доступно лише на платформах Apple, Android, Windows і деяких архітектурах Linux.

Див. [Вихідний обробник NaiveProxy](/configuration/outbound/naive/).

**2**:

Див. [Поля підключення](/configuration/shared/dial/#tcp_keep_alive).

* __На жаль, з нетехнічних причин ми наразі не можемо пройти процедуру нотаризації автономної версії клієнта для macOS. Оскільки системні розширення працюють лише за наявності підпису, нам довелося тимчасово призупинити випуск цієї версії.__

__Ми плануємо розвʼязати проблему з публікацією в App Store та випустити новий автономний настільний клієнт. До того часу клієнти будуть доступні лише в TestFlight, за винятком тих випадків, коли ви берете участь в Apple Developer Program і самостійно компілюєте їх із вихідного коду.__

#### 1.12.13

* Виправлено вхідний обробник Naive
* Виправлення та покращення

__На жаль, з нетехнічних причин ми наразі не можемо пройти процедуру нотаризації автономної версії клієнта для macOS. Оскільки системні розширення працюють лише за наявності підпису, нам довелося тимчасово призупинити випуск цієї версії.__

__Ми плануємо розвʼязати проблему з публікацією в App Store та випустити новий автономний настільний клієнт. До того часу клієнти будуть доступні лише в TestFlight, за винятком тих випадків, коли ви берете участь в Apple Developer Program і самостійно компілюєте їх із вихідного коду.__

#### 1.12.12

* Виправлення та покращення

#### 1.13.0-alpha.26

* Оновлено quic-go до v0.55.0
* Виправлено витік памʼяті в Hysteria2
* Виправлення та покращення

#### 1.12.11

* Виправлення та покращення

#### 1.13.0-alpha.24

* Додано службу Claude Code Multiplexer **1**
* Виправлення та покращення

**1**:

Служба CCM (Claude Code Multiplexer) дозволяє віддалено отримувати доступ до вашої локальної підписки Claude Code через власні токени, усуваючи потребу в автентифікації OAuth на віддалених клієнтах.

Див. [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Виправлено сумісність із MPTCP **1**
* Виправлення та покращення

**1**:

Щоб усунути проблеми сумісності, `auto_redirect` тепер за замовчуванням відхиляє зʼєднання MPTCP. Новий параметр `exclude_mptcp` дає змогу спрямовувати їх в обхід sing-box.

Див. [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Оновлено uTLS до v1.8.1 **1**
* Виправлення та покращення

**1**:

Це оновлення виправляє критичну проблему, через яку імітовані відбитки Chrome могли бути виявлені, див. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Оновлено uTLS до v1.8.1 **1**
* Виправлення та покращення

**1**:

Це оновлення виправляє критичну проблему, через яку імітовані відбитки Chrome могли бути виявлені, див. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Відновлено підтримку mTLS у параметрах клієнта **1**
* Виправлення та покращення

Див. [TLS](/configuration/shared/tls/).

#### 1.12.9

* Виправлення та покращення

#### 1.13.0-alpha.16

* До параметрів TLS додано пріоритети еліптичних кривих, закріплення гешу SHA-256 відкритого ключа та mTLS **1**
* Виправлення та покращення

Див. [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Оновлено quic-go до v0.54.0
* Оновлено gVisor до v20250811
* Оновлено Tailscale до v1.86.5
* Виправлення та покращення

#### 1.12.8

* Виправлення та покращення

#### 1.13.0-alpha.11

* Виправлення та покращення

#### 1.12.5

* Виправлення та покращення

#### 1.13.0-alpha.10

* Покращено підтримку kTLS **1**
* Виправлення та покращення

**1**:

kTLS тепер сумісний з іншими користувацькими реалізаціями TLS, окрім uTLS.

#### 1.12.4

* Виправлення та покращення

#### 1.12.3

* Виправлення та покращення

#### 1.12.2

* Виправлення та покращення

#### 1.12.1

* Виправлення та покращення

#### 1.12.0

* Перероблено DNS-сервери **1**
* Додано параметри засобу визначення адрес доменів**2**
* У параметрах маршрутизації та параметрах TLS для вихідних зʼєднань додано підтримку фрагментації TLS і записів TLS **3**
* Додано параметри сертифікатів **4**
* Додано кінцеву точку та DNS-сервер Tailscale **5**
* Припинено підтримку go1.22 **6**
* Додано протокол AnyTLS **7**
* Здійснено перехід на реалізацію ECH зі стандартної бібліотеки **8**
* Додано розпізнавання NTP **9**
* Додано підтримку шаблонів SNI із символами підстановки для вхідного обробника ShadowTLS **10**
* Покращено `auto_redirect` **11**
* Додано параметри керування для прослуховувачів **12**
* Додано службу DERP **13**
* Додано службу та DNS-сервер Resolved **14**
* Додано службу SSM API **15**
* Додано підтримку адрес зворотної петлі для TUN **16**
* Покращено продуктивність TUN на платформах Apple **17**
* Оновлено quic-go до v0.52.0
* Оновлено gVisor до 20250319.0
* Оновлено інформацію про доступність графічних клієнтів у магазинах програм **18**

**1**:

DNS-сервери було перероблено для кращої продуктивності та масштабованості.

Див. [DNS-сервер](/configuration/dns/server/).

Вказівки з міграції див. у розділі [Перехід на нові формати DNS-серверів](/migration/#міграція-на-нові-формати-dns-серверів-migrate-to-new-dns-server-formats).

Підтримку старих форматів буде вилучено в sing-box 1.14.0.

**2**:

Правила DNS з елементом `outbound` оголошено застарілими. Їх можна замінити новим параметром `domain_resolver`.

Див. [Поля підключення](/configuration/shared/dial/#domain_resolver) та [Маршрутизація](/configuration/route/#default_domain_resolver).

Вказівки з міграції див. у розділі [Перехід від елементів outbound у правилах DNS до засобу визначення адрес доменів](/migration/#міграція-елементів-правил-dns-outbound-на-domain_resolver-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Див. [Дія маршрутизації](/configuration/route/rule_action/#tls_fragment) та [TLS](/configuration/shared/tls/).

**4**:

Нові параметри сертифікатів дають змогу керувати стандартним списком довірених сертифікатів X.509 центрів сертифікації.

Виправлено помилку, через яку Go неправильно зчитував довірені сертифікати Android із системного списку.

Ви також можете використовувати список Mozilla Included List або додавати довірені сертифікати самостійно.

Див. [Сертифікат](/configuration/certificate/).

**5**:

Див. [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Через труднощі з підтримкою для компіляції sing-box 1.12.0 потрібен щонайменше Go 1.23.

Для користувачів Windows 7 збірки для старих систем і надалі компілюються за допомогою Go 1.23 із виправленнями з [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Новий протокол AnyTLS покликаний маскувати характеристики трафіку TLS-проксі та має нову схему мультиплексування.

Див. [Вхідний обробник AnyTLS](/configuration/inbound/anytls/) та [Вихідний обробник AnyTLS](/configuration/outbound/anytls/).

**8**:

Див. [TLS](/configuration/shared/tls).

Тег збірки `with_ech` більше не потрібен і його видалено.

**9**:

Див. [Розпізнавання протоколів](/configuration/route/sniff/).

**10**:

Див. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` тепер усуває проблеми сумісності TUN із мостовими мережами Docker. Див. [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Тепер ви можете налаштувати `bind_interface`, `routing_mark` та `reuse_addr` у полях прослуховування.

Див. [Поля прослуховування](/configuration/shared/listen/).

**13**:

Служба DERP — це сервер Tailscale DERP, подібний до [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Див. [Служба DERP](/configuration/service/derp/).

**14**:

Служба Resolved імітує службу D-Bus systemd-resolved, щоб отримувати налаштування DNS від інших програм (наприклад, NetworkManager) і обробляти DNS-запити.

Див. [Служба Resolved](/configuration/service/resolved/) та [DNS-сервер Resolved](/configuration/dns/server/resolved/).

**15**:

Служба SSM API — це сервер із REST API для керування серверами Shadowsocks.

Див. [Служба SSM API](/configuration/service/ssm-api/).

**16**:

TUN тепер реалізує StosVPN від SideStore.

Див. [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Ми значно покращили продуктивність вхідного обробника TUN на платформах Apple, особливо в стеку gVisor.

Наведені нижче результати отримано за допомогою [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) на MacBook Pro із чипом M4.

| Версія | Стек | MTU | Вивантаження | Завантаження |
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

Ми досі маємо проблеми з оновленням програм sing-box в App Store та Play Store. Відновити їх у магазинах можна буде лише після того, як ми перепишемо їх і повторно надішлемо на перевірку. Тому після цього випуску ми більше не повторюватимемо це повідомлення, доки не зʼявиться нова інформація.

### 1.11.15

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.32

* Покращено продуктивність TUN на платформах Apple **1**
* Виправлення та покращення

**1**:

Ми значно покращили продуктивність вхідного обробника TUN на платформах Apple, особливо в стеку gVisor.

### 1.11.14

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.24

* Дозволено одночасне ввімкнення `tls_fragment` та `tls_record_fragment` **1**
* Також додано параметри фрагментації для клієнтської конфігурації TLS **2**
* Виправлення та покращення

**1**:

Лише для налагодження. Радимо вимкнути, якщо фрагментація записів працює.

Див. [Дія маршрутизації](/configuration/route/rule_action/#tls_fragment).

**2**:

Див. [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Додано підтримку адрес зворотної петлі для TUN **1**
* Додано підтримку кешування для ssm-api **2**
* Виправлення та покращення

**1**:

TUN тепер реалізує StosVPN від SideStore.

Див. [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Див. [Служба SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Відновлено відсутній параметр `home` для служби DERP **1**
* Виправлення та покращення

**1**:

Тепер ви можете обрати, що відображається на головній сторінці DERP, так само, як за допомогою прапорця `-home` у derper.

Див. [DERP](/configuration/service/derp/#home).

### 1.11.13

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.17

* Оновлено quic-go до v0.52.0
* Виправлення та покращення

#### 1.12.0-beta.15

* Додано службу DERP **1**
* Додано службу та DNS-сервер Resolved **2**
* Додано службу SSM API **3**
* Виправлення та покращення

**1**:

Служба DERP — це сервер Tailscale DERP, подібний до [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Див. [Служба DERP](/configuration/service/derp/).

**2**:

Служба Resolved імітує службу D-Bus systemd-resolved, щоб отримувати налаштування DNS від інших програм (наприклад, NetworkManager) і обробляти DNS-запити.

Див. [Служба Resolved](/configuration/service/resolved/) та [DNS-сервер Resolved](/configuration/dns/server/resolved/).

**3**:

Служба SSM API — це сервер із REST API для керування серверами Shadowsocks.

Див. [Служба SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.13

* Додано параметри маршрутизації для фрагментації записів TLS **1**
* Додано відсутній параметр `accept_routes` для Tailscale **2**
* Виправлення та покращення

**1**:

Див. [Дія маршрутизації](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Див. [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Додано параметри керування для прослуховувачів **1**
* Виправлення та покращення

**1**:

Тепер ви можете налаштувати `bind_interface`, `routing_mark` та `reuse_addr` у полях прослуховування.

Див. [Поля прослуховування](/configuration/shared/listen/).

### 1.11.10

* Знято позначку застарілості з вихідного обробника `block` **1**
* Виправлення та покращення

**1**:

Поки немає чим замінити вихідний обробник `block` у селекторах, ми вирішили тимчасово зняти позначку застарілості з вихідного обробника `block`.

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.9

* Оновлено quic-go до v0.51.0
* Виправлення та покращення

### 1.11.9

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.5

* Виправлення та покращення

### 1.11.8

* Покращено `auto_redirect` **1**
* Виправлення та покращення

**1**:

`auto_redirect` тепер усуває проблеми сумісності TUN із мостовими мережами Docker. Див. [TUN](/configuration/inbound/tun/#auto_redirect).

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.3

* Виправлення та покращення

### 1.11.7

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-beta.1

* Виправлення та покращення

**1**:

`auto_redirect` тепер усуває проблеми сумісності TUN із мостовими мережами Docker. Див. [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-alpha.19

* Оновлено gVisor до 20250319.0
* Виправлення та покращення

#### 1.12.0-alpha.18

* Додано підтримку шаблонів SNI із символами підстановки для вхідного обробника ShadowTLS **1**
* Виправлення та покращення

**1**:

Див. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Додано розпізнавання NTP **1**
* Виправлення та покращення

**1**:

Див. [Розпізнавання протоколів](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Змінено поведінку `domain_resolver` **1**
* Виправлення та покращення

**1**:

Якщо налаштовано лише один DNS-сервер, параметр `route.default_domain_resolver` або `outbound.domain_resolver` тепер можна не вказувати.

Див. [Поля підключення](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Виправлення та покращення

_Ми тимчасово не можемо оновлювати програми sing-box в App Store, оскільки рецензент помилково вирішив, що ми порушили правила (користувачів TestFlight це не стосується)._

#### 1.12.0-alpha.13

* DNS-сервер `predefined` перетворено на дію правила DNS **1**
* Виправлення та покращення

**1**:

Див. [Дія правила DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Виправлення та покращення

#### 1.12.0-alpha.11

* Виправлення та покращення

#### 1.12.0-alpha.10

* Додано протокол AnyTLS **1**
* Удосконалено дію маршрутизації `resolve` **2**
* Здійснено перехід на реалізацію ECH зі стандартної бібліотеки **3**
* Виправлення та покращення

**1**:

Новий протокол AnyTLS покликаний маскувати характеристики трафіку TLS-проксі та має нову схему мультиплексування.

Див. [Вхідний обробник AnyTLS](/configuration/inbound/anytls/) та [Вихідний обробник AnyTLS](/configuration/outbound/anytls/).

**2**:

Дія маршрутизації `resolve` тепер приймає `disable_cache` та інші параметри, як і дії маршрутизації DNS. Див. [Дія маршрутизації](/configuration/route/rule_action).

**3**:

Див. [TLS](/configuration/shared/tls).

Тег збірки `with_ech` більше не потрібен і його видалено.

#### 1.12.0-alpha.7

* Додано DNS-сервер Tailscale **1**
* Виправлення та покращення

**1**:

Див. [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Додано кінцеву точку Tailscale **1**
* Припинено підтримку go1.22 **2**
* Виправлення та покращення

**1**:

Див. [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Через труднощі з підтримкою для компіляції sing-box 1.12.0 потрібен щонайменше Go 1.23.

Для користувачів Windows 7 збірки для старих систем і надалі компілюються за допомогою Go 1.23 із виправленнями з [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Виправлення та покращення

_Ця версія замінює 1.11.2, оскільки через помилку в процесі безперервної інтеграції було опубліковано неправильні виконувані файли._

#### 1.12.0-alpha.5

* Виправлення та покращення

### 1.11.1

* Виправлення та покращення

#### 1.12.0-alpha.2

* Оновлено quic-go до v0.49.0
* Виправлення та покращення

#### 1.12.0-alpha.1

* Перероблено DNS-сервери **1**
* Додано параметри засобу визначення адрес доменів**2**
* Додано параметри маршрутизації для фрагментації TLS **3**
* Додано параметри сертифікатів **4**

**1**:

DNS-сервери було перероблено для кращої продуктивності та масштабованості.

Див. [DNS-сервер](/configuration/dns/server/).

Вказівки з міграції див. у розділі [Перехід на нові формати DNS-серверів](/migration/#міграція-на-нові-формати-dns-серверів-migrate-to-new-dns-server-formats).

Підтримку старих форматів буде вилучено в sing-box 1.14.0.

**2**:

Правила DNS з елементом `outbound` оголошено застарілими. Їх можна замінити новим параметром `domain_resolver`.

Див. [Поля підключення](/configuration/shared/dial/#domain_resolver) та [Маршрутизація](/configuration/route/#default_domain_resolver).

Вказівки з міграції див. у розділі [Перехід від елементів outbound у правилах DNS до засобу визначення адрес доменів](/migration/#міграція-елементів-правил-dns-outbound-на-domain_resolver-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Нові параметри маршрутизації дають змогу фрагментувати повідомлення рукостискання TLS для обходу брандмауерів.

Ця функція призначена для обходу простих брандмауерів, які **зіставляють незашифрований вміст пакетів зі зразками**. Не слід використовувати її для обходу реальних систем цензури.

Оскільки цю функцію не оптимізовано для високої продуктивності, застосовуйте її лише до імен серверів, про блокування яких відомо напевно. Не вмикайте її для всіх зʼєднань.

Див. [Дія маршрутизації](/configuration/route/rule_action/#tls_fragment).

**4**:

Нові параметри сертифікатів дають змогу керувати стандартним списком довірених сертифікатів X.509 центрів сертифікації.

Виправлено помилку, через яку Go неправильно зчитував довірені сертифікати Android із системного списку.

Ви також можете використовувати список Mozilla Included List або додавати довірені сертифікати самостійно.

Див. [Сертифікат](/configuration/certificate/).

### 1.11.0

Основні зміни з версії 1.10

* Представлено дії правил **1**
* Покращено сумісність TUN **3**
* Параметри маршрутизації обʼєднано з діями маршрутизації **4**
* Додано елементи правил `network_type`, `network_is_expensive` та `network_is_constrainted` **5**
* Додано можливість встановлювати зʼєднання через кілька мереж **6**
* Додано параметр DNS `cache_capacity` **7**
* Додано параметри маршрутизації `override_address` та `override_port` **8**
* Вихідний обробник WireGuard перетворено на кінцеву точку **9**
* Додано підтримку UDP GSO для WireGuard
* Реалізовано адаптивне ввімкнення GSO **10**
* Додано параметр маршрутизації для налаштування тайм-ауту UDP **11**
* Додано нові параметри маскування для Hysteria2 **12**
* Додано команду `rule-set merge`
* Додано підтримку періодичної зміни портів для Hysteria2 **13**
* Змінено поведінку `ignore_client_bandwidth` у Hysteria2 **14**

**1**:

Нові дії правил замінюють застарілі поля вхідних обробників і спеціальних вихідних обробників. Їх можна використовувати для попереднього зіставлення **2**.

Див. [Правило](/configuration/route/rule/), [Дія правила](/configuration/route/rule_action/), [Правило DNS](/configuration/dns/rule/) та [Дія правила DNS](/configuration/dns/rule_action/).

Вказівки з міграції див. у розділах [Перехід від застарілих спеціальних вихідних обробників до дій правил](/migration/#міграція-застарілих-спеціальних-вихідних-на-дії-правил-migrate-legacy-special-outbounds-to-rule-actions), [Перенесення застарілих полів вхідних обробників до дій правил](/migration/#міграція-застарілих-полів-вхідних-на-дії-правил-migrate-legacy-inbound-fields-to-rule-actions) та [Перенесення застарілих параметрів маршрутизації DNS до дій правил](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Принцип роботи подібний до попереднього зіставлення в Surge.

Зокрема, для кращої сумісності TUN нові дії правил дають змогу відхиляти зʼєднання ще до їх встановлення, надсилаючи TCP RST для TCP-зʼєднань або повідомлення ICMP про недоступність порту для UDP-пакетів.

Див. [Дія правила](/configuration/route/rule_action/).

**3**:

Якщо для TUN увімкнено стек `gvisor` і встановити вихідне зʼєднання не вдалося, то навіть для запиту, який пройшов маршрутизацію, вхідне зʼєднання можна не встановлювати. У відповідь надсилається TCP RST.

**4**:

Параметри маршрутизації в діях маршрутизації DNS більше не вважаються застарілими. Див. [Дія маршрутизації DNS](/configuration/dns/rule_action/).

Параметри `udp_disable_domain_unmapping` і `udp_connect` тепер також можна налаштовувати в дії маршрутизації. Див. [Дія маршрутизації](/configuration/route/rule_action/).

**5**:

У графічних клієнтах нові елементи правил маршрутизації дають змогу визначати тип мережі (Wi-Fi, стільникова тощо), а також перевіряти, чи вважається мережа тарифікованою та чи ввімкнено режим економії даних.

Див. [Правило маршрутизації](/configuration/route/rule/), [Правило маршрутизації DNS](/configuration/dns/rule/) та [Автономне правило](/configuration/rule-set/headless-rule/).

**6**:

Принцип роботи подібний до стратегії Surge.

Нові параметри дають змогу встановлювати зʼєднання через кілька мережевих інтерфейсів, надавати перевагу певному типу інтерфейсу або використовувати лише його, а також налаштовувати час очікування перед переходом на інші інтерфейси.

Див. [Поля підключення](/configuration/shared/dial/#network_strategy), [Дія правила](/configuration/route/rule_action/#network_strategy) та [Маршрутизація](/configuration/route/#default_network_strategy).

**7**:

Див. [DNS](/configuration/dns/#cache_capacity).

**8**:

Див. [Дія правила](/configuration/route/rule_action/#override_address) та [Перенесення полів перевизначення адреси призначення до параметрів маршрутизації](/migration/#міграція-полів-перевизначення-призначення-на-параметри-маршруту-migrate-destination-override-fields-to-route-options).

**9**:

Нова кінцева точка WireGuard поєднує можливості вхідного та вихідного обробників. Старий вихідний обробник буде вилучено в sing-box 1.13.0.

Див. [Кінцева точка](/configuration/endpoint/), [Кінцева точка WireGuard](/configuration/endpoint/wireguard/) та [Перенесення полів вихідного обробника WireGuard до параметрів маршрутизації](/migration/#міграція-вихідного-wireguard-на-кінцеву-точку-migrate-wireguard-outbound-to-endpoint).

**10**:

Для вихідного обробника та кінцевої точки WireGuard автоматично вмикатиметься GSO, якщо ця функція доступна. Див. [Вихідний обробник WireGuard](/configuration/outbound/wireguard/#gso).

Для TUN підтримку GSO вилучено. Див. [Застарілі функції](/deprecated/#параметр-gso-в-tun-gso-option-in-tun).

**11**:

Див. [Дія правила](/configuration/route/rule_action/#udp_timeout).

**12**:

Див. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Див. [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Якщо задано `up_mbps` та `down_mbps`, параметр `ignore_client_bandwidth` натомість забороняє клієнтам використовувати алгоритм керування перевантаженням BBR.

### 1.10.7

* Виправлення та покращення

#### 1.11.0-beta.20

* Змінено поведінку `ignore_client_bandwidth` у Hysteria2 **1**
* Виправлення та покращення

**1**:

Якщо задано `up_mbps` та `down_mbps`, параметр `ignore_client_bandwidth` натомість забороняє клієнтам використовувати алгоритм керування перевантаженням BBR.

Див. [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Додано підтримку періодичної зміни портів для Hysteria2 **1**
* Виправлення та покращення

**1**:

Див. [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Додано можливість включати в маршрути набори адрес для маршрутизації та винятків **1**
* Виправлення та покращення

**1**:

Якщо `auto_redirect` не ввімкнено, `route[_exclude]_address_set` додається безпосередньо до маршрутів TUN (еквівалентно `route[_exclude]_address`).

Зверніть увагу, що ця функція **не працює в графічному клієнті для Android**, оскільки служба VpnService в Android не може обробляти велику кількість маршрутів (DeadSystemException). У всіх клієнтах командного рядка й на платформах Apple вона працює належним чином.

Див. [route_address_set](/configuration/inbound/tun/#route_address_set) та [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Додано команду `rule-set merge`
* Виправлення та покращення

#### 1.11.0-beta.3

* Додано нові параметри маскування для Hysteria2 **1**
* Виправлення та покращення

**1**:

Див. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Оновлено quic-go до v0.48.2
* Виправлення та покращення

#### 1.11.0-alpha.22

* Додано параметр маршрутизації для налаштування тайм-ауту UDP **1**
* Виправлення та покращення

**1**:

Див. [Дія правила](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Додано підтримку UDP GSO для WireGuard
* Реалізовано адаптивне ввімкнення GSO **1**

**1**:

Для вихідного обробника та кінцевої точки WireGuard автоматично вмикатиметься GSO, якщо ця функція доступна. Див. [Вихідний обробник WireGuard](/configuration/outbound/wireguard/#gso).

Для TUN підтримку GSO вилучено. Див. [Застарілі функції](/deprecated/#параметр-gso-в-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Вихідний обробник WireGuard перетворено на кінцеву точку **1**
* Виправлення та покращення

**1**:

Нова кінцева точка WireGuard поєднує можливості вхідного та вихідного обробників. Старий вихідний обробник буде вилучено в sing-box 1.13.0.

Див. [Кінцева точка](/configuration/endpoint/), [Кінцева точка WireGuard](/configuration/endpoint/wireguard/) та [Перенесення полів вихідного обробника WireGuard до параметрів маршрутизації](/migration/#міграція-вихідного-wireguard-на-кінцеву-точку-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Додано попередження про застарілі функції
* Виправлено проксіювання зʼєднань WebSocket у вхідних обробниках HTTP та mixed
* Виправлення та покращення

#### 1.11.0-alpha.18

* Виправлення та покращення

#### 1.11.0-alpha.16

* Додано параметр DNS `cache_capacity` **1**
* Додано параметри маршрутизації `override_address` та `override_port` **2**
* Виправлення та покращення

**1**:

Див. [DNS](/configuration/dns/#cache_capacity).

**2**:

Див. [Дія правила](/configuration/route/rule_action/#override_address) та [Перенесення полів перевизначення адреси призначення до параметрів маршрутизації](/migration/#міграція-полів-перевизначення-призначення-на-параметри-маршруту-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Покращено встановлення зʼєднань через кілька мереж **1**
* Виправлення та покращення

**1**:

Нові параметри дають змогу гнучко налаштовувати стратегію вибору мережі.

Див. [Поля підключення](/configuration/shared/dial/#network_strategy), [Дія правила](/configuration/route/rule_action/#network_strategy) та [Маршрутизація](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Додано можливість встановлювати зʼєднання через кілька мереж **1**
* Виправлення та покращення

**1**:

Принцип роботи подібний до стратегії Surge.

Нові параметри дають змогу встановлювати зʼєднання через кілька мережевих інтерфейсів, надавати перевагу певному типу інтерфейсу або використовувати лише його, а також налаштовувати час очікування перед переходом на інші інтерфейси.

Див. [Поля підключення](/configuration/shared/dial/#network_strategy), [Дія правила](/configuration/route/rule_action/#network_strategy) та [Маршрутизація](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Виправлення та покращення

#### 1.11.0-alpha.12

* Параметри маршрутизації обʼєднано з діями маршрутизації **1**
* Додано елементи правил `network_type`, `network_is_expensive` та `network_is_constrainted` **2**
* Виправлення та покращення

**1**:

Параметри маршрутизації в діях маршрутизації DNS більше не вважаються застарілими. Див. [Дія маршрутизації DNS](/configuration/dns/rule_action/).

Параметри `udp_disable_domain_unmapping` і `udp_connect` тепер також можна налаштовувати в дії маршрутизації. Див. [Дія маршрутизації](/configuration/route/rule_action/).

**2**:

У графічних клієнтах нові елементи правил маршрутизації дають змогу визначати тип мережі (Wi-Fi, стільникова тощо), а також перевіряти, чи вважається мережа тарифікованою та чи ввімкнено режим економії даних.

Див. [Правило маршрутизації](/configuration/route/rule/), [Правило маршрутизації DNS](/configuration/dns/rule/) та [Автономне правило](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Покращено сумісність TUN **1**
* Виправлення та покращення

**1**:

Якщо для TUN увімкнено стек `gvisor` і встановити вихідне зʼєднання не вдалося, то навіть для запиту, який пройшов маршрутизацію, вхідне зʼєднання можна не встановлювати. У відповідь надсилається TCP RST.

#### 1.11.0-alpha.7

* Представлено дії правил **1**

**1**:

Нові дії правил замінюють застарілі поля вхідних обробників і спеціальних вихідних обробників. Їх можна використовувати для попереднього зіставлення **2**.

Див. [Правило](/configuration/route/rule/), [Дія правила](/configuration/route/rule_action/), [Правило DNS](/configuration/dns/rule/) та [Дія правила DNS](/configuration/dns/rule_action/).

Вказівки з міграції див. у розділах [Перехід від застарілих спеціальних вихідних обробників до дій правил](/migration/#міграція-застарілих-спеціальних-вихідних-на-дії-правил-migrate-legacy-special-outbounds-to-rule-actions), [Перенесення застарілих полів вхідних обробників до дій правил](/migration/#міграція-застарілих-полів-вхідних-на-дії-правил-migrate-legacy-inbound-fields-to-rule-actions) та [Перенесення застарілих параметрів маршрутизації DNS до дій правил](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Принцип роботи подібний до попереднього зіставлення в Surge.

Зокрема, для кращої сумісності TUN нові дії правил дають змогу відхиляти зʼєднання ще до їх встановлення, надсилаючи TCP RST для TCP-зʼєднань або повідомлення ICMP про недоступність порту для UDP-пакетів.

Див. [Дія правила](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Оновлено quic-go до v0.48.1
* Виправлено налаштування шлюзу для TUN
* Виправлення та покращення

#### 1.11.0-alpha.2

* Додано попередження про використання застарілих функцій
* Виправлення та покращення

#### 1.11.0-alpha.1

* Оновлено quic-go до v0.48.0
* Виправлення та покращення

### 1.10.1

* Виправлення та покращення

### 1.10.0

Основні зміни з версії 1.9

* Представлено автоматичне перенаправлення **1**
* Додано підтримку AdGuard DNS Filter **2**
* Обʼєднано поля адрес TUN **3**
* Додано можливість налаштовувати `auto-route` і `auto-redirect` **4**
* Припинено підтримку go1.18 і go1.19 **5**
* Додано підтримку завершальних ком у конфігурації JSON
* Удосконалено засоби розпізнавання протоколів **6**
* Додано новий тип набору правил `inline` **7**
* Додано параметри керування доступом до Clash API **8**
* Додано елемент правила `rule_set_ip_cidr_accept_empty` для фільтрації адрес DNS **9**
* Додано підтримку автоматичного перезавантаження локальних наборів правил
* Оновлено спосіб використання fsnotify **10**
* У команді `rule-set match` додано підтримку IP-адрес
* Додано команду `rule-set decompile`
* Додано елемент правила `process_path_regex`
* Оновлено uTLS до v1.6.7 **11**
* Оптимізовано використання памʼяті наборами правил **12**

**1**:

Завдяки новій функції автоматичного перенаправлення TUN може автоматично налаштовувати перенаправлення зʼєднань для підвищення продуктивності проксі.

Якщо ввімкнено автоматичне перенаправлення, нові параметри наборів адрес маршрутизації дають змогу автоматично додавати до брандмауера правила з указаного набору для IP-адрес призначення у форматі CIDR.

Трафік до вказаних або, навпаки, до всіх інших адрес призначення оминатиме маршрути sing-box для підвищення продуктивності (наприклад, щоб зберегти апаратне прискорення обробки прямого трафіку на маршрутизаторі).

Див. [TUN](/configuration/inbound/tun).

**2**:

Нова функція дає змогу використовувати списки AdGuard DNS Filter у sing-box без AdGuard Home.

Див. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Див. [Міграція](/migration/#обʼєднання-адресних-полів-tun-tun-address-fields-are-merged).

**4**:

Див. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) та [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Через труднощі з підтримкою для компіляції sing-box 1.10.0 потрібен щонайменше Go 1.20.

**6**:

Додано розпізнавання протоколів BitTorrent, DTLS, RDP та SSH.

Засіб розпізнавання QUIC тепер коректно видобуває імʼя сервера із запитів Chromium і розпізнає поширені клієнти QUIC, зокрема Chromium, Safari, Firefox і quic-go (включно з uquic, що маскується під Chrome).

**7**:

Новий тип [набору правил](/configuration/rule-set/) inline, який також став стандартним, дає змогу записувати автономні правила безпосередньо в конфігурації без створення окремого файлу набору правил.

**8**:

Нові параметри керування доступом дають змогу дозволити панелям керування Clash звертатися до Clash API у локальній мережі, а також вручну обмежити перелік вебсайтів, яким дозволено доступ до API.

Див. [Clash API](/configuration/experimental/clash-api/).

**9**:

Див. [Правило DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

Тепер sing-box коректно використовує fsnotify й не припиняє відстежувати цільовий файл, якщо його видалено або створено заново шляхом перейменування (наприклад, командою `mv`).

Це стосується всіх параметрів шляху з підтримкою перезавантаження, зокрема `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` та `rule_set.path`.

**11**:

Деякі застарілі відбитки Chrome вилучено. Замість них використовуватиметься відбиток chrome. Див. [uTLS](/configuration/shared/tls#utls).

**12**:

Див. [Вихідний формат](/configuration/rule-set/source-format/#version).

### 1.9.7

* Виправлення та покращення

#### 1.10.0-beta.11

* Оновлено uTLS до v1.6.7 **1**

**1**:

Деякі застарілі відбитки Chrome вилучено. Замість них використовуватиметься відбиток chrome. Див. [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Додано елемент правила `process_path_regex`
* Виправлення та покращення

_Автономні версії sing-box для macOS (>=1.9.5/<1.10.0-beta.11) тепер не запускаються й не повідомляють про помилку. Для запуску потрібно вручну надати системному розширенню дозвіл **«Повний доступ до диска»**. Імовірно, це повʼязано зі зміною політики безпеки Apple. У наступних версіях ми повідомлятимемо користувачів про це._

### 1.9.6

* Виправлення та покращення

### 1.9.5

* Оновлено quic-go до v0.47.0
* Виправлено помилку, через яку під час прямого підключення не визначалася адреса домену
* Якщо отримано порожній кеш DNS, тепер коректно повертається помилка
* Виправлено збірку з go1.23
* Виправлено розпізнавання протоколів у потоках даних
* Виправлено некоректне перенаправлення в clash-api
* Усунено витік каналів подій WireGuard
* Виправлено втрату граничного часу читання в кешованих зʼєднаннях
* Виправлено помилку, через яку у Windows відʼєднаний інтерфейс обирався як стандартний
* Оновлено ідентифікатори пакетів клієнтів для платформ Apple **1**

**1**:

Див. [Міграція](/migration/#зміна-bundle-identifier-у-клієнтах-для-платформ-apple-bundle-identifier-updates-in-apple-platform-clients).

Ми ще працюємо над поверненням усіх програм sing-box до App Store. Плануємо завершити цей процес протягом тижня (SFI уже доступна в App Store, а решта програм — у TestFlight).

#### 1.10.0-beta.8

* Виправлення та покращення

_Завдяки допомозі одного з користувачів інтернету ми повертаємо програми sing-box до App Store. Плануємо завершити цей процес протягом місяця (TestFlight уже доступний)._

#### 1.10.0-beta.7

* Оновлено quic-go до v0.47.0
* Виправлення та покращення

#### 1.10.0-beta.6

* Додано розпізнавання RDP
* Виправлення та покращення

#### 1.10.0-beta.5

* Додано підтримку PNA для [Clash API](/configuration/experimental/clash-api/)
* Виправлення та покращення

#### 1.10.0-beta.3

* Додано розпізнавання SSH
* Виправлення та покращення

#### 1.10.0-beta.2

* Зібрано з go1.23
* Виправлення та покращення

### 1.9.4

* Оновлено quic-go до v0.46.0
* Оновлено алгоритм керування перевантаженням BBR у Hysteria2
* Додано фільтрацію ipv4hint та ipv6hint у записах HTTPS відповідно до стратегії визначення адрес доменів
* Усунено аварійне завершення роботи в Android під час використання правил для процесів
* Виправлено помилку, через яку правила фільтрації адрес приймали запити, що не стосувалися IP-адрес
* Виправлено роботу UDP-сервера в багатокористувацьких вхідних обробниках Shadowsocks AEAD
* Виправлено стандартний список протоколів для узгодження в транспорті QUIC для V2Ray
* Виправлено стандартне значення верхньої межі діапазону портів у параметрах конфігурації
* Виправлено скидання транспортів V2Ray
* Усунено паніку під час генерації набору правил із повторюваними ключами для `domain_suffix`
* Усунено витік UDP-зʼєднань під час розпізнавання протоколів
* Виправлення та покращення

_Через проблеми з нашим обліковим записом розробника Apple тимчасово неможливо завантажувати й оновлювати програми sing-box на платформах Apple. Якщо ваша компанія чи організація готова допомогти нам повернутися до App Store, [звʼяжіться з нами](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Оновлено quic-go до v0.46.0
* Виправлення та покращення

#### 1.10.0-alpha.25

* Додано підтримку AdGuard DNS Filter **1**

**1**:

Нова функція дає змогу використовувати списки AdGuard DNS Filter у sing-box без AdGuard Home.

Див. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Додано підтримку Chromium у засобі розпізнавання QUIC
* Додано визначення типу клієнта під час розпізнавання QUIC **1**
* Виправлення та покращення

**1**:

Засіб розпізнавання QUIC тепер коректно видобуває імʼя сервера із запитів Chromium і розпізнає поширені клієнти QUIC, зокрема Chromium, Safari, Firefox і quic-go (включно з uquic, що маскується під Chrome).

Див. [Розпізнавання протоколів](/configuration/route/sniff/) та [Правило маршрутизації](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Оптимізовано використання памʼяті наборами правил **1**
* Виправлення та покращення

**1**:

Див. [Вихідний формат](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Додано розпізнавання DTLS
* Виправлення та покращення

#### 1.10.0-alpha.19

* Додано команду `rule-set decompile`
* У команді `rule-set match` додано підтримку IP-адрес
* Виправлення та покращення

#### 1.10.0-alpha.18

* Додано новий тип набору правил `inline` **1**
* Додано підтримку автоматичного перезавантаження локальних наборів правил
* Оновлено спосіб використання fsnotify **2**
* Виправлення та покращення

**1**:

Новий тип [набору правил](/configuration/rule-set/) inline, який також став стандартним, дає змогу записувати автономні правила безпосередньо в конфігурації без створення окремого файлу набору правил.

**2**:

Тепер sing-box коректно використовує fsnotify й не припиняє відстежувати цільовий файл, якщо його видалено або створено заново шляхом перейменування (наприклад, командою `mv`).

Це стосується всіх параметрів шляху з підтримкою перезавантаження, зокрема `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` та `rule_set.path`.

#### 1.10.0-alpha.17

* Дещо хаотичні зміни **1**
* Перейменовано елементи правил `rule_set_ipcidr_match_source` **2**
* Додано елемент правила `rule_set_ip_cidr_accept_empty` для фільтрації адрес DNS **3**
* Оновлено quic-go до v0.45.1
* Виправлення та покращення

**1**:

У цій версії дещо може не працювати. Просимо повідомляти про всі виявлені проблеми.

**2**:

Елементи правил маршрутизації та DNS `rule_set_ipcidr_match_source` перейменовано на `rule_set_ip_cidr_match_source`. Стару назву буде вилучено в sing-box 1.11.0.

**3**:

Див. [Правило DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Додано можливість налаштовувати `auto-route` і `auto-redirect` **1**
* Виправлення та покращення

**1**:

Див. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) та [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Обʼєднано поля адрес TUN **1**
* Додано підтримку наборів адрес маршрутизації для автоматичного перенаправлення **2**

**1**:

Див. [Міграція](/migration/#обʼєднання-адресних-полів-tun-tun-address-fields-are-merged).

**2**:

Нова функція дасть змогу автоматично додавати до брандмауера правила з указаних наборів для IP-адрес призначення у форматі CIDR.

Трафік до вказаних або, навпаки, до всіх інших адрес призначення оминатиме маршрути sing-box для підвищення продуктивності (наприклад, щоб зберегти апаратне прискорення обробки прямого трафіку на маршрутизаторі).

Див. [route_address_set](/configuration/inbound/tun/#route_address_set) та [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Виправлено некоректне налаштування ланцюжка forward у nftables під час автоматичного перенаправлення
* Виправлення та покращення

### 1.9.3

* Виправлення та покращення

#### 1.10.0-alpha.10

* Виправлення та покращення

### 1.9.2

* Виправлення та покращення

#### 1.10.0-alpha.8

* Припинено підтримку go1.18 і go1.19 **1**
* Оновлено quic-go до v0.45.0
* Оновлено алгоритм керування перевантаженням BBR у Hysteria2
* Виправлення та покращення

**1**:

Через труднощі з підтримкою для компіляції sing-box 1.10.0 потрібен щонайменше Go 1.20.

### 1.9.1

* Виправлення та покращення

#### 1.10.0-alpha.7

* Виправлення та покращення

#### 1.10.0-alpha.5

* Покращено автоматичне перенаправлення **1**

**1**:

Додано підтримку nftables і перехоплення DNS-запитів.

Вхідні обробники TUN із `auto_route` та `auto_redirect` тепер працюють на маршрутизаторах належним чином **без ручного втручання**.

#### 1.10.0-alpha.4

* Виправлено автоматичне перенаправлення **1**
* Покращено автоматичну маршрутизацію в Linux **2**

**1**:

Вхідні обробники TUN із `auto_route` та `auto_redirect` тепер працюють на маршрутизаторах належним чином.

**2**:

Вхідні обробники TUN із `auto_route` та `strict_route` тепер працюють належним чином на маршрутизаторах і серверах, однак потрібно оновити конфігурації, у яких використовується [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Автоматичне перенаправлення перенесено до TUN **1**
* Виправлення та покращення

**1**:

Додано підтримку Linux.

Див. [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Додано підтримку завершальних ком у конфігурації JSON
* Додано базову підтримку автоматичного перенаправлення для Android **1**
* Додано розпізнавання BitTorrent **2**

**1**:

Ця функція дає змогу використовувати вхідний обробник redirect у клієнті sing-box для Android й автоматично налаштовує перенаправлення TCP-трафіку IPv4 за допомогою su.

Можливо, це полегшить симптоми в декого з людей з ОКР, які вважають, що redirect дає змогу суттєво заощаджувати заряд акумулятора порівняно із системним HTTP-проксі.

Див. [Перенаправлення](/configuration/inbound/redirect/).

**2**:

Див. [Розпізнавання протоколів](/configuration/route/sniff/).

### 1.9.0

* Виправлення та покращення

Основні зміни з версії 1.8

* Змінено поведінку `domain_suffix` **1**
* Змінено формат `process_path` у Windows **2**
* Додано елементи правил DNS для фільтрації адрес **3**
* Додано підтримку параметрів DNS `client-subnet` **4**
* Додано підтримку кешування відхилених відповідей DNS **5**
* Додано параметри `bypass_domain` і `search_domain` для системного HTTP-проксі **6**
* Відновлено відсутній елемент `rule_set_ipcidr_match_source` у правилах DNS **7**
* Додано обробку подій керування живленням у Windows
* Для DNS-транспорту fake-ip кеш тепер завжди вимкнено, якщо вимкнено `dns.independent_cache`
* Покращено обробку усічених відповідей DNS
* Оновлено протокол Hysteria
* Оновлено quic-go до v0.43.1
* Оновлено gVisor до 20240422.0
* Додано заходи для зменшення ризику атак TunnelVision **8**

**1**:

Див. [Міграція](/migration/#зміна-поведінки-domain_suffix-domain_suffix-behavior-update).

**2**:

Див. [Міграція](/migration/#зміна-формату-process_path-у-windows-process_path-format-update-on-windows).

**3**:

Нова функція DNS дає змогу точніше визначати, для яких китайських сайтів оминати проксі, завдяки **витокам DNS-запитів**. Якщо користуєтеся цим способом, не використовуйте незашифрований локальний DNS.

Див. [Застарілі поля фільтрації адрес](/configuration/dns/rule#застарілі-поля-фільтрації-адрес-legacy-address-filter-fields).

Оновлено [приклад конфігурації клієнта](/manual/proxy/client#обхід-проксі-для-трафіку-користувачів-у-китаї-traffic-bypass-usage-for-chinese-users).

**4**:

Див. [DNS](/configuration/dns), [DNS-сервер](/configuration/dns/server) та [Правила DNS](/configuration/dns/rule).

Оскільки ця функція усуває витік DNS-запитів у випадку, описаному в `alpha.1`, ми оновили [приклад конфігурації клієнта](/manual/proxy/client#обхід-проксі-для-трафіку-користувачів-у-китаї-traffic-bypass-usage-for-chinese-users).

**5**:

Нова функція дає змогу зберігати в кеші результати перевірок за [застарілими полями фільтрації адрес](/configuration/dns/rule/#застарілі-поля-фільтрації-адрес-legacy-address-filter-fields) до закінчення строку їхньої дії.

**6**:

Див. опис вхідного обробника [TUN](/configuration/inbound/tun).

**7**:

Див. [Правило DNS](/configuration/dns/rule/).

**8**:

Див. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Виправлення та покращення

#### 1.9.0-rc.20

* Підвищено пріоритет `*_route_address` під час автоматичної маршрутизації в Linux
* Виправлено роботу `*_route_address` під час автоматичної маршрутизації в Darwin

#### 1.8.14

* Усунено паніку в Hysteria2
* Виправлення та покращення

#### 1.9.0-rc.18

* Додано підтримку власного префікса в параметрах підмережі клієнта EDNS0
* Усунено аварійне завершення роботи Hysteria2
* Усунено пошкодження даних `store_rdrc`
* Оновлено quic-go до v0.43.1
* Виправлення та покращення

#### 1.9.0-rc.16

* Додано заходи для зменшення ризику атак TunnelVision **1**
* Виправлення та покращення

**1**:

Див. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Виправлення та покращення

#### 1.8.13

* Виправлено зіставлення адрес fake-ip
* Виправлення та покращення

#### 1.9.0-rc.14

* Виправлення та покращення

#### 1.9.0-rc.13

* Оновлено протокол Hysteria
* Оновлено quic-go до v0.43.0
* Оновлено gVisor до 20240422.0
* Виправлення та покращення

#### 1.8.12

* Тепер у нас є офіційні репозиторії APT і DNF **1**
* Виправлено MTU пакетів для протоколів на основі QUIC
* Виправлення та покращення

**1**:

Доступні стабільні та бета-версії. Див. <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Виправлення та покращення

#### 1.8.11

* Виправлення та покращення

#### 1.8.10

* Виправлення та покращення

#### 1.9.0-beta.17

* Оновлено `quic-go` до v0.42.0
* Виправлення та покращення

#### 1.9.0-beta.16

* Виправлення та покращення

_Apple тимчасово заблокувала розповсюдження наших програм через TestFlight (можливо, через надто велику кількість бета-версій). Наразі неможливо приєднатися до тестування, встановити чи оновити бета-версію програми sing-box. Просимо зачекати, доки питання буде вирішено._

#### 1.9.0-beta.14

* Оновлено gVisor до 20240212.0-65-g71212d503
* Виправлення та покращення

#### 1.8.9

* Виправлення та покращення

#### 1.8.8

* Виправлення та покращення

#### 1.9.0-beta.7

* Виправлення та покращення

#### 1.9.0-beta.6

* Виправлено роботу елементів правил DNS для фільтрації адрес **1**
* Виправлено помилку, через яку вихідний обробник DNS повертав хибні дані
* Виправлення та покращення

**1**:

Виправлено помилку, через яку за певних обставин правило DNS із фільтрацією адрес помилково відхилялося. Якщо ви ввімкнули `store_rdrc` для збереження результатів, варто очистити файл кешу.

#### 1.8.7

* Виправлення та покращення

#### 1.9.0-alpha.15

* Виправлення та покращення

#### 1.9.0-alpha.14

* Покращено обробку усічених відповідей DNS
* Виправлення та покращення

#### 1.9.0-alpha.13

* Виправлення та покращення

#### 1.8.6

* Виправлення та покращення

#### 1.9.0-alpha.12

* Додано обробку подій керування живленням у Windows
* Для DNS-транспорту fake-ip кеш тепер завжди вимкнено, якщо вимкнено `dns.independent_cache`
* Виправлення та покращення

#### 1.9.0-alpha.11

* Відновлено відсутній елемент `rule_set_ipcidr_match_source` у правилах DNS **1**
* Виправлення та покращення

**1**:

Див. [Правило DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Додано параметри `bypass_domain` і `search_domain` для системного HTTP-проксі **1**
* Виправлення та покращення

**1**:

Див. опис вхідного обробника [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Додано підтримку кешування відхилених відповідей DNS **1**
* Виправлення та покращення

**1**:

Нова функція дає змогу зберігати в кеші результати перевірок за [застарілими полями фільтрації адрес](/configuration/dns/rule/#застарілі-поля-фільтрації-адрес-legacy-address-filter-fields) до закінчення строку їхньої дії.

#### 1.9.0-alpha.7

* Оновлено gVisor до 20240206.0
* Виправлення та покращення

#### 1.9.0-alpha.6

* Виправлення та покращення

#### 1.9.0-alpha.3

* Оновлено `quic-go` до v0.41.0
* Виправлення та покращення

#### 1.9.0-alpha.2

* Додано підтримку параметрів DNS `client-subnet` **1**
* Виправлення та покращення

**1**:

Див. [DNS](/configuration/dns), [DNS-сервер](/configuration/dns/server) та [Правила DNS](/configuration/dns/rule).

Оскільки ця функція усуває витік DNS-запитів у випадку, описаному в `alpha.1`, ми оновили [приклад конфігурації клієнта](/manual/proxy/client#обхід-проксі-для-трафіку-користувачів-у-китаї-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Змінено поведінку `domain_suffix` **1**
* Змінено формат `process_path` у Windows **2**
* Додано елементи правил DNS для фільтрації адрес **3**

**1**:

Див. [Міграція](/migration/#зміна-поведінки-domain_suffix-domain_suffix-behavior-update).

**2**:

Див. [Міграція](/migration/#зміна-формату-process_path-у-windows-process_path-format-update-on-windows).

**3**:

Нова функція DNS дає змогу точніше визначати, для яких китайських сайтів оминати проксі, завдяки **витокам DNS-запитів**. Якщо користуєтеся цим способом, не використовуйте незашифрований локальний DNS.

Див. [Застарілі поля фільтрації адрес](/configuration/dns/rule#застарілі-поля-фільтрації-адрес-legacy-address-filter-fields).

Оновлено [приклад конфігурації клієнта](/manual/proxy/client#обхід-проксі-для-трафіку-користувачів-у-китаї-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Виправлення та покращення

#### 1.8.4

* Виправлення та покращення

#### 1.8.2

* Виправлення та покращення

#### 1.8.1

* Виправлення та покращення

### 1.8.0

* Виправлення та покращення

Основні зміни з версії 1.7

* Налаштування файлу кешу перенесено з Clash API до окремого розділу **1**
* Представлено [набір правил](/configuration/rule-set/) **2**
* Додано команди `sing-box geoip`, `sing-box geosite` та `sing-box rule-set` **3**
* Дозволено вкладені логічні правила **4**
* Правила `source_ip_is_private` та `ip_is_private` стали незалежними **5**
* До повідомлень про помилки декодування JSON додано контекст **6**
* Внутрішні запити fake-ip тепер відхиляються **7**
* Додано підтримку GSO для TUN і системного інтерфейсу WireGuard **8**
* Додано `idle_timeout` для вихідного обробника URLTest **9**
* Додано базове виявлення зациклення
* Оптимізовано використання памʼяті неактивними зʼєднаннями
* Оновлено uTLS до 1.5.4 **10**
* Оновлено залежності **11**

**1**:

Див. [Файл кешу](/configuration/experimental/cache-file/) та [Міграція](/migration/#міграція-файлу-кешу-з-clash-api-до-незалежних-параметрів-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Набір правил — це самостійна збірка правил, яку можна скомпілювати у двійковий формат для підвищення продуктивності. Порівняно із застарілими ресурсами GeoIP і Geosite набір може містити більше типів правил, швидше завантажується, використовує менше памʼяті й може оновлюватися автоматично.

Див. [Маршрутизація#rule_set](/configuration/route/#rule_set), [Правило маршрутизації](/configuration/route/rule/), [Правило DNS](/configuration/dns/rule/), [Набір правил](/configuration/rule-set/), [Вихідний формат](/configuration/rule-set/source-format/) та [Автономне правило](/configuration/rule-set/headless-rule/).

Вказівки з міграції ресурсів GEO див. у розділах [Перехід із GeoIP на набори правил](/migration/#міграція-з-geoip-на-набори-правил-migrate-geoip-to-rule-sets) та [Перехід із Geosite на набори правил](/migration/#міграція-з-geosite-на-набори-правил-migrate-geosite-to-rule-sets).

**3**:

Нові команди дають змогу керувати ресурсами GeoIP, Geosite й наборами правил, а також допомагають перенести ресурси GEO до наборів правил.

**4**:

У правилах маршрутизації, правилах DNS та новому автономному правилі логічні правила тепер можна вкладати одне в одне.

**5**:

Країни `private` у GeoIP ніколи не існувало. Насправді її було реалізовано в самому V2Ray. Оскільки GeoIP оголошено застарілим, ми зробили це правило незалежним. Див. [Міграція](/migration/#міграція-з-geoip-на-набори-правил-migrate-geoip-to-rule-sets).

**6**:

Повідомлення про помилки розбору JSON тепер містять шлях до поточного ключа. Це працює лише в збірках, скомпільованих за допомогою Go 1.21 або новішої версії.

**7**:

Усі внутрішні DNS-запити тепер оминають правила DNS, у яких `server` має тип `fakeip`. Сервер `fakeip` більше не можна обрати стандартним DNS-сервером.

Ця зміна навмисно припиняє підтримку некоректного використання. Зазвичай жодних дій не потрібно.

**8**:

Див. описи вхідного обробника [TUN](/configuration/inbound/tun/) та вихідного обробника [WireGuard](/configuration/outbound/wireguard/).

**9**:

Якщо URLTest певний час неактивний, планові перевірки затримки призупиняються.

**10**:

Додано кілька нових [відбитків](/configuration/shared/tls#utls). Починаючи з цього випуску, для uTLS також потрібен Go версії 1.20 або новішої.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` та `wireguard-go` оновлено до останніх версій, `quic-go` — до `0.40.1`, а `gvisor` — до `20231204.0`

#### 1.8.0-rc.11

* Виправлення та покращення

#### 1.7.8

* Виправлення та покращення

#### 1.8.0-rc.10

* Виправлення та покращення

#### 1.7.7

* Виправлено перевірку `path` у транспорті V2Ray **1**
* Виправлення та покращення

**1**:

Див. [Транспорт V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Виправлення та покращення

#### 1.8.0-rc.3

* Виправлено перевірку `path` у транспорті V2Ray **1**
* Виправлення та покращення

**1**:

Див. [Транспорт V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Виправлення та покращення

#### 1.8.0-rc.1

* Виправлення та покращення

#### 1.8.0-beta.9

* Додано базове виявлення зациклення
* Виправлення та покращення

#### 1.7.5

* Виправлення та покращення

#### 1.8.0-alpha.17

* Додано підтримку GSO для TUN і системного інтерфейсу WireGuard **1**
* Оновлено uTLS до 1.5.4 **2**
* Оновлено залежності **3**
* Виправлення та покращення

**1**:

Див. описи вхідного обробника [TUN](/configuration/inbound/tun/) та вихідного обробника [WireGuard](/configuration/outbound/wireguard/).

**2**:

Додано кілька нових [відбитків](/configuration/shared/tls#utls). Починаючи з цього випуску, для uTLS також потрібен Go версії 1.20 або новішої.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` та `wireguard-go` оновлено до останніх версій, а `gvisor` — до `20231204.0`

Після цього щось може перестати працювати. Щасти!

#### 1.7.4

* Виправлення та покращення

_Через тривале очікування ми вирішили випустити цю версію, не чекаючи схвалення в Apple App Store, тому оновлення для платформ Apple вийдуть із затримкою._

#### 1.8.0-alpha.16

* Виправлення та покращення

#### 1.8.0-alpha.15

* Дещо хаотичні зміни **1**
* Виправлення та покращення

**1**:

Ця зміна має зменшити використання памʼяті неактивними зʼєднаннями й може вплинути на роботу наведених нижче протоколів.

| Протокол | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-проксі-сервер | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Мультиплексування | ✗ | ✓ |
| Звичайний TLS (Trojan/VLESS без додаткових підпротоколів) | ✓ | /                |
| Інші протоколи | ✗ | ✗ |

Водночас будь-яка з наявних функцій може перестати працювати. Просимо повідомляти про всі проблеми в цій версії.

#### 1.8.0-alpha.13

* Виправлення та покращення

#### 1.8.0-alpha.10

* Додано `idle_timeout` для вихідного обробника URLTest **1**
* Виправлення та покращення

**1**:

Якщо URLTest певний час неактивний, планові перевірки затримки призупиняються.

#### 1.7.2

* Виправлення та покращення

#### 1.8.0-alpha.8

* До повідомлень про помилки декодування JSON додано контекст **1**
* Внутрішні запити fake-ip тепер відхиляються **2**
* Виправлення та покращення

**1**:

Повідомлення про помилки розбору JSON тепер містять шлях до поточного ключа. Це працює лише в збірках, скомпільованих за допомогою Go 1.21 або новішої версії.

**2**:

Усі внутрішні DNS-запити тепер оминають правила DNS, у яких `server` має тип `fakeip`. Сервер `fakeip` більше не можна обрати стандартним DNS-сервером.

Ця зміна навмисно припиняє підтримку некоректного використання. Зазвичай жодних дій не потрібно.

#### 1.8.0-alpha.7

* Виправлення та покращення

#### 1.7.1

* Виправлення та покращення

#### 1.8.0-alpha.6

* Виправлено логіку зіставлення наборів правил **1**
* Виправлення та покращення

**1**:

Правила в елементі `rule_set` тепер можна вважати логічно обʼєднаними з правилом, яке посилається на відповідні набори. Сувора логіка «І» більше не застосовується.

#### 1.8.0-alpha.5

* Реалізовано паралельну ініціалізацію наборів правил
* Правила `source_ip_is_private` та `ip_is_private` стали незалежними **1**

**1**:

Країни `private` у GeoIP ніколи не існувало. Насправді її було реалізовано в самому V2Ray. Оскільки GeoIP оголошено застарілим, ми зробили це правило незалежним. Див. [Міграція](/migration/#міграція-з-geoip-на-набори-правил-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Налаштування файлу кешу перенесено з Clash API до окремого розділу **1**
* Представлено [набір правил](/configuration/rule-set/) **2**
* Додано команди `sing-box geoip`, `sing-box geosite` та `sing-box rule-set` **3**
* Дозволено вкладені логічні правила **4**

**1**:

Див. [Файл кешу](/configuration/experimental/cache-file/) та [Міграція](/migration/#міграція-файлу-кешу-з-clash-api-до-незалежних-параметрів-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Набір правил — це самостійна збірка правил, яку можна скомпілювати у двійковий формат для підвищення продуктивності. Порівняно із застарілими ресурсами GeoIP і Geosite набір може містити більше типів правил, швидше завантажується, використовує менше памʼяті й може оновлюватися автоматично.

Див. [Маршрутизація#rule_set](/configuration/route/#rule_set), [Правило маршрутизації](/configuration/route/rule/), [Правило DNS](/configuration/dns/rule/), [Набір правил](/configuration/rule-set/), [Вихідний формат](/configuration/rule-set/source-format/) та [Автономне правило](/configuration/rule-set/headless-rule/).

Вказівки з міграції ресурсів GEO див. у розділах [Перехід із GeoIP на набори правил](/migration/#міграція-з-geoip-на-набори-правил-migrate-geoip-to-rule-sets) та [Перехід із Geosite на набори правил](/migration/#міграція-з-geosite-на-набори-правил-migrate-geosite-to-rule-sets).

**3**:

Нові команди дають змогу керувати ресурсами GeoIP, Geosite й наборами правил, а також допомагають перенести ресурси GEO до наборів правил.

**4**:

У правилах маршрутизації, правилах DNS та новому автономному правилі логічні правила тепер можна вкладати одне в одне.

### 1.7.0

* Виправлення та покращення

Основні зміни з версії 1.6

* Додано [підтримку виключення маршрутів](/configuration/inbound/tun/) для вхідного обробника TUN
* Додано [параметр прослуховування вхідного обробника](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Додано підтримку [транспорту V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Мультиплексування та сервер UoT перенесено до вхідних обробників **3**
* Додано підтримку TCP Brutal для мультиплексування **4**
* Додано правила маршрутизації та DNS `wifi_ssid` і `wifi_bssid` **5**
* Оновлено quic-go до v0.40.0
* Оновлено gVisor до 20231113.0

**1**:

Якщо увімкнено, для запитів UDP-проксі, адресованих домену, у відповіді буде надіслано початкову адресу пакета замість зіставленого домену.

Цей параметр забезпечує сумісність із клієнтами на кшталт Surge, які не підтримують отримання UDP-пакетів із доменними адресами.

**2**:

Представлено у V2Ray 5.10.0.

Новий транспорт HTTPUpgrade має кращу продуктивність, ніж WebSocket, і краще підходить для зловживання CDN.

**3**:

Починаючи з версії 1.7.0, мультиплексування за замовчуванням вимкнено. Його потрібно явно ввімкнути в параметрах вхідного обробника.

**4**

Алгоритм керування перевантаженням Hysteria Brutal у TCP. На сервері Linux потрібно встановити модуль ядра, докладніше див. [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Підтримується лише у графічних клієнтах на Android та платформах Apple.

#### 1.7.0-rc.3

* Виправлення та покращення

#### 1.6.7

* В автономному графічному клієнті для macOS додано кнопку видалення системного розширення
* Відновлено відсутній контекст користувача для UDP у вхідних обробниках TUIC і Hysteria2
* Виправлення та покращення

#### 1.7.0-rc.2

* Відновлено відсутній контекст користувача для UDP у вхідних обробниках TUIC і Hysteria2
* В автономному графічному клієнті для macOS додано кнопку видалення системного розширення

#### 1.6.6

* Виправлення та покращення

#### 1.7.0-rc.1

* Виправлення та покращення

#### 1.7.0-beta.5

* Оновлено gVisor до 20231113.0
* Виправлення та покращення

#### 1.7.0-beta.4

* Додано правила маршрутизації та DNS `wifi_ssid` і `wifi_bssid` **1**
* Виправлення та покращення

**1**:

Підтримується лише у графічних клієнтах на Android та платформах Apple.

#### 1.7.0-beta.3

* Виправлено некоректне скидання нульового TTL
* Виправлення та покращення

#### 1.6.5

* Усунено аварійне завершення роботи в разі невдалої автентифікації у вхідному обробнику TUIC
* Виправлення та покращення

#### 1.7.0-beta.2

* Усунено аварійне завершення роботи в разі невдалої автентифікації у вхідному обробнику TUIC
* Оновлено quic-go до v0.40.0
* Виправлення та покращення

#### 1.6.4

* Виправлення та покращення

#### 1.7.0-beta.1

* Виправлення та покращення

#### 1.6.3

* У клієнтах для iOS та Android виправлено автоматичне оновлення профілів
* Виправлення та покращення

#### 1.7.0-alpha.11

* У клієнтах для iOS та Android виправлено автоматичне оновлення профілів
* Виправлення та покращення

#### 1.7.0-alpha.10

* Відновлено роботу tcp-brutal із TLS
* Виправлено проблему, через яку клієнт Android не закривався в деяких випадках
* Виправлення та покращення

#### 1.6.2

* Виправлення та покращення

#### 1.6.1

* Наш [клієнт для Android](/clients/android/) тепер доступний у Google Play Store ▶️
* Виправлення та покращення

#### 1.7.0-alpha.6

* Виправлення та покращення

#### 1.7.0-alpha.4

* Мультиплексування та сервер UoT перенесено до вхідних обробників **1**
* Додано підтримку TCP Brutal для мультиплексування **2**

**1**:

Починаючи з версії 1.7.0, мультиплексування за замовчуванням вимкнено. Його потрібно явно ввімкнути в параметрах вхідного обробника.

**2**

Алгоритм керування перевантаженням Hysteria Brutal у TCP. На сервері Linux потрібно встановити модуль ядра, докладніше див. [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Додано підтримку [транспорту V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Виправлення та покращення

**1**:

Представлено у V2Ray 5.10.0.

Новий транспорт HTTPUpgrade має кращу продуктивність, ніж WebSocket, і краще підходить для зловживання CDN.

### 1.6.0

* Виправлення та покращення

Основні зміни з версії 1.5

* Наш [клієнт для Apple tvOS](/clients/apple/) тепер доступний в App Store 🍎
* Оновлено керування перевантаженням BBR для TUIC та Hysteria2 **1**
* Оновлено керування перевантаженням brutal для Hysteria2
* Додано параметр `brutal_debug` для Hysteria2
* Оновлено застарілий протокол Hysteria **2**
* Додано команду генерації самопідписаної пари ключів TLS
* За домовленістю вилучено [застарілі функції](/deprecated/)

**1**:

Жодна з наявних реалізацій алгоритму керування перевантаженням BBR мовою Go не проходила перевірки коду чи модульного тестування. Це оновлення має усунути недоліки старої реалізації, повʼязані з багаторазовим надсиланням даних, проте може спричинити нові проблеми.

**2**

Після обговорення з автором початкової реалізації параметри алгоритму керування перевантаженням Brutal і протоколу QUIC у Hysteria 1 узгоджено з параметрами Hysteria 2

#### 1.7.0-alpha.2

* Виправлено помилки, що зʼявилися в 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Додано [підтримку виключення маршрутів](/configuration/inbound/tun/) для вхідного обробника TUN
* Додано [параметр прослуховування вхідного обробника](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Виправлення та покращення

**1**:

Якщо увімкнено, для запитів UDP-проксі, адресованих домену, у відповіді буде надіслано початкову адресу пакета замість зіставленого домену.

Цей параметр забезпечує сумісність із клієнтами на кшталт Surge, які не підтримують отримання UDP-пакетів із доменними адресами.

#### 1.5.5

* Виправлено роботу `auto_route` з IPv6 у Linux **1**
* Додано окремі збірки для старих версій Windows і macOS **2**
* Виправлення та покращення

**1**:

Коли `auto_route` увімкнено, а `strict_route` вимкнено, пристрій тепер доступний із зовнішніх адрес IPv6.

**2**:

Зібрано за допомогою Go 1.20 — останньої версії, яка працює на Windows 7, 8, Server 2008, Server 2012 та macOS 10.13 High Sierra, 10.14 Mojave.

#### 1.6.0-rc.4

* Виправлення та покращення

#### 1.6.0-rc.1

* Додано окремі збірки для старих версій Windows і macOS **1**
* Виправлення та покращення

**1**:

Зібрано за допомогою Go 1.20 — останньої версії, яка працює на Windows 7, 8, Server 2008, Server 2012 та macOS 10.13 High Sierra, 10.14 Mojave.

#### 1.6.0-beta.4

* Виправлено роботу `auto_route` з IPv6 у Linux **1**
* Виправлення та покращення

**1**:

Коли `auto_route` увімкнено, а `strict_route` вимкнено, пристрій тепер доступний із зовнішніх адрес IPv6.

#### 1.5.4

* Усунено аварійне завершення роботи під час використання кешу Clash на пристроях arm32
* Виправлення та покращення

#### 1.6.0-beta.3

* Оновлено застарілий протокол Hysteria **1**
* Виправлення та покращення

**1**

Після обговорення з автором початкової реалізації параметри алгоритму керування перевантаженням Brutal і протоколу QUIC у Hysteria 1 узгоджено з параметрами Hysteria 2

#### 1.6.0-beta.2

* Додано команду генерації самопідписаної пари ключів TLS
* Оновлено керування перевантаженням brutal для Hysteria2
* Усунено аварійне завершення роботи під час використання кешу Clash на пристроях arm32
* Оновлено golang.org/x/net до v0.17.0
* Виправлення та покращення

#### 1.6.0-beta.3

* Оновлено застарілий протокол Hysteria **1**
* Виправлення та покращення

**1**

Після обговорення з автором початкової реалізації параметри алгоритму керування перевантаженням Brutal і протоколу QUIC у Hysteria 1 узгоджено з параметрами Hysteria 2

#### 1.6.0-beta.2

* Додано команду генерації самопідписаної пари ключів TLS
* Оновлено керування перевантаженням brutal для Hysteria2
* Усунено аварійне завершення роботи під час використання кешу Clash на пристроях arm32
* Оновлено golang.org/x/net до v0.17.0
* Виправлення та покращення

#### 1.5.3

* Виправлено сумісність з Android 14
* Виправлення та покращення

#### 1.6.0-beta.1

* Виправлення та покращення

#### 1.6.0-alpha.5

* Виправлено сумісність з Android 14
* Оновлено керування перевантаженням BBR для TUIC та Hysteria2 **1**
* Виправлення та покращення

**1**:

Жодна з наявних реалізацій алгоритму керування перевантаженням BBR мовою Go не проходила перевірки коду чи модульного тестування. Це оновлення має усунути витік памʼяті в новій реалізації, доданій у 1.6.0-alpha.1, проте може спричинити нові проблеми.

#### 1.6.0-alpha.4

* Додано параметр `brutal_debug` для Hysteria2
* Виправлення та покращення

#### 1.5.2

* Наш [клієнт для Apple tvOS](/clients/apple/) тепер доступний в App Store 🍎
* Виправлення та покращення

#### 1.6.0-alpha.3

* Виправлення та покращення

#### 1.6.0-alpha.2

* Виправлення та покращення

#### 1.5.1

* Виправлення та покращення

#### 1.6.0-alpha.1

* Оновлено керування перевантаженням BBR для TUIC та Hysteria2 **1**
* Оновлено quic-go до v0.39.0
* Оновлено gVisor до 20230814.0
* За домовленістю вилучено [застарілі функції](/deprecated/)
* Виправлення та покращення

**1**:

Жодна з наявних реалізацій алгоритму керування перевантаженням BBR мовою Go не проходила перевірки коду чи модульного тестування. Це оновлення має усунути недоліки старої реалізації, повʼязані з багаторазовим надсиланням даних, проте може спричинити нові проблеми.

### 1.5.0

* Виправлення та покращення

Основні зміни з версії 1.4

* Додано підтримку [сервера ECH](/configuration/shared/tls/) для TLS
* Покращено конфігурацію клієнта TLS ECH
* Додано генератор пари ключів TLS ECH **1**
* Додано підтримку TLS ECH для протоколів на основі QUIC **2**
* Додано підтримку KDE для параметра `set_system_proxy` у вхідному обробнику HTTP
* Додано підтримку протоколу Hysteria2 **3**
* Додано параметр `interrupt_exist_connections` для вихідних обробників `Selector` та `URLTest` **4**
* Додано підтримку перевірки DNS01 для видавця сертифікатів ACME TLS **5**
* Додано команду `merge` **6**
* Позначено [застарілі функції](/deprecated/)

**1**:

Команда `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Підтримуються всі вхідні й вихідні обробники, зокрема `Naiveproxy`, `Hysteria[/2]`, `TUIC` та `V2ray QUIC transport`.

**3**:

Див. [вхідний обробник Hysteria2](/configuration/inbound/hysteria2/) та [вихідний обробник Hysteria2](/configuration/outbound/hysteria2/)

Опис протоколу див. за посиланням [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Коли змінюється обраний вихідний обробник, наявні зʼєднання перериваються.

Цей параметр впливає лише на вхідні зʼєднання. Внутрішні зʼєднання перериваються завжди.

**5**:

Підтримуються лише `Alibaba Cloud DNS` та `Cloudflare`, див. [Поля ACME](/configuration/shared/tls#поля-acme-acme-fields) та [Поля перевірки DNS01](/configuration/shared/dns01_challenge/).

**6**:

Ця команда також зчитує ресурси за шляхами, зазначеними у файлі конфігурації, і замінює ці шляхи вбудованими даними, наприклад сертифікатами TLS або закритими ключами SSH.

#### 1.5.0-rc.6

* Виправлення та покращення

#### 1.4.6

* Виправлення та покращення

#### 1.5.0-rc.5

* Усунено вразливість у механізмі автентифікації вхідного обробника SOCKS5
* Виправлення та покращення

**Повідомлення про безпеку**

У цьому оновленні усунено вразливість у механізмі автентифікації вхідного обробника SOCKS у sing-box. Через цю вразливість зловмисник може обійти автентифікацію користувачів за допомогою спеціально сформованих запитів. Усім, хто надає доступ до серверів SOCKS з автентифікацією користувачів у незахищеному середовищі, радимо негайно оновитися.

#### 1.4.5

* Усунено вразливість у механізмі автентифікації вхідного обробника SOCKS5
* Виправлення та покращення

**Повідомлення про безпеку**

У цьому оновленні усунено вразливість у механізмі автентифікації вхідного обробника SOCKS у sing-box. Через цю вразливість зловмисник може обійти автентифікацію користувачів за допомогою спеціально сформованих запитів. Усім, хто надає доступ до серверів SOCKS з автентифікацією користувачів у незахищеному середовищі, радимо негайно оновитися.

#### 1.5.0-rc.3

* Виправлення та покращення

#### 1.5.0-beta.12

* Додано команду `merge` **1**
* Виправлення та покращення

**1**:

Ця команда також зчитує ресурси за шляхами, зазначеними у файлі конфігурації, і замінює ці шляхи вбудованими даними, наприклад сертифікатами TLS або закритими ключами SSH.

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

* Додано підтримку перевірки DNS01 для видавця сертифікатів ACME TLS **1**
* Виправлення та покращення

**1**:

Підтримуються лише `Alibaba Cloud DNS` та `Cloudflare`, див. [Поля ACME](/configuration/shared/tls#поля-acme-acme-fields) та [Поля перевірки DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Додано параметр `interrupt_exist_connections` для вихідних обробників `Selector` та `URLTest` **1**
* Виправлення та покращення

**1**:

Коли змінюється обраний вихідний обробник, наявні зʼєднання перериваються.

Цей параметр впливає лише на вхідні зʼєднання. Внутрішні зʼєднання перериваються завжди.

#### 1.4.3

* Виправлення та покращення

#### 1.5.0-beta.8

* Виправлення та покращення

#### 1.4.2

* Виправлення та покращення

#### 1.5.0-beta.6

* Усунено проблеми сумісності з офіційними сервером і клієнтом Hysteria2
* Виправлення та покращення
* Позначено [застарілі функції](/deprecated/)

#### 1.5.0-beta.3

* Виправлення та покращення
* Оновлено документацію Hysteria2 **1**

**1**:

Додано примітки про проблеми сумісності з офіційними сервером і клієнтом Hysteria2 у разі використання `fastOpen=false` або MTU для UDP від 1200 включно.

#### 1.5.0-beta.2

* Додано підтримку протоколу Hysteria2 **1**
* Виправлення та покращення

**1**:

Див. [вхідний обробник Hysteria2](/configuration/inbound/hysteria2/) та [вихідний обробник Hysteria2](/configuration/outbound/hysteria2/)

Опис протоколу див. за посиланням [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Додано підтримку [сервера ECH](/configuration/shared/tls/) для TLS
* Покращено конфігурацію клієнта TLS ECH
* Додано генератор пари ключів TLS ECH **1**
* Додано підтримку TLS ECH для протоколів на основі QUIC **2**
* Додано підтримку KDE для параметра `set_system_proxy` у вхідному обробнику HTTP

**1**:

Команда `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Підтримуються всі вхідні й вихідні обробники, зокрема `Naiveproxy`, `Hysteria`, `TUIC` та `V2ray QUIC transport`.

#### 1.4.1

* Виправлення та покращення

### 1.4.0

* Виправлено помилки й оновлено залежності

Основні зміни з версії 1.3

* Додано підтримку TUIC **1**
* Додано параметр `udp_over_stream` для клієнта TUIC **2**
* Додано підтримку Multipath TCP **3**
* Додано параметри `include_interface` та `exclude_interface` для вхідного обробника TUN
* Періодичні завдання тепер призупиняються за відсутності мережі або під час простою пристрою
* Удосконалено клієнти для Android і платформ Apple

*1*:

Див. [Вхідний обробник TUIC](/configuration/inbound/tuic/) та [Вихідний обробник TUIC](/configuration/outbound/tuic/)

**2**:

Це адаптація [протоколу UDP через TCP](/configuration/shared/udp-over-tcp/) для TUIC. Вона додає відсутній у TUIC режим ретрансляції UDP через потоки QUIC. Оскільки це додатковий протокол, на сервері потрібно використовувати sing-box або іншу сумісну з ним програму.

Цей режим не дає переваг за звичайного проксіювання UDP. Його слід застосовувати лише для ретрансляції потокового UDP-трафіку (переважно потоків QUIC).

*3*:

Потрібно скомпілювати sing-box за допомогою Go 1.21.

#### 1.4.0-rc.3

* Виправлення та покращення

#### 1.4.0-rc.2

* Виправлення та покращення

#### 1.4.0-rc.1

* Виправлено роботу UDP в TUIC

#### 1.4.0-beta.6

* Додано параметр `udp_over_stream` для клієнта TUIC **1**
* Додано параметри `include_interface` та `exclude_interface` для вхідного обробника TUN
* Виправлення та покращення

**1**:

Це адаптація [протоколу UDP через TCP](/configuration/shared/udp-over-tcp/) для TUIC. Вона додає відсутній у TUIC режим ретрансляції UDP через потоки QUIC. Оскільки це додатковий протокол, на сервері потрібно використовувати sing-box або іншу сумісну з ним програму.

Цей режим не дає переваг за звичайного проксіювання UDP. Його слід застосовувати лише для ретрансляції потокового UDP-трафіку (переважно потоків QUIC).

#### 1.4.0-beta.5

* Виправлення та покращення

#### 1.4.0-beta.4

* У графічних клієнтах тепер зберігається стан розгортання груп
* Виправлення та покращення

#### 1.4.0-beta.3

* Виправлення та покращення

#### 1.4.0-beta.2

* Додано підтримку Multipath TCP **1**
* Через зміни в залежностях припинено підтримку QUIC для Go 1.18 та 1.19
* Виправлення та покращення

*1*:

Потрібно скомпілювати sing-box за допомогою Go 1.21.

#### 1.4.0-beta.1

* Додано підтримку TUIC **1**
* Періодичні завдання тепер призупиняються за відсутності мережі або під час простою пристрою
* Виправлення та покращення

*1*:

Див. [Вхідний обробник TUIC](/configuration/inbound/tuic/) та [Вихідний обробник TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Виправлення та покращення

#### 1.3.5

* Виправлення та покращення
* Представлено наші клієнтські програми для [Apple tvOS](/clients/apple/) **1**
* У клієнті для Android додано налаштування проксі для окремих програм і підтримку тригерів встановлення та оновлення програм
* У клієнтах для Android, iOS та macOS додано можливість ділитися профілями

**1**:

Через вимогу щодо tvOS 17 програму поки що неможливо надіслати до App Store, тож завантажити її можна лише через TestFlight.

#### 1.3.4

* Виправлення та покращення
* Ми вже в [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) і завжди будемо безкоштовними! Зверніть увагу, що через суворішу й тривалішу перевірку версії для магазину виходитимуть із затримкою.
* Ми створили автономну версію клієнта для macOS (початкове розширення програми залежить від розповсюдження через App Store). Її можна завантажити з переліку файлів випуску під назвою SFM-version-universal.zip.

#### 1.3.3

* Виправлення та покращення

#### 1.3.1-rc.1

* Виправлено помилки й оновлено залежності

#### 1.3.1-beta.3

* Представлено наші нові клієнтські програми для [iOS](/clients/apple/) та [macOS](/clients/apple/) **1**
* Виправлення та покращення

**1**:

Старе посилання на TestFlight і стара програма більше не працюють.

#### 1.3.1-beta.2

* Виправлено помилки й оновлено залежності

#### 1.3.1-beta.1

* Виправлення та покращення

### 1.3.0

* Виправлено помилки й оновлено залежності

Основні зміни з версії 1.2

* Додано підтримку [FakeIP](/configuration/dns/fakeip/) **1**
* Удосконалено мультиплексування **2**
* Додано підтримку [зворотного зіставлення DNS](/configuration/dns#reverse_mapping)
* Додано дію правила DNS `rewrite_ttl`
* Додано параметр `store_fakeip` для Clash API
* Додано підтримку кількох вузлів для вихідного обробника [WireGuard](/configuration/outbound/wireguard#peers)
* Додано виявлення зациклення
* Додано сумісність Clash API з API Clash.Meta
* Якщо вказаний каталог Clash `external_ui` порожній, за замовчуванням завантажується Yacd-meta
* Додано параметри шляху та заголовків для вихідного обробника HTTP
* Після зміни мережі URLTest повторно виконує перевірку
* Виправлено роботу стека TUN `system` в iOS
* Виправлено роботу монітора мережі в Android та iOS
* Оновлено протоколи VLESS і XUDP
* Забезпечено роботу splice із системами збору статистики трафіку, як-от Clash API
* Значно зменшено використання памʼяті неактивними зʼєднаннями
* Покращено кешування DNS
* Додано [параметр](/configuration/dns#independent_cache) `independent_cache` для DNS
* Переписано клієнт Shadowsocks
* Додано підтримку мультиплексування для вихідного обробника VLESS
* Правила брандмауера Windows тепер додаються автоматично для роботи системного стека TUN
* Виправлено підтримку TLS 1.2 у клієнті ShadowTLS
* Додано [параметр](/configuration/experimental/cache-file/#cache_id) `cache_id` для файлу кешу Clash
* Виправлено роботу DNS-транспорту `local` в Android

*1*:

Докладніше див. у [поширених запитаннях](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Додано новий протокол мультиплексування `h2mux` та параметр мультиплексування `padding`. Див. [Мультиплексування](/configuration/shared/multiplex/).

#### 1.3-rc2

* Виправлено роботу DNS-транспорту `local` в Android
* Виправлено помилки й оновлено залежності

#### 1.3-rc1

* Виправлено помилки й оновлено залежності

#### 1.3-beta14

* Виправлення та покращення

#### 1.3-beta13

* Виправлено визначення адрес доменів FakeIP  **1**
* Маршрутизацію на рівні L3 оголошено застарілою
* Виправлено помилки й оновлено залежності

**1**:

Якщо адресу призначення зʼєднання отримано з fakeip, правила DNS із сервером типу fakeip буде пропущено.

#### 1.3-beta12

* Правила брандмауера Windows тепер додаються автоматично для роботи системного стека TUN
* Виправлено підтримку TLS 1.2 у клієнті ShadowTLS
* Додано [параметр](/configuration/experimental/cache-file/#cache_id) `cache_id` для файлу кешу Clash
* Виправлення та покращення

#### 1.3-beta11

* Виправлено помилки й оновлено залежності

#### 1.3-beta10

* Удосконалено пряме копіювання **1**
* Покращено кешування DNS
* Додано [параметр](/configuration/dns#independent_cache) `independent_cache` для DNS
* Переписано клієнт Shadowsocks **2**
* Додано підтримку мультиплексування для вихідного обробника VLESS
* Для TCP-зʼєднань WireGuard на базі gVisor увімкнено TCP keepalive
* Виправлення та покращення

**1**:

* Забезпечено роботу splice із системами збору статистики трафіку, як-от Clash API
* Значно зменшено використання памʼяті неактивними зʼєднаннями

**2**:

Підвищено продуктивність і зменшено використання памʼяті.

#### 1.3-beta9

* Удосконалено мультиплексування **1**
* Виправлення та покращення

*1*:

Додано новий протокол мультиплексування `h2mux` та параметр мультиплексування `padding`. Див. [Мультиплексування](/configuration/shared/multiplex/).

#### 1.2.6

* Виправлено помилки й оновлено залежності

#### 1.3-beta8

* Виправлено роботу стека TUN `system` в iOS
* Виправлено роботу монітора мережі в Android та iOS
* Оновлено протоколи VLESS і XUDP **1**
* Виправлення та покращення

*1*:

Якщо ввімкнено режим потоку vision, це оновлення порушує зворотну сумісність XUDP у VLESS.

#### 1.3-beta7

* Додано параметри `path` та `headers` для вихідного обробника HTTP
* Додано підтримку кількох користувачів для вхідного обробника Shadowsocks із застарілим AEAD
* Виправлення та покращення

#### 1.2.4

* Виправлення та покращення

#### 1.3-beta6

* Виправлено повторне підключення WireGuard
* Після зміни мережі URLTest повторно виконує перевірку
* Виправлено помилки й оновлено залежності

#### 1.3-beta5

* Додано сумісність Clash API з API Clash.Meta
* Якщо вказаний каталог Clash `external_ui` порожній, за замовчуванням завантажується Yacd-meta
* Додано параметри шляху та заголовків для вихідного обробника HTTP
* Виправлення та покращення

#### 1.3-beta4

* Виправлено помилки

#### 1.3-beta2

* Якщо вказаний каталог Clash `external_ui` порожній, завантажується clash-dashboard
* Виправлено помилки й оновлено залежності

#### 1.3-beta1

* Додано підтримку [зворотного зіставлення DNS](/configuration/dns#reverse_mapping)
* Додано підтримку [маршрутизації на рівні L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Додано дію правила DNS `rewrite_ttl`
* Додано підтримку [FakeIP](/configuration/dns/fakeip/) **2**
* Додано параметр `store_fakeip` для Clash API
* Додано підтримку кількох вузлів для вихідного обробника [WireGuard](/configuration/outbound/wireguard#peers)
* Додано виявлення зациклення

*1*:

Наразі її можна використовувати, щоб [спрямовувати зʼєднання безпосередньо до WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) або блокувати зʼєднання на рівні IP.

*2*:

Докладніше див. у [поширених запитаннях](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Представлено нашу [нову клієнтську програму для Android](/clients/android/)
* Покращено трансляцію адрес призначення (NAT) для UDP-трафіку з доменними іменами
* Оновлено протокол Reality
* Виправлено обчислення TTL для відповідей DNS
* Виправлено сумісність HTTP-транспорту V2Ray
* Виправлено помилки й оновлено залежності

#### 1.2.2

* У правилах DNS для вихідного обробника тепер можна вказати `any` **1**
* Виправлено помилки й оновлено залежності

*1*:

Тепер для зіставлення запитів щодо адрес серверів можна вказати `any` у правилі для вихідного обробника. Перелічувати всі домени серверів у правилі `domain` більше не потрібно.

#### 1.2.1

* Відновлено стандартний заголовок Host у запитах HTTP-транспорту V2Ray
* Під час запуску й зупинки TUN у macOS тепер очищається кеш DNS
* Виправлено сумісність перехоплення DNS-запитів у TUN із systemd-resolved

### 1.2.0

* Виправлено помилки й оновлено залежності

Основні зміни з версії 1.1

* Представлено нашу [нову клієнтську програму для iOS](/clients/apple/)
* Представлено [протокол UDP через TCP версії 2](/configuration/shared/udp-over-tcp/)
* Додано [параметри платформи](/configuration/inbound/tun#platform) для вхідного обробника TUN
* Додано [протокол ShadowTLS версії 3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Додано підтримку [сервера VLESS](/configuration/inbound/vless/) та [vision](/configuration/outbound/vless#flow)
* Додано підтримку [Reality TLS](/configuration/shared/tls/)
* Додано [службу NTP](/configuration/ntp/)
* Додано підтримку [DNS-сервера DHCP](/configuration/dns/server/)
* Додано підтримку [перевірки ключа хоста](/configuration/outbound/ssh/) SSH
* Додано елемент правила DNS [query_type](/configuration/dns/rule/)
* Додано підтримку резервного варіанта для транспорту V2Ray
* Додано підтримку власного TLS-сервера для транспортів V2Ray на основі HTTP
* Додано підтримку перевірки працездатності транспортів V2Ray на основі HTTP
* Додано підтримку кількох конфігурацій

#### 1.2-rc1

* Виправлено помилки й оновлено залежності

#### 1.2-beta10

* Додано підтримку кількох конфігурацій **1**
* Виправлено помилки й оновлено залежності

*1*:

Тепер можна кілька разів передати параметр `--config` або `-c` чи скористатися новим параметром `--config-directory` або `-C`, щоб завантажити всі файли конфігурації з каталогу.

Завантажені файли конфігурації сортуються за назвою. Щоб задати порядок обʼєднання, додайте числовий префікс до назви файлу.

#### 1.1.7

* Підвищено стабільність сервера VMess
* Виправлено помилку, через яку `auto_detect_interface` неправильно визначав стандартний інтерфейс у Windows
* Виправлено помилки й оновлено залежності

#### 1.2-beta9

* Представлено [протокол UDP через TCP версії 2](/configuration/shared/udp-over-tcp/)
* Додано підтримку перевірки працездатності транспортів V2Ray на основі HTTP
* Знято обмеження довжини short_id у конфігурації Reality TLS
* Виправлено помилки й оновлено залежності

#### 1.2-beta8

* Оновлено бібліотеки Reality та uTLS
* Виправлено помилку, через яку `auto_detect_interface` неправильно визначав стандартний інтерфейс у Windows

#### 1.2-beta7

* Усунено проблему сумісності підпротоколу vision у VLESS із клієнтом Xray-core
* Підвищено стабільність сервера VMess

#### 1.2-beta6

* Представлено нашу [нову клієнтську програму для iOS](/clients/apple/)
* Додано [параметри платформи](/configuration/inbound/tun#platform) для вхідного обробника TUN
* Додано підтримку власного TLS-сервера для транспортів V2Ray на основі HTTP
* Додано команди генерації
* XUDP тепер увімкнено за замовчуванням у VLESS
* Оновлено сервер Reality
* Оновлено протокол vision
* Виправлено [параметр flow користувача на сервері VLESS](/configuration/inbound/vless#usersflow)
* Виправлення помилок
* Оновлено залежності

#### 1.2-beta5

* Додано підтримку [сервера VLESS](/configuration/inbound/vless/) та [vision](/configuration/outbound/vless#flow)
* Додано підтримку [Reality TLS](/configuration/shared/tls/)
* Виправлено зіставлення приватних адрес

#### 1.1.6

* Покращено запити VMess
* Виправлено перенаправлення IPv6 у Linux
* Виправлено зіставлення geoip private
* Виправлено розбір повідомлень UDP у Hysteria
* Виправлено відповідь на запит CONNECT у SOCKS
* Захист заголовків VMess тепер вимикається, якщо ввімкнено транспорт
* Оновлено номер версії та початкову сіль для QUIC v2

#### 1.2-beta4

* Додано [службу NTP](/configuration/ntp/)
* Додано підтримку кількох імен серверів і кількох користувачів для ShadowTLS
* Додано підтримку суворого режиму для ShadowTLS v3
* Додано підтримку uTLS для ShadowTLS v3

#### 1.2-beta3

* Оновлено номер версії та початкову сіль для QUIC v2
* Виправлено реалізацію ShadowTLS v3

#### 1.2-beta2

* Додано [протокол ShadowTLS версії 3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Додано підтримку резервного варіанта для транспорту V2Ray
* Виправлено розбір повідомлень UDP у Hysteria
* Виправлено відповідь на запит CONNECT у SOCKS
* Захист заголовків VMess тепер вимикається, якщо ввімкнено транспорт

#### 1.2-beta1

* Додано підтримку [DNS-сервера DHCP](/configuration/dns/server/)
* Додано підтримку [перевірки ключа хоста](/configuration/outbound/ssh/) SSH
* Додано елемент правила DNS [query_type](/configuration/dns/rule/)
* Додано API V2Ray для [статистики користувачів](/configuration/experimental/v2ray-api/#statsusers)
* Додано новий API запитів DNS для Clash
* Покращено запити VMess
* Виправлено перенаправлення IPv6 у Linux
* Виправлено зіставлення geoip private

#### 1.1.5

* Додано підтримку Go 1.20
* Виправлено значення DF за замовчуванням для вхідних обробників
* Виправлено маршрутизацію auth_user для вхідного обробника Naive
* Виправлено заголовок gRPC lite
* У правилах маршрутизації регістр літер у доменних іменах тепер ігнорується

#### 1.1.4

* Виправлено журнал DNS
* Усунено запис у зʼєднання h2 після його закриття
* Виправлено створення DNS-транспорту UDP за звичайною IPv6-адресою

#### 1.1.2

* Виправлено автентифікацію HTTP-проксі
* Виправлено отримання користувача з потокового пакетного зʼєднання
* Виправлено TTL відповіді DNS
* Виправлено перевизначення пакетного зʼєднання
* Список винятків системного проксі більше не перезаписується
* Покращено журнал DNS

#### 1.1.1

* Виправлено конфігурацію ACME
* Виправлено пакетне зʼєднання VMess
* Приховано помилку встановлення DF у quic-go

#### 1.1

* Виправлено закриття кешу Clash

Основні зміни з версії 1.0

* Додано підтримку роботи зі службою VpnService в Android
* Додано підтримку TUN для вихідного обробника WireGuard
* Додано системний стек TUN
* Додано фільтр коментарів для конфігурації
* Додано параметр, який дає змогу зробити заголовок PROXY protocol необовʼязковим
* Додано підтримку режимів Clash та збереження стану
* До параметрів TLS для вихідних зʼєднань додано підтримку TLS ECH та uTLS
* Додано вбудовані simple-obfs та v2ray-plugin
* Додано вихідний обробник ShadowsocksR
* Додано вихідний обробник VLESS та XUDP
* Під час рукостискання TCP у Hysteria відповідь більше не очікується
* Додано підтримку V2Ray Mux для всіх вхідних обробників
* Додано підтримку XUDP для VMess
* Покращено запис WebSocket
* Удосконалено зворотний запис TProxy
* Усунено витік DNS-запитів, спричинений стандартним механізмом визначення адрес у Windows за наявності кількох мережевих інтерфейсів
* Додано параметр прослуховування sniff_timeout
* Додано підтримку власних маршрутів для TUN
* Додано можливість задавати власні значення зарезервованих байтів WireGuard
* Розділено bind_address на ipv4 та ipv6
* Додано підтримку ShadowTLS v1 та v2

#### 1.1-rc1

* Виправлено конфігурацію TLS для сервера h2
* Усунено аварійне завершення роботи в разі зазначення хибного методу в багатокористувацькому вхідному обробнику Shadowsocks
* Виправлено прослуховування UDP
* Виправлено перевірку некоректного пакета в macOS

#### 1.1-beta18

* Посилено захист від активного зондування для сервера ShadowTLS **1**

**1**:

Параметр `fallback_after` видалено.

#### 1.1-beta17

* Виправлено сервер ShadowTLS **1**

*1*:

Додано параметр [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Додано підтримку нового механізму обмеження часу очікування в x/h2
* Виправлено копіювання даних через канал
* Виправлено розшифрування пакета xplus
* Виправлено зіставлення назви процесу в macOS Ventura
* Виправлено підтримання активності зʼєднань у smux
* Виправлено буфер запиту VMess
* Виправлено транспорт h2c
* Виправлено роботу GeoIP для Tor
* Виправлено підключення UDP для клієнта mux
* Виправлено стратегію транспорту DNS за замовчуванням

#### 1.1-beta16

* Покращено сервер ShadowTLS
* Виправлено стратегію транспорту DNS за замовчуванням
* Оновлено uTLS до v1.2.0

#### 1.1-beta15

* Додано підтримку нового механізму обмеження часу очікування в x/h2
* Виправлено підключення UDP для клієнта mux
* Виправлено буфер DNS
* Виправлено повторні спроби виконання DNS-запитів через QUIC
* Виправлено створення конфігурації TLS
* Виправлено ALPN для WebSocket
* Виправлено роботу GeoIP для Tor

#### 1.1-beta14

* Додано підтримку багатокористувацького режиму для вхідного обробника Hysteria **1**
* Додано підтримку власного клієнта TLS для стандартного gRPC
* Виправлено підтримання активності зʼєднань у smux
* Виправлено буфер запиту VMess
* Виправлено поведінку локального DNS-сервера за замовчуванням
* Виправлено транспорт h2c

*1*:

Поля `auth` та `auth_str` замінено на поле `users`.

#### 1.1-beta13

* Додано можливість налаштовувати кількість паралельних обробників завдань для вихідного обробника WireGuard
* Розділено bind_address на ipv4 та ipv6
* Керування WFP перенесено до режиму суворої маршрутизації
* Усунено паніку під час закриття вихідного обробника WireGuard
* Виправлено зіставлення назви процесу в macOS Ventura
* Виправлено міграцію зʼєднань QUIC (@HyNetwork)
* Виправлено обробку SNI клієнта QUIC (@HyNetwork)

#### 1.1-beta12

* Виправлено конфігурацію uTLS
* Оновлено quic-go до v0.30.0
* Оновлено cloudflare-tls до go1.18.7

#### 1.1-beta11

* Додано можливість задавати власні значення зарезервованих байтів WireGuard
* Виправлено ShadowTLS v2
* Виправлено транспорт DNS h3
* Виправлено копіювання даних через канал
* Виправлено розшифрування пакета xplus
* Виправлено роботу API V2Ray
* Приховано помилку відсутності мережі
* Покращено локальний транспорт DNS

#### 1.1-beta10

* Додано параметр прослуховування [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Додано підтримку [власних маршрутів](/configuration/inbound/tun#inet4_route_address) для TUN **1**
* Виправлено монітор інтерфейсів
* Виправлено розмір резерву на початку буфера WebSocket
* Виправлено рукостискання uTLS
* Виправлено вихідний обробник SSH
* Виправлено аналіз фрагментованого QUIC ClientHello
* Виправлено DF для Hysteria
* Виправлено переповнення в Naive
* Додано перевірку призначення перед підключенням UDP
* Оновлено uTLS до v1.1.5
* Оновлено tfo-go до v2.0.2
* Оновлено fsnotify до v1.6.0
* Оновлено grpc до v1.50.1

*1*:

Параметр `strict_route` у Windows видалено.

#### 1.0.6

* Виправлено вихідний обробник SSH
* Виправлено аналіз фрагментованого QUIC ClientHello
* Виправлено переповнення в Naive
* Додано перевірку призначення перед підключенням UDP

#### 1.1-beta9

* Виправлено маршрутизацію у Windows **1**
* Додано [API статистики V2Ray](/configuration/experimental/v2ray-api/)
* Додано підтримку ShadowTLS v2 **2**
* Виправлення та покращення

**1**:

* Усунено витік DNS-запитів, спричинений [стандартним механізмом визначення адрес за наявності кількох мережевих інтерфейсів](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) у Windows
* Під час запуску та зупинки тепер очищається кеш DNS у Windows

**2**:

Див. [вхідний обробник ShadowTLS](/configuration/inbound/shadowtls#version) та [вихідний обробник ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Усунено витоки під час закриття
* Покращено запис WebSocket
* Удосконалено зворотний запис TProxy
* Удосконалено обробку 4in6
* Виправлено плагіни Shadowsocks
* Відновлено відсутню адресу джерела в транспортному зʼєднанні
* Виправлено вихідне зʼєднання SOCKS5 за FQDN
* Виправлено читання адреси джерела з grpc-go

#### 1.0.5

* Відновлено відсутню адресу джерела в транспортному зʼєднанні
* Виправлено вихідне зʼєднання SOCKS5 за FQDN
* Виправлено читання адреси джерела з grpc-go

#### 1.1-beta7

* Додано підтримку V2Ray Mux та XUDP для вхідного обробника VMess
* Додано підтримку XUDP для вихідного обробника VMess
* Вимкнено DF за замовчуванням для вихідного обробника direct
* Виправлено помилки в 1.1-beta6

#### 1.1-beta6

* Додано [вихідний обробник URLTest](/configuration/outbound/urltest/)
* Виправлено помилки в 1.1-beta5

#### 1.1-beta5

* Додано виведення тегів у команді version
* Привітання Clash тепер перенаправляється на зовнішній інтерфейс
* Перенесено реалізацію ShadowsocksR до Clash
* gVisor зроблено необовʼязковим **1**
* Реалізацію переведено на miekg/dns
* Перероблено керування привʼязкою
* Виправлено збірку на go1.18
* Виправлено store-selected у Clash
* Виправлено закриття зʼєднання gRPC
* Виправлено логіку зіставлення правил портів
* Виправлено тип проксі у Clash API

*1*:

Тег збірки `no_gvisor` замінено на `with_gvisor`.

Стек TUN за замовчуванням змінено на system.

#### 1.0.4

* Виправлено закриття зʼєднання gRPC
* Виправлено логіку зіставлення правил портів
* Виправлено тип проксі у Clash API

#### 1.1-beta4

* Додано вбудовані [плагіни Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs та v2ray-plugin
* Додано [вихідний обробник ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Додано [вихідний обробник VLESS та XUDP](/configuration/outbound/vless/)
* Під час рукостискання TCP у Hysteria відповідь більше не очікується
* Виправлено клієнт SOCKS4
* Виправлено вхідний обробник Hysteria
* Виправлено одночасний запис

#### 1.0.3

* Виправлено клієнт SOCKS4
* Виправлено вхідний обробник Hysteria
* Виправлено одночасний запис

#### 1.1-beta3

* Виправлено використання власного клієнта TLS у клієнті HTTP/2
* Виправлено помилки в 1.1-beta2

#### 1.1-beta2

* Додано підтримку режимів Clash та збереження стану **1**
* До параметрів TLS для вихідних зʼєднань додано підтримку TLS ECH та uTLS **2**
* Виправлено запит SOCKS4
* Виправлено обробку порожнього результату DNS

*1*:

Тепер підтримується перемикання режимів через Clash API та `store-selected`, див. [Експериментальне](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) — це розширення TLS, яке дозволяє клієнту шифрувати першу частину свого повідомлення ClientHello, див. [TLS#ECH](/configuration/shared/tls/#поля-ech-ech-fields).

uTLS — це відгалуження «crypto/tls», яке забезпечує захист від ідентифікації за відбитком ClientHello. Див. [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Виправлено запит SOCKS4
* Виправлено обробку порожнього результату DNS

#### 1.1-beta1

* Додано підтримку роботи зі службою VpnService в Android **1**
* Додано підтримку TUN для вихідного обробника WireGuard **2**
* Додано системний стек TUN **3**
* Додано фільтр коментарів для конфігурації **4**
* Додано параметр, який дає змогу зробити заголовок PROXY protocol необовʼязковим
* Додано підтримку одностороннього закриття зʼєднань у smux
* Прапорець DF для UDP тепер встановлюється за замовчуванням **5**
* Стандартне значення MTU для TUN тепер становить 9000
* Оновлено gVisor до 20220905.0

*1*:

У попередніх версіях Android VPN не працював із увімкненим TUN.

Тепер підтримується використання TUN поверх VPN та VPN поверх TUN, див. [Вхідний обробник TUN](/configuration/inbound/tun#auto_route).

*2*:

У попередніх випусках вихідний обробник WireGuard використовував менш продуктивний віртуальний інтерфейс gVisor.

Завдяки автоматичній підтримці системного інтерфейсу він тепер забезпечує таку саму продуктивність, як wireguard-go.

*3*:

Він не залежить від gVisor і в деяких випадках має кращу продуктивність.

Він має нижчу сумісність і може бути недоступним у деяких середовищах.

*4*:

Тепер підтримуються файли конфігурації JSON із коментарями.

*5*:

Фрагментацію UDP тепер заблоковано за замовчуванням.

Зокрема, у shadowsocks-libev, shadowsocks-rust та quic-go сегментацію також вимкнено за замовчуванням.

Див. [Поля підключення](/configuration/shared/dial#udp_fragment) та [Поля прослуховування](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Виправлено зіставлення адрес 4in6 у ip_cidr
* Виправлено помилку форматування рівня журналу Clash API
* Виправлено невідомий тип проксі у Clash API

#### 1.0

* Виправлено повторне підключення WireGuard
* Виправлено вхідний обробник Naive
* Виправлено повідомлення про помилку формату JSON
* Виправлено обробку сигналу завершення VMess
* Виправлено помилку потоку Hysteria
* Виправлено закриття сокета прослуховування в разі збою proxyproto

#### 1.0-rc1

* Виправлено запис часової мітки в журнал
* Виправлено запис нуля
* Виправлено паралельне підключення у вихідному обробнику direct
* Виправлено надсилання UDP-пакетів у Trojan
* Виправлено маршрутизацію DNS
* Додано підтримку атрибутів для geosite
* Оновлено документацію для [Полів підключення](/configuration/shared/dial/)

#### 1.0-beta3

* Додано підтримку [ланцюжків вхідних обробників](/configuration/shared/listen#detour)
* Додано елемент правила process_path
* Додано підтримку перенаправлення в macOS
* Додано [вхідний обробник](/configuration/inbound/shadowtls/) і [вихідний обробник](/configuration/outbound/shadowtls/) ShadowTLS та [приклади](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Виправлено пошук пакетів Android для користувачів, які не є власниками пристрою
* Виправлено умову типу socksaddr
* Виправлено стан сеансу smux
* Перероблено документацію для вхідних і вихідних обробників
* Незначні виправлення

#### 1.0-beta2

* Додано параметр strict_route для [вхідного обробника TUN](/configuration/inbound/tun#strict_route)
* Додано підтримку packetaddr для [вихідного обробника VMess](/configuration/outbound/vmess/#packet_encoding)
* Додано продуктивнішу альтернативну реалізацію gRPC
* Додано [образ Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Виправлено перевизначення адреси призначення під час розпізнавання протоколу

#### 1.0-beta1

* Початковий випуск

##### 2022/08/26

* Виправлено маршрутизацію IPv6 у Linux
* Виправлено читання DNS-повідомлення

##### 2022/08/25

* Для VMess використовується zero замість auto, якщо увімкнено TLS
* Додано підтримку резервного перенаправлення за ALPN у Trojan
* Покращено правило ip_cidr
* Виправлено форматування bind_address
* Виправлено обробку стиснутих відповідей у HTTP-проксі
* Виправлено маршрутизацію зʼєднань

##### 2022/08/24

* Виправлено заповнення (padding) у Naive
* Виправлено шлях пошуку в Unix
* Виправлено закриття недуплексних зʼєднань
* Додано підтримку ACME EAB
* Виправлено передчасне закриття у Windows та перехоплення всіх помилок
* Додано початковий переклад документації спрощеною китайською мовою (zh-CN)

##### 2022/08/23

* Додано підтримку [транспорту V2Ray](/configuration/shared/v2ray-transport/) для VMess та Trojan
* Дозволено звичайні HTTP-запити у вхідному обробнику Naive (тепер його можна використовувати з nginx)
* Додано підтримку PROXY protocol
* Після запуску тепер звільняється памʼять
* Додано розбір X-Forward-For у HTTP-запитах
* Додано обробку сигналу SIGHUP

##### 2022/08/22

* Додано налаштування стратегії для кожного [DNS-сервера](/configuration/dns/server/)
* До параметрів вихідних обробників додано адресу привʼязки

##### 2022/08/21

* Додано [вихідний обробник Tor](/configuration/outbound/tor/)
* Додано [вихідний обробник SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Додано спробу видобути IP-адресу з поля FQDN у socksaddr
* Виправлено читання пакетів в Android 12
* Виправлено маршрутизацію на деяких пристроях Android
* Покращено пошук процесів у Linux
* Виправлено запис запиту автентифікації SOCKS5 за імʼям користувача та паролем
* Зʼєднання з приватною адресою призначення більше не привʼязуються до інтерфейсу
* Додано [резервне перенаправлення зʼєднань Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Додано [вхідний обробник](/configuration/inbound/hysteria/) та [вихідний обробник](/configuration/outbound/hysteria/) Hysteria
* Додано [засіб видачі сертифікатів TLS через ACME](/configuration/shared/tls/)
* Дозволено читання конфігурації зі stdin (-c stdin)
* Оновлено gVisor до 20220815.0

##### 2022/08/18

* Виправлено пошук процесу зі стеком lwip
* Виправлено аварійне завершення сервера Shadowsocks
* Виправлено аварійне завершення TUN у Darwin
* Виправлено запис журналу у файл

##### 2022/08/17

* Покращено асинхронні транспорти DNS

##### 2022/08/16

* Додано елемент ip_version для правил маршрутизації та DNS
* Додано вихідний обробник [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Додано підтримку правил за UID, користувачем Android і пакетом у маршрутизації [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Виправлено одночасний запис DNS

##### 2022/08/12

* Покращення продуктивності
* Додано параметр UoT для вихідного обробника [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Додано параметр UoT для вихідного обробника [Shadowsocks](/configuration/outbound/shadowsocks/), підтримку UoT для всіх вхідних обробників

##### 2022/08/10

* Додано повнофункціональний вхідний обробник [Naive](/configuration/inbound/naive/)
* Виправлено параметр стандартного DNS-сервера [#9] (iKirby)

##### 2022/08/09

Для попередніх версій список змін не вели.

[#9]: https://github.com/SagerNet/sing-box/pull/9
