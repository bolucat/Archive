---
title: बदलावों की सूची
---

#### 1.15.0-beta.1

* IKEv2 क्लाइंट और सर्वर समर्थन जोड़ा गया **1**
* MASQUE क्लाइंट इंटरऑपरेबिलिटी में सुधार किया गया **2**
* सुधार और बग फ़िक्स

**1**:

नए [IKEv2 क्लाइंट](/configuration/endpoint/ikev2-client/) और
[IKEv2 सर्वर](/configuration/endpoint/ikev2-server/) एंडपॉइंट IKEv2/IPsec VPN समर्थन प्रदान करते हैं।
नया [IKEv2 DNS सर्वर](/configuration/dns/server/ikev2/) VPN सर्वर द्वारा प्रदान की गई DNS सेटिंग्स का उपयोग करता है।

**2**:

[MASQUE क्लाइंट](/configuration/endpoint/masque-client/) अब अधिक सर्वरों के साथ संगतता के लिए स्टैटिक टनल एड्रेस
और नए प्रोटोकॉल विकल्पों का समर्थन करता है।

#### 1.15.0-alpha.18

* Tailscale एंडपॉइंट के लिए पुनः प्रमाणीकरण समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

अब आप ग्राफ़िकल क्लाइंट, डैशबोर्ड या `sing-box api tailscale reauthenticate` के माध्यम से लॉग आउट किए बिना
[Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंट को पुनः प्रमाणित कर सकते हैं।

#### 1.14.9

* iOS/tvOS: App Store बिल्ड में `tun.loopback_address` को अस्वीकार किया गया
* सुधार और बग फ़िक्स

#### 1.15.0-alpha.17

* tailscale को v1.106.3 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.14.8

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.16

* सुधार और बग फ़िक्स

#### 1.14.7

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.15

* सुधार और बग फ़िक्स

#### 1.14.6

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.14

* go1.25 के लिए समर्थन हटाया गया **1**
* Linux डेस्कटॉप क्लाइंट पैकेज और CLI पैकेज के बीच टकराव ठीक किया गया **2**
* quic-go को v0.66.0 पर अपडेट किया गया
* tailscale को v1.106.1 पर अपडेट किया गया
* सुधार और बग फ़िक्स

**1**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.15.0 को कंपाइल करने के लिए कम से कम Go 1.26.11 आवश्यक है।

**2**:

Linux [डेस्कटॉप क्लाइंट](/clients/desktop/) (`SFL`) पैकेज का नाम `sing-box` से बदलकर `sfl` कर दिया गया है और यह अब
`/usr/bin/sing-box` इंस्टॉल नहीं करता। मौजूदा SFL उपयोगकर्ताओं को नया पैकेज इंस्टॉल करने से पहले एक बार पुराना
`sing-box` पैकेज हटाना होगा (`/var/lib/sing-box-daemon` में डेमन डेटा सुरक्षित रहेगा)।

#### 1.14.5

* NaiveProxy को 154.0.8037.49-2 पर अपडेट किया गया
* Linux डेस्कटॉप क्लाइंट पैकेज और CLI पैकेज के बीच टकराव ठीक किया गया **1**
* सुधार और बग फ़िक्स

**1**:

Linux [डेस्कटॉप क्लाइंट](/clients/desktop/) (`SFL`) पैकेज का नाम `sing-box` से बदलकर `sfl` कर दिया गया है और यह अब
`/usr/bin/sing-box` इंस्टॉल नहीं करता। मौजूदा SFL उपयोगकर्ताओं को नया पैकेज इंस्टॉल करने से पहले एक बार पुराना
`sing-box` पैकेज हटाना होगा (`/var/lib/sing-box-daemon` में डेमन डेटा सुरक्षित रहेगा)।

#### 1.15.0-alpha.13

* सुधार और बग फ़िक्स

#### 1.14.4

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.12

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.11

* सुधार और बग फ़िक्स

#### 1.14.3

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.10

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.9

* NaiveProxy को 154.0.8037.49-2 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.15.0-alpha.8

* `dns_server_address` और `dns_search_domain` नियम आइटम जोड़े गए **1**
* सुधार और बग फ़िक्स

**1**:

उन सर्वर एड्रेस और सर्च डोमेन से मिलान करता है जिन्हें DNS सर्वर सिस्टम, DHCP या VPN से प्राप्त करते हैं।

[रूट नियम](/configuration/route/rule/#dns_server_address) और
[DNS नियम](/configuration/dns/rule/#dns_server_address) देखें।

#### 1.14.2

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.7

* MASQUE क्लाइंट और सर्वर समर्थन जोड़ा गया **1**
* HTTP प्रॉक्सी के लिए HTTP/2, HTTP/3 और UDP समर्थन जोड़ा गया **2**
* TLS के लिए पूर्ण सर्टिफ़िकेट पिनिंग जोड़ी गई **3**
* सुधार और बग फ़िक्स

**1**:

नए [MASQUE क्लाइंट](/configuration/endpoint/masque-client/) और
[MASQUE सर्वर](/configuration/endpoint/masque-server/) एंडपॉइंट HTTP पर IP प्रॉक्सीइंग
(CONNECT-IP) प्रदान करते हैं, जो HTTP/1.1, HTTP/2 और HTTP/3, एड्रेस असाइनमेंट और रूट विज्ञापन का समर्थन करते हैं।
वे आंतरिक नेटवर्क स्टैक या सिस्टम TUN इंटरफ़ेस का उपयोग कर सकते हैं।

**2**:

HTTP प्रॉक्सी कार्यान्वयन को फिर से लिखा गया है, जिससे HTTP इनबाउंड और आउटबाउंड में CONNECT-UDP के माध्यम से
HTTP/2, HTTP/3 और UDP प्रॉक्सीइंग जोड़ी गई है।

HTTP आउटबाउंड अब डिफ़ॉल्ट रूप से HTTP/1.1 पर स्वचालित फ़ॉलबैक के साथ HTTP/2 का उपयोग करते हैं। `path` या
`Host` हेडर का उपयोग करने वाले कॉन्फ़िगरेशन HTTP/1.1 का उपयोग जारी रखते हैं। `version` विकल्प के माध्यम से HTTP/3 सक्षम किया जा सकता है।

"MASQUE VPN" शब्द आमतौर पर CONNECT-IP को संदर्भित करता है, न कि CONNECT और CONNECT-UDP के संयोजन को,
जो HTTP प्रॉक्सीइंग का विस्तार है। CONNECT-UDP और CONNECT-IP को IETF में सामूहिक रूप से
[MASQUE](https://datatracker.ietf.org/wg/masque/about/) कहा जाता है; TCP प्रॉक्सीइंग के लिए पारंपरिक CONNECT
विधि स्वयं एक MASQUE प्रोटोकॉल नहीं है।

[HTTP इनबाउंड](/configuration/inbound/http/) और [HTTP आउटबाउंड](/configuration/outbound/http/) देखें।

**3**:

नए `certificate_sha256` और `client_certificate_sha256` TLS विकल्प पूरे सर्टिफ़िकेट के SHA-256 हैश को पिन करते हैं,
जो मौजूदा पब्लिक की पिनिंग विकल्पों के पूरक हैं।

[TLS](/configuration/shared/tls/) देखें।

#### 1.15.0-alpha.6

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.5

* Tailcat समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[Tailcat](https://github.com/tailscale/tailcat) अपने कंट्रोल प्लेन के बिना Tailscale का डेटा प्लेन है:
NAT ट्रैवर्सल के साथ DERP के माध्यम से बूटस्ट्रैप किए गए पॉइंट-टू-पॉइंट WireGuard टनल।

[Tailcat इनबाउंड](/configuration/inbound/tailcat/) और [Tailcat आउटबाउंड](/configuration/outbound/tailcat/) देखें।

DERP सेवा नए `verify_client_inbound` और `verify_client_key` विकल्पों के साथ Tailcat क्लाइंट को सत्यापित कर सकती है,
[DERP सेवा](/configuration/service/derp/#verify_client_inbound) देखें।

#### 1.15.0-alpha.4

* सुधार और बग फ़िक्स

#### 1.14.1

* सुधार और बग फ़िक्स

#### 1.15.0-alpha.3

* नए TCP/IP स्टैक के साथ TUN प्रदर्शन में काफ़ी सुधार किया गया **1**
* सुधार और बग फ़िक्स

**1**:

1.15.0 से, sing-tun अपना ख़ुद का TCP/IP स्टैक इस्तेमाल करता है, जिसमें पिछले सभी कार्यान्वयनों की तुलना में
पीक प्रदर्शन, ऊर्जा दक्षता और मेमोरी उपयोग में काफ़ी सुधार है।
इसका इस्तेमाल करने के लिए `stack` विकल्प हटाएँ।

`stack` विकल्प अप्रचलित है और sing-box 1.17.0 में हटा दिया जाएगा।
[माइग्रेशन](/migration/#tun-स्टैक-माइग्रेट-करें-migrate-tun-stack) देखें।

#### 1.15.0-alpha.1

* Android के लिए पूरी तरह कार्यात्मक `auto_redirect` लागू किया गया **1**
* `on_demand` एंडपॉइंट विकल्प जोड़ा गया **2**
* कैश फ़ाइल राइट बफ़रिंग जोड़ी गई **3**
* सुधार और बग फ़िक्स

**1**:

`auto_redirect` अब ग्राफ़िकल क्लाइंट की रूट सेवा या रूट शेल के माध्यम से Android पर पूरी तरह समर्थित है।

[TUN](/configuration/inbound/tun/#auto_redirect) देखें।

**2**:

आवश्यक होने पर एंडपॉइंट को डिस्कनेक्ट करने की अनुमति देता है।

[WireGuard](/configuration/endpoint/wireguard/#on_demand),
[Tailscale](/configuration/endpoint/tailscale/#on_demand),
[OpenVPN क्लाइंट](/configuration/endpoint/openvpn-client/#on_demand) और
[OpenConnect](/configuration/endpoint/openconnect/#on_demand) देखें।

**3**:

[कैश फ़ाइल](/configuration/experimental/cache-file/#buffer_size) देखें।

#### 1.14.0

1.13 के बाद से महत्वपूर्ण बदलाव:

* iOS और tvOS क्लाइंट [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) पर वापस आ गए हैं **1**
* OpenVPN क्लाइंट और सर्वर समर्थन जोड़ा गया **2**
* OpenConnect क्लाइंट समर्थन जोड़ा गया **3**
* Snell प्रोटोकॉल समर्थन जोड़ा गया **4**
* L3 फ़ॉरवर्डिंग समर्थन और bridge आउटबाउंड जोड़ा गया **5**
* नेटवर्क नेमस्पेस समर्थन जोड़ा गया **6**
* sing-box API सेवा, डैशबोर्ड और रिमोट कंट्रोल की शुरुआत **7**
* `api` कमांड जोड़ा गया **8**
* USB/IP सेवाएँ जोड़ी गईं **9**
* Hysteria Realm सेवा और Hysteria2 NAT ट्रैवर्सल समर्थन जोड़ा गया **10**
* Hysteria2 के लिए Chrome QUIC फ़िंगरप्रिंट पैरोटिंग, BBR प्रोफ़ाइल, हॉप इंटरवल रैंडमाइज़ेशन और gecko obfs जोड़े गए **11**
* `evaluate` DNS नियम एक्शन, रिस्पॉन्स मैच फ़ील्ड और पैरेलल DNS रिस्पॉन्स मूल्यांकन जोड़ा गया **12**
* `ip_version` और `query_type` अब आंतरिक DNS लुकअप पर भी लागू होते हैं **13**
* अपरिभाषित रूल-सेट मिलान सिमैंटिक्स को ठीक किया गया **14**
* ऑप्टिमिस्टिक DNS कैश जोड़ा गया **15**
* DNS क्वेरी टाइमआउट विकल्प जोड़े गए **16**
* mDNS DNS सर्वर और `preferred_by` DNS नियम आइटम जोड़े गए **17**
* `source_mac_address` और `source_hostname` नियम आइटम जोड़े गए **18**
* TUN DNS मोड को कस्टमाइज़ करने की अनुमति दी गई और डिफ़ॉल्ट रूप से इंटरफ़ेस DNS हाइजैक किया गया **19**
* नए UDP NAT विकल्प जोड़े गए **20**
* प्री-मैच के लिए `sniff` समर्थन जोड़ा गया **21**
* HTTP क्लाइंट को एकीकृत किया गया **22**
* HTTP/2 और QUIC पैरामीटर को एकीकृत किया गया **23**
* ACME समर्थन को सर्टिफ़िकेट प्रदाता सिस्टम में रीफ़ैक्टर किया गया **24**
* Cloudflare Origin CA और Tailscale सर्टिफ़िकेट प्रदाता जोड़े गए **25**
* TLS स्पूफ़ जोड़ा गया **26**
* Windows और Apple TLS इंजन तथा Apple HTTP इंजन जोड़े गए **27**
* Tailscale SSH सर्वर और Taildrop समर्थन जोड़ा गया **28**
* JSON Schema समर्थन जोड़ा गया **29**
* रूल-सेट में एकाधिक टैग और `initial_path` समर्थन जोड़ा गया **30**
* `package_name_regex` रूट, DNS और हेडलेस नियम आइटम जोड़ा गया
* `query_client_subnet` और `query_dnssec` DNS नियम आइटम तथा `remove_client_subnet` DNS नियम एक्शन विकल्प जोड़ा गया
* SSH आउटबाउंड के लिए साइफ़र, MAC और की एक्सचेंज एल्गोरिदम विकल्प जोड़े गए
* cloudflared इनबाउंड जोड़ा गया
* `include_mac_address` और `exclude_mac_address` TUN विकल्प जोड़े गए
* `handshake_timeout` TLS विकल्प जोड़ा गया
* Tailscale के लिए `listen_port`, `accept_search_domain` विकल्प जोड़े गए
* फ़ॉर्मैटिंग के दौरान कमेंट सुरक्षित रखे गए
* समझौते के अनुसार [अप्रचलित फ़ीचर](/deprecated/) हटाए गए
* Windows और Linux के लिए [sing-box for Desktop](/clients/desktop/) की शुरुआत **31**
* iOS जेलब्रेक रिलीज़ जोड़ा गया **32**
* Apple/Android/डेस्कटॉप: JSON एडिटर कम्प्लीशन, पावर रिपोर्ट, रिपोर्ट एक्सपोर्ट एन्क्रिप्शन और अपडेटर में सुधार जोड़े गए
* Linux पैकेज और Docker के लिए beta, testing और oldstable रिलीज़ ट्रैक जोड़े गए **33**
* go1.24 के लिए समर्थन हटाया गया **34**
* quic-go को v0.61.0 पर अपडेट किया गया
* gVisor को 20260727.0 पर अपडेट किया गया
* Tailscale को v1.102.1 पर अपडेट किया गया
* uTLS को v1.8.7 पर अपडेट किया गया
* NaiveProxy को v150.0.7871.63-2 पर अपडेट किया गया

**1**:

Apple प्लैटफ़ॉर्म क्लाइंट नए Apple डेवलपर अकाउंट पर माइग्रेट हो गए हैं, और iOS
तथा tvOS क्लाइंट फिर से App Store पर sing-box MT के रूप में उपलब्ध हैं।
पिछले App Store वर्शन (sing-box VT) के उपयोगकर्ताओं को नया एप्लिकेशन इंस्टॉल करना होगा।

एंटाइटलमेंट प्रतिबंधों के कारण, SFM अब macOS App Store पर उपलब्ध नहीं है; इसके बजाय
[स्टैंडअलोन वर्शन](/clients/apple/#डाउनलोड-macos-स्टैंडअलोन-वर्शन-download-macos-standalone-version) का उपयोग करें।
इसकी प्रोफ़ाइल और सेटिंग्स पिछले एप्लिकेशन से विरासत में नहीं मिलतीं, [माइग्रेशन](/migration/#macos-स्टैंडअलोन-क्लाइंट-डेटा-माइग्रेट-करें-migrate-the-macos-standalone-client-data) देखें।

**2**:

नए [OpenVPN क्लाइंट](/configuration/endpoint/openvpn-client/) और
[OpenVPN सर्वर](/configuration/endpoint/openvpn-server/) एंडपॉइंट मानक OpenVPN क्लाइंट और सर्वर के साथ संगत हैं,
जिनमें स्टैटिक-की मोड, लेगेसी साइफ़र और डाइजेस्ट, OpenVPN-संगत सर्टिफ़िकेट जांच, और टनल एड्रेसिंग, MSS गणना,
रीप्ले विंडो, टाइमर तथा TLS पुनः समझौते के विकल्प शामिल हैं। नया [OpenVPN DNS सर्वर](/configuration/dns/server/openvpn/)
OpenVPN सर्वर द्वारा भेजे गए DNS विकल्पों का उपयोग करता है। इंटरैक्टिव क्लाइंट प्रमाणीकरण sing-box ग्राफ़िकल क्लाइंट और
[डैशबोर्ड](https://github.com/SagerNet/sing-box-dashboard) के माध्यम से उपलब्ध है।

**3**:

नया [OpenConnect क्लाइंट](/configuration/endpoint/openconnect/) एंडपॉइंट
Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure और Juniper Network Connect VPN सर्वर का समर्थन करता है,
जिसमें AnyConnect के लिए SSO (सिंगल साइन-ऑन), मौजूदा प्रमाणीकरण सत्र, OIDC Bearer प्रमाणीकरण, AnyConnect कंप्रेशन, और
[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) के माध्यम से Fortinet होस्ट जांच शामिल है।
नया [OpenConnect DNS सर्वर](/configuration/dns/server/openconnect/) भेजे गए स्प्लिट-DNS रिज़ॉल्वर का उपयोग करता है।
इंटरैक्टिव प्रमाणीकरण sing-box ग्राफ़िकल क्लाइंट और
[डैशबोर्ड](https://github.com/SagerNet/sing-box-dashboard) के माध्यम से उपलब्ध है।

**4**:

Surge का मानना है कि क्लोज़्ड-सोर्स रहने और व्यापक रूप से न फैलने से
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)
गुप्त बना रह सकता है, लेकिन 2026 में यह पहले ही असंभव है; यह देखते हुए कि Snell में अब भी ऐसे लाभ हैं
जो अन्य रैंडम-ट्रैफ़िक प्रोटोकॉल में नहीं हैं, जैसे पूर्ण TCP सिमैंटिक्स के साथ मल्टीप्लेक्सिंग समर्थन और
ट्रैफ़िक-विशेषता विविधता, हमने पहिये का फिर से आविष्कार करने के बजाय इसे
[Go में कार्यान्वित किया](https://github.com/SagerNet/sing-snell), जिसमें v5 QUIC प्रॉक्सी को छोड़कर
सभी फ़ीचर शामिल हैं, व्यवहार आधिकारिक कार्यान्वयन के जितना संभव हो उतना अनुरूप है, और प्रदर्शन कम से कम उसके बराबर है।

[Snell इनबाउंड](/configuration/inbound/snell/) और
[Snell आउटबाउंड](/configuration/outbound/snell/) देखें।

**5**:

sing-box 1.13.0 में पेश किए गए ICMP प्रॉक्सी समर्थन के आधार पर, L3 इनबाउंड (TUN, WireGuard और Tailscale) से
आने वाले TCP और UDP ट्रैफ़िक को अब L3 से L4 अनुवाद से गुज़रे बिना सीधे L3 पर WireGuard और Tailscale एंडपॉइंट
पर फ़ॉरवर्ड किया जा सकता है।

नया [`bridge`](/configuration/outbound/bridge/) आउटबाउंड `direct` का L3 समकक्ष है: यह TUN या अन्य L3 एंडपॉइंट से
L3 ट्रैफ़िक (TCP, UDP और ICMP) को सीधे नेटवर्क इंटरफ़ेस से बाहर फ़ॉरवर्ड करता है। इसके लिए विशेषाधिकारों की आवश्यकता होती है
और यह Linux, macOS, Windows (WinDivert के माध्यम से), रूट किए गए Android और जेलब्रोकन iOS पर समर्थित है।
यह [`preferred_by`](/configuration/route/rule/#preferred_by) रूट नियम आइटम के साथ भी काम करता है।

[प्री-मैच](/configuration/shared/pre-match/) देखें।

**6**:

नया [`network_namespaces`](/configuration/network-namespace/) विकल्प इनबाउंड और आउटबाउंड के लिए
Linux नेटवर्क नेमस्पेस को परिभाषित करता है, जिसे नए tun [`netns`](/configuration/inbound/tun/#netns) फ़ील्ड और मौजूदा
[लिसन](/configuration/shared/listen/#netns) तथा [डायल](/configuration/shared/dial/#netns) `netns` फ़ील्ड से टैग द्वारा संदर्भित किया जाता है।

[`unshare`](/configuration/network-namespace/unshare/) प्रकार रूट विशेषाधिकारों की आवश्यकता के बिना स्टार्टअप पर
नेमस्पेस बनाता है: रूटलेस sing-box नेमस्पेस के अंदर tun (`auto_route` और `auto_redirect` सहित) प्रदान कर सकता है,
जिसमें `nsenter` के साथ प्रवेश किया जा सकता है।

**7**:

नई [sing-box API सेवा](/configuration/service/api/) चल रहे sing-box इंस्टेंस को देखने और नियंत्रित करने के लिए
एक gRPC सर्वर है, जो वही इंटरफ़ेस उपलब्ध कराता है जिसका उपयोग ग्राफ़िकल क्लाइंट स्थानीय रूप से करते हैं: सेवा स्थिति,
लॉग, आउटबाउंड समूह (चयन और URL परीक्षण), Clash मोड, कनेक्शन ट्रैकिंग, और नेटवर्क गुणवत्ता परीक्षण, STUN परीक्षण व
Tailscale संचालन जैसे टूल। यह [`dashboard`](/configuration/service/api/#dashboard) विकल्प के माध्यम से अपने लिसनर पर
सीधे [sing-box-dashboard](/configuration/service/api/#dashboard) को डाउनलोड, अपडेट और सर्व भी कर सकता है।

ग्राफ़िकल क्लाइंट API सेवा चलाने वाले रिमोट sing-box इंस्टेंस को नियंत्रित कर सकते हैं।
[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API सेवा के लिए एक नया वेब क्लाइंट है,
जो लगभग ग्राफ़िकल क्लाइंट जैसा ही अनुभव प्रदान करता है। एक सार्वजनिक इंस्टेंस
<http://sing-box-dashboard.sagernet.org> (शॉर्टकट: dash.sing-box.app) पर उपलब्ध है।

**8**:

नया `sing-box api` कमांड [API सेवा](/configuration/service/api/) के लिए एक CLI क्लाइंट है,
जो ग्राफ़िकल क्लाइंट और डैशबोर्ड में उपलब्ध वही संचालन प्रदान करता है।

**9**:

नई [USB/IP सर्वर](/configuration/service/usbip-server/) और
[USB/IP क्लाइंट](/configuration/service/usbip-client/) सेवाएँ [USB/IP](https://usbip.sourceforge.net/) प्रोटोकॉल पर
USB डिवाइस एक्सपोर्ट और इम्पोर्ट करती हैं, जो [sing-usbip](https://github.com/SagerNet/sing-usbip) पर आधारित हैं और
मानक USB/IP के साथ इंटरऑपरेबल रहते हुए हॉटप्लग जोड़ती हैं। कॉन्फ़िग-चयनित स्थानीय डिवाइस एक्सपोर्ट करना (`provider: default`)
Linux, Windows और macOS पर CLI के माध्यम से चलता है और इसके लिए उच्च विशेषाधिकारों की आवश्यकता होती है (macOS में इसके अतिरिक्त
CGO बिल्ड और अक्षम System Integrity Protection आवश्यक है)। `provider: dynamic` के साथ, डिवाइस इसके बजाय ग्राफ़िकल क्लाइंट या
[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) द्वारा API सेवा के माध्यम से रनटाइम पर प्रदान किए जाते हैं।

**10**:

नई [Hysteria Realm सेवा](/configuration/service/hysteria-realm/) Hysteria2 NAT ट्रैवर्सल के लिए एक रेंडेज़वस सेवा है।
NAT के पीछे स्थित Hysteria2 सर्वर नए [`realm`](/configuration/inbound/hysteria2/#realm) इनबाउंड फ़ील्ड के माध्यम से
realm पर पंजीकृत होते हैं, और क्लाइंट नए [`realm`](/configuration/outbound/hysteria2/#realm) आउटबाउंड फ़ील्ड के माध्यम से
realm के ज़रिए उनसे कनेक्ट होते हैं। [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version)
realm कनेक्शन को एक ही IP वर्शन तक सीमित करता है, और [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping)
UPnP या NAT-PMP के माध्यम से स्थानीय गेटवे पर UDP पोर्ट मैपिंग बनाए रखता है।

**11**:

Hysteria2 क्लाइंट कनेक्शन अब डिफ़ॉल्ट रूप से Chrome के QUIC हैंडशेक की नकल (पैरोट) करते हैं,
जिससे हैंडशेक फ़िंगरप्रिंटिंग द्वारा ट्रैफ़िक की पहचान करना कठिन हो जाता है। चूँकि Chrome Ed25519 के लिए
समर्थन घोषित नहीं करता है, इसलिए Ed25519 सर्टिफ़िकेट का उपयोग करने वाले सर्वरों का हैंडशेक विफल हो जाएगा;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) देखें।

साथ ही [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile),
[`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max), और कॉन्फ़िगर करने योग्य
[`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) तथा
[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) के साथ `salamander` के अलावा
एक नए QUIC ट्रैफ़िक ऑबफ़स्केशन प्रकार के रूप में `gecko` जोड़ा गया है।

**12**:

रिस्पॉन्स मैच फ़ील्ड
([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns),
और [`response_extra`](/configuration/dns/rule/#response_extra))
मूल्यांकित DNS रिस्पॉन्स से मिलान करते हैं। ये नए [`match_response`](/configuration/dns/rule/#match_response) फ़ील्ड द्वारा
नियंत्रित होते हैं और पूर्ववर्ती [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS नियम एक्शन द्वारा भरे जाते हैं;
मूल्यांकित रिस्पॉन्स को सीधे [`respond`](/configuration/dns/rule_action/#respond) एक्शन द्वारा भी लौटाया जा सकता है।

`evaluate` प्रत्येक रिस्पॉन्स को एक `tag` असाइन कर सकता है, जिससे कई मूल्यांकित रिस्पॉन्स एक साथ रह सकते हैं और
टैग किए गए `match_response` नियमों के माध्यम से चुने जा सकते हैं। नया [`race`](/configuration/dns/rule_action/#race) फ़ील्ड
रिस्पॉन्स-निर्भर नियमों को समानांतर में प्रतिस्पर्धा करने देता है, जिसमें पहला मिलान करने वाला नियम प्रभावी होता है और
शेष क्वेरी रद्द हो जाती हैं; `speculative` विकल्प रेस नियमों के लंबित रहने के दौरान ही `evaluate` और `route` क्वेरी शुरू कर सकता है।

यह DNS नियमों में लेगेसी एड्रेस फ़िल्टर फ़ील्ड (`match_response` के बिना `ip_cidr`, `ip_is_private`), लेगेसी
`strategy` DNS नियम एक्शन विकल्प, और लेगेसी `rule_set_ip_cidr_accept_empty` DNS नियम आइटम को अप्रचलित करता है;
ये तीनों sing-box 1.16.0 में हटा दिए जाएँगे।
[माइग्रेशन](/migration/#एड्रेस-फ़िल्टर-फ़ील्ड-को-रिस्पॉन्स-मैचिंग-में-माइग्रेट-करें-migrate-address-filter-fields-to-response-matching) देखें।

**13**:

DNS नियमों में `ip_version` और `query_type`, संदर्भित रूल-सेट में `query_type` के साथ, अब प्रत्येक DNS नियम मूल्यांकन पर
प्रभावी होते हैं, जिसमें उन आंतरिक डोमेन रिज़ॉल्यूशन के मिलान भी शामिल हैं जो किसी विशिष्ट DNS सर्वर को लक्षित नहीं करते
(उदाहरण के लिए `server` सेट किए बिना `resolve` रूट नियम एक्शन)। एक ही DNS कॉन्फ़िगरेशन में इन फ़ील्ड को **12** में
अप्रचलित किए गए किसी भी लेगेसी DNS फ़ील्ड के साथ जोड़ना अब समर्थित नहीं है और स्टार्टअप पर अस्वीकार कर दिया जाता है।
[माइग्रेशन](/migration/#dns-नियमों-में-ip_version-और-query_type-के-व्यवहार-में-बदलाव-ip_version-and-query_type-behavior-changes-in-dns-rules) देखें।

**14**:

रूल-सेट मिलान को हमेशा मर्ज किए गए मिलान के रूप में वर्णित किया गया है: रूल-सेट नियमों के फ़ील्ड को संदर्भित करने वाले नियम में
मर्ज किया हुआ माना जाता है। हालाँकि, यह विवरण केवल तभी सहज होता है जब रूल-सेट में `invert` के बिना केवल एक `default` नियम हो।
मर्ज किया गया मिलान अब ठीक इसी स्थिति तक सीमित है; किसी भी अन्य संदर्भित रूल-सेट का मिलान `other field` के रूप में किया जाता है,
जो तब मिलान करता है जब उसका कोई भी नियम अपने आप मिलान करता है।
चूँकि ठीक किए गए मामलों में पिछला व्यवहार प्रभावी रूप से अपरिभाषित, असहज और समझने में कठिन था, इसलिए हम इसे ब्रेकिंग बदलाव नहीं मानते —
सिवाय उन कॉन्फ़िगरेशन के जो इसलिए काम करते थे क्योंकि उनके लेखक को समझ नहीं था कि वे क्यों काम कर रहे थे।

**15**:

ऑप्टिमिस्टिक DNS कैश पृष्ठभूमि में इसे रीफ़्रेश करते हुए तुरंत समय-समाप्त कैश्ड रिस्पॉन्स लौटाता है, जिससे दोहराई जाने वाली
क्वेरी के लिए टेल लेटेंसी कम होती है। यह DNS विकल्पों में [`optimistic`](/configuration/dns/#optimistic) के माध्यम से सक्षम होता है,
और नए [`store_dns`](/configuration/experimental/cache-file/#store_dns) कैश फ़ाइल विकल्प के साथ रीस्टार्ट के बीच सहेजा जा सकता है।
DNS नियम एक्शन और `resolve` रूट नियम एक्शन पर प्रति-क्वेरी
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) फ़ील्ड भी उपलब्ध है।

यह `independent_cache` DNS विकल्प और `store_rdrc` कैश फ़ाइल विकल्प (जिसे `store_dns` से बदल दिया गया है) को अप्रचलित करता है;
दोनों sing-box 1.16.0 में हटा दिए जाएँगे।
[माइग्रेशन](/migration/#स्वतंत्र-dns-कैश-माइग्रेट-करें-migrate-independent-dns-cache) देखें।

**16**:

[`dns.timeout`](/configuration/dns/#timeout) जोड़ा गया है, जिसमें [DNS नियम एक्शन](/configuration/dns/rule_action/#timeout)
और [`resolve` रूट नियम एक्शन](/configuration/route/rule_action/#timeout) के माध्यम से प्रति-क्वेरी ओवरराइड,
तथा [`domain_resolver`](/configuration/shared/dial/#domain_resolver) पर `timeout` फ़ील्ड शामिल है।

**17**:

नया [mDNS DNS सर्वर](/configuration/dns/server/mdns/) स्थानीय नेटवर्क पर मल्टीकास्ट के माध्यम से क्वेरी भेजता है।
डिफ़ॉल्ट [स्थानीय DNS सर्वर](/configuration/dns/server/local/) `*.local.` और IPv4/IPv6 लिंक-लोकल रिवर्स ज़ोन को भी
रिज़ॉल्व करता है, और नया [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) विकल्प
[नेबर रिज़ॉल्वर](/configuration/shared/neighbor/) से सिंगल-लेबल होस्ट का उत्तर देता है।

नया [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS नियम आइटम उन डोमेन से मिलान करता है जिन्हें
सूचीबद्ध DNS सर्वर अपने पसंदीदा नाम मानते हैं। समर्थित सर्वर प्रकार `hosts`,
`local`, `mdns`, `tailscale`, `openvpn`, `openconnect`, और `resolved` हैं।

**18**:

[नेबर रिज़ॉल्यूशन](/configuration/shared/neighbor/) के माध्यम से MAC एड्रेस और होस्टनाम द्वारा LAN डिवाइस का मिलान करने के लिए
नए नियम आइटम। Linux, macOS, या Android और macOS पर ग्राफ़िकल क्लाइंट में समर्थित।

[रूट नियम](/configuration/route/rule/#source_mac_address) और
[DNS नियम](/configuration/dns/rule/#source_mac_address) देखें।

**19**:

TUN इनबाउंड पर [`dns_mode`](/configuration/inbound/tun/#dns_mode) और
[`dns_address`](/configuration/inbound/tun/#dns_address) जोड़ा गया है।
डिफ़ॉल्ट `hijack` मोड अब प्लैटफ़ॉर्म का मूल इंटरफ़ेस DNS सेट करता है (Linux पर `systemd-resolved`,
Windows और Apple पर प्रति-इंटरफ़ेस DNS) और प्लैटफ़ॉर्म-स्तरीय DNS हाइजैकिंग इंस्टॉल करता है (Linux पर `iproute2` नियम,
`auto_redirect` सक्षम होने पर nftables DNAT, `strict_route` सक्षम होने पर Windows पर WFP फ़िल्टर)।

**20**:

नए [UDP NAT](/configuration/shared/udp-nat/) फ़ील्ड
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) और
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN और TProxy इनबाउंड तथा WireGuard एंडपॉइंट के लिए
NAT मैपिंग व फ़िल्टरिंग व्यवहार और अधिकतम UDP NAT सत्रों की संख्या कॉन्फ़िगर करते हैं।

**21**:

`sniff` एक्शन अब UDP कनेक्शन के लिए प्री-मैच में काम करता है।

[प्री-मैच](/configuration/shared/pre-match/#sniff) देखें।

**22**:

नया शीर्ष-स्तरीय [`http_clients`](/configuration/shared/http-client/) विकल्प पुनः प्रयोज्य HTTP क्लाइंट (इंजन, वर्शन, डायलर, TLS,
HTTP/2 और QUIC पैरामीटर) को परिभाषित करता है। आउटबाउंड HTTP अनुरोध करने वाले घटक — रिमोट रूल-सेट, ACME और
Cloudflare Origin CA सर्टिफ़िकेट प्रदाता, और DERP `verify_client_url` — अब पहले प्रत्येक घटक में इनलाइन किए गए
डायल और TLS फ़ील्ड की जगह एक इनलाइन HTTP क्लाइंट ऑब्जेक्ट या `http_clients` प्रविष्टि का टैग स्वीकार करते हैं।

[`route.default_http_client`](/configuration/route/#default_http_client) रिमोट रूल-सेट के लिए डिफ़ॉल्ट क्लाइंट चुनता है।
लेगेसी फ़ॉलबैक (जब `http_clients` पूरी तरह खाली हो तो डिफ़ॉल्ट आउटबाउंड का उपयोग करना) अप्रचलित है और
लेगेसी `download_detour` रिमोट रूल-सेट विकल्प के साथ sing-box 1.16.0 में हटा दिया जाएगा।

**23**:

[HTTP/2](/configuration/shared/http2/) और
[QUIC](/configuration/shared/quic/) पैरामीटर अब QUIC-आधारित आउटबाउंड ([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) और HTTP/2 या HTTP/3 चलाने वाले
HTTP क्लाइंट में साझा किए जाते हैं।

यह Hysteria v1 ट्यूनिंग फ़ील्ड `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` और
`disable_mtu_discovery` को अप्रचलित करता है; ये sing-box 1.16.0 में हटा दिए जाएँगे।

**24**:

TLS में इनलाइन ACME विकल्प अप्रचलित हैं और इन्हें [सर्टिफ़िकेट प्रदाता](/configuration/shared/certificate-provider/) सिस्टम से
बदल दिया गया है, जिसे नए [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS फ़ील्ड के माध्यम से
संदर्भित किया जाता है। [ACME](/configuration/shared/certificate-provider/acme/) प्रदाता `account_key`, `key_type`,
`profile` (IP एड्रेस सर्टिफ़िकेट सहित) और `http_client` विकल्प जोड़ता है, और
[DNS-01 चैलेंज](/configuration/shared/dns01_challenge/) प्रदाताओं को `ttl`, `propagation_delay`, `propagation_timeout`,
`resolvers` और `override_domain` विकल्प मिलते हैं।
[माइग्रेशन](/migration/#इनलाइन-acme-को-सर्टिफ़िकेट-प्रदाता-में-माइग्रेट-करें-migrate-inline-acme-to-certificate-provider) देखें।

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/)
और [Tailscale](/configuration/shared/certificate-provider/tailscale/) देखें।

**26**:

आउटबाउंड TLS [`spoof`](/configuration/shared/tls/#spoof) और
[`spoof_method`](/configuration/shared/tls/#spoof_method) फ़ील्ड, तथा
[`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) रूट नियम एक्शन फ़ील्ड जोड़े गए हैं।
सक्षम होने पर, SNI-फ़िल्टरिंग मिडिलबॉक्स को चकमा देने के लिए वास्तविक हैंडशेक से पहले श्वेतसूचीबद्ध SNI वाला एक नकली
ClientHello भेजा जाता है। इसके लिए Linux और macOS पर `CAP_NET_RAW` + `CAP_NET_ADMIN` या रूट, और Windows पर
प्रशासक विशेषाधिकारों की आवश्यकता होती है (ARM64 समर्थित नहीं है)।

**27**:

आउटबाउंड TLS [`engine`](/configuration/shared/tls/#engine) के लिए नया `windows` मान Windows बिल्ड 17763 या उसके बाद के वर्शन पर
SSPI के माध्यम से Schannel के ज़रिए TLS हैंडशेक रूट करता है।

आउटबाउंड TLS `engine` के लिए नया `apple` मान `Network.framework` के माध्यम से TLS हैंडशेक रूट करता है, और नया `apple`
[HTTP क्लाइंट `engine`](/configuration/shared/http-client/#engine) `NSURLSession` के माध्यम से HTTP अनुरोध रूट करता है।

**28**:

नया [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) फ़ील्ड टेलनेट पोर्ट 22 पर Tailscale SSH सर्वर चलाता है,
जिसकी पहुँच Tailscale एडमिन कंसोल में SSH ACL द्वारा नियंत्रित होती है।

[Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंट अब [Taildrop](https://tailscale.com/kb/1106/taildrop) का भी समर्थन करते हैं।
प्राप्त फ़ाइलें [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) द्वारा कॉन्फ़िगर की गई डायरेक्टरी में
संग्रहीत की जाती हैं; फ़ाइलों को ग्राफ़िकल क्लाइंट, डैशबोर्ड या `sing-box api` कमांड के माध्यम से भेजा और प्रबंधित किया जा सकता है।

**29**:

sing-box अब अपने कॉन्फ़िगरेशन के लिए [JSON Schema](/configuration/schema/) प्रदान करता है, जिससे संगत एडिटर में
कम्प्लीशन और सत्यापन सक्षम होता है। दस्तावेज़ के साथ प्रकाशित स्कीमा को नए शीर्ष-स्तरीय `$schema` फ़ील्ड से चुना जा सकता है,
जबकि नया `sing-box schema` कमांड वर्तमान बाइनरी और उसके बिल्ड टैग से मेल खाने वाली स्कीमा जनरेट करता है।

**30**:

रूल-सेट [`tag`](/configuration/rule-set/#tag) फ़ील्ड अब एक साथ अन्य विकल्प साझा करने वाले कई रूल-सेट को परिभाषित करने के लिए
टैग की एक सूची स्वीकार करता है, जिसमें `path` या `url` में `{tag}` प्लेसहोल्डर को प्रत्येक टैग से बदल दिया जाता है।
नया [`initial_path`](/configuration/rule-set/#initial_path) विकल्प रिमोट रूल-सेट के लिए प्रारंभिक सामग्री प्रदान करता है।

**31**:

नया [sing-box for Desktop](/clients/desktop/) क्लाइंट अन्य मानक sing-box ग्राफ़िकल क्लाइंट के बराबर अनुभव प्रदान करता है,
Windows 10+ (x64 / x86 / arm64) और Linux (x64 / arm64 / armv7l) के लिए उपलब्ध है, और
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) से वितरित किया जाता है।

**32**:

iOS [sing-box for Apple](/clients/apple/) क्लाइंट का एक नया जेलब्रेक बिल्ड उपलब्ध है, जिसे
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) से रूटलेस iOS 15.0+ के लिए `.deb` के रूप में
वितरित किया जाता है (`SFI-iphoneos-arm64.deb`)। App Store और TestFlight बिल्ड के विपरीत, यह डिवाइस पर
[Tailscale SSH सर्वर](/configuration/endpoint/tailscale/#ssh_server) चला सकता है और रूट व DNS नियमों में
[प्रोसेस मिलान](/configuration/route/rule/#process_name) का समर्थन करता है।

**33**:

Linux पैकेज और Docker इमेज अब चार ट्रैक में प्रकाशित किए जाते हैं:
`sing-box` / `latest` (स्थिर रिलीज़), `sing-box-beta` / `latest-beta`
(स्थिर प्री-रिलीज़), `sing-box-testing` / `latest-testing` (टेस्टिंग ब्रांच),
और `sing-box-oldstable` / `latest-oldstable` (पिछली स्थिर ब्रांच)।

**34**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.14.0 को कंपाइल करने के लिए कम से कम Go 1.25 आवश्यक है।

#### 1.14.0-rc.5

* सुधार और बग फ़िक्स

#### 1.13.21

* सुधार और बग फ़िक्स

#### 1.14.0-rc.4

* सुधार और बग फ़िक्स

#### 1.13.20

* सुधार और बग फ़िक्स

#### 1.14.0-rc.2

* Apple प्लैटफ़ॉर्म क्लाइंट को नए Apple डेवलपर अकाउंट पर माइग्रेट किया गया **1**
* सुधार और बग फ़िक्स

**1**:

macOS स्टैंडअलोन क्लाइंट के लिए, प्रोफ़ाइल और सेटिंग्स विरासत में नहीं मिलतीं,
[माइग्रेशन](/migration/#macos-स्टैंडअलोन-क्लाइंट-डेटा-माइग्रेट-करें-migrate-the-macos-standalone-client-data) देखें।

#### 1.14.0-rc.1

* सुधार और बग फ़िक्स

#### 1.13.19

* सुधार और बग फ़िक्स

#### 1.14.0-beta.16

* सुधार और बग फ़िक्स

#### 1.14.0-beta.15

* `api` कमांड जोड़ा गया **1**
* Taildrop समर्थन जोड़ा गया **2**
* Tailscale एंडपॉइंट में `listen_port` विकल्प जोड़ा गया
* सुधार और बग फ़िक्स

**1**:

नया `sing-box api` कमांड [API सेवा](/configuration/service/api/) के लिए एक CLI क्लाइंट है,
जो ग्राफ़िकल क्लाइंट और डैशबोर्ड में उपलब्ध वही संचालन प्रदान करता है।

**2**:

[Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंट अब Tailscale के फ़ाइल साझाकरण फ़ीचर
[Taildrop](https://tailscale.com/kb/1106/taildrop) का समर्थन करते हैं। प्राप्त फ़ाइलें नए
[`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) विकल्प द्वारा कॉन्फ़िगर की गई
डायरेक्टरी में संग्रहीत की जाती हैं (डिफ़ॉल्ट रूप से `Taildrop`)। फ़ाइलों को ग्राफ़िकल क्लाइंट, डैशबोर्ड या नए
`sing-box api` कमांड के माध्यम से भेजा और प्रबंधित किया जा सकता है।

#### 1.14.0-beta.14

* सुधार और बग फ़िक्स

#### 1.13.18

* naiveproxy को v150.0.7871.63-1 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.14.0-beta.10

* सुधार और बग फ़िक्स

#### 1.14.0-beta.7

* Hysteria2 Chrome QUIC फ़िंगरप्रिंट पैरोटिंग जोड़ी गई **1**
* quic-go को v0.61.0 पर अपडेट किया गया
* tailscale को v1.102.1 पर अपडेट किया गया
* gvisor को 20260727.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

**1**:

Hysteria2 क्लाइंट कनेक्शन अब डिफ़ॉल्ट रूप से Chrome के QUIC हैंडशेक की नकल (पैरोट) करते हैं,
जिससे हैंडशेक फ़िंगरप्रिंटिंग द्वारा ट्रैफ़िक की पहचान करना कठिन हो जाता है। चूँकि Chrome Ed25519 के लिए
समर्थन घोषित नहीं करता है, इसलिए Ed25519 सर्टिफ़िकेट का उपयोग करने वाले सर्वरों का हैंडशेक विफल हो जाएगा;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) देखें।

#### 1.14.0-beta.5

* AnyTLS अनुरोधों से क्लाइंट मेटाडेटा को डिफ़ॉल्ट रूप से हटाया गया **1**
* naiveproxy को v150.0.7871.63-1 पर अपडेट किया गया
* सुधार और बग फ़िक्स

**1**:

हमने पाया कि AnyTLS क्लाइंट कार्यान्वयन ऐसा मेटाडेटा अपलोड करता है जो
**ओपन-सोर्स सर्वर द्वारा उपयोग नहीं किया जाता**, और ऐसी रिपोर्टें हैं कि विक्रेता इसका उपयोग
उपयोगकर्ताओं की प्रोफ़ाइलिंग और उनके साथ भेदभाव करने के लिए करते हैं। अब हम इसे डिफ़ॉल्ट रूप से खाली छोड़ते हैं
और आपको इसे कस्टमाइज़ करने की अनुमति देते हैं,
[AnyTLS क्लाइंट मेटाडेटा](/manual/misc/anytls-client-metadata/) देखें।

#### 1.13.16

* AnyTLS अनुरोधों से क्लाइंट मेटाडेटा को डिफ़ॉल्ट रूप से हटाया गया **1**
* सुधार और बग फ़िक्स

**1**:

हमने पाया कि AnyTLS क्लाइंट कार्यान्वयन ऐसा मेटाडेटा अपलोड करता है जो
**ओपन-सोर्स सर्वर द्वारा उपयोग नहीं किया जाता**, और ऐसी रिपोर्टें हैं कि विक्रेता इसका उपयोग
उपयोगकर्ताओं की प्रोफ़ाइलिंग और उनके साथ भेदभाव करने के लिए करते हैं। अब हम इसे डिफ़ॉल्ट रूप से खाली छोड़ते हैं
और आपको इसे कस्टमाइज़ करने की अनुमति देते हैं,
[AnyTLS क्लाइंट मेटाडेटा](/manual/misc/anytls-client-metadata/) देखें।

#### 1.14.0-beta.4

* सुधार और बग फ़िक्स

#### 1.13.15

* सुधार और बग फ़िक्स

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

sing-box अब अपने कॉन्फ़िगरेशन के लिए JSON Schema प्रदान करता है, जिससे संगत एडिटर में
कम्प्लीशन और सत्यापन सक्षम होता है। दस्तावेज़ के साथ प्रकाशित स्कीमा को नए शीर्ष-स्तरीय `$schema` फ़ील्ड से
चुना जा सकता है, जबकि नया `sing-box schema` कमांड वर्तमान बाइनरी और उसके बिल्ड टैग से मेल खाने वाली स्कीमा जनरेट करता है।

हमने macOS, Android, Windows और Linux पर ग्राफ़िकल क्लाइंट में JSON एडिटर अनुभव को भी बेहतर बनाया है,
और स्कीमा-आधारित कम्प्लीशन समर्थन जोड़ा है।

#### 1.14.0-beta.1

* अपरिभाषित रूल-सेट मिलान सिमैंटिक्स को ठीक किया गया **1**
* पैरेलल DNS रिस्पॉन्स मूल्यांकन समर्थन जोड़ा गया **2**
* सुधार और बग फ़िक्स

**1**:

रूल-सेट मिलान को हमेशा मर्ज किए गए मिलान के रूप में वर्णित किया गया है: रूल-सेट नियमों के फ़ील्ड को संदर्भित करने वाले नियम में
मर्ज किया हुआ माना जाता है। हालाँकि, यह विवरण केवल तभी सहज होता है जब रूल-सेट में `invert` के बिना केवल एक `default` नियम हो।
मर्ज किया गया मिलान अब ठीक इसी स्थिति तक सीमित है; किसी भी अन्य संदर्भित रूल-सेट का मिलान `other field` के रूप में किया जाता है,
जो तब मिलान करता है जब उसका कोई भी नियम अपने आप मिलान करता है।
चूँकि ठीक किए गए मामलों में पिछला व्यवहार प्रभावी रूप से अपरिभाषित, असहज और समझने में कठिन था, इसलिए हम इसे ब्रेकिंग बदलाव नहीं मानते —
सिवाय उन कॉन्फ़िगरेशन के जो इसलिए काम करते थे क्योंकि उनके लेखक को समझ नहीं था कि वे क्यों काम कर रहे थे।

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) एक्शन अब प्रत्येक रिस्पॉन्स को एक `tag` असाइन कर सकता है,
जिससे कई मूल्यांकित रिस्पॉन्स एक साथ रह सकते हैं और टैग किए गए [`match_response`](/configuration/dns/rule/#match_response)
नियमों के माध्यम से चुने जा सकते हैं। नया [`race`](/configuration/dns/rule_action/#race) फ़ील्ड रिस्पॉन्स-निर्भर नियमों को
समानांतर में प्रतिस्पर्धा करने देता है, जिसमें पहला मिलान करने वाला नियम प्रभावी होता है और शेष क्वेरी रद्द हो जाती हैं।
नया `speculative` विकल्प रेस नियमों के लंबित रहने के दौरान ही `evaluate` और `route` क्वेरी शुरू कर सकता है,
जिससे संभावित रूप से अप्रयुक्त क्वेरी की कीमत पर लेटेंसी कम होती है।

#### 1.14.0-alpha.50

* OpenVPN इंटरऑपरेबिलिटी में सुधार किया गया **1**
* OpenConnect इंटरऑपरेबिलिटी में सुधार किया गया **2**
* Fortinet होस्ट जांच समर्थन जोड़ा गया **3**
* सुधार और बग फ़िक्स

**1**:

OpenVPN क्लाइंट और सर्वर अब स्टैटिक-की मोड, अतिरिक्त लेगेसी साइफ़र और डाइजेस्ट, और OpenVPN-संगत सर्टिफ़िकेट उद्देश्य,
की यूसेज, एक्सटेंडेड की यूसेज तथा सर्टिफ़िकेट प्रोफ़ाइल जांच के माध्यम से अधिक मौजूदा परिनियोजनों के साथ इंटरऑपरेट करते हैं।
वे टनल एड्रेसिंग, MSS गणना, रीप्ले विंडो, टाइमर और TLS पुनः समझौते के लिए अधिक OpenVPN विकल्पों का भी समर्थन करते हैं।
नया [OpenVPN DNS सर्वर](/configuration/dns/server/openvpn/) OpenVPN सर्वर द्वारा भेजे गए आधुनिक और लेगेसी दोनों
DNS विकल्पों का उपयोग कर सकता है, जबकि sing-box सर्वर दोनों रूप भेज सकता है।

**2**:

OpenConnect क्लाइंट अब मौजूदा प्रमाणीकरण सत्र, OIDC Bearer प्रमाणीकरण, अतिरिक्त प्लैटफ़ॉर्म और AnyConnect मोबाइल
पहचान फ़ील्ड, AnyConnect कंप्रेशन, तथा MTU, DPD और रीकनेक्ट टाइमिंग, TCP कीप-अलाइव और TLS ट्रस्ट व सर्टिफ़िकेट पिनिंग के
नियंत्रणों का समर्थन करता है। नया [OpenConnect DNS सर्वर](/configuration/dns/server/openconnect/) भेजे गए स्प्लिट-DNS
रिज़ॉल्वर और सक्षम होने पर सामान्य भेजे गए रिज़ॉल्वर का उपयोग कर सकता है।

**3**:

[OpenConnect क्लाइंट](/configuration/endpoint/openconnect/) एंडपॉइंट अब नए
[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) विकल्प का उपयोग करके
Fortinet होस्ट जांच परिणाम सबमिट कर सकता है।

#### 1.14.0-alpha.48

* AnyConnect के लिए SSO समर्थन जोड़ा गया **1**
* [डेस्कटॉप क्लाइंट एप्लिकेशन](/clients/desktop/) के लिए Linux समर्थन जोड़ा गया **2**
* सुधार और बग फ़िक्स

**1**:

[OpenConnect क्लाइंट](/configuration/endpoint/openconnect/) एंडपॉइंट अब Cisco AnyConnect सर्वर के लिए
SSO (सिंगल साइन-ऑन) प्रमाणीकरण का समर्थन करता है, जो sing-box ग्राफ़िकल क्लाइंट के माध्यम से उपलब्ध है।

**2**:

[sing-box for Desktop](/clients/desktop/) क्लाइंट अब
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) से Linux (x64 / arm64 / armv7l) के लिए उपलब्ध है।

#### 1.14.0-alpha.47

* OpenVPN क्लाइंट और सर्वर समर्थन जोड़ा गया **1**
* OpenConnect क्लाइंट समर्थन जोड़ा गया **2**
* सुधार और बग फ़िक्स

**1**:

नए [OpenVPN क्लाइंट](/configuration/endpoint/openvpn-client/) और
[OpenVPN सर्वर](/configuration/endpoint/openvpn-server/) एंडपॉइंट मानक OpenVPN क्लाइंट और सर्वर के साथ संगत हैं।
इंटरैक्टिव क्लाइंट प्रमाणीकरण sing-box ग्राफ़िकल क्लाइंट और
[डैशबोर्ड](https://github.com/SagerNet/sing-box-dashboard) के माध्यम से उपलब्ध है।

**2**:

नया [OpenConnect क्लाइंट](/configuration/endpoint/openconnect/) एंडपॉइंट Cisco AnyConnect, GlobalProtect,
Fortinet, F5, Pulse Connect Secure और Juniper Network Connect VPN सर्वर का समर्थन करता है।
इंटरैक्टिव प्रमाणीकरण sing-box ग्राफ़िकल क्लाइंट और
[डैशबोर्ड](https://github.com/SagerNet/sing-box-dashboard) के माध्यम से उपलब्ध है।

#### 1.14.0-alpha.46

* रूल-सेट में एकाधिक टैग समर्थन जोड़ा गया **1**
* नए UDP NAT विकल्प जोड़े गए **2**
* सुधार और बग फ़िक्स

**1**:

रूल-सेट [`tag`](/configuration/rule-set/#tag) फ़ील्ड अब एक साथ अन्य विकल्प साझा करने वाले कई रूल-सेट को परिभाषित करने के लिए
टैग की एक सूची स्वीकार करता है, जिसमें `path` या `url` में `{tag}` प्लेसहोल्डर को प्रत्येक टैग से बदल दिया जाता है।

**2**:

नए [UDP NAT](/configuration/shared/udp-nat/) फ़ील्ड
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) और
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN और TProxy इनबाउंड तथा WireGuard एंडपॉइंट के लिए
NAT मैपिंग व फ़िल्टरिंग व्यवहार और अधिकतम UDP NAT सत्रों की संख्या कॉन्फ़िगर करते हैं।

#### 1.14.0-alpha.45

* Windows क्लाइंट एप्लिकेशन में सुधार किया गया **1**
* सुधार और बग फ़िक्स

**1**:

[Windows क्लाइंट](/clients/desktop/) में अब एक अपडेटर शामिल है, sing-box प्रोफ़ाइल और JSON फ़ाइलों को
Windows के मूल रूप से साझा करने का समर्थन जोड़ा गया है, और Tailscale SSH टर्मिनल को ठीक किया गया है।
[Tailscale SSH सर्वर](/configuration/endpoint/tailscale/#ssh_server) अब ग्राफ़िकल क्लाइंट में किसी भी स्थानीय उपयोगकर्ता
के लिए सत्र खोल सकता है, जबकि कमांड लाइन क्लाइंट उस उपयोगकर्ता तक सीमित रहता है जिसके रूप में sing-box चलता है।
इसके अतिरिक्त, नेटवर्किंग से असंबंधित विशेषाधिकारों का उपयोग करने वाले कॉन्फ़िगरेशन को अब डिफ़ॉल्ट रूप से अस्वीकार कर दिया जाता है;
उन्हें अनुमति देने के लिए एक असुरक्षित मोड उपलब्ध है।

#### 1.14.0-alpha.44

* हमारे [नए Windows क्लाइंट एप्लिकेशन](/clients/desktop/) की शुरुआत **1**
* सुधार और बग फ़िक्स

**1**:

नया [Windows क्लाइंट](/clients/desktop/) अन्य मानक sing-box ग्राफ़िकल क्लाइंट के बराबर अनुभव प्रदान करता है,
Windows 10+ (x64 / x86 / arm64) के लिए उपलब्ध है, और [GitHub Releases](https://github.com/SagerNet/sing-box/releases)
से इंस्टॉलर (`SFW-<version>-<architecture>.exe`) के रूप में वितरित किया जाता है।

#### 1.14.0-alpha.43

* नेटवर्क नेमस्पेस समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

नया [`network_namespaces`](/configuration/network-namespace/) विकल्प इनबाउंड और आउटबाउंड के लिए
Linux नेटवर्क नेमस्पेस को परिभाषित करता है, जिसे नए tun [`netns`](/configuration/inbound/tun/#netns) फ़ील्ड और मौजूदा
[लिसन](/configuration/shared/listen/#netns) तथा [डायल](/configuration/shared/dial/#netns) `netns` फ़ील्ड से टैग द्वारा संदर्भित किया जाता है।

[`unshare`](/configuration/network-namespace/unshare/) प्रकार रूट विशेषाधिकारों की आवश्यकता के बिना स्टार्टअप पर
नेमस्पेस बनाता है: रूटलेस sing-box नेमस्पेस के अंदर tun (`auto_route` और `auto_redirect` सहित) प्रदान कर सकता है,
जिसमें `nsenter` के साथ प्रवेश किया जा सकता है।

#### 1.14.0-alpha.42

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.41

* Windows bridge जोड़ा गया **1**
* bridge के लिए `preferred_by` समर्थन जोड़ा गया **2**
* hysteria2 realm IP वर्शन प्रतिबंध जोड़ा गया **3**
* hysteria2 realm पोर्ट मैपिंग जोड़ी गई **4**
* सुधार और बग फ़िक्स

**1**:

[`bridge`](/configuration/outbound/bridge/) आउटबाउंड अब Windows पर समर्थित है, जिसे WinDivert के माध्यम से
कार्यान्वित किया गया है और इसके लिए प्रशासक विशेषाधिकारों की आवश्यकता होती है।

**2**:

[`bridge`](/configuration/outbound/bridge/) आउटबाउंड अब [`preferred_by`](/configuration/route/rule/#preferred_by)
रूट नियम आइटम के साथ काम करता है। `route` नियम में `preferred_by` को गेट के रूप में उपयोग करने की अनुशंसा की जाती है:
यह केवल [प्री-मैच](/configuration/shared/pre-match/) में मिलान करता है और उन स्थानीय एड्रेस को बाहर रखता है जिन्हें रूट नहीं किया जा सकता।

**3**:

नया [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) इनबाउंड और आउटबाउंड फ़ील्ड
realm कनेक्शन (STUN, होल पंचिंग और परिणामी QUIC पाथ) को एक ही IP वर्शन तक सीमित करता है।

**4**:

नया [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) इनबाउंड और आउटबाउंड फ़ील्ड
UPnP या NAT-PMP के माध्यम से स्थानीय गेटवे पर UDP पोर्ट मैपिंग बनाए रखता है, जिससे इसका समर्थन करने वाले गेटवे के पीछे
होल-पंचिंग की विश्वसनीयता में सुधार होता है।

#### 1.14.0-alpha.40

* bridge आउटबाउंड जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

नया `bridge` आउटबाउंड `direct` का L3 समकक्ष है: यह L3 से L4 अनुवाद से गुज़रे बिना TUN या अन्य L3 एंडपॉइंट से
L3 ट्रैफ़िक (TCP, UDP और ICMP) को सीधे नेटवर्क इंटरफ़ेस से बाहर फ़ॉरवर्ड करता है। इसके लिए विशेषाधिकारों की आवश्यकता होती है
और यह Linux, macOS, रूट किए गए Android और जेलब्रोकन iOS पर समर्थित है।

[Bridge](/configuration/outbound/bridge/) देखें।

#### 1.14.0-alpha.39

* L3 फ़ॉरवर्डिंग समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

sing-box 1.13.0 में पेश किए गए ICMP प्रॉक्सी समर्थन के आधार पर, L3 इनबाउंड (TUN, WireGuard और Tailscale) से
आने वाले TCP और UDP ट्रैफ़िक को अब L3 से L4 अनुवाद से गुज़रे बिना सीधे L3 पर WireGuard और Tailscale एंडपॉइंट
पर फ़ॉरवर्ड किया जा सकता है।

[प्री-मैच](/configuration/shared/pre-match/) देखें।

#### 1.14.0-alpha.38

* Snell प्रोटोकॉल समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

Surge का मानना है कि क्लोज़्ड-सोर्स रहने और व्यापक रूप से न फैलने से
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)
गुप्त बना रह सकता है, लेकिन 2026 में यह पहले ही असंभव है; यह देखते हुए कि Snell में अब भी ऐसे लाभ हैं
जो अन्य रैंडम-ट्रैफ़िक प्रोटोकॉल में नहीं हैं, जैसे पूर्ण TCP सिमैंटिक्स के साथ मल्टीप्लेक्सिंग समर्थन और
ट्रैफ़िक-विशेषता विविधता, हमने पहिये का फिर से आविष्कार करने के बजाय इसे
[Go में कार्यान्वित किया](https://github.com/SagerNet/sing-snell), जिसमें v5 QUIC प्रॉक्सी को छोड़कर
सभी फ़ीचर शामिल हैं, व्यवहार आधिकारिक कार्यान्वयन के जितना संभव हो उतना अनुरूप है, और प्रदर्शन कम से कम उसके बराबर है।

[Snell इनबाउंड](/configuration/inbound/snell/) और
[Snell आउटबाउंड](/configuration/outbound/snell/) देखें।

#### 1.13.14

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.33

* iOS जेलब्रेक रिलीज़ जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

iOS [sing-box for Apple](/clients/apple/) क्लाइंट का एक नया जेलब्रेक बिल्ड उपलब्ध है, जिसे
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) से रूटलेस iOS 15.0+ के लिए `.deb` के रूप में
वितरित किया जाता है (`SFI-iphoneos-arm64.deb`)। App Store और TestFlight बिल्ड के विपरीत, यह डिवाइस पर
[Tailscale SSH सर्वर](/configuration/endpoint/tailscale/#ssh_server) चला सकता है और रूट व DNS नियमों में
[प्रोसेस मिलान](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`, आदि) का समर्थन करता है।

#### 1.14.0-alpha.32

* API सेवा के लिए डैशबोर्ड समर्थन जोड़ा गया **1**
* USB/IP सेवा जोड़ी गई **2**
* सुधार और बग फ़िक्स

**1**:

[sing-box API सेवा](/configuration/service/api/) अब नए [`dashboard`](/configuration/service/api/#dashboard) विकल्प के
माध्यम से कॉन्फ़िगर होकर सीधे अपने लिसनर पर [sing-box-dashboard](/configuration/service/api/#dashboard) को
डाउनलोड, अपडेट और सर्व कर सकती है।

**2**:

नई [USB/IP सर्वर](/configuration/service/usbip-server/) और
[USB/IP क्लाइंट](/configuration/service/usbip-client/) सेवाएँ [USB/IP](https://usbip.sourceforge.net/) प्रोटोकॉल पर
USB डिवाइस एक्सपोर्ट और इम्पोर्ट करती हैं, जो [sing-usbip](https://github.com/SagerNet/sing-usbip) पर आधारित हैं और
मानक USB/IP के साथ इंटरऑपरेबल रहते हुए हॉटप्लग जोड़ती हैं। कॉन्फ़िग-चयनित स्थानीय डिवाइस एक्सपोर्ट करना (`provider: default`)
Linux, Windows और macOS पर CLI के माध्यम से चलता है और इसके लिए उच्च विशेषाधिकारों की आवश्यकता होती है (macOS में इसके अतिरिक्त
CGO बिल्ड और अक्षम System Integrity Protection आवश्यक है)। `provider: dynamic` के साथ, डिवाइस इसके बजाय macOS और
Android पर ग्राफ़िकल क्लाइंट या [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) द्वारा API सेवा के माध्यम से रनटाइम पर प्रदान किए जाते हैं।

#### 1.14.0-alpha.31

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.30

* sing-box API सेवा की शुरुआत **1**
* Apple/Android: रिमोट कंट्रोल की शुरुआत **2**
* sing-box Dashboard की शुरुआत **3**
* सुधार और बग फ़िक्स

**1**:

नई [sing-box API सेवा](/configuration/service/api/) चल रहे sing-box इंस्टेंस को देखने और नियंत्रित करने के लिए
एक gRPC सर्वर है, जो वही इंटरफ़ेस उपलब्ध कराता है जिसका उपयोग ग्राफ़िकल क्लाइंट स्थानीय रूप से करते हैं: सेवा स्थिति,
लॉग, आउटबाउंड समूह (चयन और URL परीक्षण), Clash मोड, कनेक्शन ट्रैकिंग, और नेटवर्क गुणवत्ता परीक्षण, STUN परीक्षण व
Tailscale संचालन जैसे टूल।

**2**:

Apple प्लैटफ़ॉर्म और Android के लिए ग्राफ़िकल क्लाइंट अब API सेवा चलाने वाले रिमोट sing-box इंस्टेंस को नियंत्रित कर सकते हैं।
रिमोट सर्वर (URL और सीक्रेट) सेटिंग्स में प्रबंधित किए जाते हैं; डैशबोर्ड, लॉग, कनेक्शन, समूह और टूल पेज तब
स्थानीय सेवा और रिमोट इंस्टेंस के बीच स्विच कर सकते हैं।

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API सेवा के लिए एक नया वेब क्लाइंट है,
जो लगभग ग्राफ़िकल क्लाइंट जैसा ही अनुभव प्रदान करता है। एक सार्वजनिक इंस्टेंस
<http://sing-box-dashboard.sagernet.org> (शॉर्टकट: dash.sing-box.app) पर उपलब्ध है।

#### 1.14.0-alpha.29

* सुधार और बग फ़िक्स

#### 1.13.13

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.27

* Tailscale SSH सर्वर जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) एंडपॉइंट में एक [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server)
फ़ील्ड जोड़ा गया है, जो टेलनेट पोर्ट 22 पर Tailscale SSH सर्वर चलाता है। पहुँच Tailscale एडमिन कंसोल में SSH ACL द्वारा
नियंत्रित होती है, जो प्रत्येक कनेक्शन को स्थानीय उपयोगकर्ता से मैप करता है (व्यवहार प्लैटफ़ॉर्म के अनुसार बदलता है; iOS और tvOS
अभी समर्थित नहीं हैं)। मान `true` (`{ "enabled": true }` के समतुल्य) हो सकता है, या एक ऑब्जेक्ट जो अतिरिक्त रूप से
[`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty),
[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp), और
[`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) सेट करता है।

#### 1.14.0-alpha.26

* Hysteria2 के लिए gecko obfs जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

मौजूदा `salamander` के अलावा, [Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/#obfstype) और
[आउटबाउंड](/configuration/outbound/hysteria2/#obfstype) के लिए एक नए QUIC ट्रैफ़िक ऑबफ़स्केशन प्रकार के रूप में
`gecko` जोड़ा गया है। Gecko कॉन्फ़िगर करने योग्य [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size)
(डिफ़ॉल्ट 512) और [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (डिफ़ॉल्ट 1200) फ़ील्ड का समर्थन करता है।

#### 1.14.0-alpha.25

* Tailscale एंडपॉइंट डायल फ़ील्ड का अप्रचलन वापस लिया गया और `control_http_client` हटाया गया **1**
* सुधार और बग फ़िक्स

**1**:

`1.14.0-alpha.13` में पेश किए गए [Tailscale](/configuration/endpoint/tailscale/) एंडपॉइंट पर `control_http_client` फ़ील्ड को
हटा दिया गया है, और [डायल फ़ील्ड](/configuration/endpoint/tailscale/#डायल-फ़ील्ड-dial-fields) का अप्रचलन वापस ले लिया गया है।

#### 1.13.12

* naiveproxy को v148.0.7778.96-1 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.14.0-alpha.22

* Hysteria Realm सेवा और Hysteria2 NAT ट्रैवर्सल समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

नई [Hysteria Realm सेवा](/configuration/service/hysteria-realm/) Hysteria2 NAT ट्रैवर्सल के लिए एक रेंडेज़वस सेवा है।
NAT के पीछे स्थित Hysteria2 सर्वर नए [`realm`](/configuration/inbound/hysteria2/#realm) इनबाउंड फ़ील्ड के माध्यम से
realm पर पंजीकृत होते हैं, और क्लाइंट नए [`realm`](/configuration/outbound/hysteria2/#realm) आउटबाउंड फ़ील्ड के माध्यम से
realm के ज़रिए उनसे कनेक्ट होते हैं।

#### 1.14.0-alpha.21

* TUN DNS मोड को कस्टमाइज़ करने की अनुमति दी गई और डिफ़ॉल्ट रूप से इंटरफ़ेस DNS हाइजैक किया गया **1**
* mDNS DNS सर्वर जोड़ा गया **2**
* `preferred_by` DNS नियम आइटम जोड़ा गया **3**
* स्थानीय DNS सर्वर के लिए नेबर-आधारित होस्टनाम रिज़ॉल्यूशन जोड़ा गया **4**
* NaiveProxy को 148.0.7778.96-1 पर अपडेट किया गया
* अधिक TLS स्पूफ़ विधियाँ और रूट नियम एक्शन समर्थन जोड़ा गया **5**
* सुधार और बग फ़िक्स

**1**:

TUN इनबाउंड पर [`dns_mode`](/configuration/inbound/tun/#dns_mode) और
[`dns_address`](/configuration/inbound/tun/#dns_address) जोड़ा गया है।
डिफ़ॉल्ट `hijack` मोड अब प्लैटफ़ॉर्म का मूल इंटरफ़ेस DNS सेट करता है (Linux पर `systemd-resolved`,
Windows और Apple पर प्रति-इंटरफ़ेस DNS) और प्लैटफ़ॉर्म-स्तरीय DNS हाइजैकिंग इंस्टॉल करता है (Linux पर `iproute2` नियम,
`auto_redirect` सक्षम होने पर nftables DNAT, `strict_route` सक्षम होने पर Windows पर WFP फ़िल्टर)।

**2**:

नया [mDNS DNS सर्वर](/configuration/dns/server/mdns/) स्थानीय नेटवर्क पर मल्टीकास्ट के माध्यम से क्वेरी भेजता है।
डिफ़ॉल्ट [स्थानीय DNS सर्वर](/configuration/dns/server/local/) `*.local.` और IPv4/IPv6 लिंक-लोकल रिवर्स ज़ोन को भी
रिज़ॉल्व करता है।

**3**:

नया [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS नियम आइटम उन डोमेन से मिलान करता है जिन्हें
सूचीबद्ध DNS सर्वर अपने पसंदीदा नाम मानते हैं। समर्थित सर्वर प्रकार `hosts`, `local`, `mdns`, `tailscale`, और `resolved` हैं।
पिछले `evaluate` + `ip_accept_any` + `respond` पैटर्न के स्थान पर इस नियम आइटम का उपयोग करने के लिए
[Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) और
[Resolved](/configuration/dns/server/resolved/) उदाहरण पेजों को अपडेट किया गया है।

**4**:

स्थानीय DNS सर्वर पर [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) जोड़ा गया है।
सूचीबद्ध प्रत्यय (प्रत्येक `.` से शुरू होने वाला) उन प्रत्ययों के अंतर्गत सिंगल-लेबल होस्ट के लिए A/AAAA क्वेरी का उत्तर
अपस्ट्रीम के बजाय [नेबर रिज़ॉल्वर](/configuration/shared/neighbor/) से देने का कारण बनते हैं (उदाहरण के लिए `[".", ".lan"]`)।

**5**:

`wrong-ack`, `wrong-md5`, और `wrong-timestamp` [स्पूफ़ विधियाँ](/configuration/shared/tls/#spoof_method) जोड़ी गई हैं,
और आउटबाउंड TLS सेटिंग्स के बिना प्रति-नियम TLS स्पूफ़िंग के लिए रूट नियम एक्शन में
[`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) जोड़ा गया है।

#### 1.14.0-alpha.20

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.19

* फ़ॉर्मैटिंग के दौरान कमेंट सुरक्षित रखे गए
* SSH आउटबाउंड के लिए साइफ़र, MAC और की एक्सचेंज एल्गोरिदम विकल्प जोड़े गए **1**
* DNS क्वेरी टाइमआउट विकल्प जोड़े गए **2**
* सुधार और बग फ़िक्स

**1**:

[SSH](/configuration/outbound/ssh/#cipher) देखें।

**2**:

[`dns.timeout`](/configuration/dns/#timeout) जोड़ा गया है, जिसमें [DNS नियम एक्शन](/configuration/dns/rule_action/#timeout)
और [`resolve` रूट नियम एक्शन](/configuration/route/rule_action/#timeout) के माध्यम से प्रति-क्वेरी ओवरराइड,
तथा [`domain_resolver`](/configuration/shared/dial/#domain_resolver) पर `timeout` फ़ील्ड शामिल है।

#### 1.14.0-alpha.18

* Windows TLS इंजन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

आउटबाउंड TLS [`engine`](/configuration/shared/tls/#engine) के लिए नया `windows` मान SSPI के माध्यम से
Schannel के ज़रिए TLS हैंडशेक रूट करता है। केवल Windows बिल्ड 17763 या उसके बाद के वर्शन (Windows 10 वर्शन 1809,
Windows Server 2019, या नया) पर उपलब्ध; TLS 1.3 केवल Windows 11 या Windows Server 2022 और नए वर्शन पर नेगोशिएट होता है।

#### 1.13.11

* 1.13.9 में आई प्रोसेस सर्चर विफलता ठीक की गई
* सुधार और बग फ़िक्स

#### 1.14.0-alpha.16

* IP एड्रेस सर्टिफ़िकेट के लिए ACME प्रोफ़ाइल समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[ACME सर्टिफ़िकेट प्रदाता](/configuration/shared/certificate-provider/acme/#profile) देखें।

#### 1.13.10

* 1.13.9 में आई प्रोसेस सर्चर विफलता ठीक की गई

#### 1.14.0-alpha.15

* Tailscale DNS के लिए सर्च डोमेन समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[Tailscale DNS सर्वर](/configuration/dns/server/tailscale/#accept_search_domain) देखें।

#### 1.13.9

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.13

* HTTP क्लाइंट को एकीकृत किया गया **1**
* Apple HTTP और TLS इंजन जोड़े गए **2**
* HTTP/2 और QUIC पैरामीटर को एकीकृत किया गया **3**
* TLS स्पूफ़ जोड़ा गया **4**
* सुधार और बग फ़िक्स

**1**:

नया शीर्ष-स्तरीय [`http_clients`](/configuration/shared/http-client/) विकल्प पुनः प्रयोज्य HTTP क्लाइंट (इंजन, वर्शन, डायलर, TLS,
HTTP/2 और QUIC पैरामीटर) को परिभाषित करता है। आउटबाउंड HTTP अनुरोध करने वाले घटक — रिमोट रूल-सेट, ACME और
Cloudflare Origin CA सर्टिफ़िकेट प्रदाता, DERP `verify_client_url`, और Tailscale `control_http_client` — अब पहले प्रत्येक
घटक में इनलाइन किए गए डायल और TLS फ़ील्ड की जगह एक इनलाइन HTTP क्लाइंट ऑब्जेक्ट या `http_clients` प्रविष्टि का टैग स्वीकार करते हैं।

[`route.default_http_client`](/configuration/route/#default_http_client) रिमोट रूल-सेट के लिए डिफ़ॉल्ट HTTP क्लाइंट चुनता है;
यदि खाली हो, तो पहली `http_clients` प्रविष्टि का उपयोग किया जाता है। लेगेसी फ़ॉलबैक (जब `http_clients` पूरी तरह खाली हो तो
डिफ़ॉल्ट आउटबाउंड का उपयोग करना) अप्रचलित है और लेगेसी `download_detour` रिमोट रूल-सेट विकल्प तथा Tailscale एंडपॉइंट पर
लेगेसी डायलर फ़ील्ड के साथ sing-box 1.16.0 में हटा दिया जाएगा।

**2**:

Apple प्लैटफ़ॉर्म पर दो स्वतंत्र स्थानों पर एक नया `apple` इंजन उपलब्ध है:

* [HTTP क्लाइंट `engine`](/configuration/shared/http-client/#engine) —
  `NSURLSession` के माध्यम से HTTP अनुरोध रूट करता है।
* आउटबाउंड TLS [`engine`](/configuration/shared/tls/#engine) — डायरेक्ट TCP TLS क्लाइंट कनेक्शन के लिए
  `Network.framework` के माध्यम से TLS हैंडशेक रूट करता है।

दोनों इंजनों की प्लैटफ़ॉर्म सीमाएँ प्रत्येक फ़ील्ड पर प्रलेखित हैं।

**3**:

[HTTP/2](/configuration/shared/http2/) और
[QUIC](/configuration/shared/quic/) पैरामीटर
(`idle_timeout`, `keep_alive_period`, `stream_receive_window`,
`connection_receive_window`, `max_concurrent_streams`,
`initial_packet_size`, `disable_path_mtu_discovery`) अब QUIC-आधारित आउटबाउंड
([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/),
[TUIC](/configuration/outbound/tuic/)) और HTTP/2 या HTTP/3 चलाने वाले HTTP क्लाइंट में साझा किए जाते हैं।

यह Hysteria v1 ट्यूनिंग फ़ील्ड `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` और
`disable_mtu_discovery` को अप्रचलित करता है; ये sing-box 1.16.0 में हटा दिए जाएँगे।

**4**:

आउटबाउंड TLS [`spoof`](/configuration/shared/tls/#spoof) और [`spoof_method`](/configuration/shared/tls/#spoof_method)
फ़ील्ड जोड़े गए हैं। सक्षम होने पर, SNI-फ़िल्टरिंग मिडिलबॉक्स को चकमा देने के लिए वास्तविक हैंडशेक से पहले श्वेतसूचीबद्ध SNI
वाला एक नकली ClientHello भेजा जाता है। इसके लिए Linux और macOS पर `CAP_NET_RAW` + `CAP_NET_ADMIN` या रूट, और
Windows पर प्रशासक विशेषाधिकारों की आवश्यकता होती है (ARM64 समर्थित नहीं है)। IP-लिटरल सर्वर नाम अस्वीकार कर दिए जाते हैं।

#### 1.14.0-alpha.12

* जब एड्रेस प्रकार कॉन्फ़िगर न हो तो fake-ip DNS सर्वर द्वारा SUCCESS लौटाने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.13.8

* naiveproxy को v147.0.7727.49-1 पर अपडेट किया गया
* जब एड्रेस प्रकार कॉन्फ़िगर न हो तो fake-ip DNS सर्वर द्वारा SUCCESS लौटाने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.14.0-alpha.11

* ऑप्टिमिस्टिक DNS कैश जोड़ा गया **1**
* NaiveProxy को 147.0.7727.49 पर अपडेट किया गया
* सुधार और बग फ़िक्स

**1**:

ऑप्टिमिस्टिक DNS कैश पृष्ठभूमि में इसे रीफ़्रेश करते हुए तुरंत समय-समाप्त कैश्ड रिस्पॉन्स लौटाता है, जिससे दोहराई जाने वाली
क्वेरी के लिए टेल लेटेंसी कम होती है। यह DNS विकल्पों में [`optimistic`](/configuration/dns/#optimistic) के माध्यम से सक्षम होता है,
और नए [`store_dns`](/configuration/experimental/cache-file/#store_dns) कैश फ़ाइल विकल्प के साथ रीस्टार्ट के बीच सहेजा जा सकता है।
DNS नियम एक्शन और `resolve` रूट नियम एक्शन पर प्रति-क्वेरी
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) फ़ील्ड भी उपलब्ध है।

यह `independent_cache` DNS विकल्प और `store_rdrc` कैश फ़ाइल विकल्प (जिसे `store_dns` से बदल दिया गया है) को अप्रचलित करता है;
दोनों sing-box 1.16.0 में हटा दिए जाएँगे।
[माइग्रेशन](/migration/#स्वतंत्र-dns-कैश-माइग्रेट-करें-migrate-independent-dns-cache) देखें।

#### 1.14.0-alpha.10

* `evaluate` DNS नियम एक्शन और रिस्पॉन्स मैच फ़ील्ड जोड़े गए **1**
* `ip_version` और `query_type` अब आंतरिक DNS लुकअप पर भी लागू होते हैं **2**
* `package_name_regex` रूट, DNS और हेडलेस नियम आइटम जोड़ा गया **3**
* cloudflared इनबाउंड जोड़ा गया **4**
* सुधार और बग फ़िक्स

**1**:

रिस्पॉन्स मैच फ़ील्ड
([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns),
और [`response_extra`](/configuration/dns/rule/#response_extra))
मूल्यांकित DNS रिस्पॉन्स से मिलान करते हैं। ये नए [`match_response`](/configuration/dns/rule/#match_response) फ़ील्ड द्वारा
नियंत्रित होते हैं और पूर्ववर्ती [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS नियम एक्शन द्वारा भरे जाते हैं;
मूल्यांकित रिस्पॉन्स को सीधे [`respond`](/configuration/dns/rule_action/#respond) एक्शन द्वारा भी लौटाया जा सकता है।

यह DNS नियमों में लेगेसी एड्रेस फ़िल्टर फ़ील्ड (`match_response` के बिना `ip_cidr`, `ip_is_private`), लेगेसी
`strategy` DNS नियम एक्शन विकल्प, और लेगेसी `rule_set_ip_cidr_accept_empty` DNS नियम आइटम को अप्रचलित करता है;
ये तीनों sing-box 1.16.0 में हटा दिए जाएँगे।
[माइग्रेशन](/migration/#एड्रेस-फ़िल्टर-फ़ील्ड-को-रिस्पॉन्स-मैचिंग-में-माइग्रेट-करें-migrate-address-filter-fields-to-response-matching) देखें।

**2**:

DNS नियमों में `ip_version` और `query_type`, संदर्भित रूल-सेट में `query_type` के साथ, अब प्रत्येक DNS नियम मूल्यांकन पर
प्रभावी होते हैं, जिसमें उन आंतरिक डोमेन रिज़ॉल्यूशन के मिलान भी शामिल हैं जो किसी विशिष्ट DNS सर्वर को लक्षित नहीं करते
(उदाहरण के लिए `server` सेट किए बिना `resolve` रूट नियम एक्शन)। एक ही DNS कॉन्फ़िगरेशन में इन फ़ील्ड को **1** में
अप्रचलित किए गए किसी भी लेगेसी DNS फ़ील्ड के साथ जोड़ना अब समर्थित नहीं है और स्टार्टअप पर अस्वीकार कर दिया जाता है।
[माइग्रेशन](/migration/#dns-नियमों-में-ip_version-और-query_type-के-व्यवहार-में-बदलाव-ip_version-and-query_type-behavior-changes-in-dns-rules) देखें।

**3**:

[रूट नियम](/configuration/route/rule/#package_name_regex),
[DNS नियम](/configuration/dns/rule/#package_name_regex) और
[हेडलेस नियम](/configuration/rule-set/headless-rule/#package_name_regex) देखें।

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) देखें।

#### 1.13.7

* सुधार और बग फ़िक्स

#### 1.13.6

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.8

* Hysteria2 के लिए BBR प्रोफ़ाइल और हॉप इंटरवल रैंडमाइज़ेशन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/#bbr_profile) और [Hysteria2 आउटबाउंड](/configuration/outbound/hysteria2/#bbr_profile) देखें।

#### 1.13.5

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.7

* सुधार और बग फ़िक्स

#### 1.13.4

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.4

* ACME समर्थन को सर्टिफ़िकेट प्रदाता सिस्टम में रीफ़ैक्टर किया गया **1**
* Cloudflare Origin CA सर्टिफ़िकेट प्रदाता जोड़ा गया **2**
* Tailscale सर्टिफ़िकेट प्रदाता जोड़ा गया **3**
* सुधार और बग फ़िक्स

**1**:

[सर्टिफ़िकेट प्रदाता](/configuration/shared/certificate-provider/) और [माइग्रेशन](/migration/#इनलाइन-acme-को-सर्टिफ़िकेट-प्रदाता-में-माइग्रेट-करें-migrate-inline-acme-to-certificate-provider) देखें।

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) देखें।

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) देखें।

#### 1.13.3

* रिलीज़ में OpenWrt और Alpine APK पैकेज जोड़े गए **1**
* macOS 10.13 High Sierra पर बैकपोर्ट किया गया **2**
* OCM सेवा: Responses API के लिए WebSocket समर्थन जोड़ा गया **3**
* सुधार और बग फ़िक्स

**1**:

Alpine APK फ़ाइलें फ़ाइलनाम में `linux` का उपयोग करती हैं ताकि उन्हें `openwrt` उपसर्ग का उपयोग करने वाले OpenWrt APK से अलग किया जा सके:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

लेगेसी macOS बाइनरी (`-legacy-macos-10.13` प्रत्यय वाली) अब [SagerNet/go](https://github.com/SagerNet/go) के
पैच के साथ Go 1.25 का उपयोग करके निर्मित, macOS 10.13 High Sierra का समर्थन करती हैं।

**3**:

[OCM](/configuration/service/ocm) देखें।

#### 1.12.24

* सुधार और बग फ़िक्स

#### 1.14.0-alpha.2

* रिलीज़ में OpenWrt और Alpine APK पैकेज जोड़े गए **1**
* macOS 10.13 High Sierra पर बैकपोर्ट किया गया **2**
* OCM सेवा: Responses API के लिए WebSocket समर्थन जोड़ा गया **3**
* सुधार और बग फ़िक्स

**1**:

Alpine APK फ़ाइलें फ़ाइलनाम में `linux` का उपयोग करती हैं ताकि उन्हें `openwrt` उपसर्ग का उपयोग करने वाले OpenWrt APK से अलग किया जा सके:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

लेगेसी macOS बाइनरी (`-legacy-macos-10.13` प्रत्यय वाली) अब [SagerNet/go](https://github.com/SagerNet/go) के
पैच के साथ Go 1.25 का उपयोग करके निर्मित, macOS 10.13 High Sierra का समर्थन करती हैं।

**3**:

[OCM](/configuration/service/ocm) देखें।

#### 1.14.0-alpha.1

* `source_mac_address` और `source_hostname` नियम आइटम जोड़े गए **1**
* `include_mac_address` और `exclude_mac_address` TUN विकल्प जोड़े गए **2**
* NaiveProxy को 145.0.7632.159 पर अपडेट किया गया **3**
* सुधार और बग फ़िक्स

**1**:

नेबर रिज़ॉल्यूशन के माध्यम से MAC एड्रेस और होस्टनाम द्वारा LAN डिवाइस का मिलान करने के लिए नए नियम आइटम।
Linux, macOS, या Android और macOS पर ग्राफ़िकल क्लाइंट में समर्थित।

[रूट नियम](/configuration/route/rule/#source_mac_address), [DNS नियम](/configuration/dns/rule/#source_mac_address) और [नेबर रिज़ॉल्यूशन](/configuration/shared/neighbor/) देखें।

**2**:

MAC एड्रेस द्वारा डिवाइस को TUN रूटिंग से सीमित या बाहर करें।
केवल `auto_route` और `auto_redirect` सक्षम होने पर Linux पर समर्थित।

[TUN](/configuration/inbound/tun/#include_mac_address) देखें।

**3**:

यह NaiveProxy की ओर से आधिकारिक अपडेट नहीं है। इसके बजाय, यह Project S द्वारा अनुरक्षित Chromium कोडबेस अपडेट है।

#### 1.13.2

* सुधार और बग फ़िक्स

#### 1.13.1

* सुधार और बग फ़िक्स

#### 1.12.14

* बैकपोर्ट फ़िक्स

#### 1.13.0

1.12 के बाद से महत्वपूर्ण बदलाव:

* NaiveProxy आउटबाउंड जोड़ा गया **1**
* `auto_redirect` के लिए प्री-मैच समर्थन जोड़ा गया **2**
* `auto_redirect` में सुधार किया गया **3**
* Chrome Root Store सर्टिफ़िकेट विकल्प जोड़ा गया **4**
* ACME DNS-01 चैलेंज प्रदाताओं के लिए नए विकल्प जोड़े गए **5**
* Linux और Windows के लिए Wi-Fi स्थिति समर्थन जोड़ा गया **6**
* TLS विकल्पों के लिए कर्व प्राथमिकताएँ, पिन्ड पब्लिक की SHA256, mTLS और ECH `query_server_name` जोड़े गए **7**
* kTLS समर्थन जोड़ा गया **8**
* ICMP इको (पिंग) प्रॉक्सी समर्थन जोड़ा गया **9**
* `interface_address`, `network_interface_address` और `default_interface_address` नियम आइटम जोड़े गए **10**
* `preferred_by` रूट नियम आइटम जोड़ा गया **11**
* `local` DNS सर्वर में सुधार किया गया **12**
* लिसन और डायल फ़ील्ड के लिए `disable_tcp_keep_alive`, `tcp_keep_alive` और `tcp_keep_alive_interval` विकल्प जोड़े गए **13**
* डायल फ़ील्ड के लिए `bind_address_no_port` विकल्प जोड़ा गया **14**
* Tailscale एंडपॉइंट के लिए सिस्टम इंटरफ़ेस, रिले सर्वर और विज्ञापन टैग विकल्प जोड़े गए **15**
* Claude Code Multiplexer सेवा जोड़ी गई **16**
* OpenAI Codex Multiplexer सेवा जोड़ी गई **17**
* Apple/Android: GUI को रीफ़ैक्टर किया गया
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) के माध्यम से कॉन्फ़िगरेशन साझा करने का समर्थन जोड़ा गया
* Android: Xposed के माध्यम से VPN पहचान का प्रतिरोध करने का समर्थन जोड़ा गया
* go1.23 के लिए समर्थन हटाया गया **18**
* Android 5.0 के लिए समर्थन हटाया गया **19**
* uTLS को v1.8.2 पर अपडेट किया गया **20**
* quic-go को v0.59.0 पर अपडेट किया गया
* gVisor को v20250811 पर अपडेट किया गया
* Tailscale को v1.92.4 पर अपडेट किया गया

**1**:

NaiveProxy आउटबाउंड अब QUIC, ECH, UDP over TCP, और कॉन्फ़िगर करने योग्य QUIC कंजेशन कंट्रोल का समर्थन करता है।

केवल Apple प्लैटफ़ॉर्म, Android, Windows और कुछ Linux आर्किटेक्चर पर उपलब्ध।
प्रत्येक Windows रिलीज़ में `libcronet.dll` शामिल है —
सुनिश्चित करें कि यह फ़ाइल `sing-box.exe` वाली ही डायरेक्टरी में या `PATH` में सूचीबद्ध किसी डायरेक्टरी में हो।

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/) देखें।

**2**:

`auto_redirect` अब आपको रूटिंग नियमों के आधार पर कनेक्शन के लिए sing-box को बायपास करने की अनुमति देता है।

इस फ़ीचर का समर्थन करने के लिए एक नया नियम एक्शन `bypass` पेश किया गया है। प्री-मैच के दौरान मिलान होने पर,
कनेक्शन sing-box को बायपास कर देगा और सीधे कनेक्ट हो जाएगा।

इस फ़ीचर के लिए `auto_redirect` सक्षम होने के साथ Linux आवश्यक है।

[प्री-मैच](/configuration/shared/pre-match/) और [नियम एक्शन](/configuration/route/rule_action/#bypass) देखें।

**3**:

संगतता समस्याओं को ठीक करने के लिए `auto_redirect` अब डिफ़ॉल्ट रूप से MPTCP कनेक्शन को अस्वीकार करता है।
आप इसे नए `exclude_mptcp` विकल्प के माध्यम से sing-box को बायपास करने के लिए बदल सकते हैं।

सिस्टम डिफ़ॉल्ट नियमों (32766: main, 32767: default) के बाद जाँचा जाने वाला एक फ़ॉलबैक iproute2 नियम जोड़ा गया है,
जो यह सुनिश्चित करता है कि सिस्टम तालिकाओं में कोई रूट न मिलने पर ट्रैफ़िक sing-box तालिका पर रूट हो।
नियम इंडेक्स को `auto_redirect_iproute2_fallback_rule_index` (डिफ़ॉल्ट: 32768) के माध्यम से कस्टमाइज़ किया जा सकता है।

[TUN](/configuration/inbound/tun/#exclude_mptcp) देखें।

**4**:

`mozilla` के साथ नए सर्टिफ़िकेट स्टोर विकल्प के रूप में `chrome` जोड़ा गया है।
दोनों स्टोर चीन-आधारित CA सर्टिफ़िकेट को फ़िल्टर करके बाहर कर देते हैं।

[सर्टिफ़िकेट](/configuration/certificate/#store) देखें।

**5**:

[DNS-01 चैलेंज](/configuration/shared/dns01_challenge/) देखें।

**6**:

`wifi_ssid` और `wifi_bssid` पर आधारित रूटिंग नियमों को सक्षम करने के लिए sing-box अब Linux और Windows पर
Wi-Fi स्थिति की निगरानी कर सकता है।

[Wi-Fi स्थिति](/configuration/shared/wifi-state/) देखें।

**7**:

[TLS](/configuration/shared/tls/) देखें।

**8**:

TLS इनबाउंड के लिए `kernel_tx` और `kernel_rx` विकल्प जोड़े गए हैं।
TLS 1.3 के साथ Linux 5.1+ पर `splice(2)` के माध्यम से कर्नेल-स्तरीय TLS ऑफ़लोडिंग सक्षम करता है।

[TLS](/configuration/shared/tls/) देखें।

**9**:

sing-box अब ICMP इको (पिंग) अनुरोधों को प्रॉक्सी कर सकता है।
रूट नियमों के लिए एक नया `icmp` नेटवर्क प्रकार उपलब्ध है।
TUN, WireGuard और Tailscale इनबाउंड से Direct, WireGuard और Tailscale आउटबाउंड तक समर्थित।
`reject` एक्शन भी ICMP इको अनुरोधों का उत्तर दे सकता है।

**10**:

इंटरफ़ेस IP एड्रेस के आधार पर मिलान के लिए नए नियम आइटम, जो रूट नियमों, DNS नियमों और रूल-सेट में उपलब्ध हैं।

**11**:

आउटबाउंड के पसंदीदा रूट से मिलान करता है।
Tailscale के लिए: MagicDNS डोमेन और पियर के अनुमत IP। WireGuard के लिए: पियर के अनुमत IP।

**12**:

`local` DNS सर्वर अब प्लैटफ़ॉर्म-नेटिव रिज़ॉल्यूशन का उपयोग करता है:
Apple प्लैटफ़ॉर्म पर `getaddrinfo`/libresolv, Linux पर systemd-resolved DBus।
इससे बाहर निकलने के लिए एक नया `prefer_go` विकल्प उपलब्ध है।

[स्थानीय DNS](/configuration/dns/server/local/) देखें।

**13**:

डिफ़ॉल्ट TCP कीप-अलाइव प्रारंभिक अवधि को 10 मिनट से अपडेट करके 5 मिनट कर दिया गया है।

[डायल फ़ील्ड](/configuration/shared/dial/#tcp_keep_alive) देखें।

**14**:

स्रोत एड्रेस से स्पष्ट रूप से बाइंड करते समय Linux सॉकेट विकल्प `IP_BIND_ADDRESS_NO_PORT` समर्थन जोड़ा गया है।

यह कई कनेक्शन के लिए एक ही स्रोत पोर्ट का पुनः उपयोग करने की अनुमति देता है, जिससे उच्च-समवर्ती प्रॉक्सी परिदृश्यों के लिए स्केलेबिलिटी बेहतर होती है।

[डायल फ़ील्ड](/configuration/shared/dial/#bind_address_no_port) देखें।

**15**:

Tailscale एंडपॉइंट अब सीधे ट्रैफ़िक संभालने के लिए सिस्टम TUN इंटरफ़ेस बना सकता है।
आने वाले रिले कनेक्शन के लिए नए `relay_server_port` और `relay_server_static_endpoints` विकल्प।
ACL टैग विज्ञापन के लिए नया `advertise_tags` विकल्प।

[Tailscale एंडपॉइंट](/configuration/endpoint/tailscale/) देखें।

**16**:

CCM (Claude Code Multiplexer) सेवा आपको कस्टम टोकन के माध्यम से अपनी स्थानीय Claude Code सदस्यता को रिमोट रूप से एक्सेस करने की अनुमति देती है, जिससे रिमोट क्लाइंट पर OAuth प्रमाणीकरण की आवश्यकता समाप्त हो जाती है।

[CCM](/configuration/service/ccm) देखें।

**17**:

[OCM](/configuration/service/ocm) देखें।

**18**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.13.0 को कंपाइल करने के लिए कम से कम Go 1.24 आवश्यक है।

**19**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.13.0 Android 5.0 का समर्थन करने वाला अंतिम वर्शन होगा,
और वह भी केवल एक अलग लेगेसी बिल्ड (`-legacy-android-5` प्रत्यय के साथ) के माध्यम से।

स्टैंडअलोन बाइनरी के लिए, न्यूनतम Android वर्शन को बढ़ाकर Android 6.0 कर दिया गया है,
क्योंकि Termux के लिए Android 7.0 या उसके बाद का वर्शन आवश्यक है।

**20**:

यह अपडेट Chrome 120+ फ़िंगरप्रिंट के लिए गायब पैडिंग एक्सटेंशन को ठीक करता है।

साथ ही, दस्तावेज़ को uTLS फ़िंगरप्रिंटिंग कमज़ोरियों के बारे में एक चेतावनी के साथ अपडेट किया गया है।
मौलिक आर्किटेक्चरल सीमाओं के कारण सेंसरशिप बायपास के लिए uTLS की अनुशंसा नहीं की जाती है;
TLS फ़िंगरप्रिंट प्रतिरोध के लिए इसके बजाय NaiveProxy का उपयोग करें।

#### 1.12.23

* सुधार और बग फ़िक्स

#### 1.13.0-rc.5

* NaiveProxy आउटबाउंड के लिए `mipsle`, `mips64le`, `riscv64` और `loong64` समर्थन जोड़ा गया

#### 1.12.22

* सुधार और बग फ़िक्स

#### 1.13.0-rc.3

* सुधार और बग फ़िक्स

#### 1.12.21

* सुधार और बग फ़िक्स

#### 1.13.0-rc.2

* सुधार और बग फ़िक्स

#### 1.12.20

* सुधार और बग फ़िक्स

#### 1.13.0-rc.1

* सुधार और बग फ़िक्स

#### 1.12.19

* सुधार और बग फ़िक्स

#### 1.13.0-beta.8

* `auto_redirect` के लिए फ़ॉलबैक रूटिंग नियम जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

सिस्टम डिफ़ॉल्ट नियमों (32766: main, 32767: default) के बाद जाँचा जाने वाला एक फ़ॉलबैक iproute2 नियम जोड़ा गया है,
जो यह सुनिश्चित करता है कि सिस्टम तालिकाओं में कोई रूट न मिलने पर ट्रैफ़िक sing-box तालिका पर रूट हो।

नियम इंडेक्स को `auto_redirect_iproute2_fallback_rule_index` (डिफ़ॉल्ट: 32768) के माध्यम से कस्टमाइज़ किया जा सकता है।

#### 1.12.18

* `auto_redirect` के लिए फ़ॉलबैक रूटिंग नियम जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

सिस्टम डिफ़ॉल्ट नियमों (32766: main, 32767: default) के बाद जाँचा जाने वाला एक फ़ॉलबैक iproute2 नियम जोड़ा गया है,
जो यह सुनिश्चित करता है कि सिस्टम तालिकाओं में कोई रूट न मिलने पर ट्रैफ़िक sing-box तालिका पर रूट हो।

नियम इंडेक्स को `auto_redirect_iproute2_fallback_rule_index` (डिफ़ॉल्ट: 32768) के माध्यम से कस्टमाइज़ किया जा सकता है।

#### 1.13.0-beta.6

* uTLS को v1.8.2 पर अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**:

यह अपडेट Chrome 120+ फ़िंगरप्रिंट के लिए गायब पैडिंग एक्सटेंशन को ठीक करता है।

साथ ही, दस्तावेज़ को uTLS फ़िंगरप्रिंटिंग कमज़ोरियों के बारे में एक चेतावनी के साथ अपडेट किया गया है।
मौलिक आर्किटेक्चरल सीमाओं के कारण सेंसरशिप बायपास के लिए uTLS की अनुशंसा नहीं की जाती है;
TLS फ़िंगरप्रिंट प्रतिरोध के लिए इसके बजाय NaiveProxy का उपयोग करें।

#### 1.12.17

* uTLS को v1.8.2 पर अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**:

यह अपडेट Chrome 120+ फ़िंगरप्रिंट के लिए गायब पैडिंग एक्सटेंशन को ठीक करता है।

साथ ही, दस्तावेज़ को uTLS फ़िंगरप्रिंटिंग कमज़ोरियों के बारे में एक चेतावनी के साथ अपडेट किया गया है।
मौलिक आर्किटेक्चरल सीमाओं के कारण सेंसरशिप बायपास के लिए uTLS की अनुशंसा नहीं की जाती है;
TLS फ़िंगरप्रिंट प्रतिरोध के लिए इसके बजाय NaiveProxy का उपयोग करें।

#### 1.13.0-beta.5

* सुधार और बग फ़िक्स

#### 1.12.16

* सुधार और बग फ़िक्स

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) के माध्यम से कॉन्फ़िगरेशन साझा करने का समर्थन जोड़ा गया
* Android: Xposed के माध्यम से VPN पहचान का प्रतिरोध करने का समर्थन जोड़ा गया
* quic-go को v0.59.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.13.0-beta.2

* डायल फ़ील्ड के लिए `bind_address_no_port` विकल्प जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

स्रोत एड्रेस से स्पष्ट रूप से बाइंड करते समय Linux सॉकेट विकल्प `IP_BIND_ADDRESS_NO_PORT` समर्थन जोड़ा गया है।

यह कई कनेक्शन के लिए एक ही स्रोत पोर्ट का पुनः उपयोग करने की अनुमति देता है, जिससे उच्च-समवर्ती प्रॉक्सी परिदृश्यों के लिए स्केलेबिलिटी बेहतर होती है।

[डायल फ़ील्ड](/configuration/shared/dial/#bind_address_no_port) देखें।

#### 1.13.0-beta.1

* Tailscale एंडपॉइंट के लिए सिस्टम इंटरफ़ेस समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

Tailscale एंडपॉइंट अब सीधे ट्रैफ़िक संभालने के लिए सिस्टम TUN इंटरफ़ेस बना सकता है।

[Tailscale एंडपॉइंट](/configuration/endpoint/tailscale/#system_interface) देखें।

#### 1.12.15

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.36

* quic-go को v0.57.1 पर डाउनग्रेड किया गया
* सुधार और बग फ़िक्स

#### 1.13.0-alpha.35

* `auto_redirect` के लिए प्री-मैच समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

`auto_redirect` अब आपको रूटिंग नियमों के आधार पर कनेक्शन के लिए sing-box को बायपास करने की अनुमति देता है।

इस फ़ीचर का समर्थन करने के लिए एक नया नियम एक्शन `bypass` पेश किया गया है। प्री-मैच के दौरान मिलान होने पर,
कनेक्शन sing-box को बायपास कर देगा और सीधे कनेक्ट हो जाएगा।

इस फ़ीचर के लिए `auto_redirect` सक्षम होने के साथ Linux आवश्यक है।

[प्री-मैच](/configuration/shared/pre-match/) और [नियम एक्शन](/configuration/route/rule_action/#bypass) देखें।

#### 1.13.0-alpha.34

* Chrome Root Store सर्टिफ़िकेट विकल्प जोड़ा गया **1**
* ACME DNS-01 चैलेंज प्रदाताओं के लिए नए विकल्प जोड़े गए **2**
* Linux और Windows के लिए Wi-Fi स्थिति समर्थन जोड़ा गया **3**
* naiveproxy को 143.0.7499.109 पर अपडेट किया गया
* quic-go को v0.58.0 पर अपडेट किया गया
* tailscale को v1.92.4 पर अपडेट किया गया
* go1.23 के लिए समर्थन हटाया गया **4**
* Android 5.0 के लिए समर्थन हटाया गया **5**

**1**:

`mozilla` के साथ नए सर्टिफ़िकेट स्टोर विकल्प के रूप में `chrome` जोड़ा गया है।
दोनों स्टोर चीन-आधारित CA सर्टिफ़िकेट को फ़िल्टर करके बाहर कर देते हैं।

[सर्टिफ़िकेट](/configuration/certificate/#store) देखें।

**2**:

[DNS-01 चैलेंज](/configuration/shared/dns01_challenge/) देखें।

**3**:

`wifi_ssid` और `wifi_bssid` पर आधारित रूटिंग नियमों को सक्षम करने के लिए sing-box अब Linux और Windows पर
Wi-Fi स्थिति की निगरानी कर सकता है।

[Wi-Fi स्थिति](/configuration/shared/wifi-state/) देखें।

**4**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.13.0 को कंपाइल करने के लिए कम से कम Go 1.24 आवश्यक है।

**5**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.13.0 Android 5.0 का समर्थन करने वाला अंतिम वर्शन होगा,
और वह भी केवल एक अलग लेगेसी बिल्ड (`-legacy-android-5` प्रत्यय के साथ) के माध्यम से।

स्टैंडअलोन बाइनरी के लिए, न्यूनतम Android वर्शन को बढ़ाकर Android 6.0 कर दिया गया है,
क्योंकि Termux के लिए Android 7.0 या उसके बाद का वर्शन आवश्यक है।

#### 1.12.14

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.33

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.32

* NaiveProxy आउटबाउंड के लिए `certificate_public_key_sha256` विकल्प हटाया गया **1**
* सुधार और बग फ़िक्स

**1**:

स्व-हस्ताक्षरित सर्टिफ़िकेट ट्रैफ़िक व्यवहार को काफ़ी बदल देते हैं, जो ट्रैफ़िक विश्लेषण का प्रतिरोध करने के
NaiveProxy के डिज़ाइन के उद्देश्य को विफल कर देता है। इस कारण और रखरखाव लागत की वजह से,
`certificate_public_key_sha256` का समर्थन जारी रखने का कोई कारण नहीं है, जिसे स्व-हस्ताक्षरित सर्टिफ़िकेट के उपयोग को सरल बनाने के लिए डिज़ाइन किया गया था।

#### 1.13.0-alpha.31

* NaiveProxy आउटबाउंड के लिए QUIC समर्थन जोड़ा गया **1**
* NaiveProxy के लिए QUIC कंजेशन कंट्रोल विकल्प जोड़ा गया **2**
* सुधार और बग फ़िक्स

**1**:

NaiveProxy आउटबाउंड अब QUIC का समर्थन करता है।

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/#quic) देखें।

**2**:

NaiveProxy इनबाउंड और आउटबाउंड अब BBR और BBRv2 सहित कॉन्फ़िगर करने योग्य QUIC कंजेशन कंट्रोल एल्गोरिदम का समर्थन करते हैं।

[NaiveProxy इनबाउंड](/configuration/inbound/naive/#quic_congestion_control) और [NaiveProxy आउटबाउंड](/configuration/outbound/naive/#quic_congestion_control) देखें।

#### 1.13.0-alpha.30

* NaiveProxy आउटबाउंड के लिए ECH समर्थन जोड़ा गया **1**
* `tls.ech.query_server_name` विकल्प जोड़ा गया **2**
* Windows पर NaiveProxy आउटबाउंड ठीक किया गया **3**
* OpenAI Codex Multiplexer सेवा जोड़ी गई **4**
* सुधार और बग फ़िक्स

**1**:

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/#tls) देखें।

**2**:

[TLS](/configuration/shared/tls/#query_server_name) देखें।

**3**:

प्रत्येक Windows रिलीज़ में अब `libcronet.dll` शामिल है।
सुनिश्चित करें कि यह फ़ाइल `sing-box.exe` वाली ही डायरेक्टरी में या `PATH` में सूचीबद्ध किसी डायरेक्टरी में हो।

**4**:

[OCM](/configuration/service/ocm) देखें।

#### 1.13.0-alpha.29

* naiveproxy आउटबाउंड के लिए UDP over TCP समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/#udp_over_tcp) देखें।

#### 1.13.0-alpha.28

* naiveproxy आउटबाउंड जोड़ा गया **1**
* डायल फ़ील्ड के लिए `disable_tcp_keep_alive`, `tcp_keep_alive` और `tcp_keep_alive_interval` विकल्प जोड़े गए **2**
* डिफ़ॉल्ट TCP कीप-अलाइव प्रारंभिक अवधि को 10 मिनट से अपडेट करके 5 मिनट किया गया
* quic-go को v0.57.1 पर अपडेट किया गया
* सुधार और बग फ़िक्स

**1**:

केवल Apple प्लैटफ़ॉर्म, Android, Windows और कुछ Linux आर्किटेक्चर पर उपलब्ध।

[NaiveProxy आउटबाउंड](/configuration/outbound/naive/) देखें।

**2**:

[डायल फ़ील्ड](/configuration/shared/dial/#tcp_keep_alive) देखें।

* __दुर्भाग्यवश, गैर-तकनीकी कारणों से, हम वर्तमान में macOS क्लाइंट के स्टैंडअलोन वर्शन को नोटराइज़ करने में असमर्थ हैं:
चूँकि सिस्टम एक्सटेंशन को काम करने के लिए हस्ताक्षर की आवश्यकता होती है, इसलिए हमें इसकी रिलीज़ अस्थायी रूप से रोकनी पड़ी है।__

__हम App Store रिलीज़ समस्या को ठीक करने और एक नया स्टैंडअलोन डेस्कटॉप क्लाइंट लॉन्च करने की योजना बना रहे हैं, लेकिन तब तक,
केवल TestFlight पर मौजूद क्लाइंट ही उपलब्ध रहेंगे (जब तक आपके पास Apple Developer Program न हो और आप सोर्स कोड से कंपाइल न करें)।__


#### 1.12.13

* naive इनबाउंड ठीक किया गया
* सुधार और बग फ़िक्स

__दुर्भाग्यवश, गैर-तकनीकी कारणों से, हम वर्तमान में macOS क्लाइंट के स्टैंडअलोन वर्शन को नोटराइज़ करने में असमर्थ हैं:
चूँकि सिस्टम एक्सटेंशन को काम करने के लिए हस्ताक्षर की आवश्यकता होती है, इसलिए हमें इसकी रिलीज़ अस्थायी रूप से रोकनी पड़ी है।__

__हम App Store रिलीज़ समस्या को ठीक करने और एक नया स्टैंडअलोन डेस्कटॉप क्लाइंट लॉन्च करने की योजना बना रहे हैं, लेकिन तब तक,
केवल TestFlight पर मौजूद क्लाइंट ही उपलब्ध रहेंगे (जब तक आपके पास Apple Developer Program न हो और आप सोर्स कोड से कंपाइल न करें)।__

#### 1.12.12

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.26

* quic-go को v0.55.0 पर अपडेट किया गया
* hysteria2 में मेमोरी लीक ठीक किया गया
* सुधार और बग फ़िक्स

#### 1.12.11

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.24

* Claude Code Multiplexer सेवा जोड़ी गई **1**
* सुधार और बग फ़िक्स

**1**:

CCM (Claude Code Multiplexer) सेवा आपको कस्टम टोकन के माध्यम से अपनी स्थानीय Claude Code सदस्यता को रिमोट रूप से एक्सेस करने की अनुमति देती है, जिससे रिमोट क्लाइंट पर OAuth प्रमाणीकरण की आवश्यकता समाप्त हो जाती है।

[CCM](/configuration/service/ccm) देखें।

#### 1.13.0-alpha.23

* MPTCP के साथ संगतता ठीक की गई **1**
* सुधार और बग फ़िक्स

**1**:

संगतता समस्याओं को ठीक करने के लिए `auto_redirect` अब डिफ़ॉल्ट रूप से MPTCP कनेक्शन को अस्वीकार करता है,
लेकिन आप इसे नए `exclude_mptcp` विकल्प के माध्यम से sing-box को बायपास करने के लिए बदल सकते हैं।

[TUN](/configuration/inbound/tun/#exclude_mptcp) देखें।

#### 1.13.0-alpha.22

* uTLS को v1.8.1 पर अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**:

यह अपडेट एक गंभीर समस्या को ठीक करता है जिसके कारण सिम्युलेटेड Chrome फ़िंगरप्रिंट पहचाने जा सकते थे,
देखें <https://github.com/refraction-networking/utls/pull/375> ।

#### 1.12.10

* uTLS को v1.8.1 पर अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**:

यह अपडेट एक गंभीर समस्या को ठीक करता है जिसके कारण सिम्युलेटेड Chrome फ़िंगरप्रिंट पहचाने जा सकते थे,
देखें <https://github.com/refraction-networking/utls/pull/375> ।

#### 1.13.0-alpha.21

* क्लाइंट विकल्पों में गायब mTLS समर्थन ठीक किया गया **1**
* सुधार और बग फ़िक्स

[TLS](/configuration/shared/tls/) देखें।

#### 1.12.9

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.16

* TLS विकल्पों के लिए कर्व प्राथमिकताएँ, पिन्ड पब्लिक की SHA256 और mTLS जोड़े गए **1**
* सुधार और बग फ़िक्स

[TLS](/configuration/shared/tls/) देखें।

#### 1.13.0-alpha.15

* quic-go को v0.54.0 पर अपडेट किया गया
* gVisor को v20250811 पर अपडेट किया गया
* Tailscale को v1.86.5 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.12.8

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.11

* सुधार और बग फ़िक्स

#### 1.12.5

* सुधार और बग फ़िक्स

#### 1.13.0-alpha.10

* kTLS समर्थन में सुधार किया गया **1**
* सुधार और बग फ़िक्स

**1**:

kTLS अब uTLS के अलावा अन्य कस्टम TLS कार्यान्वयनों के साथ संगत है।

#### 1.12.4

* सुधार और बग फ़िक्स

#### 1.12.3

* सुधार और बग फ़िक्स

#### 1.12.2

* सुधार और बग फ़िक्स

#### 1.12.1

* सुधार और बग फ़िक्स

#### 1.12.0

* DNS सर्वरों को रीफ़ैक्टर किया गया **1**
* डोमेन रिज़ॉल्वर विकल्प जोड़े गए **2**
* रूट विकल्पों और आउटबाउंड TLS विकल्पों में TLS फ़्रैगमेंट/रिकॉर्ड फ़्रैगमेंट समर्थन जोड़ा गया **3**
* सर्टिफ़िकेट विकल्प जोड़े गए **4**
* Tailscale एंडपॉइंट और DNS सर्वर जोड़ा गया **5**
* go1.22 के लिए समर्थन हटाया गया **6**
* AnyTLS प्रोटोकॉल जोड़ा गया **7**
* stdlib ECH कार्यान्वयन पर माइग्रेट किया गया **8**
* NTP स्निफ़र जोड़ा गया **9**
* ShadowTLS इनबाउंड के लिए वाइल्डकार्ड SNI समर्थन जोड़ा गया **10**
* `auto_redirect` में सुधार किया गया **11**
* लिसनर के लिए नियंत्रण विकल्प जोड़े गए **12**
* DERP सेवा जोड़ी गई **13**
* Resolved सेवा और DNS सर्वर जोड़ा गया **14**
* SSM API सेवा जोड़ी गई **15**
* tun के लिए लूपबैक एड्रेस समर्थन जोड़ा गया **16**
* Apple प्लैटफ़ॉर्म पर tun प्रदर्शन में सुधार किया गया **17**
* quic-go को v0.52.0 पर अपडेट किया गया
* gVisor को 20250319.0 पर अपडेट किया गया
* स्टोर में ग्राफ़िकल क्लाइंट की स्थिति पर अपडेट **18**

**1**:

बेहतर प्रदर्शन और स्केलेबिलिटी के लिए DNS सर्वरों को रीफ़ैक्टर किया गया है।

[DNS सर्वर](/configuration/dns/server/) देखें।

माइग्रेशन के लिए, [नए DNS सर्वर फ़ॉर्मैट पर माइग्रेट करें](/migration/#नए-dns-सर्वर-फ़ॉर्मैट-में-माइग्रेट-करें-migrate-to-new-dns-server-formats) देखें।

पुराने फ़ॉर्मैट के लिए संगतता sing-box 1.14.0 में हटा दी जाएगी।

**2**:

लेगेसी `outbound` DNS नियम अप्रचलित हैं
और इन्हें नए `domain_resolver` विकल्प से बदला जा सकता है।

[डायल फ़ील्ड](/configuration/shared/dial/#domain_resolver) और
[रूट](/configuration/route/#default_domain_resolver) देखें।

माइग्रेशन के लिए,
[आउटबाउंड DNS नियम आइटम को डोमेन रिज़ॉल्वर पर माइग्रेट करें](/migration/#outbound-dns-नियम-आइटम-को-डोमेन-रिज़ॉल्वर-में-माइग्रेट-करें-migrate-outbound-dns-rule-items-to-domain-resolver) देखें।

**3**:

[रूट एक्शन](/configuration/route/rule_action/#tls_fragment) और [TLS](/configuration/shared/tls/) देखें।

**4**:

नए सर्टिफ़िकेट विकल्प आपको विश्वसनीय X509 CA सर्टिफ़िकेट की डिफ़ॉल्ट सूची प्रबंधित करने की अनुमति देते हैं।

सिस्टम सर्टिफ़िकेट सूची के लिए, Go द्वारा Android के विश्वसनीय सर्टिफ़िकेट सही ढंग से न पढ़ने की समस्या ठीक की गई।

आप इसके बजाय Mozilla Included List का भी उपयोग कर सकते हैं, या स्वयं विश्वसनीय सर्टिफ़िकेट जोड़ सकते हैं।

[सर्टिफ़िकेट](/configuration/certificate/) देखें।

**5**:

[Tailscale](/configuration/endpoint/tailscale/) देखें।

**6**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.12.0 को कंपाइल करने के लिए कम से कम Go 1.23 आवश्यक है।

Windows 7 उपयोगकर्ताओं के लिए, लेगेसी बाइनरी अब Go 1.23 और [MetaCubeX/go](https://github.com/MetaCubeX/go) के
पैच के साथ कंपाइल होती रहेंगी।

**7**:

नया AnyTLS प्रोटोकॉल TLS प्रॉक्सी ट्रैफ़िक विशेषताओं को कम करने का दावा करता है और एक नई मल्टीप्लेक्सिंग योजना के साथ आता है।

[AnyTLS इनबाउंड](/configuration/inbound/anytls/) और [AnyTLS आउटबाउंड](/configuration/outbound/anytls/) देखें।

**8**:

[TLS](/configuration/shared/tls) देखें।

बिल्ड टैग `with_ech` अब आवश्यक नहीं है और हटा दिया गया है।

**9**:

[प्रोटोकॉल स्निफ़](/configuration/route/sniff/) देखें।

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) देखें।

**11**:

अब `auto_redirect` tun और Docker ब्रिज नेटवर्क के बीच संगतता समस्याओं को ठीक करता है,
[Tun](/configuration/inbound/tun/#auto_redirect) देखें।

**12**:

अब आप लिसन फ़ील्ड में `bind_interface`, `routing_mark` और `reuse_addr` सेट कर सकते हैं।

[लिसन फ़ील्ड](/configuration/shared/listen/) देखें।

**13**:

DERP सेवा एक Tailscale DERP सर्वर है, जो [derper](https://pkg.go.dev/tailscale.com/cmd/derper) के समान है।

[DERP सेवा](/configuration/service/derp/) देखें।

**14**:

Resolved सेवा अन्य प्रोग्रामों (जैसे NetworkManager) से DNS सेटिंग्स प्राप्त करने और
DNS रिज़ॉल्यूशन प्रदान करने के लिए एक नकली systemd-resolved DBUS सेवा है।

[Resolved सेवा](/configuration/service/resolved/) और [Resolved DNS सर्वर](/configuration/dns/server/resolved/) देखें।

**15**:

SSM API सेवा Shadowsocks सर्वरों के प्रबंधन के लिए एक RESTful API सर्वर है।

[SSM API सेवा](/configuration/service/ssm-api/) देखें।

**16**:

TUN अब SideStore का StosVPN कार्यान्वित करता है।

[Tun](/configuration/inbound/tun/#loopback_address) देखें।

**17**:

हमने Apple प्लैटफ़ॉर्म पर tun इनबाउंड के प्रदर्शन में काफ़ी सुधार किया है, विशेष रूप से gVisor स्टैक में।

निम्नलिखित डेटा M4 MacBook pro पर [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) का
उपयोग करके परीक्षण किया गया था।

| वर्शन        | स्टैक   | MTU   | अपलोड  | डाउनलोड  |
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

हमें App Store और Play Store पर अपने sing-box ऐप अपडेट करने में समस्याएँ आ रही हैं।
जब तक हम ऐप को फिर से लिखकर दोबारा सबमिट नहीं करते, उन्हें अपूरणीय माना जाएगा।
इसलिए, इस रिलीज़ के बाद, जब तक कोई नई जानकारी न हो, हम इस सूचना को नहीं दोहराएँगे।

### 1.11.15

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.32

* Apple प्लैटफ़ॉर्म पर tun प्रदर्शन में सुधार किया गया **1**
* सुधार और बग फ़िक्स

**1**:

हमने Apple प्लैटफ़ॉर्म पर tun इनबाउंड के प्रदर्शन में काफ़ी सुधार किया है, विशेष रूप से gVisor स्टैक में।

### 1.11.14

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.24

* `tls_fragment` और `tls_record_fragment` को एक साथ सक्षम करने की अनुमति दी गई **1**
* TLS क्लाइंट कॉन्फ़िगरेशन के लिए भी फ़्रैगमेंट विकल्प जोड़े गए **2**
* सुधार और बग फ़िक्स

**1**:

केवल डीबगिंग के लिए; यदि रिकॉर्ड फ़्रैगमेंटेशन काम करता है तो इसे अक्षम करने की अनुशंसा की जाती है।

[रूट एक्शन](/configuration/route/rule_action/#tls_fragment) देखें।

**2**:

[TLS](/configuration/shared/tls/) देखें।

#### 1.12.0-beta.23

* tun के लिए लूपबैक एड्रेस समर्थन जोड़ा गया **1**
* ssm-api के लिए कैश समर्थन जोड़ा गया **2**
* सुधार और बग फ़िक्स

**1**:

TUN अब SideStore का StosVPN कार्यान्वित करता है।

[Tun](/configuration/inbound/tun/#loopback_address) देखें।

**2**:

[SSM API सेवा](/configuration/service/ssm-api/#cache_path) देखें।

#### 1.12.0-beta.21

* DERP सेवा के लिए गायब `home` विकल्प ठीक किया गया **1**
* सुधार और बग फ़िक्स

**1**:

अब आप ठीक derper के `-home` फ़्लैग की तरह चुन सकते हैं कि DERP होम पेज क्या दिखाता है।

[DERP](/configuration/service/derp/#home) देखें।

### 1.11.13

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.17

* quic-go को v0.52.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.12.0-beta.15

* DERP सेवा जोड़ी गई **1**
* Resolved सेवा और DNS सर्वर जोड़ा गया **2**
* SSM API सेवा जोड़ी गई **3**
* सुधार और बग फ़िक्स

**1**:

DERP सेवा एक Tailscale DERP सर्वर है, जो [derper](https://pkg.go.dev/tailscale.com/cmd/derper) के समान है।

[DERP सेवा](/configuration/service/derp/) देखें।

**2**:

Resolved सेवा अन्य प्रोग्रामों (जैसे NetworkManager) से DNS सेटिंग्स प्राप्त करने और
DNS रिज़ॉल्यूशन प्रदान करने के लिए एक नकली systemd-resolved DBUS सेवा है।

[Resolved सेवा](/configuration/service/resolved/) और [Resolved DNS सर्वर](/configuration/dns/server/resolved/) देखें।

**3**:

SSM API सेवा Shadowsocks सर्वरों के प्रबंधन के लिए एक RESTful API सर्वर है।

[SSM API सेवा](/configuration/service/ssm-api/) देखें।

### 1.11.11

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.13

* TLS रिकॉर्ड फ़्रैगमेंट रूट विकल्प जोड़े गए **1**
* Tailscale के लिए गायब `accept_routes` विकल्प जोड़ा गया **2**
* सुधार और बग फ़िक्स

**1**:

[रूट एक्शन](/configuration/route/rule_action/#tls_record_fragment) देखें।

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) देखें।

#### 1.12.0-beta.10

* लिसनर के लिए नियंत्रण विकल्प जोड़े गए **1**
* सुधार और बग फ़िक्स

**1**:

अब आप लिसन फ़ील्ड में `bind_interface`, `routing_mark` और `reuse_addr` सेट कर सकते हैं।

[लिसन फ़ील्ड](/configuration/shared/listen/) देखें।

### 1.11.10

* `block` आउटबाउंड का अप्रचलन वापस लिया गया **1**
* सुधार और बग फ़िक्स

**1**:

चूँकि हमारे पास अभी तक सेलेक्टर में `block` आउटबाउंड के उपयोग के लिए कोई विकल्प नहीं है,
इसलिए हमने भविष्य में विकल्प उपलब्ध होने तक अस्थायी रूप से `block` आउटबाउंड का अप्रचलन वापस लेने का निर्णय लिया है।

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.9

* quic-go को v0.51.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

### 1.11.9

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.5

* सुधार और बग फ़िक्स

### 1.11.8

* `auto_redirect` में सुधार किया गया **1**
* सुधार और बग फ़िक्स

**1**:

अब `auto_redirect` TUN और Docker ब्रिज नेटवर्क के बीच संगतता समस्याओं को ठीक करता है,
[Tun](/configuration/inbound/tun/#auto_redirect) देखें।

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.3

* सुधार और बग फ़िक्स

### 1.11.7

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-beta.1

* सुधार और बग फ़िक्स

**1**:

अब `auto_redirect` tun और Docker ब्रिज नेटवर्क के बीच संगतता समस्याओं को ठीक करता है,
[Tun](/configuration/inbound/tun/#auto_redirect) देखें।

### 1.11.6

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-alpha.19

* gVisor को 20250319.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.12.0-alpha.18

* ShadowTLS इनबाउंड के लिए वाइल्डकार्ड SNI समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) देखें।

#### 1.12.0-alpha.17

* NTP स्निफ़र जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[प्रोटोकॉल स्निफ़](/configuration/route/sniff/) देखें।

#### 1.12.0-alpha.16

* `domain_resolver` व्यवहार अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**:

जब केवल एक DNS सर्वर कॉन्फ़िगर किया गया हो, तो `route.default_domain_resolver` या `outbound.domain_resolver` अब वैकल्पिक है।

[डायल फ़ील्ड](/configuration/shared/dial/#domain_resolver) देखें।

### 1.11.5

* सुधार और बग फ़िक्स

_हम अस्थायी रूप से App Store पर sing-box ऐप अपडेट करने में असमर्थ हैं क्योंकि समीक्षक ने गलती से यह पाया कि हमने
नियमों का उल्लंघन किया है (TestFlight उपयोगकर्ता प्रभावित नहीं हैं)।_

#### 1.12.0-alpha.13

* `predefined` DNS सर्वर को DNS नियम एक्शन में ले जाया गया **1**
* सुधार और बग फ़िक्स

**1**:

[DNS नियम एक्शन](/configuration/dns/rule_action/#predefined) देखें।

### 1.11.4

* सुधार और बग फ़िक्स

#### 1.12.0-alpha.11

* सुधार और बग फ़िक्स

#### 1.12.0-alpha.10

* AnyTLS प्रोटोकॉल जोड़ा गया **1**
* `resolve` रूट एक्शन में सुधार किया गया **2**
* stdlib ECH कार्यान्वयन पर माइग्रेट किया गया **3**
* सुधार और बग फ़िक्स

**1**:

नया AnyTLS प्रोटोकॉल TLS प्रॉक्सी ट्रैफ़िक विशेषताओं को कम करने का दावा करता है और एक नई मल्टीप्लेक्सिंग योजना के साथ आता है।

[AnyTLS इनबाउंड](/configuration/inbound/anytls/) और [AnyTLS आउटबाउंड](/configuration/outbound/anytls/) देखें।

**2**:

`resolve` रूट एक्शन अब DNS रूट एक्शन की तरह `disable_cache` और अन्य विकल्प स्वीकार करता है,
[रूट एक्शन](/configuration/route/rule_action) देखें।

**3**:

[TLS](/configuration/shared/tls) देखें।

बिल्ड टैग `with_ech` अब आवश्यक नहीं है और हटा दिया गया है।

#### 1.12.0-alpha.7

* Tailscale DNS सर्वर जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[Tailscale](/configuration/dns/server/tailscale/) देखें।

#### 1.12.0-alpha.6

* Tailscale एंडपॉइंट जोड़ा गया **1**
* go1.22 के लिए समर्थन हटाया गया **2**
* सुधार और बग फ़िक्स

**1**:

[Tailscale](/configuration/endpoint/tailscale/) देखें।

**2**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.12.0 को कंपाइल करने के लिए कम से कम Go 1.23 आवश्यक है।

Windows 7 उपयोगकर्ताओं के लिए, लेगेसी बाइनरी अब Go 1.23 और [MetaCubeX/go](https://github.com/MetaCubeX/go) के
पैच के साथ कंपाइल होती रहेंगी।

### 1.11.3

* सुधार और बग फ़िक्स

_यह वर्शन 1.11.2 को ओवरराइट करता है, क्योंकि कंटीन्यूअस इंटीग्रेशन प्रक्रिया में एक बग के कारण गलत बाइनरी रिलीज़ हो गई थीं।_

#### 1.12.0-alpha.5

* सुधार और बग फ़िक्स

### 1.11.1

* सुधार और बग फ़िक्स

#### 1.12.0-alpha.2

* quic-go को v0.49.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.12.0-alpha.1

* DNS सर्वरों को रीफ़ैक्टर किया गया **1**
* डोमेन रिज़ॉल्वर विकल्प जोड़े गए **2**
* TLS फ़्रैगमेंट रूट विकल्प जोड़े गए **3**
* सर्टिफ़िकेट विकल्प जोड़े गए **4**

**1**:

बेहतर प्रदर्शन और स्केलेबिलिटी के लिए DNS सर्वरों को रीफ़ैक्टर किया गया है।

[DNS सर्वर](/configuration/dns/server/) देखें।

माइग्रेशन के लिए, [नए DNS सर्वर फ़ॉर्मैट पर माइग्रेट करें](/migration/#नए-dns-सर्वर-फ़ॉर्मैट-में-माइग्रेट-करें-migrate-to-new-dns-server-formats) देखें।

पुराने फ़ॉर्मैट के लिए संगतता sing-box 1.14.0 में हटा दी जाएगी।

**2**:

लेगेसी `outbound` DNS नियम अप्रचलित हैं
और इन्हें नए `domain_resolver` विकल्प से बदला जा सकता है।

[डायल फ़ील्ड](/configuration/shared/dial/#domain_resolver) और
[रूट](/configuration/route/#default_domain_resolver) देखें।

माइग्रेशन के लिए,
[आउटबाउंड DNS नियम आइटम को डोमेन रिज़ॉल्वर पर माइग्रेट करें](/migration/#outbound-dns-नियम-आइटम-को-डोमेन-रिज़ॉल्वर-में-माइग्रेट-करें-migrate-outbound-dns-rule-items-to-domain-resolver) देखें।

**3**:

नए TLS फ़्रैगमेंट रूट विकल्प आपको फ़ायरवॉल को बायपास करने के लिए TLS हैंडशेक को फ़्रैगमेंट करने की अनुमति देते हैं।

यह फ़ीचर **प्लेनटेक्स्ट पैकेट मिलान** पर आधारित सरल फ़ायरवॉल से बचने के लिए है, और इसका उपयोग
वास्तविक सेंसरशिप से बचने के लिए नहीं किया जाना चाहिए।

चूँकि यह प्रदर्शन के लिए डिज़ाइन नहीं किया गया है, इसलिए इसे सभी कनेक्शन पर लागू नहीं किया जाना चाहिए, बल्कि केवल उन
सर्वर नामों पर लागू किया जाना चाहिए जिन्हें ब्लॉक किया जाना ज्ञात है।

[रूट एक्शन](/configuration/route/rule_action/#tls_fragment) देखें।

**4**:

नए सर्टिफ़िकेट विकल्प आपको विश्वसनीय X509 CA सर्टिफ़िकेट की डिफ़ॉल्ट सूची प्रबंधित करने की अनुमति देते हैं।

सिस्टम सर्टिफ़िकेट सूची के लिए, Go द्वारा Android के विश्वसनीय सर्टिफ़िकेट सही ढंग से न पढ़ने की समस्या ठीक की गई।

आप इसके बजाय Mozilla Included List का भी उपयोग कर सकते हैं, या स्वयं विश्वसनीय सर्टिफ़िकेट जोड़ सकते हैं।

[सर्टिफ़िकेट](/configuration/certificate/) देखें।

### 1.11.0

1.10 के बाद से महत्वपूर्ण बदलाव:

* नियम एक्शन पेश किए गए **1**
* TUN की संगतता में सुधार किया गया **3**
* रूट विकल्पों को रूट एक्शन में मिला दिया गया **4**
* `network_type`, `network_is_expensive` और `network_is_constrainted` नियम आइटम जोड़े गए **5**
* एक से अधिक नेटवर्क पर डायल करने का समर्थन जोड़ा गया **6**
* `cache_capacity` DNS विकल्प जोड़ा गया **7**
* `override_address` और `override_port` रूट विकल्प जोड़े गए **8**
* WireGuard आउटबाउंड को एंडपॉइंट में अपग्रेड किया गया **9**
* WireGuard के लिए UDP GSO समर्थन जोड़ा गया
* GSO को अडैप्टिव बनाया गया **10**
* UDP टाइमआउट के लिए रूट विकल्प जोड़ा गया **11**
* Hysteria2 के लिए मास्करेड के और विकल्प जोड़े गए **12**
* `rule-set merge` कमांड जोड़ा गया
* Hysteria2 के लिए पोर्ट हॉपिंग समर्थन जोड़ा गया **13**
* Hysteria2 में `ignore_client_bandwidth` का व्यवहार बदला गया **14**

**1**:

नए नियम एक्शन लेगेसी इनबाउंड फ़ील्ड और विशेष आउटबाउंड फ़ील्ड की जगह लेते हैं। इनका इस्तेमाल प्री-मैच के लिए भी किया जा सकता है **2**।

[नियम](/configuration/route/rule/), [नियम एक्शन](/configuration/route/rule_action/), [DNS नियम](/configuration/dns/rule/) और [DNS नियम एक्शन](/configuration/dns/rule_action/) देखें।

माइग्रेशन के लिए [लेगेसी विशेष आउटबाउंड को नियम एक्शन पर माइग्रेट करें](/migration/#लेगेसी-विशेष-आउटबाउंड-को-नियम-एक्शन-में-माइग्रेट-करें-migrate-legacy-special-outbounds-to-rule-actions), [लेगेसी इनबाउंड फ़ील्ड को नियम एक्शन पर माइग्रेट करें](/migration/#लेगेसी-इनबाउंड-फ़ील्ड-को-नियम-एक्शन-में-माइग्रेट-करें-migrate-legacy-inbound-fields-to-rule-actions) और [लेगेसी DNS रूट विकल्पों को नियम एक्शन पर माइग्रेट करें](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) देखें।

**2**:

यह Surge की प्री-मैच सुविधा के समान है।

खास तौर पर, TUN की संगतता बेहतर बनाने के लिए नए नियम एक्शन से आप कनेक्शन स्थापित होने से पहले ही TCP RST (TCP कनेक्शन के लिए) या ICMP पोर्ट अनरीचेबल (UDP पैकेट के लिए) भेजकर कनेक्शन अस्वीकार कर सकते हैं।

[नियम एक्शन](/configuration/route/rule_action/) देखें।

**3**:

`gvisor` TUN स्टैक सक्षम होने पर, अगर रूटिंग नियम अनुरोध को अनुमति देते हैं लेकिन आउटबाउंड कनेक्शन स्थापित नहीं हो पाता, तो भी इनबाउंड कनेक्शन स्थापित करने की ज़रूरत नहीं पड़ती और जवाब में TCP RST भेजा जाता है।

**4**:

DNS रूट एक्शन में रूट विकल्प अब अप्रचलित नहीं माने जाएँगे। [DNS रूट एक्शन](/configuration/dns/rule_action/) देखें।

अब रूट एक्शन में `udp_disable_domain_unmapping` और `udp_connect` भी कॉन्फ़िगर किए जा सकते हैं। [रूट एक्शन](/configuration/route/rule_action/) देखें।

**5**:

ग्राफ़िकल क्लाइंट में नए रूटिंग नियम आइटम से आप नेटवर्क के प्रकार (वाई-फ़ाई, मोबाइल आदि), नेटवर्क के महँगे होने और लो डेटा मोड सक्षम होने के आधार पर मिलान कर सकते हैं।

[रूट नियम](/configuration/route/rule/), [DNS रूट नियम](/configuration/dns/rule/) और [हेडलेस नियम](/configuration/rule-set/headless-rule/) देखें।

**6**:

यह Surge की रणनीति जैसी है।

नए विकल्पों से आप कई नेटवर्क इंटरफ़ेस के ज़रिए कनेक्ट कर सकते हैं, किसी एक प्रकार के इंटरफ़ेस को प्राथमिकता दे सकते हैं या केवल उसी का इस्तेमाल कर सकते हैं और दूसरे इंटरफ़ेस पर फ़ॉलबैक के लिए टाइमआउट सेट कर सकते हैं।

[डायल फ़ील्ड](/configuration/shared/dial/#network_strategy), [नियम एक्शन](/configuration/route/rule_action/#network_strategy) और [रूट](/configuration/route/#default_network_strategy) देखें।

**7**:

[DNS](/configuration/dns/#cache_capacity) देखें।

**8**:

[नियम एक्शन](/configuration/route/rule_action/#override_address) और [डेस्टिनेशन ओवरराइड फ़ील्ड को रूट विकल्पों पर माइग्रेट करें](/migration/#गंतव्य-ओवरराइड-फ़ील्ड-को-रूट-विकल्पों-में-माइग्रेट-करें-migrate-destination-override-fields-to-route-options) देखें।

**9**:

नए WireGuard एंडपॉइंट में इनबाउंड और आउटबाउंड दोनों की क्षमताएँ हैं। पुराना आउटबाउंड sing-box 1.13.0 में हटा दिया जाएगा।

[एंडपॉइंट](/configuration/endpoint/), [WireGuard एंडपॉइंट](/configuration/endpoint/wireguard/) और [WireGuard आउटबाउंड फ़ील्ड को रूट विकल्पों पर माइग्रेट करें](/migration/#wireguard-आउटबाउंड-को-एंडपॉइंट-में-माइग्रेट-करें-migrate-wireguard-outbound-to-endpoint) देखें।

**10**:

WireGuard आउटबाउंड और एंडपॉइंट के लिए GSO उपलब्ध होने पर अपने आप सक्षम हो जाएगा। [WireGuard आउटबाउंड](/configuration/outbound/wireguard/#gso) देखें।

TUN से GSO हटा दिया गया है। [अप्रचलित फ़ीचर](/deprecated/#tun-में-gso-विकल्प-gso-option-in-tun) देखें।

**11**:

[नियम एक्शन](/configuration/route/rule_action/#udp_timeout) देखें।

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) देखें।

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) देखें।

**14**:

`up_mbps` और `down_mbps` सेट होने पर अब `ignore_client_bandwidth` क्लाइंट को BBR CC का इस्तेमाल करने से रोकता है।

### 1.10.7

* सुधार और बग फ़िक्स

#### 1.11.0-beta.20

* Hysteria2 में `ignore_client_bandwidth` का व्यवहार बदला गया **1**
* सुधार और बग फ़िक्स

**1**:

`up_mbps` और `down_mbps` सेट होने पर अब `ignore_client_bandwidth` क्लाइंट को BBR CC का इस्तेमाल करने से रोकता है।

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) देखें।

#### 1.11.0-beta.17

* Hysteria2 के लिए पोर्ट हॉपिंग समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) देखें।

#### 1.11.0-beta.14

* रूट में शामिल करने या बाहर रखने के लिए एड्रेस सेट जोड़ने की सुविधा दी गई **1**
* सुधार और बग फ़िक्स

**1**:

`auto_redirect` सक्षम न होने पर अब `route[_exclude]_address_set` सीधे TUN रूट में जोड़ा जाता है (यह `route[_exclude]_address` के बराबर है)।

ध्यान दें कि यह सुविधा **Android के ग्राफ़िकल क्लाइंट पर काम नहीं करती**, क्योंकि Android की VpnService बड़ी संख्या में रूट नहीं सँभाल सकती (DeadSystemException)। हालाँकि, यह सभी कमांड लाइन क्लाइंट और Apple प्लैटफ़ॉर्म पर ठीक से काम करती है।

[route_address_set](/configuration/inbound/tun/#route_address_set) और [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) देखें।

#### 1.11.0-beta.12

* `rule-set merge` कमांड जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.11.0-beta.3

* Hysteria2 के लिए मास्करेड के और विकल्प जोड़े गए **1**
* सुधार और बग फ़िक्स

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) देखें।

#### 1.11.0-alpha.25

* quic-go को v0.48.2 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.11.0-alpha.22

* UDP टाइमआउट के लिए रूट विकल्प जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[नियम एक्शन](/configuration/route/rule_action/#udp_timeout) देखें।

#### 1.11.0-alpha.20

* WireGuard के लिए UDP GSO समर्थन जोड़ा गया
* GSO को अडैप्टिव बनाया गया **1**

**1**:

WireGuard आउटबाउंड और एंडपॉइंट के लिए GSO उपलब्ध होने पर अपने आप सक्षम हो जाएगा। [WireGuard आउटबाउंड](/configuration/outbound/wireguard/#gso) देखें।

TUN से GSO हटा दिया गया है। [अप्रचलित फ़ीचर](/deprecated/#tun-में-gso-विकल्प-gso-option-in-tun) देखें।

#### 1.11.0-alpha.19

* WireGuard आउटबाउंड को एंडपॉइंट में अपग्रेड किया गया **1**
* सुधार और बग फ़िक्स

**1**:

नए WireGuard एंडपॉइंट में इनबाउंड और आउटबाउंड दोनों की क्षमताएँ हैं। पुराना आउटबाउंड sing-box 1.13.0 में हटा दिया जाएगा।

[एंडपॉइंट](/configuration/endpoint/), [WireGuard एंडपॉइंट](/configuration/endpoint/wireguard/) और [WireGuard आउटबाउंड फ़ील्ड को रूट विकल्पों पर माइग्रेट करें](/migration/#wireguard-आउटबाउंड-को-एंडपॉइंट-में-माइग्रेट-करें-migrate-wireguard-outbound-to-endpoint) देखें।

### 1.10.2

* अप्रचलित फ़ीचर के लिए चेतावनियाँ जोड़ी गईं
* HTTP/mixed इनबाउंड में WebSocket कनेक्शन को प्रॉक्सी करने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.11.0-alpha.18

* सुधार और बग फ़िक्स

#### 1.11.0-alpha.16

* `cache_capacity` DNS विकल्प जोड़ा गया **1**
* `override_address` और `override_port` रूट विकल्प जोड़े गए **2**
* सुधार और बग फ़िक्स

**1**:

[DNS](/configuration/dns/#cache_capacity) देखें।

**2**:

[नियम एक्शन](/configuration/route/rule_action/#override_address) और [डेस्टिनेशन ओवरराइड फ़ील्ड को रूट विकल्पों पर माइग्रेट करें](/migration/#गंतव्य-ओवरराइड-फ़ील्ड-को-रूट-विकल्पों-में-माइग्रेट-करें-migrate-destination-override-fields-to-route-options) देखें।

#### 1.11.0-alpha.15

* एक से अधिक नेटवर्क पर डायल करने की सुविधा में सुधार किया गया **1**
* सुधार और बग फ़िक्स

**1**:

नए विकल्पों से आप अपनी ज़रूरत के हिसाब से नेटवर्क रणनीति कॉन्फ़िगर कर सकते हैं।

[डायल फ़ील्ड](/configuration/shared/dial/#network_strategy), [नियम एक्शन](/configuration/route/rule_action/#network_strategy) और [रूट](/configuration/route/#default_network_strategy) देखें।

#### 1.11.0-alpha.14

* एक से अधिक नेटवर्क पर डायल करने का समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

यह Surge की रणनीति जैसी है।

नए विकल्पों से आप कई नेटवर्क इंटरफ़ेस के ज़रिए कनेक्ट कर सकते हैं, किसी एक प्रकार के इंटरफ़ेस को प्राथमिकता दे सकते हैं या केवल उसी का इस्तेमाल कर सकते हैं और दूसरे इंटरफ़ेस पर फ़ॉलबैक के लिए टाइमआउट सेट कर सकते हैं।

[डायल फ़ील्ड](/configuration/shared/dial/#network_strategy), [नियम एक्शन](/configuration/route/rule_action/#network_strategy) और [रूट](/configuration/route/#default_network_strategy) देखें।

#### 1.11.0-alpha.13

* सुधार और बग फ़िक्स

#### 1.11.0-alpha.12

* रूट विकल्पों को रूट एक्शन में मिला दिया गया **1**
* `network_type`, `network_is_expensive` और `network_is_constrainted` नियम आइटम जोड़े गए **2**
* सुधार और बग फ़िक्स

**1**:

DNS रूट एक्शन में रूट विकल्प अब अप्रचलित नहीं माने जाएँगे। [DNS रूट एक्शन](/configuration/dns/rule_action/) देखें।

अब रूट एक्शन में `udp_disable_domain_unmapping` और `udp_connect` भी कॉन्फ़िगर किए जा सकते हैं। [रूट एक्शन](/configuration/route/rule_action/) देखें।

**2**:

ग्राफ़िकल क्लाइंट में नए रूटिंग नियम आइटम से आप नेटवर्क के प्रकार (वाई-फ़ाई, मोबाइल आदि), नेटवर्क के महँगे होने और लो डेटा मोड सक्षम होने के आधार पर मिलान कर सकते हैं।

[रूट नियम](/configuration/route/rule/), [DNS रूट नियम](/configuration/dns/rule/) और [हेडलेस नियम](/configuration/rule-set/headless-rule/) देखें।

#### 1.11.0-alpha.9

* TUN की संगतता में सुधार किया गया **1**
* सुधार और बग फ़िक्स

**1**:

`gvisor` TUN स्टैक सक्षम होने पर, अगर रूटिंग नियम अनुरोध को अनुमति देते हैं लेकिन आउटबाउंड कनेक्शन स्थापित नहीं हो पाता, तो भी इनबाउंड कनेक्शन स्थापित करने की ज़रूरत नहीं पड़ती और जवाब में TCP RST भेजा जाता है।

#### 1.11.0-alpha.7

* नियम एक्शन पेश किए गए **1**

**1**:

नए नियम एक्शन लेगेसी इनबाउंड फ़ील्ड और विशेष आउटबाउंड फ़ील्ड की जगह लेते हैं। इनका इस्तेमाल प्री-मैच के लिए भी किया जा सकता है **2**।

[नियम](/configuration/route/rule/), [नियम एक्शन](/configuration/route/rule_action/), [DNS नियम](/configuration/dns/rule/) और [DNS नियम एक्शन](/configuration/dns/rule_action/) देखें।

माइग्रेशन के लिए [लेगेसी विशेष आउटबाउंड को नियम एक्शन पर माइग्रेट करें](/migration/#लेगेसी-विशेष-आउटबाउंड-को-नियम-एक्शन-में-माइग्रेट-करें-migrate-legacy-special-outbounds-to-rule-actions), [लेगेसी इनबाउंड फ़ील्ड को नियम एक्शन पर माइग्रेट करें](/migration/#लेगेसी-इनबाउंड-फ़ील्ड-को-नियम-एक्शन-में-माइग्रेट-करें-migrate-legacy-inbound-fields-to-rule-actions) और [लेगेसी DNS रूट विकल्पों को नियम एक्शन पर माइग्रेट करें](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) देखें।

**2**:

यह Surge की प्री-मैच सुविधा के समान है।

खास तौर पर, TUN की संगतता बेहतर बनाने के लिए नए नियम एक्शन से आप कनेक्शन स्थापित होने से पहले ही TCP RST (TCP कनेक्शन के लिए) या ICMP पोर्ट अनरीचेबल (UDP पैकेट के लिए) भेजकर कनेक्शन अस्वीकार कर सकते हैं।

[नियम एक्शन](/configuration/route/rule_action/) देखें।

#### 1.11.0-alpha.6

* quic-go को v0.48.1 पर अपडेट किया गया
* TUN के लिए गेटवे गलत सेट होने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.11.0-alpha.2

* अप्रचलित फ़ीचर के इस्तेमाल पर चेतावनियाँ जोड़ी गईं
* सुधार और बग फ़िक्स

#### 1.11.0-alpha.1

* quic-go को v0.48.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

### 1.10.1

* सुधार और बग फ़िक्स

### 1.10.0

1.9 के बाद से महत्वपूर्ण बदलाव:

* ऑटो-रीडायरेक्ट पेश किया गया **1**
* AdGuard DNS Filter का समर्थन जोड़ा गया **2**
* TUN एड्रेस फ़ील्ड को मिला दिया गया **3**
* `auto-route` और `auto-redirect` के लिए कस्टम विकल्प जोड़े गए **4**
* go1.18 और go1.19 के लिए समर्थन हटाया गया **5**
* JSON कॉन्फ़िगरेशन में आखिरी आइटम के बाद कॉमा लगाने का समर्थन जोड़ा गया
* स्निफ़र में सुधार किए गए **6**
* `inline` प्रकार का नया रूल-सेट जोड़ा गया **7**
* Clash API के लिए एक्सेस कंट्रोल विकल्प जोड़े गए **8**
* `rule_set_ip_cidr_accept_empty` DNS एड्रेस फ़िल्टर नियम आइटम जोड़ा गया **9**
* स्थानीय रूल-सेट को अपने आप रीलोड करने का समर्थन जोड़ा गया
* fsnotify के इस्तेमाल का तरीका अपडेट किया गया **10**
* `rule-set match` कमांड के लिए IP एड्रेस का समर्थन जोड़ा गया
* `rule-set decompile` कमांड जोड़ा गया
* `process_path_regex` नियम आइटम जोड़ा गया
* uTLS को v1.6.7 पर अपडेट किया गया **11**
* रूल-सेट की मेमोरी खपत कम की गई **12**

**1**:

ऑटो-रीडायरेक्ट की नई सुविधा से TUN प्रॉक्सी का प्रदर्शन बेहतर बनाने के लिए कनेक्शन रीडायरेक्शन अपने आप कॉन्फ़िगर कर सकता है।

ऑटो-रीडायरेक्ट सक्षम होने पर रूट एड्रेस सेट के नए विकल्पों से आप किसी तय रूल-सेट के डेस्टिनेशन IP CIDR नियमों को फ़ायरवॉल में अपने आप कॉन्फ़िगर कर सकते हैं।

बेहतर प्रदर्शन के लिए तय किए गए या सूची से बाहर के डेस्टिनेशन का ट्रैफ़िक sing-box के रूट को बायपास करेगा (उदाहरण के लिए, राउटर पर डायरेक्ट ट्रैफ़िक की हार्डवेयर ऑफ़लोडिंग चालू रखने के लिए)।

[TUN](/configuration/inbound/tun) देखें।

**2**:

नई सुविधा से आप AdGuard Home के बिना ही sing-box में AdGuard DNS Filter सूचियों का इस्तेमाल कर सकते हैं।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) देखें।

**3**:

[माइग्रेशन](/migration/#tun-एड्रेस-फ़ील्ड-मर्ज-किए-गए-tun-address-fields-are-merged) देखें।

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) और [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) देखें।

**5**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.10.0 को कंपाइल करने के लिए कम से कम Go 1.20 आवश्यक है।

**6**:

BitTorrent, DTLS, RDP और SSH के लिए स्निफ़र जोड़े गए हैं।

अब QUIC स्निफ़र Chromium अनुरोधों से सर्वर का नाम सही ढंग से निकाल सकता है और Chromium, Safari, Firefox और quic-go (जिसमें Chrome की नकल करने वाला uquic भी शामिल है) जैसे आम QUIC क्लाइंट की पहचान कर सकता है।

**7**:

[रूल-सेट](/configuration/rule-set/) का नया प्रकार inline अब डिफ़ॉल्ट भी है। इससे आप रूल-सेट फ़ाइल बनाए बिना सीधे हेडलेस नियम लिख सकते हैं।

**8**:

नए एक्सेस कंट्रोल विकल्पों से आप Clash डैशबोर्ड को अपने स्थानीय नेटवर्क पर Clash API का एक्सेस दे सकते हैं। सभी वेबसाइटों को अनुमति देने के बजाय आप खुद तय कर सकते हैं कि किन वेबसाइटों को API का एक्सेस मिले।

[Clash API](/configuration/experimental/clash-api/) देखें।

**9**:

[DNS नियम](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) देखें।

**10**:

sing-box अब fsnotify का सही ढंग से इस्तेमाल करता है। अगर टारगेट फ़ाइल हटा दी जाती है या नाम बदलकर (जैसे `mv` से) दोबारा बनाई जाती है, तो भी उसकी निगरानी जारी रहेगी।

इसका असर रीलोड का समर्थन करने वाले सभी पाथ विकल्पों पर पड़ता है, जिनमें `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` और `rule_set.path` शामिल हैं।

**11**:

Chrome के कुछ पुराने फ़िंगरप्रिंट हटा दिए गए हैं। उनके लिए अब chrome का इस्तेमाल होगा। [utls](/configuration/shared/tls#utls) देखें।

**12**:

[सोर्स फ़ॉर्मैट](/configuration/rule-set/source-format/#version) देखें।

### 1.9.7

* सुधार और बग फ़िक्स

#### 1.10.0-beta.11

* uTLS को v1.6.7 पर अपडेट किया गया **1**

**1**:

Chrome के कुछ पुराने फ़िंगरप्रिंट हटा दिए गए हैं। उनके लिए अब chrome का इस्तेमाल होगा। [utls](/configuration/shared/tls#utls) देखें।

#### 1.10.0-beta.10

* `process_path_regex` नियम आइटम जोड़ा गया
* सुधार और बग फ़िक्स

_macOS के लिए sing-box के स्टैंडअलोन वर्शन (>=1.9.5/<1.10.0-beta.11) अब बिना किसी त्रुटि संदेश के शुरू होने में विफल हो जाते हैं। इन्हें शुरू करने के लिए सिस्टम एक्सटेंशन को मैन्युअल रूप से **Full Disk Access** की अनुमति देनी होती है। इसकी वजह शायद Apple की सुरक्षा नीति में बदलाव है। आने वाले वर्शन में हम उपयोगकर्ताओं को इसकी सूचना देंगे।_

### 1.9.6

* सुधार और बग फ़िक्स

### 1.9.5

* quic-go को v0.47.0 पर अपडेट किया गया
* डायरेक्ट डायलर में डोमेन रिज़ॉल्व न होने की समस्या ठीक की गई
* खाली DNS कैश मिलने पर त्रुटि न लौटने की समस्या ठीक की गई
* go1.23 के साथ बिल्ड की समस्या ठीक की गई
* स्ट्रीम स्निफ़र ठीक किया गया
* clash-api में गलत रीडायरेक्ट ठीक किया गया
* WireGuard के इवेंट चैनल का लीक ठीक किया गया
* कैश किए गए कनेक्शन के कारण रीड डेडलाइन बेअसर होने की समस्या ठीक की गई
* Windows में डिस्कनेक्ट हुए इंटरफ़ेस को डिफ़ॉल्ट चुनने की समस्या ठीक की गई
* Apple प्लैटफ़ॉर्म के क्लाइंट के बंडल आइडेंटिफ़ायर अपडेट किए गए **1**

**1**:

[माइग्रेशन](/migration/#apple-प्लैटफ़ॉर्म-क्लाइंट-में-bundle-identifier-अपडेट-bundle-identifier-updates-in-apple-platform-clients) देखें।

हम अब भी सभी sing-box ऐप को App Store पर वापस लाने पर काम कर रहे हैं। यह काम एक हफ़्ते के अंदर पूरा हो जाना चाहिए (SFI पहले से App Store पर और बाकी ऐप TestFlight पर उपलब्ध हैं)।

#### 1.10.0-beta.8

* सुधार और बग फ़िक्स

_एक इंटरनेट उपयोगकर्ता की मदद से हम sing-box ऐप को App Store पर वापस ला रहे हैं। यह काम एक महीने के अंदर पूरा हो जाना चाहिए (TestFlight पर ऐप पहले से उपलब्ध हैं)।_

#### 1.10.0-beta.7

* quic-go को v0.47.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.10.0-beta.6

* RDP स्निफ़र जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) के लिए PNA समर्थन जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.10.0-beta.3

* SSH स्निफ़र जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.10.0-beta.2

* go1.23 के साथ बिल्ड किया गया
* सुधार और बग फ़िक्स

### 1.9.4

* quic-go को v0.46.0 पर अपडेट किया गया
* Hysteria2 का BBR कंजेशन कंट्रोल अपडेट किया गया
* डोमेन रणनीति के अनुसार HTTPS के ipv4hint/ipv6hint को फ़िल्टर किया गया
* Android पर प्रोसेस नियमों का इस्तेमाल करते समय क्रैश की समस्या ठीक की गई
* एड्रेस फ़िल्टर नियमों में IP के अलावा दूसरी क्वेरी स्वीकार होने की समस्या ठीक की गई
* Shadowsocks AEAD के मल्टी-यूज़र इनबाउंड का UDP सर्वर ठीक किया गया
* V2Ray QUIC ट्रांसपोर्ट के लिए डिफ़ॉल्ट NextProtos ठीक किए गए
* पोर्ट रेंज के कॉन्फ़िगरेशन विकल्पों में आखिरी पोर्ट का डिफ़ॉल्ट मान ठीक किया गया
* V2Ray ट्रांसपोर्ट को रीसेट करने की समस्या ठीक की गई
* रूल-सेट बनाते समय `domain_suffix` के लिए डुप्लिकेट कुंजियाँ बनने से होने वाला पैनिक ठीक किया गया
* स्निफ़िंग के दौरान UDP कनेक्शन लीक ठीक किया गया
* सुधार और बग फ़िक्स

_हमारे Apple डेवलपर खाते में समस्याओं के कारण Apple प्लैटफ़ॉर्म पर sing-box ऐप कुछ समय के लिए डाउनलोड या अपडेट नहीं किए जा सकते। अगर आपकी कंपनी या संस्था App Store पर लौटने में हमारी मदद करना चाहती है, तो कृपया [हमसे संपर्क करें](mailto:contact@sagernet.org)।_

#### 1.10.0-alpha.29

* quic-go को v0.46.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.10.0-alpha.25

* AdGuard DNS Filter का समर्थन जोड़ा गया **1**

**1**:

नई सुविधा से आप AdGuard Home के बिना ही sing-box में AdGuard DNS Filter सूचियों का इस्तेमाल कर सकते हैं।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) देखें।

#### 1.10.0-alpha.23

* QUIC स्निफ़र के लिए Chromium समर्थन जोड़ा गया
* QUIC स्निफ़र में क्लाइंट का प्रकार पहचानने का समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

अब QUIC स्निफ़र Chromium अनुरोधों से सर्वर का नाम सही ढंग से निकाल सकता है और Chromium, Safari, Firefox और quic-go (जिसमें Chrome की नकल करने वाला uquic भी शामिल है) जैसे आम QUIC क्लाइंट की पहचान कर सकता है।

[प्रोटोकॉल स्निफ़](/configuration/route/sniff/) और [रूट नियम](/configuration/route/rule/#client) देखें।

#### 1.10.0-alpha.22

* रूल-सेट की मेमोरी खपत कम की गई **1**
* सुधार और बग फ़िक्स

**1**:

[सोर्स फ़ॉर्मैट](/configuration/rule-set/source-format/#version) देखें।

#### 1.10.0-alpha.20

* DTLS स्निफ़र जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.10.0-alpha.19

* `rule-set decompile` कमांड जोड़ा गया
* `rule-set match` कमांड के लिए IP एड्रेस का समर्थन जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.10.0-alpha.18

* `inline` प्रकार का नया रूल-सेट जोड़ा गया **1**
* स्थानीय रूल-सेट को अपने आप रीलोड करने का समर्थन जोड़ा गया
* fsnotify के इस्तेमाल का तरीका अपडेट किया गया **2**
* सुधार और बग फ़िक्स

**1**:

[रूल-सेट](/configuration/rule-set/) का नया प्रकार inline अब डिफ़ॉल्ट भी है। इससे आप रूल-सेट फ़ाइल बनाए बिना सीधे हेडलेस नियम लिख सकते हैं।

**2**:

sing-box अब fsnotify का सही ढंग से इस्तेमाल करता है। अगर टारगेट फ़ाइल हटा दी जाती है या नाम बदलकर (जैसे `mv` से) दोबारा बनाई जाती है, तो भी उसकी निगरानी जारी रहेगी।

इसका असर रीलोड का समर्थन करने वाले सभी पाथ विकल्पों पर पड़ता है, जिनमें `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` और `rule_set.path` शामिल हैं।

#### 1.10.0-alpha.17

* कुछ बेतरतीब बदलाव **1**
* `rule_set_ipcidr_match_source` नियम आइटम का नाम बदला गया **2**
* `rule_set_ip_cidr_accept_empty` DNS एड्रेस फ़िल्टर नियम आइटम जोड़ा गया **3**
* quic-go को v0.45.1 पर अपडेट किया गया
* सुधार और बग फ़िक्स

**1**:

हो सकता है कि कुछ सुविधाएँ ठीक से काम न करें। कृपया इस वर्शन में आने वाली समस्याओं की रिपोर्ट ज़रूर करें।

**2**:

रूट और DNS नियमों के `rule_set_ipcidr_match_source` आइटम का नाम बदलकर `rule_set_ip_cidr_match_source` कर दिया गया है। पुराना नाम sing-box 1.11.0 में हटा दिया जाएगा।

**3**:

[DNS नियम](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) देखें।

#### 1.10.0-alpha.16

* `auto-route` और `auto-redirect` के लिए कस्टम विकल्प जोड़े गए **1**
* सुधार और बग फ़िक्स

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) और [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) देखें।

#### 1.10.0-alpha.13

* TUN एड्रेस फ़ील्ड को मिला दिया गया **1**
* ऑटो-रीडायरेक्ट के लिए रूट एड्रेस सेट का समर्थन जोड़ा गया **2**

**1**:

[माइग्रेशन](/migration/#tun-एड्रेस-फ़ील्ड-मर्ज-किए-गए-tun-address-fields-are-merged) देखें।

**2**:

नई सुविधा से आप तय रूल-सेट में मौजूद डेस्टिनेशन IP CIDR नियमों को फ़ायरवॉल में अपने आप कॉन्फ़िगर कर सकेंगे।

बेहतर प्रदर्शन के लिए तय किए गए या सूची से बाहर के डेस्टिनेशन का ट्रैफ़िक sing-box के रूट को बायपास करेगा (उदाहरण के लिए, राउटर पर डायरेक्ट ट्रैफ़िक की हार्डवेयर ऑफ़लोडिंग चालू रखने के लिए)।

[route_address_set](/configuration/inbound/tun/#route_address_set) और [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) देखें।

#### 1.10.0-alpha.12

* ऑटो-रीडायरेक्ट में nftables की फ़ॉरवर्ड चेन सही ढंग से कॉन्फ़िगर न होने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

### 1.9.3

* सुधार और बग फ़िक्स

#### 1.10.0-alpha.10

* सुधार और बग फ़िक्स

### 1.9.2

* सुधार और बग फ़िक्स

#### 1.10.0-alpha.8

* go1.18 और go1.19 के लिए समर्थन हटाया गया **1**
* quic-go को v0.45.0 पर अपडेट किया गया
* Hysteria2 का BBR कंजेशन कंट्रोल अपडेट किया गया
* सुधार और बग फ़िक्स

**1**:

रखरखाव की कठिनाइयों के कारण, sing-box 1.10.0 को कंपाइल करने के लिए कम से कम Go 1.20 आवश्यक है।

### 1.9.1

* सुधार और बग फ़िक्स

#### 1.10.0-alpha.7

* सुधार और बग फ़िक्स

#### 1.10.0-alpha.5

* ऑटो-रीडायरेक्ट में सुधार किया गया **1**

**1**:

nftables का समर्थन और DNS हाइजैकिंग की सुविधा जोड़ी गई है।

`auto_route` और `auto_redirect` वाले TUN इनबाउंड अब राउटर पर **बिना किसी दखल के** उम्मीद के मुताबिक काम करते हैं।

#### 1.10.0-alpha.4

* ऑटो-रीडायरेक्ट ठीक किया गया **1**
* Linux पर ऑटो-रूट में सुधार किया गया **2**

**1**:

`auto_route` और `auto_redirect` वाले TUN इनबाउंड अब राउटर पर उम्मीद के मुताबिक काम करते हैं।

**2**:

`auto_route` और `strict_route` वाले TUN इनबाउंड अब राउटर और सर्वर पर उम्मीद के मुताबिक काम करते हैं, लेकिन [exclude_interface](/configuration/inbound/tun/#exclude_interface) के इस्तेमाल का तरीका अपडेट करना होगा।

#### 1.10.0-alpha.2

* ऑटो-रीडायरेक्ट को TUN में ले जाया गया **1**
* सुधार और बग फ़िक्स

**1**:

Linux का समर्थन जोड़ा गया है।

[Tun](/configuration/inbound/tun/#auto_redirect) देखें।

#### 1.10.0-alpha.1

* JSON कॉन्फ़िगरेशन में आखिरी आइटम के बाद कॉमा लगाने का समर्थन जोड़ा गया
* Android के लिए बुनियादी ऑटो-रीडायरेक्ट सुविधा जोड़ी गई **1**
* BitTorrent स्निफ़र जोड़ा गया **2**

**1**:

इससे आप sing-box के Android क्लाइंट में रीडायरेक्ट इनबाउंड का इस्तेमाल कर सकते हैं। यह su के ज़रिए IPv4 TCP रीडायरेक्शन अपने आप कॉन्फ़िगर कर देता है।

इससे शायद OCD से जूझ रहे उन लोगों को कुछ राहत मिले, जिन्हें लगता है कि सिस्टम HTTP प्रॉक्सी के मुकाबले रीडायरेक्ट से बैटरी की अच्छी बचत हो सकती है।

[रीडायरेक्ट](/configuration/inbound/redirect/) देखें।

**2**:

[प्रोटोकॉल स्निफ़](/configuration/route/sniff/) देखें।

### 1.9.0

* सुधार और बग फ़िक्स

1.8 के बाद से महत्वपूर्ण बदलाव:

* `domain_suffix` का व्यवहार बदला गया **1**
* Windows पर `process_path` का फ़ॉर्मैट अपडेट किया गया **2**
* एड्रेस फ़िल्टर के लिए DNS नियम आइटम जोड़े गए **3**
* `client-subnet` DNS विकल्पों का समर्थन जोड़ा गया **4**
* अस्वीकार किए गए DNS रिस्पॉन्स को कैश करने का समर्थन जोड़ा गया **5**
* प्लैटफ़ॉर्म HTTP प्रॉक्सी के लिए `bypass_domain` और `search_domain` विकल्प जोड़े गए **6**
* DNS नियमों में छूटा हुआ `rule_set_ipcidr_match_source` आइटम जोड़ा गया **7**
* Windows के पावर इवेंट को सँभालने का समर्थन जोड़ा गया
* `dns.independent_cache` अक्षम होने पर fake-ip DNS ट्रांसपोर्ट के लिए कैश हमेशा अक्षम रखा गया
* DNS रिस्पॉन्स को छोटा करने के तरीके में सुधार किया गया
* Hysteria प्रोटोकॉल अपडेट किया गया
* quic-go को v0.43.1 पर अपडेट किया गया
* gVisor को 20240422.0 पर अपडेट किया गया
* TunnelVision हमलों का असर कम करने के उपाय किए गए **8**

**1**:

[माइग्रेशन](/migration/#domain_suffix-व्यवहार-अपडेट-domain_suffix-behavior-update) देखें।

**2**:

[माइग्रेशन](/migration/#windows-पर-process_path-फ़ॉर्मैट-अपडेट-process_path-format-update-on-windows) देखें।

**3**:

DNS की नई सुविधा से आप **DNS लीक** के ज़रिए चीन की वेबसाइटों के लिए प्रॉक्सी को ज़्यादा सटीक ढंग से बायपास कर सकते हैं। यह तरीका अपनाते समय बिना एन्क्रिप्शन वाले स्थानीय DNS का इस्तेमाल न करें।

[लेगेसी एड्रेस फ़िल्टर फ़ील्ड](/configuration/dns/rule#लेगेसी-एड्रेस-फ़िल्टर-फ़ील्ड-legacy-address-filter-fields) देखें।

[क्लाइंट का उदाहरण](/manual/proxy/client#चीनी-उपयोगकर्ताओं-के-लिए-ट्रैफ़िक-बायपास-उपयोग-traffic-bypass-usage-for-chinese-users) अपडेट किया गया है।

**4**:

[DNS](/configuration/dns), [DNS सर्वर](/configuration/dns/server) और [DNS नियम](/configuration/dns/rule) देखें।

इस सुविधा की वजह से अब `alpha.1` में बताई गई स्थिति में DNS अनुरोध लीक नहीं होते। इसलिए [क्लाइंट का उदाहरण](/manual/proxy/client#चीनी-उपयोगकर्ताओं-के-लिए-ट्रैफ़िक-बायपास-उपयोग-traffic-bypass-usage-for-chinese-users) अपडेट किया गया है।

**5**:

नई सुविधा से आप [लेगेसी एड्रेस फ़िल्टर फ़ील्ड](/configuration/dns/rule/#लेगेसी-एड्रेस-फ़िल्टर-फ़ील्ड-legacy-address-filter-fields) की जाँच के नतीजों को उनकी वैधता खत्म होने तक कैश कर सकते हैं।

**6**:

[TUN](/configuration/inbound/tun) इनबाउंड देखें।

**7**:

[DNS नियम](/configuration/dns/rule/) देखें।

**8**:

[TunnelVision](/manual/misc/tunnelvision) देखें।

#### 1.9.0-rc.22

* सुधार और बग फ़िक्स

#### 1.9.0-rc.20

* Linux के ऑटो-रूट में `*_route_address` को प्राथमिकता दी गई
* Darwin के ऑटो-रूट में `*_route_address` ठीक किया गया

#### 1.8.14

* Hysteria2 में पैनिक ठीक किया गया
* सुधार और बग फ़िक्स

#### 1.9.0-rc.18

* EDNS0 क्लाइंट सबनेट विकल्पों में कस्टम प्रीफ़िक्स का समर्थन जोड़ा गया
* Hysteria2 में क्रैश ठीक किया गया
* `store_rdrc` के दूषित होने की समस्या ठीक की गई
* quic-go को v0.43.1 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.9.0-rc.16

* TunnelVision हमलों का असर कम करने के उपाय किए गए **1**
* सुधार और बग फ़िक्स

**1**:

[TunnelVision](/manual/misc/tunnelvision) देखें।

#### 1.9.0-rc.15

* सुधार और बग फ़िक्स

#### 1.8.13

* fake-ip मैपिंग ठीक की गई
* सुधार और बग फ़िक्स

#### 1.9.0-rc.14

* सुधार और बग फ़िक्स

#### 1.9.0-rc.13

* Hysteria प्रोटोकॉल अपडेट किया गया
* quic-go को v0.43.0 पर अपडेट किया गया
* gVisor को 20240422.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.8.12

* अब हमारी आधिकारिक APT और DNF रिपॉज़िटरी उपलब्ध हैं **1**
* QUIC प्रोटोकॉल के लिए पैकेट MTU ठीक किया गया
* सुधार और बग फ़िक्स

**1**:

इनमें स्टेबल और बीटा वर्शन शामिल हैं। <https://sing-box.sagernet.org/installation/package-manager/> देखें

#### 1.9.0-rc.11

* सुधार और बग फ़िक्स

#### 1.8.11

* सुधार और बग फ़िक्स

#### 1.8.10

* सुधार और बग फ़िक्स

#### 1.9.0-beta.17

* `quic-go` को v0.42.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.9.0-beta.16

* सुधार और बग फ़िक्स

_Apple ने TestFlight के ज़रिए हमारे ऐप का वितरण कुछ समय के लिए रोक दिया है (शायद बीटा वर्शन बहुत ज़्यादा होने के कारण)। फ़िलहाल आप टेस्ट में शामिल नहीं हो सकते और न ही sing-box का बीटा ऐप इंस्टॉल या अपडेट कर सकते हैं। कृपया तब तक धैर्य रखें जब तक इस पर कार्रवाई पूरी नहीं हो जाती।_

#### 1.9.0-beta.14

* gVisor को 20240212.0-65-g71212d503 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.8.9

* सुधार और बग फ़िक्स

#### 1.8.8

* सुधार और बग फ़िक्स

#### 1.9.0-beta.7

* सुधार और बग फ़िक्स

#### 1.9.0-beta.6

* एड्रेस फ़िल्टर के DNS नियम आइटम ठीक किए गए **1**
* DNS आउटबाउंड से जवाब में गलत डेटा मिलने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

**1**:

कुछ स्थितियों में एड्रेस फ़िल्टर वाले DNS नियम को गलती से अस्वीकार कर दिया जाता था। यह समस्या ठीक कर दी गई है। अगर आपने नतीजे सहेजने के लिए `store_rdrc` सक्षम किया है, तो कैश फ़ाइल साफ़ करने पर विचार करें।

#### 1.8.7

* सुधार और बग फ़िक्स

#### 1.9.0-alpha.15

* सुधार और बग फ़िक्स

#### 1.9.0-alpha.14

* DNS रिस्पॉन्स को छोटा करने के तरीके में सुधार किया गया
* सुधार और बग फ़िक्स

#### 1.9.0-alpha.13

* सुधार और बग फ़िक्स

#### 1.8.6

* सुधार और बग फ़िक्स

#### 1.9.0-alpha.12

* Windows के पावर इवेंट को सँभालने का समर्थन जोड़ा गया
* `dns.independent_cache` अक्षम होने पर fake-ip DNS ट्रांसपोर्ट के लिए कैश हमेशा अक्षम रखा गया
* सुधार और बग फ़िक्स

#### 1.9.0-alpha.11

* DNS नियमों में छूटा हुआ `rule_set_ipcidr_match_source` आइटम जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[DNS नियम](/configuration/dns/rule/) देखें।

#### 1.9.0-alpha.10

* प्लैटफ़ॉर्म HTTP प्रॉक्सी के लिए `bypass_domain` और `search_domain` विकल्प जोड़े गए **1**
* सुधार और बग फ़िक्स

**1**:

[TUN](/configuration/inbound/tun) इनबाउंड देखें।

#### 1.9.0-alpha.8

* अस्वीकार किए गए DNS रिस्पॉन्स को कैश करने का समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

नई सुविधा से आप [लेगेसी एड्रेस फ़िल्टर फ़ील्ड](/configuration/dns/rule/#लेगेसी-एड्रेस-फ़िल्टर-फ़ील्ड-legacy-address-filter-fields) की जाँच के नतीजों को उनकी वैधता खत्म होने तक कैश कर सकते हैं।

#### 1.9.0-alpha.7

* gVisor को 20240206.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.9.0-alpha.6

* सुधार और बग फ़िक्स

#### 1.9.0-alpha.3

* `quic-go` को v0.41.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.9.0-alpha.2

* `client-subnet` DNS विकल्पों का समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[DNS](/configuration/dns), [DNS सर्वर](/configuration/dns/server) और [DNS नियम](/configuration/dns/rule) देखें।

इस सुविधा की वजह से अब `alpha.1` में बताई गई स्थिति में DNS अनुरोध लीक नहीं होते। इसलिए [क्लाइंट का उदाहरण](/manual/proxy/client#चीनी-उपयोगकर्ताओं-के-लिए-ट्रैफ़िक-बायपास-उपयोग-traffic-bypass-usage-for-chinese-users) अपडेट किया गया है।

#### 1.9.0-alpha.1

* `domain_suffix` का व्यवहार बदला गया **1**
* Windows पर `process_path` का फ़ॉर्मैट अपडेट किया गया **2**
* एड्रेस फ़िल्टर के लिए DNS नियम आइटम जोड़े गए **3**

**1**:

[माइग्रेशन](/migration/#domain_suffix-व्यवहार-अपडेट-domain_suffix-behavior-update) देखें।

**2**:

[माइग्रेशन](/migration/#windows-पर-process_path-फ़ॉर्मैट-अपडेट-process_path-format-update-on-windows) देखें।

**3**:

DNS की नई सुविधा से आप **DNS लीक** के ज़रिए चीन की वेबसाइटों के लिए प्रॉक्सी को ज़्यादा सटीक ढंग से बायपास कर सकते हैं। यह तरीका अपनाते समय बिना एन्क्रिप्शन वाले स्थानीय DNS का इस्तेमाल न करें।

[लेगेसी एड्रेस फ़िल्टर फ़ील्ड](/configuration/dns/rule#लेगेसी-एड्रेस-फ़िल्टर-फ़ील्ड-legacy-address-filter-fields) देखें।

[क्लाइंट का उदाहरण](/manual/proxy/client#चीनी-उपयोगकर्ताओं-के-लिए-ट्रैफ़िक-बायपास-उपयोग-traffic-bypass-usage-for-chinese-users) अपडेट किया गया है।

#### 1.8.5

* सुधार और बग फ़िक्स

#### 1.8.4

* सुधार और बग फ़िक्स

#### 1.8.2

* सुधार और बग फ़िक्स

#### 1.8.1

* सुधार और बग फ़िक्स

### 1.8.0

* सुधार और बग फ़िक्स

1.7 के बाद से महत्वपूर्ण बदलाव:

* कैश फ़ाइल को Clash API से अलग विकल्पों पर माइग्रेट किया गया **1**
* [रूल-सेट](/configuration/rule-set/) पेश किया गया **2**
* `sing-box geoip`, `sing-box geosite` और `sing-box rule-set` कमांड जोड़े गए **3**
* लॉजिकल नियमों के अंदर दूसरे लॉजिकल नियम रखने की अनुमति दी गई **4**
* `source_ip_is_private` और `ip_is_private` के लिए अलग-अलग नियम बनाए गए **5**
* JSON डिकोड करते समय आने वाले त्रुटि संदेश में संदर्भ जोड़ा गया **6**
* आंतरिक fake-ip क्वेरी अस्वीकार की गईं **7**
* TUN और WireGuard सिस्टम इंटरफ़ेस के लिए GSO समर्थन जोड़ा गया **8**
* URLTest आउटबाउंड के लिए `idle_timeout` जोड़ा गया **9**
* लूपबैक का पता लगाने की बुनियादी सुविधा जोड़ी गई
* निष्क्रिय कनेक्शन की मेमोरी खपत कम की गई
* uTLS को 1.5.4 पर अपडेट किया गया **10**
* डिपेंडेंसी अपडेट की गईं **11**

**1**:

[कैश फ़ाइल](/configuration/experimental/cache-file/) और [माइग्रेशन](/migration/#clash-api-से-स्वतंत्र-विकल्पों-में-कैश-फ़ाइल-माइग्रेट-करें-migrate-cache-file-from-clash-api-to-independent-options) देखें।

**2**:

रूल-सेट नियमों का स्वतंत्र संग्रह है जिसे बेहतर प्रदर्शन के लिए बाइनरी में कंपाइल किया जा सकता है। लेगेसी GeoIP और Geosite संसाधनों के मुकाबले इसमें ज़्यादा तरह के नियम शामिल किए जा सकते हैं। यह तेज़ी से लोड होता है, कम मेमोरी इस्तेमाल करता है और अपने आप अपडेट हो सकता है।

[रूट#rule_set](/configuration/route/#rule_set), [रूट नियम](/configuration/route/rule/), [DNS नियम](/configuration/dns/rule/), [रूल-सेट](/configuration/rule-set/), [सोर्स फ़ॉर्मैट](/configuration/rule-set/source-format/) और [हेडलेस नियम](/configuration/rule-set/headless-rule/) देखें।

GEO संसाधनों के माइग्रेशन के लिए [GeoIP को रूल-सेट पर माइग्रेट करें](/migration/#geoip-को-रूल-सेट-में-माइग्रेट-करें-migrate-geoip-to-rule-sets) और [Geosite को रूल-सेट पर माइग्रेट करें](/migration/#geosite-को-रूल-सेट-में-माइग्रेट-करें-migrate-geosite-to-rule-sets) देखें।

**3**:

नए कमांड GeoIP, Geosite और रूल-सेट संसाधनों को प्रबंधित करते हैं और GEO संसाधनों को रूल-सेट पर माइग्रेट करने में आपकी मदद करते हैं।

**4**:

अब रूट नियमों, DNS नियमों और नए हेडलेस नियम में किसी लॉजिकल नियम के अंदर दूसरे लॉजिकल नियम रखे जा सकते हैं।

**5**:

GeoIP में `private` नाम का कोई देश कभी था ही नहीं। इसे असल में V2Ray के अंदर लागू किया गया था। GeoIP को अप्रचलित घोषित करने के बाद हमने इस नियम को अलग कर दिया है। [माइग्रेशन](/migration/#geoip-को-रूल-सेट-में-माइग्रेट-करें-migrate-geoip-to-rule-sets) देखें।

**6**:

JSON पार्स करने पर आने वाली त्रुटियों में अब मौजूदा कुंजी का पाथ भी दिखेगा। यह सिर्फ़ Go 1.21 या इसके बाद के वर्शन से कंपाइल करने पर लागू होता है।

**7**:

सभी आंतरिक DNS क्वेरी अब उन DNS नियमों को छोड़ देती हैं जिनमें `server` का प्रकार `fakeip` है। अब डिफ़ॉल्ट DNS सर्वर भी `fakeip` नहीं हो सकता।

इस बदलाव का मकसद गलत इस्तेमाल को रोकना है। आम तौर पर आपको कुछ भी करने की ज़रूरत नहीं है।

**8**:

[TUN](/configuration/inbound/tun/) इनबाउंड और [WireGuard](/configuration/outbound/wireguard/) आउटबाउंड देखें।

**9**:

URLTest के कुछ समय तक निष्क्रिय रहने पर तय समय पर होने वाली लेटेंसी जाँच रोक दी जाएगी।

**10**:

कुछ नए [फ़िंगरप्रिंट](/configuration/shared/tls#utls) जोड़े गए हैं। साथ ही, इस रिलीज़ से uTLS के लिए कम से कम Go 1.20 ज़रूरी है।

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` और `wireguard-go` को नवीनतम वर्शन पर, `quic-go` को `0.40.1` पर और `gvisor` को `20231204.0` पर अपडेट किया गया

#### 1.8.0-rc.11

* सुधार और बग फ़िक्स

#### 1.7.8

* सुधार और बग फ़िक्स

#### 1.8.0-rc.10

* सुधार और बग फ़िक्स

#### 1.7.7

* V2Ray ट्रांसपोर्ट में `path` की जाँच का तरीका ठीक किया गया **1**
* सुधार और बग फ़िक्स

**1**:

[V2Ray ट्रांसपोर्ट](/configuration/shared/v2ray-transport/) देखें।

#### 1.8.0-rc.7

* सुधार और बग फ़िक्स

#### 1.8.0-rc.3

* V2Ray ट्रांसपोर्ट में `path` की जाँच का तरीका ठीक किया गया **1**
* सुधार और बग फ़िक्स

**1**:

[V2Ray ट्रांसपोर्ट](/configuration/shared/v2ray-transport/) देखें।

#### 1.7.6

* सुधार और बग फ़िक्स

#### 1.8.0-rc.1

* सुधार और बग फ़िक्स

#### 1.8.0-beta.9

* लूपबैक का पता लगाने की बुनियादी सुविधा जोड़ी गई
* सुधार और बग फ़िक्स

#### 1.7.5

* सुधार और बग फ़िक्स

#### 1.8.0-alpha.17

* TUN और WireGuard सिस्टम इंटरफ़ेस के लिए GSO समर्थन जोड़ा गया **1**
* uTLS को 1.5.4 पर अपडेट किया गया **2**
* डिपेंडेंसी अपडेट की गईं **3**
* सुधार और बग फ़िक्स

**1**:

[TUN](/configuration/inbound/tun/) इनबाउंड और [WireGuard](/configuration/outbound/wireguard/) आउटबाउंड देखें।

**2**:

कुछ नए [फ़िंगरप्रिंट](/configuration/shared/tls#utls) जोड़े गए हैं। साथ ही, इस रिलीज़ से uTLS के लिए कम से कम Go 1.20 ज़रूरी है।

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` और `wireguard-go` को नवीनतम वर्शन पर और `gvisor` को `20231204.0` पर अपडेट किया गया

इससे कुछ गड़बड़ हो सकती है। शुभकामनाएँ!

#### 1.7.4

* सुधार और बग फ़िक्स

_इंतज़ार काफ़ी लंबा हो जाने के कारण हम इस वर्शन को रिलीज़ करने के लिए अब Apple App Store की मंज़ूरी का इंतज़ार नहीं कर रहे हैं। इसलिए Apple प्लैटफ़ॉर्म पर अपडेट देर से आएँगे।_

#### 1.8.0-alpha.16

* सुधार और बग फ़िक्स

#### 1.8.0-alpha.15

* कुछ बेतरतीब बदलाव **1**
* सुधार और बग फ़िक्स

**1**:

निष्क्रिय कनेक्शन की मेमोरी खपत घटाने के लिए किया गया यह बदलाव इन प्रोटोकॉल पर असर डाल सकता है :

| प्रोटोकॉल | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP प्रॉक्सी सर्वर | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| मल्टीप्लेक्स | ✗ | ✓ |
| सादा TLS (अतिरिक्त सब-प्रोटोकॉल के बिना Trojan/VLESS) | ✓ | /                |
| अन्य प्रोटोकॉल | ✗ | ✗ |

साथ ही, हो सकता है कि पहले से काम कर रही कोई भी सुविधा अब काम न करे। कृपया इस वर्शन में आने वाली समस्याओं की रिपोर्ट ज़रूर करें।

#### 1.8.0-alpha.13

* सुधार और बग फ़िक्स

#### 1.8.0-alpha.10

* URLTest आउटबाउंड के लिए `idle_timeout` जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

URLTest के कुछ समय तक निष्क्रिय रहने पर तय समय पर होने वाली लेटेंसी जाँच रोक दी जाएगी।

#### 1.7.2

* सुधार और बग फ़िक्स

#### 1.8.0-alpha.8

* JSON डिकोड करते समय आने वाले त्रुटि संदेश में संदर्भ जोड़ा गया **1**
* आंतरिक fake-ip क्वेरी अस्वीकार की गईं **2**
* सुधार और बग फ़िक्स

**1**:

JSON पार्स करने पर आने वाली त्रुटियों में अब मौजूदा कुंजी का पाथ भी दिखेगा। यह सिर्फ़ Go 1.21 या इसके बाद के वर्शन से कंपाइल करने पर लागू होता है।

**2**:

सभी आंतरिक DNS क्वेरी अब उन DNS नियमों को छोड़ देती हैं जिनमें `server` का प्रकार `fakeip` है। अब डिफ़ॉल्ट DNS सर्वर भी `fakeip` नहीं हो सकता।

इस बदलाव का मकसद गलत इस्तेमाल को रोकना है। आम तौर पर आपको कुछ भी करने की ज़रूरत नहीं है।

#### 1.8.0-alpha.7

* सुधार और बग फ़िक्स

#### 1.7.1

* सुधार और बग फ़िक्स

#### 1.8.0-alpha.6

* रूल-सेट के मिलान का लॉजिक ठीक किया गया **1**
* सुधार और बग फ़िक्स

**1**:

अब `rule_set` नियम आइटम में शामिल नियमों को केवल AND लॉजिक से जोड़ने के बजाय उस नियम में मिला हुआ माना जा सकता है जिसमें रूल-सेट का इस्तेमाल हुआ है।

#### 1.8.0-alpha.5

* रूल-सेट को समानांतर रूप से इनिशियलाइज़ किया गया
* `source_ip_is_private` और `ip_is_private` के लिए अलग-अलग नियम बनाए गए **1**

**1**:

GeoIP में `private` नाम का कोई देश कभी था ही नहीं। इसे असल में V2Ray के अंदर लागू किया गया था। GeoIP को अप्रचलित घोषित करने के बाद हमने इस नियम को अलग कर दिया है। [माइग्रेशन](/migration/#geoip-को-रूल-सेट-में-माइग्रेट-करें-migrate-geoip-to-rule-sets) देखें।

#### 1.8.0-alpha.1

* कैश फ़ाइल को Clash API से अलग विकल्पों पर माइग्रेट किया गया **1**
* [रूल-सेट](/configuration/rule-set/) पेश किया गया **2**
* `sing-box geoip`, `sing-box geosite` और `sing-box rule-set` कमांड जोड़े गए **3**
* लॉजिकल नियमों के अंदर दूसरे लॉजिकल नियम रखने की अनुमति दी गई **4**

**1**:

[कैश फ़ाइल](/configuration/experimental/cache-file/) और [माइग्रेशन](/migration/#clash-api-से-स्वतंत्र-विकल्पों-में-कैश-फ़ाइल-माइग्रेट-करें-migrate-cache-file-from-clash-api-to-independent-options) देखें।

**2**:

रूल-सेट नियमों का स्वतंत्र संग्रह है जिसे बेहतर प्रदर्शन के लिए बाइनरी में कंपाइल किया जा सकता है। लेगेसी GeoIP और Geosite संसाधनों के मुकाबले इसमें ज़्यादा तरह के नियम शामिल किए जा सकते हैं। यह तेज़ी से लोड होता है, कम मेमोरी इस्तेमाल करता है और अपने आप अपडेट हो सकता है।

[रूट#rule_set](/configuration/route/#rule_set), [रूट नियम](/configuration/route/rule/), [DNS नियम](/configuration/dns/rule/), [रूल-सेट](/configuration/rule-set/), [सोर्स फ़ॉर्मैट](/configuration/rule-set/source-format/) और [हेडलेस नियम](/configuration/rule-set/headless-rule/) देखें।

GEO संसाधनों के माइग्रेशन के लिए [GeoIP को रूल-सेट पर माइग्रेट करें](/migration/#geoip-को-रूल-सेट-में-माइग्रेट-करें-migrate-geoip-to-rule-sets) और [Geosite को रूल-सेट पर माइग्रेट करें](/migration/#geosite-को-रूल-सेट-में-माइग्रेट-करें-migrate-geosite-to-rule-sets) देखें।

**3**:

नए कमांड GeoIP, Geosite और रूल-सेट संसाधनों को प्रबंधित करते हैं और GEO संसाधनों को रूल-सेट पर माइग्रेट करने में आपकी मदद करते हैं।

**4**:

अब रूट नियमों, DNS नियमों और नए हेडलेस नियम में किसी लॉजिकल नियम के अंदर दूसरे लॉजिकल नियम रखे जा सकते हैं।

### 1.7.0

* सुधार और बग फ़िक्स

1.6 के बाद से महत्वपूर्ण बदलाव:

* TUN इनबाउंड के लिए [रूट को बाहर रखने का समर्थन](/configuration/inbound/tun/) जोड़ा गया
* `udp_disable_domain_unmapping` [इनबाउंड लिसन विकल्प](/configuration/shared/listen/) जोड़ा गया **1**
* [HTTPUpgrade V2Ray ट्रांसपोर्ट](/configuration/shared/v2ray-transport/#httpupgrade) का समर्थन जोड़ा गया **2**
* मल्टीप्लेक्स और UoT सर्वर को इनबाउंड पर माइग्रेट किया गया **3**
* मल्टीप्लेक्स के लिए TCP Brutal का समर्थन जोड़ा गया **4**
* `wifi_ssid` और `wifi_bssid` के लिए रूट और DNS नियम जोड़े गए **5**
* quic-go को v0.40.0 पर अपडेट किया गया
* gVisor को 20231113.0 पर अपडेट किया गया

**1**:

यह विकल्प सक्षम होने पर किसी डोमेन को भेजे गए UDP प्रॉक्सी अनुरोध के जवाब में मैप किए गए डोमेन की जगह पैकेट का मूल एड्रेस भेजा जाएगा।

यह विकल्प Surge जैसे क्लाइंट के साथ संगतता के लिए है, जो डोमेन एड्रेस वाले UDP पैकेट प्राप्त करने का समर्थन नहीं करते।

**2**:

इसे V2Ray 5.10.0 में पेश किया गया था।

नया HTTPUpgrade ट्रांसपोर्ट WebSocket से बेहतर प्रदर्शन करता है और CDN के दुरुपयोग के लिए ज़्यादा उपयुक्त है।

**3**:

1.7.0 से मल्टीप्लेक्सिंग का समर्थन डिफ़ॉल्ट रूप से सक्षम नहीं है। इसे इनबाउंड विकल्पों में अलग से चालू करना होगा।

**4**

यह TCP में Hysteria का Brutal कंजेशन कंट्रोल एल्गोरिदम है। इसके लिए Linux सर्वर पर कर्नेल मॉड्यूल इंस्टॉल करना होगा। जानकारी के लिए [TCP Brutal](/configuration/shared/tcp-brutal/) देखें।

**5**:

यह सुविधा सिर्फ़ Android और Apple प्लैटफ़ॉर्म पर ग्राफ़िकल क्लाइंट में समर्थित है।

#### 1.7.0-rc.3

* सुधार और बग फ़िक्स

#### 1.6.7

* macOS: स्टैंडअलोन ग्राफ़िकल क्लाइंट में SystemExtension को अनइंस्टॉल करने का बटन जोड़ा गया
* TUIC/Hysteria2 इनबाउंड में UDP यूज़र कॉन्टेक्स्ट गायब होने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.7.0-rc.2

* TUIC/Hysteria2 इनबाउंड में UDP यूज़र कॉन्टेक्स्ट गायब होने की समस्या ठीक की गई
* macOS: स्टैंडअलोन ग्राफ़िकल क्लाइंट में SystemExtension को अनइंस्टॉल करने का बटन जोड़ा गया

#### 1.6.6

* सुधार और बग फ़िक्स

#### 1.7.0-rc.1

* सुधार और बग फ़िक्स

#### 1.7.0-beta.5

* gVisor को 20231113.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.7.0-beta.4

* `wifi_ssid` और `wifi_bssid` के लिए रूट और DNS नियम जोड़े गए **1**
* सुधार और बग फ़िक्स

**1**:

यह सुविधा सिर्फ़ Android और Apple प्लैटफ़ॉर्म पर ग्राफ़िकल क्लाइंट में समर्थित है।

#### 1.7.0-beta.3

* शून्य TTL गलती से रीसेट होने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.6.5

* TUIC इनबाउंड का प्रमाणीकरण विफल होने पर क्रैश की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.7.0-beta.2

* TUIC इनबाउंड का प्रमाणीकरण विफल होने पर क्रैश की समस्या ठीक की गई
* quic-go को v0.40.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.6.4

* सुधार और बग फ़िक्स

#### 1.7.0-beta.1

* सुधार और बग फ़िक्स

#### 1.6.3

* iOS/Android: प्रोफ़ाइल के ऑटो-अपडेट की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.7.0-alpha.11

* iOS/Android: प्रोफ़ाइल के ऑटो-अपडेट की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.7.0-alpha.10

* TLS के साथ tcp-brutal के काम न करने की समस्या ठीक की गई
* कुछ स्थितियों में Android क्लाइंट बंद न होने की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.6.2

* सुधार और बग फ़िक्स

#### 1.6.1

* हमारा [Android क्लाइंट](/clients/android/) अब Google Play Store पर उपलब्ध है ▶️
* सुधार और बग फ़िक्स

#### 1.7.0-alpha.6

* सुधार और बग फ़िक्स

#### 1.7.0-alpha.4

* मल्टीप्लेक्स और UoT सर्वर को इनबाउंड पर माइग्रेट किया गया **1**
* मल्टीप्लेक्स के लिए TCP Brutal का समर्थन जोड़ा गया **2**

**1**:

1.7.0 से मल्टीप्लेक्सिंग का समर्थन डिफ़ॉल्ट रूप से सक्षम नहीं है। इसे इनबाउंड विकल्पों में अलग से चालू करना होगा।

**2**

यह TCP में Hysteria का Brutal कंजेशन कंट्रोल एल्गोरिदम है। इसके लिए Linux सर्वर पर कर्नेल मॉड्यूल इंस्टॉल करना होगा। जानकारी के लिए [TCP Brutal](/configuration/shared/tcp-brutal/) देखें।

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ट्रांसपोर्ट](/configuration/shared/v2ray-transport/#httpupgrade) का समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

इसे V2Ray 5.10.0 में पेश किया गया था।

नया HTTPUpgrade ट्रांसपोर्ट WebSocket से बेहतर प्रदर्शन करता है और CDN के दुरुपयोग के लिए ज़्यादा उपयुक्त है।

### 1.6.0

* सुधार और बग फ़िक्स

1.5 के बाद से महत्वपूर्ण बदलाव:

* हमारा [Apple tvOS क्लाइंट](/clients/apple/) अब App Store पर उपलब्ध है 🍎
* TUIC और Hysteria2 के लिए BBR कंजेशन कंट्रोल अपडेट किया गया **1**
* Hysteria2 के लिए Brutal कंजेशन कंट्रोल अपडेट किया गया
* Hysteria2 के लिए `brutal_debug` विकल्प जोड़ा गया
* लेगेसी Hysteria प्रोटोकॉल अपडेट किया गया **2**
* TLS के लिए सेल्फ़-साइन्ड की-पेयर जनरेट करने का कमांड जोड़ा गया
* समझौते के अनुसार [अप्रचलित फ़ीचर](/deprecated/) हटाए गए

**1**:

Go में BBR कंजेशन कंट्रोल के किसी भी मौजूदा कार्यान्वयन की समीक्षा या यूनिट टेस्टिंग नहीं हुई है। इस अपडेट का मकसद पुराने कार्यान्वयन में एक साथ कई पैकेट भेजने से जुड़ी समस्याओं को ठीक करना है। इससे नई समस्याएँ भी आ सकती हैं।

**2**

मूल लेखक से चर्चा के आधार पर पुराने प्रोटोकॉल (Hysteria 1) के Brutal CC और QUIC प्रोटोकॉल के पैरामीटर को Hysteria 2 के अनुरूप अपडेट किया गया है।

#### 1.7.0-alpha.2

* 1.7.0-alpha.1 में आए बग ठीक किए गए

#### 1.7.0-alpha.1

* TUN इनबाउंड के लिए [रूट को बाहर रखने का समर्थन](/configuration/inbound/tun/) जोड़ा गया
* `udp_disable_domain_unmapping` [इनबाउंड लिसन विकल्प](/configuration/shared/listen/) जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

यह विकल्प सक्षम होने पर किसी डोमेन को भेजे गए UDP प्रॉक्सी अनुरोध के जवाब में मैप किए गए डोमेन की जगह पैकेट का मूल एड्रेस भेजा जाएगा।

यह विकल्प Surge जैसे क्लाइंट के साथ संगतता के लिए है, जो डोमेन एड्रेस वाले UDP पैकेट प्राप्त करने का समर्थन नहीं करते।

#### 1.5.5

* Linux के लिए IPv6 `auto_route` ठीक किया गया **1**
* Windows और macOS के पुराने सिस्टम के लिए लेगेसी बिल्ड जोड़े गए **2**
* सुधार और बग फ़िक्स

**1**:

`auto_route` सक्षम और `strict_route` अक्षम होने पर अब बाहरी IPv6 एड्रेस से डिवाइस तक पहुँचा जा सकता है।

**2**:

इन्हें Go 1.20 से बिल्ड किया गया है। यह Windows 7, 8, Server 2008, Server 2012 और macOS 10.13 High Sierra, 10.14 Mojave पर चलने वाला Go का आखिरी वर्शन है।

#### 1.6.0-rc.4

* सुधार और बग फ़िक्स

#### 1.6.0-rc.1

* Windows और macOS के पुराने सिस्टम के लिए लेगेसी बिल्ड जोड़े गए **1**
* सुधार और बग फ़िक्स

**1**:

इन्हें Go 1.20 से बिल्ड किया गया है। यह Windows 7, 8, Server 2008, Server 2012 और macOS 10.13 High Sierra, 10.14 Mojave पर चलने वाला Go का आखिरी वर्शन है।

#### 1.6.0-beta.4

* Linux के लिए IPv6 `auto_route` ठीक किया गया **1**
* सुधार और बग फ़िक्स

**1**:

`auto_route` सक्षम और `strict_route` अक्षम होने पर अब बाहरी IPv6 एड्रेस से डिवाइस तक पहुँचा जा सकता है।

#### 1.5.4

* arm32 डिवाइस पर Clash कैश में क्रैश ठीक किया गया
* सुधार और बग फ़िक्स

#### 1.6.0-beta.3

* लेगेसी Hysteria प्रोटोकॉल अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**

मूल लेखक से चर्चा के आधार पर पुराने प्रोटोकॉल (Hysteria 1) के Brutal CC और QUIC प्रोटोकॉल के पैरामीटर को Hysteria 2 के अनुरूप अपडेट किया गया है।

#### 1.6.0-beta.2

* TLS के लिए सेल्फ़-साइन्ड की-पेयर जनरेट करने का कमांड जोड़ा गया
* Hysteria2 के लिए Brutal कंजेशन कंट्रोल अपडेट किया गया
* arm32 डिवाइस पर Clash कैश में क्रैश ठीक किया गया
* golang.org/x/net को v0.17.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.6.0-beta.3

* लेगेसी Hysteria प्रोटोकॉल अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**

मूल लेखक से चर्चा के आधार पर पुराने प्रोटोकॉल (Hysteria 1) के Brutal CC और QUIC प्रोटोकॉल के पैरामीटर को Hysteria 2 के अनुरूप अपडेट किया गया है।

#### 1.6.0-beta.2

* TLS के लिए सेल्फ़-साइन्ड की-पेयर जनरेट करने का कमांड जोड़ा गया
* Hysteria2 के लिए Brutal कंजेशन कंट्रोल अपडेट किया गया
* arm32 डिवाइस पर Clash कैश में क्रैश ठीक किया गया
* golang.org/x/net को v0.17.0 पर अपडेट किया गया
* सुधार और बग फ़िक्स

#### 1.5.3

* Android 14 के साथ संगतता की समस्या ठीक की गई
* सुधार और बग फ़िक्स

#### 1.6.0-beta.1

* सुधार और बग फ़िक्स

#### 1.6.0-alpha.5

* Android 14 के साथ संगतता की समस्या ठीक की गई
* TUIC और Hysteria2 के लिए BBR कंजेशन कंट्रोल अपडेट किया गया **1**
* सुधार और बग फ़िक्स

**1**:

Go में BBR कंजेशन कंट्रोल के किसी भी मौजूदा कार्यान्वयन की समीक्षा या यूनिट टेस्टिंग नहीं हुई है। इस अपडेट का मकसद 1.6.0-alpha.1 में पेश किए गए नए कार्यान्वयन में मेमोरी लीक ठीक करना है। इससे नई समस्याएँ भी आ सकती हैं।

#### 1.6.0-alpha.4

* Hysteria2 के लिए `brutal_debug` विकल्प जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.5.2

* हमारा [Apple tvOS क्लाइंट](/clients/apple/) अब App Store पर उपलब्ध है 🍎
* सुधार और बग फ़िक्स

#### 1.6.0-alpha.3

* सुधार और बग फ़िक्स

#### 1.6.0-alpha.2

* सुधार और बग फ़िक्स

#### 1.5.1

* सुधार और बग फ़िक्स

#### 1.6.0-alpha.1

* TUIC और Hysteria2 के लिए BBR कंजेशन कंट्रोल अपडेट किया गया **1**
* quic-go को v0.39.0 पर अपडेट किया गया
* gVisor को 20230814.0 पर अपडेट किया गया
* समझौते के अनुसार [अप्रचलित फ़ीचर](/deprecated/) हटाए गए
* सुधार और बग फ़िक्स

**1**:

Go में BBR कंजेशन कंट्रोल के किसी भी मौजूदा कार्यान्वयन की समीक्षा या यूनिट टेस्टिंग नहीं हुई है। इस अपडेट का मकसद पुराने कार्यान्वयन में एक साथ कई पैकेट भेजने से जुड़ी समस्याओं को ठीक करना है। इससे नई समस्याएँ भी आ सकती हैं।

### 1.5.0

* सुधार और बग फ़िक्स

1.4 के बाद से महत्वपूर्ण बदलाव:

* TLS [ECH सर्वर](/configuration/shared/tls/) का समर्थन जोड़ा गया
* TLS ECH क्लाइंट के कॉन्फ़िगरेशन में सुधार किया गया
* TLS ECH की-पेयर जनरेटर जोड़ा गया **1**
* QUIC पर आधारित प्रोटोकॉल के लिए TLS ECH समर्थन जोड़ा गया **2**
* HTTP इनबाउंड के `set_system_proxy` विकल्प के लिए KDE समर्थन जोड़ा गया
* Hysteria2 प्रोटोकॉल का समर्थन जोड़ा गया **3**
* `Selector` और `URLTest` आउटबाउंड के लिए `interrupt_exist_connections` विकल्प जोड़ा गया **4**
* ACME TLS सर्टिफ़िकेट जारीकर्ता के लिए DNS01 चैलेंज का समर्थन जोड़ा गया **5**
* `merge` कमांड जोड़ा गया **6**
* [अप्रचलित फ़ीचर](/deprecated/) चिह्नित किए गए

**1**:

कमांड : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

सभी इनबाउंड और आउटबाउंड समर्थित हैं, जिनमें `Naiveproxy`, `Hysteria[/2]`, `TUIC` और `V2ray QUIC transport` शामिल हैं।

**3**:

[Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/) और [Hysteria2 आउटबाउंड](/configuration/outbound/hysteria2/) देखें।

प्रोटोकॉल के विवरण के लिए [https://v2.hysteria.network](https://v2.hysteria.network) देखें।

**4**:

चुना गया आउटबाउंड बदलने पर मौजूदा कनेक्शन बंद करें।

इस सेटिंग का असर सिर्फ़ इनबाउंड कनेक्शन पर पड़ता है। आंतरिक कनेक्शन हमेशा बंद कर दिए जाएँगे।

**5**:

सिर्फ़ `Alibaba Cloud DNS` और `Cloudflare` समर्थित हैं। [ACME फ़ील्ड](/configuration/shared/tls#acme-फ़ील्ड-acme-fields) और [DNS01 चैलेंज फ़ील्ड](/configuration/shared/dns01_challenge/) देखें।

**6**:

यह कमांड कॉन्फ़िगरेशन फ़ाइल में दिए गए पाथ पर मौजूद TLS सर्टिफ़िकेट या SSH की निजी कुंजियों जैसे संसाधनों को भी पार्स करता है और पाथ की जगह उन्हें सीधे कॉन्फ़िगरेशन में शामिल कर देता है।

#### 1.5.0-rc.6

* सुधार और बग फ़िक्स

#### 1.4.6

* सुधार और बग फ़िक्स

#### 1.5.0-rc.5

* SOCKS5 इनबाउंड में गलत प्रमाणीकरण से जुड़ी सुरक्षा खामी ठीक की गई
* सुधार और बग फ़िक्स

**सुरक्षा संबंधी सूचना**

यह अपडेट sing-box के SOCKS इनबाउंड में गलत प्रमाणीकरण से जुड़ी सुरक्षा खामी ठीक करता है। इस खामी की वजह से हमलावर खास तरह के अनुरोध बनाकर उपयोगकर्ता प्रमाणीकरण को बायपास कर सकता है। अगर आपने उपयोगकर्ता प्रमाणीकरण वाले SOCKS सर्वर को किसी असुरक्षित परिवेश से एक्सेस करने की अनुमति दी है, तो आपको तुरंत अपडेट करने की सलाह दी जाती है।

#### 1.4.5

* SOCKS5 इनबाउंड में गलत प्रमाणीकरण से जुड़ी सुरक्षा खामी ठीक की गई
* सुधार और बग फ़िक्स

**सुरक्षा संबंधी सूचना**

यह अपडेट sing-box के SOCKS इनबाउंड में गलत प्रमाणीकरण से जुड़ी सुरक्षा खामी ठीक करता है। इस खामी की वजह से हमलावर खास तरह के अनुरोध बनाकर उपयोगकर्ता प्रमाणीकरण को बायपास कर सकता है। अगर आपने उपयोगकर्ता प्रमाणीकरण वाले SOCKS सर्वर को किसी असुरक्षित परिवेश से एक्सेस करने की अनुमति दी है, तो आपको तुरंत अपडेट करने की सलाह दी जाती है।

#### 1.5.0-rc.3

* सुधार और बग फ़िक्स

#### 1.5.0-beta.12

* `merge` कमांड जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

यह कमांड कॉन्फ़िगरेशन फ़ाइल में दिए गए पाथ पर मौजूद TLS सर्टिफ़िकेट या SSH की निजी कुंजियों जैसे संसाधनों को भी पार्स करता है और पाथ की जगह उन्हें सीधे कॉन्फ़िगरेशन में शामिल कर देता है।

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

* ACME TLS सर्टिफ़िकेट जारीकर्ता के लिए DNS01 चैलेंज का समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

सिर्फ़ `Alibaba Cloud DNS` और `Cloudflare` समर्थित हैं। [ACME फ़ील्ड](/configuration/shared/tls#acme-फ़ील्ड-acme-fields) और [DNS01 चैलेंज फ़ील्ड](/configuration/shared/dns01_challenge/) देखें।

#### 1.5.0-beta.10

* `Selector` और `URLTest` आउटबाउंड के लिए `interrupt_exist_connections` विकल्प जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

चुना गया आउटबाउंड बदलने पर मौजूदा कनेक्शन बंद करें।

इस सेटिंग का असर सिर्फ़ इनबाउंड कनेक्शन पर पड़ता है। आंतरिक कनेक्शन हमेशा बंद कर दिए जाएँगे।

#### 1.4.3

* सुधार और बग फ़िक्स

#### 1.5.0-beta.8

* सुधार और बग फ़िक्स

#### 1.4.2

* सुधार और बग फ़िक्स

#### 1.5.0-beta.6

* आधिकारिक Hysteria2 सर्वर और क्लाइंट के साथ संगतता की समस्याएँ ठीक की गईं
* सुधार और बग फ़िक्स
* [अप्रचलित फ़ीचर](/deprecated/) चिह्नित किए गए

#### 1.5.0-beta.3

* सुधार और बग फ़िक्स
* Hysteria2 के दस्तावेज़ अपडेट किए गए **1**

**1**:

`fastOpen=false` या UDP MTU >= 1200 का इस्तेमाल करने पर आधिकारिक Hysteria2 सर्वर और क्लाइंट के साथ संगतता की समस्याओं के बारे में नोट जोड़े गए हैं।

#### 1.5.0-beta.2

* Hysteria2 प्रोटोकॉल का समर्थन जोड़ा गया **1**
* सुधार और बग फ़िक्स

**1**:

[Hysteria2 इनबाउंड](/configuration/inbound/hysteria2/) और [Hysteria2 आउटबाउंड](/configuration/outbound/hysteria2/) देखें।

प्रोटोकॉल के विवरण के लिए [https://v2.hysteria.network](https://v2.hysteria.network) देखें।

#### 1.5.0-beta.1

* TLS [ECH सर्वर](/configuration/shared/tls/) का समर्थन जोड़ा गया
* TLS ECH क्लाइंट के कॉन्फ़िगरेशन में सुधार किया गया
* TLS ECH की-पेयर जनरेटर जोड़ा गया **1**
* QUIC पर आधारित प्रोटोकॉल के लिए TLS ECH समर्थन जोड़ा गया **2**
* HTTP इनबाउंड के `set_system_proxy` विकल्प के लिए KDE समर्थन जोड़ा गया

**1**:

कमांड : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

सभी इनबाउंड और आउटबाउंड समर्थित हैं, जिनमें `Naiveproxy`, `Hysteria`, `TUIC` और `V2ray QUIC transport` शामिल हैं।

#### 1.4.1

* सुधार और बग फ़िक्स

### 1.4.0

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

1.3 के बाद से महत्वपूर्ण बदलाव:

* TUIC का समर्थन जोड़ा गया **1**
* TUIC क्लाइंट के लिए `udp_over_stream` विकल्प जोड़ा गया **2**
* MultiPath TCP का समर्थन जोड़ा गया **3**
* TUN इनबाउंड के लिए `include_interface` और `exclude_interface` विकल्प जोड़े गए
* नेटवर्क उपलब्ध न होने या डिवाइस निष्क्रिय होने पर नियमित रूप से चलने वाले काम रोक दिए जाते हैं
* Android और Apple प्लैटफ़ॉर्म के क्लाइंट में सुधार किए गए

*1*:

[TUIC इनबाउंड](/configuration/inbound/tuic/) और [TUIC आउटबाउंड](/configuration/outbound/tuic/) देखें।

**2**:

यह [UDP over TCP प्रोटोकॉल](/configuration/shared/udp-over-tcp/) का TUIC पोर्ट है। इसका मकसद QUIC स्ट्रीम पर आधारित UDP रिले मोड उपलब्ध कराना है, जो TUIC में नहीं मिलता। यह अतिरिक्त प्रोटोकॉल है, इसलिए सर्वर के रूप में आपको sing-box या इस प्रोटोकॉल के साथ संगत किसी दूसरे प्रोग्राम का इस्तेमाल करना होगा।

सामान्य UDP प्रॉक्सी के लिए इस मोड का कोई फ़ायदा नहीं है। इसका इस्तेमाल सिर्फ़ स्ट्रीमिंग UDP ट्रैफ़िक (मुख्य रूप से QUIC स्ट्रीम) को रिले करने के लिए करना चाहिए।

*3*:

इसके लिए sing-box को Go 1.21 से कंपाइल करना ज़रूरी है।

#### 1.4.0-rc.3

* सुधार और बग फ़िक्स

#### 1.4.0-rc.2

* सुधार और बग फ़िक्स

#### 1.4.0-rc.1

* TUIC UDP ठीक किया गया

#### 1.4.0-beta.6

* TUIC क्लाइंट के लिए `udp_over_stream` विकल्प जोड़ा गया **1**
* TUN इनबाउंड के लिए `include_interface` और `exclude_interface` विकल्प जोड़े गए
* सुधार और बग फ़िक्स

**1**:

यह [UDP over TCP प्रोटोकॉल](/configuration/shared/udp-over-tcp/) का TUIC पोर्ट है। इसका मकसद QUIC स्ट्रीम पर आधारित UDP रिले मोड उपलब्ध कराना है, जो TUIC में नहीं मिलता। यह अतिरिक्त प्रोटोकॉल है, इसलिए सर्वर के रूप में आपको sing-box या इस प्रोटोकॉल के साथ संगत किसी दूसरे प्रोग्राम का इस्तेमाल करना होगा।

सामान्य UDP प्रॉक्सी के लिए इस मोड का कोई फ़ायदा नहीं है। इसका इस्तेमाल सिर्फ़ स्ट्रीमिंग UDP ट्रैफ़िक (मुख्य रूप से QUIC स्ट्रीम) को रिले करने के लिए करना चाहिए।

#### 1.4.0-beta.5

* सुधार और बग फ़िक्स

#### 1.4.0-beta.4

* ग्राफ़िकल क्लाइंट में अब ग्रुप के खुले या बंद होने की स्थिति सहेजी जाती है
* सुधार और बग फ़िक्स

#### 1.4.0-beta.3

* सुधार और बग फ़िक्स

#### 1.4.0-beta.2

* MultiPath TCP का समर्थन जोड़ा गया **1**
* अपस्ट्रीम में बदलावों के कारण Go 1.18 और 1.19 के लिए QUIC समर्थन हटाया गया
* सुधार और बग फ़िक्स

*1*:

इसके लिए sing-box को Go 1.21 से कंपाइल करना ज़रूरी है।

#### 1.4.0-beta.1

* TUIC का समर्थन जोड़ा गया **1**
* नेटवर्क उपलब्ध न होने या डिवाइस निष्क्रिय होने पर नियमित रूप से चलने वाले काम रोक दिए जाते हैं
* सुधार और बग फ़िक्स

*1*:

[TUIC इनबाउंड](/configuration/inbound/tuic/) और [TUIC आउटबाउंड](/configuration/outbound/tuic/) देखें।

#### 1.3.6

* सुधार और बग फ़िक्स

#### 1.3.5

* सुधार और बग फ़िक्स
* [Apple tvOS](/clients/apple/) के लिए हमारे क्लाइंट ऐप पेश किए गए **1**
* Android क्लाइंट में हर ऐप के लिए अलग प्रॉक्सी और ऐप इंस्टॉल या अपडेट होने पर ट्रिगर का समर्थन जोड़ा गया
* Android/iOS/macOS क्लाइंट में प्रोफ़ाइल शेयर करने का समर्थन जोड़ा गया

**1**:

tvOS 17 की ज़रूरत के कारण फ़िलहाल ऐप को App Store पर सबमिट नहीं किया जा सकता। इसे सिर्फ़ TestFlight के ज़रिए डाउनलोड किया जा सकता है।

#### 1.3.4

* सुधार और बग फ़िक्स
* अब हम [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) पर हैं और हमेशा मुफ़्त रहेंगे! कृपया ध्यान दें कि समीक्षा प्रक्रिया ज़्यादा सख्त और धीमी होने के कारण स्टोर वाले वर्शन देर से रिलीज़ होंगे।
* हमने macOS क्लाइंट का स्टैंडअलोन वर्शन बनाया है (मूल Application Extension के वितरण के लिए App Store ज़रूरी है)। आप इसे रिलीज़ फ़ाइलों में SFM-version-universal.zip के रूप में डाउनलोड कर सकते हैं।

#### 1.3.3

* सुधार और बग फ़िक्स

#### 1.3.1-rc.1

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3.1-beta.3

* [iOS](/clients/apple/) और [macOS](/clients/apple/) के लिए हमारे नए क्लाइंट ऐप पेश किए गए **1**
* सुधार और बग फ़िक्स

**1**:

पुराना TestFlight लिंक और ऐप अब मान्य नहीं हैं।

#### 1.3.1-beta.2

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3.1-beta.1

* सुधार और बग फ़िक्स

### 1.3.0

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

1.2 के बाद से महत्वपूर्ण बदलाव:

* [FakeIP](/configuration/dns/fakeip/) का समर्थन जोड़ा गया **1**
* मल्टीप्लेक्स में सुधार किया गया **2**
* [DNS रिवर्स मैपिंग](/configuration/dns#reverse_mapping) का समर्थन जोड़ा गया
* `rewrite_ttl` DNS नियम एक्शन जोड़ा गया
* `store_fakeip` Clash API विकल्प जोड़ा गया
* [WireGuard](/configuration/outbound/wireguard#peers) आउटबाउंड के लिए कई पीयर का समर्थन जोड़ा गया
* लूपबैक का पता लगाने की सुविधा जोड़ी गई
* Clash API को Clash.Meta API के साथ संगत बनाया गया
* Clash के लिए तय की गई `external_ui` डायरेक्टरी खाली होने पर डिफ़ॉल्ट रूप से Yacd-meta डाउनलोड किया जाता है
* HTTP आउटबाउंड के लिए पाथ और हेडर के विकल्प जोड़े गए
* नेटवर्क बदलने के बाद URLTest से दोबारा जाँच की जाती है
* iOS के लिए `system` TUN स्टैक ठीक किया गया
* Android/iOS के लिए नेटवर्क मॉनिटर ठीक किया गया
* VLESS और XUDP प्रोटोकॉल अपडेट किए गए
* splice को Clash API जैसे ट्रैफ़िक के आँकड़े रखने वाले सिस्टम के साथ काम करने लायक बनाया गया
* निष्क्रिय कनेक्शन की मेमोरी खपत काफ़ी कम की गई
* DNS कैशिंग में सुधार किया गया
* DNS के लिए `independent_cache` [विकल्प](/configuration/dns#independent_cache) जोड़ा गया
* Shadowsocks क्लाइंट को नए सिरे से लागू किया गया
* VLESS आउटबाउंड के लिए मल्टीप्लेक्स समर्थन जोड़ा गया
* सिस्टम TUN स्टैक को काम करने देने के लिए Windows फ़ायरवॉल के नियम अपने आप जोड़े जाते हैं
* ShadowTLS क्लाइंट में TLS 1.2 का समर्थन ठीक किया गया
* Clash कैश फ़ाइल के लिए `cache_id` [विकल्प](/configuration/experimental/cache-file/#cache_id) जोड़ा गया
* Android के लिए `local` DNS ट्रांसपोर्ट ठीक किया गया

*1*:

ज़्यादा जानकारी के लिए [अक्सर पूछे जाने वाले सवाल](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) देखें।

*2*:

नया `h2mux` मल्टीप्लेक्स प्रोटोकॉल और `padding` मल्टीप्लेक्स विकल्प जोड़ा गया है। [मल्टीप्लेक्स](/configuration/shared/multiplex/) देखें।

#### 1.3-rc2

* Android के लिए `local` DNS ट्रांसपोर्ट ठीक किया गया
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3-rc1

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3-beta14

* सुधार और बग फ़िक्स

#### 1.3-beta13

* fakeip डोमेन को रिज़ॉल्व करने की समस्या ठीक की गई  **1**
* L3 रूटिंग को अप्रचलित घोषित किया गया
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

**1**:

अगर कनेक्शन का डेस्टिनेशन एड्रेस fakeip से मिला है, तो वे DNS नियम छोड़ दिए जाएँगे जिनका सर्वर प्रकार fakeip है।

#### 1.3-beta12

* सिस्टम TUN स्टैक को काम करने देने के लिए Windows फ़ायरवॉल के नियम अपने आप जोड़े जाते हैं
* ShadowTLS क्लाइंट में TLS 1.2 का समर्थन ठीक किया गया
* Clash कैश फ़ाइल के लिए `cache_id` [विकल्प](/configuration/experimental/cache-file/#cache_id) जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.3-beta11

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3-beta10

* डायरेक्ट कॉपी में सुधार किया गया **1**
* DNS कैशिंग में सुधार किया गया
* DNS के लिए `independent_cache` [विकल्प](/configuration/dns#independent_cache) जोड़ा गया
* Shadowsocks क्लाइंट को नए सिरे से लागू किया गया **2**
* VLESS आउटबाउंड के लिए मल्टीप्लेक्स समर्थन जोड़ा गया
* WireGuard के gVisor TCP कनेक्शन के लिए TCP कीपअलाइव सेट किया गया
* सुधार और बग फ़िक्स

**1**:

* splice को Clash API जैसे ट्रैफ़िक के आँकड़े रखने वाले सिस्टम के साथ काम करने लायक बनाया गया
* निष्क्रिय कनेक्शन की मेमोरी खपत काफ़ी कम की गई

**2**:

प्रदर्शन बेहतर हुआ और मेमोरी की खपत कम हुई।

#### 1.3-beta9

* मल्टीप्लेक्स में सुधार किया गया **1**
* सुधार और बग फ़िक्स

*1*:

नया `h2mux` मल्टीप्लेक्स प्रोटोकॉल और `padding` मल्टीप्लेक्स विकल्प जोड़ा गया है। [मल्टीप्लेक्स](/configuration/shared/multiplex/) देखें।

#### 1.2.6

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3-beta8

* iOS के लिए `system` TUN स्टैक ठीक किया गया
* Android/iOS के लिए नेटवर्क मॉनिटर ठीक किया गया
* VLESS और XUDP प्रोटोकॉल अपडेट किए गए **1**
* सुधार और बग फ़िक्स

*1*:

अगर vision फ़्लो सक्षम है, तो VLESS में XUDP के लिए यह अपडेट पिछले वर्शन के साथ संगत नहीं है।

#### 1.3-beta7

* HTTP आउटबाउंड के लिए `path` और `headers` विकल्प जोड़े गए
* Shadowsocks के लेगेसी AEAD इनबाउंड के लिए कई उपयोगकर्ताओं का समर्थन जोड़ा गया
* सुधार और बग फ़िक्स

#### 1.2.4

* सुधार और बग फ़िक्स

#### 1.3-beta6

* WireGuard के दोबारा कनेक्ट होने की समस्या ठीक की गई
* नेटवर्क बदलने के बाद URLTest से दोबारा जाँच की जाती है
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3-beta5

* Clash API को Clash.Meta API के साथ संगत बनाया गया
* Clash के लिए तय की गई `external_ui` डायरेक्टरी खाली होने पर डिफ़ॉल्ट रूप से Yacd-meta डाउनलोड किया जाता है
* HTTP आउटबाउंड के लिए पाथ और हेडर के विकल्प जोड़े गए
* सुधार और बग फ़िक्स

#### 1.3-beta4

* बग ठीक किए गए

#### 1.3-beta2

* Clash के लिए तय की गई `external_ui` डायरेक्टरी खाली होने पर clash-dashboard डाउनलोड किया जाता है
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.3-beta1

* [DNS रिवर्स मैपिंग](/configuration/dns#reverse_mapping) का समर्थन जोड़ा गया
* [L3 रूटिंग](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) का समर्थन जोड़ा गया **1**
* `rewrite_ttl` DNS नियम एक्शन जोड़ा गया
* [FakeIP](/configuration/dns/fakeip/) का समर्थन जोड़ा गया **2**
* `store_fakeip` Clash API विकल्प जोड़ा गया
* [WireGuard](/configuration/outbound/wireguard#peers) आउटबाउंड के लिए कई पीयर का समर्थन जोड़ा गया
* लूपबैक का पता लगाने की सुविधा जोड़ी गई

*1*:

फ़िलहाल इससे आप [कनेक्शन सीधे WireGuard पर रूट कर सकते हैं](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) या IP लेयर पर कनेक्शन ब्लॉक कर सकते हैं।

*2*:

ज़्यादा जानकारी के लिए [अक्सर पूछे जाने वाले सवाल](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) देखें।

#### 1.2.3

* हमारा [नया Android क्लाइंट ऐप](/clients/android/) पेश किया गया
* UDP डोमेन डेस्टिनेशन NAT में सुधार किया गया
* Reality प्रोटोकॉल अपडेट किया गया
* DNS रिस्पॉन्स के लिए TTL की गणना ठीक की गई
* V2Ray HTTP ट्रांसपोर्ट की संगतता की समस्या ठीक की गई
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.2.2

* DNS नियम में `any` आउटबाउंड को स्वीकार किया गया **1**
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

*1*:

अब सर्वर एड्रेस की क्वेरी से मिलान करने के लिए आप `domain` नियम में सभी सर्वर डोमेन भरने के बजाय `any` आउटबाउंड नियम का इस्तेमाल कर सकते हैं।

#### 1.2.1

* V2Ray HTTP ट्रांसपोर्ट के अनुरोध में डिफ़ॉल्ट होस्ट गायब होने की समस्या ठीक की गई
* macOS पर TUN शुरू या बंद होने पर DNS कैश साफ़ किया जाता है
* systemd-resolved के साथ TUN की DNS हाइजैकिंग की संगतता की समस्या ठीक की गई

### 1.2.0

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

1.1 के बाद से महत्वपूर्ण बदलाव:

* हमारा [नया iOS क्लाइंट ऐप](/clients/apple/) पेश किया गया
* [UDP over TCP प्रोटोकॉल का वर्शन 2](/configuration/shared/udp-over-tcp/) पेश किया गया
* TUN इनबाउंड के लिए [प्लैटफ़ॉर्म विकल्प](/configuration/inbound/tun#platform) जोड़े गए
* [ShadowTLS प्रोटोकॉल v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) जोड़ा गया
* [VLESS सर्वर](/configuration/inbound/vless/) और [vision](/configuration/outbound/vless#flow) का समर्थन जोड़ा गया
* [Reality TLS](/configuration/shared/tls/) का समर्थन जोड़ा गया
* [NTP सेवा](/configuration/ntp/) जोड़ी गई
* [DHCP DNS सर्वर](/configuration/dns/server/) का समर्थन जोड़ा गया
* SSH के लिए [होस्ट कुंजी के सत्यापन](/configuration/outbound/ssh/) का समर्थन जोड़ा गया
* [query_type](/configuration/dns/rule/) DNS नियम आइटम जोड़ा गया
* V2Ray ट्रांसपोर्ट के लिए फ़ॉलबैक समर्थन जोड़ा गया
* HTTP पर आधारित V2Ray ट्रांसपोर्ट के लिए कस्टम TLS सर्वर का समर्थन जोड़ा गया
* HTTP पर आधारित V2Ray ट्रांसपोर्ट के लिए हेल्थ चेक का समर्थन जोड़ा गया
* एक से ज़्यादा कॉन्फ़िगरेशन का समर्थन जोड़ा गया

#### 1.2-rc1

* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.2-beta10

* एक से ज़्यादा कॉन्फ़िगरेशन का समर्थन जोड़ा गया **1**
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

*1*:

अब आप `--config` या `-c` पैरामीटर कई बार दे सकते हैं या किसी डायरेक्टरी की सभी कॉन्फ़िगरेशन फ़ाइलें लोड करने के लिए नए पैरामीटर `--config-directory` या `-C` का इस्तेमाल कर सकते हैं।

लोड की गई कॉन्फ़िगरेशन फ़ाइलें नाम के क्रम में लगाई जाती हैं। मर्ज का क्रम खुद तय करने के लिए फ़ाइल के नाम की शुरुआत में संख्या जोड़ें।

#### 1.1.7

* VMess सर्वर की स्थिरता में सुधार किया गया
* Windows पर `auto_detect_interface` से डिफ़ॉल्ट इंटरफ़ेस की गलत पहचान होने की समस्या ठीक की गई
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.2-beta9

* [UDP over TCP प्रोटोकॉल का वर्शन 2](/configuration/shared/udp-over-tcp/) पेश किया गया
* HTTP पर आधारित V2Ray ट्रांसपोर्ट के लिए हेल्थ चेक का समर्थन जोड़ा गया
* Reality TLS कॉन्फ़िगरेशन में short_id की लंबाई की सीमा हटाई गई
* बग ठीक किए गए और डिपेंडेंसी अपडेट की गईं

#### 1.2-beta8

* Reality और uTLS लाइब्रेरी अपडेट की गईं
* Windows पर `auto_detect_interface` से डिफ़ॉल्ट इंटरफ़ेस की गलत पहचान होने की समस्या ठीक की गई

#### 1.2-beta7

* VLESS के vision सब-प्रोटोकॉल और Xray-core क्लाइंट के बीच संगतता की समस्या ठीक की गई
* VMess सर्वर की स्थिरता में सुधार किया गया

#### 1.2-beta6

* हमारा [नया iOS क्लाइंट ऐप](/clients/apple/) पेश किया गया
* TUN इनबाउंड के लिए [प्लैटफ़ॉर्म विकल्प](/configuration/inbound/tun#platform) जोड़े गए
* HTTP पर आधारित V2Ray ट्रांसपोर्ट के लिए कस्टम TLS सर्वर का समर्थन जोड़ा गया
* generate कमांड जोड़े गए
* VLESS में XUDP डिफ़ॉल्ट रूप से सक्षम किया गया
* Reality सर्वर अपडेट किया गया
* vision प्रोटोकॉल अपडेट किया गया
* [VLESS सर्वर में यूज़र फ़्लो](/configuration/inbound/vless#usersflow) ठीक किया गया
* बग फ़िक्स
* डिपेंडेंसी अपडेट की गईं

#### 1.2-beta5

* [VLESS सर्वर](/configuration/inbound/vless/) और [vision](/configuration/outbound/vless#flow) का समर्थन जोड़ा गया
* [Reality TLS](/configuration/shared/tls/) का समर्थन जोड़ा गया
* प्राइवेट एड्रेस के मिलान की समस्या ठीक की गई

#### 1.1.6

* VMess अनुरोध में सुधार किया गया
* Linux पर IPv6 रीडायरेक्ट ठीक किया गया
* GeoIP में private के मिलान की समस्या ठीक की गई
* Hysteria UDP संदेश को पार्स करने की समस्या ठीक की गई
* SOCKS कनेक्ट रिस्पॉन्स ठीक किया गया
* ट्रांसपोर्ट सक्षम होने पर VMess हेडर की सुरक्षा अक्षम की गई
* QUIC v2 का वर्शन नंबर और शुरुआती सॉल्ट अपडेट किए गए

#### 1.2-beta4

* [NTP सेवा](/configuration/ntp/) जोड़ी गई
* ShadowTLS के लिए कई सर्वर नामों और कई उपयोगकर्ताओं का समर्थन जोड़ा गया
* ShadowTLS v3 के लिए स्ट्रिक्ट मोड का समर्थन जोड़ा गया
* ShadowTLS v3 के लिए uTLS समर्थन जोड़ा गया

#### 1.2-beta3

* QUIC v2 का वर्शन नंबर और शुरुआती सॉल्ट अपडेट किए गए
* ShadowTLS v3 का कार्यान्वयन ठीक किया गया

#### 1.2-beta2

* [ShadowTLS प्रोटोकॉल v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) जोड़ा गया
* V2Ray ट्रांसपोर्ट के लिए फ़ॉलबैक समर्थन जोड़ा गया
* Hysteria UDP संदेश को पार्स करने की समस्या ठीक की गई
* SOCKS कनेक्ट रिस्पॉन्स ठीक किया गया
* ट्रांसपोर्ट सक्षम होने पर VMess हेडर की सुरक्षा अक्षम की गई

#### 1.2-beta1

* [DHCP DNS सर्वर](/configuration/dns/server/) का समर्थन जोड़ा गया
* SSH के लिए [होस्ट कुंजी के सत्यापन](/configuration/outbound/ssh/) का समर्थन जोड़ा गया
* [query_type](/configuration/dns/rule/) DNS नियम आइटम जोड़ा गया
* V2Ray में [उपयोगकर्ता के आँकड़ों](/configuration/experimental/v2ray-api/#statsusers) के लिए API जोड़ा गया
* नया Clash DNS क्वेरी API जोड़ा गया
* VMess अनुरोध में सुधार किया गया
* Linux पर IPv6 रीडायरेक्ट ठीक किया गया
* GeoIP में private के मिलान की समस्या ठीक की गई

#### 1.1.5

* Go 1.20 का समर्थन जोड़ा गया
* इनबाउंड का डिफ़ॉल्ट DF मान ठीक किया गया
* Naive इनबाउंड के लिए auth_user रूट ठीक किया गया
* gRPC Lite हेडर ठीक किया गया
* रूट नियमों में डोमेन के बड़े और छोटे अक्षरों का अंतर अनदेखा किया जाता है

#### 1.1.4

* DNS लॉग ठीक किया गया
* h2 कनेक्शन बंद होने के बाद उस पर डेटा लिखने की समस्या ठीक की गई
* सीधे IPv6 एड्रेस से UDP DNS ट्रांसपोर्ट बनाने की समस्या ठीक की गई

#### 1.1.2

* HTTP प्रॉक्सी का प्रमाणीकरण ठीक किया गया
* स्ट्रीम पैकेट कनेक्शन से उपयोगकर्ता की जानकारी मिलने की समस्या ठीक की गई
* DNS रिस्पॉन्स का TTL ठीक किया गया
* पैकेट कनेक्शन को ओवरराइड करने की समस्या ठीक की गई
* सिस्टम प्रॉक्सी की बायपास सूची को ओवरराइड करना बंद किया गया
* DNS लॉग में सुधार किया गया

#### 1.1.1

* ACME कॉन्फ़िगरेशन ठीक किया गया
* VMess पैकेट कनेक्शन ठीक किया गया
* quic-go में DF सेट करने पर आने वाली त्रुटि का संदेश छिपाया गया

#### 1.1

* Clash कैश बंद करने की समस्या ठीक की गई

1.0 के बाद से महत्वपूर्ण बदलाव:

* Android VPNService के साथ इस्तेमाल का समर्थन जोड़ा गया
* WireGuard आउटबाउंड के लिए TUN समर्थन जोड़ा गया
* सिस्टम TUN स्टैक जोड़ा गया
* कॉन्फ़िगरेशन के लिए कमेंट फ़िल्टर जोड़ा गया
* प्रॉक्सी प्रोटोकॉल हेडर को वैकल्पिक रखने का विकल्प जोड़ा गया
* Clash मोड और उसकी स्थिति सहेजने का समर्थन जोड़ा गया
* आउटबाउंड TLS विकल्पों में TLS ECH और uTLS का समर्थन जोड़ा गया
* बिल्ट-इन simple-obfs और v2ray-plugin जोड़े गए
* ShadowsocksR आउटबाउंड जोड़ा गया
* VLESS आउटबाउंड और XUDP जोड़े गए
* Hysteria TCP हैंडशेक के जवाब का इंतज़ार करना बंद किया गया
* सभी इनबाउंड के लिए V2Ray mux समर्थन जोड़ा गया
* VMess के लिए XUDP समर्थन जोड़ा गया
* WebSocket राइटर में सुधार किया गया
* TProxy में वापस डेटा लिखने का तरीका सुधारा गया
* Windows पर कई नेटवर्क इंटरफ़ेस होने की स्थिति में DNS रिज़ॉल्यूशन के सामान्य व्यवहार के कारण होने वाला DNS लीक ठीक किया गया
* sniff_timeout लिसन विकल्प जोड़ा गया
* TUN के लिए कस्टम रूट का समर्थन जोड़ा गया
* WireGuard के लिए कस्टम रिज़र्व्ड बाइट सेट करने का विकल्प जोड़ा गया
* bind_address को IPv4 और IPv6 के लिए अलग किया गया
* ShadowTLS v1 और v2 का समर्थन जोड़ा गया

#### 1.1-rc1

* h2 सर्वर का TLS कॉन्फ़िगरेशन ठीक किया गया
* Shadowsocks मल्टी-यूज़र इनबाउंड में गलत मेथड दर्ज करने पर क्रैश की समस्या ठीक की गई
* UDP पर लिसन करने की समस्या ठीक की गई
* macOS पर अमान्य पैकेट की जाँच ठीक की गई

#### 1.1-beta18

* ShadowTLS सर्वर को एक्टिव प्रोब से बेहतर सुरक्षा दी गई **1**

**1**:

`fallback_after` विकल्प हटा दिया गया है।

#### 1.1-beta17

* ShadowTLS सर्वर ठीक किया गया **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) विकल्प जोड़ा गया है।

#### 1.0.7

* x/h2 की नई डेडलाइन का समर्थन जोड़ा गया
* कॉपी पाइप ठीक किया गया
* xplus पैकेट को डिक्रिप्ट करने की समस्या ठीक की गई
* macOS Ventura पर प्रोसेस नाम का मिलान ठीक किया गया
* smux कीपअलाइव ठीक किया गया
* VMess अनुरोध का बफ़र ठीक किया गया
* h2c ट्रांसपोर्ट ठीक किया गया
* Tor का GeoIP ठीक किया गया
* mux क्लाइंट में UDP कनेक्ट की समस्या ठीक की गई
* डिफ़ॉल्ट DNS ट्रांसपोर्ट की रणनीति ठीक की गई

#### 1.1-beta16

* ShadowTLS सर्वर में सुधार किया गया
* डिफ़ॉल्ट DNS ट्रांसपोर्ट की रणनीति ठीक की गई
* uTLS को v1.2.0 पर अपडेट किया गया

#### 1.1-beta15

* x/h2 की नई डेडलाइन का समर्थन जोड़ा गया
* mux क्लाइंट में UDP कनेक्ट की समस्या ठीक की गई
* DNS बफ़र ठीक किया गया
* QUIC DNS में दोबारा कोशिश करने की समस्या ठीक की गई
* TLS कॉन्फ़िगरेशन बनाने की समस्या ठीक की गई
* WebSocket ALPN ठीक किया गया
* Tor का GeoIP ठीक किया गया

#### 1.1-beta14

* Hysteria इनबाउंड के लिए कई उपयोगकर्ताओं का समर्थन जोड़ा गया **1**
* मानक gRPC के लिए कस्टम TLS क्लाइंट का समर्थन जोड़ा गया
* smux कीपअलाइव ठीक किया गया
* VMess अनुरोध का बफ़र ठीक किया गया
* डिफ़ॉल्ट स्थानीय DNS सर्वर का व्यवहार ठीक किया गया
* h2c ट्रांसपोर्ट ठीक किया गया

*1*:

`auth` और `auth_str` फ़ील्ड की जगह अब `users` फ़ील्ड है।

#### 1.1-beta13

* WireGuard आउटबाउंड के लिए वर्कर की संख्या खुद तय करने का विकल्प जोड़ा गया
* bind_address को IPv4 और IPv6 के लिए अलग किया गया
* WFP में बदलाव करने का काम स्ट्रिक्ट रूट में ले जाया गया
* WireGuard आउटबाउंड बंद करते समय होने वाला पैनिक ठीक किया गया
* macOS Ventura पर प्रोसेस नाम का मिलान ठीक किया गया
* @HyNetwork ने QUIC कनेक्शन माइग्रेशन ठीक किया
* @HyNetwork ने QUIC क्लाइंट के SNI को सँभालने की समस्या ठीक की

#### 1.1-beta12

* uTLS कॉन्फ़िगरेशन ठीक किया गया
* quic-go को v0.30.0 पर अपडेट किया गया
* cloudflare-tls को go1.18.7 पर अपडेट किया गया

#### 1.1-beta11

* WireGuard के लिए कस्टम रिज़र्व्ड बाइट सेट करने का विकल्प जोड़ा गया
* ShadowTLS v2 ठीक किया गया
* h3 DNS ट्रांसपोर्ट ठीक किया गया
* कॉपी पाइप ठीक किया गया
* xplus पैकेट को डिक्रिप्ट करने की समस्या ठीक की गई
* V2Ray API ठीक किया गया
* नेटवर्क उपलब्ध न होने की त्रुटि का संदेश छिपाया गया
* स्थानीय DNS ट्रांसपोर्ट में सुधार किया गया

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) लिसन विकल्प जोड़ा गया
* TUN के लिए [कस्टम रूट](/configuration/inbound/tun#inet4_route_address) का समर्थन जोड़ा गया **1**
* इंटरफ़ेस मॉनिटर ठीक किया गया
* WebSocket हेडरूम ठीक किया गया
* uTLS हैंडशेक ठीक किया गया
* SSH आउटबाउंड ठीक किया गया
* अलग-अलग हिस्सों में आए QUIC ClientHello को स्निफ़ करने की समस्या ठीक की गई
* Hysteria के लिए DF ठीक किया गया
* Naive में ओवरफ़्लो ठीक किया गया
* UDP कनेक्ट करने से पहले डेस्टिनेशन की जाँच जोड़ी गई
* uTLS को v1.1.5 पर अपडेट किया गया
* tfo-go को v2.0.2 पर अपडेट किया गया
* fsnotify को v1.6.0 पर अपडेट किया गया
* grpc को v1.50.1 पर अपडेट किया गया

*1*:

Windows पर `strict_route` हटा दिया गया है।

#### 1.0.6

* SSH आउटबाउंड ठीक किया गया
* अलग-अलग हिस्सों में आए QUIC ClientHello को स्निफ़ करने की समस्या ठीक की गई
* Naive में ओवरफ़्लो ठीक किया गया
* UDP कनेक्ट करने से पहले डेस्टिनेशन की जाँच जोड़ी गई

#### 1.1-beta9

* Windows पर रूट ठीक किया गया **1**
* [V2Ray स्टैटिस्टिक्स API](/configuration/experimental/v2ray-api/) जोड़ा गया
* ShadowTLS v2 का समर्थन जोड़ा गया **2**
* सुधार और बग फ़िक्स

**1**:

* Windows पर [कई नेटवर्क इंटरफ़ेस होने की स्थिति में DNS रिज़ॉल्यूशन के सामान्य व्यवहार](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) के कारण होने वाला DNS लीक ठीक किया गया
* शुरू और बंद होने पर Windows का DNS कैश साफ़ किया जाता है

**2**:

[ShadowTLS इनबाउंड](/configuration/inbound/shadowtls#version) और [ShadowTLS आउटबाउंड](/configuration/outbound/shadowtls#version) देखें।

#### 1.1-beta8

* बंद करते समय होने वाले लीक ठीक किए गए
* WebSocket राइटर में सुधार किया गया
* TProxy में वापस डेटा लिखने का तरीका सुधारा गया
* 4in6 को सँभालने का तरीका सुधारा गया
* Shadowsocks प्लगइन ठीक किए गए
* ट्रांसपोर्ट कनेक्शन में स्रोत एड्रेस गायब होने की समस्या ठीक की गई
* FQDN के साथ SOCKS5 आउटबाउंड कनेक्शन की समस्या ठीक की गई
* grpc-go से स्रोत एड्रेस पढ़ने की समस्या ठीक की गई

#### 1.0.5

* ट्रांसपोर्ट कनेक्शन में स्रोत एड्रेस गायब होने की समस्या ठीक की गई
* FQDN के साथ SOCKS5 आउटबाउंड कनेक्शन की समस्या ठीक की गई
* grpc-go से स्रोत एड्रेस पढ़ने की समस्या ठीक की गई

#### 1.1-beta7

* VMess इनबाउंड के लिए V2Ray mux और XUDP का समर्थन जोड़ा गया
* VMess आउटबाउंड के लिए XUDP का समर्थन जोड़ा गया
* डायरेक्ट आउटबाउंड पर DF डिफ़ॉल्ट रूप से अक्षम किया गया
* 1.1-beta6 के बग ठीक किए गए

#### 1.1-beta6

* [URLTest आउटबाउंड](/configuration/outbound/urltest/) जोड़ा गया
* 1.1-beta5 के बग ठीक किए गए

#### 1.1-beta5

* version कमांड के आउटपुट में टैग जोड़े गए
* Clash के hello को बाहरी UI पर रीडायरेक्ट किया गया
* ShadowsocksR का कार्यान्वयन Clash में ले जाया गया
* gVisor को वैकल्पिक बनाया गया **1**
* miekg/dns के इस्तेमाल के लिए कोड रीफ़ैक्टर किया गया
* बाइंड कंट्रोल रीफ़ैक्टर किया गया
* go1.18 पर बिल्ड की समस्या ठीक की गई
* Clash का store-selected ठीक किया गया
* gRPC कनेक्शन बंद करने की समस्या ठीक की गई
* पोर्ट नियम के मिलान का लॉजिक ठीक किया गया
* Clash API में प्रॉक्सी का प्रकार ठीक किया गया

*1*:

बिल्ड टैग `no_gvisor` की जगह अब `with_gvisor` है।

डिफ़ॉल्ट TUN स्टैक को बदलकर system कर दिया गया है।

#### 1.0.4

* gRPC कनेक्शन बंद करने की समस्या ठीक की गई
* पोर्ट नियम के मिलान का लॉजिक ठीक किया गया
* Clash API में प्रॉक्सी का प्रकार ठीक किया गया

#### 1.1-beta4

* बिल्ट-इन [Shadowsocks प्लगइन](/configuration/outbound/shadowsocks#plugin) simple-obfs और v2ray-plugin जोड़े गए
* [ShadowsocksR आउटबाउंड](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) जोड़ा गया
* [VLESS आउटबाउंड और XUDP](/configuration/outbound/vless/) जोड़े गए
* Hysteria TCP हैंडशेक के जवाब का इंतज़ार करना बंद किया गया
* SOCKS4 क्लाइंट ठीक किया गया
* Hysteria इनबाउंड ठीक किया गया
* एक साथ डेटा लिखने की समस्या ठीक की गई

#### 1.0.3

* SOCKS4 क्लाइंट ठीक किया गया
* Hysteria इनबाउंड ठीक किया गया
* एक साथ डेटा लिखने की समस्या ठीक की गई

#### 1.1-beta3

* HTTP/2 क्लाइंट में कस्टम TLS क्लाइंट के इस्तेमाल की समस्या ठीक की गई
* 1.1-beta2 के बग ठीक किए गए

#### 1.1-beta2

* Clash मोड और उसकी स्थिति सहेजने का समर्थन जोड़ा गया **1**
* आउटबाउंड TLS विकल्पों में TLS ECH और uTLS का समर्थन जोड़ा गया **2**
* SOCKS4 अनुरोध ठीक किया गया
* DNS का खाली नतीजा सँभालने की समस्या ठीक की गई

*1*:

अब Clash API से मोड बदलने और `store-selected` का समर्थन उपलब्ध है। [प्रायोगिक सुविधाएँ](/configuration/experimental/) देखें।

*2*:

ECH (Encrypted Client Hello) एक TLS एक्सटेंशन है जिससे क्लाइंट अपने ClientHello संदेश का पहला हिस्सा एन्क्रिप्ट कर सकता है। [TLS#ECH](/configuration/shared/tls/#ech-फ़ील्ड-ech-fields) देखें।

uTLS, “crypto/tls” का फ़ोर्क है जो ClientHello की फ़िंगरप्रिंटिंग से बचाव करता है। [TLS#uTLS](/configuration/shared/tls#utls) देखें।

#### 1.0.2

* SOCKS4 अनुरोध ठीक किया गया
* DNS का खाली नतीजा सँभालने की समस्या ठीक की गई

#### 1.1-beta1

* Android VPNService के साथ इस्तेमाल का समर्थन जोड़ा गया **1**
* WireGuard आउटबाउंड के लिए TUN समर्थन जोड़ा गया **2**
* सिस्टम TUN स्टैक जोड़ा गया **3**
* कॉन्फ़िगरेशन के लिए कमेंट फ़िल्टर जोड़ा गया **4**
* प्रॉक्सी प्रोटोकॉल हेडर को वैकल्पिक रखने का विकल्प जोड़ा गया
* smux के लिए कनेक्शन एक तरफ़ से बंद करने का समर्थन जोड़ा गया
* UDP के लिए DF डिफ़ॉल्ट रूप से सेट किया गया **5**
* TUN का डिफ़ॉल्ट MTU 9000 पर सेट किया गया
* gVisor को 20220905.0 पर अपडेट किया गया

*1*:

पिछले वर्शन में TUN सक्षम होने पर Android VPN काम नहीं करता था।

अब VPN पर TUN और TUN पर VPN, दोनों का इस्तेमाल किया जा सकता है। [TUN इनबाउंड](/configuration/inbound/tun#auto_route) देखें।

*2*:

पिछली रिलीज़ में WireGuard आउटबाउंड के लिए gVisor के वर्चुअल इंटरफ़ेस का इस्तेमाल होता था, जिसका प्रदर्शन कमज़ोर था।

अब सिस्टम इंटरफ़ेस का इस्तेमाल अपने आप होने से इसका प्रदर्शन wireguard-go के बराबर है।

*3*:

यह gVisor पर निर्भर नहीं है और कुछ स्थितियों में बेहतर प्रदर्शन करता है।

इसकी संगतता कम है और हो सकता है कि कुछ परिवेशों में यह उपलब्ध न हो।

*4*:

अब कमेंट वाली JSON कॉन्फ़िगरेशन फ़ाइलें समर्थित हैं।

*5*:

UDP फ़्रैगमेंटेशन अब डिफ़ॉल्ट रूप से ब्लॉक रहता है।

shadowsocks-libev, shadowsocks-rust और quic-go में भी सेगमेंटेशन डिफ़ॉल्ट रूप से अक्षम रहता है।

[डायल फ़ील्ड](/configuration/shared/dial#udp_fragment) और [लिसन फ़ील्ड](/configuration/shared/listen#udp_fragment) देखें।

#### 1.0.1

* ip_cidr में 4in6 एड्रेस का मिलान ठीक किया गया
* Clash API में लॉग लेवल के फ़ॉर्मैट की त्रुटि ठीक की गई
* Clash API में प्रॉक्सी का प्रकार अज्ञात दिखने की समस्या ठीक की गई

#### 1.0

* WireGuard के दोबारा कनेक्ट होने की समस्या ठीक की गई
* naive इनबाउंड ठीक किया गया
* JSON फ़ॉर्मैट की त्रुटि का संदेश ठीक किया गया
* VMess के टर्मिनेशन सिग्नल को सँभालने की समस्या ठीक की गई
* Hysteria स्ट्रीम की त्रुटि ठीक की गई
* proxyproto विफल होने पर लिसनर बंद होने की समस्या ठीक की गई

#### 1.0-rc1

* लॉग में टाइमस्टैम्प लिखने की समस्या ठीक की गई
* शून्य लिखने की समस्या ठीक की गई
* डायरेक्ट आउटबाउंड में समानांतर डायलिंग की समस्या ठीक की गई
* Trojan UDP डेटा लिखने की समस्या ठीक की गई
* DNS रूटिंग ठीक की गई
* Geosite के लिए एट्रिब्यूट का समर्थन जोड़ा गया
* [डायल फ़ील्ड](/configuration/shared/dial/) के दस्तावेज़ अपडेट किए गए

#### 1.0-beta3

* [चेन किए गए इनबाउंड](/configuration/shared/listen#detour) का समर्थन जोड़ा गया
* process_path नियम आइटम जोड़ा गया
* macOS पर रीडायरेक्ट का समर्थन जोड़ा गया
* ShadowTLS के [इनबाउंड](/configuration/inbound/shadowtls/), [आउटबाउंड](/configuration/outbound/shadowtls/) और [उदाहरण](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) जोड़े गए
* Android पर डिवाइस के मालिक के अलावा दूसरे उपयोगकर्ताओं के पैकेज खोजने की समस्या ठीक की गई
* socksaddr प्रकार की शर्त ठीक की गई
* smux सेशन की स्थिति ठीक की गई
* इनबाउंड और आउटबाउंड के दस्तावेज़ों को फिर से व्यवस्थित किया गया
* मामूली सुधार

#### 1.0-beta2

* [TUN इनबाउंड](/configuration/inbound/tun#strict_route) के लिए strict_route विकल्प जोड़ा गया
* [VMess आउटबाउंड](/configuration/outbound/vmess/#packet_encoding) के लिए packetaddr का समर्थन जोड़ा गया
* बेहतर प्रदर्शन वाला वैकल्पिक gRPC कार्यान्वयन जोड़ा गया
* [Docker इमेज](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) जोड़ी गई
* स्निफ़िंग के ज़रिए डेस्टिनेशन ओवरराइड करने की समस्या ठीक की गई

#### 1.0-beta1

* पहली रिलीज़

##### 2022/08/26

* Linux पर IPv6 रूट ठीक किया गया
* DNS संदेश पढ़ने की समस्या ठीक की गई

##### 2022/08/25

* TLS सक्षम होने पर VMess अब auto की जगह zero का इस्तेमाल करता है
* ALPN के लिए Trojan फ़ॉलबैक जोड़ा गया
* ip_cidr नियम में सुधार किया गया
* bind_address का फ़ॉर्मैट ठीक किया गया
* कंप्रेस किए गए रिस्पॉन्स के साथ HTTP प्रॉक्सी की समस्या ठीक की गई
* कनेक्शन रूट करने की समस्या ठीक की गई

##### 2022/08/24

* Naive की पैडिंग ठीक की गई
* Unix का सर्च पाथ ठीक किया गया
* नॉन-डुप्लेक्स कनेक्शन बंद करने की समस्या ठीक की गई
* ACME EAB का समर्थन जोड़ा गया
* Windows पर समय से पहले बंद होने की समस्या ठीक की गई और सभी त्रुटियाँ पकड़ने की व्यवस्था की गई
* दस्तावेज़ों का शुरुआती zh-CN अनुवाद जोड़ा गया

##### 2022/08/23

* VMess और Trojan के लिए [V2Ray ट्रांसपोर्ट](/configuration/shared/v2ray-transport/) का समर्थन जोड़ा गया
* Naive इनबाउंड में बिना एन्क्रिप्शन वाले HTTP अनुरोध की अनुमति दी गई (अब इसे nginx के साथ इस्तेमाल किया जा सकता है)
* प्रॉक्सी प्रोटोकॉल का समर्थन जोड़ा गया
* शुरू होने के बाद मेमोरी खाली की जाती है
* HTTP अनुरोधों में X-Forward-For को पार्स किया जाता है
* SIGHUP सिग्नल को सँभालने का समर्थन जोड़ा गया

##### 2022/08/22

* हर [DNS सर्वर](/configuration/dns/server/) के लिए रणनीति सेट करने का विकल्प जोड़ा गया
* आउटबाउंड विकल्पों में बाइंड एड्रेस जोड़ा गया

##### 2022/08/21

* [Tor आउटबाउंड](/configuration/outbound/tor/) जोड़ा गया
* [SSH आउटबाउंड](/configuration/outbound/ssh/) जोड़ा गया

##### 2022/08/20

* socksaddr में FQDN के रूप में दिए गए IP एड्रेस को निकालने की कोशिश की जाती है
* Android 12 में पैकेज पढ़ने की समस्या ठीक की गई
* कुछ Android डिवाइस पर रूट की समस्या ठीक की गई
* Linux पर प्रोसेस खोजने की सुविधा में सुधार किया गया
* SOCKS5 में उपयोगकर्ता नाम और पासवर्ड से प्रमाणीकरण का अनुरोध लिखने की समस्या ठीक की गई
* प्राइवेट डेस्टिनेशन वाले कनेक्शन को इंटरफ़ेस से बाइंड करना बंद किया गया
* [Trojan कनेक्शन फ़ॉलबैक](/configuration/inbound/trojan#fallback) जोड़ा गया

##### 2022/08/19

* Hysteria के [इनबाउंड](/configuration/inbound/hysteria/) और [आउटबाउंड](/configuration/outbound/hysteria/) जोड़े गए
* [ACME TLS सर्टिफ़िकेट जारीकर्ता](/configuration/shared/tls/) जोड़ा गया
* stdin से कॉन्फ़िगरेशन पढ़ने की अनुमति दी गई (-c stdin)
* gVisor को 20220815.0 पर अपडेट किया गया

##### 2022/08/18

* lwIP स्टैक के साथ प्रोसेस खोजने की समस्या ठीक की गई
* Shadowsocks सर्वर में क्रैश ठीक किया गया
* Darwin पर TUN में क्रैश ठीक किया गया
* फ़ाइल में लॉग लिखने की समस्या ठीक की गई

##### 2022/08/17

* एसिंक्रोनस DNS ट्रांसपोर्ट में सुधार किया गया

##### 2022/08/16

* ip_version नियम आइटम (रूट/DNS) जोड़ा गया
* [WireGuard](/configuration/outbound/wireguard/) आउटबाउंड जोड़ा गया

##### 2022/08/15

* [TUN](/configuration/inbound/tun/) रूटिंग में uid, Android उपयोगकर्ता और पैकेज के नियमों का समर्थन जोड़ा गया।

##### 2022/08/13

* DNS में एक साथ डेटा लिखने की समस्या ठीक की गई

##### 2022/08/12

* प्रदर्शन में सुधार
* [SOCKS](/configuration/outbound/socks/) आउटबाउंड के लिए UoT विकल्प जोड़ा गया

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) आउटबाउंड के लिए UoT विकल्प और सभी इनबाउंड के लिए UoT समर्थन जोड़ा गया

##### 2022/08/10

* सभी सुविधाओं वाला [Naive](/configuration/inbound/naive/) इनबाउंड जोड़ा गया
* iKirby ने डिफ़ॉल्ट DNS सर्वर का विकल्प ठीक किया [#9]

##### 2022/08/09

इससे पहले के बदलावों की सूची उपलब्ध नहीं है।

[#9]: https://github.com/SagerNet/sing-box/pull/9
