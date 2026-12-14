---
title: Lista zmian
---

#### 1.15.0-beta.1

* Dodano obsługę klienta i serwera IKEv2 **1**
* Poprawiono zgodność klienta MASQUE z serwerami **2**
* Poprawki i ulepszenia

**1**:

Nowe punkty końcowe [Klient IKEv2](/configuration/endpoint/ikev2-client/) i [Serwer IKEv2](/configuration/endpoint/ikev2-server/) zapewniają obsługę sieci VPN opartych na IKEv2/IPsec. Nowy [serwer DNS IKEv2](/configuration/dns/server/ikev2/) korzysta z ustawień DNS przekazanych przez serwer VPN.

**2**:

[Klient MASQUE](/configuration/endpoint/masque-client/) obsługuje teraz statyczne adresy tunelu i nowe opcje protokołu, dzięki czemu współpracuje z większą liczbą serwerów.

#### 1.15.0-alpha.18

* Dodano obsługę ponownego uwierzytelniania punktu końcowego Tailscale **1**
* Poprawki i ulepszenia

**1**:

Możesz teraz ponownie uwierzytelnić punkt końcowy [Tailscale](/configuration/endpoint/tailscale/) bez wylogowywania się, korzystając z klienta graficznego, panelu sterowania lub polecenia `sing-box api tailscale reauthenticate`.

#### 1.14.9

* W kompilacjach na iOS i tvOS dostępnych w App Store opcja `tun.loopback_address` jest odrzucana
* Poprawki i ulepszenia

#### 1.15.0-alpha.17

* Zaktualizowano tailscale do wersji v1.106.3
* Poprawki i ulepszenia

#### 1.14.8

* Poprawki i ulepszenia

#### 1.15.0-alpha.16

* Poprawki i ulepszenia

#### 1.14.7

* Poprawki i ulepszenia

#### 1.15.0-alpha.15

* Poprawki i ulepszenia

#### 1.14.6

* Poprawki i ulepszenia

#### 1.15.0-alpha.14

* Zakończono obsługę go1.25 **1**
* Usunięto konflikt między pakietem klienta graficznego dla Linuksa a pakietem CLI **2**
* Zaktualizowano quic-go do wersji v0.66.0
* Zaktualizowano tailscale do wersji v1.106.1
* Poprawki i ulepszenia

**1**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.15.0 wymaga Go w wersji co najmniej 1.26.11.

**2**:

Zmieniono nazwę pakietu [klienta graficznego](/clients/desktop/) dla Linuksa (`SFL`) z `sing-box` na `sfl`. Pakiet nie instaluje już pliku `/usr/bin/sing-box`. Obecni użytkownicy SFL muszą jednorazowo usunąć stary pakiet `sing-box` przed zainstalowaniem nowego. Dane demona w `/var/lib/sing-box-daemon` zostaną zachowane.

#### 1.14.5

* Zaktualizowano NaiveProxy do wersji 154.0.8037.49-2
* Usunięto konflikt między pakietem klienta graficznego dla Linuksa a pakietem CLI **1**
* Poprawki i ulepszenia

**1**:

Zmieniono nazwę pakietu [klienta graficznego](/clients/desktop/) dla Linuksa (`SFL`) z `sing-box` na `sfl`. Pakiet nie instaluje już pliku `/usr/bin/sing-box`. Obecni użytkownicy SFL muszą jednorazowo usunąć stary pakiet `sing-box` przed zainstalowaniem nowego. Dane demona w `/var/lib/sing-box-daemon` zostaną zachowane.

#### 1.15.0-alpha.13

* Poprawki i ulepszenia

#### 1.14.4

* Poprawki i ulepszenia

#### 1.15.0-alpha.12

* Poprawki i ulepszenia

#### 1.15.0-alpha.11

* Poprawki i ulepszenia

#### 1.14.3

* Poprawki i ulepszenia

#### 1.15.0-alpha.10

* Poprawki i ulepszenia

#### 1.15.0-alpha.9

* Zaktualizowano NaiveProxy do wersji 154.0.8037.49-2
* Poprawki i ulepszenia

#### 1.15.0-alpha.8

* Dodano elementy reguł `dns_server_address` i `dns_search_domain` **1**
* Poprawki i ulepszenia

**1**:

Umożliwiają dopasowywanie adresów serwerów i domen wyszukiwania, które serwery DNS pobierają z systemu, DHCP lub VPN.

Zob. [Reguła routingu](/configuration/route/rule/#dns_server_address) i [Reguła DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Poprawki i ulepszenia

#### 1.15.0-alpha.7

* Dodano obsługę klienta i serwera MASQUE **1**
* Dodano obsługę HTTP/2, HTTP/3 i UDP w proxy HTTP **2**
* Dodano możliwość przypinania całych certyfikatów TLS **3**
* Poprawki i ulepszenia

**1**:

Nowe punkty końcowe [Klient MASQUE](/configuration/endpoint/masque-client/) i [Serwer MASQUE](/configuration/endpoint/masque-server/) umożliwiają przekazywanie ruchu IP przez HTTP (CONNECT-IP). Obsługują HTTP/1.1, HTTP/2 i HTTP/3, przydzielanie adresów i rozgłaszanie tras. Mogą korzystać z wewnętrznego stosu sieciowego lub systemowego interfejsu TUN.

**2**:

Napisano od nowa implementację proxy HTTP. Połączenia przychodzące i wychodzące HTTP obsługują teraz HTTP/2, HTTP/3 oraz przekazywanie ruchu UDP przez CONNECT-UDP.

Połączenia wychodzące HTTP domyślnie korzystają teraz z HTTP/2 i w razie potrzeby automatycznie przechodzą na HTTP/1.1. Konfiguracje z opcją `path` lub nagłówkiem `Host` nadal korzystają z HTTP/1.1. HTTP/3 można włączyć za pomocą opcji `version`.

Określenie „MASQUE VPN” zwykle odnosi się do CONNECT-IP. Zestawienie CONNECT z CONNECT-UDP to odrębne rozszerzenie funkcji proxy HTTP. IETF określa CONNECT-UDP i CONNECT-IP wspólną nazwą [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Tradycyjna metoda CONNECT służąca do przekazywania ruchu TCP sama w sobie nie jest protokołem MASQUE.

Zob. [Połączenie przychodzące HTTP](/configuration/inbound/http/) i [Połączenie wychodzące HTTP](/configuration/outbound/http/).

**3**:

Nowe opcje TLS `certificate_sha256` i `client_certificate_sha256` pozwalają przypiąć skrót SHA-256 całego certyfikatu. Uzupełniają dotychczasowe opcje przypinania klucza publicznego.

Zob. [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Poprawki i ulepszenia

#### 1.15.0-alpha.5

* Dodano obsługę Tailcat **1**
* Poprawki i ulepszenia

**1**:

[Tailcat](https://github.com/tailscale/tailcat) wykorzystuje płaszczyznę danych Tailscale bez jego płaszczyzny sterowania. Tunele WireGuard typu punkt-punkt są zestawiane za pośrednictwem DERP i obsługują przechodzenie przez NAT.

Zob. [Połączenie przychodzące Tailcat](/configuration/inbound/tailcat/) i [Połączenie wychodzące Tailcat](/configuration/outbound/tailcat/).

Usługa DERP może weryfikować klientów Tailcat za pomocą nowych opcji `verify_client_inbound` i `verify_client_key`. Zob. [Usługa DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Poprawki i ulepszenia

#### 1.14.1

* Poprawki i ulepszenia

#### 1.15.0-alpha.3

* Znacznie zwiększono wydajność TUN dzięki nowemu stosowi TCP/IP **1**
* Poprawki i ulepszenia

**1**:

Od wersji 1.15.0 sing-tun używa własnego stosu TCP/IP, który znacznie przewyższa wszystkie wcześniejsze implementacje pod względem wydajności szczytowej, efektywności energetycznej i zużycia pamięci. Aby z niego korzystać, usuń opcję `stack`.

Opcja `stack` jest przestarzała i zostanie usunięta w sing-box 1.17.0. Zob. [Migracja](/migration/#migracja-stosu-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Wprowadzono pełną obsługę `auto_redirect` na Androidzie **1**
* Dodano opcję `on_demand` dla punktów końcowych **2**
* Dodano buforowanie zapisu do pliku pamięci podręcznej **3**
* Poprawki i ulepszenia

**1**:

Na Androidzie można teraz korzystać z pełnej funkcjonalności `auto_redirect` za pomocą usługi klienta graficznego działającej z uprawnieniami roota lub powłoki roota.

Zob. [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

W razie potrzeby można rozłączyć punkt końcowy.

Zob. [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Klient OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) i [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Zob. [Plik pamięci podręcznej](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Najważniejsze zmiany od wersji 1.13

* Klienty na iOS i tvOS są ponownie dostępne w [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Dodano obsługę klienta i serwera OpenVPN **2**
* Dodano obsługę klienta OpenConnect **3**
* Dodano obsługę protokołu Snell **4**
* Dodano obsługę przekazywania pakietów w warstwie L3 i połączenie wychodzące bridge **5**
* Dodano obsługę sieciowych przestrzeni nazw **6**
* Wprowadzono usługę API sing-box, panel sterowania i zdalne zarządzanie **7**
* Dodano polecenie `api` **8**
* Dodano usługi USB/IP **9**
* Dodano usługę Hysteria Realm i obsługę przechodzenia przez NAT w Hysteria2 **10**
* Dodano naśladowanie odcisku QUIC przeglądarki Chrome, profil BBR, losowe odstępy między zmianami portu i maskowanie gecko w Hysteria2 **11**
* Dodano akcję reguł DNS `evaluate`, pola dopasowania odpowiedzi i równoległą ocenę odpowiedzi DNS **12**
* Opcje `ip_version` i `query_type` działają teraz również przy wewnętrznych zapytaniach DNS **13**
* Uściślono dotychczas niezdefiniowane zasady dopasowywania zestawów reguł **14**
* Dodano optymistyczną pamięć podręczną DNS **15**
* Dodano opcje limitu czasu zapytań DNS **16**
* Dodano serwer DNS typu mDNS i element reguł DNS `preferred_by` **17**
* Dodano elementy reguł `source_mac_address` i `source_hostname` **18**
* Umożliwiono wybór trybu DNS w TUN i domyślnie włączono przechwytywanie zapytań do serwera DNS interfejsu **19**
* Dodano nowe opcje NAT dla UDP **20**
* Dodano obsługę `sniff` podczas dopasowania wstępnego **21**
* Ujednolicono klienta HTTP **22**
* Ujednolicono parametry HTTP/2 i QUIC **23**
* Przebudowano obsługę ACME w ramach systemu dostawców certyfikatów **24**
* Dodano dostawców certyfikatów Cloudflare Origin CA i Tailscale **25**
* Dodano obsługę pozorowania ruchu TLS **26**
* Dodano silniki TLS systemów Windows i Apple oraz silnik HTTP systemów Apple **27**
* Dodano serwer SSH Tailscale i obsługę Taildrop **28**
* Dodano obsługę JSON Schema **29**
* Dodano obsługę wielu tagów i opcji `initial_path` w zestawach reguł **30**
* Dodano element `package_name_regex` do reguł routingu, reguł DNS i reguł bez nagłówka
* Dodano elementy reguł DNS `query_client_subnet` i `query_dnssec` oraz opcję `remove_client_subnet` akcji reguł DNS
* Dodano opcje wyboru szyfru, algorytmu MAC i algorytmu wymiany kluczy dla połączeń wychodzących SSH
* Dodano połączenie przychodzące cloudflared
* Dodano opcje TUN `include_mac_address` i `exclude_mac_address`
* Dodano opcję TLS `handshake_timeout`
* Dodano opcje `listen_port` i `accept_search_domain` dla Tailscale
* Zachowano komentarze podczas formatowania
* Zgodnie z zapowiedzią usunięto [przestarzałe funkcje](/deprecated/)
* Wprowadzono [sing-box for Desktop](/clients/desktop/) dla systemów Windows i Linux **31**
* Udostępniono wersję na urządzenia z systemem iOS po jailbreaku **32**
* W klientach na platformy Apple, Androida i komputery dodano uzupełnianie w edytorze JSON, raport zużycia energii i szyfrowanie eksportowanych raportów oraz ulepszono mechanizm aktualizacji
* Dodano kanały wydań beta, testing i oldstable dla pakietów linuksowych i obrazów Dockera **33**
* Zakończono obsługę go1.24 **34**
* Zaktualizowano quic-go do wersji v0.61.0
* Zaktualizowano gVisor do wersji 20260727.0
* Zaktualizowano Tailscale do wersji v1.102.1
* Zaktualizowano uTLS do wersji v1.8.7
* Zaktualizowano NaiveProxy do wersji v150.0.7871.63-2

**1**:

Klienty na platformy Apple przeniesiono na nowe konto dewelopera Apple. Klienty na iOS i tvOS są ponownie dostępne w App Store pod nazwą sing-box MT. Użytkownicy poprzedniej wersji z App Store (sing-box VT) muszą zainstalować nową aplikację.

Ze względu na ograniczenia uprawnień SFM nie jest już dostępny w App Store dla macOS. Użyj [wersji samodzielnej](/clients/apple/#pobieranie-samodzielna-wersja-dla-macos-download-macos-standalone-version). Nie przejmuje ona profili ani ustawień z poprzedniej aplikacji. Zob. [Migracja](/migration/#migracja-danych-samodzielnego-klienta-macos-migrate-the-macos-standalone-client-data).

**2**:

Nowe punkty końcowe [Klient OpenVPN](/configuration/endpoint/openvpn-client/) i [Serwer OpenVPN](/configuration/endpoint/openvpn-server/) są zgodne ze standardowymi klientami i serwerami OpenVPN. Obsługują tryb klucza statycznego, starsze szyfry i funkcje skrótu, weryfikację certyfikatów zgodną z OpenVPN oraz opcje adresowania tunelu, obliczania MSS, okien ochrony przed powtórzeniami, liczników czasu i renegocjacji TLS. Nowy [serwer DNS OpenVPN](/configuration/dns/server/openvpn/) korzysta z opcji DNS przesyłanych przez serwery OpenVPN. Interaktywne uwierzytelnianie klienta jest dostępne w klientach graficznych sing-box i [panelu sterowania](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Nowy punkt końcowy [Klient OpenConnect](/configuration/endpoint/openconnect/) obsługuje serwery VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure i Juniper Network Connect. Umożliwia logowanie jednokrotne (SSO) w AnyConnect, korzystanie z istniejących sesji uwierzytelniania, uwierzytelnianie tokenem Bearer OIDC, kompresję AnyConnect i sprawdzanie hosta Fortinet za pomocą [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Nowy [serwer DNS OpenConnect](/configuration/dns/server/openconnect/) korzysta z przekazanych serwerów do rozwiązywania nazw w trybie split DNS. Interaktywne uwierzytelnianie jest dostępne w klientach graficznych sing-box i [panelu sterowania](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Twórcy Surge uważają, że zamknięty kod źródłowy i ograniczone rozpowszechnianie protokołu [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) pozwolą ukryć jego użycie, ale w 2026 roku nie jest to już możliwe. Snell nadal ma zalety, których brakuje innym protokołom generującym pozornie losowy ruch. Obsługuje m.in. multipleksowanie z zachowaniem pełnej semantyki TCP i pozwala różnicować charakterystykę ruchu. Aby nie wymyślać koła na nowo, [zaimplementowaliśmy go w Go](https://github.com/SagerNet/sing-snell). Nasza implementacja obsługuje wszystkie funkcje z wyjątkiem proxy QUIC z wersji 5, zachowuje się możliwie zgodnie z oficjalną implementacją i co najmniej dorównuje jej wydajnością.

Zob. [Połączenie przychodzące Snell](/configuration/inbound/snell/) i [Połączenie wychodzące Snell](/configuration/outbound/snell/).

**5**:

Rozszerzono obsługę proxy ICMP wprowadzoną w sing-box 1.13.0. Ruch TCP i UDP z połączeń przychodzących warstwy L3 (TUN, WireGuard i Tailscale) można teraz przekazywać bezpośrednio do punktów końcowych WireGuard i Tailscale w warstwie L3, bez konwersji z L3 do L4.

Nowe połączenie wychodzące [`bridge`](/configuration/outbound/bridge/) to odpowiednik `direct` w warstwie L3. Przekazuje ruch L3 (TCP, UDP i ICMP) z interfejsu TUN lub innych punktów końcowych L3 bezpośrednio przez interfejs sieciowy. Wymaga podwyższonych uprawnień i działa w systemach Linux, macOS i Windows (przez WinDivert), na Androidzie z dostępem do roota oraz w systemie iOS po jailbreaku. Współpracuje też z elementem reguł routingu [`preferred_by`](/configuration/route/rule/#preferred_by).

Zob. [Dopasowanie wstępne](/configuration/shared/pre-match/).

**6**:

Nowa opcja [`network_namespaces`](/configuration/network-namespace/) definiuje linuksowe sieciowe przestrzenie nazw dla połączeń przychodzących i wychodzących. Do przestrzeni tych można się odwoływać za pomocą tagu w nowym polu [`netns`](/configuration/inbound/tun/#netns) interfejsu tun oraz w istniejących polach `netns` w sekcjach [Pola nasłuchiwania](/configuration/shared/listen/#netns) i [Pola wybierania](/configuration/shared/dial/#netns).

Typ [`unshare`](/configuration/network-namespace/unshare/) tworzy przestrzeń nazw przy uruchomieniu bez uprawnień roota. Dzięki temu sing-box działający bez tych uprawnień może udostępnić interfejs tun (wraz z `auto_route` i `auto_redirect`) w przestrzeni nazw, do której można wejść za pomocą `nsenter`.

**7**:

Nowa [usługa API sing-box](/configuration/service/api/) to serwer gRPC do monitorowania działającej instancji sing-box i sterowania nią. Udostępnia ten sam interfejs, z którego lokalnie korzystają klienty graficzne. Pozwala sprawdzać stan usługi i dzienniki, zarządzać grupami połączeń wychodzących (wybór i testy adresów URL) i trybem Clash, śledzić połączenia oraz korzystać z narzędzi do testowania jakości sieci, testów STUN i operacji Tailscale. Dzięki opcji [`dashboard`](/configuration/service/api/#dashboard) usługa może też pobierać, aktualizować i udostępniać [sing-box-dashboard](/configuration/service/api/#dashboard) bezpośrednio na swoim porcie nasłuchiwania.

Klienty graficzne mogą sterować zdalnymi instancjami sing-box z uruchomioną usługą API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) to nowy klient internetowy tej usługi, oferujący niemal takie same możliwości jak klienty graficzne. Publiczna instancja jest dostępna pod adresem <http://sing-box-dashboard.sagernet.org> (krótszy adres to dash.sing-box.app).

**8**:

Nowe polecenie `sing-box api` to klient [usługi API](/configuration/service/api/) działający w wierszu poleceń. Udostępnia te same operacje co klienty graficzne i panel sterowania.

**9**:

Nowe usługi [Serwer USB/IP](/configuration/service/usbip-server/) i [Klient USB/IP](/configuration/service/usbip-client/) eksportują i importują urządzenia USB za pośrednictwem protokołu [USB/IP](https://usbip.sourceforge.net/). Opierają się na bibliotece [sing-usbip](https://github.com/SagerNet/sing-usbip), która dodaje obsługę podłączania urządzeń podczas pracy i zachowuje zgodność ze standardowym USB/IP. Eksport lokalnych urządzeń wybranych w konfiguracji (`provider: default`) odbywa się z wiersza poleceń w systemach Linux, Windows i macOS i wymaga podwyższonych uprawnień. W systemie macOS potrzebna jest także kompilacja z CGO i wyłączenie ochrony integralności systemu (SIP). Przy ustawieniu `provider: dynamic` klienty graficzne lub [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) udostępniają urządzenia w trakcie pracy za pośrednictwem usługi API.

**10**:

Nowa [usługa Hysteria Realm](/configuration/service/hysteria-realm/) pośredniczy w nawiązywaniu połączeń Hysteria2 przez NAT. Serwery Hysteria2 za NAT-em rejestrują się w usłudze za pomocą nowego pola [`realm`](/configuration/inbound/hysteria2/#realm) połączenia przychodzącego, a klienty łączą się z nimi za jej pośrednictwem dzięki nowemu polu [`realm`](/configuration/outbound/hysteria2/#realm) połączenia wychodzącego. Opcja [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ogranicza połączenia z usługą do jednej wersji IP, a [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) utrzymuje mapowanie portu UDP na lokalnej bramie za pomocą UPnP lub NAT-PMP.

**11**:

Połączenia klienckie Hysteria2 domyślnie naśladują teraz sposób uzgadniania połączenia QUIC przez Chrome, co utrudnia rozpoznanie ruchu po odcisku uzgadniania. Chrome nie deklaruje obsługi Ed25519, dlatego uzgadnianie z serwerami korzystającymi z certyfikatów Ed25519 zakończy się niepowodzeniem. Zob. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Dodano też opcje [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) i [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) oraz nowy typ maskowania ruchu QUIC `gecko`, dostępny obok `salamander`. Można w nim skonfigurować [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) i [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Pola dopasowania odpowiedzi ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) i [`response_extra`](/configuration/dns/rule/#response_extra)) służą do sprawdzania ocenianej odpowiedzi DNS. Włącza je nowe pole [`match_response`](/configuration/dns/rule/#match_response), a wartości dostarcza poprzedzająca akcja reguły DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Ocenioną odpowiedź można też zwrócić bezpośrednio za pomocą akcji [`respond`](/configuration/dns/rule_action/#respond).

Akcja `evaluate` może przypisać każdej odpowiedzi `tag`, dzięki czemu można zachować kilka ocenionych odpowiedzi i wybierać je za pomocą reguł `match_response` z tagami. Nowe pole [`race`](/configuration/dns/rule_action/#race) pozwala równolegle sprawdzać reguły zależne od odpowiedzi. Obowiązuje pierwsza pasująca reguła, a pozostałe zapytania są anulowane. Opcja `speculative` pozwala rozpocząć zapytania `evaluate` i `route` jeszcze przed rozstrzygnięciem rywalizacji reguł.

Za przestarzałe uznano starsze pola filtrowania adresów w regułach DNS (`ip_cidr` i `ip_is_private` bez `match_response`), starszą opcję `strategy` akcji reguł DNS oraz starszy element reguł DNS `rule_set_ip_cidr_accept_empty`. Wszystkie trzy zostaną usunięte w sing-box 1.16.0. Zob. [Migracja](/migration/#migracja-pól-filtra-adresów-do-dopasowania-odpowiedzi-migrate-address-filter-fields-to-response-matching).

**13**:

Pola `ip_version` i `query_type` w regułach DNS oraz pole `query_type` w powiązanych zestawach reguł działają teraz przy każdym sprawdzaniu reguł DNS. Dotyczy to też wewnętrznego rozwiązywania nazw domen bez wskazania konkretnego serwera DNS (np. akcji reguły routingu `resolve` bez ustawionego pola `server`). Nie można już łączyć tych pól w jednej konfiguracji DNS ze starszymi polami DNS uznanymi za przestarzałe w punkcie **12**. Taka konfiguracja jest odrzucana przy uruchamianiu. Zob. [Migracja](/migration/#zmiany-zachowania-ip_version-i-query_type-w-regułach-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Dopasowywanie zestawów reguł opisywaliśmy zawsze jako dopasowywanie po scaleniu, w którym pola reguł z zestawu traktuje się jako część reguły odwołującej się do tego zestawu. Opis ten jest jednak intuicyjny tylko wtedy, gdy zestaw zawiera jedną regułę `default` bez `invert`. Dopasowywanie po scaleniu ograniczono właśnie do tego przypadku. Każdy inny wskazany zestaw reguł jest traktowany jako `other field` i pasuje, gdy dowolna z jego reguł pasuje samodzielnie. W zmienionych przypadkach dotychczasowe zachowanie było w praktyce niezdefiniowane, nieintuicyjne i trudne do zrozumienia. Dlatego nie uważamy tej zmiany za naruszającą zgodność, z wyjątkiem konfiguracji, które działały, choć ich autorzy nie wiedzieli dlaczego.

**15**:

Optymistyczna pamięć podręczna DNS natychmiast zwraca zapisaną odpowiedź, której ważność wygasła, i odświeża ją w tle. Skraca to czas oczekiwania na najwolniejsze z powtarzanych zapytań. Funkcję włącza się opcją [`optimistic`](/configuration/dns/#optimistic) w ustawieniach DNS, a nowa opcja [`store_dns`](/configuration/experimental/cache-file/#store_dns) pliku pamięci podręcznej pozwala zachować dane między uruchomieniami. W akcjach reguł DNS i akcji reguły routingu `resolve` dostępne jest też pole [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) dla pojedynczych zapytań.

Opcja DNS `independent_cache` i opcja pliku pamięci podręcznej `store_rdrc` (zastąpiona przez `store_dns`) są teraz przestarzałe. Obie zostaną usunięte w sing-box 1.16.0. Zob. [Migracja](/migration/#migracja-niezależnej-pamięci-podręcznej-dns-migrate-independent-dns-cache).

**16**:

Dodano opcję [`dns.timeout`](/configuration/dns/#timeout), którą można nadpisać dla pojedynczego zapytania za pomocą [akcji reguły DNS](/configuration/dns/rule_action/#timeout) i [akcji reguły routingu `resolve`](/configuration/route/rule_action/#timeout), oraz pole `timeout` w [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Nowy [serwer DNS typu mDNS](/configuration/dns/server/mdns/) wysyła zapytania w sieci lokalnej za pomocą transmisji grupowej. Domyślny [lokalny serwer DNS](/configuration/dns/server/local/) obsługuje też nazwy `*.local.` i strefy odwrotne lokalnych adresów łącza IPv4/IPv6. Nowa opcja [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) umożliwia odpowiadanie na zapytania o jednoetykietowe nazwy hostów na podstawie danych z [mechanizmu rozpoznawania sąsiadów](/configuration/shared/neighbor/).

Nowy element reguł DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) dopasowuje domeny, które wskazane serwery DNS uznają za preferowane. Obsługiwane typy serwerów to `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` i `resolved`.

**18**:

Dodano elementy reguł dopasowujące urządzenia w sieci LAN według adresu MAC i nazwy hosta za pomocą [rozpoznawania sąsiadów](/configuration/shared/neighbor/). Funkcja działa w systemach Linux i macOS oraz w klientach graficznych na Androida i macOS.

Zob. [Reguła routingu](/configuration/route/rule/#source_mac_address) i [Reguła DNS](/configuration/dns/rule/#source_mac_address).

**19**:

Dodano pola [`dns_mode`](/configuration/inbound/tun/#dns_mode) i [`dns_address`](/configuration/inbound/tun/#dns_address) w połączeniu przychodzącym TUN. Domyślny tryb `hijack` konfiguruje teraz DNS interfejsu za pomocą natywnych mechanizmów systemu (`systemd-resolved` w Linuksie, DNS dla poszczególnych interfejsów w systemach Windows i Apple) i włącza przechwytywanie DNS na poziomie systemu (reguła `iproute2` w Linuksie, DNAT w nftables przy włączonej opcji `auto_redirect`, filtry WFP w systemie Windows przy włączonej opcji `strict_route`).

**20**:

Nowe [pola UDP NAT](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) i [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) pozwalają skonfigurować sposób mapowania i filtrowania ruchu przez NAT oraz maksymalną liczbę sesji UDP NAT dla połączeń przychodzących TUN i TProxy oraz punktu końcowego WireGuard.

**21**:

Akcja `sniff` działa teraz podczas dopasowania wstępnego połączeń UDP.

Zob. [Dopasowanie wstępne](/configuration/shared/pre-match/#sniff).

**22**:

Nowa opcja najwyższego poziomu [`http_clients`](/configuration/shared/http-client/) pozwala definiować klienty HTTP wielokrotnego użytku (silnik, wersja, mechanizm nawiązywania połączeń, TLS, parametry HTTP/2 i QUIC). Komponenty wysyłające żądania HTTP, czyli zdalne zestawy reguł, dostawcy certyfikatów ACME i Cloudflare Origin CA oraz `verify_client_url` w DERP, przyjmują teraz obiekt klienta HTTP zdefiniowany bezpośrednio lub tag wpisu z `http_clients`. Zastępują one pola wybierania i TLS definiowane wcześniej osobno w każdym komponencie.

Opcja [`route.default_http_client`](/configuration/route/#default_http_client) wybiera domyślnego klienta dla zdalnych zestawów reguł. Dotychczasowy mechanizm awaryjny, który używa domyślnego połączenia wychodzącego, gdy `http_clients` jest całkowicie puste, jest przestarzały. Zostanie usunięty w sing-box 1.16.0 wraz ze starszą opcją `download_detour` zdalnych zestawów reguł.

**23**:

Połączenia wychodzące oparte na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) i klienty HTTP korzystające z HTTP/2 lub HTTP/3 mają teraz wspólne parametry [HTTP/2](/configuration/shared/http2/) i [QUIC](/configuration/shared/quic/).

Pola dostrajania Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` i `disable_mtu_discovery` są teraz przestarzałe. Zostaną usunięte w sing-box 1.16.0.

**24**:

Opcje ACME definiowane bezpośrednio w TLS są przestarzałe. Zastąpił je system [dostawców certyfikatów](/configuration/shared/certificate-provider/), do którego można się odwołać za pomocą nowego pola TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Dostawca [ACME](/configuration/shared/certificate-provider/acme/) zyskał opcje `account_key`, `key_type`, `profile` (w tym certyfikaty dla adresów IP) i `http_client`, a dostawcy [wyzwania DNS-01](/configuration/shared/dns01_challenge/) opcje `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` i `override_domain`. Zob. [Migracja](/migration/#migracja-wbudowanego-acme-do-dostawcy-certyfikatów-migrate-inline-acme-to-certificate-provider).

**25**:

Zob. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) i [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Dodano pola [`spoof`](/configuration/shared/tls/#spoof) i [`spoof_method`](/configuration/shared/tls/#spoof_method) w ustawieniach TLS połączeń wychodzących oraz pola [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) i [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) w akcjach reguł routingu. Po włączeniu tej funkcji przed właściwym uzgadnianiem wysyłany jest spreparowany komunikat ClientHello z dozwoloną wartością SNI, aby zmylić urządzenia pośredniczące filtrujące SNI. W systemach Linux i macOS wymagane są uprawnienia `CAP_NET_RAW` i `CAP_NET_ADMIN` lub uprawnienia roota, a w systemie Windows uprawnienia administratora (brak obsługi ARM64).

**27**:

W systemie Windows w kompilacji 17763 lub nowszej nowa wartość `windows` pola [`engine`](/configuration/shared/tls/#engine) w ustawieniach TLS połączeń wychodzących przekazuje uzgadnianie TLS do Schannel przez SSPI.

Nowa wartość `apple` pola `engine` w ustawieniach TLS połączeń wychodzących przekazuje uzgadnianie TLS do `Network.framework`, a nowa wartość `apple` [pola `engine` klienta HTTP](/configuration/shared/http-client/#engine) kieruje żądania HTTP przez `NSURLSession`.

**28**:

Nowe pole [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) uruchamia serwer SSH Tailscale na porcie 22 w sieci tailnet. Dostępem steruje lista ACL dla SSH w konsoli administracyjnej Tailscale.

Punkty końcowe [Tailscale](/configuration/endpoint/tailscale/) obsługują teraz również [Taildrop](https://tailscale.com/kb/1106/taildrop). Odebrane pliki są zapisywane w katalogu wskazanym przez [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Można je wysyłać i nimi zarządzać za pomocą klientów graficznych, panelu sterowania lub polecenia `sing-box api`.

**29**:

sing-box udostępnia teraz [schemat JSON](/configuration/schema/) swojej konfiguracji, co umożliwia uzupełnianie i sprawdzanie poprawności w zgodnych edytorach. Schemat opublikowany wraz z dokumentacją można wybrać za pomocą nowego pola najwyższego poziomu `$schema`. Nowe polecenie `sing-box schema` generuje schemat zgodny z bieżącym plikiem wykonywalnym i jego tagami kompilacji.

**30**:

Pole [`tag`](/configuration/rule-set/#tag) zestawu reguł przyjmuje teraz listę tagów. Pozwala to jednocześnie zdefiniować wiele zestawów reguł o wspólnych pozostałych opcjach. Każdy tag zastępuje symbol zastępczy `{tag}` w `path` lub `url`. Nowa opcja [`initial_path`](/configuration/rule-set/#initial_path) dostarcza początkową zawartość zdalnych zestawów reguł.

**31**:

Nowy klient [sing-box for Desktop](/clients/desktop/) oferuje takie same możliwości jak pozostałe standardowe klienty graficzne sing-box. Jest dostępny dla systemu Windows 10 i nowszych (x64 / x86 / arm64) oraz Linuksa (x64 / arm64 / armv7l). Można go pobrać z [sekcji wydań na GitHubie](https://github.com/SagerNet/sing-box/releases).

**32**:

Nowa kompilacja klienta [sing-box for Apple](/clients/apple/) na urządzenia z systemem iOS po jailbreaku jest dostępna w [sekcji wydań na GitHubie](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) w postaci pakietu `.deb` dla systemu iOS 15.0 lub nowszego z jailbreakiem typu rootless. W odróżnieniu od wersji z App Store i TestFlight pozwala uruchomić na urządzeniu [serwer SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) oraz obsługuje [dopasowywanie procesów](/configuration/route/rule/#process_name) w regułach routingu i DNS.

**33**:

Pakiety linuksowe i obrazy Dockera są teraz publikowane w czterech kanałach. Są to `sing-box` / `latest` (wydanie stabilne), `sing-box-beta` / `latest-beta` (wydanie przedpremierowe z gałęzi stabilnej), `sing-box-testing` / `latest-testing` (gałąź testowa) i `sing-box-oldstable` / `latest-oldstable` (poprzednia gałąź stabilna).

**34**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.14.0 wymaga Go w wersji co najmniej 1.25.

#### 1.14.0-rc.5

* Poprawki i ulepszenia

#### 1.13.21

* Poprawki i ulepszenia

#### 1.14.0-rc.4

* Poprawki i ulepszenia

#### 1.13.20

* Poprawki i ulepszenia

#### 1.14.0-rc.2

* Przeniesiono aplikacje klienckie na platformy Apple na nowe konto dewelopera Apple **1**
* Poprawki i ulepszenia

**1**:

Samodzielny klient dla macOS nie przejmuje dotychczasowych profili ani ustawień. Zob. [Migracja](/migration/#migracja-danych-samodzielnego-klienta-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Poprawki i ulepszenia

#### 1.13.19

* Poprawki i ulepszenia

#### 1.14.0-beta.16

* Poprawki i ulepszenia

#### 1.14.0-beta.15

* Dodano polecenie `api` **1**
* Dodano obsługę Taildrop **2**
* Dodano opcję `listen_port` w punkcie końcowym Tailscale
* Poprawki i ulepszenia

**1**:

Nowe polecenie `sing-box api` to klient [usługi API](/configuration/service/api/) działający w wierszu poleceń. Udostępnia te same operacje co klienty graficzne i panel sterowania.

**2**:

Punkty końcowe [Tailscale](/configuration/endpoint/tailscale/) obsługują teraz [Taildrop](https://tailscale.com/kb/1106/taildrop), funkcję udostępniania plików w Tailscale. Odebrane pliki są zapisywane w katalogu wskazanym przez nową opcję [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (domyślnie `Taildrop`). Pliki można wysyłać i nimi zarządzać za pomocą klientów graficznych, panelu sterowania lub nowego polecenia `sing-box api`.

#### 1.14.0-beta.14

* Poprawki i ulepszenia

#### 1.13.18

* Zaktualizowano naiveproxy do wersji v150.0.7871.63-1
* Poprawki i ulepszenia

#### 1.14.0-beta.10

* Poprawki i ulepszenia

#### 1.14.0-beta.7

* Dodano naśladowanie odcisku QUIC przeglądarki Chrome w Hysteria2 **1**
* Zaktualizowano quic-go do wersji v0.61.0
* Zaktualizowano tailscale do wersji v1.102.1
* Zaktualizowano gvisor do wersji 20260727.0
* Poprawki i ulepszenia

**1**:

Połączenia klienckie Hysteria2 domyślnie naśladują teraz sposób uzgadniania połączenia QUIC przez Chrome, co utrudnia rozpoznanie ruchu po odcisku uzgadniania. Chrome nie deklaruje obsługi Ed25519, dlatego uzgadnianie z serwerami korzystającymi z certyfikatów Ed25519 zakończy się niepowodzeniem. Zob. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Domyślnie usuwane są metadane klienta z żądań AnyTLS **1**
* Zaktualizowano naiveproxy do wersji v150.0.7871.63-1
* Poprawki i ulepszenia

**1**:

Wykryliśmy, że klient AnyTLS przesyła metadane, **z których nie korzysta serwer o otwartym kodzie źródłowym**. Otrzymaliśmy też zgłoszenia, że dostawcy wykorzystują je do profilowania i dyskryminowania użytkowników. Domyślnie pozostawiamy teraz te dane puste i umożliwiamy ich dostosowanie. Zob. [Metadane klienta AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Domyślnie usuwane są metadane klienta z żądań AnyTLS **1**
* Poprawki i ulepszenia

**1**:

Wykryliśmy, że klient AnyTLS przesyła metadane, **z których nie korzysta serwer o otwartym kodzie źródłowym**. Otrzymaliśmy też zgłoszenia, że dostawcy wykorzystują je do profilowania i dyskryminowania użytkowników. Domyślnie pozostawiamy teraz te dane puste i umożliwiamy ich dostosowanie. Zob. [Metadane klienta AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Poprawki i ulepszenia

#### 1.13.15

* Poprawki i ulepszenia

#### 1.14.0-beta.2

* Dodano obsługę [JSON Schema](/configuration/schema/) **1**
* Poprawki i ulepszenia

**1**:

sing-box udostępnia teraz schemat JSON swojej konfiguracji, co umożliwia uzupełnianie i sprawdzanie poprawności w zgodnych edytorach. Schemat opublikowany wraz z dokumentacją można wybrać za pomocą nowego pola najwyższego poziomu `$schema`. Nowe polecenie `sing-box schema` generuje schemat zgodny z bieżącym plikiem wykonywalnym i jego tagami kompilacji.

Ulepszyliśmy też edytor JSON w klientach graficznych dla systemów macOS, Android, Windows i Linux oraz dodaliśmy uzupełnianie na podstawie schematu.

#### 1.14.0-beta.1

* Uściślono dotychczas niezdefiniowane zasady dopasowywania zestawów reguł **1**
* Dodano obsługę równoległej oceny odpowiedzi DNS **2**
* Poprawki i ulepszenia

**1**:

Dopasowywanie zestawów reguł opisywaliśmy zawsze jako dopasowywanie po scaleniu, w którym pola reguł z zestawu traktuje się jako część reguły odwołującej się do tego zestawu. Opis ten jest jednak intuicyjny tylko wtedy, gdy zestaw zawiera jedną regułę `default` bez `invert`. Dopasowywanie po scaleniu ograniczono właśnie do tego przypadku. Każdy inny wskazany zestaw reguł jest traktowany jako `other field` i pasuje, gdy dowolna z jego reguł pasuje samodzielnie. W zmienionych przypadkach dotychczasowe zachowanie było w praktyce niezdefiniowane, nieintuicyjne i trudne do zrozumienia. Dlatego nie uważamy tej zmiany za naruszającą zgodność, z wyjątkiem konfiguracji, które działały, choć ich autorzy nie wiedzieli dlaczego.

**2**:

Akcja [`evaluate`](/configuration/dns/rule_action/#evaluate) może teraz przypisać każdej odpowiedzi `tag`, dzięki czemu można zachować kilka ocenionych odpowiedzi i wybierać je za pomocą reguł [`match_response`](/configuration/dns/rule/#match_response) z tagami. Nowe pole [`race`](/configuration/dns/rule_action/#race) pozwala równolegle sprawdzać reguły zależne od odpowiedzi. Obowiązuje pierwsza pasująca reguła, a pozostałe zapytania są anulowane. Nowa opcja `speculative` pozwala rozpocząć zapytania `evaluate` i `route` jeszcze przed rozstrzygnięciem rywalizacji reguł. Skraca to czas oczekiwania kosztem wysyłania zapytań, których wyniki mogą nie zostać wykorzystane.

#### 1.14.0-alpha.50

* Poprawiono zgodność z innymi implementacjami OpenVPN **1**
* Poprawiono zgodność klienta OpenConnect z serwerami **2**
* Dodano obsługę sprawdzania hosta Fortinet **3**
* Poprawki i ulepszenia

**1**:

Klient i serwer OpenVPN współpracują teraz z większą liczbą istniejących instalacji dzięki obsłudze trybu klucza statycznego, dodatkowych starszych szyfrów i funkcji skrótu oraz zgodnej z OpenVPN weryfikacji przeznaczenia certyfikatu, użycia i rozszerzonego użycia klucza oraz profilu certyfikatu. Obsługują też więcej opcji OpenVPN dotyczących adresowania tunelu, obliczania MSS, okien ochrony przed powtórzeniami, liczników czasu i renegocjacji TLS. Nowy [serwer DNS OpenVPN](/configuration/dns/server/openvpn/) może korzystać zarówno z nowych, jak i starszych opcji DNS przesyłanych przez serwery OpenVPN. Serwer sing-box potrafi przesyłać je w obu formatach.

**2**:

Klient OpenConnect obsługuje teraz istniejące sesje uwierzytelniania, uwierzytelnianie tokenem Bearer OIDC, dodatkowe pola identyfikujące platformę i urządzenia mobilne AnyConnect oraz kompresję AnyConnect. Umożliwia też konfigurację MTU, czasów DPD i ponownego łączenia, podtrzymywania połączeń TCP, zaufania TLS i przypinania certyfikatów. Nowy [serwer DNS OpenConnect](/configuration/dns/server/openconnect/) może korzystać z przekazanych serwerów DNS w trybie split DNS, a po włączeniu odpowiedniej opcji również z przekazanych serwerów ogólnego przeznaczenia.

**3**:

Punkt końcowy [Klient OpenConnect](/configuration/endpoint/openconnect/) może teraz przesyłać wyniki sprawdzania hosta Fortinet za pomocą nowej opcji [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Dodano obsługę SSO w AnyConnect **1**
* Dodano obsługę Linuksa w [aplikacji klienckiej na komputery](/clients/desktop/) **2**
* Poprawki i ulepszenia

**1**:

Punkt końcowy [Klient OpenConnect](/configuration/endpoint/openconnect/) obsługuje teraz logowanie jednokrotne (SSO) na serwerach Cisco AnyConnect za pośrednictwem klientów graficznych sing-box.

**2**:

Klient [sing-box for Desktop](/clients/desktop/) dla Linuksa (x64 / arm64 / armv7l) jest już dostępny w [sekcji wydań na GitHubie](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Dodano obsługę klienta i serwera OpenVPN **1**
* Dodano obsługę klienta OpenConnect **2**
* Poprawki i ulepszenia

**1**:

Nowe punkty końcowe [Klient OpenVPN](/configuration/endpoint/openvpn-client/) i [Serwer OpenVPN](/configuration/endpoint/openvpn-server/) są zgodne ze standardowymi klientami i serwerami OpenVPN. Interaktywne uwierzytelnianie klienta jest dostępne w klientach graficznych sing-box i [panelu sterowania](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Nowy punkt końcowy [Klient OpenConnect](/configuration/endpoint/openconnect/) obsługuje serwery VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure i Juniper Network Connect. Interaktywne uwierzytelnianie jest dostępne w klientach graficznych sing-box i [panelu sterowania](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Dodano obsługę wielu tagów w zestawach reguł **1**
* Dodano nowe opcje NAT dla UDP **2**
* Poprawki i ulepszenia

**1**:

Pole [`tag`](/configuration/rule-set/#tag) zestawu reguł przyjmuje teraz listę tagów. Pozwala to jednocześnie zdefiniować wiele zestawów reguł o wspólnych pozostałych opcjach. Każdy tag zastępuje symbol zastępczy `{tag}` w `path` lub `url`.

**2**:

Nowe [pola UDP NAT](/configuration/shared/udp-nat/) [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) i [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) pozwalają skonfigurować sposób mapowania i filtrowania ruchu przez NAT oraz maksymalną liczbę sesji UDP NAT dla połączeń przychodzących TUN i TProxy oraz punktu końcowego WireGuard.

#### 1.14.0-alpha.45

* Ulepszono aplikację kliencką dla systemu Windows **1**
* Poprawki i ulepszenia

**1**:

[Klient dla systemu Windows](/clients/desktop/) ma teraz mechanizm aktualizacji i obsługuje udostępnianie profili sing-box oraz plików JSON za pomocą systemowej funkcji udostępniania. Naprawiono też terminal SSH Tailscale. [Serwer SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) w kliencie graficznym może teraz otwierać sesje dowolnego użytkownika lokalnego. W kliencie wiersza poleceń nadal jest to możliwe tylko dla użytkownika, który uruchomił sing-box. Domyślnie odrzucane są teraz konfiguracje korzystające z uprawnień niezwiązanych z siecią. Aby na nie zezwolić, można włączyć tryb niezabezpieczony.

#### 1.14.0-alpha.44

* Wprowadzono [nową aplikację kliencką dla systemu Windows](/clients/desktop/) **1**
* Poprawki i ulepszenia

**1**:

Nowy [klient dla systemu Windows](/clients/desktop/) oferuje takie same możliwości jak pozostałe standardowe klienty graficzne sing-box. Jest dostępny dla systemu Windows 10 i nowszych (x64 / x86 / arm64). Instalator można pobrać z [sekcji wydań na GitHubie](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Dodano obsługę sieciowych przestrzeni nazw **1**
* Poprawki i ulepszenia

**1**:

Nowa opcja [`network_namespaces`](/configuration/network-namespace/) definiuje linuksowe sieciowe przestrzenie nazw dla połączeń przychodzących i wychodzących. Do przestrzeni tych można się odwoływać za pomocą tagu w nowym polu [`netns`](/configuration/inbound/tun/#netns) interfejsu tun oraz w istniejących polach `netns` w sekcjach [Pola nasłuchiwania](/configuration/shared/listen/#netns) i [Pola wybierania](/configuration/shared/dial/#netns).

Typ [`unshare`](/configuration/network-namespace/unshare/) tworzy przestrzeń nazw przy uruchomieniu bez uprawnień roota. Dzięki temu sing-box działający bez tych uprawnień może udostępnić interfejs tun (wraz z `auto_route` i `auto_redirect`) w przestrzeni nazw, do której można wejść za pomocą `nsenter`.

#### 1.14.0-alpha.42

* Poprawki i ulepszenia

#### 1.14.0-alpha.41

* Dodano obsługę bridge w systemie Windows **1**
* Dodano obsługę `preferred_by` w połączeniu wychodzącym bridge **2**
* Dodano możliwość ograniczenia wersji IP w Hysteria2 Realm **3**
* Dodano mapowanie portów w Hysteria2 Realm **4**
* Poprawki i ulepszenia

**1**:

Połączenie wychodzące [`bridge`](/configuration/outbound/bridge/) działa teraz w systemie Windows. Korzysta z WinDivert i wymaga uprawnień administratora.

**2**:

Połączenie wychodzące [`bridge`](/configuration/outbound/bridge/) współpracuje teraz z elementem reguł routingu [`preferred_by`](/configuration/route/rule/#preferred_by). Zalecamy użycie `preferred_by` jako warunku w regule `route`, ponieważ działa tylko podczas [dopasowania wstępnego](/configuration/shared/pre-match/) i wyklucza adresy lokalne, do których nie można skierować ruchu.

**3**:

Nowe pole [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) połączeń przychodzących i wychodzących ogranicza połączenia Realm (STUN, przebijanie NAT i wynikową ścieżkę QUIC) do jednej wersji IP.

**4**:

Nowe pole [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) połączeń przychodzących i wychodzących utrzymuje mapowanie portu UDP na lokalnej bramie za pomocą UPnP lub NAT-PMP. Zwiększa to niezawodność przebijania NAT za bramami obsługującymi tę funkcję.

#### 1.14.0-alpha.40

* Dodano połączenie wychodzące bridge **1**
* Poprawki i ulepszenia

**1**:

Nowe połączenie wychodzące `bridge` to odpowiednik `direct` w warstwie L3. Przekazuje ruch L3 (TCP, UDP i ICMP) z interfejsu TUN lub innych punktów końcowych L3 bezpośrednio przez interfejs sieciowy, bez konwersji z L3 do L4. Wymaga podwyższonych uprawnień i działa w systemach Linux i macOS, na Androidzie z dostępem do roota oraz w systemie iOS po jailbreaku.

Zob. [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Dodano obsługę przekazywania pakietów w warstwie L3 **1**
* Poprawki i ulepszenia

**1**:

Rozszerzono obsługę proxy ICMP wprowadzoną w sing-box 1.13.0. Ruch TCP i UDP z połączeń przychodzących warstwy L3 (TUN, WireGuard i Tailscale) można teraz przekazywać bezpośrednio do punktów końcowych WireGuard i Tailscale w warstwie L3, bez konwersji z L3 do L4.

Zob. [Dopasowanie wstępne](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Dodano obsługę protokołu Snell **1**
* Poprawki i ulepszenia

**1**:

Twórcy Surge uważają, że zamknięty kod źródłowy i ograniczone rozpowszechnianie protokołu [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) pozwolą ukryć jego użycie, ale w 2026 roku nie jest to już możliwe. Snell nadal ma zalety, których brakuje innym protokołom generującym pozornie losowy ruch. Obsługuje m.in. multipleksowanie z zachowaniem pełnej semantyki TCP i pozwala różnicować charakterystykę ruchu. Aby nie wymyślać koła na nowo, [zaimplementowaliśmy go w Go](https://github.com/SagerNet/sing-snell). Nasza implementacja obsługuje wszystkie funkcje z wyjątkiem proxy QUIC z wersji 5, zachowuje się możliwie zgodnie z oficjalną implementacją i co najmniej dorównuje jej wydajnością.

Zob. [Połączenie przychodzące Snell](/configuration/inbound/snell/) i [Połączenie wychodzące Snell](/configuration/outbound/snell/).

#### 1.13.14

* Poprawki i ulepszenia

#### 1.14.0-alpha.33

* Udostępniono wersję na urządzenia z systemem iOS po jailbreaku **1**
* Poprawki i ulepszenia

**1**:

Nowa kompilacja klienta [sing-box for Apple](/clients/apple/) na urządzenia z systemem iOS po jailbreaku jest dostępna w [sekcji wydań na GitHubie](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) w postaci pakietu `.deb` dla systemu iOS 15.0 lub nowszego z jailbreakiem typu rootless. W odróżnieniu od wersji z App Store i TestFlight pozwala uruchomić na urządzeniu [serwer SSH Tailscale](/configuration/endpoint/tailscale/#ssh_server) oraz obsługuje [dopasowywanie procesów](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` itd.) w regułach routingu i DNS.

#### 1.14.0-alpha.32

* Dodano obsługę panelu sterowania w usłudze API **1**
* Dodano usługę USB/IP **2**
* Poprawki i ulepszenia

**1**:

[Usługa API sing-box](/configuration/service/api/) może teraz pobierać, aktualizować i udostępniać [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) bezpośrednio na swoim porcie nasłuchiwania. Służy do tego nowa opcja [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Nowe usługi [Serwer USB/IP](/configuration/service/usbip-server/) i [Klient USB/IP](/configuration/service/usbip-client/) eksportują i importują urządzenia USB za pośrednictwem protokołu [USB/IP](https://usbip.sourceforge.net/). Opierają się na bibliotece [sing-usbip](https://github.com/SagerNet/sing-usbip), która dodaje obsługę podłączania urządzeń podczas pracy i zachowuje zgodność ze standardowym USB/IP. Eksport lokalnych urządzeń wybranych w konfiguracji (`provider: default`) odbywa się z wiersza poleceń w systemach Linux, Windows i macOS i wymaga podwyższonych uprawnień. W systemie macOS potrzebna jest także kompilacja z CGO i wyłączenie ochrony integralności systemu (SIP). Przy ustawieniu `provider: dynamic` klienty graficzne na macOS i Androida lub [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) udostępniają urządzenia w trakcie pracy za pośrednictwem usługi API.

#### 1.14.0-alpha.31

* Poprawki i ulepszenia

#### 1.14.0-alpha.30

* Wprowadzono usługę API sing-box **1**
* Wprowadzono zdalne zarządzanie na platformach Apple i na Androidzie **2**
* Wprowadzono sing-box Dashboard **3**
* Poprawki i ulepszenia

**1**:

Nowa [usługa API sing-box](/configuration/service/api/) to serwer gRPC do monitorowania działającej instancji sing-box i sterowania nią. Udostępnia ten sam interfejs, z którego lokalnie korzystają klienty graficzne. Pozwala sprawdzać stan usługi i dzienniki, zarządzać grupami połączeń wychodzących (wybór i testy adresów URL) i trybem Clash, śledzić połączenia oraz korzystać z narzędzi do testowania jakości sieci, testów STUN i operacji Tailscale.

**2**:

Klienty graficzne na platformy Apple i Androida mogą teraz sterować zdalnymi instancjami sing-box z uruchomioną usługą API. Zdalnymi serwerami (adres URL i klucz tajny) zarządza się w ustawieniach. W panelu sterowania i na stronach dzienników, połączeń, grup i narzędzi można następnie przełączać się między usługą lokalną a zdalnymi instancjami.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) to nowy klient internetowy usługi API, oferujący niemal takie same możliwości jak klienty graficzne. Publiczna instancja jest dostępna pod adresem <http://sing-box-dashboard.sagernet.org> (krótszy adres to dash.sing-box.app).

#### 1.14.0-alpha.29

* Poprawki i ulepszenia

#### 1.13.13

* Poprawki i ulepszenia

#### 1.14.0-alpha.27

* Dodano serwer SSH Tailscale **1**
* Poprawki i ulepszenia

**1**:

W punktach końcowych [Tailscale](/configuration/endpoint/tailscale/#ssh_server) dodano pole [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), które uruchamia serwer SSH Tailscale na porcie 22 w sieci tailnet. Dostępem steruje lista ACL dla SSH w konsoli administracyjnej Tailscale, która przypisuje każde połączenie do lokalnego użytkownika. Zachowanie zależy od platformy, a systemy iOS i tvOS nie są jeszcze obsługiwane. Wartością może być `true` (odpowiednik `{ "enabled": true }`) lub obiekt, w którym można dodatkowo ustawić [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) i [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Dodano maskowanie gecko w Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

W [połączeniach przychodzących](/configuration/inbound/hysteria2/#obfstype) i [wychodzących](/configuration/outbound/hysteria2/#obfstype) Hysteria2 obok dotychczasowego `salamander` dodano nowy typ maskowania ruchu QUIC `gecko`. Gecko umożliwia konfigurację pól [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (domyślnie 512) i [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (domyślnie 1200).

#### 1.14.0-alpha.25

* Pola wybierania punktu końcowego Tailscale nie są już oznaczone jako przestarzałe. Usunięto też opcję `control_http_client` **1**
* Poprawki i ulepszenia

**1**:

Usunięto pole `control_http_client` punktów końcowych [Tailscale](/configuration/endpoint/tailscale/) wprowadzone w wersji `1.14.0-alpha.13` i cofnięto oznaczenie [pól wybierania](/configuration/endpoint/tailscale/#pola-wybierania-dial-fields) jako przestarzałych.

#### 1.13.12

* Zaktualizowano naiveproxy do wersji v148.0.7778.96-1
* Poprawki i ulepszenia

#### 1.14.0-alpha.22

* Dodano usługę Hysteria Realm i obsługę przechodzenia przez NAT w Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

Nowa [usługa Hysteria Realm](/configuration/service/hysteria-realm/) pośredniczy w nawiązywaniu połączeń Hysteria2 przez NAT. Serwery Hysteria2 za NAT-em rejestrują się w usłudze za pomocą nowego pola [`realm`](/configuration/inbound/hysteria2/#realm) połączenia przychodzącego, a klienty łączą się z nimi za jej pośrednictwem dzięki nowemu polu [`realm`](/configuration/outbound/hysteria2/#realm) połączenia wychodzącego.

#### 1.14.0-alpha.21

* Umożliwiono wybór trybu DNS w TUN i domyślnie włączono przechwytywanie zapytań do serwera DNS interfejsu **1**
* Dodano serwer DNS typu mDNS **2**
* Dodano element reguł DNS `preferred_by` **3**
* Dodano rozwiązywanie nazw hostów na podstawie danych o sąsiadach w lokalnym serwerze DNS **4**
* Zaktualizowano NaiveProxy do wersji 148.0.7778.96-1
* Dodano kolejne metody pozorowania ruchu TLS i ich obsługę w akcjach reguł routingu **5**
* Poprawki i ulepszenia

**1**:

Dodano pola [`dns_mode`](/configuration/inbound/tun/#dns_mode) i [`dns_address`](/configuration/inbound/tun/#dns_address) w połączeniu przychodzącym TUN. Domyślny tryb `hijack` konfiguruje teraz DNS interfejsu za pomocą natywnych mechanizmów systemu (`systemd-resolved` w Linuksie, DNS dla poszczególnych interfejsów w systemach Windows i Apple) i włącza przechwytywanie DNS na poziomie systemu (reguła `iproute2` w Linuksie, DNAT w nftables przy włączonej opcji `auto_redirect`, filtry WFP w systemie Windows przy włączonej opcji `strict_route`).

**2**:

Nowy [serwer DNS typu mDNS](/configuration/dns/server/mdns/) wysyła zapytania w sieci lokalnej za pomocą transmisji grupowej. Domyślny [lokalny serwer DNS](/configuration/dns/server/local/) obsługuje też nazwy `*.local.` i strefy odwrotne lokalnych adresów łącza IPv4/IPv6.

**3**:

Nowy element reguł DNS [`preferred_by`](/configuration/dns/rule/#preferred_by) dopasowuje domeny, które wskazane serwery DNS uznają za preferowane. Obsługiwane typy serwerów to `hosts`, `local`, `mdns`, `tailscale` i `resolved`. Przykłady na stronach [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) i [Resolved](/configuration/dns/server/resolved/) korzystają teraz z tego elementu reguł w miejsce dotychczasowej kombinacji `evaluate` + `ip_accept_any` + `respond`.

**4**:

Dodano opcję [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) w lokalnym serwerze DNS. Dla podanych sufiksów (każdy zaczyna się od `.`) odpowiedzi na zapytania A/AAAA o jednoetykietowe nazwy hostów z takim sufiksem pochodzą z [mechanizmu rozpoznawania sąsiadów](/configuration/shared/neighbor/) zamiast z nadrzędnego serwera DNS. Przykładowa wartość to `[".", ".lan"]`.

**5**:

Dodano [metody pozorowania ruchu](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` i `wrong-timestamp`. Nowe pola [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) i [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) w akcjach reguł routingu umożliwiają pozorowanie ruchu TLS dla poszczególnych reguł bez konfigurowania TLS w połączeniu wychodzącym.

#### 1.14.0-alpha.20

* Poprawki i ulepszenia

#### 1.14.0-alpha.19

* Zachowano komentarze podczas formatowania
* Dodano opcje wyboru szyfru, algorytmu MAC i algorytmu wymiany kluczy dla połączeń wychodzących SSH **1**
* Dodano opcje limitu czasu zapytań DNS **2**
* Poprawki i ulepszenia

**1**:

Zob. [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Dodano opcję [`dns.timeout`](/configuration/dns/#timeout), którą można nadpisać dla pojedynczego zapytania za pomocą [akcji reguły DNS](/configuration/dns/rule_action/#timeout) i [akcji reguły routingu `resolve`](/configuration/route/rule_action/#timeout), oraz pole `timeout` w [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Dodano silnik TLS systemu Windows **1**
* Poprawki i ulepszenia

**1**:

Nowa wartość `windows` pola [`engine`](/configuration/shared/tls/#engine) w ustawieniach TLS połączeń wychodzących przekazuje uzgadnianie TLS do Schannel przez SSPI. Funkcja jest dostępna tylko w systemie Windows od kompilacji 17763 (Windows 10 w wersji 1809, Windows Server 2019 lub nowsze). Uzgadnianie TLS 1.3 jest możliwe dopiero od wersji Windows 11 lub Windows Server 2022.

#### 1.13.11

* Naprawiono błąd wyszukiwania procesów wprowadzony w wersji 1.13.9
* Poprawki i ulepszenia

#### 1.14.0-alpha.16

* Dodano obsługę profili ACME dla certyfikatów adresów IP **1**
* Poprawki i ulepszenia

**1**:

Zob. [Dostawca certyfikatów ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Naprawiono błąd wyszukiwania procesów wprowadzony w wersji 1.13.9

#### 1.14.0-alpha.15

* Dodano obsługę domen wyszukiwania w DNS Tailscale **1**
* Poprawki i ulepszenia

**1**:

Zob. [Serwer DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Poprawki i ulepszenia

#### 1.14.0-alpha.13

* Ujednolicono klienta HTTP **1**
* Dodano silniki HTTP i TLS systemów Apple **2**
* Ujednolicono parametry HTTP/2 i QUIC **3**
* Dodano obsługę pozorowania ruchu TLS **4**
* Poprawki i ulepszenia

**1**:

Nowa opcja najwyższego poziomu [`http_clients`](/configuration/shared/http-client/) pozwala definiować klienty HTTP wielokrotnego użytku (silnik, wersja, mechanizm nawiązywania połączeń, TLS, parametry HTTP/2 i QUIC). Komponenty wysyłające żądania HTTP, czyli zdalne zestawy reguł, dostawcy certyfikatów ACME i Cloudflare Origin CA, `verify_client_url` w DERP i `control_http_client` w Tailscale, przyjmują teraz obiekt klienta HTTP zdefiniowany bezpośrednio lub tag wpisu z `http_clients`. Zastępują one pola wybierania i TLS definiowane wcześniej osobno w każdym komponencie.

Opcja [`route.default_http_client`](/configuration/route/#default_http_client) wybiera domyślnego klienta HTTP dla zdalnych zestawów reguł. Jeśli jest pusta, używany jest pierwszy wpis z `http_clients`. Dotychczasowy mechanizm awaryjny, który używa domyślnego połączenia wychodzącego, gdy `http_clients` jest całkowicie puste, jest przestarzały. Zostanie usunięty w sing-box 1.16.0 wraz ze starszą opcją `download_detour` zdalnych zestawów reguł i starszymi polami wybierania w punktach końcowych Tailscale.

**2**:

Na platformach Apple nowy silnik `apple` jest dostępny niezależnie w dwóch miejscach.

* [Pole `engine` klienta HTTP](/configuration/shared/http-client/#engine) kieruje żądania HTTP przez `NSURLSession`.
* Pole [`engine`](/configuration/shared/tls/#engine) w ustawieniach TLS połączeń wychodzących przekazuje uzgadnianie TLS do `Network.framework` w przypadku bezpośrednich połączeń TLS klienta przez TCP.

Ograniczenia platformowe obu silników opisano w dokumentacji poszczególnych pól.

**3**:

Połączenia wychodzące oparte na QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) i klienty HTTP korzystające z HTTP/2 lub HTTP/3 mają teraz wspólne parametry [HTTP/2](/configuration/shared/http2/) i [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`).

Pola dostrajania Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` i `disable_mtu_discovery` są teraz przestarzałe. Zostaną usunięte w sing-box 1.16.0.

**4**:

Dodano pola [`spoof`](/configuration/shared/tls/#spoof) i [`spoof_method`](/configuration/shared/tls/#spoof_method) w ustawieniach TLS połączeń wychodzących. Po włączeniu tej funkcji przed właściwym uzgadnianiem wysyłany jest spreparowany komunikat ClientHello z dozwoloną wartością SNI, aby zmylić urządzenia pośredniczące filtrujące SNI. W systemach Linux i macOS wymagane są uprawnienia `CAP_NET_RAW` i `CAP_NET_ADMIN` lub uprawnienia roota, a w systemie Windows uprawnienia administratora (brak obsługi ARM64). Nazwy serwerów w postaci adresów IP są odrzucane.

#### 1.14.0-alpha.12

* Poprawiono serwer DNS fake-ip, aby zwracał SUCCESS, gdy typ adresu nie jest skonfigurowany
* Poprawki i ulepszenia

#### 1.13.8

* Zaktualizowano naiveproxy do wersji v147.0.7727.49-1
* Poprawiono serwer DNS fake-ip, aby zwracał SUCCESS, gdy typ adresu nie jest skonfigurowany
* Poprawki i ulepszenia

#### 1.14.0-alpha.11

* Dodano optymistyczną pamięć podręczną DNS **1**
* Zaktualizowano NaiveProxy do wersji 147.0.7727.49
* Poprawki i ulepszenia

**1**:

Optymistyczna pamięć podręczna DNS natychmiast zwraca zapisaną odpowiedź, której ważność wygasła, i odświeża ją w tle. Skraca to czas oczekiwania na najwolniejsze z powtarzanych zapytań. Funkcję włącza się opcją [`optimistic`](/configuration/dns/#optimistic) w ustawieniach DNS, a nowa opcja [`store_dns`](/configuration/experimental/cache-file/#store_dns) pliku pamięci podręcznej pozwala zachować dane między uruchomieniami. W akcjach reguł DNS i akcji reguły routingu `resolve` dostępne jest też pole [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) dla pojedynczych zapytań.

Opcja DNS `independent_cache` i opcja pliku pamięci podręcznej `store_rdrc` (zastąpiona przez `store_dns`) są teraz przestarzałe. Obie zostaną usunięte w sing-box 1.16.0. Zob. [Migracja](/migration/#migracja-niezależnej-pamięci-podręcznej-dns-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Dodano akcję reguł DNS `evaluate` i pola dopasowania odpowiedzi **1**
* Opcje `ip_version` i `query_type` działają teraz również przy wewnętrznych zapytaniach DNS **2**
* Dodano element `package_name_regex` do reguł routingu, reguł DNS i reguł bez nagłówka **3**
* Dodano połączenie przychodzące cloudflared **4**
* Poprawki i ulepszenia

**1**:

Pola dopasowania odpowiedzi ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) i [`response_extra`](/configuration/dns/rule/#response_extra)) służą do sprawdzania ocenianej odpowiedzi DNS. Włącza je nowe pole [`match_response`](/configuration/dns/rule/#match_response), a wartości dostarcza poprzedzająca akcja reguły DNS [`evaluate`](/configuration/dns/rule_action/#evaluate). Ocenioną odpowiedź można też zwrócić bezpośrednio za pomocą akcji [`respond`](/configuration/dns/rule_action/#respond).

Za przestarzałe uznano starsze pola filtrowania adresów w regułach DNS (`ip_cidr` i `ip_is_private` bez `match_response`), starszą opcję `strategy` akcji reguł DNS oraz starszy element reguł DNS `rule_set_ip_cidr_accept_empty`. Wszystkie trzy zostaną usunięte w sing-box 1.16.0. Zob. [Migracja](/migration/#migracja-pól-filtra-adresów-do-dopasowania-odpowiedzi-migrate-address-filter-fields-to-response-matching).

**2**:

Pola `ip_version` i `query_type` w regułach DNS oraz pole `query_type` w powiązanych zestawach reguł działają teraz przy każdym sprawdzaniu reguł DNS. Dotyczy to też wewnętrznego rozwiązywania nazw domen bez wskazania konkretnego serwera DNS (np. akcji reguły routingu `resolve` bez ustawionego pola `server`). Nie można już łączyć tych pól w jednej konfiguracji DNS ze starszymi polami DNS uznanymi za przestarzałe w punkcie **1**. Taka konfiguracja jest odrzucana przy uruchamianiu. Zob. [Migracja](/migration/#zmiany-zachowania-ip_version-i-query_type-w-regułach-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Zob. [Reguła routingu](/configuration/route/rule/#package_name_regex), [Reguła DNS](/configuration/dns/rule/#package_name_regex) i [Reguła bez nagłówka](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Zob. [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Poprawki i ulepszenia

#### 1.13.6

* Poprawki i ulepszenia

#### 1.14.0-alpha.8

* Dodano profil BBR i losowe odstępy między zmianami portu w Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

Zob. [Połączenie przychodzące Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) i [Połączenie wychodzące Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Poprawki i ulepszenia

#### 1.14.0-alpha.7

* Poprawki i ulepszenia

#### 1.13.4

* Poprawki i ulepszenia

#### 1.14.0-alpha.4

* Przebudowano obsługę ACME w ramach systemu dostawców certyfikatów **1**
* Dodano dostawcę certyfikatów Cloudflare Origin CA **2**
* Dodano dostawcę certyfikatów Tailscale **3**
* Poprawki i ulepszenia

**1**:

Zob. [Dostawca certyfikatów](/configuration/shared/certificate-provider/) i [Migracja](/migration/#migracja-wbudowanego-acme-do-dostawcy-certyfikatów-migrate-inline-acme-to-certificate-provider).

**2**:

Zob. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Zob. [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Do wydania dołączono pakiety APK dla OpenWrt i Alpine **1**
* Przeniesiono zmiany do systemu macOS 10.13 High Sierra **2**
* Dodano obsługę WebSocket dla Responses API w usłudze OCM **3**
* Poprawki i ulepszenia

**1**:

Pliki APK dla Alpine zawierają w nazwie `linux`, co odróżnia je od pakietów APK dla OpenWrt z prefiksem `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Pliki wykonywalne dla starszych wersji macOS (z sufiksem `-legacy-macos-10.13`) obsługują teraz macOS 10.13 High Sierra. Skompilowano je za pomocą Go 1.25 z poprawkami z [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Zob. [OCM](/configuration/service/ocm).

#### 1.12.24

* Poprawki i ulepszenia

#### 1.14.0-alpha.2

* Do wydania dołączono pakiety APK dla OpenWrt i Alpine **1**
* Przeniesiono zmiany do systemu macOS 10.13 High Sierra **2**
* Dodano obsługę WebSocket dla Responses API w usłudze OCM **3**
* Poprawki i ulepszenia

**1**:

Pliki APK dla Alpine zawierają w nazwie `linux`, co odróżnia je od pakietów APK dla OpenWrt z prefiksem `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Pliki wykonywalne dla starszych wersji macOS (z sufiksem `-legacy-macos-10.13`) obsługują teraz macOS 10.13 High Sierra. Skompilowano je za pomocą Go 1.25 z poprawkami z [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Zob. [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Dodano elementy reguł `source_mac_address` i `source_hostname` **1**
* Dodano opcje TUN `include_mac_address` i `exclude_mac_address` **2**
* Zaktualizowano NaiveProxy do wersji 145.0.7632.159 **3**
* Poprawki i ulepszenia

**1**:

Dodano elementy reguł dopasowujące urządzenia w sieci LAN według adresu MAC i nazwy hosta za pomocą rozpoznawania sąsiadów. Funkcja działa w systemach Linux i macOS oraz w klientach graficznych na Androida i macOS.

Zob. [Reguła routingu](/configuration/route/rule/#source_mac_address), [Reguła DNS](/configuration/dns/rule/#source_mac_address) i [Rozwiązywanie sąsiadów](/configuration/shared/neighbor/).

**2**:

Można ograniczyć routing TUN do wybranych urządzeń lub je z niego wykluczyć na podstawie adresu MAC. Funkcja działa tylko w Linuksie z włączonymi opcjami `auto_route` i `auto_redirect`.

Zob. [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Aktualizację kodu Chromium przygotował i utrzymuje Project S. Nie jest to oficjalna aktualizacja NaiveProxy.

#### 1.13.2

* Poprawki i ulepszenia

#### 1.13.1

* Poprawki i ulepszenia

#### 1.12.14

* Przeniesiono poprawki z nowszej wersji

#### 1.13.0

Najważniejsze zmiany od wersji 1.12

* Dodano połączenie wychodzące NaiveProxy **1**
* Dodano obsługę dopasowania wstępnego w `auto_redirect` **2**
* Ulepszono `auto_redirect` **3**
* Dodano możliwość korzystania z magazynu certyfikatów Chrome Root Store **4**
* Dodano nowe opcje dla dostawców wyzwania DNS-01 w ACME **5**
* Dodano obsługę stanu sieci Wi‑Fi w systemach Linux i Windows **6**
* Dodano do ustawień TLS preferencje krzywych, przypinanie skrótu SHA-256 klucza publicznego, mTLS i opcję `query_server_name` dla ECH **7**
* Dodano obsługę kTLS **8**
* Dodano obsługę przekazywania żądań ICMP Echo (ping) przez proxy **9**
* Dodano elementy reguł `interface_address`, `network_interface_address` i `default_interface_address` **10**
* Dodano element reguł routingu `preferred_by` **11**
* Ulepszono serwer DNS `local` **12**
* Dodano opcje `disable_tcp_keep_alive`, `tcp_keep_alive` i `tcp_keep_alive_interval` do pól nasłuchiwania i wybierania **13**
* Dodano opcję `bind_address_no_port` do pól wybierania **14**
* Dodano opcje interfejsu systemowego, serwera pośredniczącego i rozgłaszania tagów w punkcie końcowym Tailscale **15**
* Dodano usługę Claude Code Multiplexer **16**
* Dodano usługę OpenAI Codex Multiplexer **17**
* Przebudowano interfejs graficzny na platformach Apple i na Androidzie
* Dodano obsługę udostępniania konfiguracji przez [QRS](https://github.com/qifi-dev/qrs) na platformach Apple i na Androidzie
* Dodano możliwość utrudniania wykrywania VPN na Androidzie za pomocą Xposed
* Zakończono obsługę go1.23 **18**
* Zakończono obsługę Androida 5.0 **19**
* Zaktualizowano uTLS do wersji v1.8.2 **20**
* Zaktualizowano quic-go do wersji v0.59.0
* Zaktualizowano gVisor do wersji v20250811
* Zaktualizowano Tailscale do wersji v1.92.4

**1**:

Połączenie wychodzące NaiveProxy obsługuje teraz QUIC, ECH, UDP przez TCP oraz konfigurowalną kontrolę przeciążenia QUIC.

Funkcja jest dostępna tylko na platformach Apple, w systemach Android i Windows oraz na wybranych architekturach w Linuksie. Każde wydanie dla systemu Windows zawiera plik `libcronet.dll`. Upewnij się, że znajduje się on w tym samym katalogu co `sing-box.exe` lub w katalogu wymienionym w `PATH`.

Zob. [Połączenie wychodzące NaiveProxy](/configuration/outbound/naive/).

**2**:

Opcja `auto_redirect` pozwala teraz omijać sing-box dla połączeń wybranych na podstawie reguł routingu.

Wprowadzono w tym celu nową akcję reguł `bypass`. Jeśli reguła pasuje na etapie dopasowania wstępnego, połączenie jest nawiązywane bezpośrednio, z pominięciem sing-box.

Funkcja wymaga Linuksa z włączoną opcją `auto_redirect`.

Zob. [Dopasowanie wstępne](/configuration/shared/pre-match/) i [Akcja reguły](/configuration/route/rule_action/#bypass).

**3**:

Aby rozwiązać problemy ze zgodnością, `auto_redirect` domyślnie odrzuca teraz połączenia MPTCP. Nowa opcja `exclude_mptcp` pozwala kierować je z pominięciem sing-box.

Dodano zapasową regułę iproute2 sprawdzaną po domyślnych regułach systemowych (32766: main, 32767: default). Gdy w systemowych tablicach nie ma pasującej trasy, ruch jest kierowany do tablicy sing-box. Indeks reguły można zmienić za pomocą `auto_redirect_iproute2_fallback_rule_index` (domyślnie 32768).

Zob. [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Obok `mozilla` dodano nowy magazyn certyfikatów `chrome`. Oba magazyny odfiltrowują certyfikaty urzędów certyfikacji z siedzibą w Chinach.

Zob. [Certyfikat](/configuration/certificate/#store).

**5**:

Zob. [Wyzwanie DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box może teraz monitorować stan sieci Wi‑Fi w systemach Linux i Windows, co umożliwia stosowanie reguł routingu opartych na `wifi_ssid` i `wifi_bssid`.

Zob. [Stan sieci Wi‑Fi](/configuration/shared/wifi-state/).

**7**:

Zob. [TLS](/configuration/shared/tls/).

**8**:

Dodano opcje `kernel_tx` i `kernel_rx` dla przychodzących połączeń TLS. Pozwalają przenieść obsługę TLS do jądra za pomocą `splice(2)` w Linuksie w wersji 5.1 lub nowszej z TLS 1.3.

Zob. [TLS](/configuration/shared/tls/).

**9**:

sing-box może teraz przekazywać żądania ICMP Echo (ping) przez proxy. W regułach routingu dostępny jest nowy typ sieci `icmp`. Obsługiwane jest przekazywanie z połączeń przychodzących TUN, WireGuard i Tailscale do połączeń wychodzących Direct, WireGuard i Tailscale. Akcja `reject` też może odpowiadać na żądania ICMP Echo.

**10**:

Dodano elementy reguł umożliwiające dopasowywanie na podstawie adresów IP interfejsów. Są dostępne w regułach routingu, regułach DNS i zestawach reguł.

**11**:

Dopasowuje preferowane trasy połączeń wychodzących. W przypadku Tailscale są to domeny MagicDNS i dozwolone adresy IP węzłów równorzędnych, a w przypadku WireGuard dozwolone adresy IP węzłów równorzędnych.

**12**:

Serwer DNS `local` korzysta teraz z systemowych mechanizmów rozwiązywania nazw. Na platformach Apple używa `getaddrinfo`/libresolv, a w Linuksie interfejsu D-Bus usługi systemd-resolved. Nowa opcja `prefer_go` pozwala wyłączyć to zachowanie.

Zob. [Lokalny DNS](/configuration/dns/server/local/).

**13**:

Domyślny czas oczekiwania na pierwszy pakiet podtrzymujący połączenie TCP skrócono z 10 do 5 minut.

Zob. [Pola wybierania](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Dodano obsługę linuksowej opcji gniazda `IP_BIND_ADDRESS_NO_PORT` przy jawnym wiązaniu z adresem źródłowym.

Pozwala to używać tego samego portu źródłowego w wielu połączeniach, co poprawia skalowalność proxy przy dużej liczbie równoczesnych połączeń.

Zob. [Pola wybierania](/configuration/shared/dial/#bind_address_no_port).

**15**:

Punkt końcowy Tailscale może teraz utworzyć systemowy interfejs TUN do bezpośredniej obsługi ruchu. Dodano opcje `relay_server_port` i `relay_server_static_endpoints` dla przychodzących połączeń pośredniczących oraz opcję `advertise_tags` do rozgłaszania tagów ACL.

Zob. [Punkt końcowy Tailscale](/configuration/endpoint/tailscale/).

**16**:

Usługa CCM (Claude Code Multiplexer) umożliwia zdalne korzystanie z lokalnej subskrypcji Claude Code za pomocą własnych tokenów, dzięki czemu zdalne klienty nie wymagają uwierzytelniania OAuth.

Zob. [CCM](/configuration/service/ccm).

**17**:

Zob. [OCM](/configuration/service/ocm).

**18**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.13.0 wymaga Go w wersji co najmniej 1.24.

**19**:

Ze względu na trudności z utrzymaniem kodu sing-box 1.13.0 będzie ostatnią wersją obsługującą Androida 5.0 i to wyłącznie w osobnej kompilacji dla starszych systemów (z sufiksem `-legacy-android-5`).

W przypadku samodzielnych plików wykonywalnych podniesiono minimalną wersję Androida do 6.0, ponieważ Termux wymaga Androida 7.0 lub nowszego.

**20**:

W tej aktualizacji przywrócono brakujące rozszerzenie dopełnienia w odciskach przeglądarki Chrome w wersji 120 i nowszych.

W dokumentacji dodano też ostrzeżenie o podatności uTLS na rozpoznawanie po odcisku. Ze względu na podstawowe ograniczenia architektury nie zalecamy uTLS do omijania cenzury. Aby utrudnić identyfikację na podstawie odcisku TLS, użyj NaiveProxy.

#### 1.12.23

* Poprawki i ulepszenia

#### 1.13.0-rc.5

* Dodano obsługę `mipsle`, `mips64le`, `riscv64` i `loong64` w połączeniu wychodzącym NaiveProxy

#### 1.12.22

* Poprawki i ulepszenia

#### 1.13.0-rc.3

* Poprawki i ulepszenia

#### 1.12.21

* Poprawki i ulepszenia

#### 1.13.0-rc.2

* Poprawki i ulepszenia

#### 1.12.20

* Poprawki i ulepszenia

#### 1.13.0-rc.1

* Poprawki i ulepszenia

#### 1.12.19

* Poprawki i ulepszenia

#### 1.13.0-beta.8

* Dodano zapasową regułę routingu dla `auto_redirect` **1**
* Poprawki i ulepszenia

**1**:

Dodano zapasową regułę iproute2 sprawdzaną po domyślnych regułach systemowych (32766: main, 32767: default). Gdy w systemowych tablicach nie ma pasującej trasy, ruch jest kierowany do tablicy sing-box.

Indeks reguły można zmienić za pomocą `auto_redirect_iproute2_fallback_rule_index` (domyślnie 32768).

#### 1.12.18

* Dodano zapasową regułę routingu dla `auto_redirect` **1**
* Poprawki i ulepszenia

**1**:

Dodano zapasową regułę iproute2 sprawdzaną po domyślnych regułach systemowych (32766: main, 32767: default). Gdy w systemowych tablicach nie ma pasującej trasy, ruch jest kierowany do tablicy sing-box.

Indeks reguły można zmienić za pomocą `auto_redirect_iproute2_fallback_rule_index` (domyślnie 32768).

#### 1.13.0-beta.6

* Zaktualizowano uTLS do wersji v1.8.2 **1**
* Poprawki i ulepszenia

**1**:

W tej aktualizacji przywrócono brakujące rozszerzenie dopełnienia w odciskach przeglądarki Chrome w wersji 120 i nowszych.

W dokumentacji dodano też ostrzeżenie o podatności uTLS na rozpoznawanie po odcisku. Ze względu na podstawowe ograniczenia architektury nie zalecamy uTLS do omijania cenzury. Aby utrudnić identyfikację na podstawie odcisku TLS, użyj NaiveProxy.

#### 1.12.17

* Zaktualizowano uTLS do wersji v1.8.2 **1**
* Poprawki i ulepszenia

**1**:

W tej aktualizacji przywrócono brakujące rozszerzenie dopełnienia w odciskach przeglądarki Chrome w wersji 120 i nowszych.

W dokumentacji dodano też ostrzeżenie o podatności uTLS na rozpoznawanie po odcisku. Ze względu na podstawowe ograniczenia architektury nie zalecamy uTLS do omijania cenzury. Aby utrudnić identyfikację na podstawie odcisku TLS, użyj NaiveProxy.

#### 1.13.0-beta.5

* Poprawki i ulepszenia

#### 1.12.16

* Poprawki i ulepszenia

#### 1.13.0-beta.4

* Dodano obsługę udostępniania konfiguracji przez [QRS](https://github.com/qifi-dev/qrs) na platformach Apple i na Androidzie
* Dodano możliwość utrudniania wykrywania VPN na Androidzie za pomocą Xposed
* Zaktualizowano quic-go do wersji v0.59.0
* Poprawki i ulepszenia

#### 1.13.0-beta.2

* Dodano opcję `bind_address_no_port` do pól wybierania **1**
* Poprawki i ulepszenia

**1**:

Dodano obsługę linuksowej opcji gniazda `IP_BIND_ADDRESS_NO_PORT` przy jawnym wiązaniu z adresem źródłowym.

Pozwala to używać tego samego portu źródłowego w wielu połączeniach, co poprawia skalowalność proxy przy dużej liczbie równoczesnych połączeń.

Zob. [Pola wybierania](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Dodano obsługę interfejsu systemowego w punkcie końcowym Tailscale **1**
* Poprawki i ulepszenia

**1**:

Punkt końcowy Tailscale może teraz utworzyć systemowy interfejs TUN do bezpośredniej obsługi ruchu.

Zob. [Punkt końcowy Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Poprawki i ulepszenia

#### 1.13.0-alpha.36

* Przywrócono quic-go w wersji v0.57.1
* Poprawki i ulepszenia

#### 1.13.0-alpha.35

* Dodano obsługę dopasowania wstępnego w `auto_redirect` **1**
* Poprawki i ulepszenia

**1**:

Opcja `auto_redirect` pozwala teraz omijać sing-box dla połączeń wybranych na podstawie reguł routingu.

Wprowadzono w tym celu nową akcję reguł `bypass`. Jeśli reguła pasuje na etapie dopasowania wstępnego, połączenie jest nawiązywane bezpośrednio, z pominięciem sing-box.

Funkcja wymaga Linuksa z włączoną opcją `auto_redirect`.

Zob. [Dopasowanie wstępne](/configuration/shared/pre-match/) i [Akcja reguły](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Dodano możliwość korzystania z magazynu certyfikatów Chrome Root Store **1**
* Dodano nowe opcje dla dostawców wyzwania DNS-01 w ACME **2**
* Dodano obsługę stanu sieci Wi‑Fi w systemach Linux i Windows **3**
* Zaktualizowano naiveproxy do wersji 143.0.7499.109
* Zaktualizowano quic-go do wersji v0.58.0
* Zaktualizowano tailscale do wersji v1.92.4
* Zakończono obsługę go1.23 **4**
* Zakończono obsługę Androida 5.0 **5**

**1**:

Obok `mozilla` dodano nowy magazyn certyfikatów `chrome`. Oba magazyny odfiltrowują certyfikaty urzędów certyfikacji z siedzibą w Chinach.

Zob. [Certyfikat](/configuration/certificate/#store).

**2**:

Zob. [Wyzwanie DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box może teraz monitorować stan sieci Wi‑Fi w systemach Linux i Windows, co umożliwia stosowanie reguł routingu opartych na `wifi_ssid` i `wifi_bssid`.

Zob. [Stan sieci Wi‑Fi](/configuration/shared/wifi-state/).

**4**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.13.0 wymaga Go w wersji co najmniej 1.24.

**5**:

Ze względu na trudności z utrzymaniem kodu sing-box 1.13.0 będzie ostatnią wersją obsługującą Androida 5.0 i to wyłącznie w osobnej kompilacji dla starszych systemów (z sufiksem `-legacy-android-5`).

W przypadku samodzielnych plików wykonywalnych podniesiono minimalną wersję Androida do 6.0, ponieważ Termux wymaga Androida 7.0 lub nowszego.

#### 1.12.14

* Poprawki i ulepszenia

#### 1.13.0-alpha.33

* Poprawki i ulepszenia

#### 1.13.0-alpha.32

* Usunięto opcję `certificate_public_key_sha256` z połączenia wychodzącego NaiveProxy **1**
* Poprawki i ulepszenia

**1**:

Certyfikaty z podpisem własnym znacząco zmieniają charakterystykę ruchu, co niweczy podstawowy cel NaiveProxy, jakim jest odporność na analizę ruchu. Z tego powodu oraz ze względu na koszty utrzymania zrezygnowaliśmy z dalszej obsługi opcji `certificate_public_key_sha256`, która miała ułatwić korzystanie z takich certyfikatów.

#### 1.13.0-alpha.31

* Dodano obsługę QUIC w połączeniu wychodzącym NaiveProxy **1**
* Dodano opcję kontroli przeciążenia QUIC w NaiveProxy **2**
* Poprawki i ulepszenia

**1**:

Połączenie wychodzące NaiveProxy obsługuje teraz QUIC.

Zob. [Połączenie wychodzące NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

W połączeniach przychodzących i wychodzących NaiveProxy można teraz wybrać algorytm kontroli przeciążenia QUIC, w tym BBR lub BBRv2.

Zob. [Połączenie przychodzące NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) i [Połączenie wychodzące NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Dodano obsługę ECH w połączeniu wychodzącym NaiveProxy **1**
* Dodano opcję `tls.ech.query_server_name` **2**
* Naprawiono połączenie wychodzące NaiveProxy w systemie Windows **3**
* Dodano usługę OpenAI Codex Multiplexer **4**
* Poprawki i ulepszenia

**1**:

Zob. [Połączenie wychodzące NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Zob. [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Każde wydanie dla systemu Windows zawiera teraz plik `libcronet.dll`. Upewnij się, że znajduje się on w tym samym katalogu co `sing-box.exe` lub w katalogu wymienionym w `PATH`.

**4**:

Zob. [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Dodano obsługę UDP przez TCP w połączeniu wychodzącym NaiveProxy **1**
* Poprawki i ulepszenia

**1**:

Zob. [Połączenie wychodzące NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Dodano połączenie wychodzące NaiveProxy **1**
* Dodano opcje `disable_tcp_keep_alive`, `tcp_keep_alive` i `tcp_keep_alive_interval` do pól wybierania **2**
* Skrócono domyślny czas oczekiwania na pierwszy pakiet podtrzymujący połączenie TCP z 10 do 5 minut
* Zaktualizowano quic-go do wersji v0.57.1
* Poprawki i ulepszenia

**1**:

Funkcja jest dostępna tylko na platformach Apple, w systemach Android i Windows oraz na wybranych architekturach w Linuksie.

Zob. [Połączenie wychodzące NaiveProxy](/configuration/outbound/naive/).

**2**:

Zob. [Pola wybierania](/configuration/shared/dial/#tcp_keep_alive).

* __Niestety z przyczyn pozatechnicznych nie możemy obecnie uzyskać notaryzacji samodzielnej wersji klienta dla macOS. Rozszerzenia systemowe wymagają podpisu, więc musieliśmy tymczasowo wstrzymać publikację tej wersji.__

__Planujemy rozwiązać problem z publikacją w App Store i wydać nowego, samodzielnego klienta na komputery. Do tego czasu klienty będą dostępne tylko w TestFlight, chyba że uczestniczysz w Apple Developer Program i samodzielnie skompilujesz kod źródłowy.__

#### 1.12.13

* Naprawiono połączenie przychodzące naive
* Poprawki i ulepszenia

__Niestety z przyczyn pozatechnicznych nie możemy obecnie uzyskać notaryzacji samodzielnej wersji klienta dla macOS. Rozszerzenia systemowe wymagają podpisu, więc musieliśmy tymczasowo wstrzymać publikację tej wersji.__

__Planujemy rozwiązać problem z publikacją w App Store i wydać nowego, samodzielnego klienta na komputery. Do tego czasu klienty będą dostępne tylko w TestFlight, chyba że uczestniczysz w Apple Developer Program i samodzielnie skompilujesz kod źródłowy.__

#### 1.12.12

* Poprawki i ulepszenia

#### 1.13.0-alpha.26

* Zaktualizowano quic-go do wersji v0.55.0
* Usunięto wyciek pamięci w Hysteria2
* Poprawki i ulepszenia

#### 1.12.11

* Poprawki i ulepszenia

#### 1.13.0-alpha.24

* Dodano usługę Claude Code Multiplexer **1**
* Poprawki i ulepszenia

**1**:

Usługa CCM (Claude Code Multiplexer) umożliwia zdalne korzystanie z lokalnej subskrypcji Claude Code za pomocą własnych tokenów, dzięki czemu zdalne klienty nie wymagają uwierzytelniania OAuth.

Zob. [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Przywrócono zgodność z MPTCP **1**
* Poprawki i ulepszenia

**1**:

Aby rozwiązać problemy ze zgodnością, `auto_redirect` domyślnie odrzuca teraz połączenia MPTCP. Nowa opcja `exclude_mptcp` pozwala kierować je z pominięciem sing-box.

Zob. [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Zaktualizowano uTLS do wersji v1.8.1 **1**
* Poprawki i ulepszenia

**1**:

Ta aktualizacja usuwa krytyczny błąd, który mógł umożliwić wykrycie symulowanych odcisków przeglądarki Chrome. Zob. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Zaktualizowano uTLS do wersji v1.8.1 **1**
* Poprawki i ulepszenia

**1**:

Ta aktualizacja usuwa krytyczny błąd, który mógł umożliwić wykrycie symulowanych odcisków przeglądarki Chrome. Zob. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Uzupełniono brakującą obsługę mTLS w opcjach klienta **1**
* Poprawki i ulepszenia

Zob. [TLS](/configuration/shared/tls/).

#### 1.12.9

* Poprawki i ulepszenia

#### 1.13.0-alpha.16

* Dodano do ustawień TLS preferencje krzywych, przypinanie skrótu SHA-256 klucza publicznego i mTLS **1**
* Poprawki i ulepszenia

Zob. [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Zaktualizowano quic-go do wersji v0.54.0
* Zaktualizowano gVisor do wersji v20250811
* Zaktualizowano Tailscale do wersji v1.86.5
* Poprawki i ulepszenia

#### 1.12.8

* Poprawki i ulepszenia

#### 1.13.0-alpha.11

* Poprawki i ulepszenia

#### 1.12.5

* Poprawki i ulepszenia

#### 1.13.0-alpha.10

* Ulepszono obsługę kTLS **1**
* Poprawki i ulepszenia

**1**:

kTLS jest teraz zgodny z niestandardowymi implementacjami TLS z wyjątkiem uTLS.

#### 1.12.4

* Poprawki i ulepszenia

#### 1.12.3

* Poprawki i ulepszenia

#### 1.12.2

* Poprawki i ulepszenia

#### 1.12.1

* Poprawki i ulepszenia

#### 1.12.0

* Przebudowano serwery DNS **1**
* Dodano opcje rozwiązywania nazw domen**2**
* Dodano obsługę fragmentacji TLS i rekordów TLS w opcjach routingu oraz opcjach TLS połączeń wychodzących **3**
* Dodano opcje certyfikatów **4**
* Dodano punkt końcowy i serwer DNS Tailscale **5**
* Zakończono obsługę go1.22 **6**
* Dodano protokół AnyTLS **7**
* Zastosowano implementację ECH z biblioteki standardowej **8**
* Dodano wykrywanie protokołu NTP **9**
* Dodano obsługę symboli wieloznacznych w SNI dla połączeń przychodzących ShadowTLS **10**
* Ulepszono `auto_redirect` **11**
* Dodano opcje sterowania nasłuchiwaniem **12**
* Dodano usługę DERP **13**
* Dodano usługę i serwer DNS Resolved **14**
* Dodano usługę SSM API **15**
* Dodano obsługę adresu pętli zwrotnej w TUN **16**
* Poprawiono wydajność TUN na platformach Apple **17**
* Zaktualizowano quic-go do wersji v0.52.0
* Zaktualizowano gVisor do wersji 20250319.0
* Zaktualizowano informacje o dostępności klientów graficznych w sklepach **18**

**1**:

Przebudowano serwery DNS, aby poprawić wydajność i skalowalność.

Zob. [Serwer DNS](/configuration/dns/server/).

Instrukcje znajdziesz w sekcji [Migracja do nowych formatów serwerów DNS](/migration/#migracja-do-nowych-formatów-serwerów-dns-migrate-to-new-dns-server-formats).

Obsługa starszych formatów zostanie usunięta w sing-box 1.14.0.

**2**:

Starsze reguły DNS `outbound` są przestarzałe i można je zastąpić nową opcją `domain_resolver`.

Zob. [Pola wybierania](/configuration/shared/dial/#domain_resolver) i [Routing](/configuration/route/#default_domain_resolver).

Instrukcje znajdziesz w sekcji [Migracja elementów reguł DNS outbound do mechanizmu rozwiązywania domen](/migration/#migracja-elementów-reguł-dns-outbound-do-mechanizmu-rozwiązywania-domen-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Zob. [Akcja reguły](/configuration/route/rule_action/#tls_fragment) i [TLS](/configuration/shared/tls/).

**4**:

Nowe opcje certyfikatów pozwalają zarządzać domyślną listą zaufanych certyfikatów X.509 urzędów certyfikacji.

W przypadku systemowej listy certyfikatów naprawiono błąd Go powodujący nieprawidłowy odczyt zaufanych certyfikatów Androida.

Możesz też skorzystać z listy Mozilla Included List lub samodzielnie dodać zaufane certyfikaty.

Zob. [Certyfikat](/configuration/certificate/).

**5**:

Zob. [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.12.0 wymaga Go w wersji co najmniej 1.23.

Dla użytkowników systemu Windows 7 nadal kompilujemy pliki wykonywalne dla starszych systemów za pomocą Go 1.23 z poprawkami z [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Według twórców nowy protokół AnyTLS ogranicza cechy ruchu charakterystyczne dla proxy TLS. Wprowadza też nowy mechanizm multipleksowania.

Zob. [Połączenie przychodzące AnyTLS](/configuration/inbound/anytls/) i [Połączenie wychodzące AnyTLS](/configuration/outbound/anytls/).

**8**:

Zob. [TLS](/configuration/shared/tls).

Tag kompilacji `with_ech` nie jest już potrzebny i został usunięty.

**9**:

Zob. [Wykrywanie protokołu](/configuration/route/sniff/).

**10**:

Zob. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Opcja `auto_redirect` rozwiązuje teraz problemy ze zgodnością TUN z sieciami mostkowymi Dockera. Zob. [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

W polach nasłuchiwania można teraz ustawić `bind_interface`, `routing_mark` i `reuse_addr`.

Zob. [Pola nasłuchiwania](/configuration/shared/listen/).

**13**:

Usługa DERP to serwer DERP dla Tailscale podobny do [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Zob. [Usługa DERP](/configuration/service/derp/).

**14**:

Usługa Resolved emuluje usługę D-Bus systemd-resolved, aby odbierać ustawienia DNS z innych programów (np. NetworkManager) i rozwiązywać nazwy DNS.

Zob. [Usługa Resolved](/configuration/service/resolved/) i [Serwer DNS Resolved](/configuration/dns/server/resolved/).

**15**:

Usługa SSM API to serwer REST API do zarządzania serwerami Shadowsocks.

Zob. [Usługa SSM API](/configuration/service/ssm-api/).

**16**:

TUN zawiera teraz implementację StosVPN z projektu SideStore.

Zob. [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Znacznie poprawiliśmy wydajność połączenia przychodzącego TUN na platformach Apple, zwłaszcza w stosie gVisor.

Poniższe wyniki uzyskano za pomocą [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) na MacBooku Pro z układem M4.

| Wersja | Stos | MTU | Wysyłanie | Pobieranie |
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

Nadal mamy problemy z aktualizowaniem aplikacji sing-box w App Store i Sklepie Play. Uznajemy, że nie da się przywrócić tych aplikacji bez napisania ich od nowa i ponownego zgłoszenia do sklepów. Po tym wydaniu nie będziemy więc powtarzać tego komunikatu, dopóki nie pojawią się nowe informacje.

### 1.11.15

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.32

* Poprawiono wydajność TUN na platformach Apple **1**
* Poprawki i ulepszenia

**1**:

Znacznie poprawiliśmy wydajność połączenia przychodzącego TUN na platformach Apple, zwłaszcza w stosie gVisor.

### 1.11.14

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.24

* Umożliwiono jednoczesne włączenie `tls_fragment` i `tls_record_fragment` **1**
* Dodano też opcje fragmentacji do konfiguracji klienta TLS **2**
* Poprawki i ulepszenia

**1**:

Ta opcja służy wyłącznie do debugowania. Jeśli fragmentacja rekordów działa, zalecamy wyłączenie tej opcji.

Zob. [Akcja reguły](/configuration/route/rule_action/#tls_fragment).

**2**:

Zob. [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Dodano obsługę adresu pętli zwrotnej w TUN **1**
* Dodano obsługę pamięci podręcznej w ssm-api **2**
* Poprawki i ulepszenia

**1**:

TUN zawiera teraz implementację StosVPN z projektu SideStore.

Zob. [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Zob. [Usługa SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Uzupełniono brakującą opcję `home` w usłudze DERP **1**
* Poprawki i ulepszenia

**1**:

Możesz teraz wybrać zawartość strony głównej DERP, podobnie jak za pomocą flagi `-home` w programie derper.

Zob. [DERP](/configuration/service/derp/#home).

### 1.11.13

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.17

* Zaktualizowano quic-go do wersji v0.52.0
* Poprawki i ulepszenia

#### 1.12.0-beta.15

* Dodano usługę DERP **1**
* Dodano usługę i serwer DNS Resolved **2**
* Dodano usługę SSM API **3**
* Poprawki i ulepszenia

**1**:

Usługa DERP to serwer DERP dla Tailscale podobny do [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Zob. [Usługa DERP](/configuration/service/derp/).

**2**:

Usługa Resolved emuluje usługę D-Bus systemd-resolved, aby odbierać ustawienia DNS z innych programów (np. NetworkManager) i rozwiązywać nazwy DNS.

Zob. [Usługa Resolved](/configuration/service/resolved/) i [Serwer DNS Resolved](/configuration/dns/server/resolved/).

**3**:

Usługa SSM API to serwer REST API do zarządzania serwerami Shadowsocks.

Zob. [Usługa SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.13

* Dodano opcje fragmentacji rekordów TLS w ustawieniach routingu **1**
* Dodano brakującą opcję `accept_routes` w Tailscale **2**
* Poprawki i ulepszenia

**1**:

Zob. [Akcja reguły](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Zob. [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Dodano opcje sterowania nasłuchiwaniem **1**
* Poprawki i ulepszenia

**1**:

W polach nasłuchiwania można teraz ustawić `bind_interface`, `routing_mark` i `reuse_addr`.

Zob. [Pola nasłuchiwania](/configuration/shared/listen/).

### 1.11.10

* Cofnięto oznaczenie połączenia wychodzącego `block` jako przestarzałego **1**
* Poprawki i ulepszenia

**1**:

Nie mamy jeszcze rozwiązania, które pozwoliłoby zastąpić połączenie wychodzące `block` w selektorach. Do czasu jego wprowadzenia wycofaliśmy oznaczenie połączenia wychodzącego `block` jako przestarzałego.

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.9

* Zaktualizowano quic-go do wersji v0.51.0
* Poprawki i ulepszenia

### 1.11.9

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.5

* Poprawki i ulepszenia

### 1.11.8

* Ulepszono `auto_redirect` **1**
* Poprawki i ulepszenia

**1**:

Opcja `auto_redirect` rozwiązuje teraz problemy ze zgodnością TUN z sieciami mostkowymi Dockera. Zob. [TUN](/configuration/inbound/tun/#auto_redirect).

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.3

* Poprawki i ulepszenia

### 1.11.7

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-beta.1

* Poprawki i ulepszenia

**1**:

Opcja `auto_redirect` rozwiązuje teraz problemy ze zgodnością TUN z sieciami mostkowymi Dockera. Zob. [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-alpha.19

* Zaktualizowano gVisor do wersji 20250319.0
* Poprawki i ulepszenia

#### 1.12.0-alpha.18

* Dodano obsługę symboli wieloznacznych w SNI dla połączeń przychodzących ShadowTLS **1**
* Poprawki i ulepszenia

**1**:

Zob. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Dodano wykrywanie protokołu NTP **1**
* Poprawki i ulepszenia

**1**:

Zob. [Wykrywanie protokołu](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Zmieniono działanie `domain_resolver` **1**
* Poprawki i ulepszenia

**1**:

Gdy skonfigurowano tylko jeden serwer DNS, ustawienie `route.default_domain_resolver` lub `outbound.domain_resolver` jest teraz opcjonalne.

Zob. [Pola wybierania](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Poprawki i ulepszenia

_Tymczasowo nie możemy aktualizować aplikacji sing-box w App Store, ponieważ osoba weryfikująca błędnie stwierdziła, że naruszyliśmy regulamin. Problem nie dotyczy użytkowników TestFlight._

#### 1.12.0-alpha.13

* Przeniesiono funkcję serwera DNS `predefined` do akcji reguł DNS **1**
* Poprawki i ulepszenia

**1**:

Zob. [Akcja reguły DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Poprawki i ulepszenia

#### 1.12.0-alpha.11

* Poprawki i ulepszenia

#### 1.12.0-alpha.10

* Dodano protokół AnyTLS **1**
* Ulepszono akcję routingu `resolve` **2**
* Zastosowano implementację ECH z biblioteki standardowej **3**
* Poprawki i ulepszenia

**1**:

Według twórców nowy protokół AnyTLS ogranicza cechy ruchu charakterystyczne dla proxy TLS. Wprowadza też nowy mechanizm multipleksowania.

Zob. [Połączenie przychodzące AnyTLS](/configuration/inbound/anytls/) i [Połączenie wychodzące AnyTLS](/configuration/outbound/anytls/).

**2**:

Akcja routingu `resolve` przyjmuje teraz `disable_cache` i inne opcje dostępne w akcjach routingu DNS. Zob. [Akcja reguły](/configuration/route/rule_action).

**3**:

Zob. [TLS](/configuration/shared/tls).

Tag kompilacji `with_ech` nie jest już potrzebny i został usunięty.

#### 1.12.0-alpha.7

* Dodano serwer DNS Tailscale **1**
* Poprawki i ulepszenia

**1**:

Zob. [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Dodano punkt końcowy Tailscale **1**
* Zakończono obsługę go1.22 **2**
* Poprawki i ulepszenia

**1**:

Zob. [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.12.0 wymaga Go w wersji co najmniej 1.23.

Dla użytkowników systemu Windows 7 nadal kompilujemy pliki wykonywalne dla starszych systemów za pomocą Go 1.23 z poprawkami z [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Poprawki i ulepszenia

_To wydanie zastępuje wersję 1.11.2, ponieważ z powodu błędu w procesie ciągłej integracji opublikowano niewłaściwe pliki wykonywalne._

#### 1.12.0-alpha.5

* Poprawki i ulepszenia

### 1.11.1

* Poprawki i ulepszenia

#### 1.12.0-alpha.2

* Zaktualizowano quic-go do wersji v0.49.0
* Poprawki i ulepszenia

#### 1.12.0-alpha.1

* Przebudowano serwery DNS **1**
* Dodano opcje rozwiązywania nazw domen**2**
* Dodano opcje fragmentacji TLS w ustawieniach routingu **3**
* Dodano opcje certyfikatów **4**

**1**:

Przebudowano serwery DNS, aby poprawić wydajność i skalowalność.

Zob. [Serwer DNS](/configuration/dns/server/).

Instrukcje znajdziesz w sekcji [Migracja do nowych formatów serwerów DNS](/migration/#migracja-do-nowych-formatów-serwerów-dns-migrate-to-new-dns-server-formats).

Obsługa starszych formatów zostanie usunięta w sing-box 1.14.0.

**2**:

Starsze reguły DNS `outbound` są przestarzałe i można je zastąpić nową opcją `domain_resolver`.

Zob. [Pola wybierania](/configuration/shared/dial/#domain_resolver) i [Routing](/configuration/route/#default_domain_resolver).

Instrukcje znajdziesz w sekcji [Migracja elementów reguł DNS outbound do mechanizmu rozwiązywania domen](/migration/#migracja-elementów-reguł-dns-outbound-do-mechanizmu-rozwiązywania-domen-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Nowe opcje fragmentacji TLS w ustawieniach routingu pozwalają dzielić komunikaty uzgadniania TLS na fragmenty w celu ominięcia zapór sieciowych.

Funkcja ta służy do omijania prostych zapór opartych na **dopasowywaniu jawnej treści pakietów**. Nie należy jej używać do obchodzenia rzeczywistej cenzury.

Przy jej projektowaniu wydajność nie była priorytetem, dlatego należy ją stosować tylko do nazw serwerów, o których wiadomo, że są blokowane. Nie należy jej włączać dla wszystkich połączeń.

Zob. [Akcja reguły](/configuration/route/rule_action/#tls_fragment).

**4**:

Nowe opcje certyfikatów pozwalają zarządzać domyślną listą zaufanych certyfikatów X.509 urzędów certyfikacji.

W przypadku systemowej listy certyfikatów naprawiono błąd Go powodujący nieprawidłowy odczyt zaufanych certyfikatów Androida.

Możesz też skorzystać z listy Mozilla Included List lub samodzielnie dodać zaufane certyfikaty.

Zob. [Certyfikat](/configuration/certificate/).

### 1.11.0

Najważniejsze zmiany od wersji 1.10

* Wprowadzono akcje reguł **1**
* Poprawiono zgodność TUN **3**
* Włączono opcje routingu do akcji routingu **4**
* Dodano elementy reguł `network_type`, `network_is_expensive` i `network_is_constrainted` **5**
* Dodano nawiązywanie połączeń przez wiele sieci **6**
* Dodano opcję DNS `cache_capacity` **7**
* Dodano opcje routingu `override_address` i `override_port` **8**
* Przekształcono połączenie wychodzące WireGuard w punkt końcowy **9**
* Dodano obsługę UDP GSO w WireGuard
* Wprowadzono automatyczne dostosowywanie GSO **10**
* Dodano opcję limitu czasu UDP w ustawieniach routingu **11**
* Dodano więcej opcji maskowania w Hysteria2 **12**
* Dodano polecenie `rule-set merge`
* Dodano obsługę cyklicznej zmiany portów w Hysteria2 **13**
* Zmieniono działanie `ignore_client_bandwidth` w Hysteria2 **14**

**1**:

Nowe akcje reguł zastępują starsze pola połączeń przychodzących i pola specjalnych połączeń wychodzących. Można ich używać do dopasowania wstępnego **2**.

Zob. [Reguła](/configuration/route/rule/), [Akcja reguły](/configuration/route/rule_action/), [Reguła DNS](/configuration/dns/rule/) i [Akcja reguły DNS](/configuration/dns/rule_action/).

Instrukcje znajdziesz w sekcjach [Migracja starszych specjalnych połączeń wychodzących do akcji reguł](/migration/#migracja-starszych-specjalnych-połączeń-wychodzących-do-akcji-reguł-migrate-legacy-special-outbounds-to-rule-actions), [Migracja starszych pól połączeń przychodzących do akcji reguł](/migration/#migracja-starszych-pól-połączeń-przychodzących-do-akcji-reguł-migrate-legacy-inbound-fields-to-rule-actions) i [Migracja starszych opcji routingu DNS do akcji reguł](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Działa podobnie do dopasowania wstępnego w Surge.

Nowe akcje reguł pozwalają odrzucać połączenia jeszcze przed ich nawiązaniem, wysyłając TCP RST w przypadku połączeń TCP lub komunikat ICMP o nieosiągalności portu w przypadku pakietów UDP. Poprawia to zgodność TUN.

Zob. [Akcja reguły](/configuration/route/rule_action/).

**3**:

Gdy włączony jest stos TUN `gvisor`, nawet jeśli reguły routingu przepuszczą żądanie, w razie niepowodzenia przy nawiązywaniu połączenia wychodzącego nie trzeba zestawiać połączenia przychodzącego. W odpowiedzi wysyłany jest TCP RST.

**4**:

Opcje routingu w akcjach routingu DNS nie będą już oznaczane jako przestarzałe. Zob. [Akcja reguły DNS](/configuration/dns/rule_action/).

W akcji routingu można teraz skonfigurować również `udp_disable_domain_unmapping` i `udp_connect`. Zob. [Akcja reguły](/configuration/route/rule_action/).

**5**:

W klientach graficznych nowe elementy reguł routingu pozwalają dopasowywać typ sieci (Wi‑Fi, sieć komórkowa itd.), sprawdzać, czy korzystanie z sieci jest kosztowne, oraz ustalać, czy włączono tryb niskiego transferu danych.

Zob. [Reguła routingu](/configuration/route/rule/), [Reguła DNS](/configuration/dns/rule/) i [Reguła bez nagłówka](/configuration/rule-set/headless-rule/).

**6**:

Działa podobnie do strategii w Surge.

Nowe opcje pozwalają nawiązywać połączenia przez wiele interfejsów sieciowych, preferować jeden typ interfejsu lub używać wyłącznie tego typu oraz ustawić czas oczekiwania przed przełączeniem na inne interfejsy.

Zob. [Pola wybierania](/configuration/shared/dial/#network_strategy), [Akcja reguły](/configuration/route/rule_action/#network_strategy) i [Routing](/configuration/route/#default_network_strategy).

**7**:

Zob. [DNS](/configuration/dns/#cache_capacity).

**8**:

Zob. [Akcja reguły](/configuration/route/rule_action/#override_address) i [Migracja pól nadpisywania celu do opcji routingu](/migration/#migracja-pól-nadpisywania-celu-do-opcji-routingu-migrate-destination-override-fields-to-route-options).

**9**:

Nowy punkt końcowy WireGuard łączy funkcje połączeń przychodzących i wychodzących. Stare połączenie wychodzące zostanie usunięte w sing-box 1.13.0.

Zob. [Punkt końcowy](/configuration/endpoint/), [Punkt końcowy WireGuard](/configuration/endpoint/wireguard/) i [Migracja pól połączenia wychodzącego WireGuard do opcji routingu](/migration/#migracja-połączenia-wychodzącego-wireguard-do-punktu-końcowego-migrate-wireguard-outbound-to-endpoint).

**10**:

W połączeniu wychodzącym i punkcie końcowym WireGuard funkcja GSO będzie włączana automatycznie, gdy będzie dostępna. Zob. [Połączenie wychodzące WireGuard](/configuration/outbound/wireguard/#gso).

Usunięto obsługę GSO w TUN. Zob. [Przestarzałe funkcje](/deprecated/#opcja-gso-w-tun-gso-option-in-tun).

**11**:

Zob. [Akcja reguły](/configuration/route/rule_action/#udp_timeout).

**12**:

Zob. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Zob. [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Gdy ustawione są `up_mbps` i `down_mbps`, opcja `ignore_client_bandwidth` uniemożliwia klientom korzystanie z kontroli przeciążenia BBR.

### 1.10.7

* Poprawki i ulepszenia

#### 1.11.0-beta.20

* Zmieniono działanie `ignore_client_bandwidth` w Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

Gdy ustawione są `up_mbps` i `down_mbps`, opcja `ignore_client_bandwidth` uniemożliwia klientom korzystanie z kontroli przeciążenia BBR.

Zob. [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Dodano obsługę cyklicznej zmiany portów w Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

Zob. [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Umożliwiono dodawanie do tras zestawów adresów uwzględnianych lub wykluczanych z routingu **1**
* Poprawki i ulepszenia

**1**:

Gdy opcja `auto_redirect` jest wyłączona, `route[_exclude]_address_set` trafia bezpośrednio do tras TUN (tak samo jak `route[_exclude]_address`).

Funkcja ta **nie działa w kliencie graficznym na Androida**, ponieważ usługa VpnService w Androidzie nie radzi sobie z dużą liczbą tras (DeadSystemException). Działa poprawnie we wszystkich klientach wiersza poleceń i na platformach Apple.

Zob. [route_address_set](/configuration/inbound/tun/#route_address_set) i [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Dodano polecenie `rule-set merge`
* Poprawki i ulepszenia

#### 1.11.0-beta.3

* Dodano więcej opcji maskowania w Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

Zob. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Zaktualizowano quic-go do wersji v0.48.2
* Poprawki i ulepszenia

#### 1.11.0-alpha.22

* Dodano opcję limitu czasu UDP w ustawieniach routingu **1**
* Poprawki i ulepszenia

**1**:

Zob. [Akcja reguły](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Dodano obsługę UDP GSO w WireGuard
* Wprowadzono automatyczne dostosowywanie GSO **1**

**1**:

W połączeniu wychodzącym i punkcie końcowym WireGuard funkcja GSO będzie włączana automatycznie, gdy będzie dostępna. Zob. [Połączenie wychodzące WireGuard](/configuration/outbound/wireguard/#gso).

Usunięto obsługę GSO w TUN. Zob. [Przestarzałe funkcje](/deprecated/#opcja-gso-w-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Przekształcono połączenie wychodzące WireGuard w punkt końcowy **1**
* Poprawki i ulepszenia

**1**:

Nowy punkt końcowy WireGuard łączy funkcje połączeń przychodzących i wychodzących. Stare połączenie wychodzące zostanie usunięte w sing-box 1.13.0.

Zob. [Punkt końcowy](/configuration/endpoint/), [Punkt końcowy WireGuard](/configuration/endpoint/wireguard/) i [Migracja pól połączenia wychodzącego WireGuard do opcji routingu](/migration/#migracja-połączenia-wychodzącego-wireguard-do-punktu-końcowego-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Dodano ostrzeżenia o przestarzałych funkcjach
* Naprawiono przekazywanie połączeń WebSocket przez proxy w połączeniach przychodzących HTTP i mixed
* Poprawki i ulepszenia

#### 1.11.0-alpha.18

* Poprawki i ulepszenia

#### 1.11.0-alpha.16

* Dodano opcję DNS `cache_capacity` **1**
* Dodano opcje routingu `override_address` i `override_port` **2**
* Poprawki i ulepszenia

**1**:

Zob. [DNS](/configuration/dns/#cache_capacity).

**2**:

Zob. [Akcja reguły](/configuration/route/rule_action/#override_address) i [Migracja pól nadpisywania celu do opcji routingu](/migration/#migracja-pól-nadpisywania-celu-do-opcji-routingu-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Ulepszono nawiązywanie połączeń przez wiele sieci **1**
* Poprawki i ulepszenia

**1**:

Nowe opcje pozwalają elastycznie konfigurować strategię wyboru sieci.

Zob. [Pola wybierania](/configuration/shared/dial/#network_strategy), [Akcja reguły](/configuration/route/rule_action/#network_strategy) i [Routing](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Dodano nawiązywanie połączeń przez wiele sieci **1**
* Poprawki i ulepszenia

**1**:

Działa podobnie do strategii w Surge.

Nowe opcje pozwalają nawiązywać połączenia przez wiele interfejsów sieciowych, preferować jeden typ interfejsu lub używać wyłącznie tego typu oraz ustawić czas oczekiwania przed przełączeniem na inne interfejsy.

Zob. [Pola wybierania](/configuration/shared/dial/#network_strategy), [Akcja reguły](/configuration/route/rule_action/#network_strategy) i [Routing](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Poprawki i ulepszenia

#### 1.11.0-alpha.12

* Włączono opcje routingu do akcji routingu **1**
* Dodano elementy reguł `network_type`, `network_is_expensive` i `network_is_constrainted` **2**
* Poprawki i ulepszenia

**1**:

Opcje routingu w akcjach routingu DNS nie będą już oznaczane jako przestarzałe. Zob. [Akcja reguły DNS](/configuration/dns/rule_action/).

W akcji routingu można teraz skonfigurować również `udp_disable_domain_unmapping` i `udp_connect`. Zob. [Akcja reguły](/configuration/route/rule_action/).

**2**:

W klientach graficznych nowe elementy reguł routingu pozwalają dopasowywać typ sieci (Wi‑Fi, sieć komórkowa itd.), sprawdzać, czy korzystanie z sieci jest kosztowne, oraz ustalać, czy włączono tryb niskiego transferu danych.

Zob. [Reguła routingu](/configuration/route/rule/), [Reguła DNS](/configuration/dns/rule/) i [Reguła bez nagłówka](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Poprawiono zgodność TUN **1**
* Poprawki i ulepszenia

**1**:

Gdy włączony jest stos TUN `gvisor`, nawet jeśli reguły routingu przepuszczą żądanie, w razie niepowodzenia przy nawiązywaniu połączenia wychodzącego nie trzeba zestawiać połączenia przychodzącego. W odpowiedzi wysyłany jest TCP RST.

#### 1.11.0-alpha.7

* Wprowadzono akcje reguł **1**

**1**:

Nowe akcje reguł zastępują starsze pola połączeń przychodzących i pola specjalnych połączeń wychodzących. Można ich używać do dopasowania wstępnego **2**.

Zob. [Reguła](/configuration/route/rule/), [Akcja reguły](/configuration/route/rule_action/), [Reguła DNS](/configuration/dns/rule/) i [Akcja reguły DNS](/configuration/dns/rule_action/).

Instrukcje znajdziesz w sekcjach [Migracja starszych specjalnych połączeń wychodzących do akcji reguł](/migration/#migracja-starszych-specjalnych-połączeń-wychodzących-do-akcji-reguł-migrate-legacy-special-outbounds-to-rule-actions), [Migracja starszych pól połączeń przychodzących do akcji reguł](/migration/#migracja-starszych-pól-połączeń-przychodzących-do-akcji-reguł-migrate-legacy-inbound-fields-to-rule-actions) i [Migracja starszych opcji routingu DNS do akcji reguł](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Działa podobnie do dopasowania wstępnego w Surge.

Nowe akcje reguł pozwalają odrzucać połączenia jeszcze przed ich nawiązaniem, wysyłając TCP RST w przypadku połączeń TCP lub komunikat ICMP o nieosiągalności portu w przypadku pakietów UDP. Poprawia to zgodność TUN.

Zob. [Akcja reguły](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Zaktualizowano quic-go do wersji v0.48.1
* Poprawiono ustawianie bramy dla TUN
* Poprawki i ulepszenia

#### 1.11.0-alpha.2

* Dodano ostrzeżenia o używaniu przestarzałych funkcji
* Poprawki i ulepszenia

#### 1.11.0-alpha.1

* Zaktualizowano quic-go do wersji v0.48.0
* Poprawki i ulepszenia

### 1.10.1

* Poprawki i ulepszenia

### 1.10.0

Najważniejsze zmiany od wersji 1.9

* Wprowadzono automatyczne przekierowywanie **1**
* Dodano obsługę filtrów AdGuard DNS **2**
* Scalono pola adresowe TUN **3**
* Dodano opcje dostosowywania `auto-route` i `auto-redirect` **4**
* Zakończono obsługę go1.18 i go1.19 **5**
* Dodano obsługę końcowych przecinków w konfiguracji JSON
* Ulepszono mechanizmy wykrywania protokołów **6**
* Dodano nowy typ zestawu reguł `inline` **7**
* Dodano opcje kontroli dostępu do Clash API **8**
* Dodano element `rule_set_ip_cidr_accept_empty` reguł DNS do filtrowania adresów **9**
* Dodano obsługę automatycznego przeładowywania lokalnych zestawów reguł
* Zaktualizowano sposób korzystania z fsnotify **10**
* Dodano obsługę adresów IP w poleceniu `rule-set match`
* Dodano polecenie `rule-set decompile`
* Dodano element reguł `process_path_regex`
* Zaktualizowano uTLS do wersji v1.6.7 **11**
* Zoptymalizowano zużycie pamięci przez zestawy reguł **12**

**1**:

Nowa funkcja automatycznego przekierowywania pozwala interfejsowi TUN samodzielnie skonfigurować przekierowywanie połączeń w celu poprawy wydajności proxy.

Po włączeniu automatycznego przekierowywania nowe opcje zestawów adresów tras pozwalają automatycznie wprowadzić do zapory reguły dotyczące docelowych adresów IP w zapisie CIDR z wybranego zestawu reguł.

W zależności od konfiguracji ruch do wskazanych lub pozostałych celów będzie omijać trasy sing-box, co poprawi wydajność. Pozwala to np. zachować sprzętową obsługę ruchu bezpośredniego na routerze.

Zob. [TUN](/configuration/inbound/tun).

**2**:

Nowa funkcja pozwala korzystać z list AdGuard DNS Filter w sing-box bez instalowania AdGuard Home.

Zob. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Zob. [Migracja](/migration/#scalenie-pól-adresów-tun-tun-address-fields-are-merged).

**4**:

Zob. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) i [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.10.0 wymaga Go w wersji co najmniej 1.20.

**6**:

Dodano wykrywanie protokołów BitTorrent, DTLS, RDP i SSH.

Mechanizm wykrywania QUIC poprawnie odczytuje teraz nazwę serwera z żądań Chromium i rozpoznaje popularne klienty QUIC, w tym Chromium, Safari, Firefox i quic-go (także uquic podszywający się pod Chrome).

**7**:

Nowy typ [zestawu reguł](/configuration/rule-set/) inline umożliwia definiowanie reguł bez nagłówka bezpośrednio w konfiguracji, bez tworzenia osobnego pliku. Jest to teraz typ domyślny.

**8**:

Nowe opcje kontroli dostępu pozwalają udostępnić Clash API w sieci lokalnej panelom Clash oraz samodzielnie określić, które witryny mogą korzystać z API, bez udzielania dostępu wszystkim.

Zob. [Clash API](/configuration/experimental/clash-api/).

**9**:

Zob. [Reguła DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box prawidłowo korzysta teraz z fsnotify i nie przestaje monitorować pliku docelowego po jego usunięciu lub ponownym utworzeniu przez zmianę nazwy (np. poleceniem `mv`).

Zmiana dotyczy wszystkich opcji ścieżek obsługujących ponowne wczytywanie, w tym `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` i `rule_set.path`.

**11**:

Usunięto niektóre starsze odciski przeglądarki Chrome. W ich miejsce będzie używany odcisk chrome. Zob. [utls](/configuration/shared/tls#utls).

**12**:

Zob. [Format źródłowy](/configuration/rule-set/source-format/#version).

### 1.9.7

* Poprawki i ulepszenia

#### 1.10.0-beta.11

* Zaktualizowano uTLS do wersji v1.6.7 **1**

**1**:

Usunięto niektóre starsze odciski przeglądarki Chrome. W ich miejsce będzie używany odcisk chrome. Zob. [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Dodano element reguł `process_path_regex`
* Poprawki i ulepszenia

_Samodzielne wersje sing-box dla macOS (>=1.9.5/<1.10.0-beta.11) nie uruchamiają się i nie wyświetlają żadnego błędu. Aby je uruchomić, trzeba ręcznie przyznać rozszerzeniu systemowemu uprawnienie **Pełny dostęp do dysku**. Prawdopodobną przyczyną jest zmiana zasad bezpieczeństwa Apple. W przyszłych wersjach będziemy o tym informować użytkowników._

### 1.9.6

* Poprawki i ulepszenia

### 1.9.5

* Zaktualizowano quic-go do wersji v0.47.0
* Naprawiono rozwiązywanie nazw domen przy nawiązywaniu połączeń bezpośrednich
* Naprawiono brak błędu przy odczycie pustego wpisu z pamięci podręcznej DNS
* Naprawiono kompilację z go1.23
* Naprawiono wykrywanie protokołów w strumieniach
* Naprawiono błędne przekierowanie w clash-api
* Usunięto wyciek kanałów zdarzeń WireGuard
* Naprawiono ignorowanie terminów odczytu przez buforowane połączenia
* Naprawiono wybieranie rozłączonego interfejsu jako domyślnego w systemie Windows
* Zaktualizowano identyfikatory pakietów aplikacji klienckich na platformy Apple **1**

**1**:

Zob. [Migracja](/migration/#zmiany-bundle-identifier-w-klientach-dla-platform-apple-bundle-identifier-updates-in-apple-platform-clients).

Nadal pracujemy nad przywróceniem wszystkich aplikacji sing-box w App Store. Powinno to potrwać do tygodnia. SFI jest już dostępny w App Store, a pozostałe aplikacje w TestFlight.

#### 1.10.0-beta.8

* Poprawki i ulepszenia

_Z pomocą jednego z internautów przywracamy aplikacje sing-box w App Store. Powinno to potrwać do miesiąca. Aplikacje są już dostępne w TestFlight._

#### 1.10.0-beta.7

* Zaktualizowano quic-go do wersji v0.47.0
* Poprawki i ulepszenia

#### 1.10.0-beta.6

* Dodano wykrywanie protokołu RDP
* Poprawki i ulepszenia

#### 1.10.0-beta.5

* Dodano obsługę PNA w [Clash API](/configuration/experimental/clash-api/)
* Poprawki i ulepszenia

#### 1.10.0-beta.3

* Dodano wykrywanie protokołu SSH
* Poprawki i ulepszenia

#### 1.10.0-beta.2

* Skompilowano przy użyciu go1.23
* Poprawki i ulepszenia

### 1.9.4

* Zaktualizowano quic-go do wersji v0.46.0
* Zaktualizowano mechanizm kontroli przeciążenia BBR w Hysteria2
* Wprowadzono filtrowanie ipv4hint/ipv6hint w rekordach HTTPS zgodnie ze strategią rozwiązywania nazw domen
* Usunięto przyczynę awarii na Androidzie podczas używania reguł dotyczących procesów
* Naprawiono akceptowanie zapytań niedotyczących adresów IP przez reguły filtrowania adresów
* Naprawiono serwer UDP dla wieloużytkownikowych połączeń przychodzących Shadowsocks AEAD
* Poprawiono domyślną listę negocjowanych protokołów dla transportu QUIC V2Ray
* Poprawiono domyślną wartość końca zakresu w opcjach konfiguracji portów
* Naprawiono resetowanie transportów V2Ray
* Usunięto przyczynę błędu panic przy generowaniu zduplikowanych kluczy `domain_suffix` w zestawie reguł
* Usunięto wyciek połączeń UDP podczas wykrywania protokołu
* Poprawki i ulepszenia

_Z powodu problemów z naszym kontem dewelopera Apple tymczasowo nie można pobierać ani aktualizować aplikacji sing-box na platformach Apple. Jeśli Twoja firma lub organizacja chce nam pomóc wrócić do App Store, [skontaktuj się z nami](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Zaktualizowano quic-go do wersji v0.46.0
* Poprawki i ulepszenia

#### 1.10.0-alpha.25

* Dodano obsługę filtrów AdGuard DNS **1**

**1**:

Nowa funkcja pozwala korzystać z list AdGuard DNS Filter w sing-box bez instalowania AdGuard Home.

Zob. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Dodano obsługę Chromium w mechanizmie wykrywania QUIC
* Dodano rozpoznawanie typu klienta w mechanizmie wykrywania QUIC **1**
* Poprawki i ulepszenia

**1**:

Mechanizm wykrywania QUIC poprawnie odczytuje teraz nazwę serwera z żądań Chromium i rozpoznaje popularne klienty QUIC, w tym Chromium, Safari, Firefox i quic-go (także uquic podszywający się pod Chrome).

Zob. [Wykrywanie protokołu](/configuration/route/sniff/) i [Reguła routingu](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Zoptymalizowano zużycie pamięci przez zestawy reguł **1**
* Poprawki i ulepszenia

**1**:

Zob. [Format źródłowy](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Dodano wykrywanie protokołu DTLS
* Poprawki i ulepszenia

#### 1.10.0-alpha.19

* Dodano polecenie `rule-set decompile`
* Dodano obsługę adresów IP w poleceniu `rule-set match`
* Poprawki i ulepszenia

#### 1.10.0-alpha.18

* Dodano nowy typ zestawu reguł `inline` **1**
* Dodano obsługę automatycznego przeładowywania lokalnych zestawów reguł
* Zaktualizowano sposób korzystania z fsnotify **2**
* Poprawki i ulepszenia

**1**:

Nowy typ [zestawu reguł](/configuration/rule-set/) inline umożliwia definiowanie reguł bez nagłówka bezpośrednio w konfiguracji, bez tworzenia osobnego pliku. Jest to teraz typ domyślny.

**2**:

sing-box prawidłowo korzysta teraz z fsnotify i nie przestaje monitorować pliku docelowego po jego usunięciu lub ponownym utworzeniu przez zmianę nazwy (np. poleceniem `mv`).

Zmiana dotyczy wszystkich opcji ścieżek obsługujących ponowne wczytywanie, w tym `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` i `rule_set.path`.

#### 1.10.0-alpha.17

* Kilka chaotycznych zmian **1**
* Zmieniono nazwę elementów reguł `rule_set_ipcidr_match_source` **2**
* Dodano element `rule_set_ip_cidr_accept_empty` reguł DNS do filtrowania adresów **3**
* Zaktualizowano quic-go do wersji v0.45.1
* Poprawki i ulepszenia

**1**:

Niektóre funkcje mogą nie działać. Zachęcamy do zgłaszania wszelkich problemów z tą wersją.

**2**:

Zmieniono nazwę elementów reguł routingu i DNS z `rule_set_ipcidr_match_source` na `rule_set_ip_cidr_match_source`. Stara nazwa zostanie usunięta w sing-box 1.11.0.

**3**:

Zob. [Reguła DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Dodano opcje dostosowywania `auto-route` i `auto-redirect` **1**
* Poprawki i ulepszenia

**1**:

Zob. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) i [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Scalono pola adresowe TUN **1**
* Dodano obsługę zestawów adresów tras w automatycznym przekierowywaniu **2**

**1**:

Zob. [Migracja](/migration/#scalenie-pól-adresów-tun-tun-address-fields-are-merged).

**2**:

Nowa funkcja pozwoli automatycznie wprowadzić do zapory reguły dotyczące docelowych adresów IP w zapisie CIDR ze wskazanych zestawów reguł.

W zależności od konfiguracji ruch do wskazanych lub pozostałych celów będzie omijać trasy sing-box, co poprawi wydajność. Pozwala to np. zachować sprzętową obsługę ruchu bezpośredniego na routerze.

Zob. [route_address_set](/configuration/inbound/tun/#route_address_set) i [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Naprawiono nieprawidłową konfigurację łańcucha forward w nftables przy automatycznym przekierowywaniu
* Poprawki i ulepszenia

### 1.9.3

* Poprawki i ulepszenia

#### 1.10.0-alpha.10

* Poprawki i ulepszenia

### 1.9.2

* Poprawki i ulepszenia

#### 1.10.0-alpha.8

* Zakończono obsługę go1.18 i go1.19 **1**
* Zaktualizowano quic-go do wersji v0.45.0
* Zaktualizowano mechanizm kontroli przeciążenia BBR w Hysteria2
* Poprawki i ulepszenia

**1**:

Ze względu na trudności z utrzymaniem kodu kompilacja sing-box 1.10.0 wymaga Go w wersji co najmniej 1.20.

### 1.9.1

* Poprawki i ulepszenia

#### 1.10.0-alpha.7

* Poprawki i ulepszenia

#### 1.10.0-alpha.5

* Ulepszono automatyczne przekierowywanie **1**

**1**:

Dodano obsługę nftables i przechwytywanie zapytań DNS.

Połączenia przychodzące TUN z opcjami `auto_route` i `auto_redirect` działają teraz prawidłowo na routerach **bez dodatkowej ingerencji**.

#### 1.10.0-alpha.4

* Naprawiono automatyczne przekierowywanie **1**
* Ulepszono automatyczną konfigurację tras w Linuksie **2**

**1**:

Połączenia przychodzące TUN z opcjami `auto_route` i `auto_redirect` działają teraz prawidłowo na routerach.

**2**:

Połączenia przychodzące TUN z opcjami `auto_route` i `strict_route` działają teraz prawidłowo na routerach i serwerach, ale trzeba zaktualizować sposób korzystania z [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Przeniesiono automatyczne przekierowywanie do TUN **1**
* Poprawki i ulepszenia

**1**:

Dodano obsługę Linuksa.

Zob. [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Dodano obsługę końcowych przecinków w konfiguracji JSON
* Dodano proste automatyczne przekierowywanie na Androidzie **1**
* Dodano wykrywanie protokołu BitTorrent **2**

**1**:

Funkcja pozwala używać połączenia przychodzącego redirect w kliencie sing-box na Androida i automatycznie konfiguruje przekierowywanie ruchu TCP przez IPv4 za pomocą su.

Może to złagodzić objawy u niektórych osób z zaburzeniami obsesyjno-kompulsyjnymi, które uważają, że redirect pozwala skutecznie oszczędzać energię w porównaniu z systemowym proxy HTTP.

Zob. [Redirect](/configuration/inbound/redirect/).

**2**:

Zob. [Wykrywanie protokołu](/configuration/route/sniff/).

### 1.9.0

* Poprawki i ulepszenia

Najważniejsze zmiany od wersji 1.8

* Zmieniono działanie `domain_suffix` **1**
* Zmieniono format `process_path` w systemie Windows **2**
* Dodano elementy reguł DNS do filtrowania adresów **3**
* Dodano obsługę opcji DNS `client-subnet` **4**
* Dodano obsługę buforowania odrzuconych odpowiedzi DNS **5**
* Dodano opcje `bypass_domain` i `search_domain` systemowego proxy HTTP **6**
* Uzupełniono brakujący element `rule_set_ipcidr_match_source` w regułach DNS **7**
* Dodano obsługę zdarzeń zasilania w systemie Windows
* Pamięć podręczna transportu DNS fake-ip jest teraz zawsze wyłączona, gdy wyłączono `dns.independent_cache`
* Ulepszono obsługę skracania odpowiedzi DNS
* Zaktualizowano protokół Hysteria
* Zaktualizowano quic-go do wersji v0.43.1
* Zaktualizowano gVisor do wersji 20240422.0
* Ograniczono skutki ataków TunnelVision **8**

**1**:

Zob. [Migracja](/migration/#zmiana-zachowania-domain_suffix-domain_suffix-behavior-update).

**2**:

Zob. [Migracja](/migration/#zmiana-formatu-process_path-w-systemie-windows-process_path-format-update-on-windows).

**3**:

Nowa funkcja DNS pozwala dokładniej kierować ruch do chińskich witryn z pominięciem proxy dzięki **wyciekom DNS**. Przy korzystaniu z tej metody nie używaj nieszyfrowanego lokalnego DNS.

Zob. [Starsze pola filtrowania adresów](/configuration/dns/rule#starsze-pola-filtrowania-adresów-legacy-address-filter-fields).

Zaktualizowano [przykład konfiguracji klienta](/manual/proxy/client#omijanie-ruchu-dla-użytkowników-z-chin-traffic-bypass-usage-for-chinese-users).

**4**:

Zob. [DNS](/configuration/dns), [Serwer DNS](/configuration/dns/server) i [Reguły DNS](/configuration/dns/rule).

Dzięki tej funkcji w sytuacji opisanej w wersji `alpha.1` nie dochodzi już do wycieku zapytań DNS. W związku z tym zaktualizowano [przykład konfiguracji klienta](/manual/proxy/client#omijanie-ruchu-dla-użytkowników-z-chin-traffic-bypass-usage-for-chinese-users).

**5**:

Nowa funkcja umożliwia przechowywanie w pamięci podręcznej wyników sprawdzania [starszych pól filtrowania adresów](/configuration/dns/rule/#starsze-pola-filtrowania-adresów-legacy-address-filter-fields) do czasu ich wygaśnięcia.

**6**:

Zob. połączenie przychodzące [TUN](/configuration/inbound/tun).

**7**:

Zob. [Reguła DNS](/configuration/dns/rule/).

**8**:

Zob. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Poprawki i ulepszenia

#### 1.9.0-rc.20

* Nadano pierwszeństwo `*_route_address` przy automatycznej konfiguracji tras w Linuksie
* Naprawiono obsługę `*_route_address` przy automatycznej konfiguracji tras w systemie Darwin

#### 1.8.14

* Usunięto przyczynę błędu panic w Hysteria2
* Poprawki i ulepszenia

#### 1.9.0-rc.18

* Dodano obsługę własnych prefiksów w opcjach podsieci klienta EDNS0
* Usunięto przyczynę awarii Hysteria2
* Naprawiono uszkadzanie danych `store_rdrc`
* Zaktualizowano quic-go do wersji v0.43.1
* Poprawki i ulepszenia

#### 1.9.0-rc.16

* Ograniczono skutki ataków TunnelVision **1**
* Poprawki i ulepszenia

**1**:

Zob. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Poprawki i ulepszenia

#### 1.8.13

* Naprawiono mapowanie fake-ip
* Poprawki i ulepszenia

#### 1.9.0-rc.14

* Poprawki i ulepszenia

#### 1.9.0-rc.13

* Zaktualizowano protokół Hysteria
* Zaktualizowano quic-go do wersji v0.43.0
* Zaktualizowano gVisor do wersji 20240422.0
* Poprawki i ulepszenia

#### 1.8.12

* Udostępniliśmy oficjalne repozytoria APT i DNF **1**
* Poprawiono MTU pakietów w protokołach opartych na QUIC
* Poprawki i ulepszenia

**1**:

Repozytoria zawierają wersje stabilne i beta. Zob. <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Poprawki i ulepszenia

#### 1.8.11

* Poprawki i ulepszenia

#### 1.8.10

* Poprawki i ulepszenia

#### 1.9.0-beta.17

* Zaktualizowano `quic-go` do wersji v0.42.0
* Poprawki i ulepszenia

#### 1.9.0-beta.16

* Poprawki i ulepszenia

_Apple tymczasowo zablokowało dystrybucję przez TestFlight (być może z powodu zbyt dużej liczby wersji beta). Obecnie nie można dołączyć do testów, zainstalować aplikacji sing-box w wersji beta ani jej zaktualizować. Prosimy o cierpliwość do czasu rozwiązania problemu._

#### 1.9.0-beta.14

* Zaktualizowano gVisor do wersji 20240212.0-65-g71212d503
* Poprawki i ulepszenia

#### 1.8.9

* Poprawki i ulepszenia

#### 1.8.8

* Poprawki i ulepszenia

#### 1.9.0-beta.7

* Poprawki i ulepszenia

#### 1.9.0-beta.6

* Naprawiono elementy reguł DNS do filtrowania adresów **1**
* Naprawiono zwracanie błędnych danych przez połączenie wychodzące DNS
* Poprawki i ulepszenia

**1**:

Naprawiono błąd powodujący w pewnych sytuacjach nieprawidłowe odrzucanie reguły DNS filtrującej adresy. Jeśli korzystasz z `store_rdrc` do zapisywania wyników, rozważ wyczyszczenie pliku pamięci podręcznej.

#### 1.8.7

* Poprawki i ulepszenia

#### 1.9.0-alpha.15

* Poprawki i ulepszenia

#### 1.9.0-alpha.14

* Ulepszono obsługę skracania odpowiedzi DNS
* Poprawki i ulepszenia

#### 1.9.0-alpha.13

* Poprawki i ulepszenia

#### 1.8.6

* Poprawki i ulepszenia

#### 1.9.0-alpha.12

* Dodano obsługę zdarzeń zasilania w systemie Windows
* Pamięć podręczna transportu DNS fake-ip jest teraz zawsze wyłączona, gdy wyłączono `dns.independent_cache`
* Poprawki i ulepszenia

#### 1.9.0-alpha.11

* Uzupełniono brakujący element `rule_set_ipcidr_match_source` w regułach DNS **1**
* Poprawki i ulepszenia

**1**:

Zob. [Reguła DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Dodano opcje `bypass_domain` i `search_domain` systemowego proxy HTTP **1**
* Poprawki i ulepszenia

**1**:

Zob. połączenie przychodzące [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Dodano obsługę buforowania odrzuconych odpowiedzi DNS **1**
* Poprawki i ulepszenia

**1**:

Nowa funkcja umożliwia przechowywanie w pamięci podręcznej wyników sprawdzania [starszych pól filtrowania adresów](/configuration/dns/rule/#starsze-pola-filtrowania-adresów-legacy-address-filter-fields) do czasu ich wygaśnięcia.

#### 1.9.0-alpha.7

* Zaktualizowano gVisor do wersji 20240206.0
* Poprawki i ulepszenia

#### 1.9.0-alpha.6

* Poprawki i ulepszenia

#### 1.9.0-alpha.3

* Zaktualizowano `quic-go` do wersji v0.41.0
* Poprawki i ulepszenia

#### 1.9.0-alpha.2

* Dodano obsługę opcji DNS `client-subnet` **1**
* Poprawki i ulepszenia

**1**:

Zob. [DNS](/configuration/dns), [Serwer DNS](/configuration/dns/server) i [Reguły DNS](/configuration/dns/rule).

Dzięki tej funkcji w sytuacji opisanej w wersji `alpha.1` nie dochodzi już do wycieku zapytań DNS. W związku z tym zaktualizowano [przykład konfiguracji klienta](/manual/proxy/client#omijanie-ruchu-dla-użytkowników-z-chin-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Zmieniono działanie `domain_suffix` **1**
* Zmieniono format `process_path` w systemie Windows **2**
* Dodano elementy reguł DNS do filtrowania adresów **3**

**1**:

Zob. [Migracja](/migration/#zmiana-zachowania-domain_suffix-domain_suffix-behavior-update).

**2**:

Zob. [Migracja](/migration/#zmiana-formatu-process_path-w-systemie-windows-process_path-format-update-on-windows).

**3**:

Nowa funkcja DNS pozwala dokładniej kierować ruch do chińskich witryn z pominięciem proxy dzięki **wyciekom DNS**. Przy korzystaniu z tej metody nie używaj nieszyfrowanego lokalnego DNS.

Zob. [Starsze pola filtrowania adresów](/configuration/dns/rule#starsze-pola-filtrowania-adresów-legacy-address-filter-fields).

Zaktualizowano [przykład konfiguracji klienta](/manual/proxy/client#omijanie-ruchu-dla-użytkowników-z-chin-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Poprawki i ulepszenia

#### 1.8.4

* Poprawki i ulepszenia

#### 1.8.2

* Poprawki i ulepszenia

#### 1.8.1

* Poprawki i ulepszenia

### 1.8.0

* Poprawki i ulepszenia

Najważniejsze zmiany od wersji 1.7

* Przeniesiono ustawienia pliku pamięci podręcznej z Clash API do osobnych opcji **1**
* Wprowadzono [zestawy reguł](/configuration/rule-set/) **2**
* Dodano polecenia `sing-box geoip`, `sing-box geosite` i `sing-box rule-set` **3**
* Umożliwiono zagnieżdżanie reguł logicznych **4**
* Wyodrębniono reguły `source_ip_is_private` i `ip_is_private` **5**
* Dodano kontekst do komunikatów o błędach dekodowania JSON **6**
* Wprowadzono odrzucanie wewnętrznych zapytań fake-ip **7**
* Dodano obsługę GSO w TUN i interfejsie systemowym WireGuard **8**
* Dodano opcję `idle_timeout` w połączeniu wychodzącym URLTest **9**
* Dodano prosty mechanizm wykrywania pętli zwrotnej
* Zoptymalizowano zużycie pamięci przez bezczynne połączenia
* Zaktualizowano uTLS do wersji 1.5.4 **10**
* Zaktualizowano zależności **11**

**1**:

Zob. [Plik pamięci podręcznej](/configuration/experimental/cache-file/) i [Migracja](/migration/#migracja-pliku-pamięci-podręcznej-z-clash-api-do-niezależnych-opcji-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Zestawy reguł to niezależne zbiory reguł, które można skompilować do postaci binarnej w celu zwiększenia wydajności. W porównaniu ze starszymi zasobami GeoIP i Geosite mogą zawierać więcej typów reguł, szybciej się wczytują, zużywają mniej pamięci i mogą się automatycznie aktualizować.

Zob. [Routing#rule_set](/configuration/route/#rule_set), [Reguła routingu](/configuration/route/rule/), [Reguła DNS](/configuration/dns/rule/), [Zestaw reguł](/configuration/rule-set/), [Format źródłowy](/configuration/rule-set/source-format/) i [Reguła bez nagłówka](/configuration/rule-set/headless-rule/).

Instrukcje migracji zasobów GEO znajdziesz w sekcjach [Migracja GeoIP do zestawów reguł](/migration/#migracja-geoip-do-zestawów-reguł-migrate-geoip-to-rule-sets) i [Migracja Geosite do zestawów reguł](/migration/#migracja-geosite-do-zestawów-reguł-migrate-geosite-to-rule-sets).

**3**:

Nowe polecenia umożliwiają zarządzanie zasobami GeoIP, Geosite i zestawami reguł oraz ułatwiają migrację zasobów GEO do zestawów reguł.

**4**:

W regułach routingu, regułach DNS i nowych regułach bez nagłówka można teraz zagnieżdżać reguły logiczne w innych regułach logicznych.

**5**:

Kraj `private` nigdy nie istniał w GeoIP. Jego obsługę zaimplementowano wewnętrznie w V2Ray. Po oznaczeniu GeoIP jako przestarzałego wyodrębniliśmy tę regułę. Zob. [Migracja](/migration/#migracja-geoip-do-zestawów-reguł-migrate-geoip-to-rule-sets).

**6**:

Komunikaty o błędach analizy JSON zawierają teraz ścieżkę do bieżącego klucza. Zmiana działa tylko w kompilacjach z Go 1.21 lub nowszym.

**7**:

Wszystkie wewnętrzne zapytania DNS pomijają teraz reguły DNS z polem `server` wskazującym serwer typu `fakeip`. Serwer typu `fakeip` nie może już być domyślnym serwerem DNS.

Zmiana ma uniemożliwić nieprawidłowe użycie i zasadniczo nie wymaga żadnych działań.

**8**:

Zob. połączenie przychodzące [TUN](/configuration/inbound/tun/) i połączenie wychodzące [WireGuard](/configuration/outbound/wireguard/).

**9**:

Po określonym czasie bezczynności URLTest zaplanowane pomiary opóźnienia zostaną wstrzymane.

**10**:

Dodano kilka nowych [odcisków](/configuration/shared/tls#utls). Od tego wydania uTLS wymaga też Go w wersji co najmniej 1.20.

**11**:

Zaktualizowano `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` i `wireguard-go` do najnowszych wersji, `quic-go` do wersji `0.40.1`, a `gvisor` do wersji `20231204.0`

#### 1.8.0-rc.11

* Poprawki i ulepszenia

#### 1.7.8

* Poprawki i ulepszenia

#### 1.8.0-rc.10

* Poprawki i ulepszenia

#### 1.7.7

* Poprawiono weryfikację `path` w transporcie V2Ray **1**
* Poprawki i ulepszenia

**1**:

Zob. [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Poprawki i ulepszenia

#### 1.8.0-rc.3

* Poprawiono weryfikację `path` w transporcie V2Ray **1**
* Poprawki i ulepszenia

**1**:

Zob. [Transport V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Poprawki i ulepszenia

#### 1.8.0-rc.1

* Poprawki i ulepszenia

#### 1.8.0-beta.9

* Dodano prosty mechanizm wykrywania pętli zwrotnej
* Poprawki i ulepszenia

#### 1.7.5

* Poprawki i ulepszenia

#### 1.8.0-alpha.17

* Dodano obsługę GSO w TUN i interfejsie systemowym WireGuard **1**
* Zaktualizowano uTLS do wersji 1.5.4 **2**
* Zaktualizowano zależności **3**
* Poprawki i ulepszenia

**1**:

Zob. połączenie przychodzące [TUN](/configuration/inbound/tun/) i połączenie wychodzące [WireGuard](/configuration/outbound/wireguard/).

**2**:

Dodano kilka nowych [odcisków](/configuration/shared/tls#utls). Od tego wydania uTLS wymaga też Go w wersji co najmniej 1.20.

**3**:

Zaktualizowano `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` i `wireguard-go` do najnowszych wersji, a `gvisor` do wersji `20231204.0`

Coś może przestać działać. Powodzenia!

#### 1.7.4

* Poprawki i ulepszenia

_Ze względu na długi czas oczekiwania publikujemy tę wersję przed zatwierdzeniem jej w App Store przez Apple. Aktualizacje na platformach Apple pojawią się z opóźnieniem._

#### 1.8.0-alpha.16

* Poprawki i ulepszenia

#### 1.8.0-alpha.15

* Kilka chaotycznych zmian **1**
* Poprawki i ulepszenia

**1**:

Zmiana ma ograniczyć zużycie pamięci przez bezczynne połączenia i może mieć wpływ na poniższe protokoły.

| Protokół | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Serwer proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksowanie | ✗ | ✓ |
| Zwykły TLS (Trojan/VLESS bez dodatkowych podprotokołów) | ✓ | /                |
| Pozostałe protokoły | ✗ | ✗ |

Jednocześnie każda z dotychczasowych funkcji może przestać działać. Zachęcamy do zgłaszania wszelkich problemów z tą wersją.

#### 1.8.0-alpha.13

* Poprawki i ulepszenia

#### 1.8.0-alpha.10

* Dodano opcję `idle_timeout` w połączeniu wychodzącym URLTest **1**
* Poprawki i ulepszenia

**1**:

Po określonym czasie bezczynności URLTest zaplanowane pomiary opóźnienia zostaną wstrzymane.

#### 1.7.2

* Poprawki i ulepszenia

#### 1.8.0-alpha.8

* Dodano kontekst do komunikatów o błędach dekodowania JSON **1**
* Wprowadzono odrzucanie wewnętrznych zapytań fake-ip **2**
* Poprawki i ulepszenia

**1**:

Komunikaty o błędach analizy JSON zawierają teraz ścieżkę do bieżącego klucza. Zmiana działa tylko w kompilacjach z Go 1.21 lub nowszym.

**2**:

Wszystkie wewnętrzne zapytania DNS pomijają teraz reguły DNS z polem `server` wskazującym serwer typu `fakeip`. Serwer typu `fakeip` nie może już być domyślnym serwerem DNS.

Zmiana ma uniemożliwić nieprawidłowe użycie i zasadniczo nie wymaga żadnych działań.

#### 1.8.0-alpha.7

* Poprawki i ulepszenia

#### 1.7.1

* Poprawki i ulepszenia

#### 1.8.0-alpha.6

* Poprawiono logikę dopasowywania zestawów reguł **1**
* Poprawki i ulepszenia

**1**:

Reguły z elementu `rule_set` można teraz traktować logicznie jako scalone z regułą korzystającą z zestawów reguł. Nie muszą już ściśle podlegać logice operatora AND.

#### 1.8.0-alpha.5

* Wprowadzono równoległą inicjalizację zestawów reguł
* Wyodrębniono reguły `source_ip_is_private` i `ip_is_private` **1**

**1**:

Kraj `private` nigdy nie istniał w GeoIP. Jego obsługę zaimplementowano wewnętrznie w V2Ray. Po oznaczeniu GeoIP jako przestarzałego wyodrębniliśmy tę regułę. Zob. [Migracja](/migration/#migracja-geoip-do-zestawów-reguł-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Przeniesiono ustawienia pliku pamięci podręcznej z Clash API do osobnych opcji **1**
* Wprowadzono [zestawy reguł](/configuration/rule-set/) **2**
* Dodano polecenia `sing-box geoip`, `sing-box geosite` i `sing-box rule-set` **3**
* Umożliwiono zagnieżdżanie reguł logicznych **4**

**1**:

Zob. [Plik pamięci podręcznej](/configuration/experimental/cache-file/) i [Migracja](/migration/#migracja-pliku-pamięci-podręcznej-z-clash-api-do-niezależnych-opcji-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Zestawy reguł to niezależne zbiory reguł, które można skompilować do postaci binarnej w celu zwiększenia wydajności. W porównaniu ze starszymi zasobami GeoIP i Geosite mogą zawierać więcej typów reguł, szybciej się wczytują, zużywają mniej pamięci i mogą się automatycznie aktualizować.

Zob. [Routing#rule_set](/configuration/route/#rule_set), [Reguła routingu](/configuration/route/rule/), [Reguła DNS](/configuration/dns/rule/), [Zestaw reguł](/configuration/rule-set/), [Format źródłowy](/configuration/rule-set/source-format/) i [Reguła bez nagłówka](/configuration/rule-set/headless-rule/).

Instrukcje migracji zasobów GEO znajdziesz w sekcjach [Migracja GeoIP do zestawów reguł](/migration/#migracja-geoip-do-zestawów-reguł-migrate-geoip-to-rule-sets) i [Migracja Geosite do zestawów reguł](/migration/#migracja-geosite-do-zestawów-reguł-migrate-geosite-to-rule-sets).

**3**:

Nowe polecenia umożliwiają zarządzanie zasobami GeoIP, Geosite i zestawami reguł oraz ułatwiają migrację zasobów GEO do zestawów reguł.

**4**:

W regułach routingu, regułach DNS i nowych regułach bez nagłówka można teraz zagnieżdżać reguły logiczne w innych regułach logicznych.

### 1.7.0

* Poprawki i ulepszenia

Najważniejsze zmiany od wersji 1.6

* Dodano [obsługę wykluczania tras](/configuration/inbound/tun/) w połączeniu przychodzącym TUN
* Dodano [opcję nasłuchiwania połączeń przychodzących](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Dodano obsługę [transportu HTTPUpgrade w V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Przeniesiono serwery multipleksowania i UoT do połączeń przychodzących **3**
* Dodano obsługę TCP Brutal w multipleksowaniu **4**
* Dodano reguły routingu i DNS `wifi_ssid` i `wifi_bssid` **5**
* Zaktualizowano quic-go do wersji v0.40.0
* Zaktualizowano gVisor do wersji 20231113.0

**1**:

Po włączeniu tej opcji odpowiedzi na żądania proxy UDP kierowane do domeny będą zawierały oryginalny adres z pakietu zamiast przypisanej domeny.

Opcja zapewnia zgodność z takimi klientami jak Surge, które nie obsługują odbierania pakietów UDP z adresami domenowymi.

**2**:

Wprowadzono w V2Ray 5.10.0.

Nowy transport HTTPUpgrade jest wydajniejszy od WebSocket i lepiej nadaje się do nadużywania sieci CDN.

**3**:

Od wersji 1.7.0 multipleksowanie nie jest już domyślnie włączone. Trzeba je jawnie włączyć w opcjach połączenia przychodzącego.

**4**

Algorytm kontroli przeciążenia Hysteria Brutal w TCP. Na serwerze z Linuksem trzeba zainstalować moduł jądra. Szczegóły znajdziesz w sekcji [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Funkcja jest obsługiwana tylko w klientach graficznych na Androida i platformy Apple.

#### 1.7.0-rc.3

* Poprawki i ulepszenia

#### 1.6.7

* W samodzielnym kliencie graficznym dla macOS dodano przycisk odinstalowywania rozszerzenia systemowego
* Uzupełniono brakujący kontekst użytkownika UDP w połączeniach przychodzących TUIC i Hysteria2
* Poprawki i ulepszenia

#### 1.7.0-rc.2

* Uzupełniono brakujący kontekst użytkownika UDP w połączeniach przychodzących TUIC i Hysteria2
* W samodzielnym kliencie graficznym dla macOS dodano przycisk odinstalowywania rozszerzenia systemowego

#### 1.6.6

* Poprawki i ulepszenia

#### 1.7.0-rc.1

* Poprawki i ulepszenia

#### 1.7.0-beta.5

* Zaktualizowano gVisor do wersji 20231113.0
* Poprawki i ulepszenia

#### 1.7.0-beta.4

* Dodano reguły routingu i DNS `wifi_ssid` i `wifi_bssid` **1**
* Poprawki i ulepszenia

**1**:

Funkcja jest obsługiwana tylko w klientach graficznych na Androida i platformy Apple.

#### 1.7.0-beta.3

* Naprawiono nieprawidłowe resetowanie zerowej wartości TTL
* Poprawki i ulepszenia

#### 1.6.5

* Usunięto przyczynę awarii po nieudanym uwierzytelnieniu połączenia przychodzącego TUIC
* Poprawki i ulepszenia

#### 1.7.0-beta.2

* Usunięto przyczynę awarii po nieudanym uwierzytelnieniu połączenia przychodzącego TUIC
* Zaktualizowano quic-go do wersji v0.40.0
* Poprawki i ulepszenia

#### 1.6.4

* Poprawki i ulepszenia

#### 1.7.0-beta.1

* Poprawki i ulepszenia

#### 1.6.3

* Naprawiono automatyczną aktualizację profili w systemach iOS i Android
* Poprawki i ulepszenia

#### 1.7.0-alpha.11

* Naprawiono automatyczną aktualizację profili w systemach iOS i Android
* Poprawki i ulepszenia

#### 1.7.0-alpha.10

* Naprawiono współpracę tcp-brutal z TLS
* Naprawiono błąd, przez który klient na Androida czasami się nie zamykał
* Poprawki i ulepszenia

#### 1.6.2

* Poprawki i ulepszenia

#### 1.6.1

* Nasz [klient na Androida](/clients/android/) jest już dostępny w Sklepie Google Play ▶️
* Poprawki i ulepszenia

#### 1.7.0-alpha.6

* Poprawki i ulepszenia

#### 1.7.0-alpha.4

* Przeniesiono serwery multipleksowania i UoT do połączeń przychodzących **1**
* Dodano obsługę TCP Brutal w multipleksowaniu **2**

**1**:

Od wersji 1.7.0 multipleksowanie nie jest już domyślnie włączone. Trzeba je jawnie włączyć w opcjach połączenia przychodzącego.

**2**

Algorytm kontroli przeciążenia Hysteria Brutal w TCP. Na serwerze z Linuksem trzeba zainstalować moduł jądra. Szczegóły znajdziesz w sekcji [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Dodano obsługę [transportu HTTPUpgrade w V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Poprawki i ulepszenia

**1**:

Wprowadzono w V2Ray 5.10.0.

Nowy transport HTTPUpgrade jest wydajniejszy od WebSocket i lepiej nadaje się do nadużywania sieci CDN.

### 1.6.0

* Poprawki i ulepszenia

Najważniejsze zmiany od wersji 1.5

* Nasz [klient na Apple tvOS](/clients/apple/) jest już dostępny w App Store 🍎
* Zaktualizowano mechanizm kontroli przeciążenia BBR w TUIC i Hysteria2 **1**
* Zaktualizowano mechanizm kontroli przeciążenia Brutal w Hysteria2
* Dodano opcję `brutal_debug` w Hysteria2
* Zaktualizowano starszą wersję protokołu Hysteria **2**
* Dodano polecenie generowania pary kluczy i certyfikatu TLS z podpisem własnym
* Zgodnie z zapowiedzią usunięto [przestarzałe funkcje](/deprecated/)

**1**:

Żadna z istniejących implementacji mechanizmu kontroli przeciążenia BBR w Go nie przeszła przeglądu kodu ani testów jednostkowych. Ta aktualizacja ma usunąć problemy z wielokrotnym wysyłaniem danych w starej implementacji i może wprowadzić nowe błędy.

**2**

Po konsultacjach z pierwotnym autorem dostosowano mechanizm kontroli przeciążenia Brutal i parametry protokołu QUIC w starszym protokole (Hysteria 1) do Hysteria 2

#### 1.7.0-alpha.2

* Naprawiono błędy wprowadzone w wersji 1.7.0-alpha.1

#### 1.7.0-alpha.1

* Dodano [obsługę wykluczania tras](/configuration/inbound/tun/) w połączeniu przychodzącym TUN
* Dodano [opcję nasłuchiwania połączeń przychodzących](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Poprawki i ulepszenia

**1**:

Po włączeniu tej opcji odpowiedzi na żądania proxy UDP kierowane do domeny będą zawierały oryginalny adres z pakietu zamiast przypisanej domeny.

Opcja zapewnia zgodność z takimi klientami jak Surge, które nie obsługują odbierania pakietów UDP z adresami domenowymi.

#### 1.5.5

* Naprawiono obsługę IPv6 przez `auto_route` w Linuksie **1**
* Dodano kompilacje dla starszych wersji systemów Windows i macOS **2**
* Poprawki i ulepszenia

**1**:

Gdy opcja `auto_route` jest włączona, a `strict_route` wyłączona, urządzenie jest teraz dostępne z zewnętrznych adresów IPv6.

**2**:

Do kompilacji użyto Go 1.20, ostatniej wersji działającej w systemach Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra i macOS 10.14 Mojave.

#### 1.6.0-rc.4

* Poprawki i ulepszenia

#### 1.6.0-rc.1

* Dodano kompilacje dla starszych wersji systemów Windows i macOS **1**
* Poprawki i ulepszenia

**1**:

Do kompilacji użyto Go 1.20, ostatniej wersji działającej w systemach Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra i macOS 10.14 Mojave.

#### 1.6.0-beta.4

* Naprawiono obsługę IPv6 przez `auto_route` w Linuksie **1**
* Poprawki i ulepszenia

**1**:

Gdy opcja `auto_route` jest włączona, a `strict_route` wyłączona, urządzenie jest teraz dostępne z zewnętrznych adresów IPv6.

#### 1.5.4

* Usunięto przyczynę awarii pamięci podręcznej Clash na urządzeniach arm32
* Poprawki i ulepszenia

#### 1.6.0-beta.3

* Zaktualizowano starszą wersję protokołu Hysteria **1**
* Poprawki i ulepszenia

**1**

Po konsultacjach z pierwotnym autorem dostosowano mechanizm kontroli przeciążenia Brutal i parametry protokołu QUIC w starszym protokole (Hysteria 1) do Hysteria 2

#### 1.6.0-beta.2

* Dodano polecenie generowania pary kluczy i certyfikatu TLS z podpisem własnym
* Zaktualizowano mechanizm kontroli przeciążenia Brutal w Hysteria2
* Usunięto przyczynę awarii pamięci podręcznej Clash na urządzeniach arm32
* Zaktualizowano golang.org/x/net do wersji v0.17.0
* Poprawki i ulepszenia

#### 1.6.0-beta.3

* Zaktualizowano starszą wersję protokołu Hysteria **1**
* Poprawki i ulepszenia

**1**

Po konsultacjach z pierwotnym autorem dostosowano mechanizm kontroli przeciążenia Brutal i parametry protokołu QUIC w starszym protokole (Hysteria 1) do Hysteria 2

#### 1.6.0-beta.2

* Dodano polecenie generowania pary kluczy i certyfikatu TLS z podpisem własnym
* Zaktualizowano mechanizm kontroli przeciążenia Brutal w Hysteria2
* Usunięto przyczynę awarii pamięci podręcznej Clash na urządzeniach arm32
* Zaktualizowano golang.org/x/net do wersji v0.17.0
* Poprawki i ulepszenia

#### 1.5.3

* Przywrócono zgodność z Androidem 14
* Poprawki i ulepszenia

#### 1.6.0-beta.1

* Poprawki i ulepszenia

#### 1.6.0-alpha.5

* Przywrócono zgodność z Androidem 14
* Zaktualizowano mechanizm kontroli przeciążenia BBR w TUIC i Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

Żadna z istniejących implementacji mechanizmu kontroli przeciążenia BBR w Go nie przeszła przeglądu kodu ani testów jednostkowych. Ta aktualizacja ma usunąć wyciek pamięci w nowej implementacji wprowadzonej w wersji 1.6.0-alpha.1 i może wprowadzić nowe błędy.

#### 1.6.0-alpha.4

* Dodano opcję `brutal_debug` w Hysteria2
* Poprawki i ulepszenia

#### 1.5.2

* Nasz [klient na Apple tvOS](/clients/apple/) jest już dostępny w App Store 🍎
* Poprawki i ulepszenia

#### 1.6.0-alpha.3

* Poprawki i ulepszenia

#### 1.6.0-alpha.2

* Poprawki i ulepszenia

#### 1.5.1

* Poprawki i ulepszenia

#### 1.6.0-alpha.1

* Zaktualizowano mechanizm kontroli przeciążenia BBR w TUIC i Hysteria2 **1**
* Zaktualizowano quic-go do wersji v0.39.0
* Zaktualizowano gVisor do wersji 20230814.0
* Zgodnie z zapowiedzią usunięto [przestarzałe funkcje](/deprecated/)
* Poprawki i ulepszenia

**1**:

Żadna z istniejących implementacji mechanizmu kontroli przeciążenia BBR w Go nie przeszła przeglądu kodu ani testów jednostkowych. Ta aktualizacja ma usunąć problemy z wielokrotnym wysyłaniem danych w starej implementacji i może wprowadzić nowe błędy.

### 1.5.0

* Poprawki i ulepszenia

Najważniejsze zmiany od wersji 1.4

* Dodano obsługę [serwera ECH](/configuration/shared/tls/) w TLS
* Ulepszono konfigurację klienta TLS ECH
* Dodano generator par kluczy TLS ECH **1**
* Dodano obsługę TLS ECH w protokołach opartych na QUIC **2**
* Dodano obsługę KDE w opcji `set_system_proxy` połączenia przychodzącego HTTP
* Dodano obsługę protokołu Hysteria2 **3**
* Dodano opcję `interrupt_exist_connections` w połączeniach wychodzących `Selector` i `URLTest` **4**
* Dodano obsługę wyzwania DNS-01 przy wystawianiu certyfikatów TLS przez ACME **5**
* Dodano polecenie `merge` **6**
* Oznaczono [przestarzałe funkcje](/deprecated/)

**1**:

Użyj polecenia `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Obsługiwane są wszystkie połączenia przychodzące i wychodzące, w tym `Naiveproxy`, `Hysteria[/2]`, `TUIC` i `V2ray QUIC transport`.

**3**:

Zob. [Połączenie przychodzące Hysteria2](/configuration/inbound/hysteria2/) i [Połączenie wychodzące Hysteria2](/configuration/outbound/hysteria2/)

Opis protokołu znajdziesz na stronie [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Przerywa istniejące połączenia po zmianie wybranego połączenia wychodzącego.

Ustawienie dotyczy tylko połączeń przychodzących. Połączenia wewnętrzne są zawsze przerywane.

**5**:

Obsługiwane są tylko `Alibaba Cloud DNS` i `Cloudflare`. Zob. [Pola ACME](/configuration/shared/tls#pola-acme-acme-fields) i [Pola wyzwania DNS01](/configuration/shared/dns01_challenge/).

**6**:

Polecenie to odczytuje też zasoby wskazane przez ścieżki w pliku konfiguracyjnym, np. certyfikaty TLS lub klucze prywatne SSH, i osadza ich zawartość bezpośrednio w konfiguracji.

#### 1.5.0-rc.6

* Poprawki i ulepszenia

#### 1.4.6

* Poprawki i ulepszenia

#### 1.5.0-rc.5

* Usunięto lukę w uwierzytelnianiu połączeń przychodzących SOCKS5
* Poprawki i ulepszenia

**Komunikat bezpieczeństwa**

Ta aktualizacja usuwa lukę w uwierzytelnianiu połączeń przychodzących SOCKS w sing-box. Umożliwia ona atakującemu ominięcie uwierzytelniania użytkowników za pomocą specjalnie przygotowanych żądań. Wszystkim użytkownikom, którzy udostępniają serwery SOCKS z uwierzytelnianiem użytkowników w niezabezpieczonym środowisku, zalecamy natychmiastową aktualizację.

#### 1.4.5

* Usunięto lukę w uwierzytelnianiu połączeń przychodzących SOCKS5
* Poprawki i ulepszenia

**Komunikat bezpieczeństwa**

Ta aktualizacja usuwa lukę w uwierzytelnianiu połączeń przychodzących SOCKS w sing-box. Umożliwia ona atakującemu ominięcie uwierzytelniania użytkowników za pomocą specjalnie przygotowanych żądań. Wszystkim użytkownikom, którzy udostępniają serwery SOCKS z uwierzytelnianiem użytkowników w niezabezpieczonym środowisku, zalecamy natychmiastową aktualizację.

#### 1.5.0-rc.3

* Poprawki i ulepszenia

#### 1.5.0-beta.12

* Dodano polecenie `merge` **1**
* Poprawki i ulepszenia

**1**:

Polecenie to odczytuje też zasoby wskazane przez ścieżki w pliku konfiguracyjnym, np. certyfikaty TLS lub klucze prywatne SSH, i osadza ich zawartość bezpośrednio w konfiguracji.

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

* Dodano obsługę wyzwania DNS-01 przy wystawianiu certyfikatów TLS przez ACME **1**
* Poprawki i ulepszenia

**1**:

Obsługiwane są tylko `Alibaba Cloud DNS` i `Cloudflare`. Zob. [Pola ACME](/configuration/shared/tls#pola-acme-acme-fields) i [Pola wyzwania DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Dodano opcję `interrupt_exist_connections` w połączeniach wychodzących `Selector` i `URLTest` **1**
* Poprawki i ulepszenia

**1**:

Przerywa istniejące połączenia po zmianie wybranego połączenia wychodzącego.

Ustawienie dotyczy tylko połączeń przychodzących. Połączenia wewnętrzne są zawsze przerywane.

#### 1.4.3

* Poprawki i ulepszenia

#### 1.5.0-beta.8

* Poprawki i ulepszenia

#### 1.4.2

* Poprawki i ulepszenia

#### 1.5.0-beta.6

* Rozwiązano problemy ze zgodnością z oficjalnym serwerem i klientem Hysteria2
* Poprawki i ulepszenia
* Oznaczono [przestarzałe funkcje](/deprecated/)

#### 1.5.0-beta.3

* Poprawki i ulepszenia
* Zaktualizowano dokumentację Hysteria2 **1**

**1**:

Dodano uwagi o problemach ze zgodnością z oficjalnym serwerem i klientem Hysteria2 przy ustawieniu `fastOpen=false` lub MTU dla UDP większym lub równym 1200.

#### 1.5.0-beta.2

* Dodano obsługę protokołu Hysteria2 **1**
* Poprawki i ulepszenia

**1**:

Zob. [Połączenie przychodzące Hysteria2](/configuration/inbound/hysteria2/) i [Połączenie wychodzące Hysteria2](/configuration/outbound/hysteria2/)

Opis protokołu znajdziesz na stronie [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Dodano obsługę [serwera ECH](/configuration/shared/tls/) w TLS
* Ulepszono konfigurację klienta TLS ECH
* Dodano generator par kluczy TLS ECH **1**
* Dodano obsługę TLS ECH w protokołach opartych na QUIC **2**
* Dodano obsługę KDE w opcji `set_system_proxy` połączenia przychodzącego HTTP

**1**:

Użyj polecenia `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Obsługiwane są wszystkie połączenia przychodzące i wychodzące, w tym `Naiveproxy`, `Hysteria`, `TUIC` i `V2ray QUIC transport`.

#### 1.4.1

* Poprawki i ulepszenia

### 1.4.0

* Naprawiono błędy i zaktualizowano zależności

Najważniejsze zmiany od wersji 1.3

* Dodano obsługę TUIC **1**
* Dodano opcję `udp_over_stream` w kliencie TUIC **2**
* Dodano obsługę MultiPath TCP **3**
* Dodano opcje `include_interface` i `exclude_interface` w połączeniu przychodzącym TUN
* Wprowadzono wstrzymywanie zadań cyklicznych przy braku sieci lub bezczynności urządzenia
* Ulepszono klienty na Androida i platformy Apple

*1*:

Zob. [Połączenie przychodzące TUIC](/configuration/inbound/tuic/) i [Połączenie wychodzące TUIC](/configuration/outbound/tuic/)

**2**:

To adaptacja [protokołu UDP przez TCP](/configuration/shared/udp-over-tcp/) do TUIC. Zapewnia niedostępny w samym TUIC tryb przekazywania ruchu UDP przez strumienie QUIC. Ponieważ jest to dodatkowy protokół, jako serwera trzeba użyć sing-box lub innego zgodnego z nim programu.

Tryb ten nie daje korzyści w typowych zastosowaniach proxy UDP. Należy go używać wyłącznie do przekazywania ruchu strumieniowego UDP (głównie strumieni QUIC).

*3*:

Wymaga kompilacji sing-box przy użyciu Go 1.21.

#### 1.4.0-rc.3

* Poprawki i ulepszenia

#### 1.4.0-rc.2

* Poprawki i ulepszenia

#### 1.4.0-rc.1

* Naprawiono obsługę UDP w TUIC

#### 1.4.0-beta.6

* Dodano opcję `udp_over_stream` w kliencie TUIC **1**
* Dodano opcje `include_interface` i `exclude_interface` w połączeniu przychodzącym TUN
* Poprawki i ulepszenia

**1**:

To adaptacja [protokołu UDP przez TCP](/configuration/shared/udp-over-tcp/) do TUIC. Zapewnia niedostępny w samym TUIC tryb przekazywania ruchu UDP przez strumienie QUIC. Ponieważ jest to dodatkowy protokół, jako serwera trzeba użyć sing-box lub innego zgodnego z nim programu.

Tryb ten nie daje korzyści w typowych zastosowaniach proxy UDP. Należy go używać wyłącznie do przekazywania ruchu strumieniowego UDP (głównie strumieni QUIC).

#### 1.4.0-beta.5

* Poprawki i ulepszenia

#### 1.4.0-beta.4

* Klienty graficzne zapamiętują teraz stan rozwinięcia grup
* Poprawki i ulepszenia

#### 1.4.0-beta.3

* Poprawki i ulepszenia

#### 1.4.0-beta.2

* Dodano obsługę MultiPath TCP **1**
* Ze względu na zmiany w zależnościach zakończono obsługę QUIC w Go 1.18 i 1.19
* Poprawki i ulepszenia

*1*:

Wymaga kompilacji sing-box przy użyciu Go 1.21.

#### 1.4.0-beta.1

* Dodano obsługę TUIC **1**
* Wprowadzono wstrzymywanie zadań cyklicznych przy braku sieci lub bezczynności urządzenia
* Poprawki i ulepszenia

*1*:

Zob. [Połączenie przychodzące TUIC](/configuration/inbound/tuic/) i [Połączenie wychodzące TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Poprawki i ulepszenia

#### 1.3.5

* Poprawki i ulepszenia
* Wprowadzono nasze aplikacje klienckie na [Apple tvOS](/clients/apple/) **1**
* W kliencie na Androida dodano ustawienia proxy dla poszczególnych aplikacji i obsługę wyzwalaczy instalacji oraz aktualizacji aplikacji
* Dodano możliwość udostępniania profili w klientach na Androida, iOS i macOS

**1**:

Ze względu na wymóg korzystania z tvOS 17 aplikacji nie można na razie zgłosić do App Store. Można ją pobrać tylko przez TestFlight.

#### 1.3.4

* Poprawki i ulepszenia
* Jesteśmy już w [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) i zawsze będziemy dostępni bezpłatnie! Ze względu na bardziej rygorystyczną i dłuższą weryfikację wydania w sklepie będą się pojawiać z opóźnieniem.
* Przygotowaliśmy samodzielną wersję klienta dla macOS (pierwotne rozszerzenie aplikacji wymaga dystrybucji przez App Store). Możesz ją pobrać jako plik SFM-version-universal.zip dołączony do wydania.

#### 1.3.3

* Poprawki i ulepszenia

#### 1.3.1-rc.1

* Naprawiono błędy i zaktualizowano zależności

#### 1.3.1-beta.3

* Wprowadzono nasze nowe aplikacje klienckie na [iOS](/clients/apple/) i [macOS](/clients/apple/) **1**
* Poprawki i ulepszenia

**1**:

Poprzedni link do TestFlight i stara aplikacja nie są już ważne.

#### 1.3.1-beta.2

* Naprawiono błędy i zaktualizowano zależności

#### 1.3.1-beta.1

* Poprawki i ulepszenia

### 1.3.0

* Naprawiono błędy i zaktualizowano zależności

Najważniejsze zmiany od wersji 1.2

* Dodano obsługę [FakeIP](/configuration/dns/fakeip/) **1**
* Ulepszono multipleksowanie **2**
* Dodano obsługę [odwrotnego mapowania DNS](/configuration/dns#reverse_mapping)
* Dodano akcję reguł DNS `rewrite_ttl`
* Dodano opcję `store_fakeip` w Clash API
* Dodano obsługę wielu węzłów równorzędnych w połączeniu wychodzącym [WireGuard](/configuration/outbound/wireguard#peers)
* Dodano wykrywanie pętli zwrotnej
* Zapewniono zgodność Clash API z API Clash.Meta
* Gdy wskazany katalog `external_ui` w Clash jest pusty, domyślnie pobierany jest Yacd-meta
* Dodano opcje ścieżki i nagłówków w połączeniu wychodzącym HTTP
* Po zmianie sieci URLTest ponownie przeprowadza test
* Naprawiono stos TUN `system` w systemie iOS
* Naprawiono monitorowanie sieci w systemach Android i iOS
* Zaktualizowano protokoły VLESS i XUDP
* Umożliwiono współpracę splice z systemami statystyk ruchu, takimi jak Clash API
* Znacznie zmniejszono zużycie pamięci przez bezczynne połączenia
* Ulepszono buforowanie DNS
* Dodano [opcję](/configuration/dns#independent_cache) `independent_cache` w ustawieniach DNS
* Napisano od nowa klienta Shadowsocks
* Dodano obsługę multipleksowania w połączeniu wychodzącym VLESS
* Wprowadzono automatyczne dodawanie reguł zapory systemu Windows potrzebnych do działania systemowego stosu TUN
* Naprawiono obsługę TLS 1.2 w kliencie ShadowTLS
* Dodano [opcję](/configuration/experimental/cache-file/#cache_id) `cache_id` dla pliku pamięci podręcznej Clash
* Naprawiono transport DNS `local` na Androidzie

*1*:

Więcej informacji znajdziesz w [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Dodano nowy protokół multipleksowania `h2mux` i opcję multipleksowania `padding`. Zob. [Multipleksowanie](/configuration/shared/multiplex/).

#### 1.3-rc2

* Naprawiono transport DNS `local` na Androidzie
* Naprawiono błędy i zaktualizowano zależności

#### 1.3-rc1

* Naprawiono błędy i zaktualizowano zależności

#### 1.3-beta14

* Poprawki i ulepszenia

#### 1.3-beta13

* Naprawiono rozwiązywanie nazw domen fakeip  **1**
* Oznaczono routing L3 jako przestarzały
* Naprawiono błędy i zaktualizowano zależności

**1**:

Jeśli adres docelowy połączenia pochodzi z fakeip, reguły DNS z serwerem typu fakeip zostaną pominięte.

#### 1.3-beta12

* Wprowadzono automatyczne dodawanie reguł zapory systemu Windows potrzebnych do działania systemowego stosu TUN
* Naprawiono obsługę TLS 1.2 w kliencie ShadowTLS
* Dodano [opcję](/configuration/experimental/cache-file/#cache_id) `cache_id` dla pliku pamięci podręcznej Clash
* Poprawki i ulepszenia

#### 1.3-beta11

* Naprawiono błędy i zaktualizowano zależności

#### 1.3-beta10

* Ulepszono kopiowanie bezpośrednie **1**
* Ulepszono buforowanie DNS
* Dodano [opcję](/configuration/dns#independent_cache) `independent_cache` w ustawieniach DNS
* Napisano od nowa klienta Shadowsocks **2**
* Dodano obsługę multipleksowania w połączeniu wychodzącym VLESS
* Włączono podtrzymywanie połączeń TCP w stosie gVisor dla WireGuard
* Poprawki i ulepszenia

**1**:

* Umożliwiono współpracę splice z systemami statystyk ruchu, takimi jak Clash API
* Znacznie zmniejszono zużycie pamięci przez bezczynne połączenia

**2**:

Poprawiono wydajność i zmniejszono zużycie pamięci.

#### 1.3-beta9

* Ulepszono multipleksowanie **1**
* Poprawki i ulepszenia

*1*:

Dodano nowy protokół multipleksowania `h2mux` i opcję multipleksowania `padding`. Zob. [Multipleksowanie](/configuration/shared/multiplex/).

#### 1.2.6

* Naprawiono błędy i zaktualizowano zależności

#### 1.3-beta8

* Naprawiono stos TUN `system` w systemie iOS
* Naprawiono monitorowanie sieci w systemach Android i iOS
* Zaktualizowano protokoły VLESS i XUDP **1**
* Poprawki i ulepszenia

*1*:

Przy włączonym trybie przepływu vision ta aktualizacja narusza zgodność XUDP w VLESS.

#### 1.3-beta7

* Dodano opcje `path` i `headers` w połączeniu wychodzącym HTTP
* Dodano obsługę wielu użytkowników w starszym połączeniu przychodzącym Shadowsocks AEAD
* Poprawki i ulepszenia

#### 1.2.4

* Poprawki i ulepszenia

#### 1.3-beta6

* Naprawiono ponowne nawiązywanie połączeń WireGuard
* Po zmianie sieci URLTest ponownie przeprowadza test
* Naprawiono błędy i zaktualizowano zależności

#### 1.3-beta5

* Zapewniono zgodność Clash API z API Clash.Meta
* Gdy wskazany katalog `external_ui` w Clash jest pusty, domyślnie pobierany jest Yacd-meta
* Dodano opcje ścieżki i nagłówków w połączeniu wychodzącym HTTP
* Poprawki i ulepszenia

#### 1.3-beta4

* Naprawiono błędy

#### 1.3-beta2

* Gdy wskazany katalog `external_ui` w Clash jest pusty, pobierany jest clash-dashboard
* Naprawiono błędy i zaktualizowano zależności

#### 1.3-beta1

* Dodano obsługę [odwrotnego mapowania DNS](/configuration/dns#reverse_mapping)
* Dodano obsługę [routingu L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Dodano akcję reguł DNS `rewrite_ttl`
* Dodano obsługę [FakeIP](/configuration/dns/fakeip/) **2**
* Dodano opcję `store_fakeip` w Clash API
* Dodano obsługę wielu węzłów równorzędnych w połączeniu wychodzącym [WireGuard](/configuration/outbound/wireguard#peers)
* Dodano wykrywanie pętli zwrotnej

*1*:

Obecnie można w ten sposób [kierować połączenia bezpośrednio do WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) lub blokować je w warstwie IP.

*2*:

Więcej informacji znajdziesz w [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Wprowadzono naszą [nową aplikację kliencką na Androida](/clients/android/)
* Ulepszono translację docelowych adresów domenowych w ruchu UDP
* Zaktualizowano protokół Reality
* Poprawiono obliczanie TTL odpowiedzi DNS
* Poprawiono zgodność transportu HTTP V2Ray
* Naprawiono błędy i zaktualizowano zależności

#### 1.2.2

* Umożliwiono użycie połączenia wychodzącego `any` w regułach DNS **1**
* Naprawiono błędy i zaktualizowano zależności

*1*:

Możesz teraz dopasowywać zapytania o adresy serwerów za pomocą reguły połączeń wychodzących `any`, bez wpisywania wszystkich domen serwerów w regule `domain`.

#### 1.2.1

* Przywrócono domyślną nazwę hosta w żądaniach transportu HTTP V2Ray
* Wprowadzono czyszczenie pamięci podręcznej DNS w systemie macOS przy uruchamianiu i zamykaniu TUN
* Poprawiono zgodność przechwytywania DNS w TUN z systemd-resolved

### 1.2.0

* Naprawiono błędy i zaktualizowano zależności

Najważniejsze zmiany od wersji 1.1

* Wprowadzono naszą [nową aplikację kliencką na iOS](/clients/apple/)
* Wprowadzono [drugą wersję protokołu UDP przez TCP](/configuration/shared/udp-over-tcp/)
* Dodano [opcje platformy](/configuration/inbound/tun#platform) w połączeniu przychodzącym TUN
* Dodano [protokół ShadowTLS w wersji 3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Dodano obsługę [serwera VLESS](/configuration/inbound/vless/) i [vision](/configuration/outbound/vless#flow)
* Dodano obsługę [Reality TLS](/configuration/shared/tls/)
* Dodano [usługę NTP](/configuration/ntp/)
* Dodano obsługę [serwera DNS DHCP](/configuration/dns/server/)
* Dodano obsługę [weryfikacji klucza hosta](/configuration/outbound/ssh/) w SSH
* Dodano element reguł DNS [query_type](/configuration/dns/rule/)
* Dodano obsługę trybu awaryjnego w transporcie V2Ray
* Dodano obsługę własnego serwera TLS w transportach V2Ray opartych na HTTP
* Dodano możliwość sprawdzania stanu transportów V2Ray opartych na HTTP
* Dodano obsługę wielu konfiguracji

#### 1.2-rc1

* Naprawiono błędy i zaktualizowano zależności

#### 1.2-beta10

* Dodano obsługę wielu konfiguracji **1**
* Naprawiono błędy i zaktualizowano zależności

*1*:

Możesz teraz wielokrotnie podać parametr `--config` lub `-c` albo użyć nowego parametru `--config-directory` lub `-C`, aby wczytać wszystkie pliki konfiguracyjne z katalogu.

Wczytane pliki konfiguracyjne są sortowane według nazwy. Aby określić kolejność scalania, dodaj do nazw plików prefiksy liczbowe.

#### 1.1.7

* Poprawiono stabilność serwera VMess
* Naprawiono błędne wykrywanie domyślnego interfejsu przez `auto_detect_interface` w systemie Windows
* Naprawiono błędy i zaktualizowano zależności

#### 1.2-beta9

* Wprowadzono [drugą wersję protokołu UDP przez TCP](/configuration/shared/udp-over-tcp/)
* Dodano możliwość sprawdzania stanu transportów V2Ray opartych na HTTP
* Usunięto ograniczenie długości short_id w konfiguracji Reality TLS
* Naprawiono błędy i zaktualizowano zależności

#### 1.2-beta8

* Zaktualizowano biblioteki Reality i uTLS
* Naprawiono błędne wykrywanie domyślnego interfejsu przez `auto_detect_interface` w systemie Windows

#### 1.2-beta7

* Rozwiązano problem ze zgodnością podprotokołu vision w VLESS z klientem Xray-core
* Poprawiono stabilność serwera VMess

#### 1.2-beta6

* Wprowadzono naszą [nową aplikację kliencką na iOS](/clients/apple/)
* Dodano [opcje platformy](/configuration/inbound/tun#platform) w połączeniu przychodzącym TUN
* Dodano obsługę własnego serwera TLS w transportach V2Ray opartych na HTTP
* Dodano polecenia generate
* Włączono domyślnie XUDP w VLESS
* Zaktualizowano serwer Reality
* Zaktualizowano protokół vision
* Naprawiono [obsługę pola flow użytkownika na serwerze VLESS](/configuration/inbound/vless#usersflow)
* Poprawki błędów
* Zaktualizowano zależności

#### 1.2-beta5

* Dodano obsługę [serwera VLESS](/configuration/inbound/vless/) i [vision](/configuration/outbound/vless#flow)
* Dodano obsługę [Reality TLS](/configuration/shared/tls/)
* Naprawiono dopasowywanie adresów prywatnych

#### 1.1.6

* Ulepszono obsługę żądań VMess
* Naprawiono przekierowywanie ruchu IPv6 w Linuksie
* Naprawiono dopasowywanie kategorii private w GeoIP
* Naprawiono analizę komunikatów UDP w Hysteria
* Naprawiono odpowiedź na żądanie CONNECT w SOCKS
* Wyłączono ochronę nagłówka VMess przy włączonym transporcie
* Zaktualizowano numer wersji i początkową sól w QUIC v2

#### 1.2-beta4

* Dodano [usługę NTP](/configuration/ntp/)
* Dodano obsługę wielu nazw serwera i wielu użytkowników w ShadowTLS
* Dodano obsługę trybu ścisłego w ShadowTLS v3
* Dodano obsługę uTLS w ShadowTLS v3

#### 1.2-beta3

* Zaktualizowano numer wersji i początkową sól w QUIC v2
* Poprawiono implementację ShadowTLS v3

#### 1.2-beta2

* Dodano [protokół ShadowTLS w wersji 3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Dodano obsługę trybu awaryjnego w transporcie V2Ray
* Naprawiono analizę komunikatów UDP w Hysteria
* Naprawiono odpowiedź na żądanie CONNECT w SOCKS
* Wyłączono ochronę nagłówka VMess przy włączonym transporcie

#### 1.2-beta1

* Dodano obsługę [serwera DNS DHCP](/configuration/dns/server/)
* Dodano obsługę [weryfikacji klucza hosta](/configuration/outbound/ssh/) w SSH
* Dodano element reguł DNS [query_type](/configuration/dns/rule/)
* Dodano API [statystyk użytkowników](/configuration/experimental/v2ray-api/#statsusers) V2Ray
* Dodano nowe API zapytań DNS w Clash
* Ulepszono obsługę żądań VMess
* Naprawiono przekierowywanie ruchu IPv6 w Linuksie
* Naprawiono dopasowywanie kategorii private w GeoIP

#### 1.1.5

* Dodano obsługę Go 1.20
* Poprawiono domyślną wartość flagi DF dla połączeń przychodzących
* Naprawiono routing według auth_user w połączeniu przychodzącym naive
* Poprawiono nagłówek gRPC lite
* W regułach routingu pomijana jest teraz wielkość liter w nazwach domen

#### 1.1.4

* Naprawiono rejestrowanie zdarzeń DNS
* Naprawiono próbę zapisu do zamkniętego połączenia HTTP/2
* Naprawiono tworzenie transportu DNS przez UDP na podstawie samego adresu IPv6

#### 1.1.2

* Naprawiono uwierzytelnianie w proxy HTTP
* Naprawiono pobieranie informacji o użytkowniku z połączenia pakietowego opartego na strumieniu
* Poprawiono TTL odpowiedzi DNS
* Naprawiono nadpisywanie połączeń pakietowych
* Zaprzestano nadpisywania listy wyjątków systemowego proxy
* Ulepszono rejestrowanie zdarzeń DNS

#### 1.1.1

* Poprawiono konfigurację ACME
* Naprawiono połączenia pakietowe VMess
* Wyciszono błąd ustawiania flagi DF w quic-go

#### 1.1

* Naprawiono zamykanie pamięci podręcznej Clash

Najważniejsze zmiany od wersji 1.0

* Dodano obsługę współpracy z usługą VpnService w Androidzie
* Dodano obsługę TUN w połączeniu wychodzącym WireGuard
* Dodano systemowy stos TUN
* Dodano filtr komentarzy w konfiguracji
* Dodano możliwość ustawienia nagłówka protokołu PROXY jako opcjonalnego
* Dodano obsługę trybu Clash i trwałego zapisywania stanu
* Dodano obsługę TLS ECH i uTLS w opcjach TLS połączeń wychodzących
* Wbudowano simple-obfs i v2ray-plugin
* Dodano połączenie wychodzące ShadowsocksR
* Dodano połączenie wychodzące VLESS i obsługę XUDP
* Pominięto oczekiwanie na odpowiedź podczas uzgadniania połączenia TCP w Hysteria
* Dodano obsługę multipleksowania V2Ray we wszystkich połączeniach przychodzących
* Dodano obsługę XUDP w VMess
* Ulepszono zapis danych WebSocket
* Usprawniono wysyłanie odpowiedzi w TProxy
* Usunięto wyciek DNS spowodowany standardowym sposobem rozwiązywania nazw w systemie Windows z wieloma interfejsami sieciowymi
* Dodano opcję nasłuchiwania sniff_timeout
* Dodano obsługę własnych tras w TUN
* Dodano możliwość ustawienia własnych wartości zarezerwowanych bajtów WireGuard
* Rozdzielono bind_address na osobne ustawienia dla IPv4 i IPv6
* Dodano obsługę ShadowTLS v1 i v2

#### 1.1-rc1

* Poprawiono konfigurację TLS serwera HTTP/2
* Usunięto przyczynę awarii po podaniu błędnej metody w wieloużytkownikowym połączeniu przychodzącym Shadowsocks
* Naprawiono nasłuchiwanie UDP
* Poprawiono sprawdzanie nieprawidłowych pakietów w systemie macOS

#### 1.1-beta18

* Wzmocniono ochronę serwera ShadowTLS przed aktywnym sondowaniem **1**

**1**:

Usunięto opcję `fallback_after`.

#### 1.1-beta17

* Naprawiono serwer ShadowTLS **1**

*1*:

Dodano opcję [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Dodano obsługę nowych terminów wykonywania operacji w x/h2
* Naprawiono kopiowanie danych przez potok
* Naprawiono odszyfrowywanie pakietów xplus
* Naprawiono dopasowywanie nazw procesów w systemie macOS Ventura
* Naprawiono podtrzymywanie połączeń smux
* Poprawiono bufor żądań VMess
* Naprawiono transport h2c
* Naprawiono obsługę GeoIP w Torze
* Naprawiono nawiązywanie połączeń UDP w kliencie multipleksowania
* Poprawiono domyślną strategię transportu DNS

#### 1.1-beta16

* Ulepszono serwer ShadowTLS
* Poprawiono domyślną strategię transportu DNS
* Zaktualizowano uTLS do wersji v1.2.0

#### 1.1-beta15

* Dodano obsługę nowych terminów wykonywania operacji w x/h2
* Naprawiono nawiązywanie połączeń UDP w kliencie multipleksowania
* Poprawiono bufor DNS
* Naprawiono ponawianie zapytań DNS przez QUIC
* Naprawiono tworzenie konfiguracji TLS
* Naprawiono obsługę ALPN w WebSocket
* Naprawiono obsługę GeoIP w Torze

#### 1.1-beta14

* Dodano obsługę wielu użytkowników w połączeniu przychodzącym Hysteria **1**
* Dodano obsługę własnego klienta TLS w standardowym gRPC
* Naprawiono podtrzymywanie połączeń smux
* Poprawiono bufor żądań VMess
* Poprawiono działanie domyślnego lokalnego serwera DNS
* Naprawiono transport h2c

*1*:

Pola `auth` i `auth_str` zastąpiono polem `users`.

#### 1.1-beta13

* Dodano opcję ustawiania liczby procedur roboczych w połączeniu wychodzącym WireGuard
* Rozdzielono bind_address na osobne ustawienia dla IPv4 i IPv6
* Przeniesiono sterowanie WFP do trybu ścisłego routingu
* Usunięto przyczynę błędu panic przy zamykaniu połączenia wychodzącego WireGuard
* Naprawiono dopasowywanie nazw procesów w systemie macOS Ventura
* Naprawiono migrację połączeń QUIC (poprawka od @HyNetwork)
* Naprawiono obsługę SNI klienta QUIC (poprawka od @HyNetwork)

#### 1.1-beta12

* Poprawiono konfigurację uTLS
* Zaktualizowano quic-go do wersji v0.30.0
* Zaktualizowano cloudflare-tls do wersji go1.18.7

#### 1.1-beta11

* Dodano możliwość ustawienia własnych wartości zarezerwowanych bajtów WireGuard
* Naprawiono ShadowTLS v2
* Naprawiono transport DNS przez HTTP/3
* Naprawiono kopiowanie danych przez potok
* Naprawiono odszyfrowywanie pakietów xplus
* Naprawiono API V2Ray
* Wyciszono błąd braku sieci
* Ulepszono lokalny transport DNS

#### 1.1-beta10

* Dodano opcję nasłuchiwania [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Dodano obsługę [własnych tras](/configuration/inbound/tun#inet4_route_address) w TUN **1**
* Naprawiono monitorowanie interfejsów
* Poprawiono rezerwowanie miejsca na początku bufora WebSocket
* Naprawiono uzgadnianie połączeń uTLS
* Naprawiono połączenie wychodzące SSH
* Naprawiono wykrywanie podzielonych na fragmenty komunikatów ClientHello w QUIC
* Naprawiono obsługę flagi DF w Hysteria
* Naprawiono przepełnienie w naive
* Dodano sprawdzanie adresu docelowego przed nawiązaniem połączenia UDP
* Zaktualizowano uTLS do wersji v1.1.5
* Zaktualizowano tfo-go do wersji v2.0.2
* Zaktualizowano fsnotify do wersji v1.6.0
* Zaktualizowano grpc do wersji v1.50.1

*1*:

Usunięto opcję `strict_route` w systemie Windows.

#### 1.0.6

* Naprawiono połączenie wychodzące SSH
* Naprawiono wykrywanie podzielonych na fragmenty komunikatów ClientHello w QUIC
* Naprawiono przepełnienie w naive
* Dodano sprawdzanie adresu docelowego przed nawiązaniem połączenia UDP

#### 1.1-beta9

* Naprawiono routing w systemie Windows **1**
* Dodano [API statystyk V2Ray](/configuration/experimental/v2ray-api/)
* Dodano obsługę ShadowTLS v2 **2**
* Poprawki i ulepszenia

**1**:

* Usunięto wyciek DNS spowodowany [standardowym sposobem rozwiązywania nazw przy wielu interfejsach sieciowych](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) w systemie Windows
* Wprowadzono czyszczenie pamięci podręcznej DNS w systemie Windows przy uruchamianiu i zamykaniu programu

**2**:

Zob. [Połączenie przychodzące ShadowTLS](/configuration/inbound/shadowtls#version) i [Połączenie wychodzące ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Usunięto wycieki zasobów podczas zamykania
* Ulepszono zapis danych WebSocket
* Usprawniono wysyłanie odpowiedzi w TProxy
* Usprawniono obsługę 4in6
* Naprawiono wtyczki Shadowsocks
* Uzupełniono brakujący adres źródłowy połączenia transportowego
* Naprawiono połączenia wychodzące SOCKS5 z pełną nazwą domenową (FQDN)
* Naprawiono odczyt adresu źródłowego z grpc-go

#### 1.0.5

* Uzupełniono brakujący adres źródłowy połączenia transportowego
* Naprawiono połączenia wychodzące SOCKS5 z pełną nazwą domenową (FQDN)
* Naprawiono odczyt adresu źródłowego z grpc-go

#### 1.1-beta7

* Dodano obsługę multipleksowania V2Ray i XUDP w połączeniu przychodzącym VMess
* Dodano obsługę XUDP w połączeniu wychodzącym VMess
* Domyślnie wyłączono flagę DF w połączeniu wychodzącym direct
* Naprawiono błędy w wersji 1.1-beta6

#### 1.1-beta6

* Dodano [połączenie wychodzące URLTest](/configuration/outbound/urltest/)
* Naprawiono błędy w wersji 1.1-beta5

#### 1.1-beta5

* Polecenie version wyświetla teraz tagi
* Wprowadzono przekierowanie powitania Clash do zewnętrznego interfejsu użytkownika
* Przeniesiono implementację ShadowsocksR do Clash
* Umożliwiono pominięcie gVisor **1**
* Przebudowano obsługę DNS z użyciem miekg/dns
* Przebudowano mechanizm sterowania wiązaniem gniazd
* Naprawiono kompilację w go1.18
* Naprawiono opcję store-selected w Clash
* Naprawiono zamykanie połączeń gRPC
* Poprawiono logikę dopasowywania reguł portów
* Poprawiono typ proxy w Clash API

*1*:

Tag kompilacji `no_gvisor` zastąpiono tagiem `with_gvisor`.

Domyślnym stosem TUN jest teraz stos systemowy.

#### 1.0.4

* Naprawiono zamykanie połączeń gRPC
* Poprawiono logikę dopasowywania reguł portów
* Poprawiono typ proxy w Clash API

#### 1.1-beta4

* Wbudowano [wtyczki Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs i v2ray-plugin
* Dodano [połączenie wychodzące ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Dodano [połączenie wychodzące VLESS i XUDP](/configuration/outbound/vless/)
* Pominięto oczekiwanie na odpowiedź podczas uzgadniania połączenia TCP w Hysteria
* Naprawiono klienta SOCKS4
* Naprawiono połączenie przychodzące Hysteria
* Naprawiono współbieżny zapis

#### 1.0.3

* Naprawiono klienta SOCKS4
* Naprawiono połączenie przychodzące Hysteria
* Naprawiono współbieżny zapis

#### 1.1-beta3

* Naprawiono korzystanie z własnego klienta TLS w kliencie HTTP/2
* Naprawiono błędy w wersji 1.1-beta2

#### 1.1-beta2

* Dodano obsługę trybu Clash i trwałego zapisywania stanu **1**
* Dodano obsługę TLS ECH i uTLS w opcjach TLS połączeń wychodzących **2**
* Poprawiono żądania SOCKS4
* Naprawiono obsługę pustych wyników DNS

*1*:

Można teraz przełączać tryby za pomocą Clash API i korzystać z `store-selected`. Zob. [Funkcje eksperymentalne](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) to rozszerzenie TLS, które pozwala klientowi szyfrować pierwszą część komunikatu ClientHello. Zob. [TLS#ECH](/configuration/shared/tls/#pola-ech-ech-fields).

uTLS to fork biblioteki „crypto/tls”, który utrudnia identyfikację na podstawie odcisku ClientHello. Zob. [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Poprawiono żądania SOCKS4
* Naprawiono obsługę pustych wyników DNS

#### 1.1-beta1

* Dodano obsługę współpracy z usługą VpnService w Androidzie **1**
* Dodano obsługę TUN w połączeniu wychodzącym WireGuard **2**
* Dodano systemowy stos TUN **3**
* Dodano filtr komentarzy w konfiguracji **4**
* Dodano możliwość ustawienia nagłówka protokołu PROXY jako opcjonalnego
* Dodano obsługę jednostronnego zamykania połączeń w smux
* Włączono domyślnie flagę DF dla UDP **5**
* Ustawiono domyślne MTU interfejsu TUN na 9000
* Zaktualizowano gVisor do wersji 20220905.0

*1*:

W poprzednich wersjach VPN na Androidzie nie działał przy włączonym TUN.

Można teraz korzystać z TUN przez VPN oraz z VPN przez TUN. Zob. [Połączenie przychodzące TUN](/configuration/inbound/tun#auto_route).

*2*:

W poprzednich wydaniach połączenie wychodzące WireGuard korzystało z mniej wydajnego interfejsu wirtualnego gVisor.

Dzięki automatycznej obsłudze interfejsu systemowego osiąga taką samą wydajność jak wireguard-go.

*3*:

Nie wymaga gVisor i w niektórych sytuacjach zapewnia lepszą wydajność.

Ma ograniczoną zgodność i może być niedostępny w niektórych środowiskach.

*4*:

Obsługiwane są teraz pliki konfiguracyjne JSON z komentarzami.

*5*:

Fragmentacja pakietów UDP jest teraz domyślnie zablokowana.

Segmentacja jest też domyślnie wyłączona m.in. w shadowsocks-libev, shadowsocks-rust i quic-go.

Zob. [Pola wybierania](/configuration/shared/dial#udp_fragment) i [Pola nasłuchiwania](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Naprawiono dopasowywanie adresów 4in6 w ip_cidr
* Poprawiono format poziomu rejestrowania zdarzeń w Clash API
* Naprawiono obsługę nieznanego typu proxy w Clash API

#### 1.0

* Naprawiono ponowne nawiązywanie połączeń WireGuard
* Naprawiono połączenie przychodzące naive
* Poprawiono komunikat o błędzie formatu JSON
* Naprawiono obsługę sygnału zakończenia VMess
* Usunięto błąd strumienia Hysteria
* Naprawiono zamykanie gniazda nasłuchującego po błędzie proxyproto

#### 1.0-rc1

* Naprawiono zapis znaczników czasu w dzienniku
* Naprawiono zapis zerowej liczby bajtów
* Naprawiono równoległe nawiązywanie połączeń w połączeniu wychodzącym direct
* Naprawiono zapis pakietów UDP w Trojan
* Naprawiono routing DNS
* Dodano obsługę atrybutów w Geosite
* Zaktualizowano dokumentację [pól wybierania](/configuration/shared/dial/)

#### 1.0-beta3

* Dodano obsługę [łańcuchów połączeń przychodzących](/configuration/shared/listen#detour)
* Dodano element reguł process_path
* Dodano obsługę przekierowywania w systemie macOS
* Dodano [połączenie przychodzące](/configuration/inbound/shadowtls/) i [wychodzące](/configuration/outbound/shadowtls/) ShadowTLS oraz [przykłady](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Naprawiono wyszukiwanie pakietów Androida na kontach użytkowników innych niż właściciel urządzenia
* Poprawiono warunek sprawdzający typ socksaddr
* Naprawiono obsługę stanu sesji smux
* Przebudowano dokumentację połączeń przychodzących i wychodzących
* Drobne poprawki

#### 1.0-beta2

* Dodano opcję strict_route w [połączeniu przychodzącym TUN](/configuration/inbound/tun#strict_route)
* Dodano obsługę packetaddr w [połączeniu wychodzącym VMess](/configuration/outbound/vmess/#packet_encoding)
* Dodano wydajniejszą alternatywną implementację gRPC
* Dodano [obraz Dockera](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Naprawiono nadpisywanie adresu docelowego na podstawie wykrytego protokołu

#### 1.0-beta1

* Pierwsze wydanie

##### 2022/08/26

* Naprawiono routing IPv6 w Linuksie
* Naprawiono odczyt komunikatów DNS

##### 2022/08/25

* Przy włączonym TLS protokół VMess używa teraz trybu zero zamiast auto
* Dodano obsługę trybu awaryjnego zależnego od ALPN w Trojan
* Ulepszono regułę ip_cidr
* Poprawiono formatowanie bind_address
* Naprawiono obsługę skompresowanych odpowiedzi przez proxy HTTP
* Naprawiono routing połączeń

##### 2022/08/24

* Poprawiono dopełnianie w naive
* Naprawiono wyszukiwanie ścieżek w systemach Unix
* Naprawiono zamykanie połączeń, które nie są dwukierunkowe
* Dodano obsługę EAB w ACME
* Naprawiono przedwczesne zamykanie w systemie Windows i przechwytywanie wszystkich błędów
* Dodano wstępne tłumaczenie dokumentacji na język chiński uproszczony (zh-CN)

##### 2022/08/23

* Dodano obsługę [transportu V2Ray](/configuration/shared/v2ray-transport/) w VMess i Trojan
* Zezwolono na nieszyfrowane żądania HTTP w połączeniu przychodzącym Naive (można teraz używać go z nginx)
* Dodano obsługę protokołu PROXY
* Wprowadzono zwalnianie pamięci po uruchomieniu
* Dodano analizę nagłówka X-Forward-For w żądaniach HTTP
* Dodano obsługę sygnału SIGHUP

##### 2022/08/22

* Dodano ustawienie strategii dla każdego [serwera DNS](/configuration/dns/server/)
* Dodano adres wiązania do opcji połączeń wychodzących

##### 2022/08/21

* Dodano [połączenie wychodzące Tor](/configuration/outbound/tor/)
* Dodano [połączenie wychodzące SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Dodano próbę wyodrębnienia adresu IP z pola FQDN w socksaddr
* Naprawiono odczyt pakietów w Androidzie 12
* Naprawiono routing na niektórych urządzeniach z Androidem
* Ulepszono wyszukiwanie procesów w Linuksie
* Naprawiono zapis żądania uwierzytelniania nazwą użytkownika i hasłem w SOCKS5
* Pominięto wiązanie z interfejsem połączeń o prywatnym adresie docelowym
* Dodano [tryb awaryjny dla połączeń Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Dodano [połączenie przychodzące](/configuration/inbound/hysteria/) i [wychodzące](/configuration/outbound/hysteria/) Hysteria
* Dodano [mechanizm wystawiania certyfikatów TLS przez ACME](/configuration/shared/tls/)
* Umożliwiono odczyt konfiguracji ze standardowego wejścia (-c stdin)
* Zaktualizowano gVisor do wersji 20220815.0

##### 2022/08/18

* Naprawiono wyszukiwanie procesów przy korzystaniu ze stosu lwIP
* Usunięto przyczynę awarii serwera Shadowsocks
* Usunięto przyczynę awarii TUN w systemie Darwin
* Naprawiono zapis dziennika do pliku

##### 2022/08/17

* Ulepszono asynchroniczne transporty DNS

##### 2022/08/16

* Dodano element ip_version do reguł routingu i DNS
* Dodano połączenie wychodzące [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Dodano obsługę reguł opartych na UID, użytkowniku Androida i pakiecie w routingu [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Naprawiono współbieżny zapis w DNS

##### 2022/08/12

* Poprawiono wydajność
* Dodano opcję UoT w połączeniu wychodzącym [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Dodano opcję UoT w połączeniu wychodzącym [Shadowsocks](/configuration/outbound/shadowsocks/) i obsługę UoT we wszystkich połączeniach przychodzących

##### 2022/08/10

* Dodano w pełni funkcjonalne połączenie przychodzące [Naive](/configuration/inbound/naive/)
* Poprawiono opcję domyślnego serwera DNS [#9] (poprawka od iKirby)

##### 2022/08/09

Brak wcześniejszych wpisów w historii zmian.

[#9]: https://github.com/SagerNet/sing-box/pull/9
