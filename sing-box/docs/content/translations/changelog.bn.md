---
title: পরিবর্তনের তালিকা
---

#### 1.15.0-beta.1

* IKEv2 ক্লায়েন্ট এবং সার্ভার সমর্থন যুক্ত করা হয়েছে **1**
* MASQUE ক্লায়েন্টের ইন্টারঅপারেবিলিটি উন্নত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন [IKEv2 ক্লায়েন্ট](/configuration/endpoint/ikev2-client/) এবং [IKEv2 সার্ভার](/configuration/endpoint/ikev2-server/) এন্ডপয়েন্টগুলি IKEv2/IPsec VPN সমর্থন প্রদান করে। নতুন [IKEv2 DNS সার্ভার](/configuration/dns/server/ikev2/) VPN সার্ভার কর্তৃক প্রদত্ত DNS সেটিংস ব্যবহার করে।

**2**:

[MASQUE ক্লায়েন্ট](/configuration/endpoint/masque-client/) এখন আরও বেশি সার্ভারের সাথে সামঞ্জস্যতার জন্য স্ট্যাটিক টানেল অ্যাড্রেস এবং নতুন প্রোটোকল অপশন সমর্থন করে।

#### 1.15.0-alpha.18

* Tailscale এন্ডপয়েন্টের জন্য পুনরায় প্রমাণীকরণের সুবিধা যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

আপনি এখন লগ আউট না করেই গ্রাফিক্যাল ক্লায়েন্ট, ড্যাশবোর্ড, অথবা `sing-box api tailscale reauthenticate`-এর মাধ্যমে একটি [Tailscale](/configuration/endpoint/tailscale/) এন্ডপয়েন্ট পুনরায় প্রমাণীকরণ করতে পারবেন।

#### 1.14.9

* iOS/tvOS: App Store বিল্ডে `tun.loopback_address` প্রত্যাখ্যান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.17

* tailscale v1.106.3-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.8

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.16

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.15

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.14

* go1.25-এর সমর্থন বন্ধ করা হয়েছে **1**
* Linux ডেস্কটপ ক্লায়েন্ট প্যাকেজের সাথে CLI প্যাকেজের দ্বন্দ্ব সমাধান করা হয়েছে **2**
* quic-go v0.66.0-এ আপডেট করা হয়েছে
* tailscale v1.106.1-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.15.0 কম্পাইল করতে কমপক্ষে Go 1.26.11 প্রয়োজন।

**2**:

Linux [ডেস্কটপ ক্লায়েন্ট](/clients/desktop/) (`SFL`) প্যাকেজটির নাম `sing-box` থেকে পরিবর্তন করে `sfl` করা হয়েছে এবং এটি আর `/usr/bin/sing-box` ইনস্টল করে না। বিদ্যমান SFL ব্যবহারকারীদের নতুন প্যাকেজটি ইনস্টল করার আগে একবার পুরানো `sing-box` প্যাকেজটি অপসারণ করতে হবে (`/var/lib/sing-box-daemon`-এ থাকা ডেমন ডেটা সংরক্ষিত থাকে)।

#### 1.14.5

* NaiveProxy 154.0.8037.49-2-এ আপডেট করা হয়েছে
* Linux ডেস্কটপ ক্লায়েন্ট প্যাকেজের সাথে CLI প্যাকেজের দ্বন্দ্ব সমাধান করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Linux [ডেস্কটপ ক্লায়েন্ট](/clients/desktop/) (`SFL`) প্যাকেজটির নাম `sing-box` থেকে পরিবর্তন করে `sfl` করা হয়েছে এবং এটি আর `/usr/bin/sing-box` ইনস্টল করে না। বিদ্যমান SFL ব্যবহারকারীদের নতুন প্যাকেজটি ইনস্টল করার আগে একবার পুরানো `sing-box` প্যাকেজটি অপসারণ করতে হবে (`/var/lib/sing-box-daemon`-এ থাকা ডেমন ডেটা সংরক্ষিত থাকে)।

#### 1.15.0-alpha.13

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.12

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.11

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.10

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.9

* NaiveProxy 154.0.8037.49-2-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.8

* `dns_server_address` এবং `dns_search_domain` রুল আইটেম যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

DNS সার্ভারগুলি সিস্টেম, DHCP বা VPN থেকে যে সার্ভার অ্যাড্রেস এবং সার্চ ডোমেইনগুলি পায় সেগুলির সাথে ম্যাচ করে।

[রাউট রুল](/configuration/route/rule/#dns_server_address) এবং [DNS রুল](/configuration/dns/rule/#dns_server_address) দেখুন।

#### 1.14.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.7

* MASQUE ক্লায়েন্ট এবং সার্ভার সমর্থন যুক্ত করা হয়েছে **1**
* HTTP প্রক্সির জন্য HTTP/2, HTTP/3 এবং UDP সমর্থন যুক্ত করা হয়েছে **2**
* TLS-এর জন্য সম্পূর্ণ সার্টিফিকেট পিনিং যুক্ত করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন [MASQUE ক্লায়েন্ট](/configuration/endpoint/masque-client/) এবং [MASQUE সার্ভার](/configuration/endpoint/masque-server/) এন্ডপয়েন্টগুলি HTTP-এর মাধ্যমে IP প্রক্সিয়িং (CONNECT-IP) প্রদান করে, যা HTTP/1.1, HTTP/2 ও HTTP/3, অ্যাড্রেস বরাদ্দকরণ এবং রাউট বিজ্ঞাপন সমর্থন করে। এগুলি অভ্যন্তরীণ নেটওয়ার্ক স্ট্যাক অথবা সিস্টেম TUN ইন্টারফেস ব্যবহার করতে পারে।

**2**:

HTTP প্রক্সি ইমপ্লিমেন্টেশনটি নতুন করে লেখা হয়েছে এবং HTTP ইনবাউন্ড ও আউটবাউন্ডে CONNECT-UDP-এর মাধ্যমে HTTP/2, HTTP/3 এবং UDP প্রক্সিয়িং যুক্ত করা হয়েছে।

HTTP আউটবাউন্ডগুলি এখন ডিফল্টভাবে HTTP/2 ব্যবহার করে এবং স্বয়ংক্রিয়ভাবে HTTP/1.1-এ ফলব্যাক করে। যে কনফিগারেশনগুলিতে `path` বা `Host` হেডার ব্যবহৃত হয় সেগুলি HTTP/1.1 ব্যবহার করা অব্যাহত রাখে। `version` অপশনের মাধ্যমে HTTP/3 সক্রিয় করা যাবে।

“MASQUE VPN” বলতে সাধারণত CONNECT-IP-কে বোঝায়। CONNECT ও CONNECT-UDP-এর সমন্বয় হল HTTP প্রক্সির একটি বর্ধিত রূপ। IETF-এ CONNECT-UDP ও CONNECT-IP-কে সম্মিলিতভাবে [MASQUE](https://datatracker.ietf.org/wg/masque/about/) বলা হয়। TCP প্রক্সির জন্য প্রচলিত CONNECT পদ্ধতি নিজে কোনও MASQUE প্রোটোকল নয়।

[HTTP ইনবাউন্ড](/configuration/inbound/http/) এবং [HTTP আউটবাউন্ড](/configuration/outbound/http/) দেখুন।

**3**:

নতুন `certificate_sha256` এবং `client_certificate_sha256` TLS অপশনগুলি বিদ্যমান পাবলিক কী পিনিং অপশনগুলির পরিপূরক হিসেবে সম্পূর্ণ সার্টিফিকেটের SHA-256 হ্যাশ পিন করে।

[TLS](/configuration/shared/tls/) দেখুন।

#### 1.15.0-alpha.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.5

* Tailcat সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Tailcat](https://github.com/tailscale/tailcat) হলো কন্ট্রোল প্লেন ছাড়া Tailscale-এর ডেটা প্লেন: DERP-এর মাধ্যমে বুটস্ট্র্যাপ করা এবং NAT ট্র্যাভার্সালসহ পয়েন্ট-টু-পয়েন্ট WireGuard টানেল।

[Tailcat ইনবাউন্ড](/configuration/inbound/tailcat/) এবং [Tailcat আউটবাউন্ড](/configuration/outbound/tailcat/) দেখুন।

DERP সার্ভিস নতুন `verify_client_inbound` এবং `verify_client_key` অপশনের মাধ্যমে Tailcat ক্লায়েন্ট যাচাই করতে পারে, [DERP সার্ভিস](/configuration/service/derp/#verify_client_inbound) দেখুন।

#### 1.15.0-alpha.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.15.0-alpha.3

* নতুন TCP/IP স্ট্যাকের মাধ্যমে TUN পারফরম্যান্স উল্লেখযোগ্যভাবে উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

1.15.0 থেকে sing-tun নিজস্ব TCP/IP স্ট্যাক ব্যবহার করে, যা সর্বোচ্চ পারফরম্যান্স, বিদ্যুৎ সাশ্রয় ও মেমরি ব্যবহারের দিক থেকে পূর্ববর্তী সকল ইমপ্লিমেন্টেশনের তুলনায় উল্লেখযোগ্যভাবে উন্নত। এটি ব্যবহার করতে `stack` অপশনটি সরিয়ে দিন।

`stack` অপশনটি অপ্রচলিত এবং sing-box 1.17.0-এ সরানো হবে। [মাইগ্রেশন](/migration/#tun-স্ট্যাক-মাইগ্রেট-করুন-migrate-tun-stack) দেখুন।

#### 1.15.0-alpha.1

* Android-এর জন্য সম্পূর্ণ কার্যকর `auto_redirect` ইমপ্লিমেন্ট করা হয়েছে **1**
* `on_demand` এন্ডপয়েন্ট অপশন যুক্ত করা হয়েছে **2**
* ক্যাশ ফাইলে রাইট বাফারিং যুক্ত করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

গ্রাফিক্যাল ক্লায়েন্টের রুট সার্ভিস অথবা রুট শেলের মাধ্যমে Android-এ এখন `auto_redirect` সম্পূর্ণভাবে সমর্থিত।

[TUN](/configuration/inbound/tun/#auto_redirect) দেখুন।

**2**:

প্রয়োজনে এন্ডপয়েন্টের সংযোগ বিচ্ছিন্ন করা যায়।

[WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN ক্লায়েন্ট](/configuration/endpoint/openvpn-client/#on_demand) এবং [OpenConnect](/configuration/endpoint/openconnect/#on_demand) দেখুন।

**3**:

[ক্যাশ ফাইল](/configuration/experimental/cache-file/#buffer_size) দেখুন।

#### 1.14.0

1.13-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* iOS এবং tvOS ক্লায়েন্টগুলি [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793)-এ ফিরে এসেছে **1**
* OpenVPN ক্লায়েন্ট এবং সার্ভার সমর্থন যুক্ত করা হয়েছে **2**
* OpenConnect ক্লায়েন্ট সমর্থন যুক্ত করা হয়েছে **3**
* Snell প্রোটোকল সমর্থন যুক্ত করা হয়েছে **4**
* L3 ফরওয়ার্ডিং সমর্থন এবং ব্রিজ আউটবাউন্ড যুক্ত করা হয়েছে **5**
* নেটওয়ার্ক নেমস্পেস সমর্থন যুক্ত করা হয়েছে **6**
* sing-box API সার্ভিস, ড্যাশবোর্ড এবং রিমোট কন্ট্রোল চালু করা হয়েছে **7**
* `api` কমান্ড যুক্ত করা হয়েছে **8**
* USB/IP সার্ভিসসমূহ যুক্ত করা হয়েছে **9**
* Hysteria Realm সার্ভিস এবং Hysteria2 NAT ট্র্যাভার্সাল সমর্থন যুক্ত করা হয়েছে **10**
* Hysteria2-এর জন্য Chrome-এর QUIC ফিঙ্গারপ্রিন্ট অনুকরণ, BBR প্রোফাইল, হপের ব্যবধান এলোমেলোভাবে বেছে নেওয়ার সুবিধা ও gecko অবফাস্কেশন যুক্ত করা হয়েছে **11**
* `evaluate` DNS রুল অ্যাকশন, রেসপন্স ম্যাচ ফিল্ড এবং সমান্তরাল DNS রেসপন্স মূল্যায়ন যুক্ত করা হয়েছে **12**
* অভ্যন্তরীণ DNS লুকআপেও এখন `ip_version` এবং `query_type` কার্যকর হয় **13**
* অসংজ্ঞায়িত রুল সেট ম্যাচিং সিমান্টিক্স সংশোধন করা হয়েছে **14**
* অপটিমিস্টিক DNS ক্যাশ যুক্ত করা হয়েছে **15**
* DNS কোয়েরি টাইমআউট অপশন যুক্ত করা হয়েছে **16**
* mDNS DNS সার্ভার এবং `preferred_by` DNS রুল আইটেম যুক্ত করা হয়েছে **17**
* `source_mac_address` এবং `source_hostname` রুল আইটেম যুক্ত করা হয়েছে **18**
* TUN DNS মোড কাস্টমাইজ করার সুবিধা যুক্ত করা হয়েছে এবং এখন ডিফল্টভাবে ইন্টারফেসের DNS হাইজ্যাক করা হয় **19**
* নতুন UDP NAT অপশন যুক্ত করা হয়েছে **20**
* প্রি-ম্যাচের জন্য `sniff` সমর্থন যুক্ত করা হয়েছে **21**
* HTTP ক্লায়েন্ট একীভূত করা হয়েছে **22**
* HTTP/2 এবং QUIC প্যারামিটার একীভূত করা হয়েছে **23**
* ACME সমর্থনকে সার্টিফিকেট প্রোভাইডার সিস্টেমে পুনর্গঠন করা হয়েছে **24**
* Cloudflare Origin CA এবং Tailscale সার্টিফিকেট প্রোভাইডার যুক্ত করা হয়েছে **25**
* TLS স্পুফ যুক্ত করা হয়েছে **26**
* Windows এবং Apple TLS ইঞ্জিন এবং Apple HTTP ইঞ্জিন যুক্ত করা হয়েছে **27**
* Tailscale SSH সার্ভার এবং Taildrop সমর্থন যুক্ত করা হয়েছে **28**
* JSON Schema সমর্থন যুক্ত করা হয়েছে **29**
* রুল সেটে একাধিক ট্যাগ এবং `initial_path` সমর্থন যুক্ত করা হয়েছে **30**
* `package_name_regex` রাউট, DNS এবং হেডলেস রুল আইটেম যুক্ত করা হয়েছে
* `query_client_subnet` এবং `query_dnssec` DNS রুল আইটেম এবং `remove_client_subnet` DNS রুল অ্যাকশন অপশন যুক্ত করা হয়েছে
* SSH আউটবাউন্ডের জন্য সাইফার, MAC এবং কী এক্সচেঞ্জ অ্যালগরিদম অপশন যুক্ত করা হয়েছে
* cloudflared ইনবাউন্ড যুক্ত করা হয়েছে
* `include_mac_address` এবং `exclude_mac_address` TUN অপশন যুক্ত করা হয়েছে
* `handshake_timeout` TLS অপশন যুক্ত করা হয়েছে
* Tailscale-এর জন্য `listen_port`, `accept_search_domain` অপশন যুক্ত করা হয়েছে
* ফরম্যাটিংয়ের সময় কমেন্ট সংরক্ষণ করা হয়েছে
* চুক্তি অনুযায়ী [অপ্রচলিত ফিচারসমূহ](/deprecated/) অপসারণ করা হয়েছে
* Windows এবং Linux-এর জন্য [sing-box for Desktop](/clients/desktop/) চালু করা হয়েছে **31**
* iOS জেলব্রেক রিলিজ যুক্ত করা হয়েছে **32**
* Apple/Android/Desktop: JSON এডিটর কমপ্লিশন, পাওয়ার রিপোর্ট, রিপোর্ট এক্সপোর্ট এনক্রিপশন এবং আপডেটার উন্নতি যুক্ত করা হয়েছে
* Linux প্যাকেজ এবং Docker-এর জন্য beta, testing এবং oldstable রিলিজ ট্র্যাক যুক্ত করা হয়েছে **33**
* go1.24-এর সমর্থন বন্ধ করা হয়েছে **34**
* quic-go v0.61.0-এ আপডেট করা হয়েছে
* gVisor 20260727.0-এ আপডেট করা হয়েছে
* Tailscale v1.102.1-এ আপডেট করা হয়েছে
* uTLS v1.8.7-এ আপডেট করা হয়েছে
* NaiveProxy v150.0.7871.63-2-এ আপডেট করা হয়েছে

**1**:

Apple প্ল্যাটফর্মের ক্লায়েন্টগুলি একটি নতুন Apple ডেভেলপার অ্যাকাউন্টে স্থানান্তরিত হয়েছে, এবং iOS ও tvOS ক্লায়েন্টগুলি sing-box MT হিসেবে পুনরায় App Store-এ পাওয়া যাচ্ছে। পূর্ববর্তী App Store সংস্করণের (sing-box VT) ব্যবহারকারীদের নতুন অ্যাপ্লিকেশনটি ইনস্টল করতে হবে।

এনটাইটেলমেন্টের সীমাবদ্ধতার কারণে macOS App Store-এ SFM আর পাওয়া যায় না। এর পরিবর্তে [স্ট্যান্ডঅ্যালোন সংস্করণ](/clients/apple/#ডাউনলোড-macos-স্ট্যান্ডঅ্যালোন-সংস্করণ-download-macos-standalone-version) ব্যবহার করুন। আগের অ্যাপ্লিকেশন থেকে প্রোফাইল ও সেটিংস স্বয়ংক্রিয়ভাবে স্থানান্তরিত হয় না। [মাইগ্রেশন](/migration/#macos-স্ট্যান্ডঅ্যালোন-ক্লায়েন্টের-ডেটা-মাইগ্রেট-করুন-migrate-the-macos-standalone-client-data) দেখুন।

**2**:

নতুন [OpenVPN ক্লায়েন্ট](/configuration/endpoint/openvpn-client/) এবং [OpenVPN সার্ভার](/configuration/endpoint/openvpn-server/) এন্ডপয়েন্টগুলি স্ট্যান্ডার্ড OpenVPN ক্লায়েন্ট এবং সার্ভারের সাথে সামঞ্জস্যপূর্ণ, যার মধ্যে স্ট্যাটিক-কী মোড, লিগ্যাসি সাইফার ও ডাইজেস্ট, OpenVPN-সামঞ্জস্যপূর্ণ সার্টিফিকেট যাচাইকরণ, এবং টানেল অ্যাড্রেসিং, MSS গণনা, রিপ্লে উইন্ডো, টাইমার ও TLS রিনেগোসিয়েশনের অপশন অন্তর্ভুক্ত রয়েছে। নতুন [OpenVPN DNS সার্ভার](/configuration/dns/server/openvpn/) OpenVPN সার্ভার কর্তৃক পুশ করা DNS অপশন ব্যবহার করে। sing-box গ্রাফিক্যাল ক্লায়েন্ট এবং [ড্যাশবোর্ডের](https://github.com/SagerNet/sing-box-dashboard) মাধ্যমে ইন্টারেক্টিভ ক্লায়েন্ট প্রমাণীকরণ উপলব্ধ।

**3**:

নতুন [OpenConnect ক্লায়েন্ট](/configuration/endpoint/openconnect/) এন্ডপয়েন্টটি Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure, এবং Juniper Network Connect VPN সার্ভার সমর্থন করে, যার সাথে রয়েছে AnyConnect-এর জন্য SSO (সিঙ্গেল সাইন-অন), বিদ্যমান প্রমাণীকরণ সেশন, OIDC Bearer প্রমাণীকরণ, AnyConnect কম্প্রেশন, এবং [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check)-এর মাধ্যমে Fortinet হোস্ট চেক। নতুন [OpenConnect DNS সার্ভার](/configuration/dns/server/openconnect/) পুশ করা স্প্লিট-DNS রিজলভার ব্যবহার করে। sing-box গ্রাফিক্যাল ক্লায়েন্ট এবং [ড্যাশবোর্ডের](https://github.com/SagerNet/sing-box-dashboard) মাধ্যমে ইন্টারেক্টিভ প্রমাণীকরণ উপলব্ধ।

**4**:

Surge-এর ধারণা, সোর্স কোড প্রকাশ না করলে এবং ব্যবহার সীমিত থাকলে [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)-কে আড়ালে রাখা যাবে। তবে 2026 সালে তা আর সম্ভব নয়। Snell-এ এখনও এমন কিছু সুবিধা রয়েছে যা অন্যান্য র‍্যান্ডম-ট্র্যাফিক প্রোটোকলে নেই, যেমন সম্পূর্ণ TCP সিমান্টিক্সসহ মাল্টিপ্লেক্সিং ও ট্র্যাফিকের বৈশিষ্ট্যে বৈচিত্র্য। তাই নতুন করে একই জিনিস উদ্ভাবনের বদলে আমরা [এটি Go-তে ইমপ্লিমেন্ট করেছি](https://github.com/SagerNet/sing-snell)। এতে v5 QUIC প্রক্সি ছাড়া সব ফিচারই রয়েছে। আচরণ যথাসম্ভব অফিসিয়াল ইমপ্লিমেন্টেশনের সাথে সামঞ্জস্যপূর্ণ এবং পারফরম্যান্স অন্তত তার সমতুল্য।

[Snell ইনবাউন্ড](/configuration/inbound/snell/) এবং [Snell আউটবাউন্ড](/configuration/outbound/snell/) দেখুন।

**5**:

sing-box 1.13.0-এ প্রবর্তিত ICMP প্রক্সি সমর্থনের ওপর ভিত্তি করে, L3 ইনবাউন্ড (TUN, WireGuard, এবং Tailscale) থেকে আসা TCP এবং UDP ট্র্যাফিক এখন L3 থেকে L4 অনুবাদ ছাড়াই সরাসরি L3 স্তরে WireGuard এবং Tailscale এন্ডপয়েন্টে ফরওয়ার্ড করা যায়।

নতুন [`bridge`](/configuration/outbound/bridge/) আউটবাউন্ডটি হলো `direct`-এর L3 সমতুল্য: এটি TUN বা অন্যান্য L3 এন্ডপয়েন্ট থেকে আসা L3 ট্র্যাফিক (TCP, UDP এবং ICMP) সরাসরি একটি নেটওয়ার্ক ইন্টারফেসের বাইরে ফরওয়ার্ড করে। এর জন্য বিশেষাধিকার প্রয়োজন এবং এটি Linux, macOS, Windows (WinDivert-এর মাধ্যমে), রুট করা Android, এবং জেলব্রেক করা iOS-এ সমর্থিত। এটি [`preferred_by`](/configuration/route/rule/#preferred_by) রাউট রুল আইটেমের সাথেও কাজ করে।

[প্রি-ম্যাচ](/configuration/shared/pre-match/) দেখুন।

**6**:

নতুন [`network_namespaces`](/configuration/network-namespace/) অপশনটি ইনবাউন্ড ও আউটবাউন্ডের জন্য Linux নেটওয়ার্ক নেমস্পেস সংজ্ঞায়িত করে, যা নতুন tun [`netns`](/configuration/inbound/tun/#netns) ফিল্ড এবং বিদ্যমান [লিসেন](/configuration/shared/listen/#netns) ও [ডায়াল](/configuration/shared/dial/#netns) `netns` ফিল্ড থেকে ট্যাগের মাধ্যমে রেফারেন্স করা হয়।

[`unshare`](/configuration/network-namespace/unshare/) ধরনটি রুট বিশেষাধিকার ছাড়াই স্টার্টআপের সময় নেমস্পেস তৈরি করে: একটি রুটলেস sing-box একটি নেমস্পেসের ভেতরে tun (`auto_route` এবং `auto_redirect`-সহ) প্রদান করতে পারে, যেখানে `nsenter` দিয়ে প্রবেশ করা যায়।

**7**:

নতুন [sing-box API সার্ভিস](/configuration/service/api/) হলো চলমান sing-box ইনস্ট্যান্স পর্যবেক্ষণ ও নিয়ন্ত্রণের জন্য একটি gRPC সার্ভার, যা গ্রাফিক্যাল ক্লায়েন্টগুলি স্থানীয়ভাবে যে ইন্টারফেস ব্যবহার করে ঠিক সেটিই উন্মুক্ত করে: সার্ভিস স্ট্যাটাস, লগ, আউটবাউন্ড গ্রুপ (সিলেকশন এবং URL টেস্ট), Clash মোড, কানেকশন ট্র্যাকিং, এবং নেটওয়ার্ক কোয়ালিটি টেস্ট, STUN টেস্ট ও Tailscale অপারেশনের মতো টুল। এটি [`dashboard`](/configuration/service/api/#dashboard) অপশনের মাধ্যমে সরাসরি এর লিসেনারে [sing-box-dashboard](/configuration/service/api/#dashboard) ডাউনলোড, আপডেট ও পরিবেশন করতে পারে।

গ্রাফিক্যাল ক্লায়েন্ট থেকে API সার্ভিস চালানো রিমোট sing-box ইনস্ট্যান্স নিয়ন্ত্রণ করা যায়। [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) হল API সার্ভিসের জন্য নতুন ওয়েব ক্লায়েন্ট। এতে গ্রাফিক্যাল ক্লায়েন্টের প্রায় সব সুবিধাই পাওয়া যায়। <http://sing-box-dashboard.sagernet.org> ঠিকানায় একটি পাবলিক ইনস্ট্যান্স পাওয়া যায় (শর্টকাট: dash.sing-box.app)।

**8**:

নতুন `sing-box api` কমান্ডটি হলো [API সার্ভিসের](/configuration/service/api/) জন্য একটি CLI ক্লায়েন্ট, যা গ্রাফিক্যাল ক্লায়েন্ট এবং ড্যাশবোর্ডে উপলব্ধ একই অপারেশনগুলি প্রদান করে।

**9**:

নতুন [USB/IP সার্ভার](/configuration/service/usbip-server/) ও [USB/IP ক্লায়েন্ট](/configuration/service/usbip-client/) সার্ভিসের মাধ্যমে [USB/IP](https://usbip.sourceforge.net/) প্রোটোকল ব্যবহার করে USB ডিভাইস এক্সপোর্ট ও ইমপোর্ট করা যায়। এগুলি [sing-usbip](https://github.com/SagerNet/sing-usbip)-এর ওপর তৈরি, যাতে স্ট্যান্ডার্ড USB/IP-এর সাথে সামঞ্জস্য বজায় রেখে হটপ্লাগের সুবিধা যোগ করা হয়েছে। Linux, Windows ও macOS-এ কনফিগারেশনে বেছে নেওয়া স্থানীয় ডিভাইস এক্সপোর্ট করতে (`provider: default`) CLI ব্যবহার করা হয় এবং এর জন্য বাড়তি বিশেষাধিকার প্রয়োজন (macOS-এ CGO বিল্ডও প্রয়োজন এবং System Integrity Protection বন্ধ রাখতে হয়)। `provider: dynamic` ব্যবহার করলে গ্রাফিক্যাল ক্লায়েন্ট বা [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) থেকে API সার্ভিসের মাধ্যমে রানটাইমে ডিভাইস সরবরাহ করা হয়।

**10**:

নতুন [Hysteria Realm সার্ভিস](/configuration/service/hysteria-realm/) হলো Hysteria2 NAT ট্র্যাভার্সালের জন্য একটি রঁদেভু সার্ভিস। NAT-এর পেছনে থাকা Hysteria2 সার্ভারগুলি নতুন [`realm`](/configuration/inbound/hysteria2/#realm) ইনবাউন্ড ফিল্ডের মাধ্যমে realm-এ নিবন্ধন করে, এবং ক্লায়েন্টগুলি নতুন [`realm`](/configuration/outbound/hysteria2/#realm) আউটবাউন্ড ফিল্ডের মাধ্যমে realm হয়ে সেগুলির সাথে সংযুক্ত হয়। [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) realm কানেকশনগুলিকে একটি একক IP সংস্করণে সীমাবদ্ধ করে, এবং [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) UPnP বা NAT-PMP-এর মাধ্যমে স্থানীয় গেটওয়েতে একটি UDP পোর্ট ম্যাপিং বজায় রাখে।

**11**:

Hysteria2 ক্লায়েন্টের সংযোগে এখন ডিফল্টভাবে Chrome-এর QUIC হ্যান্ডশেক অনুকরণ করা হয়। ফলে হ্যান্ডশেক ফিঙ্গারপ্রিন্টিং দিয়ে ট্র্যাফিক শনাক্ত করা কঠিন হয়। Chrome-এ Ed25519 সমর্থনের কথা ঘোষণা করা হয় না বলে Ed25519 সার্টিফিকেট ব্যবহারকারী সার্ভারের সাথে হ্যান্ডশেক ব্যর্থ হবে। [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) দেখুন।

এছাড়াও [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max), এবং `salamander`-এর পাশাপাশি একটি নতুন QUIC ট্র্যাফিক অবফাস্কেশন ধরন হিসেবে `gecko` যুক্ত করা হয়েছে, যাতে কনফিগারযোগ্য [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) এবং [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) রয়েছে।

**12**:

রেসপন্স ম্যাচ ফিল্ডগুলি ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), এবং [`response_extra`](/configuration/dns/rule/#response_extra)) মূল্যায়িত DNS রেসপন্সের সাথে ম্যাচ করে। এগুলি নতুন [`match_response`](/configuration/dns/rule/#match_response) ফিল্ড দ্বারা নিয়ন্ত্রিত এবং পূর্ববর্তী একটি [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS রুল অ্যাকশন দ্বারা পূরণ হয়। মূল্যায়িত রেসপন্সটি সরাসরি একটি [`respond`](/configuration/dns/rule_action/#respond) অ্যাকশনের মাধ্যমেও ফেরত দেওয়া যেতে পারে।

`evaluate` প্রতিটি রেসপন্সে একটি `tag` নির্ধারণ করতে পারে, যার ফলে একাধিক মূল্যায়িত রেসপন্স একসাথে থাকতে পারে এবং ট্যাগযুক্ত `match_response` রুলের মাধ্যমে নির্বাচিত হতে পারে। নতুন [`race`](/configuration/dns/rule_action/#race) ফিল্ডটি রেসপন্স-নির্ভর রুলগুলিকে সমান্তরালভাবে প্রতিযোগিতা করার সুযোগ দেয়, যেখানে প্রথম ম্যাচ করা রুলটি কার্যকর হয় এবং বাকি কোয়েরিগুলি বাতিল হয়ে যায়। `speculative` অপশনটি রেস রুলগুলি অপেক্ষমাণ থাকা অবস্থাতেই `evaluate` এবং `route` কোয়েরি শুরু করতে পারে।

এর ফলে DNS রুলে লিগ্যাসি অ্যাড্রেস ফিল্টার ফিল্ডগুলি (`match_response` ছাড়া `ip_cidr`, `ip_is_private`), লিগ্যাসি `strategy` DNS রুল অ্যাকশন অপশন, এবং লিগ্যাসি `rule_set_ip_cidr_accept_empty` DNS রুল আইটেম অপ্রচলিত হলো। তিনটিই sing-box 1.16.0-এ সরানো হবে। [মাইগ্রেশন](/migration/#অ্যাড্রেস-ফিল্টার-ফিল্ডগুলি-রেসপন্স-ম্যাচিংয়ে-মাইগ্রেট-করুন-migrate-address-filter-fields-to-response-matching) দেখুন।

**13**:

DNS রুলে `ip_version` এবং `query_type`, পাশাপাশি রেফারেন্স করা রুল সেটে `query_type`, এখন প্রতিটি DNS রুল মূল্যায়নে কার্যকর হয়, যার মধ্যে নির্দিষ্ট কোনো DNS সার্ভারকে লক্ষ্য না করা অভ্যন্তরীণ ডোমেইন রিজলিউশন থেকে ম্যাচ হওয়া রুলগুলিও অন্তর্ভুক্ত (উদাহরণস্বরূপ `server` সেট না করা `resolve` রাউট রুল অ্যাকশন)। একই DNS কনফিগারেশনে এই ফিল্ডগুলিকে **12**-এ অপ্রচলিত ঘোষিত কোনো লিগ্যাসি DNS ফিল্ডের সাথে একত্রে ব্যবহার করা এখন আর সমর্থিত নয় এবং শুরু হওয়ার সময় প্রত্যাখ্যান করা হয়। [মাইগ্রেশন](/migration/#dns-রুলে-ip_version-ও-query_type-এর-আচরণে-পরিবর্তন-ip_version-and-query_type-behavior-changes-in-dns-rules) দেখুন।

**14**:

রুল সেট ম্যাচিংকে সবসময় একীভূত ম্যাচিং হিসেবে বর্ণনা করা হয়েছে। অর্থাৎ রুল সেটের রুলগুলির ফিল্ড যে রুল থেকে রুল সেটটি উল্লেখ করা হয়েছে, তার সাথে একীভূত বলে ধরা হয়। তবে এই ব্যাখ্যা সহজবোধ্য হয় শুধু তখনই যখন রুল সেটে `invert` ছাড়া একটিমাত্র `default` রুল থাকে। একীভূত ম্যাচিং এখন এই ক্ষেত্রেই সীমিত। অন্য যেকোনও রুল সেটকে `other field` হিসেবে মেলানো হয়। তার যেকোনও একটি রুল নিজে থেকেই মিললে সেটিও মিলে যায়। সংশোধিত ক্ষেত্রগুলিতে আগের আচরণ কার্যত অনির্দিষ্ট, প্রত্যাশার বিপরীত ও দুর্বোধ্য ছিল। তাই আমরা এটিকে সামঞ্জস্য নষ্ট করে এমন পরিবর্তন বলে গণ্য করি না। ব্যতিক্রম শুধু সেই কনফিগারেশনগুলি, যেগুলি কেন কাজ করত তা যাঁরা লিখেছিলেন তাঁরাও জানতেন না।

**15**:

অপটিমিস্টিক DNS ক্যাশ মেয়াদোত্তীর্ণ ক্যাশড রেসপন্স তাৎক্ষণিকভাবে ফেরত দেয় এবং ব্যাকগ্রাউন্ডে সেটি রিফ্রেশ করে, যা পুনরাবৃত্ত কোয়েরিগুলির টেইল ল্যাটেন্সি কমায়। এটি DNS অপশনে [`optimistic`](/configuration/dns/#optimistic)-এর মাধ্যমে সক্রিয় করা হয়, এবং নতুন [`store_dns`](/configuration/experimental/cache-file/#store_dns) ক্যাশ ফাইল অপশনের মাধ্যমে রিস্টার্টের পরও সংরক্ষণ করা যায়। DNS রুল অ্যাকশন এবং `resolve` রাউট রুল অ্যাকশনে প্রতি-কোয়েরি [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ফিল্ডও উপলব্ধ রয়েছে।

এর ফলে `independent_cache` DNS অপশন এবং `store_rdrc` ক্যাশ ফাইল অপশন (যার পরিবর্তে `store_dns` এসেছে) অপ্রচলিত হলো। উভয়ই sing-box 1.16.0-এ সরানো হবে। [মাইগ্রেশন](/migration/#স্বতন্ত্র-dns-ক্যাশ-মাইগ্রেট-করুন-migrate-independent-dns-cache) দেখুন।

**16**:

[`dns.timeout`](/configuration/dns/#timeout) যুক্ত করা হয়েছে, যার সাথে রয়েছে [DNS রুল অ্যাকশন](/configuration/dns/rule_action/#timeout) এবং [`resolve` রাউট রুল অ্যাকশন](/configuration/route/rule_action/#timeout)-এর মাধ্যমে প্রতি-কোয়েরি ওভাররাইড, এবং [`domain_resolver`](/configuration/shared/dial/#domain_resolver)-এ একটি `timeout` ফিল্ড।

**17**:

নতুন [mDNS DNS সার্ভার](/configuration/dns/server/mdns/) স্থানীয় নেটওয়ার্কে মাল্টিকাস্টের মাধ্যমে কোয়েরি পাঠায়। ডিফল্ট [লোকাল DNS সার্ভার](/configuration/dns/server/local/) `*.local.` এবং IPv4/IPv6 লিংক-লোকাল রিভার্স জোনও রিজলভ করে, এবং নতুন [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) অপশনটি [নেইবার রিজলভার](/configuration/shared/neighbor/) থেকে একক-লেবেল হোস্টগুলির উত্তর দেয়।

নতুন [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS রুল আইটেমটি সেই ডোমেইনগুলির সাথে ম্যাচ করে যেগুলিকে তালিকাভুক্ত DNS সার্ভারগুলি তাদের পছন্দের নাম হিসেবে বিবেচনা করে। সমর্থিত সার্ভার ধরনগুলি হলো `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect`, এবং `resolved`।

**18**:

[নেইবার রিজলিউশনের](/configuration/shared/neighbor/) মাধ্যমে MAC অ্যাড্রেস ও হোস্টনেম অনুযায়ী LAN ডিভাইস মেলানোর জন্য নতুন রুল আইটেম। Linux ও macOS এবং Android ও macOS-এর গ্রাফিক্যাল ক্লায়েন্টে সমর্থিত।

[রাউট রুল](/configuration/route/rule/#source_mac_address) এবং [DNS রুল](/configuration/dns/rule/#source_mac_address) দেখুন।

**19**:

TUN ইনবাউন্ডে [`dns_mode`](/configuration/inbound/tun/#dns_mode) এবং [`dns_address`](/configuration/inbound/tun/#dns_address) যুক্ত করা হয়েছে। ডিফল্ট `hijack` মোড এখন প্ল্যাটফর্মের নেটিভ ইন্টারফেস DNS সেট করে (Linux-এ `systemd-resolved`, Windows ও Apple-এ প্রতি-ইন্টারফেস DNS) এবং প্ল্যাটফর্ম-স্তরের DNS হাইজ্যাকিং ইনস্টল করে (Linux-এ একটি `iproute2` রুল, `auto_redirect` সক্রিয় থাকলে nftables DNAT, Windows-এ `strict_route` সক্রিয় থাকলে WFP ফিল্টার)।

**20**:

নতুন [UDP NAT](/configuration/shared/udp-nat/) ফিল্ডগুলি—[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) এবং [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max)—TUN ও TProxy ইনবাউন্ড এবং WireGuard এন্ডপয়েন্টের জন্য NAT ম্যাপিং ও ফিল্টারিং আচরণ এবং সর্বাধিক UDP NAT সেশনের সংখ্যা কনফিগার করে।

**21**:

`sniff` অ্যাকশন এখন UDP কানেকশনের প্রি-ম্যাচেও কাজ করে।

[প্রি-ম্যাচ](/configuration/shared/pre-match/#sniff) দেখুন।

**22**:

নতুন টপ-লেভেল [`http_clients`](/configuration/shared/http-client/) অপশনটি পুনর্ব্যবহারযোগ্য HTTP ক্লায়েন্ট (ইঞ্জিন, সংস্করণ, ডায়ালার, TLS, HTTP/2 এবং QUIC প্যারামিটার) সংজ্ঞায়িত করে। যে কম্পোনেন্টগুলি আউটবাউন্ড HTTP অনুরোধ পাঠায়—রিমোট রুল সেট, ACME ও Cloudflare Origin CA সার্টিফিকেট প্রোভাইডার, এবং DERP `verify_client_url`—সেগুলি এখন প্রতিটি কম্পোনেন্টে পূর্বে ইনলাইন করা ডায়াল ও TLS ফিল্ডগুলির পরিবর্তে একটি ইনলাইন HTTP ক্লায়েন্ট অবজেক্ট অথবা `http_clients` এন্ট্রির ট্যাগ গ্রহণ করে।

[`route.default_http_client`](/configuration/route/#default_http_client) রিমোট রুল সেটের জন্য ডিফল্ট ক্লায়েন্ট নির্বাচন করে। লিগ্যাসি ফলব্যাক (`http_clients` সম্পূর্ণ খালি থাকলে ডিফল্ট আউটবাউন্ড ব্যবহার করা) অপ্রচলিত এবং লিগ্যাসি `download_detour` রিমোট রুল সেট অপশনের সাথে sing-box 1.16.0-এ সরানো হবে।

**23**:

[HTTP/2](/configuration/shared/http2/) এবং [QUIC](/configuration/shared/quic/) প্যারামিটারগুলি এখন QUIC-ভিত্তিক আউটবাউন্ড ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) এবং HTTP/2 বা HTTP/3 চালানো HTTP ক্লায়েন্টগুলির মধ্যে শেয়ার করা হয়।

এর ফলে Hysteria v1 টিউনিং ফিল্ডগুলি—`recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` এবং `disable_mtu_discovery`—অপ্রচলিত হলো। এগুলি sing-box 1.16.0-এ সরানো হবে।

**24**:

TLS-এ ইনলাইন ACME অপশনগুলি অপ্রচলিত এবং সেগুলির পরিবর্তে [সার্টিফিকেট প্রোভাইডার](/configuration/shared/certificate-provider/) সিস্টেম যুক্ত হয়েছে, যা নতুন [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS ফিল্ডের মাধ্যমে রেফারেন্স করা হয়। [ACME](/configuration/shared/certificate-provider/acme/) প্রোভাইডারে `account_key`, `key_type`, `profile` (IP অ্যাড্রেস সার্টিফিকেটসহ) এবং `http_client` অপশন যুক্ত হয়েছে, এবং [DNS-01 চ্যালেঞ্জ](/configuration/shared/dns01_challenge/) প্রোভাইডারগুলিতে `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` এবং `override_domain` অপশন যুক্ত হয়েছে। [মাইগ্রেশন](/migration/#ইনলাইন-acme-সার্টিফিকেট-প্রোভাইডারে-মাইগ্রেট-করুন-migrate-inline-acme-to-certificate-provider) দেখুন।

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) এবং [Tailscale](/configuration/shared/certificate-provider/tailscale/) দেখুন।

**26**:

আউটবাউন্ড TLS [`spoof`](/configuration/shared/tls/#spoof) এবং [`spoof_method`](/configuration/shared/tls/#spoof_method) ফিল্ড, এবং [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) রাউট রুল অ্যাকশন ফিল্ড যুক্ত করা হয়েছে। সক্রিয় থাকলে, SNI-ফিল্টারিং মিডলবক্সগুলিকে বিভ্রান্ত করতে আসল হ্যান্ডশেকের আগে একটি হোয়াইটলিস্টেড SNI বহনকারী জাল ClientHello পাঠানো হয়। Linux ও macOS-এ `CAP_NET_RAW` + `CAP_NET_ADMIN` অথবা রুট, এবং Windows-এ অ্যাডমিনিস্ট্রেটর বিশেষাধিকার প্রয়োজন (ARM64 সমর্থিত নয়)।

**27**:

আউটবাউন্ড TLS [`engine`](/configuration/shared/tls/#engine)-এর জন্য নতুন `windows` মানটি Windows বিল্ড 17763 বা পরবর্তীতে SSPI-এর মাধ্যমে Schannel দিয়ে TLS হ্যান্ডশেক রাউট করে।

আউটবাউন্ড TLS `engine`-এর জন্য নতুন `apple` মানটি `Network.framework`-এর মাধ্যমে TLS হ্যান্ডশেক রাউট করে, এবং নতুন `apple` [HTTP ক্লায়েন্ট `engine`](/configuration/shared/http-client/#engine) `NSURLSession`-এর মাধ্যমে HTTP অনুরোধ রাউট করে।

**28**:

নতুন [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ফিল্ডটি tailnet পোর্ট 22-এ একটি Tailscale SSH সার্ভার চালায়, যার অ্যাক্সেস Tailscale অ্যাডমিন কনসোলে থাকা SSH ACL দ্বারা নিয়ন্ত্রিত হয়।

[Tailscale](/configuration/endpoint/tailscale/) এন্ডপয়েন্টগুলি এখন [Taildrop](https://tailscale.com/kb/1106/taildrop)-ও সমর্থন করে। প্রাপ্ত ফাইলগুলি [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) দ্বারা কনফিগার করা ডিরেক্টরিতে সংরক্ষিত হয়। গ্রাফিক্যাল ক্লায়েন্ট, ড্যাশবোর্ড অথবা `sing-box api` কমান্ডের মাধ্যমে ফাইল পাঠানো ও পরিচালনা করা যায়।

**29**:

sing-box এখন এর কনফিগারেশনের জন্য একটি [JSON Schema](/configuration/schema/) প্রদান করে, যা সামঞ্জস্যপূর্ণ এডিটরগুলিতে কমপ্লিশন এবং বৈধতা যাচাইকরণ সক্ষম করে। ডকুমেন্টেশনের সাথে প্রকাশিত স্কিমাটি নতুন টপ-লেভেল `$schema` ফিল্ড দিয়ে নির্বাচন করা যায়, অন্যদিকে নতুন `sing-box schema` কমান্ডটি বর্তমান বাইনারি এবং এর বিল্ড ট্যাগগুলির সাথে মানানসই একটি স্কিমা তৈরি করে।

**30**:

রুল সেট [`tag`](/configuration/rule-set/#tag) ফিল্ডটি এখন একসাথে অন্যান্য অপশন শেয়ার করা একাধিক রুল সেট সংজ্ঞায়িত করতে ট্যাগের একটি তালিকা গ্রহণ করে, যেখানে `path` বা `url`-এর `{tag}` প্লেসহোল্ডার প্রতিটি ট্যাগ দ্বারা প্রতিস্থাপিত হয়। নতুন [`initial_path`](/configuration/rule-set/#initial_path) অপশনটি রিমোট রুল সেটের জন্য প্রাথমিক বিষয়বস্তু প্রদান করে।

**31**:

নতুন [sing-box for Desktop](/clients/desktop/) ক্লায়েন্টটি অন্যান্য স্ট্যান্ডার্ড sing-box গ্রাফিক্যাল ক্লায়েন্টের সমতুল্য অভিজ্ঞতা প্রদান করে, Windows 10+ (x64 / x86 / arm64) এবং Linux (x64 / arm64 / armv7l)-এর জন্য উপলব্ধ, এবং [GitHub Releases](https://github.com/SagerNet/sing-box/releases) থেকে বিতরণ করা হয়।

**32**:

iOS [sing-box for Apple](/clients/apple/) ক্লায়েন্টের একটি নতুন জেলব্রেক বিল্ড উপলব্ধ হয়েছে, যা রুটলেস iOS 15.0+-এর জন্য [GitHub Releases](https://github.com/SagerNet/sing-box/releases) থেকে `.deb` হিসেবে বিতরণ করা হয় (`SFI-iphoneos-arm64.deb`)। App Store এবং TestFlight বিল্ডের বিপরীতে, এটি ডিভাইসে একটি [Tailscale SSH সার্ভার](/configuration/endpoint/tailscale/#ssh_server) চালাতে পারে এবং রাউট ও DNS রুলে [প্রসেস ম্যাচিং](/configuration/route/rule/#process_name) সমর্থন করে।

**33**:

Linux প্যাকেজ এবং Docker ইমেজগুলি এখন চারটি ট্র্যাকে প্রকাশিত হয়: `sing-box` / `latest` (স্টেবল রিলিজ), `sing-box-beta` / `latest-beta` (স্টেবল প্রি-রিলিজ), `sing-box-testing` / `latest-testing` (টেস্টিং ব্রাঞ্চ), এবং `sing-box-oldstable` / `latest-oldstable` (পূর্ববর্তী স্টেবল ব্রাঞ্চ)।

**34**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.14.0 কম্পাইল করতে কমপক্ষে Go 1.25 প্রয়োজন।

#### 1.14.0-rc.5

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.21

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-rc.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.20

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-rc.2

* Apple প্ল্যাটফর্মের ক্লায়েন্টগুলি নতুন Apple ডেভেলপার অ্যাকাউন্টে স্থানান্তর করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

macOS-এর স্ট্যান্ডঅ্যালোন ক্লায়েন্টে আগের প্রোফাইল ও সেটিংস স্বয়ংক্রিয়ভাবে আসে না। [মাইগ্রেশন](/migration/#macos-স্ট্যান্ডঅ্যালোন-ক্লায়েন্টের-ডেটা-মাইগ্রেট-করুন-migrate-the-macos-standalone-client-data) দেখুন।

#### 1.14.0-rc.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.19

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-beta.16

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-beta.15

* `api` কমান্ড যুক্ত করা হয়েছে **1**
* Taildrop সমর্থন যুক্ত করা হয়েছে **2**
* Tailscale এন্ডপয়েন্টে `listen_port` অপশন যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন `sing-box api` কমান্ডটি হলো [API সার্ভিসের](/configuration/service/api/) জন্য একটি CLI ক্লায়েন্ট, যা গ্রাফিক্যাল ক্লায়েন্ট এবং ড্যাশবোর্ডে উপলব্ধ একই অপারেশনগুলি প্রদান করে।

**2**:

[Tailscale](/configuration/endpoint/tailscale/) এন্ডপয়েন্টে এখন Tailscale-এর ফাইল শেয়ারিং ফিচার [Taildrop](https://tailscale.com/kb/1106/taildrop) সমর্থিত। প্রাপ্ত ফাইলগুলি নতুন [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) অপশনে নির্ধারিত ডিরেক্টরিতে (ডিফল্টভাবে `Taildrop`) সংরক্ষিত হয়। গ্রাফিক্যাল ক্লায়েন্ট, ড্যাশবোর্ড বা নতুন `sing-box api` কমান্ডের মাধ্যমে ফাইল পাঠানো ও পরিচালনা করা যায়।

#### 1.14.0-beta.14

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.18

* naiveproxy v150.0.7871.63-1-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-beta.10

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-beta.7

* Hysteria2-এ Chrome-এর QUIC ফিঙ্গারপ্রিন্ট অনুকরণের সুবিধা যুক্ত করা হয়েছে **1**
* quic-go v0.61.0-এ আপডেট করা হয়েছে
* tailscale v1.102.1-এ আপডেট করা হয়েছে
* gvisor 20260727.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Hysteria2 ক্লায়েন্টের সংযোগে এখন ডিফল্টভাবে Chrome-এর QUIC হ্যান্ডশেক অনুকরণ করা হয়। ফলে হ্যান্ডশেক ফিঙ্গারপ্রিন্টিং দিয়ে ট্র্যাফিক শনাক্ত করা কঠিন হয়। Chrome-এ Ed25519 সমর্থনের কথা ঘোষণা করা হয় না বলে Ed25519 সার্টিফিকেট ব্যবহারকারী সার্ভারের সাথে হ্যান্ডশেক ব্যর্থ হবে। [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) দেখুন।

#### 1.14.0-beta.5

* এখন ডিফল্টভাবে AnyTLS অনুরোধ থেকে ক্লায়েন্টের মেটাডেটা বাদ দেওয়া হয় **1**
* naiveproxy v150.0.7871.63-1-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

আমরা দেখেছি যে AnyTLS ক্লায়েন্ট থেকে এমন মেটাডেটা আপলোড করা হয় যা **ওপেন সোর্স সার্ভারে ব্যবহৃত হয় না**। কিছু সরবরাহকারী এই তথ্য দিয়ে ব্যবহারকারীদের প্রোফাইল তৈরি করছেন ও তাঁদের প্রতি বৈষম্যমূলক আচরণ করছেন বলে খবর পাওয়া গেছে। আমরা এখন ডিফল্টভাবে এটি খালি রাখি। আপনি চাইলে এটি কাস্টমাইজ করতে পারেন। [AnyTLS ক্লায়েন্টের মেটাডেটা](/manual/misc/anytls-client-metadata/) দেখুন।

#### 1.13.16

* এখন ডিফল্টভাবে AnyTLS অনুরোধ থেকে ক্লায়েন্টের মেটাডেটা বাদ দেওয়া হয় **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

আমরা দেখেছি যে AnyTLS ক্লায়েন্ট থেকে এমন মেটাডেটা আপলোড করা হয় যা **ওপেন সোর্স সার্ভারে ব্যবহৃত হয় না**। কিছু সরবরাহকারী এই তথ্য দিয়ে ব্যবহারকারীদের প্রোফাইল তৈরি করছেন ও তাঁদের প্রতি বৈষম্যমূলক আচরণ করছেন বলে খবর পাওয়া গেছে। আমরা এখন ডিফল্টভাবে এটি খালি রাখি। আপনি চাইলে এটি কাস্টমাইজ করতে পারেন। [AnyTLS ক্লায়েন্টের মেটাডেটা](/manual/misc/anytls-client-metadata/) দেখুন।

#### 1.14.0-beta.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.15

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

sing-box-এর কনফিগারেশনের জন্য এখন JSON Schema পাওয়া যায়, ফলে সামঞ্জস্যপূর্ণ এডিটরে স্বয়ংক্রিয়ভাবে লেখা সম্পূর্ণ করা ও কনফিগারেশনের বৈধতা পরীক্ষা করা যায়। নতুন টপ-লেভেল `$schema` ফিল্ড দিয়ে ডকুমেন্টেশনের সাথে প্রকাশিত স্কিমা বেছে নেওয়া যায়। নতুন `sing-box schema` কমান্ড দিয়ে বর্তমান বাইনারি ও তার বিল্ড ট্যাগগুলির উপযোগী স্কিমা তৈরি করা যায়।

এছাড়াও আমরা macOS, Android, Windows ও Linux-এর গ্রাফিক্যাল ক্লায়েন্টে JSON এডিটর ব্যবহারের অভিজ্ঞতা উন্নত করেছি এবং স্কিমা অনুযায়ী লেখা সম্পূর্ণ করার সুবিধা যোগ করেছি।

#### 1.14.0-beta.1

* অসংজ্ঞায়িত রুল সেট ম্যাচিং সিমান্টিক্স সংশোধন করা হয়েছে **1**
* সমান্তরালে DNS রেসপন্স মূল্যায়নের সুবিধা যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

রুল সেট ম্যাচিংকে সবসময় একীভূত ম্যাচিং হিসেবে বর্ণনা করা হয়েছে। অর্থাৎ রুল সেটের রুলগুলির ফিল্ড যে রুল থেকে রুল সেটটি উল্লেখ করা হয়েছে, তার সাথে একীভূত বলে ধরা হয়। তবে এই ব্যাখ্যা সহজবোধ্য হয় শুধু তখনই যখন রুল সেটে `invert` ছাড়া একটিমাত্র `default` রুল থাকে। একীভূত ম্যাচিং এখন এই ক্ষেত্রেই সীমিত। অন্য যেকোনও রুল সেটকে `other field` হিসেবে মেলানো হয়। তার যেকোনও একটি রুল নিজে থেকেই মিললে সেটিও মিলে যায়। সংশোধিত ক্ষেত্রগুলিতে আগের আচরণ কার্যত অনির্দিষ্ট, প্রত্যাশার বিপরীত ও দুর্বোধ্য ছিল। তাই আমরা এটিকে সামঞ্জস্য নষ্ট করে এমন পরিবর্তন বলে গণ্য করি না। ব্যতিক্রম শুধু সেই কনফিগারেশনগুলি, যেগুলি কেন কাজ করত তা যাঁরা লিখেছিলেন তাঁরাও জানতেন না।

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) অ্যাকশন দিয়ে এখন প্রতিটি রেসপন্সে একটি `tag` দেওয়া যায়। ফলে একাধিক মূল্যায়িত রেসপন্স একসাথে রেখে ট্যাগযুক্ত [`match_response`](/configuration/dns/rule/#match_response) রুল দিয়ে বেছে নেওয়া যায়। নতুন [`race`](/configuration/dns/rule_action/#race) ফিল্ড দিয়ে রেসপন্সের ওপর নির্ভরশীল রুলগুলির মধ্যে সমান্তরালে প্রতিযোগিতা করানো যায়। প্রথম যে রুলটি মেলে সেটিই কার্যকর হয় এবং বাকি কোয়েরিগুলি বাতিল হয়। প্রতিযোগিতার ফল আসার আগেই নতুন `speculative` অপশন দিয়ে `evaluate` ও `route` কোয়েরি শুরু করা যায়। এতে দেরি কম হয়, তবে কিছু কোয়েরি অব্যবহৃত থেকে যেতে পারে।

#### 1.14.0-alpha.50

* অন্যান্য ইমপ্লিমেন্টেশনের সাথে OpenVPN-এর সামঞ্জস্য উন্নত করা হয়েছে **1**
* অন্যান্য ইমপ্লিমেন্টেশনের সাথে OpenConnect-এর সামঞ্জস্য উন্নত করা হয়েছে **2**
* Fortinet হোস্ট চেকের সমর্থন যুক্ত করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

স্ট্যাটিক-কী মোড, আরও কিছু লিগ্যাসি সাইফার ও ডাইজেস্ট এবং OpenVPN-এর সাথে সামঞ্জস্যপূর্ণ সার্টিফিকেটের উদ্দেশ্য, কী ব্যবহার, বর্ধিত কী ব্যবহার ও সার্টিফিকেট প্রোফাইল যাচাইয়ের সুবিধা যোগ হওয়ায় OpenVPN ক্লায়েন্ট ও সার্ভার এখন আরও বেশি বিদ্যমান সেটআপের সাথে কাজ করে। টানেল অ্যাড্রেসিং, MSS গণনা, রিপ্লে উইন্ডো, টাইমার ও TLS রিনেগোসিয়েশনের জন্যও আরও OpenVPN অপশন সমর্থিত। নতুন [OpenVPN DNS সার্ভার](/configuration/dns/server/openvpn/)-এ OpenVPN সার্ভার থেকে পুশ করা আধুনিক ও লিগ্যাসি উভয় ধরনের DNS অপশন ব্যবহার করা যায় এবং sing-box সার্ভার থেকে উভয় ধরনের অপশনই পুশ করা যায়।

**2**:

OpenConnect ক্লায়েন্টে এখন বিদ্যমান প্রমাণীকরণ সেশন, OIDC Bearer প্রমাণীকরণ, প্ল্যাটফর্ম ও AnyConnect মোবাইল পরিচয়ের অতিরিক্ত ফিল্ড এবং AnyConnect কম্প্রেশন সমর্থিত। MTU, DPD ও পুনঃসংযোগের সময়, TCP কিপ-অ্যালাইভ, TLS ট্রাস্ট ও সার্টিফিকেট পিনিংও নিয়ন্ত্রণ করা যায়। নতুন [OpenConnect DNS সার্ভার](/configuration/dns/server/openconnect/)-এ পুশ করা স্প্লিট-DNS রিজলভার এবং সক্রিয় করা থাকলে পুশ করা সাধারণ রিজলভারও ব্যবহার করা যায়।

**3**:

[OpenConnect ক্লায়েন্ট](/configuration/endpoint/openconnect/) এন্ডপয়েন্ট থেকে এখন নতুন [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) অপশন দিয়ে Fortinet হোস্ট চেকের ফলাফল পাঠানো যায়।

#### 1.14.0-alpha.48

* AnyConnect-এর জন্য SSO সমর্থন যুক্ত করা হয়েছে **1**
* [ডেস্কটপ ক্লায়েন্ট অ্যাপ্লিকেশনে](/clients/desktop/) Linux সমর্থন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[OpenConnect ক্লায়েন্ট](/configuration/endpoint/openconnect/) এন্ডপয়েন্টে এখন Cisco AnyConnect সার্ভারের জন্য SSO (সিঙ্গেল সাইন-অন) প্রমাণীকরণ সমর্থিত। sing-box গ্রাফিক্যাল ক্লায়েন্টের মাধ্যমে এটি ব্যবহার করা যায়।

**2**:

Linux-এর (x64 / arm64 / armv7l) জন্য [sing-box for Desktop](/clients/desktop/) ক্লায়েন্ট এখন [GitHub Releases](https://github.com/SagerNet/sing-box/releases) থেকে পাওয়া যায়।

#### 1.14.0-alpha.47

* OpenVPN ক্লায়েন্ট এবং সার্ভার সমর্থন যুক্ত করা হয়েছে **1**
* OpenConnect ক্লায়েন্ট সমর্থন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন [OpenVPN ক্লায়েন্ট](/configuration/endpoint/openvpn-client/) ও [OpenVPN সার্ভার](/configuration/endpoint/openvpn-server/) এন্ডপয়েন্টগুলি স্ট্যান্ডার্ড OpenVPN ক্লায়েন্ট ও সার্ভারের সাথে সামঞ্জস্যপূর্ণ। sing-box গ্রাফিক্যাল ক্লায়েন্ট ও [ড্যাশবোর্ডের](https://github.com/SagerNet/sing-box-dashboard) মাধ্যমে ইন্টারেক্টিভ ক্লায়েন্ট প্রমাণীকরণ করা যায়।

**2**:

নতুন [OpenConnect ক্লায়েন্ট](/configuration/endpoint/openconnect/) এন্ডপয়েন্টে Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ও Juniper Network Connect VPN সার্ভার সমর্থিত। sing-box গ্রাফিক্যাল ক্লায়েন্ট ও [ড্যাশবোর্ডের](https://github.com/SagerNet/sing-box-dashboard) মাধ্যমে ইন্টারেক্টিভ প্রমাণীকরণ করা যায়।

#### 1.14.0-alpha.46

* রুল সেটে একাধিক ট্যাগের সমর্থন যুক্ত করা হয়েছে **1**
* নতুন UDP NAT অপশন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

রুল সেটের [`tag`](/configuration/rule-set/#tag) ফিল্ডে এখন ট্যাগের তালিকা দিয়ে একই অপশনযুক্ত একাধিক রুল সেট একসাথে নির্ধারণ করা যায়। `path` বা `url`-এ থাকা `{tag}` প্লেসহোল্ডারটি প্রতিটি ট্যাগ দিয়ে প্রতিস্থাপন করা হয়।

**2**:

নতুন [UDP NAT](/configuration/shared/udp-nat/) ফিল্ডগুলি—[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) এবং [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max)—TUN ও TProxy ইনবাউন্ড এবং WireGuard এন্ডপয়েন্টের জন্য NAT ম্যাপিং ও ফিল্টারিং আচরণ এবং সর্বাধিক UDP NAT সেশনের সংখ্যা কনফিগার করে।

#### 1.14.0-alpha.45

* Windows ক্লায়েন্ট অ্যাপ্লিকেশন উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Windows ক্লায়েন্টে](/clients/desktop/) এখন আপডেটার রয়েছে। Windows-এর নিজস্ব শেয়ারিং সুবিধার মাধ্যমে sing-box প্রোফাইল ও JSON ফাইল শেয়ার করার সুবিধা যোগ করা হয়েছে এবং Tailscale SSH টার্মিনাল ঠিক করা হয়েছে। গ্রাফিক্যাল ক্লায়েন্টে [Tailscale SSH সার্ভার](/configuration/endpoint/tailscale/#ssh_server) থেকে এখন যেকোনও স্থানীয় ব্যবহারকারীর জন্য সেশন খোলা যায়। কমান্ড লাইন ক্লায়েন্টে এখনও শুধু যে ব্যবহারকারী হিসেবে sing-box চলছে তাঁর জন্যই সেশন খোলা যায়। এছাড়াও নেটওয়ার্কিংয়ের সাথে সম্পর্কহীন বিশেষাধিকার ব্যবহার করে এমন কনফিগারেশন এখন ডিফল্টভাবে প্রত্যাখ্যান করা হয়। এগুলিকে অনুমতি দিতে একটি অনিরাপদ মোড রয়েছে।

#### 1.14.0-alpha.44

* আমাদের [নতুন Windows ক্লায়েন্ট অ্যাপ্লিকেশন](/clients/desktop/) চালু করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন [Windows ক্লায়েন্টে](/clients/desktop/) অন্যান্য স্ট্যান্ডার্ড sing-box গ্রাফিক্যাল ক্লায়েন্টের সমতুল্য অভিজ্ঞতা পাওয়া যায়। এটি Windows 10+ (x64 / x86 / arm64)-এর জন্য উপলব্ধ। [GitHub Releases](https://github.com/SagerNet/sing-box/releases) থেকে ইনস্টলার (`SFW-<version>-<architecture>.exe`) ডাউনলোড করা যায়।

#### 1.14.0-alpha.43

* নেটওয়ার্ক নেমস্পেস সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন [`network_namespaces`](/configuration/network-namespace/) অপশনটি ইনবাউন্ড ও আউটবাউন্ডের জন্য Linux নেটওয়ার্ক নেমস্পেস সংজ্ঞায়িত করে, যা নতুন tun [`netns`](/configuration/inbound/tun/#netns) ফিল্ড এবং বিদ্যমান [লিসেন](/configuration/shared/listen/#netns) ও [ডায়াল](/configuration/shared/dial/#netns) `netns` ফিল্ড থেকে ট্যাগের মাধ্যমে রেফারেন্স করা হয়।

[`unshare`](/configuration/network-namespace/unshare/) ধরনটি রুট বিশেষাধিকার ছাড়াই স্টার্টআপের সময় নেমস্পেস তৈরি করে: একটি রুটলেস sing-box একটি নেমস্পেসের ভেতরে tun (`auto_route` এবং `auto_redirect`-সহ) প্রদান করতে পারে, যেখানে `nsenter` দিয়ে প্রবেশ করা যায়।

#### 1.14.0-alpha.42

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.41

* Windows-এ ব্রিজ যুক্ত করা হয়েছে **1**
* ব্রিজের জন্য `preferred_by` সমর্থন যুক্ত করা হয়েছে **2**
* Hysteria2 realm-এ IP সংস্করণ সীমিত করার সুবিধা যুক্ত করা হয়েছে **3**
* Hysteria2 realm-এ পোর্ট ম্যাপিং যুক্ত করা হয়েছে **4**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Windows-এ এখন [`bridge`](/configuration/outbound/bridge/) আউটবাউন্ড সমর্থিত। এটি WinDivert দিয়ে ইমপ্লিমেন্ট করা হয়েছে এবং এর জন্য অ্যাডমিনিস্ট্রেটরের বিশেষাধিকার প্রয়োজন।

**2**:

[`bridge`](/configuration/outbound/bridge/) আউটবাউন্ড এখন [`preferred_by`](/configuration/route/rule/#preferred_by) রাউট রুল আইটেমের সাথে কাজ করে। `route` রুলে প্রাথমিক শর্ত হিসেবে `preferred_by` ব্যবহার করার পরামর্শ দেওয়া হচ্ছে। এটি শুধু [প্রি-ম্যাচে](/configuration/shared/pre-match/) মেলে এবং রাউট করা যায় না এমন স্থানীয় অ্যাড্রেস বাদ দেয়।

**3**:

ইনবাউন্ড ও আউটবাউন্ডের নতুন [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ফিল্ড দিয়ে realm সংযোগগুলি (STUN, হোল পাঞ্চিং ও তার ফলে তৈরি QUIC পাথ) একটি নির্দিষ্ট IP সংস্করণে সীমাবদ্ধ রাখা যায়।

**4**:

ইনবাউন্ড ও আউটবাউন্ডের নতুন [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ফিল্ড দিয়ে UPnP বা NAT-PMP-এর মাধ্যমে স্থানীয় গেটওয়েতে একটি UDP পোর্ট ম্যাপিং সক্রিয় রাখা যায়। যেসব গেটওয়েতে এটি সমর্থিত, সেগুলির পেছনে হোল পাঞ্চিং আরও নির্ভরযোগ্য হয়।

#### 1.14.0-alpha.40

* ব্রিজ আউটবাউন্ড যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন `bridge` আউটবাউন্ড হল `direct`-এর L3 সমতুল্য। এর মাধ্যমে TUN বা অন্য L3 এন্ডপয়েন্ট থেকে আসা L3 ট্র্যাফিক (TCP, UDP ও ICMP) L3 থেকে L4-এ রূপান্তর না করেই সরাসরি নেটওয়ার্ক ইন্টারফেস দিয়ে ফরওয়ার্ড করা হয়। এর জন্য বিশেষাধিকার প্রয়োজন। এটি Linux, macOS, রুট করা Android ও জেলব্রেক করা iOS-এ সমর্থিত।

[ব্রিজ](/configuration/outbound/bridge/) দেখুন।

#### 1.14.0-alpha.39

* L3 ফরওয়ার্ডিং সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

sing-box 1.13.0-এ প্রবর্তিত ICMP প্রক্সি সমর্থনের ওপর ভিত্তি করে, L3 ইনবাউন্ড (TUN, WireGuard, এবং Tailscale) থেকে আসা TCP এবং UDP ট্র্যাফিক এখন L3 থেকে L4 অনুবাদ ছাড়াই সরাসরি L3 স্তরে WireGuard এবং Tailscale এন্ডপয়েন্টে ফরওয়ার্ড করা যায়।

[প্রি-ম্যাচ](/configuration/shared/pre-match/) দেখুন।

#### 1.14.0-alpha.38

* Snell প্রোটোকল সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Surge-এর ধারণা, সোর্স কোড প্রকাশ না করলে এবং ব্যবহার সীমিত থাকলে [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)-কে আড়ালে রাখা যাবে। তবে 2026 সালে তা আর সম্ভব নয়। Snell-এ এখনও এমন কিছু সুবিধা রয়েছে যা অন্যান্য র‍্যান্ডম-ট্র্যাফিক প্রোটোকলে নেই, যেমন সম্পূর্ণ TCP সিমান্টিক্সসহ মাল্টিপ্লেক্সিং ও ট্র্যাফিকের বৈশিষ্ট্যে বৈচিত্র্য। তাই নতুন করে একই জিনিস উদ্ভাবনের বদলে আমরা [এটি Go-তে ইমপ্লিমেন্ট করেছি](https://github.com/SagerNet/sing-snell)। এতে v5 QUIC প্রক্সি ছাড়া সব ফিচারই রয়েছে। আচরণ যথাসম্ভব অফিসিয়াল ইমপ্লিমেন্টেশনের সাথে সামঞ্জস্যপূর্ণ এবং পারফরম্যান্স অন্তত তার সমতুল্য।

[Snell ইনবাউন্ড](/configuration/inbound/snell/) এবং [Snell আউটবাউন্ড](/configuration/outbound/snell/) দেখুন।

#### 1.13.14

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.33

* iOS জেলব্রেক রিলিজ যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

iOS-এর [sing-box for Apple](/clients/apple/) ক্লায়েন্টের নতুন জেলব্রেক বিল্ড পাওয়া যাচ্ছে। রুটলেস iOS 15.0+-এর জন্য এটি `.deb` ফাইল হিসেবে [GitHub Releases](https://github.com/SagerNet/sing-box/releases) থেকে বিতরণ করা হয় (`SFI-iphoneos-arm64.deb`)। App Store ও TestFlight বিল্ডের বিপরীতে এই বিল্ড দিয়ে ডিভাইসে [Tailscale SSH সার্ভার](/configuration/endpoint/tailscale/#ssh_server) চালানো যায় এবং রাউট ও DNS রুলে [প্রসেস ম্যাচিং](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` ইত্যাদি) সমর্থিত।

#### 1.14.0-alpha.32

* API সার্ভিসে ড্যাশবোর্ডের সমর্থন যুক্ত করা হয়েছে **1**
* USB/IP সার্ভিস যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[sing-box API সার্ভিস](/configuration/service/api/) দিয়ে এখন সরাসরি তার লিসেনারের মাধ্যমে [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) ডাউনলোড, আপডেট ও পরিবেশন করা যায়। এটি কনফিগার করতে নতুন [`dashboard`](/configuration/service/api/#dashboard) অপশন ব্যবহার করুন।

**2**:

নতুন [USB/IP সার্ভার](/configuration/service/usbip-server/) ও [USB/IP ক্লায়েন্ট](/configuration/service/usbip-client/) সার্ভিসের মাধ্যমে [USB/IP](https://usbip.sourceforge.net/) প্রোটোকল ব্যবহার করে USB ডিভাইস এক্সপোর্ট ও ইমপোর্ট করা যায়। এগুলি [sing-usbip](https://github.com/SagerNet/sing-usbip)-এর ওপর তৈরি, যাতে স্ট্যান্ডার্ড USB/IP-এর সাথে সামঞ্জস্য বজায় রেখে হটপ্লাগের সুবিধা যোগ করা হয়েছে। Linux, Windows ও macOS-এ কনফিগারেশনে বেছে নেওয়া স্থানীয় ডিভাইস এক্সপোর্ট করতে (`provider: default`) CLI ব্যবহার করা হয় এবং এর জন্য বাড়তি বিশেষাধিকার প্রয়োজন (macOS-এ CGO বিল্ডও প্রয়োজন এবং System Integrity Protection বন্ধ রাখতে হয়)। `provider: dynamic` ব্যবহার করলে macOS ও Android-এর গ্রাফিক্যাল ক্লায়েন্ট বা [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) থেকে API সার্ভিসের মাধ্যমে রানটাইমে ডিভাইস সরবরাহ করা হয়।

#### 1.14.0-alpha.31

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.30

* sing-box API সার্ভিস চালু করা হয়েছে **1**
* Apple/Android: রিমোট কন্ট্রোল চালু করা হয়েছে **2**
* sing-box ড্যাশবোর্ড চালু করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন [sing-box API সার্ভিস](/configuration/service/api/) হল চালু থাকা sing-box ইনস্ট্যান্স পর্যবেক্ষণ ও নিয়ন্ত্রণের জন্য একটি gRPC সার্ভার। এতে গ্রাফিক্যাল ক্লায়েন্টে স্থানীয়ভাবে ব্যবহৃত একই ইন্টারফেস পাওয়া যায়। এর মাধ্যমে সার্ভিসের অবস্থা, লগ, আউটবাউন্ড গ্রুপ (নির্বাচন ও URL পরীক্ষা), Clash মোড ও সংযোগ ট্র্যাকিংয়ের পাশাপাশি নেটওয়ার্কের গুণমান পরীক্ষা, STUN পরীক্ষা ও Tailscale সংক্রান্ত কাজের মতো বিভিন্ন টুল ব্যবহার করা যায়।

**2**:

Apple প্ল্যাটফর্ম ও Android-এর গ্রাফিক্যাল ক্লায়েন্ট থেকে এখন API সার্ভিস চালানো রিমোট sing-box ইনস্ট্যান্স নিয়ন্ত্রণ করা যায়। সেটিংসে রিমোট সার্ভার (URL ও সিক্রেট) পরিচালনা করা যায়। এরপর ড্যাশবোর্ড, লগ, সংযোগ, গ্রুপ ও টুলের পৃষ্ঠাগুলিতে স্থানীয় সার্ভিস ও রিমোট ইনস্ট্যান্সের মধ্যে সুইচ করা যায়।

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) হল API সার্ভিসের জন্য নতুন ওয়েব ক্লায়েন্ট। এতে গ্রাফিক্যাল ক্লায়েন্টের প্রায় সব সুবিধাই পাওয়া যায়। <http://sing-box-dashboard.sagernet.org> ঠিকানায় একটি পাবলিক ইনস্ট্যান্স পাওয়া যায় (শর্টকাট: dash.sing-box.app)।

#### 1.14.0-alpha.29

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.13

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.27

* Tailscale SSH সার্ভার যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) এন্ডপয়েন্টে [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ফিল্ড যোগ করা হয়েছে। এর মাধ্যমে tailnet-এর 22 নম্বর পোর্টে Tailscale SSH সার্ভার চালানো যায়। Tailscale অ্যাডমিন কনসোলের SSH ACL দিয়ে অ্যাক্সেস নিয়ন্ত্রণ করা হয়। প্রতিটি সংযোগ একজন স্থানীয় ব্যবহারকারীর সাথে ম্যাপ করা হয় (প্ল্যাটফর্ম অনুযায়ী আচরণ আলাদা, iOS ও tvOS এখনও সমর্থিত নয়)। মান হিসেবে `true` (`{ "enabled": true }`-এর সমতুল্য) বা এমন একটি অবজেক্ট দেওয়া যায় যাতে অতিরিক্তভাবে [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) ও [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) সেট করা থাকে।

#### 1.14.0-alpha.26

* Hysteria2-এর জন্য gecko অবফাস্কেশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Hysteria2 ইনবাউন্ড](/configuration/inbound/hysteria2/#obfstype) ও [আউটবাউন্ডের](/configuration/outbound/hysteria2/#obfstype) জন্য বিদ্যমান `salamander`-এর পাশাপাশি QUIC ট্র্যাফিক অবফাস্কেশনের নতুন ধরন হিসেবে `gecko` যোগ করা হয়েছে। Gecko-তে [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ডিফল্ট 512) ও [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ডিফল্ট 1200) ফিল্ড কনফিগার করা যায়।

#### 1.14.0-alpha.25

* Tailscale এন্ডপয়েন্টের ডায়াল ফিল্ডগুলির অপ্রচলিত ঘোষণা প্রত্যাহার করা হয়েছে এবং `control_http_client` সরানো হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`1.14.0-alpha.13`-এ চালু হওয়া [Tailscale](/configuration/endpoint/tailscale/) এন্ডপয়েন্টের `control_http_client` ফিল্ডটি সরানো হয়েছে এবং [ডায়াল ফিল্ডগুলির](/configuration/endpoint/tailscale/#ডায়াল-ফিল্ড-dial-fields) অপ্রচলিত ঘোষণা প্রত্যাহার করা হয়েছে।

#### 1.13.12

* naiveproxy v148.0.7778.96-1-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.22

* Hysteria Realm সার্ভিস এবং Hysteria2 NAT ট্র্যাভার্সাল সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন [Hysteria Realm সার্ভিস](/configuration/service/hysteria-realm/) হল Hysteria2 NAT ট্র্যাভার্সালের জন্য একটি রঁদেভু সার্ভিস। NAT-এর পেছনে থাকা Hysteria2 সার্ভারগুলি নতুন [`realm`](/configuration/inbound/hysteria2/#realm) ইনবাউন্ড ফিল্ডের মাধ্যমে realm-এ নিবন্ধিত হয়। নতুন [`realm`](/configuration/outbound/hysteria2/#realm) আউটবাউন্ড ফিল্ড দিয়ে ক্লায়েন্টগুলি realm-এর মাধ্যমে সেগুলির সাথে সংযোগ করে।

#### 1.14.0-alpha.21

* TUN DNS মোড কাস্টমাইজ করার সুবিধা যুক্ত করা হয়েছে এবং এখন ডিফল্টভাবে ইন্টারফেসের DNS হাইজ্যাক করা হয় **1**
* mDNS DNS সার্ভার যুক্ত করা হয়েছে **2**
* `preferred_by` DNS রুল আইটেম যুক্ত করা হয়েছে **3**
* স্থানীয় DNS সার্ভারে প্রতিবেশী ডিভাইসের তথ্য থেকে হোস্টনেম রিজলভ করার সুবিধা যুক্ত করা হয়েছে **4**
* NaiveProxy 148.0.7778.96-1-এ আপডেট করা হয়েছে
* TLS স্পুফের আরও পদ্ধতি ও রাউট রুল অ্যাকশনের সমর্থন যুক্ত করা হয়েছে **5**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

TUN ইনবাউন্ডে [`dns_mode`](/configuration/inbound/tun/#dns_mode) এবং [`dns_address`](/configuration/inbound/tun/#dns_address) যুক্ত করা হয়েছে। ডিফল্ট `hijack` মোড এখন প্ল্যাটফর্মের নেটিভ ইন্টারফেস DNS সেট করে (Linux-এ `systemd-resolved`, Windows ও Apple-এ প্রতি-ইন্টারফেস DNS) এবং প্ল্যাটফর্ম-স্তরের DNS হাইজ্যাকিং ইনস্টল করে (Linux-এ একটি `iproute2` রুল, `auto_redirect` সক্রিয় থাকলে nftables DNAT, Windows-এ `strict_route` সক্রিয় থাকলে WFP ফিল্টার)।

**2**:

নতুন [mDNS DNS সার্ভার](/configuration/dns/server/mdns/) থেকে স্থানীয় নেটওয়ার্কে মাল্টিকাস্টের মাধ্যমে কোয়েরি পাঠানো হয়। ডিফল্ট [স্থানীয় DNS সার্ভার](/configuration/dns/server/local/) দিয়ে `*.local.` ও IPv4/IPv6 লিঙ্ক-লোকাল রিভার্স জোনও রিজলভ করা যায়।

**3**:

তালিকাভুক্ত DNS সার্ভারগুলি যেসব ডোমেইনকে অগ্রাধিকার দেয়, নতুন [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS রুল আইটেম দিয়ে সেগুলি মেলানো যায়। সমর্থিত সার্ভারের ধরনগুলি হল `hosts`, `local`, `mdns`, `tailscale` ও `resolved`। [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) ও [Resolved](/configuration/dns/server/resolved/)-এর উদাহরণের পৃষ্ঠাগুলিতে আগের `evaluate` + `ip_accept_any` + `respond` প্যাটার্নের বদলে এই রুল আইটেম ব্যবহার করা হয়েছে।

**4**:

স্থানীয় DNS সার্ভারে [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) যোগ করা হয়েছে। তালিকাভুক্ত সাফিক্সগুলির (প্রতিটি `.` দিয়ে শুরু) অধীনে একটিমাত্র লেবেলযুক্ত হোস্টের A/AAAA কোয়েরির উত্তর আপস্ট্রিমের বদলে [নেইবার রিজলভার](/configuration/shared/neighbor/) থেকে দেওয়া হয় (যেমন `[".", ".lan"]`)।

**5**:

`wrong-ack`, `wrong-md5` ও `wrong-timestamp` [স্পুফ পদ্ধতি](/configuration/shared/tls/#spoof_method) যোগ করা হয়েছে। আউটবাউন্ড TLS সেটিংস ছাড়াই প্রতিটি রুলে আলাদাভাবে TLS স্পুফ করার জন্য রাউট রুল অ্যাকশনে [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) যোগ করা হয়েছে।

#### 1.14.0-alpha.20

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.19

* ফরম্যাটিংয়ের সময় কমেন্ট সংরক্ষণ করা হয়েছে
* SSH আউটবাউন্ডের জন্য সাইফার, MAC এবং কী এক্সচেঞ্জ অ্যালগরিদম অপশন যুক্ত করা হয়েছে **1**
* DNS কোয়েরি টাইমআউট অপশন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[SSH](/configuration/outbound/ssh/#cipher) দেখুন।

**2**:

[`dns.timeout`](/configuration/dns/#timeout) যুক্ত করা হয়েছে, যার সাথে রয়েছে [DNS রুল অ্যাকশন](/configuration/dns/rule_action/#timeout) এবং [`resolve` রাউট রুল অ্যাকশন](/configuration/route/rule_action/#timeout)-এর মাধ্যমে প্রতি-কোয়েরি ওভাররাইড, এবং [`domain_resolver`](/configuration/shared/dial/#domain_resolver)-এ একটি `timeout` ফিল্ড।

#### 1.14.0-alpha.18

* Windows TLS ইঞ্জিন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

আউটবাউন্ড TLS [`engine`](/configuration/shared/tls/#engine)-এর নতুন `windows` মান ব্যবহার করলে SSPI-এর মাধ্যমে Schannel দিয়ে TLS হ্যান্ডশেক রাউট করা হয়। এটি শুধু Windows বিল্ড 17763 বা পরবর্তী বিল্ডে (Windows 10 সংস্করণ 1809, Windows Server 2019 বা পরবর্তী সংস্করণে) পাওয়া যায়। শুধু Windows 11 বা Windows Server 2022 এবং পরবর্তী সংস্করণে TLS 1.3 নেগোশিয়েট করা হয়।

#### 1.13.11

* 1.13.9 থেকে প্রসেস খুঁজতে ব্যর্থ হওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.16

* IP অ্যাড্রেস সার্টিফিকেটের জন্য ACME প্রোফাইলের সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[ACME সার্টিফিকেট প্রোভাইডার](/configuration/shared/certificate-provider/acme/#profile) দেখুন।

#### 1.13.10

* 1.13.9 থেকে প্রসেস খুঁজতে ব্যর্থ হওয়ার সমস্যা সমাধান করা হয়েছে

#### 1.14.0-alpha.15

* Tailscale DNS-এর জন্য সার্চ ডোমেইনের সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Tailscale DNS সার্ভার](/configuration/dns/server/tailscale/#accept_search_domain) দেখুন।

#### 1.13.9

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.13

* HTTP ক্লায়েন্ট একীভূত করা হয়েছে **1**
* Apple HTTP ও TLS ইঞ্জিন যুক্ত করা হয়েছে **2**
* HTTP/2 এবং QUIC প্যারামিটার একীভূত করা হয়েছে **3**
* TLS স্পুফ যুক্ত করা হয়েছে **4**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন টপ-লেভেল [`http_clients`](/configuration/shared/http-client/) অপশনে পুনর্ব্যবহারযোগ্য HTTP ক্লায়েন্ট (ইঞ্জিন, সংস্করণ, ডায়ালার, TLS, HTTP/2 ও QUIC প্যারামিটার) নির্ধারণ করা যায়। আউটবাউন্ড HTTP অনুরোধ পাঠায় এমন কম্পোনেন্টগুলিতে এখন আগের ইনলাইন ডায়াল ও TLS ফিল্ডের বদলে ইনলাইন HTTP ক্লায়েন্ট অবজেক্ট বা `http_clients` এন্ট্রির ট্যাগ দেওয়া যায়। এর মধ্যে রয়েছে রিমোট রুল সেট, ACME ও Cloudflare Origin CA সার্টিফিকেট প্রোভাইডার, DERP-এর `verify_client_url` ও Tailscale-এর `control_http_client`।

[`route.default_http_client`](/configuration/route/#default_http_client) দিয়ে রিমোট রুল সেটের ডিফল্ট HTTP ক্লায়েন্ট নির্বাচন করা হয়। এটি খালি থাকলে প্রথম `http_clients` এন্ট্রি ব্যবহৃত হয়। পুরানো ফলব্যাক ব্যবস্থা (`http_clients` পুরোপুরি খালি থাকলে ডিফল্ট আউটবাউন্ড ব্যবহার করা) অপ্রচলিত ঘোষণা করা হয়েছে। sing-box 1.16.0-এ রিমোট রুল সেটের লিগ্যাসি `download_detour` অপশন ও Tailscale এন্ডপয়েন্টের লিগ্যাসি ডায়ালার ফিল্ডগুলির সাথে এটিও সরানো হবে।

**2**:

Apple প্ল্যাটফর্মে দুটি পৃথক জায়গায় নতুন `apple` ইঞ্জিন পাওয়া যায়:

* [HTTP ক্লায়েন্ট `engine`](/configuration/shared/http-client/#engine) — `NSURLSession`-এর মাধ্যমে HTTP অনুরোধ রাউট করা হয়।
* আউটবাউন্ড TLS [`engine`](/configuration/shared/tls/#engine) — সরাসরি TCP TLS ক্লায়েন্ট সংযোগের ক্ষেত্রে `Network.framework`-এর মাধ্যমে TLS হ্যান্ডশেক রাউট করা হয়।

উভয় ইঞ্জিনের ক্ষেত্রেই প্ল্যাটফর্মের কিছু সীমাবদ্ধতা রয়েছে। সংশ্লিষ্ট ফিল্ডের বিবরণে সেগুলি উল্লেখ করা হয়েছে।

**3**:

QUIC-ভিত্তিক আউটবাউন্ড ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ও HTTP/2 বা HTTP/3 ব্যবহারকারী HTTP ক্লায়েন্টে এখন একই [HTTP/2](/configuration/shared/http2/) ও [QUIC](/configuration/shared/quic/) প্যারামিটার (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) ব্যবহার করা হয়।

এর ফলে Hysteria v1 টিউনিং ফিল্ডগুলি—`recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` এবং `disable_mtu_discovery`—অপ্রচলিত হলো। এগুলি sing-box 1.16.0-এ সরানো হবে।

**4**:

আউটবাউন্ড TLS-এ [`spoof`](/configuration/shared/tls/#spoof) ও [`spoof_method`](/configuration/shared/tls/#spoof_method) ফিল্ড যোগ করা হয়েছে। সক্রিয় করলে SNI ফিল্টার করে এমন মিডলবক্সকে বিভ্রান্ত করতে আসল হ্যান্ডশেকের আগে অনুমোদিত তালিকার একটি SNI-সহ নকল ClientHello পাঠানো হয়। Linux ও macOS-এ `CAP_NET_RAW` + `CAP_NET_ADMIN` বা রুট এবং Windows-এ অ্যাডমিনিস্ট্রেটরের বিশেষাধিকার প্রয়োজন (ARM64 সমর্থিত নয়)। IP অ্যাড্রেস সরাসরি সার্ভারের নাম হিসেবে দেওয়া হলে তা প্রত্যাখ্যান করা হয়।

#### 1.14.0-alpha.12

* অ্যাড্রেসের ধরন কনফিগার করা না থাকলে fake-ip DNS সার্ভার থেকে এখন সঠিকভাবে SUCCESS ফেরত দেওয়া হয়
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.8

* naiveproxy v147.0.7727.49-1-এ আপডেট করা হয়েছে
* অ্যাড্রেসের ধরন কনফিগার করা না থাকলে fake-ip DNS সার্ভার থেকে এখন সঠিকভাবে SUCCESS ফেরত দেওয়া হয়
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.11

* অপটিমিস্টিক DNS ক্যাশ যুক্ত করা হয়েছে **1**
* NaiveProxy 147.0.7727.49-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

অপটিমিস্টিক DNS ক্যাশ মেয়াদোত্তীর্ণ ক্যাশড রেসপন্স তাৎক্ষণিকভাবে ফেরত দেয় এবং ব্যাকগ্রাউন্ডে সেটি রিফ্রেশ করে, যা পুনরাবৃত্ত কোয়েরিগুলির টেইল ল্যাটেন্সি কমায়। এটি DNS অপশনে [`optimistic`](/configuration/dns/#optimistic)-এর মাধ্যমে সক্রিয় করা হয়, এবং নতুন [`store_dns`](/configuration/experimental/cache-file/#store_dns) ক্যাশ ফাইল অপশনের মাধ্যমে রিস্টার্টের পরও সংরক্ষণ করা যায়। DNS রুল অ্যাকশন এবং `resolve` রাউট রুল অ্যাকশনে প্রতি-কোয়েরি [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ফিল্ডও উপলব্ধ রয়েছে।

এর ফলে `independent_cache` DNS অপশন এবং `store_rdrc` ক্যাশ ফাইল অপশন (যার পরিবর্তে `store_dns` এসেছে) অপ্রচলিত হলো। উভয়ই sing-box 1.16.0-এ সরানো হবে। [মাইগ্রেশন](/migration/#স্বতন্ত্র-dns-ক্যাশ-মাইগ্রেট-করুন-migrate-independent-dns-cache) দেখুন।

#### 1.14.0-alpha.10

* `evaluate` DNS রুল অ্যাকশন ও রেসপন্স ম্যাচ ফিল্ড যুক্ত করা হয়েছে **1**
* অভ্যন্তরীণ DNS লুকআপেও এখন `ip_version` এবং `query_type` কার্যকর হয় **2**
* `package_name_regex` রাউট, DNS এবং হেডলেস রুল আইটেম যুক্ত করা হয়েছে **3**
* cloudflared ইনবাউন্ড যুক্ত করা হয়েছে **4**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

রেসপন্স ম্যাচ ফিল্ডগুলি ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns), এবং [`response_extra`](/configuration/dns/rule/#response_extra)) মূল্যায়িত DNS রেসপন্সের সাথে ম্যাচ করে। এগুলি নতুন [`match_response`](/configuration/dns/rule/#match_response) ফিল্ড দ্বারা নিয়ন্ত্রিত এবং পূর্ববর্তী একটি [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS রুল অ্যাকশন দ্বারা পূরণ হয়। মূল্যায়িত রেসপন্সটি সরাসরি একটি [`respond`](/configuration/dns/rule_action/#respond) অ্যাকশনের মাধ্যমেও ফেরত দেওয়া যেতে পারে।

এর ফলে DNS রুলে লিগ্যাসি অ্যাড্রেস ফিল্টার ফিল্ডগুলি (`match_response` ছাড়া `ip_cidr`, `ip_is_private`), লিগ্যাসি `strategy` DNS রুল অ্যাকশন অপশন, এবং লিগ্যাসি `rule_set_ip_cidr_accept_empty` DNS রুল আইটেম অপ্রচলিত হলো। তিনটিই sing-box 1.16.0-এ সরানো হবে। [মাইগ্রেশন](/migration/#অ্যাড্রেস-ফিল্টার-ফিল্ডগুলি-রেসপন্স-ম্যাচিংয়ে-মাইগ্রেট-করুন-migrate-address-filter-fields-to-response-matching) দেখুন।

**2**:

DNS রুলের `ip_version` ও `query_type` এবং রেফারেন্স করা রুল সেটের `query_type` এখন প্রতিবার DNS রুল মূল্যায়নের সময় কার্যকর হয়। এর মধ্যে নির্দিষ্ট DNS সার্ভারকে লক্ষ্য না করে অভ্যন্তরীণভাবে ডোমেইন রিজলভ করার সময়ও ম্যাচ করা অন্তর্ভুক্ত (যেমন `server` সেট না করে `resolve` রাউট রুল অ্যাকশন)। একই DNS কনফিগারেশনে এই ফিল্ডগুলির সাথে **1**-এ অপ্রচলিত ঘোষিত কোনও লিগ্যাসি DNS ফিল্ড ব্যবহার করা আর সমর্থিত নয়। চালু করার সময় এমন কনফিগারেশন প্রত্যাখ্যান করা হয়। [মাইগ্রেশন](/migration/#dns-রুলে-ip_version-ও-query_type-এর-আচরণে-পরিবর্তন-ip_version-and-query_type-behavior-changes-in-dns-rules) দেখুন।

**3**:

[রাউট রুল](/configuration/route/rule/#package_name_regex), [DNS রুল](/configuration/dns/rule/#package_name_regex) ও [হেডলেস রুল](/configuration/rule-set/headless-rule/#package_name_regex) দেখুন।

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) দেখুন।

#### 1.13.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.8

* Hysteria2-এর জন্য BBR প্রোফাইল ও হপের ব্যবধান এলোমেলোভাবে বেছে নেওয়ার সুবিধা যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Hysteria2 ইনবাউন্ড](/configuration/inbound/hysteria2/#bbr_profile) ও [Hysteria2 আউটবাউন্ড](/configuration/outbound/hysteria2/#bbr_profile) দেখুন।

#### 1.13.5

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.4

* ACME সমর্থনকে সার্টিফিকেট প্রোভাইডার সিস্টেমে পুনর্গঠন করা হয়েছে **1**
* Cloudflare Origin CA সার্টিফিকেট প্রোভাইডার যুক্ত করা হয়েছে **2**
* Tailscale সার্টিফিকেট প্রোভাইডার যুক্ত করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[সার্টিফিকেট প্রোভাইডার](/configuration/shared/certificate-provider/) ও [মাইগ্রেশন](/migration/#ইনলাইন-acme-সার্টিফিকেট-প্রোভাইডারে-মাইগ্রেট-করুন-migrate-inline-acme-to-certificate-provider) দেখুন।

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) দেখুন।

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) দেখুন।

#### 1.13.3

* রিলিজে OpenWrt ও Alpine-এর APK প্যাকেজ যুক্ত করা হয়েছে **1**
* macOS 10.13 High Sierra-তে ব্যাকপোর্ট করা হয়েছে **2**
* OCM সার্ভিস: Responses API-এর জন্য WebSocket সমর্থন যুক্ত করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

OpenWrt APK-তে ব্যবহৃত `openwrt` প্রিফিক্স থেকে আলাদা করতে Alpine APK ফাইলের নামে `linux` ব্যবহার করা হয়:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

লিগ্যাসি macOS বাইনারিতে (`-legacy-macos-10.13` সাফিক্সযুক্ত) এখন macOS 10.13 High Sierra সমর্থিত। এগুলি [SagerNet/go](https://github.com/SagerNet/go)-এর প্যাচসহ Go 1.25 দিয়ে তৈরি।

**3**:

[OCM](/configuration/service/ocm) দেখুন।

#### 1.12.24

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.14.0-alpha.2

* রিলিজে OpenWrt ও Alpine-এর APK প্যাকেজ যুক্ত করা হয়েছে **1**
* macOS 10.13 High Sierra-তে ব্যাকপোর্ট করা হয়েছে **2**
* OCM সার্ভিস: Responses API-এর জন্য WebSocket সমর্থন যুক্ত করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

OpenWrt APK-তে ব্যবহৃত `openwrt` প্রিফিক্স থেকে আলাদা করতে Alpine APK ফাইলের নামে `linux` ব্যবহার করা হয়:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

লিগ্যাসি macOS বাইনারিতে (`-legacy-macos-10.13` সাফিক্সযুক্ত) এখন macOS 10.13 High Sierra সমর্থিত। এগুলি [SagerNet/go](https://github.com/SagerNet/go)-এর প্যাচসহ Go 1.25 দিয়ে তৈরি।

**3**:

[OCM](/configuration/service/ocm) দেখুন।

#### 1.14.0-alpha.1

* `source_mac_address` এবং `source_hostname` রুল আইটেম যুক্ত করা হয়েছে **1**
* `include_mac_address` এবং `exclude_mac_address` TUN অপশন যুক্ত করা হয়েছে **2**
* NaiveProxy 145.0.7632.159-এ আপডেট করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নেইবার রিজলিউশনের মাধ্যমে MAC অ্যাড্রেস ও হোস্টনেম অনুযায়ী LAN ডিভাইস মেলানোর জন্য নতুন রুল আইটেম। Linux ও macOS এবং Android ও macOS-এর গ্রাফিক্যাল ক্লায়েন্টে সমর্থিত।

[রাউট রুল](/configuration/route/rule/#source_mac_address), [DNS রুল](/configuration/dns/rule/#source_mac_address) ও [নেইবার রিজলিউশন](/configuration/shared/neighbor/) দেখুন।

**2**:

MAC অ্যাড্রেস অনুযায়ী TUN রাউটিং নির্দিষ্ট ডিভাইসে সীমাবদ্ধ রাখুন বা নির্দিষ্ট ডিভাইস বাদ দিন। শুধু Linux-এ `auto_route` ও `auto_redirect` সক্রিয় থাকলে এটি সমর্থিত।

[TUN](/configuration/inbound/tun/#include_mac_address) দেখুন।

**3**:

এটি NaiveProxy-এর অফিসিয়াল আপডেট নয়। এটি Project S-এর রক্ষণাবেক্ষণ করা Chromium কোডবেসের আপডেট।

#### 1.13.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.14

* ত্রুটির সংশোধনগুলি ব্যাকপোর্ট করা হয়েছে

#### 1.13.0

1.12-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* NaiveProxy আউটবাউন্ড যুক্ত করা হয়েছে **1**
* `auto_redirect`-এর জন্য প্রি-ম্যাচ সমর্থন যুক্ত করা হয়েছে **2**
* `auto_redirect` উন্নত করা হয়েছে **3**
* Chrome Root Store সার্টিফিকেট অপশন যুক্ত করা হয়েছে **4**
* ACME DNS-01 চ্যালেঞ্জ প্রোভাইডারগুলির জন্য নতুন অপশন যুক্ত করা হয়েছে **5**
* Linux ও Windows-এ Wi-Fi-এর অবস্থা জানার সুবিধা যুক্ত করা হয়েছে **6**
* TLS অপশনে কার্ভের অগ্রাধিকার, পিন করা পাবলিক কী-এর SHA256, mTLS ও ECH-এর `query_server_name` যুক্ত করা হয়েছে **7**
* kTLS সমর্থন যুক্ত করা হয়েছে **8**
* ICMP ইকো (পিং) প্রক্সি সমর্থন যুক্ত করা হয়েছে **9**
* `interface_address`, `network_interface_address` ও `default_interface_address` রুল আইটেম যুক্ত করা হয়েছে **10**
* `preferred_by` রাউট রুল আইটেম যুক্ত করা হয়েছে **11**
* `local` DNS সার্ভার উন্নত করা হয়েছে **12**
* লিসেন ও ডায়াল ফিল্ডে `disable_tcp_keep_alive`, `tcp_keep_alive` ও `tcp_keep_alive_interval` অপশন যুক্ত করা হয়েছে **13**
* ডায়াল ফিল্ডে `bind_address_no_port` অপশন যুক্ত করা হয়েছে **14**
* Tailscale এন্ডপয়েন্টে সিস্টেম ইন্টারফেস, রিলে সার্ভার ও ট্যাগ প্রচারের অপশন যুক্ত করা হয়েছে **15**
* Claude Code Multiplexer সার্ভিস যুক্ত করা হয়েছে **16**
* OpenAI Codex Multiplexer সার্ভিস যুক্ত করা হয়েছে **17**
* Apple/Android: GUI পুনর্গঠন করা হয়েছে
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs)-এর মাধ্যমে কনফিগারেশন শেয়ার করার সুবিধা যুক্ত করা হয়েছে
* Android: Xposed-এর মাধ্যমে VPN শনাক্তকরণ প্রতিরোধের সুবিধা যুক্ত করা হয়েছে
* go1.23-এর সমর্থন বন্ধ করা হয়েছে **18**
* Android 5.0-এর সমর্থন বন্ধ করা হয়েছে **19**
* uTLS v1.8.2-এ আপডেট করা হয়েছে **20**
* quic-go v0.59.0-এ আপডেট করা হয়েছে
* gVisor v20250811-এ আপডেট করা হয়েছে
* Tailscale v1.92.4-এ আপডেট করা হয়েছে

**1**:

NaiveProxy আউটবাউন্ডে এখন QUIC, ECH, UDP over TCP ও কনফিগারযোগ্য QUIC কনজেশন কন্ট্রোল সমর্থিত।

শুধু Apple প্ল্যাটফর্ম, Android, Windows ও কিছু Linux আর্কিটেকচারে উপলব্ধ। প্রতিটি Windows রিলিজে `libcronet.dll` থাকে। এই ফাইলটি `sing-box.exe`-এর ডিরেক্টরিতে বা `PATH`-এ তালিকাভুক্ত কোনও ডিরেক্টরিতে রাখুন।

[NaiveProxy আউটবাউন্ড](/configuration/outbound/naive/) দেখুন।

**2**:

`auto_redirect` দিয়ে এখন রাউটিং রুল অনুযায়ী নির্দিষ্ট সংযোগের ক্ষেত্রে sing-box এড়িয়ে যেতে পারেন।

এই সুবিধার জন্য নতুন `bypass` রুল অ্যাকশন চালু করা হয়েছে। প্রি-ম্যাচের সময় রুলটি মিললে sing-box এড়িয়ে সরাসরি সংযোগ করা হয়।

এই সুবিধার জন্য Linux-এ `auto_redirect` সক্রিয় থাকা প্রয়োজন।

[প্রি-ম্যাচ](/configuration/shared/pre-match/) ও [রুল অ্যাকশন](/configuration/route/rule_action/#bypass) দেখুন।

**3**:

সামঞ্জস্যজনিত সমস্যা মেটাতে `auto_redirect` এখন ডিফল্টভাবে MPTCP সংযোগ প্রত্যাখ্যান করে। নতুন `exclude_mptcp` অপশন দিয়ে এর পরিবর্তে sing-box এড়িয়ে যাওয়ার ব্যবস্থা করতে পারেন।

সিস্টেমের ডিফল্ট রুলগুলির (32766: main, 32767: default) পরে পরীক্ষা করার জন্য একটি ফলব্যাক iproute2 রুল যোগ করা হয়েছে। ফলে সিস্টেম টেবিলগুলিতে কোনও রাউট না পেলে ট্র্যাফিক sing-box টেবিলে পাঠানো হয়। `auto_redirect_iproute2_fallback_rule_index` দিয়ে রুলের ইনডেক্স কাস্টমাইজ করা যায় (ডিফল্ট 32768)।

[TUN](/configuration/inbound/tun/#exclude_mptcp) দেখুন।

**4**:

সার্টিফিকেট স্টোরের অপশন হিসেবে `mozilla`-এর পাশাপাশি `chrome` যোগ করা হয়েছে। উভয় স্টোর থেকেই চীনভিত্তিক CA সার্টিফিকেট বাদ দেওয়া হয়।

[সার্টিফিকেট](/configuration/certificate/#store) দেখুন।

**5**:

[DNS-01 চ্যালেঞ্জ](/configuration/shared/dns01_challenge/) দেখুন।

**6**:

sing-box দিয়ে এখন Linux ও Windows-এ Wi-Fi-এর অবস্থা পর্যবেক্ষণ করা যায়। ফলে `wifi_ssid` ও `wifi_bssid` অনুযায়ী রাউটিং রুল ব্যবহার করা যায়।

[Wi-Fi-এর অবস্থা](/configuration/shared/wifi-state/) দেখুন।

**7**:

[TLS](/configuration/shared/tls/) দেখুন।

**8**:

TLS ইনবাউন্ডের জন্য `kernel_tx` ও `kernel_rx` অপশন যোগ করা হয়েছে। Linux 5.1+-এ TLS 1.3 ব্যবহার করলে `splice(2)`-এর মাধ্যমে কার্নেল স্তরে TLS অফলোড করা যায়।

[TLS](/configuration/shared/tls/) দেখুন।

**9**:

sing-box দিয়ে এখন ICMP ইকো (পিং) অনুরোধ প্রক্সি করা যায়। রাউট রুলের জন্য নতুন `icmp` নেটওয়ার্কের ধরন পাওয়া যাচ্ছে। TUN, WireGuard ও Tailscale ইনবাউন্ড থেকে Direct, WireGuard ও Tailscale আউটবাউন্ডে এই সুবিধা সমর্থিত। `reject` অ্যাকশন দিয়েও ICMP ইকো অনুরোধের উত্তর দেওয়া যায়।

**10**:

ইন্টারফেসের IP অ্যাড্রেস অনুযায়ী মেলানোর জন্য নতুন রুল আইটেম। রাউট রুল, DNS রুল ও রুল সেটে ব্যবহার করা যায়।

**11**:

আউটবাউন্ডের পছন্দের রাউট মেলানো হয়। Tailscale-এর ক্ষেত্রে MagicDNS ডোমেইন ও পিয়ারগুলির অনুমোদিত IP এবং WireGuard-এর ক্ষেত্রে পিয়ারগুলির অনুমোদিত IP মেলানো হয়।

**12**:

`local` DNS সার্ভারে এখন প্ল্যাটফর্মের নিজস্ব রিজলভার ব্যবহার করা হয়। Apple প্ল্যাটফর্মে `getaddrinfo`/libresolv ও Linux-এ systemd-resolved DBus ব্যবহৃত হয়। এই সুবিধা বন্ধ করতে নতুন `prefer_go` অপশন রয়েছে।

[স্থানীয় DNS](/configuration/dns/server/local/) দেখুন।

**13**:

TCP কিপ-অ্যালাইভের ডিফল্ট প্রাথমিক সময়সীমা 10 মিনিট থেকে কমিয়ে 5 মিনিট করা হয়েছে।

[ডায়াল ফিল্ড](/configuration/shared/dial/#tcp_keep_alive) দেখুন।

**14**:

সোর্স অ্যাড্রেসে স্পষ্টভাবে বাইন্ড করার সময় Linux-এর `IP_BIND_ADDRESS_NO_PORT` সকেট অপশন ব্যবহার করার সুবিধা যোগ করা হয়েছে।

এর ফলে একাধিক সংযোগে একই সোর্স পোর্ট পুনর্ব্যবহার করা যায় এবং প্রক্সিতে একই সময়ে আরও বেশি সংযোগ পরিচালনা করা যায়।

[ডায়াল ফিল্ড](/configuration/shared/dial/#bind_address_no_port) দেখুন।

**15**:

Tailscale এন্ডপয়েন্টে এখন সরাসরি ট্র্যাফিক পরিচালনা করার জন্য সিস্টেম TUN ইন্টারফেস তৈরি করা যায়। ইনকামিং রিলে সংযোগের জন্য নতুন `relay_server_port` ও `relay_server_static_endpoints` অপশন এবং ACL ট্যাগ প্রচারের জন্য নতুন `advertise_tags` অপশন যোগ করা হয়েছে।

[Tailscale এন্ডপয়েন্ট](/configuration/endpoint/tailscale/) দেখুন।

**16**:

CCM (Claude Code Multiplexer) সার্ভিসের মাধ্যমে কাস্টম টোকেন ব্যবহার করে দূর থেকে আপনার স্থানীয় Claude Code সাবস্ক্রিপশন অ্যাক্সেস করতে পারেন। ফলে রিমোট ক্লায়েন্টে OAuth প্রমাণীকরণের প্রয়োজন হয় না।

[CCM](/configuration/service/ccm) দেখুন।

**17**:

[OCM](/configuration/service/ocm) দেখুন।

**18**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.13.0 কম্পাইল করতে কমপক্ষে Go 1.24 প্রয়োজন।

**19**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.13.0 হবে Android 5.0 সমর্থনকারী শেষ সংস্করণ এবং শুধুমাত্র পৃথক লিগ্যাসি বিল্ডে (`-legacy-android-5` সাফিক্সযুক্ত) এই সমর্থন পাওয়া যাবে।

Termux-এর জন্য Android 7.0 বা পরবর্তী সংস্করণ প্রয়োজন হওয়ায় স্ট্যান্ডঅ্যালোন বাইনারির জন্য ন্যূনতম Android সংস্করণ বাড়িয়ে Android 6.0 করা হয়েছে।

**20**:

এই আপডেটে Chrome 120+ ফিঙ্গারপ্রিন্টে প্যাডিং এক্সটেনশন অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে।

এছাড়াও uTLS ফিঙ্গারপ্রিন্টিংয়ের দুর্বলতা নিয়ে ডকুমেন্টেশনে সতর্কবার্তা যোগ করা হয়েছে। স্থাপত্যগত মৌলিক সীমাবদ্ধতার কারণে সেন্সরশিপ এড়াতে uTLS ব্যবহারের পরামর্শ দেওয়া হয় না। TLS ফিঙ্গারপ্রিন্টিং প্রতিরোধের জন্য এর পরিবর্তে NaiveProxy ব্যবহার করুন।

#### 1.12.23

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-rc.5

* NaiveProxy আউটবাউন্ডে `mipsle`, `mips64le`, `riscv64` ও `loong64` সমর্থন যুক্ত করা হয়েছে

#### 1.12.22

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-rc.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.21

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-rc.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.20

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-rc.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.19

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-beta.8

* `auto_redirect`-এর জন্য ফলব্যাক রাউটিং রুল যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

সিস্টেমের ডিফল্ট রুলগুলির (32766: main, 32767: default) পরে পরীক্ষা করার জন্য একটি ফলব্যাক iproute2 রুল যোগ করা হয়েছে। ফলে সিস্টেম টেবিলগুলিতে কোনও রাউট না পেলে ট্র্যাফিক sing-box টেবিলে পাঠানো হয়।

`auto_redirect_iproute2_fallback_rule_index` দিয়ে রুলের ইনডেক্স কাস্টমাইজ করা যায় (ডিফল্ট 32768)।

#### 1.12.18

* `auto_redirect`-এর জন্য ফলব্যাক রাউটিং রুল যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

সিস্টেমের ডিফল্ট রুলগুলির (32766: main, 32767: default) পরে পরীক্ষা করার জন্য একটি ফলব্যাক iproute2 রুল যোগ করা হয়েছে। ফলে সিস্টেম টেবিলগুলিতে কোনও রাউট না পেলে ট্র্যাফিক sing-box টেবিলে পাঠানো হয়।

`auto_redirect_iproute2_fallback_rule_index` দিয়ে রুলের ইনডেক্স কাস্টমাইজ করা যায় (ডিফল্ট 32768)।

#### 1.13.0-beta.6

* uTLS v1.8.2-এ আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এই আপডেটে Chrome 120+ ফিঙ্গারপ্রিন্টে প্যাডিং এক্সটেনশন অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে।

এছাড়াও uTLS ফিঙ্গারপ্রিন্টিংয়ের দুর্বলতা নিয়ে ডকুমেন্টেশনে সতর্কবার্তা যোগ করা হয়েছে। স্থাপত্যগত মৌলিক সীমাবদ্ধতার কারণে সেন্সরশিপ এড়াতে uTLS ব্যবহারের পরামর্শ দেওয়া হয় না। TLS ফিঙ্গারপ্রিন্টিং প্রতিরোধের জন্য এর পরিবর্তে NaiveProxy ব্যবহার করুন।

#### 1.12.17

* uTLS v1.8.2-এ আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এই আপডেটে Chrome 120+ ফিঙ্গারপ্রিন্টে প্যাডিং এক্সটেনশন অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে।

এছাড়াও uTLS ফিঙ্গারপ্রিন্টিংয়ের দুর্বলতা নিয়ে ডকুমেন্টেশনে সতর্কবার্তা যোগ করা হয়েছে। স্থাপত্যগত মৌলিক সীমাবদ্ধতার কারণে সেন্সরশিপ এড়াতে uTLS ব্যবহারের পরামর্শ দেওয়া হয় না। TLS ফিঙ্গারপ্রিন্টিং প্রতিরোধের জন্য এর পরিবর্তে NaiveProxy ব্যবহার করুন।

#### 1.13.0-beta.5

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.16

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs)-এর মাধ্যমে কনফিগারেশন শেয়ার করার সুবিধা যুক্ত করা হয়েছে
* Android: Xposed-এর মাধ্যমে VPN শনাক্তকরণ প্রতিরোধের সুবিধা যুক্ত করা হয়েছে
* quic-go v0.59.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-beta.2

* ডায়াল ফিল্ডে `bind_address_no_port` অপশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

সোর্স অ্যাড্রেসে স্পষ্টভাবে বাইন্ড করার সময় Linux-এর `IP_BIND_ADDRESS_NO_PORT` সকেট অপশন ব্যবহার করার সুবিধা যোগ করা হয়েছে।

এর ফলে একাধিক সংযোগে একই সোর্স পোর্ট পুনর্ব্যবহার করা যায় এবং প্রক্সিতে একই সময়ে আরও বেশি সংযোগ পরিচালনা করা যায়।

[ডায়াল ফিল্ড](/configuration/shared/dial/#bind_address_no_port) দেখুন।

#### 1.13.0-beta.1

* Tailscale এন্ডপয়েন্টে সিস্টেম ইন্টারফেসের সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Tailscale এন্ডপয়েন্টে এখন সরাসরি ট্র্যাফিক পরিচালনা করার জন্য সিস্টেম TUN ইন্টারফেস তৈরি করা যায়।

[Tailscale এন্ডপয়েন্ট](/configuration/endpoint/tailscale/#system_interface) দেখুন।

#### 1.12.15

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.36

* quic-go v0.57.1-এ ডাউনগ্রেড করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.35

* `auto_redirect`-এর জন্য প্রি-ম্যাচ সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`auto_redirect` দিয়ে এখন রাউটিং রুল অনুযায়ী নির্দিষ্ট সংযোগের ক্ষেত্রে sing-box এড়িয়ে যেতে পারেন।

এই সুবিধার জন্য নতুন `bypass` রুল অ্যাকশন চালু করা হয়েছে। প্রি-ম্যাচের সময় রুলটি মিললে sing-box এড়িয়ে সরাসরি সংযোগ করা হয়।

এই সুবিধার জন্য Linux-এ `auto_redirect` সক্রিয় থাকা প্রয়োজন।

[প্রি-ম্যাচ](/configuration/shared/pre-match/) ও [রুল অ্যাকশন](/configuration/route/rule_action/#bypass) দেখুন।

#### 1.13.0-alpha.34

* Chrome Root Store সার্টিফিকেট অপশন যুক্ত করা হয়েছে **1**
* ACME DNS-01 চ্যালেঞ্জ প্রোভাইডারগুলির জন্য নতুন অপশন যুক্ত করা হয়েছে **2**
* Linux ও Windows-এ Wi-Fi-এর অবস্থা জানার সুবিধা যুক্ত করা হয়েছে **3**
* naiveproxy 143.0.7499.109-এ আপডেট করা হয়েছে
* quic-go v0.58.0-এ আপডেট করা হয়েছে
* tailscale v1.92.4-এ আপডেট করা হয়েছে
* go1.23-এর সমর্থন বন্ধ করা হয়েছে **4**
* Android 5.0-এর সমর্থন বন্ধ করা হয়েছে **5**

**1**:

সার্টিফিকেট স্টোরের অপশন হিসেবে `mozilla`-এর পাশাপাশি `chrome` যোগ করা হয়েছে। উভয় স্টোর থেকেই চীনভিত্তিক CA সার্টিফিকেট বাদ দেওয়া হয়।

[সার্টিফিকেট](/configuration/certificate/#store) দেখুন।

**2**:

[DNS-01 চ্যালেঞ্জ](/configuration/shared/dns01_challenge/) দেখুন।

**3**:

sing-box দিয়ে এখন Linux ও Windows-এ Wi-Fi-এর অবস্থা পর্যবেক্ষণ করা যায়। ফলে `wifi_ssid` ও `wifi_bssid` অনুযায়ী রাউটিং রুল ব্যবহার করা যায়।

[Wi-Fi-এর অবস্থা](/configuration/shared/wifi-state/) দেখুন।

**4**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.13.0 কম্পাইল করতে কমপক্ষে Go 1.24 প্রয়োজন।

**5**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.13.0 হবে Android 5.0 সমর্থনকারী শেষ সংস্করণ এবং শুধুমাত্র পৃথক লিগ্যাসি বিল্ডে (`-legacy-android-5` সাফিক্সযুক্ত) এই সমর্থন পাওয়া যাবে।

Termux-এর জন্য Android 7.0 বা পরবর্তী সংস্করণ প্রয়োজন হওয়ায় স্ট্যান্ডঅ্যালোন বাইনারির জন্য ন্যূনতম Android সংস্করণ বাড়িয়ে Android 6.0 করা হয়েছে।

#### 1.12.14

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.33

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.32

* NaiveProxy আউটবাউন্ড থেকে `certificate_public_key_sha256` অপশন সরানো হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

স্ব-স্বাক্ষরিত সার্টিফিকেট ব্যবহার করলে ট্র্যাফিকের আচরণ এতটাই বদলে যায় যে ট্র্যাফিক বিশ্লেষণ প্রতিরোধের যে উদ্দেশ্যে NaiveProxy তৈরি হয়েছে তা ব্যর্থ হয়। এই কারণে এবং রক্ষণাবেক্ষণের খরচের কথা বিবেচনা করে, স্ব-স্বাক্ষরিত সার্টিফিকেটের ব্যবহার সহজ করতে তৈরি `certificate_public_key_sha256`-এর সমর্থন বজায় রাখার আর কোনও যুক্তি নেই।

#### 1.13.0-alpha.31

* NaiveProxy আউটবাউন্ডে QUIC সমর্থন যুক্ত করা হয়েছে **1**
* NaiveProxy-এর জন্য QUIC কনজেশন কন্ট্রোল অপশন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

NaiveProxy আউটবাউন্ডে এখন QUIC সমর্থিত।

[NaiveProxy আউটবাউন্ড](/configuration/outbound/naive/#quic) দেখুন।

**2**:

NaiveProxy ইনবাউন্ড ও আউটবাউন্ডে এখন BBR ও BBRv2 সহ QUIC কনজেশন কন্ট্রোল অ্যালগরিদম কনফিগার করা যায়।

[NaiveProxy ইনবাউন্ড](/configuration/inbound/naive/#quic_congestion_control) ও [NaiveProxy আউটবাউন্ড](/configuration/outbound/naive/#quic_congestion_control) দেখুন।

#### 1.13.0-alpha.30

* NaiveProxy আউটবাউন্ডে ECH সমর্থন যুক্ত করা হয়েছে **1**
* `tls.ech.query_server_name` অপশন যুক্ত করা হয়েছে **2**
* Windows-এ NaiveProxy আউটবাউন্ডের সমস্যা সমাধান করা হয়েছে **3**
* OpenAI Codex Multiplexer সার্ভিস যুক্ত করা হয়েছে **4**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[NaiveProxy আউটবাউন্ড](/configuration/outbound/naive/#tls) দেখুন।

**2**:

[TLS](/configuration/shared/tls/#query_server_name) দেখুন।

**3**:

এখন প্রতিটি Windows রিলিজে `libcronet.dll` থাকে। এই ফাইলটি `sing-box.exe`-এর ডিরেক্টরিতে বা `PATH`-এ তালিকাভুক্ত কোনও ডিরেক্টরিতে রাখুন।

**4**:

[OCM](/configuration/service/ocm) দেখুন।

#### 1.13.0-alpha.29

* NaiveProxy আউটবাউন্ডে UDP over TCP সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[NaiveProxy আউটবাউন্ড](/configuration/outbound/naive/#udp_over_tcp) দেখুন।

#### 1.13.0-alpha.28

* NaiveProxy আউটবাউন্ড যুক্ত করা হয়েছে **1**
* ডায়াল ফিল্ডে `disable_tcp_keep_alive`, `tcp_keep_alive` ও `tcp_keep_alive_interval` অপশন যুক্ত করা হয়েছে **2**
* TCP কিপ-অ্যালাইভের ডিফল্ট প্রাথমিক সময়সীমা 10 মিনিট থেকে কমিয়ে 5 মিনিট করা হয়েছে
* quic-go v0.57.1-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

শুধু Apple প্ল্যাটফর্ম, Android, Windows ও কিছু Linux আর্কিটেকচারে উপলব্ধ।

[NaiveProxy আউটবাউন্ড](/configuration/outbound/naive/) দেখুন।

**2**:

[ডায়াল ফিল্ড](/configuration/shared/dial/#tcp_keep_alive) দেখুন।

* __দুঃখের বিষয়, অপ্রযুক্তিগত কারণে আমরা বর্তমানে macOS ক্লায়েন্টের স্ট্যান্ডঅ্যালোন সংস্করণ নোটারাইজ করতে পারছি না। সিস্টেম এক্সটেনশন কাজ করার জন্য স্বাক্ষরের প্রয়োজন হয় বলে এর প্রকাশ আপাতত বন্ধ রাখতে হয়েছে।__

__আমরা App Store-এ প্রকাশের সমস্যা মিটিয়ে নতুন স্ট্যান্ডঅ্যালোন ডেস্কটপ ক্লায়েন্ট চালু করার পরিকল্পনা করছি। ততদিন পর্যন্ত শুধু TestFlight-এ ক্লায়েন্টগুলি পাওয়া যাবে (যদি না আপনি Apple Developer Program-এর সদস্য হন এবং সোর্স কোড থেকে কম্পাইল করেন)।__

#### 1.12.13

* Naive ইনবাউন্ডের সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

__দুঃখের বিষয়, অপ্রযুক্তিগত কারণে আমরা বর্তমানে macOS ক্লায়েন্টের স্ট্যান্ডঅ্যালোন সংস্করণ নোটারাইজ করতে পারছি না। সিস্টেম এক্সটেনশন কাজ করার জন্য স্বাক্ষরের প্রয়োজন হয় বলে এর প্রকাশ আপাতত বন্ধ রাখতে হয়েছে।__

__আমরা App Store-এ প্রকাশের সমস্যা মিটিয়ে নতুন স্ট্যান্ডঅ্যালোন ডেস্কটপ ক্লায়েন্ট চালু করার পরিকল্পনা করছি। ততদিন পর্যন্ত শুধু TestFlight-এ ক্লায়েন্টগুলি পাওয়া যাবে (যদি না আপনি Apple Developer Program-এর সদস্য হন এবং সোর্স কোড থেকে কম্পাইল করেন)।__

#### 1.12.12

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.26

* quic-go v0.55.0-এ আপডেট করা হয়েছে
* Hysteria2-এ মেমরি লিকের সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.11

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.24

* Claude Code Multiplexer সার্ভিস যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

CCM (Claude Code Multiplexer) সার্ভিসের মাধ্যমে কাস্টম টোকেন ব্যবহার করে দূর থেকে আপনার স্থানীয় Claude Code সাবস্ক্রিপশন অ্যাক্সেস করতে পারেন। ফলে রিমোট ক্লায়েন্টে OAuth প্রমাণীকরণের প্রয়োজন হয় না।

[CCM](/configuration/service/ccm) দেখুন।

#### 1.13.0-alpha.23

* MPTCP-এর সাথে সামঞ্জস্যজনিত সমস্যা সমাধান করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

সামঞ্জস্যজনিত সমস্যা মেটাতে `auto_redirect` এখন ডিফল্টভাবে MPTCP সংযোগ প্রত্যাখ্যান করে। তবে নতুন `exclude_mptcp` অপশন দিয়ে এর পরিবর্তে sing-box এড়িয়ে যাওয়ার ব্যবস্থা করতে পারেন।

[TUN](/configuration/inbound/tun/#exclude_mptcp) দেখুন।

#### 1.13.0-alpha.22

* uTLS v1.8.1-এ আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এই আপডেটে একটি গুরুতর সমস্যা সমাধান করা হয়েছে, যার ফলে অনুকরণ করা Chrome ফিঙ্গারপ্রিন্ট শনাক্ত হয়ে যেতে পারত। <https://github.com/refraction-networking/utls/pull/375> দেখুন।

#### 1.12.10

* uTLS v1.8.1-এ আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এই আপডেটে একটি গুরুতর সমস্যা সমাধান করা হয়েছে, যার ফলে অনুকরণ করা Chrome ফিঙ্গারপ্রিন্ট শনাক্ত হয়ে যেতে পারত। <https://github.com/refraction-networking/utls/pull/375> দেখুন।

#### 1.13.0-alpha.21

* ক্লায়েন্ট অপশনে mTLS সমর্থন অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

[TLS](/configuration/shared/tls/) দেখুন।

#### 1.12.9

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.16

* TLS অপশনে কার্ভের অগ্রাধিকার, পিন করা পাবলিক কী-এর SHA256 ও mTLS যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

[TLS](/configuration/shared/tls/) দেখুন।

#### 1.13.0-alpha.15

* quic-go v0.54.0-এ আপডেট করা হয়েছে
* gVisor v20250811-এ আপডেট করা হয়েছে
* Tailscale v1.86.5-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.8

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.11

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.5

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.13.0-alpha.10

* kTLS সমর্থন উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

kTLS এখন uTLS ছাড়া অন্যান্য কাস্টম TLS ইমপ্লিমেন্টেশনের সাথেও সামঞ্জস্যপূর্ণ।

#### 1.12.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.0

* DNS সার্ভারগুলি পুনর্গঠন করা হয়েছে **1**
* ডোমেইন রিজলভার অপশন যুক্ত করা হয়েছে**2**
* রাউট অপশন ও আউটবাউন্ড TLS অপশনে TLS ফ্র্যাগমেন্ট ও রেকর্ড ফ্র্যাগমেন্টের সমর্থন যুক্ত করা হয়েছে **3**
* সার্টিফিকেট অপশন যুক্ত করা হয়েছে **4**
* Tailscale এন্ডপয়েন্ট ও DNS সার্ভার যুক্ত করা হয়েছে **5**
* go1.22-এর সমর্থন বন্ধ করা হয়েছে **6**
* AnyTLS প্রোটোকল যুক্ত করা হয়েছে **7**
* স্ট্যান্ডার্ড লাইব্রেরির ECH ইমপ্লিমেন্টেশনে স্থানান্তর করা হয়েছে **8**
* NTP স্নিফার যুক্ত করা হয়েছে **9**
* ShadowTLS ইনবাউন্ডে ওয়াইল্ডকার্ড SNI সমর্থন যুক্ত করা হয়েছে **10**
* `auto_redirect` উন্নত করা হয়েছে **11**
* লিসেনারগুলির জন্য নিয়ন্ত্রণের অপশন যুক্ত করা হয়েছে **12**
* DERP সার্ভিস যুক্ত করা হয়েছে **13**
* Resolved সার্ভিস ও DNS সার্ভার যুক্ত করা হয়েছে **14**
* SSM API সার্ভিস যুক্ত করা হয়েছে **15**
* TUN-এর জন্য লুপব্যাক অ্যাড্রেসের সমর্থন যুক্ত করা হয়েছে **16**
* Apple প্ল্যাটফর্মে TUN-এর পারফরম্যান্স উন্নত করা হয়েছে **17**
* quic-go v0.52.0-এ আপডেট করা হয়েছে
* gVisor 20250319.0-এ আপডেট করা হয়েছে
* স্টোরগুলিতে গ্রাফিক্যাল ক্লায়েন্টের অবস্থা সংক্রান্ত তথ্য আপডেট করা হয়েছে **18**

**1**:

পারফরম্যান্স ও স্কেল করার ক্ষমতা বাড়াতে DNS সার্ভারগুলি পুনর্গঠন করা হয়েছে।

[DNS সার্ভার](/configuration/dns/server/) দেখুন।

মাইগ্রেশনের জন্য [নতুন DNS সার্ভার ফরম্যাটে মাইগ্রেট করুন](/migration/#নতুন-dns-সার্ভার-ফরম্যাটে-মাইগ্রেট-করুন-migrate-to-new-dns-server-formats) দেখুন।

sing-box 1.14.0-এ পুরানো ফরম্যাটের সমর্থন সরানো হবে।

**2**:

লিগ্যাসি `outbound` DNS রুলগুলি অপ্রচলিত ঘোষণা করা হয়েছে। এগুলির পরিবর্তে নতুন `domain_resolver` অপশন ব্যবহার করা যায়।

[ডায়াল ফিল্ড](/configuration/shared/dial/#domain_resolver) ও [রাউট](/configuration/route/#default_domain_resolver) দেখুন।

মাইগ্রেশনের জন্য [আউটবাউন্ড DNS রুল আইটেমগুলি ডোমেইন রিজলভারে মাইগ্রেট করুন](/migration/#outbound-dns-রুল-আইটেমগুলি-ডোমেইন-রিজলভারে-মাইগ্রেট-করুন-migrate-outbound-dns-rule-items-to-domain-resolver) দেখুন।

**3**:

[রাউট অ্যাকশন](/configuration/route/rule_action/#tls_fragment) ও [TLS](/configuration/shared/tls/) দেখুন।

**4**:

নতুন সার্টিফিকেট অপশন দিয়ে আপনি বিশ্বস্ত X509 CA সার্টিফিকেটের ডিফল্ট তালিকা পরিচালনা করতে পারেন।

সিস্টেম সার্টিফিকেট তালিকার ক্ষেত্রে Go-তে Android-এর বিশ্বস্ত সার্টিফিকেটগুলি সঠিকভাবে পড়তে না পারার সমস্যা সমাধান করা হয়েছে।

এর পরিবর্তে আপনি Mozilla Included List ব্যবহার করতে পারেন বা নিজেই বিশ্বস্ত সার্টিফিকেট যোগ করতে পারেন।

[সার্টিফিকেট](/configuration/certificate/) দেখুন।

**5**:

[Tailscale](/configuration/endpoint/tailscale/) দেখুন।

**6**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.12.0 কম্পাইল করতে কমপক্ষে Go 1.23 প্রয়োজন।

Windows 7 ব্যবহারকারীদের জন্য লিগ্যাসি বাইনারিগুলি এখনও Go 1.23 ও [MetaCubeX/go](https://github.com/MetaCubeX/go)-এর প্যাচ দিয়ে কম্পাইল করা হচ্ছে।

**7**:

নতুন AnyTLS প্রোটোকলে TLS প্রক্সি ট্র্যাফিকের স্বতন্ত্র বৈশিষ্ট্য কমানো যায় বলে দাবি করা হয়েছে। এতে মাল্টিপ্লেক্সিংয়ের নতুন পদ্ধতিও রয়েছে।

[AnyTLS ইনবাউন্ড](/configuration/inbound/anytls/) ও [AnyTLS আউটবাউন্ড](/configuration/outbound/anytls/) দেখুন।

**8**:

[TLS](/configuration/shared/tls) দেখুন।

`with_ech` বিল্ড ট্যাগটির আর প্রয়োজন নেই বলে এটি সরানো হয়েছে।

**9**:

[প্রোটোকল স্নিফিং](/configuration/route/sniff/) দেখুন।

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) দেখুন।

**11**:

`auto_redirect` দিয়ে এখন TUN ও Docker ব্রিজ নেটওয়ার্কের মধ্যে সামঞ্জস্যজনিত সমস্যা মেটানো যায়। [TUN](/configuration/inbound/tun/#auto_redirect) দেখুন।

**12**:

লিসেন ফিল্ডে এখন `bind_interface`, `routing_mark` ও `reuse_addr` সেট করতে পারেন।

[লিসেন ফিল্ড](/configuration/shared/listen/) দেখুন।

**13**:

DERP সার্ভিস হল [derper](https://pkg.go.dev/tailscale.com/cmd/derper)-এর মতো একটি Tailscale DERP সার্ভার।

[DERP সার্ভিস](/configuration/service/derp/) দেখুন।

**14**:

Resolved সার্ভিস হল systemd-resolved অনুকরণকারী DBUS সার্ভিস, যার মাধ্যমে অন্যান্য প্রোগ্রাম (যেমন NetworkManager) থেকে DNS সেটিংস গ্রহণ ও DNS রিজলভ করা যায়।

[Resolved সার্ভিস](/configuration/service/resolved/) ও [Resolved DNS সার্ভার](/configuration/dns/server/resolved/) দেখুন।

**15**:

SSM API সার্ভিস হল Shadowsocks সার্ভার পরিচালনার জন্য একটি RESTful API সার্ভার।

[SSM API সার্ভিস](/configuration/service/ssm-api/) দেখুন।

**16**:

TUN-এ এখন SideStore-এর StosVPN ইমপ্লিমেন্ট করা হয়েছে।

[TUN](/configuration/inbound/tun/#loopback_address) দেখুন।

**17**:

আমরা Apple প্ল্যাটফর্মে TUN ইনবাউন্ডের পারফরম্যান্স উল্লেখযোগ্যভাবে উন্নত করেছি, বিশেষ করে gVisor স্ট্যাকে।

নিচের ফলাফলগুলি M4 MacBook Pro-তে [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) দিয়ে পরীক্ষা করে পাওয়া গেছে।

| সংস্করণ | স্ট্যাক | MTU | আপলোড | ডাউনলোড |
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

App Store ও Play Store-এ আমাদের sing-box অ্যাপগুলি আপডেট করতে এখনও সমস্যা হচ্ছে। অ্যাপগুলি নতুন করে লিখে আবার জমা না দেওয়া পর্যন্ত সেগুলি আর ফিরিয়ে আনা যাবে না বলেই আমরা ধরে নিচ্ছি। তাই এই রিলিজের পর নতুন তথ্য না থাকলে আমরা আর এই বিজ্ঞপ্তি দেব না।

### 1.11.15

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.32

* Apple প্ল্যাটফর্মে TUN-এর পারফরম্যান্স উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

আমরা Apple প্ল্যাটফর্মে TUN ইনবাউন্ডের পারফরম্যান্স উল্লেখযোগ্যভাবে উন্নত করেছি, বিশেষ করে gVisor স্ট্যাকে।

### 1.11.14

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.24

* `tls_fragment` ও `tls_record_fragment` একসাথে সক্রিয় করার সুবিধা যুক্ত করা হয়েছে **1**
* TLS ক্লায়েন্ট কনফিগারেশনেও ফ্র্যাগমেন্ট অপশন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

শুধু ডিবাগ করার জন্য। রেকর্ড ফ্র্যাগমেন্টেশন কাজ করলে এটি বন্ধ রাখার পরামর্শ দেওয়া হচ্ছে।

[রাউট অ্যাকশন](/configuration/route/rule_action/#tls_fragment) দেখুন।

**2**:

[TLS](/configuration/shared/tls/) দেখুন।

#### 1.12.0-beta.23

* TUN-এর জন্য লুপব্যাক অ্যাড্রেসের সমর্থন যুক্ত করা হয়েছে **1**
* ssm-api-এর জন্য ক্যাশের সমর্থন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

TUN-এ এখন SideStore-এর StosVPN ইমপ্লিমেন্ট করা হয়েছে।

[TUN](/configuration/inbound/tun/#loopback_address) দেখুন।

**2**:

[SSM API সার্ভিস](/configuration/service/ssm-api/#cache_path) দেখুন।

#### 1.12.0-beta.21

* DERP সার্ভিসে `home` অপশন অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

derper-এর `-home` ফ্ল্যাগের মতোই এখন DERP হোম পেজে কী দেখানো হবে তা বেছে নিতে পারেন।

[DERP](/configuration/service/derp/#home) দেখুন।

### 1.11.13

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.17

* quic-go v0.52.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.0-beta.15

* DERP সার্ভিস যুক্ত করা হয়েছে **1**
* Resolved সার্ভিস ও DNS সার্ভার যুক্ত করা হয়েছে **2**
* SSM API সার্ভিস যুক্ত করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

DERP সার্ভিস হল [derper](https://pkg.go.dev/tailscale.com/cmd/derper)-এর মতো একটি Tailscale DERP সার্ভার।

[DERP সার্ভিস](/configuration/service/derp/) দেখুন।

**2**:

Resolved সার্ভিস হল systemd-resolved অনুকরণকারী DBUS সার্ভিস, যার মাধ্যমে অন্যান্য প্রোগ্রাম (যেমন NetworkManager) থেকে DNS সেটিংস গ্রহণ ও DNS রিজলভ করা যায়।

[Resolved সার্ভিস](/configuration/service/resolved/) ও [Resolved DNS সার্ভার](/configuration/dns/server/resolved/) দেখুন।

**3**:

SSM API সার্ভিস হল Shadowsocks সার্ভার পরিচালনার জন্য একটি RESTful API সার্ভার।

[SSM API সার্ভিস](/configuration/service/ssm-api/) দেখুন।

### 1.11.11

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.13

* TLS রেকর্ড ফ্র্যাগমেন্টের জন্য রাউট অপশন যুক্ত করা হয়েছে **1**
* Tailscale-এর জন্য বাদ পড়া `accept_routes` অপশন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[রাউট অ্যাকশন](/configuration/route/rule_action/#tls_record_fragment) দেখুন।

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) দেখুন।

#### 1.12.0-beta.10

* লিসেনারগুলির জন্য নিয়ন্ত্রণের অপশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

লিসেন ফিল্ডে এখন `bind_interface`, `routing_mark` ও `reuse_addr` সেট করতে পারেন।

[লিসেন ফিল্ড](/configuration/shared/listen/) দেখুন।

### 1.11.10

* `block` আউটবাউন্ডের অপ্রচলিত ঘোষণা প্রত্যাহার করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

সিলেক্টরে `block` আউটবাউন্ড ব্যবহারের বিকল্প এখনও নেই। তাই ভবিষ্যতে বিকল্প পাওয়া না যাওয়া পর্যন্ত আমরা আপাতত `block` আউটবাউন্ডের অপ্রচলিত ঘোষণা প্রত্যাহার করার সিদ্ধান্ত নিয়েছি।

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.9

* quic-go v0.51.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

### 1.11.9

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.5

* ত্রুটি সংশোধন এবং উন্নতি

### 1.11.8

* `auto_redirect` উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`auto_redirect` দিয়ে এখন TUN ও Docker ব্রিজ নেটওয়ার্কের মধ্যে সামঞ্জস্যজনিত সমস্যা মেটানো যায়। [TUN](/configuration/inbound/tun/#auto_redirect) দেখুন।

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.3

* ত্রুটি সংশোধন এবং উন্নতি

### 1.11.7

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-beta.1

* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`auto_redirect` দিয়ে এখন TUN ও Docker ব্রিজ নেটওয়ার্কের মধ্যে সামঞ্জস্যজনিত সমস্যা মেটানো যায়। [TUN](/configuration/inbound/tun/#auto_redirect) দেখুন।

### 1.11.6

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-alpha.19

* gVisor 20250319.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.0-alpha.18

* ShadowTLS ইনবাউন্ডে ওয়াইল্ডকার্ড SNI সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) দেখুন।

#### 1.12.0-alpha.17

* NTP স্নিফার যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[প্রোটোকল স্নিফিং](/configuration/route/sniff/) দেখুন।

#### 1.12.0-alpha.16

* `domain_resolver`-এর আচরণ পরিবর্তন করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

একটিমাত্র DNS সার্ভার কনফিগার করা থাকলে `route.default_domain_resolver` বা `outbound.domain_resolver` এখন ঐচ্ছিক।

[ডায়াল ফিল্ড](/configuration/shared/dial/#domain_resolver) দেখুন।

### 1.11.5

* ত্রুটি সংশোধন এবং উন্নতি

_পর্যালোচক ভুল করে সিদ্ধান্ত নিয়েছেন যে আমরা নিয়ম লঙ্ঘন করেছি। ফলে আমরা আপাতত App Store-এ sing-box অ্যাপগুলি আপডেট করতে পারছি না (TestFlight ব্যবহারকারীদের ওপর এর কোনও প্রভাব নেই)।_

#### 1.12.0-alpha.13

* `predefined` DNS সার্ভারকে DNS রুল অ্যাকশনে স্থানান্তর করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[DNS রুল অ্যাকশন](/configuration/dns/rule_action/#predefined) দেখুন।

### 1.11.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.0-alpha.11

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.0-alpha.10

* AnyTLS প্রোটোকল যুক্ত করা হয়েছে **1**
* `resolve` রাউট অ্যাকশন উন্নত করা হয়েছে **2**
* স্ট্যান্ডার্ড লাইব্রেরির ECH ইমপ্লিমেন্টেশনে স্থানান্তর করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন AnyTLS প্রোটোকলে TLS প্রক্সি ট্র্যাফিকের স্বতন্ত্র বৈশিষ্ট্য কমানো যায় বলে দাবি করা হয়েছে। এতে মাল্টিপ্লেক্সিংয়ের নতুন পদ্ধতিও রয়েছে।

[AnyTLS ইনবাউন্ড](/configuration/inbound/anytls/) ও [AnyTLS আউটবাউন্ড](/configuration/outbound/anytls/) দেখুন।

**2**:

DNS রাউট অ্যাকশনের মতো এখন `resolve` রাউট অ্যাকশনেও `disable_cache` ও অন্যান্য অপশন দেওয়া যায়। [রাউট অ্যাকশন](/configuration/route/rule_action) দেখুন।

**3**:

[TLS](/configuration/shared/tls) দেখুন।

`with_ech` বিল্ড ট্যাগটির আর প্রয়োজন নেই বলে এটি সরানো হয়েছে।

#### 1.12.0-alpha.7

* Tailscale DNS সার্ভার যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Tailscale](/configuration/dns/server/tailscale/) দেখুন।

#### 1.12.0-alpha.6

* Tailscale এন্ডপয়েন্ট যুক্ত করা হয়েছে **1**
* go1.22-এর সমর্থন বন্ধ করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Tailscale](/configuration/endpoint/tailscale/) দেখুন।

**2**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.12.0 কম্পাইল করতে কমপক্ষে Go 1.23 প্রয়োজন।

Windows 7 ব্যবহারকারীদের জন্য লিগ্যাসি বাইনারিগুলি এখনও Go 1.23 ও [MetaCubeX/go](https://github.com/MetaCubeX/go)-এর প্যাচ দিয়ে কম্পাইল করা হচ্ছে।

### 1.11.3

* ত্রুটি সংশোধন এবং উন্নতি

_কন্টিনিউয়াস ইন্টিগ্রেশন প্রক্রিয়ায় ত্রুটির কারণে ভুল বাইনারি প্রকাশিত হয়েছিল। এই সংস্করণটি দিয়ে 1.11.2 প্রতিস্থাপন করা হয়েছে।_

#### 1.12.0-alpha.5

* ত্রুটি সংশোধন এবং উন্নতি

### 1.11.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.0-alpha.2

* quic-go v0.49.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.12.0-alpha.1

* DNS সার্ভারগুলি পুনর্গঠন করা হয়েছে **1**
* ডোমেইন রিজলভার অপশন যুক্ত করা হয়েছে**2**
* TLS ফ্র্যাগমেন্টের জন্য রাউট অপশন যুক্ত করা হয়েছে **3**
* সার্টিফিকেট অপশন যুক্ত করা হয়েছে **4**

**1**:

পারফরম্যান্স ও স্কেল করার ক্ষমতা বাড়াতে DNS সার্ভারগুলি পুনর্গঠন করা হয়েছে।

[DNS সার্ভার](/configuration/dns/server/) দেখুন।

মাইগ্রেশনের জন্য [নতুন DNS সার্ভার ফরম্যাটে মাইগ্রেট করুন](/migration/#নতুন-dns-সার্ভার-ফরম্যাটে-মাইগ্রেট-করুন-migrate-to-new-dns-server-formats) দেখুন।

sing-box 1.14.0-এ পুরানো ফরম্যাটের সমর্থন সরানো হবে।

**2**:

লিগ্যাসি `outbound` DNS রুলগুলি অপ্রচলিত ঘোষণা করা হয়েছে। এগুলির পরিবর্তে নতুন `domain_resolver` অপশন ব্যবহার করা যায়।

[ডায়াল ফিল্ড](/configuration/shared/dial/#domain_resolver) ও [রাউট](/configuration/route/#default_domain_resolver) দেখুন।

মাইগ্রেশনের জন্য [আউটবাউন্ড DNS রুল আইটেমগুলি ডোমেইন রিজলভারে মাইগ্রেট করুন](/migration/#outbound-dns-রুল-আইটেমগুলি-ডোমেইন-রিজলভারে-মাইগ্রেট-করুন-migrate-outbound-dns-rule-items-to-domain-resolver) দেখুন।

**3**:

নতুন TLS ফ্র্যাগমেন্ট রাউট অপশন দিয়ে ফায়ারওয়াল এড়াতে TLS হ্যান্ডশেক একাধিক অংশে ভাগ করতে পারেন।

এই ফিচারটি **প্লেইনটেক্সট প্যাকেট ম্যাচিং**-নির্ভর সাধারণ ফায়ারওয়াল এড়ানোর জন্য তৈরি। বাস্তব সেন্সরশিপ এড়ানোর কাজে এটি ব্যবহার করা উচিত নয়।

পারফরম্যান্সের কথা মাথায় রেখে এটি তৈরি করা হয়নি। তাই সব সংযোগে প্রয়োগ না করে কেবল যেসব সার্ভারের নাম ব্লক করা হয়েছে বলে জানা আছে, সেগুলিতেই ব্যবহার করা উচিত।

[রাউট অ্যাকশন](/configuration/route/rule_action/#tls_fragment) দেখুন।

**4**:

নতুন সার্টিফিকেট অপশন দিয়ে আপনি বিশ্বস্ত X509 CA সার্টিফিকেটের ডিফল্ট তালিকা পরিচালনা করতে পারেন।

সিস্টেম সার্টিফিকেট তালিকার ক্ষেত্রে Go-তে Android-এর বিশ্বস্ত সার্টিফিকেটগুলি সঠিকভাবে পড়তে না পারার সমস্যা সমাধান করা হয়েছে।

এর পরিবর্তে আপনি Mozilla Included List ব্যবহার করতে পারেন বা নিজেই বিশ্বস্ত সার্টিফিকেট যোগ করতে পারেন।

[সার্টিফিকেট](/configuration/certificate/) দেখুন।

### 1.11.0

1.10-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* রুল অ্যাকশন চালু করা হয়েছে **1**
* TUN-এর সামঞ্জস্য উন্নত করা হয়েছে **3**
* রাউট অপশনগুলি রাউট অ্যাকশনের সাথে একীভূত করা হয়েছে **4**
* `network_type`, `network_is_expensive` ও `network_is_constrainted` রুল আইটেম যুক্ত করা হয়েছে **5**
* একাধিক নেটওয়ার্কে ডায়াল করার সুবিধা যুক্ত করা হয়েছে **6**
* `cache_capacity` DNS অপশন যুক্ত করা হয়েছে **7**
* `override_address` ও `override_port` রাউট অপশন যুক্ত করা হয়েছে **8**
* WireGuard আউটবাউন্ডকে এন্ডপয়েন্টে আপগ্রেড করা হয়েছে **9**
* WireGuard-এর জন্য UDP GSO সমর্থন যুক্ত করা হয়েছে
* GSO স্বয়ংক্রিয়ভাবে মানিয়ে নেওয়ার ব্যবস্থা করা হয়েছে **10**
* UDP টাইমআউট রাউট অপশন যুক্ত করা হয়েছে **11**
* Hysteria2-এর জন্য আরও মাস্কারেড অপশন যুক্ত করা হয়েছে **12**
* `rule-set merge` কমান্ড যুক্ত করা হয়েছে
* Hysteria2-এর জন্য পোর্ট হপিং সমর্থন যুক্ত করা হয়েছে **13**
* Hysteria2-এর `ignore_client_bandwidth`-এর আচরণ পরিবর্তন করা হয়েছে **14**

**1**:

নতুন রুল অ্যাকশনগুলি লিগ্যাসি ইনবাউন্ড ফিল্ড ও বিশেষ আউটবাউন্ড ফিল্ডের জায়গায় ব্যবহার করা হয়। প্রি-ম্যাচিংয়ের জন্যও এগুলি ব্যবহার করা যায় **2**।

[রুল](/configuration/route/rule/), [রুল অ্যাকশন](/configuration/route/rule_action/), [DNS রুল](/configuration/dns/rule/) ও [DNS রুল অ্যাকশন](/configuration/dns/rule_action/) দেখুন।

মাইগ্রেশনের জন্য [লিগ্যাসি বিশেষ আউটবাউন্ডগুলি রুল অ্যাকশনে মাইগ্রেট করুন](/migration/#লিগ্যাসি-বিশেষ-আউটবাউন্ডগুলি-রুল-অ্যাকশনে-মাইগ্রেট-করুন-migrate-legacy-special-outbounds-to-rule-actions), [লিগ্যাসি ইনবাউন্ড ফিল্ডগুলি রুল অ্যাকশনে মাইগ্রেট করুন](/migration/#লিগ্যাসি-ইনবাউন্ড-ফিল্ডগুলি-রুল-অ্যাকশনে-মাইগ্রেট-করুন-migrate-legacy-inbound-fields-to-rule-actions) ও [লিগ্যাসি DNS রাউট অপশনগুলি রুল অ্যাকশনে মাইগ্রেট করুন](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) দেখুন।

**2**:

Surge-এর প্রি-ম্যাচিংয়ের মতো।

বিশেষ করে TUN-এর সামঞ্জস্য বাড়াতে নতুন রুল অ্যাকশন দিয়ে সংযোগ স্থাপনের আগেই TCP সংযোগের ক্ষেত্রে TCP RST ও UDP প্যাকেটের ক্ষেত্রে ICMP পোর্ট আনরিচেবল পাঠিয়ে সংযোগ প্রত্যাখ্যান করতে পারেন।

[রুল অ্যাকশন](/configuration/route/rule_action/) দেখুন।

**3**:

`gvisor` TUN স্ট্যাক সক্রিয় থাকলে অনুরোধটি রাউটিংয়ের ধাপ পেরোলেও আউটবাউন্ড সংযোগ স্থাপনে ব্যর্থ হলে আর সংযোগ স্থাপনের প্রয়োজন হয় না। উত্তরে TCP RST পাঠানো হয়।

**4**:

DNS রাউট অ্যাকশনের রাউট অপশনগুলি আর অপ্রচলিত বলে গণ্য হবে না। [DNS রাউট অ্যাকশন](/configuration/dns/rule_action/) দেখুন।

এছাড়াও এখন রাউট অ্যাকশনে `udp_disable_domain_unmapping` ও `udp_connect` কনফিগার করা যায়। [রাউট অ্যাকশন](/configuration/route/rule_action/) দেখুন।

**5**:

গ্রাফিক্যাল ক্লায়েন্টে নতুন রাউটিং রুল আইটেম দিয়ে নেটওয়ার্কের ধরন (Wi-Fi, সেলুলার ইত্যাদি), নেটওয়ার্কটি ব্যয়বহুল কি না এবং কম ডেটা মোড সক্রিয় আছে কি না মেলাতে পারেন।

[রাউট রুল](/configuration/route/rule/), [DNS রাউট রুল](/configuration/dns/rule/) ও [হেডলেস রুল](/configuration/rule-set/headless-rule/) দেখুন।

**6**:

Surge-এর কৌশলের মতো।

নতুন অপশন দিয়ে একাধিক নেটওয়ার্ক ইন্টারফেস ব্যবহার করে সংযোগ করতে পারেন, একটি নির্দিষ্ট ধরনের ইন্টারফেসকে অগ্রাধিকার দিতে বা শুধু সেটিই ব্যবহার করতে পারেন এবং অন্য ইন্টারফেসে ফলব্যাক করার জন্য টাইমআউট কনফিগার করতে পারেন।

[ডায়াল ফিল্ড](/configuration/shared/dial/#network_strategy), [রুল অ্যাকশন](/configuration/route/rule_action/#network_strategy) ও [রাউট](/configuration/route/#default_network_strategy) দেখুন।

**7**:

[DNS](/configuration/dns/#cache_capacity) দেখুন।

**8**:

[রুল অ্যাকশন](/configuration/route/rule_action/#override_address) ও [গন্তব্য ওভাররাইড ফিল্ডগুলি রাউট অপশনে মাইগ্রেট করুন](/migration/#গন্তব্য-ওভাররাইড-ফিল্ডগুলি-রাউট-অপশনে-মাইগ্রেট-করুন-migrate-destination-override-fields-to-route-options) দেখুন।

**9**:

নতুন WireGuard এন্ডপয়েন্টে ইনবাউন্ড ও আউটবাউন্ডের সুবিধা একত্রিত করা হয়েছে। sing-box 1.13.0-এ পুরানো আউটবাউন্ডটি সরানো হবে।

[এন্ডপয়েন্ট](/configuration/endpoint/), [WireGuard এন্ডপয়েন্ট](/configuration/endpoint/wireguard/) ও [WireGuard আউটবাউন্ড ফিল্ডগুলি রাউট অপশনে মাইগ্রেট করুন](/migration/#wireguard-আউটবাউন্ড-এন্ডপয়েন্টে-মাইগ্রেট-করুন-migrate-wireguard-outbound-to-endpoint) দেখুন।

**10**:

WireGuard আউটবাউন্ড ও এন্ডপয়েন্টে GSO উপলব্ধ থাকলেই তা স্বয়ংক্রিয়ভাবে সক্রিয় হবে। [WireGuard আউটবাউন্ড](/configuration/outbound/wireguard/#gso) দেখুন।

TUN-এর জন্য GSO সরানো হয়েছে। [অপ্রচলিত ফিচার](/deprecated/#tun-এ-gso-অপশন-gso-option-in-tun) দেখুন।

**11**:

[রুল অ্যাকশন](/configuration/route/rule_action/#udp_timeout) দেখুন।

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) দেখুন।

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) দেখুন।

**14**:

`up_mbps` ও `down_mbps` সেট করা থাকলে `ignore_client_bandwidth` সক্রিয় করলে উল্টে ক্লায়েন্টগুলিকে BBR CC ব্যবহার করতে দেওয়া হয় না।

### 1.10.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-beta.20

* Hysteria2-এর `ignore_client_bandwidth`-এর আচরণ পরিবর্তন করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`up_mbps` ও `down_mbps` সেট করা থাকলে `ignore_client_bandwidth` সক্রিয় করলে উল্টে ক্লায়েন্টগুলিকে BBR CC ব্যবহার করতে দেওয়া হয় না।

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) দেখুন।

#### 1.11.0-beta.17

* Hysteria2-এর জন্য পোর্ট হপিং সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) দেখুন।

#### 1.11.0-beta.14

* রাউটে অন্তর্ভুক্ত বা বাদ দেওয়ার জন্য অ্যাড্রেস সেট যোগ করার সুবিধা যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`auto_redirect` সক্রিয় না থাকলে সরাসরি TUN রাউটে `route[_exclude]_address_set` যোগ করা হয় (`route[_exclude]_address`-এর সমতুল্য)।

মনে রাখবেন, Android VpnService বিপুল সংখ্যক রাউট সামলাতে না পারায় (DeadSystemException) এটি **Android গ্রাফিক্যাল ক্লায়েন্টে কাজ করে না**। তবে সব কমান্ড লাইন ক্লায়েন্ট ও Apple প্ল্যাটফর্মে ঠিকমতো কাজ করে।

[route_address_set](/configuration/inbound/tun/#route_address_set) ও [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) দেখুন।

#### 1.11.0-beta.12

* `rule-set merge` কমান্ড যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-beta.3

* Hysteria2-এর জন্য আরও মাস্কারেড অপশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) দেখুন।

#### 1.11.0-alpha.25

* quic-go v0.48.2-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-alpha.22

* UDP টাইমআউট রাউট অপশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[রুল অ্যাকশন](/configuration/route/rule_action/#udp_timeout) দেখুন।

#### 1.11.0-alpha.20

* WireGuard-এর জন্য UDP GSO সমর্থন যুক্ত করা হয়েছে
* GSO স্বয়ংক্রিয়ভাবে মানিয়ে নেওয়ার ব্যবস্থা করা হয়েছে **1**

**1**:

WireGuard আউটবাউন্ড ও এন্ডপয়েন্টে GSO উপলব্ধ থাকলেই তা স্বয়ংক্রিয়ভাবে সক্রিয় হবে। [WireGuard আউটবাউন্ড](/configuration/outbound/wireguard/#gso) দেখুন।

TUN-এর জন্য GSO সরানো হয়েছে। [অপ্রচলিত ফিচার](/deprecated/#tun-এ-gso-অপশন-gso-option-in-tun) দেখুন।

#### 1.11.0-alpha.19

* WireGuard আউটবাউন্ডকে এন্ডপয়েন্টে আপগ্রেড করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন WireGuard এন্ডপয়েন্টে ইনবাউন্ড ও আউটবাউন্ডের সুবিধা একত্রিত করা হয়েছে। sing-box 1.13.0-এ পুরানো আউটবাউন্ডটি সরানো হবে।

[এন্ডপয়েন্ট](/configuration/endpoint/), [WireGuard এন্ডপয়েন্ট](/configuration/endpoint/wireguard/) ও [WireGuard আউটবাউন্ড ফিল্ডগুলি রাউট অপশনে মাইগ্রেট করুন](/migration/#wireguard-আউটবাউন্ড-এন্ডপয়েন্টে-মাইগ্রেট-করুন-migrate-wireguard-outbound-to-endpoint) দেখুন।

### 1.10.2

* অপ্রচলিত ফিচারের জন্য সতর্কবার্তা যুক্ত করা হয়েছে
* HTTP/mixed ইনবাউন্ডে WebSocket সংযোগ প্রক্সি করার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-alpha.18

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-alpha.16

* `cache_capacity` DNS অপশন যুক্ত করা হয়েছে **1**
* `override_address` ও `override_port` রাউট অপশন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[DNS](/configuration/dns/#cache_capacity) দেখুন।

**2**:

[রুল অ্যাকশন](/configuration/route/rule_action/#override_address) ও [গন্তব্য ওভাররাইড ফিল্ডগুলি রাউট অপশনে মাইগ্রেট করুন](/migration/#গন্তব্য-ওভাররাইড-ফিল্ডগুলি-রাউট-অপশনে-মাইগ্রেট-করুন-migrate-destination-override-fields-to-route-options) দেখুন।

#### 1.11.0-alpha.15

* একাধিক নেটওয়ার্কে ডায়াল করার ব্যবস্থা উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন অপশন দিয়ে প্রয়োজন অনুযায়ী নেটওয়ার্কের কৌশল কনফিগার করতে পারেন।

[ডায়াল ফিল্ড](/configuration/shared/dial/#network_strategy), [রুল অ্যাকশন](/configuration/route/rule_action/#network_strategy) ও [রাউট](/configuration/route/#default_network_strategy) দেখুন।

#### 1.11.0-alpha.14

* একাধিক নেটওয়ার্কে ডায়াল করার সুবিধা যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Surge-এর কৌশলের মতো।

নতুন অপশন দিয়ে একাধিক নেটওয়ার্ক ইন্টারফেস ব্যবহার করে সংযোগ করতে পারেন, একটি নির্দিষ্ট ধরনের ইন্টারফেসকে অগ্রাধিকার দিতে বা শুধু সেটিই ব্যবহার করতে পারেন এবং অন্য ইন্টারফেসে ফলব্যাক করার জন্য টাইমআউট কনফিগার করতে পারেন।

[ডায়াল ফিল্ড](/configuration/shared/dial/#network_strategy), [রুল অ্যাকশন](/configuration/route/rule_action/#network_strategy) ও [রাউট](/configuration/route/#default_network_strategy) দেখুন।

#### 1.11.0-alpha.13

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-alpha.12

* রাউট অপশনগুলি রাউট অ্যাকশনের সাথে একীভূত করা হয়েছে **1**
* `network_type`, `network_is_expensive` ও `network_is_constrainted` রুল আইটেম যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

DNS রাউট অ্যাকশনের রাউট অপশনগুলি আর অপ্রচলিত বলে গণ্য হবে না। [DNS রাউট অ্যাকশন](/configuration/dns/rule_action/) দেখুন।

এছাড়াও এখন রাউট অ্যাকশনে `udp_disable_domain_unmapping` ও `udp_connect` কনফিগার করা যায়। [রাউট অ্যাকশন](/configuration/route/rule_action/) দেখুন।

**2**:

গ্রাফিক্যাল ক্লায়েন্টে নতুন রাউটিং রুল আইটেম দিয়ে নেটওয়ার্কের ধরন (Wi-Fi, সেলুলার ইত্যাদি), নেটওয়ার্কটি ব্যয়বহুল কি না এবং কম ডেটা মোড সক্রিয় আছে কি না মেলাতে পারেন।

[রাউট রুল](/configuration/route/rule/), [DNS রাউট রুল](/configuration/dns/rule/) ও [হেডলেস রুল](/configuration/rule-set/headless-rule/) দেখুন।

#### 1.11.0-alpha.9

* TUN-এর সামঞ্জস্য উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`gvisor` TUN স্ট্যাক সক্রিয় থাকলে অনুরোধটি রাউটিংয়ের ধাপ পেরোলেও আউটবাউন্ড সংযোগ স্থাপনে ব্যর্থ হলে আর সংযোগ স্থাপনের প্রয়োজন হয় না। উত্তরে TCP RST পাঠানো হয়।

#### 1.11.0-alpha.7

* রুল অ্যাকশন চালু করা হয়েছে **1**

**1**:

নতুন রুল অ্যাকশনগুলি লিগ্যাসি ইনবাউন্ড ফিল্ড ও বিশেষ আউটবাউন্ড ফিল্ডের জায়গায় ব্যবহার করা হয়। প্রি-ম্যাচিংয়ের জন্যও এগুলি ব্যবহার করা যায় **2**।

[রুল](/configuration/route/rule/), [রুল অ্যাকশন](/configuration/route/rule_action/), [DNS রুল](/configuration/dns/rule/) ও [DNS রুল অ্যাকশন](/configuration/dns/rule_action/) দেখুন।

মাইগ্রেশনের জন্য [লিগ্যাসি বিশেষ আউটবাউন্ডগুলি রুল অ্যাকশনে মাইগ্রেট করুন](/migration/#লিগ্যাসি-বিশেষ-আউটবাউন্ডগুলি-রুল-অ্যাকশনে-মাইগ্রেট-করুন-migrate-legacy-special-outbounds-to-rule-actions), [লিগ্যাসি ইনবাউন্ড ফিল্ডগুলি রুল অ্যাকশনে মাইগ্রেট করুন](/migration/#লিগ্যাসি-ইনবাউন্ড-ফিল্ডগুলি-রুল-অ্যাকশনে-মাইগ্রেট-করুন-migrate-legacy-inbound-fields-to-rule-actions) ও [লিগ্যাসি DNS রাউট অপশনগুলি রুল অ্যাকশনে মাইগ্রেট করুন](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) দেখুন।

**2**:

Surge-এর প্রি-ম্যাচিংয়ের মতো।

বিশেষ করে TUN-এর সামঞ্জস্য বাড়াতে নতুন রুল অ্যাকশন দিয়ে সংযোগ স্থাপনের আগেই TCP সংযোগের ক্ষেত্রে TCP RST ও UDP প্যাকেটের ক্ষেত্রে ICMP পোর্ট আনরিচেবল পাঠিয়ে সংযোগ প্রত্যাখ্যান করতে পারেন।

[রুল অ্যাকশন](/configuration/route/rule_action/) দেখুন।

#### 1.11.0-alpha.6

* quic-go v0.48.1-এ আপডেট করা হয়েছে
* TUN-এর গেটওয়ে এখন সঠিকভাবে সেট করা হয়
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-alpha.2

* অপ্রচলিত ফিচার ব্যবহার করলে সতর্কবার্তা দেখানোর ব্যবস্থা করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.11.0-alpha.1

* quic-go v0.48.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

### 1.10.1

* ত্রুটি সংশোধন এবং উন্নতি

### 1.10.0

1.9-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* অটো-রিডাইরেক্ট চালু করা হয়েছে **1**
* AdGuard DNS Filter সমর্থন যুক্ত করা হয়েছে **2**
* TUN অ্যাড্রেস ফিল্ডগুলি একীভূত করা হয়েছে **3**
* `auto-route` ও `auto-redirect`-এর জন্য কাস্টম অপশন যুক্ত করা হয়েছে **4**
* go1.18 ও go1.19-এর সমর্থন বন্ধ করা হয়েছে **5**
* JSON কনফিগারেশনে শেষ আইটেমের পরে কমা ব্যবহারের সুবিধা যুক্ত করা হয়েছে
* স্নিফারগুলি উন্নত করা হয়েছে **6**
* নতুন `inline` ধরনের রুল সেট যুক্ত করা হয়েছে **7**
* Clash API-এর জন্য অ্যাক্সেস নিয়ন্ত্রণের অপশন যুক্ত করা হয়েছে **8**
* `rule_set_ip_cidr_accept_empty` DNS অ্যাড্রেস ফিল্টার রুল আইটেম যুক্ত করা হয়েছে **9**
* স্থানীয় রুল সেট স্বয়ংক্রিয়ভাবে রিলোড করার সুবিধা যুক্ত করা হয়েছে
* fsnotify ব্যবহারের পদ্ধতি আপডেট করা হয়েছে **10**
* `rule-set match` কমান্ডে IP অ্যাড্রেসের সমর্থন যুক্ত করা হয়েছে
* `rule-set decompile` কমান্ড যুক্ত করা হয়েছে
* `process_path_regex` রুল আইটেম যুক্ত করা হয়েছে
* uTLS v1.6.7-এ আপডেট করা হয়েছে **11**
* রুল সেটের মেমরি ব্যবহার অপ্টিমাইজ করা হয়েছে **12**

**1**:

নতুন অটো-রিডাইরেক্ট ফিচারের মাধ্যমে প্রক্সির পারফরম্যান্স বাড়াতে TUN-এ সংযোগ রিডাইরেক্ট করার ব্যবস্থা স্বয়ংক্রিয়ভাবে কনফিগার করা যায়।

অটো-রিডাইরেক্ট সক্রিয় থাকলে নতুন রাউট অ্যাড্রেস সেট অপশন দিয়ে নির্দিষ্ট রুল সেট থেকে গন্তব্যের IP CIDR রুলগুলি স্বয়ংক্রিয়ভাবে ফায়ারওয়ালে কনফিগার করতে পারেন।

পারফরম্যান্স বাড়াতে নির্দিষ্ট করা বা নির্দিষ্ট না করা গন্তব্যের ট্র্যাফিক sing-box-এর রাউট এড়িয়ে যাবে (যেমন রাউটারে সরাসরি ট্র্যাফিকের হার্ডওয়্যার অফলোডিং চালু রাখা)।

[TUN](/configuration/inbound/tun) দেখুন।

**2**:

নতুন ফিচারের মাধ্যমে AdGuard Home ছাড়াই sing-box-এ AdGuard DNS Filter তালিকা ব্যবহার করতে পারেন।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) দেখুন।

**3**:

[মাইগ্রেশন](/migration/#tun-অ্যাড্রেস-ফিল্ডগুলি-একীভূত-করা-হয়েছে-tun-address-fields-are-merged) দেখুন।

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ও [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) দেখুন।

**5**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.10.0 কম্পাইল করতে কমপক্ষে Go 1.20 প্রয়োজন।

**6**:

BitTorrent, DTLS, RDP ও SSH স্নিফার যোগ করা হয়েছে।

QUIC স্নিফার দিয়ে এখন Chromium-এর অনুরোধ থেকে সঠিকভাবে সার্ভারের নাম বের করা যায় এবং Chromium, Safari, Firefox ও quic-go (Chrome-এর ছদ্মবেশে থাকা uquic সহ)-এর মতো বহুল ব্যবহৃত QUIC ক্লায়েন্ট শনাক্ত করা যায়।

**7**:

নতুন inline ধরনের [রুল সেটে](/configuration/rule-set/) (যা এখন ডিফল্টও) আলাদা রুল সেট ফাইল তৈরি না করে সরাসরি হেডলেস রুল লিখতে পারেন।

**8**:

নতুন অ্যাক্সেস নিয়ন্ত্রণ অপশন দিয়ে স্থানীয় নেটওয়ার্কে Clash ড্যাশবোর্ডগুলিকে Clash API অ্যাক্সেস করার অনুমতি দিতে পারেন। সবাইকে অনুমতি দেওয়ার পরিবর্তে কোন কোন ওয়েবসাইট API অ্যাক্সেস করতে পারবে তাও নিজে ঠিক করে দিতে পারেন।

[Clash API](/configuration/experimental/clash-api/) দেখুন।

**9**:

[DNS রুল](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) দেখুন।

**10**:

sing-box-এ এখন fsnotify সঠিকভাবে ব্যবহার করা হয়। লক্ষ্য ফাইল মুছে ফেলা হলে বা নাম পরিবর্তনের মাধ্যমে (যেমন `mv` দিয়ে) আবার তৈরি করা হলে আর পর্যবেক্ষণ বন্ধ করা হয় না।

এটি `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ও `rule_set.path` সহ রিলোড সমর্থনকারী সব পাথ অপশনের ক্ষেত্রে প্রযোজ্য।

**11**:

কিছু লিগ্যাসি Chrome ফিঙ্গারপ্রিন্ট সরানো হয়েছে। এগুলির পরিবর্তে chrome ব্যবহার করা হবে। [utls](/configuration/shared/tls#utls) দেখুন।

**12**:

[সোর্স ফরম্যাট](/configuration/rule-set/source-format/#version) দেখুন।

### 1.9.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-beta.11

* uTLS v1.6.7-এ আপডেট করা হয়েছে **1**

**1**:

কিছু লিগ্যাসি Chrome ফিঙ্গারপ্রিন্ট সরানো হয়েছে। এগুলির পরিবর্তে chrome ব্যবহার করা হবে। [utls](/configuration/shared/tls#utls) দেখুন।

#### 1.10.0-beta.10

* `process_path_regex` রুল আইটেম যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

_সম্ভবত Apple-এর নিরাপত্তা নীতি বদলানোর কারণে sing-box-এর macOS স্ট্যান্ডঅ্যালোন সংস্করণগুলি (>=1.9.5/<1.10.0-beta.11) এখন কোনও বার্তা না দেখিয়েই চালু হতে ব্যর্থ হচ্ছে। চালু করতে সিস্টেম এক্সটেনশনকে নিজে থেকে **Full Disk Access** অনুমতি দিতে হবে। ভবিষ্যৎ সংস্করণগুলিতে আমরা ব্যবহারকারীদের এ বিষয়ে জানাব।_

### 1.9.6

* ত্রুটি সংশোধন এবং উন্নতি

### 1.9.5

* quic-go v0.47.0-এ আপডেট করা হয়েছে
* ডাইরেক্ট ডায়ালারে ডোমেইন রিজলভ না হওয়ার সমস্যা সমাধান করা হয়েছে
* খালি DNS ক্যাশ পাওয়ার সময় ত্রুটি ফেরত না দেওয়ার সমস্যা সমাধান করা হয়েছে
* go1.23 দিয়ে বিল্ড করার সমস্যা সমাধান করা হয়েছে
* স্ট্রিম স্নিফারের সমস্যা সমাধান করা হয়েছে
* clash-api-এ ভুল রিডাইরেক্টের সমস্যা সমাধান করা হয়েছে
* WireGuard ইভেন্ট চ্যানেল লিকের সমস্যা সমাধান করা হয়েছে
* ক্যাশ করা সংযোগে রিড ডেডলাইন হারিয়ে যাওয়ার সমস্যা সমাধান করা হয়েছে
* Windows-এ সংযোগ বিচ্ছিন্ন ইন্টারফেস ডিফল্ট হিসেবে বেছে নেওয়ার সমস্যা সমাধান করা হয়েছে
* Apple প্ল্যাটফর্মের ক্লায়েন্টগুলির বান্ডল আইডেন্টিফায়ার আপডেট করা হয়েছে **1**

**1**:

[মাইগ্রেশন](/migration/#apple-প্ল্যাটফর্মের-ক্লায়েন্টগুলিতে-bundle-identifier-আপডেট-bundle-identifier-updates-in-apple-platform-clients) দেখুন।

আমরা এখনও সব sing-box অ্যাপ App Store-এ ফিরিয়ে আনার কাজ করছি। এক সপ্তাহের মধ্যে এটি শেষ হওয়া উচিত (App Store-এ SFI ও TestFlight-এ অন্যান্য অ্যাপ ইতিমধ্যেই পাওয়া যাচ্ছে)।

#### 1.10.0-beta.8

* ত্রুটি সংশোধন এবং উন্নতি

_একজন ইন্টারনেট ব্যবহারকারীর সহায়তায় আমরা sing-box অ্যাপগুলি App Store-এ ফিরিয়ে আনার কাজ করছি। এক মাসের মধ্যে এটি শেষ হওয়া উচিত (ইতিমধ্যেই TestFlight-এ পাওয়া যাচ্ছে)।_

#### 1.10.0-beta.7

* quic-go v0.47.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-beta.6

* RDP স্নিফার যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/)-এর জন্য PNA সমর্থন যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-beta.3

* SSH স্নিফার যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-beta.2

* go1.23 দিয়ে বিল্ড করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

### 1.9.4

* quic-go v0.46.0-এ আপডেট করা হয়েছে
* Hysteria2-এর BBR কনজেশন কন্ট্রোল আপডেট করা হয়েছে
* ডোমেইন কৌশল অনুযায়ী HTTPS ipv4hint/ipv6hint ফিল্টার করা হয়
* Android-এ প্রসেস রুল ব্যবহার করলে ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* অ্যাড্রেস ফিল্টার রুলে IP ছাড়া অন্য কোয়েরি গৃহীত হওয়ার সমস্যা সমাধান করা হয়েছে
* Shadowsocks AEAD মাল্টি-ইউজার ইনবাউন্ডের UDP সার্ভারের সমস্যা সমাধান করা হয়েছে
* V2Ray QUIC ট্রান্সপোর্টের ডিফল্ট নেক্সট প্রোটোকলগুলি ঠিক করা হয়েছে
* পোর্ট রেঞ্জ কনফিগারেশন অপশনের ডিফল্ট শেষ মান ঠিক করা হয়েছে
* V2Ray ট্রান্সপোর্ট রিসেট করার সমস্যা সমাধান করা হয়েছে
* রুল সেটে `domain_suffix`-এর জন্য একই কী একাধিকবার তৈরি হওয়ায় প্যানিকের সমস্যা সমাধান করা হয়েছে
* স্নিফিংয়ের সময় UDP সংযোগ লিকের সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

_আমাদের Apple ডেভেলপার অ্যাকাউন্টে সমস্যার কারণে Apple প্ল্যাটফর্মে আপাতত sing-box অ্যাপগুলি ডাউনলোড বা আপডেট করা যাচ্ছে না। আপনার সংস্থা বা প্রতিষ্ঠান আমাদের App Store-এ ফিরতে সাহায্য করতে ইচ্ছুক হলে অনুগ্রহ করে [আমাদের সাথে যোগাযোগ করুন](mailto:contact@sagernet.org)।_

#### 1.10.0-alpha.29

* quic-go v0.46.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-alpha.25

* AdGuard DNS Filter সমর্থন যুক্ত করা হয়েছে **1**

**1**:

নতুন ফিচারের মাধ্যমে AdGuard Home ছাড়াই sing-box-এ AdGuard DNS Filter তালিকা ব্যবহার করতে পারেন।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) দেখুন।

#### 1.10.0-alpha.23

* QUIC স্নিফারে Chromium সমর্থন যুক্ত করা হয়েছে
* QUIC স্নিফারে ক্লায়েন্টের ধরন শনাক্ত করার সুবিধা যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

QUIC স্নিফার দিয়ে এখন Chromium-এর অনুরোধ থেকে সঠিকভাবে সার্ভারের নাম বের করা যায় এবং Chromium, Safari, Firefox ও quic-go (Chrome-এর ছদ্মবেশে থাকা uquic সহ)-এর মতো বহুল ব্যবহৃত QUIC ক্লায়েন্ট শনাক্ত করা যায়।

[প্রোটোকল স্নিফিং](/configuration/route/sniff/) ও [রাউট রুল](/configuration/route/rule/#client) দেখুন।

#### 1.10.0-alpha.22

* রুল সেটের মেমরি ব্যবহার অপ্টিমাইজ করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[সোর্স ফরম্যাট](/configuration/rule-set/source-format/#version) দেখুন।

#### 1.10.0-alpha.20

* DTLS স্নিফার যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-alpha.19

* `rule-set decompile` কমান্ড যুক্ত করা হয়েছে
* `rule-set match` কমান্ডে IP অ্যাড্রেসের সমর্থন যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-alpha.18

* নতুন `inline` ধরনের রুল সেট যুক্ত করা হয়েছে **1**
* স্থানীয় রুল সেট স্বয়ংক্রিয়ভাবে রিলোড করার সুবিধা যুক্ত করা হয়েছে
* fsnotify ব্যবহারের পদ্ধতি আপডেট করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন inline ধরনের [রুল সেটে](/configuration/rule-set/) (যা এখন ডিফল্টও) আলাদা রুল সেট ফাইল তৈরি না করে সরাসরি হেডলেস রুল লিখতে পারেন।

**2**:

sing-box-এ এখন fsnotify সঠিকভাবে ব্যবহার করা হয়। লক্ষ্য ফাইল মুছে ফেলা হলে বা নাম পরিবর্তনের মাধ্যমে (যেমন `mv` দিয়ে) আবার তৈরি করা হলে আর পর্যবেক্ষণ বন্ধ করা হয় না।

এটি `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ও `rule_set.path` সহ রিলোড সমর্থনকারী সব পাথ অপশনের ক্ষেত্রে প্রযোজ্য।

#### 1.10.0-alpha.17

* কিছু অগোছালো পরিবর্তন **1**
* `rule_set_ipcidr_match_source` রুল আইটেমগুলির নাম পরিবর্তন করা হয়েছে **2**
* `rule_set_ip_cidr_accept_empty` DNS অ্যাড্রেস ফিল্টার রুল আইটেম যুক্ত করা হয়েছে **3**
* quic-go v0.45.1-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

কিছু ফিচার ঠিকমতো কাজ না-ও করতে পারে। এই সংস্করণে কোনও সমস্যা পেলে অবশ্যই আমাদের জানান।

**2**:

`rule_set_ipcidr_match_source` রাউট ও DNS রুল আইটেমগুলির নাম বদলে `rule_set_ip_cidr_match_source` করা হয়েছে। sing-box 1.11.0-এ পুরানো নাম সরানো হবে।

**3**:

[DNS রুল](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) দেখুন।

#### 1.10.0-alpha.16

* `auto-route` ও `auto-redirect`-এর জন্য কাস্টম অপশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ও [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) দেখুন।

#### 1.10.0-alpha.13

* TUN অ্যাড্রেস ফিল্ডগুলি একীভূত করা হয়েছে **1**
* অটো-রিডাইরেক্টের জন্য রাউট অ্যাড্রেস সেটের সমর্থন যুক্ত করা হয়েছে **2**

**1**:

[মাইগ্রেশন](/migration/#tun-অ্যাড্রেস-ফিল্ডগুলি-একীভূত-করা-হয়েছে-tun-address-fields-are-merged) দেখুন।

**2**:

এই নতুন ফিচার দিয়ে নির্দিষ্ট রুল সেটগুলির গন্তব্যের IP CIDR রুলগুলি স্বয়ংক্রিয়ভাবে ফায়ারওয়ালে কনফিগার করতে পারবেন।

পারফরম্যান্স বাড়াতে নির্দিষ্ট করা বা নির্দিষ্ট না করা গন্তব্যের ট্র্যাফিক sing-box-এর রাউট এড়িয়ে যাবে (যেমন রাউটারে সরাসরি ট্র্যাফিকের হার্ডওয়্যার অফলোডিং চালু রাখা)।

[route_address_set](/configuration/inbound/tun/#route_address_set) ও [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) দেখুন।

#### 1.10.0-alpha.12

* অটো-রিডাইরেক্টে nftables ফরওয়ার্ড চেইন সঠিকভাবে কনফিগার না হওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

### 1.9.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-alpha.10

* ত্রুটি সংশোধন এবং উন্নতি

### 1.9.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-alpha.8

* go1.18 ও go1.19-এর সমর্থন বন্ধ করা হয়েছে **1**
* quic-go v0.45.0-এ আপডেট করা হয়েছে
* Hysteria2-এর BBR কনজেশন কন্ট্রোল আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

রক্ষণাবেক্ষণের জটিলতার কারণে sing-box 1.10.0 কম্পাইল করতে কমপক্ষে Go 1.20 প্রয়োজন।

### 1.9.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-alpha.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.10.0-alpha.5

* অটো-রিডাইরেক্ট উন্নত করা হয়েছে **1**

**1**:

nftables সমর্থন ও DNS হাইজ্যাকিং যোগ করা হয়েছে।

`auto_route` ও `auto_redirect`-সহ TUN ইনবাউন্ড এখন রাউটারে **আলাদা কোনও ব্যবস্থা ছাড়াই** প্রত্যাশামতো কাজ করে।

#### 1.10.0-alpha.4

* অটো-রিডাইরেক্টের সমস্যা সমাধান করা হয়েছে **1**
* Linux-এ অটো-রাউট উন্নত করা হয়েছে **2**

**1**:

`auto_route` ও `auto_redirect`-সহ TUN ইনবাউন্ড এখন রাউটারে প্রত্যাশামতো কাজ করে।

**2**:

`auto_route` ও `strict_route`-সহ TUN ইনবাউন্ড এখন রাউটার ও সার্ভারে প্রত্যাশামতো কাজ করে। তবে [exclude_interface](/configuration/inbound/tun/#exclude_interface) ব্যবহারের পদ্ধতি আপডেট করতে হবে।

#### 1.10.0-alpha.2

* অটো-রিডাইরেক্ট TUN-এ স্থানান্তর করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Linux সমর্থন যোগ করা হয়েছে।

[TUN](/configuration/inbound/tun/#auto_redirect) দেখুন।

#### 1.10.0-alpha.1

* JSON কনফিগারেশনে শেষ আইটেমের পরে কমা ব্যবহারের সুবিধা যুক্ত করা হয়েছে
* Android-এর জন্য সাধারণ অটো-রিডাইরেক্ট যুক্ত করা হয়েছে **1**
* BitTorrent স্নিফার যুক্ত করা হয়েছে **2**

**1**:

এর মাধ্যমে sing-box Android ক্লায়েন্টে রিডাইরেক্ট ইনবাউন্ড ব্যবহার করতে পারেন। su-এর মাধ্যমে IPv4 TCP রিডাইরেকশন স্বয়ংক্রিয়ভাবে কনফিগার করা হয়।

যাঁরা মনে করেন সিস্টেম HTTP প্রক্সির তুলনায় রিডাইরেক্ট ব্যবহার করলে যথেষ্ট বিদ্যুৎ সাশ্রয় হয়, এমন কিছু OCD রোগীর উপসর্গ এতে কমতে পারে।

[রিডাইরেক্ট](/configuration/inbound/redirect/) দেখুন।

**2**:

[প্রোটোকল স্নিফিং](/configuration/route/sniff/) দেখুন।

### 1.9.0

* ত্রুটি সংশোধন এবং উন্নতি

1.8-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* `domain_suffix`-এর আচরণ পরিবর্তন করা হয়েছে **1**
* Windows-এ `process_path`-এর ফরম্যাট আপডেট করা হয়েছে **2**
* অ্যাড্রেস ফিল্টারের জন্য DNS রুল আইটেম যুক্ত করা হয়েছে **3**
* `client-subnet` DNS অপশনের সমর্থন যুক্ত করা হয়েছে **4**
* প্রত্যাখ্যাত DNS রেসপন্স ক্যাশ করার সুবিধা যুক্ত করা হয়েছে **5**
* প্ল্যাটফর্মের HTTP প্রক্সির জন্য `bypass_domain` ও `search_domain` অপশন যুক্ত করা হয়েছে **6**
* DNS রুলে `rule_set_ipcidr_match_source` আইটেম অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে **7**
* Windows পাওয়ার ইভেন্ট পরিচালনার ব্যবস্থা করা হয়েছে
* `dns.independent_cache` নিষ্ক্রিয় থাকলে fake-ip DNS ট্রান্সপোর্টের ক্যাশ সবসময় বন্ধ রাখা হয়
* DNS রেসপন্স ছাঁটাইয়ের পদ্ধতি উন্নত করা হয়েছে
* Hysteria প্রোটোকল আপডেট করা হয়েছে
* quic-go v0.43.1-এ আপডেট করা হয়েছে
* gVisor 20240422.0-এ আপডেট করা হয়েছে
* TunnelVision আক্রমণের প্রভাব কমানোর ব্যবস্থা করা হয়েছে **8**

**1**:

[মাইগ্রেশন](/migration/#domain_suffix-আচরণে-আপডেট-domain_suffix-behavior-update) দেখুন।

**2**:

[মাইগ্রেশন](/migration/#windows-এ-process_path-ফরম্যাট-আপডেট-process_path-format-update-on-windows) দেখুন।

**3**:

নতুন DNS ফিচারের মাধ্যমে **DNS লিক** ব্যবহার করে চীনা ওয়েবসাইটগুলির জন্য আরও নির্ভুলভাবে প্রক্সি এড়াতে পারেন। এই পদ্ধতি ব্যবহার করলে সাধারণ আনএনক্রিপ্টেড স্থানীয় DNS ব্যবহার করবেন না।

[লিগ্যাসি অ্যাড্রেস ফিল্টার ফিল্ড](/configuration/dns/rule#লিগ্যাসি-অ্যাড্রেস-ফিল্টার-ফিল্ড-legacy-address-filter-fields) দেখুন।

[ক্লায়েন্টের উদাহরণ](/manual/proxy/client#চীনা-ব্যবহারকারীদের-জন্য-ট্র্যাফিক-বাইপাস-ব্যবহার-traffic-bypass-usage-for-chinese-users) আপডেট করা হয়েছে।

**4**:

[DNS](/configuration/dns), [DNS সার্ভার](/configuration/dns/server) ও [DNS রুল](/configuration/dns/rule) দেখুন।

এই ফিচারের ফলে `alpha.1`-এ উল্লিখিত পরিস্থিতিতে আর DNS অনুরোধ ফাঁস হয় না। তাই [ক্লায়েন্টের উদাহরণ](/manual/proxy/client#চীনা-ব্যবহারকারীদের-জন্য-ট্র্যাফিক-বাইপাস-ব্যবহার-traffic-bypass-usage-for-chinese-users) আপডেট করা হয়েছে।

**5**:

নতুন ফিচারের মাধ্যমে [লিগ্যাসি অ্যাড্রেস ফিল্টার ফিল্ডের](/configuration/dns/rule/#লিগ্যাসি-অ্যাড্রেস-ফিল্টার-ফিল্ড-legacy-address-filter-fields) পরীক্ষার ফলাফল মেয়াদ শেষ হওয়া পর্যন্ত ক্যাশ করতে পারেন।

**6**:

[TUN](/configuration/inbound/tun) ইনবাউন্ড দেখুন।

**7**:

[DNS রুল](/configuration/dns/rule/) দেখুন।

**8**:

[TunnelVision](/manual/misc/tunnelvision) দেখুন।

#### 1.9.0-rc.22

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-rc.20

* Linux অটো-রাউটে `*_route_address`-কে অগ্রাধিকার দেওয়া হয়েছে
* Darwin অটো-রাউটে `*_route_address`-এর সমস্যা সমাধান করা হয়েছে

#### 1.8.14

* Hysteria2-এর প্যানিকের সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-rc.18

* EDNS0 ক্লায়েন্ট সাবনেট অপশনে কাস্টম প্রিফিক্সের সমর্থন যুক্ত করা হয়েছে
* Hysteria2 ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* `store_rdrc` নষ্ট হয়ে যাওয়ার সমস্যা সমাধান করা হয়েছে
* quic-go v0.43.1-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-rc.16

* TunnelVision আক্রমণের প্রভাব কমানোর ব্যবস্থা করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[TunnelVision](/manual/misc/tunnelvision) দেখুন।

#### 1.9.0-rc.15

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.13

* fake-ip ম্যাপিংয়ের সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-rc.14

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-rc.13

* Hysteria প্রোটোকল আপডেট করা হয়েছে
* quic-go v0.43.0-এ আপডেট করা হয়েছে
* gVisor 20240422.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.12

* এখন আমাদের অফিসিয়াল APT ও DNF রিপোজিটরি রয়েছে **1**
* QUIC প্রোটোকলগুলির প্যাকেটের MTU ঠিক করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

স্টেবল ও বিটা উভয় সংস্করণই রয়েছে। <https://sing-box.sagernet.org/installation/package-manager/> দেখুন।

#### 1.9.0-rc.11

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.11

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.10

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-beta.17

* `quic-go` v0.42.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-beta.16

* ত্রুটি সংশোধন এবং উন্নতি

_Apple সাময়িকভাবে আমাদের TestFlight বিতরণ বন্ধ করে দিয়েছে (সম্ভবত অতিরিক্ত সংখ্যক বিটা সংস্করণের কারণে)। এই মুহূর্তে আপনি পরীক্ষায় যোগ দিতে বা sing-box বিটা অ্যাপ ইনস্টল বা আপডেট করতে পারবেন না। অনুগ্রহ করে প্রক্রিয়াটি শেষ হওয়া পর্যন্ত ধৈর্য ধরে অপেক্ষা করুন।_

#### 1.9.0-beta.14

* gVisor 20240212.0-65-g71212d503-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.9

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.8

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-beta.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-beta.6

* অ্যাড্রেস ফিল্টারের DNS রুল আইটেমগুলির সমস্যা সমাধান করা হয়েছে **1**
* DNS আউটবাউন্ড থেকে ভুল ডেটা ফেরত দেওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

কিছু পরিস্থিতিতে অ্যাড্রেস ফিল্টার DNS রুল ভুলবশত প্রত্যাখ্যান করার সমস্যা সমাধান করা হয়েছে। ফলাফল সংরক্ষণের জন্য `store_rdrc` সক্রিয় করে থাকলে ক্যাশ ফাইল সাফ করার কথা বিবেচনা করুন।

#### 1.8.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.15

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.14

* DNS রেসপন্স ছাঁটাইয়ের পদ্ধতি উন্নত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.13

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.12

* Windows পাওয়ার ইভেন্ট পরিচালনার ব্যবস্থা করা হয়েছে
* `dns.independent_cache` নিষ্ক্রিয় থাকলে fake-ip DNS ট্রান্সপোর্টের ক্যাশ সবসময় বন্ধ রাখা হয়
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.11

* DNS রুলে `rule_set_ipcidr_match_source` আইটেম অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[DNS রুল](/configuration/dns/rule/) দেখুন।

#### 1.9.0-alpha.10

* প্ল্যাটফর্মের HTTP প্রক্সির জন্য `bypass_domain` ও `search_domain` অপশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[TUN](/configuration/inbound/tun) ইনবাউন্ড দেখুন।

#### 1.9.0-alpha.8

* প্রত্যাখ্যাত DNS রেসপন্স ক্যাশ করার সুবিধা যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নতুন ফিচারের মাধ্যমে [লিগ্যাসি অ্যাড্রেস ফিল্টার ফিল্ডের](/configuration/dns/rule/#লিগ্যাসি-অ্যাড্রেস-ফিল্টার-ফিল্ড-legacy-address-filter-fields) পরীক্ষার ফলাফল মেয়াদ শেষ হওয়া পর্যন্ত ক্যাশ করতে পারেন।

#### 1.9.0-alpha.7

* gVisor 20240206.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.3

* `quic-go` v0.41.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.9.0-alpha.2

* `client-subnet` DNS অপশনের সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[DNS](/configuration/dns), [DNS সার্ভার](/configuration/dns/server) ও [DNS রুল](/configuration/dns/rule) দেখুন।

এই ফিচারের ফলে `alpha.1`-এ উল্লিখিত পরিস্থিতিতে আর DNS অনুরোধ ফাঁস হয় না। তাই [ক্লায়েন্টের উদাহরণ](/manual/proxy/client#চীনা-ব্যবহারকারীদের-জন্য-ট্র্যাফিক-বাইপাস-ব্যবহার-traffic-bypass-usage-for-chinese-users) আপডেট করা হয়েছে।

#### 1.9.0-alpha.1

* `domain_suffix`-এর আচরণ পরিবর্তন করা হয়েছে **1**
* Windows-এ `process_path`-এর ফরম্যাট আপডেট করা হয়েছে **2**
* অ্যাড্রেস ফিল্টারের জন্য DNS রুল আইটেম যুক্ত করা হয়েছে **3**

**1**:

[মাইগ্রেশন](/migration/#domain_suffix-আচরণে-আপডেট-domain_suffix-behavior-update) দেখুন।

**2**:

[মাইগ্রেশন](/migration/#windows-এ-process_path-ফরম্যাট-আপডেট-process_path-format-update-on-windows) দেখুন।

**3**:

নতুন DNS ফিচারের মাধ্যমে **DNS লিক** ব্যবহার করে চীনা ওয়েবসাইটগুলির জন্য আরও নির্ভুলভাবে প্রক্সি এড়াতে পারেন। এই পদ্ধতি ব্যবহার করলে সাধারণ আনএনক্রিপ্টেড স্থানীয় DNS ব্যবহার করবেন না।

[লিগ্যাসি অ্যাড্রেস ফিল্টার ফিল্ড](/configuration/dns/rule#লিগ্যাসি-অ্যাড্রেস-ফিল্টার-ফিল্ড-legacy-address-filter-fields) দেখুন।

[ক্লায়েন্টের উদাহরণ](/manual/proxy/client#চীনা-ব্যবহারকারীদের-জন্য-ট্র্যাফিক-বাইপাস-ব্যবহার-traffic-bypass-usage-for-chinese-users) আপডেট করা হয়েছে।

#### 1.8.5

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.1

* ত্রুটি সংশোধন এবং উন্নতি

### 1.8.0

* ত্রুটি সংশোধন এবং উন্নতি

1.7-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* ক্যাশ ফাইলের সেটিংস Clash API থেকে স্বতন্ত্র অপশনে স্থানান্তর করা হয়েছে **1**
* [রুল সেট](/configuration/rule-set/) চালু করা হয়েছে **2**
* `sing-box geoip`, `sing-box geosite` ও `sing-box rule-set` কমান্ড যুক্ত করা হয়েছে **3**
* লজিক্যাল রুলের মধ্যে অন্য লজিক্যাল রুল ব্যবহারের সুবিধা যুক্ত করা হয়েছে **4**
* `source_ip_is_private` ও `ip_is_private`-এর জন্য স্বতন্ত্র রুল **5**
* JSON ডিকোডিংয়ের ত্রুটির বার্তায় প্রাসঙ্গিক তথ্য যুক্ত করা হয়েছে **6**
* অভ্যন্তরীণ fake-ip কোয়েরি প্রত্যাখ্যান করা হয় **7**
* TUN ও WireGuard সিস্টেম ইন্টারফেসে GSO সমর্থন যুক্ত করা হয়েছে **8**
* URLTest আউটবাউন্ডে `idle_timeout` যুক্ত করা হয়েছে **9**
* লুপব্যাক শনাক্ত করার সহজ ব্যবস্থা যুক্ত করা হয়েছে
* নিষ্ক্রিয় সংযোগের মেমরি ব্যবহার অপ্টিমাইজ করা হয়েছে
* uTLS 1.5.4-এ আপডেট করা হয়েছে **10**
* নির্ভরতাগুলি আপডেট করা হয়েছে **11**

**1**:

[ক্যাশ ফাইল](/configuration/experimental/cache-file/) ও [মাইগ্রেশন](/migration/#clash-api-থেকে-স্বতন্ত্র-অপশনে-ক্যাশ-ফাইল-মাইগ্রেট-করুন-migrate-cache-file-from-clash-api-to-independent-options) দেখুন।

**2**:

রুল সেট হল রুলের স্বতন্ত্র সংগ্রহ, যা পারফরম্যান্স বাড়াতে বাইনারিতে কম্পাইল করা যায়। লিগ্যাসি GeoIP ও Geosite রিসোর্সের তুলনায় এতে আরও বেশি ধরনের রুল রাখা যায়, দ্রুত লোড হয়, কম মেমরি লাগে এবং স্বয়ংক্রিয়ভাবে আপডেট করা যায়।

[রাউট#rule_set](/configuration/route/#rule_set), [রাউট রুল](/configuration/route/rule/), [DNS রুল](/configuration/dns/rule/), [রুল সেট](/configuration/rule-set/), [সোর্স ফরম্যাট](/configuration/rule-set/source-format/) ও [হেডলেস রুল](/configuration/rule-set/headless-rule/) দেখুন।

GEO রিসোর্স মাইগ্রেট করতে [GeoIP থেকে রুল সেটে মাইগ্রেট করুন](/migration/#geoip-রুল-সেটে-মাইগ্রেট-করুন-migrate-geoip-to-rule-sets) ও [Geosite থেকে রুল সেটে মাইগ্রেট করুন](/migration/#geosite-রুল-সেটে-মাইগ্রেট-করুন-migrate-geosite-to-rule-sets) দেখুন।

**3**:

নতুন কমান্ডগুলি দিয়ে GeoIP, Geosite ও রুল সেট রিসোর্স পরিচালনা করা যায় এবং GEO রিসোর্স রুল সেটে মাইগ্রেট করা সহজ হয়।

**4**:

রাউট রুল, DNS রুল ও নতুন হেডলেস রুলের লজিক্যাল রুলগুলির মধ্যে এখন অন্য লজিক্যাল রুল রাখা যায়।

**5**:

GeoIP-এ `private` নামে কোনও দেশ কখনও ছিল না। আসলে এটি V2Ray-এর ভেতরে ইমপ্লিমেন্ট করা হয়েছিল। GeoIP অপ্রচলিত ঘোষণা করায় আমরা এই রুলটি স্বতন্ত্র করেছি। [মাইগ্রেশন](/migration/#geoip-রুল-সেটে-মাইগ্রেট-করুন-migrate-geoip-to-rule-sets) দেখুন।

**6**:

JSON পার্স করার সময় ত্রুটি হলে এখন বর্তমান কী-এর পাথ দেখানো হবে। শুধু Go 1.21+ দিয়ে কম্পাইল করলে এটি কার্যকর হয়।

**7**:

সব অভ্যন্তরীণ DNS কোয়েরিতে এখন যেসব DNS রুলে `server`-এর ধরন `fakeip` সেগুলি বাদ দেওয়া হয়। ডিফল্ট DNS সার্ভারও আর `fakeip` হতে পারে না।

ভুল ব্যবহার বন্ধ করতেই এই পরিবর্তন। সাধারণভাবে আপনাকে কিছুই করতে হবে না।

**8**:

[TUN](/configuration/inbound/tun/) ইনবাউন্ড ও [WireGuard](/configuration/outbound/wireguard/) আউটবাউন্ড দেখুন।

**9**:

URLTest নির্দিষ্ট সময় ধরে নিষ্ক্রিয় থাকলে নির্ধারিত বিলম্ব পরীক্ষা সাময়িকভাবে বন্ধ থাকবে।

**10**:

কয়েকটি নতুন [ফিঙ্গারপ্রিন্ট](/configuration/shared/tls#utls) যোগ করা হয়েছে। এই রিলিজ থেকে uTLS-এর জন্য কমপক্ষে Go 1.20 প্রয়োজন।

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ও `wireguard-go` সর্বশেষ সংস্করণে, `quic-go` `0.40.1`-এ এবং `gvisor` `20231204.0`-এ আপডেট করা হয়েছে

#### 1.8.0-rc.11

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.8

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-rc.10

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.7

* V2Ray ট্রান্সপোর্টে `path` যাচাইয়ের পদ্ধতি ঠিক করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[V2Ray ট্রান্সপোর্ট](/configuration/shared/v2ray-transport/) দেখুন।

#### 1.8.0-rc.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-rc.3

* V2Ray ট্রান্সপোর্টে `path` যাচাইয়ের পদ্ধতি ঠিক করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[V2Ray ট্রান্সপোর্ট](/configuration/shared/v2ray-transport/) দেখুন।

#### 1.7.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-rc.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-beta.9

* লুপব্যাক শনাক্ত করার সহজ ব্যবস্থা যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.5

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-alpha.17

* TUN ও WireGuard সিস্টেম ইন্টারফেসে GSO সমর্থন যুক্ত করা হয়েছে **1**
* uTLS 1.5.4-এ আপডেট করা হয়েছে **2**
* নির্ভরতাগুলি আপডেট করা হয়েছে **3**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[TUN](/configuration/inbound/tun/) ইনবাউন্ড ও [WireGuard](/configuration/outbound/wireguard/) আউটবাউন্ড দেখুন।

**2**:

কয়েকটি নতুন [ফিঙ্গারপ্রিন্ট](/configuration/shared/tls#utls) যোগ করা হয়েছে। এই রিলিজ থেকে uTLS-এর জন্য কমপক্ষে Go 1.20 প্রয়োজন।

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ও `wireguard-go` সর্বশেষ সংস্করণে এবং `gvisor` `20231204.0`-এ আপডেট করা হয়েছে

এতে কিছু জিনিস কাজ করা বন্ধ করে দিতে পারে। শুভকামনা সমস্যা সমাধান করা হয়েছে

#### 1.7.4

* ত্রুটি সংশোধন এবং উন্নতি

_অপেক্ষার সময় অনেক বেশি হওয়ায় এই সংস্করণ প্রকাশের জন্য আমরা আর Apple App Store-এর অনুমোদনের অপেক্ষা করছি না। তাই Apple প্ল্যাটফর্মে আপডেট পেতে দেরি হবে।_

#### 1.8.0-alpha.16

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-alpha.15

* কিছু অগোছালো পরিবর্তন **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নিষ্ক্রিয় সংযোগের মেমরি ব্যবহার অপ্টিমাইজ করার জন্য তৈরি। নিচের প্রোটোকলগুলিতে এটি কার্যকর হতে পারে:

| প্রোটোকল | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP প্রক্সি সার্ভার | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| মাল্টিপ্লেক্স | ✗ | ✓ |
| সাধারণ TLS (অতিরিক্ত সাব-প্রোটোকল ছাড়া Trojan/VLESS) | ✓ | /                |
| অন্যান্য প্রোটোকল | ✗ | ✗ |

একই সাথে বর্তমানে চালু থাকা যেকোনও ফিচার কাজ করা বন্ধ করে দিতে পারে। এই সংস্করণে সমস্যা পেলে অবশ্যই আমাদের জানান।

#### 1.8.0-alpha.13

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-alpha.10

* URLTest আউটবাউন্ডে `idle_timeout` যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

URLTest নির্দিষ্ট সময় ধরে নিষ্ক্রিয় থাকলে নির্ধারিত বিলম্ব পরীক্ষা সাময়িকভাবে বন্ধ থাকবে।

#### 1.7.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-alpha.8

* JSON ডিকোডিংয়ের ত্রুটির বার্তায় প্রাসঙ্গিক তথ্য যুক্ত করা হয়েছে **1**
* অভ্যন্তরীণ fake-ip কোয়েরি প্রত্যাখ্যান করা হয় **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

JSON পার্স করার সময় ত্রুটি হলে এখন বর্তমান কী-এর পাথ দেখানো হবে। শুধু Go 1.21+ দিয়ে কম্পাইল করলে এটি কার্যকর হয়।

**2**:

সব অভ্যন্তরীণ DNS কোয়েরিতে এখন যেসব DNS রুলে `server`-এর ধরন `fakeip` সেগুলি বাদ দেওয়া হয়। ডিফল্ট DNS সার্ভারও আর `fakeip` হতে পারে না।

ভুল ব্যবহার বন্ধ করতেই এই পরিবর্তন। সাধারণভাবে আপনাকে কিছুই করতে হবে না।

#### 1.8.0-alpha.7

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.8.0-alpha.6

* রুল সেট মেলানোর যুক্তি ঠিক করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এখন `rule_set` রুল আইটেমে থাকা রুলগুলিকে পুরোপুরি AND যুক্তি অনুসারে মেলানোর পরিবর্তে যে রুলে রুল সেট ব্যবহার করা হয়েছে তার সাথে একীভূত বলে গণ্য করা যায়।

#### 1.8.0-alpha.5

* সমান্তরালে রুল সেট ইনিশিয়ালাইজ করা হয়
* `source_ip_is_private` ও `ip_is_private`-এর জন্য স্বতন্ত্র রুল **1**

**1**:

GeoIP-এ `private` নামে কোনও দেশ কখনও ছিল না। আসলে এটি V2Ray-এর ভেতরে ইমপ্লিমেন্ট করা হয়েছিল। GeoIP অপ্রচলিত ঘোষণা করায় আমরা এই রুলটি স্বতন্ত্র করেছি। [মাইগ্রেশন](/migration/#geoip-রুল-সেটে-মাইগ্রেট-করুন-migrate-geoip-to-rule-sets) দেখুন।

#### 1.8.0-alpha.1

* ক্যাশ ফাইলের সেটিংস Clash API থেকে স্বতন্ত্র অপশনে স্থানান্তর করা হয়েছে **1**
* [রুল সেট](/configuration/rule-set/) চালু করা হয়েছে **2**
* `sing-box geoip`, `sing-box geosite` ও `sing-box rule-set` কমান্ড যুক্ত করা হয়েছে **3**
* লজিক্যাল রুলের মধ্যে অন্য লজিক্যাল রুল ব্যবহারের সুবিধা যুক্ত করা হয়েছে **4**

**1**:

[ক্যাশ ফাইল](/configuration/experimental/cache-file/) ও [মাইগ্রেশন](/migration/#clash-api-থেকে-স্বতন্ত্র-অপশনে-ক্যাশ-ফাইল-মাইগ্রেট-করুন-migrate-cache-file-from-clash-api-to-independent-options) দেখুন।

**2**:

রুল সেট হল রুলের স্বতন্ত্র সংগ্রহ, যা পারফরম্যান্স বাড়াতে বাইনারিতে কম্পাইল করা যায়। লিগ্যাসি GeoIP ও Geosite রিসোর্সের তুলনায় এতে আরও বেশি ধরনের রুল রাখা যায়, দ্রুত লোড হয়, কম মেমরি লাগে এবং স্বয়ংক্রিয়ভাবে আপডেট করা যায়।

[রাউট#rule_set](/configuration/route/#rule_set), [রাউট রুল](/configuration/route/rule/), [DNS রুল](/configuration/dns/rule/), [রুল সেট](/configuration/rule-set/), [সোর্স ফরম্যাট](/configuration/rule-set/source-format/) ও [হেডলেস রুল](/configuration/rule-set/headless-rule/) দেখুন।

GEO রিসোর্স মাইগ্রেট করতে [GeoIP থেকে রুল সেটে মাইগ্রেট করুন](/migration/#geoip-রুল-সেটে-মাইগ্রেট-করুন-migrate-geoip-to-rule-sets) ও [Geosite থেকে রুল সেটে মাইগ্রেট করুন](/migration/#geosite-রুল-সেটে-মাইগ্রেট-করুন-migrate-geosite-to-rule-sets) দেখুন।

**3**:

নতুন কমান্ডগুলি দিয়ে GeoIP, Geosite ও রুল সেট রিসোর্স পরিচালনা করা যায় এবং GEO রিসোর্স রুল সেটে মাইগ্রেট করা সহজ হয়।

**4**:

রাউট রুল, DNS রুল ও নতুন হেডলেস রুলের লজিক্যাল রুলগুলির মধ্যে এখন অন্য লজিক্যাল রুল রাখা যায়।

### 1.7.0

* ত্রুটি সংশোধন এবং উন্নতি

1.6-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* TUN ইনবাউন্ডে [রাউট বাদ দেওয়ার সুবিধা](/configuration/inbound/tun/) যুক্ত করা হয়েছে
* `udp_disable_domain_unmapping` [ইনবাউন্ড লিসেন অপশন](/configuration/shared/listen/) যুক্ত করা হয়েছে **1**
* [HTTPUpgrade V2Ray ট্রান্সপোর্ট](/configuration/shared/v2ray-transport/#httpupgrade) সমর্থন যুক্ত করা হয়েছে **2**
* মাল্টিপ্লেক্স ও UoT সার্ভার ইনবাউন্ডে স্থানান্তর করা হয়েছে **3**
* মাল্টিপ্লেক্সের জন্য TCP Brutal সমর্থন যুক্ত করা হয়েছে **4**
* `wifi_ssid` ও `wifi_bssid` রাউট ও DNS রুল যুক্ত করা হয়েছে **5**
* quic-go v0.40.0-এ আপডেট করা হয়েছে
* gVisor 20231113.0-এ আপডেট করা হয়েছে

**1**:

এটি সক্রিয় থাকলে ডোমেইনে পাঠানো UDP প্রক্সি অনুরোধের উত্তরে ম্যাপ করা ডোমেইনের পরিবর্তে প্যাকেটের মূল অ্যাড্রেস পাঠানো হয়।

Surge-এর মতো যেসব ক্লায়েন্টে ডোমেইন অ্যাড্রেসসহ UDP প্যাকেট গ্রহণ করা যায় না, সেগুলির সাথে সামঞ্জস্য বজায় রাখতে এই অপশন ব্যবহৃত হয়।

**2**:

V2Ray 5.10.0-এ চালু করা হয়েছে।

নতুন HTTPUpgrade ট্রান্সপোর্টের পারফরম্যান্স WebSocket-এর চেয়ে ভাল এবং এটি CDN-এর অপব্যবহারের জন্য আরও উপযোগী।

**3**:

1.7.0 থেকে মাল্টিপ্লেক্সিং সমর্থন আর ডিফল্টভাবে সক্রিয় থাকে না। ইনবাউন্ড অপশনে এটি আলাদাভাবে চালু করতে হয়।

**4**

TCP-তে Hysteria Brutal কনজেশন কন্ট্রোল অ্যালগরিদম। Linux সার্ভারে একটি কার্নেল মডিউল ইনস্টল করতে হয়। বিস্তারিত জানতে [TCP Brutal](/configuration/shared/tcp-brutal/) দেখুন।

**5**:

শুধু Android ও Apple প্ল্যাটফর্মের গ্রাফিক্যাল ক্লায়েন্টে সমর্থিত।

#### 1.7.0-rc.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.7

* macOS: স্ট্যান্ডঅ্যালোন গ্রাফিক্যাল ক্লায়েন্টে SystemExtension আনইনস্টল করার বোতাম যুক্ত করা হয়েছে
* TUIC/Hysteria2 ইনবাউন্ডে UDP ব্যবহারকারীর কনটেক্সট অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-rc.2

* TUIC/Hysteria2 ইনবাউন্ডে UDP ব্যবহারকারীর কনটেক্সট অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে
* macOS: স্ট্যান্ডঅ্যালোন গ্রাফিক্যাল ক্লায়েন্টে SystemExtension আনইনস্টল করার বোতাম যুক্ত করা হয়েছে

#### 1.6.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-rc.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-beta.5

* gVisor 20231113.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-beta.4

* `wifi_ssid` ও `wifi_bssid` রাউট ও DNS রুল যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

শুধু Android ও Apple প্ল্যাটফর্মের গ্রাফিক্যাল ক্লায়েন্টে সমর্থিত।

#### 1.7.0-beta.3

* শূন্য TTL ভুলভাবে রিসেট হওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.5

* TUIC ইনবাউন্ডে প্রমাণীকরণ ব্যর্থ হলে ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-beta.2

* TUIC ইনবাউন্ডে প্রমাণীকরণ ব্যর্থ হলে ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* quic-go v0.40.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-beta.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.3

* iOS/Android: প্রোফাইল স্বয়ংক্রিয়ভাবে আপডেট করার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-alpha.11

* iOS/Android: প্রোফাইল স্বয়ংক্রিয়ভাবে আপডেট করার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-alpha.10

* TLS-এর সাথে tcp-brutal কাজ না করার সমস্যা সমাধান করা হয়েছে
* কিছু ক্ষেত্রে Android ক্লায়েন্ট বন্ধ না হওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.1

* আমাদের [Android ক্লায়েন্ট](/clients/android/) এখন Google Play Store-এ পাওয়া যাচ্ছে ▶️
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-alpha.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.7.0-alpha.4

* মাল্টিপ্লেক্স ও UoT সার্ভার ইনবাউন্ডে স্থানান্তর করা হয়েছে **1**
* মাল্টিপ্লেক্সের জন্য TCP Brutal সমর্থন যুক্ত করা হয়েছে **2**

**1**:

1.7.0 থেকে মাল্টিপ্লেক্সিং সমর্থন আর ডিফল্টভাবে সক্রিয় থাকে না। ইনবাউন্ড অপশনে এটি আলাদাভাবে চালু করতে হয়।

**2**

TCP-তে Hysteria Brutal কনজেশন কন্ট্রোল অ্যালগরিদম। Linux সার্ভারে একটি কার্নেল মডিউল ইনস্টল করতে হয়। বিস্তারিত জানতে [TCP Brutal](/configuration/shared/tcp-brutal/) দেখুন।

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ট্রান্সপোর্ট](/configuration/shared/v2ray-transport/#httpupgrade) সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

V2Ray 5.10.0-এ চালু করা হয়েছে।

নতুন HTTPUpgrade ট্রান্সপোর্টের পারফরম্যান্স WebSocket-এর চেয়ে ভাল এবং এটি CDN-এর অপব্যবহারের জন্য আরও উপযোগী।

### 1.6.0

* ত্রুটি সংশোধন এবং উন্নতি

1.5-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* আমাদের [Apple tvOS ক্লায়েন্ট](/clients/apple/) এখন App Store-এ পাওয়া যাচ্ছে 🍎
* TUIC ও Hysteria2-এর জন্য BBR কনজেশন কন্ট্রোল আপডেট করা হয়েছে **1**
* Hysteria2-এর জন্য Brutal কনজেশন কন্ট্রোল আপডেট করা হয়েছে
* Hysteria2-এর জন্য `brutal_debug` অপশন যুক্ত করা হয়েছে
* লিগ্যাসি Hysteria প্রোটোকল আপডেট করা হয়েছে **2**
* TLS-এর জন্য স্ব-স্বাক্ষরিত কী জোড়া তৈরির কমান্ড যুক্ত করা হয়েছে
* চুক্তি অনুযায়ী [অপ্রচলিত ফিচারসমূহ](/deprecated/) অপসারণ করা হয়েছে

**1**:

Golang-এ BBR কনজেশন কন্ট্রোলের বিদ্যমান কোনও ইমপ্লিমেন্টেশনেরই রিভিউ বা ইউনিট টেস্ট করা হয়নি। এই আপডেটের উদ্দেশ্য পুরানো ইমপ্লিমেন্টেশনে একাধিকবার পাঠানোর ত্রুটিগুলি সংশোধন করা। এতে নতুন সমস্যাও দেখা দিতে পারে।

**2**

মূল লেখকের সাথে আলোচনার ভিত্তিতে পুরানো প্রোটোকলের (Hysteria 1) Brutal CC ও QUIC প্রোটোকলের প্যারামিটারগুলি Hysteria 2-এর সাথে সামঞ্জস্যপূর্ণ করে আপডেট করা হয়েছে।

#### 1.7.0-alpha.2

* 1.7.0-alpha.1-এ দেখা দেওয়া ত্রুটিগুলি সংশোধন করা হয়েছে

#### 1.7.0-alpha.1

* TUN ইনবাউন্ডে [রাউট বাদ দেওয়ার সুবিধা](/configuration/inbound/tun/) যুক্ত করা হয়েছে
* `udp_disable_domain_unmapping` [ইনবাউন্ড লিসেন অপশন](/configuration/shared/listen/) যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এটি সক্রিয় থাকলে ডোমেইনে পাঠানো UDP প্রক্সি অনুরোধের উত্তরে ম্যাপ করা ডোমেইনের পরিবর্তে প্যাকেটের মূল অ্যাড্রেস পাঠানো হয়।

Surge-এর মতো যেসব ক্লায়েন্টে ডোমেইন অ্যাড্রেসসহ UDP প্যাকেট গ্রহণ করা যায় না, সেগুলির সাথে সামঞ্জস্য বজায় রাখতে এই অপশন ব্যবহৃত হয়।

#### 1.5.5

* Linux-এ IPv6 `auto_route`-এর সমস্যা সমাধান করা হয়েছে **1**
* পুরানো Windows ও macOS সিস্টেমের জন্য লিগ্যাসি বিল্ড যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`auto_route` সক্রিয় ও `strict_route` নিষ্ক্রিয় থাকলে এখন বাইরের IPv6 অ্যাড্রেস থেকে ডিভাইসের সাথে সংযোগ করা যায়।

**2**:

Go 1.20 দিয়ে বিল্ড করা হয়েছে। এটি Windows 7, 8, Server 2008, Server 2012 এবং macOS 10.13 High Sierra ও 10.14 Mojave-তে চলতে সক্ষম Go-এর শেষ সংস্করণ।

#### 1.6.0-rc.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-rc.1

* পুরানো Windows ও macOS সিস্টেমের জন্য লিগ্যাসি বিল্ড যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Go 1.20 দিয়ে বিল্ড করা হয়েছে। এটি Windows 7, 8, Server 2008, Server 2012 এবং macOS 10.13 High Sierra ও 10.14 Mojave-তে চলতে সক্ষম Go-এর শেষ সংস্করণ।

#### 1.6.0-beta.4

* Linux-এ IPv6 `auto_route`-এর সমস্যা সমাধান করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

`auto_route` সক্রিয় ও `strict_route` নিষ্ক্রিয় থাকলে এখন বাইরের IPv6 অ্যাড্রেস থেকে ডিভাইসের সাথে সংযোগ করা যায়।

#### 1.5.4

* arm32 ডিভাইসে Clash ক্যাশ ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-beta.3

* লিগ্যাসি Hysteria প্রোটোকল আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**

মূল লেখকের সাথে আলোচনার ভিত্তিতে পুরানো প্রোটোকলের (Hysteria 1) Brutal CC ও QUIC প্রোটোকলের প্যারামিটারগুলি Hysteria 2-এর সাথে সামঞ্জস্যপূর্ণ করে আপডেট করা হয়েছে।

#### 1.6.0-beta.2

* TLS-এর জন্য স্ব-স্বাক্ষরিত কী জোড়া তৈরির কমান্ড যুক্ত করা হয়েছে
* Hysteria2-এর জন্য Brutal কনজেশন কন্ট্রোল আপডেট করা হয়েছে
* arm32 ডিভাইসে Clash ক্যাশ ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* golang.org/x/net v0.17.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-beta.3

* লিগ্যাসি Hysteria প্রোটোকল আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**

মূল লেখকের সাথে আলোচনার ভিত্তিতে পুরানো প্রোটোকলের (Hysteria 1) Brutal CC ও QUIC প্রোটোকলের প্যারামিটারগুলি Hysteria 2-এর সাথে সামঞ্জস্যপূর্ণ করে আপডেট করা হয়েছে।

#### 1.6.0-beta.2

* TLS-এর জন্য স্ব-স্বাক্ষরিত কী জোড়া তৈরির কমান্ড যুক্ত করা হয়েছে
* Hysteria2-এর জন্য Brutal কনজেশন কন্ট্রোল আপডেট করা হয়েছে
* arm32 ডিভাইসে Clash ক্যাশ ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* golang.org/x/net v0.17.0-এ আপডেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.5.3

* Android 14-এর সাথে সামঞ্জস্যজনিত সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-beta.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-alpha.5

* Android 14-এর সাথে সামঞ্জস্যজনিত সমস্যা সমাধান করা হয়েছে
* TUIC ও Hysteria2-এর জন্য BBR কনজেশন কন্ট্রোল আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Golang-এ BBR কনজেশন কন্ট্রোলের বিদ্যমান কোনও ইমপ্লিমেন্টেশনেরই রিভিউ বা ইউনিট টেস্ট করা হয়নি। এই আপডেটের উদ্দেশ্য 1.6.0-alpha.1-এ চালু করা নতুন ইমপ্লিমেন্টেশনের মেমরি লিকের সমস্যা সমাধান করা। এতে নতুন সমস্যাও দেখা দিতে পারে।

#### 1.6.0-alpha.4

* Hysteria2-এর জন্য `brutal_debug` অপশন যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.5.2

* আমাদের [Apple tvOS ক্লায়েন্ট](/clients/apple/) এখন App Store-এ পাওয়া যাচ্ছে 🍎
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-alpha.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-alpha.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.5.1

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.6.0-alpha.1

* TUIC ও Hysteria2-এর জন্য BBR কনজেশন কন্ট্রোল আপডেট করা হয়েছে **1**
* quic-go v0.39.0-এ আপডেট করা হয়েছে
* gVisor 20230814.0-এ আপডেট করা হয়েছে
* চুক্তি অনুযায়ী [অপ্রচলিত ফিচারসমূহ](/deprecated/) অপসারণ করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

Golang-এ BBR কনজেশন কন্ট্রোলের বিদ্যমান কোনও ইমপ্লিমেন্টেশনেরই রিভিউ বা ইউনিট টেস্ট করা হয়নি। এই আপডেটের উদ্দেশ্য পুরানো ইমপ্লিমেন্টেশনে একাধিকবার পাঠানোর ত্রুটিগুলি সংশোধন করা। এতে নতুন সমস্যাও দেখা দিতে পারে।

### 1.5.0

* ত্রুটি সংশোধন এবং উন্নতি

1.4-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* TLS [ECH সার্ভার](/configuration/shared/tls/) সমর্থন যুক্ত করা হয়েছে
* TLS ECH ক্লায়েন্টের কনফিগারেশন উন্নত করা হয়েছে
* TLS ECH কী জোড়া তৈরির জেনারেটর যুক্ত করা হয়েছে **1**
* QUIC-ভিত্তিক প্রোটোকলের জন্য TLS ECH সমর্থন যুক্ত করা হয়েছে **2**
* HTTP ইনবাউন্ডের `set_system_proxy` অপশনে KDE সমর্থন যুক্ত করা হয়েছে
* Hysteria2 প্রোটোকলের সমর্থন যুক্ত করা হয়েছে **3**
* `Selector` ও `URLTest` আউটবাউন্ডে `interrupt_exist_connections` অপশন যুক্ত করা হয়েছে **4**
* ACME TLS সার্টিফিকেট ইস্যুকারীর জন্য DNS01 চ্যালেঞ্জের সমর্থন যুক্ত করা হয়েছে **5**
* `merge` কমান্ড যুক্ত করা হয়েছে **6**
* [অপ্রচলিত ফিচারগুলি](/deprecated/) চিহ্নিত করা হয়েছে

**1**:

কমান্ড: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC` ও `V2ray QUIC transport` সহ সব ইনবাউন্ড ও আউটবাউন্ড সমর্থিত।

**3**:

[Hysteria2 ইনবাউন্ড](/configuration/inbound/hysteria2/) ও [Hysteria2 আউটবাউন্ড](/configuration/outbound/hysteria2/) দেখুন।

প্রোটোকলের বিবরণের জন্য [https://v2.hysteria.network](https://v2.hysteria.network) দেখুন।

**4**:

নির্বাচিত আউটবাউন্ড বদলে গেলে বিদ্যমান সংযোগগুলি বিচ্ছিন্ন করা হয়।

এই সেটিং শুধু ইনবাউন্ড সংযোগে প্রভাব ফেলে। অভ্যন্তরীণ সংযোগগুলি সবসময়ই বিচ্ছিন্ন করা হবে।

**5**:

শুধু `Alibaba Cloud DNS` ও `Cloudflare` সমর্থিত। [ACME ফিল্ড](/configuration/shared/tls#acme-ফিল্ড-acme-fields) ও [DNS01 চ্যালেঞ্জ ফিল্ড](/configuration/shared/dns01_challenge/) দেখুন।

**6**:

এই কমান্ড দিয়ে কনফিগারেশন ফাইলে পাথের মাধ্যমে উল্লেখ করা রিসোর্সও পার্স করা হয় এবং পাথের বদলে সরাসরি সেই রিসোর্সগুলি কনফিগারেশনে যুক্ত করা হয়, যেমন TLS সার্টিফিকেট বা SSH প্রাইভেট কী।

#### 1.5.0-rc.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.4.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.5.0-rc.5

* SOCKS5 ইনবাউন্ডে ত্রুটিপূর্ণ প্রমাণীকরণজনিত নিরাপত্তার দুর্বলতা সংশোধন করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**নিরাপত্তা সংক্রান্ত পরামর্শ**

এই আপডেটে sing-box SOCKS ইনবাউন্ডে ত্রুটিপূর্ণ প্রমাণীকরণজনিত নিরাপত্তার দুর্বলতা সংশোধন করা হয়েছে। এই দুর্বলতার কারণে আক্রমণকারী বিশেষভাবে তৈরি অনুরোধের মাধ্যমে ব্যবহারকারী প্রমাণীকরণ এড়িয়ে যেতে পারেন। যাঁরা অনিরাপদ পরিবেশে ব্যবহারকারী প্রমাণীকরণসহ SOCKS সার্ভার উন্মুক্ত রেখেছেন, তাঁদের সবাইকে অবিলম্বে আপডেট করার পরামর্শ দেওয়া হচ্ছে।

#### 1.4.5

* SOCKS5 ইনবাউন্ডে ত্রুটিপূর্ণ প্রমাণীকরণজনিত নিরাপত্তার দুর্বলতা সংশোধন করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**নিরাপত্তা সংক্রান্ত পরামর্শ**

এই আপডেটে sing-box SOCKS ইনবাউন্ডে ত্রুটিপূর্ণ প্রমাণীকরণজনিত নিরাপত্তার দুর্বলতা সংশোধন করা হয়েছে। এই দুর্বলতার কারণে আক্রমণকারী বিশেষভাবে তৈরি অনুরোধের মাধ্যমে ব্যবহারকারী প্রমাণীকরণ এড়িয়ে যেতে পারেন। যাঁরা অনিরাপদ পরিবেশে ব্যবহারকারী প্রমাণীকরণসহ SOCKS সার্ভার উন্মুক্ত রেখেছেন, তাঁদের সবাইকে অবিলম্বে আপডেট করার পরামর্শ দেওয়া হচ্ছে।

#### 1.5.0-rc.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.5.0-beta.12

* `merge` কমান্ড যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এই কমান্ড দিয়ে কনফিগারেশন ফাইলে পাথের মাধ্যমে উল্লেখ করা রিসোর্সও পার্স করা হয় এবং পাথের বদলে সরাসরি সেই রিসোর্সগুলি কনফিগারেশনে যুক্ত করা হয়, যেমন TLS সার্টিফিকেট বা SSH প্রাইভেট কী।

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

* ACME TLS সার্টিফিকেট ইস্যুকারীর জন্য DNS01 চ্যালেঞ্জের সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

শুধু `Alibaba Cloud DNS` ও `Cloudflare` সমর্থিত। [ACME ফিল্ড](/configuration/shared/tls#acme-ফিল্ড-acme-fields) ও [DNS01 চ্যালেঞ্জ ফিল্ড](/configuration/shared/dns01_challenge/) দেখুন।

#### 1.5.0-beta.10

* `Selector` ও `URLTest` আউটবাউন্ডে `interrupt_exist_connections` অপশন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

নির্বাচিত আউটবাউন্ড বদলে গেলে বিদ্যমান সংযোগগুলি বিচ্ছিন্ন করা হয়।

এই সেটিং শুধু ইনবাউন্ড সংযোগে প্রভাব ফেলে। অভ্যন্তরীণ সংযোগগুলি সবসময়ই বিচ্ছিন্ন করা হবে।

#### 1.4.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.5.0-beta.8

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.4.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.5.0-beta.6

* অফিসিয়াল Hysteria2 সার্ভার ও ক্লায়েন্টের সাথে সামঞ্জস্যজনিত সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি
* [অপ্রচলিত ফিচারগুলি](/deprecated/) চিহ্নিত করা হয়েছে

#### 1.5.0-beta.3

* ত্রুটি সংশোধন এবং উন্নতি
* Hysteria2 ডকুমেন্টেশন আপডেট করা হয়েছে **1**

**1**:

`fastOpen=false` বা UDP MTU >= 1200 ব্যবহার করলে অফিসিয়াল Hysteria2 সার্ভার ও ক্লায়েন্টের সাথে সামঞ্জস্যজনিত সমস্যা হতে পারে বলে নোট যোগ করা হয়েছে।

#### 1.5.0-beta.2

* Hysteria2 প্রোটোকলের সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

[Hysteria2 ইনবাউন্ড](/configuration/inbound/hysteria2/) ও [Hysteria2 আউটবাউন্ড](/configuration/outbound/hysteria2/) দেখুন।

প্রোটোকলের বিবরণের জন্য [https://v2.hysteria.network](https://v2.hysteria.network) দেখুন।

#### 1.5.0-beta.1

* TLS [ECH সার্ভার](/configuration/shared/tls/) সমর্থন যুক্ত করা হয়েছে
* TLS ECH ক্লায়েন্টের কনফিগারেশন উন্নত করা হয়েছে
* TLS ECH কী জোড়া তৈরির জেনারেটর যুক্ত করা হয়েছে **1**
* QUIC-ভিত্তিক প্রোটোকলের জন্য TLS ECH সমর্থন যুক্ত করা হয়েছে **2**
* HTTP ইনবাউন্ডের `set_system_proxy` অপশনে KDE সমর্থন যুক্ত করা হয়েছে

**1**:

কমান্ড: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria`, `TUIC` ও `V2ray QUIC transport` সহ সব ইনবাউন্ড ও আউটবাউন্ড সমর্থিত।

#### 1.4.1

* ত্রুটি সংশোধন এবং উন্নতি

### 1.4.0

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

1.3-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* TUIC সমর্থন যুক্ত করা হয়েছে **1**
* TUIC ক্লায়েন্টে `udp_over_stream` অপশন যুক্ত করা হয়েছে **2**
* MultiPath TCP সমর্থন যুক্ত করা হয়েছে **3**
* TUN ইনবাউন্ডে `include_interface` ও `exclude_interface` অপশন যুক্ত করা হয়েছে
* নেটওয়ার্ক না থাকলে বা ডিভাইস নিষ্ক্রিয় থাকলে নিয়মিত কাজগুলি সাময়িকভাবে বন্ধ রাখা হয়
* Android ও Apple প্ল্যাটফর্মের ক্লায়েন্টগুলি উন্নত করা হয়েছে

*1*:

[TUIC ইনবাউন্ড](/configuration/inbound/tuic/) ও [TUIC আউটবাউন্ড](/configuration/outbound/tuic/) দেখুন।

**2**:

এটি TUIC-এর জন্য [UDP over TCP প্রোটোকলের](/configuration/shared/udp-over-tcp/) একটি পোর্ট। TUIC-এ যে QUIC স্ট্রিমভিত্তিক UDP রিলে মোড নেই, সেই সুবিধা দিতেই এটি তৈরি। এটি অতিরিক্ত একটি প্রোটোকল বলে সার্ভার হিসেবে sing-box বা এই প্রোটোকলের সাথে সামঞ্জস্যপূর্ণ অন্য কোনও প্রোগ্রাম ব্যবহার করতে হবে।

সাধারণ UDP প্রক্সি ব্যবহারের ক্ষেত্রে এই মোডে কোনও সুবিধা নেই। শুধু স্ট্রিমিং UDP ট্র্যাফিক (মূলত QUIC স্ট্রিম) রিলে করার জন্য এটি ব্যবহার করা উচিত।

*3*:

sing-box Go 1.21 দিয়ে কম্পাইল করা প্রয়োজন।

#### 1.4.0-rc.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.4.0-rc.2

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.4.0-rc.1

* TUIC UDP-এর সমস্যা সমাধান করা হয়েছে

#### 1.4.0-beta.6

* TUIC ক্লায়েন্টে `udp_over_stream` অপশন যুক্ত করা হয়েছে **1**
* TUN ইনবাউন্ডে `include_interface` ও `exclude_interface` অপশন যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

এটি TUIC-এর জন্য [UDP over TCP প্রোটোকলের](/configuration/shared/udp-over-tcp/) একটি পোর্ট। TUIC-এ যে QUIC স্ট্রিমভিত্তিক UDP রিলে মোড নেই, সেই সুবিধা দিতেই এটি তৈরি। এটি অতিরিক্ত একটি প্রোটোকল বলে সার্ভার হিসেবে sing-box বা এই প্রোটোকলের সাথে সামঞ্জস্যপূর্ণ অন্য কোনও প্রোগ্রাম ব্যবহার করতে হবে।

সাধারণ UDP প্রক্সি ব্যবহারের ক্ষেত্রে এই মোডে কোনও সুবিধা নেই। শুধু স্ট্রিমিং UDP ট্র্যাফিক (মূলত QUIC স্ট্রিম) রিলে করার জন্য এটি ব্যবহার করা উচিত।

#### 1.4.0-beta.5

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.4.0-beta.4

* গ্রাফিক্যাল ক্লায়েন্ট: গ্রুপ প্রসারিত আছে কি না তা সংরক্ষণ করা হয়
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.4.0-beta.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.4.0-beta.2

* MultiPath TCP সমর্থন যুক্ত করা হয়েছে **1**
* আপস্ট্রিম পরিবর্তনের কারণে Go 1.18 ও 1.19-এ QUIC সমর্থন বন্ধ করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

*1*:

sing-box Go 1.21 দিয়ে কম্পাইল করা প্রয়োজন।

#### 1.4.0-beta.1

* TUIC সমর্থন যুক্ত করা হয়েছে **1**
* নেটওয়ার্ক না থাকলে বা ডিভাইস নিষ্ক্রিয় থাকলে নিয়মিত কাজগুলি সাময়িকভাবে বন্ধ রাখা হয়
* ত্রুটি সংশোধন এবং উন্নতি

*1*:

[TUIC ইনবাউন্ড](/configuration/inbound/tuic/) ও [TUIC আউটবাউন্ড](/configuration/outbound/tuic/) দেখুন।

#### 1.3.6

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.3.5

* ত্রুটি সংশোধন এবং উন্নতি
* আমাদের [Apple tvOS](/clients/apple/) ক্লায়েন্ট অ্যাপ্লিকেশন চালু করা হয়েছে **1**
* Android ক্লায়েন্টে অ্যাপভিত্তিক প্রক্সি এবং অ্যাপ ইনস্টল বা আপডেট হলে ট্রিগার করার সুবিধা যুক্ত করা হয়েছে
* Android/iOS/macOS ক্লায়েন্টে প্রোফাইল শেয়ার করার সুবিধা যুক্ত করা হয়েছে

**1**:

tvOS 17 প্রয়োজন হওয়ায় আপাতত অ্যাপটি App Store-এ জমা দেওয়া যাচ্ছে না। এটি শুধু TestFlight থেকে ডাউনলোড করা যায়।

#### 1.3.4

* ত্রুটি সংশোধন এবং উন্নতি
* আমরা এখন [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)-এ আছি, বরাবরের মতোই সম্পূর্ণ বিনামূল্যে! মনে রাখবেন, পর্যালোচনার প্রক্রিয়া আরও কঠোর ও ধীর হওয়ায় স্টোরের সংস্করণগুলি প্রকাশ পেতে দেরি হবে।
* আমরা macOS ক্লায়েন্টের একটি স্ট্যান্ডঅ্যালোন সংস্করণ তৈরি করেছি (মূল Application Extension বিতরণের জন্য App Store-এর ওপর নির্ভরশীল)। রিলিজের ফাইলগুলি থেকে SFM-version-universal.zip নামে এটি ডাউনলোড করতে পারেন।

#### 1.3.3

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.3.1-rc.1

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3.1-beta.3

* আমাদের [নতুন iOS](/clients/apple/) ও [macOS](/clients/apple/) ক্লায়েন্ট অ্যাপ্লিকেশন চালু করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

পুরানো TestFlight লিঙ্ক ও অ্যাপ আর কার্যকর নয়।

#### 1.3.1-beta.2

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3.1-beta.1

* ত্রুটি সংশোধন এবং উন্নতি

### 1.3.0

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

1.2-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* [FakeIP](/configuration/dns/fakeip/) সমর্থন যুক্ত করা হয়েছে **1**
* মাল্টিপ্লেক্স উন্নত করা হয়েছে **2**
* [DNS রিভার্স ম্যাপিং](/configuration/dns#reverse_mapping) সমর্থন যুক্ত করা হয়েছে
* `rewrite_ttl` DNS রুল অ্যাকশন যুক্ত করা হয়েছে
* `store_fakeip` Clash API অপশন যুক্ত করা হয়েছে
* [WireGuard](/configuration/outbound/wireguard#peers) আউটবাউন্ডে একাধিক পিয়ারের সমর্থন যুক্ত করা হয়েছে
* লুপব্যাক শনাক্ত করার সুবিধা যুক্ত করা হয়েছে
* Clash API-এ Clash.Meta API-এর সাথে সামঞ্জস্য যুক্ত করা হয়েছে
* Clash-এর নির্দিষ্ট `external_ui` ডিরেক্টরি খালি থাকলে ডিফল্টভাবে Yacd-meta ডাউনলোড করা হয়
* HTTP আউটবাউন্ডে পাথ ও হেডার অপশন যুক্ত করা হয়েছে
* নেটওয়ার্ক বদলালে URLTest দিয়ে আবার পরীক্ষা করা হয়
* iOS-এ `system` TUN স্ট্যাকের সমস্যা সমাধান করা হয়েছে
* Android/iOS-এ নেটওয়ার্ক মনিটরের সমস্যা সমাধান করা হয়েছে
* VLESS ও XUDP প্রোটোকল আপডেট করা হয়েছে
* Clash API-এর মতো ট্র্যাফিক পরিসংখ্যান ব্যবস্থার সাথে splice ব্যবহারের সুবিধা যুক্ত করা হয়েছে
* নিষ্ক্রিয় সংযোগের মেমরি ব্যবহার উল্লেখযোগ্যভাবে কমানো হয়েছে
* DNS ক্যাশিং উন্নত করা হয়েছে
* DNS-এর জন্য `independent_cache` [অপশন](/configuration/dns#independent_cache) যুক্ত করা হয়েছে
* Shadowsocks ক্লায়েন্ট নতুন করে ইমপ্লিমেন্ট করা হয়েছে
* VLESS আউটবাউন্ডে মাল্টিপ্লেক্স সমর্থন যুক্ত করা হয়েছে
* সিস্টেম TUN স্ট্যাক কাজ করার জন্য Windows ফায়ারওয়াল রুল স্বয়ংক্রিয়ভাবে যোগ করা হয়
* ShadowTLS ক্লায়েন্টে TLS 1.2 সমর্থনের সমস্যা সমাধান করা হয়েছে
* Clash ক্যাশ ফাইলের জন্য `cache_id` [অপশন](/configuration/experimental/cache-file/#cache_id) যুক্ত করা হয়েছে
* Android-এ `local` DNS ট্রান্সপোর্টের সমস্যা সমাধান করা হয়েছে

*1*:

আরও জানতে [প্রায়শই জিজ্ঞাসিত প্রশ্ন](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) দেখুন।

*2*:

নতুন `h2mux` মাল্টিপ্লেক্স প্রোটোকল ও `padding` মাল্টিপ্লেক্স অপশন যোগ করা হয়েছে। [মাল্টিপ্লেক্স](/configuration/shared/multiplex/) দেখুন।

#### 1.3-rc2

* Android-এ `local` DNS ট্রান্সপোর্টের সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3-rc1

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3-beta14

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.3-beta13

* fakeip ডোমেইন রিজলভ করার সমস্যা সমাধান করা হয়েছে  **1**
* L3 রাউটিং অপ্রচলিত ঘোষণা করা হয়েছে
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

**1**:

সংযোগের গন্তব্য অ্যাড্রেস fakeip থেকে পাওয়া গেলে fakeip ধরনের সার্ভারযুক্ত DNS রুলগুলি বাদ দেওয়া হবে।

#### 1.3-beta12

* সিস্টেম TUN স্ট্যাক কাজ করার জন্য Windows ফায়ারওয়াল রুল স্বয়ংক্রিয়ভাবে যোগ করা হয়
* ShadowTLS ক্লায়েন্টে TLS 1.2 সমর্থনের সমস্যা সমাধান করা হয়েছে
* Clash ক্যাশ ফাইলের জন্য `cache_id` [অপশন](/configuration/experimental/cache-file/#cache_id) যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.3-beta11

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3-beta10

* সরাসরি কপি করার পদ্ধতি উন্নত করা হয়েছে **1**
* DNS ক্যাশিং উন্নত করা হয়েছে
* DNS-এর জন্য `independent_cache` [অপশন](/configuration/dns#independent_cache) যুক্ত করা হয়েছে
* Shadowsocks ক্লায়েন্ট নতুন করে ইমপ্লিমেন্ট করা হয়েছে **2**
* VLESS আউটবাউন্ডে মাল্টিপ্লেক্স সমর্থন যুক্ত করা হয়েছে
* WireGuard gVisor TCP সংযোগের জন্য TCP কিপ-অ্যালাইভ সেট করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

* Clash API-এর মতো ট্র্যাফিক পরিসংখ্যান ব্যবস্থার সাথে splice ব্যবহারের সুবিধা যুক্ত করা হয়েছে
* নিষ্ক্রিয় সংযোগের মেমরি ব্যবহার উল্লেখযোগ্যভাবে কমানো হয়েছে

**2**:

পারফরম্যান্স উন্নত করা হয়েছে এবং মেমরি ব্যবহার কমানো হয়েছে।

#### 1.3-beta9

* মাল্টিপ্লেক্স উন্নত করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

*1*:

নতুন `h2mux` মাল্টিপ্লেক্স প্রোটোকল ও `padding` মাল্টিপ্লেক্স অপশন যোগ করা হয়েছে। [মাল্টিপ্লেক্স](/configuration/shared/multiplex/) দেখুন।

#### 1.2.6

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3-beta8

* iOS-এ `system` TUN স্ট্যাকের সমস্যা সমাধান করা হয়েছে
* Android/iOS-এ নেটওয়ার্ক মনিটরের সমস্যা সমাধান করা হয়েছে
* VLESS ও XUDP প্রোটোকল আপডেট করা হয়েছে **1**
* ত্রুটি সংশোধন এবং উন্নতি

*1*:

vision ফ্লো সক্রিয় থাকলে VLESS-এর XUDP-এর ক্ষেত্রে এই আপডেটটি আগের সংস্করণের সাথে সামঞ্জস্যপূর্ণ নয়।

#### 1.3-beta7

* HTTP আউটবাউন্ডে `path` ও `headers` অপশন যুক্ত করা হয়েছে
* Shadowsocks লিগ্যাসি AEAD ইনবাউন্ডে একাধিক ব্যবহারকারীর সমর্থন যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.2.4

* ত্রুটি সংশোধন এবং উন্নতি

#### 1.3-beta6

* WireGuard-এ পুনঃসংযোগের সমস্যা সমাধান করা হয়েছে
* নেটওয়ার্ক বদলালে URLTest দিয়ে আবার পরীক্ষা করা হয়
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3-beta5

* Clash API-এ Clash.Meta API-এর সাথে সামঞ্জস্য যুক্ত করা হয়েছে
* Clash-এর নির্দিষ্ট `external_ui` ডিরেক্টরি খালি থাকলে ডিফল্টভাবে Yacd-meta ডাউনলোড করা হয়
* HTTP আউটবাউন্ডে পাথ ও হেডার অপশন যুক্ত করা হয়েছে
* ত্রুটি সংশোধন এবং উন্নতি

#### 1.3-beta4

* ত্রুটি সংশোধন করা হয়েছে

#### 1.3-beta2

* Clash-এর নির্দিষ্ট `external_ui` ডিরেক্টরি খালি থাকলে clash-dashboard ডাউনলোড করা হয়
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.3-beta1

* [DNS রিভার্স ম্যাপিং](/configuration/dns#reverse_mapping) সমর্থন যুক্ত করা হয়েছে
* [L3 রাউটিং](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) সমর্থন যুক্ত করা হয়েছে **1**
* `rewrite_ttl` DNS রুল অ্যাকশন যুক্ত করা হয়েছে
* [FakeIP](/configuration/dns/fakeip/) সমর্থন যুক্ত করা হয়েছে **2**
* `store_fakeip` Clash API অপশন যুক্ত করা হয়েছে
* [WireGuard](/configuration/outbound/wireguard#peers) আউটবাউন্ডে একাধিক পিয়ারের সমর্থন যুক্ত করা হয়েছে
* লুপব্যাক শনাক্ত করার সুবিধা যুক্ত করা হয়েছে

*1*:

বর্তমানে এর মাধ্যমে [সরাসরি WireGuard-এ সংযোগ রাউট](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) করা বা IP স্তরে সংযোগ ব্লক করা যায়।

*2*:

আরও জানতে [প্রায়শই জিজ্ঞাসিত প্রশ্ন](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) দেখুন।

#### 1.2.3

* আমাদের [নতুন Android ক্লায়েন্ট অ্যাপ্লিকেশন](/clients/android/) চালু করা হয়েছে
* UDP ডোমেইন গন্তব্যের NAT উন্নত করা হয়েছে
* reality প্রোটোকল আপডেট করা হয়েছে
* DNS রেসপন্সের TTL গণনার সমস্যা সমাধান করা হয়েছে
* V2Ray HTTP ট্রান্সপোর্টের সামঞ্জস্যজনিত সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.2.2

* DNS রুলে `any` আউটবাউন্ড গ্রহণ করা হয় **1**
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

*1*:

এখন সার্ভারের অ্যাড্রেস সংক্রান্ত কোয়েরি মেলাতে `domain` রুলে সব সার্ভারের ডোমেইন লেখার পরিবর্তে `any` আউটবাউন্ড রুল ব্যবহার করতে পারেন।

#### 1.2.1

* V2Ray HTTP ট্রান্সপোর্টের অনুরোধে ডিফল্ট হোস্ট অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে
* macOS-এ TUN চালু বা বন্ধ করলে DNS ক্যাশ সাফ করা হয়
* systemd-resolved-এর সাথে TUN-এর DNS হাইজ্যাকিংয়ের সামঞ্জস্যজনিত সমস্যা সমাধান করা হয়েছে

### 1.2.0

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

1.1-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* আমাদের [নতুন iOS ক্লায়েন্ট অ্যাপ্লিকেশন](/clients/apple/) চালু করা হয়েছে
* [UDP over TCP প্রোটোকল সংস্করণ 2](/configuration/shared/udp-over-tcp/) চালু করা হয়েছে
* TUN ইনবাউন্ডে [প্ল্যাটফর্ম অপশন](/configuration/inbound/tun#platform) যুক্ত করা হয়েছে
* [ShadowTLS প্রোটোকল v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) যুক্ত করা হয়েছে
* [VLESS সার্ভার](/configuration/inbound/vless/) ও [vision](/configuration/outbound/vless#flow) সমর্থন যুক্ত করা হয়েছে
* [reality TLS](/configuration/shared/tls/) সমর্থন যুক্ত করা হয়েছে
* [NTP সার্ভিস](/configuration/ntp/) যুক্ত করা হয়েছে
* [DHCP DNS সার্ভার](/configuration/dns/server/) সমর্থন যুক্ত করা হয়েছে
* SSH [হোস্ট কী যাচাইয়ের](/configuration/outbound/ssh/) সুবিধা যুক্ত করা হয়েছে
* [query_type](/configuration/dns/rule/) DNS রুল আইটেম যুক্ত করা হয়েছে
* V2Ray ট্রান্সপোর্টে ফলব্যাকের সমর্থন যুক্ত করা হয়েছে
* HTTP-ভিত্তিক V2Ray ট্রান্সপোর্টগুলিতে কাস্টম TLS সার্ভারের সমর্থন যুক্ত করা হয়েছে
* HTTP-ভিত্তিক V2Ray ট্রান্সপোর্টগুলিতে কার্যকারিতা পরীক্ষার সুবিধা যুক্ত করা হয়েছে
* একাধিক কনফিগারেশনের সমর্থন যুক্ত করা হয়েছে

#### 1.2-rc1

* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.2-beta10

* একাধিক কনফিগারেশনের সমর্থন যুক্ত করা হয়েছে **1**
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

*1*:

এখন আপনি `--config` বা `-c` প্যারামিটার একাধিকবার দিতে পারেন অথবা কোনও ডিরেক্টরির সব কনফিগারেশন ফাইল লোড করতে নতুন `--config-directory` বা `-C` প্যারামিটার ব্যবহার করতে পারেন।

লোড করা কনফিগারেশন ফাইলগুলি নাম অনুযায়ী সাজানো হয়। কোন ক্রমে ফাইলগুলি একীভূত হবে তা নিয়ন্ত্রণ করতে চাইলে ফাইলের নামের শুরুতে সংখ্যা যোগ করুন।

#### 1.1.7

* VMess সার্ভারের স্থিতিশীলতা উন্নত করা হয়েছে
* Windows-এ `auto_detect_interface` দিয়ে ডিফল্ট ইন্টারফেস ভুলভাবে শনাক্ত হওয়ার সমস্যা সমাধান করা হয়েছে
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.2-beta9

* [UDP over TCP প্রোটোকল সংস্করণ 2](/configuration/shared/udp-over-tcp/) চালু করা হয়েছে
* HTTP-ভিত্তিক V2Ray ট্রান্সপোর্টগুলিতে কার্যকারিতা পরীক্ষার সুবিধা যুক্ত করা হয়েছে
* reality TLS কনফিগারেশনে short_id-এর দৈর্ঘ্যের সীমা সরানো হয়েছে
* ত্রুটি সংশোধন করা হয়েছে এবং নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.2-beta8

* reality ও uTLS লাইব্রেরি আপডেট করা হয়েছে
* Windows-এ `auto_detect_interface` দিয়ে ডিফল্ট ইন্টারফেস ভুলভাবে শনাক্ত হওয়ার সমস্যা সমাধান করা হয়েছে

#### 1.2-beta7

* VLESS-এর vision সাব-প্রোটোকল ও Xray-core ক্লায়েন্টের মধ্যে সামঞ্জস্যজনিত সমস্যা সমাধান করা হয়েছে
* VMess সার্ভারের স্থিতিশীলতা উন্নত করা হয়েছে

#### 1.2-beta6

* আমাদের [নতুন iOS ক্লায়েন্ট অ্যাপ্লিকেশন](/clients/apple/) চালু করা হয়েছে
* TUN ইনবাউন্ডে [প্ল্যাটফর্ম অপশন](/configuration/inbound/tun#platform) যুক্ত করা হয়েছে
* HTTP-ভিত্তিক V2Ray ট্রান্সপোর্টগুলিতে কাস্টম TLS সার্ভারের সমর্থন যুক্ত করা হয়েছে
* generate কমান্ডগুলি যুক্ত করা হয়েছে
* VLESS-এ ডিফল্টভাবে XUDP সক্রিয় করা হয়েছে
* reality সার্ভার আপডেট করা হয়েছে
* vision প্রোটোকল আপডেট করা হয়েছে
* [VLESS সার্ভারে ব্যবহারকারীর ফ্লো](/configuration/inbound/vless#usersflow) ঠিক করা হয়েছে
* ত্রুটি সংশোধন
* নির্ভরতাগুলি আপডেট করা হয়েছে

#### 1.2-beta5

* [VLESS সার্ভার](/configuration/inbound/vless/) ও [vision](/configuration/outbound/vless#flow) সমর্থন যুক্ত করা হয়েছে
* [reality TLS](/configuration/shared/tls/) সমর্থন যুক্ত করা হয়েছে
* প্রাইভেট অ্যাড্রেস মেলানোর সমস্যা সমাধান করা হয়েছে

#### 1.1.6

* VMess অনুরোধ উন্নত করা হয়েছে
* Linux-এ IPv6 রিডাইরেক্টের সমস্যা সমাধান করা হয়েছে
* GeoIP-এর private মেলানোর সমস্যা সমাধান করা হয়েছে
* Hysteria UDP মেসেজ পার্স করার সমস্যা সমাধান করা হয়েছে
* SOCKS সংযোগের রেসপন্স ঠিক করা হয়েছে
* ট্রান্সপোর্ট সক্রিয় থাকলে VMess হেডার সুরক্ষা বন্ধ রাখা হয়
* QUIC v2-এর সংস্করণ নম্বর ও প্রাথমিক সল্ট আপডেট করা হয়েছে

#### 1.2-beta4

* [NTP সার্ভিস](/configuration/ntp/) যুক্ত করা হয়েছে
* ShadowTLS-এ একাধিক সার্ভারের নাম ও একাধিক ব্যবহারকারীর সমর্থন যুক্ত করা হয়েছে
* ShadowTLS v3-এ স্ট্রিক্ট মোডের সমর্থন যুক্ত করা হয়েছে
* ShadowTLS v3-এ uTLS সমর্থন যুক্ত করা হয়েছে

#### 1.2-beta3

* QUIC v2-এর সংস্করণ নম্বর ও প্রাথমিক সল্ট আপডেট করা হয়েছে
* ShadowTLS v3 ইমপ্লিমেন্টেশনের সমস্যা সমাধান করা হয়েছে

#### 1.2-beta2

* [ShadowTLS প্রোটোকল v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) যুক্ত করা হয়েছে
* V2Ray ট্রান্সপোর্টে ফলব্যাকের সমর্থন যুক্ত করা হয়েছে
* Hysteria UDP মেসেজ পার্স করার সমস্যা সমাধান করা হয়েছে
* SOCKS সংযোগের রেসপন্স ঠিক করা হয়েছে
* ট্রান্সপোর্ট সক্রিয় থাকলে VMess হেডার সুরক্ষা বন্ধ রাখা হয়

#### 1.2-beta1

* [DHCP DNS সার্ভার](/configuration/dns/server/) সমর্থন যুক্ত করা হয়েছে
* SSH [হোস্ট কী যাচাইয়ের](/configuration/outbound/ssh/) সুবিধা যুক্ত করা হয়েছে
* [query_type](/configuration/dns/rule/) DNS রুল আইটেম যুক্ত করা হয়েছে
* V2Ray [ব্যবহারকারীর পরিসংখ্যান](/configuration/experimental/v2ray-api/#statsusers) API যুক্ত করা হয়েছে
* নতুন Clash DNS কোয়েরি API যুক্ত করা হয়েছে
* VMess অনুরোধ উন্নত করা হয়েছে
* Linux-এ IPv6 রিডাইরেক্টের সমস্যা সমাধান করা হয়েছে
* GeoIP-এর private মেলানোর সমস্যা সমাধান করা হয়েছে

#### 1.1.5

* Go 1.20 সমর্থন যুক্ত করা হয়েছে
* ইনবাউন্ডের ডিফল্ট DF মান ঠিক করা হয়েছে
* Naive ইনবাউন্ডে auth_user রাউটের সমস্যা সমাধান করা হয়েছে
* gRPC lite হেডার ঠিক করা হয়েছে
* রাউট রুলে ডোমেইনের বড় ও ছোট হাতের অক্ষরের পার্থক্য উপেক্ষা করা হয়

#### 1.1.4

* DNS লগের সমস্যা সমাধান করা হয়েছে
* h2 সংযোগ বন্ধ হওয়ার পরেও তাতে লেখার সমস্যা সমাধান করা হয়েছে
* শুধু IPv6 অ্যাড্রেস থেকে UDP DNS ট্রান্সপোর্ট তৈরির সমস্যা সমাধান করা হয়েছে

#### 1.1.2

* HTTP প্রক্সির প্রমাণীকরণ সংক্রান্ত সমস্যা সমাধান করা হয়েছে
* স্ট্রিম প্যাকেট সংযোগ থেকে ব্যবহারকারীর তথ্য পাওয়ার সমস্যা সমাধান করা হয়েছে
* DNS রেসপন্সের TTL ঠিক করা হয়েছে
* প্যাকেট সংযোগ ওভাররাইড করার সমস্যা সমাধান করা হয়েছে
* সিস্টেম প্রক্সির বাইপাস তালিকা আর ওভাররাইড করা হয় না
* DNS লগ উন্নত করা হয়েছে

#### 1.1.1

* ACME কনফিগারেশনের সমস্যা সমাধান করা হয়েছে
* VMess প্যাকেট সংযোগের সমস্যা সমাধান করা হয়েছে
* quic-go-তে DF সেট করার ত্রুটির বার্তা বন্ধ করা হয়েছে

#### 1.1

* Clash ক্যাশ বন্ধ করার সমস্যা সমাধান করা হয়েছে

1.0-এর পর থেকে গুরুত্বপূর্ণ পরিবর্তনসমূহ:

* Android VPNService-এর সাথে ব্যবহারের সুবিধা যুক্ত করা হয়েছে
* WireGuard আউটবাউন্ডে TUN সমর্থন যুক্ত করা হয়েছে
* সিস্টেম TUN স্ট্যাক যুক্ত করা হয়েছে
* কনফিগারেশনের জন্য কমেন্ট ফিল্টার যুক্ত করা হয়েছে
* প্রক্সি প্রোটোকল হেডার ঐচ্ছিক করার অপশন যুক্ত করা হয়েছে
* Clash মোড ও তার অবস্থা সংরক্ষণের সুবিধা যুক্ত করা হয়েছে
* আউটবাউন্ড TLS অপশনে TLS ECH ও uTLS সমর্থন যুক্ত করা হয়েছে
* অভ্যন্তরীণ simple-obfs ও v2ray-plugin যুক্ত করা হয়েছে
* ShadowsocksR আউটবাউন্ড যুক্ত করা হয়েছে
* VLESS আউটবাউন্ড ও XUDP যুক্ত করা হয়েছে
* Hysteria TCP হ্যান্ডশেকের উত্তরের জন্য আর অপেক্ষা করা হয় না
* সব ইনবাউন্ডে V2Ray mux সমর্থন যুক্ত করা হয়েছে
* VMess-এর জন্য XUDP সমর্থন যুক্ত করা হয়েছে
* WebSocket রাইটার উন্নত করা হয়েছে
* TProxy-তে ডেটা ফেরত লেখার পদ্ধতি উন্নত করা হয়েছে
* Windows-এ একাধিক নেটওয়ার্ক ইন্টারফেসে স্বাভাবিক DNS রিজলিউশন পদ্ধতির কারণে DNS লিকের সমস্যা সমাধান করা হয়েছে
* sniff_timeout লিসেন অপশন যুক্ত করা হয়েছে
* TUN-এ কাস্টম রাউটের সমর্থন যুক্ত করা হয়েছে
* WireGuard-এর সংরক্ষিত বাইট কাস্টমাইজ করার অপশন যুক্ত করা হয়েছে
* bind_address-কে IPv4 ও IPv6-এর জন্য আলাদা করা হয়েছে
* ShadowTLS v1 ও v2 সমর্থন যুক্ত করা হয়েছে

#### 1.1-rc1

* h2 সার্ভারের TLS কনফিগারেশন ঠিক করা হয়েছে
* Shadowsocks মাল্টি-ইউজার ইনবাউন্ডে ভুল মেথড দিলে ক্র্যাশ হওয়ার সমস্যা সমাধান করা হয়েছে
* UDP লিসেন করার সমস্যা সমাধান করা হয়েছে
* macOS-এ অবৈধ প্যাকেট পরীক্ষা করার সমস্যা সমাধান করা হয়েছে

#### 1.1-beta18

* ShadowTLS সার্ভারে সক্রিয় প্রোবের বিরুদ্ধে সুরক্ষা জোরদার করা হয়েছে **1**

**1**:

`fallback_after` অপশনটি সরানো হয়েছে।

#### 1.1-beta17

* ShadowTLS সার্ভারের সমস্যা সমাধান করা হয়েছে **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) অপশন যোগ করা হয়েছে।

#### 1.0.7

* নতুন x/h2 ডেডলাইনের সমর্থন যুক্ত করা হয়েছে
* কপি পাইপের সমস্যা সমাধান করা হয়েছে
* xplus প্যাকেট ডিক্রিপ্ট করার সমস্যা সমাধান করা হয়েছে
* macOS Ventura-তে প্রসেসের নাম মেলানোর সমস্যা সমাধান করা হয়েছে
* smux কিপ-অ্যালাইভের সমস্যা সমাধান করা হয়েছে
* VMess অনুরোধের বাফারের সমস্যা সমাধান করা হয়েছে
* h2c ট্রান্সপোর্টের সমস্যা সমাধান করা হয়েছে
* Tor GeoIP-এর সমস্যা সমাধান করা হয়েছে
* mux ক্লায়েন্টে UDP সংযোগের সমস্যা সমাধান করা হয়েছে
* ডিফল্ট DNS ট্রান্সপোর্ট কৌশল ঠিক করা হয়েছে

#### 1.1-beta16

* ShadowTLS সার্ভার উন্নত করা হয়েছে
* ডিফল্ট DNS ট্রান্সপোর্ট কৌশল ঠিক করা হয়েছে
* uTLS v1.2.0-এ আপডেট করা হয়েছে

#### 1.1-beta15

* নতুন x/h2 ডেডলাইনের সমর্থন যুক্ত করা হয়েছে
* mux ক্লায়েন্টে UDP সংযোগের সমস্যা সমাধান করা হয়েছে
* DNS বাফারের সমস্যা সমাধান করা হয়েছে
* QUIC DNS-এর পুনঃচেষ্টার সমস্যা সমাধান করা হয়েছে
* TLS কনফিগারেশন তৈরির সমস্যা সমাধান করা হয়েছে
* WebSocket ALPN-এর সমস্যা সমাধান করা হয়েছে
* Tor GeoIP-এর সমস্যা সমাধান করা হয়েছে

#### 1.1-beta14

* Hysteria ইনবাউন্ডে একাধিক ব্যবহারকারীর সমর্থন যুক্ত করা হয়েছে **1**
* স্ট্যান্ডার্ড gRPC-তে কাস্টম TLS ক্লায়েন্টের সমর্থন যুক্ত করা হয়েছে
* smux কিপ-অ্যালাইভের সমস্যা সমাধান করা হয়েছে
* VMess অনুরোধের বাফারের সমস্যা সমাধান করা হয়েছে
* ডিফল্ট স্থানীয় DNS সার্ভারের আচরণ ঠিক করা হয়েছে
* h2c ট্রান্সপোর্টের সমস্যা সমাধান করা হয়েছে

*1*:

`auth` ও `auth_str` ফিল্ডের পরিবর্তে `users` ফিল্ড ব্যবহার করা হয়েছে।

#### 1.1-beta13

* WireGuard আউটবাউন্ডে ওয়ার্কারের সংখ্যা কাস্টমাইজ করার অপশন যুক্ত করা হয়েছে
* bind_address-কে IPv4 ও IPv6-এর জন্য আলাদা করা হয়েছে
* WFP নিয়ন্ত্রণ স্ট্রিক্ট রাউটে স্থানান্তর করা হয়েছে
* WireGuard আউটবাউন্ড বন্ধ করার সময় প্যানিকের সমস্যা সমাধান করা হয়েছে
* macOS Ventura-তে প্রসেসের নাম মেলানোর সমস্যা সমাধান করা হয়েছে
* QUIC সংযোগ মাইগ্রেশনের সমস্যা সমাধান করেছেন @HyNetwork
* QUIC ক্লায়েন্টের SNI পরিচালনার সমস্যা সমাধান করেছেন @HyNetwork

#### 1.1-beta12

* uTLS কনফিগারেশন ঠিক করা হয়েছে
* quic-go v0.30.0-এ আপডেট করা হয়েছে
* cloudflare-tls go1.18.7-এ আপডেট করা হয়েছে

#### 1.1-beta11

* WireGuard-এর সংরক্ষিত বাইট কাস্টমাইজ করার অপশন যুক্ত করা হয়েছে
* ShadowTLS v2-এর সমস্যা সমাধান করা হয়েছে
* h3 DNS ট্রান্সপোর্টের সমস্যা সমাধান করা হয়েছে
* কপি পাইপের সমস্যা সমাধান করা হয়েছে
* xplus প্যাকেট ডিক্রিপ্ট করার সমস্যা সমাধান করা হয়েছে
* V2Ray API-এর সমস্যা সমাধান করা হয়েছে
* নেটওয়ার্ক না থাকার ত্রুটির বার্তা বন্ধ করা হয়েছে
* স্থানীয় DNS ট্রান্সপোর্ট উন্নত করা হয়েছে

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) লিসেন অপশন যুক্ত করা হয়েছে
* TUN-এ [কাস্টম রাউটের](/configuration/inbound/tun#inet4_route_address) সমর্থন যুক্ত করা হয়েছে **1**
* ইন্টারফেস মনিটরের সমস্যা সমাধান করা হয়েছে
* WebSocket হেডরুমের সমস্যা সমাধান করা হয়েছে
* uTLS হ্যান্ডশেকের সমস্যা সমাধান করা হয়েছে
* SSH আউটবাউন্ডের সমস্যা সমাধান করা হয়েছে
* একাধিক অংশে বিভক্ত QUIC ClientHello স্নিফ করার সমস্যা সমাধান করা হয়েছে
* Hysteria-এর জন্য DF ঠিক করা হয়েছে
* Naive-এর ওভারফ্লো সমস্যা সমাধান করা হয়েছে
* UDP সংযোগের আগে গন্তব্য পরীক্ষা করা হয়
* uTLS v1.1.5-এ আপডেট করা হয়েছে
* tfo-go v2.0.2-এ আপডেট করা হয়েছে
* fsnotify v1.6.0-এ আপডেট করা হয়েছে
* grpc v1.50.1-এ আপডেট করা হয়েছে

*1*:

Windows-এ `strict_route` সরানো হয়েছে।

#### 1.0.6

* SSH আউটবাউন্ডের সমস্যা সমাধান করা হয়েছে
* একাধিক অংশে বিভক্ত QUIC ClientHello স্নিফ করার সমস্যা সমাধান করা হয়েছে
* Naive-এর ওভারফ্লো সমস্যা সমাধান করা হয়েছে
* UDP সংযোগের আগে গন্তব্য পরীক্ষা করা হয়

#### 1.1-beta9

* Windows রাউটের সমস্যা সমাধান করা হয়েছে **1**
* [V2Ray পরিসংখ্যান API](/configuration/experimental/v2ray-api/) যুক্ত করা হয়েছে
* ShadowTLS v2 সমর্থন যুক্ত করা হয়েছে **2**
* ত্রুটি সংশোধন এবং উন্নতি

**1**:

* Windows-এর [একাধিক নেটওয়ার্ক ইন্টারফেসে স্বাভাবিক DNS রিজলিউশন পদ্ধতির](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) কারণে DNS লিকের সমস্যা সমাধান করা হয়েছে
* চালু বা বন্ধ করার সময় Windows DNS ক্যাশ সাফ করা হয়

**2**:

[ShadowTLS ইনবাউন্ড](/configuration/inbound/shadowtls#version) ও [ShadowTLS আউটবাউন্ড](/configuration/outbound/shadowtls#version) দেখুন।

#### 1.1-beta8

* বন্ধ করার সময় লিকের সমস্যা সমাধান করা হয়েছে
* WebSocket রাইটার উন্নত করা হয়েছে
* TProxy-তে ডেটা ফেরত লেখার পদ্ধতি উন্নত করা হয়েছে
* 4in6 প্রক্রিয়াকরণ উন্নত করা হয়েছে
* Shadowsocks প্লাগইনগুলির সমস্যা সমাধান করা হয়েছে
* ট্রান্সপোর্ট সংযোগে সোর্স অ্যাড্রেস অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে
* FQDN ব্যবহার করে SOCKS5 আউটবাউন্ড সংযোগের সমস্যা সমাধান করা হয়েছে
* grpc-go থেকে সোর্স অ্যাড্রেস পড়ার সমস্যা সমাধান করা হয়েছে

#### 1.0.5

* ট্রান্সপোর্ট সংযোগে সোর্স অ্যাড্রেস অনুপস্থিত থাকার সমস্যা সমাধান করা হয়েছে
* FQDN ব্যবহার করে SOCKS5 আউটবাউন্ড সংযোগের সমস্যা সমাধান করা হয়েছে
* grpc-go থেকে সোর্স অ্যাড্রেস পড়ার সমস্যা সমাধান করা হয়েছে

#### 1.1-beta7

* VMess ইনবাউন্ডে V2Ray mux ও XUDP সমর্থন যুক্ত করা হয়েছে
* VMess আউটবাউন্ডে XUDP সমর্থন যুক্ত করা হয়েছে
* ডাইরেক্ট আউটবাউন্ডে ডিফল্টভাবে DF বন্ধ রাখা হয়
* 1.1-beta6-এর ত্রুটিগুলি সংশোধন করা হয়েছে

#### 1.1-beta6

* [URLTest আউটবাউন্ড](/configuration/outbound/urltest/) যুক্ত করা হয়েছে
* 1.1-beta5-এর ত্রুটিগুলি সংশোধন করা হয়েছে

#### 1.1-beta5

* version কমান্ডে ট্যাগ দেখানো হয়
* Clash-এর স্বাগত পৃষ্ঠা থেকে বাহ্যিক UI-এ রিডাইরেক্ট করা হয়
* ShadowsocksR ইমপ্লিমেন্টেশন Clash-এ স্থানান্তর করা হয়েছে
* gVisor ঐচ্ছিক করা হয়েছে **1**
* miekg/dns ব্যবহার করে পুনর্গঠন করা হয়েছে
* বাইন্ড নিয়ন্ত্রণ পুনর্গঠন করা হয়েছে
* go1.18-এ বিল্ড করার সমস্যা সমাধান করা হয়েছে
* Clash-এর store-selected-এর সমস্যা সমাধান করা হয়েছে
* gRPC সংযোগ বন্ধ করার সমস্যা সমাধান করা হয়েছে
* পোর্ট রুল মেলানোর যুক্তি ঠিক করা হয়েছে
* Clash API-এর প্রক্সির ধরন ঠিক করা হয়েছে

*1*:

`no_gvisor` বিল্ড ট্যাগের পরিবর্তে `with_gvisor` ব্যবহার করা হয়েছে।

ডিফল্ট TUN স্ট্যাক বদলে system করা হয়েছে।

#### 1.0.4

* gRPC সংযোগ বন্ধ করার সমস্যা সমাধান করা হয়েছে
* পোর্ট রুল মেলানোর যুক্তি ঠিক করা হয়েছে
* Clash API-এর প্রক্সির ধরন ঠিক করা হয়েছে

#### 1.1-beta4

* অভ্যন্তরীণ simple-obfs ও v2ray-plugin [Shadowsocks প্লাগইন](/configuration/outbound/shadowsocks#plugin) যুক্ত করা হয়েছে
* [ShadowsocksR আউটবাউন্ড](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) যুক্ত করা হয়েছে
* [VLESS আউটবাউন্ড ও XUDP](/configuration/outbound/vless/) যুক্ত করা হয়েছে
* Hysteria TCP হ্যান্ডশেকের উত্তরের জন্য আর অপেক্ষা করা হয় না
* SOCKS4 ক্লায়েন্টের সমস্যা সমাধান করা হয়েছে
* Hysteria ইনবাউন্ডের সমস্যা সমাধান করা হয়েছে
* একই সময়ে একাধিকবার লেখার সমস্যা সমাধান করা হয়েছে

#### 1.0.3

* SOCKS4 ক্লায়েন্টের সমস্যা সমাধান করা হয়েছে
* Hysteria ইনবাউন্ডের সমস্যা সমাধান করা হয়েছে
* একই সময়ে একাধিকবার লেখার সমস্যা সমাধান করা হয়েছে

#### 1.1-beta3

* HTTP/2 ক্লায়েন্টে কাস্টম TLS ক্লায়েন্ট ব্যবহারের সমস্যা সমাধান করা হয়েছে
* 1.1-beta2-এর ত্রুটিগুলি সংশোধন করা হয়েছে

#### 1.1-beta2

* Clash মোড ও তার অবস্থা সংরক্ষণের সুবিধা যুক্ত করা হয়েছে **1**
* আউটবাউন্ড TLS অপশনে TLS ECH ও uTLS সমর্থন যুক্ত করা হয়েছে **2**
* SOCKS4 অনুরোধের সমস্যা সমাধান করা হয়েছে
* খালি DNS ফলাফল প্রক্রিয়াকরণের সমস্যা সমাধান করা হয়েছে

*1*:

Clash API দিয়ে মোড পরিবর্তন ও `store-selected` এখন সমর্থিত। [পরীক্ষামূলক](/configuration/experimental/) দেখুন।

*2*:

ECH (Encrypted Client Hello) একটি TLS এক্সটেনশন, যার সাহায্যে ক্লায়েন্ট থেকে ClientHello মেসেজের প্রথম অংশ এনক্রিপ্ট করা যায়। [TLS#ECH](/configuration/shared/tls/#ech-ফিল্ড-ech-fields) দেখুন।

uTLS হল “crypto/tls”-এর একটি ফর্ক, যার মাধ্যমে ClientHello ফিঙ্গারপ্রিন্টিং প্রতিরোধ করা যায়। [TLS#uTLS](/configuration/shared/tls#utls) দেখুন।

#### 1.0.2

* SOCKS4 অনুরোধের সমস্যা সমাধান করা হয়েছে
* খালি DNS ফলাফল প্রক্রিয়াকরণের সমস্যা সমাধান করা হয়েছে

#### 1.1-beta1

* Android VPNService-এর সাথে ব্যবহারের সুবিধা যুক্ত করা হয়েছে **1**
* WireGuard আউটবাউন্ডে TUN সমর্থন যুক্ত করা হয়েছে **2**
* সিস্টেম TUN স্ট্যাক যুক্ত করা হয়েছে **3**
* কনফিগারেশনের জন্য কমেন্ট ফিল্টার যুক্ত করা হয়েছে **4**
* প্রক্সি প্রোটোকল হেডার ঐচ্ছিক করার অপশন যুক্ত করা হয়েছে
* smux-এর জন্য সংযোগ আংশিক বন্ধ করার সুবিধা যুক্ত করা হয়েছে
* ডিফল্টভাবে UDP DF সেট করা হয় **5**
* TUN-এর ডিফল্ট MTU 9000 করা হয়েছে
* gVisor 20220905.0-এ আপডেট করা হয়েছে

*1*:

আগের সংস্করণগুলিতে TUN সক্রিয় থাকলে Android VPN কাজ করত না।

এখন VPN-এর ওপর TUN ও TUN-এর ওপর VPN ব্যবহার করা যায়। [TUN ইনবাউন্ড](/configuration/inbound/tun#auto_route) দেখুন।

*2*:

আগের রিলিজগুলিতে WireGuard আউটবাউন্ডের জন্য তুলনামূলকভাবে কম পারফরম্যান্সের gVisor ভার্চুয়াল ইন্টারফেস ব্যবহার করা হত।

স্বয়ংক্রিয়ভাবে সিস্টেম ইন্টারফেস ব্যবহারের সুবিধা থাকায় এখন wireguard-go-এর সমান পারফরম্যান্স পাওয়া যায়।

*3*:

এটি gVisor-এর ওপর নির্ভরশীল নয় এবং কিছু ক্ষেত্রে আরও ভাল পারফরম্যান্স দেয়।

এর সামঞ্জস্য তুলনামূলকভাবে কম এবং কিছু পরিবেশে এটি ব্যবহার করা না-ও যেতে পারে।

*4*:

কমেন্টসহ JSON কনফিগারেশন ফাইল এখন সমর্থিত।

*5*:

UDP ফ্র্যাগমেন্টেশন এখন ডিফল্টভাবে ব্লক করা হয়।

shadowsocks-libev, shadowsocks-rust ও quic-go সহ সবকটিতেই ডিফল্টভাবে সেগমেন্টেশন বন্ধ থাকে।

[ডায়াল ফিল্ড](/configuration/shared/dial#udp_fragment) ও [লিসেন ফিল্ড](/configuration/shared/listen#udp_fragment) দেখুন।

#### 1.0.1

* ip_cidr-এ 4in6 অ্যাড্রেস মেলানোর সমস্যা সমাধান করা হয়েছে
* Clash API-এ লগ লেভেলের ফরম্যাটের ত্রুটি সংশোধন করা হয়েছে
* Clash API-এ প্রক্সির ধরন অজানা দেখানোর সমস্যা সমাধান করা হয়েছে

#### 1.0

* WireGuard-এ পুনঃসংযোগের সমস্যা সমাধান করা হয়েছে
* Naive ইনবাউন্ডের সমস্যা সমাধান করা হয়েছে
* JSON ফরম্যাটের ত্রুটির বার্তা ঠিক করা হয়েছে
* VMess সমাপ্তির সিগন্যাল প্রক্রিয়াকরণের সমস্যা সমাধান করা হয়েছে
* Hysteria স্ট্রিমের ত্রুটি সংশোধন করা হয়েছে
* proxyproto ব্যর্থ হলে লিসেনার বন্ধ হওয়ার সমস্যা সমাধান করা হয়েছে

#### 1.0-rc1

* লগে টাইমস্ট্যাম্প লেখার সমস্যা সমাধান করা হয়েছে
* শূন্য লেখার সমস্যা সমাধান করা হয়েছে
* ডাইরেক্ট আউটবাউন্ডে সমান্তরালে ডায়াল করার সমস্যা সমাধান করা হয়েছে
* Trojan UDP-তে ডেটা লেখার সমস্যা সমাধান করা হয়েছে
* DNS রাউটিংয়ের সমস্যা সমাধান করা হয়েছে
* Geosite-এর জন্য অ্যাট্রিবিউটের সমর্থন যুক্ত করা হয়েছে
* [ডায়াল ফিল্ডের](/configuration/shared/dial/) ডকুমেন্টেশন আপডেট করা হয়েছে

#### 1.0-beta3

* [চেইন করা ইনবাউন্ডের](/configuration/shared/listen#detour) সমর্থন যুক্ত করা হয়েছে
* process_path রুল আইটেম যুক্ত করা হয়েছে
* macOS-এ রিডাইরেক্টের সমর্থন যুক্ত করা হয়েছে
* ShadowTLS [ইনবাউন্ড](/configuration/inbound/shadowtls/), [আউটবাউন্ড](/configuration/outbound/shadowtls/) ও [উদাহরণ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) যুক্ত করা হয়েছে
* Android-এ ডিভাইসের মালিক ছাড়া অন্য ব্যবহারকারীদের প্যাকেজ খোঁজার সমস্যা সমাধান করা হয়েছে
* socksaddr-এর ধরন যাচাইয়ের শর্ত ঠিক করা হয়েছে
* smux সেশনের অবস্থা ঠিক করা হয়েছে
* ইনবাউন্ড ও আউটবাউন্ডের ডকুমেন্টেশন পুনর্গঠন করা হয়েছে
* ছোটখাটো ত্রুটি সংশোধন

#### 1.0-beta2

* [TUN ইনবাউন্ডে](/configuration/inbound/tun#strict_route) strict_route অপশন যুক্ত করা হয়েছে
* [VMess আউটবাউন্ডে](/configuration/outbound/vmess/#packet_encoding) packetaddr সমর্থন যুক্ত করা হয়েছে
* আরও ভাল পারফরম্যান্সের বিকল্প gRPC ইমপ্লিমেন্টেশন যুক্ত করা হয়েছে
* [Docker ইমেজ](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) যুক্ত করা হয়েছে
* স্নিফিংয়ের মাধ্যমে গন্তব্য ওভাররাইড করার সমস্যা সমাধান করা হয়েছে

#### 1.0-beta1

* প্রথম রিলিজ

##### 2022/08/26

* Linux-এ IPv6 রাউটের সমস্যা সমাধান করা হয়েছে
* DNS মেসেজ পড়ার সমস্যা সমাধান করা হয়েছে

##### 2022/08/25

* TLS সক্রিয় থাকলে VMess-এ auto-এর বদলে zero ব্যবহার করা হয়
* ALPN-এর জন্য Trojan ফলব্যাক যুক্ত করা হয়েছে
* ip_cidr রুল উন্নত করা হয়েছে
* bind_address ফরম্যাট করার সমস্যা সমাধান করা হয়েছে
* কম্প্রেস করা রেসপন্সের ক্ষেত্রে HTTP প্রক্সির সমস্যা সমাধান করা হয়েছে
* সংযোগ রাউট করার সমস্যা সমাধান করা হয়েছে

##### 2022/08/24

* Naive প্যাডিংয়ের সমস্যা সমাধান করা হয়েছে
* Unix সার্চ পাথের সমস্যা সমাধান করা হয়েছে
* নন-ডুপ্লেক্স সংযোগ বন্ধ করার সমস্যা সমাধান করা হয়েছে
* ACME EAB সমর্থন যুক্ত করা হয়েছে
* Windows-এ ও catch any ব্যবহারের সময় আগাম বন্ধ হয়ে যাওয়ার সমস্যা সমাধান করা হয়েছে
* সরলীকৃত চীনা ভাষায় (zh-CN) ডকুমেন্টেশনের প্রাথমিক অনুবাদ

##### 2022/08/23

* VMess ও Trojan-এর জন্য [V2Ray ট্রান্সপোর্ট](/configuration/shared/v2ray-transport/) সমর্থন যুক্ত করা হয়েছে
* Naive ইনবাউন্ডে সাধারণ HTTP অনুরোধের অনুমতি দেওয়া হয়েছে (এখন nginx-এর সাথে ব্যবহার করা যায়)
* প্রক্সি প্রোটোকলের সমর্থন যুক্ত করা হয়েছে
* চালু হওয়ার পর মেমরি খালি করা হয়
* HTTP অনুরোধে X-Forward-For পার্স করা হয়
* SIGHUP সিগন্যাল পরিচালনার ব্যবস্থা করা হয়েছে

##### 2022/08/22

* প্রতিটি [DNS সার্ভারের](/configuration/dns/server/) জন্য কৌশল নির্ধারণের সেটিং যুক্ত করা হয়েছে
* আউটবাউন্ড অপশনে বাইন্ড অ্যাড্রেস যুক্ত করা হয়েছে

##### 2022/08/21

* [Tor আউটবাউন্ড](/configuration/outbound/tor/) যুক্ত করা হয়েছে
* [SSH আউটবাউন্ড](/configuration/outbound/ssh/) যুক্ত করা হয়েছে

##### 2022/08/20

* socksaddr-এর FQDN-এ থাকা IP অ্যাড্রেস বের করার চেষ্টা করা হয়
* Android 12-এ প্যাকেজ পড়ার সমস্যা সমাধান করা হয়েছে
* কিছু Android ডিভাইসে রাউটিংয়ের সমস্যা সমাধান করা হয়েছে
* Linux-এ প্রসেস খোঁজার পদ্ধতি উন্নত করা হয়েছে
* SOCKS5 ব্যবহারকারীর নাম ও পাসওয়ার্ড দিয়ে প্রমাণীকরণের অনুরোধ লেখার সমস্যা সমাধান করা হয়েছে
* প্রাইভেট গন্তব্যের সংযোগ ইন্টারফেসে বাইন্ড করা হয় না
* [Trojan সংযোগের ফলব্যাক](/configuration/inbound/trojan#fallback) যুক্ত করা হয়েছে

##### 2022/08/19

* Hysteria [ইনবাউন্ড](/configuration/inbound/hysteria/) ও [আউটবাউন্ড](/configuration/outbound/hysteria/) যুক্ত করা হয়েছে
* [ACME TLS সার্টিফিকেট ইস্যুকারী](/configuration/shared/tls/) যুক্ত করা হয়েছে
* stdin থেকে কনফিগারেশন পড়ার সুবিধা যোগ করা হয়েছে (-c stdin)
* gVisor 20220815.0-এ আপডেট করা হয়েছে

##### 2022/08/18

* lwIP স্ট্যাক দিয়ে প্রসেস খোঁজার সমস্যা সমাধান করা হয়েছে
* Shadowsocks সার্ভার ক্র্যাশের সমস্যা সমাধান করা হয়েছে
* Darwin-এ TUN ক্র্যাশের সমস্যা সমাধান করা হয়েছে
* ফাইলে লগ লেখার সমস্যা সমাধান করা হয়েছে

##### 2022/08/17

* অ্যাসিঙ্ক্রোনাস DNS ট্রান্সপোর্টগুলি উন্নত করা হয়েছে

##### 2022/08/16

* ip_version (রাউট/DNS) রুল আইটেম যুক্ত করা হয়েছে
* [WireGuard](/configuration/outbound/wireguard/) আউটবাউন্ড যুক্ত করা হয়েছে

##### 2022/08/15

* [TUN](/configuration/inbound/tun/) রাউটিংয়ে uid, Android ব্যবহারকারী ও প্যাকেজ রুলের সমর্থন যোগ করা হয়েছে।

##### 2022/08/13

* DNS-এ একই সময়ে একাধিকবার লেখার সমস্যা সমাধান করা হয়েছে

##### 2022/08/12

* পারফরম্যান্সের উন্নতি
* [SOCKS](/configuration/outbound/socks/) আউটবাউন্ডে UoT অপশন যুক্ত করা হয়েছে

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) আউটবাউন্ডে UoT অপশন এবং সব ইনবাউন্ডে UoT সমর্থন যুক্ত করা হয়েছে

##### 2022/08/10

* সব ফিচারসহ [Naive](/configuration/inbound/naive/) ইনবাউন্ড যুক্ত করা হয়েছে
* ডিফল্ট DNS সার্ভার অপশনের সমস্যা [#9] সমাধান করেছেন iKirby

##### 2022/08/09

এর আগের কোনও পরিবর্তনের তালিকা নেই।

[#9]: https://github.com/SagerNet/sing-box/pull/9
