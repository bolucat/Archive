---
title: Списък с промени
---

#### 1.15.0-beta.1

* Добавена е поддръжка за клиенти и сървъри IKEv2 **1**
* Подобрена е съвместимостта на клиента MASQUE с други реализации **2**
* Поправки и подобрения

**1**:

Новите крайни точки [клиент IKEv2](/configuration/endpoint/ikev2-client/) и [сървър IKEv2](/configuration/endpoint/ikev2-server/) осигуряват поддръжка за VPN чрез IKEv2/IPsec. Новият [DNS сървър за IKEv2](/configuration/dns/server/ikev2/) използва настройките за DNS, предоставени от VPN сървъра.

**2**:

[Клиентът MASQUE](/configuration/endpoint/masque-client/) вече поддържа статични адреси на тунела и нови опции за протокола за съвместимост с повече сървъри.

#### 1.15.0-alpha.18

* Добавена е поддръжка за повторно удостоверяване на крайна точка Tailscale **1**
* Поправки и подобрения

**1**:

Вече можете да удостоверите повторно крайна точка [Tailscale](/configuration/endpoint/tailscale/), без да излизате от профила си. Използвайте графичните клиенти, таблото за управление или `sing-box api tailscale reauthenticate`.

#### 1.14.9

* Версиите за iOS и tvOS в App Store вече не приемат `tun.loopback_address`
* Поправки и подобрения

#### 1.15.0-alpha.17

* tailscale е обновен до v1.106.3
* Поправки и подобрения

#### 1.14.8

* Поправки и подобрения

#### 1.15.0-alpha.16

* Поправки и подобрения

#### 1.14.7

* Поправки и подобрения

#### 1.15.0-alpha.15

* Поправки и подобрения

#### 1.14.6

* Поправки и подобрения

#### 1.15.0-alpha.14

* Премахната е поддръжката за go1.25 **1**
* Отстранен е конфликт между пакета на настолния клиент за Linux и пакета за командния ред **2**
* quic-go е обновен до v0.66.0
* tailscale е обновен до v1.106.1
* Поправки и подобрения

**1**:

Поради трудности с поддръжката компилирането на sing-box 1.15.0 изисква Go 1.26.11 или по-нова версия.

**2**:

Пакетът на [настолния клиент](/clients/desktop/) за Linux (`SFL`) е преименуван от `sing-box` на `sfl` и вече не инсталира `/usr/bin/sing-box`. Ако вече използвате SFL, премахнете еднократно стария пакет `sing-box`, преди да инсталирате новия. Данните на демона в `/var/lib/sing-box-daemon` се запазват.

#### 1.14.5

* NaiveProxy е обновен до 154.0.8037.49-2
* Отстранен е конфликт между пакета на настолния клиент за Linux и пакета за командния ред **1**
* Поправки и подобрения

**1**:

Пакетът на [настолния клиент](/clients/desktop/) за Linux (`SFL`) е преименуван от `sing-box` на `sfl` и вече не инсталира `/usr/bin/sing-box`. Ако вече използвате SFL, премахнете еднократно стария пакет `sing-box`, преди да инсталирате новия. Данните на демона в `/var/lib/sing-box-daemon` се запазват.

#### 1.15.0-alpha.13

* Поправки и подобрения

#### 1.14.4

* Поправки и подобрения

#### 1.15.0-alpha.12

* Поправки и подобрения

#### 1.15.0-alpha.11

* Поправки и подобрения

#### 1.14.3

* Поправки и подобрения

#### 1.15.0-alpha.10

* Поправки и подобрения

#### 1.15.0-alpha.9

* NaiveProxy е обновен до 154.0.8037.49-2
* Поправки и подобрения

#### 1.15.0-alpha.8

* Добавени са условията `dns_server_address` и `dns_search_domain` за правилата **1**
* Поправки и подобрения

**1**:

Правилата могат да проверяват адресите на сървърите и домейните за търсене, които DNS сървърите получават от системата, DHCP или VPN.

Вижте [Правило за маршрутизиране](/configuration/route/rule/#dns_server_address) и [Правило за DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Поправки и подобрения

#### 1.15.0-alpha.7

* Добавена е поддръжка за клиенти и сървъри MASQUE **1**
* Добавена е поддръжка за HTTP/2, HTTP/3 и UDP в HTTP проксито **2**
* Добавена е поддръжка за фиксиране на целия сертификат при TLS **3**
* Поправки и подобрения

**1**:

Новите крайни точки [клиент MASQUE](/configuration/endpoint/masque-client/) и [сървър MASQUE](/configuration/endpoint/masque-server/) осигуряват прокси за IP през HTTP (CONNECT-IP). Поддържат HTTP/1.1, HTTP/2 и HTTP/3, задаване на адреси и обявяване на маршрути. Могат да използват вътрешния мрежов стек или системен интерфейс TUN.

**2**:

Реализацията на HTTP проксито е пренаписана. Входящите и изходящите HTTP връзки вече поддържат HTTP/2, HTTP/3 и пренос на UDP чрез CONNECT-UDP.

Изходящите HTTP връзки вече използват по подразбиране HTTP/2 с автоматично преминаване към HTTP/1.1 при нужда. Конфигурациите с `path` или със заглавно поле `Host` продължават да използват HTTP/1.1. Можете да включите HTTP/3 с опцията `version`.

Под „MASQUE VPN“ обикновено се разбира CONNECT-IP. Комбинацията от CONNECT и CONNECT-UDP е разширение на HTTP проксито. IETF използва общото име [MASQUE](https://datatracker.ietf.org/wg/masque/about/) за CONNECT-UDP и CONNECT-IP. Традиционният метод CONNECT за проксиране на TCP сам по себе си не е протокол MASQUE.

Вижте [Входящи HTTP връзки](/configuration/inbound/http/) и [Изходящи HTTP връзки](/configuration/outbound/http/).

**3**:

Новите опции за TLS `certificate_sha256` и `client_certificate_sha256` фиксират SHA-256 хеша на целия сертификат и допълват съществуващите опции за фиксиране на публичния ключ.

Вижте [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Поправки и подобрения

#### 1.15.0-alpha.5

* Добавена е поддръжка за Tailcat **1**
* Поправки и подобрения

**1**:

[Tailcat](https://github.com/tailscale/tailcat) използва само слоя за пренос на данни на Tailscale, без управляващия слой. Тунелите WireGuard между две точки се установяват чрез DERP и поддържат преминаване през NAT.

Вижте [Входящи връзки Tailcat](/configuration/inbound/tailcat/) и [Изходящи връзки Tailcat](/configuration/outbound/tailcat/).

Услугата DERP може да проверява клиентите Tailcat чрез новите опции `verify_client_inbound` и `verify_client_key`. Вижте [Услуга DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Поправки и подобрения

#### 1.14.1

* Поправки и подобрения

#### 1.15.0-alpha.3

* Нов TCP/IP стек значително подобрява производителността на TUN **1**
* Поправки и подобрения

**1**:

От версия 1.15.0 sing-tun използва собствен TCP/IP стек със значително по-висока пикова производителност, по-добра енергийна ефективност и по-малък разход на памет спрямо всички предишни реализации. За да го използвате, премахнете опцията `stack`.

Опцията `stack` е остаряла и ще бъде премахната в sing-box 1.17.0. Вижте [Миграция](/migration/#мигриране-на-tun-стека-migrate-tun-stack).

#### 1.15.0-alpha.1

* Реализирана е пълна поддръжка на `auto_redirect` за Android **1**
* Добавена е опцията `on_demand` за крайни точки **2**
* Добавено е буфериране при запис във файла на кеша **3**
* Поправки и подобрения

**1**:

Android вече поддържа напълно `auto_redirect` чрез услугата с права на root в графичния клиент или чрез командна обвивка с права на root.

Вижте [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Връзката с крайната точка може да се прекъсва при нужда.

Вижте [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Клиент OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) и [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Вижте [Файл на кеша](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Важни промени след версия 1.13

* Клиентите за iOS и tvOS отново са в [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Добавена е поддръжка за клиенти и сървъри OpenVPN **2**
* Добавена е поддръжка за клиента OpenConnect **3**
* Добавена е поддръжка за протокола Snell **4**
* Добавени са препращане на слой 3 и изходящ мост **5**
* Добавена е поддръжка за мрежови пространства от имена **6**
* Представяме услугата за API на sing-box, таблото за управление и дистанционното управление **7**
* Добавена е командата `api` **8**
* Добавени са услуги за USB/IP **9**
* Добавени са услугата Hysteria Realm и поддръжка за преминаване през NAT в Hysteria2 **10**
* В Hysteria2 са добавени имитация на QUIC отпечатъка на Chrome, профил BBR, случаен интервал за смяна на порта и обфускация gecko **11**
* Добавени са действието `evaluate` за DNS правила, полета за съпоставяне на отговори и паралелна оценка на DNS отговорите **12**
* `ip_version` и `query_type` вече важат и за вътрешните DNS заявки **13**
* Уточнено е как се съпоставят наборите от правила в досега неопределените случаи **14**
* Добавен е оптимистичен DNS кеш **15**
* Добавени са опции за времето за изчакване на DNS заявки **16**
* Добавени са DNS сървър за mDNS и условието `preferred_by` за DNS правила **17**
* Добавени са условията `source_mac_address` и `source_hostname` за правилата **18**
* Режимът за DNS на TUN вече може да се задава, а DNS заявките на интерфейса се прихващат по подразбиране **19**
* Добавени са нови опции за UDP NAT **20**
* Добавена е поддръжка за `sniff` при предварително съпоставяне **21**
* Уеднаквен е HTTP клиентът **22**
* Уеднаквени са параметрите за HTTP/2 и QUIC **23**
* Поддръжката за ACME е преработена като система от доставчици на сертификати **24**
* Добавени са доставчици на сертификати за Cloudflare Origin CA и Tailscale **25**
* Добавена е имитация на TLS **26**
* Добавени са реализации на TLS за Windows и Apple и на HTTP за Apple **27**
* Добавени са SSH сървър на Tailscale и поддръжка за Taildrop **28**
* Добавена е поддръжка за JSON Schema **29**
* Наборите от правила вече поддържат множество етикети и `initial_path` **30**
* Добавено е условието `package_name_regex` за правила за маршрутизиране, DNS правила и правила без действие
* Добавени са условията `query_client_subnet` и `query_dnssec` за DNS правила и опцията `remove_client_subnet` за действията им
* Добавени са опции за шифъра, MAC и алгоритъма за обмен на ключове при изходящи връзки по SSH
* Добавена е поддръжка за входящи връзки cloudflared
* Добавени са опциите `include_mac_address` и `exclude_mac_address` за TUN
* Добавена е опцията `handshake_timeout` за TLS
* Добавени са опциите `listen_port` и `accept_search_domain` за Tailscale
* Коментарите се запазват при форматиране
* Премахнати са [остарелите функции](/deprecated/), както беше договорено
* Представяме [sing-box за настолни компютри](/clients/desktop/) за Windows и Linux **31**
* Добавена е версия за iOS с джейлбрейк **32**
* Клиентите за Apple, Android и настолни компютри получават автоматично допълване в редактора за JSON, отчет за потреблението на енергия, шифроване на изнасяните отчети и подобрения в механизма за обновяване
* Добавени са каналите beta, testing и oldstable за пакетите за Linux и Docker **33**
* Премахната е поддръжката за go1.24 **34**
* quic-go е обновен до v0.61.0
* gVisor е обновен до 20260727.0
* Tailscale е обновен до v1.102.1
* uTLS е обновен до v1.8.7
* NaiveProxy е обновен до v150.0.7871.63-2

**1**:

Клиентите за платформите на Apple са прехвърлени в нов профил на разработчик в Apple. Клиентите за iOS и tvOS отново са в App Store под името sing-box MT. Потребителите на предишната версия от App Store (sing-box VT) трябва да инсталират новото приложение.

Поради ограничения на разрешенията SFM вече не се предлага в App Store за macOS. Използвайте [самостоятелната версия](/clients/apple/#изтегляне-самостоятелна-версия-за-macos). Профилите и настройките от предишното приложение не се прехвърлят автоматично. Вижте [Миграция](/migration/#мигриране-на-данните-на-самостоятелния-клиент-за-macos-migrate-the-macos-standalone-client-data).

**2**:

Новите крайни точки [клиент OpenVPN](/configuration/endpoint/openvpn-client/) и [сървър OpenVPN](/configuration/endpoint/openvpn-server/) са съвместими със стандартните клиенти и сървъри OpenVPN. Поддържат режим със статичен ключ, стари шифри и хеш функции, съвместими с OpenVPN проверки на сертификатите и опции за адресиране на тунела, изчисляване на MSS, прозорци за защита от повторно предаване, таймери и предоговаряне на TLS. Новият [DNS сървър за OpenVPN](/configuration/dns/server/openvpn/) използва DNS опциите, изпратени от сървърите OpenVPN. Интерактивното удостоверяване на клиенти е достъпно през графичните клиенти на sing-box и [таблото за управление](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Новата крайна точка [клиент OpenConnect](/configuration/endpoint/openconnect/) поддържа VPN сървъри Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure и Juniper Network Connect. Поддържа еднократно вписване (SSO) за AnyConnect, съществуващи сесии за удостоверяване, удостоверяване с OIDC Bearer, компресия за AnyConnect и проверка на хоста от Fortinet чрез [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Новият [DNS сървър за OpenConnect](/configuration/dns/server/openconnect/) използва получените от сървъра резолвери за разделен DNS. Интерактивното удостоверяване е достъпно през графичните клиенти на sing-box и [таблото за управление](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Според Surge затвореният код и ограниченото разпространение могат да попречат на разпознаването на [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell), но през 2026 г. това вече е невъзможно. Snell все още има предимства пред другите протоколи с привидно случаен трафик, като мултиплексиране с пълна семантика на TCP и разнообразни характеристики на трафика. Затова [го реализирахме на Go](https://github.com/SagerNet/sing-snell), без да преоткриваме колелото. Поддържаме всички функции с изключение на QUIC проксито от v5. Поведението е възможно най-близко до официалната реализация, а производителността е поне на същото ниво.

Вижте [Входящи връзки Snell](/configuration/inbound/snell/) и [Изходящи връзки Snell](/configuration/outbound/snell/).

**5**:

Разширихме поддръжката за ICMP прокси от sing-box 1.13.0. Входящият TCP и UDP трафик от слой 3 (TUN, WireGuard и Tailscale) вече може да се препраща директно на същия слой към крайни точки WireGuard и Tailscale, без преобразуване от слой 3 към слой 4.

Новият изход [`bridge`](/configuration/outbound/bridge/) е аналог на `direct` за слой 3. Той препраща трафик от слой 3 (TCP, UDP и ICMP) от TUN или други крайни точки на този слой директно през мрежов интерфейс. Изисква повишени права и се поддържа в Linux, macOS, Windows (чрез WinDivert), Android с права на root и iOS с джейлбрейк. Работи и с условието [`preferred_by`](/configuration/route/rule/#preferred_by) в правилата за маршрутизиране.

Вижте [Предварително съпоставяне](/configuration/shared/pre-match/).

**6**:

Новата опция [`network_namespaces`](/configuration/network-namespace/) задава мрежови пространства от имена в Linux за входящи и изходящи връзки. Те се посочват по етикет в новото поле [`netns`](/configuration/inbound/tun/#netns) на tun и в съществуващите полета `netns` за [слушане](/configuration/shared/listen/#netns) и [свързване](/configuration/shared/dial/#netns).

Типът [`unshare`](/configuration/network-namespace/unshare/) създава пространството от имена при стартиране без права на root. Така sing-box може без такива права да осигури tun (включително `auto_route` и `auto_redirect`) в пространство от имена, в което можете да влезете с `nsenter`.

**7**:

Новата [услуга за API на sing-box](/configuration/service/api/) е gRPC сървър за наблюдение и управление на работещ екземпляр на sing-box. Тя предоставя същия интерфейс, който графичните клиенти използват локално. Той обхваща състоянието на услугата, журналите, групите изходи (избор и тестове на URL адреси), режима Clash, проследяването на връзки и инструменти за проверка на качеството на мрежата, STUN тестове и операции с Tailscale. Чрез опцията [`dashboard`](/configuration/service/api/#dashboard) услугата може също да изтегля, обновява и предоставя [sing-box-dashboard](/configuration/service/api/#dashboard) директно на порта, на който слуша.

Графичните клиенти могат да управляват отдалечени екземпляри на sing-box с активна услуга за API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) е нов уеб клиент за тази услуга с почти същите възможности като графичните клиенти. Публичната версия е достъпна на <http://sing-box-dashboard.sagernet.org> (кратък адрес dash.sing-box.app).

**8**:

Новата команда `sing-box api` е клиент за [услугата за API](/configuration/service/api/) от командния ред. Тя предоставя същите операции като графичните клиенти и таблото за управление.

**9**:

Новите услуги [USB/IP сървър](/configuration/service/usbip-server/) и [USB/IP клиент](/configuration/service/usbip-client/) споделят и свързват USB устройства по протокола [USB/IP](https://usbip.sourceforge.net/). Те използват [sing-usbip](https://github.com/SagerNet/sing-usbip), който добавя възможност за свързване в движение и запазва съвместимостта със стандартния USB/IP. Споделянето на избрани в конфигурацията локални устройства (`provider: default`) става от командния ред в Linux, Windows и macOS и изисква повишени права (в macOS се изискват също компилация с CGO и изключена System Integrity Protection). При `provider: dynamic` графичните клиенти или [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) предоставят устройствата по време на работа чрез услугата за API.

**10**:

Новата [услуга Hysteria Realm](/configuration/service/hysteria-realm/) посредничи при установяване на връзки през NAT за Hysteria2. Сървърите Hysteria2 зад NAT се регистрират в услугата чрез новото поле [`realm`](/configuration/inbound/hysteria2/#realm) за входящи връзки, а клиентите се свързват с тях през нея чрез новото поле [`realm`](/configuration/outbound/hysteria2/#realm) за изходящи връзки. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ограничава връзките с услугата до една версия на IP, а [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) поддържа пренасочване на UDP порт на локалния шлюз чрез UPnP или NAT-PMP.

**11**:

При установяване на връзки клиентите Hysteria2 вече имитират по подразбиране договарянето на QUIC в Chrome. Това затруднява разпознаването на трафика по отпечатъка на договарянето. Тъй като Chrome не обявява поддръжка за Ed25519, договарянето със сървъри със сертификати Ed25519 ще бъде неуспешно. Вижте [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Добавени са също [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) и новият тип обфускация на QUIC трафика `gecko` наред с `salamander`, с възможност за задаване на [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) и [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Полетата за съпоставяне на отговори ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) и [`response_extra`](/configuration/dns/rule/#response_extra)) проверяват оценения DNS отговор. Те се активират с новото поле [`match_response`](/configuration/dns/rule/#match_response) и се попълват от предходно действие [`evaluate`](/configuration/dns/rule_action/#evaluate) на DNS правило. Действието [`respond`](/configuration/dns/rule_action/#respond) може и да върне оценения отговор директно.

`evaluate` може да зададе `tag` на всеки отговор. Така могат да се пазят няколко оценени отговора и да се избират чрез правила `match_response` с етикет. Новото поле [`race`](/configuration/dns/rule_action/#race) позволява паралелно изпълнение на правила, които зависят от отговора. Прилага се първото съвпаднало правило и останалите заявки се отменят. Опцията `speculative` може да стартира заявки `evaluate` и `route`, преди да е ясно кое от паралелно проверяваните правила ще се приложи.

С това остаряват досегашните полета за филтриране на адреси в DNS правила (`ip_cidr` и `ip_is_private` без `match_response`), опцията `strategy` за действия на DNS правила и условието `rule_set_ip_cidr_accept_empty` за DNS правила. И трите ще бъдат премахнати в sing-box 1.16.0. Вижте [Миграция](/migration/#мигриране-на-полетата-за-филтриране-на-адреси-към-съпоставяне-на-отговора-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` и `query_type` в DNS правилата и `query_type` в посочените набори от правила вече действат при всяка проверка на DNS правило. Това включва вътрешни заявки за разрешаване на имена без конкретен DNS сървър (например действие `resolve` на правило за маршрутизиране без зададен `server`). Съчетаването на тези полета с което и да е от остарелите полета от т. **12** в една и съща DNS конфигурация вече не се поддържа и води до грешка при стартиране. Вижте [Миграция](/migration/#промени-в-поведението-на-ip_version-и-query_type-в-dns-правилата-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Съпоставянето на набори от правила винаги е описвано като обединено. Полетата на правилата от набора се смятат за част от правилото, което го посочва. Това описание обаче е интуитивно само за набор с единствено правило `default` без `invert`. Обединеното съпоставяне вече се прилага само в този случай. Всеки друг посочен набор се третира като `other field` и съвпада, ако поне едно от правилата му съвпада самостоятелно. Досегашното поведение в коригираните случаи на практика беше неопределено, нелогично и трудно за разбиране. Затова смятаме, че промяната запазва съвместимостта, освен за конфигурации, които са работили, без авторите им да разбират защо.

**15**:

Оптимистичният DNS кеш връща веднага кеширан отговор с изтекъл срок и го обновява във фонов режим. Това намалява закъснението при най-бавните повторни заявки. Включва се с [`optimistic`](/configuration/dns/#optimistic) в настройките за DNS и може да се запазва между рестартиранията чрез новата опция [`store_dns`](/configuration/experimental/cache-file/#store_dns) за файла на кеша. Действията на DNS правила и действието `resolve` за маршрутизиране разполагат и с поле [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) за отделни заявки.

С това остаряват опцията `independent_cache` за DNS и опцията `store_rdrc` за файла на кеша (заменена с `store_dns`). И двете ще бъдат премахнати в sing-box 1.16.0. Вижте [Миграция](/migration/#мигриране-на-независимия-dns-кеш-migrate-independent-dns-cache).

**16**:

Добавени са опцията [`dns.timeout`](/configuration/dns/#timeout) и полето `timeout` в [`domain_resolver`](/configuration/dns/rule_action/#timeout). Стойността на опцията може да се променя за отделни заявки чрез [действие на DNS правило](/configuration/route/rule_action/#timeout) или [действието `resolve` за маршрутизиране](/configuration/shared/dial/#domain_resolver).

**17**:

Новият [DNS сървър за mDNS](/configuration/dns/server/mdns/) изпраща заявки чрез групово предаване в локалната мрежа. Стандартният [локален DNS сървър](/configuration/dns/server/local/) обработва също `*.local.` и обратните DNS зони за IPv4/IPv6 адреси, валидни само в рамките на локалната връзка. С новата опция [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) той отговаря за имена на хостове от една част чрез [резолвера за съседи](/configuration/shared/neighbor/).

Новото условие [`preferred_by`](/configuration/dns/rule/#preferred_by) за DNS правила съпоставя домейните, които изброените DNS сървъри смятат за предпочитани имена. Поддържат се типовете сървъри `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` и `resolved`.

**18**:

Добавени са условия за съпоставяне на устройства в локалната мрежа по MAC адрес и име на хост чрез [откриване на съседи](/configuration/shared/neighbor/). Поддържат се в Linux, macOS и графичните клиенти за Android и macOS.

Вижте [Правило за маршрутизиране](/configuration/route/rule/#source_mac_address) и [Правило за DNS](/configuration/dns/rule/#source_mac_address).

**19**:

За входящи връзки TUN са добавени [`dns_mode`](/configuration/inbound/tun/#dns_mode) и [`dns_address`](/configuration/inbound/tun/#dns_address). Стандартният режим `hijack` вече задава DNS за интерфейса чрез средствата на платформата (`systemd-resolved` в Linux и DNS по интерфейси в Windows и платформите на Apple) и настройва системно прихващане на DNS заявки (правило `iproute2` в Linux, DNAT чрез nftables при включена `auto_redirect` и филтри WFP в Windows при включена `strict_route`).

**20**:

Новите полета [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) и [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) за [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) задават начина на съпоставяне и филтриране при NAT и максималния брой сесии UDP NAT за входящи връзки TUN и TProxy и за крайната точка WireGuard.

**21**:

Действието `sniff` вече работи при предварително съпоставяне на UDP връзки.

Вижте [Предварително съпоставяне](/configuration/shared/pre-match/#sniff).

**22**:

Новата опция [`http_clients`](/configuration/shared/http-client/) на най-горно ниво задава HTTP клиенти за многократна употреба (реализация, версия, настройки за свързване, TLS, параметри за HTTP/2 и QUIC). Компонентите, които изпращат HTTP заявки — отдалечени набори от правила, доставчици на сертификати ACME и Cloudflare Origin CA и `verify_client_url` на DERP — вече приемат вграден обект за HTTP клиент или етикет на запис в `http_clients`. Те заместват досегашните полета за свързване и TLS във всеки компонент.

[`route.default_http_client`](/configuration/route/#default_http_client) избира клиента по подразбиране за отдалечени набори от правила. Досегашното резервно поведение (използване на изхода по подразбиране, когато `http_clients` е изцяло празно) е остаряло и ще отпадне в sing-box 1.16.0 заедно със старата опция `download_detour` за отдалечени набори от правила.

**23**:

Параметрите за [HTTP/2](/configuration/shared/http2/) и [QUIC](/configuration/shared/quic/) вече са общи за изходите, базирани на QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)), и за HTTP клиентите с HTTP/2 или HTTP/3.

Полетата за настройка на Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` и `disable_mtu_discovery` са остарели и ще бъдат премахнати в sing-box 1.16.0.

**24**:

Вградените в TLS опции за ACME са остарели. Заменя ги системата от [доставчици на сертификати](/configuration/shared/certificate-provider/), посочвани чрез новото поле [`certificate_provider`](/configuration/shared/tls/#certificate_provider) за TLS. Доставчикът [ACME](/configuration/shared/certificate-provider/acme/) добавя опциите `account_key`, `key_type`, `profile` (включително сертификати за IP адреси) и `http_client`, а доставчиците за [проверка DNS-01](/configuration/shared/dns01_challenge/) получават опциите `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` и `override_domain`. Вижте [Миграция](/migration/#мигриране-на-вградения-acme-към-доставчик-на-сертификати-migrate-inline-acme-to-certificate-provider).

**25**:

Вижте [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) и [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Добавени са полетата [`spoof`](/configuration/shared/tls/#spoof) и [`spoof_method`](/configuration/shared/tls/#spoof_method) за изходящи TLS връзки и [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) и [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) за действия на правила за маршрутизиране. При включване преди същинското договаряне се изпраща подправено съобщение ClientHello с разрешено SNI, за да се заблудят междинните устройства, филтриращи по SNI. Изискват се `CAP_NET_RAW` и `CAP_NET_ADMIN` или права на root в Linux и macOS и администраторски права в Windows (ARM64 не се поддържа).

**27**:

Новата стойност `windows` за [`engine`](/configuration/shared/tls/#engine) при изходящи връзки с TLS насочва договарянето на TLS през Schannel чрез SSPI в Windows от компилация 17763 нататък.

Новата стойност `apple` за `engine` при изходящи връзки с TLS насочва договарянето на TLS през `Network.framework`, а стойността `apple` за [`engine` на HTTP клиента](/configuration/shared/http-client/#engine) насочва HTTP заявките през `NSURLSession`.

**28**:

Новото поле [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) стартира SSH сървър на Tailscale на порт 22 в мрежата tailnet. Достъпът се управлява от списъка за контрол на достъпа (ACL) за SSH в административната конзола на Tailscale.

Крайните точки [Tailscale](/configuration/endpoint/tailscale/) вече поддържат и [Taildrop](https://tailscale.com/kb/1106/taildrop). Получените файлове се съхраняват в директорията, зададена с [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Можете да изпращате и управлявате файлове чрез графичните клиенти, таблото за управление или командата `sing-box api`.

**29**:

sing-box вече предоставя [JSON Schema](/configuration/schema/) за конфигурацията си, което позволява автоматично допълване и проверка в съвместими редактори. Можете да изберете схемата от документацията чрез новото поле `$schema` на най-горно ниво. Новата команда `sing-box schema` генерира схема за текущия изпълним файл и етикетите, с които е компилиран.

**30**:

Полето [`tag`](/configuration/rule-set/#tag) за набори от правила вече приема списък с етикети за едновременно задаване на няколко набора с общи настройки. За всеки набор съответният етикет замества `{tag}` в `path` или `url`. Новата опция [`initial_path`](/configuration/rule-set/#initial_path) задава начално съдържание за отдалечени набори от правила.

**31**:

Новият клиент [sing-box за настолни компютри](/clients/desktop/) предлага същите възможности като останалите стандартни графични клиенти на sing-box. Предлага се за Windows 10+ (x64 / x86 / arm64) и Linux (x64 / arm64 / armv7l) в [изданията в GitHub](https://github.com/SagerNet/sing-box/releases).

**32**:

Налична е нова компилация на клиента [sing-box за Apple](/clients/apple/) за iOS с джейлбрейк. Тя се разпространява като пакет `.deb` за iOS 15.0+ с rootless джейлбрейк чрез [изданията в GitHub](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). За разлика от версиите от App Store и TestFlight тя може да стартира [SSH сървър на Tailscale](/configuration/endpoint/tailscale/#ssh_server) на устройството и поддържа [съпоставяне по процес](/configuration/route/rule/#process_name) в правилата за маршрутизиране и DNS.

**33**:

Пакетите за Linux и образите за Docker вече се публикуват в четири канала — `sing-box` / `latest` (стабилна версия), `sing-box-beta` / `latest-beta` (предварителна стабилна версия), `sing-box-testing` / `latest-testing` (тестов клон) и `sing-box-oldstable` / `latest-oldstable` (предишен стабилен клон).

**34**:

Поради трудности с поддръжката компилирането на sing-box 1.14.0 изисква Go 1.25 или по-нова версия.

#### 1.14.0-rc.5

* Поправки и подобрения

#### 1.13.21

* Поправки и подобрения

#### 1.14.0-rc.4

* Поправки и подобрения

#### 1.13.20

* Поправки и подобрения

#### 1.14.0-rc.2

* Клиентите за платформите на Apple са прехвърлени в нов профил на разработчик в Apple **1**
* Поправки и подобрения

**1**:

За самостоятелния клиент за macOS профилите и настройките не се прехвърлят автоматично. Вижте [Миграция](/migration/#мигриране-на-данните-на-самостоятелния-клиент-за-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Поправки и подобрения

#### 1.13.19

* Поправки и подобрения

#### 1.14.0-beta.16

* Поправки и подобрения

#### 1.14.0-beta.15

* Добавена е командата `api` **1**
* Добавена е поддръжка за Taildrop **2**
* Добавена е опцията `listen_port` за крайната точка Tailscale
* Поправки и подобрения

**1**:

Новата команда `sing-box api` е клиент за [услугата за API](/configuration/service/api/) от командния ред. Тя предоставя същите операции като графичните клиенти и таблото за управление.

**2**:

Крайните точки [Tailscale](/configuration/endpoint/tailscale/) вече поддържат [Taildrop](https://tailscale.com/kb/1106/taildrop), функцията на Tailscale за споделяне на файлове. Получените файлове се съхраняват в директорията, зададена с новата опция [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (по подразбиране `Taildrop`). Можете да изпращате и управлявате файлове чрез графичните клиенти, таблото за управление или новата команда `sing-box api`.

#### 1.14.0-beta.14

* Поправки и подобрения

#### 1.13.18

* naiveproxy е обновен до v150.0.7871.63-1
* Поправки и подобрения

#### 1.14.0-beta.10

* Поправки и подобрения

#### 1.14.0-beta.7

* Добавена е имитация на QUIC отпечатъка на Chrome в Hysteria2 **1**
* quic-go е обновен до v0.61.0
* tailscale е обновен до v1.102.1
* gvisor е обновен до 20260727.0
* Поправки и подобрения

**1**:

При установяване на връзки клиентите Hysteria2 вече имитират по подразбиране договарянето на QUIC в Chrome. Това затруднява разпознаването на трафика по отпечатъка на договарянето. Тъй като Chrome не обявява поддръжка за Ed25519, договарянето със сървъри със сертификати Ed25519 ще бъде неуспешно. Вижте [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Метаданните на клиента вече се премахват по подразбиране от заявките на AnyTLS **1**
* naiveproxy е обновен до v150.0.7871.63-1
* Поправки и подобрения

**1**:

Установихме, че клиентът AnyTLS изпраща метаданни, които **сървърът с отворен код не използва**. Има сведения, че доставчици ги използват за профилиране и дискриминация на потребители. Вече оставяме това поле празно по подразбиране и можете да го настроите. Вижте [Метаданни на клиента AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Метаданните на клиента вече се премахват по подразбиране от заявките на AnyTLS **1**
* Поправки и подобрения

**1**:

Установихме, че клиентът AnyTLS изпраща метаданни, които **сървърът с отворен код не използва**. Има сведения, че доставчици ги използват за профилиране и дискриминация на потребители. Вече оставяме това поле празно по подразбиране и можете да го настроите. Вижте [Метаданни на клиента AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Поправки и подобрения

#### 1.13.15

* Поправки и подобрения

#### 1.14.0-beta.2

* Добавена е поддръжка за [JSON Schema](/configuration/schema/) **1**
* Поправки и подобрения

**1**:

sing-box вече предоставя JSON Schema за конфигурацията си, което позволява автоматично допълване и проверка в съвместими редактори. Можете да изберете схемата от документацията чрез новото поле `$schema` на най-горно ниво. Новата команда `sing-box schema` генерира схема за текущия изпълним файл и етикетите, с които е компилиран.

Подобрихме и редактора за JSON в графичните клиенти за macOS, Android, Windows и Linux и добавихме автоматично допълване въз основа на схемата.

#### 1.14.0-beta.1

* Уточнено е как се съпоставят наборите от правила в досега неопределените случаи **1**
* Добавена е поддръжка за паралелна оценка на DNS отговори **2**
* Поправки и подобрения

**1**:

Съпоставянето на набори от правила винаги е описвано като обединено. Полетата на правилата от набора се смятат за част от правилото, което го посочва. Това описание обаче е интуитивно само за набор с единствено правило `default` без `invert`. Обединеното съпоставяне вече се прилага само в този случай. Всеки друг посочен набор се третира като `other field` и съвпада, ако поне едно от правилата му съвпада самостоятелно. Досегашното поведение в коригираните случаи на практика беше неопределено, нелогично и трудно за разбиране. Затова смятаме, че промяната запазва съвместимостта, освен за конфигурации, които са работили, без авторите им да разбират защо.

**2**:

Действието [`evaluate`](/configuration/dns/rule_action/#evaluate) вече може да зададе `tag` на всеки отговор. Така могат да се пазят няколко оценени отговора и да се избират чрез правила [`match_response`](/configuration/dns/rule/#match_response) с етикет. Новото поле [`race`](/configuration/dns/rule_action/#race) позволява паралелно изпълнение на правила, които зависят от отговора. Прилага се първото съвпаднало правило и останалите заявки се отменят. Новата опция `speculative` може да стартира заявки `evaluate` и `route`, преди да е ясно кое от паралелно проверяваните правила ще се приложи. Това намалява закъснението, но някои заявки може да останат неизползвани.

#### 1.14.0-alpha.50

* Подобрена е съвместимостта с други реализации на OpenVPN **1**
* Подобрена е съвместимостта с други реализации на OpenConnect **2**
* Добавена е поддръжка за проверка на хоста от Fortinet **3**
* Поправки и подобрения

**1**:

Клиентът и сървърът OpenVPN вече са съвместими с повече инсталации благодарение на режима със статичен ключ, допълнителните стари шифри и хеш функции и съвместимите с OpenVPN проверки за предназначението и профила на сертификата, употребата и разширената употреба на ключа. Поддържат и повече опции на OpenVPN за адресиране на тунела, изчисляване на MSS, прозорци за защита от повторно предаване, таймери и предоговаряне на TLS. Новият [DNS сървър за OpenVPN](/configuration/dns/server/openvpn/) може да използва както новите, така и старите DNS опции, изпратени от сървърите OpenVPN. Сървърът на sing-box може да изпраща и двата формата.

**2**:

Клиентът OpenConnect вече поддържа съществуващи сесии за удостоверяване, удостоверяване с OIDC Bearer, допълнителни полета за идентификация на платформата и мобилния клиент AnyConnect, компресия за AnyConnect и настройки за MTU, DPD, интервала за повторно свързване, поддържането на TCP връзката, доверието в TLS и фиксирането на сертификати. Новият [DNS сървър за OpenConnect](/configuration/dns/server/openconnect/) може да използва получените от сървъра резолвери за разделен DNS, а при включена опция и общите резолвери.

**3**:

Крайната точка [клиент OpenConnect](/configuration/endpoint/openconnect/) вече може да изпраща резултати от проверката на хоста от Fortinet чрез новата опция [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Добавена е поддръжка за SSO в AnyConnect **1**
* Добавена е поддръжка за Linux в [настолния клиент](/clients/desktop/) **2**
* Поправки и подобрения

**1**:

Крайната точка [клиент OpenConnect](/configuration/endpoint/openconnect/) вече поддържа еднократно вписване (SSO) за сървъри Cisco AnyConnect през графичните клиенти на sing-box.

**2**:

Клиентът [sing-box за настолни компютри](/clients/desktop/) вече е достъпен за Linux (x64 / arm64 / armv7l) в [изданията в GitHub](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Добавена е поддръжка за клиенти и сървъри OpenVPN **1**
* Добавена е поддръжка за клиента OpenConnect **2**
* Поправки и подобрения

**1**:

Новите крайни точки [клиент OpenVPN](/configuration/endpoint/openvpn-client/) и [сървър OpenVPN](/configuration/endpoint/openvpn-server/) са съвместими със стандартните клиенти и сървъри OpenVPN. Интерактивното удостоверяване на клиенти е достъпно през графичните клиенти на sing-box и [таблото за управление](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Новата крайна точка [клиент OpenConnect](/configuration/endpoint/openconnect/) поддържа VPN сървъри Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure и Juniper Network Connect. Интерактивното удостоверяване е достъпно през графичните клиенти на sing-box и [таблото за управление](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Добавена е поддръжка за множество етикети за наборите от правила **1**
* Добавени са нови опции за UDP NAT **2**
* Поправки и подобрения

**1**:

Полето [`tag`](/configuration/rule-set/#tag) за набори от правила вече приема списък с етикети за едновременно задаване на няколко набора с общи настройки. За всеки набор съответният етикет замества `{tag}` в `path` или `url`.

**2**:

Новите полета [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) и [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) за [UDP NAT](/configuration/shared/udp-nat/#udp_nat_max) задават начина на съпоставяне и филтриране при NAT и максималния брой сесии UDP NAT за входящи връзки TUN и TProxy и за крайната точка WireGuard.

#### 1.14.0-alpha.45

* Подобрен е клиентът за Windows **1**
* Поправки и подобрения

**1**:

[Клиентът за Windows](/clients/desktop/) вече включва механизъм за обновяване и поддържа споделяне на профили на sing-box и JSON файлове чрез средствата на Windows. Поправен е и SSH терминалът на Tailscale. В графичния клиент [SSH сървърът на Tailscale](/configuration/endpoint/tailscale/#ssh_server) вече може да отваря сесии за всеки локален потребител. В клиента за командния ред те остават ограничени до потребителя, от чието име работи sing-box. Конфигурации, които използват права извън мрежовите, вече се отхвърлят по подразбиране. Можете да ги разрешите в незащитен режим.

#### 1.14.0-alpha.44

* Представяме [новия ни клиент за Windows](/clients/desktop/) **1**
* Поправки и подобрения

**1**:

Новият [клиент за Windows](/clients/desktop/) предлага същите възможности като останалите стандартни графични клиенти на sing-box. Предлага се за Windows 10+ (x64 / x86 / arm64) като инсталационна програма в [изданията в GitHub](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Добавена е поддръжка за мрежови пространства от имена **1**
* Поправки и подобрения

**1**:

Новата опция [`network_namespaces`](/configuration/network-namespace/) задава мрежови пространства от имена в Linux за входящи и изходящи връзки. Те се посочват по етикет в новото поле [`netns`](/configuration/inbound/tun/#netns) на tun и в съществуващите полета `netns` за [слушане](/configuration/shared/listen/#netns) и [свързване](/configuration/shared/dial/#netns).

Типът [`unshare`](/configuration/network-namespace/unshare/) създава пространството от имена при стартиране без права на root. Така sing-box може без такива права да осигури tun (включително `auto_route` и `auto_redirect`) в пространство от имена, в което можете да влезете с `nsenter`.

#### 1.14.0-alpha.42

* Поправки и подобрения

#### 1.14.0-alpha.41

* Добавена е поддръжка за мрежов мост в Windows **1**
* Добавена е поддръжка за `preferred_by` за мрежовия мост **2**
* Добавена е възможност за ограничаване на версията на IP за Hysteria2 Realm **3**
* Добавено е пренасочване на портове за Hysteria2 Realm **4**
* Поправки и подобрения

**1**:

Изходът [`bridge`](/configuration/outbound/bridge/) вече се поддържа в Windows чрез WinDivert и изисква администраторски права.

**2**:

Изходът [`bridge`](/configuration/outbound/bridge/) вече работи с условието [`preferred_by`](/configuration/route/rule/#preferred_by) в правилата за маршрутизиране. Препоръчваме да използвате `preferred_by` като условие в правилото `route`. То съвпада само при [предварително съпоставяне](/configuration/shared/pre-match/) и изключва локални адреси, които не могат да се маршрутизират.

**3**:

Новото поле [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) за входящи и изходящи връзки ограничава връзките с Realm (STUN, пробиване на NAT и получения път за QUIC) до една версия на IP.

**4**:

Новото поле [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) за входящи и изходящи връзки поддържа пренасочване на UDP порт на локалния шлюз чрез UPnP или NAT-PMP. Това повишава надеждността на пробиването на NAT при шлюзове с такава поддръжка.

#### 1.14.0-alpha.40

* Добавен е изходящ мост **1**
* Поправки и подобрения

**1**:

Новият изход `bridge` е аналог на `direct` за слой 3. Той препраща трафик от слой 3 (TCP, UDP и ICMP) от TUN или други крайни точки на този слой директно през мрежов интерфейс, без преобразуване от слой 3 към слой 4. Изисква повишени права и се поддържа в Linux, macOS, Android с права на root и iOS с джейлбрейк.

Вижте [Мост](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Добавена е поддръжка за препращане на слой 3 **1**
* Поправки и подобрения

**1**:

Разширихме поддръжката за ICMP прокси от sing-box 1.13.0. Входящият TCP и UDP трафик от слой 3 (TUN, WireGuard и Tailscale) вече може да се препраща директно на същия слой към крайни точки WireGuard и Tailscale, без преобразуване от слой 3 към слой 4.

Вижте [Предварително съпоставяне](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Добавена е поддръжка за протокола Snell **1**
* Поправки и подобрения

**1**:

Според Surge затвореният код и ограниченото разпространение могат да попречат на разпознаването на [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell), но през 2026 г. това вече е невъзможно. Snell все още има предимства пред другите протоколи с привидно случаен трафик, като мултиплексиране с пълна семантика на TCP и разнообразни характеристики на трафика. Затова [го реализирахме на Go](https://github.com/SagerNet/sing-snell), без да преоткриваме колелото. Поддържаме всички функции с изключение на QUIC проксито от v5. Поведението е възможно най-близко до официалната реализация, а производителността е поне на същото ниво.

Вижте [Входящи връзки Snell](/configuration/inbound/snell/) и [Изходящи връзки Snell](/configuration/outbound/snell/).

#### 1.13.14

* Поправки и подобрения

#### 1.14.0-alpha.33

* Добавена е версия за iOS с джейлбрейк **1**
* Поправки и подобрения

**1**:

Налична е нова компилация на клиента [sing-box за Apple](/clients/apple/) за iOS с джейлбрейк. Тя се разпространява като пакет `.deb` за iOS 15.0+ с rootless джейлбрейк чрез [изданията в GitHub](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). За разлика от версиите от App Store и TestFlight тя може да стартира [SSH сървър на Tailscale](/configuration/endpoint/tailscale/#ssh_server) на устройството и поддържа [съпоставяне по процес](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` и др.) в правилата за маршрутизиране и DNS.

#### 1.14.0-alpha.32

* Добавена е поддръжка за табло за управление в услугата за API **1**
* Добавена е услуга за USB/IP **2**
* Поправки и подобрения

**1**:

[Услугата за API на sing-box](/configuration/service/api/) вече може да изтегля, обновява и предоставя [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) директно на порта, на който слуша. Това се настройва с новата опция [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Новите услуги [USB/IP сървър](/configuration/service/usbip-server/) и [USB/IP клиент](/configuration/service/usbip-client/) споделят и свързват USB устройства по протокола [USB/IP](https://usbip.sourceforge.net/). Те използват [sing-usbip](https://github.com/SagerNet/sing-usbip), който добавя възможност за свързване в движение и запазва съвместимостта със стандартния USB/IP. Споделянето на избрани в конфигурацията локални устройства (`provider: default`) става от командния ред в Linux, Windows и macOS и изисква повишени права (в macOS се изискват също компилация с CGO и изключена System Integrity Protection). При `provider: dynamic` графичните клиенти за macOS и Android или [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) предоставят устройствата по време на работа чрез услугата за API.

#### 1.14.0-alpha.31

* Поправки и подобрения

#### 1.14.0-alpha.30

* Представяме услугата за API на sing-box **1**
* Представяме дистанционно управление за платформите на Apple и Android **2**
* Представяме таблото за управление на sing-box **3**
* Поправки и подобрения

**1**:

Новата [услуга за API на sing-box](/configuration/service/api/) е gRPC сървър за наблюдение и управление на работещ екземпляр на sing-box. Тя предоставя същия интерфейс, който графичните клиенти използват локално. Той обхваща състоянието на услугата, журналите, групите изходи (избор и тестове на URL адреси), режима Clash, проследяването на връзки и инструменти за проверка на качеството на мрежата, STUN тестове и операции с Tailscale.

**2**:

Графичните клиенти за платформите на Apple и Android вече могат да управляват отдалечени екземпляри на sing-box с работеща услуга за API. Задайте отдалечените сървъри (URL адрес и тайна) в настройките. След това можете да превключвате между локалната услуга и отдалечените екземпляри в таблото за управление и на страниците за журнали, връзки, групи и инструменти.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) е нов уеб клиент за услугата за API с почти същите възможности като графичните клиенти. Публичната версия е достъпна на <http://sing-box-dashboard.sagernet.org> (кратък адрес dash.sing-box.app).

#### 1.14.0-alpha.29

* Поправки и подобрения

#### 1.13.13

* Поправки и подобрения

#### 1.14.0-alpha.27

* Добавен е SSH сървър на Tailscale **1**
* Поправки и подобрения

**1**:

За крайните точки [Tailscale](/configuration/endpoint/tailscale/#ssh_server) е добавено поле [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), което стартира SSH сървър на Tailscale на порт 22 в мрежата tailnet. Достъпът се управлява чрез списъка за контрол на достъпа (ACL) за SSH в административната конзола на Tailscale. Той съпоставя всяка връзка с локален потребител (поведението зависи от платформата, а iOS и tvOS все още не се поддържат). Стойността може да е `true` (равностойно на `{ "enabled": true }`) или обект с допълнителни настройки за [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) и [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Добавена е обфускация gecko за Hysteria2 **1**
* Поправки и подобрения

**1**:

Наред с `salamander` вече се поддържа и `gecko` като нов тип обфускация на QUIC трафика за [входящи](/configuration/inbound/hysteria2/#obfstype) и [изходящи](/configuration/outbound/hysteria2/#obfstype) връзки Hysteria2. Gecko позволява да зададете [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (по подразбиране 512) и [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (по подразбиране 1200).

#### 1.14.0-alpha.25

* Полетата за свързване на крайната точка Tailscale вече не се считат за остарели, а полето `control_http_client` е премахнато **1**
* Поправки и подобрения

**1**:

Полето `control_http_client` за крайни точки [Tailscale](/configuration/endpoint/tailscale/), въведено във версия `1.14.0-alpha.13`, е премахнато, а [полетата за свързване](/configuration/endpoint/tailscale/#полета-за-свързване-dial-fields) вече не се считат за остарели.

#### 1.13.12

* naiveproxy е обновен до v148.0.7778.96-1
* Поправки и подобрения

#### 1.14.0-alpha.22

* Добавени са услугата Hysteria Realm и поддръжка за преминаване през NAT в Hysteria2 **1**
* Поправки и подобрения

**1**:

Новата [услуга Hysteria Realm](/configuration/service/hysteria-realm/) посредничи при установяване на връзки през NAT за Hysteria2. Сървърите Hysteria2 зад NAT се регистрират в услугата чрез новото поле [`realm`](/configuration/inbound/hysteria2/#realm) за входящи връзки, а клиентите се свързват с тях през нея чрез новото поле [`realm`](/configuration/outbound/hysteria2/#realm) за изходящи връзки.

#### 1.14.0-alpha.21

* Режимът за DNS на TUN вече може да се задава, а DNS заявките на интерфейса се прихващат по подразбиране **1**
* Добавен е DNS сървър за mDNS **2**
* Добавено е условието `preferred_by` за DNS правила **3**
* Добавено е разрешаване на имена на хостове чрез данни за съседите в локалния DNS сървър **4**
* NaiveProxy е обновен до 148.0.7778.96-1
* Добавени са още методи за имитация на TLS и поддръжка в действията на правила за маршрутизиране **5**
* Поправки и подобрения

**1**:

За входящи връзки TUN са добавени [`dns_mode`](/configuration/inbound/tun/#dns_mode) и [`dns_address`](/configuration/inbound/tun/#dns_address). Стандартният режим `hijack` вече задава DNS за интерфейса чрез средствата на платформата (`systemd-resolved` в Linux и DNS по интерфейси в Windows и платформите на Apple) и настройва системно прихващане на DNS заявки (правило `iproute2` в Linux, DNAT чрез nftables при включена `auto_redirect` и филтри WFP в Windows при включена `strict_route`).

**2**:

Новият [DNS сървър за mDNS](/configuration/dns/server/mdns/) изпраща заявки чрез групово предаване в локалната мрежа. Стандартният [локален DNS сървър](/configuration/dns/server/local/) обработва също `*.local.` и обратните DNS зони за IPv4/IPv6 адреси, валидни само в рамките на локалната връзка.

**3**:

Новото условие [`preferred_by`](/configuration/dns/rule/#preferred_by) за DNS правила съпоставя домейни, които изброените DNS сървъри смятат за предпочитани имена. Поддържат се типовете сървъри `hosts`, `local`, `mdns`, `tailscale` и `resolved`. Примерите за [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) и [Resolved](/configuration/dns/server/resolved/) вече използват това условие вместо досегашното съчетание `evaluate` + `ip_accept_any` + `respond`.

**4**:

В локалния DNS сървър е добавена опцията [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Задайте списък със суфикси, започващи с `.` (например `[".", ".lan"]`). При заявки A/AAAA за имена на хостове от една част с такъв суфикс отговорът се взема от [резолвера за съседи](/configuration/shared/neighbor/) вместо от горестоящия сървър.

**5**:

Добавени са [методите за имитация](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` и `wrong-timestamp`, както и [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) и [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) за действията на правила за маршрутизиране. Така можете да задавате имитация на TLS за отделни правила без настройки на TLS за изходящите връзки.

#### 1.14.0-alpha.20

* Поправки и подобрения

#### 1.14.0-alpha.19

* Коментарите се запазват при форматиране
* Добавени са опции за шифъра, MAC и алгоритъма за обмен на ключове при изходящи връзки по SSH **1**
* Добавени са опции за времето за изчакване на DNS заявки **2**
* Поправки и подобрения

**1**:

Вижте [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Добавени са опцията [`dns.timeout`](/configuration/dns/#timeout) и полето `timeout` в [`domain_resolver`](/configuration/dns/rule_action/#timeout). Стойността на опцията може да се променя за отделни заявки чрез [действие на DNS правило](/configuration/route/rule_action/#timeout) или [действието `resolve` за маршрутизиране](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Добавена е реализация на TLS за Windows **1**
* Поправки и подобрения

**1**:

Новата стойност `windows` за [`engine`](/configuration/shared/tls/#engine) при изходящи връзки с TLS насочва договарянето на TLS през Schannel чрез SSPI. Достъпно е само в Windows от компилация 17763 нататък (Windows 10, версия 1809, Windows Server 2019 или по-нови). TLS 1.3 се договаря само в Windows 11, Windows Server 2022 и по-нови версии.

#### 1.13.11

* Поправена е неизправност при търсене на процеси, появила се във версия 1.13.9
* Поправки и подобрения

#### 1.14.0-alpha.16

* Добавена е поддръжка за профил на ACME за сертификати за IP адреси **1**
* Поправки и подобрения

**1**:

Вижте [Доставчик на сертификати ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Поправена е неизправност при търсене на процеси, появила се във версия 1.13.9

#### 1.14.0-alpha.15

* Добавена е поддръжка за домейни за търсене в DNS на Tailscale **1**
* Поправки и подобрения

**1**:

Вижте [DNS сървър за Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Поправки и подобрения

#### 1.14.0-alpha.13

* Уеднаквен е HTTP клиентът **1**
* Добавени са реализации на HTTP и TLS за платформите на Apple **2**
* Уеднаквени са параметрите за HTTP/2 и QUIC **3**
* Добавена е имитация на TLS **4**
* Поправки и подобрения

**1**:

Новата опция [`http_clients`](/configuration/shared/http-client/) на най-горно ниво задава HTTP клиенти за многократна употреба (реализация, версия, настройки за свързване, TLS, параметри за HTTP/2 и QUIC). Компонентите, които изпращат HTTP заявки — отдалечени набори от правила, доставчици на сертификати ACME и Cloudflare Origin CA, `verify_client_url` на DERP и `control_http_client` на Tailscale — вече приемат вграден обект за HTTP клиент или етикет на запис в `http_clients`. Те заместват досегашните полета за свързване и TLS във всеки компонент.

[`route.default_http_client`](/configuration/route/#default_http_client) избира стандартния HTTP клиент за отдалечени набори от правила. Ако не е зададен, се използва първият запис в `http_clients`. Досегашното резервно поведение (използване на изхода по подразбиране, когато `http_clients` е изцяло празно) е остаряло и ще отпадне в sing-box 1.16.0 заедно със старата опция `download_detour` за отдалечени набори от правила и старите полета за свързване на крайните точки Tailscale.

**2**:

На платформите на Apple новата реализация `apple` е достъпна на две независими места

* Полето [`engine` на HTTP клиента](/configuration/shared/http-client/#engine) насочва HTTP заявките през `NSURLSession`.
* Полето [`engine`](/configuration/shared/tls/#engine) за изходящи TLS връзки насочва договарянето на TLS през `Network.framework` при директни клиентски връзки с TLS през TCP.

Ограниченията на платформата за двете реализации са описани при съответните полета.

**3**:

Параметрите за [HTTP/2](/configuration/shared/http2/) и [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) вече са общи за изходите, базирани на QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)), и за HTTP клиентите с HTTP/2 или HTTP/3.

Полетата за настройка на Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` и `disable_mtu_discovery` са остарели и ще бъдат премахнати в sing-box 1.16.0.

**4**:

Добавени са полетата [`spoof`](/configuration/shared/tls/#spoof) и [`spoof_method`](/configuration/shared/tls/#spoof_method) за изходящи TLS връзки. При включване преди същинското договаряне се изпраща подправено съобщение ClientHello с разрешено SNI, за да се заблудят междинните устройства, филтриращи по SNI. Изискват се `CAP_NET_RAW` и `CAP_NET_ADMIN` или права на root в Linux и macOS и администраторски права в Windows (ARM64 не се поддържа). Имена на сървъри, зададени като IP адреси, се отхвърлят.

#### 1.14.0-alpha.12

* Поправен е DNS сървърът fake-ip, за да връща SUCCESS, когато типът на адреса не е зададен
* Поправки и подобрения

#### 1.13.8

* naiveproxy е обновен до v147.0.7727.49-1
* Поправен е DNS сървърът fake-ip, за да връща SUCCESS, когато типът на адреса не е зададен
* Поправки и подобрения

#### 1.14.0-alpha.11

* Добавен е оптимистичен DNS кеш **1**
* NaiveProxy е обновен до 147.0.7727.49
* Поправки и подобрения

**1**:

Оптимистичният DNS кеш връща веднага кеширан отговор с изтекъл срок и го обновява във фонов режим. Това намалява закъснението при най-бавните повторни заявки. Включва се с [`optimistic`](/configuration/dns/#optimistic) в настройките за DNS и може да се запазва между рестартиранията чрез новата опция [`store_dns`](/configuration/experimental/cache-file/#store_dns) за файла на кеша. Действията на DNS правила и действието `resolve` за маршрутизиране разполагат и с поле [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) за отделни заявки.

С това остаряват опцията `independent_cache` за DNS и опцията `store_rdrc` за файла на кеша (заменена с `store_dns`). И двете ще бъдат премахнати в sing-box 1.16.0. Вижте [Миграция](/migration/#мигриране-на-независимия-dns-кеш-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Добавени са действието `evaluate` за DNS правила и полета за съпоставяне на отговори **1**
* `ip_version` и `query_type` вече важат и за вътрешните DNS заявки **2**
* Добавено е условието `package_name_regex` за правила за маршрутизиране, DNS правила и правила без действие **3**
* Добавена е поддръжка за входящи връзки cloudflared **4**
* Поправки и подобрения

**1**:

Полетата за съпоставяне на отговори ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) и [`response_extra`](/configuration/dns/rule/#response_extra)) проверяват оценения DNS отговор. Те се активират с новото поле [`match_response`](/configuration/dns/rule/#match_response) и се попълват от предходно действие [`evaluate`](/configuration/dns/rule_action/#evaluate) на DNS правило. Действието [`respond`](/configuration/dns/rule_action/#respond) може и да върне оценения отговор директно.

С това остаряват досегашните полета за филтриране на адреси в DNS правила (`ip_cidr` и `ip_is_private` без `match_response`), опцията `strategy` за действия на DNS правила и условието `rule_set_ip_cidr_accept_empty` за DNS правила. И трите ще бъдат премахнати в sing-box 1.16.0. Вижте [Миграция](/migration/#мигриране-на-полетата-за-филтриране-на-адреси-към-съпоставяне-на-отговора-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` и `query_type` в DNS правилата и `query_type` в посочените набори от правила вече действат при всяка проверка на DNS правило. Това включва вътрешни заявки за разрешаване на имена без конкретен DNS сървър (например действие `resolve` на правило за маршрутизиране без зададен `server`). Съчетаването на тези полета с което и да е от остарелите полета от т. **1** в една и съща DNS конфигурация вече не се поддържа и води до грешка при стартиране. Вижте [Миграция](/migration/#промени-в-поведението-на-ip_version-и-query_type-в-dns-правилата-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Вижте [Правило за маршрутизиране](/configuration/route/rule/#package_name_regex), [Правило за DNS](/configuration/dns/rule/#package_name_regex) и [Правило без действие](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Вижте [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Поправки и подобрения

#### 1.13.6

* Поправки и подобрения

#### 1.14.0-alpha.8

* Добавени са профил BBR и случаен интервал за смяна на порта в Hysteria2 **1**
* Поправки и подобрения

**1**:

Вижте [Входящи връзки Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) и [Изходящи връзки Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Поправки и подобрения

#### 1.14.0-alpha.7

* Поправки и подобрения

#### 1.13.4

* Поправки и подобрения

#### 1.14.0-alpha.4

* Поддръжката за ACME е преработена като система от доставчици на сертификати **1**
* Добавен е доставчик на сертификати Cloudflare Origin CA **2**
* Добавен е доставчик на сертификати Tailscale **3**
* Поправки и подобрения

**1**:

Вижте [Доставчик на сертификати](/configuration/shared/certificate-provider/) и [Миграция](/migration/#мигриране-на-вградения-acme-към-доставчик-на-сертификати-migrate-inline-acme-to-certificate-provider).

**2**:

Вижте [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Вижте [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* В изданието са включени пакети APK за OpenWrt и Alpine **1**
* Добавена е поддръжка за по-старата версия macOS 10.13 High Sierra **2**
* Добавена е поддръжка за WebSocket за Responses API в услугата OCM **3**
* Поправки и подобрения

**1**:

Имената на файловете APK за Alpine съдържат `linux`, за да се различават от тези за OpenWrt с префикс `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Изпълнимите файлове за по-стари версии на macOS (със суфикс `-legacy-macos-10.13`) вече поддържат macOS 10.13 High Sierra. Компилирани са с Go 1.25 с корекции от [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Вижте [OCM](/configuration/service/ocm).

#### 1.12.24

* Поправки и подобрения

#### 1.14.0-alpha.2

* В изданието са включени пакети APK за OpenWrt и Alpine **1**
* Добавена е поддръжка за по-старата версия macOS 10.13 High Sierra **2**
* Добавена е поддръжка за WebSocket за Responses API в услугата OCM **3**
* Поправки и подобрения

**1**:

Имената на файловете APK за Alpine съдържат `linux`, за да се различават от тези за OpenWrt с префикс `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Изпълнимите файлове за по-стари версии на macOS (със суфикс `-legacy-macos-10.13`) вече поддържат macOS 10.13 High Sierra. Компилирани са с Go 1.25 с корекции от [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Вижте [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Добавени са условията `source_mac_address` и `source_hostname` за правилата **1**
* Добавени са опциите `include_mac_address` и `exclude_mac_address` за TUN **2**
* NaiveProxy е обновен до 145.0.7632.159 **3**
* Поправки и подобрения

**1**:

Добавени са условия за съпоставяне на устройства в локалната мрежа по MAC адрес и име на хост чрез откриване на съседи. Поддържат се в Linux, macOS и графичните клиенти за Android и macOS.

Вижте [Правило за маршрутизиране](/configuration/route/rule/#source_mac_address), [Правило за DNS](/configuration/dns/rule/#source_mac_address) и [Откриване на съседи](/configuration/shared/neighbor/).

**2**:

Можете да включвате или изключвате устройства от маршрутизирането през TUN по MAC адрес. Поддържа се само в Linux с включени `auto_route` и `auto_redirect`.

Вижте [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Това е обновяване на кодовата база на Chromium, поддържано от Project S. То не е официално обновяване на NaiveProxy.

#### 1.13.2

* Поправки и подобрения

#### 1.13.1

* Поправки и подобрения

#### 1.12.14

* Пренесени са поправки от по-нова версия

#### 1.13.0

Важни промени след версия 1.12

* Добавен е изход NaiveProxy **1**
* Добавена е поддръжка за предварително съпоставяне за `auto_redirect` **2**
* Подобрения в `auto_redirect` **3**
* Добавена е опция за използване на сертификатите от Chrome Root Store **4**
* Добавени са нови опции за доставчиците за проверка ACME DNS-01 **5**
* Добавена е поддръжка за следене на състоянието на Wi-Fi в Linux и Windows **6**
* В настройките за TLS са добавени предпочитани криви, фиксиране на SHA256 хеша на публичния ключ, mTLS и `query_server_name` за ECH **7**
* Добавена е поддръжка за kTLS **8**
* Добавена е поддръжка за проксиране на ICMP ехо заявки (ping) **9**
* Добавени са условията `interface_address`, `network_interface_address` и `default_interface_address` за правилата **10**
* Добавено е условието `preferred_by` за правила за маршрутизиране **11**
* Подобрен е DNS сървърът `local` **12**
* Добавени са опциите `disable_tcp_keep_alive`, `tcp_keep_alive` и `tcp_keep_alive_interval` към полетата за слушане и свързване **13**
* Добавена е опцията `bind_address_no_port` към полетата за свързване **14**
* Добавени са опции за системен интерфейс, сървър за препредаване и обявяване на етикети за крайната точка Tailscale **15**
* Добавена е услугата Claude Code Multiplexer **16**
* Добавена е услугата OpenAI Codex Multiplexer **17**
* Преработен е графичният интерфейс за платформите на Apple и Android
* Добавена е поддръжка за споделяне на конфигурации чрез [QRS](https://github.com/qifi-dev/qrs) за платформите на Apple и Android
* В Android е добавена защита чрез Xposed срещу разпознаване на VPN
* Премахната е поддръжката за go1.23 **18**
* Премахната е поддръжката за Android 5.0 **19**
* uTLS е обновен до v1.8.2 **20**
* quic-go е обновен до v0.59.0
* gVisor е обновен до v20250811
* Tailscale е обновен до v1.92.4

**1**:

Изходът NaiveProxy вече поддържа QUIC, ECH, UDP през TCP и настройка на контрола на претоварването за QUIC.

Достъпно е само на платформите на Apple, в Android, Windows и на някои архитектури с Linux. Всяко издание за Windows включва `libcronet.dll`. Уверете се, че файлът е в същата директория като `sing-box.exe` или в директория, посочена в `PATH`.

Вижте [Изход NaiveProxy](/configuration/outbound/naive/).

**2**:

С `auto_redirect` вече можете да заобикаляте sing-box за определени връзки според правилата за маршрутизиране.

За целта е въведено новото действие `bypass`. Ако правилото съвпадне при предварителното съпоставяне, връзката се установява директно, без да преминава през sing-box.

Тази функция изисква Linux с включена опция `auto_redirect`.

Вижте [Предварително съпоставяне](/configuration/shared/pre-match/) и [Действие на правило](/configuration/route/rule_action/#bypass).

**3**:

За да се избегнат проблеми със съвместимостта, `auto_redirect` вече отхвърля MPTCP връзките по подразбиране. С новата опция `exclude_mptcp` можете да ги насочите извън sing-box.

Добавено е резервно правило iproute2, което се проверява след стандартните системни правила (32766: main, 32767: default). Така трафикът се насочва към таблицата на sing-box, ако в системните таблици няма маршрут. Можете да зададете индекса на правилото с `auto_redirect_iproute2_fallback_rule_index` (по подразбиране 32768).

Вижте [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Към хранилищата за сертификати наред с `mozilla` е добавено `chrome`. И двете изключват сертификатите на сертифициращи органи от Китай.

Вижте [Сертификат](/configuration/certificate/#store).

**5**:

Вижте [Проверка DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box вече може да следи състоянието на Wi-Fi в Linux и Windows за прилагане на правила за маршрутизиране според `wifi_ssid` и `wifi_bssid`.

Вижте [Състояние на Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Вижте [TLS](/configuration/shared/tls/).

**8**:

Добавени са опциите `kernel_tx` и `kernel_rx` за входящи TLS връзки. Те позволяват обработката на TLS да се прехвърли в ядрото чрез `splice(2)` в Linux 5.1+ с TLS 1.3.

Вижте [TLS](/configuration/shared/tls/).

**9**:

sing-box вече може да проксира ICMP ехо заявки (ping). За правилата за маршрутизиране е добавен нов тип мрежа `icmp`. Поддържа се от входове TUN, WireGuard и Tailscale към изходи Direct, WireGuard и Tailscale. Действието `reject` също може да отговаря на ICMP ехо заявки.

**10**:

Добавени са условия за съпоставяне по IP адреси на интерфейсите в правилата за маршрутизиране, DNS правилата и наборите от правила.

**11**:

Съпоставя предпочитаните маршрути на изходите. За Tailscale това са домейните на MagicDNS и разрешените IP адреси на отсрещните възли, а за WireGuard — разрешените IP адреси на отсрещните възли.

**12**:

DNS сървърът `local` вече използва системните средства за разрешаване на имена — `getaddrinfo`/libresolv на платформите на Apple и systemd-resolved през D-Bus в Linux. Можете да изключите това поведение с новата опция `prefer_go`.

Вижте [Локален DNS](/configuration/dns/server/local/).

**13**:

Началният интервал по подразбиране за TCP keep-alive е намален от 10 на 5 минути.

Вижте [Полета за свързване](/configuration/shared/dial/#tcp_keep_alive).

**14**:

В Linux е добавена поддръжка за опцията `IP_BIND_ADDRESS_NO_PORT` на сокета при изрично обвързване с адрес на източника.

Това позволява повторно използване на един и същ изходен порт за множество връзки и подобрява мащабируемостта на проксито при много едновременни връзки.

Вижте [Полета за свързване](/configuration/shared/dial/#bind_address_no_port).

**15**:

Крайната точка Tailscale вече може да създава системен интерфейс TUN за пряка обработка на трафика. Добавени са опциите `relay_server_port` и `relay_server_static_endpoints` за входящи връзки за препредаване и `advertise_tags` за обявяване на етикети за ACL.

Вижте [Крайна точка Tailscale](/configuration/endpoint/tailscale/).

**16**:

Услугата CCM (Claude Code Multiplexer) дава отдалечен достъп до локалния Ви абонамент за Claude Code чрез собствени токени, без да е нужно удостоверяване с OAuth на отдалечените клиенти.

Вижте [CCM](/configuration/service/ccm).

**17**:

Вижте [OCM](/configuration/service/ocm).

**18**:

Поради трудности с поддръжката компилирането на sing-box 1.13.0 изисква Go 1.24 или по-нова версия.

**19**:

Поради трудности с поддръжката sing-box 1.13.0 ще бъде последната версия с поддръжка за Android 5.0 и то само в отделна компилация за по-стари устройства (със суфикс `-legacy-android-5`).

За самостоятелните изпълними файлове минималната версия е повишена до Android 6.0, тъй като Termux изисква Android 7.0 или по-нова версия.

**20**:

С тази актуализация е добавено липсващото разширение за допълване на данните в отпечатъците на Chrome 120+.

В документацията е добавено и предупреждение за уязвимостите на uTLS при разпознаване по отпечатък. Поради основни архитектурни ограничения не препоръчваме uTLS за заобикаляне на цензура. За защита срещу разпознаване по TLS отпечатък използвайте NaiveProxy.

#### 1.12.23

* Поправки и подобрения

#### 1.13.0-rc.5

* Добавена е поддръжка за `mipsle`, `mips64le`, `riscv64` и `loong64` за изхода NaiveProxy

#### 1.12.22

* Поправки и подобрения

#### 1.13.0-rc.3

* Поправки и подобрения

#### 1.12.21

* Поправки и подобрения

#### 1.13.0-rc.2

* Поправки и подобрения

#### 1.12.20

* Поправки и подобрения

#### 1.13.0-rc.1

* Поправки и подобрения

#### 1.12.19

* Поправки и подобрения

#### 1.13.0-beta.8

* Добавено е резервно правило за маршрутизиране за `auto_redirect` **1**
* Поправки и подобрения

**1**:

Добавено е резервно правило iproute2, което се проверява след стандартните системни правила (32766: main, 32767: default). Така трафикът се насочва към таблицата на sing-box, ако в системните таблици няма маршрут.

Можете да зададете индекса на правилото с `auto_redirect_iproute2_fallback_rule_index` (по подразбиране 32768).

#### 1.12.18

* Добавено е резервно правило за маршрутизиране за `auto_redirect` **1**
* Поправки и подобрения

**1**:

Добавено е резервно правило iproute2, което се проверява след стандартните системни правила (32766: main, 32767: default). Така трафикът се насочва към таблицата на sing-box, ако в системните таблици няма маршрут.

Можете да зададете индекса на правилото с `auto_redirect_iproute2_fallback_rule_index` (по подразбиране 32768).

#### 1.13.0-beta.6

* uTLS е обновен до v1.8.2 **1**
* Поправки и подобрения

**1**:

С тази актуализация е добавено липсващото разширение за допълване на данните в отпечатъците на Chrome 120+.

В документацията е добавено и предупреждение за уязвимостите на uTLS при разпознаване по отпечатък. Поради основни архитектурни ограничения не препоръчваме uTLS за заобикаляне на цензура. За защита срещу разпознаване по TLS отпечатък използвайте NaiveProxy.

#### 1.12.17

* uTLS е обновен до v1.8.2 **1**
* Поправки и подобрения

**1**:

С тази актуализация е добавено липсващото разширение за допълване на данните в отпечатъците на Chrome 120+.

В документацията е добавено и предупреждение за уязвимостите на uTLS при разпознаване по отпечатък. Поради основни архитектурни ограничения не препоръчваме uTLS за заобикаляне на цензура. За защита срещу разпознаване по TLS отпечатък използвайте NaiveProxy.

#### 1.13.0-beta.5

* Поправки и подобрения

#### 1.12.16

* Поправки и подобрения

#### 1.13.0-beta.4

* Добавена е поддръжка за споделяне на конфигурации чрез [QRS](https://github.com/qifi-dev/qrs) за платформите на Apple и Android
* В Android е добавена защита чрез Xposed срещу разпознаване на VPN
* quic-go е обновен до v0.59.0
* Поправки и подобрения

#### 1.13.0-beta.2

* Добавена е опцията `bind_address_no_port` към полетата за свързване **1**
* Поправки и подобрения

**1**:

В Linux е добавена поддръжка за опцията `IP_BIND_ADDRESS_NO_PORT` на сокета при изрично обвързване с адрес на източника.

Това позволява повторно използване на един и същ изходен порт за множество връзки и подобрява мащабируемостта на проксито при много едновременни връзки.

Вижте [Полета за свързване](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Добавена е поддръжка за системен интерфейс за крайната точка Tailscale **1**
* Поправки и подобрения

**1**:

Крайната точка Tailscale вече може да създава системен интерфейс TUN за пряка обработка на трафика.

Вижте [Крайна точка Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Поправки и подобрения

#### 1.13.0-alpha.36

* Възстановена е версия v0.57.1 на quic-go
* Поправки и подобрения

#### 1.13.0-alpha.35

* Добавена е поддръжка за предварително съпоставяне за `auto_redirect` **1**
* Поправки и подобрения

**1**:

С `auto_redirect` вече можете да заобикаляте sing-box за определени връзки според правилата за маршрутизиране.

За целта е въведено новото действие `bypass`. Ако правилото съвпадне при предварителното съпоставяне, връзката се установява директно, без да преминава през sing-box.

Тази функция изисква Linux с включена опция `auto_redirect`.

Вижте [Предварително съпоставяне](/configuration/shared/pre-match/) и [Действие на правило](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Добавена е опция за използване на сертификатите от Chrome Root Store **1**
* Добавени са нови опции за доставчиците за проверка ACME DNS-01 **2**
* Добавена е поддръжка за следене на състоянието на Wi-Fi в Linux и Windows **3**
* naiveproxy е обновен до 143.0.7499.109
* quic-go е обновен до v0.58.0
* tailscale е обновен до v1.92.4
* Премахната е поддръжката за go1.23 **4**
* Премахната е поддръжката за Android 5.0 **5**

**1**:

Към хранилищата за сертификати наред с `mozilla` е добавено `chrome`. И двете изключват сертификатите на сертифициращи органи от Китай.

Вижте [Сертификат](/configuration/certificate/#store).

**2**:

Вижте [Проверка DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box вече може да следи състоянието на Wi-Fi в Linux и Windows за прилагане на правила за маршрутизиране според `wifi_ssid` и `wifi_bssid`.

Вижте [Състояние на Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Поради трудности с поддръжката компилирането на sing-box 1.13.0 изисква Go 1.24 или по-нова версия.

**5**:

Поради трудности с поддръжката sing-box 1.13.0 ще бъде последната версия с поддръжка за Android 5.0 и то само в отделна компилация за по-стари устройства (със суфикс `-legacy-android-5`).

За самостоятелните изпълними файлове минималната версия е повишена до Android 6.0, тъй като Termux изисква Android 7.0 или по-нова версия.

#### 1.12.14

* Поправки и подобрения

#### 1.13.0-alpha.33

* Поправки и подобрения

#### 1.13.0-alpha.32

* Премахната е опцията `certificate_public_key_sha256` за изхода NaiveProxy **1**
* Поправки и подобрения

**1**:

Самоподписаните сертификати променят значително поведението на трафика и така обезсмислят защитата на NaiveProxy срещу анализ на трафика. Поради това и разходите за поддръжка няма основание да продължаваме да поддържаме `certificate_public_key_sha256`, чиято цел беше да улесни използването на самоподписани сертификати.

#### 1.13.0-alpha.31

* Добавена е поддръжка за QUIC за изхода NaiveProxy **1**
* Добавена е опция за контрол на претоварването в QUIC за NaiveProxy **2**
* Поправки и подобрения

**1**:

Изходът NaiveProxy вече поддържа QUIC.

Вижте [Изход NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

За входящите и изходящите връзки NaiveProxy вече може да се избира алгоритъм за контрол на претоварването в QUIC, включително BBR и BBRv2.

Вижте [Вход NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) и [Изход NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Добавена е поддръжка за ECH за изхода NaiveProxy **1**
* Добавена е опцията `tls.ech.query_server_name` **2**
* Поправен е изходът NaiveProxy в Windows **3**
* Добавена е услугата OpenAI Codex Multiplexer **4**
* Поправки и подобрения

**1**:

Вижте [Изход NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Вижте [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Всяко издание за Windows вече включва `libcronet.dll`. Уверете се, че файлът е в същата директория като `sing-box.exe` или в директория, посочена в `PATH`.

**4**:

Вижте [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Добавена е поддръжка за UDP през TCP за изхода NaiveProxy **1**
* Поправки и подобрения

**1**:

Вижте [Изход NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Добавен е изход NaiveProxy **1**
* Добавени са опциите `disable_tcp_keep_alive`, `tcp_keep_alive` и `tcp_keep_alive_interval` за полетата за свързване **2**
* Началният интервал по подразбиране за TCP keep-alive е намален от 10 на 5 минути
* quic-go е обновен до v0.57.1
* Поправки и подобрения

**1**:

Достъпно е само на платформите на Apple, в Android, Windows и на някои архитектури с Linux.

Вижте [Изход NaiveProxy](/configuration/outbound/naive/).

**2**:

Вижте [Полета за свързване](/configuration/shared/dial/#tcp_keep_alive).

* __За съжаление по нетехнически причини в момента не можем да получим заверка от Apple за самостоятелната версия на клиента за macOS. Тъй като системните разширения се нуждаят от подписи, за да работят, временно спряхме публикуването ѝ.__

__Планираме да решим проблема с публикуването в App Store и да пуснем нов самостоятелен настолен клиент. Дотогава ще се предлагат само клиентите в TestFlight, освен ако участвате в Apple Developer Program и компилирате от изходния код.__

#### 1.12.13

* Поправен е входът Naive
* Поправки и подобрения

__За съжаление по нетехнически причини в момента не можем да получим заверка от Apple за самостоятелната версия на клиента за macOS. Тъй като системните разширения се нуждаят от подписи, за да работят, временно спряхме публикуването ѝ.__

__Планираме да решим проблема с публикуването в App Store и да пуснем нов самостоятелен настолен клиент. Дотогава ще се предлагат само клиентите в TestFlight, освен ако участвате в Apple Developer Program и компилирате от изходния код.__

#### 1.12.12

* Поправки и подобрения

#### 1.13.0-alpha.26

* quic-go е обновен до v0.55.0
* Отстранено е изтичане на памет в Hysteria2
* Поправки и подобрения

#### 1.12.11

* Поправки и подобрения

#### 1.13.0-alpha.24

* Добавена е услугата Claude Code Multiplexer **1**
* Поправки и подобрения

**1**:

Услугата CCM (Claude Code Multiplexer) дава отдалечен достъп до локалния Ви абонамент за Claude Code чрез собствени токени, без да е нужно удостоверяване с OAuth на отдалечените клиенти.

Вижте [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Отстранени са проблеми със съвместимостта с MPTCP **1**
* Поправки и подобрения

**1**:

За да се избегнат проблеми със съвместимостта, `auto_redirect` вече отхвърля MPTCP връзките по подразбиране. С новата опция `exclude_mptcp` можете да ги насочите извън sing-box.

Вижте [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* uTLS е обновен до v1.8.1 **1**
* Поправки и подобрения

**1**:

Тази актуализация отстранява критичен проблем, който можеше да доведе до разпознаване на имитираните отпечатъци на Chrome. Вижте <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* uTLS е обновен до v1.8.1 **1**
* Поправки и подобрения

**1**:

Тази актуализация отстранява критичен проблем, който можеше да доведе до разпознаване на имитираните отпечатъци на Chrome. Вижте <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Добавена е липсващата поддръжка за mTLS в опциите на клиента **1**
* Поправки и подобрения

Вижте [TLS](/configuration/shared/tls/).

#### 1.12.9

* Поправки и подобрения

#### 1.13.0-alpha.16

* В настройките за TLS са добавени предпочитани криви, фиксиране на SHA256 хеша на публичния ключ и mTLS **1**
* Поправки и подобрения

Вижте [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* quic-go е обновен до v0.54.0
* gVisor е обновен до v20250811
* Tailscale е обновен до v1.86.5
* Поправки и подобрения

#### 1.12.8

* Поправки и подобрения

#### 1.13.0-alpha.11

* Поправки и подобрения

#### 1.12.5

* Поправки и подобрения

#### 1.13.0-alpha.10

* Подобрена е поддръжката за kTLS **1**
* Поправки и подобрения

**1**:

kTLS вече е съвместим и с други реализации на TLS освен uTLS.

#### 1.12.4

* Поправки и подобрения

#### 1.12.3

* Поправки и подобрения

#### 1.12.2

* Поправки и подобрения

#### 1.12.1

* Поправки и подобрения

#### 1.12.0

* Преработени са DNS сървърите **1**
* Добавени са опции за резолвер на домейни**2**
* Добавена е поддръжка за фрагментиране на TLS и TLS записи в опциите за маршрутизиране и изходящи TLS връзки **3**
* Добавени са опции за сертификати **4**
* Добавени са крайна точка и DNS сървър за Tailscale **5**
* Премахната е поддръжката за go1.22 **6**
* Добавен е протоколът AnyTLS **7**
* Преминаване към реализацията на ECH от стандартната библиотека **8**
* Добавено е разпознаване на NTP **9**
* Добавена е поддръжка за заместващи знаци в SNI при входящи връзки ShadowTLS **10**
* Подобрения в `auto_redirect` **11**
* Добавени са опции за управление на слушащите сокети **12**
* Добавена е услугата DERP **13**
* Добавени са услуга и DNS сървър Resolved **14**
* Добавена е услугата SSM API **15**
* Добавена е поддръжка за адрес за обратна връзка в TUN **16**
* Подобрена е производителността на TUN на платформите на Apple **17**
* quic-go е обновен до v0.52.0
* gVisor е обновен до 20250319.0
* Обновена е информацията за наличността на графичните клиенти в магазините **18**

**1**:

DNS сървърите са преработени за по-добра производителност и мащабируемост.

Вижте [DNS сървър](/configuration/dns/server/).

За миграция вижте [Преминаване към новите формати за DNS сървъри](/migration/#мигриране-към-новите-формати-на-dns-сървъри-migrate-to-new-dns-server-formats).

Съвместимостта със старите формати ще отпадне в sing-box 1.14.0.

**2**:

DNS правилата с `outbound` са остарели и могат да се заменят с новата опция `domain_resolver`.

Вижте [Полета за свързване](/configuration/shared/dial/#domain_resolver) и [Маршрутизиране](/configuration/route/#default_domain_resolver).

За миграция вижте [Замяна на условията за изход в DNS правилата с резолвер на домейни](/migration/#мигриране-на-елементите-outbound-в-dns-правилата-към-резолвер-на-домейни-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Вижте [Действие за маршрутизиране](/configuration/route/rule_action/#tls_fragment) и [TLS](/configuration/shared/tls/).

**4**:

Новите опции за сертификати позволяват да управлявате стандартния списък с доверени сертификати X509 на сертифициращи органи.

Отстранен е проблем, при който Go не четеше правилно доверените сертификати на Android от системния списък.

Можете също да използвате списъка на Mozilla или сами да добавите доверени сертификати.

Вижте [Сертификат](/configuration/certificate/).

**5**:

Вижте [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Поради трудности с поддръжката компилирането на sing-box 1.12.0 изисква Go 1.23 или по-нова версия.

За потребителите на Windows 7 изпълнимите файлове за стари системи продължават да се компилират с Go 1.23 и корекции от [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Според авторите му новият протокол AnyTLS намалява отличителните белези на трафика през TLS прокси. Той въвежда и нова схема за мултиплексиране.

Вижте [Входящи връзки AnyTLS](/configuration/inbound/anytls/) и [Изходящи връзки AnyTLS](/configuration/outbound/anytls/).

**8**:

Вижте [TLS](/configuration/shared/tls).

Етикетът за компилиране `with_ech` вече не е необходим и е премахнат.

**9**:

Вижте [Разпознаване на протоколи](/configuration/route/sniff/).

**10**:

Вижте [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` вече решава проблемите със съвместимостта между TUN и мостовите мрежи на Docker. Вижте [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

В полетата за слушане вече можете да задавате `bind_interface`, `routing_mark` и `reuse_addr`.

Вижте [Полета за слушане](/configuration/shared/listen/).

**13**:

Услугата DERP е сървър Tailscale DERP, подобен на [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Вижте [Услуга DERP](/configuration/service/derp/).

**14**:

Услугата Resolved имитира услугата D-Bus на systemd-resolved, за да получава настройки за DNS от други програми (например NetworkManager) и да разрешава имена чрез DNS.

Вижте [Услуга Resolved](/configuration/service/resolved/) и [DNS сървър Resolved](/configuration/dns/server/resolved/).

**15**:

Услугата SSM API е сървър с REST API за управление на сървъри Shadowsocks.

Вижте [Услуга SSM API](/configuration/service/ssm-api/).

**16**:

TUN вече реализира StosVPN на SideStore.

Вижте [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Значително подобрихме производителността на входа TUN на платформите на Apple, особено със стека gVisor.

Следващите данни са получени при тестове с [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) на MacBook Pro с M4.

| Версия | Стек | MTU | Качване | Изтегляне |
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

Все още имаме проблеми с обновяването на приложенията на sing-box в App Store и Play Store. Смятаме, че няма да успеем да ги възстановим, докато не ги пренапишем и изпратим отново за одобрение. След това издание ще публикуваме ново съобщение само при промяна.

### 1.11.15

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.32

* Подобрена е производителността на TUN на платформите на Apple **1**
* Поправки и подобрения

**1**:

Значително подобрихме производителността на входа TUN на платформите на Apple, особено със стека gVisor.

### 1.11.14

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.24

* `tls_fragment` и `tls_record_fragment` вече могат да се включват едновременно **1**
* Добавени са и опции за фрагментиране в конфигурацията на TLS клиента **2**
* Поправки и подобрения

**1**:

Само за отстраняване на грешки. Препоръчваме да го изключите, ако фрагментирането на записи работи.

Вижте [Действие за маршрутизиране](/configuration/route/rule_action/#tls_fragment).

**2**:

Вижте [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Добавена е поддръжка за адрес за обратна връзка в TUN **1**
* Добавена е поддръжка за кеширане в ssm-api **2**
* Поправки и подобрения

**1**:

TUN вече реализира StosVPN на SideStore.

Вижте [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Вижте [Услуга SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Добавена е липсващата опция `home` за услугата DERP **1**
* Поправки и подобрения

**1**:

Вече можете да избирате какво да показва началната страница на DERP, както с флага `-home` на derper.

Вижте [DERP](/configuration/service/derp/#home).

### 1.11.13

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.17

* quic-go е обновен до v0.52.0
* Поправки и подобрения

#### 1.12.0-beta.15

* Добавена е услугата DERP **1**
* Добавени са услуга и DNS сървър Resolved **2**
* Добавена е услугата SSM API **3**
* Поправки и подобрения

**1**:

Услугата DERP е сървър Tailscale DERP, подобен на [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Вижте [Услуга DERP](/configuration/service/derp/).

**2**:

Услугата Resolved имитира услугата D-Bus на systemd-resolved, за да получава настройки за DNS от други програми (например NetworkManager) и да разрешава имена чрез DNS.

Вижте [Услуга Resolved](/configuration/service/resolved/) и [DNS сървър Resolved](/configuration/dns/server/resolved/).

**3**:

Услугата SSM API е сървър с REST API за управление на сървъри Shadowsocks.

Вижте [Услуга SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.13

* Добавени са опции за фрагментиране на TLS записи при маршрутизиране **1**
* Добавена е липсващата опция `accept_routes` за Tailscale **2**
* Поправки и подобрения

**1**:

Вижте [Действие за маршрутизиране](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Вижте [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Добавени са опции за управление на слушащите сокети **1**
* Поправки и подобрения

**1**:

В полетата за слушане вече можете да задавате `bind_interface`, `routing_mark` и `reuse_addr`.

Вижте [Полета за слушане](/configuration/shared/listen/).

### 1.11.10

* Изходът `block` вече не се счита за остарял **1**
* Поправки и подобрения

**1**:

Тъй като все още няма заместител за изхода `block` в селекторите, решихме временно да отменим обявяването на изхода `block` за остарял, докато не предложим алтернатива.

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.9

* quic-go е обновен до v0.51.0
* Поправки и подобрения

### 1.11.9

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.5

* Поправки и подобрения

### 1.11.8

* Подобрения в `auto_redirect` **1**
* Поправки и подобрения

**1**:

`auto_redirect` вече решава проблемите със съвместимостта между TUN и мостовите мрежи на Docker. Вижте [TUN](/configuration/inbound/tun/#auto_redirect).

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.3

* Поправки и подобрения

### 1.11.7

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-beta.1

* Поправки и подобрения

**1**:

`auto_redirect` вече решава проблемите със съвместимостта между TUN и мостовите мрежи на Docker. Вижте [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-alpha.19

* gVisor е обновен до 20250319.0
* Поправки и подобрения

#### 1.12.0-alpha.18

* Добавена е поддръжка за заместващи знаци в SNI при входящи връзки ShadowTLS **1**
* Поправки и подобрения

**1**:

Вижте [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Добавено е разпознаване на NTP **1**
* Поправки и подобрения

**1**:

Вижте [Разпознаване на протоколи](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Променено е поведението на `domain_resolver` **1**
* Поправки и подобрения

**1**:

Ако е настроен само един DNS сървър, задаването на `route.default_domain_resolver` или `outbound.domain_resolver` вече не е задължително.

Вижте [Полета за свързване](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Поправки и подобрения

_Временно не можем да обновяваме приложенията на sing-box в App Store, защото проверяващият погрешно е преценил, че сме нарушили правилата. Това не засяга потребителите на TestFlight._

#### 1.12.0-alpha.13

* DNS сървърът `predefined` е преобразуван в действие на DNS правило **1**
* Поправки и подобрения

**1**:

Вижте [Действие на DNS правило](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Поправки и подобрения

#### 1.12.0-alpha.11

* Поправки и подобрения

#### 1.12.0-alpha.10

* Добавен е протоколът AnyTLS **1**
* Подобрено е действието `resolve` за маршрутизиране **2**
* Преминаване към реализацията на ECH от стандартната библиотека **3**
* Поправки и подобрения

**1**:

Според авторите му новият протокол AnyTLS намалява отличителните белези на трафика през TLS прокси. Той въвежда и нова схема за мултиплексиране.

Вижте [Входящи връзки AnyTLS](/configuration/inbound/anytls/) и [Изходящи връзки AnyTLS](/configuration/outbound/anytls/).

**2**:

Действието `resolve` за маршрутизиране вече приема `disable_cache` и други опции като действията за маршрутизиране на DNS заявки. Вижте [Действие за маршрутизиране](/configuration/route/rule_action).

**3**:

Вижте [TLS](/configuration/shared/tls).

Етикетът за компилиране `with_ech` вече не е необходим и е премахнат.

#### 1.12.0-alpha.7

* Добавен е DNS сървър за Tailscale **1**
* Поправки и подобрения

**1**:

Вижте [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Добавена е крайна точка Tailscale **1**
* Премахната е поддръжката за go1.22 **2**
* Поправки и подобрения

**1**:

Вижте [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Поради трудности с поддръжката компилирането на sing-box 1.12.0 изисква Go 1.23 или по-нова версия.

За потребителите на Windows 7 изпълнимите файлове за стари системи продължават да се компилират с Go 1.23 и корекции от [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Поправки и подобрения

_Тази версия заменя 1.11.2, тъй като поради грешка в процеса на непрекъсната интеграция бяха публикувани неправилни изпълними файлове._

#### 1.12.0-alpha.5

* Поправки и подобрения

### 1.11.1

* Поправки и подобрения

#### 1.12.0-alpha.2

* quic-go е обновен до v0.49.0
* Поправки и подобрения

#### 1.12.0-alpha.1

* Преработени са DNS сървърите **1**
* Добавени са опции за резолвер на домейни**2**
* Добавени са опции за фрагментиране на TLS при маршрутизиране **3**
* Добавени са опции за сертификати **4**

**1**:

DNS сървърите са преработени за по-добра производителност и мащабируемост.

Вижте [DNS сървър](/configuration/dns/server/).

За миграция вижте [Преминаване към новите формати за DNS сървъри](/migration/#мигриране-към-новите-формати-на-dns-сървъри-migrate-to-new-dns-server-formats).

Съвместимостта със старите формати ще отпадне в sing-box 1.14.0.

**2**:

DNS правилата с `outbound` са остарели и могат да се заменят с новата опция `domain_resolver`.

Вижте [Полета за свързване](/configuration/shared/dial/#domain_resolver) и [Маршрутизиране](/configuration/route/#default_domain_resolver).

За миграция вижте [Замяна на условията за изход в DNS правилата с резолвер на домейни](/migration/#мигриране-на-елементите-outbound-в-dns-правилата-към-резолвер-на-домейни-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Новите опции за маршрутизиране позволяват да фрагментирате договарянето на TLS, за да заобикаляте защитни стени.

Тази функция е предназначена за заобикаляне на прости защитни стени, които **съпоставят пакети по нешифровано съдържание**, и не бива да се използва за заобикаляне на реална цензура.

Функцията не е оптимизирана за производителност. Прилагайте я само за имена на сървъри, за които се знае, че са блокирани, а не за всички връзки.

Вижте [Действие за маршрутизиране](/configuration/route/rule_action/#tls_fragment).

**4**:

Новите опции за сертификати позволяват да управлявате стандартния списък с доверени сертификати X509 на сертифициращи органи.

Отстранен е проблем, при който Go не четеше правилно доверените сертификати на Android от системния списък.

Можете също да използвате списъка на Mozilla или сами да добавите доверени сертификати.

Вижте [Сертификат](/configuration/certificate/).

### 1.11.0

Важни промени след версия 1.10

* Въвеждат се действия за правилата **1**
* Подобрена е съвместимостта на TUN **3**
* Опциите за маршрутизиране са обединени с действията за маршрутизиране **4**
* Добавени са условията `network_type`, `network_is_expensive` и `network_is_constrainted` за правилата **5**
* Добавено е свързване през няколко мрежи **6**
* Добавена е опцията `cache_capacity` за DNS **7**
* Добавени са опциите `override_address` и `override_port` за маршрутизиране **8**
* Изходът WireGuard е преобразуван в крайна точка **9**
* Добавена е поддръжка за UDP GSO в WireGuard
* GSO вече се адаптира автоматично **10**
* Добавена е опция за времето за изчакване на UDP при маршрутизиране **11**
* Добавени са още опции за маскиране в Hysteria2 **12**
* Добавена е командата `rule-set merge`
* Добавена е поддръжка за смяна на портовете в Hysteria2 **13**
* Променено е поведението на `ignore_client_bandwidth` в Hysteria2 **14**

**1**:

Новите действия на правилата заменят старите полета за входове и полетата за специални изходи и могат да се използват за предварително съпоставяне **2**.

Вижте [Правило](/configuration/route/rule/), [Действие на правило](/configuration/route/rule_action/), [Правило за DNS](/configuration/dns/rule/) и [Действие на DNS правило](/configuration/dns/rule_action/).

За миграция вижте [Замяна на старите специални изходи с действия на правила](/migration/#мигриране-на-наследените-специални-изходящи-връзки-към-действия-на-правила-migrate-legacy-special-outbounds-to-rule-actions), [Замяна на старите полета за входове с действия на правила](/migration/#мигриране-на-наследените-полета-на-входящи-връзки-към-действия-на-правила-migrate-legacy-inbound-fields-to-rule-actions) и [Замяна на старите опции за маршрутизиране на DNS заявки с действия на правила](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Подобно е на предварителното съпоставяне в Surge.

За да се подобри съвместимостта на TUN, новите действия позволяват отхвърляне на връзки още преди установяването им чрез TCP RST (за TCP връзки) или ICMP „Недостъпен порт“ (за UDP пакети).

Вижте [Действие на правило](/configuration/route/rule_action/).

**3**:

При включен стек `gvisor` за TUN, ако изходящата връзка е неуспешна, входящата връзка не се установява и се връща TCP RST дори ако заявката е преминала проверката за маршрутизиране.

**4**:

Опциите за маршрутизиране в действията за маршрутизиране на DNS заявки вече не се считат за остарели. Вижте [Действие за маршрутизиране на DNS заявки](/configuration/dns/rule_action/).

В действията за маршрутизиране вече могат да се задават и `udp_disable_domain_unmapping` и `udp_connect`. Вижте [Действие за маршрутизиране](/configuration/route/rule_action/).

**5**:

В графичните клиенти новите условия за маршрутизиране позволяват съпоставяне по тип на мрежата (Wi-Fi, мобилна и др.), дали трафикът е скъп и дали е включен режимът за пестене на данни.

Вижте [Правило за маршрутизиране](/configuration/route/rule/), [Правило за маршрутизиране на DNS заявки](/configuration/dns/rule/) и [Правило без действие](/configuration/rule-set/headless-rule/).

**6**:

Подобно е на стратегията на Surge.

Новите опции позволяват свързване през няколко мрежови интерфейса, избор на предпочитан или единствен тип интерфейс и задаване на време за изчакване преди преминаване към други интерфейси.

Вижте [Полета за свързване](/configuration/shared/dial/#network_strategy), [Действие на правило](/configuration/route/rule_action/#network_strategy) и [Маршрутизиране](/configuration/route/#default_network_strategy).

**7**:

Вижте [DNS](/configuration/dns/#cache_capacity).

**8**:

Вижте [Действие на правило](/configuration/route/rule_action/#override_address) и [Преместване на полетата за замяна на местоназначението в опциите за маршрутизиране](/migration/#мигриране-на-полетата-за-презаписване-на-целта-към-опции-за-маршрутизиране-migrate-destination-override-fields-to-route-options).

**9**:

Новата крайна точка WireGuard обединява функциите на вход и изход. Старият изход ще бъде премахнат в sing-box 1.13.0.

Вижте [Крайна точка](/configuration/endpoint/), [Крайна точка WireGuard](/configuration/endpoint/wireguard/) и [Преместване на полетата на изхода WireGuard в опциите за маршрутизиране](/migration/#мигриране-на-изходящата-връзка-wireguard-към-крайна-точка-migrate-wireguard-outbound-to-endpoint).

**10**:

За изхода и крайната точка WireGuard GSO се включва автоматично, когато е налично. Вижте [Изход WireGuard](/configuration/outbound/wireguard/#gso).

GSO е премахнато от TUN. Вижте [Остарели функции](/deprecated/#опция-gso-в-tun-gso-option-in-tun).

**11**:

Вижте [Действие на правило](/configuration/route/rule_action/#udp_timeout).

**12**:

Вижте [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Вижте [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Когато са зададени `up_mbps` и `down_mbps`, `ignore_client_bandwidth` вече забранява на клиентите да използват BBR за контрол на претоварването.

### 1.10.7

* Поправки и подобрения

#### 1.11.0-beta.20

* Променено е поведението на `ignore_client_bandwidth` в Hysteria2 **1**
* Поправки и подобрения

**1**:

Когато са зададени `up_mbps` и `down_mbps`, `ignore_client_bandwidth` вече забранява на клиентите да използват BBR за контрол на претоварването.

Вижте [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Добавена е поддръжка за смяна на портовете в Hysteria2 **1**
* Поправки и подобрения

**1**:

Вижте [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Вече могат да се добавят набори от адреси за включване в маршрути или изключване от тях **1**
* Поправки и подобрения

**1**:

Ако `auto_redirect` не е включено, `route[_exclude]_address_set` се добавя директно към маршрутите на TUN (равностойно на `route[_exclude]_address`).

Имайте предвид, че това **не работи в графичния клиент за Android**, защото VpnService на Android не може да обработи голям брой маршрути (DeadSystemException). Работи нормално във всички клиенти за командния ред и на платформите на Apple.

Вижте [route_address_set](/configuration/inbound/tun/#route_address_set) и [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Добавена е командата `rule-set merge`
* Поправки и подобрения

#### 1.11.0-beta.3

* Добавени са още опции за маскиране в Hysteria2 **1**
* Поправки и подобрения

**1**:

Вижте [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* quic-go е обновен до v0.48.2
* Поправки и подобрения

#### 1.11.0-alpha.22

* Добавена е опция за времето за изчакване на UDP при маршрутизиране **1**
* Поправки и подобрения

**1**:

Вижте [Действие на правило](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Добавена е поддръжка за UDP GSO в WireGuard
* GSO вече се адаптира автоматично **1**

**1**:

За изхода и крайната точка WireGuard GSO се включва автоматично, когато е налично. Вижте [Изход WireGuard](/configuration/outbound/wireguard/#gso).

GSO е премахнато от TUN. Вижте [Остарели функции](/deprecated/#опция-gso-в-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Изходът WireGuard е преобразуван в крайна точка **1**
* Поправки и подобрения

**1**:

Новата крайна точка WireGuard обединява функциите на вход и изход. Старият изход ще бъде премахнат в sing-box 1.13.0.

Вижте [Крайна точка](/configuration/endpoint/), [Крайна точка WireGuard](/configuration/endpoint/wireguard/) и [Преместване на полетата на изхода WireGuard в опциите за маршрутизиране](/migration/#мигриране-на-изходящата-връзка-wireguard-към-крайна-точка-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Добавени са предупреждения за остарели функции
* Поправено е проксирането на WebSocket връзки във входовете HTTP и mixed
* Поправки и подобрения

#### 1.11.0-alpha.18

* Поправки и подобрения

#### 1.11.0-alpha.16

* Добавена е опцията `cache_capacity` за DNS **1**
* Добавени са опциите `override_address` и `override_port` за маршрутизиране **2**
* Поправки и подобрения

**1**:

Вижте [DNS](/configuration/dns/#cache_capacity).

**2**:

Вижте [Действие на правило](/configuration/route/rule_action/#override_address) и [Преместване на полетата за замяна на местоназначението в опциите за маршрутизиране](/migration/#мигриране-на-полетата-за-презаписване-на-целта-към-опции-за-маршрутизиране-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Подобрено е свързването през няколко мрежи **1**
* Поправки и подобрения

**1**:

Новите опции позволяват гъвкаво настройване на мрежовата стратегия.

Вижте [Полета за свързване](/configuration/shared/dial/#network_strategy), [Действие на правило](/configuration/route/rule_action/#network_strategy) и [Маршрутизиране](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Добавено е свързване през няколко мрежи **1**
* Поправки и подобрения

**1**:

Подобно е на стратегията на Surge.

Новите опции позволяват свързване през няколко мрежови интерфейса, избор на предпочитан или единствен тип интерфейс и задаване на време за изчакване преди преминаване към други интерфейси.

Вижте [Полета за свързване](/configuration/shared/dial/#network_strategy), [Действие на правило](/configuration/route/rule_action/#network_strategy) и [Маршрутизиране](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Поправки и подобрения

#### 1.11.0-alpha.12

* Опциите за маршрутизиране са обединени с действията за маршрутизиране **1**
* Добавени са условията `network_type`, `network_is_expensive` и `network_is_constrainted` за правилата **2**
* Поправки и подобрения

**1**:

Опциите за маршрутизиране в действията за маршрутизиране на DNS заявки вече не се считат за остарели. Вижте [Действие за маршрутизиране на DNS заявки](/configuration/dns/rule_action/).

В действията за маршрутизиране вече могат да се задават и `udp_disable_domain_unmapping` и `udp_connect`. Вижте [Действие за маршрутизиране](/configuration/route/rule_action/).

**2**:

В графичните клиенти новите условия за маршрутизиране позволяват съпоставяне по тип на мрежата (Wi-Fi, мобилна и др.), дали трафикът е скъп и дали е включен режимът за пестене на данни.

Вижте [Правило за маршрутизиране](/configuration/route/rule/), [Правило за маршрутизиране на DNS заявки](/configuration/dns/rule/) и [Правило без действие](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Подобрена е съвместимостта на TUN **1**
* Поправки и подобрения

**1**:

При включен стек `gvisor` за TUN, ако изходящата връзка е неуспешна, входящата връзка не се установява и се връща TCP RST дори ако заявката е преминала проверката за маршрутизиране.

#### 1.11.0-alpha.7

* Въвеждат се действия за правилата **1**

**1**:

Новите действия на правилата заменят старите полета за входове и полетата за специални изходи и могат да се използват за предварително съпоставяне **2**.

Вижте [Правило](/configuration/route/rule/), [Действие на правило](/configuration/route/rule_action/), [Правило за DNS](/configuration/dns/rule/) и [Действие на DNS правило](/configuration/dns/rule_action/).

За миграция вижте [Замяна на старите специални изходи с действия на правила](/migration/#мигриране-на-наследените-специални-изходящи-връзки-към-действия-на-правила-migrate-legacy-special-outbounds-to-rule-actions), [Замяна на старите полета за входове с действия на правила](/migration/#мигриране-на-наследените-полета-на-входящи-връзки-към-действия-на-правила-migrate-legacy-inbound-fields-to-rule-actions) и [Замяна на старите опции за маршрутизиране на DNS заявки с действия на правила](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Подобно е на предварителното съпоставяне в Surge.

За да се подобри съвместимостта на TUN, новите действия позволяват отхвърляне на връзки още преди установяването им чрез TCP RST (за TCP връзки) или ICMP „Недостъпен порт“ (за UDP пакети).

Вижте [Действие на правило](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* quic-go е обновен до v0.48.1
* Шлюзът за TUN вече се задава правилно
* Поправки и подобрения

#### 1.11.0-alpha.2

* Добавени са предупреждения при използване на остарели функции
* Поправки и подобрения

#### 1.11.0-alpha.1

* quic-go е обновен до v0.48.0
* Поправки и подобрения

### 1.10.1

* Поправки и подобрения

### 1.10.0

Важни промени след версия 1.9

* Въвежда се автоматично пренасочване **1**
* Добавена е поддръжка за AdGuard DNS Filter **2**
* Полетата за адреси на TUN са обединени **3**
* Добавени са потребителски настройки за `auto-route` и `auto-redirect` **4**
* Премахната е поддръжката за go1.18 и go1.19 **5**
* Добавена е поддръжка за крайна запетая в конфигурацията в JSON
* Подобрено е разпознаването на протоколи **6**
* Добавен е нов тип набор от правила `inline` **7**
* Добавени са опции за контрол на достъпа до Clash API **8**
* Добавено е условието `rule_set_ip_cidr_accept_empty` за филтриране на адреси в DNS правила **9**
* Добавена е поддръжка за автоматично презареждане на локални набори от правила
* Обновена е работата с fsnotify **10**
* Добавена е поддръжка за IP адреси в командата `rule-set match`
* Добавена е командата `rule-set decompile`
* Добавено е условието `process_path_regex` за правилата
* uTLS е обновен до v1.6.7 **11**
* Оптимизирано е използването на памет от наборите от правила **12**

**1**:

Новата функция за автоматично пренасочване позволява на TUN сам да настройва пренасочването на връзките за по-добра производителност на проксито.

При включено автоматично пренасочване новите опции за набори от адреси позволяват автоматично добавяне в защитната стена на правила за целеви IP мрежи в CIDR от посочен набор от правила.

Според настройката посочените или непосочените местоназначения ще заобикалят маршрутите на sing-box за по-добра производителност (например за запазване на хардуерното ускорение на директния трафик в маршрутизатора).

Вижте [TUN](/configuration/inbound/tun).

**2**:

Новата функция позволява да използвате списъци на AdGuard DNS Filter в sing-box без AdGuard Home.

Вижте [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Вижте [Миграция](/migration/#полетата-за-адреси-в-tun-са-обединени-tun-address-fields-are-merged).

**4**:

Вижте [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) и [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Поради трудности с поддръжката компилирането на sing-box 1.10.0 изисква Go 1.20 или по-нова версия.

**6**:

Добавено е разпознаване на BitTorrent, DTLS, RDP и SSH.

При разпознаване на QUIC вече се извлича правилно името на сървъра от заявки на Chromium и се разпознават популярни QUIC клиенти, включително Chromium, Safari, Firefox и quic-go (включително uquic, маскиран като Chrome).

**7**:

Новият тип [набор от правила](/configuration/rule-set/) inline, който става и тип по подразбиране, позволява да задавате правила без действие директно, без да създавате файл с набор от правила.

**8**:

С новите опции за контрол на достъпа можете да разрешите на таблата за управление на Clash да използват Clash API в локалната Ви мрежа и сами да ограничите кои сайтове имат достъп до API, вместо да го давате на всички.

Вижте [Clash API](/configuration/experimental/clash-api/).

**9**:

Вижте [Правило за DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box вече използва правилно fsnotify и продължава наблюдението, ако целевият файл бъде изтрит или създаден отново чрез преименуване (например с `mv`).

Това засяга всички опции за пътища с поддръжка за презареждане, включително `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` и `rule_set.path`.

**11**:

Някои стари отпечатъци на Chrome са премахнати. Вместо тях ще се използва chrome. Вижте [utls](/configuration/shared/tls#utls).

**12**:

Вижте [Изходен формат](/configuration/rule-set/source-format/#version).

### 1.9.7

* Поправки и подобрения

#### 1.10.0-beta.11

* uTLS е обновен до v1.6.7 **1**

**1**:

Някои стари отпечатъци на Chrome са премахнати. Вместо тях ще се използва chrome. Вижте [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Добавено е условието `process_path_regex` за правилата
* Поправки и подобрения

_Самостоятелните версии на sing-box за macOS (>=1.9.5/<1.10.0-beta.11) вече не се стартират и не показват грешка, вероятно поради промяна в политиката за сигурност на Apple. За да ги стартирате, дайте ръчно разрешение **Пълен достъп до диска** на системното разширение. В следващи версии ще уведомяваме потребителите за това._

### 1.9.6

* Поправки и подобрения

### 1.9.5

* quic-go е обновен до v0.47.0
* Поправено е разрешаването на домейни при директно свързване
* При извличане на празен DNS кеш вече се връща грешка
* Поправено е компилирането с go1.23
* Поправено е разпознаването на протоколи в потоци
* Поправено е неправилно пренасочване в clash-api
* Отстранено е изтичане на ресурси в канала за събития на WireGuard
* Кешираните връзки вече не пренебрегват крайните срокове за четене
* В Windows вече не се избира изключен интерфейс по подразбиране
* Обновени са идентификаторите на пакетите на клиентите за платформите на Apple **1**

**1**:

Вижте [Миграция](/migration/#актуализации-на-bundle-identifier-в-клиентите-за-платформите-на-apple-bundle-identifier-updates-in-apple-platform-clients).

Продължаваме да работим по връщането на всички приложения на sing-box в App Store и очакваме да приключим до седмица. SFI вече е достъпно в App Store, а останалите приложения — в TestFlight.

#### 1.10.0-beta.8

* Поправки и подобрения

_С помощта на интернет потребител работим по връщането на приложенията на sing-box в App Store и очакваме да приключим до месец. Приложенията вече са достъпни в TestFlight._

#### 1.10.0-beta.7

* quic-go е обновен до v0.47.0
* Поправки и подобрения

#### 1.10.0-beta.6

* Добавено е разпознаване на RDP
* Поправки и подобрения

#### 1.10.0-beta.5

* Добавена е поддръжка за PNA в [Clash API](/configuration/experimental/clash-api/)
* Поправки и подобрения

#### 1.10.0-beta.3

* Добавено е разпознаване на SSH
* Поправки и подобрения

#### 1.10.0-beta.2

* Компилирано с go1.23
* Поправки и подобрения

### 1.9.4

* quic-go е обновен до v0.46.0
* Обновен е контролът на претоварването BBR в Hysteria2
* Филтриране на ipv4hint/ipv6hint в HTTPS записите според стратегията за домейни
* Отстранен е срив в Android при използване на правила за процеси
* Правилата за филтриране на адреси вече не приемат заявки, които не са за IP адреси
* Поправен е UDP сървърът за многопотребителски входове Shadowsocks AEAD
* Поправен е стандартният списък с протоколи за договаряне в транспорта QUIC на V2Ray
* Поправена е крайната стойност по подразбиране в опциите за диапазон от портове
* Поправено е нулирането на транспортите на V2Ray
* Отстранен е срив при генериране на дублирани ключове за `domain_suffix` в набор от правила
* Отстранено е изтичане на UDP връзки при разпознаване на протоколи
* Поправки и подобрения

_Поради проблеми с профила ни на разработчик в Apple приложенията на sing-box за платформите на Apple временно не могат да се изтеглят или обновяват. Ако Вашата фирма или организация желае да ни помогне да се върнем в App Store, моля, [свържете се с нас](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go е обновен до v0.46.0
* Поправки и подобрения

#### 1.10.0-alpha.25

* Добавена е поддръжка за AdGuard DNS Filter **1**

**1**:

Новата функция позволява да използвате списъци на AdGuard DNS Filter в sing-box без AdGuard Home.

Вижте [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Добавена е поддръжка за Chromium при разпознаване на QUIC
* Добавено е определяне на типа клиент при разпознаване на QUIC **1**
* Поправки и подобрения

**1**:

При разпознаване на QUIC вече се извлича правилно името на сървъра от заявки на Chromium и се разпознават популярни QUIC клиенти, включително Chromium, Safari, Firefox и quic-go (включително uquic, маскиран като Chrome).

Вижте [Разпознаване на протоколи](/configuration/route/sniff/) и [Правило за маршрутизиране](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Оптимизирано е използването на памет от наборите от правила **1**
* Поправки и подобрения

**1**:

Вижте [Изходен формат](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Добавено е разпознаване на DTLS
* Поправки и подобрения

#### 1.10.0-alpha.19

* Добавена е командата `rule-set decompile`
* Добавена е поддръжка за IP адреси в командата `rule-set match`
* Поправки и подобрения

#### 1.10.0-alpha.18

* Добавен е нов тип набор от правила `inline` **1**
* Добавена е поддръжка за автоматично презареждане на локални набори от правила
* Обновена е работата с fsnotify **2**
* Поправки и подобрения

**1**:

Новият тип [набор от правила](/configuration/rule-set/) inline, който става и тип по подразбиране, позволява да задавате правила без действие директно, без да създавате файл с набор от правила.

**2**:

sing-box вече използва правилно fsnotify и продължава наблюдението, ако целевият файл бъде изтрит или създаден отново чрез преименуване (например с `mv`).

Това засяга всички опции за пътища с поддръжка за презареждане, включително `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` и `rule_set.path`.

#### 1.10.0-alpha.17

* Няколко хаотични промени **1**
* Условията `rule_set_ipcidr_match_source` в правилата са преименувани **2**
* Добавено е условието `rule_set_ip_cidr_accept_empty` за филтриране на адреси в DNS правила **3**
* quic-go е обновен до v0.45.1
* Поправки и подобрения

**1**:

Възможно е нещо да не работи. Моля, съобщавайте за всички проблеми с тази версия.

**2**:

Условията `rule_set_ipcidr_match_source` в правилата за маршрутизиране и DNS са преименувани на `rule_set_ip_cidr_match_source`. Старото име ще отпадне в sing-box 1.11.0.

**3**:

Вижте [Правило за DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Добавени са потребителски настройки за `auto-route` и `auto-redirect` **1**
* Поправки и подобрения

**1**:

Вижте [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) и [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Полетата за адреси на TUN са обединени **1**
* Добавена е поддръжка за набори от адреси за маршрутизиране при автоматично пренасочване **2**

**1**:

Вижте [Миграция](/migration/#полетата-за-адреси-в-tun-са-обединени-tun-address-fields-are-merged).

**2**:

Новата функция позволява автоматично добавяне в защитната стена на правила за целеви IP мрежи в CIDR от посочените набори от правила.

Според настройката посочените или непосочените местоназначения ще заобикалят маршрутите на sing-box за по-добра производителност (например за запазване на хардуерното ускорение на директния трафик в маршрутизатора).

Вижте [route_address_set](/configuration/inbound/tun/#route_address_set) и [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Поправено е неправилното настройване на веригата forward в nftables при автоматично пренасочване
* Поправки и подобрения

### 1.9.3

* Поправки и подобрения

#### 1.10.0-alpha.10

* Поправки и подобрения

### 1.9.2

* Поправки и подобрения

#### 1.10.0-alpha.8

* Премахната е поддръжката за go1.18 и go1.19 **1**
* quic-go е обновен до v0.45.0
* Обновен е контролът на претоварването BBR в Hysteria2
* Поправки и подобрения

**1**:

Поради трудности с поддръжката компилирането на sing-box 1.10.0 изисква Go 1.20 или по-нова версия.

### 1.9.1

* Поправки и подобрения

#### 1.10.0-alpha.7

* Поправки и подобрения

#### 1.10.0-alpha.5

* Подобрено е автоматичното пренасочване **1**

**1**:

Добавена е поддръжка за nftables и прихващане на DNS заявки.

Входовете TUN с `auto_route` и `auto_redirect` вече работят според очакванията на маршрутизатори **без допълнителна намеса**.

#### 1.10.0-alpha.4

* Поправено е автоматичното пренасочване **1**
* Подобрено е автоматичното маршрутизиране в Linux **2**

**1**:

Входовете TUN с `auto_route` и `auto_redirect` вече работят според очакванията на маршрутизатори.

**2**:

Входовете TUN с `auto_route` и `strict_route` вече работят според очакванията на маршрутизатори и сървъри, но трябва да обновите настройките, които използват [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Автоматичното пренасочване е преместено в TUN **1**
* Поправки и подобрения

**1**:

Добавена е поддръжка за Linux.

Вижте [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Добавена е поддръжка за крайна запетая в конфигурацията в JSON
* Добавено е опростено автоматично пренасочване за Android **1**
* Добавено е разпознаване на BitTorrent **2**

**1**:

Можете да използвате входа redirect в клиента на sing-box за Android. Пренасочването на TCP през IPv4 се настройва автоматично чрез su.

Това може да облекчи симптомите на някои хора с обсесивно-компулсивно разстройство, убедени, че redirect пести енергия в сравнение със системното HTTP прокси.

Вижте [Пренасочване](/configuration/inbound/redirect/).

**2**:

Вижте [Разпознаване на протоколи](/configuration/route/sniff/).

### 1.9.0

* Поправки и подобрения

Важни промени след версия 1.8

* Променено е поведението на `domain_suffix` **1**
* Обновен е форматът на `process_path` в Windows **2**
* Добавени са условия за филтриране на адреси в DNS правила **3**
* Добавена е поддръжка за опциите `client-subnet` за DNS **4**
* Добавена е поддръжка за кеширане на отхвърлени DNS отговори **5**
* Добавени са опциите `bypass_domain` и `search_domain` за системното HTTP прокси **6**
* Добавено е липсващото условие `rule_set_ipcidr_match_source` в DNS правилата **7**
* Обработват се събитията за захранването в Windows
* Кешът за DNS транспорта fake-ip винаги се изключва, когато `dns.independent_cache` е изключено
* Подобрено е съкращаването на DNS отговори
* Обновен е протоколът Hysteria
* quic-go е обновен до v0.43.1
* gVisor е обновен до 20240422.0
* Ограничени са последиците от атаки TunnelVision **8**

**1**:

Вижте [Миграция](/migration/#промяна-в-поведението-на-domain_suffix-domain_suffix-behavior-update).

**2**:

Вижте [Миграция](/migration/#промяна-във-формата-на-process_path-в-windows-process_path-format-update-on-windows).

**3**:

Новата функция за DNS позволява по-точно заобикаляне на проксито за китайски сайтове чрез **изтичане на DNS заявки**. При този метод не използвайте нешифрован локален DNS.

Вижте [Стари полета за филтриране на адреси](/configuration/dns/rule#наследени-полета-за-филтриране-на-адреси-legacy-address-filter-fields).

Обновен е [примерът за клиент](/manual/proxy/client#заобикаляне-на-трафик-за-потребители-в-китай-traffic-bypass-usage-for-chinese-users).

**4**:

Вижте [DNS](/configuration/dns), [DNS сървър](/configuration/dns/server) и [Правила за DNS](/configuration/dns/rule).

Благодарение на тази функция в случая от `alpha.1` вече няма изтичане на DNS заявки, затова обновихме [примера за клиент](/manual/proxy/client#заобикаляне-на-трафик-за-потребители-в-китай-traffic-bypass-usage-for-chinese-users).

**5**:

Новата функция позволява да кеширате резултатите от проверката на [старите полета за филтриране на адреси](/configuration/dns/rule/#наследени-полета-за-филтриране-на-адреси-legacy-address-filter-fields) до изтичане на срока им.

**6**:

Вижте входа [TUN](/configuration/inbound/tun).

**7**:

Вижте [Правило за DNS](/configuration/dns/rule/).

**8**:

Вижте [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Поправки и подобрения

#### 1.9.0-rc.20

* `*_route_address` вече има приоритет при автоматично маршрутизиране в Linux
* Поправено е действието на `*_route_address` при автоматично маршрутизиране в Darwin

#### 1.8.14

* Отстранен е срив в Hysteria2
* Поправки и подобрения

#### 1.9.0-rc.18

* Добавена е поддръжка за потребителски префикс в опциите за клиентска подмрежа на EDNS0
* Отстранен е срив в Hysteria2
* Отстранен е проблем с повреда на данните в `store_rdrc`
* quic-go е обновен до v0.43.1
* Поправки и подобрения

#### 1.9.0-rc.16

* Ограничени са последиците от атаки TunnelVision **1**
* Поправки и подобрения

**1**:

Вижте [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Поправки и подобрения

#### 1.8.13

* Поправено е съпоставянето на адреси във fake-ip
* Поправки и подобрения

#### 1.9.0-rc.14

* Поправки и подобрения

#### 1.9.0-rc.13

* Обновен е протоколът Hysteria
* quic-go е обновен до v0.43.0
* gVisor е обновен до 20240422.0
* Поправки и подобрения

#### 1.8.12

* Вече имаме официални хранилища за APT и DNF **1**
* Поправена е стойността на MTU за пакетите на протоколи, базирани на QUIC
* Поправки и подобрения

**1**:

Включени са стабилни и бета версии. Вижте <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Поправки и подобрения

#### 1.8.11

* Поправки и подобрения

#### 1.8.10

* Поправки и подобрения

#### 1.9.0-beta.17

* `quic-go` е обновен до v0.42.0
* Поправки и подобрения

#### 1.9.0-beta.16

* Поправки и подобрения

_Apple временно блокира разпространението ни чрез TestFlight (вероятно поради твърде много бета версии). В момента не можете да се включите в теста, да инсталирате или да обновите бета версията на sing-box. Моля, изчакайте, докато въпросът бъде решен._

#### 1.9.0-beta.14

* gVisor е обновен до 20240212.0-65-g71212d503
* Поправки и подобрения

#### 1.8.9

* Поправки и подобрения

#### 1.8.8

* Поправки и подобрения

#### 1.9.0-beta.7

* Поправки и подобрения

#### 1.9.0-beta.6

* Поправени са условията за филтриране на адреси в DNS правилата **1**
* Поправен е DNS изходът, който връщаше неправилни данни
* Поправки и подобрения

**1**:

Отстранен е проблем, при който DNS правило за филтриране на адреси водеше до неправилно отхвърляне в определени случаи. Ако сте включили `store_rdrc` за запазване на резултатите, обмислете изчистване на файла на кеша.

#### 1.8.7

* Поправки и подобрения

#### 1.9.0-alpha.15

* Поправки и подобрения

#### 1.9.0-alpha.14

* Подобрено е съкращаването на DNS отговори
* Поправки и подобрения

#### 1.9.0-alpha.13

* Поправки и подобрения

#### 1.8.6

* Поправки и подобрения

#### 1.9.0-alpha.12

* Обработват се събитията за захранването в Windows
* Кешът за DNS транспорта fake-ip винаги се изключва, когато `dns.independent_cache` е изключено
* Поправки и подобрения

#### 1.9.0-alpha.11

* Добавено е липсващото условие `rule_set_ipcidr_match_source` в DNS правилата **1**
* Поправки и подобрения

**1**:

Вижте [Правило за DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Добавени са опциите `bypass_domain` и `search_domain` за системното HTTP прокси **1**
* Поправки и подобрения

**1**:

Вижте входа [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Добавена е поддръжка за кеширане на отхвърлени DNS отговори **1**
* Поправки и подобрения

**1**:

Новата функция позволява да кеширате резултатите от проверката на [старите полета за филтриране на адреси](/configuration/dns/rule/#наследени-полета-за-филтриране-на-адреси-legacy-address-filter-fields) до изтичане на срока им.

#### 1.9.0-alpha.7

* gVisor е обновен до 20240206.0
* Поправки и подобрения

#### 1.9.0-alpha.6

* Поправки и подобрения

#### 1.9.0-alpha.3

* `quic-go` е обновен до v0.41.0
* Поправки и подобрения

#### 1.9.0-alpha.2

* Добавена е поддръжка за опциите `client-subnet` за DNS **1**
* Поправки и подобрения

**1**:

Вижте [DNS](/configuration/dns), [DNS сървър](/configuration/dns/server) и [Правила за DNS](/configuration/dns/rule).

Благодарение на тази функция в случая от `alpha.1` вече няма изтичане на DNS заявки, затова обновихме [примера за клиент](/manual/proxy/client#заобикаляне-на-трафик-за-потребители-в-китай-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Променено е поведението на `domain_suffix` **1**
* Обновен е форматът на `process_path` в Windows **2**
* Добавени са условия за филтриране на адреси в DNS правила **3**

**1**:

Вижте [Миграция](/migration/#промяна-в-поведението-на-domain_suffix-domain_suffix-behavior-update).

**2**:

Вижте [Миграция](/migration/#промяна-във-формата-на-process_path-в-windows-process_path-format-update-on-windows).

**3**:

Новата функция за DNS позволява по-точно заобикаляне на проксито за китайски сайтове чрез **изтичане на DNS заявки**. При този метод не използвайте нешифрован локален DNS.

Вижте [Стари полета за филтриране на адреси](/configuration/dns/rule#наследени-полета-за-филтриране-на-адреси-legacy-address-filter-fields).

Обновен е [примерът за клиент](/manual/proxy/client#заобикаляне-на-трафик-за-потребители-в-китай-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Поправки и подобрения

#### 1.8.4

* Поправки и подобрения

#### 1.8.2

* Поправки и подобрения

#### 1.8.1

* Поправки и подобрения

### 1.8.0

* Поправки и подобрения

Важни промени след версия 1.7

* Настройките на файла на кеша са отделени от Clash API в самостоятелни опции **1**
* Въвеждат се [набори от правила](/configuration/rule-set/) **2**
* Добавени са командите `sing-box geoip`, `sing-box geosite` и `sing-box rule-set` **3**
* Разрешено е влагането на логически правила **4**
* Самостоятелни правила `source_ip_is_private` и `ip_is_private` **5**
* Съобщенията за грешки при декодиране на JSON вече съдържат контекст **6**
* Вътрешните заявки за fake-ip се отхвърлят **7**
* Добавена е поддръжка за GSO в TUN и системния интерфейс на WireGuard **8**
* Добавена е опцията `idle_timeout` за изхода URLTest **9**
* Добавено е опростено откриване на зацикляне
* Оптимизирано е използването на памет от неактивни връзки
* uTLS е обновен до 1.5.4 **10**
* Обновени са зависимостите **11**

**1**:

Вижте [Файл на кеша](/configuration/experimental/cache-file/) и [Миграция](/migration/#мигриране-на-кеш-файла-от-clash-api-към-самостоятелни-опции-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Наборите от правила са самостоятелни колекции от правила, които могат да се компилират в двоичен формат за по-добра производителност. В сравнение със старите ресурси GeoIP и Geosite те могат да съдържат повече типове правила, зареждат се по-бързо, използват по-малко памет и могат да се обновяват автоматично.

Вижте [Маршрутизиране#rule_set](/configuration/route/#rule_set), [Правило за маршрутизиране](/configuration/route/rule/), [Правило за DNS](/configuration/dns/rule/), [Набор от правила](/configuration/rule-set/), [Изходен формат](/configuration/rule-set/source-format/) и [Правило без действие](/configuration/rule-set/headless-rule/).

За миграция на ресурсите GEO вижте [Преминаване от GeoIP към набори от правила](/migration/#мигриране-на-geoip-към-набори-от-правила-migrate-geoip-to-rule-sets) и [Преминаване от Geosite към набори от правила](/migration/#мигриране-на-geosite-към-набори-от-правила-migrate-geosite-to-rule-sets).

**3**:

Новите команди управляват ресурсите GeoIP, Geosite и наборите от правила и помагат при прехвърляне на ресурсите GEO към набори от правила.

**4**:

Логическите правила за маршрутизиране, за DNS и в новите правила без действие вече могат да съдържат други логически правила.

**5**:

В GeoIP никога не е имало държава `private`. Функцията всъщност беше реализирана във V2Ray. След като GeoIP беше обявен за остарял, направихме правилото самостоятелно. Вижте [Миграция](/migration/#мигриране-на-geoip-към-набори-от-правила-migrate-geoip-to-rule-sets).

**6**:

Грешките при разбор на JSON вече включват пътя до текущия ключ. Важи само за компилации с Go 1.21+.

**7**:

Всички вътрешни DNS заявки вече пропускат DNS правила с `server` от тип `fakeip`, а DNS сървърът по подразбиране вече не може да бъде `fakeip`.

Промяната цели да предотврати неправилна употреба и обикновено не изисква действия.

**8**:

Вижте входа [TUN](/configuration/inbound/tun/) и изхода [WireGuard](/configuration/outbound/wireguard/).

**9**:

Когато URLTest остане неактивен за определен период, планираното измерване на закъснението се спира временно.

**10**:

Добавени са няколко нови [отпечатъка](/configuration/shared/tls#utls). От тази версия uTLS изисква поне Go 1.20.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` и `wireguard-go` са обновени до последните версии, `quic-go` до `0.40.1` и `gvisor` до `20231204.0`

#### 1.8.0-rc.11

* Поправки и подобрения

#### 1.7.8

* Поправки и подобрения

#### 1.8.0-rc.10

* Поправки и подобрения

#### 1.7.7

* Поправена е проверката на `path` в транспорта на V2Ray **1**
* Поправки и подобрения

**1**:

Вижте [Транспорт на V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Поправки и подобрения

#### 1.8.0-rc.3

* Поправена е проверката на `path` в транспорта на V2Ray **1**
* Поправки и подобрения

**1**:

Вижте [Транспорт на V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Поправки и подобрения

#### 1.8.0-rc.1

* Поправки и подобрения

#### 1.8.0-beta.9

* Добавено е опростено откриване на зацикляне
* Поправки и подобрения

#### 1.7.5

* Поправки и подобрения

#### 1.8.0-alpha.17

* Добавена е поддръжка за GSO в TUN и системния интерфейс на WireGuard **1**
* uTLS е обновен до 1.5.4 **2**
* Обновени са зависимостите **3**
* Поправки и подобрения

**1**:

Вижте входа [TUN](/configuration/inbound/tun/) и изхода [WireGuard](/configuration/outbound/wireguard/).

**2**:

Добавени са няколко нови [отпечатъка](/configuration/shared/tls#utls). От тази версия uTLS изисква поне Go 1.20.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` и `wireguard-go` са обновени до последните версии, а `gvisor` до `20231204.0`

Това може да повреди нещо. Успех!

#### 1.7.4

* Поправки и подобрения

_Поради дългото чакане пускаме тази версия, без да изчакваме одобрение от App Store на Apple. Затова обновяванията за платформите на Apple ще се забавят._

#### 1.8.0-alpha.16

* Поправки и подобрения

#### 1.8.0-alpha.15

* Няколко хаотични промени **1**
* Поправки и подобрения

**1**:

Промяната цели да оптимизира използването на памет от неактивни връзки и може да засегне следните протоколи.

| Протокол | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP прокси сървър | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Мултиплексиране | ✗ | ✓ |
| Обикновен TLS (Trojan/VLESS без допълнителни подпротоколи) | ✓ | /                |
| Други протоколи | ✗ | ✗ |

Възможно е обаче всяка от досегашните функции да спре да работи. Моля, съобщавайте за всички проблеми с тази версия.

#### 1.8.0-alpha.13

* Поправки и подобрения

#### 1.8.0-alpha.10

* Добавена е опцията `idle_timeout` за изхода URLTest **1**
* Поправки и подобрения

**1**:

Когато URLTest остане неактивен за определен период, планираното измерване на закъснението се спира временно.

#### 1.7.2

* Поправки и подобрения

#### 1.8.0-alpha.8

* Съобщенията за грешки при декодиране на JSON вече съдържат контекст **1**
* Вътрешните заявки за fake-ip се отхвърлят **2**
* Поправки и подобрения

**1**:

Грешките при разбор на JSON вече включват пътя до текущия ключ. Важи само за компилации с Go 1.21+.

**2**:

Всички вътрешни DNS заявки вече пропускат DNS правила с `server` от тип `fakeip`, а DNS сървърът по подразбиране вече не може да бъде `fakeip`.

Промяната цели да предотврати неправилна употреба и обикновено не изисква действия.

#### 1.8.0-alpha.7

* Поправки и подобрения

#### 1.7.1

* Поправки и подобрения

#### 1.8.0-alpha.6

* Поправена е логиката за съпоставяне на набори от правила **1**
* Поправки и подобрения

**1**:

Правилата в условието `rule_set` вече могат логически да се разглеждат като обединени с правилото, което използва наборите, вместо да се прилага строго логическо И.

#### 1.8.0-alpha.5

* Паралелно инициализиране на набори от правила
* Самостоятелни правила `source_ip_is_private` и `ip_is_private` **1**

**1**:

В GeoIP никога не е имало държава `private`. Функцията всъщност беше реализирана във V2Ray. След като GeoIP беше обявен за остарял, направихме правилото самостоятелно. Вижте [Миграция](/migration/#мигриране-на-geoip-към-набори-от-правила-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Настройките на файла на кеша са отделени от Clash API в самостоятелни опции **1**
* Въвеждат се [набори от правила](/configuration/rule-set/) **2**
* Добавени са командите `sing-box geoip`, `sing-box geosite` и `sing-box rule-set` **3**
* Разрешено е влагането на логически правила **4**

**1**:

Вижте [Файл на кеша](/configuration/experimental/cache-file/) и [Миграция](/migration/#мигриране-на-кеш-файла-от-clash-api-към-самостоятелни-опции-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Наборите от правила са самостоятелни колекции от правила, които могат да се компилират в двоичен формат за по-добра производителност. В сравнение със старите ресурси GeoIP и Geosite те могат да съдържат повече типове правила, зареждат се по-бързо, използват по-малко памет и могат да се обновяват автоматично.

Вижте [Маршрутизиране#rule_set](/configuration/route/#rule_set), [Правило за маршрутизиране](/configuration/route/rule/), [Правило за DNS](/configuration/dns/rule/), [Набор от правила](/configuration/rule-set/), [Изходен формат](/configuration/rule-set/source-format/) и [Правило без действие](/configuration/rule-set/headless-rule/).

За миграция на ресурсите GEO вижте [Преминаване от GeoIP към набори от правила](/migration/#мигриране-на-geoip-към-набори-от-правила-migrate-geoip-to-rule-sets) и [Преминаване от Geosite към набори от правила](/migration/#мигриране-на-geosite-към-набори-от-правила-migrate-geosite-to-rule-sets).

**3**:

Новите команди управляват ресурсите GeoIP, Geosite и наборите от правила и помагат при прехвърляне на ресурсите GEO към набори от правила.

**4**:

Логическите правила за маршрутизиране, за DNS и в новите правила без действие вече могат да съдържат други логически правила.

### 1.7.0

* Поправки и подобрения

Важни промени след версия 1.6

* Добавена е [поддръжка за изключване на маршрути](/configuration/inbound/tun/) за входа TUN
* Добавена е [опцията за слушане на входа](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Добавена е поддръжка за [транспорта HTTPUpgrade на V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Сървърите за мултиплексиране и UoT са преместени във входа **3**
* Добавена е поддръжка за TCP Brutal при мултиплексиране **4**
* Добавени са правилата `wifi_ssid` и `wifi_bssid` за маршрутизиране и DNS **5**
* quic-go е обновен до v0.40.0
* gVisor е обновен до 20231113.0

**1**:

Когато опцията е включена, при UDP заявки през прокси към домейн в отговора се изпраща първоначалният адрес на пакета вместо съответния домейн.

Опцията осигурява съвместимост с клиенти като Surge, които не поддържат получаване на UDP пакети с имена на домейни като адреси.

**2**:

Въведено във V2Ray 5.10.0.

Новият транспорт HTTPUpgrade е по-бърз от WebSocket и е по-подходящ за използване на CDN не по предназначение.

**3**:

От версия 1.7.0 мултиплексирането вече не е включено по подразбиране и трябва да се включи изрично в опциите на входа.

**4**

Алгоритъмът Brutal на Hysteria за контрол на претоварването е реализиран за TCP. На сървъра с Linux трябва да се инсталира модул за ядрото. За подробности вижте [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Поддържа се само в графичните клиенти за Android и платформите на Apple.

#### 1.7.0-rc.3

* Поправки и подобрения

#### 1.6.7

* В самостоятелния графичен клиент за macOS е добавен бутон за деинсталиране на SystemExtension
* Възстановен е липсващият потребителски контекст за UDP във входовете TUIC и Hysteria2
* Поправки и подобрения

#### 1.7.0-rc.2

* Възстановен е липсващият потребителски контекст за UDP във входовете TUIC и Hysteria2
* В самостоятелния графичен клиент за macOS е добавен бутон за деинсталиране на SystemExtension

#### 1.6.6

* Поправки и подобрения

#### 1.7.0-rc.1

* Поправки и подобрения

#### 1.7.0-beta.5

* gVisor е обновен до 20231113.0
* Поправки и подобрения

#### 1.7.0-beta.4

* Добавени са правилата `wifi_ssid` и `wifi_bssid` за маршрутизиране и DNS **1**
* Поправки и подобрения

**1**:

Поддържа се само в графичните клиенти за Android и платформите на Apple.

#### 1.7.0-beta.3

* Поправено е неправилното презадаване на TTL при стойност нула
* Поправки и подобрения

#### 1.6.5

* Отстранен е срив при неуспешно удостоверяване на входа TUIC
* Поправки и подобрения

#### 1.7.0-beta.2

* Отстранен е срив при неуспешно удостоверяване на входа TUIC
* quic-go е обновен до v0.40.0
* Поправки и подобрения

#### 1.6.4

* Поправки и подобрения

#### 1.7.0-beta.1

* Поправки и подобрения

#### 1.6.3

* Поправено е автоматичното обновяване на профили в iOS и Android
* Поправки и подобрения

#### 1.7.0-alpha.11

* Поправено е автоматичното обновяване на профили в iOS и Android
* Поправки и подобрения

#### 1.7.0-alpha.10

* Поправена е работата на tcp-brutal с TLS
* Отстранен е проблем, при който клиентът за Android понякога не се затваряше
* Поправки и подобрения

#### 1.6.2

* Поправки и подобрения

#### 1.6.1

* Нашият [клиент за Android](/clients/android/) вече е достъпен в Google Play Store ▶️
* Поправки и подобрения

#### 1.7.0-alpha.6

* Поправки и подобрения

#### 1.7.0-alpha.4

* Сървърите за мултиплексиране и UoT са преместени във входа **1**
* Добавена е поддръжка за TCP Brutal при мултиплексиране **2**

**1**:

От версия 1.7.0 мултиплексирането вече не е включено по подразбиране и трябва да се включи изрично в опциите на входа.

**2**

Алгоритъмът Brutal на Hysteria за контрол на претоварването е реализиран за TCP. На сървъра с Linux трябва да се инсталира модул за ядрото. За подробности вижте [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Добавена е поддръжка за [транспорта HTTPUpgrade на V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Поправки и подобрения

**1**:

Въведено във V2Ray 5.10.0.

Новият транспорт HTTPUpgrade е по-бърз от WebSocket и е по-подходящ за използване на CDN не по предназначение.

### 1.6.0

* Поправки и подобрения

Важни промени след версия 1.5

* Нашият [клиент за Apple tvOS](/clients/apple/) вече е достъпен в App Store 🍎
* Обновен е контролът на претоварването BBR за TUIC и Hysteria2 **1**
* Обновен е контролът на претоварването Brutal за Hysteria2
* Добавена е опцията `brutal_debug` за Hysteria2
* Обновена е старата версия на протокола Hysteria **2**
* Добавена е команда за генериране на самоподписан TLS сертификат и двойка ключове
* Премахнати са [остарелите функции](/deprecated/), както беше договорено

**1**:

Нито една от досегашните реализации на алгоритъма BBR за контрол на претоварването на Go не е преминала преглед на кода или модулни тестове. Тази актуализация цели да отстрани недостатъците при многократно изпращане в старата реализация, но може да създаде нови проблеми.

**2**

След обсъждане с първоначалния автор параметрите на алгоритъма Brutal за контрол на претоварването и на QUIC в стария протокол (Hysteria 1) са уеднаквени с тези в Hysteria 2

#### 1.7.0-alpha.2

* Отстранени са грешки, появили се във версия 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Добавена е [поддръжка за изключване на маршрути](/configuration/inbound/tun/) за входа TUN
* Добавена е [опцията за слушане на входа](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Поправки и подобрения

**1**:

Когато опцията е включена, при UDP заявки през прокси към домейн в отговора се изпраща първоначалният адрес на пакета вместо съответния домейн.

Опцията осигурява съвместимост с клиенти като Surge, които не поддържат получаване на UDP пакети с имена на домейни като адреси.

#### 1.5.5

* Поправена е работата на `auto_route` с IPv6 в Linux **1**
* Добавени са компилации за по-стари версии на Windows и macOS **2**
* Поправки и подобрения

**1**:

При включена опция `auto_route` и изключена `strict_route` устройството вече е достъпно от външни IPv6 адреси.

**2**:

Компилирано с Go 1.20, последната версия, работеща в Windows 7, 8, Server 2008, Server 2012 и macOS 10.13 High Sierra и 10.14 Mojave.

#### 1.6.0-rc.4

* Поправки и подобрения

#### 1.6.0-rc.1

* Добавени са компилации за по-стари версии на Windows и macOS **1**
* Поправки и подобрения

**1**:

Компилирано с Go 1.20, последната версия, работеща в Windows 7, 8, Server 2008, Server 2012 и macOS 10.13 High Sierra и 10.14 Mojave.

#### 1.6.0-beta.4

* Поправена е работата на `auto_route` с IPv6 в Linux **1**
* Поправки и подобрения

**1**:

При включена опция `auto_route` и изключена `strict_route` устройството вече е достъпно от външни IPv6 адреси.

#### 1.5.4

* Отстранен е срив на кеша на Clash на устройства с arm32
* Поправки и подобрения

#### 1.6.0-beta.3

* Обновена е старата версия на протокола Hysteria **1**
* Поправки и подобрения

**1**

След обсъждане с първоначалния автор параметрите на алгоритъма Brutal за контрол на претоварването и на QUIC в стария протокол (Hysteria 1) са уеднаквени с тези в Hysteria 2

#### 1.6.0-beta.2

* Добавена е команда за генериране на самоподписан TLS сертификат и двойка ключове
* Обновен е контролът на претоварването Brutal за Hysteria2
* Отстранен е срив на кеша на Clash на устройства с arm32
* golang.org/x/net е обновен до v0.17.0
* Поправки и подобрения

#### 1.6.0-beta.3

* Обновена е старата версия на протокола Hysteria **1**
* Поправки и подобрения

**1**

След обсъждане с първоначалния автор параметрите на алгоритъма Brutal за контрол на претоварването и на QUIC в стария протокол (Hysteria 1) са уеднаквени с тези в Hysteria 2

#### 1.6.0-beta.2

* Добавена е команда за генериране на самоподписан TLS сертификат и двойка ключове
* Обновен е контролът на претоварването Brutal за Hysteria2
* Отстранен е срив на кеша на Clash на устройства с arm32
* golang.org/x/net е обновен до v0.17.0
* Поправки и подобрения

#### 1.5.3

* Отстранени са проблеми със съвместимостта с Android 14
* Поправки и подобрения

#### 1.6.0-beta.1

* Поправки и подобрения

#### 1.6.0-alpha.5

* Отстранени са проблеми със съвместимостта с Android 14
* Обновен е контролът на претоварването BBR за TUIC и Hysteria2 **1**
* Поправки и подобрения

**1**:

Нито една от досегашните реализации на алгоритъма BBR за контрол на претоварването на Go не е преминала преглед на кода или модулни тестове. Тази актуализация цели да отстрани изтичане на памет в новата реализация от версия 1.6.0-alpha.1, но може да създаде нови проблеми.

#### 1.6.0-alpha.4

* Добавена е опцията `brutal_debug` за Hysteria2
* Поправки и подобрения

#### 1.5.2

* Нашият [клиент за Apple tvOS](/clients/apple/) вече е достъпен в App Store 🍎
* Поправки и подобрения

#### 1.6.0-alpha.3

* Поправки и подобрения

#### 1.6.0-alpha.2

* Поправки и подобрения

#### 1.5.1

* Поправки и подобрения

#### 1.6.0-alpha.1

* Обновен е контролът на претоварването BBR за TUIC и Hysteria2 **1**
* quic-go е обновен до v0.39.0
* gVisor е обновен до 20230814.0
* Премахнати са [остарелите функции](/deprecated/), както беше договорено
* Поправки и подобрения

**1**:

Нито една от досегашните реализации на алгоритъма BBR за контрол на претоварването на Go не е преминала преглед на кода или модулни тестове. Тази актуализация цели да отстрани недостатъците при многократно изпращане в старата реализация, но може да създаде нови проблеми.

### 1.5.0

* Поправки и подобрения

Важни промени след версия 1.4

* Добавена е поддръжка за [ECH сървър](/configuration/shared/tls/) в TLS
* Подобрена е конфигурацията на клиента TLS ECH
* Добавен е генератор на двойки ключове за TLS ECH **1**
* Добавена е поддръжка за TLS ECH в протоколи, базирани на QUIC **2**
* Добавена е поддръжка за KDE за опцията `set_system_proxy` на HTTP входа
* Добавена е поддръжка за протокола Hysteria2 **3**
* Добавена е опцията `interrupt_exist_connections` за изходите `Selector` и `URLTest` **4**
* Добавена е поддръжка за проверка DNS01 при издаване на TLS сертификати чрез ACME **5**
* Добавена е командата `merge` **6**
* Отбелязани са [остарелите функции](/deprecated/)

**1**:

Команда `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Поддържат се всички входове и изходи, включително `Naiveproxy`, `Hysteria[/2]`, `TUIC` и `V2ray QUIC transport`.

**3**:

Вижте [Входящи връзки Hysteria2](/configuration/inbound/hysteria2/) и [Изходящи връзки Hysteria2](/configuration/outbound/hysteria2/)

За описание на протокола вижте [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Прекъсва съществуващите връзки при смяна на избрания изход.

Тази настройка засяга само входящите връзки. Вътрешните връзки винаги се прекъсват.

**5**:

Поддържат се само `Alibaba Cloud DNS` и `Cloudflare`. Вижте [Полета за ACME](/configuration/shared/tls#полета-за-acme-acme-fields) и [Полета за проверка DNS01](/configuration/shared/dns01_challenge/).

**6**:

Командата обработва също ресурсите, посочени чрез пътища в конфигурационния файл, и ги вгражда в конфигурацията, например TLS сертификати или частни ключове за SSH.

#### 1.5.0-rc.6

* Поправки и подобрения

#### 1.4.6

* Поправки и подобрения

#### 1.5.0-rc.5

* Отстранена е уязвимост, свързана с неправилно удостоверяване на входа SOCKS5
* Поправки и подобрения

**Известие за сигурността**

Тази актуализация отстранява уязвимост, свързана с неправилно удостоверяване на входа SOCKS в sing-box. Тя позволява на нападател да заобиколи удостоверяването на потребителите чрез специално създадени заявки. Препоръчваме на всички, които предоставят достъп до SOCKS сървъри с потребителско удостоверяване в незащитена среда, да обновят sing-box незабавно.

#### 1.4.5

* Отстранена е уязвимост, свързана с неправилно удостоверяване на входа SOCKS5
* Поправки и подобрения

**Известие за сигурността**

Тази актуализация отстранява уязвимост, свързана с неправилно удостоверяване на входа SOCKS в sing-box. Тя позволява на нападател да заобиколи удостоверяването на потребителите чрез специално създадени заявки. Препоръчваме на всички, които предоставят достъп до SOCKS сървъри с потребителско удостоверяване в незащитена среда, да обновят sing-box незабавно.

#### 1.5.0-rc.3

* Поправки и подобрения

#### 1.5.0-beta.12

* Добавена е командата `merge` **1**
* Поправки и подобрения

**1**:

Командата обработва също ресурсите, посочени чрез пътища в конфигурационния файл, и ги вгражда в конфигурацията, например TLS сертификати или частни ключове за SSH.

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

* Добавена е поддръжка за проверка DNS01 при издаване на TLS сертификати чрез ACME **1**
* Поправки и подобрения

**1**:

Поддържат се само `Alibaba Cloud DNS` и `Cloudflare`. Вижте [Полета за ACME](/configuration/shared/tls#полета-за-acme-acme-fields) и [Полета за проверка DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Добавена е опцията `interrupt_exist_connections` за изходите `Selector` и `URLTest` **1**
* Поправки и подобрения

**1**:

Прекъсва съществуващите връзки при смяна на избрания изход.

Тази настройка засяга само входящите връзки. Вътрешните връзки винаги се прекъсват.

#### 1.4.3

* Поправки и подобрения

#### 1.5.0-beta.8

* Поправки и подобрения

#### 1.4.2

* Поправки и подобрения

#### 1.5.0-beta.6

* Отстранени са проблеми със съвместимостта с официалните сървър и клиент на Hysteria2
* Поправки и подобрения
* Отбелязани са [остарелите функции](/deprecated/)

#### 1.5.0-beta.3

* Поправки и подобрения
* Обновена е документацията за Hysteria2 **1**

**1**:

Добавени са бележки за проблеми със съвместимостта с официалните сървър и клиент на Hysteria2 при използване на `fastOpen=false` или UDP MTU >= 1200.

#### 1.5.0-beta.2

* Добавена е поддръжка за протокола Hysteria2 **1**
* Поправки и подобрения

**1**:

Вижте [Входящи връзки Hysteria2](/configuration/inbound/hysteria2/) и [Изходящи връзки Hysteria2](/configuration/outbound/hysteria2/)

За описание на протокола вижте [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Добавена е поддръжка за [ECH сървър](/configuration/shared/tls/) в TLS
* Подобрена е конфигурацията на клиента TLS ECH
* Добавен е генератор на двойки ключове за TLS ECH **1**
* Добавена е поддръжка за TLS ECH в протоколи, базирани на QUIC **2**
* Добавена е поддръжка за KDE за опцията `set_system_proxy` на HTTP входа

**1**:

Команда `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Поддържат се всички входове и изходи, включително `Naiveproxy`, `Hysteria`, `TUIC` и `V2ray QUIC transport`.

#### 1.4.1

* Поправки и подобрения

### 1.4.0

* Отстранени са грешки и са обновени зависимостите

Важни промени след версия 1.3

* Добавена е поддръжка за TUIC **1**
* Добавена е опцията `udp_over_stream` за клиента TUIC **2**
* Добавена е поддръжка за MultiPath TCP **3**
* Добавени са опциите `include_interface` и `exclude_interface` за входа TUN
* Периодичните задачи се спират временно при липса на мрежа или неактивност на устройството
* Подобрени са клиентите за Android и платформите на Apple

*1*:

Вижте [Входящи връзки TUIC](/configuration/inbound/tuic/) и [Изходящи връзки TUIC](/configuration/outbound/tuic/)

**2**:

Това е адаптация на [протокола UDP през TCP](/configuration/shared/udp-over-tcp/) за TUIC, която добавя липсващия в TUIC режим за препредаване на UDP чрез потоци QUIC. Тъй като е допълнителен протокол, за сървър трябва да използвате sing-box или друга съвместима с него програма.

Този режим не носи полза при обичайно проксиране на UDP и трябва да се използва само за препредаване на потоков UDP трафик (предимно потоци QUIC).

*3*:

Изисква sing-box да е компилиран с Go 1.21.

#### 1.4.0-rc.3

* Поправки и подобрения

#### 1.4.0-rc.2

* Поправки и подобрения

#### 1.4.0-rc.1

* Поправена е работата на UDP в TUIC

#### 1.4.0-beta.6

* Добавена е опцията `udp_over_stream` за клиента TUIC **1**
* Добавени са опциите `include_interface` и `exclude_interface` за входа TUN
* Поправки и подобрения

**1**:

Това е адаптация на [протокола UDP през TCP](/configuration/shared/udp-over-tcp/) за TUIC, която добавя липсващия в TUIC режим за препредаване на UDP чрез потоци QUIC. Тъй като е допълнителен протокол, за сървър трябва да използвате sing-box или друга съвместима с него програма.

Този режим не носи полза при обичайно проксиране на UDP и трябва да се използва само за препредаване на потоков UDP трафик (предимно потоци QUIC).

#### 1.4.0-beta.5

* Поправки и подобрения

#### 1.4.0-beta.4

* Графичните клиенти запомнят кои групи са разгънати
* Поправки и подобрения

#### 1.4.0-beta.3

* Поправки и подобрения

#### 1.4.0-beta.2

* Добавена е поддръжка за MultiPath TCP **1**
* Поради промени в зависимостите отпада поддръжката за QUIC с Go 1.18 и 1.19
* Поправки и подобрения

*1*:

Изисква sing-box да е компилиран с Go 1.21.

#### 1.4.0-beta.1

* Добавена е поддръжка за TUIC **1**
* Периодичните задачи се спират временно при липса на мрежа или неактивност на устройството
* Поправки и подобрения

*1*:

Вижте [Входящи връзки TUIC](/configuration/inbound/tuic/) и [Изходящи връзки TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Поправки и подобрения

#### 1.3.5

* Поправки и подобрения
* Представяме нашите клиентски приложения за [Apple tvOS](/clients/apple/) **1**
* В клиента за Android са добавени прокси по приложения и задействане при инсталиране или обновяване на приложение
* Добавена е поддръжка за споделяне на профили в клиентите за Android, iOS и macOS

**1**:

Поради изискването за tvOS 17 засега приложението не може да се изпрати за одобрение в App Store и може да се изтегли само чрез TestFlight.

#### 1.3.4

* Поправки и подобрения
* Вече сме в [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) и винаги ще сме безплатни! Поради по-строгия и бавен преглед версиите в магазина ще излизат със закъснение.
* Създадохме самостоятелна версия на клиента за macOS (първоначалното разширение на приложението разчита на разпространение чрез App Store). Можете да я изтеглите като SFM-version-universal.zip от файловете на изданието.

#### 1.3.3

* Поправки и подобрения

#### 1.3.1-rc.1

* Отстранени са грешки и са обновени зависимостите

#### 1.3.1-beta.3

* Представяме новите ни клиентски приложения за [iOS](/clients/apple/) и [macOS](/clients/apple/) **1**
* Поправки и подобрения

**1**:

Старата връзка за TestFlight и старото приложение вече не са валидни.

#### 1.3.1-beta.2

* Отстранени са грешки и са обновени зависимостите

#### 1.3.1-beta.1

* Поправки и подобрения

### 1.3.0

* Отстранени са грешки и са обновени зависимостите

Важни промени след версия 1.2

* Добавена е поддръжка за [FakeIP](/configuration/dns/fakeip/) **1**
* Подобрено е мултиплексирането **2**
* Добавена е поддръжка за [обратно съпоставяне в DNS](/configuration/dns#reverse_mapping)
* Добавено е действието `rewrite_ttl` за DNS правила
* Добавена е опцията `store_fakeip` за Clash API
* Добавена е поддръжка за множество отсрещни възли за изхода [WireGuard](/configuration/outbound/wireguard#peers)
* Добавено е откриване на зацикляне
* Добавена е съвместимост на Clash API с API на Clash.Meta
* Yacd-meta се изтегля по подразбиране, ако посочената директория `external_ui` на Clash е празна
* Добавени са опции за път и заглавни полета за HTTP изхода
* URLTest повтаря проверката след промени в мрежата
* Поправен е стекът `system` за TUN в iOS
* Поправено е следенето на мрежата в Android и iOS
* Обновени са протоколите VLESS и XUDP
* splice вече работи със системи за статистика на трафика като Clash API
* Значително е намалено използването на памет от неактивни връзки
* Подобрено е кеширането на DNS отговори
* Добавена е [опцията](/configuration/dns#independent_cache) `independent_cache` за DNS
* Клиентът Shadowsocks е пренаписан
* Добавена е поддръжка за мултиплексиране за изхода VLESS
* Правилата на защитната стена на Windows се добавят автоматично, за да работи системният стек на TUN
* Поправена е поддръжката за TLS 1.2 в клиента shadow-tls
* Добавена е [опцията](/configuration/experimental/cache-file/#cache_id) `cache_id` за файла на кеша на Clash
* Поправен е DNS транспортът `local` за Android

*1*:

За повече информация вижте [Често задавани въпроси](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Добавени са новият протокол за мултиплексиране `h2mux` и опцията `padding`. Вижте [Мултиплексиране](/configuration/shared/multiplex/).

#### 1.3-rc2

* Поправен е DNS транспортът `local` за Android
* Отстранени са грешки и са обновени зависимостите

#### 1.3-rc1

* Отстранени са грешки и са обновени зависимостите

#### 1.3-beta14

* Поправки и подобрения

#### 1.3-beta13

* Поправено е разрешаването на домейни във fakeip  **1**
* Маршрутизирането на слой 3 е обявено за остаряло
* Отстранени са грешки и са обновени зависимостите

**1**:

Ако адресът на местоназначението на връзката е получен от fakeip, DNS правилата със сървър от тип fakeip ще се пропускат.

#### 1.3-beta12

* Правилата на защитната стена на Windows се добавят автоматично, за да работи системният стек на TUN
* Поправена е поддръжката за TLS 1.2 в клиента shadow-tls
* Добавена е [опцията](/configuration/experimental/cache-file/#cache_id) `cache_id` за файла на кеша на Clash
* Поправки и подобрения

#### 1.3-beta11

* Отстранени са грешки и са обновени зависимостите

#### 1.3-beta10

* Подобрено е директното копиране **1**
* Подобрено е кеширането на DNS отговори
* Добавена е [опцията](/configuration/dns#independent_cache) `independent_cache` за DNS
* Клиентът Shadowsocks е пренаписан **2**
* Добавена е поддръжка за мултиплексиране за изхода VLESS
* Зададен е TCP keep-alive за TCP връзките на WireGuard със стека gVisor
* Поправки и подобрения

**1**:

* splice вече работи със системи за статистика на трафика като Clash API
* Значително е намалено използването на памет от неактивни връзки

**2**:

Подобрена е производителността и е намалено използването на памет.

#### 1.3-beta9

* Подобрено е мултиплексирането **1**
* Поправки и подобрения

*1*:

Добавени са новият протокол за мултиплексиране `h2mux` и опцията `padding`. Вижте [Мултиплексиране](/configuration/shared/multiplex/).

#### 1.2.6

* Отстранени са грешки и са обновени зависимостите

#### 1.3-beta8

* Поправен е стекът `system` за TUN в iOS
* Поправено е следенето на мрежата в Android и iOS
* Обновени са протоколите VLESS и XUDP **1**
* Поправки и подобрения

*1*:

Тази актуализация нарушава съвместимостта на XUDP във VLESS при включен режим vision.

#### 1.3-beta7

* Добавени са опциите `path` и `headers` за HTTP изхода
* Добавена е поддръжка за множество потребители на входа Shadowsocks със стария AEAD
* Поправки и подобрения

#### 1.2.4

* Поправки и подобрения

#### 1.3-beta6

* Поправено е повторното свързване на WireGuard
* URLTest повтаря проверката след промени в мрежата
* Отстранени са грешки и са обновени зависимостите

#### 1.3-beta5

* Добавена е съвместимост на Clash API с API на Clash.Meta
* Yacd-meta се изтегля по подразбиране, ако посочената директория `external_ui` на Clash е празна
* Добавени са опции за път и заглавни полета за HTTP изхода
* Поправки и подобрения

#### 1.3-beta4

* Отстранени са грешки

#### 1.3-beta2

* clash-dashboard се изтегля, ако посочената директория `external_ui` на Clash е празна
* Отстранени са грешки и са обновени зависимостите

#### 1.3-beta1

* Добавена е поддръжка за [обратно съпоставяне в DNS](/configuration/dns#reverse_mapping)
* Добавена е поддръжка за [маршрутизиране на слой 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Добавено е действието `rewrite_ttl` за DNS правила
* Добавена е поддръжка за [FakeIP](/configuration/dns/fakeip/) **2**
* Добавена е опцията `store_fakeip` за Clash API
* Добавена е поддръжка за множество отсрещни възли за изхода [WireGuard](/configuration/outbound/wireguard#peers)
* Добавено е откриване на зацикляне

*1*:

Засега може да се използва за [насочване на връзки директно към WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) или за блокиране на връзки на ниво IP.

*2*:

За повече информация вижте [Често задавани въпроси](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Представяме [новия ни клиент за Android](/clients/android/)
* Подобрено е преобразуването на целевия адрес при UDP връзки към домейни чрез NAT
* Обновен е протоколът Reality
* Поправено е изчисляването на TTL за DNS отговори
* Поправена е съвместимостта на HTTP транспорта на V2Ray
* Отстранени са грешки и са обновени зависимостите

#### 1.2.2

* DNS правилата вече приемат изход `any` **1**
* Отстранени са грешки и са обновени зависимостите

*1*:

С правилото за изход `any` вече можете да съпоставяте заявки за адреси на сървъри, без да въвеждате всички домейни на сървърите в правилото `domain`.

#### 1.2.1

* Добавен е липсващият хост по подразбиране в заявките на HTTP транспорта на V2Ray
* DNS кешът на macOS се изчиства при стартиране и спиране на TUN
* Отстранени са проблеми със съвместимостта на прихващането на DNS заявки в TUN със systemd-resolved

### 1.2.0

* Отстранени са грешки и са обновени зависимостите

Важни промени след версия 1.1

* Представяме [новия ни клиент за iOS](/clients/apple/)
* Представяме [версия 2 на протокола UDP през TCP](/configuration/shared/udp-over-tcp/)
* Добавени са [опции за платформата](/configuration/inbound/tun#platform) за входа TUN
* Добавена е [версия 3 на протокола ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Добавена е поддръжка за [VLESS сървър](/configuration/inbound/vless/) и [vision](/configuration/outbound/vless#flow)
* Добавена е поддръжка за [Reality TLS](/configuration/shared/tls/)
* Добавена е [услуга NTP](/configuration/ntp/)
* Добавена е поддръжка за [DNS сървър чрез DHCP](/configuration/dns/server/)
* Добавена е поддръжка за [проверка на ключа на хоста](/configuration/outbound/ssh/) в SSH
* Добавено е условието [query_type](/configuration/dns/rule/) за DNS правила
* Добавена е поддръжка за резервен вариант за транспорта на V2Ray
* Добавена е поддръжка за потребителски TLS сървър за транспортите на V2Ray, базирани на HTTP
* Добавена е поддръжка за проверка на работоспособността на транспортите на V2Ray, базирани на HTTP
* Добавена е поддръжка за множество конфигурации

#### 1.2-rc1

* Отстранени са грешки и са обновени зависимостите

#### 1.2-beta10

* Добавена е поддръжка за множество конфигурации **1**
* Отстранени са грешки и са обновени зависимостите

*1*:

Вече можете да задавате параметъра `--config` или `-c` многократно или да използвате новия параметър `--config-directory` или `-C`, за да заредите всички конфигурационни файлове в дадена директория.

Заредените конфигурационни файлове се сортират по име. За да определите реда на обединяване, добавете цифров префикс към имената им.

#### 1.1.7

* Подобрена е стабилността на сървъра VMess
* Поправено е неправилното определяне на интерфейса по подразбиране от `auto_detect_interface` в Windows
* Отстранени са грешки и са обновени зависимостите

#### 1.2-beta9

* Представяме [версия 2 на протокола UDP през TCP](/configuration/shared/udp-over-tcp/)
* Добавена е поддръжка за проверка на работоспособността на транспортите на V2Ray, базирани на HTTP
* Премахнато е ограничението за дължината на short_id в конфигурацията на Reality TLS
* Отстранени са грешки и са обновени зависимостите

#### 1.2-beta8

* Обновени са библиотеките Reality и uTLS
* Поправено е неправилното определяне на интерфейса по подразбиране от `auto_detect_interface` в Windows

#### 1.2-beta7

* Отстранен е проблем със съвместимостта между подпротокола vision на VLESS и клиента Xray-core
* Подобрена е стабилността на сървъра VMess

#### 1.2-beta6

* Представяме [новия ни клиент за iOS](/clients/apple/)
* Добавени са [опции за платформата](/configuration/inbound/tun#platform) за входа TUN
* Добавена е поддръжка за потребителски TLS сървър за транспортите на V2Ray, базирани на HTTP
* Добавени са команди за генериране
* XUDP е включен по подразбиране във VLESS
* Обновен е сървърът Reality
* Обновен е протоколът vision
* Поправена е [настройката flow за потребители в сървъра VLESS](/configuration/inbound/vless#usersflow)
* Поправки на грешки
* Обновени са зависимостите

#### 1.2-beta5

* Добавена е поддръжка за [VLESS сървър](/configuration/inbound/vless/) и [vision](/configuration/outbound/vless#flow)
* Добавена е поддръжка за [Reality TLS](/configuration/shared/tls/)
* Поправено е съпоставянето на частни адреси

#### 1.1.6

* Подобрена е заявката на VMess
* Поправено е пренасочването на IPv6 в Linux
* Поправено е съпоставянето на частни адреси в GeoIP
* Поправен е разборът на UDP съобщенията на Hysteria
* Поправен е отговорът на заявката CONNECT в SOCKS
* Защитата на заглавната част на VMess се изключва при активен транспорт
* Обновени са номерът на версията и началната сол за QUIC v2

#### 1.2-beta4

* Добавена е [услуга NTP](/configuration/ntp/)
* Добавена е поддръжка за няколко имена на сървъри и множество потребители в ShadowTLS
* Добавена е поддръжка за строг режим в ShadowTLS v3
* Добавена е поддръжка за uTLS в ShadowTLS v3

#### 1.2-beta3

* Обновени са номерът на версията и началната сол за QUIC v2
* Поправена е реализацията на ShadowTLS v3

#### 1.2-beta2

* Добавена е [версия 3 на протокола ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Добавена е поддръжка за резервен вариант за транспорта на V2Ray
* Поправен е разборът на UDP съобщенията на Hysteria
* Поправен е отговорът на заявката CONNECT в SOCKS
* Защитата на заглавната част на VMess се изключва при активен транспорт

#### 1.2-beta1

* Добавена е поддръжка за [DNS сървър чрез DHCP](/configuration/dns/server/)
* Добавена е поддръжка за [проверка на ключа на хоста](/configuration/outbound/ssh/) в SSH
* Добавено е условието [query_type](/configuration/dns/rule/) за DNS правила
* Добавен е API на V2Ray за [потребителска статистика](/configuration/experimental/v2ray-api/#statsusers)
* Добавен е нов API на Clash за DNS заявки
* Подобрена е заявката на VMess
* Поправено е пренасочването на IPv6 в Linux
* Поправено е съпоставянето на частни адреси в GeoIP

#### 1.1.5

* Добавена е поддръжка за Go 1.20
* Поправена е стойността на DF по подразбиране за входовете
* Поправено е маршрутизирането по auth_user за входа Naive
* Поправена е заглавната част на gRPC lite
* При съпоставяне на домейни правилата за маршрутизиране не различават главни и малки букви

#### 1.1.4

* Поправен е журналът на DNS
* Предотвратен е запис в затворена h2 връзка
* Поправено е създаването на UDP транспорт за DNS от необработен IPv6 адрес

#### 1.1.2

* Поправено е удостоверяването в HTTP проксито
* Поправено е извличането на потребителя от пакетна връзка през поток
* Поправен е TTL на DNS отговорите
* Поправена е замяната на параметри на пакетни връзки
* Списъкът с изключения за системното прокси вече не се презаписва
* Подобрен е журналът на DNS

#### 1.1.1

* Поправена е конфигурацията на ACME
* Поправена е пакетната връзка на VMess
* Скрито е съобщението за грешка при задаване на DF в quic-go

#### 1.1

* Поправено е затварянето на кеша на Clash

Важни промени след версия 1.0

* Добавена е поддръжка за работа с VPNService на Android
* Добавена е поддръжка за TUN за изхода WireGuard
* Добавен е системен стек за TUN
* Добавен е филтър за коментари в конфигурацията
* Добавена е опция за приемане на връзки и без заглавна част на протокола PROXY
* Добавена е поддръжка за режим на Clash и запазване на състоянието
* Добавена е поддръжка за TLS ECH и uTLS в опциите за изходящи TLS връзки
* Вградени са simple-obfs и v2ray-plugin
* Добавен е изход ShadowsocksR
* Добавени са изход VLESS и XUDP
* Пропуска се изчакването на отговор при договаряне на TCP връзка в Hysteria
* Добавена е поддръжка за мултиплексиране на V2Ray във всички входове
* Добавена е поддръжка за XUDP във VMess
* Подобрен е записът в WebSocket
* Подобрено е връщането на данни чрез TProxy
* Отстранено е изтичане на DNS заявки, причинено от стандартното разрешаване на имена през няколко мрежови интерфейса в Windows
* Добавена е опцията за слушане sniff_timeout
* Добавена е поддръжка за потребителски маршрути в TUN
* Добавена е опция за задаване на резервираните байтове в WireGuard
* bind_address е разделено на отделни настройки за IPv4 и IPv6
* Добавена е поддръжка за ShadowTLS v1 и v2

#### 1.1-rc1

* Поправена е конфигурацията на TLS за h2 сървъра
* Отстранен е срив при въвеждане на невалиден метод в многопотребителски вход Shadowsocks
* Поправено е слушането за UDP пакети
* Поправена е проверката за невалидни пакети в macOS

#### 1.1-beta18

* Подсилена е защитата на сървъра ShadowTLS срещу активно сондиране **1**

**1**:

Опцията `fallback_after` е премахната.

#### 1.1-beta17

* Поправен е сървърът ShadowTLS **1**

*1*:

Добавена е опцията [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Добавена е поддръжка за новите крайни срокове в x/h2
* Поправено е копирането през канал
* Поправено е дешифрирането на пакети xplus
* Поправено е съпоставянето по име на процес в macOS Ventura
* Поправено е поддържането на връзката в smux
* Поправен е буферът за заявки на VMess
* Поправен е транспортът h2c
* Поправена е работата на GeoIP в Tor
* Поправено е свързването по UDP в клиента за мултиплексиране
* Поправена е стандартната стратегия за DNS транспорт

#### 1.1-beta16

* Подобрен е сървърът ShadowTLS
* Поправена е стандартната стратегия за DNS транспорт
* uTLS е обновен до v1.2.0

#### 1.1-beta15

* Добавена е поддръжка за новите крайни срокове в x/h2
* Поправено е свързването по UDP в клиента за мултиплексиране
* Поправен е DNS буферът
* Поправено е повторното изпращане на DNS заявки през QUIC
* Поправено е създаването на конфигурация за TLS
* Поправена е работата на ALPN с WebSocket
* Поправена е работата на GeoIP в Tor

#### 1.1-beta14

* Добавена е поддръжка за множество потребители на входа Hysteria **1**
* Добавена е поддръжка за потребителски TLS клиент в стандартния gRPC
* Поправено е поддържането на връзката в smux
* Поправен е буферът за заявки на VMess
* Поправено е поведението на локалния DNS сървър по подразбиране
* Поправен е транспортът h2c

*1*:

Полетата `auth` и `auth_str` са заменени с полето `users`.

#### 1.1-beta13

* Добавена е опция за задаване на броя паралелни задачи за изхода WireGuard
* bind_address е разделено на отделни настройки за IPv4 и IPv6
* Управлението на WFP е преместено в строгия режим на маршрутизиране
* Отстранен е срив при затваряне на изхода WireGuard
* Поправено е съпоставянето по име на процес в macOS Ventura
* @HyNetwork поправи миграцията на QUIC връзки
* @HyNetwork поправи обработката на SNI от QUIC клиента

#### 1.1-beta12

* Поправена е конфигурацията на uTLS
* quic-go е обновен до v0.30.0
* cloudflare-tls е обновен до go1.18.7

#### 1.1-beta11

* Добавена е опция за задаване на резервираните байтове в WireGuard
* Поправен е ShadowTLS v2
* Поправен е DNS транспортът h3
* Поправено е копирането през канал
* Поправено е дешифрирането на пакети xplus
* Поправен е API на V2Ray
* Скрито е съобщението за грешка при липса на мрежа
* Подобрен е локалният DNS транспорт

#### 1.1-beta10

* Добавена е опцията за слушане [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Добавена е поддръжка за [потребителски маршрути](/configuration/inbound/tun#inet4_route_address) в TUN **1**
* Поправено е следенето на интерфейсите
* Поправено е заделянето на място в началото на буфера за WebSocket
* Поправено е договарянето на uTLS
* Поправен е изходът SSH
* Поправено е разпознаването на фрагментирано съобщение ClientHello в QUIC
* Поправена е настройката на DF за Hysteria
* Отстранено е препълване в Naive
* Местоназначението се проверява преди свързване по UDP
* uTLS е обновен до v1.1.5
* tfo-go е обновен до v2.0.2
* fsnotify е обновен до v1.6.0
* grpc е обновен до v1.50.1

*1*:

Опцията `strict_route` е премахната в Windows.

#### 1.0.6

* Поправен е изходът SSH
* Поправено е разпознаването на фрагментирано съобщение ClientHello в QUIC
* Отстранено е препълване в Naive
* Местоназначението се проверява преди свързване по UDP

#### 1.1-beta9

* Поправено е маршрутизирането в Windows **1**
* Добавен е [API за статистика на V2Ray](/configuration/experimental/v2ray-api/)
* Добавена е поддръжка за ShadowTLS v2 **2**
* Поправки и подобрения

**1**:

* Отстранено е изтичане на DNS заявки, причинено от [стандартното разрешаване на имена през няколко мрежови интерфейса](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) в Windows
* DNS кешът на Windows се изчиства при стартиране и спиране

**2**:

Вижте [Входящи връзки ShadowTLS](/configuration/inbound/shadowtls#version) и [Изходящи връзки ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Отстранено е изтичане на ресурси при затваряне
* Подобрен е записът в WebSocket
* Подобрено е връщането на данни чрез TProxy
* Подобрена е обработката на 4in6
* Поправени са приставките за Shadowsocks
* Възстановен е липсващият адрес на източника при транспортни връзки
* Поправени са изходящите връзки SOCKS5 към пълни имена на домейни
* Поправено е четенето на адреса на източника от grpc-go

#### 1.0.5

* Възстановен е липсващият адрес на източника при транспортни връзки
* Поправени са изходящите връзки SOCKS5 към пълни имена на домейни
* Поправено е четенето на адреса на източника от grpc-go

#### 1.1-beta7

* Добавена е поддръжка за мултиплексиране на V2Ray и XUDP във входа VMess
* Добавена е поддръжка за XUDP в изхода VMess
* DF е изключен по подразбиране за директния изход
* Отстранени са грешки във версия 1.1-beta6

#### 1.1-beta6

* Добавен е [изход URLTest](/configuration/outbound/urltest/)
* Отстранени са грешки във версия 1.1-beta5

#### 1.1-beta5

* Командата за версията показва и етикетите за компилиране
* Поздравителната страница на Clash пренасочва към външния интерфейс
* Реализацията на ShadowsocksR е преместена в Clash
* gVisor вече е по избор **1**
* Преминаване към miekg/dns
* Преработено е управлението на обвързването на сокети
* Поправено е компилирането с go1.18
* Поправена е опцията store-selected в Clash
* Поправено е затварянето на gRPC връзки
* Поправена е логиката за съпоставяне на правила за портове
* Поправен е типът на проксито в Clash API

*1*:

Етикетът за компилиране `no_gvisor` е заменен с `with_gvisor`.

Стекът по подразбиране за TUN вече е system.

#### 1.0.4

* Поправено е затварянето на gRPC връзки
* Поправена е логиката за съпоставяне на правила за портове
* Поправен е типът на проксито в Clash API

#### 1.1-beta4

* Вградени са [приставките за Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs и v2ray-plugin
* Добавен е [изход ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Добавени са [изход VLESS и XUDP](/configuration/outbound/vless/)
* Пропуска се изчакването на отговор при договаряне на TCP връзка в Hysteria
* Поправен е клиентът SOCKS4
* Поправен е входът Hysteria
* Поправен е едновременният запис

#### 1.0.3

* Поправен е клиентът SOCKS4
* Поправен е входът Hysteria
* Поправен е едновременният запис

#### 1.1-beta3

* Поправено е използването на потребителски TLS клиент в клиента HTTP/2
* Отстранени са грешки във версия 1.1-beta2

#### 1.1-beta2

* Добавена е поддръжка за режим на Clash и запазване на състоянието **1**
* Добавена е поддръжка за TLS ECH и uTLS в опциите за изходящи TLS връзки **2**
* Поправена е заявката SOCKS4
* Поправена е обработката на празен DNS резултат

*1*:

Вече се поддържат превключване на режими чрез Clash API и `store-selected`. Вижте [Експериментални настройки](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) е разширение на TLS, което позволява на клиента да шифрова първата част от съобщението ClientHello. Вижте [TLS#ECH](/configuration/shared/tls/#полета-за-ech-ech-fields).

uTLS е разклонение на „crypto/tls“, което осигурява защита от разпознаване по отпечатъка на ClientHello. Вижте [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Поправена е заявката SOCKS4
* Поправена е обработката на празен DNS резултат

#### 1.1-beta1

* Добавена е поддръжка за работа с VPNService на Android **1**
* Добавена е поддръжка за TUN за изхода WireGuard **2**
* Добавен е системен стек за TUN **3**
* Добавен е филтър за коментари в конфигурацията **4**
* Добавена е опция за приемане на връзки и без заглавна част на протокола PROXY
* Добавена е поддръжка за едностранно затваряне на връзки в smux
* DF се задава по подразбиране за UDP **5**
* Стойността на MTU по подразбиране за TUN е зададена на 9000
* gVisor е обновен до 20220905.0

*1*:

В предишните версии VPN в Android не работеше при включен TUN.

Вече се поддържат TUN през VPN и VPN през TUN. Вижте [Вход TUN](/configuration/inbound/tun#auto_route).

*2*:

В предишните издания изходът WireGuard разчиташе на по-бавния виртуален интерфейс на gVisor.

С автоматичната поддръжка за системен интерфейс той постига същата производителност като wireguard-go.

*3*:

Не зависи от gVisor и в някои случаи е по-бърз.

Съвместимостта му е по-ограничена и може да не е достъпен в някои среди.

*4*:

Вече се поддържат конфигурационни файлове в JSON с коментари.

*5*:

Фрагментирането на UDP пакети вече е забранено по подразбиране.

В shadowsocks-libev, shadowsocks-rust и quic-go сегментирането също е изключено по подразбиране.

Вижте [Полета за свързване](/configuration/shared/dial#udp_fragment) и [Полета за слушане](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Поправено е съпоставянето на адреси 4in6 в ip_cidr
* Поправен е форматът на нивото на запис в журнала в Clash API
* Отстранен е проблем с неизвестен тип прокси в Clash API

#### 1.0

* Поправено е повторното свързване на WireGuard
* Поправен е входът Naive
* Поправено е съобщението за грешка във формата на JSON
* Поправена е обработката на сигнала за прекратяване на VMess
* Отстранена е грешка в поток на Hysteria
* Поправено е затварянето на слушащия сокет при грешка в proxyproto

#### 1.0-rc1

* Поправен е записът на времевите отметки в журнала
* Поправен е записът на нулева стойност
* Поправено е паралелното свързване при директния изход
* Поправен е записът на UDP пакети в Trojan
* Поправено е маршрутизирането на DNS заявки
* Добавена е поддръжка за атрибути в Geosite
* Обновена е документацията за [полетата за свързване](/configuration/shared/dial/)

#### 1.0-beta3

* Добавена е поддръжка за [последователно свързани входове](/configuration/shared/listen#detour)
* Добавено е условието process_path за правилата
* Добавена е поддръжка за пренасочване в macOS
* Добавени са [вход](/configuration/inbound/shadowtls/), [изход](/configuration/outbound/shadowtls/) и [примери](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) за ShadowTLS
* Поправено е търсенето на пакети в Android за потребители, различни от собственика
* Поправена е проверката на типа socksaddr
* Поправено е състоянието на сесията в smux
* Преработена е документацията за входовете и изходите
* Дребни поправки

#### 1.0-beta2

* Добавена е опцията strict_route за [входа TUN](/configuration/inbound/tun#strict_route)
* Добавена е поддръжка за packetaddr в [изхода VMess](/configuration/outbound/vmess/#packet_encoding)
* Добавена е по-бърза алтернативна реализация на gRPC
* Добавен е [образ за Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Поправена е замяната на местоназначението при разпознаване на протокола

#### 1.0-beta1

* Първо издание

##### 2022/08/26

* Поправено е маршрутизирането на IPv6 в Linux
* Поправено е четенето на DNS съобщения

##### 2022/08/25

* При включен TLS VMess използва zero вместо auto
* Добавено е резервно поведение за Trojan според ALPN
* Подобрено е правилото ip_cidr
* Поправен е форматът на bind_address
* Поправена е работата на HTTP проксито с компресирани отговори
* Поправено е маршрутизирането на връзки

##### 2022/08/24

* Поправено е допълването на данните в Naive
* Поправен е пътят за търсене в Unix
* Поправено е затварянето на недуплексни връзки
* Добавена е поддръжка за ACME EAB
* Поправени са преждевременното затваряне в Windows и прихващането на всички грешки
* Първоначален превод на документацията на опростен китайски (zh-CN)

##### 2022/08/23

* Добавена е поддръжка за [транспорта на V2Ray](/configuration/shared/v2ray-transport/) във VMess и Trojan
* Разрешени са нешифровани HTTP заявки във входа Naive (вече може да се използва с nginx)
* Добавена е поддръжка за протокола PROXY
* Освобождава се памет след стартиране
* Обработва се X-Forward-For в HTTP заявки
* Обработва се сигналът SIGHUP

##### 2022/08/22

* Добавена е настройка на стратегията за всеки [DNS сървър](/configuration/dns/server/)
* Добавен е адрес за обвързване в опциите за изходящи връзки

##### 2022/08/21

* Добавен е [изход Tor](/configuration/outbound/tor/)
* Добавен е [изход SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Прави се опит за извличане на IP адрес от полето за пълно име на домейн в socksaddr
* Поправено е четенето на пакети в Android 12
* Поправено е маршрутизирането на някои устройства с Android
* Подобрено е търсенето на процеси в Linux
* Поправен е записът на заявката за удостоверяване с потребителско име и парола в SOCKS5
* Връзките към частни адреси не се обвързват с интерфейс
* Добавено е [резервно поведение за връзките Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Добавени са [вход](/configuration/inbound/hysteria/) и [изход](/configuration/outbound/hysteria/) за Hysteria
* Добавен е [издател на TLS сертификати чрез ACME](/configuration/shared/tls/)
* Конфигурацията може да се чете от стандартния вход (-c stdin)
* gVisor е обновен до 20220815.0

##### 2022/08/18

* Поправено е намирането на процес със стека lwIP
* Отстранен е срив в сървъра Shadowsocks
* Отстранен е срив на TUN в Darwin
* Поправен е записът на журнала във файл

##### 2022/08/17

* Подобрени са асинхронните DNS транспорти

##### 2022/08/16

* Добавено е условието ip_version за правилата за маршрутизиране и DNS
* Добавен е изход [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Добавена е поддръжка за правила по uid, потребител на Android и пакет при маршрутизиране в [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Поправен е едновременният запис в DNS

##### 2022/08/12

* Подобрения в производителността
* Добавена е опцията UoT за изхода [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Добавени са опцията UoT за изхода [Shadowsocks](/configuration/outbound/shadowsocks/) и поддръжка за UoT във всички входове

##### 2022/08/10

* Добавен е пълнофункционален вход [Naive](/configuration/inbound/naive/)
* iKirby поправи опцията за DNS сървър по подразбиране [#9]

##### 2022/08/09

Няма списък с промени за по-ранни версии.

[#9]: https://github.com/SagerNet/sing-box/pull/9
