---
title: Muutosloki
---

#### 1.15.0-beta.1

* Lisätty IKEv2-asiakkaan ja -palvelimen tuki **1**
* Parannettu MASQUE-asiakkaan yhteensopivuutta eri palvelinten kanssa **2**
* Korjauksia ja parannuksia

**1**:

Uudet päätepisteet [IKEv2-asiakas](/configuration/endpoint/ikev2-client/) ja [IKEv2-palvelin](/configuration/endpoint/ikev2-server/) tukevat IKEv2/IPsec-VPN-yhteyksiä. Uusi [IKEv2-DNS-palvelin](/configuration/dns/server/ikev2/) käyttää VPN-palvelimelta saatuja DNS-asetuksia.

**2**:

[MASQUE-asiakas](/configuration/endpoint/masque-client/) tukee nyt kiinteitä tunneliosoitteita ja uusia protokolla-asetuksia, joten se toimii entistä useampien palvelinten kanssa.

#### 1.15.0-alpha.18

* Lisätty Tailscale-päätepisteen uudelleentodennus **1**
* Korjauksia ja parannuksia

**1**:

Voit nyt todentaa [Tailscale](/configuration/endpoint/tailscale/)-päätepisteen uudelleen kirjautumatta ulos. Käytä graafista asiakasohjelmaa, hallintapaneelia tai komentoa `sing-box api tailscale reauthenticate`.

#### 1.14.9

* iOS:n ja tvOS:n App Store -versiot hylkäävät asetuksen `tun.loopback_address`
* Korjauksia ja parannuksia

#### 1.15.0-alpha.17

* Päivitetty tailscale versioon v1.106.3
* Korjauksia ja parannuksia

#### 1.14.8

* Korjauksia ja parannuksia

#### 1.15.0-alpha.16

* Korjauksia ja parannuksia

#### 1.14.7

* Korjauksia ja parannuksia

#### 1.15.0-alpha.15

* Korjauksia ja parannuksia

#### 1.14.6

* Korjauksia ja parannuksia

#### 1.15.0-alpha.14

* Poistettu version go1.25 tuki **1**
* Korjattu Linuxin työpöytäasiakkaan paketin ja komentorivipaketin välinen ristiriita **2**
* Päivitetty quic-go versioon v0.66.0
* Päivitetty tailscale versioon v1.106.1
* Korjauksia ja parannuksia

**1**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.15.0 kääntämiseen tarvitaan vähintään Go 1.26.11.

**2**:

Linuxin [työpöytäasiakkaan](/clients/desktop/) (`SFL`) paketin nimi on vaihtunut. Aiemman `sing-box`-paketin korvaa `sfl`, joka ei enää asenna tiedostoa `/usr/bin/sing-box`. Nykyisten SFL-käyttäjien on poistettava vanha `sing-box`-paketti kerran ennen uuden paketin asentamista. Taustapalvelun tiedot säilyvät hakemistossa `/var/lib/sing-box-daemon`.

#### 1.14.5

* Päivitetty NaiveProxy versioon 154.0.8037.49-2
* Korjattu Linuxin työpöytäasiakkaan paketin ja komentorivipaketin välinen ristiriita **1**
* Korjauksia ja parannuksia

**1**:

Linuxin [työpöytäasiakkaan](/clients/desktop/) (`SFL`) paketin nimi on vaihtunut. Aiemman `sing-box`-paketin korvaa `sfl`, joka ei enää asenna tiedostoa `/usr/bin/sing-box`. Nykyisten SFL-käyttäjien on poistettava vanha `sing-box`-paketti kerran ennen uuden paketin asentamista. Taustapalvelun tiedot säilyvät hakemistossa `/var/lib/sing-box-daemon`.

#### 1.15.0-alpha.13

* Korjauksia ja parannuksia

#### 1.14.4

* Korjauksia ja parannuksia

#### 1.15.0-alpha.12

* Korjauksia ja parannuksia

#### 1.15.0-alpha.11

* Korjauksia ja parannuksia

#### 1.14.3

* Korjauksia ja parannuksia

#### 1.15.0-alpha.10

* Korjauksia ja parannuksia

#### 1.15.0-alpha.9

* Päivitetty NaiveProxy versioon 154.0.8037.49-2
* Korjauksia ja parannuksia

#### 1.15.0-alpha.8

* Lisätty sääntöehdot `dns_server_address` ja `dns_search_domain` **1**
* Korjauksia ja parannuksia

**1**:

Säännöissä voi nyt käyttää palvelinosoitteita ja hakutoimialueita, jotka DNS-palvelimet saavat järjestelmältä, DHCP:ltä tai VPN:ltä.

Katso [reitityssääntö](/configuration/route/rule/#dns_server_address) ja [DNS-sääntö](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Korjauksia ja parannuksia

#### 1.15.0-alpha.7

* Lisätty MASQUE-asiakkaan ja -palvelimen tuki **1**
* Lisätty HTTP-välityspalvelimeen HTTP/2-, HTTP/3- ja UDP-tuki **2**
* Lisätty TLS-yhteyksiin mahdollisuus kiinnittää koko varmenne **3**
* Korjauksia ja parannuksia

**1**:

Uudet päätepisteet [MASQUE-asiakas](/configuration/endpoint/masque-client/) ja [MASQUE-palvelin](/configuration/endpoint/masque-server/) välittävät IP-liikennettä HTTP:n kautta (CONNECT-IP). Ne tukevat HTTP/1.1-, HTTP/2- ja HTTP/3-protokollia, osoitteiden jakamista ja reiteistä ilmoittamista. Ne voivat käyttää sisäistä verkkopinoa tai järjestelmän TUN-liitäntää.

**2**:

HTTP-välityspalvelimen toteutus on kirjoitettu uudelleen. Saapuvat ja lähtevät HTTP-yhteydet tukevat nyt HTTP/2:ta, HTTP/3:a ja UDP-liikenteen välitystä CONNECT-UDP-menetelmällä.

Lähtevät HTTP-yhteydet käyttävät nyt oletuksena HTTP/2:ta ja siirtyvät tarvittaessa automaattisesti HTTP/1.1:een. Jos määrityksessä käytetään `path`-asetusta tai `Host`-otsaketta, käytössä on edelleen HTTP/1.1. HTTP/3:n voi ottaa käyttöön `version`-asetuksella.

Termillä ”MASQUE VPN” tarkoitetaan yleensä CONNECT-IP-menetelmää. CONNECT- ja CONNECT-UDP-menetelmien yhdistelmä puolestaan laajentaa HTTP-välityksen ominaisuuksia. IETF käyttää menetelmistä CONNECT-UDP ja CONNECT-IP yhteisnimitystä [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Perinteinen TCP-liikenteen välitykseen käytettävä CONNECT-menetelmä ei itsessään ole MASQUE-protokolla.

Katso [saapuvat HTTP-yhteydet](/configuration/inbound/http/) ja [lähtevät HTTP-yhteydet](/configuration/outbound/http/).

**3**:

Uusilla TLS-asetuksilla `certificate_sha256` ja `client_certificate_sha256` voi kiinnittää koko varmenteen SHA-256-tiivisteen. Ne täydentävät nykyisiä julkisen avaimen kiinnitysasetuksia.

Katso [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Korjauksia ja parannuksia

#### 1.15.0-alpha.5

* Lisätty Tailcat-tuki **1**
* Korjauksia ja parannuksia

**1**:

[Tailcat](https://github.com/tailscale/tailcat) sisältää Tailscalen datatason ilman ohjaustasoa. Se muodostaa kahdenvälisiä WireGuard-tunneleita DERP:n kautta ja tukee NAT-läpikulkua.

Katso [saapuvat Tailcat-yhteydet](/configuration/inbound/tailcat/) ja [lähtevät Tailcat-yhteydet](/configuration/outbound/tailcat/).

DERP-palvelu voi tarkistaa Tailcat-asiakkaat uusilla asetuksilla `verify_client_inbound` ja `verify_client_key`. Katso [DERP-palvelu](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Korjauksia ja parannuksia

#### 1.14.1

* Korjauksia ja parannuksia

#### 1.15.0-alpha.3

* Uusi TCP/IP-pino parantaa TUNin suorituskykyä merkittävästi **1**
* Korjauksia ja parannuksia

**1**:

Versiosta 1.15.0 lähtien sing-tun käyttää omaa TCP/IP-pinoaan. Sen huippusuorituskyky ja energiatehokkuus ovat selvästi paremmat ja muistinkäyttö huomattavasti vähäisempää kuin missään aiemmassa toteutuksessa. Ota uusi pino käyttöön poistamalla `stack`-asetus.

Asetus `stack` on vanhentunut, ja se poistetaan sing-boxin versiossa 1.17.0. Katso [siirtymisohjeet](/migration/#siirry-uuteen-tun-pinoon-migrate-tun-stack).

#### 1.15.0-alpha.1

* Toteutettu Androidille täysi `auto_redirect`-tuki **1**
* Lisätty päätepisteiden `on_demand`-asetus **2**
* Lisätty välimuistitiedoston kirjoituspuskurointi **3**
* Korjauksia ja parannuksia

**1**:

Android tukee nyt `auto_redirect`-toimintoa täysimääräisesti graafisen asiakasohjelman pääkäyttäjäpalvelun tai pääkäyttäjän komentotulkin kautta.

Katso [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Päätepisteen yhteyden voi tarvittaessa katkaista.

Katso [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN-asiakas](/configuration/endpoint/openvpn-client/#on_demand) ja [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Katso [välimuistitiedosto](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Tärkeimmät muutokset version 1.13 jälkeen

* iOS- ja tvOS-asiakasohjelmat ovat jälleen saatavilla [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793)sta **1**
* Lisätty OpenVPN-asiakkaan ja -palvelimen tuki **2**
* Lisätty OpenConnect-asiakkaan tuki **3**
* Lisätty Snell-protokollan tuki **4**
* Lisätty L3-tason edelleenlähetys ja lähtevä bridge-yhteys **5**
* Lisätty verkon nimiavaruuksien tuki **6**
* Esitelty sing-boxin API-palvelu, hallintapaneeli ja etäohjaus **7**
* Lisätty komento `api` **8**
* Lisätty USB/IP-palvelut **9**
* Lisätty Hysteria Realm -palvelu ja Hysteria2:n NAT-läpikulun tuki **10**
* Lisätty Hysteria2:een Chromen QUIC-sormenjäljen jäljittely, BBR-profiili, portinvaihtovälin satunnaistaminen ja gecko-liikenteennaamiointi **11**
* Lisätty DNS-sääntöihin `evaluate`-toiminto, vastauksen vertailukentät ja DNS-vastausten rinnakkainen arviointi **12**
* `ip_version` ja `query_type` vaikuttavat nyt myös sisäisiin DNS-hakuihin **13**
* Täsmennetty sääntöjoukkojen aiemmin määrittelemättömiä täsmäytyssääntöjä **14**
* Lisätty optimistinen DNS-välimuisti **15**
* Lisätty DNS-kyselyjen aikakatkaisuasetukset **16**
* Lisätty mDNS-nimipalvelin ja DNS-sääntöehto `preferred_by` **17**
* Lisätty sääntöehdot `source_mac_address` ja `source_hostname` **18**
* TUNin DNS-tilaa voi nyt mukauttaa, ja liitännän DNS-kyselyt ohjataan oletuksena sing-boxille **19**
* Lisätty uusia UDP:n NAT-asetuksia **20**
* Lisätty alustavaan sääntöjen tarkistukseen `sniff`-tuki **21**
* Yhtenäistetty HTTP-asiakas **22**
* Yhtenäistetty HTTP/2- ja QUIC-parametrit **23**
* Siirretty ACME-tuki osaksi varmenteiden tarjoajajärjestelmää **24**
* Lisätty varmenteiden tarjoajiksi Cloudflare Origin CA ja Tailscale **25**
* Lisätty TLS-väärennösten tuki **26**
* Lisätty Windowsin ja Applen TLS-toteutukset sekä Applen HTTP-toteutus **27**
* Lisätty Tailscalen SSH-palvelimen ja Taildropin tuki **28**
* Lisätty JSON Schema -tuki **29**
* Lisätty sääntöjoukkoihin usean tunnisteen ja `initial_path`-asetuksen tuki **30**
* Lisätty `package_name_regex`-ehto reitityssääntöihin, DNS-sääntöihin ja sääntöjoukkojen sääntöihin
* Lisätty DNS-sääntöihin ehdot `query_client_subnet` ja `query_dnssec` sekä toimintoasetus `remove_client_subnet`
* Lisätty lähteviin SSH-yhteyksiin salaus-, MAC- ja avaintenvaihtoalgoritmien asetukset
* Lisätty saapuvien cloudflared-yhteyksien tuki
* Lisätty TUN-asetukset `include_mac_address` ja `exclude_mac_address`
* Lisätty TLS-asetus `handshake_timeout`
* Lisätty Tailscale-asetukset `listen_port` ja `accept_search_domain`
* Kommentit säilyvät muotoilun yhteydessä
* Poistettu [vanhentuneet ominaisuudet](/deprecated/) sovitusti
* Esitelty [sing-box for Desktop](/clients/desktop/) Windowsille ja Linuxille **31**
* Lisätty versio iOS-laitteille, joiden käyttörajoitukset on murrettu **32**
* Lisätty Applen alustojen, Androidin ja työpöydän asiakasohjelmiin JSON-editorin automaattinen täydennys, virrankulutusraportti ja raporttien salaus viennin yhteydessä sekä parannettu päivitystoimintoa
* Lisätty Linux-paketeille ja Dockerille julkaisukanavat beta, testing ja oldstable **33**
* Poistettu version go1.24 tuki **34**
* Päivitetty quic-go versioon v0.61.0
* Päivitetty gVisor versioon 20260727.0
* Päivitetty Tailscale versioon v1.102.1
* Päivitetty uTLS versioon v1.8.7
* Päivitetty NaiveProxy versioon v150.0.7871.63-2

**1**:

Applen alustojen asiakasohjelmat siirrettiin uudelle Apple-kehittäjätilille. iOS- ja tvOS-asiakasohjelmat ovat jälleen saatavilla App Storesta nimellä sing-box MT. Aiemman App Store -version (sing-box VT) käyttäjien on asennettava uusi appi.

Käyttöoikeusrajoitusten vuoksi SFM ei ole enää saatavilla macOS:n App Storesta. Käytä [erillisversiota](/clients/apple/#lataa-macosn-erillinen-versio-download-macos-standalone-version). Aiemman apin profiilit ja asetukset eivät siirry siihen automaattisesti. Katso [siirtymisohjeet](/migration/#siirrä-macosn-erillisen-asiakasohjelman-tiedot-migrate-the-macos-standalone-client-data).

**2**:

Uudet päätepisteet [OpenVPN-asiakas](/configuration/endpoint/openvpn-client/) ja [OpenVPN-palvelin](/configuration/endpoint/openvpn-server/) ovat yhteensopivia tavallisten OpenVPN-asiakkaiden ja -palvelinten kanssa. Ne tukevat kiinteän avaimen tilaa, vanhoja salaus- ja tiivistemenetelmiä sekä OpenVPN-yhteensopivia varmennetarkistuksia. Voit määrittää tunnelin osoitteet, MSS-laskennan, toistonestoikkunat, ajastimet ja TLS:n uudelleenneuvottelun. Uusi [OpenVPN-DNS-palvelin](/configuration/dns/server/openvpn/) käyttää OpenVPN-palvelinten lähettämiä DNS-asetuksia. Asiakkaan vuorovaikutteinen todennus onnistuu sing-boxin graafisissa asiakasohjelmissa ja [hallintapaneelissa](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Uusi [OpenConnect-asiakaspäätepiste](/configuration/endpoint/openconnect/) tukee Cisco AnyConnect-, GlobalProtect-, Fortinet-, F5-, Pulse Connect Secure- ja Juniper Network Connect -VPN-palvelimia. Se tukee myös AnyConnectin kertakirjautumista (SSO), olemassa olevia todennusistuntoja, OIDC Bearer -todennusta, AnyConnect-pakkausta sekä Fortinetin laitetarkistusta [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check)-asetuksella. Uusi [OpenConnect-DNS-palvelin](/configuration/dns/server/openconnect/) käyttää palvelimelta saatuja jaetun DNS:n nimipalvelimia. Vuorovaikutteinen todennus onnistuu sing-boxin graafisissa asiakasohjelmissa ja [hallintapaneelissa](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Surge uskoo, että [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) voi pysyä piilossa, jos sen lähdekoodi pidetään suljettuna ja sen leviäminen rajallisena. Vuonna 2026 tämä on jo mahdotonta. Snellillä on silti etuja, joita muilla satunnaiselta näyttävää liikennettä tuottavilla protokollilla ei ole. Se tukee esimerkiksi vuorottelua siten, että TCP:n toiminta säilyy kaikilta osin, ja sen liikenteen ominaisuudet vaihtelevat. Niinpä [toteutimme Snellin Go-kielellä](https://github.com/SagerNet/sing-snell), jotta pyörää ei tarvitsisi keksiä uudelleen. Toteutus sisältää kaikki ominaisuudet version 5 QUIC-välityspalvelinta lukuun ottamatta. Sen toiminta vastaa virallista toteutusta mahdollisimman tarkasti, ja suorituskyky on vähintään samaa tasoa.

Katso [saapuvat Snell-yhteydet](/configuration/inbound/snell/) ja [lähtevät Snell-yhteydet](/configuration/outbound/snell/).

**5**:

sing-boxin versiossa 1.13.0 lisättyä ICMP-välitystukea on laajennettu. Saapuvien L3-yhteyksien (TUN, WireGuard ja Tailscale) TCP- ja UDP-liikenteen voi nyt välittää suoraan WireGuard- ja Tailscale-päätepisteisiin L3-tasolla ilman muunnosta L4-tasolle.

Uusi lähtevä [`bridge`](/configuration/outbound/bridge/)-yhteys vastaa L3-tasolla lähtevää `direct`-yhteyttä. Se välittää L3-liikenteen (TCP, UDP ja ICMP) TUN-liitännästä tai muista L3-päätepisteistä suoraan ulos verkkoliitännän kautta. Toiminto vaatii korotetut käyttöoikeudet, ja sitä tuetaan Linuxissa, macOS:ssä, Windowsissa (WinDivertin kautta), Androidissa pääkäyttäjän oikeuksin ja iOS:ssä, jos käyttörajoitukset on murrettu. Se toimii myös reitityssäännön [`preferred_by`](/configuration/route/rule/#preferred_by)-ehdon kanssa.

Katso [alustava sääntöjen tarkistus](/configuration/shared/pre-match/).

**6**:

Uudella [`network_namespaces`](/configuration/network-namespace/)-asetuksella määritetään Linuxin verkon nimiavaruudet saapuville ja lähteville yhteyksille. Nimiavaruuksiin viitataan tunnisteella TUNin uudessa [`netns`](/configuration/inbound/tun/#netns)-kentässä sekä [kuuntelun](/configuration/shared/listen/#netns) ja [yhteyden muodostamisen](/configuration/shared/dial/#netns) nykyisissä `netns`-kentissä.

Tyyppi [`unshare`](/configuration/network-namespace/unshare/) luo nimiavaruuden käynnistyksen yhteydessä ilman pääkäyttäjän oikeuksia. Näin sing-box voi tarjota ilman pääkäyttäjän oikeuksia TUN-liitännän ja sen `auto_route`- ja `auto_redirect`-toiminnot nimiavaruudessa, johon pääsee komennolla `nsenter`.

**7**:

Uusi [sing-boxin API-palvelu](/configuration/service/api/) on gRPC-palvelin, jolla voi seurata ja ohjata käynnissä olevaa sing-box-instanssia. Se tarjoaa saman rajapinnan, jota graafiset asiakasohjelmat käyttävät paikallisesti. Sen kautta voi seurata palvelun tilaa, lokeja ja yhteyksiä, hallita lähtevien yhteyksien ryhmiä (valinta ja URL-testit) ja Clash-tilaa sekä käyttää työkaluja, kuten verkon laatutestejä, STUN-testejä ja Tailscale-toimintoja. Asetuksella [`dashboard`](/configuration/service/api/#dashboard) palvelin voi myös ladata ja päivittää [sing-box-dashboard](/configuration/service/api/#dashboard)-sovelluksen ja tarjota sen suoraan oman kuunteluporttinsa kautta.

Graafisilla asiakasohjelmilla voi etäohjata sing-box-instansseja, joissa API-palvelu on käynnissä. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) on API-palvelun uusi verkkoasiakas, jonka käyttökokemus on lähes sama kuin graafisten asiakasohjelmien. Julkinen versio on käytettävissä osoitteessa <http://sing-box-dashboard.sagernet.org> (lyhytosoite dash.sing-box.app).

**8**:

Uusi komento `sing-box api` toimii [API-palvelun](/configuration/service/api/) komentoriviasiakkaana. Se tarjoaa samat toiminnot kuin graafiset asiakasohjelmat ja hallintapaneeli.

**9**:

Uusilla palveluilla [USB/IP-palvelin](/configuration/service/usbip-server/) ja [USB/IP-asiakas](/configuration/service/usbip-client/) voi viedä ja tuoda USB-laitteita [USB/IP-protokollan](https://usbip.sourceforge.net/) kautta. Ne perustuvat [sing-usbip](https://github.com/SagerNet/sing-usbip)-kirjastoon, joka tukee laitteiden kytkemistä käytön aikana ja säilyttää yhteensopivuuden tavallisen USB/IP:n kanssa. Määrityksessä valittujen paikallisten laitteiden vienti (`provider: default`) toimii komentoriviltä Linuxissa, Windowsissa ja macOS:ssä ja vaatii korotetut käyttöoikeudet. macOS:ssä tarvitaan lisäksi CGO-koontiversio, ja järjestelmän eheyden suojaus on poistettava käytöstä. Asetuksella `provider: dynamic` graafiset asiakasohjelmat tai [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) tarjoavat laitteet ajon aikana API-palvelun kautta.

**10**:

Uusi [Hysteria Realm -palvelu](/configuration/service/hysteria-realm/) auttaa Hysteria2-asiakkaita ja -palvelimia löytämään toisensa NATin läpi. NATin takana olevat Hysteria2-palvelimet rekisteröityvät Realmiin saapuvien yhteyksien uudella [`realm`](/configuration/inbound/hysteria2/#realm)-kentällä. Asiakkaat muodostavat niihin yhteyden Realmin kautta lähtevien yhteyksien uudella [`realm`](/configuration/outbound/hysteria2/#realm)-kentällä. Asetus [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) rajoittaa Realm-yhteydet yhteen IP-versioon, ja [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ylläpitää UDP-porttiohjausta paikallisessa yhdyskäytävässä UPnP:n tai NAT-PMP:n avulla.

**11**:

Hysteria2-asiakasyhteydet jäljittelevät nyt oletuksena Chromen QUIC-kättelyä, mikä vaikeuttaa liikenteen tunnistamista kättelyn sormenjäljestä. Koska Chrome ei ilmoita tukevansa Ed25519:ää, kättely epäonnistuu Ed25519-varmenteita käyttävillä palvelimilla. Katso [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Lisäksi käyttöön tulivat [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) ja [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) sekä uusi QUIC-liikenteen naamiointimenetelmä `gecko` aiemman `salamander`-menetelmän rinnalle. Sen asetuksia [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) ja [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) voi muuttaa.

**12**:

Vastauksen vertailukentillä ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ja [`response_extra`](/configuration/dns/rule/#response_extra)) tarkistetaan arvioitu DNS-vastaus. Uusi [`match_response`](/configuration/dns/rule/#match_response)-kenttä määrää, käytetäänkö niitä. Kentät saavat arvonsa edeltävältä DNS-säännön [`evaluate`](/configuration/dns/rule_action/#evaluate)-toiminnolta. Arvioidun vastauksen voi myös palauttaa suoraan [`respond`](/configuration/dns/rule_action/#respond)-toiminnolla.

Toiminto `evaluate` voi antaa kullekin vastaukselle `tag`-tunnisteen. Näin useita arvioituja vastauksia voidaan säilyttää yhtä aikaa ja niistä voidaan valita haluttu tunnisteellisten `match_response`-sääntöjen avulla. Uusi [`race`](/configuration/dns/rule_action/#race)-kenttä mahdollistaa vastauksesta riippuvien sääntöjen rinnakkaisen tarkistuksen. Ensimmäinen täsmäävä sääntö tulee voimaan, ja loput kyselyt perutaan. Asetuksella `speculative` voidaan aloittaa `evaluate`- ja `route`-kyselyt jo ennen kuin rinnakkaisten sääntöjen tulokset ovat selvillä.

Tämän myötä DNS-sääntöjen vanhat osoitesuodatinkentät (`ip_cidr` ja `ip_is_private` ilman `match_response`-kenttää), vanha DNS-säännön toimintoasetus `strategy` ja vanha DNS-sääntöehto `rule_set_ip_cidr_accept_empty` ovat vanhentuneet. Kaikki kolme poistetaan sing-boxin versiossa 1.16.0. Katso [siirtymisohjeet](/migration/#siirrä-osoitesuodatuskentät-vastaustäsmäytykseen-migrate-address-filter-fields-to-response-matching).

**13**:

DNS-sääntöjen `ip_version` ja `query_type` sekä viitattujen sääntöjoukkojen `query_type` vaikuttavat nyt aina, kun DNS-sääntöjä arvioidaan. Tämä koskee myös sisäisiä nimihakuja, joita ei kohdisteta tietylle DNS-palvelimelle (esimerkiksi reitityssäännön `resolve`-toimintoa, jolle ei ole määritetty `server`-kenttää). Näitä kenttiä ei enää voi käyttää samassa DNS-määrityksessä kohdassa **12** vanhentuneiksi merkittyjen DNS-kenttien kanssa. Tällaiset määritykset hylätään käynnistyksen yhteydessä. Katso [siirtymisohjeet](/migration/#kenttien-ip_version-ja-query_type-toimintamuutokset-dns-säännöissä-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Sääntöjoukkojen täsmäytystä on aina kuvattu yhdistetyksi täsmäytykseksi, jossa joukon sääntöjen kenttien katsotaan kuuluvan joukkoon viittaavaan sääntöön. Kuvaus on kuitenkin selkeä vain silloin, kun joukossa on yksi `default`-sääntö ilman `invert`-asetusta. Yhdistettyä täsmäytystä käytetään nyt vain tässä tapauksessa. Kaikki muut viitatut sääntöjoukot käsitellään kuten `other field`, jolloin riittää, että jokin joukon säännöistä täsmää yksinään. Korjatuissa tapauksissa aiempi toiminta oli käytännössä määrittelemätöntä, odotusten vastaista ja vaikeasti ymmärrettävää. Emme siksi pidä muutosta yhteensopivuutta rikkovana, paitsi jos määritys toimi ilman, että sen tekijä ymmärsi syytä.

**15**:

Optimistinen DNS-välimuisti palauttaa vanhentuneen vastauksen heti ja päivittää sen taustalla. Tämä lyhentää toistuvien kyselyjen pisimpiä vasteaikoja. Toiminto otetaan käyttöön DNS-asetuksella [`optimistic`](/configuration/dns/#optimistic). Välimuistin voi säilyttää uudelleenkäynnistysten välillä välimuistitiedoston uudella [`store_dns`](/configuration/experimental/cache-file/#store_dns)-asetuksella. DNS-sääntöjen toiminnoissa ja reitityssäännön `resolve`-toiminnossa voi myös käyttää kyselykohtaista [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache)-kenttää.

DNS-asetus `independent_cache` ja välimuistitiedoston asetus `store_rdrc` (jonka korvaa `store_dns`) ovat nyt vanhentuneet. Molemmat poistetaan sing-boxin versiossa 1.16.0. Katso [siirtymisohjeet](/migration/#siirrä-riippumaton-dns-välimuisti-migrate-independent-dns-cache).

**16**:

Lisätty asetus [`dns.timeout`](/configuration/dns/#timeout), jonka voi ohittaa kyselykohtaisesti [DNS-säännön toiminnolla](/configuration/dns/rule_action/#timeout) tai [reitityssäännön `resolve`-toiminnolla](/configuration/route/rule_action/#timeout). Myös [`domain_resolver`](/configuration/shared/dial/#domain_resolver) sai uuden `timeout`-kentän.

**17**:

Uusi [mDNS-nimipalvelin](/configuration/dns/server/mdns/) lähettää kyselyt lähiverkkoon ryhmälähetyksinä. Oletuksena käytettävä [paikallinen DNS-palvelin](/configuration/dns/server/local/) selvittää myös `*.local.`-nimet sekä IPv4:n ja IPv6:n linkkipaikallisten osoitteiden käänteisnimet. Uudella [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain)-asetuksella yksiosaisia laitenimiä koskeviin kyselyihin vastataan [naapuritietojen](/configuration/shared/neighbor/) perusteella.

Uusi DNS-sääntöehto [`preferred_by`](/configuration/dns/rule/#preferred_by) täsmää verkkotunnuksiin, joita luetellut DNS-palvelimet pitävät ensisijaisina niminään. Tuetut palvelintyypit ovat `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` ja `resolved`.

**18**:

Uusilla sääntöehdoilla voi tunnistaa lähiverkon laitteita MAC-osoitteen ja laitenimen perusteella [naapurihaun](/configuration/shared/neighbor/) avulla. Toimintoa tuetaan Linuxissa ja macOS:ssä sekä Androidin ja macOS:n graafisissa asiakasohjelmissa.

Katso [reitityssääntö](/configuration/route/rule/#source_mac_address) ja [DNS-sääntö](/configuration/dns/rule/#source_mac_address).

**19**:

Saapuville TUN-yhteyksille on lisätty asetukset [`dns_mode`](/configuration/inbound/tun/#dns_mode) ja [`dns_address`](/configuration/inbound/tun/#dns_address). Oletustila `hijack` määrittää nyt liitännän DNS-asetukset järjestelmän omilla menetelmillä (Linuxissa `systemd-resolved`, Windowsissa ja Applen alustoilla liitäntäkohtainen DNS) ja ohjaa DNS-kyselyt sing-boxille järjestelmätasolla. Linuxissa käytetään `iproute2`-sääntöä tai nftablesin DNAT-muunnosta, jos `auto_redirect` on käytössä. Windowsissa käytetään WFP-suodattimia, jos `strict_route` on käytössä.

**20**:

Uusilla [UDP NAT](/configuration/shared/udp-nat/) -kentillä [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ja [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) määritetään NAT-osoitemuunnosten ja suodatuksen toimintatapa sekä UDP NAT -istuntojen enimmäismäärä saapuville TUN- ja TProxy-yhteyksille ja WireGuard-päätepisteelle.

**21**:

Toiminto `sniff` toimii nyt UDP-yhteyksien alustavassa sääntöjen tarkistuksessa.

Katso [alustava sääntöjen tarkistus](/configuration/shared/pre-match/#sniff).

**22**:

Uudella ylimmän tason [`http_clients`](/configuration/shared/http-client/)-asetuksella määritetään uudelleenkäytettäviä HTTP-asiakkaita (toteutus, versio, yhteyden muodostus, TLS sekä HTTP/2- ja QUIC-parametrit). Lähteviä HTTP-pyyntöjä tekevät komponentit – etäsääntöjoukot, varmenteiden tarjoajat ACME ja Cloudflare Origin CA sekä DERP:n `verify_client_url` – hyväksyvät nyt suoraan määritetyn HTTP-asiakasobjektin tai `http_clients`-luettelon kohteen tunnisteen. Ne korvaavat aiemmin kussakin komponentissa erikseen määritetyt yhteydenmuodostus- ja TLS-kentät.

Asetus [`route.default_http_client`](/configuration/route/#default_http_client) valitsee etäsääntöjoukkojen oletusasiakkaan. Aiempi varamenettely, jossa käytetään lähtevää oletusyhteyttä, kun `http_clients` on kokonaan tyhjä, on vanhentunut. Se poistetaan sing-boxin versiossa 1.16.0 yhdessä etäsääntöjoukkojen vanhan `download_detour`-asetuksen kanssa.

**23**:

QUIC-pohjaiset lähtevät yhteydet ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) ja [TUIC](/configuration/outbound/tuic/)) ja HTTP/2:ta tai HTTP/3:a käyttävät HTTP-asiakkaat käyttävät nyt yhteisiä [HTTP/2](/configuration/shared/http2/)- ja [QUIC](/configuration/shared/quic/)-parametreja.

Hysteria v1:n säätökentät `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ja `disable_mtu_discovery` ovat nyt vanhentuneet. Ne poistetaan sing-boxin versiossa 1.16.0.

**24**:

Suoraan TLS-määritykseen kirjoitetut ACME-asetukset ovat vanhentuneet. Ne korvaa [varmenteiden tarjoajajärjestelmä](/configuration/shared/certificate-provider/), johon viitataan uudella TLS-kentällä [`certificate_provider`](/configuration/shared/tls/#certificate_provider). [ACME](/configuration/shared/certificate-provider/acme/)-palveluntarjoajalle on lisätty asetukset `account_key`, `key_type`, `profile` (myös IP-osoitevarmenteille) ja `http_client`. [DNS-01-haasteen](/configuration/shared/dns01_challenge/) tarjoajille on lisätty asetukset `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` ja `override_domain`. Katso [siirtymisohjeet](/migration/#siirrä-sisäinen-acme-varmenteen-tarjoajaan-migrate-inline-acme-to-certificate-provider).

**25**:

Katso [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) ja [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Lisätty lähteviin TLS-yhteyksiin kentät [`spoof`](/configuration/shared/tls/#spoof) ja [`spoof_method`](/configuration/shared/tls/#spoof_method) sekä reitityssääntöjen toimintoihin kentät [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) ja [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Kun toiminto on käytössä, ennen varsinaista kättelyä lähetetään väärennetty ClientHello-viesti, jonka SNI on sallittujen luettelossa. Näin harhautetaan SNI:tä suodattavia verkkolaitteita. Toiminto vaatii Linuxissa ja macOS:ssä oikeudet `CAP_NET_RAW` ja `CAP_NET_ADMIN` tai pääkäyttäjän oikeudet sekä Windowsissa järjestelmänvalvojan oikeudet (ARM64:ää ei tueta).

**27**:

Lähtevien TLS-yhteyksien [`engine`](/configuration/shared/tls/#engine)-asetuksen uusi arvo `windows` ohjaa TLS-kättelyn Schannelille SSPI:n kautta Windowsin koontiversiosta 17763 alkaen.

Lähtevien TLS-yhteyksien `engine`-asetuksen uusi arvo `apple` ohjaa TLS-kättelyn `Network.framework`-kehyksen kautta. [HTTP-asiakkaan `engine`-asetuksen](/configuration/shared/http-client/#engine) uusi arvo `apple` ohjaa HTTP-pyynnöt `NSURLSession`-rajapinnan kautta.

**28**:

Uusi [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server)-kenttä käynnistää Tailscalen SSH-palvelimen tailnet-verkon portissa 22. Käyttöoikeudet määritetään Tailscalen hallintakonsolin SSH-käyttöoikeusluettelossa.

[Tailscale](/configuration/endpoint/tailscale/)-päätepisteet tukevat nyt myös [Taildropia](https://tailscale.com/kb/1106/taildrop). Vastaanotetut tiedostot tallennetaan [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)-asetuksella määritettyyn hakemistoon. Tiedostoja voi lähettää ja hallita graafisilla asiakasohjelmilla, hallintapaneelissa tai komennolla `sing-box api`.

**29**:

sing-boxin määritykselle on nyt saatavilla [JSON-skeema](/configuration/schema/), joka mahdollistaa automaattisen täydennyksen ja tarkistuksen yhteensopivissa editoreissa. Dokumentaation yhteydessä julkaistun skeeman voi valita uudella ylimmän tason `$schema`-kentällä. Uusi komento `sing-box schema` generoi skeeman, joka vastaa käytössä olevaa ohjelmatiedostoa ja sen käännöstunnisteita.

**30**:

Sääntöjoukon [`tag`](/configuration/rule-set/#tag)-kenttään voi nyt antaa luettelon tunnisteita, jolloin kerralla voi määrittää useita sääntöjoukkoja, joiden muut asetukset ovat samat. Kentässä `path` tai `url` oleva paikkamerkki `{tag}` korvataan kunkin joukon tunnisteella. Uudella [`initial_path`](/configuration/rule-set/#initial_path)-asetuksella määritetään etäsääntöjoukkojen alkusisältö.

**31**:

Uusi [sing-box for Desktop](/clients/desktop/) -asiakasohjelma tarjoaa saman käyttökokemuksen kuin muut sing-boxin viralliset graafiset asiakasohjelmat. Se on saatavilla Windows 10:lle ja uudemmille versioille (x64, x86 ja arm64) sekä Linuxille (x64, arm64 ja armv7l). Sen voi ladata [GitHubin julkaisusivulta](https://github.com/SagerNet/sing-box/releases).

**32**:

iOS:n [sing-box for Apple](/clients/apple/) -asiakasohjelmasta on saatavilla uusi versio laitteille, joiden käyttörajoitukset on murrettu. Se jaetaan `.deb`-pakettina iOS:n versiolle 15.0 ja uudemmille, joissa on käytössä rootless-jailbreak. Paketin voi ladata [GitHubin julkaisusivulta](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). App Store- ja TestFlight-versioista poiketen tällä versiolla voi käyttää laitteessa [Tailscalen SSH-palvelinta](/configuration/endpoint/tailscale/#ssh_server) ja [prosessiehtoja](/configuration/route/rule/#process_name) reititys- ja DNS-säännöissä.

**33**:

Linux-paketit ja Docker-levykuvat julkaistaan nyt neljällä kanavalla. Kanavat ovat `sing-box` / `latest` (vakaa julkaisu), `sing-box-beta` / `latest-beta` (vakaan version esijulkaisu), `sing-box-testing` / `latest-testing` (testaushaara) ja `sing-box-oldstable` / `latest-oldstable` (edellinen vakaa haara).

**34**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.14.0 kääntämiseen tarvitaan vähintään Go 1.25.

#### 1.14.0-rc.5

* Korjauksia ja parannuksia

#### 1.13.21

* Korjauksia ja parannuksia

#### 1.14.0-rc.4

* Korjauksia ja parannuksia

#### 1.13.20

* Korjauksia ja parannuksia

#### 1.14.0-rc.2

* Siirretty Applen alustojen asiakasohjelmat uudelle Apple-kehittäjätilille **1**
* Korjauksia ja parannuksia

**1**:

Profiilit ja asetukset eivät siirry automaattisesti macOS:n erillisversioon. Katso [siirtymisohjeet](/migration/#siirrä-macosn-erillisen-asiakasohjelman-tiedot-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Korjauksia ja parannuksia

#### 1.13.19

* Korjauksia ja parannuksia

#### 1.14.0-beta.16

* Korjauksia ja parannuksia

#### 1.14.0-beta.15

* Lisätty komento `api` **1**
* Lisätty Taildrop-tuki **2**
* Lisätty Tailscale-päätepisteen `listen_port`-asetus
* Korjauksia ja parannuksia

**1**:

Uusi komento `sing-box api` toimii [API-palvelun](/configuration/service/api/) komentoriviasiakkaana. Se tarjoaa samat toiminnot kuin graafiset asiakasohjelmat ja hallintapaneeli.

**2**:

[Tailscale](/configuration/endpoint/tailscale/)-päätepisteet tukevat nyt Tailscalen [Taildrop](https://tailscale.com/kb/1106/taildrop)-tiedostonjakoa. Vastaanotetut tiedostot tallennetaan uudella [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)-asetuksella määritettyyn hakemistoon (oletuksena `Taildrop`). Tiedostoja voi lähettää ja hallita graafisilla asiakasohjelmilla, hallintapaneelissa tai uudella komennolla `sing-box api`.

#### 1.14.0-beta.14

* Korjauksia ja parannuksia

#### 1.13.18

* Päivitetty naiveproxy versioon v150.0.7871.63-1
* Korjauksia ja parannuksia

#### 1.14.0-beta.10

* Korjauksia ja parannuksia

#### 1.14.0-beta.7

* Lisätty Hysteria2:een Chromen QUIC-sormenjäljen jäljittely **1**
* Päivitetty quic-go versioon v0.61.0
* Päivitetty tailscale versioon v1.102.1
* Päivitetty gvisor versioon 20260727.0
* Korjauksia ja parannuksia

**1**:

Hysteria2-asiakasyhteydet jäljittelevät nyt oletuksena Chromen QUIC-kättelyä, mikä vaikeuttaa liikenteen tunnistamista kättelyn sormenjäljestä. Koska Chrome ei ilmoita tukevansa Ed25519:ää, kättely epäonnistuu Ed25519-varmenteita käyttävillä palvelimilla. Katso [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Asiakkaan metatiedot jätetään oletuksena pois AnyTLS-pyynnöistä **1**
* Päivitetty naiveproxy versioon v150.0.7871.63-1
* Korjauksia ja parannuksia

**1**:

Havaitsimme, että AnyTLS-asiakas lähettää metatietoja, joita **avoimen lähdekoodin palvelin ei käytä**. Ilmoitusten mukaan jotkin palveluntarjoajat käyttävät näitä tietoja käyttäjien profilointiin ja syrjintään. Jätämme nyt metatiedot oletuksena tyhjiksi, ja voit mukauttaa niitä itse. Katso [AnyTLS-asiakkaan metatiedot](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Asiakkaan metatiedot jätetään oletuksena pois AnyTLS-pyynnöistä **1**
* Korjauksia ja parannuksia

**1**:

Havaitsimme, että AnyTLS-asiakas lähettää metatietoja, joita **avoimen lähdekoodin palvelin ei käytä**. Ilmoitusten mukaan jotkin palveluntarjoajat käyttävät näitä tietoja käyttäjien profilointiin ja syrjintään. Jätämme nyt metatiedot oletuksena tyhjiksi, ja voit mukauttaa niitä itse. Katso [AnyTLS-asiakkaan metatiedot](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Korjauksia ja parannuksia

#### 1.13.15

* Korjauksia ja parannuksia

#### 1.14.0-beta.2

* Lisätty [JSON Schema](/configuration/schema/) -tuki **1**
* Korjauksia ja parannuksia

**1**:

sing-boxin määritykselle on nyt saatavilla JSON-skeema, joka mahdollistaa automaattisen täydennyksen ja tarkistuksen yhteensopivissa editoreissa. Dokumentaation yhteydessä julkaistun skeeman voi valita uudella ylimmän tason `$schema`-kentällä. Uusi komento `sing-box schema` generoi skeeman, joka vastaa käytössä olevaa ohjelmatiedostoa ja sen käännöstunnisteita.

Olemme myös parantaneet JSON-editorin käytettävyyttä macOS:n, Androidin, Windowsin ja Linuxin graafisissa asiakasohjelmissa ja lisänneet skeemaan perustuvan automaattisen täydennyksen.

#### 1.14.0-beta.1

* Täsmennetty sääntöjoukkojen aiemmin määrittelemättömiä täsmäytyssääntöjä **1**
* Lisätty DNS-vastausten rinnakkainen arviointi **2**
* Korjauksia ja parannuksia

**1**:

Sääntöjoukkojen täsmäytystä on aina kuvattu yhdistetyksi täsmäytykseksi, jossa joukon sääntöjen kenttien katsotaan kuuluvan joukkoon viittaavaan sääntöön. Kuvaus on kuitenkin selkeä vain silloin, kun joukossa on yksi `default`-sääntö ilman `invert`-asetusta. Yhdistettyä täsmäytystä käytetään nyt vain tässä tapauksessa. Kaikki muut viitatut sääntöjoukot käsitellään kuten `other field`, jolloin riittää, että jokin joukon säännöistä täsmää yksinään. Korjatuissa tapauksissa aiempi toiminta oli käytännössä määrittelemätöntä, odotusten vastaista ja vaikeasti ymmärrettävää. Emme siksi pidä muutosta yhteensopivuutta rikkovana, paitsi jos määritys toimi ilman, että sen tekijä ymmärsi syytä.

**2**:

Toiminto [`evaluate`](/configuration/dns/rule_action/#evaluate) voi nyt antaa kullekin vastaukselle `tag`-tunnisteen. Näin useita arvioituja vastauksia voidaan säilyttää yhtä aikaa ja niistä voidaan valita haluttu tunnisteellisten [`match_response`](/configuration/dns/rule/#match_response)-sääntöjen avulla. Uusi [`race`](/configuration/dns/rule_action/#race)-kenttä mahdollistaa vastauksesta riippuvien sääntöjen rinnakkaisen tarkistuksen. Ensimmäinen täsmäävä sääntö tulee voimaan, ja loput kyselyt perutaan. Uudella asetuksella `speculative` voidaan aloittaa `evaluate`- ja `route`-kyselyt jo ennen kuin rinnakkaisten sääntöjen tulokset ovat selvillä. Tämä lyhentää viivettä, mutta osa kyselyistä voi jäädä hyödyntämättä.

#### 1.14.0-alpha.50

* Parannettu OpenVPN-yhteensopivuutta **1**
* Parannettu OpenConnect-yhteensopivuutta **2**
* Lisätty Fortinetin laitetarkistuksen tuki **3**
* Korjauksia ja parannuksia

**1**:

OpenVPN-asiakas ja -palvelin toimivat nyt entistä useammissa ympäristöissä. Ne tukevat kiinteän avaimen tilaa, useampia vanhoja salaus- ja tiivistemenetelmiä sekä OpenVPN-yhteensopivia tarkistuksia, jotka koskevat varmenteen käyttötarkoitusta, avaimen käyttöä ja laajennettua käyttöä sekä varmenneprofiilia. Ne tukevat myös aiempaa useampia OpenVPN-asetuksia, joilla määritetään tunnelin osoitteet, MSS-laskenta, toistonestoikkunat, ajastimet ja TLS:n uudelleenneuvottelu. Uusi [OpenVPN-DNS-palvelin](/configuration/dns/server/openvpn/) voi käyttää sekä uusia että vanhoja OpenVPN-palvelimilta saatuja DNS-asetuksia. sing-box-palvelin voi lähettää kumpaakin muotoa.

**2**:

OpenConnect-asiakas tukee nyt olemassa olevia todennusistuntoja, OIDC Bearer -todennusta, alustan ja AnyConnect-mobiililaitteen tunnistetietojen lisäkenttiä sekä AnyConnect-pakkausta. Myös MTU:ta, DPD:n ja uudelleenyhdistämisen ajoitusta, TCP-yhteyden ylläpitoa, TLS-luottamusta ja varmenteiden kiinnitystä voi säätää. Uusi [OpenConnect-DNS-palvelin](/configuration/dns/server/openconnect/) voi käyttää palvelimelta saatuja jaetun DNS:n nimipalvelimia ja erikseen sallittaessa myös yleisiä nimipalvelimia.

**3**:

[OpenConnect-asiakaspäätepiste](/configuration/endpoint/openconnect/) voi nyt lähettää Fortinetin laitetarkistuksen tulokset uudella [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check)-asetuksella.

#### 1.14.0-alpha.48

* Lisätty AnyConnectin kertakirjautumistuki **1**
* Lisätty [työpöytäasiakkaan](/clients/desktop/) Linux-tuki **2**
* Korjauksia ja parannuksia

**1**:

[OpenConnect-asiakaspäätepiste](/configuration/endpoint/openconnect/) tukee nyt Cisco AnyConnect -palvelinten kertakirjautumista (SSO) sing-boxin graafisissa asiakasohjelmissa.

**2**:

[sing-box for Desktop](/clients/desktop/) on nyt saatavilla Linuxille (x64, arm64 ja armv7l) [GitHubin julkaisusivulta](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Lisätty OpenVPN-asiakkaan ja -palvelimen tuki **1**
* Lisätty OpenConnect-asiakkaan tuki **2**
* Korjauksia ja parannuksia

**1**:

Uudet päätepisteet [OpenVPN-asiakas](/configuration/endpoint/openvpn-client/) ja [OpenVPN-palvelin](/configuration/endpoint/openvpn-server/) ovat yhteensopivia tavallisten OpenVPN-asiakkaiden ja -palvelinten kanssa. Asiakkaan vuorovaikutteinen todennus onnistuu sing-boxin graafisissa asiakasohjelmissa ja [hallintapaneelissa](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Uusi [OpenConnect-asiakaspäätepiste](/configuration/endpoint/openconnect/) tukee Cisco AnyConnect-, GlobalProtect-, Fortinet-, F5-, Pulse Connect Secure- ja Juniper Network Connect -VPN-palvelimia. Vuorovaikutteinen todennus onnistuu sing-boxin graafisissa asiakasohjelmissa ja [hallintapaneelissa](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Lisätty sääntöjoukkoihin usean tunnisteen tuki **1**
* Lisätty uusia UDP:n NAT-asetuksia **2**
* Korjauksia ja parannuksia

**1**:

Sääntöjoukon [`tag`](/configuration/rule-set/#tag)-kenttään voi nyt antaa luettelon tunnisteita, jolloin kerralla voi määrittää useita sääntöjoukkoja, joiden muut asetukset ovat samat. Kentässä `path` tai `url` oleva paikkamerkki `{tag}` korvataan kunkin joukon tunnisteella.

**2**:

Uusilla [UDP NAT](/configuration/shared/udp-nat/) -kentillä [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ja [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) määritetään NAT-osoitemuunnosten ja suodatuksen toimintatapa sekä UDP NAT -istuntojen enimmäismäärä saapuville TUN- ja TProxy-yhteyksille ja WireGuard-päätepisteelle.

#### 1.14.0-alpha.45

* Parannettu Windows-asiakasohjelmaa **1**
* Korjauksia ja parannuksia

**1**:

[Windows-asiakasohjelmassa](/clients/desktop/) on nyt päivitystoiminto ja tuki sing-box-profiilien sekä JSON-tiedostojen jakamiselle Windowsin omalla jakotoiminnolla. Myös Tailscalen SSH-pääte on korjattu. Graafisessa asiakasohjelmassa [Tailscalen SSH-palvelin](/configuration/endpoint/tailscale/#ssh_server) voi nyt avata istunnon kenelle tahansa paikalliselle käyttäjälle. Komentoriviasiakkaassa istuntoja voi edelleen avata vain käyttäjälle, jonka oikeuksin sing-box toimii. Lisäksi määritykset, joissa käytetään verkkotoimintoihin liittymättömiä käyttöoikeuksia, hylätään nyt oletuksena. Ne voi sallia suojaamattomassa tilassa.

#### 1.14.0-alpha.44

* Esitelty [uusi Windows-asiakasohjelmamme](/clients/desktop/) **1**
* Korjauksia ja parannuksia

**1**:

Uusi [Windows-asiakasohjelma](/clients/desktop/) tarjoaa saman käyttökokemuksen kuin muut sing-boxin viralliset graafiset asiakasohjelmat. Se on saatavilla Windows 10:lle ja uudemmille versioille (x64, x86 ja arm64). Asennusohjelman voi ladata [GitHubin julkaisusivulta](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Lisätty verkon nimiavaruuksien tuki **1**
* Korjauksia ja parannuksia

**1**:

Uudella [`network_namespaces`](/configuration/network-namespace/)-asetuksella määritetään Linuxin verkon nimiavaruudet saapuville ja lähteville yhteyksille. Nimiavaruuksiin viitataan tunnisteella TUNin uudessa [`netns`](/configuration/inbound/tun/#netns)-kentässä sekä [kuuntelun](/configuration/shared/listen/#netns) ja [yhteyden muodostamisen](/configuration/shared/dial/#netns) nykyisissä `netns`-kentissä.

Tyyppi [`unshare`](/configuration/network-namespace/unshare/) luo nimiavaruuden käynnistyksen yhteydessä ilman pääkäyttäjän oikeuksia. Näin sing-box voi tarjota ilman pääkäyttäjän oikeuksia TUN-liitännän ja sen `auto_route`- ja `auto_redirect`-toiminnot nimiavaruudessa, johon pääsee komennolla `nsenter`.

#### 1.14.0-alpha.42

* Korjauksia ja parannuksia

#### 1.14.0-alpha.41

* Lisätty bridge-tuki Windowsille **1**
* Lisätty lähteviin bridge-yhteyksiin `preferred_by`-tuki **2**
* Lisätty mahdollisuus rajoittaa Hysteria2:n Realm-yhteyksien IP-versiota **3**
* Lisätty Hysteria2:n Realm-yhteyksiin porttiohjaus **4**
* Korjauksia ja parannuksia

**1**:

Lähtevä [`bridge`](/configuration/outbound/bridge/)-yhteys on nyt tuettu Windowsissa. Toteutus käyttää WinDivertiä ja vaatii järjestelmänvalvojan oikeudet.

**2**:

Lähtevä [`bridge`](/configuration/outbound/bridge/)-yhteys toimii nyt reitityssäännön [`preferred_by`](/configuration/route/rule/#preferred_by)-ehdon kanssa. Suosittelemme käyttämään ehtoa `preferred_by` rajaamaan `route`-säännön soveltamista. Ehto täsmää vain [alustavassa sääntöjen tarkistuksessa](/configuration/shared/pre-match/) ja rajaa pois paikalliset osoitteet, joita ei voi reitittää.

**3**:

Saapuvien ja lähtevien yhteyksien uusi [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version)-kenttä rajaa Realm-yhteydet (STUN, NAT-läpikulun avaus ja sen avulla muodostettu QUIC-reitti) yhteen IP-versioon.

**4**:

Saapuvien ja lähtevien yhteyksien uusi [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping)-kenttä ylläpitää UDP-porttiohjausta paikallisessa yhdyskäytävässä UPnP:n tai NAT-PMP:n avulla. Tämä parantaa NAT-läpikulun avauksen luotettavuutta toimintoa tukevien yhdyskäytävien takana.

#### 1.14.0-alpha.40

* Lisätty lähtevä bridge-yhteys **1**
* Korjauksia ja parannuksia

**1**:

Uusi lähtevä `bridge`-yhteys vastaa L3-tasolla lähtevää `direct`-yhteyttä. Se välittää L3-liikenteen (TCP, UDP ja ICMP) TUN-liitännästä tai muista L3-päätepisteistä suoraan ulos verkkoliitännän kautta ilman muunnosta L3-tasolta L4-tasolle. Toiminto vaatii korotetut käyttöoikeudet, ja sitä tuetaan Linuxissa, macOS:ssä, Androidissa pääkäyttäjän oikeuksin ja iOS:ssä, jos käyttörajoitukset on murrettu.

Katso [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Lisätty L3-tason edelleenlähetys **1**
* Korjauksia ja parannuksia

**1**:

sing-boxin versiossa 1.13.0 lisättyä ICMP-välitystukea on laajennettu. Saapuvien L3-yhteyksien (TUN, WireGuard ja Tailscale) TCP- ja UDP-liikenteen voi nyt välittää suoraan WireGuard- ja Tailscale-päätepisteisiin L3-tasolla ilman muunnosta L4-tasolle.

Katso [alustava sääntöjen tarkistus](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Lisätty Snell-protokollan tuki **1**
* Korjauksia ja parannuksia

**1**:

Surge uskoo, että [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) voi pysyä piilossa, jos sen lähdekoodi pidetään suljettuna ja sen leviäminen rajallisena. Vuonna 2026 tämä on jo mahdotonta. Snellillä on silti etuja, joita muilla satunnaiselta näyttävää liikennettä tuottavilla protokollilla ei ole. Se tukee esimerkiksi vuorottelua siten, että TCP:n toiminta säilyy kaikilta osin, ja sen liikenteen ominaisuudet vaihtelevat. Niinpä [toteutimme Snellin Go-kielellä](https://github.com/SagerNet/sing-snell), jotta pyörää ei tarvitsisi keksiä uudelleen. Toteutus sisältää kaikki ominaisuudet version 5 QUIC-välityspalvelinta lukuun ottamatta. Sen toiminta vastaa virallista toteutusta mahdollisimman tarkasti, ja suorituskyky on vähintään samaa tasoa.

Katso [saapuvat Snell-yhteydet](/configuration/inbound/snell/) ja [lähtevät Snell-yhteydet](/configuration/outbound/snell/).

#### 1.13.14

* Korjauksia ja parannuksia

#### 1.14.0-alpha.33

* Lisätty versio iOS-laitteille, joiden käyttörajoitukset on murrettu **1**
* Korjauksia ja parannuksia

**1**:

iOS:n [sing-box for Apple](/clients/apple/) -asiakasohjelmasta on saatavilla uusi versio laitteille, joiden käyttörajoitukset on murrettu. Se jaetaan `.deb`-pakettina iOS:n versiolle 15.0 ja uudemmille, joissa on käytössä rootless-jailbreak. Paketin voi ladata [GitHubin julkaisusivulta](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). App Store- ja TestFlight-versioista poiketen tällä versiolla voi käyttää laitteessa [Tailscalen SSH-palvelinta](/configuration/endpoint/tailscale/#ssh_server) ja [prosessiehtoja](/configuration/route/rule/#process_name) (esimerkiksi `process_name`, `process_path` ja `user`) reititys- ja DNS-säännöissä.

#### 1.14.0-alpha.32

* Lisätty API-palveluun hallintapaneelin tuki **1**
* Lisätty USB/IP-palvelu **2**
* Korjauksia ja parannuksia

**1**:

[sing-boxin API-palvelu](/configuration/service/api/) voi nyt ladata ja päivittää [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard)-sovelluksen ja tarjota sen suoraan oman kuunteluporttinsa kautta. Toiminto määritetään uudella [`dashboard`](/configuration/service/api/#dashboard)-asetuksella.

**2**:

Uusilla palveluilla [USB/IP-palvelin](/configuration/service/usbip-server/) ja [USB/IP-asiakas](/configuration/service/usbip-client/) voi viedä ja tuoda USB-laitteita [USB/IP-protokollan](https://usbip.sourceforge.net/) kautta. Ne perustuvat [sing-usbip](https://github.com/SagerNet/sing-usbip)-kirjastoon, joka tukee laitteiden kytkemistä käytön aikana ja säilyttää yhteensopivuuden tavallisen USB/IP:n kanssa. Määrityksessä valittujen paikallisten laitteiden vienti (`provider: default`) toimii komentoriviltä Linuxissa, Windowsissa ja macOS:ssä ja vaatii korotetut käyttöoikeudet. macOS:ssä tarvitaan lisäksi CGO-koontiversio, ja järjestelmän eheyden suojaus on poistettava käytöstä. Asetuksella `provider: dynamic` macOS:n ja Androidin graafiset asiakasohjelmat tai [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) tarjoavat laitteet ajon aikana API-palvelun kautta.

#### 1.14.0-alpha.31

* Korjauksia ja parannuksia

#### 1.14.0-alpha.30

* Esitelty sing-boxin API-palvelu **1**
* Lisätty etäohjaus Applen alustoille ja Androidille **2**
* Esitelty sing-box Dashboard **3**
* Korjauksia ja parannuksia

**1**:

Uusi [sing-boxin API-palvelu](/configuration/service/api/) on gRPC-palvelin, jolla voi seurata ja ohjata käynnissä olevaa sing-box-instanssia. Se tarjoaa saman rajapinnan, jota graafiset asiakasohjelmat käyttävät paikallisesti. Sen kautta voi seurata palvelun tilaa, lokeja ja yhteyksiä, hallita lähtevien yhteyksien ryhmiä (valinta ja URL-testit) ja Clash-tilaa sekä käyttää työkaluja, kuten verkon laatutestejä, STUN-testejä ja Tailscale-toimintoja.

**2**:

Applen alustojen ja Androidin graafisilla asiakasohjelmilla voi nyt etäohjata sing-box-instansseja, joissa API-palvelu on käynnissä. Etäpalvelimia (URL-osoite ja jaettu salaisuus) hallitaan asetuksissa. Tämän jälkeen hallintapaneelissa sekä loki-, yhteys-, ryhmä- ja työkalusivuilla voi siirtyä paikallisen palvelun ja etäinstanssien välillä.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) on API-palvelun uusi verkkoasiakas, jonka käyttökokemus on lähes sama kuin graafisten asiakasohjelmien. Julkinen versio on käytettävissä osoitteessa <http://sing-box-dashboard.sagernet.org> (lyhytosoite dash.sing-box.app).

#### 1.14.0-alpha.29

* Korjauksia ja parannuksia

#### 1.13.13

* Korjauksia ja parannuksia

#### 1.14.0-alpha.27

* Lisätty Tailscalen SSH-palvelin **1**
* Korjauksia ja parannuksia

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server)-päätepisteisiin on lisätty [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server)-kenttä, joka käynnistää Tailscalen SSH-palvelimen tailnet-verkon portissa 22. Käyttöoikeudet määritetään Tailscalen hallintakonsolin SSH-käyttöoikeusluettelossa, joka liittää kunkin yhteyden paikalliseen käyttäjään. Toiminta vaihtelee alustoittain, eikä iOS:ää tai tvOS:ää vielä tueta. Arvo voi olla `true` (vastaa arvoa `{ "enabled": true }`) tai objekti, joka määrittää lisäksi kentät [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) ja [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Lisätty Hysteria2:een gecko-naamiointi **1**
* Korjauksia ja parannuksia

**1**:

[Saapuville](/configuration/inbound/hysteria2/#obfstype) ja [lähteville](/configuration/outbound/hysteria2/#obfstype) Hysteria2-yhteyksille on lisätty uusi QUIC-liikenteen naamiointimenetelmä `gecko` nykyisen `salamander`-menetelmän rinnalle. Geckossa voi määrittää kentät [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (oletus 512) ja [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (oletus 1200).

#### 1.14.0-alpha.25

* Peruttu Tailscale-päätepisteen yhteydenmuodostuskenttien merkitseminen vanhentuneiksi ja poistettu `control_http_client` **1**
* Korjauksia ja parannuksia

**1**:

Versiossa `1.14.0-alpha.13` lisätty [Tailscale](/configuration/endpoint/tailscale/)-päätepisteiden `control_http_client`-kenttä on poistettu, eikä [yhteydenmuodostuskenttiä](/configuration/endpoint/tailscale/#dial-kentät-dial-fields) enää pidetä vanhentuneina.

#### 1.13.12

* Päivitetty naiveproxy versioon v148.0.7778.96-1
* Korjauksia ja parannuksia

#### 1.14.0-alpha.22

* Lisätty Hysteria Realm -palvelu ja Hysteria2:n NAT-läpikulun tuki **1**
* Korjauksia ja parannuksia

**1**:

Uusi [Hysteria Realm -palvelu](/configuration/service/hysteria-realm/) auttaa Hysteria2-asiakkaita ja -palvelimia löytämään toisensa NATin läpi. NATin takana olevat Hysteria2-palvelimet rekisteröityvät Realmiin saapuvien yhteyksien uudella [`realm`](/configuration/inbound/hysteria2/#realm)-kentällä. Asiakkaat muodostavat niihin yhteyden Realmin kautta lähtevien yhteyksien uudella [`realm`](/configuration/outbound/hysteria2/#realm)-kentällä.

#### 1.14.0-alpha.21

* TUNin DNS-tilaa voi nyt mukauttaa, ja liitännän DNS-kyselyt ohjataan oletuksena sing-boxille **1**
* Lisätty mDNS-nimipalvelin **2**
* Lisätty DNS-sääntöehto `preferred_by` **3**
* Lisätty paikalliseen DNS-palvelimeen laitenimien selvitys naapuritietojen perusteella **4**
* Päivitetty NaiveProxy versioon 148.0.7778.96-1
* Lisätty uusia TLS-väärennösmenetelmiä ja tuki reitityssääntöjen toiminnoille **5**
* Korjauksia ja parannuksia

**1**:

Saapuville TUN-yhteyksille on lisätty asetukset [`dns_mode`](/configuration/inbound/tun/#dns_mode) ja [`dns_address`](/configuration/inbound/tun/#dns_address). Oletustila `hijack` määrittää nyt liitännän DNS-asetukset järjestelmän omilla menetelmillä (Linuxissa `systemd-resolved`, Windowsissa ja Applen alustoilla liitäntäkohtainen DNS) ja ohjaa DNS-kyselyt sing-boxille järjestelmätasolla. Linuxissa käytetään `iproute2`-sääntöä tai nftablesin DNAT-muunnosta, jos `auto_redirect` on käytössä. Windowsissa käytetään WFP-suodattimia, jos `strict_route` on käytössä.

**2**:

Uusi [mDNS-nimipalvelin](/configuration/dns/server/mdns/) lähettää kyselyt lähiverkkoon ryhmälähetyksinä. Oletuksena käytettävä [paikallinen DNS-palvelin](/configuration/dns/server/local/) selvittää myös `*.local.`-nimet sekä IPv4:n ja IPv6:n linkkipaikallisten osoitteiden käänteisnimet.

**3**:

Uusi DNS-sääntöehto [`preferred_by`](/configuration/dns/rule/#preferred_by) täsmää verkkotunnuksiin, joita luetellut DNS-palvelimet pitävät ensisijaisina niminään. Tuetut palvelintyypit ovat `hosts`, `local`, `mdns`, `tailscale` ja `resolved`. Esimerkkisivut [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) ja [Resolved](/configuration/dns/server/resolved/) on päivitetty käyttämään tätä ehtoa aiemman yhdistelmän `evaluate` + `ip_accept_any` + `respond` sijaan.

**4**:

Paikalliseen DNS-palvelimeen on lisätty [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain)-asetus. Kun yksiosaiseen laitenimeen liittyy jokin luettelon päätteistä (joiden alussa on `.`), A- ja AAAA-kyselyihin vastataan [naapuritietojen](/configuration/shared/neighbor/) perusteella kysymättä ylemmän tason palvelimelta. Esimerkki asetuksen arvosta on `[".", ".lan"]`.

**5**:

Lisätty [väärennösmenetelmät](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` ja `wrong-timestamp` sekä reitityssääntöjen toimintoihin [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) ja [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). Niillä voi ottaa TLS-väärennökset käyttöön sääntökohtaisesti ilman lähtevän yhteyden TLS-asetuksia.

#### 1.14.0-alpha.20

* Korjauksia ja parannuksia

#### 1.14.0-alpha.19

* Kommentit säilyvät muotoilun yhteydessä
* Lisätty lähteviin SSH-yhteyksiin salaus-, MAC- ja avaintenvaihtoalgoritmien asetukset **1**
* Lisätty DNS-kyselyjen aikakatkaisuasetukset **2**
* Korjauksia ja parannuksia

**1**:

Katso [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Lisätty asetus [`dns.timeout`](/configuration/dns/#timeout), jonka voi ohittaa kyselykohtaisesti [DNS-säännön toiminnolla](/configuration/dns/rule_action/#timeout) tai [reitityssäännön `resolve`-toiminnolla](/configuration/route/rule_action/#timeout). Myös [`domain_resolver`](/configuration/shared/dial/#domain_resolver) sai uuden `timeout`-kentän.

#### 1.14.0-alpha.18

* Lisätty Windowsin TLS-toteutus **1**
* Korjauksia ja parannuksia

**1**:

Lähtevien TLS-yhteyksien [`engine`](/configuration/shared/tls/#engine)-asetuksen uusi arvo `windows` ohjaa TLS-kättelyn Schannelille SSPI:n kautta. Toiminto on käytettävissä Windowsin koontiversiosta 17763 alkaen (Windows 10:n versio 1809, Windows Server 2019 tai uudempi). TLS 1.3 voidaan neuvotella käyttöön vasta Windows 11:ssä, Windows Server 2022:ssa ja niitä uudemmissa versioissa.

#### 1.13.11

* Korjattu versiossa 1.13.9 ilmennyt prosessihaun virhe
* Korjauksia ja parannuksia

#### 1.14.0-alpha.16

* Lisätty ACME-profiilien tuki IP-osoitevarmenteille **1**
* Korjauksia ja parannuksia

**1**:

Katso [ACME varmenteiden tarjoajana](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Korjattu versiossa 1.13.9 ilmennyt prosessihaun virhe

#### 1.14.0-alpha.15

* Lisätty Tailscalen DNS-palveluun hakutoimialueiden tuki **1**
* Korjauksia ja parannuksia

**1**:

Katso [Tailscalen DNS-palvelin](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Korjauksia ja parannuksia

#### 1.14.0-alpha.13

* Yhtenäistetty HTTP-asiakas **1**
* Lisätty Applen HTTP- ja TLS-toteutukset **2**
* Yhtenäistetty HTTP/2- ja QUIC-parametrit **3**
* Lisätty TLS-väärennösten tuki **4**
* Korjauksia ja parannuksia

**1**:

Uudella ylimmän tason [`http_clients`](/configuration/shared/http-client/)-asetuksella määritetään uudelleenkäytettäviä HTTP-asiakkaita (toteutus, versio, yhteyden muodostus, TLS sekä HTTP/2- ja QUIC-parametrit). Lähteviä HTTP-pyyntöjä tekevät komponentit – etäsääntöjoukot, varmenteiden tarjoajat ACME ja Cloudflare Origin CA sekä DERP:n `verify_client_url` ja Tailscalen `control_http_client` – hyväksyvät nyt suoraan määritetyn HTTP-asiakasobjektin tai `http_clients`-luettelon kohteen tunnisteen. Ne korvaavat aiemmin kussakin komponentissa erikseen määritetyt yhteydenmuodostus- ja TLS-kentät.

Asetus [`route.default_http_client`](/configuration/route/#default_http_client) valitsee etäsääntöjoukkojen oletusarvoisen HTTP-asiakkaan. Jos arvo on tyhjä, käytetään luettelon `http_clients` ensimmäistä kohdetta. Aiempi varamenettely, jossa käytetään lähtevää oletusyhteyttä, kun `http_clients` on kokonaan tyhjä, on vanhentunut. Se poistetaan sing-boxin versiossa 1.16.0 yhdessä etäsääntöjoukkojen vanhan `download_detour`-asetuksen ja Tailscale-päätepisteiden vanhojen yhteydenmuodostuskenttien kanssa.

**2**:

Applen alustoilla uusi `apple`-toteutus on saatavilla erikseen kahdessa kohdassa

* [HTTP-asiakkaan `engine`-asetus](/configuration/shared/http-client/#engine) ohjaa HTTP-pyynnöt `NSURLSession`-rajapinnan kautta.
* Lähtevien TLS-yhteyksien [`engine`](/configuration/shared/tls/#engine)-asetus ohjaa TLS-kättelyn `Network.framework`-kehyksen kautta asiakkaan suorissa TCP-pohjaisissa TLS-yhteyksissä.

Molempien toteutusten alustarajoitukset on kuvattu kunkin kentän ohjeissa.

**3**:

QUIC-pohjaiset lähtevät yhteydet ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) ja [TUIC](/configuration/outbound/tuic/)) ja HTTP/2:ta tai HTTP/3:a käyttävät HTTP-asiakkaat käyttävät nyt yhteisiä [HTTP/2](/configuration/shared/http2/)- ja [QUIC](/configuration/shared/quic/)-parametreja (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` ja `disable_path_mtu_discovery`).

Hysteria v1:n säätökentät `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ja `disable_mtu_discovery` ovat nyt vanhentuneet. Ne poistetaan sing-boxin versiossa 1.16.0.

**4**:

Lisätty lähteviin TLS-yhteyksiin kentät [`spoof`](/configuration/shared/tls/#spoof) ja [`spoof_method`](/configuration/shared/tls/#spoof_method). Kun toiminto on käytössä, ennen varsinaista kättelyä lähetetään väärennetty ClientHello-viesti, jonka SNI on sallittujen luettelossa. Näin harhautetaan SNI:tä suodattavia verkkolaitteita. Toiminto vaatii Linuxissa ja macOS:ssä oikeudet `CAP_NET_RAW` ja `CAP_NET_ADMIN` tai pääkäyttäjän oikeudet sekä Windowsissa järjestelmänvalvojan oikeudet (ARM64:ää ei tueta). IP-osoitteet eivät kelpaa palvelinnimiksi.

#### 1.14.0-alpha.12

* Korjattu fake-ip-DNS-palvelin palauttamaan SUCCESS, kun osoitetyyppiä ei ole määritetty
* Korjauksia ja parannuksia

#### 1.13.8

* Päivitetty naiveproxy versioon v147.0.7727.49-1
* Korjattu fake-ip-DNS-palvelin palauttamaan SUCCESS, kun osoitetyyppiä ei ole määritetty
* Korjauksia ja parannuksia

#### 1.14.0-alpha.11

* Lisätty optimistinen DNS-välimuisti **1**
* Päivitetty NaiveProxy versioon 147.0.7727.49
* Korjauksia ja parannuksia

**1**:

Optimistinen DNS-välimuisti palauttaa vanhentuneen vastauksen heti ja päivittää sen taustalla. Tämä lyhentää toistuvien kyselyjen pisimpiä vasteaikoja. Toiminto otetaan käyttöön DNS-asetuksella [`optimistic`](/configuration/dns/#optimistic). Välimuistin voi säilyttää uudelleenkäynnistysten välillä välimuistitiedoston uudella [`store_dns`](/configuration/experimental/cache-file/#store_dns)-asetuksella. DNS-sääntöjen toiminnoissa ja reitityssäännön `resolve`-toiminnossa voi myös käyttää kyselykohtaista [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache)-kenttää.

DNS-asetus `independent_cache` ja välimuistitiedoston asetus `store_rdrc` (jonka korvaa `store_dns`) ovat nyt vanhentuneet. Molemmat poistetaan sing-boxin versiossa 1.16.0. Katso [siirtymisohjeet](/migration/#siirrä-riippumaton-dns-välimuisti-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Lisätty DNS-sääntöjen `evaluate`-toiminto ja vastauksen vertailukentät **1**
* `ip_version` ja `query_type` vaikuttavat nyt myös sisäisiin DNS-hakuihin **2**
* Lisätty `package_name_regex`-ehto reitityssääntöihin, DNS-sääntöihin ja sääntöjoukkojen sääntöihin **3**
* Lisätty saapuvien cloudflared-yhteyksien tuki **4**
* Korjauksia ja parannuksia

**1**:

Vastauksen vertailukentillä ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ja [`response_extra`](/configuration/dns/rule/#response_extra)) tarkistetaan arvioitu DNS-vastaus. Uusi [`match_response`](/configuration/dns/rule/#match_response)-kenttä määrää, käytetäänkö niitä. Kentät saavat arvonsa edeltävältä DNS-säännön [`evaluate`](/configuration/dns/rule_action/#evaluate)-toiminnolta. Arvioidun vastauksen voi myös palauttaa suoraan [`respond`](/configuration/dns/rule_action/#respond)-toiminnolla.

Tämän myötä DNS-sääntöjen vanhat osoitesuodatinkentät (`ip_cidr` ja `ip_is_private` ilman `match_response`-kenttää), vanha DNS-säännön toimintoasetus `strategy` ja vanha DNS-sääntöehto `rule_set_ip_cidr_accept_empty` ovat vanhentuneet. Kaikki kolme poistetaan sing-boxin versiossa 1.16.0. Katso [siirtymisohjeet](/migration/#siirrä-osoitesuodatuskentät-vastaustäsmäytykseen-migrate-address-filter-fields-to-response-matching).

**2**:

DNS-sääntöjen `ip_version` ja `query_type` sekä viitattujen sääntöjoukkojen `query_type` vaikuttavat nyt aina, kun DNS-sääntöjä arvioidaan. Tämä koskee myös sisäisiä nimihakuja, joita ei kohdisteta tietylle DNS-palvelimelle (esimerkiksi reitityssäännön `resolve`-toimintoa, jolle ei ole määritetty `server`-kenttää). Näitä kenttiä ei enää voi käyttää samassa DNS-määrityksessä kohdassa **1** vanhentuneiksi merkittyjen DNS-kenttien kanssa. Tällaiset määritykset hylätään käynnistyksen yhteydessä. Katso [siirtymisohjeet](/migration/#kenttien-ip_version-ja-query_type-toimintamuutokset-dns-säännöissä-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Katso [reitityssääntö](/configuration/route/rule/#package_name_regex), [DNS-sääntö](/configuration/dns/rule/#package_name_regex) ja [sääntöjoukon sääntö](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Katso [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Korjauksia ja parannuksia

#### 1.13.6

* Korjauksia ja parannuksia

#### 1.14.0-alpha.8

* Lisätty Hysteria2:een BBR-profiili ja portinvaihtovälin satunnaistaminen **1**
* Korjauksia ja parannuksia

**1**:

Katso [saapuvat Hysteria2-yhteydet](/configuration/inbound/hysteria2/#bbr_profile) ja [lähtevät Hysteria2-yhteydet](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Korjauksia ja parannuksia

#### 1.14.0-alpha.7

* Korjauksia ja parannuksia

#### 1.13.4

* Korjauksia ja parannuksia

#### 1.14.0-alpha.4

* Siirretty ACME-tuki osaksi varmenteiden tarjoajajärjestelmää **1**
* Lisätty varmenteiden tarjoajaksi Cloudflare Origin CA **2**
* Lisätty varmenteiden tarjoajaksi Tailscale **3**
* Korjauksia ja parannuksia

**1**:

Katso [varmenteen tarjoaja](/configuration/shared/certificate-provider/) ja [siirtymisohjeet](/migration/#siirrä-sisäinen-acme-varmenteen-tarjoajaan-migrate-inline-acme-to-certificate-provider).

**2**:

Katso [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Katso [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Lisätty julkaisuun OpenWrt:n ja Alpinen APK-paketit **1**
* Siirretty tuki myös macOS 10.13 High Sierraan **2**
* Lisätty OCM-palveluun Responses API:n WebSocket-tuki **3**
* Korjauksia ja parannuksia

**1**:

Alpinen APK-tiedostojen nimissä käytetään tunnistetta `linux`, jotta ne erottuvat OpenWrt:n APK-tiedostoista, joiden etuliite on `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Vanhemmille macOS-versioille tarkoitetut ohjelmatiedostot (päätteellä `-legacy-macos-10.13`) tukevat nyt macOS 10.13 High Sierraa. Ne on käännetty Go-versiolla 1.25, johon on lisätty [SagerNet/go-projektin](https://github.com/SagerNet/go) korjaukset.

**3**:

Katso [OCM](/configuration/service/ocm).

#### 1.12.24

* Korjauksia ja parannuksia

#### 1.14.0-alpha.2

* Lisätty julkaisuun OpenWrt:n ja Alpinen APK-paketit **1**
* Siirretty tuki myös macOS 10.13 High Sierraan **2**
* Lisätty OCM-palveluun Responses API:n WebSocket-tuki **3**
* Korjauksia ja parannuksia

**1**:

Alpinen APK-tiedostojen nimissä käytetään tunnistetta `linux`, jotta ne erottuvat OpenWrt:n APK-tiedostoista, joiden etuliite on `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Vanhemmille macOS-versioille tarkoitetut ohjelmatiedostot (päätteellä `-legacy-macos-10.13`) tukevat nyt macOS 10.13 High Sierraa. Ne on käännetty Go-versiolla 1.25, johon on lisätty [SagerNet/go-projektin](https://github.com/SagerNet/go) korjaukset.

**3**:

Katso [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Lisätty sääntöehdot `source_mac_address` ja `source_hostname` **1**
* Lisätty TUN-asetukset `include_mac_address` ja `exclude_mac_address` **2**
* Päivitetty NaiveProxy versioon 145.0.7632.159 **3**
* Korjauksia ja parannuksia

**1**:

Uusilla sääntöehdoilla voi tunnistaa lähiverkon laitteita MAC-osoitteen ja laitenimen perusteella naapurihaun avulla. Toimintoa tuetaan Linuxissa ja macOS:ssä sekä Androidin ja macOS:n graafisissa asiakasohjelmissa.

Katso [reitityssääntö](/configuration/route/rule/#source_mac_address), [DNS-sääntö](/configuration/dns/rule/#source_mac_address) ja [naapurihaku](/configuration/shared/neighbor/).

**2**:

Voit rajata TUN-reitityksen tiettyihin laitteisiin tai jättää laitteita sen ulkopuolelle MAC-osoitteen perusteella. Toimintoa tuetaan vain Linuxissa, kun `auto_route` ja `auto_redirect` ovat käytössä.

Katso [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Kyseessä on Project S:n ylläpitämä Chromiumin lähdekoodipäivitys. Se ei ole NaiveProxyn virallinen päivitys.

#### 1.13.2

* Korjauksia ja parannuksia

#### 1.13.1

* Korjauksia ja parannuksia

#### 1.12.14

* Siirretty korjauksia vanhempaan versioon

#### 1.13.0

Tärkeimmät muutokset version 1.12 jälkeen

* Lisätty lähtevien NaiveProxy-yhteyksien tuki **1**
* Lisätty `auto_redirect`-toimintoon alustava sääntöjen tarkistus **2**
* Parannettu `auto_redirect`-toimintoa **3**
* Lisätty mahdollisuus käyttää Chrome Root Store -varmennevarastoa **4**
* Lisätty uusia asetuksia ACME:n DNS-01-haasteen tarjoajille **5**
* Lisätty wifi-yhteyden tilatietojen tuki Linuxissa ja Windowsissa **6**
* Lisätty TLS-asetuksiin käyrien suosituimmuusjärjestys, julkisen avaimen SHA-256-tiivisteen kiinnitys, mTLS ja ECH:n `query_server_name` **7**
* Lisätty kTLS-tuki **8**
* Lisätty ICMP-kaikupyyntöjen (ping) välitystuki **9**
* Lisätty sääntöehdot `interface_address`, `network_interface_address` ja `default_interface_address` **10**
* Lisätty reitityssäännön ehto `preferred_by` **11**
* Parannettu `local`-tyypin DNS-palvelinta **12**
* Lisätty kuuntelu- ja yhteydenmuodostuskenttiin asetukset `disable_tcp_keep_alive`, `tcp_keep_alive` ja `tcp_keep_alive_interval` **13**
* Lisätty yhteydenmuodostuskenttiin asetus `bind_address_no_port` **14**
* Lisätty Tailscale-päätepisteeseen järjestelmän verkkoliitännän, välityspalvelimen ja tunnisteiden ilmoittamisen asetukset **15**
* Lisätty Claude Code Multiplexer -palvelu **16**
* Lisätty OpenAI Codex Multiplexer -palvelu **17**
* Uudistettu Applen alustojen ja Androidin graafisen käyttöliittymän toteutus
* Lisätty Applen alustoille ja Androidille mahdollisuus jakaa määrityksiä [QRS:n](https://github.com/qifi-dev/qrs) kautta
* Lisätty Androidille mahdollisuus estää VPN:n tunnistaminen Xposedin avulla
* Poistettu version go1.23 tuki **18**
* Poistettu Android-version 5.0 tuki **19**
* Päivitetty uTLS versioon v1.8.2 **20**
* Päivitetty quic-go versioon v0.59.0
* Päivitetty gVisor versioon v20250811
* Päivitetty Tailscale versioon v1.92.4

**1**:

Lähtevät NaiveProxy-yhteydet tukevat nyt QUICia, ECH:ta, UDP-liikennettä TCP:n kautta ja säädettävää QUIC-ruuhkanhallintaa.

Käytettävissä vain Applen alustoilla, Androidissa, Windowsissa ja joillakin Linux-arkkitehtuureilla. Jokainen Windows-julkaisu sisältää tiedoston `libcronet.dll`. Varmista, että tiedosto on samassa hakemistossa kuin `sing-box.exe` tai jossakin `PATH`-ympäristömuuttujassa mainitussa hakemistossa.

Katso [lähtevät NaiveProxy-yhteydet](/configuration/outbound/naive/).

**2**:

Asetuksella `auto_redirect` voi nyt ohjata yhteyksiä sing-boxin ohi reitityssääntöjen perusteella.

Tätä varten on lisätty uusi sääntötoiminto `bypass`. Jos sääntö täsmää alustavassa tarkistuksessa, yhteys muodostetaan suoraan sing-boxin ohi.

Toiminto edellyttää Linuxia, jossa `auto_redirect` on käytössä.

Katso [alustava sääntöjen tarkistus](/configuration/shared/pre-match/) ja [sääntötoiminto](/configuration/route/rule_action/#bypass).

**3**:

Yhteensopivuusongelmien korjaamiseksi `auto_redirect` hylkää nyt MPTCP-yhteydet oletuksena. Uudella `exclude_mptcp`-asetuksella voit ohjata ne sing-boxin ohi.

Lisätty iproute2-varasääntö, joka tarkistetaan järjestelmän oletussääntöjen (32766: main, 32767: default) jälkeen. Se ohjaa liikenteen sing-boxin reititystauluun, jos järjestelmän tauluista ei löydy reittiä. Säännön indeksiä voi muuttaa `auto_redirect_iproute2_fallback_rule_index`-asetuksella (oletus 32768).

Katso [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Varmennevaraston voi nyt valita kahdesta vaihtoehdosta, jotka ovat uusi `chrome` ja aiempi `mozilla`. Kummastakin varastosta suodatetaan pois Kiinassa toimivien varmentajien varmenteet.

Katso [varmenne](/configuration/certificate/#store).

**5**:

Katso [DNS-01-haaste](/configuration/shared/dns01_challenge/).

**6**:

sing-box voi nyt seurata wifi-yhteyden tilaa Linuxissa ja Windowsissa, joten reitityssäännöissä voi käyttää ehtoja `wifi_ssid` ja `wifi_bssid`.

Katso [wifi-yhteyden tila](/configuration/shared/wifi-state/).

**7**:

Katso [TLS](/configuration/shared/tls/).

**8**:

Saapuville TLS-yhteyksille on lisätty asetukset `kernel_tx` ja `kernel_rx`. Niillä TLS-käsittelyn voi siirtää ytimelle `splice(2)`-järjestelmäkutsun avulla, kun käytössä on Linux 5.1 tai uudempi ja TLS 1.3.

Katso [TLS](/configuration/shared/tls/).

**9**:

sing-box voi nyt välittää ICMP-kaikupyyntöjä (ping). Reitityssäännöissä voi käyttää uutta verkkotyyppiä `icmp`. Välitys toimii saapuvista TUN-, WireGuard- ja Tailscale-yhteyksistä lähteviin Direct-, WireGuard- ja Tailscale-yhteyksiin. Myös `reject`-toiminto voi vastata ICMP-kaikupyyntöihin.

**10**:

Reitityssäännöissä, DNS-säännöissä ja sääntöjoukoissa voi nyt käyttää uusia ehtoja, jotka perustuvat verkkoliitäntöjen IP-osoitteisiin.

**11**:

Ehto täsmää lähtevien yhteyksien ensisijaisiin reitteihin. Tailscalessa näitä ovat MagicDNS-verkkotunnukset ja vertaislaitteiden sallitut IP-osoitteet, WireGuardissa vertaislaitteiden sallitut IP-osoitteet.

**12**:

Tyypin `local` DNS-palvelin käyttää nyt alustan omaa nimenselvitystä. Applen alustoilla käytössä on `getaddrinfo`/libresolv ja Linuxissa systemd-resolvedin D-Bus-rajapinta. Tämän voi poistaa käytöstä uudella `prefer_go`-asetuksella.

Katso [paikallinen DNS](/configuration/dns/server/local/).

**13**:

TCP-yhteyden ensimmäisen ylläpitoviestin oletusviive on lyhentynyt 10 minuutista 5 minuuttiin.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Lisätty Linuxin pistokeasetuksen `IP_BIND_ADDRESS_NO_PORT` tuki, kun yhteys sidotaan erikseen määritettyyn lähdeosoitteeseen.

Näin samaa lähdeporttia voi käyttää useissa yhteyksissä, mikä parantaa skaalautuvuutta, kun välityspalvelimella on paljon samanaikaisia yhteyksiä.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#bind_address_no_port).

**15**:

Tailscale-päätepiste voi nyt luoda järjestelmään TUN-liitännän ja käsitellä liikennettä suoraan. Saapuville välitysyhteyksille on lisätty asetukset `relay_server_port` ja `relay_server_static_endpoints` sekä ACL-tunnisteiden ilmoittamiseen asetus `advertise_tags`.

Katso [Tailscale-päätepiste](/configuration/endpoint/tailscale/).

**16**:

CCM-palvelun (Claude Code Multiplexer) avulla voit käyttää paikallista Claude Code -tilaustasi etänä omilla tunnuksilla ilman, että etäasiakkaat tarvitsevat OAuth-todennusta.

Katso [CCM](/configuration/service/ccm).

**17**:

Katso [OCM](/configuration/service/ocm).

**18**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.13.0 kääntämiseen tarvitaan vähintään Go 1.24.

**19**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-box 1.13.0 on viimeinen Android-versiota 5.0 tukeva versio. Tuki on saatavilla vain erillisessä vanhoille laitteille tarkoitetussa koontiversiossa (päätteellä `-legacy-android-5`).

Erilliset ohjelmatiedostot vaativat nyt vähintään Android-version 6.0, sillä Termux edellyttää Android-versiota 7.0 tai uudempaa.

**20**:

Tämä päivitys korjaa Chromen version 120 ja uudempien versioiden sormenjäljistä puuttuneen täytelaajennuksen.

Dokumentaatioon on myös lisätty varoitus uTLS:n sormenjälkiin liittyvistä haavoittuvuuksista. Arkkitehtuurin perustavanlaatuisten rajoitusten vuoksi uTLS:ää ei suositella sensuurin kiertämiseen. Käytä NaiveProxya TLS-sormenjälkiin perustuvan tunnistamisen torjumiseen.

#### 1.12.23

* Korjauksia ja parannuksia

#### 1.13.0-rc.5

* Lisätty lähteviin NaiveProxy-yhteyksiin arkkitehtuurien `mipsle`, `mips64le`, `riscv64` ja `loong64` tuki

#### 1.12.22

* Korjauksia ja parannuksia

#### 1.13.0-rc.3

* Korjauksia ja parannuksia

#### 1.12.21

* Korjauksia ja parannuksia

#### 1.13.0-rc.2

* Korjauksia ja parannuksia

#### 1.12.20

* Korjauksia ja parannuksia

#### 1.13.0-rc.1

* Korjauksia ja parannuksia

#### 1.12.19

* Korjauksia ja parannuksia

#### 1.13.0-beta.8

* Lisätty `auto_redirect`-toimintoon reitityksen varasääntö **1**
* Korjauksia ja parannuksia

**1**:

Lisätty iproute2-varasääntö, joka tarkistetaan järjestelmän oletussääntöjen (32766: main, 32767: default) jälkeen. Se ohjaa liikenteen sing-boxin reititystauluun, jos järjestelmän tauluista ei löydy reittiä.

Säännön indeksiä voi muuttaa `auto_redirect_iproute2_fallback_rule_index`-asetuksella (oletus 32768).

#### 1.12.18

* Lisätty `auto_redirect`-toimintoon reitityksen varasääntö **1**
* Korjauksia ja parannuksia

**1**:

Lisätty iproute2-varasääntö, joka tarkistetaan järjestelmän oletussääntöjen (32766: main, 32767: default) jälkeen. Se ohjaa liikenteen sing-boxin reititystauluun, jos järjestelmän tauluista ei löydy reittiä.

Säännön indeksiä voi muuttaa `auto_redirect_iproute2_fallback_rule_index`-asetuksella (oletus 32768).

#### 1.13.0-beta.6

* Päivitetty uTLS versioon v1.8.2 **1**
* Korjauksia ja parannuksia

**1**:

Tämä päivitys korjaa Chromen version 120 ja uudempien versioiden sormenjäljistä puuttuneen täytelaajennuksen.

Dokumentaatioon on myös lisätty varoitus uTLS:n sormenjälkiin liittyvistä haavoittuvuuksista. Arkkitehtuurin perustavanlaatuisten rajoitusten vuoksi uTLS:ää ei suositella sensuurin kiertämiseen. Käytä NaiveProxya TLS-sormenjälkiin perustuvan tunnistamisen torjumiseen.

#### 1.12.17

* Päivitetty uTLS versioon v1.8.2 **1**
* Korjauksia ja parannuksia

**1**:

Tämä päivitys korjaa Chromen version 120 ja uudempien versioiden sormenjäljistä puuttuneen täytelaajennuksen.

Dokumentaatioon on myös lisätty varoitus uTLS:n sormenjälkiin liittyvistä haavoittuvuuksista. Arkkitehtuurin perustavanlaatuisten rajoitusten vuoksi uTLS:ää ei suositella sensuurin kiertämiseen. Käytä NaiveProxya TLS-sormenjälkiin perustuvan tunnistamisen torjumiseen.

#### 1.13.0-beta.5

* Korjauksia ja parannuksia

#### 1.12.16

* Korjauksia ja parannuksia

#### 1.13.0-beta.4

* Lisätty Applen alustoille ja Androidille mahdollisuus jakaa määrityksiä [QRS:n](https://github.com/qifi-dev/qrs) kautta
* Lisätty Androidille mahdollisuus estää VPN:n tunnistaminen Xposedin avulla
* Päivitetty quic-go versioon v0.59.0
* Korjauksia ja parannuksia

#### 1.13.0-beta.2

* Lisätty yhteydenmuodostuskenttiin asetus `bind_address_no_port` **1**
* Korjauksia ja parannuksia

**1**:

Lisätty Linuxin pistokeasetuksen `IP_BIND_ADDRESS_NO_PORT` tuki, kun yhteys sidotaan erikseen määritettyyn lähdeosoitteeseen.

Näin samaa lähdeporttia voi käyttää useissa yhteyksissä, mikä parantaa skaalautuvuutta, kun välityspalvelimella on paljon samanaikaisia yhteyksiä.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Lisätty Tailscale-päätepisteeseen järjestelmän verkkoliitännän tuki **1**
* Korjauksia ja parannuksia

**1**:

Tailscale-päätepiste voi nyt luoda järjestelmään TUN-liitännän ja käsitellä liikennettä suoraan.

Katso [Tailscale-päätepiste](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Korjauksia ja parannuksia

#### 1.13.0-alpha.36

* Palattu quic-go-versioon v0.57.1
* Korjauksia ja parannuksia

#### 1.13.0-alpha.35

* Lisätty `auto_redirect`-toimintoon alustava sääntöjen tarkistus **1**
* Korjauksia ja parannuksia

**1**:

Asetuksella `auto_redirect` voi nyt ohjata yhteyksiä sing-boxin ohi reitityssääntöjen perusteella.

Tätä varten on lisätty uusi sääntötoiminto `bypass`. Jos sääntö täsmää alustavassa tarkistuksessa, yhteys muodostetaan suoraan sing-boxin ohi.

Toiminto edellyttää Linuxia, jossa `auto_redirect` on käytössä.

Katso [alustava sääntöjen tarkistus](/configuration/shared/pre-match/) ja [sääntötoiminto](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Lisätty mahdollisuus käyttää Chrome Root Store -varmennevarastoa **1**
* Lisätty uusia asetuksia ACME:n DNS-01-haasteen tarjoajille **2**
* Lisätty wifi-yhteyden tilatietojen tuki Linuxissa ja Windowsissa **3**
* Päivitetty naiveproxy versioon 143.0.7499.109
* Päivitetty quic-go versioon v0.58.0
* Päivitetty tailscale versioon v1.92.4
* Poistettu version go1.23 tuki **4**
* Poistettu Android-version 5.0 tuki **5**

**1**:

Varmennevaraston voi nyt valita kahdesta vaihtoehdosta, jotka ovat uusi `chrome` ja aiempi `mozilla`. Kummastakin varastosta suodatetaan pois Kiinassa toimivien varmentajien varmenteet.

Katso [varmenne](/configuration/certificate/#store).

**2**:

Katso [DNS-01-haaste](/configuration/shared/dns01_challenge/).

**3**:

sing-box voi nyt seurata wifi-yhteyden tilaa Linuxissa ja Windowsissa, joten reitityssäännöissä voi käyttää ehtoja `wifi_ssid` ja `wifi_bssid`.

Katso [wifi-yhteyden tila](/configuration/shared/wifi-state/).

**4**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.13.0 kääntämiseen tarvitaan vähintään Go 1.24.

**5**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-box 1.13.0 on viimeinen Android-versiota 5.0 tukeva versio. Tuki on saatavilla vain erillisessä vanhoille laitteille tarkoitetussa koontiversiossa (päätteellä `-legacy-android-5`).

Erilliset ohjelmatiedostot vaativat nyt vähintään Android-version 6.0, sillä Termux edellyttää Android-versiota 7.0 tai uudempaa.

#### 1.12.14

* Korjauksia ja parannuksia

#### 1.13.0-alpha.33

* Korjauksia ja parannuksia

#### 1.13.0-alpha.32

* Poistettu lähtevien NaiveProxy-yhteyksien `certificate_public_key_sha256`-asetus **1**
* Korjauksia ja parannuksia

**1**:

Itse allekirjoitetut varmenteet muuttavat liikenteen käyttäytymistä merkittävästi. Tämä vesittää NaiveProxyn tavoitteen vaikeuttaa liikenteen analysointia. Tämän ja ylläpitokustannusten vuoksi itse allekirjoitettujen varmenteiden käyttöä helpottamaan suunnitellun `certificate_public_key_sha256`-asetuksen tukea ei ole syytä jatkaa.

#### 1.13.0-alpha.31

* Lisätty lähteviin NaiveProxy-yhteyksiin QUIC-tuki **1**
* Lisätty NaiveProxyyn QUIC-ruuhkanhallinnan asetus **2**
* Korjauksia ja parannuksia

**1**:

Lähtevät NaiveProxy-yhteydet tukevat nyt QUICia.

Katso [lähtevät NaiveProxy-yhteydet](/configuration/outbound/naive/#quic).

**2**:

Saapuvien ja lähtevien NaiveProxy-yhteyksien QUIC-ruuhkanhallinta-algoritmin voi nyt valita. Vaihtoehtoihin kuuluvat BBR ja BBRv2.

Katso [saapuvat NaiveProxy-yhteydet](/configuration/inbound/naive/#quic_congestion_control) ja [lähtevät NaiveProxy-yhteydet](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Lisätty lähteviin NaiveProxy-yhteyksiin ECH-tuki **1**
* Lisätty asetus `tls.ech.query_server_name` **2**
* Korjattu lähtevien NaiveProxy-yhteyksien toiminta Windowsissa **3**
* Lisätty OpenAI Codex Multiplexer -palvelu **4**
* Korjauksia ja parannuksia

**1**:

Katso [lähtevät NaiveProxy-yhteydet](/configuration/outbound/naive/#tls).

**2**:

Katso [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Jokainen Windows-julkaisu sisältää nyt tiedoston `libcronet.dll`. Varmista, että tiedosto on samassa hakemistossa kuin `sing-box.exe` tai jossakin `PATH`-ympäristömuuttujassa mainitussa hakemistossa.

**4**:

Katso [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Lisätty lähteviin NaiveProxy-yhteyksiin UDP-liikenteen välitys TCP:n kautta **1**
* Korjauksia ja parannuksia

**1**:

Katso [lähtevät NaiveProxy-yhteydet](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Lisätty lähtevien NaiveProxy-yhteyksien tuki **1**
* Lisätty yhteydenmuodostuskenttiin asetukset `disable_tcp_keep_alive`, `tcp_keep_alive` ja `tcp_keep_alive_interval` **2**
* Lyhennetty TCP-yhteyden ensimmäisen ylläpitoviestin oletusviivettä 10 minuutista 5 minuuttiin
* Päivitetty quic-go versioon v0.57.1
* Korjauksia ja parannuksia

**1**:

Käytettävissä vain Applen alustoilla, Androidissa, Windowsissa ja joillakin Linux-arkkitehtuureilla.

Katso [lähtevät NaiveProxy-yhteydet](/configuration/outbound/naive/).

**2**:

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#tcp_keep_alive).

* __Valitettavasti emme voi tällä hetkellä vahvistuttaa macOS-asiakasohjelman erillisversiota Applella muista kuin teknisistä syistä. Koska järjestelmälaajennukset tarvitsevat allekirjoituksen toimiakseen, olemme joutuneet keskeyttämään erillisversion julkaisun tilapäisesti.__

__Aiomme ratkaista App Store -julkaisun ongelman ja julkaista uuden erillisen työpöytäasiakkaan. Siihen asti saatavilla ovat vain TestFlightin asiakasohjelmat, ellet kuulu Apple Developer Program -ohjelmaan ja käännä ohjelmaa itse lähdekoodista.__

#### 1.12.13

* Korjattu saapuvien Naive-yhteyksien toiminta
* Korjauksia ja parannuksia

__Valitettavasti emme voi tällä hetkellä vahvistuttaa macOS-asiakasohjelman erillisversiota Applella muista kuin teknisistä syistä. Koska järjestelmälaajennukset tarvitsevat allekirjoituksen toimiakseen, olemme joutuneet keskeyttämään erillisversion julkaisun tilapäisesti.__

__Aiomme ratkaista App Store -julkaisun ongelman ja julkaista uuden erillisen työpöytäasiakkaan. Siihen asti saatavilla ovat vain TestFlightin asiakasohjelmat, ellet kuulu Apple Developer Program -ohjelmaan ja käännä ohjelmaa itse lähdekoodista.__

#### 1.12.12

* Korjauksia ja parannuksia

#### 1.13.0-alpha.26

* Päivitetty quic-go versioon v0.55.0
* Korjattu Hysteria2:n muistivuoto
* Korjauksia ja parannuksia

#### 1.12.11

* Korjauksia ja parannuksia

#### 1.13.0-alpha.24

* Lisätty Claude Code Multiplexer -palvelu **1**
* Korjauksia ja parannuksia

**1**:

CCM-palvelun (Claude Code Multiplexer) avulla voit käyttää paikallista Claude Code -tilaustasi etänä omilla tunnuksilla ilman, että etäasiakkaat tarvitsevat OAuth-todennusta.

Katso [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Korjattu MPTCP-yhteensopivuus **1**
* Korjauksia ja parannuksia

**1**:

Yhteensopivuusongelmien korjaamiseksi `auto_redirect` hylkää nyt MPTCP-yhteydet oletuksena. Uudella `exclude_mptcp`-asetuksella voit ohjata ne sing-boxin ohi.

Katso [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Päivitetty uTLS versioon v1.8.1 **1**
* Korjauksia ja parannuksia

**1**:

Tämä päivitys korjaa kriittisen virheen, jonka vuoksi jäljitellyt Chromen sormenjäljet voitiin tunnistaa. Katso <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Päivitetty uTLS versioon v1.8.1 **1**
* Korjauksia ja parannuksia

**1**:

Tämä päivitys korjaa kriittisen virheen, jonka vuoksi jäljitellyt Chromen sormenjäljet voitiin tunnistaa. Katso <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Korjattu asiakasasetuksista puuttunut mTLS-tuki **1**
* Korjauksia ja parannuksia

Katso [TLS](/configuration/shared/tls/).

#### 1.12.9

* Korjauksia ja parannuksia

#### 1.13.0-alpha.16

* Lisätty TLS-asetuksiin käyrien suosituimmuusjärjestys, julkisen avaimen SHA-256-tiivisteen kiinnitys ja mTLS **1**
* Korjauksia ja parannuksia

Katso [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Päivitetty quic-go versioon v0.54.0
* Päivitetty gVisor versioon v20250811
* Päivitetty Tailscale versioon v1.86.5
* Korjauksia ja parannuksia

#### 1.12.8

* Korjauksia ja parannuksia

#### 1.13.0-alpha.11

* Korjauksia ja parannuksia

#### 1.12.5

* Korjauksia ja parannuksia

#### 1.13.0-alpha.10

* Parannettu kTLS-tukea **1**
* Korjauksia ja parannuksia

**1**:

kTLS on nyt yhteensopiva muiden mukautettujen TLS-toteutusten kuin uTLS:n kanssa.

#### 1.12.4

* Korjauksia ja parannuksia

#### 1.12.3

* Korjauksia ja parannuksia

#### 1.12.2

* Korjauksia ja parannuksia

#### 1.12.1

* Korjauksia ja parannuksia

#### 1.12.0

* Uudistettu DNS-palvelinten toteutus **1**
* Lisätty verkkotunnusten nimenselvitysasetukset**2**
* Lisätty reititysasetuksiin ja lähtevien yhteyksien TLS-asetuksiin TLS-liikenteen ja TLS-tietueiden pilkkominen **3**
* Lisätty varmenneasetukset **4**
* Lisätty Tailscale-päätepiste ja -DNS-palvelin **5**
* Poistettu version go1.22 tuki **6**
* Lisätty AnyTLS-protokolla **7**
* Siirrytty standardikirjaston ECH-toteutukseen **8**
* Lisätty NTP-liikenteen tunnistus **9**
* Lisätty saapuviin ShadowTLS-yhteyksiin SNI-jokerimerkkien tuki **10**
* Parannettu `auto_redirect`-toimintoa **11**
* Lisätty kuuntelijoiden ohjausasetukset **12**
* Lisätty DERP-palvelu **13**
* Lisätty Resolved-palvelu ja -DNS-palvelin **14**
* Lisätty SSM API -palvelu **15**
* Lisätty TUNiin takaisinkytkentäosoitteiden tuki **16**
* Parannettu TUNin suorituskykyä Applen alustoilla **17**
* Päivitetty quic-go versioon v0.52.0
* Päivitetty gVisor versioon 20250319.0
* Päivitetty graafisten asiakasohjelmien saatavuustiedot sovelluskaupoissa **18**

**1**:

DNS-palvelinten toteutusta on uudistettu suorituskyvyn ja skaalautuvuuden parantamiseksi.

Katso [DNS-palvelin](/configuration/dns/server/).

Katso siirtymisohjeet kohdasta [Siirtyminen uusiin DNS-palvelinmuotoihin](/migration/#siirry-uusiin-dns-palvelinmuotoihin-migrate-to-new-dns-server-formats).

Vanhojen muotojen tuki poistetaan sing-boxin versiossa 1.14.0.

**2**:

Vanhat `outbound`-DNS-säännöt ovat vanhentuneet, ja ne voi korvata uudella `domain_resolver`-asetuksella.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#domain_resolver) ja [reititys](/configuration/route/#default_domain_resolver).

Katso siirtymisohjeet kohdasta [Lähtevän yhteyden DNS-sääntöehtojen siirtäminen nimenselvitykseen](/migration/#siirrä-outboundin-dns-sääntökohdat-verkkotunnuksen-selvittäjään-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Katso [reititystoiminto](/configuration/route/rule_action/#tls_fragment) ja [TLS](/configuration/shared/tls/).

**4**:

Uusilla varmenneasetuksilla voi hallita luotettujen varmentajien X.509-varmenteiden oletusluetteloa.

Korjattu virhe, jonka vuoksi Go ei lukenut Androidin luotettuja varmenteita oikein järjestelmän varmenneluettelosta.

Voit myös käyttää Mozillan ylläpitämää varmenneluetteloa tai lisätä luotettuja varmenteita itse.

Katso [varmenne](/configuration/certificate/).

**5**:

Katso [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.12.0 kääntämiseen tarvitaan vähintään Go 1.23.

Windows 7:n käyttäjille tarkoitetut vanhojen järjestelmien ohjelmatiedostot käännetään jatkossakin Go-versiolla 1.23 ja [MetaCubeX/go-projektin](https://github.com/MetaCubeX/go) korjauksilla.

**7**:

Uuden AnyTLS-protokollan kerrotaan häivyttävän TLS-välitykselle ominaisia liikennepiirteitä. Se sisältää uuden multipleksointimenetelmän.

Katso [saapuvat AnyTLS-yhteydet](/configuration/inbound/anytls/) ja [lähtevät AnyTLS-yhteydet](/configuration/outbound/anytls/).

**8**:

Katso [TLS](/configuration/shared/tls).

Käännöstunnistetta `with_ech` ei enää tarvita, joten se on poistettu.

**9**:

Katso [protokollan tunnistus](/configuration/route/sniff/).

**10**:

Katso [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Toiminto `auto_redirect` korjaa nyt TUNin ja Dockerin siltaverkkojen väliset yhteensopivuusongelmat. Katso [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Kuuntelukentissä voi nyt määrittää asetukset `bind_interface`, `routing_mark` ja `reuse_addr`.

Katso [kuuntelukentät](/configuration/shared/listen/).

**13**:

DERP-palvelu on [derperin](https://pkg.go.dev/tailscale.com/cmd/derper) kaltainen Tailscalen DERP-palvelin.

Katso [DERP-palvelu](/configuration/service/derp/).

**14**:

Resolved-palvelu jäljittelee systemd-resolvedin D-Bus-palvelua. Se vastaanottaa DNS-asetuksia muilta ohjelmilta (esimerkiksi NetworkManagerilta) ja tarjoaa DNS-nimenselvityksen.

Katso [Resolved-palvelu](/configuration/service/resolved/) ja [Resolved-DNS-palvelin](/configuration/dns/server/resolved/).

**15**:

SSM API -palvelu on Shadowsocks-palvelinten hallintaan tarkoitettu REST-rajapintapalvelin.

Katso [SSM API -palvelu](/configuration/service/ssm-api/).

**16**:

TUN sisältää nyt SideStoren StosVPN-toteutuksen.

Katso [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Olemme parantaneet saapuvien TUN-yhteyksien suorituskykyä merkittävästi Applen alustoilla, erityisesti gVisor-pinossa.

Seuraavat tulokset mitattiin M4-sirulla varustetulla MacBook Prolla [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go)-työkalulla.

| Versio | Pino | MTU | Lähetys | Lataus |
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

sing-box-appien päivittämisessä App Storessa ja Play Kaupassa on edelleen ongelmia. Nykyisten appien palauttamista pidetään mahdottomana, kunnes kirjoitamme ne uudelleen ja lähetämme ne uudestaan tarkistettaviksi. Tämän julkaisun jälkeen tiedotamme asiasta vain, jos saamme uutta tietoa.

### 1.11.15

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.32

* Parannettu TUNin suorituskykyä Applen alustoilla **1**
* Korjauksia ja parannuksia

**1**:

Olemme parantaneet saapuvien TUN-yhteyksien suorituskykyä merkittävästi Applen alustoilla, erityisesti gVisor-pinossa.

### 1.11.14

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.24

* Asetukset `tls_fragment` ja `tls_record_fragment` voi nyt ottaa käyttöön samanaikaisesti **1**
* Lisätty pilkkomisasetukset myös TLS-asiakkaan määritykseen **2**
* Korjauksia ja parannuksia

**1**:

Vain virheenkorjaukseen. Suosittelemme poistamaan toiminnon käytöstä, jos tietueiden pilkkominen toimii.

Katso [reititystoiminto](/configuration/route/rule_action/#tls_fragment).

**2**:

Katso [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Lisätty TUNiin takaisinkytkentäosoitteiden tuki **1**
* Lisätty ssm-api-palveluun välimuistituki **2**
* Korjauksia ja parannuksia

**1**:

TUN sisältää nyt SideStoren StosVPN-toteutuksen.

Katso [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Katso [SSM API -palvelu](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Korjattu DERP-palvelusta puuttunut `home`-asetus **1**
* Korjauksia ja parannuksia

**1**:

Voit nyt valita DERP:n etusivun sisällön samaan tapaan kuin derperin `-home`-valitsimella.

Katso [DERP](/configuration/service/derp/#home).

### 1.11.13

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.17

* Päivitetty quic-go versioon v0.52.0
* Korjauksia ja parannuksia

#### 1.12.0-beta.15

* Lisätty DERP-palvelu **1**
* Lisätty Resolved-palvelu ja -DNS-palvelin **2**
* Lisätty SSM API -palvelu **3**
* Korjauksia ja parannuksia

**1**:

DERP-palvelu on [derperin](https://pkg.go.dev/tailscale.com/cmd/derper) kaltainen Tailscalen DERP-palvelin.

Katso [DERP-palvelu](/configuration/service/derp/).

**2**:

Resolved-palvelu jäljittelee systemd-resolvedin D-Bus-palvelua. Se vastaanottaa DNS-asetuksia muilta ohjelmilta (esimerkiksi NetworkManagerilta) ja tarjoaa DNS-nimenselvityksen.

Katso [Resolved-palvelu](/configuration/service/resolved/) ja [Resolved-DNS-palvelin](/configuration/dns/server/resolved/).

**3**:

SSM API -palvelu on Shadowsocks-palvelinten hallintaan tarkoitettu REST-rajapintapalvelin.

Katso [SSM API -palvelu](/configuration/service/ssm-api/).

### 1.11.11

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.13

* Lisätty reititysasetukset TLS-tietueiden pilkkomiseen **1**
* Lisätty Tailscalesta puuttunut `accept_routes`-asetus **2**
* Korjauksia ja parannuksia

**1**:

Katso [reititystoiminto](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Katso [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Lisätty kuuntelijoiden ohjausasetukset **1**
* Korjauksia ja parannuksia

**1**:

Kuuntelukentissä voi nyt määrittää asetukset `bind_interface`, `routing_mark` ja `reuse_addr`.

Katso [kuuntelukentät](/configuration/shared/listen/).

### 1.11.10

* Lähtevää `block`-yhteyttä ei enää pidetä vanhentuneena **1**
* Korjauksia ja parannuksia

**1**:

Valitsimissa käytettävälle lähtevälle `block`-yhteydelle ei vielä ole korvaajaa. Siksi perumme väliaikaisesti lähtevän `block`-yhteyden merkitsemisen vanhentuneeksi, kunnes korvaaja on saatavilla.

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.9

* Päivitetty quic-go versioon v0.51.0
* Korjauksia ja parannuksia

### 1.11.9

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.5

* Korjauksia ja parannuksia

### 1.11.8

* Parannettu `auto_redirect`-toimintoa **1**
* Korjauksia ja parannuksia

**1**:

Toiminto `auto_redirect` korjaa nyt TUNin ja Dockerin siltaverkkojen väliset yhteensopivuusongelmat. Katso [TUN](/configuration/inbound/tun/#auto_redirect).

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.3

* Korjauksia ja parannuksia

### 1.11.7

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-beta.1

* Korjauksia ja parannuksia

**1**:

Toiminto `auto_redirect` korjaa nyt TUNin ja Dockerin siltaverkkojen väliset yhteensopivuusongelmat. Katso [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-alpha.19

* Päivitetty gVisor versioon 20250319.0
* Korjauksia ja parannuksia

#### 1.12.0-alpha.18

* Lisätty saapuviin ShadowTLS-yhteyksiin SNI-jokerimerkkien tuki **1**
* Korjauksia ja parannuksia

**1**:

Katso [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Lisätty NTP-liikenteen tunnistus **1**
* Korjauksia ja parannuksia

**1**:

Katso [protokollan tunnistus](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Muutettu `domain_resolver`-asetuksen toimintaa **1**
* Korjauksia ja parannuksia

**1**:

Jos määritettynä on vain yksi DNS-palvelin, asetuksen `route.default_domain_resolver` tai `outbound.domain_resolver` voi nyt jättää pois.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Korjauksia ja parannuksia

_Emme voi tilapäisesti päivittää sing-box-appeja App Storessa, koska tarkastaja katsoi virheellisesti meidän rikkoneen sääntöjä. Tämä ei vaikuta TestFlight-käyttäjiin._

#### 1.12.0-alpha.13

* Siirretty `predefined`-tyypin DNS-palvelin DNS-säännön toiminnoksi **1**
* Korjauksia ja parannuksia

**1**:

Katso [DNS-säännön toiminto](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Korjauksia ja parannuksia

#### 1.12.0-alpha.11

* Korjauksia ja parannuksia

#### 1.12.0-alpha.10

* Lisätty AnyTLS-protokolla **1**
* Parannettu `resolve`-reititystoimintoa **2**
* Siirrytty standardikirjaston ECH-toteutukseen **3**
* Korjauksia ja parannuksia

**1**:

Uuden AnyTLS-protokollan kerrotaan häivyttävän TLS-välitykselle ominaisia liikennepiirteitä. Se sisältää uuden multipleksointimenetelmän.

Katso [saapuvat AnyTLS-yhteydet](/configuration/inbound/anytls/) ja [lähtevät AnyTLS-yhteydet](/configuration/outbound/anytls/).

**2**:

Reititystoiminto `resolve` hyväksyy nyt asetuksen `disable_cache` ja muita samoja asetuksia kuin DNS-reititystoiminnot. Katso [reititystoiminto](/configuration/route/rule_action).

**3**:

Katso [TLS](/configuration/shared/tls).

Käännöstunnistetta `with_ech` ei enää tarvita, joten se on poistettu.

#### 1.12.0-alpha.7

* Lisätty Tailscalen DNS-palvelin **1**
* Korjauksia ja parannuksia

**1**:

Katso [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Lisätty Tailscale-päätepiste **1**
* Poistettu version go1.22 tuki **2**
* Korjauksia ja parannuksia

**1**:

Katso [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.12.0 kääntämiseen tarvitaan vähintään Go 1.23.

Windows 7:n käyttäjille tarkoitetut vanhojen järjestelmien ohjelmatiedostot käännetään jatkossakin Go-versiolla 1.23 ja [MetaCubeX/go-projektin](https://github.com/MetaCubeX/go) korjauksilla.

### 1.11.3

* Korjauksia ja parannuksia

_Tämä versio korvaa version 1.11.2, sillä jatkuvan integroinnin virheen vuoksi julkaistiin väärät ohjelmatiedostot._

#### 1.12.0-alpha.5

* Korjauksia ja parannuksia

### 1.11.1

* Korjauksia ja parannuksia

#### 1.12.0-alpha.2

* Päivitetty quic-go versioon v0.49.0
* Korjauksia ja parannuksia

#### 1.12.0-alpha.1

* Uudistettu DNS-palvelinten toteutus **1**
* Lisätty verkkotunnusten nimenselvitysasetukset**2**
* Lisätty reititysasetukset TLS-liikenteen pilkkomiseen **3**
* Lisätty varmenneasetukset **4**

**1**:

DNS-palvelinten toteutusta on uudistettu suorituskyvyn ja skaalautuvuuden parantamiseksi.

Katso [DNS-palvelin](/configuration/dns/server/).

Katso siirtymisohjeet kohdasta [Siirtyminen uusiin DNS-palvelinmuotoihin](/migration/#siirry-uusiin-dns-palvelinmuotoihin-migrate-to-new-dns-server-formats).

Vanhojen muotojen tuki poistetaan sing-boxin versiossa 1.14.0.

**2**:

Vanhat `outbound`-DNS-säännöt ovat vanhentuneet, ja ne voi korvata uudella `domain_resolver`-asetuksella.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#domain_resolver) ja [reititys](/configuration/route/#default_domain_resolver).

Katso siirtymisohjeet kohdasta [Lähtevän yhteyden DNS-sääntöehtojen siirtäminen nimenselvitykseen](/migration/#siirrä-outboundin-dns-sääntökohdat-verkkotunnuksen-selvittäjään-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Uusilla reititysasetuksilla voi pilkkoa TLS-kättelyjä palomuurien ohittamiseksi.

Toiminto on tarkoitettu yksinkertaisten, **selväkielisten pakettien vertailuun** perustuvien palomuurien ohittamiseen. Sitä ei pidä käyttää varsinaisen sensuurin kiertämiseen.

Koska toimintoa ei ole suunniteltu suorituskykyä silmällä pitäen, sitä tulee käyttää ainoastaan palvelinnimille, joiden tiedetään olevan estettyjä.

Katso [reititystoiminto](/configuration/route/rule_action/#tls_fragment).

**4**:

Uusilla varmenneasetuksilla voi hallita luotettujen varmentajien X.509-varmenteiden oletusluetteloa.

Korjattu virhe, jonka vuoksi Go ei lukenut Androidin luotettuja varmenteita oikein järjestelmän varmenneluettelosta.

Voit myös käyttää Mozillan ylläpitämää varmenneluetteloa tai lisätä luotettuja varmenteita itse.

Katso [varmenne](/configuration/certificate/).

### 1.11.0

Tärkeimmät muutokset version 1.10 jälkeen

* Esitelty sääntötoiminnot **1**
* Parannettu TUN-yhteensopivuutta **3**
* Yhdistetty reititysasetukset reititystoimintoihin **4**
* Lisätty sääntöehdot `network_type`, `network_is_expensive` ja `network_is_constrainted` **5**
* Lisätty yhteyden muodostaminen usean verkon kautta **6**
* Lisätty DNS-asetus `cache_capacity` **7**
* Lisätty reititysasetukset `override_address` ja `override_port` **8**
* Muutettu lähtevä WireGuard-yhteys päätepisteeksi **9**
* Lisätty WireGuardiin UDP GSO -tuki
* GSO mukautuu nyt käyttöympäristöön **10**
* Lisätty UDP-aikakatkaisun reititysasetus **11**
* Lisätty Hysteria2:een uusia naamiointiasetuksia **12**
* Lisätty komento `rule-set merge`
* Lisätty Hysteria2:een porttien vaihtamisen tuki **13**
* Muutettu Hysteria2:n `ignore_client_bandwidth`-asetuksen toimintaa **14**

**1**:

Uudet sääntötoiminnot korvaavat saapuvien yhteyksien vanhat kentät ja lähtevien yhteyksien erikoiskentät. Niitä voi käyttää alustavaan sääntöjen tarkistukseen **2**.

Katso [sääntö](/configuration/route/rule/), [sääntötoiminto](/configuration/route/rule_action/), [DNS-sääntö](/configuration/dns/rule/) ja [DNS-säännön toiminto](/configuration/dns/rule_action/).

Katso siirtymisohjeet kohdista [Vanhojen lähtevien erikoisyhteyksien korvaaminen sääntötoiminnoilla](/migration/#siirrä-vanhat-erityisoutboundit-sääntötoimintoihin-migrate-legacy-special-outbounds-to-rule-actions), [Saapuvien yhteyksien vanhojen kenttien korvaaminen sääntötoiminnoilla](/migration/#siirrä-vanhat-inbound-kentät-sääntötoimintoihin-migrate-legacy-inbound-fields-to-rule-actions) ja [Vanhojen DNS-reititysasetusten korvaaminen sääntötoiminnoilla](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Toiminto muistuttaa Surgen alustavaa sääntöjen tarkistusta.

Uusilla sääntötoiminnoilla yhteydet voi hylätä jo ennen niiden muodostamista. TCP-yhteyksiin vastataan TCP RST -paketilla ja UDP-paketteihin ICMP-ilmoituksella, jonka mukaan porttia ei tavoiteta. Tämä parantaa TUNin yhteensopivuutta.

Katso [sääntötoiminto](/configuration/route/rule_action/).

**3**:

Kun TUN-pino `gvisor` on käytössä ja lähtevän yhteyden muodostaminen epäonnistuu, saapuvaa yhteyttä ei tarvitse muodostaa, vaikka pyyntö läpäisisi reitityksen. Tällöin vastauksena lähetetään TCP RST -paketti.

**4**:

DNS-reititystoimintojen reititysasetuksia ei enää pidetä vanhentuneina. Katso [DNS-reititystoiminto](/configuration/dns/rule_action/).

Nyt myös `udp_disable_domain_unmapping` ja `udp_connect` voidaan määrittää reititystoiminnossa. Katso [reititystoiminto](/configuration/route/rule_action/).

**5**:

Graafisten asiakasohjelmien uusilla reitityssääntöehdoilla voi tarkistaa verkon tyypin (wifi, mobiiliverkko jne.), onko verkon käyttö kallista ja onko datansäästötila käytössä.

Katso [reitityssääntö](/configuration/route/rule/), [DNS-reitityssääntö](/configuration/dns/rule/) ja [sääntöjoukon sääntö](/configuration/rule-set/headless-rule/).

**6**:

Toimintaperiaate muistuttaa Surgen ratkaisua.

Uusilla asetuksilla voi muodostaa yhteyden usean verkkoliitännän kautta, suosia yhtä liitäntätyyppiä tai käyttää vain sitä sekä määrittää aikarajan, jonka jälkeen siirrytään muihin liitäntöihin.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#network_strategy), [sääntötoiminto](/configuration/route/rule_action/#network_strategy) ja [reititys](/configuration/route/#default_network_strategy).

**7**:

Katso [DNS](/configuration/dns/#cache_capacity).

**8**:

Katso [sääntötoiminto](/configuration/route/rule_action/#override_address) ja [Kohteen ohituskenttien siirtäminen reititysasetuksiin](/migration/#siirrä-kohteen-ohituskentät-reititysvalintoihin-migrate-destination-override-fields-to-route-options).

**9**:

Uusi WireGuard-päätepiste yhdistää saapuvien ja lähtevien yhteyksien toiminnot. Vanha lähtevä yhteys poistetaan sing-boxin versiossa 1.13.0.

Katso [päätepiste](/configuration/endpoint/), [WireGuard-päätepiste](/configuration/endpoint/wireguard/) ja [Lähtevän WireGuard-yhteyden kenttien siirtäminen reititysasetuksiin](/migration/#siirrä-wireguard-outbound-päätepisteeksi-migrate-wireguard-outbound-to-endpoint).

**10**:

Lähtevissä WireGuard-yhteyksissä ja WireGuard-päätepisteessä GSO otetaan automaattisesti käyttöön, kun se on saatavilla. Katso [lähtevät WireGuard-yhteydet](/configuration/outbound/wireguard/#gso).

GSO on poistettu TUNista. Katso [vanhentuneet ominaisuudet](/deprecated/#gso-valinta-tunssa-gso-option-in-tun).

**11**:

Katso [sääntötoiminto](/configuration/route/rule_action/#udp_timeout).

**12**:

Katso [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Katso [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Kun `up_mbps` ja `down_mbps` on määritetty, `ignore_client_bandwidth` estääkin asiakkaita käyttämästä BBR-ruuhkanhallintaa.

### 1.10.7

* Korjauksia ja parannuksia

#### 1.11.0-beta.20

* Muutettu Hysteria2:n `ignore_client_bandwidth`-asetuksen toimintaa **1**
* Korjauksia ja parannuksia

**1**:

Kun `up_mbps` ja `down_mbps` on määritetty, `ignore_client_bandwidth` estääkin asiakkaita käyttämästä BBR-ruuhkanhallintaa.

Katso [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Lisätty Hysteria2:een porttien vaihtamisen tuki **1**
* Korjauksia ja parannuksia

**1**:

Katso [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Reitteihin voi nyt lisätä mukaan otettavien ja pois jätettävien osoitteiden joukkoja **1**
* Korjauksia ja parannuksia

**1**:

Kun `auto_redirect` ei ole käytössä, `route[_exclude]_address_set` lisätään suoraan TUN-reitteihin (vastaa asetusta `route[_exclude]_address`).

Huomaa, että toiminto **ei toimi Androidin graafisessa asiakasohjelmassa**, koska Androidin VpnService ei pysty käsittelemään suurta määrää reittejä (DeadSystemException). Toiminto toimii kaikissa komentoriviasiakkaissa ja Applen alustoilla.

Katso [route_address_set](/configuration/inbound/tun/#route_address_set) ja [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Lisätty komento `rule-set merge`
* Korjauksia ja parannuksia

#### 1.11.0-beta.3

* Lisätty Hysteria2:een uusia naamiointiasetuksia **1**
* Korjauksia ja parannuksia

**1**:

Katso [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Päivitetty quic-go versioon v0.48.2
* Korjauksia ja parannuksia

#### 1.11.0-alpha.22

* Lisätty UDP-aikakatkaisun reititysasetus **1**
* Korjauksia ja parannuksia

**1**:

Katso [sääntötoiminto](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Lisätty WireGuardiin UDP GSO -tuki
* GSO mukautuu nyt käyttöympäristöön **1**

**1**:

Lähtevissä WireGuard-yhteyksissä ja WireGuard-päätepisteessä GSO otetaan automaattisesti käyttöön, kun se on saatavilla. Katso [lähtevät WireGuard-yhteydet](/configuration/outbound/wireguard/#gso).

GSO on poistettu TUNista. Katso [vanhentuneet ominaisuudet](/deprecated/#gso-valinta-tunssa-gso-option-in-tun).

#### 1.11.0-alpha.19

* Muutettu lähtevä WireGuard-yhteys päätepisteeksi **1**
* Korjauksia ja parannuksia

**1**:

Uusi WireGuard-päätepiste yhdistää saapuvien ja lähtevien yhteyksien toiminnot. Vanha lähtevä yhteys poistetaan sing-boxin versiossa 1.13.0.

Katso [päätepiste](/configuration/endpoint/), [WireGuard-päätepiste](/configuration/endpoint/wireguard/) ja [Lähtevän WireGuard-yhteyden kenttien siirtäminen reititysasetuksiin](/migration/#siirrä-wireguard-outbound-päätepisteeksi-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Lisätty varoitukset vanhentuneista ominaisuuksista
* Korjattu WebSocket-yhteyksien välitys saapuvissa HTTP- ja mixed-yhteyksissä
* Korjauksia ja parannuksia

#### 1.11.0-alpha.18

* Korjauksia ja parannuksia

#### 1.11.0-alpha.16

* Lisätty DNS-asetus `cache_capacity` **1**
* Lisätty reititysasetukset `override_address` ja `override_port` **2**
* Korjauksia ja parannuksia

**1**:

Katso [DNS](/configuration/dns/#cache_capacity).

**2**:

Katso [sääntötoiminto](/configuration/route/rule_action/#override_address) ja [Kohteen ohituskenttien siirtäminen reititysasetuksiin](/migration/#siirrä-kohteen-ohituskentät-reititysvalintoihin-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Parannettu yhteyden muodostamista usean verkon kautta **1**
* Korjauksia ja parannuksia

**1**:

Uusien asetusten avulla voit määrittää verkon valintatavan joustavasti.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#network_strategy), [sääntötoiminto](/configuration/route/rule_action/#network_strategy) ja [reititys](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Lisätty yhteyden muodostaminen usean verkon kautta **1**
* Korjauksia ja parannuksia

**1**:

Toimintaperiaate muistuttaa Surgen ratkaisua.

Uusilla asetuksilla voi muodostaa yhteyden usean verkkoliitännän kautta, suosia yhtä liitäntätyyppiä tai käyttää vain sitä sekä määrittää aikarajan, jonka jälkeen siirrytään muihin liitäntöihin.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial/#network_strategy), [sääntötoiminto](/configuration/route/rule_action/#network_strategy) ja [reititys](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Korjauksia ja parannuksia

#### 1.11.0-alpha.12

* Yhdistetty reititysasetukset reititystoimintoihin **1**
* Lisätty sääntöehdot `network_type`, `network_is_expensive` ja `network_is_constrainted` **2**
* Korjauksia ja parannuksia

**1**:

DNS-reititystoimintojen reititysasetuksia ei enää pidetä vanhentuneina. Katso [DNS-reititystoiminto](/configuration/dns/rule_action/).

Nyt myös `udp_disable_domain_unmapping` ja `udp_connect` voidaan määrittää reititystoiminnossa. Katso [reititystoiminto](/configuration/route/rule_action/).

**2**:

Graafisten asiakasohjelmien uusilla reitityssääntöehdoilla voi tarkistaa verkon tyypin (wifi, mobiiliverkko jne.), onko verkon käyttö kallista ja onko datansäästötila käytössä.

Katso [reitityssääntö](/configuration/route/rule/), [DNS-reitityssääntö](/configuration/dns/rule/) ja [sääntöjoukon sääntö](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Parannettu TUN-yhteensopivuutta **1**
* Korjauksia ja parannuksia

**1**:

Kun TUN-pino `gvisor` on käytössä ja lähtevän yhteyden muodostaminen epäonnistuu, saapuvaa yhteyttä ei tarvitse muodostaa, vaikka pyyntö läpäisisi reitityksen. Tällöin vastauksena lähetetään TCP RST -paketti.

#### 1.11.0-alpha.7

* Esitelty sääntötoiminnot **1**

**1**:

Uudet sääntötoiminnot korvaavat saapuvien yhteyksien vanhat kentät ja lähtevien yhteyksien erikoiskentät. Niitä voi käyttää alustavaan sääntöjen tarkistukseen **2**.

Katso [sääntö](/configuration/route/rule/), [sääntötoiminto](/configuration/route/rule_action/), [DNS-sääntö](/configuration/dns/rule/) ja [DNS-säännön toiminto](/configuration/dns/rule_action/).

Katso siirtymisohjeet kohdista [Vanhojen lähtevien erikoisyhteyksien korvaaminen sääntötoiminnoilla](/migration/#siirrä-vanhat-erityisoutboundit-sääntötoimintoihin-migrate-legacy-special-outbounds-to-rule-actions), [Saapuvien yhteyksien vanhojen kenttien korvaaminen sääntötoiminnoilla](/migration/#siirrä-vanhat-inbound-kentät-sääntötoimintoihin-migrate-legacy-inbound-fields-to-rule-actions) ja [Vanhojen DNS-reititysasetusten korvaaminen sääntötoiminnoilla](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Toiminto muistuttaa Surgen alustavaa sääntöjen tarkistusta.

Uusilla sääntötoiminnoilla yhteydet voi hylätä jo ennen niiden muodostamista. TCP-yhteyksiin vastataan TCP RST -paketilla ja UDP-paketteihin ICMP-ilmoituksella, jonka mukaan porttia ei tavoiteta. Tämä parantaa TUNin yhteensopivuutta.

Katso [sääntötoiminto](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Päivitetty quic-go versioon v0.48.1
* Korjattu TUN-yhdyskäytävän määritys
* Korjauksia ja parannuksia

#### 1.11.0-alpha.2

* Lisätty varoitukset vanhentuneiden ominaisuuksien käytöstä
* Korjauksia ja parannuksia

#### 1.11.0-alpha.1

* Päivitetty quic-go versioon v0.48.0
* Korjauksia ja parannuksia

### 1.10.1

* Korjauksia ja parannuksia

### 1.10.0

Tärkeimmät muutokset version 1.9 jälkeen

* Esitelty automaattinen uudelleenohjaus **1**
* Lisätty AdGuard DNS Filter -tuki **2**
* Yhdistetty TUNin osoitekentät **3**
* Lisätty mukautettavat asetukset toiminnoille `auto-route` ja `auto-redirect` **4**
* Poistettu versioiden go1.18 ja go1.19 tuki **5**
* JSON-määrityksissä sallitaan nyt pilkku viimeisen alkion jälkeen
* Parannettu protokollien tunnistusta **6**
* Lisätty uusi sääntöjoukkotyyppi `inline` **7**
* Lisätty Clash API:n käyttöoikeusasetukset **8**
* Lisätty DNS-osoitesuodatuksen sääntöehto `rule_set_ip_cidr_accept_empty` **9**
* Lisätty paikallisten sääntöjoukkojen automaattinen uudelleenlataus
* Päivitetty fsnotifyn käyttöä **10**
* Lisätty `rule-set match`-komentoon IP-osoitteiden tuki
* Lisätty komento `rule-set decompile`
* Lisätty sääntöehto `process_path_regex`
* Päivitetty uTLS versioon v1.6.7 **11**
* Optimoitu sääntöjoukkojen muistinkäyttöä **12**

**1**:

Uuden automaattisen uudelleenohjauksen ansiosta TUN voi määrittää yhteyksien uudelleenohjauksen automaattisesti välityksen suorituskyvyn parantamiseksi.

Kun automaattinen uudelleenohjaus on käytössä, reitityksen uusilla osoitejoukkoasetuksilla voi siirtää valitun sääntöjoukon kohdeosoitteiden IP CIDR -säännöt automaattisesti palomuuriin.

Valinnan mukaan joko määritetyt tai määrittämättä jätetyt kohteet ohittavat sing-boxin reitit suorituskyvyn parantamiseksi. Näin esimerkiksi reitittimen laitteistokiihdytys säilyy käytössä suorassa liikenteessä.

Katso [TUN](/configuration/inbound/tun).

**2**:

Uuden ominaisuuden avulla voit käyttää AdGuard DNS Filter -luetteloita sing-boxissa ilman AdGuard Homea.

Katso [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Katso [siirtymisohjeet](/migration/#tun-osoitekentät-on-yhdistetty-tun-address-fields-are-merged).

**4**:

Katso [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ja [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.10.0 kääntämiseen tarvitaan vähintään Go 1.20.

**6**:

Lisätty BitTorrent-, DTLS-, RDP- ja SSH-liikenteen tunnistus.

QUIC-tunnistin osaa nyt poimia palvelimen nimen oikein Chromiumin pyynnöistä ja tunnistaa yleiset QUIC-asiakkaat, kuten Chromiumin, Safarin, Firefoxin ja quic-gon (myös Chromeksi naamioidun uquicin).

**7**:

Uuden [sääntöjoukkotyypin](/configuration/rule-set/) inline avulla sääntöjoukon säännöt voi kirjoittaa suoraan määritykseen luomatta erillistä tiedostoa. Se on nyt myös oletustyyppi.

**8**:

Uusilla käyttöoikeusasetuksilla voit sallia Clash-hallintapaneelien pääsyn lähiverkkosi Clash API -rajapintaan. Voit myös rajata pääsyn itse valitsemillesi verkkosivustoille.

Katso [Clash API](/configuration/experimental/clash-api/).

**9**:

Katso [DNS-sääntö](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box käyttää nyt fsnotifya oikein. Seuranta jatkuu, vaikka kohdetiedosto poistettaisiin tai luotaisiin uudelleen nimeämällä tiedosto uudelleen (esimerkiksi komennolla `mv`).

Muutos koskee kaikkia uudelleenlatausta tukevia polkuasetuksia, kuten `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ja `rule_set.path`.

**11**:

Joitakin vanhoja Chrome-sormenjälkiä on poistettu. Niiden tilalla käytetään chrome-sormenjälkeä. Katso [utls](/configuration/shared/tls#utls).

**12**:

Katso [lähdemuoto](/configuration/rule-set/source-format/#version).

### 1.9.7

* Korjauksia ja parannuksia

#### 1.10.0-beta.11

* Päivitetty uTLS versioon v1.6.7 **1**

**1**:

Joitakin vanhoja Chrome-sormenjälkiä on poistettu. Niiden tilalla käytetään chrome-sormenjälkeä. Katso [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Lisätty sääntöehto `process_path_regex`
* Korjauksia ja parannuksia

_sing-boxin erilliset macOS-versiot (>=1.9.5/<1.10.0-beta.11) eivät enää käynnisty eivätkä näytä virheilmoitusta. Käynnistyminen edellyttää, että järjestelmälaajennukselle myönnetään käsin **täydet levyn käyttöoikeudet**. Syynä on todennäköisesti Applen muuttunut suojauskäytäntö. Tulevissa versioissa kehotamme käyttäjiä myöntämään oikeuden._

### 1.9.6

* Korjauksia ja parannuksia

### 1.9.5

* Päivitetty quic-go versioon v0.47.0
* Korjattu suorien yhteyksien nimenselvitys
* Korjattu virhe, jonka vuoksi tyhjän DNS-välimuistin haku ei palauttanut virhettä
* Korjattu kääntäminen versiolla go1.23
* Korjattu tietovirran protokollan tunnistus
* Korjattu clash-api-rajapinnan virheellinen uudelleenohjaus
* Korjattu WireGuardin tapahtumakanavan resurssivuoto
* Korjattu lukemisen aikarajojen katoaminen välimuistiin tallennetuissa yhteyksissä
* Korjattu virhe, jonka vuoksi Windowsissa oletukseksi valittiin verkkoliitäntä, jonka yhteys oli katkennut
* Päivitetty Applen alustojen asiakasohjelmien pakettitunnisteet **1**

**1**:

Katso [siirtymisohjeet](/migration/#bundle-identifier--päivitykset-apple-alustojen-asiakasohjelmissa-bundle-identifier-updates-in-apple-platform-clients).

Työ kaikkien sing-box-appien palauttamiseksi App Storeen jatkuu. Arvioimme sen valmistuvan viikon kuluessa. SFI on jo saatavilla App Storesta ja muut apit TestFlightista.

#### 1.10.0-beta.8

* Korjauksia ja parannuksia

_Erään verkkokäyttäjän avulla olemme palauttamassa sing-box-appeja App Storeen. Arvioimme työn valmistuvan kuukauden kuluessa. TestFlight on jo käytettävissä._

#### 1.10.0-beta.7

* Päivitetty quic-go versioon v0.47.0
* Korjauksia ja parannuksia

#### 1.10.0-beta.6

* Lisätty RDP-liikenteen tunnistus
* Korjauksia ja parannuksia

#### 1.10.0-beta.5

* Lisätty [Clash API](/configuration/experimental/clash-api/) -rajapintaan PNA-tuki
* Korjauksia ja parannuksia

#### 1.10.0-beta.3

* Lisätty SSH-liikenteen tunnistus
* Korjauksia ja parannuksia

#### 1.10.0-beta.2

* Käännetty versiolla go1.23
* Korjauksia ja parannuksia

### 1.9.4

* Päivitetty quic-go versioon v0.46.0
* Päivitetty Hysteria2:n BBR-ruuhkanhallintaa
* HTTPS-tietueiden ipv4hint- ja ipv6hint-arvot suodatetaan nimenselvityskäytännön mukaan
* Korjattu prosessisääntöjen käytöstä johtunut kaatuminen Androidissa
* Korjattu virhe, jonka vuoksi osoitesuodatussäännöt hyväksyivät muitakin kuin IP-osoitekyselyjä
* Korjattu usean käyttäjän saapuvien Shadowsocks AEAD -yhteyksien UDP-palvelin
* Korjattu V2Rayn QUIC-siirtotavan oletusarvoinen protokollaluettelo
* Korjattu porttialueasetusten loppuportin oletusarvo
* Korjattu V2Ray-siirtotapojen nollaus
* Korjattu paniikkivirhe, jonka aiheuttivat sääntöjoukon luonnissa syntyneet päällekkäiset `domain_suffix`-avaimet
* Korjattu UDP-yhteyksien vuoto protokollan tunnistuksen aikana
* Korjauksia ja parannuksia

_Apple-kehittäjätiliimme liittyvien ongelmien vuoksi Applen alustojen sing-box-appeja ei tilapäisesti voi ladata eikä päivittää. Jos yrityksesi tai organisaatiosi haluaa auttaa meitä palaamaan App Storeen, [ota meihin yhteyttä](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Päivitetty quic-go versioon v0.46.0
* Korjauksia ja parannuksia

#### 1.10.0-alpha.25

* Lisätty AdGuard DNS Filter -tuki **1**

**1**:

Uuden ominaisuuden avulla voit käyttää AdGuard DNS Filter -luetteloita sing-boxissa ilman AdGuard Homea.

Katso [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Lisätty QUIC-tunnistimeen Chromium-tuki
* Lisätty QUIC-tunnistimeen asiakastyypin tunnistus **1**
* Korjauksia ja parannuksia

**1**:

QUIC-tunnistin osaa nyt poimia palvelimen nimen oikein Chromiumin pyynnöistä ja tunnistaa yleiset QUIC-asiakkaat, kuten Chromiumin, Safarin, Firefoxin ja quic-gon (myös Chromeksi naamioidun uquicin).

Katso [protokollan tunnistus](/configuration/route/sniff/) ja [reitityssääntö](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimoitu sääntöjoukkojen muistinkäyttöä **1**
* Korjauksia ja parannuksia

**1**:

Katso [lähdemuoto](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Lisätty DTLS-liikenteen tunnistus
* Korjauksia ja parannuksia

#### 1.10.0-alpha.19

* Lisätty komento `rule-set decompile`
* Lisätty `rule-set match`-komentoon IP-osoitteiden tuki
* Korjauksia ja parannuksia

#### 1.10.0-alpha.18

* Lisätty uusi sääntöjoukkotyyppi `inline` **1**
* Lisätty paikallisten sääntöjoukkojen automaattinen uudelleenlataus
* Päivitetty fsnotifyn käyttöä **2**
* Korjauksia ja parannuksia

**1**:

Uuden [sääntöjoukkotyypin](/configuration/rule-set/) inline avulla sääntöjoukon säännöt voi kirjoittaa suoraan määritykseen luomatta erillistä tiedostoa. Se on nyt myös oletustyyppi.

**2**:

sing-box käyttää nyt fsnotifya oikein. Seuranta jatkuu, vaikka kohdetiedosto poistettaisiin tai luotaisiin uudelleen nimeämällä tiedosto uudelleen (esimerkiksi komennolla `mv`).

Muutos koskee kaikkia uudelleenlatausta tukevia polkuasetuksia, kuten `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ja `rule_set.path`.

#### 1.10.0-alpha.17

* Joitakin sekavia muutoksia **1**
* Nimetty `rule_set_ipcidr_match_source`-sääntöehdot uudelleen **2**
* Lisätty DNS-osoitesuodatuksen sääntöehto `rule_set_ip_cidr_accept_empty` **3**
* Päivitetty quic-go versioon v0.45.1
* Korjauksia ja parannuksia

**1**:

Jokin voi olla rikki. Ilmoita aktiivisesti tämän version ongelmista.

**2**:

Reititys- ja DNS-sääntöjen ehdon `rule_set_ipcidr_match_source` uusi nimi on `rule_set_ip_cidr_match_source`. Vanha nimi poistetaan sing-boxin versiossa 1.11.0.

**3**:

Katso [DNS-sääntö](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Lisätty mukautettavat asetukset toiminnoille `auto-route` ja `auto-redirect` **1**
* Korjauksia ja parannuksia

**1**:

Katso [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ja [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Yhdistetty TUNin osoitekentät **1**
* Lisätty automaattiseen uudelleenohjaukseen reitityksen osoitejoukkojen tuki **2**

**1**:

Katso [siirtymisohjeet](/migration/#tun-osoitekentät-on-yhdistetty-tun-address-fields-are-merged).

**2**:

Uuden ominaisuuden avulla voi määrittää valittujen sääntöjoukkojen kohdeosoitteiden IP CIDR -säännöt automaattisesti palomuuriin.

Valinnan mukaan joko määritetyt tai määrittämättä jätetyt kohteet ohittavat sing-boxin reitit suorituskyvyn parantamiseksi. Näin esimerkiksi reitittimen laitteistokiihdytys säilyy käytössä suorassa liikenteessä.

Katso [route_address_set](/configuration/inbound/tun/#route_address_set) ja [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Korjattu automaattisen uudelleenohjauksen virheellinen nftablesin forward-ketjun määritys
* Korjauksia ja parannuksia

### 1.9.3

* Korjauksia ja parannuksia

#### 1.10.0-alpha.10

* Korjauksia ja parannuksia

### 1.9.2

* Korjauksia ja parannuksia

#### 1.10.0-alpha.8

* Poistettu versioiden go1.18 ja go1.19 tuki **1**
* Päivitetty quic-go versioon v0.45.0
* Päivitetty Hysteria2:n BBR-ruuhkanhallintaa
* Korjauksia ja parannuksia

**1**:

Ylläpitoon liittyvien vaikeuksien vuoksi sing-boxin version 1.10.0 kääntämiseen tarvitaan vähintään Go 1.20.

### 1.9.1

* Korjauksia ja parannuksia

#### 1.10.0-alpha.7

* Korjauksia ja parannuksia

#### 1.10.0-alpha.5

* Parannettu automaattista uudelleenohjausta **1**

**1**:

Lisätty nftables-tuki ja DNS-kyselyjen ohjaus sing-boxille.

Saapuvat TUN-yhteydet toimivat nyt reitittimissä odotetusti **ilman lisätoimia**, kun `auto_route` ja `auto_redirect` ovat käytössä.

#### 1.10.0-alpha.4

* Korjattu automaattinen uudelleenohjaus **1**
* Parannettu automaattista reititystä Linuxissa **2**

**1**:

Saapuvat TUN-yhteydet toimivat nyt reitittimissä odotetusti, kun `auto_route` ja `auto_redirect` ovat käytössä.

**2**:

Kun `auto_route` ja `strict_route` ovat käytössä, saapuvat TUN-yhteydet toimivat nyt odotetusti reitittimissä ja palvelimissa. Asetuksen [exclude_interface](/configuration/inbound/tun/#exclude_interface) käyttötapa on kuitenkin päivitettävä.

#### 1.10.0-alpha.2

* Siirretty automaattinen uudelleenohjaus TUNiin **1**
* Korjauksia ja parannuksia

**1**:

Lisätty Linux-tuki.

Katso [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* JSON-määrityksissä sallitaan nyt pilkku viimeisen alkion jälkeen
* Lisätty Androidille yksinkertainen automaattinen uudelleenohjaus **1**
* Lisätty BitTorrent-liikenteen tunnistus **2**

**1**:

Voit käyttää sing-boxin Android-asiakasohjelmassa saapuvia redirect-yhteyksiä. IPv4-verkon TCP-uudelleenohjaus määritetään automaattisesti su-komennolla.

Tämä saattaa lievittää niiden pakko-oireista häiriötä sairastavien oireita, jotka uskovat uudelleenohjauksen säästävän selvästi virtaa järjestelmän HTTP-välityspalvelimeen verrattuna.

Katso [Redirect](/configuration/inbound/redirect/).

**2**:

Katso [protokollan tunnistus](/configuration/route/sniff/).

### 1.9.0

* Korjauksia ja parannuksia

Tärkeimmät muutokset version 1.8 jälkeen

* Muutettu `domain_suffix`-asetuksen toimintaa **1**
* Päivitetty `process_path`-kentän muotoa Windowsissa **2**
* Lisätty DNS-sääntöihin osoitesuodatuksen ehdot **3**
* Lisätty DNS-asetuksen `client-subnet` tuki **4**
* Lisätty hylättyjen DNS-vastausten välimuistituki **5**
* Lisätty järjestelmän HTTP-välityspalvelimen asetukset `bypass_domain` ja `search_domain` **6**
* Korjattu DNS-säännöistä puuttunut `rule_set_ipcidr_match_source`-ehto **7**
* Lisätty Windowsin virranhallintatapahtumien käsittely
* Poistetaan fake-ip-DNS-siirtotavan välimuisti aina käytöstä, jos `dns.independent_cache` ei ole käytössä
* Parannettu DNS-vastausten katkaisua
* Päivitetty Hysteria-protokollaa
* Päivitetty quic-go versioon v0.43.1
* Päivitetty gVisor versioon 20240422.0
* Lievennetty TunnelVision-hyökkäysten vaikutuksia **8**

**1**:

Katso [siirtymisohjeet](/migration/#kentän-domain_suffix-toimintapäivitys-domain_suffix-behavior-update).

**2**:

Katso [siirtymisohjeet](/migration/#kentän-process_path-muotopäivitys-windowsissa-process_path-format-update-on-windows).

**3**:

Uuden DNS-ominaisuuden avulla voit ohjata kiinalaisten sivustojen liikennettä aiempaa tarkemmin välityspalvelimen ohi **DNS-vuotojen** avulla. Älä käytä salaamatonta paikallista DNS:ää tämän menetelmän kanssa.

Katso [vanhat osoitesuodatinkentät](/configuration/dns/rule#vanhat-osoitesuodatinkentät-legacy-address-filter-fields).

[Asiakkaan esimerkkimääritys](/manual/proxy/client#liikenteen-ohitus-kiinalaisille-käyttäjille-traffic-bypass-usage-for-chinese-users) on päivitetty.

**4**:

Katso [DNS](/configuration/dns), [DNS-palvelin](/configuration/dns/server) ja [DNS-säännöt](/configuration/dns/rule).

Tämän ominaisuuden ansiosta DNS-pyyntöjä ei enää vuoda versiossa `alpha.1` kuvatussa tilanteessa, joten [asiakkaan esimerkkimääritys](/manual/proxy/client#liikenteen-ohitus-kiinalaisille-käyttäjille-traffic-bypass-usage-for-chinese-users) on päivitetty.

**5**:

Uuden ominaisuuden avulla voit tallentaa [vanhojen osoitesuodatinkenttien](/configuration/dns/rule/#vanhat-osoitesuodatinkentät-legacy-address-filter-fields) tarkistustulokset välimuistiin niiden voimassaoloajan loppuun saakka.

**6**:

Katso [saapuvat TUN-yhteydet](/configuration/inbound/tun).

**7**:

Katso [DNS-sääntö](/configuration/dns/rule/).

**8**:

Katso [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Korjauksia ja parannuksia

#### 1.9.0-rc.20

* Asetettu `*_route_address` etusijalle Linuxin automaattisessa reitityksessä
* Korjattu `*_route_address`-asetuksen toiminta Darwinin automaattisessa reitityksessä

#### 1.8.14

* Korjattu Hysteria2:n paniikkivirhe
* Korjauksia ja parannuksia

#### 1.9.0-rc.18

* Lisätty EDNS0-asiakasaliverkon asetuksiin mukautettavien etuliitteiden tuki
* Korjattu Hysteria2:n kaatuminen
* Korjattu `store_rdrc`-tietojen vioittuminen
* Päivitetty quic-go versioon v0.43.1
* Korjauksia ja parannuksia

#### 1.9.0-rc.16

* Lievennetty TunnelVision-hyökkäysten vaikutuksia **1**
* Korjauksia ja parannuksia

**1**:

Katso [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Korjauksia ja parannuksia

#### 1.8.13

* Korjattu fake-ip-osoitteiden yhdistäminen verkkotunnuksiin
* Korjauksia ja parannuksia

#### 1.9.0-rc.14

* Korjauksia ja parannuksia

#### 1.9.0-rc.13

* Päivitetty Hysteria-protokollaa
* Päivitetty quic-go versioon v0.43.0
* Päivitetty gVisor versioon 20240422.0
* Korjauksia ja parannuksia

#### 1.8.12

* Viralliset APT- ja DNF-pakettivarastot ovat nyt saatavilla **1**
* Korjattu QUIC-protokollien pakettien MTU
* Korjauksia ja parannuksia

**1**:

Mukana ovat sekä vakaat että beetaversiot. Katso <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Korjauksia ja parannuksia

#### 1.8.11

* Korjauksia ja parannuksia

#### 1.8.10

* Korjauksia ja parannuksia

#### 1.9.0-beta.17

* Päivitetty `quic-go` versioon v0.42.0
* Korjauksia ja parannuksia

#### 1.9.0-beta.16

* Korjauksia ja parannuksia

_Apple on tilapäisesti estänyt TestFlight-jakelumme, mahdollisesti beetaversioiden suuren määrän takia. Et voi tällä hetkellä liittyä testaukseen etkä asentaa tai päivittää sing-boxin beetaversiota. Odotathan asian käsittelyä._

#### 1.9.0-beta.14

* Päivitetty gVisor versioon 20240212.0-65-g71212d503
* Korjauksia ja parannuksia

#### 1.8.9

* Korjauksia ja parannuksia

#### 1.8.8

* Korjauksia ja parannuksia

#### 1.9.0-beta.7

* Korjauksia ja parannuksia

#### 1.9.0-beta.6

* Korjattu DNS-sääntöjen osoitesuodatusehdot **1**
* Korjattu lähtevän DNS-yhteyden palauttamat virheelliset tiedot
* Korjauksia ja parannuksia

**1**:

Korjattu virhe, jonka vuoksi osoitteita suodattava DNS-sääntö hylättiin tietyissä tilanteissa virheellisesti. Jos olet ottanut `store_rdrc`-asetuksen käyttöön tulosten tallentamiseksi, harkitse välimuistitiedoston tyhjentämistä.

#### 1.8.7

* Korjauksia ja parannuksia

#### 1.9.0-alpha.15

* Korjauksia ja parannuksia

#### 1.9.0-alpha.14

* Parannettu DNS-vastausten katkaisua
* Korjauksia ja parannuksia

#### 1.9.0-alpha.13

* Korjauksia ja parannuksia

#### 1.8.6

* Korjauksia ja parannuksia

#### 1.9.0-alpha.12

* Lisätty Windowsin virranhallintatapahtumien käsittely
* Poistetaan fake-ip-DNS-siirtotavan välimuisti aina käytöstä, jos `dns.independent_cache` ei ole käytössä
* Korjauksia ja parannuksia

#### 1.9.0-alpha.11

* Korjattu DNS-säännöistä puuttunut `rule_set_ipcidr_match_source`-ehto **1**
* Korjauksia ja parannuksia

**1**:

Katso [DNS-sääntö](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Lisätty järjestelmän HTTP-välityspalvelimen asetukset `bypass_domain` ja `search_domain` **1**
* Korjauksia ja parannuksia

**1**:

Katso [saapuvat TUN-yhteydet](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Lisätty hylättyjen DNS-vastausten välimuistituki **1**
* Korjauksia ja parannuksia

**1**:

Uuden ominaisuuden avulla voit tallentaa [vanhojen osoitesuodatinkenttien](/configuration/dns/rule/#vanhat-osoitesuodatinkentät-legacy-address-filter-fields) tarkistustulokset välimuistiin niiden voimassaoloajan loppuun saakka.

#### 1.9.0-alpha.7

* Päivitetty gVisor versioon 20240206.0
* Korjauksia ja parannuksia

#### 1.9.0-alpha.6

* Korjauksia ja parannuksia

#### 1.9.0-alpha.3

* Päivitetty `quic-go` versioon v0.41.0
* Korjauksia ja parannuksia

#### 1.9.0-alpha.2

* Lisätty DNS-asetuksen `client-subnet` tuki **1**
* Korjauksia ja parannuksia

**1**:

Katso [DNS](/configuration/dns), [DNS-palvelin](/configuration/dns/server) ja [DNS-säännöt](/configuration/dns/rule).

Tämän ominaisuuden ansiosta DNS-pyyntöjä ei enää vuoda versiossa `alpha.1` kuvatussa tilanteessa, joten [asiakkaan esimerkkimääritys](/manual/proxy/client#liikenteen-ohitus-kiinalaisille-käyttäjille-traffic-bypass-usage-for-chinese-users) on päivitetty.

#### 1.9.0-alpha.1

* Muutettu `domain_suffix`-asetuksen toimintaa **1**
* Päivitetty `process_path`-kentän muotoa Windowsissa **2**
* Lisätty DNS-sääntöihin osoitesuodatuksen ehdot **3**

**1**:

Katso [siirtymisohjeet](/migration/#kentän-domain_suffix-toimintapäivitys-domain_suffix-behavior-update).

**2**:

Katso [siirtymisohjeet](/migration/#kentän-process_path-muotopäivitys-windowsissa-process_path-format-update-on-windows).

**3**:

Uuden DNS-ominaisuuden avulla voit ohjata kiinalaisten sivustojen liikennettä aiempaa tarkemmin välityspalvelimen ohi **DNS-vuotojen** avulla. Älä käytä salaamatonta paikallista DNS:ää tämän menetelmän kanssa.

Katso [vanhat osoitesuodatinkentät](/configuration/dns/rule#vanhat-osoitesuodatinkentät-legacy-address-filter-fields).

[Asiakkaan esimerkkimääritys](/manual/proxy/client#liikenteen-ohitus-kiinalaisille-käyttäjille-traffic-bypass-usage-for-chinese-users) on päivitetty.

#### 1.8.5

* Korjauksia ja parannuksia

#### 1.8.4

* Korjauksia ja parannuksia

#### 1.8.2

* Korjauksia ja parannuksia

#### 1.8.1

* Korjauksia ja parannuksia

### 1.8.0

* Korjauksia ja parannuksia

Tärkeimmät muutokset version 1.7 jälkeen

* Siirretty välimuistitiedoston asetukset Clash API:n asetuksista omaksi kokonaisuudekseen **1**
* Esitelty [sääntöjoukot](/configuration/rule-set/) **2**
* Lisätty komennot `sing-box geoip`, `sing-box geosite` ja `sing-box rule-set` **3**
* Sallittu sisäkkäiset loogiset säännöt **4**
* Erotettu `source_ip_is_private` ja `ip_is_private` itsenäisiksi säännöiksi **5**
* Lisätty JSON-jäsennysvirheiden ilmoituksiin asiayhteys **6**
* Hylätään sisäiset fake-ip-kyselyt **7**
* Lisätty GSO-tuki TUNille ja WireGuardin järjestelmäliitännälle **8**
* Lisätty lähteviin URLTest-yhteyksiin asetus `idle_timeout` **9**
* Lisätty yksinkertainen yhteyssilmukoiden tunnistus
* Optimoitu käyttämättömien yhteyksien muistinkäyttöä
* Päivitetty uTLS versioon 1.5.4 **10**
* Päivitetty riippuvuudet **11**

**1**:

Katso [välimuistitiedosto](/configuration/experimental/cache-file/) ja [siirtymisohjeet](/migration/#siirrä-välimuistitiedosto-clash-apista-erillisiin-asetuksiin-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Sääntöjoukko on itsenäinen kokoelma sääntöjä, jotka voi kääntää binäärimuotoon suorituskyvyn parantamiseksi. Vanhoihin GeoIP- ja Geosite-resursseihin verrattuna sääntöjoukko voi sisältää useampia sääntötyyppejä, latautua nopeammin, käyttää vähemmän muistia ja päivittyä automaattisesti.

Katso [reitityksen rule_set-kenttä](/configuration/route/#rule_set), [reitityssääntö](/configuration/route/rule/), [DNS-sääntö](/configuration/dns/rule/), [sääntöjoukko](/configuration/rule-set/), [lähdemuoto](/configuration/rule-set/source-format/) ja [sääntöjoukon sääntö](/configuration/rule-set/headless-rule/).

GEO-resurssien siirto-ohjeet ovat kohdissa [GeoIP:n siirtäminen sääntöjoukkoihin](/migration/#siirrä-geoip-sääntöjoukkoihin-migrate-geoip-to-rule-sets) ja [Geositen siirtäminen sääntöjoukkoihin](/migration/#siirrä-geosite-sääntöjoukkoihin-migrate-geosite-to-rule-sets).

**3**:

Uusilla komennoilla hallitaan GeoIP- ja Geosite-resursseja sekä sääntöjoukkoja. Niillä voi myös siirtää GEO-resursseja sääntöjoukkoihin.

**4**:

Reitityssääntöjen, DNS-sääntöjen ja uusien sääntöjoukkojen sääntöjen loogiset säännöt voivat nyt sisältää muita loogisia sääntöjä.

**5**:

GeoIP:ssä ei koskaan ollut maata nimeltä `private`, vaan toiminto oli toteutettu V2Rayn sisällä. Kun GeoIP merkittiin vanhentuneeksi, erotimme tämän säännön itsenäiseksi. Katso [siirtymisohjeet](/migration/#siirrä-geoip-sääntöjoukkoihin-migrate-geoip-to-rule-sets).

**6**:

JSON-jäsennysvirheet sisältävät nyt käsiteltävän avaimen polun. Muutos koskee vain Go-versiolla 1.21 tai uudemmalla käännettyjä ohjelmia.

**7**:

Kaikki sisäiset DNS-kyselyt ohittavat nyt DNS-säännöt, joissa `server` on tyyppiä `fakeip`. Myöskään oletusarvoinen DNS-palvelin ei voi enää olla tyyppiä `fakeip`.

Muutos estää tarkoituksella virheellisen käyttötavan, eikä se yleensä edellytä toimenpiteitä.

**8**:

Katso [saapuvat TUN-yhteydet](/configuration/inbound/tun/) ja lähtevät [WireGuard](/configuration/outbound/wireguard/)-yhteydet.

**9**:

Ajastetut viivetestit keskeytetään, kun URLTest on ollut käyttämättömänä tietyn ajan.

**10**:

Lisätty muutamia uusia [sormenjälkiä](/configuration/shared/tls#utls). Tästä julkaisusta lähtien uTLS vaatii vähintään Go-version 1.20.

**11**:

Päivitetty `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ja `wireguard-go` uusimpiin versioihin, `quic-go` versioon `0.40.1` ja `gvisor` versioon `20231204.0`

#### 1.8.0-rc.11

* Korjauksia ja parannuksia

#### 1.7.8

* Korjauksia ja parannuksia

#### 1.8.0-rc.10

* Korjauksia ja parannuksia

#### 1.7.7

* Korjattu V2Ray-siirtotavan `path`-kentän tarkistus **1**
* Korjauksia ja parannuksia

**1**:

Katso [V2Ray-siirtotavat](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Korjauksia ja parannuksia

#### 1.8.0-rc.3

* Korjattu V2Ray-siirtotavan `path`-kentän tarkistus **1**
* Korjauksia ja parannuksia

**1**:

Katso [V2Ray-siirtotavat](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Korjauksia ja parannuksia

#### 1.8.0-rc.1

* Korjauksia ja parannuksia

#### 1.8.0-beta.9

* Lisätty yksinkertainen yhteyssilmukoiden tunnistus
* Korjauksia ja parannuksia

#### 1.7.5

* Korjauksia ja parannuksia

#### 1.8.0-alpha.17

* Lisätty GSO-tuki TUNille ja WireGuardin järjestelmäliitännälle **1**
* Päivitetty uTLS versioon 1.5.4 **2**
* Päivitetty riippuvuudet **3**
* Korjauksia ja parannuksia

**1**:

Katso [saapuvat TUN-yhteydet](/configuration/inbound/tun/) ja lähtevät [WireGuard](/configuration/outbound/wireguard/)-yhteydet.

**2**:

Lisätty muutamia uusia [sormenjälkiä](/configuration/shared/tls#utls). Tästä julkaisusta lähtien uTLS vaatii vähintään Go-version 1.20.

**3**:

Päivitetty `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ja `wireguard-go` uusimpiin versioihin sekä `gvisor` versioon `20231204.0`

Tämä voi rikkoa jotakin. Onnea matkaan!

#### 1.7.4

* Korjauksia ja parannuksia

_Pitkän odotusajan vuoksi julkaisemme tämän version odottamatta enää Applen App Store -hyväksyntää. Päivitykset Applen alustoille viivästyvät siksi._

#### 1.8.0-alpha.16

* Korjauksia ja parannuksia

#### 1.8.0-alpha.15

* Joitakin sekavia muutoksia **1**
* Korjauksia ja parannuksia

**1**:

Muutos optimoi käyttämättömien yhteyksien muistinkäyttöä ja voi vaikuttaa seuraaviin protokolliin.

| Protokolla | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP-välityspalvelin | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksointi | ✗ | ✓ |
| Pelkkä TLS (Trojan/VLESS ilman muita aliprotokollia) | ✓ | /                |
| Muut protokollat | ✗ | ✗ |

Samalla mikä tahansa nykyinen toiminto voi mennä rikki. Ilmoita aktiivisesti tämän version ongelmista.

#### 1.8.0-alpha.13

* Korjauksia ja parannuksia

#### 1.8.0-alpha.10

* Lisätty lähteviin URLTest-yhteyksiin asetus `idle_timeout` **1**
* Korjauksia ja parannuksia

**1**:

Ajastetut viivetestit keskeytetään, kun URLTest on ollut käyttämättömänä tietyn ajan.

#### 1.7.2

* Korjauksia ja parannuksia

#### 1.8.0-alpha.8

* Lisätty JSON-jäsennysvirheiden ilmoituksiin asiayhteys **1**
* Hylätään sisäiset fake-ip-kyselyt **2**
* Korjauksia ja parannuksia

**1**:

JSON-jäsennysvirheet sisältävät nyt käsiteltävän avaimen polun. Muutos koskee vain Go-versiolla 1.21 tai uudemmalla käännettyjä ohjelmia.

**2**:

Kaikki sisäiset DNS-kyselyt ohittavat nyt DNS-säännöt, joissa `server` on tyyppiä `fakeip`. Myöskään oletusarvoinen DNS-palvelin ei voi enää olla tyyppiä `fakeip`.

Muutos estää tarkoituksella virheellisen käyttötavan, eikä se yleensä edellytä toimenpiteitä.

#### 1.8.0-alpha.7

* Korjauksia ja parannuksia

#### 1.7.1

* Korjauksia ja parannuksia

#### 1.8.0-alpha.6

* Korjattu sääntöjoukkojen täsmäytyslogiikka **1**
* Korjauksia ja parannuksia

**1**:

Ehdon `rule_set` säännöt voidaan nyt tulkita osaksi sääntöjoukkoja käyttävää sääntöä. Täsmäytyksessä ei siis aina sovelleta tiukkaa JA-logiikkaa.

#### 1.8.0-alpha.5

* Sääntöjoukot alustetaan rinnakkain
* Erotettu `source_ip_is_private` ja `ip_is_private` itsenäisiksi säännöiksi **1**

**1**:

GeoIP:ssä ei koskaan ollut maata nimeltä `private`, vaan toiminto oli toteutettu V2Rayn sisällä. Kun GeoIP merkittiin vanhentuneeksi, erotimme tämän säännön itsenäiseksi. Katso [siirtymisohjeet](/migration/#siirrä-geoip-sääntöjoukkoihin-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Siirretty välimuistitiedoston asetukset Clash API:n asetuksista omaksi kokonaisuudekseen **1**
* Esitelty [sääntöjoukot](/configuration/rule-set/) **2**
* Lisätty komennot `sing-box geoip`, `sing-box geosite` ja `sing-box rule-set` **3**
* Sallittu sisäkkäiset loogiset säännöt **4**

**1**:

Katso [välimuistitiedosto](/configuration/experimental/cache-file/) ja [siirtymisohjeet](/migration/#siirrä-välimuistitiedosto-clash-apista-erillisiin-asetuksiin-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Sääntöjoukko on itsenäinen kokoelma sääntöjä, jotka voi kääntää binäärimuotoon suorituskyvyn parantamiseksi. Vanhoihin GeoIP- ja Geosite-resursseihin verrattuna sääntöjoukko voi sisältää useampia sääntötyyppejä, latautua nopeammin, käyttää vähemmän muistia ja päivittyä automaattisesti.

Katso [reitityksen rule_set-kenttä](/configuration/route/#rule_set), [reitityssääntö](/configuration/route/rule/), [DNS-sääntö](/configuration/dns/rule/), [sääntöjoukko](/configuration/rule-set/), [lähdemuoto](/configuration/rule-set/source-format/) ja [sääntöjoukon sääntö](/configuration/rule-set/headless-rule/).

GEO-resurssien siirto-ohjeet ovat kohdissa [GeoIP:n siirtäminen sääntöjoukkoihin](/migration/#siirrä-geoip-sääntöjoukkoihin-migrate-geoip-to-rule-sets) ja [Geositen siirtäminen sääntöjoukkoihin](/migration/#siirrä-geosite-sääntöjoukkoihin-migrate-geosite-to-rule-sets).

**3**:

Uusilla komennoilla hallitaan GeoIP- ja Geosite-resursseja sekä sääntöjoukkoja. Niillä voi myös siirtää GEO-resursseja sääntöjoukkoihin.

**4**:

Reitityssääntöjen, DNS-sääntöjen ja uusien sääntöjoukkojen sääntöjen loogiset säännöt voivat nyt sisältää muita loogisia sääntöjä.

### 1.7.0

* Korjauksia ja parannuksia

Tärkeimmät muutokset version 1.6 jälkeen

* Lisätty saapuville TUN-yhteyksille [mahdollisuus jättää reittejä pois](/configuration/inbound/tun/)
* Lisätty [saapuvien yhteyksien kuunteluasetus](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Lisätty [V2Rayn HTTPUpgrade-siirtotavan](/configuration/shared/v2ray-transport/#httpupgrade) tuki **2**
* Siirretty multipleksointi ja UoT-palvelin saapuvien yhteyksien käsittelyyn **3**
* Lisätty multipleksointiin TCP Brutal -tuki **4**
* Lisätty reititys- ja DNS-sääntöihin ehdot `wifi_ssid` ja `wifi_bssid` **5**
* Päivitetty quic-go versioon v0.40.0
* Päivitetty gVisor versioon 20231113.0

**1**:

Kun asetus on käytössä ja välitettävä UDP-pyyntö on osoitettu toimialueelle, vastauksessa lähetetään paketin alkuperäinen osoite siihen liitetyn toimialuenimen sijasta.

Asetus varmistaa yhteensopivuuden Surgen ja muiden sellaisten asiakkaiden kanssa, jotka eivät pysty vastaanottamaan toimialuenimellä osoitettuja UDP-paketteja.

**2**:

Otettu käyttöön V2Rayn versiossa 5.10.0.

Uusi HTTPUpgrade-siirtotapa on WebSocketia suorituskykyisempi ja soveltuu paremmin CDN:n väärinkäyttöön.

**3**:

Versiosta 1.7.0 alkaen multipleksointi ei enää ole oletuksena käytössä. Se on otettava erikseen käyttöön saapuvien yhteyksien asetuksissa.

**4**

Hysterian Brutal-ruuhkanhallinta-algoritmi TCP:lle. Linux-palvelimeen on asennettava ydinmoduuli. Lisätietoja on kohdassa [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Tuettu vain Androidin ja Applen alustojen graafisissa asiakasohjelmissa.

#### 1.7.0-rc.3

* Korjauksia ja parannuksia

#### 1.6.7

* Lisätty macOS:n erilliseen graafiseen asiakasohjelmaan painike SystemExtensionin poistamista varten
* Korjattu UDP-käyttäjäkontekstin puuttuminen saapuvista TUIC- ja Hysteria2-yhteyksistä
* Korjauksia ja parannuksia

#### 1.7.0-rc.2

* Korjattu UDP-käyttäjäkontekstin puuttuminen saapuvista TUIC- ja Hysteria2-yhteyksistä
* Lisätty macOS:n erilliseen graafiseen asiakasohjelmaan painike SystemExtensionin poistamista varten

#### 1.6.6

* Korjauksia ja parannuksia

#### 1.7.0-rc.1

* Korjauksia ja parannuksia

#### 1.7.0-beta.5

* Päivitetty gVisor versioon 20231113.0
* Korjauksia ja parannuksia

#### 1.7.0-beta.4

* Lisätty reititys- ja DNS-sääntöihin ehdot `wifi_ssid` ja `wifi_bssid` **1**
* Korjauksia ja parannuksia

**1**:

Tuettu vain Androidin ja Applen alustojen graafisissa asiakasohjelmissa.

#### 1.7.0-beta.3

* Korjattu virhe, jonka vuoksi nollaksi asetettu TTL palautettiin oletusarvoon
* Korjauksia ja parannuksia

#### 1.6.5

* Korjattu kaatuminen, kun saapuvan TUIC-yhteyden todennus epäonnistui
* Korjauksia ja parannuksia

#### 1.7.0-beta.2

* Korjattu kaatuminen, kun saapuvan TUIC-yhteyden todennus epäonnistui
* Päivitetty quic-go versioon v0.40.0
* Korjauksia ja parannuksia

#### 1.6.4

* Korjauksia ja parannuksia

#### 1.7.0-beta.1

* Korjauksia ja parannuksia

#### 1.6.3

* Korjattu profiilien automaattinen päivitys iOS:ssä ja Androidissa
* Korjauksia ja parannuksia

#### 1.7.0-alpha.11

* Korjattu profiilien automaattinen päivitys iOS:ssä ja Androidissa
* Korjauksia ja parannuksia

#### 1.7.0-alpha.10

* Korjattu virhe, jonka vuoksi tcp-brutal ei toiminut TLS:n kanssa
* Korjattu virhe, jonka vuoksi Android-asiakasohjelma ei aina sulkeutunut
* Korjauksia ja parannuksia

#### 1.6.2

* Korjauksia ja parannuksia

#### 1.6.1

* [Android-asiakasohjelmamme](/clients/android/) on nyt saatavilla Google Play Kaupasta ▶️
* Korjauksia ja parannuksia

#### 1.7.0-alpha.6

* Korjauksia ja parannuksia

#### 1.7.0-alpha.4

* Siirretty multipleksointi ja UoT-palvelin saapuvien yhteyksien käsittelyyn **1**
* Lisätty multipleksointiin TCP Brutal -tuki **2**

**1**:

Versiosta 1.7.0 alkaen multipleksointi ei enää ole oletuksena käytössä. Se on otettava erikseen käyttöön saapuvien yhteyksien asetuksissa.

**2**

Hysterian Brutal-ruuhkanhallinta-algoritmi TCP:lle. Linux-palvelimeen on asennettava ydinmoduuli. Lisätietoja on kohdassa [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Lisätty [V2Rayn HTTPUpgrade-siirtotavan](/configuration/shared/v2ray-transport/#httpupgrade) tuki **1**
* Korjauksia ja parannuksia

**1**:

Otettu käyttöön V2Rayn versiossa 5.10.0.

Uusi HTTPUpgrade-siirtotapa on WebSocketia suorituskykyisempi ja soveltuu paremmin CDN:n väärinkäyttöön.

### 1.6.0

* Korjauksia ja parannuksia

Tärkeimmät muutokset version 1.5 jälkeen

* [Apple tvOS -asiakasohjelmamme](/clients/apple/) on nyt saatavilla App Storesta 🍎
* Päivitetty TUICin ja Hysteria2:n BBR-ruuhkanhallinta **1**
* Päivitetty Hysteria2:n Brutal-ruuhkanhallinta
* Lisätty Hysteria2:een asetus `brutal_debug`
* Päivitetty vanha Hysteria-protokolla **2**
* Lisätty komento itse allekirjoitetun TLS-avainparin generoimiseen
* Poistettu [vanhentuneet ominaisuudet](/deprecated/) sovitusti

**1**:

Yhtäkään nykyistä Go-kielellä kirjoitettua BBR-ruuhkanhallintatoteutusta ei ole katselmoitu tai yksikkötestattu. Päivityksen tarkoituksena on korjata vanhan toteutuksen ongelmat useiden pakettien lähetyksessä. Samalla voi ilmetä uusia ongelmia.

**2**

Alkuperäisen tekijän kanssa käytyjen keskustelujen perusteella vanhan protokollan (Hysteria 1) Brutal-ruuhkanhallinta ja QUIC-protokollan parametrit on päivitetty vastaamaan Hysteria 2:ta

#### 1.7.0-alpha.2

* Korjattu versiossa 1.7.0-alpha.1 ilmenneitä virheitä

#### 1.7.0-alpha.1

* Lisätty saapuville TUN-yhteyksille [mahdollisuus jättää reittejä pois](/configuration/inbound/tun/)
* Lisätty [saapuvien yhteyksien kuunteluasetus](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Korjauksia ja parannuksia

**1**:

Kun asetus on käytössä ja välitettävä UDP-pyyntö on osoitettu toimialueelle, vastauksessa lähetetään paketin alkuperäinen osoite siihen liitetyn toimialuenimen sijasta.

Asetus varmistaa yhteensopivuuden Surgen ja muiden sellaisten asiakkaiden kanssa, jotka eivät pysty vastaanottamaan toimialuenimellä osoitettuja UDP-paketteja.

#### 1.5.5

* Korjattu IPv6:n `auto_route`-asetus Linuxissa **1**
* Lisätty koontiversiot vanhoille Windows- ja macOS-järjestelmille **2**
* Korjauksia ja parannuksia

**1**:

Laitteeseen saa nyt yhteyden ulkoisista IPv6-osoitteista, kun `auto_route` on käytössä ja `strict_route` on poissa käytöstä.

**2**:

Koontiversiot on käännetty Go-versiolla 1.20. Se on viimeinen versio, joka toimii Windows 7:ssä ja 8:ssa, Windows Server 2008:ssa ja 2012:ssa sekä macOS 10.13 High Sierrassa ja 10.14 Mojavessa.

#### 1.6.0-rc.4

* Korjauksia ja parannuksia

#### 1.6.0-rc.1

* Lisätty koontiversiot vanhoille Windows- ja macOS-järjestelmille **1**
* Korjauksia ja parannuksia

**1**:

Koontiversiot on käännetty Go-versiolla 1.20. Se on viimeinen versio, joka toimii Windows 7:ssä ja 8:ssa, Windows Server 2008:ssa ja 2012:ssa sekä macOS 10.13 High Sierrassa ja 10.14 Mojavessa.

#### 1.6.0-beta.4

* Korjattu IPv6:n `auto_route`-asetus Linuxissa **1**
* Korjauksia ja parannuksia

**1**:

Laitteeseen saa nyt yhteyden ulkoisista IPv6-osoitteista, kun `auto_route` on käytössä ja `strict_route` on poissa käytöstä.

#### 1.5.4

* Korjattu Clash-välimuistin aiheuttama kaatuminen arm32-laitteilla
* Korjauksia ja parannuksia

#### 1.6.0-beta.3

* Päivitetty vanha Hysteria-protokolla **1**
* Korjauksia ja parannuksia

**1**

Alkuperäisen tekijän kanssa käytyjen keskustelujen perusteella vanhan protokollan (Hysteria 1) Brutal-ruuhkanhallinta ja QUIC-protokollan parametrit on päivitetty vastaamaan Hysteria 2:ta

#### 1.6.0-beta.2

* Lisätty komento itse allekirjoitetun TLS-avainparin generoimiseen
* Päivitetty Hysteria2:n Brutal-ruuhkanhallinta
* Korjattu Clash-välimuistin aiheuttama kaatuminen arm32-laitteilla
* Päivitetty golang.org/x/net versioon v0.17.0
* Korjauksia ja parannuksia

#### 1.6.0-beta.3

* Päivitetty vanha Hysteria-protokolla **1**
* Korjauksia ja parannuksia

**1**

Alkuperäisen tekijän kanssa käytyjen keskustelujen perusteella vanhan protokollan (Hysteria 1) Brutal-ruuhkanhallinta ja QUIC-protokollan parametrit on päivitetty vastaamaan Hysteria 2:ta

#### 1.6.0-beta.2

* Lisätty komento itse allekirjoitetun TLS-avainparin generoimiseen
* Päivitetty Hysteria2:n Brutal-ruuhkanhallinta
* Korjattu Clash-välimuistin aiheuttama kaatuminen arm32-laitteilla
* Päivitetty golang.org/x/net versioon v0.17.0
* Korjauksia ja parannuksia

#### 1.5.3

* Korjattu yhteensopivuus Android 14:n kanssa
* Korjauksia ja parannuksia

#### 1.6.0-beta.1

* Korjauksia ja parannuksia

#### 1.6.0-alpha.5

* Korjattu yhteensopivuus Android 14:n kanssa
* Päivitetty TUICin ja Hysteria2:n BBR-ruuhkanhallinta **1**
* Korjauksia ja parannuksia

**1**:

Yhtäkään nykyistä Go-kielellä kirjoitettua BBR-ruuhkanhallintatoteutusta ei ole katselmoitu tai yksikkötestattu. Päivityksen tarkoituksena on korjata muistivuoto versiossa 1.6.0-alpha.1 käyttöön otetussa uudessa toteutuksessa. Samalla voi ilmetä uusia ongelmia.

#### 1.6.0-alpha.4

* Lisätty Hysteria2:een asetus `brutal_debug`
* Korjauksia ja parannuksia

#### 1.5.2

* [Apple tvOS -asiakasohjelmamme](/clients/apple/) on nyt saatavilla App Storesta 🍎
* Korjauksia ja parannuksia

#### 1.6.0-alpha.3

* Korjauksia ja parannuksia

#### 1.6.0-alpha.2

* Korjauksia ja parannuksia

#### 1.5.1

* Korjauksia ja parannuksia

#### 1.6.0-alpha.1

* Päivitetty TUICin ja Hysteria2:n BBR-ruuhkanhallinta **1**
* Päivitetty quic-go versioon v0.39.0
* Päivitetty gVisor versioon 20230814.0
* Poistettu [vanhentuneet ominaisuudet](/deprecated/) sovitusti
* Korjauksia ja parannuksia

**1**:

Yhtäkään nykyistä Go-kielellä kirjoitettua BBR-ruuhkanhallintatoteutusta ei ole katselmoitu tai yksikkötestattu. Päivityksen tarkoituksena on korjata vanhan toteutuksen ongelmat useiden pakettien lähetyksessä. Samalla voi ilmetä uusia ongelmia.

### 1.5.0

* Korjauksia ja parannuksia

Tärkeimmät muutokset version 1.4 jälkeen

* Lisätty TLS:n [ECH-palvelimen](/configuration/shared/tls/) tuki
* Parannettu TLS:n ECH-asiakkaan määritystä
* Lisätty TLS:n ECH-avainparin generaattori **1**
* Lisätty QUIC-pohjaisiin protokolliin TLS:n ECH-tuki **2**
* Lisätty saapuvien HTTP-yhteyksien `set_system_proxy`-asetukseen KDE-tuki
* Lisätty Hysteria2-protokollan tuki **3**
* Lisätty lähteviin `Selector`- ja `URLTest`-yhteyksiin asetus `interrupt_exist_connections` **4**
* Lisätty ACME-protokollalla TLS-varmenteita myöntävään palveluun DNS01-haasteen tuki **5**
* Lisätty komento `merge` **6**
* Merkitty [vanhentuneet ominaisuudet](/deprecated/)

**1**:

Komento `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Kaikkia saapuvia ja lähteviä yhteyksiä tuetaan, mukaan lukien `Naiveproxy`, `Hysteria[/2]`, `TUIC` ja `V2ray QUIC transport`.

**3**:

Katso [saapuvat Hysteria2-yhteydet](/configuration/inbound/hysteria2/) ja [lähtevät Hysteria2-yhteydet](/configuration/outbound/hysteria2/)

Protokollan kuvaus on osoitteessa [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Katkaise nykyiset yhteydet, kun valittu lähtevä yhteys vaihtuu.

Asetus vaikuttaa vain saapuviin yhteyksiin. Sisäiset yhteydet katkaistaan aina.

**5**:

Vain `Alibaba Cloud DNS` ja `Cloudflare` ovat tuettuja. Katso [ACME-kentät](/configuration/shared/tls#acme-kentät-acme-fields) ja [DNS01-haasteen kentät](/configuration/shared/dns01_challenge/).

**6**:

Komento käsittelee myös määritystiedostossa olevat tiedostopolut ja upottaa niiden osoittamien tiedostojen sisällön, kuten TLS-varmenteet ja yksityiset SSH-avaimet, suoraan määritykseen.

#### 1.5.0-rc.6

* Korjauksia ja parannuksia

#### 1.4.6

* Korjauksia ja parannuksia

#### 1.5.0-rc.5

* Korjattu saapuvien SOCKS5-yhteyksien puutteelliseen todennukseen liittyvä haavoittuvuus
* Korjauksia ja parannuksia

**Tietoturvatiedote**

Tämä päivitys korjaa sing-boxin saapuvien SOCKS-yhteyksien puutteelliseen todennukseen liittyvän haavoittuvuuden. Sen vuoksi hyökkääjä voi ohittaa käyttäjän todennuksen erityisesti muotoillulla pyynnöllä. Suosittelemme välitöntä päivitystä kaikille, joiden käyttäjätodennusta käyttävät SOCKS-palvelimet ovat käytettävissä turvattomassa ympäristössä.

#### 1.4.5

* Korjattu saapuvien SOCKS5-yhteyksien puutteelliseen todennukseen liittyvä haavoittuvuus
* Korjauksia ja parannuksia

**Tietoturvatiedote**

Tämä päivitys korjaa sing-boxin saapuvien SOCKS-yhteyksien puutteelliseen todennukseen liittyvän haavoittuvuuden. Sen vuoksi hyökkääjä voi ohittaa käyttäjän todennuksen erityisesti muotoillulla pyynnöllä. Suosittelemme välitöntä päivitystä kaikille, joiden käyttäjätodennusta käyttävät SOCKS-palvelimet ovat käytettävissä turvattomassa ympäristössä.

#### 1.5.0-rc.3

* Korjauksia ja parannuksia

#### 1.5.0-beta.12

* Lisätty komento `merge` **1**
* Korjauksia ja parannuksia

**1**:

Komento käsittelee myös määritystiedostossa olevat tiedostopolut ja upottaa niiden osoittamien tiedostojen sisällön, kuten TLS-varmenteet ja yksityiset SSH-avaimet, suoraan määritykseen.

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

* Lisätty ACME-protokollalla TLS-varmenteita myöntävään palveluun DNS01-haasteen tuki **1**
* Korjauksia ja parannuksia

**1**:

Vain `Alibaba Cloud DNS` ja `Cloudflare` ovat tuettuja. Katso [ACME-kentät](/configuration/shared/tls#acme-kentät-acme-fields) ja [DNS01-haasteen kentät](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Lisätty lähteviin `Selector`- ja `URLTest`-yhteyksiin asetus `interrupt_exist_connections` **1**
* Korjauksia ja parannuksia

**1**:

Katkaise nykyiset yhteydet, kun valittu lähtevä yhteys vaihtuu.

Asetus vaikuttaa vain saapuviin yhteyksiin. Sisäiset yhteydet katkaistaan aina.

#### 1.4.3

* Korjauksia ja parannuksia

#### 1.5.0-beta.8

* Korjauksia ja parannuksia

#### 1.4.2

* Korjauksia ja parannuksia

#### 1.5.0-beta.6

* Korjattu yhteensopivuusongelmia virallisen Hysteria2-palvelimen ja -asiakkaan kanssa
* Korjauksia ja parannuksia
* Merkitty [vanhentuneet ominaisuudet](/deprecated/)

#### 1.5.0-beta.3

* Korjauksia ja parannuksia
* Päivitetty Hysteria2:n dokumentaatio **1**

**1**:

Lisätty huomautukset yhteensopivuusongelmista virallisen Hysteria2-palvelimen ja -asiakkaan kanssa, kun käytössä on `fastOpen=false` tai UDP:n MTU on vähintään 1200.

#### 1.5.0-beta.2

* Lisätty Hysteria2-protokollan tuki **1**
* Korjauksia ja parannuksia

**1**:

Katso [saapuvat Hysteria2-yhteydet](/configuration/inbound/hysteria2/) ja [lähtevät Hysteria2-yhteydet](/configuration/outbound/hysteria2/)

Protokollan kuvaus on osoitteessa [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Lisätty TLS:n [ECH-palvelimen](/configuration/shared/tls/) tuki
* Parannettu TLS:n ECH-asiakkaan määritystä
* Lisätty TLS:n ECH-avainparin generaattori **1**
* Lisätty QUIC-pohjaisiin protokolliin TLS:n ECH-tuki **2**
* Lisätty saapuvien HTTP-yhteyksien `set_system_proxy`-asetukseen KDE-tuki

**1**:

Komento `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Kaikkia saapuvia ja lähteviä yhteyksiä tuetaan, mukaan lukien `Naiveproxy`, `Hysteria`, `TUIC` ja `V2ray QUIC transport`.

#### 1.4.1

* Korjauksia ja parannuksia

### 1.4.0

* Korjattu virheitä ja päivitetty riippuvuudet

Tärkeimmät muutokset version 1.3 jälkeen

* Lisätty TUIC-tuki **1**
* Lisätty TUIC-asiakkaaseen asetus `udp_over_stream` **2**
* Lisätty MultiPath TCP -tuki **3**
* Lisätty saapuvien TUN-yhteyksien asetukset `include_interface` ja `exclude_interface`
* Toistuvat tehtävät keskeytetään, kun verkkoyhteyttä ei ole tai laite on käyttämättömänä
* Parannettu Androidin ja Applen alustojen asiakasohjelmia

*1*:

Katso [saapuvat TUIC-yhteydet](/configuration/inbound/tuic/) ja [lähtevät TUIC-yhteydet](/configuration/outbound/tuic/)

**2**:

Tämä on [UDP over TCP -protokollan](/configuration/shared/udp-over-tcp/) sovitus TUICille. Se mahdollistaa UDP-liikenteen välityksen QUIC-virtojen kautta, mitä TUIC ei itsessään tue. Koska kyseessä on lisäprotokolla, palvelimena on käytettävä sing-boxia tai muuta sen kanssa yhteensopivaa ohjelmaa.

Tästä tilasta ei ole hyötyä tavallisessa UDP-välityksessä. Käytä sitä vain suoratoistotyyppisen UDP-liikenteen eli käytännössä QUIC-virtojen välitykseen.

*3*:

sing-box on käännettävä Go-versiolla 1.21.

#### 1.4.0-rc.3

* Korjauksia ja parannuksia

#### 1.4.0-rc.2

* Korjauksia ja parannuksia

#### 1.4.0-rc.1

* Korjattu TUICin UDP-liikenne

#### 1.4.0-beta.6

* Lisätty TUIC-asiakkaaseen asetus `udp_over_stream` **1**
* Lisätty saapuvien TUN-yhteyksien asetukset `include_interface` ja `exclude_interface`
* Korjauksia ja parannuksia

**1**:

Tämä on [UDP over TCP -protokollan](/configuration/shared/udp-over-tcp/) sovitus TUICille. Se mahdollistaa UDP-liikenteen välityksen QUIC-virtojen kautta, mitä TUIC ei itsessään tue. Koska kyseessä on lisäprotokolla, palvelimena on käytettävä sing-boxia tai muuta sen kanssa yhteensopivaa ohjelmaa.

Tästä tilasta ei ole hyötyä tavallisessa UDP-välityksessä. Käytä sitä vain suoratoistotyyppisen UDP-liikenteen eli käytännössä QUIC-virtojen välitykseen.

#### 1.4.0-beta.5

* Korjauksia ja parannuksia

#### 1.4.0-beta.4

* Graafiset asiakasohjelmat muistavat nyt, mitkä ryhmät on laajennettu
* Korjauksia ja parannuksia

#### 1.4.0-beta.3

* Korjauksia ja parannuksia

#### 1.4.0-beta.2

* Lisätty MultiPath TCP -tuki **1**
* Poistettu QUIC-tuki Go-versioilta 1.18 ja 1.19 taustakirjastojen muutosten vuoksi
* Korjauksia ja parannuksia

*1*:

sing-box on käännettävä Go-versiolla 1.21.

#### 1.4.0-beta.1

* Lisätty TUIC-tuki **1**
* Toistuvat tehtävät keskeytetään, kun verkkoyhteyttä ei ole tai laite on käyttämättömänä
* Korjauksia ja parannuksia

*1*:

Katso [saapuvat TUIC-yhteydet](/configuration/inbound/tuic/) ja [lähtevät TUIC-yhteydet](/configuration/outbound/tuic/)

#### 1.3.6

* Korjauksia ja parannuksia

#### 1.3.5

* Korjauksia ja parannuksia
* Julkaistu asiakasohjelmamme alustalle [Apple tvOS](/clients/apple/) **1**
* Lisätty Android-asiakasohjelmaan appikohtainen välitys sekä mahdollisuus käynnistää toiminto apin asennuksen tai päivityksen yhteydessä
* Lisätty profiilien jakaminen Android-, iOS- ja macOS-asiakasohjelmiin

**1**:

tvOS 17 -vaatimuksen vuoksi appia ei toistaiseksi voi lähettää App Storeen. Sen voi ladata vain TestFlightin kautta.

#### 1.3.4

* Korjauksia ja parannuksia
* Olemme nyt mukana [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) -kaupassa, ja käyttö on aina maksutonta! Tiukempi ja hitaampi tarkastus viivästyttää kuitenkin kauppaversioiden julkaisua.
* Olemme tehneet macOS-asiakasohjelmasta erillisen version, koska alkuperäisen appilaajennuksen jakelu edellyttää App Storea. Voit ladata sen julkaisutiedostoista nimellä SFM-version-universal.zip.

#### 1.3.3

* Korjauksia ja parannuksia

#### 1.3.1-rc.1

* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3.1-beta.3

* Julkaistu uudet asiakasohjelmamme [iOS:lle](/clients/apple/) ja [macOS](/clients/apple/):lle **1**
* Korjauksia ja parannuksia

**1**:

Vanha TestFlight-linkki ja appi eivät enää toimi.

#### 1.3.1-beta.2

* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3.1-beta.1

* Korjauksia ja parannuksia

### 1.3.0

* Korjattu virheitä ja päivitetty riippuvuudet

Tärkeimmät muutokset version 1.2 jälkeen

* Lisätty [FakeIP](/configuration/dns/fakeip/)-tuki **1**
* Parannettu multipleksointia **2**
* Lisätty [DNS:n käänteisen osoitemäärityksen](/configuration/dns#reverse_mapping) tuki
* Lisätty DNS-sääntötoiminto `rewrite_ttl`
* Lisätty Clash-rajapintaan asetus `store_fakeip`
* Lisätty lähteviin [WireGuard](/configuration/outbound/wireguard#peers)-yhteyksiin usean vertaislaitteen tuki
* Lisätty silmukkayhteyksien tunnistus
* Lisätty Clash-rajapintaan yhteensopivuus Clash.Meta-rajapinnan kanssa
* Yacd-meta ladataan oletuksena, jos määritetty Clashin `external_ui`-hakemisto on tyhjä
* Lisätty lähtevien HTTP-yhteyksien polku- ja otsakeasetukset
* URLTest-tarkistus suoritetaan uudelleen verkon vaihtuessa
* Korjattu TUNin `system`-pino iOS:ssä
* Korjattu verkon seuranta Androidissa ja iOS:ssä
* Päivitetty VLESS- ja XUDP-protokollat
* splice toimii nyt liikennetilastoja keräävien järjestelmien, kuten Clash-rajapinnan, kanssa
* Vähennetty merkittävästi käyttämättömien yhteyksien muistinkäyttöä
* Parannettu DNS-välimuistia
* Lisätty DNS:n [asetus](/configuration/dns#independent_cache) `independent_cache`
* Toteutettu Shadowsocks-asiakas uudelleen
* Lisätty lähteviin VLESS-yhteyksiin multipleksointituki
* Windowsin palomuurisäännöt lisätään automaattisesti, jotta järjestelmän TUN-pino toimii
* Korjattu ShadowTLS-asiakkaan TLS 1.2 -tuki
* Lisätty Clashin välimuistitiedoston [asetus](/configuration/experimental/cache-file/#cache_id) `cache_id`
* Korjattu DNS-siirtotapa `local` Androidissa

*1*:

Katso lisätietoja [usein kysytyistä kysymyksistä](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Lisätty uusi multipleksointiprotokolla `h2mux` ja asetus `padding`. Katso [multipleksointi](/configuration/shared/multiplex/).

#### 1.3-rc2

* Korjattu DNS-siirtotapa `local` Androidissa
* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3-rc1

* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3-beta14

* Korjauksia ja parannuksia

#### 1.3-beta13

* Korjattu fakeip-toimialueiden nimenselvitys  **1**
* Merkitty L3-reititys vanhentuneeksi
* Korjattu virheitä ja päivitetty riippuvuudet

**1**:

Jos yhteyden kohdeosoite saadaan fakeip-palvelimelta, DNS-säännöt, joiden palvelintyyppi on fakeip, ohitetaan.

#### 1.3-beta12

* Windowsin palomuurisäännöt lisätään automaattisesti, jotta järjestelmän TUN-pino toimii
* Korjattu ShadowTLS-asiakkaan TLS 1.2 -tuki
* Lisätty Clashin välimuistitiedoston [asetus](/configuration/experimental/cache-file/#cache_id) `cache_id`
* Korjauksia ja parannuksia

#### 1.3-beta11

* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3-beta10

* Parannettu suoraa kopiointia **1**
* Parannettu DNS-välimuistia
* Lisätty DNS:n [asetus](/configuration/dns#independent_cache) `independent_cache`
* Toteutettu Shadowsocks-asiakas uudelleen **2**
* Lisätty lähteviin VLESS-yhteyksiin multipleksointituki
* Otettu TCP-yhteyden ylläpito käyttöön WireGuardin gVisor-pinon TCP-yhteyksissä
* Korjauksia ja parannuksia

**1**:

* splice toimii nyt liikennetilastoja keräävien järjestelmien, kuten Clash-rajapinnan, kanssa
* Vähennetty merkittävästi käyttämättömien yhteyksien muistinkäyttöä

**2**:

Parannettu suorituskykyä ja vähennetty muistinkäyttöä.

#### 1.3-beta9

* Parannettu multipleksointia **1**
* Korjauksia ja parannuksia

*1*:

Lisätty uusi multipleksointiprotokolla `h2mux` ja asetus `padding`. Katso [multipleksointi](/configuration/shared/multiplex/).

#### 1.2.6

* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3-beta8

* Korjattu TUNin `system`-pino iOS:ssä
* Korjattu verkon seuranta Androidissa ja iOS:ssä
* Päivitetty VLESS- ja XUDP-protokollat **1**
* Korjauksia ja parannuksia

*1*:

Jos vision-liikennevuo on käytössä, päivitys ei ole yhteensopiva VLESSin aiemman XUDP-toteutuksen kanssa.

#### 1.3-beta7

* Lisätty lähteviin HTTP-yhteyksiin asetukset `path` ja `headers`
* Lisätty vanhoihin saapuviin Shadowsocks AEAD -yhteyksiin usean käyttäjän tuki
* Korjauksia ja parannuksia

#### 1.2.4

* Korjauksia ja parannuksia

#### 1.3-beta6

* Korjattu WireGuard-yhteyden muodostaminen uudelleen
* URLTest-tarkistus suoritetaan uudelleen verkon vaihtuessa
* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3-beta5

* Lisätty Clash-rajapintaan yhteensopivuus Clash.Meta-rajapinnan kanssa
* Yacd-meta ladataan oletuksena, jos määritetty Clashin `external_ui`-hakemisto on tyhjä
* Lisätty lähtevien HTTP-yhteyksien polku- ja otsakeasetukset
* Korjauksia ja parannuksia

#### 1.3-beta4

* Korjattu virheitä

#### 1.3-beta2

* clash-dashboard ladataan, jos määritetty Clashin `external_ui`-hakemisto on tyhjä
* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.3-beta1

* Lisätty [DNS:n käänteisen osoitemäärityksen](/configuration/dns#reverse_mapping) tuki
* Lisätty [L3-reitityksen](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) tuki **1**
* Lisätty DNS-sääntötoiminto `rewrite_ttl`
* Lisätty [FakeIP](/configuration/dns/fakeip/)-tuki **2**
* Lisätty Clash-rajapintaan asetus `store_fakeip`
* Lisätty lähteviin [WireGuard](/configuration/outbound/wireguard#peers)-yhteyksiin usean vertaislaitteen tuki
* Lisätty silmukkayhteyksien tunnistus

*1*:

Tällä hetkellä sen avulla voi [reitittää yhteydet suoraan WireGuardiin](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) tai estää yhteyksiä IP-tasolla.

*2*:

Katso lisätietoja [usein kysytyistä kysymyksistä](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Julkaistu [uusi Android-asiakasohjelmamme](/clients/android/)
* Parannettu UDP-liikenteen kohdeosoitteen muunnosta (NAT), kun kohteena on toimialue
* Päivitetty reality-protokolla
* Korjattu DNS-vastauksen TTL-arvon laskenta
* Korjattu V2Rayn HTTP-siirtotavan yhteensopivuus
* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.2.2

* DNS-sääntö hyväksyy nyt lähtevän yhteyden `any` **1**
* Korjattu virheitä ja päivitetty riippuvuudet

*1*:

Voit nyt täsmäyttää palvelinosoitteiden kyselyt lähtevän yhteyden säännöllä `any`. Kaikkia palvelinten toimialueita ei siis tarvitse luetella säännössä `domain`.

#### 1.2.1

* Korjattu oletuspalvelimen nimen puuttuminen V2Rayn HTTP-siirtotavan pyynnöistä
* macOS:n DNS-välimuisti tyhjennetään, kun TUN käynnistetään tai suljetaan
* Korjattu TUNin DNS-kaappauksen yhteensopivuus systemd-resolved-palvelun kanssa

### 1.2.0

* Korjattu virheitä ja päivitetty riippuvuudet

Tärkeimmät muutokset version 1.1 jälkeen

* Julkaistu [uusi iOS-asiakasohjelmamme](/clients/apple/)
* Otettu käyttöön [UDP over TCP -protokollan versio 2](/configuration/shared/udp-over-tcp/)
* Lisätty saapuviin TUN-yhteyksiin [alustakohtaiset asetukset](/configuration/inbound/tun#platform)
* Lisätty [ShadowTLS-protokollan versio 3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Lisätty [VLESS-palvelimen](/configuration/inbound/vless/) ja [vision](/configuration/outbound/vless#flow)-aliprotokollan tuki
* Lisätty [reality TLS](/configuration/shared/tls/) -tuki
* Lisätty [NTP-palvelu](/configuration/ntp/)
* Lisätty [DHCP-DNS-palvelimen](/configuration/dns/server/) tuki
* Lisätty SSH-yhteyksiin [palvelinavaimen tarkistus](/configuration/outbound/ssh/)
* Lisätty DNS-sääntöehto [query_type](/configuration/dns/rule/)
* Lisätty V2Ray-siirtotapojen varajärjestelyjen tuki
* Lisätty HTTP-pohjaisiin V2Ray-siirtotapoihin mukautetun TLS-palvelimen tuki
* Lisätty HTTP-pohjaisiin V2Ray-siirtotapoihin toiminnan tarkistus
* Lisätty useiden määritysten tuki

#### 1.2-rc1

* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.2-beta10

* Lisätty useiden määritysten tuki **1**
* Korjattu virheitä ja päivitetty riippuvuudet

*1*:

Voit nyt antaa parametrin `--config` tai `-c` useita kertoja. Uudella parametrilla `--config-directory` tai `-C` voit ladata kaikki hakemiston määritystiedostot.

Ladatut määritystiedostot järjestetään nimen mukaan. Jos haluat määrätä yhdistämisjärjestyksen, lisää tiedostonimen alkuun numero.

#### 1.1.7

* Parannettu VMess-palvelimen vakautta
* Korjattu virhe, jonka vuoksi `auto_detect_interface` tunnisti oletusliitännän väärin Windowsissa
* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.2-beta9

* Otettu käyttöön [UDP over TCP -protokollan versio 2](/configuration/shared/udp-over-tcp/)
* Lisätty HTTP-pohjaisiin V2Ray-siirtotapoihin toiminnan tarkistus
* Poistettu reality TLS -määrityksen short_id-kentän pituusrajoitus
* Korjattu virheitä ja päivitetty riippuvuudet

#### 1.2-beta8

* Päivitetty reality- ja uTLS-kirjastot
* Korjattu virhe, jonka vuoksi `auto_detect_interface` tunnisti oletusliitännän väärin Windowsissa

#### 1.2-beta7

* Korjattu VLESSin vision-aliprotokollan ja Xray-core-asiakkaan yhteensopivuusongelma
* Parannettu VMess-palvelimen vakautta

#### 1.2-beta6

* Julkaistu [uusi iOS-asiakasohjelmamme](/clients/apple/)
* Lisätty saapuviin TUN-yhteyksiin [alustakohtaiset asetukset](/configuration/inbound/tun#platform)
* Lisätty HTTP-pohjaisiin V2Ray-siirtotapoihin mukautetun TLS-palvelimen tuki
* Lisätty generate-komennot
* Otettu XUDP oletuksena käyttöön VLESSissä
* Päivitetty reality-palvelin
* Päivitetty vision-protokolla
* Korjattu [VLESS-palvelimen käyttäjäkohtainen liikennevuo](/configuration/inbound/vless#usersflow)
* Virheenkorjauksia
* Päivitetty riippuvuudet

#### 1.2-beta5

* Lisätty [VLESS-palvelimen](/configuration/inbound/vless/) ja [vision](/configuration/outbound/vless#flow)-aliprotokollan tuki
* Lisätty [reality TLS](/configuration/shared/tls/) -tuki
* Korjattu yksityisten osoitteiden täsmäytys

#### 1.1.6

* Parannettu VMess-pyyntöjä
* Korjattu IPv6-liikenteen uudelleenohjaus Linuxissa
* Korjattu yksityisten GeoIP-osoitteiden täsmäytys
* Korjattu Hysterian UDP-viestien jäsentäminen
* Korjattu SOCKSin CONNECT-vastaus
* VMess-otsakkeiden suojaus poistetaan käytöstä, kun siirtotapa on käytössä
* Päivitetty QUIC v2:n versionumero ja alkuvaiheen suola-arvo

#### 1.2-beta4

* Lisätty [NTP-palvelu](/configuration/ntp/)
* Lisätty ShadowTLS:ään useiden palvelinnimien ja käyttäjien tuki
* Lisätty ShadowTLS v3:een tiukan tilan tuki
* Lisätty ShadowTLS v3:een uTLS-tuki

#### 1.2-beta3

* Päivitetty QUIC v2:n versionumero ja alkuvaiheen suola-arvo
* Korjattu ShadowTLS v3:n toteutus

#### 1.2-beta2

* Lisätty [ShadowTLS-protokollan versio 3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Lisätty V2Ray-siirtotapojen varajärjestelyjen tuki
* Korjattu Hysterian UDP-viestien jäsentäminen
* Korjattu SOCKSin CONNECT-vastaus
* VMess-otsakkeiden suojaus poistetaan käytöstä, kun siirtotapa on käytössä

#### 1.2-beta1

* Lisätty [DHCP-DNS-palvelimen](/configuration/dns/server/) tuki
* Lisätty SSH-yhteyksiin [palvelinavaimen tarkistus](/configuration/outbound/ssh/)
* Lisätty DNS-sääntöehto [query_type](/configuration/dns/rule/)
* Lisätty V2Rayn [käyttäjätilastojen](/configuration/experimental/v2ray-api/#statsusers) rajapinta
* Lisätty uusi Clashin DNS-kyselyrajapinta
* Parannettu VMess-pyyntöjä
* Korjattu IPv6-liikenteen uudelleenohjaus Linuxissa
* Korjattu yksityisten GeoIP-osoitteiden täsmäytys

#### 1.1.5

* Lisätty Go-version 1.20 tuki
* Korjattu saapuvien yhteyksien DF-oletusarvo
* Korjattu saapuvien Naive-yhteyksien auth_user-reititys
* Korjattu gRPC liten otsake
* Toimialueiden kirjainkoko ohitetaan reitityssäännöissä

#### 1.1.4

* Korjattu DNS-loki
* Korjattu kirjoitusyritys jo suljettuun h2-yhteyteen
* Korjattu UDP-pohjaisen DNS-siirtotavan luonti pelkästä IPv6-osoitteesta

#### 1.1.2

* Korjattu HTTP-välityspalvelimen todennus
* Korjattu käyttäjän tunnistus virtapohjaisesta pakettiyhteydestä
* Korjattu DNS-vastauksen TTL-arvo
* Korjattu pakettiyhteyden ohittaminen
* Järjestelmän välityspalvelimen ohitusluetteloa ei enää korvata
* Parannettu DNS-lokia

#### 1.1.1

* Korjattu ACME-määritys
* Korjattu VMess-pakettiyhteys
* Piilotettu quic-go-kirjaston DF-lipun asetusvirhe

#### 1.1

* Korjattu Clash-välimuistin sulkeminen

Tärkeimmät muutokset version 1.0 jälkeen

* Lisätty tuki käytölle Androidin VPNService-palvelun kanssa
* Lisätty lähteviin WireGuard-yhteyksiin TUN-tuki
* Lisätty järjestelmän TUN-pino
* Lisätty määritysten kommenttisuodatin
* Lisätty asetus, jolla välityspalvelinprotokollan otsakkeesta voi tehdä valinnaisen
* Lisätty Clash-tilan ja sen pysyvän tallennuksen tuki
* Lisätty lähtevien TLS-yhteyksien asetuksiin TLS:n ECH-tuki ja uTLS-tuki
* Lisätty sisäiset simple-obfs ja v2ray-plugin
* Lisätty lähtevät ShadowsocksR-yhteydet
* Lisätty lähtevät VLESS-yhteydet ja XUDP
* Hysterian TCP-kättelyn vastausta ei enää odoteta
* Lisätty kaikkiin saapuviin yhteyksiin V2Rayn mux-tuki
* Lisätty VMessiin XUDP-tuki
* Parannettu WebSocket-kirjoitusta
* Tarkennettu TProxyn paluuliikenteen kirjoitusta
* Korjattu DNS-vuoto, jonka aiheutti Windowsin tavallinen DNS-nimenselvitys usean verkkoliitännän järjestelmissä
* Lisätty kuunteluasetus sniff_timeout
* Lisätty TUNiin mukautettujen reittien tuki
* Lisätty asetus, jolla voi määrittää WireGuardin varatut tavut
* Jaettu bind_address erillisiin IPv4- ja IPv6-asetuksiin
* Lisätty ShadowTLS-versioiden v1 ja v2 tuki

#### 1.1-rc1

* Korjattu h2-palvelimen TLS-määritys
* Korjattu kaatuminen, kun usean käyttäjän saapuvalle Shadowsocks-yhteydelle annettiin virheellinen menetelmä
* Korjattu UDP-kuuntelu
* Korjattu virheellisten pakettien tarkistus macOS:ssä

#### 1.1-beta18

* Parannettu ShadowTLS-palvelimen suojausta aktiivista luotausta vastaan **1**

**1**:

Asetus `fallback_after` on poistettu.

#### 1.1-beta17

* Korjattu ShadowTLS-palvelin **1**

*1*:

Lisätty asetus [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Lisätty x/h2:n uuden aikarajan tuki
* Korjattu kopiointiputki
* Korjattu xplus-pakettien salauksen purku
* Korjattu prosessinimen täsmäytys macOS Venturassa
* Korjattu smux-yhteyden ylläpito
* Korjattu VMess-pyyntöjen puskuri
* Korjattu h2c-siirtotapa
* Korjattu Torin GeoIP-toiminto
* Korjattu mux-asiakkaan UDP-yhteyden muodostus
* Korjattu DNS-siirtotavan oletusstrategia

#### 1.1-beta16

* Parannettu ShadowTLS-palvelinta
* Korjattu DNS-siirtotavan oletusstrategia
* Päivitetty uTLS versioon v1.2.0

#### 1.1-beta15

* Lisätty x/h2:n uuden aikarajan tuki
* Korjattu mux-asiakkaan UDP-yhteyden muodostus
* Korjattu DNS-puskuri
* Korjattu DNS-kyselyn uusiminen QUIC-yhteydellä
* Korjattu TLS-määrityksen luonti
* Korjattu WebSocketin ALPN-neuvottelu
* Korjattu Torin GeoIP-toiminto

#### 1.1-beta14

* Lisätty saapuviin Hysteria-yhteyksiin usean käyttäjän tuki **1**
* Lisätty tavalliseen gRPC-toteutukseen mukautetun TLS-asiakkaan tuki
* Korjattu smux-yhteyden ylläpito
* Korjattu VMess-pyyntöjen puskuri
* Korjattu paikallisen oletus-DNS-palvelimen toiminta
* Korjattu h2c-siirtotapa

*1*:

Kentät `auth` ja `auth_str` on korvattu kentällä `users`.

#### 1.1-beta13

* Lisätty lähteviin WireGuard-yhteyksiin asetus, jolla voi määrittää työsäikeiden määrän
* Jaettu bind_address erillisiin IPv4- ja IPv6-asetuksiin
* Siirretty WFP:n käsittely tiukkaan reititykseen
* Korjattu paniikkivirhe lähtevän WireGuard-yhteyden sulkemisessa
* Korjattu prosessinimen täsmäytys macOS Venturassa
* @HyNetwork korjasi QUIC-yhteyksien siirron
* @HyNetwork korjasi QUIC-asiakkaan SNI-tietojen käsittelyn

#### 1.1-beta12

* Korjattu uTLS-määritys
* Päivitetty quic-go versioon v0.30.0
* Päivitetty cloudflare-tls versioon go1.18.7

#### 1.1-beta11

* Lisätty asetus, jolla voi määrittää WireGuardin varatut tavut
* Korjattu ShadowTLS v2
* Korjattu DNS-liikenteen h3-siirtotapa
* Korjattu kopiointiputki
* Korjattu xplus-pakettien salauksen purku
* Korjattu V2Ray-rajapinta
* Piilotettu verkkoyhteyden puuttumisesta kertova virhe
* Parannettu paikallista DNS-siirtotapaa

#### 1.1-beta10

* Lisätty kuunteluasetus [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Lisätty TUNiin [mukautetun reitin](/configuration/inbound/tun#inet4_route_address) tuki **1**
* Korjattu verkkoliitäntöjen seuranta
* Korjattu WebSocket-kehysten alkuun varattava tila
* Korjattu uTLS-kättely
* Korjattu lähtevät SSH-yhteydet
* Korjattu osiin jaetun QUIC ClientHello -viestin tunnistus
* Korjattu Hysterian DF-lippu
* Korjattu Naiven ylivuoto
* Kohde tarkistetaan ennen UDP-yhteyden muodostamista
* Päivitetty uTLS versioon v1.1.5
* Päivitetty tfo-go versioon v2.0.2
* Päivitetty fsnotify versioon v1.6.0
* Päivitetty grpc versioon v1.50.1

*1*:

Windowsin `strict_route`-asetus on poistettu.

#### 1.0.6

* Korjattu lähtevät SSH-yhteydet
* Korjattu osiin jaetun QUIC ClientHello -viestin tunnistus
* Korjattu Naiven ylivuoto
* Kohde tarkistetaan ennen UDP-yhteyden muodostamista

#### 1.1-beta9

* Korjattu Windowsin reititys **1**
* Lisätty [V2Rayn tilastorajapinta](/configuration/experimental/v2ray-api/)
* Lisätty ShadowTLS v2:n tuki **2**
* Korjauksia ja parannuksia

**1**:

* Korjattu DNS-vuoto, jonka aiheutti Windowsin [tavallinen DNS-nimenselvitys usean verkkoliitännän järjestelmissä](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)
* Windowsin DNS-välimuisti tyhjennetään käynnistyksen ja sulkemisen yhteydessä

**2**:

Katso [saapuvat ShadowTLS-yhteydet](/configuration/inbound/shadowtls#version) ja [lähtevät ShadowTLS-yhteydet](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Korjattu sulkemisen yhteydessä ilmenneitä vuotoja
* Parannettu WebSocket-kirjoitusta
* Tarkennettu TProxyn paluuliikenteen kirjoitusta
* Tarkennettu 4in6-osoitteiden käsittelyä
* Korjattu Shadowsocks-liitännäiset
* Korjattu lähdeosoitteen puuttuminen siirtoyhteydestä
* Korjattu lähtevän SOCKS5-yhteyden muodostaminen täydellisellä toimialuenimellä (FQDN)
* Korjattu lähdeosoitteen lukeminen grpc-go-kirjastosta

#### 1.0.5

* Korjattu lähdeosoitteen puuttuminen siirtoyhteydestä
* Korjattu lähtevän SOCKS5-yhteyden muodostaminen täydellisellä toimialuenimellä (FQDN)
* Korjattu lähdeosoitteen lukeminen grpc-go-kirjastosta

#### 1.1-beta7

* Lisätty saapuviin VMess-yhteyksiin V2Rayn mux-tuki ja XUDP-tuki
* Lisätty lähteviin VMess-yhteyksiin XUDP-tuki
* DF-lippu on oletuksena poissa käytöstä suorissa lähtevissä yhteyksissä
* Korjattu version 1.1-beta6 virheitä

#### 1.1-beta6

* Lisätty [lähtevät URLTest-yhteydet](/configuration/outbound/urltest/)
* Korjattu version 1.1-beta5 virheitä

#### 1.1-beta5

* version-komento tulostaa tunnisteet
* Clashin aloituspyyntö ohjataan ulkoiseen käyttöliittymään
* Siirretty ShadowsocksR-toteutus Clashiin
* Muutettu gVisor valinnaiseksi **1**
* Muutettu toteutus käyttämään miekg/dns-kirjastoa
* Uudistettu sidonnan hallinta
* Korjattu kääntäminen versiolla go1.18
* Korjattu Clashin store-selected-asetus
* Korjattu gRPC-yhteyden sulkeminen
* Korjattu porttisääntöjen täsmäytyslogiikka
* Korjattu Clash-rajapinnan välityspalvelintyyppi

*1*:

Käännöstunniste `no_gvisor` on korvattu tunnisteella `with_gvisor`.

TUNin oletuspinoksi on vaihdettu system.

#### 1.0.4

* Korjattu gRPC-yhteyden sulkeminen
* Korjattu porttisääntöjen täsmäytyslogiikka
* Korjattu Clash-rajapinnan välityspalvelintyyppi

#### 1.1-beta4

* Lisätty sisäänrakennetut [Shadowsocks-liitännäiset](/configuration/outbound/shadowsocks#plugin) simple-obfs ja v2ray-plugin
* Lisätty [lähtevät ShadowsocksR-yhteydet](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Lisätty [lähtevät VLESS-yhteydet ja XUDP](/configuration/outbound/vless/)
* Hysterian TCP-kättelyn vastausta ei enää odoteta
* Korjattu SOCKS4-asiakas
* Korjattu saapuvat Hysteria-yhteydet
* Korjattu samanaikainen kirjoitus

#### 1.0.3

* Korjattu SOCKS4-asiakas
* Korjattu saapuvat Hysteria-yhteydet
* Korjattu samanaikainen kirjoitus

#### 1.1-beta3

* Korjattu mukautetun TLS-asiakkaan käyttö HTTP/2-asiakkaassa
* Korjattu version 1.1-beta2 virheitä

#### 1.1-beta2

* Lisätty Clash-tilan ja sen pysyvän tallennuksen tuki **1**
* Lisätty lähtevien TLS-yhteyksien asetuksiin TLS:n ECH-tuki ja uTLS-tuki **2**
* Korjattu SOCKS4-pyyntö
* Korjattu tyhjän DNS-tuloksen käsittely

*1*:

Nyt tuetaan tilan vaihtamista Clash-rajapinnan kautta sekä asetusta `store-selected`. Katso [kokeelliset ominaisuudet](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) on TLS-laajennus, jolla asiakas voi salata ClientHello-viestinsä alkuosan. Katso [TLS#ECH](/configuration/shared/tls/#ech-kentät-ech-fields).

uTLS on ”crypto/tls”-kirjaston haara, joka vaikeuttaa tunnistamista ClientHello-viestin sormenjäljestä. Katso [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Korjattu SOCKS4-pyyntö
* Korjattu tyhjän DNS-tuloksen käsittely

#### 1.1-beta1

* Lisätty tuki käytölle Androidin VPNService-palvelun kanssa **1**
* Lisätty lähteviin WireGuard-yhteyksiin TUN-tuki **2**
* Lisätty järjestelmän TUN-pino **3**
* Lisätty määritysten kommenttisuodatin **4**
* Lisätty asetus, jolla välityspalvelinprotokollan otsakkeesta voi tehdä valinnaisen
* Lisätty smuxiin mahdollisuus sulkea yhteys vain yhteen suuntaan
* UDP:n DF-lippu asetetaan oletuksena **5**
* Asetettu TUNin MTU-oletusarvoksi 9000
* Päivitetty gVisor versioon 20220905.0

*1*:

Aiemmissa versioissa Androidin VPN ei toiminut, kun TUN oli käytössä.

Nyt voidaan käyttää TUNia VPN-yhteyden kautta ja VPN:ää TUNin kautta. Katso [saapuvat TUN-yhteydet](/configuration/inbound/tun#auto_route).

*2*:

Aiemmissa julkaisuissa lähtevät WireGuard-yhteydet perustuivat suorituskyvyltään heikompaan gVisor-virtuaaliliitäntään.

Järjestelmän verkkoliitännän automaattinen tuki mahdollistaa saman suorituskyvyn kuin wireguard-go.

*3*:

Toteutus ei ole riippuvainen gVisorista, ja joissakin tilanteissa se on suorituskykyisempi.

Yhteensopivuus on heikompi, eikä toteutus välttämättä ole käytettävissä kaikissa ympäristöissä.

*4*:

Nyt tuetaan JSON-määritystiedostoja, joissa on kommentteja.

*5*:

UDP-pakettien pilkkominen on nyt oletuksena estetty.

Kaikki toteutukset, myös shadowsocks-libev, shadowsocks-rust ja quic-go, poistavat segmentoinnin oletuksena käytöstä.

Katso [yhteydenmuodostuskentät](/configuration/shared/dial#udp_fragment) ja [kuuntelukentät](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Korjattu 4in6-osoitteiden täsmäytys ip_cidr-säännössä
* Korjattu Clash-rajapinnan lokitason muotovirhe
* Korjattu tuntematon välityspalvelintyyppi Clash-rajapinnassa

#### 1.0

* Korjattu WireGuard-yhteyden muodostaminen uudelleen
* Korjattu saapuvien Naive-yhteyksien toiminta
* Korjattu JSON-muotovirheen ilmoitus
* Korjattu VMessin lopetussignaalin käsittely
* Korjattu Hysteria-virran virhe
* Korjattu kuuntelijan sulkeminen, kun proxyproto epäonnistui

#### 1.0-rc1

* Korjattu aikaleiman kirjoittaminen lokiin
* Korjattu nollan kirjoittaminen
* Korjattu suorien lähtevien yhteyksien rinnakkainen muodostaminen
* Korjattu Trojanin UDP-kirjoitus
* Korjattu DNS-reititys
* Lisätty Geositen attribuuttituki
* Päivitetty [yhteydenmuodostuskenttien](/configuration/shared/dial/) dokumentaatio

#### 1.0-beta3

* Lisätty [ketjutettujen saapuvien yhteyksien](/configuration/shared/listen#detour) tuki
* Lisätty sääntöehto process_path
* Lisätty uudelleenohjauksen tuki macOS:ään
* Lisätty ShadowTLS:n [saapuvat yhteydet](/configuration/inbound/shadowtls/), [lähtevät yhteydet](/configuration/outbound/shadowtls/) ja [esimerkit](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Korjattu Android-pakettien haku muille käyttäjille kuin laitteen omistajalle
* Korjattu socksaddr-tyyppiehto
* Korjattu smux-istunnon tila
* Uudistettu saapuvien ja lähtevien yhteyksien dokumentaatio
* Pieniä korjauksia

#### 1.0-beta2

* Lisätty [saapuviin TUN-yhteyksiin](/configuration/inbound/tun#strict_route) asetus strict_route
* Lisätty [lähteviin VMess-yhteyksiin](/configuration/outbound/vmess/#packet_encoding) packetaddr-tuki
* Lisätty suorituskykyisempi vaihtoehtoinen gRPC-toteutus
* Lisätty [Docker-levykuva](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Korjattu kohteen korvaaminen liikenteen tunnistuksen perusteella

#### 1.0-beta1

* Ensimmäinen julkaisu

##### 2022/08/26

* Korjattu IPv6-reititys Linuxissa
* Korjattu DNS-viestien lukeminen

##### 2022/08/25

* VMess käyttää arvoa zero arvon auto sijaan, kun TLS on käytössä
* Lisätty Trojaniin ALPN-varatoiminto
* Parannettu ip_cidr-sääntöä
* Korjattu bind_address-asetuksen muotoilu
* Korjattu pakattujen vastausten käsittely HTTP-välityspalvelimessa
* Korjattu yhteyksien reititys

##### 2022/08/24

* Korjattu Naiven täyte
* Korjattu Unixin hakupolku
* Korjattu sellaisten yhteyksien sulkeminen, jotka eivät ole kaksisuuntaisia
* Lisätty ACMEn EAB-tuki
* Korjattu ennenaikainen sulkeminen Windowsissa ja laajennettu virheiden käsittelyä
* Dokumentaation ensimmäinen käännös yksinkertaistetuksi kiinaksi (zh-CN)

##### 2022/08/23

* Lisätty VMessiin ja Trojaniin [V2Ray-siirtotapojen](/configuration/shared/v2ray-transport/) tuki
* Sallittu tavalliset HTTP-pyynnöt saapuvissa Naive-yhteyksissä (Naivea voi nyt käyttää nginxin kanssa)
* Lisätty välityspalvelinprotokollan tuki
* Muistia vapautetaan käynnistyksen jälkeen
* HTTP-pyynnöistä jäsennetään X-Forward-For-otsake
* Lisätty SIGHUP-signaalin käsittely

##### 2022/08/22

* Lisätty jokaiselle [DNS-palvelimelle](/configuration/dns/server/) oma strategia-asetus
* Lisätty lähtevien yhteyksien asetuksiin sidontaosoite

##### 2022/08/21

* Lisätty [lähtevät Tor-yhteydet](/configuration/outbound/tor/)
* Lisätty [lähtevät SSH-yhteydet](/configuration/outbound/ssh/)

##### 2022/08/20

* Yritetään purkaa socksaddr-osoite, jossa IP-osoite on tallennettu toimialuenimenä
* Korjattu pakettien lukeminen Android 12:ssa
* Korjattu reititys joillakin Android-laitteilla
* Parannettu Linuxin prosessihakua
* Korjattu SOCKS5:n käyttäjänimeen ja salasanaan perustuvan todennuspyynnön kirjoittaminen
* Yhteyttä ei sidota verkkoliitäntään, jos kohdeosoite on yksityinen
* Lisätty [Trojan-yhteyden varatoiminto](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Lisätty Hysterian [saapuvat yhteydet](/configuration/inbound/hysteria/) ja [lähtevät yhteydet](/configuration/outbound/hysteria/)
* Lisätty [ACME-protokollaa käyttävä TLS-varmenteiden myöntäjä](/configuration/shared/tls/)
* Määrityksen voi lukea vakiosyötteestä (-c stdin)
* Päivitetty gVisor versioon 20220815.0

##### 2022/08/18

* Korjattu prosessin haku lwIP-pinoa käytettäessä
* Korjattu Shadowsocks-palvelimen kaatuminen
* Korjattu Darwinin TUN-toteutuksen kaatuminen
* Korjattu lokin kirjoittaminen tiedostoon

##### 2022/08/17

* Parannettu asynkronisia DNS-siirtotapoja

##### 2022/08/16

* Lisätty reititys- ja DNS-sääntöihin ip_version-ehto
* Lisätty lähtevät [WireGuard](/configuration/outbound/wireguard/)-yhteydet

##### 2022/08/15

* Lisätty [TUN](/configuration/inbound/tun/)-reititykseen uid-, Android-käyttäjä- ja pakettisääntöjen tuki.

##### 2022/08/13

* Korjattu samanaikainen kirjoittaminen DNS-käsittelyssä

##### 2022/08/12

* Suorituskykyparannuksia
* Lisätty lähteviin [SOCKS](/configuration/outbound/socks/)-yhteyksiin UoT-asetus

##### 2022/08/11

* Lisätty lähteviin [Shadowsocks](/configuration/outbound/shadowsocks/)-yhteyksiin UoT-asetus ja kaikkiin saapuviin yhteyksiin UoT-tuki

##### 2022/08/10

* Lisätty saapuvat [Naive](/configuration/inbound/naive/)-yhteydet kaikkine ominaisuuksineen
* iKirby korjasi DNS-oletuspalvelimen asetuksen [#9]

##### 2022/08/09

Tätä aiempaa muutoslokia ei ole.

[#9]: https://github.com/SagerNet/sing-box/pull/9
