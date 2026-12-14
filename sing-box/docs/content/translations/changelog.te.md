---
title: మార్పుల జాబితా
---

#### 1.15.0-beta.1

* IKEv2 క్లయింట్, సర్వర్‌లకు మద్దతు జోడించబడింది **1**
* ఇతర సర్వర్‌లతో MASQUE క్లయింట్ అనుకూలత మెరుగుపరచబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [IKEv2 క్లయింట్](/configuration/endpoint/ikev2-client/), [IKEv2 సర్వర్](/configuration/endpoint/ikev2-server/) ఎండ్‌పాయింట్‌లు IKEv2/IPsec VPNకు మద్దతు ఇస్తాయి. కొత్త [IKEv2 DNS సర్వర్](/configuration/dns/server/ikev2/) VPN సర్వర్ అందించే DNS సెట్టింగ్‌లను ఉపయోగిస్తుంది.

**2**:

మరిన్ని సర్వర్‌లతో పనిచేసేందుకు [MASQUE క్లయింట్](/configuration/endpoint/masque-client/) ఇప్పుడు స్థిర టన్నెల్ చిరునామాలకు, కొత్త ప్రోటోకాల్ ఎంపికలకు మద్దతు ఇస్తుంది.

#### 1.15.0-alpha.18

* Tailscale ఎండ్‌పాయింట్‌కు మళ్లీ ప్రామాణీకరించే సదుపాయం జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇప్పుడు మీరు లాగ్ అవుట్ చేయకుండానే గ్రాఫికల్ క్లయింట్‌లు, Dashboard లేదా `sing-box api tailscale reauthenticate` ద్వారా [Tailscale](/configuration/endpoint/tailscale/) ఎండ్‌పాయింట్‌ను మళ్లీ ప్రామాణీకరించవచ్చు.

#### 1.14.9

* iOS/tvOS: App Store బిల్డ్‌లలో `tun.loopback_address` తిరస్కరించబడుతుంది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.17

* tailscale v1.106.3కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.8

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.16

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.15

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.14

* go1.25కు మద్దతు నిలిపివేయబడింది **1**
* Linux డెస్క్‌టాప్ క్లయింట్ ప్యాకేజీకి, CLI ప్యాకేజీకి మధ్య వైరుధ్యం సరిచేయబడింది **2**
* quic-go v0.66.0కు అప్‌డేట్ చేయబడింది
* tailscale v1.106.1కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.15.0ను కంపైల్ చేయడానికి కనీసం Go 1.26.11 అవసరం.

**2**:

Linux [డెస్క్‌టాప్ క్లయింట్](/clients/desktop/) (`SFL`) ప్యాకేజీ పేరు `sing-box` నుండి `sfl`కు మారింది. ఇది ఇకపై `/usr/bin/sing-box`ను ఇన్‌స్టాల్ చేయదు. ఇప్పటికే SFL వాడుతున్నవారు కొత్త ప్యాకేజీని ఇన్‌స్టాల్ చేసే ముందు పాత `sing-box` ప్యాకేజీని ఒకసారి తీసివేయాలి (`/var/lib/sing-box-daemon`లోని డీమన్ డేటా అలాగే ఉంటుంది).

#### 1.14.5

* NaiveProxy 154.0.8037.49-2కు అప్‌డేట్ చేయబడింది
* Linux డెస్క్‌టాప్ క్లయింట్ ప్యాకేజీకి, CLI ప్యాకేజీకి మధ్య వైరుధ్యం సరిచేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Linux [డెస్క్‌టాప్ క్లయింట్](/clients/desktop/) (`SFL`) ప్యాకేజీ పేరు `sing-box` నుండి `sfl`కు మారింది. ఇది ఇకపై `/usr/bin/sing-box`ను ఇన్‌స్టాల్ చేయదు. ఇప్పటికే SFL వాడుతున్నవారు కొత్త ప్యాకేజీని ఇన్‌స్టాల్ చేసే ముందు పాత `sing-box` ప్యాకేజీని ఒకసారి తీసివేయాలి (`/var/lib/sing-box-daemon`లోని డీమన్ డేటా అలాగే ఉంటుంది).

#### 1.15.0-alpha.13

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.12

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.11

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.10

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.9

* NaiveProxy 154.0.8037.49-2కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.8

* `dns_server_address`, `dns_search_domain` నియమ అంశాలు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

సిస్టమ్, DHCP లేదా VPN నుండి DNS సర్వర్లు పొందే సర్వర్ చిరునామాలు, శోధన డొమైన్‌లను సరిపోలుస్తుంది.

[రూట్ నియమం](/configuration/route/rule/#dns_server_address), [DNS నియమం](/configuration/dns/rule/#dns_server_address) చూడండి.

#### 1.14.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.7

* MASQUE క్లయింట్, సర్వర్‌లకు మద్దతు జోడించబడింది **1**
* HTTP ప్రాక్సీకి HTTP/2, HTTP/3, UDP మద్దతు జోడించబడింది **2**
* TLSలో పూర్తి సర్టిఫికెట్ పిన్నింగ్‌కు మద్దతు జోడించబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [MASQUE క్లయింట్](/configuration/endpoint/masque-client/), [MASQUE సర్వర్](/configuration/endpoint/masque-server/) ఎండ్‌పాయింట్‌లు HTTP ద్వారా IP ప్రాక్సీ (CONNECT-IP) సదుపాయాన్ని అందిస్తాయి. ఇవి HTTP/1.1, HTTP/2, HTTP/3, చిరునామాల కేటాయింపు, రూట్ ప్రకటనలకు మద్దతు ఇస్తాయి. అంతర్గత నెట్‌వర్క్ స్టాక్‌ను లేదా సిస్టమ్ TUN ఇంటర్‌ఫేస్‌ను ఉపయోగించగలవు.

**2**:

HTTP ప్రాక్సీ అమలును తిరగరాసి HTTP ఇన్‌బౌండ్‌లు, అవుట్‌బౌండ్‌లకు HTTP/2, HTTP/3తో పాటు CONNECT-UDP ద్వారా UDP ప్రాక్సీ సదుపాయం జోడించబడింది.

HTTP అవుట్‌బౌండ్‌లు ఇప్పుడు డిఫాల్ట్‌గా HTTP/2ను వాడతాయి. అవసరమైతే ఆటోమేటిక్‌గా HTTP/1.1కు మారుతాయి. `path` లేదా `Host` హెడర్ వాడే కాన్ఫిగరేషన్‌లు HTTP/1.1నే కొనసాగిస్తాయి. `version` ఎంపికతో HTTP/3ను ప్రారంభించవచ్చు.

“MASQUE VPN” సాధారణంగా CONNECT-IPని సూచిస్తుంది. CONNECT, CONNECT-UDP కలయిక HTTP ప్రాక్సీకి మెరుగుదల మాత్రమే. IETFలో CONNECT-UDP, CONNECT-IPలను కలిపి [MASQUE](https://datatracker.ietf.org/wg/masque/about/) అంటారు. TCP ప్రాక్సీకి వాడే సాంప్రదాయ CONNECT పద్ధతి స్వతహాగా MASQUE ప్రోటోకాల్ కాదు.

[HTTP ఇన్‌బౌండ్](/configuration/inbound/http/), [HTTP అవుట్‌బౌండ్](/configuration/outbound/http/) చూడండి.

**3**:

ప్రస్తుత పబ్లిక్ కీ పిన్నింగ్ ఎంపికలకు తోడుగా కొత్త `certificate_sha256`, `client_certificate_sha256` TLS ఎంపికలు పూర్తి సర్టిఫికెట్ SHA-256 హ్యాష్‌ను పిన్ చేస్తాయి.

[TLS](/configuration/shared/tls/) చూడండి.

#### 1.15.0-alpha.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.5

* Tailcatకు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Tailcat](https://github.com/tailscale/tailcat) అనేది కంట్రోల్ ప్లేన్ లేని Tailscale డేటా ప్లేన్. ఇందులో NAT ట్రావర్సల్‌తో కూడిన పాయింట్-టు-పాయింట్ WireGuard టన్నెల్‌లు DERP ద్వారా ప్రారంభమవుతాయి.

[Tailcat ఇన్‌బౌండ్](/configuration/inbound/tailcat/), [Tailcat అవుట్‌బౌండ్](/configuration/outbound/tailcat/) చూడండి.

కొత్త `verify_client_inbound`, `verify_client_key` ఎంపికలతో DERP సేవ Tailcat క్లయింట్‌లను ధ్రువీకరించగలదు. [DERP సేవ](/configuration/service/derp/#verify_client_inbound) చూడండి.

#### 1.15.0-alpha.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.15.0-alpha.3

* కొత్త TCP/IP స్టాక్‌తో TUN పనితీరు గణనీయంగా మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

1.15.0 నుండి sing-tun సొంత TCP/IP స్టాక్‌ను ఉపయోగిస్తుంది. మునుపటి అన్ని అమలులతో పోలిస్తే గరిష్ఠ పనితీరు, విద్యుత్ సామర్థ్యం, మెమరీ వినియోగం గణనీయంగా మెరుగయ్యాయి. దీన్ని ఉపయోగించడానికి `stack` ఎంపికను తీసివేయండి.

`stack` ఎంపిక వాడకాన్ని నిలిపివేయాలని సూచిస్తున్నాం. ఇది sing-box 1.17.0లో తొలగించబడుతుంది. [మైగ్రేషన్](/migration/#tun-స్టాక్ను-మైగ్రేట్-చేయండి-migrate-tun-stack) చూడండి.

#### 1.15.0-alpha.1

* Android కోసం `auto_redirect` పూర్తిస్థాయిలో అమలు చేయబడింది **1**
* `on_demand` ఎండ్‌పాయింట్ ఎంపిక జోడించబడింది **2**
* కాష్ ఫైల్‌కు రైట్ బఫరింగ్ జోడించబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Androidలో ఇప్పుడు గ్రాఫికల్ క్లయింట్ రూట్ సేవ లేదా రూట్ షెల్ ద్వారా `auto_redirect`కు పూర్తి మద్దతు ఉంది.

[TUN](/configuration/inbound/tun/#auto_redirect) చూడండి.

**2**:

అవసరమైనప్పుడు ఎండ్‌పాయింట్‌ను డిస్‌కనెక్ట్ చేయవచ్చు.

[WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN క్లయింట్](/configuration/endpoint/openvpn-client/#on_demand), [OpenConnect](/configuration/endpoint/openconnect/#on_demand) చూడండి.

**3**:

[కాష్ ఫైల్](/configuration/experimental/cache-file/#buffer_size) చూడండి.

#### 1.14.0

1.13 నుండి ముఖ్యమైన మార్పులు:

* iOS, tvOS క్లయింట్‌లు మళ్లీ [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) లో అందుబాటులో ఉన్నాయి **1**
* OpenVPN క్లయింట్, సర్వర్‌లకు మద్దతు జోడించబడింది **2**
* OpenConnect క్లయింట్‌కు మద్దతు జోడించబడింది **3**
* Snell ప్రోటోకాల్‌కు మద్దతు జోడించబడింది **4**
* L3 ఫార్వార్డింగ్‌కు మద్దతు, bridge అవుట్‌బౌండ్ జోడించబడ్డాయి **5**
* నెట్‌వర్క్ నేమ్‌స్పేస్‌లకు మద్దతు జోడించబడింది **6**
* sing-box API సేవ, Dashboard, రిమోట్ కంట్రోల్ పరిచయం **7**
* `api` ఆదేశం జోడించబడింది **8**
* USB/IP సేవలు జోడించబడ్డాయి **9**
* Hysteria Realm సేవ, Hysteria2 NAT ట్రావర్సల్‌కు మద్దతు జోడించబడ్డాయి **10**
* Hysteria2కు Chrome QUIC ఫింగర్‌ప్రింట్ అనుకరణ, BBR ప్రొఫైల్, యాదృచ్ఛిక హాప్ వ్యవధులు, gecko ట్రాఫిక్ ముసుగు జోడించబడ్డాయి **11**
* `evaluate` DNS నియమ చర్య, ప్రతిస్పందన మ్యాచింగ్ ఫీల్డ్‌లు, DNS ప్రతిస్పందనల సమాంతర మూల్యాంకనం జోడించబడ్డాయి **12**
* `ip_version`, `query_type` ఇప్పుడు అంతర్గత DNS లుకప్‌లకు కూడా వర్తిస్తాయి **13**
* రూల్ సెట్ మ్యాచింగ్‌లో స్పష్టత లేని ప్రవర్తన సరిచేయబడింది **14**
* ఆప్టిమిస్టిక్ DNS కాష్ జోడించబడింది **15**
* DNS క్వెరీ టైమ్‌అవుట్ ఎంపికలు జోడించబడ్డాయి **16**
* mDNS సర్వర్, `preferred_by` DNS నియమ అంశం జోడించబడ్డాయి **17**
* `source_mac_address`, `source_hostname` నియమ అంశాలు జోడించబడ్డాయి **18**
* TUN DNS మోడ్‌ను అనుకూలీకరించవచ్చు. డిఫాల్ట్‌గా ఇంటర్‌ఫేస్ DNSను హైజాక్ చేస్తుంది **19**
* కొత్త UDP NAT ఎంపికలు జోడించబడ్డాయి **20**
* ప్రీ-మ్యాచ్‌కు `sniff` మద్దతు జోడించబడింది **21**
* HTTP క్లయింట్ ఏకీకరించబడింది **22**
* HTTP/2, QUIC పారామితులు ఏకీకరించబడ్డాయి **23**
* సర్టిఫికెట్ ప్రొవైడర్ వ్యవస్థను ఉపయోగించేలా ACME అమలు పునర్వ్యవస్థీకరించబడింది **24**
* Cloudflare Origin CA, Tailscale సర్టిఫికెట్ ప్రొవైడర్లు జోడించబడ్డాయి **25**
* TLS స్పూఫింగ్ జోడించబడింది **26**
* Windows, Apple TLS ఇంజిన్‌లు, Apple HTTP ఇంజిన్ జోడించబడ్డాయి **27**
* Tailscale SSH సర్వర్, Taildropకు మద్దతు జోడించబడ్డాయి **28**
* JSON Schemaకు మద్దతు జోడించబడింది **29**
* రూల్ సెట్‌లకు బహుళ ట్యాగ్‌లు, `initial_path`కు మద్దతు జోడించబడింది **30**
* రూట్, DNS, హెడ్‌లెస్ నియమాలకు `package_name_regex` అంశం జోడించబడింది
* `query_client_subnet`, `query_dnssec` DNS నియమ అంశాలు, `remove_client_subnet` DNS నియమ చర్య ఎంపిక జోడించబడ్డాయి
* SSH అవుట్‌బౌండ్‌కు సైఫర్, MAC, కీ మార్పిడి అల్గారిథమ్ ఎంపికలు జోడించబడ్డాయి
* cloudflared ఇన్‌బౌండ్ జోడించబడింది
* `include_mac_address`, `exclude_mac_address` TUN ఎంపికలు జోడించబడ్డాయి
* `handshake_timeout` TLS ఎంపిక జోడించబడింది
* Tailscaleకు `listen_port`, `accept_search_domain` ఎంపికలు జోడించబడ్డాయి
* ఫార్మాటింగ్ చేసినా వ్యాఖ్యలు అలాగే ఉంటాయి
* ముందుగా అంగీకరించినట్లుగా [ఉపసంహరణకు గుర్తించిన ఫీచర్లు](/deprecated/) తొలగించబడ్డాయి
* Windows, Linux కోసం [sing-box for Desktop](/clients/desktop/) పరిచయం **31**
* జైల్‌బ్రేక్ చేసిన iOS కోసం విడుదల జోడించబడింది **32**
* Apple/Android/డెస్క్‌టాప్: JSON ఎడిటర్‌లో ఆటోకంప్లీట్, విద్యుత్ వినియోగ నివేదిక, ఎగుమతి చేసే నివేదికలకు ఎన్‌క్రిప్షన్, అప్‌డేటర్ మెరుగుదలలు జోడించబడ్డాయి
* Linux ప్యాకేజీలు, Docker కోసం beta, testing, oldstable విడుదల ఛానెల్‌లు జోడించబడ్డాయి **33**
* go1.24కు మద్దతు నిలిపివేయబడింది **34**
* quic-go v0.61.0కు అప్‌డేట్ చేయబడింది
* gVisor 20260727.0కు అప్‌డేట్ చేయబడింది
* Tailscale v1.102.1కు అప్‌డేట్ చేయబడింది
* uTLS v1.8.7కు అప్‌డేట్ చేయబడింది
* NaiveProxy v150.0.7871.63-2కు అప్‌డేట్ చేయబడింది

**1**:

Apple ప్లాట్‌ఫామ్ క్లయింట్‌లు కొత్త Apple డెవలపర్ ఖాతాకు మారాయి. iOS, tvOS క్లయింట్‌లు మళ్లీ App Storeలో sing-box MT పేరుతో అందుబాటులో ఉన్నాయి. గత App Store వెర్షన్ (sing-box VT) వినియోగదారులు కొత్త అప్లికేషన్‌ను ఇన్‌స్టాల్ చేయాలి.

అనుమతులపై పరిమితుల కారణంగా SFM ఇకపై macOS App Storeలో అందుబాటులో ఉండదు. బదులుగా [స్టాండ్‌అలోన్ వెర్షన్](/clients/apple/#డౌన్లోడ్-macos-స్వతంత్ర-వెర్షన్) వాడండి. మునుపటి అప్లికేషన్ నుండి ప్రొఫైల్‌లు, సెట్టింగ్‌లు ఆటోమేటిక్‌గా బదిలీ కావు. [మైగ్రేషన్](/migration/#macos-స్టాండ్అలోన్-క్లయింట్-డేటాను-మైగ్రేట్-చేయండి-migrate-the-macos-standalone-client-data) చూడండి.

**2**:

కొత్త [OpenVPN క్లయింట్](/configuration/endpoint/openvpn-client/), [OpenVPN సర్వర్](/configuration/endpoint/openvpn-server/) ఎండ్‌పాయింట్‌లు ప్రామాణిక OpenVPN క్లయింట్‌లు, సర్వర్‌లతో పనిచేస్తాయి. స్టాటిక్-కీ మోడ్, పాత సైఫర్‌లు, డైజెస్ట్‌లు, OpenVPNకు అనుకూలమైన సర్టిఫికెట్ తనిఖీలతో పాటు టన్నెల్ చిరునామాలు, MSS గణన, రీప్లే విండోలు, టైమర్లు, TLS పునఃచర్చకు ఎంపికలు అందుబాటులో ఉన్నాయి. కొత్త [OpenVPN DNS సర్వర్](/configuration/dns/server/openvpn/) OpenVPN సర్వర్లు పంపే DNS ఎంపికలను ఉపయోగిస్తుంది. sing-box గ్రాఫికల్ క్లయింట్‌లు, [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ద్వారా ఇంటరాక్టివ్ క్లయింట్ ప్రామాణీకరణ అందుబాటులో ఉంది.

**3**:

కొత్త [OpenConnect క్లయింట్](/configuration/endpoint/openconnect/) ఎండ్‌పాయింట్ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure, Juniper Network Connect VPN సర్వర్‌లకు మద్దతు ఇస్తుంది. AnyConnect కోసం SSO (సింగిల్ సైన్-ఆన్), ప్రస్తుత ప్రామాణీకరణ సెషన్‌లు, OIDC Bearer ప్రామాణీకరణ, AnyConnect కంప్రెషన్, [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ద్వారా Fortinet హోస్ట్ తనిఖీ అందుబాటులో ఉన్నాయి. కొత్త [OpenConnect DNS సర్వర్](/configuration/dns/server/openconnect/) సర్వర్ పంపే స్ప్లిట్-DNS రిజల్వర్లను ఉపయోగిస్తుంది. sing-box గ్రాఫికల్ క్లయింట్‌లు, [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ద్వారా ఇంటరాక్టివ్ ప్రామాణీకరణ అందుబాటులో ఉంది.

**4**:

సోర్స్ కోడ్‌ను బహిర్గతం చేయకుండా, విస్తృత వినియోగాన్ని అరికడితే [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)ను గోప్యంగా ఉంచవచ్చని Surge భావిస్తోంది. అయితే 2026లో ఇది ఇప్పటికే అసాధ్యం. పూర్తి TCP ప్రవర్తనను నిలిపి ఉంచే మల్టీప్లెక్సింగ్, ట్రాఫిక్ లక్షణాల్లో వైవిధ్యం వంటి ప్రయోజనాలు ఇతర యాదృచ్ఛిక ట్రాఫిక్ ప్రోటోకాల్‌ల కంటే Snellకు ఇప్పటికీ ఉన్నాయి. అందుకే మళ్లీ మొదటి నుంచి కొత్తదాన్ని రూపొందించకుండా [దీనినే Goలో అమలు చేశాం](https://github.com/SagerNet/sing-snell). v5 QUIC ప్రాక్సీ మినహా అన్ని ఫీచర్లు ఉన్నాయి. ప్రవర్తన అధికారిక అమలుకు వీలైనంత దగ్గరగా, పనితీరు కనీసం దానికి సమానంగా ఉంటాయి.

[Snell ఇన్‌బౌండ్](/configuration/inbound/snell/), [Snell అవుట్‌బౌండ్](/configuration/outbound/snell/) చూడండి.

**5**:

sing-box 1.13.0లో ప్రవేశపెట్టిన ICMP ప్రాక్సీ మద్దతును విస్తరించి, ఇప్పుడు L3 ఇన్‌బౌండ్‌ల (TUN, WireGuard, Tailscale) నుండి TCP, UDP ట్రాఫిక్‌ను L3 నుండి L4కు మార్చకుండానే నేరుగా L3 స్థాయిలో WireGuard, Tailscale ఎండ్‌పాయింట్‌లకు పంపవచ్చు.

కొత్త [`bridge`](/configuration/outbound/bridge/) అవుట్‌బౌండ్ L3 స్థాయిలో `direct`కు సమానం. ఇది TUN లేదా ఇతర L3 ఎండ్‌పాయింట్‌ల నుండి L3 ట్రాఫిక్‌ను (TCP, UDP, ICMP) నేరుగా నెట్‌వర్క్ ఇంటర్‌ఫేస్ ద్వారా బయటకు పంపుతుంది. దీనికి ప్రత్యేక అనుమతులు అవసరం. Linux, macOS, Windows (WinDivert ద్వారా), రూట్ చేసిన Android, జైల్‌బ్రేక్ చేసిన iOSలో మద్దతు ఉంది. [`preferred_by`](/configuration/route/rule/#preferred_by) రూట్ నియమ అంశంతోనూ పనిచేస్తుంది.

[ప్రీ-మ్యాచ్](/configuration/shared/pre-match/) చూడండి.

**6**:

కొత్త [`network_namespaces`](/configuration/network-namespace/) ఎంపిక ఇన్‌బౌండ్‌లు, అవుట్‌బౌండ్‌ల కోసం Linux నెట్‌వర్క్ నేమ్‌స్పేస్‌లను నిర్వచిస్తుంది. కొత్త TUN [`netns`](/configuration/inbound/tun/#netns) ఫీల్డ్‌లో, ప్రస్తుత [లిజెన్](/configuration/shared/listen/#netns), [డయల్](/configuration/shared/dial/#netns) `netns` ఫీల్డ్‌లలో ట్యాగ్ ద్వారా వీటిని సూచిస్తారు.

[`unshare`](/configuration/network-namespace/unshare/) రకం ప్రారంభంలోనే రూట్ అనుమతులు లేకుండా నేమ్‌స్పేస్‌ను సృష్టిస్తుంది. రూట్‌గా అమలు కాని sing-box కూడా నేమ్‌స్పేస్‌లో TUNను (`auto_route`, `auto_redirect`తో సహా) అందించగలదు. `nsenter`తో ఆ నేమ్‌స్పేస్‌లోకి ప్రవేశించవచ్చు.

**7**:

కొత్త [sing-box API సేవ](/configuration/service/api/) అమలవుతున్న sing-box ఇన్‌స్టాన్స్‌ను పర్యవేక్షించి నియంత్రించే gRPC సర్వర్. స్థానికంగా గ్రాఫికల్ క్లయింట్‌లు వాడే ఇంటర్‌ఫేస్‌నే ఇది అందిస్తుంది. సేవ స్థితి, లాగ్‌లు, అవుట్‌బౌండ్ గ్రూప్‌లు (ఎంపిక, URL పరీక్షలు), Clash మోడ్, కనెక్షన్ ట్రాకింగ్‌తో పాటు నెట్‌వర్క్ నాణ్యత పరీక్షలు, STUN పరీక్షలు, Tailscale కార్యకలాపాల వంటి సాధనాలు ఉంటాయి. [`dashboard`](/configuration/service/api/#dashboard) ఎంపికతో [sing-box-dashboard](/configuration/service/api/#dashboard)ను డౌన్‌లోడ్ చేసి, అప్‌డేట్ చేసి, నేరుగా తన లిజెనర్ ద్వారా అందించగలదు.

API సేవ అమలవుతున్న రిమోట్ sing-box ఇన్‌స్టాన్స్‌లను గ్రాఫికల్ క్లయింట్‌లు నియంత్రించగలవు. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ఈ API సేవ కోసం రూపొందించిన కొత్త వెబ్ క్లయింట్. దీని వినియోగ అనుభవం దాదాపు గ్రాఫికల్ క్లయింట్‌ల మాదిరే ఉంటుంది. పబ్లిక్ ఇన్‌స్టాన్స్ <http://sing-box-dashboard.sagernet.org> వద్ద అందుబాటులో ఉంది (షార్ట్‌కట్: dash.sing-box.app).

**8**:

కొత్త `sing-box api` ఆదేశం [API సేవ](/configuration/service/api/) కోసం CLI క్లయింట్‌గా పనిచేస్తుంది. గ్రాఫికల్ క్లయింట్‌లలో, Dashboardలో ఉన్న కార్యకలాపాలన్నీ దీనిలోనూ అందుబాటులో ఉంటాయి.

**9**:

కొత్త [USB/IP సర్వర్](/configuration/service/usbip-server/), [USB/IP క్లయింట్](/configuration/service/usbip-client/) సేవలు [USB/IP](https://usbip.sourceforge.net/) ప్రోటోకాల్ ద్వారా USB పరికరాలను ఎగుమతి, దిగుమతి చేస్తాయి. వీటి ఆధారమైన [sing-usbip](https://github.com/SagerNet/sing-usbip) ప్రామాణిక USB/IPతో అనుకూలతను కొనసాగిస్తూనే హాట్‌ప్లగ్‌కు మద్దతు ఇస్తుంది. కాన్ఫిగరేషన్‌లో ఎంచుకున్న స్థానిక పరికరాలను (`provider: default`) Linux, Windows, macOSలో CLI ద్వారా ఎగుమతి చేయడానికి ఉన్నత అనుమతులు అవసరం (macOSలో అదనంగా CGO బిల్డ్ అవసరం, System Integrity Protectionను నిలిపివేయాలి). `provider: dynamic` వాడితే గ్రాఫికల్ క్లయింట్‌లు లేదా [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) రన్‌టైమ్‌లో API సేవ ద్వారా పరికరాలను అందిస్తాయి.

**10**:

కొత్త [Hysteria Realm సేవ](/configuration/service/hysteria-realm/) Hysteria2 NAT ట్రావర్సల్ కోసం క్లయింట్‌లు, సర్వర్‌లను కలుపుతుంది. NAT వెనుక ఉన్న Hysteria2 సర్వర్లు కొత్త [`realm`](/configuration/inbound/hysteria2/#realm) ఇన్‌బౌండ్ ఫీల్డ్ ద్వారా realmలో నమోదు చేసుకుంటాయి. క్లయింట్‌లు కొత్త [`realm`](/configuration/outbound/hysteria2/#realm) అవుట్‌బౌండ్ ఫీల్డ్‌తో realm ద్వారా వాటికి కనెక్ట్ అవుతాయి. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) realm కనెక్షన్‌లను ఒకే IP వెర్షన్‌కు పరిమితం చేస్తుంది. [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) స్థానిక గేట్‌వేపై UPnP లేదా NAT-PMP ద్వారా UDP పోర్ట్ మ్యాపింగ్‌ను నిర్వహిస్తుంది.

**11**:

Hysteria2 క్లయింట్ కనెక్షన్‌లు ఇప్పుడు డిఫాల్ట్‌గా Chrome QUIC హ్యాండ్‌షేక్‌ను అనుకరిస్తాయి. దీంతో హ్యాండ్‌షేక్ ఫింగర్‌ప్రింట్ ద్వారా ట్రాఫిక్‌ను గుర్తించడం కష్టమవుతుంది. Chrome, Ed25519 మద్దతును ప్రకటించదు కాబట్టి Ed25519 సర్టిఫికెట్‌లను వాడే సర్వర్‌లతో హ్యాండ్‌షేక్ విఫలమవుతుంది. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) చూడండి.

అలాగే [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max)తో పాటు `salamander`కు అదనంగా కొత్త QUIC ట్రాఫిక్ ముసుగు రకం `gecko` జోడించబడింది. ఇందులో [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size), [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size)లను కాన్ఫిగర్ చేయవచ్చు.

**12**:

ప్రతిస్పందన మ్యాచింగ్ ఫీల్డ్‌లు ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), [`response_extra`](/configuration/dns/rule/#response_extra)) మూల్యాంకనం చేసిన DNS ప్రతిస్పందనను సరిపోలుస్తాయి. కొత్త [`match_response`](/configuration/dns/rule/#match_response) ఫీల్డ్ వీటిని నియంత్రిస్తుంది. మునుపటి [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS నియమ చర్య వీటికి విలువలు అందిస్తుంది. [`respond`](/configuration/dns/rule_action/#respond) చర్యతో ఆ ప్రతిస్పందనను నేరుగా తిరిగి ఇవ్వవచ్చు.

`evaluate` ప్రతి ప్రతిస్పందనకు `tag` కేటాయించగలదు. దీంతో మూల్యాంకనం చేసిన అనేక ప్రతిస్పందనలను ఒకేసారి ఉంచి ట్యాగ్ గల `match_response` నియమాలతో ఎంచుకోవచ్చు. కొత్త [`race`](/configuration/dns/rule_action/#race) ఫీల్డ్‌తో ప్రతిస్పందనపై ఆధారపడే నియమాలు సమాంతరంగా పోటీపడతాయి. మొదట సరిపోలిన నియమం అమలై మిగిలిన క్వెరీలు రద్దవుతాయి. పోటీలోని నియమాల ఫలితం రాకముందే `speculative` ఎంపిక `evaluate`, `route` క్వెరీలను ప్రారంభించగలదు.

దీంతో DNS నియమాల్లో పాత చిరునామా ఫిల్టర్ ఫీల్డ్‌లు (`match_response` లేకుండా `ip_cidr`, `ip_is_private`), పాత `strategy` DNS నియమ చర్య ఎంపిక, పాత `rule_set_ip_cidr_accept_empty` DNS నియమ అంశం ఉపసంహరణకు గుర్తించబడ్డాయి. ఈ మూడూ sing-box 1.16.0లో తొలగించబడతాయి. [మైగ్రేషన్](/migration/#అడ్రస్-ఫిల్టర్-ఫీల్డ్లను-ప్రతిస్పందన-సరిపోలికకు-మైగ్రేట్-చేయండి-migrate-address-filter-fields-to-response-matching) చూడండి.

**13**:

DNS నియమాల్లో `ip_version`, `query_type`తో పాటు అవి సూచించే రూల్ సెట్‌లలో `query_type` కూడా ఇప్పుడు ప్రతి DNS నియమ మూల్యాంకనంలో వర్తిస్తాయి. నిర్దిష్ట DNS సర్వర్‌ను లక్ష్యంగా చేసుకోని అంతర్గత డొమైన్ రిజల్యూషన్‌ల మ్యాచింగ్‌కు కూడా ఇవి వర్తిస్తాయి (ఉదా. `server` సెట్ చేయని `resolve` రూట్ నియమ చర్య). ఒకే DNS కాన్ఫిగరేషన్‌లో ఈ ఫీల్డ్‌లతో పాటు **12**లో పేర్కొన్న పాత DNS ఫీల్డ్‌లను వాడితే ఇకపై మద్దతు ఉండదు. ప్రారంభంలోనే ఆ కాన్ఫిగరేషన్ తిరస్కరించబడుతుంది. [మైగ్రేషన్](/migration/#dns-నియమాలలో-ip_version-మరియు-query_type-ప్రవర్తన-మార్పులు-ip_version-and-query_type-behavior-changes-in-dns-rules) చూడండి.

**14**:

రూల్ సెట్ మ్యాచింగ్‌ను ఎప్పటినుంచో విలీన మ్యాచింగ్‌గా వర్ణించాం. రూల్ సెట్‌లోని నియమాల ఫీల్డ్‌లు దాన్ని సూచించే నియమంలో విలీనమైనట్లు పరిగణిస్తాం. అయితే రూల్ సెట్‌లో `invert` లేని ఒకే ఒక `default` నియమం ఉన్నప్పుడే ఈ వివరణ సహజంగా అర్థమవుతుంది. ఇకపై విలీన మ్యాచింగ్ ఈ సందర్భానికే పరిమితం. మిగతా రూల్ సెట్‌లను `other field`గా సరిపోలుస్తాం. వాటిలో ఏ నియమం స్వతంత్రంగా సరిపోలినా అది సరిపోలినట్లే. సరిచేసిన సందర్భాల్లో మునుపటి ప్రవర్తనకు స్పష్టమైన నిర్వచనం లేదు, ఊహించడానికి, అర్థం చేసుకోవడానికి కష్టంగా ఉండేది. అందుకే ఇది అనుకూలతను దెబ్బతీసే మార్పుగా భావించడంలేదు. రచయితకే ఎందుకు పనిచేశాయో తెలియని కాన్ఫిగరేషన్‌లు దీనికి మినహాయింపు.

**15**:

ఆప్టిమిస్టిక్ DNS కాష్ గడువు ముగిసిన ప్రతిస్పందనను వెంటనే తిరిగి ఇస్తూ నేపథ్యంలో రిఫ్రెష్ చేస్తుంది. దీంతో మళ్లీ వచ్చే క్వెరీల్లో సుదీర్ఘ ఆలస్యాలు తగ్గుతాయి. DNS ఎంపికల్లో [`optimistic`](/configuration/dns/#optimistic) ద్వారా దీన్ని ప్రారంభించవచ్చు. కొత్త [`store_dns`](/configuration/experimental/cache-file/#store_dns) కాష్ ఫైల్ ఎంపికతో పునఃప్రారంభాల మధ్య కూడా నిల్వ చేయవచ్చు. DNS నియమ చర్యల్లో, `resolve` రూట్ నియమ చర్యలో ప్రతి క్వెరీకి [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ఫీల్డ్ కూడా అందుబాటులో ఉంది.

దీంతో `independent_cache` DNS ఎంపిక, `store_rdrc` కాష్ ఫైల్ ఎంపిక (దీని స్థానంలో `store_dns` వచ్చింది) ఉపసంహరణకు గుర్తించబడ్డాయి. రెండూ sing-box 1.16.0లో తొలగించబడతాయి. [మైగ్రేషన్](/migration/#స్వతంత్ర-dns-క్యాష్ను-మైగ్రేట్-చేయండి-migrate-independent-dns-cache) చూడండి.

**16**:

[`dns.timeout`](/configuration/dns/#timeout) జోడించబడింది. [DNS నియమ చర్య](/configuration/dns/rule_action/#timeout), [`resolve` రూట్ నియమ చర్య](/configuration/route/rule_action/#timeout) ద్వారా ప్రతి క్వెరీకి దీన్ని మార్చవచ్చు. [`domain_resolver`](/configuration/shared/dial/#domain_resolver)కు `timeout` ఫీల్డ్ కూడా జోడించబడింది.

**17**:

కొత్త [mDNS DNS సర్వర్](/configuration/dns/server/mdns/) స్థానిక నెట్‌వర్క్‌లో మల్టీకాస్ట్ ద్వారా క్వెరీలు పంపుతుంది. డిఫాల్ట్ [స్థానిక DNS సర్వర్](/configuration/dns/server/local/) ఇప్పుడు `*.local.`, IPv4/IPv6 లింక్-లోకల్ రివర్స్ జోన్‌లను కూడా రిజాల్వ్ చేస్తుంది. కొత్త [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ఎంపిక [పొరుగు రిజల్వర్](/configuration/shared/neighbor/) నుండి ఒకే లేబుల్ గల హోస్ట్‌లకు సమాధానాలు ఇస్తుంది.

కొత్త [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS నియమ అంశం జాబితాలోని DNS సర్వర్లు ప్రాధాన్యమిచ్చే డొమైన్ పేర్లను సరిపోలుస్తుంది. మద్దతు ఉన్న సర్వర్ రకాలు `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect`, `resolved`.

**18**:

[పొరుగు పరికరాల రిజల్యూషన్](/configuration/shared/neighbor/) ద్వారా MAC చిరునామా, హోస్ట్ పేరు ఆధారంగా LAN పరికరాలను సరిపోల్చే కొత్త నియమ అంశాలు. Linux, macOSలో, అలాగే Android, macOS గ్రాఫికల్ క్లయింట్‌లలో మద్దతు ఉంది.

[రూట్ నియమం](/configuration/route/rule/#source_mac_address), [DNS నియమం](/configuration/dns/rule/#source_mac_address) చూడండి.

**19**:

TUN ఇన్‌బౌండ్‌కు [`dns_mode`](/configuration/inbound/tun/#dns_mode), [`dns_address`](/configuration/inbound/tun/#dns_address) జోడించబడ్డాయి. డిఫాల్ట్ `hijack` మోడ్ ఇప్పుడు ప్లాట్‌ఫామ్ స్వంత ఇంటర్‌ఫేస్ DNSను సెట్ చేస్తుంది (Linuxలో `systemd-resolved`, Windows, Appleలో ప్రతి ఇంటర్‌ఫేస్‌కు DNS). ప్లాట్‌ఫామ్ స్థాయిలో DNS హైజాకింగ్‌ను కూడా ఏర్పాటు చేస్తుంది (Linuxలో `iproute2` నియమం, `auto_redirect` ప్రారంభిస్తే nftables DNAT, Windowsలో `strict_route` ప్రారంభిస్తే WFP ఫిల్టర్లు).

**20**:

కొత్త [UDP NAT](/configuration/shared/udp-nat/) ఫీల్డ్‌లు [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering), [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) ద్వారా TUN, TProxy ఇన్‌బౌండ్‌లు, WireGuard ఎండ్‌పాయింట్ కోసం NAT మ్యాపింగ్, ఫిల్టరింగ్ ప్రవర్తన, గరిష్ఠ UDP NAT సెషన్‌ల సంఖ్యను కాన్ఫిగర్ చేయవచ్చు.

**21**:

`sniff` చర్య ఇప్పుడు UDP కనెక్షన్‌ల ప్రీ-మ్యాచ్‌లో పనిచేస్తుంది.

[ప్రీ-మ్యాచ్](/configuration/shared/pre-match/#sniff) చూడండి.

**22**:

కొత్త ఉన్నత స్థాయి [`http_clients`](/configuration/shared/http-client/) ఎంపిక పునర్వినియోగించదగిన HTTP క్లయింట్‌లను నిర్వచిస్తుంది (ఇంజిన్, వెర్షన్, డయలర్, TLS, HTTP/2, QUIC పారామితులు). బయటకు HTTP అభ్యర్థనలు పంపే భాగాలు అంటే రిమోట్ రూల్ సెట్‌లు, ACME, Cloudflare Origin CA సర్టిఫికెట్ ప్రొవైడర్లు, DERP `verify_client_url` ఇప్పుడు ఇన్‌లైన్ HTTP క్లయింట్ ఆబ్జెక్ట్‌ను లేదా `http_clients` ఎంట్రీ ట్యాగ్‌ను అంగీకరిస్తాయి. ఇవి గతంలో ప్రతి భాగంలో ఉండే డయల్, TLS ఫీల్డ్‌ల స్థానంలో వచ్చాయి.

రిమోట్ రూల్ సెట్‌లకు డిఫాల్ట్ క్లయింట్‌ను [`route.default_http_client`](/configuration/route/#default_http_client) ఎంచుకుంటుంది. పాత ఫాల్‌బ్యాక్ (`http_clients` పూర్తిగా ఖాళీగా ఉంటే డిఫాల్ట్ అవుట్‌బౌండ్‌ను వాడటం) ఉపసంహరణకు గుర్తించబడింది. పాత `download_detour` రిమోట్ రూల్ సెట్ ఎంపికతో పాటు ఇది కూడా sing-box 1.16.0లో తొలగించబడుతుంది.

**23**:

QUIC ఆధారిత అవుట్‌బౌండ్‌లు ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)), HTTP/2 లేదా HTTP/3 వాడే HTTP క్లయింట్‌లు ఇప్పుడు [HTTP/2](/configuration/shared/http2/), [QUIC](/configuration/shared/quic/) పారామితులను ఉమ్మడిగా వాడతాయి.

దీంతో Hysteria v1 ట్యూనింగ్ ఫీల్డ్‌లు `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client`, `disable_mtu_discovery` ఉపసంహరణకు గుర్తించబడ్డాయి. ఇవి sing-box 1.16.0లో తొలగించబడతాయి.

**24**:

TLSలోని ఇన్‌లైన్ ACME ఎంపికలు ఉపసంహరణకు గుర్తించబడ్డాయి. వాటి స్థానంలో కొత్త [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS ఫీల్డ్ ద్వారా సూచించే [సర్టిఫికెట్ ప్రొవైడర్](/configuration/shared/tls/#certificate_provider) వ్యవస్థ వచ్చింది. [ACME](/configuration/shared/certificate-provider/acme/) ప్రొవైడర్‌కు `account_key`, `key_type`, `profile` (IP చిరునామా సర్టిఫికెట్‌లతో సహా), `http_client` ఎంపికలు, [DNS-01 ఛాలెంజ్](/configuration/shared/dns01_challenge/) ప్రొవైడర్లకు `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers`, `override_domain` ఎంపికలు జోడించబడ్డాయి. [మైగ్రేషన్](/migration/#ఇన్లైన్-acme-ను-సర్టిఫికెట్-ప్రొవైడర్కు-మైగ్రేట్-చేయండి-migrate-inline-acme-to-certificate-provider) చూడండి.

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/), [Tailscale](/configuration/shared/certificate-provider/tailscale/) చూడండి.

**26**:

అవుట్‌బౌండ్ TLSకు [`spoof`](/configuration/shared/tls/#spoof), [`spoof_method`](/configuration/shared/tls/#spoof_method) ఫీల్డ్‌లు, రూట్ నియమ చర్యకు [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ఫీల్డ్‌లు జోడించబడ్డాయి. ప్రారంభిస్తే, SNI ఫిల్టర్ చేసే మధ్యవర్తి పరికరాలను తప్పుదారి పట్టించడానికి నిజమైన హ్యాండ్‌షేక్‌కు ముందు అనుమతి జాబితాలోని SNIతో నకిలీ ClientHello పంపబడుతుంది. Linux, macOSలో `CAP_NET_RAW` + `CAP_NET_ADMIN` లేదా రూట్, Windowsలో Administrator అనుమతులు అవసరం (ARM64కు మద్దతు లేదు).

**27**:

Windows బిల్డ్ 17763 లేదా తర్వాతి వెర్షన్‌లలో అవుట్‌బౌండ్ TLS [`engine`](/configuration/shared/tls/#engine) కోసం కొత్త `windows` విలువ SSPI ద్వారా Schannelను ఉపయోగించి TLS హ్యాండ్‌షేక్ జరుపుతుంది.

అవుట్‌బౌండ్ TLS `engine` కోసం కొత్త `apple` విలువ TLS హ్యాండ్‌షేక్‌ను `Network.framework` ద్వారా జరుపుతుంది. కొత్త `apple` [HTTP క్లయింట్ `engine`](/configuration/shared/http-client/#engine) HTTP అభ్యర్థనలను `NSURLSession` ద్వారా పంపుతుంది.

**28**:

కొత్త [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ఫీల్డ్ tailnet పోర్ట్ 22పై Tailscale SSH సర్వర్‌ను నడుపుతుంది. Tailscale అడ్మిన్ కన్సోల్‌లోని SSH ACL యాక్సెస్‌ను నియంత్రిస్తుంది.

[Tailscale](/configuration/endpoint/tailscale/) ఎండ్‌పాయింట్‌లు ఇప్పుడు [Taildrop](https://tailscale.com/kb/1106/taildrop)కు కూడా మద్దతు ఇస్తాయి. అందుకున్న ఫైల్‌లు [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)లో పేర్కొన్న డైరెక్టరీలో నిల్వ అవుతాయి. గ్రాఫికల్ క్లయింట్‌లు, Dashboard లేదా `sing-box api` ఆదేశం ద్వారా ఫైల్‌లను పంపవచ్చు, నిర్వహించవచ్చు.

**29**:

sing-box ఇప్పుడు తన కాన్ఫిగరేషన్ కోసం [JSON Schema](/configuration/schema/) అందిస్తుంది. అనుకూల ఎడిటర్లలో ఆటోకంప్లీట్, ధ్రువీకరణ సాధ్యమవుతాయి. కొత్త ఉన్నత స్థాయి `$schema` ఫీల్డ్‌తో డాక్యుమెంటేషన్‌లో ప్రచురించిన స్కీమాను ఎంచుకోవచ్చు. కొత్త `sing-box schema` ఆదేశం ప్రస్తుత బైనరీకి, దాని బిల్డ్ ట్యాగ్‌లకు సరిపడే స్కీమాను రూపొందిస్తుంది.

**30**:

ఇతర ఎంపికలను పంచుకునే అనేక రూల్ సెట్‌లను ఒకేసారి నిర్వచించడానికి రూల్ సెట్ [`tag`](/configuration/rule-set/#tag) ఫీల్డ్ ఇప్పుడు ట్యాగ్‌ల జాబితాను అంగీకరిస్తుంది. ప్రతి ట్యాగ్ `path` లేదా `url`లోని `{tag}` స్థానంలో చేర్చబడుతుంది. కొత్త [`initial_path`](/configuration/rule-set/#initial_path) ఎంపిక రిమోట్ రూల్ సెట్‌లకు ప్రారంభ కంటెంట్‌ను అందిస్తుంది.

**31**:

కొత్త [sing-box for Desktop](/clients/desktop/) క్లయింట్ ఇతర ప్రామాణిక sing-box గ్రాఫికల్ క్లయింట్‌లతో సమానమైన అనుభవాన్ని అందిస్తుంది. Windows 10+ (x64 / x86 / arm64), Linux (x64 / arm64 / armv7l) కోసం [GitHub Releases](https://github.com/SagerNet/sing-box/releases) నుండి పొందవచ్చు.

**32**:

iOS [sing-box for Apple](/clients/apple/) క్లయింట్‌కు కొత్త జైల్‌బ్రేక్ బిల్డ్ అందుబాటులో ఉంది. రూట్‌లెస్ iOS 15.0+ కోసం [GitHub Releases](https://github.com/SagerNet/sing-box/releases) నుండి `.deb` ప్యాకేజీగా (`SFI-iphoneos-arm64.deb`) పొందవచ్చు. App Store, TestFlight బిల్డ్‌లకు భిన్నంగా ఇది పరికరంలో [Tailscale SSH సర్వర్](/configuration/endpoint/tailscale/#ssh_server)ను నడపగలదు. రూట్, DNS నియమాల్లో [ప్రాసెస్ మ్యాచింగ్](/configuration/route/rule/#process_name)కు మద్దతు ఇస్తుంది.

**33**:

ఇప్పుడు Linux ప్యాకేజీలు, Docker ఇమేజ్‌లు నాలుగు ఛానెల్‌లలో ప్రచురించబడతాయి. `sing-box` / `latest` (స్థిర విడుదల), `sing-box-beta` / `latest-beta` (స్థిర వెర్షన్ ముందస్తు విడుదల), `sing-box-testing` / `latest-testing` (పరీక్ష బ్రాంచ్), `sing-box-oldstable` / `latest-oldstable` (మునుపటి స్థిర బ్రాంచ్).

**34**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.14.0ను కంపైల్ చేయడానికి కనీసం Go 1.25 అవసరం.

#### 1.14.0-rc.5

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.21

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-rc.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.20

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-rc.2

* Apple ప్లాట్‌ఫామ్ క్లయింట్‌లు కొత్త Apple డెవలపర్ ఖాతాకు మైగ్రేట్ చేయబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

macOS స్టాండ్‌అలోన్ క్లయింట్‌కు ప్రొఫైల్‌లు, సెట్టింగ్‌లు ఆటోమేటిక్‌గా బదిలీ కావు. [మైగ్రేషన్](/migration/#macos-స్టాండ్అలోన్-క్లయింట్-డేటాను-మైగ్రేట్-చేయండి-migrate-the-macos-standalone-client-data) చూడండి.

#### 1.14.0-rc.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.19

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-beta.16

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-beta.15

* `api` ఆదేశం జోడించబడింది **1**
* Taildropకు మద్దతు జోడించబడింది **2**
* Tailscale ఎండ్‌పాయింట్‌కు `listen_port` ఎంపిక జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త `sing-box api` ఆదేశం [API సేవ](/configuration/service/api/) కోసం CLI క్లయింట్‌గా పనిచేస్తుంది. గ్రాఫికల్ క్లయింట్‌లలో, Dashboardలో ఉన్న కార్యకలాపాలన్నీ దీనిలోనూ అందుబాటులో ఉంటాయి.

**2**:

[Tailscale](/configuration/endpoint/tailscale/) ఎండ్‌పాయింట్‌లు ఇప్పుడు Tailscale ఫైల్ షేరింగ్ ఫీచర్ [Taildrop](https://tailscale.com/kb/1106/taildrop)కు మద్దతు ఇస్తాయి. అందుకున్న ఫైల్‌లు కొత్త [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ఎంపికలో పేర్కొన్న డైరెక్టరీలో (డిఫాల్ట్‌గా `Taildrop`) నిల్వ అవుతాయి. గ్రాఫికల్ క్లయింట్‌లు, Dashboard లేదా కొత్త `sing-box api` ఆదేశం ద్వారా ఫైల్‌లను పంపవచ్చు, నిర్వహించవచ్చు.

#### 1.14.0-beta.14

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.18

* naiveproxy v150.0.7871.63-1కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-beta.10

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-beta.7

* Hysteria2లో Chrome QUIC ఫింగర్‌ప్రింట్ అనుకరణ జోడించబడింది **1**
* quic-go v0.61.0కు అప్‌డేట్ చేయబడింది
* tailscale v1.102.1కు అప్‌డేట్ చేయబడింది
* gvisor 20260727.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Hysteria2 క్లయింట్ కనెక్షన్‌లు ఇప్పుడు డిఫాల్ట్‌గా Chrome QUIC హ్యాండ్‌షేక్‌ను అనుకరిస్తాయి. దీంతో హ్యాండ్‌షేక్ ఫింగర్‌ప్రింట్ ద్వారా ట్రాఫిక్‌ను గుర్తించడం కష్టమవుతుంది. Chrome, Ed25519 మద్దతును ప్రకటించదు కాబట్టి Ed25519 సర్టిఫికెట్‌లను వాడే సర్వర్‌లతో హ్యాండ్‌షేక్ విఫలమవుతుంది. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) చూడండి.

#### 1.14.0-beta.5

* డిఫాల్ట్‌గా AnyTLS అభ్యర్థనల నుండి క్లయింట్ మెటాడేటా తొలగించబడుతుంది **1**
* naiveproxy v150.0.7871.63-1కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

AnyTLS క్లయింట్ అమలు **ఓపెన్ సోర్స్ సర్వర్ ఉపయోగించని** మెటాడేటాను అప్‌లోడ్ చేస్తోందని గుర్తించాం. కొందరు విక్రేతలు దీన్ని వినియోగదారుల ప్రొఫైల్‌లు రూపొందించి వారిపై వివక్ష చూపడానికి వాడుతున్నట్లు నివేదికలు వచ్చాయి. ఇప్పుడు దీన్ని డిఫాల్ట్‌గా ఖాళీగా ఉంచుతున్నాం. మీరు దీన్ని అనుకూలీకరించవచ్చు. [AnyTLS క్లయింట్ మెటాడేటా](/manual/misc/anytls-client-metadata/) చూడండి.

#### 1.13.16

* డిఫాల్ట్‌గా AnyTLS అభ్యర్థనల నుండి క్లయింట్ మెటాడేటా తొలగించబడుతుంది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

AnyTLS క్లయింట్ అమలు **ఓపెన్ సోర్స్ సర్వర్ ఉపయోగించని** మెటాడేటాను అప్‌లోడ్ చేస్తోందని గుర్తించాం. కొందరు విక్రేతలు దీన్ని వినియోగదారుల ప్రొఫైల్‌లు రూపొందించి వారిపై వివక్ష చూపడానికి వాడుతున్నట్లు నివేదికలు వచ్చాయి. ఇప్పుడు దీన్ని డిఫాల్ట్‌గా ఖాళీగా ఉంచుతున్నాం. మీరు దీన్ని అనుకూలీకరించవచ్చు. [AnyTLS క్లయింట్ మెటాడేటా](/manual/misc/anytls-client-metadata/) చూడండి.

#### 1.14.0-beta.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.15

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/)కు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

sing-box ఇప్పుడు తన కాన్ఫిగరేషన్ కోసం JSON Schema అందిస్తుంది. అనుకూల ఎడిటర్లలో ఆటోకంప్లీట్, ధ్రువీకరణ సాధ్యమవుతాయి. కొత్త ఉన్నత స్థాయి `$schema` ఫీల్డ్‌తో డాక్యుమెంటేషన్‌లో ప్రచురించిన స్కీమాను ఎంచుకోవచ్చు. కొత్త `sing-box schema` ఆదేశం ప్రస్తుత బైనరీకి, దాని బిల్డ్ ట్యాగ్‌లకు సరిపడే స్కీమాను రూపొందిస్తుంది.

macOS, Android, Windows, Linuxలో గ్రాఫికల్ క్లయింట్‌ల JSON ఎడిటర్ అనుభవాన్ని మెరుగుపరిచి స్కీమా ఆధారిత ఆటోకంప్లీట్‌కు మద్దతు జోడించాం.

#### 1.14.0-beta.1

* రూల్ సెట్ మ్యాచింగ్‌లో స్పష్టత లేని ప్రవర్తన సరిచేయబడింది **1**
* DNS ప్రతిస్పందనలను సమాంతరంగా మూల్యాంకనం చేయడానికి మద్దతు జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

రూల్ సెట్ మ్యాచింగ్‌ను ఎప్పటినుంచో విలీన మ్యాచింగ్‌గా వర్ణించాం. రూల్ సెట్‌లోని నియమాల ఫీల్డ్‌లు దాన్ని సూచించే నియమంలో విలీనమైనట్లు పరిగణిస్తాం. అయితే రూల్ సెట్‌లో `invert` లేని ఒకే ఒక `default` నియమం ఉన్నప్పుడే ఈ వివరణ సహజంగా అర్థమవుతుంది. ఇకపై విలీన మ్యాచింగ్ ఈ సందర్భానికే పరిమితం. మిగతా రూల్ సెట్‌లను `other field`గా సరిపోలుస్తాం. వాటిలో ఏ నియమం స్వతంత్రంగా సరిపోలినా అది సరిపోలినట్లే. సరిచేసిన సందర్భాల్లో మునుపటి ప్రవర్తనకు స్పష్టమైన నిర్వచనం లేదు, ఊహించడానికి, అర్థం చేసుకోవడానికి కష్టంగా ఉండేది. అందుకే ఇది అనుకూలతను దెబ్బతీసే మార్పుగా భావించడంలేదు. రచయితకే ఎందుకు పనిచేశాయో తెలియని కాన్ఫిగరేషన్‌లు దీనికి మినహాయింపు.

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) చర్య ఇప్పుడు ప్రతి ప్రతిస్పందనకు `tag` కేటాయించగలదు. దీంతో మూల్యాంకనం చేసిన అనేక ప్రతిస్పందనలను ఒకేసారి ఉంచి ట్యాగ్ గల [`match_response`](/configuration/dns/rule/#match_response) నియమాలతో ఎంచుకోవచ్చు. కొత్త [`race`](/configuration/dns/rule_action/#race) ఫీల్డ్‌తో ప్రతిస్పందనపై ఆధారపడే నియమాలు సమాంతరంగా పోటీపడతాయి. మొదట సరిపోలిన నియమం అమలై మిగిలిన క్వెరీలు రద్దవుతాయి. పోటీలోని నియమాల ఫలితం రాకముందే కొత్త `speculative` ఎంపిక `evaluate`, `route` క్వెరీలను ప్రారంభించగలదు. దీంతో కొన్ని క్వెరీలు ఉపయోగపడకపోయినా ఆలస్యం తగ్గుతుంది.

#### 1.14.0-alpha.50

* ఇతర అమలులతో OpenVPN అనుకూలత మెరుగుపరచబడింది **1**
* ఇతర అమలులతో OpenConnect అనుకూలత మెరుగుపరచబడింది **2**
* Fortinet హోస్ట్ తనిఖీకి మద్దతు జోడించబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

స్టాటిక్-కీ మోడ్, మరిన్ని పాత సైఫర్‌లు, డైజెస్ట్‌లు, OpenVPNకు అనుకూలమైన సర్టిఫికెట్ ప్రయోజనం, కీ వినియోగం, విస్తరించిన కీ వినియోగం, సర్టిఫికెట్ ప్రొఫైల్ తనిఖీలతో OpenVPN క్లయింట్, సర్వర్ ఇప్పుడు మరిన్ని ప్రస్తుత వ్యవస్థలతో పనిచేస్తాయి. టన్నెల్ చిరునామాలు, MSS గణన, రీప్లే విండోలు, టైమర్లు, TLS పునఃచర్చకు మరిన్ని OpenVPN ఎంపికలను కూడా అనుమతిస్తాయి. కొత్త [OpenVPN DNS సర్వర్](/configuration/dns/server/openvpn/) OpenVPN సర్వర్లు పంపే ఆధునిక, పాత DNS ఎంపికలను వాడగలదు. sing-box సర్వర్ రెండు రూపాల్లోనూ పంపగలదు.

**2**:

OpenConnect క్లయింట్ ఇప్పుడు ప్రస్తుత ప్రామాణీకరణ సెషన్‌లు, OIDC Bearer ప్రామాణీకరణ, అదనపు ప్లాట్‌ఫామ్, AnyConnect మొబైల్ గుర్తింపు ఫీల్డ్‌లు, AnyConnect కంప్రెషన్‌కు మద్దతు ఇస్తుంది. MTU, DPD, తిరిగి కనెక్ట్ అయ్యే సమయం, TCP కీప్‌అలైవ్, TLS విశ్వసనీయత, సర్టిఫికెట్ పిన్నింగ్ నియంత్రణలు అందుబాటులో ఉన్నాయి. కొత్త [OpenConnect DNS సర్వర్](/configuration/dns/server/openconnect/) సర్వర్ పంపే స్ప్లిట్-DNS రిజల్వర్లను, ప్రారంభిస్తే సాధారణ రిజల్వర్లను కూడా వాడగలదు.

**3**:

[OpenConnect క్లయింట్](/configuration/endpoint/openconnect/) ఎండ్‌పాయింట్ ఇప్పుడు కొత్త [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ఎంపిక ద్వారా Fortinet హోస్ట్ తనిఖీ ఫలితాలను సమర్పించగలదు.

#### 1.14.0-alpha.48

* AnyConnectకు SSO మద్దతు జోడించబడింది **1**
* [డెస్క్‌టాప్ క్లయింట్ అప్లికేషన్](/clients/desktop/)కు Linux మద్దతు జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[OpenConnect క్లయింట్](/configuration/endpoint/openconnect/) ఎండ్‌పాయింట్ ఇప్పుడు Cisco AnyConnect సర్వర్‌ల కోసం SSO (సింగిల్ సైన్-ఆన్) ప్రామాణీకరణకు మద్దతు ఇస్తుంది. ఇది sing-box గ్రాఫికల్ క్లయింట్‌ల ద్వారా అందుబాటులో ఉంది.

**2**:

Linux (x64 / arm64 / armv7l) కోసం [sing-box for Desktop](/clients/desktop/) క్లయింట్‌ను ఇప్పుడు [GitHub Releases](https://github.com/SagerNet/sing-box/releases) నుండి పొందవచ్చు.

#### 1.14.0-alpha.47

* OpenVPN క్లయింట్, సర్వర్‌లకు మద్దతు జోడించబడింది **1**
* OpenConnect క్లయింట్‌కు మద్దతు జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [OpenVPN క్లయింట్](/configuration/endpoint/openvpn-client/), [OpenVPN సర్వర్](/configuration/endpoint/openvpn-server/) ఎండ్‌పాయింట్‌లు ప్రామాణిక OpenVPN క్లయింట్‌లు, సర్వర్‌లతో పనిచేస్తాయి. sing-box గ్రాఫికల్ క్లయింట్‌లు, [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ద్వారా ఇంటరాక్టివ్ క్లయింట్ ప్రామాణీకరణ అందుబాటులో ఉంది.

**2**:

కొత్త [OpenConnect క్లయింట్](/configuration/endpoint/openconnect/) ఎండ్‌పాయింట్ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure, Juniper Network Connect VPN సర్వర్‌లకు మద్దతు ఇస్తుంది. sing-box గ్రాఫికల్ క్లయింట్‌లు, [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ద్వారా ఇంటరాక్టివ్ ప్రామాణీకరణ అందుబాటులో ఉంది.

#### 1.14.0-alpha.46

* రూల్ సెట్‌లకు బహుళ ట్యాగ్‌ల మద్దతు జోడించబడింది **1**
* కొత్త UDP NAT ఎంపికలు జోడించబడ్డాయి **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇతర ఎంపికలను పంచుకునే అనేక రూల్ సెట్‌లను ఒకేసారి నిర్వచించడానికి రూల్ సెట్ [`tag`](/configuration/rule-set/#tag) ఫీల్డ్ ఇప్పుడు ట్యాగ్‌ల జాబితాను అంగీకరిస్తుంది. ప్రతి ట్యాగ్ `path` లేదా `url`లోని `{tag}` స్థానంలో చేర్చబడుతుంది.

**2**:

కొత్త [UDP NAT](/configuration/shared/udp-nat/) ఫీల్డ్‌లు [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering), [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) ద్వారా TUN, TProxy ఇన్‌బౌండ్‌లు, WireGuard ఎండ్‌పాయింట్ కోసం NAT మ్యాపింగ్, ఫిల్టరింగ్ ప్రవర్తన, గరిష్ఠ UDP NAT సెషన్‌ల సంఖ్యను కాన్ఫిగర్ చేయవచ్చు.

#### 1.14.0-alpha.45

* Windows క్లయింట్ అప్లికేషన్ మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Windows క్లయింట్](/clients/desktop/)లో ఇప్పుడు అప్‌డేటర్, sing-box ప్రొఫైల్‌లను, JSON ఫైల్‌లను Windowsలో నేరుగా షేర్ చేసే సదుపాయం ఉన్నాయి. Tailscale SSH టెర్మినల్ కూడా సరిచేయబడింది. [Tailscale SSH సర్వర్](/configuration/endpoint/tailscale/#ssh_server) ఇప్పుడు గ్రాఫికల్ క్లయింట్‌లో ఏ స్థానిక వినియోగదారుకైనా సెషన్‌లు ప్రారంభించగలదు. కమాండ్ లైన్ క్లయింట్‌లో మాత్రం sing-boxను నడిపే వినియోగదారుకే పరిమితం. నెట్‌వర్కింగ్‌కు సంబంధం లేని అనుమతులు వాడే కాన్ఫిగరేషన్‌లు ఇప్పుడు డిఫాల్ట్‌గా తిరస్కరించబడతాయి. వాటిని అనుమతించడానికి అసురక్షిత మోడ్ అందుబాటులో ఉంది.

#### 1.14.0-alpha.44

* మా [కొత్త Windows క్లయింట్ అప్లికేషన్](/clients/desktop/) పరిచయం **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [Windows క్లయింట్](/clients/desktop/) ఇతర ప్రామాణిక sing-box గ్రాఫికల్ క్లయింట్‌లతో సమానమైన అనుభవాన్ని అందిస్తుంది. Windows 10+ (x64 / x86 / arm64) కోసం [GitHub Releases](https://github.com/SagerNet/sing-box/releases) నుండి ఇన్‌స్టాలర్‌గా (`SFW-<version>-<architecture>.exe`) పొందవచ్చు.

#### 1.14.0-alpha.43

* నెట్‌వర్క్ నేమ్‌స్పేస్‌లకు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [`network_namespaces`](/configuration/network-namespace/) ఎంపిక ఇన్‌బౌండ్‌లు, అవుట్‌బౌండ్‌ల కోసం Linux నెట్‌వర్క్ నేమ్‌స్పేస్‌లను నిర్వచిస్తుంది. కొత్త TUN [`netns`](/configuration/inbound/tun/#netns) ఫీల్డ్‌లో, ప్రస్తుత [లిజెన్](/configuration/shared/listen/#netns), [డయల్](/configuration/shared/dial/#netns) `netns` ఫీల్డ్‌లలో ట్యాగ్ ద్వారా వీటిని సూచిస్తారు.

[`unshare`](/configuration/network-namespace/unshare/) రకం ప్రారంభంలోనే రూట్ అనుమతులు లేకుండా నేమ్‌స్పేస్‌ను సృష్టిస్తుంది. రూట్‌గా అమలు కాని sing-box కూడా నేమ్‌స్పేస్‌లో TUNను (`auto_route`, `auto_redirect`తో సహా) అందించగలదు. `nsenter`తో ఆ నేమ్‌స్పేస్‌లోకి ప్రవేశించవచ్చు.

#### 1.14.0-alpha.42

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.41

* Windows బ్రిడ్జ్ జోడించబడింది **1**
* bridgeకు `preferred_by` మద్దతు జోడించబడింది **2**
* Hysteria2 realmలో IP వెర్షన్‌ను పరిమితం చేసే సదుపాయం జోడించబడింది **3**
* Hysteria2 realmకు పోర్ట్ మ్యాపింగ్ జోడించబడింది **4**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Windowsలో ఇప్పుడు [`bridge`](/configuration/outbound/bridge/) అవుట్‌బౌండ్‌కు మద్దతు ఉంది. ఇది WinDivert ద్వారా అమలవుతుంది. Administrator అనుమతులు అవసరం.

**2**:

[`bridge`](/configuration/outbound/bridge/) అవుట్‌బౌండ్ ఇప్పుడు [`preferred_by`](/configuration/route/rule/#preferred_by) రూట్ నియమ అంశంతో పనిచేస్తుంది. `route` నియమంలో `preferred_by`ను షరతుగా వాడాలని సిఫార్సు చేస్తున్నాం. ఇది [ప్రీ-మ్యాచ్](/configuration/shared/pre-match/)లో మాత్రమే సరిపోలుతుంది. రూట్ చేయలేని స్థానిక చిరునామాలను మినహాయిస్తుంది.

**3**:

కొత్త [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ఇన్‌బౌండ్, అవుట్‌బౌండ్ ఫీల్డ్ realm కనెక్షన్‌లను (STUN, హోల్ పంచింగ్, ఫలితంగా ఏర్పడిన QUIC మార్గం) ఒకే IP వెర్షన్‌కు పరిమితం చేస్తుంది.

**4**:

కొత్త [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ఇన్‌బౌండ్, అవుట్‌బౌండ్ ఫీల్డ్ UPnP లేదా NAT-PMP ద్వారా స్థానిక గేట్‌వేపై UDP పోర్ట్ మ్యాపింగ్‌ను నిర్వహిస్తుంది. దీనికి మద్దతిచ్చే గేట్‌వేల వెనుక హోల్ పంచింగ్ విశ్వసనీయత మెరుగవుతుంది.

#### 1.14.0-alpha.40

* bridge అవుట్‌బౌండ్ జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త `bridge` అవుట్‌బౌండ్ L3 స్థాయిలో `direct`కు సమానం. ఇది TUN లేదా ఇతర L3 ఎండ్‌పాయింట్‌ల నుండి L3 ట్రాఫిక్‌ను (TCP, UDP, ICMP) L3 నుండి L4కు మార్చకుండా నేరుగా నెట్‌వర్క్ ఇంటర్‌ఫేస్ ద్వారా బయటకు పంపుతుంది. దీనికి ప్రత్యేక అనుమతులు అవసరం. Linux, macOS, రూట్ చేసిన Android, జైల్‌బ్రేక్ చేసిన iOSలో మద్దతు ఉంది.

[బ్రిడ్జ్](/configuration/outbound/bridge/) చూడండి.

#### 1.14.0-alpha.39

* L3 ఫార్వార్డింగ్‌కు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

sing-box 1.13.0లో ప్రవేశపెట్టిన ICMP ప్రాక్సీ మద్దతును విస్తరించి, ఇప్పుడు L3 ఇన్‌బౌండ్‌ల (TUN, WireGuard, Tailscale) నుండి TCP, UDP ట్రాఫిక్‌ను L3 నుండి L4కు మార్చకుండానే నేరుగా L3 స్థాయిలో WireGuard, Tailscale ఎండ్‌పాయింట్‌లకు పంపవచ్చు.

[ప్రీ-మ్యాచ్](/configuration/shared/pre-match/) చూడండి.

#### 1.14.0-alpha.38

* Snell ప్రోటోకాల్‌కు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

సోర్స్ కోడ్‌ను బహిర్గతం చేయకుండా, విస్తృత వినియోగాన్ని అరికడితే [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)ను గోప్యంగా ఉంచవచ్చని Surge భావిస్తోంది. అయితే 2026లో ఇది ఇప్పటికే అసాధ్యం. పూర్తి TCP ప్రవర్తనను నిలిపి ఉంచే మల్టీప్లెక్సింగ్, ట్రాఫిక్ లక్షణాల్లో వైవిధ్యం వంటి ప్రయోజనాలు ఇతర యాదృచ్ఛిక ట్రాఫిక్ ప్రోటోకాల్‌ల కంటే Snellకు ఇప్పటికీ ఉన్నాయి. అందుకే మళ్లీ మొదటి నుంచి కొత్తదాన్ని రూపొందించకుండా [దీనినే Goలో అమలు చేశాం](https://github.com/SagerNet/sing-snell). v5 QUIC ప్రాక్సీ మినహా అన్ని ఫీచర్లు ఉన్నాయి. ప్రవర్తన అధికారిక అమలుకు వీలైనంత దగ్గరగా, పనితీరు కనీసం దానికి సమానంగా ఉంటాయి.

[Snell ఇన్‌బౌండ్](/configuration/inbound/snell/), [Snell అవుట్‌బౌండ్](/configuration/outbound/snell/) చూడండి.

#### 1.13.14

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.33

* జైల్‌బ్రేక్ చేసిన iOS కోసం విడుదల జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

iOS [sing-box for Apple](/clients/apple/) క్లయింట్‌కు కొత్త జైల్‌బ్రేక్ బిల్డ్ అందుబాటులో ఉంది. రూట్‌లెస్ iOS 15.0+ కోసం [GitHub Releases](https://github.com/SagerNet/sing-box/releases) నుండి `.deb` ప్యాకేజీగా (`SFI-iphoneos-arm64.deb`) పొందవచ్చు. App Store, TestFlight బిల్డ్‌లకు భిన్నంగా ఇది పరికరంలో [Tailscale SSH సర్వర్](/configuration/endpoint/tailscale/#ssh_server)ను నడపగలదు. రూట్, DNS నియమాల్లో [ప్రాసెస్ మ్యాచింగ్](/configuration/route/rule/#process_name)కు (`process_name`, `process_path`, `user` మొదలైనవి) మద్దతు ఇస్తుంది.

#### 1.14.0-alpha.32

* API సేవకు Dashboard మద్దతు జోడించబడింది **1**
* USB/IP సేవ జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[sing-box API సేవ](/configuration/service/api/) ఇప్పుడు కొత్త [`dashboard`](/configuration/service/api/#dashboard) ఎంపిక ద్వారా [sing-box-dashboard](/configuration/service/api/#dashboard)ను డౌన్‌లోడ్ చేసి, అప్‌డేట్ చేసి, నేరుగా తన లిజెనర్ ద్వారా అందించగలదు.

**2**:

కొత్త [USB/IP సర్వర్](/configuration/service/usbip-server/), [USB/IP క్లయింట్](/configuration/service/usbip-client/) సేవలు [USB/IP](https://usbip.sourceforge.net/) ప్రోటోకాల్ ద్వారా USB పరికరాలను ఎగుమతి, దిగుమతి చేస్తాయి. వీటి ఆధారమైన [sing-usbip](https://github.com/SagerNet/sing-usbip) ప్రామాణిక USB/IPతో అనుకూలతను కొనసాగిస్తూనే హాట్‌ప్లగ్‌కు మద్దతు ఇస్తుంది. కాన్ఫిగరేషన్‌లో ఎంచుకున్న స్థానిక పరికరాలను (`provider: default`) Linux, Windows, macOSలో CLI ద్వారా ఎగుమతి చేయడానికి ఉన్నత అనుమతులు అవసరం (macOSలో అదనంగా CGO బిల్డ్ అవసరం, System Integrity Protectionను నిలిపివేయాలి). `provider: dynamic` వాడితే macOS, Androidలోని గ్రాఫికల్ క్లయింట్‌లు లేదా [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) రన్‌టైమ్‌లో API సేవ ద్వారా పరికరాలను అందిస్తాయి.

#### 1.14.0-alpha.31

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.30

* sing-box API సేవ పరిచయం **1**
* Apple/Android: రిమోట్ కంట్రోల్ పరిచయం **2**
* sing-box Dashboard పరిచయం **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [sing-box API సేవ](/configuration/service/api/) అమలవుతున్న sing-box ఇన్‌స్టాన్స్‌ను పర్యవేక్షించి నియంత్రించే gRPC సర్వర్. స్థానికంగా గ్రాఫికల్ క్లయింట్‌లు వాడే ఇంటర్‌ఫేస్‌నే ఇది అందిస్తుంది. సేవ స్థితి, లాగ్‌లు, అవుట్‌బౌండ్ గ్రూప్‌లు (ఎంపిక, URL పరీక్షలు), Clash మోడ్, కనెక్షన్ ట్రాకింగ్‌తో పాటు నెట్‌వర్క్ నాణ్యత పరీక్షలు, STUN పరీక్షలు, Tailscale కార్యకలాపాల వంటి సాధనాలు ఉంటాయి.

**2**:

Apple ప్లాట్‌ఫామ్‌లు, Android గ్రాఫికల్ క్లయింట్‌లు ఇప్పుడు API సేవ అమలవుతున్న రిమోట్ sing-box ఇన్‌స్టాన్స్‌లను నియంత్రించగలవు. రిమోట్ సర్వర్‌లను (URL, సీక్రెట్) సెట్టింగ్‌లలో నిర్వహిస్తారు. ఆ తర్వాత డాష్‌బోర్డ్, లాగ్‌లు, కనెక్షన్‌లు, గ్రూప్‌లు, సాధనాల పేజీల్లో స్థానిక సేవ, రిమోట్ ఇన్‌స్టాన్స్‌ల మధ్య మారవచ్చు.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ఈ API సేవ కోసం రూపొందించిన కొత్త వెబ్ క్లయింట్. దీని వినియోగ అనుభవం దాదాపు గ్రాఫికల్ క్లయింట్‌ల మాదిరే ఉంటుంది. పబ్లిక్ ఇన్‌స్టాన్స్ <http://sing-box-dashboard.sagernet.org> వద్ద అందుబాటులో ఉంది (షార్ట్‌కట్: dash.sing-box.app).

#### 1.14.0-alpha.29

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.13

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.27

* Tailscale SSH సర్వర్ జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) ఎండ్‌పాయింట్‌లకు [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ఫీల్డ్ జోడించబడింది. ఇది tailnet పోర్ట్ 22పై Tailscale SSH సర్వర్‌ను నడుపుతుంది. Tailscale అడ్మిన్ కన్సోల్‌లోని SSH ACL ప్రతి కనెక్షన్‌ను స్థానిక వినియోగదారుకు మ్యాప్ చేసి యాక్సెస్‌ను నియంత్రిస్తుంది (ప్రవర్తన ప్లాట్‌ఫామ్ ఆధారంగా మారుతుంది. ఇంకా iOS, tvOSకు మద్దతు లేదు). విలువ `true` (`{ "enabled": true }`కు సమానం) లేదా అదనంగా [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp), [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) సెట్ చేసే ఆబ్జెక్ట్ కావచ్చు.

#### 1.14.0-alpha.26

* Hysteria2కు gecko ట్రాఫిక్ ముసుగు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Hysteria2 ఇన్‌బౌండ్](/configuration/inbound/hysteria2/#obfstype), [అవుట్‌బౌండ్](/configuration/outbound/hysteria2/#obfstype) కోసం ప్రస్తుత `salamander`తో పాటు కొత్త QUIC ట్రాఫిక్ ముసుగు రకం `gecko` జోడించబడింది. Geckoలో [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (డిఫాల్ట్ 512), [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (డిఫాల్ట్ 1200) ఫీల్డ్‌లను కాన్ఫిగర్ చేయవచ్చు.

#### 1.14.0-alpha.25

* Tailscale ఎండ్‌పాయింట్ డయల్ ఫీల్డ్‌ల ఉపసంహరణ నిర్ణయం వెనక్కి తీసుకుని `control_http_client` తొలగించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`1.14.0-alpha.13`లో [Tailscale](/configuration/endpoint/tailscale/) ఎండ్‌పాయింట్‌లకు జోడించిన `control_http_client` ఫీల్డ్ తొలగించబడింది. [డయల్ ఫీల్డ్‌ల](/configuration/endpoint/tailscale/#డయల్-ఫీల్డ్లు-dial-fields) ఉపసంహరణ నిర్ణయం వెనక్కి తీసుకోబడింది.

#### 1.13.12

* naiveproxy v148.0.7778.96-1కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.22

* Hysteria Realm సేవ, Hysteria2 NAT ట్రావర్సల్‌కు మద్దతు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [Hysteria Realm సేవ](/configuration/service/hysteria-realm/) Hysteria2 NAT ట్రావర్సల్ కోసం క్లయింట్‌లు, సర్వర్‌లను కలుపుతుంది. NAT వెనుక ఉన్న Hysteria2 సర్వర్లు కొత్త [`realm`](/configuration/inbound/hysteria2/#realm) ఇన్‌బౌండ్ ఫీల్డ్ ద్వారా realmలో నమోదు చేసుకుంటాయి. క్లయింట్‌లు కొత్త [`realm`](/configuration/outbound/hysteria2/#realm) అవుట్‌బౌండ్ ఫీల్డ్‌తో realm ద్వారా వాటికి కనెక్ట్ అవుతాయి.

#### 1.14.0-alpha.21

* TUN DNS మోడ్‌ను అనుకూలీకరించవచ్చు. డిఫాల్ట్‌గా ఇంటర్‌ఫేస్ DNSను హైజాక్ చేస్తుంది **1**
* mDNS DNS సర్వర్ జోడించబడింది **2**
* `preferred_by` DNS నియమ అంశం జోడించబడింది **3**
* స్థానిక DNS సర్వర్‌కు పొరుగు పరికరాల ఆధారంగా హోస్ట్ పేర్లను రిజాల్వ్ చేసే సదుపాయం జోడించబడింది **4**
* NaiveProxy 148.0.7778.96-1కు అప్‌డేట్ చేయబడింది
* మరిన్ని TLS స్పూఫింగ్ పద్ధతులు, రూట్ నియమ చర్యకు మద్దతు జోడించబడ్డాయి **5**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

TUN ఇన్‌బౌండ్‌కు [`dns_mode`](/configuration/inbound/tun/#dns_mode), [`dns_address`](/configuration/inbound/tun/#dns_address) జోడించబడ్డాయి. డిఫాల్ట్ `hijack` మోడ్ ఇప్పుడు ప్లాట్‌ఫామ్ స్వంత ఇంటర్‌ఫేస్ DNSను సెట్ చేస్తుంది (Linuxలో `systemd-resolved`, Windows, Appleలో ప్రతి ఇంటర్‌ఫేస్‌కు DNS). ప్లాట్‌ఫామ్ స్థాయిలో DNS హైజాకింగ్‌ను కూడా ఏర్పాటు చేస్తుంది (Linuxలో `iproute2` నియమం, `auto_redirect` ప్రారంభిస్తే nftables DNAT, Windowsలో `strict_route` ప్రారంభిస్తే WFP ఫిల్టర్లు).

**2**:

కొత్త [mDNS DNS సర్వర్](/configuration/dns/server/mdns/) స్థానిక నెట్‌వర్క్‌లో మల్టీకాస్ట్ ద్వారా క్వెరీలు పంపుతుంది. డిఫాల్ట్ [స్థానిక DNS సర్వర్](/configuration/dns/server/local/) ఇప్పుడు `*.local.`, IPv4/IPv6 లింక్-లోకల్ రివర్స్ జోన్‌లను కూడా రిజాల్వ్ చేస్తుంది.

**3**:

కొత్త [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS నియమ అంశం జాబితాలోని DNS సర్వర్లు ప్రాధాన్యమిచ్చే డొమైన్ పేర్లను సరిపోలుస్తుంది. మద్దతు ఉన్న సర్వర్ రకాలు `hosts`, `local`, `mdns`, `tailscale`, `resolved`. గతంలోని `evaluate` + `ip_accept_any` + `respond` పద్ధతికి బదులు ఈ నియమ అంశాన్ని వాడేలా [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/), [Resolved](/configuration/dns/server/resolved/) ఉదాహరణ పేజీలు అప్‌డేట్ చేయబడ్డాయి.

**4**:

స్థానిక DNS సర్వర్‌కు [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) జోడించబడింది. జాబితాలోని ప్రతి ప్రత్యయం `.`తో మొదలవుతుంది (ఉదా. `[".", ".lan"]`). ఆ ప్రత్యయాల కింద ఒకే లేబుల్ ఉన్న హోస్ట్‌ల A/AAAA క్వెరీలకు అప్‌స్ట్రీమ్‌కు బదులు [పొరుగు రిజల్వర్](/configuration/shared/neighbor/) నుండి జవాబు వస్తుంది.

**5**:

`wrong-ack`, `wrong-md5`, `wrong-timestamp` [స్పూఫింగ్ పద్ధతులు](/configuration/shared/tls/#spoof_method) జోడించబడ్డాయి. అవుట్‌బౌండ్ TLS సెట్టింగ్‌లు లేకుండా ప్రతి నియమానికి విడిగా TLS స్పూఫింగ్ కోసం రూట్ నియమ చర్యల్లో [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) కూడా జోడించబడ్డాయి.

#### 1.14.0-alpha.20

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.19

* ఫార్మాటింగ్ చేసినా వ్యాఖ్యలు అలాగే ఉంటాయి
* SSH అవుట్‌బౌండ్‌కు సైఫర్, MAC, కీ మార్పిడి అల్గారిథమ్ ఎంపికలు జోడించబడ్డాయి **1**
* DNS క్వెరీ టైమ్‌అవుట్ ఎంపికలు జోడించబడ్డాయి **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[SSH](/configuration/outbound/ssh/#cipher) చూడండి.

**2**:

[`dns.timeout`](/configuration/dns/#timeout) జోడించబడింది. [DNS నియమ చర్య](/configuration/dns/rule_action/#timeout), [`resolve` రూట్ నియమ చర్య](/configuration/route/rule_action/#timeout) ద్వారా ప్రతి క్వెరీకి దీన్ని మార్చవచ్చు. [`domain_resolver`](/configuration/shared/dial/#domain_resolver)కు `timeout` ఫీల్డ్ కూడా జోడించబడింది.

#### 1.14.0-alpha.18

* Windows TLS ఇంజిన్ జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

అవుట్‌బౌండ్ TLS [`engine`](/configuration/shared/tls/#engine)లో కొత్త `windows` విలువ SSPI ద్వారా Schannelతో TLS హ్యాండ్‌షేక్ జరుపుతుంది. Windows బిల్డ్ 17763 లేదా తర్వాతి వెర్షన్‌లలోనే అందుబాటులో ఉంది (Windows 10 వెర్షన్ 1809, Windows Server 2019 లేదా తదుపరివి). TLS 1.3ను Windows 11 లేదా Windows Server 2022, ఆపై వెర్షన్‌లలో మాత్రమే ఎంచుకోగలదు.

#### 1.13.11

* 1.13.9లో తలెత్తిన ప్రాసెస్ సెర్చర్ వైఫల్యం సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.16

* IP చిరునామా సర్టిఫికెట్‌లకు ACME ప్రొఫైల్ మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[ACME సర్టిఫికెట్ ప్రొవైడర్](/configuration/shared/certificate-provider/acme/#profile) చూడండి.

#### 1.13.10

* 1.13.9లో తలెత్తిన ప్రాసెస్ సెర్చర్ వైఫల్యం సరిచేయబడింది

#### 1.14.0-alpha.15

* Tailscale DNSకు శోధన డొమైన్‌ల మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Tailscale DNS సర్వర్](/configuration/dns/server/tailscale/#accept_search_domain) చూడండి.

#### 1.13.9

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.13

* HTTP క్లయింట్ ఏకీకరించబడింది **1**
* Apple HTTP, TLS ఇంజిన్‌లు జోడించబడ్డాయి **2**
* HTTP/2, QUIC పారామితులు ఏకీకరించబడ్డాయి **3**
* TLS స్పూఫింగ్ జోడించబడింది **4**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త ఉన్నత స్థాయి [`http_clients`](/configuration/shared/http-client/) ఎంపిక పునర్వినియోగించదగిన HTTP క్లయింట్‌లను నిర్వచిస్తుంది (ఇంజిన్, వెర్షన్, డయలర్, TLS, HTTP/2, QUIC పారామితులు). బయటకు HTTP అభ్యర్థనలు పంపే భాగాలు అంటే రిమోట్ రూల్ సెట్‌లు, ACME, Cloudflare Origin CA సర్టిఫికెట్ ప్రొవైడర్లు, DERP `verify_client_url`, Tailscale `control_http_client` ఇప్పుడు ఇన్‌లైన్ HTTP క్లయింట్ ఆబ్జెక్ట్‌ను లేదా `http_clients` ఎంట్రీ ట్యాగ్‌ను అంగీకరిస్తాయి. ఇవి గతంలో ప్రతి భాగంలో ఉండే డయల్, TLS ఫీల్డ్‌ల స్థానంలో వచ్చాయి.

[`route.default_http_client`](/configuration/route/#default_http_client) రిమోట్ రూల్ సెట్‌లకు డిఫాల్ట్ HTTP క్లయింట్‌ను ఎంచుకుంటుంది. ఖాళీగా ఉంటే మొదటి `http_clients` ఎంట్రీ వాడబడుతుంది. పాత ఫాల్‌బ్యాక్ (`http_clients` పూర్తిగా ఖాళీగా ఉంటే డిఫాల్ట్ అవుట్‌బౌండ్‌ను వాడటం) ఉపసంహరణకు గుర్తించబడింది. పాత `download_detour` రిమోట్ రూల్ సెట్ ఎంపికతో, Tailscale ఎండ్‌పాయింట్‌ల పాత డయలర్ ఫీల్డ్‌లతో పాటు ఇది sing-box 1.16.0లో తొలగించబడుతుంది.

**2**:

Apple ప్లాట్‌ఫామ్‌లలో కొత్త `apple` ఇంజిన్ రెండు వేర్వేరు చోట్ల అందుబాటులో ఉంది:

* [HTTP క్లయింట్ `engine`](/configuration/shared/http-client/#engine) — HTTP అభ్యర్థనలను `NSURLSession` ద్వారా పంపుతుంది.
* అవుట్‌బౌండ్ TLS [`engine`](/configuration/shared/tls/#engine) — నేరుగా చేసే TCP TLS క్లయింట్ కనెక్షన్‌లకు TLS హ్యాండ్‌షేక్‌ను `Network.framework` ద్వారా జరుపుతుంది.

రెండు ఇంజిన్‌లకూ ఉన్న ప్లాట్‌ఫామ్ పరిమితులు ఆయా ఫీల్డ్‌ల వివరణల్లో ఉన్నాయి.

**3**:

QUIC ఆధారిత అవుట్‌బౌండ్‌లు ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)), HTTP/2 లేదా HTTP/3 వాడే HTTP క్లయింట్‌లు ఇప్పుడు [HTTP/2](/configuration/shared/http2/), [QUIC](/configuration/shared/quic/) పారామితులను (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) ఉమ్మడిగా వాడతాయి.

దీంతో Hysteria v1 ట్యూనింగ్ ఫీల్డ్‌లు `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client`, `disable_mtu_discovery` ఉపసంహరణకు గుర్తించబడ్డాయి. ఇవి sing-box 1.16.0లో తొలగించబడతాయి.

**4**:

అవుట్‌బౌండ్ TLSకు [`spoof`](/configuration/shared/tls/#spoof), [`spoof_method`](/configuration/shared/tls/#spoof_method) ఫీల్డ్‌లు జోడించబడ్డాయి. ప్రారంభిస్తే, SNI ఫిల్టర్ చేసే మధ్యవర్తి పరికరాలను తప్పుదారి పట్టించడానికి నిజమైన హ్యాండ్‌షేక్‌కు ముందు అనుమతి జాబితాలోని SNIతో నకిలీ ClientHello పంపబడుతుంది. Linux, macOSలో `CAP_NET_RAW` + `CAP_NET_ADMIN` లేదా రూట్, Windowsలో Administrator అనుమతులు అవసరం (ARM64కు మద్దతు లేదు). IP చిరునామానే సర్వర్ పేరుగా ఇస్తే తిరస్కరించబడుతుంది.

#### 1.14.0-alpha.12

* చిరునామా రకాన్ని కాన్ఫిగర్ చేయనప్పుడు fake-ip DNS సర్వర్ SUCCESSను తిరిగి ఇచ్చేలా సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.8

* naiveproxy v147.0.7727.49-1కు అప్‌డేట్ చేయబడింది
* చిరునామా రకాన్ని కాన్ఫిగర్ చేయనప్పుడు fake-ip DNS సర్వర్ SUCCESSను తిరిగి ఇచ్చేలా సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.11

* ఆప్టిమిస్టిక్ DNS కాష్ జోడించబడింది **1**
* NaiveProxy 147.0.7727.49కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఆప్టిమిస్టిక్ DNS కాష్ గడువు ముగిసిన ప్రతిస్పందనను వెంటనే తిరిగి ఇస్తూ నేపథ్యంలో రిఫ్రెష్ చేస్తుంది. దీంతో మళ్లీ వచ్చే క్వెరీల్లో సుదీర్ఘ ఆలస్యాలు తగ్గుతాయి. DNS ఎంపికల్లో [`optimistic`](/configuration/dns/#optimistic) ద్వారా దీన్ని ప్రారంభించవచ్చు. కొత్త [`store_dns`](/configuration/experimental/cache-file/#store_dns) కాష్ ఫైల్ ఎంపికతో పునఃప్రారంభాల మధ్య కూడా నిల్వ చేయవచ్చు. DNS నియమ చర్యల్లో, `resolve` రూట్ నియమ చర్యలో ప్రతి క్వెరీకి [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ఫీల్డ్ కూడా అందుబాటులో ఉంది.

దీంతో `independent_cache` DNS ఎంపిక, `store_rdrc` కాష్ ఫైల్ ఎంపిక (దీని స్థానంలో `store_dns` వచ్చింది) ఉపసంహరణకు గుర్తించబడ్డాయి. రెండూ sing-box 1.16.0లో తొలగించబడతాయి. [మైగ్రేషన్](/migration/#స్వతంత్ర-dns-క్యాష్ను-మైగ్రేట్-చేయండి-migrate-independent-dns-cache) చూడండి.

#### 1.14.0-alpha.10

* `evaluate` DNS నియమ చర్య, ప్రతిస్పందన మ్యాచింగ్ ఫీల్డ్‌లు జోడించబడ్డాయి **1**
* `ip_version`, `query_type` ఇప్పుడు అంతర్గత DNS లుకప్‌లకు కూడా వర్తిస్తాయి **2**
* రూట్, DNS, హెడ్‌లెస్ నియమాలకు `package_name_regex` అంశం జోడించబడింది **3**
* cloudflared ఇన్‌బౌండ్ జోడించబడింది **4**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ప్రతిస్పందన మ్యాచింగ్ ఫీల్డ్‌లు ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), [`response_extra`](/configuration/dns/rule/#response_extra)) మూల్యాంకనం చేసిన DNS ప్రతిస్పందనను సరిపోలుస్తాయి. కొత్త [`match_response`](/configuration/dns/rule/#match_response) ఫీల్డ్ వీటిని నియంత్రిస్తుంది. మునుపటి [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS నియమ చర్య వీటికి విలువలు అందిస్తుంది. [`respond`](/configuration/dns/rule_action/#respond) చర్యతో ఆ ప్రతిస్పందనను నేరుగా తిరిగి ఇవ్వవచ్చు.

దీంతో DNS నియమాల్లో పాత చిరునామా ఫిల్టర్ ఫీల్డ్‌లు (`match_response` లేకుండా `ip_cidr`, `ip_is_private`), పాత `strategy` DNS నియమ చర్య ఎంపిక, పాత `rule_set_ip_cidr_accept_empty` DNS నియమ అంశం ఉపసంహరణకు గుర్తించబడ్డాయి. ఈ మూడూ sing-box 1.16.0లో తొలగించబడతాయి. [మైగ్రేషన్](/migration/#అడ్రస్-ఫిల్టర్-ఫీల్డ్లను-ప్రతిస్పందన-సరిపోలికకు-మైగ్రేట్-చేయండి-migrate-address-filter-fields-to-response-matching) చూడండి.

**2**:

DNS నియమాల్లో `ip_version`, `query_type`తో పాటు అవి సూచించే రూల్ సెట్‌లలో `query_type` కూడా ఇప్పుడు ప్రతి DNS నియమ మూల్యాంకనంలో వర్తిస్తాయి. నిర్దిష్ట DNS సర్వర్‌ను లక్ష్యంగా చేసుకోని అంతర్గత డొమైన్ రిజల్యూషన్‌ల మ్యాచింగ్‌కు కూడా ఇవి వర్తిస్తాయి (ఉదా. `server` సెట్ చేయని `resolve` రూట్ నియమ చర్య). ఒకే DNS కాన్ఫిగరేషన్‌లో ఈ ఫీల్డ్‌లతో పాటు **1**లో పేర్కొన్న పాత DNS ఫీల్డ్‌లను వాడితే ఇకపై మద్దతు ఉండదు. ప్రారంభంలోనే ఆ కాన్ఫిగరేషన్ తిరస్కరించబడుతుంది. [మైగ్రేషన్](/migration/#dns-నియమాలలో-ip_version-మరియు-query_type-ప్రవర్తన-మార్పులు-ip_version-and-query_type-behavior-changes-in-dns-rules) చూడండి.

**3**:

[రూట్ నియమం](/configuration/route/rule/#package_name_regex), [DNS నియమం](/configuration/dns/rule/#package_name_regex), [హెడ్‌లెస్ నియమం](/configuration/rule-set/headless-rule/#package_name_regex) చూడండి.

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) చూడండి.

#### 1.13.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.8

* Hysteria2కు BBR ప్రొఫైల్, యాదృచ్ఛిక హాప్ వ్యవధులు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Hysteria2 ఇన్‌బౌండ్](/configuration/inbound/hysteria2/#bbr_profile), [Hysteria2 అవుట్‌బౌండ్](/configuration/outbound/hysteria2/#bbr_profile) చూడండి.

#### 1.13.5

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.4

* సర్టిఫికెట్ ప్రొవైడర్ వ్యవస్థను ఉపయోగించేలా ACME అమలు పునర్వ్యవస్థీకరించబడింది **1**
* Cloudflare Origin CA సర్టిఫికెట్ ప్రొవైడర్ జోడించబడింది **2**
* Tailscale సర్టిఫికెట్ ప్రొవైడర్ జోడించబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[సర్టిఫికెట్ ప్రొవైడర్](/configuration/shared/certificate-provider/), [మైగ్రేషన్](/migration/#ఇన్లైన్-acme-ను-సర్టిఫికెట్-ప్రొవైడర్కు-మైగ్రేట్-చేయండి-migrate-inline-acme-to-certificate-provider) చూడండి.

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) చూడండి.

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) చూడండి.

#### 1.13.3

* విడుదలలో OpenWrt, Alpine APK ప్యాకేజీలు జోడించబడ్డాయి **1**
* macOS 10.13 High Sierraకు బ్యాక్‌పోర్ట్ చేయబడింది **2**
* OCM సేవ: Responses APIకి WebSocket మద్దతు జోడించబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`openwrt` ప్రిఫిక్స్ వాడే OpenWrt APKలతో తేడా తెలియడానికి Alpine APK ఫైల్ పేర్లలో `linux` ఉంటుంది:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

లెగసీ macOS బైనరీలు (`-legacy-macos-10.13` ప్రత్యయంతో) ఇప్పుడు macOS 10.13 High Sierraకు మద్దతు ఇస్తాయి. వీటిని [SagerNet/go](https://github.com/SagerNet/go) ప్యాచ్‌లతో Go 1.25 ఉపయోగించి బిల్డ్ చేశాం.

**3**:

[OCM](/configuration/service/ocm) చూడండి.

#### 1.12.24

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.14.0-alpha.2

* విడుదలలో OpenWrt, Alpine APK ప్యాకేజీలు జోడించబడ్డాయి **1**
* macOS 10.13 High Sierraకు బ్యాక్‌పోర్ట్ చేయబడింది **2**
* OCM సేవ: Responses APIకి WebSocket మద్దతు జోడించబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`openwrt` ప్రిఫిక్స్ వాడే OpenWrt APKలతో తేడా తెలియడానికి Alpine APK ఫైల్ పేర్లలో `linux` ఉంటుంది:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

లెగసీ macOS బైనరీలు (`-legacy-macos-10.13` ప్రత్యయంతో) ఇప్పుడు macOS 10.13 High Sierraకు మద్దతు ఇస్తాయి. వీటిని [SagerNet/go](https://github.com/SagerNet/go) ప్యాచ్‌లతో Go 1.25 ఉపయోగించి బిల్డ్ చేశాం.

**3**:

[OCM](/configuration/service/ocm) చూడండి.

#### 1.14.0-alpha.1

* `source_mac_address`, `source_hostname` నియమ అంశాలు జోడించబడ్డాయి **1**
* `include_mac_address`, `exclude_mac_address` TUN ఎంపికలు జోడించబడ్డాయి **2**
* NaiveProxy 145.0.7632.159కు అప్‌డేట్ చేయబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

పొరుగు పరికరాల రిజల్యూషన్ ద్వారా MAC చిరునామా, హోస్ట్ పేరు ఆధారంగా LAN పరికరాలను సరిపోల్చే కొత్త నియమ అంశాలు. Linux, macOSలో, అలాగే Android, macOS గ్రాఫికల్ క్లయింట్‌లలో మద్దతు ఉంది.

[రూట్ నియమం](/configuration/route/rule/#source_mac_address), [DNS నియమం](/configuration/dns/rule/#source_mac_address), [పొరుగు పరికరాల రిజల్యూషన్](/configuration/shared/neighbor/) చూడండి.

**2**:

MAC చిరునామాతో TUN రూటింగ్‌ను కొన్ని పరికరాలకు పరిమితం చేయవచ్చు లేదా వాటిని మినహాయించవచ్చు. Linuxలో `auto_route`, `auto_redirect` ప్రారంభించినప్పుడు మాత్రమే మద్దతు ఉంది.

[TUN](/configuration/inbound/tun/#include_mac_address) చూడండి.

**3**:

ఇది NaiveProxy అధికారిక అప్‌డేట్ కాదు. Project S నిర్వహిస్తున్న Chromium కోడ్‌బేస్ అప్‌డేట్.

#### 1.13.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.14

* పరిష్కారాలు పాత వెర్షన్‌కు వర్తింపజేయబడ్డాయి

#### 1.13.0

1.12 నుండి ముఖ్యమైన మార్పులు:

* NaiveProxy అవుట్‌బౌండ్ జోడించబడింది **1**
* `auto_redirect`కు ప్రీ-మ్యాచ్ మద్దతు జోడించబడింది **2**
* `auto_redirect` మెరుగుపరచబడింది **3**
* Chrome Root Store సర్టిఫికెట్ ఎంపిక జోడించబడింది **4**
* ACME DNS-01 ఛాలెంజ్ ప్రొవైడర్లకు కొత్త ఎంపికలు జోడించబడ్డాయి **5**
* Linux, Windowsలో Wi-Fi స్థితికి మద్దతు జోడించబడింది **6**
* TLS ఎంపికలకు కర్వ్ ప్రాధాన్యతలు, పిన్ చేసిన పబ్లిక్ కీ SHA256, mTLS, ECH `query_server_name` జోడించబడ్డాయి **7**
* kTLSకు మద్దతు జోడించబడింది **8**
* ICMP ఎకో (పింగ్) ప్రాక్సీకి మద్దతు జోడించబడింది **9**
* `interface_address`, `network_interface_address`, `default_interface_address` నియమ అంశాలు జోడించబడ్డాయి **10**
* `preferred_by` రూట్ నియమ అంశం జోడించబడింది **11**
* `local` DNS సర్వర్ మెరుగుపరచబడింది **12**
* లిజెన్, డయల్ ఫీల్డ్‌లకు `disable_tcp_keep_alive`, `tcp_keep_alive`, `tcp_keep_alive_interval` ఎంపికలు జోడించబడ్డాయి **13**
* డయల్ ఫీల్డ్‌లకు `bind_address_no_port` ఎంపిక జోడించబడింది **14**
* Tailscale ఎండ్‌పాయింట్‌కు సిస్టమ్ ఇంటర్‌ఫేస్, రిలే సర్వర్, ట్యాగ్‌ల ప్రకటన ఎంపికలు జోడించబడ్డాయి **15**
* Claude Code Multiplexer సేవ జోడించబడింది **16**
* OpenAI Codex Multiplexer సేవ జోడించబడింది **17**
* Apple/Android: GUI పునర్వ్యవస్థీకరించబడింది
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ద్వారా కాన్ఫిగరేషన్‌లను షేర్ చేయడానికి మద్దతు జోడించబడింది
* Android: Xposed ద్వారా VPN గుర్తింపును నిరోధించడానికి మద్దతు జోడించబడింది
* go1.23కు మద్దతు నిలిపివేయబడింది **18**
* Android 5.0కు మద్దతు నిలిపివేయబడింది **19**
* uTLS v1.8.2కు అప్‌డేట్ చేయబడింది **20**
* quic-go v0.59.0కు అప్‌డేట్ చేయబడింది
* gVisor v20250811కు అప్‌డేట్ చేయబడింది
* Tailscale v1.92.4కు అప్‌డేట్ చేయబడింది

**1**:

NaiveProxy అవుట్‌బౌండ్ ఇప్పుడు QUIC, ECH, UDP over TCPతో పాటు కాన్ఫిగర్ చేయగల QUIC రద్దీ నియంత్రణకు మద్దతు ఇస్తుంది.

Apple ప్లాట్‌ఫామ్‌లు, Android, Windows, కొన్ని Linux ఆర్కిటెక్చర్లలోనే అందుబాటులో ఉంది. ప్రతి Windows విడుదలలో `libcronet.dll` ఉంటుంది. ఈ ఫైల్ `sing-box.exe` ఉన్న డైరెక్టరీలో లేదా `PATH`లో పేర్కొన్న డైరెక్టరీలో ఉండేలా చూసుకోండి.

[NaiveProxy అవుట్‌బౌండ్](/configuration/outbound/naive/) చూడండి.

**2**:

ఇప్పుడు `auto_redirect` ద్వారా రూటింగ్ నియమాల ఆధారంగా కొన్ని కనెక్షన్‌లకు sing-boxను దాటవేయవచ్చు.

ఈ సదుపాయం కోసం కొత్త `bypass` నియమ చర్య ప్రవేశపెట్టబడింది. ప్రీ-మ్యాచ్‌లో సరిపోలితే కనెక్షన్ sing-boxను దాటవేసి నేరుగా ఏర్పడుతుంది.

దీనికి `auto_redirect` ప్రారంభించిన Linux అవసరం.

[ప్రీ-మ్యాచ్](/configuration/shared/pre-match/), [నియమ చర్య](/configuration/route/rule_action/#bypass) చూడండి.

**3**:

అనుకూలత సమస్యలను పరిష్కరించడానికి `auto_redirect` ఇప్పుడు డిఫాల్ట్‌గా MPTCP కనెక్షన్‌లను తిరస్కరిస్తుంది. కొత్త `exclude_mptcp` ఎంపికతో వాటిని sing-boxను దాటవేసేలా మార్చవచ్చు.

సిస్టమ్ డిఫాల్ట్ నియమాల (32766: main, 32767: default) తర్వాత తనిఖీ చేసే ఫాల్‌బ్యాక్ iproute2 నియమం జోడించబడింది. సిస్టమ్ పట్టికల్లో రూట్ దొరకకపోతే ట్రాఫిక్ sing-box పట్టికకు చేరుతుంది. `auto_redirect_iproute2_fallback_rule_index` ద్వారా నియమం సూచికను మార్చవచ్చు (డిఫాల్ట్: 32768).

[TUN](/configuration/inbound/tun/#exclude_mptcp) చూడండి.

**4**:

ప్రస్తుత `mozilla`తో పాటు కొత్త సర్టిఫికెట్ స్టోర్ ఎంపికగా `chrome` జోడించబడింది. రెండు స్టోర్‌లూ చైనాకు చెందిన CA సర్టిఫికెట్‌లను వడపోసి తొలగిస్తాయి.

[సర్టిఫికెట్](/configuration/certificate/#store) చూడండి.

**5**:

[DNS-01 ఛాలెంజ్](/configuration/shared/dns01_challenge/) చూడండి.

**6**:

`wifi_ssid`, `wifi_bssid` ఆధారంగా రూటింగ్ నియమాలను అమలు చేయడానికి sing-box ఇప్పుడు Linux, Windowsలో Wi-Fi స్థితిని పర్యవేక్షించగలదు.

[Wi-Fi స్థితి](/configuration/shared/wifi-state/) చూడండి.

**7**:

[TLS](/configuration/shared/tls/) చూడండి.

**8**:

TLS ఇన్‌బౌండ్‌కు `kernel_tx`, `kernel_rx` ఎంపికలు జోడించబడ్డాయి. Linux 5.1+లో TLS 1.3తో `splice(2)` ద్వారా కెర్నల్ స్థాయి TLS ఆఫ్‌లోడింగ్ సాధ్యమవుతుంది.

[TLS](/configuration/shared/tls/) చూడండి.

**9**:

sing-box ఇప్పుడు ICMP ఎకో (పింగ్) అభ్యర్థనలను ప్రాక్సీ చేయగలదు. రూట్ నియమాలకు కొత్త `icmp` నెట్‌వర్క్ రకం అందుబాటులో ఉంది. TUN, WireGuard, Tailscale ఇన్‌బౌండ్‌ల నుండి Direct, WireGuard, Tailscale అవుట్‌బౌండ్‌లకు మద్దతు ఉంది. `reject` చర్య కూడా ICMP ఎకో అభ్యర్థనలకు స్పందించగలదు.

**10**:

ఇంటర్‌ఫేస్ IP చిరునామాల ఆధారంగా సరిపోల్చేందుకు కొత్త నియమ అంశాలు రూట్ నియమాలు, DNS నియమాలు, రూల్ సెట్‌లలో అందుబాటులో ఉన్నాయి.

**11**:

అవుట్‌బౌండ్‌లు ప్రాధాన్యమిచ్చే రూట్‌లను సరిపోలుస్తుంది. Tailscaleకు MagicDNS డొమైన్‌లు, పీర్‌లకు అనుమతించిన IPలు. WireGuardకు పీర్‌లకు అనుమతించిన IPలు.

**12**:

`local` DNS సర్వర్ ఇప్పుడు ప్లాట్‌ఫామ్ స్వంత రిజల్యూషన్ పద్ధతిని వాడుతుంది. Apple ప్లాట్‌ఫామ్‌లలో `getaddrinfo`/libresolv, Linuxలో systemd-resolved DBus వాడబడతాయి. దీన్ని మానేయడానికి కొత్త `prefer_go` ఎంపిక ఉంది.

[స్థానిక DNS](/configuration/dns/server/local/) చూడండి.

**13**:

డిఫాల్ట్ TCP కీప్-అలైవ్ ప్రారంభ వ్యవధి 10 నిమిషాల నుండి 5 నిమిషాలకు మార్చబడింది.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#tcp_keep_alive) చూడండి.

**14**:

నిర్దిష్ట మూల చిరునామాకు బైండ్ చేస్తున్నప్పుడు Linux సాకెట్ ఎంపిక `IP_BIND_ADDRESS_NO_PORT`కు మద్దతు జోడించబడింది.

దీంతో అనేక కనెక్షన్‌లకు ఒకే మూల పోర్ట్‌ను మళ్లీ వాడవచ్చు. పెద్ద సంఖ్యలో ఏకకాల ప్రాక్సీ కనెక్షన్‌లను నిర్వహించే సామర్థ్యం పెరుగుతుంది.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#bind_address_no_port) చూడండి.

**15**:

Tailscale ఎండ్‌పాయింట్ ఇప్పుడు ట్రాఫిక్‌ను నేరుగా నిర్వహించడానికి సిస్టమ్ TUN ఇంటర్‌ఫేస్‌ను సృష్టించగలదు. ఇన్‌కమింగ్ రిలే కనెక్షన్‌ల కోసం కొత్త `relay_server_port`, `relay_server_static_endpoints` ఎంపికలు, ACL ట్యాగ్‌ల ప్రకటనకు కొత్త `advertise_tags` ఎంపిక ఉన్నాయి.

[Tailscale ఎండ్‌పాయింట్](/configuration/endpoint/tailscale/) చూడండి.

**16**:

CCM (Claude Code Multiplexer) సేవ ద్వారా మీ స్థానిక Claude Code సబ్‌స్క్రిప్షన్‌ను అనుకూల టోకెన్‌లతో రిమోట్‌గా వాడవచ్చు. దీంతో రిమోట్ క్లయింట్‌లలో OAuth ప్రామాణీకరణ అవసరం ఉండదు.

[CCM](/configuration/service/ccm) చూడండి.

**17**:

[OCM](/configuration/service/ocm) చూడండి.

**18**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.13.0ను కంపైల్ చేయడానికి కనీసం Go 1.24 అవసరం.

**19**:

నిర్వహణ ఇబ్బందుల వల్ల Android 5.0కు మద్దతిచ్చే చివరి వెర్షన్ sing-box 1.13.0. ఇందులో కూడా ప్రత్యేక లెగసీ బిల్డ్ (`-legacy-android-5` ప్రత్యయంతో) ద్వారానే మద్దతు ఉంటుంది.

Termuxకు Android 7.0 లేదా తర్వాతి వెర్షన్ అవసరం కాబట్టి స్టాండ్‌అలోన్ బైనరీల కనీస Android వెర్షన్‌ను Android 6.0కు పెంచాం.

**20**:

ఈ అప్‌డేట్‌లో Chrome 120+ ఫింగర్‌ప్రింట్‌లకు ప్యాడింగ్ ఎక్స్‌టెన్షన్ లేకపోయే సమస్య పరిష్కరించబడింది.

uTLS ఫింగర్‌ప్రింటింగ్ లోపాల గురించి డాక్యుమెంటేషన్‌లో హెచ్చరిక కూడా చేర్చాం. రూపకల్పనలోనే ఉన్న పరిమితుల కారణంగా సెన్సార్‌షిప్‌ను అధిగమించడానికి uTLSను సిఫార్సు చేయడం లేదు. TLS ఫింగర్‌ప్రింటింగ్‌ను నిరోధించడానికి బదులుగా NaiveProxy వాడండి.

#### 1.12.23

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-rc.5

* NaiveProxy అవుట్‌బౌండ్‌కు `mipsle`, `mips64le`, `riscv64`, `loong64` మద్దతు జోడించబడింది

#### 1.12.22

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-rc.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.21

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-rc.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.20

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-rc.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.19

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-beta.8

* `auto_redirect` కోసం ఫాల్‌బ్యాక్ రూటింగ్ నియమం జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

సిస్టమ్ డిఫాల్ట్ నియమాల (32766: main, 32767: default) తర్వాత తనిఖీ చేసే ఫాల్‌బ్యాక్ iproute2 నియమం జోడించబడింది. సిస్టమ్ పట్టికల్లో రూట్ దొరకకపోతే ట్రాఫిక్ sing-box పట్టికకు చేరుతుంది.

`auto_redirect_iproute2_fallback_rule_index` ద్వారా నియమం సూచికను మార్చవచ్చు (డిఫాల్ట్: 32768).

#### 1.12.18

* `auto_redirect` కోసం ఫాల్‌బ్యాక్ రూటింగ్ నియమం జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

సిస్టమ్ డిఫాల్ట్ నియమాల (32766: main, 32767: default) తర్వాత తనిఖీ చేసే ఫాల్‌బ్యాక్ iproute2 నియమం జోడించబడింది. సిస్టమ్ పట్టికల్లో రూట్ దొరకకపోతే ట్రాఫిక్ sing-box పట్టికకు చేరుతుంది.

`auto_redirect_iproute2_fallback_rule_index` ద్వారా నియమం సూచికను మార్చవచ్చు (డిఫాల్ట్: 32768).

#### 1.13.0-beta.6

* uTLS v1.8.2కు అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఈ అప్‌డేట్‌లో Chrome 120+ ఫింగర్‌ప్రింట్‌లకు ప్యాడింగ్ ఎక్స్‌టెన్షన్ లేకపోయే సమస్య పరిష్కరించబడింది.

uTLS ఫింగర్‌ప్రింటింగ్ లోపాల గురించి డాక్యుమెంటేషన్‌లో హెచ్చరిక కూడా చేర్చాం. రూపకల్పనలోనే ఉన్న పరిమితుల కారణంగా సెన్సార్‌షిప్‌ను అధిగమించడానికి uTLSను సిఫార్సు చేయడం లేదు. TLS ఫింగర్‌ప్రింటింగ్‌ను నిరోధించడానికి బదులుగా NaiveProxy వాడండి.

#### 1.12.17

* uTLS v1.8.2కు అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఈ అప్‌డేట్‌లో Chrome 120+ ఫింగర్‌ప్రింట్‌లకు ప్యాడింగ్ ఎక్స్‌టెన్షన్ లేకపోయే సమస్య పరిష్కరించబడింది.

uTLS ఫింగర్‌ప్రింటింగ్ లోపాల గురించి డాక్యుమెంటేషన్‌లో హెచ్చరిక కూడా చేర్చాం. రూపకల్పనలోనే ఉన్న పరిమితుల కారణంగా సెన్సార్‌షిప్‌ను అధిగమించడానికి uTLSను సిఫార్సు చేయడం లేదు. TLS ఫింగర్‌ప్రింటింగ్‌ను నిరోధించడానికి బదులుగా NaiveProxy వాడండి.

#### 1.13.0-beta.5

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.16

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ద్వారా కాన్ఫిగరేషన్‌లను షేర్ చేయడానికి మద్దతు జోడించబడింది
* Android: Xposed ద్వారా VPN గుర్తింపును నిరోధించడానికి మద్దతు జోడించబడింది
* quic-go v0.59.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-beta.2

* డయల్ ఫీల్డ్‌లకు `bind_address_no_port` ఎంపిక జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

నిర్దిష్ట మూల చిరునామాకు బైండ్ చేస్తున్నప్పుడు Linux సాకెట్ ఎంపిక `IP_BIND_ADDRESS_NO_PORT`కు మద్దతు జోడించబడింది.

దీంతో అనేక కనెక్షన్‌లకు ఒకే మూల పోర్ట్‌ను మళ్లీ వాడవచ్చు. పెద్ద సంఖ్యలో ఏకకాల ప్రాక్సీ కనెక్షన్‌లను నిర్వహించే సామర్థ్యం పెరుగుతుంది.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#bind_address_no_port) చూడండి.

#### 1.13.0-beta.1

* Tailscale ఎండ్‌పాయింట్‌కు సిస్టమ్ ఇంటర్‌ఫేస్ మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Tailscale ఎండ్‌పాయింట్ ఇప్పుడు ట్రాఫిక్‌ను నేరుగా నిర్వహించడానికి సిస్టమ్ TUN ఇంటర్‌ఫేస్‌ను సృష్టించగలదు.

[Tailscale ఎండ్‌పాయింట్](/configuration/endpoint/tailscale/#system_interface) చూడండి.

#### 1.12.15

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.36

* quic-go వెర్షన్ v0.57.1కు తగ్గించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.35

* `auto_redirect`కు ప్రీ-మ్యాచ్ మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇప్పుడు `auto_redirect` ద్వారా రూటింగ్ నియమాల ఆధారంగా కొన్ని కనెక్షన్‌లకు sing-boxను దాటవేయవచ్చు.

ఈ సదుపాయం కోసం కొత్త `bypass` నియమ చర్య ప్రవేశపెట్టబడింది. ప్రీ-మ్యాచ్‌లో సరిపోలితే కనెక్షన్ sing-boxను దాటవేసి నేరుగా ఏర్పడుతుంది.

దీనికి `auto_redirect` ప్రారంభించిన Linux అవసరం.

[ప్రీ-మ్యాచ్](/configuration/shared/pre-match/), [నియమ చర్య](/configuration/route/rule_action/#bypass) చూడండి.

#### 1.13.0-alpha.34

* Chrome Root Store సర్టిఫికెట్ ఎంపిక జోడించబడింది **1**
* ACME DNS-01 ఛాలెంజ్ ప్రొవైడర్లకు కొత్త ఎంపికలు జోడించబడ్డాయి **2**
* Linux, Windowsలో Wi-Fi స్థితికి మద్దతు జోడించబడింది **3**
* naiveproxy 143.0.7499.109కు అప్‌డేట్ చేయబడింది
* quic-go v0.58.0కు అప్‌డేట్ చేయబడింది
* tailscale v1.92.4కు అప్‌డేట్ చేయబడింది
* go1.23కు మద్దతు నిలిపివేయబడింది **4**
* Android 5.0కు మద్దతు నిలిపివేయబడింది **5**

**1**:

ప్రస్తుత `mozilla`తో పాటు కొత్త సర్టిఫికెట్ స్టోర్ ఎంపికగా `chrome` జోడించబడింది. రెండు స్టోర్‌లూ చైనాకు చెందిన CA సర్టిఫికెట్‌లను వడపోసి తొలగిస్తాయి.

[సర్టిఫికెట్](/configuration/certificate/#store) చూడండి.

**2**:

[DNS-01 ఛాలెంజ్](/configuration/shared/dns01_challenge/) చూడండి.

**3**:

`wifi_ssid`, `wifi_bssid` ఆధారంగా రూటింగ్ నియమాలను అమలు చేయడానికి sing-box ఇప్పుడు Linux, Windowsలో Wi-Fi స్థితిని పర్యవేక్షించగలదు.

[Wi-Fi స్థితి](/configuration/shared/wifi-state/) చూడండి.

**4**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.13.0ను కంపైల్ చేయడానికి కనీసం Go 1.24 అవసరం.

**5**:

నిర్వహణ ఇబ్బందుల వల్ల Android 5.0కు మద్దతిచ్చే చివరి వెర్షన్ sing-box 1.13.0. ఇందులో కూడా ప్రత్యేక లెగసీ బిల్డ్ (`-legacy-android-5` ప్రత్యయంతో) ద్వారానే మద్దతు ఉంటుంది.

Termuxకు Android 7.0 లేదా తర్వాతి వెర్షన్ అవసరం కాబట్టి స్టాండ్‌అలోన్ బైనరీల కనీస Android వెర్షన్‌ను Android 6.0కు పెంచాం.

#### 1.12.14

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.33

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.32

* NaiveProxy అవుట్‌బౌండ్‌లో `certificate_public_key_sha256` ఎంపిక తొలగించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

స్వీయ సంతకం చేసిన సర్టిఫికెట్‌లు ట్రాఫిక్ ప్రవర్తనను గణనీయంగా మారుస్తాయి. దీంతో ట్రాఫిక్ విశ్లేషణను నిరోధించాలన్న NaiveProxy రూపకల్పన లక్ష్యం నెరవేరదు. ఈ కారణంగా, అలాగే నిర్వహణ వ్యయం దృష్ట్యా స్వీయ సంతకం చేసిన సర్టిఫికెట్‌ల వినియోగాన్ని సులభం చేయడానికి రూపొందించిన `certificate_public_key_sha256`కు మద్దతును కొనసాగించడానికి కారణం లేదు.

#### 1.13.0-alpha.31

* NaiveProxy అవుట్‌బౌండ్‌కు QUIC మద్దతు జోడించబడింది **1**
* NaiveProxyకి QUIC రద్దీ నియంత్రణ ఎంపిక జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

NaiveProxy అవుట్‌బౌండ్ ఇప్పుడు QUICకు మద్దతు ఇస్తుంది.

[NaiveProxy అవుట్‌బౌండ్](/configuration/outbound/naive/#quic) చూడండి.

**2**:

NaiveProxy ఇన్‌బౌండ్, అవుట్‌బౌండ్‌లలో ఇప్పుడు BBR, BBRv2తో సహా QUIC రద్దీ నియంత్రణ అల్గోరిథమ్‌లను కాన్ఫిగర్ చేయవచ్చు.

[NaiveProxy ఇన్‌బౌండ్](/configuration/inbound/naive/#quic_congestion_control), [NaiveProxy అవుట్‌బౌండ్](/configuration/outbound/naive/#quic_congestion_control) చూడండి.

#### 1.13.0-alpha.30

* NaiveProxy అవుట్‌బౌండ్‌కు ECH మద్దతు జోడించబడింది **1**
* `tls.ech.query_server_name` ఎంపిక జోడించబడింది **2**
* Windowsలో NaiveProxy అవుట్‌బౌండ్ సరిచేయబడింది **3**
* OpenAI Codex Multiplexer సేవ జోడించబడింది **4**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[NaiveProxy అవుట్‌బౌండ్](/configuration/outbound/naive/#tls) చూడండి.

**2**:

[TLS](/configuration/shared/tls/#query_server_name) చూడండి.

**3**:

ప్రతి Windows విడుదలలో ఇప్పుడు `libcronet.dll` ఉంటుంది. ఈ ఫైల్ `sing-box.exe` ఉన్న డైరెక్టరీలో లేదా `PATH`లో పేర్కొన్న డైరెక్టరీలో ఉండేలా చూసుకోండి.

**4**:

[OCM](/configuration/service/ocm) చూడండి.

#### 1.13.0-alpha.29

* NaiveProxy అవుట్‌బౌండ్‌కు UDP over TCP మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[NaiveProxy అవుట్‌బౌండ్](/configuration/outbound/naive/#udp_over_tcp) చూడండి.

#### 1.13.0-alpha.28

* NaiveProxy అవుట్‌బౌండ్ జోడించబడింది **1**
* డయల్ ఫీల్డ్‌లకు `disable_tcp_keep_alive`, `tcp_keep_alive`, `tcp_keep_alive_interval` ఎంపికలు జోడించబడ్డాయి **2**
* డిఫాల్ట్ TCP కీప్-అలైవ్ ప్రారంభ వ్యవధి 10 నిమిషాల నుండి 5 నిమిషాలకు మార్చబడింది
* quic-go v0.57.1కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Apple ప్లాట్‌ఫామ్‌లు, Android, Windows, కొన్ని Linux ఆర్కిటెక్చర్లలోనే అందుబాటులో ఉంది.

[NaiveProxy అవుట్‌బౌండ్](/configuration/outbound/naive/) చూడండి.

**2**:

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#tcp_keep_alive) చూడండి.

* __దురదృష్టవశాత్తూ సాంకేతికేతర కారణాల వల్ల ప్రస్తుతం macOS క్లయింట్ స్టాండ్‌అలోన్ వెర్షన్‌కు నోటరైజేషన్ పొందలేకపోతున్నాం. సిస్టమ్ ఎక్స్‌టెన్షన్‌లు పనిచేయడానికి సంతకాలు తప్పనిసరి కాబట్టి దీని విడుదలను తాత్కాలికంగా నిలిపివేయాల్సి వచ్చింది.__

__App Store విడుదల సమస్యను పరిష్కరించి కొత్త స్టాండ్‌అలోన్ డెస్క్‌టాప్ క్లయింట్‌ను విడుదల చేయాలని భావిస్తున్నాం. అప్పటివరకు TestFlightలోని క్లయింట్‌లు మాత్రమే అందుబాటులో ఉంటాయి (మీకు Apple Developer Program సభ్యత్వం ఉండి సోర్స్ కోడ్ నుండి కంపైల్ చేసుకుంటే తప్ప).__

#### 1.12.13

* Naive ఇన్‌బౌండ్ సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

__దురదృష్టవశాత్తూ సాంకేతికేతర కారణాల వల్ల ప్రస్తుతం macOS క్లయింట్ స్టాండ్‌అలోన్ వెర్షన్‌కు నోటరైజేషన్ పొందలేకపోతున్నాం. సిస్టమ్ ఎక్స్‌టెన్షన్‌లు పనిచేయడానికి సంతకాలు తప్పనిసరి కాబట్టి దీని విడుదలను తాత్కాలికంగా నిలిపివేయాల్సి వచ్చింది.__

__App Store విడుదల సమస్యను పరిష్కరించి కొత్త స్టాండ్‌అలోన్ డెస్క్‌టాప్ క్లయింట్‌ను విడుదల చేయాలని భావిస్తున్నాం. అప్పటివరకు TestFlightలోని క్లయింట్‌లు మాత్రమే అందుబాటులో ఉంటాయి (మీకు Apple Developer Program సభ్యత్వం ఉండి సోర్స్ కోడ్ నుండి కంపైల్ చేసుకుంటే తప్ప).__

#### 1.12.12

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.26

* quic-go v0.55.0కు అప్‌డేట్ చేయబడింది
* Hysteria2లో మెమరీ లీక్ సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.11

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.24

* Claude Code Multiplexer సేవ జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

CCM (Claude Code Multiplexer) సేవ ద్వారా మీ స్థానిక Claude Code సబ్‌స్క్రిప్షన్‌ను అనుకూల టోకెన్‌లతో రిమోట్‌గా వాడవచ్చు. దీంతో రిమోట్ క్లయింట్‌లలో OAuth ప్రామాణీకరణ అవసరం ఉండదు.

[CCM](/configuration/service/ccm) చూడండి.

#### 1.13.0-alpha.23

* MPTCPతో అనుకూలత సమస్య పరిష్కరించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

అనుకూలత సమస్యలను పరిష్కరించడానికి `auto_redirect` ఇప్పుడు డిఫాల్ట్‌గా MPTCP కనెక్షన్‌లను తిరస్కరిస్తుంది. అయితే కొత్త `exclude_mptcp` ఎంపికతో వాటిని sing-boxను దాటవేసేలా మార్చవచ్చు.

[TUN](/configuration/inbound/tun/#exclude_mptcp) చూడండి.

#### 1.13.0-alpha.22

* uTLS v1.8.1కు అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

అనుకరించిన Chrome ఫింగర్‌ప్రింట్‌లు గుర్తించబడటానికి దారితీసే కీలక సమస్యను ఈ అప్‌డేట్ పరిష్కరిస్తుంది. <https://github.com/refraction-networking/utls/pull/375> చూడండి.

#### 1.12.10

* uTLS v1.8.1కు అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

అనుకరించిన Chrome ఫింగర్‌ప్రింట్‌లు గుర్తించబడటానికి దారితీసే కీలక సమస్యను ఈ అప్‌డేట్ పరిష్కరిస్తుంది. <https://github.com/refraction-networking/utls/pull/375> చూడండి.

#### 1.13.0-alpha.21

* క్లయింట్ ఎంపికల్లో mTLS మద్దతు లేకపోవడం సరిచేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

[TLS](/configuration/shared/tls/) చూడండి.

#### 1.12.9

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.16

* TLS ఎంపికలకు కర్వ్ ప్రాధాన్యతలు, పిన్ చేసిన పబ్లిక్ కీ SHA256, mTLS జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

[TLS](/configuration/shared/tls/) చూడండి.

#### 1.13.0-alpha.15

* quic-go v0.54.0కు అప్‌డేట్ చేయబడింది
* gVisor v20250811కు అప్‌డేట్ చేయబడింది
* Tailscale v1.86.5కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.8

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.11

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.5

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.13.0-alpha.10

* kTLS మద్దతు మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

uTLS మినహా ఇతర అనుకూల TLS అమలులతో ఇప్పుడు kTLS పనిచేస్తుంది.

#### 1.12.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.0

* DNS సర్వర్లు పునర్వ్యవస్థీకరించబడ్డాయి **1**
* డొమైన్ రిజల్వర్ ఎంపికలు జోడించబడ్డాయి**2**
* రూట్ ఎంపికలు, అవుట్‌బౌండ్ TLS ఎంపికలకు TLS ఫ్రాగ్మెంట్/రికార్డ్ ఫ్రాగ్మెంట్ మద్దతు జోడించబడింది **3**
* సర్టిఫికెట్ ఎంపికలు జోడించబడ్డాయి **4**
* Tailscale ఎండ్‌పాయింట్, DNS సర్వర్ జోడించబడ్డాయి **5**
* go1.22కు మద్దతు నిలిపివేయబడింది **6**
* AnyTLS ప్రోటోకాల్ జోడించబడింది **7**
* ప్రామాణిక లైబ్రరీలోని ECH అమలుకు మైగ్రేట్ చేయబడింది **8**
* NTP స్నిఫర్ జోడించబడింది **9**
* ShadowTLS ఇన్‌బౌండ్‌కు వైల్డ్‌కార్డ్ SNI మద్దతు జోడించబడింది **10**
* `auto_redirect` మెరుగుపరచబడింది **11**
* లిజెనర్లకు నియంత్రణ ఎంపికలు జోడించబడ్డాయి **12**
* DERP సేవ జోడించబడింది **13**
* Resolved సేవ, DNS సర్వర్ జోడించబడ్డాయి **14**
* SSM API సేవ జోడించబడింది **15**
* TUNకు లూప్‌బ్యాక్ చిరునామా మద్దతు జోడించబడింది **16**
* Apple ప్లాట్‌ఫామ్‌లలో TUN పనితీరు మెరుగుపరచబడింది **17**
* quic-go v0.52.0కు అప్‌డేట్ చేయబడింది
* gVisor 20250319.0కు అప్‌డేట్ చేయబడింది
* స్టోర్‌లలో గ్రాఫికల్ క్లయింట్‌ల స్థితి అప్‌డేట్ చేయబడింది **18**

**1**:

మెరుగైన పనితీరు, విస్తరణ సామర్థ్యం కోసం DNS సర్వర్లు పునర్వ్యవస్థీకరించబడ్డాయి.

[DNS సర్వర్](/configuration/dns/server/) చూడండి.

మైగ్రేషన్ కోసం [కొత్త DNS సర్వర్ ఫార్మాట్‌లకు మైగ్రేట్ చేయడం](/migration/#కొత్త-dns-సర్వర్-ఫార్మాట్లకు-మైగ్రేట్-చేయండి-migrate-to-new-dns-server-formats) చూడండి.

పాత ఫార్మాట్‌లతో అనుకూలత sing-box 1.14.0లో తొలగించబడుతుంది.

**2**:

పాత `outbound` DNS నియమాలు ఉపసంహరణకు గుర్తించబడ్డాయి. వాటి స్థానంలో కొత్త `domain_resolver` ఎంపికను వాడవచ్చు.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#domain_resolver), [రూట్](/configuration/route/#default_domain_resolver) చూడండి.

మైగ్రేషన్ కోసం [అవుట్‌బౌండ్ DNS నియమ అంశాలను డొమైన్ రిజల్వర్‌కు మైగ్రేట్ చేయడం](/migration/#అవుట్బౌండ్-dns-నియమ-అంశాలను-డొమైన్-రిజాల్వర్కు-మైగ్రేట్-చేయండి-migrate-outbound-dns-rule-items-to-domain-resolver) చూడండి.

**3**:

[రూట్ చర్య](/configuration/route/rule_action/#tls_fragment), [TLS](/configuration/shared/tls/) చూడండి.

**4**:

కొత్త సర్టిఫికెట్ ఎంపికలతో విశ్వసనీయ X509 CA సర్టిఫికెట్‌ల డిఫాల్ట్ జాబితాను నిర్వహించవచ్చు.

సిస్టమ్ సర్టిఫికెట్ జాబితాలో Android విశ్వసనీయ సర్టిఫికెట్‌లను Go సరిగ్గా చదవని సమస్య పరిష్కరించబడింది.

బదులుగా Mozilla Included Listను వాడవచ్చు లేదా మీరే విశ్వసనీయ సర్టిఫికెట్‌లు జోడించవచ్చు.

[సర్టిఫికెట్](/configuration/certificate/) చూడండి.

**5**:

[Tailscale](/configuration/endpoint/tailscale/) చూడండి.

**6**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.12.0ను కంపైల్ చేయడానికి కనీసం Go 1.23 అవసరం.

Windows 7 వినియోగదారుల కోసం లెగసీ బైనరీలను Go 1.23, [MetaCubeX/go](https://github.com/MetaCubeX/go) ప్యాచ్‌లతో కంపైల్ చేయడం కొనసాగిస్తున్నాం.

**7**:

కొత్త AnyTLS ప్రోటోకాల్ TLS ప్రాక్సీ ట్రాఫిక్ ప్రత్యేక లక్షణాలను తగ్గిస్తుందని దీని రూపకర్తలు చెబుతున్నారు. ఇందులో కొత్త మల్టీప్లెక్సింగ్ విధానం ఉంది.

[AnyTLS ఇన్‌బౌండ్](/configuration/inbound/anytls/), [AnyTLS అవుట్‌బౌండ్](/configuration/outbound/anytls/) చూడండి.

**8**:

[TLS](/configuration/shared/tls) చూడండి.

`with_ech` బిల్డ్ ట్యాగ్ ఇకపై అవసరం లేకపోవడంతో తొలగించబడింది.

**9**:

[ప్రోటోకాల్ స్నిఫింగ్](/configuration/route/sniff/) చూడండి.

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) చూడండి.

**11**:

ఇప్పుడు `auto_redirect` TUN, Docker బ్రిడ్జ్ నెట్‌వర్క్‌ల మధ్య అనుకూలత సమస్యలను పరిష్కరిస్తుంది. [TUN](/configuration/inbound/tun/#auto_redirect) చూడండి.

**12**:

ఇప్పుడు మీరు లిజెన్ ఫీల్డ్‌లలో `bind_interface`, `routing_mark`, `reuse_addr`లను సెట్ చేయవచ్చు.

[లిజెన్ ఫీల్డ్‌లు](/configuration/shared/listen/) చూడండి.

**13**:

DERP సేవ అనేది [derper](https://pkg.go.dev/tailscale.com/cmd/derper) మాదిరిగానే Tailscale DERP సర్వర్.

[DERP సేవ](/configuration/service/derp/) చూడండి.

**14**:

Resolved సేవ అనేది ఇతర ప్రోగ్రామ్‌ల (ఉదా. NetworkManager) నుండి DNS సెట్టింగ్‌లను స్వీకరించి DNS రిజల్యూషన్‌ను అందించేందుకు systemd-resolved DBUSను అనుకరించే సేవ.

[Resolved సేవ](/configuration/service/resolved/), [Resolved DNS సర్వర్](/configuration/dns/server/resolved/) చూడండి.

**15**:

SSM API సేవ అనేది Shadowsocks సర్వర్‌లను నిర్వహించే RESTful API సర్వర్.

[SSM API సేవ](/configuration/service/ssm-api/) చూడండి.

**16**:

TUN ఇప్పుడు SideStore వారి StosVPNను అమలు చేస్తుంది.

[TUN](/configuration/inbound/tun/#loopback_address) చూడండి.

**17**:

Apple ప్లాట్‌ఫామ్‌లలో, ముఖ్యంగా gVisor స్టాక్‌లో TUN ఇన్‌బౌండ్ పనితీరును గణనీయంగా మెరుగుపరిచాం.

M4 MacBook Proలో [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) ఉపయోగించి చేసిన పరీక్షల ఫలితాలు కింద ఉన్నాయి.

| వెర్షన్ | స్టాక్ | MTU | అప్‌లోడ్ | డౌన్‌లోడ్ |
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

App Store, Play Storeలో మా sing-box యాప్‌లను అప్‌డేట్ చేయడంలో సమస్యలు కొనసాగుతున్నాయి. యాప్‌లను తిరగరాసి మళ్లీ సమర్పించేవరకు వాటిని పునరుద్ధరించడం అసాధ్యమని భావిస్తున్నాం. అందుకే ఈ విడుదల తర్వాత కొత్త సమాచారం ఉంటేనే మళ్లీ ఈ విషయం ప్రస్తావిస్తాం.

### 1.11.15

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.32

* Apple ప్లాట్‌ఫామ్‌లలో TUN పనితీరు మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Apple ప్లాట్‌ఫామ్‌లలో, ముఖ్యంగా gVisor స్టాక్‌లో TUN ఇన్‌బౌండ్ పనితీరును గణనీయంగా మెరుగుపరిచాం.

### 1.11.14

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.24

* `tls_fragment`, `tls_record_fragment`లను ఒకేసారి ప్రారంభించవచ్చు **1**
* TLS క్లయింట్ కాన్ఫిగరేషన్‌కు కూడా ఫ్రాగ్మెంట్ ఎంపికలు జోడించబడ్డాయి **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

డీబగ్గింగ్ కోసం మాత్రమే. రికార్డ్ ఫ్రాగ్మెంటేషన్ పనిచేస్తే దీన్ని నిలిపివేయాలని సిఫార్సు చేస్తున్నాం.

[రూట్ చర్య](/configuration/route/rule_action/#tls_fragment) చూడండి.

**2**:

[TLS](/configuration/shared/tls/) చూడండి.

#### 1.12.0-beta.23

* TUNకు లూప్‌బ్యాక్ చిరునామా మద్దతు జోడించబడింది **1**
* ssm-apiకి కాష్ మద్దతు జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

TUN ఇప్పుడు SideStore వారి StosVPNను అమలు చేస్తుంది.

[TUN](/configuration/inbound/tun/#loopback_address) చూడండి.

**2**:

[SSM API సేవ](/configuration/service/ssm-api/#cache_path) చూడండి.

#### 1.12.0-beta.21

* DERP సేవలో `home` ఎంపిక లేకపోయే సమస్య పరిష్కరించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

derperలోని `-home` ఫ్లాగ్ మాదిరిగానే ఇప్పుడు DERP హోమ్ పేజీలో ఏమి చూపాలో ఎంచుకోవచ్చు.

[DERP](/configuration/service/derp/#home) చూడండి.

### 1.11.13

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.17

* quic-go v0.52.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.0-beta.15

* DERP సేవ జోడించబడింది **1**
* Resolved సేవ, DNS సర్వర్ జోడించబడ్డాయి **2**
* SSM API సేవ జోడించబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

DERP సేవ అనేది [derper](https://pkg.go.dev/tailscale.com/cmd/derper) మాదిరిగానే Tailscale DERP సర్వర్.

[DERP సేవ](/configuration/service/derp/) చూడండి.

**2**:

Resolved సేవ అనేది ఇతర ప్రోగ్రామ్‌ల (ఉదా. NetworkManager) నుండి DNS సెట్టింగ్‌లను స్వీకరించి DNS రిజల్యూషన్‌ను అందించేందుకు systemd-resolved DBUSను అనుకరించే సేవ.

[Resolved సేవ](/configuration/service/resolved/), [Resolved DNS సర్వర్](/configuration/dns/server/resolved/) చూడండి.

**3**:

SSM API సేవ అనేది Shadowsocks సర్వర్‌లను నిర్వహించే RESTful API సర్వర్.

[SSM API సేవ](/configuration/service/ssm-api/) చూడండి.

### 1.11.11

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.13

* TLS రికార్డ్ ఫ్రాగ్మెంట్ రూట్ ఎంపికలు జోడించబడ్డాయి **1**
* Tailscaleలో లేకపోయిన `accept_routes` ఎంపిక జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[రూట్ చర్య](/configuration/route/rule_action/#tls_record_fragment) చూడండి.

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) చూడండి.

#### 1.12.0-beta.10

* లిజెనర్లకు నియంత్రణ ఎంపికలు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇప్పుడు మీరు లిజెన్ ఫీల్డ్‌లలో `bind_interface`, `routing_mark`, `reuse_addr`లను సెట్ చేయవచ్చు.

[లిజెన్ ఫీల్డ్‌లు](/configuration/shared/listen/) చూడండి.

### 1.11.10

* `block` అవుట్‌బౌండ్ ఉపసంహరణ నిర్ణయం వెనక్కి తీసుకోబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

సెలెక్టర్లలో `block` అవుట్‌బౌండ్ వాడకానికి ఇంకా ప్రత్యామ్నాయం లేదు. భవిష్యత్తులో ప్రత్యామ్నాయం అందుబాటులోకి వచ్చేవరకు `block` అవుట్‌బౌండ్ ఉపసంహరణ నిర్ణయాన్ని తాత్కాలికంగా వెనక్కి తీసుకున్నాం.

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.9

* quic-go v0.51.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.11.9

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.5

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.11.8

* `auto_redirect` మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇప్పుడు `auto_redirect` TUN, Docker బ్రిడ్జ్ నెట్‌వర్క్‌ల మధ్య అనుకూలత సమస్యలను పరిష్కరిస్తుంది. [TUN](/configuration/inbound/tun/#auto_redirect) చూడండి.

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.3

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.11.7

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-beta.1

* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇప్పుడు `auto_redirect` TUN, Docker బ్రిడ్జ్ నెట్‌వర్క్‌ల మధ్య అనుకూలత సమస్యలను పరిష్కరిస్తుంది. [TUN](/configuration/inbound/tun/#auto_redirect) చూడండి.

### 1.11.6

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-alpha.19

* gVisor 20250319.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.0-alpha.18

* ShadowTLS ఇన్‌బౌండ్‌కు వైల్డ్‌కార్డ్ SNI మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) చూడండి.

#### 1.12.0-alpha.17

* NTP స్నిఫర్ జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[ప్రోటోకాల్ స్నిఫింగ్](/configuration/route/sniff/) చూడండి.

#### 1.12.0-alpha.16

* `domain_resolver` ప్రవర్తన అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఒకే DNS సర్వర్‌ను కాన్ఫిగర్ చేసినప్పుడు `route.default_domain_resolver` లేదా `outbound.domain_resolver` ఇప్పుడు ఐచ్ఛికం.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#domain_resolver) చూడండి.

### 1.11.5

* దోష పరిష్కారాలు, మెరుగుదలలు

_మేము నియమాలను ఉల్లంఘించామని సమీక్షకులు పొరపాటుగా నిర్ధారించడంతో తాత్కాలికంగా App Storeలో sing-box యాప్‌లను అప్‌డేట్ చేయలేకపోతున్నాం (TestFlight వినియోగదారులపై ప్రభావం లేదు)._

#### 1.12.0-alpha.13

* `predefined` DNS సర్వర్ DNS నియమ చర్యకు తరలించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[DNS నియమ చర్య](/configuration/dns/rule_action/#predefined) చూడండి.

### 1.11.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.0-alpha.11

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.0-alpha.10

* AnyTLS ప్రోటోకాల్ జోడించబడింది **1**
* `resolve` రూట్ చర్య మెరుగుపరచబడింది **2**
* ప్రామాణిక లైబ్రరీలోని ECH అమలుకు మైగ్రేట్ చేయబడింది **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త AnyTLS ప్రోటోకాల్ TLS ప్రాక్సీ ట్రాఫిక్ ప్రత్యేక లక్షణాలను తగ్గిస్తుందని దీని రూపకర్తలు చెబుతున్నారు. ఇందులో కొత్త మల్టీప్లెక్సింగ్ విధానం ఉంది.

[AnyTLS ఇన్‌బౌండ్](/configuration/inbound/anytls/), [AnyTLS అవుట్‌బౌండ్](/configuration/outbound/anytls/) చూడండి.

**2**:

ఇప్పుడు `resolve` రూట్ చర్య కూడా DNS రూట్ చర్యల మాదిరిగానే `disable_cache`, ఇతర ఎంపికలను అంగీకరిస్తుంది. [రూట్ చర్య](/configuration/route/rule_action) చూడండి.

**3**:

[TLS](/configuration/shared/tls) చూడండి.

`with_ech` బిల్డ్ ట్యాగ్ ఇకపై అవసరం లేకపోవడంతో తొలగించబడింది.

#### 1.12.0-alpha.7

* Tailscale DNS సర్వర్ జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Tailscale](/configuration/dns/server/tailscale/) చూడండి.

#### 1.12.0-alpha.6

* Tailscale ఎండ్‌పాయింట్ జోడించబడింది **1**
* go1.22కు మద్దతు నిలిపివేయబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Tailscale](/configuration/endpoint/tailscale/) చూడండి.

**2**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.12.0ను కంపైల్ చేయడానికి కనీసం Go 1.23 అవసరం.

Windows 7 వినియోగదారుల కోసం లెగసీ బైనరీలను Go 1.23, [MetaCubeX/go](https://github.com/MetaCubeX/go) ప్యాచ్‌లతో కంపైల్ చేయడం కొనసాగిస్తున్నాం.

### 1.11.3

* దోష పరిష్కారాలు, మెరుగుదలలు

_నిరంతర ఇంటిగ్రేషన్ ప్రక్రియలో లోపం వల్ల తప్పు బైనరీలు విడుదలయ్యాయి. అందుకే ఈ వెర్షన్ 1.11.2ను భర్తీ చేస్తుంది._

#### 1.12.0-alpha.5

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.11.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.0-alpha.2

* quic-go v0.49.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.12.0-alpha.1

* DNS సర్వర్లు పునర్వ్యవస్థీకరించబడ్డాయి **1**
* డొమైన్ రిజల్వర్ ఎంపికలు జోడించబడ్డాయి**2**
* TLS ఫ్రాగ్మెంట్ రూట్ ఎంపికలు జోడించబడ్డాయి **3**
* సర్టిఫికెట్ ఎంపికలు జోడించబడ్డాయి **4**

**1**:

మెరుగైన పనితీరు, విస్తరణ సామర్థ్యం కోసం DNS సర్వర్లు పునర్వ్యవస్థీకరించబడ్డాయి.

[DNS సర్వర్](/configuration/dns/server/) చూడండి.

మైగ్రేషన్ కోసం [కొత్త DNS సర్వర్ ఫార్మాట్‌లకు మైగ్రేట్ చేయడం](/migration/#కొత్త-dns-సర్వర్-ఫార్మాట్లకు-మైగ్రేట్-చేయండి-migrate-to-new-dns-server-formats) చూడండి.

పాత ఫార్మాట్‌లతో అనుకూలత sing-box 1.14.0లో తొలగించబడుతుంది.

**2**:

పాత `outbound` DNS నియమాలు ఉపసంహరణకు గుర్తించబడ్డాయి. వాటి స్థానంలో కొత్త `domain_resolver` ఎంపికను వాడవచ్చు.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#domain_resolver), [రూట్](/configuration/route/#default_domain_resolver) చూడండి.

మైగ్రేషన్ కోసం [అవుట్‌బౌండ్ DNS నియమ అంశాలను డొమైన్ రిజల్వర్‌కు మైగ్రేట్ చేయడం](/migration/#అవుట్బౌండ్-dns-నియమ-అంశాలను-డొమైన్-రిజాల్వర్కు-మైగ్రేట్-చేయండి-migrate-outbound-dns-rule-items-to-domain-resolver) చూడండి.

**3**:

కొత్త TLS ఫ్రాగ్మెంట్ రూట్ ఎంపికలతో ఫైర్‌వాల్‌లను దాటడానికి TLS హ్యాండ్‌షేక్‌లను భాగాలుగా విభజించవచ్చు.

ఈ ఫీచర్ **ప్లెయిన్‌టెక్స్ట్ ప్యాకెట్ మ్యాచింగ్** ఆధారంగా పనిచేసే సాధారణ ఫైర్‌వాల్‌లను దాటడానికి ఉద్దేశించింది. వాస్తవ సెన్సార్‌షిప్‌ను అధిగమించడానికి దీన్ని వాడకూడదు.

పనితీరును దృష్టిలో పెట్టుకుని రూపొందించినది కాదు కాబట్టి దీన్ని అన్ని కనెక్షన్‌లకు వర్తింపజేయకండి. బ్లాక్ చేసినట్లు తెలిసిన సర్వర్ పేర్లకే పరిమితం చేయండి.

[రూట్ చర్య](/configuration/route/rule_action/#tls_fragment) చూడండి.

**4**:

కొత్త సర్టిఫికెట్ ఎంపికలతో విశ్వసనీయ X509 CA సర్టిఫికెట్‌ల డిఫాల్ట్ జాబితాను నిర్వహించవచ్చు.

సిస్టమ్ సర్టిఫికెట్ జాబితాలో Android విశ్వసనీయ సర్టిఫికెట్‌లను Go సరిగ్గా చదవని సమస్య పరిష్కరించబడింది.

బదులుగా Mozilla Included Listను వాడవచ్చు లేదా మీరే విశ్వసనీయ సర్టిఫికెట్‌లు జోడించవచ్చు.

[సర్టిఫికెట్](/configuration/certificate/) చూడండి.

### 1.11.0

1.10 నుండి ముఖ్యమైన మార్పులు:

* నియమ చర్యల పరిచయం **1**
* TUN అనుకూలత మెరుగుపరచబడింది **3**
* రూట్ ఎంపికలు రూట్ చర్యల్లో విలీనం చేయబడ్డాయి **4**
* `network_type`, `network_is_expensive`, `network_is_constrainted` నియమ అంశాలు జోడించబడ్డాయి **5**
* బహుళ నెట్‌వర్క్‌ల ద్వారా డయలింగ్ జోడించబడింది **6**
* `cache_capacity` DNS ఎంపిక జోడించబడింది **7**
* `override_address`, `override_port` రూట్ ఎంపికలు జోడించబడ్డాయి **8**
* WireGuard అవుట్‌బౌండ్‌ను ఎండ్‌పాయింట్‌గా అప్‌గ్రేడ్ చేయడం జరిగింది **9**
* WireGuardకు UDP GSO మద్దతు జోడించబడింది
* GSO పరిస్థితులకు అనుగుణంగా మారేలా చేయబడింది **10**
* UDP టైమ్‌అవుట్ రూట్ ఎంపిక జోడించబడింది **11**
* Hysteria2కు మరిన్ని మాస్క్వెరేడ్ ఎంపికలు జోడించబడ్డాయి **12**
* `rule-set merge` ఆదేశం జోడించబడింది
* Hysteria2కు పోర్ట్ హాపింగ్ మద్దతు జోడించబడింది **13**
* Hysteria2 `ignore_client_bandwidth` ప్రవర్తనలో మార్పు **14**

**1**:

కొత్త నియమ చర్యలు పాత ఇన్‌బౌండ్ ఫీల్డ్‌లను, ప్రత్యేక అవుట్‌బౌండ్ ఫీల్డ్‌లను భర్తీ చేస్తాయి. వీటిని ప్రీ-మ్యాచింగ్ **2** కోసం వాడవచ్చు.

[నియమం](/configuration/route/rule/), [నియమ చర్య](/configuration/route/rule_action/), [DNS నియమం](/configuration/dns/rule/), [DNS నియమ చర్య](/configuration/dns/rule_action/) చూడండి.

మైగ్రేషన్ కోసం [పాత ప్రత్యేక అవుట్‌బౌండ్‌లను నియమ చర్యలకు మార్చడం](/migration/#లెగసీ-ప్రత్యేక-అవుట్బౌండ్లను-నియమ-చర్యలకు-మైగ్రేట్-చేయండి-migrate-legacy-special-outbounds-to-rule-actions), [పాత ఇన్‌బౌండ్ ఫీల్డ్‌లను నియమ చర్యలకు మార్చడం](/migration/#లెగసీ-ఇన్బౌండ్-ఫీల్డ్లను-నియమ-చర్యలకు-మైగ్రేట్-చేయండి-migrate-legacy-inbound-fields-to-rule-actions), [పాత DNS రూట్ ఎంపికలను నియమ చర్యలకు మార్చడం](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) చూడండి.

**2**:

Surge ప్రీ-మ్యాచింగ్ మాదిరిగానే ఉంటుంది.

ముఖ్యంగా TUN అనుకూలతను మెరుగుపరచడానికి కొత్త నియమ చర్యలతో కనెక్షన్ ఏర్పడకముందే TCP RST (TCP కనెక్షన్‌లకు) లేదా ICMP పోర్ట్ అన్‌రీచబుల్ (UDP ప్యాకెట్‌లకు) పంపి కనెక్షన్‌లను తిరస్కరించవచ్చు.

[నియమ చర్య](/configuration/route/rule_action/) చూడండి.

**3**:

`gvisor` TUN స్టాక్ ప్రారంభించి ఉంటే అభ్యర్థన రూటింగ్ దాటినా అవుట్‌బౌండ్ కనెక్షన్ ఏర్పడటం విఫలమైతే అసలు కనెక్షన్‌ను ఏర్పాటు చేయాల్సిన అవసరం లేదు. బదులుగా TCP RST పంపబడుతుంది.

**4**:

DNS రూట్ చర్యల్లోని రూట్ ఎంపికలను ఇకపై ఉపసంహరణకు గుర్తించినవిగా పరిగణించం. [DNS రూట్ చర్య](/configuration/dns/rule_action/) చూడండి.

అలాగే ఇప్పుడు రూట్ చర్యలో `udp_disable_domain_unmapping`, `udp_connect`లను కూడా కాన్ఫిగర్ చేయవచ్చు. [రూట్ చర్య](/configuration/route/rule_action/) చూడండి.

**5**:

గ్రాఫికల్ క్లయింట్‌లలో కొత్త రూటింగ్ నియమ అంశాలతో నెట్‌వర్క్ రకం (Wi-Fi, మొబైల్ మొదలైనవి), నెట్‌వర్క్ ఖరీదైనదా, తక్కువ డేటా మోడ్ ప్రారంభించారా అనే వాటి ఆధారంగా సరిపోల్చవచ్చు.

[రూట్ నియమం](/configuration/route/rule/), [DNS రూట్ నియమం](/configuration/dns/rule/), [హెడ్‌లెస్ నియమం](/configuration/rule-set/headless-rule/) చూడండి.

**6**:

Surge వ్యూహం మాదిరిగానే ఉంటుంది.

కొత్త ఎంపికలతో అనేక నెట్‌వర్క్ ఇంటర్‌ఫేస్‌ల ద్వారా కనెక్ట్ కావచ్చు. ఒక రకం ఇంటర్‌ఫేస్‌కు ప్రాధాన్యమివ్వవచ్చు లేదా దాన్నే వాడవచ్చు. ఇతర ఇంటర్‌ఫేస్‌లకు మారడానికి టైమ్‌అవుట్ సెట్ చేయవచ్చు.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#network_strategy), [నియమ చర్య](/configuration/route/rule_action/#network_strategy), [రూట్](/configuration/route/#default_network_strategy) చూడండి.

**7**:

[DNS](/configuration/dns/#cache_capacity) చూడండి.

**8**:

[నియమ చర్య](/configuration/route/rule_action/#override_address), [గమ్యస్థానాన్ని ఓవర్‌రైడ్ చేసే ఫీల్డ్‌లను రూట్ ఎంపికలకు మార్చడం](/migration/#గమ్యస్థాన-ఓవర్రైడ్-ఫీల్డ్లను-రూట్-ఎంపికలకు-మైగ్రేట్-చేయండి-migrate-destination-override-fields-to-route-options) చూడండి.

**9**:

కొత్త WireGuard ఎండ్‌పాయింట్ ఇన్‌బౌండ్, అవుట్‌బౌండ్ సామర్థ్యాలను కలుపుతుంది. పాత అవుట్‌బౌండ్ sing-box 1.13.0లో తొలగించబడుతుంది.

[ఎండ్‌పాయింట్](/configuration/endpoint/), [WireGuard ఎండ్‌పాయింట్](/configuration/endpoint/wireguard/), [WireGuard అవుట్‌బౌండ్ ఫీల్డ్‌లను రూట్ ఎంపికలకు మార్చడం](/migration/#wireguard-అవుట్బౌండ్ను-ఎండ్పాయింట్కు-మైగ్రేట్-చేయండి-migrate-wireguard-outbound-to-endpoint) చూడండి.

**10**:

WireGuard అవుట్‌బౌండ్, ఎండ్‌పాయింట్‌లకు GSO అందుబాటులో ఉన్నప్పుడు ఆటోమేటిక్‌గా ప్రారంభమవుతుంది. [WireGuard అవుట్‌బౌండ్](/configuration/outbound/wireguard/#gso) చూడండి.

TUNలో GSO తొలగించబడింది. [ఉపసంహరించిన ఫీచర్లు](/deprecated/#tun-లో-gso-ఎంపిక-gso-option-in-tun) చూడండి.

**11**:

[నియమ చర్య](/configuration/route/rule_action/#udp_timeout) చూడండి.

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) చూడండి.

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) చూడండి.

**14**:

`up_mbps`, `down_mbps` సెట్ చేసినప్పుడు `ignore_client_bandwidth` క్లయింట్‌లు BBR రద్దీ నియంత్రణను వాడకుండా నిరోధిస్తుంది.

### 1.10.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-beta.20

* Hysteria2 `ignore_client_bandwidth` ప్రవర్తనలో మార్పు **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`up_mbps`, `down_mbps` సెట్ చేసినప్పుడు `ignore_client_bandwidth` క్లయింట్‌లు BBR రద్దీ నియంత్రణను వాడకుండా నిరోధిస్తుంది.

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) చూడండి.

#### 1.11.0-beta.17

* Hysteria2కు పోర్ట్ హాపింగ్ మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) చూడండి.

#### 1.11.0-beta.14

* రూట్‌లకు చేర్చాల్సిన లేదా మినహాయించాల్సిన రూట్ చిరునామా సెట్‌లను జోడించవచ్చు **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`auto_redirect` ప్రారంభించకపోతే `route[_exclude]_address_set` నేరుగా TUN రూట్‌లకు జోడించబడుతుంది (`route[_exclude]_address`కు సమానం).

Android VpnService పెద్ద సంఖ్యలో రూట్‌లను నిర్వహించలేకపోవడం (DeadSystemException) వల్ల ఇది **Android గ్రాఫికల్ క్లయింట్‌లో పనిచేయదు**. మిగతా అన్ని కమాండ్ లైన్ క్లయింట్‌లు, Apple ప్లాట్‌ఫామ్‌లలో సరిగ్గా పనిచేస్తుంది.

[route_address_set](/configuration/inbound/tun/#route_address_set), [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) చూడండి.

#### 1.11.0-beta.12

* `rule-set merge` ఆదేశం జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-beta.3

* Hysteria2కు మరిన్ని మాస్క్వెరేడ్ ఎంపికలు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) చూడండి.

#### 1.11.0-alpha.25

* quic-go v0.48.2కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-alpha.22

* UDP టైమ్‌అవుట్ రూట్ ఎంపిక జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[నియమ చర్య](/configuration/route/rule_action/#udp_timeout) చూడండి.

#### 1.11.0-alpha.20

* WireGuardకు UDP GSO మద్దతు జోడించబడింది
* GSO పరిస్థితులకు అనుగుణంగా మారేలా చేయబడింది **1**

**1**:

WireGuard అవుట్‌బౌండ్, ఎండ్‌పాయింట్‌లకు GSO అందుబాటులో ఉన్నప్పుడు ఆటోమేటిక్‌గా ప్రారంభమవుతుంది. [WireGuard అవుట్‌బౌండ్](/configuration/outbound/wireguard/#gso) చూడండి.

TUNలో GSO తొలగించబడింది. [ఉపసంహరించిన ఫీచర్లు](/deprecated/#tun-లో-gso-ఎంపిక-gso-option-in-tun) చూడండి.

#### 1.11.0-alpha.19

* WireGuard అవుట్‌బౌండ్‌ను ఎండ్‌పాయింట్‌గా అప్‌గ్రేడ్ చేయడం జరిగింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త WireGuard ఎండ్‌పాయింట్ ఇన్‌బౌండ్, అవుట్‌బౌండ్ సామర్థ్యాలను కలుపుతుంది. పాత అవుట్‌బౌండ్ sing-box 1.13.0లో తొలగించబడుతుంది.

[ఎండ్‌పాయింట్](/configuration/endpoint/), [WireGuard ఎండ్‌పాయింట్](/configuration/endpoint/wireguard/), [WireGuard అవుట్‌బౌండ్ ఫీల్డ్‌లను రూట్ ఎంపికలకు మార్చడం](/migration/#wireguard-అవుట్బౌండ్ను-ఎండ్పాయింట్కు-మైగ్రేట్-చేయండి-migrate-wireguard-outbound-to-endpoint) చూడండి.

### 1.10.2

* ఫీచర్ల ఉపసంహరణకు సంబంధించిన హెచ్చరికలు జోడించబడ్డాయి
* HTTP/mixed ఇన్‌బౌండ్‌లలో WebSocket కనెక్షన్‌లను ప్రాక్సీ చేసే సమయంలో వచ్చే సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-alpha.18

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-alpha.16

* `cache_capacity` DNS ఎంపిక జోడించబడింది **1**
* `override_address`, `override_port` రూట్ ఎంపికలు జోడించబడ్డాయి **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[DNS](/configuration/dns/#cache_capacity) చూడండి.

**2**:

[నియమ చర్య](/configuration/route/rule_action/#override_address), [గమ్యస్థానాన్ని ఓవర్‌రైడ్ చేసే ఫీల్డ్‌లను రూట్ ఎంపికలకు మార్చడం](/migration/#గమ్యస్థాన-ఓవర్రైడ్-ఫీల్డ్లను-రూట్-ఎంపికలకు-మైగ్రేట్-చేయండి-migrate-destination-override-fields-to-route-options) చూడండి.

#### 1.11.0-alpha.15

* బహుళ నెట్‌వర్క్‌ల ద్వారా డయలింగ్ మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త ఎంపికలతో మీ అవసరాలకు అనుగుణంగా నెట్‌వర్క్ వ్యూహాన్ని కాన్ఫిగర్ చేయవచ్చు.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#network_strategy), [నియమ చర్య](/configuration/route/rule_action/#network_strategy), [రూట్](/configuration/route/#default_network_strategy) చూడండి.

#### 1.11.0-alpha.14

* బహుళ నెట్‌వర్క్‌ల ద్వారా డయలింగ్ జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Surge వ్యూహం మాదిరిగానే ఉంటుంది.

కొత్త ఎంపికలతో అనేక నెట్‌వర్క్ ఇంటర్‌ఫేస్‌ల ద్వారా కనెక్ట్ కావచ్చు. ఒక రకం ఇంటర్‌ఫేస్‌కు ప్రాధాన్యమివ్వవచ్చు లేదా దాన్నే వాడవచ్చు. ఇతర ఇంటర్‌ఫేస్‌లకు మారడానికి టైమ్‌అవుట్ సెట్ చేయవచ్చు.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/#network_strategy), [నియమ చర్య](/configuration/route/rule_action/#network_strategy), [రూట్](/configuration/route/#default_network_strategy) చూడండి.

#### 1.11.0-alpha.13

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-alpha.12

* రూట్ ఎంపికలు రూట్ చర్యల్లో విలీనం చేయబడ్డాయి **1**
* `network_type`, `network_is_expensive`, `network_is_constrainted` నియమ అంశాలు జోడించబడ్డాయి **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

DNS రూట్ చర్యల్లోని రూట్ ఎంపికలను ఇకపై ఉపసంహరణకు గుర్తించినవిగా పరిగణించం. [DNS రూట్ చర్య](/configuration/dns/rule_action/) చూడండి.

అలాగే ఇప్పుడు రూట్ చర్యలో `udp_disable_domain_unmapping`, `udp_connect`లను కూడా కాన్ఫిగర్ చేయవచ్చు. [రూట్ చర్య](/configuration/route/rule_action/) చూడండి.

**2**:

గ్రాఫికల్ క్లయింట్‌లలో కొత్త రూటింగ్ నియమ అంశాలతో నెట్‌వర్క్ రకం (Wi-Fi, మొబైల్ మొదలైనవి), నెట్‌వర్క్ ఖరీదైనదా, తక్కువ డేటా మోడ్ ప్రారంభించారా అనే వాటి ఆధారంగా సరిపోల్చవచ్చు.

[రూట్ నియమం](/configuration/route/rule/), [DNS రూట్ నియమం](/configuration/dns/rule/), [హెడ్‌లెస్ నియమం](/configuration/rule-set/headless-rule/) చూడండి.

#### 1.11.0-alpha.9

* TUN అనుకూలత మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`gvisor` TUN స్టాక్ ప్రారంభించి ఉంటే అభ్యర్థన రూటింగ్ దాటినా అవుట్‌బౌండ్ కనెక్షన్ ఏర్పడటం విఫలమైతే అసలు కనెక్షన్‌ను ఏర్పాటు చేయాల్సిన అవసరం లేదు. బదులుగా TCP RST పంపబడుతుంది.

#### 1.11.0-alpha.7

* నియమ చర్యల పరిచయం **1**

**1**:

కొత్త నియమ చర్యలు పాత ఇన్‌బౌండ్ ఫీల్డ్‌లను, ప్రత్యేక అవుట్‌బౌండ్ ఫీల్డ్‌లను భర్తీ చేస్తాయి. వీటిని ప్రీ-మ్యాచింగ్ **2** కోసం వాడవచ్చు.

[నియమం](/configuration/route/rule/), [నియమ చర్య](/configuration/route/rule_action/), [DNS నియమం](/configuration/dns/rule/), [DNS నియమ చర్య](/configuration/dns/rule_action/) చూడండి.

మైగ్రేషన్ కోసం [పాత ప్రత్యేక అవుట్‌బౌండ్‌లను నియమ చర్యలకు మార్చడం](/migration/#లెగసీ-ప్రత్యేక-అవుట్బౌండ్లను-నియమ-చర్యలకు-మైగ్రేట్-చేయండి-migrate-legacy-special-outbounds-to-rule-actions), [పాత ఇన్‌బౌండ్ ఫీల్డ్‌లను నియమ చర్యలకు మార్చడం](/migration/#లెగసీ-ఇన్బౌండ్-ఫీల్డ్లను-నియమ-చర్యలకు-మైగ్రేట్-చేయండి-migrate-legacy-inbound-fields-to-rule-actions), [పాత DNS రూట్ ఎంపికలను నియమ చర్యలకు మార్చడం](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) చూడండి.

**2**:

Surge ప్రీ-మ్యాచింగ్ మాదిరిగానే ఉంటుంది.

ముఖ్యంగా TUN అనుకూలతను మెరుగుపరచడానికి కొత్త నియమ చర్యలతో కనెక్షన్ ఏర్పడకముందే TCP RST (TCP కనెక్షన్‌లకు) లేదా ICMP పోర్ట్ అన్‌రీచబుల్ (UDP ప్యాకెట్‌లకు) పంపి కనెక్షన్‌లను తిరస్కరించవచ్చు.

[నియమ చర్య](/configuration/route/rule_action/) చూడండి.

#### 1.11.0-alpha.6

* quic-go v0.48.1కు అప్‌డేట్ చేయబడింది
* TUN గేట్‌వే సరిగ్గా సెట్ అయ్యేలా సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-alpha.2

* ఉపసంహరించనున్న ఫీచర్ల వినియోగంపై హెచ్చరికలు జోడించబడ్డాయి
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.11.0-alpha.1

* quic-go v0.48.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.10.1

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.10.0

1.9 నుండి ముఖ్యమైన మార్పులు:

* auto-redirect పరిచయం **1**
* AdGuard DNS Filterకు మద్దతు జోడించబడింది **2**
* TUN చిరునామా ఫీల్డ్‌లు విలీనం చేయబడ్డాయి **3**
* `auto-route`, `auto-redirect` కోసం అనుకూల ఎంపికలు జోడించబడ్డాయి **4**
* go1.18, go1.19కు మద్దతు నిలిపివేయబడింది **5**
* JSON కాన్ఫిగరేషన్‌లో చివర కామా ఉంచడానికి మద్దతు జోడించబడింది
* స్నిఫర్లు మెరుగుపరచబడ్డాయి **6**
* కొత్త `inline` రూల్ సెట్ రకం జోడించబడింది **7**
* Clash APIకి యాక్సెస్ నియంత్రణ ఎంపికలు జోడించబడ్డాయి **8**
* `rule_set_ip_cidr_accept_empty` DNS చిరునామా ఫిల్టర్ నియమ అంశం జోడించబడింది **9**
* స్థానిక రూల్ సెట్‌ను ఆటోమేటిక్‌గా రీలోడ్ చేయడానికి మద్దతు జోడించబడింది
* fsnotify వినియోగ విధానం అప్‌డేట్ చేయబడింది **10**
* `rule-set match` ఆదేశానికి IP చిరునామాల మద్దతు జోడించబడింది
* `rule-set decompile` ఆదేశం జోడించబడింది
* `process_path_regex` నియమ అంశం జోడించబడింది
* uTLS v1.6.7కు అప్‌డేట్ చేయబడింది **11**
* రూల్ సెట్‌ల మెమరీ వినియోగం తగ్గించబడింది **12**

**1**:

కొత్త auto-redirect సదుపాయంతో ప్రాక్సీ పనితీరును మెరుగుపరచడానికి TUN కనెక్షన్ దారి మళ్లింపును ఆటోమేటిక్‌గా కాన్ఫిగర్ చేయగలదు.

auto-redirect ప్రారంభిస్తే కొత్త రూట్ చిరునామా సెట్ ఎంపికలతో నిర్దిష్ట రూల్ సెట్‌లోని గమ్యస్థాన IP CIDR నియమాలను ఆటోమేటిక్‌గా ఫైర్‌వాల్‌లో కాన్ఫిగర్ చేయవచ్చు.

మెరుగైన పనితీరు కోసం పేర్కొన్న లేదా పేర్కొనని గమ్యస్థానాల ట్రాఫిక్ sing-box రూట్‌లను దాటవేస్తుంది (ఉదా. రూటర్‌లో నేరుగా వెళ్లే ట్రాఫిక్‌కు హార్డ్‌వేర్ ఆఫ్‌లోడింగ్‌ను కొనసాగించడం).

[TUN](/configuration/inbound/tun) చూడండి.

**2**:

కొత్త ఫీచర్‌తో AdGuard Home లేకుండానే sing-boxలో AdGuard DNS Filter జాబితాలను ఉపయోగించవచ్చు.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) చూడండి.

**3**:

[మైగ్రేషన్](/migration/#tun-చిరునామా-ఫీల్డ్లు-విలీనం-చేయబడ్డాయి-tun-address-fields-are-merged) చూడండి.

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark), [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) చూడండి.

**5**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.10.0ను కంపైల్ చేయడానికి కనీసం Go 1.20 అవసరం.

**6**:

BitTorrent, DTLS, RDP, SSH స్నిఫర్లు జోడించబడ్డాయి.

ఇప్పుడు QUIC స్నిఫర్ Chromium అభ్యర్థనల నుండి సర్వర్ పేరును సరిగ్గా సంగ్రహించగలదు. Chromium, Safari, Firefox, quic-go (Chromeలా కనిపించే uquicతో సహా) వంటి సాధారణ QUIC క్లయింట్‌లను గుర్తించగలదు.

**7**:

కొత్త [రూల్ సెట్](/configuration/rule-set/) రకం inline (ఇప్పటి నుండి డిఫాల్ట్ రకం కూడా ఇదే) ద్వారా రూల్ సెట్ ఫైల్‌ను సృష్టించకుండానే నేరుగా హెడ్‌లెస్ నియమాలు రాయవచ్చు.

**8**:

కొత్త యాక్సెస్ నియంత్రణ ఎంపికలతో స్థానిక నెట్‌వర్క్‌లో Clash APIని యాక్సెస్ చేయడానికి Clash డాష్‌బోర్డ్‌లను అనుమతించవచ్చు. అలాగే అందరికీ అనుమతివ్వకుండా APIని యాక్సెస్ చేయగల వెబ్‌సైట్‌లను మీరే పరిమితం చేయవచ్చు.

[Clash API](/configuration/experimental/clash-api/) చూడండి.

**9**:

[DNS నియమం](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) చూడండి.

**10**:

sing-box ఇప్పుడు fsnotifyని సరిగ్గా వాడుతుంది. పేరు మార్చడం ద్వారా (ఉదా. `mv`) లక్ష్య ఫైల్‌ను తొలగించినా మళ్లీ సృష్టించినా పర్యవేక్షణ ఆగదు.

ఇది `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path`, `rule_set.path`తో సహా రీలోడ్‌కు మద్దతిచ్చే అన్ని పాత్ ఎంపికలకు వర్తిస్తుంది.

**11**:

కొన్ని పాత Chrome ఫింగర్‌ప్రింట్‌లు తొలగించబడ్డాయి. వాటి స్థానంలో chrome వాడబడుతుంది. [utls](/configuration/shared/tls#utls) చూడండి.

**12**:

[సోర్స్ ఫార్మాట్](/configuration/rule-set/source-format/#version) చూడండి.

### 1.9.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-beta.11

* uTLS v1.6.7కు అప్‌డేట్ చేయబడింది **1**

**1**:

కొన్ని పాత Chrome ఫింగర్‌ప్రింట్‌లు తొలగించబడ్డాయి. వాటి స్థానంలో chrome వాడబడుతుంది. [utls](/configuration/shared/tls#utls) చూడండి.

#### 1.10.0-beta.10

* `process_path_regex` నియమ అంశం జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

_బహుశా Apple భద్రతా విధానం మారడం వల్ల sing-box macOS స్టాండ్‌అలోన్ వెర్షన్‌లు (>=1.9.5/<1.10.0-beta.11) ఇప్పుడు ఎర్రర్ చూపకుండా విఫలమవుతున్నాయి. ప్రారంభించడానికి సిస్టమ్ ఎక్స్‌టెన్షన్‌కు **పూర్తి డిస్క్ యాక్సెస్** అనుమతిని మీరే ఇవ్వాలి. తర్వాతి వెర్షన్‌లలో దీనిపై వినియోగదారులకు సూచన చూపుతాం._

### 1.9.6

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.9.5

* quic-go v0.47.0కు అప్‌డేట్ చేయబడింది
* డైరెక్ట్ డయలర్ డొమైన్‌ను రిజాల్వ్ చేయని సమస్య పరిష్కరించబడింది
* ఖాళీ DNS కాష్ పొందినప్పుడు ఎర్రర్ ఇవ్వని సమస్య పరిష్కరించబడింది
* go1.23తో బిల్డ్ చేసే సమయంలో వచ్చే సమస్య పరిష్కరించబడింది
* స్ట్రీమ్ స్నిఫర్ సరిచేయబడింది
* clash-apiలో తప్పు రీడైరెక్ట్ సరిచేయబడింది
* WireGuard ఈవెంట్ ఛానెల్ లీక్ సరిచేయబడింది
* కాష్ చేసిన కనెక్షన్ రీడ్ గడువులను విస్మరించే సమస్య పరిష్కరించబడింది
* Windowsలో డిస్‌కనెక్ట్ అయిన ఇంటర్‌ఫేస్‌ను డిఫాల్ట్‌గా ఎంచుకునే సమస్య పరిష్కరించబడింది
* Apple ప్లాట్‌ఫామ్ క్లయింట్‌ల బండిల్ ఐడెంటిఫయర్లు అప్‌డేట్ చేయబడ్డాయి **1**

**1**:

[మైగ్రేషన్](/migration/#apple-ప్లాట్ఫారమ్-క్లయింట్లలో-bundle-identifier-నవీకరణలు-bundle-identifier-updates-in-apple-platform-clients) చూడండి.

అన్ని sing-box యాప్‌లను మళ్లీ App Storeలో అందుబాటులోకి తెచ్చేందుకు ఇంకా కృషి చేస్తున్నాం. వారంలో పూర్తవుతుందని భావిస్తున్నాం (App Storeలో SFI, TestFlightలో ఇతర యాప్‌లు ఇప్పటికే అందుబాటులో ఉన్నాయి).

#### 1.10.0-beta.8

* దోష పరిష్కారాలు, మెరుగుదలలు

_ఒక ఇంటర్నెట్ వినియోగదారు సహాయంతో sing-box యాప్‌లను మళ్లీ App Storeలో అందుబాటులోకి తెస్తున్నాం. నెలలోపు పూర్తవుతుందని భావిస్తున్నాం (TestFlight ఇప్పటికే అందుబాటులో ఉంది)._

#### 1.10.0-beta.7

* quic-go v0.47.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-beta.6

* RDP స్నిఫర్ జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/)కి PNA మద్దతు జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-beta.3

* SSH స్నిఫర్ జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-beta.2

* go1.23తో బిల్డ్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.9.4

* quic-go v0.46.0కు అప్‌డేట్ చేయబడింది
* Hysteria2 BBR రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది
* డొమైన్ వ్యూహం ప్రకారం HTTPS ipv4hint/ipv6hint ఫిల్టర్ చేయబడతాయి
* ప్రాసెస్ నియమాలను వాడినప్పుడు Androidలో క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* చిరునామా ఫిల్టర్ నియమాలు IPయేతర క్వెరీలను అంగీకరించే సమస్య పరిష్కరించబడింది
* Shadowsocks AEAD బహుళ వినియోగదారుల ఇన్‌బౌండ్‌ల కోసం UDP సర్వర్ సరిచేయబడింది
* V2Ray QUIC ట్రాన్స్‌పోర్ట్ కోసం డిఫాల్ట్ నెక్స్ట్ ప్రోటోకాల్‌లు సరిచేయబడ్డాయి
* పోర్ట్ పరిధి కాన్ఫిగరేషన్ ఎంపికల డిఫాల్ట్ ముగింపు విలువ సరిచేయబడింది
* V2Ray ట్రాన్స్‌పోర్ట్‌లను రీసెట్ చేసే విధానం సరిచేయబడింది
* రూల్ సెట్‌లో `domain_suffix` కోసం ఒకే కీ పలుమార్లు రూపొందడం వల్ల వచ్చే పానిక్ సరిచేయబడింది
* స్నిఫింగ్ సమయంలో UDP కనెక్షన్ లీక్ సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

_మా Apple డెవలపర్ ఖాతాలో సమస్యల వల్ల Apple ప్లాట్‌ఫామ్‌లలో sing-box యాప్‌లను తాత్కాలికంగా డౌన్‌లోడ్ లేదా అప్‌డేట్ చేయలేరు. మళ్లీ App Storeలోకి రావడానికి మీ కంపెనీ లేదా సంస్థ సహాయం చేయగలిగితే దయచేసి [మమ్మల్ని సంప్రదించండి](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go v0.46.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-alpha.25

* AdGuard DNS Filterకు మద్దతు జోడించబడింది **1**

**1**:

కొత్త ఫీచర్‌తో AdGuard Home లేకుండానే sing-boxలో AdGuard DNS Filter జాబితాలను ఉపయోగించవచ్చు.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) చూడండి.

#### 1.10.0-alpha.23

* QUIC స్నిఫర్‌కు Chromium మద్దతు జోడించబడింది
* QUIC స్నిఫర్‌కు క్లయింట్ రకాన్ని గుర్తించే సదుపాయం జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇప్పుడు QUIC స్నిఫర్ Chromium అభ్యర్థనల నుండి సర్వర్ పేరును సరిగ్గా సంగ్రహించగలదు. Chromium, Safari, Firefox, quic-go (Chromeలా కనిపించే uquicతో సహా) వంటి సాధారణ QUIC క్లయింట్‌లను గుర్తించగలదు.

[ప్రోటోకాల్ స్నిఫింగ్](/configuration/route/sniff/), [రూట్ నియమం](/configuration/route/rule/#client) చూడండి.

#### 1.10.0-alpha.22

* రూల్ సెట్‌ల మెమరీ వినియోగం తగ్గించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[సోర్స్ ఫార్మాట్](/configuration/rule-set/source-format/#version) చూడండి.

#### 1.10.0-alpha.20

* DTLS స్నిఫర్ జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-alpha.19

* `rule-set decompile` ఆదేశం జోడించబడింది
* `rule-set match` ఆదేశానికి IP చిరునామాల మద్దతు జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-alpha.18

* కొత్త `inline` రూల్ సెట్ రకం జోడించబడింది **1**
* స్థానిక రూల్ సెట్‌ను ఆటోమేటిక్‌గా రీలోడ్ చేయడానికి మద్దతు జోడించబడింది
* fsnotify వినియోగ విధానం అప్‌డేట్ చేయబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త [రూల్ సెట్](/configuration/rule-set/) రకం inline (ఇప్పటి నుండి డిఫాల్ట్ రకం కూడా ఇదే) ద్వారా రూల్ సెట్ ఫైల్‌ను సృష్టించకుండానే నేరుగా హెడ్‌లెస్ నియమాలు రాయవచ్చు.

**2**:

sing-box ఇప్పుడు fsnotifyని సరిగ్గా వాడుతుంది. పేరు మార్చడం ద్వారా (ఉదా. `mv`) లక్ష్య ఫైల్‌ను తొలగించినా మళ్లీ సృష్టించినా పర్యవేక్షణ ఆగదు.

ఇది `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path`, `rule_set.path`తో సహా రీలోడ్‌కు మద్దతిచ్చే అన్ని పాత్ ఎంపికలకు వర్తిస్తుంది.

#### 1.10.0-alpha.17

* కొన్ని గందరగోళ మార్పులు **1**
* `rule_set_ipcidr_match_source` నియమ అంశాల పేర్లు మార్చబడ్డాయి **2**
* `rule_set_ip_cidr_accept_empty` DNS చిరునామా ఫిల్టర్ నియమ అంశం జోడించబడింది **3**
* quic-go v0.45.1కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొన్ని ఫీచర్లు పనిచేయకపోవచ్చు. ఈ వెర్షన్‌లో కనిపించే సమస్యలను తప్పకుండా నివేదించండి.

**2**:

`rule_set_ipcidr_match_source` రూట్, DNS నియమ అంశాల పేరు `rule_set_ip_cidr_match_source`గా మార్చబడింది. పాత పేరు sing-box 1.11.0లో తొలగించబడుతుంది.

**3**:

[DNS నియమం](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) చూడండి.

#### 1.10.0-alpha.16

* `auto-route`, `auto-redirect` కోసం అనుకూల ఎంపికలు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark), [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) చూడండి.

#### 1.10.0-alpha.13

* TUN చిరునామా ఫీల్డ్‌లు విలీనం చేయబడ్డాయి **1**
* auto-redirectకు రూట్ చిరునామా సెట్‌ల మద్దతు జోడించబడింది **2**

**1**:

[మైగ్రేషన్](/migration/#tun-చిరునామా-ఫీల్డ్లు-విలీనం-చేయబడ్డాయి-tun-address-fields-are-merged) చూడండి.

**2**:

కొత్త ఫీచర్‌తో పేర్కొన్న రూల్ సెట్‌లలోని గమ్యస్థాన IP CIDR నియమాలను ఫైర్‌వాల్‌లో ఆటోమేటిక్‌గా కాన్ఫిగర్ చేయవచ్చు.

మెరుగైన పనితీరు కోసం పేర్కొన్న లేదా పేర్కొనని గమ్యస్థానాల ట్రాఫిక్ sing-box రూట్‌లను దాటవేస్తుంది (ఉదా. రూటర్‌లో నేరుగా వెళ్లే ట్రాఫిక్‌కు హార్డ్‌వేర్ ఆఫ్‌లోడింగ్‌ను కొనసాగించడం).

[route_address_set](/configuration/inbound/tun/#route_address_set), [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) చూడండి.

#### 1.10.0-alpha.12

* auto-redirect, nftables ఫార్వర్డ్ చైన్‌ను సరిగ్గా కాన్ఫిగర్ చేయని సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.9.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-alpha.10

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.9.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-alpha.8

* go1.18, go1.19కు మద్దతు నిలిపివేయబడింది **1**
* quic-go v0.45.0కు అప్‌డేట్ చేయబడింది
* Hysteria2 BBR రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

నిర్వహణలో ఇబ్బందుల వల్ల sing-box 1.10.0ను కంపైల్ చేయడానికి కనీసం Go 1.20 అవసరం.

### 1.9.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-alpha.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.10.0-alpha.5

* auto-redirect మెరుగుపరచబడింది **1**

**1**:

nftablesకు మద్దతు, DNS హైజాకింగ్ జోడించబడ్డాయి.

`auto_route`, `auto_redirect` కలిగిన TUN ఇన్‌బౌండ్‌లు ఇప్పుడు రూటర్‌లలో **ఎలాంటి జోక్యం లేకుండా** ఆశించినట్లు పనిచేస్తాయి.

#### 1.10.0-alpha.4

* auto-redirect సరిచేయబడింది **1**
* Linuxలో auto-route మెరుగుపరచబడింది **2**

**1**:

`auto_route`, `auto_redirect` కలిగిన TUN ఇన్‌బౌండ్‌లు ఇప్పుడు రూటర్‌లలో ఆశించినట్లు పనిచేస్తాయి.

**2**:

`auto_route`, `strict_route` కలిగిన TUN ఇన్‌బౌండ్‌లు ఇప్పుడు రూటర్లు, సర్వర్లలో ఆశించినట్లు పనిచేస్తాయి. అయితే [exclude_interface](/configuration/inbound/tun/#exclude_interface) వాడే విధానాన్ని అప్‌డేట్ చేయాలి.

#### 1.10.0-alpha.2

* auto-redirectను TUNకు తరలించడం జరిగింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Linuxకు మద్దతు జోడించబడింది.

[TUN](/configuration/inbound/tun/#auto_redirect) చూడండి.

#### 1.10.0-alpha.1

* JSON కాన్ఫిగరేషన్‌లో చివర కామా ఉంచడానికి మద్దతు జోడించబడింది
* Androidకు సరళమైన auto-redirect జోడించబడింది **1**
* BitTorrent స్నిఫర్ జోడించబడింది **2**

**1**:

దీంతో sing-box Android క్లయింట్‌లో redirect ఇన్‌బౌండ్‌ను వాడవచ్చు. su ద్వారా IPv4 TCP దారి మళ్లింపు ఆటోమేటిక్‌గా కాన్ఫిగర్ అవుతుంది.

సిస్టమ్ HTTP ప్రాక్సీ కంటే redirect వాడితే విద్యుత్ వినియోగం బాగా తగ్గుతుందని భావించే కొందరు OCD బాధితుల లక్షణాలను ఇది తగ్గించవచ్చు.

[రీడైరెక్ట్](/configuration/inbound/redirect/) చూడండి.

**2**:

[ప్రోటోకాల్ స్నిఫింగ్](/configuration/route/sniff/) చూడండి.

### 1.9.0

* దోష పరిష్కారాలు, మెరుగుదలలు

1.8 నుండి ముఖ్యమైన మార్పులు:

* `domain_suffix` ప్రవర్తనలో మార్పు **1**
* Windowsలో `process_path` ఫార్మాట్ మార్పు **2**
* చిరునామా ఫిల్టర్ కోసం DNS నియమ అంశాలు జోడించబడ్డాయి **3**
* `client-subnet` DNS ఎంపికలకు మద్దతు జోడించబడింది **4**
* తిరస్కరించిన DNS ప్రతిస్పందనల కాష్‌కు మద్దతు జోడించబడింది **5**
* ప్లాట్‌ఫామ్ HTTP ప్రాక్సీకి `bypass_domain`, `search_domain` ఎంపికలు జోడించబడ్డాయి **6**
* DNS నియమాల్లో `rule_set_ipcidr_match_source` అంశం లేకపోయే సమస్య పరిష్కరించబడింది **7**
* Windows పవర్ ఈవెంట్‌లు ఇప్పుడు నిర్వహించబడతాయి
* `dns.independent_cache` నిలిపివేస్తే fake-ip DNS ట్రాన్స్‌పోర్ట్‌కు కాష్ ఎల్లప్పుడూ నిలిపివేయబడుతుంది
* DNS సందేశాలను కుదించే విధానం మెరుగుపరచబడింది
* Hysteria ప్రోటోకాల్ అప్‌డేట్ చేయబడింది
* quic-go v0.43.1కు అప్‌డేట్ చేయబడింది
* gVisor 20240422.0కు అప్‌డేట్ చేయబడింది
* TunnelVision దాడుల ప్రభావాన్ని తగ్గించే చర్యలు **8**

**1**:

[మైగ్రేషన్](/migration/#domain_suffix-ప్రవర్తన-నవీకరణ-domain_suffix-behavior-update) చూడండి.

**2**:

[మైగ్రేషన్](/migration/#windows-లో-process_path-ఫార్మాట్-నవీకరణ-process_path-format-update-on-windows) చూడండి.

**3**:

కొత్త DNS ఫీచర్‌తో **DNS లీక్‌ల** ద్వారా చైనా వెబ్‌సైట్‌లకు ప్రాక్సీని మరింత కచ్చితంగా దాటవేయవచ్చు. ఈ పద్ధతి వాడితే ఎన్‌క్రిప్షన్ లేని స్థానిక DNSను వాడకండి.

[పాత చిరునామా ఫిల్టర్ ఫీల్డ్‌లు](/configuration/dns/rule#పాత-అడ్రస్-ఫిల్టర్-ఫీల్డ్లు-legacy-address-filter-fields) చూడండి.

[క్లయింట్ ఉదాహరణ](/manual/proxy/client#చైనీస్-వినియోగదారుల-కోసం-ట్రాఫిక్-బైపాస్-వినియోగం-traffic-bypass-usage-for-chinese-users) అప్‌డేట్ చేయబడింది.

**4**:

[DNS](/configuration/dns), [DNS సర్వర్](/configuration/dns/server), [DNS నియమాలు](/configuration/dns/rule) చూడండి.

ఈ ఫీచర్ వల్ల `alpha.1`లో పేర్కొన్న సందర్భంలో DNS అభ్యర్థనలు ఇకపై లీక్ కావు కాబట్టి [క్లయింట్ ఉదాహరణ](/manual/proxy/client#చైనీస్-వినియోగదారుల-కోసం-ట్రాఫిక్-బైపాస్-వినియోగం-traffic-bypass-usage-for-chinese-users) అప్‌డేట్ చేయబడింది.

**5**:

కొత్త ఫీచర్‌తో [పాత చిరునామా ఫిల్టర్ ఫీల్డ్‌ల](/configuration/dns/rule/#పాత-అడ్రస్-ఫిల్టర్-ఫీల్డ్లు-legacy-address-filter-fields) తనిఖీ ఫలితాలను గడువు ముగిసేవరకు కాష్ చేయవచ్చు.

**6**:

[TUN](/configuration/inbound/tun) ఇన్‌బౌండ్ చూడండి.

**7**:

[DNS నియమం](/configuration/dns/rule/) చూడండి.

**8**:

[TunnelVision](/manual/misc/tunnelvision) చూడండి.

#### 1.9.0-rc.22

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-rc.20

* Linux auto-routeలో `*_route_address`కు ప్రాధాన్యం
* Darwin auto-routeలో `*_route_address` సరిచేయబడింది

#### 1.8.14

* Hysteria2లో పానిక్ సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-rc.18

* EDNS0 క్లయింట్ సబ్‌నెట్ ఎంపికల్లో అనుకూల ప్రిఫిక్స్‌కు మద్దతు జోడించబడింది
* Hysteria2 క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* `store_rdrc` పాడయ్యే సమస్య పరిష్కరించబడింది
* quic-go v0.43.1కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-rc.16

* TunnelVision దాడుల ప్రభావాన్ని తగ్గించే చర్యలు **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[TunnelVision](/manual/misc/tunnelvision) చూడండి.

#### 1.9.0-rc.15

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.13

* fake-ip మ్యాపింగ్ సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-rc.14

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-rc.13

* Hysteria ప్రోటోకాల్ అప్‌డేట్ చేయబడింది
* quic-go v0.43.0కు అప్‌డేట్ చేయబడింది
* gVisor 20240422.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.12

* ఇప్పుడు అధికారిక APT, DNF రిపోజిటరీలు అందుబాటులో ఉన్నాయి **1**
* QUIC ప్రోటోకాల్‌ల ప్యాకెట్ MTU సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

స్థిర, బీటా వెర్షన్‌లు రెండూ ఉన్నాయి. <https://sing-box.sagernet.org/installation/package-manager/> చూడండి

#### 1.9.0-rc.11

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.11

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.10

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-beta.17

* `quic-go` v0.42.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-beta.16

* దోష పరిష్కారాలు, మెరుగుదలలు

_Apple మా TestFlight పంపిణీని తాత్కాలికంగా నిలిపివేసింది (బహుశా ఎక్కువ బీటా వెర్షన్‌లు ఉండటం వల్ల). ప్రస్తుతం మీరు పరీక్షలో చేరలేరు, sing-box బీటా యాప్‌ను ఇన్‌స్టాల్ లేదా అప్‌డేట్ చేయలేరు. దయచేసి ప్రక్రియ పూర్తయ్యేవరకు ఓపిక పట్టండి._

#### 1.9.0-beta.14

* gVisor 20240212.0-65-g71212d503కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.9

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.8

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-beta.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-beta.6

* చిరునామా ఫిల్టర్ DNS నియమ అంశాలు సరిచేయబడ్డాయి **1**
* DNS అవుట్‌బౌండ్ తప్పుడు డేటాతో స్పందించే సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొన్ని పరిస్థితుల్లో చిరునామా ఫిల్టర్ DNS నియమం తప్పుగా తిరస్కరించబడే సమస్య పరిష్కరించబడింది. ఫలితాలను నిల్వ చేయడానికి `store_rdrc` ప్రారంభించి ఉంటే కాష్ ఫైల్‌ను క్లియర్ చేసే విషయాన్ని పరిశీలించండి.

#### 1.8.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.15

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.14

* DNS సందేశాలను కుదించే విధానం మెరుగుపరచబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.13

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.12

* Windows పవర్ ఈవెంట్‌లు ఇప్పుడు నిర్వహించబడతాయి
* `dns.independent_cache` నిలిపివేస్తే fake-ip DNS ట్రాన్స్‌పోర్ట్‌కు కాష్ ఎల్లప్పుడూ నిలిపివేయబడుతుంది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.11

* DNS నియమాల్లో `rule_set_ipcidr_match_source` అంశం లేకపోయే సమస్య పరిష్కరించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[DNS నియమం](/configuration/dns/rule/) చూడండి.

#### 1.9.0-alpha.10

* ప్లాట్‌ఫామ్ HTTP ప్రాక్సీకి `bypass_domain`, `search_domain` ఎంపికలు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[TUN](/configuration/inbound/tun) ఇన్‌బౌండ్ చూడండి.

#### 1.9.0-alpha.8

* తిరస్కరించిన DNS ప్రతిస్పందనల కాష్‌కు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

కొత్త ఫీచర్‌తో [పాత చిరునామా ఫిల్టర్ ఫీల్డ్‌ల](/configuration/dns/rule/#పాత-అడ్రస్-ఫిల్టర్-ఫీల్డ్లు-legacy-address-filter-fields) తనిఖీ ఫలితాలను గడువు ముగిసేవరకు కాష్ చేయవచ్చు.

#### 1.9.0-alpha.7

* gVisor 20240206.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.3

* `quic-go` v0.41.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.9.0-alpha.2

* `client-subnet` DNS ఎంపికలకు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[DNS](/configuration/dns), [DNS సర్వర్](/configuration/dns/server), [DNS నియమాలు](/configuration/dns/rule) చూడండి.

ఈ ఫీచర్ వల్ల `alpha.1`లో పేర్కొన్న సందర్భంలో DNS అభ్యర్థనలు ఇకపై లీక్ కావు కాబట్టి [క్లయింట్ ఉదాహరణ](/manual/proxy/client#చైనీస్-వినియోగదారుల-కోసం-ట్రాఫిక్-బైపాస్-వినియోగం-traffic-bypass-usage-for-chinese-users) అప్‌డేట్ చేయబడింది.

#### 1.9.0-alpha.1

* `domain_suffix` ప్రవర్తనలో మార్పు **1**
* Windowsలో `process_path` ఫార్మాట్ మార్పు **2**
* చిరునామా ఫిల్టర్ కోసం DNS నియమ అంశాలు జోడించబడ్డాయి **3**

**1**:

[మైగ్రేషన్](/migration/#domain_suffix-ప్రవర్తన-నవీకరణ-domain_suffix-behavior-update) చూడండి.

**2**:

[మైగ్రేషన్](/migration/#windows-లో-process_path-ఫార్మాట్-నవీకరణ-process_path-format-update-on-windows) చూడండి.

**3**:

కొత్త DNS ఫీచర్‌తో **DNS లీక్‌ల** ద్వారా చైనా వెబ్‌సైట్‌లకు ప్రాక్సీని మరింత కచ్చితంగా దాటవేయవచ్చు. ఈ పద్ధతి వాడితే ఎన్‌క్రిప్షన్ లేని స్థానిక DNSను వాడకండి.

[పాత చిరునామా ఫిల్టర్ ఫీల్డ్‌లు](/configuration/dns/rule#పాత-అడ్రస్-ఫిల్టర్-ఫీల్డ్లు-legacy-address-filter-fields) చూడండి.

[క్లయింట్ ఉదాహరణ](/manual/proxy/client#చైనీస్-వినియోగదారుల-కోసం-ట్రాఫిక్-బైపాస్-వినియోగం-traffic-bypass-usage-for-chinese-users) అప్‌డేట్ చేయబడింది.

#### 1.8.5

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.1

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.8.0

* దోష పరిష్కారాలు, మెరుగుదలలు

1.7 నుండి ముఖ్యమైన మార్పులు:

* కాష్ ఫైల్ సెట్టింగ్‌లు Clash API నుండి స్వతంత్ర ఎంపికలకు మైగ్రేట్ చేయబడ్డాయి **1**
* [రూల్ సెట్](/configuration/rule-set/) పరిచయం **2**
* `sing-box geoip`, `sing-box geosite`, `sing-box rule-set` ఆదేశాలు జోడించబడ్డాయి **3**
* లాజికల్ నియమాల్లో ఇతర లాజికల్ నియమాలను చేర్చవచ్చు **4**
* స్వతంత్ర `source_ip_is_private`, `ip_is_private` నియమాలు **5**
* JSON డీకోడ్ ఎర్రర్ సందేశానికి సందర్భ సమాచారం జోడించబడింది **6**
* అంతర్గత fake-ip క్వెరీలు తిరస్కరించబడతాయి **7**
* TUN, WireGuard సిస్టమ్ ఇంటర్‌ఫేస్‌కు GSO మద్దతు జోడించబడింది **8**
* URLTest అవుట్‌బౌండ్‌కు `idle_timeout` జోడించబడింది **9**
* సరళమైన లూప్‌బ్యాక్ గుర్తింపు జోడించబడింది
* నిష్క్రియ కనెక్షన్‌ల మెమరీ వినియోగం తగ్గించబడింది
* uTLS 1.5.4కు అప్‌డేట్ చేయబడింది **10**
* డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి **11**

**1**:

[కాష్ ఫైల్](/configuration/experimental/cache-file/), [మైగ్రేషన్](/migration/#clash-api-నుండి-క్యాష్-ఫైల్ను-స్వతంత్ర-ఎంపికలకు-మైగ్రేట్-చేయండి-migrate-cache-file-from-clash-api-to-independent-options) చూడండి.

**2**:

రూల్ సెట్ అనేది నియమాల స్వతంత్ర సమాహారం. పనితీరు మెరుగుపరచడానికి వీటిని బైనరీలుగా కంపైల్ చేయవచ్చు. పాత GeoIP, Geosite వనరులతో పోలిస్తే మరిన్ని రకాల నియమాలను చేర్చవచ్చు. వేగంగా లోడ్ అవుతాయి, తక్కువ మెమరీ వాడతాయి, ఆటోమేటిక్‌గా అప్‌డేట్ అవుతాయి.

[రూట్#rule_set](/configuration/route/#rule_set), [రూట్ నియమం](/configuration/route/rule/), [DNS నియమం](/configuration/dns/rule/), [రూల్ సెట్](/configuration/rule-set/), [సోర్స్ ఫార్మాట్](/configuration/rule-set/source-format/), [హెడ్‌లెస్ నియమం](/configuration/rule-set/headless-rule/) చూడండి.

GEO వనరుల మైగ్రేషన్ కోసం [GeoIPని రూల్ సెట్‌లకు మార్చడం](/migration/#geoip-ను-రూల్-సెట్లకు-మైగ్రేట్-చేయండి-migrate-geoip-to-rule-sets), [Geositeను రూల్ సెట్‌లకు మార్చడం](/migration/#geosite-ను-రూల్-సెట్లకు-మైగ్రేట్-చేయండి-migrate-geosite-to-rule-sets) చూడండి.

**3**:

కొత్త ఆదేశాలు GeoIP, Geosite, రూల్ సెట్ వనరులను నిర్వహించి GEO వనరులను రూల్ సెట్‌లకు మార్చడంలో సహాయపడతాయి.

**4**:

రూట్ నియమాలు, DNS నియమాలు, కొత్త హెడ్‌లెస్ నియమంలోని లాజికల్ నియమాల్లో ఇప్పుడు మరిన్ని లాజికల్ నియమాలను చేర్చవచ్చు.

**5**:

GeoIPలో `private` అనే దేశం ఎప్పుడూ లేదు. నిజానికి ఇది V2Rayలోనే అమలు చేయబడింది. GeoIPని ఉపసంహరణకు గుర్తించినందున ఈ నియమాన్ని స్వతంత్రంగా మార్చాం. [మైగ్రేషన్](/migration/#geoip-ను-రూల్-సెట్లకు-మైగ్రేట్-చేయండి-migrate-geoip-to-rule-sets) చూడండి.

**6**:

JSON పార్సింగ్ ఎర్రర్‌లలో ఇప్పుడు ప్రస్తుత కీ పాత్ ఉంటుంది. Go 1.21+తో కంపైల్ చేసినప్పుడు మాత్రమే వర్తిస్తుంది.

**7**:

ఇప్పుడు అన్ని అంతర్గత DNS క్వెరీలు `server` రకం `fakeip`గా ఉన్న DNS నియమాలను దాటవేస్తాయి. ఇకపై డిఫాల్ట్ DNS సర్వర్ `fakeip` కాలేదు.

ఈ మార్పు తప్పు వినియోగాన్ని నిలిపివేయడానికే. సాధారణంగా మీరు ఏమీ చేయాల్సిన అవసరం లేదు.

**8**:

[TUN](/configuration/inbound/tun/) ఇన్‌బౌండ్, [WireGuard](/configuration/outbound/wireguard/) అవుట్‌బౌండ్ చూడండి.

**9**:

URLTest కొంత సమయం నిష్క్రియంగా ఉంటే షెడ్యూల్ చేసిన జాప్య పరీక్ష తాత్కాలికంగా ఆగుతుంది.

**10**:

కొన్ని కొత్త [ఫింగర్‌ప్రింట్‌లు](/configuration/shared/tls#utls) జోడించబడ్డాయి. ఈ విడుదల నుండి uTLSకు కనీసం Go 1.20 అవసరం.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go`, `wireguard-go` తాజా వెర్షన్‌లకు, `quic-go` వెర్షన్ `0.40.1`కు, `gvisor` వెర్షన్ `20231204.0`కు అప్‌డేట్ చేయబడ్డాయి

#### 1.8.0-rc.11

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.8

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-rc.10

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.7

* V2Ray ట్రాన్స్‌పోర్ట్ `path` ధ్రువీకరణ ప్రవర్తన సరిచేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[V2Ray ట్రాన్స్‌పోర్ట్](/configuration/shared/v2ray-transport/) చూడండి.

#### 1.8.0-rc.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-rc.3

* V2Ray ట్రాన్స్‌పోర్ట్ `path` ధ్రువీకరణ ప్రవర్తన సరిచేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[V2Ray ట్రాన్స్‌పోర్ట్](/configuration/shared/v2ray-transport/) చూడండి.

#### 1.7.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-rc.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-beta.9

* సరళమైన లూప్‌బ్యాక్ గుర్తింపు జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.5

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-alpha.17

* TUN, WireGuard సిస్టమ్ ఇంటర్‌ఫేస్‌కు GSO మద్దతు జోడించబడింది **1**
* uTLS 1.5.4కు అప్‌డేట్ చేయబడింది **2**
* డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి **3**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[TUN](/configuration/inbound/tun/) ఇన్‌బౌండ్, [WireGuard](/configuration/outbound/wireguard/) అవుట్‌బౌండ్ చూడండి.

**2**:

కొన్ని కొత్త [ఫింగర్‌ప్రింట్‌లు](/configuration/shared/tls#utls) జోడించబడ్డాయి. ఈ విడుదల నుండి uTLSకు కనీసం Go 1.20 అవసరం.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go`, `wireguard-go` తాజా వెర్షన్‌లకు, `gvisor` వెర్షన్ `20231204.0`కు అప్‌డేట్ చేయబడ్డాయి

దీంతో ఏదైనా పనిచేయకపోవచ్చు. అదృష్టం మీవైపు ఉండాలి!

#### 1.7.4

* దోష పరిష్కారాలు, మెరుగుదలలు

_చాలా కాలంగా నిరీక్షిస్తున్నందున ఈ వెర్షన్ విడుదలకు Apple App Store ఆమోదం కోసం ఇక వేచి ఉండటం లేదు. అందువల్ల Apple ప్లాట్‌ఫామ్‌లకు అప్‌డేట్‌లు ఆలస్యమవుతాయి._

#### 1.8.0-alpha.16

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-alpha.15

* కొన్ని గందరగోళ మార్పులు **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

నిష్క్రియ కనెక్షన్‌ల మెమరీ వినియోగాన్ని తగ్గించడానికి రూపొందించాం. కింది ప్రోటోకాల్‌లకు వర్తించవచ్చు:

| ప్రోటోకాల్ | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP ప్రాక్సీ సర్వర్ | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| మల్టీప్లెక్స్ | ✗ | ✓ |
| సాధారణ TLS (అదనపు ఉపప్రోటోకాల్‌లు లేని Trojan/VLESS) | ✓ | /                |
| ఇతర ప్రోటోకాల్‌లు | ✗ | ✗ |

అదే సమయంలో ప్రస్తుతం ఉన్న ఫీచర్లన్నీ పనిచేయకుండా పోవచ్చు. ఈ వెర్షన్‌లో ఎదురయ్యే సమస్యలను తప్పకుండా నివేదించండి.

#### 1.8.0-alpha.13

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-alpha.10

* URLTest అవుట్‌బౌండ్‌కు `idle_timeout` జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

URLTest కొంత సమయం నిష్క్రియంగా ఉంటే షెడ్యూల్ చేసిన జాప్య పరీక్ష తాత్కాలికంగా ఆగుతుంది.

#### 1.7.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-alpha.8

* JSON డీకోడ్ ఎర్రర్ సందేశానికి సందర్భ సమాచారం జోడించబడింది **1**
* అంతర్గత fake-ip క్వెరీలు తిరస్కరించబడతాయి **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

JSON పార్సింగ్ ఎర్రర్‌లలో ఇప్పుడు ప్రస్తుత కీ పాత్ ఉంటుంది. Go 1.21+తో కంపైల్ చేసినప్పుడు మాత్రమే వర్తిస్తుంది.

**2**:

ఇప్పుడు అన్ని అంతర్గత DNS క్వెరీలు `server` రకం `fakeip`గా ఉన్న DNS నియమాలను దాటవేస్తాయి. ఇకపై డిఫాల్ట్ DNS సర్వర్ `fakeip` కాలేదు.

ఈ మార్పు తప్పు వినియోగాన్ని నిలిపివేయడానికే. సాధారణంగా మీరు ఏమీ చేయాల్సిన అవసరం లేదు.

#### 1.8.0-alpha.7

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.8.0-alpha.6

* రూల్ సెట్ మ్యాచింగ్ లాజిక్ సరిచేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`rule_set` నియమ అంశంలోని నియమాలు ఇకపై పూర్తిగా AND తర్కాన్ని అనుసరించవు. రూల్ సెట్‌లను ఉపయోగించే నియమంలో అవి తార్కికంగా విలీనమైనట్లు పరిగణించవచ్చు.

#### 1.8.0-alpha.5

* రూల్ సెట్‌లు సమాంతరంగా ప్రారంభించబడతాయి
* స్వతంత్ర `source_ip_is_private`, `ip_is_private` నియమాలు **1**

**1**:

GeoIPలో `private` అనే దేశం ఎప్పుడూ లేదు. నిజానికి ఇది V2Rayలోనే అమలు చేయబడింది. GeoIPని ఉపసంహరణకు గుర్తించినందున ఈ నియమాన్ని స్వతంత్రంగా మార్చాం. [మైగ్రేషన్](/migration/#geoip-ను-రూల్-సెట్లకు-మైగ్రేట్-చేయండి-migrate-geoip-to-rule-sets) చూడండి.

#### 1.8.0-alpha.1

* కాష్ ఫైల్ సెట్టింగ్‌లు Clash API నుండి స్వతంత్ర ఎంపికలకు మైగ్రేట్ చేయబడ్డాయి **1**
* [రూల్ సెట్](/configuration/rule-set/) పరిచయం **2**
* `sing-box geoip`, `sing-box geosite`, `sing-box rule-set` ఆదేశాలు జోడించబడ్డాయి **3**
* లాజికల్ నియమాల్లో ఇతర లాజికల్ నియమాలను చేర్చవచ్చు **4**

**1**:

[కాష్ ఫైల్](/configuration/experimental/cache-file/), [మైగ్రేషన్](/migration/#clash-api-నుండి-క్యాష్-ఫైల్ను-స్వతంత్ర-ఎంపికలకు-మైగ్రేట్-చేయండి-migrate-cache-file-from-clash-api-to-independent-options) చూడండి.

**2**:

రూల్ సెట్ అనేది నియమాల స్వతంత్ర సమాహారం. పనితీరు మెరుగుపరచడానికి వీటిని బైనరీలుగా కంపైల్ చేయవచ్చు. పాత GeoIP, Geosite వనరులతో పోలిస్తే మరిన్ని రకాల నియమాలను చేర్చవచ్చు. వేగంగా లోడ్ అవుతాయి, తక్కువ మెమరీ వాడతాయి, ఆటోమేటిక్‌గా అప్‌డేట్ అవుతాయి.

[రూట్#rule_set](/configuration/route/#rule_set), [రూట్ నియమం](/configuration/route/rule/), [DNS నియమం](/configuration/dns/rule/), [రూల్ సెట్](/configuration/rule-set/), [సోర్స్ ఫార్మాట్](/configuration/rule-set/source-format/), [హెడ్‌లెస్ నియమం](/configuration/rule-set/headless-rule/) చూడండి.

GEO వనరుల మైగ్రేషన్ కోసం [GeoIPని రూల్ సెట్‌లకు మార్చడం](/migration/#geoip-ను-రూల్-సెట్లకు-మైగ్రేట్-చేయండి-migrate-geoip-to-rule-sets), [Geositeను రూల్ సెట్‌లకు మార్చడం](/migration/#geosite-ను-రూల్-సెట్లకు-మైగ్రేట్-చేయండి-migrate-geosite-to-rule-sets) చూడండి.

**3**:

కొత్త ఆదేశాలు GeoIP, Geosite, రూల్ సెట్ వనరులను నిర్వహించి GEO వనరులను రూల్ సెట్‌లకు మార్చడంలో సహాయపడతాయి.

**4**:

రూట్ నియమాలు, DNS నియమాలు, కొత్త హెడ్‌లెస్ నియమంలోని లాజికల్ నియమాల్లో ఇప్పుడు మరిన్ని లాజికల్ నియమాలను చేర్చవచ్చు.

### 1.7.0

* దోష పరిష్కారాలు, మెరుగుదలలు

1.6 నుండి ముఖ్యమైన మార్పులు:

* TUN ఇన్‌బౌండ్‌కు [రూట్‌లను మినహాయించే సదుపాయం](/configuration/inbound/tun/) జోడించబడింది
* `udp_disable_domain_unmapping` [ఇన్‌బౌండ్ లిజెన్ ఎంపిక](/configuration/shared/listen/) జోడించబడింది **1**
* [HTTPUpgrade V2Ray ట్రాన్స్‌పోర్ట్](/configuration/shared/v2ray-transport/#httpupgrade)కు మద్దతు జోడించబడింది **2**
* మల్టీప్లెక్స్, UoT సర్వర్‌లు ఇన్‌బౌండ్‌కు మైగ్రేట్ చేయబడ్డాయి **3**
* మల్టీప్లెక్స్‌కు TCP Brutal మద్దతు జోడించబడింది **4**
* `wifi_ssid`, `wifi_bssid` రూట్, DNS నియమాలు జోడించబడ్డాయి **5**
* quic-go v0.40.0కు అప్‌డేట్ చేయబడింది
* gVisor 20231113.0కు అప్‌డేట్ చేయబడింది

**1**:

ప్రారంభిస్తే డొమైన్‌ను లక్ష్యంగా చేసుకున్న UDP ప్రాక్సీ అభ్యర్థనలకు ప్రతిస్పందనలో మ్యాప్ చేసిన డొమైన్‌కు బదులు అసలు ప్యాకెట్ చిరునామా పంపబడుతుంది.

డొమైన్ చిరునామాలతో UDP ప్యాకెట్‌లను స్వీకరించలేని Surge వంటి క్లయింట్‌లతో అనుకూలత కోసం ఈ ఎంపిక ఉపయోగపడుతుంది.

**2**:

V2Ray 5.10.0లో ప్రవేశపెట్టబడింది.

కొత్త HTTPUpgrade ట్రాన్స్‌పోర్ట్ WebSocket కంటే మెరుగైన పనితీరును అందిస్తుంది. CDN దుర్వినియోగానికి మరింత అనుకూలం.

**3**:

1.7.0 నుండి మల్టీప్లెక్సింగ్ మద్దతు డిఫాల్ట్‌గా ప్రారంభించబడదు. ఇన్‌బౌండ్ ఎంపికల్లో స్పష్టంగా ప్రారంభించాలి.

**4**

TCPలో Hysteria Brutal రద్దీ నియంత్రణ అల్గోరిథమ్. Linux సర్వర్‌లో కెర్నల్ మాడ్యూల్ ఇన్‌స్టాల్ చేయాలి. వివరాలకు [TCP Brutal](/configuration/shared/tcp-brutal/) చూడండి.

**5**:

Android, Apple ప్లాట్‌ఫామ్‌లలోని గ్రాఫికల్ క్లయింట్‌లలో మాత్రమే మద్దతు ఉంది.

#### 1.7.0-rc.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.7

* macOS: స్టాండ్‌అలోన్ గ్రాఫికల్ క్లయింట్‌లో SystemExtensionను అన్‌ఇన్‌స్టాల్ చేయడానికి బటన్ జోడించబడింది
* TUIC/Hysteria2 ఇన్‌బౌండ్‌లలో UDP వినియోగదారు సందర్భం లేకపోయే సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-rc.2

* TUIC/Hysteria2 ఇన్‌బౌండ్‌లలో UDP వినియోగదారు సందర్భం లేకపోయే సమస్య పరిష్కరించబడింది
* macOS: స్టాండ్‌అలోన్ గ్రాఫికల్ క్లయింట్‌లో SystemExtensionను అన్‌ఇన్‌స్టాల్ చేయడానికి బటన్ జోడించబడింది

#### 1.6.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-rc.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-beta.5

* gVisor 20231113.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-beta.4

* `wifi_ssid`, `wifi_bssid` రూట్, DNS నియమాలు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Android, Apple ప్లాట్‌ఫామ్‌లలోని గ్రాఫికల్ క్లయింట్‌లలో మాత్రమే మద్దతు ఉంది.

#### 1.7.0-beta.3

* సున్నాగా ఉన్న TTL తప్పుగా రీసెట్ అయ్యే సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.5

* TUIC ఇన్‌బౌండ్ ప్రామాణీకరణ విఫలమైనప్పుడు క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-beta.2

* TUIC ఇన్‌బౌండ్ ప్రామాణీకరణ విఫలమైనప్పుడు క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* quic-go v0.40.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-beta.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.3

* iOS/Android: ప్రొఫైల్ ఆటోమేటిక్ అప్‌డేట్ సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-alpha.11

* iOS/Android: ప్రొఫైల్ ఆటోమేటిక్ అప్‌డేట్ సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-alpha.10

* TLSతో tcp-brutal పనిచేయని సమస్య పరిష్కరించబడింది
* కొన్ని సందర్భాల్లో Android క్లయింట్ మూసివేయబడని సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.1

* మా [Android క్లయింట్](/clients/android/) ఇప్పుడు Google Play Storeలో అందుబాటులో ఉంది ▶️
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-alpha.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.7.0-alpha.4

* మల్టీప్లెక్స్, UoT సర్వర్‌లు ఇన్‌బౌండ్‌కు మైగ్రేట్ చేయబడ్డాయి **1**
* మల్టీప్లెక్స్‌కు TCP Brutal మద్దతు జోడించబడింది **2**

**1**:

1.7.0 నుండి మల్టీప్లెక్సింగ్ మద్దతు డిఫాల్ట్‌గా ప్రారంభించబడదు. ఇన్‌బౌండ్ ఎంపికల్లో స్పష్టంగా ప్రారంభించాలి.

**2**

TCPలో Hysteria Brutal రద్దీ నియంత్రణ అల్గోరిథమ్. Linux సర్వర్‌లో కెర్నల్ మాడ్యూల్ ఇన్‌స్టాల్ చేయాలి. వివరాలకు [TCP Brutal](/configuration/shared/tcp-brutal/) చూడండి.

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ట్రాన్స్‌పోర్ట్](/configuration/shared/v2ray-transport/#httpupgrade)కు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

V2Ray 5.10.0లో ప్రవేశపెట్టబడింది.

కొత్త HTTPUpgrade ట్రాన్స్‌పోర్ట్ WebSocket కంటే మెరుగైన పనితీరును అందిస్తుంది. CDN దుర్వినియోగానికి మరింత అనుకూలం.

### 1.6.0

* దోష పరిష్కారాలు, మెరుగుదలలు

1.5 నుండి ముఖ్యమైన మార్పులు:

* మా [Apple tvOS క్లయింట్](/clients/apple/) ఇప్పుడు App Storeలో అందుబాటులో ఉంది 🍎
* TUIC, Hysteria2 కోసం BBR రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది **1**
* Hysteria2 కోసం brutal రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది
* Hysteria2కు `brutal_debug` ఎంపిక జోడించబడింది
* పాత Hysteria ప్రోటోకాల్ అప్‌డేట్ చేయబడింది **2**
* స్వీయ సంతకం కోసం TLS కీ జతను రూపొందించే ఆదేశం జోడించబడింది
* ముందుగా అంగీకరించినట్లుగా [ఉపసంహరణకు గుర్తించిన ఫీచర్లు](/deprecated/) తొలగించబడ్డాయి

**1**:

ప్రస్తుతం ఉన్న Golang BBR రద్దీ నియంత్రణ అమలుల్లో దేనికీ సమీక్ష లేదా యూనిట్ పరీక్షలు జరగలేదు. పాత అమలులో పలుమార్లు పంపే లోపాలను సరిచేయడానికి ఈ అప్‌డేట్ ఉద్దేశించబడింది. కొత్త సమస్యలు రావచ్చు.

**2**

అసలు రచయితతో చర్చల ఆధారంగా పాత ప్రోటోకాల్‌లోని (Hysteria 1) brutal రద్దీ నియంత్రణ, QUIC ప్రోటోకాల్ పారామితులు Hysteria 2తో సరిపోలేలా అప్‌డేట్ చేయబడ్డాయి

#### 1.7.0-alpha.2

* 1.7.0-alpha.1లో తలెత్తిన దోషాలు సరిచేయబడ్డాయి

#### 1.7.0-alpha.1

* TUN ఇన్‌బౌండ్‌కు [రూట్‌లను మినహాయించే సదుపాయం](/configuration/inbound/tun/) జోడించబడింది
* `udp_disable_domain_unmapping` [ఇన్‌బౌండ్ లిజెన్ ఎంపిక](/configuration/shared/listen/) జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ప్రారంభిస్తే డొమైన్‌ను లక్ష్యంగా చేసుకున్న UDP ప్రాక్సీ అభ్యర్థనలకు ప్రతిస్పందనలో మ్యాప్ చేసిన డొమైన్‌కు బదులు అసలు ప్యాకెట్ చిరునామా పంపబడుతుంది.

డొమైన్ చిరునామాలతో UDP ప్యాకెట్‌లను స్వీకరించలేని Surge వంటి క్లయింట్‌లతో అనుకూలత కోసం ఈ ఎంపిక ఉపయోగపడుతుంది.

#### 1.5.5

* Linux కోసం IPv6 `auto_route` సరిచేయబడింది **1**
* పాత Windows, macOS సిస్టమ్‌ల కోసం లెగసీ బిల్డ్‌లు జోడించబడ్డాయి **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`auto_route` ప్రారంభించి `strict_route` నిలిపివేస్తే ఇప్పుడు బాహ్య IPv6 చిరునామాల నుండి పరికరాన్ని చేరుకోవచ్చు.

**2**:

Windows 7, 8, Server 2008, Server 2012, macOS 10.13 High Sierra, 10.14 Mojaveలో పనిచేసే చివరి వెర్షన్ అయిన Go 1.20తో బిల్డ్ చేయబడింది.

#### 1.6.0-rc.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-rc.1

* పాత Windows, macOS సిస్టమ్‌ల కోసం లెగసీ బిల్డ్‌లు జోడించబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

Windows 7, 8, Server 2008, Server 2012, macOS 10.13 High Sierra, 10.14 Mojaveలో పనిచేసే చివరి వెర్షన్ అయిన Go 1.20తో బిల్డ్ చేయబడింది.

#### 1.6.0-beta.4

* Linux కోసం IPv6 `auto_route` సరిచేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`auto_route` ప్రారంభించి `strict_route` నిలిపివేస్తే ఇప్పుడు బాహ్య IPv6 చిరునామాల నుండి పరికరాన్ని చేరుకోవచ్చు.

#### 1.5.4

* arm32 పరికరాల్లో Clash కాష్ క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-beta.3

* పాత Hysteria ప్రోటోకాల్ అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**

అసలు రచయితతో చర్చల ఆధారంగా పాత ప్రోటోకాల్‌లోని (Hysteria 1) brutal రద్దీ నియంత్రణ, QUIC ప్రోటోకాల్ పారామితులు Hysteria 2తో సరిపోలేలా అప్‌డేట్ చేయబడ్డాయి

#### 1.6.0-beta.2

* స్వీయ సంతకం కోసం TLS కీ జతను రూపొందించే ఆదేశం జోడించబడింది
* Hysteria2 కోసం brutal రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది
* arm32 పరికరాల్లో Clash కాష్ క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* golang.org/x/net v0.17.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-beta.3

* పాత Hysteria ప్రోటోకాల్ అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**

అసలు రచయితతో చర్చల ఆధారంగా పాత ప్రోటోకాల్‌లోని (Hysteria 1) brutal రద్దీ నియంత్రణ, QUIC ప్రోటోకాల్ పారామితులు Hysteria 2తో సరిపోలేలా అప్‌డేట్ చేయబడ్డాయి

#### 1.6.0-beta.2

* స్వీయ సంతకం కోసం TLS కీ జతను రూపొందించే ఆదేశం జోడించబడింది
* Hysteria2 కోసం brutal రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది
* arm32 పరికరాల్లో Clash కాష్ క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* golang.org/x/net v0.17.0కు అప్‌డేట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.5.3

* Android 14తో అనుకూలత సమస్య పరిష్కరించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-beta.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-alpha.5

* Android 14తో అనుకూలత సమస్య పరిష్కరించబడింది
* TUIC, Hysteria2 కోసం BBR రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ప్రస్తుతం ఉన్న Golang BBR రద్దీ నియంత్రణ అమలుల్లో దేనికీ సమీక్ష లేదా యూనిట్ పరీక్షలు జరగలేదు. 1.6.0-alpha.1లో ప్రవేశపెట్టిన కొత్త అమలులో మెమరీ లీక్‌ను సరిచేయడానికి ఈ అప్‌డేట్ ఉద్దేశించబడింది. కొత్త సమస్యలు రావచ్చు.

#### 1.6.0-alpha.4

* Hysteria2కు `brutal_debug` ఎంపిక జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.5.2

* మా [Apple tvOS క్లయింట్](/clients/apple/) ఇప్పుడు App Storeలో అందుబాటులో ఉంది 🍎
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-alpha.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-alpha.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.5.1

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.6.0-alpha.1

* TUIC, Hysteria2 కోసం BBR రద్దీ నియంత్రణ అప్‌డేట్ చేయబడింది **1**
* quic-go v0.39.0కు అప్‌డేట్ చేయబడింది
* gVisor 20230814.0కు అప్‌డేట్ చేయబడింది
* ముందుగా అంగీకరించినట్లుగా [ఉపసంహరణకు గుర్తించిన ఫీచర్లు](/deprecated/) తొలగించబడ్డాయి
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ప్రస్తుతం ఉన్న Golang BBR రద్దీ నియంత్రణ అమలుల్లో దేనికీ సమీక్ష లేదా యూనిట్ పరీక్షలు జరగలేదు. పాత అమలులో పలుమార్లు పంపే లోపాలను సరిచేయడానికి ఈ అప్‌డేట్ ఉద్దేశించబడింది. కొత్త సమస్యలు రావచ్చు.

### 1.5.0

* దోష పరిష్కారాలు, మెరుగుదలలు

1.4 నుండి ముఖ్యమైన మార్పులు:

* TLS [ECH సర్వర్](/configuration/shared/tls/)కు మద్దతు జోడించబడింది
* TLS ECH క్లయింట్ కాన్ఫిగరేషన్ మెరుగుపరచబడింది
* TLS ECH కీ జత జనరేటర్ జోడించబడింది **1**
* QUIC ఆధారిత ప్రోటోకాల్‌లకు TLS ECH మద్దతు జోడించబడింది **2**
* HTTP ఇన్‌బౌండ్‌లో `set_system_proxy` ఎంపికకు KDE మద్దతు జోడించబడింది
* Hysteria2 ప్రోటోకాల్‌కు మద్దతు జోడించబడింది **3**
* `Selector`, `URLTest` అవుట్‌బౌండ్‌లకు `interrupt_exist_connections` ఎంపిక జోడించబడింది **4**
* ACME TLS సర్టిఫికెట్ జారీదారుకు DNS01 ఛాలెంజ్ మద్దతు జోడించబడింది **5**
* `merge` ఆదేశం జోడించబడింది **6**
* [ఉపసంహరించనున్న ఫీచర్లు](/deprecated/) గుర్తించబడ్డాయి

**1**:

ఆదేశం: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC`, `V2ray QUIC transport`తో సహా అన్ని ఇన్‌బౌండ్‌లు, అవుట్‌బౌండ్‌లకు మద్దతు ఉంది.

**3**:

[Hysteria2 ఇన్‌బౌండ్](/configuration/inbound/hysteria2/), [Hysteria2 అవుట్‌బౌండ్](/configuration/outbound/hysteria2/) చూడండి

ప్రోటోకాల్ వివరణ కోసం చూడండి: [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

ఎంచుకున్న అవుట్‌బౌండ్ మారినప్పుడు ప్రస్తుత కనెక్షన్‌లను నిలిపివేస్తుంది.

ఈ సెట్టింగ్ ఇన్‌బౌండ్ కనెక్షన్‌లకు మాత్రమే వర్తిస్తుంది. అంతర్గత కనెక్షన్‌లు ఎల్లప్పుడూ నిలిపివేయబడతాయి.

**5**:

`Alibaba Cloud DNS`, `Cloudflare`కు మాత్రమే మద్దతు ఉంది. [ACME ఫీల్డ్‌లు](/configuration/shared/tls#acme-ఫీల్డ్లు-acme-fields), [DNS01 ఛాలెంజ్ ఫీల్డ్‌లు](/configuration/shared/dns01_challenge/) చూడండి.

**6**:

ఈ ఆదేశం కాన్ఫిగరేషన్ ఫైల్‌లో పాత్‌ల ద్వారా సూచించిన TLS సర్టిఫికెట్‌లు, SSH ప్రైవేట్ కీలు వంటి వనరులను కూడా పార్స్ చేసి వాటిని కాన్ఫిగరేషన్‌లోనే పొందుపరుస్తుంది.

#### 1.5.0-rc.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.4.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.5.0-rc.5

* SOCKS5లో ఇన్‌బౌండ్ ప్రామాణీకరణ సరిగా జరగకపోవడం వల్ల ఏర్పడిన భద్రతా లోపం సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**భద్రతా సూచన**

ఈ అప్‌డేట్ sing-box SOCKS ఇన్‌బౌండ్‌లోని ప్రామాణీకరణ లోపాన్ని పరిష్కరిస్తుంది. ఈ లోపంతో దాడి చేసేవారు ప్రత్యేక అభ్యర్థనలు రూపొందించి వినియోగదారు ప్రామాణీకరణను దాటవేయగలరు. వినియోగదారు ప్రామాణీకరణ గల SOCKS సర్వర్లను అసురక్షిత వాతావరణంలో అందుబాటులో ఉంచిన వారంతా వెంటనే అప్‌డేట్ చేయాలని సిఫార్సు చేస్తున్నాం.

#### 1.4.5

* SOCKS5లో ఇన్‌బౌండ్ ప్రామాణీకరణ సరిగా జరగకపోవడం వల్ల ఏర్పడిన భద్రతా లోపం సరిచేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**భద్రతా సూచన**

ఈ అప్‌డేట్ sing-box SOCKS ఇన్‌బౌండ్‌లోని ప్రామాణీకరణ లోపాన్ని పరిష్కరిస్తుంది. ఈ లోపంతో దాడి చేసేవారు ప్రత్యేక అభ్యర్థనలు రూపొందించి వినియోగదారు ప్రామాణీకరణను దాటవేయగలరు. వినియోగదారు ప్రామాణీకరణ గల SOCKS సర్వర్లను అసురక్షిత వాతావరణంలో అందుబాటులో ఉంచిన వారంతా వెంటనే అప్‌డేట్ చేయాలని సిఫార్సు చేస్తున్నాం.

#### 1.5.0-rc.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.5.0-beta.12

* `merge` ఆదేశం జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఈ ఆదేశం కాన్ఫిగరేషన్ ఫైల్‌లో పాత్‌ల ద్వారా సూచించిన TLS సర్టిఫికెట్‌లు, SSH ప్రైవేట్ కీలు వంటి వనరులను కూడా పార్స్ చేసి వాటిని కాన్ఫిగరేషన్‌లోనే పొందుపరుస్తుంది.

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

* ACME TLS సర్టిఫికెట్ జారీదారుకు DNS01 ఛాలెంజ్ మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

`Alibaba Cloud DNS`, `Cloudflare`కు మాత్రమే మద్దతు ఉంది. [ACME ఫీల్డ్‌లు](/configuration/shared/tls#acme-ఫీల్డ్లు-acme-fields), [DNS01 ఛాలెంజ్ ఫీల్డ్‌లు](/configuration/shared/dns01_challenge/) చూడండి.

#### 1.5.0-beta.10

* `Selector`, `URLTest` అవుట్‌బౌండ్‌లకు `interrupt_exist_connections` ఎంపిక జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఎంచుకున్న అవుట్‌బౌండ్ మారినప్పుడు ప్రస్తుత కనెక్షన్‌లను నిలిపివేస్తుంది.

ఈ సెట్టింగ్ ఇన్‌బౌండ్ కనెక్షన్‌లకు మాత్రమే వర్తిస్తుంది. అంతర్గత కనెక్షన్‌లు ఎల్లప్పుడూ నిలిపివేయబడతాయి.

#### 1.4.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.5.0-beta.8

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.4.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.5.0-beta.6

* అధికారిక Hysteria2 సర్వర్, క్లయింట్‌లతో అనుకూలత సమస్యలు పరిష్కరించబడ్డాయి
* దోష పరిష్కారాలు, మెరుగుదలలు
* [ఉపసంహరించనున్న ఫీచర్లు](/deprecated/) గుర్తించబడ్డాయి

#### 1.5.0-beta.3

* దోష పరిష్కారాలు, మెరుగుదలలు
* Hysteria2 డాక్యుమెంటేషన్ అప్‌డేట్ చేయబడింది **1**

**1**:

`fastOpen=false` లేదా UDP MTU >= 1200 వాడినప్పుడు అధికారిక Hysteria2 సర్వర్, క్లయింట్‌లతో వచ్చే అనుకూలత సమస్యలపై గమనికలు జోడించబడ్డాయి.

#### 1.5.0-beta.2

* Hysteria2 ప్రోటోకాల్‌కు మద్దతు జోడించబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

[Hysteria2 ఇన్‌బౌండ్](/configuration/inbound/hysteria2/), [Hysteria2 అవుట్‌బౌండ్](/configuration/outbound/hysteria2/) చూడండి

ప్రోటోకాల్ వివరణ కోసం చూడండి: [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* TLS [ECH సర్వర్](/configuration/shared/tls/)కు మద్దతు జోడించబడింది
* TLS ECH క్లయింట్ కాన్ఫిగరేషన్ మెరుగుపరచబడింది
* TLS ECH కీ జత జనరేటర్ జోడించబడింది **1**
* QUIC ఆధారిత ప్రోటోకాల్‌లకు TLS ECH మద్దతు జోడించబడింది **2**
* HTTP ఇన్‌బౌండ్‌లో `set_system_proxy` ఎంపికకు KDE మద్దతు జోడించబడింది

**1**:

ఆదేశం: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria`, `TUIC`, `V2ray QUIC transport`తో సహా అన్ని ఇన్‌బౌండ్‌లు, అవుట్‌బౌండ్‌లకు మద్దతు ఉంది.

#### 1.4.1

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.4.0

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

1.3 నుండి ముఖ్యమైన మార్పులు:

* TUICకు మద్దతు జోడించబడింది **1**
* TUIC క్లయింట్‌కు `udp_over_stream` ఎంపిక జోడించబడింది **2**
* MultiPath TCPకి మద్దతు జోడించబడింది **3**
* TUN ఇన్‌బౌండ్‌కు `include_interface`, `exclude_interface` ఎంపికలు జోడించబడ్డాయి
* నెట్‌వర్క్ లేనప్పుడు లేదా పరికరం నిష్క్రియంగా ఉన్నప్పుడు పునరావృతమయ్యే పనులు తాత్కాలికంగా నిలిపివేయబడతాయి
* Android, Apple ప్లాట్‌ఫామ్ క్లయింట్‌లు మెరుగుపరచబడ్డాయి

*1*:

[TUIC ఇన్‌బౌండ్](/configuration/inbound/tuic/), [TUIC అవుట్‌బౌండ్](/configuration/outbound/tuic/) చూడండి

**2**:

ఇది [UDP over TCP ప్రోటోకాల్](/configuration/shared/udp-over-tcp/)ను TUICకు అనువర్తించిన రూపం. TUICలో లేని QUIC స్ట్రీమ్ ఆధారిత UDP రిలే మోడ్‌ను అందించడానికి రూపొందించబడింది. ఇది అదనపు ప్రోటోకాల్ కాబట్టి సర్వర్‌గా sing-box లేదా ఈ ప్రోటోకాల్‌కు అనుకూలమైన మరో ప్రోగ్రామ్ వాడాలి.

సాధారణ UDP ప్రాక్సీ వినియోగంలో ఈ మోడ్‌తో ప్రయోజనం లేదు. స్ట్రీమింగ్ UDP ట్రాఫిక్‌ను (ప్రధానంగా QUIC స్ట్రీమ్‌లను) రిలే చేయడానికే వాడాలి.

*3*:

sing-boxను Go 1.21తో కంపైల్ చేయాలి.

#### 1.4.0-rc.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.4.0-rc.2

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.4.0-rc.1

* TUIC UDP సరిచేయబడింది

#### 1.4.0-beta.6

* TUIC క్లయింట్‌కు `udp_over_stream` ఎంపిక జోడించబడింది **1**
* TUN ఇన్‌బౌండ్‌కు `include_interface`, `exclude_interface` ఎంపికలు జోడించబడ్డాయి
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

ఇది [UDP over TCP ప్రోటోకాల్](/configuration/shared/udp-over-tcp/)ను TUICకు అనువర్తించిన రూపం. TUICలో లేని QUIC స్ట్రీమ్ ఆధారిత UDP రిలే మోడ్‌ను అందించడానికి రూపొందించబడింది. ఇది అదనపు ప్రోటోకాల్ కాబట్టి సర్వర్‌గా sing-box లేదా ఈ ప్రోటోకాల్‌కు అనుకూలమైన మరో ప్రోగ్రామ్ వాడాలి.

సాధారణ UDP ప్రాక్సీ వినియోగంలో ఈ మోడ్‌తో ప్రయోజనం లేదు. స్ట్రీమింగ్ UDP ట్రాఫిక్‌ను (ప్రధానంగా QUIC స్ట్రీమ్‌లను) రిలే చేయడానికే వాడాలి.

#### 1.4.0-beta.5

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.4.0-beta.4

* గ్రాఫికల్ క్లయింట్‌లు: గ్రూప్ విస్తరణ స్థితి నిల్వ చేయబడుతుంది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.4.0-beta.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.4.0-beta.2

* MultiPath TCPకి మద్దతు జోడించబడింది **1**
* అప్‌స్ట్రీమ్ మార్పుల కారణంగా Go 1.18, 1.19లో QUICకు మద్దతు నిలిపివేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

*1*:

sing-boxను Go 1.21తో కంపైల్ చేయాలి.

#### 1.4.0-beta.1

* TUICకు మద్దతు జోడించబడింది **1**
* నెట్‌వర్క్ లేనప్పుడు లేదా పరికరం నిష్క్రియంగా ఉన్నప్పుడు పునరావృతమయ్యే పనులు తాత్కాలికంగా నిలిపివేయబడతాయి
* దోష పరిష్కారాలు, మెరుగుదలలు

*1*:

[TUIC ఇన్‌బౌండ్](/configuration/inbound/tuic/), [TUIC అవుట్‌బౌండ్](/configuration/outbound/tuic/) చూడండి

#### 1.3.6

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.3.5

* దోష పరిష్కారాలు, మెరుగుదలలు
* మా [Apple tvOS](/clients/apple/) క్లయింట్ అప్లికేషన్‌ల పరిచయం **1**
* Android క్లయింట్‌లో యాప్‌వారీ ప్రాక్సీకి, యాప్ ఇన్‌స్టాల్/అప్‌డేట్ ట్రిగ్గర్‌లకు మద్దతు జోడించబడింది
* Android/iOS/macOS క్లయింట్‌లలో ప్రొఫైల్‌ను షేర్ చేయడానికి మద్దతు జోడించబడింది

**1**:

tvOS 17 అవసరం కావడంతో ప్రస్తుతం యాప్‌ను App Storeకు సమర్పించలేం. TestFlight ద్వారానే డౌన్‌లోడ్ చేయవచ్చు.

#### 1.3.4

* దోష పరిష్కారాలు, మెరుగుదలలు
* ఇప్పుడు మేము [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) లో ఉన్నాం, ఎప్పటికీ ఉచితమే! సమీక్ష మరింత కఠినంగా, నెమ్మదిగా జరగడం వల్ల స్టోర్ వెర్షన్‌ల విడుదల ఆలస్యమవుతుందని గమనించండి.
* macOS క్లయింట్‌కు స్టాండ్‌అలోన్ వెర్షన్ రూపొందించాం (అసలు అప్లికేషన్ ఎక్స్‌టెన్షన్ App Store పంపిణీపై ఆధారపడుతుంది). విడుదల ఫైల్‌ల నుండి SFM-version-universal.zipగా డౌన్‌లోడ్ చేయవచ్చు.

#### 1.3.3

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.3.1-rc.1

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3.1-beta.3

* మా [కొత్త iOS](/clients/apple/), [macOS](/clients/apple/) క్లయింట్ అప్లికేషన్‌ల పరిచయం **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

పాత TestFlight లింక్, యాప్ ఇకపై చెల్లవు.

#### 1.3.1-beta.2

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3.1-beta.1

* దోష పరిష్కారాలు, మెరుగుదలలు

### 1.3.0

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

1.2 నుండి ముఖ్యమైన మార్పులు:

* [FakeIP](/configuration/dns/fakeip/)కి మద్దతు జోడించబడింది **1**
* మల్టీప్లెక్స్ మెరుగుపరచబడింది **2**
* [DNS రివర్స్ మ్యాపింగ్](/configuration/dns#reverse_mapping)కు మద్దతు జోడించబడింది
* `rewrite_ttl` DNS నియమ చర్య జోడించబడింది
* `store_fakeip` Clash API ఎంపిక జోడించబడింది
* [WireGuard](/configuration/outbound/wireguard#peers) అవుట్‌బౌండ్‌కు బహుళ పీర్‌ల మద్దతు జోడించబడింది
* లూప్‌బ్యాక్ గుర్తింపు జోడించబడింది
* Clash APIకి Clash.Meta APIతో అనుకూలత జోడించబడింది
* పేర్కొన్న Clash `external_ui` డైరెక్టరీ ఖాళీగా ఉంటే డిఫాల్ట్‌గా Yacd-meta డౌన్‌లోడ్ చేయబడుతుంది
* HTTP అవుట్‌బౌండ్‌కు పాత్, హెడర్‌ల ఎంపిక జోడించబడింది
* నెట్‌వర్క్ మారిన తర్వాత URLTest మళ్లీ తనిఖీ చేస్తుంది
* iOS కోసం `system` TUN స్టాక్ సరిచేయబడింది
* Android/iOS కోసం నెట్‌వర్క్ మానిటర్ సరిచేయబడింది
* VLESS, XUDP ప్రోటోకాల్‌లు అప్‌డేట్ చేయబడ్డాయి
* Clash API వంటి ట్రాఫిక్ గణాంక వ్యవస్థలతో splice ఇప్పుడు పనిచేస్తుంది
* నిష్క్రియ కనెక్షన్‌ల మెమరీ వినియోగం గణనీయంగా తగ్గింది
* DNS క్యాషింగ్ మెరుగుపరచబడింది
* DNSకు `independent_cache` [ఎంపిక](/configuration/dns#independent_cache) జోడించబడింది
* Shadowsocks క్లయింట్ కొత్తగా అమలు చేయబడింది
* VLESS అవుట్‌బౌండ్‌కు మల్టీప్లెక్స్ మద్దతు జోడించబడింది
* సిస్టమ్ TUN స్టాక్ పనిచేయడానికి Windows ఫైర్‌వాల్ నియమాలు ఆటోమేటిక్‌గా జోడించబడతాయి
* shadow-tls క్లయింట్‌లో TLS 1.2 మద్దతు సరిచేయబడింది
* Clash కాష్ ఫైల్‌కు `cache_id` [ఎంపిక](/configuration/experimental/cache-file/#cache_id) జోడించబడింది
* Android కోసం `local` DNS ట్రాన్స్‌పోర్ట్ సరిచేయబడింది

*1*:

మరింత సమాచారం కోసం [తరచుగా అడిగే ప్రశ్నలు](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) చూడండి.

*2*:

కొత్త `h2mux` మల్టీప్లెక్స్ ప్రోటోకాల్, `padding` మల్టీప్లెక్స్ ఎంపిక జోడించబడ్డాయి. [మల్టీప్లెక్స్](/configuration/shared/multiplex/) చూడండి.

#### 1.3-rc2

* Android కోసం `local` DNS ట్రాన్స్‌పోర్ట్ సరిచేయబడింది
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3-rc1

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3-beta14

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.3-beta13

* fakeip డొమైన్‌లను రిజాల్వ్ చేసే విధానం సరిచేయబడింది  **1**
* L3 రూటింగ్‌ను ఉపసంహరించనున్నట్లు గుర్తించబడింది
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

**1**:

కనెక్షన్ గమ్యస్థాన చిరునామా fakeip నుండి వస్తే సర్వర్ రకం fakeipగా ఉన్న DNS నియమాలు దాటవేయబడతాయి.

#### 1.3-beta12

* సిస్టమ్ TUN స్టాక్ పనిచేయడానికి Windows ఫైర్‌వాల్ నియమాలు ఆటోమేటిక్‌గా జోడించబడతాయి
* shadow-tls క్లయింట్‌లో TLS 1.2 మద్దతు సరిచేయబడింది
* Clash కాష్ ఫైల్‌కు `cache_id` [ఎంపిక](/configuration/experimental/cache-file/#cache_id) జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.3-beta11

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3-beta10

* డైరెక్ట్ కాపీ మెరుగుపరచబడింది **1**
* DNS క్యాషింగ్ మెరుగుపరచబడింది
* DNSకు `independent_cache` [ఎంపిక](/configuration/dns#independent_cache) జోడించబడింది
* Shadowsocks క్లయింట్ కొత్తగా అమలు చేయబడింది **2**
* VLESS అవుట్‌బౌండ్‌కు మల్టీప్లెక్స్ మద్దతు జోడించబడింది
* WireGuard gVisor TCP కనెక్షన్‌లకు TCP కీప్‌అలైవ్ సెట్ చేయబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

* Clash API వంటి ట్రాఫిక్ గణాంక వ్యవస్థలతో splice ఇప్పుడు పనిచేస్తుంది
* నిష్క్రియ కనెక్షన్‌ల మెమరీ వినియోగం గణనీయంగా తగ్గింది

**2**:

పనితీరు మెరుగైంది, మెమరీ వినియోగం తగ్గింది.

#### 1.3-beta9

* మల్టీప్లెక్స్ మెరుగుపరచబడింది **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

*1*:

కొత్త `h2mux` మల్టీప్లెక్స్ ప్రోటోకాల్, `padding` మల్టీప్లెక్స్ ఎంపిక జోడించబడ్డాయి. [మల్టీప్లెక్స్](/configuration/shared/multiplex/) చూడండి.

#### 1.2.6

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3-beta8

* iOS కోసం `system` TUN స్టాక్ సరిచేయబడింది
* Android/iOS కోసం నెట్‌వర్క్ మానిటర్ సరిచేయబడింది
* VLESS, XUDP ప్రోటోకాల్‌లు అప్‌డేట్ చేయబడ్డాయి **1**
* దోష పరిష్కారాలు, మెరుగుదలలు

*1*:

vision ఫ్లో ప్రారంభించినట్లయితే VLESSలో XUDPకు ఇది మునుపటి వెర్షన్‌లతో అనుకూలత లేని అప్‌డేట్.

#### 1.3-beta7

* HTTP అవుట్‌బౌండ్‌కు `path`, `headers` ఎంపికలు జోడించబడ్డాయి
* Shadowsocks లెగసీ AEAD ఇన్‌బౌండ్‌కు బహుళ వినియోగదారుల మద్దతు జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.2.4

* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.3-beta6

* WireGuard తిరిగి కనెక్ట్ అయ్యే విధానం సరిచేయబడింది
* నెట్‌వర్క్ మారిన తర్వాత URLTest మళ్లీ తనిఖీ చేస్తుంది
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3-beta5

* Clash APIకి Clash.Meta APIతో అనుకూలత జోడించబడింది
* పేర్కొన్న Clash `external_ui` డైరెక్టరీ ఖాళీగా ఉంటే డిఫాల్ట్‌గా Yacd-meta డౌన్‌లోడ్ చేయబడుతుంది
* HTTP అవుట్‌బౌండ్‌కు పాత్, హెడర్‌ల ఎంపిక జోడించబడింది
* దోష పరిష్కారాలు, మెరుగుదలలు

#### 1.3-beta4

* దోషాలు సరిచేయబడ్డాయి

#### 1.3-beta2

* పేర్కొన్న Clash `external_ui` డైరెక్టరీ ఖాళీగా ఉంటే clash-dashboard డౌన్‌లోడ్ చేయబడుతుంది
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.3-beta1

* [DNS రివర్స్ మ్యాపింగ్](/configuration/dns#reverse_mapping)కు మద్దతు జోడించబడింది
* [L3 రూటింగ్](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md)కు మద్దతు జోడించబడింది **1**
* `rewrite_ttl` DNS నియమ చర్య జోడించబడింది
* [FakeIP](/configuration/dns/fakeip/)కి మద్దతు జోడించబడింది **2**
* `store_fakeip` Clash API ఎంపిక జోడించబడింది
* [WireGuard](/configuration/outbound/wireguard#peers) అవుట్‌బౌండ్‌కు బహుళ పీర్‌ల మద్దతు జోడించబడింది
* లూప్‌బ్యాక్ గుర్తింపు జోడించబడింది

*1*:

ప్రస్తుతం దీన్ని [కనెక్షన్‌లను నేరుగా WireGuardకు రూట్ చేయడానికి](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) లేదా IP స్థాయిలో కనెక్షన్‌లను బ్లాక్ చేయడానికి వాడవచ్చు.

*2*:

మరింత సమాచారం కోసం [తరచుగా అడిగే ప్రశ్నలు](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) చూడండి.

#### 1.2.3

* మా [కొత్త Android క్లయింట్ అప్లికేషన్](/clients/android/) పరిచయం
* UDP డొమైన్ గమ్యస్థాన NAT మెరుగుపరచబడింది
* reality ప్రోటోకాల్ అప్‌డేట్ చేయబడింది
* DNS ప్రతిస్పందన TTL గణన సరిచేయబడింది
* V2Ray HTTP ట్రాన్స్‌పోర్ట్ అనుకూలత సమస్య పరిష్కరించబడింది
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.2.2

* DNS నియమంలో `any` అవుట్‌బౌండ్ అంగీకరించబడుతుంది **1**
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

*1*:

ఇప్పుడు సర్వర్ డొమైన్‌లన్నింటినీ `domain` నియమంలో నింపే బదులు సర్వర్ చిరునామా క్వెరీలను సరిపోల్చడానికి `any` అవుట్‌బౌండ్ నియమాన్ని వాడవచ్చు.

#### 1.2.1

* V2Ray HTTP ట్రాన్స్‌పోర్ట్ అభ్యర్థనలో డిఫాల్ట్ హోస్ట్ లేకపోయే సమస్య పరిష్కరించబడింది
* macOSలో TUN ప్రారంభించినప్పుడు లేదా మూసివేసినప్పుడు DNS కాష్ క్లియర్ చేయబడుతుంది
* systemd-resolvedతో TUN DNS హైజాకింగ్ అనుకూలత సమస్య పరిష్కరించబడింది

### 1.2.0

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

1.1 నుండి ముఖ్యమైన మార్పులు:

* మా [కొత్త iOS క్లయింట్ అప్లికేషన్](/clients/apple/) పరిచయం
* [UDP over TCP ప్రోటోకాల్ వెర్షన్ 2](/configuration/shared/udp-over-tcp/) పరిచయం
* TUN ఇన్‌బౌండ్‌కు [ప్లాట్‌ఫామ్ ఎంపికలు](/configuration/inbound/tun#platform) జోడించబడ్డాయి
* [ShadowTLS ప్రోటోకాల్ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) జోడించబడింది
* [VLESS సర్వర్](/configuration/inbound/vless/), [vision](/configuration/outbound/vless#flow)కు మద్దతు జోడించబడింది
* [reality TLS](/configuration/shared/tls/)కు మద్దతు జోడించబడింది
* [NTP సేవ](/configuration/ntp/) జోడించబడింది
* [DHCP DNS సర్వర్](/configuration/dns/server/)కు మద్దతు జోడించబడింది
* SSH [హోస్ట్ కీ ధ్రువీకరణ](/configuration/outbound/ssh/)కు మద్దతు జోడించబడింది
* [query_type](/configuration/dns/rule/) DNS నియమ అంశం జోడించబడింది
* V2Ray ట్రాన్స్‌పోర్ట్‌కు ఫాల్‌బ్యాక్ మద్దతు జోడించబడింది
* HTTP ఆధారిత V2Ray ట్రాన్స్‌పోర్ట్‌లకు అనుకూల TLS సర్వర్ మద్దతు జోడించబడింది
* HTTP ఆధారిత V2Ray ట్రాన్స్‌పోర్ట్‌లకు హెల్త్ చెక్ మద్దతు జోడించబడింది
* బహుళ కాన్ఫిగరేషన్‌లకు మద్దతు జోడించబడింది

#### 1.2-rc1

* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.2-beta10

* బహుళ కాన్ఫిగరేషన్‌లకు మద్దతు జోడించబడింది **1**
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

*1*:

ఇప్పుడు `--config` లేదా `-c` పారామీటర్‌ను పలుమార్లు ఇవ్వవచ్చు. డైరెక్టరీలోని అన్ని కాన్ఫిగరేషన్ ఫైల్‌లను లోడ్ చేయడానికి కొత్త `--config-directory` లేదా `-C` పారామీటర్‌ను వాడవచ్చు.

లోడ్ చేసిన కాన్ఫిగరేషన్ ఫైల్‌లు పేరు ప్రకారం క్రమబద్ధీకరించబడతాయి. విలీన క్రమాన్ని నియంత్రించడానికి ఫైల్ పేరు ముందు సంఖ్యను జోడించండి.

#### 1.1.7

* VMess సర్వర్ స్థిరత్వం మెరుగుపరచబడింది
* Windowsలో `auto_detect_interface` డిఫాల్ట్ ఇంటర్‌ఫేస్‌ను తప్పుగా గుర్తించే సమస్య పరిష్కరించబడింది
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.2-beta9

* [UDP over TCP ప్రోటోకాల్ వెర్షన్ 2](/configuration/shared/udp-over-tcp/) పరిచయం
* HTTP ఆధారిత V2Ray ట్రాన్స్‌పోర్ట్‌లకు హెల్త్ చెక్ మద్దతు జోడించబడింది
* reality TLS కాన్ఫిగరేషన్‌లో short_id పొడవుపై పరిమితి తొలగించబడింది
* దోషాలు సరిచేసి డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.2-beta8

* reality, uTLS లైబ్రరీలు అప్‌డేట్ చేయబడ్డాయి
* Windowsలో `auto_detect_interface` డిఫాల్ట్ ఇంటర్‌ఫేస్‌ను తప్పుగా గుర్తించే సమస్య పరిష్కరించబడింది

#### 1.2-beta7

* VLESS vision ఉపప్రోటోకాల్‌కు, Xray-core క్లయింట్‌కు మధ్య అనుకూలత సమస్య పరిష్కరించబడింది
* VMess సర్వర్ స్థిరత్వం మెరుగుపరచబడింది

#### 1.2-beta6

* మా [కొత్త iOS క్లయింట్ అప్లికేషన్](/clients/apple/) పరిచయం
* TUN ఇన్‌బౌండ్‌కు [ప్లాట్‌ఫామ్ ఎంపికలు](/configuration/inbound/tun#platform) జోడించబడ్డాయి
* HTTP ఆధారిత V2Ray ట్రాన్స్‌పోర్ట్‌లకు అనుకూల TLS సర్వర్ మద్దతు జోడించబడింది
* generate ఆదేశాలు జోడించబడ్డాయి
* VLESSలో డిఫాల్ట్‌గా XUDP ప్రారంభించబడింది
* reality సర్వర్ అప్‌డేట్ చేయబడింది
* vision ప్రోటోకాల్ అప్‌డేట్ చేయబడింది
* [VLESS సర్వర్‌లో వినియోగదారు ఫ్లో](/configuration/inbound/vless#usersflow) సరిచేయబడింది
* దోష పరిష్కారాలు
* డిపెండెన్సీలు అప్‌డేట్ చేయబడ్డాయి

#### 1.2-beta5

* [VLESS సర్వర్](/configuration/inbound/vless/), [vision](/configuration/outbound/vless#flow)కు మద్దతు జోడించబడింది
* [reality TLS](/configuration/shared/tls/)కు మద్దతు జోడించబడింది
* ప్రైవేట్ చిరునామా మ్యాచింగ్ సరిచేయబడింది

#### 1.1.6

* VMess అభ్యర్థన మెరుగుపరచబడింది
* Linuxలో IPv6 రీడైరెక్ట్ సరిచేయబడింది
* GeoIP ప్రైవేట్ చిరునామా మ్యాచింగ్ సరిచేయబడింది
* Hysteria UDP సందేశాన్ని పార్స్ చేసే విధానం సరిచేయబడింది
* SOCKS కనెక్ట్ ప్రతిస్పందన సరిచేయబడింది
* ట్రాన్స్‌పోర్ట్ ప్రారంభిస్తే VMess హెడర్ రక్షణ నిలిపివేయబడుతుంది
* QUIC v2 వెర్షన్ నంబర్, ప్రారంభ సాల్ట్ అప్‌డేట్ చేయబడ్డాయి

#### 1.2-beta4

* [NTP సేవ](/configuration/ntp/) జోడించబడింది
* ShadowTLSకు బహుళ సర్వర్ పేర్లు, బహుళ వినియోగదారుల మద్దతు జోడించబడింది
* ShadowTLS v3కు స్ట్రిక్ట్ మోడ్ మద్దతు జోడించబడింది
* ShadowTLS v3కు uTLS మద్దతు జోడించబడింది

#### 1.2-beta3

* QUIC v2 వెర్షన్ నంబర్, ప్రారంభ సాల్ట్ అప్‌డేట్ చేయబడ్డాయి
* ShadowTLS v3 అమలు సరిచేయబడింది

#### 1.2-beta2

* [ShadowTLS ప్రోటోకాల్ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) జోడించబడింది
* V2Ray ట్రాన్స్‌పోర్ట్‌కు ఫాల్‌బ్యాక్ మద్దతు జోడించబడింది
* Hysteria UDP సందేశాన్ని పార్స్ చేసే విధానం సరిచేయబడింది
* SOCKS కనెక్ట్ ప్రతిస్పందన సరిచేయబడింది
* ట్రాన్స్‌పోర్ట్ ప్రారంభిస్తే VMess హెడర్ రక్షణ నిలిపివేయబడుతుంది

#### 1.2-beta1

* [DHCP DNS సర్వర్](/configuration/dns/server/)కు మద్దతు జోడించబడింది
* SSH [హోస్ట్ కీ ధ్రువీకరణ](/configuration/outbound/ssh/)కు మద్దతు జోడించబడింది
* [query_type](/configuration/dns/rule/) DNS నియమ అంశం జోడించబడింది
* V2Ray [వినియోగదారు గణాంకాల](/configuration/experimental/v2ray-api/#statsusers) API జోడించబడింది
* కొత్త Clash DNS క్వెరీ API జోడించబడింది
* VMess అభ్యర్థన మెరుగుపరచబడింది
* Linuxలో IPv6 రీడైరెక్ట్ సరిచేయబడింది
* GeoIP ప్రైవేట్ చిరునామా మ్యాచింగ్ సరిచేయబడింది

#### 1.1.5

* Go 1.20కు మద్దతు జోడించబడింది
* ఇన్‌బౌండ్ డిఫాల్ట్ DF విలువ సరిచేయబడింది
* Naive ఇన్‌బౌండ్‌కు auth_user రూట్ సరిచేయబడింది
* gRPC లైట్ హెడర్ సరిచేయబడింది
* రూట్ నియమాల్లో డొమైన్ పేర్లకు పెద్ద, చిన్న అక్షరాల తేడా పట్టించుకోబడదు

#### 1.1.4

* DNS లాగ్ సరిచేయబడింది
* h2 కనెక్షన్ మూసివేసిన తర్వాత కూడా దానిలో రాసే సమస్య పరిష్కరించబడింది
* కేవలం IPv6 చిరునామా నుండి UDP DNS ట్రాన్స్‌పోర్ట్ సృష్టించే విధానం సరిచేయబడింది

#### 1.1.2

* HTTP ప్రాక్సీ ప్రామాణీకరణ సరిచేయబడింది
* స్ట్రీమ్ ప్యాకెట్ కనెక్షన్ నుండి వినియోగదారుని పొందే విధానం సరిచేయబడింది
* DNS ప్రతిస్పందన TTL సరిచేయబడింది
* ప్యాకెట్ కనెక్షన్‌ను ఓవర్‌రైడ్ చేసే విధానం సరిచేయబడింది
* సిస్టమ్ ప్రాక్సీ బైపాస్ జాబితా ఇకపై ఓవర్‌రైడ్ చేయబడదు
* DNS లాగ్ మెరుగుపరచబడింది

#### 1.1.1

* ACME కాన్ఫిగరేషన్ సరిచేయబడింది
* VMess ప్యాకెట్ కనెక్షన్ సరిచేయబడింది
* quic-goలో DF సెట్ చేసే ఎర్రర్ సందేశం దాచబడుతుంది

#### 1.1

* Clash కాష్ మూసివేసే విధానం సరిచేయబడింది

1.0 నుండి ముఖ్యమైన మార్పులు:

* Android VPNServiceతో ఉపయోగించడానికి మద్దతు జోడించబడింది
* WireGuard అవుట్‌బౌండ్‌కు TUN మద్దతు జోడించబడింది
* సిస్టమ్ TUN స్టాక్ జోడించబడింది
* కాన్ఫిగరేషన్‌కు వ్యాఖ్యల ఫిల్టర్ జోడించబడింది
* ప్రాక్సీ ప్రోటోకాల్ హెడర్‌ను ఐచ్ఛికంగా అనుమతించే ఎంపిక జోడించబడింది
* Clash మోడ్‌కు, స్థితిని నిల్వ చేయడానికి మద్దతు జోడించబడింది
* అవుట్‌బౌండ్ TLS ఎంపికలకు TLS ECH, uTLS మద్దతు జోడించబడింది
* అంతర్గత simple-obfs, v2ray-plugin జోడించబడ్డాయి
* ShadowsocksR అవుట్‌బౌండ్ జోడించబడింది
* VLESS అవుట్‌బౌండ్, XUDP జోడించబడ్డాయి
* Hysteria TCP హ్యాండ్‌షేక్ ప్రతిస్పందన కోసం నిరీక్షణ తొలగించబడింది
* అన్ని ఇన్‌బౌండ్‌లకు V2Ray mux మద్దతు జోడించబడింది
* VMessకు XUDP మద్దతు జోడించబడింది
* WebSocket రైటర్ మెరుగుపరచబడింది
* TProxy రైట్‌బ్యాక్ మెరుగుపరచబడింది
* Windowsలో బహుళ నెట్‌వర్క్‌ల సాధారణ DNS రిజల్యూషన్ ప్రవర్తన వల్ల వచ్చే DNS లీక్ సరిచేయబడింది
* sniff_timeout లిజెన్ ఎంపిక జోడించబడింది
* TUNకు అనుకూల రూట్ మద్దతు జోడించబడింది
* WireGuard రిజర్వ్ చేసిన బైట్‌లను అనుకూలీకరించే ఎంపిక జోడించబడింది
* bind_addressను IPv4, IPv6గా విభజించడం జరిగింది
* ShadowTLS v1, v2కు మద్దతు జోడించబడింది

#### 1.1-rc1

* h2 సర్వర్ కోసం TLS కాన్ఫిగరేషన్ సరిచేయబడింది
* Shadowsocks బహుళ వినియోగదారుల ఇన్‌బౌండ్‌లో చెల్లని పద్ధతిని ఇస్తే క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* UDP లిజెనింగ్ సరిచేయబడింది
* macOSలో చెల్లని ప్యాకెట్ తనిఖీ సరిచేయబడింది

#### 1.1-beta18

* ShadowTLS సర్వర్‌కు యాక్టివ్ ప్రోబింగ్ నుండి రక్షణ బలోపేతం చేయబడింది **1**

**1**:

`fallback_after` ఎంపిక తొలగించబడింది.

#### 1.1-beta17

* ShadowTLS సర్వర్ సరిచేయబడింది **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) ఎంపిక జోడించబడింది.

#### 1.0.7

* కొత్త x/h2 గడువుకు మద్దతు జోడించబడింది
* కాపీ పైప్ సరిచేయబడింది
* xplus ప్యాకెట్ డీక్రిప్షన్ సరిచేయబడింది
* macOS Venturaలో ప్రాసెస్ పేరు మ్యాచింగ్ సరిచేయబడింది
* smux కీప్‌అలైవ్ సరిచేయబడింది
* VMess అభ్యర్థన బఫర్ సరిచేయబడింది
* h2c ట్రాన్స్‌పోర్ట్ సరిచేయబడింది
* Tor GeoIP సరిచేయబడింది
* mux క్లయింట్ కోసం UDP కనెక్షన్ సరిచేయబడింది
* డిఫాల్ట్ DNS ట్రాన్స్‌పోర్ట్ వ్యూహం సరిచేయబడింది

#### 1.1-beta16

* ShadowTLS సర్వర్ మెరుగుపరచబడింది
* డిఫాల్ట్ DNS ట్రాన్స్‌పోర్ట్ వ్యూహం సరిచేయబడింది
* uTLS v1.2.0కు అప్‌డేట్ చేయబడింది

#### 1.1-beta15

* కొత్త x/h2 గడువుకు మద్దతు జోడించబడింది
* mux క్లయింట్ కోసం UDP కనెక్షన్ సరిచేయబడింది
* DNS బఫర్ సరిచేయబడింది
* QUIC DNS పునఃప్రయత్నం సరిచేయబడింది
* TLS కాన్ఫిగరేషన్ సృష్టించే విధానం సరిచేయబడింది
* WebSocket ALPN సరిచేయబడింది
* Tor GeoIP సరిచేయబడింది

#### 1.1-beta14

* Hysteria ఇన్‌బౌండ్‌కు బహుళ వినియోగదారుల మద్దతు జోడించబడింది **1**
* ప్రామాణిక gRPCకి అనుకూల TLS క్లయింట్ మద్దతు జోడించబడింది
* smux కీప్‌అలైవ్ సరిచేయబడింది
* VMess అభ్యర్థన బఫర్ సరిచేయబడింది
* డిఫాల్ట్ స్థానిక DNS సర్వర్ ప్రవర్తన సరిచేయబడింది
* h2c ట్రాన్స్‌పోర్ట్ సరిచేయబడింది

*1*:

`auth`, `auth_str` ఫీల్డ్‌ల స్థానంలో `users` ఫీల్డ్ వచ్చింది.

#### 1.1-beta13

* WireGuard అవుట్‌బౌండ్‌కు వర్కర్ల సంఖ్యను అనుకూలీకరించే ఎంపిక జోడించబడింది
* bind_addressను IPv4, IPv6గా విభజించడం జరిగింది
* WFP నియంత్రణ strict routeకు తరలించబడింది
* WireGuard అవుట్‌బౌండ్ మూసివేసినప్పుడు పానిక్ వచ్చే సమస్య పరిష్కరించబడింది
* macOS Venturaలో ప్రాసెస్ పేరు మ్యాచింగ్ సరిచేయబడింది
* QUIC కనెక్షన్ మైగ్రేషన్‌ను @HyNetwork సరిచేశారు
* QUIC క్లయింట్ SNI నిర్వహణను @HyNetwork సరిచేశారు

#### 1.1-beta12

* uTLS కాన్ఫిగరేషన్ సరిచేయబడింది
* quic-go v0.30.0కు అప్‌డేట్ చేయబడింది
* cloudflare-tls go1.18.7కు అప్‌డేట్ చేయబడింది

#### 1.1-beta11

* WireGuard రిజర్వ్ చేసిన బైట్‌లను అనుకూలీకరించే ఎంపిక జోడించబడింది
* ShadowTLS v2 సరిచేయబడింది
* h3 DNS ట్రాన్స్‌పోర్ట్ సరిచేయబడింది
* కాపీ పైప్ సరిచేయబడింది
* xplus ప్యాకెట్ డీక్రిప్షన్ సరిచేయబడింది
* V2Ray API సరిచేయబడింది
* నెట్‌వర్క్ లేదనే ఎర్రర్ సందేశం దాచబడుతుంది
* స్థానిక DNS ట్రాన్స్‌పోర్ట్ మెరుగుపరచబడింది

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) లిజెన్ ఎంపిక జోడించబడింది
* TUNకు [అనుకూల రూట్](/configuration/inbound/tun#inet4_route_address) మద్దతు జోడించబడింది **1**
* ఇంటర్‌ఫేస్ మానిటర్ సరిచేయబడింది
* WebSocket హెడ్‌రూమ్ సరిచేయబడింది
* uTLS హ్యాండ్‌షేక్ సరిచేయబడింది
* SSH అవుట్‌బౌండ్ సరిచేయబడింది
* భాగాలుగా విడిపోయిన QUIC ClientHello స్నిఫింగ్ సరిచేయబడింది
* Hysteria కోసం DF సరిచేయబడింది
* Naive ఓవర్‌ఫ్లో సరిచేయబడింది
* UDP కనెక్షన్‌కు ముందు గమ్యస్థానం తనిఖీ చేయబడుతుంది
* uTLS v1.1.5కు అప్‌డేట్ చేయబడింది
* tfo-go v2.0.2కు అప్‌డేట్ చేయబడింది
* fsnotify v1.6.0కు అప్‌డేట్ చేయబడింది
* grpc v1.50.1కు అప్‌డేట్ చేయబడింది

*1*:

Windowsలో `strict_route` తొలగించబడింది.

#### 1.0.6

* SSH అవుట్‌బౌండ్ సరిచేయబడింది
* భాగాలుగా విడిపోయిన QUIC ClientHello స్నిఫింగ్ సరిచేయబడింది
* Naive ఓవర్‌ఫ్లో సరిచేయబడింది
* UDP కనెక్షన్‌కు ముందు గమ్యస్థానం తనిఖీ చేయబడుతుంది

#### 1.1-beta9

* Windows రూట్ సరిచేయబడింది **1**
* [V2Ray గణాంకాల API](/configuration/experimental/v2ray-api/) జోడించబడింది
* ShadowTLS v2కు మద్దతు జోడించబడింది **2**
* దోష పరిష్కారాలు, మెరుగుదలలు

**1**:

* Windowsలో [బహుళ నెట్‌వర్క్‌ల సాధారణ DNS రిజల్యూషన్ ప్రవర్తన](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) వల్ల వచ్చే DNS లీక్ సరిచేయబడింది
* ప్రారంభించినప్పుడు లేదా మూసివేసినప్పుడు Windows DNS కాష్ క్లియర్ చేయబడుతుంది

**2**:

[ShadowTLS ఇన్‌బౌండ్](/configuration/inbound/shadowtls#version), [ShadowTLS అవుట్‌బౌండ్](/configuration/outbound/shadowtls#version) చూడండి

#### 1.1-beta8

* మూసివేసినప్పుడు ఏర్పడే లీక్‌లు సరిచేయబడ్డాయి
* WebSocket రైటర్ మెరుగుపరచబడింది
* TProxy రైట్‌బ్యాక్ మెరుగుపరచబడింది
* 4in6 ప్రాసెసింగ్ మెరుగుపరచబడింది
* Shadowsocks ప్లగిన్‌లు సరిచేయబడ్డాయి
* ట్రాన్స్‌పోర్ట్ కనెక్షన్‌లో మూల చిరునామా కనిపించని సమస్య పరిష్కరించబడింది
* FQDNతో SOCKS5 అవుట్‌బౌండ్ కనెక్షన్ సరిచేయబడింది
* grpc-go నుండి మూల చిరునామాను చదివే విధానం సరిచేయబడింది

#### 1.0.5

* ట్రాన్స్‌పోర్ట్ కనెక్షన్‌లో మూల చిరునామా కనిపించని సమస్య పరిష్కరించబడింది
* FQDNతో SOCKS5 అవుట్‌బౌండ్ కనెక్షన్ సరిచేయబడింది
* grpc-go నుండి మూల చిరునామాను చదివే విధానం సరిచేయబడింది

#### 1.1-beta7

* VMess ఇన్‌బౌండ్‌కు V2Ray mux, XUDP మద్దతు జోడించబడింది
* VMess అవుట్‌బౌండ్‌కు XUDP మద్దతు జోడించబడింది
* direct అవుట్‌బౌండ్‌లో డిఫాల్ట్‌గా DF నిలిపివేయబడింది
* 1.1-beta6లోని దోషాలు సరిచేయబడ్డాయి

#### 1.1-beta6

* [URLTest అవుట్‌బౌండ్](/configuration/outbound/urltest/) జోడించబడింది
* 1.1-beta5లోని దోషాలు సరిచేయబడ్డాయి

#### 1.1-beta5

* version ఆదేశం ఇప్పుడు ట్యాగ్‌లను చూపుతుంది
* Clash hello బాహ్య UIకి మళ్లించబడుతుంది
* ShadowsocksR అమలు Clashకు తరలించబడింది
* gVisor ఐచ్ఛికం చేయబడింది **1**
* miekg/dnsను ఉపయోగించేలా పునర్వ్యవస్థీకరించబడింది
* బైండ్ నియంత్రణ పునర్వ్యవస్థీకరించబడింది
* go1.18లో బిల్డ్ సమస్య పరిష్కరించబడింది
* Clash store-selected సరిచేయబడింది
* gRPC కనెక్షన్ మూసివేసే విధానం సరిచేయబడింది
* పోర్ట్ నియమం మ్యాచింగ్ లాజిక్ సరిచేయబడింది
* Clash API ప్రాక్సీ రకం సరిచేయబడింది

*1*:

`no_gvisor` బిల్డ్ ట్యాగ్ స్థానంలో `with_gvisor` వచ్చింది.

డిఫాల్ట్ TUN స్టాక్ systemకు మార్చబడింది.

#### 1.0.4

* gRPC కనెక్షన్ మూసివేసే విధానం సరిచేయబడింది
* పోర్ట్ నియమం మ్యాచింగ్ లాజిక్ సరిచేయబడింది
* Clash API ప్రాక్సీ రకం సరిచేయబడింది

#### 1.1-beta4

* అంతర్గత simple-obfs, v2ray-plugin [Shadowsocks ప్లగిన్‌లు](/configuration/outbound/shadowsocks#plugin) జోడించబడ్డాయి
* [ShadowsocksR అవుట్‌బౌండ్](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) జోడించబడింది
* [VLESS అవుట్‌బౌండ్, XUDP](/configuration/outbound/vless/) జోడించబడ్డాయి
* Hysteria TCP హ్యాండ్‌షేక్ ప్రతిస్పందన కోసం నిరీక్షణ తొలగించబడింది
* SOCKS4 క్లయింట్ సరిచేయబడింది
* Hysteria ఇన్‌బౌండ్ సరిచేయబడింది
* ఏకకాలంలో రాసేటప్పుడు వచ్చే సమస్య పరిష్కరించబడింది

#### 1.0.3

* SOCKS4 క్లయింట్ సరిచేయబడింది
* Hysteria ఇన్‌బౌండ్ సరిచేయబడింది
* ఏకకాలంలో రాసేటప్పుడు వచ్చే సమస్య పరిష్కరించబడింది

#### 1.1-beta3

* HTTP/2 క్లయింట్‌లో అనుకూల TLS క్లయింట్‌ను ఉపయోగించే విధానం సరిచేయబడింది
* 1.1-beta2లోని దోషాలు సరిచేయబడ్డాయి

#### 1.1-beta2

* Clash మోడ్‌కు, స్థితిని నిల్వ చేయడానికి మద్దతు జోడించబడింది **1**
* అవుట్‌బౌండ్ TLS ఎంపికలకు TLS ECH, uTLS మద్దతు జోడించబడింది **2**
* SOCKS4 అభ్యర్థన సరిచేయబడింది
* ఖాళీ DNS ఫలితాన్ని ప్రాసెస్ చేసే విధానం సరిచేయబడింది

*1*:

ఇప్పుడు Clash API ద్వారా మోడ్‌లు మార్చడానికి, `store-selected`కు మద్దతు ఉంది. [ప్రయోగాత్మకం](/configuration/experimental/) చూడండి.

*2*:

ECH (Encrypted Client Hello) అనేది క్లయింట్ తన ClientHello సందేశం మొదటి భాగాన్ని ఎన్‌క్రిప్ట్ చేయడానికి ఉపయోగపడే TLS ఎక్స్‌టెన్షన్. [TLS#ECH](/configuration/shared/tls/#ech-ఫీల్డ్లు-ech-fields) చూడండి.

uTLS అనేది ClientHello ఫింగర్‌ప్రింటింగ్‌ను నిరోధించే “crypto/tls” ఫోర్క్. [TLS#uTLS](/configuration/shared/tls#utls) చూడండి.

#### 1.0.2

* SOCKS4 అభ్యర్థన సరిచేయబడింది
* ఖాళీ DNS ఫలితాన్ని ప్రాసెస్ చేసే విధానం సరిచేయబడింది

#### 1.1-beta1

* Android VPNServiceతో ఉపయోగించడానికి మద్దతు జోడించబడింది **1**
* WireGuard అవుట్‌బౌండ్‌కు TUN మద్దతు జోడించబడింది **2**
* సిస్టమ్ TUN స్టాక్ జోడించబడింది **3**
* కాన్ఫిగరేషన్‌కు వ్యాఖ్యల ఫిల్టర్ జోడించబడింది **4**
* ప్రాక్సీ ప్రోటోకాల్ హెడర్‌ను ఐచ్ఛికంగా అనుమతించే ఎంపిక జోడించబడింది
* smuxకు హాఫ్ క్లోజ్ జోడించబడింది
* UDP DF డిఫాల్ట్‌గా సెట్ చేయబడింది **5**
* డిఫాల్ట్ TUN MTU 9000కు సెట్ చేయబడింది
* gVisor 20220905.0కు అప్‌డేట్ చేయబడింది

*1*:

మునుపటి వెర్షన్‌లలో TUN ప్రారంభించి ఉంటే Android VPN పనిచేసేది కాదు.

ఇప్పుడు VPNపై TUN, TUNపై VPN వాడటానికి మద్దతు ఉంది. [TUN ఇన్‌బౌండ్](/configuration/inbound/tun#auto_route) చూడండి.

*2*:

మునుపటి విడుదలల్లో WireGuard అవుట్‌బౌండ్ తక్కువ పనితీరు గల gVisor వర్చువల్ ఇంటర్‌ఫేస్‌పై ఆధారపడేది.

ఆటోమేటిక్ సిస్టమ్ ఇంటర్‌ఫేస్ మద్దతుతో ఇది wireguard-goతో సమానమైన పనితీరును అందిస్తుంది.

*3*:

ఇది gVisorపై ఆధారపడదు. కొన్ని సందర్భాల్లో మెరుగైన పనితీరును అందిస్తుంది.

దీని అనుకూలత తక్కువ. కొన్ని వాతావరణాల్లో అందుబాటులో ఉండకపోవచ్చు.

*4*:

ఇప్పుడు వ్యాఖ్యలతో కూడిన JSON కాన్ఫిగరేషన్ ఫైల్‌లకు మద్దతు ఉంది.

*5*:

UDP ఫ్రాగ్మెంటేషన్ ఇప్పుడు డిఫాల్ట్‌గా నిరోధించబడుతుంది.

shadowsocks-libev, shadowsocks-rust, quic-go సహా అన్నీ డిఫాల్ట్‌గా సెగ్మెంటేషన్‌ను నిలిపివేస్తాయి.

[డయల్ ఫీల్డ్‌లు](/configuration/shared/dial#udp_fragment), [లిజెన్ ఫీల్డ్‌లు](/configuration/shared/listen#udp_fragment) చూడండి.

#### 1.0.1

* ip_cidrలో 4in6 చిరునామా మ్యాచింగ్ సరిచేయబడింది
* Clash API లాగ్ స్థాయి ఫార్మాట్ లోపం సరిచేయబడింది
* Clash APIలో తెలియని ప్రాక్సీ రకం సమస్య పరిష్కరించబడింది

#### 1.0

* WireGuard తిరిగి కనెక్ట్ అయ్యే విధానం సరిచేయబడింది
* Naive ఇన్‌బౌండ్ సరిచేయబడింది
* JSON ఫార్మాట్ ఎర్రర్ సందేశం సరిచేయబడింది
* VMess ముగింపు సిగ్నల్ నిర్వహణ సరిచేయబడింది
* Hysteria స్ట్రీమ్ లోపం సరిచేయబడింది
* proxyproto విఫలమైనప్పుడు లిజెనర్ మూసివేసే విధానం సరిచేయబడింది

#### 1.0-rc1

* లాగ్ టైమ్‌స్టాంప్ రాసే విధానం సరిచేయబడింది
* సున్నా రాసే విధానం సరిచేయబడింది
* direct అవుట్‌బౌండ్‌లో సమాంతర డయలింగ్ సరిచేయబడింది
* Trojan UDP డేటా రాసే విధానం సరిచేయబడింది
* DNS రూటింగ్ సరిచేయబడింది
* Geositeలో అట్రిబ్యూట్‌లకు మద్దతు జోడించబడింది
* [డయల్ ఫీల్డ్‌లు](/configuration/shared/dial/) డాక్యుమెంటేషన్ అప్‌డేట్ చేయబడింది

#### 1.0-beta3

* [గొలుసుగా అనుసంధానించిన ఇన్‌బౌండ్](/configuration/shared/listen#detour)కు మద్దతు జోడించబడింది
* process_path నియమ అంశం జోడించబడింది
* macOS రీడైరెక్ట్‌కు మద్దతు జోడించబడింది
* ShadowTLS [ఇన్‌బౌండ్](/configuration/inbound/shadowtls/), [అవుట్‌బౌండ్](/configuration/outbound/shadowtls/), [ఉదాహరణలు](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) జోడించబడ్డాయి
* యజమాని కాని వినియోగదారుల కోసం Android ప్యాకేజీని శోధించే విధానం సరిచేయబడింది
* socksaddr రకం షరతు సరిచేయబడింది
* smux సెషన్ స్థితి సరిచేయబడింది
* ఇన్‌బౌండ్, అవుట్‌బౌండ్ డాక్యుమెంటేషన్ పునర్వ్యవస్థీకరించబడింది
* చిన్న దోష పరిష్కారాలు

#### 1.0-beta2

* [TUN ఇన్‌బౌండ్](/configuration/inbound/tun#strict_route)కు strict_route ఎంపిక జోడించబడింది
* [VMess అవుట్‌బౌండ్](/configuration/outbound/vmess/#packet_encoding)కు packetaddr మద్దతు జోడించబడింది
* మెరుగైన పనితీరు గల ప్రత్యామ్నాయ gRPC అమలు జోడించబడింది
* [Docker ఇమేజ్](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) జోడించబడింది
* స్నిఫింగ్ ద్వారా గమ్యస్థానాన్ని ఓవర్‌రైడ్ చేసే విధానం సరిచేయబడింది

#### 1.0-beta1

* తొలి విడుదల

##### 2022/08/26

* Linuxలో IPv6 రూట్ సరిచేయబడింది
* DNS సందేశాన్ని చదివే విధానం సరిచేయబడింది

##### 2022/08/25

* TLS ప్రారంభించి ఉంటే VMess ఇప్పుడు autoకు బదులు zero ఉపయోగిస్తుంది
* ALPN కోసం Trojan ఫాల్‌బ్యాక్ జోడించబడింది
* ip_cidr నియమం మెరుగుపరచబడింది
* bind_address ఫార్మాటింగ్ సరిచేయబడింది
* కంప్రెస్ చేసిన ప్రతిస్పందనతో HTTP ప్రాక్సీలో వచ్చే సమస్య పరిష్కరించబడింది
* కనెక్షన్‌ల రూటింగ్ సరిచేయబడింది

##### 2022/08/24

* Naive ప్యాడింగ్ సరిచేయబడింది
* Unix శోధన పాత్ సరిచేయబడింది
* డ్యూప్లెక్స్ కాని కనెక్షన్‌లను మూసివేసే విధానం సరిచేయబడింది
* ACME EABకు మద్దతు జోడించబడింది
* Windowsలో ముందుగానే మూసివేసే సమస్య, catch any సరిచేయబడ్డాయి
* zh-CN డాక్యుమెంటేషన్ తొలి అనువాదం

##### 2022/08/23

* VMess, Trojanకు [V2Ray ట్రాన్స్‌పోర్ట్](/configuration/shared/v2ray-transport/) మద్దతు జోడించబడింది
* Naive ఇన్‌బౌండ్‌లో సాధారణ HTTP అభ్యర్థనలకు అనుమతి (ఇప్పుడు nginxతో వాడవచ్చు)
* ప్రాక్సీ ప్రోటోకాల్‌కు మద్దతు జోడించబడింది
* ప్రారంభించిన తర్వాత మెమరీ విడుదల చేయబడుతుంది
* HTTP అభ్యర్థనల్లో X-Forward-For పార్స్ చేయబడుతుంది
* SIGHUP సిగ్నల్ నిర్వహణ జోడించబడింది

##### 2022/08/22

* ప్రతి [DNS సర్వర్](/configuration/dns/server/)కు వ్యూహం సెట్టింగ్ జోడించబడింది
* అవుట్‌బౌండ్ ఎంపికలకు బైండ్ చిరునామా జోడించబడింది

##### 2022/08/21

* [Tor అవుట్‌బౌండ్](/configuration/outbound/tor/) జోడించబడింది
* [SSH అవుట్‌బౌండ్](/configuration/outbound/ssh/) జోడించబడింది

##### 2022/08/20

* ip-in-fqdn socksaddrను అన్‌రాప్ చేసే ప్రయత్నం
* Android 12లో ప్యాకేజీలు చదివే విధానం సరిచేయబడింది
* కొన్ని Android పరికరాల్లో రూటింగ్ సరిచేయబడింది
* Linux ప్రాసెస్ సెర్చర్ మెరుగుపరచబడింది
* SOCKS5 వినియోగదారు పేరు, పాస్‌వర్డ్ ప్రామాణీకరణ అభ్యర్థన రాసే విధానం సరిచేయబడింది
* ప్రైవేట్ గమ్యస్థానం ఉన్న కనెక్షన్ ఇకపై ఇంటర్‌ఫేస్‌కు బైండ్ చేయబడదు
* [Trojan కనెక్షన్ ఫాల్‌బ్యాక్](/configuration/inbound/trojan#fallback) జోడించబడింది

##### 2022/08/19

* Hysteria [ఇన్‌బౌండ్](/configuration/inbound/hysteria/), [అవుట్‌బౌండ్](/configuration/outbound/hysteria/) జోడించబడ్డాయి
* [ACME TLS సర్టిఫికెట్ జారీదారు](/configuration/shared/tls/) జోడించబడింది
* stdin నుండి కాన్ఫిగరేషన్ చదవవచ్చు (-c stdin)
* gVisor 20220815.0కు అప్‌డేట్ చేయబడింది

##### 2022/08/18

* lwIP స్టాక్‌తో ప్రాసెస్‌ను కనుగొనే విధానం సరిచేయబడింది
* Shadowsocks సర్వర్ క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* Darwin TUN క్రాష్ అయ్యే సమస్య పరిష్కరించబడింది
* ఫైల్‌కు లాగ్ రాసే విధానం సరిచేయబడింది

##### 2022/08/17

* అసింక్రోనస్ DNS ట్రాన్స్‌పోర్ట్‌లు మెరుగుపరచబడ్డాయి

##### 2022/08/16

* ip_version (రూట్/DNS) నియమ అంశం జోడించబడింది
* [WireGuard](/configuration/outbound/wireguard/) అవుట్‌బౌండ్ జోడించబడింది

##### 2022/08/15

* [TUN](/configuration/inbound/tun/) రూటింగ్‌లో uid, Android వినియోగదారు, ప్యాకేజీ నియమాలకు మద్దతు జోడించబడింది.

##### 2022/08/13

* DNSలో ఏకకాలంలో రాసేటప్పుడు వచ్చే సమస్య పరిష్కరించబడింది

##### 2022/08/12

* పనితీరు మెరుగుదలలు
* [SOCKS](/configuration/outbound/socks/) అవుట్‌బౌండ్‌కు UoT ఎంపిక జోడించబడింది

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) అవుట్‌బౌండ్‌కు UoT ఎంపిక, అన్ని ఇన్‌బౌండ్‌లకు UoT మద్దతు జోడించబడ్డాయి

##### 2022/08/10

* అన్ని ఫీచర్లతో కూడిన [Naive](/configuration/inbound/naive/) ఇన్‌బౌండ్ జోడించబడింది
* డిఫాల్ట్ DNS సర్వర్ ఎంపికను iKirby సరిచేశారు [#9]

##### 2022/08/09

దీనికి ముందు మార్పుల జాబితా లేదు.

[#9]: https://github.com/SagerNet/sing-box/pull/9
