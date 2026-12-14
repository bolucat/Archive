---
title: فهرست تغییرات
---

#### 1.15.0-beta.1

* افزودن پشتیبانی از کلاینت و سرور IKEv2 **1**
* بهبود سازگاری متقابل کلاینت MASQUE **2**
* رفع اشکالات و بهبودها

**1**:

نقاط پایانی جدید [کلاینت IKEv2](/configuration/endpoint/ikev2-client/) و [سرور IKEv2](/configuration/endpoint/ikev2-server/) پشتیبانی از VPN مبتنی بر IKEv2/IPsec را فراهم می‌کنند. [سرور DNS نوع IKEv2](/configuration/dns/server/ikev2/) جدید از تنظیمات DNS ارائه‌شده توسط سرور VPN استفاده می‌کند.

**2**:

[کلاینت MASQUE](/configuration/endpoint/masque-client/) اکنون برای سازگاری با سرورهای بیشتر از آدرس‌های ثابت تونل و گزینه‌های جدید پروتکل پشتیبانی می‌کند.

#### 1.15.0-alpha.18

* افزودن پشتیبانی از احراز هویت مجدد برای نقطه پایانی Tailscale **1**
* رفع اشکالات و بهبودها

**1**:

اکنون می‌توانید بدون خروج از حساب، یک نقطه پایانی [Tailscale](/configuration/endpoint/tailscale/) را از طریق کلاینت‌های گرافیکی، داشبورد یا `sing-box api tailscale reauthenticate` دوباره احراز هویت کنید.

#### 1.14.9

* iOS/tvOS: رد کردن `tun.loopback_address` در ساخت‌های App Store
* رفع اشکالات و بهبودها

#### 1.15.0-alpha.17

* به‌روزرسانی tailscale به نسخهٔ v1.106.3
* رفع اشکالات و بهبودها

#### 1.14.8

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.16

* رفع اشکالات و بهبودها

#### 1.14.7

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.15

* رفع اشکالات و بهبودها

#### 1.14.6

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.14

* حذف پشتیبانی از go1.25 **1**
* رفع تداخل بستهٔ کلاینت دسکتاپ Linux با بستهٔ CLI **2**
* به‌روزرسانی quic-go به نسخهٔ v0.66.0
* به‌روزرسانی tailscale به نسخهٔ v1.106.1
* رفع اشکالات و بهبودها

**1**:

به دلیل دشواری‌های نگهداری، sing-box 1.15.0 برای کامپایل حداقل به Go 1.26.11 نیاز دارد.

**2**:

نام بستهٔ [کلاینت دسکتاپ](/clients/desktop/) Linux (`SFL`) از `sing-box` به `sfl` تغییر یافته و دیگر `/usr/bin/sing-box` را نصب نمی‌کند. کاربران فعلی SFL باید پیش از نصب بستهٔ جدید، یک بار بستهٔ قدیمی `sing-box` را حذف کنند (داده‌های daemon در `/var/lib/sing-box-daemon` حفظ می‌شوند).

#### 1.14.5

* به‌روزرسانی NaiveProxy به نسخهٔ 154.0.8037.49-2
* رفع تداخل بستهٔ کلاینت دسکتاپ Linux با بستهٔ CLI **1**
* رفع اشکالات و بهبودها

**1**:

نام بستهٔ [کلاینت دسکتاپ](/clients/desktop/) Linux (`SFL`) از `sing-box` به `sfl` تغییر یافته و دیگر `/usr/bin/sing-box` را نصب نمی‌کند. کاربران فعلی SFL باید پیش از نصب بستهٔ جدید، یک بار بستهٔ قدیمی `sing-box` را حذف کنند (داده‌های daemon در `/var/lib/sing-box-daemon` حفظ می‌شوند).

#### 1.15.0-alpha.13

* رفع اشکالات و بهبودها

#### 1.14.4

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.12

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.11

* رفع اشکالات و بهبودها

#### 1.14.3

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.10

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.9

* به‌روزرسانی NaiveProxy به نسخهٔ 154.0.8037.49-2
* رفع اشکالات و بهبودها

#### 1.15.0-alpha.8

* افزودن موارد `dns_server_address` و `dns_search_domain` به قوانین **1**
* رفع اشکالات و بهبودها

**1**:

تطبیق آدرس‌های سرور و دامنه‌های جست‌وجو که سرورهای DNS از سیستم، DHCP یا VPN دریافت می‌کنند.

به [قانون مسیریابی](/configuration/route/rule/#dns_server_address) و [قانون DNS](/configuration/dns/rule/#dns_server_address) مراجعه کنید.

#### 1.14.2

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.7

* افزودن پشتیبانی از کلاینت و سرور MASQUE **1**
* افزودن پشتیبانی از HTTP/2، HTTP/3 و UDP برای پروکسی HTTP **2**
* افزودن پشتیبانی از پین کردن کل گواهی در TLS **3**
* رفع اشکالات و بهبودها

**1**:

نقاط پایانی جدید [کلاینت MASQUE](/configuration/endpoint/masque-client/) و [سرور MASQUE](/configuration/endpoint/masque-server/) پروکسی کردن IP روی HTTP (CONNECT-IP) را با پشتیبانی از HTTP/1.1، HTTP/2 و HTTP/3، تخصیص آدرس و اعلان مسیر (route advertisement) فراهم می‌کنند. این نقاط پایانی می‌توانند از پشتهٔ شبکهٔ داخلی یا یک رابط TUN سیستمی استفاده کنند.

**2**:

پیاده‌سازی پروکسی HTTP بازنویسی شده و پشتیبانی از HTTP/2، HTTP/3 و پروکسی کردن UDP از طریق CONNECT-UDP به ورودی‌ها و خروجی‌های HTTP اضافه شده است.

خروجی‌های HTTP اکنون به‌طور پیش‌فرض از HTTP/2 با بازگشت خودکار به HTTP/1.1 استفاده می‌کنند. پیکربندی‌هایی که از `path` یا هدر `Host` استفاده می‌کنند همچنان از HTTP/1.1 بهره می‌برند. HTTP/3 را می‌توان از طریق گزینهٔ `version` فعال کرد.

اصطلاح «MASQUE VPN» معمولاً به CONNECT-IP اشاره دارد، نه به ترکیبی از CONNECT و CONNECT-UDP که بهبودی بر پروکسی کردن HTTP محسوب می‌شود. CONNECT-UDP و CONNECT-IP در IETF مجموعاً با نام [MASQUE](https://datatracker.ietf.org/wg/masque/about/) شناخته می‌شوند؛ متد سنتی CONNECT برای پروکسی کردن TCP به خودی خود یک پروتکل MASQUE نیست.

به [ورودی HTTP](/configuration/inbound/http/) و [خروجی HTTP](/configuration/outbound/http/) مراجعه کنید.

**3**:

گزینه‌های جدید `certificate_sha256` و `client_certificate_sha256` در TLS هش SHA-256 کل گواهی را پین می‌کنند و مکمل گزینه‌های موجود برای پین کردن کلید عمومی هستند.

به [TLS](/configuration/shared/tls/) مراجعه کنید.

#### 1.15.0-alpha.6

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.5

* افزودن پشتیبانی از Tailcat **1**
* رفع اشکالات و بهبودها

**1**:

[Tailcat](https://github.com/tailscale/tailcat) لایهٔ دادهٔ Tailscale را بدون لایهٔ کنترل آن ارائه می‌دهد. این لایه از تونل‌های نقطه‌به‌نقطهٔ WireGuard تشکیل می‌شود که از طریق DERP راه‌اندازی می‌شوند و از عبور از NAT پشتیبانی می‌کنند.

به [ورودی Tailcat](/configuration/inbound/tailcat/) و [خروجی Tailcat](/configuration/outbound/tailcat/) مراجعه کنید.

سرویس DERP می‌تواند کلاینت‌های Tailcat را با گزینه‌های جدید `verify_client_inbound` و `verify_client_key` تأیید هویت کند؛ به [سرویس DERP](/configuration/service/derp/#verify_client_inbound) مراجعه کنید.

#### 1.15.0-alpha.4

* رفع اشکالات و بهبودها

#### 1.14.1

* رفع اشکالات و بهبودها

#### 1.15.0-alpha.3

* بهبود چشمگیر عملکرد TUN با یک پشتهٔ TCP/IP جدید **1**
* رفع اشکالات و بهبودها

**1**:

از نسخهٔ 1.15.0 به بعد، sing-tun از پشتهٔ TCP/IP اختصاصی خود استفاده می‌کند که نسبت به تمام پیاده‌سازی‌های قبلی بهبودهای قابل‌توجهی در اوج عملکرد، بهره‌وری انرژی و مصرف حافظه دارد. برای استفاده از آن، گزینهٔ `stack` را حذف کنید.

گزینهٔ `stack` منسوخ شده است و در sing-box 1.17.0 حذف خواهد شد. به [مهاجرت](/migration/#مهاجرت-پشتهٔ-tun-migrate-tun-stack) مراجعه کنید.

#### 1.15.0-alpha.1

* پیاده‌سازی کامل و کارآمد `auto_redirect` برای Android **1**
* افزودن گزینهٔ `on_demand` برای نقطه پایانی **2**
* افزودن بافرینگ نوشتن در فایل کش **3**
* رفع اشکالات و بهبودها

**1**:

`auto_redirect` اکنون به‌طور کامل در Android از طریق سرویس root کلاینت گرافیکی یا یک پوستهٔ (shell) root پشتیبانی می‌شود.

به [TUN](/configuration/inbound/tun/#auto_redirect) مراجعه کنید.

**2**:

امکان قطع اتصال نقطه پایانی در صورت نیاز را فراهم می‌کند.

به [WireGuard](/configuration/endpoint/wireguard/#on_demand)، [Tailscale](/configuration/endpoint/tailscale/#on_demand)، [کلاینت OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) و [OpenConnect](/configuration/endpoint/openconnect/#on_demand) مراجعه کنید.

**3**:

به [فایل کش](/configuration/experimental/cache-file/#buffer_size) مراجعه کنید.

#### 1.14.0

تغییرات مهم از نسخهٔ 1.13:

* کلاینت‌های iOS و tvOS به [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) بازگشتند **1**
* افزودن پشتیبانی از کلاینت و سرور OpenVPN **2**
* افزودن پشتیبانی از کلاینت OpenConnect **3**
* افزودن پشتیبانی از پروتکل Snell **4**
* افزودن پشتیبانی از فورواردینگ L3 و خروجی bridge **5**
* افزودن پشتیبانی از فضای نام شبکه **6**
* معرفی سرویس API، داشبورد و کنترل از راه دور sing-box **7**
* افزودن دستور `api` **8**
* افزودن سرویس‌های USB/IP **9**
* افزودن سرویس Hysteria Realm و پشتیبانی از عبور از NAT در Hysteria2 **10**
* افزودن تقلید اثرانگشت QUIC کروم، پروفایل BBR، تصادفی‌سازی بازهٔ پرش پورت و مبهم‌سازی gecko برای Hysteria2 **11**
* افزودن کنش قانون DNS با نام `evaluate`، فیلدهای تطبیق پاسخ و ارزیابی موازی پاسخ‌های DNS **12**
* فیلدهای `ip_version` و `query_type` اکنون در جست‌وجوهای DNS داخلی نیز اعمال می‌شوند **13**
* اصلاح رفتار تعریف‌نشدهٔ تطبیق مجموعه قوانین **14**
* افزودن کش خوش‌بینانهٔ DNS **15**
* افزودن گزینه‌های مهلت زمانی پرس‌وجوی DNS **16**
* افزودن سرور DNS نوع mDNS و مورد قانون DNS به نام `preferred_by` **17**
* افزودن موارد `source_mac_address` و `source_hostname` به قوانین **18**
* امکان سفارشی‌سازی حالت DNS در TUN و هدایت اجباری پیش‌فرض درخواست‌های DNS رابط شبکه **19**
* افزودن گزینه‌های جدید UDP NAT **20**
* افزودن پشتیبانی از `sniff` برای پیش‌تطبیق (Pre-match) **21**
* یکپارچه‌سازی کلاینت HTTP **22**
* یکپارچه‌سازی پارامترهای HTTP/2 و QUIC **23**
* بازآرایی کد ACME برای استفاده از سامانهٔ ارائه‌دهندگان گواهی **24**
* افزودن ارائه‌دهندگان گواهی Cloudflare Origin CA و Tailscale **25**
* افزودن جعل TLS (TLS spoof) **26**
* افزودن موتورهای TLS ویندوز و اپل و موتور HTTP اپل **27**
* افزودن پشتیبانی از سرور SSH و Taildrop در Tailscale **28**
* افزودن پشتیبانی از JSON Schema **29**
* افزودن پشتیبانی از چند تگ و `initial_path` برای مجموعه‌های قوانین **30**
* افزودن مورد `package_name_regex` به قوانین مسیریابی، DNS و Headless
* افزودن موارد `query_client_subnet` و `query_dnssec` به قوانین DNS و گزینهٔ `remove_client_subnet` به کنش قانون DNS
* افزودن گزینه‌های الگوریتم رمزنگاری، MAC و تبادل کلید برای خروجی SSH
* افزودن ورودی cloudflared
* افزودن گزینه‌های `include_mac_address` و `exclude_mac_address` برای TUN
* افزودن گزینهٔ `handshake_timeout` برای TLS
* افزودن گزینه‌های `listen_port` و `accept_search_domain` برای Tailscale
* حفظ توضیحات (کامنت‌ها) هنگام قالب‌بندی
* حذف [قابلیت‌های منسوخ‌شده](/deprecated/) طبق توافق
* معرفی [sing-box for Desktop](/clients/desktop/) برای Windows و Linux **31**
* افزودن نسخهٔ جیلبریک iOS **32**
* Apple/Android/Desktop: افزودن تکمیل خودکار ویرایشگر JSON، گزارش مصرف انرژی، رمزنگاری خروجی گزارش و بهبودهای به‌روزرسان
* افزودن کانال‌های انتشار beta، testing و oldstable برای بسته‌های Linux و Docker **33**
* حذف پشتیبانی از go1.24 **34**
* به‌روزرسانی quic-go به نسخهٔ v0.61.0
* به‌روزرسانی gVisor به نسخهٔ 20260727.0
* به‌روزرسانی Tailscale به نسخهٔ v1.102.1
* به‌روزرسانی uTLS به نسخهٔ v1.8.7
* به‌روزرسانی NaiveProxy به نسخهٔ v150.0.7871.63-2

**1**:

کلاینت‌های پلتفرم اپل به یک حساب توسعه‌دهندهٔ اپل جدید منتقل شدند و کلاینت‌های iOS و tvOS دوباره با نام sing-box MT در App Store در دسترس هستند. کاربران نسخهٔ قبلی App Store (sing-box VT) باید برنامهٔ جدید را نصب کنند.

به دلیل محدودیت‌های دسترسی (entitlement)، نسخهٔ SFM دیگر در macOS App Store ارائه نمی‌شود؛ به‌جای آن از [نسخهٔ مستقل](/clients/apple/#دانلود-نسخهٔ-مستقل-macos-download-macos-standalone-version) استفاده کنید. پروفایل‌ها و تنظیمات آن از برنامهٔ قبلی به ارث برده نمی‌شوند؛ بخش [مهاجرت](/migration/#مهاجرت-دادههای-کلاینت-مستقل-macos-migrate-the-macos-standalone-client-data) را ببینید.

**2**:

نقاط پایانی جدید [کلاینت OpenVPN](/configuration/endpoint/openvpn-client/) و [سرور OpenVPN](/configuration/endpoint/openvpn-server/) با کلاینت‌ها و سرورهای استاندارد OpenVPN سازگار هستند؛ از جمله حالت کلید ایستا (static-key)، رمزنگارها و الگوریتم‌های خلاصه‌سازی قدیمی، بررسی‌های گواهی سازگار با OpenVPN، و گزینه‌هایی برای آدرس‌دهی تونل، محاسبهٔ MSS، پنجره‌های تکرار (replay windows)، تایمرها و مذاکرهٔ مجدد TLS. [سرور DNS نوع OpenVPN](/configuration/dns/server/openvpn/) جدید از گزینه‌های DNS ارسال‌شده توسط سرورهای OpenVPN استفاده می‌کند. احراز هویت تعاملی کلاینت از طریق کلاینت‌های گرافیکی sing-box و [Dashboard](https://github.com/SagerNet/sing-box-dashboard) در دسترس است.

**3**:

نقطه پایانی جدید [کلاینت OpenConnect](/configuration/endpoint/openconnect/) از سرورهای VPN شامل Cisco AnyConnect، GlobalProtect، Fortinet، F5، Pulse Connect Secure و Juniper Network Connect پشتیبانی می‌کند؛ به همراه SSO (ورود یکپارچه) برای AnyConnect، نشست‌های احراز هویت موجود، احراز هویت OIDC Bearer، فشرده‌سازی AnyConnect و بررسی میزبان Fortinet از طریق [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). [سرور DNS نوع OpenConnect](/configuration/dns/server/openconnect/) جدید از تفکیک‌کننده‌های split-DNS ارسال‌شده توسط سرور استفاده می‌کند. احراز هویت تعاملی از طریق کلاینت‌های گرافیکی sing-box و [Dashboard](https://github.com/SagerNet/sing-box-dashboard) در دسترس است.

**4**:

Surge بر این باور است که متن‌بسته بودن و عدم فراگیری می‌تواند [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) را پنهان نگه دارد، اما این کار در سال 2026 دیگر ممکن نیست؛ با در نظر گرفتن اینکه Snell همچنان مزایایی دارد که سایر پروتکل‌های ترافیک تصادفی فاقد آن هستند — مانند پشتیبانی از مالتی‌پلکسینگ با معناشناسی کامل TCP و تنوع ویژگی‌های ترافیک — ما به‌جای اختراع مجدد چرخ، [آن را به زبان Go پیاده‌سازی کردیم](https://github.com/SagerNet/sing-snell) با تمام قابلیت‌ها به‌جز پروکسی QUIC نسخهٔ v5، رفتاری تا حد امکان منطبق با پیاده‌سازی رسمی، و کارایی دست‌کم هم‌تراز با آن.

[ورودی Snell](/configuration/inbound/snell/) و [خروجی Snell](/configuration/outbound/snell/) را ببینید.

**5**:

بر پایهٔ پشتیبانی از پروکسی ICMP که در sing-box 1.13.0 معرفی شد، ترافیک TCP و UDP از ورودی‌های L3 (شامل TUN، WireGuard و Tailscale) اکنون می‌تواند بدون عبور از ترجمهٔ L3 به L4، مستقیماً در لایهٔ L3 به نقاط پایانی WireGuard و Tailscale فوروارد شود.

خروجی جدید [`bridge`](/configuration/outbound/bridge/) همتای L3 برای `direct` است: این خروجی ترافیک L3 (شامل TCP، UDP و ICMP) را از یک TUN یا سایر نقاط پایانی L3 مستقیماً از طریق یک رابط شبکه به بیرون فوروارد می‌کند. این قابلیت نیازمند دسترسی‌های سطح بالا است و روی Linux، macOS، Windows (از طریق WinDivert)، Android روت‌شده و iOS جیلبریک‌شده پشتیبانی می‌شود. همچنین با مورد قانون مسیریابی [`preferred_by`](/configuration/route/rule/#preferred_by) نیز کار می‌کند.

[پیش‌تطبیق (Pre-match)](/configuration/shared/pre-match/) را ببینید.

**6**:

گزینهٔ جدید [`network_namespaces`](/configuration/network-namespace/) فضاهای نام شبکه در Linux را برای ورودی‌ها و خروجی‌ها تعریف می‌کند که از طریق تگ توسط فیلد جدید [`netns`](/configuration/inbound/tun/#netns) در tun و فیلدهای موجود `netns` در [Listen](/configuration/shared/listen/#netns) و [Dial](/configuration/shared/dial/#netns) ارجاع داده می‌شوند.

نوع [`unshare`](/configuration/network-namespace/unshare/) فضای نام را در زمان شروع بدون نیاز به دسترسی root ایجاد می‌کند: یک sing-box بدون دسترسی root می‌تواند یک رابط tun (از جمله با `auto_route` و `auto_redirect`) درون یک فضای نام فراهم کند که می‌توان با `nsenter` وارد آن شد.

**7**:

[سرویس جدید API در sing-box](/configuration/service/api/) یک سرور gRPC برای نظارت بر نمونهٔ در حال اجرای sing-box و کنترل آن است. این سرویس همان رابطی را در اختیار شما قرار می‌دهد که کلاینت‌های گرافیکی به‌صورت محلی برای دسترسی به وضعیت سرویس، گزارش رویدادها، گروه‌های خروجی (انتخاب و آزمون URL)، حالت Clash، ردیابی اتصال‌ها و ابزارهایی مانند آزمون کیفیت شبکه، آزمون‌های STUN و عملیات Tailscale به کار می‌برند. همچنین با گزینهٔ [`dashboard`](/configuration/service/api/#dashboard) می‌تواند [sing-box-dashboard](/configuration/service/api/#dashboard) را دانلود و به‌روزرسانی کند و مستقیماً از طریق درگاه شنود خود در دسترس قرار دهد.

کلاینت‌های گرافیکی می‌توانند نمونه‌های راه‌دور sing-box را که سرویس API را اجرا می‌کنند کنترل نمایند. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) یک کلاینت وب جدید برای سرویس API است که تقریباً همان تجربهٔ کلاینت‌های گرافیکی را ارائه می‌دهد. یک نمونهٔ عمومی در نشانی <http://sing-box-dashboard.sagernet.org> (میانبر: dash.sing-box.app) در دسترس است.

**8**:

دستور جدید `sing-box api` یک کلاینت خط فرمان (CLI) برای [سرویس API](/configuration/service/api/) است که همان عملیات موجود در کلاینت‌های گرافیکی و Dashboard را فراهم می‌کند.

**9**:

سرویس‌های جدید [سرور USB/IP](/configuration/service/usbip-server/) و [کلاینت USB/IP](/configuration/service/usbip-client/) دستگاه‌های USB را از طریق پروتکل [USB/IP](https://usbip.sourceforge.net/) برون‌بری و درون‌ریزی می‌کنند؛ این قابلیت بر پایهٔ [sing-usbip](https://github.com/SagerNet/sing-usbip) ساخته شده است که در عین حفظ سازگاری متقابل با USB/IP استاندارد، پشتیبانی از اتصال داغ (hotplug) را نیز می‌افزاید. برون‌بری دستگاه‌های محلی انتخاب‌شده در پیکربندی (`provider: default`) از طریق CLI روی Linux، Windows و macOS اجرا می‌شود و نیازمند دسترسی‌های سطح بالا است (macOS علاوه بر آن به بیلد CGO و غیرفعال بودن System Integrity Protection نیاز دارد). با `provider: dynamic`، دستگاه‌ها در زمان اجرا از طریق سرویس API توسط کلاینت‌های گرافیکی یا [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) تأمین می‌شوند.

**10**:

[سرویس Hysteria Realm](/configuration/service/hysteria-realm/) جدید یک سرویس میعادگاه (rendezvous) برای عبور از NAT در Hysteria2 است. سرورهای Hysteria2 پشت NAT از طریق فیلد ورودی جدید [`realm`](/configuration/inbound/hysteria2/#realm) در realm ثبت‌نام می‌کنند و کلاینت‌ها از طریق فیلد خروجی جدید [`realm`](/configuration/outbound/hysteria2/#realm) به واسطهٔ realm به آن‌ها متصل می‌شوند. فیلد [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) اتصالات realm را به یک نسخهٔ IP محدود می‌کند و [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) یک نگاشت پورت UDP را روی دروازهٔ محلی از طریق UPnP یا NAT-PMP حفظ می‌کند.

**11**:

اتصالات کلاینت Hysteria2 اکنون به‌طور پیش‌فرض از دست‌دهی QUIC کروم تقلید می‌کنند که شناسایی ترافیک از طریق اثرانگشت دست‌دهی را دشوارتر می‌سازد. از آنجا که Chrome پشتیبانی از Ed25519 را اعلام نمی‌کند، سرورهایی که از گواهی‌های Ed25519 استفاده می‌کنند در دست‌دهی با خطا مواجه می‌شوند؛ [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) را ببینید.

همچنین [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile)، [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) و `gecko` به‌عنوان یک نوع جدید مبهم‌سازی ترافیک QUIC در کنار `salamander` افزوده شده است، با گزینه‌های قابل پیکربندی [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) و [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

فیلدهای تطبیق پاسخ ([`response_rcode`](/configuration/dns/rule/#response_rcode)، [`response_answer`](/configuration/dns/rule/#response_answer)، [`response_ns`](/configuration/dns/rule/#response_ns) و [`response_extra`](/configuration/dns/rule/#response_extra)) پاسخ DNS ارزیابی‌شده را تطبیق می‌دهند. این فیلدها با فیلد جدید [`match_response`](/configuration/dns/rule/#match_response) فعال می‌شوند و توسط یک کنش قانون DNS پیشین به نام [`evaluate`](/configuration/dns/rule_action/#evaluate) پر می‌شوند؛ همچنین پاسخ ارزیابی‌شده را می‌توان مستقیماً با کنش [`respond`](/configuration/dns/rule_action/#respond) برگرداند.

کنش `evaluate` می‌تواند به هر پاسخ یک `tag` اختصاص دهد و امکان هم‌زیستی چند پاسخ ارزیابی‌شده و انتخاب آن‌ها از طریق قوانین `match_response` تگ‌گذاری‌شده را فراهم کند. فیلد جدید [`race`](/configuration/dns/rule_action/#race) به قوانین وابسته به پاسخ اجازه می‌دهد به‌صورت موازی با یکدیگر رقابت کنند؛ نخستین قانونی که تطبیق یابد اعمال می‌شود و پرس‌وجوهای باقی‌مانده لغو می‌گردند؛ گزینهٔ `speculative` می‌تواند پرس‌وجوهای `evaluate` و `route` را در حالی که قوانین race هنوز در انتظارند آغاز کند.

این تغییر باعث منسوخ شدن فیلدهای قدیمی فیلتر آدرس (`ip_cidr` و `ip_is_private` بدون `match_response`) در قوانین DNS، گزینهٔ قدیمی `strategy` در کنش قانون DNS، و مورد قدیمی `rule_set_ip_cidr_accept_empty` در قانون DNS می‌شود؛ هر سه مورد در sing-box 1.16.0 حذف خواهند شد. بخش [مهاجرت](/migration/#مهاجرت-فیلدهای-فیلتر-آدرس-به-تطبیق-پاسخ-migrate-address-filter-fields-to-response-matching) را ببینید.

**13**:

فیلدهای `ip_version` و `query_type` در قوانین DNS، همراه با `query_type` در مجموعه‌های قوانین ارجاع‌شده، اکنون در هر ارزیابی قانون DNS اعمال می‌شوند؛ از جمله تطبیق‌های ناشی از تفکیک‌های داخلی دامنه که سرور DNS خاصی را هدف قرار نمی‌دهند (برای مثال یک کنش قانون مسیریابی `resolve` بدون تنظیم `server`). ترکیب این فیلدها با هر یک از فیلدهای قدیمی DNS که در **12** منسوخ شدند در یک پیکربندی DNS واحد دیگر پشتیبانی نمی‌شود و در زمان شروع رد می‌گردد. بخش [مهاجرت](/migration/#تغییرات-رفتار-ip_version-و-query_type-در-قوانین-dns-ip_version-and-query_type-behavior-changes-in-dns-rules) را ببینید.

**14**:

تطبیق مجموعه قوانین همواره به‌عنوان تطبیق ادغام‌شده توصیف شده است: فیلدهای قوانین مجموعه قوانین به‌عنوان فیلدهای ادغام‌شده در قانون ارجاع‌دهنده در نظر گرفته می‌شوند. با این حال، این توصیف تنها زمانی شهودی است که یک مجموعه قوانین فقط شامل یک قانون `default` بدون `invert` باشد. تطبیق ادغام‌شده اکنون دقیقاً به همین حالت محدود شده است؛ هر مجموعه قوانین ارجاع‌شدهٔ دیگری به‌عنوان یک `other field` تطبیق داده می‌شود که زمانی منطبق است که هر یک از قوانین آن به‌تنهایی تطبیق یابد. از آنجا که رفتار پیشین در موارد اصلاح‌شده عملاً نامشخص، غیرشهودی و دشوار برای درک بود، ما این تغییر را یک تغییر ناسازگار (breaking change) در نظر نمی‌گیریم — مگر برای پیکربندی‌هایی که بدون آنکه نویسنده‌شان بداند چرا، کار می‌کردند.

**15**:

کش خوش‌بینانهٔ DNS در حالی که پاسخ منقضی‌شدهٔ ذخیره‌شده در کش را در پس‌زمینه تازه می‌کند، بلافاصله آن را برمی‌گرداند و تأخیر دمی (tail latency) پرس‌وجوهای تکراری را کاهش می‌دهد. این قابلیت از طریق [`optimistic`](/configuration/dns/#optimistic) در گزینه‌های DNS فعال می‌شود و با گزینهٔ جدید [`store_dns`](/configuration/experimental/cache-file/#store_dns) در فایل کش می‌توان آن را در طول راه‌اندازی‌های مجدد حفظ کرد. همچنین فیلد [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) برای هر پرس‌وجو در کنش‌های قانون DNS و کنش قانون مسیریابی `resolve` در دسترس است.

این تغییر گزینهٔ DNS به نام `independent_cache` و گزینهٔ فایل کش `store_rdrc` (جایگزین‌شده با `store_dns`) را منسوخ می‌کند؛ هر دو در sing-box 1.16.0 حذف خواهند شد. بخش [مهاجرت](/migration/#مهاجرت-کش-مستقل-dns-migrate-independent-dns-cache) را ببینید.

**16**:

گزینهٔ [`dns.timeout`](/configuration/dns/#timeout) را اضافه می‌کند، همراه با امکان بازنویسی به ازای هر پرس‌وجو از طریق [کنش قانون DNS](/configuration/dns/rule_action/#timeout) و [کنش قانون مسیریابی `resolve`](/configuration/route/rule_action/#timeout)، و همچنین فیلد `timeout` در [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

[سرور DNS نوع mDNS](/configuration/dns/server/mdns/) جدید پرس‌وجوها را از طریق multicast در شبکهٔ محلی ارسال می‌کند. [سرور DNS محلی](/configuration/dns/server/local/) پیش‌فرض نیز `*.local.` و نواحی معکوس link-local برای IPv4/IPv6 را تفکیک می‌کند و گزینهٔ جدید [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) به میزبان‌های تک‌برچسبی از طریق [تفکیک‌کنندهٔ همسایه](/configuration/shared/neighbor/) پاسخ می‌دهد.

مورد قانون DNS جدید [`preferred_by`](/configuration/dns/rule/#preferred_by) دامنه‌هایی را تطبیق می‌دهد که سرورهای DNS فهرست‌شده آن‌ها را نام‌های ترجیحی خود در نظر می‌گیرند. انواع سرورهای پشتیبانی‌شده عبارت‌اند از `hosts`، `local`، `mdns`، `tailscale`، `openvpn`، `openconnect` و `resolved`.

**18**:

موارد قانون جدید برای تطبیق دستگاه‌های LAN بر اساس نشانی MAC و نام میزبان از طریق [تفکیک همسایه](/configuration/shared/neighbor/). در Linux، macOS یا در کلاینت‌های گرافیکی روی Android و macOS پشتیبانی می‌شود.

به [قانون مسیریابی](/configuration/route/rule/#source_mac_address) و [قانون DNS](/configuration/dns/rule/#source_mac_address) مراجعه کنید.

**19**:

فیلدهای [`dns_mode`](/configuration/inbound/tun/#dns_mode) و [`dns_address`](/configuration/inbound/tun/#dns_address) را به ورودی TUN اضافه می‌کند. حالت پیش‌فرض `hijack` اکنون DNS بومی رابط پلتفرم (`systemd-resolved` در Linux، و DNS مخصوص هر رابط در Windows و اپل) را تنظیم می‌کند و ربایش DNS در سطح پلتفرم را نصب می‌نماید (یک قانون `iproute2` در Linux، قاعدهٔ DNAT در nftables هنگام فعال بودن `auto_redirect`، و فیلترهای WFP در Windows هنگام فعال بودن `strict_route`).

**20**:

فیلدهای جدید [UDP NAT](/configuration/shared/udp-nat/) شامل [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)، [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) و [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) رفتارهای نگاشت و فیلتر NAT و حداکثر تعداد نشست‌های UDP NAT را برای ورودی‌های TUN و TProxy و نقطه پایانی WireGuard پیکربندی می‌کنند.

**21**:

کنش `sniff` اکنون در پیش‌تطبیق (Pre-match) برای اتصالات UDP نیز کار می‌کند.

[پیش‌تطبیق (Pre-match)](/configuration/shared/pre-match/#sniff) را ببینید.

**22**:

گزینهٔ سطح بالای جدید [`http_clients`](/configuration/shared/http-client/) کلاینت‌های HTTP قابل استفادهٔ مجدد (موتور، نسخه، dialer، TLS و پارامترهای HTTP/2 و QUIC) را تعریف می‌کند. اجزایی که درخواست‌های خروجی HTTP ارسال می‌کنند — مجموعه‌های قوانین راه‌دور، ارائه‌دهندگان گواهی ACME و Cloudflare Origin CA، و فیلد `verify_client_url` در DERP — اکنون یک شیء کلاینت HTTP درون‌خطی یا تگ یکی از ورودی‌های `http_clients` را می‌پذیرند و جایگزین فیلدهای dial و TLS می‌شوند که پیش‌تر در هر جزء به‌صورت درون‌خطی قرار داشتند.

گزینهٔ [`route.default_http_client`](/configuration/route/#default_http_client) کلاینت پیش‌فرض را برای مجموعه‌های قوانین راه‌دور انتخاب می‌کند. رفتار بازگشتی قدیمی (استفاده از خروجی پیش‌فرض هنگام خالی بودن کامل `http_clients`) منسوخ شده است و همراه با گزینهٔ قدیمی `download_detour` در مجموعه قوانین راه‌دور در sing-box 1.16.0 حذف خواهد شد.

**23**:

پارامترهای [HTTP/2](/configuration/shared/http2/) و [QUIC](/configuration/shared/quic/) اکنون میان خروجی‌های مبتنی بر QUIC ([Hysteria](/configuration/outbound/hysteria/)، [Hysteria2](/configuration/outbound/hysteria2/)، [TUIC](/configuration/outbound/tuic/)) و کلاینت‌های HTTP که HTTP/2 یا HTTP/3 را اجرا می‌کنند مشترک هستند.

این تغییر فیلدهای تنظیم Hysteria v1 شامل `recv_window_conn`، `recv_window`، `recv_window_client`، `max_conn_client` و `disable_mtu_discovery` را منسوخ می‌کند؛ این فیلدها در sing-box 1.16.0 حذف خواهند شد.

**24**:

گزینه‌های درون‌خطی ACME در TLS منسوخ شده و با سیستم [ارائه‌دهندهٔ گواهی](/configuration/shared/certificate-provider/) جایگزین شده‌اند که از طریق فیلد جدید TLS به نام [`certificate_provider`](/configuration/shared/tls/#certificate_provider) ارجاع داده می‌شود. ارائه‌دهندهٔ [ACME](/configuration/shared/certificate-provider/acme/) گزینه‌های `account_key`، `key_type`، `profile` (از جمله گواهی‌های نشانی IP) و `http_client` را می‌افزاید و ارائه‌دهندگان [چالش DNS-01](/configuration/shared/dns01_challenge/) به گزینه‌های `ttl`، `propagation_delay`، `propagation_timeout`، `resolvers` و `override_domain` مجهز شده‌اند. بخش [مهاجرت](/migration/#مهاجرت-acme-درونخطی-به-ارائهدهندهٔ-گواهی-migrate-inline-acme-to-certificate-provider) را ببینید.

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) و [Tailscale](/configuration/shared/certificate-provider/tailscale/) را ببینید.

**26**:

فیلدهای [`spoof`](/configuration/shared/tls/#spoof) و [`spoof_method`](/configuration/shared/tls/#spoof_method) برای TLS خروجی، و فیلدهای [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) در کنش قانون مسیریابی اضافه شدند. هنگام فعال بودن، پیش از دست‌دهی واقعی یک بستهٔ ClientHello جعلی حاوی یک SNI در فهرست سفید ارسال می‌شود تا سامانه‌های میانی فیلترکنندهٔ SNI را فریب دهد. نیازمند `CAP_NET_RAW` + `CAP_NET_ADMIN` یا دسترسی root در Linux و macOS، و دسترسی Administrator در Windows است (معماری ARM64 پشتیبانی نمی‌شود).

**27**:

مقدار جدید `windows` برای [`engine`](/configuration/shared/tls/#engine) در TLS خروجی، دست‌دهی TLS را در Windows نسخهٔ 17763 یا بالاتر از طریق Schannel و به واسطهٔ SSPI مسیریابی می‌کند.

مقدار جدید `apple` برای `engine` در TLS خروجی، دست‌دهی TLS را از طریق `Network.framework` مسیریابی می‌کند و مقدار جدید `apple` برای [`engine` کلاینت HTTP](/configuration/shared/http-client/#engine) درخواست‌های HTTP را از طریق `NSURLSession` هدایت می‌نماید.

**28**:

فیلد جدید [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) یک سرور Tailscale SSH را روی پورت 22 شبکهٔ tailnet اجرا می‌کند که دسترسی به آن توسط SSH ACL در کنسول مدیریت Tailscale کنترل می‌شود.

نقاط پایانی [Tailscale](/configuration/endpoint/tailscale/) اکنون از [Taildrop](https://tailscale.com/kb/1106/taildrop) نیز پشتیبانی می‌کنند. فایل‌های دریافتی در پوشهٔ پیکربندی‌شده توسط [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ذخیره می‌شوند؛ فایل‌ها را می‌توان از طریق کلاینت‌های گرافیکی، Dashboard یا دستور `sing-box api` ارسال و مدیریت کرد.

**29**:

sing-box اکنون یک [JSON Schema](/configuration/schema/) برای پیکربندی خود ارائه می‌دهد که تکمیل خودکار و اعتبارسنجی را در ویرایشگرهای سازگار فراهم می‌کند. طرحوارهٔ منتشرشده همراه با مستندات را می‌توان با فیلد سطح بالای جدید `$schema` انتخاب کرد، در حالی که دستور جدید `sing-box schema` طرحواره‌ای منطبق با فایل باینری فعلی و build tagهای آن تولید می‌کند.

**30**:

فیلد [`tag`](/configuration/rule-set/#tag) در مجموعه قوانین اکنون فهرستی از تگ‌ها را می‌پذیرد تا بتوان چند مجموعه قوانین را که گزینه‌های دیگرشان مشترک است به‌طور هم‌زمان تعریف کرد، به‌طوری که نگهدارندهٔ `{tag}` در `path` یا `url` با هر تگ جایگزین می‌شود. گزینهٔ جدید [`initial_path`](/configuration/rule-set/#initial_path) محتوای اولیه را برای مجموعه‌های قوانین راه‌دور فراهم می‌کند.

**31**:

کلاینت جدید [sing-box for Desktop](/clients/desktop/) تجربه‌ای هم‌تراز با سایر کلاینت‌های گرافیکی استاندارد sing-box ارائه می‌دهد، برای Windows 10+ (معماری‌های x64 / x86 / arm64) و Linux (معماری‌های x64 / arm64 / armv7l) در دسترس است و از طریق [GitHub Releases](https://github.com/SagerNet/sing-box/releases) توزیع می‌شود.

**32**:

یک بیلد جیلبریک جدید از کلاینت iOS مربوط به [sing-box for Apple](/clients/apple/) در دسترس قرار گرفته است که به‌صورت یک بستهٔ `.deb` برای iOS 15.0+ بدون روت (rootless) از طریق [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) توزیع می‌شود. برخلاف نسخه‌های App Store و TestFlight، این نسخه می‌تواند یک [سرور Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) روی دستگاه اجرا کند و از [تطبیق پردازش](/configuration/route/rule/#process_name) در قوانین مسیریابی و DNS پشتیبانی می‌نماید.

**33**:

بسته‌های Linux و ایمیج‌های Docker اکنون در چهار کانال منتشر می‌شوند: `sing-box` / `latest` (انتشار پایدار)، `sing-box-beta` / `latest-beta` (پیش‌انتشار پایدار)، `sing-box-testing` / `latest-testing` (شاخهٔ آزمایشی) و `sing-box-oldstable` / `latest-oldstable` (شاخهٔ پایدار قبلی).

**34**:

به دلیل دشواری‌های نگهداری، sing-box 1.14.0 برای کامپایل حداقل به Go 1.25 نیاز دارد.

#### 1.14.0-rc.5

* رفع اشکالات و بهبودها

#### 1.13.21

* رفع اشکالات و بهبودها

#### 1.14.0-rc.4

* رفع اشکالات و بهبودها

#### 1.13.20

* رفع اشکالات و بهبودها

#### 1.14.0-rc.2

* مهاجرت کلاینت‌های پلتفرم Apple به یک حساب توسعه‌دهندهٔ جدید Apple **1**
* رفع اشکالات و بهبودها

**1**:

در کلاینت مستقل macOS، پروفایل‌ها و تنظیمات به‌طور خودکار منتقل نمی‌شوند؛ [مهاجرت](/migration/#مهاجرت-دادههای-کلاینت-مستقل-macos-migrate-the-macos-standalone-client-data) را ببینید.

#### 1.14.0-rc.1

* رفع اشکالات و بهبودها

#### 1.13.19

* رفع اشکالات و بهبودها

#### 1.14.0-beta.16

* رفع اشکالات و بهبودها

#### 1.14.0-beta.15

* افزودن دستور `api` **1**
* افزودن پشتیبانی از Taildrop **2**
* افزودن گزینهٔ `listen_port` به نقطه پایانی Tailscale
* رفع اشکالات و بهبودها

**1**:

دستور جدید `sing-box api` یک کلاینت خط فرمان (CLI) برای [سرویس API](/configuration/service/api/) است که همان عملیات موجود در کلاینت‌های گرافیکی و Dashboard را فراهم می‌کند.

**2**:

نقاط پایانی [Tailscale](/configuration/endpoint/tailscale/) اکنون از [Taildrop](https://tailscale.com/kb/1106/taildrop)، قابلیت اشتراک‌گذاری فایل در Tailscale، پشتیبانی می‌کنند. فایل‌های دریافتی در پوشه‌ای ذخیره می‌شوند که با گزینهٔ جدید [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) پیکربندی می‌شود (به‌صورت پیش‌فرض `Taildrop`). فایل‌ها را می‌توان از طریق کلاینت‌های گرافیکی، Dashboard یا دستور جدید `sing-box api` ارسال و مدیریت کرد.

#### 1.14.0-beta.14

* رفع اشکالات و بهبودها

#### 1.13.18

* به‌روزرسانی naiveproxy به نسخهٔ v150.0.7871.63-1
* رفع اشکالات و بهبودها

#### 1.14.0-beta.10

* رفع اشکالات و بهبودها

#### 1.14.0-beta.7

* افزودن تقلید اثرانگشت QUIC مرورگر Chrome برای Hysteria2 **1**
* به‌روزرسانی quic-go به نسخهٔ v0.61.0
* به‌روزرسانی tailscale به نسخهٔ v1.102.1
* به‌روزرسانی gvisor به نسخهٔ 20260727.0
* رفع اشکالات و بهبودها

**1**:

اتصالات کلاینت Hysteria2 اکنون به‌طور پیش‌فرض از دست‌دهی QUIC کروم تقلید می‌کنند که شناسایی ترافیک از طریق اثرانگشت دست‌دهی را دشوارتر می‌سازد. از آنجا که Chrome پشتیبانی از Ed25519 را اعلام نمی‌کند، سرورهایی که از گواهی‌های Ed25519 استفاده می‌کنند در دست‌دهی با خطا مواجه می‌شوند؛ [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) را ببینید.

#### 1.14.0-beta.5

* حذف متادیتای کلاینت از درخواست‌های AnyTLS به‌صورت پیش‌فرض **1**
* به‌روزرسانی naiveproxy به نسخهٔ v150.0.7871.63-1
* رفع اشکالات و بهبودها

**1**:

متوجه شدیم که پیاده‌سازی کلاینت AnyTLS متادیتایی را آپلود می‌کند که **توسط سرور متن‌باز استفاده نمی‌شود** و گزارش‌هایی وجود دارد که برخی ارائه‌دهندگان از آن برای پروفایل‌سازی و تبعیض علیه کاربران استفاده می‌کنند. اکنون این مقدار را به‌صورت پیش‌فرض خالی می‌گذاریم و به شما اجازه می‌دهیم آن را سفارشی‌سازی کنید؛ [متادیتای کلاینت AnyTLS](/manual/misc/anytls-client-metadata/) را ببینید.

#### 1.13.16

* حذف متادیتای کلاینت از درخواست‌های AnyTLS به‌صورت پیش‌فرض **1**
* رفع اشکالات و بهبودها

**1**:

متوجه شدیم که پیاده‌سازی کلاینت AnyTLS متادیتایی را آپلود می‌کند که **توسط سرور متن‌باز استفاده نمی‌شود** و گزارش‌هایی وجود دارد که برخی ارائه‌دهندگان از آن برای پروفایل‌سازی و تبعیض علیه کاربران استفاده می‌کنند. اکنون این مقدار را به‌صورت پیش‌فرض خالی می‌گذاریم و به شما اجازه می‌دهیم آن را سفارشی‌سازی کنید؛ [متادیتای کلاینت AnyTLS](/manual/misc/anytls-client-metadata/) را ببینید.

#### 1.14.0-beta.4

* رفع اشکالات و بهبودها

#### 1.13.15

* رفع اشکالات و بهبودها

#### 1.14.0-beta.2

* افزودن پشتیبانی از [JSON Schema](/configuration/schema/) **1**
* رفع اشکالات و بهبودها

**1**:

sing-box اکنون یک JSON Schema برای پیکربندی خود ارائه می‌دهد که تکمیل خودکار و اعتبارسنجی را در ویرایشگرهای سازگار امکان‌پذیر می‌کند. طرحوارهٔ منتشرشده همراه با مستندات را می‌توان با فیلد جدید سطح بالای `$schema` انتخاب کرد، در حالی که دستور جدید `sing-box schema` طرحواره‌ای مطابق با باینری فعلی و برچسب‌های ساخت (build tagها) آن تولید می‌کند.

ما همچنین تجربهٔ ویرایشگر JSON را در کلاینت‌های گرافیکی روی macOS، Android، Windows و Linux بهبود بخشیده‌ایم و پشتیبانی از تکمیل خودکار مبتنی بر schema را اضافه کرده‌ایم.

#### 1.14.0-beta.1

* اصلاح رفتار تعریف‌نشدهٔ تطبیق مجموعه قوانین **1**
* افزودن پشتیبانی از ارزیابی موازی پاسخ DNS **2**
* رفع اشکالات و بهبودها

**1**:

تطبیق مجموعه قوانین همواره به‌عنوان تطبیق ادغام‌شده توصیف شده است: فیلدهای قوانین مجموعه قوانین به‌عنوان فیلدهای ادغام‌شده در قانون ارجاع‌دهنده در نظر گرفته می‌شوند. با این حال، این توصیف تنها زمانی شهودی است که یک مجموعه قوانین فقط شامل یک قانون `default` بدون `invert` باشد. تطبیق ادغام‌شده اکنون دقیقاً به همین حالت محدود شده است؛ هر مجموعه قوانین ارجاع‌شدهٔ دیگری به‌عنوان یک `other field` تطبیق داده می‌شود که زمانی منطبق است که هر یک از قوانین آن به‌تنهایی تطبیق یابد. از آنجا که رفتار پیشین در موارد اصلاح‌شده عملاً نامشخص، غیرشهودی و دشوار برای درک بود، ما این تغییر را یک تغییر ناسازگار (breaking change) در نظر نمی‌گیریم — مگر برای پیکربندی‌هایی که بدون آنکه نویسنده‌شان بداند چرا، کار می‌کردند.

**2**:

کنش [`evaluate`](/configuration/dns/rule_action/#evaluate) اکنون می‌تواند یک `tag` به هر پاسخ اختصاص دهد و اجازه دهد چندین پاسخ ارزیابی‌شده به‌طور هم‌زمان وجود داشته باشند و از طریق قوانین [`match_response`](/configuration/dns/rule/#match_response) برچسب‌گذاری‌شده انتخاب شوند. فیلد جدید [`race`](/configuration/dns/rule_action/#race) به قوانین وابسته به پاسخ اجازه می‌دهد به‌صورت موازی رقابت کنند؛ به‌طوری که اولین قانون منطبق اعمال می‌شود و پرس‌وجوهای باقی‌مانده لغو می‌گردند. گزینهٔ جدید `speculative` می‌تواند پرس‌وجوهای `evaluate` و `route` را در حالی که قوانین race هنوز در انتظار هستند آغاز کند و با هزینهٔ احتمالی پرس‌وجوهای بلااستفاده، تأخیر را کاهش دهد.

#### 1.14.0-alpha.50

* بهبود سازگاری متقابل OpenVPN **1**
* بهبود سازگاری متقابل OpenConnect **2**
* افزودن پشتیبانی از بررسی میزبان Fortinet **3**
* رفع اشکالات و بهبودها

**1**:

کلاینت و سرور OpenVPN اکنون از طریق حالت کلید ایستا (static-key)، رمزنگارها و الگوریتم‌های خلاصه‌سازی قدیمی‌تر، و بررسی‌های سازگار با OpenVPN برای هدف گواهی، کاربرد کلید، کاربرد کلید توسعه‌یافته و پروفایل گواهی، با استقرارهای موجود بیشتری سازگار هستند. آن‌ها همچنین از گزینه‌های بیشتری از OpenVPN برای آدرس‌دهی تونل، محاسبهٔ MSS، پنجره‌های بازپخش (replay window)، تایمرها و مذاکرهٔ مجدد TLS پشتیبانی می‌کنند. [سرور DNS OpenVPN](/configuration/dns/server/openvpn/) جدید می‌تواند از هر دو گزینهٔ DNS مدرن و قدیمی ارسال‌شده توسط سرورهای OpenVPN استفاده کند و سرور sing-box نیز می‌تواند هر دو قالب را ارسال کند.

**2**:

کلاینت OpenConnect اکنون از نشست‌های احراز هویت موجود، احراز هویت OIDC Bearer، فیلدهای اضافی هویت پلتفرم و دستگاه همراه در AnyConnect و فشرده‌سازی AnyConnect پشتیبانی می‌کند. همچنین می‌توانید MTU، زمان‌بندی DPD و اتصال مجدد، TCP keepalive، اعتماد به گواهی‌های TLS و پین کردن گواهی را تنظیم کنید. [سرور DNS جدید OpenConnect](/configuration/dns/server/openconnect/) می‌تواند از تفکیک‌کننده‌های split-DNS اعلام‌شده از سوی سرور و در صورت فعال بودن این گزینه، از تفکیک‌کننده‌های عمومی اعلام‌شده نیز استفاده کند.

**3**:

نقطه پایانی [کلاینت OpenConnect](/configuration/endpoint/openconnect/) اکنون می‌تواند نتایج بررسی میزبان (host check) Fortinet را با استفاده از گزینهٔ جدید [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ارسال کند.

#### 1.14.0-alpha.48

* افزودن پشتیبانی از SSO برای AnyConnect **1**
* افزودن پشتیبانی Linux برای [اپلیکیشن کلاینت دسکتاپ](/clients/desktop/) **2**
* رفع اشکالات و بهبودها

**1**:

نقطه پایانی [کلاینت OpenConnect](/configuration/endpoint/openconnect/) اکنون از احراز هویت SSO (ورود یکپارچه) برای سرورهای Cisco AnyConnect پشتیبانی می‌کند که از طریق کلاینت‌های گرافیکی sing-box در دسترس است.

**2**:

کلاینت [sing-box for Desktop](/clients/desktop/) اکنون برای Linux (x64 / arm64 / armv7l) از طریق [GitHub Releases](https://github.com/SagerNet/sing-box/releases) در دسترس است.

#### 1.14.0-alpha.47

* افزودن پشتیبانی از کلاینت و سرور OpenVPN **1**
* افزودن پشتیبانی از کلاینت OpenConnect **2**
* رفع اشکالات و بهبودها

**1**:

نقاط پایانی جدید [کلاینت OpenVPN](/configuration/endpoint/openvpn-client/) و [سرور OpenVPN](/configuration/endpoint/openvpn-server/) با کلاینت‌ها و سرورهای استاندارد OpenVPN سازگار هستند. احراز هویت تعاملی کلاینت از طریق کلاینت‌های گرافیکی sing-box و [Dashboard](https://github.com/SagerNet/sing-box-dashboard) در دسترس است.

**2**:

نقطه پایانی جدید [کلاینت OpenConnect](/configuration/endpoint/openconnect/) از سرورهای VPN شامل Cisco AnyConnect، GlobalProtect، Fortinet، F5، Pulse Connect Secure و Juniper Network Connect پشتیبانی می‌کند. احراز هویت تعاملی از طریق کلاینت‌های گرافیکی sing-box و [Dashboard](https://github.com/SagerNet/sing-box-dashboard) در دسترس است.

#### 1.14.0-alpha.46

* افزودن پشتیبانی از چندین تگ برای مجموعه قوانین (rule-set) **1**
* افزودن گزینه‌های جدید UDP NAT **2**
* رفع اشکالات و بهبودها

**1**:

فیلد [`tag`](/configuration/rule-set/#tag) در مجموعه قوانین اکنون فهرستی از تگ‌ها را می‌پذیرد تا چندین مجموعه قوانین با گزینه‌های مشترک به‌طور یکجا تعریف شوند؛ به‌طوری که جای‌نگهدار `{tag}` در `path` یا `url` با هر تگ جایگزین می‌شود.

**2**:

فیلدهای جدید [UDP NAT](/configuration/shared/udp-nat/) شامل [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping)، [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) و [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) رفتارهای نگاشت و فیلتر NAT و حداکثر تعداد نشست‌های UDP NAT را برای ورودی‌های TUN و TProxy و نقطه پایانی WireGuard پیکربندی می‌کنند.

#### 1.14.0-alpha.45

* بهبود اپلیکیشن کلاینت Windows **1**
* رفع اشکالات و بهبودها

**1**:

[کلاینت Windows](/clients/desktop/) اکنون شامل یک به‌روزرسان است، پشتیبانی از اشتراک‌گذاری بومی Windows برای فایل‌های پروفایل و JSON مربوط به sing-box را اضافه می‌کند، و ترمینال Tailscale SSH را اصلاح می‌نماید. [سرور Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) اکنون می‌تواند در کلاینت گرافیکی نشست‌هایی را برای هر کاربر محلی باز کند، در حالی که کلاینت خط فرمان همچنان به کاربری که sing-box با آن اجرا می‌شود محدود است. علاوه بر این، پیکربندی‌هایی که از دسترسی‌های غیرمرتبط با شبکه استفاده می‌کنند اکنون به‌صورت پیش‌فرض رد می‌شوند؛ یک حالت ناامن برای اجازه دادن به آن‌ها در دسترس است.

#### 1.14.0-alpha.44

* معرفی [اپلیکیشن جدید کلاینت Windows](/clients/desktop/) **1**
* رفع اشکالات و بهبودها

**1**:

[کلاینت Windows](/clients/desktop/) جدید تجربه‌ای برابر با سایر کلاینت‌های گرافیکی استاندارد sing-box ارائه می‌دهد، برای Windows 10+ (x64 / x86 / arm64) در دسترس است و به‌صورت نصاب از [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`) توزیع می‌شود.

#### 1.14.0-alpha.43

* افزودن پشتیبانی از فضای نام شبکه **1**
* رفع اشکالات و بهبودها

**1**:

گزینهٔ جدید [`network_namespaces`](/configuration/network-namespace/) فضاهای نام شبکه در Linux را برای ورودی‌ها و خروجی‌ها تعریف می‌کند که از طریق تگ توسط فیلد جدید [`netns`](/configuration/inbound/tun/#netns) در tun و فیلدهای موجود `netns` در [Listen](/configuration/shared/listen/#netns) و [Dial](/configuration/shared/dial/#netns) ارجاع داده می‌شوند.

نوع [`unshare`](/configuration/network-namespace/unshare/) فضای نام را در زمان شروع بدون نیاز به دسترسی root ایجاد می‌کند: یک sing-box بدون دسترسی root می‌تواند یک رابط tun (از جمله با `auto_route` و `auto_redirect`) درون یک فضای نام فراهم کند که می‌توان با `nsenter` وارد آن شد.

#### 1.14.0-alpha.42

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.41

* افزودن bridge برای Windows **1**
* افزودن پشتیبانی از `preferred_by` برای bridge **2**
* افزودن محدودیت نسخهٔ IP برای realm در Hysteria2 **3**
* افزودن نگاشت پورت برای realm در Hysteria2 **4**
* رفع اشکالات و بهبودها

**1**:

خروجی [`bridge`](/configuration/outbound/bridge/) اکنون روی Windows پشتیبانی می‌شود که از طریق WinDivert پیاده‌سازی شده و نیازمند دسترسی Administrator است.

**2**:

خروجی [`bridge`](/configuration/outbound/bridge/) اکنون با مورد قانون مسیریابی [`preferred_by`](/configuration/route/rule/#preferred_by) کار می‌کند. توصیه می‌شود از `preferred_by` به‌عنوان یک دروازه در قانون `route` استفاده کنید: این مورد تنها در [پیش‌تطبیق (Pre-match)](/configuration/shared/pre-match/) تطبیق می‌یابد و آدرس‌های محلی غیرقابل مسیریابی را مستثنا می‌کند.

**3**:

فیلد جدید ورودی و خروجی [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) اتصالات realm (شامل STUN، سوراخ‌کاری NAT و مسیر QUIC حاصل) را به یک نسخهٔ واحد از IP محدود می‌کند.

**4**:

فیلد جدید ورودی و خروجی [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) یک نگاشت پورت UDP را روی دروازهٔ محلی از طریق UPnP یا NAT-PMP حفظ می‌کند و پایداری سوراخ‌کاری NAT را پشت دروازه‌هایی که از آن پشتیبانی می‌کنند بهبود می‌بخشد.

#### 1.14.0-alpha.40

* افزودن خروجی bridge **1**
* رفع اشکالات و بهبودها

**1**:

خروجی جدید `bridge` معادل لایهٔ ۳ (L3) برای `direct` است: این خروجی ترافیک L3 (شامل TCP، UDP و ICMP) را از یک TUN یا سایر نقاط پایانی L3 به‌طور مستقیم از طریق یک رابط شبکه ارسال می‌کند، بدون آنکه از تبدیل L3 به L4 عبور کند. این قابلیت نیازمند دسترسی‌های سطح بالا است و روی Linux، macOS، Android روت‌شده و iOS جیلبریک‌شده پشتیبانی می‌شود.

[Bridge](/configuration/outbound/bridge/) را ببینید.

#### 1.14.0-alpha.39

* افزودن پشتیبانی از ارسال (forwarding) لایهٔ ۳ (L3) **1**
* رفع اشکالات و بهبودها

**1**:

بر پایهٔ پشتیبانی از پروکسی ICMP که در sing-box 1.13.0 معرفی شد، ترافیک TCP و UDP از ورودی‌های L3 (شامل TUN، WireGuard و Tailscale) اکنون می‌تواند بدون عبور از ترجمهٔ L3 به L4، مستقیماً در لایهٔ L3 به نقاط پایانی WireGuard و Tailscale فوروارد شود.

[پیش‌تطبیق (Pre-match)](/configuration/shared/pre-match/) را ببینید.

#### 1.14.0-alpha.38

* افزودن پشتیبانی از پروتکل Snell **1**
* رفع اشکالات و بهبودها

**1**:

Surge بر این باور است که متن‌بسته بودن و عدم فراگیری می‌تواند [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) را پنهان نگه دارد، اما این کار در سال 2026 دیگر ممکن نیست؛ با در نظر گرفتن اینکه Snell همچنان مزایایی دارد که سایر پروتکل‌های ترافیک تصادفی فاقد آن هستند — مانند پشتیبانی از مالتی‌پلکسینگ با معناشناسی کامل TCP و تنوع ویژگی‌های ترافیک — ما به‌جای اختراع مجدد چرخ، [آن را به زبان Go پیاده‌سازی کردیم](https://github.com/SagerNet/sing-snell) با تمام قابلیت‌ها به‌جز پروکسی QUIC نسخهٔ v5، رفتاری تا حد امکان منطبق با پیاده‌سازی رسمی، و کارایی دست‌کم هم‌تراز با آن.

[ورودی Snell](/configuration/inbound/snell/) و [خروجی Snell](/configuration/outbound/snell/) را ببینید.

#### 1.13.14

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.33

* افزودن نسخهٔ جیلبریک iOS **1**
* رفع اشکالات و بهبودها

**1**:

یک نسخهٔ جیلبریک جدید از کلاینت iOS [sing-box for Apple](/clients/apple/) در دسترس است که به‌صورت فایل `.deb` برای iOS 15.0+ بدون روت (rootless) از طریق [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) توزیع می‌شود. برخلاف نسخه‌های App Store و TestFlight، این نسخه می‌تواند یک [سرور Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) روی دستگاه اجرا کند و از [تطبیق فرایند](/configuration/route/rule/#process_name) (`process_name`، `process_path`، `user` و غیره) در قوانین مسیریابی و قوانین DNS پشتیبانی می‌کند.

#### 1.14.0-alpha.32

* افزودن پشتیبانی از داشبورد برای سرویس API **1**
* افزودن سرویس USB/IP **2**
* رفع اشکالات و بهبودها

**1**:

[سرویس API sing-box](/configuration/service/api/) اکنون می‌تواند [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) را مستقیماً از طریق شنوندهٔ (listener) خود دانلود، به‌روزرسانی و سرو کند که از طریق گزینهٔ جدید [`dashboard`](/configuration/service/api/#dashboard) پیکربندی می‌شود.

**2**:

سرویس‌های جدید [سرور USB/IP](/configuration/service/usbip-server/) و [کلاینت USB/IP](/configuration/service/usbip-client/) دستگاه‌های USB را از طریق پروتکل [USB/IP](https://usbip.sourceforge.net/) بر پایهٔ [sing-usbip](https://github.com/SagerNet/sing-usbip) صادر و وارد می‌کنند؛ این کتابخانه قابلیت اتصال گرم (hotplug) را ضمن حفظ سازگاری با USB/IP استاندارد اضافه می‌کند. صادر کردن دستگاه‌های محلی انتخاب‌شده در پیکربندی (`provider: default`) از طریق CLI روی Linux، Windows و macOS اجرا می‌شود و نیازمند دسترسی‌های سطح بالا است (macOS علاوه بر آن به یک بیلد CGO و غیرفعال بودن System Integrity Protection نیاز دارد). با `provider: dynamic`، دستگاه‌ها در زمان اجرا از طریق سرویس API توسط کلاینت‌های گرافیکی روی macOS و Android یا [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) تأمین می‌شوند.

#### 1.14.0-alpha.31

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.30

* معرفی سرویس API sing-box **1**
* Apple/Android: معرفی کنترل از راه دور **2**
* معرفی sing-box Dashboard **3**
* رفع اشکالات و بهبودها

**1**:

[سرویس API sing-box](/configuration/service/api/) جدید یک سرور gRPC برای پایش و کنترل نمونهٔ در حال اجرای sing-box است که همان رابطی را ارائه می‌دهد که کلاینت‌های گرافیکی به‌صورت محلی از آن استفاده می‌کنند: وضعیت سرویس، لاگ‌ها، گروه‌های خروجی (انتخاب و تست URL)، حالت Clash، ردیابی اتصالات، و ابزارهایی مانند تست کیفیت شبکه، تست STUN و عملیات Tailscale.

**2**:

کلاینت‌های گرافیکی برای پلتفرم‌های Apple و Android اکنون می‌توانند نمونه‌های راه‌دور sing-box را که سرویس API را اجرا می‌کنند کنترل نمایند. سرورهای راه‌دور (URL و secret) در تنظیمات مدیریت می‌شوند؛ سپس صفحات داشبورد، لاگ‌ها، اتصالات، گروه‌ها و ابزارها می‌توانند بین سرویس محلی و نمونه‌های راه‌دور جابه‌جا شوند.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) یک کلاینت وب جدید برای سرویس API است که تقریباً همان تجربهٔ کلاینت‌های گرافیکی را ارائه می‌دهد. یک نمونهٔ عمومی در <http://sing-box-dashboard.sagernet.org> (میانبر: dash.sing-box.app) در دسترس است.

#### 1.14.0-alpha.29

* رفع اشکالات و بهبودها

#### 1.13.13

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.27

* افزودن سرور Tailscale SSH **1**
* رفع اشکالات و بهبودها

**1**:

فیلد [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) را به نقاط پایانی [Tailscale](/configuration/endpoint/tailscale/) اضافه می‌کند که یک سرور Tailscale SSH را روی پورت 22 شبکهٔ tailnet اجرا می‌کند. دسترسی از طریق SSH ACL در کنسول مدیریت Tailscale کنترل می‌شود که هر اتصال را به یک کاربر محلی نگاشت می‌کند (رفتار بسته به پلتفرم متفاوت است؛ iOS و tvOS هنوز پشتیبانی نمی‌شوند). مقدار می‌تواند `true` (معادل `{ "enabled": true }`) یا یک شیء باشد که علاوه بر آن [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty)، [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) و [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) را تنظیم می‌کند.

#### 1.14.0-alpha.26

* افزودن مبهم‌سازی gecko برای Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

`gecko` را به‌عنوان نوع جدیدی از مبهم‌سازی ترافیک QUIC در کنار `salamander` موجود، برای [ورودی Hysteria2](/configuration/inbound/hysteria2/#obfstype) و [خروجی](/configuration/outbound/hysteria2/#obfstype) اضافه می‌کند. Gecko از فیلدهای قابل پیکربندی [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (پیش‌فرض 512) و [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (پیش‌فرض 1200) پشتیبانی می‌کند.

#### 1.14.0-alpha.25

* بازگردانی منسوخ‌سازی فیلدهای Dial در نقطه پایانی Tailscale و حذف `control_http_client` **1**
* رفع اشکالات و بهبودها

**1**:

فیلد `control_http_client` در نقاط پایانی [Tailscale](/configuration/endpoint/tailscale/) که در `1.14.0-alpha.13` معرفی شده بود حذف شد و منسوخ‌سازی [فیلدهای Dial](/configuration/endpoint/tailscale/#فیلدهای-dial-dial-fields) بازگردانده شد.

#### 1.13.12

* به‌روزرسانی naiveproxy به نسخهٔ v148.0.7778.96-1
* رفع اشکالات و بهبودها

#### 1.14.0-alpha.22

* افزودن سرویس Hysteria Realm و پشتیبانی از عبور از NAT در Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

[سرویس Hysteria Realm](/configuration/service/hysteria-realm/) جدید یک سرویس میعادگاه (rendezvous) برای عبور از NAT در Hysteria2 است. سرورهای Hysteria2 پشت NAT از طریق فیلد ورودی جدید [`realm`](/configuration/inbound/hysteria2/#realm) در realm ثبت‌نام می‌کنند و کلاینت‌ها از طریق فیلد خروجی جدید [`realm`](/configuration/outbound/hysteria2/#realm) از راه realm به آن‌ها متصل می‌شوند.

#### 1.14.0-alpha.21

* امکان سفارشی‌سازی حالت DNS در TUN و هدایت اجباری پیش‌فرض درخواست‌های DNS رابط شبکه **1**
* افزودن سرور DNS mDNS **2**
* افزودن مورد قانون DNS `preferred_by` **3**
* افزودن تفکیک نام میزبان مبتنی بر همسایه برای سرور DNS محلی **4**
* به‌روزرسانی NaiveProxy به نسخهٔ 148.0.7778.96-1
* افزودن روش‌های بیشتر جعل TLS (TLS spoof) و پشتیبانی از کنش قانون مسیریابی **5**
* رفع اشکالات و بهبودها

**1**:

فیلدهای [`dns_mode`](/configuration/inbound/tun/#dns_mode) و [`dns_address`](/configuration/inbound/tun/#dns_address) را به ورودی TUN اضافه می‌کند. حالت پیش‌فرض `hijack` اکنون DNS بومی رابط پلتفرم (`systemd-resolved` در Linux، و DNS مخصوص هر رابط در Windows و اپل) را تنظیم می‌کند و ربایش DNS در سطح پلتفرم را نصب می‌نماید (یک قانون `iproute2` در Linux، قاعدهٔ DNAT در nftables هنگام فعال بودن `auto_redirect`، و فیلترهای WFP در Windows هنگام فعال بودن `strict_route`).

**2**:

[سرور DNS mDNS](/configuration/dns/server/mdns/) جدید پرس‌وجوها را از طریق multicast در شبکهٔ محلی ارسال می‌کند. [سرور DNS محلی](/configuration/dns/server/local/) پیش‌فرض همچنین `*.local.` و مناطق معکوس link-local در IPv4/IPv6 را تفکیک می‌کند.

**3**:

مورد جدید قانون DNS یعنی [`preferred_by`](/configuration/dns/rule/#preferred_by) دامنه‌هایی را تطبیق می‌دهد که سرورهای DNS فهرست‌شده آن‌ها را نام‌های ترجیحی خود در نظر می‌گیرند. انواع سرور پشتیبانی‌شده شامل `hosts`، `local`، `mdns`، `tailscale` و `resolved` هستند. صفحات نمونهٔ [Tailscale](/configuration/dns/server/tailscale/)، [Hosts](/configuration/dns/server/hosts/) و [Resolved](/configuration/dns/server/resolved/) به‌روزرسانی شده‌اند تا به جای الگوی قبلی `evaluate` + `ip_accept_any` + `respond` از این مورد قانون استفاده کنند.

**4**:

[`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) را به سرور DNS محلی اضافه می‌کند. پسوندهای فهرست‌شده (که هر یک با `.` شروع می‌شوند) باعث می‌شوند پرس‌وجوهای A/AAAA برای میزبان‌های تک‌برچسبی زیر آن پسوندها به جای سرور بالادستی، از [تفکیک‌کنندهٔ همسایه](/configuration/shared/neighbor/) پاسخ داده شوند (برای مثال `[".", ".lan"]`).

**5**:

[روش‌های جعل (spoof)](/configuration/shared/tls/#spoof_method) شامل `wrong-ack`، `wrong-md5` و `wrong-timestamp` را اضافه می‌کند و [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) را به کنش‌های قانون مسیریابی برای جعل TLS به تفکیک هر قانون بدون نیاز به تنظیمات TLS خروجی می‌افزاید.

#### 1.14.0-alpha.20

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.19

* حفظ توضیحات (کامنت‌ها) هنگام قالب‌بندی
* افزودن گزینه‌های الگوریتم رمزنگاری، MAC و تبادل کلید برای خروجی SSH **1**
* افزودن گزینه‌های مهلت زمانی پرس‌وجوی DNS **2**
* رفع اشکالات و بهبودها

**1**:

[SSH](/configuration/outbound/ssh/#cipher) را ببینید.

**2**:

گزینهٔ [`dns.timeout`](/configuration/dns/#timeout) را اضافه می‌کند، همراه با امکان بازنویسی به ازای هر پرس‌وجو از طریق [کنش قانون DNS](/configuration/dns/rule_action/#timeout) و [کنش قانون مسیریابی `resolve`](/configuration/route/rule_action/#timeout)، و همچنین فیلد `timeout` در [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* افزودن موتور TLS ویندوز **1**
* رفع اشکالات و بهبودها

**1**:

مقدار جدید `windows` برای [`engine`](/configuration/shared/tls/#engine) در TLS خروجی، دست‌دهی (handshake) TLS را از طریق Schannel و به‌وسیلهٔ SSPI مسیریابی می‌کند. این قابلیت فقط در Windows بیلد 17763 یا جدیدتر (Windows 10 نسخهٔ 1809، Windows Server 2019 یا جدیدتر) در دسترس است؛ TLS 1.3 تنها در Windows 11 یا Windows Server 2022 و جدیدتر مذاکره می‌شود.

#### 1.13.11

* رفع خطای جستجوگر فرآیند (process searcher) ایجادشده در 1.13.9
* رفع اشکالات و بهبودها

#### 1.14.0-alpha.16

* افزودن پشتیبانی از پروفایل ACME برای گواهی‌های نشانی IP **1**
* رفع اشکالات و بهبودها

**1**:

[ارائه‌دهندهٔ گواهی ACME](/configuration/shared/certificate-provider/acme/#profile) را ببینید.

#### 1.13.10

* رفع خطای جستجوگر فرآیند (process searcher) ایجادشده در 1.13.9

#### 1.14.0-alpha.15

* افزودن پشتیبانی از دامنهٔ جستجو (search domain) برای Tailscale DNS **1**
* رفع اشکالات و بهبودها

**1**:

[سرور DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain) را ببینید.

#### 1.13.9

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.13

* یکپارچه‌سازی کلاینت HTTP **1**
* افزودن موتورهای HTTP و TLS اپل (Apple) **2**
* یکپارچه‌سازی پارامترهای HTTP/2 و QUIC **3**
* افزودن جعل TLS (TLS spoof) **4**
* رفع اشکالات و بهبودها

**1**:

گزینهٔ جدید سطح بالای [`http_clients`](/configuration/shared/http-client/) کلاینت‌های HTTP قابل استفادهٔ مجدد (موتور، نسخه، شماره‌گیر، TLS، پارامترهای HTTP/2 و QUIC) را تعریف می‌کند. اجزایی که درخواست‌های HTTP خروجی ارسال می‌کنند — مجموعه قوانین راه دور، ارائه‌دهندگان گواهی ACME و Cloudflare Origin CA، گزینهٔ `verify_client_url` در DERP و `control_http_client` در Tailscale — اکنون یک شیء کلاینت HTTP درون‌خطی یا برچسب (tag) یکی از ورودی‌های `http_clients` را می‌پذیرند و جایگزین فیلدهای dial و TLS می‌شوند که پیش‌تر به‌صورت درون‌خطی در هر جزء قرار داشتند.

گزینهٔ [`route.default_http_client`](/configuration/route/#default_http_client) کلاینت HTTP پیش‌فرض را برای مجموعه قوانین راه دور انتخاب می‌کند؛ در صورت خالی بودن، نخستین ورودی `http_clients` استفاده می‌شود. بازگشت به حالت قدیمی (استفاده از خروجی پیش‌فرض هنگام خالی بودن کامل `http_clients`) منسوخ شده است و در sing-box 1.16.0، همراه با گزینهٔ قدیمی `download_detour` در مجموعه قوانین راه دور و فیلدهای شماره‌گیر قدیمی در نقاط پایانی Tailscale، حذف خواهد شد.

**2**:

موتور جدید `apple` در پلتفرم‌های Apple در دو بخش مستقل در دسترس است:

* [`engine` کلاینت HTTP](/configuration/shared/http-client/#engine) — درخواست‌های HTTP را از طریق `NSURLSession` مسیریابی می‌کند.
* [`engine`](/configuration/shared/tls/#engine) در TLS خروجی — دست‌دهی TLS را از طریق `Network.framework` برای اتصال‌های مستقیم کلاینت TCP TLS مسیریابی می‌کند.

هر دو موتور دارای محدودیت‌های پلتفرمی هستند که در مستندات هر فیلد ذکر شده است.

**3**:

پارامترهای [HTTP/2](/configuration/shared/http2/) و [QUIC](/configuration/shared/quic/) (`idle_timeout`، `keep_alive_period`، `stream_receive_window`، `connection_receive_window`، `max_concurrent_streams`، `initial_packet_size`، `disable_path_mtu_discovery`) اکنون میان خروجی‌های مبتنی بر QUIC ([Hysteria](/configuration/outbound/hysteria/)، [Hysteria2](/configuration/outbound/hysteria2/)، [TUIC](/configuration/outbound/tuic/)) و کلاینت‌های HTTP که از HTTP/2 یا HTTP/3 استفاده می‌کنند، مشترک هستند.

این تغییر فیلدهای تنظیم Hysteria v1 شامل `recv_window_conn`، `recv_window`، `recv_window_client`، `max_conn_client` و `disable_mtu_discovery` را منسوخ می‌کند؛ این فیلدها در sing-box 1.16.0 حذف خواهند شد.

**4**:

فیلدهای [`spoof`](/configuration/shared/tls/#spoof) و [`spoof_method`](/configuration/shared/tls/#spoof_method) برای TLS خروجی اضافه شد. هنگام فعال بودن، پیش از دست‌دهی واقعی یک ClientHello جعلی با یک SNI مجاز ارسال می‌شود تا تجهیزات میانی فیلترکنندهٔ SNI را فریب دهد. نیازمند `CAP_NET_RAW` + `CAP_NET_ADMIN` یا دسترسی root در Linux و macOS، و دسترسی Administrator در Windows است (معماری ARM64 پشتیبانی نمی‌شود). نام‌های سرور به‌صورت نشانی IP مستقیم پذیرفته نمی‌شوند.

#### 1.14.0-alpha.12

* رفع مشکل سرور DNS از نوع fake-ip تا هنگامی که نوع نشانی پیکربندی نشده باشد SUCCESS برگرداند
* رفع اشکالات و بهبودها

#### 1.13.8

* به‌روزرسانی naiveproxy به نسخهٔ v147.0.7727.49-1
* رفع مشکل سرور DNS از نوع fake-ip تا هنگامی که نوع نشانی پیکربندی نشده باشد SUCCESS برگرداند
* رفع اشکالات و بهبودها

#### 1.14.0-alpha.11

* افزودن کش خوش‌بینانهٔ DNS **1**
* به‌روزرسانی NaiveProxy به نسخهٔ 147.0.7727.49
* رفع اشکالات و بهبودها

**1**:

کش خوش‌بینانهٔ DNS در حالی که پاسخ منقضی‌شدهٔ ذخیره‌شده در کش را در پس‌زمینه تازه می‌کند، بلافاصله آن را برمی‌گرداند و تأخیر دمی (tail latency) پرس‌وجوهای تکراری را کاهش می‌دهد. این قابلیت از طریق [`optimistic`](/configuration/dns/#optimistic) در گزینه‌های DNS فعال می‌شود و با گزینهٔ جدید [`store_dns`](/configuration/experimental/cache-file/#store_dns) در فایل کش می‌توان آن را در طول راه‌اندازی‌های مجدد حفظ کرد. همچنین فیلد [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) برای هر پرس‌وجو در کنش‌های قانون DNS و کنش قانون مسیریابی `resolve` در دسترس است.

این تغییر گزینهٔ DNS به نام `independent_cache` و گزینهٔ فایل کش `store_rdrc` (جایگزین‌شده با `store_dns`) را منسوخ می‌کند؛ هر دو در sing-box 1.16.0 حذف خواهند شد. بخش [مهاجرت](/migration/#مهاجرت-کش-مستقل-dns-migrate-independent-dns-cache) را ببینید.

#### 1.14.0-alpha.10

* افزودن کنش قانون DNS `evaluate` و فیلدهای تطبیق پاسخ (Response Match Fields) **1**
* فیلدهای `ip_version` و `query_type` اکنون در جست‌وجوهای DNS داخلی نیز اعمال می‌شوند **2**
* افزودن مورد `package_name_regex` به قوانین مسیریابی، DNS و Headless **3**
* افزودن ورودی cloudflared **4**
* رفع اشکالات و بهبودها

**1**:

فیلدهای تطبیق پاسخ ([`response_rcode`](/configuration/dns/rule/#response_rcode)، [`response_answer`](/configuration/dns/rule/#response_answer)، [`response_ns`](/configuration/dns/rule/#response_ns) و [`response_extra`](/configuration/dns/rule/#response_extra)) پاسخ DNS ارزیابی‌شده را تطبیق می‌دهند. این فیلدها با فیلد جدید [`match_response`](/configuration/dns/rule/#match_response) فعال می‌شوند و توسط یک کنش قانون DNS پیشین به نام [`evaluate`](/configuration/dns/rule_action/#evaluate) پر می‌شوند؛ همچنین پاسخ ارزیابی‌شده را می‌توان مستقیماً با کنش [`respond`](/configuration/dns/rule_action/#respond) برگرداند.

این تغییر باعث منسوخ شدن فیلدهای قدیمی فیلتر آدرس (`ip_cidr` و `ip_is_private` بدون `match_response`) در قوانین DNS، گزینهٔ قدیمی `strategy` در کنش قانون DNS، و مورد قدیمی `rule_set_ip_cidr_accept_empty` در قانون DNS می‌شود؛ هر سه مورد در sing-box 1.16.0 حذف خواهند شد. بخش [مهاجرت](/migration/#مهاجرت-فیلدهای-فیلتر-آدرس-به-تطبیق-پاسخ-migrate-address-filter-fields-to-response-matching) را ببینید.

**2**:

`ip_version` و `query_type` در قوانین DNS، همراه با `query_type` در مجموعه قوانین ارجاع‌داده‌شده، اکنون در هر ارزیابی قانون DNS اعمال می‌شوند، از جمله تطبیق‌های ناشی از تفکیک‌های داخلی دامنه که سرور DNS مشخصی را هدف قرار نمی‌دهند (برای مثال کنش قانون مسیریابی `resolve` بدون تنظیم `server`). ترکیب این فیلدها با هر یک از فیلدهای قدیمی DNS که در **1** منسوخ شده‌اند در یک پیکربندی DNS واحد دیگر پشتیبانی نمی‌شود و هنگام راه‌اندازی رد می‌شود. [مهاجرت](/migration/#تغییرات-رفتار-ip_version-و-query_type-در-قوانین-dns-ip_version-and-query_type-behavior-changes-in-dns-rules) را ببینید.

**3**:

[قانون مسیریابی](/configuration/route/rule/#package_name_regex)، [قانون DNS](/configuration/dns/rule/#package_name_regex) و [قانون Headless](/configuration/rule-set/headless-rule/#package_name_regex) را ببینید.

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) را ببینید.

#### 1.13.7

* رفع اشکالات و بهبودها

#### 1.13.6

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.8

* افزودن پروفایل BBR و تصادفی‌سازی بازهٔ پرش (hop interval) برای Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

[ورودی Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) و [خروجی Hysteria2](/configuration/outbound/hysteria2/#bbr_profile) را ببینید.

#### 1.13.5

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.7

* رفع اشکالات و بهبودها

#### 1.13.4

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.4

* بازآرایی کد ACME برای استفاده از سامانهٔ ارائه‌دهندگان گواهی **1**
* افزودن ارائه‌دهندهٔ گواهی Cloudflare Origin CA **2**
* افزودن ارائه‌دهندهٔ گواهی Tailscale **3**
* رفع اشکالات و بهبودها

**1**:

[ارائه‌دهندهٔ گواهی](/configuration/shared/certificate-provider/) و [مهاجرت](/migration/#مهاجرت-acme-درونخطی-به-ارائهدهندهٔ-گواهی-migrate-inline-acme-to-certificate-provider) را ببینید.

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) را ببینید.

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) را ببینید.

#### 1.13.3

* افزودن بسته‌های APK برای OpenWrt و Alpine به انتشارها **1**
* گسترش پشتیبانی به macOS 10.13 High Sierra **2**
* سرویس OCM: افزودن پشتیبانی از WebSocket برای Responses API **3**
* رفع اشکالات و بهبودها

**1**:

فایل‌های APK مربوط به Alpine از `linux` در نام فایل استفاده می‌کنند تا از فایل‌های APK مربوط به OpenWrt که از پیشوند `openwrt` استفاده می‌کنند متمایز شوند:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

فایل‌های باینری قدیمی macOS (با پسوند `-legacy-macos-10.13`) اکنون از macOS 10.13 High Sierra پشتیبانی می‌کنند و با Go 1.25 همراه با وصله‌های [SagerNet/go](https://github.com/SagerNet/go) ساخته شده‌اند.

**3**:

[OCM](/configuration/service/ocm) را ببینید.

#### 1.12.24

* رفع اشکالات و بهبودها

#### 1.14.0-alpha.2

* افزودن بسته‌های APK برای OpenWrt و Alpine به انتشارها **1**
* گسترش پشتیبانی به macOS 10.13 High Sierra **2**
* سرویس OCM: افزودن پشتیبانی از WebSocket برای Responses API **3**
* رفع اشکالات و بهبودها

**1**:

فایل‌های APK مربوط به Alpine از `linux` در نام فایل استفاده می‌کنند تا از فایل‌های APK مربوط به OpenWrt که از پیشوند `openwrt` استفاده می‌کنند متمایز شوند:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

فایل‌های باینری قدیمی macOS (با پسوند `-legacy-macos-10.13`) اکنون از macOS 10.13 High Sierra پشتیبانی می‌کنند و با Go 1.25 همراه با وصله‌های [SagerNet/go](https://github.com/SagerNet/go) ساخته شده‌اند.

**3**:

[OCM](/configuration/service/ocm) را ببینید.

#### 1.14.0-alpha.1

* افزودن موارد `source_mac_address` و `source_hostname` به قوانین **1**
* افزودن گزینه‌های `include_mac_address` و `exclude_mac_address` برای TUN **2**
* به‌روزرسانی NaiveProxy به نسخهٔ 145.0.7632.159 **3**
* رفع اشکالات و بهبودها

**1**:

موارد جدید قوانین برای تطبیق دستگاه‌های شبکهٔ محلی بر اساس آدرس MAC و نام میزبان از طریق تفکیک همسایه. این قابلیت در Linux و macOS و در کلاینت‌های گرافیکی Android و macOS پشتیبانی می‌شود.

[قانون مسیریابی](/configuration/route/rule/#source_mac_address)، [قانون DNS](/configuration/dns/rule/#source_mac_address) و [تفکیک همسایه](/configuration/shared/neighbor/) را ببینید.

**2**:

محدود کردن یا مستثنی کردن دستگاه‌ها از مسیریابی TUN بر اساس نشانی MAC. فقط در Linux با فعال بودن `auto_route` و `auto_redirect` پشتیبانی می‌شود.

به [TUN](/configuration/inbound/tun/#include_mac_address) مراجعه کنید.

**3**:

این یک به‌روزرسانی رسمی از NaiveProxy نیست؛ بلکه به‌روزرسانی کدبیس Chromium است که توسط Project S نگهداری می‌شود.

#### 1.13.2

* رفع اشکالات و بهبودها

#### 1.13.1

* رفع اشکالات و بهبودها

#### 1.12.14

* انتقال اصلاحات به نسخه‌های پیشین

#### 1.13.0

تغییرات مهم از نسخهٔ 1.12:

* افزودن خروجی NaiveProxy **1**
* افزودن پشتیبانی از پیش‌تطبیق (Pre-match) برای `auto_redirect` **2**
* بهبود `auto_redirect` **3**
* افزودن گزینهٔ گواهی Chrome Root Store **4**
* افزودن گزینه‌های جدید برای ارائه‌دهندگان چالش DNS-01 در ACME **5**
* افزودن پشتیبانی از وضعیت Wi-Fi برای Linux و Windows **6**
* افزودن تنظیمات اولویت منحنی‌ها، پین کردن هش SHA256 کلید عمومی، mTLS و `query_server_name` در ECH به گزینه‌های TLS **7**
* افزودن پشتیبانی از kTLS **8**
* افزودن پشتیبانی از پروکسی ICMP echo (ping) **9**
* افزودن موارد `interface_address`، `network_interface_address` و `default_interface_address` به قوانین **10**
* افزودن مورد `preferred_by` به قوانین مسیریابی **11**
* بهبود سرور DNS از نوع `local` **12**
* افزودن گزینه‌های `disable_tcp_keep_alive`، `tcp_keep_alive` و `tcp_keep_alive_interval` برای فیلدهای Listen و فیلدهای Dial **13**
* افزودن گزینهٔ `bind_address_no_port` برای فیلدهای Dial **14**
* افزودن گزینه‌های رابط سیستم، سرور رله و اعلام برچسب‌ها (advertise tags) برای نقطه پایانی Tailscale **15**
* افزودن سرویس Claude Code Multiplexer **16**
* افزودن سرویس OpenAI Codex Multiplexer **17**
* Apple/Android: بازطراحی رابط کاربری گرافیکی (GUI)
* Apple/Android: افزودن پشتیبانی از اشتراک‌گذاری پیکربندی‌ها از طریق [QRS](https://github.com/qifi-dev/qrs)
* Android: افزودن پشتیبانی از مقاومت در برابر تشخیص VPN از طریق Xposed
* حذف پشتیبانی از go1.23 **18**
* توقف پشتیبانی از Android 5.0 **19**
* به‌روزرسانی uTLS به نسخهٔ v1.8.2 **20**
* به‌روزرسانی quic-go به نسخهٔ v0.59.0
* به‌روزرسانی gVisor به نسخهٔ v20250811
* به‌روزرسانی Tailscale به نسخهٔ v1.92.4

**1**:

خروجی NaiveProxy اکنون از QUIC، ECH، UDP over TCP و کنترل ازدحام QUIC قابل پیکربندی پشتیبانی می‌کند.

فقط در پلتفرم‌های Apple، Android، Windows و برخی معماری‌های Linux در دسترس است. هر نسخهٔ انتشار Windows شامل `libcronet.dll` است — مطمئن شوید این فایل در همان پوشهٔ `sing-box.exe` یا در یکی از پوشه‌های فهرست‌شده در `PATH` قرار دارد.

[خروجی NaiveProxy](/configuration/outbound/naive/) را ببینید.

**2**:

با `auto_redirect` اکنون می‌توانید بر اساس قوانین مسیریابی، اتصال‌ها را از عبور از sing-box مستثنا کنید.

برای پشتیبانی از این قابلیت، کنش جدید `bypass` به قوانین اضافه شده است. اگر قانون در مرحلهٔ پیش‌تطبیق منطبق شود، اتصال مستقیماً و بدون عبور از sing-box برقرار می‌شود.

این قابلیت به Linux با `auto_redirect` فعال نیاز دارد.

[پیش‌تطبیق (Pre-match)](/configuration/shared/pre-match/) و [کنش قانون](/configuration/route/rule_action/#bypass) را ببینید.

**3**:

اکنون `auto_redirect` برای رفع مشکلات سازگاری، اتصال‌های MPTCP را به‌طور پیش‌فرض رد می‌کند. با گزینهٔ جدید `exclude_mptcp` می‌توانید این رفتار را تغییر دهید تا این اتصال‌ها بدون عبور از sing-box برقرار شوند.

یک قانون iproute2 پشتیبان (fallback) اضافه می‌کند که پس از قوانین پیش‌فرض سیستم (32766: main، 32767: default) بررسی می‌شود و تضمین می‌کند هنگامی که هیچ مسیری در جداول سیستم یافت نشد، ترافیک به جدول sing-box هدایت شود. شاخص این قانون از طریق `auto_redirect_iproute2_fallback_rule_index` (پیش‌فرض: 32768) قابل سفارشی‌سازی است.

به [TUN](/configuration/inbound/tun/#exclude_mptcp) مراجعه کنید.

**4**:

`chrome` را به‌عنوان یک گزینهٔ جدید مخزن گواهی در کنار `mozilla` اضافه می‌کند. هر دو مخزن گواهی‌های CA مستقر در چین را فیلتر می‌کنند.

[گواهی](/configuration/certificate/#store) را ببینید.

**5**:

[چالش DNS-01](/configuration/shared/dns01_challenge/) را ببینید.

**6**:

sing-box اکنون می‌تواند وضعیت Wi-Fi را در Linux و Windows پایش کند تا قوانین مسیریابی مبتنی بر `wifi_ssid` و `wifi_bssid` را فعال سازد.

[وضعیت Wi-Fi](/configuration/shared/wifi-state/) را ببینید.

**7**:

به [TLS](/configuration/shared/tls/) مراجعه کنید.

**8**:

گزینه‌های `kernel_tx` و `kernel_rx` را برای ورودی TLS اضافه می‌کند. برون‌سپاری TLS در سطح هسته را از طریق `splice(2)` در Linux 5.1+ با TLS 1.3 فعال می‌کند.

به [TLS](/configuration/shared/tls/) مراجعه کنید.

**9**:

sing-box اکنون می‌تواند درخواست‌های ICMP echo (ping) را پروکسی کند. نوع شبکهٔ جدید `icmp` برای قوانین مسیریابی در دسترس است. از ورودی‌های TUN، WireGuard و Tailscale به خروجی‌های Direct، WireGuard و Tailscale پشتیبانی می‌شود. کنش `reject` نیز می‌تواند به درخواست‌های ICMP echo پاسخ دهد.

**10**:

افزودن موارد جدید برای تطبیق بر اساس آدرس‌های IP رابط شبکه در قوانین مسیریابی، قوانین DNS و مجموعه‌های قوانین.

**11**:

مسیرهای ترجیحی خروجی‌ها را تطبیق می‌دهد. برای Tailscale: دامنه‌های MagicDNS و IPهای مجاز همتایان (peers). برای WireGuard: IPهای مجاز همتایان.

**12**:

سرور DNS از نوع `local` اکنون از تفکیک بومی پلتفرم استفاده می‌کند: `getaddrinfo`/libresolv در پلتفرم‌های Apple و systemd-resolved DBus در Linux. گزینهٔ جدید `prefer_go` برای غیرفعال کردن این رفتار در دسترس است.

[DNS محلی](/configuration/dns/server/local/) را ببینید.

**13**:

بازهٔ اولیهٔ پیش‌فرض TCP keep-alive از 10 دقیقه به 5 دقیقه به‌روزرسانی شده است.

[فیلدهای Dial](/configuration/shared/dial/#tcp_keep_alive) را ببینید.

**14**:

پشتیبانی از گزینهٔ سوکت لینوکس `IP_BIND_ADDRESS_NO_PORT` را هنگام اتصال صریح (bind) به یک نشانی مبدأ اضافه می‌کند.

این کار امکان استفادهٔ مجدد از یک پورت مبدأ واحد را برای چند اتصال فراهم می‌کند و مقیاس‌پذیری را در سناریوهای پروکسی با هم‌زمانی بالا بهبود می‌بخشد.

[فیلدهای Dial](/configuration/shared/dial/#bind_address_no_port) را ببینید.

**15**:

نقطه پایانی Tailscale اکنون می‌تواند یک رابط TUN سیستمی برای مدیریت مستقیم ترافیک ایجاد کند. گزینه‌های جدید `relay_server_port` و `relay_server_static_endpoints` برای اتصال‌های رلهٔ ورودی، و گزینهٔ جدید `advertise_tags` برای اعلام برچسب‌های ACL اضافه شده است.

[نقطه پایانی Tailscale](/configuration/endpoint/tailscale/) را ببینید.

**16**:

سرویس CCM (Claude Code Multiplexer) به شما امکان می‌دهد از طریق توکن‌های سفارشی به اشتراک محلی Claude Code خود از راه دور دسترسی داشته باشید و نیاز به احراز هویت OAuth در کلاینت‌های راه دور را برطرف می‌کند.

[CCM](/configuration/service/ccm) را ببینید.

**17**:

[OCM](/configuration/service/ocm) را ببینید.

**18**:

به دلیل دشواری‌های نگهداری، sing-box 1.13.0 برای کامپایل حداقل به Go 1.24 نیاز دارد.

**19**:

به دلیل دشواری‌های نگهداری، sing-box 1.13.0 آخرین نسخه‌ای خواهد بود که از Android 5.0 پشتیبانی می‌کند، و آن هم تنها از طریق یک نسخهٔ ساخت قدیمی جداگانه (با پسوند `-legacy-android-5`).

برای فایل‌های باینری مستقل، حداقل نسخهٔ Android به Android 6.0 افزایش یافته است، زیرا Termux به Android 7.0 یا جدیدتر نیاز دارد.

**20**:

این به‌روزرسانی نبود افزونهٔ padding را برای اثرانگشت‌های (fingerprints) Chrome 120+ برطرف می‌کند.

همچنین، مستندات با هشداری دربارهٔ آسیب‌پذیری‌های تشخیص اثرانگشت uTLS به‌روزرسانی شده است. استفاده از uTLS به دلیل محدودیت‌های بنیادی معماری برای دور زدن سانسور توصیه نمی‌شود؛ برای مقاومت در برابر تشخیص اثرانگشت TLS به‌جای آن از NaiveProxy استفاده کنید.

#### 1.12.23

* رفع اشکالات و بهبودها

#### 1.13.0-rc.5

* افزودن پشتیبانی از `mipsle`، `mips64le`، `riscv64` و `loong64` برای خروجی NaiveProxy

#### 1.12.22

* رفع اشکالات و بهبودها

#### 1.13.0-rc.3

* رفع اشکالات و بهبودها

#### 1.12.21

* رفع اشکالات و بهبودها

#### 1.13.0-rc.2

* رفع اشکالات و بهبودها

#### 1.12.20

* رفع اشکالات و بهبودها

#### 1.13.0-rc.1

* رفع اشکالات و بهبودها

#### 1.12.19

* رفع اشکالات و بهبودها

#### 1.13.0-beta.8

* افزودن قانون مسیریابی پشتیبان (fallback) برای `auto_redirect` **1**
* رفع اشکالات و بهبودها

**1**:

یک قانون iproute2 پشتیبان (fallback) اضافه می‌کند که پس از قوانین پیش‌فرض سیستم (32766: main، 32767: default) بررسی می‌شود و تضمین می‌کند هنگامی که هیچ مسیری در جداول سیستم یافت نشد، ترافیک به جدول sing-box هدایت شود.

شاخص این قانون از طریق `auto_redirect_iproute2_fallback_rule_index` (پیش‌فرض: 32768) قابل سفارشی‌سازی است.

#### 1.12.18

* افزودن قانون مسیریابی پشتیبان (fallback) برای `auto_redirect` **1**
* رفع اشکالات و بهبودها

**1**:

یک قانون iproute2 پشتیبان (fallback) اضافه می‌کند که پس از قوانین پیش‌فرض سیستم (32766: main، 32767: default) بررسی می‌شود و تضمین می‌کند هنگامی که هیچ مسیری در جداول سیستم یافت نشد، ترافیک به جدول sing-box هدایت شود.

شاخص این قانون از طریق `auto_redirect_iproute2_fallback_rule_index` (پیش‌فرض: 32768) قابل سفارشی‌سازی است.

#### 1.13.0-beta.6

* به‌روزرسانی uTLS به نسخهٔ v1.8.2 **1**
* رفع اشکالات و بهبودها

**1**:

این به‌روزرسانی نبود افزونهٔ padding را برای اثرانگشت‌های (fingerprints) Chrome 120+ برطرف می‌کند.

همچنین، مستندات با هشداری دربارهٔ آسیب‌پذیری‌های تشخیص اثرانگشت uTLS به‌روزرسانی شده است. استفاده از uTLS به دلیل محدودیت‌های بنیادی معماری برای دور زدن سانسور توصیه نمی‌شود؛ برای مقاومت در برابر تشخیص اثرانگشت TLS به‌جای آن از NaiveProxy استفاده کنید.

#### 1.12.17

* به‌روزرسانی uTLS به نسخهٔ v1.8.2 **1**
* رفع اشکالات و بهبودها

**1**:

این به‌روزرسانی نبود افزونهٔ padding را برای اثرانگشت‌های (fingerprints) Chrome 120+ برطرف می‌کند.

همچنین، مستندات با هشداری دربارهٔ آسیب‌پذیری‌های تشخیص اثرانگشت uTLS به‌روزرسانی شده است. استفاده از uTLS به دلیل محدودیت‌های بنیادی معماری برای دور زدن سانسور توصیه نمی‌شود؛ برای مقاومت در برابر تشخیص اثرانگشت TLS به‌جای آن از NaiveProxy استفاده کنید.

#### 1.13.0-beta.5

* رفع اشکالات و بهبودها

#### 1.12.16

* رفع اشکالات و بهبودها

#### 1.13.0-beta.4

* Apple/Android: افزودن پشتیبانی از اشتراک‌گذاری پیکربندی‌ها از طریق [QRS](https://github.com/qifi-dev/qrs)
* Android: افزودن پشتیبانی از مقاومت در برابر تشخیص VPN از طریق Xposed
* به‌روزرسانی quic-go به نسخهٔ v0.59.0
* رفع اشکالات و بهبودها

#### 1.13.0-beta.2

* افزودن گزینهٔ `bind_address_no_port` برای فیلدهای Dial **1**
* رفع اشکالات و بهبودها

**1**:

پشتیبانی از گزینهٔ سوکت لینوکس `IP_BIND_ADDRESS_NO_PORT` را هنگام اتصال صریح (bind) به یک نشانی مبدأ اضافه می‌کند.

این کار امکان استفادهٔ مجدد از یک پورت مبدأ واحد را برای چند اتصال فراهم می‌کند و مقیاس‌پذیری را در سناریوهای پروکسی با هم‌زمانی بالا بهبود می‌بخشد.

[فیلدهای Dial](/configuration/shared/dial/#bind_address_no_port) را ببینید.

#### 1.13.0-beta.1

* افزودن پشتیبانی از رابط سیستم برای نقطه پایانی Tailscale **1**
* رفع اشکالات و بهبودها

**1**:

نقطه پایانی Tailscale اکنون می‌تواند یک رابط TUN سیستمی برای مدیریت مستقیم ترافیک ایجاد کند.

[نقطه پایانی Tailscale](/configuration/endpoint/tailscale/#system_interface) را ببینید.

#### 1.12.15

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.36

* تنزل نسخهٔ quic-go به v0.57.1
* رفع اشکالات و بهبودها

#### 1.13.0-alpha.35

* افزودن پشتیبانی از پیش‌تطبیق (Pre-match) برای `auto_redirect` **1**
* رفع اشکالات و بهبودها

**1**:

با `auto_redirect` اکنون می‌توانید بر اساس قوانین مسیریابی، اتصال‌ها را از عبور از sing-box مستثنا کنید.

برای پشتیبانی از این قابلیت، کنش جدید `bypass` به قوانین اضافه شده است. اگر قانون در مرحلهٔ پیش‌تطبیق منطبق شود، اتصال مستقیماً و بدون عبور از sing-box برقرار می‌شود.

این قابلیت به Linux با `auto_redirect` فعال نیاز دارد.

[پیش‌تطبیق (Pre-match)](/configuration/shared/pre-match/) و [کنش قانون](/configuration/route/rule_action/#bypass) را ببینید.

#### 1.13.0-alpha.34

* افزودن گزینهٔ گواهی Chrome Root Store **1**
* افزودن گزینه‌های جدید برای ارائه‌دهندگان چالش DNS-01 در ACME **2**
* افزودن پشتیبانی از وضعیت Wi-Fi برای Linux و Windows **3**
* به‌روزرسانی naiveproxy به نسخهٔ 143.0.7499.109
* به‌روزرسانی quic-go به نسخهٔ v0.58.0
* به‌روزرسانی tailscale به نسخهٔ v1.92.4
* حذف پشتیبانی از go1.23 **4**
* توقف پشتیبانی از Android 5.0 **5**

**1**:

`chrome` را به‌عنوان یک گزینهٔ جدید مخزن گواهی در کنار `mozilla` اضافه می‌کند. هر دو مخزن گواهی‌های CA مستقر در چین را فیلتر می‌کنند.

[گواهی](/configuration/certificate/#store) را ببینید.

**2**:

[چالش DNS-01](/configuration/shared/dns01_challenge/) را ببینید.

**3**:

sing-box اکنون می‌تواند وضعیت Wi-Fi را در Linux و Windows پایش کند تا قوانین مسیریابی مبتنی بر `wifi_ssid` و `wifi_bssid` را فعال سازد.

[وضعیت Wi-Fi](/configuration/shared/wifi-state/) را ببینید.

**4**:

به دلیل دشواری‌های نگهداری، sing-box 1.13.0 برای کامپایل حداقل به Go 1.24 نیاز دارد.

**5**:

به دلیل دشواری‌های نگهداری، sing-box 1.13.0 آخرین نسخه‌ای خواهد بود که از Android 5.0 پشتیبانی می‌کند، و آن هم تنها از طریق یک نسخهٔ ساخت قدیمی جداگانه (با پسوند `-legacy-android-5`).

برای فایل‌های باینری مستقل، حداقل نسخهٔ Android به Android 6.0 افزایش یافته است، زیرا Termux به Android 7.0 یا جدیدتر نیاز دارد.

#### 1.12.14

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.33

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.32

* حذف گزینهٔ `certificate_public_key_sha256` برای خروجی NaiveProxy **1**
* رفع اشکالات و بهبودها

**1**:

گواهی‌های خودامضا رفتار ترافیک را به‌طور چشمگیری تغییر می‌دهند که این امر هدف طراحی NaiveProxy برای مقاومت در برابر تحلیل ترافیک را نقض می‌کند. به همین دلیل و با توجه به هزینه‌های نگهداری، هیچ دلیلی برای ادامهٔ پشتیبانی از `certificate_public_key_sha256` که برای ساده‌سازی استفاده از گواهی‌های خودامضا طراحی شده بود وجود ندارد.

#### 1.13.0-alpha.31

* افزودن پشتیبانی از QUIC برای خروجی NaiveProxy **1**
* افزودن گزینهٔ کنترل ازدحام QUIC برای NaiveProxy **2**
* رفع اشکالات و بهبودها

**1**:

خروجی NaiveProxy اکنون از QUIC پشتیبانی می‌کند.

[خروجی NaiveProxy](/configuration/outbound/naive/#quic) را ببینید.

**2**:

ورودی و خروجی NaiveProxy اکنون از الگوریتم‌های قابل‌پیکربندی کنترل ازدحام QUIC، از جمله BBR و BBRv2 پشتیبانی می‌کنند.

[ورودی NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) و [خروجی NaiveProxy](/configuration/outbound/naive/#quic_congestion_control) را ببینید.

#### 1.13.0-alpha.30

* افزودن پشتیبانی از ECH برای خروجی NaiveProxy **1**
* افزودن گزینهٔ `tls.ech.query_server_name` **2**
* رفع مشکل خروجی NaiveProxy در Windows **3**
* افزودن سرویس OpenAI Codex Multiplexer **4**
* رفع اشکالات و بهبودها

**1**:

[خروجی NaiveProxy](/configuration/outbound/naive/#tls) را ببینید.

**2**:

به [TLS](/configuration/shared/tls/#query_server_name) مراجعه کنید.

**3**:

هر انتشار Windows اکنون شامل `libcronet.dll` است. مطمئن شوید که این فایل در همان پوشهٔ `sing-box.exe` یا در پوشه‌ای موجود در `PATH` قرار دارد.

**4**:

[OCM](/configuration/service/ocm) را ببینید.

#### 1.13.0-alpha.29

* افزودن پشتیبانی از UDP over TCP برای خروجی naiveproxy **1**
* رفع اشکالات و بهبودها

**1**:

[خروجی NaiveProxy](/configuration/outbound/naive/#udp_over_tcp) را ببینید.

#### 1.13.0-alpha.28

* افزودن خروجی NaiveProxy **1**
* افزودن گزینه‌های `disable_tcp_keep_alive`، `tcp_keep_alive` و `tcp_keep_alive_interval` برای فیلدهای Dial **2**
* به‌روزرسانی بازهٔ اولیهٔ پیش‌فرض TCP keep-alive از ۱۰ دقیقه به ۵ دقیقه
* به‌روزرسانی quic-go به نسخهٔ v0.57.1
* رفع اشکالات و بهبودها

**1**:

فقط در پلتفرم‌های Apple، Android، Windows و برخی معماری‌های Linux در دسترس است.

[خروجی NaiveProxy](/configuration/outbound/naive/) را ببینید.

**2**:

[فیلدهای Dial](/configuration/shared/dial/#tcp_keep_alive) را ببینید.

* __متأسفانه به‌دلایل غیرفنی در حال حاضر نمی‌توانیم تأییدیهٔ Apple (notarization) را برای نسخهٔ مستقل کلاینت macOS دریافت کنیم. از آنجا که افزونه‌های سیستمی برای کار کردن به امضا نیاز دارند، ناچار شده‌ایم انتشار این نسخه را موقتاً متوقف کنیم.__

__قصد داریم مشکل انتشار در App Store را برطرف کنیم و یک کلاینت دسکتاپ مستقل جدید راه‌اندازی کنیم، اما تا آن زمان تنها کلاینت‌های موجود در TestFlight در دسترس خواهند بود (مگر اینکه عضو Apple Developer Program باشید و از کد منبع کامپایل کنید).__

#### 1.12.13

* رفع مشکل ورودی Naive
* رفع اشکالات و بهبودها

__متأسفانه به‌دلایل غیرفنی در حال حاضر نمی‌توانیم تأییدیهٔ Apple (notarization) را برای نسخهٔ مستقل کلاینت macOS دریافت کنیم. از آنجا که افزونه‌های سیستمی برای کار کردن به امضا نیاز دارند، ناچار شده‌ایم انتشار این نسخه را موقتاً متوقف کنیم.__

__قصد داریم مشکل انتشار در App Store را برطرف کنیم و یک کلاینت دسکتاپ مستقل جدید راه‌اندازی کنیم، اما تا آن زمان تنها کلاینت‌های موجود در TestFlight در دسترس خواهند بود (مگر اینکه عضو Apple Developer Program باشید و از کد منبع کامپایل کنید).__

#### 1.12.12

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.26

* به‌روزرسانی quic-go به نسخهٔ v0.55.0
* رفع نشت حافظه در Hysteria2
* رفع اشکالات و بهبودها

#### 1.12.11

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.24

* افزودن سرویس Claude Code Multiplexer **1**
* رفع اشکالات و بهبودها

**1**:

سرویس CCM (Claude Code Multiplexer) به شما امکان می‌دهد از طریق توکن‌های سفارشی به اشتراک محلی Claude Code خود از راه دور دسترسی داشته باشید و نیاز به احراز هویت OAuth در کلاینت‌های راه دور را برطرف می‌کند.

[CCM](/configuration/service/ccm) را ببینید.

#### 1.13.0-alpha.23

* رفع مشکل سازگاری با MPTCP **1**
* رفع اشکالات و بهبودها

**1**:

`auto_redirect` اکنون برای رفع مشکلات سازگاری، اتصال‌های MPTCP را به‌طور پیش‌فرض رد می‌کند، اما می‌توانید از طریق گزینهٔ جدید `exclude_mptcp` آن را به عبور نکردن از sing-box (دور زدن) تغییر دهید.

به [TUN](/configuration/inbound/tun/#exclude_mptcp) مراجعه کنید.

#### 1.13.0-alpha.22

* به‌روزرسانی uTLS به نسخهٔ v1.8.1 **1**
* رفع اشکالات و بهبودها

**1**:

این به‌روزرسانی یک مشکل بحرانی را برطرف می‌کند که می‌توانست باعث شناسایی اثرانگشت‌های شبیه‌سازی‌شدهٔ Chrome شود؛ به <https://github.com/refraction-networking/utls/pull/375> مراجعه کنید.

#### 1.12.10

* به‌روزرسانی uTLS به نسخهٔ v1.8.1 **1**
* رفع اشکالات و بهبودها

**1**:

این به‌روزرسانی یک مشکل بحرانی را برطرف می‌کند که می‌توانست باعث شناسایی اثرانگشت‌های شبیه‌سازی‌شدهٔ Chrome شود؛ به <https://github.com/refraction-networking/utls/pull/375> مراجعه کنید.

#### 1.13.0-alpha.21

* رفع نبود پشتیبانی از mTLS در گزینه‌های کلاینت **1**
* رفع اشکالات و بهبودها

به [TLS](/configuration/shared/tls/) مراجعه کنید.

#### 1.12.9

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.16

* افزودن تنظیمات اولویت منحنی‌ها، پین کردن هش SHA256 کلید عمومی و mTLS به گزینه‌های TLS **1**
* رفع اشکالات و بهبودها

به [TLS](/configuration/shared/tls/) مراجعه کنید.

#### 1.13.0-alpha.15

* به‌روزرسانی quic-go به نسخهٔ v0.54.0
* به‌روزرسانی gVisor به نسخهٔ v20250811
* به‌روزرسانی Tailscale به نسخهٔ v1.86.5
* رفع اشکالات و بهبودها

#### 1.12.8

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.11

* رفع اشکالات و بهبودها

#### 1.12.5

* رفع اشکالات و بهبودها

#### 1.13.0-alpha.10

* بهبود پشتیبانی از kTLS **1**
* رفع اشکالات و بهبودها

**1**:

kTLS اکنون با پیاده‌سازی‌های سفارشی TLS به‌جز uTLS نیز سازگار است.

#### 1.12.4

* رفع اشکالات و بهبودها

#### 1.12.3

* رفع اشکالات و بهبودها

#### 1.12.2

* رفع اشکالات و بهبودها

#### 1.12.1

* رفع اشکالات و بهبودها

#### 1.12.0

* بازطراحی سرورهای DNS **1**
* افزودن گزینه‌های تفکیک‌کنندهٔ دامنه**2**
* افزودن پشتیبانی از تکه‌تکه‌سازی TLS / تکه‌تکه‌سازی رکورد به گزینه‌های مسیریابی و گزینه‌های TLS خروجی **3**
* افزودن گزینه‌های گواهی **4**
* افزودن نقطه پایانی و سرور DNS برای Tailscale **5**
* حذف پشتیبانی از go1.22 **6**
* افزودن پروتکل AnyTLS **7**
* مهاجرت به پیاده‌سازی ECH در کتابخانهٔ استاندارد (stdlib) **8**
* افزودن تشخیص‌دهندهٔ NTP **9**
* افزودن پشتیبانی از wildcard SNI برای ورودی ShadowTLS **10**
* بهبود `auto_redirect` **11**
* افزودن گزینه‌های کنترلی برای شنوندگان (listeners) **12**
* افزودن سرویس DERP **13**
* افزودن سرویس Resolved و سرور DNS آن **14**
* افزودن سرویس SSM API **15**
* افزودن پشتیبانی از آدرس loopback به TUN **16**
* بهبود کارایی TUN در پلتفرم‌های Apple **17**
* به‌روزرسانی quic-go به نسخهٔ v0.52.0
* به‌روزرسانی gVisor به نسخهٔ 20250319.0
* به‌روزرسانی وضعیت کلاینت‌های گرافیکی در فروشگاه‌ها **18**

**1**:

سرورهای DNS برای کارایی و مقیاس‌پذیری بهتر بازطراحی شده‌اند.

[سرور DNS](/configuration/dns/server/) را ببینید.

برای مهاجرت، [مهاجرت به قالب‌های جدید سرور DNS](/migration/#مهاجرت-به-قالبهای-جدید-سرور-dns-migrate-to-new-dns-server-formats) را ببینید.

سازگاری با قالب‌های قدیمی در sing-box 1.14.0 حذف خواهد شد.

**2**:

قوانین قدیمی `outbound` در DNS منسوخ شده‌اند و می‌توانند با گزینهٔ جدید `domain_resolver` جایگزین شوند.

[فیلدهای Dial](/configuration/shared/dial/#domain_resolver) و [مسیریابی](/configuration/route/#default_domain_resolver) را ببینید.

برای مهاجرت، [انتقال موارد مربوط به خروجی از قوانین DNS به تفکیک‌کنندهٔ دامنه](/migration/#مهاجرت-آیتمهای-outbound-در-قانون-dns-به-حلکنندهٔ-نام-دامنه-migrate-outbound-dns-rule-items-to-domain-resolver) را ببینید.

**3**:

[کنش قانون مسیریابی](/configuration/route/rule_action/#tls_fragment) و [TLS](/configuration/shared/tls/) را ببینید.

**4**:

گزینه‌های جدید گواهی به شما امکان می‌دهند فهرست پیش‌فرض گواهی‌های CA مورد اعتماد X509 را مدیریت کنید.

برای فهرست گواهی‌های سیستم، مشکلی که باعث می‌شد Go گواهی‌های مورد اعتماد Android را به‌درستی نخواند برطرف شد.

همچنین می‌توانید به‌جای آن از Mozilla Included List استفاده کنید یا خودتان گواهی‌های مورد اعتماد اضافه نمایید.

[گواهی](/configuration/certificate/) را ببینید.

**5**:

[Tailscale](/configuration/endpoint/tailscale/) را ببینید.

**6**:

به دلیل دشواری‌های نگهداری، sing-box 1.12.0 برای کامپایل حداقل به Go 1.23 نیاز دارد.

برای کاربران Windows 7، باینری‌های قدیمی همچنان با Go 1.23 و وصله‌هایی از [MetaCubeX/go](https://github.com/MetaCubeX/go) کامپایل می‌شوند.

**7**:

پروتکل جدید AnyTLS ادعا می‌کند ویژگی‌های ترافیک پروکسی TLS را کاهش می‌دهد و با یک طرح مالتی‌پلکسینگ جدید عرضه می‌شود.

[ورودی AnyTLS](/configuration/inbound/anytls/) و [خروجی AnyTLS](/configuration/outbound/anytls/) را ببینید.

**8**:

به [TLS](/configuration/shared/tls) مراجعه کنید.

برچسب ساخت `with_ech` دیگر مورد نیاز نیست و حذف شده است.

**9**:

[تشخیص پروتکل](/configuration/route/sniff/) را ببینید.

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) را ببینید.

**11**:

اکنون `auto_redirect` مشکلات سازگاری میان tun و شبکه‌های پل (bridge) Docker را برطرف می‌کند؛ [Tun](/configuration/inbound/tun/#auto_redirect) را ببینید.

**12**:

اکنون می‌توانید `bind_interface`، `routing_mark` و `reuse_addr` را در فیلدهای Listen تنظیم کنید.

[فیلدهای Listen](/configuration/shared/listen/) را ببینید.

**13**:

سرویس DERP یک سرور Tailscale DERP مشابه [derper](https://pkg.go.dev/tailscale.com/cmd/derper) است.

[سرویس DERP](/configuration/service/derp/) را ببینید.

**14**:

سرویس Resolved یک سرویس جعلی systemd-resolved DBUS برای دریافت تنظیمات DNS از سایر برنامه‌ها (مثلاً NetworkManager) و ارائهٔ تفکیک DNS است.

[سرویس Resolved](/configuration/service/resolved/) و [سرور DNS Resolved](/configuration/dns/server/resolved/) را ببینید.

**15**:

سرویس SSM API یک سرور API از نوع RESTful برای مدیریت سرورهای Shadowsocks است.

[سرویس SSM API](/configuration/service/ssm-api/) را ببینید.

**16**:

TUN اکنون StosVPN از SideStore را پیاده‌سازی می‌کند.

[Tun](/configuration/inbound/tun/#loopback_address) را ببینید.

**17**:

کارایی ورودی TUN را در پلتفرم‌های Apple، به‌ویژه در پشتهٔ gVisor، به‌طور چشمگیری بهبود داده‌ایم.

داده‌های زیر با استفاده از [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) روی M4 MacBook Pro آزمایش شده است.

| نسخه | پشته | MTU | آپلود | دانلود |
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

همچنان در به‌روزرسانی برنامه‌های sing-box خود در App Store و Play Store با مشکل مواجه هستیم. تا زمانی که برنامه‌ها را بازنویسی و مجدداً ارسال نکنیم، غیرقابل بازیابی تلقی می‌شوند. بنابراین پس از این انتشار، تا زمانی که اطلاعات جدیدی وجود نداشته باشد، این اطلاعیه را تکرار نخواهیم کرد.

### 1.11.15

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.32

* بهبود کارایی TUN در پلتفرم‌های Apple **1**
* رفع اشکالات و بهبودها

**1**:

کارایی ورودی TUN را در پلتفرم‌های Apple، به‌ویژه در پشتهٔ gVisor، به‌طور چشمگیری بهبود داده‌ایم.

### 1.11.14

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.24

* اجازهٔ فعال‌سازی هم‌زمان `tls_fragment` و `tls_record_fragment` **1**
* همچنین افزودن گزینه‌های تکه‌تکه‌سازی (fragment) برای پیکربندی کلاینت TLS **2**
* رفع اشکالات و بهبودها

**1**:

فقط برای اشکال‌زدایی است؛ اگر تکه‌تکه‌سازی رکورد کار می‌کند، توصیه می‌شود آن را غیرفعال کنید.

[کنش مسیریابی](/configuration/route/rule_action/#tls_fragment) را ببینید.

**2**:

به [TLS](/configuration/shared/tls/) مراجعه کنید.

#### 1.12.0-beta.23

* افزودن پشتیبانی از آدرس loopback به TUN **1**
* افزودن پشتیبانی از کش برای ssm-api **2**
* رفع اشکالات و بهبودها

**1**:

TUN اکنون StosVPN از SideStore را پیاده‌سازی می‌کند.

[Tun](/configuration/inbound/tun/#loopback_address) را ببینید.

**2**:

[سرویس SSM API](/configuration/service/ssm-api/#cache_path) را ببینید.

#### 1.12.0-beta.21

* رفع نبود گزینهٔ `home` برای سرویس DERP **1**
* رفع اشکالات و بهبودها

**1**:

اکنون می‌توانید انتخاب کنید صفحهٔ اصلی DERP چه چیزی نمایش دهد، درست مانند پرچم `-home` در derper.

[DERP](/configuration/service/derp/#home) را ببینید.

### 1.11.13

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.17

* به‌روزرسانی quic-go به نسخهٔ v0.52.0
* رفع اشکالات و بهبودها

#### 1.12.0-beta.15

* افزودن سرویس DERP **1**
* افزودن سرویس Resolved و سرور DNS آن **2**
* افزودن سرویس SSM API **3**
* رفع اشکالات و بهبودها

**1**:

سرویس DERP یک سرور Tailscale DERP مشابه [derper](https://pkg.go.dev/tailscale.com/cmd/derper) است.

[سرویس DERP](/configuration/service/derp/) را ببینید.

**2**:

سرویس Resolved یک سرویس جعلی systemd-resolved DBUS برای دریافت تنظیمات DNS از سایر برنامه‌ها (مثلاً NetworkManager) و ارائهٔ تفکیک DNS است.

[سرویس Resolved](/configuration/service/resolved/) و [سرور DNS Resolved](/configuration/dns/server/resolved/) را ببینید.

**3**:

سرویس SSM API یک سرور API از نوع RESTful برای مدیریت سرورهای Shadowsocks است.

[سرویس SSM API](/configuration/service/ssm-api/) را ببینید.

### 1.11.11

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.13

* افزودن گزینه‌های مسیریابی تکه‌تکه‌سازی رکورد TLS **1**
* افزودن گزینهٔ جاافتادهٔ `accept_routes` برای Tailscale **2**
* رفع اشکالات و بهبودها

**1**:

[کنش مسیریابی](/configuration/route/rule_action/#tls_record_fragment) را ببینید.

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) را ببینید.

#### 1.12.0-beta.10

* افزودن گزینه‌های کنترلی برای شنوندگان (listeners) **1**
* رفع اشکالات و بهبودها

**1**:

اکنون می‌توانید `bind_interface`، `routing_mark` و `reuse_addr` را در فیلدهای Listen تنظیم کنید.

[فیلدهای Listen](/configuration/shared/listen/) را ببینید.

### 1.11.10

* لغو منسوخ شدن خروجی `block` **1**
* رفع اشکالات و بهبودها

**1**:

از آنجا که هنوز جایگزینی برای استفاده از خروجی `block` در انتخاب‌گرها (selectors) نداریم، تصمیم گرفتیم به‌طور موقت منسوخ شدن خروجی `block` را لغو کنیم تا زمانی که جایگزینی در آینده در دسترس قرار گیرد.

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.9

* به‌روزرسانی quic-go به نسخهٔ v0.51.0
* رفع اشکالات و بهبودها

### 1.11.9

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.5

* رفع اشکالات و بهبودها

### 1.11.8

* بهبود `auto_redirect` **1**
* رفع اشکالات و بهبودها

**1**:

اکنون `auto_redirect` مشکلات سازگاری میان TUN و شبکه‌های پل (bridge) Docker را برطرف می‌کند؛ [Tun](/configuration/inbound/tun/#auto_redirect) را ببینید.

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.3

* رفع اشکالات و بهبودها

### 1.11.7

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-beta.1

* رفع اشکالات و بهبودها

**1**:

اکنون `auto_redirect` مشکلات سازگاری میان tun و شبکه‌های پل (bridge) Docker را برطرف می‌کند؛ [Tun](/configuration/inbound/tun/#auto_redirect) را ببینید.

### 1.11.6

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-alpha.19

* به‌روزرسانی gVisor به نسخهٔ 20250319.0
* رفع اشکالات و بهبودها

#### 1.12.0-alpha.18

* افزودن پشتیبانی از wildcard SNI برای ورودی ShadowTLS **1**
* رفع اشکالات و بهبودها

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) را ببینید.

#### 1.12.0-alpha.17

* افزودن تشخیص‌دهندهٔ NTP **1**
* رفع اشکالات و بهبودها

**1**:

[تشخیص پروتکل](/configuration/route/sniff/) را ببینید.

#### 1.12.0-alpha.16

* به‌روزرسانی رفتار `domain_resolver` **1**
* رفع اشکالات و بهبودها

**1**:

`route.default_domain_resolver` یا `outbound.domain_resolver` اکنون هنگامی که تنها یک سرور DNS پیکربندی شده باشد، اختیاری است.

[فیلدهای Dial](/configuration/shared/dial/#domain_resolver) را ببینید.

### 1.11.5

* رفع اشکالات و بهبودها

_به‌طور موقت قادر به به‌روزرسانی برنامه‌های sing-box در App Store نیستیم زیرا بازبین به اشتباه تشخیص داد که قوانین را نقض کرده‌ایم (کاربران TestFlight تحت تأثیر قرار نمی‌گیرند)._

#### 1.12.0-alpha.13

* انتقال سرور DNS `predefined` به کنش قانون DNS **1**
* رفع اشکالات و بهبودها

**1**:

[کنش قانون DNS](/configuration/dns/rule_action/#predefined) را ببینید.

### 1.11.4

* رفع اشکالات و بهبودها

#### 1.12.0-alpha.11

* رفع اشکالات و بهبودها

#### 1.12.0-alpha.10

* افزودن پروتکل AnyTLS **1**
* بهبود کنش مسیریابی `resolve` **2**
* مهاجرت به پیاده‌سازی ECH در کتابخانهٔ استاندارد (stdlib) **3**
* رفع اشکالات و بهبودها

**1**:

پروتکل جدید AnyTLS ادعا می‌کند ویژگی‌های ترافیک پروکسی TLS را کاهش می‌دهد و با یک طرح مالتی‌پلکسینگ جدید عرضه می‌شود.

[ورودی AnyTLS](/configuration/inbound/anytls/) و [خروجی AnyTLS](/configuration/outbound/anytls/) را ببینید.

**2**:

کنش مسیریابی `resolve` اکنون مانند کنش‌های مسیریابی DNS، گزینهٔ `disable_cache` و سایر گزینه‌ها را می‌پذیرد. [کنش مسیریابی](/configuration/route/rule_action) را ببینید.

**3**:

به [TLS](/configuration/shared/tls) مراجعه کنید.

برچسب ساخت `with_ech` دیگر مورد نیاز نیست و حذف شده است.

#### 1.12.0-alpha.7

* افزودن سرور DNS Tailscale **1**
* رفع اشکالات و بهبودها

**1**:

[Tailscale](/configuration/dns/server/tailscale/) را ببینید.

#### 1.12.0-alpha.6

* افزودن نقطه پایانی Tailscale **1**
* حذف پشتیبانی از go1.22 **2**
* رفع اشکالات و بهبودها

**1**:

[Tailscale](/configuration/endpoint/tailscale/) را ببینید.

**2**:

به دلیل دشواری‌های نگهداری، sing-box 1.12.0 برای کامپایل حداقل به Go 1.23 نیاز دارد.

برای کاربران Windows 7، باینری‌های قدیمی همچنان با Go 1.23 و وصله‌هایی از [MetaCubeX/go](https://github.com/MetaCubeX/go) کامپایل می‌شوند.

### 1.11.3

* رفع اشکالات و بهبودها

_این نسخه جایگزین 1.11.2 می‌شود، چون اشکالی در فرایند یکپارچه‌سازی مداوم باعث انتشار فایل‌های باینری اشتباه شده بود._

#### 1.12.0-alpha.5

* رفع اشکالات و بهبودها

### 1.11.1

* رفع اشکالات و بهبودها

#### 1.12.0-alpha.2

* به‌روزرسانی quic-go به نسخهٔ v0.49.0
* رفع اشکالات و بهبودها

#### 1.12.0-alpha.1

* بازطراحی سرورهای DNS **1**
* افزودن گزینه‌های تفکیک‌کنندهٔ دامنه**2**
* افزودن گزینه‌های مسیریابی برای تکه‌تکه‌سازی TLS **3**
* افزودن گزینه‌های گواهی **4**

**1**:

سرورهای DNS برای کارایی و مقیاس‌پذیری بهتر بازطراحی شده‌اند.

[سرور DNS](/configuration/dns/server/) را ببینید.

برای مهاجرت، [مهاجرت به قالب‌های جدید سرور DNS](/migration/#مهاجرت-به-قالبهای-جدید-سرور-dns-migrate-to-new-dns-server-formats) را ببینید.

سازگاری با قالب‌های قدیمی در sing-box 1.14.0 حذف خواهد شد.

**2**:

قوانین قدیمی `outbound` در DNS منسوخ شده‌اند و می‌توانند با گزینهٔ جدید `domain_resolver` جایگزین شوند.

[فیلدهای Dial](/configuration/shared/dial/#domain_resolver) و [مسیریابی](/configuration/route/#default_domain_resolver) را ببینید.

برای مهاجرت، [انتقال موارد مربوط به خروجی از قوانین DNS به تفکیک‌کنندهٔ دامنه](/migration/#مهاجرت-آیتمهای-outbound-در-قانون-dns-به-حلکنندهٔ-نام-دامنه-migrate-outbound-dns-rule-items-to-domain-resolver) را ببینید.

**3**:

گزینه‌های جدید مسیریابی برای تکه‌تکه‌سازی TLS به شما امکان می‌دهند برای عبور از دیوارهای آتش، پیام‌های دست‌دهی TLS را به چند تکه تقسیم کنید.

این قابلیت برای عبور از دیوارهای آتش ساده‌ای طراحی شده است که بر پایهٔ **تطبیق محتوای رمزنگاری‌نشدهٔ بسته‌ها** کار می‌کنند و نباید از آن برای دور زدن سامانه‌های واقعی سانسور استفاده کرد.

از آنجا که در طراحی این قابلیت کارایی در اولویت نبوده است، آن را فقط برای نام‌های سروری که می‌دانید مسدود هستند فعال کنید و از اعمال آن به همهٔ اتصال‌ها بپرهیزید.

[کنش مسیریابی](/configuration/route/rule_action/#tls_fragment) را ببینید.

**4**:

گزینه‌های جدید گواهی به شما امکان می‌دهند فهرست پیش‌فرض گواهی‌های CA مورد اعتماد X509 را مدیریت کنید.

برای فهرست گواهی‌های سیستم، مشکلی که باعث می‌شد Go گواهی‌های مورد اعتماد Android را به‌درستی نخواند برطرف شد.

همچنین می‌توانید به‌جای آن از Mozilla Included List استفاده کنید یا خودتان گواهی‌های مورد اعتماد اضافه نمایید.

[گواهی](/configuration/certificate/) را ببینید.

### 1.11.0

تغییرات مهم از نسخهٔ 1.10:

* معرفی کنش‌های قانون **1**
* بهبود سازگاری TUN **3**
* ادغام گزینه‌های مسیریابی در کنش‌های مسیریابی **4**
* افزودن موارد `network_type`، `network_is_expensive` و `network_is_constrainted` به قوانین **5**
* افزودن امکان برقراری اتصال از طریق چند شبکه **6**
* افزودن گزینهٔ `cache_capacity` برای DNS **7**
* افزودن گزینه‌های مسیریابی `override_address` و `override_port` **8**
* ارتقای خروجی WireGuard به نقطهٔ پایانی **9**
* افزودن پشتیبانی از UDP GSO برای WireGuard
* فعال‌سازی تطبیقی GSO **10**
* افزودن گزینهٔ مسیریابی برای تعیین مهلت زمانی UDP **11**
* افزودن گزینه‌های بیشتر برای استتار در Hysteria2 **12**
* افزودن دستور `rule-set merge`
* افزودن پشتیبانی از پرش پورت در Hysteria2 **13**
* به‌روزرسانی رفتار `ignore_client_bandwidth` در Hysteria2 **14**

**1**:

کنش‌های جدید قانون جایگزین فیلدهای قدیمی ورودی و فیلدهای ویژهٔ خروجی می‌شوند و می‌توان از آن‌ها برای پیش‌تطبیق **2** استفاده کرد.

[قانون](/configuration/route/rule/)، [کنش قانون](/configuration/route/rule_action/)، [قانون DNS](/configuration/dns/rule/) و [کنش قانون DNS](/configuration/dns/rule_action/) را ببینید.

برای مهاجرت، [مهاجرت از خروجی‌های ویژهٔ قدیمی به کنش‌های قانون](/migration/#مهاجرت-خروجیهای-ویژهٔ-قدیمی-به-کنشهای-قانون-migrate-legacy-special-outbounds-to-rule-actions)، [مهاجرت از فیلدهای قدیمی ورودی به کنش‌های قانون](/migration/#مهاجرت-فیلدهای-قدیمی-ورودی-به-کنشهای-قانون-migrate-legacy-inbound-fields-to-rule-actions) و [مهاجرت از گزینه‌های قدیمی مسیریابی DNS به کنش‌های قانون](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) را ببینید.

**2**:

مشابه پیش‌تطبیق در Surge.

به‌طور مشخص، کنش‌های جدید قانون برای بهبود سازگاری TUN امکان رد کردن اتصال‌ها را پیش از برقراری آن‌ها فراهم می‌کنند. برای این کار، در پاسخ به اتصال‌های TCP پیام TCP RST و در پاسخ به بسته‌های UDP پیام ICMP مبنی بر دسترس‌ناپذیر بودن پورت ارسال می‌شود.

[کنش قانون](/configuration/route/rule_action/) را ببینید.

**3**:

وقتی پشتهٔ `gvisor` در TUN فعال است، حتی اگر مسیریابی درخواست را بپذیرد، در صورت شکست برقراری اتصال خروجی، باز هم نیازی به برقراری اتصال ورودی نیست و در پاسخ TCP RST ارسال می‌شود.

**4**:

گزینه‌های مسیریابی در کنش‌های مسیریابی DNS دیگر منسوخ به شمار نمی‌روند. [کنش مسیریابی DNS](/configuration/dns/rule_action/) را ببینید.

همچنین اکنون می‌توانید `udp_disable_domain_unmapping` و `udp_connect` را در کنش مسیریابی نیز تنظیم کنید. [کنش مسیریابی](/configuration/route/rule_action/) را ببینید.

**5**:

در کلاینت‌های گرافیکی، موارد جدید قانون مسیریابی امکان تطبیق بر اساس نوع شبکه (وای‌فای، شبکهٔ تلفن همراه و غیره)، پرهزینه بودن شبکه و فعال بودن حالت مصرف کم داده را فراهم می‌کنند.

[قانون مسیریابی](/configuration/route/rule/)، [قانون مسیریابی DNS](/configuration/dns/rule/) و [قانون Headless](/configuration/rule-set/headless-rule/) را ببینید.

**6**:

مشابه راهبرد Surge.

گزینه‌های جدید به شما امکان می‌دهند از طریق چند رابط شبکه متصل شوید، نوع خاصی از رابط را در اولویت قرار دهید یا فقط از همان نوع استفاده کنید و مهلت زمانی برای رفتن به سراغ رابط‌های دیگر تعیین کنید.

[فیلدهای Dial](/configuration/shared/dial/#network_strategy)، [کنش قانون](/configuration/route/rule_action/#network_strategy) و [مسیریابی](/configuration/route/#default_network_strategy) را ببینید.

**7**:

[DNS](/configuration/dns/#cache_capacity) را ببینید.

**8**:

[کنش قانون](/configuration/route/rule_action/#override_address) و [انتقال فیلدهای بازنویسی مقصد به گزینه‌های مسیریابی](/migration/#مهاجرت-فیلدهای-بازنویسی-مقصد-به-گزینههای-مسیریابی-migrate-destination-override-fields-to-route-options) را ببینید.

**9**:

نقطهٔ پایانی جدید WireGuard قابلیت‌های ورودی و خروجی را با هم ترکیب می‌کند و خروجی قدیمی در sing-box 1.13.0 حذف خواهد شد.

[نقطهٔ پایانی](/configuration/endpoint/)، [نقطهٔ پایانی WireGuard](/configuration/endpoint/wireguard/) و [انتقال فیلدهای خروجی WireGuard به گزینه‌های مسیریابی](/migration/#مهاجرت-خروجی-wireguard-به-نقطهٔ-پایانی-migrate-wireguard-outbound-to-endpoint) را ببینید.

**10**:

برای خروجی و نقطهٔ پایانی WireGuard، در صورت دسترس‌پذیری GSO، این قابلیت به‌طور خودکار فعال می‌شود. [خروجی WireGuard](/configuration/outbound/wireguard/#gso) را ببینید.

GSO از TUN حذف شده است. [موارد منسوخ](/deprecated/#گزینهٔ-gso-در-tun-gso-option-in-tun) را ببینید.

**11**:

[کنش قانون](/configuration/route/rule_action/#udp_timeout) را ببینید.

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) را ببینید.

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) را ببینید.

**14**:

وقتی `up_mbps` و `down_mbps` تنظیم شده باشند، `ignore_client_bandwidth` در عوض مانع استفادهٔ کلاینت‌ها از الگوریتم کنترل ازدحام BBR می‌شود.

### 1.10.7

* رفع اشکالات و بهبودها

#### 1.11.0-beta.20

* به‌روزرسانی رفتار `ignore_client_bandwidth` در Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

وقتی `up_mbps` و `down_mbps` تنظیم شده باشند، `ignore_client_bandwidth` در عوض مانع استفادهٔ کلاینت‌ها از الگوریتم کنترل ازدحام BBR می‌شود.

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) را ببینید.

#### 1.11.0-beta.17

* افزودن پشتیبانی از پرش پورت در Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) را ببینید.

#### 1.11.0-beta.14

* امکان افزودن مجموعه‌های آدرس مشمول یا مستثنا از مسیریابی به مسیرها **1**
* رفع اشکالات و بهبودها

**1**:

وقتی `auto_redirect` فعال نیست، `route[_exclude]_address_set` مستقیماً به مسیرهای TUN اضافه می‌شود (معادل `route[_exclude]_address`).

توجه داشته باشید که این قابلیت **در کلاینت گرافیکی Android کار نمی‌کند**، زیرا VpnService در Android نمی‌تواند تعداد زیادی مسیر را مدیریت کند (DeadSystemException). در همهٔ کلاینت‌های خط فرمان و پلتفرم‌های Apple به‌خوبی کار می‌کند.

[route_address_set](/configuration/inbound/tun/#route_address_set) و [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) را ببینید.

#### 1.11.0-beta.12

* افزودن دستور `rule-set merge`
* رفع اشکالات و بهبودها

#### 1.11.0-beta.3

* افزودن گزینه‌های بیشتر برای استتار در Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) را ببینید.

#### 1.11.0-alpha.25

* به‌روزرسانی quic-go به نسخهٔ v0.48.2
* رفع اشکالات و بهبودها

#### 1.11.0-alpha.22

* افزودن گزینهٔ مسیریابی برای تعیین مهلت زمانی UDP **1**
* رفع اشکالات و بهبودها

**1**:

[کنش قانون](/configuration/route/rule_action/#udp_timeout) را ببینید.

#### 1.11.0-alpha.20

* افزودن پشتیبانی از UDP GSO برای WireGuard
* فعال‌سازی تطبیقی GSO **1**

**1**:

برای خروجی و نقطهٔ پایانی WireGuard، در صورت دسترس‌پذیری GSO، این قابلیت به‌طور خودکار فعال می‌شود. [خروجی WireGuard](/configuration/outbound/wireguard/#gso) را ببینید.

GSO از TUN حذف شده است. [موارد منسوخ](/deprecated/#گزینهٔ-gso-در-tun-gso-option-in-tun) را ببینید.

#### 1.11.0-alpha.19

* ارتقای خروجی WireGuard به نقطهٔ پایانی **1**
* رفع اشکالات و بهبودها

**1**:

نقطهٔ پایانی جدید WireGuard قابلیت‌های ورودی و خروجی را با هم ترکیب می‌کند و خروجی قدیمی در sing-box 1.13.0 حذف خواهد شد.

[نقطهٔ پایانی](/configuration/endpoint/)، [نقطهٔ پایانی WireGuard](/configuration/endpoint/wireguard/) و [انتقال فیلدهای خروجی WireGuard به گزینه‌های مسیریابی](/migration/#مهاجرت-خروجی-wireguard-به-نقطهٔ-پایانی-migrate-wireguard-outbound-to-endpoint) را ببینید.

### 1.10.2

* افزودن هشدار برای موارد منسوخ
* رفع مشکل عبور اتصال‌های WebSocket از پروکسی در ورودی‌های HTTP و mixed
* رفع اشکالات و بهبودها

#### 1.11.0-alpha.18

* رفع اشکالات و بهبودها

#### 1.11.0-alpha.16

* افزودن گزینهٔ `cache_capacity` برای DNS **1**
* افزودن گزینه‌های مسیریابی `override_address` و `override_port` **2**
* رفع اشکالات و بهبودها

**1**:

[DNS](/configuration/dns/#cache_capacity) را ببینید.

**2**:

[کنش قانون](/configuration/route/rule_action/#override_address) و [انتقال فیلدهای بازنویسی مقصد به گزینه‌های مسیریابی](/migration/#مهاجرت-فیلدهای-بازنویسی-مقصد-به-گزینههای-مسیریابی-migrate-destination-override-fields-to-route-options) را ببینید.

#### 1.11.0-alpha.15

* بهبود برقراری اتصال از طریق چند شبکه **1**
* رفع اشکالات و بهبودها

**1**:

گزینه‌های جدید انعطاف بیشتری در پیکربندی راهبرد شبکه به شما می‌دهند.

[فیلدهای Dial](/configuration/shared/dial/#network_strategy)، [کنش قانون](/configuration/route/rule_action/#network_strategy) و [مسیریابی](/configuration/route/#default_network_strategy) را ببینید.

#### 1.11.0-alpha.14

* افزودن امکان برقراری اتصال از طریق چند شبکه **1**
* رفع اشکالات و بهبودها

**1**:

مشابه راهبرد Surge.

گزینه‌های جدید به شما امکان می‌دهند از طریق چند رابط شبکه متصل شوید، نوع خاصی از رابط را در اولویت قرار دهید یا فقط از همان نوع استفاده کنید و مهلت زمانی برای رفتن به سراغ رابط‌های دیگر تعیین کنید.

[فیلدهای Dial](/configuration/shared/dial/#network_strategy)، [کنش قانون](/configuration/route/rule_action/#network_strategy) و [مسیریابی](/configuration/route/#default_network_strategy) را ببینید.

#### 1.11.0-alpha.13

* رفع اشکالات و بهبودها

#### 1.11.0-alpha.12

* ادغام گزینه‌های مسیریابی در کنش‌های مسیریابی **1**
* افزودن موارد `network_type`، `network_is_expensive` و `network_is_constrainted` به قوانین **2**
* رفع اشکالات و بهبودها

**1**:

گزینه‌های مسیریابی در کنش‌های مسیریابی DNS دیگر منسوخ به شمار نمی‌روند. [کنش مسیریابی DNS](/configuration/dns/rule_action/) را ببینید.

همچنین اکنون می‌توانید `udp_disable_domain_unmapping` و `udp_connect` را در کنش مسیریابی نیز تنظیم کنید. [کنش مسیریابی](/configuration/route/rule_action/) را ببینید.

**2**:

در کلاینت‌های گرافیکی، موارد جدید قانون مسیریابی امکان تطبیق بر اساس نوع شبکه (وای‌فای، شبکهٔ تلفن همراه و غیره)، پرهزینه بودن شبکه و فعال بودن حالت مصرف کم داده را فراهم می‌کنند.

[قانون مسیریابی](/configuration/route/rule/)، [قانون مسیریابی DNS](/configuration/dns/rule/) و [قانون Headless](/configuration/rule-set/headless-rule/) را ببینید.

#### 1.11.0-alpha.9

* بهبود سازگاری TUN **1**
* رفع اشکالات و بهبودها

**1**:

وقتی پشتهٔ `gvisor` در TUN فعال است، حتی اگر مسیریابی درخواست را بپذیرد، در صورت شکست برقراری اتصال خروجی، باز هم نیازی به برقراری اتصال ورودی نیست و در پاسخ TCP RST ارسال می‌شود.

#### 1.11.0-alpha.7

* معرفی کنش‌های قانون **1**

**1**:

کنش‌های جدید قانون جایگزین فیلدهای قدیمی ورودی و فیلدهای ویژهٔ خروجی می‌شوند و می‌توان از آن‌ها برای پیش‌تطبیق **2** استفاده کرد.

[قانون](/configuration/route/rule/)، [کنش قانون](/configuration/route/rule_action/)، [قانون DNS](/configuration/dns/rule/) و [کنش قانون DNS](/configuration/dns/rule_action/) را ببینید.

برای مهاجرت، [مهاجرت از خروجی‌های ویژهٔ قدیمی به کنش‌های قانون](/migration/#مهاجرت-خروجیهای-ویژهٔ-قدیمی-به-کنشهای-قانون-migrate-legacy-special-outbounds-to-rule-actions)، [مهاجرت از فیلدهای قدیمی ورودی به کنش‌های قانون](/migration/#مهاجرت-فیلدهای-قدیمی-ورودی-به-کنشهای-قانون-migrate-legacy-inbound-fields-to-rule-actions) و [مهاجرت از گزینه‌های قدیمی مسیریابی DNS به کنش‌های قانون](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) را ببینید.

**2**:

مشابه پیش‌تطبیق در Surge.

به‌طور مشخص، کنش‌های جدید قانون برای بهبود سازگاری TUN امکان رد کردن اتصال‌ها را پیش از برقراری آن‌ها فراهم می‌کنند. برای این کار، در پاسخ به اتصال‌های TCP پیام TCP RST و در پاسخ به بسته‌های UDP پیام ICMP مبنی بر دسترس‌ناپذیر بودن پورت ارسال می‌شود.

[کنش قانون](/configuration/route/rule_action/) را ببینید.

#### 1.11.0-alpha.6

* به‌روزرسانی quic-go به نسخهٔ v0.48.1
* اصلاح تنظیم دروازهٔ شبکه برای TUN
* رفع اشکالات و بهبودها

#### 1.11.0-alpha.2

* افزودن هشدار هنگام استفاده از قابلیت‌های منسوخ
* رفع اشکالات و بهبودها

#### 1.11.0-alpha.1

* به‌روزرسانی quic-go به نسخهٔ v0.48.0
* رفع اشکالات و بهبودها

### 1.10.1

* رفع اشکالات و بهبودها

### 1.10.0

تغییرات مهم از نسخهٔ 1.9:

* معرفی تغییر مسیر خودکار **1**
* افزودن پشتیبانی از AdGuard DNS Filter **2**
* ادغام فیلدهای آدرس TUN **3**
* افزودن گزینه‌های سفارشی برای `auto-route` و `auto-redirect` **4**
* حذف پشتیبانی از go1.18 و go1.19 **5**
* افزودن پشتیبانی از ویرگول پس از آخرین عضو در پیکربندی JSON
* بهبود تشخیص‌دهنده‌های پروتکل **6**
* افزودن نوع جدید `inline` برای مجموعه قوانین **7**
* افزودن گزینه‌های کنترل دسترسی به Clash API **8**
* افزودن مورد `rule_set_ip_cidr_accept_empty` به قوانین فیلتر آدرس DNS **9**
* افزودن امکان بارگذاری مجدد خودکار مجموعه قوانین محلی
* به‌روزرسانی نحوهٔ استفاده از fsnotify **10**
* افزودن پشتیبانی از آدرس IP به دستور `rule-set match`
* افزودن دستور `rule-set decompile`
* افزودن مورد `process_path_regex` به قوانین
* به‌روزرسانی uTLS به نسخهٔ v1.6.7 **11**
* بهینه‌سازی مصرف حافظهٔ مجموعه‌های قوانین **12**

**1**:

قابلیت جدید تغییر مسیر خودکار به TUN امکان می‌دهد برای بهبود کارایی پروکسی، تغییر مسیر اتصال‌ها را به‌طور خودکار پیکربندی کند.

وقتی تغییر مسیر خودکار فعال باشد، گزینه‌های جدید مجموعهٔ آدرس‌های مسیریابی به شما امکان می‌دهند قوانین IP CIDR مقصد را از مجموعه قوانین مشخصی به‌طور خودکار در دیوار آتش اعمال کنید.

بسته به تنظیمات، ترافیک مقصدهای مشخص‌شده یا سایر مقصدها برای بهبود کارایی از مسیرهای sing-box عبور نمی‌کند (برای مثال، شتاب‌دهی سخت‌افزاری ترافیک مستقیم روی روتر حفظ می‌شود).

به [TUN](/configuration/inbound/tun) مراجعه کنید.

**2**:

قابلیت جدید به شما امکان می‌دهد بدون AdGuard Home از فهرست‌های AdGuard DNS Filter در sing-box استفاده کنید.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) را ببینید.

**3**:

[مهاجرت](/migration/#فیلدهای-آدرس-tun-ادغام-شدهاند-tun-address-fields-are-merged) را ببینید.

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)، [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)، [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) و [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) را ببینید.

**5**:

به دلیل دشواری‌های نگهداری، sing-box 1.10.0 برای کامپایل حداقل به Go 1.20 نیاز دارد.

**6**:

تشخیص‌دهنده‌های BitTorrent، DTLS، RDP و SSH اضافه شده‌اند.

تشخیص‌دهندهٔ QUIC اکنون می‌تواند نام سرور را به‌درستی از درخواست‌های Chromium استخراج کند و کلاینت‌های رایج QUIC از جمله Chromium، Safari، Firefox و quic-go (از جمله uquic با ظاهر Chrome) را شناسایی کند.

**7**:

نوع جدید inline برای [مجموعه قوانین](/configuration/rule-set/) که اکنون نوع پیش‌فرض نیز هست، به شما امکان می‌دهد قوانین Headless را مستقیماً و بدون ایجاد فایل مجموعه قوانین بنویسید.

**8**:

با گزینه‌های جدید کنترل دسترسی، می‌توانید به داشبوردهای Clash اجازه دهید در شبکهٔ محلی شما به Clash API دسترسی پیدا کنند. همچنین می‌توانید به‌جای اعطای دسترسی همگانی، وب‌سایت‌های مجاز به استفاده از API را به‌صورت دستی مشخص کنید.

[Clash API](/configuration/experimental/clash-api/) را ببینید.

**9**:

[قانون DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) را ببینید.

**10**:

اکنون sing-box از fsnotify به‌درستی استفاده می‌کند و اگر فایل هدف حذف شود یا با تغییر نام (مثلاً با `mv`) دوباره ایجاد شود، پایش آن را متوقف نمی‌کند.

این تغییر بر همهٔ گزینه‌های مسیر فایل که از بارگذاری مجدد پشتیبانی می‌کنند، از جمله `tls.certificate_path`، `tls.key_path`، `tls.ech.key_path` و `rule_set.path`، تأثیر می‌گذارد.

**11**:

برخی از اثرانگشت‌های قدیمی Chrome حذف شده‌اند و به‌جای آن‌ها از اثرانگشت chrome استفاده می‌شود. [utls](/configuration/shared/tls#utls) را ببینید.

**12**:

[قالب منبع](/configuration/rule-set/source-format/#version) را ببینید.

### 1.9.7

* رفع اشکالات و بهبودها

#### 1.10.0-beta.11

* به‌روزرسانی uTLS به نسخهٔ v1.6.7 **1**

**1**:

برخی از اثرانگشت‌های قدیمی Chrome حذف شده‌اند و به‌جای آن‌ها از اثرانگشت chrome استفاده می‌شود. [utls](/configuration/shared/tls#utls) را ببینید.

#### 1.10.0-beta.10

* افزودن مورد `process_path_regex` به قوانین
* رفع اشکالات و بهبودها

_نسخه‌های مستقل sing-box برای macOS (>=1.9.5/<1.10.0-beta.11) اکنون بدون نمایش خطا از کار می‌افتند. برای راه‌اندازی آن‌ها باید مجوز **دسترسی کامل به دیسک** (Full Disk Access) را به‌صورت دستی به افزونهٔ سیستمی بدهید. احتمالاً علت این مشکل تغییر سیاست امنیتی Apple است. در نسخه‌های آینده این موضوع را به کاربران یادآوری خواهیم کرد._

### 1.9.6

* رفع اشکالات و بهبودها

### 1.9.5

* به‌روزرسانی quic-go به نسخهٔ v0.47.0
* رفع مشکل تفکیک نشدن نام دامنه هنگام برقراری اتصال مستقیم
* رفع مشکل برنگرداندن خطا هنگام دریافت کش خالی DNS
* رفع مشکل ساخت با go1.23
* رفع اشکال تشخیص‌دهندهٔ جریان داده
* رفع تغییر مسیر نادرست در clash-api
* رفع نشت کانال رویدادهای WireGuard
* رفع مشکل نادیده گرفته شدن مهلت خواندن در اتصال‌های کش‌شده
* رفع مشکل انتخاب رابط قطع‌شده به‌عنوان رابط پیش‌فرض در Windows
* به‌روزرسانی شناسه‌های بسته (Bundle Identifier) در کلاینت‌های پلتفرم‌های Apple **1**

**1**:

[مهاجرت](/migration/#بهروزرسانی-bundle-identifier-در-کلاینتهای-سکوهای-apple-bundle-identifier-updates-in-apple-platform-clients) را ببینید.

همچنان در تلاشیم همهٔ برنامه‌های sing-box را به App Store بازگردانیم. انتظار می‌رود این کار ظرف یک هفته انجام شود (هم‌اکنون SFI در App Store و سایر برنامه‌ها در TestFlight در دسترس هستند).

#### 1.10.0-beta.8

* رفع اشکالات و بهبودها

_با کمک یکی از کاربران اینترنت در حال بازگرداندن برنامه‌های sing-box به App Store هستیم. انتظار می‌رود این کار ظرف یک ماه انجام شود (TestFlight هم‌اکنون در دسترس است)._

#### 1.10.0-beta.7

* به‌روزرسانی quic-go به نسخهٔ v0.47.0
* رفع اشکالات و بهبودها

#### 1.10.0-beta.6

* افزودن تشخیص‌دهندهٔ RDP
* رفع اشکالات و بهبودها

#### 1.10.0-beta.5

* افزودن پشتیبانی از PNA به [Clash API](/configuration/experimental/clash-api/)
* رفع اشکالات و بهبودها

#### 1.10.0-beta.3

* افزودن تشخیص‌دهندهٔ SSH
* رفع اشکالات و بهبودها

#### 1.10.0-beta.2

* ساخت با go1.23
* رفع اشکالات و بهبودها

### 1.9.4

* به‌روزرسانی quic-go به نسخهٔ v0.46.0
* به‌روزرسانی الگوریتم کنترل ازدحام BBR در Hysteria2
* فیلتر کردن ipv4hint و ipv6hint در رکوردهای HTTPS بر اساس راهبرد دامنه
* رفع مشکل از کار افتادن برنامه در Android هنگام استفاده از قوانین مربوط به فرایندها
* رفع مشکل پذیرفته شدن پرس‌وجوهای غیر IP توسط قوانین فیلتر آدرس
* رفع اشکال سرور UDP در ورودی‌های چندکاربرهٔ Shadowsocks AEAD
* اصلاح پروتکل‌های پیش‌فرض برای مذاکره در انتقال QUIC در V2Ray
* اصلاح مقدار پیش‌فرض انتهای بازه در گزینه‌های پیکربندی محدودهٔ پورت
* رفع مشکل بازنشانی لایه‌های انتقال V2Ray
* رفع خطای panic ناشی از تولید کلیدهای تکراری برای `domain_suffix` هنگام ایجاد مجموعه قوانین
* رفع نشت اتصال‌های UDP هنگام تشخیص پروتکل
* رفع اشکالات و بهبودها

_به‌دلیل مشکلات حساب توسعه‌دهندهٔ Apple ما، دانلود و به‌روزرسانی برنامه‌های sing-box در پلتفرم‌های Apple موقتاً امکان‌پذیر نیست. اگر شرکت یا سازمان شما مایل است برای بازگشت به App Store به ما کمک کند، لطفاً [با ما تماس بگیرید](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* به‌روزرسانی quic-go به نسخهٔ v0.46.0
* رفع اشکالات و بهبودها

#### 1.10.0-alpha.25

* افزودن پشتیبانی از AdGuard DNS Filter **1**

**1**:

قابلیت جدید به شما امکان می‌دهد بدون AdGuard Home از فهرست‌های AdGuard DNS Filter در sing-box استفاده کنید.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) را ببینید.

#### 1.10.0-alpha.23

* افزودن پشتیبانی از Chromium به تشخیص‌دهندهٔ QUIC
* افزودن امکان شناسایی نوع کلاینت به تشخیص‌دهندهٔ QUIC **1**
* رفع اشکالات و بهبودها

**1**:

تشخیص‌دهندهٔ QUIC اکنون می‌تواند نام سرور را به‌درستی از درخواست‌های Chromium استخراج کند و کلاینت‌های رایج QUIC از جمله Chromium، Safari، Firefox و quic-go (از جمله uquic با ظاهر Chrome) را شناسایی کند.

[تشخیص پروتکل](/configuration/route/sniff/) و [قانون مسیریابی](/configuration/route/rule/#client) را ببینید.

#### 1.10.0-alpha.22

* بهینه‌سازی مصرف حافظهٔ مجموعه‌های قوانین **1**
* رفع اشکالات و بهبودها

**1**:

[قالب منبع](/configuration/rule-set/source-format/#version) را ببینید.

#### 1.10.0-alpha.20

* افزودن تشخیص‌دهندهٔ DTLS
* رفع اشکالات و بهبودها

#### 1.10.0-alpha.19

* افزودن دستور `rule-set decompile`
* افزودن پشتیبانی از آدرس IP به دستور `rule-set match`
* رفع اشکالات و بهبودها

#### 1.10.0-alpha.18

* افزودن نوع جدید `inline` برای مجموعه قوانین **1**
* افزودن امکان بارگذاری مجدد خودکار مجموعه قوانین محلی
* به‌روزرسانی نحوهٔ استفاده از fsnotify **2**
* رفع اشکالات و بهبودها

**1**:

نوع جدید inline برای [مجموعه قوانین](/configuration/rule-set/) که اکنون نوع پیش‌فرض نیز هست، به شما امکان می‌دهد قوانین Headless را مستقیماً و بدون ایجاد فایل مجموعه قوانین بنویسید.

**2**:

اکنون sing-box از fsnotify به‌درستی استفاده می‌کند و اگر فایل هدف حذف شود یا با تغییر نام (مثلاً با `mv`) دوباره ایجاد شود، پایش آن را متوقف نمی‌کند.

این تغییر بر همهٔ گزینه‌های مسیر فایل که از بارگذاری مجدد پشتیبانی می‌کنند، از جمله `tls.certificate_path`، `tls.key_path`، `tls.ech.key_path` و `rule_set.path`، تأثیر می‌گذارد.

#### 1.10.0-alpha.17

* چند تغییر پراکنده و نامنظم **1**
* تغییر نام موارد `rule_set_ipcidr_match_source` در قوانین **2**
* افزودن مورد `rule_set_ip_cidr_accept_empty` به قوانین فیلتر آدرس DNS **3**
* به‌روزرسانی quic-go به نسخهٔ v0.45.1
* رفع اشکالات و بهبودها

**1**:

ممکن است بعضی چیزها درست کار نکنند. لطفاً هر مشکلی را که در این نسخه می‌بینید گزارش کنید.

**2**:

نام `rule_set_ipcidr_match_source` در قوانین مسیریابی و DNS به `rule_set_ip_cidr_match_source` تغییر یافته است و نام قدیمی در sing-box 1.11.0 حذف خواهد شد.

**3**:

[قانون DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) را ببینید.

#### 1.10.0-alpha.16

* افزودن گزینه‌های سفارشی برای `auto-route` و `auto-redirect` **1**
* رفع اشکالات و بهبودها

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index)، [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index)، [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) و [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) را ببینید.

#### 1.10.0-alpha.13

* ادغام فیلدهای آدرس TUN **1**
* افزودن پشتیبانی از مجموعهٔ آدرس‌های مسیریابی به تغییر مسیر خودکار **2**

**1**:

[مهاجرت](/migration/#فیلدهای-آدرس-tun-ادغام-شدهاند-tun-address-fields-are-merged) را ببینید.

**2**:

قابلیت جدید به شما امکان می‌دهد قوانین IP CIDR مقصد را از مجموعه‌های قوانین مشخص‌شده به‌طور خودکار در دیوار آتش اعمال کنید.

بسته به تنظیمات، ترافیک مقصدهای مشخص‌شده یا سایر مقصدها برای بهبود کارایی از مسیرهای sing-box عبور نمی‌کند (برای مثال، شتاب‌دهی سخت‌افزاری ترافیک مستقیم روی روتر حفظ می‌شود).

[route_address_set](/configuration/inbound/tun/#route_address_set) و [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) را ببینید.

#### 1.10.0-alpha.12

* رفع مشکل پیکربندی نادرست زنجیرهٔ forward در nftables هنگام تغییر مسیر خودکار
* رفع اشکالات و بهبودها

### 1.9.3

* رفع اشکالات و بهبودها

#### 1.10.0-alpha.10

* رفع اشکالات و بهبودها

### 1.9.2

* رفع اشکالات و بهبودها

#### 1.10.0-alpha.8

* حذف پشتیبانی از go1.18 و go1.19 **1**
* به‌روزرسانی quic-go به نسخهٔ v0.45.0
* به‌روزرسانی الگوریتم کنترل ازدحام BBR در Hysteria2
* رفع اشکالات و بهبودها

**1**:

به دلیل دشواری‌های نگهداری، sing-box 1.10.0 برای کامپایل حداقل به Go 1.20 نیاز دارد.

### 1.9.1

* رفع اشکالات و بهبودها

#### 1.10.0-alpha.7

* رفع اشکالات و بهبودها

#### 1.10.0-alpha.5

* بهبود تغییر مسیر خودکار **1**

**1**:

پشتیبانی از nftables و هدایت اجباری درخواست‌های DNS اضافه شده است.

ورودی‌های TUN با `auto_route` و `auto_redirect` اکنون روی روترها **بدون دخالت کاربر** همان‌طور که انتظار می‌رود کار می‌کنند.

#### 1.10.0-alpha.4

* رفع اشکال تغییر مسیر خودکار **1**
* بهبود مسیریابی خودکار در Linux **2**

**1**:

ورودی‌های TUN با `auto_route` و `auto_redirect` اکنون روی روترها همان‌طور که انتظار می‌رود کار می‌کنند.

**2**:

ورودی‌های TUN با `auto_route` و `strict_route` اکنون روی روترها و سرورها همان‌طور که انتظار می‌رود کار می‌کنند، اما نحوهٔ استفاده از [exclude_interface](/configuration/inbound/tun/#exclude_interface) باید به‌روزرسانی شود.

#### 1.10.0-alpha.2

* انتقال قابلیت تغییر مسیر خودکار به TUN **1**
* رفع اشکالات و بهبودها

**1**:

پشتیبانی از Linux اضافه شده است.

[Tun](/configuration/inbound/tun/#auto_redirect) را ببینید.

#### 1.10.0-alpha.1

* افزودن پشتیبانی از ویرگول پس از آخرین عضو در پیکربندی JSON
* افزودن تغییر مسیر خودکار ساده برای Android **1**
* افزودن تشخیص‌دهندهٔ BitTorrent **2**

**1**:

این قابلیت به شما امکان می‌دهد از ورودی redirect در کلاینت Android برنامهٔ sing-box استفاده کنید و تغییر مسیر ترافیک TCP روی IPv4 را از طریق su به‌طور خودکار پیکربندی می‌کند.

شاید این قابلیت از علائم برخی افراد مبتلا به اختلال وسواس فکری‌عملی (OCD) بکاهد که معتقدند استفاده از redirect در مقایسه با پروکسی HTTP سیستم به میزان چشمگیری در مصرف انرژی صرفه‌جویی می‌کند.

[Redirect](/configuration/inbound/redirect/) را ببینید.

**2**:

[تشخیص پروتکل](/configuration/route/sniff/) را ببینید.

### 1.9.0

* رفع اشکالات و بهبودها

تغییرات مهم از نسخهٔ 1.8:

* به‌روزرسانی رفتار `domain_suffix` **1**
* به‌روزرسانی قالب `process_path` در Windows **2**
* افزودن موارد فیلتر آدرس به قوانین DNS **3**
* افزودن پشتیبانی از گزینه‌های `client-subnet` در DNS **4**
* افزودن پشتیبانی از کش کردن پاسخ‌های ردشدهٔ DNS **5**
* افزودن گزینه‌های `bypass_domain` و `search_domain` برای پروکسی HTTP پلتفرم **6**
* افزودن مورد جاافتادهٔ `rule_set_ipcidr_match_source` به قوانین DNS **7**
* مدیریت رویدادهای مربوط به مصرف انرژی در Windows
* غیرفعال کردن همیشگی کش برای انتقال DNS از نوع fake-ip در صورت غیرفعال بودن `dns.independent_cache`
* بهبود نحوهٔ کوتاه کردن پاسخ‌های DNS
* به‌روزرسانی پروتکل Hysteria
* به‌روزرسانی quic-go به نسخهٔ v0.43.1
* به‌روزرسانی gVisor به نسخهٔ 20240422.0
* کاهش اثر حملات TunnelVision **8**

**1**:

[مهاجرت](/migration/#بهروزرسانی-رفتار-domain_suffix-domain_suffix-behavior-update) را ببینید.

**2**:

[مهاجرت](/migration/#بهروزرسانی-قالب-process_path-در-windows-process_path-format-update-on-windows) را ببینید.

**3**:

قابلیت جدید DNS به شما امکان می‌دهد با استفاده از **نشت DNS** وب‌سایت‌های چینی را با دقت بیشتری از پروکسی مستثنا کنید. در صورت استفاده از این روش، از DNS محلی رمزنگاری‌نشده استفاده نکنید.

[فیلدهای قدیمی فیلتر آدرس](/configuration/dns/rule#فیلدهای-فیلتر-نشانی-قدیمی-legacy-address-filter-fields) را ببینید.

[نمونهٔ پیکربندی کلاینت](/manual/proxy/client#دور-زدن-ترافیک-برای-کاربران-چینی-traffic-bypass-usage-for-chinese-users) به‌روزرسانی شد.

**4**:

[DNS](/configuration/dns)، [سرور DNS](/configuration/dns/server) و [قوانین DNS](/configuration/dns/rule) را ببینید.

از آنجا که با این قابلیت در سناریوی ذکرشده در `alpha.1` دیگر درخواست‌های DNS نشت نمی‌کنند، [نمونهٔ پیکربندی کلاینت](/manual/proxy/client#دور-زدن-ترافیک-برای-کاربران-چینی-traffic-bypass-usage-for-chinese-users) به‌روزرسانی شده است.

**5**:

قابلیت جدید به شما امکان می‌دهد نتایج بررسی [فیلدهای قدیمی فیلتر آدرس](/configuration/dns/rule/#فیلدهای-فیلتر-نشانی-قدیمی-legacy-address-filter-fields) را تا زمان انقضا در کش نگه دارید.

**6**:

ورودی [TUN](/configuration/inbound/tun) را ببینید.

**7**:

[قانون DNS](/configuration/dns/rule/) را ببینید.

**8**:

[TunnelVision](/manual/misc/tunnelvision) را ببینید.

#### 1.9.0-rc.22

* رفع اشکالات و بهبودها

#### 1.9.0-rc.20

* اولویت دادن به `*_route_address` در مسیریابی خودکار Linux
* رفع اشکال `*_route_address` در مسیریابی خودکار Darwin

#### 1.8.14

* رفع خطای panic در Hysteria2
* رفع اشکالات و بهبودها

#### 1.9.0-rc.18

* افزودن پشتیبانی از پیشوند سفارشی در گزینه‌های زیرشبکهٔ کلاینت EDNS0
* رفع مشکل از کار افتادن Hysteria2
* رفع مشکل خرابی داده‌های `store_rdrc`
* به‌روزرسانی quic-go به نسخهٔ v0.43.1
* رفع اشکالات و بهبودها

#### 1.9.0-rc.16

* کاهش اثر حملات TunnelVision **1**
* رفع اشکالات و بهبودها

**1**:

[TunnelVision](/manual/misc/tunnelvision) را ببینید.

#### 1.9.0-rc.15

* رفع اشکالات و بهبودها

#### 1.8.13

* رفع اشکال نگاشت fake-ip
* رفع اشکالات و بهبودها

#### 1.9.0-rc.14

* رفع اشکالات و بهبودها

#### 1.9.0-rc.13

* به‌روزرسانی پروتکل Hysteria
* به‌روزرسانی quic-go به نسخهٔ v0.43.0
* به‌روزرسانی gVisor به نسخهٔ 20240422.0
* رفع اشکالات و بهبودها

#### 1.8.12

* راه‌اندازی مخازن رسمی APT و DNF **1**
* اصلاح MTU بسته‌ها برای پروتکل‌های مبتنی بر QUIC
* رفع اشکالات و بهبودها

**1**:

این مخازن شامل نسخه‌های پایدار و بتا هستند. به <https://sing-box.sagernet.org/installation/package-manager/> مراجعه کنید.

#### 1.9.0-rc.11

* رفع اشکالات و بهبودها

#### 1.8.11

* رفع اشکالات و بهبودها

#### 1.8.10

* رفع اشکالات و بهبودها

#### 1.9.0-beta.17

* به‌روزرسانی `quic-go` به نسخهٔ v0.42.0
* رفع اشکالات و بهبودها

#### 1.9.0-beta.16

* رفع اشکالات و بهبودها

_Apple توزیع برنامهٔ ما از طریق TestFlight را موقتاً مسدود کرده است (احتمالاً به‌دلیل تعداد زیاد نسخه‌های بتا). در حال حاضر نمی‌توانید به برنامهٔ آزمایشی بپیوندید یا نسخهٔ بتای sing-box را نصب یا به‌روزرسانی کنید. لطفاً صبور باشید تا به موضوع رسیدگی شود._

#### 1.9.0-beta.14

* به‌روزرسانی gVisor به نسخهٔ 20240212.0-65-g71212d503
* رفع اشکالات و بهبودها

#### 1.8.9

* رفع اشکالات و بهبودها

#### 1.8.8

* رفع اشکالات و بهبودها

#### 1.9.0-beta.7

* رفع اشکالات و بهبودها

#### 1.9.0-beta.6

* رفع اشکال موارد فیلتر آدرس در قوانین DNS **1**
* رفع مشکل ارسال داده‌های نادرست در پاسخ‌های خروجی DNS
* رفع اشکالات و بهبودها

**1**:

اشکالی برطرف شد که در برخی شرایط باعث رد شدن اشتباه قانون فیلتر آدرس DNS می‌شد. اگر `store_rdrc` را برای ذخیرهٔ نتایج فعال کرده‌اید، بهتر است فایل کش را پاک کنید.

#### 1.8.7

* رفع اشکالات و بهبودها

#### 1.9.0-alpha.15

* رفع اشکالات و بهبودها

#### 1.9.0-alpha.14

* بهبود نحوهٔ کوتاه کردن پاسخ‌های DNS
* رفع اشکالات و بهبودها

#### 1.9.0-alpha.13

* رفع اشکالات و بهبودها

#### 1.8.6

* رفع اشکالات و بهبودها

#### 1.9.0-alpha.12

* مدیریت رویدادهای مربوط به مصرف انرژی در Windows
* غیرفعال کردن همیشگی کش برای انتقال DNS از نوع fake-ip در صورت غیرفعال بودن `dns.independent_cache`
* رفع اشکالات و بهبودها

#### 1.9.0-alpha.11

* افزودن مورد جاافتادهٔ `rule_set_ipcidr_match_source` به قوانین DNS **1**
* رفع اشکالات و بهبودها

**1**:

[قانون DNS](/configuration/dns/rule/) را ببینید.

#### 1.9.0-alpha.10

* افزودن گزینه‌های `bypass_domain` و `search_domain` برای پروکسی HTTP پلتفرم **1**
* رفع اشکالات و بهبودها

**1**:

ورودی [TUN](/configuration/inbound/tun) را ببینید.

#### 1.9.0-alpha.8

* افزودن پشتیبانی از کش کردن پاسخ‌های ردشدهٔ DNS **1**
* رفع اشکالات و بهبودها

**1**:

قابلیت جدید به شما امکان می‌دهد نتایج بررسی [فیلدهای قدیمی فیلتر آدرس](/configuration/dns/rule/#فیلدهای-فیلتر-نشانی-قدیمی-legacy-address-filter-fields) را تا زمان انقضا در کش نگه دارید.

#### 1.9.0-alpha.7

* به‌روزرسانی gVisor به نسخهٔ 20240206.0
* رفع اشکالات و بهبودها

#### 1.9.0-alpha.6

* رفع اشکالات و بهبودها

#### 1.9.0-alpha.3

* به‌روزرسانی `quic-go` به نسخهٔ v0.41.0
* رفع اشکالات و بهبودها

#### 1.9.0-alpha.2

* افزودن پشتیبانی از گزینه‌های `client-subnet` در DNS **1**
* رفع اشکالات و بهبودها

**1**:

[DNS](/configuration/dns)، [سرور DNS](/configuration/dns/server) و [قوانین DNS](/configuration/dns/rule) را ببینید.

از آنجا که با این قابلیت در سناریوی ذکرشده در `alpha.1` دیگر درخواست‌های DNS نشت نمی‌کنند، [نمونهٔ پیکربندی کلاینت](/manual/proxy/client#دور-زدن-ترافیک-برای-کاربران-چینی-traffic-bypass-usage-for-chinese-users) به‌روزرسانی شده است.

#### 1.9.0-alpha.1

* به‌روزرسانی رفتار `domain_suffix` **1**
* به‌روزرسانی قالب `process_path` در Windows **2**
* افزودن موارد فیلتر آدرس به قوانین DNS **3**

**1**:

[مهاجرت](/migration/#بهروزرسانی-رفتار-domain_suffix-domain_suffix-behavior-update) را ببینید.

**2**:

[مهاجرت](/migration/#بهروزرسانی-قالب-process_path-در-windows-process_path-format-update-on-windows) را ببینید.

**3**:

قابلیت جدید DNS به شما امکان می‌دهد با استفاده از **نشت DNS** وب‌سایت‌های چینی را با دقت بیشتری از پروکسی مستثنا کنید. در صورت استفاده از این روش، از DNS محلی رمزنگاری‌نشده استفاده نکنید.

[فیلدهای قدیمی فیلتر آدرس](/configuration/dns/rule#فیلدهای-فیلتر-نشانی-قدیمی-legacy-address-filter-fields) را ببینید.

[نمونهٔ پیکربندی کلاینت](/manual/proxy/client#دور-زدن-ترافیک-برای-کاربران-چینی-traffic-bypass-usage-for-chinese-users) به‌روزرسانی شد.

#### 1.8.5

* رفع اشکالات و بهبودها

#### 1.8.4

* رفع اشکالات و بهبودها

#### 1.8.2

* رفع اشکالات و بهبودها

#### 1.8.1

* رفع اشکالات و بهبودها

### 1.8.0

* رفع اشکالات و بهبودها

تغییرات مهم از نسخهٔ 1.7:

* انتقال تنظیمات فایل کش از Clash API به گزینه‌های مستقل **1**
* معرفی [مجموعه قوانین](/configuration/rule-set/) **2**
* افزودن دستورهای `sing-box geoip`، `sing-box geosite` و `sing-box rule-set` **3**
* امکان استفاده از قوانین منطقی تودرتو **4**
* مستقل شدن قوانین `source_ip_is_private` و `ip_is_private` **5**
* افزودن اطلاعات زمینه‌ای به پیام خطای رمزگشایی JSON **6**
* رد کردن پرس‌وجوهای داخلی fake-ip **7**
* افزودن پشتیبانی از GSO برای TUN و رابط سیستمی WireGuard **8**
* افزودن `idle_timeout` به خروجی URLTest **9**
* افزودن قابلیت سادهٔ تشخیص حلقهٔ بازگشت
* بهینه‌سازی مصرف حافظهٔ اتصال‌های بیکار
* به‌روزرسانی uTLS به نسخهٔ 1.5.4 **10**
* به‌روزرسانی وابستگی‌ها **11**

**1**:

[فایل کش](/configuration/experimental/cache-file/) و [مهاجرت](/migration/#مهاجرت-فایل-کش-از-clash-api-به-گزینههای-مستقل-migrate-cache-file-from-clash-api-to-independent-options) را ببینید.

**2**:

مجموعه قوانین (rule-set) مجموعه‌ای مستقل از قوانین است که می‌توان آن را برای بهبود کارایی به قالب باینری کامپایل کرد. در مقایسه با منابع قدیمی GeoIP و Geosite، مجموعه قوانین می‌تواند انواع بیشتری از قوانین را در بر بگیرد، سریع‌تر بارگذاری می‌شود، حافظهٔ کمتری مصرف می‌کند و امکان به‌روزرسانی خودکار دارد.

[مسیریابی#rule_set](/configuration/route/#rule_set)، [قانون مسیریابی](/configuration/route/rule/)، [قانون DNS](/configuration/dns/rule/)، [مجموعه قوانین](/configuration/rule-set/)، [قالب منبع](/configuration/rule-set/source-format/) و [قانون Headless](/configuration/rule-set/headless-rule/) را ببینید.

برای مهاجرت منابع GEO، [مهاجرت از GeoIP به مجموعه‌های قوانین](/migration/#مهاجرت-geoip-به-مجموعهقوانین-migrate-geoip-to-rule-sets) و [مهاجرت از Geosite به مجموعه‌های قوانین](/migration/#مهاجرت-geosite-به-مجموعهقوانین-migrate-geosite-to-rule-sets) را ببینید.

**3**:

دستورهای جدید برای مدیریت منابع GeoIP، Geosite و مجموعه‌های قوانین به کار می‌روند و به شما کمک می‌کنند منابع GEO را به مجموعه‌های قوانین منتقل کنید.

**4**:

در قوانین مسیریابی، قوانین DNS و قانون جدید Headless اکنون می‌توان قوانین منطقی را درون قوانین منطقی دیگر قرار داد.

**5**:

کشوری به نام `private` هرگز در GeoIP وجود نداشت و این مورد در واقع در خود V2Ray پیاده‌سازی شده بود. با منسوخ شدن GeoIP، این قانون را مستقل کردیم. [مهاجرت](/migration/#مهاجرت-geoip-به-مجموعهقوانین-migrate-geoip-to-rule-sets) را ببینید.

**6**:

پیام‌های خطای تجزیهٔ JSON اکنون مسیر کلید فعلی را نیز نشان می‌دهند. این تغییر تنها در صورت کامپایل با Go 1.21 یا بالاتر اعمال می‌شود.

**7**:

اکنون همهٔ پرس‌وجوهای داخلی DNS از قوانین DNS که `server` آن‌ها از نوع `fakeip` است صرف‌نظر می‌کنند و سرور پیش‌فرض DNS دیگر نمی‌تواند از نوع `fakeip` باشد.

این تغییر با هدف جلوگیری از کاربردهای نادرست انجام شده است و در عمل نیازی به اقدام خاصی ندارد.

**8**:

ورودی [TUN](/configuration/inbound/tun/) و خروجی [WireGuard](/configuration/outbound/wireguard/) را ببینید.

**9**:

وقتی URLTest برای مدت معینی بیکار بماند، آزمون زمان‌بندی‌شدهٔ تأخیر موقتاً متوقف می‌شود.

**10**:

چند [اثرانگشت](/configuration/shared/tls#utls) جدید اضافه شده است. همچنین از این نسخه به بعد، uTLS دست‌کم به Go 1.20 نیاز دارد.

**11**:

به‌روزرسانی `cloudflare-tls`، `gomobile`، `smux`، `tfo-go` و `wireguard-go` به آخرین نسخه، `quic-go` به نسخهٔ `0.40.1` و `gvisor` به نسخهٔ `20231204.0`

#### 1.8.0-rc.11

* رفع اشکالات و بهبودها

#### 1.7.8

* رفع اشکالات و بهبودها

#### 1.8.0-rc.10

* رفع اشکالات و بهبودها

#### 1.7.7

* اصلاح نحوهٔ اعتبارسنجی `path` در لایهٔ انتقال V2Ray **1**
* رفع اشکالات و بهبودها

**1**:

[لایهٔ انتقال V2Ray](/configuration/shared/v2ray-transport/) را ببینید.

#### 1.8.0-rc.7

* رفع اشکالات و بهبودها

#### 1.8.0-rc.3

* اصلاح نحوهٔ اعتبارسنجی `path` در لایهٔ انتقال V2Ray **1**
* رفع اشکالات و بهبودها

**1**:

[لایهٔ انتقال V2Ray](/configuration/shared/v2ray-transport/) را ببینید.

#### 1.7.6

* رفع اشکالات و بهبودها

#### 1.8.0-rc.1

* رفع اشکالات و بهبودها

#### 1.8.0-beta.9

* افزودن قابلیت سادهٔ تشخیص حلقهٔ بازگشت
* رفع اشکالات و بهبودها

#### 1.7.5

* رفع اشکالات و بهبودها

#### 1.8.0-alpha.17

* افزودن پشتیبانی از GSO برای TUN و رابط سیستمی WireGuard **1**
* به‌روزرسانی uTLS به نسخهٔ 1.5.4 **2**
* به‌روزرسانی وابستگی‌ها **3**
* رفع اشکالات و بهبودها

**1**:

ورودی [TUN](/configuration/inbound/tun/) و خروجی [WireGuard](/configuration/outbound/wireguard/) را ببینید.

**2**:

چند [اثرانگشت](/configuration/shared/tls#utls) جدید اضافه شده است. همچنین از این نسخه به بعد، uTLS دست‌کم به Go 1.20 نیاز دارد.

**3**:

به‌روزرسانی `cloudflare-tls`، `gomobile`، `smux`، `tfo-go` و `wireguard-go` به آخرین نسخه و `gvisor` به نسخهٔ `20231204.0`

ممکن است بعضی چیزها از کار بیفتند. موفق باشید!

#### 1.7.4

* رفع اشکالات و بهبودها

_به‌دلیل طولانی شدن زمان انتظار، انتشار این نسخه را بیش از این به تأیید App Store اپل موکول نمی‌کنیم. در نتیجه به‌روزرسانی پلتفرم‌های Apple با تأخیر انجام خواهد شد._

#### 1.8.0-alpha.16

* رفع اشکالات و بهبودها

#### 1.8.0-alpha.15

* چند تغییر پراکنده و نامنظم **1**
* رفع اشکالات و بهبودها

**1**:

این تغییر برای بهینه‌سازی مصرف حافظهٔ اتصال‌های بیکار طراحی شده است و ممکن است روی پروتکل‌های زیر اثر بگذارد.

| پروتکل | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| سرور پروکسی HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| مالتی‌پلکس | ✗ | ✓ |
| TLS ساده (Trojan/VLESS بدون زیرپروتکل‌های اضافی) | ✓ | /                |
| سایر پروتکل‌ها | ✗ | ✗ |

در عین حال، ممکن است هر یک از قابلیت‌های موجود از کار افتاده باشد. لطفاً هر مشکلی را که در این نسخه می‌بینید گزارش کنید.

#### 1.8.0-alpha.13

* رفع اشکالات و بهبودها

#### 1.8.0-alpha.10

* افزودن `idle_timeout` به خروجی URLTest **1**
* رفع اشکالات و بهبودها

**1**:

وقتی URLTest برای مدت معینی بیکار بماند، آزمون زمان‌بندی‌شدهٔ تأخیر موقتاً متوقف می‌شود.

#### 1.7.2

* رفع اشکالات و بهبودها

#### 1.8.0-alpha.8

* افزودن اطلاعات زمینه‌ای به پیام خطای رمزگشایی JSON **1**
* رد کردن پرس‌وجوهای داخلی fake-ip **2**
* رفع اشکالات و بهبودها

**1**:

پیام‌های خطای تجزیهٔ JSON اکنون مسیر کلید فعلی را نیز نشان می‌دهند. این تغییر تنها در صورت کامپایل با Go 1.21 یا بالاتر اعمال می‌شود.

**2**:

اکنون همهٔ پرس‌وجوهای داخلی DNS از قوانین DNS که `server` آن‌ها از نوع `fakeip` است صرف‌نظر می‌کنند و سرور پیش‌فرض DNS دیگر نمی‌تواند از نوع `fakeip` باشد.

این تغییر با هدف جلوگیری از کاربردهای نادرست انجام شده است و در عمل نیازی به اقدام خاصی ندارد.

#### 1.8.0-alpha.7

* رفع اشکالات و بهبودها

#### 1.7.1

* رفع اشکالات و بهبودها

#### 1.8.0-alpha.6

* اصلاح منطق تطبیق مجموعه قوانین **1**
* رفع اشکالات و بهبودها

**1**:

اکنون می‌توان از نظر منطقی قوانین موجود در فیلد `rule_set` را بخشی از قانونی در نظر گرفت که به مجموعه‌های قوانین ارجاع می‌دهد. دیگر لازم نیست این قوانین همواره بر اساس منطق AND با یکدیگر ترکیب شوند.

#### 1.8.0-alpha.5

* مقداردهی اولیهٔ موازی مجموعه‌های قوانین
* مستقل شدن قوانین `source_ip_is_private` و `ip_is_private` **1**

**1**:

کشوری به نام `private` هرگز در GeoIP وجود نداشت و این مورد در واقع در خود V2Ray پیاده‌سازی شده بود. با منسوخ شدن GeoIP، این قانون را مستقل کردیم. [مهاجرت](/migration/#مهاجرت-geoip-به-مجموعهقوانین-migrate-geoip-to-rule-sets) را ببینید.

#### 1.8.0-alpha.1

* انتقال تنظیمات فایل کش از Clash API به گزینه‌های مستقل **1**
* معرفی [مجموعه قوانین](/configuration/rule-set/) **2**
* افزودن دستورهای `sing-box geoip`، `sing-box geosite` و `sing-box rule-set` **3**
* امکان استفاده از قوانین منطقی تودرتو **4**

**1**:

[فایل کش](/configuration/experimental/cache-file/) و [مهاجرت](/migration/#مهاجرت-فایل-کش-از-clash-api-به-گزینههای-مستقل-migrate-cache-file-from-clash-api-to-independent-options) را ببینید.

**2**:

مجموعه قوانین (rule-set) مجموعه‌ای مستقل از قوانین است که می‌توان آن را برای بهبود کارایی به قالب باینری کامپایل کرد. در مقایسه با منابع قدیمی GeoIP و Geosite، مجموعه قوانین می‌تواند انواع بیشتری از قوانین را در بر بگیرد، سریع‌تر بارگذاری می‌شود، حافظهٔ کمتری مصرف می‌کند و امکان به‌روزرسانی خودکار دارد.

[مسیریابی#rule_set](/configuration/route/#rule_set)، [قانون مسیریابی](/configuration/route/rule/)، [قانون DNS](/configuration/dns/rule/)، [مجموعه قوانین](/configuration/rule-set/)، [قالب منبع](/configuration/rule-set/source-format/) و [قانون Headless](/configuration/rule-set/headless-rule/) را ببینید.

برای مهاجرت منابع GEO، [مهاجرت از GeoIP به مجموعه‌های قوانین](/migration/#مهاجرت-geoip-به-مجموعهقوانین-migrate-geoip-to-rule-sets) و [مهاجرت از Geosite به مجموعه‌های قوانین](/migration/#مهاجرت-geosite-به-مجموعهقوانین-migrate-geosite-to-rule-sets) را ببینید.

**3**:

دستورهای جدید برای مدیریت منابع GeoIP، Geosite و مجموعه‌های قوانین به کار می‌روند و به شما کمک می‌کنند منابع GEO را به مجموعه‌های قوانین منتقل کنید.

**4**:

در قوانین مسیریابی، قوانین DNS و قانون جدید Headless اکنون می‌توان قوانین منطقی را درون قوانین منطقی دیگر قرار داد.

### 1.7.0

* رفع اشکالات و بهبودها

تغییرات مهم از نسخهٔ 1.6:

* افزودن [پشتیبانی از مستثنا کردن مسیرها](/configuration/inbound/tun/) برای ورودی TUN
* افزودن `udp_disable_domain_unmapping` به [گزینه‌های Listen ورودی](/configuration/shared/listen/) **1**
* افزودن پشتیبانی از [لایهٔ انتقال HTTPUpgrade در V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* انتقال سرور مالتی‌پلکس و UoT به ورودی **3**
* افزودن پشتیبانی از TCP Brutal برای مالتی‌پلکس **4**
* افزودن قوانین `wifi_ssid` و `wifi_bssid` به مسیریابی و DNS **5**
* به‌روزرسانی quic-go به نسخهٔ v0.40.0
* به‌روزرسانی gVisor به نسخهٔ 20231113.0

**1**:

با فعال کردن این گزینه، برای درخواست‌های پروکسی UDP که مقصدشان نام دامنه است، در پاسخ به‌جای دامنهٔ نگاشت‌شده، آدرس اصلی بسته فرستاده می‌شود.

این گزینه برای سازگاری با کلاینت‌هایی مانند Surge به کار می‌رود که از دریافت بسته‌های UDP با آدرس دامنه پشتیبانی نمی‌کنند.

**2**:

در V2Ray 5.10.0 معرفی شد.

لایهٔ انتقال جدید HTTPUpgrade از WebSocket کارایی بهتری دارد و برای سوءاستفاده از CDN مناسب‌تر است.

**3**:

از نسخهٔ 1.7.0 به بعد، پشتیبانی از مالتی‌پلکس دیگر به‌طور پیش‌فرض فعال نیست و باید آن را صریحاً در گزینه‌های ورودی فعال کنید.

**4**

پیاده‌سازی الگوریتم کنترل ازدحام Brutal متعلق به Hysteria در TCP. نصب یک ماژول هسته روی سرور Linux ضروری است. برای جزئیات، [TCP Brutal](/configuration/shared/tcp-brutal/) را ببینید.

**5**:

فقط در کلاینت‌های گرافیکی Android و پلتفرم‌های Apple پشتیبانی می‌شود.

#### 1.7.0-rc.3

* رفع اشکالات و بهبودها

#### 1.6.7

* macOS: افزودن دکمه‌ای برای حذف SystemExtension در کلاینت گرافیکی مستقل
* رفع مشکل نبود اطلاعات زمینه‌ای کاربر UDP در ورودی‌های TUIC و Hysteria2
* رفع اشکالات و بهبودها

#### 1.7.0-rc.2

* رفع مشکل نبود اطلاعات زمینه‌ای کاربر UDP در ورودی‌های TUIC و Hysteria2
* macOS: افزودن دکمه‌ای برای حذف SystemExtension در کلاینت گرافیکی مستقل

#### 1.6.6

* رفع اشکالات و بهبودها

#### 1.7.0-rc.1

* رفع اشکالات و بهبودها

#### 1.7.0-beta.5

* به‌روزرسانی gVisor به نسخهٔ 20231113.0
* رفع اشکالات و بهبودها

#### 1.7.0-beta.4

* افزودن قوانین `wifi_ssid` و `wifi_bssid` به مسیریابی و DNS **1**
* رفع اشکالات و بهبودها

**1**:

فقط در کلاینت‌های گرافیکی Android و پلتفرم‌های Apple پشتیبانی می‌شود.

#### 1.7.0-beta.3

* رفع مشکل بازنشانی نادرست TTL با مقدار صفر
* رفع اشکالات و بهبودها

#### 1.6.5

* رفع مشکل از کار افتادن برنامه در صورت شکست احراز هویت ورودی TUIC
* رفع اشکالات و بهبودها

#### 1.7.0-beta.2

* رفع مشکل از کار افتادن برنامه در صورت شکست احراز هویت ورودی TUIC
* به‌روزرسانی quic-go به نسخهٔ v0.40.0
* رفع اشکالات و بهبودها

#### 1.6.4

* رفع اشکالات و بهبودها

#### 1.7.0-beta.1

* رفع اشکالات و بهبودها

#### 1.6.3

* iOS/Android: رفع اشکال به‌روزرسانی خودکار پروفایل
* رفع اشکالات و بهبودها

#### 1.7.0-alpha.11

* iOS/Android: رفع اشکال به‌روزرسانی خودکار پروفایل
* رفع اشکالات و بهبودها

#### 1.7.0-alpha.10

* رفع مشکل کار نکردن tcp-brutal با TLS
* رفع مشکل بسته نشدن کلاینت Android در برخی موارد
* رفع اشکالات و بهبودها

#### 1.6.2

* رفع اشکالات و بهبودها

#### 1.6.1

* [کلاینت Android](/clients/android/) ما اکنون در فروشگاه Google Play در دسترس است ▶️
* رفع اشکالات و بهبودها

#### 1.7.0-alpha.6

* رفع اشکالات و بهبودها

#### 1.7.0-alpha.4

* انتقال سرور مالتی‌پلکس و UoT به ورودی **1**
* افزودن پشتیبانی از TCP Brutal برای مالتی‌پلکس **2**

**1**:

از نسخهٔ 1.7.0 به بعد، پشتیبانی از مالتی‌پلکس دیگر به‌طور پیش‌فرض فعال نیست و باید آن را صریحاً در گزینه‌های ورودی فعال کنید.

**2**

پیاده‌سازی الگوریتم کنترل ازدحام Brutal متعلق به Hysteria در TCP. نصب یک ماژول هسته روی سرور Linux ضروری است. برای جزئیات، [TCP Brutal](/configuration/shared/tcp-brutal/) را ببینید.

#### 1.7.0-alpha.3

* افزودن پشتیبانی از [لایهٔ انتقال HTTPUpgrade در V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* رفع اشکالات و بهبودها

**1**:

در V2Ray 5.10.0 معرفی شد.

لایهٔ انتقال جدید HTTPUpgrade از WebSocket کارایی بهتری دارد و برای سوءاستفاده از CDN مناسب‌تر است.

### 1.6.0

* رفع اشکالات و بهبودها

تغییرات مهم از نسخهٔ 1.5:

* [کلاینت Apple tvOS](/clients/apple/) ما اکنون در App Store در دسترس است 🍎
* به‌روزرسانی کنترل ازدحام BBR در TUIC و Hysteria2 **1**
* به‌روزرسانی کنترل ازدحام Brutal در Hysteria2
* افزودن گزینهٔ `brutal_debug` به Hysteria2
* به‌روزرسانی پروتکل قدیمی Hysteria **2**
* افزودن دستور تولید جفت‌کلید برای گواهی خودامضای TLS
* حذف [قابلیت‌های منسوخ‌شده](/deprecated/) طبق توافق

**1**:

هیچ‌یک از پیاده‌سازی‌های موجود کنترل ازدحام BBR به زبان Go بازبینی نشده‌اند و آزمون واحد هم ندارند. هدف این به‌روزرسانی رفع اشکالات ارسال چندباره در پیاده‌سازی قدیمی است و ممکن است مشکلات تازه‌ای ایجاد کند.

**2**

بر اساس گفت‌وگو با نویسندهٔ اصلی، الگوریتم کنترل ازدحام Brutal و پارامترهای QUIC در پروتکل قدیمی (Hysteria 1) به‌روزرسانی شدند تا با Hysteria 2 یکسان باشند.

#### 1.7.0-alpha.2

* رفع اشکالاتی که در 1.7.0-alpha.1 پدید آمدند

#### 1.7.0-alpha.1

* افزودن [پشتیبانی از مستثنا کردن مسیرها](/configuration/inbound/tun/) برای ورودی TUN
* افزودن `udp_disable_domain_unmapping` به [گزینه‌های Listen ورودی](/configuration/shared/listen/) **1**
* رفع اشکالات و بهبودها

**1**:

با فعال کردن این گزینه، برای درخواست‌های پروکسی UDP که مقصدشان نام دامنه است، در پاسخ به‌جای دامنهٔ نگاشت‌شده، آدرس اصلی بسته فرستاده می‌شود.

این گزینه برای سازگاری با کلاینت‌هایی مانند Surge به کار می‌رود که از دریافت بسته‌های UDP با آدرس دامنه پشتیبانی نمی‌کنند.

#### 1.5.5

* رفع اشکال `auto_route` برای IPv6 در Linux **1**
* افزودن نسخه‌های سازگار با نگارش‌های قدیمی Windows و macOS **2**
* رفع اشکالات و بهبودها

**1**:

اکنون وقتی `auto_route` فعال و `strict_route` غیرفعال باشد، دستگاه از طریق آدرس‌های خارجی IPv6 قابل دسترسی است.

**2**:

این نسخه‌ها با Go 1.20 ساخته شده‌اند که آخرین نسخهٔ قابل اجرا روی Windows 7، Windows 8، Windows Server 2008، Windows Server 2012، macOS 10.13 High Sierra و macOS 10.14 Mojave است.

#### 1.6.0-rc.4

* رفع اشکالات و بهبودها

#### 1.6.0-rc.1

* افزودن نسخه‌های سازگار با نگارش‌های قدیمی Windows و macOS **1**
* رفع اشکالات و بهبودها

**1**:

این نسخه‌ها با Go 1.20 ساخته شده‌اند که آخرین نسخهٔ قابل اجرا روی Windows 7، Windows 8، Windows Server 2008، Windows Server 2012، macOS 10.13 High Sierra و macOS 10.14 Mojave است.

#### 1.6.0-beta.4

* رفع اشکال `auto_route` برای IPv6 در Linux **1**
* رفع اشکالات و بهبودها

**1**:

اکنون وقتی `auto_route` فعال و `strict_route` غیرفعال باشد، دستگاه از طریق آدرس‌های خارجی IPv6 قابل دسترسی است.

#### 1.5.4

* رفع مشکل از کار افتادن کش Clash در دستگاه‌های arm32
* رفع اشکالات و بهبودها

#### 1.6.0-beta.3

* به‌روزرسانی پروتکل قدیمی Hysteria **1**
* رفع اشکالات و بهبودها

**1**

بر اساس گفت‌وگو با نویسندهٔ اصلی، الگوریتم کنترل ازدحام Brutal و پارامترهای QUIC در پروتکل قدیمی (Hysteria 1) به‌روزرسانی شدند تا با Hysteria 2 یکسان باشند.

#### 1.6.0-beta.2

* افزودن دستور تولید جفت‌کلید برای گواهی خودامضای TLS
* به‌روزرسانی کنترل ازدحام Brutal در Hysteria2
* رفع مشکل از کار افتادن کش Clash در دستگاه‌های arm32
* به‌روزرسانی golang.org/x/net به نسخهٔ v0.17.0
* رفع اشکالات و بهبودها

#### 1.6.0-beta.3

* به‌روزرسانی پروتکل قدیمی Hysteria **1**
* رفع اشکالات و بهبودها

**1**

بر اساس گفت‌وگو با نویسندهٔ اصلی، الگوریتم کنترل ازدحام Brutal و پارامترهای QUIC در پروتکل قدیمی (Hysteria 1) به‌روزرسانی شدند تا با Hysteria 2 یکسان باشند.

#### 1.6.0-beta.2

* افزودن دستور تولید جفت‌کلید برای گواهی خودامضای TLS
* به‌روزرسانی کنترل ازدحام Brutal در Hysteria2
* رفع مشکل از کار افتادن کش Clash در دستگاه‌های arm32
* به‌روزرسانی golang.org/x/net به نسخهٔ v0.17.0
* رفع اشکالات و بهبودها

#### 1.5.3

* رفع مشکل سازگاری با Android 14
* رفع اشکالات و بهبودها

#### 1.6.0-beta.1

* رفع اشکالات و بهبودها

#### 1.6.0-alpha.5

* رفع مشکل سازگاری با Android 14
* به‌روزرسانی کنترل ازدحام BBR در TUIC و Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

هیچ‌یک از پیاده‌سازی‌های موجود کنترل ازدحام BBR به زبان Go بازبینی نشده‌اند و آزمون واحد هم ندارند. هدف این به‌روزرسانی رفع نشت حافظه در پیاده‌سازی جدیدی است که در 1.6.0-alpha.1 معرفی شد و ممکن است مشکلات تازه‌ای ایجاد کند.

#### 1.6.0-alpha.4

* افزودن گزینهٔ `brutal_debug` به Hysteria2
* رفع اشکالات و بهبودها

#### 1.5.2

* [کلاینت Apple tvOS](/clients/apple/) ما اکنون در App Store در دسترس است 🍎
* رفع اشکالات و بهبودها

#### 1.6.0-alpha.3

* رفع اشکالات و بهبودها

#### 1.6.0-alpha.2

* رفع اشکالات و بهبودها

#### 1.5.1

* رفع اشکالات و بهبودها

#### 1.6.0-alpha.1

* به‌روزرسانی کنترل ازدحام BBR در TUIC و Hysteria2 **1**
* به‌روزرسانی quic-go به نسخهٔ v0.39.0
* به‌روزرسانی gVisor به نسخهٔ 20230814.0
* حذف [قابلیت‌های منسوخ‌شده](/deprecated/) طبق توافق
* رفع اشکالات و بهبودها

**1**:

هیچ‌یک از پیاده‌سازی‌های موجود کنترل ازدحام BBR به زبان Go بازبینی نشده‌اند و آزمون واحد هم ندارند. هدف این به‌روزرسانی رفع اشکالات ارسال چندباره در پیاده‌سازی قدیمی است و ممکن است مشکلات تازه‌ای ایجاد کند.

### 1.5.0

* رفع اشکالات و بهبودها

تغییرات مهم از نسخهٔ 1.4:

* افزودن پشتیبانی از [سرور ECH](/configuration/shared/tls/) در TLS
* بهبود پیکربندی کلاینت TLS ECH
* افزودن مولد جفت‌کلید ECH برای TLS **1**
* افزودن پشتیبانی از TLS ECH برای پروتکل‌های مبتنی بر QUIC **2**
* افزودن پشتیبانی از KDE برای گزینهٔ `set_system_proxy` در ورودی HTTP
* افزودن پشتیبانی از پروتکل Hysteria2 **3**
* افزودن گزینهٔ `interrupt_exist_connections` به خروجی‌های `Selector` و `URLTest` **4**
* افزودن پشتیبانی از چالش DNS01 به صادرکنندهٔ گواهی TLS مبتنی بر ACME **5**
* افزودن دستور `merge` **6**
* علامت‌گذاری [قابلیت‌های منسوخ](/deprecated/)

**1**:

دستور `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

همهٔ ورودی‌ها و خروجی‌ها، از جمله `Naiveproxy`، `Hysteria[/2]`، `TUIC` و `V2ray QUIC transport`، پشتیبانی می‌شوند.

**3**:

[ورودی Hysteria2](/configuration/inbound/hysteria2/) و [خروجی Hysteria2](/configuration/outbound/hysteria2/) را ببینید.

برای توضیحات پروتکل به [https://v2.hysteria.network](https://v2.hysteria.network) مراجعه کنید.

**4**:

قطع اتصال‌های موجود هنگام تغییر خروجی انتخاب‌شده

این تنظیم فقط بر اتصال‌های ورودی تأثیر دارد. اتصال‌های داخلی همیشه قطع می‌شوند.

**5**:

فقط `Alibaba Cloud DNS` و `Cloudflare` پشتیبانی می‌شوند. [فیلدهای ACME](/configuration/shared/tls#فیلدهای-acme-acme-fields) و [فیلدهای چالش DNS01](/configuration/shared/dns01_challenge/) را ببینید.

**6**:

این دستور همچنین منابعی مانند گواهی‌های TLS یا کلیدهای خصوصی SSH را که مسیرشان در فایل پیکربندی آمده است می‌خواند و محتوای آن‌ها را مستقیماً به‌جای مسیر در پیکربندی قرار می‌دهد.

#### 1.5.0-rc.6

* رفع اشکالات و بهبودها

#### 1.4.6

* رفع اشکالات و بهبودها

#### 1.5.0-rc.5

* رفع آسیب‌پذیری ناشی از احراز هویت نادرست در ورودی SOCKS5
* رفع اشکالات و بهبودها

**اطلاعیهٔ امنیتی**

این به‌روزرسانی آسیب‌پذیری ناشی از احراز هویت نادرست در ورودی SOCKS در sing-box را برطرف می‌کند. این آسیب‌پذیری به مهاجم امکان می‌دهد با ساخت درخواست‌های ویژه، احراز هویت کاربر را دور بزند. به همهٔ کاربرانی که سرورهای SOCKS با احراز هویت کاربر را در محیطی ناامن در دسترس قرار داده‌اند توصیه می‌شود فوراً به‌روزرسانی کنند.

#### 1.4.5

* رفع آسیب‌پذیری ناشی از احراز هویت نادرست در ورودی SOCKS5
* رفع اشکالات و بهبودها

**اطلاعیهٔ امنیتی**

این به‌روزرسانی آسیب‌پذیری ناشی از احراز هویت نادرست در ورودی SOCKS در sing-box را برطرف می‌کند. این آسیب‌پذیری به مهاجم امکان می‌دهد با ساخت درخواست‌های ویژه، احراز هویت کاربر را دور بزند. به همهٔ کاربرانی که سرورهای SOCKS با احراز هویت کاربر را در محیطی ناامن در دسترس قرار داده‌اند توصیه می‌شود فوراً به‌روزرسانی کنند.

#### 1.5.0-rc.3

* رفع اشکالات و بهبودها

#### 1.5.0-beta.12

* افزودن دستور `merge` **1**
* رفع اشکالات و بهبودها

**1**:

این دستور همچنین منابعی مانند گواهی‌های TLS یا کلیدهای خصوصی SSH را که مسیرشان در فایل پیکربندی آمده است می‌خواند و محتوای آن‌ها را مستقیماً به‌جای مسیر در پیکربندی قرار می‌دهد.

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

* افزودن پشتیبانی از چالش DNS01 به صادرکنندهٔ گواهی TLS مبتنی بر ACME **1**
* رفع اشکالات و بهبودها

**1**:

فقط `Alibaba Cloud DNS` و `Cloudflare` پشتیبانی می‌شوند. [فیلدهای ACME](/configuration/shared/tls#فیلدهای-acme-acme-fields) و [فیلدهای چالش DNS01](/configuration/shared/dns01_challenge/) را ببینید.

#### 1.5.0-beta.10

* افزودن گزینهٔ `interrupt_exist_connections` به خروجی‌های `Selector` و `URLTest` **1**
* رفع اشکالات و بهبودها

**1**:

قطع اتصال‌های موجود هنگام تغییر خروجی انتخاب‌شده

این تنظیم فقط بر اتصال‌های ورودی تأثیر دارد. اتصال‌های داخلی همیشه قطع می‌شوند.

#### 1.4.3

* رفع اشکالات و بهبودها

#### 1.5.0-beta.8

* رفع اشکالات و بهبودها

#### 1.4.2

* رفع اشکالات و بهبودها

#### 1.5.0-beta.6

* رفع مشکلات سازگاری با سرور و کلاینت رسمی Hysteria2
* رفع اشکالات و بهبودها
* علامت‌گذاری [قابلیت‌های منسوخ](/deprecated/)

#### 1.5.0-beta.3

* رفع اشکالات و بهبودها
* به‌روزرسانی مستندات Hysteria2 **1**

**1**:

افزودن توضیحاتی دربارهٔ مشکلات سازگاری با سرور و کلاینت رسمی Hysteria2 هنگام استفاده از `fastOpen=false` یا تنظیم MTU در UDP روی ۱۲۰۰ یا بیشتر.

#### 1.5.0-beta.2

* افزودن پشتیبانی از پروتکل Hysteria2 **1**
* رفع اشکالات و بهبودها

**1**:

[ورودی Hysteria2](/configuration/inbound/hysteria2/) و [خروجی Hysteria2](/configuration/outbound/hysteria2/) را ببینید.

برای توضیحات پروتکل به [https://v2.hysteria.network](https://v2.hysteria.network) مراجعه کنید.

#### 1.5.0-beta.1

* افزودن پشتیبانی از [سرور ECH](/configuration/shared/tls/) در TLS
* بهبود پیکربندی کلاینت TLS ECH
* افزودن مولد جفت‌کلید ECH برای TLS **1**
* افزودن پشتیبانی از TLS ECH برای پروتکل‌های مبتنی بر QUIC **2**
* افزودن پشتیبانی از KDE برای گزینهٔ `set_system_proxy` در ورودی HTTP

**1**:

دستور `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

همهٔ ورودی‌ها و خروجی‌ها، از جمله `Naiveproxy`، `Hysteria`، `TUIC` و `V2ray QUIC transport`، پشتیبانی می‌شوند.

#### 1.4.1

* رفع اشکالات و بهبودها

### 1.4.0

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

تغییرات مهم از نسخهٔ 1.3:

* افزودن پشتیبانی از TUIC **1**
* افزودن گزینهٔ `udp_over_stream` به کلاینت TUIC **2**
* افزودن پشتیبانی از MultiPath TCP **3**
* افزودن گزینه‌های `include_interface` و `exclude_interface` به ورودی TUN
* توقف موقت کارهای دوره‌ای هنگام نبود شبکه یا بیکار بودن دستگاه
* بهبود کلاینت‌های Android و پلتفرم‌های Apple

*1*:

[ورودی TUIC](/configuration/inbound/tuic/) و [خروجی TUIC](/configuration/outbound/tuic/) را ببینید.

**2**:

این نسخهٔ [پروتکل UDP روی TCP](/configuration/shared/udp-over-tcp/) برای TUIC طراحی شده است و امکان رلهٔ UDP بر پایهٔ جریان QUIC را فراهم می‌کند که در خود TUIC وجود ندارد. از آنجا که این پروتکل افزونه‌ای برای TUIC است، باید از sing-box یا برنامهٔ دیگری سازگار با این پروتکل به‌عنوان سرور استفاده کنید.

این حالت در کاربرد معمول پروکسی UDP مزیتی ندارد و فقط باید برای رله کردن ترافیک جریانی UDP (عمدتاً جریان‌های QUIC) به کار رود.

*3*:

لازم است sing-box با Go 1.21 کامپایل شده باشد.

#### 1.4.0-rc.3

* رفع اشکالات و بهبودها

#### 1.4.0-rc.2

* رفع اشکالات و بهبودها

#### 1.4.0-rc.1

* رفع اشکال UDP در TUIC

#### 1.4.0-beta.6

* افزودن گزینهٔ `udp_over_stream` به کلاینت TUIC **1**
* افزودن گزینه‌های `include_interface` و `exclude_interface` به ورودی TUN
* رفع اشکالات و بهبودها

**1**:

این نسخهٔ [پروتکل UDP روی TCP](/configuration/shared/udp-over-tcp/) برای TUIC طراحی شده است و امکان رلهٔ UDP بر پایهٔ جریان QUIC را فراهم می‌کند که در خود TUIC وجود ندارد. از آنجا که این پروتکل افزونه‌ای برای TUIC است، باید از sing-box یا برنامهٔ دیگری سازگار با این پروتکل به‌عنوان سرور استفاده کنید.

این حالت در کاربرد معمول پروکسی UDP مزیتی ندارد و فقط باید برای رله کردن ترافیک جریانی UDP (عمدتاً جریان‌های QUIC) به کار رود.

#### 1.4.0-beta.5

* رفع اشکالات و بهبودها

#### 1.4.0-beta.4

* کلاینت‌های گرافیکی: حفظ وضعیت باز یا بسته بودن گروه‌ها
* رفع اشکالات و بهبودها

#### 1.4.0-beta.3

* رفع اشکالات و بهبودها

#### 1.4.0-beta.2

* افزودن پشتیبانی از MultiPath TCP **1**
* حذف پشتیبانی از QUIC در Go 1.18 و 1.19 به‌دلیل تغییرات پروژهٔ بالادستی
* رفع اشکالات و بهبودها

*1*:

لازم است sing-box با Go 1.21 کامپایل شده باشد.

#### 1.4.0-beta.1

* افزودن پشتیبانی از TUIC **1**
* توقف موقت کارهای دوره‌ای هنگام نبود شبکه یا بیکار بودن دستگاه
* رفع اشکالات و بهبودها

*1*:

[ورودی TUIC](/configuration/inbound/tuic/) و [خروجی TUIC](/configuration/outbound/tuic/) را ببینید.

#### 1.3.6

* رفع اشکالات و بهبودها

#### 1.3.5

* رفع اشکالات و بهبودها
* معرفی برنامه‌های کلاینت ما برای [Apple tvOS](/clients/apple/) **1**
* افزودن امکان تنظیم پروکسی به‌تفکیک برنامه و پشتیبانی از رویداد نصب یا به‌روزرسانی برنامه در کلاینت Android
* افزودن امکان اشتراک‌گذاری پروفایل به کلاینت‌های Android، iOS و macOS

**1**:

از آنجا که این برنامه به tvOS 17 نیاز دارد، در حال حاضر نمی‌توان آن را به App Store ارسال کرد و دانلود آن فقط از طریق TestFlight امکان‌پذیر است.

#### 1.3.4

* رفع اشکالات و بهبودها
* اکنون در [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) حضور داریم و همیشه رایگان خواهیم بود! توجه داشته باشید که به‌دلیل بازبینی سخت‌گیرانه‌تر و طولانی‌تر، نسخه‌های فروشگاه با تأخیر منتشر خواهند شد.
* نسخه‌ای مستقل از کلاینت macOS تهیه کرده‌ایم (افزونهٔ اصلی برنامه برای توزیع به App Store وابسته است). می‌توانید آن را با نام SFM-version-universal.zip از میان فایل‌های منتشرشده دانلود کنید.

#### 1.3.3

* رفع اشکالات و بهبودها

#### 1.3.1-rc.1

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3.1-beta.3

* معرفی کلاینت‌های جدید ما برای [iOS](/clients/apple/) و [macOS](/clients/apple/) **1**
* رفع اشکالات و بهبودها

**1**:

لینک و برنامهٔ قدیمی TestFlight دیگر معتبر نیستند.

#### 1.3.1-beta.2

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3.1-beta.1

* رفع اشکالات و بهبودها

### 1.3.0

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

تغییرات مهم از نسخهٔ 1.2:

* افزودن پشتیبانی از [FakeIP](/configuration/dns/fakeip/) **1**
* بهبود مالتی‌پلکس **2**
* افزودن پشتیبانی از [نگاشت معکوس DNS](/configuration/dns#reverse_mapping)
* افزودن کنش `rewrite_ttl` به قوانین DNS
* افزودن گزینهٔ `store_fakeip` به Clash API
* افزودن پشتیبانی از چند همتا به خروجی [WireGuard](/configuration/outbound/wireguard#peers)
* افزودن قابلیت تشخیص حلقهٔ بازگشت
* سازگار کردن Clash API با API مربوط به Clash.Meta
* دانلود پیش‌فرض Yacd-meta در صورت خالی بودن پوشهٔ تعیین‌شده با `external_ui` در Clash
* افزودن گزینه‌های مسیر و هدرها به خروجی HTTP
* اجرای دوبارهٔ آزمون URLTest پس از تغییر شبکه
* رفع اشکال پشتهٔ `system` در TUN برای iOS
* رفع اشکال پایشگر شبکه در Android و iOS
* به‌روزرسانی پروتکل‌های VLESS و XUDP
* سازگار کردن splice با سامانه‌های آمار ترافیک مانند Clash API
* کاهش چشمگیر مصرف حافظهٔ اتصال‌های بیکار
* بهبود کش DNS
* افزودن [گزینهٔ](/configuration/dns#independent_cache) `independent_cache` به DNS
* پیاده‌سازی مجدد کلاینت Shadowsocks
* افزودن پشتیبانی از مالتی‌پلکس به خروجی VLESS
* افزودن خودکار قوانین دیوار آتش Windows برای کارکرد صحیح پشتهٔ سیستمی TUN
* رفع اشکال پشتیبانی از TLS 1.2 در کلاینت ShadowTLS
* افزودن [گزینهٔ](/configuration/experimental/cache-file/#cache_id) `cache_id` به فایل کش Clash
* رفع اشکال انتقال DNS از نوع `local` در Android

*1*:

برای اطلاعات بیشتر، [پرسش‌های متداول](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) را ببینید.

*2*:

پروتکل جدید مالتی‌پلکس `h2mux` و گزینهٔ مالتی‌پلکس `padding` اضافه شدند. [مالتی‌پلکس](/configuration/shared/multiplex/) را ببینید.

#### 1.3-rc2

* رفع اشکال انتقال DNS از نوع `local` در Android
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3-rc1

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3-beta14

* رفع اشکالات و بهبودها

#### 1.3-beta13

* رفع اشکال تفکیک دامنه‌های fakeip  **1**
* منسوخ شدن مسیریابی لایهٔ ۳
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

**1**:

اگر آدرس مقصد اتصال از fakeip به دست آمده باشد، از قوانین DNS که سرورشان از نوع fakeip است صرف‌نظر می‌شود.

#### 1.3-beta12

* افزودن خودکار قوانین دیوار آتش Windows برای کارکرد صحیح پشتهٔ سیستمی TUN
* رفع اشکال پشتیبانی از TLS 1.2 در کلاینت ShadowTLS
* افزودن [گزینهٔ](/configuration/experimental/cache-file/#cache_id) `cache_id` به فایل کش Clash
* رفع اشکالات و بهبودها

#### 1.3-beta11

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3-beta10

* بهبود کپی مستقیم **1**
* بهبود کش DNS
* افزودن [گزینهٔ](/configuration/dns#independent_cache) `independent_cache` به DNS
* پیاده‌سازی مجدد کلاینت Shadowsocks **2**
* افزودن پشتیبانی از مالتی‌پلکس به خروجی VLESS
* تنظیم TCP keepalive برای اتصال‌های TCP پشتهٔ gVisor در WireGuard
* رفع اشکالات و بهبودها

**1**:

* سازگار کردن splice با سامانه‌های آمار ترافیک مانند Clash API
* کاهش چشمگیر مصرف حافظهٔ اتصال‌های بیکار

**2**:

کارایی بهبود یافته و مصرف حافظه کاهش یافته است.

#### 1.3-beta9

* بهبود مالتی‌پلکس **1**
* رفع اشکالات و بهبودها

*1*:

پروتکل جدید مالتی‌پلکس `h2mux` و گزینهٔ مالتی‌پلکس `padding` اضافه شدند. [مالتی‌پلکس](/configuration/shared/multiplex/) را ببینید.

#### 1.2.6

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3-beta8

* رفع اشکال پشتهٔ `system` در TUN برای iOS
* رفع اشکال پایشگر شبکه در Android و iOS
* به‌روزرسانی پروتکل‌های VLESS و XUDP **1**
* رفع اشکالات و بهبودها

*1*:

اگر جریان vision فعال باشد، این به‌روزرسانی برای XUDP در VLESS با نسخه‌های پیشین سازگار نیست.

#### 1.3-beta7

* افزودن گزینه‌های `path` و `headers` به خروجی HTTP
* افزودن پشتیبانی از چند کاربر به ورودی قدیمی AEAD در Shadowsocks
* رفع اشکالات و بهبودها

#### 1.2.4

* رفع اشکالات و بهبودها

#### 1.3-beta6

* رفع اشکال اتصال مجدد WireGuard
* اجرای دوبارهٔ آزمون URLTest پس از تغییر شبکه
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3-beta5

* سازگار کردن Clash API با API مربوط به Clash.Meta
* دانلود پیش‌فرض Yacd-meta در صورت خالی بودن پوشهٔ تعیین‌شده با `external_ui` در Clash
* افزودن گزینه‌های مسیر و هدرها به خروجی HTTP
* رفع اشکالات و بهبودها

#### 1.3-beta4

* رفع اشکالات

#### 1.3-beta2

* دانلود clash-dashboard در صورت خالی بودن پوشهٔ تعیین‌شده با `external_ui` در Clash
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.3-beta1

* افزودن پشتیبانی از [نگاشت معکوس DNS](/configuration/dns#reverse_mapping)
* افزودن پشتیبانی از [مسیریابی لایهٔ ۳](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* افزودن کنش `rewrite_ttl` به قوانین DNS
* افزودن پشتیبانی از [FakeIP](/configuration/dns/fakeip/) **2**
* افزودن گزینهٔ `store_fakeip` به Clash API
* افزودن پشتیبانی از چند همتا به خروجی [WireGuard](/configuration/outbound/wireguard#peers)
* افزودن قابلیت تشخیص حلقهٔ بازگشت

*1*:

در حال حاضر می‌توانید از این قابلیت برای [مسیریابی مستقیم اتصال‌ها به WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) یا مسدود کردن اتصال‌ها در لایهٔ IP استفاده کنید.

*2*:

برای اطلاعات بیشتر، [پرسش‌های متداول](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) را ببینید.

#### 1.2.3

* معرفی [برنامهٔ کلاینت جدید ما برای Android](/clients/android/)
* بهبود NAT مقصد برای بسته‌های UDP با مقصد دامنه
* به‌روزرسانی پروتکل REALITY
* اصلاح محاسبهٔ TTL پاسخ DNS
* رفع مشکل سازگاری لایهٔ انتقال HTTP در V2Ray
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.2.2

* پذیرش خروجی `any` در قانون DNS **1**
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

*1*:

اکنون می‌توانید برای تطبیق پرس‌وجوهای آدرس سرورها، به‌جای وارد کردن همهٔ دامنه‌های سرورها در قانون `domain`، از قانون خروجی `any` استفاده کنید.

#### 1.2.1

* رفع مشکل نبود میزبان پیش‌فرض در درخواست لایهٔ انتقال HTTP در V2Ray
* پاک‌سازی کش DNS در macOS هنگام راه‌اندازی یا بستن TUN
* رفع مشکل سازگاری هدایت اجباری درخواست‌های DNS در TUN با systemd-resolved

### 1.2.0

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

تغییرات مهم از نسخهٔ 1.1:

* معرفی [برنامهٔ کلاینت جدید ما برای iOS](/clients/apple/)
* معرفی [نسخهٔ ۲ پروتکل UDP روی TCP](/configuration/shared/udp-over-tcp/)
* افزودن [گزینه‌های پلتفرم](/configuration/inbound/tun#platform) به ورودی TUN
* افزودن [نسخهٔ ۳ پروتکل ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* افزودن پشتیبانی از [سرور VLESS](/configuration/inbound/vless/) و [vision](/configuration/outbound/vless#flow)
* افزودن پشتیبانی از [REALITY TLS](/configuration/shared/tls/)
* افزودن [سرویس NTP](/configuration/ntp/)
* افزودن پشتیبانی از [سرور DNS مبتنی بر DHCP](/configuration/dns/server/)
* افزودن پشتیبانی از [اعتبارسنجی کلید میزبان](/configuration/outbound/ssh/) برای SSH
* افزودن مورد قانون DNS [query_type](/configuration/dns/rule/)
* افزودن پشتیبانی از مسیر جایگزین برای لایهٔ انتقال V2Ray
* افزودن پشتیبانی از سرور TLS سفارشی برای لایه‌های انتقال V2Ray مبتنی بر HTTP
* افزودن پشتیبانی از بررسی سلامت برای لایه‌های انتقال V2Ray مبتنی بر HTTP
* افزودن پشتیبانی از چند پیکربندی

#### 1.2-rc1

* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.2-beta10

* افزودن پشتیبانی از چند پیکربندی **1**
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

*1*:

اکنون می‌توانید پارامتر `--config` یا `-c` را چند بار وارد کنید یا با استفاده از پارامتر جدید `--config-directory` یا `-C` همهٔ فایل‌های پیکربندی موجود در یک پوشه را بارگذاری کنید.

فایل‌های پیکربندی بارگذاری‌شده بر اساس نام مرتب می‌شوند. برای کنترل ترتیب ادغام، یک پیشوند عددی به نام فایل‌ها اضافه کنید.

#### 1.1.7

* بهبود پایداری سرور VMess
* رفع مشکل تشخیص نادرست رابط پیش‌فرض توسط `auto_detect_interface` در Windows
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.2-beta9

* معرفی [نسخهٔ ۲ پروتکل UDP روی TCP](/configuration/shared/udp-over-tcp/)
* افزودن پشتیبانی از بررسی سلامت برای لایه‌های انتقال V2Ray مبتنی بر HTTP
* حذف محدودیت طول short_id در پیکربندی REALITY TLS
* رفع اشکالات و به‌روزرسانی وابستگی‌ها

#### 1.2-beta8

* به‌روزرسانی کتابخانه‌های REALITY و uTLS
* رفع مشکل تشخیص نادرست رابط پیش‌فرض توسط `auto_detect_interface` در Windows

#### 1.2-beta7

* رفع مشکل سازگاری بین زیرپروتکل vision در VLESS و کلاینت Xray-core
* بهبود پایداری سرور VMess

#### 1.2-beta6

* معرفی [برنامهٔ کلاینت جدید ما برای iOS](/clients/apple/)
* افزودن [گزینه‌های پلتفرم](/configuration/inbound/tun#platform) به ورودی TUN
* افزودن پشتیبانی از سرور TLS سفارشی برای لایه‌های انتقال V2Ray مبتنی بر HTTP
* افزودن دستورهای generate
* فعال‌سازی پیش‌فرض XUDP در VLESS
* به‌روزرسانی سرور REALITY
* به‌روزرسانی پروتکل vision
* رفع اشکال [جریان کاربر در سرور VLESS](/configuration/inbound/vless#usersflow)
* رفع اشکالات
* به‌روزرسانی وابستگی‌ها

#### 1.2-beta5

* افزودن پشتیبانی از [سرور VLESS](/configuration/inbound/vless/) و [vision](/configuration/outbound/vless#flow)
* افزودن پشتیبانی از [REALITY TLS](/configuration/shared/tls/)
* رفع اشکال تطبیق آدرس‌های خصوصی

#### 1.1.6

* بهبود درخواست VMess
* رفع اشکال تغییر مسیر IPv6 در Linux
* رفع اشکال تطبیق آدرس‌های خصوصی در GeoIP
* رفع اشکال تجزیهٔ پیام UDP در Hysteria
* اصلاح پاسخ به درخواست اتصال SOCKS
* غیرفعال کردن محافظت از هدر VMess در صورت فعال بودن لایهٔ انتقال
* به‌روزرسانی شمارهٔ نسخه و مقدار اولیهٔ salt در QUIC v2

#### 1.2-beta4

* افزودن [سرویس NTP](/configuration/ntp/)
* افزودن پشتیبانی از چند نام سرور و چند کاربر به ShadowTLS
* افزودن پشتیبانی از حالت سخت‌گیرانه به ShadowTLS v3
* افزودن پشتیبانی از uTLS به ShadowTLS v3

#### 1.2-beta3

* به‌روزرسانی شمارهٔ نسخه و مقدار اولیهٔ salt در QUIC v2
* رفع اشکال پیاده‌سازی ShadowTLS v3

#### 1.2-beta2

* افزودن [نسخهٔ ۳ پروتکل ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* افزودن پشتیبانی از مسیر جایگزین برای لایهٔ انتقال V2Ray
* رفع اشکال تجزیهٔ پیام UDP در Hysteria
* اصلاح پاسخ به درخواست اتصال SOCKS
* غیرفعال کردن محافظت از هدر VMess در صورت فعال بودن لایهٔ انتقال

#### 1.2-beta1

* افزودن پشتیبانی از [سرور DNS مبتنی بر DHCP](/configuration/dns/server/)
* افزودن پشتیبانی از [اعتبارسنجی کلید میزبان](/configuration/outbound/ssh/) برای SSH
* افزودن مورد قانون DNS [query_type](/configuration/dns/rule/)
* افزودن API مربوط به [آمار کاربران](/configuration/experimental/v2ray-api/#statsusers) در V2Ray
* افزودن API جدید پرس‌وجوی DNS در Clash
* بهبود درخواست VMess
* رفع اشکال تغییر مسیر IPv6 در Linux
* رفع اشکال تطبیق آدرس‌های خصوصی در GeoIP

#### 1.1.5

* افزودن پشتیبانی از Go 1.20
* اصلاح مقدار پیش‌فرض DF برای ورودی
* رفع اشکال مسیریابی بر اساس auth_user برای ورودی Naive
* اصلاح هدر gRPC Lite
* نادیده گرفتن بزرگی و کوچکی حروف نام دامنه در قوانین مسیریابی

#### 1.1.4

* رفع اشکال ثبت رویدادهای DNS
* رفع مشکل نوشتن روی اتصال h2 پس از بسته شدن آن
* رفع مشکل ایجاد لایهٔ انتقال DNS از نوع UDP از آدرس سادهٔ IPv6

#### 1.1.2

* رفع اشکال احراز هویت پروکسی HTTP
* رفع اشکال استخراج اطلاعات کاربر از اتصال بسته‌ای مبتنی بر جریان
* اصلاح TTL پاسخ DNS
* رفع اشکال بازنویسی اتصال بسته‌ای
* جلوگیری از بازنویسی فهرست استثناهای پروکسی سیستم
* بهبود ثبت رویدادهای DNS

#### 1.1.1

* رفع اشکال پیکربندی ACME
* رفع اشکال اتصال بسته‌ای VMess
* جلوگیری از نمایش خطای تنظیم DF در quic-go

#### 1.1

* رفع اشکال بستن کش Clash

تغییرات مهم از نسخهٔ 1.0:

* افزودن پشتیبانی از کار با VpnService در Android
* افزودن پشتیبانی از TUN به خروجی WireGuard
* افزودن پشتهٔ سیستمی TUN
* افزودن فیلتر حذف توضیحات از پیکربندی
* افزودن گزینه‌ای برای پذیرش هدر اختیاری پروتکل PROXY
* افزودن پشتیبانی از حالت Clash و ذخیرهٔ پایدار آن
* افزودن پشتیبانی از TLS ECH و uTLS به گزینه‌های TLS خروجی
* افزودن نسخهٔ داخلی simple-obfs و v2ray-plugin
* افزودن خروجی ShadowsocksR
* افزودن خروجی VLESS و XUDP
* حذف انتظار برای دریافت پاسخ دست‌دهی TCP در Hysteria
* افزودن پشتیبانی از mux در V2Ray به همهٔ ورودی‌ها
* افزودن پشتیبانی از XUDP به VMess
* بهبود نوشتن داده‌ها در WebSocket
* بهبود نحوهٔ ارسال پاسخ در TProxy
* رفع نشت DNS ناشی از رفتار معمول Windows در تفکیک نام‌های DNS هنگام اتصال به چند شبکه
* افزودن گزینهٔ sniff_timeout به تنظیمات Listen
* افزودن پشتیبانی از مسیرهای سفارشی به TUN
* افزودن گزینه‌ای برای سفارشی‌سازی بایت‌های رزروشدهٔ WireGuard
* تفکیک bind_address به دو گزینه برای IPv4 و IPv6
* افزودن پشتیبانی از ShadowTLS v1 و v2

#### 1.1-rc1

* رفع اشکال پیکربندی TLS برای سرور h2
* رفع مشکل از کار افتادن برنامه هنگام وارد کردن روش نامعتبر در ورودی چندکاربرهٔ Shadowsocks
* رفع اشکال گوش دادن روی UDP
* رفع اشکال بررسی بسته‌های نامعتبر در macOS

#### 1.1-beta18

* تقویت دفاع سرور ShadowTLS در برابر کاوش فعال **1**

**1**:

گزینهٔ `fallback_after` حذف شده است.

#### 1.1-beta17

* رفع اشکال سرور ShadowTLS **1**

*1*:

گزینهٔ [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) اضافه شد.

#### 1.0.7

* افزودن پشتیبانی از مهلت زمانی جدید x/h2
* رفع اشکال کپی داده‌ها از طریق پایپ
* رفع اشکال رمزگشایی بسته‌های XPlus
* رفع اشکال تطبیق نام فرایند در macOS Ventura
* رفع اشکال keepalive در smux
* رفع اشکال بافر درخواست VMess
* رفع اشکال لایهٔ انتقال h2c
* رفع اشکال GeoIP در Tor
* رفع اشکال اتصال UDP برای کلاینت mux
* اصلاح راهبرد پیش‌فرض انتقال DNS

#### 1.1-beta16

* بهبود سرور ShadowTLS
* اصلاح راهبرد پیش‌فرض انتقال DNS
* به‌روزرسانی uTLS به نسخهٔ v1.2.0

#### 1.1-beta15

* افزودن پشتیبانی از مهلت زمانی جدید x/h2
* رفع اشکال اتصال UDP برای کلاینت mux
* رفع اشکال بافر DNS
* رفع اشکال تلاش مجدد برای DNS روی QUIC
* رفع اشکال ایجاد پیکربندی TLS
* رفع اشکال ALPN در WebSocket
* رفع اشکال GeoIP در Tor

#### 1.1-beta14

* افزودن پشتیبانی از چند کاربر به ورودی Hysteria **1**
* افزودن پشتیبانی از کلاینت TLS سفارشی به نسخهٔ استاندارد gRPC
* رفع اشکال keepalive در smux
* رفع اشکال بافر درخواست VMess
* اصلاح رفتار پیش‌فرض سرور DNS محلی
* رفع اشکال لایهٔ انتقال h2c

*1*:

فیلد `users` جایگزین فیلدهای `auth` و `auth_str` شده است.

#### 1.1-beta13

* افزودن گزینه‌ای برای تعیین تعداد پردازشگرهای هم‌زمان در خروجی WireGuard
* تفکیک bind_address به دو گزینه برای IPv4 و IPv6
* انتقال تغییرات WFP به حالت مسیریابی سخت‌گیرانه
* رفع خطای panic هنگام بستن خروجی WireGuard
* رفع اشکال تطبیق نام فرایند در macOS Ventura
* رفع اشکال مهاجرت اتصال QUIC توسط @HyNetwork
* اصلاح نحوهٔ پردازش SNI کلاینت QUIC توسط @HyNetwork

#### 1.1-beta12

* رفع اشکال پیکربندی uTLS
* به‌روزرسانی quic-go به نسخهٔ v0.30.0
* به‌روزرسانی cloudflare-tls به نسخهٔ go1.18.7

#### 1.1-beta11

* افزودن گزینه‌ای برای سفارشی‌سازی بایت‌های رزروشدهٔ WireGuard
* رفع اشکال ShadowTLS v2
* رفع اشکال انتقال DNS روی h3
* رفع اشکال کپی داده‌ها از طریق پایپ
* رفع اشکال رمزگشایی بسته‌های XPlus
* رفع اشکال API مربوط به V2Ray
* جلوگیری از نمایش خطای نبود شبکه
* بهبود انتقال محلی DNS

#### 1.1-beta10

* افزودن گزینهٔ [sniff_timeout](/configuration/shared/listen#sniff_timeout) به تنظیمات Listen
* افزودن پشتیبانی از [مسیر سفارشی](/configuration/inbound/tun#inet4_route_address) به TUN **1**
* رفع اشکال پایشگر رابط شبکه
* اصلاح فضای رزروشده در ابتدای بافر WebSocket
* رفع اشکال دست‌دهی uTLS
* رفع اشکال خروجی SSH
* رفع اشکال تشخیص پیام تکه‌تکه‌شدهٔ ClientHello در QUIC
* رفع اشکال DF در Hysteria
* رفع مشکل سرریز در Naive
* بررسی مقصد پیش از برقراری اتصال UDP
* به‌روزرسانی uTLS به نسخهٔ v1.1.5
* به‌روزرسانی tfo-go به نسخهٔ v2.0.2
* به‌روزرسانی fsnotify به نسخهٔ v1.6.0
* به‌روزرسانی grpc به نسخهٔ v1.50.1

*1*:

گزینهٔ `strict_route` در Windows حذف شد.

#### 1.0.6

* رفع اشکال خروجی SSH
* رفع اشکال تشخیص پیام تکه‌تکه‌شدهٔ ClientHello در QUIC
* رفع مشکل سرریز در Naive
* بررسی مقصد پیش از برقراری اتصال UDP

#### 1.1-beta9

* رفع اشکال مسیریابی در Windows **1**
* افزودن [API آمار V2Ray](/configuration/experimental/v2ray-api/)
* افزودن پشتیبانی از ShadowTLS v2 **2**
* رفع اشکالات و بهبودها

**1**:

* رفع نشت DNS ناشی از [رفتار معمول تفکیک نام‌های DNS هنگام اتصال به چند شبکه](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) در Windows
* پاک‌سازی کش DNS در Windows هنگام راه‌اندازی یا خروج

**2**:

[ورودی ShadowTLS](/configuration/inbound/shadowtls#version) و [خروجی ShadowTLS](/configuration/outbound/shadowtls#version) را ببینید.

#### 1.1-beta8

* رفع نشت منابع هنگام خروج
* بهبود نوشتن داده‌ها در WebSocket
* بهبود نحوهٔ ارسال پاسخ در TProxy
* بهبود پردازش 4in6
* رفع اشکال افزونه‌های Shadowsocks
* رفع مشکل نبود آدرس مبدأ در اتصال لایهٔ انتقال
* رفع اشکال اتصال خروجی SOCKS5 با نام کامل دامنه (FQDN)
* رفع اشکال خواندن آدرس مبدأ از grpc-go

#### 1.0.5

* رفع مشکل نبود آدرس مبدأ در اتصال لایهٔ انتقال
* رفع اشکال اتصال خروجی SOCKS5 با نام کامل دامنه (FQDN)
* رفع اشکال خواندن آدرس مبدأ از grpc-go

#### 1.1-beta7

* افزودن پشتیبانی از mux در V2Ray و XUDP به ورودی VMess
* افزودن پشتیبانی از XUDP به خروجی VMess
* غیرفعال کردن پیش‌فرض DF در خروجی مستقیم
* رفع اشکالات نسخهٔ 1.1-beta6

#### 1.1-beta6

* افزودن [خروجی URLTest](/configuration/outbound/urltest/)
* رفع اشکالات نسخهٔ 1.1-beta5

#### 1.1-beta5

* نمایش تگ‌ها در خروجی دستور version
* هدایت درخواست hello در Clash به رابط کاربری خارجی
* انتقال پیاده‌سازی ShadowsocksR به Clash
* اختیاری شدن gVisor **1**
* بازآرایی کد برای استفاده از miekg/dns
* بازآرایی کد کنترل bind
* رفع مشکل ساخت با go1.18
* رفع اشکال store-selected در Clash
* رفع اشکال بستن اتصال gRPC
* اصلاح منطق تطبیق قانون پورت
* اصلاح نوع پروکسی در Clash API

*1*:

تگ ساخت `with_gvisor` جایگزین `no_gvisor` شده است.

پشتهٔ پیش‌فرض TUN به system تغییر یافته است.

#### 1.0.4

* رفع اشکال بستن اتصال gRPC
* اصلاح منطق تطبیق قانون پورت
* اصلاح نوع پروکسی در Clash API

#### 1.1-beta4

* افزودن [افزونه‌های Shadowsocks](/configuration/outbound/shadowsocks#plugin) با نام‌های simple-obfs و v2ray-plugin به‌صورت داخلی
* افزودن [خروجی ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* افزودن [خروجی VLESS و XUDP](/configuration/outbound/vless/)
* حذف انتظار برای دریافت پاسخ دست‌دهی TCP در Hysteria
* رفع اشکال کلاینت SOCKS4
* رفع اشکال ورودی Hysteria
* رفع اشکال نوشتن هم‌زمان

#### 1.0.3

* رفع اشکال کلاینت SOCKS4
* رفع اشکال ورودی Hysteria
* رفع اشکال نوشتن هم‌زمان

#### 1.1-beta3

* رفع مشکل استفاده از کلاینت TLS سفارشی در کلاینت HTTP/2
* رفع اشکالات نسخهٔ 1.1-beta2

#### 1.1-beta2

* افزودن پشتیبانی از حالت Clash و ذخیرهٔ پایدار آن **1**
* افزودن پشتیبانی از TLS ECH و uTLS به گزینه‌های TLS خروجی **2**
* رفع اشکال درخواست SOCKS4
* رفع اشکال پردازش نتیجهٔ خالی DNS

*1*:

اکنون از تغییر حالت از طریق Clash API و همچنین `store-selected` پشتیبانی می‌شود. [قابلیت‌های آزمایشی](/configuration/experimental/) را ببینید.

*2*:

ECH (مخفف Encrypted Client Hello) افزونه‌ای برای TLS است که به کلاینت امکان می‌دهد بخش نخست پیام ClientHello خود را رمزنگاری کند. [TLS#ECH](/configuration/shared/tls/#فیلدهای-ech-ech-fields) را ببینید.

uTLS انشعابی از «crypto/tls» است که در برابر شناسایی از روی اثرانگشت ClientHello مقاومت می‌کند. [TLS#uTLS](/configuration/shared/tls#utls) را ببینید.

#### 1.0.2

* رفع اشکال درخواست SOCKS4
* رفع اشکال پردازش نتیجهٔ خالی DNS

#### 1.1-beta1

* افزودن پشتیبانی از کار با VpnService در Android **1**
* افزودن پشتیبانی از TUN به خروجی WireGuard **2**
* افزودن پشتهٔ سیستمی TUN **3**
* افزودن فیلتر حذف توضیحات از پیکربندی **4**
* افزودن گزینه‌ای برای پذیرش هدر اختیاری پروتکل PROXY
* افزودن امکان بستن یک‌طرفهٔ اتصال به smux
* فعال کردن پیش‌فرض پرچم DF برای UDP **5**
* تنظیم MTU پیش‌فرض TUN روی ۹۰۰۰
* به‌روزرسانی gVisor به نسخهٔ 20220905.0

*1*:

در نسخه‌های قبلی، وقتی TUN فعال بود، VPN در Android کار نمی‌کرد.

اکنون استفاده از TUN روی VPN و VPN روی TUN پشتیبانی می‌شود. [ورودی TUN](/configuration/inbound/tun#auto_route) را ببینید.

*2*:

در نسخه‌های قبلی، خروجی WireGuard بر رابط مجازی gVisor متکی بود که کارایی پایین‌تری داشت.

اکنون با پشتیبانی خودکار از رابط سیستمی، کارایی آن به سطح wireguard-go می‌رسد.

*3*:

این پشته به gVisor وابسته نیست و در برخی موارد کارایی بهتری دارد.

سازگاری آن کمتر است و ممکن است در برخی محیط‌ها قابل استفاده نباشد.

*4*:

اکنون از فایل‌های پیکربندی JSON حاوی توضیحات پشتیبانی می‌شود.

*5*:

اکنون به‌طور پیش‌فرض از تکه‌تکه شدن بسته‌های UDP جلوگیری می‌شود.

در shadowsocks-libev، shadowsocks-rust و quic-go نیز قطعه‌بندی به‌طور پیش‌فرض غیرفعال است.

[فیلدهای Dial](/configuration/shared/dial#udp_fragment) و [فیلدهای Listen](/configuration/shared/listen#udp_fragment) را ببینید.

#### 1.0.1

* رفع اشکال تطبیق آدرس 4in6 در ip_cidr
* اصلاح قالب سطح ثبت رویداد در Clash API
* رفع مشکل ناشناخته بودن نوع پروکسی در Clash API

#### 1.0

* رفع اشکال اتصال مجدد WireGuard
* رفع مشکل ورودی Naive
* اصلاح پیام خطای قالب JSON
* رفع اشکال پردازش سیگنال پایان VMess
* رفع خطای جریان Hysteria
* رفع مشکل بسته شدن شنونده در صورت شکست proxyproto

#### 1.0-rc1

* رفع اشکال ثبت برچسب زمانی در گزارش رویدادها
* رفع اشکال نوشتن صفر
* رفع اشکال برقراری موازی اتصال‌ها در خروجی مستقیم
* رفع اشکال نوشتن داده‌های UDP در Trojan
* رفع اشکال مسیریابی DNS
* افزودن پشتیبانی از ویژگی‌ها به Geosite
* به‌روزرسانی مستندات [فیلدهای Dial](/configuration/shared/dial/)

#### 1.0-beta3

* افزودن پشتیبانی از [ورودی زنجیره‌ای](/configuration/shared/listen#detour)
* افزودن مورد process_path به قوانین
* افزودن پشتیبانی از تغییر مسیر در macOS
* افزودن [ورودی](/configuration/inbound/shadowtls/)، [خروجی](/configuration/outbound/shadowtls/) و [نمونه‌های](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) ShadowTLS
* رفع اشکال جست‌وجوی بسته‌های Android برای کاربرانی غیر از مالک دستگاه
* اصلاح شرط بررسی نوع socksaddr
* اصلاح وضعیت نشست smux
* بازآرایی مستندات ورودی‌ها و خروجی‌ها
* اصلاحات جزئی

#### 1.0-beta2

* افزودن گزینهٔ strict_route به [ورودی TUN](/configuration/inbound/tun#strict_route)
* افزودن پشتیبانی از packetaddr به [خروجی VMess](/configuration/outbound/vmess/#packet_encoding)
* افزودن پیاده‌سازی جایگزین gRPC با کارایی بهتر
* افزودن [ایمیج Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* رفع اشکال بازنویسی مقصد بر اساس تشخیص پروتکل

#### 1.0-beta1

* انتشار اولیه

##### 2022/08/26

* رفع اشکال مسیریابی IPv6 در Linux
* رفع اشکال خواندن پیام DNS

##### 2022/08/25

* استفاده از zero به‌جای auto در VMess در صورت فعال بودن TLS
* افزودن مسیر جایگزین بر اساس ALPN برای Trojan
* بهبود قانون ip_cidr
* اصلاح قالب bind_address
* رفع مشکل پروکسی HTTP در پردازش پاسخ فشرده
* رفع اشکال مسیریابی اتصال‌ها

##### 2022/08/24

* رفع اشکال داده‌های پُرکننده در Naive
* اصلاح مسیر جست‌وجو در Unix
* رفع اشکال بستن اتصال‌های فاقد ارتباط دوطرفه
* افزودن پشتیبانی از ACME EAB
* رفع مشکل بسته شدن زودهنگام در Windows و مدیریت همهٔ خطاها
* ترجمهٔ اولیهٔ مستندات به چینی ساده‌شده (zh-CN)

##### 2022/08/23

* افزودن پشتیبانی از [لایهٔ انتقال V2Ray](/configuration/shared/v2ray-transport/) برای VMess و Trojan
* پذیرش درخواست HTTP ساده در ورودی Naive (اکنون می‌توان از آن همراه با nginx استفاده کرد)
* افزودن پشتیبانی از پروتکل PROXY
* آزادسازی حافظه پس از راه‌اندازی
* تجزیهٔ هدر X-Forward-For در درخواست‌های HTTP
* مدیریت سیگنال SIGHUP

##### 2022/08/22

* افزودن امکان تنظیم راهبرد برای هر [سرور DNS](/configuration/dns/server/)
* افزودن آدرس اتصال محلی به گزینه‌های خروجی

##### 2022/08/21

* افزودن [خروجی Tor](/configuration/outbound/tor/)
* افزودن [خروجی SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* تلاش برای استخراج آدرس IP از فیلد FQDN در socksaddr
* رفع اشکال خواندن اطلاعات بسته‌ها در Android 12
* رفع اشکال مسیریابی در برخی دستگاه‌های Android
* بهبود جست‌وجوی فرایندها در Linux
* رفع اشکال نوشتن درخواست احراز هویت با نام کاربری و گذرواژه در SOCKS5
* خودداری از مقید کردن اتصال به رابط شبکه در صورت خصوصی بودن آدرس مقصد
* افزودن [مسیر جایگزین اتصال Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* افزودن [ورودی](/configuration/inbound/hysteria/) و [خروجی](/configuration/outbound/hysteria/) Hysteria
* افزودن [صادرکنندهٔ گواهی TLS مبتنی بر ACME](/configuration/shared/tls/)
* امکان خواندن پیکربندی از ورودی استاندارد (-c stdin)
* به‌روزرسانی gVisor به نسخهٔ 20220815.0

##### 2022/08/18

* رفع اشکال یافتن فرایند هنگام استفاده از پشتهٔ lwIP
* رفع مشکل از کار افتادن سرور Shadowsocks
* رفع مشکل از کار افتادن TUN در Darwin
* رفع اشکال نوشتن گزارش رویدادها در فایل

##### 2022/08/17

* بهبود لایه‌های انتقال ناهمگام DNS

##### 2022/08/16

* افزودن مورد ip_version به قوانین مسیریابی و DNS
* افزودن خروجی [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* افزودن پشتیبانی از قوانین مبتنی بر uid، کاربر Android و بستهٔ برنامه به مسیریابی [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* رفع اشکال نوشتن هم‌زمان در DNS

##### 2022/08/12

* بهبود کارایی
* افزودن گزینهٔ UoT به خروجی [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* افزودن گزینهٔ UoT به خروجی [Shadowsocks](/configuration/outbound/shadowsocks/) و پشتیبانی از UoT به همهٔ ورودی‌ها

##### 2022/08/10

* افزودن ورودی [Naive](/configuration/inbound/naive/) با همهٔ قابلیت‌ها
* اصلاح گزینهٔ سرور پیش‌فرض DNS در [#9] توسط iKirby

##### 2022/08/09

برای پیش از این تاریخ گزارشی از تغییرات وجود ندارد.

[#9]: https://github.com/SagerNet/sing-box/pull/9
