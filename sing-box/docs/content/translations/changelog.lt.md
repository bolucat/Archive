---
title: Pakeitimų žurnalas
---

#### 1.15.0-beta.1

* Pridėtas IKEv2 kliento ir serverio palaikymas **1**
* Pagerintas MASQUE kliento suderinamumas su serveriais **2**
* Pataisymai ir patobulinimai

**1**:

Naujieji [IKEv2 kliento](/configuration/endpoint/ikev2-client/) ir [IKEv2 serverio](/configuration/endpoint/ikev2-server/) galiniai taškai palaiko IKEv2/IPsec VPN. Naujasis [IKEv2 DNS serveris](/configuration/dns/server/ikev2/) naudoja VPN serverio pateiktus DNS nustatymus.

**2**:

[MASQUE klientas](/configuration/endpoint/masque-client/) dabar palaiko statinius tunelio adresus ir naujas protokolo parinktis, todėl veikia su daugiau serverių.

#### 1.15.0-alpha.18

* Pridėta galimybė iš naujo autentifikuoti Tailscale galinį tašką **1**
* Pataisymai ir patobulinimai

**1**:

Dabar galite iš naujo autentifikuoti [Tailscale](/configuration/endpoint/tailscale/) galinį tašką neatsijungdami. Tai galite padaryti grafinėse programose, valdymo skydelyje arba komanda `sing-box api tailscale reauthenticate`.

#### 1.14.9

* „App Store“ skirtose iOS ir tvOS versijose atmetama parinktis `tun.loopback_address`
* Pataisymai ir patobulinimai

#### 1.15.0-alpha.17

* tailscale atnaujinta iki versijos v1.106.3
* Pataisymai ir patobulinimai

#### 1.14.8

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.16

* Pataisymai ir patobulinimai

#### 1.14.7

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.15

* Pataisymai ir patobulinimai

#### 1.14.6

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.14

* Nutrauktas go1.25 palaikymas **1**
* Pašalintas Linux darbalaukio programos paketo konfliktas su CLI paketu **2**
* quic-go atnaujinta iki versijos v0.66.0
* tailscale atnaujinta iki versijos v1.106.1
* Pataisymai ir patobulinimai

**1**:

Dėl priežiūros sunkumų sing-box 1.15.0 kompiliuoti reikia bent Go 1.26.11.

**2**:

Linux [darbalaukio programos](/clients/desktop/) (`SFL`) paketo pavadinimas pakeistas iš `sing-box` į `sfl`. Paketas nebediegia `/usr/bin/sing-box`. Esami SFL naudotojai prieš diegdami naująjį paketą turi vieną kartą pašalinti senąjį `sing-box` paketą (tarnybos duomenys kataloge `/var/lib/sing-box-daemon` išsaugomi).

#### 1.14.5

* NaiveProxy atnaujinta iki versijos 154.0.8037.49-2
* Pašalintas Linux darbalaukio programos paketo konfliktas su CLI paketu **1**
* Pataisymai ir patobulinimai

**1**:

Linux [darbalaukio programos](/clients/desktop/) (`SFL`) paketo pavadinimas pakeistas iš `sing-box` į `sfl`. Paketas nebediegia `/usr/bin/sing-box`. Esami SFL naudotojai prieš diegdami naująjį paketą turi vieną kartą pašalinti senąjį `sing-box` paketą (tarnybos duomenys kataloge `/var/lib/sing-box-daemon` išsaugomi).

#### 1.15.0-alpha.13

* Pataisymai ir patobulinimai

#### 1.14.4

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.12

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.11

* Pataisymai ir patobulinimai

#### 1.14.3

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.10

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.9

* NaiveProxy atnaujinta iki versijos 154.0.8037.49-2
* Pataisymai ir patobulinimai

#### 1.15.0-alpha.8

* Pridėti taisyklių elementai `dns_server_address` ir `dns_search_domain` **1**
* Pataisymai ir patobulinimai

**1**:

Galima tikrinti serverių adresus ir paieškos domenus, kuriuos DNS serveriai gauna iš sistemos, per DHCP arba VPN.

Žr. [Maršrutizavimo taisyklė](/configuration/route/rule/#dns_server_address) ir [DNS taisyklė](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.7

* Pridėtas MASQUE kliento ir serverio palaikymas **1**
* HTTP tarpiniame serveryje pridėtas HTTP/2, HTTP/3 ir UDP palaikymas **2**
* Pridėta galimybė prisegti visą TLS sertifikatą **3**
* Pataisymai ir patobulinimai

**1**:

Naujieji [MASQUE kliento](/configuration/endpoint/masque-client/) ir [MASQUE serverio](/configuration/endpoint/masque-server/) galiniai taškai leidžia persiųsti IP srautą per HTTP (CONNECT-IP). Jie palaiko HTTP/1.1, HTTP/2 ir HTTP/3, adresų priskyrimą ir maršrutų skelbimą. Galima naudoti vidinį tinklo protokolų steką arba sistemos TUN sąsają.

**2**:

Perrašytas HTTP tarpinio serverio kodas. Įeinantys ir išeinantys HTTP ryšiai dabar palaiko HTTP/2, HTTP/3 ir UDP srauto persiuntimą per CONNECT-UDP.

Išeinantiems HTTP ryšiams pagal numatytuosius nustatymus dabar naudojamas HTTP/2, o prireikus automatiškai pereinama prie HTTP/1.1. Konfigūracijose su `path` arba antrašte `Host` ir toliau naudojamas HTTP/1.1. HTTP/3 galima įjungti parinktimi `version`.

Terminas „MASQUE VPN“ paprastai reiškia CONNECT-IP. CONNECT ir CONNECT-UDP derinys išplečia HTTP tarpinio serverio galimybes. IETF protokolus CONNECT-UDP ir CONNECT-IP bendrai vadina [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Tradicinis CONNECT metodas TCP srautui persiųsti pats savaime nėra MASQUE protokolas.

Žr. [Įeinantis HTTP ryšys](/configuration/inbound/http/) ir [Išeinantis HTTP ryšys](/configuration/outbound/http/).

**3**:

Naujosios TLS parinktys `certificate_sha256` ir `client_certificate_sha256` leidžia prisegti viso sertifikato SHA-256 maišos reikšmę ir papildo esamas viešojo rakto prisegimo parinktis.

Žr. [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.5

* Pridėtas Tailcat palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

[Tailcat](https://github.com/tailscale/tailcat) – tai Tailscale duomenų perdavimo dalis be valdymo dalies. Tiesioginiai WireGuard tuneliai tarp dviejų taškų užmezgami per DERP, palaikomas NAT apėjimas.

Žr. [Įeinantis Tailcat ryšys](/configuration/inbound/tailcat/) ir [Išeinantis Tailcat ryšys](/configuration/outbound/tailcat/).

DERP paslauga gali tikrinti Tailcat klientus naudodama naujas parinktis `verify_client_inbound` ir `verify_client_key`. Žr. [DERP paslauga](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Pataisymai ir patobulinimai

#### 1.14.1

* Pataisymai ir patobulinimai

#### 1.15.0-alpha.3

* Naujasis TCP/IP protokolų stekas gerokai padidino TUN našumą **1**
* Pataisymai ir patobulinimai

**1**:

Nuo 1.15.0 versijos sing-tun naudoja nuosavą TCP/IP protokolų steką. Palyginti su visomis ankstesnėmis realizacijomis, gerokai padidėjo didžiausias pasiekiamas našumas, sumažėjo energijos ir atminties sąnaudos. Norėdami juo naudotis, pašalinkite parinktį `stack`.

Parinktis `stack` pasenusi ir bus pašalinta iš sing-box 1.17.0. Žr. [Perkėlimas](/migration/#tun-steko-perkėlimas-migrate-tun-stack).

#### 1.15.0-alpha.1

* Android sistemoje įdiegtos visos `auto_redirect` funkcijos **1**
* Pridėta galinio taško parinktis `on_demand` **2**
* Įdiegtas į talpyklos failą rašomų duomenų buferizavimas **3**
* Pataisymai ir patobulinimai

**1**:

Android sistemoje dabar galima naudotis visomis `auto_redirect` funkcijomis per grafinės programos tarnybą arba komandų interpretatorių, veikiančius su root teisėmis.

Žr. [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Prireikus galima atjungti galinį tašką.

Žr. [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN klientas](/configuration/endpoint/openvpn-client/#on_demand) ir [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Žr. [Talpyklos failas](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Svarbiausi pakeitimai nuo 1.13 versijos

* iOS ir tvOS programos vėl pasiekiamos parduotuvėje [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Pridėtas OpenVPN kliento ir serverio palaikymas **2**
* Pridėtas OpenConnect kliento palaikymas **3**
* Pridėtas Snell protokolo palaikymas **4**
* Pridėtas L3 persiuntimo palaikymas ir išeinantis ryšys bridge **5**
* Pridėtas tinklo vardų sričių palaikymas **6**
* Pristatome sing-box API paslaugą, valdymo skydelį ir nuotolinį valdymą **7**
* Pridėta komanda `api` **8**
* Pridėtos USB/IP paslaugos **9**
* Pridėta Hysteria Realm paslauga ir Hysteria2 NAT apėjimo palaikymas **10**
* Hysteria2 dabar palaiko Chrome QUIC atspaudo imitavimą, BBR profilį, atsitiktinius prievadų keitimo intervalus ir gecko maskavimą **11**
* Pridėtas DNS taisyklės veiksmas `evaluate`, atsakymų tikrinimo laukai ir lygiagretus DNS atsakymų vertinimas **12**
* `ip_version` ir `query_type` dabar taikomi ir vidinėms DNS užklausoms **13**
* Patikslinta, kaip tikrinamos taisyklių rinkinių sąlygos, kai ankstesnė elgsena buvo neapibrėžta **14**
* Pridėta optimistinė DNS talpykla **15**
* Pridėtos DNS užklausų skirtojo laiko parinktys **16**
* Pridėtas mDNS serveris ir DNS taisyklės elementas `preferred_by` **17**
* Pridėti taisyklių elementai `source_mac_address` ir `source_hostname` **18**
* Galima tinkinti TUN DNS režimą, o sąsajos DNS užklausos pagal numatytuosius nustatymus perimamos **19**
* Pridėtos naujos UDP NAT parinktys **20**
* Išankstinio tikrinimo metu dabar palaikomas `sniff` **21**
* Suvienodintas HTTP klientas **22**
* Suvienodinti HTTP/2 ir QUIC parametrai **23**
* ACME palaikymas pertvarkytas į sertifikatų teikėjų sistemą **24**
* Pridėti Cloudflare Origin CA ir Tailscale sertifikatų teikėjai **25**
* Pridėtas TLS klastojimas **26**
* Pridėti Windows ir „Apple“ TLS varikliai bei „Apple“ HTTP variklis **27**
* Pridėtas Tailscale SSH serverio ir Taildrop palaikymas **28**
* Pridėtas JSON Schema palaikymas **29**
* Taisyklių rinkiniai dabar palaiko kelias žymes ir `initial_path` **30**
* Maršrutizavimo taisyklėse, DNS taisyklėse ir taisyklėse be veiksmo pridėtas elementas `package_name_regex`
* Pridėti DNS taisyklių elementai `query_client_subnet` ir `query_dnssec` bei DNS taisyklės veiksmo parinktis `remove_client_subnet`
* Išeinančiam SSH ryšiui pridėtos šifro, MAC ir raktų mainų algoritmų parinktys
* Pridėtas įeinantis ryšys cloudflared
* Pridėtos TUN parinktys `include_mac_address` ir `exclude_mac_address`
* Pridėta TLS parinktis `handshake_timeout`
* Pridėtos Tailscale parinktys `listen_port` ir `accept_search_domain`
* Išsaugomi komentarai formatuojant
* Kaip sutarta, pašalintos [pasenusios funkcijos](/deprecated/)
* Pristatome [sing-box darbalaukio programą](/clients/desktop/) Windows ir Linux sistemoms **31**
* Pridėtas iOS „jailbreak“ leidimas **32**
* „Apple“ platformų, Android ir darbalaukio programose pridėtas automatinis užbaigimas JSON redaktoriuje, energijos sąnaudų ataskaita ir eksportuojamų ataskaitų šifravimas, patobulinta naujinimo priemonė
* Linux paketams ir Docker pridėti beta, testing ir oldstable leidimų kanalai **33**
* Nutrauktas go1.24 palaikymas **34**
* quic-go atnaujinta iki versijos v0.61.0
* gVisor atnaujinta iki versijos 20260727.0
* Tailscale atnaujinta iki versijos v1.102.1
* uTLS atnaujinta iki versijos v1.8.7
* NaiveProxy atnaujinta iki versijos v150.0.7871.63-2

**1**:

„Apple“ platformų programos perkeltos į naują „Apple“ kūrėjo paskyrą. iOS ir tvOS programos vėl pasiekiamos „App Store“ pavadinimu „sing-box MT“. Ankstesnės „App Store“ versijos („sing-box VT“) naudotojams reikia įdiegti naują programą.

Dėl programos teisių apribojimų SFM nebėra „macOS App Store“. Naudokite [atskirą versiją](/clients/apple/#atsisiuntimas-savarankiška-macos-versija-download-macos-standalone-version). Ji nepaveldi ankstesnės programos profilių ir nustatymų. Žr. [Perkėlimas](/migration/#savarankiško-macos-kliento-duomenų-perkėlimas-migrate-the-macos-standalone-client-data).

**2**:

Naujieji [OpenVPN kliento](/configuration/endpoint/openvpn-client/) ir [OpenVPN serverio](/configuration/endpoint/openvpn-server/) galiniai taškai suderinami su standartiniais OpenVPN klientais ir serveriais. Jie palaiko statinio rakto režimą, senesnius šifrus ir maišos funkcijas, su OpenVPN suderinamas sertifikatų patikras, tunelio adresavimo, MSS skaičiavimo, apsaugos nuo pakartojimo langų, laikmačių ir pakartotinio TLS parametrų derinimo parinktis. Naujasis [OpenVPN DNS serveris](/configuration/dns/server/openvpn/) naudoja OpenVPN serverių siunčiamas DNS parinktis. Interaktyvus kliento autentifikavimas galimas sing-box grafinėse programose ir [valdymo skydelyje](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Naujasis [OpenConnect kliento](/configuration/endpoint/openconnect/) galinis taškas palaiko Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ir Juniper Network Connect VPN serverius. Palaikomas bendrasis prisijungimas (SSO) prie AnyConnect, esami autentifikavimo seansai, autentifikavimas naudojant OIDC Bearer, AnyConnect glaudinimas ir Fortinet įrenginio patikra naudojant [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Naujasis [OpenConnect DNS serveris](/configuration/dns/server/openconnect/) naudoja serverio nurodytus padalytojo DNS sprendiklius. Interaktyvus autentifikavimas galimas sing-box grafinėse programose ir [valdymo skydelyje](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge mano, kad [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) gali likti nepastebimas, kol jo kodas uždaras, o pats protokolas mažai paplitęs. Tačiau 2026 metais tai jau neįmanoma. Snell tebeturi pranašumų prieš kitus atsitiktinį srautą generuojančius protokolus, pavyzdžiui, palaiko multipleksavimą išlaikydamas visą TCP semantiką ir pasižymi srauto charakteristikų įvairove. Todėl, užuot išradinėję dviratį iš naujo, [įgyvendinome jį Go kalba](https://github.com/SagerNet/sing-snell). Palaikomos visos funkcijos, išskyrus v5 QUIC tarpinį serverį. Veiksena kuo artimesnė oficialiai realizacijai, o našumas bent toks pat.

Žr. [Įeinantis Snell ryšys](/configuration/inbound/snell/) ir [Išeinantis Snell ryšys](/configuration/outbound/snell/).

**5**:

Išplėtus sing-box 1.13.0 įdiegtą ICMP persiuntimo per tarpinį serverį palaikymą, TCP ir UDP srautą iš įeinančių L3 ryšių (TUN, WireGuard ir Tailscale) dabar galima persiųsti tiesiai į WireGuard ir Tailscale galinius taškus L3 lygmenyje, nekonvertuojant srauto iš L3 į L4.

Naujasis išeinantis ryšys [`bridge`](/configuration/outbound/bridge/) yra ryšio `direct` atitikmuo L3 lygmenyje. Jis persiunčia L3 srautą (TCP, UDP ir ICMP) iš TUN ar kitų L3 galinių taškų tiesiogiai per tinklo sąsają. Tam reikia papildomų teisių. Palaikomos Linux, macOS, Windows (per WinDivert), Android su root teisėmis ir iOS su pašalintais apribojimais („jailbreak“). Taip pat veikia su maršrutizavimo taisyklės elementu [`preferred_by`](/configuration/route/rule/#preferred_by).

Žr. [Išankstinis tikrinimas](/configuration/shared/pre-match/).

**6**:

Naujoji parinktis [`network_namespaces`](/configuration/network-namespace/) apibrėžia Linux tinklo vardų sritis įeinantiems ir išeinantiems ryšiams. Sritis pagal žymę galima nurodyti naujajame TUN lauke [`netns`](/configuration/inbound/tun/#netns) bei esamuose [klausymosi](/configuration/shared/listen/#netns) ir [ryšio užmezgimo](/configuration/shared/dial/#netns) laukuose `netns`.

Pasirinkus tipą [`unshare`](/configuration/network-namespace/unshare/), tinklo vardų sritis sukuriama paleidžiant programą be root teisių. Be šių teisių veikianti sing-box gali toje srityje sukurti TUN sąsają (įskaitant `auto_route` ir `auto_redirect`). Į sritį galima patekti naudojant `nsenter`.

**7**:

Naujoji [sing-box API paslauga](/configuration/service/api/) yra gRPC serveris, skirtas veikiančiam sing-box egzemplioriui stebėti ir valdyti. Ji teikia tą pačią sąsają, kurią vietoje naudoja grafinės programos. Galima stebėti paslaugos būseną, peržiūrėti žurnalus, valdyti išeinančių ryšių grupes (pasirinkti ryšį ir tikrinti URL) bei Clash režimą, sekti ryšius, tikrinti tinklo kokybę ir STUN, atlikti Tailscale operacijas. Naudojant parinktį [`dashboard`](/configuration/service/api/#dashboard), paslauga taip pat gali atsisiųsti, atnaujinti ir tiesiogiai per savo klausyklą pateikti [sing-box-dashboard](/configuration/service/api/#dashboard).

Grafinėmis programomis galima valdyti nuotolinius sing-box egzempliorius, kuriuose veikia API paslauga. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) – naujas šios paslaugos žiniatinklio klientas, teikiantis beveik tas pačias galimybes kaip ir grafinės programos. Viešasis egzempliorius pasiekiamas adresu <http://sing-box-dashboard.sagernet.org> (trumpasis adresas dash.sing-box.app).

**8**:

Naujoji komanda `sing-box api` yra komandinės eilutės klientas, skirtas [API paslaugai](/configuration/service/api/), suteikiantis tas pačias operacijas, kurios prieinamos grafinėse programose ir „sing-box Dashboard“.

**9**:

Naujosios [USB/IP serverio](/configuration/service/usbip-server/) ir [USB/IP kliento](/configuration/service/usbip-client/) paslaugos eksportuoja ir importuoja USB įrenginius per [USB/IP](https://usbip.sourceforge.net/) protokolą. Jų pagrindas – [sing-usbip](https://github.com/SagerNet/sing-usbip), palaikantis įrenginių prijungimą veikimo metu ir suderinamas su standartiniu USB/IP. Konfigūracijoje pasirinktus vietinius įrenginius (`provider: default`) galima eksportuoti per komandų eilutę Linux, Windows ir macOS sistemose. Tam reikia papildomų teisių (macOS taip pat reikia su CGO sukompiliuotos versijos ir išjungtos „System Integrity Protection“ funkcijos). Pasirinkus `provider: dynamic`, įrenginius veikimo metu per API paslaugą pateikia grafinės programos arba [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**10**:

Naujoji [Hysteria Realm paslauga](/configuration/service/hysteria-realm/) padeda Hysteria2 klientams ir serveriams užmegzti ryšį per NAT. Už NAT esantys Hysteria2 serveriai registruojasi šioje paslaugoje naudodami naująjį įeinančio ryšio lauką [`realm`](/configuration/inbound/hysteria2/#realm), o klientai per ją jungiasi prie serverių naudodami naująjį išeinančio ryšio lauką [`realm`](/configuration/outbound/hysteria2/#realm). Parinktis [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) leidžia ryšiams su paslauga naudoti tik vieną IP versiją, o [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) palaiko UDP prievado susiejimą vietiniame tinklų sietuve per UPnP arba NAT-PMP.

**11**:

Hysteria2 klientas dabar pagal numatytuosius nustatymus imituoja Chrome QUIC ryšio užmezgimą, todėl srautą sunkiau atpažinti pagal šio proceso atspaudą. Kadangi Chrome nenurodo, kad palaiko Ed25519, nepavyks užmegzti ryšio su serveriais, naudojančiais Ed25519 sertifikatus. Žr. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Taip pat pridėtos parinktys [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) ir [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max), o greta `salamander` atsirado naujas QUIC srauto maskavimo būdas `gecko` su konfigūruojamais laukais [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) ir [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Atsakymo tikrinimo laukai ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ir [`response_extra`](/configuration/dns/rule/#response_extra)) naudojami įvertintam DNS atsakymui tikrinti. Juos įjungia naujasis laukas [`match_response`](/configuration/dns/rule/#match_response), o duomenis pateikia ankstesnis DNS taisyklės veiksmas [`evaluate`](/configuration/dns/rule_action/#evaluate). Veiksmu [`respond`](/configuration/dns/rule_action/#respond) įvertintą atsakymą taip pat galima grąžinti tiesiogiai.

Veiksmu `evaluate` kiekvienam atsakymui galima priskirti `tag`. Taip galima vienu metu turėti kelis įvertintus atsakymus ir pasirinkti juos pagal `match_response` taisyklėse nurodytas žymes. Naujasis laukas [`race`](/configuration/dns/rule_action/#race) leidžia lygiagrečiai tikrinti nuo atsakymų priklausančias taisykles. Pritaikoma pirmoji atitikusi taisyklė, o likusios užklausos atšaukiamos. Parinktis `speculative` leidžia pradėti `evaluate` ir `route` užklausas dar laukiant lygiagrečiai tikrinamų taisyklių rezultatų.

Pasenusiais laikomi ankstesni adresų filtravimo laukai DNS taisyklėse (`ip_cidr` ir `ip_is_private` be `match_response`), DNS taisyklės veiksmo parinktis `strategy` ir DNS taisyklės elementas `rule_set_ip_cidr_accept_empty`. Visi trys bus pašalinti iš sing-box 1.16.0. Žr. [Perkėlimas](/migration/#adresų-filtrų-laukų-perkėlimas-į-atsakymų-atitikimą-migrate-address-filter-fields-to-response-matching).

**13**:

DNS taisyklių laukai `ip_version` ir `query_type` bei nurodytų taisyklių rinkinių laukas `query_type` dabar taikomi kiekvieną kartą tikrinant DNS taisykles, įskaitant vidines domenų vardų užklausas, neskirtas konkrečiam DNS serveriui (pvz., maršrutizavimo taisyklės veiksmą `resolve` be nustatyto `server`). Šių laukų nebegalima derinti su jokiais **12** punkte pasenusiais paskelbtais DNS laukais toje pačioje DNS konfigūracijoje. Tokia konfigūracija atmetama paleidžiant programą. Žr. [Perkėlimas](/migration/#ip_version-ir-query_type-veikimo-pakeitimai-dns-taisyklėse-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Taisyklių rinkinių tikrinimas visada buvo apibūdinamas kaip sujungimas – laikoma, kad rinkinio taisyklių laukai įtraukiami į rinkinį nurodančią taisyklę. Tačiau toks aprašymas aiškus tik tada, kai rinkinyje yra viena `default` taisyklė be `invert`. Dabar laukai sujungiami tik šiuo atveju. Kiekvienas kitas nurodytas rinkinys tikrinamas kaip `other field` ir laikomas atitinkančiu sąlygą, jei ją savarankiškai atitinka bent viena rinkinio taisyklė. Kadangi ankstesnė veiksena ištaisytais atvejais buvo iš esmės neapibrėžta, netikėta ir sunkiai suprantama, šio pakeitimo nelaikome pažeidžiančiu suderinamumą. Išimtis – konfigūracijos, kurios veikė jų autoriams nesuprantant kodėl.

**15**:

Optimistinė DNS talpykla iškart grąžina nebegaliojantį atsakymą ir atnaujina jį fone. Taip sutrumpėja ilgiausiai trunkančių pakartotinių užklausų delsa. Šią funkciją įjungia DNS parinktis [`optimistic`](/configuration/dns/#optimistic). Naujoji talpyklos failo parinktis [`store_dns`](/configuration/experimental/cache-file/#store_dns) leidžia išsaugoti talpyklą tarp paleidimų. DNS taisyklių veiksmuose ir maršrutizavimo taisyklės veiksme `resolve` kiekvienai užklausai galima nustatyti lauką [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

DNS parinktis `independent_cache` ir talpyklos failo parinktis `store_rdrc` (ją pakeitė `store_dns`) laikomos pasenusiomis. Abi bus pašalintos iš sing-box 1.16.0. Žr. [Perkėlimas](/migration/#nepriklausomo-dns-podėlio-perkėlimas-migrate-independent-dns-cache).

**16**:

Pridėta parinktis [`dns.timeout`](/configuration/dns/#timeout). Jos reikšmę kiekvienai užklausai galima pakeisti naudojant [DNS taisyklės veiksmą](/configuration/dns/rule_action/#timeout) arba [maršrutizavimo taisyklės veiksmą `resolve`](/configuration/route/rule_action/#timeout). Prie [`domain_resolver`](/configuration/shared/dial/#domain_resolver) taip pat pridėtas laukas `timeout`.

**17**:

Naujasis [mDNS serveris](/configuration/dns/server/mdns/) siunčia užklausas vietiniame tinkle daugiaadresiu būdu. Numatytasis [vietinis DNS serveris](/configuration/dns/server/local/) taip pat apdoroja `*.local.` ir vietinės jungties IPv4 bei IPv6 adresų atvirkštinių zonų užklausas. Naujoji parinktis [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) leidžia atsakyti į vienos žymos vardų užklausas naudojant [kaimyninių įrenginių sprendiklį](/configuration/shared/neighbor/).

Naujasis DNS taisyklės elementas [`preferred_by`](/configuration/dns/rule/#preferred_by) atitinka domenus, kuriems išvardyti DNS serveriai teikia pirmenybę. Palaikomi serverių tipai `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` ir `resolved`.

**18**:

Pridėti taisyklių elementai vietinio tinklo įrenginiams atpažinti pagal MAC adresą ir kompiuterio vardą, naudojant [kaimyninių įrenginių paiešką](/configuration/shared/neighbor/). Palaikoma Linux ir macOS sistemose bei Android ir macOS grafinėse programose.

Žr. [Maršrutizavimo taisyklė](/configuration/route/rule/#source_mac_address) ir [DNS taisyklė](/configuration/dns/rule/#source_mac_address).

**19**:

Įeinančiam TUN ryšiui pridėti laukai [`dns_mode`](/configuration/inbound/tun/#dns_mode) ir [`dns_address`](/configuration/inbound/tun/#dns_address). Numatytasis režimas `hijack` dabar konfigūruoja sąsajos DNS platformos priemonėmis (per `systemd-resolved` Linux sistemoje, atskirai kiekvienai sąsajai Windows sistemoje ir „Apple“ platformose). Jis taip pat įjungia DNS užklausų perėmimą platformos lygmeniu (Linux sistemoje naudojama `iproute2` taisyklė, įjungus `auto_redirect` – nftables DNAT, o Windows sistemoje įjungus `strict_route` – WFP filtrai).

**20**:

Naujaisiais [UDP NAT](/configuration/shared/udp-nat/) laukais [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ir [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) galima nustatyti NAT susiejimo bei filtravimo veikseną ir didžiausią UDP NAT seansų skaičių įeinantiems TUN ir TProxy ryšiams bei WireGuard galiniam taškui.

**21**:

Veiksmas `sniff` dabar veikia iš anksto tikrinant UDP ryšius.

Žr. [Išankstinis tikrinimas](/configuration/shared/pre-match/#sniff).

**22**:

Naujoji aukščiausio lygio parinktis [`http_clients`](/configuration/shared/http-client/) apibrėžia daugkartinio naudojimo HTTP klientus (variklį, versiją, ryšio užmezgimo priemonę, TLS, HTTP/2 ir QUIC parametrus). Išeinančias HTTP užklausas siunčiantys komponentai – nuotoliniai taisyklių rinkiniai, ACME ir Cloudflare Origin CA sertifikatų teikėjai bei DERP `verify_client_url` – dabar priima tiesiogiai nurodytą HTTP kliento objektą arba `http_clients` įrašo žymę. Jie pakeičia anksčiau kiekviename komponente atskirai nurodytus ryšio užmezgimo ir TLS laukus.

Parinktis [`route.default_http_client`](/configuration/route/#default_http_client) nustato numatytąjį nuotolinių taisyklių rinkinių klientą. Ankstesnis atsarginis būdas (naudoti numatytąjį išeinantį ryšį, kai `http_clients` visiškai tuščias) laikomas pasenusiu ir bus pašalintas iš sing-box 1.16.0 kartu su senąja nuotolinio taisyklių rinkinio parinktimi `download_detour`.

**23**:

QUIC pagrįstiems išeinantiems ryšiams ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ir HTTP klientams, naudojantiems HTTP/2 arba HTTP/3, dabar taikomi bendri [HTTP/2](/configuration/shared/http2/) ir [QUIC](/configuration/shared/quic/) parametrai.

Hysteria v1 derinimo laukai `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ir `disable_mtu_discovery` laikomi pasenusiais ir bus pašalinti iš sing-box 1.16.0.

**24**:

Tiesiogiai TLS nustatymuose nurodomos ACME parinktys paseno. Jas pakeitė [sertifikatų teikėjų](/configuration/shared/certificate-provider/) sistema, į kurią nurodo naujasis TLS laukas [`certificate_provider`](/configuration/shared/tls/#certificate_provider). [ACME](/configuration/shared/certificate-provider/acme/) teikėjui pridėtos parinktys `account_key`, `key_type`, `profile` (įskaitant IP adresų sertifikatus) ir `http_client`, o [DNS-01 patikros](/configuration/shared/dns01_challenge/) teikėjams – `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` ir `override_domain`. Žr. [Perkėlimas](/migration/#įterptojo-acme-perkėlimas-į-sertifikatų-teikėją-migrate-inline-acme-to-certificate-provider).

**25**:

Žr. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) ir [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Pridėti išeinančio TLS ryšio laukai [`spoof`](/configuration/shared/tls/#spoof) ir [`spoof_method`](/configuration/shared/tls/#spoof_method) bei maršrutizavimo taisyklės veiksmo laukai [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) ir [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Įjungus šią funkciją, prieš užmezgant tikrąjį ryšį siunčiamas suklastotas ClientHello su leidžiamu SNI, siekiant suklaidinti pagal SNI filtruojančius tarpinius įrenginius. Linux ir macOS sistemose reikia `CAP_NET_RAW` ir `CAP_NET_ADMIN` arba root teisių, o Windows sistemoje – administratoriaus teisių (ARM64 nepalaikoma).

**27**:

Windows 17763 ir naujesnėse versijose nustačius išeinančio TLS ryšio lauko [`engine`](/configuration/shared/tls/#engine) reikšmę `windows`, TLS ryšį per SSPI užmezga Schannel.

Nustačius išeinančio TLS ryšio lauko `engine` reikšmę `apple`, TLS ryšys užmezgamas per `Network.framework`. Nustačius [HTTP kliento lauko `engine`](/configuration/shared/http-client/#engine) reikšmę `apple`, HTTP užklausos siunčiamos per `NSURLSession`.

**28**:

Naujasis laukas [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) paleidžia Tailscale SSH serverį tailnet tinklo 22 prievade. Prieigą valdo Tailscale administravimo konsolėje nustatytas SSH prieigos valdymo sąrašas (ACL).

[Tailscale](/configuration/endpoint/tailscale/) galiniai taškai dabar taip pat palaiko [Taildrop](https://tailscale.com/kb/1106/taildrop). Gauti failai saugomi parinktyje [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) nurodytame kataloge. Failus galima siųsti ir tvarkyti grafinėse programose, valdymo skydelyje arba komanda `sing-box api`.

**29**:

sing-box dabar teikia konfigūracijos schemą [JSON Schema](/configuration/schema/) formatu, todėl suderinamuose redaktoriuose veikia automatinis užbaigimas ir tikrinimas. Su dokumentacija paskelbtą schemą galima pasirinkti naujuoju aukščiausio lygio lauku `$schema`. Naujoji komanda `sing-box schema` sugeneruoja dabartinį vykdomąjį failą ir jo kompiliavimo žymes atitinkančią schemą.

**30**:

Taisyklių rinkinio lauke [`tag`](/configuration/rule-set/#tag) dabar galima pateikti žymių sąrašą ir vienu metu apibrėžti kelis taisyklių rinkinius, kurių kitos parinktys sutampa. Lauke `path` arba `url` vietaženklis `{tag}` pakeičiamas atitinkama žyme. Naujoji parinktis [`initial_path`](/configuration/rule-set/#initial_path) nurodo pradinį nuotolinių taisyklių rinkinių turinį.

**31**:

Naujoji [sing-box darbalaukio programa](/clients/desktop/) teikia tokias pat galimybes kaip ir kitos standartinės sing-box grafinės programos. Ji skirta Windows 10 ir naujesnėms versijoms (x64 / x86 / arm64) bei Linux (x64 / arm64 / armv7l) ir platinama per [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Iš [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) galima atsisiųsti naują [sing-box „Apple“ platformoms](/clients/apple/) iOS programos versiją įrenginiams su pašalintais apribojimais („jailbreak“). Ji platinama kaip `.deb` paketas, skirtas iOS 15.0+ su „rootless“ tipo „jailbreak“. Be „App Store“ ir „TestFlight“ versijų galimybių, ji gali įrenginyje paleisti [Tailscale SSH serverį](/configuration/endpoint/tailscale/#ssh_server) ir palaiko [procesų tikrinimą](/configuration/route/rule/#process_name) maršrutizavimo bei DNS taisyklėse.

**33**:

Linux paketai ir Docker atvaizdžiai dabar platinami keturiais kanalais – `sing-box` / `latest` (stabilusis leidimas), `sing-box-beta` / `latest-beta` (preliminarus stabiliosios šakos leidimas), `sing-box-testing` / `latest-testing` (bandomoji šaka) ir `sing-box-oldstable` / `latest-oldstable` (ankstesnė stabilioji šaka).

**34**:

Dėl priežiūros sunkumų sing-box 1.14.0 kompiliuoti reikia bent Go 1.25.

#### 1.14.0-rc.5

* Pataisymai ir patobulinimai

#### 1.13.21

* Pataisymai ir patobulinimai

#### 1.14.0-rc.4

* Pataisymai ir patobulinimai

#### 1.13.20

* Pataisymai ir patobulinimai

#### 1.14.0-rc.2

* „Apple“ platformų programos perkeltos į naują „Apple“ kūrėjo paskyrą **1**
* Pataisymai ir patobulinimai

**1**:

Atskira macOS programa nepaveldi profilių ir nustatymų, žr. [Perkėlimas](/migration/#savarankiško-macos-kliento-duomenų-perkėlimas-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Pataisymai ir patobulinimai

#### 1.13.19

* Pataisymai ir patobulinimai

#### 1.14.0-beta.16

* Pataisymai ir patobulinimai

#### 1.14.0-beta.15

* Pridėta komanda `api` **1**
* Pridėtas Taildrop palaikymas **2**
* Pridėta parinktis `listen_port` Tailscale galiniam taškui
* Pataisymai ir patobulinimai

**1**:

Naujoji komanda `sing-box api` yra komandinės eilutės klientas, skirtas [API paslaugai](/configuration/service/api/), suteikiantis tas pačias operacijas, kurios prieinamos grafinėse programose ir „sing-box Dashboard“.

**2**:

[Tailscale](/configuration/endpoint/tailscale/) galiniai taškai dabar palaiko [Taildrop](https://tailscale.com/kb/1106/taildrop) – Tailscale failų dalijimosi funkciją. Gauti failai saugomi kataloge, sukonfigūruotame naujoje parinktyje [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (numatytoji reikšmė – `Taildrop`). Failus galima siųsti ir tvarkyti per grafines programas, „sing-box Dashboard“ arba naująją komandą `sing-box api`.

#### 1.14.0-beta.14

* Pataisymai ir patobulinimai

#### 1.13.18

* naiveproxy atnaujinta iki versijos v150.0.7871.63-1
* Pataisymai ir patobulinimai

#### 1.14.0-beta.10

* Pataisymai ir patobulinimai

#### 1.14.0-beta.7

* Hysteria2 pridėtas Chrome QUIC atspaudo imitavimas **1**
* quic-go atnaujinta iki versijos v0.61.0
* tailscale atnaujinta iki versijos v1.102.1
* gvisor atnaujinta iki versijos 20260727.0
* Pataisymai ir patobulinimai

**1**:

Hysteria2 klientas dabar pagal numatytuosius nustatymus imituoja Chrome QUIC ryšio užmezgimą, todėl srautą sunkiau atpažinti pagal šio proceso atspaudą. Kadangi Chrome nenurodo, kad palaiko Ed25519, nepavyks užmegzti ryšio su serveriais, naudojančiais Ed25519 sertifikatus. Žr. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Pagal numatytuosius nustatymus AnyTLS užklausose nebesiunčiami kliento metaduomenys **1**
* naiveproxy atnaujinta iki versijos v150.0.7871.63-1
* Pataisymai ir patobulinimai

**1**:

Nustatėme, kad AnyTLS klientas siunčia metaduomenis, kurių **atvirojo kodo serveris nenaudoja**. Gavome pranešimų, kad kai kurie paslaugų teikėjai pagal juos sudaro naudotojų profilius ir diskriminuoja naudotojus. Dabar pagal numatytuosius nustatymus metaduomenis paliekame tuščius ir leidžiame juos tinkinti. Žr. [AnyTLS kliento metaduomenys](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Pagal numatytuosius nustatymus AnyTLS užklausose nebesiunčiami kliento metaduomenys **1**
* Pataisymai ir patobulinimai

**1**:

Nustatėme, kad AnyTLS klientas siunčia metaduomenis, kurių **atvirojo kodo serveris nenaudoja**. Gavome pranešimų, kad kai kurie paslaugų teikėjai pagal juos sudaro naudotojų profilius ir diskriminuoja naudotojus. Dabar pagal numatytuosius nustatymus metaduomenis paliekame tuščius ir leidžiame juos tinkinti. Žr. [AnyTLS kliento metaduomenys](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Pataisymai ir patobulinimai

#### 1.13.15

* Pataisymai ir patobulinimai

#### 1.14.0-beta.2

* Pridėtas [JSON Schema](/configuration/schema/) palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

sing-box dabar teikia konfigūracijos schemą JSON Schema formatu, todėl suderinamuose redaktoriuose veikia automatinis užbaigimas ir tikrinimas. Su dokumentacija paskelbtą schemą galima pasirinkti naujuoju aukščiausio lygio lauku `$schema`. Naujoji komanda `sing-box schema` sugeneruoja dabartinį vykdomąjį failą ir jo kompiliavimo žymes atitinkančią schemą.

Taip pat patobulinome JSON redaktorių macOS, Android, Windows ir Linux grafinėse programose ir pridėjome schema pagrįstą automatinį užbaigimą.

#### 1.14.0-beta.1

* Patikslinta, kaip tikrinamos taisyklių rinkinių sąlygos, kai ankstesnė elgsena buvo neapibrėžta **1**
* Pridėtas lygiagretaus DNS atsakymų vertinimo palaikymas **2**
* Pataisymai ir patobulinimai

**1**:

Taisyklių rinkinių tikrinimas visada buvo apibūdinamas kaip sujungimas – laikoma, kad rinkinio taisyklių laukai įtraukiami į rinkinį nurodančią taisyklę. Tačiau toks aprašymas aiškus tik tada, kai rinkinyje yra viena `default` taisyklė be `invert`. Dabar laukai sujungiami tik šiuo atveju. Kiekvienas kitas nurodytas rinkinys tikrinamas kaip `other field` ir laikomas atitinkančiu sąlygą, jei ją savarankiškai atitinka bent viena rinkinio taisyklė. Kadangi ankstesnė veiksena ištaisytais atvejais buvo iš esmės neapibrėžta, netikėta ir sunkiai suprantama, šio pakeitimo nelaikome pažeidžiančiu suderinamumą. Išimtis – konfigūracijos, kurios veikė jų autoriams nesuprantant kodėl.

**2**:

Veiksmu [`evaluate`](/configuration/dns/rule_action/#evaluate) dabar kiekvienam atsakymui galima priskirti `tag`. Taip galima vienu metu turėti kelis įvertintus atsakymus ir pasirinkti juos pagal [`match_response`](/configuration/dns/rule/#match_response) taisyklėse nurodytas žymes. Naujasis laukas [`race`](/configuration/dns/rule_action/#race) leidžia lygiagrečiai tikrinti nuo atsakymų priklausančias taisykles. Pritaikoma pirmoji atitikusi taisyklė, o likusios užklausos atšaukiamos. Naujoji parinktis `speculative` leidžia pradėti `evaluate` ir `route` užklausas dar laukiant lygiagrečiai tikrinamų taisyklių rezultatų. Taip delsa sumažėja, tačiau dalies užklausų gali neprireikti.

#### 1.14.0-alpha.50

* Patobulintas suderinamumas su OpenVPN **1**
* Patobulintas suderinamumas su OpenConnect **2**
* Pridėtas Fortinet įrenginio patikros palaikymas **3**
* Pataisymai ir patobulinimai

**1**:

OpenVPN klientas ir serveris dabar suderinami su daugiau veikiančių sistemų, nes palaiko statinio rakto režimą, papildomus senesnius šifrus ir maišos funkcijas bei su OpenVPN suderinamas sertifikato paskirties, rakto naudojimo, išplėstinio rakto naudojimo ir sertifikato profilio patikras. Jie taip pat palaiko daugiau OpenVPN parinkčių tunelio adresavimui, MSS skaičiavimui, apsaugos nuo pakartojimo langams, laikmačiams ir pakartotiniam TLS parametrų derinimui. Naujasis [OpenVPN DNS serveris](/configuration/dns/server/openvpn/) gali naudoti tiek naujas, tiek senąsias OpenVPN serverių siunčiamas DNS parinktis, o sing-box serveris gali siųsti abiejų formatų parinktis.

**2**:

OpenConnect klientas dabar palaiko esamus autentifikavimo seansus, autentifikavimą naudojant OIDC Bearer, papildomus platformos ir AnyConnect mobiliosios tapatybės laukus bei AnyConnect glaudinimą. Taip pat galima konfigūruoti MTU, DPD ir pakartotinio jungimosi laiką, TCP ryšio palaikymą, TLS pasitikėjimo nustatymus ir sertifikatų prisegimą. Naujasis [OpenConnect DNS serveris](/configuration/dns/server/openconnect/) gali naudoti serverio nurodytus padalytojo DNS sprendiklius ir, įjungus atitinkamą parinktį, bendruosius sprendiklius.

**3**:

[OpenConnect kliento](/configuration/endpoint/openconnect/) galinis taškas dabar gali pateikti Fortinet įrenginio patikros rezultatus naudodamas naująją parinktį [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* AnyConnect pridėtas bendrojo prisijungimo (SSO) palaikymas **1**
* [Darbalaukio programai](/clients/desktop/) pridėtas Linux palaikymas **2**
* Pataisymai ir patobulinimai

**1**:

[OpenConnect kliento](/configuration/endpoint/openconnect/) galinis taškas dabar palaiko bendrąjį prisijungimą (SSO) prie Cisco AnyConnect serverių per sing-box grafines programas.

**2**:

[sing-box darbalaukio programą](/clients/desktop/), skirtą Linux (x64 / arm64 / armv7l), dabar galima atsisiųsti iš [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Pridėtas OpenVPN kliento ir serverio palaikymas **1**
* Pridėtas OpenConnect kliento palaikymas **2**
* Pataisymai ir patobulinimai

**1**:

Naujieji [OpenVPN kliento](/configuration/endpoint/openvpn-client/) ir [OpenVPN serverio](/configuration/endpoint/openvpn-server/) galiniai taškai suderinami su standartiniais OpenVPN klientais ir serveriais. Interaktyvus kliento autentifikavimas galimas sing-box grafinėse programose ir [valdymo skydelyje](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Naujasis [OpenConnect kliento](/configuration/endpoint/openconnect/) galinis taškas palaiko Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ir Juniper Network Connect VPN serverius. Interaktyvus autentifikavimas galimas sing-box grafinėse programose ir [valdymo skydelyje](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Pridėtas kelių žymių palaikymas taisyklių rinkiniams **1**
* Pridėtos naujos UDP NAT parinktys **2**
* Pataisymai ir patobulinimai

**1**:

Taisyklių rinkinio lauke [`tag`](/configuration/rule-set/#tag) dabar galima pateikti žymių sąrašą ir vienu metu apibrėžti kelis taisyklių rinkinius, kurių kitos parinktys sutampa. Lauke `path` arba `url` vietaženklis `{tag}` pakeičiamas atitinkama žyme.

**2**:

Naujaisiais [UDP NAT](/configuration/shared/udp-nat/) laukais [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ir [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) galima nustatyti NAT susiejimo bei filtravimo veikseną ir didžiausią UDP NAT seansų skaičių įeinantiems TUN ir TProxy ryšiams bei WireGuard galiniam taškui.

#### 1.14.0-alpha.45

* Patobulinta Windows kliento programa **1**
* Pataisymai ir patobulinimai

**1**:

[Windows programoje](/clients/desktop/) įdiegta naujinimo priemonė, pridėta galimybė dalytis sing-box profiliais ir JSON failais naudojant Windows bendrinimo funkciją ir pataisytas Tailscale SSH terminalas. Grafinėje programoje [Tailscale SSH serveris](/configuration/endpoint/tailscale/#ssh_server) dabar gali pradėti seansus bet kurio vietinio naudotojo vardu. Komandų eilutės klientas ir toliau gali tai daryti tik naudotojo, kurio vardu veikia sing-box, vardu. Be to, pagal numatytuosius nustatymus dabar atmetamos konfigūracijos, kurioms reikia su tinklu nesusijusių teisių. Jas galima leisti įjungus nesaugų režimą.

#### 1.14.0-alpha.44

* Pristatome mūsų [naują Windows kliento programą](/clients/desktop/) **1**
* Pataisymai ir patobulinimai

**1**:

Naujoji [Windows programa](/clients/desktop/) teikia tokias pat galimybes kaip ir kitos standartinės sing-box grafinės programos. Ji skirta Windows 10 ir naujesnėms versijoms (x64 / x86 / arm64). Diegimo programą galima atsisiųsti iš [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Pridėtas tinklo vardų sričių palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Naujoji parinktis [`network_namespaces`](/configuration/network-namespace/) apibrėžia Linux tinklo vardų sritis įeinantiems ir išeinantiems ryšiams. Sritis pagal žymę galima nurodyti naujajame TUN lauke [`netns`](/configuration/inbound/tun/#netns) bei esamuose [klausymosi](/configuration/shared/listen/#netns) ir [ryšio užmezgimo](/configuration/shared/dial/#netns) laukuose `netns`.

Pasirinkus tipą [`unshare`](/configuration/network-namespace/unshare/), tinklo vardų sritis sukuriama paleidžiant programą be root teisių. Be šių teisių veikianti sing-box gali toje srityje sukurti TUN sąsają (įskaitant `auto_route` ir `auto_redirect`). Į sritį galima patekti naudojant `nsenter`.

#### 1.14.0-alpha.42

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.41

* Pridėtas bridge palaikymas Windows sistemoje **1**
* Išeinančiam ryšiui bridge pridėtas `preferred_by` palaikymas **2**
* Pridėtas Hysteria2 realm IP versijos apribojimas **3**
* Pridėtas Hysteria2 realm prievadų susiejimas **4**
* Pataisymai ir patobulinimai

**1**:

Išeinantis ryšys [`bridge`](/configuration/outbound/bridge/) dabar palaikomas Windows sistemoje. Jis veikia per WinDivert ir jam reikia administratoriaus teisių.

**2**:

Išeinantis ryšys [`bridge`](/configuration/outbound/bridge/) dabar veikia su maršrutizavimo taisyklės elementu [`preferred_by`](/configuration/route/rule/#preferred_by). Rekomenduojame taisyklėje `route` naudoti `preferred_by` kaip filtrą. Jis taikomas tik [išankstinio tikrinimo metu](/configuration/shared/pre-match/) ir neįtraukia vietinių adresų, kurių negalima maršrutizuoti.

**3**:

Naujasis įeinančio ir išeinančio ryšio laukas [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) apriboja realm ryšius (STUN, NAT pramušimą ir galutinį QUIC kelią) viena IP versija.

**4**:

Naujasis įeinančio ir išeinančio ryšio laukas [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) palaiko UDP prievado susiejimą vietiniame tinklų sietuve per UPnP arba NAT-PMP, pagerindamas NAT pramušimo patikimumą už tai palaikančių tinklų sietuvų.

#### 1.14.0-alpha.40

* Pridėtas bridge išeinantis ryšys **1**
* Pataisymai ir patobulinimai

**1**:

Naujasis išeinantis ryšys `bridge` yra ryšio `direct` atitikmuo L3 lygmenyje. Jis persiunčia L3 srautą (TCP, UDP ir ICMP) iš TUN ar kitų L3 galinių taškų tiesiogiai per tinklo sąsają, nekonvertuodamas srauto iš L3 į L4. Tam reikia papildomų teisių. Palaikomos Linux, macOS, Android su root teisėmis ir iOS su pašalintais apribojimais („jailbreak“).

Žr. [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Pridėtas L3 persiuntimo palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Išplėtus sing-box 1.13.0 įdiegtą ICMP persiuntimo per tarpinį serverį palaikymą, TCP ir UDP srautą iš įeinančių L3 ryšių (TUN, WireGuard ir Tailscale) dabar galima persiųsti tiesiai į WireGuard ir Tailscale galinius taškus L3 lygmenyje, nekonvertuojant srauto iš L3 į L4.

Žr. [Išankstinis tikrinimas](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Pridėtas Snell protokolo palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Surge mano, kad [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) gali likti nepastebimas, kol jo kodas uždaras, o pats protokolas mažai paplitęs. Tačiau 2026 metais tai jau neįmanoma. Snell tebeturi pranašumų prieš kitus atsitiktinį srautą generuojančius protokolus, pavyzdžiui, palaiko multipleksavimą išlaikydamas visą TCP semantiką ir pasižymi srauto charakteristikų įvairove. Todėl, užuot išradinėję dviratį iš naujo, [įgyvendinome jį Go kalba](https://github.com/SagerNet/sing-snell). Palaikomos visos funkcijos, išskyrus v5 QUIC tarpinį serverį. Veiksena kuo artimesnė oficialiai realizacijai, o našumas bent toks pat.

Žr. [Įeinantis Snell ryšys](/configuration/inbound/snell/) ir [Išeinantis Snell ryšys](/configuration/outbound/snell/).

#### 1.13.14

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.33

* Pridėtas iOS „jailbreak“ leidimas **1**
* Pataisymai ir patobulinimai

**1**:

Iš [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) galima atsisiųsti naują [sing-box „Apple“ platformoms](/clients/apple/) iOS programos versiją įrenginiams su pašalintais apribojimais („jailbreak“). Ji platinama kaip `.deb` paketas, skirtas iOS 15.0+ su „rootless“ tipo „jailbreak“. Be „App Store“ ir „TestFlight“ versijų galimybių, ji gali įrenginyje paleisti [Tailscale SSH serverį](/configuration/endpoint/tailscale/#ssh_server) ir palaiko [procesų tikrinimą](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` ir kt.) maršrutizavimo bei DNS taisyklėse.

#### 1.14.0-alpha.32

* Pridėtas Dashboard palaikymas API paslaugai **1**
* Pridėta USB/IP paslauga **2**
* Pataisymai ir patobulinimai

**1**:

[sing-box API paslauga](/configuration/service/api/) dabar gali atsisiųsti, atnaujinti ir pateikti [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) tiesiogiai per savo klausyklą, sukonfigūruotą naująja parinktimi [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Naujosios [USB/IP serverio](/configuration/service/usbip-server/) ir [USB/IP kliento](/configuration/service/usbip-client/) paslaugos eksportuoja ir importuoja USB įrenginius per [USB/IP](https://usbip.sourceforge.net/) protokolą. Jų pagrindas – [sing-usbip](https://github.com/SagerNet/sing-usbip), palaikantis įrenginių prijungimą veikimo metu ir suderinamas su standartiniu USB/IP. Konfigūracijoje pasirinktus vietinius įrenginius (`provider: default`) galima eksportuoti per komandų eilutę Linux, Windows ir macOS sistemose. Tam reikia papildomų teisių (macOS taip pat reikia su CGO sukompiliuotos versijos ir išjungtos „System Integrity Protection“ funkcijos). Pasirinkus `provider: dynamic`, įrenginius veikimo metu per API paslaugą pateikia macOS ir Android grafinės programos arba [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.31

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.30

* Pristatoma sing-box API paslauga **1**
* „Apple“ platformose ir Android pristatomas nuotolinis valdymas **2**
* Pristatomas sing-box Dashboard **3**
* Pataisymai ir patobulinimai

**1**:

Naujoji [sing-box API paslauga](/configuration/service/api/) yra gRPC serveris, skirtas veikiančiam sing-box egzemplioriui stebėti ir valdyti. Ji teikia tą pačią sąsają, kurią vietoje naudoja grafinės programos. Galima stebėti paslaugos būseną, peržiūrėti žurnalus, valdyti išeinančių ryšių grupes (pasirinkti ryšį ir tikrinti URL) bei Clash režimą, sekti ryšius, tikrinti tinklo kokybę ir STUN, atlikti Tailscale operacijas.

**2**:

„Apple“ platformų ir Android grafinėmis programomis dabar galima valdyti nuotolinius sing-box egzempliorius, kuriuose veikia API paslauga. Nuotolinių serverių URL ir slaptieji raktai tvarkomi nustatymuose. Tuomet suvestinės, žurnalų, ryšių, grupių ir įrankių puslapiuose galima perjungti vietinę paslaugą ir nuotolinius egzempliorius.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) – naujas API paslaugos žiniatinklio klientas, teikiantis beveik tas pačias galimybes kaip ir grafinės programos. Viešasis egzempliorius pasiekiamas adresu <http://sing-box-dashboard.sagernet.org> (trumpasis adresas dash.sing-box.app).

#### 1.14.0-alpha.29

* Pataisymai ir patobulinimai

#### 1.13.13

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.27

* Pridėtas Tailscale SSH serveris **1**
* Pataisymai ir patobulinimai

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) galiniams taškams pridėtas laukas [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), kuris paleidžia Tailscale SSH serverį tailnet tinklo 22 prievade. Prieigą valdo Tailscale administravimo konsolėje nustatytas SSH prieigos valdymo sąrašas (ACL), susiejantis kiekvieną ryšį su vietiniu naudotoju. Veiksena priklauso nuo platformos, iOS ir tvOS dar nepalaikomos. Galima nurodyti `true` (atitinka `{ "enabled": true }`) arba objektą, kuriame papildomai nustatomi [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) ir [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Pridėtas gecko maskavimas Hysteria2 **1**
* Pataisymai ir patobulinimai

**1**:

Pridėtas `gecko` kaip naujas QUIC srauto maskavimo tipas [Hysteria2 įeinančiam](/configuration/inbound/hysteria2/#obfstype) ir [išeinančiam](/configuration/outbound/hysteria2/#obfstype) ryšiui šalia esamo `salamander`. Gecko palaiko konfigūruojamus laukus [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (numatytoji reikšmė – 512) ir [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (numatytoji reikšmė – 1200).

#### 1.14.0-alpha.25

* Tailscale galinio taško ryšio užmezgimo laukai nebelaikomi pasenusiais, pašalinta `control_http_client` **1**
* Pataisymai ir patobulinimai

**1**:

Pašalintas `1.14.0-alpha.13` versijoje pridėtas [Tailscale](/configuration/endpoint/tailscale/) galinių taškų laukas `control_http_client`. [Ryšio užmezgimo laukai](/configuration/endpoint/tailscale/#dial-laukai-dial-fields) nebelaikomi pasenusiais.

#### 1.13.12

* naiveproxy atnaujinta iki versijos v148.0.7778.96-1
* Pataisymai ir patobulinimai

#### 1.14.0-alpha.22

* Pridėta Hysteria Realm paslauga ir Hysteria2 NAT apėjimo palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Naujoji [Hysteria Realm paslauga](/configuration/service/hysteria-realm/) padeda Hysteria2 klientams ir serveriams užmegzti ryšį per NAT. Už NAT esantys Hysteria2 serveriai registruojasi šioje paslaugoje naudodami naująjį įeinančio ryšio lauką [`realm`](/configuration/inbound/hysteria2/#realm), o klientai per ją jungiasi prie serverių naudodami naująjį išeinančio ryšio lauką [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Galima tinkinti TUN DNS režimą, o sąsajos DNS užklausos pagal numatytuosius nustatymus perimamos **1**
* Pridėtas mDNS serveris **2**
* Pridėtas DNS taisyklės elementas `preferred_by` **3**
* Vietinis DNS serveris dabar gali nustatyti kompiuterių adresus pagal vardus naudodamas kaimyninių įrenginių duomenis **4**
* NaiveProxy atnaujinta iki versijos 148.0.7778.96-1
* Pridėta daugiau TLS klastojimo metodų ir maršrutizavimo taisyklės veiksmo palaikymas **5**
* Pataisymai ir patobulinimai

**1**:

Įeinančiam TUN ryšiui pridėti laukai [`dns_mode`](/configuration/inbound/tun/#dns_mode) ir [`dns_address`](/configuration/inbound/tun/#dns_address). Numatytasis režimas `hijack` dabar konfigūruoja sąsajos DNS platformos priemonėmis (per `systemd-resolved` Linux sistemoje, atskirai kiekvienai sąsajai Windows sistemoje ir „Apple“ platformose). Jis taip pat įjungia DNS užklausų perėmimą platformos lygmeniu (Linux sistemoje naudojama `iproute2` taisyklė, įjungus `auto_redirect` – nftables DNAT, o Windows sistemoje įjungus `strict_route` – WFP filtrai).

**2**:

Naujasis [mDNS serveris](/configuration/dns/server/mdns/) siunčia užklausas vietiniame tinkle daugiaadresiu būdu. Numatytasis [vietinis DNS serveris](/configuration/dns/server/local/) taip pat apdoroja `*.local.` ir vietinės jungties IPv4 bei IPv6 adresų atvirkštinių zonų užklausas.

**3**:

Naujasis DNS taisyklės elementas [`preferred_by`](/configuration/dns/rule/#preferred_by) atitinka domenus, kuriems išvardyti DNS serveriai teikia pirmenybę. Palaikomi serverių tipai `hosts`, `local`, `mdns`, `tailscale` ir `resolved`. Atnaujintuose [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) ir [Resolved](/configuration/dns/server/resolved/) pavyzdžiuose šis taisyklės elementas pakeitė ankstesnį derinį `evaluate` + `ip_accept_any` + `respond`.

**4**:

Vietiniam DNS serveriui pridėta parinktis [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Jei vienos žymos kompiuterio vardas turi vieną iš nurodytų priesagų (kiekviena prasideda `.`), į A ir AAAA užklausas atsako [kaimyninių įrenginių sprendiklis](/configuration/shared/neighbor/), o ne aukštesnio lygio serveris. Parinkties pavyzdys – `[".", ".lan"]`.

**5**:

Pridėti [klastojimo būdai](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` ir `wrong-timestamp`. Maršrutizavimo taisyklių veiksmams pridėti laukai [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) ir [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method), leidžiantys taikyti TLS klastojimą pagal atskiras taisykles nenurodant išeinančio TLS ryšio nustatymų.

#### 1.14.0-alpha.20

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.19

* Išsaugomi komentarai formatuojant
* Išeinančiam SSH ryšiui pridėtos šifro, MAC ir raktų mainų algoritmų parinktys **1**
* Pridėtos DNS užklausų skirtojo laiko parinktys **2**
* Pataisymai ir patobulinimai

**1**:

Žr. [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Pridėta parinktis [`dns.timeout`](/configuration/dns/#timeout). Jos reikšmę kiekvienai užklausai galima pakeisti naudojant [DNS taisyklės veiksmą](/configuration/dns/rule_action/#timeout) arba [maršrutizavimo taisyklės veiksmą `resolve`](/configuration/route/rule_action/#timeout). Prie [`domain_resolver`](/configuration/shared/dial/#domain_resolver) taip pat pridėtas laukas `timeout`.

#### 1.14.0-alpha.18

* Pridėtas Windows TLS variklis **1**
* Pataisymai ir patobulinimai

**1**:

Nustačius išeinančio TLS ryšio lauko [`engine`](/configuration/shared/tls/#engine) reikšmę `windows`, TLS ryšį per SSPI užmezga Schannel. Ši funkcija prieinama nuo Windows komponavimo versijos 17763 (Windows 10 1809 versija, Windows Server 2019 arba naujesnės versijos). TLS 1.3 ryšį galima užmegzti tik Windows 11, Windows Server 2022 ir naujesnėse sistemose.

#### 1.13.11

* Ištaisyta procesų paieškos klaida, atsiradusi 1.13.9 versijoje
* Pataisymai ir patobulinimai

#### 1.14.0-alpha.16

* Pridėtas ACME profilių palaikymas IP adresų sertifikatams **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [ACME sertifikatų teikėjas](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Ištaisyta procesų paieškos klaida, atsiradusi 1.13.9 versijoje

#### 1.14.0-alpha.15

* Pridėtas paieškos domenų palaikymas Tailscale DNS **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Tailscale DNS serveris](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.13

* Suvienodintas HTTP klientas **1**
* Pridėti „Apple“ HTTP ir TLS varikliai **2**
* Suvienodinti HTTP/2 ir QUIC parametrai **3**
* Pridėtas TLS klastojimas **4**
* Pataisymai ir patobulinimai

**1**:

Naujoji aukščiausio lygio parinktis [`http_clients`](/configuration/shared/http-client/) apibrėžia daugkartinio naudojimo HTTP klientus (variklį, versiją, ryšio užmezgimo priemonę, TLS, HTTP/2 ir QUIC parametrus). Išeinančias HTTP užklausas siunčiantys komponentai – nuotoliniai taisyklių rinkiniai, ACME ir Cloudflare Origin CA sertifikatų teikėjai, DERP `verify_client_url` ir Tailscale `control_http_client` – dabar priima tiesiogiai nurodytą HTTP kliento objektą arba `http_clients` įrašo žymę. Jie pakeičia anksčiau kiekviename komponente atskirai nurodytus ryšio užmezgimo ir TLS laukus.

Parinktis [`route.default_http_client`](/configuration/route/#default_http_client) nustato numatytąjį nuotolinių taisyklių rinkinių HTTP klientą. Jei ji tuščia, naudojamas pirmas `http_clients` įrašas. Ankstesnis atsarginis būdas (naudoti numatytąjį išeinantį ryšį, kai `http_clients` visiškai tuščias) laikomas pasenusiu ir bus pašalintas iš sing-box 1.16.0 kartu su senąja nuotolinio taisyklių rinkinio parinktimi `download_detour` bei senaisiais Tailscale galinių taškų ryšio užmezgimo laukais.

**2**:

„Apple“ platformose naująjį variklį `apple` galima nepriklausomai pasirinkti dviejose vietose.

* [HTTP kliento laukas `engine`](/configuration/shared/http-client/#engine) nukreipia HTTP užklausas per `NSURLSession`.
* Išeinančio TLS ryšio laukas [`engine`](/configuration/shared/tls/#engine) leidžia tiesioginius kliento TCP TLS ryšius užmegzti per `Network.framework`.

Abiejų variklių platformos apribojimai nurodyti atitinkamų laukų dokumentacijoje.

**3**:

QUIC pagrįstiems išeinantiems ryšiams ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ir HTTP klientams, naudojantiems HTTP/2 arba HTTP/3, dabar taikomi bendri [HTTP/2](/configuration/shared/http2/) ir [QUIC](/configuration/shared/quic/) parametrai (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`).

Hysteria v1 derinimo laukai `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ir `disable_mtu_discovery` laikomi pasenusiais ir bus pašalinti iš sing-box 1.16.0.

**4**:

Pridėti išeinančio TLS ryšio laukai [`spoof`](/configuration/shared/tls/#spoof) ir [`spoof_method`](/configuration/shared/tls/#spoof_method). Įjungus šią funkciją, prieš užmezgant tikrąjį ryšį siunčiamas suklastotas ClientHello su leidžiamu SNI, siekiant suklaidinti pagal SNI filtruojančius tarpinius įrenginius. Linux ir macOS sistemose reikia `CAP_NET_RAW` ir `CAP_NET_ADMIN` arba root teisių, o Windows sistemoje – administratoriaus teisių (ARM64 nepalaikoma). Serverio vardai, pateikti kaip IP adresai, atmetami.

#### 1.14.0-alpha.12

* Ištaisyta klaida, dėl kurios fake-ip DNS serveris negrąžindavo SUCCESS, kai nesukonfigūruotas adreso tipas
* Pataisymai ir patobulinimai

#### 1.13.8

* naiveproxy atnaujinta iki versijos v147.0.7727.49-1
* Ištaisyta klaida, dėl kurios fake-ip DNS serveris negrąžindavo SUCCESS, kai nesukonfigūruotas adreso tipas
* Pataisymai ir patobulinimai

#### 1.14.0-alpha.11

* Pridėta optimistinė DNS talpykla **1**
* NaiveProxy atnaujinta iki versijos 147.0.7727.49
* Pataisymai ir patobulinimai

**1**:

Optimistinė DNS talpykla iškart grąžina nebegaliojantį atsakymą ir atnaujina jį fone. Taip sutrumpėja ilgiausiai trunkančių pakartotinių užklausų delsa. Šią funkciją įjungia DNS parinktis [`optimistic`](/configuration/dns/#optimistic). Naujoji talpyklos failo parinktis [`store_dns`](/configuration/experimental/cache-file/#store_dns) leidžia išsaugoti talpyklą tarp paleidimų. DNS taisyklių veiksmuose ir maršrutizavimo taisyklės veiksme `resolve` kiekvienai užklausai galima nustatyti lauką [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache).

DNS parinktis `independent_cache` ir talpyklos failo parinktis `store_rdrc` (ją pakeitė `store_dns`) laikomos pasenusiomis. Abi bus pašalintos iš sing-box 1.16.0. Žr. [Perkėlimas](/migration/#nepriklausomo-dns-podėlio-perkėlimas-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Pridėtas DNS taisyklės veiksmas `evaluate` ir atsakymo tikrinimo laukai **1**
* `ip_version` ir `query_type` dabar taikomi ir vidinėms DNS užklausoms **2**
* Maršrutizavimo taisyklėse, DNS taisyklėse ir taisyklėse be veiksmo pridėtas elementas `package_name_regex` **3**
* Pridėtas įeinantis ryšys cloudflared **4**
* Pataisymai ir patobulinimai

**1**:

Atsakymo tikrinimo laukai ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ir [`response_extra`](/configuration/dns/rule/#response_extra)) naudojami įvertintam DNS atsakymui tikrinti. Juos įjungia naujasis laukas [`match_response`](/configuration/dns/rule/#match_response), o duomenis pateikia ankstesnis DNS taisyklės veiksmas [`evaluate`](/configuration/dns/rule_action/#evaluate). Veiksmu [`respond`](/configuration/dns/rule_action/#respond) įvertintą atsakymą taip pat galima grąžinti tiesiogiai.

Pasenusiais laikomi ankstesni adresų filtravimo laukai DNS taisyklėse (`ip_cidr` ir `ip_is_private` be `match_response`), DNS taisyklės veiksmo parinktis `strategy` ir DNS taisyklės elementas `rule_set_ip_cidr_accept_empty`. Visi trys bus pašalinti iš sing-box 1.16.0. Žr. [Perkėlimas](/migration/#adresų-filtrų-laukų-perkėlimas-į-atsakymų-atitikimą-migrate-address-filter-fields-to-response-matching).

**2**:

DNS taisyklių laukai `ip_version` ir `query_type` bei nurodytų taisyklių rinkinių laukas `query_type` dabar taikomi kiekvieną kartą tikrinant DNS taisykles, įskaitant vidines domenų vardų užklausas, neskirtas konkrečiam DNS serveriui (pvz., maršrutizavimo taisyklės veiksmą `resolve` be nustatyto `server`). Šių laukų nebegalima derinti su jokiais **1** punkte pasenusiais paskelbtais DNS laukais toje pačioje DNS konfigūracijoje. Tokia konfigūracija atmetama paleidžiant programą. Žr. [Perkėlimas](/migration/#ip_version-ir-query_type-veikimo-pakeitimai-dns-taisyklėse-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Žr. [Maršrutizavimo taisyklė](/configuration/route/rule/#package_name_regex), [DNS taisyklė](/configuration/dns/rule/#package_name_regex) ir [Taisyklė be veiksmo](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Žr. [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Pataisymai ir patobulinimai

#### 1.13.6

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.8

* Hysteria2 pridėtas BBR profilis ir atsitiktiniai prievadų keitimo intervalai **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Įeinantis Hysteria2 ryšys](/configuration/inbound/hysteria2/#bbr_profile) ir [Išeinantis Hysteria2 ryšys](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.7

* Pataisymai ir patobulinimai

#### 1.13.4

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.4

* ACME palaikymas pertvarkytas į sertifikatų teikėjų sistemą **1**
* Pridėtas Cloudflare Origin CA sertifikatų teikėjas **2**
* Pridėtas Tailscale sertifikatų teikėjas **3**
* Pataisymai ir patobulinimai

**1**:

Žr. [Sertifikatų teikėjas](/configuration/shared/certificate-provider/) ir [Perkėlimas](/migration/#įterptojo-acme-perkėlimas-į-sertifikatų-teikėją-migrate-inline-acme-to-certificate-provider).

**2**:

Žr. [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Žr. [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Į leidimą įtraukti OpenWrt ir Alpine APK paketai **1**
* Pritaikyta ir macOS 10.13 High Sierra **2**
* OCM paslaugoje pridėtas WebSocket palaikymas „Responses API“ sąsajai **3**
* Pataisymai ir patobulinimai

**1**:

Alpine APK failų pavadinimuose naudojamas `linux`, kad juos būtų galima atskirti nuo OpenWrt APK failų su priešdėliu `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Senesnėms macOS versijoms skirti vykdomieji failai (su priesaga `-legacy-macos-10.13`) dabar palaiko macOS 10.13 High Sierra. Jie kompiliuojami naudojant Go 1.25 su [SagerNet/go](https://github.com/SagerNet/go) pataisomis.

**3**:

Žr. [OCM](/configuration/service/ocm).

#### 1.12.24

* Pataisymai ir patobulinimai

#### 1.14.0-alpha.2

* Į leidimą įtraukti OpenWrt ir Alpine APK paketai **1**
* Pritaikyta ir macOS 10.13 High Sierra **2**
* OCM paslaugoje pridėtas WebSocket palaikymas „Responses API“ sąsajai **3**
* Pataisymai ir patobulinimai

**1**:

Alpine APK failų pavadinimuose naudojamas `linux`, kad juos būtų galima atskirti nuo OpenWrt APK failų su priešdėliu `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Senesnėms macOS versijoms skirti vykdomieji failai (su priesaga `-legacy-macos-10.13`) dabar palaiko macOS 10.13 High Sierra. Jie kompiliuojami naudojant Go 1.25 su [SagerNet/go](https://github.com/SagerNet/go) pataisomis.

**3**:

Žr. [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Pridėti taisyklių elementai `source_mac_address` ir `source_hostname` **1**
* Pridėtos TUN parinktys `include_mac_address` ir `exclude_mac_address` **2**
* NaiveProxy atnaujinta iki versijos 145.0.7632.159 **3**
* Pataisymai ir patobulinimai

**1**:

Pridėti taisyklių elementai vietinio tinklo įrenginiams atpažinti pagal MAC adresą ir kompiuterio vardą, naudojant kaimyninių įrenginių paiešką. Palaikoma Linux ir macOS sistemose bei Android ir macOS grafinėse programose.

Žr. [Maršrutizavimo taisyklė](/configuration/route/rule/#source_mac_address), [DNS taisyklė](/configuration/dns/rule/#source_mac_address) ir [Kaimyninių įrenginių paieška](/configuration/shared/neighbor/).

**2**:

Pagal MAC adresą galima apriboti įrenginių, kurių srautas nukreipiamas per TUN, sąrašą arba konkrečius įrenginius iš jo pašalinti. Palaikoma tik Linux sistemoje įjungus `auto_route` ir `auto_redirect`.

Žr. [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Tai projekto „Project S“ prižiūrimas Chromium kodo bazės atnaujinimas. Jis nėra oficialus NaiveProxy naujinys.

#### 1.13.2

* Pataisymai ir patobulinimai

#### 1.13.1

* Pataisymai ir patobulinimai

#### 1.12.14

* Pataisos perkeltos į ankstesnę versiją

#### 1.13.0

Svarbiausi pakeitimai nuo 1.12 versijos

* Pridėtas išeinantis NaiveProxy ryšys **1**
* Pridėtas išankstinio tikrinimo palaikymas naudojant `auto_redirect` **2**
* Patobulinta parinktis `auto_redirect` **3**
* Pridėta galimybė pasirinkti „Chrome Root Store“ sertifikatų saugyklą **4**
* Pridėtos naujos ACME DNS-01 patikros teikėjų parinktys **5**
* Pridėtas „Wi-Fi“ būsenos stebėjimas Linux ir Windows sistemose **6**
* Pridėtos TLS parinktys kreivių pirmenybei, viešojo rakto SHA256 maišos prisegimui, mTLS ir ECH laukui `query_server_name` nustatyti **7**
* Pridėtas kTLS palaikymas **8**
* Pridėta galimybė per tarpinį serverį persiųsti ICMP aido (ping) užklausas **9**
* Pridėti taisyklių elementai `interface_address`, `network_interface_address` ir `default_interface_address` **10**
* Pridėtas maršrutizavimo taisyklės elementas `preferred_by` **11**
* Patobulintas `local` DNS serveris **12**
* Prie klausymosi ir ryšio užmezgimo laukų pridėtos parinktys `disable_tcp_keep_alive`, `tcp_keep_alive` ir `tcp_keep_alive_interval` **13**
* Prie ryšio užmezgimo laukų pridėta parinktis `bind_address_no_port` **14**
* Tailscale galiniam taškui pridėtos sistemos sąsajos, perdavimo serverio ir žymių skelbimo parinktys **15**
* Pridėta „Claude Code Multiplexer“ paslauga **16**
* Pridėta „OpenAI Codex Multiplexer“ paslauga **17**
* Pertvarkyta „Apple“ platformų ir Android programų grafinė sąsaja
* „Apple“ platformose ir Android pridėta galimybė dalytis konfigūracijomis per [QRS](https://github.com/qifi-dev/qrs)
* Android sistemoje pridėta galimybė apsisaugoti nuo VPN aptikimo naudojant Xposed
* Nutrauktas go1.23 palaikymas **18**
* Nutrauktas Android 5.0 palaikymas **19**
* uTLS atnaujinta iki versijos v1.8.2 **20**
* quic-go atnaujinta iki versijos v0.59.0
* gVisor atnaujinta iki versijos v20250811
* Tailscale atnaujinta iki versijos v1.92.4

**1**:

Išeinantis NaiveProxy ryšys dabar palaiko QUIC, ECH, UDP perdavimą per TCP ir konfigūruojamą QUIC perkrovos valdymą.

Prieinama tik „Apple“ platformose, Android, Windows ir kai kurių architektūrų Linux sistemose. Kiekviename Windows leidime yra `libcronet.dll`. Įsitikinkite, kad šis failas yra tame pačiame kataloge kaip `sing-box.exe` arba viename iš `PATH` nurodytų katalogų.

Žr. [Išeinantis NaiveProxy ryšys](/configuration/outbound/naive/).

**2**:

Naudojant `auto_redirect` dabar galima pagal maršrutizavimo taisykles nukreipti ryšius apeinant sing-box.

Šiai funkcijai pridėtas naujas taisyklės veiksmas `bypass`. Jei taisyklė atitinka išankstinio tikrinimo metu, ryšys užmezgamas tiesiogiai, apeinant sing-box.

Šiai funkcijai reikia Linux sistemos su įjungta parinktimi `auto_redirect`.

Žr. [Išankstinis tikrinimas](/configuration/shared/pre-match/) ir [Taisyklės veiksmas](/configuration/route/rule_action/#bypass).

**3**:

Siekiant išspręsti suderinamumo problemas, `auto_redirect` dabar pagal numatytuosius nustatymus atmeta MPTCP ryšius. Naująja parinktimi `exclude_mptcp` galima nustatyti, kad šie ryšiai apeitų sing-box.

Pridėta atsarginė iproute2 taisyklė, tikrinama po numatytųjų sistemos taisyklių (32766 – main, 32767 – default). Jei sistemos lentelėse maršruto nerandama, srautas nukreipiamas į sing-box lentelę. Taisyklės indeksą galima pakeisti parinktimi `auto_redirect_iproute2_fallback_rule_index` (numatytoji reikšmė – 32768).

Žr. [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Greta `mozilla` pridėta nauja sertifikatų saugykla `chrome`. Abiejose saugyklose atmetami Kinijoje veikiančių sertifikavimo įstaigų sertifikatai.

Žr. [Sertifikatas](/configuration/certificate/#store).

**5**:

Žr. [DNS-01 patikra](/configuration/shared/dns01_challenge/).

**6**:

Linux ir Windows sistemose sing-box dabar gali stebėti „Wi-Fi“ būseną ir taikyti maršrutizavimo taisykles pagal `wifi_ssid` ir `wifi_bssid`.

Žr. [„Wi-Fi“ būsena](/configuration/shared/wifi-state/).

**7**:

Žr. [TLS](/configuration/shared/tls/).

**8**:

Įeinančiam TLS ryšiui pridėtos parinktys `kernel_tx` ir `kernel_rx`. Linux 5.1 ir naujesnėse versijose naudojant TLS 1.3 jos leidžia per `splice(2)` perduoti TLS apdorojimą branduoliui.

Žr. [TLS](/configuration/shared/tls/).

**9**:

sing-box dabar gali per tarpinį serverį persiųsti ICMP aido (ping) užklausas. Maršrutizavimo taisyklėse galima rinktis naują tinklo tipą `icmp`. Palaikomas persiuntimas iš įeinančių TUN, WireGuard ir Tailscale ryšių į išeinančius Direct, WireGuard ir Tailscale ryšius. Veiksmas `reject` taip pat gali atsakyti į ICMP aido užklausas.

**10**:

Maršrutizavimo ir DNS taisyklėse bei taisyklių rinkiniuose pridėti nauji elementai, leidžiantys tikrinti sąsajų IP adresus.

**11**:

Tikrinami išeinančių ryšių pageidaujami maršrutai. Tailscale atveju tai MagicDNS domenai ir partneriams leidžiami IP adresai, WireGuard atveju – partneriams leidžiami IP adresai.

**12**:

DNS serveris `local` dabar naudoja platformos vardų nustatymo priemones – `getaddrinfo`/libresolv „Apple“ platformose ir systemd-resolved DBus sąsają Linux sistemoje. Šią funkciją galima išjungti naująja parinktimi `prefer_go`.

Žr. [Vietinis DNS](/configuration/dns/server/local/).

**13**:

Numatytasis laikas iki pirmosios TCP ryšio palaikymo patikros sutrumpintas nuo 10 iki 5 minučių.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Kai aiškiai nurodomas šaltinio adresas, dabar palaikoma Linux lizdo parinktis `IP_BIND_ADDRESS_NO_PORT`.

Taip tą patį šaltinio prievadą galima naudoti keliems ryšiams, todėl tarpinis serveris gali aptarnauti daugiau ryšių vienu metu.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#bind_address_no_port).

**15**:

Tailscale galinis taškas dabar gali sukurti sistemos TUN sąsają ir tiesiogiai apdoroti srautą. Įeinantiems ryšiams per perdavimo serverį pridėtos parinktys `relay_server_port` ir `relay_server_static_endpoints`. ACL žymėms skelbti pridėta parinktis `advertise_tags`.

Žr. [Tailscale galinis taškas](/configuration/endpoint/tailscale/).

**16**:

CCM („Claude Code Multiplexer“) paslauga leidžia nuotoliniu būdu naudotis vietine „Claude Code“ prenumerata naudojant savo prieigos raktus. Nuotoliniuose klientuose nebereikia OAuth autentifikavimo.

Žr. [CCM](/configuration/service/ccm).

**17**:

Žr. [OCM](/configuration/service/ocm).

**18**:

Dėl priežiūros sunkumų sing-box 1.13.0 kompiliuoti reikia bent Go 1.24.

**19**:

Dėl priežiūros sunkumų sing-box 1.13.0 bus paskutinė versija, palaikanti Android 5.0, ir tik atskirame senesnėms sistemoms skirtame leidime (su priesaga `-legacy-android-5`).

Atskiriems vykdomiesiems failams dabar reikia bent Android 6.0, nes Termux reikia Android 7.0 arba naujesnės versijos.

**20**:

Šiuo naujiniu pridėtas trūkstamas Chrome 120 ir naujesnių versijų atspaudų užpildo plėtinys.

Dokumentacija taip pat papildyta įspėjimu apie uTLS trūkumus, leidžiančius atpažinti srautą pagal atspaudą. Dėl esminių architektūros apribojimų nerekomenduojame naudoti uTLS cenzūrai apeiti. Apsaugai nuo atpažinimo pagal TLS atspaudą naudokite NaiveProxy.

#### 1.12.23

* Pataisymai ir patobulinimai

#### 1.13.0-rc.5

* Išeinančiam NaiveProxy ryšiui pridėtas `mipsle`, `mips64le`, `riscv64` ir `loong64` palaikymas

#### 1.12.22

* Pataisymai ir patobulinimai

#### 1.13.0-rc.3

* Pataisymai ir patobulinimai

#### 1.12.21

* Pataisymai ir patobulinimai

#### 1.13.0-rc.2

* Pataisymai ir patobulinimai

#### 1.12.20

* Pataisymai ir patobulinimai

#### 1.13.0-rc.1

* Pataisymai ir patobulinimai

#### 1.12.19

* Pataisymai ir patobulinimai

#### 1.13.0-beta.8

* Pridėta atsarginė `auto_redirect` maršrutizavimo taisyklė **1**
* Pataisymai ir patobulinimai

**1**:

Pridėta atsarginė iproute2 taisyklė, tikrinama po numatytųjų sistemos taisyklių (32766 – main, 32767 – default). Jei sistemos lentelėse maršruto nerandama, srautas nukreipiamas į sing-box lentelę.

Taisyklės indeksą galima pakeisti parinktimi `auto_redirect_iproute2_fallback_rule_index` (numatytoji reikšmė – 32768).

#### 1.12.18

* Pridėta atsarginė `auto_redirect` maršrutizavimo taisyklė **1**
* Pataisymai ir patobulinimai

**1**:

Pridėta atsarginė iproute2 taisyklė, tikrinama po numatytųjų sistemos taisyklių (32766 – main, 32767 – default). Jei sistemos lentelėse maršruto nerandama, srautas nukreipiamas į sing-box lentelę.

Taisyklės indeksą galima pakeisti parinktimi `auto_redirect_iproute2_fallback_rule_index` (numatytoji reikšmė – 32768).

#### 1.13.0-beta.6

* uTLS atnaujinta iki versijos v1.8.2 **1**
* Pataisymai ir patobulinimai

**1**:

Šiuo naujiniu pridėtas trūkstamas Chrome 120 ir naujesnių versijų atspaudų užpildo plėtinys.

Dokumentacija taip pat papildyta įspėjimu apie uTLS trūkumus, leidžiančius atpažinti srautą pagal atspaudą. Dėl esminių architektūros apribojimų nerekomenduojame naudoti uTLS cenzūrai apeiti. Apsaugai nuo atpažinimo pagal TLS atspaudą naudokite NaiveProxy.

#### 1.12.17

* uTLS atnaujinta iki versijos v1.8.2 **1**
* Pataisymai ir patobulinimai

**1**:

Šiuo naujiniu pridėtas trūkstamas Chrome 120 ir naujesnių versijų atspaudų užpildo plėtinys.

Dokumentacija taip pat papildyta įspėjimu apie uTLS trūkumus, leidžiančius atpažinti srautą pagal atspaudą. Dėl esminių architektūros apribojimų nerekomenduojame naudoti uTLS cenzūrai apeiti. Apsaugai nuo atpažinimo pagal TLS atspaudą naudokite NaiveProxy.

#### 1.13.0-beta.5

* Pataisymai ir patobulinimai

#### 1.12.16

* Pataisymai ir patobulinimai

#### 1.13.0-beta.4

* „Apple“ platformose ir Android pridėta galimybė dalytis konfigūracijomis per [QRS](https://github.com/qifi-dev/qrs)
* Android sistemoje pridėta galimybė apsisaugoti nuo VPN aptikimo naudojant Xposed
* quic-go atnaujinta iki versijos v0.59.0
* Pataisymai ir patobulinimai

#### 1.13.0-beta.2

* Prie ryšio užmezgimo laukų pridėta parinktis `bind_address_no_port` **1**
* Pataisymai ir patobulinimai

**1**:

Kai aiškiai nurodomas šaltinio adresas, dabar palaikoma Linux lizdo parinktis `IP_BIND_ADDRESS_NO_PORT`.

Taip tą patį šaltinio prievadą galima naudoti keliems ryšiams, todėl tarpinis serveris gali aptarnauti daugiau ryšių vienu metu.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Tailscale galiniam taškui pridėtas sistemos sąsajos palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Tailscale galinis taškas dabar gali sukurti sistemos TUN sąsają ir tiesiogiai apdoroti srautą.

Žr. [Tailscale galinis taškas](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.36

* Grįžome prie quic-go v0.57.1
* Pataisymai ir patobulinimai

#### 1.13.0-alpha.35

* Pridėtas išankstinio tikrinimo palaikymas naudojant `auto_redirect` **1**
* Pataisymai ir patobulinimai

**1**:

Naudojant `auto_redirect` dabar galima pagal maršrutizavimo taisykles nukreipti ryšius apeinant sing-box.

Šiai funkcijai pridėtas naujas taisyklės veiksmas `bypass`. Jei taisyklė atitinka išankstinio tikrinimo metu, ryšys užmezgamas tiesiogiai, apeinant sing-box.

Šiai funkcijai reikia Linux sistemos su įjungta parinktimi `auto_redirect`.

Žr. [Išankstinis tikrinimas](/configuration/shared/pre-match/) ir [Taisyklės veiksmas](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Pridėta galimybė pasirinkti „Chrome Root Store“ sertifikatų saugyklą **1**
* Pridėtos naujos ACME DNS-01 patikros teikėjų parinktys **2**
* Pridėtas „Wi-Fi“ būsenos stebėjimas Linux ir Windows sistemose **3**
* naiveproxy atnaujinta iki versijos 143.0.7499.109
* quic-go atnaujinta iki versijos v0.58.0
* tailscale atnaujinta iki versijos v1.92.4
* Nutrauktas go1.23 palaikymas **4**
* Nutrauktas Android 5.0 palaikymas **5**

**1**:

Greta `mozilla` pridėta nauja sertifikatų saugykla `chrome`. Abiejose saugyklose atmetami Kinijoje veikiančių sertifikavimo įstaigų sertifikatai.

Žr. [Sertifikatas](/configuration/certificate/#store).

**2**:

Žr. [DNS-01 patikra](/configuration/shared/dns01_challenge/).

**3**:

Linux ir Windows sistemose sing-box dabar gali stebėti „Wi-Fi“ būseną ir taikyti maršrutizavimo taisykles pagal `wifi_ssid` ir `wifi_bssid`.

Žr. [„Wi-Fi“ būsena](/configuration/shared/wifi-state/).

**4**:

Dėl priežiūros sunkumų sing-box 1.13.0 kompiliuoti reikia bent Go 1.24.

**5**:

Dėl priežiūros sunkumų sing-box 1.13.0 bus paskutinė versija, palaikanti Android 5.0, ir tik atskirame senesnėms sistemoms skirtame leidime (su priesaga `-legacy-android-5`).

Atskiriems vykdomiesiems failams dabar reikia bent Android 6.0, nes Termux reikia Android 7.0 arba naujesnės versijos.

#### 1.12.14

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.33

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.32

* Pašalinta išeinančio NaiveProxy ryšio parinktis `certificate_public_key_sha256` **1**
* Pataisymai ir patobulinimai

**1**:

Savarankiškai pasirašyti sertifikatai gerokai pakeičia srauto pobūdį ir taip trukdo pasiekti NaiveProxy tikslą – apsisaugoti nuo srauto analizės. Dėl šios priežasties ir priežiūros sąnaudų nebėra prasmės toliau palaikyti parinktį `certificate_public_key_sha256`, skirtą tokių sertifikatų naudojimui supaprastinti.

#### 1.13.0-alpha.31

* Išeinančiam NaiveProxy ryšiui pridėtas QUIC palaikymas **1**
* NaiveProxy pridėta QUIC perkrovos valdymo parinktis **2**
* Pataisymai ir patobulinimai

**1**:

Išeinantis NaiveProxy ryšys dabar palaiko QUIC.

Žr. [Išeinantis NaiveProxy ryšys](/configuration/outbound/naive/#quic).

**2**:

Įeinančiam ir išeinančiam NaiveProxy ryšiams dabar galima pasirinkti QUIC perkrovos valdymo algoritmus, įskaitant BBR ir BBRv2.

Žr. [Įeinantis NaiveProxy ryšys](/configuration/inbound/naive/#quic_congestion_control) ir [Išeinantis NaiveProxy ryšys](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Išeinančiam NaiveProxy ryšiui pridėtas ECH palaikymas **1**
* Pridėta parinktis `tls.ech.query_server_name` **2**
* Pataisytas išeinantis NaiveProxy ryšys Windows sistemoje **3**
* Pridėta „OpenAI Codex Multiplexer“ paslauga **4**
* Pataisymai ir patobulinimai

**1**:

Žr. [Išeinantis NaiveProxy ryšys](/configuration/outbound/naive/#tls).

**2**:

Žr. [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Kiekviename Windows leidime dabar yra `libcronet.dll`. Įsitikinkite, kad šis failas yra tame pačiame kataloge kaip `sing-box.exe` arba viename iš `PATH` nurodytų katalogų.

**4**:

Žr. [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Išeinančiam NaiveProxy ryšiui pridėtas UDP perdavimo per TCP palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Išeinantis NaiveProxy ryšys](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Pridėtas išeinantis NaiveProxy ryšys **1**
* Prie ryšio užmezgimo laukų pridėtos parinktys `disable_tcp_keep_alive`, `tcp_keep_alive` ir `tcp_keep_alive_interval` **2**
* Numatytasis laikas iki pirmosios TCP ryšio palaikymo patikros sutrumpintas nuo 10 iki 5 minučių
* quic-go atnaujinta iki versijos v0.57.1
* Pataisymai ir patobulinimai

**1**:

Prieinama tik „Apple“ platformose, Android, Windows ir kai kurių architektūrų Linux sistemose.

Žr. [Išeinantis NaiveProxy ryšys](/configuration/outbound/naive/).

**2**:

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#tcp_keep_alive).

* __Deja, dėl netechninių priežasčių šiuo metu negalime gauti „Apple“ patvirtinimo atskirai macOS programos versijai. Sistemos plėtiniai veikia tik pasirašyti, todėl teko laikinai sustabdyti šios versijos leidybą.__

__Planuojame išspręsti leidybos „App Store“ problemą ir išleisti naują atskirą darbalaukio programą. Iki tol programos bus prieinamos tik per „TestFlight“ (nebent dalyvaujate „Apple Developer Program“ ir patys kompiliuojate iš pirminio kodo).__

#### 1.12.13

* Pataisytas įeinantis naive ryšys
* Pataisymai ir patobulinimai

__Deja, dėl netechninių priežasčių šiuo metu negalime gauti „Apple“ patvirtinimo atskirai macOS programos versijai. Sistemos plėtiniai veikia tik pasirašyti, todėl teko laikinai sustabdyti šios versijos leidybą.__

__Planuojame išspręsti leidybos „App Store“ problemą ir išleisti naują atskirą darbalaukio programą. Iki tol programos bus prieinamos tik per „TestFlight“ (nebent dalyvaujate „Apple Developer Program“ ir patys kompiliuojate iš pirminio kodo).__

#### 1.12.12

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.26

* quic-go atnaujinta iki versijos v0.55.0
* Pašalintas Hysteria2 atminties nuotėkis
* Pataisymai ir patobulinimai

#### 1.12.11

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.24

* Pridėta „Claude Code Multiplexer“ paslauga **1**
* Pataisymai ir patobulinimai

**1**:

CCM („Claude Code Multiplexer“) paslauga leidžia nuotoliniu būdu naudotis vietine „Claude Code“ prenumerata naudojant savo prieigos raktus. Nuotoliniuose klientuose nebereikia OAuth autentifikavimo.

Žr. [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Išspręsta suderinamumo su MPTCP problema **1**
* Pataisymai ir patobulinimai

**1**:

Siekiant išspręsti suderinamumo problemas, `auto_redirect` dabar pagal numatytuosius nustatymus atmeta MPTCP ryšius, tačiau naująja parinktimi `exclude_mptcp` galima nustatyti, kad šie ryšiai apeitų sing-box.

Žr. [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* uTLS atnaujinta iki versijos v1.8.1 **1**
* Pataisymai ir patobulinimai

**1**:

Šiuo naujiniu ištaisyta kritinė klaida, dėl kurios buvo galima atpažinti imituojamus Chrome atspaudus. Žr. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* uTLS atnaujinta iki versijos v1.8.1 **1**
* Pataisymai ir patobulinimai

**1**:

Šiuo naujiniu ištaisyta kritinė klaida, dėl kurios buvo galima atpažinti imituojamus Chrome atspaudus. Žr. <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Kliento parinktyse pridėtas trūkstamas mTLS palaikymas **1**
* Pataisymai ir patobulinimai

Žr. [TLS](/configuration/shared/tls/).

#### 1.12.9

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.16

* Pridėtos TLS parinktys kreivių pirmenybei, viešojo rakto SHA256 maišos prisegimui ir mTLS nustatyti **1**
* Pataisymai ir patobulinimai

Žr. [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* quic-go atnaujinta iki versijos v0.54.0
* gVisor atnaujinta iki versijos v20250811
* Tailscale atnaujinta iki versijos v1.86.5
* Pataisymai ir patobulinimai

#### 1.12.8

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.11

* Pataisymai ir patobulinimai

#### 1.12.5

* Pataisymai ir patobulinimai

#### 1.13.0-alpha.10

* Patobulintas kTLS palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

kTLS dabar suderinamas ir su kitomis nestandartinėmis TLS realizacijomis, be uTLS.

#### 1.12.4

* Pataisymai ir patobulinimai

#### 1.12.3

* Pataisymai ir patobulinimai

#### 1.12.2

* Pataisymai ir patobulinimai

#### 1.12.1

* Pataisymai ir patobulinimai

#### 1.12.0

* Pertvarkyti DNS serveriai **1**
* Pridėtos domenų vardų sprendiklio parinktys**2**
* Maršrutizavimo ir išeinančio TLS ryšio parinktyse pridėtas TLS duomenų ir įrašų skaidymo palaikymas **3**
* Pridėtos sertifikatų parinktys **4**
* Pridėtas Tailscale galinis taškas ir DNS serveris **5**
* Nutrauktas go1.22 palaikymas **6**
* Pridėtas AnyTLS protokolas **7**
* Pereita prie standartinės bibliotekos ECH realizacijos **8**
* Pridėtas NTP protokolo atpažinimas **9**
* Įeinančiam ShadowTLS ryšiui pridėtas SNI su pakaitos simboliais palaikymas **10**
* Patobulinta parinktis `auto_redirect` **11**
* Pridėtos klausyklų valdymo parinktys **12**
* Pridėta DERP paslauga **13**
* Pridėta Resolved paslauga ir DNS serveris **14**
* Pridėta SSM API paslauga **15**
* TUN pridėtas grįžtamojo ryšio adresų palaikymas **16**
* Pagerintas TUN našumas „Apple“ platformose **17**
* quic-go atnaujinta iki versijos v0.52.0
* gVisor atnaujinta iki versijos 20250319.0
* Atnaujinta informacija apie grafinių programų prieinamumą parduotuvėse **18**

**1**:

DNS serveriai pertvarkyti siekiant didesnio našumo ir geresnių plėtimo galimybių.

Žr. [DNS serveris](/configuration/dns/server/).

Perkėlimo instrukcijas rasite skiltyje [Perėjimas prie naujų DNS serverių formatų](/migration/#perkėlimas-į-naujus-dns-serverių-formatus-migrate-to-new-dns-server-formats).

Seni formatai nebebus palaikomi nuo sing-box 1.14.0.

**2**:

Senosios DNS taisyklės su `outbound` laikomos pasenusiomis. Jas galima pakeisti naująja parinktimi `domain_resolver`.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#domain_resolver) ir [Maršrutizavimas](/configuration/route/#default_domain_resolver).

Perkėlimo instrukcijas rasite skiltyje [Išeinančio ryšio DNS taisyklių elementų perkėlimas į domenų vardų sprendiklį](/migration/#išeinančiųjų-dns-taisyklių-elementų-perkėlimas-į-domenų-skyriklį-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Žr. [Maršrutizavimo veiksmas](/configuration/route/rule_action/#tls_fragment) ir [TLS](/configuration/shared/tls/).

**4**:

Naujos sertifikatų parinktys leidžia valdyti numatytąjį patikimų sertifikavimo įstaigų X509 sertifikatų sąrašą.

Ištaisyta klaida, dėl kurios Go netinkamai nuskaitydavo patikimus Android sertifikatus iš sistemos sertifikatų sąrašo.

Taip pat galite naudoti „Mozilla Included List“ sąrašą arba patys pridėti patikimų sertifikatų.

Žr. [Sertifikatas](/configuration/certificate/).

**5**:

Žr. [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Dėl priežiūros sunkumų sing-box 1.12.0 kompiliuoti reikia bent Go 1.23.

Windows 7 naudotojams skirti vykdomieji failai ir toliau kompiliuojami naudojant Go 1.23 su [MetaCubeX/go](https://github.com/MetaCubeX/go) pataisomis.

**7**:

Naujojo AnyTLS protokolo kūrėjų teigimu, jis sumažina TLS tarpinio serverio srautui būdingų požymių ryškumą ir siūlo naują multipleksavimo schemą.

Žr. [Įeinantis AnyTLS ryšys](/configuration/inbound/anytls/) ir [Išeinantis AnyTLS ryšys](/configuration/outbound/anytls/).

**8**:

Žr. [TLS](/configuration/shared/tls).

Kompiliavimo žymė `with_ech` nebereikalinga, todėl pašalinta.

**9**:

Žr. [Protokolo atpažinimas](/configuration/route/sniff/).

**10**:

Žr. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` dabar išsprendžia TUN ir Docker tilto tipo tinklų suderinamumo problemas. Žr. [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Klausymosi laukuose dabar galima nustatyti `bind_interface`, `routing_mark` ir `reuse_addr`.

Žr. [Klausymosi laukai](/configuration/shared/listen/).

**13**:

DERP paslauga – tai Tailscale DERP serveris, panašus į [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Žr. [DERP paslauga](/configuration/service/derp/).

**14**:

Resolved paslauga imituoja systemd-resolved DBUS paslaugą, kad galėtų priimti DNS nustatymus iš kitų programų (pvz., NetworkManager) ir apdoroti DNS užklausas.

Žr. [Resolved paslauga](/configuration/service/resolved/) ir [Resolved DNS serveris](/configuration/dns/server/resolved/).

**15**:

SSM API paslauga – tai REST API serveris, skirtas Shadowsocks serveriams valdyti.

Žr. [SSM API paslauga](/configuration/service/ssm-api/).

**16**:

TUN dabar įgyvendina SideStore sukurtą StosVPN.

Žr. [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Gerokai padidinome įeinančio TUN ryšio našumą „Apple“ platformose, ypač naudojant gVisor protokolų steką.

Toliau pateikti rezultatai gauti naudojant [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) kompiuteryje „MacBook Pro“ su M4 lustu.

| Versija | Stekas | MTU | Išsiuntimas | Atsisiuntimas |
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

Vis dar susiduriame su sunkumais naujindami sing-box programas „App Store“ ir „Play Store“. Manome, kad atkurti galimybę jas naujinti pavyks tik perrašius programas ir iš naujo pateikus jas peržiūrai. Todėl po šio leidimo pranešimo nebekartosime, kol neturėsime naujos informacijos.

### 1.11.15

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.32

* Pagerintas TUN našumas „Apple“ platformose **1**
* Pataisymai ir patobulinimai

**1**:

Gerokai padidinome įeinančio TUN ryšio našumą „Apple“ platformose, ypač naudojant gVisor protokolų steką.

### 1.11.14

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.24

* Dabar galima vienu metu įjungti `tls_fragment` ir `tls_record_fragment` **1**
* Skaidymo parinktys taip pat pridėtos prie TLS kliento konfigūracijos **2**
* Pataisymai ir patobulinimai

**1**:

Skirta tik derinimui. Jei įrašų skaidymas veikia, rekomenduojame išjungti.

Žr. [Maršrutizavimo veiksmas](/configuration/route/rule_action/#tls_fragment).

**2**:

Žr. [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* TUN pridėtas grįžtamojo ryšio adresų palaikymas **1**
* Pridėtas ssm-api talpyklos palaikymas **2**
* Pataisymai ir patobulinimai

**1**:

TUN dabar įgyvendina SideStore sukurtą StosVPN.

Žr. [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Žr. [SSM API paslauga](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* DERP paslaugai pridėta trūkstama parinktis `home` **1**
* Pataisymai ir patobulinimai

**1**:

Dabar galite pasirinkti, kas rodoma DERP pradžios puslapyje, kaip ir naudojant derper parametrą `-home`.

Žr. [DERP](/configuration/service/derp/#home).

### 1.11.13

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.17

* quic-go atnaujinta iki versijos v0.52.0
* Pataisymai ir patobulinimai

#### 1.12.0-beta.15

* Pridėta DERP paslauga **1**
* Pridėta Resolved paslauga ir DNS serveris **2**
* Pridėta SSM API paslauga **3**
* Pataisymai ir patobulinimai

**1**:

DERP paslauga – tai Tailscale DERP serveris, panašus į [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Žr. [DERP paslauga](/configuration/service/derp/).

**2**:

Resolved paslauga imituoja systemd-resolved DBUS paslaugą, kad galėtų priimti DNS nustatymus iš kitų programų (pvz., NetworkManager) ir apdoroti DNS užklausas.

Žr. [Resolved paslauga](/configuration/service/resolved/) ir [Resolved DNS serveris](/configuration/dns/server/resolved/).

**3**:

SSM API paslauga – tai REST API serveris, skirtas Shadowsocks serveriams valdyti.

Žr. [SSM API paslauga](/configuration/service/ssm-api/).

### 1.11.11

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.13

* Pridėtos maršrutizavimo parinktys TLS įrašams skaidyti **1**
* Tailscale pridėta trūkstama parinktis `accept_routes` **2**
* Pataisymai ir patobulinimai

**1**:

Žr. [Maršrutizavimo veiksmas](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Žr. [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Pridėtos klausyklų valdymo parinktys **1**
* Pataisymai ir patobulinimai

**1**:

Klausymosi laukuose dabar galima nustatyti `bind_interface`, `routing_mark` ir `reuse_addr`.

Žr. [Klausymosi laukai](/configuration/shared/listen/).

### 1.11.10

* Išeinantis ryšys `block` nebelaikomas pasenusiu **1**
* Pataisymai ir patobulinimai

**1**:

Kol kas neturime kuo pakeisti išeinančio ryšio `block` parinkikliuose, todėl nusprendėme laikinai nebelaikyti išeinančio ryšio `block` pasenusiu, kol atsiras pakaitalas.

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.9

* quic-go atnaujinta iki versijos v0.51.0
* Pataisymai ir patobulinimai

### 1.11.9

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.5

* Pataisymai ir patobulinimai

### 1.11.8

* Patobulinta parinktis `auto_redirect` **1**
* Pataisymai ir patobulinimai

**1**:

`auto_redirect` dabar išsprendžia TUN ir Docker tilto tipo tinklų suderinamumo problemas. Žr. [TUN](/configuration/inbound/tun/#auto_redirect).

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.3

* Pataisymai ir patobulinimai

### 1.11.7

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-beta.1

* Pataisymai ir patobulinimai

**1**:

`auto_redirect` dabar išsprendžia TUN ir Docker tilto tipo tinklų suderinamumo problemas. Žr. [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-alpha.19

* gVisor atnaujinta iki versijos 20250319.0
* Pataisymai ir patobulinimai

#### 1.12.0-alpha.18

* Įeinančiam ShadowTLS ryšiui pridėtas SNI su pakaitos simboliais palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Pridėtas NTP protokolo atpažinimas **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Protokolo atpažinimas](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Pakeista `domain_resolver` veiksena **1**
* Pataisymai ir patobulinimai

**1**:

Jei sukonfigūruotas tik vienas DNS serveris, `route.default_domain_resolver` arba `outbound.domain_resolver` nurodyti nebeprivaloma.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Pataisymai ir patobulinimai

_Laikinai negalime atnaujinti sing-box programų „App Store“, nes peržiūrą atlikęs asmuo klaidingai nusprendė, kad pažeidėme taisykles („TestFlight“ naudotojams tai įtakos neturi)._

#### 1.12.0-alpha.13

* DNS serveris `predefined` perkeltas į DNS taisyklės veiksmus **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [DNS taisyklės veiksmas](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Pataisymai ir patobulinimai

#### 1.12.0-alpha.11

* Pataisymai ir patobulinimai

#### 1.12.0-alpha.10

* Pridėtas AnyTLS protokolas **1**
* Patobulintas maršrutizavimo veiksmas `resolve` **2**
* Pereita prie standartinės bibliotekos ECH realizacijos **3**
* Pataisymai ir patobulinimai

**1**:

Naujojo AnyTLS protokolo kūrėjų teigimu, jis sumažina TLS tarpinio serverio srautui būdingų požymių ryškumą ir siūlo naują multipleksavimo schemą.

Žr. [Įeinantis AnyTLS ryšys](/configuration/inbound/anytls/) ir [Išeinantis AnyTLS ryšys](/configuration/outbound/anytls/).

**2**:

Maršrutizavimo veiksmas `resolve` dabar priima `disable_cache` ir kitas DNS maršrutizavimo veiksmuose naudojamas parinktis. Žr. [Maršrutizavimo veiksmas](/configuration/route/rule_action).

**3**:

Žr. [TLS](/configuration/shared/tls).

Kompiliavimo žymė `with_ech` nebereikalinga, todėl pašalinta.

#### 1.12.0-alpha.7

* Pridėtas Tailscale DNS serveris **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Pridėtas Tailscale galinis taškas **1**
* Nutrauktas go1.22 palaikymas **2**
* Pataisymai ir patobulinimai

**1**:

Žr. [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Dėl priežiūros sunkumų sing-box 1.12.0 kompiliuoti reikia bent Go 1.23.

Windows 7 naudotojams skirti vykdomieji failai ir toliau kompiliuojami naudojant Go 1.23 su [MetaCubeX/go](https://github.com/MetaCubeX/go) pataisomis.

### 1.11.3

* Pataisymai ir patobulinimai

_Ši versija pakeičia 1.11.2, nes dėl nuolatinės integracijos proceso klaidos buvo išleisti netinkami vykdomieji failai._

#### 1.12.0-alpha.5

* Pataisymai ir patobulinimai

### 1.11.1

* Pataisymai ir patobulinimai

#### 1.12.0-alpha.2

* quic-go atnaujinta iki versijos v0.49.0
* Pataisymai ir patobulinimai

#### 1.12.0-alpha.1

* Pertvarkyti DNS serveriai **1**
* Pridėtos domenų vardų sprendiklio parinktys**2**
* Pridėtos maršrutizavimo parinktys TLS duomenims skaidyti **3**
* Pridėtos sertifikatų parinktys **4**

**1**:

DNS serveriai pertvarkyti siekiant didesnio našumo ir geresnių plėtimo galimybių.

Žr. [DNS serveris](/configuration/dns/server/).

Perkėlimo instrukcijas rasite skiltyje [Perėjimas prie naujų DNS serverių formatų](/migration/#perkėlimas-į-naujus-dns-serverių-formatus-migrate-to-new-dns-server-formats).

Seni formatai nebebus palaikomi nuo sing-box 1.14.0.

**2**:

Senosios DNS taisyklės su `outbound` laikomos pasenusiomis. Jas galima pakeisti naująja parinktimi `domain_resolver`.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#domain_resolver) ir [Maršrutizavimas](/configuration/route/#default_domain_resolver).

Perkėlimo instrukcijas rasite skiltyje [Išeinančio ryšio DNS taisyklių elementų perkėlimas į domenų vardų sprendiklį](/migration/#išeinančiųjų-dns-taisyklių-elementų-perkėlimas-į-domenų-skyriklį-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Naujos TLS skaidymo maršrutizavimo parinktys leidžia skaidyti TLS ryšio užmezgimo pranešimus, kad būtų galima apeiti užkardas.

Ši funkcija skirta paprastoms užkardoms, kurios **tikrina nešifruotą paketų turinį**, apeiti. Jos nereikėtų naudoti tikrai cenzūrai apeiti.

Funkcija nėra optimizuota našumui, todėl ją reikėtų taikyti tik tiems serverių vardams, kurie tikrai blokuojami, o ne visiems ryšiams.

Žr. [Maršrutizavimo veiksmas](/configuration/route/rule_action/#tls_fragment).

**4**:

Naujos sertifikatų parinktys leidžia valdyti numatytąjį patikimų sertifikavimo įstaigų X509 sertifikatų sąrašą.

Ištaisyta klaida, dėl kurios Go netinkamai nuskaitydavo patikimus Android sertifikatus iš sistemos sertifikatų sąrašo.

Taip pat galite naudoti „Mozilla Included List“ sąrašą arba patys pridėti patikimų sertifikatų.

Žr. [Sertifikatas](/configuration/certificate/).

### 1.11.0

Svarbiausi pakeitimai nuo 1.10 versijos

* Pristatome taisyklių veiksmus **1**
* Pagerintas TUN suderinamumas **3**
* Maršrutizavimo parinktys sujungtos su maršrutizavimo veiksmais **4**
* Pridėti taisyklių elementai `network_type`, `network_is_expensive` ir `network_is_constrainted` **5**
* Pridėta galimybė užmegzti ryšį per kelis tinklus **6**
* Pridėta DNS parinktis `cache_capacity` **7**
* Pridėtos maršrutizavimo parinktys `override_address` ir `override_port` **8**
* Išeinantis WireGuard ryšys pertvarkytas į galinį tašką **9**
* WireGuard pridėtas UDP GSO palaikymas
* Įdiegtas adaptyvusis GSO **10**
* Pridėta UDP skirtojo laiko maršrutizavimo parinktis **11**
* Hysteria2 pridėta daugiau maskavimo parinkčių **12**
* Pridėta komanda `rule-set merge`
* Hysteria2 pridėtas prievadų kaitos palaikymas **13**
* Pakeista Hysteria2 parinkties `ignore_client_bandwidth` veiksena **14**

**1**:

Naujieji taisyklių veiksmai pakeičia senuosius įeinančių ryšių laukus ir specialiuosius išeinančių ryšių laukus. Juos galima naudoti išankstiniam tikrinimui **2**.

Žr. [Taisyklė](/configuration/route/rule/), [Taisyklės veiksmas](/configuration/route/rule_action/), [DNS taisyklė](/configuration/dns/rule/) ir [DNS taisyklės veiksmas](/configuration/dns/rule_action/).

Perkėlimo instrukcijas rasite skiltyse [Senųjų specialiųjų išeinančių ryšių keitimas taisyklių veiksmais](/migration/#senųjų-specialių-išeinančiųjų-ryšių-perkėlimas-į-taisyklių-veiksmus-migrate-legacy-special-outbounds-to-rule-actions), [Senųjų įeinančių ryšių laukų keitimas taisyklių veiksmais](/migration/#senųjų-įeinančiųjų-ryšių-laukų-perkėlimas-į-taisyklių-veiksmus-migrate-legacy-inbound-fields-to-rule-actions) ir [Senųjų DNS maršrutizavimo parinkčių keitimas taisyklių veiksmais](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Panašu į Surge išankstinį tikrinimą.

Siekiant pagerinti TUN suderinamumą, nauji taisyklių veiksmai leidžia atmesti ryšį dar jo neužmezgus. TCP ryšiams siunčiamas TCP RST, o UDP paketams – ICMP pranešimas apie nepasiekiamą prievadą.

Žr. [Taisyklės veiksmas](/configuration/route/rule_action/).

**3**:

Kai įjungtas TUN protokolų stekas `gvisor` ir nepavyksta užmegzti išeinančio ryšio, įeinančio ryšio užmegzti nereikia net tada, kai užklausa sėkmingai perėjo maršrutizavimo etapą. Atsakoma TCP RST pranešimu.

**4**:

DNS maršrutizavimo veiksmų maršrutizavimo parinktys nebelaikomos pasenusiomis. Žr. [DNS maršrutizavimo veiksmas](/configuration/dns/rule_action/).

Maršrutizavimo veiksme taip pat galima nustatyti `udp_disable_domain_unmapping` ir `udp_connect`. Žr. [Maršrutizavimo veiksmas](/configuration/route/rule_action/).

**5**:

Grafinėse programose nauji maršrutizavimo taisyklių elementai leidžia tikrinti tinklo tipą („Wi-Fi“, mobilusis ir kt.), ar naudojimasis tinklu brangus ir ar įjungtas duomenų taupymo režimas.

Žr. [Maršrutizavimo taisyklė](/configuration/route/rule/), [DNS maršrutizavimo taisyklė](/configuration/dns/rule/) ir [Taisyklė be veiksmo](/configuration/rule-set/headless-rule/).

**6**:

Panašu į Surge strategiją.

Naujos parinktys leidžia jungtis per kelias tinklo sąsajas, teikti pirmenybę vienam sąsajų tipui arba naudoti tik jį ir nustatyti laiką, kuriam praėjus bus bandoma jungtis per kitas sąsajas.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#network_strategy), [Taisyklės veiksmas](/configuration/route/rule_action/#network_strategy) ir [Maršrutizavimas](/configuration/route/#default_network_strategy).

**7**:

Žr. [DNS](/configuration/dns/#cache_capacity).

**8**:

Žr. [Taisyklės veiksmas](/configuration/route/rule_action/#override_address) ir [Paskirties pakeitimo laukų perkėlimas į maršrutizavimo parinktis](/migration/#paskirties-perrašymo-laukų-perkėlimas-į-route-options-migrate-destination-override-fields-to-route-options).

**9**:

Naujasis WireGuard galinis taškas apima įeinančių ir išeinančių ryšių funkcijas. Senasis išeinantis ryšys bus pašalintas iš sing-box 1.13.0.

Žr. [Galinis taškas](/configuration/endpoint/), [WireGuard galinis taškas](/configuration/endpoint/wireguard/) ir [Išeinančio WireGuard ryšio laukų perkėlimas į maršrutizavimo parinktis](/migration/#wireguard-išeinančiojo-ryšio-perkėlimas-į-galinį-tašką-migrate-wireguard-outbound-to-endpoint).

**10**:

Jei GSO prieinamas, jis bus automatiškai įjungtas išeinančiam WireGuard ryšiui ir galiniam taškui. Žr. [Išeinantis WireGuard ryšys](/configuration/outbound/wireguard/#gso).

TUN nebepalaiko GSO. Žr. [Pasenusios funkcijos](/deprecated/#gso-parinktis-tun-sąsajoje-gso-option-in-tun).

**11**:

Žr. [Taisyklės veiksmas](/configuration/route/rule_action/#udp_timeout).

**12**:

Žr. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Žr. [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Kai nustatyti `up_mbps` ir `down_mbps`, parinktis `ignore_client_bandwidth` draudžia klientams naudoti BBR perkrovos valdymą.

### 1.10.7

* Pataisymai ir patobulinimai

#### 1.11.0-beta.20

* Pakeista Hysteria2 parinkties `ignore_client_bandwidth` veiksena **1**
* Pataisymai ir patobulinimai

**1**:

Kai nustatyti `up_mbps` ir `down_mbps`, parinktis `ignore_client_bandwidth` draudžia klientams naudoti BBR perkrovos valdymą.

Žr. [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Hysteria2 pridėtas prievadų kaitos palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Į maršrutus galima įtraukti maršrutizuojamų ir neįtraukiamų adresų rinkinius **1**
* Pataisymai ir patobulinimai

**1**:

Kai `auto_redirect` neįjungta, `route[_exclude]_address_set` pridedama tiesiogiai prie TUN maršrutų (atitinka `route[_exclude]_address`).

Atkreipkite dėmesį, kad **Android grafinėje programoje tai neveikia**, nes Android VpnService nepajėgia apdoroti daugybės maršrutų (DeadSystemException). Visuose komandų eilutės klientuose ir „Apple“ platformose ši funkcija veikia tinkamai.

Žr. [route_address_set](/configuration/inbound/tun/#route_address_set) ir [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Pridėta komanda `rule-set merge`
* Pataisymai ir patobulinimai

#### 1.11.0-beta.3

* Hysteria2 pridėta daugiau maskavimo parinkčių **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* quic-go atnaujinta iki versijos v0.48.2
* Pataisymai ir patobulinimai

#### 1.11.0-alpha.22

* Pridėta UDP skirtojo laiko maršrutizavimo parinktis **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Taisyklės veiksmas](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* WireGuard pridėtas UDP GSO palaikymas
* Įdiegtas adaptyvusis GSO **1**

**1**:

Jei GSO prieinamas, jis bus automatiškai įjungtas išeinančiam WireGuard ryšiui ir galiniam taškui. Žr. [Išeinantis WireGuard ryšys](/configuration/outbound/wireguard/#gso).

TUN nebepalaiko GSO. Žr. [Pasenusios funkcijos](/deprecated/#gso-parinktis-tun-sąsajoje-gso-option-in-tun).

#### 1.11.0-alpha.19

* Išeinantis WireGuard ryšys pertvarkytas į galinį tašką **1**
* Pataisymai ir patobulinimai

**1**:

Naujasis WireGuard galinis taškas apima įeinančių ir išeinančių ryšių funkcijas. Senasis išeinantis ryšys bus pašalintas iš sing-box 1.13.0.

Žr. [Galinis taškas](/configuration/endpoint/), [WireGuard galinis taškas](/configuration/endpoint/wireguard/) ir [Išeinančio WireGuard ryšio laukų perkėlimas į maršrutizavimo parinktis](/migration/#wireguard-išeinančiojo-ryšio-perkėlimas-į-galinį-tašką-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Pridėti įspėjimai apie pasenusias funkcijas
* Pataisytas WebSocket ryšių persiuntimas per įeinančius HTTP ir mixed ryšius
* Pataisymai ir patobulinimai

#### 1.11.0-alpha.18

* Pataisymai ir patobulinimai

#### 1.11.0-alpha.16

* Pridėta DNS parinktis `cache_capacity` **1**
* Pridėtos maršrutizavimo parinktys `override_address` ir `override_port` **2**
* Pataisymai ir patobulinimai

**1**:

Žr. [DNS](/configuration/dns/#cache_capacity).

**2**:

Žr. [Taisyklės veiksmas](/configuration/route/rule_action/#override_address) ir [Paskirties pakeitimo laukų perkėlimas į maršrutizavimo parinktis](/migration/#paskirties-perrašymo-laukų-perkėlimas-į-route-options-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Patobulintas ryšio užmezgimas per kelis tinklus **1**
* Pataisymai ir patobulinimai

**1**:

Naujos parinktys leidžia lanksčiai konfigūruoti tinklo pasirinkimo strategiją.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#network_strategy), [Taisyklės veiksmas](/configuration/route/rule_action/#network_strategy) ir [Maršrutizavimas](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Pridėta galimybė užmegzti ryšį per kelis tinklus **1**
* Pataisymai ir patobulinimai

**1**:

Panašu į Surge strategiją.

Naujos parinktys leidžia jungtis per kelias tinklo sąsajas, teikti pirmenybę vienam sąsajų tipui arba naudoti tik jį ir nustatyti laiką, kuriam praėjus bus bandoma jungtis per kitas sąsajas.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial/#network_strategy), [Taisyklės veiksmas](/configuration/route/rule_action/#network_strategy) ir [Maršrutizavimas](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Pataisymai ir patobulinimai

#### 1.11.0-alpha.12

* Maršrutizavimo parinktys sujungtos su maršrutizavimo veiksmais **1**
* Pridėti taisyklių elementai `network_type`, `network_is_expensive` ir `network_is_constrainted` **2**
* Pataisymai ir patobulinimai

**1**:

DNS maršrutizavimo veiksmų maršrutizavimo parinktys nebelaikomos pasenusiomis. Žr. [DNS maršrutizavimo veiksmas](/configuration/dns/rule_action/).

Maršrutizavimo veiksme taip pat galima nustatyti `udp_disable_domain_unmapping` ir `udp_connect`. Žr. [Maršrutizavimo veiksmas](/configuration/route/rule_action/).

**2**:

Grafinėse programose nauji maršrutizavimo taisyklių elementai leidžia tikrinti tinklo tipą („Wi-Fi“, mobilusis ir kt.), ar naudojimasis tinklu brangus ir ar įjungtas duomenų taupymo režimas.

Žr. [Maršrutizavimo taisyklė](/configuration/route/rule/), [DNS maršrutizavimo taisyklė](/configuration/dns/rule/) ir [Taisyklė be veiksmo](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Pagerintas TUN suderinamumas **1**
* Pataisymai ir patobulinimai

**1**:

Kai įjungtas TUN protokolų stekas `gvisor` ir nepavyksta užmegzti išeinančio ryšio, įeinančio ryšio užmegzti nereikia net tada, kai užklausa sėkmingai perėjo maršrutizavimo etapą. Atsakoma TCP RST pranešimu.

#### 1.11.0-alpha.7

* Pristatome taisyklių veiksmus **1**

**1**:

Naujieji taisyklių veiksmai pakeičia senuosius įeinančių ryšių laukus ir specialiuosius išeinančių ryšių laukus. Juos galima naudoti išankstiniam tikrinimui **2**.

Žr. [Taisyklė](/configuration/route/rule/), [Taisyklės veiksmas](/configuration/route/rule_action/), [DNS taisyklė](/configuration/dns/rule/) ir [DNS taisyklės veiksmas](/configuration/dns/rule_action/).

Perkėlimo instrukcijas rasite skiltyse [Senųjų specialiųjų išeinančių ryšių keitimas taisyklių veiksmais](/migration/#senųjų-specialių-išeinančiųjų-ryšių-perkėlimas-į-taisyklių-veiksmus-migrate-legacy-special-outbounds-to-rule-actions), [Senųjų įeinančių ryšių laukų keitimas taisyklių veiksmais](/migration/#senųjų-įeinančiųjų-ryšių-laukų-perkėlimas-į-taisyklių-veiksmus-migrate-legacy-inbound-fields-to-rule-actions) ir [Senųjų DNS maršrutizavimo parinkčių keitimas taisyklių veiksmais](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Panašu į Surge išankstinį tikrinimą.

Siekiant pagerinti TUN suderinamumą, nauji taisyklių veiksmai leidžia atmesti ryšį dar jo neužmezgus. TCP ryšiams siunčiamas TCP RST, o UDP paketams – ICMP pranešimas apie nepasiekiamą prievadą.

Žr. [Taisyklės veiksmas](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* quic-go atnaujinta iki versijos v0.48.1
* Pataisytas TUN tinklų sietuvo nustatymas
* Pataisymai ir patobulinimai

#### 1.11.0-alpha.2

* Pridėti įspėjimai apie pasenusių funkcijų naudojimą
* Pataisymai ir patobulinimai

#### 1.11.0-alpha.1

* quic-go atnaujinta iki versijos v0.48.0
* Pataisymai ir patobulinimai

### 1.10.1

* Pataisymai ir patobulinimai

### 1.10.0

Svarbiausi pakeitimai nuo 1.9 versijos

* Pristatome automatinį peradresavimą **1**
* Pridėtas „AdGuard DNS Filter“ palaikymas **2**
* Sujungti TUN adresų laukai **3**
* Pridėtos `auto-route` ir `auto-redirect` tinkinimo parinktys **4**
* Nutrauktas go1.18 ir go1.19 palaikymas **5**
* JSON konfigūracijoje leidžiamas kablelis po paskutinio elemento
* Patobulintas protokolų atpažinimas **6**
* Pridėtas naujas taisyklių rinkinio tipas `inline` **7**
* Pridėtos Clash API prieigos valdymo parinktys **8**
* Pridėtas DNS adresų filtravimo taisyklės elementas `rule_set_ip_cidr_accept_empty` **9**
* Vietinį taisyklių rinkinį dabar galima automatiškai įkelti iš naujo
* Atnaujintas fsnotify naudojimas **10**
* Komandai `rule-set match` pridėtas IP adresų palaikymas
* Pridėta komanda `rule-set decompile`
* Pridėtas taisyklės elementas `process_path_regex`
* uTLS atnaujinta iki versijos v1.6.7 **11**
* Optimizuotas taisyklių rinkinių atminties naudojimas **12**

**1**:

Naujoji automatinio peradresavimo funkcija leidžia TUN automatiškai sukonfigūruoti ryšių peradresavimą ir taip padidinti tarpinio serverio našumą.

Įjungus automatinį peradresavimą, naujos maršrutų adresų rinkinių parinktys leidžia automatiškai įtraukti nurodyto taisyklių rinkinio paskirties IP adresų CIDR taisykles į užkardą.

Priklausomai nuo nustatymų, srautas į nurodytus arba nenurodytus paskirties adresus aplenks sing-box maršrutus. Tai pagerins našumą (pvz., maršrutizatorius ir toliau galės apdoroti tiesioginį srautą aparatinėmis priemonėmis).

Žr. [TUN](/configuration/inbound/tun).

**2**:

Naujoji funkcija leidžia naudoti „AdGuard DNS Filter“ sąrašus programoje sing-box be „AdGuard Home“.

Žr. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Žr. [Perkėlimas](/migration/#sujungti-tun-adresų-laukai-tun-address-fields-are-merged).

**4**:

Žr. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ir [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Dėl priežiūros sunkumų sing-box 1.10.0 kompiliuoti reikia bent Go 1.20.

**6**:

Pridėtas BitTorrent, DTLS, RDP ir SSH protokolų atpažinimas.

QUIC atpažinimo modulis dabar gali teisingai išgauti serverio vardą iš Chromium užklausų ir atpažinti dažnai naudojamus QUIC klientus – Chromium, Safari, Firefox ir quic-go (įskaitant Chrome imituojantį uquic).

**7**:

Naujasis [taisyklių rinkinio](/configuration/rule-set/) tipas inline, kuris taip pat tapo numatytuoju, leidžia rašyti taisykles be veiksmo tiesiogiai, nekuriant taisyklių rinkinio failo.

**8**:

Naudodami naujas prieigos valdymo parinktis galite leisti Clash valdymo skydeliams pasiekti Clash API vietiniame tinkle ir patys nurodyti, kurios svetainės gali naudotis API, užuot suteikę prieigą visoms.

Žr. [Clash API](/configuration/experimental/clash-api/).

**9**:

Žr. [DNS taisyklė](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box dabar tinkamai naudoja fsnotify ir nenutraukia stebėjimo, kai stebimas failas pašalinamas arba iš naujo sukuriamas pervardijant kitą failą (pvz., komanda `mv`).

Tai taikoma visoms pakartotinį įkėlimą palaikančioms failų kelių parinktims, įskaitant `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ir `rule_set.path`.

**11**:

Kai kurie senesni chrome atspaudai pašalinti. Vietoj jų bus naudojamas chrome. Žr. [utls](/configuration/shared/tls#utls).

**12**:

Žr. [Pirminis formatas](/configuration/rule-set/source-format/#version).

### 1.9.7

* Pataisymai ir patobulinimai

#### 1.10.0-beta.11

* uTLS atnaujinta iki versijos v1.6.7 **1**

**1**:

Kai kurie senesni chrome atspaudai pašalinti. Vietoj jų bus naudojamas chrome. Žr. [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Pridėtas taisyklės elementas `process_path_regex`
* Pataisymai ir patobulinimai

_Atskiros sing-box versijos, skirtos macOS (>=1.9.5/<1.10.0-beta.11), dabar nepasileidžia ir nerodo klaidos. Kad jos pasileistų, sistemos plėtiniui reikia rankiniu būdu suteikti leidimą **Visiška prieiga prie disko**. Tikėtina, kad taip nutiko pasikeitus „Apple“ saugumo politikai. Būsimose versijose apie tai pranešime naudotojams._

### 1.9.6

* Pataisymai ir patobulinimai

### 1.9.5

* quic-go atnaujinta iki versijos v0.47.0
* Ištaisyta klaida, dėl kurios užmezgant tiesioginį ryšį nebuvo nustatomas domeno IP adresas
* Ištaisyta klaida, dėl kurios gavus tuščią DNS talpyklos įrašą nebuvo grąžinama klaida
* Pataisytas kompiliavimas naudojant go1.23
* Pataisytas srauto protokolo atpažinimas
* Pataisytas netinkamas peradresavimas clash-api
* Pašalintas WireGuard įvykių kanalo išteklių nuotėkis
* Ištaisyta klaida, dėl kurios talpykloje laikomas ryšys nepaisydavo skaitymo terminų
* Ištaisyta klaida, dėl kurios Windows sistemoje numatytąja tapdavo atjungta sąsaja
* Atnaujinti „Apple“ platformų programų paketų identifikatoriai **1**

**1**:

Žr. [Perkėlimas](/migration/#bundle-identifier-atnaujinimai-apple-platformų-klientuose-bundle-identifier-updates-in-apple-platform-clients).

Vis dar siekiame grąžinti visas sing-box programas į „App Store“. Tikimės tai padaryti per savaitę (SFI jau pasiekiama „App Store“, kitos programos – per „TestFlight“).

#### 1.10.0-beta.8

* Pataisymai ir patobulinimai

_Padedami vieno interneto naudotojo, grąžiname sing-box programas į „App Store“. Tikimės tai padaryti per mėnesį (per „TestFlight“ jos jau pasiekiamos)._

#### 1.10.0-beta.7

* quic-go atnaujinta iki versijos v0.47.0
* Pataisymai ir patobulinimai

#### 1.10.0-beta.6

* Pridėtas RDP protokolo atpažinimas
* Pataisymai ir patobulinimai

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) pridėtas PNA palaikymas
* Pataisymai ir patobulinimai

#### 1.10.0-beta.3

* Pridėtas SSH protokolo atpažinimas
* Pataisymai ir patobulinimai

#### 1.10.0-beta.2

* Kompiliuojama naudojant go1.23
* Pataisymai ir patobulinimai

### 1.9.4

* quic-go atnaujinta iki versijos v0.46.0
* Atnaujintas Hysteria2 BBR perkrovos valdymas
* HTTPS įrašų ipv4hint ir ipv6hint filtruojami pagal domenų strategiją
* Ištaisyta programos strigtis Android sistemoje naudojant procesų taisykles
* Ištaisyta klaida, dėl kurios adresų filtravimo taisyklės priimdavo su IP adresais nesusijusias užklausas
* Pataisytas kelių naudotojų įeinančių Shadowsocks AEAD ryšių UDP serveris
* Pataisytos numatytosios V2Ray QUIC transporto „NextProtos“ reikšmės
* Pataisyta numatytoji prievadų intervalo pabaigos reikšmė konfigūracijos parinktyse
* Pataisytas V2Ray transportų nustatymas iš naujo
* Ištaisyta kritinė vykdymo klaida, kai generuojant taisyklių rinkinį laukui `domain_suffix` buvo sukuriami pasikartojantys raktai
* Pašalintas UDP ryšių nuotėkis atpažįstant protokolą
* Pataisymai ir patobulinimai

_Dėl problemų su mūsų „Apple“ kūrėjo paskyra laikinai negalima atsisiųsti ar atnaujinti sing-box programų „Apple“ platformose. Jei jūsų įmonė ar organizacija norėtų padėti mums grįžti į „App Store“, [susisiekite su mumis](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go atnaujinta iki versijos v0.46.0
* Pataisymai ir patobulinimai

#### 1.10.0-alpha.25

* Pridėtas „AdGuard DNS Filter“ palaikymas **1**

**1**:

Naujoji funkcija leidžia naudoti „AdGuard DNS Filter“ sąrašus programoje sing-box be „AdGuard Home“.

Žr. [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* QUIC atpažinimo moduliui pridėtas Chromium palaikymas
* QUIC atpažinimo modulis dabar gali nustatyti kliento tipą **1**
* Pataisymai ir patobulinimai

**1**:

QUIC atpažinimo modulis dabar gali teisingai išgauti serverio vardą iš Chromium užklausų ir atpažinti dažnai naudojamus QUIC klientus – Chromium, Safari, Firefox ir quic-go (įskaitant Chrome imituojantį uquic).

Žr. [Protokolo atpažinimas](/configuration/route/sniff/) ir [Maršrutizavimo taisyklė](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimizuotas taisyklių rinkinių atminties naudojimas **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Pirminis formatas](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Pridėtas DTLS protokolo atpažinimas
* Pataisymai ir patobulinimai

#### 1.10.0-alpha.19

* Pridėta komanda `rule-set decompile`
* Komandai `rule-set match` pridėtas IP adresų palaikymas
* Pataisymai ir patobulinimai

#### 1.10.0-alpha.18

* Pridėtas naujas taisyklių rinkinio tipas `inline` **1**
* Vietinį taisyklių rinkinį dabar galima automatiškai įkelti iš naujo
* Atnaujintas fsnotify naudojimas **2**
* Pataisymai ir patobulinimai

**1**:

Naujasis [taisyklių rinkinio](/configuration/rule-set/) tipas inline, kuris taip pat tapo numatytuoju, leidžia rašyti taisykles be veiksmo tiesiogiai, nekuriant taisyklių rinkinio failo.

**2**:

sing-box dabar tinkamai naudoja fsnotify ir nenutraukia stebėjimo, kai stebimas failas pašalinamas arba iš naujo sukuriamas pervardijant kitą failą (pvz., komanda `mv`).

Tai taikoma visoms pakartotinį įkėlimą palaikančioms failų kelių parinktims, įskaitant `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ir `rule_set.path`.

#### 1.10.0-alpha.17

* Keletas chaotiškų pakeitimų **1**
* Pervardyti taisyklių elementai `rule_set_ipcidr_match_source` **2**
* Pridėtas DNS adresų filtravimo taisyklės elementas `rule_set_ip_cidr_accept_empty` **3**
* quic-go atnaujinta iki versijos v0.45.1
* Pataisymai ir patobulinimai

**1**:

Gali būti, kad kai kas neveiks. Prašome aktyviai pranešti apie šios versijos problemas.

**2**:

Maršrutizavimo ir DNS taisyklių elementai `rule_set_ipcidr_match_source` pervardyti į `rule_set_ip_cidr_match_source`. Senasis pavadinimas bus pašalintas iš sing-box 1.11.0.

**3**:

Žr. [DNS taisyklė](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Pridėtos `auto-route` ir `auto-redirect` tinkinimo parinktys **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ir [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Sujungti TUN adresų laukai **1**
* Automatiniam peradresavimui pridėtas maršrutų adresų rinkinių palaikymas **2**

**1**:

Žr. [Perkėlimas](/migration/#sujungti-tun-adresų-laukai-tun-address-fields-are-merged).

**2**:

Naujoji funkcija leis automatiškai įtraukti nurodytų taisyklių rinkinių paskirties IP adresų CIDR taisykles į užkardą.

Priklausomai nuo nustatymų, srautas į nurodytus arba nenurodytus paskirties adresus aplenks sing-box maršrutus. Tai pagerins našumą (pvz., maršrutizatorius ir toliau galės apdoroti tiesioginį srautą aparatinėmis priemonėmis).

Žr. [route_address_set](/configuration/inbound/tun/#route_address_set) ir [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Ištaisyta klaida, dėl kurios automatinio peradresavimo funkcija netinkamai sukonfigūruodavo nftables grandinę forward
* Pataisymai ir patobulinimai

### 1.9.3

* Pataisymai ir patobulinimai

#### 1.10.0-alpha.10

* Pataisymai ir patobulinimai

### 1.9.2

* Pataisymai ir patobulinimai

#### 1.10.0-alpha.8

* Nutrauktas go1.18 ir go1.19 palaikymas **1**
* quic-go atnaujinta iki versijos v0.45.0
* Atnaujintas Hysteria2 BBR perkrovos valdymas
* Pataisymai ir patobulinimai

**1**:

Dėl priežiūros sunkumų sing-box 1.10.0 kompiliuoti reikia bent Go 1.20.

### 1.9.1

* Pataisymai ir patobulinimai

#### 1.10.0-alpha.7

* Pataisymai ir patobulinimai

#### 1.10.0-alpha.5

* Patobulintas automatinis peradresavimas **1**

**1**:

Pridėtas nftables palaikymas ir DNS užklausų perėmimas.

Įeinantys TUN ryšiai su `auto_route` ir `auto_redirect` dabar tinkamai veikia maršrutizatoriuose **be papildomų veiksmų**.

#### 1.10.0-alpha.4

* Pataisytas automatinis peradresavimas **1**
* Patobulintas automatinis maršrutizavimas Linux sistemoje **2**

**1**:

Įeinantys TUN ryšiai su `auto_route` ir `auto_redirect` dabar tinkamai veikia maršrutizatoriuose.

**2**:

Įeinantys TUN ryšiai su `auto_route` ir `strict_route` dabar tinkamai veikia maršrutizatoriuose ir serveriuose, tačiau reikia atnaujinti [exclude_interface](/configuration/inbound/tun/#exclude_interface) naudojimą.

#### 1.10.0-alpha.2

* Automatinis peradresavimas perkeltas į TUN **1**
* Pataisymai ir patobulinimai

**1**:

Pridėtas Linux palaikymas.

Žr. [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* JSON konfigūracijoje leidžiamas kablelis po paskutinio elemento
* Android sistemoje pridėtas paprastas automatinis peradresavimas **1**
* Pridėtas BitTorrent protokolo atpažinimas **2**

**1**:

Ši funkcija leidžia naudoti įeinantį ryšį redirect sing-box Android programoje ir automatiškai sukonfigūruoja IPv4 TCP peradresavimą per su.

Tai galbūt palengvins simptomus kai kuriems obsesiniu kompulsiniu sutrikimu sergantiems žmonėms, manantiems, kad peradresavimas, palyginti su sistemos HTTP tarpiniu serveriu, padeda veiksmingai taupyti energiją.

Žr. [Peradresavimas](/configuration/inbound/redirect/).

**2**:

Žr. [Protokolo atpažinimas](/configuration/route/sniff/).

### 1.9.0

* Pataisymai ir patobulinimai

Svarbiausi pakeitimai nuo 1.8 versijos

* Pakeista `domain_suffix` veiksena **1**
* Atnaujintas `process_path` formatas Windows sistemoje **2**
* Pridėti DNS taisyklių elementai adresams filtruoti **3**
* Pridėtas DNS parinkčių `client-subnet` palaikymas **4**
* Pridėta galimybė talpykloje laikyti atmestus DNS atsakymus **5**
* Pridėtos platformos HTTP tarpinio serverio parinktys `bypass_domain` ir `search_domain` **6**
* DNS taisyklėse pridėtas trūkstamas elementas `rule_set_ipcidr_match_source` **7**
* Apdorojami Windows maitinimo būsenos įvykiai
* Jei `dns.independent_cache` išjungta, fake-ip DNS transporto talpykla visada išjungiama
* Patobulintas DNS atsakymų trumpinimas
* Atnaujintas Hysteria protokolas
* quic-go atnaujinta iki versijos v0.43.1
* gVisor atnaujinta iki versijos 20240422.0
* Sumažintas TunnelVision atakų poveikis **8**

**1**:

Žr. [Perkėlimas](/migration/#domain_suffix-veikimo-atnaujinimas-domain_suffix-behavior-update).

**2**:

Žr. [Perkėlimas](/migration/#process_path-formato-atnaujinimas-windows-sistemoje-process_path-format-update-on-windows).

**3**:

Naujoji DNS funkcija leidžia tiksliau parinkti Kinijos svetaines, kurios bus pasiekiamos tiesiogiai, pasinaudojant **DNS užklausų nutekėjimu**. Taikydami šį būdą nenaudokite nešifruoto vietinio DNS.

Žr. [Senieji adresų filtravimo laukai](/configuration/dns/rule#senieji-adresų-filtravimo-laukai-legacy-address-filter-fields).

Atnaujintas [kliento konfigūracijos pavyzdys](/manual/proxy/client#srauto-apėjimo-naudojimas-naudotojams-kinijoje-traffic-bypass-usage-for-chinese-users).

**4**:

Žr. [DNS](/configuration/dns), [DNS serveris](/configuration/dns/server) ir [DNS taisyklės](/configuration/dns/rule).

Kadangi naudojant šią funkciją `alpha.1` versijoje minėtu atveju DNS užklausos nebenuteka, atnaujintas [kliento konfigūracijos pavyzdys](/manual/proxy/client#srauto-apėjimo-naudojimas-naudotojams-kinijoje-traffic-bypass-usage-for-chinese-users).

**5**:

Naujoji funkcija leidžia saugoti [senųjų adresų filtravimo laukų](/configuration/dns/rule/#senieji-adresų-filtravimo-laukai-legacy-address-filter-fields) patikros rezultatus talpykloje, kol baigsis jų galiojimo laikas.

**6**:

Žr. įeinantį [TUN](/configuration/inbound/tun) ryšį.

**7**:

Žr. [DNS taisyklė](/configuration/dns/rule/).

**8**:

Žr. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Pataisymai ir patobulinimai

#### 1.9.0-rc.20

* Linux automatinio maršrutizavimo metu pirmenybė teikiama `*_route_address`
* Pataisytas `*_route_address` veikimas Darwin automatinio maršrutizavimo metu

#### 1.8.14

* Ištaisyta kritinė Hysteria2 vykdymo klaida
* Pataisymai ir patobulinimai

#### 1.9.0-rc.18

* EDNS0 kliento potinklio parinktyse dabar galima nurodyti savą priešdėlį
* Ištaisyta Hysteria2 strigtis
* Ištaisyta `store_rdrc` duomenų sugadinimo klaida
* quic-go atnaujinta iki versijos v0.43.1
* Pataisymai ir patobulinimai

#### 1.9.0-rc.16

* Sumažintas TunnelVision atakų poveikis **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Pataisymai ir patobulinimai

#### 1.8.13

* Pataisytas fake-ip adresų susiejimas
* Pataisymai ir patobulinimai

#### 1.9.0-rc.14

* Pataisymai ir patobulinimai

#### 1.9.0-rc.13

* Atnaujintas Hysteria protokolas
* quic-go atnaujinta iki versijos v0.43.0
* gVisor atnaujinta iki versijos 20240422.0
* Pataisymai ir patobulinimai

#### 1.8.12

* Dabar turime oficialias APT ir DNF saugyklas **1**
* Pataisytas QUIC protokolų paketų MTU
* Pataisymai ir patobulinimai

**1**:

Įtrauktos stabiliosios ir beta versijos. Žr. <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Pataisymai ir patobulinimai

#### 1.8.11

* Pataisymai ir patobulinimai

#### 1.8.10

* Pataisymai ir patobulinimai

#### 1.9.0-beta.17

* `quic-go` atnaujinta iki versijos v0.42.0
* Pataisymai ir patobulinimai

#### 1.9.0-beta.16

* Pataisymai ir patobulinimai

_„Apple“ laikinai sustabdė mūsų programos platinimą per „TestFlight“ (galbūt dėl per didelio beta versijų skaičiaus), todėl šiuo metu negalite prisijungti prie bandymo, įdiegti ar atnaujinti sing-box beta versijos. Prašome kantriai palaukti, kol klausimas bus išspręstas._

#### 1.9.0-beta.14

* gVisor atnaujinta iki versijos 20240212.0-65-g71212d503
* Pataisymai ir patobulinimai

#### 1.8.9

* Pataisymai ir patobulinimai

#### 1.8.8

* Pataisymai ir patobulinimai

#### 1.9.0-beta.7

* Pataisymai ir patobulinimai

#### 1.9.0-beta.6

* Pataisyti DNS taisyklių elementai adresams filtruoti **1**
* Ištaisyta klaida, dėl kurios išeinantis DNS ryšys grąžindavo neteisingus duomenis
* Pataisymai ir patobulinimai

**1**:

Ištaisyta klaida, dėl kurios tam tikromis aplinkybėmis DNS adresų filtravimo taisyklė būdavo nepagrįstai atmetama. Jei rezultatams išsaugoti įjungėte `store_rdrc`, vertėtų išvalyti talpyklos failą.

#### 1.8.7

* Pataisymai ir patobulinimai

#### 1.9.0-alpha.15

* Pataisymai ir patobulinimai

#### 1.9.0-alpha.14

* Patobulintas DNS atsakymų trumpinimas
* Pataisymai ir patobulinimai

#### 1.9.0-alpha.13

* Pataisymai ir patobulinimai

#### 1.8.6

* Pataisymai ir patobulinimai

#### 1.9.0-alpha.12

* Apdorojami Windows maitinimo būsenos įvykiai
* Jei `dns.independent_cache` išjungta, fake-ip DNS transporto talpykla visada išjungiama
* Pataisymai ir patobulinimai

#### 1.9.0-alpha.11

* DNS taisyklėse pridėtas trūkstamas elementas `rule_set_ipcidr_match_source` **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [DNS taisyklė](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Pridėtos platformos HTTP tarpinio serverio parinktys `bypass_domain` ir `search_domain` **1**
* Pataisymai ir patobulinimai

**1**:

Žr. įeinantį [TUN](/configuration/inbound/tun) ryšį.

#### 1.9.0-alpha.8

* Pridėta galimybė talpykloje laikyti atmestus DNS atsakymus **1**
* Pataisymai ir patobulinimai

**1**:

Naujoji funkcija leidžia saugoti [senųjų adresų filtravimo laukų](/configuration/dns/rule/#senieji-adresų-filtravimo-laukai-legacy-address-filter-fields) patikros rezultatus talpykloje, kol baigsis jų galiojimo laikas.

#### 1.9.0-alpha.7

* gVisor atnaujinta iki versijos 20240206.0
* Pataisymai ir patobulinimai

#### 1.9.0-alpha.6

* Pataisymai ir patobulinimai

#### 1.9.0-alpha.3

* `quic-go` atnaujinta iki versijos v0.41.0
* Pataisymai ir patobulinimai

#### 1.9.0-alpha.2

* Pridėtas DNS parinkčių `client-subnet` palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [DNS](/configuration/dns), [DNS serveris](/configuration/dns/server) ir [DNS taisyklės](/configuration/dns/rule).

Kadangi naudojant šią funkciją `alpha.1` versijoje minėtu atveju DNS užklausos nebenuteka, atnaujintas [kliento konfigūracijos pavyzdys](/manual/proxy/client#srauto-apėjimo-naudojimas-naudotojams-kinijoje-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Pakeista `domain_suffix` veiksena **1**
* Atnaujintas `process_path` formatas Windows sistemoje **2**
* Pridėti DNS taisyklių elementai adresams filtruoti **3**

**1**:

Žr. [Perkėlimas](/migration/#domain_suffix-veikimo-atnaujinimas-domain_suffix-behavior-update).

**2**:

Žr. [Perkėlimas](/migration/#process_path-formato-atnaujinimas-windows-sistemoje-process_path-format-update-on-windows).

**3**:

Naujoji DNS funkcija leidžia tiksliau parinkti Kinijos svetaines, kurios bus pasiekiamos tiesiogiai, pasinaudojant **DNS užklausų nutekėjimu**. Taikydami šį būdą nenaudokite nešifruoto vietinio DNS.

Žr. [Senieji adresų filtravimo laukai](/configuration/dns/rule#senieji-adresų-filtravimo-laukai-legacy-address-filter-fields).

Atnaujintas [kliento konfigūracijos pavyzdys](/manual/proxy/client#srauto-apėjimo-naudojimas-naudotojams-kinijoje-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Pataisymai ir patobulinimai

#### 1.8.4

* Pataisymai ir patobulinimai

#### 1.8.2

* Pataisymai ir patobulinimai

#### 1.8.1

* Pataisymai ir patobulinimai

### 1.8.0

* Pataisymai ir patobulinimai

Svarbiausi pakeitimai nuo 1.7 versijos

* Talpyklos failo nustatymai iš Clash API perkelti į atskiras parinktis **1**
* Pristatome [taisyklių rinkinius](/configuration/rule-set/) **2**
* Pridėtos komandos `sing-box geoip`, `sing-box geosite` ir `sing-box rule-set` **3**
* Leista įterpti logines taisykles vienas į kitas **4**
* `source_ip_is_private` ir `ip_is_private` dabar yra savarankiškos taisyklės **5**
* Į JSON iškodavimo klaidos pranešimą įtrauktas kontekstas **6**
* Atmetamos vidinės fake-ip užklausos **7**
* Pridėtas TUN ir WireGuard sistemos sąsajos GSO palaikymas **8**
* Išeinančiam URLTest ryšiui pridėta parinktis `idle_timeout` **9**
* Pridėtas paprastas grįžtamojo ryšio aptikimas
* Optimizuotas neveiklių ryšių atminties naudojimas
* uTLS atnaujinta iki versijos 1.5.4 **10**
* Atnaujintos priklausomybės **11**

**1**:

Žr. [Talpyklos failas](/configuration/experimental/cache-file/) ir [Perkėlimas](/migration/#podėlio-failo-perkėlimas-iš-clash-api-į-atskiras-parinktis-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Taisyklių rinkinys – savarankiška taisyklių grupė, kurią galima sukompiliuoti į dvejetainį failą, kad taisyklės būtų apdorojamos sparčiau. Palyginti su senaisiais GeoIP ir Geosite ištekliais, jis gali apimti daugiau taisyklių tipų, įkeliamas greičiau, naudoja mažiau atminties ir gali būti atnaujinamas automatiškai.

Žr. [Maršrutizavimas#rule_set](/configuration/route/#rule_set), [Maršrutizavimo taisyklė](/configuration/route/rule/), [DNS taisyklė](/configuration/dns/rule/), [Taisyklių rinkinys](/configuration/rule-set/), [Pirminis formatas](/configuration/rule-set/source-format/) ir [Taisyklė be veiksmo](/configuration/rule-set/headless-rule/).

Kaip perkelti GEO išteklius, žr. [GeoIP perkėlimas į taisyklių rinkinius](/migration/#geoip-perkėlimas-į-taisyklių-rinkinius-migrate-geoip-to-rule-sets) ir [Geosite perkėlimas į taisyklių rinkinius](/migration/#geosite-perkėlimas-į-taisyklių-rinkinius-migrate-geosite-to-rule-sets).

**3**:

Naujos komandos leidžia tvarkyti GeoIP, Geosite bei taisyklių rinkinių išteklius ir padeda perkelti GEO išteklius į taisyklių rinkinius.

**4**:

Maršrutizavimo ir DNS taisyklių bei naujosios taisyklės be veiksmo loginėse taisyklėse dabar galima įterpti kitas logines taisykles.

**5**:

GeoIP šalies `private` niekada nebuvo. Ši funkcija iš tiesų buvo įgyvendinta pačioje V2Ray. Kadangi GeoIP laikoma pasenusia, šią taisyklę padarėme savarankišką. Žr. [Perkėlimas](/migration/#geoip-perkėlimas-į-taisyklių-rinkinius-migrate-geoip-to-rule-sets).

**6**:

JSON analizės klaidų pranešimuose dabar bus nurodomas kelias iki dabartinio rakto. Veikia tik sukompiliavus su Go 1.21 arba naujesne versija.

**7**:

Visos vidinės DNS užklausos dabar praleidžia DNS taisykles, kurių `server` tipas yra `fakeip`. Numatytasis DNS serveris nebegali būti `fakeip`.

Šiuo pakeitimu sąmoningai atsisakoma netinkamo naudojimo atvejų palaikymo. Paprastai jokių veiksmų imtis nereikia.

**8**:

Žr. įeinantį [TUN](/configuration/inbound/tun/) ryšį ir išeinantį [WireGuard](/configuration/outbound/wireguard/) ryšį.

**9**:

Kai URLTest tam tikrą laiką nenaudojamas, suplanuotos delsos patikros pristabdomos.

**10**:

Pridėta keletas naujų [atspaudų](/configuration/shared/tls#utls). Be to, nuo šio leidimo uTLS reikia bent Go 1.20.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ir `wireguard-go` atnaujinti iki naujausių versijų, `quic-go` – iki `0.40.1`, o `gvisor` – iki `20231204.0`

#### 1.8.0-rc.11

* Pataisymai ir patobulinimai

#### 1.7.8

* Pataisymai ir patobulinimai

#### 1.8.0-rc.10

* Pataisymai ir patobulinimai

#### 1.7.7

* Pataisyta V2Ray transporto lauko `path` patikra **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [V2Ray transportas](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Pataisymai ir patobulinimai

#### 1.8.0-rc.3

* Pataisyta V2Ray transporto lauko `path` patikra **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [V2Ray transportas](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Pataisymai ir patobulinimai

#### 1.8.0-rc.1

* Pataisymai ir patobulinimai

#### 1.8.0-beta.9

* Pridėtas paprastas grįžtamojo ryšio aptikimas
* Pataisymai ir patobulinimai

#### 1.7.5

* Pataisymai ir patobulinimai

#### 1.8.0-alpha.17

* Pridėtas TUN ir WireGuard sistemos sąsajos GSO palaikymas **1**
* uTLS atnaujinta iki versijos 1.5.4 **2**
* Atnaujintos priklausomybės **3**
* Pataisymai ir patobulinimai

**1**:

Žr. įeinantį [TUN](/configuration/inbound/tun/) ryšį ir išeinantį [WireGuard](/configuration/outbound/wireguard/) ryšį.

**2**:

Pridėta keletas naujų [atspaudų](/configuration/shared/tls#utls). Be to, nuo šio leidimo uTLS reikia bent Go 1.20.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ir `wireguard-go` atnaujinti iki naujausių versijų, o `gvisor` – iki `20231204.0`

Kai kas gali nustoti veikti. Sėkmės!

#### 1.7.4

* Pataisymai ir patobulinimai

_Dėl ilgo laukimo šią versiją išleidžiame nesulaukę „Apple App Store“ patvirtinimo, todėl naujiniai „Apple“ platformoms vėluos._

#### 1.8.0-alpha.16

* Pataisymai ir patobulinimai

#### 1.8.0-alpha.15

* Keletas chaotiškų pakeitimų **1**
* Pataisymai ir patobulinimai

**1**:

Pakeitimas skirtas neveiklių ryšių atminties naudojimui optimizuoti ir gali turėti įtakos toliau išvardytiems protokolams.

| Protokolas | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP tarpinis serveris | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksavimas | ✗ | ✓ |
| Paprastas TLS (Trojan/VLESS be papildomų subprotokolų) | ✓ | /                |
| Kiti protokolai | ✗ | ✗ |

Kartu gali nustoti veikti bet kuri esama funkcija, todėl prašome aktyviai pranešti apie šios versijos problemas.

#### 1.8.0-alpha.13

* Pataisymai ir patobulinimai

#### 1.8.0-alpha.10

* Išeinančiam URLTest ryšiui pridėta parinktis `idle_timeout` **1**
* Pataisymai ir patobulinimai

**1**:

Kai URLTest tam tikrą laiką nenaudojamas, suplanuotos delsos patikros pristabdomos.

#### 1.7.2

* Pataisymai ir patobulinimai

#### 1.8.0-alpha.8

* Į JSON iškodavimo klaidos pranešimą įtrauktas kontekstas **1**
* Atmetamos vidinės fake-ip užklausos **2**
* Pataisymai ir patobulinimai

**1**:

JSON analizės klaidų pranešimuose dabar bus nurodomas kelias iki dabartinio rakto. Veikia tik sukompiliavus su Go 1.21 arba naujesne versija.

**2**:

Visos vidinės DNS užklausos dabar praleidžia DNS taisykles, kurių `server` tipas yra `fakeip`. Numatytasis DNS serveris nebegali būti `fakeip`.

Šiuo pakeitimu sąmoningai atsisakoma netinkamo naudojimo atvejų palaikymo. Paprastai jokių veiksmų imtis nereikia.

#### 1.8.0-alpha.7

* Pataisymai ir patobulinimai

#### 1.7.1

* Pataisymai ir patobulinimai

#### 1.8.0-alpha.6

* Pataisyta taisyklių rinkinių tikrinimo logika **1**
* Pataisymai ir patobulinimai

**1**:

Dabar galima laikyti, kad elemento `rule_set` taisyklės logiškai sujungiamos su taisyklių rinkinius naudojančia taisykle, užuot visais atvejais taikius loginę operaciją IR.

#### 1.8.0-alpha.5

* Taisyklių rinkiniai inicijuojami lygiagrečiai
* `source_ip_is_private` ir `ip_is_private` dabar yra savarankiškos taisyklės **1**

**1**:

GeoIP šalies `private` niekada nebuvo. Ši funkcija iš tiesų buvo įgyvendinta pačioje V2Ray. Kadangi GeoIP laikoma pasenusia, šią taisyklę padarėme savarankišką. Žr. [Perkėlimas](/migration/#geoip-perkėlimas-į-taisyklių-rinkinius-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Talpyklos failo nustatymai iš Clash API perkelti į atskiras parinktis **1**
* Pristatome [taisyklių rinkinius](/configuration/rule-set/) **2**
* Pridėtos komandos `sing-box geoip`, `sing-box geosite` ir `sing-box rule-set` **3**
* Leista įterpti logines taisykles vienas į kitas **4**

**1**:

Žr. [Talpyklos failas](/configuration/experimental/cache-file/) ir [Perkėlimas](/migration/#podėlio-failo-perkėlimas-iš-clash-api-į-atskiras-parinktis-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Taisyklių rinkinys – savarankiška taisyklių grupė, kurią galima sukompiliuoti į dvejetainį failą, kad taisyklės būtų apdorojamos sparčiau. Palyginti su senaisiais GeoIP ir Geosite ištekliais, jis gali apimti daugiau taisyklių tipų, įkeliamas greičiau, naudoja mažiau atminties ir gali būti atnaujinamas automatiškai.

Žr. [Maršrutizavimas#rule_set](/configuration/route/#rule_set), [Maršrutizavimo taisyklė](/configuration/route/rule/), [DNS taisyklė](/configuration/dns/rule/), [Taisyklių rinkinys](/configuration/rule-set/), [Pirminis formatas](/configuration/rule-set/source-format/) ir [Taisyklė be veiksmo](/configuration/rule-set/headless-rule/).

Kaip perkelti GEO išteklius, žr. [GeoIP perkėlimas į taisyklių rinkinius](/migration/#geoip-perkėlimas-į-taisyklių-rinkinius-migrate-geoip-to-rule-sets) ir [Geosite perkėlimas į taisyklių rinkinius](/migration/#geosite-perkėlimas-į-taisyklių-rinkinius-migrate-geosite-to-rule-sets).

**3**:

Naujos komandos leidžia tvarkyti GeoIP, Geosite bei taisyklių rinkinių išteklius ir padeda perkelti GEO išteklius į taisyklių rinkinius.

**4**:

Maršrutizavimo ir DNS taisyklių bei naujosios taisyklės be veiksmo loginėse taisyklėse dabar galima įterpti kitas logines taisykles.

### 1.7.0

* Pataisymai ir patobulinimai

Svarbiausi pakeitimai nuo 1.6 versijos

* Įeinančiam TUN ryšiui pridėta [galimybė neįtraukti maršrutų](/configuration/inbound/tun/)
* Pridėta [įeinančio ryšio klausymosi parinktis](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Pridėtas [V2Ray HTTPUpgrade transporto](/configuration/shared/v2ray-transport/#httpupgrade) palaikymas **2**
* Multipleksavimo ir UoT serveris perkeltas į įeinančius ryšius **3**
* Multipleksavimui pridėtas TCP Brutal palaikymas **4**
* Pridėtos maršrutizavimo ir DNS taisyklės `wifi_ssid` ir `wifi_bssid` **5**
* quic-go atnaujinta iki versijos v0.40.0
* gVisor atnaujinta iki versijos 20231113.0

**1**:

Įjungus šią parinktį, atsakant į tarpiniam serveriui skirtas UDP užklausas, kurių paskirties adresas yra domeno vardas, siunčiamas pradinis paketo adresas vietoj su juo susieto domeno vardo.

Ši parinktis skirta suderinamumui su klientais, kurie negali priimti UDP paketų su domenų vardais adresų laukuose, pvz., Surge.

**2**:

Pristatyta V2Ray 5.10.0 versijoje.

Naujasis HTTPUpgrade transportas našesnis už WebSocket ir geriau tinka piktnaudžiauti CDN.

**3**:

Nuo 1.7.0 versijos multipleksavimas pagal numatytuosius nustatymus nebeįjungtas. Jį reikia aiškiai įjungti įeinančio ryšio parinktyse.

**4**

TCP pritaikytas Hysteria Brutal perkrovos valdymo algoritmas. Linux serveryje reikia įdiegti branduolio modulį. Išsamiau žr. [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Palaikoma tik Android ir „Apple“ platformų grafinėse programose.

#### 1.7.0-rc.3

* Pataisymai ir patobulinimai

#### 1.6.7

* Atskiroje macOS grafinėje programoje pridėtas mygtukas SystemExtension pašalinti
* Įeinantiems TUIC ir Hysteria2 ryšiams atkurtas trūkstamas UDP naudotojo kontekstas
* Pataisymai ir patobulinimai

#### 1.7.0-rc.2

* Įeinantiems TUIC ir Hysteria2 ryšiams atkurtas trūkstamas UDP naudotojo kontekstas
* Atskiroje macOS grafinėje programoje pridėtas mygtukas SystemExtension pašalinti

#### 1.6.6

* Pataisymai ir patobulinimai

#### 1.7.0-rc.1

* Pataisymai ir patobulinimai

#### 1.7.0-beta.5

* gVisor atnaujinta iki versijos 20231113.0
* Pataisymai ir patobulinimai

#### 1.7.0-beta.4

* Pridėtos maršrutizavimo ir DNS taisyklės `wifi_ssid` ir `wifi_bssid` **1**
* Pataisymai ir patobulinimai

**1**:

Palaikoma tik Android ir „Apple“ platformų grafinėse programose.

#### 1.7.0-beta.3

* Ištaisyta klaida, dėl kurios būdavo netinkamai pakeičiama nulinė TTL reikšmė
* Pataisymai ir patobulinimai

#### 1.6.5

* Ištaisyta strigtis nepavykus autentifikuoti įeinančio TUIC ryšio
* Pataisymai ir patobulinimai

#### 1.7.0-beta.2

* Ištaisyta strigtis nepavykus autentifikuoti įeinančio TUIC ryšio
* quic-go atnaujinta iki versijos v0.40.0
* Pataisymai ir patobulinimai

#### 1.6.4

* Pataisymai ir patobulinimai

#### 1.7.0-beta.1

* Pataisymai ir patobulinimai

#### 1.6.3

* Pataisytas automatinis profilių naujinimas iOS ir Android sistemose
* Pataisymai ir patobulinimai

#### 1.7.0-alpha.11

* Pataisytas automatinis profilių naujinimas iOS ir Android sistemose
* Pataisymai ir patobulinimai

#### 1.7.0-alpha.10

* Ištaisyta klaida, dėl kurios tcp-brutal neveikė su TLS
* Ištaisyta klaida, dėl kurios Android programa kartais neužsidarydavo
* Pataisymai ir patobulinimai

#### 1.6.2

* Pataisymai ir patobulinimai

#### 1.6.1

* Mūsų [Android programa](/clients/android/) dabar pasiekiama „Google Play“ parduotuvėje ▶️
* Pataisymai ir patobulinimai

#### 1.7.0-alpha.6

* Pataisymai ir patobulinimai

#### 1.7.0-alpha.4

* Multipleksavimo ir UoT serveris perkeltas į įeinančius ryšius **1**
* Multipleksavimui pridėtas TCP Brutal palaikymas **2**

**1**:

Nuo 1.7.0 versijos multipleksavimas pagal numatytuosius nustatymus nebeįjungtas. Jį reikia aiškiai įjungti įeinančio ryšio parinktyse.

**2**

TCP pritaikytas Hysteria Brutal perkrovos valdymo algoritmas. Linux serveryje reikia įdiegti branduolio modulį. Išsamiau žr. [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Pridėtas [V2Ray HTTPUpgrade transporto](/configuration/shared/v2ray-transport/#httpupgrade) palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Pristatyta V2Ray 5.10.0 versijoje.

Naujasis HTTPUpgrade transportas našesnis už WebSocket ir geriau tinka piktnaudžiauti CDN.

### 1.6.0

* Pataisymai ir patobulinimai

Svarbiausi pakeitimai nuo 1.5 versijos

* Mūsų [„Apple tvOS“ programa](/clients/apple/) dabar pasiekiama „App Store“ 🍎
* Atnaujintas TUIC ir Hysteria2 BBR perkrovos valdymas **1**
* Atnaujintas Hysteria2 Brutal perkrovos valdymas
* Hysteria2 pridėta parinktis `brutal_debug`
* Atnaujintas senasis Hysteria protokolas **2**
* Pridėta komanda savarankiškai pasirašomo TLS sertifikato raktų porai generuoti
* Kaip sutarta, pašalintos [pasenusios funkcijos](/deprecated/)

**1**:

Nė viena esama Go kalba parašyta BBR perkrovos valdymo realizacija nebuvo peržiūrėta ar patikrinta vienetų testais. Šiuo naujiniu siekiama ištaisyti ankstesnės realizacijos daugkartinio siuntimo trūkumus. Gali atsirasti naujų problemų.

**2**

Pasitarus su pradiniu autoriumi, senojo protokolo (Hysteria 1) Brutal perkrovos valdymo ir QUIC protokolo parametrai suderinti su Hysteria 2

#### 1.7.0-alpha.2

* Ištaisytos 1.7.0-alpha.1 versijoje atsiradusios klaidos

#### 1.7.0-alpha.1

* Įeinančiam TUN ryšiui pridėta [galimybė neįtraukti maršrutų](/configuration/inbound/tun/)
* Pridėta [įeinančio ryšio klausymosi parinktis](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Pataisymai ir patobulinimai

**1**:

Įjungus šią parinktį, atsakant į tarpiniam serveriui skirtas UDP užklausas, kurių paskirties adresas yra domeno vardas, siunčiamas pradinis paketo adresas vietoj su juo susieto domeno vardo.

Ši parinktis skirta suderinamumui su klientais, kurie negali priimti UDP paketų su domenų vardais adresų laukuose, pvz., Surge.

#### 1.5.5

* Pataisytas IPv6 `auto_route` veikimas Linux sistemoje **1**
* Pridėti leidimai senesnėms Windows ir macOS sistemoms **2**
* Pataisymai ir patobulinimai

**1**:

Kai `auto_route` įjungta, o `strict_route` išjungta, įrenginį dabar galima pasiekti iš išorinių IPv6 adresų.

**2**:

Sukompiliuota naudojant Go 1.20 – paskutinę versiją, veikiančią Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra ir 10.14 Mojave sistemose.

#### 1.6.0-rc.4

* Pataisymai ir patobulinimai

#### 1.6.0-rc.1

* Pridėti leidimai senesnėms Windows ir macOS sistemoms **1**
* Pataisymai ir patobulinimai

**1**:

Sukompiliuota naudojant Go 1.20 – paskutinę versiją, veikiančią Windows 7, Windows 8, Windows Server 2008, Windows Server 2012, macOS 10.13 High Sierra ir 10.14 Mojave sistemose.

#### 1.6.0-beta.4

* Pataisytas IPv6 `auto_route` veikimas Linux sistemoje **1**
* Pataisymai ir patobulinimai

**1**:

Kai `auto_route` įjungta, o `strict_route` išjungta, įrenginį dabar galima pasiekti iš išorinių IPv6 adresų.

#### 1.5.4

* Ištaisyta Clash talpyklos strigtis arm32 įrenginiuose
* Pataisymai ir patobulinimai

#### 1.6.0-beta.3

* Atnaujintas senasis Hysteria protokolas **1**
* Pataisymai ir patobulinimai

**1**

Pasitarus su pradiniu autoriumi, senojo protokolo (Hysteria 1) Brutal perkrovos valdymo ir QUIC protokolo parametrai suderinti su Hysteria 2

#### 1.6.0-beta.2

* Pridėta komanda savarankiškai pasirašomo TLS sertifikato raktų porai generuoti
* Atnaujintas Hysteria2 Brutal perkrovos valdymas
* Ištaisyta Clash talpyklos strigtis arm32 įrenginiuose
* golang.org/x/net atnaujinta iki versijos v0.17.0
* Pataisymai ir patobulinimai

#### 1.6.0-beta.3

* Atnaujintas senasis Hysteria protokolas **1**
* Pataisymai ir patobulinimai

**1**

Pasitarus su pradiniu autoriumi, senojo protokolo (Hysteria 1) Brutal perkrovos valdymo ir QUIC protokolo parametrai suderinti su Hysteria 2

#### 1.6.0-beta.2

* Pridėta komanda savarankiškai pasirašomo TLS sertifikato raktų porai generuoti
* Atnaujintas Hysteria2 Brutal perkrovos valdymas
* Ištaisyta Clash talpyklos strigtis arm32 įrenginiuose
* golang.org/x/net atnaujinta iki versijos v0.17.0
* Pataisymai ir patobulinimai

#### 1.5.3

* Išspręstos suderinamumo su Android 14 problemos
* Pataisymai ir patobulinimai

#### 1.6.0-beta.1

* Pataisymai ir patobulinimai

#### 1.6.0-alpha.5

* Išspręstos suderinamumo su Android 14 problemos
* Atnaujintas TUIC ir Hysteria2 BBR perkrovos valdymas **1**
* Pataisymai ir patobulinimai

**1**:

Nė viena esama Go kalba parašyta BBR perkrovos valdymo realizacija nebuvo peržiūrėta ar patikrinta vienetų testais. Šiuo naujiniu siekiama pašalinti atminties nuotėkį naujojoje realizacijoje, pristatytoje 1.6.0-alpha.1 versijoje. Gali atsirasti naujų problemų.

#### 1.6.0-alpha.4

* Hysteria2 pridėta parinktis `brutal_debug`
* Pataisymai ir patobulinimai

#### 1.5.2

* Mūsų [„Apple tvOS“ programa](/clients/apple/) dabar pasiekiama „App Store“ 🍎
* Pataisymai ir patobulinimai

#### 1.6.0-alpha.3

* Pataisymai ir patobulinimai

#### 1.6.0-alpha.2

* Pataisymai ir patobulinimai

#### 1.5.1

* Pataisymai ir patobulinimai

#### 1.6.0-alpha.1

* Atnaujintas TUIC ir Hysteria2 BBR perkrovos valdymas **1**
* quic-go atnaujinta iki versijos v0.39.0
* gVisor atnaujinta iki versijos 20230814.0
* Kaip sutarta, pašalintos [pasenusios funkcijos](/deprecated/)
* Pataisymai ir patobulinimai

**1**:

Nė viena esama Go kalba parašyta BBR perkrovos valdymo realizacija nebuvo peržiūrėta ar patikrinta vienetų testais. Šiuo naujiniu siekiama ištaisyti ankstesnės realizacijos daugkartinio siuntimo trūkumus. Gali atsirasti naujų problemų.

### 1.5.0

* Pataisymai ir patobulinimai

Svarbiausi pakeitimai nuo 1.4 versijos

* Pridėtas TLS [ECH serverio](/configuration/shared/tls/) palaikymas
* Patobulinta TLS ECH kliento konfigūracija
* Pridėta TLS ECH raktų porų generavimo priemonė **1**
* QUIC pagrįstiems protokolams pridėtas TLS ECH palaikymas **2**
* Įeinančio HTTP ryšio parinktis `set_system_proxy` dabar palaiko KDE
* Pridėtas Hysteria2 protokolo palaikymas **3**
* Išeinantiems `Selector` ir `URLTest` ryšiams pridėta parinktis `interrupt_exist_connections` **4**
* ACME TLS sertifikatų išdavėjui pridėtas DNS01 patikros palaikymas **5**
* Pridėta komanda `merge` **6**
* Pažymėtos [pasenusios funkcijos](/deprecated/)

**1**:

Komanda `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Palaikomi visi įeinantys ir išeinantys ryšiai, įskaitant `Naiveproxy`, `Hysteria[/2]`, `TUIC` ir `V2ray QUIC transport`.

**3**:

Žr. [Įeinantis Hysteria2 ryšys](/configuration/inbound/hysteria2/) ir [Išeinantis Hysteria2 ryšys](/configuration/outbound/hysteria2/)

Protokolo aprašą rasite adresu [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Pasikeitus pasirinktam išeinančiam ryšiui, nutraukiami esami ryšiai.

Šis nustatymas taikomas tik įeinantiems ryšiams. Vidiniai ryšiai visada nutraukiami.

**5**:

Palaikomi tik `Alibaba Cloud DNS` ir `Cloudflare`. Žr. [ACME laukai](/configuration/shared/tls#acme-laukai-acme-fields) ir [DNS01 patikros laukai](/configuration/shared/dns01_challenge/).

**6**:

Ši komanda taip pat apdoroja konfigūracijos faile nurodytus kelius iki išteklių, pvz., TLS sertifikatų ar SSH privačiųjų raktų, ir tuos išteklius tiesiogiai įterpia į konfigūraciją vietoj kelių.

#### 1.5.0-rc.6

* Pataisymai ir patobulinimai

#### 1.4.6

* Pataisymai ir patobulinimai

#### 1.5.0-rc.5

* Pašalinta įeinančio SOCKS5 ryšio spraga, atsiradusi dėl netinkamo autentifikavimo
* Pataisymai ir patobulinimai

**Saugumo pranešimas**

Šiuo naujiniu pašalinta sing-box įeinančio SOCKS ryšio spraga, atsiradusi dėl netinkamo autentifikavimo. Ji leidžia užpuolikui specialiai parengtomis užklausomis apeiti naudotojo autentifikavimą. Visiems, kurių SOCKS serveriai su naudotojų autentifikavimu pasiekiami nesaugioje aplinkoje, rekomenduojame nedelsiant atnaujinti programą.

#### 1.4.5

* Pašalinta įeinančio SOCKS5 ryšio spraga, atsiradusi dėl netinkamo autentifikavimo
* Pataisymai ir patobulinimai

**Saugumo pranešimas**

Šiuo naujiniu pašalinta sing-box įeinančio SOCKS ryšio spraga, atsiradusi dėl netinkamo autentifikavimo. Ji leidžia užpuolikui specialiai parengtomis užklausomis apeiti naudotojo autentifikavimą. Visiems, kurių SOCKS serveriai su naudotojų autentifikavimu pasiekiami nesaugioje aplinkoje, rekomenduojame nedelsiant atnaujinti programą.

#### 1.5.0-rc.3

* Pataisymai ir patobulinimai

#### 1.5.0-beta.12

* Pridėta komanda `merge` **1**
* Pataisymai ir patobulinimai

**1**:

Ši komanda taip pat apdoroja konfigūracijos faile nurodytus kelius iki išteklių, pvz., TLS sertifikatų ar SSH privačiųjų raktų, ir tuos išteklius tiesiogiai įterpia į konfigūraciją vietoj kelių.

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

* ACME TLS sertifikatų išdavėjui pridėtas DNS01 patikros palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Palaikomi tik `Alibaba Cloud DNS` ir `Cloudflare`. Žr. [ACME laukai](/configuration/shared/tls#acme-laukai-acme-fields) ir [DNS01 patikros laukai](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Išeinantiems `Selector` ir `URLTest` ryšiams pridėta parinktis `interrupt_exist_connections` **1**
* Pataisymai ir patobulinimai

**1**:

Pasikeitus pasirinktam išeinančiam ryšiui, nutraukiami esami ryšiai.

Šis nustatymas taikomas tik įeinantiems ryšiams. Vidiniai ryšiai visada nutraukiami.

#### 1.4.3

* Pataisymai ir patobulinimai

#### 1.5.0-beta.8

* Pataisymai ir patobulinimai

#### 1.4.2

* Pataisymai ir patobulinimai

#### 1.5.0-beta.6

* Išspręstos suderinamumo su oficialiu Hysteria2 serveriu ir klientu problemos
* Pataisymai ir patobulinimai
* Pažymėtos [pasenusios funkcijos](/deprecated/)

#### 1.5.0-beta.3

* Pataisymai ir patobulinimai
* Atnaujinta Hysteria2 dokumentacija **1**

**1**:

Pridėtos pastabos apie suderinamumo su oficialiu Hysteria2 serveriu ir klientu problemas, kai naudojama `fastOpen=false` arba UDP MTU yra 1200 ar didesnis.

#### 1.5.0-beta.2

* Pridėtas Hysteria2 protokolo palaikymas **1**
* Pataisymai ir patobulinimai

**1**:

Žr. [Įeinantis Hysteria2 ryšys](/configuration/inbound/hysteria2/) ir [Išeinantis Hysteria2 ryšys](/configuration/outbound/hysteria2/)

Protokolo aprašą rasite adresu [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Pridėtas TLS [ECH serverio](/configuration/shared/tls/) palaikymas
* Patobulinta TLS ECH kliento konfigūracija
* Pridėta TLS ECH raktų porų generavimo priemonė **1**
* QUIC pagrįstiems protokolams pridėtas TLS ECH palaikymas **2**
* Įeinančio HTTP ryšio parinktis `set_system_proxy` dabar palaiko KDE

**1**:

Komanda `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Palaikomi visi įeinantys ir išeinantys ryšiai, įskaitant `Naiveproxy`, `Hysteria`, `TUIC` ir `V2ray QUIC transport`.

#### 1.4.1

* Pataisymai ir patobulinimai

### 1.4.0

* Ištaisytos klaidos ir atnaujintos priklausomybės

Svarbiausi pakeitimai nuo 1.3 versijos

* Pridėtas TUIC palaikymas **1**
* TUIC klientui pridėta parinktis `udp_over_stream` **2**
* Pridėtas MultiPath TCP palaikymas **3**
* Įeinančiam TUN ryšiui pridėtos parinktys `include_interface` ir `exclude_interface`
* Kai nėra tinklo arba įrenginys neveiklus, periodinės užduotys pristabdomos
* Patobulintos Android ir „Apple“ platformų programos

*1*:

Žr. [Įeinantis TUIC ryšys](/configuration/inbound/tuic/) ir [Išeinantis TUIC ryšys](/configuration/outbound/tuic/)

**2**:

Tai TUIC pritaikyta [UDP perdavimo per TCP protokolo](/configuration/shared/udp-over-tcp/) versija, leidžianti persiųsti UDP duomenis QUIC srautais. Pats TUIC tokio režimo neturi. Kadangi tai papildomas protokolas, serveryje reikės naudoti sing-box arba kitą su šiuo protokolu suderinamą programą.

Įprastai persiunčiant UDP duomenis per tarpinį serverį šis režimas naudos neduoda. Jį reikėtų taikyti tik srautiniams UDP duomenims (daugiausia QUIC srautams) persiųsti.

*3*:

sing-box turi būti sukompiliuota naudojant Go 1.21.

#### 1.4.0-rc.3

* Pataisymai ir patobulinimai

#### 1.4.0-rc.2

* Pataisymai ir patobulinimai

#### 1.4.0-rc.1

* Pataisytas TUIC UDP veikimas

#### 1.4.0-beta.6

* TUIC klientui pridėta parinktis `udp_over_stream` **1**
* Įeinančiam TUN ryšiui pridėtos parinktys `include_interface` ir `exclude_interface`
* Pataisymai ir patobulinimai

**1**:

Tai TUIC pritaikyta [UDP perdavimo per TCP protokolo](/configuration/shared/udp-over-tcp/) versija, leidžianti persiųsti UDP duomenis QUIC srautais. Pats TUIC tokio režimo neturi. Kadangi tai papildomas protokolas, serveryje reikės naudoti sing-box arba kitą su šiuo protokolu suderinamą programą.

Įprastai persiunčiant UDP duomenis per tarpinį serverį šis režimas naudos neduoda. Jį reikėtų taikyti tik srautiniams UDP duomenims (daugiausia QUIC srautams) persiųsti.

#### 1.4.0-beta.5

* Pataisymai ir patobulinimai

#### 1.4.0-beta.4

* Grafinėse programose išsaugoma grupių išskleidimo būsena
* Pataisymai ir patobulinimai

#### 1.4.0-beta.3

* Pataisymai ir patobulinimai

#### 1.4.0-beta.2

* Pridėtas MultiPath TCP palaikymas **1**
* Dėl pirminio projekto pakeitimų nutrauktas QUIC palaikymas naudojant Go 1.18 ir 1.19
* Pataisymai ir patobulinimai

*1*:

sing-box turi būti sukompiliuota naudojant Go 1.21.

#### 1.4.0-beta.1

* Pridėtas TUIC palaikymas **1**
* Kai nėra tinklo arba įrenginys neveiklus, periodinės užduotys pristabdomos
* Pataisymai ir patobulinimai

*1*:

Žr. [Įeinantis TUIC ryšys](/configuration/inbound/tuic/) ir [Išeinantis TUIC ryšys](/configuration/outbound/tuic/)

#### 1.3.6

* Pataisymai ir patobulinimai

#### 1.3.5

* Pataisymai ir patobulinimai
* Pristatome savo [Apple tvOS](/clients/apple/) programas **1**
* Android programoje pridėta galimybė parinkti tarpinį serverį atskiroms programoms ir reaguoti į programų diegimą bei naujinimą
* Android, iOS ir macOS programose pridėta galimybė dalytis profiliais

**1**:

Kadangi programai reikia tvOS 17, kol kas jos negalima pateikti „App Store“. Ją galima atsisiųsti tik per „TestFlight“.

#### 1.3.4

* Pataisymai ir patobulinimai
* Dabar mus rasite parduotuvėje [App Store](https://apps.apple.com/us/app/sing-box/id6451272673). Kaip visada, nemokamai! Atkreipkite dėmesį, kad dėl griežtesnės ir ilgesnės peržiūros parduotuvėje versijos pasirodys vėliau.
* Sukūrėme atskirą macOS programos versiją (pradinis programos plėtinys priklauso nuo platinimo per „App Store“). Ją galite atsisiųsti iš leidimo failų, pasirinkę SFM-version-universal.zip.

#### 1.3.3

* Pataisymai ir patobulinimai

#### 1.3.1-rc.1

* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3.1-beta.3

* Pristatome savo [naująsias iOS](/clients/apple/) ir [macOS](/clients/apple/) programas **1**
* Pataisymai ir patobulinimai

**1**:

Senoji „TestFlight“ nuoroda ir programa nebegalioja.

#### 1.3.1-beta.2

* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3.1-beta.1

* Pataisymai ir patobulinimai

### 1.3.0

* Ištaisytos klaidos ir atnaujintos priklausomybės

Svarbiausi pakeitimai nuo 1.2 versijos

* Pridėtas [FakeIP](/configuration/dns/fakeip/) palaikymas **1**
* Patobulintas multipleksavimas **2**
* Pridėtas [atvirkštinio DNS susiejimo](/configuration/dns#reverse_mapping) palaikymas
* Pridėtas DNS taisyklės veiksmas `rewrite_ttl`
* Pridėta Clash API parinktis `store_fakeip`
* Išeinančiam [WireGuard](/configuration/outbound/wireguard#peers) ryšiui pridėtas kelių partnerių palaikymas
* Pridėtas grįžtamojo ryšio aptikimas
* Clash API dabar suderinama su Clash.Meta API
* Jei nurodytas Clash katalogas `external_ui` tuščias, pagal numatytuosius nustatymus atsisiunčiama Yacd-meta
* Išeinančiam HTTP ryšiui pridėtos kelio ir antraščių parinktys
* Pasikeitus tinklui pakartojama URLTest patikra
* Pataisytas TUN protokolų stekas `system` iOS sistemoje
* Pataisytas tinklo stebėjimas Android ir iOS sistemose
* Atnaujinti VLESS ir XUDP protokolai
* splice dabar veikia su srauto statistikos sistemomis, pvz., Clash API
* Gerokai sumažintas neveiklių ryšių naudojamos atminties kiekis
* Patobulintas DNS atsakymų kaupimas talpykloje
* Pridėta DNS [parinktis](/configuration/dns#independent_cache) `independent_cache`
* Iš naujo įgyvendintas Shadowsocks klientas
* Išeinančiam VLESS ryšiui pridėtas multipleksavimo palaikymas
* Automatiškai pridedamos Windows užkardos taisyklės, reikalingos TUN protokolų stekui system veikti
* Pataisytas TLS 1.2 palaikymas ShadowTLS kliente
* Pridėta Clash talpyklos failo [parinktis](/configuration/experimental/cache-file/#cache_id) `cache_id`
* Pataisytas DNS transportas `local` Android sistemoje

*1*:

Daugiau informacijos rasite [DUK](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Pridėtas naujas multipleksavimo protokolas `h2mux` ir multipleksavimo parinktis `padding`. Žr. [Multipleksavimas](/configuration/shared/multiplex/).

#### 1.3-rc2

* Pataisytas DNS transportas `local` Android sistemoje
* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3-rc1

* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3-beta14

* Pataisymai ir patobulinimai

#### 1.3-beta13

* Pataisytas fakeip domenų vardų nustatymas  **1**
* L3 maršrutizavimas laikomas pasenusiu
* Ištaisytos klaidos ir atnaujintos priklausomybės

**1**:

Jei ryšio paskirties adresas gautas iš fakeip, DNS taisyklės, kurių serverio tipas yra fakeip, bus praleidžiamos.

#### 1.3-beta12

* Automatiškai pridedamos Windows užkardos taisyklės, reikalingos TUN protokolų stekui system veikti
* Pataisytas TLS 1.2 palaikymas ShadowTLS kliente
* Pridėta Clash talpyklos failo [parinktis](/configuration/experimental/cache-file/#cache_id) `cache_id`
* Pataisymai ir patobulinimai

#### 1.3-beta11

* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3-beta10

* Patobulintas tiesioginis kopijavimas **1**
* Patobulintas DNS atsakymų kaupimas talpykloje
* Pridėta DNS [parinktis](/configuration/dns#independent_cache) `independent_cache`
* Iš naujo įgyvendintas Shadowsocks klientas **2**
* Išeinančiam VLESS ryšiui pridėtas multipleksavimo palaikymas
* WireGuard gVisor TCP ryšiams įjungtas TCP ryšio palaikymas
* Pataisymai ir patobulinimai

**1**:

* splice dabar veikia su srauto statistikos sistemomis, pvz., Clash API
* Gerokai sumažintas neveiklių ryšių naudojamos atminties kiekis

**2**:

Padidintas našumas ir sumažintos atminties sąnaudos.

#### 1.3-beta9

* Patobulintas multipleksavimas **1**
* Pataisymai ir patobulinimai

*1*:

Pridėtas naujas multipleksavimo protokolas `h2mux` ir multipleksavimo parinktis `padding`. Žr. [Multipleksavimas](/configuration/shared/multiplex/).

#### 1.2.6

* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3-beta8

* Pataisytas TUN protokolų stekas `system` iOS sistemoje
* Pataisytas tinklo stebėjimas Android ir iOS sistemose
* Atnaujinti VLESS ir XUDP protokolai **1**
* Pataisymai ir patobulinimai

*1*:

Įjungus vision srauto režimą, šis naujinys nesuderinamas su ankstesne VLESS XUDP versija.

#### 1.3-beta7

* Išeinančiam HTTP ryšiui pridėtos parinktys `path` ir `headers`
* Senajam įeinančiam Shadowsocks AEAD ryšiui pridėtas kelių naudotojų palaikymas
* Pataisymai ir patobulinimai

#### 1.2.4

* Pataisymai ir patobulinimai

#### 1.3-beta6

* Pataisytas pakartotinis WireGuard prisijungimas
* Pasikeitus tinklui pakartojama URLTest patikra
* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3-beta5

* Clash API dabar suderinama su Clash.Meta API
* Jei nurodytas Clash katalogas `external_ui` tuščias, pagal numatytuosius nustatymus atsisiunčiama Yacd-meta
* Išeinančiam HTTP ryšiui pridėtos kelio ir antraščių parinktys
* Pataisymai ir patobulinimai

#### 1.3-beta4

* Ištaisytos klaidos

#### 1.3-beta2

* Jei nurodytas Clash katalogas `external_ui` tuščias, atsisiunčiama clash-dashboard
* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.3-beta1

* Pridėtas [atvirkštinio DNS susiejimo](/configuration/dns#reverse_mapping) palaikymas
* Pridėtas [L3 maršrutizavimo](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) palaikymas **1**
* Pridėtas DNS taisyklės veiksmas `rewrite_ttl`
* Pridėtas [FakeIP](/configuration/dns/fakeip/) palaikymas **2**
* Pridėta Clash API parinktis `store_fakeip`
* Išeinančiam [WireGuard](/configuration/outbound/wireguard#peers) ryšiui pridėtas kelių partnerių palaikymas
* Pridėtas grįžtamojo ryšio aptikimas

*1*:

Šiuo metu šią funkciją galima naudoti [ryšiams nukreipti tiesiai į WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) arba blokuoti ryšius IP lygmenyje.

*2*:

Daugiau informacijos rasite [DUK](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Pristatome savo [naująją Android programą](/clients/android/)
* Patobulintas UDP paskirties adresų vertimas (NAT), kai paskirtis nurodyta domeno vardu
* Atnaujintas Reality protokolas
* Pataisytas DNS atsakymo TTL skaičiavimas
* Pagerintas V2Ray HTTP transporto suderinamumas
* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.2.2

* DNS taisyklėje leidžiamas išeinantis ryšys `any` **1**
* Ištaisytos klaidos ir atnaujintos priklausomybės

*1*:

Dabar serverių adresų užklausoms atpažinti galite naudoti išeinančio ryšio taisyklę `any`. Nebereikia į taisyklę `domain` įrašyti visų serverių domenų.

#### 1.2.1

* V2Ray HTTP transporto užklausoje atkurtas trūkstamas numatytasis serverio vardas
* macOS sistemoje paleidžiant arba uždarant TUN išvaloma DNS talpykla
* Išspręsta TUN DNS užklausų perėmimo suderinamumo su systemd-resolved problema

### 1.2.0

* Ištaisytos klaidos ir atnaujintos priklausomybės

Svarbiausi pakeitimai nuo 1.1 versijos

* Pristatome savo [naująją iOS programą](/clients/apple/)
* Pristatome [UDP perdavimo per TCP protokolo 2 versiją](/configuration/shared/udp-over-tcp/)
* Įeinančiam TUN ryšiui pridėtos [platformos parinktys](/configuration/inbound/tun#platform)
* Pridėta [ShadowTLS protokolo 3 versija](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Pridėtas [VLESS serverio](/configuration/inbound/vless/) ir [vision](/configuration/outbound/vless#flow) palaikymas
* Pridėtas [Reality TLS](/configuration/shared/tls/) palaikymas
* Pridėta [NTP paslauga](/configuration/ntp/)
* Pridėtas [DHCP DNS serverio](/configuration/dns/server/) palaikymas
* Pridėtas SSH [serverio rakto tikrinimas](/configuration/outbound/ssh/)
* Pridėtas DNS taisyklės elementas [query_type](/configuration/dns/rule/)
* V2Ray transportui pridėtas atsarginio ryšio palaikymas
* HTTP pagrįstiems V2Ray transportams pridėtas pasirinktinio TLS serverio palaikymas
* HTTP pagrįstiems V2Ray transportams pridėta veikimo patikra
* Pridėtas kelių konfigūracijų palaikymas

#### 1.2-rc1

* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.2-beta10

* Pridėtas kelių konfigūracijų palaikymas **1**
* Ištaisytos klaidos ir atnaujintos priklausomybės

*1*:

Dabar galite kelis kartus nurodyti parametrą `--config` arba `-c`, o visiems kataloge esantiems konfigūracijos failams įkelti naudoti naująjį parametrą `--config-directory` arba `-C`.

Įkelti konfigūracijos failai rikiuojami pagal pavadinimą. Norėdami nustatyti sujungimo tvarką, failų pavadinimų pradžioje pridėkite skaičius.

#### 1.1.7

* Padidintas VMess serverio stabilumas
* Ištaisyta klaida, dėl kurios `auto_detect_interface` Windows sistemoje neteisingai nustatydavo numatytąją sąsają
* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.2-beta9

* Pristatome [UDP perdavimo per TCP protokolo 2 versiją](/configuration/shared/udp-over-tcp/)
* HTTP pagrįstiems V2Ray transportams pridėta veikimo patikra
* Panaikintas Reality TLS konfigūracijos lauko short_id ilgio apribojimas
* Ištaisytos klaidos ir atnaujintos priklausomybės

#### 1.2-beta8

* Atnaujintos Reality ir uTLS bibliotekos
* Ištaisyta klaida, dėl kurios `auto_detect_interface` Windows sistemoje neteisingai nustatydavo numatytąją sąsają

#### 1.2-beta7

* Išspręsta VLESS subprotokolo vision ir Xray-core kliento suderinamumo problema
* Padidintas VMess serverio stabilumas

#### 1.2-beta6

* Pristatome savo [naująją iOS programą](/clients/apple/)
* Įeinančiam TUN ryšiui pridėtos [platformos parinktys](/configuration/inbound/tun#platform)
* HTTP pagrįstiems V2Ray transportams pridėtas pasirinktinio TLS serverio palaikymas
* Pridėtos generavimo komandos
* VLESS dabar pagal numatytuosius nustatymus naudoja XUDP
* Atnaujintas Reality serveris
* Atnaujintas vision protokolas
* Pataisytas [naudotojo srauto režimas VLESS serveryje](/configuration/inbound/vless#usersflow)
* Klaidų pataisos
* Atnaujintos priklausomybės

#### 1.2-beta5

* Pridėtas [VLESS serverio](/configuration/inbound/vless/) ir [vision](/configuration/outbound/vless#flow) palaikymas
* Pridėtas [Reality TLS](/configuration/shared/tls/) palaikymas
* Pataisytas privačių adresų tikrinimas

#### 1.1.6

* Patobulinta VMess užklausa
* Pataisytas IPv6 peradresavimas Linux sistemoje
* Pataisytas GeoIP sąlygos private tikrinimas
* Pataisyta Hysteria UDP pranešimų analizė
* Pataisytas SOCKS atsakymas į CONNECT užklausą
* Kai įjungtas transportas, VMess antraštės apsauga išjungiama
* Atnaujintas QUIC v2 versijos numeris ir pradinė druska

#### 1.2-beta4

* Pridėta [NTP paslauga](/configuration/ntp/)
* ShadowTLS pridėtas kelių serverio vardų ir kelių naudotojų palaikymas
* ShadowTLS v3 pridėtas griežtasis režimas
* ShadowTLS v3 pridėtas uTLS palaikymas

#### 1.2-beta3

* Atnaujintas QUIC v2 versijos numeris ir pradinė druska
* Pataisyta ShadowTLS v3 realizacija

#### 1.2-beta2

* Pridėta [ShadowTLS protokolo 3 versija](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* V2Ray transportui pridėtas atsarginio ryšio palaikymas
* Pataisyta Hysteria UDP pranešimų analizė
* Pataisytas SOCKS atsakymas į CONNECT užklausą
* Kai įjungtas transportas, VMess antraštės apsauga išjungiama

#### 1.2-beta1

* Pridėtas [DHCP DNS serverio](/configuration/dns/server/) palaikymas
* Pridėtas SSH [serverio rakto tikrinimas](/configuration/outbound/ssh/)
* Pridėtas DNS taisyklės elementas [query_type](/configuration/dns/rule/)
* Pridėta V2Ray [naudotojų statistikos](/configuration/experimental/v2ray-api/#statsusers) API
* Pridėta nauja Clash DNS užklausų API
* Patobulinta VMess užklausa
* Pataisytas IPv6 peradresavimas Linux sistemoje
* Pataisytas GeoIP sąlygos private tikrinimas

#### 1.1.5

* Pridėtas Go 1.20 palaikymas
* Pataisyta numatytoji įeinančių ryšių DF reikšmė
* Pataisytas įeinančio naive ryšio maršrutizavimas pagal auth_user
* Pataisyta gRPC lite antraštė
* Maršrutizavimo taisyklėse nebeskiriamos domenų vardų didžiosios ir mažosios raidės

#### 1.1.4

* Pataisytas DNS žurnalas
* Ištaisyta klaida, dėl kurios buvo rašoma į jau uždarytą h2 ryšį
* Pataisytas UDP DNS transporto kūrimas tiesiogiai iš IPv6 adreso

#### 1.1.2

* Pataisytas HTTP tarpinio serverio autentifikavimas
* Pataisytas naudotojo nustatymas pagal paketų ryšį sraute
* Pataisytas DNS atsakymo TTL
* Pataisytas paketų ryšio pakeitimas
* Sistemos tarpinio serverio išimčių sąrašas nebeperrašomas
* Patobulintas DNS žurnalas

#### 1.1.1

* Pataisyta ACME konfigūracija
* Pataisytas VMess paketų ryšys
* Nerodoma quic-go DF nustatymo klaida

#### 1.1

* Pataisytas Clash talpyklos uždarymas

Svarbiausi pakeitimai nuo 1.0 versijos

* Pridėta galimybė naudoti su Android VPNService
* Išeinančiam WireGuard ryšiui pridėtas TUN palaikymas
* Pridėtas TUN protokolų stekas system
* Pridėtas konfigūracijos komentarų filtras
* Pridėta parinktis, leidžianti neprivalomą PROXY protokolo antraštę
* Pridėtas Clash režimo ir būsenos išsaugojimo palaikymas
* Išeinančių TLS ryšių parinktyse pridėtas TLS ECH ir uTLS palaikymas
* Integruoti simple-obfs ir v2ray-plugin
* Pridėtas išeinantis ShadowsocksR ryšys
* Pridėtas išeinantis VLESS ryšys ir XUDP
* Nebelaukiama atsakymo į Hysteria TCP ryšio užmezgimo užklausą
* Visiems įeinantiems ryšiams pridėtas V2Ray mux palaikymas
* VMess pridėtas XUDP palaikymas
* Patobulintas duomenų rašymas į WebSocket
* Patobulintas atsakymų siuntimas per TProxy
* Pašalintas DNS užklausų nutekėjimas dėl įprasto Windows DNS užklausų siuntimo per kelias tinklo sąsajas
* Pridėta klausymosi parinktis sniff_timeout
* TUN pridėtas pasirinktinių maršrutų palaikymas
* Pridėta parinktis savoms rezervuotųjų WireGuard baitų reikšmėms nustatyti
* bind_address padalytas į atskirus IPv4 ir IPv6 laukus
* Pridėtas ShadowTLS v1 ir v2 palaikymas

#### 1.1-rc1

* Pataisyta h2 serverio TLS konfigūracija
* Ištaisyta strigtis įvedus netinkamą metodą kelių naudotojų įeinančio Shadowsocks ryšio nustatymuose
* Pataisytas UDP klausymasis
* Pataisyta netinkamų paketų patikra macOS sistemoje

#### 1.1-beta18

* Sustiprinta ShadowTLS serverio apsauga nuo aktyvaus zondavimo **1**

**1**:

Parinktis `fallback_after` pašalinta.

#### 1.1-beta17

* Pataisytas ShadowTLS serveris **1**

*1*:

Pridėta parinktis [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Pridėtas naujojo x/h2 laiko apribojimo palaikymas
* Pataisytas duomenų kopijavimas kanalu
* Pataisytas xplus paketų iššifravimas
* Pataisytas procesų vardų tikrinimas macOS Ventura sistemoje
* Pataisytas smux ryšio palaikymas
* Pataisytas VMess užklausos buferis
* Pataisytas h2c transportas
* Pataisytas Tor GeoIP veikimas
* Pataisytas mux kliento UDP ryšio užmezgimas
* Pataisyta numatytoji DNS transporto strategija

#### 1.1-beta16

* Patobulintas ShadowTLS serveris
* Pataisyta numatytoji DNS transporto strategija
* uTLS atnaujinta iki versijos v1.2.0

#### 1.1-beta15

* Pridėtas naujojo x/h2 laiko apribojimo palaikymas
* Pataisytas mux kliento UDP ryšio užmezgimas
* Pataisytas DNS buferis
* Pataisytas pakartotinis DNS užklausų siuntimas per QUIC
* Pataisytas TLS konfigūracijos kūrimas
* Pataisytas WebSocket ALPN veikimas
* Pataisytas Tor GeoIP veikimas

#### 1.1-beta14

* Įeinančiam Hysteria ryšiui pridėtas kelių naudotojų palaikymas **1**
* Standartinei gRPC realizacijai pridėtas pasirinktinio TLS kliento palaikymas
* Pataisytas smux ryšio palaikymas
* Pataisytas VMess užklausos buferis
* Pataisyta numatytoji vietinio DNS serverio veiksena
* Pataisytas h2c transportas

*1*:

Laukus `auth` ir `auth_str` pakeitė laukas `users`.

#### 1.1-beta13

* Pridėta galimybė nustatyti išeinančio WireGuard ryšio darbinių procesų skaičių
* bind_address padalytas į atskirus IPv4 ir IPv6 laukus
* WFP valdymas perkeltas į griežtąjį maršrutizavimą
* Ištaisyta kritinė vykdymo klaida uždarant išeinantį WireGuard ryšį
* Pataisytas procesų vardų tikrinimas macOS Ventura sistemoje
* Pataisytas QUIC ryšio perkėlimas (pataisė @HyNetwork)
* Pataisytas QUIC kliento SNI apdorojimas (pataisė @HyNetwork)

#### 1.1-beta12

* Pataisyta uTLS konfigūracija
* quic-go atnaujinta iki versijos v0.30.0
* cloudflare-tls atnaujinta iki versijos go1.18.7

#### 1.1-beta11

* Pridėta parinktis savoms rezervuotųjų WireGuard baitų reikšmėms nustatyti
* Pataisyta ShadowTLS v2
* Pataisytas h3 DNS transportas
* Pataisytas duomenų kopijavimas kanalu
* Pataisytas xplus paketų iššifravimas
* Pataisyta V2Ray API
* Nerodoma klaida apie nepasiekiamą tinklą
* Patobulintas vietinis DNS transportas

#### 1.1-beta10

* Pridėta klausymosi parinktis [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* TUN pridėtas [pasirinktinių maršrutų](/configuration/inbound/tun#inet4_route_address) palaikymas **1**
* Pataisytas sąsajų stebėjimas
* Pataisyta WebSocket buferio pradžioje rezervuojama vieta
* Pataisytas uTLS ryšio užmezgimas
* Pataisytas išeinantis SSH ryšys
* Pataisytas suskaidyto QUIC ClientHello pranešimo atpažinimas
* Pataisytas Hysteria DF veikimas
* Pataisyta naive perpilda
* Prieš užmezgant UDP ryšį patikrinamas paskirties adresas
* uTLS atnaujinta iki versijos v1.1.5
* tfo-go atnaujinta iki versijos v2.0.2
* fsnotify atnaujinta iki versijos v1.6.0
* grpc atnaujinta iki versijos v1.50.1

*1*:

Windows sistemoje pašalinta parinktis `strict_route`.

#### 1.0.6

* Pataisytas išeinantis SSH ryšys
* Pataisytas suskaidyto QUIC ClientHello pranešimo atpažinimas
* Pataisyta naive perpilda
* Prieš užmezgant UDP ryšį patikrinamas paskirties adresas

#### 1.1-beta9

* Pataisytas maršrutizavimas Windows sistemoje **1**
* Pridėta [V2Ray statistikos API](/configuration/experimental/v2ray-api/)
* Pridėtas ShadowTLS v2 palaikymas **2**
* Pataisymai ir patobulinimai

**1**:

* Pašalintas DNS užklausų nutekėjimas dėl [įprasto Windows DNS užklausų siuntimo per kelias tinklo sąsajas](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Paleidžiant ir uždarant programą išvaloma Windows DNS talpykla

**2**:

Žr. [Įeinantis ShadowTLS ryšys](/configuration/inbound/shadowtls#version) ir [Išeinantis ShadowTLS ryšys](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Pašalinti išteklių nuotėkiai uždarant programą
* Patobulintas duomenų rašymas į WebSocket
* Patobulintas atsakymų siuntimas per TProxy
* Patobulintas 4in6 adresų apdorojimas
* Pataisyti Shadowsocks papildiniai
* Atkurta trūkstama transporto ryšio šaltinio adreso informacija
* Pataisytas išeinantis SOCKS5 ryšys naudojant visą domeno vardą (FQDN)
* Pataisytas šaltinio adreso nuskaitymas iš grpc-go

#### 1.0.5

* Atkurta trūkstama transporto ryšio šaltinio adreso informacija
* Pataisytas išeinantis SOCKS5 ryšys naudojant visą domeno vardą (FQDN)
* Pataisytas šaltinio adreso nuskaitymas iš grpc-go

#### 1.1-beta7

* Įeinančiam VMess ryšiui pridėtas V2Ray mux ir XUDP palaikymas
* Išeinančiam VMess ryšiui pridėtas XUDP palaikymas
* Tiesioginiams išeinantiems ryšiams DF žyma pagal numatytuosius nustatymus išjungta
* Ištaisytos 1.1-beta6 versijos klaidos

#### 1.1-beta6

* Pridėtas [išeinantis URLTest ryšys](/configuration/outbound/urltest/)
* Ištaisytos 1.1-beta5 versijos klaidos

#### 1.1-beta5

* Komanda version rodo žymes
* Clash pasisveikinimo užklausa peradresuojama į išorinę naudotojo sąsają
* ShadowsocksR realizacija perkelta į Clash
* gVisor tapo neprivalomas **1**
* Pereita prie miekg/dns
* Pertvarkytas susiejimo valdymas
* Pataisytas kompiliavimas naudojant go1.18
* Pataisyta Clash parinktis store-selected
* Pataisytas gRPC ryšio uždarymas
* Pataisyta prievadų taisyklių tikrinimo logika
* Pataisytas Clash API tarpinio serverio tipas

*1*:

Kompiliavimo žymę `no_gvisor` pakeitė `with_gvisor`.

Numatytasis TUN protokolų stekas dabar yra system.

#### 1.0.4

* Pataisytas gRPC ryšio uždarymas
* Pataisyta prievadų taisyklių tikrinimo logika
* Pataisytas Clash API tarpinio serverio tipas

#### 1.1-beta4

* Integruoti [Shadowsocks papildiniai](/configuration/outbound/shadowsocks#plugin) simple-obfs ir v2ray-plugin
* Pridėtas [išeinantis ShadowsocksR ryšys](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Pridėtas [išeinantis VLESS ryšys ir XUDP](/configuration/outbound/vless/)
* Nebelaukiama atsakymo į Hysteria TCP ryšio užmezgimo užklausą
* Pataisytas SOCKS4 klientas
* Pataisytas įeinantis Hysteria ryšys
* Pataisytas lygiagretusis rašymas

#### 1.0.3

* Pataisytas SOCKS4 klientas
* Pataisytas įeinantis Hysteria ryšys
* Pataisytas lygiagretusis rašymas

#### 1.1-beta3

* Pataisytas pasirinktinio TLS kliento naudojimas HTTP/2 kliente
* Ištaisytos 1.1-beta2 versijos klaidos

#### 1.1-beta2

* Pridėtas Clash režimo ir būsenos išsaugojimo palaikymas **1**
* Išeinančių TLS ryšių parinktyse pridėtas TLS ECH ir uTLS palaikymas **2**
* Pataisyta SOCKS4 užklausa
* Pataisytas tuščio DNS atsakymo apdorojimas

*1*:

Dabar galima perjungti režimus per Clash API ir naudoti `store-selected`. Žr. [Eksperimentinės funkcijos](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) – TLS plėtinys, leidžiantis klientui užšifruoti pirmąją ClientHello pranešimo dalį. Žr. [TLS#ECH](/configuration/shared/tls/#ech-laukai-ech-fields).

uTLS – „crypto/tls“ atšaka, padedanti apsisaugoti nuo atpažinimo pagal ClientHello atspaudą. Žr. [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Pataisyta SOCKS4 užklausa
* Pataisytas tuščio DNS atsakymo apdorojimas

#### 1.1-beta1

* Pridėta galimybė naudoti su Android VPNService **1**
* Išeinančiam WireGuard ryšiui pridėtas TUN palaikymas **2**
* Pridėtas TUN protokolų stekas system **3**
* Pridėtas konfigūracijos komentarų filtras **4**
* Pridėta parinktis, leidžianti neprivalomą PROXY protokolo antraštę
* Pridėta galimybė uždaryti vieną smux ryšio kryptį
* Pagal numatytuosius nustatymus UDP paketams nustatoma DF žyma **5**
* Numatytoji TUN MTU reikšmė nustatyta į 9000
* gVisor atnaujinta iki versijos 20220905.0

*1*:

Ankstesnėse versijose įjungus TUN neveikdavo Android VPN.

Dabar galima naudoti TUN per VPN ir VPN per TUN. Žr. [Įeinantis TUN ryšys](/configuration/inbound/tun#auto_route).

*2*:

Ankstesniuose leidimuose išeinančiam WireGuard ryšiui buvo naudojama mažesnio našumo virtualioji gVisor sąsaja.

Automatiškai naudojant sistemos sąsają pasiekiamas toks pat našumas kaip ir naudojant wireguard-go.

*3*:

Jis nepriklauso nuo gVisor ir kai kuriais atvejais veikia sparčiau.

Jo suderinamumas mažesnis, todėl kai kuriose aplinkose jis gali būti neprieinamas.

*4*:

Dabar palaikomi JSON konfigūracijos failai su komentarais.

*5*:

Pagal numatytuosius nustatymus UDP paketų skaidymas dabar draudžiamas.

shadowsocks-libev, shadowsocks-rust ir quic-go taip pat pagal numatytuosius nustatymus išjungia segmentavimą.

Žr. [Ryšio užmezgimo laukai](/configuration/shared/dial#udp_fragment) ir [Klausymosi laukai](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Pataisytas 4in6 adresų tikrinimas lauke ip_cidr
* Pataisyta Clash API žurnalo lygio formato klaida
* Pataisytas nežinomo tarpinio serverio tipo apdorojimas Clash API

#### 1.0

* Pataisytas pakartotinis WireGuard prisijungimas
* Pataisytas įeinantis naive ryšys
* Pataisytas JSON formato klaidos pranešimas
* Pataisytas VMess užbaigimo signalo apdorojimas
* Ištaisyta Hysteria srauto klaida
* Pataisytas klausyklos uždarymas įvykus proxyproto klaidai

#### 1.0-rc1

* Pataisytas laiko žymų rašymas į žurnalą
* Pataisytas nulio rašymas
* Pataisytas lygiagretusis tiesioginių išeinančių ryšių užmezgimas
* Pataisytas Trojan UDP duomenų rašymas
* Pataisytas DNS maršrutizavimas
* Geosite pridėtas atributų palaikymas
* Atnaujinta [ryšio užmezgimo laukų](/configuration/shared/dial/) dokumentacija

#### 1.0-beta3

* Pridėtas [įeinančių ryšių jungimo į grandinę](/configuration/shared/listen#detour) palaikymas
* Pridėtas taisyklės elementas process_path
* Pridėtas peradresavimo palaikymas macOS sistemoje
* Pridėti ShadowTLS [įeinantis ryšys](/configuration/inbound/shadowtls/), [išeinantis ryšys](/configuration/outbound/shadowtls/) ir [pavyzdžiai](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Pataisyta Android paketų paieška įrenginio savininkui nepriklausančiose naudotojų paskyrose
* Pataisyta socksaddr tipo sąlyga
* Pataisyta smux seanso būsena
* Pertvarkyta įeinančių ir išeinančių ryšių dokumentacija
* Smulkios pataisos

#### 1.0-beta2

* [Įeinančiam TUN ryšiui](/configuration/inbound/tun#strict_route) pridėta parinktis strict_route
* [Išeinančiam VMess ryšiui](/configuration/outbound/vmess/#packet_encoding) pridėtas packetaddr palaikymas
* Pridėta našesnė alternatyvi gRPC realizacija
* Pridėtas [Docker atvaizdis](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Pataisytas paskirties keitimas atpažinus protokolą

#### 1.0-beta1

* Pirmasis leidimas

##### 2022/08/26

* Pataisytas IPv6 maršrutizavimas Linux sistemoje
* Pataisytas DNS pranešimo skaitymas

##### 2022/08/25

* Kai įjungtas TLS, VMess naudoja zero vietoj auto
* Trojan pridėtas atsarginis ryšys pagal ALPN
* Patobulinta ip_cidr taisyklė
* Pataisytas bind_address formatavimas
* Pataisytas HTTP tarpinio serverio veikimas gavus suglaudintą atsakymą
* Pataisytas ryšių maršrutizavimas

##### 2022/08/24

* Pataisytas naive užpildas
* Pataisytas Unix paieškos kelias
* Pataisytas neabipusių ryšių uždarymas
* Pridėtas ACME EAB palaikymas
* Pataisytas priešlaikinis uždarymas Windows sistemoje ir visų atvejų apdorojimas
* Pirmasis dokumentacijos vertimas į supaprastintą kinų kalbą (zh-CN)

##### 2022/08/23

* VMess ir Trojan pridėtas [V2Ray transporto](/configuration/shared/v2ray-transport/) palaikymas
* Įeinantis Naive ryšys priima nešifruotas HTTP užklausas (dabar jį galima naudoti su nginx)
* Pridėtas PROXY protokolo palaikymas
* Paleidus programą atlaisvinama atmintis
* HTTP užklausose analizuojama antraštė X-Forward-For
* Apdorojamas SIGHUP signalas

##### 2022/08/22

* Pridėta galimybė nustatyti strategiją kiekvienam [DNS serveriui](/configuration/dns/server/)
* Prie išeinančio ryšio parinkčių pridėtas susiejimo adresas

##### 2022/08/21

* Pridėtas [išeinantis Tor ryšys](/configuration/outbound/tor/)
* Pridėtas [išeinantis SSH ryšys](/configuration/outbound/ssh/)

##### 2022/08/20

* Bandoma išgauti IP adresą iš socksaddr lauko FQDN
* Pataisytas paketų nuskaitymas Android 12 sistemoje
* Pataisytas maršrutizavimas kai kuriuose Android įrenginiuose
* Patobulinta procesų paieška Linux sistemoje
* Pataisytas SOCKS5 autentifikavimo naudotojo vardu ir slaptažodžiu užklausos rašymas
* Ryšys su privačiu paskirties adresu nesiejamas su tinklo sąsaja
* Pridėtas [atsarginis Trojan ryšys](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Pridėti Hysteria [įeinantis ryšys](/configuration/inbound/hysteria/) ir [išeinantis ryšys](/configuration/outbound/hysteria/)
* Pridėtas [ACME TLS sertifikatų išdavėjas](/configuration/shared/tls/)
* Konfigūraciją galima skaityti iš standartinio įvesties srauto (-c stdin)
* gVisor atnaujinta iki versijos 20220815.0

##### 2022/08/18

* Pataisyta procesų paieška naudojant lwIP protokolų steką
* Ištaisyta Shadowsocks serverio strigtis
* Ištaisyta TUN strigtis Darwin sistemoje
* Pataisytas žurnalo rašymas į failą

##### 2022/08/17

* Patobulinti asinchroniniai DNS transportai

##### 2022/08/16

* Pridėtas maršrutizavimo ir DNS taisyklių elementas ip_version
* Pridėtas išeinantis [WireGuard](/configuration/outbound/wireguard/) ryšys

##### 2022/08/15

* [TUN](/configuration/inbound/tun/) maršrutizavimui pridėtas UID, Android naudotojų ir paketų taisyklių palaikymas.

##### 2022/08/13

* Pataisytas lygiagretusis DNS duomenų rašymas

##### 2022/08/12

* Našumo patobulinimai
* Išeinančiam [SOCKS](/configuration/outbound/socks/) ryšiui pridėta UoT parinktis

##### 2022/08/11

* Išeinančiam [Shadowsocks](/configuration/outbound/shadowsocks/) ryšiui pridėta UoT parinktis, o visiems įeinantiems ryšiams – UoT palaikymas

##### 2022/08/10

* Pridėtas visų funkcijų įeinantis [Naive](/configuration/inbound/naive/) ryšys
* Pataisyta numatytojo DNS serverio parinktis [#9] (pataisė iKirby)

##### 2022/08/09

Ankstesnių pakeitimų žurnalo nėra.

[#9]: https://github.com/SagerNet/sing-box/pull/9
