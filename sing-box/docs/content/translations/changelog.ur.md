---
title: تبدیلیوں کی فہرست
---

#### 1.15.0-beta.1

* IKEv2 کلائنٹ اور سرور سپورٹ شامل کی گئی **1**
* MASQUE کلائنٹ کی باہمی مطابقت کو بہتر بنایا گیا **2**
* اصلاحات اور بہتری

**1**:

نئے [IKEv2 کلائنٹ](/configuration/endpoint/ikev2-client/) اور [IKEv2 سرور](/configuration/endpoint/ikev2-server/) اینڈ پوائنٹس IKEv2/IPsec VPN سپورٹ فراہم کرتے ہیں۔ نیا [IKEv2 DNS سرور](/configuration/dns/server/ikev2/) VPN سرور کی طرف سے فراہم کردہ DNS ترتیبات استعمال کرتا ہے۔

**2**:

[MASQUE کلائنٹ](/configuration/endpoint/masque-client/) اب زیادہ سرورز کے ساتھ مطابقت کے لیے اسٹیٹک ٹنل ایڈریسز اور نئے پروٹوکول آپشنز کو سپورٹ کرتا ہے۔

#### 1.15.0-alpha.18

* Tailscale اینڈ پوائنٹ کے لیے دوبارہ توثیق کی سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

اب آپ گرافیکل کلائنٹس، ڈیش بورڈ، یا `sing-box api tailscale reauthenticate` کے ذریعے لاگ آؤٹ کیے بغیر [Tailscale](/configuration/endpoint/tailscale/) اینڈ پوائنٹ کی دوبارہ توثیق کر سکتے ہیں۔

#### 1.14.9

* iOS/tvOS: App Store بلڈز میں `tun.loopback_address` کو مسترد کیا گیا
* اصلاحات اور بہتری

#### 1.15.0-alpha.17

* tailscale کو v1.106.3 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.14.8

* اصلاحات اور بہتری

#### 1.15.0-alpha.16

* اصلاحات اور بہتری

#### 1.14.7

* اصلاحات اور بہتری

#### 1.15.0-alpha.15

* اصلاحات اور بہتری

#### 1.14.6

* اصلاحات اور بہتری

#### 1.15.0-alpha.14

* go1.25 کے لیے سپورٹ ختم کر دی گئی **1**
* Linux ڈیسک ٹاپ کلائنٹ پیکیج کا CLI پیکیج کے ساتھ تصادم حل کیا گیا **2**
* quic-go کو v0.66.0 پر اپ ڈیٹ کیا گیا
* tailscale کو v1.106.1 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.15.0 کو کمپائل کرنے کے لیے کم از کم Go 1.26.11 درکار ہے۔

**2**:

Linux [ڈیسک ٹاپ کلائنٹ](/clients/desktop/) (`SFL`) پیکیج کا نام `sing-box` سے تبدیل کر کے `sfl` کر دیا گیا ہے اور یہ اب `/usr/bin/sing-box` انسٹال نہیں کرتا۔ موجودہ SFL صارفین کو نیا پیکیج انسٹال کرنے سے پہلے پرانا `sing-box` پیکیج ایک بار ہٹانا ہوگا (`/var/lib/sing-box-daemon` میں موجود ڈیمن ڈیٹا محفوظ رہتا ہے)۔

#### 1.14.5

* NaiveProxy کو 154.0.8037.49-2 پر اپ ڈیٹ کیا گیا
* Linux ڈیسک ٹاپ کلائنٹ پیکیج کا CLI پیکیج کے ساتھ تصادم حل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

Linux [ڈیسک ٹاپ کلائنٹ](/clients/desktop/) (`SFL`) پیکیج کا نام `sing-box` سے تبدیل کر کے `sfl` کر دیا گیا ہے اور یہ اب `/usr/bin/sing-box` انسٹال نہیں کرتا۔ موجودہ SFL صارفین کو نیا پیکیج انسٹال کرنے سے پہلے پرانا `sing-box` پیکیج ایک بار ہٹانا ہوگا (`/var/lib/sing-box-daemon` میں موجود ڈیمن ڈیٹا محفوظ رہتا ہے)۔

#### 1.15.0-alpha.13

* اصلاحات اور بہتری

#### 1.14.4

* اصلاحات اور بہتری

#### 1.15.0-alpha.12

* اصلاحات اور بہتری

#### 1.15.0-alpha.11

* اصلاحات اور بہتری

#### 1.14.3

* اصلاحات اور بہتری

#### 1.15.0-alpha.10

* اصلاحات اور بہتری

#### 1.15.0-alpha.9

* NaiveProxy کو 154.0.8037.49-2 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.15.0-alpha.8

* `dns_server_address` اور `dns_search_domain` اصول آئٹمز شامل کیے گئے **1**
* اصلاحات اور بہتری

**1**:

ان سرور ایڈریسز اور سرچ ڈومینز سے مطابقت رکھتا ہے جو DNS سرورز سسٹم، DHCP یا VPN سے حاصل کرتے ہیں۔

مزید تفصیل کے لیے [روٹ اصول](/configuration/route/rule/#dns_server_address) اور [DNS اصول](/configuration/dns/rule/#dns_server_address) دیکھیں۔

#### 1.14.2

* اصلاحات اور بہتری

#### 1.15.0-alpha.7

* MASQUE کلائنٹ اور سرور سپورٹ شامل کی گئی **1**
* HTTP پراکسی کے لیے HTTP/2، HTTP/3 اور UDP سپورٹ شامل کی گئی **2**
* TLS کے لیے مکمل سرٹیفکیٹ پننگ شامل کی گئی **3**
* اصلاحات اور بہتری

**1**:

نئے [MASQUE کلائنٹ](/configuration/endpoint/masque-client/) اور [MASQUE سرور](/configuration/endpoint/masque-server/) اینڈ پوائنٹس HTTP کے ذریعے IP پراکسینگ (CONNECT-IP) فراہم کرتے ہیں، جو HTTP/1.1، HTTP/2 اور HTTP/3، ایڈریس تفویض اور روٹ ایڈورٹائزمنٹ کو سپورٹ کرتے ہیں۔ یہ اندرونی نیٹ ورک اسٹیک یا سسٹم TUN انٹرفیس استعمال کر سکتے ہیں۔

**2**:

HTTP پراکسی کے نفاذ کو از سر نو لکھا گیا ہے، جس میں HTTP ان باؤنڈز اور آؤٹ باؤنڈز میں CONNECT-UDP کے ذریعے HTTP/2، HTTP/3 اور UDP پراکسینگ شامل کی گئی ہے۔

HTTP آؤٹ باؤنڈز اب ڈیفالٹ طور پر HTTP/2 استعمال کرتے ہیں اور خودکار طور پر HTTP/1.1 پر واپس آ جاتے ہیں۔ `path` یا `Host` ہیڈر استعمال کرنے والی کنفیگریشنز بدستور HTTP/1.1 استعمال کرتی رہتی ہیں۔ HTTP/3 کو `version` آپشن کے ذریعے فعال کیا جا سکتا ہے۔

اصطلاح "MASQUE VPN" عام طور پر CONNECT-IP کی طرف اشارہ کرتی ہے، نہ کہ CONNECT اور CONNECT-UDP کے مجموعے کی طرف، جو HTTP پراکسینگ میں ایک بہتری ہے۔ IETF میں CONNECT-UDP اور CONNECT-IP کو مجموعی طور پر [MASQUE](https://datatracker.ietf.org/wg/masque/about/) کہا جاتا ہے؛ TCP پراکسینگ کے لیے روایتی CONNECT طریقہ بذات خود MASQUE پروٹوکول نہیں ہے۔

مزید تفصیل کے لیے [HTTP ان باؤنڈ](/configuration/inbound/http/) اور [HTTP آؤٹ باؤنڈ](/configuration/outbound/http/) دیکھیں۔

**3**:

نئے `certificate_sha256` اور `client_certificate_sha256` TLS آپشنز پورے سرٹیفکیٹ کے SHA-256 ہیش کو پن کرتے ہیں، جو موجودہ پبلک کی پننگ آپشنز کی تکمیل کرتے ہیں۔

مزید تفصیل کے لیے [TLS](/configuration/shared/tls/) دیکھیں۔

#### 1.15.0-alpha.6

* اصلاحات اور بہتری

#### 1.15.0-alpha.5

* Tailcat سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[Tailcat](https://github.com/tailscale/tailcat) بغیر کنٹرول پلین کے Tailscale کا ڈیٹا پلین ہے: DERP کے ذریعے بوٹ اسٹریپ کیے گئے پوائنٹ ٹو پوائنٹ WireGuard ٹنلز، NAT ٹراورسل کے ساتھ۔

مزید تفصیل کے لیے [Tailcat ان باؤنڈ](/configuration/inbound/tailcat/) اور [Tailcat آؤٹ باؤنڈ](/configuration/outbound/tailcat/) دیکھیں۔

DERP سروس نئے `verify_client_inbound` اور `verify_client_key` آپشنز کے ساتھ Tailcat کلائنٹس کی تصدیق کر سکتی ہے، [DERP سروس](/configuration/service/derp/#verify_client_inbound) دیکھیں۔

#### 1.15.0-alpha.4

* اصلاحات اور بہتری

#### 1.14.1

* اصلاحات اور بہتری

#### 1.15.0-alpha.3

* نئے TCP/IP اسٹیک کے ساتھ TUN کی کارکردگی میں نمایاں بہتری لائی گئی **1**
* اصلاحات اور بہتری

**1**:

1.15.0 سے، sing-tun اپنا TCP/IP اسٹیک استعمال کرتا ہے، جس میں پچھلے تمام نفاذ کے مقابلے میں زیادہ سے زیادہ کارکردگی، توانائی کی بچت اور میموری کے استعمال میں خاطر خواہ بہتری ہے۔ اسے استعمال کرنے کے لیے `stack` آپشن کو ہٹا دیں۔

`stack` آپشن فرسودہ ہے اور sing-box 1.17.0 میں ہٹا دیا جائے گا۔ [منتقلی](/migration/#tun-اسٹیک-منتقل-کریں-migrate-tun-stack) دیکھیں۔

#### 1.15.0-alpha.1

* Android کے لیے مکمل طور پر فعال `auto_redirect` نافذ کیا گیا **1**
* `on_demand` اینڈ پوائنٹ آپشن شامل کیا گیا **2**
* کیش فائل رائٹ بفرنگ شامل کی گئی **3**
* اصلاحات اور بہتری

**1**:

`auto_redirect` اب گرافیکل کلائنٹ کی روٹ سروس یا روٹ شیل کے ذریعے Android پر مکمل طور پر سپورٹ کیا جاتا ہے۔

مزید تفصیل کے لیے [TUN](/configuration/inbound/tun/#auto_redirect) دیکھیں۔

**2**:

ضرورت پڑنے پر اینڈ پوائنٹ کو منقطع کرنے کی اجازت دیتا ہے۔

مزید تفصیل کے لیے [WireGuard](/configuration/endpoint/wireguard/#on_demand)، [Tailscale](/configuration/endpoint/tailscale/#on_demand)، [OpenVPN کلائنٹ](/configuration/endpoint/openvpn-client/#on_demand) اور [OpenConnect](/configuration/endpoint/openconnect/#on_demand) دیکھیں۔

**3**:

مزید تفصیل کے لیے [کیش فائل](/configuration/experimental/cache-file/#buffer_size) دیکھیں۔

#### 1.14.0

1.13 کے بعد سے اہم تبدیلیاں:

* iOS اور tvOS کلائنٹس [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) پر واپس آ گئے ہیں **1**
* OpenVPN کلائنٹ اور سرور سپورٹ شامل کی گئی **2**
* OpenConnect کلائنٹ سپورٹ شامل کی گئی **3**
* Snell پروٹوکول سپورٹ شامل کی گئی **4**
* L3 فارورڈنگ سپورٹ اور bridge آؤٹ باؤنڈ شامل کیا گیا **5**
* نیٹ ورک نیم اسپیس سپورٹ شامل کی گئی **6**
* sing-box API سروس، Dashboard اور ریموٹ کنٹرول متعارف کرایا گیا **7**
* `api` کمانڈ شامل کی گئی **8**
* USB/IP سروسز شامل کی گئیں **9**
* Hysteria Realm سروس اور Hysteria2 NAT ٹریورسل سپورٹ شامل کی گئی **10**
* Hysteria2 کے لیے Chrome کے QUIC فنگر پرنٹ کی نقل، BBR پروفائل، ہاپ کا وقفہ بے ترتیب طور پر منتخب کرنے اور gecko کے ذریعے ٹریفک چھپانے کی سہولت شامل کی گئی **11**
* `evaluate` DNS اصول ایکشن، رسپانس میچ فیلڈز اور متوازی DNS رسپانس ایویلیوایشن شامل کیا گیا **12**
* `ip_version` اور `query_type` اب اندرونی DNS لک اپس پر بھی لاگو ہوتے ہیں **13**
* رول سیٹ میں مماثلت جانچنے کے غیر واضح اصول درست کیے گئے **14**
* آپٹیمسٹک DNS کیش شامل کیا گیا **15**
* DNS کوئری ٹائم آؤٹ آپشنز شامل کیے گئے **16**
* mDNS DNS سرور اور `preferred_by` DNS اصول آئٹم شامل کیے گئے **17**
* `source_mac_address` اور `source_hostname` اصول آئٹمز شامل کیے گئے **18**
* TUN DNS موڈ کو کسٹمائز کرنے کی اجازت دی گئی اور بطور ڈیفالٹ انٹرفیس DNS کو ہائی جیک کیا گیا **19**
* نئے UDP NAT آپشنز شامل کیے گئے **20**
* پری میچ کے لیے `sniff` سپورٹ شامل کی گئی **21**
* HTTP کلائنٹ کو یکجا کیا گیا **22**
* HTTP/2 اور QUIC پیرامیٹرز کو یکجا کیا گیا **23**
* ACME سپورٹ کو سرٹیفکیٹ فراہم کنندہ سسٹم میں ری فیکٹر کیا گیا **24**
* Cloudflare Origin CA اور Tailscale سرٹیفکیٹ فراہم کنندگان شامل کیے گئے **25**
* TLS اسپوفنگ شامل کی گئی **26**
* Windows اور Apple TLS انجنز اور Apple HTTP انجن شامل کیا گیا **27**
* Tailscale SSH سرور اور Taildrop سپورٹ شامل کی گئی **28**
* JSON Schema سپورٹ شامل کی گئی **29**
* رول سیٹس میں متعدد ٹیگز اور `initial_path` سپورٹ شامل کی گئی **30**
* `package_name_regex` روٹ، DNS اور ہیڈلیس اصول آئٹم شامل کیا گیا
* `query_client_subnet` اور `query_dnssec` DNS اصول آئٹمز اور `remove_client_subnet` DNS اصول ایکشن آپشن شامل کیا گیا
* SSH آؤٹ باؤنڈ کے لیے سائفر، MAC، اور کی ایکسچینج الگورتھم آپشنز شامل کیے گئے
* cloudflared ان باؤنڈ شامل کیا گیا
* `include_mac_address` اور `exclude_mac_address` TUN آپشنز شامل کیے گئے
* `handshake_timeout` TLS آپشن شامل کیا گیا
* Tailscale کے لیے `listen_port`، `accept_search_domain` آپشنز شامل کیے گئے
* فارمیٹنگ کے دوران کمنٹس کو محفوظ رکھا گیا
* اتفاق رائے کے مطابق [فرسودہ خصوصیات](/deprecated/) کو ہٹا دیا گیا
* Windows اور Linux کے لیے [sing-box for Desktop](/clients/desktop/) متعارف کرایا گیا **31**
* iOS جیل بریک ریلیز شامل کی گئی **32**
* Apple/Android/Desktop: JSON ایڈیٹر کمپلیشن، پاور رپورٹ، رپورٹ ایکسپورٹ انکرپشن اور اپڈیٹر میں بہتری شامل کی گئی
* Linux پیکیجز اور Docker کے لیے beta، testing اور oldstable ریلیز ٹریکس شامل کیے گئے **33**
* go1.24 کے لیے سپورٹ ختم کر دی گئی **34**
* quic-go کو v0.61.0 پر اپ ڈیٹ کیا گیا
* gVisor کو 20260727.0 پر اپ ڈیٹ کیا گیا
* Tailscale کو v1.102.1 پر اپ ڈیٹ کیا گیا
* uTLS کو v1.8.7 پر اپ ڈیٹ کیا گیا
* NaiveProxy کو v150.0.7871.63-2 پر اپ ڈیٹ کیا گیا

**1**:

Apple پلیٹ فارم کے کلائنٹس ایک نئے Apple ڈویلپر اکاؤنٹ پر منتقل ہو گئے ہیں، اور iOS اور tvOS کلائنٹس App Store پر دوبارہ sing-box MT کے نام سے دستیاب ہیں۔ پچھلے App Store ورژن (sing-box VT) کے صارفین کو نئی ایپلیکیشن انسٹال کرنے کی ضرورت ہے۔

اینٹائٹلمنٹ کی پابندیوں کی وجہ سے، SFM اب macOS App Store پر پیش نہیں کیا جاتا؛ اس کے بجائے [اسٹینڈ الون ورژن](/clients/apple/#ڈاؤن-لوڈ-macos-اسٹینڈ-الون-ورژن-download-macos-standalone-version) استعمال کریں۔ اس کے پروفائلز اور سیٹنگز پچھلی ایپلیکیشن سے وراثت میں نہیں ملتے، [منتقلی](/migration/#macos-اسٹینڈ-الون-کلائنٹ-ڈیٹا-منتقل-کریں-migrate-the-macos-standalone-client-data) دیکھیں۔

**2**:

نئے [OpenVPN کلائنٹ](/configuration/endpoint/openvpn-client/) اور [OpenVPN سرور](/configuration/endpoint/openvpn-server/) اینڈ پوائنٹس معیاری OpenVPN کلائنٹس اور سرورز کے ساتھ مطابقت رکھتے ہیں، بشمول static-key موڈ، لیگیسی سائفرز اور ڈائجسٹس، OpenVPN کے مطابق سرٹیفکیٹ چیکس، اور ٹنل ایڈریسنگ، MSS کیلکولیشن، ری پلے ونڈوز، ٹائمرز، اور TLS ری نیگوسی ایشن کے آپشنز۔ نیا [OpenVPN DNS سرور](/configuration/dns/server/openvpn/) OpenVPN سرورز کے ذریعے پُش کیے گئے DNS آپشنز استعمال کرتا ہے۔ انٹرایکٹو کلائنٹ توثیق sing-box گرافیکل کلائنٹس اور [Dashboard](https://github.com/SagerNet/sing-box-dashboard) کے ذریعے دستیاب ہے۔

**3**:

نیا [OpenConnect کلائنٹ](/configuration/endpoint/openconnect/) اینڈ پوائنٹ Cisco AnyConnect، GlobalProtect، Fortinet، F5، Pulse Connect Secure، اور Juniper Network Connect VPN سرورز کو سپورٹ کرتا ہے، جس میں AnyConnect کے لیے SSO (سنگل سائن آن)، موجودہ توثیقی سیشنز، OIDC Bearer توثیق، AnyConnect کمپریشن، اور [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) کے ذریعے Fortinet ہوسٹ چیک شامل ہیں۔ نیا [OpenConnect DNS سرور](/configuration/dns/server/openconnect/) پُش کیے گئے split-DNS ریزولورز استعمال کرتا ہے۔ انٹرایکٹو توثیق sing-box گرافیکل کلائنٹس اور [Dashboard](https://github.com/SagerNet/sing-box-dashboard) کے ذریعے دستیاب ہے۔

**4**:

Surge کا خیال ہے کہ کلوزڈ سورس رہنا اور عام نہ ہونا [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) کو خفیہ رکھ سکتا ہے، لیکن 2026 میں یہ پہلے ہی ناممکن ہو چکا ہے؛ یہ دیکھتے ہوئے کہ Snell میں اب بھی ایسے فوائد موجود ہیں جو دیگر رینڈم ٹریفک پروٹوکولز میں نہیں ہیں، جیسے مکمل TCP سیمینٹکس کے ساتھ ملٹی پلیکسنگ سپورٹ اور ٹریفک کی خصوصیات میں تنوع، ہم نے پہیہ دوبارہ ایجاد کرنے کے بجائے [اسے Go میں نافذ کیا](https://github.com/SagerNet/sing-snell)، جس میں v5 QUIC پراکسی کے سوا تمام خصوصیات شامل ہیں، رویہ جہاں تک ممکن ہو آفیشل امپلیمینٹیشن کے عین مطابق ہے، اور کارکردگی کم از کم اس کے برابر ہے۔

[Snell ان باؤنڈ](/configuration/inbound/snell/) اور [Snell آؤٹ باؤنڈ](/configuration/outbound/snell/) دیکھیں۔

**5**:

sing-box 1.13.0 میں متعارف کرائی گئی ICMP پراکسی سپورٹ کو آگے بڑھاتے ہوئے، L3 ان باؤنڈز (TUN، WireGuard، اور Tailscale) سے آنے والی TCP اور UDP ٹریفک اب L3 سے L4 ترجمے سے گزرے بغیر براہِ راست L3 پر WireGuard اور Tailscale اینڈ پوائنٹس کو فارورڈ کی جا سکتی ہے۔

نیا [`bridge`](/configuration/outbound/bridge/) آؤٹ باؤنڈ `direct` کا L3 ہم منصب ہے: یہ TUN یا دیگر L3 اینڈ پوائنٹس سے L3 ٹریفک (TCP، UDP اور ICMP) کو براہِ راست نیٹ ورک انٹرفیس سے باہر فارورڈ کرتا ہے۔ اس کے لیے خصوصی اختیارات درکار ہوتے ہیں اور یہ Linux، macOS، Windows (WinDivert کے ذریعے)، روٹ شدہ Android، اور جیل بروکن iOS پر سپورٹڈ ہے۔ یہ [`preferred_by`](/configuration/route/rule/#preferred_by) روٹ اصول آئٹم کے ساتھ بھی کام کرتا ہے۔

[پری میچ](/configuration/shared/pre-match/) دیکھیں۔

**6**:

نیا [`network_namespaces`](/configuration/network-namespace/) آپشن ان باؤنڈز اور آؤٹ باؤنڈز کے لیے Linux نیٹ ورک نیم اسپیسز کی تعریف کرتا ہے، جن کا حوالہ نئے tun [`netns`](/configuration/inbound/tun/#netns) فیلڈ اور موجودہ [لسن](/configuration/shared/listen/#netns) اور [ڈائل](/configuration/shared/dial/#netns) `netns` فیلڈز سے ٹیگ کے ذریعے دیا جاتا ہے۔

[`unshare`](/configuration/network-namespace/unshare/) قسم روٹ اختیارات کی ضرورت کے بغیر اسٹارٹ اپ پر نیم اسپیس بناتی ہے: ایک روٹ لیس sing-box کسی نیم اسپیس کے اندر tun (بشمول `auto_route` اور `auto_redirect`) فراہم کر سکتا ہے، جس میں `nsenter` کے ذریعے داخل ہوا جا سکتا ہے۔

**7**:

نئی [sing-box API سروس](/configuration/service/api/) چل رہے sing-box انسٹنس کا مشاہدہ اور کنٹرول کرنے کے لیے ایک gRPC سرور ہے، جو وہی انٹرفیس فراہم کرتی ہے جسے گرافیکل کلائنٹس مقامی طور پر استعمال کرتے ہیں: سروس اسٹیٹس، لاگز، آؤٹ باؤنڈ گروپس (انتخاب اور URL ٹیسٹ)، Clash موڈ، کنکشن ٹریکنگ، اور نیٹ ورک کوالٹی ٹیسٹ، STUN ٹیسٹ، اور Tailscale آپریشنز جیسے ٹولز۔ یہ [`dashboard`](/configuration/service/api/#dashboard) آپشن کے ذریعے براہِ راست اپنے لسنر پر [sing-box-dashboard](/configuration/service/api/#dashboard) کو ڈاؤن لوڈ، اپڈیٹ اور سرو بھی کر سکتی ہے۔

گرافیکل کلائنٹس API سروس چلانے والے ریموٹ sing-box انسٹنسز کو کنٹرول کر سکتے ہیں۔ [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API سروس کے لیے ایک نیا ویب کلائنٹ ہے، جو تقریباً گرافیکل کلائنٹس جیسا ہی تجربہ فراہم کرتا ہے۔ ایک پبلک انسٹنس <http://sing-box-dashboard.sagernet.org> پر دستیاب ہے (شارٹ کٹ: dash.sing-box.app)۔

**8**:

نئی `sing-box api` کمانڈ [API سروس](/configuration/service/api/) کے لیے ایک CLI کلائنٹ ہے، جو گرافیکل کلائنٹس اور Dashboard میں دستیاب وہی آپریشنز فراہم کرتی ہے۔

**9**:

نئی [USB/IP سرور](/configuration/service/usbip-server/) اور [USB/IP کلائنٹ](/configuration/service/usbip-client/) سروسز [USB/IP](https://usbip.sourceforge.net/) پروٹوکول پر USB ڈیوائسز ایکسپورٹ اور امپورٹ کرتی ہیں، جو [sing-usbip](https://github.com/SagerNet/sing-usbip) پر مبنی ہیں اور معیاری USB/IP کے ساتھ انٹرآپریبل رہتے ہوئے ہاٹ پلگ شامل کرتی ہیں۔ کنفیگ سے منتخب مقامی ڈیوائسز (`provider: default`) کو ایکسپورٹ کرنا Linux، Windows، اور macOS پر CLI کے ذریعے چلتا ہے اور اس کے لیے اعلیٰ اختیارات درکار ہوتے ہیں (macOS کو اضافی طور پر CGO بلڈ اور System Integrity Protection کا غیر فعال ہونا درکار ہے)۔ `provider: dynamic` کے ساتھ، ڈیوائسز اس کے بجائے رن ٹائم پر API سروس کے ذریعے گرافیکل کلائنٹس یا [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) کی طرف سے فراہم کی جاتی ہیں۔

**10**:

نئی [Hysteria Realm سروس](/configuration/service/hysteria-realm/) Hysteria2 NAT ٹریورسل کے لیے ایک رینڈے وو سروس ہے۔ NAT کے پیچھے موجود Hysteria2 سرورز نئے [`realm`](/configuration/inbound/hysteria2/#realm) ان باؤنڈ فیلڈ کے ذریعے realm پر رجسٹر ہوتے ہیں، اور کلائنٹس نئے [`realm`](/configuration/outbound/hysteria2/#realm) آؤٹ باؤنڈ فیلڈ کے ذریعے realm کے توسط سے ان سے جڑتے ہیں۔ [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) realm کنکشنز کو ایک ہی IP ورژن تک محدود کرتا ہے، اور [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) UPnP یا NAT-PMP کے ذریعے مقامی گیٹ وے پر UDP پورٹ میپنگ برقرار رکھتا ہے۔

**11**:

Hysteria2 کلائنٹ کنکشنز اب بطور ڈیفالٹ Chrome کے QUIC ہینڈ شیک کی نقل کرتے ہیں، جس سے ہینڈ شیک فنگر پرنٹنگ کے ذریعے ٹریفک کی شناخت مشکل ہو جاتی ہے۔ چونکہ Chrome کی جانب سے Ed25519 کی سپورٹ کا اعلان نہیں کیا جاتا، اس لیے Ed25519 سرٹیفکیٹس استعمال کرنے والے سرورز پر ہینڈ شیک ناکام ہو جائے گا؛ [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) دیکھیں۔

اس کے علاوہ [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) اور [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) شامل کیے گئے ہیں۔ QUIC ٹریفک چھپانے کے لیے `salamander` کے ساتھ ایک نئی قسم `gecko` بھی شامل کی گئی ہے، جس کے لیے آپ [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) اور [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) سیٹ کر سکتے ہیں۔

**12**:

رسپانس میچ فیلڈز ([`response_rcode`](/configuration/dns/rule/#response_rcode)، [`response_answer`](/configuration/dns/rule/#response_answer)، [`response_ns`](/configuration/dns/rule/#response_ns)، اور [`response_extra`](/configuration/dns/rule/#response_extra)) ایویلیوایٹ کیے گئے DNS رسپانس سے میچ کرتی ہیں۔ یہ نئے [`match_response`](/configuration/dns/rule/#match_response) فیلڈ کے تحت فعال ہوتی ہیں اور پچھلے [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS اصول ایکشن کے ذریعے پُر کی جاتی ہیں؛ ایویلیوایٹ کیے گئے رسپانس کو [`respond`](/configuration/dns/rule_action/#respond) ایکشن کے ذریعے براہِ راست بھی واپس کیا جا سکتا ہے۔

`evaluate` ہر جواب کو ایک `tag` دے سکتا ہے۔ اس طرح جانچے گئے کئی جوابات بیک وقت موجود رہ سکتے ہیں اور ٹیگ والے `match_response` اصولوں سے ان میں سے کسی کو منتخب کیا جا سکتا ہے۔ نئی [`race`](/configuration/dns/rule_action/#race) فیلڈ کی مدد سے جواب پر منحصر اصول متوازی طور پر جانچے جاتے ہیں۔ پہلے مماثل اصول پر عمل ہوتا ہے اور باقی کوئریز منسوخ ہو جاتی ہیں۔ `speculative` آپشن مقابلے میں شامل اصولوں کا فیصلہ ہونے سے پہلے ہی `evaluate` اور `route` کوئریز شروع کر سکتا ہے۔

اس سے DNS اصولوں میں لیگیسی ایڈریس فلٹر فیلڈز (`match_response` کے بغیر `ip_cidr`، `ip_is_private`)، لیگیسی `strategy` DNS اصول ایکشن آپشن، اور لیگیسی `rule_set_ip_cidr_accept_empty` DNS اصول آئٹم فرسودہ قرار دیے جاتے ہیں؛ یہ تینوں sing-box 1.16.0 میں ہٹا دیے جائیں گے۔ [منتقلی](/migration/#ایڈریس-فلٹر-فیلڈز-کو-جواب-میچنگ-میں-منتقل-کریں-migrate-address-filter-fields-to-response-matching) دیکھیں۔

**13**:

اب جب بھی DNS اصول جانچا جاتا ہے، اس کی `ip_version` اور `query_type` فیلڈز کے ساتھ ساتھ متعلقہ رول سیٹس کی `query_type` فیلڈ بھی لاگو ہوتی ہے۔ اس میں ڈومین ریزولو کرنے کی وہ اندرونی درخواستیں بھی شامل ہیں جن میں کوئی خاص DNS سرور متعین نہیں ہوتا (مثلاً `resolve` روٹ ایکشن جس میں `server` سیٹ نہ ہو)۔ اب ایک ہی DNS کنفیگریشن میں ان فیلڈز کے ساتھ **12** میں فرسودہ قرار دی گئی کوئی بھی پرانی DNS فیلڈ استعمال کرنے پر کنفیگریشن شروع ہی میں مسترد کر دی جاتی ہے۔ [منتقلی](/migration/#dns-اصولوں-میں-ip_version-اور-query_type-رویے-کی-تبدیلیاں-ip_version-and-query_type-behavior-changes-in-dns-rules) دیکھیں۔

**14**:

رول سیٹ میں مماثلت کی جانچ کو ہمیشہ یوں بیان کیا گیا کہ رول سیٹ کے اصولوں کی فیلڈز اس اصول میں ضم سمجھی جاتی ہیں جو رول سیٹ کا حوالہ دیتا ہے۔ تاہم یہ وضاحت صرف اس صورت میں سمجھ آتی ہے جب رول سیٹ میں صرف ایک `default` اصول ہو اور اس میں `invert` نہ ہو۔ اب فیلڈز صرف اسی صورت میں ضم سمجھی جاتی ہیں۔ باقی تمام صورتوں میں رول سیٹ کو `other field` کے طور پر جانچا جاتا ہے، یعنی اس کا کوئی بھی اصول اپنے طور پر پورا ہو جائے تو پورا رول سیٹ مماثل سمجھا جاتا ہے۔ جن صورتوں کو اب درست کیا گیا ہے ان میں پچھلے طرزِ عمل کی عملاً کوئی واضح تعریف نہیں تھی اور وہ توقع کے خلاف اور سمجھنے میں مشکل تھا۔ اس لیے ہم اسے سابقہ مطابقت توڑنے والی تبدیلی نہیں سمجھتے، سوائے ان کنفیگریشنز کے جن کے مصنف کو خود معلوم نہیں تھا کہ وہ کیوں کام کر رہی تھیں۔

**15**:

آپٹیمسٹک DNS کیش ایکسپائر شدہ کیش رسپانس کو فوری طور پر واپس کرتا ہے جبکہ پسِ منظر میں اسے ریفریش کرتا ہے، جس سے بار بار کی جانے والی کوئریز کے لیے ٹیل لیٹنسی کم ہو جاتی ہے۔ اسے DNS آپشنز میں [`optimistic`](/configuration/dns/#optimistic) کے ذریعے فعال کیا جاتا ہے، اور نئے [`store_dns`](/configuration/experimental/cache-file/#store_dns) کیش فائل آپشن کے ساتھ ری اسٹارٹس کے درمیان محفوظ رکھا جا سکتا ہے۔ DNS اصول ایکشنز اور `resolve` روٹ اصول ایکشن پر فی کوئری [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) فیلڈ بھی دستیاب ہے۔

اس سے `independent_cache` DNS آپشن اور `store_rdrc` کیش فائل آپشن (جس کی جگہ `store_dns` نے لے لی ہے) فرسودہ قرار دیے جاتے ہیں؛ یہ دونوں sing-box 1.16.0 میں ہٹا دیے جائیں گے۔ [منتقلی](/migration/#آزاد-dns-کیش-منتقل-کریں-migrate-independent-dns-cache) دیکھیں۔

**16**:

[`dns.timeout`](/configuration/dns/#timeout) شامل کیا گیا، جس میں [DNS اصول ایکشن](/configuration/dns/rule_action/#timeout) اور [`resolve` روٹ اصول ایکشن](/configuration/route/rule_action/#timeout) کے ذریعے فی کوئری اوور رائیڈز، اور [`domain_resolver`](/configuration/shared/dial/#domain_resolver) پر ایک `timeout` فیلڈ شامل ہے۔

**17**:

نیا [mDNS DNS سرور](/configuration/dns/server/mdns/) مقامی نیٹ ورک پر ملٹی کاسٹ کے ذریعے کوئریز بھیجتا ہے۔ ڈیفالٹ [مقامی DNS سرور](/configuration/dns/server/local/) `*.local.` اور IPv4/IPv6 لنک-لوکل ریورس زونز کو بھی حل کرتا ہے، اور نیا [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) آپشن [نیبر ریزولور](/configuration/shared/neighbor/) سے سنگل لیبل ہوسٹس کا جواب دیتا ہے۔

نیا [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS اصول آئٹم ان ڈومینز سے میچ کرتا ہے جنہیں درج کردہ DNS سرورز اپنے ترجیحی نام تصور کرتے ہیں۔ سپورٹڈ سرور اقسام `hosts`، `local`، `mdns`، `tailscale`، `openvpn`، `openconnect`، اور `resolved` ہیں۔

**18**:

[نیبر ریزولوشن](/configuration/shared/neighbor/) کے ذریعے LAN ڈیوائسز کو MAC ایڈریس اور ہوسٹ نیم سے میچ کرنے کے لیے نئے اصول آئٹمز۔ Linux، macOS، یا Android اور macOS پر گرافیکل کلائنٹس میں سپورٹڈ ہے۔

مزید تفصیل کے لیے [روٹ اصول](/configuration/route/rule/#source_mac_address) اور [DNS اصول](/configuration/dns/rule/#source_mac_address) دیکھیں۔

**19**:

TUN ان باؤنڈ پر [`dns_mode`](/configuration/inbound/tun/#dns_mode) اور [`dns_address`](/configuration/inbound/tun/#dns_address) شامل کیے گئے۔ ڈیفالٹ `hijack` موڈ اب پلیٹ فارم کا مقامی انٹرفیس DNS سیٹ کرتا ہے (Linux پر `systemd-resolved`، Windows اور Apple پر فی انٹرفیس DNS) اور پلیٹ فارم کی سطح پر DNS ہائی جیکنگ انسٹال کرتا ہے (Linux پر ایک `iproute2` اصول، جب `auto_redirect` فعال ہو تو nftables DNAT، جب Windows پر `strict_route` فعال ہو تو WFP فلٹرز)۔

**20**:

نئی [UDP NAT](/configuration/shared/udp-nat/) فیلڈز [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)، [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) اور [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN اور TProxy ان باؤنڈز اور WireGuard اینڈ پوائنٹ کے لیے NAT میپنگ اور فلٹرنگ رویے اور UDP NAT سیشنز کی زیادہ سے زیادہ تعداد کنفیگر کرتی ہیں۔

**21**:

`sniff` ایکشن اب UDP کنکشنز کے لیے پری میچ میں کام کرتا ہے۔

[پری میچ](/configuration/shared/pre-match/#sniff) دیکھیں۔

**22**:

نیا ٹاپ لیول [`http_clients`](/configuration/shared/http-client/) آپشن دوبارہ قابلِ استعمال HTTP کلائنٹس (انجن، ورژن، ڈائلر، TLS، HTTP/2 اور QUIC پیرامیٹرز) کی تعریف کرتا ہے۔ وہ اجزاء جو آؤٹ باؤنڈ HTTP درخواستیں بھیجتے ہیں — ریموٹ رول سیٹس، ACME اور Cloudflare Origin CA سرٹیفکیٹ فراہم کنندگان، اور DERP `verify_client_url` — اب ان لائن HTTP کلائنٹ آبجیکٹ یا `http_clients` اندراج کا ٹیگ قبول کرتے ہیں، جو پہلے ہر جزو میں ان لائن شامل ڈائل اور TLS فیلڈز کی جگہ لیتا ہے۔

[`route.default_http_client`](/configuration/route/#default_http_client) ریموٹ رول سیٹس کے لیے ڈیفالٹ کلائنٹ منتخب کرتا ہے۔ لیگیسی فال بیک (جب `http_clients` مکمل طور پر خالی ہو تو ڈیفالٹ آؤٹ باؤنڈ استعمال کرنا) فرسودہ قرار دیا گیا ہے اور لیگیسی `download_detour` ریموٹ رول سیٹ آپشن کے ساتھ sing-box 1.16.0 میں ہٹا دیا جائے گا۔

**23**:

[HTTP/2](/configuration/shared/http2/) اور [QUIC](/configuration/shared/quic/) پیرامیٹرز اب QUIC پر مبنی آؤٹ باؤنڈز ([Hysteria](/configuration/outbound/hysteria/)، [Hysteria2](/configuration/outbound/hysteria2/)، [TUIC](/configuration/outbound/tuic/)) اور HTTP/2 یا HTTP/3 چلانے والے HTTP کلائنٹس کے درمیان مشترکہ ہیں۔

اس سے Hysteria v1 ٹیوننگ فیلڈز `recv_window_conn`، `recv_window`، `recv_window_client`، `max_conn_client` اور `disable_mtu_discovery` فرسودہ قرار دی جاتی ہیں؛ یہ sing-box 1.16.0 میں ہٹا دی جائیں گی۔

**24**:

TLS میں ان لائن ACME آپشنز کو فرسودہ قرار دیا گیا ہے اور ان کی جگہ [سرٹیفکیٹ فراہم کنندہ](/configuration/shared/certificate-provider/) سسٹم نے لے لی ہے، جس کا حوالہ نئے [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS فیلڈ کے ذریعے دیا جاتا ہے۔ [ACME](/configuration/shared/certificate-provider/acme/) فراہم کنندہ میں `account_key`، `key_type`، `profile` (بشمول IP ایڈریس سرٹیفکیٹس) اور `http_client` آپشنز شامل کیے گئے ہیں، اور [DNS-01 چیلنج](/configuration/shared/dns01_challenge/) فراہم کنندگان کو `ttl`، `propagation_delay`، `propagation_timeout`، `resolvers` اور `override_domain` آپشنز ملے ہیں۔ [منتقلی](/migration/#ان-لائن-acme-کو-سرٹیفکیٹ-فراہم-کنندہ-میں-منتقل-کریں-migrate-inline-acme-to-certificate-provider) دیکھیں۔

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) اور [Tailscale](/configuration/shared/certificate-provider/tailscale/) دیکھیں۔

**26**:

آؤٹ باؤنڈ TLS [`spoof`](/configuration/shared/tls/#spoof) اور [`spoof_method`](/configuration/shared/tls/#spoof_method) فیلڈز، اور [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) روٹ اصول ایکشن فیلڈز شامل کی گئیں۔ فعال ہونے پر، SNI فلٹرنگ کرنے والے مڈل باکسز کو دھوکہ دینے کے لیے اصل ہینڈ شیک سے پہلے وائٹ لسٹڈ SNI پر مشتمل ایک جعلی ClientHello بھیجا جاتا ہے۔ اس کے لیے Linux اور macOS پر `CAP_NET_RAW` + `CAP_NET_ADMIN` یا روٹ، اور Windows پر ایڈمنسٹریٹر اختیارات درکار ہوتے ہیں (ARM64 سپورٹڈ نہیں ہے)۔

**27**:

آؤٹ باؤنڈ TLS [`engine`](/configuration/shared/tls/#engine) کے لیے نئی `windows` ویلیو Windows بلڈ 17763 یا اس کے بعد کے ورژنز پر SSPI کے ذریعے TLS ہینڈ شیک کو Schannel سے روٹ کرتی ہے۔

آؤٹ باؤنڈ TLS `engine` کے لیے نئی `apple` ویلیو TLS ہینڈ شیک کو `Network.framework` کے ذریعے روٹ کرتی ہے، اور نئی `apple` [HTTP کلائنٹ `engine`](/configuration/shared/http-client/#engine) HTTP درخواستوں کو `NSURLSession` کے ذریعے روٹ کرتی ہے۔

**28**:

نئی [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) فیلڈ tailnet پورٹ 22 پر Tailscale SSH سرور چلاتی ہے، جس تک رسائی Tailscale ایڈمن کنسول میں SSH ACL کے ذریعے کنٹرول ہوتی ہے۔

[Tailscale](/configuration/endpoint/tailscale/) اینڈ پوائنٹس اب [Taildrop](https://tailscale.com/kb/1106/taildrop) کو بھی سپورٹ کرتے ہیں۔ موصول ہونے والی فائلیں [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) کے ذریعے کنفیگر کردہ ڈائریکٹری میں محفوظ ہوتی ہیں؛ فائلیں گرافیکل کلائنٹس، Dashboard، یا `sing-box api` کمانڈ کے ذریعے بھیجی اور منظم کی جا سکتی ہیں۔

**29**:

sing-box اب اپنی کنفیگریشن کے لیے [JSON Schema](/configuration/schema/) فراہم کرتا ہے، جس سے مطابقت رکھنے والے ایڈیٹرز میں آٹو کمپلیشن اور تصدیق ممکن ہوتی ہے۔ دستاویزات کے ساتھ شائع کردہ اسکیما کو نئے ٹاپ لیول `$schema` فیلڈ کے ساتھ منتخب کیا جا سکتا ہے، جبکہ نئی `sing-box schema` کمانڈ موجودہ بائنری اور اس کے بلڈ ٹیگز کے مطابق اسکیما تیار کرتی ہے۔

**30**:

رول سیٹ [`tag`](/configuration/rule-set/#tag) فیلڈ اب ایک ساتھ دیگر آپشنز مشترک رکھنے والے متعدد رول سیٹس کی تعریف کرنے کے لیے ٹیگز کی فہرست قبول کرتی ہے، جس میں `path` یا `url` میں موجود `{tag}` پلیس ہولڈر ہر ٹیگ سے تبدیل ہو جاتا ہے۔ نیا [`initial_path`](/configuration/rule-set/#initial_path) آپشن ریموٹ رول سیٹس کے لیے ابتدائی مواد فراہم کرتا ہے۔

**31**:

نیا [sing-box for Desktop](/clients/desktop/) کلائنٹ دیگر معیاری sing-box گرافیکل کلائنٹس کے برابر تجربہ فراہم کرتا ہے، Windows 10+ (x64 / x86 / arm64) اور Linux (x64 / arm64 / armv7l) کے لیے دستیاب ہے، اور [GitHub Releases](https://github.com/SagerNet/sing-box/releases) سے تقسیم کیا جاتا ہے۔

**32**:

iOS کے [sing-box for Apple](/clients/apple/) کلائنٹ کی ایک نئی جیل بریک بلڈ دستیاب ہے، جو روٹ لیس iOS 15.0+ کے لیے [GitHub Releases](https://github.com/SagerNet/sing-box/releases) سے `.deb` (`SFI-iphoneos-arm64.deb`) کے طور پر تقسیم کی جاتی ہے۔ App Store اور TestFlight بلڈز کے برعکس، یہ ڈیوائس پر [Tailscale SSH سرور](/configuration/endpoint/tailscale/#ssh_server) چلا سکتی ہے اور روٹ اور DNS اصولوں میں [پراسیس میچنگ](/configuration/route/rule/#process_name) کو سپورٹ کرتی ہے۔

**33**:

Linux پیکیجز اور Docker امیجز اب چار ٹریکس میں شائع کیے جاتے ہیں: `sing-box` / `latest` (مستحکم ریلیز)، `sing-box-beta` / `latest-beta` (مستحکم پری ریلیز)، `sing-box-testing` / `latest-testing` (ٹیسٹنگ برانچ)، اور `sing-box-oldstable` / `latest-oldstable` (پچھلی مستحکم برانچ)۔

**34**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.14.0 کو کمپائل کرنے کے لیے کم از کم Go 1.25 درکار ہے۔

#### 1.14.0-rc.5

* اصلاحات اور بہتری

#### 1.13.21

* اصلاحات اور بہتری

#### 1.14.0-rc.4

* اصلاحات اور بہتری

#### 1.13.20

* اصلاحات اور بہتری

#### 1.14.0-rc.2

* Apple پلیٹ فارم کلائنٹس کو ایک نئے Apple ڈویلپر اکاؤنٹ پر منتقل کریں **1**
* اصلاحات اور بہتری

**1**:

macOS کے اسٹینڈ الون کلائنٹ میں پچھلے پروفائل اور ترتیبات خود بخود منتقل نہیں ہوتے۔ [منتقلی](/migration/#macos-اسٹینڈ-الون-کلائنٹ-ڈیٹا-منتقل-کریں-migrate-the-macos-standalone-client-data) دیکھیں۔

#### 1.14.0-rc.1

* اصلاحات اور بہتری

#### 1.13.19

* اصلاحات اور بہتری

#### 1.14.0-beta.16

* اصلاحات اور بہتری

#### 1.14.0-beta.15

* `api` کمانڈ شامل کی گئی **1**
* Taildrop سپورٹ کا اضافہ **2**
* Tailscale اینڈ پوائنٹ میں `listen_port` آپشن کا اضافہ
* اصلاحات اور بہتری

**1**:

نئی `sing-box api` کمانڈ [API سروس](/configuration/service/api/) کے لیے ایک CLI کلائنٹ ہے، جو گرافیکل کلائنٹس اور Dashboard میں دستیاب وہی آپریشنز فراہم کرتی ہے۔

**2**:

[Tailscale](/configuration/endpoint/tailscale/) اینڈ پوائنٹس اب [Taildrop](https://tailscale.com/kb/1106/taildrop) کو سپورٹ کرتے ہیں، جو Tailscale کی فائل شیئرنگ خصوصیت ہے۔ موصول ہونے والی فائلیں نئے [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) آپشن کے ذریعے کنفیگر کردہ ڈائریکٹری میں محفوظ کی جاتی ہیں (بطور ڈیفالٹ `Taildrop`)۔ فائلیں گرافیکل کلائنٹس، Dashboard، یا نئی `sing-box api` کمانڈ کے ذریعے بھیجی اور منظم کی جا سکتی ہیں۔

#### 1.14.0-beta.14

* اصلاحات اور بہتری

#### 1.13.18

* naiveproxy کو v150.0.7871.63-1 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.14.0-beta.10

* اصلاحات اور بہتری

#### 1.14.0-beta.7

* Hysteria2 Chrome QUIC فنگرپرنٹ پیروٹنگ کا اضافہ **1**
* quic-go کو v0.61.0 پر اپ ڈیٹ کیا گیا
* tailscale کو v1.102.1 پر اپ ڈیٹ کیا گیا
* gvisor کو 20260727.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

Hysteria2 کلائنٹ کنکشنز اب بطور ڈیفالٹ Chrome کے QUIC ہینڈ شیک کی نقل کرتے ہیں، جس سے ہینڈ شیک فنگر پرنٹنگ کے ذریعے ٹریفک کی شناخت مشکل ہو جاتی ہے۔ چونکہ Chrome کی جانب سے Ed25519 کی سپورٹ کا اعلان نہیں کیا جاتا، اس لیے Ed25519 سرٹیفکیٹس استعمال کرنے والے سرورز پر ہینڈ شیک ناکام ہو جائے گا؛ [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) دیکھیں۔

#### 1.14.0-beta.5

* بطور ڈیفالٹ AnyTLS درخواستوں سے کلائنٹ میٹا ڈیٹا ہٹائیں **1**
* naiveproxy کو v150.0.7871.63-1 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

ہمیں معلوم ہوا کہ AnyTLS کلائنٹ کا نفاذ ایسا میٹا ڈیٹا اپ لوڈ کرتا ہے جو **اوپن سورس سرور کے ذریعے استعمال نہیں ہوتا**، اور ایسی رپورٹس ہیں کہ وینڈرز اسے صارفین کی پروفائلنگ اور ان کے ساتھ امتیازی سلوک کرنے کے لیے استعمال کر رہے ہیں۔ اب ہم اسے بطور ڈیفالٹ خالی چھوڑتے ہیں اور آپ کو اسے حسب ضرورت بنانے کی اجازت دیتے ہیں، دیکھیں [AnyTLS کلائنٹ میٹا ڈیٹا](/manual/misc/anytls-client-metadata/)۔

#### 1.13.16

* بطور ڈیفالٹ AnyTLS درخواستوں سے کلائنٹ میٹا ڈیٹا ہٹائیں **1**
* اصلاحات اور بہتری

**1**:

ہمیں معلوم ہوا کہ AnyTLS کلائنٹ کا نفاذ ایسا میٹا ڈیٹا اپ لوڈ کرتا ہے جو **اوپن سورس سرور کے ذریعے استعمال نہیں ہوتا**، اور ایسی رپورٹس ہیں کہ وینڈرز اسے صارفین کی پروفائلنگ اور ان کے ساتھ امتیازی سلوک کرنے کے لیے استعمال کر رہے ہیں۔ اب ہم اسے بطور ڈیفالٹ خالی چھوڑتے ہیں اور آپ کو اسے حسب ضرورت بنانے کی اجازت دیتے ہیں، دیکھیں [AnyTLS کلائنٹ میٹا ڈیٹا](/manual/misc/anytls-client-metadata/)۔

#### 1.14.0-beta.4

* اصلاحات اور بہتری

#### 1.13.15

* اصلاحات اور بہتری

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) سپورٹ کا اضافہ **1**
* اصلاحات اور بہتری

**1**:

sing-box اب اپنی کنفیگریشن کے لیے JSON Schema فراہم کرتا ہے، جو مطابقت رکھنے والے ایڈیٹرز میں آٹو کمپلیشن اور توثیق کو فعال کرتا ہے۔ دستاویزات کے ساتھ شائع کردہ اسکیما کو نئے ٹاپ لیول `$schema` فیلڈ کے ساتھ منتخب کیا جا سکتا ہے، جبکہ نئی `sing-box schema` کمانڈ موجودہ بائنری اور اس کے بلڈ ٹیگز سے مطابقت رکھنے والا اسکیما تیار کرتی ہے۔

ہم نے macOS، Android، Windows، اور Linux پر گرافیکل کلائنٹس میں JSON ایڈیٹر کے تجربے کو بھی بہتر بنایا ہے، اور اسکیما پر مبنی آٹو کمپلیشن سپورٹ شامل کی ہے۔

#### 1.14.0-beta.1

* رول سیٹ میں مماثلت جانچنے کے غیر واضح اصول درست کیے گئے **1**
* متوازی DNS رسپانس ایویلیوایشن سپورٹ کا اضافہ **2**
* اصلاحات اور بہتری

**1**:

رول سیٹ میں مماثلت کی جانچ کو ہمیشہ یوں بیان کیا گیا کہ رول سیٹ کے اصولوں کی فیلڈز اس اصول میں ضم سمجھی جاتی ہیں جو رول سیٹ کا حوالہ دیتا ہے۔ تاہم یہ وضاحت صرف اس صورت میں سمجھ آتی ہے جب رول سیٹ میں صرف ایک `default` اصول ہو اور اس میں `invert` نہ ہو۔ اب فیلڈز صرف اسی صورت میں ضم سمجھی جاتی ہیں۔ باقی تمام صورتوں میں رول سیٹ کو `other field` کے طور پر جانچا جاتا ہے، یعنی اس کا کوئی بھی اصول اپنے طور پر پورا ہو جائے تو پورا رول سیٹ مماثل سمجھا جاتا ہے۔ جن صورتوں کو اب درست کیا گیا ہے ان میں پچھلے طرزِ عمل کی عملاً کوئی واضح تعریف نہیں تھی اور وہ توقع کے خلاف اور سمجھنے میں مشکل تھا۔ اس لیے ہم اسے سابقہ مطابقت توڑنے والی تبدیلی نہیں سمجھتے، سوائے ان کنفیگریشنز کے جن کے مصنف کو خود معلوم نہیں تھا کہ وہ کیوں کام کر رہی تھیں۔

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) ایکشن اب ہر جواب کو ایک `tag` تفویض کر سکتا ہے، جس سے متعدد جانچے گئے جوابات بیک وقت موجود رہ سکتے ہیں اور ٹیگ شدہ [`match_response`](/configuration/dns/rule/#match_response) اصولوں کے ذریعے منتخب کیے جا سکتے ہیں۔ نیا [`race`](/configuration/dns/rule_action/#race) فیلڈ جواب پر منحصر اصولوں کو متوازی طور پر مقابلہ کرنے کی اجازت دیتا ہے، جس میں پہلا میچ ہونے والا اصول نافذ ہو جاتا ہے اور باقی کوئریاں منسوخ کر دی جاتی ہیں۔ نیا `speculative` آپشن ریس اصولوں کے زیر التواء رہتے ہوئے `evaluate` اور `route` کوئریاں شروع کر سکتا ہے، جس سے ممکنہ طور پر غیر استعمال شدہ کوئریوں کی قیمت پر تاخیر کم ہو جاتی ہے۔

#### 1.14.0-alpha.50

* OpenVPN باہمی مطابقت میں بہتری **1**
* OpenConnect باہمی مطابقت میں بہتری **2**
* Fortinet ہوسٹ چیک سپورٹ کا اضافہ **3**
* اصلاحات اور بہتری

**1**:

OpenVPN کلائنٹ اور سرور اب اسٹیٹک کی (static-key) موڈ، اضافی لیگیسی سائفرز اور ڈائجسٹس، اور OpenVPN سے مطابقت رکھنے والے سرٹیفکیٹ مقصد، کی یوزیج، ایکسٹینڈڈ کی یوزیج، اور سرٹیفکیٹ پروفائل چیکس کے ذریعے مزید موجودہ تعیناتیوں کے ساتھ باہمی طور پر کام کرتے ہیں۔ یہ ٹنل ایڈریسنگ، MSS حساب کتاب، ری پلے ونڈوز، ٹائمرز، اور TLS ری نیگوشیشن کے لیے مزید OpenVPN آپشنز کو بھی سپورٹ کرتے ہیں۔ نیا [OpenVPN DNS سرور](/configuration/dns/server/openvpn/) OpenVPN سرورز کے ذریعے پش کیے گئے جدید اور لیگیسی دونوں DNS آپشنز استعمال کر سکتا ہے، جبکہ sing-box سرور دونوں شکلیں پش کر سکتا ہے۔

**2**:

OpenConnect کلائنٹ اب موجودہ تصدیقی سیشنز، OIDC Bearer تصدیق، اضافی پلیٹ فارم اور AnyConnect موبائل شناختی فیلڈز، AnyConnect کمپریشن، اور MTU، DPD اور ری کنیکٹ ٹائمنگ، TCP کیپ الائیو، اور TLS ٹرسٹ اور سرٹیفکیٹ پننگ کے کنٹرولز کو سپورٹ کرتا ہے۔ نیا [OpenConnect DNS سرور](/configuration/dns/server/openconnect/) پش کیے گئے اسپلٹ-DNS ریزولورز اور، فعال ہونے پر، عمومی پش کیے گئے ریزولورز کو استعمال کر سکتا ہے۔

**3**:

[OpenConnect کلائنٹ](/configuration/endpoint/openconnect/) اینڈ پوائنٹ اب نئے [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) آپشن کا استعمال کرتے ہوئے Fortinet ہوسٹ چیک کے نتائج جمع کرا سکتا ہے۔

#### 1.14.0-alpha.48

* AnyConnect کے لیے SSO سپورٹ کا اضافہ **1**
* [ڈیسک ٹاپ کلائنٹ ایپلیکیشن](/clients/desktop/) کے لیے Linux سپورٹ کا اضافہ **2**
* اصلاحات اور بہتری

**1**:

[OpenConnect کلائنٹ](/configuration/endpoint/openconnect/) اینڈ پوائنٹ اب Cisco AnyConnect سرورز کے لیے SSO (سنگل سائن آن) تصدیق کو سپورٹ کرتا ہے، جو sing-box گرافیکل کلائنٹس کے ذریعے دستیاب ہے۔

**2**:

[sing-box for Desktop](/clients/desktop/) کلائنٹ اب [GitHub Releases](https://github.com/SagerNet/sing-box/releases) سے Linux (x64 / arm64 / armv7l) کے لیے دستیاب ہے۔

#### 1.14.0-alpha.47

* OpenVPN کلائنٹ اور سرور سپورٹ شامل کی گئی **1**
* OpenConnect کلائنٹ سپورٹ شامل کی گئی **2**
* اصلاحات اور بہتری

**1**:

نئے [OpenVPN کلائنٹ](/configuration/endpoint/openvpn-client/) اور [OpenVPN سرور](/configuration/endpoint/openvpn-server/) اینڈ پوائنٹس معیاری OpenVPN کلائنٹس اور سرورز کے ساتھ مطابقت رکھتے ہیں۔ انٹرایکٹو کلائنٹ تصدیق sing-box گرافیکل کلائنٹس اور [Dashboard](https://github.com/SagerNet/sing-box-dashboard) کے ذریعے دستیاب ہے۔

**2**:

نیا [OpenConnect کلائنٹ](/configuration/endpoint/openconnect/) اینڈ پوائنٹ Cisco AnyConnect، GlobalProtect، Fortinet، F5، Pulse Connect Secure، اور Juniper Network Connect VPN سرورز کو سپورٹ کرتا ہے۔ انٹرایکٹو تصدیق sing-box گرافیکل کلائنٹس اور [Dashboard](https://github.com/SagerNet/sing-box-dashboard) کے ذریعے دستیاب ہے۔

#### 1.14.0-alpha.46

* رول سیٹس میں متعدد ٹیگز کی سپورٹ شامل کی گئی **1**
* نئے UDP NAT آپشنز شامل کیے گئے **2**
* اصلاحات اور بہتری

**1**:

رول سیٹ کی [`tag`](/configuration/rule-set/#tag) فیلڈ اب ٹیگز کی فہرست قبول کرتی ہے، جس سے باقی آپشنز مشترک رکھنے والے کئی رول سیٹس ایک ساتھ بنائے جا سکتے ہیں۔ ہر رول سیٹ کے لیے `path` یا `url` میں `{tag}` کی جگہ متعلقہ ٹیگ آتا ہے۔

**2**:

نئی [UDP NAT](/configuration/shared/udp-nat/) فیلڈز [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)، [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) اور [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN اور TProxy ان باؤنڈز اور WireGuard اینڈ پوائنٹ کے لیے NAT میپنگ اور فلٹرنگ رویے اور UDP NAT سیشنز کی زیادہ سے زیادہ تعداد کنفیگر کرتی ہیں۔

#### 1.14.0-alpha.45

* Windows کلائنٹ ایپلیکیشن میں بہتری **1**
* اصلاحات اور بہتری

**1**:

[Windows کلائنٹ](/clients/desktop/) میں اب ایک اپڈیٹر شامل ہے، sing-box پروفائل اور JSON فائلوں کے لیے Windows نیٹو شیئرنگ کی سپورٹ شامل کی گئی ہے، اور Tailscale SSH ٹرمینل کو ٹھیک کر دیا گیا ہے۔ [Tailscale SSH سرور](/configuration/endpoint/tailscale/#ssh_server) اب گرافیکل کلائنٹ میں کسی بھی مقامی صارف کے لیے سیشن کھول سکتا ہے، جبکہ کمانڈ لائن کلائنٹ اب بھی اسی صارف تک محدود ہے جس کے طور پر sing-box چل رہا ہے۔ مزید برآں، نیٹ ورکنگ سے غیر متعلق مراعات (privileges) استعمال کرنے والی کنفیگریشنز کو اب بطور ڈیفالٹ مسترد کر دیا جاتا ہے؛ ان کی اجازت دینے کے لیے ایک غیر محفوظ (insecure) موڈ دستیاب ہے۔

#### 1.14.0-alpha.44

* ہماری [نئی Windows کلائنٹ ایپلیکیشن](/clients/desktop/) کا تعارف **1**
* اصلاحات اور بہتری

**1**:

نیا [Windows کلائنٹ](/clients/desktop/) دیگر معیاری sing-box گرافیکل کلائنٹس کے برابر تجربہ فراہم کرتا ہے، Windows 10+ (x64 / x86 / arm64) کے لیے دستیاب ہے، اور [GitHub Releases](https://github.com/SagerNet/sing-box/releases) سے بطور انسٹالر تقسیم کیا جاتا ہے (`SFW-<version>-<architecture>.exe`)۔

#### 1.14.0-alpha.43

* نیٹ ورک نیم اسپیس سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

نیا [`network_namespaces`](/configuration/network-namespace/) آپشن ان باؤنڈز اور آؤٹ باؤنڈز کے لیے Linux نیٹ ورک نیم اسپیسز کی تعریف کرتا ہے، جن کا حوالہ نئے tun [`netns`](/configuration/inbound/tun/#netns) فیلڈ اور موجودہ [لسن](/configuration/shared/listen/#netns) اور [ڈائل](/configuration/shared/dial/#netns) `netns` فیلڈز سے ٹیگ کے ذریعے دیا جاتا ہے۔

[`unshare`](/configuration/network-namespace/unshare/) قسم روٹ اختیارات کی ضرورت کے بغیر اسٹارٹ اپ پر نیم اسپیس بناتی ہے: ایک روٹ لیس sing-box کسی نیم اسپیس کے اندر tun (بشمول `auto_route` اور `auto_redirect`) فراہم کر سکتا ہے، جس میں `nsenter` کے ذریعے داخل ہوا جا سکتا ہے۔

#### 1.14.0-alpha.42

* اصلاحات اور بہتری

#### 1.14.0-alpha.41

* Windows پر bridge کی سپورٹ شامل کی گئی **1**
* bridge کے لیے `preferred_by` کی سپورٹ شامل کی گئی **2**
* Hysteria2 میں realm کنکشنز کو مخصوص IP ورژن تک محدود کرنے کی سہولت شامل کی گئی **3**
* Hysteria2 میں realm پورٹ میپنگ شامل کی گئی **4**
* اصلاحات اور بہتری

**1**:

[`bridge`](/configuration/outbound/bridge/) آؤٹ باؤنڈ اب Windows پر سپورٹ کیا جاتا ہے، جسے WinDivert کے ذریعے نافذ کیا گیا ہے اور اس کے لیے Administrator مراعات درکار ہیں۔

**2**:

[`bridge`](/configuration/outbound/bridge/) آؤٹ باؤنڈ اب [`preferred_by`](/configuration/route/rule/#preferred_by) روٹ اصول آئٹم کے ساتھ کام کرتا ہے۔ تجویز کی جاتی ہے کہ `route` اصول میں `preferred_by` کو بطور گیٹ استعمال کیا جائے: یہ صرف [پری میچ](/configuration/shared/pre-match/) میں میچ ہوتا ہے اور ان مقامی ایڈریسز کو خارج کرتا ہے جنہیں روٹ نہیں کیا جا سکتا۔

**3**:

نیا [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ان باؤنڈ اور آؤٹ باؤنڈ فیلڈ realm کنکشنز (STUN، ہول پنچنگ، اور نتیجے میں بننے والے QUIC پاتھ) کو ایک ہی IP ورژن تک محدود کرتا ہے۔

**4**:

نیا [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ان باؤنڈ اور آؤٹ باؤنڈ فیلڈ UPnP یا NAT-PMP کے ذریعے مقامی گیٹ وے پر UDP پورٹ میپنگ برقرار رکھتا ہے، جس سے اسے سپورٹ کرنے والے گیٹ ویز کے پیچھے ہول پنچنگ کی قابل اعتمادیت بہتر ہوتی ہے۔

#### 1.14.0-alpha.40

* bridge آؤٹ باؤنڈ کا اضافہ **1**
* اصلاحات اور بہتری

**1**:

نیا `bridge` آؤٹ باؤنڈ `direct` کا L3 ہم منصب ہے: یہ L3 سے L4 ترجمے سے گزرے بغیر TUN یا دیگر L3 اینڈ پوائنٹس سے L3 ٹریفک (TCP، UDP اور ICMP) کو براہ راست نیٹ ورک انٹرفیس سے باہر فارورڈ کرتا ہے۔ اس کے لیے مراعات درکار ہیں اور یہ Linux، macOS، روٹ شدہ Android، اور جیل بریک شدہ iOS پر سپورٹ کیا جاتا ہے۔

[Bridge](/configuration/outbound/bridge/) دیکھیں۔

#### 1.14.0-alpha.39

* L3 فارورڈنگ سپورٹ کا اضافہ **1**
* اصلاحات اور بہتری

**1**:

sing-box 1.13.0 میں متعارف کرائی گئی ICMP پراکسی سپورٹ کو آگے بڑھاتے ہوئے، L3 ان باؤنڈز (TUN، WireGuard، اور Tailscale) سے آنے والی TCP اور UDP ٹریفک اب L3 سے L4 ترجمے سے گزرے بغیر براہِ راست L3 پر WireGuard اور Tailscale اینڈ پوائنٹس کو فارورڈ کی جا سکتی ہے۔

[پری میچ](/configuration/shared/pre-match/) دیکھیں۔

#### 1.14.0-alpha.38

* Snell پروٹوکول سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

Surge کا خیال ہے کہ کلوزڈ سورس رہنا اور عام نہ ہونا [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) کو خفیہ رکھ سکتا ہے، لیکن 2026 میں یہ پہلے ہی ناممکن ہو چکا ہے؛ یہ دیکھتے ہوئے کہ Snell میں اب بھی ایسے فوائد موجود ہیں جو دیگر رینڈم ٹریفک پروٹوکولز میں نہیں ہیں، جیسے مکمل TCP سیمینٹکس کے ساتھ ملٹی پلیکسنگ سپورٹ اور ٹریفک کی خصوصیات میں تنوع، ہم نے پہیہ دوبارہ ایجاد کرنے کے بجائے [اسے Go میں نافذ کیا](https://github.com/SagerNet/sing-snell)، جس میں v5 QUIC پراکسی کے سوا تمام خصوصیات شامل ہیں، رویہ جہاں تک ممکن ہو آفیشل امپلیمینٹیشن کے عین مطابق ہے، اور کارکردگی کم از کم اس کے برابر ہے۔

[Snell ان باؤنڈ](/configuration/inbound/snell/) اور [Snell آؤٹ باؤنڈ](/configuration/outbound/snell/) دیکھیں۔

#### 1.13.14

* اصلاحات اور بہتری

#### 1.14.0-alpha.33

* iOS جیل بریک ریلیز شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

iOS [sing-box for Apple](/clients/apple/) کلائنٹ کا ایک نیا جیل بریک بلڈ دستیاب ہے، جو روٹ لیس iOS 15.0+ کے لیے [GitHub Releases](https://github.com/SagerNet/sing-box/releases) سے بطور `.deb` تقسیم کیا جاتا ہے (`SFI-iphoneos-arm64.deb`)۔ App Store اور TestFlight بلڈز کے برعکس، یہ ڈیوائس پر [Tailscale SSH سرور](/configuration/endpoint/tailscale/#ssh_server) چلا سکتا ہے اور روٹ اور DNS اصولوں میں [پروسیس میچنگ](/configuration/route/rule/#process_name) (`process_name`، `process_path`، `user`، وغیرہ) کو سپورٹ کرتا ہے۔

#### 1.14.0-alpha.32

* API سروس کے لیے ڈیش بورڈ سپورٹ کا اضافہ **1**
* USB/IP سروس کا اضافہ **2**
* اصلاحات اور بہتری

**1**:

[sing-box API سروس](/configuration/service/api/) اب نئے [`dashboard`](/configuration/service/api/#dashboard) آپشن کے ذریعے کنفیگر کر کے اپنے لسنر پر براہ راست [sing-box-dashboard](/configuration/service/api/#dashboard) کو ڈاؤن لوڈ، اپ ڈیٹ اور پیش کر سکتی ہے۔

**2**:

نئی [USB/IP سرور](/configuration/service/usbip-server/) اور [USB/IP کلائنٹ](/configuration/service/usbip-client/) سروسز [sing-usbip](https://github.com/SagerNet/sing-usbip) پر مبنی [USB/IP](https://usbip.sourceforge.net/) پروٹوکول کے ذریعے USB ڈیوائسز کو ایکسپورٹ اور امپورٹ کرتی ہیں، جو معیاری USB/IP کے ساتھ باہمی مطابقت برقرار رکھتے ہوئے ہاٹ پلگ کا اضافہ کرتی ہے۔ کنفیگ کے ذریعے منتخب کردہ مقامی ڈیوائسز (`provider: default`) کو ایکسپورٹ کرنا Linux، Windows، اور macOS پر CLI کے ذریعے چلتا ہے اور اس کے لیے بلند مراعات درکار ہوتی ہیں (macOS کو اضافی طور پر CGO بلڈ اور غیر فعال System Integrity Protection کی ضرورت ہوتی ہے)۔ `provider: dynamic` کے ساتھ، ڈیوائسز اس کے بجائے رن ٹائم پر API سروس کے ذریعے macOS اور Android پر گرافیکل کلائنٹس، یا [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) کے ذریعے فراہم کی جاتی ہیں۔

#### 1.14.0-alpha.31

* اصلاحات اور بہتری

#### 1.14.0-alpha.30

* sing-box API سروس کا تعارف **1**
* Apple/Android: ریموٹ کنٹرول کا تعارف **2**
* sing-box Dashboard کا تعارف **3**
* اصلاحات اور بہتری

**1**:

نئی [sing-box API سروس](/configuration/service/api/) چلتے ہوئے sing-box انسٹنس کا مشاہدہ اور کنٹرول کرنے کے لیے ایک gRPC سرور ہے، جو وہی انٹرفیس فراہم کرتا ہے جو گرافیکل کلائنٹس مقامی طور پر استعمال کرتے ہیں: سروس کی صورتحال، لاگز، آؤٹ باؤنڈ گروپس (انتخاب اور URL ٹیسٹس)، Clash موڈ، کنکشن ٹریکنگ، اور نیٹ ورک کوالٹی ٹیسٹس، STUN ٹیسٹس، اور Tailscale عملیات جیسے ٹولز۔

**2**:

Apple پلیٹ فارمز اور Android کے لیے گرافیکل کلائنٹس اب API سروس چلانے والے ریموٹ sing-box انسٹنسز کو کنٹرول کر سکتے ہیں۔ ریموٹ سرورز (URL اور سیکرٹ) سیٹنگز میں منظم کیے جاتے ہیں؛ اس کے بعد ڈیش بورڈ، لاگز، کنکشنز، گروپس، اور ٹولز کے صفحات مقامی سروس اور ریموٹ انسٹنسز کے درمیان سوئچ کر سکتے ہیں۔

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API سروس کے لیے ایک نیا ویب کلائنٹ ہے، جو تقریباً گرافیکل کلائنٹس جیسا ہی تجربہ فراہم کرتا ہے۔ ایک پبلک انسٹنس <http://sing-box-dashboard.sagernet.org> پر دستیاب ہے (شارٹ کٹ: dash.sing-box.app)۔

#### 1.14.0-alpha.29

* اصلاحات اور بہتری

#### 1.13.13

* اصلاحات اور بہتری

#### 1.14.0-alpha.27

* Tailscale SSH سرور کا اضافہ **1**
* اصلاحات اور بہتری

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) اینڈ پوائنٹس میں ایک [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) فیلڈ کا اضافہ کرتا ہے، جو tailnet پورٹ 22 پر Tailscale SSH سرور چلاتا ہے۔ رسائی کو Tailscale ایڈمن کنسول میں موجود SSH ACL کے ذریعے کنٹرول کیا جاتا ہے، جو ہر کنکشن کو ایک مقامی صارف سے میپ کرتا ہے (رویہ پلیٹ فارم کے لحاظ سے مختلف ہوتا ہے؛ iOS اور tvOS ابھی سپورٹ نہیں کیے جاتے)۔ ویلیو `true` (جو `{ "enabled": true }` کے مساوی ہے) یا ایک آبجیکٹ ہو سکتی ہے جو اضافی طور پر [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty)، [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp)، اور [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) سیٹ کرتا ہے۔

#### 1.14.0-alpha.26

* Hysteria2 میں gecko کے ذریعے ٹریفک چھپانے کی سہولت شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

موجودہ `salamander` کے ساتھ ساتھ، [Hysteria2 ان باؤنڈ](/configuration/inbound/hysteria2/#obfstype) اور [آؤٹ باؤنڈ](/configuration/outbound/hysteria2/#obfstype) کے لیے ایک نئی QUIC ٹریفک اوبفسکیشن قسم کے طور پر `gecko` کا اضافہ کرتا ہے۔ Gecko قابل کنفیگر [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ڈیفالٹ 512) اور [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ڈیفالٹ 1200) فیلڈز کو سپورٹ کرتا ہے۔

#### 1.14.0-alpha.25

* Tailscale اینڈ پوائنٹ کی ڈائل فیلڈز کو فرسودہ قرار دینے کا فیصلہ واپس لے لیا گیا اور `control_http_client` ہٹا دیا گیا **1**
* اصلاحات اور بہتری

**1**:

`1.14.0-alpha.13` میں متعارف کرایا گیا [Tailscale](/configuration/endpoint/tailscale/) اینڈ پوائنٹس پر `control_http_client` فیلڈ ہٹا دیا گیا ہے، اور [ڈائل فیلڈز](/configuration/endpoint/tailscale/#ڈائل-فیلڈز-dial-fields) کو فرسودہ قرار دینے کا فیصلہ واپس لے لیا گیا ہے۔

#### 1.13.12

* naiveproxy کو v148.0.7778.96-1 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.14.0-alpha.22

* Hysteria Realm سروس اور Hysteria2 NAT ٹریورسل سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

نئی [Hysteria Realm سروس](/configuration/service/hysteria-realm/) Hysteria2 NAT ٹراورسل کے لیے ایک رینڈے وو سروس ہے۔ NAT کے پیچھے موجود Hysteria2 سرورز نئے [`realm`](/configuration/inbound/hysteria2/#realm) ان باؤنڈ فیلڈ کے ذریعے realm پر رجسٹر ہوتے ہیں، اور کلائنٹس نئے [`realm`](/configuration/outbound/hysteria2/#realm) آؤٹ باؤنڈ فیلڈ کے ذریعے realm کے راستے ان سے جڑتے ہیں۔

#### 1.14.0-alpha.21

* TUN DNS موڈ کو کسٹمائز کرنے کی اجازت دی گئی اور بطور ڈیفالٹ انٹرفیس DNS کو ہائی جیک کیا گیا **1**
* mDNS DNS سرور کا اضافہ **2**
* `preferred_by` DNS اصول آئٹم کا اضافہ **3**
* مقامی DNS سرور کے لیے نیبر پر مبنی ہوسٹ نیم ریزولوشن کا اضافہ **4**
* NaiveProxy کو 148.0.7778.96-1 پر اپ ڈیٹ کیا گیا
* مزید TLS سپوف طریقوں اور روٹ اصول ایکشن سپورٹ کا اضافہ **5**
* اصلاحات اور بہتری

**1**:

TUN ان باؤنڈ پر [`dns_mode`](/configuration/inbound/tun/#dns_mode) اور [`dns_address`](/configuration/inbound/tun/#dns_address) شامل کیے گئے۔ ڈیفالٹ `hijack` موڈ اب پلیٹ فارم کا مقامی انٹرفیس DNS سیٹ کرتا ہے (Linux پر `systemd-resolved`، Windows اور Apple پر فی انٹرفیس DNS) اور پلیٹ فارم کی سطح پر DNS ہائی جیکنگ انسٹال کرتا ہے (Linux پر ایک `iproute2` اصول، جب `auto_redirect` فعال ہو تو nftables DNAT، جب Windows پر `strict_route` فعال ہو تو WFP فلٹرز)۔

**2**:

نیا [mDNS DNS سرور](/configuration/dns/server/mdns/) مقامی نیٹ ورک پر ملٹی کاسٹ کے ذریعے کوئریاں بھیجتا ہے۔ ڈیفالٹ [مقامی DNS سرور](/configuration/dns/server/local/) `*.local.` اور IPv4/IPv6 لنک-لوکل ریورس زونز کو بھی ریزولو کرتا ہے۔

**3**:

نیا [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS اصول آئٹم ان ڈومینز کو میچ کرتا ہے جنہیں درج کردہ DNS سرورز اپنے ترجیحی نام تصور کرتے ہیں۔ سپورٹ شدہ سرور کی اقسام `hosts`، `local`، `mdns`، `tailscale`، اور `resolved` ہیں۔ [Tailscale](/configuration/dns/server/tailscale/)، [Hosts](/configuration/dns/server/hosts/) اور [Resolved](/configuration/dns/server/resolved/) مثال کے صفحات کو پچھلے `evaluate` + `ip_accept_any` + `respond` پیٹرن کی جگہ اس اصول آئٹم کو استعمال کرنے کے لیے اپ ڈیٹ کر دیا گیا ہے۔

**4**:

مقامی DNS سرور پر [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) کا اضافہ کرتا ہے۔ درج کردہ لاحقے (ہر ایک `.` سے شروع ہوتا ہے) ان لاحقوں کے تحت سنگل لیبل ہوسٹس کے لیے A/AAAA کوئریوں کا جواب اپ اسٹریم کے بجائے [نیبر ریزولور](/configuration/shared/neighbor/) سے دینے کا سبب بنتے ہیں (مثال کے طور پر `[".", ".lan"]`)۔

**5**:

`wrong-ack`، `wrong-md5`، اور `wrong-timestamp` [سپوف طریقوں](/configuration/shared/tls/#spoof_method) کا اضافہ کرتا ہے، اور آؤٹ باؤنڈ TLS سیٹنگز کے بغیر فی اصول TLS سپوفنگ کے لیے روٹ اصول ایکشنز میں [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) کا اضافہ کرتا ہے۔

#### 1.14.0-alpha.20

* اصلاحات اور بہتری

#### 1.14.0-alpha.19

* فارمیٹنگ کے دوران کمنٹس کو محفوظ رکھا گیا
* SSH آؤٹ باؤنڈ کے لیے سائفر، MAC، اور کی ایکسچینج الگورتھم آپشنز شامل کیے گئے **1**
* DNS کوئری ٹائم آؤٹ آپشنز شامل کیے گئے **2**
* اصلاحات اور بہتری

**1**:

[SSH](/configuration/outbound/ssh/#cipher) دیکھیں۔

**2**:

[`dns.timeout`](/configuration/dns/#timeout) شامل کیا گیا، جس میں [DNS اصول ایکشن](/configuration/dns/rule_action/#timeout) اور [`resolve` روٹ اصول ایکشن](/configuration/route/rule_action/#timeout) کے ذریعے فی کوئری اوور رائیڈز، اور [`domain_resolver`](/configuration/shared/dial/#domain_resolver) پر ایک `timeout` فیلڈ شامل ہے۔

#### 1.14.0-alpha.18

* Windows TLS انجن شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

آؤٹ باؤنڈ TLS [`engine`](/configuration/shared/tls/#engine) کے لیے نئی `windows` قدر TLS ہینڈ شیک کو SSPI کے ذریعے Schannel سے گزارتی ہے۔ یہ صرف Windows build 17763 یا اس کے بعد کے ورژنز (Windows 10 ورژن 1809، Windows Server 2019، یا جدید تر) پر دستیاب ہے؛ TLS 1.3 صرف Windows 11 یا Windows Server 2022 اور اس سے جدید ورژنز پر نیگوشی ایٹ ہوتا ہے۔

#### 1.13.11

* 1.13.9 میں پیدا ہونے والی پروسیس تلاش کرنے کی خرابی دور کی گئی
* اصلاحات اور بہتری

#### 1.14.0-alpha.16

* IP ایڈریس سرٹیفکیٹس کے لیے ACME پروفائل سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[ACME سرٹیفکیٹ فراہم کنندہ](/configuration/shared/certificate-provider/acme/#profile) دیکھیں۔

#### 1.13.10

* 1.13.9 میں پیدا ہونے والی پروسیس تلاش کرنے کی خرابی دور کی گئی

#### 1.14.0-alpha.15

* Tailscale DNS کے لیے سرچ ڈومین سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[Tailscale DNS سرور](/configuration/dns/server/tailscale/#accept_search_domain) دیکھیں۔

#### 1.13.9

* اصلاحات اور بہتری

#### 1.14.0-alpha.13

* HTTP کلائنٹ کو یکجا کیا گیا **1**
* Apple HTTP اور TLS انجنز شامل کیے گئے **2**
* HTTP/2 اور QUIC پیرامیٹرز کو یکجا کیا گیا **3**
* TLS اسپوفنگ شامل کی گئی **4**
* اصلاحات اور بہتری

**1**:

نیا ٹاپ لیول [`http_clients`](/configuration/shared/http-client/) اختیار دوبارہ قابلِ استعمال HTTP کلائنٹس (انجن، ورژن، ڈائلر، TLS، HTTP/2 اور QUIC پیرامیٹرز) کی تعریف کرتا ہے۔ وہ اجزاء جو آؤٹ باؤنڈ HTTP درخواستیں کرتے ہیں — ریموٹ رول سیٹس، ACME اور Cloudflare Origin CA سرٹیفکیٹ فراہم کنندگان، DERP `verify_client_url`، اور Tailscale `control_http_client` — اب ایک ان لائن HTTP کلائنٹ آبجیکٹ یا `http_clients` اندراج کا ٹیگ قبول کرتے ہیں، جو ہر جزو میں پہلے سے ان لائن موجود ڈائل اور TLS فیلڈز کی جگہ لیتے ہیں۔

[`route.default_http_client`](/configuration/route/#default_http_client) ریموٹ رول سیٹس کے لیے ڈیفالٹ HTTP کلائنٹ منتخب کرتا ہے؛ اگر خالی ہو تو پہلا `http_clients` اندراج استعمال ہوتا ہے۔ پرانا فال بیک (جب `http_clients` مکمل طور پر خالی ہو تو ڈیفالٹ آؤٹ باؤنڈ استعمال کرنا) فرسودہ قرار دیا گیا ہے اور sing-box 1.16.0 میں پرانے `download_detour` ریموٹ رول سیٹ اختیار اور Tailscale اینڈ پوائنٹس پر پرانی ڈائلر فیلڈز کے ساتھ ہٹا دیا جائے گا۔

**2**:

Apple پلیٹ فارمز پر دو آزاد جگہوں پر ایک نیا `apple` انجن دستیاب ہے:

* [HTTP کلائنٹ `engine`](/configuration/shared/http-client/#engine) — HTTP درخواستوں کو `NSURLSession` کے ذریعے روٹ کرتا ہے۔
* آؤٹ باؤنڈ TLS [`engine`](/configuration/shared/tls/#engine) — براہِ راست TCP TLS کلائنٹ کنکشنز کے لیے TLS ہینڈ شیک کو `Network.framework` کے ذریعے روٹ کرتا ہے۔

دونوں انجنز کی پلیٹ فارم پابندیاں متعلقہ فیلڈ پر دستاویز کی گئی ہیں۔

**3**:

[HTTP/2](/configuration/shared/http2/) اور [QUIC](/configuration/shared/quic/) پیرامیٹرز (`idle_timeout`، `keep_alive_period`، `stream_receive_window`، `connection_receive_window`، `max_concurrent_streams`، `initial_packet_size`، `disable_path_mtu_discovery`) اب QUIC پر مبنی آؤٹ باؤنڈز ([Hysteria](/configuration/outbound/hysteria/)، [Hysteria2](/configuration/outbound/hysteria2/)، [TUIC](/configuration/outbound/tuic/)) اور HTTP/2 یا HTTP/3 چلانے والے HTTP کلائنٹس میں مشترکہ ہیں۔

اس سے Hysteria v1 ٹیوننگ فیلڈز `recv_window_conn`، `recv_window`، `recv_window_client`، `max_conn_client` اور `disable_mtu_discovery` فرسودہ قرار دی جاتی ہیں؛ یہ sing-box 1.16.0 میں ہٹا دی جائیں گی۔

**4**:

آؤٹ باؤنڈ TLS [`spoof`](/configuration/shared/tls/#spoof) اور [`spoof_method`](/configuration/shared/tls/#spoof_method) فیلڈز شامل کی گئیں۔ فعال ہونے پر، SNI فلٹرنگ مڈل باکسز کو دھوکہ دینے کے لیے اصل ہینڈ شیک سے پہلے وائٹ لسٹ شدہ SNI پر مشتمل ایک جعلی ClientHello بھیجا جاتا ہے۔ اس کے لیے Linux اور macOS پر `CAP_NET_RAW` + `CAP_NET_ADMIN` یا root، اور Windows پر Administrator اختیارات درکار ہیں (ARM64 سپورٹ شدہ نہیں ہے)۔ IP-literal سرور نام مسترد کر دیے جاتے ہیں۔

#### 1.14.0-alpha.12

* ایڈریس کی قسم کنفیگر نہ ہونے پر fake-ip DNS سرور کی جانب سے SUCCESS واپس نہ کرنے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.13.8

* naiveproxy کو v147.0.7727.49-1 پر اپ ڈیٹ کیا گیا
* ایڈریس کی قسم کنفیگر نہ ہونے پر fake-ip DNS سرور کی جانب سے SUCCESS واپس نہ کرنے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.14.0-alpha.11

* آپٹیمسٹک DNS کیش شامل کیا گیا **1**
* NaiveProxy کو 147.0.7727.49 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

آپٹیمسٹک DNS کیش ایکسپائر شدہ کیش رسپانس کو فوری طور پر واپس کرتا ہے جبکہ پسِ منظر میں اسے ریفریش کرتا ہے، جس سے بار بار کی جانے والی کوئریز کے لیے ٹیل لیٹنسی کم ہو جاتی ہے۔ اسے DNS آپشنز میں [`optimistic`](/configuration/dns/#optimistic) کے ذریعے فعال کیا جاتا ہے، اور نئے [`store_dns`](/configuration/experimental/cache-file/#store_dns) کیش فائل آپشن کے ساتھ ری اسٹارٹس کے درمیان محفوظ رکھا جا سکتا ہے۔ DNS اصول ایکشنز اور `resolve` روٹ اصول ایکشن پر فی کوئری [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) فیلڈ بھی دستیاب ہے۔

اس سے `independent_cache` DNS آپشن اور `store_rdrc` کیش فائل آپشن (جس کی جگہ `store_dns` نے لے لی ہے) فرسودہ قرار دیے جاتے ہیں؛ یہ دونوں sing-box 1.16.0 میں ہٹا دیے جائیں گے۔ [منتقلی](/migration/#آزاد-dns-کیش-منتقل-کریں-migrate-independent-dns-cache) دیکھیں۔

#### 1.14.0-alpha.10

* `evaluate` DNS اصول ایکشن اور رسپانس میچ فیلڈز شامل کی گئیں **1**
* `ip_version` اور `query_type` اب اندرونی DNS لک اپس پر بھی لاگو ہوتے ہیں **2**
* `package_name_regex` روٹ، DNS اور ہیڈلیس اصول آئٹم شامل کیا گیا **3**
* cloudflared ان باؤنڈ شامل کیا گیا **4**
* اصلاحات اور بہتری

**1**:

رسپانس میچ فیلڈز ([`response_rcode`](/configuration/dns/rule/#response_rcode)، [`response_answer`](/configuration/dns/rule/#response_answer)، [`response_ns`](/configuration/dns/rule/#response_ns)، اور [`response_extra`](/configuration/dns/rule/#response_extra)) ایویلیوایٹ کیے گئے DNS رسپانس سے میچ کرتی ہیں۔ یہ نئے [`match_response`](/configuration/dns/rule/#match_response) فیلڈ کے تحت فعال ہوتی ہیں اور پچھلے [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS اصول ایکشن کے ذریعے پُر کی جاتی ہیں؛ ایویلیوایٹ کیے گئے رسپانس کو [`respond`](/configuration/dns/rule_action/#respond) ایکشن کے ذریعے براہِ راست بھی واپس کیا جا سکتا ہے۔

اس سے DNS اصولوں میں لیگیسی ایڈریس فلٹر فیلڈز (`match_response` کے بغیر `ip_cidr`، `ip_is_private`)، لیگیسی `strategy` DNS اصول ایکشن آپشن، اور لیگیسی `rule_set_ip_cidr_accept_empty` DNS اصول آئٹم فرسودہ قرار دیے جاتے ہیں؛ یہ تینوں sing-box 1.16.0 میں ہٹا دیے جائیں گے۔ [منتقلی](/migration/#ایڈریس-فلٹر-فیلڈز-کو-جواب-میچنگ-میں-منتقل-کریں-migrate-address-filter-fields-to-response-matching) دیکھیں۔

**2**:

اب جب بھی DNS اصول جانچا جاتا ہے، اس کی `ip_version` اور `query_type` فیلڈز کے ساتھ ساتھ متعلقہ رول سیٹس کی `query_type` فیلڈ بھی لاگو ہوتی ہے۔ اس میں ڈومین ریزولو کرنے کی وہ اندرونی درخواستیں بھی شامل ہیں جن میں کوئی خاص DNS سرور متعین نہیں ہوتا (مثلاً `resolve` روٹ ایکشن جس میں `server` سیٹ نہ ہو)۔ اب ایک ہی DNS کنفیگریشن میں ان فیلڈز کے ساتھ **1** میں فرسودہ قرار دی گئی کوئی بھی پرانی DNS فیلڈ استعمال کرنے پر کنفیگریشن شروع ہی میں مسترد کر دی جاتی ہے۔ [منتقلی](/migration/#dns-اصولوں-میں-ip_version-اور-query_type-رویے-کی-تبدیلیاں-ip_version-and-query_type-behavior-changes-in-dns-rules) دیکھیں۔

**3**:

[روٹ اصول](/configuration/route/rule/#package_name_regex)، [DNS اصول](/configuration/dns/rule/#package_name_regex) اور [ہیڈلیس اصول](/configuration/rule-set/headless-rule/#package_name_regex) دیکھیں۔

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) دیکھیں۔

#### 1.13.7

* اصلاحات اور بہتری

#### 1.13.6

* اصلاحات اور بہتری

#### 1.14.0-alpha.8

* Hysteria2 کے لیے BBR پروفائل اور ہاپ انٹرول رینڈمائزیشن شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[Hysteria2 ان باؤنڈ](/configuration/inbound/hysteria2/#bbr_profile) اور [Hysteria2 آؤٹ باؤنڈ](/configuration/outbound/hysteria2/#bbr_profile) دیکھیں۔

#### 1.13.5

* اصلاحات اور بہتری

#### 1.14.0-alpha.7

* اصلاحات اور بہتری

#### 1.13.4

* اصلاحات اور بہتری

#### 1.14.0-alpha.4

* ACME سپورٹ کو سرٹیفکیٹ فراہم کنندہ سسٹم میں ری فیکٹر کیا گیا **1**
* Cloudflare Origin CA سرٹیفکیٹ فراہم کنندہ شامل کیا گیا **2**
* Tailscale سرٹیفکیٹ فراہم کنندہ شامل کیا گیا **3**
* اصلاحات اور بہتری

**1**:

[سرٹیفکیٹ فراہم کنندہ](/configuration/shared/certificate-provider/) اور [منتقلی](/migration/#ان-لائن-acme-کو-سرٹیفکیٹ-فراہم-کنندہ-میں-منتقل-کریں-migrate-inline-acme-to-certificate-provider) دیکھیں۔

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) دیکھیں۔

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) دیکھیں۔

#### 1.13.3

* ریلیز میں OpenWrt اور Alpine APK پیکجز شامل کیے گئے **1**
* macOS 10.13 High Sierra کے لیے بیک پورٹ کیا گیا **2**
* OCM سروس: Responses API کے لیے WebSocket سپورٹ شامل کی گئی **3**
* اصلاحات اور بہتری

**1**:

Alpine APK فائلیں فائل کے نام میں `linux` استعمال کرتی ہیں تاکہ OpenWrt APKs سے فرق کیا جا سکے جو `openwrt` سابقہ استعمال کرتی ہیں:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

پرانی macOS بائنریز (`-legacy-macos-10.13` لاحقے کے ساتھ) اب macOS 10.13 High Sierra کو سپورٹ کرتی ہیں، جو [SagerNet/go](https://github.com/SagerNet/go) کے پیچز کے ساتھ Go 1.25 کا استعمال کرتے ہوئے بنائی گئی ہیں۔

**3**:

[OCM](/configuration/service/ocm) دیکھیں۔

#### 1.12.24

* اصلاحات اور بہتری

#### 1.14.0-alpha.2

* ریلیز میں OpenWrt اور Alpine APK پیکجز شامل کیے گئے **1**
* macOS 10.13 High Sierra کے لیے بیک پورٹ کیا گیا **2**
* OCM سروس: Responses API کے لیے WebSocket سپورٹ شامل کی گئی **3**
* اصلاحات اور بہتری

**1**:

Alpine APK فائلیں فائل کے نام میں `linux` استعمال کرتی ہیں تاکہ OpenWrt APKs سے فرق کیا جا سکے جو `openwrt` سابقہ استعمال کرتی ہیں:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

پرانی macOS بائنریز (`-legacy-macos-10.13` لاحقے کے ساتھ) اب macOS 10.13 High Sierra کو سپورٹ کرتی ہیں، جو [SagerNet/go](https://github.com/SagerNet/go) کے پیچز کے ساتھ Go 1.25 کا استعمال کرتے ہوئے بنائی گئی ہیں۔

**3**:

[OCM](/configuration/service/ocm) دیکھیں۔

#### 1.14.0-alpha.1

* `source_mac_address` اور `source_hostname` اصول آئٹمز شامل کیے گئے **1**
* `include_mac_address` اور `exclude_mac_address` TUN آپشنز شامل کیے گئے **2**
* NaiveProxy کو 145.0.7632.159 پر اپ ڈیٹ کیا گیا **3**
* اصلاحات اور بہتری

**1**:

نیبر ریزولوشن کے ذریعے MAC ایڈریس اور ہوسٹ نیم کے مطابق LAN ڈیوائسز سے مطابقت کے لیے نئے اصول آئٹمز۔ Linux، macOS، یا Android اور macOS پر گرافیکل کلائنٹس میں سپورٹ شدہ۔

[روٹ اصول](/configuration/route/rule/#source_mac_address)، [DNS اصول](/configuration/dns/rule/#source_mac_address) اور [نیبر ریزولوشن](/configuration/shared/neighbor/) دیکھیں۔

**2**:

MAC ایڈریس کے ذریعے TUN روٹنگ سے ڈیوائسز کو محدود یا مستثنیٰ کریں۔ صرف Linux پر `auto_route` اور `auto_redirect` فعال ہونے کی صورت میں سپورٹ شدہ۔

مزید تفصیل کے لیے [TUN](/configuration/inbound/tun/#include_mac_address) دیکھیں۔

**3**:

یہ NaiveProxy کی جانب سے آفیشل اپ ڈیٹ نہیں ہے۔ اس کے بجائے، یہ Project S کی جانب سے برقرار رکھی گئی Chromium کوڈ بیس اپ ڈیٹ ہے۔

#### 1.13.2

* اصلاحات اور بہتری

#### 1.13.1

* اصلاحات اور بہتری

#### 1.12.14

* اصلاحات کو پچھلے ورژن میں بھی شامل کیا گیا

#### 1.13.0

1.12 کے بعد سے اہم تبدیلیاں:

* NaiveProxy آؤٹ باؤنڈ شامل کیا گیا **1**
* `auto_redirect` کے لیے پری میچ سپورٹ شامل کی گئی **2**
* `auto_redirect` کو بہتر بنایا گیا **3**
* Chrome Root Store سرٹیفکیٹ اختیار شامل کیا گیا **4**
* ACME DNS-01 چیلنج فراہم کنندگان کے لیے نئے اختیارات شامل کیے گئے **5**
* Linux اور Windows کے لیے Wi-Fi اسٹیٹ سپورٹ شامل کی گئی **6**
* TLS آپشنز میں منحنیات کی ترجیحی ترتیب، پن کی گئی عوامی کلید کا SHA256، mTLS اور ECH کے لیے `query_server_name` شامل کیے گئے **7**
* kTLS سپورٹ شامل کی گئی **8**
* ICMP echo (ping) پراکسی سپورٹ شامل کی گئی **9**
* `interface_address`، `network_interface_address` اور `default_interface_address` اصول آئٹمز شامل کیے گئے **10**
* `preferred_by` روٹ اصول آئٹم شامل کیا گیا **11**
* `local` DNS سرور کو بہتر بنایا گیا **12**
* لسن اور ڈائل فیلڈز کے لیے `disable_tcp_keep_alive`، `tcp_keep_alive` اور `tcp_keep_alive_interval` اختیارات شامل کیے گئے **13**
* ڈائل فیلڈز کے لیے `bind_address_no_port` اختیار شامل کیا گیا **14**
* Tailscale اینڈ پوائنٹ کے لیے سسٹم انٹرفیس، ریلے سرور اور ٹیگز کا اعلان کرنے کے آپشنز شامل کیے گئے **15**
* Claude Code Multiplexer سروس شامل کی گئی **16**
* OpenAI Codex Multiplexer سروس شامل کی گئی **17**
* Apple/Android: GUI کو ری فیکٹر کیا گیا
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) کے ذریعے کنفیگریشنز شیئر کرنے کی سپورٹ شامل کی گئی
* Android: Xposed کے ذریعے VPN کی شناخت کے خلاف مزاحمت کی سپورٹ شامل کی گئی
* go1.23 کے لیے سپورٹ ختم کر دی گئی **18**
* Android 5.0 کے لیے سپورٹ ختم کر دی گئی **19**
* uTLS کو v1.8.2 پر اپ ڈیٹ کیا گیا **20**
* quic-go کو v0.59.0 پر اپ ڈیٹ کیا گیا
* gVisor کو v20250811 پر اپ ڈیٹ کیا گیا
* Tailscale کو v1.92.4 پر اپ ڈیٹ کیا گیا

**1**:

NaiveProxy آؤٹ باؤنڈ اب QUIC، ECH، UDP اوور TCP اور حسبِ ضرورت QUIC کنجیشن کنٹرول کو سپورٹ کرتا ہے۔

صرف Apple پلیٹ فارمز، Android، Windows اور کچھ Linux آرکیٹیکچرز پر دستیاب ہے۔ ہر Windows ریلیز میں `libcronet.dll` شامل ہے — یقینی بنائیں کہ یہ فائل `sing-box.exe` والی ڈائریکٹری میں یا `PATH` میں درج کسی ڈائریکٹری میں موجود ہو۔

[NaiveProxy آؤٹ باؤنڈ](/configuration/outbound/naive/) دیکھیں۔

**2**:

`auto_redirect` اب آپ کو روٹنگ اصولوں کی بنیاد پر کنکشنز کے لیے sing-box کو بائی پاس کرنے کی سہولت دیتا ہے۔

اس خصوصیت کو سپورٹ کرنے کے لیے ایک نیا اصول ایکشن `bypass` متعارف کرایا گیا ہے۔ پری میچ کے دوران مطابقت ہونے پر، کنکشن sing-box کو بائی پاس کرے گا اور براہِ راست منسلک ہو جائے گا۔

اس خصوصیت کے لیے Linux پر `auto_redirect` کا فعال ہونا ضروری ہے۔

[پری میچ](/configuration/shared/pre-match/) اور [اصول ایکشن](/configuration/route/rule_action/#bypass) دیکھیں۔

**3**:

`auto_redirect` اب مطابقت کے مسائل حل کرنے کے لیے ڈیفالٹ طور پر MPTCP کنکشنز کو مسترد کرتا ہے۔ آپ نئے `exclude_mptcp` اختیار کے ذریعے اسے sing-box کو بائی پاس کرنے کے لیے تبدیل کر سکتے ہیں۔

سسٹم کے ڈیفالٹ اصولوں (32766: main، 32767: default) کے بعد چیک کیا جانے والا ایک فال بیک iproute2 اصول شامل کیا گیا ہے، جو یقینی بناتا ہے کہ سسٹم ٹیبلز میں کوئی روٹ نہ ملنے پر ٹریفک sing-box ٹیبل کی طرف روٹ ہو۔ اصول انڈیکس کو `auto_redirect_iproute2_fallback_rule_index` کے ذریعے حسبِ ضرورت بنایا جا سکتا ہے (ڈیفالٹ: 32768)۔

مزید تفصیل کے لیے [TUN](/configuration/inbound/tun/#exclude_mptcp) دیکھیں۔

**4**:

`mozilla` کے ساتھ ایک نئے سرٹیفکیٹ اسٹور اختیار کے طور پر `chrome` شامل کیا گیا ہے۔ دونوں اسٹورز چین میں مقیم CA سرٹیفکیٹس کو فلٹر کر دیتے ہیں۔

[سرٹیفکیٹ](/configuration/certificate/#store) دیکھیں۔

**5**:

[DNS-01 چیلنج](/configuration/shared/dns01_challenge/) دیکھیں۔

**6**:

sing-box اب Linux اور Windows پر Wi-Fi اسٹیٹ کی نگرانی کر سکتا ہے تاکہ `wifi_ssid` اور `wifi_bssid` کی بنیاد پر روٹنگ اصولوں کو فعال کیا جا سکے۔

[Wi-Fi اسٹیٹ](/configuration/shared/wifi-state/) دیکھیں۔

**7**:

مزید تفصیل کے لیے [TLS](/configuration/shared/tls/) دیکھیں۔

**8**:

TLS ان باؤنڈ کے لیے `kernel_tx` اور `kernel_rx` اختیارات شامل کیے گئے ہیں۔ TLS 1.3 کے ساتھ Linux 5.1+ پر `splice(2)` کے ذریعے کرنل لیول TLS آف لوڈنگ کو فعال کرتا ہے۔

مزید تفصیل کے لیے [TLS](/configuration/shared/tls/) دیکھیں۔

**9**:

sing-box اب ICMP echo (ping) درخواستوں کو پراکسی کر سکتا ہے۔ روٹ اصولوں کے لیے ایک نئی `icmp` نیٹ ورک قسم دستیاب ہے۔ TUN، WireGuard اور Tailscale ان باؤنڈز سے Direct، WireGuard اور Tailscale آؤٹ باؤنڈز تک سپورٹ شدہ ہے۔ `reject` ایکشن بھی ICMP echo درخواستوں کا جواب دے سکتا ہے۔

**10**:

انٹرفیس IP ایڈریسز کی بنیاد پر مطابقت کے لیے نئے اصول آئٹمز، جو روٹ اصولوں، DNS اصولوں اور رول سیٹس میں دستیاب ہیں۔

**11**:

آؤٹ باؤنڈز کے ترجیحی روٹس سے مطابقت رکھتا ہے۔ Tailscale کے لیے: MagicDNS ڈومینز اور پیئرز کے مجاز IPs۔ WireGuard کے لیے: پیئرز کے مجاز IPs۔

**12**:

`local` DNS سرور اب پلیٹ فارم کا مقامی ریزولوشن استعمال کرتا ہے: Apple پلیٹ فارمز پر `getaddrinfo`/libresolv، Linux پر systemd-resolved DBus۔ اس سے باہر نکلنے کے لیے ایک نیا `prefer_go` اختیار دستیاب ہے۔

[لوکل DNS](/configuration/dns/server/local/) دیکھیں۔

**13**:

TCP کیپ الائیو کی ابتدائی مدت بطور ڈیفالٹ 10 منٹ سے کم کر کے 5 منٹ کر دی گئی ہے۔

[ڈائل فیلڈز](/configuration/shared/dial/#tcp_keep_alive) دیکھیں۔

**14**:

واضح طور پر کسی سورس ایڈریس کے ساتھ بائنڈ کرتے وقت Linux ساکٹ اختیار `IP_BIND_ADDRESS_NO_PORT` کی سپورٹ شامل کی گئی ہے۔

یہ متعدد کنکشنز کے لیے ایک ہی سورس پورٹ کو دوبارہ استعمال کرنے کی اجازت دیتا ہے، جس سے ہائی کنکرنسی پراکسی منظرناموں میں اسکیل ایبلٹی بہتر ہوتی ہے۔

[ڈائل فیلڈز](/configuration/shared/dial/#bind_address_no_port) دیکھیں۔

**15**:

Tailscale اینڈ پوائنٹ اب ٹریفک کو براہِ راست ہینڈل کرنے کے لیے ایک سسٹم TUN انٹرفیس بنا سکتا ہے۔ آنے والے ریلے کنکشنز کے لیے نئے `relay_server_port` اور `relay_server_static_endpoints` اختیارات۔ ACL ٹیگ ایڈورٹائزمنٹ کے لیے نیا `advertise_tags` اختیار۔

[Tailscale اینڈ پوائنٹ](/configuration/endpoint/tailscale/) دیکھیں۔

**16**:

CCM (Claude Code Multiplexer) سروس آپ کو حسبِ ضرورت ٹوکنز کے ذریعے اپنی مقامی Claude Code سبسکرپشن تک دور سے رسائی حاصل کرنے کی سہولت دیتی ہے، جس سے ریموٹ کلائنٹس پر OAuth تصدیق کی ضرورت ختم ہو جاتی ہے۔

[CCM](/configuration/service/ccm) دیکھیں۔

**17**:

[OCM](/configuration/service/ocm) دیکھیں۔

**18**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.13.0 کو کمپائل کرنے کے لیے کم از کم Go 1.24 درکار ہے۔

**19**:

دیکھ بھال کی دشواریوں کی وجہ سے، sing-box 1.13.0 آخری ورژن ہو گا جو Android 5.0 کو سپورٹ کرے گا، اور وہ بھی صرف ایک علیحدہ پرانی بلڈ (`-legacy-android-5` لاحقے کے ساتھ) کے ذریعے۔

اسٹینڈ الون بائنریز کے لیے کم از کم Android ورژن کو Android 6.0 تک بڑھا دیا گیا ہے، کیونکہ Termux کے لیے Android 7.0 یا اس کے بعد کا ورژن درکار ہے۔

**20**:

یہ اپ ڈیٹ Chrome 120+ فنگر پرنٹس کے لیے غائب پیڈنگ ایکسٹینشن کو ٹھیک کرتی ہے۔

نیز، uTLS فنگر پرنٹنگ کی کمزوریوں کے بارے میں انتباہ کے ساتھ دستاویزات کو اپ ڈیٹ کر دیا گیا ہے۔ بنیادی آرکیٹیکچرل حدود کی وجہ سے سنسرشپ سے بچاؤ کے لیے uTLS کی سفارش نہیں کی جاتی؛ TLS فنگر پرنٹ مزاحمت کے لیے اس کے بجائے NaiveProxy استعمال کریں۔

#### 1.12.23

* اصلاحات اور بہتری

#### 1.13.0-rc.5

* NaiveProxy آؤٹ باؤنڈ کے لیے `mipsle`، `mips64le`، `riscv64` اور `loong64` سپورٹ شامل کی گئی

#### 1.12.22

* اصلاحات اور بہتری

#### 1.13.0-rc.3

* اصلاحات اور بہتری

#### 1.12.21

* اصلاحات اور بہتری

#### 1.13.0-rc.2

* اصلاحات اور بہتری

#### 1.12.20

* اصلاحات اور بہتری

#### 1.13.0-rc.1

* اصلاحات اور بہتری

#### 1.12.19

* اصلاحات اور بہتری

#### 1.13.0-beta.8

* `auto_redirect` کے لیے فال بیک روٹنگ اصول شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

سسٹم کے ڈیفالٹ اصولوں (32766: main، 32767: default) کے بعد چیک کیا جانے والا ایک فال بیک iproute2 اصول شامل کیا گیا ہے، جو یقینی بناتا ہے کہ سسٹم ٹیبلز میں کوئی روٹ نہ ملنے پر ٹریفک sing-box ٹیبل کی طرف روٹ ہو۔

اصول انڈیکس کو `auto_redirect_iproute2_fallback_rule_index` کے ذریعے حسبِ ضرورت بنایا جا سکتا ہے (ڈیفالٹ: 32768)۔

#### 1.12.18

* `auto_redirect` کے لیے فال بیک روٹنگ اصول شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

سسٹم کے ڈیفالٹ اصولوں (32766: main، 32767: default) کے بعد چیک کیا جانے والا ایک فال بیک iproute2 اصول شامل کیا گیا ہے، جو یقینی بناتا ہے کہ سسٹم ٹیبلز میں کوئی روٹ نہ ملنے پر ٹریفک sing-box ٹیبل کی طرف روٹ ہو۔

اصول انڈیکس کو `auto_redirect_iproute2_fallback_rule_index` کے ذریعے حسبِ ضرورت بنایا جا سکتا ہے (ڈیفالٹ: 32768)۔

#### 1.13.0-beta.6

* uTLS کو v1.8.2 پر اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**:

یہ اپ ڈیٹ Chrome 120+ فنگر پرنٹس کے لیے غائب پیڈنگ ایکسٹینشن کو ٹھیک کرتی ہے۔

نیز، uTLS فنگر پرنٹنگ کی کمزوریوں کے بارے میں انتباہ کے ساتھ دستاویزات کو اپ ڈیٹ کر دیا گیا ہے۔ بنیادی آرکیٹیکچرل حدود کی وجہ سے سنسرشپ سے بچاؤ کے لیے uTLS کی سفارش نہیں کی جاتی؛ TLS فنگر پرنٹ مزاحمت کے لیے اس کے بجائے NaiveProxy استعمال کریں۔

#### 1.12.17

* uTLS کو v1.8.2 پر اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**:

یہ اپ ڈیٹ Chrome 120+ فنگر پرنٹس کے لیے غائب پیڈنگ ایکسٹینشن کو ٹھیک کرتی ہے۔

نیز، uTLS فنگر پرنٹنگ کی کمزوریوں کے بارے میں انتباہ کے ساتھ دستاویزات کو اپ ڈیٹ کر دیا گیا ہے۔ بنیادی آرکیٹیکچرل حدود کی وجہ سے سنسرشپ سے بچاؤ کے لیے uTLS کی سفارش نہیں کی جاتی؛ TLS فنگر پرنٹ مزاحمت کے لیے اس کے بجائے NaiveProxy استعمال کریں۔

#### 1.13.0-beta.5

* اصلاحات اور بہتری

#### 1.12.16

* اصلاحات اور بہتری

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) کے ذریعے کنفیگریشنز شیئر کرنے کی سپورٹ شامل کی گئی
* Android: Xposed کے ذریعے VPN کی شناخت کے خلاف مزاحمت کی سپورٹ شامل کی گئی
* quic-go کو v0.59.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.13.0-beta.2

* ڈائل فیلڈز کے لیے `bind_address_no_port` اختیار شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

واضح طور پر کسی سورس ایڈریس کے ساتھ بائنڈ کرتے وقت Linux ساکٹ اختیار `IP_BIND_ADDRESS_NO_PORT` کی سپورٹ شامل کی گئی ہے۔

یہ متعدد کنکشنز کے لیے ایک ہی سورس پورٹ کو دوبارہ استعمال کرنے کی اجازت دیتا ہے، جس سے ہائی کنکرنسی پراکسی منظرناموں میں اسکیل ایبلٹی بہتر ہوتی ہے۔

[ڈائل فیلڈز](/configuration/shared/dial/#bind_address_no_port) دیکھیں۔

#### 1.13.0-beta.1

* Tailscale اینڈ پوائنٹ کے لیے سسٹم انٹرفیس سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

Tailscale اینڈ پوائنٹ اب ٹریفک کو براہِ راست ہینڈل کرنے کے لیے ایک سسٹم TUN انٹرفیس بنا سکتا ہے۔

[Tailscale اینڈ پوائنٹ](/configuration/endpoint/tailscale/#system_interface) دیکھیں۔

#### 1.12.15

* اصلاحات اور بہتری

#### 1.13.0-alpha.36

* quic-go کو v0.57.1 پر ڈاؤن گریڈ کیا گیا
* اصلاحات اور بہتری

#### 1.13.0-alpha.35

* `auto_redirect` کے لیے پری میچ سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

`auto_redirect` اب آپ کو روٹنگ اصولوں کی بنیاد پر کنکشنز کے لیے sing-box کو بائی پاس کرنے کی سہولت دیتا ہے۔

اس خصوصیت کو سپورٹ کرنے کے لیے ایک نیا اصول ایکشن `bypass` متعارف کرایا گیا ہے۔ پری میچ کے دوران مطابقت ہونے پر، کنکشن sing-box کو بائی پاس کرے گا اور براہِ راست منسلک ہو جائے گا۔

اس خصوصیت کے لیے Linux پر `auto_redirect` کا فعال ہونا ضروری ہے۔

[پری میچ](/configuration/shared/pre-match/) اور [اصول ایکشن](/configuration/route/rule_action/#bypass) دیکھیں۔

#### 1.13.0-alpha.34

* Chrome Root Store سرٹیفکیٹ اختیار شامل کیا گیا **1**
* ACME DNS-01 چیلنج فراہم کنندگان کے لیے نئے اختیارات شامل کیے گئے **2**
* Linux اور Windows کے لیے Wi-Fi اسٹیٹ سپورٹ شامل کی گئی **3**
* naiveproxy کو 143.0.7499.109 پر اپ ڈیٹ کیا گیا
* quic-go کو v0.58.0 پر اپ ڈیٹ کیا گیا
* tailscale کو v1.92.4 پر اپ ڈیٹ کیا گیا
* go1.23 کے لیے سپورٹ ختم کر دی گئی **4**
* Android 5.0 کے لیے سپورٹ ختم کر دی گئی **5**

**1**:

`mozilla` کے ساتھ ایک نئے سرٹیفکیٹ اسٹور اختیار کے طور پر `chrome` شامل کیا گیا ہے۔ دونوں اسٹورز چین میں مقیم CA سرٹیفکیٹس کو فلٹر کر دیتے ہیں۔

[سرٹیفکیٹ](/configuration/certificate/#store) دیکھیں۔

**2**:

[DNS-01 چیلنج](/configuration/shared/dns01_challenge/) دیکھیں۔

**3**:

sing-box اب Linux اور Windows پر Wi-Fi اسٹیٹ کی نگرانی کر سکتا ہے تاکہ `wifi_ssid` اور `wifi_bssid` کی بنیاد پر روٹنگ اصولوں کو فعال کیا جا سکے۔

[Wi-Fi اسٹیٹ](/configuration/shared/wifi-state/) دیکھیں۔

**4**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.13.0 کو کمپائل کرنے کے لیے کم از کم Go 1.24 درکار ہے۔

**5**:

دیکھ بھال کی دشواریوں کی وجہ سے، sing-box 1.13.0 آخری ورژن ہو گا جو Android 5.0 کو سپورٹ کرے گا، اور وہ بھی صرف ایک علیحدہ پرانی بلڈ (`-legacy-android-5` لاحقے کے ساتھ) کے ذریعے۔

اسٹینڈ الون بائنریز کے لیے کم از کم Android ورژن کو Android 6.0 تک بڑھا دیا گیا ہے، کیونکہ Termux کے لیے Android 7.0 یا اس کے بعد کا ورژن درکار ہے۔

#### 1.12.14

* اصلاحات اور بہتری

#### 1.13.0-alpha.33

* اصلاحات اور بہتری

#### 1.13.0-alpha.32

* NaiveProxy آؤٹ باؤنڈ کے لیے `certificate_public_key_sha256` آپشن ہٹا دیا گیا **1**
* اصلاحات اور بہتری

**1**:

سیلف سائنڈ سرٹیفکیٹس ٹریفک کے رویے کو نمایاں طور پر بدل دیتے ہیں، جو ٹریفک کے تجزیے کے خلاف مزاحمت کرنے کے NaiveProxy کے ڈیزائن کے مقصد کو ناکام بنا دیتا ہے۔ اسی وجہ سے، اور مینٹیننس کے اخراجات کے باعث، `certificate_public_key_sha256` کی سپورٹ جاری رکھنے کی کوئی وجہ نہیں ہے، جسے سیلف سائنڈ سرٹیفکیٹس کے استعمال کو آسان بنانے کے لیے ڈیزائن کیا گیا تھا۔

#### 1.13.0-alpha.31

* NaiveProxy آؤٹ باؤنڈ کے لیے QUIC سپورٹ شامل کی گئی **1**
* NaiveProxy کے لیے QUIC کنجیشن کنٹرول آپشن شامل کیا گیا **2**
* اصلاحات اور بہتری

**1**:

NaiveProxy آؤٹ باؤنڈ اب QUIC کو سپورٹ کرتا ہے۔

[NaiveProxy آؤٹ باؤنڈ](/configuration/outbound/naive/#quic) دیکھیں۔

**2**:

NaiveProxy ان باؤنڈ اور آؤٹ باؤنڈ اب قابلِ ترتیب QUIC کنجیشن کنٹرول الگورتھمز کو سپورٹ کرتے ہیں، جن میں BBR اور BBRv2 شامل ہیں۔

[NaiveProxy ان باؤنڈ](/configuration/inbound/naive/#quic_congestion_control) اور [NaiveProxy آؤٹ باؤنڈ](/configuration/outbound/naive/#quic_congestion_control) دیکھیں۔

#### 1.13.0-alpha.30

* NaiveProxy آؤٹ باؤنڈ کے لیے ECH سپورٹ شامل کی گئی **1**
* `tls.ech.query_server_name` آپشن شامل کیا گیا **2**
* Windows پر NaiveProxy آؤٹ باؤنڈ کی اصلاح کی گئی **3**
* OpenAI Codex Multiplexer سروس شامل کی گئی **4**
* اصلاحات اور بہتری

**1**:

[NaiveProxy آؤٹ باؤنڈ](/configuration/outbound/naive/#tls) دیکھیں۔

**2**:

مزید تفصیل کے لیے [TLS](/configuration/shared/tls/#query_server_name) دیکھیں۔

**3**:

ہر Windows ریلیز میں اب `libcronet.dll` شامل ہے۔ اس بات کو یقینی بنائیں کہ یہ فائل `sing-box.exe` والی ہی ڈائریکٹری میں ہو یا `PATH` میں درج کسی ڈائریکٹری میں موجود ہو۔

**4**:

[OCM](/configuration/service/ocm) دیکھیں۔

#### 1.13.0-alpha.29

* NaiveProxy آؤٹ باؤنڈ کے لیے UDP اوور TCP کی سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[NaiveProxy آؤٹ باؤنڈ](/configuration/outbound/naive/#udp_over_tcp) دیکھیں۔

#### 1.13.0-alpha.28

* naiveproxy آؤٹ باؤنڈ شامل کیا گیا **1**
* ڈائل فیلڈز کے لیے `disable_tcp_keep_alive`، `tcp_keep_alive` اور `tcp_keep_alive_interval` آپشنز شامل کیے گئے **2**
* TCP کیپ الائیو کی ابتدائی مدت بطور ڈیفالٹ 10 منٹ سے کم کر کے 5 منٹ کر دی گئی
* quic-go کو v0.57.1 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

صرف Apple پلیٹ فارمز، Android، Windows اور کچھ Linux آرکیٹیکچرز پر دستیاب ہے۔

[NaiveProxy آؤٹ باؤنڈ](/configuration/outbound/naive/) دیکھیں۔

**2**:

[ڈائل فیلڈز](/configuration/shared/dial/#tcp_keep_alive) دیکھیں۔

* __غیر تکنیکی وجوہات کی بنا پر ہم فی الحال macOS کلائنٹ کا اسٹینڈ الون ورژن نوٹرائز نہیں کروا سکتے۔ چونکہ سسٹم ایکسٹینشنز کے کام کرنے کے لیے ڈیجیٹل دستخط ضروری ہیں، اس لیے ہمیں اس ورژن کی ریلیز عارضی طور پر روکنا پڑی ہے۔__

__ہم App Store ریلیز کے مسئلے کو حل کرنے اور ایک نیا اسٹینڈ الون ڈیسک ٹاپ کلائنٹ لانچ کرنے کا ارادہ رکھتے ہیں، لیکن اس وقت تک، صرف TestFlight پر موجود کلائنٹس ہی دستیاب ہوں گے (جب تک آپ کے پاس Apple Developer Program نہ ہو اور آپ سورس کوڈ سے خود کمپائل نہ کریں)۔__

#### 1.12.13

* naive ان باؤنڈ کی اصلاح کی گئی
* اصلاحات اور بہتری

__غیر تکنیکی وجوہات کی بنا پر ہم فی الحال macOS کلائنٹ کا اسٹینڈ الون ورژن نوٹرائز نہیں کروا سکتے۔ چونکہ سسٹم ایکسٹینشنز کے کام کرنے کے لیے ڈیجیٹل دستخط ضروری ہیں، اس لیے ہمیں اس ورژن کی ریلیز عارضی طور پر روکنا پڑی ہے۔__

__ہم App Store ریلیز کے مسئلے کو حل کرنے اور ایک نیا اسٹینڈ الون ڈیسک ٹاپ کلائنٹ لانچ کرنے کا ارادہ رکھتے ہیں، لیکن اس وقت تک، صرف TestFlight پر موجود کلائنٹس ہی دستیاب ہوں گے (جب تک آپ کے پاس Apple Developer Program نہ ہو اور آپ سورس کوڈ سے خود کمپائل نہ کریں)۔__

#### 1.12.12

* اصلاحات اور بہتری

#### 1.13.0-alpha.26

* quic-go کو v0.55.0 پر اپ ڈیٹ کیا گیا
* hysteria2 میں میموری لیک کی اصلاح کی گئی
* اصلاحات اور بہتری

#### 1.12.11

* اصلاحات اور بہتری

#### 1.13.0-alpha.24

* Claude Code Multiplexer سروس شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

CCM (Claude Code Multiplexer) سروس آپ کو حسبِ ضرورت ٹوکنز کے ذریعے اپنی مقامی Claude Code سبسکرپشن تک دور سے رسائی حاصل کرنے کی سہولت دیتی ہے، جس سے ریموٹ کلائنٹس پر OAuth تصدیق کی ضرورت ختم ہو جاتی ہے۔

[CCM](/configuration/service/ccm) دیکھیں۔

#### 1.13.0-alpha.23

* MPTCP کے ساتھ مطابقت کی اصلاح کی گئی **1**
* اصلاحات اور بہتری

**1**:

مطابقت کے مسائل کو حل کرنے کے لیے `auto_redirect` اب ڈیفالٹ طور پر MPTCP کنکشنز کو مسترد کر دیتا ہے، لیکن آپ نئے `exclude_mptcp` آپشن کے ذریعے اسے تبدیل کر کے sing-box کو بائی پاس کر سکتے ہیں۔

مزید تفصیل کے لیے [TUN](/configuration/inbound/tun/#exclude_mptcp) دیکھیں۔

#### 1.13.0-alpha.22

* uTLS کو v1.8.1 پر اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**:

یہ اپ ڈیٹ ایک سنگین مسئلے کو حل کرتی ہے جس کی وجہ سے نقلی Chrome فنگر پرنٹس کا پتہ لگایا جا سکتا تھا، دیکھیں <https://github.com/refraction-networking/utls/pull/375> ۔

#### 1.12.10

* uTLS کو v1.8.1 پر اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**:

یہ اپ ڈیٹ ایک سنگین مسئلے کو حل کرتی ہے جس کی وجہ سے نقلی Chrome فنگر پرنٹس کا پتہ لگایا جا سکتا تھا، دیکھیں <https://github.com/refraction-networking/utls/pull/375> ۔

#### 1.13.0-alpha.21

* کلائنٹ آپشنز میں غائب mTLS سپورٹ کی اصلاح کی گئی **1**
* اصلاحات اور بہتری

مزید تفصیل کے لیے [TLS](/configuration/shared/tls/) دیکھیں۔

#### 1.12.9

* اصلاحات اور بہتری

#### 1.13.0-alpha.16

* TLS آپشنز میں منحنیات کی ترجیحی ترتیب، پن کی گئی عوامی کلید کا SHA256 اور mTLS شامل کیے گئے **1**
* اصلاحات اور بہتری

مزید تفصیل کے لیے [TLS](/configuration/shared/tls/) دیکھیں۔

#### 1.13.0-alpha.15

* quic-go کو v0.54.0 پر اپ ڈیٹ کیا گیا
* gVisor کو v20250811 پر اپ ڈیٹ کیا گیا
* Tailscale کو v1.86.5 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.12.8

* اصلاحات اور بہتری

#### 1.13.0-alpha.11

* اصلاحات اور بہتری

#### 1.12.5

* اصلاحات اور بہتری

#### 1.13.0-alpha.10

* kTLS سپورٹ کو بہتر بنایا گیا **1**
* اصلاحات اور بہتری

**1**:

kTLS اب uTLS کے علاوہ دیگر کسٹم TLS نفاذ کے ساتھ بھی مطابقت رکھتا ہے۔

#### 1.12.4

* اصلاحات اور بہتری

#### 1.12.3

* اصلاحات اور بہتری

#### 1.12.2

* اصلاحات اور بہتری

#### 1.12.1

* اصلاحات اور بہتری

#### 1.12.0

* DNS سرورز کی ری فیکٹرنگ کی گئی **1**
* ڈومین ریزولور آپشنز شامل کیے گئے**2**
* روٹ آپشنز اور آؤٹ باؤنڈ TLS آپشنز میں TLS فریگمنٹ/ریکارڈ فریگمنٹ سپورٹ شامل کی گئی **3**
* سرٹیفکیٹ آپشنز شامل کیے گئے **4**
* Tailscale اینڈ پوائنٹ اور DNS سرور شامل کیا گیا **5**
* go1.22 کے لیے سپورٹ ختم کر دی گئی **6**
* AnyTLS پروٹوکول شامل کیا گیا **7**
* معیاری لائبریری میں موجود ECH کے نفاذ پر منتقل ہو گئے **8**
* NTP اسنفر شامل کیا گیا **9**
* ShadowTLS ان باؤنڈ کے لیے وائلڈ کارڈ SNI سپورٹ شامل کی گئی **10**
* `auto_redirect` کو بہتر بنایا گیا **11**
* لسنرز کے لیے کنٹرول آپشنز شامل کیے گئے **12**
* DERP سروس شامل کی گئی **13**
* Resolved سروس اور DNS سرور شامل کیا گیا **14**
* SSM API سروس شامل کی گئی **15**
* tun کے لیے لوپ بیک ایڈریس سپورٹ شامل کی گئی **16**
* Apple پلیٹ فارمز پر tun کی کارکردگی کو بہتر بنایا گیا **17**
* quic-go کو v0.52.0 پر اپ ڈیٹ کیا گیا
* gVisor کو 20250319.0 پر اپ ڈیٹ کیا گیا
* اسٹورز میں گرافیکل کلائنٹس کی حیثیت کو اپ ڈیٹ کیا گیا **18**

**1**:

بہتر کارکردگی اور اسکیل ایبلٹی کے لیے DNS سرورز کی ری فیکٹرنگ کی گئی ہے۔

[DNS سرور](/configuration/dns/server/) دیکھیں۔

منتقلی کے لیے [DNS سرور کے نئے فارمیٹس پر منتقلی](/migration/#نئے-dns-سرور-فارمیٹس-میں-منتقل-کریں-migrate-to-new-dns-server-formats) دیکھیں۔

پرانے فارمیٹس کے لیے مطابقت sing-box 1.14.0 میں ہٹا دی جائے گی۔

**2**:

لیگیسی `outbound` DNS اصول فرسودہ قرار دے دیے گئے ہیں اور ان کی جگہ نیا `domain_resolver` آپشن استعمال کیا جا سکتا ہے۔

[ڈائل فیلڈز](/configuration/shared/dial/#domain_resolver) اور [روٹ](/configuration/route/#default_domain_resolver) دیکھیں۔

منتقلی کے لیے [DNS اصولوں کی آؤٹ باؤنڈ شرائط کو ڈومین ریزولور پر منتقل کریں](/migration/#آؤٹ-باؤنڈ-dns-اصول-آئٹمز-کو-ڈومین-ریزالور-میں-منتقل-کریں-migrate-outbound-dns-rule-items-to-domain-resolver) دیکھیں۔

**3**:

[روٹ ایکشن](/configuration/route/rule_action/#tls_fragment) اور [TLS](/configuration/shared/tls/) دیکھیں۔

**4**:

نئے سرٹیفکیٹ آپشنز آپ کو قابلِ اعتماد X509 CA سرٹیفکیٹس کی ڈیفالٹ فہرست کا نظم کرنے کی اجازت دیتے ہیں۔

سسٹم سرٹیفکیٹ فہرست کے لیے، Go کی جانب سے Android کے قابلِ اعتماد سرٹیفکیٹس کو درست طریقے سے نہ پڑھنے کا مسئلہ حل کر دیا گیا۔

آپ اس کے بجائے Mozilla Included List بھی استعمال کر سکتے ہیں، یا خود قابلِ اعتماد سرٹیفکیٹس شامل کر سکتے ہیں۔

[سرٹیفکیٹ](/configuration/certificate/) دیکھیں۔

**5**:

[Tailscale](/configuration/endpoint/tailscale/) دیکھیں۔

**6**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.12.0 کو کمپائل کرنے کے لیے کم از کم Go 1.23 درکار ہے۔

Windows 7 صارفین کے لیے، لیگیسی بائنریز اب بھی Go 1.23 اور [MetaCubeX/go](https://github.com/MetaCubeX/go) کے پیچز کے ساتھ کمپائل ہوتی رہتی ہیں۔

**7**:

نیا AnyTLS پروٹوکول TLS پراکسی ٹریفک کی خصوصیات کو کم کرنے کا دعویٰ کرتا ہے اور ایک نئی ملٹی پلیکسنگ اسکیم کے ساتھ آتا ہے۔

[AnyTLS ان باؤنڈ](/configuration/inbound/anytls/) اور [AnyTLS آؤٹ باؤنڈ](/configuration/outbound/anytls/) دیکھیں۔

**8**:

مزید تفصیل کے لیے [TLS](/configuration/shared/tls) دیکھیں۔

بلڈ ٹیگ `with_ech` کی اب ضرورت نہیں رہی اور اسے ہٹا دیا گیا ہے۔

**9**:

[پروٹوکول اسنفنگ](/configuration/route/sniff/) دیکھیں۔

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) دیکھیں۔

**11**:

اب `auto_redirect` سے tun اور Docker برج نیٹ ورکس کے درمیان مطابقت کے مسائل حل ہو جاتے ہیں۔ [Tun](/configuration/inbound/tun/#auto_redirect) دیکھیں۔

**12**:

اب آپ لسن فیلڈز میں `bind_interface`، `routing_mark` اور `reuse_addr` سیٹ کر سکتے ہیں۔

[لسن فیلڈز](/configuration/shared/listen/) دیکھیں۔

**13**:

DERP سروس ایک Tailscale DERP سرور ہے، جو [derper](https://pkg.go.dev/tailscale.com/cmd/derper) سے مشابہ ہے۔

[DERP سروس](/configuration/service/derp/) دیکھیں۔

**14**:

Resolved سروس ایک نقلی systemd-resolved DBUS سروس ہے جو دوسرے پروگراموں (مثلاً NetworkManager) سے DNS ترتیبات حاصل کرنے اور DNS ریزولوشن فراہم کرنے کے لیے ہے۔

[Resolved سروس](/configuration/service/resolved/) اور [Resolved DNS سرور](/configuration/dns/server/resolved/) دیکھیں۔

**15**:

SSM API سروس Shadowsocks سرورز کے انتظام کے لیے ایک RESTful API سرور ہے۔

[SSM API سروس](/configuration/service/ssm-api/) دیکھیں۔

**16**:

TUN اب SideStore کا StosVPN نافذ کرتا ہے۔

[Tun](/configuration/inbound/tun/#loopback_address) دیکھیں۔

**17**:

ہم نے Apple پلیٹ فارمز پر tun ان باؤنڈ کی کارکردگی کو نمایاں طور پر بہتر بنایا ہے، خاص طور پر gVisor اسٹیک میں۔

درج ذیل ڈیٹا M4 MacBook pro پر [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) کا استعمال کرتے ہوئے ٹیسٹ کیا گیا تھا۔

| ورژن | اسٹیک | MTU | اپ لوڈ | ڈاؤن لوڈ |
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

ہمیں App Store اور Play Store پر اپنی sing-box ایپس کو اپ ڈیٹ کرنے میں مسلسل مسائل کا سامنا ہے۔ جب تک ہم ایپس کو دوبارہ لکھ کر جمع نہیں کرا دیتے، انہیں ناقابلِ بحالی تصور کیا جا رہا ہے۔ لہٰذا، اس ریلیز کے بعد، جب تک کوئی نئی معلومات نہ ہوں ہم اس نوٹس کو نہیں دہرائیں گے۔

### 1.11.15

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.32

* Apple پلیٹ فارمز پر tun کی کارکردگی کو بہتر بنایا گیا **1**
* اصلاحات اور بہتری

**1**:

ہم نے Apple پلیٹ فارمز پر tun ان باؤنڈ کی کارکردگی کو نمایاں طور پر بہتر بنایا ہے، خاص طور پر gVisor اسٹیک میں۔

### 1.11.14

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.24

* `tls_fragment` اور `tls_record_fragment` کو ایک ساتھ فعال کرنے کی اجازت دی گئی **1**
* TLS کلائنٹ کنفیگریشن کے لیے بھی فریگمنٹ آپشنز شامل کیے گئے **2**
* اصلاحات اور بہتری

**1**:

صرف ڈیبگنگ کے لیے، اگر ریکارڈ فریگمنٹیشن کام کرتی ہو تو اسے غیر فعال کرنے کی سفارش کی جاتی ہے۔

[روٹ ایکشن](/configuration/route/rule_action/#tls_fragment) دیکھیں۔

**2**:

مزید تفصیل کے لیے [TLS](/configuration/shared/tls/) دیکھیں۔

#### 1.12.0-beta.23

* tun کے لیے لوپ بیک ایڈریس سپورٹ شامل کی گئی **1**
* ssm-api کے لیے کیش سپورٹ شامل کی گئی **2**
* اصلاحات اور بہتری

**1**:

TUN اب SideStore کا StosVPN نافذ کرتا ہے۔

[Tun](/configuration/inbound/tun/#loopback_address) دیکھیں۔

**2**:

[SSM API سروس](/configuration/service/ssm-api/#cache_path) دیکھیں۔

#### 1.12.0-beta.21

* DERP سروس کے لیے غائب `home` آپشن کی اصلاح کی گئی **1**
* اصلاحات اور بہتری

**1**:

اب آپ منتخب کر سکتے ہیں کہ DERP ہوم پیج کیا دکھائے، بالکل derper کے `-home` فلیگ کی طرح۔

[DERP](/configuration/service/derp/#home) دیکھیں۔

### 1.11.13

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.17

* quic-go کو v0.52.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.12.0-beta.15

* DERP سروس شامل کی گئی **1**
* Resolved سروس اور DNS سرور شامل کیا گیا **2**
* SSM API سروس شامل کی گئی **3**
* اصلاحات اور بہتری

**1**:

DERP سروس ایک Tailscale DERP سرور ہے، جو [derper](https://pkg.go.dev/tailscale.com/cmd/derper) سے مشابہ ہے۔

[DERP سروس](/configuration/service/derp/) دیکھیں۔

**2**:

Resolved سروس ایک نقلی systemd-resolved DBUS سروس ہے جو دوسرے پروگراموں (مثلاً NetworkManager) سے DNS ترتیبات حاصل کرنے اور DNS ریزولوشن فراہم کرنے کے لیے ہے۔

[Resolved سروس](/configuration/service/resolved/) اور [Resolved DNS سرور](/configuration/dns/server/resolved/) دیکھیں۔

**3**:

SSM API سروس Shadowsocks سرورز کے انتظام کے لیے ایک RESTful API سرور ہے۔

[SSM API سروس](/configuration/service/ssm-api/) دیکھیں۔

### 1.11.11

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.13

* TLS ریکارڈ فریگمنٹ روٹ آپشنز شامل کیے گئے **1**
* Tailscale کے لیے غائب `accept_routes` آپشن شامل کیا گیا **2**
* اصلاحات اور بہتری

**1**:

[روٹ ایکشن](/configuration/route/rule_action/#tls_record_fragment) دیکھیں۔

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) دیکھیں۔

#### 1.12.0-beta.10

* لسنرز کے لیے کنٹرول آپشنز شامل کیے گئے **1**
* اصلاحات اور بہتری

**1**:

اب آپ لسن فیلڈز میں `bind_interface`، `routing_mark` اور `reuse_addr` سیٹ کر سکتے ہیں۔

[لسن فیلڈز](/configuration/shared/listen/) دیکھیں۔

### 1.11.10

* `block` آؤٹ باؤنڈ کی فرسودگی ختم کر دی گئی **1**
* اصلاحات اور بہتری

**1**:

چونکہ ہمارے پاس ابھی تک سلیکٹرز میں `block` آؤٹ باؤنڈ کے استعمال کا کوئی متبادل نہیں ہے، اس لیے ہم نے فیصلہ کیا کہ جب تک مستقبل میں کوئی متبادل دستیاب نہ ہو جائے، `block` آؤٹ باؤنڈ کی فرسودگی عارضی طور پر ختم کر دی جائے۔

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.9

* quic-go کو v0.51.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

### 1.11.9

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.5

* اصلاحات اور بہتری

### 1.11.8

* `auto_redirect` کو بہتر بنایا گیا **1**
* اصلاحات اور بہتری

**1**:

اب `auto_redirect` سے TUN اور Docker برج نیٹ ورکس کے درمیان مطابقت کے مسائل حل ہو جاتے ہیں۔ [Tun](/configuration/inbound/tun/#auto_redirect) دیکھیں۔

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.3

* اصلاحات اور بہتری

### 1.11.7

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-beta.1

* اصلاحات اور بہتری

**1**:

اب `auto_redirect` سے tun اور Docker برج نیٹ ورکس کے درمیان مطابقت کے مسائل حل ہو جاتے ہیں۔ [Tun](/configuration/inbound/tun/#auto_redirect) دیکھیں۔

### 1.11.6

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-alpha.19

* gVisor کو 20250319.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.12.0-alpha.18

* ShadowTLS ان باؤنڈ کے لیے وائلڈ کارڈ SNI سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) دیکھیں۔

#### 1.12.0-alpha.17

* NTP اسنفر شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

[پروٹوکول اسنفنگ](/configuration/route/sniff/) دیکھیں۔

#### 1.12.0-alpha.16

* `domain_resolver` کے رویے کو اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**:

جب صرف ایک DNS سرور کنفیگر کیا گیا ہو تو `route.default_domain_resolver` یا `outbound.domain_resolver` اب اختیاری ہے۔

[ڈائل فیلڈز](/configuration/shared/dial/#domain_resolver) دیکھیں۔

### 1.11.5

* اصلاحات اور بہتری

_ہم عارضی طور پر App Store پر sing-box ایپس کو اپ ڈیٹ کرنے سے قاصر ہیں کیونکہ جائزہ کار نے غلطی سے یہ سمجھا کہ ہم نے قواعد کی خلاف ورزی کی ہے (TestFlight صارفین متاثر نہیں ہوئے)۔_

#### 1.12.0-alpha.13

* `predefined` DNS سرور کو DNS اصول ایکشن میں منتقل کر دیا گیا **1**
* اصلاحات اور بہتری

**1**:

[DNS اصول کا ایکشن](/configuration/dns/rule_action/#predefined) دیکھیں۔

### 1.11.4

* اصلاحات اور بہتری

#### 1.12.0-alpha.11

* اصلاحات اور بہتری

#### 1.12.0-alpha.10

* AnyTLS پروٹوکول شامل کیا گیا **1**
* `resolve` روٹ ایکشن کو بہتر بنایا گیا **2**
* معیاری لائبریری میں موجود ECH کے نفاذ پر منتقل ہو گئے **3**
* اصلاحات اور بہتری

**1**:

نیا AnyTLS پروٹوکول TLS پراکسی ٹریفک کی خصوصیات کو کم کرنے کا دعویٰ کرتا ہے اور ایک نئی ملٹی پلیکسنگ اسکیم کے ساتھ آتا ہے۔

[AnyTLS ان باؤنڈ](/configuration/inbound/anytls/) اور [AnyTLS آؤٹ باؤنڈ](/configuration/outbound/anytls/) دیکھیں۔

**2**:

اب روٹ ایکشن `resolve` میں بھی DNS روٹ ایکشنز کی طرح `disable_cache` اور دیگر آپشنز استعمال کیے جا سکتے ہیں۔ [روٹ ایکشن](/configuration/route/rule_action) دیکھیں۔

**3**:

مزید تفصیل کے لیے [TLS](/configuration/shared/tls) دیکھیں۔

بلڈ ٹیگ `with_ech` کی اب ضرورت نہیں رہی اور اسے ہٹا دیا گیا ہے۔

#### 1.12.0-alpha.7

* Tailscale DNS سرور شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

[Tailscale](/configuration/dns/server/tailscale/) دیکھیں۔

#### 1.12.0-alpha.6

* Tailscale اینڈ پوائنٹ شامل کیا گیا **1**
* go1.22 کے لیے سپورٹ ختم کر دی گئی **2**
* اصلاحات اور بہتری

**1**:

[Tailscale](/configuration/endpoint/tailscale/) دیکھیں۔

**2**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.12.0 کو کمپائل کرنے کے لیے کم از کم Go 1.23 درکار ہے۔

Windows 7 صارفین کے لیے، لیگیسی بائنریز اب بھی Go 1.23 اور [MetaCubeX/go](https://github.com/MetaCubeX/go) کے پیچز کے ساتھ کمپائل ہوتی رہتی ہیں۔

### 1.11.3

* اصلاحات اور بہتری

_یہ ورژن 1.11.2 کی جگہ لیتا ہے کیونکہ مسلسل انضمام کے عمل میں خرابی کی وجہ سے غلط بائنریز جاری ہو گئی تھیں۔_

#### 1.12.0-alpha.5

* اصلاحات اور بہتری

### 1.11.1

* اصلاحات اور بہتری

#### 1.12.0-alpha.2

* quic-go کو v0.49.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.12.0-alpha.1

* DNS سرورز کی ری فیکٹرنگ کی گئی **1**
* ڈومین ریزولور آپشنز شامل کیے گئے**2**
* TLS فریگمنٹ کے لیے روٹ آپشنز شامل کیے گئے **3**
* سرٹیفکیٹ آپشنز شامل کیے گئے **4**

**1**:

بہتر کارکردگی اور اسکیل ایبلٹی کے لیے DNS سرورز کی ری فیکٹرنگ کی گئی ہے۔

[DNS سرور](/configuration/dns/server/) دیکھیں۔

منتقلی کے لیے [DNS سرور کے نئے فارمیٹس پر منتقلی](/migration/#نئے-dns-سرور-فارمیٹس-میں-منتقل-کریں-migrate-to-new-dns-server-formats) دیکھیں۔

پرانے فارمیٹس کے لیے مطابقت sing-box 1.14.0 میں ہٹا دی جائے گی۔

**2**:

لیگیسی `outbound` DNS اصول فرسودہ قرار دے دیے گئے ہیں اور ان کی جگہ نیا `domain_resolver` آپشن استعمال کیا جا سکتا ہے۔

[ڈائل فیلڈز](/configuration/shared/dial/#domain_resolver) اور [روٹ](/configuration/route/#default_domain_resolver) دیکھیں۔

منتقلی کے لیے [DNS اصولوں کی آؤٹ باؤنڈ شرائط کو ڈومین ریزولور پر منتقل کریں](/migration/#آؤٹ-باؤنڈ-dns-اصول-آئٹمز-کو-ڈومین-ریزالور-میں-منتقل-کریں-migrate-outbound-dns-rule-items-to-domain-resolver) دیکھیں۔

**3**:

TLS فریگمنٹ کے نئے روٹ آپشنز کی مدد سے آپ فائر وال کو بائی پاس کرنے کے لیے TLS ہینڈ شیک کو حصوں میں تقسیم کر سکتے ہیں۔

یہ فیچر صرف ان سادہ فائر والز کو بائی پاس کرنے کے لیے ہے جو **سادہ متن کی بنیاد پر پیکٹوں کی مماثلت جانچتی ہیں**۔ اسے حقیقی سینسرشپ سے بچنے کے لیے استعمال نہیں کرنا چاہیے۔

اس فیچر کی تیاری میں رفتار کو ترجیح نہیں دی گئی، اس لیے اسے تمام کنکشنز پر لاگو کرنے کے بجائے صرف ان سرور ناموں کے لیے استعمال کریں جن کے بارے میں معلوم ہے کہ وہ بلاک ہیں۔

[روٹ ایکشن](/configuration/route/rule_action/#tls_fragment) دیکھیں۔

**4**:

نئے سرٹیفکیٹ آپشنز آپ کو قابلِ اعتماد X509 CA سرٹیفکیٹس کی ڈیفالٹ فہرست کا نظم کرنے کی اجازت دیتے ہیں۔

سسٹم سرٹیفکیٹ فہرست کے لیے، Go کی جانب سے Android کے قابلِ اعتماد سرٹیفکیٹس کو درست طریقے سے نہ پڑھنے کا مسئلہ حل کر دیا گیا۔

آپ اس کے بجائے Mozilla Included List بھی استعمال کر سکتے ہیں، یا خود قابلِ اعتماد سرٹیفکیٹس شامل کر سکتے ہیں۔

[سرٹیفکیٹ](/configuration/certificate/) دیکھیں۔

### 1.11.0

1.10 کے بعد سے اہم تبدیلیاں:

* اصولوں کے لیے ایکشنز متعارف کرائے گئے **1**
* tun کی مطابقت بہتر بنائی گئی **3**
* روٹ آپشنز کو روٹ ایکشنز میں ضم کر دیا گیا **4**
* `network_type`، `network_is_expensive` اور `network_is_constrainted` اصول آئٹمز شامل کیے گئے **5**
* متعدد نیٹ ورکس پر ڈائل کرنے کی سہولت شامل کی گئی **6**
* DNS کے لیے `cache_capacity` آپشن شامل کیا گیا **7**
* `override_address` اور `override_port` روٹ آپشنز شامل کیے گئے **8**
* WireGuard آؤٹ باؤنڈ کو اینڈ پوائنٹ میں اپ گریڈ کیا گیا **9**
* WireGuard کے لیے UDP GSO سپورٹ شامل کی گئی
* GSO اب حالات کے مطابق خود کو ڈھال لیتا ہے **10**
* UDP ٹائم آؤٹ کے لیے روٹ آپشن شامل کیا گیا **11**
* Hysteria2 کے لیے بھیس بدلنے کے مزید آپشنز شامل کیے گئے **12**
* `rule-set merge` کمانڈ شامل کی گئی
* Hysteria2 کے لیے پورٹ ہاپنگ کی سپورٹ شامل کی گئی **13**
* Hysteria2 میں `ignore_client_bandwidth` کا طرزِ عمل تبدیل کیا گیا **14**

**1**:

اصولوں کے نئے ایکشنز پرانی ان باؤنڈ فیلڈز اور خصوصی آؤٹ باؤنڈ فیلڈز کی جگہ لیتے ہیں۔ انہیں پری میچنگ **2** کے لیے بھی استعمال کیا جا سکتا ہے۔

[اصول](/configuration/route/rule/)، [اصول کا ایکشن](/configuration/route/rule_action/)، [DNS اصول](/configuration/dns/rule/) اور [DNS اصول کا ایکشن](/configuration/dns/rule_action/) دیکھیں۔

منتقلی کے لیے [پرانے خصوصی آؤٹ باؤنڈز کو اصولوں کے ایکشنز پر منتقل کریں](/migration/#پرانے-خصوصی-آؤٹ-باؤنڈز-کو-اصول-ایکشنز-میں-منتقل-کریں-migrate-legacy-special-outbounds-to-rule-actions)، [پرانی ان باؤنڈ فیلڈز کو اصولوں کے ایکشنز پر منتقل کریں](/migration/#پرانے-ان-باؤنڈ-فیلڈز-کو-اصول-ایکشنز-میں-منتقل-کریں-migrate-legacy-inbound-fields-to-rule-actions) اور [پرانے DNS روٹ آپشنز کو اصولوں کے ایکشنز پر منتقل کریں](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) دیکھیں۔

**2**:

یہ Surge کی پری میچنگ سے ملتا جلتا ہے۔

خاص طور پر، tun کی مطابقت بہتر بنانے کے لیے اصولوں کے نئے ایکشنز کی مدد سے آپ کنکشن قائم ہونے سے پہلے ہی TCP کنکشنز کے لیے TCP RST اور UDP پیکٹوں کے لیے ICMP پورٹ ناقابلِ رسائی کا پیغام بھیج کر کنکشن مسترد کر سکتے ہیں۔

[اصول کا ایکشن](/configuration/route/rule_action/) دیکھیں۔

**3**:

جب `gvisor` tun اسٹیک فعال ہو تو روٹنگ سے درخواست کی منظوری کے باوجود اگر آؤٹ باؤنڈ کنکشن قائم نہ ہو سکے تو آنے والا کنکشن قائم کرنے کی ضرورت نہیں ہوتی اور جواب میں TCP RST بھیجا جاتا ہے۔

**4**:

DNS روٹ ایکشنز میں روٹ آپشنز کو اب فرسودہ نہیں سمجھا جائے گا۔ [DNS روٹ ایکشن](/configuration/dns/rule_action/) دیکھیں۔

اب روٹ ایکشن میں `udp_disable_domain_unmapping` اور `udp_connect` بھی کنفیگر کیے جا سکتے ہیں۔ [روٹ ایکشن](/configuration/route/rule_action/) دیکھیں۔

**5**:

گرافیکل کلائنٹس میں روٹنگ کے اصولوں کی نئی شرائط کے ذریعے آپ نیٹ ورک کی قسم (Wi-Fi، سیلولر وغیرہ)، نیٹ ورک کے مہنگا ہونے اور کم ڈیٹا موڈ کے فعال ہونے کی بنیاد پر مماثلت جانچ سکتے ہیں۔

[روٹ اصول](/configuration/route/rule/)، [DNS روٹ اصول](/configuration/dns/rule/) اور [ہیڈلیس اصول](/configuration/rule-set/headless-rule/) دیکھیں۔

**6**:

یہ Surge کی حکمتِ عملی سے ملتا جلتا ہے۔

نئے آپشنز کی مدد سے آپ متعدد نیٹ ورک انٹرفیس کے ذریعے کنکشن قائم کر سکتے ہیں، کسی ایک قسم کے انٹرفیس کو ترجیح دے سکتے ہیں یا صرف وہی استعمال کر سکتے ہیں اور دوسرے انٹرفیس پر منتقل ہونے کے لیے ٹائم آؤٹ مقرر کر سکتے ہیں۔

[ڈائل فیلڈز](/configuration/shared/dial/#network_strategy)، [اصول کا ایکشن](/configuration/route/rule_action/#network_strategy) اور [روٹ](/configuration/route/#default_network_strategy) دیکھیں۔

**7**:

[DNS](/configuration/dns/#cache_capacity) دیکھیں۔

**8**:

[اصول کا ایکشن](/configuration/route/rule_action/#override_address) اور [منزل کی تبدیلی کی فیلڈز کو روٹ آپشنز پر منتقل کریں](/migration/#منزل-اوور-رائیڈ-فیلڈز-کو-روٹ-اختیارات-میں-منتقل-کریں-migrate-destination-override-fields-to-route-options) دیکھیں۔

**9**:

نئے WireGuard اینڈ پوائنٹ میں ان باؤنڈ اور آؤٹ باؤنڈ دونوں کی صلاحیتیں یکجا ہیں۔ پرانا آؤٹ باؤنڈ sing-box 1.13.0 میں ہٹا دیا جائے گا۔

[اینڈ پوائنٹ](/configuration/endpoint/)، [WireGuard اینڈ پوائنٹ](/configuration/endpoint/wireguard/) اور [WireGuard آؤٹ باؤنڈ فیلڈز کو روٹ آپشنز پر منتقل کریں](/migration/#wireguard-آؤٹ-باؤنڈ-کو-اینڈ-پوائنٹ-میں-منتقل-کریں-migrate-wireguard-outbound-to-endpoint) دیکھیں۔

**10**:

WireGuard آؤٹ باؤنڈ اور اینڈ پوائنٹ کے لیے GSO دستیاب ہونے پر خود بخود فعال ہو جائے گا۔ [WireGuard آؤٹ باؤنڈ](/configuration/outbound/wireguard/#gso) دیکھیں۔

TUN سے GSO ہٹا دیا گیا ہے۔ [فرسودہ خصوصیات](/deprecated/#tun-میں-gso-اختیار-gso-option-in-tun) دیکھیں۔

**11**:

[اصول کا ایکشن](/configuration/route/rule_action/#udp_timeout) دیکھیں۔

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) دیکھیں۔

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) دیکھیں۔

**14**:

جب `up_mbps` اور `down_mbps` سیٹ ہوں تو `ignore_client_bandwidth` اب کلائنٹس کو BBR CC استعمال کرنے سے روکتا ہے۔

### 1.10.7

* اصلاحات اور بہتری

#### 1.11.0-beta.20

* Hysteria2 میں `ignore_client_bandwidth` کا طرزِ عمل تبدیل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

جب `up_mbps` اور `down_mbps` سیٹ ہوں تو `ignore_client_bandwidth` اب کلائنٹس کو BBR CC استعمال کرنے سے روکتا ہے۔

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) دیکھیں۔

#### 1.11.0-beta.17

* Hysteria2 کے لیے پورٹ ہاپنگ کی سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) دیکھیں۔

#### 1.11.0-beta.14

* روٹس میں شامل یا خارج کیے جانے والے ایڈریس سیٹ شامل کرنے کی سہولت دی گئی **1**
* اصلاحات اور بہتری

**1**:

جب `auto_redirect` فعال نہ ہو تو `route[_exclude]_address_set` کو براہِ راست tun روٹس میں شامل کیا جاتا ہے (یہ `route[_exclude]_address` کے برابر ہے)۔

خیال رہے کہ Android کی VpnService بڑی تعداد میں روٹس نہیں سنبھال سکتی (DeadSystemException)، اس لیے یہ سہولت **Android کے گرافیکل کلائنٹ پر کام نہیں کرتی**۔ البتہ یہ تمام کمانڈ لائن کلائنٹس اور Apple پلیٹ فارمز پر ٹھیک کام کرتی ہے۔

[route_address_set](/configuration/inbound/tun/#route_address_set) اور [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) دیکھیں۔

#### 1.11.0-beta.12

* `rule-set merge` کمانڈ شامل کی گئی
* اصلاحات اور بہتری

#### 1.11.0-beta.3

* Hysteria2 کے لیے بھیس بدلنے کے مزید آپشنز شامل کیے گئے **1**
* اصلاحات اور بہتری

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) دیکھیں۔

#### 1.11.0-alpha.25

* quic-go کو v0.48.2 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.11.0-alpha.22

* UDP ٹائم آؤٹ کے لیے روٹ آپشن شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

[اصول کا ایکشن](/configuration/route/rule_action/#udp_timeout) دیکھیں۔

#### 1.11.0-alpha.20

* WireGuard کے لیے UDP GSO سپورٹ شامل کی گئی
* GSO اب حالات کے مطابق خود کو ڈھال لیتا ہے **1**

**1**:

WireGuard آؤٹ باؤنڈ اور اینڈ پوائنٹ کے لیے GSO دستیاب ہونے پر خود بخود فعال ہو جائے گا۔ [WireGuard آؤٹ باؤنڈ](/configuration/outbound/wireguard/#gso) دیکھیں۔

TUN سے GSO ہٹا دیا گیا ہے۔ [فرسودہ خصوصیات](/deprecated/#tun-میں-gso-اختیار-gso-option-in-tun) دیکھیں۔

#### 1.11.0-alpha.19

* WireGuard آؤٹ باؤنڈ کو اینڈ پوائنٹ میں اپ گریڈ کیا گیا **1**
* اصلاحات اور بہتری

**1**:

نئے WireGuard اینڈ پوائنٹ میں ان باؤنڈ اور آؤٹ باؤنڈ دونوں کی صلاحیتیں یکجا ہیں۔ پرانا آؤٹ باؤنڈ sing-box 1.13.0 میں ہٹا دیا جائے گا۔

[اینڈ پوائنٹ](/configuration/endpoint/)، [WireGuard اینڈ پوائنٹ](/configuration/endpoint/wireguard/) اور [WireGuard آؤٹ باؤنڈ فیلڈز کو روٹ آپشنز پر منتقل کریں](/migration/#wireguard-آؤٹ-باؤنڈ-کو-اینڈ-پوائنٹ-میں-منتقل-کریں-migrate-wireguard-outbound-to-endpoint) دیکھیں۔

### 1.10.2

* فرسودہ خصوصیات کے لیے انتباہات شامل کیے گئے
* HTTP/mixed ان باؤنڈز میں WebSocket کنکشنز کو پراکسی کے ذریعے بھیجنے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.11.0-alpha.18

* اصلاحات اور بہتری

#### 1.11.0-alpha.16

* DNS کے لیے `cache_capacity` آپشن شامل کیا گیا **1**
* `override_address` اور `override_port` روٹ آپشنز شامل کیے گئے **2**
* اصلاحات اور بہتری

**1**:

[DNS](/configuration/dns/#cache_capacity) دیکھیں۔

**2**:

[اصول کا ایکشن](/configuration/route/rule_action/#override_address) اور [منزل کی تبدیلی کی فیلڈز کو روٹ آپشنز پر منتقل کریں](/migration/#منزل-اوور-رائیڈ-فیلڈز-کو-روٹ-اختیارات-میں-منتقل-کریں-migrate-destination-override-fields-to-route-options) دیکھیں۔

#### 1.11.0-alpha.15

* متعدد نیٹ ورکس پر ڈائل کرنے کی سہولت بہتر بنائی گئی **1**
* اصلاحات اور بہتری

**1**:

نئے آپشنز کی مدد سے آپ اپنی ضرورت کے مطابق نیٹ ورک کی حکمتِ عملی ترتیب دے سکتے ہیں۔

[ڈائل فیلڈز](/configuration/shared/dial/#network_strategy)، [اصول کا ایکشن](/configuration/route/rule_action/#network_strategy) اور [روٹ](/configuration/route/#default_network_strategy) دیکھیں۔

#### 1.11.0-alpha.14

* متعدد نیٹ ورکس پر ڈائل کرنے کی سہولت شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

یہ Surge کی حکمتِ عملی سے ملتا جلتا ہے۔

نئے آپشنز کی مدد سے آپ متعدد نیٹ ورک انٹرفیس کے ذریعے کنکشن قائم کر سکتے ہیں، کسی ایک قسم کے انٹرفیس کو ترجیح دے سکتے ہیں یا صرف وہی استعمال کر سکتے ہیں اور دوسرے انٹرفیس پر منتقل ہونے کے لیے ٹائم آؤٹ مقرر کر سکتے ہیں۔

[ڈائل فیلڈز](/configuration/shared/dial/#network_strategy)، [اصول کا ایکشن](/configuration/route/rule_action/#network_strategy) اور [روٹ](/configuration/route/#default_network_strategy) دیکھیں۔

#### 1.11.0-alpha.13

* اصلاحات اور بہتری

#### 1.11.0-alpha.12

* روٹ آپشنز کو روٹ ایکشنز میں ضم کر دیا گیا **1**
* `network_type`، `network_is_expensive` اور `network_is_constrainted` اصول آئٹمز شامل کیے گئے **2**
* اصلاحات اور بہتری

**1**:

DNS روٹ ایکشنز میں روٹ آپشنز کو اب فرسودہ نہیں سمجھا جائے گا۔ [DNS روٹ ایکشن](/configuration/dns/rule_action/) دیکھیں۔

اب روٹ ایکشن میں `udp_disable_domain_unmapping` اور `udp_connect` بھی کنفیگر کیے جا سکتے ہیں۔ [روٹ ایکشن](/configuration/route/rule_action/) دیکھیں۔

**2**:

گرافیکل کلائنٹس میں روٹنگ کے اصولوں کی نئی شرائط کے ذریعے آپ نیٹ ورک کی قسم (Wi-Fi، سیلولر وغیرہ)، نیٹ ورک کے مہنگا ہونے اور کم ڈیٹا موڈ کے فعال ہونے کی بنیاد پر مماثلت جانچ سکتے ہیں۔

[روٹ اصول](/configuration/route/rule/)، [DNS روٹ اصول](/configuration/dns/rule/) اور [ہیڈلیس اصول](/configuration/rule-set/headless-rule/) دیکھیں۔

#### 1.11.0-alpha.9

* tun کی مطابقت بہتر بنائی گئی **1**
* اصلاحات اور بہتری

**1**:

جب `gvisor` tun اسٹیک فعال ہو تو روٹنگ سے درخواست کی منظوری کے باوجود اگر آؤٹ باؤنڈ کنکشن قائم نہ ہو سکے تو آنے والا کنکشن قائم کرنے کی ضرورت نہیں ہوتی اور جواب میں TCP RST بھیجا جاتا ہے۔

#### 1.11.0-alpha.7

* اصولوں کے لیے ایکشنز متعارف کرائے گئے **1**

**1**:

اصولوں کے نئے ایکشنز پرانی ان باؤنڈ فیلڈز اور خصوصی آؤٹ باؤنڈ فیلڈز کی جگہ لیتے ہیں۔ انہیں پری میچنگ **2** کے لیے بھی استعمال کیا جا سکتا ہے۔

[اصول](/configuration/route/rule/)، [اصول کا ایکشن](/configuration/route/rule_action/)، [DNS اصول](/configuration/dns/rule/) اور [DNS اصول کا ایکشن](/configuration/dns/rule_action/) دیکھیں۔

منتقلی کے لیے [پرانے خصوصی آؤٹ باؤنڈز کو اصولوں کے ایکشنز پر منتقل کریں](/migration/#پرانے-خصوصی-آؤٹ-باؤنڈز-کو-اصول-ایکشنز-میں-منتقل-کریں-migrate-legacy-special-outbounds-to-rule-actions)، [پرانی ان باؤنڈ فیلڈز کو اصولوں کے ایکشنز پر منتقل کریں](/migration/#پرانے-ان-باؤنڈ-فیلڈز-کو-اصول-ایکشنز-میں-منتقل-کریں-migrate-legacy-inbound-fields-to-rule-actions) اور [پرانے DNS روٹ آپشنز کو اصولوں کے ایکشنز پر منتقل کریں](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) دیکھیں۔

**2**:

یہ Surge کی پری میچنگ سے ملتا جلتا ہے۔

خاص طور پر، tun کی مطابقت بہتر بنانے کے لیے اصولوں کے نئے ایکشنز کی مدد سے آپ کنکشن قائم ہونے سے پہلے ہی TCP کنکشنز کے لیے TCP RST اور UDP پیکٹوں کے لیے ICMP پورٹ ناقابلِ رسائی کا پیغام بھیج کر کنکشن مسترد کر سکتے ہیں۔

[اصول کا ایکشن](/configuration/route/rule_action/) دیکھیں۔

#### 1.11.0-alpha.6

* quic-go کو v0.48.1 پر اپ ڈیٹ کیا گیا
* tun کے لیے گیٹ وے درست طریقے سے سیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.11.0-alpha.2

* فرسودہ خصوصیات کے استعمال پر انتباہات شامل کیے گئے
* اصلاحات اور بہتری

#### 1.11.0-alpha.1

* quic-go کو v0.48.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

### 1.10.1

* اصلاحات اور بہتری

### 1.10.0

1.9 کے بعد سے اہم تبدیلیاں:

* خودکار ری ڈائریکٹ متعارف کرایا گیا **1**
* AdGuard DNS Filter کی سپورٹ شامل کی گئی **2**
* TUN کی ایڈریس فیلڈز کو یکجا کر دیا گیا **3**
* `auto-route` اور `auto-redirect` کے لیے حسبِ ضرورت ترتیبات شامل کی گئیں **4**
* go1.18 اور go1.19 کی سپورٹ ختم کر دی گئی **5**
* JSON کنفیگریشن میں آخری آئٹم کے بعد کوما لگانے کی سہولت شامل کی گئی
* اسنیفرز کو بہتر بنایا گیا **6**
* رول سیٹ کی نئی قسم `inline` شامل کی گئی **7**
* Clash API تک رسائی کنٹرول کرنے کے آپشنز شامل کیے گئے **8**
* DNS ایڈریس فلٹر کے اصول میں `rule_set_ip_cidr_accept_empty` کی شرط شامل کی گئی **9**
* مقامی رول سیٹ کو خود بخود دوبارہ لوڈ کرنے کی سہولت شامل کی گئی
* fsnotify کے استعمال کا طریقہ اپ ڈیٹ کیا گیا **10**
* `rule-set match` کمانڈ کے لیے IP ایڈریس کی سپورٹ شامل کی گئی
* `rule-set decompile` کمانڈ شامل کی گئی
* اصول میں `process_path_regex` کی شرط شامل کی گئی
* uTLS کو v1.6.7 پر اپ ڈیٹ کیا گیا **11**
* رول سیٹس میں میموری کا استعمال بہتر بنایا گیا **12**

**1**:

خودکار ری ڈائریکٹ کے نئے فیچر کی مدد سے TUN پراکسی کی کارکردگی بہتر بنانے کے لیے کنکشنز کی ری ڈائریکشن خود بخود کنفیگر کر سکتا ہے۔

خودکار ری ڈائریکٹ فعال ہونے پر روٹ ایڈریس سیٹ کے نئے آپشنز کی مدد سے آپ مخصوص رول سیٹ سے منزل کے IP CIDR اصول خود بخود فائر وال میں شامل کر سکتے ہیں۔

بہتر کارکردگی کے لیے متعین یا غیر متعین منزلوں کی ٹریفک sing-box کے روٹس سے گزرے بغیر جائے گی (مثلاً راؤٹر پر براہِ راست ٹریفک کی ہارڈویئر آف لوڈنگ برقرار رہے گی)۔

مزید تفصیل کے لیے [TUN](/configuration/inbound/tun) دیکھیں۔

**2**:

نئے فیچر کی مدد سے آپ AdGuard Home کے بغیر sing-box میں AdGuard DNS Filter کی فہرستیں استعمال کر سکتے ہیں۔

[AdGuard DNS Filter](/configuration/rule-set/adguard/) دیکھیں۔

**3**:

[منتقلی](/migration/#tun-ایڈریس-فیلڈز-ضم-کر-دیے-گئے-ہیں-tun-address-fields-are-merged) دیکھیں۔

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)، [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)، [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) اور [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) دیکھیں۔

**5**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.10.0 کو کمپائل کرنے کے لیے کم از کم Go 1.20 درکار ہے۔

**6**:

BitTorrent، DTLS، RDP اور SSH کے لیے اسنیفرز شامل کیے گئے ہیں۔

QUIC اسنیفر اب Chromium کی درخواستوں سے سرور کا نام درست طور پر نکال سکتا ہے اور عام QUIC کلائنٹس کی شناخت کر سکتا ہے۔ ان میں Chromium، Safari، Firefox اور quic-go (بشمول Chrome کے بھیس میں uquic) شامل ہیں۔

**7**:

[رول سیٹ](/configuration/rule-set/) کی نئی قسم inline اب ڈیفالٹ قسم بھی ہے۔ اس کی مدد سے آپ رول سیٹ کی فائل بنائے بغیر براہِ راست ہیڈلیس اصول لکھ سکتے ہیں۔

**8**:

رسائی کنٹرول کرنے کے نئے آپشنز کی مدد سے آپ اپنے مقامی نیٹ ورک پر Clash ڈیش بورڈز کو Clash API تک رسائی دے سکتے ہیں۔ آپ سب کو رسائی دینے کے بجائے خود یہ بھی طے کر سکتے ہیں کہ کون سی ویب سائٹس API تک رسائی حاصل کر سکیں گی۔

[Clash API](/configuration/experimental/clash-api/) دیکھیں۔

**9**:

[DNS اصول](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) دیکھیں۔

**10**:

sing-box اب fsnotify کو درست طور پر استعمال کرتا ہے۔ اگر مطلوبہ فائل حذف کر دی جائے یا نام بدل کر دوبارہ بنائی جائے (مثلاً `mv` کے ذریعے) تو بھی اس کی نگرانی جاری رہے گی۔

اس کا اطلاق دوبارہ لوڈ کرنے کی سہولت دینے والے تمام پاتھ آپشنز پر ہوتا ہے، جن میں `tls.certificate_path`، `tls.key_path`، `tls.ech.key_path` اور `rule_set.path` شامل ہیں۔

**11**:

Chrome کے کچھ پرانے فنگر پرنٹس ہٹا دیے گئے ہیں۔ ان کی جگہ chrome استعمال ہو گا۔ [utls](/configuration/shared/tls#utls) دیکھیں۔

**12**:

[سورس فارمیٹ](/configuration/rule-set/source-format/#version) دیکھیں۔

### 1.9.7

* اصلاحات اور بہتری

#### 1.10.0-beta.11

* uTLS کو v1.6.7 پر اپ ڈیٹ کیا گیا **1**

**1**:

Chrome کے کچھ پرانے فنگر پرنٹس ہٹا دیے گئے ہیں۔ ان کی جگہ chrome استعمال ہو گا۔ [utls](/configuration/shared/tls#utls) دیکھیں۔

#### 1.10.0-beta.10

* اصول میں `process_path_regex` کی شرط شامل کی گئی
* اصلاحات اور بہتری

_macOS کے لیے sing-box کے اسٹینڈ الون ورژن (>=1.9.5/<1.10.0-beta.11) اب کوئی خرابی ظاہر کیے بغیر شروع ہونے میں ناکام ہو جاتے ہیں۔ انہیں شروع کرنے کے لیے سسٹم ایکسٹینشن کو خود **Full Disk Access** کی اجازت دینا ضروری ہے۔ غالباً اس کی وجہ Apple کی سیکیورٹی پالیسی میں تبدیلی ہے۔ آئندہ ورژن میں ہم صارفین کو اس بارے میں آگاہ کریں گے۔_

### 1.9.6

* اصلاحات اور بہتری

### 1.9.5

* quic-go کو v0.47.0 پر اپ ڈیٹ کیا گیا
* ڈائریکٹ ڈائلر میں ڈومین ریزولو نہ ہونے کا مسئلہ حل کیا گیا
* خالی DNS کیش ملنے پر خرابی واپس نہ ہونے کا مسئلہ حل کیا گیا
* go1.23 کے ساتھ بلڈ کا مسئلہ حل کیا گیا
* اسٹریم اسنیفر کی خرابی دور کی گئی
* clash-api میں غلط ری ڈائریکٹ کا مسئلہ حل کیا گیا
* WireGuard کے ایونٹ چینل کا لیک درست کیا گیا
* کیش شدہ کنکشن کی وجہ سے ڈیٹا پڑھنے کی مقررہ آخری مہلت نظر انداز ہونے کا مسئلہ حل کیا گیا
* Windows میں منقطع انٹرفیس کے بطور ڈیفالٹ منتخب ہونے کا مسئلہ حل کیا گیا
* Apple پلیٹ فارمز کے کلائنٹس کے بنڈل شناخت کنندگان اپ ڈیٹ کیے گئے **1**

**1**:

[منتقلی](/migration/#apple-پلیٹ-فارم-کلائنٹس-میں-bundle-identifier-اپ-ڈیٹس-bundle-identifier-updates-in-apple-platform-clients) دیکھیں۔

ہم اب بھی تمام sing-box ایپس کو App Store پر واپس لانے پر کام کر رہے ہیں۔ یہ عمل ایک ہفتے کے اندر مکمل ہو جانا چاہیے (SFI پہلے ہی App Store پر اور باقی ایپس TestFlight پر دستیاب ہیں)۔

#### 1.10.0-beta.8

* اصلاحات اور بہتری

_ایک انٹرنیٹ صارف کی مدد سے ہم sing-box ایپس کو App Store پر واپس لا رہے ہیں۔ یہ عمل ایک ماہ کے اندر مکمل ہو جانا چاہیے (TestFlight پہلے ہی دستیاب ہے)۔_

#### 1.10.0-beta.7

* quic-go کو v0.47.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.10.0-beta.6

* RDP اسنیفر شامل کیا گیا
* اصلاحات اور بہتری

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) کے لیے PNA سپورٹ شامل کی گئی
* اصلاحات اور بہتری

#### 1.10.0-beta.3

* SSH اسنیفر شامل کیا گیا
* اصلاحات اور بہتری

#### 1.10.0-beta.2

* go1.23 کے ساتھ بلڈ کیا گیا
* اصلاحات اور بہتری

### 1.9.4

* quic-go کو v0.46.0 پر اپ ڈیٹ کیا گیا
* Hysteria2 کا BBR کنجیشن کنٹرول اپ ڈیٹ کیا گیا
* ڈومین کی حکمتِ عملی کے مطابق HTTPS کی ipv4hint/ipv6hint اقدار فلٹر کی گئیں
* Android پر پروسیس کے اصول استعمال کرتے وقت کریش ہونے کا مسئلہ حل کیا گیا
* ایڈریس فلٹر کے اصولوں کی جانب سے غیر IP کوئریز قبول کرنے کا مسئلہ حل کیا گیا
* متعدد صارفین والے Shadowsocks AEAD ان باؤنڈز کے UDP سرور کی خرابی دور کی گئی
* V2Ray QUIC ٹرانسپورٹ کے ڈیفالٹ اگلے پروٹوکول درست کیے گئے
* پورٹ رینج کی کنفیگریشن کے آپشنز میں آخری پورٹ کی ڈیفالٹ قدر درست کی گئی
* V2Ray ٹرانسپورٹس کو ری سیٹ کرنے کا مسئلہ حل کیا گیا
* رول سیٹ بناتے وقت `domain_suffix` کے لیے یکساں کلیدیں پیدا ہونے سے پینک کا مسئلہ حل کیا گیا
* اسنفنگ کے دوران UDP کنکشن کے لیک کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

_ہمارے Apple ڈویلپر اکاؤنٹ میں مسائل کی وجہ سے Apple پلیٹ فارمز پر sing-box ایپس کو عارضی طور پر ڈاؤن لوڈ یا اپ ڈیٹ نہیں کیا جا سکتا ہے۔ اگر آپ کی کمپنی یا ادارہ App Store پر واپسی میں ہماری مدد کرنا چاہے تو براہِ کرم [ہم سے رابطہ کریں](mailto:contact@sagernet.org)۔_

#### 1.10.0-alpha.29

* quic-go کو v0.46.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.10.0-alpha.25

* AdGuard DNS Filter کی سپورٹ شامل کی گئی **1**

**1**:

نئے فیچر کی مدد سے آپ AdGuard Home کے بغیر sing-box میں AdGuard DNS Filter کی فہرستیں استعمال کر سکتے ہیں۔

[AdGuard DNS Filter](/configuration/rule-set/adguard/) دیکھیں۔

#### 1.10.0-alpha.23

* QUIC اسنیفر میں Chromium کی سپورٹ شامل کی گئی
* QUIC اسنیفر میں کلائنٹ کی قسم پہچاننے کی سہولت شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

QUIC اسنیفر اب Chromium کی درخواستوں سے سرور کا نام درست طور پر نکال سکتا ہے اور عام QUIC کلائنٹس کی شناخت کر سکتا ہے۔ ان میں Chromium، Safari، Firefox اور quic-go (بشمول Chrome کے بھیس میں uquic) شامل ہیں۔

[پروٹوکول اسنفنگ](/configuration/route/sniff/) اور [روٹ اصول](/configuration/route/rule/#client) دیکھیں۔

#### 1.10.0-alpha.22

* رول سیٹس میں میموری کا استعمال بہتر بنایا گیا **1**
* اصلاحات اور بہتری

**1**:

[سورس فارمیٹ](/configuration/rule-set/source-format/#version) دیکھیں۔

#### 1.10.0-alpha.20

* DTLS اسنیفر شامل کیا گیا
* اصلاحات اور بہتری

#### 1.10.0-alpha.19

* `rule-set decompile` کمانڈ شامل کی گئی
* `rule-set match` کمانڈ کے لیے IP ایڈریس کی سپورٹ شامل کی گئی
* اصلاحات اور بہتری

#### 1.10.0-alpha.18

* رول سیٹ کی نئی قسم `inline` شامل کی گئی **1**
* مقامی رول سیٹ کو خود بخود دوبارہ لوڈ کرنے کی سہولت شامل کی گئی
* fsnotify کے استعمال کا طریقہ اپ ڈیٹ کیا گیا **2**
* اصلاحات اور بہتری

**1**:

[رول سیٹ](/configuration/rule-set/) کی نئی قسم inline اب ڈیفالٹ قسم بھی ہے۔ اس کی مدد سے آپ رول سیٹ کی فائل بنائے بغیر براہِ راست ہیڈلیس اصول لکھ سکتے ہیں۔

**2**:

sing-box اب fsnotify کو درست طور پر استعمال کرتا ہے۔ اگر مطلوبہ فائل حذف کر دی جائے یا نام بدل کر دوبارہ بنائی جائے (مثلاً `mv` کے ذریعے) تو بھی اس کی نگرانی جاری رہے گی۔

اس کا اطلاق دوبارہ لوڈ کرنے کی سہولت دینے والے تمام پاتھ آپشنز پر ہوتا ہے، جن میں `tls.certificate_path`، `tls.key_path`، `tls.ech.key_path` اور `rule_set.path` شامل ہیں۔

#### 1.10.0-alpha.17

* کچھ بے ترتیب تبدیلیاں کی گئیں **1**
* اصولوں میں `rule_set_ipcidr_match_source` کا نام تبدیل کیا گیا **2**
* DNS ایڈریس فلٹر کے اصول میں `rule_set_ip_cidr_accept_empty` کی شرط شامل کی گئی **3**
* quic-go کو v0.45.1 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

ممکن ہے کچھ چیزیں کام نہ کر رہی ہوں۔ براہِ کرم اس ورژن میں پیش آنے والے مسائل کی اطلاع ضرور دیں۔

**2**:

روٹ اور DNS اصولوں میں `rule_set_ipcidr_match_source` کا نام بدل کر `rule_set_ip_cidr_match_source` رکھ دیا گیا ہے۔ پرانا نام sing-box 1.11.0 میں ہٹا دیا جائے گا۔

**3**:

[DNS اصول](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) دیکھیں۔

#### 1.10.0-alpha.16

* `auto-route` اور `auto-redirect` کے لیے حسبِ ضرورت ترتیبات شامل کی گئیں **1**
* اصلاحات اور بہتری

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)، [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)، [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) اور [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) دیکھیں۔

#### 1.10.0-alpha.13

* TUN کی ایڈریس فیلڈز کو یکجا کر دیا گیا **1**
* خودکار ری ڈائریکٹ کے لیے روٹ ایڈریس سیٹ کی سپورٹ شامل کی گئی **2**

**1**:

[منتقلی](/migration/#tun-ایڈریس-فیلڈز-ضم-کر-دیے-گئے-ہیں-tun-address-fields-are-merged) دیکھیں۔

**2**:

نئے فیچر کی مدد سے آپ متعین رول سیٹس میں موجود منزل کے IP CIDR اصول خود بخود فائر وال میں شامل کر سکیں گے۔

بہتر کارکردگی کے لیے متعین یا غیر متعین منزلوں کی ٹریفک sing-box کے روٹس سے گزرے بغیر جائے گی (مثلاً راؤٹر پر براہِ راست ٹریفک کی ہارڈویئر آف لوڈنگ برقرار رہے گی)۔

[route_address_set](/configuration/inbound/tun/#route_address_set) اور [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) دیکھیں۔

#### 1.10.0-alpha.12

* خودکار ری ڈائریکٹ میں nftables کی فارورڈ چین درست طور پر کنفیگر نہ ہونے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

### 1.9.3

* اصلاحات اور بہتری

#### 1.10.0-alpha.10

* اصلاحات اور بہتری

### 1.9.2

* اصلاحات اور بہتری

#### 1.10.0-alpha.8

* go1.18 اور go1.19 کی سپورٹ ختم کر دی گئی **1**
* quic-go کو v0.45.0 پر اپ ڈیٹ کیا گیا
* Hysteria2 کا BBR کنجیشن کنٹرول اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

دیکھ بھال کی مشکلات کی وجہ سے، sing-box 1.10.0 کو کمپائل کرنے کے لیے کم از کم Go 1.20 درکار ہے۔

### 1.9.1

* اصلاحات اور بہتری

#### 1.10.0-alpha.7

* اصلاحات اور بہتری

#### 1.10.0-alpha.5

* خودکار ری ڈائریکٹ کو بہتر بنایا گیا **1**

**1**:

nftables کی سپورٹ اور DNS ہائی جیکنگ شامل کی گئی ہیں۔

`auto_route` اور `auto_redirect` کے ساتھ Tun ان باؤنڈز اب راؤٹرز پر **کسی مداخلت کے بغیر** توقع کے مطابق کام کرتے ہیں۔

#### 1.10.0-alpha.4

* خودکار ری ڈائریکٹ کی خرابی دور کی گئی **1**
* Linux پر خودکار روٹنگ بہتر بنائی گئی **2**

**1**:

`auto_route` اور `auto_redirect` کے ساتھ Tun ان باؤنڈز اب راؤٹرز پر توقع کے مطابق کام کرتے ہیں۔

**2**:

`auto_route` اور `strict_route` کے ساتھ Tun ان باؤنڈز اب راؤٹرز اور سرورز پر توقع کے مطابق کام کرتے ہیں، البتہ [exclude_interface](/configuration/inbound/tun/#exclude_interface) کے استعمال کا طریقہ اپ ڈیٹ کرنا ہو گا۔

#### 1.10.0-alpha.2

* خودکار ری ڈائریکٹ کو Tun میں منتقل کر دیا گیا **1**
* اصلاحات اور بہتری

**1**:

Linux کی سپورٹ شامل کی گئی ہے۔

[Tun](/configuration/inbound/tun/#auto_redirect) دیکھیں۔

#### 1.10.0-alpha.1

* JSON کنفیگریشن میں آخری آئٹم کے بعد کوما لگانے کی سہولت شامل کی گئی
* Android کے لیے سادہ خودکار ری ڈائریکٹ شامل کیا گیا **1**
* BitTorrent اسنیفر شامل کیا گیا **2**

**1**:

اس کی مدد سے آپ sing-box کے Android کلائنٹ میں ری ڈائریکٹ ان باؤنڈ استعمال کر سکتے ہیں۔ یہ su کے ذریعے IPv4 TCP ری ڈائریکشن خود بخود کنفیگر کر دیتا ہے۔

اس سے شاید OCD کے بعض مریضوں کی علامات میں کچھ کمی آئے جو سمجھتے ہیں کہ ری ڈائریکٹ سے سسٹم کی HTTP پراکسی کے مقابلے میں خاصی بجلی بچ سکتی ہے۔

[ری ڈائریکٹ](/configuration/inbound/redirect/) دیکھیں۔

**2**:

[پروٹوکول اسنفنگ](/configuration/route/sniff/) دیکھیں۔

### 1.9.0

* اصلاحات اور بہتری

1.8 کے بعد سے اہم تبدیلیاں:

* `domain_suffix` کا طرزِ عمل تبدیل کیا گیا **1**
* Windows پر `process_path` کا فارمیٹ اپ ڈیٹ کیا گیا **2**
* DNS اصولوں میں ایڈریس فلٹر کرنے کی شرائط شامل کی گئیں **3**
* DNS کے `client-subnet` آپشنز کی سپورٹ شامل کی گئی **4**
* مسترد شدہ DNS جوابات کو کیش کرنے کی سہولت شامل کی گئی **5**
* پلیٹ فارم کی HTTP پراکسی کے لیے `bypass_domain` اور `search_domain` آپشنز شامل کیے گئے **6**
* DNS اصولوں میں `rule_set_ipcidr_match_source` کی غیر موجودگی کا مسئلہ حل کیا گیا **7**
* Windows میں پاور سے متعلق ایونٹس کو سنبھالنے کی سہولت شامل کی گئی
* `dns.independent_cache` غیر فعال ہونے پر fake-ip DNS ٹرانسپورٹ کا کیش ہمیشہ غیر فعال رکھا جاتا ہے
* DNS پیغامات کو مختصر کرنے کا طریقہ بہتر بنایا گیا
* Hysteria پروٹوکول اپ ڈیٹ کیا گیا
* quic-go کو v0.43.1 پر اپ ڈیٹ کیا گیا
* gVisor کو 20240422.0 پر اپ ڈیٹ کیا گیا
* TunnelVision حملوں کا اثر کم کرنے کے اقدامات کیے گئے **8**

**1**:

[منتقلی](/migration/#domain_suffix-رویے-کی-اپ-ڈیٹ-domain_suffix-behavior-update) دیکھیں۔

**2**:

[منتقلی](/migration/#windows-پر-process_path-فارمیٹ-اپ-ڈیٹ-process_path-format-update-on-windows) دیکھیں۔

**3**:

DNS کے نئے فیچر کی مدد سے آپ **DNS لیکس** کے ذریعے چینی ویب سائٹس کو زیادہ درستگی سے پراکسی سے مستثنیٰ رکھ سکتے ہیں۔ اگر آپ یہ طریقہ استعمال کرتے ہیں تو غیر مرموز مقامی DNS استعمال نہ کریں۔

[ایڈریس فلٹر کی پرانی فیلڈز](/configuration/dns/rule#پرانی-ایڈریس-فلٹر-فیلڈز-legacy-address-filter-fields) دیکھیں۔

[کلائنٹ کی مثال](/manual/proxy/client#چینی-صارفین-کے-لیے-ٹریفک-بائی-پاس-استعمال-traffic-bypass-usage-for-chinese-users) اپ ڈیٹ کی گئی ہے۔

**4**:

[DNS](/configuration/dns)، [DNS سرور](/configuration/dns/server) اور [DNS اصول](/configuration/dns/rule) دیکھیں۔

اس فیچر کی بدولت `alpha.1` میں بیان کردہ صورتِ حال میں اب DNS درخواستیں لیک نہیں ہوتیں، اس لیے [کلائنٹ کی مثال](/manual/proxy/client#چینی-صارفین-کے-لیے-ٹریفک-بائی-پاس-استعمال-traffic-bypass-usage-for-chinese-users) اپ ڈیٹ کر دی گئی ہے۔

**5**:

نئے فیچر کی مدد سے آپ [ایڈریس فلٹر کی پرانی فیلڈز](/configuration/dns/rule/#پرانی-ایڈریس-فلٹر-فیلڈز-legacy-address-filter-fields) کی جانچ کے نتائج ان کی میعاد ختم ہونے تک کیش کر سکتے ہیں۔

**6**:

[TUN](/configuration/inbound/tun) ان باؤنڈ دیکھیں۔

**7**:

[DNS اصول](/configuration/dns/rule/) دیکھیں۔

**8**:

[TunnelVision](/manual/misc/tunnelvision) دیکھیں۔

#### 1.9.0-rc.22

* اصلاحات اور بہتری

#### 1.9.0-rc.20

* Linux کی خودکار روٹنگ میں `*_route_address` کو ترجیح دی گئی
* Darwin کی خودکار روٹنگ میں `*_route_address` کی خرابی دور کی گئی

#### 1.8.14

* Hysteria2 میں پینک کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.9.0-rc.18

* EDNS0 کلائنٹ سب نیٹ کے آپشنز میں حسبِ ضرورت پریفکس کی سپورٹ شامل کی گئی
* Hysteria2 کے کریش ہونے کا مسئلہ حل کیا گیا
* `store_rdrc` کے خراب ہونے کا مسئلہ حل کیا گیا
* quic-go کو v0.43.1 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.9.0-rc.16

* TunnelVision حملوں کا اثر کم کرنے کے اقدامات کیے گئے **1**
* اصلاحات اور بہتری

**1**:

[TunnelVision](/manual/misc/tunnelvision) دیکھیں۔

#### 1.9.0-rc.15

* اصلاحات اور بہتری

#### 1.8.13

* fake-ip میپنگ درست کی گئی
* اصلاحات اور بہتری

#### 1.9.0-rc.14

* اصلاحات اور بہتری

#### 1.9.0-rc.13

* Hysteria پروٹوکول اپ ڈیٹ کیا گیا
* quic-go کو v0.43.0 پر اپ ڈیٹ کیا گیا
* gVisor کو 20240422.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.8.12

* اب ہماری آفیشل APT اور DNF ریپوزٹریز دستیاب ہیں **1**
* QUIC پروٹوکولز کے لیے پیکٹ کا MTU درست کیا گیا
* اصلاحات اور بہتری

**1**:

ان میں مستحکم اور بیٹا ورژن شامل ہیں۔ <https://sing-box.sagernet.org/installation/package-manager/> دیکھیں

#### 1.9.0-rc.11

* اصلاحات اور بہتری

#### 1.8.11

* اصلاحات اور بہتری

#### 1.8.10

* اصلاحات اور بہتری

#### 1.9.0-beta.17

* `quic-go` کو v0.42.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.9.0-beta.16

* اصلاحات اور بہتری

_Apple نے TestFlight کے ذریعے ہماری ایپ کی تقسیم عارضی طور پر روک دی ہے (ممکن ہے اس کی وجہ بیٹا ورژن کی بڑی تعداد ہو)۔ فی الحال آپ ٹیسٹ میں شامل نہیں ہو سکتے اور نہ ہی sing-box بیٹا ایپ انسٹال یا اپ ڈیٹ کر سکتے ہیں۔ براہِ کرم کارروائی مکمل ہونے تک صبر سے انتظار کریں۔_

#### 1.9.0-beta.14

* gVisor کو 20240212.0-65-g71212d503 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.8.9

* اصلاحات اور بہتری

#### 1.8.8

* اصلاحات اور بہتری

#### 1.9.0-beta.7

* اصلاحات اور بہتری

#### 1.9.0-beta.6

* DNS اصولوں میں ایڈریس فلٹر کی شرائط درست کی گئیں **1**
* DNS آؤٹ باؤنڈ کی جانب سے جواب میں غلط ڈیٹا بھیجنے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

**1**:

وہ مسئلہ حل کر دیا گیا ہے جس میں بعض حالات میں ایڈریس فلٹر والا DNS اصول غلطی سے مسترد ہو جاتا تھا۔ اگر آپ نے نتائج محفوظ کرنے کے لیے `store_rdrc` فعال کیا ہے تو کیش فائل صاف کرنے پر غور کریں۔

#### 1.8.7

* اصلاحات اور بہتری

#### 1.9.0-alpha.15

* اصلاحات اور بہتری

#### 1.9.0-alpha.14

* DNS پیغامات کو مختصر کرنے کا طریقہ بہتر بنایا گیا
* اصلاحات اور بہتری

#### 1.9.0-alpha.13

* اصلاحات اور بہتری

#### 1.8.6

* اصلاحات اور بہتری

#### 1.9.0-alpha.12

* Windows میں پاور سے متعلق ایونٹس کو سنبھالنے کی سہولت شامل کی گئی
* `dns.independent_cache` غیر فعال ہونے پر fake-ip DNS ٹرانسپورٹ کا کیش ہمیشہ غیر فعال رکھا جاتا ہے
* اصلاحات اور بہتری

#### 1.9.0-alpha.11

* DNS اصولوں میں `rule_set_ipcidr_match_source` کی غیر موجودگی کا مسئلہ حل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

[DNS اصول](/configuration/dns/rule/) دیکھیں۔

#### 1.9.0-alpha.10

* پلیٹ فارم کی HTTP پراکسی کے لیے `bypass_domain` اور `search_domain` آپشنز شامل کیے گئے **1**
* اصلاحات اور بہتری

**1**:

[TUN](/configuration/inbound/tun) ان باؤنڈ دیکھیں۔

#### 1.9.0-alpha.8

* مسترد شدہ DNS جوابات کو کیش کرنے کی سہولت شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

نئے فیچر کی مدد سے آپ [ایڈریس فلٹر کی پرانی فیلڈز](/configuration/dns/rule/#پرانی-ایڈریس-فلٹر-فیلڈز-legacy-address-filter-fields) کی جانچ کے نتائج ان کی میعاد ختم ہونے تک کیش کر سکتے ہیں۔

#### 1.9.0-alpha.7

* gVisor کو 20240206.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.9.0-alpha.6

* اصلاحات اور بہتری

#### 1.9.0-alpha.3

* `quic-go` کو v0.41.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.9.0-alpha.2

* DNS کے `client-subnet` آپشنز کی سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[DNS](/configuration/dns)، [DNS سرور](/configuration/dns/server) اور [DNS اصول](/configuration/dns/rule) دیکھیں۔

اس فیچر کی بدولت `alpha.1` میں بیان کردہ صورتِ حال میں اب DNS درخواستیں لیک نہیں ہوتیں، اس لیے [کلائنٹ کی مثال](/manual/proxy/client#چینی-صارفین-کے-لیے-ٹریفک-بائی-پاس-استعمال-traffic-bypass-usage-for-chinese-users) اپ ڈیٹ کر دی گئی ہے۔

#### 1.9.0-alpha.1

* `domain_suffix` کا طرزِ عمل تبدیل کیا گیا **1**
* Windows پر `process_path` کا فارمیٹ اپ ڈیٹ کیا گیا **2**
* DNS اصولوں میں ایڈریس فلٹر کرنے کی شرائط شامل کی گئیں **3**

**1**:

[منتقلی](/migration/#domain_suffix-رویے-کی-اپ-ڈیٹ-domain_suffix-behavior-update) دیکھیں۔

**2**:

[منتقلی](/migration/#windows-پر-process_path-فارمیٹ-اپ-ڈیٹ-process_path-format-update-on-windows) دیکھیں۔

**3**:

DNS کے نئے فیچر کی مدد سے آپ **DNS لیکس** کے ذریعے چینی ویب سائٹس کو زیادہ درستگی سے پراکسی سے مستثنیٰ رکھ سکتے ہیں۔ اگر آپ یہ طریقہ استعمال کرتے ہیں تو غیر مرموز مقامی DNS استعمال نہ کریں۔

[ایڈریس فلٹر کی پرانی فیلڈز](/configuration/dns/rule#پرانی-ایڈریس-فلٹر-فیلڈز-legacy-address-filter-fields) دیکھیں۔

[کلائنٹ کی مثال](/manual/proxy/client#چینی-صارفین-کے-لیے-ٹریفک-بائی-پاس-استعمال-traffic-bypass-usage-for-chinese-users) اپ ڈیٹ کی گئی ہے۔

#### 1.8.5

* اصلاحات اور بہتری

#### 1.8.4

* اصلاحات اور بہتری

#### 1.8.2

* اصلاحات اور بہتری

#### 1.8.1

* اصلاحات اور بہتری

### 1.8.0

* اصلاحات اور بہتری

1.7 کے بعد سے اہم تبدیلیاں:

* کیش فائل کی ترتیبات Clash API سے الگ آپشنز میں منتقل کر دی گئیں **1**
* [رول سیٹ](/configuration/rule-set/) متعارف کرایا گیا **2**
* `sing-box geoip`، `sing-box geosite` اور `sing-box rule-set` کمانڈز شامل کی گئیں **3**
* منطقی اصولوں کے اندر مزید منطقی اصول شامل کرنے کی سہولت دی گئی **4**
* `source_ip_is_private` اور `ip_is_private` کے الگ الگ اصول **5**
* JSON ڈی کوڈ کرنے میں خرابی کے پیغام میں سیاق و سباق شامل کیا گیا **6**
* اندرونی fake-ip کوئریز مسترد کر دی گئیں **7**
* TUN اور WireGuard کے سسٹم انٹرفیس کے لیے GSO سپورٹ شامل کی گئی **8**
* URLTest آؤٹ باؤنڈ کے لیے `idle_timeout` شامل کیا گیا **9**
* لوپ بیک کی سادہ جانچ شامل کی گئی
* غیرفعال کنکشنز کے لیے میموری کا استعمال بہتر بنایا گیا
* uTLS کو 1.5.4 پر اپ ڈیٹ کیا گیا **10**
* انحصاری پیکیجز اپ ڈیٹ کیے گئے **11**

**1**:

[کیش فائل](/configuration/experimental/cache-file/) اور [منتقلی](/migration/#clash-api-سے-کیش-فائل-کو-آزاد-اختیارات-میں-منتقل-کریں-migrate-cache-file-from-clash-api-to-independent-options) دیکھیں۔

**2**:

رول سیٹ اصولوں کا الگ مجموعہ ہے جسے کارکردگی بہتر بنانے کے لیے بائنری فارمیٹ میں کمپائل کیا جا سکتا ہے۔ پرانے GeoIP اور Geosite وسائل کے مقابلے میں اس میں زیادہ اقسام کے اصول شامل کیے جا سکتے ہیں، یہ تیزی سے لوڈ ہوتا ہے، کم میموری استعمال کرتا ہے اور خود بخود اپ ڈیٹ ہو جاتا ہے۔

[روٹ#rule_set](/configuration/route/#rule_set)، [روٹ اصول](/configuration/route/rule/)، [DNS اصول](/configuration/dns/rule/)، [رول سیٹ](/configuration/rule-set/)، [سورس فارمیٹ](/configuration/rule-set/source-format/) اور [ہیڈلیس اصول](/configuration/rule-set/headless-rule/) دیکھیں۔

GEO وسائل کی منتقلی کے لیے [GeoIP کو رول سیٹس پر منتقل کریں](/migration/#geoip-کو-رول-سیٹس-میں-منتقل-کریں-migrate-geoip-to-rule-sets) اور [Geosite کو رول سیٹس پر منتقل کریں](/migration/#geosite-کو-رول-سیٹس-میں-منتقل-کریں-migrate-geosite-to-rule-sets) دیکھیں۔

**3**:

نئی کمانڈز سے آپ GeoIP، Geosite اور رول سیٹ کے وسائل کا انتظام کر سکتے ہیں۔ یہ GEO وسائل کو رول سیٹس پر منتقل کرنے میں بھی مدد دیتی ہیں۔

**4**:

اب روٹ اور DNS اصولوں کے ساتھ ساتھ نئے ہیڈلیس اصول میں بھی منطقی اصولوں کے اندر مزید منطقی اصول شامل کیے جا سکتے ہیں۔

**5**:

GeoIP میں `private` نام کا کوئی ملک کبھی موجود نہیں تھا۔ یہ دراصل V2Ray کے اندر نافذ کیا گیا تھا۔ GeoIP کے فرسودہ قرار پانے کے بعد ہم نے یہ اصول الگ کر دیا ہے۔ [منتقلی](/migration/#geoip-کو-رول-سیٹس-میں-منتقل-کریں-migrate-geoip-to-rule-sets) دیکھیں۔

**6**:

JSON پارس کرنے میں خرابی کے پیغام میں اب موجودہ کلید کا پاتھ بھی شامل ہو گا۔ یہ صرف Go 1.21 یا اس سے نئے ورژن کے ساتھ کمپائل کرنے پر لاگو ہو گا۔

**7**:

اب تمام اندرونی DNS کوئریز میں ایسے DNS اصول نظر انداز کیے جاتے ہیں جن میں `server` کی قسم `fakeip` ہو۔ اب ڈیفالٹ DNS سرور بھی `fakeip` نہیں ہو سکتا۔

اس تبدیلی کا مقصد غلط استعمال روکنا ہے۔ عام طور پر آپ کو کچھ کرنے کی ضرورت نہیں ہے۔

**8**:

[TUN](/configuration/inbound/tun/) ان باؤنڈ اور [WireGuard](/configuration/outbound/wireguard/) آؤٹ باؤنڈ دیکھیں۔

**9**:

جب URLTest ایک مخصوص مدت تک استعمال نہ ہو تو مقررہ وقفوں پر تاخیر کی جانچ عارضی طور پر رک جائے گی۔

**10**:

کچھ نئے [فنگر پرنٹس](/configuration/shared/tls#utls) شامل کیے گئے ہیں۔ اس ریلیز سے uTLS کے لیے کم از کم Go 1.20 بھی درکار ہے۔

**11**:

`cloudflare-tls`، `gomobile`، `smux`، `tfo-go` اور `wireguard-go` کو تازہ ترین ورژن پر، `quic-go` کو `0.40.1` پر اور `gvisor` کو `20231204.0` پر اپ ڈیٹ کیا گیا

#### 1.8.0-rc.11

* اصلاحات اور بہتری

#### 1.7.8

* اصلاحات اور بہتری

#### 1.8.0-rc.10

* اصلاحات اور بہتری

#### 1.7.7

* V2Ray ٹرانسپورٹ میں `path` کی توثیق کا طریقہ درست کیا گیا **1**
* اصلاحات اور بہتری

**1**:

[V2Ray ٹرانسپورٹ](/configuration/shared/v2ray-transport/) دیکھیں۔

#### 1.8.0-rc.7

* اصلاحات اور بہتری

#### 1.8.0-rc.3

* V2Ray ٹرانسپورٹ میں `path` کی توثیق کا طریقہ درست کیا گیا **1**
* اصلاحات اور بہتری

**1**:

[V2Ray ٹرانسپورٹ](/configuration/shared/v2ray-transport/) دیکھیں۔

#### 1.7.6

* اصلاحات اور بہتری

#### 1.8.0-rc.1

* اصلاحات اور بہتری

#### 1.8.0-beta.9

* لوپ بیک کی سادہ جانچ شامل کی گئی
* اصلاحات اور بہتری

#### 1.7.5

* اصلاحات اور بہتری

#### 1.8.0-alpha.17

* TUN اور WireGuard کے سسٹم انٹرفیس کے لیے GSO سپورٹ شامل کی گئی **1**
* uTLS کو 1.5.4 پر اپ ڈیٹ کیا گیا **2**
* انحصاری پیکیجز اپ ڈیٹ کیے گئے **3**
* اصلاحات اور بہتری

**1**:

[TUN](/configuration/inbound/tun/) ان باؤنڈ اور [WireGuard](/configuration/outbound/wireguard/) آؤٹ باؤنڈ دیکھیں۔

**2**:

کچھ نئے [فنگر پرنٹس](/configuration/shared/tls#utls) شامل کیے گئے ہیں۔ اس ریلیز سے uTLS کے لیے کم از کم Go 1.20 بھی درکار ہے۔

**3**:

`cloudflare-tls`، `gomobile`، `smux`، `tfo-go` اور `wireguard-go` کو تازہ ترین ورژن پر اور `gvisor` کو `20231204.0` پر اپ ڈیٹ کیا گیا

ممکن ہے اس سے کچھ خراب ہو جائے، آپ کے لیے نیک تمنائیں!

#### 1.7.4

* اصلاحات اور بہتری

_طویل انتظار کی وجہ سے ہم یہ ورژن Apple App Store کی منظوری کا مزید انتظار کیے بغیر جاری کر رہے ہیں، اس لیے Apple پلیٹ فارمز پر اپ ڈیٹ دیر سے دستیاب ہو گی۔_

#### 1.8.0-alpha.16

* اصلاحات اور بہتری

#### 1.8.0-alpha.15

* کچھ بے ترتیب تبدیلیاں کی گئیں **1**
* اصلاحات اور بہتری

**1**:

غیرفعال کنکشنز کے لیے میموری کا استعمال بہتر بنانے کی اس تبدیلی کا اثر درج ذیل پروٹوکولز پر پڑ سکتا ہے:

| پروٹوکول | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP پراکسی سرور | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| ملٹی پلیکس | ✗ | ✓ |
| سادہ TLS (اضافی ذیلی پروٹوکولز کے بغیر Trojan/VLESS) | ✓ | /                |
| دیگر پروٹوکول | ✗ | ✗ |

ساتھ ہی یہ بھی ممکن ہے کہ پہلے سے موجود کوئی بھی چیز کام کرنا چھوڑ دے۔ براہِ کرم اس ورژن میں پیش آنے والے مسائل کی اطلاع ضرور دیں۔

#### 1.8.0-alpha.13

* اصلاحات اور بہتری

#### 1.8.0-alpha.10

* URLTest آؤٹ باؤنڈ کے لیے `idle_timeout` شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

جب URLTest ایک مخصوص مدت تک استعمال نہ ہو تو مقررہ وقفوں پر تاخیر کی جانچ عارضی طور پر رک جائے گی۔

#### 1.7.2

* اصلاحات اور بہتری

#### 1.8.0-alpha.8

* JSON ڈی کوڈ کرنے میں خرابی کے پیغام میں سیاق و سباق شامل کیا گیا **1**
* اندرونی fake-ip کوئریز مسترد کر دی گئیں **2**
* اصلاحات اور بہتری

**1**:

JSON پارس کرنے میں خرابی کے پیغام میں اب موجودہ کلید کا پاتھ بھی شامل ہو گا۔ یہ صرف Go 1.21 یا اس سے نئے ورژن کے ساتھ کمپائل کرنے پر لاگو ہو گا۔

**2**:

اب تمام اندرونی DNS کوئریز میں ایسے DNS اصول نظر انداز کیے جاتے ہیں جن میں `server` کی قسم `fakeip` ہو۔ اب ڈیفالٹ DNS سرور بھی `fakeip` نہیں ہو سکتا۔

اس تبدیلی کا مقصد غلط استعمال روکنا ہے۔ عام طور پر آپ کو کچھ کرنے کی ضرورت نہیں ہے۔

#### 1.8.0-alpha.7

* اصلاحات اور بہتری

#### 1.7.1

* اصلاحات اور بہتری

#### 1.8.0-alpha.6

* رول سیٹ کی مماثلت جانچنے کی منطق درست کی گئی **1**
* اصلاحات اور بہتری

**1**:

اب `rule_set` میں شامل اصولوں کو ہر صورت میں AND کی منطق کے تحت جانچنے کے بجائے منطقی طور پر اس اصول میں ضم سمجھا جا سکتا ہے جو رول سیٹس استعمال کرتا ہے۔

#### 1.8.0-alpha.5

* رول سیٹس کو متوازی طور پر شروع کرنے کی سہولت شامل کی گئی
* `source_ip_is_private` اور `ip_is_private` کے الگ الگ اصول **1**

**1**:

GeoIP میں `private` نام کا کوئی ملک کبھی موجود نہیں تھا۔ یہ دراصل V2Ray کے اندر نافذ کیا گیا تھا۔ GeoIP کے فرسودہ قرار پانے کے بعد ہم نے یہ اصول الگ کر دیا ہے۔ [منتقلی](/migration/#geoip-کو-رول-سیٹس-میں-منتقل-کریں-migrate-geoip-to-rule-sets) دیکھیں۔

#### 1.8.0-alpha.1

* کیش فائل کی ترتیبات Clash API سے الگ آپشنز میں منتقل کر دی گئیں **1**
* [رول سیٹ](/configuration/rule-set/) متعارف کرایا گیا **2**
* `sing-box geoip`، `sing-box geosite` اور `sing-box rule-set` کمانڈز شامل کی گئیں **3**
* منطقی اصولوں کے اندر مزید منطقی اصول شامل کرنے کی سہولت دی گئی **4**

**1**:

[کیش فائل](/configuration/experimental/cache-file/) اور [منتقلی](/migration/#clash-api-سے-کیش-فائل-کو-آزاد-اختیارات-میں-منتقل-کریں-migrate-cache-file-from-clash-api-to-independent-options) دیکھیں۔

**2**:

رول سیٹ اصولوں کا الگ مجموعہ ہے جسے کارکردگی بہتر بنانے کے لیے بائنری فارمیٹ میں کمپائل کیا جا سکتا ہے۔ پرانے GeoIP اور Geosite وسائل کے مقابلے میں اس میں زیادہ اقسام کے اصول شامل کیے جا سکتے ہیں، یہ تیزی سے لوڈ ہوتا ہے، کم میموری استعمال کرتا ہے اور خود بخود اپ ڈیٹ ہو جاتا ہے۔

[روٹ#rule_set](/configuration/route/#rule_set)، [روٹ اصول](/configuration/route/rule/)، [DNS اصول](/configuration/dns/rule/)، [رول سیٹ](/configuration/rule-set/)، [سورس فارمیٹ](/configuration/rule-set/source-format/) اور [ہیڈلیس اصول](/configuration/rule-set/headless-rule/) دیکھیں۔

GEO وسائل کی منتقلی کے لیے [GeoIP کو رول سیٹس پر منتقل کریں](/migration/#geoip-کو-رول-سیٹس-میں-منتقل-کریں-migrate-geoip-to-rule-sets) اور [Geosite کو رول سیٹس پر منتقل کریں](/migration/#geosite-کو-رول-سیٹس-میں-منتقل-کریں-migrate-geosite-to-rule-sets) دیکھیں۔

**3**:

نئی کمانڈز سے آپ GeoIP، Geosite اور رول سیٹ کے وسائل کا انتظام کر سکتے ہیں۔ یہ GEO وسائل کو رول سیٹس پر منتقل کرنے میں بھی مدد دیتی ہیں۔

**4**:

اب روٹ اور DNS اصولوں کے ساتھ ساتھ نئے ہیڈلیس اصول میں بھی منطقی اصولوں کے اندر مزید منطقی اصول شامل کیے جا سکتے ہیں۔

### 1.7.0

* اصلاحات اور بہتری

1.6 کے بعد سے اہم تبدیلیاں:

* TUN ان باؤنڈ کے لیے [روٹس کو مستثنیٰ رکھنے کی سہولت](/configuration/inbound/tun/) شامل کی گئی
* [ان باؤنڈ لسن آپشن](/configuration/shared/listen/) `udp_disable_domain_unmapping` شامل کیا گیا **1**
* [HTTPUpgrade V2Ray ٹرانسپورٹ](/configuration/shared/v2ray-transport/#httpupgrade) کی سپورٹ شامل کی گئی **2**
* ملٹی پلیکس اور UoT سرور کو ان باؤنڈ میں منتقل کر دیا گیا **3**
* ملٹی پلیکس کے لیے TCP Brutal کی سپورٹ شامل کی گئی **4**
* روٹ اور DNS کے لیے `wifi_ssid` اور `wifi_bssid` اصول شامل کیے گئے **5**
* quic-go کو v0.40.0 پر اپ ڈیٹ کیا گیا
* gVisor کو 20231113.0 پر اپ ڈیٹ کیا گیا

**1**:

یہ آپشن فعال ہو تو کسی ڈومین کو بھیجی گئی UDP پراکسی درخواست کے جواب میں میپ کیے گئے ڈومین کی جگہ پیکٹ کا اصل ایڈریس بھیجا جائے گا۔

یہ آپشن Surge جیسے کلائنٹس سے مطابقت کے لیے استعمال ہوتا ہے جو ڈومین ایڈریس والے UDP پیکٹ وصول کرنے کی سہولت نہیں رکھتے۔

**2**:

V2Ray 5.10.0 میں متعارف کرایا گیا۔

نئی HTTPUpgrade ٹرانسپورٹ WebSocket سے بہتر کارکردگی دکھاتی ہے اور CDN کے غلط استعمال کے لیے زیادہ موزوں ہے۔

**3**:

1.7.0 سے ملٹی پلیکسنگ کی سپورٹ بطور ڈیفالٹ فعال نہیں ہو گی۔ اسے ان باؤنڈ آپشنز میں واضح طور پر فعال کرنا ہو گا۔

**4**

یہ TCP میں Hysteria کے Brutal کنجیشن کنٹرول الگورتھم کا نفاذ ہے۔ Linux سرور پر کرنل ماڈیول انسٹال کرنا ضروری ہے۔ تفصیلات کے لیے [TCP Brutal](/configuration/shared/tcp-brutal/) دیکھیں۔

**5**:

صرف Android اور Apple پلیٹ فارمز کے گرافیکل کلائنٹس میں دستیاب ہے۔

#### 1.7.0-rc.3

* اصلاحات اور بہتری

#### 1.6.7

* macOS پر اسٹینڈ الون گرافیکل کلائنٹ میں SystemExtension اَن انسٹال کرنے کا بٹن شامل کیا گیا
* TUIC/Hysteria2 ان باؤنڈز میں UDP صارف کا سیاق و سباق غائب ہونے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.7.0-rc.2

* TUIC/Hysteria2 ان باؤنڈز میں UDP صارف کا سیاق و سباق غائب ہونے کا مسئلہ حل کیا گیا
* macOS پر اسٹینڈ الون گرافیکل کلائنٹ میں SystemExtension اَن انسٹال کرنے کا بٹن شامل کیا گیا

#### 1.6.6

* اصلاحات اور بہتری

#### 1.7.0-rc.1

* اصلاحات اور بہتری

#### 1.7.0-beta.5

* gVisor کو 20231113.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.7.0-beta.4

* روٹ اور DNS کے لیے `wifi_ssid` اور `wifi_bssid` اصول شامل کیے گئے **1**
* اصلاحات اور بہتری

**1**:

صرف Android اور Apple پلیٹ فارمز کے گرافیکل کلائنٹس میں دستیاب ہے۔

#### 1.7.0-beta.3

* صفر TTL کو غلطی سے ری سیٹ کرنے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.6.5

* TUIC ان باؤنڈ کی توثیق ناکام ہونے پر کریش کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.7.0-beta.2

* TUIC ان باؤنڈ کی توثیق ناکام ہونے پر کریش کا مسئلہ حل کیا گیا
* quic-go کو v0.40.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.6.4

* اصلاحات اور بہتری

#### 1.7.0-beta.1

* اصلاحات اور بہتری

#### 1.6.3

* iOS/Android پر پروفائل کی خودکار اپ ڈیٹ کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.7.0-alpha.11

* iOS/Android پر پروفائل کی خودکار اپ ڈیٹ کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.7.0-alpha.10

* TLS کے ساتھ tcp-brutal کے کام نہ کرنے کا مسئلہ حل کیا گیا
* بعض حالات میں Android کلائنٹ کے بند نہ ہونے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.6.2

* اصلاحات اور بہتری

#### 1.6.1

* ہمارا [Android کلائنٹ](/clients/android/) اب Google Play Store پر دستیاب ہے ▶️
* اصلاحات اور بہتری

#### 1.7.0-alpha.6

* اصلاحات اور بہتری

#### 1.7.0-alpha.4

* ملٹی پلیکس اور UoT سرور کو ان باؤنڈ میں منتقل کر دیا گیا **1**
* ملٹی پلیکس کے لیے TCP Brutal کی سپورٹ شامل کی گئی **2**

**1**:

1.7.0 سے ملٹی پلیکسنگ کی سپورٹ بطور ڈیفالٹ فعال نہیں ہو گی۔ اسے ان باؤنڈ آپشنز میں واضح طور پر فعال کرنا ہو گا۔

**2**

یہ TCP میں Hysteria کے Brutal کنجیشن کنٹرول الگورتھم کا نفاذ ہے۔ Linux سرور پر کرنل ماڈیول انسٹال کرنا ضروری ہے۔ تفصیلات کے لیے [TCP Brutal](/configuration/shared/tcp-brutal/) دیکھیں۔

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ٹرانسپورٹ](/configuration/shared/v2ray-transport/#httpupgrade) کی سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

V2Ray 5.10.0 میں متعارف کرایا گیا۔

نئی HTTPUpgrade ٹرانسپورٹ WebSocket سے بہتر کارکردگی دکھاتی ہے اور CDN کے غلط استعمال کے لیے زیادہ موزوں ہے۔

### 1.6.0

* اصلاحات اور بہتری

1.5 کے بعد سے اہم تبدیلیاں:

* ہمارا [Apple tvOS کلائنٹ](/clients/apple/) اب App Store پر دستیاب ہے 🍎
* TUIC اور Hysteria2 کے لیے BBR کنجیشن کنٹرول اپ ڈیٹ کیا گیا **1**
* Hysteria2 کے لیے Brutal کنجیشن کنٹرول اپ ڈیٹ کیا گیا
* Hysteria2 کے لیے `brutal_debug` آپشن شامل کیا گیا
* پرانا Hysteria پروٹوکول اپ ڈیٹ کیا گیا **2**
* TLS کے لیے خود دستخط شدہ سرٹیفکیٹ اور کلید کا جوڑا بنانے کی کمانڈ شامل کی گئی
* اتفاق رائے کے مطابق [فرسودہ خصوصیات](/deprecated/) کو ہٹا دیا گیا

**1**:

Golang میں BBR کنجیشن کنٹرول کے کسی بھی موجودہ نفاذ کا نہ جائزہ لیا گیا ہے اور نہ ہی اس کی یونٹ ٹیسٹنگ ہوئی ہے۔ اس اپ ڈیٹ کا مقصد پرانے نفاذ میں متعدد بار ڈیٹا بھیجنے کی خامیاں دور کرنا ہے۔ اس سے نئے مسائل بھی پیدا ہو سکتے ہیں۔

**2**

اصل مصنف سے گفتگو کی بنیاد پر پرانے پروٹوکول (Hysteria 1) کے Brutal CC اور QUIC پروٹوکول کے پیرامیٹرز اپ ڈیٹ کیے گئے تاکہ وہ Hysteria 2 سے مطابقت رکھیں

#### 1.7.0-alpha.2

* 1.7.0-alpha.1 میں پیدا ہونے والی خرابیاں دور کی گئیں

#### 1.7.0-alpha.1

* TUN ان باؤنڈ کے لیے [روٹس کو مستثنیٰ رکھنے کی سہولت](/configuration/inbound/tun/) شامل کی گئی
* [ان باؤنڈ لسن آپشن](/configuration/shared/listen/) `udp_disable_domain_unmapping` شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

یہ آپشن فعال ہو تو کسی ڈومین کو بھیجی گئی UDP پراکسی درخواست کے جواب میں میپ کیے گئے ڈومین کی جگہ پیکٹ کا اصل ایڈریس بھیجا جائے گا۔

یہ آپشن Surge جیسے کلائنٹس سے مطابقت کے لیے استعمال ہوتا ہے جو ڈومین ایڈریس والے UDP پیکٹ وصول کرنے کی سہولت نہیں رکھتے۔

#### 1.5.5

* Linux پر IPv6 کے لیے `auto_route` کی خرابی دور کی گئی **1**
* Windows اور macOS کے پرانے سسٹمز کے لیے لیگیسی بلڈز شامل کیے گئے **2**
* اصلاحات اور بہتری

**1**:

جب `auto_route` فعال اور `strict_route` غیر فعال ہو تو اب بیرونی IPv6 ایڈریسز سے ڈیوائس تک رسائی حاصل کی جا سکتی ہے۔

**2**:

Go 1.20 کے ساتھ بلڈ کیا گیا۔ یہ Go کا آخری ورژن ہے جو Windows 7، 8، Server 2008، Server 2012 اور macOS 10.13 High Sierra اور 10.14 Mojave پر چلتا ہے۔

#### 1.6.0-rc.4

* اصلاحات اور بہتری

#### 1.6.0-rc.1

* Windows اور macOS کے پرانے سسٹمز کے لیے لیگیسی بلڈز شامل کیے گئے **1**
* اصلاحات اور بہتری

**1**:

Go 1.20 کے ساتھ بلڈ کیا گیا۔ یہ Go کا آخری ورژن ہے جو Windows 7، 8، Server 2008، Server 2012 اور macOS 10.13 High Sierra اور 10.14 Mojave پر چلتا ہے۔

#### 1.6.0-beta.4

* Linux پر IPv6 کے لیے `auto_route` کی خرابی دور کی گئی **1**
* اصلاحات اور بہتری

**1**:

جب `auto_route` فعال اور `strict_route` غیر فعال ہو تو اب بیرونی IPv6 ایڈریسز سے ڈیوائس تک رسائی حاصل کی جا سکتی ہے۔

#### 1.5.4

* arm32 ڈیوائسز پر Clash کیش کے کریش ہونے کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.6.0-beta.3

* پرانا Hysteria پروٹوکول اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**

اصل مصنف سے گفتگو کی بنیاد پر پرانے پروٹوکول (Hysteria 1) کے Brutal CC اور QUIC پروٹوکول کے پیرامیٹرز اپ ڈیٹ کیے گئے تاکہ وہ Hysteria 2 سے مطابقت رکھیں

#### 1.6.0-beta.2

* TLS کے لیے خود دستخط شدہ سرٹیفکیٹ اور کلید کا جوڑا بنانے کی کمانڈ شامل کی گئی
* Hysteria2 کے لیے Brutal کنجیشن کنٹرول اپ ڈیٹ کیا گیا
* arm32 ڈیوائسز پر Clash کیش کے کریش ہونے کا مسئلہ حل کیا گیا
* golang.org/x/net کو v0.17.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.6.0-beta.3

* پرانا Hysteria پروٹوکول اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**

اصل مصنف سے گفتگو کی بنیاد پر پرانے پروٹوکول (Hysteria 1) کے Brutal CC اور QUIC پروٹوکول کے پیرامیٹرز اپ ڈیٹ کیے گئے تاکہ وہ Hysteria 2 سے مطابقت رکھیں

#### 1.6.0-beta.2

* TLS کے لیے خود دستخط شدہ سرٹیفکیٹ اور کلید کا جوڑا بنانے کی کمانڈ شامل کی گئی
* Hysteria2 کے لیے Brutal کنجیشن کنٹرول اپ ڈیٹ کیا گیا
* arm32 ڈیوائسز پر Clash کیش کے کریش ہونے کا مسئلہ حل کیا گیا
* golang.org/x/net کو v0.17.0 پر اپ ڈیٹ کیا گیا
* اصلاحات اور بہتری

#### 1.5.3

* Android 14 کے ساتھ مطابقت کا مسئلہ حل کیا گیا
* اصلاحات اور بہتری

#### 1.6.0-beta.1

* اصلاحات اور بہتری

#### 1.6.0-alpha.5

* Android 14 کے ساتھ مطابقت کا مسئلہ حل کیا گیا
* TUIC اور Hysteria2 کے لیے BBR کنجیشن کنٹرول اپ ڈیٹ کیا گیا **1**
* اصلاحات اور بہتری

**1**:

Golang میں BBR کنجیشن کنٹرول کے کسی بھی موجودہ نفاذ کا نہ جائزہ لیا گیا ہے اور نہ ہی اس کی یونٹ ٹیسٹنگ ہوئی ہے۔ اس اپ ڈیٹ کا مقصد 1.6.0-alpha.1 میں متعارف کرائے گئے نئے نفاذ میں میموری لیک کی خرابی دور کرنا ہے۔ اس سے نئے مسائل بھی پیدا ہو سکتے ہیں۔

#### 1.6.0-alpha.4

* Hysteria2 کے لیے `brutal_debug` آپشن شامل کیا گیا
* اصلاحات اور بہتری

#### 1.5.2

* ہمارا [Apple tvOS کلائنٹ](/clients/apple/) اب App Store پر دستیاب ہے 🍎
* اصلاحات اور بہتری

#### 1.6.0-alpha.3

* اصلاحات اور بہتری

#### 1.6.0-alpha.2

* اصلاحات اور بہتری

#### 1.5.1

* اصلاحات اور بہتری

#### 1.6.0-alpha.1

* TUIC اور Hysteria2 کے لیے BBR کنجیشن کنٹرول اپ ڈیٹ کیا گیا **1**
* quic-go کو v0.39.0 پر اپ ڈیٹ کیا گیا
* gVisor کو 20230814.0 پر اپ ڈیٹ کیا گیا
* اتفاق رائے کے مطابق [فرسودہ خصوصیات](/deprecated/) کو ہٹا دیا گیا
* اصلاحات اور بہتری

**1**:

Golang میں BBR کنجیشن کنٹرول کے کسی بھی موجودہ نفاذ کا نہ جائزہ لیا گیا ہے اور نہ ہی اس کی یونٹ ٹیسٹنگ ہوئی ہے۔ اس اپ ڈیٹ کا مقصد پرانے نفاذ میں متعدد بار ڈیٹا بھیجنے کی خامیاں دور کرنا ہے۔ اس سے نئے مسائل بھی پیدا ہو سکتے ہیں۔

### 1.5.0

* اصلاحات اور بہتری

1.4 کے بعد سے اہم تبدیلیاں:

* TLS کے لیے [ECH سرور](/configuration/shared/tls/) کی سپورٹ شامل کی گئی
* TLS ECH کلائنٹ کی کنفیگریشن بہتر بنائی گئی
* TLS ECH کے لیے کلیدوں کا جوڑا بنانے کی سہولت شامل کی گئی **1**
* QUIC پر مبنی پروٹوکولز کے لیے TLS ECH سپورٹ شامل کی گئی **2**
* HTTP ان باؤنڈ میں `set_system_proxy` آپشن کے لیے KDE سپورٹ شامل کی گئی
* Hysteria2 پروٹوکول کی سپورٹ شامل کی گئی **3**
* `Selector` اور `URLTest` آؤٹ باؤنڈز کے لیے `interrupt_exist_connections` آپشن شامل کیا گیا **4**
* ACME کے ذریعے TLS سرٹیفکیٹ جاری کرنے کے لیے DNS01 چیلنج کی سپورٹ شامل کی گئی **5**
* `merge` کمانڈ شامل کی گئی **6**
* [فرسودہ خصوصیات](/deprecated/) کی نشان دہی کی گئی

**1**:

کمانڈ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

تمام ان باؤنڈز اور آؤٹ باؤنڈز کی سپورٹ موجود ہے، جن میں `Naiveproxy`، `Hysteria[/2]`، `TUIC` اور `V2ray QUIC transport` شامل ہیں۔

**3**:

[Hysteria2 ان باؤنڈ](/configuration/inbound/hysteria2/) اور [Hysteria2 آؤٹ باؤنڈ](/configuration/outbound/hysteria2/) دیکھیں

پروٹوکول کی تفصیل کے لیے [https://v2.hysteria.network](https://v2.hysteria.network) دیکھیں

**4**:

منتخب آؤٹ باؤنڈ بدلنے پر موجودہ کنکشنز منقطع کر دیں۔

یہ ترتیب صرف ان باؤنڈ کنکشنز پر اثر انداز ہوتی ہے۔ اندرونی کنکشنز ہمیشہ منقطع ہوں گے۔

**5**:

صرف `Alibaba Cloud DNS` اور `Cloudflare` کی سپورٹ موجود ہے۔ [ACME فیلڈز](/configuration/shared/tls#acme-فیلڈز-acme-fields) اور [DNS01 چیلنج کی فیلڈز](/configuration/shared/dns01_challenge/) دیکھیں۔

**6**:

یہ کمانڈ کنفیگریشن فائل میں دیے گئے پاتھ بھی پڑھتی ہے اور ان کی جگہ متعلقہ وسائل، مثلاً TLS سرٹیفکیٹ یا SSH کی نجی کلیدیں، براہِ راست کنفیگریشن میں شامل کر دیتی ہے۔

#### 1.5.0-rc.6

* اصلاحات اور بہتری

#### 1.4.6

* اصلاحات اور بہتری

#### 1.5.0-rc.5

* SOCKS5 ان باؤنڈ میں ناقص توثیق کی سیکیورٹی خامی دور کی گئی
* اصلاحات اور بہتری

**سیکیورٹی سے متعلق ہدایت**

اس اپ ڈیٹ میں sing-box کے SOCKS ان باؤنڈ میں ناقص توثیق کی سیکیورٹی خامی دور کی گئی ہے۔ اس خامی کی وجہ سے حملہ آور مخصوص درخواستیں بنا کر صارف کی توثیق کو بائی پاس کر سکتا ہے۔ جن صارفین نے غیر محفوظ ماحول میں صارف کی توثیق والے SOCKS سرورز تک رسائی دے رکھی ہے، انہیں فوری طور پر اپ ڈیٹ کرنے کی ہدایت کی جاتی ہے۔

#### 1.4.5

* SOCKS5 ان باؤنڈ میں ناقص توثیق کی سیکیورٹی خامی دور کی گئی
* اصلاحات اور بہتری

**سیکیورٹی سے متعلق ہدایت**

اس اپ ڈیٹ میں sing-box کے SOCKS ان باؤنڈ میں ناقص توثیق کی سیکیورٹی خامی دور کی گئی ہے۔ اس خامی کی وجہ سے حملہ آور مخصوص درخواستیں بنا کر صارف کی توثیق کو بائی پاس کر سکتا ہے۔ جن صارفین نے غیر محفوظ ماحول میں صارف کی توثیق والے SOCKS سرورز تک رسائی دے رکھی ہے، انہیں فوری طور پر اپ ڈیٹ کرنے کی ہدایت کی جاتی ہے۔

#### 1.5.0-rc.3

* اصلاحات اور بہتری

#### 1.5.0-beta.12

* `merge` کمانڈ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

یہ کمانڈ کنفیگریشن فائل میں دیے گئے پاتھ بھی پڑھتی ہے اور ان کی جگہ متعلقہ وسائل، مثلاً TLS سرٹیفکیٹ یا SSH کی نجی کلیدیں، براہِ راست کنفیگریشن میں شامل کر دیتی ہے۔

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

* ACME کے ذریعے TLS سرٹیفکیٹ جاری کرنے کے لیے DNS01 چیلنج کی سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

صرف `Alibaba Cloud DNS` اور `Cloudflare` کی سپورٹ موجود ہے۔ [ACME فیلڈز](/configuration/shared/tls#acme-فیلڈز-acme-fields) اور [DNS01 چیلنج کی فیلڈز](/configuration/shared/dns01_challenge/) دیکھیں۔

#### 1.5.0-beta.10

* `Selector` اور `URLTest` آؤٹ باؤنڈز کے لیے `interrupt_exist_connections` آپشن شامل کیا گیا **1**
* اصلاحات اور بہتری

**1**:

منتخب آؤٹ باؤنڈ بدلنے پر موجودہ کنکشنز منقطع کر دیں۔

یہ ترتیب صرف ان باؤنڈ کنکشنز پر اثر انداز ہوتی ہے۔ اندرونی کنکشنز ہمیشہ منقطع ہوں گے۔

#### 1.4.3

* اصلاحات اور بہتری

#### 1.5.0-beta.8

* اصلاحات اور بہتری

#### 1.4.2

* اصلاحات اور بہتری

#### 1.5.0-beta.6

* آفیشل Hysteria2 سرور اور کلائنٹ کے ساتھ مطابقت کے مسائل حل کیے گئے
* اصلاحات اور بہتری
* [فرسودہ خصوصیات](/deprecated/) کی نشان دہی کی گئی

#### 1.5.0-beta.3

* اصلاحات اور بہتری
* Hysteria2 کی دستاویزات اپ ڈیٹ کی گئیں **1**

**1**:

`fastOpen=false` یا UDP MTU >= 1200 استعمال کرنے پر آفیشل Hysteria2 سرور اور کلائنٹ سے مطابقت کے مسائل کی نشان دہی کے لیے نوٹس شامل کیے گئے۔

#### 1.5.0-beta.2

* Hysteria2 پروٹوکول کی سپورٹ شامل کی گئی **1**
* اصلاحات اور بہتری

**1**:

[Hysteria2 ان باؤنڈ](/configuration/inbound/hysteria2/) اور [Hysteria2 آؤٹ باؤنڈ](/configuration/outbound/hysteria2/) دیکھیں

پروٹوکول کی تفصیل کے لیے [https://v2.hysteria.network](https://v2.hysteria.network) دیکھیں

#### 1.5.0-beta.1

* TLS کے لیے [ECH سرور](/configuration/shared/tls/) کی سپورٹ شامل کی گئی
* TLS ECH کلائنٹ کی کنفیگریشن بہتر بنائی گئی
* TLS ECH کے لیے کلیدوں کا جوڑا بنانے کی سہولت شامل کی گئی **1**
* QUIC پر مبنی پروٹوکولز کے لیے TLS ECH سپورٹ شامل کی گئی **2**
* HTTP ان باؤنڈ میں `set_system_proxy` آپشن کے لیے KDE سپورٹ شامل کی گئی

**1**:

کمانڈ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

تمام ان باؤنڈز اور آؤٹ باؤنڈز کی سپورٹ موجود ہے، جن میں `Naiveproxy`، `Hysteria`، `TUIC` اور `V2ray QUIC transport` شامل ہیں۔

#### 1.4.1

* اصلاحات اور بہتری

### 1.4.0

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

1.3 کے بعد سے اہم تبدیلیاں:

* TUIC کی سپورٹ شامل کی گئی **1**
* TUIC کلائنٹ کے لیے `udp_over_stream` آپشن شامل کیا گیا **2**
* MultiPath TCP کی سپورٹ شامل کی گئی **3**
* tun ان باؤنڈ کے لیے `include_interface` اور `exclude_interface` آپشنز شامل کیے گئے
* نیٹ ورک دستیاب نہ ہونے یا ڈیوائس کے غیرفعال ہونے پر مقررہ وقفوں سے ہونے والے کام عارضی طور پر روک دیے جاتے ہیں
* Android اور Apple پلیٹ فارمز کے کلائنٹس بہتر بنائے گئے

*1*:

[TUIC ان باؤنڈ](/configuration/inbound/tuic/) اور [TUIC آؤٹ باؤنڈ](/configuration/outbound/tuic/) دیکھیں

**2**:

یہ TUIC کے لیے [UDP اوور TCP پروٹوکول](/configuration/shared/udp-over-tcp/) کی موافقت ہے۔ اس کا مقصد QUIC اسٹریم پر مبنی UDP ریلے موڈ فراہم کرنا ہے جو TUIC میں دستیاب نہیں۔ چونکہ یہ اضافی پروٹوکول ہے، اس لیے سرور کے طور پر آپ کو sing-box یا اس پروٹوکول سے مطابقت رکھنے والا کوئی اور پروگرام استعمال کرنا ہو گا۔

عام UDP پراکسی کے استعمال میں اس موڈ کا کوئی فائدہ نہیں۔ اسے صرف اسٹریم کی صورت میں آنے والی UDP ٹریفک (بنیادی طور پر QUIC اسٹریمز) کو آگے بھیجنے کے لیے استعمال کرنا چاہیے۔

*3*:

اس کے لیے sing-box کو Go 1.21 کے ساتھ کمپائل کرنا ضروری ہے۔

#### 1.4.0-rc.3

* اصلاحات اور بہتری

#### 1.4.0-rc.2

* اصلاحات اور بہتری

#### 1.4.0-rc.1

* TUIC میں UDP کی خرابی دور کی گئی

#### 1.4.0-beta.6

* TUIC کلائنٹ کے لیے `udp_over_stream` آپشن شامل کیا گیا **1**
* tun ان باؤنڈ کے لیے `include_interface` اور `exclude_interface` آپشنز شامل کیے گئے
* اصلاحات اور بہتری

**1**:

یہ TUIC کے لیے [UDP اوور TCP پروٹوکول](/configuration/shared/udp-over-tcp/) کی موافقت ہے۔ اس کا مقصد QUIC اسٹریم پر مبنی UDP ریلے موڈ فراہم کرنا ہے جو TUIC میں دستیاب نہیں۔ چونکہ یہ اضافی پروٹوکول ہے، اس لیے سرور کے طور پر آپ کو sing-box یا اس پروٹوکول سے مطابقت رکھنے والا کوئی اور پروگرام استعمال کرنا ہو گا۔

عام UDP پراکسی کے استعمال میں اس موڈ کا کوئی فائدہ نہیں۔ اسے صرف اسٹریم کی صورت میں آنے والی UDP ٹریفک (بنیادی طور پر QUIC اسٹریمز) کو آگے بھیجنے کے لیے استعمال کرنا چاہیے۔

#### 1.4.0-beta.5

* اصلاحات اور بہتری

#### 1.4.0-beta.4

* گرافیکل کلائنٹس میں گروپ کے کھلے یا سمٹے ہونے کی حالت محفوظ رہتی ہے
* اصلاحات اور بہتری

#### 1.4.0-beta.3

* اصلاحات اور بہتری

#### 1.4.0-beta.2

* MultiPath TCP کی سپورٹ شامل کی گئی **1**
* اپ اسٹریم تبدیلیوں کی وجہ سے Go 1.18 اور 1.19 کے لیے QUIC کی سپورٹ ختم کر دی گئی
* اصلاحات اور بہتری

*1*:

اس کے لیے sing-box کو Go 1.21 کے ساتھ کمپائل کرنا ضروری ہے۔

#### 1.4.0-beta.1

* TUIC کی سپورٹ شامل کی گئی **1**
* نیٹ ورک دستیاب نہ ہونے یا ڈیوائس کے غیرفعال ہونے پر مقررہ وقفوں سے ہونے والے کام عارضی طور پر روک دیے جاتے ہیں
* اصلاحات اور بہتری

*1*:

[TUIC ان باؤنڈ](/configuration/inbound/tuic/) اور [TUIC آؤٹ باؤنڈ](/configuration/outbound/tuic/) دیکھیں

#### 1.3.6

* اصلاحات اور بہتری

#### 1.3.5

* اصلاحات اور بہتری
* [Apple tvOS](/clients/apple/) کے لیے ہماری کلائنٹ ایپس متعارف کرائی گئیں **1**
* Android کلائنٹ میں ہر ایپ کے لیے الگ پراکسی اور ایپ انسٹال یا اپ ڈیٹ ہونے پر کارروائی شروع کرنے کی سہولت شامل کی گئی
* Android/iOS/macOS کلائنٹس کے لیے پروفائل شیئر کرنے کی سہولت شامل کی گئی

**1**:

tvOS 17 کی شرط کی وجہ سے فی الحال ایپ کو App Store میں جمع نہیں کرایا جا سکتا ہے۔ اسے صرف TestFlight سے ڈاؤن لوڈ کیا جا سکتا ہے۔

#### 1.3.4

* اصلاحات اور بہتری
* اب ہم [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) پر بھی دستیاب ہیں اور ہمیشہ مفت رہیں گے! خیال رہے کہ زیادہ سخت اور سست جائزے کی وجہ سے اسٹور کے ورژن دیر سے جاری ہوں گے۔
* ہم نے macOS کلائنٹ کا اسٹینڈ الون ورژن بنایا ہے (اصل Application Extension کی تقسیم کے لیے App Store ضروری ہے)۔ آپ اسے ریلیز کی فائلوں میں سے SFM-version-universal.zip کے نام سے ڈاؤن لوڈ کر سکتے ہیں۔

#### 1.3.3

* اصلاحات اور بہتری

#### 1.3.1-rc.1

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3.1-beta.3

* [iOS کے لیے ہماری نئی کلائنٹ ایپ](/clients/apple/) اور [macOS](/clients/apple/) کے لیے کلائنٹ ایپ متعارف کرائی گئیں **1**
* اصلاحات اور بہتری

**1**:

TestFlight کا پرانا لنک اور ایپ اب کارآمد نہیں ہیں۔

#### 1.3.1-beta.2

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3.1-beta.1

* اصلاحات اور بہتری

### 1.3.0

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

1.2 کے بعد سے اہم تبدیلیاں:

* [FakeIP](/configuration/dns/fakeip/) کی سپورٹ شامل کی گئی **1**
* ملٹی پلیکس کو بہتر بنایا گیا **2**
* [DNS ریورس میپنگ](/configuration/dns#reverse_mapping) کی سپورٹ شامل کی گئی
* DNS اصولوں کے لیے `rewrite_ttl` ایکشن شامل کیا گیا
* Clash API میں `store_fakeip` آپشن شامل کیا گیا
* [WireGuard](/configuration/outbound/wireguard#peers) آؤٹ باؤنڈ کے لیے متعدد پیئرز کی سپورٹ شامل کی گئی
* لوپ بیک کا پتا لگانے کی سہولت شامل کی گئی
* Clash API میں Clash.Meta API کے ساتھ مطابقت شامل کی گئی
* اگر Clash کے لیے متعین `external_ui` ڈائریکٹری خالی ہو تو بطور ڈیفالٹ Yacd-meta ڈاؤن لوڈ کیا جاتا ہے
* HTTP آؤٹ باؤنڈ میں پاتھ اور ہیڈرز کے آپشنز شامل کیے گئے
* نیٹ ورک میں تبدیلی کے بعد URLTest کے ذریعے دوبارہ جانچ کی جاتی ہے
* iOS کے لیے `system` tun اسٹیک کی خرابی دور کی گئی
* Android/iOS کے نیٹ ورک مانیٹر کی خرابی دور کی گئی
* VLESS اور XUDP پروٹوکول اپ ڈیٹ کیے گئے
* splice کو Clash API جیسے ٹریفک کے اعداد و شمار جمع کرنے والے سسٹمز کے ساتھ قابلِ استعمال بنایا گیا
* غیرفعال کنکشنز کے لیے میموری کا استعمال نمایاں طور پر کم کیا گیا
* DNS کیشنگ بہتر بنائی گئی
* DNS کے لیے `independent_cache` [آپشن](/configuration/dns#independent_cache) شامل کیا گیا
* Shadowsocks کلائنٹ نئے سرے سے لکھا گیا
* VLESS آؤٹ باؤنڈ کے لیے ملٹی پلیکس کی سپورٹ شامل کی گئی
* سسٹم کے tun اسٹیک کو چلانے کے لیے Windows فائر وال کے اصول خود بخود شامل کیے جاتے ہیں
* ShadowTLS کلائنٹ میں TLS 1.2 کی سپورٹ کا مسئلہ حل کیا گیا
* Clash کیش فائل کے لیے `cache_id` [آپشن](/configuration/experimental/cache-file/#cache_id) شامل کیا گیا
* Android کے لیے `local` DNS ٹرانسپورٹ کی خرابی دور کی گئی

*1*:

مزید معلومات کے لیے [اکثر پوچھے گئے سوالات](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) دیکھیں۔

*2*:

نیا `h2mux` ملٹی پلیکس پروٹوکول اور `padding` ملٹی پلیکس آپشن شامل کیا گیا۔ [ملٹی پلیکس](/configuration/shared/multiplex/) دیکھیں۔

#### 1.3-rc2

* Android کے لیے `local` DNS ٹرانسپورٹ کی خرابی دور کی گئی
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3-rc1

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3-beta14

* اصلاحات اور بہتری

#### 1.3-beta13

* fakeip ڈومینز ریزولو کرنے کا مسئلہ حل کیا گیا  **1**
* L3 روٹنگ فرسودہ قرار دی گئی
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

**1**:

اگر کنکشن کی منزل کا ایڈریس fakeip سے حاصل ہوا ہو تو ایسے DNS اصول نظر انداز کیے جائیں گے جن میں سرور کی قسم fakeip ہے۔

#### 1.3-beta12

* سسٹم کے tun اسٹیک کو چلانے کے لیے Windows فائر وال کے اصول خود بخود شامل کیے جاتے ہیں
* ShadowTLS کلائنٹ میں TLS 1.2 کی سپورٹ کا مسئلہ حل کیا گیا
* Clash کیش فائل کے لیے `cache_id` [آپشن](/configuration/experimental/cache-file/#cache_id) شامل کیا گیا
* اصلاحات اور بہتری

#### 1.3-beta11

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3-beta10

* براہِ راست کاپی کرنے کا طریقہ بہتر بنایا گیا **1**
* DNS کیشنگ بہتر بنائی گئی
* DNS کے لیے `independent_cache` [آپشن](/configuration/dns#independent_cache) شامل کیا گیا
* Shadowsocks کلائنٹ نئے سرے سے لکھا گیا **2**
* VLESS آؤٹ باؤنڈ کے لیے ملٹی پلیکس کی سپورٹ شامل کی گئی
* WireGuard کے gVisor TCP کنکشنز کے لیے TCP کیپ الائیو سیٹ کیا گیا
* اصلاحات اور بہتری

**1**:

* splice کو Clash API جیسے ٹریفک کے اعداد و شمار جمع کرنے والے سسٹمز کے ساتھ قابلِ استعمال بنایا گیا
* غیرفعال کنکشنز کے لیے میموری کا استعمال نمایاں طور پر کم کیا گیا

**2**:

کارکردگی بہتر بنائی گئی اور میموری کا استعمال کم کیا گیا۔

#### 1.3-beta9

* ملٹی پلیکس کو بہتر بنایا گیا **1**
* اصلاحات اور بہتری

*1*:

نیا `h2mux` ملٹی پلیکس پروٹوکول اور `padding` ملٹی پلیکس آپشن شامل کیا گیا۔ [ملٹی پلیکس](/configuration/shared/multiplex/) دیکھیں۔

#### 1.2.6

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3-beta8

* iOS کے لیے `system` tun اسٹیک کی خرابی دور کی گئی
* Android/iOS کے نیٹ ورک مانیٹر کی خرابی دور کی گئی
* VLESS اور XUDP پروٹوکول اپ ڈیٹ کیے گئے **1**
* اصلاحات اور بہتری

*1*:

اگر vision فلو فعال ہو تو یہ اپ ڈیٹ VLESS میں XUDP کے پچھلے ورژن سے مطابقت نہیں رکھتی۔

#### 1.3-beta7

* HTTP آؤٹ باؤنڈ کے لیے `path` اور `headers` آپشنز شامل کیے گئے
* Shadowsocks کے پرانے AEAD ان باؤنڈ میں متعدد صارفین کی سپورٹ شامل کی گئی
* اصلاحات اور بہتری

#### 1.2.4

* اصلاحات اور بہتری

#### 1.3-beta6

* WireGuard میں دوبارہ کنکشن قائم کرنے کا مسئلہ حل کیا گیا
* نیٹ ورک میں تبدیلی کے بعد URLTest کے ذریعے دوبارہ جانچ کی جاتی ہے
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3-beta5

* Clash API میں Clash.Meta API کے ساتھ مطابقت شامل کی گئی
* اگر Clash کے لیے متعین `external_ui` ڈائریکٹری خالی ہو تو بطور ڈیفالٹ Yacd-meta ڈاؤن لوڈ کیا جاتا ہے
* HTTP آؤٹ باؤنڈ میں پاتھ اور ہیڈرز کے آپشنز شامل کیے گئے
* اصلاحات اور بہتری

#### 1.3-beta4

* خرابیاں دور کی گئیں

#### 1.3-beta2

* اگر Clash کے لیے متعین `external_ui` ڈائریکٹری خالی ہو تو clash-dashboard ڈاؤن لوڈ کیا جاتا ہے
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.3-beta1

* [DNS ریورس میپنگ](/configuration/dns#reverse_mapping) کی سپورٹ شامل کی گئی
* [L3 روٹنگ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) کی سپورٹ شامل کی گئی **1**
* DNS اصولوں کے لیے `rewrite_ttl` ایکشن شامل کیا گیا
* [FakeIP](/configuration/dns/fakeip/) کی سپورٹ شامل کی گئی **2**
* Clash API میں `store_fakeip` آپشن شامل کیا گیا
* [WireGuard](/configuration/outbound/wireguard#peers) آؤٹ باؤنڈ کے لیے متعدد پیئرز کی سپورٹ شامل کی گئی
* لوپ بیک کا پتا لگانے کی سہولت شامل کی گئی

*1*:

فی الحال اس کی مدد سے آپ [کنکشنز کو براہِ راست WireGuard کی طرف روٹ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) کر سکتے ہیں یا IP کی سطح پر کنکشنز کو بلاک کر سکتے ہیں۔

*2*:

مزید معلومات کے لیے [اکثر پوچھے گئے سوالات](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) دیکھیں۔

#### 1.2.3

* ہماری [نئی Android کلائنٹ ایپ](/clients/android/) متعارف کرائی گئی
* UDP میں ڈومین پر مبنی منزلوں کے لیے NAT بہتر بنایا گیا
* Reality پروٹوکول اپ ڈیٹ کیا گیا
* DNS جواب کے لیے TTL کا حساب درست کیا گیا
* V2Ray HTTP ٹرانسپورٹ کی مطابقت کا مسئلہ حل کیا گیا
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.2.2

* DNS اصول میں `any` آؤٹ باؤنڈ قبول کیا جانے لگا **1**
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

*1*:

اب آپ تمام سرور ڈومینز کو `domain` اصول میں درج کرنے کے بجائے سرور ایڈریس کی کوئریز کی شناخت کے لیے `any` آؤٹ باؤنڈ اصول استعمال کر سکتے ہیں۔

#### 1.2.1

* V2Ray HTTP ٹرانسپورٹ کی درخواست میں ڈیفالٹ ہوسٹ غائب ہونے کا مسئلہ حل کیا گیا
* macOS پر tun شروع یا بند ہونے پر DNS کیش صاف کیا جاتا ہے
* tun کی DNS ہائی جیکنگ اور systemd-resolved کے درمیان مطابقت کا مسئلہ حل کیا گیا

### 1.2.0

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

1.1 کے بعد سے اہم تبدیلیاں:

* ہماری [نئی iOS کلائنٹ ایپ](/clients/apple/) متعارف کرائی گئی
* [UDP اوور TCP پروٹوکول کا ورژن 2](/configuration/shared/udp-over-tcp/) متعارف کرایا گیا
* tun ان باؤنڈ کے لیے [پلیٹ فارم کے آپشنز](/configuration/inbound/tun#platform) شامل کیے گئے
* [ShadowTLS پروٹوکول v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) شامل کیا گیا
* [VLESS سرور](/configuration/inbound/vless/) اور [vision](/configuration/outbound/vless#flow) کی سپورٹ شامل کی گئی
* [Reality TLS](/configuration/shared/tls/) کی سپورٹ شامل کی گئی
* [NTP سروس](/configuration/ntp/) شامل کی گئی
* [DHCP DNS سرور](/configuration/dns/server/) کی سپورٹ شامل کی گئی
* SSH میں [ہوسٹ کی کلید کی توثیق](/configuration/outbound/ssh/) کی سہولت شامل کی گئی
* [query_type](/configuration/dns/rule/) DNS اصول آئٹم کا اضافہ
* V2Ray ٹرانسپورٹ کے لیے فال بیک کی سپورٹ شامل کی گئی
* HTTP پر مبنی V2Ray ٹرانسپورٹس کے لیے حسبِ ضرورت TLS سرور کی سپورٹ شامل کی گئی
* HTTP پر مبنی V2Ray ٹرانسپورٹس کی حالت جانچنے کی سہولت شامل کی گئی
* متعدد کنفیگریشنز کی سپورٹ شامل کی گئی

#### 1.2-rc1

* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.2-beta10

* متعدد کنفیگریشنز کی سپورٹ شامل کی گئی **1**
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

*1*:

اب آپ `--config` یا `-c` پیرامیٹر کئی بار دے سکتے ہیں یا کسی ڈائریکٹری کی تمام کنفیگریشن فائلیں لوڈ کرنے کے لیے نیا پیرامیٹر `--config-directory` یا `-C` استعمال کر سکتے ہیں۔

لوڈ کی گئی کنفیگریشن فائلیں نام کے لحاظ سے ترتیب دی جاتی ہیں۔ اگر آپ ان کے ضم ہونے کی ترتیب خود طے کرنا چاہتے ہیں تو فائل کے نام کے شروع میں عدد لگا دیں۔

#### 1.1.7

* VMess سرور کا استحکام بہتر بنایا گیا
* Windows پر `auto_detect_interface` کی جانب سے ڈیفالٹ انٹرفیس کی غلط شناخت کا مسئلہ حل کیا گیا
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.2-beta9

* [UDP اوور TCP پروٹوکول کا ورژن 2](/configuration/shared/udp-over-tcp/) متعارف کرایا گیا
* HTTP پر مبنی V2Ray ٹرانسپورٹس کی حالت جانچنے کی سہولت شامل کی گئی
* Reality TLS کنفیگریشن میں short_id کی لمبائی کی حد ہٹا دی گئی
* خرابیاں دور کی گئیں اور انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.2-beta8

* Reality اور uTLS لائبریریاں اپ ڈیٹ کی گئیں
* Windows پر `auto_detect_interface` کی جانب سے ڈیفالٹ انٹرفیس کی غلط شناخت کا مسئلہ حل کیا گیا

#### 1.2-beta7

* VLESS کے vision ذیلی پروٹوکول اور Xray-core کلائنٹ کے درمیان مطابقت کا مسئلہ حل کیا گیا
* VMess سرور کا استحکام بہتر بنایا گیا

#### 1.2-beta6

* ہماری [نئی iOS کلائنٹ ایپ](/clients/apple/) متعارف کرائی گئی
* tun ان باؤنڈ کے لیے [پلیٹ فارم کے آپشنز](/configuration/inbound/tun#platform) شامل کیے گئے
* HTTP پر مبنی V2Ray ٹرانسپورٹس کے لیے حسبِ ضرورت TLS سرور کی سپورٹ شامل کی گئی
* generate کمانڈز شامل کی گئیں
* VLESS میں XUDP بطور ڈیفالٹ فعال کیا گیا
* Reality سرور اپ ڈیٹ کیا گیا
* vision پروٹوکول اپ ڈیٹ کیا گیا
* [VLESS سرور میں صارف کا فلو](/configuration/inbound/vless#usersflow) درست کیا گیا
* خرابیوں کی اصلاح
* انحصاری پیکیجز اپ ڈیٹ کیے گئے

#### 1.2-beta5

* [VLESS سرور](/configuration/inbound/vless/) اور [vision](/configuration/outbound/vless#flow) کی سپورٹ شامل کی گئی
* [Reality TLS](/configuration/shared/tls/) کی سپورٹ شامل کی گئی
* نجی ایڈریس کی مماثلت جانچنے کا مسئلہ حل کیا گیا

#### 1.1.6

* VMess کی درخواست بہتر بنائی گئی
* Linux پر IPv6 ری ڈائریکٹ کا مسئلہ حل کیا گیا
* GeoIP میں private کی مماثلت جانچنے کا مسئلہ حل کیا گیا
* Hysteria کے UDP پیغام کو پارس کرنے کا مسئلہ حل کیا گیا
* SOCKS میں کنکشن کی درخواست کا جواب درست کیا گیا
* ٹرانسپورٹ فعال ہونے پر VMess ہیڈر کا تحفظ غیر فعال کر دیا جاتا ہے
* QUIC v2 کا ورژن نمبر اور ابتدائی سالٹ اپ ڈیٹ کیے گئے

#### 1.2-beta4

* [NTP سروس](/configuration/ntp/) شامل کی گئی
* ShadowTLS کے لیے متعدد سرور ناموں اور متعدد صارفین کی سپورٹ شامل کی گئی
* ShadowTLS v3 کے لیے سخت موڈ کی سپورٹ شامل کی گئی
* ShadowTLS v3 کے لیے uTLS کی سپورٹ شامل کی گئی

#### 1.2-beta3

* QUIC v2 کا ورژن نمبر اور ابتدائی سالٹ اپ ڈیٹ کیے گئے
* ShadowTLS v3 کے نفاذ کی خرابی دور کی گئی

#### 1.2-beta2

* [ShadowTLS پروٹوکول v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) شامل کیا گیا
* V2Ray ٹرانسپورٹ کے لیے فال بیک کی سپورٹ شامل کی گئی
* Hysteria کے UDP پیغام کو پارس کرنے کا مسئلہ حل کیا گیا
* SOCKS میں کنکشن کی درخواست کا جواب درست کیا گیا
* ٹرانسپورٹ فعال ہونے پر VMess ہیڈر کا تحفظ غیر فعال کر دیا جاتا ہے

#### 1.2-beta1

* [DHCP DNS سرور](/configuration/dns/server/) کی سپورٹ شامل کی گئی
* SSH میں [ہوسٹ کی کلید کی توثیق](/configuration/outbound/ssh/) کی سہولت شامل کی گئی
* [query_type](/configuration/dns/rule/) DNS اصول آئٹم کا اضافہ
* V2Ray میں [صارف کے اعداد و شمار](/configuration/experimental/v2ray-api/#statsusers) کے لیے API شامل کی گئی
* Clash میں DNS کوئری کے لیے نئی API شامل کی گئی
* VMess کی درخواست بہتر بنائی گئی
* Linux پر IPv6 ری ڈائریکٹ کا مسئلہ حل کیا گیا
* GeoIP میں private کی مماثلت جانچنے کا مسئلہ حل کیا گیا

#### 1.1.5

* Go 1.20 کی سپورٹ شامل کی گئی
* ان باؤنڈ کی ڈیفالٹ DF قدر درست کی گئی
* Naive ان باؤنڈ کے لیے auth_user روٹ درست کیا گیا
* gRPC لائٹ ہیڈر درست کیا گیا
* روٹ اصولوں میں ڈومین کے بڑے اور چھوٹے حروف کا فرق نظر انداز کیا جاتا ہے

#### 1.1.4

* DNS لاگ درست کیا گیا
* h2 کنکشن بند ہونے کے بعد اس پر ڈیٹا لکھنے کا مسئلہ حل کیا گیا
* سادہ IPv6 ایڈریس سے UDP DNS ٹرانسپورٹ بنانے کا مسئلہ حل کیا گیا

#### 1.1.2

* HTTP پراکسی کی توثیق کا مسئلہ حل کیا گیا
* اسٹریم پیکٹ کنکشن سے صارف کی شناخت کا مسئلہ حل کیا گیا
* DNS جواب کا TTL درست کیا گیا
* پیکٹ کنکشن کو اوور رائیڈ کرنے کا مسئلہ حل کیا گیا
* سسٹم پراکسی کی بائی پاس فہرست کو اوور رائیڈ کرنا بند کر دیا گیا
* DNS لاگ بہتر بنایا گیا

#### 1.1.1

* ACME کنفیگریشن درست کی گئی
* VMess پیکٹ کنکشن کی خرابی دور کی گئی
* quic-go میں DF سیٹ کرنے کی خرابی کا پیغام چھپا دیا گیا

#### 1.1

* Clash کیش بند کرنے کا مسئلہ حل کیا گیا

1.0 کے بعد سے اہم تبدیلیاں:

* Android VPNService کے ساتھ استعمال کی سہولت شامل کی گئی
* WireGuard آؤٹ باؤنڈ کے لیے tun سپورٹ شامل کی گئی
* سسٹم tun اسٹیک شامل کیا گیا
* کنفیگریشن میں تبصرے فلٹر کرنے کی سہولت شامل کی گئی
* پراکسی پروٹوکول کا ہیڈر اختیاری رکھنے کا آپشن شامل کیا گیا
* Clash موڈ اور اس کی حالت محفوظ رکھنے کی سہولت شامل کی گئی
* آؤٹ باؤنڈ TLS آپشنز میں TLS ECH اور uTLS کی سپورٹ شامل کی گئی
* بلٹ ان simple-obfs اور v2ray-plugin شامل کیے گئے
* ShadowsocksR آؤٹ باؤنڈ شامل کیا گیا
* VLESS آؤٹ باؤنڈ اور XUDP شامل کیے گئے
* Hysteria کے TCP ہینڈ شیک کے جواب کا انتظار ختم کر دیا گیا
* تمام ان باؤنڈز کے لیے V2Ray mux کی سپورٹ شامل کی گئی
* VMess کے لیے XUDP کی سپورٹ شامل کی گئی
* WebSocket رائٹر کو بہتر بنایا گیا
* tproxy میں ڈیٹا واپس لکھنے کا طریقہ بہتر بنایا گیا
* Windows میں متعدد نیٹ ورک انٹرفیس پر معمول کے DNS ریزولوشن سے ہونے والا DNS لیک درست کیا گیا
* sniff_timeout لسن آپشن شامل کیا گیا
* tun کے لیے حسبِ ضرورت روٹس کی سپورٹ شامل کی گئی
* WireGuard کے مخصوص بائٹس اپنی مرضی سے سیٹ کرنے کا آپشن شامل کیا گیا
* bind_address کو IPv4 اور IPv6 کے لیے الگ الگ کر دیا گیا
* ShadowTLS v1 اور v2 کی سپورٹ شامل کی گئی

#### 1.1-rc1

* h2 سرور کی TLS کنفیگریشن درست کی گئی
* متعدد صارفین والے Shadowsocks ان باؤنڈ میں غلط طریقہ درج کرنے پر کریش کا مسئلہ حل کیا گیا
* UDP پر سننے کا مسئلہ حل کیا گیا
* macOS پر غلط پیکٹ کی جانچ کا مسئلہ حل کیا گیا

#### 1.1-beta18

* ShadowTLS سرور کا فعال جانچ پڑتال کے خلاف تحفظ بہتر بنایا گیا **1**

**1**:

`fallback_after` آپشن ہٹا دیا گیا ہے۔

#### 1.1-beta17

* ShadowTLS سرور کی خرابی دور کی گئی **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) آپشن شامل کیا گیا۔

#### 1.0.7

* x/h2 میں وقت کی نئی حد کی سپورٹ شامل کی گئی
* کاپی پائپ کی خرابی دور کی گئی
* xplus پیکٹ کو ڈی کرپٹ کرنے کا مسئلہ حل کیا گیا
* macOS Ventura پر پروسیس کے نام کی مماثلت جانچنے کا مسئلہ حل کیا گیا
* smux کیپ الائیو کی خرابی دور کی گئی
* VMess درخواست کا بفر درست کیا گیا
* h2c ٹرانسپورٹ کی خرابی دور کی گئی
* Tor میں GeoIP کی خرابی دور کی گئی
* mux کلائنٹ کے لیے UDP کنکشن کا مسئلہ حل کیا گیا
* DNS ٹرانسپورٹ کی ڈیفالٹ حکمتِ عملی درست کی گئی

#### 1.1-beta16

* ShadowTLS سرور کو بہتر بنایا گیا
* DNS ٹرانسپورٹ کی ڈیفالٹ حکمتِ عملی درست کی گئی
* uTLS کو v1.2.0 پر اپ ڈیٹ کیا گیا

#### 1.1-beta15

* x/h2 میں وقت کی نئی حد کی سپورٹ شامل کی گئی
* mux کلائنٹ کے لیے UDP کنکشن کا مسئلہ حل کیا گیا
* DNS بفر درست کیا گیا
* QUIC پر DNS کی دوبارہ کوشش کا مسئلہ حل کیا گیا
* TLS کنفیگریشن بنانے کا مسئلہ حل کیا گیا
* WebSocket کا ALPN درست کیا گیا
* Tor میں GeoIP کی خرابی دور کی گئی

#### 1.1-beta14

* Hysteria ان باؤنڈ میں متعدد صارفین کی سپورٹ شامل کی گئی **1**
* معیاری gRPC کے لیے حسبِ ضرورت TLS کلائنٹ کی سپورٹ شامل کی گئی
* smux کیپ الائیو کی خرابی دور کی گئی
* VMess درخواست کا بفر درست کیا گیا
* ڈیفالٹ مقامی DNS سرور کا طرزِ عمل درست کیا گیا
* h2c ٹرانسپورٹ کی خرابی دور کی گئی

*1*:

`auth` اور `auth_str` فیلڈز کی جگہ `users` فیلڈ نے لے لی ہے۔

#### 1.1-beta13

* WireGuard آؤٹ باؤنڈ میں ورکرز کی تعداد اپنی مرضی سے مقرر کرنے کا آپشن شامل کیا گیا
* bind_address کو IPv4 اور IPv6 کے لیے الگ الگ کر دیا گیا
* WFP سے متعلق کارروائیاں اسٹرکٹ روٹ میں منتقل کر دی گئیں
* WireGuard آؤٹ باؤنڈ بند کرنے پر پینک کا مسئلہ حل کیا گیا
* macOS Ventura پر پروسیس کے نام کی مماثلت جانچنے کا مسئلہ حل کیا گیا
* @HyNetwork نے QUIC کنکشن کی منتقلی کا مسئلہ حل کیا
* @HyNetwork نے QUIC کلائنٹ کے SNI کو سنبھالنے کا مسئلہ حل کیا

#### 1.1-beta12

* uTLS کنفیگریشن درست کی گئی
* quic-go کو v0.30.0 پر اپ ڈیٹ کیا گیا
* cloudflare-tls کو go1.18.7 پر اپ ڈیٹ کیا گیا

#### 1.1-beta11

* WireGuard کے مخصوص بائٹس اپنی مرضی سے سیٹ کرنے کا آپشن شامل کیا گیا
* ShadowTLS v2 کی خرابی دور کی گئی
* h3 DNS ٹرانسپورٹ کی خرابی دور کی گئی
* کاپی پائپ کی خرابی دور کی گئی
* xplus پیکٹ کو ڈی کرپٹ کرنے کا مسئلہ حل کیا گیا
* V2Ray API کی خرابی دور کی گئی
* نیٹ ورک دستیاب نہ ہونے پر خرابی کا پیغام چھپا دیا گیا
* مقامی DNS ٹرانسپورٹ بہتر بنائی گئی

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) لسن آپشن شامل کیا گیا
* tun کے لیے [حسبِ ضرورت روٹس](/configuration/inbound/tun#inet4_route_address) کی سپورٹ شامل کی گئی **1**
* انٹرفیس مانیٹر کی خرابی دور کی گئی
* WebSocket میں بفر کے شروع میں مختص جگہ درست کی گئی
* uTLS ہینڈ شیک کا مسئلہ حل کیا گیا
* SSH آؤٹ باؤنڈ کی خرابی دور کی گئی
* حصوں میں تقسیم شدہ QUIC ClientHello کی اسنفنگ کا مسئلہ حل کیا گیا
* Hysteria کے لیے DF درست کیا گیا
* Naive میں اوور فلو کا مسئلہ حل کیا گیا
* UDP کنکشن قائم کرنے سے پہلے منزل کی جانچ کی جاتی ہے
* uTLS کو v1.1.5 پر اپ ڈیٹ کیا گیا
* tfo-go کو v2.0.2 پر اپ ڈیٹ کیا گیا
* fsnotify کو v1.6.0 پر اپ ڈیٹ کیا گیا
* grpc کو v1.50.1 پر اپ ڈیٹ کیا گیا

*1*:

Windows سے `strict_route` ہٹا دیا گیا ہے۔

#### 1.0.6

* SSH آؤٹ باؤنڈ کی خرابی دور کی گئی
* حصوں میں تقسیم شدہ QUIC ClientHello کی اسنفنگ کا مسئلہ حل کیا گیا
* Naive میں اوور فلو کا مسئلہ حل کیا گیا
* UDP کنکشن قائم کرنے سے پہلے منزل کی جانچ کی جاتی ہے

#### 1.1-beta9

* Windows پر روٹنگ کا مسئلہ حل کیا گیا **1**
* [V2Ray کے اعداد و شمار کی API](/configuration/experimental/v2ray-api/) شامل کی گئی
* ShadowTLS v2 کی سپورٹ شامل کی گئی **2**
* اصلاحات اور بہتری

**1**:

* Windows میں [متعدد نیٹ ورک انٹرفیس پر معمول کے DNS ریزولوشن](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) سے ہونے والا DNS لیک درست کیا گیا
* شروع یا بند ہوتے وقت Windows کا DNS کیش صاف کیا جاتا ہے

**2**:

[ShadowTLS ان باؤنڈ](/configuration/inbound/shadowtls#version) اور [ShadowTLS آؤٹ باؤنڈ](/configuration/outbound/shadowtls#version) دیکھیں

#### 1.1-beta8

* بند کرتے وقت لیک ہونے کا مسئلہ حل کیا گیا
* WebSocket رائٹر کو بہتر بنایا گیا
* tproxy میں ڈیٹا واپس لکھنے کا طریقہ بہتر بنایا گیا
* 4in6 کی پروسیسنگ بہتر بنائی گئی
* Shadowsocks پلگ انز کی خرابیاں دور کی گئیں
* ٹرانسپورٹ کنکشن میں ماخذ کا ایڈریس غائب ہونے کا مسئلہ حل کیا گیا
* FQDN کے ساتھ SOCKS5 آؤٹ باؤنڈ کنکشن کا مسئلہ حل کیا گیا
* grpc-go سے ماخذ کا ایڈریس پڑھنے کا مسئلہ حل کیا گیا

#### 1.0.5

* ٹرانسپورٹ کنکشن میں ماخذ کا ایڈریس غائب ہونے کا مسئلہ حل کیا گیا
* FQDN کے ساتھ SOCKS5 آؤٹ باؤنڈ کنکشن کا مسئلہ حل کیا گیا
* grpc-go سے ماخذ کا ایڈریس پڑھنے کا مسئلہ حل کیا گیا

#### 1.1-beta7

* VMess ان باؤنڈ کے لیے V2Ray mux اور XUDP کی سپورٹ شامل کی گئی
* VMess آؤٹ باؤنڈ کے لیے XUDP کی سپورٹ شامل کی گئی
* ڈائریکٹ آؤٹ باؤنڈ پر DF بطور ڈیفالٹ غیر فعال کر دیا گیا
* 1.1-beta6 کی خرابیاں دور کی گئیں

#### 1.1-beta6

* [URLTest آؤٹ باؤنڈ](/configuration/outbound/urltest/) شامل کیا گیا
* 1.1-beta5 کی خرابیاں دور کی گئیں

#### 1.1-beta5

* version کمانڈ کے آؤٹ پٹ میں ٹیگز شامل کیے گئے
* Clash کے استقبالیہ پیغام کو بیرونی یوزر انٹرفیس کی طرف ری ڈائریکٹ کیا گیا
* ShadowsocksR کا نفاذ Clash میں منتقل کر دیا گیا
* gVisor کو اختیاری بنا دیا گیا **1**
* miekg/dns استعمال کرنے کے لیے کوڈ کی تنظیم نو کی گئی
* بائنڈ کنٹرول کی تنظیم نو کی گئی
* go1.18 پر بلڈ کا مسئلہ حل کیا گیا
* Clash کے store-selected کی خرابی دور کی گئی
* gRPC کنکشن بند کرنے کا مسئلہ حل کیا گیا
* پورٹ کے اصول کی مماثلت جانچنے کی منطق درست کی گئی
* Clash API میں پراکسی کی قسم درست کی گئی

*1*:

بلڈ ٹیگ `no_gvisor` کی جگہ `with_gvisor` نے لے لی ہے۔

ڈیفالٹ tun اسٹیک تبدیل کر کے system کر دیا گیا ہے۔

#### 1.0.4

* gRPC کنکشن بند کرنے کا مسئلہ حل کیا گیا
* پورٹ کے اصول کی مماثلت جانچنے کی منطق درست کی گئی
* Clash API میں پراکسی کی قسم درست کی گئی

#### 1.1-beta4

* simple-obfs اور v2ray-plugin کو بلٹ ان [Shadowsocks پلگ انز](/configuration/outbound/shadowsocks#plugin) کے طور پر شامل کیا گیا
* [ShadowsocksR آؤٹ باؤنڈ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) شامل کیا گیا
* [VLESS آؤٹ باؤنڈ اور XUDP](/configuration/outbound/vless/) شامل کیے گئے
* Hysteria کے TCP ہینڈ شیک کے جواب کا انتظار ختم کر دیا گیا
* SOCKS4 کلائنٹ کی خرابی دور کی گئی
* Hysteria ان باؤنڈ کی خرابی دور کی گئی
* بیک وقت ڈیٹا لکھنے کا مسئلہ حل کیا گیا

#### 1.0.3

* SOCKS4 کلائنٹ کی خرابی دور کی گئی
* Hysteria ان باؤنڈ کی خرابی دور کی گئی
* بیک وقت ڈیٹا لکھنے کا مسئلہ حل کیا گیا

#### 1.1-beta3

* HTTP/2 کلائنٹ میں حسبِ ضرورت TLS کلائنٹ استعمال کرنے کا مسئلہ حل کیا گیا
* 1.1-beta2 کی خرابیاں دور کی گئیں

#### 1.1-beta2

* Clash موڈ اور اس کی حالت محفوظ رکھنے کی سہولت شامل کی گئی **1**
* آؤٹ باؤنڈ TLS آپشنز میں TLS ECH اور uTLS کی سپورٹ شامل کی گئی **2**
* SOCKS4 کی درخواست درست کی گئی
* DNS کا خالی نتیجہ سنبھالنے کا مسئلہ حل کیا گیا

*1*:

اب Clash API کے ذریعے موڈ تبدیل کرنے اور `store-selected` کی سپورٹ موجود ہے۔ [تجرباتی خصوصیات](/configuration/experimental/) دیکھیں۔

*2*:

ECH (Encrypted Client Hello) ایک TLS ایکسٹینشن ہے جس کی مدد سے کلائنٹ اپنے ClientHello پیغام کے پہلے حصے کو انکرپٹ کر سکتا ہے۔ [TLS#ECH](/configuration/shared/tls/#ech-فیلڈز-ech-fields) دیکھیں۔

uTLS، “crypto/tls” کا فورک ہے جو ClientHello فنگر پرنٹنگ سے تحفظ فراہم کرتا ہے۔ [TLS#uTLS](/configuration/shared/tls#utls) دیکھیں۔

#### 1.0.2

* SOCKS4 کی درخواست درست کی گئی
* DNS کا خالی نتیجہ سنبھالنے کا مسئلہ حل کیا گیا

#### 1.1-beta1

* Android VPNService کے ساتھ استعمال کی سہولت شامل کی گئی **1**
* WireGuard آؤٹ باؤنڈ کے لیے tun سپورٹ شامل کی گئی **2**
* سسٹم tun اسٹیک شامل کیا گیا **3**
* کنفیگریشن میں تبصرے فلٹر کرنے کی سہولت شامل کی گئی **4**
* پراکسی پروٹوکول کا ہیڈر اختیاری رکھنے کا آپشن شامل کیا گیا
* smux کے لیے کنکشن کو ایک طرف سے بند کرنے کی سہولت شامل کی گئی
* UDP کے لیے DF بطور ڈیفالٹ سیٹ کیا گیا **5**
* tun کا ڈیفالٹ MTU 9000 مقرر کیا گیا
* gVisor کو 20220905.0 پر اپ ڈیٹ کیا گیا

*1*:

پچھلے ورژن میں tun فعال ہونے پر Android VPN کام نہیں کرتا تھا۔

اب VPN کے ذریعے tun اور tun کے ذریعے VPN استعمال کیے جا سکتے ہیں۔ [Tun ان باؤنڈ](/configuration/inbound/tun#auto_route) دیکھیں۔

*2*:

پچھلی ریلیزوں میں WireGuard آؤٹ باؤنڈ کے لیے gVisor کا کم کارکردگی والا ورچوئل انٹرفیس استعمال ہوتا تھا۔

سسٹم انٹرفیس کی خودکار سپورٹ کی بدولت اب اس کی کارکردگی wireguard-go کے برابر ہے۔

*3*:

یہ gVisor پر منحصر نہیں ہے اور بعض حالات میں بہتر کارکردگی دکھاتا ہے۔

اس کی مطابقت محدود ہے اور ہو سکتا ہے کہ یہ بعض ماحول میں دستیاب نہ ہو۔

*4*:

اب تبصروں والی JSON کنفیگریشن فائلیں بھی استعمال کی جا سکتی ہیں۔

*5*:

اب UDP پیکٹوں کو حصوں میں تقسیم کرنے سے بطور ڈیفالٹ روک دیا جاتا ہے۔

shadowsocks-libev، shadowsocks-rust اور quic-go سمیت سبھی میں سیگمنٹیشن بطور ڈیفالٹ غیر فعال ہوتی ہے۔

[ڈائل فیلڈز](/configuration/shared/dial#udp_fragment) اور [لسن فیلڈز](/configuration/shared/listen#udp_fragment) دیکھیں۔

#### 1.0.1

* ip_cidr میں 4in6 ایڈریس کی مماثلت جانچنے کا مسئلہ حل کیا گیا
* Clash API میں لاگ کی سطح کے فارمیٹ کی خرابی دور کی گئی
* Clash API میں پراکسی کی نامعلوم قسم کا مسئلہ حل کیا گیا

#### 1.0

* WireGuard میں دوبارہ کنکشن قائم کرنے کا مسئلہ حل کیا گیا
* naive ان باؤنڈ کی اصلاح کی گئی
* JSON فارمیٹ کی خرابی کا پیغام درست کیا گیا
* VMess میں اختتامی سگنل کو سنبھالنے کا مسئلہ حل کیا گیا
* Hysteria اسٹریم کی خرابی دور کی گئی
* proxyproto ناکام ہونے پر لسنر بند ہونے کا مسئلہ حل کیا گیا

#### 1.0-rc1

* لاگ میں وقت درج کرنے کا مسئلہ حل کیا گیا
* صفر لکھنے کا مسئلہ حل کیا گیا
* ڈائریکٹ آؤٹ باؤنڈ میں متوازی طور پر ڈائل کرنے کا مسئلہ حل کیا گیا
* Trojan میں UDP ڈیٹا لکھنے کا مسئلہ حل کیا گیا
* DNS روٹنگ کی خرابی دور کی گئی
* Geosite کے لیے صفات کی سپورٹ شامل کی گئی
* [ڈائل فیلڈز](/configuration/shared/dial/) کی دستاویزات اپ ڈیٹ کی گئیں

#### 1.0-beta3

* [ان باؤنڈز کو سلسلہ وار جوڑنے](/configuration/shared/listen#detour) کی سہولت شامل کی گئی
* اصول میں process_path کی شرط شامل کی گئی
* macOS پر ری ڈائریکٹ کی سپورٹ شامل کی گئی
* ShadowTLS کے لیے [ان باؤنڈ](/configuration/inbound/shadowtls/)، [آؤٹ باؤنڈ](/configuration/outbound/shadowtls/) اور [مثالیں](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) شامل کی گئیں
* Android پر مالک کے علاوہ دیگر صارفین کے لیے پیکیج تلاش کرنے کا مسئلہ حل کیا گیا
* socksaddr کی قسم کی شرط درست کی گئی
* smux سیشن کی حالت درست کی گئی
* ان باؤنڈ اور آؤٹ باؤنڈ کی دستاویزات کی تنظیم نو کی گئی
* معمولی اصلاحات

#### 1.0-beta2

* [Tun ان باؤنڈ](/configuration/inbound/tun#strict_route) کے لیے strict_route آپشن شامل کیا گیا
* [VMess آؤٹ باؤنڈ](/configuration/outbound/vmess/#packet_encoding) کے لیے packetaddr کی سپورٹ شامل کی گئی
* gRPC کا بہتر کارکردگی والا متبادل نفاذ شامل کیا گیا
* [Docker امیج](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) شامل کی گئی
* اسنفنگ کی بنیاد پر منزل تبدیل کرنے کا مسئلہ حل کیا گیا

#### 1.0-beta1

* ابتدائی ریلیز

##### 2022/08/26

* Linux پر IPv6 روٹنگ کی خرابی دور کی گئی
* DNS پیغام پڑھنے کا مسئلہ حل کیا گیا

##### 2022/08/25

* TLS فعال ہونے پر VMess میں auto کی جگہ zero استعمال کیا جاتا ہے
* Trojan میں ALPN کے لیے فال بیک شامل کیا گیا
* ip_cidr اصول کو بہتر بنایا گیا
* bind_address کا فارمیٹ درست کیا گیا
* کمپریس شدہ جواب کے ساتھ HTTP پراکسی کا مسئلہ حل کیا گیا
* کنکشنز کی روٹنگ کا مسئلہ حل کیا گیا

##### 2022/08/24

* Naive کی پیڈنگ درست کی گئی
* Unix پر تلاش کا پاتھ درست کیا گیا
* غیر ڈوپلیکس کنکشنز بند کرنے کا مسئلہ حل کیا گیا
* ACME EAB کی سپورٹ شامل کی گئی
* Windows پر قبل از وقت بند ہونے اور تمام خرابیوں کو سنبھالنے کا مسئلہ حل کیا گیا
* دستاویزات کا آسان چینی (zh-CN) میں ابتدائی ترجمہ کیا گیا

##### 2022/08/23

* VMess اور Trojan کے لیے [V2Ray ٹرانسپورٹ](/configuration/shared/v2ray-transport/) کی سپورٹ شامل کی گئی
* Naive ان باؤنڈ میں سادہ HTTP درخواست کی اجازت دی گئی (اب اسے nginx کے ساتھ استعمال کیا جا سکتا ہے)
* پراکسی پروٹوکول کی سپورٹ شامل کی گئی
* شروع ہونے کے بعد میموری خالی کی جاتی ہے
* HTTP درخواستوں میں X-Forward-For کو پارس کیا جاتا ہے
* SIGHUP سگنل کو سنبھالنے کی سہولت شامل کی گئی

##### 2022/08/22

* ہر [DNS سرور](/configuration/dns/server/) کے لیے الگ حکمتِ عملی مقرر کرنے کی سہولت شامل کی گئی
* آؤٹ باؤنڈ آپشنز میں بائنڈ ایڈریس شامل کیا گیا

##### 2022/08/21

* [Tor آؤٹ باؤنڈ](/configuration/outbound/tor/) شامل کیا گیا
* [SSH آؤٹ باؤنڈ](/configuration/outbound/ssh/) شامل کیا گیا

##### 2022/08/20

* socksaddr میں FQDN کے اندر موجود IP ایڈریس نکالنے کی کوشش کی جاتی ہے
* Android 12 پر پیکیجز پڑھنے کا مسئلہ حل کیا گیا
* بعض Android ڈیوائسز پر روٹنگ کا مسئلہ حل کیا گیا
* Linux پر پروسیس تلاش کرنے کا طریقہ بہتر بنایا گیا
* SOCKS5 میں صارف نام اور پاس ورڈ سے توثیق کی درخواست لکھنے کا مسئلہ حل کیا گیا
* نجی منزل والے کنکشن کو انٹرفیس سے بائنڈ نہیں کیا جاتا
* [Trojan کنکشن کے لیے فال بیک](/configuration/inbound/trojan#fallback) شامل کیا گیا

##### 2022/08/19

* Hysteria کے لیے [ان باؤنڈ](/configuration/inbound/hysteria/) اور [آؤٹ باؤنڈ](/configuration/outbound/hysteria/) شامل کیے گئے
* [ACME کے ذریعے TLS سرٹیفکیٹ جاری کرنے کی سہولت](/configuration/shared/tls/) شامل کی گئی
* stdin سے کنفیگریشن پڑھنے کی سہولت دی گئی (-c stdin)
* gVisor کو 20220815.0 پر اپ ڈیٹ کیا گیا

##### 2022/08/18

* lwIP اسٹیک کے ساتھ پروسیس تلاش کرنے کا مسئلہ حل کیا گیا
* Shadowsocks سرور کے کریش ہونے کا مسئلہ حل کیا گیا
* Darwin پر tun کے کریش ہونے کا مسئلہ حل کیا گیا
* فائل میں لاگ لکھنے کا مسئلہ حل کیا گیا

##### 2022/08/17

* غیر ہم وقت DNS ٹرانسپورٹس بہتر بنائی گئیں

##### 2022/08/16

* روٹ اور DNS اصولوں میں ip_version کی شرط شامل کی گئی
* [WireGuard](/configuration/outbound/wireguard/) آؤٹ باؤنڈ شامل کیا گیا

##### 2022/08/15

* [Tun](/configuration/inbound/tun/) روٹنگ میں uid، Android صارف اور پیکیج کے اصولوں کی سپورٹ شامل کی گئی۔

##### 2022/08/13

* DNS میں بیک وقت ڈیٹا لکھنے کا مسئلہ حل کیا گیا

##### 2022/08/12

* کارکردگی میں بہتری
* [SOCKS](/configuration/outbound/socks/) آؤٹ باؤنڈ کے لیے UoT آپشن شامل کیا گیا

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) آؤٹ باؤنڈ کے لیے UoT آپشن اور تمام ان باؤنڈز کے لیے UoT سپورٹ شامل کی گئی

##### 2022/08/10

* تمام خصوصیات سے لیس [Naive](/configuration/inbound/naive/) ان باؤنڈ شامل کیا گیا
* iKirby نے ڈیفالٹ DNS سرور کا آپشن درست کیا [#9]

##### 2022/08/09

اس سے پہلے تبدیلیوں کا کوئی ریکارڈ نہیں ہے۔

[#9]: https://github.com/SagerNet/sing-box/pull/9
