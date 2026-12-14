---
title: बदलांची यादी
---

#### 1.15.0-beta.1

* IKEv2 क्लायंट आणि सर्व्हर समर्थन जोडा **1**
* MASQUE क्लायंट आंतरकार्यक्षमता सुधारा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन [IKEv2 क्लायंट](/configuration/endpoint/ikev2-client/) आणि
[IKEv2 सर्व्हर](/configuration/endpoint/ikev2-server/) एंडपॉइंट IKEv2/IPsec VPN समर्थन प्रदान करतात.
नवीन [IKEv2 DNS सर्व्हर](/configuration/dns/server/ikev2/) VPN सर्व्हरद्वारे प्रदान केलेल्या DNS सेटिंग्ज वापरतो.

**2**:

[MASQUE क्लायंट](/configuration/endpoint/masque-client/) आता अधिक सर्व्हरसह सुसंगततेसाठी स्टॅटिक टनेल पत्ते
आणि नवीन प्रोटोकॉल पर्यायांना समर्थन देतो.

#### 1.15.0-alpha.18

* Tailscale एंडपॉइंटसाठी पुनरप्रमाणीकरण समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

तुम्ही आता लॉग आउट न करता ग्राफिकल क्लायंट, Dashboard किंवा `sing-box api tailscale reauthenticate` द्वारे
[Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंटचे पुनरप्रमाणीकरण करू शकता.

#### 1.14.9

* iOS/tvOS: App Store बिल्डमध्ये `tun.loopback_address` नाकारा
* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.17

* tailscale v1.106.3 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.14.8

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.16

* दुरुस्त्या आणि सुधारणा

#### 1.14.7

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.15

* दुरुस्त्या आणि सुधारणा

#### 1.14.6

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.14

* go1.25 साठी समर्थन बंद करा **1**
* Linux डेस्कटॉप क्लायंट पॅकेजचा CLI पॅकेजशी होणारा संघर्ष दुरुस्त करा **2**
* quic-go v0.66.0 वर अद्यतनित करा
* tailscale v1.106.1 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

**1**:

देखभालीच्या अडचणींमुळे, sing-box 1.15.0 संकलित करण्यासाठी किमान Go 1.26.11 आवश्यक आहे.

**2**:

Linux [डेस्कटॉप क्लायंट](/clients/desktop/) (`SFL`) पॅकेजचे नाव `sing-box` वरून `sfl` असे बदलले गेले आहे आणि ते आता
`/usr/bin/sing-box` इंस्टॉल करत नाही. विद्यमान SFL वापरकर्त्यांनी नवीन पॅकेज इंस्टॉल करण्यापूर्वी जुने `sing-box` पॅकेज
एकदा काढून टाकणे आवश्यक आहे (`/var/lib/sing-box-daemon` मधील डीमन डेटा जतन राहतो).

#### 1.14.5

* NaiveProxy 154.0.8037.49-2 वर अद्यतनित करा
* Linux डेस्कटॉप क्लायंट पॅकेजचा CLI पॅकेजशी होणारा संघर्ष दुरुस्त करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

Linux [डेस्कटॉप क्लायंट](/clients/desktop/) (`SFL`) पॅकेजचे नाव `sing-box` वरून `sfl` असे बदलले गेले आहे आणि ते आता
`/usr/bin/sing-box` इंस्टॉल करत नाही. विद्यमान SFL वापरकर्त्यांनी नवीन पॅकेज इंस्टॉल करण्यापूर्वी जुने `sing-box` पॅकेज
एकदा काढून टाकणे आवश्यक आहे (`/var/lib/sing-box-daemon` मधील डीमन डेटा जतन राहतो).

#### 1.15.0-alpha.13

* दुरुस्त्या आणि सुधारणा

#### 1.14.4

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.12

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.11

* दुरुस्त्या आणि सुधारणा

#### 1.14.3

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.10

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.9

* NaiveProxy 154.0.8037.49-2 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.8

* `dns_server_address` आणि `dns_search_domain` नियम आयटम जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

DNS सर्व्हर सिस्टम, DHCP किंवा VPN कडून मिळवणारे सर्व्हर पत्ते आणि शोध डोमेन जुळवा.

[रूट नियम](/configuration/route/rule/#dns_server_address) आणि
[DNS नियम](/configuration/dns/rule/#dns_server_address) पहा.

#### 1.14.2

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.7

* MASQUE क्लायंट आणि सर्व्हर समर्थन जोडा **1**
* HTTP प्रॉक्सीसाठी HTTP/2, HTTP/3 आणि UDP समर्थन जोडा **2**
* TLS साठी पूर्ण प्रमाणपत्र पिनिंग जोडा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन [MASQUE क्लायंट](/configuration/endpoint/masque-client/) आणि
[MASQUE सर्व्हर](/configuration/endpoint/masque-server/) एंडपॉइंट HTTP वरून IP प्रॉक्सींग
(CONNECT-IP) प्रदान करतात, ज्यामध्ये HTTP/1.1, HTTP/2 आणि HTTP/3, पत्ता वाटप आणि रूट जाहिरात यांचे समर्थन आहे.
ते अंतर्गत नेटवर्क स्टॅक किंवा सिस्टम TUN इंटरफेस वापरू शकतात.

**2**:

HTTP प्रॉक्सी अंमलबजावणी पुन्हा लिहिली गेली आहे, ज्यामध्ये HTTP इनबाउंड आणि आउटबाउंडमध्ये HTTP/2, HTTP/3 आणि
CONNECT-UDP द्वारे UDP प्रॉक्सींग जोडले गेले आहे.

HTTP आउटबाउंड आता HTTP/1.1 वर स्वयंचलित फॉलबॅकसह डिफॉल्टनुसार HTTP/2 वापरतात. `path` किंवा `Host` हेडर
वापरणारी कॉन्फिगरेशन HTTP/1.1 वापरत राहतात. `version` पर्यायाद्वारे HTTP/3 सक्षम करता येते.

"MASQUE VPN" ही संज्ञा सामान्यतः CONNECT-IP चा संदर्भ देते, CONNECT आणि CONNECT-UDP च्या संयोजनाचा नाही,
जे HTTP प्रॉक्सींगची सुधारणा आहे. CONNECT-UDP आणि CONNECT-IP यांना IETF मध्ये एकत्रितपणे
[MASQUE](https://datatracker.ietf.org/wg/masque/about/) म्हणून ओळखले जाते; TCP प्रॉक्सींगसाठी पारंपारिक
CONNECT पद्धत स्वतः MASQUE प्रोटोकॉल नाही.

[HTTP इनबाउंड](/configuration/inbound/http/) आणि [HTTP आउटबाउंड](/configuration/outbound/http/) पहा.

**3**:

नवीन `certificate_sha256` आणि `client_certificate_sha256` TLS पर्याय संपूर्ण प्रमाणपत्राचा SHA-256 हॅश पिन करतात,
जे विद्यमान सार्वजनिक की पिनिंग पर्यायांना पूरक आहेत.

[TLS](/configuration/shared/tls/) पहा.

#### 1.15.0-alpha.6

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.5

* Tailcat समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Tailcat](https://github.com/tailscale/tailcat) हा Tailscale चा नियंत्रण प्लेनशिवाय डेटा प्लेन आहे:
DERP द्वारे बूटस्ट्रॅप केलेले आणि NAT ट्रॅव्हर्सलसह पॉइंट-टू-पॉइंट WireGuard टनेल.

[Tailcat इनबाउंड](/configuration/inbound/tailcat/) आणि [Tailcat आउटबाउंड](/configuration/outbound/tailcat/) पहा.

DERP सेवा नवीन `verify_client_inbound` आणि `verify_client_key` पर्यायांसह Tailcat क्लायंटची पडताळणी करू शकते,
[DERP सेवा](/configuration/service/derp/#verify_client_inbound) पहा.

#### 1.15.0-alpha.4

* दुरुस्त्या आणि सुधारणा

#### 1.14.1

* दुरुस्त्या आणि सुधारणा

#### 1.15.0-alpha.3

* नवीन TCP/IP स्टॅकसह TUN कामगिरीत मोठी सुधारणा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

1.15.0 पासून, sing-tun स्वतःचा TCP/IP स्टॅक वापरतो, ज्यामध्ये मागील सर्व अंमलबजावणींच्या तुलनेत
कमाल कामगिरी, ऊर्जा कार्यक्षमता आणि मेमरी वापरात मोठी सुधारणा आहे.
तो वापरण्यासाठी `stack` पर्याय काढून टाका.

`stack` पर्याय कालबाह्य आहे आणि sing-box 1.17.0 मध्ये काढून टाकला जाईल.
[स्थलांतर](/migration/#tun-स्टॅक-स्थलांतरित-करा-migrate-tun-stack) पहा.

#### 1.15.0-alpha.1

* Android साठी पूर्णपणे कार्यक्षम `auto_redirect` अंमलात आणा **1**
* `on_demand` एंडपॉइंट पर्याय जोडा **2**
* कॅश फाइल लेखन बफरिंग जोडा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

ग्राफिकल क्लायंटच्या रूट सेवेद्वारे किंवा रूट शेलद्वारे Android वर `auto_redirect` ला आता पूर्ण समर्थन आहे.

[TUN](/configuration/inbound/tun/#auto_redirect) पहा.

**2**:

आवश्यक असताना एंडपॉइंट डिस्कनेक्ट करण्याची परवानगी द्या.

[WireGuard](/configuration/endpoint/wireguard/#on_demand),
[Tailscale](/configuration/endpoint/tailscale/#on_demand),
[OpenVPN क्लायंट](/configuration/endpoint/openvpn-client/#on_demand) आणि
[OpenConnect](/configuration/endpoint/openconnect/#on_demand) पहा.

**3**:

[कॅश फाइल](/configuration/experimental/cache-file/#buffer_size) पहा.

#### 1.14.0

1.13 नंतरचे महत्त्वाचे बदल:

* iOS आणि tvOS क्लायंट [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) वर परत आले आहेत **1**
* OpenVPN क्लायंट आणि सर्व्हर समर्थन जोडा **2**
* OpenConnect क्लायंट समर्थन जोडा **3**
* Snell प्रोटोकॉल समर्थन जोडा **4**
* L3 फॉरवर्डिंग समर्थन आणि bridge आउटबाउंड जोडा **5**
* नेटवर्क नेमस्पेस समर्थन जोडा **6**
* sing-box API सेवा, Dashboard आणि रिमोट कंट्रोल सादर करत आहोत **7**
* `api` कमांड जोडा **8**
* USB/IP सेवा जोडा **9**
* Hysteria Realm सेवा आणि Hysteria2 NAT ट्रॅव्हर्सल समर्थन जोडा **10**
* Hysteria2 साठी Chrome QUIC फिंगरप्रिंट पॅरोटिंग, BBR प्रोफाइल, हॉप इंटरव्हल रँडमायझेशन आणि gecko ऑब्फस्केशन जोडा **11**
* `evaluate` DNS नियम ॲक्शन, प्रतिसाद जुळणी फील्ड आणि समांतर DNS प्रतिसाद मूल्यांकन जोडा **12**
* `ip_version` आणि `query_type` आता अंतर्गत DNS लूकअपवर देखील लागू होतात **13**
* अपरिभाषित नियम संच जुळणी अर्थशास्त्र दुरुस्त करा **14**
* ऑप्टिमिस्टिक DNS कॅश जोडा **15**
* DNS क्वेरी टाइमआउट पर्याय जोडा **16**
* mDNS DNS सर्व्हर आणि `preferred_by` DNS नियम आयटम जोडा **17**
* `source_mac_address` आणि `source_hostname` नियम आयटम जोडा **18**
* TUN DNS मोड सानुकूलित करण्याची परवानगी द्या आणि डिफॉल्टनुसार इंटरफेस DNS हायजॅक करा **19**
* नवीन UDP NAT पर्याय जोडा **20**
* प्री-मॅचसाठी `sniff` समर्थन जोडा **21**
* HTTP क्लायंट एकीकृत करा **22**
* HTTP/2 आणि QUIC पॅरामीटर्स एकीकृत करा **23**
* ACME समर्थन प्रमाणपत्र प्रदाता प्रणालीमध्ये पुनर्रचित करा **24**
* Cloudflare Origin CA आणि Tailscale प्रमाणपत्र प्रदाते जोडा **25**
* TLS स्पूफ जोडा **26**
* Windows आणि Apple TLS इंजिन आणि Apple HTTP इंजिन जोडा **27**
* Tailscale SSH सर्व्हर आणि Taildrop समर्थन जोडा **28**
* JSON Schema समर्थन जोडा **29**
* नियम संचांमध्ये एकाधिक टॅग आणि `initial_path` समर्थन जोडा **30**
* `package_name_regex` रूट, DNS आणि हेडलेस नियम आयटम जोडा
* `query_client_subnet` आणि `query_dnssec` DNS नियम आयटम आणि `remove_client_subnet` DNS नियम ॲक्शन पर्याय जोडा
* SSH आउटबाउंडसाठी सायफर, MAC आणि की एक्सचेंज अल्गोरिदम पर्याय जोडा
* cloudflared इनबाउंड जोडा
* `include_mac_address` आणि `exclude_mac_address` TUN पर्याय जोडा
* `handshake_timeout` TLS पर्याय जोडा
* Tailscale साठी `listen_port`, `accept_search_domain` पर्याय जोडा
* फॉरमॅटिंगदरम्यान टिप्पण्या जतन ठेवा
* करारानुसार [कालबाह्य वैशिष्ट्ये](/deprecated/) काढून टाका
* Windows आणि Linux साठी [sing-box for Desktop](/clients/desktop/) सादर करत आहोत **31**
* iOS जेलब्रेक रिलीझ जोडा **32**
* Apple/Android/Desktop: JSON संपादक पूर्णता, पॉवर अहवाल, अहवाल निर्यात एन्क्रिप्शन आणि अपडेटर सुधारणा जोडा
* Linux पॅकेजेस आणि Docker साठी beta, testing आणि oldstable रिलीझ ट्रॅक जोडा **33**
* go1.24 साठी समर्थन बंद करा **34**
* quic-go v0.61.0 वर अद्यतनित करा
* gVisor 20260727.0 वर अद्यतनित करा
* Tailscale v1.102.1 वर अद्यतनित करा
* uTLS v1.8.7 वर अद्यतनित करा
* NaiveProxy v150.0.7871.63-2 वर अद्यतनित करा

**1**:

Apple प्लॅटफॉर्म क्लायंट नवीन Apple डेव्हलपर खात्यावर स्थलांतरित झाले आहेत आणि iOS
तसेच tvOS क्लायंट sing-box MT म्हणून App Store वर पुन्हा उपलब्ध आहेत. मागील App Store
आवृत्तीच्या (sing-box VT) वापरकर्त्यांना नवीन ॲप्लिकेशन इंस्टॉल करावे लागेल.

एंटायटलमेंट निर्बंधांमुळे, SFM आता macOS App Store वर उपलब्ध नाही; त्याऐवजी
[स्टँडअलोन आवृत्ती](/clients/apple/#डाउनलोड-macos-स्टँडअलोन-आवृत्ती-download-macos-standalone-version) वापरा.
त्याचे प्रोफाइल आणि सेटिंग्ज मागील ॲप्लिकेशनमधून आपोआप येत नाहीत,
[स्थलांतर](/migration/#macos-स्टँडअलोन-क्लायंट-डेटा-स्थलांतरित-करा-migrate-the-macos-standalone-client-data) पहा.

**2**:

नवीन [OpenVPN क्लायंट](/configuration/endpoint/openvpn-client/) आणि
[OpenVPN सर्व्हर](/configuration/endpoint/openvpn-server/) एंडपॉइंट मानक OpenVPN
क्लायंट आणि सर्व्हरशी सुसंगत आहेत, ज्यामध्ये स्टॅटिक-की मोड, लेगसी सायफर आणि डायजेस्ट,
OpenVPN-सुसंगत प्रमाणपत्र तपासण्या आणि टनेल ॲड्रेसिंग, MSS गणना, रीप्ले विंडो, टायमर आणि
TLS पुनर्वाटाघाटीसाठी पर्यायांचा समावेश आहे. नवीन [OpenVPN DNS सर्व्हर](/configuration/dns/server/openvpn/)
OpenVPN सर्व्हरद्वारे पुश केलेले DNS पर्याय वापरतो. sing-box ग्राफिकल क्लायंट आणि
[Dashboard](https://github.com/SagerNet/sing-box-dashboard) द्वारे परस्परसंवादी क्लायंट प्रमाणीकरण उपलब्ध आहे.

**3**:

नवीन [OpenConnect क्लायंट](/configuration/endpoint/openconnect/) एंडपॉइंट
Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure आणि
Juniper Network Connect VPN सर्व्हरना समर्थन देतो, ज्यामध्ये AnyConnect साठी SSO (सिंगल साइन-ऑन),
विद्यमान प्रमाणीकरण सत्रे, OIDC Bearer प्रमाणीकरण, AnyConnect कॉम्प्रेशन आणि
[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) द्वारे
Fortinet होस्ट तपासणी यांचा समावेश आहे. नवीन [OpenConnect DNS सर्व्हर](/configuration/dns/server/openconnect/)
पुश केलेले स्प्लिट-DNS रिझॉल्व्हर वापरतो. sing-box ग्राफिकल क्लायंट आणि
[Dashboard](https://github.com/SagerNet/sing-box-dashboard) द्वारे परस्परसंवादी प्रमाणीकरण उपलब्ध आहे.

**4**:

Surge चे असे मत आहे की क्लोज्ड-सोर्स राहिल्याने आणि प्रसार न झाल्याने
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) गुप्त राहू शकतो,
परंतु 2026 मध्ये हे आधीच अशक्य आहे; इतर रँडम-ट्रॅफिक प्रोटोकॉलमध्ये नसलेले फायदे Snell मध्ये अजूनही आहेत,
जसे की संपूर्ण TCP अर्थशास्त्रासह मल्टीप्लेक्सिंग समर्थन आणि ट्रॅफिक-वैशिष्ट्य विविधता,
हे लक्षात घेऊन आम्ही पुन्हा शून्यापासून सुरुवात करण्याऐवजी v5 QUIC प्रॉक्सी वगळता सर्व वैशिष्ट्यांसह,
अधिकृत अंमलबजावणीशी शक्य तितक्या सुसंगत वर्तनासह आणि किमान त्याच्या बरोबरीच्या कामगिरीसह
[ते Go मध्ये अंमलात आणले](https://github.com/SagerNet/sing-snell).

[Snell इनबाउंड](/configuration/inbound/snell/) आणि
[Snell आउटबाउंड](/configuration/outbound/snell/) पहा.

**5**:

sing-box 1.13.0 मध्ये सादर केलेल्या ICMP प्रॉक्सी समर्थनाच्या आधारावर, L3 इनबाउंडमधील
(TUN, WireGuard आणि Tailscale) TCP आणि UDP ट्रॅफिक आता L3 ते L4 भाषांतराशिवाय थेट L3 वर
WireGuard आणि Tailscale एंडपॉइंटवर फॉरवर्ड करता येते.

नवीन [`bridge`](/configuration/outbound/bridge/) आउटबाउंड हा `direct` चा L3 समकक्ष आहे:
तो TUN किंवा इतर L3 एंडपॉइंटमधील L3 ट्रॅफिक (TCP, UDP आणि ICMP) थेट नेटवर्क इंटरफेसवरून बाहेर फॉरवर्ड करतो.
त्यासाठी विशेषाधिकार आवश्यक आहेत आणि त्याला Linux, macOS, Windows (WinDivert द्वारे), रूट केलेले Android
आणि जेलब्रोकन iOS वर समर्थन आहे. तो [`preferred_by`](/configuration/route/rule/#preferred_by)
रूट नियम आयटमसह देखील कार्य करतो.

[प्री-मॅच](/configuration/shared/pre-match/) पहा.

**6**:

नवीन [`network_namespaces`](/configuration/network-namespace/) पर्याय इनबाउंड आणि आउटबाउंडसाठी
Linux नेटवर्क नेमस्पेस परिभाषित करतो, ज्यांचा संदर्भ नवीन tun [`netns`](/configuration/inbound/tun/#netns) फील्ड
आणि विद्यमान [लिसन](/configuration/shared/listen/#netns) व
[डायल](/configuration/shared/dial/#netns) `netns` फील्डमधून टॅगद्वारे दिला जातो.

[`unshare`](/configuration/network-namespace/unshare/) प्रकार रूट विशेषाधिकारांशिवाय स्टार्टअपवेळी
नेमस्पेस तयार करतो: रूटलेस sing-box नेमस्पेसमध्ये tun (`auto_route` आणि `auto_redirect` सह) प्रदान करू शकतो,
ज्यामध्ये `nsenter` द्वारे प्रवेश करता येतो.

**7**:

नवीन [sing-box API सेवा](/configuration/service/api/) हा चालू असलेल्या sing-box इन्स्टन्सचे निरीक्षण
आणि नियंत्रण करण्यासाठी gRPC सर्व्हर आहे, जो ग्राफिकल क्लायंट स्थानिक पातळीवर वापरतात तोच इंटरफेस उपलब्ध करतो:
सेवा स्थिती, लॉग, आउटबाउंड गट (निवड आणि URL चाचण्या), Clash मोड, कनेक्शन ट्रॅकिंग आणि नेटवर्क गुणवत्ता चाचण्या,
STUN चाचण्या व Tailscale ऑपरेशन्स यांसारखी साधने. तो [`dashboard`](/configuration/service/api/#dashboard) पर्यायाद्वारे
[sing-box-dashboard](/configuration/service/api/#dashboard) थेट त्याच्या लिसनरवरून डाउनलोड, अद्यतनित आणि सर्व्ह देखील करू शकतो.

ग्राफिकल क्लायंट API सेवा चालवणारे रिमोट sing-box इन्स्टन्स नियंत्रित करू शकतात.
[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) हा API सेवेसाठी नवीन वेब क्लायंट आहे,
जो जवळजवळ ग्राफिकल क्लायंटसारखाच अनुभव देतो. सार्वजनिक इन्स्टन्स
<http://sing-box-dashboard.sagernet.org> (शॉर्टकट: dash.sing-box.app) येथे उपलब्ध आहे.

**8**:

नवीन `sing-box api` कमांड ही [API सेवेसाठी](/configuration/service/api/) CLI क्लायंट आहे,
जी ग्राफिकल क्लायंट आणि Dashboard मध्ये उपलब्ध असलेली तीच ऑपरेशन्स प्रदान करते.

**9**:

नवीन [USB/IP सर्व्हर](/configuration/service/usbip-server/) आणि
[USB/IP क्लायंट](/configuration/service/usbip-client/) सेवा [USB/IP](https://usbip.sourceforge.net/) प्रोटोकॉलवरून
USB उपकरणे निर्यात आणि आयात करतात, ज्या [sing-usbip](https://github.com/SagerNet/sing-usbip) वर आधारित आहेत;
ते मानक USB/IP शी सुसंगत राहून हॉटप्लग जोडते. कॉन्फिग-निवडलेली स्थानिक उपकरणे निर्यात करणे (`provider: default`)
Linux, Windows आणि macOS वर CLI द्वारे चालते आणि त्यासाठी उच्च विशेषाधिकार आवश्यक आहेत (macOS ला अतिरिक्तपणे
CGO बिल्ड आणि अक्षम केलेले System Integrity Protection आवश्यक आहे). `provider: dynamic` सह, उपकरणे रनटाइमवेळी
ग्राफिकल क्लायंट किंवा [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) द्वारे API सेवेमार्फत पुरवली जातात.

**10**:

नवीन [Hysteria Realm सेवा](/configuration/service/hysteria-realm/) ही Hysteria2 NAT ट्रॅव्हर्सलसाठी
रँडेव्हू सेवा आहे. NAT मागील Hysteria2 सर्व्हर नवीन [`realm`](/configuration/inbound/hysteria2/#realm)
इनबाउंड फील्डद्वारे realm वर नोंदणी करतात आणि क्लायंट नवीन [`realm`](/configuration/outbound/hysteria2/#realm)
आउटबाउंड फील्डद्वारे realm मार्गे त्यांच्याशी कनेक्ट होतात.
[`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) realm कनेक्शन एकाच IP आवृत्तीपुरते
मर्यादित करते आणि [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) UPnP किंवा NAT-PMP द्वारे
स्थानिक गेटवेवर UDP पोर्ट मॅपिंग कायम ठेवते.

**11**:

Hysteria2 क्लायंट कनेक्शन आता डिफॉल्टनुसार Chrome च्या QUIC हँडशेकचे अनुकरण (पॅरोटिंग) करतात,
ज्यामुळे हँडशेक फिंगरप्रिंटिंगद्वारे ट्रॅफिक ओळखणे कठीण होते. Chrome Ed25519 साठी समर्थन घोषित करत नसल्यामुळे,
Ed25519 प्रमाणपत्रे वापरणाऱ्या सर्व्हरवर हँडशेक अयशस्वी होईल;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) पहा.

तसेच [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile),
[`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) आणि `salamander` सोबत
नवीन QUIC ट्रॅफिक ऑब्फस्केशन प्रकार म्हणून `gecko` जोडते, ज्यामध्ये कॉन्फिगर करण्यायोग्य
[`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) आणि
[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) आहेत.

**12**:

प्रतिसाद जुळणी फील्ड
([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns),
आणि [`response_extra`](/configuration/dns/rule/#response_extra))
मूल्यांकन केलेल्या DNS प्रतिसादाशी जुळतात. ती नवीन [`match_response`](/configuration/dns/rule/#match_response)
फील्डद्वारे नियंत्रित केली जातात आणि आधीच्या [`evaluate`](/configuration/dns/rule_action/#evaluate)
DNS नियम ॲक्शनद्वारे भरली जातात; मूल्यांकन केलेला प्रतिसाद [`respond`](/configuration/dns/rule_action/#respond)
ॲक्शनद्वारे थेट परत देखील केला जाऊ शकतो.

`evaluate` प्रत्येक प्रतिसादाला एक `tag` नियुक्त करू शकते, ज्यामुळे एकाधिक मूल्यांकन केलेले प्रतिसाद एकत्र राहू शकतात
आणि टॅग केलेल्या `match_response` नियमांद्वारे निवडले जाऊ शकतात. नवीन [`race`](/configuration/dns/rule_action/#race) फील्ड
प्रतिसाद-अवलंबित नियमांना समांतरपणे स्पर्धा करण्याची परवानगी देते, ज्यामध्ये प्रथम जुळणारा नियम प्रभावी होतो आणि उर्वरित क्वेरी रद्द केल्या जातात;
`speculative` पर्याय रेस नियम प्रलंबित असतानाच `evaluate` आणि `route` क्वेरी सुरू करू शकतो.

यामुळे DNS नियमांमधील लेगसी ॲड्रेस फिल्टर फील्ड (`match_response` शिवाय `ip_cidr`, `ip_is_private`),
लेगसी `strategy` DNS नियम ॲक्शन पर्याय आणि लेगसी `rule_set_ip_cidr_accept_empty` DNS नियम आयटम कालबाह्य होतात;
हे तिन्ही sing-box 1.16.0 मध्ये काढून टाकले जातील.
[स्थलांतर](/migration/#ॲड्रेस-फिल्टर-फील्ड-प्रतिसाद-जुळणीमध्ये-स्थलांतरित-करा-migrate-address-filter-fields-to-response-matching) पहा.

**13**:

DNS नियमांमधील `ip_version` आणि `query_type`, तसेच संदर्भित नियम संचांमधील `query_type`, आता प्रत्येक
DNS नियम मूल्यांकनावर लागू होतात, ज्यामध्ये विशिष्ट DNS सर्व्हरला लक्ष्य न करणाऱ्या अंतर्गत डोमेन रिझोल्यूशनमधील
जुळण्यांचा समावेश आहे (उदाहरणार्थ `server` सेट नसलेली `resolve` रूट नियम ॲक्शन). एकाच DNS कॉन्फिगरेशनमध्ये
या फील्डना **12** मध्ये कालबाह्य झालेल्या कोणत्याही लेगसी DNS फील्डसह एकत्रित करण्यास आता समर्थन नाही आणि
स्टार्टअपवेळी ते नाकारले जाते.
[स्थलांतर](/migration/#dns-नियमांमध्ये-ip_version-आणि-query_type-च्या-वर्तनातील-बदल-ip_version-and-query_type-behavior-changes-in-dns-rules) पहा.

**14**:

नियम संच जुळणीचे वर्णन नेहमीच विलीन जुळणी म्हणून केले गेले आहे: नियम संचातील नियमांची फील्ड संदर्भ देणाऱ्या
नियमात विलीन झाली आहेत असे मानले जाते. तथापि, हे वर्णन तेव्हाच सहज समजणारे असते जेव्हा नियम संचात `invert` शिवाय
फक्त एकच `default` नियम असतो. विलीन जुळणी आता फक्त याच प्रकरणापुरती मर्यादित केली आहे; इतर कोणताही संदर्भित
नियम संच `other field` म्हणून जुळवला जातो, जो त्याचा कोणताही नियम स्वतःहून जुळल्यास जुळतो.
दुरुस्त केलेल्या प्रकरणांमध्ये मागील वर्तन प्रभावीपणे अपरिभाषित, अनपेक्षित आणि समजण्यास कठीण असल्यामुळे,
आम्ही याला ब्रेकिंग बदल मानत नाही — फक्त अशा कॉन्फिगरेशनव्यतिरिक्त जी त्यांच्या लेखकांना का काम करत आहेत
हे न समजताच काम करत होती.

**15**:

ऑप्टिमिस्टिक DNS कॅश कालबाह्य झालेला कॅश प्रतिसाद त्वरित परत करतो आणि पार्श्वभूमीत तो रिफ्रेश करतो,
ज्यामुळे पुनरावृत्ती होणाऱ्या क्वेरींसाठी टेल लेटन्सी कमी होते. DNS पर्यायांमधील [`optimistic`](/configuration/dns/#optimistic)
द्वारे सक्षम केले जाते आणि नवीन [`store_dns`](/configuration/experimental/cache-file/#store_dns) कॅश फाइल पर्यायाद्वारे
रीस्टार्ट दरम्यान जतन ठेवता येते. DNS नियम ॲक्शन आणि `resolve` रूट नियम ॲक्शनवर प्रति-क्वेरी
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) फील्ड देखील उपलब्ध आहे.

यामुळे `independent_cache` DNS पर्याय आणि `store_rdrc` कॅश फाइल पर्याय (`store_dns` ने बदललेला) कालबाह्य होतात;
दोन्ही sing-box 1.16.0 मध्ये काढून टाकले जातील.
[स्थलांतर](/migration/#स्वतंत्र-dns-कॅश-स्थलांतरित-करा-migrate-independent-dns-cache) पहा.

**16**:

[`dns.timeout`](/configuration/dns/#timeout) जोडते, [DNS नियम ॲक्शन](/configuration/dns/rule_action/#timeout) आणि
[`resolve` रूट नियम ॲक्शन](/configuration/route/rule_action/#timeout) द्वारे प्रति-क्वेरी ओव्हरराइडसह,
आणि [`domain_resolver`](/configuration/shared/dial/#domain_resolver) वर `timeout` फील्ड जोडते.

**17**:

नवीन [mDNS DNS सर्व्हर](/configuration/dns/server/mdns/) स्थानिक नेटवर्कवर मल्टीकास्टद्वारे क्वेरी पाठवतो.
डिफॉल्ट [स्थानिक DNS सर्व्हर](/configuration/dns/server/local/) देखील `*.local.` आणि IPv4/IPv6 लिंक-लोकल
रिव्हर्स झोन रिझॉल्व्ह करतो, आणि नवीन [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) पर्याय
[नेबर रिझॉल्व्हर](/configuration/shared/neighbor/) कडून सिंगल-लेबल होस्टना उत्तरे देतो.

नवीन [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS नियम आयटम सूचीबद्ध DNS सर्व्हर ज्यांना
त्यांची पसंतीची नावे मानतात त्या डोमेनशी जुळतो. समर्थित सर्व्हर प्रकार
`hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect`, आणि `resolved` आहेत.

**18**:

[नेबर रिझोल्यूशन](/configuration/shared/neighbor/) द्वारे MAC पत्ता आणि होस्टनावानुसार LAN उपकरणे जुळवण्यासाठी
नवीन नियम आयटम. Linux, macOS वर किंवा Android आणि macOS वरील ग्राफिकल क्लायंटमध्ये समर्थित.

[रूट नियम](/configuration/route/rule/#source_mac_address) आणि
[DNS नियम](/configuration/dns/rule/#source_mac_address) पहा.

**19**:

TUN इनबाउंडवर [`dns_mode`](/configuration/inbound/tun/#dns_mode) आणि
[`dns_address`](/configuration/inbound/tun/#dns_address) जोडते. डिफॉल्ट `hijack` मोड आता प्लॅटफॉर्मचा
नेटिव्ह इंटरफेस DNS सेट करतो (Linux वर `systemd-resolved`, Windows आणि Apple वर प्रति-इंटरफेस DNS) आणि
प्लॅटफॉर्म-स्तरीय DNS हायजॅकिंग इंस्टॉल करतो (Linux वर `iproute2` नियम, `auto_redirect` सक्षम असताना nftables DNAT,
Windows वर `strict_route` सक्षम असताना WFP फिल्टर).

**20**:

नवीन [UDP NAT](/configuration/shared/udp-nat/) फील्ड
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) आणि
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN आणि TProxy इनबाउंड तसेच
WireGuard एंडपॉइंटसाठी NAT मॅपिंग आणि फिल्टरिंग वर्तन आणि कमाल UDP NAT सत्रांची संख्या कॉन्फिगर करतात.

**21**:

`sniff` ॲक्शन आता UDP कनेक्शनसाठी प्री-मॅचमध्ये कार्य करते.

[प्री-मॅच](/configuration/shared/pre-match/#sniff) पहा.

**22**:

नवीन टॉप-लेव्हल [`http_clients`](/configuration/shared/http-client/) पर्याय पुनर्वापरयोग्य HTTP क्लायंट
(इंजिन, आवृत्ती, डायलर, TLS, HTTP/2 आणि QUIC पॅरामीटर्स) परिभाषित करतो. आउटबाउंड HTTP विनंत्या करणारे घटक
— रिमोट रूल-सेट, ACME आणि Cloudflare Origin CA प्रमाणपत्र प्रदाते, आणि DERP `verify_client_url` — आता
इनलाइन HTTP क्लायंट ऑब्जेक्ट किंवा `http_clients` एंट्रीचा टॅग स्वीकारतात, ज्यामुळे पूर्वी प्रत्येक घटकात इनलाइन
असलेली डायल आणि TLS फील्ड बदलली जातात.

[`route.default_http_client`](/configuration/route/#default_http_client) रिमोट रूल-सेटसाठी डिफॉल्ट
क्लायंट निवडतो. लेगसी फॉलबॅक (`http_clients` पूर्णपणे रिकामे असताना डिफॉल्ट आउटबाउंड वापरणे) कालबाह्य आहे आणि
लेगसी `download_detour` रिमोट रूल-सेट पर्यायासह sing-box 1.16.0 मध्ये काढून टाकला जाईल.

**23**:

[HTTP/2](/configuration/shared/http2/) आणि [QUIC](/configuration/shared/quic/) पॅरामीटर्स आता
QUIC-आधारित आउटबाउंड ([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) आणि
HTTP/2 किंवा HTTP/3 चालवणाऱ्या HTTP क्लायंटमध्ये सामायिक केले जातात.

यामुळे Hysteria v1 ट्यूनिंग फील्ड `recv_window_conn`, `recv_window`, `recv_window_client`,
`max_conn_client` आणि `disable_mtu_discovery` कालबाह्य होतात; ती sing-box 1.16.0 मध्ये काढून टाकली जातील.

**24**:

TLS मधील इनलाइन ACME पर्याय कालबाह्य आहेत आणि त्यांची जागा नवीन
[`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS फील्डद्वारे संदर्भित
[प्रमाणपत्र प्रदाता](/configuration/shared/tls/#certificate_provider) प्रणाली घेते.
[ACME](/configuration/shared/certificate-provider/acme/) प्रदाता `account_key`, `key_type`, `profile`
(IP पत्ता प्रमाणपत्रांसह) आणि `http_client` पर्याय जोडतो, आणि
[DNS-01 चॅलेंज](/configuration/shared/dns01_challenge/) प्रदात्यांना `ttl`, `propagation_delay`,
`propagation_timeout`, `resolvers` आणि `override_domain` पर्याय मिळतात.
[स्थलांतर](/migration/#इनलाइन-acme-प्रमाणपत्र-प्रदात्यामध्ये-स्थलांतरित-करा-migrate-inline-acme-to-certificate-provider) पहा.

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) आणि
[Tailscale](/configuration/shared/certificate-provider/tailscale/) पहा.

**26**:

आउटबाउंड TLS [`spoof`](/configuration/shared/tls/#spoof) आणि
[`spoof_method`](/configuration/shared/tls/#spoof_method) फील्ड, तसेच
[`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) रूट नियम ॲक्शन फील्ड जोडली आहेत.
सक्षम केल्यावर, SNI-फिल्टरिंग मिडलबॉक्सेसना फसवण्यासाठी वास्तविक हँडशेकपूर्वी व्हाइटलिस्ट केलेले SNI असलेले बनावट
ClientHello पाठवले जाते. Linux आणि macOS वर `CAP_NET_RAW` + `CAP_NET_ADMIN` किंवा रूट आणि Windows वर
प्रशासक विशेषाधिकार आवश्यक आहेत (ARM64 ला समर्थन नाही).

**27**:

आउटबाउंड TLS [`engine`](/configuration/shared/tls/#engine) साठी नवीन `windows` मूल्य Windows बिल्ड 17763
किंवा नंतरच्या आवृत्त्यांवर SSPI द्वारे Schannel मधून TLS हँडशेक रूट करते.

आउटबाउंड TLS `engine` साठी नवीन `apple` मूल्य `Network.framework` मधून TLS हँडशेक रूट करते आणि नवीन `apple`
[HTTP क्लायंट `engine`](/configuration/shared/http-client/#engine) `NSURLSession` मधून HTTP विनंत्या रूट करते.

**28**:

नवीन [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) फील्ड टेलनेट पोर्ट 22 वर Tailscale SSH
सर्व्हर चालवते, ज्याचा प्रवेश Tailscale प्रशासक कन्सोलमधील SSH ACL द्वारे नियंत्रित केला जातो.

[Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंट आता [Taildrop](https://tailscale.com/kb/1106/taildrop) ला
देखील समर्थन देतात. प्राप्त फाइल [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) द्वारे
कॉन्फिगर केलेल्या डिरेक्टरीमध्ये संग्रहित केल्या जातात; फाइल ग्राफिकल क्लायंट, Dashboard किंवा `sing-box api` कमांडद्वारे
पाठवल्या आणि व्यवस्थापित केल्या जाऊ शकतात.

**29**:

sing-box आता त्याच्या कॉन्फिगरेशनसाठी [JSON Schema](/configuration/schema/) प्रदान करते, ज्यामुळे सुसंगत संपादकांमध्ये
स्वयं-पूर्णता आणि पडताळणी सक्षम होते. दस्तऐवजीकरणासह प्रकाशित केलेली स्कीमा नवीन टॉप-लेव्हल `$schema` फील्डसह निवडता येते,
तर नवीन `sing-box schema` कमांड वर्तमान बायनरी आणि त्याच्या बिल्ड टॅगशी जुळणारी स्कीमा तयार करते.

**30**:

नियम संच [`tag`](/configuration/rule-set/#tag) फील्ड आता एकाच वेळी इतर पर्याय सामायिक करणारे एकाधिक नियम संच
परिभाषित करण्यासाठी टॅगची यादी स्वीकारते, ज्यामध्ये `path` किंवा `url` मधील `{tag}` प्लेसहोल्डर प्रत्येक टॅगने बदलले जाते.
नवीन [`initial_path`](/configuration/rule-set/#initial_path) पर्याय रिमोट रूल-सेटसाठी प्रारंभिक सामग्री प्रदान करतो.

**31**:

नवीन [sing-box for Desktop](/clients/desktop/) क्लायंट इतर मानक sing-box ग्राफिकल क्लायंटच्या बरोबरीचा
अनुभव प्रदान करतो, Windows 10+ (x64 / x86 / arm64) आणि Linux (x64 / arm64 / armv7l) साठी उपलब्ध आहे आणि
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) वरून वितरित केला जातो.

**32**:

iOS [sing-box for Apple](/clients/apple/) क्लायंटचा नवीन जेलब्रेक बिल्ड उपलब्ध आहे, जो रूटलेस iOS 15.0+ साठी
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) वरून `.deb` म्हणून वितरित केला जातो
(`SFI-iphoneos-arm64.deb`). App Store आणि TestFlight बिल्डच्या विपरीत, तो डिव्हाइसवर
[Tailscale SSH सर्व्हर](/configuration/endpoint/tailscale/#ssh_server) चालवू शकतो आणि रूट व DNS नियमांमध्ये
[प्रक्रिया जुळणीला](/configuration/route/rule/#process_name) समर्थन देतो.

**33**:

Linux पॅकेजेस आणि Docker इमेजेस आता चार ट्रॅकमध्ये प्रकाशित केल्या जातात:
`sing-box` / `latest` (स्थिर रिलीझ), `sing-box-beta` / `latest-beta`
(स्थिर प्री-रिलीझ), `sing-box-testing` / `latest-testing` (चाचणी शाखा),
आणि `sing-box-oldstable` / `latest-oldstable` (मागील स्थिर शाखा).

**34**:

देखभालीच्या अडचणींमुळे, sing-box 1.14.0 संकलित करण्यासाठी किमान Go 1.25 आवश्यक आहे.

#### 1.14.0-rc.5

* दुरुस्त्या आणि सुधारणा

#### 1.13.21

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-rc.4

* दुरुस्त्या आणि सुधारणा

#### 1.13.20

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-rc.2

* Apple प्लॅटफॉर्म क्लायंट नवीन Apple डेव्हलपर खात्यावर स्थलांतरित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

macOS स्टँडअलोन क्लायंटसाठी प्रोफाइल आणि सेटिंग्ज आपोआप येत नाहीत,
[स्थलांतर](/migration/#macos-स्टँडअलोन-क्लायंट-डेटा-स्थलांतरित-करा-migrate-the-macos-standalone-client-data) पहा.

#### 1.14.0-rc.1

* दुरुस्त्या आणि सुधारणा

#### 1.13.19

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-beta.16

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-beta.15

* `api` कमांड जोडा **1**
* Taildrop समर्थन जोडा **2**
* Tailscale एंडपॉइंटमध्ये `listen_port` पर्याय जोडा
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन `sing-box api` कमांड ही [API सेवेसाठी](/configuration/service/api/) CLI क्लायंट आहे,
जी ग्राफिकल क्लायंट आणि Dashboard मध्ये उपलब्ध असलेली तीच ऑपरेशन्स प्रदान करते.

**2**:

[Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंट आता [Taildrop](https://tailscale.com/kb/1106/taildrop) या
Tailscale फाइल शेअरिंग वैशिष्ट्याला समर्थन देतात. प्राप्त फाइल नवीन
[`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) पर्यायाद्वारे कॉन्फिगर केलेल्या
डिरेक्टरीमध्ये (डिफॉल्टनुसार `Taildrop`) संग्रहित केल्या जातात. फाइल ग्राफिकल क्लायंट, Dashboard किंवा नवीन
`sing-box api` कमांडद्वारे पाठवल्या आणि व्यवस्थापित केल्या जाऊ शकतात.

#### 1.14.0-beta.14

* दुरुस्त्या आणि सुधारणा

#### 1.13.18

* naiveproxy v150.0.7871.63-1 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.14.0-beta.10

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-beta.7

* Hysteria2 Chrome QUIC फिंगरप्रिंट पॅरोटिंग जोडा **1**
* quic-go v0.61.0 वर अद्यतनित करा
* tailscale v1.102.1 वर अद्यतनित करा
* gvisor 20260727.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

**1**:

Hysteria2 क्लायंट कनेक्शन आता डिफॉल्टनुसार Chrome च्या QUIC हँडशेकचे अनुकरण (पॅरोटिंग) करतात,
ज्यामुळे हँडशेक फिंगरप्रिंटिंगद्वारे ट्रॅफिक ओळखणे कठीण होते. Chrome Ed25519 साठी समर्थन घोषित करत नसल्यामुळे,
Ed25519 प्रमाणपत्रे वापरणाऱ्या सर्व्हरवर हँडशेक अयशस्वी होईल;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) पहा.

#### 1.14.0-beta.5

* डिफॉल्टनुसार AnyTLS विनंत्यांमधून क्लायंट मेटाडेटा काढून टाका **1**
* naiveproxy v150.0.7871.63-1 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

**1**:

आम्हाला आढळले की AnyTLS क्लायंट अंमलबजावणी असा मेटाडेटा अपलोड करते जो
**ओपन-सोर्स सर्व्हरद्वारे वापरला जात नाही**, आणि काही विक्रेते वापरकर्त्यांचे प्रोफाइलिंग आणि भेदभाव
करण्यासाठी त्याचा वापर करत असल्याचे अहवाल आहेत. आम्ही आता ते डिफॉल्टनुसार रिकामे ठेवतो आणि तुम्हाला ते
सानुकूलित करण्याची परवानगी देतो, [AnyTLS क्लायंट मेटाडेटा](/manual/misc/anytls-client-metadata/) पहा.

#### 1.13.16

* डिफॉल्टनुसार AnyTLS विनंत्यांमधून क्लायंट मेटाडेटा काढून टाका **1**
* दुरुस्त्या आणि सुधारणा

**1**:

आम्हाला आढळले की AnyTLS क्लायंट अंमलबजावणी असा मेटाडेटा अपलोड करते जो
**ओपन-सोर्स सर्व्हरद्वारे वापरला जात नाही**, आणि काही विक्रेते वापरकर्त्यांचे प्रोफाइलिंग आणि भेदभाव
करण्यासाठी त्याचा वापर करत असल्याचे अहवाल आहेत. आम्ही आता ते डिफॉल्टनुसार रिकामे ठेवतो आणि तुम्हाला ते
सानुकूलित करण्याची परवानगी देतो, [AnyTLS क्लायंट मेटाडेटा](/manual/misc/anytls-client-metadata/) पहा.

#### 1.14.0-beta.4

* दुरुस्त्या आणि सुधारणा

#### 1.13.15

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

sing-box आता त्याच्या कॉन्फिगरेशनसाठी JSON Schema प्रदान करते, ज्यामुळे सुसंगत संपादकांमध्ये
स्वयं-पूर्णता आणि पडताळणी सक्षम होते. दस्तऐवजीकरणासह प्रकाशित केलेली स्कीमा नवीन टॉप-लेव्हल `$schema`
फील्डसह निवडता येते, तर नवीन `sing-box schema` कमांड वर्तमान बायनरी आणि त्याच्या बिल्ड टॅगशी जुळणारी
स्कीमा तयार करते.

आम्ही macOS, Android, Windows आणि Linux वरील ग्राफिकल क्लायंटमध्ये JSON संपादकाचा अनुभव देखील सुधारला आहे
आणि स्कीमा-आधारित स्वयं-पूर्णता समर्थन जोडले आहे.

#### 1.14.0-beta.1

* अपरिभाषित नियम संच जुळणी अर्थशास्त्र दुरुस्त करा **1**
* समांतर DNS प्रतिसाद मूल्यांकन समर्थन जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

नियम संच जुळणीचे वर्णन नेहमीच विलीन जुळणी म्हणून केले गेले आहे: नियम संचातील नियमांची फील्ड संदर्भ देणाऱ्या
नियमात विलीन झाली आहेत असे मानले जाते. तथापि, हे वर्णन तेव्हाच सहज समजणारे असते जेव्हा नियम संचात `invert` शिवाय
फक्त एकच `default` नियम असतो. विलीन जुळणी आता फक्त याच प्रकरणापुरती मर्यादित केली आहे; इतर कोणताही संदर्भित
नियम संच `other field` म्हणून जुळवला जातो, जो त्याचा कोणताही नियम स्वतःहून जुळल्यास जुळतो.
दुरुस्त केलेल्या प्रकरणांमध्ये मागील वर्तन प्रभावीपणे अपरिभाषित, अनपेक्षित आणि समजण्यास कठीण असल्यामुळे,
आम्ही याला ब्रेकिंग बदल मानत नाही — फक्त अशा कॉन्फिगरेशनव्यतिरिक्त जी त्यांच्या लेखकांना का काम करत आहेत
हे न समजताच काम करत होती.

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) ॲक्शन आता प्रत्येक प्रतिसादाला एक `tag` नियुक्त
करू शकते, ज्यामुळे एकाधिक मूल्यांकन केलेले प्रतिसाद एकत्र राहू शकतात आणि टॅग केलेल्या
[`match_response`](/configuration/dns/rule/#match_response) नियमांद्वारे निवडले जाऊ शकतात. नवीन
[`race`](/configuration/dns/rule_action/#race) फील्ड प्रतिसाद-अवलंबित नियमांना समांतरपणे स्पर्धा करण्याची
परवानगी देते, ज्यामध्ये प्रथम जुळणारा नियम प्रभावी होतो आणि उर्वरित क्वेरी रद्द केल्या जातात. नवीन `speculative`
पर्याय रेस नियम प्रलंबित असतानाच `evaluate` आणि `route` क्वेरी सुरू करू शकतो, ज्यामुळे संभाव्य न वापरलेल्या
क्वेरींच्या खर्चात लेटन्सी कमी होते.

#### 1.14.0-alpha.50

* OpenVPN आंतरकार्यक्षमता सुधारा **1**
* OpenConnect आंतरकार्यक्षमता सुधारा **2**
* Fortinet होस्ट तपासणी समर्थन जोडा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

OpenVPN क्लायंट आणि सर्व्हर आता स्टॅटिक-की मोड, अतिरिक्त लेगसी सायफर आणि डायजेस्ट, आणि OpenVPN-सुसंगत
प्रमाणपत्र उद्देश, की वापर, विस्तारित की वापर आणि प्रमाणपत्र प्रोफाइल तपासण्यांद्वारे अधिक विद्यमान
डिप्लॉयमेंटसह आंतरकार्य करतात. ते टनेल ॲड्रेसिंग, MSS गणना, रीप्ले विंडो, टायमर आणि TLS पुनर्वाटाघाटीसाठी
अधिक OpenVPN पर्यायांना देखील समर्थन देतात. नवीन [OpenVPN DNS सर्व्हर](/configuration/dns/server/openvpn/)
OpenVPN सर्व्हरद्वारे पुश केलेले आधुनिक आणि लेगसी दोन्ही DNS पर्याय वापरू शकतो, तर sing-box सर्व्हर दोन्ही
प्रकार पुश करू शकतो.

**2**:

OpenConnect क्लायंट आता विद्यमान प्रमाणीकरण सत्रे, OIDC Bearer प्रमाणीकरण, अतिरिक्त प्लॅटफॉर्म आणि
AnyConnect मोबाइल ओळख फील्ड, AnyConnect कॉम्प्रेशन, तसेच MTU, DPD आणि रीकनेक्ट वेळ, TCP कीप अलाइव्ह
आणि TLS ट्रस्ट व प्रमाणपत्र पिनिंगसाठी नियंत्रणे यांना समर्थन देतो. नवीन
[OpenConnect DNS सर्व्हर](/configuration/dns/server/openconnect/) पुश केलेले स्प्लिट-DNS रिझॉल्व्हर
आणि सक्षम केल्यावर सामान्य पुश केलेले रिझॉल्व्हर वापरू शकतो.

**3**:

[OpenConnect क्लायंट](/configuration/endpoint/openconnect/) एंडपॉइंट आता नवीन
[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) पर्यायाचा वापर करून
Fortinet होस्ट तपासणी परिणाम सबमिट करू शकतो.

#### 1.14.0-alpha.48

* AnyConnect साठी SSO समर्थन जोडा **1**
* [डेस्कटॉप क्लायंट ॲप्लिकेशनसाठी](/clients/desktop/) Linux समर्थन जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

[OpenConnect क्लायंट](/configuration/endpoint/openconnect/) एंडपॉइंट आता Cisco AnyConnect सर्व्हरसाठी
SSO (सिंगल साइन-ऑन) प्रमाणीकरणाला समर्थन देतो, जे sing-box ग्राफिकल क्लायंटद्वारे उपलब्ध आहे.

**2**:

[sing-box for Desktop](/clients/desktop/) क्लायंट आता Linux (x64 / arm64 / armv7l) साठी
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) वरून उपलब्ध आहे.

#### 1.14.0-alpha.47

* OpenVPN क्लायंट आणि सर्व्हर समर्थन जोडा **1**
* OpenConnect क्लायंट समर्थन जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन [OpenVPN क्लायंट](/configuration/endpoint/openvpn-client/) आणि
[OpenVPN सर्व्हर](/configuration/endpoint/openvpn-server/) एंडपॉइंट मानक OpenVPN क्लायंट आणि
सर्व्हरशी सुसंगत आहेत. sing-box ग्राफिकल क्लायंट आणि [Dashboard](https://github.com/SagerNet/sing-box-dashboard)
द्वारे परस्परसंवादी क्लायंट प्रमाणीकरण उपलब्ध आहे.

**2**:

नवीन [OpenConnect क्लायंट](/configuration/endpoint/openconnect/) एंडपॉइंट Cisco AnyConnect, GlobalProtect,
Fortinet, F5, Pulse Connect Secure आणि Juniper Network Connect VPN सर्व्हरना समर्थन देतो. sing-box
ग्राफिकल क्लायंट आणि [Dashboard](https://github.com/SagerNet/sing-box-dashboard) द्वारे परस्परसंवादी प्रमाणीकरण
उपलब्ध आहे.

#### 1.14.0-alpha.46

* नियम संचांमध्ये एकाधिक टॅग समर्थन जोडा **1**
* नवीन UDP NAT पर्याय जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

नियम संच [`tag`](/configuration/rule-set/#tag) फील्ड आता एकाच वेळी इतर पर्याय सामायिक करणारे एकाधिक
नियम संच परिभाषित करण्यासाठी टॅगची यादी स्वीकारते, ज्यामध्ये `path` किंवा `url` मधील `{tag}` प्लेसहोल्डर
प्रत्येक टॅगने बदलले जाते.

**2**:

नवीन [UDP NAT](/configuration/shared/udp-nat/) फील्ड
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) आणि
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN आणि TProxy इनबाउंड तसेच WireGuard
एंडपॉइंटसाठी NAT मॅपिंग आणि फिल्टरिंग वर्तन आणि कमाल UDP NAT सत्रांची संख्या कॉन्फिगर करतात.

#### 1.14.0-alpha.45

* Windows क्लायंट ॲप्लिकेशन सुधारा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Windows क्लायंटमध्ये](/clients/desktop/) आता अपडेटर समाविष्ट आहे, sing-box प्रोफाइल आणि JSON फाइलच्या
Windows नेटिव्ह शेअरिंगसाठी समर्थन जोडले आहे आणि Tailscale SSH टर्मिनल दुरुस्त केले आहे.
[Tailscale SSH सर्व्हर](/configuration/endpoint/tailscale/#ssh_server) आता ग्राफिकल क्लायंटमधील कोणत्याही
स्थानिक वापरकर्त्यासाठी सत्रे उघडू शकतो, तर कमांड लाइन क्लायंट ज्या वापरकर्त्याच्या रूपात sing-box चालते
त्यापुरता मर्यादित राहतो. याव्यतिरिक्त, नेटवर्किंगशी संबंधित नसलेले विशेषाधिकार वापरणारी कॉन्फिगरेशन आता
डिफॉल्टनुसार नाकारली जातात; त्यांना परवानगी देण्यासाठी असुरक्षित मोड उपलब्ध आहे.

#### 1.14.0-alpha.44

* आमचे [नवीन Windows क्लायंट ॲप्लिकेशन](/clients/desktop/) सादर करत आहोत **1**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन [Windows क्लायंट](/clients/desktop/) इतर मानक sing-box ग्राफिकल क्लायंटच्या बरोबरीचा अनुभव
प्रदान करतो, Windows 10+ (x64 / x86 / arm64) साठी उपलब्ध आहे आणि
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) वरून इंस्टॉलर म्हणून वितरित केला जातो
(`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* नेटवर्क नेमस्पेस समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन [`network_namespaces`](/configuration/network-namespace/) पर्याय इनबाउंड आणि आउटबाउंडसाठी
Linux नेटवर्क नेमस्पेस परिभाषित करतो, ज्यांचा संदर्भ नवीन tun [`netns`](/configuration/inbound/tun/#netns)
फील्ड आणि विद्यमान [लिसन](/configuration/shared/listen/#netns) व
[डायल](/configuration/shared/dial/#netns) `netns` फील्डमधून टॅगद्वारे दिला जातो.

[`unshare`](/configuration/network-namespace/unshare/) प्रकार रूट विशेषाधिकारांशिवाय स्टार्टअपवेळी
नेमस्पेस तयार करतो: रूटलेस sing-box नेमस्पेसमध्ये tun (`auto_route` आणि `auto_redirect` सह) प्रदान करू शकतो,
ज्यामध्ये `nsenter` द्वारे प्रवेश करता येतो.

#### 1.14.0-alpha.42

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.41

* windows bridge जोडा **1**
* bridge साठी `preferred_by` समर्थन जोडा **2**
* hysteria2 realm IP आवृत्ती निर्बंध जोडा **3**
* hysteria2 realm पोर्ट मॅपिंग जोडा **4**
* दुरुस्त्या आणि सुधारणा

**1**:

[`bridge`](/configuration/outbound/bridge/) आउटबाउंडला आता Windows वर समर्थन आहे, जे WinDivert द्वारे
अंमलात आणले आहे आणि त्यासाठी प्रशासक विशेषाधिकार आवश्यक आहेत.

**2**:

[`bridge`](/configuration/outbound/bridge/) आउटबाउंड आता [`preferred_by`](/configuration/route/rule/#preferred_by)
रूट नियम आयटमसह कार्य करतो. `route` नियमामध्ये गेट म्हणून `preferred_by` वापरण्याची शिफारस केली जाते:
तो फक्त [प्री-मॅचमध्ये](/configuration/shared/pre-match/) जुळतो आणि रूट न करता येणारे स्थानिक पत्ते वगळतो.

**3**:

नवीन [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) इनबाउंड आणि आउटबाउंड
फील्ड realm कनेक्शन (STUN, होल पंचिंग आणि परिणामी QUIC पथ) एकाच IP आवृत्तीपुरते मर्यादित करते.

**4**:

नवीन [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) इनबाउंड आणि आउटबाउंड
फील्ड UPnP किंवा NAT-PMP द्वारे स्थानिक गेटवेवर UDP पोर्ट मॅपिंग कायम ठेवते, ज्यामुळे त्यास समर्थन देणाऱ्या
गेटवेमागे होल-पंचिंगची विश्वासार्हता सुधारते.

#### 1.14.0-alpha.40

* bridge आउटबाउंड जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन `bridge` आउटबाउंड हा `direct` चा L3 समकक्ष आहे: तो L3 ते L4 भाषांतराशिवाय TUN किंवा इतर L3 एंडपॉइंटमधील
L3 ट्रॅफिक (TCP, UDP आणि ICMP) थेट नेटवर्क इंटरफेसवरून बाहेर फॉरवर्ड करतो. त्यासाठी विशेषाधिकार आवश्यक आहेत
आणि त्याला Linux, macOS, रूट केलेले Android आणि जेलब्रोकन iOS वर समर्थन आहे.

[Bridge](/configuration/outbound/bridge/) पहा.

#### 1.14.0-alpha.39

* L3 फॉरवर्डिंग समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

sing-box 1.13.0 मध्ये सादर केलेल्या ICMP प्रॉक्सी समर्थनाच्या आधारावर, L3 इनबाउंडमधील (TUN, WireGuard आणि
Tailscale) TCP आणि UDP ट्रॅफिक आता L3 ते L4 भाषांतराशिवाय थेट L3 वर WireGuard आणि Tailscale एंडपॉइंटवर
फॉरवर्ड करता येते.

[प्री-मॅच](/configuration/shared/pre-match/) पहा.

#### 1.14.0-alpha.38

* Snell प्रोटोकॉल समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

Surge चे असे मत आहे की क्लोज्ड-सोर्स राहिल्याने आणि प्रसार न झाल्याने
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) गुप्त राहू शकतो,
परंतु 2026 मध्ये हे आधीच अशक्य आहे; इतर रँडम-ट्रॅफिक प्रोटोकॉलमध्ये नसलेले फायदे Snell मध्ये अजूनही आहेत,
जसे की संपूर्ण TCP अर्थशास्त्रासह मल्टीप्लेक्सिंग समर्थन आणि ट्रॅफिक-वैशिष्ट्य विविधता,
हे लक्षात घेऊन आम्ही पुन्हा शून्यापासून सुरुवात करण्याऐवजी v5 QUIC प्रॉक्सी वगळता सर्व वैशिष्ट्यांसह,
अधिकृत अंमलबजावणीशी शक्य तितक्या सुसंगत वर्तनासह आणि किमान त्याच्या बरोबरीच्या कामगिरीसह
[ते Go मध्ये अंमलात आणले](https://github.com/SagerNet/sing-snell).

[Snell इनबाउंड](/configuration/inbound/snell/) आणि
[Snell आउटबाउंड](/configuration/outbound/snell/) पहा.

#### 1.13.14

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.33

* iOS जेलब्रेक रिलीझ जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

iOS [sing-box for Apple](/clients/apple/) क्लायंटचा नवीन जेलब्रेक बिल्ड उपलब्ध आहे, जो रूटलेस iOS 15.0+ साठी
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) वरून `.deb` म्हणून वितरित केला जातो
(`SFI-iphoneos-arm64.deb`). App Store आणि TestFlight बिल्डच्या विपरीत, तो डिव्हाइसवर
[Tailscale SSH सर्व्हर](/configuration/endpoint/tailscale/#ssh_server) चालवू शकतो आणि रूट व DNS नियमांमध्ये
[प्रक्रिया जुळणीला](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` इ.) समर्थन देतो.

#### 1.14.0-alpha.32

* API सेवेसाठी डॅशबोर्ड समर्थन जोडा **1**
* USB/IP सेवा जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

[sing-box API सेवा](/configuration/service/api/) आता नवीन [`dashboard`](/configuration/service/api/#dashboard)
पर्यायाद्वारे कॉन्फिगर करून [sing-box-dashboard](/configuration/service/api/#dashboard) थेट तिच्या
लिसनरवरून डाउनलोड, अद्यतनित आणि सर्व्ह करू शकते.

**2**:

नवीन [USB/IP सर्व्हर](/configuration/service/usbip-server/) आणि
[USB/IP क्लायंट](/configuration/service/usbip-client/) सेवा [USB/IP](https://usbip.sourceforge.net/) प्रोटोकॉलवरून
USB उपकरणे निर्यात आणि आयात करतात, ज्या [sing-usbip](https://github.com/SagerNet/sing-usbip) वर आधारित आहेत;
ते मानक USB/IP शी सुसंगत राहून हॉटप्लग जोडते. कॉन्फिग-निवडलेली स्थानिक उपकरणे निर्यात करणे (`provider: default`)
Linux, Windows आणि macOS वर CLI द्वारे चालते आणि त्यासाठी उच्च विशेषाधिकार आवश्यक आहेत (macOS ला अतिरिक्तपणे
CGO बिल्ड आणि अक्षम केलेले System Integrity Protection आवश्यक आहे). `provider: dynamic` सह, उपकरणे रनटाइमवेळी
macOS आणि Android वरील ग्राफिकल क्लायंट किंवा [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard)
द्वारे API सेवेमार्फत पुरवली जातात.

#### 1.14.0-alpha.31

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.30

* sing-box API सेवा सादर करत आहोत **1**
* Apple/Android: रिमोट कंट्रोल सादर करत आहोत **2**
* sing-box Dashboard सादर करत आहोत **3**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन [sing-box API सेवा](/configuration/service/api/) हा चालू असलेल्या sing-box इन्स्टन्सचे निरीक्षण आणि नियंत्रण
करण्यासाठी gRPC सर्व्हर आहे, जो ग्राफिकल क्लायंट स्थानिक पातळीवर वापरतात तोच इंटरफेस उपलब्ध करतो: सेवा स्थिती,
लॉग, आउटबाउंड गट (निवड आणि URL चाचण्या), Clash मोड, कनेक्शन ट्रॅकिंग आणि नेटवर्क गुणवत्ता चाचण्या, STUN चाचण्या
व Tailscale ऑपरेशन्स यांसारखी साधने.

**2**:

Apple प्लॅटफॉर्म आणि Android साठीचे ग्राफिकल क्लायंट आता API सेवा चालवणारे रिमोट sing-box इन्स्टन्स नियंत्रित
करू शकतात. रिमोट सर्व्हर (URL आणि सीक्रेट) सेटिंग्जमध्ये व्यवस्थापित केले जातात; त्यानंतर डॅशबोर्ड, लॉग, कनेक्शन,
गट आणि साधने पृष्ठे स्थानिक सेवा आणि रिमोट इन्स्टन्स दरम्यान स्विच करू शकतात.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) हा API सेवेसाठी नवीन वेब क्लायंट आहे,
जो जवळजवळ ग्राफिकल क्लायंटसारखाच अनुभव देतो. सार्वजनिक इन्स्टन्स <http://sing-box-dashboard.sagernet.org>
(शॉर्टकट: dash.sing-box.app) येथे उपलब्ध आहे.

#### 1.14.0-alpha.29

* दुरुस्त्या आणि सुधारणा

#### 1.13.13

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.27

* Tailscale SSH सर्व्हर जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) एंडपॉइंटमध्ये [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server)
फील्ड जोडते, जे टेलनेट पोर्ट 22 वर Tailscale SSH सर्व्हर चालवते. प्रवेश Tailscale प्रशासक कन्सोलमधील SSH ACL द्वारे
नियंत्रित केला जातो, जो प्रत्येक कनेक्शनला स्थानिक वापरकर्त्याशी मॅप करतो (वर्तन प्लॅटफॉर्मनुसार बदलते; iOS आणि tvOS ला
अद्याप समर्थन नाही). मूल्य `true` (`{ "enabled": true }` च्या समतुल्य) असू शकते, किंवा एक ऑब्जेक्ट जे अतिरिक्तपणे
[`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty),
[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp), आणि
[`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) सेट करते.

#### 1.14.0-alpha.26

* Hysteria2 साठी gecko ऑब्फस्केशन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

विद्यमान `salamander` सोबत [Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/#obfstype) आणि
[आउटबाउंडसाठी](/configuration/outbound/hysteria2/#obfstype) नवीन QUIC ट्रॅफिक ऑब्फस्केशन प्रकार म्हणून `gecko` जोडते.
Gecko कॉन्फिगर करण्यायोग्य [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (डिफॉल्ट 512)
आणि [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (डिफॉल्ट 1200) फील्डला समर्थन देतो.

#### 1.14.0-alpha.25

* Tailscale एंडपॉइंट डायल फील्डची कालबाह्यता मागे घ्या आणि `control_http_client` काढून टाका **1**
* दुरुस्त्या आणि सुधारणा

**1**:

`1.14.0-alpha.13` मध्ये सादर केलेले [Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंटवरील
`control_http_client` फील्ड काढून टाकले गेले आहे आणि [डायल फील्डची](/configuration/endpoint/tailscale/#डायल-फील्ड-dial-fields)
कालबाह्यता मागे घेतली गेली आहे.

#### 1.13.12

* naiveproxy v148.0.7778.96-1 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.22

* Hysteria Realm सेवा आणि Hysteria2 NAT ट्रॅव्हर्सल समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन [Hysteria Realm सेवा](/configuration/service/hysteria-realm/) ही Hysteria2 NAT ट्रॅव्हर्सलसाठी
रँडेव्हू सेवा आहे. NAT मागील Hysteria2 सर्व्हर नवीन [`realm`](/configuration/inbound/hysteria2/#realm)
इनबाउंड फील्डद्वारे realm वर नोंदणी करतात आणि क्लायंट नवीन [`realm`](/configuration/outbound/hysteria2/#realm)
आउटबाउंड फील्डद्वारे realm मार्गे त्यांच्याशी कनेक्ट होतात.

#### 1.14.0-alpha.21

* TUN DNS मोड सानुकूलित करण्याची परवानगी द्या आणि डिफॉल्टनुसार इंटरफेस DNS हायजॅक करा **1**
* mDNS DNS सर्व्हर जोडा **2**
* `preferred_by` DNS नियम आयटम जोडा **3**
* स्थानिक DNS सर्व्हरसाठी नेबर-आधारित होस्टनाव रिझोल्यूशन जोडा **4**
* NaiveProxy 148.0.7778.96-1 वर अद्यतनित करा
* अधिक TLS स्पूफ पद्धती आणि रूट नियम ॲक्शन समर्थन जोडा **5**
* दुरुस्त्या आणि सुधारणा

**1**:

TUN इनबाउंडवर [`dns_mode`](/configuration/inbound/tun/#dns_mode) आणि
[`dns_address`](/configuration/inbound/tun/#dns_address) जोडते.
डिफॉल्ट `hijack` मोड आता प्लॅटफॉर्मचा नेटिव्ह इंटरफेस DNS सेट करतो
(Linux वर `systemd-resolved`, Windows आणि Apple वर प्रति-इंटरफेस DNS) आणि
प्लॅटफॉर्म-स्तरीय DNS हायजॅकिंग इंस्टॉल करतो (Linux वर `iproute2` नियम,
`auto_redirect` सक्षम असताना nftables DNAT, Windows वर `strict_route` सक्षम असताना WFP फिल्टर).

**2**:

नवीन [mDNS DNS सर्व्हर](/configuration/dns/server/mdns/) स्थानिक नेटवर्कवर मल्टीकास्टद्वारे क्वेरी पाठवतो.
डिफॉल्ट [स्थानिक DNS सर्व्हर](/configuration/dns/server/local/) देखील `*.local.` आणि IPv4/IPv6 लिंक-लोकल
रिव्हर्स झोन रिझॉल्व्ह करतो.

**3**:

नवीन [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS नियम आयटम सूचीबद्ध DNS सर्व्हर ज्यांना
त्यांची पसंतीची नावे मानतात त्या डोमेनशी जुळतो. समर्थित सर्व्हर प्रकार `hosts`, `local`, `mdns`, `tailscale`,
आणि `resolved` आहेत. [Tailscale](/configuration/dns/server/tailscale/),
[Hosts](/configuration/dns/server/hosts/) आणि [Resolved](/configuration/dns/server/resolved/) उदाहरण पृष्ठे
मागील `evaluate` + `ip_accept_any` + `respond` पॅटर्नऐवजी हा नियम आयटम वापरण्यासाठी अद्यतनित केली गेली आहेत.

**4**:

स्थानिक DNS सर्व्हरवर [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) जोडते.
सूचीबद्ध प्रत्ययांमुळे (प्रत्येक `.` ने सुरू होणारे) त्या प्रत्ययांखालील सिंगल-लेबल होस्टसाठीच्या A/AAAA क्वेरींना
अपस्ट्रीमऐवजी [नेबर रिझॉल्व्हरकडून](/configuration/shared/neighbor/) उत्तर दिले जाते (उदाहरणार्थ `[".", ".lan"]`).

**5**:

`wrong-ack`, `wrong-md5`, आणि `wrong-timestamp` [स्पूफ पद्धती](/configuration/shared/tls/#spoof_method) जोडते,
आणि आउटबाउंड TLS सेटिंग्जशिवाय प्रति-नियम TLS स्पूफिंगसाठी रूट नियम ॲक्शनमध्ये
[`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) जोडते.

#### 1.14.0-alpha.20

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.19

* फॉरमॅटिंगदरम्यान टिप्पण्या जतन ठेवा
* SSH आउटबाउंडसाठी सायफर, MAC आणि की एक्सचेंज अल्गोरिदम पर्याय जोडा **1**
* DNS क्वेरी टाइमआउट पर्याय जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

[SSH](/configuration/outbound/ssh/#cipher) पहा.

**2**:

[`dns.timeout`](/configuration/dns/#timeout) जोडते, [DNS नियम ॲक्शन](/configuration/dns/rule_action/#timeout)
आणि [`resolve` रूट नियम ॲक्शन](/configuration/route/rule_action/#timeout) द्वारे प्रति-क्वेरी ओव्हरराइडसह,
आणि [`domain_resolver`](/configuration/shared/dial/#domain_resolver) वर `timeout` फील्ड जोडते.

#### 1.14.0-alpha.18

* Windows TLS इंजिन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

आउटबाउंड TLS [`engine`](/configuration/shared/tls/#engine) साठी नवीन `windows` मूल्य SSPI द्वारे
Schannel मधून TLS हँडशेक रूट करते. फक्त Windows बिल्ड 17763 किंवा नंतरच्या आवृत्त्यांवर (Windows 10 आवृत्ती 1809,
Windows Server 2019 किंवा नवीन) उपलब्ध; TLS 1.3 फक्त Windows 11 किंवा Windows Server 2022 आणि नवीन वर वाटाघाटी केले जाते.

#### 1.13.11

* 1.13.9 मध्ये आलेली प्रक्रिया शोधक त्रुटी दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.16

* IP पत्ता प्रमाणपत्रांसाठी ACME प्रोफाइल समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[ACME प्रमाणपत्र प्रदाता](/configuration/shared/certificate-provider/acme/#profile) पहा.

#### 1.13.10

* 1.13.9 मध्ये आलेली प्रक्रिया शोधक त्रुटी दुरुस्त करा

#### 1.14.0-alpha.15

* Tailscale DNS साठी शोध डोमेन समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Tailscale DNS सर्व्हर](/configuration/dns/server/tailscale/#accept_search_domain) पहा.

#### 1.13.9

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.13

* HTTP क्लायंट एकीकृत करा **1**
* Apple HTTP आणि TLS इंजिन जोडा **2**
* HTTP/2 आणि QUIC पॅरामीटर्स एकीकृत करा **3**
* TLS स्पूफ जोडा **4**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन टॉप-लेव्हल [`http_clients`](/configuration/shared/http-client/) पर्याय पुनर्वापरयोग्य HTTP क्लायंट
(इंजिन, आवृत्ती, डायलर, TLS, HTTP/2 आणि QUIC पॅरामीटर्स) परिभाषित करतो. आउटबाउंड HTTP विनंत्या करणारे घटक
— रिमोट रूल-सेट, ACME आणि Cloudflare Origin CA प्रमाणपत्र प्रदाते, DERP `verify_client_url`, आणि Tailscale
`control_http_client` — आता इनलाइन HTTP क्लायंट ऑब्जेक्ट किंवा `http_clients` एंट्रीचा टॅग स्वीकारतात,
ज्यामुळे पूर्वी प्रत्येक घटकात इनलाइन असलेली डायल आणि TLS फील्ड बदलली जातात.

[`route.default_http_client`](/configuration/route/#default_http_client) रिमोट रूल-सेटसाठी डिफॉल्ट HTTP
क्लायंट निवडतो; रिकामा असल्यास, पहिली `http_clients` एंट्री वापरली जाते. लेगसी फॉलबॅक (`http_clients` पूर्णपणे
रिकामे असताना डिफॉल्ट आउटबाउंड वापरणे) कालबाह्य आहे आणि लेगसी `download_detour` रिमोट रूल-सेट पर्याय व
Tailscale एंडपॉइंटवरील लेगसी डायलर फील्डसह sing-box 1.16.0 मध्ये काढून टाकला जाईल.

**2**:

Apple प्लॅटफॉर्मवर दोन स्वतंत्र ठिकाणी नवीन `apple` इंजिन उपलब्ध आहे:

* [HTTP क्लायंट `engine`](/configuration/shared/http-client/#engine) —
  `NSURLSession` मधून HTTP विनंत्या रूट करते.
* आउटबाउंड TLS [`engine`](/configuration/shared/tls/#engine) — थेट TCP TLS क्लायंट कनेक्शनसाठी
  `Network.framework` मधून TLS हँडशेक रूट करते.

दोन्ही इंजिनांमध्ये प्रत्येक फील्डवर दस्तऐवजीकरण केलेले प्लॅटफॉर्म निर्बंध आहेत.

**3**:

[HTTP/2](/configuration/shared/http2/) आणि [QUIC](/configuration/shared/quic/) पॅरामीटर्स
(`idle_timeout`, `keep_alive_period`, `stream_receive_window`,
`connection_receive_window`, `max_concurrent_streams`,
`initial_packet_size`, `disable_path_mtu_discovery`) आता QUIC-आधारित आउटबाउंड
([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/),
[TUIC](/configuration/outbound/tuic/)) आणि HTTP/2 किंवा HTTP/3 चालवणाऱ्या HTTP क्लायंटमध्ये सामायिक केले जातात.

यामुळे Hysteria v1 ट्यूनिंग फील्ड `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client`
आणि `disable_mtu_discovery` कालबाह्य होतात; ती sing-box 1.16.0 मध्ये काढून टाकली जातील.

**4**:

आउटबाउंड TLS [`spoof`](/configuration/shared/tls/#spoof) आणि [`spoof_method`](/configuration/shared/tls/#spoof_method)
फील्ड जोडली आहेत. सक्षम केल्यावर, SNI-फिल्टरिंग मिडलबॉक्सेसना फसवण्यासाठी वास्तविक हँडशेकपूर्वी व्हाइटलिस्ट केलेले
SNI असलेले बनावट ClientHello पाठवले जाते. Linux आणि macOS वर `CAP_NET_RAW` + `CAP_NET_ADMIN` किंवा रूट आणि
Windows वर प्रशासक विशेषाधिकार आवश्यक आहेत (ARM64 ला समर्थन नाही). IP-लिटरल सर्व्हर नावे नाकारली जातात.

#### 1.14.0-alpha.12

* पत्ता प्रकार कॉन्फिगर केलेला नसताना fake-ip DNS सर्व्हरने SUCCESS परत करावे हे दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.13.8

* naiveproxy v147.0.7727.49-1 वर अद्यतनित करा
* पत्ता प्रकार कॉन्फिगर केलेला नसताना fake-ip DNS सर्व्हरने SUCCESS परत करावे हे दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.11

* ऑप्टिमिस्टिक DNS कॅश जोडा **1**
* NaiveProxy 147.0.7727.49 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

**1**:

ऑप्टिमिस्टिक DNS कॅश कालबाह्य झालेला कॅश प्रतिसाद त्वरित परत करतो आणि पार्श्वभूमीत तो रिफ्रेश करतो,
ज्यामुळे पुनरावृत्ती होणाऱ्या क्वेरींसाठी टेल लेटन्सी कमी होते. DNS पर्यायांमधील [`optimistic`](/configuration/dns/#optimistic)
द्वारे सक्षम केले जाते आणि नवीन [`store_dns`](/configuration/experimental/cache-file/#store_dns) कॅश फाइल पर्यायाद्वारे
रीस्टार्ट दरम्यान जतन ठेवता येते. DNS नियम ॲक्शन आणि `resolve` रूट नियम ॲक्शनवर प्रति-क्वेरी
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) फील्ड देखील उपलब्ध आहे.

यामुळे `independent_cache` DNS पर्याय आणि `store_rdrc` कॅश फाइल पर्याय (`store_dns` ने बदललेला) कालबाह्य होतात;
दोन्ही sing-box 1.16.0 मध्ये काढून टाकले जातील.
[स्थलांतर](/migration/#स्वतंत्र-dns-कॅश-स्थलांतरित-करा-migrate-independent-dns-cache) पहा.

#### 1.14.0-alpha.10

* `evaluate` DNS नियम ॲक्शन आणि प्रतिसाद जुळणी फील्ड जोडा **1**
* `ip_version` आणि `query_type` आता अंतर्गत DNS लूकअपवर देखील लागू होतात **2**
* `package_name_regex` रूट, DNS आणि हेडलेस नियम आयटम जोडा **3**
* cloudflared इनबाउंड जोडा **4**
* दुरुस्त्या आणि सुधारणा

**1**:

प्रतिसाद जुळणी फील्ड
([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns),
आणि [`response_extra`](/configuration/dns/rule/#response_extra))
मूल्यांकन केलेल्या DNS प्रतिसादाशी जुळतात. ती नवीन [`match_response`](/configuration/dns/rule/#match_response)
फील्डद्वारे नियंत्रित केली जातात आणि आधीच्या [`evaluate`](/configuration/dns/rule_action/#evaluate)
DNS नियम ॲक्शनद्वारे भरली जातात; मूल्यांकन केलेला प्रतिसाद [`respond`](/configuration/dns/rule_action/#respond)
ॲक्शनद्वारे थेट परत देखील केला जाऊ शकतो.

यामुळे DNS नियमांमधील लेगसी ॲड्रेस फिल्टर फील्ड (`match_response` शिवाय `ip_cidr`, `ip_is_private`),
लेगसी `strategy` DNS नियम ॲक्शन पर्याय आणि लेगसी `rule_set_ip_cidr_accept_empty` DNS नियम आयटम कालबाह्य होतात;
हे तिन्ही sing-box 1.16.0 मध्ये काढून टाकले जातील.
[स्थलांतर](/migration/#ॲड्रेस-फिल्टर-फील्ड-प्रतिसाद-जुळणीमध्ये-स्थलांतरित-करा-migrate-address-filter-fields-to-response-matching) पहा.

**2**:

DNS नियमांमधील `ip_version` आणि `query_type`, तसेच संदर्भित नियम संचांमधील `query_type`, आता प्रत्येक
DNS नियम मूल्यांकनावर लागू होतात, ज्यामध्ये विशिष्ट DNS सर्व्हरला लक्ष्य न करणाऱ्या अंतर्गत डोमेन रिझोल्यूशनमधील
जुळण्यांचा समावेश आहे (उदाहरणार्थ `server` सेट नसलेली `resolve` रूट नियम ॲक्शन). एकाच DNS कॉन्फिगरेशनमध्ये
या फील्डना **1** मध्ये कालबाह्य झालेल्या कोणत्याही लेगसी DNS फील्डसह एकत्रित करण्यास आता समर्थन नाही आणि
स्टार्टअपवेळी ते नाकारले जाते.
[स्थलांतर](/migration/#dns-नियमांमध्ये-ip_version-आणि-query_type-च्या-वर्तनातील-बदल-ip_version-and-query_type-behavior-changes-in-dns-rules) पहा.

**3**:

[रूट नियम](/configuration/route/rule/#package_name_regex),
[DNS नियम](/configuration/dns/rule/#package_name_regex) आणि
[हेडलेस नियम](/configuration/rule-set/headless-rule/#package_name_regex) पहा.

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) पहा.

#### 1.13.7

* दुरुस्त्या आणि सुधारणा

#### 1.13.6

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.8

* Hysteria2 साठी BBR प्रोफाइल आणि हॉप इंटरव्हल रँडमायझेशन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/#bbr_profile) आणि [Hysteria2 आउटबाउंड](/configuration/outbound/hysteria2/#bbr_profile) पहा.

#### 1.13.5

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.7

* दुरुस्त्या आणि सुधारणा

#### 1.13.4

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.4

* ACME समर्थन प्रमाणपत्र प्रदाता प्रणालीमध्ये पुनर्रचित करा **1**
* Cloudflare Origin CA प्रमाणपत्र प्रदाता जोडा **2**
* Tailscale प्रमाणपत्र प्रदाता जोडा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

[प्रमाणपत्र प्रदाता](/configuration/shared/certificate-provider/) आणि [स्थलांतर](/migration/#इनलाइन-acme-प्रमाणपत्र-प्रदात्यामध्ये-स्थलांतरित-करा-migrate-inline-acme-to-certificate-provider) पहा.

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) पहा.

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) पहा.

#### 1.13.3

* रिलीझमध्ये OpenWrt आणि Alpine APK पॅकेजेस जोडा **1**
* macOS 10.13 High Sierra वर बॅकपोर्ट करा **2**
* OCM सेवा: Responses API साठी WebSocket समर्थन जोडा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

`openwrt` उपसर्ग वापरणाऱ्या OpenWrt APK पासून वेगळे ओळखण्यासाठी Alpine APK फाइलमध्ये फाइलनावात `linux` वापरले जाते:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

लेगसी macOS बायनरी (`-legacy-macos-10.13` प्रत्ययासह) आता macOS 10.13 High Sierra ला समर्थन देतात,
ज्या [SagerNet/go](https://github.com/SagerNet/go) मधील पॅचसह Go 1.25 वापरून तयार केल्या आहेत.

**3**:

[OCM](/configuration/service/ocm) पहा.

#### 1.12.24

* दुरुस्त्या आणि सुधारणा

#### 1.14.0-alpha.2

* रिलीझमध्ये OpenWrt आणि Alpine APK पॅकेजेस जोडा **1**
* macOS 10.13 High Sierra वर बॅकपोर्ट करा **2**
* OCM सेवा: Responses API साठी WebSocket समर्थन जोडा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

`openwrt` उपसर्ग वापरणाऱ्या OpenWrt APK पासून वेगळे ओळखण्यासाठी Alpine APK फाइलमध्ये फाइलनावात `linux` वापरले जाते:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

लेगसी macOS बायनरी (`-legacy-macos-10.13` प्रत्ययासह) आता macOS 10.13 High Sierra ला समर्थन देतात,
ज्या [SagerNet/go](https://github.com/SagerNet/go) मधील पॅचसह Go 1.25 वापरून तयार केल्या आहेत.

**3**:

[OCM](/configuration/service/ocm) पहा.

#### 1.14.0-alpha.1

* `source_mac_address` आणि `source_hostname` नियम आयटम जोडा **1**
* `include_mac_address` आणि `exclude_mac_address` TUN पर्याय जोडा **2**
* NaiveProxy 145.0.7632.159 वर अद्यतनित करा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

नेबर रिझोल्यूशनद्वारे MAC पत्ता आणि होस्टनावानुसार LAN उपकरणे जुळवण्यासाठी नवीन नियम आयटम.
Linux, macOS वर किंवा Android आणि macOS वरील ग्राफिकल क्लायंटमध्ये समर्थित.

[रूट नियम](/configuration/route/rule/#source_mac_address), [DNS नियम](/configuration/dns/rule/#source_mac_address) आणि [नेबर रिझोल्यूशन](/configuration/shared/neighbor/) पहा.

**2**:

MAC पत्त्यानुसार डिव्हाइसना TUN रूटिंगमधून मर्यादित करा किंवा वगळा.
फक्त `auto_route` आणि `auto_redirect` सक्षम असलेल्या Linux वर समर्थित.

[TUN](/configuration/inbound/tun/#include_mac_address) पहा.

**3**:

हे NaiveProxy कडून अधिकृत अद्यतन नाही. त्याऐवजी, हे Project S द्वारे राखलेले Chromium कोडबेस अद्यतन आहे.

#### 1.13.2

* दुरुस्त्या आणि सुधारणा

#### 1.13.1

* दुरुस्त्या आणि सुधारणा

#### 1.12.14

* बॅकपोर्ट दुरुस्त्या

#### 1.13.0

1.12 नंतरचे महत्त्वाचे बदल:

* NaiveProxy आउटबाउंड जोडा **1**
* `auto_redirect` साठी प्री-मॅच समर्थन जोडा **2**
* `auto_redirect` सुधारा **3**
* Chrome Root Store प्रमाणपत्र पर्याय जोडा **4**
* ACME DNS-01 चॅलेंज प्रदात्यांसाठी नवीन पर्याय जोडा **5**
* Linux आणि Windows साठी Wi-Fi स्थिती समर्थन जोडा **6**
* TLS पर्यायांसाठी कर्व्ह प्राधान्ये, पिन केलेली सार्वजनिक की SHA256, mTLS आणि ECH `query_server_name` जोडा **7**
* kTLS समर्थन जोडा **8**
* ICMP इको (ping) प्रॉक्सी समर्थन जोडा **9**
* `interface_address`, `network_interface_address` आणि `default_interface_address` नियम आयटम जोडा **10**
* `preferred_by` रूट नियम आयटम जोडा **11**
* `local` DNS सर्व्हर सुधारा **12**
* लिसन आणि डायल फील्डसाठी `disable_tcp_keep_alive`, `tcp_keep_alive` आणि `tcp_keep_alive_interval` पर्याय जोडा **13**
* डायल फील्डसाठी `bind_address_no_port` पर्याय जोडा **14**
* Tailscale एंडपॉइंटसाठी सिस्टम इंटरफेस, रिले सर्व्हर आणि ॲडव्हर्टाइज टॅग पर्याय जोडा **15**
* Claude Code Multiplexer सेवा जोडा **16**
* OpenAI Codex Multiplexer सेवा जोडा **17**
* Apple/Android: GUI पुनर्रचित करा
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) द्वारे कॉन्फिगरेशन शेअर करण्याचे समर्थन जोडा
* Android: Xposed द्वारे VPN शोध टाळण्याचे समर्थन जोडा
* go1.23 साठी समर्थन बंद करा **18**
* Android 5.0 साठी समर्थन बंद करा **19**
* uTLS v1.8.2 वर अद्यतनित करा **20**
* quic-go v0.59.0 वर अद्यतनित करा
* gVisor v20250811 वर अद्यतनित करा
* Tailscale v1.92.4 वर अद्यतनित करा

**1**:

NaiveProxy आउटबाउंड आता QUIC, ECH, UDP over TCP आणि कॉन्फिगर करण्यायोग्य QUIC कंजेशन कंट्रोलला समर्थन देतो.

फक्त Apple प्लॅटफॉर्म, Android, Windows आणि काही Linux आर्किटेक्चरवर उपलब्ध.
प्रत्येक Windows रिलीझमध्ये `libcronet.dll` समाविष्ट आहे —
ही फाइल `sing-box.exe` असलेल्याच डिरेक्टरीमध्ये किंवा `PATH` मध्ये सूचीबद्ध डिरेक्टरीमध्ये असल्याची खात्री करा.

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/) पहा.

**2**:

`auto_redirect` आता तुम्हाला रूटिंग नियमांवर आधारित कनेक्शनसाठी sing-box बायपास करण्याची परवानगी देते.

या वैशिष्ट्याला समर्थन देण्यासाठी नवीन नियम ॲक्शन `bypass` सादर केली आहे. प्री-मॅच दरम्यान जुळल्यास, कनेक्शन sing-box बायपास करून थेट कनेक्ट होईल.

या वैशिष्ट्यासाठी `auto_redirect` सक्षम असलेले Linux आवश्यक आहे.

[प्री-मॅच](/configuration/shared/pre-match/) आणि [नियम ॲक्शन](/configuration/route/rule_action/#bypass) पहा.

**3**:

सुसंगततेच्या समस्या दुरुस्त करण्यासाठी `auto_redirect` आता डिफॉल्टनुसार MPTCP कनेक्शन नाकारते.
तुम्ही नवीन `exclude_mptcp` पर्यायाद्वारे ते sing-box बायपास करण्यासाठी बदलू शकता.

सिस्टम डिफॉल्ट नियमांनंतर (32766: main, 32767: default) तपासला जाणारा फॉलबॅक iproute2 नियम जोडते,
ज्यामुळे सिस्टम टेबलमध्ये कोणताही रूट न सापडल्यास ट्रॅफिक sing-box टेबलकडे रूट केले जाईल याची खात्री होते.
नियम निर्देशांक `auto_redirect_iproute2_fallback_rule_index` द्वारे सानुकूलित करता येतो (डिफॉल्ट: 32768).

[TUN](/configuration/inbound/tun/#exclude_mptcp) पहा.

**4**:

`mozilla` सोबत नवीन प्रमाणपत्र स्टोअर पर्याय म्हणून `chrome` जोडते.
दोन्ही स्टोअर चीन-आधारित CA प्रमाणपत्रे फिल्टर करून काढून टाकतात.

[प्रमाणपत्र](/configuration/certificate/#store) पहा.

**5**:

[DNS-01 चॅलेंज](/configuration/shared/dns01_challenge/) पहा.

**6**:

`wifi_ssid` आणि `wifi_bssid` वर आधारित रूटिंग नियम सक्षम करण्यासाठी sing-box आता Linux आणि Windows वर Wi-Fi स्थितीचे निरीक्षण करू शकते.

[Wi-Fi स्थिती](/configuration/shared/wifi-state/) पहा.

**7**:

[TLS](/configuration/shared/tls/) पहा.

**8**:

TLS इनबाउंडसाठी `kernel_tx` आणि `kernel_rx` पर्याय जोडते.
TLS 1.3 सह Linux 5.1+ वर `splice(2)` द्वारे कर्नल-स्तरीय TLS ऑफलोडिंग सक्षम करते.

[TLS](/configuration/shared/tls/) पहा.

**9**:

sing-box आता ICMP इको (ping) विनंत्या प्रॉक्सी करू शकते.
रूट नियमांसाठी नवीन `icmp` नेटवर्क प्रकार उपलब्ध आहे.
TUN, WireGuard आणि Tailscale इनबाउंडपासून Direct, WireGuard आणि Tailscale आउटबाउंडपर्यंत समर्थित.
`reject` ॲक्शन देखील ICMP इको विनंत्यांना उत्तर देऊ शकते.

**10**:

इंटरफेस IP पत्त्यांवर आधारित जुळणीसाठी नवीन नियम आयटम, जे रूट नियम, DNS नियम आणि नियम संचांमध्ये उपलब्ध आहेत.

**11**:

आउटबाउंडच्या पसंतीच्या रूटशी जुळते.
Tailscale साठी: MagicDNS डोमेन आणि पीअर्सचे परवानगी असलेले IP. WireGuard साठी: पीअर्सचे परवानगी असलेले IP.

**12**:

`local` DNS सर्व्हर आता प्लॅटफॉर्म-नेटिव्ह रिझोल्यूशन वापरतो:
Apple प्लॅटफॉर्मवर `getaddrinfo`/libresolv, Linux वर systemd-resolved DBus.
बाहेर पडण्यासाठी नवीन `prefer_go` पर्याय उपलब्ध आहे.

[स्थानिक DNS](/configuration/dns/server/local/) पहा.

**13**:

डिफॉल्ट TCP कीप-अलाइव्ह प्रारंभिक कालावधी 10 मिनिटांवरून 5 मिनिटे अद्यतनित केला गेला आहे.

[डायल फील्ड](/configuration/shared/dial/#tcp_keep_alive) पहा.

**14**:

स्रोत पत्त्याशी स्पष्टपणे बाइंड करताना Linux सॉकेट पर्याय `IP_BIND_ADDRESS_NO_PORT` चे समर्थन जोडते.

हे एकाधिक कनेक्शनसाठी समान स्रोत पोर्टचा पुनर्वापर करण्याची परवानगी देते, ज्यामुळे उच्च-समवर्ती प्रॉक्सी परिस्थितींसाठी स्केलेबिलिटी सुधारते.

[डायल फील्ड](/configuration/shared/dial/#bind_address_no_port) पहा.

**15**:

Tailscale एंडपॉइंट आता थेट ट्रॅफिक हाताळण्यासाठी सिस्टम TUN इंटरफेस तयार करू शकतो.
येणाऱ्या रिले कनेक्शनसाठी नवीन `relay_server_port` आणि `relay_server_static_endpoints` पर्याय.
ACL टॅग जाहिरातीसाठी नवीन `advertise_tags` पर्याय.

[Tailscale एंडपॉइंट](/configuration/endpoint/tailscale/) पहा.

**16**:

CCM (Claude Code Multiplexer) सेवा तुम्हाला सानुकूल टोकनद्वारे तुमच्या स्थानिक Claude Code सदस्यतेत दूरस्थपणे प्रवेश करण्याची परवानगी देते, ज्यामुळे रिमोट क्लायंटवर OAuth प्रमाणीकरणाची आवश्यकता नाहीशी होते.

[CCM](/configuration/service/ccm) पहा.

**17**:

[OCM](/configuration/service/ocm) पहा.

**18**:

देखभालीच्या अडचणींमुळे, sing-box 1.13.0 संकलित करण्यासाठी किमान Go 1.24 आवश्यक आहे.

**19**:

देखभालीच्या अडचणींमुळे, sing-box 1.13.0 ही Android 5.0 ला समर्थन देणारी शेवटची आवृत्ती असेल,
आणि फक्त स्वतंत्र लेगसी बिल्डद्वारे (`-legacy-android-5` प्रत्ययासह).

स्टँडअलोन बायनरीसाठी, किमान Android आवृत्ती Android 6.0 वर वाढवली गेली आहे,
कारण Termux ला Android 7.0 किंवा नंतरची आवृत्ती आवश्यक आहे.

**20**:

हे अद्यतन Chrome 120+ फिंगरप्रिंटसाठी गहाळ पॅडिंग एक्स्टेंशन दुरुस्त करते.

तसेच, uTLS फिंगरप्रिंटिंग त्रुटींबद्दल चेतावणीसह दस्तऐवजीकरण अद्यतनित केले गेले आहे.
मूलभूत आर्किटेक्चरल मर्यादांमुळे सेन्सॉरशिप टाळण्यासाठी uTLS ची शिफारस केली जात नाही;
TLS फिंगरप्रिंट प्रतिकारासाठी त्याऐवजी NaiveProxy वापरा.

#### 1.12.23

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-rc.5

* NaiveProxy आउटबाउंडसाठी `mipsle`, `mips64le`, `riscv64` आणि `loong64` समर्थन जोडा

#### 1.12.22

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-rc.3

* दुरुस्त्या आणि सुधारणा

#### 1.12.21

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-rc.2

* दुरुस्त्या आणि सुधारणा

#### 1.12.20

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-rc.1

* दुरुस्त्या आणि सुधारणा

#### 1.12.19

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-beta.8

* `auto_redirect` साठी फॉलबॅक रूटिंग नियम जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

सिस्टम डिफॉल्ट नियमांनंतर (32766: main, 32767: default) तपासला जाणारा फॉलबॅक iproute2 नियम जोडते,
ज्यामुळे सिस्टम टेबलमध्ये कोणताही रूट न सापडल्यास ट्रॅफिक sing-box टेबलकडे रूट केले जाईल याची खात्री होते.

नियम निर्देशांक `auto_redirect_iproute2_fallback_rule_index` द्वारे सानुकूलित करता येतो (डिफॉल्ट: 32768).

#### 1.12.18

* `auto_redirect` साठी फॉलबॅक रूटिंग नियम जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

सिस्टम डिफॉल्ट नियमांनंतर (32766: main, 32767: default) तपासला जाणारा फॉलबॅक iproute2 नियम जोडते,
ज्यामुळे सिस्टम टेबलमध्ये कोणताही रूट न सापडल्यास ट्रॅफिक sing-box टेबलकडे रूट केले जाईल याची खात्री होते.

नियम निर्देशांक `auto_redirect_iproute2_fallback_rule_index` द्वारे सानुकूलित करता येतो (डिफॉल्ट: 32768).

#### 1.13.0-beta.6

* uTLS v1.8.2 वर अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

हे अद्यतन Chrome 120+ फिंगरप्रिंटसाठी गहाळ पॅडिंग एक्स्टेंशन दुरुस्त करते.

तसेच, uTLS फिंगरप्रिंटिंग त्रुटींबद्दल चेतावणीसह दस्तऐवजीकरण अद्यतनित केले गेले आहे.
मूलभूत आर्किटेक्चरल मर्यादांमुळे सेन्सॉरशिप टाळण्यासाठी uTLS ची शिफारस केली जात नाही;
TLS फिंगरप्रिंट प्रतिकारासाठी त्याऐवजी NaiveProxy वापरा.

#### 1.12.17

* uTLS v1.8.2 वर अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

हे अद्यतन Chrome 120+ फिंगरप्रिंटसाठी गहाळ पॅडिंग एक्स्टेंशन दुरुस्त करते.

तसेच, uTLS फिंगरप्रिंटिंग त्रुटींबद्दल चेतावणीसह दस्तऐवजीकरण अद्यतनित केले गेले आहे.
मूलभूत आर्किटेक्चरल मर्यादांमुळे सेन्सॉरशिप टाळण्यासाठी uTLS ची शिफारस केली जात नाही;
TLS फिंगरप्रिंट प्रतिकारासाठी त्याऐवजी NaiveProxy वापरा.

#### 1.13.0-beta.5

* दुरुस्त्या आणि सुधारणा

#### 1.12.16

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) द्वारे कॉन्फिगरेशन शेअर करण्याचे समर्थन जोडा
* Android: Xposed द्वारे VPN शोध टाळण्याचे समर्थन जोडा
* quic-go v0.59.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.13.0-beta.2

* डायल फील्डसाठी `bind_address_no_port` पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

स्रोत पत्त्याशी स्पष्टपणे बाइंड करताना Linux सॉकेट पर्याय `IP_BIND_ADDRESS_NO_PORT` चे समर्थन जोडते.

हे एकाधिक कनेक्शनसाठी समान स्रोत पोर्टचा पुनर्वापर करण्याची परवानगी देते, ज्यामुळे उच्च-समवर्ती प्रॉक्सी परिस्थितींसाठी स्केलेबिलिटी सुधारते.

[डायल फील्ड](/configuration/shared/dial/#bind_address_no_port) पहा.

#### 1.13.0-beta.1

* Tailscale एंडपॉइंटसाठी सिस्टम इंटरफेस समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

Tailscale एंडपॉइंट आता थेट ट्रॅफिक हाताळण्यासाठी सिस्टम TUN इंटरफेस तयार करू शकतो.

[Tailscale एंडपॉइंट](/configuration/endpoint/tailscale/#system_interface) पहा.

#### 1.12.15

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.36

* quic-go v0.57.1 वर डाउनग्रेड करा
* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.35

* `auto_redirect` साठी प्री-मॅच समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

`auto_redirect` आता तुम्हाला रूटिंग नियमांवर आधारित कनेक्शनसाठी sing-box बायपास करण्याची परवानगी देते.

या वैशिष्ट्याला समर्थन देण्यासाठी नवीन नियम ॲक्शन `bypass` सादर केली आहे. प्री-मॅच दरम्यान जुळल्यास, कनेक्शन sing-box बायपास करून थेट कनेक्ट होईल.

या वैशिष्ट्यासाठी `auto_redirect` सक्षम असलेले Linux आवश्यक आहे.

[प्री-मॅच](/configuration/shared/pre-match/) आणि [नियम ॲक्शन](/configuration/route/rule_action/#bypass) पहा.

#### 1.13.0-alpha.34

* Chrome Root Store प्रमाणपत्र पर्याय जोडा **1**
* ACME DNS-01 चॅलेंज प्रदात्यांसाठी नवीन पर्याय जोडा **2**
* Linux आणि Windows साठी Wi-Fi स्थिती समर्थन जोडा **3**
* naiveproxy 143.0.7499.109 वर अद्यतनित करा
* quic-go v0.58.0 वर अद्यतनित करा
* tailscale v1.92.4 वर अद्यतनित करा
* go1.23 साठी समर्थन बंद करा **4**
* Android 5.0 साठी समर्थन बंद करा **5**

**1**:

`mozilla` सोबत नवीन प्रमाणपत्र स्टोअर पर्याय म्हणून `chrome` जोडते.
दोन्ही स्टोअर चीन-आधारित CA प्रमाणपत्रे फिल्टर करून काढून टाकतात.

[प्रमाणपत्र](/configuration/certificate/#store) पहा.

**2**:

[DNS-01 चॅलेंज](/configuration/shared/dns01_challenge/) पहा.

**3**:

`wifi_ssid` आणि `wifi_bssid` वर आधारित रूटिंग नियम सक्षम करण्यासाठी sing-box आता Linux आणि Windows वर Wi-Fi स्थितीचे निरीक्षण करू शकते.

[Wi-Fi स्थिती](/configuration/shared/wifi-state/) पहा.

**4**:

देखभालीच्या अडचणींमुळे, sing-box 1.13.0 संकलित करण्यासाठी किमान Go 1.24 आवश्यक आहे.

**5**:

देखभालीच्या अडचणींमुळे, sing-box 1.13.0 ही Android 5.0 ला समर्थन देणारी शेवटची आवृत्ती असेल,
आणि फक्त स्वतंत्र लेगसी बिल्डद्वारे (`-legacy-android-5` प्रत्ययासह).

स्टँडअलोन बायनरीसाठी, किमान Android आवृत्ती Android 6.0 वर वाढवली गेली आहे,
कारण Termux ला Android 7.0 किंवा नंतरची आवृत्ती आवश्यक आहे.

#### 1.12.14

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.33

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.32

* NaiveProxy आउटबाउंडसाठी `certificate_public_key_sha256` पर्याय काढून टाका **1**
* दुरुस्त्या आणि सुधारणा

**1**:

स्वयं-स्वाक्षरीकृत प्रमाणपत्रे ट्रॅफिक वर्तन लक्षणीयरीत्या बदलतात, ज्यामुळे ट्रॅफिक विश्लेषणाला प्रतिकार करण्याचा NaiveProxy च्या डिझाइनचा उद्देशच नष्ट होतो.
या कारणास्तव, आणि देखभाल खर्चामुळे, स्वयं-स्वाक्षरीकृत प्रमाणपत्रांचा वापर सुलभ करण्यासाठी डिझाइन केलेल्या `certificate_public_key_sha256` ला समर्थन सुरू ठेवण्याचे कोणतेही कारण नाही.

#### 1.13.0-alpha.31

* NaiveProxy आउटबाउंडसाठी QUIC समर्थन जोडा **1**
* NaiveProxy साठी QUIC कंजेशन कंट्रोल पर्याय जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

NaiveProxy आउटबाउंड आता QUIC ला समर्थन देतो.

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/#quic) पहा.

**2**:

NaiveProxy इनबाउंड आणि आउटबाउंड आता BBR आणि BBRv2 सह कॉन्फिगर करण्यायोग्य QUIC कंजेशन कंट्रोल अल्गोरिदमना समर्थन देतात.

[NaiveProxy इनबाउंड](/configuration/inbound/naive/#quic_congestion_control) आणि [NaiveProxy आउटबाउंड](/configuration/outbound/naive/#quic_congestion_control) पहा.

#### 1.13.0-alpha.30

* NaiveProxy आउटबाउंडसाठी ECH समर्थन जोडा **1**
* `tls.ech.query_server_name` पर्याय जोडा **2**
* Windows वर NaiveProxy आउटबाउंड दुरुस्त करा **3**
* OpenAI Codex Multiplexer सेवा जोडा **4**
* दुरुस्त्या आणि सुधारणा

**1**:

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/#tls) पहा.

**2**:

[TLS](/configuration/shared/tls/#query_server_name) पहा.

**3**:

प्रत्येक Windows रिलीझमध्ये आता `libcronet.dll` समाविष्ट आहे.
ही फाइल `sing-box.exe` असलेल्याच डिरेक्टरीमध्ये किंवा `PATH` मध्ये सूचीबद्ध डिरेक्टरीमध्ये असल्याची खात्री करा.

**4**:

[OCM](/configuration/service/ocm) पहा.

#### 1.13.0-alpha.29

* naiveproxy आउटबाउंडसाठी UDP over TCP समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/#udp_over_tcp) पहा.

#### 1.13.0-alpha.28

* naiveproxy आउटबाउंड जोडा **1**
* डायल फील्डसाठी `disable_tcp_keep_alive`, `tcp_keep_alive` आणि `tcp_keep_alive_interval` पर्याय जोडा **2**
* डिफॉल्ट TCP कीप-अलाइव्ह प्रारंभिक कालावधी 10 मिनिटांवरून 5 मिनिटे अद्यतनित करा
* quic-go v0.57.1 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

**1**:

फक्त Apple प्लॅटफॉर्म, Android, Windows आणि काही Linux आर्किटेक्चरवर उपलब्ध.

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/) पहा.

**2**:

[डायल फील्ड](/configuration/shared/dial/#tcp_keep_alive) पहा.

* __दुर्दैवाने, गैर-तांत्रिक कारणांमुळे, आम्ही सध्या macOS क्लायंटच्या स्टँडअलोन आवृत्तीचे नोटरायझेशन करण्यास असमर्थ आहोत:
सिस्टम एक्स्टेंशनना कार्य करण्यासाठी स्वाक्षरी आवश्यक असल्यामुळे, आम्हाला त्याचे रिलीझ तात्पुरते थांबवावे लागले आहे.__

__आम्ही App Store रिलीझ समस्या दुरुस्त करून नवीन स्टँडअलोन डेस्कटॉप क्लायंट लाँच करण्याची योजना आखत आहोत, परंतु तोपर्यंत,
फक्त TestFlight वरील क्लायंट उपलब्ध असतील (जोवर तुमच्याकडे Apple Developer Program नाही आणि तुम्ही सोर्स कोडमधून संकलित करत नाही).__


#### 1.12.13

* naive इनबाउंड दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

__दुर्दैवाने, गैर-तांत्रिक कारणांमुळे, आम्ही सध्या macOS क्लायंटच्या स्टँडअलोन आवृत्तीचे नोटरायझेशन करण्यास असमर्थ आहोत:
सिस्टम एक्स्टेंशनना कार्य करण्यासाठी स्वाक्षरी आवश्यक असल्यामुळे, आम्हाला त्याचे रिलीझ तात्पुरते थांबवावे लागले आहे.__

__आम्ही App Store रिलीझ समस्या दुरुस्त करून नवीन स्टँडअलोन डेस्कटॉप क्लायंट लाँच करण्याची योजना आखत आहोत, परंतु तोपर्यंत,
फक्त TestFlight वरील क्लायंट उपलब्ध असतील (जोवर तुमच्याकडे Apple Developer Program नाही आणि तुम्ही सोर्स कोडमधून संकलित करत नाही).__

#### 1.12.12

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.26

* quic-go v0.55.0 वर अद्यतनित करा
* hysteria2 मधील मेमरी लीक दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.12.11

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.24

* Claude Code Multiplexer सेवा जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

CCM (Claude Code Multiplexer) सेवा तुम्हाला सानुकूल टोकनद्वारे तुमच्या स्थानिक Claude Code सदस्यतेत दूरस्थपणे प्रवेश करण्याची परवानगी देते, ज्यामुळे रिमोट क्लायंटवर OAuth प्रमाणीकरणाची आवश्यकता नाहीशी होते.

[CCM](/configuration/service/ccm) पहा.

#### 1.13.0-alpha.23

* MPTCP सह सुसंगतता दुरुस्त करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

सुसंगततेच्या समस्या दुरुस्त करण्यासाठी `auto_redirect` आता डिफॉल्टनुसार MPTCP कनेक्शन नाकारते,
परंतु तुम्ही नवीन `exclude_mptcp` पर्यायाद्वारे ते sing-box बायपास करण्यासाठी बदलू शकता.

[TUN](/configuration/inbound/tun/#exclude_mptcp) पहा.

#### 1.13.0-alpha.22

* uTLS v1.8.1 वर अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

हे अद्यतन एक गंभीर समस्या दुरुस्त करते ज्यामुळे अनुकरण केलेले Chrome फिंगरप्रिंट शोधले जाऊ शकत होते,
पहा <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* uTLS v1.8.1 वर अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

हे अद्यतन एक गंभीर समस्या दुरुस्त करते ज्यामुळे अनुकरण केलेले Chrome फिंगरप्रिंट शोधले जाऊ शकत होते,
पहा <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* क्लायंट पर्यायांमध्ये गहाळ mTLS समर्थन दुरुस्त करा **1**
* दुरुस्त्या आणि सुधारणा

[TLS](/configuration/shared/tls/) पहा.

#### 1.12.9

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.16

* TLS पर्यायांसाठी कर्व्ह प्राधान्ये, पिन केलेली सार्वजनिक की SHA256 आणि mTLS जोडा **1**
* दुरुस्त्या आणि सुधारणा

[TLS](/configuration/shared/tls/) पहा.

#### 1.13.0-alpha.15

* quic-go v0.54.0 वर अद्यतनित करा
* gVisor v20250811 वर अद्यतनित करा
* Tailscale v1.86.5 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.12.8

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.11

* दुरुस्त्या आणि सुधारणा

#### 1.12.5

* दुरुस्त्या आणि सुधारणा

#### 1.13.0-alpha.10

* kTLS समर्थन सुधारा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

kTLS आता uTLS व्यतिरिक्त सानुकूल TLS अंमलबजावण्यांशी सुसंगत आहे.

#### 1.12.4

* दुरुस्त्या आणि सुधारणा

#### 1.12.3

* दुरुस्त्या आणि सुधारणा

#### 1.12.2

* दुरुस्त्या आणि सुधारणा

#### 1.12.1

* दुरुस्त्या आणि सुधारणा

#### 1.12.0

* DNS सर्व्हरची पुनर्रचना करा **1**
* डोमेन रिझॉल्व्हरचे पर्याय जोडा **2**
* रूट पर्याय आणि आउटबाउंड TLS पर्यायांमध्ये TLS फ्रॅगमेंटेशन आणि रेकॉर्ड फ्रॅगमेंटेशनचे समर्थन जोडा **3**
* प्रमाणपत्रांचे पर्याय जोडा **4**
* Tailscale एंडपॉइंट आणि DNS सर्व्हर जोडा **5**
* go1.22 साठी समर्थन बंद करा **6**
* AnyTLS प्रोटोकॉल जोडा **7**
* मानक लायब्ररीतील ECH अंमलबजावणीवर स्थलांतर करा **8**
* NTP स्निफर जोडा **9**
* ShadowTLS इनबाउंडसाठी वाइल्डकार्ड SNI समर्थन जोडा **10**
* `auto_redirect` सुधारा **11**
* लिसनरसाठी नियंत्रण पर्याय जोडा **12**
* DERP सेवा जोडा **13**
* Resolved सेवा आणि DNS सर्व्हर जोडा **14**
* SSM API सेवा जोडा **15**
* tun साठी लूपबॅक पत्त्याचे समर्थन जोडा **16**
* Apple प्लॅटफॉर्मवर tun ची कामगिरी सुधारा **17**
* quic-go v0.52.0 वर अद्यतनित करा
* gVisor 20250319.0 वर अद्यतनित करा
* स्टोअरमधील ग्राफिकल क्लायंटच्या स्थितीची माहिती अद्यतनित करा **18**

**1**:

कामगिरी सुधारण्यासाठी आणि वाढता भार हाताळता यावा यासाठी DNS सर्व्हरची पुनर्रचना केली आहे.

[DNS सर्व्हर](/configuration/dns/server/) पहा.

स्थलांतरासाठी [नवीन DNS सर्व्हर फॉरमॅटवर स्थलांतर करा](/migration/#नवीन-dns-सर्व्हर-फॉरमॅटमध्ये-स्थलांतरित-करा-migrate-to-new-dns-server-formats) पहा.

sing-box 1.14.0 मध्ये जुन्या फॉरमॅटचे समर्थन काढून टाकले जाईल.

**2**:

जुने `outbound` DNS नियम कालबाह्य झाले आहेत. त्यांच्या जागी नवीन `domain_resolver` पर्याय वापरता येतो.

[डायल फील्ड](/configuration/shared/dial/#domain_resolver) आणि [रूट](/configuration/route/#default_domain_resolver) पहा.

स्थलांतरासाठी [आउटबाउंड DNS नियम आयटम डोमेन रिझॉल्व्हरवर स्थलांतरित करा](/migration/#outbound-dns-नियम-आयटम-डोमेन-रिझॉल्व्हरमध्ये-स्थलांतरित-करा-migrate-outbound-dns-rule-items-to-domain-resolver) पहा.

**3**:

[रूट ॲक्शन](/configuration/route/rule_action/#tls_fragment) आणि [TLS](/configuration/shared/tls/) पहा.

**4**:

नवीन प्रमाणपत्र पर्यायांमुळे तुम्ही विश्वसनीय X509 CA प्रमाणपत्रांची डिफॉल्ट यादी व्यवस्थापित करू शकता.

सिस्टममधील प्रमाणपत्रांची यादी वापरताना Go ला Android वरील विश्वसनीय प्रमाणपत्रे योग्यरीत्या वाचता येत नव्हती. ही समस्या दुरुस्त केली आहे.

त्याऐवजी तुम्ही Mozilla Included List वापरू शकता किंवा स्वतः विश्वसनीय प्रमाणपत्रे जोडू शकता.

[प्रमाणपत्र](/configuration/certificate/) पहा.

**5**:

[Tailscale](/configuration/endpoint/tailscale/) पहा.

**6**:

देखभालीच्या अडचणींमुळे, sing-box 1.12.0 संकलित करण्यासाठी किमान Go 1.23 आवश्यक आहे.

Windows 7 वापरकर्त्यांसाठी लेगसी बायनरी यापुढेही Go 1.23 आणि [MetaCubeX/go](https://github.com/MetaCubeX/go) मधील पॅच वापरून संकलित केल्या जातील.

**7**:

नवीन AnyTLS प्रोटोकॉलमुळे TLS प्रॉक्सी ट्रॅफिकची ओळख पटवणारी वैशिष्ट्ये कमी होतात असा दावा आहे. यात मल्टिप्लेक्सिंगची नवीन पद्धतही आहे.

[AnyTLS इनबाउंड](/configuration/inbound/anytls/) आणि [AnyTLS आउटबाउंड](/configuration/outbound/anytls/) पहा.

**8**:

[TLS](/configuration/shared/tls) पहा.

`with_ech` बिल्ड टॅगची आता गरज नसल्यामुळे तो काढून टाकला आहे.

**9**:

[प्रोटोकॉल स्निफिंग](/configuration/route/sniff/) पहा.

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) पहा.

**11**:

`auto_redirect` आता tun आणि Docker ब्रिज नेटवर्कमधील सुसंगततेच्या समस्या दूर करते. [Tun](/configuration/inbound/tun/#auto_redirect) पहा.

**12**:

तुम्ही आता लिसन फील्डमध्ये `bind_interface`, `routing_mark` आणि `reuse_addr` सेट करू शकता.

[लिसन फील्ड](/configuration/shared/listen/) पहा.

**13**:

DERP सेवा हा [derper](https://pkg.go.dev/tailscale.com/cmd/derper) सारखा Tailscale DERP सर्व्हर आहे.

[DERP सेवा](/configuration/service/derp/) पहा.

**14**:

Resolved सेवा systemd-resolved च्या DBUS सेवेचे अनुकरण करते. ती इतर प्रोग्रामकडून (उदा. NetworkManager) DNS सेटिंग्ज घेते आणि DNS रिझोल्यूशन पुरवते.

[Resolved सेवा](/configuration/service/resolved/) आणि [Resolved DNS सर्व्हर](/configuration/dns/server/resolved/) पहा.

**15**:

SSM API सेवा हा Shadowsocks सर्व्हर व्यवस्थापित करण्यासाठीचा RESTful API सर्व्हर आहे.

[SSM API सेवा](/configuration/service/ssm-api/) पहा.

**16**:

TUN मध्ये आता SideStore च्या StosVPN ची अंमलबजावणी केली आहे.

[Tun](/configuration/inbound/tun/#loopback_address) पहा.

**17**:

आम्ही Apple प्लॅटफॉर्मवर, विशेषतः gVisor स्टॅकमध्ये, tun इनबाउंडची कामगिरी लक्षणीयरीत्या सुधारली आहे.

M4 MacBook Pro वर [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) वापरून केलेल्या चाचणीचे निकाल खाली दिले आहेत.

| आवृत्ती | स्टॅक | MTU | अपलोड | डाउनलोड |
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

App Store आणि Play Store वर आमची sing-box ॲप अद्यतनित करताना अजूनही अडचणी येत आहेत. ॲप पुन्हा लिहून तपासणीसाठी सादर करेपर्यंत ही समस्या सुटण्याची शक्यता नाही. त्यामुळे या रिलीझनंतर नवीन माहिती मिळेपर्यंत ही सूचना पुन्हा देणार नाही.

### 1.11.15

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.32

* Apple प्लॅटफॉर्मवर tun ची कामगिरी सुधारा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

आम्ही Apple प्लॅटफॉर्मवर, विशेषतः gVisor स्टॅकमध्ये, tun इनबाउंडची कामगिरी लक्षणीयरीत्या सुधारली आहे.

### 1.11.14

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.24

* `tls_fragment` आणि `tls_record_fragment` एकाच वेळी सक्षम करण्याची परवानगी द्या **1**
* TLS क्लायंट कॉन्फिगरेशनमध्येही फ्रॅगमेंटेशनचे पर्याय जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

हे फक्त डीबगिंगसाठी आहे. रेकॉर्ड फ्रॅगमेंटेशन काम करत असल्यास हा पर्याय अक्षम करण्याची शिफारस केली जाते.

[रूट ॲक्शन](/configuration/route/rule_action/#tls_fragment) पहा.

**2**:

[TLS](/configuration/shared/tls/) पहा.

#### 1.12.0-beta.23

* tun साठी लूपबॅक पत्त्याचे समर्थन जोडा **1**
* ssm-api साठी कॅशे समर्थन जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

TUN मध्ये आता SideStore च्या StosVPN ची अंमलबजावणी केली आहे.

[Tun](/configuration/inbound/tun/#loopback_address) पहा.

**2**:

[SSM API सेवा](/configuration/service/ssm-api/#cache_path) पहा.

#### 1.12.0-beta.21

* DERP सेवेसाठी गहाळ असलेला `home` पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

derper मधील `-home` फ्लॅगप्रमाणेच आता तुम्ही DERP च्या मुख्य पृष्ठावर काय दाखवायचे ते निवडू शकता.

[DERP](/configuration/service/derp/#home) पहा.

### 1.11.13

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.17

* quic-go v0.52.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.12.0-beta.15

* DERP सेवा जोडा **1**
* Resolved सेवा आणि DNS सर्व्हर जोडा **2**
* SSM API सेवा जोडा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

DERP सेवा हा [derper](https://pkg.go.dev/tailscale.com/cmd/derper) सारखा Tailscale DERP सर्व्हर आहे.

[DERP सेवा](/configuration/service/derp/) पहा.

**2**:

Resolved सेवा systemd-resolved च्या DBUS सेवेचे अनुकरण करते. ती इतर प्रोग्रामकडून (उदा. NetworkManager) DNS सेटिंग्ज घेते आणि DNS रिझोल्यूशन पुरवते.

[Resolved सेवा](/configuration/service/resolved/) आणि [Resolved DNS सर्व्हर](/configuration/dns/server/resolved/) पहा.

**3**:

SSM API सेवा हा Shadowsocks सर्व्हर व्यवस्थापित करण्यासाठीचा RESTful API सर्व्हर आहे.

[SSM API सेवा](/configuration/service/ssm-api/) पहा.

### 1.11.11

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.13

* TLS रेकॉर्ड फ्रॅगमेंटेशनसाठी रूट पर्याय जोडा **1**
* Tailscale साठी गहाळ असलेला `accept_routes` पर्याय जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

[रूट ॲक्शन](/configuration/route/rule_action/#tls_record_fragment) पहा.

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) पहा.

#### 1.12.0-beta.10

* लिसनरसाठी नियंत्रण पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

तुम्ही आता लिसन फील्डमध्ये `bind_interface`, `routing_mark` आणि `reuse_addr` सेट करू शकता.

[लिसन फील्ड](/configuration/shared/listen/) पहा.

### 1.11.10

* `block` आउटबाउंड कालबाह्य ठरवण्याचा निर्णय मागे घ्या **1**
* दुरुस्त्या आणि सुधारणा

**1**:

सिलेक्टरमध्ये `block` आउटबाउंड वापरण्याला अद्याप पर्याय नाही. त्यामुळे पर्याय उपलब्ध होईपर्यंत आम्ही `block` आउटबाउंड कालबाह्य ठरवण्याचा निर्णय तात्पुरता मागे घेतला आहे.

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.9

* quic-go v0.51.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

### 1.11.9

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.5

* दुरुस्त्या आणि सुधारणा

### 1.11.8

* `auto_redirect` सुधारा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

`auto_redirect` आता TUN आणि Docker ब्रिज नेटवर्कमधील सुसंगततेच्या समस्या दूर करते. [Tun](/configuration/inbound/tun/#auto_redirect) पहा.

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.3

* दुरुस्त्या आणि सुधारणा

### 1.11.7

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-beta.1

* दुरुस्त्या आणि सुधारणा

**1**:

`auto_redirect` आता tun आणि Docker ब्रिज नेटवर्कमधील सुसंगततेच्या समस्या दूर करते. [Tun](/configuration/inbound/tun/#auto_redirect) पहा.

### 1.11.6

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-alpha.19

* gVisor 20250319.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.12.0-alpha.18

* ShadowTLS इनबाउंडसाठी वाइल्डकार्ड SNI समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) पहा.

#### 1.12.0-alpha.17

* NTP स्निफर जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[प्रोटोकॉल स्निफिंग](/configuration/route/sniff/) पहा.

#### 1.12.0-alpha.16

* `domain_resolver` ची कार्यपद्धती बदला **1**
* दुरुस्त्या आणि सुधारणा

**1**:

फक्त एक DNS सर्व्हर कॉन्फिगर केलेला असल्यास आता `route.default_domain_resolver` किंवा `outbound.domain_resolver` सेट करणे ऐच्छिक आहे.

[डायल फील्ड](/configuration/shared/dial/#domain_resolver) पहा.

### 1.11.5

* दुरुस्त्या आणि सुधारणा

_परीक्षकाने चुकून आम्ही नियमांचे उल्लंघन केल्याचे ठरवल्यामुळे सध्या आम्हाला App Store वर sing-box ॲप अद्यतनित करता येत नाहीत (TestFlight वापरकर्त्यांवर याचा परिणाम होत नाही)._

#### 1.12.0-alpha.13

* `predefined` DNS सर्व्हर DNS नियम ॲक्शनमध्ये हलवा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[DNS नियम ॲक्शन](/configuration/dns/rule_action/#predefined) पहा.

### 1.11.4

* दुरुस्त्या आणि सुधारणा

#### 1.12.0-alpha.11

* दुरुस्त्या आणि सुधारणा

#### 1.12.0-alpha.10

* AnyTLS प्रोटोकॉल जोडा **1**
* `resolve` रूट ॲक्शन सुधारा **2**
* मानक लायब्ररीतील ECH अंमलबजावणीवर स्थलांतर करा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन AnyTLS प्रोटोकॉलमुळे TLS प्रॉक्सी ट्रॅफिकची ओळख पटवणारी वैशिष्ट्ये कमी होतात असा दावा आहे. यात मल्टिप्लेक्सिंगची नवीन पद्धतही आहे.

[AnyTLS इनबाउंड](/configuration/inbound/anytls/) आणि [AnyTLS आउटबाउंड](/configuration/outbound/anytls/) पहा.

**2**:

DNS रूट ॲक्शनप्रमाणेच `resolve` रूट ॲक्शनमध्येही आता `disable_cache` आणि इतर पर्याय वापरता येतात. [रूट ॲक्शन](/configuration/route/rule_action) पहा.

**3**:

[TLS](/configuration/shared/tls) पहा.

`with_ech` बिल्ड टॅगची आता गरज नसल्यामुळे तो काढून टाकला आहे.

#### 1.12.0-alpha.7

* Tailscale DNS सर्व्हर जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Tailscale](/configuration/dns/server/tailscale/) पहा.

#### 1.12.0-alpha.6

* Tailscale एंडपॉइंट जोडा **1**
* go1.22 साठी समर्थन बंद करा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

[Tailscale](/configuration/endpoint/tailscale/) पहा.

**2**:

देखभालीच्या अडचणींमुळे, sing-box 1.12.0 संकलित करण्यासाठी किमान Go 1.23 आवश्यक आहे.

Windows 7 वापरकर्त्यांसाठी लेगसी बायनरी यापुढेही Go 1.23 आणि [MetaCubeX/go](https://github.com/MetaCubeX/go) मधील पॅच वापरून संकलित केल्या जातील.

### 1.11.3

* दुरुस्त्या आणि सुधारणा

_सतत एकत्रीकरणाच्या प्रक्रियेतील त्रुटीमुळे चुकीच्या बायनरी प्रकाशित झाल्या होत्या. ही आवृत्ती 1.11.2 ची जागा घेते._

#### 1.12.0-alpha.5

* दुरुस्त्या आणि सुधारणा

### 1.11.1

* दुरुस्त्या आणि सुधारणा

#### 1.12.0-alpha.2

* quic-go v0.49.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.12.0-alpha.1

* DNS सर्व्हरची पुनर्रचना करा **1**
* डोमेन रिझॉल्व्हरचे पर्याय जोडा **2**
* TLS फ्रॅगमेंटेशनसाठी रूट पर्याय जोडा **3**
* प्रमाणपत्रांचे पर्याय जोडा **4**

**1**:

कामगिरी सुधारण्यासाठी आणि वाढता भार हाताळता यावा यासाठी DNS सर्व्हरची पुनर्रचना केली आहे.

[DNS सर्व्हर](/configuration/dns/server/) पहा.

स्थलांतरासाठी [नवीन DNS सर्व्हर फॉरमॅटवर स्थलांतर करा](/migration/#नवीन-dns-सर्व्हर-फॉरमॅटमध्ये-स्थलांतरित-करा-migrate-to-new-dns-server-formats) पहा.

sing-box 1.14.0 मध्ये जुन्या फॉरमॅटचे समर्थन काढून टाकले जाईल.

**2**:

जुने `outbound` DNS नियम कालबाह्य झाले आहेत. त्यांच्या जागी नवीन `domain_resolver` पर्याय वापरता येतो.

[डायल फील्ड](/configuration/shared/dial/#domain_resolver) आणि [रूट](/configuration/route/#default_domain_resolver) पहा.

स्थलांतरासाठी [आउटबाउंड DNS नियम आयटम डोमेन रिझॉल्व्हरवर स्थलांतरित करा](/migration/#outbound-dns-नियम-आयटम-डोमेन-रिझॉल्व्हरमध्ये-स्थलांतरित-करा-migrate-outbound-dns-rule-items-to-domain-resolver) पहा.

**3**:

TLS फ्रॅगमेंटेशनच्या नवीन रूट पर्यायांमुळे तुम्ही फायरवॉल बायपास करण्यासाठी TLS हँडशेकचे तुकडे करू शकता.

हे वैशिष्ट्य **प्लेनटेक्स्ट पॅकेट जुळणीवर** आधारित साधे फायरवॉल बायपास करण्यासाठी आहे. प्रत्यक्ष सेन्सॉरशिप टाळण्यासाठी ते वापरू नये.

या वैशिष्ट्याची रचना उच्च कामगिरीसाठी केलेली नसल्याने ते सर्व कनेक्शनना लागू करू नये. फक्त अवरोधित असल्याचे माहीत असलेल्या सर्व्हर नावांसाठीच ते वापरावे.

[रूट ॲक्शन](/configuration/route/rule_action/#tls_fragment) पहा.

**4**:

नवीन प्रमाणपत्र पर्यायांमुळे तुम्ही विश्वसनीय X509 CA प्रमाणपत्रांची डिफॉल्ट यादी व्यवस्थापित करू शकता.

सिस्टममधील प्रमाणपत्रांची यादी वापरताना Go ला Android वरील विश्वसनीय प्रमाणपत्रे योग्यरीत्या वाचता येत नव्हती. ही समस्या दुरुस्त केली आहे.

त्याऐवजी तुम्ही Mozilla Included List वापरू शकता किंवा स्वतः विश्वसनीय प्रमाणपत्रे जोडू शकता.

[प्रमाणपत्र](/configuration/certificate/) पहा.

### 1.11.0

1.10 नंतरचे महत्त्वाचे बदल:

* नियम ॲक्शन सादर करा **1**
* tun ची सुसंगतता सुधारा **3**
* रूट पर्याय रूट ॲक्शनमध्ये विलीन करा **4**
* `network_type`, `network_is_expensive` आणि `network_is_constrainted` नियम आयटम जोडा **5**
* एकाधिक नेटवर्कवर डायल करण्याची सुविधा जोडा **6**
* `cache_capacity` DNS पर्याय जोडा **7**
* `override_address` आणि `override_port` रूट पर्याय जोडा **8**
* WireGuard आउटबाउंडचे एंडपॉइंटमध्ये रूपांतर करा **9**
* WireGuard साठी UDP GSO समर्थन जोडा
* GSO आपोआप जुळवून घेण्याची सुविधा द्या **10**
* UDP टाइमआउटचा रूट पर्याय जोडा **11**
* hysteria2 साठी आणखी मास्करेड पर्याय जोडा **12**
* `rule-set merge` कमांड जोडा
* Hysteria2 साठी पोर्ट हॉपिंग समर्थन जोडा **13**
* Hysteria2 मधील `ignore_client_bandwidth` च्या कार्यपद्धतीत बदल **14**

**1**:

नवीन नियम ॲक्शन जुन्या इनबाउंड फील्ड आणि विशेष आउटबाउंड फील्डची जागा घेतात. त्या प्री-मॅचसाठीही वापरता येतात **2**.

[नियम](/configuration/route/rule/), [नियम ॲक्शन](/configuration/route/rule_action/), [DNS नियम](/configuration/dns/rule/) आणि [DNS नियम ॲक्शन](/configuration/dns/rule_action/) पहा.

स्थलांतरासाठी [जुने विशेष आउटबाउंड नियम ॲक्शनमध्ये स्थलांतरित करा](/migration/#लेगसी-विशेष-आउटबाउंड-नियम-ॲक्शनमध्ये-स्थलांतरित-करा-migrate-legacy-special-outbounds-to-rule-actions), [जुनी इनबाउंड फील्ड नियम ॲक्शनमध्ये स्थलांतरित करा](/migration/#लेगसी-इनबाउंड-फील्ड-नियम-ॲक्शनमध्ये-स्थलांतरित-करा-migrate-legacy-inbound-fields-to-rule-actions) आणि [जुने DNS रूट पर्याय नियम ॲक्शनमध्ये स्थलांतरित करा](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) पहा.

**2**:

हे Surge मधील प्री-मॅचसारखे आहे.

विशेषतः, tun ची सुसंगतता सुधारण्यासाठी नवीन नियम ॲक्शन वापरून कनेक्शन स्थापित होण्यापूर्वीच TCP RST (TCP कनेक्शनसाठी) किंवा ICMP पोर्ट उपलब्ध नाही हा संदेश (UDP पॅकेटसाठी) पाठवून कनेक्शन नाकारता येते.

[नियम ॲक्शन](/configuration/route/rule_action/) पहा.

**3**:

`gvisor` tun स्टॅक सक्षम असताना विनंती रूटिंगमधून पुढे गेली तरी आउटबाउंड कनेक्शन स्थापित करण्यात अपयश आल्यास इनबाउंड कनेक्शन स्थापित करावे लागत नाही. त्याऐवजी TCP RST पाठवला जातो.

**4**:

DNS रूट ॲक्शनमधील रूट पर्याय यापुढे कालबाह्य मानले जाणार नाहीत. [DNS रूट ॲक्शन](/configuration/dns/rule_action/) पहा.

तसेच आता `udp_disable_domain_unmapping` आणि `udp_connect` हे पर्याय रूट ॲक्शनमध्येही कॉन्फिगर करता येतात. [रूट ॲक्शन](/configuration/route/rule_action/) पहा.

**5**:

ग्राफिकल क्लायंटमध्ये नवीन रूटिंग नियम आयटम वापरून तुम्ही नेटवर्कचा प्रकार (Wi-Fi, सेल्युलर इ.), नेटवर्क वापरणे खर्चिक आहे का आणि कमी डेटा मोड सक्षम आहे का या निकषांवर जुळणी करू शकता.

[रूट नियम](/configuration/route/rule/), [DNS रूट नियम](/configuration/dns/rule/) आणि [हेडलेस नियम](/configuration/rule-set/headless-rule/) पहा.

**6**:

हे Surge च्या धोरणासारखे आहे.

नवीन पर्यायांमुळे तुम्ही एकाधिक नेटवर्क इंटरफेस वापरून कनेक्ट होऊ शकता, एका प्रकारच्या इंटरफेसला प्राधान्य देऊ शकता किंवा फक्त तोच प्रकार वापरू शकता. इतर इंटरफेसवर स्विच करण्यासाठी टाइमआउटही कॉन्फिगर करता येतो.

[डायल फील्ड](/configuration/shared/dial/#network_strategy), [नियम ॲक्शन](/configuration/route/rule_action/#network_strategy) आणि [रूट](/configuration/route/#default_network_strategy) पहा.

**7**:

[DNS](/configuration/dns/#cache_capacity) पहा.

**8**:

[नियम ॲक्शन](/configuration/route/rule_action/#override_address) आणि [गंतव्य ओव्हरराइड फील्ड रूट पर्यायांमध्ये स्थलांतरित करा](/migration/#गंतव्य-ओव्हरराइड-फील्ड-रूट-पर्यायांमध्ये-स्थलांतरित-करा-migrate-destination-override-fields-to-route-options) पहा.

**9**:

नवीन WireGuard एंडपॉइंटमध्ये इनबाउंड आणि आउटबाउंड या दोन्ही सुविधा आहेत. जुना आउटबाउंड sing-box 1.13.0 मध्ये काढून टाकला जाईल.

[एंडपॉइंट](/configuration/endpoint/), [WireGuard एंडपॉइंट](/configuration/endpoint/wireguard/) आणि [WireGuard आउटबाउंड फील्ड रूट पर्यायांमध्ये स्थलांतरित करा](/migration/#wireguard-आउटबाउंड-एंडपॉइंटमध्ये-स्थलांतरित-करा-migrate-wireguard-outbound-to-endpoint) पहा.

**10**:

WireGuard आउटबाउंड आणि एंडपॉइंटसाठी GSO उपलब्ध असल्यास ते आपोआप सक्षम होईल. [WireGuard आउटबाउंड](/configuration/outbound/wireguard/#gso) पहा.

TUN मधून GSO काढून टाकले आहे. [कालबाह्य वैशिष्ट्ये](/deprecated/#tun-मधील-gso-पर्याय-gso-option-in-tun) पहा.

**11**:

[नियम ॲक्शन](/configuration/route/rule_action/#udp_timeout) पहा.

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) पहा.

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) पहा.

**14**:

`up_mbps` आणि `down_mbps` सेट केल्यास `ignore_client_bandwidth` चा उलट परिणाम होतो. तो क्लायंटना BBR CC वापरू देत नाही.

### 1.10.7

* दुरुस्त्या आणि सुधारणा

#### 1.11.0-beta.20

* Hysteria2 मधील `ignore_client_bandwidth` च्या कार्यपद्धतीत बदल **1**
* दुरुस्त्या आणि सुधारणा

**1**:

`up_mbps` आणि `down_mbps` सेट केल्यास `ignore_client_bandwidth` चा उलट परिणाम होतो. तो क्लायंटना BBR CC वापरू देत नाही.

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) पहा.

#### 1.11.0-beta.17

* Hysteria2 साठी पोर्ट हॉपिंग समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) पहा.

#### 1.11.0-beta.14

* रूटमध्ये समाविष्ट करायचे किंवा वगळायचे पत्ता संच जोडण्याची परवानगी द्या **1**
* दुरुस्त्या आणि सुधारणा

**1**:

`auto_redirect` सक्षम नसताना `route[_exclude]_address_set` थेट tun रूटमध्ये जोडा (हे `route[_exclude]_address` च्या समतुल्य आहे).

Android VpnService मोठ्या संख्येने रूट हाताळू शकत नसल्याने (DeadSystemException) हे वैशिष्ट्य **Android ग्राफिकल क्लायंटवर काम करत नाही** याची नोंद घ्या. इतर सर्व कमांड लाइन क्लायंट आणि Apple प्लॅटफॉर्मवर ते व्यवस्थित काम करते.

[route_address_set](/configuration/inbound/tun/#route_address_set) आणि [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) पहा.

#### 1.11.0-beta.12

* `rule-set merge` कमांड जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.11.0-beta.3

* hysteria2 साठी आणखी मास्करेड पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) पहा.

#### 1.11.0-alpha.25

* quic-go v0.48.2 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.11.0-alpha.22

* UDP टाइमआउटचा रूट पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[नियम ॲक्शन](/configuration/route/rule_action/#udp_timeout) पहा.

#### 1.11.0-alpha.20

* WireGuard साठी UDP GSO समर्थन जोडा
* GSO आपोआप जुळवून घेण्याची सुविधा द्या **1**

**1**:

WireGuard आउटबाउंड आणि एंडपॉइंटसाठी GSO उपलब्ध असल्यास ते आपोआप सक्षम होईल. [WireGuard आउटबाउंड](/configuration/outbound/wireguard/#gso) पहा.

TUN मधून GSO काढून टाकले आहे. [कालबाह्य वैशिष्ट्ये](/deprecated/#tun-मधील-gso-पर्याय-gso-option-in-tun) पहा.

#### 1.11.0-alpha.19

* WireGuard आउटबाउंडचे एंडपॉइंटमध्ये रूपांतर करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन WireGuard एंडपॉइंटमध्ये इनबाउंड आणि आउटबाउंड या दोन्ही सुविधा आहेत. जुना आउटबाउंड sing-box 1.13.0 मध्ये काढून टाकला जाईल.

[एंडपॉइंट](/configuration/endpoint/), [WireGuard एंडपॉइंट](/configuration/endpoint/wireguard/) आणि [WireGuard आउटबाउंड फील्ड रूट पर्यायांमध्ये स्थलांतरित करा](/migration/#wireguard-आउटबाउंड-एंडपॉइंटमध्ये-स्थलांतरित-करा-migrate-wireguard-outbound-to-endpoint) पहा.

### 1.10.2

* कालबाह्य वैशिष्ट्यांबद्दल चेतावण्या जोडा
* HTTP/mixed इनबाउंडमध्ये WebSocket कनेक्शन प्रॉक्सीद्वारे हाताळण्यातील त्रुटी दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.11.0-alpha.18

* दुरुस्त्या आणि सुधारणा

#### 1.11.0-alpha.16

* `cache_capacity` DNS पर्याय जोडा **1**
* `override_address` आणि `override_port` रूट पर्याय जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

[DNS](/configuration/dns/#cache_capacity) पहा.

**2**:

[नियम ॲक्शन](/configuration/route/rule_action/#override_address) आणि [गंतव्य ओव्हरराइड फील्ड रूट पर्यायांमध्ये स्थलांतरित करा](/migration/#गंतव्य-ओव्हरराइड-फील्ड-रूट-पर्यायांमध्ये-स्थलांतरित-करा-migrate-destination-override-fields-to-route-options) पहा.

#### 1.11.0-alpha.15

* एकाधिक नेटवर्कवर डायल करण्याची सुविधा सुधारा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन पर्यायांमुळे तुम्ही गरजेनुसार नेटवर्क धोरण कॉन्फिगर करू शकता.

[डायल फील्ड](/configuration/shared/dial/#network_strategy), [नियम ॲक्शन](/configuration/route/rule_action/#network_strategy) आणि [रूट](/configuration/route/#default_network_strategy) पहा.

#### 1.11.0-alpha.14

* एकाधिक नेटवर्कवर डायल करण्याची सुविधा जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

हे Surge च्या धोरणासारखे आहे.

नवीन पर्यायांमुळे तुम्ही एकाधिक नेटवर्क इंटरफेस वापरून कनेक्ट होऊ शकता, एका प्रकारच्या इंटरफेसला प्राधान्य देऊ शकता किंवा फक्त तोच प्रकार वापरू शकता. इतर इंटरफेसवर स्विच करण्यासाठी टाइमआउटही कॉन्फिगर करता येतो.

[डायल फील्ड](/configuration/shared/dial/#network_strategy), [नियम ॲक्शन](/configuration/route/rule_action/#network_strategy) आणि [रूट](/configuration/route/#default_network_strategy) पहा.

#### 1.11.0-alpha.13

* दुरुस्त्या आणि सुधारणा

#### 1.11.0-alpha.12

* रूट पर्याय रूट ॲक्शनमध्ये विलीन करा **1**
* `network_type`, `network_is_expensive` आणि `network_is_constrainted` नियम आयटम जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

DNS रूट ॲक्शनमधील रूट पर्याय यापुढे कालबाह्य मानले जाणार नाहीत. [DNS रूट ॲक्शन](/configuration/dns/rule_action/) पहा.

तसेच आता `udp_disable_domain_unmapping` आणि `udp_connect` हे पर्याय रूट ॲक्शनमध्येही कॉन्फिगर करता येतात. [रूट ॲक्शन](/configuration/route/rule_action/) पहा.

**2**:

ग्राफिकल क्लायंटमध्ये नवीन रूटिंग नियम आयटम वापरून तुम्ही नेटवर्कचा प्रकार (Wi-Fi, सेल्युलर इ.), नेटवर्क वापरणे खर्चिक आहे का आणि कमी डेटा मोड सक्षम आहे का या निकषांवर जुळणी करू शकता.

[रूट नियम](/configuration/route/rule/), [DNS रूट नियम](/configuration/dns/rule/) आणि [हेडलेस नियम](/configuration/rule-set/headless-rule/) पहा.

#### 1.11.0-alpha.9

* tun ची सुसंगतता सुधारा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

`gvisor` tun स्टॅक सक्षम असताना विनंती रूटिंगमधून पुढे गेली तरी आउटबाउंड कनेक्शन स्थापित करण्यात अपयश आल्यास इनबाउंड कनेक्शन स्थापित करावे लागत नाही. त्याऐवजी TCP RST पाठवला जातो.

#### 1.11.0-alpha.7

* नियम ॲक्शन सादर करा **1**

**1**:

नवीन नियम ॲक्शन जुन्या इनबाउंड फील्ड आणि विशेष आउटबाउंड फील्डची जागा घेतात. त्या प्री-मॅचसाठीही वापरता येतात **2**.

[नियम](/configuration/route/rule/), [नियम ॲक्शन](/configuration/route/rule_action/), [DNS नियम](/configuration/dns/rule/) आणि [DNS नियम ॲक्शन](/configuration/dns/rule_action/) पहा.

स्थलांतरासाठी [जुने विशेष आउटबाउंड नियम ॲक्शनमध्ये स्थलांतरित करा](/migration/#लेगसी-विशेष-आउटबाउंड-नियम-ॲक्शनमध्ये-स्थलांतरित-करा-migrate-legacy-special-outbounds-to-rule-actions), [जुनी इनबाउंड फील्ड नियम ॲक्शनमध्ये स्थलांतरित करा](/migration/#लेगसी-इनबाउंड-फील्ड-नियम-ॲक्शनमध्ये-स्थलांतरित-करा-migrate-legacy-inbound-fields-to-rule-actions) आणि [जुने DNS रूट पर्याय नियम ॲक्शनमध्ये स्थलांतरित करा](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) पहा.

**2**:

हे Surge मधील प्री-मॅचसारखे आहे.

विशेषतः, tun ची सुसंगतता सुधारण्यासाठी नवीन नियम ॲक्शन वापरून कनेक्शन स्थापित होण्यापूर्वीच TCP RST (TCP कनेक्शनसाठी) किंवा ICMP पोर्ट उपलब्ध नाही हा संदेश (UDP पॅकेटसाठी) पाठवून कनेक्शन नाकारता येते.

[नियम ॲक्शन](/configuration/route/rule_action/) पहा.

#### 1.11.0-alpha.6

* quic-go v0.48.1 वर अद्यतनित करा
* tun साठी गेटवे योग्यरीत्या सेट करा
* दुरुस्त्या आणि सुधारणा

#### 1.11.0-alpha.2

* कालबाह्य वैशिष्ट्ये वापरल्यास चेतावणी द्या
* दुरुस्त्या आणि सुधारणा

#### 1.11.0-alpha.1

* quic-go v0.48.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

### 1.10.1

* दुरुस्त्या आणि सुधारणा

### 1.10.0

1.9 नंतरचे महत्त्वाचे बदल:

* ऑटो-रिडायरेक्ट सादर करा **1**
* AdGuard DNS Filter समर्थन जोडा **2**
* TUN पत्ता फील्ड विलीन केली आहेत **3**
* `auto-route` आणि `auto-redirect` साठी सानुकूल पर्याय जोडा **4**
* go1.18 आणि go1.19 साठी समर्थन बंद करा **5**
* JSON कॉन्फिगरेशनमध्ये शेवटच्या घटकानंतर स्वल्पविराम वापरण्याचे समर्थन जोडा
* स्निफर सुधारा **6**
* नियम संचासाठी नवीन `inline` प्रकार जोडा **7**
* Clash API साठी प्रवेश नियंत्रणाचे पर्याय जोडा **8**
* DNS पत्ता फिल्टरसाठी `rule_set_ip_cidr_accept_empty` नियम आयटम जोडा **9**
* स्थानिक नियम संच आपोआप रीलोड करण्याचे समर्थन जोडा
* fsnotify चा वापर अद्यतनित करा **10**
* `rule-set match` कमांडसाठी IP पत्त्यांचे समर्थन जोडा
* `rule-set decompile` कमांड जोडा
* `process_path_regex` नियम आयटम जोडा
* uTLS v1.6.7 वर अद्यतनित करा **11**
* नियम संचांचा मेमरी वापर कमी करा **12**

**1**:

नवीन ऑटो-रिडायरेक्ट वैशिष्ट्यामुळे प्रॉक्सीची कामगिरी सुधारण्यासाठी TUN आपोआप कनेक्शन रिडायरेक्शन कॉन्फिगर करू शकते.

ऑटो-रिडायरेक्ट सक्षम असताना नवीन रूट पत्ता संच पर्याय वापरून तुम्ही निर्दिष्ट नियम संचातील गंतव्य IP CIDR नियम फायरवॉलमध्ये आपोआप कॉन्फिगर करू शकता.

कामगिरी सुधारण्यासाठी निर्दिष्ट केलेली किंवा न केलेली गंतव्ये sing-box चे रूट बायपास करतील (उदा. राउटरवरील थेट ट्रॅफिकसाठी हार्डवेअर ऑफलोडिंग सुरू ठेवण्यासाठी).

[TUN](/configuration/inbound/tun) पहा.

**2**:

या नवीन वैशिष्ट्यामुळे तुम्ही AdGuard Home शिवाय sing-box मध्ये AdGuard DNS Filter याद्या वापरू शकता.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) पहा.

**3**:

[स्थलांतर](/migration/#tun-ॲड्रेस-फील्ड-विलीन-केली-गेली-tun-address-fields-are-merged) पहा.

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) आणि [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) पहा.

**5**:

देखभालीच्या अडचणींमुळे, sing-box 1.10.0 संकलित करण्यासाठी किमान Go 1.20 आवश्यक आहे.

**6**:

BitTorrent, DTLS, RDP आणि SSH स्निफर जोडले आहेत.

QUIC स्निफर आता Chromium विनंत्यांमधून सर्व्हरचे नाव योग्यरीत्या काढू शकतो. तसेच तो Chromium, Safari, Firefox आणि quic-go (Chrome चे अनुकरण करणाऱ्या uquic सह) यांसारखे प्रचलित QUIC क्लायंट ओळखू शकतो.

**7**:

नवीन inline [नियम संच](/configuration/rule-set/) प्रकार आता डिफॉल्ट आहे. तो वापरून तुम्ही नियम संचाची फाइल तयार न करताच थेट हेडलेस नियम लिहू शकता.

**8**:

नवीन प्रवेश नियंत्रण पर्यायांमुळे तुम्ही Clash डॅशबोर्डना तुमच्या स्थानिक नेटवर्कवरील Clash API मध्ये प्रवेश देऊ शकता. सर्व वेबसाइटना प्रवेश देण्याऐवजी कोणत्या वेबसाइटना API वापरता येईल हेही तुम्ही स्वतः ठरवू शकता.

[Clash API](/configuration/experimental/clash-api/) पहा.

**9**:

[DNS नियम](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) पहा.

**10**:

sing-box आता fsnotify योग्यरीत्या वापरते. लक्ष्य फाइल हटवली किंवा नाव बदलून पुन्हा तयार केली (उदा. `mv` वापरून) तरी फाइलवरील बदलांचे निरीक्षण थांबत नाही.

हा बदल रीलोडचे समर्थन करणाऱ्या सर्व पाथ पर्यायांना लागू होतो. यात `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` आणि `rule_set.path` यांचा समावेश आहे.

**11**:

काही जुने chrome फिंगरप्रिंट काढून टाकले आहेत. त्यांच्या जागी chrome वापरले जाईल. [utls](/configuration/shared/tls#utls) पहा.

**12**:

[स्रोत फॉरमॅट](/configuration/rule-set/source-format/#version) पहा.

### 1.9.7

* दुरुस्त्या आणि सुधारणा

#### 1.10.0-beta.11

* uTLS v1.6.7 वर अद्यतनित करा **1**

**1**:

काही जुने chrome फिंगरप्रिंट काढून टाकले आहेत. त्यांच्या जागी chrome वापरले जाईल. [utls](/configuration/shared/tls#utls) पहा.

#### 1.10.0-beta.10

* `process_path_regex` नियम आयटम जोडा
* दुरुस्त्या आणि सुधारणा

_बहुधा Apple च्या सुरक्षा धोरणातील बदलामुळे sing-box च्या स्वतंत्र macOS आवृत्त्या (>=1.9.5/<1.10.0-beta.11) आता कोणतीही त्रुटी न दाखवता सुरू होण्यात अयशस्वी होतात. त्या सुरू करण्यासाठी सिस्टम एक्स्टेंशनला **Full Disk Access** ही परवानगी स्वतः द्यावी लागते. पुढील आवृत्त्यांमध्ये आम्ही वापरकर्त्यांना याची सूचना देऊ._

### 1.9.6

* दुरुस्त्या आणि सुधारणा

### 1.9.5

* quic-go v0.47.0 वर अद्यतनित करा
* डायरेक्ट डायलर डोमेन रिझॉल्व्ह करत नसल्याची समस्या दुरुस्त करा
* रिकामा DNS कॅशे मिळाल्यावर त्रुटी परत न मिळण्याची समस्या दुरुस्त करा
* go1.23 वापरून बिल्ड करतानाची त्रुटी दुरुस्त करा
* स्ट्रीम स्निफर दुरुस्त करा
* clash-api मधील चुकीचे रिडायरेक्शन दुरुस्त करा
* WireGuard इव्हेंट चॅनेलमधील लीक दुरुस्त करा
* कॅशेमधील कनेक्शनवर वाचनाची वेळमर्यादा लागू न होण्याची समस्या दुरुस्त करा
* Windows वर डिस्कनेक्ट झालेला इंटरफेस डिफॉल्ट म्हणून निवडला जाण्याची समस्या दुरुस्त करा
* Apple प्लॅटफॉर्मवरील क्लायंटचे बंडल आयडेंटिफायर अद्यतनित करा **1**

**1**:

[स्थलांतर](/migration/#apple-प्लॅटफॉर्म-क्लायंटमधील-bundle-identifier-अपडेट-bundle-identifier-updates-in-apple-platform-clients) पहा.

सर्व sing-box ॲप पुन्हा App Store वर उपलब्ध करून देण्याचे काम अजूनही सुरू आहे. ते आठवडाभरात पूर्ण होण्याची अपेक्षा आहे (SFI आधीच App Store वर आणि इतर ॲप TestFlight वर उपलब्ध आहेत).

#### 1.10.0-beta.8

* दुरुस्त्या आणि सुधारणा

_एका इंटरनेट वापरकर्त्याच्या मदतीने आम्ही sing-box ॲप पुन्हा App Store वर उपलब्ध करून देत आहोत. हे काम महिनाभरात पूर्ण होण्याची अपेक्षा आहे (TestFlight आधीच उपलब्ध आहे)._

#### 1.10.0-beta.7

* quic-go v0.47.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.10.0-beta.6

* RDP स्निफर जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) साठी PNA समर्थन जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.10.0-beta.3

* SSH स्निफर जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.10.0-beta.2

* go1.23 वापरून बिल्ड करा
* दुरुस्त्या आणि सुधारणा

### 1.9.4

* quic-go v0.46.0 वर अद्यतनित करा
* Hysteria2 चे BBR कंजेशन कंट्रोल अद्यतनित करा
* डोमेन धोरणानुसार HTTPS मधील ipv4hint/ipv6hint फिल्टर करा
* प्रक्रिया नियम वापरताना Android वर होणारा क्रॅश दुरुस्त करा
* पत्ता फिल्टर नियम IP व्यतिरिक्त इतर क्वेरी स्वीकारत असल्याची समस्या दुरुस्त करा
* Shadowsocks AEAD मल्टी-यूजर इनबाउंडसाठी UDP सर्व्हर दुरुस्त करा
* V2Ray QUIC ट्रान्सपोर्टसाठी डिफॉल्ट नेक्स्ट प्रोटोकॉल दुरुस्त करा
* पोर्ट श्रेणीच्या कॉन्फिगरेशन पर्यायांमधील अंतिम पोर्टचे डिफॉल्ट मूल्य दुरुस्त करा
* V2Ray ट्रान्सपोर्ट रीसेट करतानाची त्रुटी दुरुस्त करा
* नियम संच तयार करताना `domain_suffix` साठी एकच की पुन्हा तयार झाल्याने होणारा पॅनिक दुरुस्त करा
* स्निफिंग करताना होणारी UDP कनेक्शन लीक दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

_आमच्या Apple डेव्हलपर खात्यातील अडचणींमुळे Apple प्लॅटफॉर्मवरील sing-box ॲप सध्या डाउनलोड किंवा अद्यतनित करता येत नाहीत. तुमची कंपनी किंवा संस्था आम्हाला App Store वर परत येण्यास मदत करू इच्छित असल्यास कृपया [आमच्याशी संपर्क साधा](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go v0.46.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.10.0-alpha.25

* AdGuard DNS Filter समर्थन जोडा **1**

**1**:

या नवीन वैशिष्ट्यामुळे तुम्ही AdGuard Home शिवाय sing-box मध्ये AdGuard DNS Filter याद्या वापरू शकता.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) पहा.

#### 1.10.0-alpha.23

* QUIC स्निफरसाठी Chromium समर्थन जोडा
* QUIC स्निफरमध्ये क्लायंटचा प्रकार ओळखण्याची सुविधा जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

QUIC स्निफर आता Chromium विनंत्यांमधून सर्व्हरचे नाव योग्यरीत्या काढू शकतो. तसेच तो Chromium, Safari, Firefox आणि quic-go (Chrome चे अनुकरण करणाऱ्या uquic सह) यांसारखे प्रचलित QUIC क्लायंट ओळखू शकतो.

[प्रोटोकॉल स्निफिंग](/configuration/route/sniff/) आणि [रूट नियम](/configuration/route/rule/#client) पहा.

#### 1.10.0-alpha.22

* नियम संचांचा मेमरी वापर कमी करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[स्रोत फॉरमॅट](/configuration/rule-set/source-format/#version) पहा.

#### 1.10.0-alpha.20

* DTLS स्निफर जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.10.0-alpha.19

* `rule-set decompile` कमांड जोडा
* `rule-set match` कमांडसाठी IP पत्त्यांचे समर्थन जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.10.0-alpha.18

* नियम संचासाठी नवीन `inline` प्रकार जोडा **1**
* स्थानिक नियम संच आपोआप रीलोड करण्याचे समर्थन जोडा
* fsnotify चा वापर अद्यतनित करा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन inline [नियम संच](/configuration/rule-set/) प्रकार आता डिफॉल्ट आहे. तो वापरून तुम्ही नियम संचाची फाइल तयार न करताच थेट हेडलेस नियम लिहू शकता.

**2**:

sing-box आता fsnotify योग्यरीत्या वापरते. लक्ष्य फाइल हटवली किंवा नाव बदलून पुन्हा तयार केली (उदा. `mv` वापरून) तरी फाइलवरील बदलांचे निरीक्षण थांबत नाही.

हा बदल रीलोडचे समर्थन करणाऱ्या सर्व पाथ पर्यायांना लागू होतो. यात `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` आणि `rule_set.path` यांचा समावेश आहे.

#### 1.10.0-alpha.17

* काही गोंधळात टाकणारे बदल **1**
* `rule_set_ipcidr_match_source` नियम आयटमचे नाव बदलले आहे **2**
* DNS पत्ता फिल्टरसाठी `rule_set_ip_cidr_accept_empty` नियम आयटम जोडा **3**
* quic-go v0.45.1 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

**1**:

काही गोष्टी नीट काम करत नसण्याची शक्यता आहे. या आवृत्तीत आढळणाऱ्या समस्या कृपया आवर्जून कळवा.

**2**:

`rule_set_ipcidr_match_source` या रूट आणि DNS नियम आयटमचे नाव बदलून `rule_set_ip_cidr_match_source` केले आहे. जुने नाव sing-box 1.11.0 मध्ये काढून टाकले जाईल.

**3**:

[DNS नियम](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) पहा.

#### 1.10.0-alpha.16

* `auto-route` आणि `auto-redirect` साठी सानुकूल पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) आणि [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) पहा.

#### 1.10.0-alpha.13

* TUN पत्ता फील्ड विलीन केली आहेत **1**
* ऑटो-रिडायरेक्टसाठी रूट पत्ता संचाचे समर्थन जोडा **2**

**1**:

[स्थलांतर](/migration/#tun-ॲड्रेस-फील्ड-विलीन-केली-गेली-tun-address-fields-are-merged) पहा.

**2**:

या नवीन वैशिष्ट्यामुळे निर्दिष्ट नियम संचातील गंतव्य IP CIDR नियम फायरवॉलमध्ये आपोआप कॉन्फिगर करता येतील.

कामगिरी सुधारण्यासाठी निर्दिष्ट केलेली किंवा न केलेली गंतव्ये sing-box चे रूट बायपास करतील (उदा. राउटरवरील थेट ट्रॅफिकसाठी हार्डवेअर ऑफलोडिंग सुरू ठेवण्यासाठी).

[route_address_set](/configuration/inbound/tun/#route_address_set) आणि [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) पहा.

#### 1.10.0-alpha.12

* ऑटो-रिडायरेक्टमुळे nftables ची फॉरवर्ड चेन योग्यरीत्या कॉन्फिगर न होण्याची समस्या दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

### 1.9.3

* दुरुस्त्या आणि सुधारणा

#### 1.10.0-alpha.10

* दुरुस्त्या आणि सुधारणा

### 1.9.2

* दुरुस्त्या आणि सुधारणा

#### 1.10.0-alpha.8

* go1.18 आणि go1.19 साठी समर्थन बंद करा **1**
* quic-go v0.45.0 वर अद्यतनित करा
* Hysteria2 चे BBR कंजेशन कंट्रोल अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

**1**:

देखभालीच्या अडचणींमुळे, sing-box 1.10.0 संकलित करण्यासाठी किमान Go 1.20 आवश्यक आहे.

### 1.9.1

* दुरुस्त्या आणि सुधारणा

#### 1.10.0-alpha.7

* दुरुस्त्या आणि सुधारणा

#### 1.10.0-alpha.5

* ऑटो-रिडायरेक्ट सुधारा **1**

**1**:

nftables चे समर्थन आणि DNS हायजॅकिंग जोडले आहे.

`auto_route` आणि `auto_redirect` वापरणारे Tun इनबाउंड आता राउटरवर **कोणत्याही हस्तक्षेपाशिवाय** अपेक्षेप्रमाणे काम करतात.

#### 1.10.0-alpha.4

* ऑटो-रिडायरेक्ट दुरुस्त करा **1**
* Linux वरील ऑटो-रूट सुधारा **2**

**1**:

`auto_route` आणि `auto_redirect` वापरणारे Tun इनबाउंड आता राउटरवर अपेक्षेप्रमाणे काम करतात.

**2**:

`auto_route` आणि `strict_route` वापरणारे Tun इनबाउंड आता राउटर आणि सर्व्हरवर अपेक्षेप्रमाणे काम करतात. मात्र [exclude_interface](/configuration/inbound/tun/#exclude_interface) चा वापर अद्यतनित करावा लागेल.

#### 1.10.0-alpha.2

* ऑटो-रिडायरेक्ट Tun मध्ये हलवा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

Linux समर्थन जोडले आहे.

[Tun](/configuration/inbound/tun/#auto_redirect) पहा.

#### 1.10.0-alpha.1

* JSON कॉन्फिगरेशनमध्ये शेवटच्या घटकानंतर स्वल्पविराम वापरण्याचे समर्थन जोडा
* Android साठी साधे ऑटो-रिडायरेक्ट जोडा **1**
* BitTorrent स्निफर जोडा **2**

**1**:

यामुळे तुम्ही sing-box च्या Android क्लायंटमध्ये redirect इनबाउंड वापरू शकता. हे वैशिष्ट्य su द्वारे IPv4 TCP रिडायरेक्शन आपोआप कॉन्फिगर करते.

सिस्टम HTTP प्रॉक्सीच्या तुलनेत redirect वापरल्याने विजेची चांगली बचत होते असे मानणाऱ्या काही OCD रुग्णांची लक्षणे यामुळे कदाचित कमी होतील.

[रिडायरेक्ट](/configuration/inbound/redirect/) पहा.

**2**:

[प्रोटोकॉल स्निफिंग](/configuration/route/sniff/) पहा.

### 1.9.0

* दुरुस्त्या आणि सुधारणा

1.8 नंतरचे महत्त्वाचे बदल:

* `domain_suffix` च्या कार्यपद्धतीत बदल **1**
* Windows वर `process_path` च्या फॉरमॅटमध्ये बदल **2**
* पत्ता फिल्टरसाठी DNS नियम आयटम जोडा **3**
* `client-subnet` DNS पर्यायांसाठी समर्थन जोडा **4**
* नाकारलेले DNS प्रतिसाद कॅशे करण्याचे समर्थन जोडा **5**
* प्लॅटफॉर्मच्या HTTP प्रॉक्सीसाठी `bypass_domain` आणि `search_domain` पर्याय जोडा **6**
* DNS नियमांमध्ये गहाळ असलेला `rule_set_ipcidr_match_source` आयटम जोडा **7**
* Windows वरील वीजपुरवठ्याशी संबंधित इव्हेंट हाताळा
* `dns.independent_cache` अक्षम असल्यास fake-ip DNS ट्रान्सपोर्टसाठी कॅशे नेहमी अक्षम करा
* DNS प्रतिसाद लहान करण्याची पद्धत सुधारा
* Hysteria प्रोटोकॉल अद्यतनित करा
* quic-go v0.43.1 वर अद्यतनित करा
* gVisor 20240422.0 वर अद्यतनित करा
* TunnelVision हल्ल्यांचा परिणाम कमी करा **8**

**1**:

[स्थलांतर](/migration/#domain_suffix-वर्तन-अपडेट-domain_suffix-behavior-update) पहा.

**2**:

[स्थलांतर](/migration/#windows-वर-process_path-फॉरमॅट-अपडेट-process_path-format-update-on-windows) पहा.

**3**:

नवीन DNS वैशिष्ट्यामुळे **DNS लीक** वापरून चिनी वेबसाइट अधिक अचूकपणे बायपास करता येतात. ही पद्धत वापरत असल्यास साधे स्थानिक DNS वापरू नका.

[जुनी पत्ता फिल्टर फील्ड](/configuration/dns/rule#लेगसी-ॲड्रेस-फिल्टर-फील्ड-legacy-address-filter-fields) पहा.

[क्लायंटचे उदाहरण](/manual/proxy/client#चीनी-वापरकर्त्यांसाठी-ट्रॅफिक-बायपास-वापर-traffic-bypass-usage-for-chinese-users) अद्यतनित केले आहे.

**4**:

[DNS](/configuration/dns), [DNS सर्व्हर](/configuration/dns/server) आणि [DNS नियम](/configuration/dns/rule) पहा.

या वैशिष्ट्यामुळे `alpha.1` मध्ये वर्णन केलेल्या परिस्थितीत आता DNS विनंत्या लीक होत नाहीत. त्यामुळे [क्लायंटचे उदाहरण](/manual/proxy/client#चीनी-वापरकर्त्यांसाठी-ट्रॅफिक-बायपास-वापर-traffic-bypass-usage-for-chinese-users) अद्यतनित केले आहे.

**5**:

नवीन वैशिष्ट्यामुळे [जुन्या पत्ता फिल्टर फील्डच्या](/configuration/dns/rule/#लेगसी-ॲड्रेस-फिल्टर-फील्ड-legacy-address-filter-fields) तपासणीचे परिणाम मुदत संपेपर्यंत कॅशेमध्ये ठेवता येतात.

**6**:

[TUN](/configuration/inbound/tun) इनबाउंड पहा.

**7**:

[DNS नियम](/configuration/dns/rule/) पहा.

**8**:

[TunnelVision](/manual/misc/tunnelvision) पहा.

#### 1.9.0-rc.22

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-rc.20

* Linux ऑटो-रूटमध्ये `*_route_address` ला प्राधान्य द्या
* Darwin ऑटो-रूटमध्ये `*_route_address` दुरुस्त करा

#### 1.8.14

* hysteria2 मधील पॅनिक दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-rc.18

* EDNS0 क्लायंट सबनेट पर्यायांमध्ये सानुकूल प्रीफिक्सचे समर्थन जोडा
* hysteria2 मधील क्रॅश दुरुस्त करा
* `store_rdrc` मधील डेटा खराब होण्याची समस्या दुरुस्त करा
* quic-go v0.43.1 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-rc.16

* TunnelVision हल्ल्यांचा परिणाम कमी करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[TunnelVision](/manual/misc/tunnelvision) पहा.

#### 1.9.0-rc.15

* दुरुस्त्या आणि सुधारणा

#### 1.8.13

* fake-ip मॅपिंग दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-rc.14

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-rc.13

* Hysteria प्रोटोकॉल अद्यतनित करा
* quic-go v0.43.0 वर अद्यतनित करा
* gVisor 20240422.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.8.12

* आता आमच्याकडे अधिकृत APT आणि DNF रिपॉझिटरी आहेत **1**
* QUIC प्रोटोकॉलसाठी पॅकेटचा MTU दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

**1**:

यात स्थिर आणि बीटा आवृत्त्यांचा समावेश आहे. <https://sing-box.sagernet.org/installation/package-manager/> पहा

#### 1.9.0-rc.11

* दुरुस्त्या आणि सुधारणा

#### 1.8.11

* दुरुस्त्या आणि सुधारणा

#### 1.8.10

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-beta.17

* `quic-go` v0.42.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-beta.16

* दुरुस्त्या आणि सुधारणा

_Apple ने आमचे TestFlight वरील वितरण तात्पुरते थांबवले आहे (बहुधा बीटा आवृत्त्या खूप जास्त असल्यामुळे). सध्या तुम्ही चाचणीत सहभागी होऊ शकत नाही किंवा sing-box बीटा ॲप इंस्टॉल अथवा अद्यतनित करू शकत नाही. कृपया प्रक्रिया पूर्ण होईपर्यंत धीर धरा._

#### 1.9.0-beta.14

* gVisor 20240212.0-65-g71212d503 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.8.9

* दुरुस्त्या आणि सुधारणा

#### 1.8.8

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-beta.7

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-beta.6

* पत्ता फिल्टरचे DNS नियम आयटम दुरुस्त करा **1**
* DNS आउटबाउंड प्रतिसादात चुकीचा डेटा पाठवत असल्याची समस्या दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

**1**:

काही परिस्थितींमध्ये पत्ता फिल्टरचा DNS नियम चुकून नाकारला जात होता. ही समस्या दुरुस्त केली आहे. तुम्ही परिणाम जतन करण्यासाठी `store_rdrc` सक्षम केले असल्यास कॅशे फाइल साफ करण्याचा विचार करा.

#### 1.8.7

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.15

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.14

* DNS प्रतिसाद लहान करण्याची पद्धत सुधारा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.13

* दुरुस्त्या आणि सुधारणा

#### 1.8.6

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.12

* Windows वरील वीजपुरवठ्याशी संबंधित इव्हेंट हाताळा
* `dns.independent_cache` अक्षम असल्यास fake-ip DNS ट्रान्सपोर्टसाठी कॅशे नेहमी अक्षम करा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.11

* DNS नियमांमध्ये गहाळ असलेला `rule_set_ipcidr_match_source` आयटम जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[DNS नियम](/configuration/dns/rule/) पहा.

#### 1.9.0-alpha.10

* प्लॅटफॉर्मच्या HTTP प्रॉक्सीसाठी `bypass_domain` आणि `search_domain` पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[TUN](/configuration/inbound/tun) इनबाउंड पहा.

#### 1.9.0-alpha.8

* नाकारलेले DNS प्रतिसाद कॅशे करण्याचे समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

नवीन वैशिष्ट्यामुळे [जुन्या पत्ता फिल्टर फील्डच्या](/configuration/dns/rule/#लेगसी-ॲड्रेस-फिल्टर-फील्ड-legacy-address-filter-fields) तपासणीचे परिणाम मुदत संपेपर्यंत कॅशेमध्ये ठेवता येतात.

#### 1.9.0-alpha.7

* gVisor 20240206.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.6

* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.3

* `quic-go` v0.41.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.9.0-alpha.2

* `client-subnet` DNS पर्यायांसाठी समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[DNS](/configuration/dns), [DNS सर्व्हर](/configuration/dns/server) आणि [DNS नियम](/configuration/dns/rule) पहा.

या वैशिष्ट्यामुळे `alpha.1` मध्ये वर्णन केलेल्या परिस्थितीत आता DNS विनंत्या लीक होत नाहीत. त्यामुळे [क्लायंटचे उदाहरण](/manual/proxy/client#चीनी-वापरकर्त्यांसाठी-ट्रॅफिक-बायपास-वापर-traffic-bypass-usage-for-chinese-users) अद्यतनित केले आहे.

#### 1.9.0-alpha.1

* `domain_suffix` च्या कार्यपद्धतीत बदल **1**
* Windows वर `process_path` च्या फॉरमॅटमध्ये बदल **2**
* पत्ता फिल्टरसाठी DNS नियम आयटम जोडा **3**

**1**:

[स्थलांतर](/migration/#domain_suffix-वर्तन-अपडेट-domain_suffix-behavior-update) पहा.

**2**:

[स्थलांतर](/migration/#windows-वर-process_path-फॉरमॅट-अपडेट-process_path-format-update-on-windows) पहा.

**3**:

नवीन DNS वैशिष्ट्यामुळे **DNS लीक** वापरून चिनी वेबसाइट अधिक अचूकपणे बायपास करता येतात. ही पद्धत वापरत असल्यास साधे स्थानिक DNS वापरू नका.

[जुनी पत्ता फिल्टर फील्ड](/configuration/dns/rule#लेगसी-ॲड्रेस-फिल्टर-फील्ड-legacy-address-filter-fields) पहा.

[क्लायंटचे उदाहरण](/manual/proxy/client#चीनी-वापरकर्त्यांसाठी-ट्रॅफिक-बायपास-वापर-traffic-bypass-usage-for-chinese-users) अद्यतनित केले आहे.

#### 1.8.5

* दुरुस्त्या आणि सुधारणा

#### 1.8.4

* दुरुस्त्या आणि सुधारणा

#### 1.8.2

* दुरुस्त्या आणि सुधारणा

#### 1.8.1

* दुरुस्त्या आणि सुधारणा

### 1.8.0

* दुरुस्त्या आणि सुधारणा

1.7 नंतरचे महत्त्वाचे बदल:

* कॅशे फाइलचे सेटिंग Clash API मधून स्वतंत्र पर्यायांमध्ये स्थलांतरित करा **1**
* [नियम संच](/configuration/rule-set/) सादर करा **2**
* `sing-box geoip`, `sing-box geosite` आणि `sing-box rule-set` कमांड जोडा **3**
* एका तार्किक नियमात दुसरा तार्किक नियम वापरण्याची परवानगी द्या **4**
* `source_ip_is_private` आणि `ip_is_private` हे नियम स्वतंत्र करा **5**
* JSON डिकोड करताना येणाऱ्या त्रुटी संदेशात संदर्भ जोडा **6**
* अंतर्गत fake-ip क्वेरी नाकारा **7**
* TUN आणि WireGuard सिस्टम इंटरफेससाठी GSO समर्थन जोडा **8**
* URLTest आउटबाउंडसाठी `idle_timeout` जोडा **9**
* लूपबॅक ओळखण्याची साधी सुविधा जोडा
* निष्क्रिय कनेक्शनचा मेमरी वापर कमी करा
* uTLS 1.5.4 वर अद्यतनित करा **10**
* अवलंबित लायब्ररी अद्यतनित करा **11**

**1**:

[कॅशे फाइल](/configuration/experimental/cache-file/) आणि [स्थलांतर](/migration/#clash-api-मधून-स्वतंत्र-पर्यायांमध्ये-कॅश-फाइल-स्थलांतरित-करा-migrate-cache-file-from-clash-api-to-independent-options) पहा.

**2**:

नियम संच म्हणजे नियमांचा स्वतंत्र संग्रह. कामगिरी सुधारण्यासाठी तो बायनरी स्वरूपात संकलित करता येतो. जुन्या GeoIP आणि Geosite संसाधनांच्या तुलनेत यात अधिक प्रकारचे नियम समाविष्ट करता येतात. तो जलद लोड होतो, कमी मेमरी वापरतो आणि आपोआप अद्यतनित होतो.

[रूट#rule_set](/configuration/route/#rule_set), [रूट नियम](/configuration/route/rule/), [DNS नियम](/configuration/dns/rule/), [नियम संच](/configuration/rule-set/), [स्रोत फॉरमॅट](/configuration/rule-set/source-format/) आणि [हेडलेस नियम](/configuration/rule-set/headless-rule/) पहा.

GEO संसाधनांच्या स्थलांतरासाठी [GeoIP चे नियम संचांमध्ये स्थलांतर करा](/migration/#geoip-रूल-सेटमध्ये-स्थलांतरित-करा-migrate-geoip-to-rule-sets) आणि [Geosite चे नियम संचांमध्ये स्थलांतर करा](/migration/#geosite-रूल-सेटमध्ये-स्थलांतरित-करा-migrate-geosite-to-rule-sets) पहा.

**3**:

नवीन कमांड GeoIP, Geosite आणि नियम संचांची संसाधने व्यवस्थापित करतात आणि GEO संसाधने नियम संचांमध्ये स्थलांतरित करण्यात तुम्हाला मदत करतात.

**4**:

रूट नियम, DNS नियम आणि नवीन हेडलेस नियम यांमधील तार्किक नियमांत आता इतर तार्किक नियम समाविष्ट करता येतात.

**5**:

GeoIP मध्ये `private` नावाचा देश कधीच नव्हता. प्रत्यक्षात ही सुविधा V2Ray मध्येच लागू केली होती. GeoIP कालबाह्य झाल्यामुळे आम्ही हा नियम स्वतंत्र केला आहे. [स्थलांतर](/migration/#geoip-रूल-सेटमध्ये-स्थलांतरित-करा-migrate-geoip-to-rule-sets) पहा.

**6**:

JSON पार्स करतानाच्या त्रुटींमध्ये आता सध्याच्या कीचा पाथ दिसेल. हा बदल फक्त Go 1.21+ वापरून संकलित केल्यास लागू होतो.

**7**:

आता सर्व अंतर्गत DNS क्वेरी `server` चा प्रकार `fakeip` असलेले DNS नियम वगळतात. यापुढे `fakeip` हा डिफॉल्ट DNS सर्व्हर म्हणून वापरता येणार नाही.

हा बदल चुकीचा वापर थांबवण्यासाठी आहे. साधारणपणे तुम्हाला काहीही करावे लागणार नाही.

**8**:

[TUN](/configuration/inbound/tun/) इनबाउंड आणि [WireGuard](/configuration/outbound/wireguard/) आउटबाउंड पहा.

**9**:

URLTest ठरावीक काळ निष्क्रिय राहिल्यास विलंब मोजण्याची नियोजित चाचणी तात्पुरती थांबवली जाईल.

**10**:

काही नवीन [फिंगरप्रिंट](/configuration/shared/tls#utls) जोडले आहेत. तसेच या आवृत्तीपासून uTLS साठी किमान Go 1.20 आवश्यक आहे.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` आणि `wireguard-go` नवीनतम आवृत्तीवर, `quic-go` हे `0.40.1` वर आणि `gvisor` हे `20231204.0` वर अद्यतनित केले

#### 1.8.0-rc.11

* दुरुस्त्या आणि सुधारणा

#### 1.7.8

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-rc.10

* दुरुस्त्या आणि सुधारणा

#### 1.7.7

* V2Ray ट्रान्सपोर्टमध्ये `path` च्या पडताळणीतील त्रुटी दुरुस्त करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[V2Ray ट्रान्सपोर्ट](/configuration/shared/v2ray-transport/) पहा.

#### 1.8.0-rc.7

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-rc.3

* V2Ray ट्रान्सपोर्टमध्ये `path` च्या पडताळणीतील त्रुटी दुरुस्त करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[V2Ray ट्रान्सपोर्ट](/configuration/shared/v2ray-transport/) पहा.

#### 1.7.6

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-rc.1

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-beta.9

* लूपबॅक ओळखण्याची साधी सुविधा जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.7.5

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-alpha.17

* TUN आणि WireGuard सिस्टम इंटरफेससाठी GSO समर्थन जोडा **1**
* uTLS 1.5.4 वर अद्यतनित करा **2**
* अवलंबित लायब्ररी अद्यतनित करा **3**
* दुरुस्त्या आणि सुधारणा

**1**:

[TUN](/configuration/inbound/tun/) इनबाउंड आणि [WireGuard](/configuration/outbound/wireguard/) आउटबाउंड पहा.

**2**:

काही नवीन [फिंगरप्रिंट](/configuration/shared/tls#utls) जोडले आहेत. तसेच या आवृत्तीपासून uTLS साठी किमान Go 1.20 आवश्यक आहे.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` आणि `wireguard-go` नवीनतम आवृत्तीवर आणि `gvisor` हे `20231204.0` वर अद्यतनित केले

यामुळे काही गोष्टी काम करेनाशा होऊ शकतात. शुभेच्छा!

#### 1.7.4

* दुरुस्त्या आणि सुधारणा

_बराच काळ वाट पाहावी लागल्याने ही आवृत्ती प्रकाशित करण्यासाठी आम्ही आता Apple App Store च्या मंजुरीची वाट पाहणार नाही. त्यामुळे Apple प्लॅटफॉर्मवरील अद्यतनांना उशीर होईल._

#### 1.8.0-alpha.16

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-alpha.15

* काही गोंधळात टाकणारे बदल **1**
* दुरुस्त्या आणि सुधारणा

**1**:

निष्क्रिय कनेक्शनचा मेमरी वापर कमी करण्यासाठी केलेला हा बदल पुढील प्रोटोकॉलना लागू होऊ शकतो :

| प्रोटोकॉल | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP प्रॉक्सी सर्व्हर | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| मल्टिप्लेक्स | ✗ | ✓ |
| साधे TLS (अतिरिक्त उपप्रोटोकॉलशिवाय Trojan/VLESS) | ✓ | /                |
| इतर प्रोटोकॉल | ✗ | ✗ |

त्याच वेळी सध्या चालू असलेले सर्व काही बंद पडण्याची शक्यता आहे. या आवृत्तीत आढळणाऱ्या समस्या कृपया आवर्जून कळवा.

#### 1.8.0-alpha.13

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-alpha.10

* URLTest आउटबाउंडसाठी `idle_timeout` जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

URLTest ठरावीक काळ निष्क्रिय राहिल्यास विलंब मोजण्याची नियोजित चाचणी तात्पुरती थांबवली जाईल.

#### 1.7.2

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-alpha.8

* JSON डिकोड करताना येणाऱ्या त्रुटी संदेशात संदर्भ जोडा **1**
* अंतर्गत fake-ip क्वेरी नाकारा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

JSON पार्स करतानाच्या त्रुटींमध्ये आता सध्याच्या कीचा पाथ दिसेल. हा बदल फक्त Go 1.21+ वापरून संकलित केल्यास लागू होतो.

**2**:

आता सर्व अंतर्गत DNS क्वेरी `server` चा प्रकार `fakeip` असलेले DNS नियम वगळतात. यापुढे `fakeip` हा डिफॉल्ट DNS सर्व्हर म्हणून वापरता येणार नाही.

हा बदल चुकीचा वापर थांबवण्यासाठी आहे. साधारणपणे तुम्हाला काहीही करावे लागणार नाही.

#### 1.8.0-alpha.7

* दुरुस्त्या आणि सुधारणा

#### 1.7.1

* दुरुस्त्या आणि सुधारणा

#### 1.8.0-alpha.6

* नियम संचांच्या जुळणीची पद्धत दुरुस्त करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

आता `rule_set` नियम आयटममधील नियमांना सरसकट AND तर्क लावण्याऐवजी ते नियम संच वापरणाऱ्या नियमात विलीन झाल्याचे मानता येते.

#### 1.8.0-alpha.5

* नियम संच समांतरपणे सुरू करा
* `source_ip_is_private` आणि `ip_is_private` हे नियम स्वतंत्र करा **1**

**1**:

GeoIP मध्ये `private` नावाचा देश कधीच नव्हता. प्रत्यक्षात ही सुविधा V2Ray मध्येच लागू केली होती. GeoIP कालबाह्य झाल्यामुळे आम्ही हा नियम स्वतंत्र केला आहे. [स्थलांतर](/migration/#geoip-रूल-सेटमध्ये-स्थलांतरित-करा-migrate-geoip-to-rule-sets) पहा.

#### 1.8.0-alpha.1

* कॅशे फाइलचे सेटिंग Clash API मधून स्वतंत्र पर्यायांमध्ये स्थलांतरित करा **1**
* [नियम संच](/configuration/rule-set/) सादर करा **2**
* `sing-box geoip`, `sing-box geosite` आणि `sing-box rule-set` कमांड जोडा **3**
* एका तार्किक नियमात दुसरा तार्किक नियम वापरण्याची परवानगी द्या **4**

**1**:

[कॅशे फाइल](/configuration/experimental/cache-file/) आणि [स्थलांतर](/migration/#clash-api-मधून-स्वतंत्र-पर्यायांमध्ये-कॅश-फाइल-स्थलांतरित-करा-migrate-cache-file-from-clash-api-to-independent-options) पहा.

**2**:

नियम संच म्हणजे नियमांचा स्वतंत्र संग्रह. कामगिरी सुधारण्यासाठी तो बायनरी स्वरूपात संकलित करता येतो. जुन्या GeoIP आणि Geosite संसाधनांच्या तुलनेत यात अधिक प्रकारचे नियम समाविष्ट करता येतात. तो जलद लोड होतो, कमी मेमरी वापरतो आणि आपोआप अद्यतनित होतो.

[रूट#rule_set](/configuration/route/#rule_set), [रूट नियम](/configuration/route/rule/), [DNS नियम](/configuration/dns/rule/), [नियम संच](/configuration/rule-set/), [स्रोत फॉरमॅट](/configuration/rule-set/source-format/) आणि [हेडलेस नियम](/configuration/rule-set/headless-rule/) पहा.

GEO संसाधनांच्या स्थलांतरासाठी [GeoIP चे नियम संचांमध्ये स्थलांतर करा](/migration/#geoip-रूल-सेटमध्ये-स्थलांतरित-करा-migrate-geoip-to-rule-sets) आणि [Geosite चे नियम संचांमध्ये स्थलांतर करा](/migration/#geosite-रूल-सेटमध्ये-स्थलांतरित-करा-migrate-geosite-to-rule-sets) पहा.

**3**:

नवीन कमांड GeoIP, Geosite आणि नियम संचांची संसाधने व्यवस्थापित करतात आणि GEO संसाधने नियम संचांमध्ये स्थलांतरित करण्यात तुम्हाला मदत करतात.

**4**:

रूट नियम, DNS नियम आणि नवीन हेडलेस नियम यांमधील तार्किक नियमांत आता इतर तार्किक नियम समाविष्ट करता येतात.

### 1.7.0

* दुरुस्त्या आणि सुधारणा

1.6 नंतरचे महत्त्वाचे बदल:

* TUN इनबाउंडसाठी [रूट वगळण्याचे समर्थन](/configuration/inbound/tun/) जोडा
* `udp_disable_domain_unmapping` हा [इनबाउंड लिसन पर्याय](/configuration/shared/listen/) जोडा **1**
* [HTTPUpgrade V2Ray ट्रान्सपोर्ट](/configuration/shared/v2ray-transport/#httpupgrade) समर्थन जोडा **2**
* मल्टिप्लेक्स आणि UoT सर्व्हर इनबाउंडमध्ये स्थलांतरित करा **3**
* मल्टिप्लेक्ससाठी TCP Brutal समर्थन जोडा **4**
* `wifi_ssid` आणि `wifi_bssid` रूट व DNS नियम जोडा **5**
* quic-go v0.40.0 वर अद्यतनित करा
* gVisor 20231113.0 वर अद्यतनित करा

**1**:

हा पर्याय सक्षम असल्यास डोमेनला उद्देशून केलेल्या UDP प्रॉक्सी विनंतीच्या प्रतिसादात मॅप केलेल्या डोमेनऐवजी पॅकेटचा मूळ पत्ता पाठवला जाईल.

डोमेन पत्ता असलेली UDP पॅकेट स्वीकारू न शकणाऱ्या Surge सारख्या क्लायंटशी सुसंगतता राखण्यासाठी हा पर्याय वापरला जातो.

**2**:

V2Ray 5.10.0 मध्ये सादर केले.

नवीन HTTPUpgrade ट्रान्सपोर्टची कामगिरी WebSocket पेक्षा चांगली आहे आणि तो CDN च्या गैरवापरासाठी अधिक योग्य आहे.

**3**:

1.7.0 पासून मल्टिप्लेक्सिंग समर्थन डिफॉल्टनुसार सक्षम नसते. ते इनबाउंड पर्यायांमध्ये स्पष्टपणे सक्षम करावे लागते.

**4**

TCP मधील Hysteria Brutal कंजेशन कंट्रोल अल्गोरिदम. Linux सर्व्हरवर कर्नल मॉड्यूल इंस्टॉल करणे आवश्यक आहे. तपशिलांसाठी [TCP Brutal](/configuration/shared/tcp-brutal/) पहा.

**5**:

फक्त Android आणि Apple प्लॅटफॉर्मवरील ग्राफिकल क्लायंटमध्ये समर्थित.

#### 1.7.0-rc.3

* दुरुस्त्या आणि सुधारणा

#### 1.6.7

* macOS: स्वतंत्र ग्राफिकल क्लायंटमध्ये SystemExtension अनइंस्टॉल करण्यासाठी बटण जोडा
* TUIC/Hysteria2 इनबाउंडमध्ये UDP वापरकर्त्याचा संदर्भ गहाळ होण्याची समस्या दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.7.0-rc.2

* TUIC/Hysteria2 इनबाउंडमध्ये UDP वापरकर्त्याचा संदर्भ गहाळ होण्याची समस्या दुरुस्त करा
* macOS: स्वतंत्र ग्राफिकल क्लायंटमध्ये SystemExtension अनइंस्टॉल करण्यासाठी बटण जोडा

#### 1.6.6

* दुरुस्त्या आणि सुधारणा

#### 1.7.0-rc.1

* दुरुस्त्या आणि सुधारणा

#### 1.7.0-beta.5

* gVisor 20231113.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.7.0-beta.4

* `wifi_ssid` आणि `wifi_bssid` रूट व DNS नियम जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

फक्त Android आणि Apple प्लॅटफॉर्मवरील ग्राफिकल क्लायंटमध्ये समर्थित.

#### 1.7.0-beta.3

* शून्य TTL चुकून रीसेट होण्याची समस्या दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.6.5

* TUIC इनबाउंडचे प्रमाणीकरण अयशस्वी झाल्यावर होणारा क्रॅश दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.7.0-beta.2

* TUIC इनबाउंडचे प्रमाणीकरण अयशस्वी झाल्यावर होणारा क्रॅश दुरुस्त करा
* quic-go v0.40.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.6.4

* दुरुस्त्या आणि सुधारणा

#### 1.7.0-beta.1

* दुरुस्त्या आणि सुधारणा

#### 1.6.3

* iOS/Android: प्रोफाइल आपोआप अद्यतनित होण्यातील त्रुटी दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.7.0-alpha.11

* iOS/Android: प्रोफाइल आपोआप अद्यतनित होण्यातील त्रुटी दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.7.0-alpha.10

* TLS सह tcp-brutal काम करत नसल्याची समस्या दुरुस्त करा
* काही परिस्थितींमध्ये Android क्लायंट बंद न होण्याची समस्या दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.6.2

* दुरुस्त्या आणि सुधारणा

#### 1.6.1

* आमचा [Android क्लायंट](/clients/android/) आता Google Play Store वर उपलब्ध आहे ▶️
* दुरुस्त्या आणि सुधारणा

#### 1.7.0-alpha.6

* दुरुस्त्या आणि सुधारणा

#### 1.7.0-alpha.4

* मल्टिप्लेक्स आणि UoT सर्व्हर इनबाउंडमध्ये स्थलांतरित करा **1**
* मल्टिप्लेक्ससाठी TCP Brutal समर्थन जोडा **2**

**1**:

1.7.0 पासून मल्टिप्लेक्सिंग समर्थन डिफॉल्टनुसार सक्षम नसते. ते इनबाउंड पर्यायांमध्ये स्पष्टपणे सक्षम करावे लागते.

**2**

TCP मधील Hysteria Brutal कंजेशन कंट्रोल अल्गोरिदम. Linux सर्व्हरवर कर्नल मॉड्यूल इंस्टॉल करणे आवश्यक आहे. तपशिलांसाठी [TCP Brutal](/configuration/shared/tcp-brutal/) पहा.

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ट्रान्सपोर्ट](/configuration/shared/v2ray-transport/#httpupgrade) समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

V2Ray 5.10.0 मध्ये सादर केले.

नवीन HTTPUpgrade ट्रान्सपोर्टची कामगिरी WebSocket पेक्षा चांगली आहे आणि तो CDN च्या गैरवापरासाठी अधिक योग्य आहे.

### 1.6.0

* दुरुस्त्या आणि सुधारणा

1.5 नंतरचे महत्त्वाचे बदल:

* आमचा [Apple tvOS क्लायंट](/clients/apple/) आता App Store वर उपलब्ध आहे 🍎
* TUIC आणि Hysteria2 साठी BBR कंजेशन कंट्रोल अद्यतनित करा **1**
* Hysteria2 साठी brutal कंजेशन कंट्रोल अद्यतनित करा
* Hysteria2 साठी `brutal_debug` पर्याय जोडा
* जुना Hysteria प्रोटोकॉल अद्यतनित करा **2**
* स्वयं-स्वाक्षरीसाठी TLS की जोडी तयार करण्याची कमांड जोडा
* करारानुसार [कालबाह्य वैशिष्ट्ये](/deprecated/) काढून टाका

**1**:

Golang मधील BBR कंजेशन कंट्रोलच्या सध्याच्या कोणत्याही अंमलबजावणीचे पुनरावलोकन किंवा युनिट चाचणी झालेली नाही. या अद्यतनाचा उद्देश जुन्या अंमलबजावणीतील एकाधिक प्रेषणांशी संबंधित त्रुटी दूर करणे हा आहे. यामुळे नवीन समस्या उद्भवू शकतात.

**2**

मूळ लेखकाशी झालेल्या चर्चेनुसार जुन्या प्रोटोकॉलचे (Hysteria 1) brutal CC आणि QUIC प्रोटोकॉल पॅरामीटर Hysteria 2 शी सुसंगत केले आहेत

#### 1.7.0-alpha.2

* 1.7.0-alpha.1 मध्ये आलेल्या त्रुटी दुरुस्त करा

#### 1.7.0-alpha.1

* TUN इनबाउंडसाठी [रूट वगळण्याचे समर्थन](/configuration/inbound/tun/) जोडा
* `udp_disable_domain_unmapping` हा [इनबाउंड लिसन पर्याय](/configuration/shared/listen/) जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

हा पर्याय सक्षम असल्यास डोमेनला उद्देशून केलेल्या UDP प्रॉक्सी विनंतीच्या प्रतिसादात मॅप केलेल्या डोमेनऐवजी पॅकेटचा मूळ पत्ता पाठवला जाईल.

डोमेन पत्ता असलेली UDP पॅकेट स्वीकारू न शकणाऱ्या Surge सारख्या क्लायंटशी सुसंगतता राखण्यासाठी हा पर्याय वापरला जातो.

#### 1.5.5

* Linux साठी IPv6 `auto_route` दुरुस्त करा **1**
* जुन्या Windows आणि macOS सिस्टमसाठी लेगसी बिल्ड जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

`auto_route` सक्षम आणि `strict_route` अक्षम असताना आता बाहेरील IPv6 पत्त्यांवरून डिव्हाइसशी संपर्क साधता येतो.

**2**:

यासाठी Go 1.20 वापरून बिल्ड केले आहे. Windows 7, 8, Server 2008, Server 2012 आणि macOS 10.13 High Sierra, 10.14 Mojave वर चालणारी ही Go ची शेवटची आवृत्ती आहे.

#### 1.6.0-rc.4

* दुरुस्त्या आणि सुधारणा

#### 1.6.0-rc.1

* जुन्या Windows आणि macOS सिस्टमसाठी लेगसी बिल्ड जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

यासाठी Go 1.20 वापरून बिल्ड केले आहे. Windows 7, 8, Server 2008, Server 2012 आणि macOS 10.13 High Sierra, 10.14 Mojave वर चालणारी ही Go ची शेवटची आवृत्ती आहे.

#### 1.6.0-beta.4

* Linux साठी IPv6 `auto_route` दुरुस्त करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

`auto_route` सक्षम आणि `strict_route` अक्षम असताना आता बाहेरील IPv6 पत्त्यांवरून डिव्हाइसशी संपर्क साधता येतो.

#### 1.5.4

* arm32 डिव्हाइसवरील Clash कॅशेचा क्रॅश दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.6.0-beta.3

* जुना Hysteria प्रोटोकॉल अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**

मूळ लेखकाशी झालेल्या चर्चेनुसार जुन्या प्रोटोकॉलचे (Hysteria 1) brutal CC आणि QUIC प्रोटोकॉल पॅरामीटर Hysteria 2 शी सुसंगत केले आहेत

#### 1.6.0-beta.2

* स्वयं-स्वाक्षरीसाठी TLS की जोडी तयार करण्याची कमांड जोडा
* Hysteria2 साठी brutal कंजेशन कंट्रोल अद्यतनित करा
* arm32 डिव्हाइसवरील Clash कॅशेचा क्रॅश दुरुस्त करा
* golang.org/x/net v0.17.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.6.0-beta.3

* जुना Hysteria प्रोटोकॉल अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**

मूळ लेखकाशी झालेल्या चर्चेनुसार जुन्या प्रोटोकॉलचे (Hysteria 1) brutal CC आणि QUIC प्रोटोकॉल पॅरामीटर Hysteria 2 शी सुसंगत केले आहेत

#### 1.6.0-beta.2

* स्वयं-स्वाक्षरीसाठी TLS की जोडी तयार करण्याची कमांड जोडा
* Hysteria2 साठी brutal कंजेशन कंट्रोल अद्यतनित करा
* arm32 डिव्हाइसवरील Clash कॅशेचा क्रॅश दुरुस्त करा
* golang.org/x/net v0.17.0 वर अद्यतनित करा
* दुरुस्त्या आणि सुधारणा

#### 1.5.3

* Android 14 शी सुसंगततेच्या समस्या दुरुस्त करा
* दुरुस्त्या आणि सुधारणा

#### 1.6.0-beta.1

* दुरुस्त्या आणि सुधारणा

#### 1.6.0-alpha.5

* Android 14 शी सुसंगततेच्या समस्या दुरुस्त करा
* TUIC आणि Hysteria2 साठी BBR कंजेशन कंट्रोल अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

Golang मधील BBR कंजेशन कंट्रोलच्या सध्याच्या कोणत्याही अंमलबजावणीचे पुनरावलोकन किंवा युनिट चाचणी झालेली नाही. या अद्यतनाचा उद्देश 1.6.0-alpha.1 मध्ये सादर केलेल्या नवीन अंमलबजावणीतील मेमरी लीक दुरुस्त करणे हा आहे. यामुळे नवीन समस्या उद्भवू शकतात.

#### 1.6.0-alpha.4

* Hysteria2 साठी `brutal_debug` पर्याय जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.5.2

* आमचा [Apple tvOS क्लायंट](/clients/apple/) आता App Store वर उपलब्ध आहे 🍎
* दुरुस्त्या आणि सुधारणा

#### 1.6.0-alpha.3

* दुरुस्त्या आणि सुधारणा

#### 1.6.0-alpha.2

* दुरुस्त्या आणि सुधारणा

#### 1.5.1

* दुरुस्त्या आणि सुधारणा

#### 1.6.0-alpha.1

* TUIC आणि Hysteria2 साठी BBR कंजेशन कंट्रोल अद्यतनित करा **1**
* quic-go v0.39.0 वर अद्यतनित करा
* gVisor 20230814.0 वर अद्यतनित करा
* करारानुसार [कालबाह्य वैशिष्ट्ये](/deprecated/) काढून टाका
* दुरुस्त्या आणि सुधारणा

**1**:

Golang मधील BBR कंजेशन कंट्रोलच्या सध्याच्या कोणत्याही अंमलबजावणीचे पुनरावलोकन किंवा युनिट चाचणी झालेली नाही. या अद्यतनाचा उद्देश जुन्या अंमलबजावणीतील एकाधिक प्रेषणांशी संबंधित त्रुटी दूर करणे हा आहे. यामुळे नवीन समस्या उद्भवू शकतात.

### 1.5.0

* दुरुस्त्या आणि सुधारणा

1.4 नंतरचे महत्त्वाचे बदल:

* TLS [ECH सर्व्हर](/configuration/shared/tls/) समर्थन जोडा
* TLS ECH क्लायंट कॉन्फिगरेशन सुधारा
* TLS ECH की जोडी तयार करण्याचे साधन जोडा **1**
* QUIC वर आधारित प्रोटोकॉलसाठी TLS ECH समर्थन जोडा **2**
* HTTP इनबाउंडमधील `set_system_proxy` पर्यायासाठी KDE समर्थन जोडा
* Hysteria2 प्रोटोकॉलचे समर्थन जोडा **3**
* `Selector` आणि `URLTest` आउटबाउंडसाठी `interrupt_exist_connections` पर्याय जोडा **4**
* ACME TLS प्रमाणपत्र जारीकर्त्यासाठी DNS01 चॅलेंजचे समर्थन जोडा **5**
* `merge` कमांड जोडा **6**
* [कालबाह्य वैशिष्ट्ये](/deprecated/) चिन्हांकित करा

**1**:

कमांड : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC` आणि `V2ray QUIC transport` यांसह सर्व इनबाउंड आणि आउटबाउंड समर्थित आहेत.

**3**:

[Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/) आणि [Hysteria2 आउटबाउंड](/configuration/outbound/hysteria2/) पहा

प्रोटोकॉलच्या वर्णनासाठी [https://v2.hysteria.network](https://v2.hysteria.network) पहा

**4**:

निवडलेला आउटबाउंड बदलल्यावर विद्यमान कनेक्शन खंडित करा.

या सेटिंगचा परिणाम फक्त इनबाउंड कनेक्शनवर होतो. अंतर्गत कनेक्शन नेहमीच खंडित केली जातील.

**5**:

फक्त `Alibaba Cloud DNS` आणि `Cloudflare` समर्थित आहेत. [ACME फील्ड](/configuration/shared/tls#acme-फील्ड-acme-fields) आणि [DNS01 चॅलेंज फील्ड](/configuration/shared/dns01_challenge/) पहा.

**6**:

ही कमांड कॉन्फिगरेशन फाइलमध्ये दिलेल्या पाथवरील संसाधनेही वाचते आणि त्या पाथच्या जागी संसाधने थेट कॉन्फिगरेशनमध्ये समाविष्ट करते. उदाहरणार्थ, TLS प्रमाणपत्रे किंवा SSH खाजगी की.

#### 1.5.0-rc.6

* दुरुस्त्या आणि सुधारणा

#### 1.4.6

* दुरुस्त्या आणि सुधारणा

#### 1.5.0-rc.5

* SOCKS5 इनबाउंडमधील अयोग्य प्रमाणीकरणाची सुरक्षा त्रुटी दुरुस्त केली
* दुरुस्त्या आणि सुधारणा

**सुरक्षाविषयक सूचना**

या अद्यतनात sing-box च्या SOCKS इनबाउंडमधील अयोग्य प्रमाणीकरणाची सुरक्षा त्रुटी दुरुस्त केली आहे. या त्रुटीमुळे हल्लेखोर खास विनंत्या तयार करून वापरकर्ता प्रमाणीकरण बायपास करू शकतो. असुरक्षित वातावरणात वापरकर्ता प्रमाणीकरण असलेले SOCKS सर्व्हर उपलब्ध करून देणाऱ्या सर्व वापरकर्त्यांनी ताबडतोब अद्यतनित करावे.

#### 1.4.5

* SOCKS5 इनबाउंडमधील अयोग्य प्रमाणीकरणाची सुरक्षा त्रुटी दुरुस्त केली
* दुरुस्त्या आणि सुधारणा

**सुरक्षाविषयक सूचना**

या अद्यतनात sing-box च्या SOCKS इनबाउंडमधील अयोग्य प्रमाणीकरणाची सुरक्षा त्रुटी दुरुस्त केली आहे. या त्रुटीमुळे हल्लेखोर खास विनंत्या तयार करून वापरकर्ता प्रमाणीकरण बायपास करू शकतो. असुरक्षित वातावरणात वापरकर्ता प्रमाणीकरण असलेले SOCKS सर्व्हर उपलब्ध करून देणाऱ्या सर्व वापरकर्त्यांनी ताबडतोब अद्यतनित करावे.

#### 1.5.0-rc.3

* दुरुस्त्या आणि सुधारणा

#### 1.5.0-beta.12

* `merge` कमांड जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

ही कमांड कॉन्फिगरेशन फाइलमध्ये दिलेल्या पाथवरील संसाधनेही वाचते आणि त्या पाथच्या जागी संसाधने थेट कॉन्फिगरेशनमध्ये समाविष्ट करते. उदाहरणार्थ, TLS प्रमाणपत्रे किंवा SSH खाजगी की.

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

* ACME TLS प्रमाणपत्र जारीकर्त्यासाठी DNS01 चॅलेंजचे समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

फक्त `Alibaba Cloud DNS` आणि `Cloudflare` समर्थित आहेत. [ACME फील्ड](/configuration/shared/tls#acme-फील्ड-acme-fields) आणि [DNS01 चॅलेंज फील्ड](/configuration/shared/dns01_challenge/) पहा.

#### 1.5.0-beta.10

* `Selector` आणि `URLTest` आउटबाउंडसाठी `interrupt_exist_connections` पर्याय जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

निवडलेला आउटबाउंड बदलल्यावर विद्यमान कनेक्शन खंडित करा.

या सेटिंगचा परिणाम फक्त इनबाउंड कनेक्शनवर होतो. अंतर्गत कनेक्शन नेहमीच खंडित केली जातील.

#### 1.4.3

* दुरुस्त्या आणि सुधारणा

#### 1.5.0-beta.8

* दुरुस्त्या आणि सुधारणा

#### 1.4.2

* दुरुस्त्या आणि सुधारणा

#### 1.5.0-beta.6

* अधिकृत Hysteria2 सर्व्हर आणि क्लायंटशी सुसंगततेच्या समस्या दुरुस्त करा
* दुरुस्त्या आणि सुधारणा
* [कालबाह्य वैशिष्ट्ये](/deprecated/) चिन्हांकित करा

#### 1.5.0-beta.3

* दुरुस्त्या आणि सुधारणा
* Hysteria2 दस्तऐवज अद्यतनित केले **1**

**1**:

`fastOpen=false` किंवा UDP MTU >= 1200 वापरताना अधिकृत Hysteria2 सर्व्हर आणि क्लायंटसोबत येणाऱ्या सुसंगततेच्या समस्यांबद्दल टीपा जोडल्या आहेत.

#### 1.5.0-beta.2

* Hysteria2 प्रोटोकॉलचे समर्थन जोडा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

[Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/) आणि [Hysteria2 आउटबाउंड](/configuration/outbound/hysteria2/) पहा

प्रोटोकॉलच्या वर्णनासाठी [https://v2.hysteria.network](https://v2.hysteria.network) पहा

#### 1.5.0-beta.1

* TLS [ECH सर्व्हर](/configuration/shared/tls/) समर्थन जोडा
* TLS ECH क्लायंट कॉन्फिगरेशन सुधारा
* TLS ECH की जोडी तयार करण्याचे साधन जोडा **1**
* QUIC वर आधारित प्रोटोकॉलसाठी TLS ECH समर्थन जोडा **2**
* HTTP इनबाउंडमधील `set_system_proxy` पर्यायासाठी KDE समर्थन जोडा

**1**:

कमांड : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria`, `TUIC` आणि `V2ray QUIC transport` यांसह सर्व इनबाउंड आणि आउटबाउंड समर्थित आहेत.

#### 1.4.1

* दुरुस्त्या आणि सुधारणा

### 1.4.0

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

1.3 नंतरचे महत्त्वाचे बदल:

* TUIC समर्थन जोडा **1**
* TUIC क्लायंटसाठी `udp_over_stream` पर्याय जोडा **2**
* MultiPath TCP समर्थन जोडा **3**
* tun इनबाउंडसाठी `include_interface` आणि `exclude_interface` पर्याय जोडा
* नेटवर्क उपलब्ध नसताना किंवा डिव्हाइस निष्क्रिय असताना नियमितपणे होणारी कामे तात्पुरती थांबवा
* Android आणि Apple प्लॅटफॉर्मवरील क्लायंट सुधारा

*1*:

[TUIC इनबाउंड](/configuration/inbound/tuic/) आणि [TUIC आउटबाउंड](/configuration/outbound/tuic/) पहा

**2**:

हे [UDP over TCP प्रोटोकॉलचे](/configuration/shared/udp-over-tcp/) TUIC साठीचे रूपांतर आहे. TUIC मध्ये उपलब्ध नसलेला, QUIC स्ट्रीमवर आधारित UDP रिले मोड पुरवण्यासाठी ते तयार केले आहे. हा अतिरिक्त प्रोटोकॉल असल्यामुळे सर्व्हर म्हणून sing-box किंवा या प्रोटोकॉलशी सुसंगत असलेला दुसरा प्रोग्राम वापरावा लागेल.

सामान्य UDP प्रॉक्सीच्या वापरात या मोडचा फायदा होत नाही. तो फक्त सतत प्रवाहित होणारे UDP ट्रॅफिक (प्रामुख्याने QUIC स्ट्रीम) रिले करण्यासाठी वापरावा.

*3*:

sing-box संकलित करण्यासाठी Go 1.21 वापरणे आवश्यक आहे.

#### 1.4.0-rc.3

* दुरुस्त्या आणि सुधारणा

#### 1.4.0-rc.2

* दुरुस्त्या आणि सुधारणा

#### 1.4.0-rc.1

* TUIC UDP दुरुस्त करा

#### 1.4.0-beta.6

* TUIC क्लायंटसाठी `udp_over_stream` पर्याय जोडा **1**
* tun इनबाउंडसाठी `include_interface` आणि `exclude_interface` पर्याय जोडा
* दुरुस्त्या आणि सुधारणा

**1**:

हे [UDP over TCP प्रोटोकॉलचे](/configuration/shared/udp-over-tcp/) TUIC साठीचे रूपांतर आहे. TUIC मध्ये उपलब्ध नसलेला, QUIC स्ट्रीमवर आधारित UDP रिले मोड पुरवण्यासाठी ते तयार केले आहे. हा अतिरिक्त प्रोटोकॉल असल्यामुळे सर्व्हर म्हणून sing-box किंवा या प्रोटोकॉलशी सुसंगत असलेला दुसरा प्रोग्राम वापरावा लागेल.

सामान्य UDP प्रॉक्सीच्या वापरात या मोडचा फायदा होत नाही. तो फक्त सतत प्रवाहित होणारे UDP ट्रॅफिक (प्रामुख्याने QUIC स्ट्रीम) रिले करण्यासाठी वापरावा.

#### 1.4.0-beta.5

* दुरुस्त्या आणि सुधारणा

#### 1.4.0-beta.4

* ग्राफिकल क्लायंट : कोणते गट विस्तारले आहेत ते जतन करा
* दुरुस्त्या आणि सुधारणा

#### 1.4.0-beta.3

* दुरुस्त्या आणि सुधारणा

#### 1.4.0-beta.2

* MultiPath TCP समर्थन जोडा **1**
* मूळ प्रकल्पातील बदलांमुळे Go 1.18 आणि 1.19 साठी QUIC समर्थन बंद करा
* दुरुस्त्या आणि सुधारणा

*1*:

sing-box संकलित करण्यासाठी Go 1.21 वापरणे आवश्यक आहे.

#### 1.4.0-beta.1

* TUIC समर्थन जोडा **1**
* नेटवर्क उपलब्ध नसताना किंवा डिव्हाइस निष्क्रिय असताना नियमितपणे होणारी कामे तात्पुरती थांबवा
* दुरुस्त्या आणि सुधारणा

*1*:

[TUIC इनबाउंड](/configuration/inbound/tuic/) आणि [TUIC आउटबाउंड](/configuration/outbound/tuic/) पहा

#### 1.3.6

* दुरुस्त्या आणि सुधारणा

#### 1.3.5

* दुरुस्त्या आणि सुधारणा
* आमची [Apple tvOS](/clients/apple/) क्लायंट ॲप सादर करा **1**
* Android क्लायंटमध्ये प्रत्येक ॲपसाठी स्वतंत्र प्रॉक्सी आणि ॲप इंस्टॉल किंवा अद्यतनित केल्यावर ट्रिगर होण्याचे समर्थन जोडा
* Android/iOS/macOS क्लायंटसाठी प्रोफाइल शेअर करण्याचे समर्थन जोडा

**1**:

tvOS 17 आवश्यक असल्याने सध्या ॲप App Store वर सादर करता येत नाही. ते फक्त TestFlight वरून डाउनलोड करता येते.

#### 1.3.4

* दुरुस्त्या आणि सुधारणा
* आम्ही आता [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) वर आहोत आणि कायम मोफत राहू! अधिक काटेकोर आणि संथ तपासणीमुळे स्टोअरवरील आवृत्त्या प्रकाशित होण्यास उशीर होईल याची नोंद घ्या.
* आम्ही macOS क्लायंटची स्वतंत्र आवृत्ती तयार केली आहे (मूळ Application Extension वितरणासाठी App Store वर अवलंबून आहे). तुम्ही ती रिलीझमधील फाइलमधून SFM-version-universal.zip या नावाने डाउनलोड करू शकता.

#### 1.3.3

* दुरुस्त्या आणि सुधारणा

#### 1.3.1-rc.1

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3.1-beta.3

* आमची [नवीन iOS](/clients/apple/) आणि [macOS](/clients/apple/) क्लायंट ॲप सादर करा **1**
* दुरुस्त्या आणि सुधारणा

**1**:

जुनी TestFlight लिंक आणि ॲप आता वैध नाहीत.

#### 1.3.1-beta.2

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3.1-beta.1

* दुरुस्त्या आणि सुधारणा

### 1.3.0

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

1.2 नंतरचे महत्त्वाचे बदल:

* [FakeIP](/configuration/dns/fakeip/) समर्थन जोडा **1**
* मल्टिप्लेक्स सुधारा **2**
* [DNS रिव्हर्स मॅपिंग](/configuration/dns#reverse_mapping) समर्थन जोडा
* `rewrite_ttl` DNS नियम ॲक्शन जोडा
* Clash API साठी `store_fakeip` पर्याय जोडा
* [WireGuard](/configuration/outbound/wireguard#peers) आउटबाउंडसाठी एकाधिक पीअरचे समर्थन जोडा
* लूपबॅक ओळखण्याची सुविधा जोडा
* Clash API मध्ये Clash.Meta API शी सुसंगतता जोडा
* निर्दिष्ट Clash `external_ui` डिरेक्टरी रिकामी असल्यास डिफॉल्टनुसार Yacd-meta डाउनलोड करा
* HTTP आउटबाउंडसाठी पाथ आणि हेडरचे पर्याय जोडा
* नेटवर्क बदलल्यानंतर URLTest पुन्हा चालवा
* iOS साठी `system` tun स्टॅक दुरुस्त करा
* Android/iOS साठी नेटवर्क मॉनिटर दुरुस्त करा
* VLESS आणि XUDP प्रोटोकॉल अद्यतनित करा
* Clash API सारख्या ट्रॅफिकची आकडेवारी ठेवणाऱ्या सिस्टमसह splice काम करेल असा बदल करा
* निष्क्रिय कनेक्शनचा मेमरी वापर लक्षणीयरीत्या कमी होतो
* DNS कॅशिंग सुधारा
* DNS साठी `independent_cache` [पर्याय](/configuration/dns#independent_cache) जोडा
* Shadowsocks क्लायंट नव्याने लिहिला
* VLESS आउटबाउंडसाठी मल्टिप्लेक्स समर्थन जोडा
* सिस्टम tun स्टॅक काम करण्यासाठी Windows फायरवॉल नियम आपोआप जोडा
* shadow-tls क्लायंटसाठी TLS 1.2 समर्थन दुरुस्त करा
* Clash कॅशे फाइलसाठी `cache_id` [पर्याय](/configuration/experimental/cache-file/#cache_id) जोडा
* Android साठी `local` DNS ट्रान्सपोर्ट दुरुस्त करा

*1*:

अधिक माहितीसाठी [वारंवार विचारले जाणारे प्रश्न](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) पहा.

*2*:

नवीन `h2mux` मल्टिप्लेक्स प्रोटोकॉल आणि `padding` मल्टिप्लेक्स पर्याय जोडले आहेत. [मल्टिप्लेक्स](/configuration/shared/multiplex/) पहा.

#### 1.3-rc2

* Android साठी `local` DNS ट्रान्सपोर्ट दुरुस्त करा
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3-rc1

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3-beta14

* दुरुस्त्या आणि सुधारणा

#### 1.3-beta13

* fakeip डोमेन रिझॉल्व्ह करतानाची त्रुटी दुरुस्त करा  **1**
* L3 रूटिंग कालबाह्य ठरवा
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

**1**:

कनेक्शनचा गंतव्य पत्ता fakeip कडून मिळाला असल्यास सर्व्हरचा प्रकार fakeip असलेले DNS नियम वगळले जातील.

#### 1.3-beta12

* सिस्टम tun स्टॅक काम करण्यासाठी Windows फायरवॉल नियम आपोआप जोडा
* shadow-tls क्लायंटसाठी TLS 1.2 समर्थन दुरुस्त करा
* Clash कॅशे फाइलसाठी `cache_id` [पर्याय](/configuration/experimental/cache-file/#cache_id) जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.3-beta11

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3-beta10

* थेट कॉपी करण्याची पद्धत सुधारा **1**
* DNS कॅशिंग सुधारा
* DNS साठी `independent_cache` [पर्याय](/configuration/dns#independent_cache) जोडा
* Shadowsocks क्लायंट नव्याने लिहिला **2**
* VLESS आउटबाउंडसाठी मल्टिप्लेक्स समर्थन जोडा
* WireGuard gVisor TCP कनेक्शनसाठी TCP कीप-अलाइव्ह सेट करा
* दुरुस्त्या आणि सुधारणा

**1**:

* Clash API सारख्या ट्रॅफिकची आकडेवारी ठेवणाऱ्या सिस्टमसह splice काम करेल असा बदल करा
* निष्क्रिय कनेक्शनचा मेमरी वापर लक्षणीयरीत्या कमी होतो

**2**:

कामगिरी सुधारली आहे आणि मेमरी वापर कमी केला आहे.

#### 1.3-beta9

* मल्टिप्लेक्स सुधारा **1**
* दुरुस्त्या आणि सुधारणा

*1*:

नवीन `h2mux` मल्टिप्लेक्स प्रोटोकॉल आणि `padding` मल्टिप्लेक्स पर्याय जोडले आहेत. [मल्टिप्लेक्स](/configuration/shared/multiplex/) पहा.

#### 1.2.6

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3-beta8

* iOS साठी `system` tun स्टॅक दुरुस्त करा
* Android/iOS साठी नेटवर्क मॉनिटर दुरुस्त करा
* VLESS आणि XUDP प्रोटोकॉल अद्यतनित करा **1**
* दुरुस्त्या आणि सुधारणा

*1*:

VLESS मध्ये vision फ्लो सक्षम असल्यास XUDP साठी हे अद्यतन आधीच्या आवृत्तीशी सुसंगत नाही.

#### 1.3-beta7

* HTTP आउटबाउंडसाठी `path` आणि `headers` पर्याय जोडा
* Shadowsocks लेगसी AEAD इनबाउंडसाठी एकाधिक वापरकर्त्यांचे समर्थन जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.2.4

* दुरुस्त्या आणि सुधारणा

#### 1.3-beta6

* WireGuard पुन्हा कनेक्ट करतानाची त्रुटी दुरुस्त करा
* नेटवर्क बदलल्यानंतर URLTest पुन्हा चालवा
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3-beta5

* Clash API मध्ये Clash.Meta API शी सुसंगतता जोडा
* निर्दिष्ट Clash `external_ui` डिरेक्टरी रिकामी असल्यास डिफॉल्टनुसार Yacd-meta डाउनलोड करा
* HTTP आउटबाउंडसाठी पाथ आणि हेडरचे पर्याय जोडा
* दुरुस्त्या आणि सुधारणा

#### 1.3-beta4

* त्रुटी दुरुस्त करा

#### 1.3-beta2

* निर्दिष्ट Clash `external_ui` डिरेक्टरी रिकामी असल्यास clash-dashboard डाउनलोड करा
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.3-beta1

* [DNS रिव्हर्स मॅपिंग](/configuration/dns#reverse_mapping) समर्थन जोडा
* [L3 रूटिंग](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) समर्थन जोडा **1**
* `rewrite_ttl` DNS नियम ॲक्शन जोडा
* [FakeIP](/configuration/dns/fakeip/) समर्थन जोडा **2**
* Clash API साठी `store_fakeip` पर्याय जोडा
* [WireGuard](/configuration/outbound/wireguard#peers) आउटबाउंडसाठी एकाधिक पीअरचे समर्थन जोडा
* लूपबॅक ओळखण्याची सुविधा जोडा

*1*:

सध्या हे वैशिष्ट्य [कनेक्शन थेट WireGuard कडे रूट करण्यासाठी](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) किंवा IP स्तरावर कनेक्शन अवरोधित करण्यासाठी वापरता येते.

*2*:

अधिक माहितीसाठी [वारंवार विचारले जाणारे प्रश्न](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) पहा.

#### 1.2.3

* आमचे [नवीन Android क्लायंट ॲप](/clients/android/) सादर करा
* UDP डोमेनसाठी डेस्टिनेशन NAT सुधारा
* reality प्रोटोकॉल अद्यतनित करा
* DNS प्रतिसादाच्या TTL ची गणना दुरुस्त करा
* V2Ray HTTP ट्रान्सपोर्टची सुसंगतता दुरुस्त करा
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.2.2

* DNS नियमात `any` आउटबाउंड स्वीकारा **1**
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

*1*:

सर्व सर्व्हर डोमेन `domain` नियमात भरण्याऐवजी आता तुम्ही सर्व्हर पत्त्यांच्या क्वेरी जुळवण्यासाठी `any` आउटबाउंड नियम वापरू शकता.

#### 1.2.1

* V2Ray HTTP ट्रान्सपोर्टच्या विनंतीत डिफॉल्ट होस्ट गहाळ असण्याची समस्या दुरुस्त करा
* macOS वर tun सुरू किंवा बंद करताना DNS कॅशे साफ करा
* tun च्या DNS हायजॅकिंगची systemd-resolved सोबतची सुसंगतता दुरुस्त करा

### 1.2.0

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

1.1 नंतरचे महत्त्वाचे बदल:

* आमचे [नवीन iOS क्लायंट ॲप](/clients/apple/) सादर करा
* [UDP over TCP प्रोटोकॉलची आवृत्ती 2](/configuration/shared/udp-over-tcp/) सादर करा
* tun इनबाउंडसाठी [प्लॅटफॉर्म पर्याय](/configuration/inbound/tun#platform) जोडा
* [ShadowTLS प्रोटोकॉल v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) जोडा
* [VLESS सर्व्हर](/configuration/inbound/vless/) आणि [vision](/configuration/outbound/vless#flow) समर्थन जोडा
* [reality TLS](/configuration/shared/tls/) समर्थन जोडा
* [NTP सेवा](/configuration/ntp/) जोडा
* [DHCP DNS सर्व्हर](/configuration/dns/server/) समर्थन जोडा
* SSH [होस्ट की पडताळणीचे](/configuration/outbound/ssh/) समर्थन जोडा
* [query_type](/configuration/dns/rule/) DNS नियम आयटम जोडा
* V2Ray ट्रान्सपोर्टसाठी फॉलबॅक समर्थन जोडा
* HTTP वर आधारित V2Ray ट्रान्सपोर्टसाठी सानुकूल TLS सर्व्हरचे समर्थन जोडा
* HTTP वर आधारित V2Ray ट्रान्सपोर्टसाठी आरोग्य तपासणीचे समर्थन जोडा
* एकाधिक कॉन्फिगरेशनचे समर्थन जोडा

#### 1.2-rc1

* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.2-beta10

* एकाधिक कॉन्फिगरेशनचे समर्थन जोडा **1**
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

*1*:

आता तुम्ही `--config` किंवा `-c` पॅरामीटर एकापेक्षा जास्त वेळा देऊ शकता. डिरेक्टरीतील सर्व कॉन्फिगरेशन फाइल लोड करण्यासाठी नवीन `--config-directory` किंवा `-C` पॅरामीटरही वापरू शकता.

लोड केलेल्या कॉन्फिगरेशन फाइल नावानुसार क्रमाने लावल्या जातात. त्या कोणत्या क्रमाने विलीन करायच्या हे ठरवण्यासाठी फाइलच्या नावाच्या सुरुवातीला क्रमांक जोडा.

#### 1.1.7

* VMess सर्व्हरची स्थिरता सुधारा
* Windows वर `auto_detect_interface` डिफॉल्ट इंटरफेस चुकीचा ओळखत असल्याची समस्या दुरुस्त करा
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.2-beta9

* [UDP over TCP प्रोटोकॉलची आवृत्ती 2](/configuration/shared/udp-over-tcp/) सादर करा
* HTTP वर आधारित V2Ray ट्रान्सपोर्टसाठी आरोग्य तपासणीचे समर्थन जोडा
* reality TLS कॉन्फिगरेशनमधील short_id च्या लांबीवरील मर्यादा काढून टाका
* त्रुटी दुरुस्त करा आणि अवलंबित लायब्ररी अद्यतनित करा

#### 1.2-beta8

* reality आणि uTLS लायब्ररी अद्यतनित करा
* Windows वर `auto_detect_interface` डिफॉल्ट इंटरफेस चुकीचा ओळखत असल्याची समस्या दुरुस्त करा

#### 1.2-beta7

* VLESS चा vision उपप्रोटोकॉल आणि Xray-core क्लायंट यांच्यातील सुसंगततेची समस्या दुरुस्त करा
* VMess सर्व्हरची स्थिरता सुधारा

#### 1.2-beta6

* आमचे [नवीन iOS क्लायंट ॲप](/clients/apple/) सादर करा
* tun इनबाउंडसाठी [प्लॅटफॉर्म पर्याय](/configuration/inbound/tun#platform) जोडा
* HTTP वर आधारित V2Ray ट्रान्सपोर्टसाठी सानुकूल TLS सर्व्हरचे समर्थन जोडा
* generate कमांड जोडा
* VLESS मध्ये डिफॉल्टनुसार XUDP सक्षम करा
* reality सर्व्हर अद्यतनित करा
* vision प्रोटोकॉल अद्यतनित करा
* [VLESS सर्व्हरमधील वापरकर्त्याचा फ्लो](/configuration/inbound/vless#usersflow) दुरुस्त केला
* त्रुटींच्या दुरुस्त्या
* अवलंबित लायब्ररी अद्यतनित करा

#### 1.2-beta5

* [VLESS सर्व्हर](/configuration/inbound/vless/) आणि [vision](/configuration/outbound/vless#flow) समर्थन जोडा
* [reality TLS](/configuration/shared/tls/) समर्थन जोडा
* खाजगी पत्त्यांची जुळणी दुरुस्त करा

#### 1.1.6

* VMess विनंती सुधारा
* Linux वरील IPv6 रिडायरेक्शन दुरुस्त करा
* GeoIP मधील private ची जुळणी दुरुस्त करा
* Hysteria UDP संदेश पार्स करतानाची त्रुटी दुरुस्त करा
* SOCKS कनेक्ट प्रतिसाद दुरुस्त करा
* ट्रान्सपोर्ट सक्षम असल्यास VMess हेडर संरक्षण अक्षम करा
* QUIC v2 चा आवृत्ती क्रमांक आणि प्रारंभिक सॉल्ट अद्यतनित करा

#### 1.2-beta4

* [NTP सेवा](/configuration/ntp/) जोडा
* ShadowTLS साठी एकाधिक सर्व्हर नावे आणि एकाधिक वापरकर्त्यांचे समर्थन जोडा
* ShadowTLS v3 साठी स्ट्रिक्ट मोडचे समर्थन जोडा
* ShadowTLS v3 साठी uTLS समर्थन जोडा

#### 1.2-beta3

* QUIC v2 चा आवृत्ती क्रमांक आणि प्रारंभिक सॉल्ट अद्यतनित करा
* ShadowTLS v3 ची अंमलबजावणी दुरुस्त करा

#### 1.2-beta2

* [ShadowTLS प्रोटोकॉल v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) जोडा
* V2Ray ट्रान्सपोर्टसाठी फॉलबॅक समर्थन जोडा
* Hysteria UDP संदेश पार्स करतानाची त्रुटी दुरुस्त करा
* SOCKS कनेक्ट प्रतिसाद दुरुस्त करा
* ट्रान्सपोर्ट सक्षम असल्यास VMess हेडर संरक्षण अक्षम करा

#### 1.2-beta1

* [DHCP DNS सर्व्हर](/configuration/dns/server/) समर्थन जोडा
* SSH [होस्ट की पडताळणीचे](/configuration/outbound/ssh/) समर्थन जोडा
* [query_type](/configuration/dns/rule/) DNS नियम आयटम जोडा
* V2Ray [वापरकर्ता आकडेवारी](/configuration/experimental/v2ray-api/#statsusers) API जोडा
* नवीन Clash DNS क्वेरी API जोडा
* VMess विनंती सुधारा
* Linux वरील IPv6 रिडायरेक्शन दुरुस्त करा
* GeoIP मधील private ची जुळणी दुरुस्त करा

#### 1.1.5

* Go 1.20 समर्थन जोडा
* इनबाउंडचे डिफॉल्ट DF मूल्य दुरुस्त करा
* Naive इनबाउंडसाठी auth_user रूट दुरुस्त करा
* gRPC lite हेडर दुरुस्त करा
* रूट नियमांमध्ये डोमेनच्या नावातील लहान आणि मोठ्या अक्षरांमधील फरक दुर्लक्षित करा

#### 1.1.4

* DNS लॉग दुरुस्त करा
* h2 कनेक्शन बंद झाल्यानंतरही त्यावर लिहिले जाण्याची समस्या दुरुस्त करा
* साध्या IPv6 पत्त्यावरून UDP DNS ट्रान्सपोर्ट तयार करतानाची त्रुटी दुरुस्त करा

#### 1.1.2

* HTTP प्रॉक्सी प्रमाणीकरण दुरुस्त करा
* स्ट्रीम पॅकेट कनेक्शनमधून वापरकर्ता ओळखण्यातील त्रुटी दुरुस्त करा
* DNS प्रतिसादाचा TTL दुरुस्त करा
* पॅकेट कनेक्शन ओव्हरराइड करतानाची त्रुटी दुरुस्त करा
* सिस्टम प्रॉक्सीची बायपास यादी ओव्हरराइड करणे वगळा
* DNS लॉग सुधारा

#### 1.1.1

* ACME कॉन्फिगरेशन दुरुस्त करा
* VMess पॅकेट कनेक्शन दुरुस्त करा
* quic-go मध्ये DF सेट करताना येणारी त्रुटी दाखवू नका

#### 1.1

* Clash कॅशे बंद करतानाची त्रुटी दुरुस्त करा

1.0 नंतरचे महत्त्वाचे बदल:

* Android VPNService सोबत वापरण्याचे समर्थन जोडा
* WireGuard आउटबाउंडसाठी tun समर्थन जोडा
* सिस्टम tun स्टॅक जोडा
* कॉन्फिगरेशनसाठी टिप्पणी फिल्टर जोडा
* प्रॉक्सी प्रोटोकॉल हेडर ऐच्छिक ठेवण्याचा पर्याय जोडा
* Clash मोड आणि सेटिंग्ज जतन करण्याचे समर्थन जोडा
* आउटबाउंड TLS पर्यायांमध्ये TLS ECH आणि uTLS समर्थन जोडा
* अंगभूत simple-obfs आणि v2ray-plugin जोडा
* ShadowsocksR आउटबाउंड जोडा
* VLESS आउटबाउंड आणि XUDP जोडा
* Hysteria TCP हँडशेक प्रतिसादाची वाट पाहणे वगळा
* सर्व इनबाउंडसाठी V2Ray mux समर्थन जोडा
* VMess साठी XUDP समर्थन जोडा
* WebSocket रायटर सुधारा
* tproxy मध्ये प्रतिसाद परत लिहिण्याची पद्धत सुधारा
* Windows च्या नेहमीच्या मल्टिहोम्ड DNS रिझोल्यूशनमुळे होणारी DNS लीक दुरुस्त करा
* sniff_timeout लिसन पर्याय जोडा
* tun साठी सानुकूल रूटचे समर्थन जोडा
* WireGuard साठी राखीव बाइट स्वतः सेट करण्याचा पर्याय जोडा
* bind_address चे IPv4 आणि IPv6 असे दोन भाग करा
* ShadowTLS v1 आणि v2 समर्थन जोडा

#### 1.1-rc1

* h2 सर्व्हरचे TLS कॉन्फिगरेशन दुरुस्त करा
* Shadowsocks मल्टी-यूजर इनबाउंडमध्ये चुकीची पद्धत दिल्यावर होणारा क्रॅश दुरुस्त करा
* UDP वर लिसन करतानाची त्रुटी दुरुस्त करा
* macOS वर अवैध पॅकेट तपासतानाची त्रुटी दुरुस्त करा

#### 1.1-beta18

* ShadowTLS सर्व्हरचे सक्रिय प्रोबिंगपासून संरक्षण सुधारा **1**

**1**:

`fallback_after` पर्याय काढून टाकला आहे.

#### 1.1-beta17

* ShadowTLS सर्व्हर दुरुस्त करा **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) पर्याय जोडला आहे.

#### 1.0.7

* नवीन x/h2 वेळमर्यादेचे समर्थन जोडा
* कॉपी पाइप दुरुस्त करा
* xplus पॅकेट डिक्रिप्ट करतानाची त्रुटी दुरुस्त करा
* macOS Ventura मध्ये प्रक्रियेच्या नावाची जुळणी दुरुस्त करा
* smux कीप-अलाइव्ह दुरुस्त करा
* VMess विनंती बफर दुरुस्त करा
* h2c ट्रान्सपोर्ट दुरुस्त करा
* Tor GeoIP दुरुस्त करा
* mux क्लायंटसाठी UDP कनेक्शन दुरुस्त करा
* डिफॉल्ट DNS ट्रान्सपोर्ट धोरण दुरुस्त करा

#### 1.1-beta16

* ShadowTLS सर्व्हर सुधारा
* डिफॉल्ट DNS ट्रान्सपोर्ट धोरण दुरुस्त करा
* uTLS v1.2.0 वर अद्यतनित करा

#### 1.1-beta15

* नवीन x/h2 वेळमर्यादेचे समर्थन जोडा
* mux क्लायंटसाठी UDP कनेक्शन दुरुस्त करा
* DNS बफर दुरुस्त करा
* QUIC DNS क्वेरीचा पुन्हा प्रयत्न करतानाची त्रुटी दुरुस्त करा
* TLS कॉन्फिगरेशन तयार करतानाची त्रुटी दुरुस्त करा
* WebSocket ALPN दुरुस्त करा
* Tor GeoIP दुरुस्त करा

#### 1.1-beta14

* Hysteria इनबाउंडसाठी एकाधिक वापरकर्त्यांचे समर्थन जोडा **1**
* मानक gRPC साठी सानुकूल TLS क्लायंटचे समर्थन जोडा
* smux कीप-अलाइव्ह दुरुस्त करा
* VMess विनंती बफर दुरुस्त करा
* डिफॉल्ट स्थानिक DNS सर्व्हरची कार्यपद्धती दुरुस्त करा
* h2c ट्रान्सपोर्ट दुरुस्त करा

*1*:

`auth` आणि `auth_str` फील्डच्या जागी आता `users` फील्ड वापरले जाते.

#### 1.1-beta13

* WireGuard आउटबाउंडसाठी वर्करची संख्या ठरवण्याचा पर्याय जोडा
* bind_address चे IPv4 आणि IPv6 असे दोन भाग करा
* WFP चे नियंत्रण स्ट्रिक्ट रूटमध्ये हलवा
* WireGuard आउटबाउंड बंद करताना होणारा पॅनिक दुरुस्त करा
* macOS Ventura मध्ये प्रक्रियेच्या नावाची जुळणी दुरुस्त करा
* QUIC कनेक्शनचे स्थलांतर दुरुस्त करा (@HyNetwork यांचे योगदान)
* QUIC क्लायंटचे SNI हाताळतानाची त्रुटी दुरुस्त करा (@HyNetwork यांचे योगदान)

#### 1.1-beta12

* uTLS कॉन्फिगरेशन दुरुस्त करा
* quic-go v0.30.0 वर अद्यतनित करा
* cloudflare-tls go1.18.7 वर अद्यतनित करा

#### 1.1-beta11

* WireGuard साठी राखीव बाइट स्वतः सेट करण्याचा पर्याय जोडा
* ShadowTLS v2 दुरुस्त करा
* h3 DNS ट्रान्सपोर्ट दुरुस्त करा
* कॉपी पाइप दुरुस्त करा
* xplus पॅकेट डिक्रिप्ट करतानाची त्रुटी दुरुस्त करा
* V2Ray API दुरुस्त करा
* नेटवर्क उपलब्ध नसल्याची त्रुटी दाखवू नका
* स्थानिक DNS ट्रान्सपोर्ट सुधारा

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) लिसन पर्याय जोडा
* tun साठी [सानुकूल रूटचे](/configuration/inbound/tun#inet4_route_address) समर्थन जोडा **1**
* इंटरफेस मॉनिटर दुरुस्त करा
* WebSocket हेडरूम दुरुस्त करा
* uTLS हँडशेक दुरुस्त करा
* SSH आउटबाउंड दुरुस्त करा
* तुकड्यांमध्ये आलेला QUIC ClientHello ओळखण्यातील त्रुटी दुरुस्त करा
* Hysteria साठी DF दुरुस्त करा
* Naive मधील ओव्हरफ्लो दुरुस्त करा
* UDP कनेक्शन करण्यापूर्वी गंतव्य तपासा
* uTLS v1.1.5 वर अद्यतनित करा
* tfo-go v2.0.2 वर अद्यतनित करा
* fsnotify v1.6.0 वर अद्यतनित करा
* grpc v1.50.1 वर अद्यतनित करा

*1*:

Windows वरील `strict_route` काढून टाकले आहे.

#### 1.0.6

* SSH आउटबाउंड दुरुस्त करा
* तुकड्यांमध्ये आलेला QUIC ClientHello ओळखण्यातील त्रुटी दुरुस्त करा
* Naive मधील ओव्हरफ्लो दुरुस्त करा
* UDP कनेक्शन करण्यापूर्वी गंतव्य तपासा

#### 1.1-beta9

* Windows रूट दुरुस्त करा **1**
* [V2Ray आकडेवारी API](/configuration/experimental/v2ray-api/) जोडा
* ShadowTLS v2 समर्थन जोडा **2**
* दुरुस्त्या आणि सुधारणा

**1**:

* Windows च्या [नेहमीच्या मल्टिहोम्ड DNS रिझोल्यूशनमुळे](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) होणारी DNS लीक दुरुस्त करा
* सुरू किंवा बंद करताना Windows DNS कॅशे साफ करा

**2**:

[ShadowTLS इनबाउंड](/configuration/inbound/shadowtls#version) आणि [ShadowTLS आउटबाउंड](/configuration/outbound/shadowtls#version) पहा

#### 1.1-beta8

* बंद करताना होणाऱ्या लीक दुरुस्त करा
* WebSocket रायटर सुधारा
* tproxy मध्ये प्रतिसाद परत लिहिण्याची पद्धत सुधारा
* 4in6 हाताळण्याची पद्धत सुधारा
* Shadowsocks प्लगइन दुरुस्त करा
* ट्रान्सपोर्ट कनेक्शनमध्ये स्रोत पत्ता गहाळ असण्याची समस्या दुरुस्त करा
* FQDN वापरणारे SOCKS5 आउटबाउंड कनेक्शन दुरुस्त करा
* grpc-go मधून स्रोत पत्ता वाचतानाची त्रुटी दुरुस्त करा

#### 1.0.5

* ट्रान्सपोर्ट कनेक्शनमध्ये स्रोत पत्ता गहाळ असण्याची समस्या दुरुस्त करा
* FQDN वापरणारे SOCKS5 आउटबाउंड कनेक्शन दुरुस्त करा
* grpc-go मधून स्रोत पत्ता वाचतानाची त्रुटी दुरुस्त करा

#### 1.1-beta7

* VMess इनबाउंडसाठी V2Ray mux आणि XUDP समर्थन जोडा
* VMess आउटबाउंडसाठी XUDP समर्थन जोडा
* direct आउटबाउंडवर डिफॉल्टनुसार DF अक्षम करा
* 1.1-beta6 मधील त्रुटी दुरुस्त करा

#### 1.1-beta6

* [URLTest आउटबाउंड](/configuration/outbound/urltest/) जोडा
* 1.1-beta5 मधील त्रुटी दुरुस्त करा

#### 1.1-beta5

* version कमांडच्या आउटपुटमध्ये टॅग दाखवा
* Clash hello बाह्य UI कडे रिडायरेक्ट करा
* ShadowsocksR ची अंमलबजावणी Clash मध्ये हलवा
* gVisor ऐच्छिक करा **1**
* miekg/dns वापरण्यासाठी पुनर्रचना करा
* बाइंड नियंत्रणाची पुनर्रचना करा
* go1.18 वर बिल्ड करतानाची त्रुटी दुरुस्त करा
* Clash मधील store-selected दुरुस्त करा
* gRPC कनेक्शन बंद करतानाची त्रुटी दुरुस्त करा
* पोर्ट नियमांच्या जुळणीची पद्धत दुरुस्त करा
* Clash API मधील प्रॉक्सी प्रकार दुरुस्त करा

*1*:

`no_gvisor` बिल्ड टॅगच्या जागी आता `with_gvisor` वापरला जातो.

डिफॉल्ट tun स्टॅक बदलून system केला आहे.

#### 1.0.4

* gRPC कनेक्शन बंद करतानाची त्रुटी दुरुस्त करा
* पोर्ट नियमांच्या जुळणीची पद्धत दुरुस्त करा
* Clash API मधील प्रॉक्सी प्रकार दुरुस्त करा

#### 1.1-beta4

* अंगभूत simple-obfs आणि v2ray-plugin ही [Shadowsocks प्लगइन](/configuration/outbound/shadowsocks#plugin) जोडा
* [ShadowsocksR आउटबाउंड](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) जोडा
* [VLESS आउटबाउंड आणि XUDP](/configuration/outbound/vless/) जोडा
* Hysteria TCP हँडशेक प्रतिसादाची वाट पाहणे वगळा
* SOCKS4 क्लायंट दुरुस्त करा
* Hysteria इनबाउंड दुरुस्त करा
* एकाच वेळी डेटा लिहितानाची त्रुटी दुरुस्त करा

#### 1.0.3

* SOCKS4 क्लायंट दुरुस्त करा
* Hysteria इनबाउंड दुरुस्त करा
* एकाच वेळी डेटा लिहितानाची त्रुटी दुरुस्त करा

#### 1.1-beta3

* HTTP/2 क्लायंटमध्ये सानुकूल TLS क्लायंट वापरतानाची त्रुटी दुरुस्त करा
* 1.1-beta2 मधील त्रुटी दुरुस्त करा

#### 1.1-beta2

* Clash मोड आणि सेटिंग्ज जतन करण्याचे समर्थन जोडा **1**
* आउटबाउंड TLS पर्यायांमध्ये TLS ECH आणि uTLS समर्थन जोडा **2**
* SOCKS4 विनंती दुरुस्त करा
* रिकामा DNS निकाल हाताळतानाची त्रुटी दुरुस्त करा

*1*:

आता Clash API वापरून मोड बदलता येतो आणि `store-selected` चे समर्थनही उपलब्ध आहे. [प्रायोगिक वैशिष्ट्ये](/configuration/experimental/) पहा.

*2*:

ECH (Encrypted Client Hello) हे TLS एक्स्टेंशन आहे. यामुळे क्लायंटला त्याच्या ClientHello संदेशाचा पहिला भाग एन्क्रिप्ट करता येतो. [TLS#ECH](/configuration/shared/tls/#ech-फील्ड-ech-fields) पहा.

uTLS हा ‘crypto/tls’ चा फोर्क आहे. तो ClientHello फिंगरप्रिंटवरून क्लायंट ओळखणे कठीण करतो. [TLS#uTLS](/configuration/shared/tls#utls) पहा.

#### 1.0.2

* SOCKS4 विनंती दुरुस्त करा
* रिकामा DNS निकाल हाताळतानाची त्रुटी दुरुस्त करा

#### 1.1-beta1

* Android VPNService सोबत वापरण्याचे समर्थन जोडा **1**
* WireGuard आउटबाउंडसाठी tun समर्थन जोडा **2**
* सिस्टम tun स्टॅक जोडा **3**
* कॉन्फिगरेशनसाठी टिप्पणी फिल्टर जोडा **4**
* प्रॉक्सी प्रोटोकॉल हेडर ऐच्छिक ठेवण्याचा पर्याय जोडा
* smux साठी कनेक्शन एका बाजूने बंद करण्याचे समर्थन जोडा
* डिफॉल्टनुसार UDP DF सेट करा **5**
* tun चा डिफॉल्ट MTU 9000 वर सेट करा
* gVisor 20220905.0 वर अद्यतनित करा

*1*:

मागील आवृत्त्यांमध्ये tun सक्षम असताना Android VPN काम करत नव्हते.

आता VPN वर tun आणि tun वर VPN वापरता येते. [Tun इनबाउंड](/configuration/inbound/tun#auto_route) पहा.

*2*:

मागील आवृत्त्यांमध्ये WireGuard आउटबाउंडसाठी कमी कामगिरी असलेला gVisor व्हर्च्युअल इंटरफेस वापरला जात होता.

सिस्टम इंटरफेससाठी स्वयंचलित समर्थन दिल्यामुळे आता wireguard-go इतकीच कामगिरी मिळते.

*3*:

ते gVisor वर अवलंबून नाही आणि काही परिस्थितींमध्ये अधिक चांगली कामगिरी करते.

त्याची सुसंगतता कमी आहे आणि काही वातावरणांत ते उपलब्ध नसू शकते.

*4*:

आता टिप्पण्या असलेल्या JSON कॉन्फिगरेशन फाइल समर्थित आहेत.

*5*:

आता डिफॉल्टनुसार UDP फ्रॅगमेंटेशन रोखले जाते.

shadowsocks-libev, shadowsocks-rust आणि quic-go यांमध्येही डिफॉल्टनुसार सेगमेंटेशन अक्षम असते.

[डायल फील्ड](/configuration/shared/dial#udp_fragment) आणि [लिसन फील्ड](/configuration/shared/listen#udp_fragment) पहा.

#### 1.0.1

* ip_cidr मध्ये 4in6 पत्त्यांची जुळणी दुरुस्त करा
* Clash API मधील लॉग पातळीच्या फॉरमॅटची त्रुटी दुरुस्त करा
* Clash API मध्ये प्रॉक्सीचा प्रकार अज्ञात दिसण्याची समस्या दुरुस्त करा

#### 1.0

* WireGuard पुन्हा कनेक्ट करतानाची त्रुटी दुरुस्त करा
* naive इनबाउंड दुरुस्त करा
* JSON फॉरमॅटच्या त्रुटीचा संदेश दुरुस्त करा
* VMess समाप्ती सिग्नल हाताळतानाची त्रुटी दुरुस्त करा
* Hysteria स्ट्रीममधील त्रुटी दुरुस्त करा
* proxyproto अयशस्वी झाल्यावर लिसनर बंद होण्याची समस्या दुरुस्त करा

#### 1.0-rc1

* लॉगमध्ये टाइमस्टॅम्प लिहितानाची त्रुटी दुरुस्त करा
* शून्य लिहितानाची त्रुटी दुरुस्त करा
* direct आउटबाउंडमध्ये समांतरपणे डायल करतानाची त्रुटी दुरुस्त करा
* Trojan UDP डेटा लिहितानाची त्रुटी दुरुस्त करा
* DNS रूटिंग दुरुस्त करा
* Geosite साठी गुणधर्मांचे समर्थन जोडा
* [डायल फील्ड](/configuration/shared/dial/) चे दस्तऐवज अद्यतनित करा

#### 1.0-beta3

* [साखळीने जोडलेल्या इनबाउंडचे](/configuration/shared/listen#detour) समर्थन जोडा
* process_path नियम आयटम जोडा
* macOS साठी रिडायरेक्ट समर्थन जोडा
* ShadowTLS [इनबाउंड](/configuration/inbound/shadowtls/), [आउटबाउंड](/configuration/outbound/shadowtls/) आणि [उदाहरणे](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) जोडा
* मालकाव्यतिरिक्त इतर वापरकर्त्यांसाठी Android पॅकेज शोधतानाची त्रुटी दुरुस्त करा
* socksaddr प्रकार तपासण्याची अट दुरुस्त करा
* smux सत्राची स्थिती दुरुस्त करा
* इनबाउंड आणि आउटबाउंड दस्तऐवजांची पुनर्रचना करा
* किरकोळ दुरुस्त्या

#### 1.0-beta2

* [Tun इनबाउंड](/configuration/inbound/tun#strict_route) साठी strict_route पर्याय जोडा
* [VMess आउटबाउंड](/configuration/outbound/vmess/#packet_encoding) साठी packetaddr समर्थन जोडा
* अधिक चांगली कामगिरी देणारी पर्यायी gRPC अंमलबजावणी जोडा
* [Docker इमेज](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) जोडा
* स्निफिंगनंतर गंतव्य ओव्हरराइड करतानाची त्रुटी दुरुस्त करा

#### 1.0-beta1

* पहिली आवृत्ती

##### 2022/08/26

* Linux वरील IPv6 रूट दुरुस्त करा
* DNS संदेश वाचतानाची त्रुटी दुरुस्त करा

##### 2022/08/25

* TLS सक्षम असल्यास VMess मध्ये auto ऐवजी zero वापरा
* ALPN साठी Trojan फॉलबॅक जोडा
* ip_cidr नियम सुधारा
* bind_address चे फॉरमॅटिंग दुरुस्त करा
* संपीडित प्रतिसाद हाताळताना HTTP प्रॉक्सीत येणारी त्रुटी दुरुस्त करा
* कनेक्शन रूट करतानाची त्रुटी दुरुस्त करा

##### 2022/08/24

* Naive पॅडिंग दुरुस्त करा
* Unix शोध पाथ दुरुस्त करा
* नॉन-डुप्लेक्स कनेक्शन बंद करतानाची त्रुटी दुरुस्त करा
* ACME EAB समर्थन जोडा
* Windows वर अकाली कनेक्शन बंद होण्याची समस्या दुरुस्त करा आणि सर्व अपवाद हाताळा
* दस्तऐवजांचे प्रारंभिक zh-CN भाषांतर

##### 2022/08/23

* VMess आणि Trojan साठी [V2Ray ट्रान्सपोर्ट](/configuration/shared/v2ray-transport/) समर्थन जोडा
* Naive इनबाउंडमध्ये साध्या HTTP विनंत्यांना परवानगी द्या (आता ते nginx सोबत वापरता येते)
* प्रॉक्सी प्रोटोकॉलचे समर्थन जोडा
* सुरू झाल्यानंतर मेमरी मोकळी करा
* HTTP विनंत्यांमधील X-Forward-For पार्स करा
* SIGHUP सिग्नल हाताळा

##### 2022/08/22

* प्रत्येक [DNS सर्व्हरसाठी](/configuration/dns/server/) धोरण सेट करण्याचा पर्याय जोडा
* आउटबाउंड पर्यायांमध्ये बाइंड पत्ता जोडा

##### 2022/08/21

* [Tor आउटबाउंड](/configuration/outbound/tor/) जोडा
* [SSH आउटबाउंड](/configuration/outbound/ssh/) जोडा

##### 2022/08/20

* ip-in-fqdn socksaddr मधून IP पत्ता काढण्याचा प्रयत्न करा
* Android 12 मध्ये पॅकेज वाचतानाची त्रुटी दुरुस्त करा
* काही Android डिव्हाइसवरील रूटिंग दुरुस्त करा
* Linux वरील प्रक्रिया शोधण्याची पद्धत सुधारा
* SOCKS5 वापरकर्तानाव आणि पासवर्डच्या प्रमाणीकरणाची विनंती लिहितानाची त्रुटी दुरुस्त करा
* गंतव्य पत्ता खाजगी असल्यास कनेक्शन इंटरफेसला बाइंड करणे वगळा
* [Trojan कनेक्शन फॉलबॅक](/configuration/inbound/trojan#fallback) जोडा

##### 2022/08/19

* Hysteria [इनबाउंड](/configuration/inbound/hysteria/) आणि [आउटबाउंड](/configuration/outbound/hysteria/) जोडा
* [ACME TLS प्रमाणपत्र जारीकर्ता](/configuration/shared/tls/) जोडा
* stdin मधून कॉन्फिगरेशन वाचण्याची परवानगी द्या (-c stdin)
* gVisor 20220815.0 वर अद्यतनित करा

##### 2022/08/18

* lwip स्टॅक वापरताना प्रक्रिया शोधण्यातील त्रुटी दुरुस्त करा
* Shadowsocks सर्व्हरवरील क्रॅश दुरुस्त करा
* Darwin tun वरील क्रॅश दुरुस्त करा
* फाइलमध्ये लॉग लिहितानाची त्रुटी दुरुस्त करा

##### 2022/08/17

* असिंक्रोनस DNS ट्रान्सपोर्ट सुधारा

##### 2022/08/16

* ip_version (रूट/DNS) नियम आयटम जोडा
* [WireGuard](/configuration/outbound/wireguard/) आउटबाउंड जोडा

##### 2022/08/15

* [Tun](/configuration/inbound/tun/) रूटिंगमध्ये uid, Android वापरकर्ता आणि पॅकेज नियमांचे समर्थन जोडा.

##### 2022/08/13

* DNS मध्ये एकाच वेळी डेटा लिहितानाची त्रुटी दुरुस्त करा

##### 2022/08/12

* कामगिरीत सुधारणा
* [SOCKS](/configuration/outbound/socks/) आउटबाउंडसाठी UoT पर्याय जोडा

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) आउटबाउंडसाठी UoT पर्याय आणि सर्व इनबाउंडसाठी UoT समर्थन जोडा

##### 2022/08/10

* सर्व वैशिष्ट्यांसह [Naive](/configuration/inbound/naive/) इनबाउंड जोडा
* डिफॉल्ट DNS सर्व्हरचा पर्याय दुरुस्त करा [#9] (iKirby यांचे योगदान)

##### 2022/08/09

यापूर्वीच्या बदलांची नोंद उपलब्ध नाही.

[#9]: https://github.com/SagerNet/sing-box/pull/9
