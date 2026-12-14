---
title: Änderungsprotokoll
---

#### 1.15.0-beta.1

* Unterstützung für IKEv2-Client und -Server hinzugefügt **1**
* Interoperabilität des MASQUE-Clients verbessert **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Die neuen Endpunkte [IKEv2-Client](/configuration/endpoint/ikev2-client/) und [IKEv2-Server](/configuration/endpoint/ikev2-server/) unterstützen VPNs mit IKEv2/IPsec. Der neue [IKEv2-DNS-Server](/configuration/dns/server/ikev2/) verwendet die vom VPN-Server bereitgestellten DNS-Einstellungen.

**2**:

Der [MASQUE-Client](/configuration/endpoint/masque-client/) unterstützt nun statische Tunneladressen und bietet neue Protokolloptionen, die ihn mit weiteren Servern kompatibel machen.

#### 1.15.0-alpha.18

* Erneute Authentifizierung für den Tailscale-Endpunkt hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Über die grafischen Clients, das Dashboard oder `sing-box api tailscale reauthenticate` kannst du einen [Tailscale](/configuration/endpoint/tailscale/)-Endpunkt nun erneut authentifizieren, ohne dich vorher abzumelden.

#### 1.14.9

* iOS/tvOS: `tun.loopback_address` wird in Builds für den App Store abgelehnt
* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.17

* tailscale auf v1.106.3 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.14.8

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.16

* Fehlerbehebungen und Verbesserungen

#### 1.14.7

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.15

* Fehlerbehebungen und Verbesserungen

#### 1.14.6

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.14

* Unterstützung für go1.25 eingestellt **1**
* Paketkonflikt zwischen dem Linux-Desktop-Client und der CLI behoben **2**
* quic-go auf v0.66.0 aktualisiert
* tailscale auf v1.106.1 aktualisiert
* Fehlerbehebungen und Verbesserungen

**1**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.15.0 mindestens Go 1.26.11 erforderlich.

**2**:

Das Paket für den [Desktop-Client](/clients/desktop/) unter Linux (`SFL`) wurde von `sing-box` in `sfl` umbenannt und installiert `/usr/bin/sing-box` nicht mehr. Wenn du SFL bereits verwendest, musst du vor der Installation des neuen Pakets einmalig das alte Paket `sing-box` entfernen. Die Daten des Daemons in `/var/lib/sing-box-daemon` bleiben erhalten.

#### 1.14.5

* NaiveProxy auf 154.0.8037.49-2 aktualisiert
* Paketkonflikt zwischen dem Linux-Desktop-Client und der CLI behoben **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Das Paket für den [Desktop-Client](/clients/desktop/) unter Linux (`SFL`) wurde von `sing-box` in `sfl` umbenannt und installiert `/usr/bin/sing-box` nicht mehr. Wenn du SFL bereits verwendest, musst du vor der Installation des neuen Pakets einmalig das alte Paket `sing-box` entfernen. Die Daten des Daemons in `/var/lib/sing-box-daemon` bleiben erhalten.

#### 1.15.0-alpha.13

* Fehlerbehebungen und Verbesserungen

#### 1.14.4

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.12

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.11

* Fehlerbehebungen und Verbesserungen

#### 1.14.3

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.10

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.9

* NaiveProxy auf 154.0.8037.49-2 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.8

* Regelelemente `dns_server_address` und `dns_search_domain` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Diese Regelelemente gleichen die Serveradressen und Suchdomänen ab, die DNS-Server vom System, über DHCP oder über VPN erhalten.

Siehe [Routing-Regel](/configuration/route/rule/#dns_server_address) und [DNS-Regel](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.7

* Unterstützung für MASQUE-Client und -Server hinzugefügt **1**
* Unterstützung für HTTP/2, HTTP/3 und UDP im HTTP-Proxy hinzugefügt **2**
* TLS-Pinning für vollständige Zertifikate hinzugefügt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Die neuen Endpunkte [MASQUE-Client](/configuration/endpoint/masque-client/) und [MASQUE-Server](/configuration/endpoint/masque-server/) bieten IP-Proxying über HTTP (CONNECT-IP) mit Unterstützung für HTTP/1.1, HTTP/2 und HTTP/3, Adresszuweisung und Routenankündigung. Sie können den internen Netzwerk-Stack oder eine System-TUN-Schnittstelle verwenden.

**2**:

Der HTTP-Proxy wurde neu implementiert. HTTP-Inbounds und -Outbounds unterstützen nun HTTP/2, HTTP/3 und die Weiterleitung von UDP über CONNECT-UDP.

HTTP-Outbounds verwenden nun standardmäßig HTTP/2 mit automatischem Fallback auf HTTP/1.1. Konfigurationen, die `path` oder den `Host`-Header verwenden, nutzen weiterhin HTTP/1.1. HTTP/3 kann über die Option `version` aktiviert werden.

Der Begriff „MASQUE VPN“ bezeichnet üblicherweise CONNECT-IP. Die Kombination aus CONNECT und CONNECT-UDP erweitert die HTTP-Proxy-Funktionalität. Die IETF fasst CONNECT-UDP und CONNECT-IP unter dem Namen [MASQUE](https://datatracker.ietf.org/wg/masque/about/) zusammen. Die herkömmliche CONNECT-Methode für TCP-Proxying ist selbst kein MASQUE-Protokoll.

Siehe [HTTP-Inbound](/configuration/inbound/http/) und [HTTP-Outbound](/configuration/outbound/http/).

**3**:

Mit den neuen TLS-Optionen `certificate_sha256` und `client_certificate_sha256` kannst du den SHA-256-Hash des gesamten Zertifikats festlegen. Sie ergänzen die bestehenden Optionen für das Pinning öffentlicher Schlüssel.

Siehe [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.5

* Tailcat-Unterstützung hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

[Tailcat](https://github.com/tailscale/tailcat) stellt die Datenebene von Tailscale ohne die zugehörige Steuerungsebene bereit. Die WireGuard-Tunnel für Punkt-zu-Punkt-Verbindungen werden über DERP aufgebaut und unterstützen NAT-Traversal.

Siehe [Tailcat-Inbound](/configuration/inbound/tailcat/) und [Tailcat-Outbound](/configuration/outbound/tailcat/).

Der DERP-Dienst kann Tailcat-Clients mit den neuen Optionen `verify_client_inbound` und `verify_client_key` verifizieren. Siehe [DERP-Dienst](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Fehlerbehebungen und Verbesserungen

#### 1.14.1

* Fehlerbehebungen und Verbesserungen

#### 1.15.0-alpha.3

* TUN-Leistung durch einen neuen TCP/IP-Stack deutlich verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Seit 1.15.0 verwendet sing-tun einen eigenen TCP/IP-Stack, der gegenüber allen bisherigen Implementierungen erhebliche Verbesserungen bei Spitzenleistung, Energieeffizienz und Speicherverbrauch bietet. Entferne die Option `stack`, um ihn zu verwenden.

Die Option `stack` ist veraltet und wird in sing-box 1.17.0 entfernt. Siehe [Migration](/migration/#tun-stack-migrieren-migrate-tun-stack).

#### 1.15.0-alpha.1

* `auto_redirect` für Android vollständig implementiert **1**
* Endpunkt-Option `on_demand` hinzugefügt **2**
* Schreibpufferung für die Cache-Datei hinzugefügt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

`auto_redirect` wird nun auf Android über den Root-Dienst des grafischen Clients oder eine Root-Shell vollständig unterstützt.

Siehe [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Ermöglicht das Trennen des Endpunkts bei Bedarf.

Siehe [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN-Client](/configuration/endpoint/openvpn-client/#on_demand) und [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Siehe [Cache-Datei](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Wichtige Änderungen seit 1.13:

* Clients für iOS und tvOS wieder im [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) verfügbar **1**
* Unterstützung für OpenVPN-Client und -Server hinzugefügt **2**
* Unterstützung für OpenConnect-Client hinzugefügt **3**
* Unterstützung für das Snell-Protokoll hinzugefügt **4**
* L3-Weiterleitung und Bridge-Outbound hinzugefügt **5**
* Unterstützung für Netzwerk-Namespaces hinzugefügt **6**
* Neuer API-Dienst für sing-box, Dashboard und Fernsteuerung **7**
* Befehl `api` hinzugefügt **8**
* USB/IP-Dienste hinzugefügt **9**
* Hysteria-Realm-Dienst und Unterstützung für NAT-Traversal in Hysteria2 hinzugefügt **10**
* Nachahmung des QUIC-Fingerabdrucks von Chrome, BBR-Profil, zufällige Intervalle für Portwechsel und Gecko-Verschleierung für Hysteria2 hinzugefügt **11**
* DNS-Regelaktion `evaluate`, Felder für den Antwortabgleich und parallele Auswertung von DNS-Antworten hinzugefügt **12**
* `ip_version` und `query_type` gelten nun auch für interne DNS-Abfragen **13**
* Bisher undefiniertes Verhalten beim Abgleich von Regelsätzen korrigiert **14**
* Optimistischen DNS-Cache hinzugefügt **15**
* Optionen für das Zeitlimit von DNS-Abfragen hinzugefügt **16**
* mDNS-Server und DNS-Regelelement `preferred_by` hinzugefügt **17**
* Regelelemente `source_mac_address` und `source_hostname` hinzugefügt **18**
* DNS-Modus für TUN konfigurierbar gemacht und standardmäßiges Abfangen von DNS-Anfragen der Schnittstelle aktiviert **19**
* Neue UDP-NAT-Optionen hinzugefügt **20**
* Unterstützung für `sniff` beim Vorabgleich hinzugefügt **21**
* HTTP-Client vereinheitlicht **22**
* Parameter für HTTP/2 und QUIC vereinheitlicht **23**
* ACME-Unterstützung auf das System für Zertifikatsanbieter umgestellt **24**
* Zertifikatsanbieter für Cloudflare Origin CA und Tailscale hinzugefügt **25**
* TLS-Spoofing hinzugefügt **26**
* TLS-Engines für Windows und Apple sowie HTTP-Engine für Apple hinzugefügt **27**
* Tailscale-SSH-Server und Unterstützung für Taildrop hinzugefügt **28**
* Unterstützung für JSON Schema hinzugefügt **29**
* Unterstützung für mehrere Tags und `initial_path` in Regelsätzen hinzugefügt **30**
* Regelelement `package_name_regex` für Routing-, DNS- und Headless-Regeln hinzugefügt
* DNS-Regelelemente `query_client_subnet` und `query_dnssec` sowie Option `remove_client_subnet` für DNS-Regelaktionen hinzugefügt
* Optionen für Verschlüsselungs-, MAC- und Schlüsselaustauschalgorithmen im SSH-Outbound hinzugefügt
* cloudflared-Inbound hinzugefügt
* TUN-Optionen `include_mac_address` und `exclude_mac_address` hinzugefügt
* TLS-Option `handshake_timeout` hinzugefügt
* Optionen `listen_port` und `accept_search_domain` für Tailscale hinzugefügt
* Kommentare bleiben beim Formatieren erhalten
* [Veraltete Funktionen](/deprecated/) wie vereinbart entfernt
* [sing-box for Desktop](/clients/desktop/) für Windows und Linux vorgestellt **31**
* Jailbreak-Version für iOS hinzugefügt **32**
* Apple/Android/Desktop: Autovervollständigung im JSON-Editor, Energiebericht und Verschlüsselung beim Berichtsexport hinzugefügt sowie den Updater verbessert
* Veröffentlichungskanäle beta, testing und oldstable für Linux-Pakete und Docker hinzugefügt **33**
* Unterstützung für go1.24 eingestellt **34**
* quic-go auf v0.61.0 aktualisiert
* gVisor auf 20260727.0 aktualisiert
* Tailscale auf v1.102.1 aktualisiert
* uTLS auf v1.8.7 aktualisiert
* NaiveProxy auf v150.0.7871.63-2 aktualisiert

**1**:

Die Clients für Apple-Plattformen sind zu einem neuen Apple-Entwicklerkonto umgezogen. Die Clients für iOS und tvOS sind unter dem Namen sing-box MT wieder im App Store verfügbar. Wer die bisherige App-Store-Version (sing-box VT) verwendet, muss die neue App installieren.

Aufgrund von Einschränkungen bei den App-Berechtigungen wird SFM nicht mehr im Mac App Store angeboten. Verwende stattdessen die [eigenständige Version](/clients/apple/#download-eigenständige-macos-version-download-macos-standalone-version). Profile und Einstellungen der bisherigen App werden nicht übernommen. Siehe [Migration](/migration/#daten-des-eigenständigen-macos-clients-migrieren-migrate-the-macos-standalone-client-data).

**2**:

Die neuen Endpunkte [OpenVPN-Client](/configuration/endpoint/openvpn-client/) und [OpenVPN-Server](/configuration/endpoint/openvpn-server/) sind mit gängigen OpenVPN-Clients und -Servern kompatibel. Sie unterstützen den Modus mit statischem Schlüssel, ältere Verschlüsselungs- und Hashverfahren, OpenVPN-kompatible Zertifikatsprüfungen sowie Optionen für Tunneladressierung, MSS-Berechnung, Replay-Fenster, Timer und TLS-Neuaushandlung. Der neue [OpenVPN-DNS-Server](/configuration/dns/server/openvpn/) übernimmt die von OpenVPN-Servern übermittelten DNS-Optionen. Die interaktive Client-Authentifizierung ist über die grafischen Clients von sing-box und das [Dashboard](https://github.com/SagerNet/sing-box-dashboard) möglich.

**3**:

Der neue Endpunkt [OpenConnect-Client](/configuration/endpoint/openconnect/) unterstützt VPN-Server von Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure und Juniper Network Connect. Er unterstützt SSO (Single Sign-on) für AnyConnect, bestehende Authentifizierungssitzungen, OIDC-Bearer-Authentifizierung, AnyConnect-Komprimierung und die Fortinet-Hostprüfung über [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Der neue [OpenConnect-DNS-Server](/configuration/dns/server/openconnect/) verwendet die vom Server übermittelten Split-DNS-Resolver. Die interaktive Authentifizierung ist über die grafischen Clients von sing-box und das [Dashboard](https://github.com/SagerNet/sing-box-dashboard) möglich.

**4**:

Surge geht davon aus, dass [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) unentdeckt bleiben kann, wenn der Quellcode geschlossen bleibt und sich das Protokoll kaum verbreitet. Im Jahr 2026 ist das bereits unmöglich. Snell bietet jedoch nach wie vor Vorteile, die andere Protokolle mit zufällig wirkendem Datenverkehr nicht haben. Dazu gehören Multiplexing mit vollständiger TCP-Semantik und vielfältige Verkehrsmuster. Um das Rad nicht neu zu erfinden, haben wir [Snell in Go implementiert](https://github.com/SagerNet/sing-snell). Bis auf den QUIC-Proxy von v5 sind alle Funktionen enthalten. Das Verhalten entspricht so weit wie möglich dem der offiziellen Implementierung und die Leistung ist mindestens ebenso gut.

Siehe [Snell-Inbound](/configuration/inbound/snell/) und [Snell-Outbound](/configuration/outbound/snell/).

**5**:

Aufbauend auf der in sing-box 1.13.0 eingeführten ICMP-Proxy-Unterstützung lässt sich TCP- und UDP-Verkehr von L3-Inbounds (TUN, WireGuard und Tailscale) nun direkt auf Schicht 3 an WireGuard- und Tailscale-Endpunkte weiterleiten. Die Umsetzung von Schicht 3 auf Schicht 4 entfällt.

Der neue Outbound [`bridge`](/configuration/outbound/bridge/) ist das L3-Gegenstück zu `direct`. Er leitet L3-Verkehr (TCP, UDP und ICMP) von einer TUN-Schnittstelle oder anderen L3-Endpunkten direkt über eine Netzwerkschnittstelle nach außen. Er erfordert erhöhte Rechte und wird unter Linux, macOS, Windows (über WinDivert), Android mit Root-Zugriff und iOS mit Jailbreak unterstützt. Er funktioniert auch mit dem Routing-Regelelement [`preferred_by`](/configuration/route/rule/#preferred_by).

Siehe [Vorabgleich](/configuration/shared/pre-match/).

**6**:

Die neue Option [`network_namespaces`](/configuration/network-namespace/) definiert Linux-Netzwerk-Namespaces für Inbounds und Outbounds. Über ein Tag kannst du im neuen TUN-Feld [`netns`](/configuration/inbound/tun/#netns) und in den bestehenden `netns`-Feldern von [Listen](/configuration/shared/listen/#netns) und [Dial](/configuration/shared/dial/#netns) auf sie verweisen.

Der Typ [`unshare`](/configuration/network-namespace/unshare/) erstellt den Namespace beim Start ohne Root-Rechte. So kann sing-box auch ohne Root-Rechte in einem Namespace eine TUN-Schnittstelle (einschließlich `auto_route` und `auto_redirect`) bereitstellen. Mit `nsenter` kannst du in diesen Namespace wechseln.

**7**:

Der neue [API-Dienst von sing-box](/configuration/service/api/) ist ein gRPC-Server zur Überwachung und Steuerung der laufenden sing-box-Instanz. Er stellt dieselbe Schnittstelle bereit, die auch die grafischen Clients lokal nutzen. Dazu gehören Dienststatus, Protokolle, Outbound-Gruppen (Auswahl und URL-Tests), Clash-Modus, Verbindungsverfolgung und Werkzeuge für Netzwerkqualitätstests, STUN-Tests und Tailscale-Operationen. Mit der Option [`dashboard`](/configuration/service/api/#dashboard) kann er außerdem [sing-box-dashboard](/configuration/service/api/#dashboard) herunterladen, aktualisieren und direkt über seinen Listener bereitstellen.

Die grafischen Clients können entfernte sing-box-Instanzen steuern, auf denen der API-Dienst läuft. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ist ein neuer Webclient für den API-Dienst, der sich fast genauso bedienen lässt wie die grafischen Clients. Eine öffentliche Instanz ist unter <http://sing-box-dashboard.sagernet.org> verfügbar (Kurzadresse dash.sing-box.app).

**8**:

Der neue Befehl `sing-box api` ist ein Kommandozeilenclient für den [API-Dienst](/configuration/service/api/) und bietet dieselben Funktionen wie die grafischen Clients und das Dashboard.

**9**:

Die neuen Dienste [USB/IP-Server](/configuration/service/usbip-server/) und [USB/IP-Client](/configuration/service/usbip-client/) exportieren und importieren USB-Geräte über das [USB/IP](https://usbip.sourceforge.net/)-Protokoll. Sie basieren auf [sing-usbip](https://github.com/SagerNet/sing-usbip), das Hotplug unterstützt und mit dem USB/IP-Standard kompatibel bleibt. Der Export lokaler Geräte, die in der Konfiguration ausgewählt wurden (`provider: default`), erfolgt unter Linux, Windows und macOS über die CLI und erfordert erhöhte Rechte. Unter macOS sind zusätzlich ein CGO-Build und deaktivierter Systemintegritätsschutz erforderlich. Bei `provider: dynamic` stellen die grafischen Clients oder das [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) die Geräte zur Laufzeit über den API-Dienst bereit.

**10**:

Der neue [Hysteria-Realm-Dienst](/configuration/service/hysteria-realm/) ist ein Rendezvous-Dienst für NAT-Traversal mit Hysteria2. Hysteria2-Server hinter einem NAT registrieren sich über das neue Inbound-Feld [`realm`](/configuration/inbound/hysteria2/#realm) beim Realm. Clients stellen über das neue Outbound-Feld [`realm`](/configuration/outbound/hysteria2/#realm) eine Verbindung zu diesen Servern über den Realm her. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) beschränkt Verbindungen zum Realm auf eine IP-Version. [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) hält über UPnP oder NAT-PMP eine UDP-Portzuordnung auf dem lokalen Gateway aufrecht.

**11**:

Hysteria2-Clients ahmen beim Verbindungsaufbau nun standardmäßig den QUIC-Handshake von Chrome nach. Das erschwert die Erkennung des Datenverkehrs anhand des Handshake-Fingerabdrucks. Da Chrome keine Unterstützung für Ed25519 signalisiert, schlägt der Handshake mit Servern fehl, die Ed25519-Zertifikate verwenden. Siehe [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Neu sind auch [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) und [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). Zur Verschleierung von QUIC-Verkehr steht neben `salamander` nun `gecko` mit den konfigurierbaren Feldern [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) und [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) zur Verfügung.

**12**:

Die Felder für den Antwortabgleich ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) und [`response_extra`](/configuration/dns/rule/#response_extra)) prüfen die ausgewertete DNS-Antwort. Das neue Feld [`match_response`](/configuration/dns/rule/#match_response) aktiviert sie. Die vorherige DNS-Regelaktion [`evaluate`](/configuration/dns/rule_action/#evaluate) liefert die Daten dafür. Eine [`respond`](/configuration/dns/rule_action/#respond)-Aktion kann die ausgewertete Antwort auch direkt zurückgeben.

Mit `evaluate` lässt sich jeder Antwort ein `tag` zuweisen. Damit können mehrere ausgewertete Antworten gleichzeitig vorliegen und über `match_response`-Regeln mit dem entsprechenden Tag ausgewählt werden. Das neue Feld [`race`](/configuration/dns/rule_action/#race) lässt antwortabhängige Regeln parallel konkurrieren. Die erste passende Regel greift und die übrigen Abfragen werden abgebrochen. Mit der Option `speculative` können `evaluate`- und `route`-Abfragen bereits starten, während die konkurrierenden Regeln noch ausgewertet werden.

Damit sind die alten Adressfilterfelder in DNS-Regeln (`ip_cidr` und `ip_is_private` ohne `match_response`), die alte Option `strategy` für DNS-Regelaktionen und das alte DNS-Regelelement `rule_set_ip_cidr_accept_empty` veraltet. Alle drei werden in sing-box 1.16.0 entfernt. Siehe [Migration](/migration/#adressfilterfelder-zum-antwortabgleich-migrieren-migrate-address-filter-fields-to-response-matching).

**13**:

`ip_version` und `query_type` in DNS-Regeln sowie `query_type` in referenzierten Regelsätzen gelten nun bei jeder Auswertung von DNS-Regeln. Das schließt interne Namensauflösungen ein, die keinen bestimmten DNS-Server vorgeben (etwa bei einer Routing-Regelaktion `resolve` ohne Angabe von `server`). Die Kombination dieser Felder mit einem der unter **12** als veraltet gekennzeichneten DNS-Felder in derselben DNS-Konfiguration wird nicht mehr unterstützt und beim Start abgelehnt. Siehe [Migration](/migration/#verhaltensänderungen-von-ip_version-und-query_type-in-dns-regeln-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Der Abgleich von Regelsätzen wurde bisher stets als zusammengeführter Abgleich beschrieben. Dabei gelten die Felder der Regeln eines Regelsatzes als Teil der Regel, die auf ihn verweist. Diese Beschreibung ist jedoch nur dann intuitiv, wenn ein Regelsatz genau eine `default`-Regel ohne `invert` enthält. Der zusammengeführte Abgleich ist nun auf diesen Fall beschränkt. Jeder andere referenzierte Regelsatz wird als `other field` behandelt und trifft zu, sobald eine seiner Regeln für sich genommen zutrifft. Das bisherige Verhalten war in den korrigierten Fällen praktisch undefiniert, widersprach der Intuition und war schwer nachvollziehbar. Daher betrachten wir diese Änderung nur für Konfigurationen als inkompatibel, deren Autoren selbst nicht verstanden haben, warum sie funktionierten.

**15**:

Der optimistische DNS-Cache gibt eine abgelaufene Antwort aus dem Cache sofort zurück und aktualisiert sie im Hintergrund. Dadurch verkürzen sich bei wiederholten Abfragen insbesondere die längsten Wartezeiten. Du kannst ihn in den DNS-Optionen über [`optimistic`](/configuration/dns/#optimistic) aktivieren und mit der neuen Cache-Datei-Option [`store_dns`](/configuration/experimental/cache-file/#store_dns) über Neustarts hinweg speichern. Für einzelne Abfragen steht in DNS-Regelaktionen und in der Routing-Regelaktion `resolve` außerdem das Feld [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) zur Verfügung.

Damit sind die DNS-Option `independent_cache` und die durch `store_dns` ersetzte Cache-Datei-Option `store_rdrc` veraltet. Beide werden in sing-box 1.16.0 entfernt. Siehe [Migration](/migration/#unabhängigen-dns-cache-migrieren-migrate-independent-dns-cache).

**16**:

Neu ist [`dns.timeout`](/configuration/dns/#timeout). Du kannst den Wert für einzelne Abfragen über die [DNS-Regelaktion](/configuration/dns/rule_action/#timeout) und die [Routing-Regelaktion `resolve`](/configuration/route/rule_action/#timeout) überschreiben. Außerdem gibt es in [`domain_resolver`](/configuration/shared/dial/#domain_resolver) nun das Feld `timeout`.

**17**:

Der neue [mDNS-Server](/configuration/dns/server/mdns/) sendet Anfragen per Multicast im lokalen Netzwerk. Der standardmäßige [lokale DNS-Server](/configuration/dns/server/local/) löst auch `*.local.` und die Reverse-Zonen für linklokale IPv4- und IPv6-Adressen auf. Mit der neuen Option [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) beantwortet er Anfragen für Hostnamen mit nur einem Label über die [Nachbarauflösung](/configuration/shared/neighbor/).

Das neue DNS-Regelelement [`preferred_by`](/configuration/dns/rule/#preferred_by) gleicht Domains ab, die von den angegebenen DNS-Servern als bevorzugte Namen behandelt werden. Unterstützt werden die Servertypen `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` und `resolved`.

**18**:

Neue Regelelemente gleichen LAN-Geräte über die [Nachbarauflösung](/configuration/shared/neighbor/) anhand ihrer MAC-Adresse und ihres Hostnamens ab. Sie werden unter Linux und macOS sowie in den grafischen Clients für Android und macOS unterstützt.

Siehe [Routing-Regel](/configuration/route/rule/#source_mac_address) und [DNS-Regel](/configuration/dns/rule/#source_mac_address).

**19**:

Der TUN-Inbound erhält die Optionen [`dns_mode`](/configuration/inbound/tun/#dns_mode) und [`dns_address`](/configuration/inbound/tun/#dns_address). Der Standardmodus `hijack` richtet nun die native DNS-Konfiguration der Schnittstelle auf der jeweiligen Plattform ein (`systemd-resolved` unter Linux, schnittstellenspezifisches DNS unter Windows und auf Apple-Plattformen). Außerdem fängt er DNS-Anfragen auf Systemebene ab. Unter Linux verwendet er eine `iproute2`-Regel oder bei aktiviertem `auto_redirect` DNAT über nftables, unter Windows bei aktiviertem `strict_route` WFP-Filter.

**20**:

Die neuen [UDP-NAT](/configuration/shared/udp-nat/)-Felder [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) und [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) legen das Zuordnungs- und Filterverhalten von NAT sowie die maximale Anzahl an UDP-NAT-Sitzungen für die Inbounds TUN und TProxy und den WireGuard-Endpunkt fest.

**21**:

Die Aktion `sniff` funktioniert nun beim Vorabgleich von UDP-Verbindungen.

Siehe [Vorabgleich](/configuration/shared/pre-match/#sniff).

**22**:

Die neue Option [`http_clients`](/configuration/shared/http-client/) auf oberster Ebene definiert wiederverwendbare HTTP-Clients mit Einstellungen für Engine, Version, Dialer, TLS, HTTP/2 und QUIC. Komponenten, die ausgehende HTTP-Anfragen senden, akzeptieren nun ein direkt eingebettetes HTTP-Client-Objekt oder das Tag eines Eintrags in `http_clients`. Das betrifft Remote-Regelsätze, die Zertifikatsanbieter ACME und Cloudflare Origin CA sowie `verify_client_url` bei DERP. Der HTTP-Client ersetzt die zuvor in jede Komponente eingebetteten Dial- und TLS-Felder.

[`route.default_http_client`](/configuration/route/#default_http_client) legt den Standardclient für Remote-Regelsätze fest. Der bisherige Rückgriff auf den Standard-Outbound bei vollständig leerem `http_clients` ist veraltet und wird zusammen mit der alten Option `download_detour` für Remote-Regelsätze in sing-box 1.16.0 entfernt.

**23**:

Für QUIC-basierte Outbounds ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) und HTTP-Clients mit HTTP/2 oder HTTP/3 gelten nun dieselben Parameter für [HTTP/2](/configuration/shared/http2/) und [QUIC](/configuration/shared/quic/).

Damit sind die Felder `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` und `disable_mtu_discovery` zur Feinabstimmung von Hysteria v1 veraltet. Sie werden in sing-box 1.16.0 entfernt.

**24**:

Die eingebetteten ACME-Optionen in TLS sind veraltet. An ihre Stelle tritt das System der [Zertifikatsanbieter](/configuration/shared/certificate-provider/), auf das du über das neue TLS-Feld [`certificate_provider`](/configuration/shared/tls/#certificate_provider) verweist. Der Anbieter [ACME](/configuration/shared/certificate-provider/acme/) erhält die Optionen `account_key`, `key_type`, `profile` (einschließlich Zertifikaten für IP-Adressen) und `http_client`. Für Anbieter der [DNS-01-Challenge](/configuration/shared/dns01_challenge/) kommen die Optionen `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` und `override_domain` hinzu. Siehe [Migration](/migration/#inline-acme-zu-zertifikatsanbieter-migrieren-migrate-inline-acme-to-certificate-provider).

**25**:

Siehe [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) und [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Für ausgehende TLS-Verbindungen wurden die Felder [`spoof`](/configuration/shared/tls/#spoof) und [`spoof_method`](/configuration/shared/tls/#spoof_method) hinzugefügt, für Routing-Regelaktionen die Felder [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) und [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Bei aktivierter Funktion wird vor dem eigentlichen Handshake ein gefälschtes ClientHello mit einem zugelassenen SNI gesendet, um nach SNI filternde Middleboxes zu täuschen. Unter Linux und macOS sind `CAP_NET_RAW` und `CAP_NET_ADMIN` oder Root-Rechte erforderlich, unter Windows Administratorrechte (ARM64 wird nicht unterstützt).

**27**:

Ab Windows-Build 17763 kannst du für ausgehende TLS-Verbindungen das Feld [`engine`](/configuration/shared/tls/#engine) auf den neuen Wert `windows` setzen. Der TLS-Handshake erfolgt dann über Schannel per SSPI.

Für ausgehende TLS-Verbindungen lässt sich `engine` nun auf `apple` setzen. Der TLS-Handshake erfolgt dann über `Network.framework`. Setzt du [`engine` im HTTP-Client](/configuration/shared/http-client/#engine) auf den neuen Wert `apple`, werden HTTP-Anfragen über `NSURLSession` geleitet.

**28**:

Das neue Feld [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) startet einen Tailscale-SSH-Server auf Port 22 im Tailnet. Die SSH-ACL in der Tailscale-Administrationskonsole regelt den Zugriff.

[Tailscale](/configuration/endpoint/tailscale/)-Endpunkte unterstützen nun auch [Taildrop](https://tailscale.com/kb/1106/taildrop). Empfangene Dateien werden in dem über [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) konfigurierten Verzeichnis gespeichert. Du kannst Dateien über die grafischen Clients, das Dashboard oder den Befehl `sing-box api` senden und verwalten.

**29**:

sing-box stellt nun ein [JSON-Schema](/configuration/schema/) für die Konfiguration bereit. Kompatible Editoren können damit Eingaben vervollständigen und validieren. Mit dem neuen Feld `$schema` auf oberster Ebene kannst du das zusammen mit der Dokumentation veröffentlichte Schema auswählen. Der neue Befehl `sing-box schema` erzeugt ein Schema, das zur aktuellen Binärdatei und ihren Build-Tags passt.

**30**:

Das Feld [`tag`](/configuration/rule-set/#tag) für Regelsätze akzeptiert nun eine Liste von Tags. Damit kannst du mehrere Regelsätze mit ansonsten gleichen Optionen auf einmal definieren. Der Platzhalter `{tag}` in `path` oder `url` wird durch das jeweilige Tag ersetzt. Die neue Option [`initial_path`](/configuration/rule-set/#initial_path) stellt den anfänglichen Inhalt für Remote-Regelsätze bereit.

**31**:

Der neue Client [sing-box for Desktop](/clients/desktop/) bietet denselben Bedienkomfort wie die übrigen offiziellen grafischen Clients von sing-box. Er ist für Windows ab Version 10 (x64 / x86 / arm64) und Linux (x64 / arm64 / armv7l) über [GitHub Releases](https://github.com/SagerNet/sing-box/releases) verfügbar.

**32**:

Für den iOS-Client [sing-box for Apple](/clients/apple/) gibt es nun einen Jailbreak-Build. Er ist für iOS ab 15.0 mit Rootless-Jailbreak als `.deb` über [GitHub Releases](https://github.com/SagerNet/sing-box/releases) erhältlich (`SFI-iphoneos-arm64.deb`). Anders als die Builds aus dem App Store und von TestFlight kann er einen [Tailscale-SSH-Server](/configuration/endpoint/tailscale/#ssh_server) auf dem Gerät ausführen und unterstützt den [Prozessabgleich](/configuration/route/rule/#process_name) in Routing- und DNS-Regeln.

**33**:

Linux-Pakete und Docker-Images werden nun über vier Kanäle veröffentlicht. `sing-box` / `latest` enthält die stabile Version, `sing-box-beta` / `latest-beta` die Vorabversion des stabilen Zweigs, `sing-box-testing` / `latest-testing` den Entwicklungszweig und `sing-box-oldstable` / `latest-oldstable` den vorherigen stabilen Zweig.

**34**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.14.0 mindestens Go 1.25 erforderlich.

#### 1.14.0-rc.5

* Fehlerbehebungen und Verbesserungen

#### 1.13.21

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-rc.4

* Fehlerbehebungen und Verbesserungen

#### 1.13.20

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-rc.2

* Clients für Apple-Plattformen zu einem neuen Apple-Entwicklerkonto migriert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Beim eigenständigen macOS-Client werden Profile und Einstellungen nicht übernommen. Siehe [Migration](/migration/#daten-des-eigenständigen-macos-clients-migrieren-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Fehlerbehebungen und Verbesserungen

#### 1.13.19

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-beta.16

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-beta.15

* Befehl `api` hinzugefügt **1**
* Taildrop-Unterstützung hinzugefügt **2**
* Option `listen_port` für den Tailscale-Endpunkt hinzugefügt
* Fehlerbehebungen und Verbesserungen

**1**:

Der neue Befehl `sing-box api` ist ein Kommandozeilenclient für den [API-Dienst](/configuration/service/api/) und bietet dieselben Funktionen wie die grafischen Clients und das Dashboard.

**2**:

[Tailscale](/configuration/endpoint/tailscale/)-Endpunkte unterstützen nun [Taildrop](https://tailscale.com/kb/1106/taildrop), die Dateifreigabefunktion von Tailscale. Empfangene Dateien werden in dem mit der neuen Option [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) konfigurierten Verzeichnis gespeichert (standardmäßig `Taildrop`). Du kannst Dateien über die grafischen Clients, das Dashboard oder den neuen Befehl `sing-box api` senden und verwalten.

#### 1.14.0-beta.14

* Fehlerbehebungen und Verbesserungen

#### 1.13.18

* naiveproxy auf v150.0.7871.63-1 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.14.0-beta.10

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-beta.7

* Nachahmung des QUIC-Fingerabdrucks von Chrome in Hysteria2 hinzugefügt **1**
* quic-go auf v0.61.0 aktualisiert
* tailscale auf v1.102.1 aktualisiert
* gvisor auf 20260727.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

**1**:

Hysteria2-Clients ahmen beim Verbindungsaufbau nun standardmäßig den QUIC-Handshake von Chrome nach. Das erschwert die Erkennung des Datenverkehrs anhand des Handshake-Fingerabdrucks. Da Chrome keine Unterstützung für Ed25519 signalisiert, schlägt der Handshake mit Servern fehl, die Ed25519-Zertifikate verwenden. Siehe [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Client-Metadaten werden standardmäßig aus AnyTLS-Anfragen entfernt **1**
* naiveproxy auf v150.0.7871.63-1 aktualisiert
* Fehlerbehebungen und Verbesserungen

**1**:

Wir haben festgestellt, dass der AnyTLS-Client Metadaten übermittelt, die **der quelloffene Server nicht verwendet**. Berichten zufolge erstellen einige Anbieter damit Nutzerprofile und benachteiligen bestimmte Nutzer. Wir lassen diese Angaben nun standardmäßig leer. Du kannst sie selbst anpassen. Siehe [AnyTLS-Client-Metadaten](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Client-Metadaten werden standardmäßig aus AnyTLS-Anfragen entfernt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Wir haben festgestellt, dass der AnyTLS-Client Metadaten übermittelt, die **der quelloffene Server nicht verwendet**. Berichten zufolge erstellen einige Anbieter damit Nutzerprofile und benachteiligen bestimmte Nutzer. Wir lassen diese Angaben nun standardmäßig leer. Du kannst sie selbst anpassen. Siehe [AnyTLS-Client-Metadaten](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Fehlerbehebungen und Verbesserungen

#### 1.13.15

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-beta.2

* Unterstützung für [JSON Schema](/configuration/schema/) hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

sing-box stellt nun ein JSON-Schema für die Konfiguration bereit. Kompatible Editoren können damit Eingaben vervollständigen und validieren. Mit dem neuen Feld `$schema` auf oberster Ebene kannst du das zusammen mit der Dokumentation veröffentlichte Schema auswählen. Der neue Befehl `sing-box schema` erzeugt ein Schema, das zur aktuellen Binärdatei und ihren Build-Tags passt.

Außerdem haben wir die Bedienung des JSON-Editors in den grafischen Clients für macOS, Android, Windows und Linux verbessert und eine schemabasierte Autovervollständigung hinzugefügt.

#### 1.14.0-beta.1

* Bisher undefiniertes Verhalten beim Abgleich von Regelsätzen korrigiert **1**
* Unterstützung für die parallele Auswertung von DNS-Antworten hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Der Abgleich von Regelsätzen wurde bisher stets als zusammengeführter Abgleich beschrieben. Dabei gelten die Felder der Regeln eines Regelsatzes als Teil der Regel, die auf ihn verweist. Diese Beschreibung ist jedoch nur dann intuitiv, wenn ein Regelsatz genau eine `default`-Regel ohne `invert` enthält. Der zusammengeführte Abgleich ist nun auf diesen Fall beschränkt. Jeder andere referenzierte Regelsatz wird als `other field` behandelt und trifft zu, sobald eine seiner Regeln für sich genommen zutrifft. Das bisherige Verhalten war in den korrigierten Fällen praktisch undefiniert, widersprach der Intuition und war schwer nachvollziehbar. Daher betrachten wir diese Änderung nur für Konfigurationen als inkompatibel, deren Autoren selbst nicht verstanden haben, warum sie funktionierten.

**2**:

Mit der Aktion [`evaluate`](/configuration/dns/rule_action/#evaluate) lässt sich nun jeder Antwort ein `tag` zuweisen. Damit können mehrere ausgewertete Antworten gleichzeitig vorliegen und über [`match_response`](/configuration/dns/rule/#match_response)-Regeln mit dem entsprechenden Tag ausgewählt werden. Das neue Feld [`race`](/configuration/dns/rule_action/#race) lässt antwortabhängige Regeln parallel konkurrieren. Die erste passende Regel greift und die übrigen Abfragen werden abgebrochen. Mit der neuen Option `speculative` können `evaluate`- und `route`-Abfragen bereits starten, während die konkurrierenden Regeln noch ausgewertet werden. Das verringert die Latenz, kann aber zu ungenutzten Abfragen führen.

#### 1.14.0-alpha.50

* Interoperabilität von OpenVPN verbessert **1**
* Interoperabilität von OpenConnect verbessert **2**
* Unterstützung für die Fortinet-Hostprüfung hinzugefügt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Der OpenVPN-Client und der OpenVPN-Server sind nun mit mehr bestehenden Installationen kompatibel. Dazu tragen der Modus mit statischem Schlüssel, zusätzliche ältere Verschlüsselungs- und Hashverfahren sowie OpenVPN-kompatible Prüfungen von Zertifikatszweck, Schlüsselverwendung, erweiterter Schlüsselverwendung und Zertifikatsprofil bei. Außerdem unterstützen beide weitere OpenVPN-Optionen für Tunneladressierung, MSS-Berechnung, Replay-Fenster, Timer und TLS-Neuaushandlung. Der neue [OpenVPN-DNS-Server](/configuration/dns/server/openvpn/) kann sowohl aktuelle als auch ältere DNS-Optionen von OpenVPN-Servern übernehmen. Der sing-box-Server kann beide Varianten übermitteln.

**2**:

Der OpenConnect-Client unterstützt nun bestehende Authentifizierungssitzungen, OIDC-Bearer-Authentifizierung, zusätzliche Felder für die Plattform und die Identität mobiler AnyConnect-Clients sowie AnyConnect-Komprimierung. Hinzu kommen Einstellungen für MTU, DPD- und Wiederverbindungsintervalle, TCP-Keepalive, TLS-Vertrauen und Zertifikats-Pinning. Der neue [OpenConnect-DNS-Server](/configuration/dns/server/openconnect/) kann die vom Server übermittelten Split-DNS-Resolver und bei aktivierter Option auch allgemeine Resolver übernehmen.

**3**:

Der Endpunkt [OpenConnect-Client](/configuration/endpoint/openconnect/) kann nun über die neue Option [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) Ergebnisse der Fortinet-Hostprüfung übermitteln.

#### 1.14.0-alpha.48

* SSO-Unterstützung für AnyConnect hinzugefügt **1**
* Linux-Unterstützung für den [Desktop-Client](/clients/desktop/) hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Der Endpunkt [OpenConnect-Client](/configuration/endpoint/openconnect/) unterstützt nun SSO (Single Sign-on) für Cisco-AnyConnect-Server über die grafischen Clients von sing-box.

**2**:

Der Client [sing-box for Desktop](/clients/desktop/) ist nun über [GitHub Releases](https://github.com/SagerNet/sing-box/releases) für Linux (x64 / arm64 / armv7l) verfügbar.

#### 1.14.0-alpha.47

* Unterstützung für OpenVPN-Client und -Server hinzugefügt **1**
* Unterstützung für OpenConnect-Client hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Die neuen Endpunkte [OpenVPN-Client](/configuration/endpoint/openvpn-client/) und [OpenVPN-Server](/configuration/endpoint/openvpn-server/) sind mit gängigen OpenVPN-Clients und -Servern kompatibel. Die interaktive Client-Authentifizierung ist über die grafischen Clients von sing-box und das [Dashboard](https://github.com/SagerNet/sing-box-dashboard) möglich.

**2**:

Der neue Endpunkt [OpenConnect-Client](/configuration/endpoint/openconnect/) unterstützt VPN-Server von Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure und Juniper Network Connect. Die interaktive Authentifizierung ist über die grafischen Clients von sing-box und das [Dashboard](https://github.com/SagerNet/sing-box-dashboard) möglich.

#### 1.14.0-alpha.46

* Unterstützung für mehrere Tags in Regelsätzen hinzugefügt **1**
* Neue UDP-NAT-Optionen hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Das Feld [`tag`](/configuration/rule-set/#tag) für Regelsätze akzeptiert nun eine Liste von Tags. Damit kannst du mehrere Regelsätze mit ansonsten gleichen Optionen auf einmal definieren. Der Platzhalter `{tag}` in `path` oder `url` wird durch das jeweilige Tag ersetzt.

**2**:

Die neuen [UDP-NAT](/configuration/shared/udp-nat/)-Felder [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) und [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) legen das Zuordnungs- und Filterverhalten von NAT sowie die maximale Anzahl an UDP-NAT-Sitzungen für die Inbounds TUN und TProxy und den WireGuard-Endpunkt fest.

#### 1.14.0-alpha.45

* Windows-Client verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der [Windows-Client](/clients/desktop/) enthält nun einen Updater und unterstützt die integrierte Freigabefunktion von Windows für sing-box-Profile und JSON-Dateien. Das Tailscale-SSH-Terminal wurde repariert. Im grafischen Client kann der [Tailscale-SSH-Server](/configuration/endpoint/tailscale/#ssh_server) nun Sitzungen für beliebige lokale Benutzer öffnen. Im Kommandozeilenclient bleibt dies auf den Benutzer beschränkt, unter dem sing-box läuft. Konfigurationen, die Berechtigungen ohne Netzwerkbezug nutzen, werden nun standardmäßig abgelehnt. Über einen unsicheren Modus lassen sie sich zulassen.

#### 1.14.0-alpha.44

* Unser [neuer Windows-Client](/clients/desktop/) **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der neue [Windows-Client](/clients/desktop/) bietet denselben Bedienkomfort wie die übrigen offiziellen grafischen Clients von sing-box. Er ist für Windows ab Version 10 (x64 / x86 / arm64) als Installationsprogramm über [GitHub Releases](https://github.com/SagerNet/sing-box/releases) erhältlich (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Unterstützung für Netzwerk-Namespaces hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Die neue Option [`network_namespaces`](/configuration/network-namespace/) definiert Linux-Netzwerk-Namespaces für Inbounds und Outbounds. Über ein Tag kannst du im neuen TUN-Feld [`netns`](/configuration/inbound/tun/#netns) und in den bestehenden `netns`-Feldern von [Listen](/configuration/shared/listen/#netns) und [Dial](/configuration/shared/dial/#netns) auf sie verweisen.

Der Typ [`unshare`](/configuration/network-namespace/unshare/) erstellt den Namespace beim Start ohne Root-Rechte. So kann sing-box auch ohne Root-Rechte in einem Namespace eine TUN-Schnittstelle (einschließlich `auto_route` und `auto_redirect`) bereitstellen. Mit `nsenter` kannst du in diesen Namespace wechseln.

#### 1.14.0-alpha.42

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.41

* Bridge-Unterstützung für Windows hinzugefügt **1**
* Unterstützung für `preferred_by` im Bridge-Outbound hinzugefügt **2**
* Beschränkung der IP-Version für Hysteria2-Realm-Verbindungen hinzugefügt **3**
* Portzuordnung für Hysteria2-Realm-Verbindungen hinzugefügt **4**
* Fehlerbehebungen und Verbesserungen

**1**:

Der Outbound [`bridge`](/configuration/outbound/bridge/) wird nun auch unter Windows unterstützt. Die Implementierung verwendet WinDivert und erfordert Administratorrechte.

**2**:

Der Outbound [`bridge`](/configuration/outbound/bridge/) funktioniert nun mit dem Routing-Regelelement [`preferred_by`](/configuration/route/rule/#preferred_by). Wir empfehlen, `preferred_by` als Filter in der `route`-Regel zu verwenden. Es greift nur beim [Vorabgleich](/configuration/shared/pre-match/) und schließt lokale Adressen aus, die nicht geroutet werden können.

**3**:

Das neue Feld [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) für Inbounds und Outbounds beschränkt Realm-Verbindungen (STUN, Hole Punching und den daraus resultierenden QUIC-Pfad) auf eine einzige IP-Version.

**4**:

Das neue Feld [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) für Inbounds und Outbounds hält über UPnP oder NAT-PMP eine UDP-Portzuordnung auf dem lokalen Gateway aufrecht. Hinter Gateways, die dies unterstützen, funktioniert Hole Punching dadurch zuverlässiger.

#### 1.14.0-alpha.40

* Bridge-Outbound hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der neue Outbound `bridge` ist das L3-Gegenstück zu `direct`. Er leitet L3-Verkehr (TCP, UDP und ICMP) von einer TUN-Schnittstelle oder anderen L3-Endpunkten direkt über eine Netzwerkschnittstelle nach außen, ohne ihn von Schicht 3 auf Schicht 4 umzusetzen. Er erfordert erhöhte Rechte und wird unter Linux, macOS, Android mit Root-Zugriff und iOS mit Jailbreak unterstützt.

Siehe [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Unterstützung für L3-Weiterleitung hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Aufbauend auf der in sing-box 1.13.0 eingeführten ICMP-Proxy-Unterstützung lässt sich TCP- und UDP-Verkehr von L3-Inbounds (TUN, WireGuard und Tailscale) nun direkt auf Schicht 3 an WireGuard- und Tailscale-Endpunkte weiterleiten. Die Umsetzung von Schicht 3 auf Schicht 4 entfällt.

Siehe [Vorabgleich](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Unterstützung für das Snell-Protokoll hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Surge geht davon aus, dass [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) unentdeckt bleiben kann, wenn der Quellcode geschlossen bleibt und sich das Protokoll kaum verbreitet. Im Jahr 2026 ist das bereits unmöglich. Snell bietet jedoch nach wie vor Vorteile, die andere Protokolle mit zufällig wirkendem Datenverkehr nicht haben. Dazu gehören Multiplexing mit vollständiger TCP-Semantik und vielfältige Verkehrsmuster. Um das Rad nicht neu zu erfinden, haben wir [Snell in Go implementiert](https://github.com/SagerNet/sing-snell). Bis auf den QUIC-Proxy von v5 sind alle Funktionen enthalten. Das Verhalten entspricht so weit wie möglich dem der offiziellen Implementierung und die Leistung ist mindestens ebenso gut.

Siehe [Snell-Inbound](/configuration/inbound/snell/) und [Snell-Outbound](/configuration/outbound/snell/).

#### 1.13.14

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.33

* Jailbreak-Version für iOS hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Für den iOS-Client [sing-box for Apple](/clients/apple/) gibt es nun einen Jailbreak-Build. Er ist für iOS ab 15.0 mit Rootless-Jailbreak als `.deb` über [GitHub Releases](https://github.com/SagerNet/sing-box/releases) erhältlich (`SFI-iphoneos-arm64.deb`). Anders als die Builds aus dem App Store und von TestFlight kann er einen [Tailscale-SSH-Server](/configuration/endpoint/tailscale/#ssh_server) auf dem Gerät ausführen und unterstützt den [Prozessabgleich](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` usw.) in Routing- und DNS-Regeln.

#### 1.14.0-alpha.32

* Dashboard-Unterstützung für den API-Dienst hinzugefügt **1**
* USB/IP-Dienst hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Der [API-Dienst von sing-box](/configuration/service/api/) kann nun [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) herunterladen, aktualisieren und direkt über seinen Listener bereitstellen. Das lässt sich über die neue Option [`dashboard`](/configuration/service/api/#dashboard) konfigurieren.

**2**:

Die neuen Dienste [USB/IP-Server](/configuration/service/usbip-server/) und [USB/IP-Client](/configuration/service/usbip-client/) exportieren und importieren USB-Geräte über das [USB/IP](https://usbip.sourceforge.net/)-Protokoll. Sie basieren auf [sing-usbip](https://github.com/SagerNet/sing-usbip), das Hotplug unterstützt und mit dem USB/IP-Standard kompatibel bleibt. Der Export lokaler Geräte, die in der Konfiguration ausgewählt wurden (`provider: default`), erfolgt unter Linux, Windows und macOS über die CLI und erfordert erhöhte Rechte. Unter macOS sind zusätzlich ein CGO-Build und deaktivierter Systemintegritätsschutz erforderlich. Bei `provider: dynamic` stellen die grafischen Clients für macOS und Android oder das [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) die Geräte zur Laufzeit über den API-Dienst bereit.

#### 1.14.0-alpha.31

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.30

* Neuer API-Dienst für sing-box **1**
* Apple/Android: Fernsteuerung eingeführt **2**
* Neues sing-box Dashboard **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Der neue [API-Dienst von sing-box](/configuration/service/api/) ist ein gRPC-Server zur Überwachung und Steuerung der laufenden sing-box-Instanz. Er stellt dieselbe Schnittstelle bereit, die auch die grafischen Clients lokal nutzen. Dazu gehören Dienststatus, Protokolle, Outbound-Gruppen (Auswahl und URL-Tests), Clash-Modus, Verbindungsverfolgung und Werkzeuge für Netzwerkqualitätstests, STUN-Tests und Tailscale-Operationen.

**2**:

Die grafischen Clients für Apple-Plattformen und Android können nun entfernte sing-box-Instanzen steuern, auf denen der API-Dienst läuft. Die entfernten Server (URL und geheimer Schlüssel) verwaltest du in den Einstellungen. Anschließend kannst du im Dashboard und auf den Seiten für Protokolle, Verbindungen, Gruppen und Werkzeuge zwischen dem lokalen Dienst und den entfernten Instanzen wechseln.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ist ein neuer Webclient für den API-Dienst, der sich fast genauso bedienen lässt wie die grafischen Clients. Eine öffentliche Instanz ist unter <http://sing-box-dashboard.sagernet.org> verfügbar (Kurzadresse dash.sing-box.app).

#### 1.14.0-alpha.29

* Fehlerbehebungen und Verbesserungen

#### 1.13.13

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.27

* Tailscale-SSH-Server hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Das neue Feld [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) für [Tailscale](/configuration/endpoint/tailscale/)-Endpunkte startet einen Tailscale-SSH-Server auf Port 22 im Tailnet. Die SSH-ACL in der Tailscale-Administrationskonsole regelt den Zugriff und ordnet jede Verbindung einem lokalen Benutzer zu. Das Verhalten ist plattformabhängig. iOS und tvOS werden noch nicht unterstützt. Als Wert ist `true` (entspricht `{ "enabled": true }`) oder ein Objekt möglich, das zusätzlich [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) und [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) festlegt.

#### 1.14.0-alpha.26

* Gecko-Verschleierung für Hysteria2 hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Für den [Hysteria2-Inbound](/configuration/inbound/hysteria2/#obfstype) und den [Hysteria2-Outbound](/configuration/outbound/hysteria2/#obfstype) steht neben `salamander` nun auch `gecko` zur Verschleierung von QUIC-Verkehr zur Verfügung. Bei Gecko lassen sich die Felder [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (Standardwert 512) und [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (Standardwert 1200) konfigurieren.

#### 1.14.0-alpha.25

* Kennzeichnung der Dial-Felder am Tailscale-Endpunkt als veraltet zurückgenommen und `control_http_client` entfernt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Das in `1.14.0-alpha.13` eingeführte Feld `control_http_client` für [Tailscale](/configuration/endpoint/tailscale/)-Endpunkte wurde entfernt. Die [Dial-Felder](/configuration/endpoint/tailscale/#dial-felder-dial-fields) gelten wieder als aktuell.

#### 1.13.12

* naiveproxy auf v148.0.7778.96-1 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.22

* Hysteria-Realm-Dienst und Unterstützung für NAT-Traversal in Hysteria2 hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der neue [Hysteria-Realm-Dienst](/configuration/service/hysteria-realm/) ist ein Rendezvous-Dienst für NAT-Traversal mit Hysteria2. Hysteria2-Server hinter einem NAT registrieren sich über das neue Inbound-Feld [`realm`](/configuration/inbound/hysteria2/#realm) beim Realm. Clients stellen über das neue Outbound-Feld [`realm`](/configuration/outbound/hysteria2/#realm) eine Verbindung zu diesen Servern über den Realm her.

#### 1.14.0-alpha.21

* DNS-Modus für TUN konfigurierbar gemacht und standardmäßiges Abfangen von DNS-Anfragen der Schnittstelle aktiviert **1**
* mDNS-Server hinzugefügt **2**
* DNS-Regelelement `preferred_by` hinzugefügt **3**
* Namensauflösung über Nachbargeräte für den lokalen DNS-Server hinzugefügt **4**
* NaiveProxy auf 148.0.7778.96-1 aktualisiert
* Weitere TLS-Spoofing-Methoden und Unterstützung für TLS-Spoofing in Routing-Regelaktionen hinzugefügt **5**
* Fehlerbehebungen und Verbesserungen

**1**:

Der TUN-Inbound erhält die Optionen [`dns_mode`](/configuration/inbound/tun/#dns_mode) und [`dns_address`](/configuration/inbound/tun/#dns_address). Der Standardmodus `hijack` richtet nun die native DNS-Konfiguration der Schnittstelle auf der jeweiligen Plattform ein (`systemd-resolved` unter Linux, schnittstellenspezifisches DNS unter Windows und auf Apple-Plattformen). Außerdem fängt er DNS-Anfragen auf Systemebene ab. Unter Linux verwendet er eine `iproute2`-Regel oder bei aktiviertem `auto_redirect` DNAT über nftables, unter Windows bei aktiviertem `strict_route` WFP-Filter.

**2**:

Der neue [mDNS-Server](/configuration/dns/server/mdns/) sendet Anfragen per Multicast im lokalen Netzwerk. Der standardmäßige [lokale DNS-Server](/configuration/dns/server/local/) löst auch `*.local.` und die Reverse-Zonen für linklokale IPv4- und IPv6-Adressen auf.

**3**:

Das neue DNS-Regelelement [`preferred_by`](/configuration/dns/rule/#preferred_by) gleicht Domains ab, die von den angegebenen DNS-Servern als bevorzugte Namen behandelt werden. Unterstützt werden die Servertypen `hosts`, `local`, `mdns`, `tailscale` und `resolved`. Die Beispiele für [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) und [Resolved](/configuration/dns/server/resolved/) verwenden nun dieses Regelelement anstelle der bisherigen Kombination aus `evaluate`, `ip_accept_any` und `respond`.

**4**:

Der lokale DNS-Server erhält die Option [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Für die aufgeführten Suffixe (jeweils beginnend mit `.`) beantwortet die [Nachbarauflösung](/configuration/shared/neighbor/) anstelle des vorgeschalteten DNS-Servers A- und AAAA-Anfragen für Hostnamen mit einem einzelnen Label vor dem Suffix (etwa bei `[".", ".lan"]`).

**5**:

Die [Spoofing-Methoden](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` und `wrong-timestamp` wurden hinzugefügt. Mit den neuen Optionen [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) und [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) in Routing-Regelaktionen kannst du TLS-Spoofing für einzelne Regeln ohne ausgehende TLS-Einstellungen konfigurieren.

#### 1.14.0-alpha.20

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.19

* Kommentare bleiben beim Formatieren erhalten
* Optionen für Verschlüsselungs-, MAC- und Schlüsselaustauschalgorithmen im SSH-Outbound hinzugefügt **1**
* Optionen für das Zeitlimit von DNS-Abfragen hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Neu ist [`dns.timeout`](/configuration/dns/#timeout). Du kannst den Wert für einzelne Abfragen über die [DNS-Regelaktion](/configuration/dns/rule_action/#timeout) und die [Routing-Regelaktion `resolve`](/configuration/route/rule_action/#timeout) überschreiben. Außerdem gibt es in [`domain_resolver`](/configuration/shared/dial/#domain_resolver) nun das Feld `timeout`.

#### 1.14.0-alpha.18

* Windows-TLS-Engine hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Für ausgehende TLS-Verbindungen lässt sich das Feld [`engine`](/configuration/shared/tls/#engine) nun auf `windows` setzen. Der TLS-Handshake erfolgt dann über Schannel per SSPI. Diese Funktion ist ab Windows-Build 17763 verfügbar (Windows 10 Version 1809, Windows Server 2019 oder neuer). TLS 1.3 wird erst ab Windows 11 oder Windows Server 2022 ausgehandelt.

#### 1.13.11

* In 1.13.9 eingeführten Fehler bei der Prozesssuche behoben
* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.16

* Unterstützung für ACME-Profile für IP-Adresszertifikate hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [ACME-Zertifikatsanbieter](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* In 1.13.9 eingeführten Fehler bei der Prozesssuche behoben

#### 1.14.0-alpha.15

* Unterstützung für Suchdomänen in Tailscale DNS hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Tailscale-DNS-Server](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.13

* HTTP-Client vereinheitlicht **1**
* HTTP- und TLS-Engines von Apple hinzugefügt **2**
* Parameter für HTTP/2 und QUIC vereinheitlicht **3**
* TLS-Spoofing hinzugefügt **4**
* Fehlerbehebungen und Verbesserungen

**1**:

Die neue Option [`http_clients`](/configuration/shared/http-client/) auf oberster Ebene definiert wiederverwendbare HTTP-Clients mit Einstellungen für Engine, Version, Dialer, TLS, HTTP/2 und QUIC. Komponenten, die ausgehende HTTP-Anfragen senden, akzeptieren nun ein direkt eingebettetes HTTP-Client-Objekt oder das Tag eines Eintrags in `http_clients`. Das betrifft Remote-Regelsätze, die Zertifikatsanbieter ACME und Cloudflare Origin CA, `verify_client_url` bei DERP und `control_http_client` bei Tailscale. Der HTTP-Client ersetzt die zuvor in jede Komponente eingebetteten Dial- und TLS-Felder.

[`route.default_http_client`](/configuration/route/#default_http_client) legt den Standard-HTTP-Client für Remote-Regelsätze fest. Bei leerem Wert wird der erste Eintrag in `http_clients` verwendet. Der bisherige Rückgriff auf den Standard-Outbound bei vollständig leerem `http_clients` ist veraltet und wird zusammen mit der alten Option `download_detour` für Remote-Regelsätze und den alten Dialer-Feldern der Tailscale-Endpunkte in sing-box 1.16.0 entfernt.

**2**:

Auf Apple-Plattformen steht die neue Engine `apple` an zwei voneinander unabhängigen Stellen zur Verfügung:

* Mit [`engine` im HTTP-Client](/configuration/shared/http-client/#engine) werden HTTP-Anfragen über `NSURLSession` geleitet.
* Mit [`engine`](/configuration/shared/tls/#engine) für ausgehende TLS-Verbindungen erfolgt der TLS-Handshake bei direkten TCP-Verbindungen des TLS-Clients über `Network.framework`.

Die Plattformbeschränkungen beider Engines sind beim jeweiligen Feld dokumentiert.

**3**:

Für QUIC-basierte Outbounds ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) und HTTP-Clients mit HTTP/2 oder HTTP/3 gelten nun dieselben Parameter für [HTTP/2](/configuration/shared/http2/) und [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`).

Damit sind die Felder `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` und `disable_mtu_discovery` zur Feinabstimmung von Hysteria v1 veraltet. Sie werden in sing-box 1.16.0 entfernt.

**4**:

Für ausgehende TLS-Verbindungen wurden die Felder [`spoof`](/configuration/shared/tls/#spoof) und [`spoof_method`](/configuration/shared/tls/#spoof_method) hinzugefügt. Bei aktivierter Funktion wird vor dem eigentlichen Handshake ein gefälschtes ClientHello mit einem zugelassenen SNI gesendet, um nach SNI filternde Middleboxes zu täuschen. Unter Linux und macOS sind `CAP_NET_RAW` und `CAP_NET_ADMIN` oder Root-Rechte erforderlich, unter Windows Administratorrechte (ARM64 wird nicht unterstützt). IP-Adressen als Servernamen werden abgelehnt.

#### 1.14.0-alpha.12

* FakeIP-DNS-Server gibt bei nicht konfiguriertem Adresstyp nun korrekt SUCCESS zurück
* Fehlerbehebungen und Verbesserungen

#### 1.13.8

* naiveproxy auf v147.0.7727.49-1 aktualisiert
* FakeIP-DNS-Server gibt bei nicht konfiguriertem Adresstyp nun korrekt SUCCESS zurück
* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.11

* Optimistischen DNS-Cache hinzugefügt **1**
* NaiveProxy auf 147.0.7727.49 aktualisiert
* Fehlerbehebungen und Verbesserungen

**1**:

Der optimistische DNS-Cache gibt eine abgelaufene Antwort aus dem Cache sofort zurück und aktualisiert sie im Hintergrund. Dadurch verkürzen sich bei wiederholten Abfragen insbesondere die längsten Wartezeiten. Du kannst ihn in den DNS-Optionen über [`optimistic`](/configuration/dns/#optimistic) aktivieren und mit der neuen Cache-Datei-Option [`store_dns`](/configuration/experimental/cache-file/#store_dns) über Neustarts hinweg speichern. Für einzelne Abfragen steht in DNS-Regelaktionen und in der Routing-Regelaktion `resolve` außerdem das Feld [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) zur Verfügung.

Damit sind die DNS-Option `independent_cache` und die durch `store_dns` ersetzte Cache-Datei-Option `store_rdrc` veraltet. Beide werden in sing-box 1.16.0 entfernt. Siehe [Migration](/migration/#unabhängigen-dns-cache-migrieren-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* DNS-Regelaktion `evaluate` und Felder für den Antwortabgleich hinzugefügt **1**
* `ip_version` und `query_type` gelten nun auch für interne DNS-Abfragen **2**
* Regelelement `package_name_regex` für Routing-, DNS- und Headless-Regeln hinzugefügt **3**
* cloudflared-Inbound hinzugefügt **4**
* Fehlerbehebungen und Verbesserungen

**1**:

Die Felder für den Antwortabgleich ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) und [`response_extra`](/configuration/dns/rule/#response_extra)) prüfen die ausgewertete DNS-Antwort. Das neue Feld [`match_response`](/configuration/dns/rule/#match_response) aktiviert sie. Die vorherige DNS-Regelaktion [`evaluate`](/configuration/dns/rule_action/#evaluate) liefert die Daten dafür. Eine [`respond`](/configuration/dns/rule_action/#respond)-Aktion kann die ausgewertete Antwort auch direkt zurückgeben.

Damit sind die alten Adressfilterfelder in DNS-Regeln (`ip_cidr` und `ip_is_private` ohne `match_response`), die alte Option `strategy` für DNS-Regelaktionen und das alte DNS-Regelelement `rule_set_ip_cidr_accept_empty` veraltet. Alle drei werden in sing-box 1.16.0 entfernt. Siehe [Migration](/migration/#adressfilterfelder-zum-antwortabgleich-migrieren-migrate-address-filter-fields-to-response-matching).

**2**:

`ip_version` und `query_type` in DNS-Regeln sowie `query_type` in referenzierten Regelsätzen gelten nun bei jeder Auswertung von DNS-Regeln. Das schließt interne Namensauflösungen ein, die keinen bestimmten DNS-Server vorgeben (etwa bei einer Routing-Regelaktion `resolve` ohne Angabe von `server`). Die Kombination dieser Felder mit einem der unter **1** als veraltet gekennzeichneten DNS-Felder in derselben DNS-Konfiguration wird nicht mehr unterstützt und beim Start abgelehnt. Siehe [Migration](/migration/#verhaltensänderungen-von-ip_version-und-query_type-in-dns-regeln-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Siehe [Routing-Regel](/configuration/route/rule/#package_name_regex), [DNS-Regel](/configuration/dns/rule/#package_name_regex) und [Headless-Regel](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Siehe [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Fehlerbehebungen und Verbesserungen

#### 1.13.6

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.8

* BBR-Profil und zufällige Intervalle für Portwechsel in Hysteria2 hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Hysteria2-Inbound](/configuration/inbound/hysteria2/#bbr_profile) und [Hysteria2-Outbound](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.7

* Fehlerbehebungen und Verbesserungen

#### 1.13.4

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.4

* ACME-Unterstützung auf das System für Zertifikatsanbieter umgestellt **1**
* Zertifikatsanbieter für Cloudflare Origin CA hinzugefügt **2**
* Zertifikatsanbieter für Tailscale hinzugefügt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Zertifikatsanbieter](/configuration/shared/certificate-provider/) und [Migration](/migration/#inline-acme-zu-zertifikatsanbieter-migrieren-migrate-inline-acme-to-certificate-provider).

**2**:

Siehe [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Siehe [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* APK-Pakete für OpenWrt und Alpine in die Veröffentlichung aufgenommen **1**
* Unterstützung für macOS 10.13 High Sierra zurückportiert **2**
* OCM-Dienst: WebSocket-Unterstützung für die Responses API hinzugefügt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Die Dateinamen der APK-Pakete für Alpine enthalten `linux`. So lassen sie sich von den OpenWrt-APKs mit dem Präfix `openwrt` unterscheiden:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Die Binärdateien für ältere macOS-Versionen (mit dem Suffix `-legacy-macos-10.13`) unterstützen nun macOS 10.13 High Sierra. Sie werden mit Go 1.25 und Patches aus [SagerNet/go](https://github.com/SagerNet/go) erstellt.

**3**:

Siehe [OCM](/configuration/service/ocm).

#### 1.12.24

* Fehlerbehebungen und Verbesserungen

#### 1.14.0-alpha.2

* APK-Pakete für OpenWrt und Alpine in die Veröffentlichung aufgenommen **1**
* Unterstützung für macOS 10.13 High Sierra zurückportiert **2**
* OCM-Dienst: WebSocket-Unterstützung für die Responses API hinzugefügt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Die Dateinamen der APK-Pakete für Alpine enthalten `linux`. So lassen sie sich von den OpenWrt-APKs mit dem Präfix `openwrt` unterscheiden:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Die Binärdateien für ältere macOS-Versionen (mit dem Suffix `-legacy-macos-10.13`) unterstützen nun macOS 10.13 High Sierra. Sie werden mit Go 1.25 und Patches aus [SagerNet/go](https://github.com/SagerNet/go) erstellt.

**3**:

Siehe [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Regelelemente `source_mac_address` und `source_hostname` hinzugefügt **1**
* TUN-Optionen `include_mac_address` und `exclude_mac_address` hinzugefügt **2**
* NaiveProxy auf 145.0.7632.159 aktualisiert **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Neue Regelelemente gleichen LAN-Geräte über die Nachbarauflösung anhand ihrer MAC-Adresse und ihres Hostnamens ab. Sie werden unter Linux und macOS sowie in den grafischen Clients für Android und macOS unterstützt.

Siehe [Routing-Regel](/configuration/route/rule/#source_mac_address), [DNS-Regel](/configuration/dns/rule/#source_mac_address) und [Nachbarauflösung](/configuration/shared/neighbor/).

**2**:

Das TUN-Routing lässt sich anhand der MAC-Adresse auf bestimmte Geräte beschränken. Ebenso kannst du Geräte ausschließen. Nur unter Linux mit aktiviertem `auto_route` und `auto_redirect` verfügbar.

Siehe [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Diese Aktualisierung der Chromium-Codebasis wird von Project S gepflegt. Sie ist kein offizielles Update von NaiveProxy.

#### 1.13.2

* Fehlerbehebungen und Verbesserungen

#### 1.13.1

* Fehlerbehebungen und Verbesserungen

#### 1.12.14

* Fehlerbehebungen zurückportiert

#### 1.13.0

Wichtige Änderungen seit 1.12:

* NaiveProxy-Outbound hinzugefügt **1**
* Unterstützung für den Vorabgleich bei `auto_redirect` hinzugefügt **2**
* `auto_redirect` verbessert **3**
* Zertifikatsoption für den Chrome Root Store hinzugefügt **4**
* Neue Optionen für Anbieter der ACME-DNS-01-Challenge hinzugefügt **5**
* Unterstützung für den WLAN-Status unter Linux und Windows hinzugefügt **6**
* TLS-Optionen für bevorzugte Kurven, Public-Key-Pinning mit SHA-256, mTLS und `query_server_name` bei ECH hinzugefügt **7**
* kTLS-Unterstützung hinzugefügt **8**
* Proxy-Unterstützung für ICMP-Echo (Ping) hinzugefügt **9**
* Regelelemente `interface_address`, `network_interface_address` und `default_interface_address` hinzugefügt **10**
* Routing-Regelelement `preferred_by` hinzugefügt **11**
* DNS-Server `local` verbessert **12**
* Optionen `disable_tcp_keep_alive`, `tcp_keep_alive` und `tcp_keep_alive_interval` für Listen- und Dial-Felder hinzugefügt **13**
* Option `bind_address_no_port` für Dial-Felder hinzugefügt **14**
* Optionen für Systemschnittstelle, Relay-Server und Ankündigung von Tags am Tailscale-Endpunkt hinzugefügt **15**
* Dienst Claude Code Multiplexer hinzugefügt **16**
* Dienst OpenAI Codex Multiplexer hinzugefügt **17**
* Apple/Android: Grafische Benutzeroberfläche überarbeitet
* Apple/Android: Unterstützung für das Teilen von Konfigurationen über [QRS](https://github.com/qifi-dev/qrs) hinzugefügt
* Android: Schutz vor VPN-Erkennung über Xposed hinzugefügt
* Unterstützung für go1.23 eingestellt **18**
* Unterstützung für Android 5.0 eingestellt **19**
* uTLS auf v1.8.2 aktualisiert **20**
* quic-go auf v0.59.0 aktualisiert
* gVisor auf v20250811 aktualisiert
* Tailscale auf v1.92.4 aktualisiert

**1**:

Der NaiveProxy-Outbound unterstützt nun QUIC, ECH, UDP über TCP und eine konfigurierbare QUIC-Überlastungssteuerung.

Nur auf Apple-Plattformen, unter Android und Windows sowie auf einigen Linux-Architekturen verfügbar. Jede Windows-Version enthält `libcronet.dll`. Stelle sicher, dass sich die Datei im selben Verzeichnis wie `sing-box.exe` oder in einem der in `PATH` aufgeführten Verzeichnisse befindet.

Siehe [NaiveProxy-Outbound](/configuration/outbound/naive/).

**2**:

Mit `auto_redirect` kannst du Verbindungen nun anhand von Routing-Regeln an sing-box vorbeileiten.

Dafür gibt es die neue Regelaktion `bypass`. Trifft die Regel beim Vorabgleich zu, wird die Verbindung direkt unter Umgehung von sing-box aufgebaut.

Diese Funktion erfordert Linux mit aktiviertem `auto_redirect`.

Siehe [Vorabgleich](/configuration/shared/pre-match/) und [Regelaktion](/configuration/route/rule_action/#bypass).

**3**:

Um Kompatibilitätsprobleme zu beheben, lehnt `auto_redirect` MPTCP-Verbindungen nun standardmäßig ab. Mit der neuen Option `exclude_mptcp` kannst du diese Verbindungen an sing-box vorbeileiten.

Eine zusätzliche iproute2-Regel wird nach den Standardregeln des Systems (32766: main, 32767: default) geprüft. Findet sich in den Systemtabellen keine Route, wird der Datenverkehr über die Routing-Tabelle von sing-box geleitet. Den Regelindex kannst du über `auto_redirect_iproute2_fallback_rule_index` anpassen (Standardwert 32768).

Siehe [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Neben `mozilla` steht nun `chrome` als Zertifikatsspeicher zur Verfügung. Beide Speicher filtern Zertifikate von Zertifizierungsstellen mit Sitz in China heraus.

Siehe [Zertifikate](/configuration/certificate/#store).

**5**:

Siehe [DNS-01-Challenge](/configuration/shared/dns01_challenge/).

**6**:

sing-box kann nun unter Linux und Windows den WLAN-Status überwachen und so Routing-Regeln anhand von `wifi_ssid` und `wifi_bssid` anwenden.

Siehe [WLAN-Status](/configuration/shared/wifi-state/).

**7**:

Siehe [TLS](/configuration/shared/tls/).

**8**:

Für eingehende TLS-Verbindungen gibt es die neuen Optionen `kernel_tx` und `kernel_rx`. Unter Linux ab 5.1 mit TLS 1.3 lässt sich damit die TLS-Verarbeitung über `splice(2)` an den Kernel auslagern.

Siehe [TLS](/configuration/shared/tls/).

**9**:

sing-box kann nun ICMP-Echo-Anfragen (Ping) per Proxy weiterleiten. Für Routing-Regeln gibt es den neuen Netzwerktyp `icmp`. Unterstützt wird die Weiterleitung von den Inbounds TUN, WireGuard und Tailscale an die Outbounds Direct, WireGuard und Tailscale. Auch die Aktion `reject` kann ICMP-Echo-Anfragen beantworten.

**10**:

Neue Regelelemente zum Abgleich anhand der IP-Adressen von Schnittstellen, verfügbar in Routing-Regeln, DNS-Regeln und Regelsätzen.

**11**:

Gleicht die bevorzugten Routen der Outbounds ab. Bei Tailscale sind das MagicDNS-Domains und die zulässigen IP-Adressen der Peers, bei WireGuard die zulässigen IP-Adressen der Peers.

**12**:

Der DNS-Server `local` verwendet nun die native Namensauflösung der jeweiligen Plattform. Auf Apple-Plattformen kommt `getaddrinfo`/libresolv zum Einsatz, unter Linux systemd-resolved über D-Bus. Mit der neuen Option `prefer_go` kannst du dieses Verhalten deaktivieren.

Siehe [Lokales DNS](/configuration/dns/server/local/).

**13**:

Die standardmäßige Wartezeit bis zum ersten TCP-Keepalive wurde von 10 auf 5 Minuten verkürzt.

Siehe [Dial-Felder](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Beim expliziten Binden an eine Quelladresse wird nun die Linux-Socket-Option `IP_BIND_ADDRESS_NO_PORT` unterstützt.

Dadurch lässt sich derselbe Quellport für mehrere Verbindungen wiederverwenden. So skaliert der Proxy bei vielen gleichzeitigen Verbindungen besser.

Siehe [Dial-Felder](/configuration/shared/dial/#bind_address_no_port).

**15**:

Der Tailscale-Endpunkt kann nun eine TUN-Schnittstelle im System erstellen, um den Datenverkehr direkt zu verarbeiten. Für eingehende Relay-Verbindungen gibt es die neuen Optionen `relay_server_port` und `relay_server_static_endpoints`, für die Ankündigung von ACL-Tags die neue Option `advertise_tags`.

Siehe [Tailscale-Endpunkt](/configuration/endpoint/tailscale/).

**16**:

Mit dem Dienst CCM (Claude Code Multiplexer) kannst du über selbst festgelegte Tokens aus der Ferne auf dein lokales Claude-Code-Abonnement zugreifen. Die OAuth-Authentifizierung auf den entfernten Clients entfällt.

Siehe [CCM](/configuration/service/ccm).

**17**:

Siehe [OCM](/configuration/service/ocm).

**18**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.13.0 mindestens Go 1.24 erforderlich.

**19**:

Aufgrund des hohen Wartungsaufwands wird sing-box 1.13.0 die letzte Version sein, die Android 5.0 unterstützt, und auch das nur über einen separaten Legacy-Build (mit dem Suffix `-legacy-android-5`).

Die Mindestversion für eigenständige Binärdateien wurde auf Android 6.0 angehoben, da Termux Android 7.0 oder neuer voraussetzt.

**20**:

Dieses Update ergänzt die fehlende Padding-Erweiterung für die Fingerabdrücke von Chrome ab Version 120.

Außerdem warnt die Dokumentation nun vor Schwachstellen von uTLS beim Fingerprinting. Wegen grundlegender Einschränkungen der Architektur empfehlen wir uTLS nicht zur Umgehung von Zensur. Verwende zum Schutz vor TLS-Fingerprinting stattdessen NaiveProxy.

#### 1.12.23

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-rc.5

* Unterstützung für `mipsle`, `mips64le`, `riscv64` und `loong64` im NaiveProxy-Outbound hinzugefügt

#### 1.12.22

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-rc.3

* Fehlerbehebungen und Verbesserungen

#### 1.12.21

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-rc.2

* Fehlerbehebungen und Verbesserungen

#### 1.12.20

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-rc.1

* Fehlerbehebungen und Verbesserungen

#### 1.12.19

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-beta.8

* Fallback-Routing-Regel für `auto_redirect` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Eine zusätzliche iproute2-Regel wird nach den Standardregeln des Systems (32766: main, 32767: default) geprüft. Findet sich in den Systemtabellen keine Route, wird der Datenverkehr über die Routing-Tabelle von sing-box geleitet.

Den Regelindex kannst du über `auto_redirect_iproute2_fallback_rule_index` anpassen (Standardwert 32768).

#### 1.12.18

* Fallback-Routing-Regel für `auto_redirect` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Eine zusätzliche iproute2-Regel wird nach den Standardregeln des Systems (32766: main, 32767: default) geprüft. Findet sich in den Systemtabellen keine Route, wird der Datenverkehr über die Routing-Tabelle von sing-box geleitet.

Den Regelindex kannst du über `auto_redirect_iproute2_fallback_rule_index` anpassen (Standardwert 32768).

#### 1.13.0-beta.6

* uTLS auf v1.8.2 aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Dieses Update ergänzt die fehlende Padding-Erweiterung für die Fingerabdrücke von Chrome ab Version 120.

Außerdem warnt die Dokumentation nun vor Schwachstellen von uTLS beim Fingerprinting. Wegen grundlegender Einschränkungen der Architektur empfehlen wir uTLS nicht zur Umgehung von Zensur. Verwende zum Schutz vor TLS-Fingerprinting stattdessen NaiveProxy.

#### 1.12.17

* uTLS auf v1.8.2 aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Dieses Update ergänzt die fehlende Padding-Erweiterung für die Fingerabdrücke von Chrome ab Version 120.

Außerdem warnt die Dokumentation nun vor Schwachstellen von uTLS beim Fingerprinting. Wegen grundlegender Einschränkungen der Architektur empfehlen wir uTLS nicht zur Umgehung von Zensur. Verwende zum Schutz vor TLS-Fingerprinting stattdessen NaiveProxy.

#### 1.13.0-beta.5

* Fehlerbehebungen und Verbesserungen

#### 1.12.16

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-beta.4

* Apple/Android: Unterstützung für das Teilen von Konfigurationen über [QRS](https://github.com/qifi-dev/qrs) hinzugefügt
* Android: Schutz vor VPN-Erkennung über Xposed hinzugefügt
* quic-go auf v0.59.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.13.0-beta.2

* Option `bind_address_no_port` für Dial-Felder hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Beim expliziten Binden an eine Quelladresse wird nun die Linux-Socket-Option `IP_BIND_ADDRESS_NO_PORT` unterstützt.

Dadurch lässt sich derselbe Quellport für mehrere Verbindungen wiederverwenden. So skaliert der Proxy bei vielen gleichzeitigen Verbindungen besser.

Siehe [Dial-Felder](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Unterstützung für eine Systemschnittstelle am Tailscale-Endpunkt hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der Tailscale-Endpunkt kann nun eine TUN-Schnittstelle im System erstellen, um den Datenverkehr direkt zu verarbeiten.

Siehe [Tailscale-Endpunkt](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.36

* quic-go auf v0.57.1 zurückgestuft
* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.35

* Unterstützung für den Vorabgleich bei `auto_redirect` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Mit `auto_redirect` kannst du Verbindungen nun anhand von Routing-Regeln an sing-box vorbeileiten.

Dafür gibt es die neue Regelaktion `bypass`. Trifft die Regel beim Vorabgleich zu, wird die Verbindung direkt unter Umgehung von sing-box aufgebaut.

Diese Funktion erfordert Linux mit aktiviertem `auto_redirect`.

Siehe [Vorabgleich](/configuration/shared/pre-match/) und [Regelaktion](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Zertifikatsoption für den Chrome Root Store hinzugefügt **1**
* Neue Optionen für Anbieter der ACME-DNS-01-Challenge hinzugefügt **2**
* Unterstützung für den WLAN-Status unter Linux und Windows hinzugefügt **3**
* naiveproxy auf 143.0.7499.109 aktualisiert
* quic-go auf v0.58.0 aktualisiert
* tailscale auf v1.92.4 aktualisiert
* Unterstützung für go1.23 eingestellt **4**
* Unterstützung für Android 5.0 eingestellt **5**

**1**:

Neben `mozilla` steht nun `chrome` als Zertifikatsspeicher zur Verfügung. Beide Speicher filtern Zertifikate von Zertifizierungsstellen mit Sitz in China heraus.

Siehe [Zertifikate](/configuration/certificate/#store).

**2**:

Siehe [DNS-01-Challenge](/configuration/shared/dns01_challenge/).

**3**:

sing-box kann nun unter Linux und Windows den WLAN-Status überwachen und so Routing-Regeln anhand von `wifi_ssid` und `wifi_bssid` anwenden.

Siehe [WLAN-Status](/configuration/shared/wifi-state/).

**4**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.13.0 mindestens Go 1.24 erforderlich.

**5**:

Aufgrund des hohen Wartungsaufwands wird sing-box 1.13.0 die letzte Version sein, die Android 5.0 unterstützt, und auch das nur über einen separaten Legacy-Build (mit dem Suffix `-legacy-android-5`).

Die Mindestversion für eigenständige Binärdateien wurde auf Android 6.0 angehoben, da Termux Android 7.0 oder neuer voraussetzt.

#### 1.12.14

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.33

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.32

* Option `certificate_public_key_sha256` aus dem NaiveProxy-Outbound entfernt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Selbstsignierte Zertifikate verändern das Verkehrsverhalten erheblich und machen damit den von NaiveProxy angestrebten Schutz vor Verkehrsanalyse zunichte. Aus diesem Grund und wegen des Wartungsaufwands ist es nicht sinnvoll, `certificate_public_key_sha256` weiterhin zu unterstützen. Die Option sollte die Verwendung selbstsignierter Zertifikate vereinfachen.

#### 1.13.0-alpha.31

* QUIC-Unterstützung für den NaiveProxy-Outbound hinzugefügt **1**
* Option zur QUIC-Überlastungssteuerung für NaiveProxy hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Der NaiveProxy-Outbound unterstützt nun QUIC.

Siehe [NaiveProxy-Outbound](/configuration/outbound/naive/#quic).

**2**:

Beim NaiveProxy-Inbound und -Outbound kannst du nun den Algorithmus für die QUIC-Überlastungssteuerung konfigurieren. Zur Auswahl stehen unter anderem BBR und BBRv2.

Siehe [NaiveProxy-Inbound](/configuration/inbound/naive/#quic_congestion_control) und [NaiveProxy-Outbound](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* ECH-Unterstützung für den NaiveProxy-Outbound hinzugefügt **1**
* Option `tls.ech.query_server_name` hinzugefügt **2**
* Fehler im NaiveProxy-Outbound unter Windows behoben **3**
* Dienst OpenAI Codex Multiplexer hinzugefügt **4**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [NaiveProxy-Outbound](/configuration/outbound/naive/#tls).

**2**:

Siehe [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Jede Windows-Version enthält nun `libcronet.dll`. Stelle sicher, dass sich die Datei im selben Verzeichnis wie `sing-box.exe` oder in einem der in `PATH` aufgeführten Verzeichnisse befindet.

**4**:

Siehe [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Unterstützung für UDP über TCP im NaiveProxy-Outbound hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [NaiveProxy-Outbound](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* NaiveProxy-Outbound hinzugefügt **1**
* Optionen `disable_tcp_keep_alive`, `tcp_keep_alive` und `tcp_keep_alive_interval` für Dial-Felder hinzugefügt **2**
* Standardwartezeit bis zum ersten TCP-Keepalive von 10 auf 5 Minuten verkürzt
* quic-go auf v0.57.1 aktualisiert
* Fehlerbehebungen und Verbesserungen

**1**:

Nur auf Apple-Plattformen, unter Android und Windows sowie auf einigen Linux-Architekturen verfügbar.

Siehe [NaiveProxy-Outbound](/configuration/outbound/naive/).

**2**:

Siehe [Dial-Felder](/configuration/shared/dial/#tcp_keep_alive).

* __Aus Gründen, die nichts mit der Technik zu tun haben, können wir die eigenständige Version des macOS-Clients derzeit leider nicht von Apple notarisieren lassen. Da Systemerweiterungen nur mit einer Signatur funktionieren, mussten wir die Veröffentlichung dieser Version vorübergehend aussetzen.__

__Wir planen, das Problem bei der Veröffentlichung im App Store zu beheben und einen neuen eigenständigen Desktop-Client herauszubringen. Bis dahin sind die Clients nur über TestFlight verfügbar, es sei denn, du bist Mitglied im Apple Developer Program und kompilierst sie selbst aus dem Quellcode.__

#### 1.12.13

* Fehler im Naive-Inbound behoben
* Fehlerbehebungen und Verbesserungen

__Aus Gründen, die nichts mit der Technik zu tun haben, können wir die eigenständige Version des macOS-Clients derzeit leider nicht von Apple notarisieren lassen. Da Systemerweiterungen nur mit einer Signatur funktionieren, mussten wir die Veröffentlichung dieser Version vorübergehend aussetzen.__

__Wir planen, das Problem bei der Veröffentlichung im App Store zu beheben und einen neuen eigenständigen Desktop-Client herauszubringen. Bis dahin sind die Clients nur über TestFlight verfügbar, es sei denn, du bist Mitglied im Apple Developer Program und kompilierst sie selbst aus dem Quellcode.__

#### 1.12.12

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.26

* quic-go auf v0.55.0 aktualisiert
* Speicherleck in Hysteria2 behoben
* Fehlerbehebungen und Verbesserungen

#### 1.12.11

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.24

* Dienst Claude Code Multiplexer hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Mit dem Dienst CCM (Claude Code Multiplexer) kannst du über selbst festgelegte Tokens aus der Ferne auf dein lokales Claude-Code-Abonnement zugreifen. Die OAuth-Authentifizierung auf den entfernten Clients entfällt.

Siehe [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Kompatibilitätsprobleme mit MPTCP behoben **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Um Kompatibilitätsprobleme zu beheben, lehnt `auto_redirect` MPTCP-Verbindungen nun standardmäßig ab. Mit der neuen Option `exclude_mptcp` kannst du diese Verbindungen an sing-box vorbeileiten.

Siehe [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* uTLS auf v1.8.1 aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Dieses Update behebt ein kritisches Problem, durch das sich nachgeahmte Chrome-Fingerabdrücke erkennen ließen. Siehe <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* uTLS auf v1.8.1 aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Dieses Update behebt ein kritisches Problem, durch das sich nachgeahmte Chrome-Fingerabdrücke erkennen ließen. Siehe <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Fehlende mTLS-Unterstützung in den Client-Optionen ergänzt **1**
* Fehlerbehebungen und Verbesserungen

Siehe [TLS](/configuration/shared/tls/).

#### 1.12.9

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.16

* TLS-Optionen für bevorzugte Kurven, Public-Key-Pinning mit SHA-256 und mTLS hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

Siehe [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* quic-go auf v0.54.0 aktualisiert
* gVisor auf v20250811 aktualisiert
* Tailscale auf v1.86.5 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.12.8

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.11

* Fehlerbehebungen und Verbesserungen

#### 1.12.5

* Fehlerbehebungen und Verbesserungen

#### 1.13.0-alpha.10

* kTLS-Unterstützung verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

kTLS ist nun mit benutzerdefinierten TLS-Implementierungen außer uTLS kompatibel.

#### 1.12.4

* Fehlerbehebungen und Verbesserungen

#### 1.12.3

* Fehlerbehebungen und Verbesserungen

#### 1.12.2

* Fehlerbehebungen und Verbesserungen

#### 1.12.1

* Fehlerbehebungen und Verbesserungen

#### 1.12.0

* DNS-Server überarbeitet **1**
* Optionen für die Domainauflösung hinzugefügt**2**
* Unterstützung für TLS-Fragmentierung und TLS-Record-Fragmentierung in den Routing-Optionen und den TLS-Optionen für ausgehende Verbindungen hinzugefügt **3**
* Zertifikatsoptionen hinzugefügt **4**
* Tailscale-Endpunkt und -DNS-Server hinzugefügt **5**
* Unterstützung für go1.22 eingestellt **6**
* AnyTLS-Protokoll hinzugefügt **7**
* Auf die ECH-Implementierung der Standardbibliothek umgestellt **8**
* NTP-Sniffer hinzugefügt **9**
* Unterstützung für Platzhalter im SNI des ShadowTLS-Inbounds hinzugefügt **10**
* `auto_redirect` verbessert **11**
* Steuerungsoptionen für Listener hinzugefügt **12**
* DERP-Dienst hinzugefügt **13**
* Resolved-Dienst und -DNS-Server hinzugefügt **14**
* SSM-API-Dienst hinzugefügt **15**
* Unterstützung für Loopback-Adressen in TUN hinzugefügt **16**
* TUN-Leistung auf Apple-Plattformen verbessert **17**
* quic-go auf v0.52.0 aktualisiert
* gVisor auf 20250319.0 aktualisiert
* Informationen zur Verfügbarkeit der grafischen Clients in den App-Stores aktualisiert **18**

**1**:

Die DNS-Server wurden für mehr Leistung und bessere Skalierbarkeit überarbeitet.

Siehe [DNS-Server](/configuration/dns/server/).

Hinweise zur Umstellung findest du unter [Auf die neuen DNS-Serverformate migrieren](/migration/#zu-neuen-dns-server-formaten-migrieren-migrate-to-new-dns-server-formats).

Die Unterstützung für die alten Formate wird in sing-box 1.14.0 entfernt.

**2**:

Die bisherigen DNS-Regeln mit `outbound` sind veraltet und lassen sich durch die neue Option `domain_resolver` ersetzen.

Siehe [Dial-Felder](/configuration/shared/dial/#domain_resolver) und [Routing](/configuration/route/#default_domain_resolver).

Hinweise zur Umstellung findest du unter [Outbound-Regelelemente in DNS-Regeln auf den Domain-Resolver umstellen](/migration/#outbound-dns-regelelemente-zum-domain-resolver-migrieren-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Siehe [Routing-Aktion](/configuration/route/rule_action/#tls_fragment) und [TLS](/configuration/shared/tls/).

**4**:

Mit den neuen Zertifikatsoptionen kannst du die Standardliste vertrauenswürdiger X.509-CA-Zertifikate verwalten.

Bei der Zertifikatsliste des Systems wurde ein Fehler behoben, durch den Go unter Android die vertrauenswürdigen Zertifikate nicht korrekt einlas.

Alternativ kannst du die Mozilla Included List verwenden oder selbst vertrauenswürdige Zertifikate hinzufügen.

Siehe [Zertifikate](/configuration/certificate/).

**5**:

Siehe [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.12.0 mindestens Go 1.23 erforderlich.

Für Nutzer von Windows 7 werden die Legacy-Binärdateien weiterhin mit Go 1.23 und Patches aus [MetaCubeX/go](https://github.com/MetaCubeX/go) kompiliert.

**7**:

Das neue AnyTLS-Protokoll soll typische Merkmale von TLS-Proxy-Verkehr abschwächen und bringt ein neues Multiplexing-Verfahren mit.

Siehe [AnyTLS-Inbound](/configuration/inbound/anytls/) und [AnyTLS-Outbound](/configuration/outbound/anytls/).

**8**:

Siehe [TLS](/configuration/shared/tls).

Das Build-Tag `with_ech` wird nicht mehr benötigt und wurde entfernt.

**9**:

Siehe [Protokollerkennung](/configuration/route/sniff/).

**10**:

Siehe [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` behebt nun Kompatibilitätsprobleme zwischen TUN und Docker-Bridge-Netzwerken. Siehe [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Du kannst nun `bind_interface`, `routing_mark` und `reuse_addr` in den Listen-Feldern festlegen.

Siehe [Listen-Felder](/configuration/shared/listen/).

**13**:

Der DERP-Dienst ist ein Tailscale-DERP-Server, ähnlich wie [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Siehe [DERP-Dienst](/configuration/service/derp/).

**14**:

Der Resolved-Dienst bildet den D-Bus-Dienst von systemd-resolved nach, um DNS-Einstellungen von anderen Programmen (etwa NetworkManager) zu empfangen und DNS-Namen aufzulösen.

Siehe [Resolved-Dienst](/configuration/service/resolved/) und [Resolved-DNS-Server](/configuration/dns/server/resolved/).

**15**:

Der SSM-API-Dienst ist ein REST-API-Server zur Verwaltung von Shadowsocks-Servern.

Siehe [SSM-API-Dienst](/configuration/service/ssm-api/).

**16**:

TUN implementiert nun StosVPN von SideStore.

Siehe [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Wir haben die Leistung des TUN-Inbounds auf Apple-Plattformen deutlich verbessert, insbesondere beim gVisor-Stack.

Die folgenden Werte wurden mit [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) auf einem MacBook Pro mit M4 gemessen.

| Version | Netzwerkstack | MTU | Senderate | Empfangsrate |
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

Wir haben weiterhin Probleme, unsere sing-box-Apps im App Store und im Play Store zu aktualisieren. Wir gehen davon aus, dass wir die Apps erst wieder dort anbieten können, wenn wir sie neu geschrieben und erneut eingereicht haben. Nach dieser Veröffentlichung wiederholen wir diesen Hinweis daher nur noch, wenn es Neuigkeiten gibt.

### 1.11.15

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.32

* TUN-Leistung auf Apple-Plattformen verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Wir haben die Leistung des TUN-Inbounds auf Apple-Plattformen deutlich verbessert, insbesondere beim gVisor-Stack.

### 1.11.14

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.24

* `tls_fragment` und `tls_record_fragment` lassen sich nun gleichzeitig aktivieren **1**
* Zusätzliche Fragmentierungsoptionen für die TLS-Clientkonfiguration hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Nur zur Fehlersuche gedacht. Wir empfehlen, diese Option zu deaktivieren, wenn die Record-Fragmentierung funktioniert.

Siehe [Routing-Aktion](/configuration/route/rule_action/#tls_fragment).

**2**:

Siehe [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Unterstützung für Loopback-Adressen in TUN hinzugefügt **1**
* Cache-Unterstützung für ssm-api hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

TUN implementiert nun StosVPN von SideStore.

Siehe [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Siehe [SSM-API-Dienst](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Fehlende Option `home` für den DERP-Dienst ergänzt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Du kannst nun wie mit dem Schalter `-home` von derper festlegen, was auf der DERP-Startseite angezeigt wird.

Siehe [DERP](/configuration/service/derp/#home).

### 1.11.13

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.17

* quic-go auf v0.52.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.12.0-beta.15

* DERP-Dienst hinzugefügt **1**
* Resolved-Dienst und -DNS-Server hinzugefügt **2**
* SSM-API-Dienst hinzugefügt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Der DERP-Dienst ist ein Tailscale-DERP-Server, ähnlich wie [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Siehe [DERP-Dienst](/configuration/service/derp/).

**2**:

Der Resolved-Dienst bildet den D-Bus-Dienst von systemd-resolved nach, um DNS-Einstellungen von anderen Programmen (etwa NetworkManager) zu empfangen und DNS-Namen aufzulösen.

Siehe [Resolved-Dienst](/configuration/service/resolved/) und [Resolved-DNS-Server](/configuration/dns/server/resolved/).

**3**:

Der SSM-API-Dienst ist ein REST-API-Server zur Verwaltung von Shadowsocks-Servern.

Siehe [SSM-API-Dienst](/configuration/service/ssm-api/).

### 1.11.11

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.13

* Routing-Optionen für die Fragmentierung von TLS-Records hinzugefügt **1**
* Fehlende Option `accept_routes` für Tailscale ergänzt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Routing-Aktion](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Siehe [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Steuerungsoptionen für Listener hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Du kannst nun `bind_interface`, `routing_mark` und `reuse_addr` in den Listen-Feldern festlegen.

Siehe [Listen-Felder](/configuration/shared/listen/).

### 1.11.10

* Kennzeichnung des Outbounds `block` als veraltet zurückgenommen **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Solange es für den Outbound `block` in Selektoren keinen Ersatz gibt, nehmen wir die Kennzeichnung des Outbounds `block` als veraltet vorübergehend zurück.

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.9

* quic-go auf v0.51.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

### 1.11.9

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.5

* Fehlerbehebungen und Verbesserungen

### 1.11.8

* `auto_redirect` verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

`auto_redirect` behebt nun Kompatibilitätsprobleme zwischen TUN und Docker-Bridge-Netzwerken. Siehe [TUN](/configuration/inbound/tun/#auto_redirect).

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.3

* Fehlerbehebungen und Verbesserungen

### 1.11.7

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-beta.1

* Fehlerbehebungen und Verbesserungen

**1**:

`auto_redirect` behebt nun Kompatibilitätsprobleme zwischen TUN und Docker-Bridge-Netzwerken. Siehe [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-alpha.19

* gVisor auf 20250319.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.12.0-alpha.18

* Unterstützung für Platzhalter im SNI des ShadowTLS-Inbounds hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* NTP-Sniffer hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Protokollerkennung](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Verhalten von `domain_resolver` geändert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Wenn nur ein DNS-Server konfiguriert ist, ist die Angabe von `route.default_domain_resolver` bzw. `outbound.domain_resolver` nun optional.

Siehe [Dial-Felder](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Fehlerbehebungen und Verbesserungen

_Wir können die sing-box-Apps im App Store vorübergehend nicht aktualisieren, weil uns bei der Prüfung irrtümlich ein Regelverstoß vorgeworfen wurde. TestFlight-Nutzer sind davon nicht betroffen._

#### 1.12.0-alpha.13

* DNS-Server `predefined` in eine DNS-Regelaktion umgewandelt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [DNS-Regelaktion](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Fehlerbehebungen und Verbesserungen

#### 1.12.0-alpha.11

* Fehlerbehebungen und Verbesserungen

#### 1.12.0-alpha.10

* AnyTLS-Protokoll hinzugefügt **1**
* Routing-Aktion `resolve` verbessert **2**
* Auf die ECH-Implementierung der Standardbibliothek umgestellt **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Das neue AnyTLS-Protokoll soll typische Merkmale von TLS-Proxy-Verkehr abschwächen und bringt ein neues Multiplexing-Verfahren mit.

Siehe [AnyTLS-Inbound](/configuration/inbound/anytls/) und [AnyTLS-Outbound](/configuration/outbound/anytls/).

**2**:

Die Routing-Aktion `resolve` akzeptiert nun wie DNS-Routing-Aktionen `disable_cache` und weitere Optionen. Siehe [Routing-Aktion](/configuration/route/rule_action).

**3**:

Siehe [TLS](/configuration/shared/tls).

Das Build-Tag `with_ech` wird nicht mehr benötigt und wurde entfernt.

#### 1.12.0-alpha.7

* Tailscale-DNS-Server hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Tailscale-Endpunkt hinzugefügt **1**
* Unterstützung für go1.22 eingestellt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.12.0 mindestens Go 1.23 erforderlich.

Für Nutzer von Windows 7 werden die Legacy-Binärdateien weiterhin mit Go 1.23 und Patches aus [MetaCubeX/go](https://github.com/MetaCubeX/go) kompiliert.

### 1.11.3

* Fehlerbehebungen und Verbesserungen

_Diese Version ersetzt 1.11.2, da durch einen Fehler im CI-Prozess falsche Binärdateien veröffentlicht wurden._

#### 1.12.0-alpha.5

* Fehlerbehebungen und Verbesserungen

### 1.11.1

* Fehlerbehebungen und Verbesserungen

#### 1.12.0-alpha.2

* quic-go auf v0.49.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.12.0-alpha.1

* DNS-Server überarbeitet **1**
* Optionen für die Domainauflösung hinzugefügt**2**
* Routing-Optionen für TLS-Fragmentierung hinzugefügt **3**
* Zertifikatsoptionen hinzugefügt **4**

**1**:

Die DNS-Server wurden für mehr Leistung und bessere Skalierbarkeit überarbeitet.

Siehe [DNS-Server](/configuration/dns/server/).

Hinweise zur Umstellung findest du unter [Auf die neuen DNS-Serverformate migrieren](/migration/#zu-neuen-dns-server-formaten-migrieren-migrate-to-new-dns-server-formats).

Die Unterstützung für die alten Formate wird in sing-box 1.14.0 entfernt.

**2**:

Die bisherigen DNS-Regeln mit `outbound` sind veraltet und lassen sich durch die neue Option `domain_resolver` ersetzen.

Siehe [Dial-Felder](/configuration/shared/dial/#domain_resolver) und [Routing](/configuration/route/#default_domain_resolver).

Hinweise zur Umstellung findest du unter [Outbound-Regelelemente in DNS-Regeln auf den Domain-Resolver umstellen](/migration/#outbound-dns-regelelemente-zum-domain-resolver-migrieren-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Mit den neuen Routing-Optionen zur TLS-Fragmentierung kannst du TLS-Handshakes fragmentieren, um Firewalls zu umgehen.

Diese Funktion ist für einfache Firewalls gedacht, die **Paketinhalte im Klartext abgleichen**. Sie sollte nicht zur Umgehung tatsächlicher Zensur eingesetzt werden.

Da die Funktion nicht auf Leistung ausgelegt ist, solltest du sie nur für bekanntermaßen gesperrte Servernamen aktivieren und nicht für alle Verbindungen.

Siehe [Routing-Aktion](/configuration/route/rule_action/#tls_fragment).

**4**:

Mit den neuen Zertifikatsoptionen kannst du die Standardliste vertrauenswürdiger X.509-CA-Zertifikate verwalten.

Bei der Zertifikatsliste des Systems wurde ein Fehler behoben, durch den Go unter Android die vertrauenswürdigen Zertifikate nicht korrekt einlas.

Alternativ kannst du die Mozilla Included List verwenden oder selbst vertrauenswürdige Zertifikate hinzufügen.

Siehe [Zertifikate](/configuration/certificate/).

### 1.11.0

Wichtige Änderungen seit 1.10:

* Regelaktionen eingeführt **1**
* TUN-Kompatibilität verbessert **3**
* Routing-Optionen in Routing-Aktionen integriert **4**
* Regelelemente `network_type`, `network_is_expensive` und `network_is_constrainted` hinzugefügt **5**
* Verbindungsaufbau über mehrere Netzwerke hinzugefügt **6**
* DNS-Option `cache_capacity` hinzugefügt **7**
* Routing-Optionen `override_address` und `override_port` hinzugefügt **8**
* WireGuard-Outbound zum Endpunkt erweitert **9**
* UDP-GSO-Unterstützung für WireGuard hinzugefügt
* GSO passt sich nun automatisch an **10**
* Routing-Option für das UDP-Zeitlimit hinzugefügt **11**
* Weitere Tarnungsoptionen für Hysteria2 hinzugefügt **12**
* Befehl `rule-set merge` hinzugefügt
* Unterstützung für Port-Hopping in Hysteria2 hinzugefügt **13**
* Verhalten von `ignore_client_bandwidth` in Hysteria2 geändert **14**

**1**:

Die neuen Regelaktionen ersetzen die bisherigen Inbound-Felder und speziellen Outbound-Felder und lassen sich für den Vorabgleich **2** verwenden.

Siehe [Regel](/configuration/route/rule/), [Regelaktion](/configuration/route/rule_action/), [DNS-Regel](/configuration/dns/rule/) und [DNS-Regelaktion](/configuration/dns/rule_action/).

Hinweise zur Umstellung findest du unter [Alte spezielle Outbounds auf Regelaktionen umstellen](/migration/#alte-spezielle-outbounds-zu-regelaktionen-migrieren-migrate-legacy-special-outbounds-to-rule-actions), [Alte Inbound-Felder auf Regelaktionen umstellen](/migration/#alte-inbound-felder-zu-regelaktionen-migrieren-migrate-legacy-inbound-fields-to-rule-actions) und [Alte DNS-Routing-Optionen auf Regelaktionen umstellen](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Ähnlich wie der Vorabgleich von Surge.

Konkret kannst du mit den neuen Regelaktionen Verbindungen bereits vor dem Verbindungsaufbau per TCP RST (bei TCP-Verbindungen) oder ICMP Port Unreachable (bei UDP-Paketen) ablehnen. Das verbessert die Kompatibilität von TUN.

Siehe [Regelaktion](/configuration/route/rule_action/).

**3**:

Bei aktiviertem TUN-Stack `gvisor` muss die eingehende Verbindung auch dann nicht aufgebaut werden, wenn die Anfrage die Routing-Prüfung besteht, der Aufbau der ausgehenden Verbindung aber fehlschlägt. In diesem Fall wird mit TCP RST geantwortet.

**4**:

Routing-Optionen in DNS-Routing-Aktionen gelten nicht mehr als veraltet. Siehe [DNS-Routing-Aktion](/configuration/dns/rule_action/).

Außerdem lassen sich `udp_disable_domain_unmapping` und `udp_connect` nun auch in der Routing-Aktion konfigurieren. Siehe [Routing-Aktion](/configuration/route/rule_action/).

**5**:

In den grafischen Clients kannst du mit neuen Routing-Regelelementen den Netzwerktyp (WLAN, Mobilfunk usw.) abgleichen und prüfen, ob das Netzwerk als teuer gilt und ob der Datensparmodus aktiviert ist.

Siehe [Routing-Regel](/configuration/route/rule/), [DNS-Routing-Regel](/configuration/dns/rule/) und [Headless-Regel](/configuration/rule-set/headless-rule/).

**6**:

Ähnlich wie die Strategie von Surge.

Mit den neuen Optionen kannst du Verbindungen über mehrere Netzwerkschnittstellen aufbauen, einen Schnittstellentyp bevorzugen oder ausschließlich verwenden und ein Zeitlimit für den Wechsel zu anderen Schnittstellen festlegen.

Siehe [Dial-Felder](/configuration/shared/dial/#network_strategy), [Regelaktion](/configuration/route/rule_action/#network_strategy) und [Routing](/configuration/route/#default_network_strategy).

**7**:

Siehe [DNS](/configuration/dns/#cache_capacity).

**8**:

Siehe [Regelaktion](/configuration/route/rule_action/#override_address) und [Felder zum Überschreiben des Ziels auf Routing-Optionen umstellen](/migration/#felder-zum-überschreiben-des-ziels-zu-routing-optionen-migrieren-migrate-destination-override-fields-to-route-options).

**9**:

Der neue WireGuard-Endpunkt vereint die Funktionen von Inbound und Outbound. Der alte Outbound wird in sing-box 1.13.0 entfernt.

Siehe [Endpunkt](/configuration/endpoint/), [WireGuard-Endpunkt](/configuration/endpoint/wireguard/) und [WireGuard-Outbound-Felder auf Routing-Optionen umstellen](/migration/#wireguard-outbound-zu-endpunkt-migrieren-migrate-wireguard-outbound-to-endpoint).

**10**:

Für den WireGuard-Outbound und den WireGuard-Endpunkt wird GSO automatisch aktiviert, sofern verfügbar. Siehe [WireGuard-Outbound](/configuration/outbound/wireguard/#gso).

Für TUN wurde GSO entfernt. Siehe [Veraltete Funktionen](/deprecated/#gso-option-in-tun-gso-option-in-tun).

**11**:

Siehe [Regelaktion](/configuration/route/rule_action/#udp_timeout).

**12**:

Siehe [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Siehe [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Sind `up_mbps` und `down_mbps` gesetzt, verhindert `ignore_client_bandwidth` stattdessen, dass Clients die BBR-Überlastungssteuerung verwenden.

### 1.10.7

* Fehlerbehebungen und Verbesserungen

#### 1.11.0-beta.20

* Verhalten von `ignore_client_bandwidth` in Hysteria2 geändert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Sind `up_mbps` und `down_mbps` gesetzt, verhindert `ignore_client_bandwidth` stattdessen, dass Clients die BBR-Überlastungssteuerung verwenden.

Siehe [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Unterstützung für Port-Hopping in Hysteria2 hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Adressmengen für einzuschließende oder auszuschließende Ziele können nun in die Routing-Tabelle übernommen werden **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Wenn `auto_redirect` nicht aktiviert ist, wird `route[_exclude]_address_set` direkt zu den TUN-Routen hinzugefügt (entspricht `route[_exclude]_address`).

Beachte, dass dies **im grafischen Android-Client nicht funktioniert**, da der VpnService von Android keine große Anzahl von Routen verarbeiten kann (DeadSystemException). Auf allen Kommandozeilenclients und Apple-Plattformen funktioniert es problemlos.

Siehe [route_address_set](/configuration/inbound/tun/#route_address_set) und [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Befehl `rule-set merge` hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.11.0-beta.3

* Weitere Tarnungsoptionen für Hysteria2 hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* quic-go auf v0.48.2 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.11.0-alpha.22

* Routing-Option für das UDP-Zeitlimit hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Regelaktion](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* UDP-GSO-Unterstützung für WireGuard hinzugefügt
* GSO passt sich nun automatisch an **1**

**1**:

Für den WireGuard-Outbound und den WireGuard-Endpunkt wird GSO automatisch aktiviert, sofern verfügbar. Siehe [WireGuard-Outbound](/configuration/outbound/wireguard/#gso).

Für TUN wurde GSO entfernt. Siehe [Veraltete Funktionen](/deprecated/#gso-option-in-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* WireGuard-Outbound zum Endpunkt erweitert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der neue WireGuard-Endpunkt vereint die Funktionen von Inbound und Outbound. Der alte Outbound wird in sing-box 1.13.0 entfernt.

Siehe [Endpunkt](/configuration/endpoint/), [WireGuard-Endpunkt](/configuration/endpoint/wireguard/) und [WireGuard-Outbound-Felder auf Routing-Optionen umstellen](/migration/#wireguard-outbound-zu-endpunkt-migrieren-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Warnungen vor veralteten Funktionen hinzugefügt
* Fehler bei der Weiterleitung von WebSocket-Verbindungen über HTTP- und Mixed-Inbounds behoben
* Fehlerbehebungen und Verbesserungen

#### 1.11.0-alpha.18

* Fehlerbehebungen und Verbesserungen

#### 1.11.0-alpha.16

* DNS-Option `cache_capacity` hinzugefügt **1**
* Routing-Optionen `override_address` und `override_port` hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [DNS](/configuration/dns/#cache_capacity).

**2**:

Siehe [Regelaktion](/configuration/route/rule_action/#override_address) und [Felder zum Überschreiben des Ziels auf Routing-Optionen umstellen](/migration/#felder-zum-überschreiben-des-ziels-zu-routing-optionen-migrieren-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Verbindungsaufbau über mehrere Netzwerke verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Mit den neuen Optionen kannst du die Netzwerkstrategie flexibel konfigurieren.

Siehe [Dial-Felder](/configuration/shared/dial/#network_strategy), [Regelaktion](/configuration/route/rule_action/#network_strategy) und [Routing](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Verbindungsaufbau über mehrere Netzwerke hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Ähnlich wie die Strategie von Surge.

Mit den neuen Optionen kannst du Verbindungen über mehrere Netzwerkschnittstellen aufbauen, einen Schnittstellentyp bevorzugen oder ausschließlich verwenden und ein Zeitlimit für den Wechsel zu anderen Schnittstellen festlegen.

Siehe [Dial-Felder](/configuration/shared/dial/#network_strategy), [Regelaktion](/configuration/route/rule_action/#network_strategy) und [Routing](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Fehlerbehebungen und Verbesserungen

#### 1.11.0-alpha.12

* Routing-Optionen in Routing-Aktionen integriert **1**
* Regelelemente `network_type`, `network_is_expensive` und `network_is_constrainted` hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Routing-Optionen in DNS-Routing-Aktionen gelten nicht mehr als veraltet. Siehe [DNS-Routing-Aktion](/configuration/dns/rule_action/).

Außerdem lassen sich `udp_disable_domain_unmapping` und `udp_connect` nun auch in der Routing-Aktion konfigurieren. Siehe [Routing-Aktion](/configuration/route/rule_action/).

**2**:

In den grafischen Clients kannst du mit neuen Routing-Regelelementen den Netzwerktyp (WLAN, Mobilfunk usw.) abgleichen und prüfen, ob das Netzwerk als teuer gilt und ob der Datensparmodus aktiviert ist.

Siehe [Routing-Regel](/configuration/route/rule/), [DNS-Routing-Regel](/configuration/dns/rule/) und [Headless-Regel](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* TUN-Kompatibilität verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Bei aktiviertem TUN-Stack `gvisor` muss die eingehende Verbindung auch dann nicht aufgebaut werden, wenn die Anfrage die Routing-Prüfung besteht, der Aufbau der ausgehenden Verbindung aber fehlschlägt. In diesem Fall wird mit TCP RST geantwortet.

#### 1.11.0-alpha.7

* Regelaktionen eingeführt **1**

**1**:

Die neuen Regelaktionen ersetzen die bisherigen Inbound-Felder und speziellen Outbound-Felder und lassen sich für den Vorabgleich **2** verwenden.

Siehe [Regel](/configuration/route/rule/), [Regelaktion](/configuration/route/rule_action/), [DNS-Regel](/configuration/dns/rule/) und [DNS-Regelaktion](/configuration/dns/rule_action/).

Hinweise zur Umstellung findest du unter [Alte spezielle Outbounds auf Regelaktionen umstellen](/migration/#alte-spezielle-outbounds-zu-regelaktionen-migrieren-migrate-legacy-special-outbounds-to-rule-actions), [Alte Inbound-Felder auf Regelaktionen umstellen](/migration/#alte-inbound-felder-zu-regelaktionen-migrieren-migrate-legacy-inbound-fields-to-rule-actions) und [Alte DNS-Routing-Optionen auf Regelaktionen umstellen](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Ähnlich wie der Vorabgleich von Surge.

Konkret kannst du mit den neuen Regelaktionen Verbindungen bereits vor dem Verbindungsaufbau per TCP RST (bei TCP-Verbindungen) oder ICMP Port Unreachable (bei UDP-Paketen) ablehnen. Das verbessert die Kompatibilität von TUN.

Siehe [Regelaktion](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* quic-go auf v0.48.1 aktualisiert
* Gateway für TUN wird nun korrekt gesetzt
* Fehlerbehebungen und Verbesserungen

#### 1.11.0-alpha.2

* Warnungen bei Verwendung veralteter Funktionen hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.11.0-alpha.1

* quic-go auf v0.48.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

### 1.10.1

* Fehlerbehebungen und Verbesserungen

### 1.10.0

Wichtige Änderungen seit 1.9:

* Automatische Umleitung eingeführt **1**
* Unterstützung für AdGuard DNS Filter hinzugefügt **2**
* TUN-Adressfelder zusammengeführt **3**
* Optionen zur Anpassung von `auto-route` und `auto-redirect` hinzugefügt **4**
* Unterstützung für go1.18 und go1.19 eingestellt **5**
* Abschließende Kommas in der JSON-Konfiguration zugelassen
* Sniffer verbessert **6**
* Neuen Regelsatztyp `inline` hinzugefügt **7**
* Optionen zur Zugriffskontrolle für die Clash-API hinzugefügt **8**
* Regelelement `rule_set_ip_cidr_accept_empty` für DNS-Adressfilter hinzugefügt **9**
* Automatisches Neuladen lokaler Regelsätze hinzugefügt
* Verwendung von fsnotify aktualisiert **10**
* Unterstützung für IP-Adressen im Befehl `rule-set match` hinzugefügt
* Befehl `rule-set decompile` hinzugefügt
* Regelelement `process_path_regex` hinzugefügt
* uTLS auf v1.6.7 aktualisiert **11**
* Speicherverbrauch von Regelsätzen optimiert **12**

**1**:

Mit der neuen Funktion zur automatischen Umleitung kann TUN die Umleitung von Verbindungen automatisch einrichten und so die Proxy-Leistung verbessern.

Bei aktivierter automatischer Umleitung kannst du mit den neuen Optionen für Adressmengen die CIDR-Regeln für Ziel-IP-Adressen aus einem angegebenen Regelsatz automatisch in die Firewall übernehmen.

Je nach Einstellung umgehen Verbindungen zu den angegebenen oder den übrigen Zielen die Routen von sing-box. Das verbessert die Leistung, etwa indem der Router direkten Datenverkehr weiterhin per Hardware beschleunigen kann.

Siehe [TUN](/configuration/inbound/tun).

**2**:

Mit der neuen Funktion kannst du die Filterlisten von AdGuard DNS Filter in sing-box ohne AdGuard Home verwenden.

Siehe [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Siehe [Migration](/migration/#tun-adressfelder-zusammengeführt-tun-address-fields-are-merged).

**4**:

Siehe [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) und [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.10.0 mindestens Go 1.20 erforderlich.

**6**:

Sniffer für BitTorrent, DTLS, RDP und SSH wurden hinzugefügt.

Der QUIC-Sniffer kann nun den Servernamen korrekt aus Chromium-Anfragen extrahieren und gängige QUIC-Clients erkennen, darunter Chromium, Safari, Firefox und quic-go (einschließlich uquic, das sich als Chrome ausgibt).

**7**:

Mit dem neuen [Regelsatz](/configuration/rule-set/)-Typ inline, der nun auch der Standardtyp ist, kannst du Headless-Regeln direkt angeben, ohne eine Regelsatzdatei anzulegen.

**8**:

Mit den neuen Optionen zur Zugriffskontrolle kannst du Clash-Dashboards den Zugriff auf die Clash-API in deinem lokalen Netzwerk erlauben. Außerdem kannst du den Zugriff gezielt auf bestimmte Websites beschränken.

Siehe [Clash-API](/configuration/experimental/clash-api/).

**9**:

Siehe [DNS-Regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box verwendet fsnotify nun korrekt und setzt die Überwachung auch dann fort, wenn die Zieldatei gelöscht oder durch Umbenennen (etwa mit `mv`) neu angelegt wird.

Das betrifft alle Pfadoptionen, die das Neuladen unterstützen, darunter `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` und `rule_set.path`.

**11**:

Einige ältere Chrome-Fingerabdrücke wurden entfernt. Als Ersatz wird chrome verwendet. Siehe [utls](/configuration/shared/tls#utls).

**12**:

Siehe [Quellformat](/configuration/rule-set/source-format/#version).

### 1.9.7

* Fehlerbehebungen und Verbesserungen

#### 1.10.0-beta.11

* uTLS auf v1.6.7 aktualisiert **1**

**1**:

Einige ältere Chrome-Fingerabdrücke wurden entfernt. Als Ersatz wird chrome verwendet. Siehe [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Regelelement `process_path_regex` hinzugefügt
* Fehlerbehebungen und Verbesserungen

_Die eigenständigen macOS-Versionen von sing-box (>=1.9.5/<1.10.0-beta.11) brechen den Start jetzt ohne Fehlermeldung ab. Damit sie starten, musst du der Systemerweiterung manuell die Berechtigung **Festplattenvollzugriff** erteilen. Das liegt vermutlich an einer Änderung der Sicherheitsrichtlinien von Apple. In künftigen Versionen werden wir die Nutzer darauf hinweisen._

### 1.9.6

* Fehlerbehebungen und Verbesserungen

### 1.9.5

* quic-go auf v0.47.0 aktualisiert
* Fehlende Domainauflösung im direkten Dialer behoben
* Fehlende Fehlerrückgabe beim Abruf eines leeren DNS-Cache-Eintrags behoben
* Build-Fehler mit go1.23 behoben
* Fehler im Stream-Sniffer behoben
* Fehlerhafte Umleitung in der Clash-API korrigiert
* Ressourcenleck im Ereigniskanal von WireGuard behoben
* Fehler behoben, durch den zwischengespeicherte Verbindungen Lesezeitlimits nicht weitergaben
* Fehler behoben, durch den Windows eine getrennte Schnittstelle als Standardschnittstelle auswählte
* Bundle-IDs der Clients für Apple-Plattformen aktualisiert **1**

**1**:

Siehe [Migration](/migration/#aktualisierte-bundle-identifier-in-den-clients-für-apple-plattformen-bundle-identifier-updates-in-apple-platform-clients).

Wir arbeiten weiterhin daran, alle sing-box-Apps zurück in den App Store zu bringen. Das sollte innerhalb einer Woche abgeschlossen sein. SFI ist bereits im App Store verfügbar, die übrigen Apps über TestFlight.

#### 1.10.0-beta.8

* Fehlerbehebungen und Verbesserungen

_Mit der Hilfe eines Internetnutzers arbeiten wir daran, die sing-box-Apps wieder in den App Store zu bringen. Das sollte innerhalb eines Monats abgeschlossen sein. Über TestFlight sind die Apps bereits verfügbar._

#### 1.10.0-beta.7

* quic-go auf v0.47.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.10.0-beta.6

* RDP-Sniffer hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.10.0-beta.5

* PNA-Unterstützung für die [Clash-API](/configuration/experimental/clash-api/) hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.10.0-beta.3

* SSH-Sniffer hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.10.0-beta.2

* Mit go1.23 kompiliert
* Fehlerbehebungen und Verbesserungen

### 1.9.4

* quic-go auf v0.46.0 aktualisiert
* BBR-Überlastungssteuerung in Hysteria2 aktualisiert
* ipv4hint und ipv6hint in HTTPS-Einträgen anhand der Domainstrategie gefiltert
* Absturz unter Android bei Verwendung von Prozessregeln behoben
* Fehler behoben, durch den Adressfilterregeln auch Anfragen akzeptierten, die keine IP-Adressen abfragten
* Fehler im UDP-Server für Shadowsocks-AEAD-Inbounds mit mehreren Benutzern behoben
* Standardwerte für die Protokollaushandlung beim V2Ray-QUIC-Transport korrigiert
* Standardwert für das Ende von Portbereichen in der Konfiguration korrigiert
* Fehler beim Zurücksetzen von V2Ray-Transporten behoben
* Panic durch doppelte Schlüssel für `domain_suffix` beim Erzeugen von Regelsätzen behoben
* Ressourcenleck bei UDP-Verbindungen während der Protokollerkennung behoben
* Fehlerbehebungen und Verbesserungen

_Wegen Problemen mit unserem Apple-Entwicklerkonto können die sing-box-Apps auf Apple-Plattformen vorübergehend weder heruntergeladen noch aktualisiert werden. Wenn dein Unternehmen oder deine Organisation uns bei der Rückkehr in den App Store unterstützen möchte, [kontaktiere uns](mailto:contact@sagernet.org) bitte._

#### 1.10.0-alpha.29

* quic-go auf v0.46.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.10.0-alpha.25

* Unterstützung für AdGuard DNS Filter hinzugefügt **1**

**1**:

Mit der neuen Funktion kannst du die Filterlisten von AdGuard DNS Filter in sing-box ohne AdGuard Home verwenden.

Siehe [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Chromium-Unterstützung für den QUIC-Sniffer hinzugefügt
* Erkennung des Clienttyps im QUIC-Sniffer hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der QUIC-Sniffer kann nun den Servernamen korrekt aus Chromium-Anfragen extrahieren und gängige QUIC-Clients erkennen, darunter Chromium, Safari, Firefox und quic-go (einschließlich uquic, das sich als Chrome ausgibt).

Siehe [Protokollerkennung](/configuration/route/sniff/) und [Routing-Regel](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Speicherverbrauch von Regelsätzen optimiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Quellformat](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* DTLS-Sniffer hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.10.0-alpha.19

* Befehl `rule-set decompile` hinzugefügt
* Unterstützung für IP-Adressen im Befehl `rule-set match` hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.10.0-alpha.18

* Neuen Regelsatztyp `inline` hinzugefügt **1**
* Automatisches Neuladen lokaler Regelsätze hinzugefügt
* Verwendung von fsnotify aktualisiert **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Mit dem neuen [Regelsatz](/configuration/rule-set/)-Typ inline, der nun auch der Standardtyp ist, kannst du Headless-Regeln direkt angeben, ohne eine Regelsatzdatei anzulegen.

**2**:

sing-box verwendet fsnotify nun korrekt und setzt die Überwachung auch dann fort, wenn die Zieldatei gelöscht oder durch Umbenennen (etwa mit `mv`) neu angelegt wird.

Das betrifft alle Pfadoptionen, die das Neuladen unterstützen, darunter `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` und `rule_set.path`.

#### 1.10.0-alpha.17

* Einige chaotische Änderungen **1**
* Regelelemente `rule_set_ipcidr_match_source` umbenannt **2**
* Regelelement `rule_set_ip_cidr_accept_empty` für DNS-Adressfilter hinzugefügt **3**
* quic-go auf v0.45.1 aktualisiert
* Fehlerbehebungen und Verbesserungen

**1**:

Möglicherweise funktioniert einiges nicht mehr. Bitte melde uns alle Probleme mit dieser Version.

**2**:

Die Routing- und DNS-Regelelemente `rule_set_ipcidr_match_source` wurden in `rule_set_ip_cidr_match_source` umbenannt. Der alte Name wird in sing-box 1.11.0 entfernt.

**3**:

Siehe [DNS-Regel](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Optionen zur Anpassung von `auto-route` und `auto-redirect` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) und [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* TUN-Adressfelder zusammengeführt **1**
* Unterstützung für Adressmengen in Routen bei automatischer Umleitung hinzugefügt **2**

**1**:

Siehe [Migration](/migration/#tun-adressfelder-zusammengeführt-tun-address-fields-are-merged).

**2**:

Mit der neuen Funktion kannst du die CIDR-Regeln für Ziel-IP-Adressen aus den angegebenen Regelsätzen automatisch in die Firewall übernehmen.

Je nach Einstellung umgehen Verbindungen zu den angegebenen oder den übrigen Zielen die Routen von sing-box. Das verbessert die Leistung, etwa indem der Router direkten Datenverkehr weiterhin per Hardware beschleunigen kann.

Siehe [route_address_set](/configuration/inbound/tun/#route_address_set) und [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Fehlerhafte Konfiguration der Forward-Chain von nftables bei automatischer Umleitung korrigiert
* Fehlerbehebungen und Verbesserungen

### 1.9.3

* Fehlerbehebungen und Verbesserungen

#### 1.10.0-alpha.10

* Fehlerbehebungen und Verbesserungen

### 1.9.2

* Fehlerbehebungen und Verbesserungen

#### 1.10.0-alpha.8

* Unterstützung für go1.18 und go1.19 eingestellt **1**
* quic-go auf v0.45.0 aktualisiert
* BBR-Überlastungssteuerung in Hysteria2 aktualisiert
* Fehlerbehebungen und Verbesserungen

**1**:

Wegen des hohen Wartungsaufwands ist zum Kompilieren von sing-box 1.10.0 mindestens Go 1.20 erforderlich.

### 1.9.1

* Fehlerbehebungen und Verbesserungen

#### 1.10.0-alpha.7

* Fehlerbehebungen und Verbesserungen

#### 1.10.0-alpha.5

* Automatische Umleitung verbessert **1**

**1**:

Unterstützung für nftables und das Abfangen von DNS-Anfragen hinzugefügt.

TUN-Inbounds mit `auto_route` und `auto_redirect` funktionieren auf Routern nun **ohne manuelle Eingriffe** wie erwartet.

#### 1.10.0-alpha.4

* Fehler bei der automatischen Umleitung behoben **1**
* Automatische Routenkonfiguration unter Linux verbessert **2**

**1**:

TUN-Inbounds mit `auto_route` und `auto_redirect` funktionieren auf Routern nun wie erwartet.

**2**:

TUN-Inbounds mit `auto_route` und `strict_route` funktionieren auf Routern und Servern nun wie erwartet. Die Verwendung von [exclude_interface](/configuration/inbound/tun/#exclude_interface) muss jedoch angepasst werden.

#### 1.10.0-alpha.2

* Automatische Umleitung in TUN integriert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Linux-Unterstützung hinzugefügt.

Siehe [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Abschließende Kommas in der JSON-Konfiguration zugelassen
* Einfache automatische Umleitung für Android hinzugefügt **1**
* BitTorrent-Sniffer hinzugefügt **2**

**1**:

Du kannst damit den Redirect-Inbound im Android-Client von sing-box verwenden. Die Umleitung von IPv4-TCP-Verbindungen wird automatisch über su eingerichtet.

Das lindert vielleicht die Symptome mancher Menschen mit Zwangsstörungen, die überzeugt sind, dass Redirect gegenüber dem HTTP-Proxy des Systems spürbar Strom spart.

Siehe [Redirect](/configuration/inbound/redirect/).

**2**:

Siehe [Protokollerkennung](/configuration/route/sniff/).

### 1.9.0

* Fehlerbehebungen und Verbesserungen

Wichtige Änderungen seit 1.8:

* Verhalten von `domain_suffix` geändert **1**
* Format von `process_path` unter Windows geändert **2**
* DNS-Regelelemente zur Adressfilterung hinzugefügt **3**
* Unterstützung für DNS-Optionen vom Typ `client-subnet` hinzugefügt **4**
* Cache für abgelehnte DNS-Antworten hinzugefügt **5**
* Optionen `bypass_domain` und `search_domain` für den HTTP-Proxy der Plattform hinzugefügt **6**
* Fehlendes Element `rule_set_ipcidr_match_source` in DNS-Regeln ergänzt **7**
* Energieereignisse unter Windows werden nun verarbeitet
* Bei deaktiviertem `dns.independent_cache` bleibt der Cache für den FakeIP-DNS-Transport immer deaktiviert
* Kürzung von DNS-Antworten verbessert
* Hysteria-Protokoll aktualisiert
* quic-go auf v0.43.1 aktualisiert
* gVisor auf 20240422.0 aktualisiert
* Schutz vor TunnelVision-Angriffen verbessert **8**

**1**:

Siehe [Migration](/migration/#geändertes-verhalten-von-domain_suffix-domain_suffix-behavior-update).

**2**:

Siehe [Migration](/migration/#geändertes-process_path-format-unter-windows-process_path-format-update-on-windows).

**3**:

Mit der neuen DNS-Funktion kannst du chinesische Websites durch **DNS-Lecks** gezielter am Proxy vorbeileiten. Verwende bei dieser Methode kein unverschlüsseltes lokales DNS.

Siehe [Alte Adressfilterfelder](/configuration/dns/rule#alte-adressfilterfelder-legacy-address-filter-fields).

[Client-Beispiel](/manual/proxy/client#umgehung-von-datenverkehr-für-benutzerinnen-in-china-traffic-bypass-usage-for-chinese-users) aktualisiert.

**4**:

Siehe [DNS](/configuration/dns), [DNS-Server](/configuration/dns/server) und [DNS-Regeln](/configuration/dns/rule).

Da mit dieser Funktion im unter `alpha.1` beschriebenen Fall keine DNS-Anfragen mehr nach außen dringen, wurde das [Client-Beispiel](/manual/proxy/client#umgehung-von-datenverkehr-für-benutzerinnen-in-china-traffic-bypass-usage-for-chinese-users) aktualisiert.

**5**:

Mit der neuen Funktion kannst du die Prüfergebnisse der [alten Adressfilterfelder](/configuration/dns/rule/#alte-adressfilterfelder-legacy-address-filter-fields) bis zu ihrem Ablauf zwischenspeichern.

**6**:

Siehe [TUN](/configuration/inbound/tun)-Inbound.

**7**:

Siehe [DNS-Regel](/configuration/dns/rule/).

**8**:

Siehe [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-rc.20

* `*_route_address` bei der automatischen Routenkonfiguration unter Linux priorisiert
* Fehler bei `*_route_address` in der automatischen Routenkonfiguration unter Darwin behoben

#### 1.8.14

* Panic in Hysteria2 behoben
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-rc.18

* Unterstützung für benutzerdefinierte Präfixe in den EDNS0-Optionen für das Client-Subnetz hinzugefügt
* Absturz in Hysteria2 behoben
* Datenbeschädigung bei `store_rdrc` behoben
* quic-go auf v0.43.1 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-rc.16

* Schutz vor TunnelVision-Angriffen verbessert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Fehlerbehebungen und Verbesserungen

#### 1.8.13

* Fehler bei der FakeIP-Zuordnung behoben
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-rc.14

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-rc.13

* Hysteria-Protokoll aktualisiert
* quic-go auf v0.43.0 aktualisiert
* gVisor auf 20240422.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.8.12

* Offizielle APT- und DNF-Paketquellen sind jetzt verfügbar **1**
* Paket-MTU für QUIC-Protokolle korrigiert
* Fehlerbehebungen und Verbesserungen

**1**:

Enthalten sind stabile Versionen und Betaversionen. Siehe <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Fehlerbehebungen und Verbesserungen

#### 1.8.11

* Fehlerbehebungen und Verbesserungen

#### 1.8.10

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-beta.17

* `quic-go` auf v0.42.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-beta.16

* Fehlerbehebungen und Verbesserungen

_Apple hat unsere Verteilung über TestFlight vorübergehend gesperrt, möglicherweise wegen zu vieler Betaversionen. Du kannst derzeit weder am Test teilnehmen noch die Betaversion der sing-box-App installieren oder aktualisieren. Bitte hab Geduld, bis das Problem geklärt ist._

#### 1.9.0-beta.14

* gVisor auf 20240212.0-65-g71212d503 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.8.9

* Fehlerbehebungen und Verbesserungen

#### 1.8.8

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-beta.7

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-beta.6

* Fehler in DNS-Regelelementen zur Adressfilterung behoben **1**
* Fehler behoben, durch den der DNS-Outbound falsche Daten zurückgab
* Fehlerbehebungen und Verbesserungen

**1**:

Ein Fehler wurde behoben, durch den eine DNS-Regel zur Adressfilterung unter bestimmten Umständen fälschlicherweise abgelehnt wurde. Wenn du `store_rdrc` zum Speichern der Ergebnisse aktiviert hast, kann es sinnvoll sein, die Cache-Datei zu leeren.

#### 1.8.7

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.15

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.14

* Kürzung von DNS-Antworten verbessert
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.13

* Fehlerbehebungen und Verbesserungen

#### 1.8.6

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.12

* Energieereignisse unter Windows werden nun verarbeitet
* Bei deaktiviertem `dns.independent_cache` bleibt der Cache für den FakeIP-DNS-Transport immer deaktiviert
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.11

* Fehlendes Element `rule_set_ipcidr_match_source` in DNS-Regeln ergänzt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [DNS-Regel](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Optionen `bypass_domain` und `search_domain` für den HTTP-Proxy der Plattform hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [TUN](/configuration/inbound/tun)-Inbound.

#### 1.9.0-alpha.8

* Cache für abgelehnte DNS-Antworten hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Mit der neuen Funktion kannst du die Prüfergebnisse der [alten Adressfilterfelder](/configuration/dns/rule/#alte-adressfilterfelder-legacy-address-filter-fields) bis zu ihrem Ablauf zwischenspeichern.

#### 1.9.0-alpha.7

* gVisor auf 20240206.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.6

* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.3

* `quic-go` auf v0.41.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.9.0-alpha.2

* Unterstützung für DNS-Optionen vom Typ `client-subnet` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [DNS](/configuration/dns), [DNS-Server](/configuration/dns/server) und [DNS-Regeln](/configuration/dns/rule).

Da mit dieser Funktion im unter `alpha.1` beschriebenen Fall keine DNS-Anfragen mehr nach außen dringen, wurde das [Client-Beispiel](/manual/proxy/client#umgehung-von-datenverkehr-für-benutzerinnen-in-china-traffic-bypass-usage-for-chinese-users) aktualisiert.

#### 1.9.0-alpha.1

* Verhalten von `domain_suffix` geändert **1**
* Format von `process_path` unter Windows geändert **2**
* DNS-Regelelemente zur Adressfilterung hinzugefügt **3**

**1**:

Siehe [Migration](/migration/#geändertes-verhalten-von-domain_suffix-domain_suffix-behavior-update).

**2**:

Siehe [Migration](/migration/#geändertes-process_path-format-unter-windows-process_path-format-update-on-windows).

**3**:

Mit der neuen DNS-Funktion kannst du chinesische Websites durch **DNS-Lecks** gezielter am Proxy vorbeileiten. Verwende bei dieser Methode kein unverschlüsseltes lokales DNS.

Siehe [Alte Adressfilterfelder](/configuration/dns/rule#alte-adressfilterfelder-legacy-address-filter-fields).

[Client-Beispiel](/manual/proxy/client#umgehung-von-datenverkehr-für-benutzerinnen-in-china-traffic-bypass-usage-for-chinese-users) aktualisiert.

#### 1.8.5

* Fehlerbehebungen und Verbesserungen

#### 1.8.4

* Fehlerbehebungen und Verbesserungen

#### 1.8.2

* Fehlerbehebungen und Verbesserungen

#### 1.8.1

* Fehlerbehebungen und Verbesserungen

### 1.8.0

* Fehlerbehebungen und Verbesserungen

Wichtige Änderungen seit 1.7:

* Einstellungen für die Cache-Datei aus der Clash-API in eigenständige Optionen verschoben **1**
* [Regelsätze](/configuration/rule-set/) eingeführt **2**
* Befehle `sing-box geoip`, `sing-box geosite` und `sing-box rule-set` hinzugefügt **3**
* Verschachtelte logische Regeln zugelassen **4**
* Unabhängige Regeln für `source_ip_is_private` und `ip_is_private` **5**
* Fehlermeldungen bei der JSON-Dekodierung um Kontext ergänzt **6**
* Interne FakeIP-Anfragen werden abgelehnt **7**
* GSO-Unterstützung für TUN und die WireGuard-Systemschnittstelle hinzugefügt **8**
* `idle_timeout` für den URLTest-Outbound hinzugefügt **9**
* Einfache Erkennung von Verbindungsschleifen hinzugefügt
* Speicherverbrauch inaktiver Verbindungen optimiert
* uTLS auf 1.5.4 aktualisiert **10**
* Abhängigkeiten aktualisiert **11**

**1**:

Siehe [Cache-Datei](/configuration/experimental/cache-file/) und [Migration](/migration/#cache-datei-von-der-clash-api-zu-eigenständigen-optionen-migrieren-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Regelsätze sind eigenständige Sammlungen von Regeln, die sich zur Leistungssteigerung in ein Binärformat kompilieren lassen. Im Vergleich zu den bisherigen GeoIP- und Geosite-Ressourcen können sie mehr Regeltypen enthalten, laden schneller, belegen weniger Speicher und lassen sich automatisch aktualisieren.

Siehe [Routing#rule_set](/configuration/route/#rule_set), [Routing-Regel](/configuration/route/rule/), [DNS-Regel](/configuration/dns/rule/), [Regelsatz](/configuration/rule-set/), [Quellformat](/configuration/rule-set/source-format/) und [Headless-Regel](/configuration/rule-set/headless-rule/).

Hinweise zur Migration von GEO-Ressourcen findest du unter [GeoIP auf Regelsätze umstellen](/migration/#geoip-zu-regelsätzen-migrieren-migrate-geoip-to-rule-sets) und [Geosite auf Regelsätze umstellen](/migration/#geosite-zu-regelsätzen-migrieren-migrate-geosite-to-rule-sets).

**3**:

Mit den neuen Befehlen kannst du GeoIP-, Geosite- und Regelsatzressourcen verwalten und GEO-Ressourcen auf Regelsätze umstellen.

**4**:

In Routing-Regeln, DNS-Regeln und der neuen Headless-Regel lassen sich logische Regeln nun verschachteln.

**5**:

Das Land `private` gab es in GeoIP nie. Die Funktion war direkt in V2Ray implementiert. Da GeoIP als veraltet gilt, steht diese Regel nun unabhängig davon zur Verfügung. Siehe [Migration](/migration/#geoip-zu-regelsätzen-migrieren-migrate-geoip-to-rule-sets).

**6**:

Fehlermeldungen beim Einlesen von JSON enthalten nun den aktuellen Schlüsselpfad. Dies gilt nur für Builds, die mit Go 1.21 oder neuer kompiliert wurden.

**7**:

Alle internen DNS-Abfragen überspringen nun DNS-Regeln, deren `server` vom Typ `fakeip` ist. Außerdem kann `fakeip` nicht mehr als Standard-DNS-Server verwendet werden.

Diese Änderung soll Fehlanwendungen unterbinden. In der Regel musst du nichts unternehmen.

**8**:

Siehe [TUN](/configuration/inbound/tun/)-Inbound und [WireGuard](/configuration/outbound/wireguard/)-Outbound.

**9**:

Bleibt URLTest für eine bestimmte Zeit inaktiv, werden die regelmäßigen Latenztests ausgesetzt.

**10**:

Einige neue [Fingerabdrücke](/configuration/shared/tls#utls) wurden hinzugefügt. Außerdem setzt uTLS ab dieser Version mindestens Go 1.20 voraus.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` und `wireguard-go` auf die neueste Version, `quic-go` auf `0.40.1` und `gvisor` auf `20231204.0` aktualisiert

#### 1.8.0-rc.11

* Fehlerbehebungen und Verbesserungen

#### 1.7.8

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-rc.10

* Fehlerbehebungen und Verbesserungen

#### 1.7.7

* Validierung von `path` beim V2Ray-Transport korrigiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [V2Ray-Transport](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-rc.3

* Validierung von `path` beim V2Ray-Transport korrigiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [V2Ray-Transport](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-rc.1

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-beta.9

* Einfache Erkennung von Verbindungsschleifen hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.7.5

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-alpha.17

* GSO-Unterstützung für TUN und die WireGuard-Systemschnittstelle hinzugefügt **1**
* uTLS auf 1.5.4 aktualisiert **2**
* Abhängigkeiten aktualisiert **3**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [TUN](/configuration/inbound/tun/)-Inbound und [WireGuard](/configuration/outbound/wireguard/)-Outbound.

**2**:

Einige neue [Fingerabdrücke](/configuration/shared/tls#utls) wurden hinzugefügt. Außerdem setzt uTLS ab dieser Version mindestens Go 1.20 voraus.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` und `wireguard-go` auf die neueste Version und `gvisor` auf `20231204.0` aktualisiert

Das könnte einiges kaputtmachen. Viel Glück!

#### 1.7.4

* Fehlerbehebungen und Verbesserungen

_Wegen der langen Wartezeit veröffentlichen wir diese Version, ohne die Freigabe durch den Apple App Store abzuwarten. Updates für Apple-Plattformen verzögern sich daher._

#### 1.8.0-alpha.16

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-alpha.15

* Einige chaotische Änderungen **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Die Optimierung des Speicherverbrauchs inaktiver Verbindungen kann sich auf folgende Protokolle auswirken:

| Protokoll | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-Proxyserver | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexing | ✗ | ✓ |
| Reines TLS (Trojan/VLESS ohne zusätzliche Unterprotokolle) | ✓ | /                |
| Andere Protokolle | ✗ | ✗ |

Gleichzeitig könnte alles, was bisher funktioniert hat, kaputt sein. Bitte melde uns alle Probleme mit dieser Version.

#### 1.8.0-alpha.13

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-alpha.10

* `idle_timeout` für den URLTest-Outbound hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Bleibt URLTest für eine bestimmte Zeit inaktiv, werden die regelmäßigen Latenztests ausgesetzt.

#### 1.7.2

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-alpha.8

* Fehlermeldungen bei der JSON-Dekodierung um Kontext ergänzt **1**
* Interne FakeIP-Anfragen werden abgelehnt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Fehlermeldungen beim Einlesen von JSON enthalten nun den aktuellen Schlüsselpfad. Dies gilt nur für Builds, die mit Go 1.21 oder neuer kompiliert wurden.

**2**:

Alle internen DNS-Abfragen überspringen nun DNS-Regeln, deren `server` vom Typ `fakeip` ist. Außerdem kann `fakeip` nicht mehr als Standard-DNS-Server verwendet werden.

Diese Änderung soll Fehlanwendungen unterbinden. In der Regel musst du nichts unternehmen.

#### 1.8.0-alpha.7

* Fehlerbehebungen und Verbesserungen

#### 1.7.1

* Fehlerbehebungen und Verbesserungen

#### 1.8.0-alpha.6

* Abgleichslogik für Regelsätze korrigiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Die Regeln im Regelelement `rule_set` werden nun logisch mit der Regel zusammengeführt, die auf die Regelsätze verweist. Sie sind damit nicht mehr durchgängig per UND verknüpft.

#### 1.8.0-alpha.5

* Regelsätze werden parallel initialisiert
* Unabhängige Regeln für `source_ip_is_private` und `ip_is_private` **1**

**1**:

Das Land `private` gab es in GeoIP nie. Die Funktion war direkt in V2Ray implementiert. Da GeoIP als veraltet gilt, steht diese Regel nun unabhängig davon zur Verfügung. Siehe [Migration](/migration/#geoip-zu-regelsätzen-migrieren-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Einstellungen für die Cache-Datei aus der Clash-API in eigenständige Optionen verschoben **1**
* [Regelsätze](/configuration/rule-set/) eingeführt **2**
* Befehle `sing-box geoip`, `sing-box geosite` und `sing-box rule-set` hinzugefügt **3**
* Verschachtelte logische Regeln zugelassen **4**

**1**:

Siehe [Cache-Datei](/configuration/experimental/cache-file/) und [Migration](/migration/#cache-datei-von-der-clash-api-zu-eigenständigen-optionen-migrieren-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Regelsätze sind eigenständige Sammlungen von Regeln, die sich zur Leistungssteigerung in ein Binärformat kompilieren lassen. Im Vergleich zu den bisherigen GeoIP- und Geosite-Ressourcen können sie mehr Regeltypen enthalten, laden schneller, belegen weniger Speicher und lassen sich automatisch aktualisieren.

Siehe [Routing#rule_set](/configuration/route/#rule_set), [Routing-Regel](/configuration/route/rule/), [DNS-Regel](/configuration/dns/rule/), [Regelsatz](/configuration/rule-set/), [Quellformat](/configuration/rule-set/source-format/) und [Headless-Regel](/configuration/rule-set/headless-rule/).

Hinweise zur Migration von GEO-Ressourcen findest du unter [GeoIP auf Regelsätze umstellen](/migration/#geoip-zu-regelsätzen-migrieren-migrate-geoip-to-rule-sets) und [Geosite auf Regelsätze umstellen](/migration/#geosite-zu-regelsätzen-migrieren-migrate-geosite-to-rule-sets).

**3**:

Mit den neuen Befehlen kannst du GeoIP-, Geosite- und Regelsatzressourcen verwalten und GEO-Ressourcen auf Regelsätze umstellen.

**4**:

In Routing-Regeln, DNS-Regeln und der neuen Headless-Regel lassen sich logische Regeln nun verschachteln.

### 1.7.0

* Fehlerbehebungen und Verbesserungen

Wichtige Änderungen seit 1.6:

* [Unterstützung für den Ausschluss von Routen](/configuration/inbound/tun/) im TUN-Inbound hinzugefügt
* `udp_disable_domain_unmapping` als [Listen-Option für Inbounds](/configuration/shared/listen/) hinzugefügt **1**
* Unterstützung für den [V2Ray-Transport HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) hinzugefügt **2**
* Multiplex- und UoT-Server in den Inbound verschoben **3**
* Unterstützung für TCP Brutal beim Multiplexing hinzugefügt **4**
* Routing- und DNS-Regeln für `wifi_ssid` und `wifi_bssid` hinzugefügt **5**
* quic-go auf v0.40.0 aktualisiert
* gVisor auf 20231113.0 aktualisiert

**1**:

Bei aktivierter Option wird bei UDP-Proxy-Anfragen an eine Domain in der Antwort die ursprüngliche Paketadresse anstelle der zugeordneten Domain gesendet.

Diese Option stellt die Kompatibilität mit Clients wie Surge her, die keine UDP-Pakete mit Domainadressen empfangen können.

**2**:

Eingeführt in V2Ray 5.10.0.

Der neue HTTPUpgrade-Transport bietet eine höhere Leistung als WebSocket und eignet sich besser für den Missbrauch von CDNs.

**3**:

Ab 1.7.0 ist Multiplexing standardmäßig deaktiviert und muss in den Inbound-Optionen ausdrücklich aktiviert werden.

**4**

Der Brutal-Algorithmus von Hysteria zur Überlastungssteuerung ist nun für TCP verfügbar. Auf dem Linux-Server muss ein Kernelmodul installiert werden. Einzelheiten findest du unter [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Nur in den grafischen Clients für Android und Apple-Plattformen unterstützt.

#### 1.7.0-rc.3

* Fehlerbehebungen und Verbesserungen

#### 1.6.7

* macOS: Schaltfläche zum Deinstallieren der Systemerweiterung im eigenständigen grafischen Client hinzugefügt
* Fehlenden UDP-Benutzerkontext bei TUIC- und Hysteria2-Inbounds ergänzt
* Fehlerbehebungen und Verbesserungen

#### 1.7.0-rc.2

* Fehlenden UDP-Benutzerkontext bei TUIC- und Hysteria2-Inbounds ergänzt
* macOS: Schaltfläche zum Deinstallieren der Systemerweiterung im eigenständigen grafischen Client hinzugefügt

#### 1.6.6

* Fehlerbehebungen und Verbesserungen

#### 1.7.0-rc.1

* Fehlerbehebungen und Verbesserungen

#### 1.7.0-beta.5

* gVisor auf 20231113.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.7.0-beta.4

* Routing- und DNS-Regeln für `wifi_ssid` und `wifi_bssid` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Nur in den grafischen Clients für Android und Apple-Plattformen unterstützt.

#### 1.7.0-beta.3

* Fehler behoben, durch den eine TTL von null fälschlicherweise zurückgesetzt wurde
* Fehlerbehebungen und Verbesserungen

#### 1.6.5

* Absturz bei fehlgeschlagener Authentifizierung am TUIC-Inbound behoben
* Fehlerbehebungen und Verbesserungen

#### 1.7.0-beta.2

* Absturz bei fehlgeschlagener Authentifizierung am TUIC-Inbound behoben
* quic-go auf v0.40.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.6.4

* Fehlerbehebungen und Verbesserungen

#### 1.7.0-beta.1

* Fehlerbehebungen und Verbesserungen

#### 1.6.3

* iOS/Android: Fehler bei der automatischen Profilaktualisierung behoben
* Fehlerbehebungen und Verbesserungen

#### 1.7.0-alpha.11

* iOS/Android: Fehler bei der automatischen Profilaktualisierung behoben
* Fehlerbehebungen und Verbesserungen

#### 1.7.0-alpha.10

* Fehler behoben, durch den tcp-brutal mit TLS nicht funktionierte
* Fehler behoben, durch den sich der Android-Client in manchen Fällen nicht beendete
* Fehlerbehebungen und Verbesserungen

#### 1.6.2

* Fehlerbehebungen und Verbesserungen

#### 1.6.1

* Unser [Android-Client](/clients/android/) ist jetzt im Google Play Store verfügbar ▶️
* Fehlerbehebungen und Verbesserungen

#### 1.7.0-alpha.6

* Fehlerbehebungen und Verbesserungen

#### 1.7.0-alpha.4

* Multiplex- und UoT-Server in den Inbound verschoben **1**
* Unterstützung für TCP Brutal beim Multiplexing hinzugefügt **2**

**1**:

Ab 1.7.0 ist Multiplexing standardmäßig deaktiviert und muss in den Inbound-Optionen ausdrücklich aktiviert werden.

**2**

Der Brutal-Algorithmus von Hysteria zur Überlastungssteuerung ist nun für TCP verfügbar. Auf dem Linux-Server muss ein Kernelmodul installiert werden. Einzelheiten findest du unter [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Unterstützung für den [V2Ray-Transport HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Eingeführt in V2Ray 5.10.0.

Der neue HTTPUpgrade-Transport bietet eine höhere Leistung als WebSocket und eignet sich besser für den Missbrauch von CDNs.

### 1.6.0

* Fehlerbehebungen und Verbesserungen

Wichtige Änderungen seit 1.5:

* Unser [Client für Apple tvOS](/clients/apple/) ist jetzt im App Store verfügbar 🍎
* BBR-Überlastungssteuerung für TUIC und Hysteria2 aktualisiert **1**
* Brutal-Überlastungssteuerung für Hysteria2 aktualisiert
* Option `brutal_debug` für Hysteria2 hinzugefügt
* Altes Hysteria-Protokoll aktualisiert **2**
* Befehl zum Erzeugen eines TLS-Schlüsselpaars mit selbstsigniertem Zertifikat hinzugefügt
* [Veraltete Funktionen](/deprecated/) wie vereinbart entfernt

**1**:

Keine der vorhandenen Go-Implementierungen der BBR-Überlastungssteuerung wurde einer Codeprüfung oder Unit-Tests unterzogen. Dieses Update soll Fehler beim mehrfachen Senden in der alten Implementierung beheben und kann neue Probleme verursachen.

**2**

Nach Rücksprache mit dem ursprünglichen Autor wurden die Brutal-Überlastungssteuerung und die QUIC-Protokollparameter des alten Protokolls (Hysteria 1) an Hysteria 2 angeglichen.

#### 1.7.0-alpha.2

* In 1.7.0-alpha.1 eingeführte Fehler behoben

#### 1.7.0-alpha.1

* [Unterstützung für den Ausschluss von Routen](/configuration/inbound/tun/) im TUN-Inbound hinzugefügt
* `udp_disable_domain_unmapping` als [Listen-Option für Inbounds](/configuration/shared/listen/) hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Bei aktivierter Option wird bei UDP-Proxy-Anfragen an eine Domain in der Antwort die ursprüngliche Paketadresse anstelle der zugeordneten Domain gesendet.

Diese Option stellt die Kompatibilität mit Clients wie Surge her, die keine UDP-Pakete mit Domainadressen empfangen können.

#### 1.5.5

* Fehler bei `auto_route` für IPv6 unter Linux behoben **1**
* Legacy-Builds für ältere Windows- und macOS-Systeme hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

Bei aktiviertem `auto_route` und deaktiviertem `strict_route` ist das Gerät nun von externen IPv6-Adressen aus erreichbar.

**2**:

Kompiliert mit Go 1.20, der letzten Version, die unter Windows 7, 8, Server 2008 und Server 2012 sowie macOS 10.13 High Sierra und 10.14 Mojave läuft.

#### 1.6.0-rc.4

* Fehlerbehebungen und Verbesserungen

#### 1.6.0-rc.1

* Legacy-Builds für ältere Windows- und macOS-Systeme hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Kompiliert mit Go 1.20, der letzten Version, die unter Windows 7, 8, Server 2008 und Server 2012 sowie macOS 10.13 High Sierra und 10.14 Mojave läuft.

#### 1.6.0-beta.4

* Fehler bei `auto_route` für IPv6 unter Linux behoben **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Bei aktiviertem `auto_route` und deaktiviertem `strict_route` ist das Gerät nun von externen IPv6-Adressen aus erreichbar.

#### 1.5.4

* Absturz im Clash-Cache auf arm32-Geräten behoben
* Fehlerbehebungen und Verbesserungen

#### 1.6.0-beta.3

* Altes Hysteria-Protokoll aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

**1**

Nach Rücksprache mit dem ursprünglichen Autor wurden die Brutal-Überlastungssteuerung und die QUIC-Protokollparameter des alten Protokolls (Hysteria 1) an Hysteria 2 angeglichen.

#### 1.6.0-beta.2

* Befehl zum Erzeugen eines TLS-Schlüsselpaars mit selbstsigniertem Zertifikat hinzugefügt
* Brutal-Überlastungssteuerung für Hysteria2 aktualisiert
* Absturz im Clash-Cache auf arm32-Geräten behoben
* golang.org/x/net auf v0.17.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.6.0-beta.3

* Altes Hysteria-Protokoll aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

**1**

Nach Rücksprache mit dem ursprünglichen Autor wurden die Brutal-Überlastungssteuerung und die QUIC-Protokollparameter des alten Protokolls (Hysteria 1) an Hysteria 2 angeglichen.

#### 1.6.0-beta.2

* Befehl zum Erzeugen eines TLS-Schlüsselpaars mit selbstsigniertem Zertifikat hinzugefügt
* Brutal-Überlastungssteuerung für Hysteria2 aktualisiert
* Absturz im Clash-Cache auf arm32-Geräten behoben
* golang.org/x/net auf v0.17.0 aktualisiert
* Fehlerbehebungen und Verbesserungen

#### 1.5.3

* Kompatibilitätsprobleme mit Android 14 behoben
* Fehlerbehebungen und Verbesserungen

#### 1.6.0-beta.1

* Fehlerbehebungen und Verbesserungen

#### 1.6.0-alpha.5

* Kompatibilitätsprobleme mit Android 14 behoben
* BBR-Überlastungssteuerung für TUIC und Hysteria2 aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Keine der vorhandenen Go-Implementierungen der BBR-Überlastungssteuerung wurde einer Codeprüfung oder Unit-Tests unterzogen. Dieses Update soll ein Speicherleck in der mit 1.6.0-alpha.1 eingeführten neuen Implementierung beheben und kann neue Probleme verursachen.

#### 1.6.0-alpha.4

* Option `brutal_debug` für Hysteria2 hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.5.2

* Unser [Client für Apple tvOS](/clients/apple/) ist jetzt im App Store verfügbar 🍎
* Fehlerbehebungen und Verbesserungen

#### 1.6.0-alpha.3

* Fehlerbehebungen und Verbesserungen

#### 1.6.0-alpha.2

* Fehlerbehebungen und Verbesserungen

#### 1.5.1

* Fehlerbehebungen und Verbesserungen

#### 1.6.0-alpha.1

* BBR-Überlastungssteuerung für TUIC und Hysteria2 aktualisiert **1**
* quic-go auf v0.39.0 aktualisiert
* gVisor auf 20230814.0 aktualisiert
* [Veraltete Funktionen](/deprecated/) wie vereinbart entfernt
* Fehlerbehebungen und Verbesserungen

**1**:

Keine der vorhandenen Go-Implementierungen der BBR-Überlastungssteuerung wurde einer Codeprüfung oder Unit-Tests unterzogen. Dieses Update soll Fehler beim mehrfachen Senden in der alten Implementierung beheben und kann neue Probleme verursachen.

### 1.5.0

* Fehlerbehebungen und Verbesserungen

Wichtige Änderungen seit 1.4:

* Unterstützung für [serverseitiges ECH](/configuration/shared/tls/) in TLS hinzugefügt
* TLS-Clientkonfiguration für ECH verbessert
* Generator für TLS-ECH-Schlüsselpaare hinzugefügt **1**
* TLS-ECH-Unterstützung für QUIC-basierte Protokolle hinzugefügt **2**
* KDE-Unterstützung für die Option `set_system_proxy` im HTTP-Inbound hinzugefügt
* Unterstützung für das Hysteria2-Protokoll hinzugefügt **3**
* Option `interrupt_exist_connections` für die Outbounds `Selector` und `URLTest` hinzugefügt **4**
* Unterstützung für die DNS-01-Challenge bei der Ausstellung von TLS-Zertifikaten über ACME hinzugefügt **5**
* Befehl `merge` hinzugefügt **6**
* [Veraltete Funktionen](/deprecated/) gekennzeichnet

**1**:

Befehl: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alle Inbounds und Outbounds werden unterstützt, darunter `Naiveproxy`, `Hysteria[/2]`, `TUIC` und `V2ray QUIC transport`.

**3**:

Siehe [Hysteria2-Inbound](/configuration/inbound/hysteria2/) und [Hysteria2-Outbound](/configuration/outbound/hysteria2/)

Eine Beschreibung des Protokolls findest du unter [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Bestehende Verbindungen trennen, wenn sich der ausgewählte Outbound ändert.

Diese Einstellung betrifft nur eingehende Verbindungen. Interne Verbindungen werden immer getrennt.

**5**:

Nur `Alibaba Cloud DNS` und `Cloudflare` werden unterstützt. Siehe [ACME-Felder](/configuration/shared/tls#acme-felder-acme-fields) und [Felder der DNS-01-Challenge](/configuration/shared/dns01_challenge/).

**6**:

Dieser Befehl liest auch Ressourcen ein, die in der Konfigurationsdatei über Pfade referenziert werden, etwa TLS-Zertifikate oder private SSH-Schlüssel, und bettet sie direkt in die Konfiguration ein.

#### 1.5.0-rc.6

* Fehlerbehebungen und Verbesserungen

#### 1.4.6

* Fehlerbehebungen und Verbesserungen

#### 1.5.0-rc.5

* Sicherheitslücke durch fehlerhafte Authentifizierung im SOCKS5-Inbound behoben
* Fehlerbehebungen und Verbesserungen

**Sicherheitshinweis**

Dieses Update behebt eine Sicherheitslücke durch fehlerhafte Authentifizierung im SOCKS-Inbound von sing-box. Die Schwachstelle ermöglicht es Angreifern, die Benutzerauthentifizierung mit speziell präparierten Anfragen zu umgehen. Allen, die SOCKS-Server mit Benutzerauthentifizierung in einer unsicheren Umgebung zugänglich machen, empfehlen wir ein sofortiges Update.

#### 1.4.5

* Sicherheitslücke durch fehlerhafte Authentifizierung im SOCKS5-Inbound behoben
* Fehlerbehebungen und Verbesserungen

**Sicherheitshinweis**

Dieses Update behebt eine Sicherheitslücke durch fehlerhafte Authentifizierung im SOCKS-Inbound von sing-box. Die Schwachstelle ermöglicht es Angreifern, die Benutzerauthentifizierung mit speziell präparierten Anfragen zu umgehen. Allen, die SOCKS-Server mit Benutzerauthentifizierung in einer unsicheren Umgebung zugänglich machen, empfehlen wir ein sofortiges Update.

#### 1.5.0-rc.3

* Fehlerbehebungen und Verbesserungen

#### 1.5.0-beta.12

* Befehl `merge` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Dieser Befehl liest auch Ressourcen ein, die in der Konfigurationsdatei über Pfade referenziert werden, etwa TLS-Zertifikate oder private SSH-Schlüssel, und bettet sie direkt in die Konfiguration ein.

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

* Unterstützung für die DNS-01-Challenge bei der Ausstellung von TLS-Zertifikaten über ACME hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Nur `Alibaba Cloud DNS` und `Cloudflare` werden unterstützt. Siehe [ACME-Felder](/configuration/shared/tls#acme-felder-acme-fields) und [Felder der DNS-01-Challenge](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Option `interrupt_exist_connections` für die Outbounds `Selector` und `URLTest` hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Bestehende Verbindungen trennen, wenn sich der ausgewählte Outbound ändert.

Diese Einstellung betrifft nur eingehende Verbindungen. Interne Verbindungen werden immer getrennt.

#### 1.4.3

* Fehlerbehebungen und Verbesserungen

#### 1.5.0-beta.8

* Fehlerbehebungen und Verbesserungen

#### 1.4.2

* Fehlerbehebungen und Verbesserungen

#### 1.5.0-beta.6

* Kompatibilitätsprobleme mit dem offiziellen Hysteria2-Server und -Client behoben
* Fehlerbehebungen und Verbesserungen
* [Veraltete Funktionen](/deprecated/) gekennzeichnet

#### 1.5.0-beta.3

* Fehlerbehebungen und Verbesserungen
* Hysteria2-Dokumentation aktualisiert **1**

**1**:

Hinweise auf Kompatibilitätsprobleme mit dem offiziellen Hysteria2-Server und -Client bei Verwendung von `fastOpen=false` oder einer UDP-MTU >= 1200 hinzugefügt.

#### 1.5.0-beta.2

* Unterstützung für das Hysteria2-Protokoll hinzugefügt **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Siehe [Hysteria2-Inbound](/configuration/inbound/hysteria2/) und [Hysteria2-Outbound](/configuration/outbound/hysteria2/)

Eine Beschreibung des Protokolls findest du unter [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Unterstützung für [serverseitiges ECH](/configuration/shared/tls/) in TLS hinzugefügt
* TLS-Clientkonfiguration für ECH verbessert
* Generator für TLS-ECH-Schlüsselpaare hinzugefügt **1**
* TLS-ECH-Unterstützung für QUIC-basierte Protokolle hinzugefügt **2**
* KDE-Unterstützung für die Option `set_system_proxy` im HTTP-Inbound hinzugefügt

**1**:

Befehl: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Alle Inbounds und Outbounds werden unterstützt, darunter `Naiveproxy`, `Hysteria`, `TUIC` und `V2ray QUIC transport`.

#### 1.4.1

* Fehlerbehebungen und Verbesserungen

### 1.4.0

* Fehler behoben und Abhängigkeiten aktualisiert

Wichtige Änderungen seit 1.3:

* TUIC-Unterstützung hinzugefügt **1**
* Option `udp_over_stream` für den TUIC-Client hinzugefügt **2**
* Unterstützung für Multipath TCP hinzugefügt **3**
* Optionen `include_interface` und `exclude_interface` für den TUN-Inbound hinzugefügt
* Wiederkehrende Aufgaben werden bei fehlender Netzwerkverbindung oder im Ruhezustand des Geräts ausgesetzt
* Clients für Android und Apple-Plattformen verbessert

*1*:

Siehe [TUIC-Inbound](/configuration/inbound/tuic/) und [TUIC-Outbound](/configuration/outbound/tuic/)

**2**:

Dies ist eine Portierung des [UDP-über-TCP-Protokolls](/configuration/shared/udp-over-tcp/) für TUIC. Sie ergänzt einen in TUIC fehlenden Modus zur Weiterleitung von UDP über QUIC-Streams. Da es sich um ein Zusatzprotokoll handelt, benötigst du als Server sing-box oder ein anderes mit dem Protokoll kompatibles Programm.

Bei gewöhnlicher UDP-Proxy-Nutzung bietet dieser Modus keine Vorteile. Er sollte nur zur Weiterleitung von UDP-Datenströmen (im Wesentlichen QUIC-Streams) verwendet werden.

*3*:

Dafür muss sing-box mit Go 1.21 kompiliert werden.

#### 1.4.0-rc.3

* Fehlerbehebungen und Verbesserungen

#### 1.4.0-rc.2

* Fehlerbehebungen und Verbesserungen

#### 1.4.0-rc.1

* Fehler bei UDP über TUIC behoben

#### 1.4.0-beta.6

* Option `udp_over_stream` für den TUIC-Client hinzugefügt **1**
* Optionen `include_interface` und `exclude_interface` für den TUN-Inbound hinzugefügt
* Fehlerbehebungen und Verbesserungen

**1**:

Dies ist eine Portierung des [UDP-über-TCP-Protokolls](/configuration/shared/udp-over-tcp/) für TUIC. Sie ergänzt einen in TUIC fehlenden Modus zur Weiterleitung von UDP über QUIC-Streams. Da es sich um ein Zusatzprotokoll handelt, benötigst du als Server sing-box oder ein anderes mit dem Protokoll kompatibles Programm.

Bei gewöhnlicher UDP-Proxy-Nutzung bietet dieser Modus keine Vorteile. Er sollte nur zur Weiterleitung von UDP-Datenströmen (im Wesentlichen QUIC-Streams) verwendet werden.

#### 1.4.0-beta.5

* Fehlerbehebungen und Verbesserungen

#### 1.4.0-beta.4

* Grafische Clients: Geöffnete Gruppen bleiben aufgeklappt
* Fehlerbehebungen und Verbesserungen

#### 1.4.0-beta.3

* Fehlerbehebungen und Verbesserungen

#### 1.4.0-beta.2

* Unterstützung für Multipath TCP hinzugefügt **1**
* QUIC-Unterstützung für Go 1.18 und 1.19 aufgrund von Änderungen im Upstream-Projekt eingestellt
* Fehlerbehebungen und Verbesserungen

*1*:

Dafür muss sing-box mit Go 1.21 kompiliert werden.

#### 1.4.0-beta.1

* TUIC-Unterstützung hinzugefügt **1**
* Wiederkehrende Aufgaben werden bei fehlender Netzwerkverbindung oder im Ruhezustand des Geräts ausgesetzt
* Fehlerbehebungen und Verbesserungen

*1*:

Siehe [TUIC-Inbound](/configuration/inbound/tuic/) und [TUIC-Outbound](/configuration/outbound/tuic/)

#### 1.3.6

* Fehlerbehebungen und Verbesserungen

#### 1.3.5

* Fehlerbehebungen und Verbesserungen
* Unsere neuen Clients für [Apple tvOS](/clients/apple/) **1**
* Android-Client um App-spezifische Proxy-Einstellungen und Auslöser für App-Installationen und -Updates erweitert
* Teilen von Profilen in den Clients für Android, iOS und macOS hinzugefügt

**1**:

Da die App tvOS 17 voraussetzt, kann sie vorerst nicht im App Store eingereicht werden. Sie steht nur über TestFlight zum Download bereit.

#### 1.3.4

* Fehlerbehebungen und Verbesserungen
* Wir sind jetzt im [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) und bleiben immer kostenlos! Wegen der strengeren und langsameren Prüfung werden die Store-Versionen mit Verzögerung erscheinen.
* Wir haben eine eigenständige Version des macOS-Clients erstellt, da die ursprüngliche App-Erweiterung auf die Verteilung über den App Store angewiesen ist. Du kannst sie als SFM-version-universal.zip in den Dateien zur jeweiligen Veröffentlichung herunterladen.

#### 1.3.3

* Fehlerbehebungen und Verbesserungen

#### 1.3.1-rc.1

* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3.1-beta.3

* Unsere neuen Clients für [iOS](/clients/apple/) und [macOS](/clients/apple/) **1**
* Fehlerbehebungen und Verbesserungen

**1**:

Der alte TestFlight-Link und die alte App sind nicht mehr gültig.

#### 1.3.1-beta.2

* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3.1-beta.1

* Fehlerbehebungen und Verbesserungen

### 1.3.0

* Fehler behoben und Abhängigkeiten aktualisiert

Wichtige Änderungen seit 1.2:

* Unterstützung für [FakeIP](/configuration/dns/fakeip/) hinzugefügt **1**
* Multiplexing verbessert **2**
* Unterstützung für die [DNS-Rückwärtszuordnung](/configuration/dns#reverse_mapping) hinzugefügt
* DNS-Regelaktion `rewrite_ttl` hinzugefügt
* Clash-API-Option `store_fakeip` hinzugefügt
* Unterstützung für mehrere Peers im [WireGuard](/configuration/outbound/wireguard#peers)-Outbound hinzugefügt
* Erkennung von Verbindungsschleifen hinzugefügt
* Kompatibilität der Clash-API mit der Clash.Meta-API hinzugefügt
* Bei leerem Clash-Verzeichnis `external_ui` wird standardmäßig Yacd-meta heruntergeladen
* Optionen für Pfad und Header im HTTP-Outbound hinzugefügt
* URLTest wird nach Netzwerkänderungen erneut ausgeführt
* Fehler im TUN-Stack `system` unter iOS behoben
* Fehler in der Netzwerküberwachung unter Android und iOS behoben
* VLESS- und XUDP-Protokoll aktualisiert
* splice mit Systemen zur Erfassung von Verkehrsstatistiken wie der Clash-API kompatibel gemacht
* Speicherverbrauch inaktiver Verbindungen deutlich reduziert
* DNS-Caching verbessert
* DNS-[Option](/configuration/dns#independent_cache) `independent_cache` hinzugefügt
* Shadowsocks-Client neu implementiert
* Multiplexing-Unterstützung für den VLESS-Outbound hinzugefügt
* Windows-Firewallregeln werden für den Betrieb des System-TUN-Stacks automatisch hinzugefügt
* Unterstützung für TLS 1.2 im ShadowTLS-Client korrigiert
* [Option](/configuration/experimental/cache-file/#cache_id) `cache_id` für die Clash-Cache-Datei hinzugefügt
* Fehler im DNS-Transport `local` unter Android behoben

*1*:

Weitere Informationen findest du in den [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Das neue Multiplexing-Protokoll `h2mux` und die Multiplexing-Option `padding` wurden hinzugefügt. Siehe [Multiplexing](/configuration/shared/multiplex/).

#### 1.3-rc2

* Fehler im DNS-Transport `local` unter Android behoben
* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3-rc1

* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3-beta14

* Fehlerbehebungen und Verbesserungen

#### 1.3-beta13

* Fehler beim Auflösen von FakeIP-Domains behoben  **1**
* L3-Routing als veraltet gekennzeichnet
* Fehler behoben und Abhängigkeiten aktualisiert

**1**:

Stammt die Zieladresse der Verbindung von FakeIP, werden DNS-Regeln mit dem Servertyp fakeip übersprungen.

#### 1.3-beta12

* Windows-Firewallregeln werden für den Betrieb des System-TUN-Stacks automatisch hinzugefügt
* Unterstützung für TLS 1.2 im ShadowTLS-Client korrigiert
* [Option](/configuration/experimental/cache-file/#cache_id) `cache_id` für die Clash-Cache-Datei hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.3-beta11

* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3-beta10

* Direktes Kopieren verbessert **1**
* DNS-Caching verbessert
* DNS-[Option](/configuration/dns#independent_cache) `independent_cache` hinzugefügt
* Shadowsocks-Client neu implementiert **2**
* Multiplexing-Unterstützung für den VLESS-Outbound hinzugefügt
* TCP-Keepalive für TCP-Verbindungen von WireGuard über gVisor aktiviert
* Fehlerbehebungen und Verbesserungen

**1**:

* splice mit Systemen zur Erfassung von Verkehrsstatistiken wie der Clash-API kompatibel gemacht
* Speicherverbrauch inaktiver Verbindungen deutlich reduziert

**2**:

Leistung verbessert und Speicherverbrauch reduziert.

#### 1.3-beta9

* Multiplexing verbessert **1**
* Fehlerbehebungen und Verbesserungen

*1*:

Das neue Multiplexing-Protokoll `h2mux` und die Multiplexing-Option `padding` wurden hinzugefügt. Siehe [Multiplexing](/configuration/shared/multiplex/).

#### 1.2.6

* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3-beta8

* Fehler im TUN-Stack `system` unter iOS behoben
* Fehler in der Netzwerküberwachung unter Android und iOS behoben
* VLESS- und XUDP-Protokoll aktualisiert **1**
* Fehlerbehebungen und Verbesserungen

*1*:

Bei aktiviertem Vision-Flow ist dieses Update für XUDP in VLESS nicht abwärtskompatibel.

#### 1.3-beta7

* Optionen `path` und `headers` für den HTTP-Outbound hinzugefügt
* Unterstützung für mehrere Benutzer im alten Shadowsocks-AEAD-Inbound hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.2.4

* Fehlerbehebungen und Verbesserungen

#### 1.3-beta6

* Fehler beim Wiederverbinden von WireGuard behoben
* URLTest wird nach Netzwerkänderungen erneut ausgeführt
* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3-beta5

* Kompatibilität der Clash-API mit der Clash.Meta-API hinzugefügt
* Bei leerem Clash-Verzeichnis `external_ui` wird standardmäßig Yacd-meta heruntergeladen
* Optionen für Pfad und Header im HTTP-Outbound hinzugefügt
* Fehlerbehebungen und Verbesserungen

#### 1.3-beta4

* Fehler behoben

#### 1.3-beta2

* Bei leerem Clash-Verzeichnis `external_ui` wird clash-dashboard heruntergeladen
* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.3-beta1

* Unterstützung für die [DNS-Rückwärtszuordnung](/configuration/dns#reverse_mapping) hinzugefügt
* Unterstützung für [L3-Routing](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) hinzugefügt **1**
* DNS-Regelaktion `rewrite_ttl` hinzugefügt
* Unterstützung für [FakeIP](/configuration/dns/fakeip/) hinzugefügt **2**
* Clash-API-Option `store_fakeip` hinzugefügt
* Unterstützung für mehrere Peers im [WireGuard](/configuration/outbound/wireguard#peers)-Outbound hinzugefügt
* Erkennung von Verbindungsschleifen hinzugefügt

*1*:

Damit lassen sich derzeit [Verbindungen direkt an WireGuard weiterleiten](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) oder auf IP-Ebene blockieren.

*2*:

Weitere Informationen findest du in den [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Unser [neuer Android-Client](/clients/android/)
* Ziel-NAT für UDP-Verbindungen zu Domains verbessert
* Reality-Protokoll aktualisiert
* TTL-Berechnung für DNS-Antworten korrigiert
* Kompatibilität des V2Ray-HTTP-Transports korrigiert
* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.2.2

* Outbound `any` in DNS-Regeln zugelassen **1**
* Fehler behoben und Abhängigkeiten aktualisiert

*1*:

Mit der Outbound-Regel `any` kannst du nun Anfragen für Serveradressen abgleichen, ohne alle Serverdomains in die Regel `domain` eintragen zu müssen.

#### 1.2.1

* Fehlenden Standardhost in Anfragen des V2Ray-HTTP-Transports ergänzt
* DNS-Cache unter macOS beim Starten und Beenden von TUN geleert
* Kompatibilitätsproblem beim Abfangen von DNS-Anfragen durch TUN mit systemd-resolved behoben

### 1.2.0

* Fehler behoben und Abhängigkeiten aktualisiert

Wichtige Änderungen seit 1.1:

* Unser [neuer iOS-Client](/clients/apple/)
* [Version 2 des UDP-über-TCP-Protokolls](/configuration/shared/udp-over-tcp/) eingeführt
* [Plattformoptionen](/configuration/inbound/tun#platform) für den TUN-Inbound hinzugefügt
* [ShadowTLS-Protokoll v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) hinzugefügt
* Unterstützung für [VLESS-Server](/configuration/inbound/vless/) und [Vision](/configuration/outbound/vless#flow) hinzugefügt
* Unterstützung für [Reality TLS](/configuration/shared/tls/) hinzugefügt
* [NTP-Dienst](/configuration/ntp/) hinzugefügt
* Unterstützung für [DHCP-DNS-Server](/configuration/dns/server/) hinzugefügt
* Unterstützung für die [Prüfung des Hostschlüssels](/configuration/outbound/ssh/) bei SSH hinzugefügt
* DNS-Regelelement [query_type](/configuration/dns/rule/) hinzugefügt
* Fallback-Unterstützung für den V2Ray-Transport hinzugefügt
* Unterstützung für benutzerdefinierte TLS-Server bei HTTP-basierten V2Ray-Transporten hinzugefügt
* Unterstützung für Integritätsprüfungen bei HTTP-basierten V2Ray-Transporten hinzugefügt
* Unterstützung für mehrere Konfigurationsdateien hinzugefügt

#### 1.2-rc1

* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.2-beta10

* Unterstützung für mehrere Konfigurationsdateien hinzugefügt **1**
* Fehler behoben und Abhängigkeiten aktualisiert

*1*:

Du kannst nun den Parameter `--config` oder `-c` mehrmals angeben oder mit dem neuen Parameter `--config-directory` bzw. `-C` alle Konfigurationsdateien in einem Verzeichnis laden.

Die geladenen Konfigurationsdateien werden nach Namen sortiert. Um die Reihenfolge beim Zusammenführen zu steuern, stelle dem Dateinamen eine Zahl voran.

#### 1.1.7

* Stabilität des VMess-Servers verbessert
* Fehler behoben, durch den `auto_detect_interface` unter Windows die falsche Standardschnittstelle erkannte
* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.2-beta9

* [Version 2 des UDP-über-TCP-Protokolls](/configuration/shared/udp-over-tcp/) eingeführt
* Unterstützung für Integritätsprüfungen bei HTTP-basierten V2Ray-Transporten hinzugefügt
* Längenbeschränkung für short_id in der Reality-TLS-Konfiguration aufgehoben
* Fehler behoben und Abhängigkeiten aktualisiert

#### 1.2-beta8

* Reality- und uTLS-Bibliotheken aktualisiert
* Fehler behoben, durch den `auto_detect_interface` unter Windows die falsche Standardschnittstelle erkannte

#### 1.2-beta7

* Kompatibilitätsproblem zwischen dem Vision-Unterprotokoll von VLESS und dem Xray-core-Client behoben
* Stabilität des VMess-Servers verbessert

#### 1.2-beta6

* Unser [neuer iOS-Client](/clients/apple/)
* [Plattformoptionen](/configuration/inbound/tun#platform) für den TUN-Inbound hinzugefügt
* Unterstützung für benutzerdefinierte TLS-Server bei HTTP-basierten V2Ray-Transporten hinzugefügt
* Neue generate-Befehle hinzugefügt
* XUDP in VLESS standardmäßig aktiviert
* Reality-Server aktualisiert
* Vision-Protokoll aktualisiert
* Fehler beim [Benutzer-Flow im VLESS-Server](/configuration/inbound/vless#usersflow) behoben
* Fehlerbehebungen
* Abhängigkeiten aktualisiert

#### 1.2-beta5

* Unterstützung für [VLESS-Server](/configuration/inbound/vless/) und [Vision](/configuration/outbound/vless#flow) hinzugefügt
* Unterstützung für [Reality TLS](/configuration/shared/tls/) hinzugefügt
* Fehler beim Abgleich privater Adressen behoben

#### 1.1.6

* VMess-Anfragen verbessert
* IPv6-Umleitung unter Linux korrigiert
* Fehler beim GeoIP-Abgleich privater Adressen behoben
* Fehler beim Einlesen von Hysteria-UDP-Nachrichten behoben
* SOCKS-Antwort auf CONNECT korrigiert
* VMess-Header-Schutz bei aktiviertem Transport deaktiviert
* Versionsnummer und anfänglichen Salt für QUIC v2 aktualisiert

#### 1.2-beta4

* [NTP-Dienst](/configuration/ntp/) hinzugefügt
* Unterstützung für mehrere Servernamen und Benutzer in ShadowTLS hinzugefügt
* Unterstützung für den strikten Modus in ShadowTLS v3 hinzugefügt
* uTLS-Unterstützung für ShadowTLS v3 hinzugefügt

#### 1.2-beta3

* Versionsnummer und anfänglichen Salt für QUIC v2 aktualisiert
* Fehler in der Implementierung von ShadowTLS v3 behoben

#### 1.2-beta2

* [ShadowTLS-Protokoll v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) hinzugefügt
* Fallback-Unterstützung für den V2Ray-Transport hinzugefügt
* Fehler beim Einlesen von Hysteria-UDP-Nachrichten behoben
* SOCKS-Antwort auf CONNECT korrigiert
* VMess-Header-Schutz bei aktiviertem Transport deaktiviert

#### 1.2-beta1

* Unterstützung für [DHCP-DNS-Server](/configuration/dns/server/) hinzugefügt
* Unterstützung für die [Prüfung des Hostschlüssels](/configuration/outbound/ssh/) bei SSH hinzugefügt
* DNS-Regelelement [query_type](/configuration/dns/rule/) hinzugefügt
* V2Ray-API für [Benutzerstatistiken](/configuration/experimental/v2ray-api/#statsusers) hinzugefügt
* Neue Clash-API für DNS-Abfragen hinzugefügt
* VMess-Anfragen verbessert
* IPv6-Umleitung unter Linux korrigiert
* Fehler beim GeoIP-Abgleich privater Adressen behoben

#### 1.1.5

* Unterstützung für Go 1.20 hinzugefügt
* Standardwert des DF-Bits für Inbounds korrigiert
* Routing über auth_user für den Naive-Inbound korrigiert
* Header von gRPC Lite korrigiert
* Groß- und Kleinschreibung von Domains in Routing-Regeln wird ignoriert

#### 1.1.4

* Fehler in der DNS-Protokollierung behoben
* Schreibzugriffe auf bereits geschlossene HTTP/2-Verbindungen verhindert
* Fehler beim Erstellen eines UDP-DNS-Transports aus einer reinen IPv6-Adresse behoben

#### 1.1.2

* HTTP-Proxy-Authentifizierung korrigiert
* Benutzerermittlung bei paketorientierten Verbindungen über Streams korrigiert
* TTL von DNS-Antworten korrigiert
* Fehler beim Überschreiben paketorientierter Verbindungen behoben
* Ausnahmeliste des Systemproxys wird nicht mehr überschrieben
* DNS-Protokollierung verbessert

#### 1.1.1

* ACME-Konfiguration korrigiert
* Fehler bei paketorientierten VMess-Verbindungen behoben
* Fehlermeldung von quic-go beim Setzen des DF-Bits unterdrückt

#### 1.1

* Fehler beim Schließen des Clash-Caches behoben

Wichtige Änderungen seit 1.0:

* Unterstützung für die Verwendung mit dem Android-VpnService hinzugefügt
* TUN-Unterstützung für den WireGuard-Outbound hinzugefügt
* System-TUN-Stack hinzugefügt
* Kommentarfilter für die Konfiguration hinzugefügt
* Option hinzugefügt, um den PROXY-Protokoll-Header optional zu machen
* Unterstützung für den Clash-Modus und dessen dauerhafte Speicherung hinzugefügt
* TLS-ECH- und uTLS-Unterstützung in den TLS-Optionen für ausgehende Verbindungen hinzugefügt
* simple-obfs und v2ray-plugin integriert
* ShadowsocksR-Outbound hinzugefügt
* VLESS-Outbound und XUDP hinzugefügt
* Bei Hysteria wird nicht mehr auf die Antwort zum TCP-Handshake gewartet
* Unterstützung für V2Ray-Mux in allen Inbounds hinzugefügt
* XUDP-Unterstützung für VMess hinzugefügt
* Schreiben von WebSocket-Daten verbessert
* Rückübertragung bei TProxy verbessert
* DNS-Leck durch das übliche Verhalten von Windows bei der DNS-Auflösung über mehrere Netzwerkschnittstellen behoben
* Listen-Option sniff_timeout hinzugefügt
* Unterstützung für benutzerdefinierte Routen in TUN hinzugefügt
* Option für benutzerdefinierte Werte der reservierten WireGuard-Bytes hinzugefügt
* bind_address in separate Felder für IPv4 und IPv6 aufgeteilt
* Unterstützung für ShadowTLS v1 und v2 hinzugefügt

#### 1.1-rc1

* TLS-Konfiguration für den HTTP/2-Server korrigiert
* Absturz bei Angabe einer ungültigen Methode im Shadowsocks-Inbound für mehrere Benutzer behoben
* Fehler beim Öffnen des UDP-Listeners behoben
* Prüfung auf ungültige Pakete unter macOS korrigiert

#### 1.1-beta18

* Schutz des ShadowTLS-Servers vor aktiven Sondierungen verbessert **1**

**1**:

Die Option `fallback_after` wurde entfernt.

#### 1.1-beta17

* Fehler im ShadowTLS-Server behoben **1**

*1*:

Die Option [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) wurde hinzugefügt.

#### 1.0.7

* Unterstützung für die neuen Zeitlimits von x/h2 hinzugefügt
* Fehler beim Kopieren über eine Pipe behoben
* Fehler beim Entschlüsseln von XPlus-Paketen behoben
* Abgleich von Prozessnamen unter macOS Ventura korrigiert
* Fehler beim Keepalive von smux behoben
* Anfragepuffer von VMess korrigiert
* Fehler im h2c-Transport behoben
* Fehler bei GeoIP in Tor behoben
* Fehler beim Aufbau von UDP-Verbindungen im Mux-Client behoben
* Standardstrategie für den DNS-Transport korrigiert

#### 1.1-beta16

* ShadowTLS-Server verbessert
* Standardstrategie für den DNS-Transport korrigiert
* uTLS auf v1.2.0 aktualisiert

#### 1.1-beta15

* Unterstützung für die neuen Zeitlimits von x/h2 hinzugefügt
* Fehler beim Aufbau von UDP-Verbindungen im Mux-Client behoben
* Fehler im DNS-Puffer behoben
* Fehler bei der Wiederholung von DNS-Abfragen über QUIC behoben
* Fehler beim Erstellen der TLS-Konfiguration behoben
* ALPN für WebSocket korrigiert
* Fehler bei GeoIP in Tor behoben

#### 1.1-beta14

* Unterstützung für mehrere Benutzer im Hysteria-Inbound hinzugefügt **1**
* Unterstützung für benutzerdefinierte TLS-Clients in der Standardimplementierung von gRPC hinzugefügt
* Fehler beim Keepalive von smux behoben
* Anfragepuffer von VMess korrigiert
* Standardverhalten des lokalen DNS-Servers korrigiert
* Fehler im h2c-Transport behoben

*1*:

Die Felder `auth` und `auth_str` wurden durch das Feld `users` ersetzt.

#### 1.1-beta13

* Option zum Festlegen der Anzahl der Worker für den WireGuard-Outbound hinzugefügt
* bind_address in separate Felder für IPv4 und IPv6 aufgeteilt
* WFP-Eingriffe in den Modus für striktes Routing verschoben
* Panic beim Schließen des WireGuard-Outbounds behoben
* Abgleich von Prozessnamen unter macOS Ventura korrigiert
* Fehler bei der Migration von QUIC-Verbindungen behoben (von @HyNetwork)
* Verarbeitung des SNI von QUIC-Clients korrigiert (von @HyNetwork)

#### 1.1-beta12

* uTLS-Konfiguration korrigiert
* quic-go auf v0.30.0 aktualisiert
* cloudflare-tls auf go1.18.7 aktualisiert

#### 1.1-beta11

* Option für benutzerdefinierte Werte der reservierten WireGuard-Bytes hinzugefügt
* Fehler in ShadowTLS v2 behoben
* Fehler im DNS-Transport über HTTP/3 behoben
* Fehler beim Kopieren über eine Pipe behoben
* Fehler beim Entschlüsseln von XPlus-Paketen behoben
* Fehler in der V2Ray-API behoben
* Fehlermeldung bei fehlender Netzwerkverbindung unterdrückt
* Lokalen DNS-Transport verbessert

#### 1.1-beta10

* Listen-Option [sniff_timeout](/configuration/shared/listen#sniff_timeout) hinzugefügt
* Unterstützung für [benutzerdefinierte Routen](/configuration/inbound/tun#inet4_route_address) in TUN hinzugefügt **1**
* Fehler in der Schnittstellenüberwachung behoben
* Reservierten Pufferplatz für WebSocket-Header korrigiert
* Fehler beim uTLS-Handshake behoben
* Fehler im SSH-Outbound behoben
* Erkennung fragmentierter QUIC-ClientHello-Nachrichten korrigiert
* DF-Bit für Hysteria korrigiert
* Überlauf in Naive behoben
* Ziel wird vor dem Aufbau einer UDP-Verbindung geprüft
* uTLS auf v1.1.5 aktualisiert
* tfo-go auf v2.0.2 aktualisiert
* fsnotify auf v1.6.0 aktualisiert
* grpc auf v1.50.1 aktualisiert

*1*:

`strict_route` wurde unter Windows entfernt.

#### 1.0.6

* Fehler im SSH-Outbound behoben
* Erkennung fragmentierter QUIC-ClientHello-Nachrichten korrigiert
* Überlauf in Naive behoben
* Ziel wird vor dem Aufbau einer UDP-Verbindung geprüft

#### 1.1-beta9

* Fehler im Routing unter Windows behoben **1**
* [V2Ray-Statistik-API](/configuration/experimental/v2ray-api/) hinzugefügt
* Unterstützung für ShadowTLS v2 hinzugefügt **2**
* Fehlerbehebungen und Verbesserungen

**1**:

* DNS-Leck durch das [übliche Verhalten von Windows bei der DNS-Auflösung über mehrere Netzwerkschnittstellen](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) behoben
* DNS-Cache von Windows beim Starten und Beenden geleert

**2**:

Siehe [ShadowTLS-Inbound](/configuration/inbound/shadowtls#version) und [ShadowTLS-Outbound](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Ressourcenlecks beim Schließen behoben
* Schreiben von WebSocket-Daten verbessert
* Rückübertragung bei TProxy verbessert
* Verarbeitung von 4in6 verbessert
* Fehler in den Shadowsocks-Plugins behoben
* Fehlende Quelladresse bei Transportverbindungen ergänzt
* Fehler bei ausgehenden SOCKS5-Verbindungen mit vollqualifiziertem Domainnamen behoben
* Fehler beim Auslesen der Quelladresse aus grpc-go behoben

#### 1.0.5

* Fehlende Quelladresse bei Transportverbindungen ergänzt
* Fehler bei ausgehenden SOCKS5-Verbindungen mit vollqualifiziertem Domainnamen behoben
* Fehler beim Auslesen der Quelladresse aus grpc-go behoben

#### 1.1-beta7

* Unterstützung für V2Ray-Mux und XUDP im VMess-Inbound hinzugefügt
* XUDP-Unterstützung für den VMess-Outbound hinzugefügt
* DF-Bit im Direct-Outbound standardmäßig deaktiviert
* Fehler in 1.1-beta6 behoben

#### 1.1-beta6

* [URLTest-Outbound](/configuration/outbound/urltest/) hinzugefügt
* Fehler in 1.1-beta5 behoben

#### 1.1-beta5

* Der Versionsbefehl gibt nun die Build-Tags aus
* Clash-Begrüßung auf die externe Benutzeroberfläche umgeleitet
* ShadowsocksR-Implementierung nach Clash verschoben
* gVisor ist nun optional **1**
* Auf miekg/dns umgestellt
* Steuerung der Adressbindung überarbeitet
* Build-Fehler unter go1.18 behoben
* Fehler bei store-selected in Clash behoben
* Fehler beim Schließen von gRPC-Verbindungen behoben
* Abgleichslogik für Portregeln korrigiert
* Proxytyp in der Clash-API korrigiert

*1*:

Das Build-Tag `no_gvisor` wurde durch `with_gvisor` ersetzt.

Der Standard-TUN-Stack ist nun system.

#### 1.0.4

* Fehler beim Schließen von gRPC-Verbindungen behoben
* Abgleichslogik für Portregeln korrigiert
* Proxytyp in der Clash-API korrigiert

#### 1.1-beta4

* simple-obfs und v2ray-plugin als integrierte [Shadowsocks-Plugins](/configuration/outbound/shadowsocks#plugin) hinzugefügt
* [ShadowsocksR-Outbound](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) hinzugefügt
* [VLESS-Outbound und XUDP](/configuration/outbound/vless/) hinzugefügt
* Bei Hysteria wird nicht mehr auf die Antwort zum TCP-Handshake gewartet
* Fehler im SOCKS4-Client behoben
* Fehler im Hysteria-Inbound behoben
* Fehler bei gleichzeitigen Schreibzugriffen behoben

#### 1.0.3

* Fehler im SOCKS4-Client behoben
* Fehler im Hysteria-Inbound behoben
* Fehler bei gleichzeitigen Schreibzugriffen behoben

#### 1.1-beta3

* Fehler bei der Verwendung eines benutzerdefinierten TLS-Clients im HTTP/2-Client behoben
* Fehler in 1.1-beta2 behoben

#### 1.1-beta2

* Unterstützung für den Clash-Modus und dessen dauerhafte Speicherung hinzugefügt **1**
* TLS-ECH- und uTLS-Unterstützung in den TLS-Optionen für ausgehende Verbindungen hinzugefügt **2**
* SOCKS4-Anfrage korrigiert
* Fehler bei der Verarbeitung leerer DNS-Ergebnisse behoben

*1*:

Der Moduswechsel über die Clash-API und `store-selected` werden nun unterstützt. Siehe [Experimentelle Funktionen](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) ist eine TLS-Erweiterung, mit der ein Client den ersten Teil seiner ClientHello-Nachricht verschlüsseln kann. Siehe [TLS#ECH](/configuration/shared/tls/#ech-felder-ech-fields).

uTLS ist ein Fork von „crypto/tls“, der vor ClientHello-Fingerprinting schützt. Siehe [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* SOCKS4-Anfrage korrigiert
* Fehler bei der Verarbeitung leerer DNS-Ergebnisse behoben

#### 1.1-beta1

* Unterstützung für die Verwendung mit dem Android-VpnService hinzugefügt **1**
* TUN-Unterstützung für den WireGuard-Outbound hinzugefügt **2**
* System-TUN-Stack hinzugefügt **3**
* Kommentarfilter für die Konfiguration hinzugefügt **4**
* Option hinzugefügt, um den PROXY-Protokoll-Header optional zu machen
* Unterstützung für einseitiges Schließen von Verbindungen in smux hinzugefügt
* DF-Bit für UDP standardmäßig gesetzt **5**
* Standard-MTU für TUN auf 9000 gesetzt
* gVisor auf 20220905.0 aktualisiert

*1*:

In früheren Versionen funktionierte das Android-VPN bei aktiviertem TUN nicht.

Nun werden sowohl TUN über VPN als auch VPN über TUN unterstützt. Siehe [TUN-Inbound](/configuration/inbound/tun#auto_route).

*2*:

In früheren Versionen nutzte der WireGuard-Outbound die langsamere virtuelle Schnittstelle von gVisor.

Durch die automatische Unterstützung der Systemschnittstelle erreicht er dieselbe Leistung wie wireguard-go.

*3*:

Er ist unabhängig von gVisor und bietet in einigen Fällen eine höhere Leistung.

Die Kompatibilität ist geringer, sodass er in manchen Umgebungen möglicherweise nicht verfügbar ist.

*4*:

JSON-Konfigurationsdateien mit Kommentaren werden nun unterstützt.

*5*:

UDP-Fragmentierung wird nun standardmäßig unterbunden.

Auch shadowsocks-libev, shadowsocks-rust und quic-go deaktivieren die Segmentierung standardmäßig.

Siehe [Dial-Felder](/configuration/shared/dial#udp_fragment) und [Listen-Felder](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Abgleich von 4in6-Adressen in ip_cidr korrigiert
* Format der Protokollstufe in der Clash-API korrigiert
* Fehler durch unbekannten Proxytyp in der Clash-API behoben

#### 1.0

* Fehler beim Wiederverbinden von WireGuard behoben
* Fehler im Naive-Inbound behoben
* Fehlermeldung bei ungültigem JSON-Format korrigiert
* Verarbeitung des Beendigungssignals von VMess korrigiert
* Fehler in Hysteria-Streams behoben
* Fehler beim Schließen des Listeners nach einem Fehler in proxyproto behoben

#### 1.0-rc1

* Fehler beim Schreiben von Zeitstempeln ins Protokoll behoben
* Fehler beim Schreiben von null Bytes behoben
* Parallelen Verbindungsaufbau im Direct-Outbound korrigiert
* Fehler beim Schreiben von Trojan-UDP-Paketen behoben
* Fehler im DNS-Routing behoben
* Unterstützung für Attribute in Geosite hinzugefügt
* Dokumentation der [Dial-Felder](/configuration/shared/dial/) aktualisiert

#### 1.0-beta3

* Unterstützung für [verkettete Inbounds](/configuration/shared/listen#detour) hinzugefügt
* Regelelement process_path hinzugefügt
* Unterstützung für Umleitungen unter macOS hinzugefügt
* [Inbound](/configuration/inbound/shadowtls/), [Outbound](/configuration/outbound/shadowtls/) und [Beispiele](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) für ShadowTLS hinzugefügt
* Fehler bei der Paketsuche für andere Android-Benutzer als den Geräteeigentümer behoben
* Typprüfung für socksaddr korrigiert
* Sitzungsstatus von smux korrigiert
* Dokumentation der Inbounds und Outbounds überarbeitet
* Kleinere Fehlerbehebungen

#### 1.0-beta2

* Option strict_route für den [TUN-Inbound](/configuration/inbound/tun#strict_route) hinzugefügt
* Unterstützung für packetaddr im [VMess-Outbound](/configuration/outbound/vmess/#packet_encoding) hinzugefügt
* Leistungsfähigere alternative gRPC-Implementierung hinzugefügt
* [Docker-Image](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) hinzugefügt
* Fehler beim Überschreiben des Ziels durch die Protokollerkennung behoben

#### 1.0-beta1

* Erste Veröffentlichung

##### 2022/08/26

* IPv6-Routing unter Linux korrigiert
* Fehler beim Lesen von DNS-Nachrichten behoben

##### 2022/08/25

* VMess verwendet bei aktiviertem TLS nun zero anstelle von auto
* ALPN-basierten Fallback für Trojan hinzugefügt
* Regel ip_cidr verbessert
* Formatierung von bind_address korrigiert
* Fehler im HTTP-Proxy bei komprimierten Antworten behoben
* Fehler beim Routing von Verbindungen behoben

##### 2022/08/24

* Padding in Naive korrigiert
* Unix-Suchpfad korrigiert
* Fehler beim Schließen von Verbindungen ohne Duplexbetrieb behoben
* Unterstützung für ACME EAB hinzugefügt
* Vorzeitiges Schließen unter Windows behoben und allgemeine Fehlerbehandlung ergänzt
* Erste Übersetzung der Dokumentation ins vereinfachte Chinesisch (zh-CN)

##### 2022/08/23

* Unterstützung für [V2Ray-Transport](/configuration/shared/v2ray-transport/) in VMess und Trojan hinzugefügt
* Unverschlüsselte HTTP-Anfragen im Naive-Inbound zugelassen (ermöglicht die Verwendung mit nginx)
* Unterstützung für das PROXY-Protokoll hinzugefügt
* Speicher wird nach dem Start freigegeben
* X-Forward-For in HTTP-Anfragen wird ausgewertet
* SIGHUP-Signal wird verarbeitet

##### 2022/08/22

* Separate Strategieeinstellung für jeden [DNS-Server](/configuration/dns/server/) hinzugefügt
* Bindungsadresse zu den Outbound-Optionen hinzugefügt

##### 2022/08/21

* [Tor-Outbound](/configuration/outbound/tor/) hinzugefügt
* [SSH-Outbound](/configuration/outbound/ssh/) hinzugefügt

##### 2022/08/20

* Versuch, in socksaddr als FQDN gespeicherte IP-Adressen zu extrahieren
* Fehler beim Auslesen von Paketen unter Android 12 behoben
* Routing auf einigen Android-Geräten korrigiert
* Prozesssuche unter Linux verbessert
* Fehler beim Schreiben der SOCKS5-Authentifizierungsanfrage mit Benutzername und Passwort behoben
* Verbindungen zu privaten Zieladressen werden nicht an eine Schnittstelle gebunden
* [Fallback für Trojan-Verbindungen](/configuration/inbound/trojan#fallback) hinzugefügt

##### 2022/08/19

* [Inbound](/configuration/inbound/hysteria/) und [Outbound](/configuration/outbound/hysteria/) für Hysteria hinzugefügt
* [ACME-Zertifikatsaussteller für TLS](/configuration/shared/tls/) hinzugefügt
* Einlesen der Konfiguration über die Standardeingabe zugelassen (-c stdin)
* gVisor auf 20220815.0 aktualisiert

##### 2022/08/18

* Prozesssuche mit dem lwIP-Stack korrigiert
* Absturz im Shadowsocks-Server behoben
* Absturz bei TUN unter Darwin behoben
* Fehler beim Schreiben des Protokolls in eine Datei behoben

##### 2022/08/17

* Asynchrone DNS-Transporte verbessert

##### 2022/08/16

* Regelelement ip_version für Routing und DNS hinzugefügt
* [WireGuard](/configuration/outbound/wireguard/)-Outbound hinzugefügt

##### 2022/08/15

* Unterstützung für Regeln nach UID, Android-Benutzer und Paket beim [TUN](/configuration/inbound/tun/)-Routing hinzugefügt.

##### 2022/08/13

* Fehler bei gleichzeitigen DNS-Schreibzugriffen behoben

##### 2022/08/12

* Leistungsverbesserungen
* UoT-Option für den [SOCKS](/configuration/outbound/socks/)-Outbound hinzugefügt

##### 2022/08/11

* UoT-Option für den [Shadowsocks](/configuration/outbound/shadowsocks/)-Outbound und UoT-Unterstützung für alle Inbounds hinzugefügt

##### 2022/08/10

* Voll funktionsfähigen [Naive](/configuration/inbound/naive/)-Inbound hinzugefügt
* Option für den Standard-DNS-Server korrigiert ([#9] von iKirby)

##### 2022/08/09

Für frühere Versionen gibt es kein Änderungsprotokoll.

[#9]: https://github.com/SagerNet/sing-box/pull/9
