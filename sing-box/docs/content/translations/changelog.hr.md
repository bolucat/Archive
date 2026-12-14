---
title: Popis promjena
---

#### 1.15.0-beta.1

* Dodana je podrška za IKEv2 klijent i poslužitelj **1**
* Poboljšana je interoperabilnost MASQUE klijenta **2**
* Ispravci i poboljšanja

**1**:

Nove krajnje točke [IKEv2 klijent](/configuration/endpoint/ikev2-client/) i [IKEv2 poslužitelj](/configuration/endpoint/ikev2-server/) omogućuju VPN veze putem protokola IKEv2/IPsec. Novi [IKEv2 DNS poslužitelj](/configuration/dns/server/ikev2/) koristi DNS postavke koje pruža VPN poslužitelj.

**2**:

[MASQUE klijent](/configuration/endpoint/masque-client/) sada podržava statičke adrese tunela i nove opcije protokola radi kompatibilnosti s više poslužitelja.

#### 1.15.0-alpha.18

* Dodana je podrška za ponovnu autentifikaciju krajnje točke Tailscale **1**
* Ispravci i poboljšanja

**1**:

Putem grafičkih klijenata, nadzorne ploče ili naredbe `sing-box api tailscale reauthenticate` sada možete ponovno autentificirati krajnju točku [Tailscale](/configuration/endpoint/tailscale/) bez odjave.

#### 1.14.9

* U izdanjima za iOS i tvOS na App Storeu više se ne prihvaća `tun.loopback_address`
* Ispravci i poboljšanja

#### 1.15.0-alpha.17

* tailscale je ažuriran na verziju v1.106.3
* Ispravci i poboljšanja

#### 1.14.8

* Ispravci i poboljšanja

#### 1.15.0-alpha.16

* Ispravci i poboljšanja

#### 1.14.7

* Ispravci i poboljšanja

#### 1.15.0-alpha.15

* Ispravci i poboljšanja

#### 1.14.6

* Ispravci i poboljšanja

#### 1.15.0-alpha.14

* Ukinuta je podrška za go1.25 **1**
* Otklonjen je sukob između paketa grafičkog klijenta za Linux i paketa za naredbeni redak **2**
* quic-go je ažuriran na verziju v0.66.0
* tailscale je ažuriran na verziju v1.106.1
* Ispravci i poboljšanja

**1**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.15.0 potreban je barem Go 1.26.11.

**2**:

Paket [klijenta za stolna računala](/clients/desktop/) za Linux (`SFL`) preimenovan je iz `sing-box` u `sfl` i više ne instalira `/usr/bin/sing-box`. Prije prve instalacije novog paketa postojeći korisnici SFL-a moraju ukloniti stari paket `sing-box`. Podaci pozadinskog procesa u direktoriju `/var/lib/sing-box-daemon` ostaju sačuvani.

#### 1.14.5

* NaiveProxy je ažuriran na verziju 154.0.8037.49-2
* Otklonjen je sukob između paketa grafičkog klijenta za Linux i paketa za naredbeni redak **1**
* Ispravci i poboljšanja

**1**:

Paket [klijenta za stolna računala](/clients/desktop/) za Linux (`SFL`) preimenovan je iz `sing-box` u `sfl` i više ne instalira `/usr/bin/sing-box`. Prije prve instalacije novog paketa postojeći korisnici SFL-a moraju ukloniti stari paket `sing-box`. Podaci pozadinskog procesa u direktoriju `/var/lib/sing-box-daemon` ostaju sačuvani.

#### 1.15.0-alpha.13

* Ispravci i poboljšanja

#### 1.14.4

* Ispravci i poboljšanja

#### 1.15.0-alpha.12

* Ispravci i poboljšanja

#### 1.15.0-alpha.11

* Ispravci i poboljšanja

#### 1.14.3

* Ispravci i poboljšanja

#### 1.15.0-alpha.10

* Ispravci i poboljšanja

#### 1.15.0-alpha.9

* NaiveProxy je ažuriran na verziju 154.0.8037.49-2
* Ispravci i poboljšanja

#### 1.15.0-alpha.8

* Dodane su stavke pravila `dns_server_address` i `dns_search_domain` **1**
* Ispravci i poboljšanja

**1**:

Pravila mogu provjeravati adrese poslužitelja i domene pretraživanja koje DNS poslužitelji dobivaju od sustava, putem DHCP-a ili VPN-a.

Pogledajte odjeljke [Pravilo usmjeravanja](/configuration/route/rule/#dns_server_address) i [DNS pravilo](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Ispravci i poboljšanja

#### 1.15.0-alpha.7

* Dodana je podrška za MASQUE klijent i poslužitelj **1**
* Dodana je podrška za HTTP/2, HTTP/3 i UDP na HTTP proxyju **2**
* Dodana je podrška za vezivanje uz cijeli certifikat u TLS-u **3**
* Ispravci i poboljšanja

**1**:

Nove krajnje točke [MASQUE klijent](/configuration/endpoint/masque-client/) i [MASQUE poslužitelj](/configuration/endpoint/masque-server/) omogućuju posredovanje u IP prometu putem HTTP-a (CONNECT-IP). Podržavaju HTTP/1.1, HTTP/2 i HTTP/3, dodjelu adresa i oglašavanje ruta. Mogu koristiti interni mrežni stog ili TUN sučelje sustava.

**2**:

Implementacija HTTP proxyja napisana je iznova. Dolazne i odlazne HTTP veze sada podržavaju HTTP/2, HTTP/3 i posredovanje u UDP prometu putem metode CONNECT-UDP.

Odlazne HTTP veze sada prema zadanim postavkama koriste HTTP/2 i po potrebi automatski prelaze na HTTP/1.1. Konfiguracije s opcijom `path` ili zaglavljem `Host` i dalje koriste HTTP/1.1. HTTP/3 možete omogućiti opcijom `version`.

Izraz „MASQUE VPN“ obično označava CONNECT-IP. Kombinacija metoda CONNECT i CONNECT-UDP proširuje mogućnosti HTTP proxyja. IETF za CONNECT-UDP i CONNECT-IP koristi zajednički naziv [MASQUE](https://datatracker.ietf.org/wg/masque/about/). Tradicionalna metoda CONNECT za posredovanje u TCP prometu sama po sebi nije protokol skupine MASQUE.

Pogledajte odjeljke [Dolazne HTTP veze](/configuration/inbound/http/) i [Odlazne HTTP veze](/configuration/outbound/http/).

**3**:

Nove TLS opcije `certificate_sha256` i `client_certificate_sha256` omogućuju vezivanje uz SHA-256 sažetak cijelog certifikata te nadopunjuju postojeće opcije za vezivanje uz javni ključ.

Pogledajte odjeljak [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Ispravci i poboljšanja

#### 1.15.0-alpha.5

* Dodana je podrška za Tailcat **1**
* Ispravci i poboljšanja

**1**:

[Tailcat](https://github.com/tailscale/tailcat) je podatkovna ravnina Tailscalea bez upravljačke ravnine. Obuhvaća izravne WireGuard tunele između dviju točaka koji se uspostavljaju putem DERP-a i podržavaju prolazak kroz NAT.

Pogledajte odjeljke [Dolazne veze Tailcat](/configuration/inbound/tailcat/) i [Odlazne veze Tailcat](/configuration/outbound/tailcat/).

Usluga DERP može provjeravati klijente Tailcat pomoću novih opcija `verify_client_inbound` i `verify_client_key`. Pogledajte odjeljak [Usluga DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Ispravci i poboljšanja

#### 1.14.1

* Ispravci i poboljšanja

#### 1.15.0-alpha.3

* Novi TCP/IP stog znatno poboljšava performanse TUN-a **1**
* Ispravci i poboljšanja

**1**:

Od verzije 1.15.0 sing-tun koristi vlastiti TCP/IP stog koji u odnosu na sve dosadašnje implementacije postiže znatno bolje vršne performanse, troši manje energije i zauzima manje memorije. Za njegovu upotrebu uklonite opciju `stack`.

Opcija `stack` zastarjela je i uklonit će se u verziji sing-box 1.17.0. Pogledajte odjeljak [Migracija](/migration/#migracija-tun-stoga-migrate-tun-stack).

#### 1.15.0-alpha.1

* Opcija `auto_redirect` sada je u potpunosti funkcionalna na Androidu **1**
* Dodana je opcija `on_demand` za krajnje točke **2**
* Dodano je spremanje podataka u međuspremnik pri pisanju u datoteku predmemorije **3**
* Ispravci i poboljšanja

**1**:

Android sada u potpunosti podržava `auto_redirect` putem usluge grafičkog klijenta s ovlastima korisnika root ili ljuske s istim ovlastima.

Pogledajte odjeljak [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Omogućeno je prekidanje veze s krajnjom točkom po potrebi.

Pogledajte odjeljke [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN klijent](/configuration/endpoint/openvpn-client/#on_demand) i [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Pogledajte odjeljak [Datoteka predmemorije](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Važne promjene od verzije 1.13

* Klijenti za iOS i tvOS ponovno su dostupni u trgovini [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Dodana je podrška za OpenVPN klijent i poslužitelj **2**
* Dodana je podrška za OpenConnect klijent **3**
* Dodana je podrška za protokol Snell **4**
* Dodana je podrška za prosljeđivanje na trećem sloju (L3) i uveden je izlaz bridge **5**
* Dodana je podrška za mrežne prostore imena **6**
* Predstavljamo uslugu sing-box API, nadzornu ploču i daljinsko upravljanje **7**
* Dodana je naredba `api` **8**
* Dodane su usluge USB/IP **9**
* Dodana je usluga Hysteria Realm i podrška za prolazak kroz NAT u protokolu Hysteria2 **10**
* Za Hysteria2 dodani su oponašanje QUIC otiska preglednika Chrome, profil BBR-a, nasumični intervali promjene porta i prikrivanje prometa metodom gecko **11**
* Dodani su radnja DNS pravila `evaluate`, polja za podudaranje odgovora i paralelna procjena DNS odgovora **12**
* `ip_version` i `query_type` sada se primjenjuju i na interne DNS upite **13**
* Ispravljeno je nedefinirano ponašanje pri provjeri podudaranja sa skupom pravila **14**
* Dodana je optimistična DNS predmemorija **15**
* Dodane su opcije za vremensko ograničenje DNS upita **16**
* Dodani su mDNS poslužitelj i stavka DNS pravila `preferred_by` **17**
* Dodane su stavke pravila `source_mac_address` i `source_hostname` **18**
* Omogućena je prilagodba DNS načina rada TUN-a, a DNS promet sučelja sada se prema zadanim postavkama preusmjerava **19**
* Dodane su nove opcije za UDP NAT **20**
* Dodana je podrška za `sniff` pri prethodnoj provjeri podudaranja **21**
* Objedinjeni su HTTP klijenti **22**
* Ujednačeni su parametri za HTTP/2 i QUIC **23**
* Podrška za ACME preoblikovana je u sustav pružatelja certifikata **24**
* Dodani su pružatelji certifikata Cloudflare Origin CA i Tailscale **25**
* Dodano je lažiranje TLS prometa **26**
* Dodani su moduli za TLS sustava Windows i Appleovih platformi te Appleov modul za HTTP **27**
* Dodana je podrška za Tailscale SSH poslužitelj i Taildrop **28**
* Dodana je podrška za JSON shemu **29**
* Skupovi pravila sada podržavaju više oznaka i opciju `initial_path` **30**
* Dodana je stavka `package_name_regex` za pravila usmjeravanja, DNS pravila i pravila bez zaglavlja
* Dodane su stavke DNS pravila `query_client_subnet` i `query_dnssec` te opcija `remove_client_subnet` za radnje DNS pravila
* Za odlazne SSH veze dodane su opcije za odabir šifre, MAC-a i algoritma za razmjenu ključeva
* Dodane su dolazne veze cloudflared
* Dodane su opcije TUN-a `include_mac_address` i `exclude_mac_address`
* Dodana je TLS opcija `handshake_timeout`
* Dodane su opcije `listen_port` i `accept_search_domain` za Tailscale
* Komentari se čuvaju pri oblikovanju
* Prema dogovoru uklonjene su [zastarjele značajke](/deprecated/)
* Predstavljamo [sing-box za stolna računala](/clients/desktop/) sa sustavom Windows ili Linux **31**
* Dodano je izdanje za iOS uređaje s jailbreakom **32**
* Na Appleovim platformama, Androidu i stolnim računalima dodani su automatsko dovršavanje u uređivaču JSON-a, izvješće o potrošnji energije i šifriranje izvezenih izvješća te je poboljšan alat za ažuriranje
* Za pakete za Linux i Docker dodani su kanali izdanja beta, testing i oldstable **33**
* Ukinuta je podrška za go1.24 **34**
* quic-go je ažuriran na verziju v0.61.0
* gVisor je ažuriran na verziju 20260727.0
* Tailscale je ažuriran na verziju v1.102.1
* uTLS je ažuriran na verziju v1.8.7
* NaiveProxy je ažuriran na verziju v150.0.7871.63-2

**1**:

Klijenti za Appleove platforme premješteni su na novi Appleov račun razvojnog programera. Klijenti za iOS i tvOS ponovno su dostupni na App Storeu pod nazivom sing-box MT. Korisnici prethodne verzije s App Storea (sing-box VT) moraju instalirati novu aplikaciju.

Zbog ograničenja ovlasti za aplikacije SFM više nije dostupan na App Storeu za macOS. Koristite [samostalnu verziju](/clients/apple/#preuzimanje-samostalna-verzija-za-macos). Profili i postavke iz prethodne aplikacije ne prenose se automatski. Pogledajte odjeljak [Migracija](/migration/#migracija-podataka-samostalnog-klijenta-za-macos-migrate-the-macos-standalone-client-data).

**2**:

Nove krajnje točke [OpenVPN klijent](/configuration/endpoint/openvpn-client/) i [OpenVPN poslužitelj](/configuration/endpoint/openvpn-server/) kompatibilne su sa standardnim OpenVPN klijentima i poslužiteljima. Podržavaju način rada sa statičkim ključem, starije šifre i algoritme za izračun sažetka, provjere certifikata kompatibilne s OpenVPN-om te opcije za adresiranje tunela, izračun MSS-a, prozore zaštite od ponavljanja, vremenske brojače i ponovno pregovaranje o TLS-u. Novi [OpenVPN DNS poslužitelj](/configuration/dns/server/openvpn/) koristi DNS opcije koje šalju OpenVPN poslužitelji. Interaktivna autentifikacija klijenata dostupna je putem grafičkih klijenata za sing-box i [nadzorne ploče](https://github.com/SagerNet/sing-box-dashboard).

**3**:

Nova krajnja točka [OpenConnect klijent](/configuration/endpoint/openconnect/) podržava VPN poslužitelje Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure i Juniper Network Connect. Podržava jedinstvenu prijavu (SSO) za AnyConnect, postojeće sesije autentifikacije, autentifikaciju tokenima OIDC Bearer, kompresiju za AnyConnect i Fortinetovu provjeru računala putem opcije [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). Novi [OpenConnect DNS poslužitelj](/configuration/dns/server/openconnect/) koristi poslane postavke razrješivača za podijeljeni DNS. Interaktivna autentifikacija dostupna je putem grafičkih klijenata za sing-box i [nadzorne ploče](https://github.com/SagerNet/sing-box-dashboard).

**4**:

Tim koji razvija Surge smatra da protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) može ostati prikriven dok je izvorni kôd zatvoren, a upotreba ograničena. U 2026. to više nije moguće. Snell i dalje ima prednosti koje drugi protokoli s naizgled nasumičnim prometom nemaju, poput podrške za multipleksiranje uz očuvanje pune semantike TCP-a i raznolikih obilježja prometa. Stoga smo ga [implementirali u jeziku Go](https://github.com/SagerNet/sing-snell) kako ne bismo iznova izmišljali kotač. Podržane su sve značajke osim QUIC proxyja iz verzije 5. Ponašanje je što sličnije službenoj implementaciji, a performanse su barem jednako dobre.

Pogledajte odjeljke [Dolazne veze Snell](/configuration/inbound/snell/) i [Odlazne veze Snell](/configuration/outbound/snell/).

**5**:

Nakon uvođenja podrške za ICMP proxy u verziji sing-box 1.13.0 sada se i TCP i UDP promet s ulaza na trećem sloju (TUN, WireGuard i Tailscale) može izravno proslijediti krajnjim točkama WireGuard i Tailscale na istom sloju (L3), bez pretvorbe s trećeg na četvrti sloj (L4).

Novi izlaz [`bridge`](/configuration/outbound/bridge/) odgovara izlazu `direct` na sloju L3. Promet na tom sloju (TCP, UDP i ICMP) s TUN sučelja ili drugih krajnjih točaka sloja L3 prosljeđuje izravno kroz mrežno sučelje. Zahtijeva povišene ovlasti i podržan je na Linuxu, macOS-u, Windowsu (putem WinDiverta), Androidu s pristupom korisniku root i iOS-u s jailbreakom. Radi i sa stavkom pravila usmjeravanja [`preferred_by`](/configuration/route/rule/#preferred_by).

Pogledajte odjeljak [Prethodna provjera podudaranja](/configuration/shared/pre-match/).

**6**:

Nova opcija [`network_namespaces`](/configuration/network-namespace/) definira mrežne prostore imena na Linuxu za dolazne i odlazne veze. Na njih se pozivate oznakom u novom polju [`netns`](/configuration/inbound/tun/#netns) za tun te u postojećim poljima `netns` za [osluškivanje](/configuration/shared/listen/#netns) i [uspostavu veze](/configuration/shared/dial/#netns).

Vrsta [`unshare`](/configuration/network-namespace/unshare/) stvara prostor imena pri pokretanju bez potrebe za ovlastima korisnika root. Čak i bez tih ovlasti sing-box može stvoriti TUN sučelje (uključujući `auto_route` i `auto_redirect`) unutar prostora imena u koji možete ući naredbom `nsenter`.

**7**:

Nova [usluga sing-box API](/configuration/service/api/) gRPC je poslužitelj za nadzor i upravljanje pokrenutom instancom programa sing-box. Nudi isto sučelje kojim se grafički klijenti koriste lokalno za pregled stanja usluge, zapisnika i grupa odlaznih veza (odabir i testiranje URL-ova), odabir načina rada Clash, praćenje veza te alate poput testova kvalitete mreže, STUN testova i operacija Tailscalea. Pomoću opcije [`dashboard`](/configuration/service/api/#dashboard) može i preuzimati, ažurirati i posluživati [sing-box-dashboard](/configuration/service/api/#dashboard) izravno na priključku na kojem osluškuje.

Grafički klijenti mogu upravljati udaljenim instancama programa sing-box na kojima je pokrenuta usluga API-ja. Novi web-klijent [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) za tu uslugu pruža gotovo isti doživljaj kao grafički klijenti. Javna instanca dostupna je na adresi <http://sing-box-dashboard.sagernet.org> (kraća adresa je dash.sing-box.app).

**8**:

Nova naredba `sing-box api` služi kao klijent za [uslugu API-ja](/configuration/service/api/) u naredbenom retku. Omogućuje iste radnje kao grafički klijenti i nadzorna ploča.

**9**:

Nove usluge [USB/IP poslužitelj](/configuration/service/usbip-server/) i [USB/IP klijent](/configuration/service/usbip-client/) izvoze i uvoze USB uređaje putem protokola [USB/IP](https://usbip.sourceforge.net/). Temelje se na projektu [sing-usbip](https://github.com/SagerNet/sing-usbip) koji omogućuje priključivanje uređaja tijekom rada uz očuvanu kompatibilnost sa standardnim USB/IP-om. Lokalni uređaji odabrani u konfiguraciji (`provider: default`) izvoze se putem naredbenog retka na Linuxu, Windowsu i macOS-u uz povišene ovlasti (macOS dodatno zahtijeva izdanje s CGO-om i isključenu zaštitu integriteta sustava). Uz `provider: dynamic` uređaje tijekom rada putem usluge API-ja pružaju grafički klijenti ili [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**10**:

Nova [usluga Hysteria Realm](/configuration/service/hysteria-realm/) povezuje sudionike pri prolasku kroz NAT u protokolu Hysteria2. Poslužitelji Hysteria2 iza NAT-a registriraju se u usluzi Realm putem novog polja [`realm`](/configuration/inbound/hysteria2/#realm) za dolazne veze, a klijenti se s njima povezuju preko te usluge putem novog polja [`realm`](/configuration/outbound/hysteria2/#realm) za odlazne veze. Opcija [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ograničava veze s uslugom Realm na jednu verziju IP-a, a [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) održava preslikavanje UDP porta na lokalnom pristupniku putem UPnP-a ili NAT-PMP-a.

**11**:

Veze klijenta Hysteria2 sada prema zadanim postavkama oponašaju Chromeovo QUIC rukovanje, što otežava prepoznavanje prometa po otisku rukovanja. Budući da Chrome ne navodi podršku za Ed25519, rukovanje s poslužiteljima koji koriste certifikate Ed25519 neće uspjeti. Pogledajte [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Dodani su i [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) i [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) te nova vrsta prikrivanja QUIC prometa `gecko` uz postojeću vrstu `salamander`. Moguće je prilagoditi [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) i [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

Polja za podudaranje odgovora ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) i [`response_extra`](/configuration/dns/rule/#response_extra)) služe za provjeru procijenjenog DNS odgovora. Omogućuje ih novo polje [`match_response`](/configuration/dns/rule/#match_response), a popunjava ih prethodna radnja DNS pravila [`evaluate`](/configuration/dns/rule_action/#evaluate). Radnja [`respond`](/configuration/dns/rule_action/#respond) može i izravno vratiti procijenjeni odgovor.

Radnja `evaluate` može svakom odgovoru dodijeliti oznaku `tag` kako bi se istodobno moglo čuvati više procijenjenih odgovora i birati među njima pomoću označenih pravila `match_response`. Novo polje [`race`](/configuration/dns/rule_action/#race) omogućuje paralelno nadmetanje pravila koja ovise o odgovoru. Primjenjuje se prvo pravilo koje zadovolji uvjete, a preostali se upiti otkazuju. Opcija `speculative` može pokrenuti upite `evaluate` i `route` dok nadmetanje pravila još traje.

Time zastarijevaju stara polja za filtriranje adresa u DNS pravilima (`ip_cidr` i `ip_is_private` bez `match_response`), stara opcija `strategy` za radnje DNS pravila i stara stavka DNS pravila `rule_set_ip_cidr_accept_empty`. Sve će se te stavke ukloniti u verziji sing-box 1.16.0. Pogledajte odjeljak [Migracija](/migration/#migracija-polja-filtra-adresa-na-podudaranje-odgovora-migrate-address-filter-fields-to-response-matching).

**13**:

Polja `ip_version` i `query_type` u DNS pravilima te `query_type` u povezanim skupovima pravila sada se primjenjuju pri svakoj provjeri DNS pravila. To uključuje provjere pri internom razrješavanju domena bez određenog DNS poslužitelja (primjerice pri radnji pravila usmjeravanja `resolve` bez postavljenog polja `server`). Kombiniranje tih polja s bilo kojim od starih DNS polja označenih kao zastarjela u točki **12** unutar iste DNS konfiguracije više nije podržano. Takva se konfiguracija odbija pri pokretanju. Pogledajte odjeljak [Migracija](/migration/#promjene-ponašanja-polja-ip_version-i-query_type-u-dns-pravilima-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

Provjera podudaranja sa skupom pravila oduvijek se opisivala kao objedinjena provjera. Pritom se polja pravila iz skupa smatraju dijelom pravila koje se na taj skup poziva. Takav je opis intuitivan samo kada skup sadrži jedno pravilo vrste `default` bez opcije `invert`. Objedinjena provjera sada je ograničena upravo na taj slučaj. Svaki drugi skup na koji se pravilo poziva provjerava se kao `other field`, što znači da je dovoljno da bilo koje pravilo iz skupa samostalno zadovolji uvjete. Budući da je prijašnje ponašanje u ispravljenim slučajevima bilo praktički nedefinirano, neintuitivno i teško razumljivo, ovu promjenu ne smatramo nekompatibilnom s prethodnim verzijama, osim za konfiguracije koje su radile iako njihovi autori nisu razumjeli zašto.

**15**:

Optimistična DNS predmemorija odmah vraća odgovor iz predmemorije kojemu je istekao rok valjanosti i osvježava ga u pozadini. Tako se smanjuju najdulja kašnjenja kod ponovljenih upita. Uključuje se opcijom [`optimistic`](/configuration/dns/#optimistic) u DNS postavkama, a nova opcija datoteke predmemorije [`store_dns`](/configuration/experimental/cache-file/#store_dns) omogućuje očuvanje podataka nakon ponovnog pokretanja. Radnje DNS pravila i radnja pravila usmjeravanja `resolve` imaju i polje [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) za pojedinačne upite.

Time zastarijevaju DNS opcija `independent_cache` i opcija datoteke predmemorije `store_rdrc` (zamjenjuje je `store_dns`). Obje će se ukloniti u verziji sing-box 1.16.0. Pogledajte odjeljak [Migracija](/migration/#migracija-neovisne-dns-predmemorije-migrate-independent-dns-cache).

**16**:

Dodana je opcija [`dns.timeout`](/configuration/dns/#timeout) čiju vrijednost možete promijeniti za pojedinačne upite putem [radnje DNS pravila](/configuration/dns/rule_action/#timeout) i [radnje pravila usmjeravanja `resolve`](/configuration/route/rule_action/#timeout). Dodano je i polje `timeout` u [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

Novi [mDNS poslužitelj](/configuration/dns/server/mdns/) šalje upite višesmjernim prijenosom na lokalnoj mreži. Zadani [lokalni DNS poslužitelj](/configuration/dns/server/local/) razrješava i `*.local.` te obrnute zone lokalnih adresa veze za IPv4 i IPv6. Nova opcija [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) za imena računala s jednom oznakom vraća odgovore [razrješivača susjeda](/configuration/shared/neighbor/).

Nova stavka DNS pravila [`preferred_by`](/configuration/dns/rule/#preferred_by) provjerava smatra li neki od navedenih DNS poslužitelja domenu jednim od svojih preferiranih imena. Podržane su vrste poslužitelja `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` i `resolved`.

**18**:

Nove stavke pravila omogućuju prepoznavanje uređaja u lokalnoj mreži po MAC adresi i imenu računala putem [razrješavanja susjeda](/configuration/shared/neighbor/). Podržane su na Linuxu i macOS-u te u grafičkim klijentima za Android i macOS.

Pogledajte odjeljke [Pravilo usmjeravanja](/configuration/route/rule/#source_mac_address) i [DNS pravilo](/configuration/dns/rule/#source_mac_address).

**19**:

Za dolazne TUN veze dodani su [`dns_mode`](/configuration/inbound/tun/#dns_mode) i [`dns_address`](/configuration/inbound/tun/#dns_address). Zadani način rada `hijack` sada postavlja DNS sučelja putem mehanizama platforme (`systemd-resolved` na Linuxu, zaseban DNS za svako sučelje na Windowsu i Appleovim platformama) i postavlja preusmjeravanje DNS prometa na razini platforme (pravilo `iproute2` na Linuxu, nftables DNAT kad je uključen `auto_redirect`, filtri WFP-a na Windowsu kad je uključen `strict_route`).

**20**:

Nova polja za [UDP NAT](/configuration/shared/udp-nat/), [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) i [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max), određuju ponašanje NAT-a pri preslikavanju i filtriranju te najveći broj UDP NAT sesija za dolazne TUN i TProxy veze i krajnju točku WireGuard.

**21**:

Radnja `sniff` sada radi pri prethodnoj provjeri podudaranja za UDP veze.

Pogledajte odjeljak [Prethodna provjera podudaranja](/configuration/shared/pre-match/#sniff).

**22**:

Nova opcija najviše razine [`http_clients`](/configuration/shared/http-client/) definira HTTP klijente za višekratnu upotrebu (modul, verzija, modul za uspostavu veze, TLS te parametri za HTTP/2 i QUIC). Komponente koje šalju odlazne HTTP zahtjeve, odnosno udaljeni skupovi pravila, pružatelji certifikata ACME i Cloudflare Origin CA te DERP-ov `verify_client_url`, sada prihvaćaju izravno navedeni objekt HTTP klijenta ili oznaku stavke iz `http_clients`. Time se zamjenjuju polja za uspostavu veze i TLS koja su se prije navodila zasebno u svakoj komponenti.

Opcija [`route.default_http_client`](/configuration/route/#default_http_client) odabire zadani klijent za udaljene skupove pravila. Prijašnji zamjenski postupak (upotreba zadanog izlaza kada je `http_clients` posve prazan) zastario je i uklonit će se u verziji sing-box 1.16.0 zajedno sa starom opcijom `download_detour` za udaljene skupove pravila.

**23**:

Odlazne veze koje se temelje na QUIC-u ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) i HTTP klijenti koji koriste HTTP/2 ili HTTP/3 sada dijele parametre za [HTTP/2](/configuration/shared/http2/) i [QUIC](/configuration/shared/quic/).

Time zastarijevaju polja `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` i `disable_mtu_discovery` za podešavanje protokola Hysteria v1. Uklonit će se u verziji sing-box 1.16.0.

**24**:

ACME opcije izravno navedene u TLS postavkama zastarjele su. Zamjenjuje ih sustav [pružatelja certifikata](/configuration/shared/certificate-provider/) na koji se pozivate novim TLS poljem [`certificate_provider`](/configuration/shared/tls/#certificate_provider). Pružatelj [ACME](/configuration/shared/certificate-provider/acme/) dobio je opcije `account_key`, `key_type`, `profile` (uključujući certifikate za IP adrese) i `http_client`, a pružatelji [provjere DNS-01](/configuration/shared/dns01_challenge/) opcije `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` i `override_domain`. Pogledajte odjeljak [Migracija](/migration/#migracija-umetnutog-acme-a-na-pružatelja-certifikata-migrate-inline-acme-to-certificate-provider).

**25**:

Pogledajte odjeljke [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) i [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Dodana su polja [`spoof`](/configuration/shared/tls/#spoof) i [`spoof_method`](/configuration/shared/tls/#spoof_method) za odlazne TLS veze te polja [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) i [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) za radnje pravila usmjeravanja. Kad je ta mogućnost uključena, prije stvarnog rukovanja šalje se lažni ClientHello s dopuštenom vrijednošću SNI-ja kako bi se zavarali posredni mrežni uređaji koji filtriraju promet prema SNI-ju. Na Linuxu i macOS-u potrebne su ovlasti `CAP_NET_RAW` i `CAP_NET_ADMIN` ili ovlasti korisnika root, a na Windowsu administratorske ovlasti (ARM64 nije podržan).

**27**:

Nova vrijednost `windows` opcije [`engine`](/configuration/shared/tls/#engine) za odlazne TLS veze usmjerava TLS rukovanje kroz Schannel putem SSPI-ja na Windowsu međuverzije 17763 ili novije.

Nova vrijednost `apple` opcije `engine` za odlazne TLS veze usmjerava TLS rukovanje kroz `Network.framework`, a nova vrijednost `apple` [opcije `engine` HTTP klijenta](/configuration/shared/http-client/#engine) usmjerava HTTP zahtjeve kroz `NSURLSession`.

**28**:

Novo polje [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) pokreće Tailscale SSH poslužitelj na portu 22 u mreži tailnet. Pristupom se upravlja putem SSH popisa za kontrolu pristupa (ACL) u administratorskoj konzoli Tailscalea.

Krajnje točke [Tailscale](/configuration/endpoint/tailscale/) sada podržavaju i [Taildrop](https://tailscale.com/kb/1106/taildrop). Primljene datoteke spremaju se u direktorij određen opcijom [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Datoteke možete slati i njima upravljati putem grafičkih klijenata, nadzorne ploče ili naredbe `sing-box api`.

**29**:

Za konfiguraciju programa sing-box sada je dostupna [JSON shema](/configuration/schema/) koja omogućuje automatsko dovršavanje i provjeru valjanosti u kompatibilnim uređivačima. Shemu objavljenu uz dokumentaciju možete odabrati novim poljem najviše razine `$schema`, a nova naredba `sing-box schema` generira shemu koja odgovara trenutačnoj izvršnoj datoteci i oznakama s kojima je izgrađena.

**30**:

Polje [`tag`](/configuration/rule-set/#tag) skupa pravila sada prihvaća popis oznaka kako biste odjednom mogli definirati više skupova pravila s istim ostalim opcijama. Pritom se rezervirano mjesto `{tag}` u polju `path` ili `url` zamjenjuje svakom pojedinom oznakom. Nova opcija [`initial_path`](/configuration/rule-set/#initial_path) pruža početni sadržaj za udaljene skupove pravila.

**31**:

Novi klijent [sing-box za stolna računala](/clients/desktop/) pruža isto korisničko iskustvo kao ostali standardni grafički klijenti za sing-box. Dostupan je za Windows 10 i novije verzije (x64 / x86 / arm64) te za Linux (x64 / arm64 / armv7l). Možete ga preuzeti na stranici [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Dostupno je novo izdanje klijenta [sing-box za Apple](/clients/apple/) za iOS uređaje s jailbreakom. Na stranici [GitHub Releases](https://github.com/SagerNet/sing-box/releases) možete preuzeti paket `.deb` za iOS 15.0 i novije verzije s jailbreakom bez pristupa korijenskom datotečnom sustavu (`SFI-iphoneos-arm64.deb`). Za razliku od izdanja s App Storea i TestFlighta, ovo izdanje može pokrenuti [Tailscale SSH poslužitelj](/configuration/endpoint/tailscale/#ssh_server) na uređaju i podržava [provjeru podudaranja procesa](/configuration/route/rule/#process_name) u pravilima usmjeravanja i DNS pravilima.

**33**:

Paketi za Linux i slike za Docker sada se objavljuju putem četiriju kanala. To su `sing-box` / `latest` (stabilno izdanje), `sing-box-beta` / `latest-beta` (predizdanje stabilne verzije), `sing-box-testing` / `latest-testing` (grana za testiranje) i `sing-box-oldstable` / `latest-oldstable` (prethodna stabilna grana).

**34**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.14.0 potreban je barem Go 1.25.

#### 1.14.0-rc.5

* Ispravci i poboljšanja

#### 1.13.21

* Ispravci i poboljšanja

#### 1.14.0-rc.4

* Ispravci i poboljšanja

#### 1.13.20

* Ispravci i poboljšanja

#### 1.14.0-rc.2

* Klijenti za Appleove platforme premješteni su na novi Appleov račun razvojnog programera **1**
* Ispravci i poboljšanja

**1**:

Profili i postavke ne prenose se u samostalni klijent za macOS. Pogledajte odjeljak [Migracija](/migration/#migracija-podataka-samostalnog-klijenta-za-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Ispravci i poboljšanja

#### 1.13.19

* Ispravci i poboljšanja

#### 1.14.0-beta.16

* Ispravci i poboljšanja

#### 1.14.0-beta.15

* Dodana je naredba `api` **1**
* Dodana je podrška za Taildrop **2**
* Dodana je opcija `listen_port` za krajnju točku Tailscale
* Ispravci i poboljšanja

**1**:

Nova naredba `sing-box api` služi kao klijent za [uslugu API-ja](/configuration/service/api/) u naredbenom retku. Omogućuje iste radnje kao grafički klijenti i nadzorna ploča.

**2**:

Krajnje točke [Tailscale](/configuration/endpoint/tailscale/) sada podržavaju [Taildrop](https://tailscale.com/kb/1106/taildrop), Tailscaleovu značajku dijeljenja datoteka. Primljene datoteke spremaju se u direktorij određen novom opcijom [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (zadano `Taildrop`). Datoteke možete slati i njima upravljati putem grafičkih klijenata, nadzorne ploče ili nove naredbe `sing-box api`.

#### 1.14.0-beta.14

* Ispravci i poboljšanja

#### 1.13.18

* naiveproxy je ažuriran na verziju v150.0.7871.63-1
* Ispravci i poboljšanja

#### 1.14.0-beta.10

* Ispravci i poboljšanja

#### 1.14.0-beta.7

* Za Hysteria2 dodano je oponašanje QUIC otiska preglednika Chrome **1**
* quic-go je ažuriran na verziju v0.61.0
* tailscale je ažuriran na verziju v1.102.1
* gvisor je ažuriran na verziju 20260727.0
* Ispravci i poboljšanja

**1**:

Veze klijenta Hysteria2 sada prema zadanim postavkama oponašaju Chromeovo QUIC rukovanje, što otežava prepoznavanje prometa po otisku rukovanja. Budući da Chrome ne navodi podršku za Ed25519, rukovanje s poslužiteljima koji koriste certifikate Ed25519 neće uspjeti. Pogledajte [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Zahtjevi AnyTLS sada prema zadanim postavkama ne sadrže metapodatke o klijentu **1**
* naiveproxy je ažuriran na verziju v150.0.7871.63-1
* Ispravci i poboljšanja

**1**:

Utvrdili smo da klijent AnyTLS šalje metapodatke koje **poslužitelj otvorenog koda ne koristi**. Primili smo i prijave da ih neki pružatelji usluga koriste za profiliranje i diskriminaciju korisnika. Sada su metapodaci prema zadanim postavkama prazni i možete ih prilagoditi. Pogledajte odjeljak [Metapodaci o klijentu AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Zahtjevi AnyTLS sada prema zadanim postavkama ne sadrže metapodatke o klijentu **1**
* Ispravci i poboljšanja

**1**:

Utvrdili smo da klijent AnyTLS šalje metapodatke koje **poslužitelj otvorenog koda ne koristi**. Primili smo i prijave da ih neki pružatelji usluga koriste za profiliranje i diskriminaciju korisnika. Sada su metapodaci prema zadanim postavkama prazni i možete ih prilagoditi. Pogledajte odjeljak [Metapodaci o klijentu AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Ispravci i poboljšanja

#### 1.13.15

* Ispravci i poboljšanja

#### 1.14.0-beta.2

* Dodana je podrška za [JSON shemu](/configuration/schema/) **1**
* Ispravci i poboljšanja

**1**:

Za konfiguraciju programa sing-box sada je dostupna JSON shema koja omogućuje automatsko dovršavanje i provjeru valjanosti u kompatibilnim uređivačima. Shemu objavljenu uz dokumentaciju možete odabrati novim poljem najviše razine `$schema`, a nova naredba `sing-box schema` generira shemu koja odgovara trenutačnoj izvršnoj datoteci i oznakama s kojima je izgrađena.

Poboljšali smo i rad s uređivačem JSON-a u grafičkim klijentima za macOS, Android, Windows i Linux te dodali podršku za automatsko dovršavanje na temelju sheme.

#### 1.14.0-beta.1

* Ispravljeno je nedefinirano ponašanje pri provjeri podudaranja sa skupom pravila **1**
* Dodana je podrška za paralelnu procjenu DNS odgovora **2**
* Ispravci i poboljšanja

**1**:

Provjera podudaranja sa skupom pravila oduvijek se opisivala kao objedinjena provjera. Pritom se polja pravila iz skupa smatraju dijelom pravila koje se na taj skup poziva. Takav je opis intuitivan samo kada skup sadrži jedno pravilo vrste `default` bez opcije `invert`. Objedinjena provjera sada je ograničena upravo na taj slučaj. Svaki drugi skup na koji se pravilo poziva provjerava se kao `other field`, što znači da je dovoljno da bilo koje pravilo iz skupa samostalno zadovolji uvjete. Budući da je prijašnje ponašanje u ispravljenim slučajevima bilo praktički nedefinirano, neintuitivno i teško razumljivo, ovu promjenu ne smatramo nekompatibilnom s prethodnim verzijama, osim za konfiguracije koje su radile iako njihovi autori nisu razumjeli zašto.

**2**:

Radnja [`evaluate`](/configuration/dns/rule_action/#evaluate) sada može svakom odgovoru dodijeliti oznaku `tag` kako bi se istodobno moglo čuvati više procijenjenih odgovora i birati među njima pomoću označenih pravila [`match_response`](/configuration/dns/rule/#match_response). Novo polje [`race`](/configuration/dns/rule_action/#race) omogućuje paralelno nadmetanje pravila koja ovise o odgovoru. Primjenjuje se prvo pravilo koje zadovolji uvjete, a preostali se upiti otkazuju. Nova opcija `speculative` može pokrenuti upite `evaluate` i `route` dok nadmetanje pravila još traje, što smanjuje kašnjenje, ali može dovesti do suvišnih upita.

#### 1.14.0-alpha.50

* Poboljšana je interoperabilnost OpenVPN-a **1**
* Poboljšana je interoperabilnost OpenConnecta **2**
* Dodana je podrška za Fortinetovu provjeru računala **3**
* Ispravci i poboljšanja

**1**:

OpenVPN klijent i poslužitelj sada rade s više postojećih konfiguracija zahvaljujući načinu rada sa statičkim ključem, dodatnim starijim šiframa i algoritmima za izračun sažetka te provjerama svrhe certifikata, upotrebe ključa, proširene upotrebe ključa i profila certifikata kompatibilnima s OpenVPN-om. Podržavaju i više opcija OpenVPN-a za adresiranje tunela, izračun MSS-a, prozore zaštite od ponavljanja, vremenske brojače i ponovno pregovaranje o TLS-u. Novi [OpenVPN DNS poslužitelj](/configuration/dns/server/openvpn/) može koristiti i nove i stare DNS opcije koje šalju OpenVPN poslužitelji, a poslužitelj sing-box može slati oba oblika.

**2**:

OpenConnect klijent sada podržava postojeće sesije autentifikacije, autentifikaciju tokenima OIDC Bearer, dodatna polja za identitet platforme i mobilnog klijenta AnyConnect, kompresiju za AnyConnect te postavke za MTU, DPD, vrijeme ponovnog povezivanja, održavanje TCP veze, povjerenje u TLS i vezivanje uz certifikat. Novi [OpenConnect DNS poslužitelj](/configuration/dns/server/openconnect/) može koristiti poslane postavke razrješivača za podijeljeni DNS, a ako je ta mogućnost uključena, i poslane postavke općih razrješivača.

**3**:

Krajnja točka [OpenConnect klijent](/configuration/endpoint/openconnect/) sada može slati rezultate Fortinetove provjere računala pomoću nove opcije [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Dodana je podrška za jedinstvenu prijavu (SSO) za AnyConnect **1**
* Dodana je podrška za Linux u [klijentu za stolna računala](/clients/desktop/) **2**
* Ispravci i poboljšanja

**1**:

Krajnja točka [OpenConnect klijent](/configuration/endpoint/openconnect/) sada podržava jedinstvenu prijavu (SSO) na poslužitelje Cisco AnyConnect putem grafičkih klijenata za sing-box.

**2**:

Klijent [sing-box za stolna računala](/clients/desktop/) sada je dostupan za Linux (x64 / arm64 / armv7l) na stranici [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Dodana je podrška za OpenVPN klijent i poslužitelj **1**
* Dodana je podrška za OpenConnect klijent **2**
* Ispravci i poboljšanja

**1**:

Nove krajnje točke [OpenVPN klijent](/configuration/endpoint/openvpn-client/) i [OpenVPN poslužitelj](/configuration/endpoint/openvpn-server/) kompatibilne su sa standardnim OpenVPN klijentima i poslužiteljima. Interaktivna autentifikacija klijenata dostupna je putem grafičkih klijenata za sing-box i [nadzorne ploče](https://github.com/SagerNet/sing-box-dashboard).

**2**:

Nova krajnja točka [OpenConnect klijent](/configuration/endpoint/openconnect/) podržava VPN poslužitelje Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure i Juniper Network Connect. Interaktivna autentifikacija dostupna je putem grafičkih klijenata za sing-box i [nadzorne ploče](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Skupovi pravila sada podržavaju više oznaka **1**
* Dodane su nove opcije za UDP NAT **2**
* Ispravci i poboljšanja

**1**:

Polje [`tag`](/configuration/rule-set/#tag) skupa pravila sada prihvaća popis oznaka kako biste odjednom mogli definirati više skupova pravila s istim ostalim opcijama. Pritom se rezervirano mjesto `{tag}` u polju `path` ili `url` zamjenjuje svakom pojedinom oznakom.

**2**:

Nova polja za [UDP NAT](/configuration/shared/udp-nat/), [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) i [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max), određuju ponašanje NAT-a pri preslikavanju i filtriranju te najveći broj UDP NAT sesija za dolazne TUN i TProxy veze i krajnju točku WireGuard.

#### 1.14.0-alpha.45

* Poboljšan je klijent za Windows **1**
* Ispravci i poboljšanja

**1**:

[Klijent za Windows](/clients/desktop/) sada uključuje alat za ažuriranje i podržava dijeljenje profila programa sing-box i JSON datoteka putem ugrađene značajke dijeljenja u Windowsu. Ispravljen je i terminal za Tailscale SSH. [Tailscale SSH poslužitelj](/configuration/endpoint/tailscale/#ssh_server) sada u grafičkom klijentu može otvarati sesije za bilo kojeg lokalnog korisnika. U klijentu za naredbeni redak i dalje je ograničen na korisnika pod kojim radi sing-box. Osim toga, konfiguracije koje koriste ovlasti nevezane uz mrežu sada se prema zadanim postavkama odbijaju. Možete ih dopustiti uključivanjem nesigurnog načina rada.

#### 1.14.0-alpha.44

* Predstavljamo naš [novi klijent za Windows](/clients/desktop/) **1**
* Ispravci i poboljšanja

**1**:

Novi [klijent za Windows](/clients/desktop/) pruža isto korisničko iskustvo kao ostali standardni grafički klijenti za sing-box. Dostupan je za Windows 10 i novije verzije (x64 / x86 / arm64), a instalacijski program možete preuzeti na stranici [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Dodana je podrška za mrežne prostore imena **1**
* Ispravci i poboljšanja

**1**:

Nova opcija [`network_namespaces`](/configuration/network-namespace/) definira mrežne prostore imena na Linuxu za dolazne i odlazne veze. Na njih se pozivate oznakom u novom polju [`netns`](/configuration/inbound/tun/#netns) za tun te u postojećim poljima `netns` za [osluškivanje](/configuration/shared/listen/#netns) i [uspostavu veze](/configuration/shared/dial/#netns).

Vrsta [`unshare`](/configuration/network-namespace/unshare/) stvara prostor imena pri pokretanju bez potrebe za ovlastima korisnika root. Čak i bez tih ovlasti sing-box može stvoriti TUN sučelje (uključujući `auto_route` i `auto_redirect`) unutar prostora imena u koji možete ući naredbom `nsenter`.

#### 1.14.0-alpha.42

* Ispravci i poboljšanja

#### 1.14.0-alpha.41

* Dodana je podrška za bridge na Windowsu **1**
* Izlazu bridge dodana je podrška za `preferred_by` **2**
* Dodano je ograničenje verzije IP-a za Hysteria2 Realm **3**
* Dodano je preslikavanje portova za Hysteria2 Realm **4**
* Ispravci i poboljšanja

**1**:

Izlaz [`bridge`](/configuration/outbound/bridge/) sada je podržan na Windowsu putem WinDiverta i zahtijeva administratorske ovlasti.

**2**:

Izlaz [`bridge`](/configuration/outbound/bridge/) sada radi sa stavkom pravila usmjeravanja [`preferred_by`](/configuration/route/rule/#preferred_by). Preporučujemo da u pravilu `route` kao uvjet koristite `preferred_by` jer se podudaranje provjerava samo pri [prethodnoj provjeri](/configuration/shared/pre-match/) i isključuje lokalne adrese koje nije moguće usmjeriti.

**3**:

Novo polje [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) za dolazne i odlazne veze ograničava veze s uslugom Realm (STUN, probijanje NAT-a i rezultirajući QUIC put) na jednu verziju IP-a.

**4**:

Novo polje [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) za dolazne i odlazne veze održava preslikavanje UDP porta na lokalnom pristupniku putem UPnP-a ili NAT-PMP-a, čime se poboljšava pouzdanost probijanja NAT-a iza pristupnika koji to podržavaju.

#### 1.14.0-alpha.40

* Dodan je izlaz bridge **1**
* Ispravci i poboljšanja

**1**:

Novi izlaz `bridge` odgovara izlazu `direct` na sloju L3. Promet na tom sloju (TCP, UDP i ICMP) s TUN sučelja ili drugih krajnjih točaka sloja L3 prosljeđuje izravno kroz mrežno sučelje, bez pretvorbe sa sloja L3 na sloj L4. Zahtijeva povišene ovlasti i podržan je na Linuxu, macOS-u, Androidu s pristupom korisniku root i iOS-u s jailbreakom.

Pogledajte odjeljak [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Dodana je podrška za prosljeđivanje na sloju L3 **1**
* Ispravci i poboljšanja

**1**:

Nakon uvođenja podrške za ICMP proxy u verziji sing-box 1.13.0 sada se i TCP i UDP promet s ulaza na trećem sloju (TUN, WireGuard i Tailscale) može izravno proslijediti krajnjim točkama WireGuard i Tailscale na istom sloju (L3), bez pretvorbe s trećeg na četvrti sloj (L4).

Pogledajte odjeljak [Prethodna provjera podudaranja](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Dodana je podrška za protokol Snell **1**
* Ispravci i poboljšanja

**1**:

Tim koji razvija Surge smatra da protokol [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) može ostati prikriven dok je izvorni kôd zatvoren, a upotreba ograničena. U 2026. to više nije moguće. Snell i dalje ima prednosti koje drugi protokoli s naizgled nasumičnim prometom nemaju, poput podrške za multipleksiranje uz očuvanje pune semantike TCP-a i raznolikih obilježja prometa. Stoga smo ga [implementirali u jeziku Go](https://github.com/SagerNet/sing-snell) kako ne bismo iznova izmišljali kotač. Podržane su sve značajke osim QUIC proxyja iz verzije 5. Ponašanje je što sličnije službenoj implementaciji, a performanse su barem jednako dobre.

Pogledajte odjeljke [Dolazne veze Snell](/configuration/inbound/snell/) i [Odlazne veze Snell](/configuration/outbound/snell/).

#### 1.13.14

* Ispravci i poboljšanja

#### 1.14.0-alpha.33

* Dodano je izdanje za iOS uređaje s jailbreakom **1**
* Ispravci i poboljšanja

**1**:

Dostupno je novo izdanje klijenta [sing-box za Apple](/clients/apple/) za iOS uređaje s jailbreakom. Na stranici [GitHub Releases](https://github.com/SagerNet/sing-box/releases) možete preuzeti paket `.deb` za iOS 15.0 i novije verzije s jailbreakom bez pristupa korijenskom datotečnom sustavu (`SFI-iphoneos-arm64.deb`). Za razliku od izdanja s App Storea i TestFlighta, ovo izdanje može pokrenuti [Tailscale SSH poslužitelj](/configuration/endpoint/tailscale/#ssh_server) na uređaju i podržava [provjeru podudaranja procesa](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` i ostalo) u pravilima usmjeravanja i DNS pravilima.

#### 1.14.0-alpha.32

* Dodana je podrška za nadzornu ploču u usluzi API-ja **1**
* Dodana je usluga USB/IP **2**
* Ispravci i poboljšanja

**1**:

[Usluga sing-box API](/configuration/service/api/) sada može preuzimati, ažurirati i posluživati [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) izravno na priključku na kojem osluškuje. To se podešava novom opcijom [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Nove usluge [USB/IP poslužitelj](/configuration/service/usbip-server/) i [USB/IP klijent](/configuration/service/usbip-client/) izvoze i uvoze USB uređaje putem protokola [USB/IP](https://usbip.sourceforge.net/). Temelje se na projektu [sing-usbip](https://github.com/SagerNet/sing-usbip) koji omogućuje priključivanje uređaja tijekom rada uz očuvanu kompatibilnost sa standardnim USB/IP-om. Lokalni uređaji odabrani u konfiguraciji (`provider: default`) izvoze se putem naredbenog retka na Linuxu, Windowsu i macOS-u uz povišene ovlasti (macOS dodatno zahtijeva izdanje s CGO-om i isključenu zaštitu integriteta sustava). Uz `provider: dynamic` uređaje tijekom rada putem usluge API-ja pružaju grafički klijenti na macOS-u i Androidu ili [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.31

* Ispravci i poboljšanja

#### 1.14.0-alpha.30

* Predstavljamo uslugu sing-box API **1**
* Predstavljamo daljinsko upravljanje na Appleovim platformama i Androidu **2**
* Predstavljamo sing-box Dashboard **3**
* Ispravci i poboljšanja

**1**:

Nova [usluga sing-box API](/configuration/service/api/) gRPC je poslužitelj za nadzor i upravljanje pokrenutom instancom programa sing-box. Nudi isto sučelje kojim se grafički klijenti koriste lokalno za pregled stanja usluge, zapisnika i grupa odlaznih veza (odabir i testiranje URL-ova), odabir načina rada Clash, praćenje veza te alate poput testova kvalitete mreže, STUN testova i operacija Tailscalea.

**2**:

Grafički klijenti za Appleove platforme i Android sada mogu upravljati udaljenim instancama programa sing-box na kojima je pokrenuta usluga API-ja. Udaljenim poslužiteljima (URL i tajni ključ) upravljate u postavkama. Potom se na nadzornoj ploči i stranicama zapisnika, veza, grupa i alata možete prebacivati između lokalne usluge i udaljenih instanci.

**3**:

Novi web-klijent [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) za uslugu API-ja pruža gotovo isti doživljaj kao grafički klijenti. Javna instanca dostupna je na adresi <http://sing-box-dashboard.sagernet.org> (kraća adresa je dash.sing-box.app).

#### 1.14.0-alpha.29

* Ispravci i poboljšanja

#### 1.13.13

* Ispravci i poboljšanja

#### 1.14.0-alpha.27

* Dodan je Tailscale SSH poslužitelj **1**
* Ispravci i poboljšanja

**1**:

Krajnjim točkama [Tailscale](/configuration/endpoint/tailscale/#ssh_server) dodano je polje [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) koje pokreće Tailscale SSH poslužitelj na portu 22 u mreži tailnet. Pristupom upravlja SSH popis za kontrolu pristupa (ACL) u administratorskoj konzoli Tailscalea koji svaku vezu pridružuje lokalnom korisniku (ponašanje ovisi o platformi, a iOS i tvOS još nisu podržani). Vrijednost može biti `true` (isto što i `{ "enabled": true }`) ili objekt koji dodatno postavlja [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) i [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Za Hysteria2 dodano je prikrivanje prometa metodom gecko **1**
* Ispravci i poboljšanja

**1**:

Uz postojeću vrstu `salamander` dodana je nova vrsta prikrivanja QUIC prometa `gecko` za [dolazne](/configuration/inbound/hysteria2/#obfstype) i [odlazne](/configuration/outbound/hysteria2/#obfstype) veze Hysteria2. Gecko podržava prilagodljiva polja [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (zadano 512) i [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (zadano 1200).

#### 1.14.0-alpha.25

* Polja za uspostavu veze krajnje točke Tailscale više se ne smatraju zastarjelima, a `control_http_client` je uklonjen **1**
* Ispravci i poboljšanja

**1**:

Uklonjeno je polje `control_http_client` krajnjih točaka [Tailscale](/configuration/endpoint/tailscale/) uvedeno u verziji `1.14.0-alpha.13`, a [polja za uspostavu veze](/configuration/endpoint/tailscale/#polja-za-povezivanje-dial-fields) više se ne smatraju zastarjelima.

#### 1.13.12

* naiveproxy je ažuriran na verziju v148.0.7778.96-1
* Ispravci i poboljšanja

#### 1.14.0-alpha.22

* Dodana je usluga Hysteria Realm i podrška za prolazak kroz NAT u protokolu Hysteria2 **1**
* Ispravci i poboljšanja

**1**:

Nova [usluga Hysteria Realm](/configuration/service/hysteria-realm/) povezuje sudionike pri prolasku kroz NAT u protokolu Hysteria2. Poslužitelji Hysteria2 iza NAT-a registriraju se u usluzi Realm putem novog polja [`realm`](/configuration/inbound/hysteria2/#realm) za dolazne veze, a klijenti se s njima povezuju preko te usluge putem novog polja [`realm`](/configuration/outbound/hysteria2/#realm) za odlazne veze.

#### 1.14.0-alpha.21

* Omogućena je prilagodba DNS načina rada TUN-a, a DNS promet sučelja sada se prema zadanim postavkama preusmjerava **1**
* Dodan je mDNS poslužitelj **2**
* Dodana je stavka DNS pravila `preferred_by` **3**
* Lokalni DNS poslužitelj sada može razrješavati imena računala na temelju podataka o susjedima **4**
* NaiveProxy je ažuriran na verziju 148.0.7778.96-1
* Dodane su nove metode lažiranja TLS prometa i podrška za radnje pravila usmjeravanja **5**
* Ispravci i poboljšanja

**1**:

Za dolazne TUN veze dodani su [`dns_mode`](/configuration/inbound/tun/#dns_mode) i [`dns_address`](/configuration/inbound/tun/#dns_address). Zadani način rada `hijack` sada postavlja DNS sučelja putem mehanizama platforme (`systemd-resolved` na Linuxu, zaseban DNS za svako sučelje na Windowsu i Appleovim platformama) i postavlja preusmjeravanje DNS prometa na razini platforme (pravilo `iproute2` na Linuxu, nftables DNAT kad je uključen `auto_redirect`, filtri WFP-a na Windowsu kad je uključen `strict_route`).

**2**:

Novi [mDNS poslužitelj](/configuration/dns/server/mdns/) šalje upite višesmjernim prijenosom na lokalnoj mreži. Zadani [lokalni DNS poslužitelj](/configuration/dns/server/local/) razrješava i `*.local.` te obrnute zone lokalnih adresa veze za IPv4 i IPv6.

**3**:

Nova stavka DNS pravila [`preferred_by`](/configuration/dns/rule/#preferred_by) provjerava smatra li neki od navedenih DNS poslužitelja domenu jednim od svojih preferiranih imena. Podržane su vrste poslužitelja `hosts`, `local`, `mdns`, `tailscale` i `resolved`. Stranice s primjerima za [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) i [Resolved](/configuration/dns/server/resolved/) ažurirane su kako bi koristile tu stavku pravila umjesto prijašnje kombinacije `evaluate` + `ip_accept_any` + `respond`.

**4**:

Lokalnom DNS poslužitelju dodana je opcija [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain). Za navedene sufikse (svaki počinje znakom `.`, primjerice `[".", ".lan"]`) na A/AAAA upite za imena računala s jednom oznakom ispred sufiksa odgovara [razrješivač susjeda](/configuration/shared/neighbor/) umjesto nadređenog poslužitelja.

**5**:

Dodane su [metode lažiranja](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` i `wrong-timestamp` te polja [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) i [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) za radnje pravila usmjeravanja. Ona omogućuju lažiranje TLS prometa po pojedinom pravilu bez TLS postavki za odlazne veze.

#### 1.14.0-alpha.20

* Ispravci i poboljšanja

#### 1.14.0-alpha.19

* Komentari se čuvaju pri oblikovanju
* Za odlazne SSH veze dodane su opcije za odabir šifre, MAC-a i algoritma za razmjenu ključeva **1**
* Dodane su opcije za vremensko ograničenje DNS upita **2**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Dodana je opcija [`dns.timeout`](/configuration/dns/#timeout) čiju vrijednost možete promijeniti za pojedinačne upite putem [radnje DNS pravila](/configuration/dns/rule_action/#timeout) i [radnje pravila usmjeravanja `resolve`](/configuration/route/rule_action/#timeout). Dodano je i polje `timeout` u [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Dodan je modul za TLS sustava Windows **1**
* Ispravci i poboljšanja

**1**:

Nova vrijednost `windows` opcije [`engine`](/configuration/shared/tls/#engine) za odlazne TLS veze usmjerava TLS rukovanje kroz Schannel putem SSPI-ja. Dostupno je samo na Windowsu međuverzije 17763 ili novije (Windows 10 verzije 1809, Windows Server 2019 ili noviji). TLS 1.3 moguće je dogovoriti samo na sustavima Windows 11 i Windows Server 2022 ili novijima.

#### 1.13.11

* Ispravljena je pogreška pri traženju procesa uvedena u verziji 1.13.9
* Ispravci i poboljšanja

#### 1.14.0-alpha.16

* Dodana je podrška za ACME profile za certifikate za IP adrese **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Pružatelj certifikata ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Ispravljena je pogreška pri traženju procesa uvedena u verziji 1.13.9

#### 1.14.0-alpha.15

* Dodana je podrška za domene pretraživanja u Tailscale DNS-u **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Tailscale DNS poslužitelj](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Ispravci i poboljšanja

#### 1.14.0-alpha.13

* Objedinjeni su HTTP klijenti **1**
* Dodani su Appleovi moduli za HTTP i TLS **2**
* Ujednačeni su parametri za HTTP/2 i QUIC **3**
* Dodano je lažiranje TLS prometa **4**
* Ispravci i poboljšanja

**1**:

Nova opcija najviše razine [`http_clients`](/configuration/shared/http-client/) definira HTTP klijente za višekratnu upotrebu (modul, verzija, modul za uspostavu veze, TLS te parametri za HTTP/2 i QUIC). Komponente koje šalju odlazne HTTP zahtjeve, odnosno udaljeni skupovi pravila, pružatelji certifikata ACME i Cloudflare Origin CA, DERP-ov `verify_client_url` i Tailscaleov `control_http_client`, sada prihvaćaju izravno navedeni objekt HTTP klijenta ili oznaku stavke iz `http_clients`. Time se zamjenjuju polja za uspostavu veze i TLS koja su se prije navodila zasebno u svakoj komponenti.

Opcija [`route.default_http_client`](/configuration/route/#default_http_client) odabire zadani HTTP klijent za udaljene skupove pravila. Ako je prazna, koristi se prva stavka iz `http_clients`. Prijašnji zamjenski postupak (upotreba zadanog izlaza kada je `http_clients` posve prazan) zastario je i uklonit će se u verziji sing-box 1.16.0 zajedno sa starom opcijom `download_detour` za udaljene skupove pravila i starim poljima za uspostavu veze na krajnjim točkama Tailscale.

**2**:

Na Appleovim platformama novi modul `apple` možete koristiti na dva neovisna mjesta

* [Opcija `engine` HTTP klijenta](/configuration/shared/http-client/#engine) usmjerava HTTP zahtjeve kroz `NSURLSession`.
* Opcija [`engine`](/configuration/shared/tls/#engine) za odlazne TLS veze usmjerava TLS rukovanje kroz `Network.framework` za izravne klijentske TLS veze putem TCP-a.

Ograničenja platforme za oba modula navedena su u dokumentaciji odgovarajućih polja.

**3**:

Odlazne veze koje se temelje na QUIC-u ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) i HTTP klijenti koji koriste HTTP/2 ili HTTP/3 sada dijele parametre za [HTTP/2](/configuration/shared/http2/) i [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`).

Time zastarijevaju polja `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` i `disable_mtu_discovery` za podešavanje protokola Hysteria v1. Uklonit će se u verziji sing-box 1.16.0.

**4**:

Dodana su polja [`spoof`](/configuration/shared/tls/#spoof) i [`spoof_method`](/configuration/shared/tls/#spoof_method) za odlazne TLS veze. Kad je ta mogućnost uključena, prije stvarnog rukovanja šalje se lažni ClientHello s dopuštenom vrijednošću SNI-ja kako bi se zavarali posredni mrežni uređaji koji filtriraju promet prema SNI-ju. Na Linuxu i macOS-u potrebne su ovlasti `CAP_NET_RAW` i `CAP_NET_ADMIN` ili ovlasti korisnika root, a na Windowsu administratorske ovlasti (ARM64 nije podržan). Imena poslužitelja u obliku IP adrese nisu dopuštena.

#### 1.14.0-alpha.12

* Ispravljen je DNS poslužitelj fake-ip tako da vraća SUCCESS kada vrsta adrese nije konfigurirana
* Ispravci i poboljšanja

#### 1.13.8

* naiveproxy je ažuriran na verziju v147.0.7727.49-1
* Ispravljen je DNS poslužitelj fake-ip tako da vraća SUCCESS kada vrsta adrese nije konfigurirana
* Ispravci i poboljšanja

#### 1.14.0-alpha.11

* Dodana je optimistična DNS predmemorija **1**
* NaiveProxy je ažuriran na verziju 147.0.7727.49
* Ispravci i poboljšanja

**1**:

Optimistična DNS predmemorija odmah vraća odgovor iz predmemorije kojemu je istekao rok valjanosti i osvježava ga u pozadini. Tako se smanjuju najdulja kašnjenja kod ponovljenih upita. Uključuje se opcijom [`optimistic`](/configuration/dns/#optimistic) u DNS postavkama, a nova opcija datoteke predmemorije [`store_dns`](/configuration/experimental/cache-file/#store_dns) omogućuje očuvanje podataka nakon ponovnog pokretanja. Radnje DNS pravila i radnja pravila usmjeravanja `resolve` imaju i polje [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) za pojedinačne upite.

Time zastarijevaju DNS opcija `independent_cache` i opcija datoteke predmemorije `store_rdrc` (zamjenjuje je `store_dns`). Obje će se ukloniti u verziji sing-box 1.16.0. Pogledajte odjeljak [Migracija](/migration/#migracija-neovisne-dns-predmemorije-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Dodani su radnja DNS pravila `evaluate` i polja za podudaranje odgovora **1**
* `ip_version` i `query_type` sada se primjenjuju i na interne DNS upite **2**
* Dodana je stavka `package_name_regex` za pravila usmjeravanja, DNS pravila i pravila bez zaglavlja **3**
* Dodane su dolazne veze cloudflared **4**
* Ispravci i poboljšanja

**1**:

Polja za podudaranje odgovora ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) i [`response_extra`](/configuration/dns/rule/#response_extra)) služe za provjeru procijenjenog DNS odgovora. Omogućuje ih novo polje [`match_response`](/configuration/dns/rule/#match_response), a popunjava ih prethodna radnja DNS pravila [`evaluate`](/configuration/dns/rule_action/#evaluate). Radnja [`respond`](/configuration/dns/rule_action/#respond) može i izravno vratiti procijenjeni odgovor.

Time zastarijevaju stara polja za filtriranje adresa u DNS pravilima (`ip_cidr` i `ip_is_private` bez `match_response`), stara opcija `strategy` za radnje DNS pravila i stara stavka DNS pravila `rule_set_ip_cidr_accept_empty`. Sve će se te stavke ukloniti u verziji sing-box 1.16.0. Pogledajte odjeljak [Migracija](/migration/#migracija-polja-filtra-adresa-na-podudaranje-odgovora-migrate-address-filter-fields-to-response-matching).

**2**:

Polja `ip_version` i `query_type` u DNS pravilima te `query_type` u povezanim skupovima pravila sada se primjenjuju pri svakoj provjeri DNS pravila. To uključuje provjere pri internom razrješavanju domena bez određenog DNS poslužitelja (primjerice pri radnji pravila usmjeravanja `resolve` bez postavljenog polja `server`). Kombiniranje tih polja s bilo kojim od starih DNS polja označenih kao zastarjela u točki **1** unutar iste DNS konfiguracije više nije podržano. Takva se konfiguracija odbija pri pokretanju. Pogledajte odjeljak [Migracija](/migration/#promjene-ponašanja-polja-ip_version-i-query_type-u-dns-pravilima-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Pogledajte odjeljke [Pravilo usmjeravanja](/configuration/route/rule/#package_name_regex), [DNS pravilo](/configuration/dns/rule/#package_name_regex) i [Pravilo bez zaglavlja](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Pogledajte odjeljak [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Ispravci i poboljšanja

#### 1.13.6

* Ispravci i poboljšanja

#### 1.14.0-alpha.8

* Za Hysteria2 dodani su profil BBR-a i nasumični intervali promjene porta **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljke [Dolazne veze Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) i [Odlazne veze Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Ispravci i poboljšanja

#### 1.14.0-alpha.7

* Ispravci i poboljšanja

#### 1.13.4

* Ispravci i poboljšanja

#### 1.14.0-alpha.4

* Podrška za ACME preoblikovana je u sustav pružatelja certifikata **1**
* Dodan je pružatelj certifikata Cloudflare Origin CA **2**
* Dodan je pružatelj certifikata Tailscale **3**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljke [Pružatelj certifikata](/configuration/shared/certificate-provider/) i [Migracija](/migration/#migracija-umetnutog-acme-a-na-pružatelja-certifikata-migrate-inline-acme-to-certificate-provider).

**2**:

Pogledajte odjeljak [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Pogledajte odjeljak [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Izdanju su dodani APK paketi za OpenWrt i Alpine **1**
* Podrška je proširena na macOS 10.13 High Sierra **2**
* Usluzi OCM dodana je podrška za WebSocket za Responses API **3**
* Ispravci i poboljšanja

**1**:

APK datoteke za Alpine u nazivu sadrže `linux` kako bi se razlikovale od APK datoteka za OpenWrt koje imaju prefiks `openwrt`

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Izvršne datoteke za starije verzije macOS-a (sa sufiksom `-legacy-macos-10.13`) sada podržavaju macOS 10.13 High Sierra. Izgrađene su alatom Go 1.25 sa zakrpama iz repozitorija [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Pogledajte odjeljak [OCM](/configuration/service/ocm).

#### 1.12.24

* Ispravci i poboljšanja

#### 1.14.0-alpha.2

* Izdanju su dodani APK paketi za OpenWrt i Alpine **1**
* Podrška je proširena na macOS 10.13 High Sierra **2**
* Usluzi OCM dodana je podrška za WebSocket za Responses API **3**
* Ispravci i poboljšanja

**1**:

APK datoteke za Alpine u nazivu sadrže `linux` kako bi se razlikovale od APK datoteka za OpenWrt koje imaju prefiks `openwrt`

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Izvršne datoteke za starije verzije macOS-a (sa sufiksom `-legacy-macos-10.13`) sada podržavaju macOS 10.13 High Sierra. Izgrađene su alatom Go 1.25 sa zakrpama iz repozitorija [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Pogledajte odjeljak [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Dodane su stavke pravila `source_mac_address` i `source_hostname` **1**
* Dodane su opcije TUN-a `include_mac_address` i `exclude_mac_address` **2**
* NaiveProxy je ažuriran na verziju 145.0.7632.159 **3**
* Ispravci i poboljšanja

**1**:

Nove stavke pravila omogućuju prepoznavanje uređaja u lokalnoj mreži po MAC adresi i imenu računala putem razrješavanja susjeda. Podržane su na Linuxu i macOS-u te u grafičkim klijentima za Android i macOS.

Pogledajte odjeljke [Pravilo usmjeravanja](/configuration/route/rule/#source_mac_address), [DNS pravilo](/configuration/dns/rule/#source_mac_address) i [Razrješavanje susjeda](/configuration/shared/neighbor/).

**2**:

Usmjeravanje putem TUN-a možete ograničiti na određene uređaje ili ih iz njega izuzeti prema MAC adresi. Podržano je samo na Linuxu uz uključene opcije `auto_route` i `auto_redirect`.

Pogledajte odjeljak [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

Ovo ažuriranje izvornog koda Chromiuma održava Project S. Nije riječ o službenom ažuriranju projekta NaiveProxy.

#### 1.13.2

* Ispravci i poboljšanja

#### 1.13.1

* Ispravci i poboljšanja

#### 1.12.14

* Ispravci su preneseni u stariju verziju

#### 1.13.0

Važne promjene od verzije 1.12

* Dodan je izlaz NaiveProxy **1**
* Dodana je podrška za prethodnu provjeru podudaranja za `auto_redirect` **2**
* Poboljšan je `auto_redirect` **3**
* Dodana je opcija za certifikate iz spremišta Chrome Root Store **4**
* Dodane su nove opcije za pružatelje ACME provjere DNS-01 **5**
* Dodana je podrška za praćenje stanja Wi-Fi veze na Linuxu i Windowsu **6**
* TLS opcijama dodani su odabir preferiranih krivulja, vezivanje uz SHA-256 sažetak javnog ključa, mTLS i `query_server_name` za ECH **7**
* Dodana je podrška za kTLS **8**
* Dodana je podrška za posredovanje u prometu ICMP Echo (ping) **9**
* Dodane su stavke pravila `interface_address`, `network_interface_address` i `default_interface_address` **10**
* Dodana je stavka pravila usmjeravanja `preferred_by` **11**
* Poboljšan je DNS poslužitelj `local` **12**
* Poljima za osluškivanje i uspostavu veze dodane su opcije `disable_tcp_keep_alive`, `tcp_keep_alive` i `tcp_keep_alive_interval` **13**
* Poljima za uspostavu veze dodana je opcija `bind_address_no_port` **14**
* Krajnjoj točki Tailscale dodane su opcije za sučelje sustava, relejni poslužitelj i oglašavanje oznaka **15**
* Dodana je usluga Claude Code Multiplexer **16**
* Dodana je usluga OpenAI Codex Multiplexer **17**
* Prerađeno je grafičko sučelje na Appleovim platformama i Androidu
* Na Appleovim platformama i Androidu dodana je podrška za dijeljenje konfiguracija putem [QRS-a](https://github.com/qifi-dev/qrs)
* Na Androidu je dodana podrška za sprječavanje otkrivanja VPN-a putem Xposeda
* Ukinuta je podrška za go1.23 **18**
* Ukinuta je podrška za Android 5.0 **19**
* uTLS je ažuriran na verziju v1.8.2 **20**
* quic-go je ažuriran na verziju v0.59.0
* gVisor je ažuriran na verziju v20250811
* Tailscale je ažuriran na verziju v1.92.4

**1**:

Izlaz NaiveProxy sada podržava QUIC, ECH, UDP preko TCP-a i prilagodljivu kontrolu zagušenja za QUIC.

Dostupno samo na Appleovim platformama, Androidu, Windowsu i nekim arhitekturama Linuxa. Svako izdanje za Windows sadrži `libcronet.dll`. Provjerite nalazi li se ta datoteka u istom direktoriju kao `sing-box.exe` ili u direktoriju navedenom u `PATH`.

Pogledajte odjeljak [Izlaz NaiveProxy](/configuration/outbound/naive/).

**2**:

Opcija `auto_redirect` sada omogućuje da veze zaobiđu sing-box na temelju pravila usmjeravanja.

Za tu je značajku uvedena nova radnja pravila `bypass`. Ako se pri prethodnoj provjeri utvrdi podudaranje, veza će se uspostaviti izravno i zaobići sing-box.

Ova značajka zahtijeva Linux s uključenom opcijom `auto_redirect`.

Pogledajte odjeljke [Prethodna provjera podudaranja](/configuration/shared/pre-match/) i [Radnja pravila](/configuration/route/rule_action/#bypass).

**3**:

Radi rješavanja problema s kompatibilnošću `auto_redirect` sada prema zadanim postavkama odbija MPTCP veze. Novom opcijom `exclude_mptcp` možete odrediti da te veze zaobiđu sing-box.

Dodano je pričuvno pravilo iproute2 koje se provjerava nakon zadanih pravila sustava (32766: main, 32767: default). Ako u sistemskim tablicama nema odgovarajuće rute, promet se usmjerava prema tablici programa sing-box. Indeks pravila možete prilagoditi opcijom `auto_redirect_iproute2_fallback_rule_index` (zadano 32768).

Pogledajte odjeljak [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Uz postojeće spremište certifikata `mozilla` dodano je i spremište `chrome`. Oba spremišta isključuju certifikate certifikacijskih tijela sa sjedištem u Kini.

Pogledajte odjeljak [Certifikat](/configuration/certificate/#store).

**5**:

Pogledajte odjeljak [Provjera DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box sada može pratiti stanje Wi-Fi veze na Linuxu i Windowsu kako bi se mogla koristiti pravila usmjeravanja koja se temelje na poljima `wifi_ssid` i `wifi_bssid`.

Pogledajte odjeljak [Stanje Wi-Fi veze](/configuration/shared/wifi-state/).

**7**:

Pogledajte odjeljak [TLS](/configuration/shared/tls/).

**8**:

Za dolazne TLS veze dodane su opcije `kernel_tx` i `kernel_rx`. Na Linuxu 5.1 i novijim verzijama uz TLS 1.3 omogućuju prebacivanje obrade TLS-a na jezgru putem `splice(2)`.

Pogledajte odjeljak [TLS](/configuration/shared/tls/).

**9**:

sing-box sada može posredovati u prijenosu zahtjeva ICMP Echo (ping). Za pravila usmjeravanja dostupna je nova vrsta mreže `icmp`. Podržan je prijenos s ulaza TUN, WireGuard i Tailscale na izlaze Direct, WireGuard i Tailscale. I radnja `reject` može odgovoriti na zahtjeve ICMP Echo.

**10**:

Nove stavke za provjeru podudaranja prema IP adresama sučelja dostupne su u pravilima usmjeravanja, DNS pravilima i skupovima pravila.

**11**:

Provjerava podudaranje s preferiranim rutama izlaza. Za Tailscale to su domene MagicDNS-a i dopuštene IP adrese ravnopravnih čvorova, a za WireGuard dopuštene IP adrese ravnopravnih čvorova.

**12**:

DNS poslužitelj `local` sada koristi ugrađeno razrješavanje imena na platformi, odnosno `getaddrinfo`/libresolv na Appleovim platformama i D-Bus sučelje usluge systemd-resolved na Linuxu. To možete isključiti novom opcijom `prefer_go`.

Pogledajte odjeljak [Lokalni DNS](/configuration/dns/server/local/).

**13**:

Zadano početno razdoblje čekanja za održavanje TCP veze skraćeno je s 10 na 5 minuta.

Pogledajte odjeljak [Polja za uspostavu veze](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Dodana je podrška za opciju Linux mrežnih utičnica `IP_BIND_ADDRESS_NO_PORT` pri izričitom vezivanju uz izvornu adresu.

Tako se isti izvorni port može koristiti za više veza, što poboljšava skalabilnost proxyja pri velikom broju istodobnih veza.

Pogledajte odjeljak [Polja za uspostavu veze](/configuration/shared/dial/#bind_address_no_port).

**15**:

Krajnja točka Tailscale sada može stvoriti TUN sučelje sustava za izravnu obradu prometa. Dodane su opcije `relay_server_port` i `relay_server_static_endpoints` za dolazne veze s relejnim poslužiteljem te opcija `advertise_tags` za oglašavanje ACL oznaka.

Pogledajte odjeljak [Krajnja točka Tailscale](/configuration/endpoint/tailscale/).

**16**:

Usluga CCM (Claude Code Multiplexer) omogućuje udaljeni pristup lokalnoj pretplati na Claude Code pomoću prilagođenih tokena. Udaljenim klijentima stoga nije potrebna autentifikacija putem OAutha.

Pogledajte odjeljak [CCM](/configuration/service/ccm).

**17**:

Pogledajte odjeljak [OCM](/configuration/service/ocm).

**18**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.13.0 potreban je barem Go 1.24.

**19**:

Zbog poteškoća s održavanjem sing-box 1.13.0 bit će posljednja verzija koja podržava Android 5.0 i to samo u zasebnom izdanju za starije sustave (sa sufiksom `-legacy-android-5`).

Za samostalne izvršne datoteke sada je potreban barem Android 6.0 jer Termux zahtijeva Android 7.0 ili noviji.

**20**:

Ovo ažuriranje ispravlja nedostatak proširenja za popunjavanje u otiscima Chromea 120 i novijih verzija.

U dokumentaciju je dodano i upozorenje o slabostima uTLS-a pri prepoznavanju po otisku. Zbog temeljnih arhitektonskih ograničenja uTLS se ne preporučuje za zaobilaženje cenzure. Za zaštitu od prepoznavanja po TLS otisku koristite NaiveProxy.

#### 1.12.23

* Ispravci i poboljšanja

#### 1.13.0-rc.5

* Izlazu NaiveProxy dodana je podrška za `mipsle`, `mips64le`, `riscv64` i `loong64`

#### 1.12.22

* Ispravci i poboljšanja

#### 1.13.0-rc.3

* Ispravci i poboljšanja

#### 1.12.21

* Ispravci i poboljšanja

#### 1.13.0-rc.2

* Ispravci i poboljšanja

#### 1.12.20

* Ispravci i poboljšanja

#### 1.13.0-rc.1

* Ispravci i poboljšanja

#### 1.12.19

* Ispravci i poboljšanja

#### 1.13.0-beta.8

* Dodano je pričuvno pravilo usmjeravanja za `auto_redirect` **1**
* Ispravci i poboljšanja

**1**:

Dodano je pričuvno pravilo iproute2 koje se provjerava nakon zadanih pravila sustava (32766: main, 32767: default). Ako u sistemskim tablicama nema odgovarajuće rute, promet se usmjerava prema tablici programa sing-box.

Indeks pravila možete prilagoditi opcijom `auto_redirect_iproute2_fallback_rule_index` (zadano 32768).

#### 1.12.18

* Dodano je pričuvno pravilo usmjeravanja za `auto_redirect` **1**
* Ispravci i poboljšanja

**1**:

Dodano je pričuvno pravilo iproute2 koje se provjerava nakon zadanih pravila sustava (32766: main, 32767: default). Ako u sistemskim tablicama nema odgovarajuće rute, promet se usmjerava prema tablici programa sing-box.

Indeks pravila možete prilagoditi opcijom `auto_redirect_iproute2_fallback_rule_index` (zadano 32768).

#### 1.13.0-beta.6

* uTLS je ažuriran na verziju v1.8.2 **1**
* Ispravci i poboljšanja

**1**:

Ovo ažuriranje ispravlja nedostatak proširenja za popunjavanje u otiscima Chromea 120 i novijih verzija.

U dokumentaciju je dodano i upozorenje o slabostima uTLS-a pri prepoznavanju po otisku. Zbog temeljnih arhitektonskih ograničenja uTLS se ne preporučuje za zaobilaženje cenzure. Za zaštitu od prepoznavanja po TLS otisku koristite NaiveProxy.

#### 1.12.17

* uTLS je ažuriran na verziju v1.8.2 **1**
* Ispravci i poboljšanja

**1**:

Ovo ažuriranje ispravlja nedostatak proširenja za popunjavanje u otiscima Chromea 120 i novijih verzija.

U dokumentaciju je dodano i upozorenje o slabostima uTLS-a pri prepoznavanju po otisku. Zbog temeljnih arhitektonskih ograničenja uTLS se ne preporučuje za zaobilaženje cenzure. Za zaštitu od prepoznavanja po TLS otisku koristite NaiveProxy.

#### 1.13.0-beta.5

* Ispravci i poboljšanja

#### 1.12.16

* Ispravci i poboljšanja

#### 1.13.0-beta.4

* Na Appleovim platformama i Androidu dodana je podrška za dijeljenje konfiguracija putem [QRS-a](https://github.com/qifi-dev/qrs)
* Na Androidu je dodana podrška za sprječavanje otkrivanja VPN-a putem Xposeda
* quic-go je ažuriran na verziju v0.59.0
* Ispravci i poboljšanja

#### 1.13.0-beta.2

* Poljima za uspostavu veze dodana je opcija `bind_address_no_port` **1**
* Ispravci i poboljšanja

**1**:

Dodana je podrška za opciju Linux mrežnih utičnica `IP_BIND_ADDRESS_NO_PORT` pri izričitom vezivanju uz izvornu adresu.

Tako se isti izvorni port može koristiti za više veza, što poboljšava skalabilnost proxyja pri velikom broju istodobnih veza.

Pogledajte odjeljak [Polja za uspostavu veze](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Krajnjoj točki Tailscale dodana je podrška za sučelje sustava **1**
* Ispravci i poboljšanja

**1**:

Krajnja točka Tailscale sada može stvoriti TUN sučelje sustava za izravnu obradu prometa.

Pogledajte odjeljak [Krajnja točka Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Ispravci i poboljšanja

#### 1.13.0-alpha.36

* quic-go je vraćen na verziju v0.57.1
* Ispravci i poboljšanja

#### 1.13.0-alpha.35

* Dodana je podrška za prethodnu provjeru podudaranja za `auto_redirect` **1**
* Ispravci i poboljšanja

**1**:

Opcija `auto_redirect` sada omogućuje da veze zaobiđu sing-box na temelju pravila usmjeravanja.

Za tu je značajku uvedena nova radnja pravila `bypass`. Ako se pri prethodnoj provjeri utvrdi podudaranje, veza će se uspostaviti izravno i zaobići sing-box.

Ova značajka zahtijeva Linux s uključenom opcijom `auto_redirect`.

Pogledajte odjeljke [Prethodna provjera podudaranja](/configuration/shared/pre-match/) i [Radnja pravila](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Dodana je opcija za certifikate iz spremišta Chrome Root Store **1**
* Dodane su nove opcije za pružatelje ACME provjere DNS-01 **2**
* Dodana je podrška za praćenje stanja Wi-Fi veze na Linuxu i Windowsu **3**
* naiveproxy je ažuriran na verziju 143.0.7499.109
* quic-go je ažuriran na verziju v0.58.0
* tailscale je ažuriran na verziju v1.92.4
* Ukinuta je podrška za go1.23 **4**
* Ukinuta je podrška za Android 5.0 **5**

**1**:

Uz postojeće spremište certifikata `mozilla` dodano je i spremište `chrome`. Oba spremišta isključuju certifikate certifikacijskih tijela sa sjedištem u Kini.

Pogledajte odjeljak [Certifikat](/configuration/certificate/#store).

**2**:

Pogledajte odjeljak [Provjera DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box sada može pratiti stanje Wi-Fi veze na Linuxu i Windowsu kako bi se mogla koristiti pravila usmjeravanja koja se temelje na poljima `wifi_ssid` i `wifi_bssid`.

Pogledajte odjeljak [Stanje Wi-Fi veze](/configuration/shared/wifi-state/).

**4**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.13.0 potreban je barem Go 1.24.

**5**:

Zbog poteškoća s održavanjem sing-box 1.13.0 bit će posljednja verzija koja podržava Android 5.0 i to samo u zasebnom izdanju za starije sustave (sa sufiksom `-legacy-android-5`).

Za samostalne izvršne datoteke sada je potreban barem Android 6.0 jer Termux zahtijeva Android 7.0 ili noviji.

#### 1.12.14

* Ispravci i poboljšanja

#### 1.13.0-alpha.33

* Ispravci i poboljšanja

#### 1.13.0-alpha.32

* Uklonjena je opcija `certificate_public_key_sha256` za izlaz NaiveProxy **1**
* Ispravci i poboljšanja

**1**:

Samopotpisani certifikati znatno mijenjaju obilježja prometa, čime se gubi smisao dizajna NaiveProxyja koji je osmišljen za zaštitu od analize prometa. Zbog toga i troškova održavanja više nema razloga za podršku opciji `certificate_public_key_sha256` koja je trebala pojednostavniti upotrebu samopotpisanih certifikata.

#### 1.13.0-alpha.31

* Izlazu NaiveProxy dodana je podrška za QUIC **1**
* Za NaiveProxy dodana je opcija kontrole zagušenja za QUIC **2**
* Ispravci i poboljšanja

**1**:

Izlaz NaiveProxy sada podržava QUIC.

Pogledajte odjeljak [Izlaz NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

Za dolazne i odlazne veze NaiveProxy sada možete odabrati algoritam kontrole zagušenja za QUIC, uključujući BBR i BBRv2.

Pogledajte odjeljke [Ulaz NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) i [Izlaz NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Izlazu NaiveProxy dodana je podrška za ECH **1**
* Dodana je opcija `tls.ech.query_server_name` **2**
* Ispravljen je rad izlaza NaiveProxy na Windowsu **3**
* Dodana je usluga OpenAI Codex Multiplexer **4**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Izlaz NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Pogledajte odjeljak [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Svako izdanje za Windows sada sadrži `libcronet.dll`. Provjerite nalazi li se ta datoteka u istom direktoriju kao `sing-box.exe` ili u direktoriju navedenom u `PATH`.

**4**:

Pogledajte odjeljak [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Izlazu NaiveProxy dodana je podrška za UDP preko TCP-a **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Izlaz NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Dodan je izlaz NaiveProxy **1**
* Poljima za uspostavu veze dodane su opcije `disable_tcp_keep_alive`, `tcp_keep_alive` i `tcp_keep_alive_interval` **2**
* Zadano početno razdoblje čekanja za održavanje TCP veze skraćeno je s 10 na 5 minuta
* quic-go je ažuriran na verziju v0.57.1
* Ispravci i poboljšanja

**1**:

Dostupno samo na Appleovim platformama, Androidu, Windowsu i nekim arhitekturama Linuxa.

Pogledajte odjeljak [Izlaz NaiveProxy](/configuration/outbound/naive/).

**2**:

Pogledajte odjeljak [Polja za uspostavu veze](/configuration/shared/dial/#tcp_keep_alive).

* __Nažalost, iz netehničkih razloga trenutačno ne možemo ishoditi Appleovu ovjeru samostalne verzije klijenta za macOS. Budući da proširenja sustava moraju biti potpisana kako bi radila, morali smo privremeno obustaviti objavljivanje te verzije.__

__Planiramo riješiti problem s objavljivanjem na App Storeu i izdati novi samostalni klijent za stolna računala. Do tada će klijenti biti dostupni samo putem TestFlighta (osim ako ste član programa Apple Developer Program i sami prevedete izvorni kôd).__

#### 1.12.13

* Ispravljen je rad ulaza Naive
* Ispravci i poboljšanja

__Nažalost, iz netehničkih razloga trenutačno ne možemo ishoditi Appleovu ovjeru samostalne verzije klijenta za macOS. Budući da proširenja sustava moraju biti potpisana kako bi radila, morali smo privremeno obustaviti objavljivanje te verzije.__

__Planiramo riješiti problem s objavljivanjem na App Storeu i izdati novi samostalni klijent za stolna računala. Do tada će klijenti biti dostupni samo putem TestFlighta (osim ako ste član programa Apple Developer Program i sami prevedete izvorni kôd).__

#### 1.12.12

* Ispravci i poboljšanja

#### 1.13.0-alpha.26

* quic-go je ažuriran na verziju v0.55.0
* Otklonjeno je curenje memorije u protokolu Hysteria2
* Ispravci i poboljšanja

#### 1.12.11

* Ispravci i poboljšanja

#### 1.13.0-alpha.24

* Dodana je usluga Claude Code Multiplexer **1**
* Ispravci i poboljšanja

**1**:

Usluga CCM (Claude Code Multiplexer) omogućuje udaljeni pristup lokalnoj pretplati na Claude Code pomoću prilagođenih tokena. Udaljenim klijentima stoga nije potrebna autentifikacija putem OAutha.

Pogledajte odjeljak [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Ispravljena je kompatibilnost s MPTCP-om **1**
* Ispravci i poboljšanja

**1**:

Radi rješavanja problema s kompatibilnošću `auto_redirect` sada prema zadanim postavkama odbija MPTCP veze. Novom opcijom `exclude_mptcp` možete odrediti da te veze zaobiđu sing-box.

Pogledajte odjeljak [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* uTLS je ažuriran na verziju v1.8.1 **1**
* Ispravci i poboljšanja

**1**:

Ovim je ažuriranjem ispravljena kritična pogreška zbog koje je bilo moguće prepoznati simulirane otiske Chromea. Pogledajte <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* uTLS je ažuriran na verziju v1.8.1 **1**
* Ispravci i poboljšanja

**1**:

Ovim je ažuriranjem ispravljena kritična pogreška zbog koje je bilo moguće prepoznati simulirane otiske Chromea. Pogledajte <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Dodana je podrška za mTLS koja je nedostajala u opcijama klijenta **1**
* Ispravci i poboljšanja

Pogledajte odjeljak [TLS](/configuration/shared/tls/).

#### 1.12.9

* Ispravci i poboljšanja

#### 1.13.0-alpha.16

* TLS opcijama dodani su odabir preferiranih krivulja, vezivanje uz SHA-256 sažetak javnog ključa i mTLS **1**
* Ispravci i poboljšanja

Pogledajte odjeljak [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* quic-go je ažuriran na verziju v0.54.0
* gVisor je ažuriran na verziju v20250811
* Tailscale je ažuriran na verziju v1.86.5
* Ispravci i poboljšanja

#### 1.12.8

* Ispravci i poboljšanja

#### 1.13.0-alpha.11

* Ispravci i poboljšanja

#### 1.12.5

* Ispravci i poboljšanja

#### 1.13.0-alpha.10

* Poboljšana je podrška za kTLS **1**
* Ispravci i poboljšanja

**1**:

kTLS je sada kompatibilan i s drugim prilagođenim implementacijama TLS-a osim uTLS-a.

#### 1.12.4

* Ispravci i poboljšanja

#### 1.12.3

* Ispravci i poboljšanja

#### 1.12.2

* Ispravci i poboljšanja

#### 1.12.1

* Ispravci i poboljšanja

#### 1.12.0

* Prerađeni su DNS poslužitelji **1**
* Dodane su opcije razrješivača domena**2**
* Opcijama usmjeravanja i opcijama za odlazne TLS veze dodana je podrška za fragmentaciju TLS-a i TLS zapisa **3**
* Dodane su opcije za certifikate **4**
* Dodani su krajnja točka i DNS poslužitelj za Tailscale **5**
* Ukinuta je podrška za go1.22 **6**
* Dodan je protokol AnyTLS **7**
* Sada se koristi implementacija ECH-a iz standardne biblioteke **8**
* Dodano je prepoznavanje NTP prometa **9**
* Za dolazne veze ShadowTLS dodana je podrška za zamjenske znakove u SNI-ju **10**
* Poboljšan je `auto_redirect` **11**
* Dodane su opcije za upravljanje osluškivanjem **12**
* Dodana je usluga DERP **13**
* Dodani su usluga i DNS poslužitelj Resolved **14**
* Dodana je usluga SSM API **15**
* TUN-u je dodana podrška za adrese povratne petlje **16**
* Poboljšane su performanse TUN-a na Appleovim platformama **17**
* quic-go je ažuriran na verziju v0.52.0
* gVisor je ažuriran na verziju 20250319.0
* Ažuriran je status grafičkih klijenata u trgovinama aplikacijama **18**

**1**:

DNS poslužitelji prerađeni su radi boljih performansi i skalabilnosti.

Pogledajte odjeljak [DNS poslužitelj](/configuration/dns/server/).

Upute za migraciju potražite u odjeljku [Prelazak na nove formate DNS poslužitelja](/migration/#migracija-na-nove-formate-dns-poslužitelja-migrate-to-new-dns-server-formats).

Podrška za stare formate uklonit će se u verziji sing-box 1.14.0.

**2**:

Stara DNS pravila s poljem `outbound` zastarjela su i možete ih zamijeniti novom opcijom `domain_resolver`.

Pogledajte odjeljke [Polja za uspostavu veze](/configuration/shared/dial/#domain_resolver) i [Usmjeravanje](/configuration/route/#default_domain_resolver).

Upute za migraciju potražite u odjeljku [Zamjena stavki DNS pravila za odlazne veze razrješivačem domena](/migration/#migracija-stavki-dns-pravila-outbound-na-razrješivač-domena-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Pogledajte odjeljke [Radnja usmjeravanja](/configuration/route/rule_action/#tls_fragment) i [TLS](/configuration/shared/tls/).

**4**:

Nove opcije za certifikate omogućuju upravljanje zadanim popisom pouzdanih X.509 certifikata certifikacijskih tijela.

Ispravljena je pogreška zbog koje Go pri učitavanju sistemskog popisa certifikata nije ispravno čitao pouzdane certifikate na Androidu.

Možete koristiti i Mozillin popis uključenih certifikata ili sami dodati pouzdane certifikate.

Pogledajte odjeljak [Certifikat](/configuration/certificate/).

**5**:

Pogledajte odjeljak [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.12.0 potreban je barem Go 1.23.

Za korisnike sustava Windows 7 izvršne datoteke za starije sustave i dalje se izrađuju alatom Go 1.23 sa zakrpama iz repozitorija [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

Prema tvrdnjama autora novi protokol AnyTLS ublažava prepoznatljiva obilježja prometa TLS proxyja. Uvodi i novi način multipleksiranja.

Pogledajte odjeljke [Dolazne veze AnyTLS](/configuration/inbound/anytls/) i [Odlazne veze AnyTLS](/configuration/outbound/anytls/).

**8**:

Pogledajte odjeljak [TLS](/configuration/shared/tls).

Oznaka za izgradnju `with_ech` više nije potrebna pa je uklonjena.

**9**:

Pogledajte odjeljak [Prepoznavanje protokola](/configuration/route/sniff/).

**10**:

Pogledajte odjeljak [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

Opcija `auto_redirect` sada rješava probleme s kompatibilnošću TUN-a i Dockerovih mreža tipa bridge. Pogledajte odjeljak [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

U poljima za osluškivanje sada možete postaviti `bind_interface`, `routing_mark` i `reuse_addr`.

Pogledajte odjeljak [Polja za osluškivanje](/configuration/shared/listen/).

**13**:

Usluga DERP je Tailscale DERP poslužitelj sličan poslužitelju [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Pogledajte odjeljak [Usluga DERP](/configuration/service/derp/).

**14**:

Usluga Resolved oponaša uslugu systemd-resolved na sabirnici D-Bus kako bi primala DNS postavke drugih programa (primjerice NetworkManagera) i omogućila razrješavanje DNS imena.

Pogledajte odjeljke [Usluga Resolved](/configuration/service/resolved/) i [DNS poslužitelj Resolved](/configuration/dns/server/resolved/).

**15**:

Usluga SSM API je REST poslužitelj za upravljanje poslužiteljima Shadowsocks.

Pogledajte odjeljak [Usluga SSM API](/configuration/service/ssm-api/).

**16**:

TUN sada implementira SideStoreov StosVPN.

Pogledajte odjeljak [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Znatno smo poboljšali performanse TUN ulaza na Appleovim platformama, osobito uz mrežni stog gVisor.

Sljedeći podaci dobiveni su testiranjem alatom [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) na računalu MacBook Pro s čipom M4.

| Verzija | Stog | MTU | Slanje | Preuzimanje |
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

I dalje imamo poteškoća s ažuriranjem aplikacija sing-box na App Storeu i u Trgovini Play. Smatramo da to stanje nije moguće popraviti dok aplikacije ne napišemo iznova i ponovno ih pošaljemo na pregled. Stoga nakon ovog izdanja nećemo ponavljati ovu obavijest dok ne bude novih informacija.

### 1.11.15

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.32

* Poboljšane su performanse TUN-a na Appleovim platformama **1**
* Ispravci i poboljšanja

**1**:

Znatno smo poboljšali performanse TUN ulaza na Appleovim platformama, osobito uz mrežni stog gVisor.

### 1.11.14

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.24

* Opcije `tls_fragment` i `tls_record_fragment` sada se mogu uključiti istodobno **1**
* Opcije fragmentacije dodane su i konfiguraciji TLS klijenta **2**
* Ispravci i poboljšanja

**1**:

Samo za otklanjanje pogrešaka. Preporučujemo da ovu opciju isključite ako fragmentacija zapisa radi.

Pogledajte odjeljak [Radnja usmjeravanja](/configuration/route/rule_action/#tls_fragment).

**2**:

Pogledajte odjeljak [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* TUN-u je dodana podrška za adrese povratne petlje **1**
* Dodana je podrška za predmemoriju u usluzi ssm-api **2**
* Ispravci i poboljšanja

**1**:

TUN sada implementira SideStoreov StosVPN.

Pogledajte odjeljak [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Pogledajte odjeljak [Usluga SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Dodana je opcija `home` koja je nedostajala usluzi DERP **1**
* Ispravci i poboljšanja

**1**:

Sada možete odabrati što se prikazuje na početnoj stranici DERP-a, kao i uz zastavicu `-home` u programu derper.

Pogledajte odjeljak [DERP](/configuration/service/derp/#home).

### 1.11.13

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.17

* quic-go je ažuriran na verziju v0.52.0
* Ispravci i poboljšanja

#### 1.12.0-beta.15

* Dodana je usluga DERP **1**
* Dodani su usluga i DNS poslužitelj Resolved **2**
* Dodana je usluga SSM API **3**
* Ispravci i poboljšanja

**1**:

Usluga DERP je Tailscale DERP poslužitelj sličan poslužitelju [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Pogledajte odjeljak [Usluga DERP](/configuration/service/derp/).

**2**:

Usluga Resolved oponaša uslugu systemd-resolved na sabirnici D-Bus kako bi primala DNS postavke drugih programa (primjerice NetworkManagera) i omogućila razrješavanje DNS imena.

Pogledajte odjeljke [Usluga Resolved](/configuration/service/resolved/) i [DNS poslužitelj Resolved](/configuration/dns/server/resolved/).

**3**:

Usluga SSM API je REST poslužitelj za upravljanje poslužiteljima Shadowsocks.

Pogledajte odjeljak [Usluga SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.13

* Dodane su opcije usmjeravanja za fragmentaciju TLS zapisa **1**
* Dodana je opcija `accept_routes` koja je nedostajala za Tailscale **2**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Radnja usmjeravanja](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Pogledajte odjeljak [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Dodane su opcije za upravljanje osluškivanjem **1**
* Ispravci i poboljšanja

**1**:

U poljima za osluškivanje sada možete postaviti `bind_interface`, `routing_mark` i `reuse_addr`.

Pogledajte odjeljak [Polja za osluškivanje](/configuration/shared/listen/).

### 1.11.10

* Izlaz `block` više se ne smatra zastarjelim **1**
* Ispravci i poboljšanja

**1**:

Budući da još nemamo zamjenu za izlaz `block` u izbornicima izlaza, odlučili smo privremeno ukloniti oznaku zastarjelosti s izlaza `block` dok zamjena ne bude dostupna.

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.9

* quic-go je ažuriran na verziju v0.51.0
* Ispravci i poboljšanja

### 1.11.9

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.5

* Ispravci i poboljšanja

### 1.11.8

* Poboljšan je `auto_redirect` **1**
* Ispravci i poboljšanja

**1**:

Opcija `auto_redirect` sada rješava probleme s kompatibilnošću TUN-a i Dockerovih mreža tipa bridge. Pogledajte odjeljak [TUN](/configuration/inbound/tun/#auto_redirect).

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.3

* Ispravci i poboljšanja

### 1.11.7

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-beta.1

* Ispravci i poboljšanja

**1**:

Opcija `auto_redirect` sada rješava probleme s kompatibilnošću TUN-a i Dockerovih mreža tipa bridge. Pogledajte odjeljak [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-alpha.19

* gVisor je ažuriran na verziju 20250319.0
* Ispravci i poboljšanja

#### 1.12.0-alpha.18

* Za dolazne veze ShadowTLS dodana je podrška za zamjenske znakove u SNI-ju **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Dodano je prepoznavanje NTP prometa **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Prepoznavanje protokola](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Promijenjeno je ponašanje opcije `domain_resolver` **1**
* Ispravci i poboljšanja

**1**:

Ako je konfiguriran samo jedan DNS poslužitelj, više nije obavezno navesti `route.default_domain_resolver` ili `outbound.domain_resolver`.

Pogledajte odjeljak [Polja za uspostavu veze](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Ispravci i poboljšanja

_Privremeno ne možemo ažurirati aplikacije sing-box na App Storeu jer je osoba koja ih je pregledavala pogrešno zaključila da smo prekršili pravila (to ne utječe na korisnike TestFlighta)._

#### 1.12.0-alpha.13

* DNS poslužitelj `predefined` premješten je u radnje DNS pravila **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Radnja DNS pravila](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Ispravci i poboljšanja

#### 1.12.0-alpha.11

* Ispravci i poboljšanja

#### 1.12.0-alpha.10

* Dodan je protokol AnyTLS **1**
* Poboljšana je radnja usmjeravanja `resolve` **2**
* Sada se koristi implementacija ECH-a iz standardne biblioteke **3**
* Ispravci i poboljšanja

**1**:

Prema tvrdnjama autora novi protokol AnyTLS ublažava prepoznatljiva obilježja prometa TLS proxyja. Uvodi i novi način multipleksiranja.

Pogledajte odjeljke [Dolazne veze AnyTLS](/configuration/inbound/anytls/) i [Odlazne veze AnyTLS](/configuration/outbound/anytls/).

**2**:

Radnja usmjeravanja `resolve` sada prihvaća `disable_cache` i druge opcije kao i radnje usmjeravanja DNS upita. Pogledajte odjeljak [Radnja usmjeravanja](/configuration/route/rule_action).

**3**:

Pogledajte odjeljak [TLS](/configuration/shared/tls).

Oznaka za izgradnju `with_ech` više nije potrebna pa je uklonjena.

#### 1.12.0-alpha.7

* Dodan je Tailscale DNS poslužitelj **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Dodana je krajnja točka Tailscale **1**
* Ukinuta je podrška za go1.22 **2**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.12.0 potreban je barem Go 1.23.

Za korisnike sustava Windows 7 izvršne datoteke za starije sustave i dalje se izrađuju alatom Go 1.23 sa zakrpama iz repozitorija [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Ispravci i poboljšanja

_Ova verzija zamjenjuje 1.11.2 jer su zbog pogreške u postupku kontinuirane integracije objavljene pogrešne izvršne datoteke._

#### 1.12.0-alpha.5

* Ispravci i poboljšanja

### 1.11.1

* Ispravci i poboljšanja

#### 1.12.0-alpha.2

* quic-go je ažuriran na verziju v0.49.0
* Ispravci i poboljšanja

#### 1.12.0-alpha.1

* Prerađeni su DNS poslužitelji **1**
* Dodane su opcije razrješivača domena**2**
* Dodane su opcije usmjeravanja za fragmentaciju TLS-a **3**
* Dodane su opcije za certifikate **4**

**1**:

DNS poslužitelji prerađeni su radi boljih performansi i skalabilnosti.

Pogledajte odjeljak [DNS poslužitelj](/configuration/dns/server/).

Upute za migraciju potražite u odjeljku [Prelazak na nove formate DNS poslužitelja](/migration/#migracija-na-nove-formate-dns-poslužitelja-migrate-to-new-dns-server-formats).

Podrška za stare formate uklonit će se u verziji sing-box 1.14.0.

**2**:

Stara DNS pravila s poljem `outbound` zastarjela su i možete ih zamijeniti novom opcijom `domain_resolver`.

Pogledajte odjeljke [Polja za uspostavu veze](/configuration/shared/dial/#domain_resolver) i [Usmjeravanje](/configuration/route/#default_domain_resolver).

Upute za migraciju potražite u odjeljku [Zamjena stavki DNS pravila za odlazne veze razrješivačem domena](/migration/#migracija-stavki-dns-pravila-outbound-na-razrješivač-domena-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Nove opcije usmjeravanja za fragmentaciju TLS-a omogućuju podjelu TLS rukovanja na fragmente radi zaobilaženja vatrozida.

Ova je značajka namijenjena zaobilaženju jednostavnih vatrozida koji se temelje na **provjeri podudaranja nešifriranog sadržaja paketa** i ne treba je koristiti za zaobilaženje stvarne cenzure.

Budući da nije optimizirana za performanse, nemojte je primjenjivati na sve veze. Primjenjujte je samo na imena poslužitelja za koja znate da su blokirana.

Pogledajte odjeljak [Radnja usmjeravanja](/configuration/route/rule_action/#tls_fragment).

**4**:

Nove opcije za certifikate omogućuju upravljanje zadanim popisom pouzdanih X.509 certifikata certifikacijskih tijela.

Ispravljena je pogreška zbog koje Go pri učitavanju sistemskog popisa certifikata nije ispravno čitao pouzdane certifikate na Androidu.

Možete koristiti i Mozillin popis uključenih certifikata ili sami dodati pouzdane certifikate.

Pogledajte odjeljak [Certifikat](/configuration/certificate/).

### 1.11.0

Važne promjene od verzije 1.10

* Predstavljamo radnje pravila **1**
* Poboljšana je kompatibilnost TUN-a **3**
* Opcije usmjeravanja objedinjene su s radnjama usmjeravanja **4**
* Dodane su stavke pravila `network_type`, `network_is_expensive` i `network_is_constrainted` **5**
* Dodana je uspostava veze putem više mreža **6**
* Dodana je DNS opcija `cache_capacity` **7**
* Dodane su opcije usmjeravanja `override_address` i `override_port` **8**
* Izlaz WireGuard nadograđen je u krajnju točku **9**
* WireGuardu je dodana podrška za UDP GSO
* GSO se sada automatski prilagođava **10**
* Dodana je opcija usmjeravanja za vremensko ograničenje UDP-a **11**
* Za Hysteria2 dodane su nove opcije maskiranja **12**
* Dodana je naredba `rule-set merge`
* Za Hysteria2 dodana je podrška za izmjenu portova **13**
* Promijenjeno je ponašanje opcije `ignore_client_bandwidth` u protokolu Hysteria2 **14**

**1**:

Nove radnje pravila zamjenjuju stara polja ulaza i polja posebnih izlaza te se mogu koristiti za prethodnu provjeru podudaranja **2**.

Pogledajte odjeljke [Pravilo](/configuration/route/rule/), [Radnja pravila](/configuration/route/rule_action/), [DNS pravilo](/configuration/dns/rule/) i [Radnja DNS pravila](/configuration/dns/rule_action/).

Upute za migraciju potražite u odjeljcima [Zamjena starih posebnih izlaza radnjama pravila](/migration/#migracija-naslijeđenih-posebnih-odlaznih-veza-na-radnje-pravila-migrate-legacy-special-outbounds-to-rule-actions), [Zamjena starih polja ulaza radnjama pravila](/migration/#migracija-naslijeđenih-polja-dolaznih-veza-na-radnje-pravila-migrate-legacy-inbound-fields-to-rule-actions) i [Zamjena starih opcija usmjeravanja DNS upita radnjama pravila](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Slično prethodnoj provjeri podudaranja u aplikaciji Surge.

Konkretno, nove radnje pravila omogućuju odbijanje veze prije njezine uspostave slanjem TCP RST-a (za TCP veze) ili ICMP poruke o nedostupnom portu (za UDP pakete), čime se poboljšava kompatibilnost TUN-a.

Pogledajte odjeljak [Radnja pravila](/configuration/route/rule_action/).

**3**:

Kad je uključen TUN stog `gvisor`, a uspostava odlazne veze ne uspije, veza se ne mora uspostaviti čak ni ako zahtjev prođe provjeru usmjeravanja. Kao odgovor šalje se TCP RST.

**4**:

Opcije usmjeravanja u radnjama usmjeravanja DNS upita više se ne smatraju zastarjelima. Pogledajte odjeljak [Radnja usmjeravanja DNS upita](/configuration/dns/rule_action/).

Sada možete postaviti i `udp_disable_domain_unmapping` i `udp_connect` u radnji usmjeravanja. Pogledajte odjeljak [Radnja usmjeravanja](/configuration/route/rule_action/).

**5**:

Nove stavke pravila usmjeravanja u grafičkim klijentima omogućuju provjeru vrste mreže (Wi-Fi, mobilna mreža i drugo), naplaćuje li se promet na mreži po potrošnji i je li uključen način rada sa smanjenom potrošnjom podataka.

Pogledajte odjeljke [Pravilo usmjeravanja](/configuration/route/rule/), [Pravilo usmjeravanja DNS upita](/configuration/dns/rule/) i [Pravilo bez zaglavlja](/configuration/rule-set/headless-rule/).

**6**:

Slično strategiji aplikacije Surge.

Nove opcije omogućuju povezivanje putem više mrežnih sučelja, davanje prednosti jednoj vrsti sučelja ili upotrebu isključivo te vrste te određivanje vremena čekanja prije prelaska na druga sučelja.

Pogledajte odjeljke [Polja za uspostavu veze](/configuration/shared/dial/#network_strategy), [Radnja pravila](/configuration/route/rule_action/#network_strategy) i [Usmjeravanje](/configuration/route/#default_network_strategy).

**7**:

Pogledajte odjeljak [DNS](/configuration/dns/#cache_capacity).

**8**:

Pogledajte odjeljke [Radnja pravila](/configuration/route/rule_action/#override_address) i [Premještanje polja za promjenu odredišta u opcije usmjeravanja](/migration/#migracija-polja-nadjačavanja-odredišta-na-opcije-usmjeravanja-migrate-destination-override-fields-to-route-options).

**9**:

Nova krajnja točka WireGuard objedinjuje mogućnosti ulaza i izlaza. Stari će se izlaz ukloniti u verziji sing-box 1.13.0.

Pogledajte odjeljke [Krajnja točka](/configuration/endpoint/), [Krajnja točka WireGuard](/configuration/endpoint/wireguard/) i [Premještanje polja izlaza WireGuard u opcije usmjeravanja](/migration/#migracija-odlazne-veze-wireguard-na-krajnju-točku-migrate-wireguard-outbound-to-endpoint).

**10**:

Za izlaz i krajnju točku WireGuard GSO se automatski uključuje kad je dostupan. Pogledajte odjeljak [Izlaz WireGuard](/configuration/outbound/wireguard/#gso).

GSO je uklonjen iz TUN-a. Pogledajte odjeljak [Zastarjele značajke](/deprecated/#opcija-gso-u-tun-u-gso-option-in-tun).

**11**:

Pogledajte odjeljak [Radnja pravila](/configuration/route/rule_action/#udp_timeout).

**12**:

Pogledajte odjeljak [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Pogledajte odjeljak [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Kad su postavljeni `up_mbps` i `down_mbps`, opcija `ignore_client_bandwidth` umjesto toga onemogućuje klijentima upotrebu BBR-a za kontrolu zagušenja.

### 1.10.7

* Ispravci i poboljšanja

#### 1.11.0-beta.20

* Promijenjeno je ponašanje opcije `ignore_client_bandwidth` u protokolu Hysteria2 **1**
* Ispravci i poboljšanja

**1**:

Kad su postavljeni `up_mbps` i `down_mbps`, opcija `ignore_client_bandwidth` umjesto toga onemogućuje klijentima upotrebu BBR-a za kontrolu zagušenja.

Pogledajte odjeljak [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Za Hysteria2 dodana je podrška za izmjenu portova **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Omogućeno je dodavanje skupova uključenih i izuzetih adresa u rute **1**
* Ispravci i poboljšanja

**1**:

Kad opcija `auto_redirect` nije uključena, `route[_exclude]_address_set` se dodaje izravno u TUN rute (jednako kao `route[_exclude]_address`).

Imajte na umu da to **ne radi u grafičkom klijentu za Android** jer Androidov VpnService ne može obraditi velik broj ruta (DeadSystemException). Inače radi bez problema u svim klijentima za naredbeni redak i na Appleovim platformama.

Pogledajte [route_address_set](/configuration/inbound/tun/#route_address_set) i [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Dodana je naredba `rule-set merge`
* Ispravci i poboljšanja

#### 1.11.0-beta.3

* Za Hysteria2 dodane su nove opcije maskiranja **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* quic-go je ažuriran na verziju v0.48.2
* Ispravci i poboljšanja

#### 1.11.0-alpha.22

* Dodana je opcija usmjeravanja za vremensko ograničenje UDP-a **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Radnja pravila](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* WireGuardu je dodana podrška za UDP GSO
* GSO se sada automatski prilagođava **1**

**1**:

Za izlaz i krajnju točku WireGuard GSO se automatski uključuje kad je dostupan. Pogledajte odjeljak [Izlaz WireGuard](/configuration/outbound/wireguard/#gso).

GSO je uklonjen iz TUN-a. Pogledajte odjeljak [Zastarjele značajke](/deprecated/#opcija-gso-u-tun-u-gso-option-in-tun).

#### 1.11.0-alpha.19

* Izlaz WireGuard nadograđen je u krajnju točku **1**
* Ispravci i poboljšanja

**1**:

Nova krajnja točka WireGuard objedinjuje mogućnosti ulaza i izlaza. Stari će se izlaz ukloniti u verziji sing-box 1.13.0.

Pogledajte odjeljke [Krajnja točka](/configuration/endpoint/), [Krajnja točka WireGuard](/configuration/endpoint/wireguard/) i [Premještanje polja izlaza WireGuard u opcije usmjeravanja](/migration/#migracija-odlazne-veze-wireguard-na-krajnju-točku-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Dodana su upozorenja o zastarjelosti
* Ispravljeno je posredovanje za WebSocket veze na ulazima HTTP i mixed
* Ispravci i poboljšanja

#### 1.11.0-alpha.18

* Ispravci i poboljšanja

#### 1.11.0-alpha.16

* Dodana je DNS opcija `cache_capacity` **1**
* Dodane su opcije usmjeravanja `override_address` i `override_port` **2**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [DNS](/configuration/dns/#cache_capacity).

**2**:

Pogledajte odjeljke [Radnja pravila](/configuration/route/rule_action/#override_address) i [Premještanje polja za promjenu odredišta u opcije usmjeravanja](/migration/#migracija-polja-nadjačavanja-odredišta-na-opcije-usmjeravanja-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Poboljšana je uspostava veze putem više mreža **1**
* Ispravci i poboljšanja

**1**:

Nove opcije omogućuju fleksibilno podešavanje strategije odabira mreže.

Pogledajte odjeljke [Polja za uspostavu veze](/configuration/shared/dial/#network_strategy), [Radnja pravila](/configuration/route/rule_action/#network_strategy) i [Usmjeravanje](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Dodana je uspostava veze putem više mreža **1**
* Ispravci i poboljšanja

**1**:

Slično strategiji aplikacije Surge.

Nove opcije omogućuju povezivanje putem više mrežnih sučelja, davanje prednosti jednoj vrsti sučelja ili upotrebu isključivo te vrste te određivanje vremena čekanja prije prelaska na druga sučelja.

Pogledajte odjeljke [Polja za uspostavu veze](/configuration/shared/dial/#network_strategy), [Radnja pravila](/configuration/route/rule_action/#network_strategy) i [Usmjeravanje](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Ispravci i poboljšanja

#### 1.11.0-alpha.12

* Opcije usmjeravanja objedinjene su s radnjama usmjeravanja **1**
* Dodane su stavke pravila `network_type`, `network_is_expensive` i `network_is_constrainted` **2**
* Ispravci i poboljšanja

**1**:

Opcije usmjeravanja u radnjama usmjeravanja DNS upita više se ne smatraju zastarjelima. Pogledajte odjeljak [Radnja usmjeravanja DNS upita](/configuration/dns/rule_action/).

Sada možete postaviti i `udp_disable_domain_unmapping` i `udp_connect` u radnji usmjeravanja. Pogledajte odjeljak [Radnja usmjeravanja](/configuration/route/rule_action/).

**2**:

Nove stavke pravila usmjeravanja u grafičkim klijentima omogućuju provjeru vrste mreže (Wi-Fi, mobilna mreža i drugo), naplaćuje li se promet na mreži po potrošnji i je li uključen način rada sa smanjenom potrošnjom podataka.

Pogledajte odjeljke [Pravilo usmjeravanja](/configuration/route/rule/), [Pravilo usmjeravanja DNS upita](/configuration/dns/rule/) i [Pravilo bez zaglavlja](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Poboljšana je kompatibilnost TUN-a **1**
* Ispravci i poboljšanja

**1**:

Kad je uključen TUN stog `gvisor`, a uspostava odlazne veze ne uspije, veza se ne mora uspostaviti čak ni ako zahtjev prođe provjeru usmjeravanja. Kao odgovor šalje se TCP RST.

#### 1.11.0-alpha.7

* Predstavljamo radnje pravila **1**

**1**:

Nove radnje pravila zamjenjuju stara polja ulaza i polja posebnih izlaza te se mogu koristiti za prethodnu provjeru podudaranja **2**.

Pogledajte odjeljke [Pravilo](/configuration/route/rule/), [Radnja pravila](/configuration/route/rule_action/), [DNS pravilo](/configuration/dns/rule/) i [Radnja DNS pravila](/configuration/dns/rule_action/).

Upute za migraciju potražite u odjeljcima [Zamjena starih posebnih izlaza radnjama pravila](/migration/#migracija-naslijeđenih-posebnih-odlaznih-veza-na-radnje-pravila-migrate-legacy-special-outbounds-to-rule-actions), [Zamjena starih polja ulaza radnjama pravila](/migration/#migracija-naslijeđenih-polja-dolaznih-veza-na-radnje-pravila-migrate-legacy-inbound-fields-to-rule-actions) i [Zamjena starih opcija usmjeravanja DNS upita radnjama pravila](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Slično prethodnoj provjeri podudaranja u aplikaciji Surge.

Konkretno, nove radnje pravila omogućuju odbijanje veze prije njezine uspostave slanjem TCP RST-a (za TCP veze) ili ICMP poruke o nedostupnom portu (za UDP pakete), čime se poboljšava kompatibilnost TUN-a.

Pogledajte odjeljak [Radnja pravila](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* quic-go je ažuriran na verziju v0.48.1
* Ispravljeno je postavljanje pristupnika za TUN
* Ispravci i poboljšanja

#### 1.11.0-alpha.2

* Dodana su upozorenja pri upotrebi zastarjelih značajki
* Ispravci i poboljšanja

#### 1.11.0-alpha.1

* quic-go je ažuriran na verziju v0.48.0
* Ispravci i poboljšanja

### 1.10.1

* Ispravci i poboljšanja

### 1.10.0

Važne promjene od verzije 1.9

* Predstavljamo automatsko preusmjeravanje **1**
* Dodana je podrška za AdGuard DNS Filter **2**
* Objedinjena su polja za adrese TUN-a **3**
* Dodane su prilagodljive opcije za `auto-route` i `auto-redirect` **4**
* Ukinuta je podrška za go1.18 i go1.19 **5**
* U JSON konfiguraciji sada je dopušten zarez iza posljednje stavke
* Poboljšano je prepoznavanje protokola **6**
* Dodana je nova vrsta skupa pravila `inline` **7**
* Dodane su opcije za kontrolu pristupa Clash API-ju **8**
* Dodana je stavka pravila `rule_set_ip_cidr_accept_empty` za filtriranje adresa u DNS-u **9**
* Dodana je podrška za automatsko ponovno učitavanje lokalnih skupova pravila
* Ažuriran je način upotrebe biblioteke fsnotify **10**
* Naredbi `rule-set match` dodana je podrška za IP adrese
* Dodana je naredba `rule-set decompile`
* Dodana je stavka pravila `process_path_regex`
* uTLS je ažuriran na verziju v1.6.7 **11**
* Optimizirana je potrošnja memorije skupova pravila **12**

**1**:

Nova značajka automatskog preusmjeravanja omogućuje TUN-u da automatski podesi preusmjeravanje veza radi poboljšanja performansi proxyja.

Kad je uključeno automatsko preusmjeravanje, nove opcije za skupove adresa ruta omogućuju automatsko dodavanje pravila za odredišne IP raspone u zapisu CIDR iz zadanog skupa pravila u vatrozid.

Navedena ili nenavedena odredišta zaobići će rute programa sing-box radi boljih performansi (primjerice radi zadržavanja hardverske obrade izravnog prometa na usmjerivaču).

Pogledajte odjeljak [TUN](/configuration/inbound/tun).

**2**:

Nova značajka omogućuje upotrebu popisa AdGuard DNS Filter u programu sing-box bez aplikacije AdGuard Home.

Pogledajte odjeljak [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Pogledajte odjeljak [Migracija](/migration/#polja-adresa-za-tun-spojena-su-tun-address-fields-are-merged).

**4**:

Pogledajte [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) i [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.10.0 potreban je barem Go 1.20.

**6**:

Dodano je prepoznavanje protokola BitTorrent, DTLS, RDP i SSH.

Modul za prepoznavanje QUIC-a sada može ispravno izdvojiti ime poslužitelja iz zahtjeva Chromiuma i prepoznati uobičajene QUIC klijente, uključujući Chromium, Safari, Firefox i quic-go (uključujući uquic koji se predstavlja kao Chrome).

**7**:

Nova vrsta [skupa pravila](/configuration/rule-set/) inline, koja je ujedno i zadana, omogućuje vam da pravila bez zaglavlja napišete izravno u konfiguraciji, bez izrade datoteke skupa pravila.

**8**:

Nove opcije kontrole pristupa omogućuju vam da nadzornim pločama za Clash dopustite pristup Clash API-ju na lokalnoj mreži. Pristup API-ju možete i ručno ograničiti na određena web-mjesta umjesto da ga dopustite svima.

Pogledajte odjeljak [Clash API](/configuration/experimental/clash-api/).

**9**:

Pogledajte odjeljak [DNS pravilo](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

sing-box sada ispravno koristi fsnotify i nastavlja pratiti ciljnu datoteku čak i ako je izbrišete ili ponovno stvorite preimenovanjem (primjerice naredbom `mv`).

To utječe na sve opcije putanje koje podržavaju ponovno učitavanje, uključujući `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` i `rule_set.path`.

**11**:

Uklonjeni su neki stariji otisci Chromea. Umjesto njih koristit će se otisak chrome. Pogledajte odjeljak [uTLS](/configuration/shared/tls#utls).

**12**:

Pogledajte odjeljak [Izvorni format](/configuration/rule-set/source-format/#version).

### 1.9.7

* Ispravci i poboljšanja

#### 1.10.0-beta.11

* uTLS je ažuriran na verziju v1.6.7 **1**

**1**:

Uklonjeni su neki stariji otisci Chromea. Umjesto njih koristit će se otisak chrome. Pogledajte odjeljak [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Dodana je stavka pravila `process_path_regex`
* Ispravci i poboljšanja

_Pokretanje samostalnih verzija programa sing-box za macOS (>=1.9.5/<1.10.0-beta.11) sada ne uspijeva, a pritom se ne prikazuje poruka o pogrešci. Uzrok je vjerojatno promjena Appleovih sigurnosnih pravila. Za pokretanje morate proširenju sustava ručno dodijeliti ovlast **Potpuni pristup disku**. U budućim verzijama upozorit ćemo korisnike na to._

### 1.9.6

* Ispravci i poboljšanja

### 1.9.5

* quic-go je ažuriran na verziju v0.47.0
* Ispravljena je pogreška zbog koje modul za izravno povezivanje nije razrješavao domene
* Ispravljena je pogreška zbog koje dohvaćanje prazne DNS predmemorije nije vraćalo pogrešku
* Ispravljena je izgradnja uz go1.23
* Ispravljeno je prepoznavanje protokola u podatkovnim tokovima
* Ispravljeno je pogrešno preusmjeravanje u clash-api
* Otklonjeno je curenje resursa u kanalu za događaje WireGuarda
* Ispravljena je pogreška zbog koje se na vezama iz predmemorije gubio rok za čitanje
* Ispravljena je pogreška zbog koje se na Windowsu nepovezano sučelje odabiralo kao zadano
* Ažurirani su identifikatori paketa klijenata za Appleove platforme **1**

**1**:

Pogledajte odjeljak [Migracija](/migration/#ažuriranja-identifikatora-paketa-bundle-identifier-u-klijentima-za-platforme-tvrtke-apple-bundle-identifier-updates-in-apple-platform-clients).

Još radimo na povratku svih aplikacija sing-box na App Store. Očekujemo da ćemo to dovršiti u roku od tjedan dana (SFI je već dostupan na App Storeu, a ostale aplikacije na TestFlightu).

#### 1.10.0-beta.8

* Ispravci i poboljšanja

_Uz pomoć jednog korisnika interneta radimo na povratku aplikacija sing-box na App Store. Očekujemo da ćemo to dovršiti u roku od mjesec dana (TestFlight je već dostupan)._

#### 1.10.0-beta.7

* quic-go je ažuriran na verziju v0.47.0
* Ispravci i poboljšanja

#### 1.10.0-beta.6

* Dodano je prepoznavanje RDP prometa
* Ispravci i poboljšanja

#### 1.10.0-beta.5

* Dodana je podrška za PNA u [Clash API-ju](/configuration/experimental/clash-api/)
* Ispravci i poboljšanja

#### 1.10.0-beta.3

* Dodano je prepoznavanje SSH prometa
* Ispravci i poboljšanja

#### 1.10.0-beta.2

* Za izgradnju se koristi go1.23
* Ispravci i poboljšanja

### 1.9.4

* quic-go je ažuriran na verziju v0.46.0
* Ažurirana je BBR kontrola zagušenja u protokolu Hysteria2
* Polja ipv4hint i ipv6hint u HTTPS zapisima filtriraju se prema strategiji razrješavanja domena
* Otklonjeno je rušenje na Androidu pri upotrebi pravila za procese
* Ispravljena je pogreška zbog koje su pravila za filtriranje adresa prihvaćala i upite koji se ne odnose na IP adrese
* Ispravljen je rad UDP poslužitelja za višekorisničke ulaze Shadowsocks AEAD
* Ispravljen je zadani popis protokola za pregovaranje u prijenosu V2Ray QUIC
* Ispravljena je zadana završna vrijednost u opcijama za raspon portova
* Ispravljeno je ponovno postavljanje prijenosa V2Ray
* Otklonjeno je rušenje do kojeg je dolazilo kada bi se pri izradi skupa pravila generirali dvostruki ključevi za `domain_suffix`
* Ispravljena je pogreška zbog koje su UDP veze ostajale otvorene pri prepoznavanju protokola
* Ispravci i poboljšanja

_Zbog problema s našim Appleovim računom razvojnog programera trenutačno nije moguće preuzeti ni ažurirati aplikacije sing-box na Appleovim platformama. Ako nam vaša tvrtka ili organizacija želi pomoći da se vratimo na App Store, [javite nam se](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go je ažuriran na verziju v0.46.0
* Ispravci i poboljšanja

#### 1.10.0-alpha.25

* Dodana je podrška za AdGuard DNS Filter **1**

**1**:

Nova značajka omogućuje upotrebu popisa AdGuard DNS Filter u programu sing-box bez aplikacije AdGuard Home.

Pogledajte odjeljak [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Dodana je podrška za Chromium pri prepoznavanju QUIC prometa
* Pri prepoznavanju QUIC prometa sada se može utvrditi vrsta klijenta **1**
* Ispravci i poboljšanja

**1**:

Modul za prepoznavanje QUIC-a sada može ispravno izdvojiti ime poslužitelja iz zahtjeva Chromiuma i prepoznati uobičajene QUIC klijente, uključujući Chromium, Safari, Firefox i quic-go (uključujući uquic koji se predstavlja kao Chrome).

Pogledajte odjeljke [Prepoznavanje protokola](/configuration/route/sniff/) i [Pravilo usmjeravanja](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Optimizirana je potrošnja memorije skupova pravila **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Izvorni format](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Dodano je prepoznavanje DTLS prometa
* Ispravci i poboljšanja

#### 1.10.0-alpha.19

* Dodana je naredba `rule-set decompile`
* Naredbi `rule-set match` dodana je podrška za IP adrese
* Ispravci i poboljšanja

#### 1.10.0-alpha.18

* Dodana je nova vrsta skupa pravila `inline` **1**
* Dodana je podrška za automatsko ponovno učitavanje lokalnih skupova pravila
* Ažuriran je način upotrebe biblioteke fsnotify **2**
* Ispravci i poboljšanja

**1**:

Nova vrsta [skupa pravila](/configuration/rule-set/) inline, koja je ujedno i zadana, omogućuje vam da pravila bez zaglavlja napišete izravno u konfiguraciji, bez izrade datoteke skupa pravila.

**2**:

sing-box sada ispravno koristi fsnotify i nastavlja pratiti ciljnu datoteku čak i ako je izbrišete ili ponovno stvorite preimenovanjem (primjerice naredbom `mv`).

To utječe na sve opcije putanje koje podržavaju ponovno učitavanje, uključujući `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` i `rule_set.path`.

#### 1.10.0-alpha.17

* Nekoliko kaotičnih promjena **1**
* Preimenovane su stavke pravila `rule_set_ipcidr_match_source` **2**
* Dodana je stavka pravila `rule_set_ip_cidr_accept_empty` za filtriranje adresa u DNS-u **3**
* quic-go je ažuriran na verziju v0.45.1
* Ispravci i poboljšanja

**1**:

Moguće je da nešto ne radi. Molimo vas da prijavite poteškoće na koje naiđete u ovoj verziji.

**2**:

Stavke `rule_set_ipcidr_match_source` u pravilima usmjeravanja i DNS pravilima preimenovane su u `rule_set_ip_cidr_match_source`. Stari naziv uklonit će se u verziji sing-box 1.11.0.

**3**:

Pogledajte odjeljak [DNS pravilo](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Dodane su prilagodljive opcije za `auto-route` i `auto-redirect` **1**
* Ispravci i poboljšanja

**1**:

Pogledajte [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) i [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Objedinjena su polja za adrese TUN-a **1**
* Automatskom preusmjeravanju dodana je podrška za skupove adresa ruta **2**

**1**:

Pogledajte odjeljak [Migracija](/migration/#polja-adresa-za-tun-spojena-su-tun-address-fields-are-merged).

**2**:

Nova će značajka omogućiti automatsko dodavanje pravila za odredišne IP raspone u zapisu CIDR iz navedenih skupova pravila u vatrozid.

Navedena ili nenavedena odredišta zaobići će rute programa sing-box radi boljih performansi (primjerice radi zadržavanja hardverske obrade izravnog prometa na usmjerivaču).

Pogledajte [route_address_set](/configuration/inbound/tun/#route_address_set) i [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Ispravljena je pogreška pri automatskom preusmjeravanju zbog koje se lanac forward u nftables nije ispravno postavljao
* Ispravci i poboljšanja

### 1.9.3

* Ispravci i poboljšanja

#### 1.10.0-alpha.10

* Ispravci i poboljšanja

### 1.9.2

* Ispravci i poboljšanja

#### 1.10.0-alpha.8

* Ukinuta je podrška za go1.18 i go1.19 **1**
* quic-go je ažuriran na verziju v0.45.0
* Ažurirana je BBR kontrola zagušenja u protokolu Hysteria2
* Ispravci i poboljšanja

**1**:

Zbog poteškoća s održavanjem za izgradnju programa sing-box 1.10.0 potreban je barem Go 1.20.

### 1.9.1

* Ispravci i poboljšanja

#### 1.10.0-alpha.7

* Ispravci i poboljšanja

#### 1.10.0-alpha.5

* Poboljšano je automatsko preusmjeravanje **1**

**1**:

Dodana je podrška za nftables i preusmjeravanje DNS prometa.

TUN ulazi s opcijama `auto_route` i `auto_redirect` sada na usmjerivačima rade kako je predviđeno **bez dodatnih zahvata**.

#### 1.10.0-alpha.4

* Ispravljeno je automatsko preusmjeravanje **1**
* Poboljšano je automatsko postavljanje ruta na Linuxu **2**

**1**:

TUN ulazi s opcijama `auto_route` i `auto_redirect` sada na usmjerivačima rade kako je predviđeno.

**2**:

TUN ulazi s opcijama `auto_route` i `strict_route` sada na usmjerivačima i poslužiteljima rade kako je predviđeno, no potrebno je ažurirati način upotrebe opcije [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Automatsko preusmjeravanje premješteno je u TUN **1**
* Ispravci i poboljšanja

**1**:

Dodana je podrška za Linux.

Pogledajte odjeljak [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* U JSON konfiguraciji sada je dopušten zarez iza posljednje stavke
* Dodano je jednostavno automatsko preusmjeravanje za Android **1**
* Dodano je prepoznavanje BitTorrent prometa **2**

**1**:

Ova značajka omogućuje upotrebu ulaza redirect u klijentu sing-box za Android i automatski postavlja preusmjeravanje TCP prometa preko IPv4 putem naredbe su.

To bi moglo ublažiti simptome nekih osoba s opsesivno-kompulzivnim poremećajem koje smatraju da preusmjeravanje može znatno uštedjeti energiju u usporedbi sa sistemskim HTTP proxyjem.

Pogledajte odjeljak [Preusmjeravanje](/configuration/inbound/redirect/).

**2**:

Pogledajte odjeljak [Prepoznavanje protokola](/configuration/route/sniff/).

### 1.9.0

* Ispravci i poboljšanja

Važne promjene od verzije 1.8

* Promijenjeno je ponašanje opcije `domain_suffix` **1**
* Promijenjen je format polja `process_path` na Windowsu **2**
* Dodane su stavke DNS pravila za filtriranje adresa **3**
* Dodana je podrška za DNS opcije `client-subnet` **4**
* Dodana je podrška za spremanje odbijenih DNS odgovora u predmemoriju **5**
* Dodane su opcije `bypass_domain` i `search_domain` za HTTP proxy platforme **6**
* Dodana je stavka `rule_set_ipcidr_match_source` koja je nedostajala u DNS pravilima **7**
* Dodana je obrada događaja napajanja na Windowsu
* Predmemorija za DNS prijenos fake-ip sada je uvijek isključena ako je isključena opcija `dns.independent_cache`
* Poboljšano je skraćivanje DNS odgovora
* Ažuriran je protokol Hysteria
* quic-go je ažuriran na verziju v0.43.1
* gVisor je ažuriran na verziju 20240422.0
* Dodane su mjere za ublažavanje napada TunnelVision **8**

**1**:

Pogledajte odjeljak [Migracija](/migration/#ažuriranje-ponašanja-polja-domain_suffix-domain_suffix-behavior-update).

**2**:

Pogledajte odjeljak [Migracija](/migration/#ažuriranje-formata-polja-process_path-na-sustavu-windows-process_path-format-update-on-windows).

**3**:

Nova DNS značajka omogućuje preciznije zaobilaženje proxyja za kineska web-mjesta putem **curenja DNS upita**. Ako koristite ovu metodu, nemojte koristiti nešifrirani lokalni DNS.

Pogledajte odjeljak [Stara polja za filtriranje adresa](/configuration/dns/rule#naslijeđena-polja-filtra-adresa-legacy-address-filter-fields).

Ažuriran je [primjer klijenta](/manual/proxy/client#zaobilaženje-prometa-za-korisnike-u-kini-traffic-bypass-usage-for-chinese-users).

**4**:

Pogledajte odjeljke [DNS](/configuration/dns), [DNS poslužitelj](/configuration/dns/server) i [DNS pravila](/configuration/dns/rule).

Budući da zahvaljujući ovoj značajci više ne dolazi do curenja DNS upita u slučaju opisanom u verziji `alpha.1`, ažuriran je [primjer klijenta](/manual/proxy/client#zaobilaženje-prometa-za-korisnike-u-kini-traffic-bypass-usage-for-chinese-users).

**5**:

Nova značajka omogućuje da rezultate provjere [starih polja za filtriranje adresa](/configuration/dns/rule/#naslijeđena-polja-filtra-adresa-legacy-address-filter-fields) čuvate u predmemoriji do isteka valjanosti.

**6**:

Pogledajte ulaz [TUN](/configuration/inbound/tun).

**7**:

Pogledajte odjeljak [DNS pravilo](/configuration/dns/rule/).

**8**:

Pogledajte odjeljak [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Ispravci i poboljšanja

#### 1.9.0-rc.20

* Opcija `*_route_address` dobila je prednost pri automatskom postavljanju ruta na Linuxu
* Ispravljen je rad opcije `*_route_address` pri automatskom postavljanju ruta na Darwinu

#### 1.8.14

* Otklonjena je pogreška tipa panic u protokolu Hysteria2
* Ispravci i poboljšanja

#### 1.9.0-rc.18

* Opcijama EDNS0 za podmrežu klijenta dodana je podrška za prilagođene prefikse
* Otklonjeno je rušenje u protokolu Hysteria2
* Ispravljeno je oštećenje podataka pri upotrebi opcije `store_rdrc`
* quic-go je ažuriran na verziju v0.43.1
* Ispravci i poboljšanja

#### 1.9.0-rc.16

* Dodane su mjere za ublažavanje napada TunnelVision **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Ispravci i poboljšanja

#### 1.8.13

* Ispravljeno je preslikavanje adresa fake-ip
* Ispravci i poboljšanja

#### 1.9.0-rc.14

* Ispravci i poboljšanja

#### 1.9.0-rc.13

* Ažuriran je protokol Hysteria
* quic-go je ažuriran na verziju v0.43.0
* gVisor je ažuriran na verziju 20240422.0
* Ispravci i poboljšanja

#### 1.8.12

* Sada imamo službene repozitorije APT i DNF **1**
* Ispravljen je MTU paketa za protokole koji se temelje na QUIC-u
* Ispravci i poboljšanja

**1**:

Dostupne su stabilne i beta verzije. Pogledajte <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* Ispravci i poboljšanja

#### 1.8.11

* Ispravci i poboljšanja

#### 1.8.10

* Ispravci i poboljšanja

#### 1.9.0-beta.17

* `quic-go` je ažuriran na verziju v0.42.0
* Ispravci i poboljšanja

#### 1.9.0-beta.16

* Ispravci i poboljšanja

_Apple je privremeno blokirao našu distribuciju putem TestFlighta (možda zbog prevelikog broja beta verzija). Trenutačno se ne možete pridružiti testiranju, instalirati ni ažurirati beta verziju aplikacije sing-box. Molimo vas za strpljenje dok se problem ne riješi._

#### 1.9.0-beta.14

* gVisor je ažuriran na verziju 20240212.0-65-g71212d503
* Ispravci i poboljšanja

#### 1.8.9

* Ispravci i poboljšanja

#### 1.8.8

* Ispravci i poboljšanja

#### 1.9.0-beta.7

* Ispravci i poboljšanja

#### 1.9.0-beta.6

* Ispravljene su stavke DNS pravila za filtriranje adresa **1**
* Ispravljena je pogreška zbog koje je DNS izlaz vraćao netočne podatke
* Ispravci i poboljšanja

**1**:

Ispravljena je pogreška zbog koje se u određenim okolnostima DNS pravilo za filtriranje adresa pogrešno odbijalo. Ako ste uključili `store_rdrc` za spremanje rezultata, razmislite o brisanju sadržaja datoteke predmemorije.

#### 1.8.7

* Ispravci i poboljšanja

#### 1.9.0-alpha.15

* Ispravci i poboljšanja

#### 1.9.0-alpha.14

* Poboljšano je skraćivanje DNS odgovora
* Ispravci i poboljšanja

#### 1.9.0-alpha.13

* Ispravci i poboljšanja

#### 1.8.6

* Ispravci i poboljšanja

#### 1.9.0-alpha.12

* Dodana je obrada događaja napajanja na Windowsu
* Predmemorija za DNS prijenos fake-ip sada je uvijek isključena ako je isključena opcija `dns.independent_cache`
* Ispravci i poboljšanja

#### 1.9.0-alpha.11

* Dodana je stavka `rule_set_ipcidr_match_source` koja je nedostajala u DNS pravilima **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [DNS pravilo](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Dodane su opcije `bypass_domain` i `search_domain` za HTTP proxy platforme **1**
* Ispravci i poboljšanja

**1**:

Pogledajte ulaz [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Dodana je podrška za spremanje odbijenih DNS odgovora u predmemoriju **1**
* Ispravci i poboljšanja

**1**:

Nova značajka omogućuje da rezultate provjere [starih polja za filtriranje adresa](/configuration/dns/rule/#naslijeđena-polja-filtra-adresa-legacy-address-filter-fields) čuvate u predmemoriji do isteka valjanosti.

#### 1.9.0-alpha.7

* gVisor je ažuriran na verziju 20240206.0
* Ispravci i poboljšanja

#### 1.9.0-alpha.6

* Ispravci i poboljšanja

#### 1.9.0-alpha.3

* `quic-go` je ažuriran na verziju v0.41.0
* Ispravci i poboljšanja

#### 1.9.0-alpha.2

* Dodana je podrška za DNS opcije `client-subnet` **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljke [DNS](/configuration/dns), [DNS poslužitelj](/configuration/dns/server) i [DNS pravila](/configuration/dns/rule).

Budući da zahvaljujući ovoj značajci više ne dolazi do curenja DNS upita u slučaju opisanom u verziji `alpha.1`, ažuriran je [primjer klijenta](/manual/proxy/client#zaobilaženje-prometa-za-korisnike-u-kini-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Promijenjeno je ponašanje opcije `domain_suffix` **1**
* Promijenjen je format polja `process_path` na Windowsu **2**
* Dodane su stavke DNS pravila za filtriranje adresa **3**

**1**:

Pogledajte odjeljak [Migracija](/migration/#ažuriranje-ponašanja-polja-domain_suffix-domain_suffix-behavior-update).

**2**:

Pogledajte odjeljak [Migracija](/migration/#ažuriranje-formata-polja-process_path-na-sustavu-windows-process_path-format-update-on-windows).

**3**:

Nova DNS značajka omogućuje preciznije zaobilaženje proxyja za kineska web-mjesta putem **curenja DNS upita**. Ako koristite ovu metodu, nemojte koristiti nešifrirani lokalni DNS.

Pogledajte odjeljak [Stara polja za filtriranje adresa](/configuration/dns/rule#naslijeđena-polja-filtra-adresa-legacy-address-filter-fields).

Ažuriran je [primjer klijenta](/manual/proxy/client#zaobilaženje-prometa-za-korisnike-u-kini-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* Ispravci i poboljšanja

#### 1.8.4

* Ispravci i poboljšanja

#### 1.8.2

* Ispravci i poboljšanja

#### 1.8.1

* Ispravci i poboljšanja

### 1.8.0

* Ispravci i poboljšanja

Važne promjene od verzije 1.7

* Postavke datoteke predmemorije premještene su iz Clash API-ja u zasebne opcije **1**
* Predstavljamo [skupove pravila](/configuration/rule-set/) **2**
* Dodane su naredbe `sing-box geoip`, `sing-box geosite` i `sing-box rule-set` **3**
* Omogućeno je ugnježđivanje logičkih pravila **4**
* Pravila `source_ip_is_private` i `ip_is_private` sada su neovisna **5**
* Poruci o pogrešci pri dekodiranju JSON-a dodan je kontekst **6**
* Interni upiti za fake-ip sada se odbijaju **7**
* Dodana je podrška za GSO za TUN i sistemsko sučelje WireGuarda **8**
* Izlazu URLTest dodana je opcija `idle_timeout` **9**
* Dodano je jednostavno otkrivanje povratnih petlji
* Optimizirana je potrošnja memorije za neaktivne veze
* uTLS je ažuriran na verziju 1.5.4 **10**
* Ažurirane su ovisnosti **11**

**1**:

Pogledajte odjeljke [Datoteka predmemorije](/configuration/experimental/cache-file/) i [Migracija](/migration/#migracija-datoteke-predmemorije-iz-clash-api-ja-u-neovisne-opcije-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Skupovi pravila neovisne su zbirke pravila koje se radi boljih performansi mogu prevesti u binarni oblik. U usporedbi sa starim resursima GeoIP i Geosite podržavaju više vrsta pravila, brže se učitavaju, troše manje memorije i mogu se automatski ažurirati.

Pogledajte odjeljke [Usmjeravanje#rule_set](/configuration/route/#rule_set), [Pravilo usmjeravanja](/configuration/route/rule/), [DNS pravilo](/configuration/dns/rule/), [Skup pravila](/configuration/rule-set/), [Izvorni format](/configuration/rule-set/source-format/) i [Pravilo bez zaglavlja](/configuration/rule-set/headless-rule/).

Upute za migraciju GEO resursa potražite u odjeljcima [Prelazak s GeoIP-a na skupove pravila](/migration/#migracija-geoip-a-na-skupove-pravila-migrate-geoip-to-rule-sets) i [Prelazak s Geositea na skupove pravila](/migration/#migracija-geositea-na-skupove-pravila-migrate-geosite-to-rule-sets).

**3**:

Nove naredbe omogućuju upravljanje resursima GeoIP i Geosite te skupovima pravila i pomažu vam pri prelasku s GEO resursa na skupove pravila.

**4**:

Logička pravila u pravilima usmjeravanja, DNS pravilima i novim pravilima bez zaglavlja sada mogu sadržavati ugniježđena logička pravila.

**5**:

Zemlja `private` nikad nije postojala u GeoIP-u. Zapravo je bila implementirana unutar V2Raya. Budući da je GeoIP zastario, izdvojili smo to pravilo kao samostalno. Pogledajte odjeljak [Migracija](/migration/#migracija-geoip-a-na-skupove-pravila-migrate-geoip-to-rule-sets).

**6**:

Poruke o pogreškama pri raščlanjivanju JSON-a sada sadrže putanju do trenutačnog ključa. To vrijedi samo za izdanja izgrađena alatom Go 1.21 ili novijim.

**7**:

Svi interni DNS upiti sada preskaču DNS pravila u kojima je `server` vrste `fakeip`, a zadani DNS poslužitelj više ne može biti `fakeip`.

Ova promjena namjerno onemogućuje neispravnu upotrebu i u pravilu ne zahtijeva nikakav zahvat.

**8**:

Pogledajte ulaz [TUN](/configuration/inbound/tun/) i izlaz [WireGuard](/configuration/outbound/wireguard/).

**9**:

Kad je URLTest neaktivan određeno vrijeme, zakazano mjerenje kašnjenja privremeno se obustavlja.

**10**:

Dodano je nekoliko novih [otisaka](/configuration/shared/tls#utls). Od ovog izdanja uTLS zahtijeva barem Go 1.20.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` i `wireguard-go` ažurirani su na najnovije verzije, `quic-go` na `0.40.1`, a `gvisor` na `20231204.0`

#### 1.8.0-rc.11

* Ispravci i poboljšanja

#### 1.7.8

* Ispravci i poboljšanja

#### 1.8.0-rc.10

* Ispravci i poboljšanja

#### 1.7.7

* Ispravljena je provjera valjanosti polja `path` u prijenosu V2Ray **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Prijenos V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Ispravci i poboljšanja

#### 1.8.0-rc.3

* Ispravljena je provjera valjanosti polja `path` u prijenosu V2Ray **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljak [Prijenos V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Ispravci i poboljšanja

#### 1.8.0-rc.1

* Ispravci i poboljšanja

#### 1.8.0-beta.9

* Dodano je jednostavno otkrivanje povratnih petlji
* Ispravci i poboljšanja

#### 1.7.5

* Ispravci i poboljšanja

#### 1.8.0-alpha.17

* Dodana je podrška za GSO za TUN i sistemsko sučelje WireGuarda **1**
* uTLS je ažuriran na verziju 1.5.4 **2**
* Ažurirane su ovisnosti **3**
* Ispravci i poboljšanja

**1**:

Pogledajte ulaz [TUN](/configuration/inbound/tun/) i izlaz [WireGuard](/configuration/outbound/wireguard/).

**2**:

Dodano je nekoliko novih [otisaka](/configuration/shared/tls#utls). Od ovog izdanja uTLS zahtijeva barem Go 1.20.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` i `wireguard-go` ažurirani su na najnovije verzije, a `gvisor` na `20231204.0`

Možda nešto prestane raditi. Sretno!

#### 1.7.4

* Ispravci i poboljšanja

_Zbog dugog čekanja ovu verziju objavljujemo ne čekajući odobrenje za Appleov App Store pa će ažuriranja za Appleove platforme kasniti._

#### 1.8.0-alpha.16

* Ispravci i poboljšanja

#### 1.8.0-alpha.15

* Nekoliko kaotičnih promjena **1**
* Ispravci i poboljšanja

**1**:

Promjena je namijenjena optimizaciji potrošnje memorije za neaktivne veze i može utjecati na sljedeće protokole

| Protokol | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP proxy poslužitelj | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multipleksiranje | ✗ | ✓ |
| Obični TLS (Trojan/VLESS bez dodatnih potprotokola) | ✓ | /                |
| Ostali protokoli | ✗ | ✗ |

Istodobno bi sve što je dosad radilo moglo prestati raditi. Molimo vas da prijavite poteškoće na koje naiđete u ovoj verziji.

#### 1.8.0-alpha.13

* Ispravci i poboljšanja

#### 1.8.0-alpha.10

* Izlazu URLTest dodana je opcija `idle_timeout` **1**
* Ispravci i poboljšanja

**1**:

Kad je URLTest neaktivan određeno vrijeme, zakazano mjerenje kašnjenja privremeno se obustavlja.

#### 1.7.2

* Ispravci i poboljšanja

#### 1.8.0-alpha.8

* Poruci o pogrešci pri dekodiranju JSON-a dodan je kontekst **1**
* Interni upiti za fake-ip sada se odbijaju **2**
* Ispravci i poboljšanja

**1**:

Poruke o pogreškama pri raščlanjivanju JSON-a sada sadrže putanju do trenutačnog ključa. To vrijedi samo za izdanja izgrađena alatom Go 1.21 ili novijim.

**2**:

Svi interni DNS upiti sada preskaču DNS pravila u kojima je `server` vrste `fakeip`, a zadani DNS poslužitelj više ne može biti `fakeip`.

Ova promjena namjerno onemogućuje neispravnu upotrebu i u pravilu ne zahtijeva nikakav zahvat.

#### 1.8.0-alpha.7

* Ispravci i poboljšanja

#### 1.7.1

* Ispravci i poboljšanja

#### 1.8.0-alpha.6

* Ispravljena je logika provjere podudaranja sa skupovima pravila **1**
* Ispravci i poboljšanja

**1**:

Pravila iz stavke `rule_set` sada se mogu logički smatrati dijelom pravila koje koristi skupove pravila. Više se ne primjenjuje isključivo logika operatora I (AND).

#### 1.8.0-alpha.5

* Skupovi pravila sada se inicijaliziraju paralelno
* Pravila `source_ip_is_private` i `ip_is_private` sada su neovisna **1**

**1**:

Zemlja `private` nikad nije postojala u GeoIP-u. Zapravo je bila implementirana unutar V2Raya. Budući da je GeoIP zastario, izdvojili smo to pravilo kao samostalno. Pogledajte odjeljak [Migracija](/migration/#migracija-geoip-a-na-skupove-pravila-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Postavke datoteke predmemorije premještene su iz Clash API-ja u zasebne opcije **1**
* Predstavljamo [skupove pravila](/configuration/rule-set/) **2**
* Dodane su naredbe `sing-box geoip`, `sing-box geosite` i `sing-box rule-set` **3**
* Omogućeno je ugnježđivanje logičkih pravila **4**

**1**:

Pogledajte odjeljke [Datoteka predmemorije](/configuration/experimental/cache-file/) i [Migracija](/migration/#migracija-datoteke-predmemorije-iz-clash-api-ja-u-neovisne-opcije-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Skupovi pravila neovisne su zbirke pravila koje se radi boljih performansi mogu prevesti u binarni oblik. U usporedbi sa starim resursima GeoIP i Geosite podržavaju više vrsta pravila, brže se učitavaju, troše manje memorije i mogu se automatski ažurirati.

Pogledajte odjeljke [Usmjeravanje#rule_set](/configuration/route/#rule_set), [Pravilo usmjeravanja](/configuration/route/rule/), [DNS pravilo](/configuration/dns/rule/), [Skup pravila](/configuration/rule-set/), [Izvorni format](/configuration/rule-set/source-format/) i [Pravilo bez zaglavlja](/configuration/rule-set/headless-rule/).

Upute za migraciju GEO resursa potražite u odjeljcima [Prelazak s GeoIP-a na skupove pravila](/migration/#migracija-geoip-a-na-skupove-pravila-migrate-geoip-to-rule-sets) i [Prelazak s Geositea na skupove pravila](/migration/#migracija-geositea-na-skupove-pravila-migrate-geosite-to-rule-sets).

**3**:

Nove naredbe omogućuju upravljanje resursima GeoIP i Geosite te skupovima pravila i pomažu vam pri prelasku s GEO resursa na skupove pravila.

**4**:

Logička pravila u pravilima usmjeravanja, DNS pravilima i novim pravilima bez zaglavlja sada mogu sadržavati ugniježđena logička pravila.

### 1.7.0

* Ispravci i poboljšanja

Važne promjene od verzije 1.6

* TUN ulazu dodana je [podrška za izuzimanje ruta](/configuration/inbound/tun/)
* Dodana je [opcija osluškivanja ulaza](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Dodana je podrška za [prijenos V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Poslužitelji za multipleksiranje i UoT premješteni su na ulaz **3**
* Multipleksiranju je dodana podrška za TCP Brutal **4**
* Dodana su pravila usmjeravanja i DNS pravila za `wifi_ssid` i `wifi_bssid` **5**
* quic-go je ažuriran na verziju v0.40.0
* gVisor je ažuriran na verziju 20231113.0

**1**:

Ako je ova opcija uključena, za UDP zahtjeve upućene proxyju s domenom kao odredištem u odgovoru se šalje izvorna adresa paketa umjesto preslikane domene.

Ova opcija služi za kompatibilnost s klijentima koji ne podržavaju primanje UDP paketa s domenskim adresama, kao što je Surge.

**2**:

Uvedeno u verziji V2Ray 5.10.0.

Novi prijenos HTTPUpgrade ima bolje performanse od WebSocketa i prikladniji je za zloupotrebu CDN-a.

**3**:

Od verzije 1.7.0 podrška za multipleksiranje više nije uključena prema zadanim postavkama. Morate je izričito uključiti u opcijama ulaza.

**4**

Riječ je o implementaciji algoritma za kontrolu zagušenja Brutal iz protokola Hysteria u TCP-u. Na poslužitelj s Linuxom potrebno je instalirati modul jezgre. Pojedinosti potražite u odjeljku [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

Podržano samo u grafičkim klijentima za Android i Appleove platforme.

#### 1.7.0-rc.3

* Ispravci i poboljšanja

#### 1.6.7

* U samostalnom grafičkom klijentu za macOS dodana je tipka za deinstalaciju proširenja sustava
* Ispravljena je pogreška zbog koje je na ulazima TUIC i Hysteria2 nedostajao korisnički kontekst za UDP
* Ispravci i poboljšanja

#### 1.7.0-rc.2

* Ispravljena je pogreška zbog koje je na ulazima TUIC i Hysteria2 nedostajao korisnički kontekst za UDP
* U samostalnom grafičkom klijentu za macOS dodana je tipka za deinstalaciju proširenja sustava

#### 1.6.6

* Ispravci i poboljšanja

#### 1.7.0-rc.1

* Ispravci i poboljšanja

#### 1.7.0-beta.5

* gVisor je ažuriran na verziju 20231113.0
* Ispravci i poboljšanja

#### 1.7.0-beta.4

* Dodana su pravila usmjeravanja i DNS pravila za `wifi_ssid` i `wifi_bssid` **1**
* Ispravci i poboljšanja

**1**:

Podržano samo u grafičkim klijentima za Android i Appleove platforme.

#### 1.7.0-beta.3

* Ispravljeno je pogrešno ponovno postavljanje TTL-a s vrijednošću nula
* Ispravci i poboljšanja

#### 1.6.5

* Otklonjeno je rušenje pri neuspješnoj autentifikaciji na ulazu TUIC
* Ispravci i poboljšanja

#### 1.7.0-beta.2

* Otklonjeno je rušenje pri neuspješnoj autentifikaciji na ulazu TUIC
* quic-go je ažuriran na verziju v0.40.0
* Ispravci i poboljšanja

#### 1.6.4

* Ispravci i poboljšanja

#### 1.7.0-beta.1

* Ispravci i poboljšanja

#### 1.6.3

* Ispravljeno je automatsko ažuriranje profila na iOS-u i Androidu
* Ispravci i poboljšanja

#### 1.7.0-alpha.11

* Ispravljeno je automatsko ažuriranje profila na iOS-u i Androidu
* Ispravci i poboljšanja

#### 1.7.0-alpha.10

* Ispravljena je pogreška zbog koje tcp-brutal nije radio s TLS-om
* Ispravljena je pogreška zbog koje se klijent za Android u nekim slučajevima nije zatvarao
* Ispravci i poboljšanja

#### 1.6.2

* Ispravci i poboljšanja

#### 1.6.1

* Naš [klijent za Android](/clients/android/) sada je dostupan u Trgovini Google Play ▶️
* Ispravci i poboljšanja

#### 1.7.0-alpha.6

* Ispravci i poboljšanja

#### 1.7.0-alpha.4

* Poslužitelji za multipleksiranje i UoT premješteni su na ulaz **1**
* Multipleksiranju je dodana podrška za TCP Brutal **2**

**1**:

Od verzije 1.7.0 podrška za multipleksiranje više nije uključena prema zadanim postavkama. Morate je izričito uključiti u opcijama ulaza.

**2**

Riječ je o implementaciji algoritma za kontrolu zagušenja Brutal iz protokola Hysteria u TCP-u. Na poslužitelj s Linuxom potrebno je instalirati modul jezgre. Pojedinosti potražite u odjeljku [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* Dodana je podrška za [prijenos V2Ray HTTPUpgrade](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Ispravci i poboljšanja

**1**:

Uvedeno u verziji V2Ray 5.10.0.

Novi prijenos HTTPUpgrade ima bolje performanse od WebSocketa i prikladniji je za zloupotrebu CDN-a.

### 1.6.0

* Ispravci i poboljšanja

Važne promjene od verzije 1.5

* Naš [klijent za Apple tvOS](/clients/apple/) sada je dostupan na App Storeu 🍎
* Ažurirana je BBR kontrola zagušenja za TUIC i Hysteria2 **1**
* Ažurirana je kontrola zagušenja Brutal za Hysteria2
* Za Hysteria2 dodana je opcija `brutal_debug`
* Ažurirana je starija verzija protokola Hysteria **2**
* Dodana je naredba za generiranje para ključeva i samopotpisanog TLS certifikata
* Prema dogovoru uklonjene su [zastarjele značajke](/deprecated/)

**1**:

Nijedna postojeća implementacija BBR kontrole zagušenja u jeziku Go nije prošla pregled koda ni jedinične testove. Cilj je ovog ažuriranja otkloniti nedostatke pri višestrukom slanju u staroj implementaciji, no moguće su nove poteškoće.

**2**

Nakon razgovora s izvornim autorom parametri kontrole zagušenja Brutal i protokola QUIC u starom protokolu (Hysteria 1) usklađeni su s protokolom Hysteria 2

#### 1.7.0-alpha.2

* Ispravljene su pogreške uvedene u verziji 1.7.0-alpha.1

#### 1.7.0-alpha.1

* TUN ulazu dodana je [podrška za izuzimanje ruta](/configuration/inbound/tun/)
* Dodana je [opcija osluškivanja ulaza](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Ispravci i poboljšanja

**1**:

Ako je ova opcija uključena, za UDP zahtjeve upućene proxyju s domenom kao odredištem u odgovoru se šalje izvorna adresa paketa umjesto preslikane domene.

Ova opcija služi za kompatibilnost s klijentima koji ne podržavaju primanje UDP paketa s domenskim adresama, kao što je Surge.

#### 1.5.5

* Ispravljen je rad opcije `auto_route` za IPv6 na Linuxu **1**
* Dodana su izdanja za starije verzije sustava Windows i macOS **2**
* Ispravci i poboljšanja

**1**:

Kad je `auto_route` uključen, a `strict_route` isključen, uređaj je sada dostupan s vanjskih IPv6 adresa.

**2**:

Izrađena su alatom Go 1.20, posljednjom verzijom koja radi na sustavima Windows 7, 8, Server 2008 i Server 2012 te macOS 10.13 High Sierra i 10.14 Mojave.

#### 1.6.0-rc.4

* Ispravci i poboljšanja

#### 1.6.0-rc.1

* Dodana su izdanja za starije verzije sustava Windows i macOS **1**
* Ispravci i poboljšanja

**1**:

Izrađena su alatom Go 1.20, posljednjom verzijom koja radi na sustavima Windows 7, 8, Server 2008 i Server 2012 te macOS 10.13 High Sierra i 10.14 Mojave.

#### 1.6.0-beta.4

* Ispravljen je rad opcije `auto_route` za IPv6 na Linuxu **1**
* Ispravci i poboljšanja

**1**:

Kad je `auto_route` uključen, a `strict_route` isključen, uređaj je sada dostupan s vanjskih IPv6 adresa.

#### 1.5.4

* Otklonjeno je rušenje predmemorije za Clash na uređajima s arhitekturom arm32
* Ispravci i poboljšanja

#### 1.6.0-beta.3

* Ažurirana je starija verzija protokola Hysteria **1**
* Ispravci i poboljšanja

**1**

Nakon razgovora s izvornim autorom parametri kontrole zagušenja Brutal i protokola QUIC u starom protokolu (Hysteria 1) usklađeni su s protokolom Hysteria 2

#### 1.6.0-beta.2

* Dodana je naredba za generiranje para ključeva i samopotpisanog TLS certifikata
* Ažurirana je kontrola zagušenja Brutal za Hysteria2
* Otklonjeno je rušenje predmemorije za Clash na uređajima s arhitekturom arm32
* golang.org/x/net je ažuriran na verziju v0.17.0
* Ispravci i poboljšanja

#### 1.6.0-beta.3

* Ažurirana je starija verzija protokola Hysteria **1**
* Ispravci i poboljšanja

**1**

Nakon razgovora s izvornim autorom parametri kontrole zagušenja Brutal i protokola QUIC u starom protokolu (Hysteria 1) usklađeni su s protokolom Hysteria 2

#### 1.6.0-beta.2

* Dodana je naredba za generiranje para ključeva i samopotpisanog TLS certifikata
* Ažurirana je kontrola zagušenja Brutal za Hysteria2
* Otklonjeno je rušenje predmemorije za Clash na uređajima s arhitekturom arm32
* golang.org/x/net je ažuriran na verziju v0.17.0
* Ispravci i poboljšanja

#### 1.5.3

* Ispravljena je kompatibilnost s Androidom 14
* Ispravci i poboljšanja

#### 1.6.0-beta.1

* Ispravci i poboljšanja

#### 1.6.0-alpha.5

* Ispravljena je kompatibilnost s Androidom 14
* Ažurirana je BBR kontrola zagušenja za TUIC i Hysteria2 **1**
* Ispravci i poboljšanja

**1**:

Nijedna postojeća implementacija BBR kontrole zagušenja u jeziku Go nije prošla pregled koda ni jedinične testove. Cilj je ovog ažuriranja otkloniti curenje memorije u novoj implementaciji uvedenoj u verziji 1.6.0-alpha.1, no moguće su nove poteškoće.

#### 1.6.0-alpha.4

* Za Hysteria2 dodana je opcija `brutal_debug`
* Ispravci i poboljšanja

#### 1.5.2

* Naš [klijent za Apple tvOS](/clients/apple/) sada je dostupan na App Storeu 🍎
* Ispravci i poboljšanja

#### 1.6.0-alpha.3

* Ispravci i poboljšanja

#### 1.6.0-alpha.2

* Ispravci i poboljšanja

#### 1.5.1

* Ispravci i poboljšanja

#### 1.6.0-alpha.1

* Ažurirana je BBR kontrola zagušenja za TUIC i Hysteria2 **1**
* quic-go je ažuriran na verziju v0.39.0
* gVisor je ažuriran na verziju 20230814.0
* Prema dogovoru uklonjene su [zastarjele značajke](/deprecated/)
* Ispravci i poboljšanja

**1**:

Nijedna postojeća implementacija BBR kontrole zagušenja u jeziku Go nije prošla pregled koda ni jedinične testove. Cilj je ovog ažuriranja otkloniti nedostatke pri višestrukom slanju u staroj implementaciji, no moguće su nove poteškoće.

### 1.5.0

* Ispravci i poboljšanja

Važne promjene od verzije 1.4

* Dodana je podrška za [ECH poslužitelj](/configuration/shared/tls/) u TLS-u
* Poboljšana je konfiguracija TLS ECH klijenta
* Dodan je generator parova ključeva za TLS ECH **1**
* Dodana je podrška za TLS ECH u protokolima koji se temelje na QUIC-u **2**
* Dodana je podrška za KDE u opciji `set_system_proxy` HTTP ulaza
* Dodana je podrška za protokol Hysteria2 **3**
* Izlazima `Selector` i `URLTest` dodana je opcija `interrupt_exist_connections` **4**
* Izdavatelju TLS certifikata ACME dodana je podrška za provjeru DNS01 **5**
* Dodana je naredba `merge` **6**
* Označene su [zastarjele značajke](/deprecated/)

**1**:

Naredba `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podržani su svi ulazi i izlazi, uključujući `Naiveproxy`, `Hysteria[/2]`, `TUIC` i `V2ray QUIC transport`.

**3**:

Pogledajte odjeljke [Ulaz Hysteria2](/configuration/inbound/hysteria2/) i [Izlaz Hysteria2](/configuration/outbound/hysteria2/)

Opis protokola potražite na stranici [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

Prekida postojeće veze kada se promijeni odabrani izlaz.

Ova postavka utječe samo na dolazne veze. Interne veze uvijek se prekidaju.

**5**:

Podržani su samo `Alibaba Cloud DNS` i `Cloudflare`. Pogledajte odjeljke [Polja ACME-a](/configuration/shared/tls#polja-za-acme-acme-fields) i [Polja za provjeru DNS01](/configuration/shared/dns01_challenge/).

**6**:

Ova naredba također obrađuje resurse navedene putanjama u konfiguracijskoj datoteci i ugrađuje ih izravno u konfiguraciju. To uključuje TLS certifikate i privatne SSH ključeve.

#### 1.5.0-rc.6

* Ispravci i poboljšanja

#### 1.4.6

* Ispravci i poboljšanja

#### 1.5.0-rc.5

* Otklonjena je ranjivost zbog neispravne autentifikacije na ulazu SOCKS5
* Ispravci i poboljšanja

**Sigurnosna obavijest**

Ovim je ažuriranjem otklonjena ranjivost zbog neispravne autentifikacije na SOCKS ulazu programa sing-box. Ranjivost omogućuje napadaču da posebno oblikovanim zahtjevima zaobiđe autentifikaciju korisnika. Svim korisnicima čiji su SOCKS poslužitelji s autentifikacijom korisnika dostupni u nesigurnom okruženju preporučujemo da odmah primijene ažuriranje.

#### 1.4.5

* Otklonjena je ranjivost zbog neispravne autentifikacije na ulazu SOCKS5
* Ispravci i poboljšanja

**Sigurnosna obavijest**

Ovim je ažuriranjem otklonjena ranjivost zbog neispravne autentifikacije na SOCKS ulazu programa sing-box. Ranjivost omogućuje napadaču da posebno oblikovanim zahtjevima zaobiđe autentifikaciju korisnika. Svim korisnicima čiji su SOCKS poslužitelji s autentifikacijom korisnika dostupni u nesigurnom okruženju preporučujemo da odmah primijene ažuriranje.

#### 1.5.0-rc.3

* Ispravci i poboljšanja

#### 1.5.0-beta.12

* Dodana je naredba `merge` **1**
* Ispravci i poboljšanja

**1**:

Ova naredba također obrađuje resurse navedene putanjama u konfiguracijskoj datoteci i ugrađuje ih izravno u konfiguraciju. To uključuje TLS certifikate i privatne SSH ključeve.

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

* Izdavatelju TLS certifikata ACME dodana je podrška za provjeru DNS01 **1**
* Ispravci i poboljšanja

**1**:

Podržani su samo `Alibaba Cloud DNS` i `Cloudflare`. Pogledajte odjeljke [Polja ACME-a](/configuration/shared/tls#polja-za-acme-acme-fields) i [Polja za provjeru DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Izlazima `Selector` i `URLTest` dodana je opcija `interrupt_exist_connections` **1**
* Ispravci i poboljšanja

**1**:

Prekida postojeće veze kada se promijeni odabrani izlaz.

Ova postavka utječe samo na dolazne veze. Interne veze uvijek se prekidaju.

#### 1.4.3

* Ispravci i poboljšanja

#### 1.5.0-beta.8

* Ispravci i poboljšanja

#### 1.4.2

* Ispravci i poboljšanja

#### 1.5.0-beta.6

* Otklonjeni su problemi s kompatibilnošću sa službenim poslužiteljem i klijentom Hysteria2
* Ispravci i poboljšanja
* Označene su [zastarjele značajke](/deprecated/)

#### 1.5.0-beta.3

* Ispravci i poboljšanja
* Ažurirana je dokumentacija protokola Hysteria2 **1**

**1**:

Dodane su napomene o problemima s kompatibilnošću sa službenim poslužiteljem i klijentom Hysteria2 pri upotrebi `fastOpen=false` ili kad MTU za UDP iznosi najmanje 1200.

#### 1.5.0-beta.2

* Dodana je podrška za protokol Hysteria2 **1**
* Ispravci i poboljšanja

**1**:

Pogledajte odjeljke [Ulaz Hysteria2](/configuration/inbound/hysteria2/) i [Izlaz Hysteria2](/configuration/outbound/hysteria2/)

Opis protokola potražite na stranici [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* Dodana je podrška za [ECH poslužitelj](/configuration/shared/tls/) u TLS-u
* Poboljšana je konfiguracija TLS ECH klijenta
* Dodan je generator parova ključeva za TLS ECH **1**
* Dodana je podrška za TLS ECH u protokolima koji se temelje na QUIC-u **2**
* Dodana je podrška za KDE u opciji `set_system_proxy` HTTP ulaza

**1**:

Naredba `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Podržani su svi ulazi i izlazi, uključujući `Naiveproxy`, `Hysteria`, `TUIC` i `V2ray QUIC transport`.

#### 1.4.1

* Ispravci i poboljšanja

### 1.4.0

* Ispravljene su pogreške i ažurirane ovisnosti

Važne promjene od verzije 1.3

* Dodana je podrška za TUIC **1**
* Klijentu TUIC dodana je opcija `udp_over_stream` **2**
* Dodana je podrška za MultiPath TCP **3**
* TUN ulazu dodane su opcije `include_interface` i `exclude_interface`
* Periodični zadaci privremeno se obustavljaju kad nema mreže ili uređaj miruje
* Poboljšani su klijenti za Android i Appleove platforme

*1*:

Pogledajte odjeljke [Ulaz TUIC](/configuration/inbound/tuic/) i [Izlaz TUIC](/configuration/outbound/tuic/)

**2**:

Ovo je prilagodba protokola [UDP preko TCP-a](/configuration/shared/udp-over-tcp/) za TUIC. Omogućuje prosljeđivanje UDP prometa putem QUIC tokova, što sam TUIC ne nudi. Budući da je riječ o dodatnom protokolu, kao poslužitelj morate koristiti sing-box ili drugi program kompatibilan s tim protokolom.

Ovaj način rada ne donosi korist pri uobičajenoj upotrebi UDP proxyja. Koristite ga samo za prosljeđivanje kontinuiranog UDP prometa (uglavnom QUIC tokova).

*3*:

Zahtijeva da sing-box bude izgrađen alatom Go 1.21.

#### 1.4.0-rc.3

* Ispravci i poboljšanja

#### 1.4.0-rc.2

* Ispravci i poboljšanja

#### 1.4.0-rc.1

* Ispravljen je rad UDP-a u protokolu TUIC

#### 1.4.0-beta.6

* Klijentu TUIC dodana je opcija `udp_over_stream` **1**
* TUN ulazu dodane su opcije `include_interface` i `exclude_interface`
* Ispravci i poboljšanja

**1**:

Ovo je prilagodba protokola [UDP preko TCP-a](/configuration/shared/udp-over-tcp/) za TUIC. Omogućuje prosljeđivanje UDP prometa putem QUIC tokova, što sam TUIC ne nudi. Budući da je riječ o dodatnom protokolu, kao poslužitelj morate koristiti sing-box ili drugi program kompatibilan s tim protokolom.

Ovaj način rada ne donosi korist pri uobičajenoj upotrebi UDP proxyja. Koristite ga samo za prosljeđivanje kontinuiranog UDP prometa (uglavnom QUIC tokova).

#### 1.4.0-beta.5

* Ispravci i poboljšanja

#### 1.4.0-beta.4

* Grafički klijenti sada pamte koje su grupe proširene
* Ispravci i poboljšanja

#### 1.4.0-beta.3

* Ispravci i poboljšanja

#### 1.4.0-beta.2

* Dodana je podrška za MultiPath TCP **1**
* Zbog promjena u izvornom projektu ukinuta je podrška za QUIC uz Go 1.18 i 1.19
* Ispravci i poboljšanja

*1*:

Zahtijeva da sing-box bude izgrađen alatom Go 1.21.

#### 1.4.0-beta.1

* Dodana je podrška za TUIC **1**
* Periodični zadaci privremeno se obustavljaju kad nema mreže ili uređaj miruje
* Ispravci i poboljšanja

*1*:

Pogledajte odjeljke [Ulaz TUIC](/configuration/inbound/tuic/) i [Izlaz TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* Ispravci i poboljšanja

#### 1.3.5

* Ispravci i poboljšanja
* Predstavljamo naše klijentske aplikacije za [Apple tvOS](/clients/apple/) **1**
* Klijentu za Android dodana je podrška za proxy po aplikaciji i pokretanje radnji pri instalaciji ili ažuriranju aplikacija
* Klijentima za Android, iOS i macOS dodana je podrška za dijeljenje profila

**1**:

Budući da zahtijeva tvOS 17, aplikaciju trenutačno ne možemo poslati na App Store. Možete je preuzeti samo putem TestFlighta.

#### 1.3.4

* Ispravci i poboljšanja
* Sada smo i u trgovini [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) i uvijek ćemo biti besplatni! Imajte na umu da će izdanja u trgovini kasniti zbog strožeg i sporijeg pregleda.
* Izradili smo samostalnu verziju klijenta za macOS (izvorno proširenje aplikacije ovisi o distribuciji putem App Storea). Možete je preuzeti među datotekama izdanja pod nazivom SFM-version-universal.zip.

#### 1.3.3

* Ispravci i poboljšanja

#### 1.3.1-rc.1

* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3.1-beta.3

* Predstavljamo naše [nove klijentske aplikacije za iOS](/clients/apple/) i [macOS](/clients/apple/) **1**
* Ispravci i poboljšanja

**1**:

Stari link za TestFlight i stara aplikacija više ne vrijede.

#### 1.3.1-beta.2

* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3.1-beta.1

* Ispravci i poboljšanja

### 1.3.0

* Ispravljene su pogreške i ažurirane ovisnosti

Važne promjene od verzije 1.2

* Dodana je podrška za [FakeIP](/configuration/dns/fakeip/) **1**
* Poboljšano je multipleksiranje **2**
* Dodana je podrška za [obrnuto DNS preslikavanje](/configuration/dns#reverse_mapping)
* Dodana je radnja DNS pravila `rewrite_ttl`
* Clash API-ju dodana je opcija `store_fakeip`
* Izlazu [WireGuard](/configuration/outbound/wireguard#peers) dodana je podrška za više ravnopravnih čvorova
* Dodano je otkrivanje povratnih petlji
* Clash API sada je kompatibilan s API-jem Clash.Meta
* Ako je navedeni direktorij `external_ui` za Clash prazan, prema zadanim postavkama preuzima se Yacd-meta
* HTTP izlazu dodane su opcije za putanju i zaglavlja
* Nakon promjene mreže ponavlja se provjera URLTest
* Ispravljen je rad TUN stoga `system` na iOS-u
* Ispravljen je nadzor mreže na Androidu i iOS-u
* Ažurirani su protokoli VLESS i XUDP
* Omogućen je rad funkcije splice sa sustavima za praćenje statistike prometa poput Clash API-ja
* Znatno je smanjena potrošnja memorije za neaktivne veze
* Poboljšano je spremanje DNS odgovora u predmemoriju
* DNS-u je dodana [opcija](/configuration/dns#independent_cache) `independent_cache`
* Klijent Shadowsocks implementiran je iznova
* Izlazu VLESS dodana je podrška za multipleksiranje
* Pravila vatrozida sustava Windows sada se automatski dodaju kako bi sistemski TUN stog mogao raditi
* Ispravljena je podrška za TLS 1.2 u klijentu ShadowTLS
* Datoteci predmemorije za Clash dodana je [opcija](/configuration/experimental/cache-file/#cache_id) `cache_id`
* Ispravljen je DNS prijenos `local` na Androidu

*1*:

Više informacija potražite u odjeljku [Česta pitanja](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

Dodani su novi protokol za multipleksiranje `h2mux` i opcija multipleksiranja `padding`. Pogledajte odjeljak [Multipleksiranje](/configuration/shared/multiplex/).

#### 1.3-rc2

* Ispravljen je DNS prijenos `local` na Androidu
* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3-rc1

* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3-beta14

* Ispravci i poboljšanja

#### 1.3-beta13

* Ispravljeno je razrješavanje domena za fakeip  **1**
* Usmjeravanje na sloju L3 označeno je kao zastarjelo
* Ispravljene su pogreške i ažurirane ovisnosti

**1**:

Ako je odredišna adresa veze dobivena putem fakeip-a, preskaču se DNS pravila s poslužiteljem vrste fakeip.

#### 1.3-beta12

* Pravila vatrozida sustava Windows sada se automatski dodaju kako bi sistemski TUN stog mogao raditi
* Ispravljena je podrška za TLS 1.2 u klijentu ShadowTLS
* Datoteci predmemorije za Clash dodana je [opcija](/configuration/experimental/cache-file/#cache_id) `cache_id`
* Ispravci i poboljšanja

#### 1.3-beta11

* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3-beta10

* Poboljšano je izravno kopiranje **1**
* Poboljšano je spremanje DNS odgovora u predmemoriju
* DNS-u je dodana [opcija](/configuration/dns#independent_cache) `independent_cache`
* Klijent Shadowsocks implementiran je iznova **2**
* Izlazu VLESS dodana je podrška za multipleksiranje
* Za TCP veze WireGuarda na stogu gVisor postavljeno je održavanje TCP veze
* Ispravci i poboljšanja

**1**:

* Omogućen je rad funkcije splice sa sustavima za praćenje statistike prometa poput Clash API-ja
* Znatno je smanjena potrošnja memorije za neaktivne veze

**2**:

Poboljšane su performanse i smanjena je potrošnja memorije.

#### 1.3-beta9

* Poboljšano je multipleksiranje **1**
* Ispravci i poboljšanja

*1*:

Dodani su novi protokol za multipleksiranje `h2mux` i opcija multipleksiranja `padding`. Pogledajte odjeljak [Multipleksiranje](/configuration/shared/multiplex/).

#### 1.2.6

* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3-beta8

* Ispravljen je rad TUN stoga `system` na iOS-u
* Ispravljen je nadzor mreže na Androidu i iOS-u
* Ažurirani su protokoli VLESS i XUDP **1**
* Ispravci i poboljšanja

*1*:

Ovo ažuriranje XUDP-a u protokolu VLESS nije kompatibilno s prethodnim verzijama ako je uključen način protoka vision.

#### 1.3-beta7

* HTTP izlazu dodane su opcije `path` i `headers`
* Starijem ulazu Shadowsocks AEAD dodana je podrška za više korisnika
* Ispravci i poboljšanja

#### 1.2.4

* Ispravci i poboljšanja

#### 1.3-beta6

* Ispravljeno je ponovno povezivanje WireGuarda
* Nakon promjene mreže ponavlja se provjera URLTest
* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3-beta5

* Clash API sada je kompatibilan s API-jem Clash.Meta
* Ako je navedeni direktorij `external_ui` za Clash prazan, prema zadanim postavkama preuzima se Yacd-meta
* HTTP izlazu dodane su opcije za putanju i zaglavlja
* Ispravci i poboljšanja

#### 1.3-beta4

* Ispravljene su pogreške

#### 1.3-beta2

* Ako je navedeni direktorij `external_ui` za Clash prazan, preuzima se clash-dashboard
* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.3-beta1

* Dodana je podrška za [obrnuto DNS preslikavanje](/configuration/dns#reverse_mapping)
* Dodana je podrška za [usmjeravanje na sloju L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Dodana je radnja DNS pravila `rewrite_ttl`
* Dodana je podrška za [FakeIP](/configuration/dns/fakeip/) **2**
* Clash API-ju dodana je opcija `store_fakeip`
* Izlazu [WireGuard](/configuration/outbound/wireguard#peers) dodana je podrška za više ravnopravnih čvorova
* Dodano je otkrivanje povratnih petlji

*1*:

Trenutačno se može koristiti za [izravno usmjeravanje veza na WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) ili blokiranje veza na IP sloju.

*2*:

Više informacija potražite u odjeljku [Česta pitanja](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* Predstavljamo naš [novi klijent za Android](/clients/android/)
* Poboljšano je prevođenje odredišnih adresa (NAT) za UDP promet prema domenama
* Ažuriran je protokol Reality
* Ispravljen je izračun TTL-a za DNS odgovore
* Ispravljena je kompatibilnost HTTP prijenosa V2Ray
* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.2.2

* DNS pravila sada prihvaćaju izlaz `any` **1**
* Ispravljene su pogreške i ažurirane ovisnosti

*1*:

Sada možete koristiti pravilo za izlaz `any` za prepoznavanje upita za adrese poslužitelja umjesto da u pravilo `domain` unosite sve domene poslužitelja.

#### 1.2.1

* Ispravljena je pogreška zbog koje je u zahtjevima HTTP prijenosa V2Ray nedostajalo zadano ime računala
* Na macOS-u se pri pokretanju i zatvaranju TUN-a prazni DNS predmemorija
* Ispravljena je kompatibilnost preusmjeravanja DNS prometa putem TUN-a s uslugom systemd-resolved

### 1.2.0

* Ispravljene su pogreške i ažurirane ovisnosti

Važne promjene od verzije 1.1

* Predstavljamo naš [novi klijent za iOS](/clients/apple/)
* Predstavljamo [verziju 2 protokola UDP preko TCP-a](/configuration/shared/udp-over-tcp/)
* TUN ulazu dodane su [opcije platforme](/configuration/inbound/tun#platform)
* Dodan je [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Dodana je podrška za [VLESS poslužitelj](/configuration/inbound/vless/) i [vision](/configuration/outbound/vless#flow)
* Dodana je podrška za [Reality TLS](/configuration/shared/tls/)
* Dodana je [usluga NTP](/configuration/ntp/)
* Dodana je podrška za [DHCP DNS poslužitelj](/configuration/dns/server/)
* SSH-u je dodana podrška za [provjeru ključa računala](/configuration/outbound/ssh/)
* Dodana je stavka DNS pravila [query_type](/configuration/dns/rule/)
* Prijenosu V2Ray dodana je podrška za pričuvni način rada
* Prijenosima V2Ray koji se temelje na HTTP-u dodana je podrška za prilagođene TLS poslužitelje
* Prijenosima V2Ray koji se temelje na HTTP-u dodana je podrška za provjeru ispravnosti rada
* Dodana je podrška za više konfiguracija

#### 1.2-rc1

* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.2-beta10

* Dodana je podrška za više konfiguracija **1**
* Ispravljene su pogreške i ažurirane ovisnosti

*1*:

Sada možete više puta navesti parametar `--config` ili `-c` ili upotrijebiti novi parametar `--config-directory` ili `-C` za učitavanje svih konfiguracijskih datoteka u direktoriju.

Učitane konfiguracijske datoteke razvrstavaju se po nazivu. Ako želite odrediti redoslijed spajanja, dodajte brojčani prefiks nazivu datoteke.

#### 1.1.7

* Poboljšana je stabilnost poslužitelja VMess
* Ispravljena je pogreška zbog koje je `auto_detect_interface` netočno prepoznavao zadano sučelje na Windowsu
* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.2-beta9

* Predstavljamo [verziju 2 protokola UDP preko TCP-a](/configuration/shared/udp-over-tcp/)
* Prijenosima V2Ray koji se temelje na HTTP-u dodana je podrška za provjeru ispravnosti rada
* Uklonjeno je ograničenje duljine polja short_id u konfiguraciji za Reality TLS
* Ispravljene su pogreške i ažurirane ovisnosti

#### 1.2-beta8

* Ažurirane su biblioteke Reality i uTLS
* Ispravljena je pogreška zbog koje je `auto_detect_interface` netočno prepoznavao zadano sučelje na Windowsu

#### 1.2-beta7

* Otklonjen je problem s kompatibilnošću potprotokola vision u VLESS-u i klijenta Xray-core
* Poboljšana je stabilnost poslužitelja VMess

#### 1.2-beta6

* Predstavljamo naš [novi klijent za iOS](/clients/apple/)
* TUN ulazu dodane su [opcije platforme](/configuration/inbound/tun#platform)
* Prijenosima V2Ray koji se temelje na HTTP-u dodana je podrška za prilagođene TLS poslužitelje
* Dodane su naredbe za generiranje
* XUDP je sada prema zadanim postavkama uključen u VLESS-u
* Ažuriran je poslužitelj Reality
* Ažuriran je protokol vision
* Ispravljen je [korisnički tok na poslužitelju VLESS](/configuration/inbound/vless#usersflow)
* Ispravci pogrešaka
* Ažurirane su ovisnosti

#### 1.2-beta5

* Dodana je podrška za [VLESS poslužitelj](/configuration/inbound/vless/) i [vision](/configuration/outbound/vless#flow)
* Dodana je podrška za [Reality TLS](/configuration/shared/tls/)
* Ispravljena je provjera podudaranja privatnih adresa

#### 1.1.6

* Poboljšana je obrada zahtjeva VMess
* Ispravljeno je preusmjeravanje IPv6 prometa na Linuxu
* Ispravljena je provjera podudaranja privatnih adresa u GeoIP-u
* Ispravljeno je raščlanjivanje UDP poruka protokola Hysteria
* Ispravljen je odgovor na zahtjev SOCKS CONNECT
* Kad je uključen prijenos, zaštita zaglavlja VMess sada je isključena
* Ažurirani su broj verzije i početna sol za QUIC v2

#### 1.2-beta4

* Dodana je [usluga NTP](/configuration/ntp/)
* ShadowTLS-u je dodana podrška za više imena poslužitelja i više korisnika
* ShadowTLS-u v3 dodana je podrška za strogi način rada
* ShadowTLS-u v3 dodana je podrška za uTLS

#### 1.2-beta3

* Ažurirani su broj verzije i početna sol za QUIC v2
* Ispravljena je implementacija protokola ShadowTLS v3

#### 1.2-beta2

* Dodan je [protokol ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Prijenosu V2Ray dodana je podrška za pričuvni način rada
* Ispravljeno je raščlanjivanje UDP poruka protokola Hysteria
* Ispravljen je odgovor na zahtjev SOCKS CONNECT
* Kad je uključen prijenos, zaštita zaglavlja VMess sada je isključena

#### 1.2-beta1

* Dodana je podrška za [DHCP DNS poslužitelj](/configuration/dns/server/)
* SSH-u je dodana podrška za [provjeru ključa računala](/configuration/outbound/ssh/)
* Dodana je stavka DNS pravila [query_type](/configuration/dns/rule/)
* Dodan je V2Ray API za [statistiku korisnika](/configuration/experimental/v2ray-api/#statsusers)
* Dodan je novi Clash API za DNS upite
* Poboljšana je obrada zahtjeva VMess
* Ispravljeno je preusmjeravanje IPv6 prometa na Linuxu
* Ispravljena je provjera podudaranja privatnih adresa u GeoIP-u

#### 1.1.5

* Dodana je podrška za Go 1.20
* Ispravljena je zadana vrijednost zastavice DF na ulazu
* Ispravljeno je usmjeravanje prema auth_user na ulazu Naive
* Ispravljeno je zaglavlje gRPC Lite
* Pravila usmjeravanja sada zanemaruju razliku između velikih i malih slova u domenama

#### 1.1.4

* Ispravljen je DNS zapisnik
* Ispravljena je pogreška pri pisanju u već zatvorenu vezu h2
* Ispravljena je izrada UDP prijenosa za DNS iz same IPv6 adrese

#### 1.1.2

* Ispravljena je autentifikacija HTTP proxyja
* Ispravljeno je dohvaćanje korisnika iz paketne veze putem podatkovnog toka
* Ispravljen je TTL DNS odgovora
* Ispravljeno je prepisivanje postavki paketne veze
* Popis iznimaka sistemskog proxyja više se ne prepisuje
* Poboljšan je DNS zapisnik

#### 1.1.1

* Ispravljena je konfiguracija ACME-a
* Ispravljene su paketne veze VMess
* Uklonjeno je prikazivanje pogreške pri postavljanju zastavice DF u biblioteci quic-go

#### 1.1

* Ispravljeno je zatvaranje predmemorije za Clash

Važne promjene od verzije 1.0

* Dodana je podrška za rad s Androidovom uslugom VpnService
* Izlazu WireGuard dodana je podrška za TUN
* Dodan je sistemski TUN stog
* Dodan je filtar komentara u konfiguraciji
* Dodana je opcija kojom zaglavlje protokola PROXY postaje neobavezno
* Dodana je podrška za način rada Clash i trajno spremanje podataka
* Opcijama za odlazne TLS veze dodana je podrška za TLS ECH i uTLS
* Ugrađeni su simple-obfs i v2ray-plugin
* Dodan je izlaz ShadowsocksR
* Dodani su izlaz VLESS i XUDP
* Preskače se čekanje odgovora na TCP rukovanje protokola Hysteria
* Svim ulazima dodana je podrška za V2Ray mux
* Protokolu VMess dodana je podrška za XUDP
* Poboljšano je pisanje u WebSocket veze
* Poboljšano je slanje odgovora putem TProxyja
* Otklonjeno je curenje DNS upita uzrokovano uobičajenim načinom razrješavanja DNS imena u Windowsu pri povezivanju s više mreža
* Dodana je opcija osluškivanja sniff_timeout
* TUN-u je dodana podrška za prilagođene rute
* Dodana je opcija za prilagodbu rezerviranih bajtova WireGuarda
* Polje bind_address razdvojeno je na zasebna polja za IPv4 i IPv6
* Dodana je podrška za ShadowTLS v1 i v2

#### 1.1-rc1

* Ispravljena je TLS konfiguracija za h2 poslužitelj
* Otklonjeno je rušenje pri unosu neispravne metode na višekorisničkom ulazu Shadowsocks
* Ispravljeno je osluškivanje UDP prometa
* Ispravljena je provjera nevaljanih paketa na macOS-u

#### 1.1-beta18

* Poboljšana je zaštita poslužitelja ShadowTLS od aktivnog ispitivanja **1**

**1**:

Uklonjena je opcija `fallback_after`.

#### 1.1-beta17

* Ispravljen je rad poslužitelja ShadowTLS **1**

*1*:

Dodana je opcija [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Dodana je podrška za novi način postavljanja rokova u x/h2
* Ispravljeno je kopiranje putem cjevovoda
* Ispravljeno je dešifriranje paketa xplus
* Ispravljena je provjera podudaranja imena procesa na sustavu macOS Ventura
* Ispravljeno je održavanje veze u protokolu smux
* Ispravljen je međuspremnik za zahtjeve VMess
* Ispravljen je prijenos h2c
* Ispravljen je rad GeoIP-a u Toru
* Ispravljeno je uspostavljanje UDP veze u klijentu za multipleksiranje
* Ispravljena je zadana strategija DNS prijenosa

#### 1.1-beta16

* Poboljšan je poslužitelj ShadowTLS
* Ispravljena je zadana strategija DNS prijenosa
* uTLS je ažuriran na verziju v1.2.0

#### 1.1-beta15

* Dodana je podrška za novi način postavljanja rokova u x/h2
* Ispravljeno je uspostavljanje UDP veze u klijentu za multipleksiranje
* Ispravljen je DNS međuspremnik
* Ispravljeno je ponavljanje DNS upita putem QUIC-a
* Ispravljena je izrada TLS konfiguracije
* Ispravljen je ALPN za WebSocket
* Ispravljen je rad GeoIP-a u Toru

#### 1.1-beta14

* Ulazu Hysteria dodana je podrška za više korisnika **1**
* Standardnom gRPC-u dodana je podrška za prilagođene TLS klijente
* Ispravljeno je održavanje veze u protokolu smux
* Ispravljen je međuspremnik za zahtjeve VMess
* Ispravljeno je ponašanje zadanog lokalnog DNS poslužitelja
* Ispravljen je prijenos h2c

*1*:

Polja `auth` i `auth_str` zamijenjena su poljem `users`.

#### 1.1-beta13

* Izlazu WireGuard dodana je opcija za prilagodbu broja radnih procesa
* Polje bind_address razdvojeno je na zasebna polja za IPv4 i IPv6
* Upravljanje WFP-om premješteno je u strogo usmjeravanje
* Otklonjeno je rušenje pri zatvaranju izlaza WireGuard
* Ispravljena je provjera podudaranja imena procesa na sustavu macOS Ventura
* Ispravljena je migracija QUIC veza (doprinos korisnika @HyNetwork)
* Ispravljena je obrada SNI-ja QUIC klijenta (doprinos korisnika @HyNetwork)

#### 1.1-beta12

* Ispravljena je konfiguracija uTLS-a
* quic-go je ažuriran na verziju v0.30.0
* cloudflare-tls je ažuriran na verziju go1.18.7

#### 1.1-beta11

* Dodana je opcija za prilagodbu rezerviranih bajtova WireGuarda
* Ispravljen je rad protokola ShadowTLS v2
* Ispravljen je DNS prijenos putem h3
* Ispravljeno je kopiranje putem cjevovoda
* Ispravljeno je dešifriranje paketa xplus
* Ispravljen je V2Ray API
* Uklonjeno je prikazivanje pogreške kad mreža nije dostupna
* Poboljšan je lokalni DNS prijenos

#### 1.1-beta10

* Dodana je opcija osluškivanja [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* TUN-u je dodana podrška za [prilagođene rute](/configuration/inbound/tun#inet4_route_address) **1**
* Ispravljen je nadzor sučelja
* Ispravljena je količina prostora rezerviranog za zaglavlja WebSocketa
* Ispravljeno je uTLS rukovanje
* Ispravljen je SSH izlaz
* Ispravljeno je prepoznavanje fragmentirane poruke QUIC ClientHello
* Ispravljena je zastavica DF za protokol Hysteria
* Ispravljeno je prekoračenje kapaciteta u protokolu Naive
* Odredište se provjerava prije uspostave UDP veze
* uTLS je ažuriran na verziju v1.1.5
* tfo-go je ažuriran na verziju v2.0.2
* fsnotify je ažuriran na verziju v1.6.0
* grpc je ažuriran na verziju v1.50.1

*1*:

Na Windowsu je uklonjena opcija `strict_route`.

#### 1.0.6

* Ispravljen je SSH izlaz
* Ispravljeno je prepoznavanje fragmentirane poruke QUIC ClientHello
* Ispravljeno je prekoračenje kapaciteta u protokolu Naive
* Odredište se provjerava prije uspostave UDP veze

#### 1.1-beta9

* Ispravljeno je usmjeravanje na Windowsu **1**
* Dodan je [V2Ray API za statistiku](/configuration/experimental/v2ray-api/)
* Dodana je podrška za ShadowTLS v2 **2**
* Ispravci i poboljšanja

**1**:

* Otklonjeno je curenje DNS upita koje je uzrokovao [uobičajeni način razrješavanja DNS imena pri povezivanju s više mreža](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) na Windowsu
* DNS predmemorija sustava Windows prazni se pri pokretanju i zatvaranju

**2**:

Pogledajte odjeljke [Ulaz ShadowTLS](/configuration/inbound/shadowtls#version) i [Izlaz ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* Otklonjeno je curenje resursa pri zatvaranju
* Poboljšano je pisanje u WebSocket veze
* Poboljšano je slanje odgovora putem TProxyja
* Poboljšana je obrada 4in6
* Ispravljeni su dodaci za Shadowsocks
* Ispravljena je pogreška zbog koje je u prijenosnoj vezi nedostajala izvorna adresa
* Ispravljena je odlazna SOCKS5 veza s potpuno kvalificiranim nazivom domene (FQDN)
* Ispravljeno je čitanje izvorne adrese iz biblioteke grpc-go

#### 1.0.5

* Ispravljena je pogreška zbog koje je u prijenosnoj vezi nedostajala izvorna adresa
* Ispravljena je odlazna SOCKS5 veza s potpuno kvalificiranim nazivom domene (FQDN)
* Ispravljeno je čitanje izvorne adrese iz biblioteke grpc-go

#### 1.1-beta7

* Ulazu VMess dodana je podrška za V2Ray mux i XUDP
* Izlazu VMess dodana je podrška za XUDP
* Zastavica DF sada je prema zadanim postavkama isključena na izlazu direct
* Ispravljene su pogreške u verziji 1.1-beta6

#### 1.1-beta6

* Dodan je [izlaz URLTest](/configuration/outbound/urltest/)
* Ispravljene su pogreške u verziji 1.1-beta5

#### 1.1-beta5

* Naredba version sada ispisuje oznake
* Pozdravna stranica za Clash sada preusmjerava na vanjsko korisničko sučelje
* Za implementaciju protokola ShadowsocksR sada se koristi Clash
* gVisor više nije obavezan **1**
* Obrada DNS-a prebačena je na biblioteku miekg/dns
* Prerađeno je upravljanje vezivanjem adresa
* Ispravljena je izgradnja uz go1.18
* Ispravljena je opcija store-selected za Clash
* Ispravljeno je zatvaranje gRPC veze
* Ispravljena je logika provjere podudaranja pravila za portove
* Ispravljena je vrsta proxyja u Clash API-ju

*1*:

Oznaka za izgradnju `no_gvisor` zamijenjena je oznakom `with_gvisor`.

Zadani TUN stog promijenjen je u system.

#### 1.0.4

* Ispravljeno je zatvaranje gRPC veze
* Ispravljena je logika provjere podudaranja pravila za portove
* Ispravljena je vrsta proxyja u Clash API-ju

#### 1.1-beta4

* Ugrađeni su [dodaci za Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs i v2ray-plugin
* Dodan je [izlaz ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Dodani su [izlaz VLESS i XUDP](/configuration/outbound/vless/)
* Preskače se čekanje odgovora na TCP rukovanje protokola Hysteria
* Ispravljen je rad klijenta SOCKS4
* Ispravljen je ulaz Hysteria
* Ispravljeno je istodobno pisanje

#### 1.0.3

* Ispravljen je rad klijenta SOCKS4
* Ispravljen je ulaz Hysteria
* Ispravljeno je istodobno pisanje

#### 1.1-beta3

* Ispravljena je upotreba prilagođenog TLS klijenta u HTTP/2 klijentu
* Ispravljene su pogreške u verziji 1.1-beta2

#### 1.1-beta2

* Dodana je podrška za način rada Clash i trajno spremanje podataka **1**
* Opcijama za odlazne TLS veze dodana je podrška za TLS ECH i uTLS **2**
* Ispravljen je zahtjev SOCKS4
* Ispravljena je obrada praznog rezultata DNS upita

*1*:

Sada su podržani promjena načina rada putem Clash API-ja i `store-selected`. Pogledajte odjeljak [Eksperimentalne značajke](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) proširenje je TLS-a koje klijentu omogućuje šifriranje prvog dijela poruke ClientHello. Pogledajte odjeljak [TLS#ECH](/configuration/shared/tls/#polja-za-ech-ech-fields).

uTLS je izvedenica biblioteke „crypto/tls“ koja pruža zaštitu od prepoznavanja po otisku poruke ClientHello. Pogledajte odjeljak [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Ispravljen je zahtjev SOCKS4
* Ispravljena je obrada praznog rezultata DNS upita

#### 1.1-beta1

* Dodana je podrška za rad s Androidovom uslugom VpnService **1**
* Izlazu WireGuard dodana je podrška za TUN **2**
* Dodan je sistemski TUN stog **3**
* Dodan je filtar komentara u konfiguraciji **4**
* Dodana je opcija kojom zaglavlje protokola PROXY postaje neobavezno
* Za smux je dodano zatvaranje veze u jednom smjeru
* Zastavica DF sada je prema zadanim postavkama uključena za UDP **5**
* Zadani MTU za TUN postavljen je na 9000
* gVisor je ažuriran na verziju 20220905.0

*1*:

U prethodnim verzijama VPN na Androidu nije radio kad je TUN bio uključen.

Sada su podržani TUN preko VPN-a i VPN preko TUN-a. Pogledajte odjeljak [TUN ulaz](/configuration/inbound/tun#auto_route).

*2*:

U prethodnim izdanjima izlaz WireGuard koristio je virtualno sučelje gVisor slabijih performansi.

Zahvaljujući automatskoj podršci za sučelje sustava sada postiže iste performanse kao wireguard-go.

*3*:

Ne ovisi o gVisoru i u nekim slučajevima pruža bolje performanse.

Kompatibilnost mu je slabija i možda neće biti dostupan u nekim okruženjima.

*4*:

Sada su podržane JSON konfiguracijske datoteke s komentarima.

*5*:

Fragmentacija UDP paketa sada je prema zadanim postavkama blokirana.

I u projektima shadowsocks-libev, shadowsocks-rust i quic-go segmentacija je prema zadanim postavkama isključena.

Pogledajte odjeljke [Polja za uspostavu veze](/configuration/shared/dial#udp_fragment) i [Polja za osluškivanje](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Ispravljena je provjera podudaranja adresa 4in6 u polju ip_cidr
* Ispravljena je pogreška u formatu razine zapisivanja u Clash API-ju
* Ispravljena je pogreška s nepoznatom vrstom proxyja u Clash API-ju

#### 1.0

* Ispravljeno je ponovno povezivanje WireGuarda
* Ispravljen je rad ulaza Naive
* Ispravljena je poruka o pogrešci u formatu JSON-a
* Ispravljena je obrada signala za prekid u protokolu VMess
* Ispravljena je pogreška u podatkovnom toku protokola Hysteria
* Ispravljeno je zatvaranje osluškivača kad obrada protokola proxyproto ne uspije

#### 1.0-rc1

* Ispravljeno je zapisivanje vremenskih oznaka u zapisnik
* Ispravljeno je pisanje nule
* Ispravljena je paralelna uspostava veza na izlazu direct
* Ispravljeno je pisanje UDP paketa u protokolu Trojan
* Ispravljeno je usmjeravanje DNS upita
* Dodana je podrška za atribute u Geositeu
* Ažurirana je dokumentacija za [polja za uspostavu veze](/configuration/shared/dial/)

#### 1.0-beta3

* Dodana je podrška za [ulančane ulaze](/configuration/shared/listen#detour)
* Dodana je stavka pravila process_path
* Dodana je podrška za preusmjeravanje na macOS-u
* Za ShadowTLS dodani su [ulaz](/configuration/inbound/shadowtls/), [izlaz](/configuration/outbound/shadowtls/) i [primjeri](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)
* Ispravljeno je traženje paketa na Androidu za korisnike koji nisu vlasnici uređaja
* Ispravljen je uvjet za provjeru vrste socksaddr
* Ispravljeno je stanje sesije smux
* Prerađena je dokumentacija za ulaze i izlaze
* Manji ispravci

#### 1.0-beta2

* [TUN ulazu](/configuration/inbound/tun#strict_route) dodana je opcija strict_route
* [Izlazu VMess](/configuration/outbound/vmess/#packet_encoding) dodana je podrška za packetaddr
* Dodana je alternativna implementacija gRPC-a s boljim performansama
* Dodana je [slika za Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Ispravljena je promjena odredišta pri prepoznavanju protokola

#### 1.0-beta1

* Prvo izdanje

##### 2022/08/26

* Ispravljeno je usmjeravanje IPv6 prometa na Linuxu
* Ispravljeno je čitanje DNS poruka

##### 2022/08/25

* Kad je TLS uključen, VMess sada koristi zero umjesto auto
* Za Trojan je dodan pričuvni način rada prema ALPN-u
* Poboljšano je pravilo ip_cidr
* Ispravljeno je oblikovanje polja bind_address
* Ispravljen je rad HTTP proxyja s komprimiranim odgovorima
* Ispravljeno je usmjeravanje veza

##### 2022/08/24

* Ispravljeno je popunjavanje u protokolu Naive
* Ispravljena je putanja pretraživanja na Unixu
* Ispravljeno je zatvaranje veza koje nisu dvosmjerne
* Dodana je podrška za ACME EAB
* Ispravljeno je prerano zatvaranje na Windowsu i uvedeno hvatanje svih iznimki
* Prvi prijevod dokumentacije na pojednostavnjeni kineski (zh-CN)

##### 2022/08/23

* Protokolima VMess i Trojan dodana je podrška za [prijenos V2Ray](/configuration/shared/v2ray-transport/)
* Na ulazu Naive dopušteni su nešifrirani HTTP zahtjevi (sada se može koristiti s nginxom)
* Dodana je podrška za protokol PROXY
* Memorija se oslobađa nakon pokretanja
* U HTTP zahtjevima sada se raščlanjuje zaglavlje X-Forward-For
* Dodana je obrada signala SIGHUP

##### 2022/08/22

* Dodana je postavka strategije za svaki [DNS poslužitelj](/configuration/dns/server/)
* Opcijama izlaza dodana je adresa za vezivanje

##### 2022/08/21

* Dodan je [izlaz Tor](/configuration/outbound/tor/)
* Dodan je [SSH izlaz](/configuration/outbound/ssh/)

##### 2022/08/20

* Pokušava se izdvojiti IP adresa iz polja FQDN u strukturi socksaddr
* Ispravljeno je čitanje paketa na Androidu 12
* Ispravljeno je usmjeravanje na nekim uređajima s Androidom
* Poboljšano je traženje procesa na Linuxu
* Ispravljeno je pisanje zahtjeva za autentifikaciju korisničkim imenom i lozinkom u protokolu SOCKS5
* Veze s privatnom odredišnom adresom više se ne vežu uz sučelje
* Dodan je [pričuvni način povezivanja za Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Za protokol Hysteria dodani su [ulaz](/configuration/inbound/hysteria/) i [izlaz](/configuration/outbound/hysteria/)
* Dodan je [izdavatelj TLS certifikata ACME](/configuration/shared/tls/)
* Omogućeno je čitanje konfiguracije sa standardnog ulaza (-c stdin)
* gVisor je ažuriran na verziju 20220815.0

##### 2022/08/18

* Ispravljeno je traženje procesa uz stog lwIP
* Otklonjeno je rušenje poslužitelja Shadowsocks
* Otklonjeno je rušenje TUN-a na Darwinu
* Ispravljeno je pisanje zapisnika u datoteku

##### 2022/08/17

* Poboljšani su asinkroni DNS prijenosi

##### 2022/08/16

* Dodana je stavka ip_version za pravila usmjeravanja i DNS pravila
* Dodan je izlaz [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Usmjeravanju putem [TUN-a](/configuration/inbound/tun/) dodana je podrška za pravila prema UID-u, korisniku Androida i paketu.

##### 2022/08/13

* Ispravljeno je istodobno pisanje u DNS-u

##### 2022/08/12

* Poboljšanja performansi
* Izlazu [SOCKS](/configuration/outbound/socks/) dodana je opcija UoT

##### 2022/08/11

* Izlazu [Shadowsocks](/configuration/outbound/shadowsocks/) dodana je opcija UoT, a svim ulazima podrška za UoT

##### 2022/08/10

* Dodan je ulaz [Naive](/configuration/inbound/naive/) sa svim značajkama
* Ispravljena je opcija zadanog DNS poslužitelja [#9] (doprinos korisnika iKirby)

##### 2022/08/09

Za ranije verzije nema zapisa o promjenama.

[#9]: https://github.com/SagerNet/sing-box/pull/9
