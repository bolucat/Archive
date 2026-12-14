---
title: سجل التغييرات
---

#### 1.15.0-beta.1

* إضافة دعم عميل وخادم IKEv2 **1**
* تحسين التوافق التشغيلي لعميل MASQUE **2**
* إصلاحات وتحسينات

**1**:

توفّر نقطتا النهاية الجديدتان [عميل IKEv2](/configuration/endpoint/ikev2-client/) و[خادم IKEv2](/configuration/endpoint/ikev2-server/) دعم VPN عبر IKEv2/IPsec. يستخدم [خادم DNS لبروتوكول IKEv2](/configuration/dns/server/ikev2/) الجديد إعدادات DNS التي يوفّرها خادم VPN.

**2**:

يدعم [عميل MASQUE](/configuration/endpoint/masque-client/) الآن عناوين النفق الثابتة وخيارات بروتوكول جديدة للتوافق مع المزيد من الخوادم.

#### 1.15.0-alpha.18

* إضافة دعم إعادة المصادقة لنقطة نهاية Tailscale **1**
* إصلاحات وتحسينات

**1**:

يمكنك الآن إعادة مصادقة نقطة نهاية [Tailscale](/configuration/endpoint/tailscale/) دون تسجيل الخروج عبر العملاء الرسوميين أو لوحة التحكم (Dashboard) أو الأمر `sing-box api tailscale reauthenticate`.

#### 1.14.9

* iOS/tvOS: رفض `tun.loopback_address` في إصدارات App Store
* إصلاحات وتحسينات

#### 1.15.0-alpha.17

* تحديث tailscale إلى v1.106.3
* إصلاحات وتحسينات

#### 1.14.8

* إصلاحات وتحسينات

#### 1.15.0-alpha.16

* إصلاحات وتحسينات

#### 1.14.7

* إصلاحات وتحسينات

#### 1.15.0-alpha.15

* إصلاحات وتحسينات

#### 1.14.6

* إصلاحات وتحسينات

#### 1.15.0-alpha.14

* إيقاف دعم go1.25 **1**
* إصلاح تعارض حزمة عميل سطح المكتب على Linux مع حزمة واجهة سطر الأوامر (CLI) **2**
* تحديث quic-go إلى v0.66.0
* تحديث tailscale إلى v1.106.1
* إصلاحات وتحسينات

**1**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.15.0 استخدام Go 1.26.11 على الأقل.

**2**:

أُعيدت تسمية حزمة [عميل سطح المكتب](/clients/desktop/) (`SFL`) على Linux من `sing-box` إلى `sfl` ولم تعد تثبّت `/usr/bin/sing-box`. يجب على مستخدمي SFL الحاليين إزالة حزمة `sing-box` القديمة مرة واحدة قبل تثبيت الحزمة الجديدة (يتم الاحتفاظ ببيانات الخدمة الخلفية في `/var/lib/sing-box-daemon`).

#### 1.14.5

* تحديث NaiveProxy إلى 154.0.8037.49-2
* إصلاح تعارض حزمة عميل سطح المكتب على Linux مع حزمة واجهة سطر الأوامر (CLI) **1**
* إصلاحات وتحسينات

**1**:

أُعيدت تسمية حزمة [عميل سطح المكتب](/clients/desktop/) (`SFL`) على Linux من `sing-box` إلى `sfl` ولم تعد تثبّت `/usr/bin/sing-box`. يجب على مستخدمي SFL الحاليين إزالة حزمة `sing-box` القديمة مرة واحدة قبل تثبيت الحزمة الجديدة (يتم الاحتفاظ ببيانات الخدمة الخلفية في `/var/lib/sing-box-daemon`).

#### 1.15.0-alpha.13

* إصلاحات وتحسينات

#### 1.14.4

* إصلاحات وتحسينات

#### 1.15.0-alpha.12

* إصلاحات وتحسينات

#### 1.15.0-alpha.11

* إصلاحات وتحسينات

#### 1.14.3

* إصلاحات وتحسينات

#### 1.15.0-alpha.10

* إصلاحات وتحسينات

#### 1.15.0-alpha.9

* تحديث NaiveProxy إلى 154.0.8037.49-2
* إصلاحات وتحسينات

#### 1.15.0-alpha.8

* إضافة عنصري القاعدة `dns_server_address` و`dns_search_domain` **1**
* إصلاحات وتحسينات

**1**:

مطابقة عناوين الخوادم ونطاقات البحث التي تحصل عليها خوادم DNS من النظام أو DHCP أو VPN.

راجع [قاعدة التوجيه](/configuration/route/rule/#dns_server_address) و[قاعدة DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* إصلاحات وتحسينات

#### 1.15.0-alpha.7

* إضافة دعم عميل وخادم MASQUE **1**
* إضافة دعم HTTP/2 وHTTP/3 وUDP لوكيل HTTP **2**
* إضافة تثبيت الشهادة الكاملة لبروتوكول TLS **3**
* إصلاحات وتحسينات

**1**:

توفّر نقطتا النهاية الجديدتان [عميل MASQUE](/configuration/endpoint/masque-client/) و[خادم MASQUE](/configuration/endpoint/masque-server/) تمرير IP عبر HTTP (CONNECT-IP)، مع دعم HTTP/1.1 وHTTP/2 وHTTP/3 وتعيين العناوين والإعلان عن المسارات. يمكنهما استخدام مكدس الشبكة الداخلي أو واجهة TUN الخاصة بالنظام.

**2**:

أُعيدت كتابة تنفيذ وكيل HTTP مع إضافة دعم HTTP/2 وHTTP/3 وتمرير UDP عبر CONNECT-UDP إلى واردات وصادرات HTTP.

تستخدم صادرات HTTP الآن HTTP/2 افتراضيًا مع الرجوع التلقائي إلى HTTP/1.1. تستمر الإعدادات التي تستخدم `path` أو ترويسة `Host` في استخدام HTTP/1.1. يمكن تفعيل HTTP/3 عبر الخيار `version`.

يشير مصطلح «MASQUE VPN» عادةً إلى CONNECT-IP، وليس إلى الجمع بين CONNECT وCONNECT-UDP الذي يُعد تحسينًا لتمرير HTTP. يُعرَف CONNECT-UDP وCONNECT-IP معًا باسم [MASQUE](https://datatracker.ietf.org/wg/masque/about/) في IETF؛ أما طريقة CONNECT التقليدية لتمرير TCP فليست بحد ذاتها من بروتوكولات MASQUE.

راجع [وارد HTTP](/configuration/inbound/http/) و[صادر HTTP](/configuration/outbound/http/).

**3**:

يثبّت خيارا TLS الجديدان `certificate_sha256` و`client_certificate_sha256` تجزئة SHA-256 للشهادة بالكامل، استكمالًا لخيارات تثبيت المفتاح العام الحالية.

راجع [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* إصلاحات وتحسينات

#### 1.15.0-alpha.5

* إضافة دعم Tailcat **1**
* إصلاحات وتحسينات

**1**:

[Tailcat](https://github.com/tailscale/tailcat) هو مستوى البيانات في Tailscale دون مستوى التحكم الخاص به: أنفاق WireGuard من نقطة إلى نقطة يتم تمهيدها عبر DERP مع اجتياز NAT.

راجع [وارد Tailcat](/configuration/inbound/tailcat/) و[صادر Tailcat](/configuration/outbound/tailcat/).

يمكن لخدمة DERP التحقّق من عملاء Tailcat باستخدام الخيارين الجديدين `verify_client_inbound` و`verify_client_key`، راجع [خدمة DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* إصلاحات وتحسينات

#### 1.14.1

* إصلاحات وتحسينات

#### 1.15.0-alpha.3

* تحسين أداء TUN بشكل ملحوظ عبر مكدس TCP/IP جديد **1**
* إصلاحات وتحسينات

**1**:

منذ الإصدار 1.15.0، يستخدم sing-tun مكدس TCP/IP خاصًا به، مع تحسينات جوهرية مقارنةً بجميع التنفيذات السابقة في الأداء الأقصى وكفاءة الطاقة واستهلاك الذاكرة. أزِل الخيار `stack` لاستخدامه.

الخيار `stack` مُهمَل وسيُزال في sing-box 1.17.0. راجع [الترحيل](/migration/#ترحيل-مكدس-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* تنفيذ `auto_redirect` بوظائف كاملة لنظام Android **1**
* إضافة خيار نقطة النهاية `on_demand` **2**
* إضافة التخزين المؤقت للكتابة في ملف التخزين المؤقت **3**
* إصلاحات وتحسينات

**1**:

أصبح `auto_redirect` مدعومًا بالكامل الآن على Android عبر خدمة الجذر (root) في العميل الرسومي أو عبر صدفة root.

راجع [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

السماح بفصل نقطة النهاية عند الحاجة.

راجع [WireGuard](/configuration/endpoint/wireguard/#on_demand) و[Tailscale](/configuration/endpoint/tailscale/#on_demand) و[عميل OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) و[OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

راجع [ملف التخزين المؤقت](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

تغييرات مهمة منذ 1.13:

* عودة عملاء iOS وtvOS إلى [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* إضافة دعم عميل وخادم OpenVPN **2**
* إضافة دعم عميل OpenConnect **3**
* إضافة دعم بروتوكول Snell **4**
* إضافة دعم إعادة التوجيه على الطبقة L3 وصادر bridge **5**
* إضافة دعم مساحة اسم الشبكة **6**
* تقديم خدمة sing-box API ولوحة التحكم (Dashboard) والتحكم عن بُعد **7**
* إضافة أمر `api` **8**
* إضافة خدمات USB/IP **9**
* إضافة خدمة Hysteria Realm ودعم اجتياز NAT لـ Hysteria2 **10**
* إضافة محاكاة بصمة Chrome QUIC وملف تعريف BBR وعشوائية فاصل القفز وتعتيم gecko لـ Hysteria2 **11**
* إضافة إجراء قاعدة DNS `evaluate` وحقول مطابقة الاستجابة وتقييم استجابات DNS المتوازي **12**
* أصبح `ip_version` و`query_type` ساريَي المفعول الآن أيضًا على عمليات بحث DNS الداخلية **13**
* تصحيح دلالات مطابقة مجموعات القواعد غير المعرّفة **14**
* إضافة ذاكرة التخزين المؤقت المتفائلة لـ DNS **15**
* إضافة خيارات مهلة استعلام DNS **16**
* إضافة خادم DNS من نوع mDNS وعنصر قاعدة DNS `preferred_by` **17**
* إضافة عنصري القاعدة `source_mac_address` و`source_hostname` **18**
* السماح بتخصيص وضع DNS في TUN واعتراض طلبات DNS الخاصة بالواجهة افتراضيًا **19**
* إضافة خيارات UDP NAT جديدة **20**
* إضافة دعم `sniff` للمطابقة المسبقة (Pre-match) **21**
* توحيد عميل HTTP **22**
* توحيد معلمات HTTP/2 وQUIC **23**
* إعادة هيكلة دعم ACME إلى نظام موفّر الشهادات **24**
* إضافة موفّرَي الشهادات Cloudflare Origin CA وTailscale **25**
* إضافة انتحال TLS (TLS spoof) **26**
* إضافة محركَي TLS لـ Windows وApple ومحرك HTTP لـ Apple **27**
* إضافة خادم Tailscale SSH ودعم Taildrop **28**
* إضافة دعم JSON Schema **29**
* إضافة دعم الوسوم المتعددة و`initial_path` إلى مجموعات القواعد **30**
* إضافة عنصر `package_name_regex` لقواعد التوجيه وDNS وقواعد Headless
* إضافة عنصرَي قاعدة DNS `query_client_subnet` و`query_dnssec` وخيار إجراء قاعدة DNS `remove_client_subnet`
* إضافة خيارات التشفير وMAC وخوارزميات تبادل المفاتيح لصادر SSH
* إضافة وارد cloudflared
* إضافة خيارَي TUN `include_mac_address` و`exclude_mac_address`
* إضافة خيار TLS `handshake_timeout`
* إضافة خيارَي `listen_port` و`accept_search_domain` لـ Tailscale
* الحفاظ على التعليقات أثناء التنسيق
* إزالة [الميزات المُهمَلة](/deprecated/) وفقًا للاتفاق
* تقديم [sing-box for Desktop](/clients/desktop/) لـ Windows وLinux **31**
* إضافة إصدار كسر الحماية (jailbreak) لـ iOS **32**
* Apple/Android/Desktop: إضافة الإكمال التلقائي لمحرر JSON، وتقرير الطاقة، وتشفير تصدير التقارير، وتحسينات أداة التحديث
* إضافة مسارات الإصدار beta وtesting وoldstable لحزم Linux وDocker **33**
* إيقاف دعم go1.24 **34**
* تحديث quic-go إلى v0.61.0
* تحديث gVisor إلى 20260727.0
* تحديث Tailscale إلى v1.102.1
* تحديث uTLS إلى v1.8.7
* تحديث NaiveProxy إلى v150.0.7871.63-2

**1**:

انتقل عملاء منصات Apple إلى حساب مطوّر Apple جديد، وأصبح عميلا iOS وtvOS متاحَين مجددًا على App Store باسم sing-box MT. يحتاج مستخدمو إصدار App Store السابق (sing-box VT) إلى تثبيت التطبيق الجديد.

بسبب قيود الصلاحيات (entitlements)، لم يعد SFM متاحًا على macOS App Store؛ استخدم [الإصدار المستقل](/clients/apple/#التنزيل-إصدار-macos-المستقل-download-macos-standalone-version) بدلًا منه. لا يتم توريث ملفاته الشخصية وإعداداته من التطبيق السابق، راجع [الترحيل](/migration/#ترحيل-بيانات-عميل-macos-المستقل-migrate-the-macos-standalone-client-data).

**2**:

تتوافق نقطتا النهاية الجديدتان [عميل OpenVPN](/configuration/endpoint/openvpn-client/) و[خادم OpenVPN](/configuration/endpoint/openvpn-server/) مع عملاء وخوادم OpenVPN القياسية، بما في ذلك وضع المفتاح الثابت (static-key)، وخوارزميات التشفير والملخصات القديمة، وفحوصات الشهادات المتوافقة مع OpenVPN، وخيارات عنونة النفق، وحساب MSS، ونوافذ منع الإعادة (replay windows)، والمؤقتات، وإعادة تفاوض TLS. يستخدم [خادم OpenVPN DNS](/configuration/dns/server/openvpn/) الجديد خيارات DNS المدفوعة من خوادم OpenVPN. وتتوفر مصادقة العميل التفاعلية عبر عملاء sing-box الرسوميين و[لوحة التحكم (Dashboard)](https://github.com/SagerNet/sing-box-dashboard).

**3**:

تدعم نقطة النهاية الجديدة [عميل OpenConnect](/configuration/endpoint/openconnect/) خوادم VPN من Cisco AnyConnect وGlobalProtect وFortinet وF5 وPulse Connect Secure وJuniper Network Connect، مع دعم تسجيل الدخول الموحد (SSO) لـ AnyConnect، وجلسات المصادقة الحالية، ومصادقة OIDC Bearer، وضغط AnyConnect، وفحص المضيف لـ Fortinet عبر [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). يستخدم [خادم OpenConnect DNS](/configuration/dns/server/openconnect/) الجديد محلّلات split-DNS المدفوعة. وتتوفر المصادقة التفاعلية عبر عملاء sing-box الرسوميين و[لوحة التحكم (Dashboard)](https://github.com/SagerNet/sing-box-dashboard).

**4**:

تعتقد Surge أن كون البروتوكول مغلق المصدر وغير منتشر يمكن أن يُبقي [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) خفيًا، لكن هذا بات مستحيلًا بالفعل في عام 2026؛ وبالنظر إلى أن Snell لا يزال يتمتع بمزايا لا تمتلكها بروتوكولات حركة المرور العشوائية الأخرى، مثل دعم تعدد الإرسال بدلالات TCP كاملة وتنوع خصائص حركة المرور، فقد [قمنا بتنفيذه بلغة Go](https://github.com/SagerNet/sing-snell) بدلًا من إعادة اختراع العجلة، بجميع الميزات باستثناء وكيل QUIC في v5، وبسلوك متطابق قدر الإمكان مع التنفيذ الرسمي، وبأداء يضاهيه على الأقل.

راجع [وارد Snell](/configuration/inbound/snell/) و[صادر Snell](/configuration/outbound/snell/).

**5**:

استنادًا إلى دعم وكيل ICMP الذي قُدّم في sing-box 1.13.0، يمكن الآن إعادة توجيه حركة مرور TCP وUDP من واردات الطبقة L3 (TUN وWireGuard وTailscale) مباشرة إلى نقاط نهاية WireGuard وTailscale على الطبقة L3، دون المرور بعملية التحويل من L3 إلى L4.

يُعد الصادر الجديد [`bridge`](/configuration/outbound/bridge/) النظير في الطبقة L3 لصادر `direct`: فهو يُعيد توجيه حركة مرور L3 (TCP وUDP وICMP) من TUN أو نقاط نهاية L3 أخرى مباشرة عبر واجهة شبكة. ويتطلب صلاحيات مرتفعة، وهو مدعوم على Linux وmacOS وWindows (عبر WinDivert) وAndroid بصلاحيات root وiOS المكسور الحماية (jailbroken). كما يعمل مع عنصر قاعدة التوجيه [`preferred_by`](/configuration/route/rule/#preferred_by).

راجع [المطابقة المسبقة (Pre-match)](/configuration/shared/pre-match/).

**6**:

يعرّف الخيار الجديد [`network_namespaces`](/configuration/network-namespace/) مساحات أسماء الشبكة على Linux للواردات والصادرات، ويُشار إليها بالوسم من حقل [`netns`](/configuration/inbound/tun/#netns) الجديد في TUN وحقلَي `netns` الحاليين في [حقول الاستماع](/configuration/shared/listen/#netns) و[حقول الاتصال](/configuration/shared/dial/#netns).

ينشئ النوع [`unshare`](/configuration/network-namespace/unshare/) مساحة الاسم عند بدء التشغيل دون الحاجة إلى صلاحيات root: يمكن لـ sing-box بدون صلاحيات root توفير واجهة TUN (بما في ذلك `auto_route` و`auto_redirect`) داخل مساحة اسم يمكن الدخول إليها باستخدام `nsenter`.

**7**:

[خدمة sing-box API](/configuration/service/api/) الجديدة هي خادم gRPC لمراقبة مثيل sing-box قيد التشغيل والتحكم فيه، حيث توفر الواجهة نفسها التي يستخدمها العملاء الرسوميون محليًا: حالة الخدمة، والسجلات، ومجموعات الصادرات (الاختيار واختبارات URL)، ووضع Clash، وتتبع الاتصالات، وأدوات مثل اختبارات جودة الشبكة، واختبارات STUN، وعمليات Tailscale. كما يمكنها تنزيل [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) وتحديثه وتقديمه مباشرة عبر مستمعها من خلال خيار [`dashboard`](/configuration/service/api/#dashboard).

يمكن للعملاء الرسوميين التحكم في مثيلات sing-box البعيدة التي تشغّل خدمة API. ويُعد [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) عميل ويب جديدًا لخدمة API، يوفر تجربة مماثلة تقريبًا للعملاء الرسوميين. ويتوفر مثيل عام على <http://sing-box-dashboard.sagernet.org> (الاختصار: dash.sing-box.app).

**8**:

الأمر الجديد `sing-box api` هو عميل سطر أوامر (CLI) لـ [خدمة API](/configuration/service/api/)، ويوفر العمليات نفسها المتاحة في العملاء الرسوميين ولوحة التحكم (Dashboard).

**9**:

تقوم خدمتا [خادم USB/IP](/configuration/service/usbip-server/) و[عميل USB/IP](/configuration/service/usbip-client/) الجديدتان بتصدير واستيراد أجهزة USB عبر بروتوكول [USB/IP](https://usbip.sourceforge.net/)، بالاعتماد على [sing-usbip](https://github.com/SagerNet/sing-usbip)، الذي يضيف التوصيل الساخن (hotplug) مع الحفاظ على التوافق التشغيلي مع USB/IP القياسي. يعمل تصدير الأجهزة المحلية المحددة في الإعدادات (`provider: default`) عبر سطر الأوامر (CLI) على Linux وWindows وmacOS ويتطلب صلاحيات مرتفعة (كما يحتاج macOS بالإضافة إلى ذلك إلى بناء CGO وتعطيل System Integrity Protection). ومع `provider: dynamic`، تُزوَّد الأجهزة بدلًا من ذلك أثناء التشغيل عبر خدمة API من خلال العملاء الرسوميين أو [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**10**:

[خدمة Hysteria Realm](/configuration/service/hysteria-realm/) الجديدة هي خدمة التقاء (rendezvous) لاجتياز NAT في Hysteria2. تقوم خوادم Hysteria2 الموجودة خلف NAT بالتسجيل في الـ realm عبر حقل الوارد الجديد [`realm`](/configuration/inbound/hysteria2/#realm)، ويتصل بها العملاء عبر الـ realm من خلال حقل الصادر الجديد [`realm`](/configuration/outbound/hysteria2/#realm). يقيّد [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) اتصالات realm بإصدار IP واحد، بينما يحافظ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) على تعيين منفذ UDP على البوابة المحلية عبر UPnP أو NAT-PMP.

**11**:

تحاكي اتصالات عميل Hysteria2 الآن مصافحة Chrome QUIC افتراضيًا، مما يجعل من الأصعب التعرف على حركة المرور عبر بصمة المصافحة. ونظرًا لأن Chrome لا يعلن عن دعم Ed25519، ستفشل المصافحة مع الخوادم التي تستخدم شهادات Ed25519؛ راجع [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

كما يضيف [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile)، و[`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max)، و`gecko` كنوع جديد لتعتيم حركة مرور QUIC إلى جانب `salamander`، مع إمكانية تهيئة [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) و[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

تُطابق حقول مطابقة الاستجابة ([`response_rcode`](/configuration/dns/rule/#response_rcode)، و[`response_answer`](/configuration/dns/rule/#response_answer)، و[`response_ns`](/configuration/dns/rule/#response_ns)، و[`response_extra`](/configuration/dns/rule/#response_extra)) استجابة DNS المُقيَّمة. وتُضبط هذه الحقول عبر الحقل الجديد [`match_response`](/configuration/dns/rule/#match_response) وتُعبّأ بواسطة إجراء قاعدة DNS سابق من نوع [`evaluate`](/configuration/dns/rule_action/#evaluate)؛ كما يمكن إرجاع الاستجابة المُقيَّمة مباشرةً عبر إجراء [`respond`](/configuration/dns/rule_action/#respond).

يمكن لإجراء `evaluate` تعيين `tag` لكل استجابة، مما يتيح تعايش عدة استجابات مُقيَّمة واختيارها عبر قواعد `match_response` موسومة. ويتيح الحقل الجديد [`race`](/configuration/dns/rule_action/#race) للقواعد المعتمدة على الاستجابة التنافس بالتوازي، بحيث تسري أول قاعدة مطابقة وتُلغى الاستعلامات المتبقية؛ كما يمكن لخيار `speculative` بدء استعلامات `evaluate` و`route` بينما لا تزال قواعد السباق قيد الانتظار.

يؤدي هذا إلى إهمال حقول تصفية العناوين القديمة (`ip_cidr` و`ip_is_private` بدون `match_response`) في قواعد DNS، وخيار `strategy` القديم في إجراء قاعدة DNS، وعنصر قاعدة DNS القديم `rule_set_ip_cidr_accept_empty`؛ وستُزال الثلاثة جميعها في sing-box 1.16.0. راجع [الترحيل](/migration/#ترحيل-حقول-تصفية-العناوين-إلى-مطابقة-الاستجابة-migrate-address-filter-fields-to-response-matching).

**13**:

أصبح `ip_version` و`query_type` في قواعد DNS، إلى جانب `query_type` في مجموعات القواعد المُشار إليها، ساريَي المفعول الآن على كل تقييم لقواعد DNS، بما في ذلك المطابقات الناتجة عن عمليات تحليل النطاقات الداخلية التي لا تستهدف خادم DNS محددًا (مثل إجراء قاعدة التوجيه `resolve` بدون تعيين `server`). ولم يعد الجمع بين هذه الحقول وأيٍّ من حقول DNS القديمة المُهمَلة في **12** ضمن نفس إعدادات DNS مدعومًا، ويُرفض عند بدء التشغيل. راجع [الترحيل](/migration/#تغييرات-سلوك-ip_version-وquery_type-في-قواعد-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

لطالما وُصفت مطابقة مجموعات القواعد بأنها مطابقة مدمجة: أي إن حقول قواعد مجموعة القواعد تُعدّ مدمجة في القاعدة المُشيرة إليها. ومع ذلك، لا يكون هذا الوصف بديهيًا إلا عندما تحتوي مجموعة القواعد على قاعدة `default` واحدة فقط بدون `invert`. تقتصر المطابقة المدمجة الآن على هذه الحالة تحديدًا؛ وأي مجموعة قواعد أخرى مُشار إليها تُطابق بصفتها `other field`، بحيث تتطابق عندما تتطابق أي قاعدة من قواعدها بمفردها. ونظرًا لأن السلوك السابق في الحالات المصحَّحة كان فعليًا غير معرّف وغير بديهي ويصعب فهمه، فإننا لا نعدّ هذا تغييرًا جذريًا — إلا بالنسبة للإعدادات التي كانت تعمل دون أن يفهم مؤلفها سبب عملها.

**15**:

تُعيد ذاكرة التخزين المؤقت المتفائلة لـ DNS استجابةً مخزّنةً منتهيةَ الصلاحية فورًا أثناء تحديثها في الخلفية، مما يقلل من زمن الاستجابة الطرفي للاستعلامات المتكررة. تُفعَّل عبر [`optimistic`](/configuration/dns/#optimistic) في خيارات DNS، ويمكن حفظها عبر عمليات إعادة التشغيل باستخدام خيار ملف التخزين المؤقت الجديد [`store_dns`](/configuration/experimental/cache-file/#store_dns). كما يتوفر حقل لكل استعلام [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) في إجراءات قواعد DNS وإجراء قاعدة التوجيه `resolve`.

يؤدي هذا إلى إهمال خيار DNS `independent_cache` وخيار ملف التخزين المؤقت `store_rdrc` (المُستبدَل بـ `store_dns`)؛ وسيُزال كلاهما في sing-box 1.16.0. راجع [الترحيل](/migration/#ترحيل-ذاكرة-dns-المؤقتة-المستقلة-migrate-independent-dns-cache).

**16**:

يضيف [`dns.timeout`](/configuration/dns/#timeout)، مع إمكانية التجاوز لكل استعلام عبر [إجراء قاعدة DNS](/configuration/dns/rule_action/#timeout) و[إجراء قاعدة التوجيه `resolve`](/configuration/route/rule_action/#timeout)، وحقل `timeout` في [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

يرسل [خادم mDNS DNS](/configuration/dns/server/mdns/) الجديد الاستعلامات عبر البث المتعدد (multicast) على الشبكة المحلية. كما يحلّ [خادم DNS المحلي](/configuration/dns/server/local/) الافتراضي النطاقات `*.local.` ومناطق البحث العكسي المحلية للرابط IPv4/IPv6، ويجيب الخيار الجديد [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) عن المضيفين ذوي التسمية الواحدة من [محلّل الجيران](/configuration/shared/neighbor/).

يطابق عنصر قاعدة DNS الجديد [`preferred_by`](/configuration/dns/rule/#preferred_by) النطاقات التي تعتبرها خوادم DNS المدرجة أسماءها المفضلة. أنواع الخوادم المدعومة هي `hosts` و`local` و`mdns` و`tailscale` و`openvpn` و`openconnect` و`resolved`.

**18**:

عناصر قواعد جديدة لمطابقة أجهزة الشبكة المحلية (LAN) حسب عنوان MAC واسم المضيف عبر [تحليل الجيران](/configuration/shared/neighbor/). مدعومة على Linux وmacOS، أو في العملاء الرسوميين على Android وmacOS.

راجع [قاعدة التوجيه](/configuration/route/rule/#source_mac_address) و[قاعدة DNS](/configuration/dns/rule/#source_mac_address).

**19**:

أُضيف [`dns_mode`](/configuration/inbound/tun/#dns_mode) و[`dns_address`](/configuration/inbound/tun/#dns_address) إلى وارد TUN. يضبط الوضع الافتراضي `hijack` الآن إعدادات DNS للواجهة بآلية النظام الأصلية (`systemd-resolved` على Linux وإعدادات DNS لكل واجهة على Windows ومنصات Apple)، ويهيّئ اعتراض طلبات DNS على مستوى النظام باستخدام قاعدة `iproute2` على Linux وDNAT عبر nftables عند تفعيل `auto_redirect` ومرشحات WFP على Windows عند تفعيل `strict_route`.

**20**:

تقوم حقول [UDP NAT](/configuration/shared/udp-nat/) الجديدة [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping) و[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) و[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) بتهيئة سلوكيات تعيين وتصفية NAT والحد الأقصى لعدد جلسات UDP NAT لواردات TUN وTProxy ونقطة نهاية WireGuard.

**21**:

يعمل إجراء `sniff` الآن في المطابقة المسبقة (Pre-match) لاتصالات UDP.

راجع [المطابقة المسبقة (Pre-match)](/configuration/shared/pre-match/#sniff).

**22**:

يعرّف خيار المستوى الأعلى الجديد [`http_clients`](/configuration/shared/http-client/) عملاء HTTP قابلين لإعادة الاستخدام (المحرك، والإصدار، وحقول الاتصال، وTLS، ومعلمات HTTP/2 وQUIC). وتقبل المكونات التي تجري طلبات HTTP صادرة — مجموعات القواعد البعيدة، وموفّرو شهادات ACME وCloudflare Origin CA، و`verify_client_url` في DERP — الآن كائن عميل HTTP مضمّنًا أو وسم إدخال من `http_clients`، لتحل محل حقول الاتصال وTLS التي كانت مضمّنة سابقًا في كل مكون.

يحدد [`route.default_http_client`](/configuration/route/#default_http_client) العميل الافتراضي لمجموعات القواعد البعيدة. أما السلوك الاحتياطي القديم (استخدام الصادر الافتراضي عندما يكون `http_clients` فارغًا تمامًا) فقد أصبح مُهمَلًا وسيُزال في sing-box 1.16.0، إلى جانب خيار مجموعة القواعد البعيدة القديم `download_detour`.

**23**:

أصبحت معلمات [HTTP/2](/configuration/shared/http2/) و[QUIC](/configuration/shared/quic/) مشتركة الآن عبر الصادرات المعتمدة على QUIC ([Hysteria](/configuration/outbound/hysteria/)، و[Hysteria2](/configuration/outbound/hysteria2/)، و[TUIC](/configuration/outbound/tuic/)) وعملاء HTTP الذين يشغّلون HTTP/2 أو HTTP/3.

يؤدي هذا إلى إهمال حقول الضبط في Hysteria v1 وهي `recv_window_conn` و`recv_window` و`recv_window_client` و`max_conn_client` و`disable_mtu_discovery`؛ وستُزال في sing-box 1.16.0.

**24**:

أصبحت خيارات ACME المضمّنة في TLS مُهمَلة واستُبدلت بنظام [موفّر الشهادات](/configuration/shared/certificate-provider/)، المُشار إليه عبر حقل TLS الجديد [`certificate_provider`](/configuration/shared/tls/#certificate_provider). يضيف موفّر [ACME](/configuration/shared/certificate-provider/acme/) خيارات `account_key` و`key_type` و`profile` (بما في ذلك شهادات عناوين IP) و`http_client`، كما حصل موفّرو [تحدي DNS-01](/configuration/shared/dns01_challenge/) على خيارات `ttl` و`propagation_delay` و`propagation_timeout` و`resolvers` و`override_domain`. راجع [الترحيل](/migration/#ترحيل-acme-المضمّن-إلى-موفّر-الشهادات-migrate-inline-acme-to-certificate-provider).

**25**:

راجع [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) و[Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

أُضيف حقلا TLS للصادر [`spoof`](/configuration/shared/tls/#spoof) و[`spoof_method`](/configuration/shared/tls/#spoof_method)، وحقلا إجراء قاعدة التوجيه [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). عند التفعيل، يُرسل ClientHello مزوّر يحمل SNI مدرجًا في القائمة البيضاء قبل المصافحة الحقيقية لخداع الأجهزة الوسيطة التي تصفي SNI. يتطلب `CAP_NET_RAW` + `CAP_NET_ADMIN` أو root على Linux وmacOS، وصلاحيات المسؤول (Administrator) على Windows (معمارية ARM64 غير مدعومة).

**27**:

توجّه القيمة الجديدة `windows` لحقل [`engine`](/configuration/shared/tls/#engine) في TLS للصادر مصافحة TLS عبر Schannel من خلال SSPI على Windows build 17763 أو أحدث.

وتوجّه القيمة الجديدة `apple` لحقل `engine` في TLS للصادر مصافحة TLS عبر `Network.framework`، كما توجّه القيمة الجديدة `apple` في [خيار `engine` لعميل HTTP](/configuration/shared/http-client/#engine) طلبات HTTP عبر `NSURLSession`.

**28**:

يشغّل الحقل الجديد [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) خادم Tailscale SSH على منفذ tailnet 22، مع التحكم في الوصول عبر قائمة SSH ACL في وحدة تحكم مسؤول Tailscale.

كما تدعم نقاط نهاية [Tailscale](/configuration/endpoint/tailscale/) الآن [Taildrop](https://tailscale.com/kb/1106/taildrop). تُخزَّن الملفات المستلمة في الدليل المُهيَّأ بواسطة [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)؛ ويمكن إرسال الملفات وإدارتها عبر العملاء الرسوميين أو لوحة التحكم (Dashboard) أو الأمر `sing-box api`.

**29**:

يوفر sing-box الآن [JSON Schema](/configuration/schema/) لإعداداته، مما يتيح الإكمال التلقائي والتحقق من الصحة في المحررات المتوافقة. يمكن تحديد المخطط المنشور مع الوثائق باستخدام حقل المستوى الأعلى الجديد `$schema`، بينما يولّد الأمر الجديد `sing-box schema` مخططًا يطابق الملف التنفيذي الحالي ووسوم البناء الخاصة به.

**30**:

يقبل حقل [`tag`](/configuration/rule-set/#tag) في مجموعة القواعد الآن قائمة من الوسوم لتعريف عدة مجموعات قواعد تتشارك الخيارات الأخرى دفعة واحدة، مع استبدال العنصر النائب `{tag}` في `path` أو `url` بكل وسم. ويوفر الخيار الجديد [`initial_path`](/configuration/rule-set/#initial_path) محتوى أوليًا لمجموعات القواعد البعيدة.

**31**:

يوفر عميل [sing-box for Desktop](/clients/desktop/) الجديد تجربة مماثلة لعملاء sing-box الرسوميين القياسيين الآخرين، وهو متاح لـ Windows 10+ (x64 / x86 / arm64) وLinux (x64 / arm64 / armv7l)، ويُوزَّع عبر [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

يتوفر إصدار جديد من عميل [sing-box for Apple](/clients/apple/) لنظام iOS مخصص للأجهزة مكسورة الحماية. يُوزَّع هذا الإصدار بصيغة `.deb` عبر [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) لأجهزة iOS 15.0+ التي تستخدم كسر الحماية من نوع rootless. وبخلاف نسختَي App Store وTestFlight، يمكنه تشغيل [خادم Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) على الجهاز ويدعم [مطابقة العمليات](/configuration/route/rule/#process_name) في قواعد التوجيه وقواعد DNS.

**33**:

تُنشر حزم Linux وصور Docker الآن في أربعة مسارات: `sing-box` / `latest` (الإصدار المستقر)، و`sing-box-beta` / `latest-beta` (الإصدار التجريبي المسبق المستقر)، و`sing-box-testing` / `latest-testing` (فرع الاختبار)، و`sing-box-oldstable` / `latest-oldstable` (الفرع المستقر السابق).

**34**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.14.0 استخدام Go 1.25 على الأقل.

#### 1.14.0-rc.5

* إصلاحات وتحسينات

#### 1.13.21

* إصلاحات وتحسينات

#### 1.14.0-rc.4

* إصلاحات وتحسينات

#### 1.13.20

* إصلاحات وتحسينات

#### 1.14.0-rc.2

* ترحيل عملاء منصات Apple إلى حساب مطوّر Apple جديد **1**
* إصلاحات وتحسينات

**1**:

بالنسبة لعميل macOS المستقل، لا يتم توريث الملفات الشخصية والإعدادات؛ راجع [الترحيل](/migration/#ترحيل-بيانات-عميل-macos-المستقل-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* إصلاحات وتحسينات

#### 1.13.19

* إصلاحات وتحسينات

#### 1.14.0-beta.16

* إصلاحات وتحسينات

#### 1.14.0-beta.15

* إضافة أمر `api` **1**
* إضافة دعم Taildrop **2**
* إضافة خيار `listen_port` إلى نقطة نهاية Tailscale
* إصلاحات وتحسينات

**1**:

الأمر الجديد `sing-box api` هو عميل سطر أوامر (CLI) لـ [خدمة API](/configuration/service/api/)، ويوفر العمليات نفسها المتاحة في العملاء الرسوميين ولوحة التحكم (Dashboard).

**2**:

تدعم نقاط نهاية [Tailscale](/configuration/endpoint/tailscale/) الآن [Taildrop](https://tailscale.com/kb/1106/taildrop)، وهي ميزة مشاركة الملفات في Tailscale. تُحفظ الملفات المُستلَمة في الدليل المُعدّ عبر الخيار الجديد [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` افتراضيًا). يمكن إرسال الملفات وإدارتها عبر العملاء الرسوميين أو لوحة التحكم (Dashboard) أو الأمر الجديد `sing-box api`.

#### 1.14.0-beta.14

* إصلاحات وتحسينات

#### 1.13.18

* تحديث naiveproxy إلى v150.0.7871.63-1
* إصلاحات وتحسينات

#### 1.14.0-beta.10

* إصلاحات وتحسينات

#### 1.14.0-beta.7

* إضافة محاكاة بصمة QUIC الخاصة بـ Chrome في Hysteria2 **1**
* تحديث quic-go إلى v0.61.0
* تحديث tailscale إلى v1.102.1
* تحديث gvisor إلى 20260727.0
* إصلاحات وتحسينات

**1**:

تحاكي اتصالات عميل Hysteria2 الآن مصافحة Chrome QUIC افتراضيًا، مما يجعل من الأصعب التعرف على حركة المرور عبر بصمة المصافحة. ونظرًا لأن Chrome لا يعلن عن دعم Ed25519، ستفشل المصافحة مع الخوادم التي تستخدم شهادات Ed25519؛ راجع [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* إزالة بيانات العميل الوصفية من طلبات AnyTLS افتراضيًا **1**
* تحديث naiveproxy إلى v150.0.7871.63-1
* إصلاحات وتحسينات

**1**:

اكتشفنا أن تنفيذ عميل AnyTLS يرفع بيانات وصفية **لا يستخدمها الخادم مفتوح المصدر**، وهناك تقارير عن مزوّدين يستخدمونها لتصنيف المستخدمين والتمييز ضدهم. نتركها الآن فارغة افتراضيًا ونتيح لك تخصيصها؛ راجع [بيانات العميل الوصفية في AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* إزالة بيانات العميل الوصفية من طلبات AnyTLS افتراضيًا **1**
* إصلاحات وتحسينات

**1**:

اكتشفنا أن تنفيذ عميل AnyTLS يرفع بيانات وصفية **لا يستخدمها الخادم مفتوح المصدر**، وهناك تقارير عن مزوّدين يستخدمونها لتصنيف المستخدمين والتمييز ضدهم. نتركها الآن فارغة افتراضيًا ونتيح لك تخصيصها؛ راجع [بيانات العميل الوصفية في AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* إصلاحات وتحسينات

#### 1.13.15

* إصلاحات وتحسينات

#### 1.14.0-beta.2

* إضافة دعم [JSON Schema](/configuration/schema/) **1**
* إصلاحات وتحسينات

**1**:

يوفّر sing-box الآن مخطط JSON Schema لإعداداته، مما يتيح الإكمال التلقائي والتحقق من الصحة في المحرّرات المتوافقة. يمكن اختيار المخطط المنشور مع الوثائق عبر الحقل الجديد في المستوى الأعلى `$schema`، بينما يولّد الأمر الجديد `sing-box schema` مخططًا يطابق الملف التنفيذي الحالي ووسوم البناء الخاصة به.

كما حسّنا تجربة محرّر JSON في العملاء الرسوميين على macOS وAndroid وWindows وLinux، وأضفنا دعم الإكمال التلقائي المعتمد على المخطط.

#### 1.14.0-beta.1

* تصحيح دلالات مطابقة مجموعات القواعد غير المعرّفة **1**
* إضافة دعم تقييم استجابات DNS المتوازي **2**
* إصلاحات وتحسينات

**1**:

لطالما وُصفت مطابقة مجموعات القواعد بأنها مطابقة مدمجة: أي إن حقول قواعد مجموعة القواعد تُعدّ مدمجة في القاعدة المُشيرة إليها. ومع ذلك، لا يكون هذا الوصف بديهيًا إلا عندما تحتوي مجموعة القواعد على قاعدة `default` واحدة فقط بدون `invert`. تقتصر المطابقة المدمجة الآن على هذه الحالة تحديدًا؛ وأي مجموعة قواعد أخرى مُشار إليها تُطابق بصفتها `other field`، بحيث تتطابق عندما تتطابق أي قاعدة من قواعدها بمفردها. ونظرًا لأن السلوك السابق في الحالات المصحَّحة كان فعليًا غير معرّف وغير بديهي ويصعب فهمه، فإننا لا نعدّ هذا تغييرًا جذريًا — إلا بالنسبة للإعدادات التي كانت تعمل دون أن يفهم مؤلفها سبب عملها.

**2**:

يمكن لإجراء [`evaluate`](/configuration/dns/rule_action/#evaluate) الآن تعيين `tag` لكل استجابة، مما يتيح تعايش عدة استجابات مُقيَّمة واختيارها عبر قواعد [`match_response`](/configuration/dns/rule/#match_response) موسومة. ويتيح الحقل الجديد [`race`](/configuration/dns/rule_action/#race) للقواعد المعتمدة على الاستجابة التنافس بالتوازي، بحيث تسري أول قاعدة مطابقة وتُلغى الاستعلامات المتبقية. ويمكن للخيار الجديد `speculative` بدء استعلامات `evaluate` و`route` بينما لا تزال قواعد التنافس قيد الانتظار، مما يقلّل زمن الاستجابة على حساب احتمال إجراء استعلامات غير مستخدمة.

#### 1.14.0-alpha.50

* تحسين التوافق التشغيلي مع OpenVPN **1**
* تحسين التوافق التشغيلي مع OpenConnect **2**
* إضافة دعم فحص المضيف في Fortinet **3**
* إصلاحات وتحسينات

**1**:

يتوافق عميل وخادم OpenVPN الآن مع مزيد من عمليات النشر القائمة عبر وضع المفتاح الثابت، وخوارزميات التشفير والتلخيص القديمة الإضافية، وفحوصات غرض الشهادة واستخدام المفتاح والاستخدام الموسّع للمفتاح وملف تعريف الشهادة المتوافقة مع OpenVPN. كما يدعمان مزيدًا من خيارات OpenVPN لعنونة النفق، وحساب MSS، ونوافذ منع إعادة الإرسال، والمؤقّتات، وإعادة التفاوض على TLS. ويمكن لـ [خادم DNS لـ OpenVPN](/configuration/dns/server/openvpn/) الجديد استخدام خيارات DNS الحديثة والقديمة التي تدفعها خوادم OpenVPN، بينما يمكن لخادم sing-box دفع كلا الشكلين.

**2**:

يدعم عميل OpenConnect الآن جلسات المصادقة القائمة، ومصادقة OIDC Bearer، وحقول هوية المنصة والهاتف المحمول الإضافية في AnyConnect، وضغط AnyConnect، وعناصر التحكم في MTU، وتوقيت DPD وإعادة الاتصال، وTCP keep alive، والثقة بشهادات TLS وتثبيت الشهادات. ويمكن لـ [خادم DNS لـ OpenConnect](/configuration/dns/server/openconnect/) الجديد استخدام محلّلات split-DNS المدفوعة، وكذلك المحلّلات العامة المدفوعة عند تفعيلها.

**3**:

يمكن لنقطة نهاية [عميل OpenConnect](/configuration/endpoint/openconnect/) الآن إرسال نتائج فحص المضيف في Fortinet باستخدام الخيار الجديد [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* إضافة دعم SSO لـ AnyConnect **1**
* إضافة دعم Linux لـ [تطبيق عميل سطح المكتب](/clients/desktop/) **2**
* إصلاحات وتحسينات

**1**:

تدعم نقطة نهاية [عميل OpenConnect](/configuration/endpoint/openconnect/) الآن مصادقة SSO (تسجيل الدخول الموحّد) لخوادم Cisco AnyConnect، وتتوفر عبر عملاء sing-box الرسوميين.

**2**:

أصبح عميل [sing-box for Desktop](/clients/desktop/) متاحًا الآن لنظام Linux (x64 / arm64 / armv7l) عبر [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* إضافة دعم عميل وخادم OpenVPN **1**
* إضافة دعم عميل OpenConnect **2**
* إصلاحات وتحسينات

**1**:

تتوافق نقطتا النهاية الجديدتان [عميل OpenVPN](/configuration/endpoint/openvpn-client/) و[خادم OpenVPN](/configuration/endpoint/openvpn-server/) مع عملاء وخوادم OpenVPN القياسية. وتتوفر مصادقة العميل التفاعلية عبر عملاء sing-box الرسوميين و[Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

تدعم نقطة النهاية الجديدة [عميل OpenConnect](/configuration/endpoint/openconnect/) خوادم VPN الخاصة بـ Cisco AnyConnect وGlobalProtect وFortinet وF5 وPulse Connect Secure وJuniper Network Connect. وتتوفر المصادقة التفاعلية عبر عملاء sing-box الرسوميين و[Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* إضافة دعم الوسوم المتعددة لمجموعات القواعد **1**
* إضافة خيارات UDP NAT جديدة **2**
* إصلاحات وتحسينات

**1**:

يقبل حقل [`tag`](/configuration/rule-set/#tag) في مجموعة القواعد الآن قائمة من الوسوم لتعريف عدة مجموعات قواعد تتشارك الخيارات الأخرى دفعة واحدة، مع استبدال العنصر النائب `{tag}` في `path` أو `url` بكل وسم.

**2**:

تقوم حقول [UDP NAT](/configuration/shared/udp-nat/) الجديدة [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping) و[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) و[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) بتهيئة سلوكيات تعيين وتصفية NAT والحد الأقصى لعدد جلسات UDP NAT لواردات TUN وTProxy ونقطة نهاية WireGuard.

#### 1.14.0-alpha.45

* تحسين تطبيق عميل Windows **1**
* إصلاحات وتحسينات

**1**:

يتضمن [عميل Windows](/clients/desktop/) الآن أداة تحديث، ويضيف دعم المشاركة الأصلية في Windows لملفات تعريف sing-box وملفات JSON، ويصلح طرفية Tailscale SSH. كما يمكن لـ [خادم Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) الآن فتح جلسات لأي مستخدم محلي في العميل الرسومي، بينما يظل عميل سطر الأوامر مقصورًا على المستخدم الذي يعمل sing-box بصلاحياته. بالإضافة إلى ذلك، تُرفض الإعدادات التي تستخدم صلاحيات غير مرتبطة بالشبكة افتراضيًا الآن؛ ويتوفر وضع غير آمن للسماح بها.

#### 1.14.0-alpha.44

* تقديم [تطبيق عميل Windows الجديد](/clients/desktop/) **1**
* إصلاحات وتحسينات

**1**:

يوفّر [عميل Windows](/clients/desktop/) الجديد تجربة مماثلة لعملاء sing-box الرسوميين القياسيين الآخرين، وهو متاح لنظام Windows 10+ (x64 / x86 / arm64)، ويُوزَّع كمثبّت عبر [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* إضافة دعم مساحة اسم الشبكة **1**
* إصلاحات وتحسينات

**1**:

يعرّف الخيار الجديد [`network_namespaces`](/configuration/network-namespace/) مساحات أسماء الشبكة على Linux للواردات والصادرات، ويُشار إليها بالوسم من حقل [`netns`](/configuration/inbound/tun/#netns) الجديد في TUN وحقلَي `netns` الحاليين في [حقول الاستماع](/configuration/shared/listen/#netns) و[حقول الاتصال](/configuration/shared/dial/#netns).

ينشئ النوع [`unshare`](/configuration/network-namespace/unshare/) مساحة الاسم عند بدء التشغيل دون الحاجة إلى صلاحيات root: يمكن لـ sing-box بدون صلاحيات root توفير واجهة TUN (بما في ذلك `auto_route` و`auto_redirect`) داخل مساحة اسم يمكن الدخول إليها باستخدام `nsenter`.

#### 1.14.0-alpha.42

* إصلاحات وتحسينات

#### 1.14.0-alpha.41

* إضافة الجسر (bridge) على Windows **1**
* إضافة دعم `preferred_by` لـ bridge **2**
* إضافة إمكانية تقييد إصدار IP في Hysteria2 Realm **3**
* إضافة تعيين المنافذ في Hysteria2 Realm **4**
* إصلاحات وتحسينات

**1**:

أصبح صادر [`bridge`](/configuration/outbound/bridge/) مدعومًا الآن على Windows، وهو مُنفَّذ عبر WinDivert ويتطلب صلاحيات المسؤول.

**2**:

يعمل صادر [`bridge`](/configuration/outbound/bridge/) الآن مع عنصر قاعدة التوجيه [`preferred_by`](/configuration/route/rule/#preferred_by). يُوصى باستخدام `preferred_by` كبوّابة في قاعدة `route`: فهو يطابق فقط في [المطابقة المسبقة (Pre-match)](/configuration/shared/pre-match/) ويستبعد العناوين المحلية غير القابلة للتوجيه.

**3**:

يقيّد حقل الوارد والصادر الجديد [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) اتصالات realm (STUN واختراق NAT ومسار QUIC الناتج) بإصدار IP واحد فقط.

**4**:

يحافظ حقل الوارد والصادر الجديد [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) على تعيين منفذ UDP على البوابة المحلية عبر UPnP أو NAT-PMP، مما يحسّن موثوقية اختراق NAT خلف البوابات التي تدعم ذلك.

#### 1.14.0-alpha.40

* إضافة صادر bridge **1**
* إصلاحات وتحسينات

**1**:

صادر `bridge` الجديد هو المقابل في الطبقة الثالثة (L3) لـ `direct`: فهو يعيد توجيه حركة مرور L3 (TCP وUDP وICMP) من واجهة TUN أو نقاط نهاية L3 أخرى مباشرة عبر واجهة شبكة، دون المرور بترجمة L3 إلى L4. يتطلب صلاحيات مرتفعة ويدعم Linux وmacOS وأجهزة Android ذات صلاحيات الجذر (rooted) وأجهزة iOS المكسورة الحماية (jailbroken).

راجع [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* إضافة دعم إعادة توجيه L3 **1**
* إصلاحات وتحسينات

**1**:

استنادًا إلى دعم وكيل ICMP الذي قُدّم في sing-box 1.13.0، يمكن الآن إعادة توجيه حركة مرور TCP وUDP من واردات الطبقة L3 (TUN وWireGuard وTailscale) مباشرة إلى نقاط نهاية WireGuard وTailscale على الطبقة L3، دون المرور بعملية التحويل من L3 إلى L4.

راجع [المطابقة المسبقة (Pre-match)](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* إضافة دعم بروتوكول Snell **1**
* إصلاحات وتحسينات

**1**:

تعتقد Surge أن كون البروتوكول مغلق المصدر وغير منتشر يمكن أن يُبقي [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) خفيًا، لكن هذا بات مستحيلًا بالفعل في عام 2026؛ وبالنظر إلى أن Snell لا يزال يتمتع بمزايا لا تمتلكها بروتوكولات حركة المرور العشوائية الأخرى، مثل دعم تعدد الإرسال بدلالات TCP كاملة وتنوع خصائص حركة المرور، فقد [قمنا بتنفيذه بلغة Go](https://github.com/SagerNet/sing-snell) بدلًا من إعادة اختراع العجلة، بجميع الميزات باستثناء وكيل QUIC في v5، وبسلوك متطابق قدر الإمكان مع التنفيذ الرسمي، وبأداء يضاهيه على الأقل.

راجع [وارد Snell](/configuration/inbound/snell/) و[صادر Snell](/configuration/outbound/snell/).

#### 1.13.14

* إصلاحات وتحسينات

#### 1.14.0-alpha.33

* إضافة إصدار كسر الحماية (jailbreak) لـ iOS **1**
* إصلاحات وتحسينات

**1**:

يتوفر إصدار جديد من عميل [sing-box for Apple](/clients/apple/) لنظام iOS مخصص للأجهزة مكسورة الحماية. يُوزَّع هذا الإصدار بصيغة `.deb` عبر [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) لأجهزة iOS 15.0+ التي تستخدم كسر الحماية من نوع rootless. وبخلاف نسختَي App Store وTestFlight، يمكنه تشغيل [خادم Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) على الجهاز ويدعم [مطابقة العمليات](/configuration/route/rule/#process_name) (`process_name` و`process_path` و`user` وغيرها) في قواعد التوجيه وقواعد DNS.

#### 1.14.0-alpha.32

* إضافة دعم لوحة التحكم لخدمة API **1**
* إضافة خدمة USB/IP **2**
* إصلاحات وتحسينات

**1**:

يمكن لـ [خدمة sing-box API](/configuration/service/api/) الآن تنزيل وتحديث وتقديم [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) مباشرة عبر مستمعها، ويُعدّ ذلك عبر الخيار الجديد [`dashboard`](/configuration/service/api/#dashboard).

**2**:

تصدّر الخدمتان الجديدتان [خادم USB/IP](/configuration/service/usbip-server/) و[عميل USB/IP](/configuration/service/usbip-client/) أجهزة USB وتستوردانها عبر بروتوكول [USB/IP](https://usbip.sourceforge.net/)، وهي مبنية على [sing-usbip](https://github.com/SagerNet/sing-usbip) الذي يضيف التوصيل الفوري (hotplug) مع الحفاظ على التوافق التشغيلي مع USB/IP القياسي. يعمل تصدير الأجهزة المحلية المُختارة في الإعدادات (`provider: default`) عبر واجهة سطر الأوامر على Linux وWindows وmacOS ويتطلب صلاحيات مرتفعة (كما يحتاج macOS بالإضافة إلى ذلك إلى بناء CGO وتعطيل حماية تكامل النظام System Integrity Protection). ومع `provider: dynamic`، تُزوَّد الأجهزة بدلًا من ذلك أثناء التشغيل عبر خدمة API بواسطة العملاء الرسوميين على macOS وAndroid أو عبر [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.31

* إصلاحات وتحسينات

#### 1.14.0-alpha.30

* تقديم خدمة sing-box API **1**
* Apple/Android: تقديم التحكم عن بُعد **2**
* تقديم sing-box Dashboard **3**
* إصلاحات وتحسينات

**1**:

[خدمة sing-box API](/configuration/service/api/) الجديدة هي خادم gRPC لمراقبة مثيل sing-box قيد التشغيل والتحكم فيه، وتكشف عن الواجهة نفسها التي يستخدمها العملاء الرسوميون محليًا: حالة الخدمة، والسجلات، ومجموعات الصادرات (الاختيار واختبارات URL)، ووضع Clash، وتتبّع الاتصالات، وأدوات مثل اختبارات جودة الشبكة واختبارات STUN وعمليات Tailscale.

**2**:

يمكن للعملاء الرسوميين لمنصات Apple وAndroid الآن التحكم في مثيلات sing-box البعيدة التي تشغّل خدمة API. وتُدار الخوادم البعيدة (عنوان URL والسر) من الإعدادات؛ ويمكن لصفحات لوحة التحكم والسجلات والاتصالات والمجموعات والأدوات حينها التبديل بين الخدمة المحلية والمثيلات البعيدة.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) هو عميل ويب جديد لخدمة API، يوفّر التجربة نفسها تقريبًا التي يقدّمها العملاء الرسوميون. يتوفر مثيل عام على <http://sing-box-dashboard.sagernet.org> (الاختصار: dash.sing-box.app).

#### 1.14.0-alpha.29

* إصلاحات وتحسينات

#### 1.13.13

* إصلاحات وتحسينات

#### 1.14.0-alpha.27

* إضافة خادم Tailscale SSH **1**
* إصلاحات وتحسينات

**1**:

يضيف حقل [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) إلى نقاط نهاية [Tailscale](/configuration/endpoint/tailscale/) لتشغيل خادم Tailscale SSH على منفذ tailnet رقم 22. يتم التحكم في الوصول عبر قائمة التحكم في الوصول SSH ACL في لوحة إدارة Tailscale، التي تربط كل اتصال بمستخدم محلي (يختلف السلوك باختلاف المنصة؛ ولا يدعم iOS وtvOS ذلك بعد). يمكن أن تكون القيمة `true` (ما يعادل `{ "enabled": true }`)، أو كائنًا يضبط بالإضافة إلى ذلك [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty) و[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) و[`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* إضافة تعمية gecko لـ Hysteria2 **1**
* إصلاحات وتحسينات

**1**:

يضيف `gecko` كنوع جديد لتعمية حركة مرور QUIC في [وارد Hysteria2](/configuration/inbound/hysteria2/#obfstype) و[صادره](/configuration/outbound/hysteria2/#obfstype)، إلى جانب `salamander` الموجود مسبقًا. ويدعم Gecko حقلي [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (القيمة الافتراضية 512) و[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (القيمة الافتراضية 1200) القابلين للضبط.

#### 1.14.0-alpha.25

* التراجع عن إهمال حقول الاتصال لنقطة نهاية Tailscale وإزالة `control_http_client` **1**
* إصلاحات وتحسينات

**1**:

تمت إزالة حقل `control_http_client` في نقاط نهاية [Tailscale](/configuration/endpoint/tailscale/) الذي قُدّم في `1.14.0-alpha.13`، كما تم التراجع عن إهمال [حقول الاتصال](/configuration/endpoint/tailscale/#حقول-الاتصال-dial-fields).

#### 1.13.12

* تحديث naiveproxy إلى v148.0.7778.96-1
* إصلاحات وتحسينات

#### 1.14.0-alpha.22

* إضافة خدمة Hysteria Realm ودعم اجتياز NAT لـ Hysteria2 **1**
* إصلاحات وتحسينات

**1**:

[خدمة Hysteria Realm](/configuration/service/hysteria-realm/) الجديدة هي خدمة التقاء (rendezvous) لاجتياز NAT في Hysteria2. تسجّل خوادم Hysteria2 الموجودة خلف NAT في الـ realm عبر حقل الوارد الجديد [`realm`](/configuration/inbound/hysteria2/#realm)، ويتصل العملاء بها عبر الـ realm من خلال حقل الصادر الجديد [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* السماح بتخصيص وضع DNS في TUN واعتراض طلبات DNS الخاصة بالواجهة افتراضيًا **1**
* إضافة خادم DNS لـ mDNS **2**
* إضافة عنصر قاعدة DNS `preferred_by` **3**
* إضافة تحليل أسماء المضيفين المعتمد على الجيران لخادم DNS المحلي **4**
* تحديث NaiveProxy إلى 148.0.7778.96-1
* إضافة مزيد من طرق انتحال TLS ودعم إجراءات قواعد التوجيه **5**
* إصلاحات وتحسينات

**1**:

أُضيف [`dns_mode`](/configuration/inbound/tun/#dns_mode) و[`dns_address`](/configuration/inbound/tun/#dns_address) إلى وارد TUN. يضبط الوضع الافتراضي `hijack` الآن إعدادات DNS للواجهة بآلية النظام الأصلية (`systemd-resolved` على Linux وإعدادات DNS لكل واجهة على Windows ومنصات Apple)، ويهيّئ اعتراض طلبات DNS على مستوى النظام باستخدام قاعدة `iproute2` على Linux وDNAT عبر nftables عند تفعيل `auto_redirect` ومرشحات WFP على Windows عند تفعيل `strict_route`.

**2**:

يرسل [خادم DNS لـ mDNS](/configuration/dns/server/mdns/) الجديد الاستعلامات عبر البث المتعدد (multicast) على الشبكة المحلية. كما يحلّل [خادم DNS المحلي](/configuration/dns/server/local/) الافتراضي نطاقات `*.local.` ومناطق التحليل العكسي للربط المحلي (link-local) لـ IPv4/IPv6.

**3**:

يطابق عنصر قاعدة DNS الجديد [`preferred_by`](/configuration/dns/rule/#preferred_by) النطاقات التي تعدّها خوادم DNS المدرجة أسماءها المفضّلة. أنواع الخوادم المدعومة هي `hosts` و`local` و`mdns` و`tailscale` و`resolved`. وقد جرى تحديث صفحات الأمثلة لـ [Tailscale](/configuration/dns/server/tailscale/) و[Hosts](/configuration/dns/server/hosts/) و[Resolved](/configuration/dns/server/resolved/) لاستخدام عنصر القاعدة هذا بدلًا من النمط السابق `evaluate` + `ip_accept_any` + `respond`.

**4**:

يضيف [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) إلى خادم DNS المحلي. تؤدي اللاحقات المدرجة (التي تبدأ كل منها بـ `.`) إلى الإجابة عن استعلامات A/AAAA للمضيفين ذوي التسمية الواحدة تحت تلك اللاحقات من [محلّل الجيران](/configuration/shared/neighbor/) بدلًا من الخادم المنبع (على سبيل المثال `[".", ".lan"]`).

**5**:

يضيف `wrong-ack` و`wrong-md5` و`wrong-timestamp` كـ [طرق انتحال](/configuration/shared/tls/#spoof_method)، ويضيف [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) إلى إجراءات قواعد التوجيه لإجراء انتحال TLS على مستوى القاعدة دون إعدادات TLS للصادر.

#### 1.14.0-alpha.20

* إصلاحات وتحسينات

#### 1.14.0-alpha.19

* الحفاظ على التعليقات أثناء التنسيق
* إضافة خيارات التشفير وMAC وخوارزميات تبادل المفاتيح لصادر SSH **1**
* إضافة خيارات مهلة استعلام DNS **2**
* إصلاحات وتحسينات

**1**:

راجع [SSH](/configuration/outbound/ssh/#cipher).

**2**:

يضيف [`dns.timeout`](/configuration/dns/#timeout)، مع إمكانية التجاوز لكل استعلام عبر [إجراء قاعدة DNS](/configuration/dns/rule_action/#timeout) و[إجراء قاعدة التوجيه `resolve`](/configuration/route/rule_action/#timeout)، وحقل `timeout` في [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* إضافة محرك Windows TLS **1**
* إصلاحات وتحسينات

**1**:

القيمة الجديدة `windows` لخيار [`engine`](/configuration/shared/tls/#engine) في TLS الصادر توجّه مصافحة TLS عبر Schannel من خلال SSPI. متاح فقط على Windows الإصدار 17763 أو أحدث (Windows 10 الإصدار 1809، أو Windows Server 2019، أو أحدث)؛ لا يتم التفاوض على TLS 1.3 إلا على Windows 11 أو Windows Server 2022 والأحدث.

#### 1.13.11

* إصلاح فشل باحث العمليات الذي ظهر في 1.13.9
* إصلاحات وتحسينات

#### 1.14.0-alpha.16

* إضافة دعم ملف تعريف ACME لشهادات عناوين IP **1**
* إصلاحات وتحسينات

**1**:

راجع [موفّر شهادات ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* إصلاح فشل باحث العمليات الذي ظهر في 1.13.9

#### 1.14.0-alpha.15

* إضافة دعم نطاق البحث لـ Tailscale DNS **1**
* إصلاحات وتحسينات

**1**:

راجع [خادم Tailscale DNS](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* إصلاحات وتحسينات

#### 1.14.0-alpha.13

* توحيد عميل HTTP **1**
* إضافة محركات Apple HTTP وTLS **2**
* توحيد معلمات HTTP/2 وQUIC **3**
* إضافة انتحال TLS (TLS spoof) **4**
* إصلاحات وتحسينات

**1**:

يُعرّف الخيار الجديد على المستوى الأعلى [`http_clients`](/configuration/shared/http-client/) عملاء HTTP قابلين لإعادة الاستخدام (المحرك، والإصدار، والمُتّصل، وTLS، ومعاملات HTTP/2 وQUIC). أصبحت المكوّنات التي تُجري طلبات HTTP صادرة — مجموعات القواعد البعيدة، وموفّرو شهادات ACME وCloudflare Origin CA، و`verify_client_url` في DERP، و`control_http_client` في Tailscale — تقبل الآن كائن عميل HTTP مضمّناً أو وسم إدخال من `http_clients`، لتحلّ محل حقول الاتصال وTLS التي كانت مضمّنة سابقاً في كل مكوّن.

يُحدّد [`route.default_http_client`](/configuration/route/#default_http_client) عميل HTTP الافتراضي لمجموعات القواعد البعيدة؛ وإذا كان فارغاً، يُستخدم أول إدخال في `http_clients`. تم إهمال السلوك الاحتياطي القديم (استخدام الصادر الافتراضي عندما يكون `http_clients` فارغاً تماماً) وستتم إزالته في sing-box 1.16.0، إلى جانب الخيار القديم `download_detour` في مجموعات القواعد البعيدة وحقول الاتصال القديمة في نقاط نهاية Tailscale.

**2**:

يتوفّر محرك `apple` جديد على منصات Apple في موضعين مستقلين:

* [خيار `engine` لعميل HTTP](/configuration/shared/http-client/#engine) — يوجّه طلبات HTTP عبر `NSURLSession`.
* خيار [`engine`](/configuration/shared/tls/#engine) لـ TLS الصادر — يوجّه مصافحة TLS عبر `Network.framework` لاتصالات عميل TCP TLS المباشرة.

لكلا المحركين قيود خاصة بالمنصة موثّقة في كل حقل.

**3**:

أصبحت معاملات [HTTP/2](/configuration/shared/http2/) و[QUIC](/configuration/shared/quic/) (`idle_timeout`، و`keep_alive_period`، و`stream_receive_window`، و`connection_receive_window`، و`max_concurrent_streams`، و`initial_packet_size`، و`disable_path_mtu_discovery`) مشتركة الآن عبر الصادرات المعتمدة على QUIC ([Hysteria](/configuration/outbound/hysteria/)، و[Hysteria2](/configuration/outbound/hysteria2/)، و[TUIC](/configuration/outbound/tuic/)) وعملاء HTTP الذين يعملون ببروتوكول HTTP/2 أو HTTP/3.

يؤدي هذا إلى إهمال حقول الضبط في Hysteria v1 وهي `recv_window_conn` و`recv_window` و`recv_window_client` و`max_conn_client` و`disable_mtu_discovery`؛ وستُزال في sing-box 1.16.0.

**4**:

تمت إضافة حقلي [`spoof`](/configuration/shared/tls/#spoof) و[`spoof_method`](/configuration/shared/tls/#spoof_method) في TLS الصادر. عند التفعيل، يتم إرسال ClientHello مزوّر يحمل SNI مدرجاً في القائمة البيضاء قبل المصافحة الحقيقية لخداع الأجهزة الوسيطة التي تُرشّح SNI. يتطلب ذلك `CAP_NET_RAW` + `CAP_NET_ADMIN` أو صلاحيات root على Linux وmacOS، وصلاحيات المسؤول (Administrator) على Windows (معمارية ARM64 غير مدعومة). يتم رفض أسماء الخوادم التي تكون عناوين IP حرفية.

#### 1.14.0-alpha.12

* إصلاح وجوب إرجاع خادم fake-ip DNS للحالة SUCCESS عندما لا يكون نوع العنوان مُعدّاً
* إصلاحات وتحسينات

#### 1.13.8

* تحديث naiveproxy إلى v147.0.7727.49-1
* إصلاح وجوب إرجاع خادم fake-ip DNS للحالة SUCCESS عندما لا يكون نوع العنوان مُعدّاً
* إصلاحات وتحسينات

#### 1.14.0-alpha.11

* إضافة ذاكرة التخزين المؤقت المتفائلة لـ DNS **1**
* تحديث NaiveProxy إلى 147.0.7727.49
* إصلاحات وتحسينات

**1**:

تُعيد ذاكرة التخزين المؤقت المتفائلة لـ DNS استجابةً مخزّنةً منتهيةَ الصلاحية فورًا أثناء تحديثها في الخلفية، مما يقلل من زمن الاستجابة الطرفي للاستعلامات المتكررة. تُفعَّل عبر [`optimistic`](/configuration/dns/#optimistic) في خيارات DNS، ويمكن حفظها عبر عمليات إعادة التشغيل باستخدام خيار ملف التخزين المؤقت الجديد [`store_dns`](/configuration/experimental/cache-file/#store_dns). كما يتوفر حقل لكل استعلام [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) في إجراءات قواعد DNS وإجراء قاعدة التوجيه `resolve`.

يؤدي هذا إلى إهمال خيار DNS `independent_cache` وخيار ملف التخزين المؤقت `store_rdrc` (المُستبدَل بـ `store_dns`)؛ وسيُزال كلاهما في sing-box 1.16.0. راجع [الترحيل](/migration/#ترحيل-ذاكرة-dns-المؤقتة-المستقلة-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* إضافة إجراء قاعدة DNS `evaluate` وحقول مطابقة الاستجابة **1**
* أصبح `ip_version` و`query_type` ساريَي المفعول الآن أيضًا على عمليات بحث DNS الداخلية **2**
* إضافة عنصر `package_name_regex` لقواعد التوجيه وDNS وقواعد Headless **3**
* إضافة وارد cloudflared **4**
* إصلاحات وتحسينات

**1**:

تُطابق حقول مطابقة الاستجابة ([`response_rcode`](/configuration/dns/rule/#response_rcode)، و[`response_answer`](/configuration/dns/rule/#response_answer)، و[`response_ns`](/configuration/dns/rule/#response_ns)، و[`response_extra`](/configuration/dns/rule/#response_extra)) استجابة DNS المُقيَّمة. وتُضبط هذه الحقول عبر الحقل الجديد [`match_response`](/configuration/dns/rule/#match_response) وتُعبّأ بواسطة إجراء قاعدة DNS سابق من نوع [`evaluate`](/configuration/dns/rule_action/#evaluate)؛ كما يمكن إرجاع الاستجابة المُقيَّمة مباشرةً عبر إجراء [`respond`](/configuration/dns/rule_action/#respond).

يؤدي هذا إلى إهمال حقول تصفية العناوين القديمة (`ip_cidr` و`ip_is_private` بدون `match_response`) في قواعد DNS، وخيار `strategy` القديم في إجراء قاعدة DNS، وعنصر قاعدة DNS القديم `rule_set_ip_cidr_accept_empty`؛ وستُزال الثلاثة جميعها في sing-box 1.16.0. راجع [الترحيل](/migration/#ترحيل-حقول-تصفية-العناوين-إلى-مطابقة-الاستجابة-migrate-address-filter-fields-to-response-matching).

**2**:

أصبح `ip_version` و`query_type` في قواعد DNS، إلى جانب `query_type` في مجموعات القواعد المُشار إليها، يسريان الآن على كل تقييم لقاعدة DNS، بما في ذلك المطابقات الناتجة عن عمليات تحليل النطاقات الداخلية التي لا تستهدف خادم DNS محدداً (على سبيل المثال إجراء قاعدة التوجيه `resolve` بدون تعيين `server`). لم يعد الجمع بين هذه الحقول وأي من حقول DNS القديمة المُهمَلة في **1** ضمن نفس إعدادات DNS مدعوماً ويتم رفضه عند بدء التشغيل. راجع [الترحيل](/migration/#تغييرات-سلوك-ip_version-وquery_type-في-قواعد-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

راجع [قاعدة التوجيه](/configuration/route/rule/#package_name_regex) و[قاعدة DNS](/configuration/dns/rule/#package_name_regex) و[قاعدة Headless](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

راجع [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* إصلاحات وتحسينات

#### 1.13.6

* إصلاحات وتحسينات

#### 1.14.0-alpha.8

* إضافة ملف تعريف BBR وعشوائية فترة القفز لـ Hysteria2 **1**
* إصلاحات وتحسينات

**1**:

راجع [وارد Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) و[صادر Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* إصلاحات وتحسينات

#### 1.14.0-alpha.7

* إصلاحات وتحسينات

#### 1.13.4

* إصلاحات وتحسينات

#### 1.14.0-alpha.4

* إعادة هيكلة دعم ACME إلى نظام موفّر الشهادات **1**
* إضافة موفّر شهادات Cloudflare Origin CA **2**
* إضافة موفّر شهادات Tailscale **3**
* إصلاحات وتحسينات

**1**:

راجع [موفّر الشهادات](/configuration/shared/certificate-provider/) و[الترحيل](/migration/#ترحيل-acme-المضمّن-إلى-موفّر-الشهادات-migrate-inline-acme-to-certificate-provider).

**2**:

راجع [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

راجع [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* إضافة حزم APK لـ OpenWrt وAlpine إلى الإصدار **1**
* توسيع التوافق ليشمل macOS 10.13 High Sierra **2**
* خدمة OCM: إضافة دعم WebSocket لواجهة Responses API **3**
* إصلاحات وتحسينات

**1**:

تستخدم ملفات APK الخاصة بـ Alpine الكلمة `linux` في اسم الملف للتمييز عن حزم APK الخاصة بـ OpenWrt التي تستخدم البادئة `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

أصبحت الملفات التنفيذية القديمة لـ macOS (التي تحمل اللاحقة `-legacy-macos-10.13`) تدعم الآن macOS 10.13 High Sierra، وهي مبنية باستخدام Go 1.25 مع تصحيحات من [SagerNet/go](https://github.com/SagerNet/go).

**3**:

راجع [OCM](/configuration/service/ocm).

#### 1.12.24

* إصلاحات وتحسينات

#### 1.14.0-alpha.2

* إضافة حزم APK لـ OpenWrt وAlpine إلى الإصدار **1**
* توسيع التوافق ليشمل macOS 10.13 High Sierra **2**
* خدمة OCM: إضافة دعم WebSocket لواجهة Responses API **3**
* إصلاحات وتحسينات

**1**:

تستخدم ملفات APK الخاصة بـ Alpine الكلمة `linux` في اسم الملف للتمييز عن حزم APK الخاصة بـ OpenWrt التي تستخدم البادئة `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

أصبحت الملفات التنفيذية القديمة لـ macOS (التي تحمل اللاحقة `-legacy-macos-10.13`) تدعم الآن macOS 10.13 High Sierra، وهي مبنية باستخدام Go 1.25 مع تصحيحات من [SagerNet/go](https://github.com/SagerNet/go).

**3**:

راجع [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* إضافة عنصري القاعدة `source_mac_address` و`source_hostname` **1**
* إضافة خيارَي TUN `include_mac_address` و`exclude_mac_address` **2**
* تحديث NaiveProxy إلى 145.0.7632.159 **3**
* إصلاحات وتحسينات

**1**:

عنصرا قاعدة جديدان لمطابقة أجهزة الشبكة المحلية (LAN) حسب عنوان MAC واسم المضيف من خلال تحليل عناوين الجيران. تتوفر هذه الميزة على Linux وmacOS وفي العملاء الرسوميين على Android وmacOS.

راجع [قاعدة التوجيه](/configuration/route/rule/#source_mac_address) و[قاعدة DNS](/configuration/dns/rule/#source_mac_address) و[تحليل الجيران](/configuration/shared/neighbor/).

**2**:

تقييد الأجهزة أو استبعادها من توجيه TUN حسب عنوان MAC. مدعوم فقط على Linux عند تفعيل `auto_route` و`auto_redirect`.

راجع [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

هذا ليس تحديثاً رسمياً من NaiveProxy. بدلاً من ذلك، هو تحديث لقاعدة شيفرة Chromium يُشرف عليه Project S.

#### 1.13.2

* إصلاحات وتحسينات

#### 1.13.1

* إصلاحات وتحسينات

#### 1.12.14

* نقل إصلاحات من إصدارات أحدث

#### 1.13.0

تغييرات مهمة منذ 1.12:

* إضافة صادر NaiveProxy **1**
* إضافة دعم المطابقة المسبقة (Pre-match) لـ `auto_redirect` **2**
* تحسين `auto_redirect` **3**
* إضافة خيار شهادة Chrome Root Store **4**
* إضافة خيارات جديدة لموفّري تحدي ACME DNS-01 **5**
* إضافة دعم حالة Wi-Fi لأنظمة Linux وWindows **6**
* إضافة تفضيلات المنحنيات، وبصمة المفتاح العام المثبّتة SHA256، وmTLS، و`query_server_name` لـ ECH في خيارات TLS **7**
* إضافة دعم kTLS **8**
* إضافة دعم وكيل ICMP echo (ping) **9**
* إضافة عناصر القاعدة `interface_address` و`network_interface_address` و`default_interface_address` **10**
* إضافة عنصر قاعدة التوجيه `preferred_by` **11**
* تحسين خادم DNS `local` **12**
* إضافة خيارات `disable_tcp_keep_alive` و`tcp_keep_alive` و`tcp_keep_alive_interval` لحقول الاستماع وحقول الاتصال **13**
* إضافة خيار `bind_address_no_port` لحقول الاتصال **14**
* إضافة خيارات واجهة النظام وخادم الترحيل وإعلان الوسوم لنقطة نهاية Tailscale **15**
* إضافة خدمة Claude Code Multiplexer **16**
* إضافة خدمة OpenAI Codex Multiplexer **17**
* Apple/Android: إعادة هيكلة الواجهة الرسومية (GUI)
* Apple/Android: إضافة دعم مشاركة الإعدادات عبر [QRS](https://github.com/qifi-dev/qrs)
* Android: إضافة دعم مقاومة اكتشاف VPN عبر Xposed
* إيقاف دعم go1.23 **18**
* إيقاف دعم Android 5.0 **19**
* تحديث uTLS إلى v1.8.2 **20**
* تحديث quic-go إلى v0.59.0
* تحديث gVisor إلى v20250811
* تحديث Tailscale إلى v1.92.4

**1**:

يدعم صادر NaiveProxy الآن QUIC وECH وUDP عبر TCP، ويتيح تخصيص آلية التحكم في ازدحام QUIC.

متاح فقط على منصات Apple وAndroid وWindows وبعض معماريات Linux. يتضمن كل إصدار لنظام Windows الملف `libcronet.dll` — تأكد من وجود هذا الملف في نفس المجلد مع `sing-box.exe` أو في مجلد مدرج في `PATH`.

راجع [صادر NaiveProxy](/configuration/outbound/naive/).

**2**:

يتيح لك `auto_redirect` الآن تجاوز sing-box للاتصالات استناداً إلى قواعد التوجيه.

تم تقديم إجراء قاعدة جديد `bypass` لدعم هذه الميزة. عند المطابقة أثناء المطابقة المسبقة (Pre-match)، سيتجاوز الاتصال sing-box ويتصل مباشرةً.

تتطلب هذه الميزة نظام Linux مع تفعيل `auto_redirect`.

راجع [المطابقة المسبقة (Pre-match)](/configuration/shared/pre-match/) و[إجراء القاعدة](/configuration/route/rule_action/#bypass).

**3**:

يرفض `auto_redirect` الآن اتصالات MPTCP افتراضياً لإصلاح مشكلات التوافق. يمكنك تغييره ليتجاوز sing-box عبر الخيار الجديد `exclude_mptcp`.

يُضيف قاعدة iproute2 احتياطية يتم فحصها بعد القواعد الافتراضية للنظام (32766: main، 32767: default)، مما يضمن توجيه حركة المرور إلى جدول sing-box عند عدم العثور على مسار في جداول النظام. يمكن تخصيص فهرس القاعدة عبر `auto_redirect_iproute2_fallback_rule_index` (الافتراضي: 32768).

راجع [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

يُضيف `chrome` كخيار جديد لمخزن الشهادات إلى جانب `mozilla`. يقوم كلا المخزنين بتصفية شهادات المراجع المصدّقة (CA) الصينية.

راجع [الشهادة](/configuration/certificate/#store).

**5**:

راجع [تحدي DNS-01](/configuration/shared/dns01_challenge/).

**6**:

يمكن لـ sing-box الآن مراقبة حالة Wi-Fi على Linux وWindows لتفعيل قواعد التوجيه المستندة إلى `wifi_ssid` و`wifi_bssid`.

راجع [حالة Wi-Fi](/configuration/shared/wifi-state/).

**7**:

راجع [TLS](/configuration/shared/tls/).

**8**:

يُضيف خياري `kernel_tx` و`kernel_rx` لوارد TLS. يُفعّل تفريغ TLS على مستوى النواة عبر `splice(2)` على Linux 5.1+ مع TLS 1.3.

راجع [TLS](/configuration/shared/tls/).

**9**:

يمكن لـ sing-box الآن تمرير طلبات ICMP echo (ping) عبر الوكيل. يتوفر نوع شبكة جديد `icmp` لقواعد التوجيه. مدعوم من واردات TUN وWireGuard وTailscale إلى صادرات Direct وWireGuard وTailscale. يمكن لإجراء `reject` أيضاً الرد على طلبات ICMP echo.

**10**:

عناصر قاعدة جديدة للمطابقة استناداً إلى عناوين IP للواجهات، متاحة في قواعد التوجيه وقواعد DNS ومجموعات القواعد.

**11**:

يطابق المسارات المفضّلة للصادرات. لـ Tailscale: نطاقات MagicDNS وعناوين IP المسموح بها للأقران. لـ WireGuard: عناوين IP المسموح بها للأقران.

**12**:

يستخدم خادم DNS `local` الآن التحليل الأصلي للمنصة: `getaddrinfo`/libresolv على منصات Apple، وsystemd-resolved DBus على Linux. يتوفر خيار جديد `prefer_go` لإلغاء استخدامه.

راجع [خادم DNS المحلي](/configuration/dns/server/local/).

**13**:

تغيّرت فترة الانتظار الافتراضية قبل أول فحص لإبقاء اتصال TCP نشطًا من 10 دقائق إلى 5 دقائق.

راجع [حقول الاتصال](/configuration/shared/dial/#tcp_keep_alive).

**14**:

يُضيف دعم خيار مقبس Linux `IP_BIND_ADDRESS_NO_PORT` عند الربط الصريح بعنوان مصدر.

يتيح ذلك إعادة استخدام منفذ المصدر نفسه لعدة اتصالات، مما يحسّن قابلية التوسع في سيناريوهات الوكيل ذات التزامن العالي.

راجع [حقول الاتصال](/configuration/shared/dial/#bind_address_no_port).

**15**:

يمكن لنقطة نهاية Tailscale الآن إنشاء واجهة TUN للنظام لمعالجة حركة المرور مباشرةً. خياران جديدان `relay_server_port` و`relay_server_static_endpoints` لاتصالات الترحيل الواردة. خيار جديد `advertise_tags` لإعلان وسوم ACL.

راجع [نقطة نهاية Tailscale](/configuration/endpoint/tailscale/).

**16**:

تتيح لك خدمة CCM (Claude Code Multiplexer) الوصول إلى اشتراك Claude Code المحلي الخاص بك عن بُعد من خلال رموز مخصصة، مما يُلغي الحاجة إلى مصادقة OAuth على العملاء البعيدين.

راجع [CCM](/configuration/service/ccm).

**17**:

راجع [OCM](/configuration/service/ocm).

**18**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.13.0 استخدام Go 1.24 على الأقل.

**19**:

نظراً لصعوبات الصيانة، سيكون sing-box 1.13.0 آخر إصدار يدعم Android 5.0، وذلك فقط عبر نسخة قديمة منفصلة (باللاحقة `-legacy-android-5`).

بالنسبة للملفات التنفيذية المستقلة، تم رفع الحد الأدنى لإصدار Android إلى Android 6.0، لأن Termux يتطلب Android 7.0 أو أحدث.

**20**:

يُصلح هذا التحديث امتداد الحشو (padding extension) المفقود لبصمات Chrome 120+.

كما تم تحديث التوثيق بتحذير حول ثغرات البصمة في uTLS. لا يُنصح باستخدام uTLS لتجاوز الرقابة بسبب قيود معمارية جوهرية؛ استخدم NaiveProxy بدلاً من ذلك لمقاومة بصمة TLS.

#### 1.12.23

* إصلاحات وتحسينات

#### 1.13.0-rc.5

* إضافة دعم `mipsle` و`mips64le` و`riscv64` و`loong64` لصادر NaiveProxy

#### 1.12.22

* إصلاحات وتحسينات

#### 1.13.0-rc.3

* إصلاحات وتحسينات

#### 1.12.21

* إصلاحات وتحسينات

#### 1.13.0-rc.2

* إصلاحات وتحسينات

#### 1.12.20

* إصلاحات وتحسينات

#### 1.13.0-rc.1

* إصلاحات وتحسينات

#### 1.12.19

* إصلاحات وتحسينات

#### 1.13.0-beta.8

* إضافة قاعدة توجيه احتياطية لـ `auto_redirect` **1**
* إصلاحات وتحسينات

**1**:

يُضيف قاعدة iproute2 احتياطية يتم فحصها بعد القواعد الافتراضية للنظام (32766: main، 32767: default)، مما يضمن توجيه حركة المرور إلى جدول sing-box عند عدم العثور على مسار في جداول النظام.

يمكن تخصيص فهرس القاعدة عبر `auto_redirect_iproute2_fallback_rule_index` (الافتراضي: 32768).

#### 1.12.18

* إضافة قاعدة توجيه احتياطية لـ `auto_redirect` **1**
* إصلاحات وتحسينات

**1**:

يُضيف قاعدة iproute2 احتياطية يتم فحصها بعد القواعد الافتراضية للنظام (32766: main، 32767: default)، مما يضمن توجيه حركة المرور إلى جدول sing-box عند عدم العثور على مسار في جداول النظام.

يمكن تخصيص فهرس القاعدة عبر `auto_redirect_iproute2_fallback_rule_index` (الافتراضي: 32768).

#### 1.13.0-beta.6

* تحديث uTLS إلى v1.8.2 **1**
* إصلاحات وتحسينات

**1**:

يُصلح هذا التحديث امتداد الحشو (padding extension) المفقود لبصمات Chrome 120+.

كما تم تحديث التوثيق بتحذير حول ثغرات البصمة في uTLS. لا يُنصح باستخدام uTLS لتجاوز الرقابة بسبب قيود معمارية جوهرية؛ استخدم NaiveProxy بدلاً من ذلك لمقاومة بصمة TLS.

#### 1.12.17

* تحديث uTLS إلى v1.8.2 **1**
* إصلاحات وتحسينات

**1**:

يُصلح هذا التحديث امتداد الحشو (padding extension) المفقود لبصمات Chrome 120+.

كما تم تحديث التوثيق بتحذير حول ثغرات البصمة في uTLS. لا يُنصح باستخدام uTLS لتجاوز الرقابة بسبب قيود معمارية جوهرية؛ استخدم NaiveProxy بدلاً من ذلك لمقاومة بصمة TLS.

#### 1.13.0-beta.5

* إصلاحات وتحسينات

#### 1.12.16

* إصلاحات وتحسينات

#### 1.13.0-beta.4

* Apple/Android: إضافة دعم مشاركة الإعدادات عبر [QRS](https://github.com/qifi-dev/qrs)
* Android: إضافة دعم مقاومة اكتشاف VPN عبر Xposed
* تحديث quic-go إلى v0.59.0
* إصلاحات وتحسينات

#### 1.13.0-beta.2

* إضافة خيار `bind_address_no_port` لحقول الاتصال **1**
* إصلاحات وتحسينات

**1**:

يُضيف دعم خيار مقبس Linux `IP_BIND_ADDRESS_NO_PORT` عند الربط الصريح بعنوان مصدر.

يتيح ذلك إعادة استخدام منفذ المصدر نفسه لعدة اتصالات، مما يحسّن قابلية التوسع في سيناريوهات الوكيل ذات التزامن العالي.

راجع [حقول الاتصال](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* إضافة دعم واجهة النظام لنقطة نهاية Tailscale **1**
* إصلاحات وتحسينات

**1**:

يمكن لنقطة نهاية Tailscale الآن إنشاء واجهة TUN للنظام لمعالجة حركة المرور مباشرةً.

راجع [نقطة نهاية Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* إصلاحات وتحسينات

#### 1.13.0-alpha.36

* خفض إصدار quic-go إلى v0.57.1
* إصلاحات وتحسينات

#### 1.13.0-alpha.35

* إضافة دعم المطابقة المسبقة (Pre-match) لـ `auto_redirect` **1**
* إصلاحات وتحسينات

**1**:

يتيح لك `auto_redirect` الآن تجاوز sing-box للاتصالات استناداً إلى قواعد التوجيه.

تم تقديم إجراء قاعدة جديد `bypass` لدعم هذه الميزة. عند المطابقة أثناء المطابقة المسبقة (Pre-match)، سيتجاوز الاتصال sing-box ويتصل مباشرةً.

تتطلب هذه الميزة نظام Linux مع تفعيل `auto_redirect`.

راجع [المطابقة المسبقة (Pre-match)](/configuration/shared/pre-match/) و[إجراء القاعدة](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* إضافة خيار شهادة Chrome Root Store **1**
* إضافة خيارات جديدة لموفّري تحدي ACME DNS-01 **2**
* إضافة دعم حالة Wi-Fi لأنظمة Linux وWindows **3**
* تحديث naiveproxy إلى 143.0.7499.109
* تحديث quic-go إلى v0.58.0
* تحديث tailscale إلى v1.92.4
* إيقاف دعم go1.23 **4**
* إيقاف دعم Android 5.0 **5**

**1**:

يُضيف `chrome` كخيار جديد لمخزن الشهادات إلى جانب `mozilla`. يقوم كلا المخزنين بتصفية شهادات المراجع المصدّقة (CA) الصينية.

راجع [الشهادة](/configuration/certificate/#store).

**2**:

راجع [تحدي DNS-01](/configuration/shared/dns01_challenge/).

**3**:

يمكن لـ sing-box الآن مراقبة حالة Wi-Fi على Linux وWindows لتفعيل قواعد التوجيه المستندة إلى `wifi_ssid` و`wifi_bssid`.

راجع [حالة Wi-Fi](/configuration/shared/wifi-state/).

**4**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.13.0 استخدام Go 1.24 على الأقل.

**5**:

نظراً لصعوبات الصيانة، سيكون sing-box 1.13.0 آخر إصدار يدعم Android 5.0، وذلك فقط عبر نسخة قديمة منفصلة (باللاحقة `-legacy-android-5`).

بالنسبة للملفات التنفيذية المستقلة، تم رفع الحد الأدنى لإصدار Android إلى Android 6.0، لأن Termux يتطلب Android 7.0 أو أحدث.

#### 1.12.14

* إصلاحات وتحسينات

#### 1.13.0-alpha.33

* إصلاحات وتحسينات

#### 1.13.0-alpha.32

* إزالة خيار `certificate_public_key_sha256` لصادر NaiveProxy **1**
* إصلاحات وتحسينات

**1**:

تُغيّر الشهادات الموقّعة ذاتيًا سلوك حركة المرور بشكل كبير، مما يتعارض مع الغرض من تصميم NaiveProxy لمقاومة تحليل حركة المرور. لهذا السبب، وبسبب تكاليف الصيانة، لا يوجد مبرر للاستمرار في دعم `certificate_public_key_sha256`، الذي صُمّم لتبسيط استخدام الشهادات الموقّعة ذاتيًا.

#### 1.13.0-alpha.31

* إضافة دعم QUIC لصادر NaiveProxy **1**
* إضافة خيار التحكم في ازدحام QUIC لـ NaiveProxy **2**
* إصلاحات وتحسينات

**1**:

يدعم صادر NaiveProxy الآن بروتوكول QUIC.

راجع [صادر NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

يدعم وارد وصادر NaiveProxy الآن خوارزميات قابلة للتهيئة للتحكم في ازدحام QUIC، بما في ذلك BBR وBBRv2.

راجع [وارد NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) و[صادر NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* إضافة دعم ECH لصادر NaiveProxy **1**
* إضافة خيار `tls.ech.query_server_name` **2**
* إصلاح صادر NaiveProxy على Windows **3**
* إضافة خدمة OpenAI Codex Multiplexer **4**
* إصلاحات وتحسينات

**1**:

راجع [صادر NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

راجع [TLS](/configuration/shared/tls/#query_server_name).

**3**:

يتضمن كل إصدار لنظام Windows الآن ملف `libcronet.dll`. تأكّد من وجود هذا الملف في نفس المجلد الذي يوجد فيه `sing-box.exe` أو في مجلد مُدرج ضمن `PATH`.

**4**:

راجع [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* إضافة دعم UDP عبر TCP إلى صادر NaiveProxy **1**
* إصلاحات وتحسينات

**1**:

راجع [صادر NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* إضافة صادر NaiveProxy **1**
* إضافة خيارات `disable_tcp_keep_alive` و`tcp_keep_alive` و`tcp_keep_alive_interval` لحقول الاتصال **2**
* تغيير فترة الانتظار الافتراضية قبل أول فحص لإبقاء اتصال TCP نشطًا من 10 دقائق إلى 5 دقائق
* تحديث quic-go إلى v0.57.1
* إصلاحات وتحسينات

**1**:

متاح فقط على منصات Apple وAndroid وWindows وبعض معماريات Linux.

راجع [صادر NaiveProxy](/configuration/outbound/naive/).

**2**:

راجع [حقول الاتصال](/configuration/shared/dial/#tcp_keep_alive).

* __للأسف، يتعذر علينا حاليًا الحصول على توثيق Apple للنسخة المستقلة من عميل macOS لأسباب غير تقنية. وبما أن امتدادات النظام تحتاج إلى توقيعات لتعمل، اضطررنا إلى تعليق إصدار هذه النسخة مؤقتًا.__

__نخطط لحل مشكلة النشر على App Store وإطلاق عميل مستقل جديد لسطح المكتب. وحتى ذلك الحين، لن تتوفر تطبيقات العملاء إلا عبر TestFlight، ما لم تكن مشتركًا في Apple Developer Program وتبنِ التطبيقات من الشيفرة المصدرية.__

#### 1.12.13

* إصلاح وارد Naive
* إصلاحات وتحسينات

__للأسف، يتعذر علينا حاليًا الحصول على توثيق Apple للنسخة المستقلة من عميل macOS لأسباب غير تقنية. وبما أن امتدادات النظام تحتاج إلى توقيعات لتعمل، اضطررنا إلى تعليق إصدار هذه النسخة مؤقتًا.__

__نخطط لحل مشكلة النشر على App Store وإطلاق عميل مستقل جديد لسطح المكتب. وحتى ذلك الحين، لن تتوفر تطبيقات العملاء إلا عبر TestFlight، ما لم تكن مشتركًا في Apple Developer Program وتبنِ التطبيقات من الشيفرة المصدرية.__

#### 1.12.12

* إصلاحات وتحسينات

#### 1.13.0-alpha.26

* تحديث quic-go إلى v0.55.0
* إصلاح تسرّب الذاكرة في Hysteria2
* إصلاحات وتحسينات

#### 1.12.11

* إصلاحات وتحسينات

#### 1.13.0-alpha.24

* إضافة خدمة Claude Code Multiplexer **1**
* إصلاحات وتحسينات

**1**:

تتيح لك خدمة CCM (Claude Code Multiplexer) الوصول إلى اشتراك Claude Code المحلي الخاص بك عن بُعد من خلال رموز مخصصة، مما يُلغي الحاجة إلى مصادقة OAuth على العملاء البعيدين.

راجع [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* إصلاح التوافق مع MPTCP **1**
* إصلاحات وتحسينات

**1**:

يرفض `auto_redirect` الآن اتصالات MPTCP افتراضيًا لإصلاح مشكلات التوافق، ولكن يمكنك تغييره لتجاوز sing-box عبر الخيار الجديد `exclude_mptcp`.

راجع [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* تحديث uTLS إلى v1.8.1 **1**
* إصلاحات وتحسينات

**1**:

يُصلح هذا التحديث مشكلة حرجة قد تتسبب في اكتشاف بصمات Chrome المُحاكاة، راجع <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* تحديث uTLS إلى v1.8.1 **1**
* إصلاحات وتحسينات

**1**:

يُصلح هذا التحديث مشكلة حرجة قد تتسبب في اكتشاف بصمات Chrome المُحاكاة، راجع <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* إصلاح نقص دعم mTLS في خيارات العميل **1**
* إصلاحات وتحسينات

راجع [TLS](/configuration/shared/tls/).

#### 1.12.9

* إصلاحات وتحسينات

#### 1.13.0-alpha.16

* إضافة تفضيلات المنحنيات، وتثبيت SHA256 للمفتاح العام، وmTLS لخيارات TLS **1**
* إصلاحات وتحسينات

راجع [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* تحديث quic-go إلى v0.54.0
* تحديث gVisor إلى v20250811
* تحديث Tailscale إلى v1.86.5
* إصلاحات وتحسينات

#### 1.12.8

* إصلاحات وتحسينات

#### 1.13.0-alpha.11

* إصلاحات وتحسينات

#### 1.12.5

* إصلاحات وتحسينات

#### 1.13.0-alpha.10

* تحسين دعم kTLS **1**
* إصلاحات وتحسينات

**1**:

أصبح kTLS الآن متوافقًا مع تطبيقات TLS المخصصة الأخرى بخلاف uTLS.

#### 1.12.4

* إصلاحات وتحسينات

#### 1.12.3

* إصلاحات وتحسينات

#### 1.12.2

* إصلاحات وتحسينات

#### 1.12.1

* إصلاحات وتحسينات

#### 1.12.0

* إعادة هيكلة خوادم DNS **1**
* إضافة خيارات محلّل النطاق**2**
* إضافة دعم تجزئة TLS وتجزئة سجلات TLS إلى خيارات التوجيه وخيارات TLS للصادر **3**
* إضافة خيارات الشهادات **4**
* إضافة نقطة نهاية Tailscale وخادم DNS **5**
* إيقاف دعم go1.22 **6**
* إضافة بروتوكول AnyTLS **7**
* الترحيل إلى تنفيذ ECH من المكتبة القياسية (stdlib) **8**
* إضافة فاحص NTP **9**
* إضافة دعم wildcard SNI لوارد ShadowTLS **10**
* تحسين `auto_redirect` **11**
* إضافة خيارات تحكم للمستمعين **12**
* إضافة خدمة DERP **13**
* إضافة خدمة Resolved وخادم DNS **14**
* إضافة خدمة SSM API **15**
* إضافة دعم عناوين الاسترجاع (loopback) إلى TUN **16**
* تحسين أداء TUN على منصات Apple **17**
* تحديث quic-go إلى v0.52.0
* تحديث gVisor إلى 20250319.0
* تحديث حالة العملاء الرسوميين في المتاجر **18**

**1**:

تمت إعادة هيكلة خوادم DNS لتحقيق أداء وقابلية توسع أفضل.

راجع [خادم DNS](/configuration/dns/server/).

للترحيل، راجع [الترحيل إلى تنسيقات خادم DNS الجديدة](/migration/#الترحيل-إلى-تنسيقات-خوادم-dns-الجديدة-migrate-to-new-dns-server-formats).

ستتم إزالة التوافق مع التنسيقات القديمة في sing-box 1.14.0.

**2**:

قواعد DNS القديمة من نوع `outbound` مُهمَلة ويمكن استبدالها بالخيار الجديد `domain_resolver`.

راجع [حقول الاتصال](/configuration/shared/dial/#domain_resolver) و [التوجيه](/configuration/route/#default_domain_resolver).

للترحيل، راجع [ترحيل عناصر قواعد DNS الخاصة بالصادر إلى محلّل النطاق](/migration/#ترحيل-عناصر-outbound-في-قواعد-dns-إلى-محلّل-أسماء-النطاقات-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

راجع [إجراء التوجيه](/configuration/route/rule_action/#tls_fragment) و[TLS](/configuration/shared/tls/).

**4**:

تتيح لك خيارات الشهادات الجديدة إدارة القائمة الافتراضية لشهادات المراجع المصدّقة (X509 CA) الموثوقة.

بالنسبة لقائمة شهادات النظام، تم إصلاح عدم قراءة Go لشهادات Android الموثوقة بشكل صحيح.

يمكنك أيضًا استخدام قائمة Mozilla المضمّنة بدلًا من ذلك، أو إضافة شهادات موثوقة بنفسك.

راجع [الشهادة](/configuration/certificate/).

**5**:

راجع [Tailscale](/configuration/endpoint/tailscale/).

**6**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.12.0 استخدام Go 1.23 على الأقل.

بالنسبة لمستخدمي Windows 7، تستمر الملفات التنفيذية القديمة في التجميع باستخدام Go 1.23 مع تصحيحات من [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

يدّعي بروتوكول AnyTLS الجديد أنه يخفف من خصائص حركة مرور وكلاء TLS ويأتي مع مخطط تعدد إرسال جديد.

راجع [وارد AnyTLS](/configuration/inbound/anytls/) و[صادر AnyTLS](/configuration/outbound/anytls/).

**8**:

راجع [TLS](/configuration/shared/tls).

لم يعد وسم البناء `with_ech` مطلوبًا وتمت إزالته.

**9**:

راجع [فحص البروتوكول](/configuration/route/sniff/).

**10**:

راجع [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

يعالج `auto_redirect` الآن مشكلات التوافق بين TUN والشبكات الجسرية في Docker. راجع [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

يمكنك الآن تعيين `bind_interface` و`routing_mark` و`reuse_addr` في حقول الاستماع.

راجع [حقول الاستماع](/configuration/shared/listen/).

**13**:

خدمة DERP هي خادم Tailscale DERP، مشابه لـ [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

راجع [خدمة DERP](/configuration/service/derp/).

**14**:

خدمة Resolved هي خدمة DBUS وهمية لـ systemd-resolved لاستقبال إعدادات DNS من البرامج الأخرى (مثل NetworkManager) وتوفير تحليل DNS.

راجع [خدمة Resolved](/configuration/service/resolved/) و[خادم DNS لـ Resolved](/configuration/dns/server/resolved/).

**15**:

خدمة SSM API هي خادم RESTful API لإدارة خوادم Shadowsocks.

راجع [خدمة SSM API](/configuration/service/ssm-api/).

**16**:

ينفّذ TUN الآن StosVPN الخاص بـ SideStore.

راجع [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

حسّنّا أداء وارد TUN على منصات Apple بشكل ملحوظ، لا سيما عند استخدام مكدس gVisor.

أجرينا الاختبارات التالية باستخدام [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) على جهاز MacBook Pro مزوّد بشريحة M4.

| الإصدار | المكدس | MTU | الرفع | التنزيل |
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

ما زلنا نواجه مشكلات في تحديث تطبيقات sing-box على App Store وPlay Store. إلى أن نعيد كتابة التطبيقات وإعادة تقديمها، تُعد غير قابلة للاسترداد. لذلك، بعد هذا الإصدار، لن نكرر هذا الإشعار ما لم تتوفر معلومات جديدة.

### 1.11.15

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.32

* تحسين أداء TUN على منصات Apple **1**
* إصلاحات وتحسينات

**1**:

حسّنّا أداء وارد TUN على منصات Apple بشكل ملحوظ، لا سيما عند استخدام مكدس gVisor.

### 1.11.14

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.24

* السماح بتفعيل `tls_fragment` و`tls_record_fragment` معًا **1**
* إضافة خيارات التجزئة أيضًا لإعدادات عميل TLS **2**
* إصلاحات وتحسينات

**1**:

لأغراض التصحيح فقط، ويُوصى بتعطيله إذا كانت تجزئة السجلات تعمل.

راجع [إجراء التوجيه](/configuration/route/rule_action/#tls_fragment).

**2**:

راجع [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* إضافة دعم عناوين الاسترجاع (loopback) إلى TUN **1**
* إضافة دعم التخزين المؤقت لـ ssm-api **2**
* إصلاحات وتحسينات

**1**:

ينفّذ TUN الآن StosVPN الخاص بـ SideStore.

راجع [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

راجع [خدمة SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* إصلاح الخيار المفقود `home` لخدمة DERP **1**
* إصلاحات وتحسينات

**1**:

يمكن الآن اختيار ما تعرضه الصفحة الرئيسية لخدمة DERP، تمامًا كما يتيح الخيار `-home` في derper.

راجع [DERP](/configuration/service/derp/#home).

### 1.11.13

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.17

* تحديث quic-go إلى v0.52.0
* إصلاحات وتحسينات

#### 1.12.0-beta.15

* إضافة خدمة DERP **1**
* إضافة خدمة Resolved وخادم DNS **2**
* إضافة خدمة SSM API **3**
* إصلاحات وتحسينات

**1**:

خدمة DERP هي خادم Tailscale DERP، مشابه لـ [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

راجع [خدمة DERP](/configuration/service/derp/).

**2**:

خدمة Resolved هي خدمة DBUS وهمية لـ systemd-resolved لاستقبال إعدادات DNS من البرامج الأخرى (مثل NetworkManager) وتوفير تحليل DNS.

راجع [خدمة Resolved](/configuration/service/resolved/) و[خادم DNS لـ Resolved](/configuration/dns/server/resolved/).

**3**:

خدمة SSM API هي خادم RESTful API لإدارة خوادم Shadowsocks.

راجع [خدمة SSM API](/configuration/service/ssm-api/).

### 1.11.11

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.13

* إضافة خيارات توجيه لتجزئة سجلات TLS **1**
* إضافة الخيار المفقود `accept_routes` لـ Tailscale **2**
* إصلاحات وتحسينات

**1**:

راجع [إجراء التوجيه](/configuration/route/rule_action/#tls_record_fragment).

**2**:

راجع [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* إضافة خيارات تحكم للمستمعين **1**
* إصلاحات وتحسينات

**1**:

يمكنك الآن تعيين `bind_interface` و`routing_mark` و`reuse_addr` في حقول الاستماع.

راجع [حقول الاستماع](/configuration/shared/listen/).

### 1.11.10

* إلغاء إهمال الصادر `block` **1**
* إصلاحات وتحسينات

**1**:

نظرًا لعدم توفر بديل لاستخدام الصادر `block` داخل المحدِّدات (selectors) بعد، قررنا إلغاء إهمال الصادر `block` مؤقتًا إلى أن يتوفر بديل في المستقبل.

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.9

* تحديث quic-go إلى v0.51.0
* إصلاحات وتحسينات

### 1.11.9

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.5

* إصلاحات وتحسينات

### 1.11.8

* تحسين `auto_redirect` **1**
* إصلاحات وتحسينات

**1**:

يعالج `auto_redirect` الآن مشكلات التوافق بين TUN والشبكات الجسرية في Docker. راجع [TUN](/configuration/inbound/tun/#auto_redirect).

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.3

* إصلاحات وتحسينات

### 1.11.7

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-beta.1

* إصلاحات وتحسينات

**1**:

يعالج `auto_redirect` الآن مشكلات التوافق بين TUN والشبكات الجسرية في Docker. راجع [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-alpha.19

* تحديث gVisor إلى 20250319.0
* إصلاحات وتحسينات

#### 1.12.0-alpha.18

* إضافة دعم wildcard SNI لوارد ShadowTLS **1**
* إصلاحات وتحسينات

**1**:

راجع [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* إضافة فاحص NTP **1**
* إصلاحات وتحسينات

**1**:

راجع [فحص البروتوكول](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* تحديث سلوك `domain_resolver` **1**
* إصلاحات وتحسينات

**1**:

أصبح `route.default_domain_resolver` أو `outbound.domain_resolver` اختياريًا الآن عند تهيئة خادم DNS واحد فقط.

راجع [حقول الاتصال](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* إصلاحات وتحسينات

_يتعذر علينا مؤقتًا تحديث تطبيقات sing-box على App Store لأن المراجع خلص بالخطأ إلى أننا خالفنا القواعد (لا يتأثر مستخدمو TestFlight بذلك)._

#### 1.12.0-alpha.13

* نقل خادم DNS `predefined` إلى إجراء قاعدة DNS **1**
* إصلاحات وتحسينات

**1**:

راجع [إجراء قاعدة DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* إصلاحات وتحسينات

#### 1.12.0-alpha.11

* إصلاحات وتحسينات

#### 1.12.0-alpha.10

* إضافة بروتوكول AnyTLS **1**
* تحسين إجراء التوجيه `resolve` **2**
* الترحيل إلى تنفيذ ECH من المكتبة القياسية (stdlib) **3**
* إصلاحات وتحسينات

**1**:

يدّعي بروتوكول AnyTLS الجديد أنه يخفف من خصائص حركة مرور وكلاء TLS ويأتي مع مخطط تعدد إرسال جديد.

راجع [وارد AnyTLS](/configuration/inbound/anytls/) و[صادر AnyTLS](/configuration/outbound/anytls/).

**2**:

يقبل إجراء التوجيه `resolve` الآن الخيار `disable_cache` وخيارات أخرى كما في إجراءات توجيه DNS، راجع [إجراء التوجيه](/configuration/route/rule_action).

**3**:

راجع [TLS](/configuration/shared/tls).

لم يعد وسم البناء `with_ech` مطلوبًا وتمت إزالته.

#### 1.12.0-alpha.7

* إضافة خادم DNS لـ Tailscale **1**
* إصلاحات وتحسينات

**1**:

راجع [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* إضافة نقطة نهاية Tailscale **1**
* إيقاف دعم go1.22 **2**
* إصلاحات وتحسينات

**1**:

راجع [Tailscale](/configuration/endpoint/tailscale/).

**2**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.12.0 استخدام Go 1.23 على الأقل.

بالنسبة لمستخدمي Windows 7، تستمر الملفات التنفيذية القديمة في التجميع باستخدام Go 1.23 مع تصحيحات من [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* إصلاحات وتحسينات

_يحل هذا الإصدار محل 1.11.2 لأن خللًا في عملية التكامل المستمر أدى إلى نشر ملفات تنفيذية غير صحيحة._

#### 1.12.0-alpha.5

* إصلاحات وتحسينات

### 1.11.1

* إصلاحات وتحسينات

#### 1.12.0-alpha.2

* تحديث quic-go إلى v0.49.0
* إصلاحات وتحسينات

#### 1.12.0-alpha.1

* إعادة هيكلة خوادم DNS **1**
* إضافة خيارات محلّل النطاق**2**
* إضافة خيارات توجيه لتجزئة TLS **3**
* إضافة خيارات الشهادات **4**

**1**:

تمت إعادة هيكلة خوادم DNS لتحقيق أداء وقابلية توسع أفضل.

راجع [خادم DNS](/configuration/dns/server/).

للترحيل، راجع [الترحيل إلى تنسيقات خادم DNS الجديدة](/migration/#الترحيل-إلى-تنسيقات-خوادم-dns-الجديدة-migrate-to-new-dns-server-formats).

ستتم إزالة التوافق مع التنسيقات القديمة في sing-box 1.14.0.

**2**:

قواعد DNS القديمة من نوع `outbound` مُهمَلة ويمكن استبدالها بالخيار الجديد `domain_resolver`.

راجع [حقول الاتصال](/configuration/shared/dial/#domain_resolver) و [التوجيه](/configuration/route/#default_domain_resolver).

للترحيل، راجع [ترحيل عناصر قواعد DNS الخاصة بالصادر إلى محلّل النطاق](/migration/#ترحيل-عناصر-outbound-في-قواعد-dns-إلى-محلّل-أسماء-النطاقات-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

تتيح خيارات التوجيه الجديدة لتجزئة TLS تجزئة رسائل مصافحة TLS لتجاوز جدران الحماية.

صُممت هذه الميزة لتجاوز جدران الحماية البسيطة التي تعتمد على **مطابقة محتوى الحزم غير المشفر**، وينبغي عدم استخدامها لتجاوز أنظمة الرقابة الفعلية.

لم تُصمم هذه الميزة لتحقيق أداء عالٍ، لذا ينبغي قصر استخدامها على أسماء الخوادم المعروفة بأنها محجوبة وتجنّب تطبيقها على جميع الاتصالات.

راجع [إجراء التوجيه](/configuration/route/rule_action/#tls_fragment).

**4**:

تتيح لك خيارات الشهادات الجديدة إدارة القائمة الافتراضية لشهادات المراجع المصدّقة (X509 CA) الموثوقة.

بالنسبة لقائمة شهادات النظام، تم إصلاح عدم قراءة Go لشهادات Android الموثوقة بشكل صحيح.

يمكنك أيضًا استخدام قائمة Mozilla المضمّنة بدلًا من ذلك، أو إضافة شهادات موثوقة بنفسك.

راجع [الشهادة](/configuration/certificate/).

### 1.11.0

تغييرات مهمة منذ 1.10:

* تقديم إجراءات القواعد **1**
* تحسين توافق TUN **3**
* دمج خيارات التوجيه في إجراءات التوجيه **4**
* إضافة عناصر القاعدة `network_type` و`network_is_expensive` و`network_is_constrainted` **5**
* إضافة إمكانية الاتصال عبر شبكات متعددة **6**
* إضافة خيار DNS ‏`cache_capacity` **7**
* إضافة خيارَي التوجيه `override_address` و`override_port` **8**
* ترقية صادر WireGuard إلى نقطة نهاية **9**
* إضافة دعم UDP GSO إلى WireGuard
* جعل GSO يتكيف تلقائيًا **10**
* إضافة خيار توجيه لتحديد مهلة UDP **11**
* إضافة المزيد من خيارات التمويه إلى Hysteria2 **12**
* إضافة أمر `rule-set merge`
* إضافة دعم تبديل المنافذ إلى Hysteria2 **13**
* تحديث سلوك `ignore_client_bandwidth` في Hysteria2 **14**

**1**:

تحل إجراءات القواعد الجديدة محل حقول الواردات القديمة وحقول الصادرات الخاصة، ويمكن استخدامها للمطابقة المسبقة **2**.

راجع [القاعدة](/configuration/route/rule/) و[إجراء القاعدة](/configuration/route/rule_action/) و[قاعدة DNS](/configuration/dns/rule/) و[إجراء قاعدة DNS](/configuration/dns/rule_action/).

للتعرّف على كيفية الترحيل، راجع [ترحيل الصادرات الخاصة القديمة إلى إجراءات القواعد](/migration/#ترحيل-الصادرات-الخاصة-القديمة-إلى-إجراءات-القواعد-migrate-legacy-special-outbounds-to-rule-actions) و[ترحيل حقول الواردات القديمة إلى إجراءات القواعد](/migration/#ترحيل-حقول-الوارد-القديمة-إلى-إجراءات-القواعد-migrate-legacy-inbound-fields-to-rule-actions) و[ترحيل خيارات توجيه DNS القديمة إلى إجراءات القواعد](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

تشبه هذه الميزة المطابقة المسبقة في Surge.

تتيح إجراءات القواعد الجديدة، على وجه التحديد، رفض الاتصالات قبل إنشائها بإرسال TCP RST لاتصالات TCP أو رسالة ICMP تفيد بتعذر الوصول إلى المنفذ لحزم UDP، مما يحسّن توافق TUN.

راجع [إجراء القاعدة](/configuration/route/rule_action/).

**3**:

عند تفعيل مكدس `gvisor` في TUN، حتى إذا اجتاز الطلب قواعد التوجيه، فلا داعي لإنشاء الاتصال الوارد إذا تعذر إنشاء الاتصال الصادر، ويُرسَل رد TCP RST.

**4**:

لم تعد خيارات التوجيه ضمن إجراءات توجيه DNS تُعدّ مُهمَلة. راجع [إجراء توجيه DNS](/configuration/dns/rule_action/).

يمكن الآن أيضًا ضبط `udp_disable_domain_unmapping` و`udp_connect` ضمن إجراء التوجيه. راجع [إجراء التوجيه](/configuration/route/rule_action/).

**5**:

في العملاء الرسوميين، تتيح عناصر قواعد التوجيه الجديدة المطابقة حسب نوع الشبكة (Wi-Fi أو شبكة خلوية أو غيرهما) وما إذا كان استخدام الشبكة مكلفًا وما إذا كان نمط البيانات المنخفضة مفعّلًا.

راجع [قاعدة التوجيه](/configuration/route/rule/) و[قاعدة توجيه DNS](/configuration/dns/rule/) و[قاعدة Headless](/configuration/rule-set/headless-rule/).

**6**:

تشبه هذه الاستراتيجية استراتيجية Surge.

تتيح الخيارات الجديدة الاتصال عبر واجهات شبكة متعددة، وتفضيل نوع واحد من الواجهات أو الاقتصار عليه، وتحديد مهلة للانتقال بعدها إلى واجهات أخرى.

راجع [حقول الاتصال](/configuration/shared/dial/#network_strategy) و[إجراء القاعدة](/configuration/route/rule_action/#network_strategy) و[التوجيه](/configuration/route/#default_network_strategy).

**7**:

راجع [DNS](/configuration/dns/#cache_capacity).

**8**:

راجع [إجراء القاعدة](/configuration/route/rule_action/#override_address) و[ترحيل حقول تجاوز الوجهة إلى خيارات التوجيه](/migration/#ترحيل-حقول-تجاوز-الوجهة-إلى-خيارات-التوجيه-migrate-destination-override-fields-to-route-options).

**9**:

تجمع نقطة نهاية WireGuard الجديدة بين إمكانات الوارد والصادر، وسيُزال الصادر القديم في sing-box 1.13.0.

راجع [نقطة النهاية](/configuration/endpoint/) و[نقطة نهاية WireGuard](/configuration/endpoint/wireguard/) و[ترحيل حقول صادر WireGuard إلى خيارات التوجيه](/migration/#ترحيل-الصادر-wireguard-إلى-نقطة-نهاية-migrate-wireguard-outbound-to-endpoint).

**10**:

يُفعَّل GSO تلقائيًا عند توفره في صادر WireGuard ونقطة نهايته. راجع [صادر WireGuard](/configuration/outbound/wireguard/#gso).

أُزيل GSO من TUN. راجع [الميزات المُهمَلة](/deprecated/#خيار-gso-في-tun-gso-option-in-tun).

**11**:

راجع [إجراء القاعدة](/configuration/route/rule_action/#udp_timeout).

**12**:

راجع [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

راجع [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

عند ضبط `up_mbps` و`down_mbps`، يتغير سلوك `ignore_client_bandwidth` ليمنع العملاء من استخدام خوارزمية BBR للتحكم في الازدحام.

### 1.10.7

* إصلاحات وتحسينات

#### 1.11.0-beta.20

* تحديث سلوك `ignore_client_bandwidth` في Hysteria2 **1**
* إصلاحات وتحسينات

**1**:

عند ضبط `up_mbps` و`down_mbps`، يتغير سلوك `ignore_client_bandwidth` ليمنع العملاء من استخدام خوارزمية BBR للتحكم في الازدحام.

راجع [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* إضافة دعم تبديل المنافذ إلى Hysteria2 **1**
* إصلاحات وتحسينات

**1**:

راجع [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* السماح بإضافة مجموعات عناوين التوجيه والاستبعاد إلى المسارات **1**
* إصلاحات وتحسينات

**1**:

عندما لا يكون `auto_redirect` مفعّلًا، تُضاف `route[_exclude]_address_set` مباشرةً إلى مسارات TUN (وهو ما يعادل `route[_exclude]_address`).

تجدر الإشارة إلى أن هذه الميزة **لا تعمل في عميل Android الرسومي** لأن VpnService في Android لا يمكنه التعامل مع عدد كبير من المسارات (DeadSystemException). وتعمل الميزة بشكل سليم في جميع عملاء سطر الأوامر وعلى منصات Apple.

راجع [route_address_set](/configuration/inbound/tun/#route_address_set) و[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* إضافة أمر `rule-set merge`
* إصلاحات وتحسينات

#### 1.11.0-beta.3

* إضافة المزيد من خيارات التمويه إلى Hysteria2 **1**
* إصلاحات وتحسينات

**1**:

راجع [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* تحديث quic-go إلى v0.48.2
* إصلاحات وتحسينات

#### 1.11.0-alpha.22

* إضافة خيار توجيه لتحديد مهلة UDP **1**
* إصلاحات وتحسينات

**1**:

راجع [إجراء القاعدة](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* إضافة دعم UDP GSO إلى WireGuard
* جعل GSO يتكيف تلقائيًا **1**

**1**:

يُفعَّل GSO تلقائيًا عند توفره في صادر WireGuard ونقطة نهايته. راجع [صادر WireGuard](/configuration/outbound/wireguard/#gso).

أُزيل GSO من TUN. راجع [الميزات المُهمَلة](/deprecated/#خيار-gso-في-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* ترقية صادر WireGuard إلى نقطة نهاية **1**
* إصلاحات وتحسينات

**1**:

تجمع نقطة نهاية WireGuard الجديدة بين إمكانات الوارد والصادر، وسيُزال الصادر القديم في sing-box 1.13.0.

راجع [نقطة النهاية](/configuration/endpoint/) و[نقطة نهاية WireGuard](/configuration/endpoint/wireguard/) و[ترحيل حقول صادر WireGuard إلى خيارات التوجيه](/migration/#ترحيل-الصادر-wireguard-إلى-نقطة-نهاية-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* إضافة تحذيرات بشأن الميزات المُهمَلة
* إصلاح تمرير اتصالات WebSocket عبر واردات HTTP وmixed
* إصلاحات وتحسينات

#### 1.11.0-alpha.18

* إصلاحات وتحسينات

#### 1.11.0-alpha.16

* إضافة خيار DNS ‏`cache_capacity` **1**
* إضافة خيارَي التوجيه `override_address` و`override_port` **2**
* إصلاحات وتحسينات

**1**:

راجع [DNS](/configuration/dns/#cache_capacity).

**2**:

راجع [إجراء القاعدة](/configuration/route/rule_action/#override_address) و[ترحيل حقول تجاوز الوجهة إلى خيارات التوجيه](/migration/#ترحيل-حقول-تجاوز-الوجهة-إلى-خيارات-التوجيه-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* تحسين الاتصال عبر شبكات متعددة **1**
* إصلاحات وتحسينات

**1**:

تتيح الخيارات الجديدة ضبط استراتيجية الشبكة بمرونة.

راجع [حقول الاتصال](/configuration/shared/dial/#network_strategy) و[إجراء القاعدة](/configuration/route/rule_action/#network_strategy) و[التوجيه](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* إضافة إمكانية الاتصال عبر شبكات متعددة **1**
* إصلاحات وتحسينات

**1**:

تشبه هذه الاستراتيجية استراتيجية Surge.

تتيح الخيارات الجديدة الاتصال عبر واجهات شبكة متعددة، وتفضيل نوع واحد من الواجهات أو الاقتصار عليه، وتحديد مهلة للانتقال بعدها إلى واجهات أخرى.

راجع [حقول الاتصال](/configuration/shared/dial/#network_strategy) و[إجراء القاعدة](/configuration/route/rule_action/#network_strategy) و[التوجيه](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* إصلاحات وتحسينات

#### 1.11.0-alpha.12

* دمج خيارات التوجيه في إجراءات التوجيه **1**
* إضافة عناصر القاعدة `network_type` و`network_is_expensive` و`network_is_constrainted` **2**
* إصلاحات وتحسينات

**1**:

لم تعد خيارات التوجيه ضمن إجراءات توجيه DNS تُعدّ مُهمَلة. راجع [إجراء توجيه DNS](/configuration/dns/rule_action/).

يمكن الآن أيضًا ضبط `udp_disable_domain_unmapping` و`udp_connect` ضمن إجراء التوجيه. راجع [إجراء التوجيه](/configuration/route/rule_action/).

**2**:

في العملاء الرسوميين، تتيح عناصر قواعد التوجيه الجديدة المطابقة حسب نوع الشبكة (Wi-Fi أو شبكة خلوية أو غيرهما) وما إذا كان استخدام الشبكة مكلفًا وما إذا كان نمط البيانات المنخفضة مفعّلًا.

راجع [قاعدة التوجيه](/configuration/route/rule/) و[قاعدة توجيه DNS](/configuration/dns/rule/) و[قاعدة Headless](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* تحسين توافق TUN **1**
* إصلاحات وتحسينات

**1**:

عند تفعيل مكدس `gvisor` في TUN، حتى إذا اجتاز الطلب قواعد التوجيه، فلا داعي لإنشاء الاتصال الوارد إذا تعذر إنشاء الاتصال الصادر، ويُرسَل رد TCP RST.

#### 1.11.0-alpha.7

* تقديم إجراءات القواعد **1**

**1**:

تحل إجراءات القواعد الجديدة محل حقول الواردات القديمة وحقول الصادرات الخاصة، ويمكن استخدامها للمطابقة المسبقة **2**.

راجع [القاعدة](/configuration/route/rule/) و[إجراء القاعدة](/configuration/route/rule_action/) و[قاعدة DNS](/configuration/dns/rule/) و[إجراء قاعدة DNS](/configuration/dns/rule_action/).

للتعرّف على كيفية الترحيل، راجع [ترحيل الصادرات الخاصة القديمة إلى إجراءات القواعد](/migration/#ترحيل-الصادرات-الخاصة-القديمة-إلى-إجراءات-القواعد-migrate-legacy-special-outbounds-to-rule-actions) و[ترحيل حقول الواردات القديمة إلى إجراءات القواعد](/migration/#ترحيل-حقول-الوارد-القديمة-إلى-إجراءات-القواعد-migrate-legacy-inbound-fields-to-rule-actions) و[ترحيل خيارات توجيه DNS القديمة إلى إجراءات القواعد](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

تشبه هذه الميزة المطابقة المسبقة في Surge.

تتيح إجراءات القواعد الجديدة، على وجه التحديد، رفض الاتصالات قبل إنشائها بإرسال TCP RST لاتصالات TCP أو رسالة ICMP تفيد بتعذر الوصول إلى المنفذ لحزم UDP، مما يحسّن توافق TUN.

راجع [إجراء القاعدة](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* تحديث quic-go إلى v0.48.1
* ضبط بوابة TUN بشكل صحيح
* إصلاحات وتحسينات

#### 1.11.0-alpha.2

* إضافة تحذيرات عند استخدام ميزات مُهمَلة
* إصلاحات وتحسينات

#### 1.11.0-alpha.1

* تحديث quic-go إلى v0.48.0
* إصلاحات وتحسينات

### 1.10.1

* إصلاحات وتحسينات

### 1.10.0

تغييرات مهمة منذ 1.9:

* تقديم إعادة التوجيه التلقائية **1**
* إضافة دعم AdGuard DNS Filter **2**
* دمج حقول عناوين TUN **3**
* إضافة خيارات لتخصيص `auto-route` و`auto-redirect` **4**
* إيقاف دعم go1.18 وgo1.19 **5**
* دعم الفاصلة بعد العنصر الأخير في إعدادات JSON
* تحسين فاحصات البروتوكولات **6**
* إضافة نوع جديد لمجموعات القواعد باسم `inline` **7**
* إضافة خيارات للتحكم في الوصول إلى Clash API **8**
* إضافة عنصر القاعدة `rule_set_ip_cidr_accept_empty` لتصفية عناوين DNS **9**
* إضافة دعم إعادة التحميل التلقائي لمجموعات القواعد المحلية
* تحديث طريقة استخدام fsnotify **10**
* إضافة دعم عناوين IP إلى الأمر `rule-set match`
* إضافة أمر `rule-set decompile`
* إضافة عنصر القاعدة `process_path_regex`
* تحديث uTLS إلى v1.6.7 **11**
* تحسين استهلاك مجموعات القواعد للذاكرة **12**

**1**:

تتيح ميزة إعادة التوجيه التلقائية الجديدة لـ TUN ضبط إعادة توجيه الاتصالات تلقائيًا لتحسين أداء الوكيل.

عند تفعيل إعادة التوجيه التلقائية، تتيح خيارات مجموعات عناوين التوجيه الجديدة إضافة قواعد عناوين IP للوجهات بصيغة CIDR من مجموعة قواعد محددة إلى جدار الحماية تلقائيًا.

ستتجاوز حركة المرور المتجهة إلى الوجهات المحددة أو غير المحددة، بحسب الإعدادات، مسارات sing-box لتحسين الأداء (مثلًا، للإبقاء على معالجة حركة المرور المباشرة عتاديًا على جهاز التوجيه).

راجع [TUN](/configuration/inbound/tun).

**2**:

تتيح الميزة الجديدة استخدام قوائم AdGuard DNS Filter في sing-box دون الحاجة إلى AdGuard Home.

راجع [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

راجع [الترحيل](/migration/#دمج-حقول-عناوين-tun-tun-address-fields-are-merged).

**4**:

راجع [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index) و[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index) و[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) و[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.10.0 استخدام Go 1.20 على الأقل.

**6**:

أُضيفت فاحصات لبروتوكولات BitTorrent وDTLS وRDP وSSH.

يستطيع فاحص QUIC الآن استخراج اسم الخادم من طلبات Chromium بشكل صحيح والتعرّف على عملاء QUIC الشائعين، ومنهم Chromium وSafari وFirefox وquic-go (بما في ذلك uquic الذي يحاكي Chrome).

**7**:

يتيح النوع الجديد inline من [مجموعات القواعد](/configuration/rule-set/)، وهو أيضًا النوع الافتراضي الآن، كتابة قواعد Headless مباشرةً دون إنشاء ملف لمجموعة القواعد.

**8**:

تتيح خيارات التحكم في الوصول الجديدة السماح للوحات تحكم Clash بالوصول إلى Clash API على الشبكة المحلية، كما تتيح تحديد المواقع التي يمكنها الوصول إلى الواجهة يدويًا بدلًا من السماح للجميع.

راجع [Clash API](/configuration/experimental/clash-api/).

**9**:

راجع [قاعدة DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

يستخدم sing-box الآن fsnotify بشكل صحيح ويواصل مراقبة الملف المستهدف إذا حُذف أو أُعيد إنشاؤه بعملية إعادة تسمية (مثل `mv`).

يشمل هذا جميع خيارات المسارات التي تدعم إعادة التحميل، ومنها `tls.certificate_path` و`tls.key_path` و`tls.ech.key_path` و`rule_set.path`.

**11**:

أُزيلت بعض بصمات Chrome القديمة وسيُستخدم chrome بدلًا منها. راجع [utls](/configuration/shared/tls#utls).

**12**:

راجع [تنسيق المصدر](/configuration/rule-set/source-format/#version).

### 1.9.7

* إصلاحات وتحسينات

#### 1.10.0-beta.11

* تحديث uTLS إلى v1.6.7 **1**

**1**:

أُزيلت بعض بصمات Chrome القديمة وسيُستخدم chrome بدلًا منها. راجع [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* إضافة عنصر القاعدة `process_path_regex`
* إصلاحات وتحسينات

_تتعطل الآن إصدارات sing-box المستقلة لنظام macOS ‏(>=1.9.5/<1.10.0-beta.11) دون إظهار أي خطأ، ويتطلب تشغيلها منح امتداد النظام إذن **الوصول الكامل إلى القرص** يدويًا، ربما بسبب تغيير Apple لسياستها الأمنية. سننبّه المستخدمين إلى ذلك في الإصدارات القادمة._

### 1.9.6

* إصلاحات وتحسينات

### 1.9.5

* تحديث quic-go إلى v0.47.0
* إصلاح عدم تحليل أسماء النطاقات عند إنشاء اتصال مباشر
* إصلاح عدم إرجاع خطأ عند استرجاع نتيجة فارغة من ذاكرة DNS المؤقتة
* إصلاح البناء باستخدام go1.23
* إصلاح فاحص تدفقات البيانات
* إصلاح إعادة توجيه خاطئة في clash-api
* إصلاح تسرّب قناة أحداث WireGuard
* إصلاح تجاهل مهل القراءة في الاتصالات التي تستخدم التخزين المؤقت
* إصلاح اختيار واجهة غير متصلة كواجهة افتراضية في Windows
* تحديث معرّفات حزم العملاء على منصات Apple **1**

**1**:

راجع [الترحيل](/migration/#تحديثات-bundle-identifier-في-عملاء-منصات-apple-bundle-identifier-updates-in-apple-platform-clients).

ما زلنا نعمل على إعادة جميع تطبيقات sing-box إلى App Store، ونتوقع إتمام ذلك في غضون أسبوع (يتوفر SFI بالفعل على App Store وبقية التطبيقات على TestFlight).

#### 1.10.0-beta.8

* إصلاحات وتحسينات

_بمساعدة أحد مستخدمي الإنترنت، نعمل على إعادة تطبيقات sing-box إلى App Store، ونتوقع إتمام ذلك في غضون شهر (وهي متاحة بالفعل على TestFlight)._

#### 1.10.0-beta.7

* تحديث quic-go إلى v0.47.0
* إصلاحات وتحسينات

#### 1.10.0-beta.6

* إضافة فاحص RDP
* إصلاحات وتحسينات

#### 1.10.0-beta.5

* إضافة دعم PNA إلى [Clash API](/configuration/experimental/clash-api/)
* إصلاحات وتحسينات

#### 1.10.0-beta.3

* إضافة فاحص SSH
* إصلاحات وتحسينات

#### 1.10.0-beta.2

* البناء باستخدام go1.23
* إصلاحات وتحسينات

### 1.9.4

* تحديث quic-go إلى v0.46.0
* تحديث خوارزمية BBR للتحكم في الازدحام في Hysteria2
* تصفية قيم ipv4hint وipv6hint في سجلات HTTPS وفقًا لاستراتيجية تحليل النطاقات
* إصلاح تعطل التطبيق على Android عند استخدام قواعد العمليات
* إصلاح قبول قواعد تصفية العناوين للاستعلامات التي لا تطلب عناوين IP
* إصلاح خادم UDP لواردات Shadowsocks AEAD متعددة المستخدمين
* إصلاح قائمة البروتوكولات الافتراضية للتفاوض في طبقة نقل QUIC لـ V2Ray
* إصلاح القيمة النهائية الافتراضية في خيارات ضبط نطاق المنافذ
* إصلاح إعادة ضبط طبقات نقل V2Ray
* إصلاح انهيار البرنامج عند توليد مفاتيح مكررة للحقل `domain_suffix` أثناء إنشاء مجموعة القواعد
* إصلاح تسرّب اتصالات UDP أثناء فحص البروتوكولات
* إصلاحات وتحسينات

_بسبب مشكلات في حساب المطوّر لدينا لدى Apple، يتعذر مؤقتًا تنزيل تطبيقات sing-box أو تحديثها على منصات Apple. إذا كانت شركتك أو مؤسستك على استعداد لمساعدتنا على العودة إلى App Store، فيرجى [التواصل معنا](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* تحديث quic-go إلى v0.46.0
* إصلاحات وتحسينات

#### 1.10.0-alpha.25

* إضافة دعم AdGuard DNS Filter **1**

**1**:

تتيح الميزة الجديدة استخدام قوائم AdGuard DNS Filter في sing-box دون الحاجة إلى AdGuard Home.

راجع [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* إضافة دعم Chromium إلى فاحص QUIC
* إضافة إمكانية اكتشاف نوع العميل إلى فاحص QUIC **1**
* إصلاحات وتحسينات

**1**:

يستطيع فاحص QUIC الآن استخراج اسم الخادم من طلبات Chromium بشكل صحيح والتعرّف على عملاء QUIC الشائعين، ومنهم Chromium وSafari وFirefox وquic-go (بما في ذلك uquic الذي يحاكي Chrome).

راجع [فحص البروتوكول](/configuration/route/sniff/) و[قاعدة التوجيه](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* تحسين استهلاك مجموعات القواعد للذاكرة **1**
* إصلاحات وتحسينات

**1**:

راجع [تنسيق المصدر](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* إضافة فاحص DTLS
* إصلاحات وتحسينات

#### 1.10.0-alpha.19

* إضافة أمر `rule-set decompile`
* إضافة دعم عناوين IP إلى الأمر `rule-set match`
* إصلاحات وتحسينات

#### 1.10.0-alpha.18

* إضافة نوع جديد لمجموعات القواعد باسم `inline` **1**
* إضافة دعم إعادة التحميل التلقائي لمجموعات القواعد المحلية
* تحديث طريقة استخدام fsnotify **2**
* إصلاحات وتحسينات

**1**:

يتيح النوع الجديد inline من [مجموعات القواعد](/configuration/rule-set/)، وهو أيضًا النوع الافتراضي الآن، كتابة قواعد Headless مباشرةً دون إنشاء ملف لمجموعة القواعد.

**2**:

يستخدم sing-box الآن fsnotify بشكل صحيح ويواصل مراقبة الملف المستهدف إذا حُذف أو أُعيد إنشاؤه بعملية إعادة تسمية (مثل `mv`).

يشمل هذا جميع خيارات المسارات التي تدعم إعادة التحميل، ومنها `tls.certificate_path` و`tls.key_path` و`tls.ech.key_path` و`rule_set.path`.

#### 1.10.0-alpha.17

* بعض التغييرات الفوضوية **1**
* تغيير اسم عناصر القواعد `rule_set_ipcidr_match_source` **2**
* إضافة عنصر القاعدة `rule_set_ip_cidr_accept_empty` لتصفية عناوين DNS **3**
* تحديث quic-go إلى v0.45.1
* إصلاحات وتحسينات

**1**:

قد لا تعمل بعض الميزات، لذا نرجو المبادرة بالإبلاغ عن أي مشكلات في هذا الإصدار.

**2**:

تغيّر اسم العنصر `rule_set_ipcidr_match_source` في قواعد التوجيه وقواعد DNS إلى `rule_set_ip_cidr_match_source`، وسيُزال الاسم القديم في sing-box 1.11.0.

**3**:

راجع [قاعدة DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* إضافة خيارات لتخصيص `auto-route` و`auto-redirect` **1**
* إصلاحات وتحسينات

**1**:

راجع [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index) و[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index) و[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) و[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* دمج حقول عناوين TUN **1**
* إضافة دعم مجموعات عناوين التوجيه إلى إعادة التوجيه التلقائية **2**

**1**:

راجع [الترحيل](/migration/#دمج-حقول-عناوين-tun-tun-address-fields-are-merged).

**2**:

ستتيح الميزة الجديدة إضافة قواعد عناوين IP للوجهات بصيغة CIDR من مجموعات القواعد المحددة إلى جدار الحماية تلقائيًا.

ستتجاوز حركة المرور المتجهة إلى الوجهات المحددة أو غير المحددة، بحسب الإعدادات، مسارات sing-box لتحسين الأداء (مثلًا، للإبقاء على معالجة حركة المرور المباشرة عتاديًا على جهاز التوجيه).

راجع [route_address_set](/configuration/inbound/tun/#route_address_set) و[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* إصلاح عدم ضبط سلسلة forward في nftables بشكل صحيح عند استخدام إعادة التوجيه التلقائية
* إصلاحات وتحسينات

### 1.9.3

* إصلاحات وتحسينات

#### 1.10.0-alpha.10

* إصلاحات وتحسينات

### 1.9.2

* إصلاحات وتحسينات

#### 1.10.0-alpha.8

* إيقاف دعم go1.18 وgo1.19 **1**
* تحديث quic-go إلى v0.45.0
* تحديث خوارزمية BBR للتحكم في الازدحام في Hysteria2
* إصلاحات وتحسينات

**1**:

بسبب صعوبات الصيانة، يتطلب بناء sing-box 1.10.0 استخدام Go 1.20 على الأقل.

### 1.9.1

* إصلاحات وتحسينات

#### 1.10.0-alpha.7

* إصلاحات وتحسينات

#### 1.10.0-alpha.5

* تحسين إعادة التوجيه التلقائية **1**

**1**:

أُضيف دعم nftables واعتراض طلبات DNS.

تعمل واردات TUN الآن كما هو متوقع على أجهزة التوجيه عند استخدام `auto_route` و`auto_redirect` **دون أي تدخل**.

#### 1.10.0-alpha.4

* إصلاح إعادة التوجيه التلقائية **1**
* تحسين التوجيه التلقائي على Linux **2**

**1**:

تعمل واردات TUN الآن كما هو متوقع على أجهزة التوجيه عند استخدام `auto_route` و`auto_redirect`.

**2**:

تعمل واردات TUN الآن كما هو متوقع على أجهزة التوجيه والخوادم عند استخدام `auto_route` و`strict_route`، لكن يجب تحديث طريقة استخدام [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* نقل إعادة التوجيه التلقائية إلى TUN **1**
* إصلاحات وتحسينات

**1**:

أُضيف دعم Linux.

راجع [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* دعم الفاصلة بعد العنصر الأخير في إعدادات JSON
* إضافة آلية بسيطة لإعادة التوجيه التلقائية على Android **1**
* إضافة فاحص BitTorrent **2**

**1**:

تتيح هذه الميزة استخدام وارد redirect في عميل sing-box لنظام Android، وتضبط تلقائيًا إعادة توجيه اتصالات TCP عبر IPv4 باستخدام su.

قد يخفف هذا من أعراض بعض المصابين بالوسواس القهري الذين يعتقدون أن استخدام redirect يوفر قدرًا ملحوظًا من الطاقة مقارنةً بوكيل HTTP الخاص بالنظام.

راجع [إعادة التوجيه](/configuration/inbound/redirect/).

**2**:

راجع [فحص البروتوكول](/configuration/route/sniff/).

### 1.9.0

* إصلاحات وتحسينات

تغييرات مهمة منذ 1.8:

* تحديث سلوك `domain_suffix` **1**
* تحديث تنسيق `process_path` على Windows **2**
* إضافة عناصر لتصفية العناوين في قواعد DNS **3**
* إضافة دعم خيارات DNS ‏`client-subnet` **4**
* إضافة دعم التخزين المؤقت لردود DNS المرفوضة **5**
* إضافة الخيارين `bypass_domain` و`search_domain` لوكيل HTTP الخاص بالمنصة **6**
* إصلاح غياب العنصر `rule_set_ipcidr_match_source` عن قواعد DNS **7**
* معالجة أحداث الطاقة في Windows
* تعطيل التخزين المؤقت دائمًا لنقل DNS من نوع fake-ip عند تعطيل `dns.independent_cache`
* تحسين آلية اقتطاع ردود DNS
* تحديث بروتوكول Hysteria
* تحديث quic-go إلى v0.43.1
* تحديث gVisor إلى 20240422.0
* الحد من أثر هجمات TunnelVision **8**

**1**:

راجع [الترحيل](/migration/#تحديث-سلوك-domain_suffix-domain_suffix-behavior-update).

**2**:

راجع [الترحيل](/migration/#تحديث-تنسيق-process_path-على-windows-process_path-format-update-on-windows).

**3**:

تتيح ميزة DNS الجديدة استثناء المواقع الصينية من المرور عبر الوكيل بمزيد من الدقة من خلال **تسريبات DNS**. عند استخدام هذه الطريقة، يجب تجنّب استخدام DNS محلي غير مشفر.

راجع [حقول تصفية العناوين القديمة](/configuration/dns/rule#حقول-تصفية-العناوين-القديمة-legacy-address-filter-fields).

حُدّث [مثال العميل](/manual/proxy/client#تجاوز-حركة-البيانات-للمستخدمين-الصينيين-traffic-bypass-usage-for-chinese-users).

**4**:

راجع [DNS](/configuration/dns) و[خادم DNS](/configuration/dns/server) و[قواعد DNS](/configuration/dns/rule).

بفضل هذه الميزة، لم تعد طلبات DNS تتسرّب في الحالة المذكورة في `alpha.1`، لذا حُدّث [مثال العميل](/manual/proxy/client#تجاوز-حركة-البيانات-للمستخدمين-الصينيين-traffic-bypass-usage-for-chinese-users).

**5**:

تتيح الميزة الجديدة تخزين نتائج فحص [حقول تصفية العناوين القديمة](/configuration/dns/rule/#حقول-تصفية-العناوين-القديمة-legacy-address-filter-fields) مؤقتًا حتى انتهاء صلاحيتها.

**6**:

راجع وارد [TUN](/configuration/inbound/tun).

**7**:

راجع [قاعدة DNS](/configuration/dns/rule/).

**8**:

راجع [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* إصلاحات وتحسينات

#### 1.9.0-rc.20

* إعطاء الأولوية لـ `*_route_address` في التوجيه التلقائي على Linux
* إصلاح `*_route_address` في التوجيه التلقائي على Darwin

#### 1.8.14

* إصلاح خطأ يسبب انهيار Hysteria2
* إصلاحات وتحسينات

#### 1.9.0-rc.18

* إضافة دعم البادئات المخصصة إلى خيارات الشبكة الفرعية للعميل في EDNS0
* إصلاح تعطل Hysteria2
* إصلاح تلف بيانات `store_rdrc`
* تحديث quic-go إلى v0.43.1
* إصلاحات وتحسينات

#### 1.9.0-rc.16

* الحد من أثر هجمات TunnelVision **1**
* إصلاحات وتحسينات

**1**:

راجع [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* إصلاحات وتحسينات

#### 1.8.13

* إصلاح تعيين عناوين fake-ip
* إصلاحات وتحسينات

#### 1.9.0-rc.14

* إصلاحات وتحسينات

#### 1.9.0-rc.13

* تحديث بروتوكول Hysteria
* تحديث quic-go إلى v0.43.0
* تحديث gVisor إلى 20240422.0
* إصلاحات وتحسينات

#### 1.8.12

* أصبح لدينا الآن مستودعان رسميان لـ APT وDNF **1**
* إصلاح قيمة MTU للحزم في البروتوكولات القائمة على QUIC
* إصلاحات وتحسينات

**1**:

يشملان الإصدارات المستقرة والتجريبية. راجع <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* إصلاحات وتحسينات

#### 1.8.11

* إصلاحات وتحسينات

#### 1.8.10

* إصلاحات وتحسينات

#### 1.9.0-beta.17

* تحديث `quic-go` إلى v0.42.0
* إصلاحات وتحسينات

#### 1.9.0-beta.16

* إصلاحات وتحسينات

_أوقفت Apple مؤقتًا توزيع تطبيقنا عبر TestFlight (ربما بسبب كثرة الإصدارات التجريبية)، لذا يتعذر حاليًا الانضمام إلى الاختبار أو تثبيت تطبيق sing-box التجريبي أو تحديثه. يرجى التحلي بالصبر ريثما تُحل المشكلة._

#### 1.9.0-beta.14

* تحديث gVisor إلى 20240212.0-65-g71212d503
* إصلاحات وتحسينات

#### 1.8.9

* إصلاحات وتحسينات

#### 1.8.8

* إصلاحات وتحسينات

#### 1.9.0-beta.7

* إصلاحات وتحسينات

#### 1.9.0-beta.6

* إصلاح عناصر تصفية العناوين في قواعد DNS **1**
* إصلاح إرسال صادر DNS ردودًا ببيانات خاطئة
* إصلاحات وتحسينات

**1**:

أُصلحت مشكلة كانت تؤدي في بعض الحالات إلى رفض قاعدة DNS لتصفية العناوين عن طريق الخطأ. إذا كنت قد فعّلت `store_rdrc` لحفظ النتائج، فقد يكون من المفيد مسح ملف التخزين المؤقت.

#### 1.8.7

* إصلاحات وتحسينات

#### 1.9.0-alpha.15

* إصلاحات وتحسينات

#### 1.9.0-alpha.14

* تحسين آلية اقتطاع ردود DNS
* إصلاحات وتحسينات

#### 1.9.0-alpha.13

* إصلاحات وتحسينات

#### 1.8.6

* إصلاحات وتحسينات

#### 1.9.0-alpha.12

* معالجة أحداث الطاقة في Windows
* تعطيل التخزين المؤقت دائمًا لنقل DNS من نوع fake-ip عند تعطيل `dns.independent_cache`
* إصلاحات وتحسينات

#### 1.9.0-alpha.11

* إصلاح غياب العنصر `rule_set_ipcidr_match_source` عن قواعد DNS **1**
* إصلاحات وتحسينات

**1**:

راجع [قاعدة DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* إضافة الخيارين `bypass_domain` و`search_domain` لوكيل HTTP الخاص بالمنصة **1**
* إصلاحات وتحسينات

**1**:

راجع وارد [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* إضافة دعم التخزين المؤقت لردود DNS المرفوضة **1**
* إصلاحات وتحسينات

**1**:

تتيح الميزة الجديدة تخزين نتائج فحص [حقول تصفية العناوين القديمة](/configuration/dns/rule/#حقول-تصفية-العناوين-القديمة-legacy-address-filter-fields) مؤقتًا حتى انتهاء صلاحيتها.

#### 1.9.0-alpha.7

* تحديث gVisor إلى 20240206.0
* إصلاحات وتحسينات

#### 1.9.0-alpha.6

* إصلاحات وتحسينات

#### 1.9.0-alpha.3

* تحديث `quic-go` إلى v0.41.0
* إصلاحات وتحسينات

#### 1.9.0-alpha.2

* إضافة دعم خيارات DNS ‏`client-subnet` **1**
* إصلاحات وتحسينات

**1**:

راجع [DNS](/configuration/dns) و[خادم DNS](/configuration/dns/server) و[قواعد DNS](/configuration/dns/rule).

بفضل هذه الميزة، لم تعد طلبات DNS تتسرّب في الحالة المذكورة في `alpha.1`، لذا حُدّث [مثال العميل](/manual/proxy/client#تجاوز-حركة-البيانات-للمستخدمين-الصينيين-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* تحديث سلوك `domain_suffix` **1**
* تحديث تنسيق `process_path` على Windows **2**
* إضافة عناصر لتصفية العناوين في قواعد DNS **3**

**1**:

راجع [الترحيل](/migration/#تحديث-سلوك-domain_suffix-domain_suffix-behavior-update).

**2**:

راجع [الترحيل](/migration/#تحديث-تنسيق-process_path-على-windows-process_path-format-update-on-windows).

**3**:

تتيح ميزة DNS الجديدة استثناء المواقع الصينية من المرور عبر الوكيل بمزيد من الدقة من خلال **تسريبات DNS**. عند استخدام هذه الطريقة، يجب تجنّب استخدام DNS محلي غير مشفر.

راجع [حقول تصفية العناوين القديمة](/configuration/dns/rule#حقول-تصفية-العناوين-القديمة-legacy-address-filter-fields).

حُدّث [مثال العميل](/manual/proxy/client#تجاوز-حركة-البيانات-للمستخدمين-الصينيين-traffic-bypass-usage-for-chinese-users).

#### 1.8.5

* إصلاحات وتحسينات

#### 1.8.4

* إصلاحات وتحسينات

#### 1.8.2

* إصلاحات وتحسينات

#### 1.8.1

* إصلاحات وتحسينات

### 1.8.0

* إصلاحات وتحسينات

تغييرات مهمة منذ 1.7:

* نقل إعدادات ملف التخزين المؤقت من Clash API إلى خيارات مستقلة **1**
* تقديم [مجموعات القواعد](/configuration/rule-set/) **2**
* إضافة الأوامر `sing-box geoip` و`sing-box geosite` و`sing-box rule-set` **3**
* السماح بتداخل القواعد المنطقية **4**
* فصل قاعدتَي `source_ip_is_private` و`ip_is_private` **5**
* إضافة معلومات عن السياق إلى رسالة خطأ فك ترميز JSON **6**
* رفض استعلامات fake-ip الداخلية **7**
* إضافة دعم GSO إلى TUN وواجهة WireGuard على مستوى النظام **8**
* إضافة `idle_timeout` إلى صادر URLTest **9**
* إضافة آلية بسيطة لاكتشاف حلقات الاتصال
* تحسين استهلاك الاتصالات الخاملة للذاكرة
* تحديث uTLS إلى 1.5.4 **10**
* تحديث التبعيات **11**

**1**:

راجع [ملف التخزين المؤقت](/configuration/experimental/cache-file/) و[الترحيل](/migration/#ترحيل-ملف-التخزين-المؤقت-من-clash-api-إلى-خيارات-مستقلة-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

مجموعة القواعد هي مجموعة مستقلة من القواعد يمكن تحويلها إلى صيغة ثنائية لتحسين الأداء. وبالمقارنة مع موارد GeoIP وGeosite القديمة، تدعم مجموعات القواعد أنواعًا أكثر من القواعد، وتُحمَّل بسرعة أكبر، وتستهلك ذاكرة أقل، ويمكن تحديثها تلقائيًا.

راجع [التوجيه#rule_set](/configuration/route/#rule_set) و[قاعدة التوجيه](/configuration/route/rule/) و[قاعدة DNS](/configuration/dns/rule/) و[مجموعة القواعد](/configuration/rule-set/) و[تنسيق المصدر](/configuration/rule-set/source-format/) و[قاعدة Headless](/configuration/rule-set/headless-rule/).

لترحيل موارد GEO، راجع [ترحيل GeoIP إلى مجموعات القواعد](/migration/#ترحيل-geoip-إلى-مجموعات-القواعد-migrate-geoip-to-rule-sets) و[ترحيل Geosite إلى مجموعات القواعد](/migration/#ترحيل-geosite-إلى-مجموعات-القواعد-migrate-geosite-to-rule-sets).

**3**:

تتيح الأوامر الجديدة إدارة موارد GeoIP وGeosite ومجموعات القواعد وتساعد على ترحيل موارد GEO إلى مجموعات القواعد.

**4**:

يمكن الآن تضمين قواعد منطقية داخل قواعد منطقية أخرى في قواعد التوجيه وقواعد DNS وقواعد Headless الجديدة.

**5**:

لم يسبق أن وُجد بلد باسم `private` في GeoIP، بل كان V2Ray ينفذ هذه القاعدة داخليًا. ومع إهمال GeoIP جعلنا القاعدة مستقلة. راجع [الترحيل](/migration/#ترحيل-geoip-إلى-مجموعات-القواعد-migrate-geoip-to-rule-sets).

**6**:

تتضمن أخطاء تحليل JSON الآن مسار المفتاح الحالي. يسري هذا فقط عند البناء باستخدام Go 1.21 أو أحدث.

**7**:

تتخطى جميع استعلامات DNS الداخلية الآن قواعد DNS التي يكون فيها `server` من النوع `fakeip`، ولم يعد من الممكن اختيار `fakeip` خادمًا افتراضيًا لـ DNS.

يهدف هذا التغيير إلى منع الاستخدام غير الصحيح، ولا يتطلب في العادة أي إجراء.

**8**:

راجع وارد [TUN](/configuration/inbound/tun/) وصادر [WireGuard](/configuration/outbound/wireguard/).

**9**:

عندما يظل URLTest خاملًا لفترة معينة، يتوقف اختبار زمن الاستجابة المجدول مؤقتًا.

**10**:

أُضيفت بعض [البصمات](/configuration/shared/tls#utls) الجديدة. وبدءًا من هذا الإصدار، يتطلب uTLS استخدام Go 1.20 على الأقل.

**11**:

تحديث `cloudflare-tls` و`gomobile` و`smux` و`tfo-go` و`wireguard-go` إلى أحدث إصداراتها، وتحديث `quic-go` إلى `0.40.1` و`gvisor` إلى `20231204.0`

#### 1.8.0-rc.11

* إصلاحات وتحسينات

#### 1.7.8

* إصلاحات وتحسينات

#### 1.8.0-rc.10

* إصلاحات وتحسينات

#### 1.7.7

* إصلاح آلية التحقق من `path` في طبقة نقل V2Ray **1**
* إصلاحات وتحسينات

**1**:

راجع [طبقة نقل V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* إصلاحات وتحسينات

#### 1.8.0-rc.3

* إصلاح آلية التحقق من `path` في طبقة نقل V2Ray **1**
* إصلاحات وتحسينات

**1**:

راجع [طبقة نقل V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* إصلاحات وتحسينات

#### 1.8.0-rc.1

* إصلاحات وتحسينات

#### 1.8.0-beta.9

* إضافة آلية بسيطة لاكتشاف حلقات الاتصال
* إصلاحات وتحسينات

#### 1.7.5

* إصلاحات وتحسينات

#### 1.8.0-alpha.17

* إضافة دعم GSO إلى TUN وواجهة WireGuard على مستوى النظام **1**
* تحديث uTLS إلى 1.5.4 **2**
* تحديث التبعيات **3**
* إصلاحات وتحسينات

**1**:

راجع وارد [TUN](/configuration/inbound/tun/) وصادر [WireGuard](/configuration/outbound/wireguard/).

**2**:

أُضيفت بعض [البصمات](/configuration/shared/tls#utls) الجديدة. وبدءًا من هذا الإصدار، يتطلب uTLS استخدام Go 1.20 على الأقل.

**3**:

تحديث `cloudflare-tls` و`gomobile` و`smux` و`tfo-go` و`wireguard-go` إلى أحدث إصداراتها، وتحديث `gvisor` إلى `20231204.0`

قد يعطّل هذا بعض الميزات، حظًا موفقًا!

#### 1.7.4

* إصلاحات وتحسينات

_نظرًا لطول فترة الانتظار، قررنا إصدار هذه النسخة دون انتظار موافقة App Store من Apple، لذا ستتأخر التحديثات على منصات Apple._

#### 1.8.0-alpha.16

* إصلاحات وتحسينات

#### 1.8.0-alpha.15

* بعض التغييرات الفوضوية **1**
* إصلاحات وتحسينات

**1**:

يهدف هذا التغيير إلى تحسين استهلاك الاتصالات الخاملة للذاكرة، وقد تستفيد منه البروتوكولات التالية.

| البروتوكول | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| خادم وكيل HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| تعدد الإرسال | ✗ | ✓ |
| TLS عادي (Trojan أو VLESS دون بروتوكولات فرعية إضافية) | ✓ | /                |
| بروتوكولات أخرى | ✗ | ✗ |

في الوقت نفسه، قد يتعطل أي شيء كان يعمل من قبل، لذا نرجو المبادرة بالإبلاغ عن أي مشكلات في هذا الإصدار.

#### 1.8.0-alpha.13

* إصلاحات وتحسينات

#### 1.8.0-alpha.10

* إضافة `idle_timeout` إلى صادر URLTest **1**
* إصلاحات وتحسينات

**1**:

عندما يظل URLTest خاملًا لفترة معينة، يتوقف اختبار زمن الاستجابة المجدول مؤقتًا.

#### 1.7.2

* إصلاحات وتحسينات

#### 1.8.0-alpha.8

* إضافة معلومات عن السياق إلى رسالة خطأ فك ترميز JSON **1**
* رفض استعلامات fake-ip الداخلية **2**
* إصلاحات وتحسينات

**1**:

تتضمن أخطاء تحليل JSON الآن مسار المفتاح الحالي. يسري هذا فقط عند البناء باستخدام Go 1.21 أو أحدث.

**2**:

تتخطى جميع استعلامات DNS الداخلية الآن قواعد DNS التي يكون فيها `server` من النوع `fakeip`، ولم يعد من الممكن اختيار `fakeip` خادمًا افتراضيًا لـ DNS.

يهدف هذا التغيير إلى منع الاستخدام غير الصحيح، ولا يتطلب في العادة أي إجراء.

#### 1.8.0-alpha.7

* إصلاحات وتحسينات

#### 1.7.1

* إصلاحات وتحسينات

#### 1.8.0-alpha.6

* إصلاح منطق مطابقة مجموعات القواعد **1**
* إصلاحات وتحسينات

**1**:

يمكن الآن اعتبار القواعد الواردة في العنصر `rule_set` مدمجة منطقيًا في القاعدة التي تستخدم مجموعات القواعد، بدلًا من تطبيق منطق AND على كل شيء.

#### 1.8.0-alpha.5

* تهيئة مجموعات القواعد بالتوازي
* فصل قاعدتَي `source_ip_is_private` و`ip_is_private` **1**

**1**:

لم يسبق أن وُجد بلد باسم `private` في GeoIP، بل كان V2Ray ينفذ هذه القاعدة داخليًا. ومع إهمال GeoIP جعلنا القاعدة مستقلة. راجع [الترحيل](/migration/#ترحيل-geoip-إلى-مجموعات-القواعد-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* نقل إعدادات ملف التخزين المؤقت من Clash API إلى خيارات مستقلة **1**
* تقديم [مجموعات القواعد](/configuration/rule-set/) **2**
* إضافة الأوامر `sing-box geoip` و`sing-box geosite` و`sing-box rule-set` **3**
* السماح بتداخل القواعد المنطقية **4**

**1**:

راجع [ملف التخزين المؤقت](/configuration/experimental/cache-file/) و[الترحيل](/migration/#ترحيل-ملف-التخزين-المؤقت-من-clash-api-إلى-خيارات-مستقلة-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

مجموعة القواعد هي مجموعة مستقلة من القواعد يمكن تحويلها إلى صيغة ثنائية لتحسين الأداء. وبالمقارنة مع موارد GeoIP وGeosite القديمة، تدعم مجموعات القواعد أنواعًا أكثر من القواعد، وتُحمَّل بسرعة أكبر، وتستهلك ذاكرة أقل، ويمكن تحديثها تلقائيًا.

راجع [التوجيه#rule_set](/configuration/route/#rule_set) و[قاعدة التوجيه](/configuration/route/rule/) و[قاعدة DNS](/configuration/dns/rule/) و[مجموعة القواعد](/configuration/rule-set/) و[تنسيق المصدر](/configuration/rule-set/source-format/) و[قاعدة Headless](/configuration/rule-set/headless-rule/).

لترحيل موارد GEO، راجع [ترحيل GeoIP إلى مجموعات القواعد](/migration/#ترحيل-geoip-إلى-مجموعات-القواعد-migrate-geoip-to-rule-sets) و[ترحيل Geosite إلى مجموعات القواعد](/migration/#ترحيل-geosite-إلى-مجموعات-القواعد-migrate-geosite-to-rule-sets).

**3**:

تتيح الأوامر الجديدة إدارة موارد GeoIP وGeosite ومجموعات القواعد وتساعد على ترحيل موارد GEO إلى مجموعات القواعد.

**4**:

يمكن الآن تضمين قواعد منطقية داخل قواعد منطقية أخرى في قواعد التوجيه وقواعد DNS وقواعد Headless الجديدة.

### 1.7.0

* إصلاحات وتحسينات

تغييرات مهمة منذ 1.6:

* إضافة [دعم استبعاد المسارات](/configuration/inbound/tun/) إلى وارد TUN
* إضافة `udp_disable_domain_unmapping` إلى [خيارات الاستماع للوارد](/configuration/shared/listen/) **1**
* إضافة دعم [طبقة نقل HTTPUpgrade في V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* نقل خادمَي تعدد الإرسال وUoT إلى الوارد **3**
* إضافة دعم TCP Brutal إلى تعدد الإرسال **4**
* إضافة قاعدتَي `wifi_ssid` و`wifi_bssid` للتوجيه وDNS **5**
* تحديث quic-go إلى v0.40.0
* تحديث gVisor إلى 20231113.0

**1**:

عند تفعيل هذا الخيار، يُرسَل عنوان الحزمة الأصلي في الرد على طلبات وكيل UDP الموجّهة إلى اسم نطاق، بدلًا من اسم النطاق المقابل للعنوان.

يُستخدم هذا الخيار لضمان التوافق مع العملاء الذين لا يدعمون استقبال حزم UDP بعناوين على هيئة أسماء نطاقات، مثل Surge.

**2**:

ظهرت هذه الميزة في V2Ray 5.10.0.

تتفوق طبقة النقل الجديدة HTTPUpgrade على WebSocket في الأداء، وهي أنسب لاستغلال شبكات توصيل المحتوى (CDN).

**3**:

بدءًا من 1.7.0، لم يعد دعم تعدد الإرسال مفعّلًا افتراضيًا، ويجب تفعيله صراحةً في خيارات الوارد.

**4**

تتيح هذه الميزة استخدام خوارزمية Brutal للتحكم في الازدحام من Hysteria مع TCP. يلزم تثبيت وحدة للنواة على خادم Linux. لمزيد من التفاصيل، راجع [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

يتوفر الدعم في العملاء الرسوميين على Android ومنصات Apple فقط.

#### 1.7.0-rc.3

* إصلاحات وتحسينات

#### 1.6.7

* macOS: إضافة زر لإلغاء تثبيت SystemExtension في العميل الرسومي المستقل
* إصلاح غياب سياق المستخدم لاتصالات UDP في واردات TUIC وHysteria2
* إصلاحات وتحسينات

#### 1.7.0-rc.2

* إصلاح غياب سياق المستخدم لاتصالات UDP في واردات TUIC وHysteria2
* macOS: إضافة زر لإلغاء تثبيت SystemExtension في العميل الرسومي المستقل

#### 1.6.6

* إصلاحات وتحسينات

#### 1.7.0-rc.1

* إصلاحات وتحسينات

#### 1.7.0-beta.5

* تحديث gVisor إلى 20231113.0
* إصلاحات وتحسينات

#### 1.7.0-beta.4

* إضافة قاعدتَي `wifi_ssid` و`wifi_bssid` للتوجيه وDNS **1**
* إصلاحات وتحسينات

**1**:

يتوفر الدعم في العملاء الرسوميين على Android ومنصات Apple فقط.

#### 1.7.0-beta.3

* إصلاح إعادة ضبط قيمة TTL الصفرية عن طريق الخطأ
* إصلاحات وتحسينات

#### 1.6.5

* إصلاح تعطل البرنامج عند فشل المصادقة في وارد TUIC
* إصلاحات وتحسينات

#### 1.7.0-beta.2

* إصلاح تعطل البرنامج عند فشل المصادقة في وارد TUIC
* تحديث quic-go إلى v0.40.0
* إصلاحات وتحسينات

#### 1.6.4

* إصلاحات وتحسينات

#### 1.7.0-beta.1

* إصلاحات وتحسينات

#### 1.6.3

* iOS وAndroid: إصلاح التحديث التلقائي للملفات الشخصية
* إصلاحات وتحسينات

#### 1.7.0-alpha.11

* iOS وAndroid: إصلاح التحديث التلقائي للملفات الشخصية
* إصلاحات وتحسينات

#### 1.7.0-alpha.10

* إصلاح عدم عمل tcp-brutal مع TLS
* إصلاح عدم إغلاق عميل Android في بعض الحالات
* إصلاحات وتحسينات

#### 1.6.2

* إصلاحات وتحسينات

#### 1.6.1

* يتوفر الآن [عميل Android](/clients/android/) على متجر Google Play ▶️
* إصلاحات وتحسينات

#### 1.7.0-alpha.6

* إصلاحات وتحسينات

#### 1.7.0-alpha.4

* نقل خادمَي تعدد الإرسال وUoT إلى الوارد **1**
* إضافة دعم TCP Brutal إلى تعدد الإرسال **2**

**1**:

بدءًا من 1.7.0، لم يعد دعم تعدد الإرسال مفعّلًا افتراضيًا، ويجب تفعيله صراحةً في خيارات الوارد.

**2**

تتيح هذه الميزة استخدام خوارزمية Brutal للتحكم في الازدحام من Hysteria مع TCP. يلزم تثبيت وحدة للنواة على خادم Linux. لمزيد من التفاصيل، راجع [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* إضافة دعم [طبقة نقل HTTPUpgrade في V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* إصلاحات وتحسينات

**1**:

ظهرت هذه الميزة في V2Ray 5.10.0.

تتفوق طبقة النقل الجديدة HTTPUpgrade على WebSocket في الأداء، وهي أنسب لاستغلال شبكات توصيل المحتوى (CDN).

### 1.6.0

* إصلاحات وتحسينات

تغييرات مهمة منذ 1.5:

* يتوفر الآن [عميل Apple tvOS](/clients/apple/) على App Store 🍎
* تحديث خوارزمية BBR للتحكم في الازدحام في TUIC وHysteria2 **1**
* تحديث خوارزمية Brutal للتحكم في الازدحام في Hysteria2
* إضافة الخيار `brutal_debug` إلى Hysteria2
* تحديث بروتوكول Hysteria القديم **2**
* إضافة أمر لتوليد زوج مفاتيح لشهادة TLS موقّعة ذاتيًا
* إزالة [الميزات المُهمَلة](/deprecated/) وفقًا للاتفاق

**1**:

لم تخضع أي من تطبيقات خوارزمية BBR للتحكم في الازدحام المكتوبة بلغة Go حتى الآن للمراجعة أو لاختبارات الوحدات. يهدف هذا التحديث إلى معالجة عيوب الإرسال المتعدد في التنفيذ القديم، وقد يتسبب في مشكلات جديدة.

**2**

استنادًا إلى مناقشات مع المطوّر الأصلي، حُدّثت خوارزمية Brutal للتحكم في الازدحام ومعلمات QUIC في البروتوكول القديم (Hysteria 1) لتتوافق مع Hysteria 2.

#### 1.7.0-alpha.2

* إصلاح أخطاء ظهرت في 1.7.0-alpha.1

#### 1.7.0-alpha.1

* إضافة [دعم استبعاد المسارات](/configuration/inbound/tun/) إلى وارد TUN
* إضافة `udp_disable_domain_unmapping` إلى [خيارات الاستماع للوارد](/configuration/shared/listen/) **1**
* إصلاحات وتحسينات

**1**:

عند تفعيل هذا الخيار، يُرسَل عنوان الحزمة الأصلي في الرد على طلبات وكيل UDP الموجّهة إلى اسم نطاق، بدلًا من اسم النطاق المقابل للعنوان.

يُستخدم هذا الخيار لضمان التوافق مع العملاء الذين لا يدعمون استقبال حزم UDP بعناوين على هيئة أسماء نطاقات، مثل Surge.

#### 1.5.5

* إصلاح `auto_route` لاتصالات IPv6 على Linux **1**
* إضافة نسخ متوافقة مع إصدارات Windows وmacOS القديمة **2**
* إصلاحات وتحسينات

**1**:

عند تفعيل `auto_route` وتعطيل `strict_route`، أصبح من الممكن الوصول إلى الجهاز من عناوين IPv6 خارجية.

**2**:

بُنيت هذه النسخ باستخدام Go 1.20، وهو آخر إصدار يعمل على Windows 7 وWindows 8 وWindows Server 2008 وWindows Server 2012 وعلى macOS 10.13 High Sierra وmacOS 10.14 Mojave.

#### 1.6.0-rc.4

* إصلاحات وتحسينات

#### 1.6.0-rc.1

* إضافة نسخ متوافقة مع إصدارات Windows وmacOS القديمة **1**
* إصلاحات وتحسينات

**1**:

بُنيت هذه النسخ باستخدام Go 1.20، وهو آخر إصدار يعمل على Windows 7 وWindows 8 وWindows Server 2008 وWindows Server 2012 وعلى macOS 10.13 High Sierra وmacOS 10.14 Mojave.

#### 1.6.0-beta.4

* إصلاح `auto_route` لاتصالات IPv6 على Linux **1**
* إصلاحات وتحسينات

**1**:

عند تفعيل `auto_route` وتعطيل `strict_route`، أصبح من الممكن الوصول إلى الجهاز من عناوين IPv6 خارجية.

#### 1.5.4

* إصلاح تعطل ذاكرة Clash المؤقتة على أجهزة arm32
* إصلاحات وتحسينات

#### 1.6.0-beta.3

* تحديث بروتوكول Hysteria القديم **1**
* إصلاحات وتحسينات

**1**

استنادًا إلى مناقشات مع المطوّر الأصلي، حُدّثت خوارزمية Brutal للتحكم في الازدحام ومعلمات QUIC في البروتوكول القديم (Hysteria 1) لتتوافق مع Hysteria 2.

#### 1.6.0-beta.2

* إضافة أمر لتوليد زوج مفاتيح لشهادة TLS موقّعة ذاتيًا
* تحديث خوارزمية Brutal للتحكم في الازدحام في Hysteria2
* إصلاح تعطل ذاكرة Clash المؤقتة على أجهزة arm32
* تحديث golang.org/x/net إلى v0.17.0
* إصلاحات وتحسينات

#### 1.6.0-beta.3

* تحديث بروتوكول Hysteria القديم **1**
* إصلاحات وتحسينات

**1**

استنادًا إلى مناقشات مع المطوّر الأصلي، حُدّثت خوارزمية Brutal للتحكم في الازدحام ومعلمات QUIC في البروتوكول القديم (Hysteria 1) لتتوافق مع Hysteria 2.

#### 1.6.0-beta.2

* إضافة أمر لتوليد زوج مفاتيح لشهادة TLS موقّعة ذاتيًا
* تحديث خوارزمية Brutal للتحكم في الازدحام في Hysteria2
* إصلاح تعطل ذاكرة Clash المؤقتة على أجهزة arm32
* تحديث golang.org/x/net إلى v0.17.0
* إصلاحات وتحسينات

#### 1.5.3

* إصلاح التوافق مع Android 14
* إصلاحات وتحسينات

#### 1.6.0-beta.1

* إصلاحات وتحسينات

#### 1.6.0-alpha.5

* إصلاح التوافق مع Android 14
* تحديث خوارزمية BBR للتحكم في الازدحام في TUIC وHysteria2 **1**
* إصلاحات وتحسينات

**1**:

لم تخضع أي من تطبيقات خوارزمية BBR للتحكم في الازدحام المكتوبة بلغة Go حتى الآن للمراجعة أو لاختبارات الوحدات. يهدف هذا التحديث إلى إصلاح تسرّب للذاكرة في التنفيذ الجديد الذي قُدّم في 1.6.0-alpha.1، وقد يتسبب في مشكلات جديدة.

#### 1.6.0-alpha.4

* إضافة الخيار `brutal_debug` إلى Hysteria2
* إصلاحات وتحسينات

#### 1.5.2

* يتوفر الآن [عميل Apple tvOS](/clients/apple/) على App Store 🍎
* إصلاحات وتحسينات

#### 1.6.0-alpha.3

* إصلاحات وتحسينات

#### 1.6.0-alpha.2

* إصلاحات وتحسينات

#### 1.5.1

* إصلاحات وتحسينات

#### 1.6.0-alpha.1

* تحديث خوارزمية BBR للتحكم في الازدحام في TUIC وHysteria2 **1**
* تحديث quic-go إلى v0.39.0
* تحديث gVisor إلى 20230814.0
* إزالة [الميزات المُهمَلة](/deprecated/) وفقًا للاتفاق
* إصلاحات وتحسينات

**1**:

لم تخضع أي من تطبيقات خوارزمية BBR للتحكم في الازدحام المكتوبة بلغة Go حتى الآن للمراجعة أو لاختبارات الوحدات. يهدف هذا التحديث إلى معالجة عيوب الإرسال المتعدد في التنفيذ القديم، وقد يتسبب في مشكلات جديدة.

### 1.5.0

* إصلاحات وتحسينات

تغييرات مهمة منذ 1.4:

* إضافة دعم [خادم ECH](/configuration/shared/tls/) إلى TLS
* تحسين إعدادات عميل TLS ECH
* إضافة مولّد لأزواج مفاتيح TLS ECH **1**
* إضافة دعم TLS ECH إلى البروتوكولات القائمة على QUIC **2**
* إضافة دعم KDE للخيار `set_system_proxy` في وارد HTTP
* إضافة دعم بروتوكول Hysteria2 **3**
* إضافة الخيار `interrupt_exist_connections` إلى صادرَي `Selector` و`URLTest` **4**
* إضافة دعم تحدي DNS01 إلى جهة إصدار شهادات TLS عبر ACME **5**
* إضافة أمر `merge` **6**
* تمييز [الميزات المُهمَلة](/deprecated/)

**1**:

الأمر هو `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

يشمل الدعم جميع الواردات والصادرات، بما فيها `Naiveproxy` و`Hysteria[/2]` و`TUIC` و`V2ray QUIC transport`.

**3**:

راجع [وارد Hysteria2](/configuration/inbound/hysteria2/) و[صادر Hysteria2](/configuration/outbound/hysteria2/)

للاطلاع على وصف البروتوكول، راجع [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

قطع الاتصالات القائمة عند تغيير الصادر المحدد.

يؤثر هذا الإعداد في الاتصالات الواردة فقط، أما الاتصالات الداخلية فتُقطع دائمًا.

**5**:

يقتصر الدعم على `Alibaba Cloud DNS` و`Cloudflare`. راجع [حقول ACME](/configuration/shared/tls#حقول-acme-acme-fields) و[حقول تحدي DNS01](/configuration/shared/dns01_challenge/).

**6**:

يقرأ هذا الأمر أيضًا الموارد المشار إليها بمسارات في ملف الإعدادات، مثل شهادات TLS أو مفاتيح SSH الخاصة، ويضمّن محتواها في الإعدادات بدلًا من المسارات.

#### 1.5.0-rc.6

* إصلاحات وتحسينات

#### 1.4.6

* إصلاحات وتحسينات

#### 1.5.0-rc.5

* إصلاح ثغرة في التحقق من الهوية في وارد SOCKS5
* إصلاحات وتحسينات

**تنبيه أمني**

يعالج هذا التحديث ثغرة في التحقق من الهوية في وارد SOCKS في sing-box. تتيح الثغرة للمهاجم إعداد طلبات خاصة لتجاوز مصادقة المستخدم. نوصي جميع من يتيحون الوصول إلى خوادم SOCKS التي تستخدم مصادقة المستخدمين في بيئة غير آمنة بالتحديث فورًا.

#### 1.4.5

* إصلاح ثغرة في التحقق من الهوية في وارد SOCKS5
* إصلاحات وتحسينات

**تنبيه أمني**

يعالج هذا التحديث ثغرة في التحقق من الهوية في وارد SOCKS في sing-box. تتيح الثغرة للمهاجم إعداد طلبات خاصة لتجاوز مصادقة المستخدم. نوصي جميع من يتيحون الوصول إلى خوادم SOCKS التي تستخدم مصادقة المستخدمين في بيئة غير آمنة بالتحديث فورًا.

#### 1.5.0-rc.3

* إصلاحات وتحسينات

#### 1.5.0-beta.12

* إضافة أمر `merge` **1**
* إصلاحات وتحسينات

**1**:

يقرأ هذا الأمر أيضًا الموارد المشار إليها بمسارات في ملف الإعدادات، مثل شهادات TLS أو مفاتيح SSH الخاصة، ويضمّن محتواها في الإعدادات بدلًا من المسارات.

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

* إضافة دعم تحدي DNS01 إلى جهة إصدار شهادات TLS عبر ACME **1**
* إصلاحات وتحسينات

**1**:

يقتصر الدعم على `Alibaba Cloud DNS` و`Cloudflare`. راجع [حقول ACME](/configuration/shared/tls#حقول-acme-acme-fields) و[حقول تحدي DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* إضافة الخيار `interrupt_exist_connections` إلى صادرَي `Selector` و`URLTest` **1**
* إصلاحات وتحسينات

**1**:

قطع الاتصالات القائمة عند تغيير الصادر المحدد.

يؤثر هذا الإعداد في الاتصالات الواردة فقط، أما الاتصالات الداخلية فتُقطع دائمًا.

#### 1.4.3

* إصلاحات وتحسينات

#### 1.5.0-beta.8

* إصلاحات وتحسينات

#### 1.4.2

* إصلاحات وتحسينات

#### 1.5.0-beta.6

* إصلاح مشكلات التوافق مع خادم Hysteria2 وعميله الرسميين
* إصلاحات وتحسينات
* تمييز [الميزات المُهمَلة](/deprecated/)

#### 1.5.0-beta.3

* إصلاحات وتحسينات
* تحديث وثائق Hysteria2 **1**

**1**:

إضافة ملاحظات توضّح مشكلات التوافق مع خادم Hysteria2 وعميله الرسميين عند استخدام `fastOpen=false` أو عندما تكون قيمة MTU لحزم UDP أكبر من أو تساوي 1200.

#### 1.5.0-beta.2

* إضافة دعم بروتوكول Hysteria2 **1**
* إصلاحات وتحسينات

**1**:

راجع [وارد Hysteria2](/configuration/inbound/hysteria2/) و[صادر Hysteria2](/configuration/outbound/hysteria2/)

للاطلاع على وصف البروتوكول، راجع [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* إضافة دعم [خادم ECH](/configuration/shared/tls/) إلى TLS
* تحسين إعدادات عميل TLS ECH
* إضافة مولّد لأزواج مفاتيح TLS ECH **1**
* إضافة دعم TLS ECH إلى البروتوكولات القائمة على QUIC **2**
* إضافة دعم KDE للخيار `set_system_proxy` في وارد HTTP

**1**:

الأمر هو `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

يشمل الدعم جميع الواردات والصادرات، بما فيها `Naiveproxy` و`Hysteria` و`TUIC` و`V2ray QUIC transport`.

#### 1.4.1

* إصلاحات وتحسينات

### 1.4.0

* إصلاح أخطاء وتحديث التبعيات

تغييرات مهمة منذ 1.3:

* إضافة دعم TUIC **1**
* إضافة الخيار `udp_over_stream` إلى عميل TUIC **2**
* إضافة دعم MultiPath TCP **3**
* إضافة الخيارين `include_interface` و`exclude_interface` إلى وارد TUN
* إيقاف المهام الدورية مؤقتًا عند انقطاع الشبكة أو خمول الجهاز
* تحسين العملاء على Android ومنصات Apple

*1*:

راجع [وارد TUIC](/configuration/inbound/tuic/) و[صادر TUIC](/configuration/outbound/tuic/)

**2**:

هذه نسخة من [بروتوكول UDP عبر TCP](/configuration/shared/udp-over-tcp/) مكيّفة للعمل مع TUIC، تتيح ترحيل بيانات UDP عبر تدفقات QUIC، وهو نمط لا يوفره TUIC. ولأنها بروتوكول إضافي، يلزم استخدام sing-box أو برنامج آخر متوافق مع البروتوكول على الخادم.

لا يقدم هذا النمط أي فائدة في حالات استخدام وكيل UDP المعتادة، وينبغي قصره على ترحيل حركة UDP المتدفقة (تدفقات QUIC في الأساس).

*3*:

يتطلب ذلك بناء sing-box باستخدام Go 1.21.

#### 1.4.0-rc.3

* إصلاحات وتحسينات

#### 1.4.0-rc.2

* إصلاحات وتحسينات

#### 1.4.0-rc.1

* إصلاح UDP في TUIC

#### 1.4.0-beta.6

* إضافة الخيار `udp_over_stream` إلى عميل TUIC **1**
* إضافة الخيارين `include_interface` و`exclude_interface` إلى وارد TUN
* إصلاحات وتحسينات

**1**:

هذه نسخة من [بروتوكول UDP عبر TCP](/configuration/shared/udp-over-tcp/) مكيّفة للعمل مع TUIC، تتيح ترحيل بيانات UDP عبر تدفقات QUIC، وهو نمط لا يوفره TUIC. ولأنها بروتوكول إضافي، يلزم استخدام sing-box أو برنامج آخر متوافق مع البروتوكول على الخادم.

لا يقدم هذا النمط أي فائدة في حالات استخدام وكيل UDP المعتادة، وينبغي قصره على ترحيل حركة UDP المتدفقة (تدفقات QUIC في الأساس).

#### 1.4.0-beta.5

* إصلاحات وتحسينات

#### 1.4.0-beta.4

* العملاء الرسوميون: حفظ حالة توسيع المجموعات
* إصلاحات وتحسينات

#### 1.4.0-beta.3

* إصلاحات وتحسينات

#### 1.4.0-beta.2

* إضافة دعم MultiPath TCP **1**
* إيقاف دعم QUIC مع Go 1.18 و1.19 بسبب تغييرات في المشروع الأصلي
* إصلاحات وتحسينات

*1*:

يتطلب ذلك بناء sing-box باستخدام Go 1.21.

#### 1.4.0-beta.1

* إضافة دعم TUIC **1**
* إيقاف المهام الدورية مؤقتًا عند انقطاع الشبكة أو خمول الجهاز
* إصلاحات وتحسينات

*1*:

راجع [وارد TUIC](/configuration/inbound/tuic/) و[صادر TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* إصلاحات وتحسينات

#### 1.3.5

* إصلاحات وتحسينات
* تقديم تطبيقات العميل لدينا لنظام [Apple tvOS](/clients/apple/) **1**
* إضافة دعم ضبط الوكيل لكل تطبيق وتشغيل الإجراءات عند تثبيت التطبيقات أو تحديثها في عميل Android
* إضافة دعم مشاركة الملفات الشخصية إلى عملاء Android وiOS وmacOS

**1**:

نظرًا إلى أن التطبيق يتطلب tvOS 17، يتعذر حاليًا تقديمه إلى App Store ولا يمكن تنزيله إلا عبر TestFlight.

#### 1.3.4

* إصلاحات وتحسينات
* نحن الآن على [App Store](https://apps.apple.com/us/app/sing-box/id6451272673)، مجانًا دائمًا! تجدر الإشارة إلى أن طرح إصدارات المتجر سيتأخر لأن عملية المراجعة أصبحت أكثر صرامةً وأبطأ.
* أعددنا نسخة مستقلة من عميل macOS (يعتمد امتداد التطبيق الأصلي على التوزيع عبر App Store)، ويمكن تنزيلها من بين ملفات الإصدار باسم SFM-version-universal.zip.

#### 1.3.3

* إصلاحات وتحسينات

#### 1.3.1-rc.1

* إصلاح أخطاء وتحديث التبعيات

#### 1.3.1-beta.3

* تقديم تطبيقَي العميل الجديدين لنظامَي [iOS](/clients/apple/) و[macOS](/clients/apple/) **1**
* إصلاحات وتحسينات

**1**:

توقّف كل من رابط TestFlight القديم والتطبيق القديم عن العمل.

#### 1.3.1-beta.2

* إصلاح أخطاء وتحديث التبعيات

#### 1.3.1-beta.1

* إصلاحات وتحسينات

### 1.3.0

* إصلاح أخطاء وتحديث التبعيات

تغييرات مهمة منذ 1.2:

* إضافة دعم [FakeIP](/configuration/dns/fakeip/) **1**
* تحسين تعدد الإرسال **2**
* إضافة دعم [التعيين العكسي لعناوين DNS](/configuration/dns#reverse_mapping)
* إضافة إجراء قاعدة DNS ‏`rewrite_ttl`
* إضافة الخيار `store_fakeip` إلى Clash API
* إضافة دعم تعدد النظراء إلى صادر [WireGuard](/configuration/outbound/wireguard#peers)
* إضافة إمكانية اكتشاف حلقات الاتصال
* إضافة التوافق مع Clash.Meta API إلى Clash API
* تنزيل Yacd-meta افتراضيًا إذا كان مجلد `external_ui` المحدد لـ Clash فارغًا
* إضافة خيارَي المسار والترويسات إلى صادر HTTP
* إعادة إجراء اختبار URLTest بعد تغيّر الشبكة
* إصلاح مكدس `system` في TUN على iOS
* إصلاح مراقبة الشبكة على Android وiOS
* تحديث بروتوكولَي VLESS وXUDP
* تمكين استخدام splice مع أنظمة إحصاءات حركة المرور مثل Clash API
* خفض استهلاك الاتصالات الخاملة للذاكرة بشكل ملحوظ
* تحسين التخزين المؤقت لنتائج DNS
* إضافة [خيار DNS](/configuration/dns#independent_cache) ‏`independent_cache`
* إعادة تنفيذ عميل Shadowsocks
* إضافة دعم تعدد الإرسال إلى صادر VLESS
* إضافة قواعد جدار حماية Windows تلقائيًا لتمكين مكدس TUN الخاص بالنظام من العمل
* إصلاح دعم TLS 1.2 في عميل ShadowTLS
* إضافة [خيار](/configuration/experimental/cache-file/#cache_id) ‏`cache_id` إلى ملف التخزين المؤقت في Clash
* إصلاح نقل DNS من نوع `local` على Android

*1*:

لمزيد من المعلومات، راجع [الأسئلة الشائعة](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

أُضيف بروتوكول جديد لتعدد الإرسال باسم `h2mux` وخيار جديد لتعدد الإرسال باسم `padding`. راجع [تعدد الإرسال](/configuration/shared/multiplex/).

#### 1.3-rc2

* إصلاح نقل DNS من نوع `local` على Android
* إصلاح أخطاء وتحديث التبعيات

#### 1.3-rc1

* إصلاح أخطاء وتحديث التبعيات

#### 1.3-beta14

* إصلاحات وتحسينات

#### 1.3-beta13

* إصلاح تحليل نطاقات fakeip  **1**
* إهمال التوجيه على مستوى الطبقة الثالثة
* إصلاح أخطاء وتحديث التبعيات

**1**:

إذا كان عنوان وجهة الاتصال مستمدًا من fakeip، فستُتخطى قواعد DNS التي تستخدم خادمًا من نوع fakeip.

#### 1.3-beta12

* إضافة قواعد جدار حماية Windows تلقائيًا لتمكين مكدس TUN الخاص بالنظام من العمل
* إصلاح دعم TLS 1.2 في عميل ShadowTLS
* إضافة [خيار](/configuration/experimental/cache-file/#cache_id) ‏`cache_id` إلى ملف التخزين المؤقت في Clash
* إصلاحات وتحسينات

#### 1.3-beta11

* إصلاح أخطاء وتحديث التبعيات

#### 1.3-beta10

* تحسين النسخ المباشر **1**
* تحسين التخزين المؤقت لنتائج DNS
* إضافة [خيار DNS](/configuration/dns#independent_cache) ‏`independent_cache`
* إعادة تنفيذ عميل Shadowsocks **2**
* إضافة دعم تعدد الإرسال إلى صادر VLESS
* ضبط آلية إبقاء اتصالات TCP نشطة عند استخدام مكدس gVisor في WireGuard
* إصلاحات وتحسينات

**1**:

* تمكين استخدام splice مع أنظمة إحصاءات حركة المرور مثل Clash API
* خفض استهلاك الاتصالات الخاملة للذاكرة بشكل ملحوظ

**2**:

تحسين الأداء وخفض استهلاك الذاكرة.

#### 1.3-beta9

* تحسين تعدد الإرسال **1**
* إصلاحات وتحسينات

*1*:

أُضيف بروتوكول جديد لتعدد الإرسال باسم `h2mux` وخيار جديد لتعدد الإرسال باسم `padding`. راجع [تعدد الإرسال](/configuration/shared/multiplex/).

#### 1.2.6

* إصلاح أخطاء وتحديث التبعيات

#### 1.3-beta8

* إصلاح مكدس `system` في TUN على iOS
* إصلاح مراقبة الشبكة على Android وiOS
* تحديث بروتوكولَي VLESS وXUDP **1**
* إصلاحات وتحسينات

*1*:

يكسر هذا التحديث التوافق مع الإصدارات السابقة من XUDP في VLESS عند تفعيل نمط التدفق vision.

#### 1.3-beta7

* إضافة الخيارين `path` و`headers` إلى صادر HTTP
* إضافة دعم تعدد المستخدمين إلى وارد Shadowsocks AEAD القديم
* إصلاحات وتحسينات

#### 1.2.4

* إصلاحات وتحسينات

#### 1.3-beta6

* إصلاح إعادة الاتصال في WireGuard
* إعادة إجراء اختبار URLTest بعد تغيّر الشبكة
* إصلاح أخطاء وتحديث التبعيات

#### 1.3-beta5

* إضافة التوافق مع Clash.Meta API إلى Clash API
* تنزيل Yacd-meta افتراضيًا إذا كان مجلد `external_ui` المحدد لـ Clash فارغًا
* إضافة خيارَي المسار والترويسات إلى صادر HTTP
* إصلاحات وتحسينات

#### 1.3-beta4

* إصلاح أخطاء

#### 1.3-beta2

* تنزيل clash-dashboard إذا كان مجلد `external_ui` المحدد لـ Clash فارغًا
* إصلاح أخطاء وتحديث التبعيات

#### 1.3-beta1

* إضافة دعم [التعيين العكسي لعناوين DNS](/configuration/dns#reverse_mapping)
* إضافة دعم [التوجيه على مستوى الطبقة الثالثة](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* إضافة إجراء قاعدة DNS ‏`rewrite_ttl`
* إضافة دعم [FakeIP](/configuration/dns/fakeip/) **2**
* إضافة الخيار `store_fakeip` إلى Clash API
* إضافة دعم تعدد النظراء إلى صادر [WireGuard](/configuration/outbound/wireguard#peers)
* إضافة إمكانية اكتشاف حلقات الاتصال

*1*:

يمكن حاليًا استخدامه [لتوجيه الاتصالات مباشرةً إلى WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) أو حظر الاتصالات على مستوى طبقة IP.

*2*:

لمزيد من المعلومات، راجع [الأسئلة الشائعة](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* تقديم [تطبيق العميل الجديد لنظام Android](/clients/android/)
* تحسين ترجمة عناوين الوجهة (NAT) لحزم UDP الموجّهة إلى أسماء نطاقات
* تحديث بروتوكول REALITY
* إصلاح حساب قيمة TTL لردود DNS
* إصلاح توافق طبقة نقل HTTP في V2Ray
* إصلاح أخطاء وتحديث التبعيات

#### 1.2.2

* قبول الصادر `any` في قواعد DNS **1**
* إصلاح أخطاء وتحديث التبعيات

*1*:

يمكن الآن استخدام قاعدة الصادر `any` لمطابقة استعلامات عناوين الخوادم بدلًا من إدراج جميع نطاقات الخوادم في قاعدة `domain`.

#### 1.2.1

* إصلاح غياب المضيف الافتراضي عن طلبات طبقة نقل HTTP في V2Ray
* مسح ذاكرة DNS المؤقتة على macOS عند تشغيل TUN أو إغلاقه
* إصلاح توافق اعتراض طلبات DNS في TUN مع systemd-resolved

### 1.2.0

* إصلاح أخطاء وتحديث التبعيات

تغييرات مهمة منذ 1.1:

* تقديم [تطبيق العميل الجديد لنظام iOS](/clients/apple/)
* تقديم [الإصدار الثاني من بروتوكول UDP عبر TCP](/configuration/shared/udp-over-tcp/)
* إضافة [خيارات المنصة](/configuration/inbound/tun#platform) إلى وارد TUN
* إضافة [الإصدار الثالث من بروتوكول ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* إضافة دعم [خادم VLESS](/configuration/inbound/vless/) و[vision](/configuration/outbound/vless#flow)
* إضافة دعم [REALITY TLS](/configuration/shared/tls/)
* إضافة [خدمة NTP](/configuration/ntp/)
* إضافة دعم [خادم DNS عبر DHCP](/configuration/dns/server/)
* إضافة دعم [التحقق من مفتاح المضيف](/configuration/outbound/ssh/) إلى SSH
* إضافة عنصر قاعدة DNS [query_type](/configuration/dns/rule/)
* إضافة دعم الرجوع إلى خيار احتياطي في طبقة نقل V2Ray
* إضافة دعم خادم TLS مخصص إلى طبقات نقل V2Ray القائمة على HTTP
* إضافة دعم التحقق من سلامة الاتصال إلى طبقات نقل V2Ray القائمة على HTTP
* إضافة دعم استخدام ملفات إعدادات متعددة

#### 1.2-rc1

* إصلاح أخطاء وتحديث التبعيات

#### 1.2-beta10

* إضافة دعم استخدام ملفات إعدادات متعددة **1**
* إصلاح أخطاء وتحديث التبعيات

*1*:

يمكن الآن تمرير المعامل `--config` أو `-c` عدة مرات، أو استخدام المعامل الجديد `--config-directory` أو `-C` لتحميل جميع ملفات الإعدادات في مجلد واحد.

تُرتّب ملفات الإعدادات المحمّلة حسب الاسم. للتحكم في ترتيب دمجها، يمكن إضافة بادئة رقمية إلى اسم كل ملف.

#### 1.1.7

* تحسين استقرار خادم VMess
* إصلاح خطأ في تحديد `auto_detect_interface` للواجهة الافتراضية على Windows
* إصلاح أخطاء وتحديث التبعيات

#### 1.2-beta9

* تقديم [الإصدار الثاني من بروتوكول UDP عبر TCP](/configuration/shared/udp-over-tcp/)
* إضافة دعم التحقق من سلامة الاتصال إلى طبقات نقل V2Ray القائمة على HTTP
* إزالة الحد الأقصى لطول short_id في إعدادات REALITY TLS
* إصلاح أخطاء وتحديث التبعيات

#### 1.2-beta8

* تحديث مكتبتَي REALITY وuTLS
* إصلاح خطأ في تحديد `auto_detect_interface` للواجهة الافتراضية على Windows

#### 1.2-beta7

* إصلاح مشكلة التوافق بين البروتوكول الفرعي vision في VLESS وعميل Xray-core
* تحسين استقرار خادم VMess

#### 1.2-beta6

* تقديم [تطبيق العميل الجديد لنظام iOS](/clients/apple/)
* إضافة [خيارات المنصة](/configuration/inbound/tun#platform) إلى وارد TUN
* إضافة دعم خادم TLS مخصص إلى طبقات نقل V2Ray القائمة على HTTP
* إضافة أوامر التوليد
* تفعيل XUDP افتراضيًا في VLESS
* تحديث خادم REALITY
* تحديث بروتوكول vision
* إصلاح [إعداد التدفق للمستخدم في خادم VLESS](/configuration/inbound/vless#usersflow)
* إصلاحات للأخطاء
* تحديث التبعيات

#### 1.2-beta5

* إضافة دعم [خادم VLESS](/configuration/inbound/vless/) و[vision](/configuration/outbound/vless#flow)
* إضافة دعم [REALITY TLS](/configuration/shared/tls/)
* إصلاح مطابقة العناوين الخاصة

#### 1.1.6

* تحسين طلبات VMess
* إصلاح إعادة توجيه IPv6 على Linux
* إصلاح مطابقة العناوين الخاصة في GeoIP
* إصلاح تحليل رسائل UDP في Hysteria
* إصلاح رد الاتصال في SOCKS
* تعطيل حماية ترويسة VMess عند تفعيل طبقة النقل
* تحديث رقم إصدار QUIC v2 وقيمة الملح الأولية

#### 1.2-beta4

* إضافة [خدمة NTP](/configuration/ntp/)
* إضافة دعم تعدد أسماء الخوادم والمستخدمين إلى ShadowTLS
* إضافة دعم الوضع الصارم إلى ShadowTLS v3
* إضافة دعم uTLS إلى ShadowTLS v3

#### 1.2-beta3

* تحديث رقم إصدار QUIC v2 وقيمة الملح الأولية
* إصلاح تنفيذ ShadowTLS v3

#### 1.2-beta2

* إضافة [الإصدار الثالث من بروتوكول ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* إضافة دعم الرجوع إلى خيار احتياطي في طبقة نقل V2Ray
* إصلاح تحليل رسائل UDP في Hysteria
* إصلاح رد الاتصال في SOCKS
* تعطيل حماية ترويسة VMess عند تفعيل طبقة النقل

#### 1.2-beta1

* إضافة دعم [خادم DNS عبر DHCP](/configuration/dns/server/)
* إضافة دعم [التحقق من مفتاح المضيف](/configuration/outbound/ssh/) إلى SSH
* إضافة عنصر قاعدة DNS [query_type](/configuration/dns/rule/)
* إضافة واجهة [إحصاءات المستخدمين](/configuration/experimental/v2ray-api/#statsusers) البرمجية في V2Ray
* إضافة واجهة برمجية جديدة لاستعلامات DNS في Clash
* تحسين طلبات VMess
* إصلاح إعادة توجيه IPv6 على Linux
* إصلاح مطابقة العناوين الخاصة في GeoIP

#### 1.1.5

* إضافة دعم Go 1.20
* إصلاح القيمة الافتراضية لراية DF في الوارد
* إصلاح التوجيه حسب auth_user في وارد Naive
* إصلاح ترويسة gRPC Lite
* تجاهل حالة الأحرف في أسماء النطاقات ضمن قواعد التوجيه

#### 1.1.4

* إصلاح سجل DNS
* إصلاح محاولة الكتابة إلى اتصال HTTP/2 بعد إغلاقه
* إصلاح إنشاء طبقة نقل DNS عبر UDP من عنوان IPv6 مجرّد

#### 1.1.2

* إصلاح المصادقة في وكيل HTTP
* إصلاح استخراج هوية المستخدم من اتصال ينقل الحزم عبر تدفق
* إصلاح قيمة TTL لردود DNS
* إصلاح تجاوز إعدادات اتصال الحزم
* تجنّب استبدال قائمة استثناءات وكيل النظام
* تحسين سجل DNS

#### 1.1.1

* إصلاح إعدادات ACME
* إصلاح اتصال الحزم في VMess
* كتم رسالة خطأ ضبط راية DF في quic-go

#### 1.1

* إصلاح إغلاق ذاكرة Clash المؤقتة

تغييرات مهمة منذ 1.0:

* إضافة دعم العمل مع VpnService في Android
* إضافة دعم TUN إلى صادر WireGuard
* إضافة مكدس TUN الخاص بالنظام
* إضافة مرشّح لاستبعاد التعليقات من الإعدادات
* إضافة خيار يسمح بجعل ترويسة بروتوكول PROXY اختيارية
* إضافة دعم وضع Clash وحفظه بين مرات التشغيل
* إضافة دعم TLS ECH وuTLS إلى خيارات TLS للاتصالات الصادرة
* تضمين simple-obfs وv2ray-plugin
* إضافة صادر ShadowsocksR
* إضافة صادر VLESS ودعم XUDP
* تخطّي انتظار رد مصافحة TCP في Hysteria
* إضافة دعم تعدد الإرسال في V2Ray إلى جميع الواردات
* إضافة دعم XUDP إلى VMess
* تحسين آلية الكتابة في WebSocket
* تحسين آلية إعادة إرسال الردود في TProxy
* إصلاح تسرّب DNS الناجم عن سلوك Windows المعتاد عند تحليل أسماء النطاقات عبر واجهات شبكة متعددة
* إضافة خيار الاستماع sniff_timeout
* إضافة دعم المسارات المخصصة إلى TUN
* إضافة خيار لتخصيص البايتات المحجوزة في WireGuard
* تقسيم bind_address إلى حقلين منفصلين لـ IPv4 وIPv6
* إضافة دعم ShadowTLS v1 وv2

#### 1.1-rc1

* إصلاح إعدادات TLS لخادم HTTP/2
* إصلاح تعطل البرنامج عند إدخال طريقة تشفير غير صالحة في وارد Shadowsocks متعدد المستخدمين
* إصلاح الاستماع لاتصالات UDP
* إصلاح التحقق من الحزم غير الصالحة على macOS

#### 1.1-beta18

* تعزيز حماية خادم ShadowTLS من الفحص النشط **1**

**1**:

أُزيل الخيار `fallback_after`.

#### 1.1-beta17

* إصلاح خادم ShadowTLS **1**

*1*:

أُضيف الخيار [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* إضافة دعم آلية المهل الجديدة في x/h2
* إصلاح النسخ عبر الأنابيب
* إصلاح فك تشفير حزم XPlus
* إصلاح مطابقة أسماء العمليات على macOS Ventura
* إصلاح آلية إبقاء الاتصال نشطًا في smux
* إصلاح المخزن المؤقت لطلبات VMess
* إصلاح طبقة نقل h2c
* إصلاح GeoIP في Tor
* إصلاح اتصال UDP لعميل تعدد الإرسال
* إصلاح الاستراتيجية الافتراضية لنقل DNS

#### 1.1-beta16

* تحسين خادم ShadowTLS
* إصلاح الاستراتيجية الافتراضية لنقل DNS
* تحديث uTLS إلى v1.2.0

#### 1.1-beta15

* إضافة دعم آلية المهل الجديدة في x/h2
* إصلاح اتصال UDP لعميل تعدد الإرسال
* إصلاح المخزن المؤقت لبيانات DNS
* إصلاح إعادة محاولة استعلامات DNS عبر QUIC
* إصلاح إنشاء إعدادات TLS
* إصلاح تفاوض ALPN في WebSocket
* إصلاح GeoIP في Tor

#### 1.1-beta14

* إضافة دعم تعدد المستخدمين إلى وارد Hysteria **1**
* إضافة دعم عميل TLS مخصص إلى التنفيذ القياسي لـ gRPC
* إصلاح آلية إبقاء الاتصال نشطًا في smux
* إصلاح المخزن المؤقت لطلبات VMess
* إصلاح سلوك خادم DNS المحلي الافتراضي
* إصلاح طبقة نقل h2c

*1*:

حلّ الحقل `users` محل الحقلين `auth` و`auth_str`.

#### 1.1-beta13

* إضافة خيار لتخصيص عدد عمليات المعالجة المتوازية في صادر WireGuard
* تقسيم bind_address إلى حقلين منفصلين لـ IPv4 وIPv6
* نقل التحكم في WFP إلى وضع التوجيه الصارم
* إصلاح انهيار صادر WireGuard عند إغلاقه
* إصلاح مطابقة أسماء العمليات على macOS Ventura
* إصلاح ترحيل اتصالات QUIC بمساهمة @HyNetwork
* إصلاح معالجة SNI لعميل QUIC بمساهمة @HyNetwork

#### 1.1-beta12

* إصلاح إعدادات uTLS
* تحديث quic-go إلى v0.30.0
* تحديث cloudflare-tls إلى go1.18.7

#### 1.1-beta11

* إضافة خيار لتخصيص البايتات المحجوزة في WireGuard
* إصلاح ShadowTLS v2
* إصلاح نقل DNS عبر HTTP/3
* إصلاح النسخ عبر الأنابيب
* إصلاح فك تشفير حزم XPlus
* إصلاح واجهة V2Ray API
* كتم رسالة خطأ عدم توفر شبكة
* تحسين نقل DNS المحلي

#### 1.1-beta10

* إضافة خيار الاستماع [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* إضافة دعم [المسارات المخصصة](/configuration/inbound/tun#inet4_route_address) إلى TUN **1**
* إصلاح مراقبة واجهات الشبكة
* إصلاح حجز المساحة اللازمة لترويسات WebSocket
* إصلاح مصافحة uTLS
* إصلاح صادر SSH
* إصلاح فحص رسائل ClientHello المجزّأة في QUIC
* إصلاح ضبط راية DF في Hysteria
* إصلاح تجاوز السعة في Naive
* التحقق من الوجهة قبل إنشاء اتصال UDP
* تحديث uTLS إلى v1.1.5
* تحديث tfo-go إلى v2.0.2
* تحديث fsnotify إلى v1.6.0
* تحديث grpc إلى v1.50.1

*1*:

أُزيل `strict_route` على Windows.

#### 1.0.6

* إصلاح صادر SSH
* إصلاح فحص رسائل ClientHello المجزّأة في QUIC
* إصلاح تجاوز السعة في Naive
* التحقق من الوجهة قبل إنشاء اتصال UDP

#### 1.1-beta9

* إصلاح التوجيه على Windows **1**
* إضافة [واجهة إحصاءات V2Ray البرمجية](/configuration/experimental/v2ray-api/)
* إضافة دعم ShadowTLS v2 **2**
* إصلاحات وتحسينات

**1**:

* إصلاح تسرّب DNS الناجم عن [السلوك المعتاد لتحليل أسماء النطاقات عبر واجهات شبكة متعددة](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) في Windows
* مسح ذاكرة DNS المؤقتة في Windows عند بدء التشغيل والإغلاق

**2**:

راجع [وارد ShadowTLS](/configuration/inbound/shadowtls#version) و[صادر ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* إصلاح تسرّب الموارد عند الإغلاق
* تحسين آلية الكتابة في WebSocket
* تحسين آلية إعادة إرسال الردود في TProxy
* تحسين معالجة عناوين IPv4 المضمّنة في IPv6
* إصلاح إضافات Shadowsocks
* إصلاح غياب عنوان المصدر عن اتصال النقل
* إصلاح الاتصال الصادر عبر SOCKS5 عند استخدام اسم نطاق مؤهل بالكامل (FQDN)
* إصلاح قراءة عنوان المصدر من grpc-go

#### 1.0.5

* إصلاح غياب عنوان المصدر عن اتصال النقل
* إصلاح الاتصال الصادر عبر SOCKS5 عند استخدام اسم نطاق مؤهل بالكامل (FQDN)
* إصلاح قراءة عنوان المصدر من grpc-go

#### 1.1-beta7

* إضافة دعم تعدد الإرسال في V2Ray ودعم XUDP إلى وارد VMess
* إضافة دعم XUDP إلى صادر VMess
* تعطيل راية DF افتراضيًا في الصادر المباشر
* إصلاح أخطاء في 1.1-beta6

#### 1.1-beta6

* إضافة [صادر URLTest](/configuration/outbound/urltest/)
* إصلاح أخطاء في 1.1-beta5

#### 1.1-beta5

* عرض وسوم البناء في مخرجات الأمر version
* إعادة توجيه صفحة الترحيب في Clash إلى الواجهة الخارجية
* نقل تنفيذ ShadowsocksR إلى Clash
* جعل gVisor اختياريًا **1**
* إعادة هيكلة الشيفرة لاستخدام miekg/dns
* إعادة هيكلة آلية التحكم في الربط
* إصلاح البناء على go1.18
* إصلاح خيار store-selected في Clash
* إصلاح إغلاق اتصالات gRPC
* إصلاح منطق مطابقة قواعد المنافذ
* إصلاح نوع الوكيل في Clash API

*1*:

حلّ وسم البناء `with_gvisor` محل `no_gvisor`.

أصبح system مكدس TUN الافتراضي.

#### 1.0.4

* إصلاح إغلاق اتصالات gRPC
* إصلاح منطق مطابقة قواعد المنافذ
* إصلاح نوع الوكيل في Clash API

#### 1.1-beta4

* تضمين simple-obfs وv2ray-plugin ضمن [إضافات Shadowsocks](/configuration/outbound/shadowsocks#plugin)
* إضافة [صادر ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* إضافة [صادر VLESS ودعم XUDP](/configuration/outbound/vless/)
* تخطّي انتظار رد مصافحة TCP في Hysteria
* إصلاح عميل SOCKS4
* إصلاح وارد Hysteria
* إصلاح الكتابة المتزامنة

#### 1.0.3

* إصلاح عميل SOCKS4
* إصلاح وارد Hysteria
* إصلاح الكتابة المتزامنة

#### 1.1-beta3

* إصلاح استخدام عميل TLS مخصص في عميل HTTP/2
* إصلاح أخطاء في 1.1-beta2

#### 1.1-beta2

* إضافة دعم وضع Clash وحفظه بين مرات التشغيل **1**
* إضافة دعم TLS ECH وuTLS إلى خيارات TLS للاتصالات الصادرة **2**
* إصلاح طلبات SOCKS4
* إصلاح معالجة نتائج DNS الفارغة

*1*:

أصبح تبديل الأوضاع عبر Clash API واستخدام `store-selected` مدعومين الآن. راجع [الميزات التجريبية](/configuration/experimental/).

*2*:

‏ECH ‏(Encrypted Client Hello) هو امتداد لـ TLS يتيح للعميل تشفير الجزء الأول من رسالة ClientHello. راجع [TLS#ECH](/configuration/shared/tls/#حقول-ech-ech-fields).

‏uTLS نسخة متفرعة من "crypto/tls" تساعد على مقاومة التعرف على العميل من بصمة ClientHello. راجع [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* إصلاح طلبات SOCKS4
* إصلاح معالجة نتائج DNS الفارغة

#### 1.1-beta1

* إضافة دعم العمل مع VpnService في Android **1**
* إضافة دعم TUN إلى صادر WireGuard **2**
* إضافة مكدس TUN الخاص بالنظام **3**
* إضافة مرشّح لاستبعاد التعليقات من الإعدادات **4**
* إضافة خيار يسمح بجعل ترويسة بروتوكول PROXY اختيارية
* إضافة دعم إغلاق أحد اتجاهَي الاتصال في smux
* ضبط راية DF لحزم UDP افتراضيًا **5**
* تعيين قيمة MTU الافتراضية لواجهة TUN إلى 9000
* تحديث gVisor إلى 20220905.0

*1*:

في الإصدارات السابقة، لم يكن VPN على Android يعمل عند تفعيل TUN.

أصبح استخدام TUN عبر VPN وVPN عبر TUN مدعومًا الآن. راجع [وارد TUN](/configuration/inbound/tun#auto_route).

*2*:

في الإصدارات السابقة، كان صادر WireGuard يعتمد على واجهة gVisor الافتراضية ذات الأداء الأقل.

أصبح يحقق أداءً مماثلًا لأداء wireguard-go بفضل دعمه التلقائي لواجهة النظام.

*3*:

لا يعتمد هذا المكدس على gVisor ويقدم أداءً أفضل في بعض الحالات.

يتوافق هذا المكدس مع عدد أقل من الأنظمة، وقد لا يكون متاحًا في بعض البيئات.

*4*:

أصبح من الممكن استخدام ملفات إعدادات JSON تحتوي على تعليقات.

*5*:

تُمنع الآن تجزئة حزم UDP افتراضيًا.

تُعطَّل التجزئة افتراضيًا أيضًا في كل من shadowsocks-libev وshadowsocks-rust وquic-go.

راجع [حقول الاتصال](/configuration/shared/dial#udp_fragment) و[حقول الاستماع](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* إصلاح مطابقة عناوين IPv4 المضمّنة في IPv6 في ip_cidr
* إصلاح خطأ في تنسيق مستوى التسجيل في Clash API
* إصلاح ظهور نوع الوكيل على أنه غير معروف في Clash API

#### 1.0

* إصلاح إعادة الاتصال في WireGuard
* إصلاح وارد Naive
* إصلاح رسالة الخطأ المتعلقة بتنسيق JSON
* إصلاح معالجة إشارة إنهاء VMess
* إصلاح خطأ في تدفقات Hysteria
* إصلاح إغلاق المستمع عند فشل proxyproto

#### 1.0-rc1

* إصلاح كتابة الطابع الزمني للسجل
* إصلاح كتابة قيمة صفرية
* إصلاح إنشاء الاتصالات بالتوازي في الصادر المباشر
* إصلاح كتابة حزم UDP في Trojan
* إصلاح توجيه استعلامات DNS
* إضافة دعم السمات إلى Geosite
* تحديث وثائق [حقول الاتصال](/configuration/shared/dial/)

#### 1.0-beta3

* إضافة دعم [ربط الواردات في سلسلة](/configuration/shared/listen#detour)
* إضافة عنصر القاعدة process_path
* إضافة دعم إعادة التوجيه على macOS
* إضافة [وارد](/configuration/inbound/shadowtls/) و[صادر](/configuration/outbound/shadowtls/) و[أمثلة](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) لبروتوكول ShadowTLS
* إصلاح البحث عن حزم Android لحسابات المستخدمين غير المالكين للجهاز
* إصلاح شرط التحقق من نوع socksaddr
* إصلاح حالة جلسة smux
* إعادة تنظيم وثائق الواردات والصادرات
* إصلاحات طفيفة

#### 1.0-beta2

* إضافة الخيار strict_route إلى [وارد TUN](/configuration/inbound/tun#strict_route)
* إضافة دعم packetaddr إلى [صادر VMess](/configuration/outbound/vmess/#packet_encoding)
* إضافة تنفيذ بديل لبروتوكول gRPC بأداء أفضل
* إضافة [صورة Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* إصلاح تجاوز الوجهة بناءً على نتائج فحص البروتوكول

#### 1.0-beta1

* الإصدار الأول

##### 2022/08/26

* إصلاح توجيه IPv6 على Linux
* إصلاح قراءة رسائل DNS

##### 2022/08/25

* استخدام zero بدلًا من auto في VMess عند تفعيل TLS
* إضافة دعم الاتصال الاحتياطي في Trojan حسب ALPN
* تحسين قاعدة ip_cidr
* إصلاح تنسيق bind_address
* إصلاح تعامل وكيل HTTP مع الردود المضغوطة
* إصلاح توجيه الاتصالات

##### 2022/08/24

* إصلاح الحشو في Naive
* إصلاح مسار البحث في Unix
* إصلاح إغلاق الاتصالات غير مزدوجة الاتجاه
* إضافة دعم EAB إلى ACME
* إصلاح الإغلاق المبكر على Windows والتعامل مع جميع الاستثناءات
* تقديم ترجمة أولية للوثائق إلى الصينية المبسطة (zh-CN)

##### 2022/08/23

* إضافة دعم [طبقة نقل V2Ray](/configuration/shared/v2ray-transport/) إلى VMess وTrojan
* السماح بطلبات HTTP غير المشفرة في وارد Naive (يمكن الآن استخدامه مع nginx)
* إضافة دعم بروتوكول PROXY
* تحرير الذاكرة بعد بدء التشغيل
* تحليل الترويسة X-Forward-For في طلبات HTTP
* معالجة إشارة SIGHUP

##### 2022/08/22

* إضافة إعداد للاستراتيجية لكل [خادم DNS](/configuration/dns/server/)
* إضافة عنوان الربط إلى خيارات الصادر

##### 2022/08/21

* إضافة [صادر Tor](/configuration/outbound/tor/)
* إضافة [صادر SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* محاولة استخراج عنوان IP من حقل اسم النطاق المؤهل بالكامل في socksaddr
* إصلاح قراءة الحزم على Android 12
* إصلاح التوجيه على بعض أجهزة Android
* تحسين آلية البحث عن العمليات على Linux
* إصلاح كتابة طلب المصادقة باسم المستخدم وكلمة المرور في SOCKS5
* تخطّي ربط الاتصال بواجهة شبكة إذا كان عنوان الوجهة خاصًا
* إضافة [آلية الرجوع إلى اتصال احتياطي في Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* إضافة [وارد](/configuration/inbound/hysteria/) و[صادر](/configuration/outbound/hysteria/) لبروتوكول Hysteria
* إضافة [جهة إصدار شهادات TLS عبر ACME](/configuration/shared/tls/)
* السماح بقراءة الإعدادات من الإدخال القياسي (-c stdin)
* تحديث gVisor إلى 20220815.0

##### 2022/08/18

* إصلاح البحث عن العمليات عند استخدام مكدس lwIP
* إصلاح تعطل خادم Shadowsocks
* إصلاح تعطل TUN على Darwin
* إصلاح كتابة السجل إلى ملف

##### 2022/08/17

* تحسين آليات نقل DNS غير المتزامنة

##### 2022/08/16

* إضافة العنصر ip_version إلى قواعد التوجيه وDNS
* إضافة صادر [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* إضافة دعم قواعد معرّف المستخدم (UID) ومستخدم Android والحزمة إلى توجيه [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* إصلاح الكتابة المتزامنة في DNS

##### 2022/08/12

* تحسينات في الأداء
* إضافة خيار UoT إلى صادر [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* إضافة خيار UoT إلى صادر [Shadowsocks](/configuration/outbound/shadowsocks/) ودعم UoT إلى جميع الواردات

##### 2022/08/10

* إضافة وارد [Naive](/configuration/inbound/naive/) بجميع الميزات
* إصلاح خيار خادم DNS الافتراضي [#9] بمساهمة iKirby

##### 2022/08/09

لا يوجد سجل تغييرات قبل هذا التاريخ.

[#9]: https://github.com/SagerNet/sing-box/pull/9
