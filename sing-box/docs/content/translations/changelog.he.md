---
title: יומן שינויים
---

#### 1.15.0-beta.1

* הוספת תמיכה בלקוח ובשרת IKEv2 **1**
* שיפור יכולת הפעולה ההדדית של לקוח MASQUE **2**
* תיקונים ושיפורים

**1**:

נקודות הקצה החדשות [לקוח IKEv2](/configuration/endpoint/ikev2-client/) ו[שרת IKEv2](/configuration/endpoint/ikev2-server/) מספקות תמיכה ב-IKEv2/IPsec VPN. [שרת DNS של IKEv2](/configuration/dns/server/ikev2/) החדש משתמש בהגדרות ה-DNS שמספק שרת ה-VPN.

**2**:

[לקוח MASQUE](/configuration/endpoint/masque-client/) תומך כעת בכתובות מנהרה סטטיות ובאפשרויות פרוטוקול חדשות לצורך תאימות עם שרתים נוספים.

#### 1.15.0-alpha.18

* הוספת תמיכה באימות מחדש עבור נקודת קצה של Tailscale **1**
* תיקונים ושיפורים

**1**:

ניתן כעת לבצע אימות מחדש לנקודת קצה של [Tailscale](/configuration/endpoint/tailscale/) מבלי להתנתק, דרך הלקוחות הגרפיים, לוח הבקרה (Dashboard) או `sing-box api tailscale reauthenticate`.

#### 1.14.9

* iOS/tvOS: דחיית `tun.loopback_address` בגרסאות App Store
* תיקונים ושיפורים

#### 1.15.0-alpha.17

* עדכון tailscale לגרסה v1.106.3
* תיקונים ושיפורים

#### 1.14.8

* תיקונים ושיפורים

#### 1.15.0-alpha.16

* תיקונים ושיפורים

#### 1.14.7

* תיקונים ושיפורים

#### 1.15.0-alpha.15

* תיקונים ושיפורים

#### 1.14.6

* תיקונים ושיפורים

#### 1.15.0-alpha.14

* הסרת התמיכה ב-go1.25 **1**
* תיקון התנגשות בין חבילת הלקוח השולחני ל-Linux לבין חבילת ה-CLI **2**
* עדכון quic-go לגרסה v0.66.0
* עדכון tailscale לגרסה v1.106.1
* תיקונים ושיפורים

**1**:

עקב קשיי תחזוקה, sing-box 1.15.0 דורש לפחות Go 1.26.11 לצורך הידור.

**2**:

שמה של חבילת [הלקוח השולחני](/clients/desktop/) (`SFL`) ל-Linux שונה מ-`sing-box` ל-`sfl`, והיא אינה מתקינה עוד את `/usr/bin/sing-box`. משתמשי SFL קיימים נדרשים להסיר פעם אחת את החבילה הישנה `sing-box` לפני התקנת החבילה החדשה (נתוני ה-daemon ב-`/var/lib/sing-box-daemon` נשמרים).

#### 1.14.5

* עדכון NaiveProxy לגרסה 154.0.8037.49-2
* תיקון התנגשות בין חבילת הלקוח השולחני ל-Linux לבין חבילת ה-CLI **1**
* תיקונים ושיפורים

**1**:

שמה של חבילת [הלקוח השולחני](/clients/desktop/) (`SFL`) ל-Linux שונה מ-`sing-box` ל-`sfl`, והיא אינה מתקינה עוד את `/usr/bin/sing-box`. משתמשי SFL קיימים נדרשים להסיר פעם אחת את החבילה הישנה `sing-box` לפני התקנת החבילה החדשה (נתוני ה-daemon ב-`/var/lib/sing-box-daemon` נשמרים).

#### 1.15.0-alpha.13

* תיקונים ושיפורים

#### 1.14.4

* תיקונים ושיפורים

#### 1.15.0-alpha.12

* תיקונים ושיפורים

#### 1.15.0-alpha.11

* תיקונים ושיפורים

#### 1.14.3

* תיקונים ושיפורים

#### 1.15.0-alpha.10

* תיקונים ושיפורים

#### 1.15.0-alpha.9

* עדכון NaiveProxy לגרסה 154.0.8037.49-2
* תיקונים ושיפורים

#### 1.15.0-alpha.8

* הוספת פריטי הכלל `dns_server_address` ו-`dns_search_domain` **1**
* תיקונים ושיפורים

**1**:

התאמה לכתובות השרתים ולדומייני החיפוש ששרתי DNS מקבלים מהמערכת, מ-DHCP או מ-VPN.

ראו [כלל ניתוב](/configuration/route/rule/#dns_server_address) ו[כלל DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* תיקונים ושיפורים

#### 1.15.0-alpha.7

* הוספת תמיכה בלקוח ובשרת MASQUE **1**
* הוספת תמיכה ב-HTTP/2, HTTP/3 ו-UDP לפרוקסי HTTP **2**
* הוספת הצמדת תעודה מלאה עבור TLS **3**
* תיקונים ושיפורים

**1**:

נקודות הקצה החדשות [לקוח MASQUE](/configuration/endpoint/masque-client/) ו[שרת MASQUE](/configuration/endpoint/masque-server/) מספקות פרוקסי IP מעל HTTP (CONNECT-IP), עם תמיכה ב-HTTP/1.1, HTTP/2 ו-HTTP/3, הקצאת כתובות והכרזת נתיבים. הן יכולות להשתמש במחסנית הרשת הפנימית או בממשק TUN של המערכת.

**2**:

מימוש פרוקסי ה-HTTP שוכתב מחדש, והוספה תמיכה ב-HTTP/2, HTTP/3 ובפרוקסי UDP באמצעות CONNECT-UDP ל-Inbounds ו-Outbounds מסוג HTTP.

Outbounds מסוג HTTP משתמשים כעת ב-HTTP/2 כברירת מחדל עם נפילה אוטומטית ל-HTTP/1.1. תצורות המשתמשות ב-`path` או בכותרת `Host` ממשיכות להשתמש ב-HTTP/1.1. ניתן להפעיל HTTP/3 באמצעות האפשרות `version`.

המונח ״MASQUE VPN״ מתייחס בדרך כלל ל-CONNECT-IP. השילוב של CONNECT ו-CONNECT-UDP הוא הרחבה של פרוקסי HTTP. ב-IETF מכנים את CONNECT-UDP ואת CONNECT-IP יחד בשם [MASQUE](https://datatracker.ietf.org/wg/masque/about/). שיטת CONNECT המסורתית להעברת TCP דרך פרוקסי אינה כשלעצמה פרוטוקול MASQUE.

ראו [HTTP Inbound](/configuration/inbound/http/) ו-[HTTP Outbound](/configuration/outbound/http/).

**3**:

אפשרויות ה-TLS החדשות `certificate_sha256` ו-`client_certificate_sha256` מצמידות את גיבוב ה-SHA-256 של התעודה כולה, ומשלימות את אפשרויות הצמדת המפתח הציבורי הקיימות.

ראו [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* תיקונים ושיפורים

#### 1.15.0-alpha.5

* הוספת תמיכה ב-Tailcat **1**
* תיקונים ושיפורים

**1**:

[Tailcat](https://github.com/tailscale/tailcat) הוא מישור הנתונים של Tailscale ללא מישור הבקרה שלו: מנהרות WireGuard מנקודה לנקודה המוקמות דרך DERP, עם עקיפת NAT.

ראו [Tailcat Inbound](/configuration/inbound/tailcat/) ו-[Tailcat Outbound](/configuration/outbound/tailcat/).

שירות ה-DERP יכול לאמת לקוחות Tailcat באמצעות האפשרויות החדשות `verify_client_inbound` ו-`verify_client_key`, ראו [שירות DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* תיקונים ושיפורים

#### 1.14.1

* תיקונים ושיפורים

#### 1.15.0-alpha.3

* שיפור משמעותי בביצועי TUN עם מחסנית TCP/IP חדשה **1**
* תיקונים ושיפורים

**1**:

החל מגרסה 1.15.0, sing-tun משתמש במחסנית TCP/IP משלו, עם שיפורים משמעותיים לעומת כל המימושים הקודמים בביצועי שיא, ביעילות אנרגטית ובצריכת זיכרון. הסירו את האפשרות `stack` כדי להשתמש בה.

האפשרות `stack` הוצאה משימוש ותוסר בגרסת sing-box 1.17.0. ראו [הגירה](/migration/#הגירה-של-מחסנית-ה-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* מימוש מלא ופונקציונלי של `auto_redirect` עבור Android **1**
* הוספת אפשרות `on_demand` לנקודות קצה **2**
* הוספת חציצת כתיבה לקובץ המטמון **3**
* תיקונים ושיפורים

**1**:

`auto_redirect` נתמך כעת באופן מלא ב-Android דרך שירות ה-root של הלקוח הגרפי או דרך מעטפת root.

ראו [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

מאפשר לנתק את נקודת הקצה בעת הצורך.

ראו [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [לקוח OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) ו-[OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

ראו [קובץ מטמון](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

שינויים חשובים מאז 1.13:

* לקוחות iOS ו-tvOS חזרו ל-[App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* הוספת תמיכה בלקוח ובשרת OpenVPN **2**
* הוספת תמיכה בלקוח OpenConnect **3**
* הוספת תמיכה בפרוטוקול Snell **4**
* הוספת תמיכה בהעברת L3 וב-Outbound מסוג bridge **5**
* הוספת תמיכה במרחבי שמות רשת **6**
* השקת שירות sing-box API, לוח הבקרה (Dashboard) ושליטה מרחוק **7**
* הוספת הפקודה `api` **8**
* הוספת שירותי USB/IP **9**
* הוספת שירות Hysteria Realm ותמיכה בחציית NAT עבור Hysteria2 **10**
* הוספת חיקוי טביעת אצבע QUIC של Chrome, פרופיל BBR, אקראיות מרווח דילוג וערפול gecko עבור Hysteria2 **11**
* הוספת פעולת כלל ה-DNS `evaluate`, שדות התאמת תגובה והערכת תגובות DNS במקביל **12**
* `ip_version` ו-`query_type` משפיעים כעת גם על חיפושי DNS פנימיים **13**
* תיקון סמנטיקת ההתאמה הבלתי מוגדרת של ערכות כללים **14**
* הוספת מטמון DNS אופטימי **15**
* הוספת אפשרויות פסק זמן לשאילתות DNS **16**
* הוספת שרת DNS מסוג mDNS ופריט כלל ה-DNS `preferred_by` **17**
* הוספת פריטי הכלל `source_mac_address` ו-`source_hostname` **18**
* מתן אפשרות להתאמה אישית של מצב ה-DNS ב-TUN וחטיפת DNS של הממשק כברירת מחדל **19**
* הוספת אפשרויות UDP NAT חדשות **20**
* הוספת תמיכה ב-`sniff` עבור התאמה מוקדמת (Pre-match) **21**
* איחוד לקוח ה-HTTP **22**
* איחוד פרמטרי HTTP/2 ו-QUIC **23**
* ארגון מחדש של תמיכת ACME למערכת ספקי התעודות **24**
* הוספת ספקי התעודות Cloudflare Origin CA ו-Tailscale **25**
* הוספת זיוף TLS (TLS spoof) **26**
* הוספת מנועי TLS של Windows ו-Apple ומנוע HTTP של Apple **27**
* הוספת תמיכה בשרת Tailscale SSH וב-Taildrop **28**
* הוספת תמיכה ב-JSON Schema **29**
* הוספת תמיכה בתגים מרובים וב-`initial_path` עבור ערכות כללים **30**
* הוספת פריט הכלל `package_name_regex` לכללי ניתוב, כללי DNS וכללי Headless
* הוספת פריטי כללי ה-DNS `query_client_subnet` ו-`query_dnssec` ואפשרות פעולת כלל ה-DNS `remove_client_subnet`
* הוספת אפשרויות אלגוריתמי הצפנה, MAC והחלפת מפתחות עבור Outbound מסוג SSH
* הוספת Inbound מסוג cloudflared
* הוספת אפשרויות ה-TUN `include_mac_address` ו-`exclude_mac_address`
* הוספת אפשרות ה-TLS `handshake_timeout`
* הוספת האפשרויות `listen_port` ו-`accept_search_domain` עבור Tailscale
* שימור הערות בעת עיצוב מחדש
* הסרת [תכונות שהוצאו משימוש](/deprecated/) בהתאם ללוח הזמנים המוסכם
* השקת [sing-box for Desktop](/clients/desktop/) עבור Windows ו-Linux **31**
* הוספת גרסת jailbreak ל-iOS **32**
* Apple/Android/מחשב שולחני: הוספת השלמה אוטומטית בעורך JSON, דוח צריכת חשמל, הצפנת ייצוא דוחות ושיפורים במנגנון העדכון
* הוספת ערוצי הפצה beta, testing ו-oldstable עבור חבילות Linux ו-Docker **33**
* הסרת התמיכה ב-go1.24 **34**
* עדכון quic-go לגרסה v0.61.0
* עדכון gVisor לגרסה 20260727.0
* עדכון Tailscale לגרסה v1.102.1
* עדכון uTLS לגרסה v1.8.7
* עדכון NaiveProxy לגרסה v150.0.7871.63-2

**1**:

לקוחות פלטפורמות Apple הועברו לחשבון מפתח חדש של Apple, ולקוחות iOS ו-tvOS זמינים שוב ב-App Store בשם sing-box MT. משתמשי גרסת ה-App Store הקודמת (sing-box VT) נדרשים להתקין את האפליקציה החדשה.

עקב מגבלות הרשאה (entitlements), ‏SFM אינו זמין עוד ב-App Store ל-macOS. יש להשתמש ב[גרסה העצמאית](/clients/apple/#הורדה-גרסה-עצמאית-ל-macos-download-macos-standalone-version). הפרופילים וההגדרות אינם עוברים אליה אוטומטית מהאפליקציה הקודמת. ראו [הגירה](/migration/#הגירה-של-נתוני-הלקוח-העצמאי-ל-macos-migrate-the-macos-standalone-client-data).

**2**:

נקודות הקצה החדשות [לקוח OpenVPN](/configuration/endpoint/openvpn-client/) ו-[שרת OpenVPN](/configuration/endpoint/openvpn-server/) תואמות ללקוחות ולשרתי OpenVPN תקניים, כולל מצב מפתח סטטי (static-key), צפנים ופונקציות גיבוב מדור קודם, בדיקות תעודות תואמות OpenVPN, ואפשרויות לכתובות מנהרה, חישוב MSS, חלונות replay, טיימרים ומשא ומתן מחדש של TLS. [שרת ה-DNS של OpenVPN](/configuration/dns/server/openvpn/) החדש משתמש באפשרויות DNS הנדחפות על ידי שרתי OpenVPN. אימות לקוח אינטראקטיבי זמין דרך הלקוחות הגרפיים של sing-box ודרך [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

נקודת הקצה החדשה [לקוח OpenConnect](/configuration/endpoint/openconnect/) תומכת בשרתי VPN מסוג Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ו-Juniper Network Connect, עם SSO (התחברות יחידה) עבור AnyConnect, הפעלות אימות קיימות, אימות OIDC Bearer, דחיסת AnyConnect ובדיקת מארח של Fortinet באמצעות [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). [שרת ה-DNS של OpenConnect](/configuration/dns/server/openconnect/) החדש משתמש במפענחי split-DNS הנדחפים מהשרת. אימות אינטראקטיבי זמין דרך הלקוחות הגרפיים של sing-box ודרך [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

ב-Surge סבורים שקוד סגור והפצה מצומצמת יכולים לשמור על [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) סמוי, אך ב-2026 הדבר כבר אינו אפשרי. ל-Snell עדיין יש יתרונות שחסרים בפרוטוקולים אחרים המייצרים תעבורה אקראית, כגון תמיכה בריבוב תוך שמירה מלאה על הסמנטיקה של TCP ומגוון מאפייני תעבורה. לכן [מימשנו אותו ב-Go](https://github.com/SagerNet/sing-snell) במקום להמציא את הגלגל מחדש. המימוש כולל את כל התכונות למעט פרוקסי QUIC של גרסה v5, התנהגותו קרובה ככל האפשר לזו של המימוש הרשמי וביצועיו טובים לפחות באותה מידה.

ראו [Snell Inbound](/configuration/inbound/snell/) ו-[Snell Outbound](/configuration/outbound/snell/).

**5**:

בהתבסס על תמיכת פרוקסי ICMP שהוצגה ב-sing-box 1.13.0, תעבורת TCP ו-UDP מ-Inbounds בשכבת L3 (TUN, WireGuard ו-Tailscale) ניתנת כעת להעברה ישירות לנקודות קצה של WireGuard ו-Tailscale בשכבת L3, מבלי לעבור תרגום מ-L3 ל-L4.

ה-Outbound החדש [`bridge`](/configuration/outbound/bridge/) הוא המקבילה בשכבת L3 של `direct`: הוא מעביר תעבורת L3 (TCP, UDP ו-ICMP) מ-TUN או מנקודות קצה אחרות בשכבת L3 ישירות החוצה דרך ממשק רשת. הוא דורש הרשאות מוגברות ונתמך ב-Linux, macOS, Windows (באמצעות WinDivert), Android עם הרשאות root ו-iOS פרוץ (jailbroken). הוא פועל גם עם פריט כלל הניתוב [`preferred_by`](/configuration/route/rule/#preferred_by).

ראו [התאמה מוקדמת (Pre-match)](/configuration/shared/pre-match/).

**6**:

האפשרות החדשה [`network_namespaces`](/configuration/network-namespace/) מגדירה מרחבי שמות רשת של Linux עבור Inbounds ו-Outbounds, שאליהם ניתן להפנות לפי תג מהשדה החדש [`netns`](/configuration/inbound/tun/#netns) ב-TUN ומהשדות הקיימים `netns` בשדות [האזנה](/configuration/shared/listen/#netns) ו-[חיוג](/configuration/shared/dial/#netns).

הסוג [`unshare`](/configuration/network-namespace/unshare/) יוצר את מרחב השמות בעת ההפעלה ללא צורך בהרשאות root: מופע sing-box ללא root יכול לספק ממשק TUN (כולל `auto_route` ו-`auto_redirect`) בתוך מרחב שמות, שאליו ניתן להיכנס באמצעות `nsenter`.

**7**:

[שירות sing-box API](/configuration/service/api/) החדש הוא שרת gRPC לניטור ולשליטה במופע sing-box הפועל, החושף את אותו ממשק שבו הלקוחות הגרפיים משתמשים באופן מקומי: מצב שירות, יומנים, קבוצות Outbound (בחירה ובדיקות URL), מצב Clash, מעקב חיבורים וכלים כגון בדיקות איכות רשת, בדיקות STUN ופעולות Tailscale. הוא יכול גם להוריד, לעדכן ולהגיש את [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) ישירות דרך המאזין שלו באמצעות האפשרות [`dashboard`](/configuration/service/api/#dashboard).

הלקוחות הגרפיים יכולים לשלוט במופעי sing-box מרוחקים המריצים את שירות ה-API. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) הוא לקוח אינטרנט חדש עבור שירות ה-API, המספק חוויה כמעט זהה ללקוחות הגרפיים. מופע ציבורי זמין בכתובת <http://sing-box-dashboard.sagernet.org> (קיצור דרך: dash.sing-box.app).

**8**:

הפקודה החדשה `sing-box api` היא לקוח שורת פקודה (CLI) עבור [שירות ה-API](/configuration/service/api/), המספק את אותן פעולות הזמינות בלקוחות הגרפיים וב-Dashboard.

**9**:

השירותים החדשים [שרת USB/IP](/configuration/service/usbip-server/) ו-[לקוח USB/IP](/configuration/service/usbip-client/) מייצאים ומייבאים התקני USB דרך פרוטוקול [USB/IP](https://usbip.sourceforge.net/), הבנוי על [sing-usbip](https://github.com/SagerNet/sing-usbip), המוסיף תמיכה בחיבור חם (hotplug) תוך שמירה על תאימות לפרוטוקול USB/IP התקני. ייצוא התקנים מקומיים הנבחרים בתצורה (`provider: default`) פועל דרך ה-CLI ב-Linux, Windows ו-macOS ודורש הרשאות מוגברות (ב-macOS נדרשים בנוסף build עם CGO והשבתת System Integrity Protection). עם `provider: dynamic`, ההתקנים מסופקים במקום זאת בזמן ריצה דרך שירות ה-API על ידי הלקוחות הגרפיים או [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**10**:

[שירות Hysteria Realm](/configuration/service/hysteria-realm/) החדש הוא שירות מפגש (rendezvous) עבור חציית NAT של Hysteria2. שרתי Hysteria2 מאחורי NAT נרשמים ל-realm באמצעות שדה ה-Inbound החדש [`realm`](/configuration/inbound/hysteria2/#realm), ולקוחות מתחברים אליהם דרך ה-realm באמצעות שדה ה-Outbound החדש [`realm`](/configuration/outbound/hysteria2/#realm). השדה [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) מגביל את חיבורי ה-realm לגרסת IP אחת, והשדה [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) מתחזק מיפוי פורט UDP בשער המקומי באמצעות UPnP או NAT-PMP.

**11**:

חיבורי לקוח Hysteria2 מחקים כעת כברירת מחדל את לחיצת היד של QUIC ב-Chrome, מה שמקשה על זיהוי התעבורה באמצעות טביעת אצבע של לחיצת היד. מאחר ש-Chrome אינו מצהיר על תמיכה ב-Ed25519, שרתים המשתמשים בתעודות Ed25519 ייכשלו בלחיצת היד. ראו [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

נוספו גם [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max), ו-`gecko` כסוג ערפול תעבורת QUIC חדש לצד `salamander`, עם האפשרויות הניתנות להגדרה [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) ו-[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size).

**12**:

שדות התאמת תגובה ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ו-[`response_extra`](/configuration/dns/rule/#response_extra)) מתאימים מול תגובת ה-DNS שהוערכה. הם מותנים בשדה החדש [`match_response`](/configuration/dns/rule/#match_response) ומאוכלסים על ידי פעולת כלל ה-DNS הקודמת [`evaluate`](/configuration/dns/rule_action/#evaluate). ניתן גם להחזיר את התגובה שהוערכה ישירות באמצעות פעולת [`respond`](/configuration/dns/rule_action/#respond).

הפעולה `evaluate` יכולה להקצות `tag` לכל תגובה, מה שמאפשר למספר תגובות שהוערכו להתקיים במקביל ולהיבחר באמצעות כללי `match_response` מתויגים. השדה החדש [`race`](/configuration/dns/rule_action/#race) מאפשר לכללים התלויים בתגובה להתחרות במקביל, כך שהכלל התואם הראשון נכנס לתוקף ושאר השאילתות מבוטלות. האפשרות `speculative` יכולה להתחיל שאילתות `evaluate` ו-`route` בזמן שכללי התחרות עדיין ממתינים.

שינוי זה מוציא משימוש את שדות סינון הכתובות מדור קודם (`ip_cidr`, `ip_is_private` ללא `match_response`) בכללי DNS, את אפשרות פעולת כלל ה-DNS מדור קודם `strategy`, ואת פריט כלל ה-DNS מדור קודם `rule_set_ip_cidr_accept_empty`. שלושתם יוסרו ב-sing-box 1.16.0. ראו [הגירה](/migration/#הגירה-של-שדות-סינון-כתובות-להתאמת-תגובה-migrate-address-filter-fields-to-response-matching).

**13**:

השדות `ip_version` ו-`query_type` בכללי DNS, יחד עם `query_type` בערכות הכללים שאליהן הם מפנים, חלים כעת בכל בדיקה של כלל DNS. הדבר כולל התאמות בעת פענוח פנימי של שמות דומיין ללא פנייה לשרת DNS מסוים (למשל בפעולת כלל הניתוב `resolve` ללא הגדרה של `server`). לא ניתן עוד לשלב שדות אלה באותה תצורת DNS עם אף אחד משדות ה-DNS הישנים שהוצאו משימוש בסעיף **12**. תצורה כזו תידחה בעת ההפעלה. ראו [הגירה](/migration/#שינויים-בהתנהגות-ip_version-ו-query_type-בכללי-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

התאמת ערכות כללים תוארה תמיד כהתאמה ממוזגת, שבה מתייחסים לשדות של כללי הערכה כאילו מוזגו לתוך הכלל המפנה אליה. עם זאת, התיאור הזה ברור מאליו רק כשהערכה מכילה כלל `default` יחיד ללא `invert`. מעתה ההתאמה הממוזגת מוגבלת למקרה זה בלבד. כל ערכת כללים אחרת שהכלל מפנה אליה נבדקת בתור `other field`, ודי בכך שאחד מכלליה יתאים בפני עצמו כדי שתימצא התאמה. מאחר שההתנהגות הקודמת במקרים שתוקנו הייתה בפועל לא מוגדרת, מנוגדת לציפיות וקשה להבנה, איננו רואים בכך שינוי ששובר תאימות, למעט בתצורות שפעלו בלי שמי שכתב אותן הבין מדוע.

**15**:

מטמון DNS אופטימי מחזיר מיד תגובה שפג תוקפה מהמטמון תוך רענון שלה ברקע, ובכך מפחית השהיית זנב (tail latency) עבור שאילתות חוזרות. מופעל באמצעות [`optimistic`](/configuration/dns/#optimistic) באפשרויות ה-DNS, וניתן לשמור אותו בין הפעלות מחדש באמצעות האפשרות החדשה [`store_dns`](/configuration/experimental/cache-file/#store_dns) של קובץ המטמון. שדה [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) לכל שאילתה זמין גם בפעולות כללי DNS ובפעולת כלל הניתוב `resolve`.

שינוי זה מוציא משימוש את אפשרות ה-DNS `independent_cache` ואת אפשרות קובץ המטמון `store_rdrc` (המוחלפת על ידי `store_dns`). שתיהן יוסרו ב-sing-box 1.16.0. ראו [הגירה](/migration/#הגירה-של-מטמון-dns-עצמאי-migrate-independent-dns-cache).

**16**:

הוספת [`dns.timeout`](/configuration/dns/#timeout), עם דריסות לכל שאילתה דרך [פעולת כלל DNS](/configuration/dns/rule_action/#timeout) ו-[פעולת כלל הניתוב `resolve`](/configuration/route/rule_action/#timeout), ושדה `timeout` ב-[`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

[שרת ה-DNS מסוג mDNS](/configuration/dns/server/mdns/) החדש שולח שאילתות באמצעות multicast ברשת המקומית. [שרת ה-DNS המקומי](/configuration/dns/server/local/) המהווה ברירת מחדל מפענח כעת גם את `*.local.` ואזורי reverse מקומיים לקישור (link-local) של IPv4/IPv6, והאפשרות החדשה [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) משיבה למארחים בעלי תווית יחידה מתוך [מפענח השכנים](/configuration/shared/neighbor/).

פריט כלל ה-DNS החדש [`preferred_by`](/configuration/dns/rule/#preferred_by) מתאים לדומיינים ששרתי ה-DNS הרשומים מחשיבים כשמות המועדפים שלהם. סוגי השרתים הנתמכים הם `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` ו-`resolved`.

**18**:

פריטי כללים חדשים להתאמת התקני LAN לפי כתובת MAC ושם מארח באמצעות [פתרון שכנים](/configuration/shared/neighbor/). נתמך ב-Linux, macOS, או בלקוחות הגרפיים ב-Android ו-macOS.

ראו [כלל ניתוב](/configuration/route/rule/#source_mac_address) ו[כלל DNS](/configuration/dns/rule/#source_mac_address).

**19**:

הוספת [`dns_mode`](/configuration/inbound/tun/#dns_mode) ו-[`dns_address`](/configuration/inbound/tun/#dns_address) ב-Inbound מסוג TUN. מצב ברירת המחדל `hijack` מגדיר כעת את ה-DNS הטבעי של הממשק בפלטפורמה (`systemd-resolved` ב-Linux, DNS לכל ממשק ב-Windows וב-Apple) ומתקין חטיפת DNS ברמת הפלטפורמה (כלל `iproute2` ב-Linux, nftables DNAT כאשר `auto_redirect` מופעל, מסנני WFP ב-Windows כאשר `strict_route` מופעל).

**20**:

שדות ה-[UDP NAT](/configuration/shared/udp-nat/) החדשים [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ו-[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) מגדירים את התנהגויות המיפוי והסינון של NAT ואת המספר המרבי של הפעלות UDP NAT עבור Inbounds מסוג TUN ו-TProxy ועבור נקודת הקצה WireGuard.

**21**:

הפעולה `sniff` פועלת כעת בהתאמה מוקדמת (Pre-match) עבור חיבורי UDP.

ראו [התאמה מוקדמת (Pre-match)](/configuration/shared/pre-match/#sniff).

**22**:

האפשרות החדשה ברמה העליונה [`http_clients`](/configuration/shared/http-client/) מגדירה לקוחות HTTP לשימוש חוזר (מנוע, גרסה, חייגן, TLS, פרמטרי HTTP/2 ו-QUIC). רכיבים המבצעים בקשות HTTP יוצאות — ערכות כללים מרוחקות, ספקי תעודות ACME ו-Cloudflare Origin CA, ו-`verify_client_url` של DERP — מקבלים כעת אובייקט לקוח HTTP מוטבע או את התג של רשומת `http_clients`, המחליפים את שדות החיוג וה-TLS שהיו מוטבעים בעבר בכל רכיב.

האפשרות [`route.default_http_client`](/configuration/route/#default_http_client) בוחרת את לקוח ברירת המחדל עבור ערכות כללים מרוחקות. נסיגת ברירת המחדל מדור קודם (שימוש ב-Outbound ברירת המחדל כאשר `http_clients` ריק לחלוטין) הוצאה משימוש ותוסר ב-sing-box 1.16.0, יחד עם אפשרות ערכת הכללים המרוחקת מדור קודם `download_detour`.

**23**:

פרמטרי [HTTP/2](/configuration/shared/http2/) ו-[QUIC](/configuration/shared/quic/) משותפים כעת בין Outbounds מבוססי QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ולקוחות HTTP המריצים HTTP/2 או HTTP/3.

שינוי זה מוציא משימוש את שדות הכוונון של Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ו-`disable_mtu_discovery`. הם יוסרו ב-sing-box 1.16.0.

**24**:

אפשרויות ACME מוטבעות ב-TLS הוצאו משימוש והוחלפו במערכת [ספק תעודות](/configuration/shared/certificate-provider/), שאליה מפנים באמצעות שדה ה-TLS החדש [`certificate_provider`](/configuration/shared/tls/#certificate_provider). ספק [ACME](/configuration/shared/certificate-provider/acme/) מוסיף את האפשרויות `account_key`, `key_type`, `profile` (כולל תעודות לכתובות IP) ו-`http_client`, וספקי [אתגר DNS-01](/configuration/shared/dns01_challenge/) מקבלים את האפשרויות `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` ו-`override_domain`. ראו [הגירה](/migration/#הגירה-של-acme-מוטבע-לספק-תעודות-migrate-inline-acme-to-certificate-provider).

**25**:

ראו [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) ו-[Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

נוספו שדות ה-TLS היוצאים [`spoof`](/configuration/shared/tls/#spoof) ו-[`spoof_method`](/configuration/shared/tls/#spoof_method), וכן שדות פעולת כלל הניתוב [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method). כאשר תכונה זו מופעלת, נשלחת הודעת ClientHello מזויפת הנושאת SNI מרשימה לבנה לפני לחיצת היד האמיתית כדי להטעות רכיבי ביניים המסננים לפי SNI. נדרשות ההרשאות `CAP_NET_RAW` + `CAP_NET_ADMIN` או root ב-Linux וב-macOS, והרשאות מנהל מערכת (Administrator) ב-Windows (ARM64 אינו נתמך).

**27**:

הערך החדש `windows` עבור השדה [`engine`](/configuration/shared/tls/#engine) ב-TLS יוצא מנתב את לחיצת היד של TLS דרך Schannel באמצעות SSPI בגרסת Windows build 17763 ואילך.

הערך החדש `apple` עבור `engine` ב-TLS יוצא מנתב את לחיצת היד של TLS דרך `Network.framework`, והערך החדש `apple` עבור [`engine` של לקוח ה-HTTP](/configuration/shared/http-client/#engine) מנתב בקשות HTTP דרך `NSURLSession`.

**28**:

השדה החדש [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) מריץ שרת Tailscale SSH בפורט 22 של ה-tailnet, כאשר הגישה נשלטת על ידי ה-SSH ACL במסוף הניהול של Tailscale.

נקודות הקצה של [Tailscale](/configuration/endpoint/tailscale/) תומכות כעת גם ב-[Taildrop](https://tailscale.com/kb/1106/taildrop). קבצים שהתקבלו נשמרים בתיקייה המוגדרת על ידי [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). ניתן לשלוח ולנהל קבצים דרך הלקוחות הגרפיים, ה-Dashboard או הפקודה `sing-box api`.

**29**:

כעת sing-box מספק [JSON Schema](/configuration/schema/) לתצורה, המאפשרת השלמה אוטומטית ואימות בעורכים תואמים. באמצעות השדה החדש `$schema` ברמה העליונה ניתן לבחור בסכימה המתפרסמת עם התיעוד. הפקודה החדשה `sing-box schema` מפיקה סכימה התואמת לקובץ הבינרי הנוכחי ולתגי הבנייה שלו.

**30**:

השדה [`tag`](/configuration/rule-set/#tag) בערכת כללים מקבל כעת רשימת תגים כדי להגדיר מספר ערכות כללים החולקות אפשרויות אחרות בבת אחת, כאשר מציין המיקום `{tag}` ב-`path` או ב-`url` מוחלף בכל תג. האפשרות החדשה [`initial_path`](/configuration/rule-set/#initial_path) מספקת תוכן ראשוני עבור ערכות כללים מרוחקות.

**31**:

הלקוח החדש [sing-box for Desktop](/clients/desktop/) מספק חוויה שווה ללקוחות הגרפיים התקניים האחרים של sing-box, זמין עבור Windows 10+ (x64 / x86 / arm64) ו-Linux (x64 / arm64 / armv7l), ומופץ דרך [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

גרסת jailbreak חדשה של לקוח ה-iOS [sing-box for Apple](/clients/apple/) זמינה כעת, ומופצת כקובץ `.deb` עבור iOS 15.0+ במצב rootless דרך [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). בניגוד לגרסאות App Store ו-TestFlight, היא יכולה להריץ [שרת Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) במכשיר ותומכת ב-[התאמת תהליכים](/configuration/route/rule/#process_name) בכללי ניתוב ובכללי DNS.

**33**:

חבילות Linux ותמונות Docker מתפרסמות כעת בארבעה ערוצים: `sing-box` / `latest` (גרסה יציבה), `sing-box-beta` / `latest-beta` (גרסת קדם-הפצה יציבה), `sing-box-testing` / `latest-testing` (ענף testing), ו-`sing-box-oldstable` / `latest-oldstable` (הענף היציב הקודם).

**34**:

עקב קשיי תחזוקה, sing-box 1.14.0 דורש לפחות Go 1.25 לצורך הידור.

#### 1.14.0-rc.5

* תיקונים ושיפורים

#### 1.13.21

* תיקונים ושיפורים

#### 1.14.0-rc.4

* תיקונים ושיפורים

#### 1.13.20

* תיקונים ושיפורים

#### 1.14.0-rc.2

* העברת לקוחות פלטפורמות Apple לחשבון מפתחים חדש של Apple **1**
* תיקונים ושיפורים

**1**:

עבור הלקוח העצמאי של macOS, פרופילים והגדרות אינם עוברים בירושה, ראו [הגירה](/migration/#הגירה-של-נתוני-הלקוח-העצמאי-ל-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* תיקונים ושיפורים

#### 1.13.19

* תיקונים ושיפורים

#### 1.14.0-beta.16

* תיקונים ושיפורים

#### 1.14.0-beta.15

* הוספת הפקודה `api` **1**
* הוספת תמיכה ב-Taildrop **2**
* הוספת האפשרות `listen_port` לנקודת הקצה Tailscale
* תיקונים ושיפורים

**1**:

הפקודה החדשה `sing-box api` היא לקוח שורת פקודה (CLI) עבור [שירות ה-API](/configuration/service/api/), המספק את אותן פעולות הזמינות בלקוחות הגרפיים וב-Dashboard.

**2**:

נקודות הקצה [Tailscale](/configuration/endpoint/tailscale/) תומכות כעת ב-[Taildrop](https://tailscale.com/kb/1106/taildrop), תכונת שיתוף הקבצים של Tailscale. קבצים שמתקבלים נשמרים בתיקייה המוגדרת באפשרות החדשה [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` כברירת מחדל). ניתן לשלוח ולנהל קבצים דרך הלקוחות הגרפיים, לוח הבקרה (Dashboard), או הפקודה החדשה `sing-box api`.

#### 1.14.0-beta.14

* תיקונים ושיפורים

#### 1.13.18

* עדכון naiveproxy לגרסה v150.0.7871.63-1
* תיקונים ושיפורים

#### 1.14.0-beta.10

* תיקונים ושיפורים

#### 1.14.0-beta.7

* הוספת חיקוי טביעת אצבע QUIC של Chrome עבור Hysteria2 **1**
* עדכון quic-go לגרסה v0.61.0
* עדכון tailscale לגרסה v1.102.1
* עדכון gvisor לגרסה 20260727.0
* תיקונים ושיפורים

**1**:

חיבורי לקוח Hysteria2 מחקים כעת כברירת מחדל את לחיצת היד של QUIC ב-Chrome, מה שמקשה על זיהוי התעבורה באמצעות טביעת אצבע של לחיצת היד. מאחר ש-Chrome אינו מצהיר על תמיכה ב-Ed25519, שרתים המשתמשים בתעודות Ed25519 ייכשלו בלחיצת היד. ראו [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* הסרת מטא-דאטה של לקוח מבקשות AnyTLS כברירת מחדל **1**
* עדכון naiveproxy לגרסה v150.0.7871.63-1
* תיקונים ושיפורים

**1**:

גילינו שמימוש הלקוח של AnyTLS מעלה מטא-דאטה אשר **אינו נמצא בשימוש על ידי שרת הקוד הפתוח**, וישנם דיווחים על ספקים המשתמשים בו כדי לאפיין משתמשים ולהפלות נגדם. כעת אנו משאירים אותו ריק כברירת מחדל ומאפשרים לכם להתאים אותו אישית, ראו [מטא-דאטה של לקוח AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* הסרת מטא-דאטה של לקוח מבקשות AnyTLS כברירת מחדל **1**
* תיקונים ושיפורים

**1**:

גילינו שמימוש הלקוח של AnyTLS מעלה מטא-דאטה אשר **אינו נמצא בשימוש על ידי שרת הקוד הפתוח**, וישנם דיווחים על ספקים המשתמשים בו כדי לאפיין משתמשים ולהפלות נגדם. כעת אנו משאירים אותו ריק כברירת מחדל ומאפשרים לכם להתאים אותו אישית, ראו [מטא-דאטה של לקוח AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* תיקונים ושיפורים

#### 1.13.15

* תיקונים ושיפורים

#### 1.14.0-beta.2

* הוספת תמיכה ב-[JSON Schema](/configuration/schema/) **1**
* תיקונים ושיפורים

**1**:

כעת sing-box מספק JSON Schema לתצורה, המאפשרת השלמה אוטומטית ואימות בעורכים תואמים. באמצעות השדה החדש `$schema` ברמה העליונה ניתן לבחור בסכימה המתפרסמת עם התיעוד. הפקודה החדשה `sing-box schema` מפיקה סכימה התואמת לקובץ הבינרי הנוכחי ולתגי הבנייה שלו.

שיפרנו גם את חוויית עורך ה-JSON בלקוחות הגרפיים ב-macOS, Android, Windows ו-Linux, והוספנו תמיכה בהשלמה אוטומטית מבוססת סכימה.

#### 1.14.0-beta.1

* תיקון סמנטיקת ההתאמה הבלתי מוגדרת של ערכות כללים **1**
* הוספת תמיכה בהערכת תגובות DNS במקביל **2**
* תיקונים ושיפורים

**1**:

התאמת ערכות כללים תוארה תמיד כהתאמה ממוזגת, שבה מתייחסים לשדות של כללי הערכה כאילו מוזגו לתוך הכלל המפנה אליה. עם זאת, התיאור הזה ברור מאליו רק כשהערכה מכילה כלל `default` יחיד ללא `invert`. מעתה ההתאמה הממוזגת מוגבלת למקרה זה בלבד. כל ערכת כללים אחרת שהכלל מפנה אליה נבדקת בתור `other field`, ודי בכך שאחד מכלליה יתאים בפני עצמו כדי שתימצא התאמה. מאחר שההתנהגות הקודמת במקרים שתוקנו הייתה בפועל לא מוגדרת, מנוגדת לציפיות וקשה להבנה, איננו רואים בכך שינוי ששובר תאימות, למעט בתצורות שפעלו בלי שמי שכתב אותן הבין מדוע.

**2**:

הפעולה [`evaluate`](/configuration/dns/rule_action/#evaluate) יכולה כעת להקצות `tag` לכל תגובה, מה שמאפשר למספר תגובות שהוערכו להתקיים במקביל ולהיבחר באמצעות כללי [`match_response`](/configuration/dns/rule/#match_response) מתויגים. השדה החדש [`race`](/configuration/dns/rule_action/#race) מאפשר לכללים תלויי-תגובה להתחרות במקביל, כך שהכלל הראשון שמתאים נכנס לתוקף ושאר השאילתות מבוטלות. האפשרות החדשה `speculative` יכולה להתחיל שאילתות `evaluate` ו-`route` בזמן שכללי מרוץ (race) עדיין ממתינים, מה שמפחית השהיה על חשבון שאילתות שעשויות להישאר ללא שימוש.

#### 1.14.0-alpha.50

* שיפור יכולת הפעולה ההדדית (interoperability) של OpenVPN **1**
* שיפור יכולת הפעולה ההדדית (interoperability) של OpenConnect **2**
* הוספת תמיכה בבדיקת מארח (host check) של Fortinet **3**
* תיקונים ושיפורים

**1**:

לקוח ושרת ה-OpenVPN פועלים כעת בשיתוף פעולה עם יותר פריסות קיימות באמצעות מצב מפתח סטטי (static-key), צפנים ופונקציות גיבוב מדור קודם נוספים, וכן בדיקות מטרת תעודה, שימוש במפתח, שימוש מורחב במפתח ופרופיל תעודה התואמות ל-OpenVPN. הם גם תומכים באפשרויות OpenVPN נוספות עבור כתובות מנהרה, חישוב MSS, חלונות שידור חוזר (replay windows), טיימרים ומשא ומתן מחדש של TLS. [שרת ה-DNS של OpenVPN](/configuration/dns/server/openvpn/) החדש יכול להשתמש באפשרויות DNS מודרניות ומדור קודם הנדחפות על ידי שרתי OpenVPN, בעוד שרת sing-box יכול לדחוף את שתי הצורות.

**2**:

לקוח OpenConnect תומך כעת בהפעלות אימות קיימות, אימות OIDC Bearer, שדות נוספים של פלטפורמה וזהות ניידת של AnyConnect, דחיסת AnyConnect, ובקרות עבור MTU, תזמון DPD והתחברות מחדש, TCP keep alive, ואמון TLS והצמדת תעודות (certificate pinning). [שרת ה-DNS של OpenConnect](/configuration/dns/server/openconnect/) החדש יכול להשתמש במפענחי split-DNS שנדחפו, וכאשר מופעל, גם במפענחים כלליים שנדחפו.

**3**:

נקודת הקצה [לקוח OpenConnect](/configuration/endpoint/openconnect/) יכולה כעת לשלוח תוצאות בדיקת מארח (host check) של Fortinet באמצעות האפשרות החדשה [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* הוספת תמיכה ב-SSO עבור AnyConnect **1**
* הוספת תמיכה ב-Linux עבור [יישום הלקוח השולחני](/clients/desktop/) **2**
* תיקונים ושיפורים

**1**:

נקודת הקצה [לקוח OpenConnect](/configuration/endpoint/openconnect/) תומכת כעת באימות SSO (כניסה יחידה) עבור שרתי Cisco AnyConnect, הזמין דרך הלקוחות הגרפיים של sing-box.

**2**:

הלקוח [sing-box for Desktop](/clients/desktop/) זמין כעת עבור Linux (x64 / arm64 / armv7l) מתוך [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* הוספת תמיכה בלקוח ובשרת OpenVPN **1**
* הוספת תמיכה בלקוח OpenConnect **2**
* תיקונים ושיפורים

**1**:

נקודות הקצה החדשות [לקוח OpenVPN](/configuration/endpoint/openvpn-client/) ו-[שרת OpenVPN](/configuration/endpoint/openvpn-server/) תואמות ללקוחות ושרתי OpenVPN תקניים. אימות לקוח אינטראקטיבי זמין דרך הלקוחות הגרפיים של sing-box ו-[לוח הבקרה (Dashboard)](https://github.com/SagerNet/sing-box-dashboard).

**2**:

נקודת הקצה החדשה [לקוח OpenConnect](/configuration/endpoint/openconnect/) תומכת בשרתי VPN מסוג Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ו-Juniper Network Connect. אימות אינטראקטיבי זמין דרך הלקוחות הגרפיים של sing-box ו-[לוח הבקרה (Dashboard)](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* הוספת תמיכה במספר תגים לערכות כללים **1**
* הוספת אפשרויות UDP NAT חדשות **2**
* תיקונים ושיפורים

**1**:

השדה [`tag`](/configuration/rule-set/#tag) של ערכת כללים מקבל כעת רשימת תגים כדי להגדיר מספר ערכות כללים החולקות אפשרויות אחרות בבת אחת, כאשר מציין המיקום `{tag}` ב-`path` או ב-`url` מוחלף בכל תג.

**2**:

שדות ה-[UDP NAT](/configuration/shared/udp-nat/) החדשים [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ו-[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) מגדירים את התנהגויות המיפוי והסינון של NAT ואת המספר המרבי של הפעלות UDP NAT עבור Inbounds מסוג TUN ו-TProxy ועבור נקודת הקצה WireGuard.

#### 1.14.0-alpha.45

* שיפור יישום הלקוח של Windows **1**
* תיקונים ושיפורים

**1**:

[לקוח Windows](/clients/desktop/) כולל כעת מנגנון עדכון, מוסיף תמיכה בשיתוף מובנה של Windows עבור קובצי פרופיל ו-JSON של sing-box, ומתקן את מסוף ה-Tailscale SSH. [שרת Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) יכול כעת לפתוח הפעלות עבור כל משתמש מקומי בלקוח הגרפי, בעוד שלקוח שורת הפקודה נשאר מוגבל למשתמש שתחתיו sing-box רצה. בנוסף, תצורות המשתמשות בהרשאות שאינן קשורות לרשת נדחות כעת כברירת מחדל. מצב לא מאובטח זמין כדי לאפשר אותן.

#### 1.14.0-alpha.44

* הכירו את [יישום הלקוח החדש שלנו ל-Windows](/clients/desktop/) **1**
* תיקונים ושיפורים

**1**:

[לקוח Windows](/clients/desktop/) החדש מספק חוויה שווה ללקוחות הגרפיים התקניים האחרים של sing-box, זמין עבור Windows 10+ (x64 / x86 / arm64), ומופץ כקובץ התקנה מתוך [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* הוספת תמיכה במרחבי שמות רשת **1**
* תיקונים ושיפורים

**1**:

האפשרות החדשה [`network_namespaces`](/configuration/network-namespace/) מגדירה מרחבי שמות רשת של Linux עבור Inbounds ו-Outbounds, שאליהם ניתן להפנות לפי תג מהשדה החדש [`netns`](/configuration/inbound/tun/#netns) ב-TUN ומהשדות הקיימים `netns` בשדות [האזנה](/configuration/shared/listen/#netns) ו-[חיוג](/configuration/shared/dial/#netns).

הסוג [`unshare`](/configuration/network-namespace/unshare/) יוצר את מרחב השמות בעת ההפעלה ללא צורך בהרשאות root: מופע sing-box ללא root יכול לספק ממשק TUN (כולל `auto_route` ו-`auto_redirect`) בתוך מרחב שמות, שאליו ניתן להיכנס באמצעות `nsenter`.

#### 1.14.0-alpha.42

* תיקונים ושיפורים

#### 1.14.0-alpha.41

* הוספת bridge ל-Windows **1**
* הוספת תמיכה ב-`preferred_by` עבור bridge **2**
* הוספת הגבלת גרסת IP ל-realm של Hysteria2 **3**
* הוספת מיפוי פורטים ל-realm של Hysteria2 **4**
* תיקונים ושיפורים

**1**:

ה-Outbound מסוג [`bridge`](/configuration/outbound/bridge/) נתמך כעת ב-Windows, ממומש באמצעות WinDivert ודורש הרשאות מנהל (Administrator).

**2**:

ה-Outbound מסוג [`bridge`](/configuration/outbound/bridge/) עובד כעת עם פריט כלל הניתוב [`preferred_by`](/configuration/route/rule/#preferred_by). מומלץ להשתמש ב-`preferred_by` כשער בכלל `route`: הוא מתאים רק ב-[התאמה מוקדמת (Pre-match)](/configuration/shared/pre-match/) ומחריג כתובות מקומיות שלא ניתן לנתב.

**3**:

שדה ה-Inbound וה-Outbound החדש [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) מגביל חיבורי realm (STUN, ניקוב חורים (hole punching) ונתיב ה-QUIC המתקבל) לגרסת IP יחידה.

**4**:

שדה ה-Inbound וה-Outbound החדש [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) מתחזק מיפוי פורט UDP בשער המקומי באמצעות UPnP או NAT-PMP, ומשפר את אמינות ניקוב החורים (hole-punching) מאחורי שערים שתומכים בכך.

#### 1.14.0-alpha.40

* הוספת Outbound מסוג bridge **1**
* תיקונים ושיפורים

**1**:

ה-Outbound החדש מסוג `bridge` הוא המקבילה בשכבה 3 (L3) של `direct`: הוא מעביר תעבורת L3 (TCP, UDP ו-ICMP) מ-TUN או מנקודות קצה L3 אחרות ישירות החוצה דרך ממשק רשת, מבלי לעבור תרגום מ-L3 ל-L4. הוא דורש הרשאות ונתמך ב-Linux, macOS, Android עם root ו-iOS פרוץ (jailbroken).

ראו [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* הוספת תמיכה בהעברת L3 **1**
* תיקונים ושיפורים

**1**:

בהתבסס על תמיכת פרוקסי ICMP שהוצגה ב-sing-box 1.13.0, תעבורת TCP ו-UDP מ-Inbounds בשכבת L3 (TUN, WireGuard ו-Tailscale) ניתנת כעת להעברה ישירות לנקודות קצה של WireGuard ו-Tailscale בשכבת L3, מבלי לעבור תרגום מ-L3 ל-L4.

ראו [התאמה מוקדמת (Pre-match)](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* הוספת תמיכה בפרוטוקול Snell **1**
* תיקונים ושיפורים

**1**:

ב-Surge סבורים שקוד סגור והפצה מצומצמת יכולים לשמור על [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) סמוי, אך ב-2026 הדבר כבר אינו אפשרי. ל-Snell עדיין יש יתרונות שחסרים בפרוטוקולים אחרים המייצרים תעבורה אקראית, כגון תמיכה בריבוב תוך שמירה מלאה על הסמנטיקה של TCP ומגוון מאפייני תעבורה. לכן [מימשנו אותו ב-Go](https://github.com/SagerNet/sing-snell) במקום להמציא את הגלגל מחדש. המימוש כולל את כל התכונות למעט פרוקסי QUIC של גרסה v5, התנהגותו קרובה ככל האפשר לזו של המימוש הרשמי וביצועיו טובים לפחות באותה מידה.

ראו [Snell Inbound](/configuration/inbound/snell/) ו-[Snell Outbound](/configuration/outbound/snell/).

#### 1.13.14

* תיקונים ושיפורים

#### 1.14.0-alpha.33

* הוספת גרסת jailbreak ל-iOS **1**
* תיקונים ושיפורים

**1**:

גרסת jailbreak חדשה של לקוח [sing-box for Apple](/clients/apple/) ל-iOS זמינה כעת, ומופצת כקובץ `.deb` עבור iOS 15.0+ במצב rootless מתוך [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). בניגוד לגרסאות App Store ו-TestFlight, היא יכולה להריץ [שרת Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) במכשיר ותומכת ב-[התאמת תהליכים](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`, וכדומה) בכללי ניתוב ובכללי DNS.

#### 1.14.0-alpha.32

* הוספת תמיכה בלוח הבקרה (dashboard) עבור שירות ה-API **1**
* הוספת שירות USB/IP **2**
* תיקונים ושיפורים

**1**:

[שירות ה-API של sing-box](/configuration/service/api/) יכול כעת להוריד, לעדכן ולהגיש את [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) ישירות דרך המאזין שלו, בהגדרה באמצעות האפשרות החדשה [`dashboard`](/configuration/service/api/#dashboard).

**2**:

השירותים החדשים [שרת USB/IP](/configuration/service/usbip-server/) ו-[לקוח USB/IP](/configuration/service/usbip-client/) מייצאים ומייבאים התקני USB על גבי פרוטוקול [USB/IP](https://usbip.sourceforge.net/), המבוסס על [sing-usbip](https://github.com/SagerNet/sing-usbip), אשר מוסיף תמיכה בחיבור חם (hotplug) תוך שמירה על תאימות ל-USB/IP תקני. ייצוא התקנים מקומיים שנבחרו בתצורה (`provider: default`) פועל דרך ה-CLI ב-Linux, Windows ו-macOS ודורש הרשאות מוגברות (macOS דורשת בנוסף build עם CGO והשבתה של System Integrity Protection). עם `provider: dynamic`, ההתקנים מסופקים במקום זאת בזמן ריצה דרך שירות ה-API על ידי הלקוחות הגרפיים ב-macOS וב-Android, או דרך [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.31

* תיקונים ושיפורים

#### 1.14.0-alpha.30

* הכירו את שירות ה-API של sing-box **1**
* Apple/Android: הכירו את השליטה מרחוק **2**
* הכירו את sing-box Dashboard **3**
* תיקונים ושיפורים

**1**:

[שירות ה-API של sing-box](/configuration/service/api/) החדש הוא שרת gRPC לצפייה ושליטה במופע sing-box הרץ, החושף את אותו ממשק שבו משתמשים הלקוחות הגרפיים באופן מקומי: מצב שירות, יומנים, קבוצות Outbound (בחירה ובדיקות URL), מצב Clash, מעקב אחר חיבורים, וכלים כגון בדיקות איכות רשת, בדיקות STUN ופעולות Tailscale.

**2**:

הלקוחות הגרפיים לפלטפורמות Apple ול-Android יכולים כעת לשלוט במופעי sing-box מרוחקים המריצים את שירות ה-API. שרתים מרוחקים (URL ו-secret) מנוהלים בהגדרות. לאחר מכן ניתן לעבור בעמודי לוח הבקרה, היומנים, החיבורים, הקבוצות והכלים בין השירות המקומי לבין מופעים מרוחקים.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) הוא לקוח אינטרנט חדש עבור שירות ה-API, המספק כמעט את אותה חוויה כמו הלקוחות הגרפיים. מופע ציבורי זמין בכתובת <http://sing-box-dashboard.sagernet.org> (קיצור דרך: dash.sing-box.app).

#### 1.14.0-alpha.29

* תיקונים ושיפורים

#### 1.13.13

* תיקונים ושיפורים

#### 1.14.0-alpha.27

* הוספת שרת Tailscale SSH **1**
* תיקונים ושיפורים

**1**:

לנקודות הקצה של [Tailscale](/configuration/endpoint/tailscale/#ssh_server) נוסף השדה [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server), המפעיל שרת Tailscale SSH בפורט 22 של ה-tailnet. רשימת בקרת הגישה ל-SSH במסוף הניהול של Tailscale שולטת בגישה וממפה כל חיבור למשתמש מקומי. ההתנהגות משתנה לפי הפלטפורמה, ועדיין אין תמיכה ב-iOS וב-tvOS. הערך יכול להיות `true` (שקול ל-`{ "enabled": true }`) או אובייקט שמגדיר גם את [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) ו-[`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* הוספת ערפול (obfs) מסוג gecko עבור Hysteria2 **1**
* תיקונים ושיפורים

**1**:

מוסיף את `gecko` כסוג חדש של ערפול תעבורת QUIC עבור [Hysteria2 Inbound](/configuration/inbound/hysteria2/#obfstype) ו-[Outbound](/configuration/outbound/hysteria2/#obfstype), לצד ה-`salamander` הקיים. Gecko תומך בשדות הניתנים להגדרה [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ברירת מחדל 512) ו-[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ברירת מחדל 1200).

#### 1.14.0-alpha.25

* ביטול ההוצאה משימוש של שדות חיוג בנקודת הקצה Tailscale והסרת `control_http_client` **1**
* תיקונים ושיפורים

**1**:

השדה `control_http_client` בנקודות הקצה [Tailscale](/configuration/endpoint/tailscale/) שנוסף ב-`1.14.0-alpha.13` הוסר, וההוצאה משימוש של [שדות חיוג](/configuration/endpoint/tailscale/#שדות-חיוג-dial-fields) בוטלה.

#### 1.13.12

* עדכון naiveproxy לגרסה v148.0.7778.96-1
* תיקונים ושיפורים

#### 1.14.0-alpha.22

* הוספת שירות Hysteria Realm ותמיכה בחציית NAT עבור Hysteria2 **1**
* תיקונים ושיפורים

**1**:

[שירות Hysteria Realm](/configuration/service/hysteria-realm/) החדש הוא שירות מפגש (rendezvous) עבור חציית NAT ב-Hysteria2. שרתי Hysteria2 מאחורי NAT נרשמים ב-realm באמצעות שדה ה-Inbound החדש [`realm`](/configuration/inbound/hysteria2/#realm), ולקוחות מתחברים אליהם דרך ה-realm באמצעות שדה ה-Outbound החדש [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* מתן אפשרות להתאמה אישית של מצב ה-DNS ב-TUN וחטיפת DNS של הממשק כברירת מחדל **1**
* הוספת שרת DNS מסוג mDNS **2**
* הוספת פריט כלל DNS מסוג `preferred_by` **3**
* הוספת פתרון שמות מארח מבוסס שכנים עבור שרת ה-DNS המקומי **4**
* עדכון NaiveProxy לגרסה 148.0.7778.96-1
* הוספת שיטות זיוף (spoof) נוספות ל-TLS ותמיכה בפעולת כלל ניתוב **5**
* תיקונים ושיפורים

**1**:

הוספת [`dns_mode`](/configuration/inbound/tun/#dns_mode) ו-[`dns_address`](/configuration/inbound/tun/#dns_address) ב-Inbound מסוג TUN. מצב ברירת המחדל `hijack` מגדיר כעת את ה-DNS הטבעי של הממשק בפלטפורמה (`systemd-resolved` ב-Linux, DNS לכל ממשק ב-Windows וב-Apple) ומתקין חטיפת DNS ברמת הפלטפורמה (כלל `iproute2` ב-Linux, nftables DNAT כאשר `auto_redirect` מופעל, מסנני WFP ב-Windows כאשר `strict_route` מופעל).

**2**:

[שרת ה-DNS מסוג mDNS](/configuration/dns/server/mdns/) החדש שולח שאילתות באמצעות multicast ברשת המקומית. [שרת ה-DNS המקומי](/configuration/dns/server/local/) המוגדר כברירת מחדל פותר גם את `*.local.` וכן אזורים הפוכים של link-local ב-IPv4/IPv6.

**3**:

פריט כלל ה-DNS החדש [`preferred_by`](/configuration/dns/rule/#preferred_by) מתאים לדומיינים ששרתי ה-DNS המצוינים מחשיבים כשמות המועדפים עליהם. סוגי השרתים הנתמכים הם `hosts`, `local`, `mdns`, `tailscale`, ו-`resolved`. דפי הדוגמאות של [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) ו-[Resolved](/configuration/dns/server/resolved/) עודכנו להשתמש בפריט כלל זה במקום התבנית הקודמת של `evaluate` + `ip_accept_any` + `respond`.

**4**:

מוסיף את [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) לשרת ה-DNS המקומי. סיומות המצוינות ברשימה (כל אחת מתחילה ב-`.`) גורמות לשאילתות A/AAAA עבור מארחים בעלי תווית יחידה תחת סיומות אלה להיענות מ-[מפענח השכנים](/configuration/shared/neighbor/) במקום מהשרת במעלה הזרם (לדוגמה `[".", ".lan"]`).

**5**:

מוסיף את [שיטות הזיוף](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5`, ו-`wrong-timestamp`, ומוסיף את [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) לפעולות כלל ניתוב עבור זיוף TLS לפי כלל ללא הגדרות TLS ב-Outbound.

#### 1.14.0-alpha.20

* תיקונים ושיפורים

#### 1.14.0-alpha.19

* שימור הערות בעת עיצוב מחדש
* הוספת אפשרויות אלגוריתמי הצפנה, MAC והחלפת מפתחות עבור Outbound מסוג SSH **1**
* הוספת אפשרויות פסק זמן לשאילתות DNS **2**
* תיקונים ושיפורים

**1**:

ראו [SSH](/configuration/outbound/ssh/#cipher).

**2**:

הוספת [`dns.timeout`](/configuration/dns/#timeout), עם דריסות לכל שאילתה דרך [פעולת כלל DNS](/configuration/dns/rule_action/#timeout) ו-[פעולת כלל הניתוב `resolve`](/configuration/route/rule_action/#timeout), ושדה `timeout` ב-[`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* הוספת מנוע TLS של Windows **1**
* תיקונים ושיפורים

**1**:

הערך החדש `windows` עבור [`engine`](/configuration/shared/tls/#engine) של TLS Outbound מנתב את לחיצת היד של TLS דרך Schannel באמצעות SSPI. זמין רק ב-Windows build 17763 ואילך (Windows 10 גרסה 1809, Windows Server 2019 או חדש יותר). משא ומתן על TLS 1.3 מתבצע רק ב-Windows 11 או Windows Server 2022 וחדש יותר.

#### 1.13.11

* תיקון כשל במחפש התהליכים (process searcher) שהוכנס ב-1.13.9
* תיקונים ושיפורים

#### 1.14.0-alpha.16

* הוספת תמיכה בפרופיל ACME עבור תעודות כתובת IP **1**
* תיקונים ושיפורים

**1**:

ראו [ספק תעודות ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* תיקון כשל במחפש התהליכים (process searcher) שהוכנס ב-1.13.9

#### 1.14.0-alpha.15

* הוספת תמיכה בדומיין חיפוש עבור Tailscale DNS **1**
* תיקונים ושיפורים

**1**:

ראו [שרת DNS של Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* תיקונים ושיפורים

#### 1.14.0-alpha.13

* איחוד לקוח ה-HTTP **1**
* הוספת מנועי HTTP ו-TLS של Apple **2**
* איחוד פרמטרי HTTP/2 ו-QUIC **3**
* הוספת זיוף TLS (TLS spoof) **4**
* תיקונים ושיפורים

**1**:

האפשרות החדשה ברמה העליונה [`http_clients`](/configuration/shared/http-client/) מגדירה לקוחות HTTP לשימוש חוזר (מנוע, גרסה, חייגן, TLS, פרמטרי HTTP/2 ו-QUIC). רכיבים שמבצעים בקשות HTTP יוצאות — ערכות כללים מרוחקות, ספקי תעודות ACME ו-Cloudflare Origin CA, שדה `verify_client_url` של DERP, ושדה `control_http_client` של Tailscale — מקבלים כעת אובייקט לקוח HTTP מוטבע או תג של רשומת `http_clients`, במקום שדות החיוג וה-TLS שהוטמעו בעבר בכל רכיב.

[`route.default_http_client`](/configuration/route/#default_http_client) בוחר את לקוח ה-HTTP המוגדר כברירת מחדל עבור ערכות כללים מרוחקות. אם הוא ריק, נעשה שימוש ברשומת `http_clients` הראשונה. מנגנון הנסיגה מדור קודם (שימוש ב-Outbound המוגדר כברירת מחדל כאשר `http_clients` ריק לחלוטין) הוצא משימוש ויוסר ב-sing-box 1.16.0, יחד עם האפשרות מדור קודם `download_detour` בערכת כללים מרוחקת ושדות החייגן מדור קודם בנקודות קצה של Tailscale.

**2**:

מנוע `apple` חדש זמין בפלטפורמות Apple בשני מקומות בלתי תלויים:

* [`engine` של לקוח HTTP](/configuration/shared/http-client/#engine) — מנתב בקשות HTTP דרך `NSURLSession`.
* [`engine`](/configuration/shared/tls/#engine) של TLS Outbound — מנתב את לחיצת היד של TLS דרך `Network.framework` עבור חיבורי לקוח TCP TLS ישירים.

לשני המנועים קיימות מגבלות פלטפורמה המתועדות בכל שדה.

**3**:

פרמטרי [HTTP/2](/configuration/shared/http2/) ו-[QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) משותפים כעת בין Outbounds מבוססי QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ולקוחות HTTP המריצים HTTP/2 או HTTP/3.

שינוי זה מוציא משימוש את שדות הכוונון של Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ו-`disable_mtu_discovery`. הם יוסרו ב-sing-box 1.16.0.

**4**:

נוספו השדות [`spoof`](/configuration/shared/tls/#spoof) ו-[`spoof_method`](/configuration/shared/tls/#spoof_method) עבור TLS Outbound. כאשר אפשרות זו מופעלת, נשלחת הודעת ClientHello מזויפת הנושאת SNI מרשימה מותרת לפני לחיצת היד האמיתית כדי להטעות התקני ביניים המסננים לפי SNI. נדרשות הרשאות `CAP_NET_RAW` + `CAP_NET_ADMIN` או root ב-Linux וב-macOS, והרשאות מנהל (Administrator) ב-Windows (ארכיטקטורת ARM64 אינה נתמכת). שמות שרתים שהם כתובות IP מילוליות נדחים.

#### 1.14.0-alpha.12

* תיקון כך ששרת DNS מסוג fake-ip יחזיר SUCCESS כאשר סוג הכתובת אינו מוגדר
* תיקונים ושיפורים

#### 1.13.8

* עדכון naiveproxy לגרסה v147.0.7727.49-1
* תיקון כך ששרת DNS מסוג fake-ip יחזיר SUCCESS כאשר סוג הכתובת אינו מוגדר
* תיקונים ושיפורים

#### 1.14.0-alpha.11

* הוספת מטמון DNS אופטימי **1**
* עדכון NaiveProxy לגרסה 147.0.7727.49
* תיקונים ושיפורים

**1**:

מטמון DNS אופטימי מחזיר מיד תגובה שפג תוקפה מהמטמון תוך רענון שלה ברקע, ובכך מפחית השהיית זנב (tail latency) עבור שאילתות חוזרות. מופעל באמצעות [`optimistic`](/configuration/dns/#optimistic) באפשרויות ה-DNS, וניתן לשמור אותו בין הפעלות מחדש באמצעות האפשרות החדשה [`store_dns`](/configuration/experimental/cache-file/#store_dns) של קובץ המטמון. שדה [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) לכל שאילתה זמין גם בפעולות כללי DNS ובפעולת כלל הניתוב `resolve`.

שינוי זה מוציא משימוש את אפשרות ה-DNS `independent_cache` ואת אפשרות קובץ המטמון `store_rdrc` (המוחלפת על ידי `store_dns`). שתיהן יוסרו ב-sing-box 1.16.0. ראו [הגירה](/migration/#הגירה-של-מטמון-dns-עצמאי-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* הוספת פעולת כלל ה-DNS `evaluate` ושדות התאמת תגובה (Response Match Fields) **1**
* `ip_version` ו-`query_type` משפיעים כעת גם על חיפושי DNS פנימיים **2**
* הוספת פריט הכלל `package_name_regex` לכללי ניתוב, כללי DNS וכללי Headless **3**
* הוספת Inbound מסוג cloudflared **4**
* תיקונים ושיפורים

**1**:

שדות התאמת תגובה ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ו-[`response_extra`](/configuration/dns/rule/#response_extra)) מתאימים מול תגובת ה-DNS שהוערכה. הם מותנים בשדה החדש [`match_response`](/configuration/dns/rule/#match_response) ומאוכלסים על ידי פעולת כלל ה-DNS הקודמת [`evaluate`](/configuration/dns/rule_action/#evaluate). ניתן גם להחזיר את התגובה שהוערכה ישירות באמצעות פעולת [`respond`](/configuration/dns/rule_action/#respond).

שינוי זה מוציא משימוש את שדות סינון הכתובות מדור קודם (`ip_cidr`, `ip_is_private` ללא `match_response`) בכללי DNS, את אפשרות פעולת כלל ה-DNS מדור קודם `strategy`, ואת פריט כלל ה-DNS מדור קודם `rule_set_ip_cidr_accept_empty`. שלושתם יוסרו ב-sing-box 1.16.0. ראו [הגירה](/migration/#הגירה-של-שדות-סינון-כתובות-להתאמת-תגובה-migrate-address-filter-fields-to-response-matching).

**2**:

השדות `ip_version` ו-`query_type` בכללי DNS, יחד עם `query_type` בערכות הכללים שאליהן הם מפנים, חלים כעת בכל בדיקה של כלל DNS. הדבר כולל התאמות בעת פענוח פנימי של שמות דומיין ללא פנייה לשרת DNS מסוים (למשל בפעולת כלל הניתוב `resolve` ללא הגדרה של `server`). לא ניתן עוד לשלב שדות אלה באותה תצורת DNS עם אף אחד משדות ה-DNS הישנים שהוצאו משימוש בסעיף **1**. תצורה כזו תידחה בעת ההפעלה. ראו [הגירה](/migration/#שינויים-בהתנהגות-ip_version-ו-query_type-בכללי-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

ראו [כלל ניתוב](/configuration/route/rule/#package_name_regex), [כלל DNS](/configuration/dns/rule/#package_name_regex) ו-[כלל Headless](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

ראו [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* תיקונים ושיפורים

#### 1.13.6

* תיקונים ושיפורים

#### 1.14.0-alpha.8

* הוספת פרופיל BBR ואקראיות של מרווח דילוג פורטים עבור Hysteria2 **1**
* תיקונים ושיפורים

**1**:

ראו [Hysteria2 Inbound](/configuration/inbound/hysteria2/#bbr_profile) ו-[Hysteria2 Outbound](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* תיקונים ושיפורים

#### 1.14.0-alpha.7

* תיקונים ושיפורים

#### 1.13.4

* תיקונים ושיפורים

#### 1.14.0-alpha.4

* ארגון מחדש של תמיכת ACME למערכת ספקי התעודות **1**
* הוספת ספק תעודות Cloudflare Origin CA **2**
* הוספת ספק תעודות Tailscale **3**
* תיקונים ושיפורים

**1**:

ראו [ספק תעודות](/configuration/shared/certificate-provider/) ו-[הגירה](/migration/#הגירה-של-acme-מוטבע-לספק-תעודות-migrate-inline-acme-to-certificate-provider).

**2**:

ראו [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

ראו [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* הוספת חבילות APK עבור OpenWrt ו-Alpine למהדורה **1**
* תמיכה לאחור ב-macOS 10.13 High Sierra **2**
* שירות OCM: הוספת תמיכת WebSocket עבור Responses API **3**
* תיקונים ושיפורים

**1**:

קובצי APK של Alpine משתמשים ב-`linux` בשם הקובץ כדי להבחין בינם לבין חבילות APK של OpenWrt המשתמשות בקידומת `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

קובצי בינארי מדור קודם ל-macOS (עם הסיומת `-legacy-macos-10.13`) תומכים כעת ב-macOS 10.13 High Sierra, ונבנים באמצעות Go 1.25 עם תיקונים מתוך [SagerNet/go](https://github.com/SagerNet/go).

**3**:

ראו [OCM](/configuration/service/ocm).

#### 1.12.24

* תיקונים ושיפורים

#### 1.14.0-alpha.2

* הוספת חבילות APK עבור OpenWrt ו-Alpine למהדורה **1**
* תמיכה לאחור ב-macOS 10.13 High Sierra **2**
* שירות OCM: הוספת תמיכת WebSocket עבור Responses API **3**
* תיקונים ושיפורים

**1**:

קובצי APK של Alpine משתמשים ב-`linux` בשם הקובץ כדי להבחין בינם לבין חבילות APK של OpenWrt המשתמשות בקידומת `openwrt`:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

קובצי בינארי מדור קודם ל-macOS (עם הסיומת `-legacy-macos-10.13`) תומכים כעת ב-macOS 10.13 High Sierra, ונבנים באמצעות Go 1.25 עם תיקונים מתוך [SagerNet/go](https://github.com/SagerNet/go).

**3**:

ראו [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* הוספת פריטי הכלל `source_mac_address` ו-`source_hostname` **1**
* הוספת אפשרויות ה-TUN `include_mac_address` ו-`exclude_mac_address` **2**
* עדכון NaiveProxy לגרסה 145.0.7632.159 **3**
* תיקונים ושיפורים

**1**:

פריטי כלל חדשים להתאמת התקני LAN לפי כתובת MAC ושם מארח באמצעות פתרון שכנים. נתמך ב-Linux, ב-macOS או בלקוחות גרפיים ב-Android וב-macOS.

ראו [כלל ניתוב](/configuration/route/rule/#source_mac_address), [כלל DNS](/configuration/dns/rule/#source_mac_address) ו-[פתרון שכנים](/configuration/shared/neighbor/).

**2**:

הגבלת התקנים או החרגתם מניתוב TUN לפי כתובת MAC. נתמך רק ב-Linux כאשר `auto_route` ו-`auto_redirect` מופעלים.

ראו [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

זהו אינו עדכון רשמי מטעם NaiveProxy. במקום זאת, מדובר בעדכון של בסיס הקוד של Chromium המתוחזק על ידי Project S.

#### 1.13.2

* תיקונים ושיפורים

#### 1.13.1

* תיקונים ושיפורים

#### 1.12.14

* החלת תיקונים מגרסאות חדשות יותר

#### 1.13.0

שינויים חשובים מאז 1.12:

* הוספת NaiveProxy Outbound **1**
* הוספת תמיכה בהתאמה מוקדמת (Pre-match) עבור `auto_redirect` **2**
* שיפור `auto_redirect` **3**
* הוספת אפשרות תעודות Chrome Root Store **4**
* הוספת אפשרויות חדשות לספקי אתגר ACME DNS-01 **5**
* הוספת תמיכה במצב Wi-Fi עבור Linux ו-Windows **6**
* הוספת העדפות עקומות, נעילת מפתח ציבורי SHA256, mTLS ושדה `query_server_name` של ECH לאפשרויות TLS **7**
* הוספת תמיכה ב-kTLS **8**
* הוספת תמיכה בפרוקסי ל-ICMP echo (ping) **9**
* הוספת פריטי הכלל `interface_address`, `network_interface_address` ו-`default_interface_address` **10**
* הוספת פריט כלל הניתוב `preferred_by` **11**
* שיפור שרת ה-DNS `local` **12**
* הוספת האפשרויות `disable_tcp_keep_alive`, `tcp_keep_alive` ו-`tcp_keep_alive_interval` עבור שדות האזנה ושדות חיוג **13**
* הוספת האפשרות `bind_address_no_port` עבור שדות חיוג **14**
* הוספת אפשרויות ממשק מערכת, שרת ממסר ופרסום תגים (advertise tags) עבור נקודת קצה Tailscale **15**
* הוספת שירות Claude Code Multiplexer **16**
* הוספת שירות OpenAI Codex Multiplexer **17**
* Apple/Android: שכתוב ממשק המשתמש הגרפי (GUI)
* Apple/Android: הוספת תמיכה בשיתוף תצורות באמצעות [QRS](https://github.com/qifi-dev/qrs)
* Android: הוספת תמיכה בהתגוננות מפני זיהוי VPN באמצעות Xposed
* הסרת התמיכה ב-go1.23 **18**
* הסרת התמיכה ב-Android 5.0 **19**
* עדכון uTLS לגרסה v1.8.2 **20**
* עדכון quic-go לגרסה v0.59.0
* עדכון gVisor לגרסה v20250811
* עדכון Tailscale לגרסה v1.92.4

**1**:

NaiveProxy Outbound תומך כעת ב-QUIC, ב-ECH, ב-UDP מעל TCP ובבקרת גודש QUIC הניתנת להגדרה.

זמין רק בפלטפורמות Apple, ב-Android, ב-Windows ובחלק מארכיטקטורות Linux. כל מהדורת Windows כוללת את `libcronet.dll` — ודאו שקובץ זה נמצא באותה תיקייה כמו `sing-box.exe` או בתיקייה המופיעה ב-`PATH`.

ראו [NaiveProxy Outbound](/configuration/outbound/naive/).

**2**:

`auto_redirect` מאפשר כעת לעקוף את sing-box עבור חיבורים על בסיס כללי ניתוב.

פעולת כלל חדשה בשם `bypass` מוצגת כדי לתמוך בתכונה זו. כאשר מתבצעת התאמה במהלך התאמה מוקדמת (Pre-match), החיבור יעקוף את sing-box ויתחבר ישירות.

תכונה זו דורשת Linux עם `auto_redirect` מופעל.

ראו [התאמה מוקדמת (Pre-match)](/configuration/shared/pre-match/) ו-[פעולת כלל](/configuration/route/rule_action/#bypass).

**3**:

`auto_redirect` דוחה כעת חיבורי MPTCP כברירת מחדל כדי לתקן בעיות תאימות. ניתן לשנות זאת כך שיעקוף את sing-box באמצעות האפשרות החדשה `exclude_mptcp`.

מוסיף כלל iproute2 חלופי הנבדק לאחר כללי ברירת המחדל של המערכת (32766: main, 32767: default), ומבטיח שהתעבורה תנותב לטבלת sing-box כאשר לא נמצא נתיב בטבלאות המערכת. ניתן להתאים אישית את אינדקס הכלל באמצעות `auto_redirect_iproute2_fallback_rule_index` (ברירת מחדל: 32768).

ראו [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

מוסיף את `chrome` כאפשרות חדשה של מאגר תעודות לצד `mozilla`. שני המאגרים מסננים תעודות CA המבוססות בסין.

ראו [תעודה](/configuration/certificate/#store).

**5**:

ראו [אתגר DNS-01](/configuration/shared/dns01_challenge/).

**6**:

sing-box יכול כעת לנטר את מצב ה-Wi-Fi ב-Linux וב-Windows כדי לאפשר כללי ניתוב המבוססים על `wifi_ssid` ו-`wifi_bssid`.

ראו [מצב Wi-Fi](/configuration/shared/wifi-state/).

**7**:

ראו [TLS](/configuration/shared/tls/).

**8**:

מוסיף את האפשרויות `kernel_tx` ו-`kernel_rx` עבור TLS Inbound. מאפשר פריקת TLS ברמת הקרנל באמצעות `splice(2)` ב-Linux 5.1+ עם TLS 1.3.

ראו [TLS](/configuration/shared/tls/).

**9**:

sing-box יכול כעת לשמש פרוקסי עבור בקשות ICMP echo (ping). סוג רשת חדש `icmp` זמין עבור כללי ניתוב. נתמך מ-Inbounds מסוג TUN, WireGuard ו-Tailscale אל Outbounds מסוג Direct, WireGuard ו-Tailscale. הפעולה `reject` יכולה גם להשיב לבקשות ICMP echo.

**10**:

פריטי כלל חדשים להתאמה על בסיס כתובות IP של ממשקים, זמינים בכללי ניתוב, בכללי DNS ובערכות כללים.

**11**:

מתאים לנתיבים המועדפים של Outbounds. עבור Tailscale: דומיינים של MagicDNS וכתובות ה-IP המותרות של עמיתים. עבור WireGuard: כתובות ה-IP המותרות של עמיתים.

**12**:

שרת ה-DNS `local` משתמש כעת בפתרון שמות מובנה של הפלטפורמה: `getaddrinfo`/libresolv בפלטפורמות Apple, ו-systemd-resolved DBus ב-Linux. אפשרות חדשה `prefer_go` זמינה לביטול השימוש בכך.

ראו [DNS מקומי](/configuration/dns/server/local/).

**13**:

תקופת ההתחלה המוגדרת כברירת מחדל של TCP keep-alive עודכנה מ-10 דקות ל-5 דקות.

ראו [שדות חיוג](/configuration/shared/dial/#tcp_keep_alive).

**14**:

מוסיף תמיכה באפשרות השקע של Linux `IP_BIND_ADDRESS_NO_PORT` בעת קישור מפורש לכתובת מקור.

דבר זה מאפשר שימוש חוזר באותו פורט מקור עבור מספר חיבורים, ומשפר את יכולת ההרחבה בתרחישי פרוקסי בעלי מקביליות גבוהה.

ראו [שדות חיוג](/configuration/shared/dial/#bind_address_no_port).

**15**:

נקודת קצה Tailscale יכולה כעת ליצור ממשק TUN מערכתי לטיפול ישיר בתעבורה. אפשרויות חדשות `relay_server_port` ו-`relay_server_static_endpoints` עבור חיבורי ממסר נכנסים. אפשרות חדשה `advertise_tags` עבור פרסום תגי ACL.

ראו [נקודת קצה Tailscale](/configuration/endpoint/tailscale/).

**16**:

שירות CCM (Claude Code Multiplexer) מאפשר לגשת למנוי Claude Code המקומי שלכם מרחוק באמצעות אסימונים מותאמים אישית, ובכך מייתר את הצורך באימות OAuth בלקוחות מרוחקים.

ראו [CCM](/configuration/service/ccm).

**17**:

ראו [OCM](/configuration/service/ocm).

**18**:

עקב קשיי תחזוקה, sing-box 1.13.0 דורש לפחות Go 1.24 לצורך הידור.

**19**:

עקב קשיי תחזוקה, sing-box 1.13.0 תהיה הגרסה האחרונה שתתמוך ב-Android 5.0, ורק באמצעות build נפרד מדור קודם (עם הסיומת `-legacy-android-5`).

עבור קובצי בינארי עצמאיים, גרסת ה-Android המינימלית הועלתה ל-Android 6.0, מאחר ש-Termux דורש Android 7.0 ואילך.

**20**:

עדכון זה מתקן הרחבת ריפוד (padding extension) חסרה עבור טביעות אצבע של Chrome 120+.

בנוסף, התיעוד עודכן באזהרה לגבי פגיעויות זיהוי טביעת אצבע של uTLS. uTLS אינו מומלץ לעקיפת צנזורה עקב מגבלות ארכיטקטוניות יסודיות. השתמשו ב-NaiveProxy במקום זאת לעמידות מפני זיהוי טביעת אצבע של TLS.

#### 1.12.23

* תיקונים ושיפורים

#### 1.13.0-rc.5

* הוספת תמיכה ב-`mipsle`, `mips64le`, `riscv64` ו-`loong64` עבור NaiveProxy Outbound

#### 1.12.22

* תיקונים ושיפורים

#### 1.13.0-rc.3

* תיקונים ושיפורים

#### 1.12.21

* תיקונים ושיפורים

#### 1.13.0-rc.2

* תיקונים ושיפורים

#### 1.12.20

* תיקונים ושיפורים

#### 1.13.0-rc.1

* תיקונים ושיפורים

#### 1.12.19

* תיקונים ושיפורים

#### 1.13.0-beta.8

* הוספת כלל ניתוב חלופי עבור `auto_redirect` **1**
* תיקונים ושיפורים

**1**:

מוסיף כלל iproute2 חלופי הנבדק לאחר כללי ברירת המחדל של המערכת (32766: main, 32767: default), ומבטיח שהתעבורה תנותב לטבלת sing-box כאשר לא נמצא נתיב בטבלאות המערכת.

ניתן להתאים אישית את אינדקס הכלל באמצעות `auto_redirect_iproute2_fallback_rule_index` (ברירת מחדל: 32768).

#### 1.12.18

* הוספת כלל ניתוב חלופי עבור `auto_redirect` **1**
* תיקונים ושיפורים

**1**:

מוסיף כלל iproute2 חלופי הנבדק לאחר כללי ברירת המחדל של המערכת (32766: main, 32767: default), ומבטיח שהתעבורה תנותב לטבלת sing-box כאשר לא נמצא נתיב בטבלאות המערכת.

ניתן להתאים אישית את אינדקס הכלל באמצעות `auto_redirect_iproute2_fallback_rule_index` (ברירת מחדל: 32768).

#### 1.13.0-beta.6

* עדכון uTLS לגרסה v1.8.2 **1**
* תיקונים ושיפורים

**1**:

עדכון זה מתקן הרחבת ריפוד (padding extension) חסרה עבור טביעות אצבע של Chrome 120+.

בנוסף, התיעוד עודכן באזהרה לגבי פגיעויות זיהוי טביעת אצבע של uTLS. uTLS אינו מומלץ לעקיפת צנזורה עקב מגבלות ארכיטקטוניות יסודיות. השתמשו ב-NaiveProxy במקום זאת לעמידות מפני זיהוי טביעת אצבע של TLS.

#### 1.12.17

* עדכון uTLS לגרסה v1.8.2 **1**
* תיקונים ושיפורים

**1**:

עדכון זה מתקן הרחבת ריפוד (padding extension) חסרה עבור טביעות אצבע של Chrome 120+.

בנוסף, התיעוד עודכן באזהרה לגבי פגיעויות זיהוי טביעת אצבע של uTLS. uTLS אינו מומלץ לעקיפת צנזורה עקב מגבלות ארכיטקטוניות יסודיות. השתמשו ב-NaiveProxy במקום זאת לעמידות מפני זיהוי טביעת אצבע של TLS.

#### 1.13.0-beta.5

* תיקונים ושיפורים

#### 1.12.16

* תיקונים ושיפורים

#### 1.13.0-beta.4

* Apple/Android: הוספת תמיכה בשיתוף תצורות באמצעות [QRS](https://github.com/qifi-dev/qrs)
* Android: הוספת תמיכה בהתגוננות מפני זיהוי VPN באמצעות Xposed
* עדכון quic-go לגרסה v0.59.0
* תיקונים ושיפורים

#### 1.13.0-beta.2

* הוספת האפשרות `bind_address_no_port` עבור שדות חיוג **1**
* תיקונים ושיפורים

**1**:

מוסיף תמיכה באפשרות השקע של Linux `IP_BIND_ADDRESS_NO_PORT` בעת קישור מפורש לכתובת מקור.

דבר זה מאפשר שימוש חוזר באותו פורט מקור עבור מספר חיבורים, ומשפר את יכולת ההרחבה בתרחישי פרוקסי בעלי מקביליות גבוהה.

ראו [שדות חיוג](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* הוספת תמיכת ממשק מערכת עבור נקודת קצה Tailscale **1**
* תיקונים ושיפורים

**1**:

נקודת קצה Tailscale יכולה כעת ליצור ממשק TUN מערכתי לטיפול ישיר בתעבורה.

ראו [נקודת קצה Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* תיקונים ושיפורים

#### 1.13.0-alpha.36

* שנמוך quic-go לגרסה v0.57.1
* תיקונים ושיפורים

#### 1.13.0-alpha.35

* הוספת תמיכה בהתאמה מוקדמת (Pre-match) עבור `auto_redirect` **1**
* תיקונים ושיפורים

**1**:

`auto_redirect` מאפשר כעת לעקוף את sing-box עבור חיבורים על בסיס כללי ניתוב.

פעולת כלל חדשה בשם `bypass` מוצגת כדי לתמוך בתכונה זו. כאשר מתבצעת התאמה במהלך התאמה מוקדמת (Pre-match), החיבור יעקוף את sing-box ויתחבר ישירות.

תכונה זו דורשת Linux עם `auto_redirect` מופעל.

ראו [התאמה מוקדמת (Pre-match)](/configuration/shared/pre-match/) ו-[פעולת כלל](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* הוספת אפשרות תעודות Chrome Root Store **1**
* הוספת אפשרויות חדשות לספקי אתגר ACME DNS-01 **2**
* הוספת תמיכה במצב Wi-Fi עבור Linux ו-Windows **3**
* עדכון naiveproxy לגרסה 143.0.7499.109
* עדכון quic-go לגרסה v0.58.0
* עדכון tailscale לגרסה v1.92.4
* הסרת התמיכה ב-go1.23 **4**
* הסרת התמיכה ב-Android 5.0 **5**

**1**:

מוסיף את `chrome` כאפשרות חדשה של מאגר תעודות לצד `mozilla`. שני המאגרים מסננים תעודות CA המבוססות בסין.

ראו [תעודה](/configuration/certificate/#store).

**2**:

ראו [אתגר DNS-01](/configuration/shared/dns01_challenge/).

**3**:

sing-box יכול כעת לנטר את מצב ה-Wi-Fi ב-Linux וב-Windows כדי לאפשר כללי ניתוב המבוססים על `wifi_ssid` ו-`wifi_bssid`.

ראו [מצב Wi-Fi](/configuration/shared/wifi-state/).

**4**:

עקב קשיי תחזוקה, sing-box 1.13.0 דורש לפחות Go 1.24 לצורך הידור.

**5**:

עקב קשיי תחזוקה, sing-box 1.13.0 תהיה הגרסה האחרונה שתתמוך ב-Android 5.0, ורק באמצעות build נפרד מדור קודם (עם הסיומת `-legacy-android-5`).

עבור קובצי בינארי עצמאיים, גרסת ה-Android המינימלית הועלתה ל-Android 6.0, מאחר ש-Termux דורש Android 7.0 ואילך.

#### 1.12.14

* תיקונים ושיפורים

#### 1.13.0-alpha.33

* תיקונים ושיפורים

#### 1.13.0-alpha.32

* הסרת האפשרות `certificate_public_key_sha256` עבור NaiveProxy Outbound **1**
* תיקונים ושיפורים

**1**:

תעודות בחתימה עצמית משנות באופן משמעותי את התנהגות התעבורה, מה שמסכל את מטרת העיצוב של NaiveProxy להתנגד לניתוח תעבורה. מסיבה זו, ועקב עלויות תחזוקה, אין סיבה להמשיך לתמוך ב-`certificate_public_key_sha256`, שתוכננה כדי לפשט את השימוש בתעודות בחתימה עצמית.

#### 1.13.0-alpha.31

* הוספת תמיכה ב-QUIC עבור NaiveProxy Outbound **1**
* הוספת אפשרות בקרת גודש QUIC עבור NaiveProxy **2**
* תיקונים ושיפורים

**1**:

NaiveProxy Outbound תומך כעת ב-QUIC.

ראו [NaiveProxy Outbound](/configuration/outbound/naive/#quic).

**2**:

NaiveProxy Inbound ו-Outbound תומכים כעת באלגוריתמים ניתנים להגדרה לבקרת גודש של QUIC, כולל BBR ו-BBRv2.

ראו [NaiveProxy Inbound](/configuration/inbound/naive/#quic_congestion_control) ו-[NaiveProxy Outbound](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* הוספת תמיכה ב-ECH עבור NaiveProxy Outbound **1**
* הוספת האפשרות `tls.ech.query_server_name` **2**
* תיקון NaiveProxy Outbound ב-Windows **3**
* הוספת שירות OpenAI Codex Multiplexer **4**
* תיקונים ושיפורים

**1**:

ראו [NaiveProxy Outbound](/configuration/outbound/naive/#tls).

**2**:

ראו [TLS](/configuration/shared/tls/#query_server_name).

**3**:

כל גרסת Windows כוללת כעת את `libcronet.dll`. ודאו שקובץ זה נמצא באותה תיקייה כמו `sing-box.exe` או בתיקייה המופיעה ב-`PATH`.

**4**:

ראו [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* הוספת תמיכה ב-UDP over TCP עבור NaiveProxy Outbound **1**
* תיקונים ושיפורים

**1**:

ראו [NaiveProxy Outbound](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* הוספת NaiveProxy Outbound **1**
* הוספת האפשרויות `disable_tcp_keep_alive`, `tcp_keep_alive` ו-`tcp_keep_alive_interval` עבור שדות חיוג **2**
* עדכון תקופת ברירת המחדל הראשונית של TCP keep-alive מ-10 דקות ל-5 דקות
* עדכון quic-go לגרסה v0.57.1
* תיקונים ושיפורים

**1**:

זמין רק בפלטפורמות Apple, Android, Windows וחלק מארכיטקטורות Linux.

ראו [NaiveProxy Outbound](/configuration/outbound/naive/).

**2**:

ראו [שדות חיוג](/configuration/shared/dial/#tcp_keep_alive).

* __למרבה הצער, מסיבות שאינן טכניות, איננו יכולים כעת לבצע notarization לגרסה העצמאית של לקוח macOS: מכיוון שהרחבות מערכת דורשות חתימות כדי לפעול, נאלצנו להפסיק זמנית את הפצתה.__

__אנו מתכננים לתקן את בעיית ההפצה ב-App Store ולהשיק לקוח שולחני עצמאי חדש, אך עד אז, יהיו זמינים רק לקוחות ב-TestFlight (אלא אם יש לכם Apple Developer Program ואתם מהדרים מקוד המקור).__

#### 1.12.13

* תיקון Naive Inbound
* תיקונים ושיפורים

__למרבה הצער, מסיבות שאינן טכניות, איננו יכולים כעת לבצע notarization לגרסה העצמאית של לקוח macOS: מכיוון שהרחבות מערכת דורשות חתימות כדי לפעול, נאלצנו להפסיק זמנית את הפצתה.__

__אנו מתכננים לתקן את בעיית ההפצה ב-App Store ולהשיק לקוח שולחני עצמאי חדש, אך עד אז, יהיו זמינים רק לקוחות ב-TestFlight (אלא אם יש לכם Apple Developer Program ואתם מהדרים מקוד המקור).__

#### 1.12.12

* תיקונים ושיפורים

#### 1.13.0-alpha.26

* עדכון quic-go לגרסה v0.55.0
* תיקון דליפת זיכרון ב-Hysteria2
* תיקונים ושיפורים

#### 1.12.11

* תיקונים ושיפורים

#### 1.13.0-alpha.24

* הוספת שירות Claude Code Multiplexer **1**
* תיקונים ושיפורים

**1**:

שירות CCM (Claude Code Multiplexer) מאפשר לגשת למנוי Claude Code המקומי שלכם מרחוק באמצעות אסימונים מותאמים אישית, ובכך מייתר את הצורך באימות OAuth בלקוחות מרוחקים.

ראו [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* תיקון תאימות עם MPTCP **1**
* תיקונים ושיפורים

**1**:

`auto_redirect` דוחה כעת חיבורי MPTCP כברירת מחדל כדי לתקן בעיות תאימות, אך ניתן לשנות זאת לעקיפת sing-box באמצעות האפשרות החדשה `exclude_mptcp`.

ראו [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* עדכון uTLS לגרסה v1.8.1 **1**
* תיקונים ושיפורים

**1**:

עדכון זה מתקן בעיה קריטית שעלולה הייתה לגרום לזיהוי טביעות אצבע מדומות של Chrome, ראו <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* עדכון uTLS לגרסה v1.8.1 **1**
* תיקונים ושיפורים

**1**:

עדכון זה מתקן בעיה קריטית שעלולה הייתה לגרום לזיהוי טביעות אצבע מדומות של Chrome, ראו <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* תיקון תמיכת mTLS חסרה באפשרויות לקוח **1**
* תיקונים ושיפורים

ראו [TLS](/configuration/shared/tls/).

#### 1.12.9

* תיקונים ושיפורים

#### 1.13.0-alpha.16

* הוספת העדפות עקומות, הצמדת SHA256 של מפתח ציבורי ו-mTLS לאפשרויות TLS **1**
* תיקונים ושיפורים

ראו [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* עדכון quic-go לגרסה v0.54.0
* עדכון gVisor לגרסה v20250811
* עדכון Tailscale לגרסה v1.86.5
* תיקונים ושיפורים

#### 1.12.8

* תיקונים ושיפורים

#### 1.13.0-alpha.11

* תיקונים ושיפורים

#### 1.12.5

* תיקונים ושיפורים

#### 1.13.0-alpha.10

* שיפור תמיכת kTLS **1**
* תיקונים ושיפורים

**1**:

kTLS תואם כעת למימושי TLS מותאמים אישית מלבד uTLS.

#### 1.12.4

* תיקונים ושיפורים

#### 1.12.3

* תיקונים ושיפורים

#### 1.12.2

* תיקונים ושיפורים

#### 1.12.1

* תיקונים ושיפורים

#### 1.12.0

* שינוי מבנה שרתי DNS **1**
* הוספת אפשרויות מפענח דומיינים**2**
* הוספת תמיכה בפיצול TLS ובפיצול רשומות (TLS fragment/record fragment) לאפשרויות ניתוב ולאפשרויות TLS של Outbound **3**
* הוספת אפשרויות תעודות **4**
* הוספת נקודת קצה ושרת DNS של Tailscale **5**
* הסרת התמיכה ב-go1.22 **6**
* הוספת פרוטוקול AnyTLS **7**
* הגירה למימוש ECH של הספרייה התקנית (stdlib) **8**
* הוספת מנגנון לזיהוי NTP **9**
* הוספת תמיכה ב-SNI עם תווים כלליים (wildcard) עבור ShadowTLS Inbound **10**
* שיפור `auto_redirect` **11**
* הוספת אפשרויות בקרה עבור מאזינים **12**
* הוספת שירות DERP **13**
* הוספת שירות ושרת DNS של Resolved **14**
* הוספת שירות SSM API **15**
* הוספת תמיכה בכתובת loopback עבור TUN **16**
* שיפור ביצועי TUN בפלטפורמות Apple **17**
* עדכון quic-go לגרסה v0.52.0
* עדכון gVisor לגרסה 20250319.0
* עדכון מצב הלקוחות הגרפיים בחנויות **18**

**1**:

שרתי DNS עברו שינוי מבני (refactor) לשיפור הביצועים והיכולת להתרחב.

ראו [שרת DNS](/configuration/dns/server/).

לצורך הגירה, ראו [הגירה לפורמטים חדשים של שרתי DNS](/migration/#הגירה-לפורמטים-החדשים-של-שרתי-dns-migrate-to-new-dns-server-formats).

התאימות לפורמטים ישנים תוסר ב-sing-box 1.14.0.

**2**:

כללי DNS ישנים מסוג `outbound` הוצאו משימוש וניתן להחליף אותם באפשרות החדשה `domain_resolver`.

ראו [שדות חיוג](/configuration/shared/dial/#domain_resolver) ו[ניתוב](/configuration/route/#default_domain_resolver).

לצורך הגירה, ראו [הגירת פריטי כללי DNS מסוג outbound למפענח דומיינים](/migration/#הגירה-של-פריטי-outbound-בכללי-dns-למנגנון-לפענוח-שמות-דומיין-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

ראו [פעולת ניתוב](/configuration/route/rule_action/#tls_fragment) ו-[TLS](/configuration/shared/tls/).

**4**:

אפשרויות תעודות חדשות מאפשרות לכם לנהל את רשימת ברירת המחדל של תעודות CA מסוג X509 המהימנות.

עבור רשימת התעודות של המערכת, תוקנה בעיה שבה Go לא קרא כראוי תעודות מהימנות ב-Android.

ניתן גם להשתמש ברשימה הכלולה של Mozilla במקום זאת, או להוסיף תעודות מהימנות בעצמכם.

ראו [תעודה](/configuration/certificate/).

**5**:

ראו [Tailscale](/configuration/endpoint/tailscale/).

**6**:

עקב קשיי תחזוקה, sing-box 1.12.0 דורש לפחות Go 1.23 לצורך הידור.

עבור משתמשי Windows 7, קבצים בינאריים לגרסאות ישנות ממשיכים להיות מהודרים עם Go 1.23 ותיקונים מתוך [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

פרוטוקול AnyTLS החדש נועד להפחית מאפייני תעבורה של פרוקסי TLS ומגיע עם מנגנון ריבוב (multiplexing) חדש.

ראו [AnyTLS Inbound](/configuration/inbound/anytls/) ו-[AnyTLS Outbound](/configuration/outbound/anytls/).

**8**:

ראו [TLS](/configuration/shared/tls).

תג ה-build `with_ech` אינו נדרש עוד והוסר.

**9**:

ראו [זיהוי פרוטוקול](/configuration/route/sniff/).

**10**:

ראו [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

כעת `auto_redirect` מתקן בעיות תאימות בין TUN לרשתות גשר (bridge) של Docker, ראו [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

כעת ניתן להגדיר את `bind_interface`, `routing_mark` ו-`reuse_addr` בשדות האזנה.

ראו [שדות האזנה](/configuration/shared/listen/).

**13**:

שירות DERP הוא שרת Tailscale DERP, בדומה ל-[derper](https://pkg.go.dev/tailscale.com/cmd/derper).

ראו [שירות DERP](/configuration/service/derp/).

**14**:

שירות Resolved הוא שירות DBUS מדומה של systemd-resolved לקבלת הגדרות DNS מתוכניות אחרות (לדוגמה NetworkManager) ואספקת פתרון DNS.

ראו [שירות Resolved](/configuration/service/resolved/) ו-[שרת DNS של Resolved](/configuration/dns/server/resolved/).

**15**:

שירות SSM API הוא שרת RESTful API לניהול שרתי Shadowsocks.

ראו [שירות SSM API](/configuration/service/ssm-api/).

**16**:

TUN מממש כעת את StosVPN של SideStore.

ראו [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

שיפרנו משמעותית את הביצועים של TUN Inbound בפלטפורמות Apple, במיוחד במחסנית gVisor.

הנתונים הבאים נבדקו באמצעות [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) על M4 MacBook Pro.

| גרסה | מחסנית | MTU | העלאה | הורדה |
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

אנו ממשיכים לחוות בעיות בעדכון אפליקציות sing-box שלנו ב-App Store וב-Play Store. עד שנכתוב מחדש ונגיש מחדש את האפליקציות, הן נחשבות לבלתי ניתנות לשחזור. לכן, לאחר גרסה זו, לא נחזור על הודעה זו אלא אם יהיה מידע חדש.

### 1.11.15

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.32

* שיפור ביצועי TUN בפלטפורמות Apple **1**
* תיקונים ושיפורים

**1**:

שיפרנו משמעותית את הביצועים של TUN Inbound בפלטפורמות Apple, במיוחד במחסנית gVisor.

### 1.11.14

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.24

* אפשרות להפעיל יחד את `tls_fragment` ו-`tls_record_fragment` **1**
* הוספת אפשרויות פיצול (fragment) גם להגדרת לקוח TLS **2**
* תיקונים ושיפורים

**1**:

לצורך ניפוי שגיאות בלבד, מומלץ להשבית אם פיצול רשומות (record fragmentation) עובד.

ראו [פעולת ניתוב](/configuration/route/rule_action/#tls_fragment).

**2**:

ראו [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* הוספת תמיכה בכתובת loopback עבור TUN **1**
* הוספת תמיכה במטמון עבור ssm-api **2**
* תיקונים ושיפורים

**1**:

TUN מממש כעת את StosVPN של SideStore.

ראו [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

ראו [שירות SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* תיקון אפשרות `home` חסרה עבור שירות DERP **1**
* תיקונים ושיפורים

**1**:

כעת ניתן לבחור מה מציג דף הבית של DERP, ממש כמו עם הדגל `-home` של derper.

ראו [DERP](/configuration/service/derp/#home).

### 1.11.13

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.17

* עדכון quic-go לגרסה v0.52.0
* תיקונים ושיפורים

#### 1.12.0-beta.15

* הוספת שירות DERP **1**
* הוספת שירות ושרת DNS של Resolved **2**
* הוספת שירות SSM API **3**
* תיקונים ושיפורים

**1**:

שירות DERP הוא שרת Tailscale DERP, בדומה ל-[derper](https://pkg.go.dev/tailscale.com/cmd/derper).

ראו [שירות DERP](/configuration/service/derp/).

**2**:

שירות Resolved הוא שירות DBUS מדומה של systemd-resolved לקבלת הגדרות DNS מתוכניות אחרות (לדוגמה NetworkManager) ואספקת פתרון DNS.

ראו [שירות Resolved](/configuration/service/resolved/) ו-[שרת DNS של Resolved](/configuration/dns/server/resolved/).

**3**:

שירות SSM API הוא שרת RESTful API לניהול שרתי Shadowsocks.

ראו [שירות SSM API](/configuration/service/ssm-api/).

### 1.11.11

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.13

* הוספת אפשרויות ניתוב לפיצול רשומות TLS (TLS record fragment) **1**
* הוספת האפשרות החסרה `accept_routes` עבור Tailscale **2**
* תיקונים ושיפורים

**1**:

ראו [פעולת ניתוב](/configuration/route/rule_action/#tls_record_fragment).

**2**:

ראו [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* הוספת אפשרויות בקרה עבור מאזינים **1**
* תיקונים ושיפורים

**1**:

כעת ניתן להגדיר את `bind_interface`, `routing_mark` ו-`reuse_addr` בשדות האזנה.

ראו [שדות האזנה](/configuration/shared/listen/).

### 1.11.10

* ביטול ההוצאה משימוש של ה-Outbound מסוג `block` **1**
* תיקונים ושיפורים

**1**:

מאחר שעדיין אין לנו תחליף לשימוש ב-Outbound מסוג `block` בבוררים, החלטנו לבטל זמנית את ההוצאה משימוש של ה-Outbound מסוג `block` עד שיימצא תחליף.

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.9

* עדכון quic-go לגרסה v0.51.0
* תיקונים ושיפורים

### 1.11.9

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.5

* תיקונים ושיפורים

### 1.11.8

* שיפור `auto_redirect` **1**
* תיקונים ושיפורים

**1**:

כעת `auto_redirect` מתקן בעיות תאימות בין TUN לרשתות גשר (bridge) של Docker, ראו [TUN](/configuration/inbound/tun/#auto_redirect).

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.3

* תיקונים ושיפורים

### 1.11.7

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-beta.1

* תיקונים ושיפורים

**1**:

כעת `auto_redirect` מתקן בעיות תאימות בין TUN לרשתות גשר (bridge) של Docker, ראו [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-alpha.19

* עדכון gVisor לגרסה 20250319.0
* תיקונים ושיפורים

#### 1.12.0-alpha.18

* הוספת תמיכה ב-SNI עם תווים כלליים (wildcard) עבור ShadowTLS Inbound **1**
* תיקונים ושיפורים

**1**:

ראו [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* הוספת מנגנון לזיהוי NTP **1**
* תיקונים ושיפורים

**1**:

ראו [זיהוי פרוטוקול](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* עדכון ההתנהגות של `domain_resolver` **1**
* תיקונים ושיפורים

**1**:

`route.default_domain_resolver` או `outbound.domain_resolver` הם כעת אופציונליים כאשר מוגדר שרת DNS אחד בלבד.

ראו [שדות חיוג](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* תיקונים ושיפורים

_איננו יכולים זמנית לעדכן את אפליקציות sing-box ב-App Store מכיוון שהבודק קבע בטעות שהפרנו את הכללים (משתמשי TestFlight אינם מושפעים)._

#### 1.12.0-alpha.13

* העברת שרת ה-DNS `predefined` לפעולת כלל DNS **1**
* תיקונים ושיפורים

**1**:

ראו [פעולת כלל DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* תיקונים ושיפורים

#### 1.12.0-alpha.11

* תיקונים ושיפורים

#### 1.12.0-alpha.10

* הוספת פרוטוקול AnyTLS **1**
* שיפור פעולת הניתוב `resolve` **2**
* הגירה למימוש ECH של הספרייה התקנית (stdlib) **3**
* תיקונים ושיפורים

**1**:

פרוטוקול AnyTLS החדש נועד להפחית מאפייני תעבורה של פרוקסי TLS ומגיע עם מנגנון ריבוב (multiplexing) חדש.

ראו [AnyTLS Inbound](/configuration/inbound/anytls/) ו-[AnyTLS Outbound](/configuration/outbound/anytls/).

**2**:

פעולת הניתוב `resolve` מקבלת כעת את `disable_cache` ואפשרויות נוספות כמו בפעולות ניתוב DNS, ראו [פעולת ניתוב](/configuration/route/rule_action).

**3**:

ראו [TLS](/configuration/shared/tls).

תג ה-build `with_ech` אינו נדרש עוד והוסר.

#### 1.12.0-alpha.7

* הוספת שרת DNS של Tailscale **1**
* תיקונים ושיפורים

**1**:

ראו [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* הוספת נקודת קצה של Tailscale **1**
* הסרת התמיכה ב-go1.22 **2**
* תיקונים ושיפורים

**1**:

ראו [Tailscale](/configuration/endpoint/tailscale/).

**2**:

עקב קשיי תחזוקה, sing-box 1.12.0 דורש לפחות Go 1.23 לצורך הידור.

עבור משתמשי Windows 7, קבצים בינאריים לגרסאות ישנות ממשיכים להיות מהודרים עם Go 1.23 ותיקונים מתוך [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* תיקונים ושיפורים

_גרסה זו מחליפה את 1.11.2, מכיוון שעקב באג בתהליך האינטגרציה הרציפה פורסמו קבצים בינריים שגויים._

#### 1.12.0-alpha.5

* תיקונים ושיפורים

### 1.11.1

* תיקונים ושיפורים

#### 1.12.0-alpha.2

* עדכון quic-go לגרסה v0.49.0
* תיקונים ושיפורים

#### 1.12.0-alpha.1

* שינוי מבנה שרתי DNS **1**
* הוספת אפשרויות מפענח דומיינים**2**
* הוספת אפשרויות ניתוב לפיצול TLS **3**
* הוספת אפשרויות תעודות **4**

**1**:

שרתי DNS עברו שינוי מבני (refactor) לשיפור הביצועים והיכולת להתרחב.

ראו [שרת DNS](/configuration/dns/server/).

לצורך הגירה, ראו [הגירה לפורמטים חדשים של שרתי DNS](/migration/#הגירה-לפורמטים-החדשים-של-שרתי-dns-migrate-to-new-dns-server-formats).

התאימות לפורמטים ישנים תוסר ב-sing-box 1.14.0.

**2**:

כללי DNS ישנים מסוג `outbound` הוצאו משימוש וניתן להחליף אותם באפשרות החדשה `domain_resolver`.

ראו [שדות חיוג](/configuration/shared/dial/#domain_resolver) ו[ניתוב](/configuration/route/#default_domain_resolver).

לצורך הגירה, ראו [הגירת פריטי כללי DNS מסוג outbound למפענח דומיינים](/migration/#הגירה-של-פריטי-outbound-בכללי-dns-למנגנון-לפענוח-שמות-דומיין-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

אפשרויות הניתוב החדשות לפיצול TLS מאפשרות לפצל את לחיצת היד של TLS כדי לעקוף חומות אש.

תכונה זו מיועדת לעקיפת חומות אש פשוטות המבוססות על **התאמת מנות לפי תוכן גלוי**, ואין להשתמש בה לעקיפת צנזורה בפועל.

מכיוון שהתכונה לא תוכננה לביצועים גבוהים, יש להחיל אותה רק על שמות שרתים שידוע שהם חסומים ולא על כל החיבורים.

ראו [פעולת ניתוב](/configuration/route/rule_action/#tls_fragment).

**4**:

אפשרויות תעודות חדשות מאפשרות לכם לנהל את רשימת ברירת המחדל של תעודות CA מסוג X509 המהימנות.

עבור רשימת התעודות של המערכת, תוקנה בעיה שבה Go לא קרא כראוי תעודות מהימנות ב-Android.

ניתן גם להשתמש ברשימה הכלולה של Mozilla במקום זאת, או להוסיף תעודות מהימנות בעצמכם.

ראו [תעודה](/configuration/certificate/).

### 1.11.0

שינויים חשובים מאז 1.10:

* הוספת פעולות לכללים **1**
* שיפור התאימות של TUN **3**
* מיזוג אפשרויות הניתוב לתוך פעולות הניתוב **4**
* הוספת פריטי הכלל `network_type`, `network_is_expensive` ו-`network_is_constrainted` **5**
* הוספת תמיכה בחיוג דרך מספר רשתות **6**
* הוספת האפשרות `cache_capacity` ל-DNS **7**
* הוספת אפשרויות הניתוב `override_address` ו-`override_port` **8**
* שדרוג ה-Outbound מסוג WireGuard לנקודת קצה **9**
* הוספת תמיכה ב-UDP GSO ל-WireGuard
* התאמה אוטומטית של GSO **10**
* הוספת אפשרות ניתוב להגדרת זמן קצוב ל-UDP **11**
* הוספת אפשרויות הסוואה נוספות ל-Hysteria2 **12**
* הוספת הפקודה `rule-set merge`
* הוספת תמיכה בדילוג בין פורטים ב-Hysteria2 **13**
* עדכון ההתנהגות של `ignore_client_bandwidth` ב-Hysteria2 **14**

**1**:

פעולות הכלל החדשות מחליפות את שדות ה-Inbound הישנים ואת שדות ה-Outbound המיוחדים, וניתן להשתמש בהן להתאמה מוקדמת **2**.

ראו [כלל](/configuration/route/rule/), [פעולת כלל](/configuration/route/rule_action/), [כלל DNS](/configuration/dns/rule/) ו[פעולת כלל DNS](/configuration/dns/rule_action/).

להנחיות הגירה ראו [הגירה של חיבורים יוצאים מיוחדים ישנים לפעולות כלל](/migration/#הגירה-של-חיבורים-יוצאים-מיוחדים-ישנים-לפעולות-כלל-migrate-legacy-special-outbounds-to-rule-actions), [הגירה של שדות חיבור נכנס ישנים לפעולות כלל](/migration/#הגירה-של-שדות-חיבור-נכנס-ישנים-לפעולות-כלל-migrate-legacy-inbound-fields-to-rule-actions) ו[הגירה של אפשרויות ניתוב DNS ישנות לפעולות כלל](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

בדומה להתאמה המוקדמת של Surge.

בפרט, כדי לשפר את התאימות של TUN, פעולות הכלל החדשות מאפשרות לדחות חיבורים עוד לפני הקמתם באמצעות TCP RST לחיבורי TCP והודעת ICMP על פורט לא נגיש למנות UDP.

ראו [פעולת כלל](/configuration/route/rule_action/).

**3**:

כשמחסנית ה-TUN מסוג `gvisor` מופעלת והקמת החיבור היוצא נכשלת, גם אם הבקשה עברה את שלב הניתוב אין צורך להקים את החיבור ומוחזרת תשובת TCP RST.

**4**:

אפשרויות הניתוב בפעולות ניתוב DNS כבר לא ייחשבו למיושנות. ראו [פעולת ניתוב DNS](/configuration/dns/rule_action/).

כעת ניתן להגדיר גם את `udp_disable_domain_unmapping` ואת `udp_connect` בפעולת הניתוב. ראו [פעולת ניתוב](/configuration/route/rule_action/).

**5**:

בלקוחות הגרפיים, פריטי כללי הניתוב החדשים מאפשרים לבצע התאמה לפי סוג הרשת (Wi-Fi, רשת סלולרית וכו׳), לפי עלות השימוש ברשת ולפי מצב החיסכון בנתונים.

ראו [כלל ניתוב](/configuration/route/rule/), [כלל ניתוב DNS](/configuration/dns/rule/) ו[כלל Headless](/configuration/rule-set/headless-rule/).

**6**:

בדומה לאסטרטגיה של Surge.

האפשרויות החדשות מאפשרות להתחבר דרך מספר ממשקי רשת, לתת עדיפות לסוג ממשק מסוים או להשתמש בו בלבד ולהגדיר את זמן ההמתנה לפני מעבר לממשקים אחרים.

ראו [שדות חיוג](/configuration/shared/dial/#network_strategy), [פעולת כלל](/configuration/route/rule_action/#network_strategy) ו[ניתוב](/configuration/route/#default_network_strategy).

**7**:

ראו [DNS](/configuration/dns/#cache_capacity).

**8**:

ראו [פעולת כלל](/configuration/route/rule_action/#override_address) ו[הגירה של שדות דריסת יעד לאפשרויות ניתוב](/migration/#הגירה-של-שדות-דריסת-יעד-לאפשרויות-ניתוב-migrate-destination-override-fields-to-route-options).

**9**:

נקודת הקצה החדשה של WireGuard משלבת יכולות של Inbound ושל Outbound. ה-Outbound הישן יוסר ב-sing-box 1.13.0.

ראו [נקודת קצה](/configuration/endpoint/), [נקודת קצה של WireGuard](/configuration/endpoint/wireguard/) ו[הגירה של שדות ה-Outbound של WireGuard לאפשרויות ניתוב](/migration/#הגירה-של-חיבור-יוצא-מסוג-wireguard-לנקודת-קצה-migrate-wireguard-outbound-to-endpoint).

**10**:

ב-Outbound ובנקודת הקצה של WireGuard יופעל GSO אוטומטית כשהוא זמין. ראו [Outbound מסוג WireGuard](/configuration/outbound/wireguard/#gso).

התמיכה ב-GSO הוסרה מ-TUN. ראו [תכונות שהוצאו משימוש](/deprecated/#האפשרות-gso-ב-tun-gso-option-in-tun).

**11**:

ראו [פעולת כלל](/configuration/route/rule_action/#udp_timeout).

**12**:

ראו [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

ראו [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

כאשר `up_mbps` ו-`down_mbps` מוגדרים, האפשרות `ignore_client_bandwidth` מונעת מהלקוחות להשתמש בבקרת הגודש BBR.

### 1.10.7

* תיקונים ושיפורים

#### 1.11.0-beta.20

* עדכון ההתנהגות של `ignore_client_bandwidth` ב-Hysteria2 **1**
* תיקונים ושיפורים

**1**:

כאשר `up_mbps` ו-`down_mbps` מוגדרים, האפשרות `ignore_client_bandwidth` מונעת מהלקוחות להשתמש בבקרת הגודש BBR.

ראו [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* הוספת תמיכה בדילוג בין פורטים ב-Hysteria2 **1**
* תיקונים ושיפורים

**1**:

ראו [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* אפשרות להוסיף לנתיבים ערכות כתובות לניתוב או להחרגה מניתוב **1**
* תיקונים ושיפורים

**1**:

כאשר `auto_redirect` אינו מופעל, `route[_exclude]_address_set` מתווסף ישירות לנתיבי TUN (שקול ל-`route[_exclude]_address`).

שימו לב שהתכונה **אינה פועלת בלקוח הגרפי ל-Android**, משום ש-VpnService של Android אינו יכול לטפל במספר רב של נתיבים (DeadSystemException). היא פועלת כראוי בכל לקוחות שורת הפקודה ובפלטפורמות Apple.

ראו [route_address_set](/configuration/inbound/tun/#route_address_set) ו-[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* הוספת הפקודה `rule-set merge`
* תיקונים ושיפורים

#### 1.11.0-beta.3

* הוספת אפשרויות הסוואה נוספות ל-Hysteria2 **1**
* תיקונים ושיפורים

**1**:

ראו [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* עדכון quic-go לגרסה v0.48.2
* תיקונים ושיפורים

#### 1.11.0-alpha.22

* הוספת אפשרות ניתוב להגדרת זמן קצוב ל-UDP **1**
* תיקונים ושיפורים

**1**:

ראו [פעולת כלל](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* הוספת תמיכה ב-UDP GSO ל-WireGuard
* התאמה אוטומטית של GSO **1**

**1**:

ב-Outbound ובנקודת הקצה של WireGuard יופעל GSO אוטומטית כשהוא זמין. ראו [Outbound מסוג WireGuard](/configuration/outbound/wireguard/#gso).

התמיכה ב-GSO הוסרה מ-TUN. ראו [תכונות שהוצאו משימוש](/deprecated/#האפשרות-gso-ב-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* שדרוג ה-Outbound מסוג WireGuard לנקודת קצה **1**
* תיקונים ושיפורים

**1**:

נקודת הקצה החדשה של WireGuard משלבת יכולות של Inbound ושל Outbound. ה-Outbound הישן יוסר ב-sing-box 1.13.0.

ראו [נקודת קצה](/configuration/endpoint/), [נקודת קצה של WireGuard](/configuration/endpoint/wireguard/) ו[הגירה של שדות ה-Outbound של WireGuard לאפשרויות ניתוב](/migration/#הגירה-של-חיבור-יוצא-מסוג-wireguard-לנקודת-קצה-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* הוספת אזהרות על הוצאה משימוש
* תיקון העברת חיבורי WebSocket דרך פרוקסי ב-Inbounds מסוג HTTP ו-mixed
* תיקונים ושיפורים

#### 1.11.0-alpha.18

* תיקונים ושיפורים

#### 1.11.0-alpha.16

* הוספת האפשרות `cache_capacity` ל-DNS **1**
* הוספת אפשרויות הניתוב `override_address` ו-`override_port` **2**
* תיקונים ושיפורים

**1**:

ראו [DNS](/configuration/dns/#cache_capacity).

**2**:

ראו [פעולת כלל](/configuration/route/rule_action/#override_address) ו[הגירה של שדות דריסת יעד לאפשרויות ניתוב](/migration/#הגירה-של-שדות-דריסת-יעד-לאפשרויות-ניתוב-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* שיפור החיוג דרך מספר רשתות **1**
* תיקונים ושיפורים

**1**:

האפשרויות החדשות מאפשרות להגדיר את אסטרטגיית הרשת בגמישות.

ראו [שדות חיוג](/configuration/shared/dial/#network_strategy), [פעולת כלל](/configuration/route/rule_action/#network_strategy) ו[ניתוב](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* הוספת תמיכה בחיוג דרך מספר רשתות **1**
* תיקונים ושיפורים

**1**:

בדומה לאסטרטגיה של Surge.

האפשרויות החדשות מאפשרות להתחבר דרך מספר ממשקי רשת, לתת עדיפות לסוג ממשק מסוים או להשתמש בו בלבד ולהגדיר את זמן ההמתנה לפני מעבר לממשקים אחרים.

ראו [שדות חיוג](/configuration/shared/dial/#network_strategy), [פעולת כלל](/configuration/route/rule_action/#network_strategy) ו[ניתוב](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* תיקונים ושיפורים

#### 1.11.0-alpha.12

* מיזוג אפשרויות הניתוב לתוך פעולות הניתוב **1**
* הוספת פריטי הכלל `network_type`, `network_is_expensive` ו-`network_is_constrainted` **2**
* תיקונים ושיפורים

**1**:

אפשרויות הניתוב בפעולות ניתוב DNS כבר לא ייחשבו למיושנות. ראו [פעולת ניתוב DNS](/configuration/dns/rule_action/).

כעת ניתן להגדיר גם את `udp_disable_domain_unmapping` ואת `udp_connect` בפעולת הניתוב. ראו [פעולת ניתוב](/configuration/route/rule_action/).

**2**:

בלקוחות הגרפיים, פריטי כללי הניתוב החדשים מאפשרים לבצע התאמה לפי סוג הרשת (Wi-Fi, רשת סלולרית וכו׳), לפי עלות השימוש ברשת ולפי מצב החיסכון בנתונים.

ראו [כלל ניתוב](/configuration/route/rule/), [כלל ניתוב DNS](/configuration/dns/rule/) ו[כלל Headless](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* שיפור התאימות של TUN **1**
* תיקונים ושיפורים

**1**:

כשמחסנית ה-TUN מסוג `gvisor` מופעלת והקמת החיבור היוצא נכשלת, גם אם הבקשה עברה את שלב הניתוב אין צורך להקים את החיבור ומוחזרת תשובת TCP RST.

#### 1.11.0-alpha.7

* הוספת פעולות לכללים **1**

**1**:

פעולות הכלל החדשות מחליפות את שדות ה-Inbound הישנים ואת שדות ה-Outbound המיוחדים, וניתן להשתמש בהן להתאמה מוקדמת **2**.

ראו [כלל](/configuration/route/rule/), [פעולת כלל](/configuration/route/rule_action/), [כלל DNS](/configuration/dns/rule/) ו[פעולת כלל DNS](/configuration/dns/rule_action/).

להנחיות הגירה ראו [הגירה של חיבורים יוצאים מיוחדים ישנים לפעולות כלל](/migration/#הגירה-של-חיבורים-יוצאים-מיוחדים-ישנים-לפעולות-כלל-migrate-legacy-special-outbounds-to-rule-actions), [הגירה של שדות חיבור נכנס ישנים לפעולות כלל](/migration/#הגירה-של-שדות-חיבור-נכנס-ישנים-לפעולות-כלל-migrate-legacy-inbound-fields-to-rule-actions) ו[הגירה של אפשרויות ניתוב DNS ישנות לפעולות כלל](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

בדומה להתאמה המוקדמת של Surge.

בפרט, כדי לשפר את התאימות של TUN, פעולות הכלל החדשות מאפשרות לדחות חיבורים עוד לפני הקמתם באמצעות TCP RST לחיבורי TCP והודעת ICMP על פורט לא נגיש למנות UDP.

ראו [פעולת כלל](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* עדכון quic-go לגרסה v0.48.1
* תיקון הגדרת שער הרשת של TUN
* תיקונים ושיפורים

#### 1.11.0-alpha.2

* הוספת אזהרות בעת שימוש בתכונות שהוצאו משימוש
* תיקונים ושיפורים

#### 1.11.0-alpha.1

* עדכון quic-go לגרסה v0.48.0
* תיקונים ושיפורים

### 1.10.1

* תיקונים ושיפורים

### 1.10.0

שינויים חשובים מאז 1.9:

* הוספת הפניה אוטומטית **1**
* הוספת תמיכה ב-AdGuard DNS Filter **2**
* מיזוג שדות הכתובות של TUN **3**
* הוספת אפשרויות להתאמה אישית של `auto-route` ושל `auto-redirect` **4**
* הסרת התמיכה ב-go1.18 וב-go1.19 **5**
* הוספת תמיכה בפסיק סופי בתצורת JSON
* שיפור מנגנוני זיהוי הפרוטוקולים **6**
* הוספת סוג חדש של ערכת כללים בשם `inline` **7**
* הוספת אפשרויות לבקרת גישה ל-Clash API **8**
* הוספת פריט הכלל `rule_set_ip_cidr_accept_empty` לסינון כתובות ב-DNS **9**
* הוספת תמיכה בטעינה מחדש אוטומטית של ערכות כללים מקומיות
* עדכון אופן השימוש ב-fsnotify **10**
* הוספת תמיכה בכתובות IP לפקודה `rule-set match`
* הוספת הפקודה `rule-set decompile`
* הוספת פריט הכלל `process_path_regex`
* עדכון uTLS לגרסה v1.6.7 **11**
* ייעול צריכת הזיכרון של ערכות כללים **12**

**1**:

תכונת ההפניה האוטומטית החדשה מאפשרת ל-TUN להגדיר אוטומטית הפניה של חיבורים לשיפור ביצועי הפרוקסי.

כשהפניה אוטומטית מופעלת, האפשרויות החדשות לערכות כתובות ניתוב מאפשרות להגדיר בחומת האש באופן אוטומטי כללי CIDR לכתובות IP של יעדים מתוך ערכת כללים שנבחרה.

התעבורה ליעדים שצוינו או ליעדים שלא צוינו תעקוף את נתיבי sing-box לשיפור הביצועים (למשל, כדי שהנתב ימשיך להעביר את הטיפול בתעבורה ישירה לחומרה).

ראו [TUN](/configuration/inbound/tun).

**2**:

התכונה החדשה מאפשרת להשתמש ברשימות של AdGuard DNS Filter ב-sing-box גם ללא AdGuard Home.

ראו [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

ראו [הגירה](/migration/#שדות-הכתובות-של-tun-אוחדו-tun-address-fields-are-merged).

**4**:

ראו [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ו-[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

עקב קשיי תחזוקה, sing-box 1.10.0 דורש לפחות Go 1.20 לצורך הידור.

**6**:

נוספו מנגנוני זיהוי לפרוטוקולים BitTorrent, DTLS, RDP ו-SSH.

מנגנון הזיהוי של QUIC מסוגל כעת לחלץ כראוי את שם השרת מבקשות של Chromium ולזהות לקוחות QUIC נפוצים, ובהם Chromium, Safari, Firefox ו-quic-go (כולל uquic המתחזה ל-Chrome).

**7**:

הסוג החדש inline של [ערכת כללים](/configuration/rule-set/), שהוא גם ברירת המחדל החדשה, מאפשר לכתוב כללי Headless ישירות בלי ליצור קובץ של ערכת כללים.

**8**:

אפשרויות בקרת הגישה החדשות מאפשרות לתת ללוחות הבקרה של Clash גישה ל-Clash API ברשת המקומית, וגם להגביל ידנית את הגישה ל-API לאתרים מסוימים במקום לאפשר גישה לכולם.

ראו [Clash API](/configuration/experimental/clash-api/).

**9**:

ראו [כלל DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

כעת sing-box משתמש ב-fsnotify כראוי וממשיך לעקוב אחר קובץ היעד גם אם הוא נמחק או נוצר מחדש באמצעות שינוי שם (למשל באמצעות `mv`).

השינוי חל על כל אפשרויות הנתיב שתומכות בטעינה מחדש, לרבות `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ו-`rule_set.path`.

**11**:

כמה טביעות אצבע ישנות של Chrome הוסרו, ובמקומן ייעשה שימוש ב-chrome. ראו [utls](/configuration/shared/tls#utls).

**12**:

ראו [פורמט מקור](/configuration/rule-set/source-format/#version).

### 1.9.7

* תיקונים ושיפורים

#### 1.10.0-beta.11

* עדכון uTLS לגרסה v1.6.7 **1**

**1**:

כמה טביעות אצבע ישנות של Chrome הוסרו, ובמקומן ייעשה שימוש ב-chrome. ראו [utls](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* הוספת פריט הכלל `process_path_regex`
* תיקונים ושיפורים

_הגרסאות העצמאיות של sing-box ל-macOS (>=1.9.5/<1.10.0-beta.11) נכשלות כעת בהפעלה ללא הודעת שגיאה. כדי להפעילן יש להעניק ידנית להרחבת המערכת הרשאת **גישה מלאה לכונן**. הסיבה היא כנראה שינוי במדיניות האבטחה של Apple. בגרסאות הבאות נציג למשתמשים הודעה על כך._

### 1.9.6

* תיקונים ושיפורים

### 1.9.5

* עדכון quic-go לגרסה v0.47.0
* תיקון בעיה שמנעה מרכיב החיוג הישיר לפענח שמות דומיין
* תיקון מצב שבו לא הוחזרה שגיאה בעת קבלת מטמון DNS ריק
* תיקון הבנייה עם go1.23
* תיקון זיהוי פרוטוקולים בזרמי נתונים
* תיקון הפניה שגויה ב-clash-api
* תיקון דליפה של ערוץ האירועים ב-WireGuard
* תיקון בעיה שבה חיבור שנשמר במטמון התעלם ממגבלות הזמן לקריאה
* תיקון בחירת ממשק מנותק כממשק ברירת המחדל ב-Windows
* עדכון מזהי החבילות של הלקוחות לפלטפורמות Apple **1**

**1**:

ראו [הגירה](/migration/#עדכוני-bundle-identifier-בלקוחות-לפלטפורמות-apple-bundle-identifier-updates-in-apple-platform-clients).

אנו עדיין פועלים להחזרת כל אפליקציות sing-box ל-App Store וצופים שהתהליך יושלם תוך שבוע (SFI כבר זמינה ב-App Store ושאר האפליקציות זמינות ב-TestFlight).

#### 1.10.0-beta.8

* תיקונים ושיפורים

_בעזרת אחד הגולשים אנו פועלים להחזרת אפליקציות sing-box ל-App Store וצופים שהתהליך יושלם תוך חודש (האפליקציות כבר זמינות ב-TestFlight)._

#### 1.10.0-beta.7

* עדכון quic-go לגרסה v0.47.0
* תיקונים ושיפורים

#### 1.10.0-beta.6

* הוספת מנגנון לזיהוי RDP
* תיקונים ושיפורים

#### 1.10.0-beta.5

* הוספת תמיכה ב-PNA ל-[Clash API](/configuration/experimental/clash-api/)
* תיקונים ושיפורים

#### 1.10.0-beta.3

* הוספת מנגנון לזיהוי SSH
* תיקונים ושיפורים

#### 1.10.0-beta.2

* בנייה עם go1.23
* תיקונים ושיפורים

### 1.9.4

* עדכון quic-go לגרסה v0.46.0
* עדכון מנגנון בקרת הגודש BBR של Hysteria2
* סינון ipv4hint ו-ipv6hint ברשומות HTTPS לפי אסטרטגיית פענוח הדומיינים
* תיקון קריסה ב-Android בעת שימוש בכללים לפי תהליך
* תיקון בעיה שבה כללי סינון כתובות קיבלו שאילתות שאינן לכתובות IP
* תיקון שרת ה-UDP ב-Inbounds מסוג Shadowsocks AEAD עם מספר משתמשים
* תיקון רשימת ברירת המחדל של הפרוטוקולים למשא ומתן בתעבורת QUIC של V2Ray
* תיקון ערך ברירת המחדל לסוף הטווח באפשרויות להגדרת טווחי פורטים
* תיקון האיפוס של מנגנוני התעבורה של V2Ray
* תיקון שגיאת panic שנגרמה מיצירת מפתחות כפולים עבור `domain_suffix` בעת יצירת ערכת כללים
* תיקון דליפת חיבורי UDP בעת זיהוי פרוטוקולים
* תיקונים ושיפורים

_עקב בעיות בחשבון המפתחים שלנו ב-Apple, אפליקציות sing-box לפלטפורמות Apple אינן זמינות זמנית להורדה או לעדכון. אם החברה או הארגון שלכם מוכנים לסייע לנו לחזור ל-App Store, אנא [צרו איתנו קשר](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* עדכון quic-go לגרסה v0.46.0
* תיקונים ושיפורים

#### 1.10.0-alpha.25

* הוספת תמיכה ב-AdGuard DNS Filter **1**

**1**:

התכונה החדשה מאפשרת להשתמש ברשימות של AdGuard DNS Filter ב-sing-box גם ללא AdGuard Home.

ראו [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* הוספת תמיכה ב-Chromium למנגנון הזיהוי של QUIC
* הוספת תמיכה בזיהוי סוג הלקוח למנגנון הזיהוי של QUIC **1**
* תיקונים ושיפורים

**1**:

מנגנון הזיהוי של QUIC מסוגל כעת לחלץ כראוי את שם השרת מבקשות של Chromium ולזהות לקוחות QUIC נפוצים, ובהם Chromium, Safari, Firefox ו-quic-go (כולל uquic המתחזה ל-Chrome).

ראו [זיהוי פרוטוקול](/configuration/route/sniff/) ו[כלל ניתוב](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* ייעול צריכת הזיכרון של ערכות כללים **1**
* תיקונים ושיפורים

**1**:

ראו [פורמט מקור](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* הוספת מנגנון לזיהוי DTLS
* תיקונים ושיפורים

#### 1.10.0-alpha.19

* הוספת הפקודה `rule-set decompile`
* הוספת תמיכה בכתובות IP לפקודה `rule-set match`
* תיקונים ושיפורים

#### 1.10.0-alpha.18

* הוספת סוג חדש של ערכת כללים בשם `inline` **1**
* הוספת תמיכה בטעינה מחדש אוטומטית של ערכות כללים מקומיות
* עדכון אופן השימוש ב-fsnotify **2**
* תיקונים ושיפורים

**1**:

הסוג החדש inline של [ערכת כללים](/configuration/rule-set/), שהוא גם ברירת המחדל החדשה, מאפשר לכתוב כללי Headless ישירות בלי ליצור קובץ של ערכת כללים.

**2**:

כעת sing-box משתמש ב-fsnotify כראוי וממשיך לעקוב אחר קובץ היעד גם אם הוא נמחק או נוצר מחדש באמצעות שינוי שם (למשל באמצעות `mv`).

השינוי חל על כל אפשרויות הנתיב שתומכות בטעינה מחדש, לרבות `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ו-`rule_set.path`.

#### 1.10.0-alpha.17

* כמה שינויים שעשו קצת בלגן **1**
* שינוי השם של פריטי הכלל `rule_set_ipcidr_match_source` **2**
* הוספת פריט הכלל `rule_set_ip_cidr_accept_empty` לסינון כתובות ב-DNS **3**
* עדכון quic-go לגרסה v0.45.1
* תיקונים ושיפורים

**1**:

ייתכן שחלק מהדברים הפסיקו לעבוד. נשמח לקבל דיווחים על כל בעיה שתיתקלו בה בגרסה זו.

**2**:

שמם של פריטי הכלל `rule_set_ipcidr_match_source` בכללי ניתוב ו-DNS שונה ל-`rule_set_ip_cidr_match_source`. השם הישן יוסר ב-sing-box 1.11.0.

**3**:

ראו [כלל DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* הוספת אפשרויות להתאמה אישית של `auto-route` ושל `auto-redirect` **1**
* תיקונים ושיפורים

**1**:

ראו [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ו-[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* מיזוג שדות הכתובות של TUN **1**
* הוספת תמיכה בערכות כתובות ניתוב להפניה אוטומטית **2**

**1**:

ראו [הגירה](/migration/#שדות-הכתובות-של-tun-אוחדו-tun-address-fields-are-merged).

**2**:

התכונה החדשה תאפשר להגדיר בחומת האש באופן אוטומטי כללי CIDR לכתובות IP של יעדים מתוך ערכות הכללים שנבחרו.

התעבורה ליעדים שצוינו או ליעדים שלא צוינו תעקוף את נתיבי sing-box לשיפור הביצועים (למשל, כדי שהנתב ימשיך להעביר את הטיפול בתעבורה ישירה לחומרה).

ראו [route_address_set](/configuration/inbound/tun/#route_address_set) ו-[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* תיקון בעיה בהפניה האוטומטית שמנעה הגדרה נכונה של שרשרת forward ב-nftables
* תיקונים ושיפורים

### 1.9.3

* תיקונים ושיפורים

#### 1.10.0-alpha.10

* תיקונים ושיפורים

### 1.9.2

* תיקונים ושיפורים

#### 1.10.0-alpha.8

* הסרת התמיכה ב-go1.18 וב-go1.19 **1**
* עדכון quic-go לגרסה v0.45.0
* עדכון מנגנון בקרת הגודש BBR של Hysteria2
* תיקונים ושיפורים

**1**:

עקב קשיי תחזוקה, sing-box 1.10.0 דורש לפחות Go 1.20 לצורך הידור.

### 1.9.1

* תיקונים ושיפורים

#### 1.10.0-alpha.7

* תיקונים ושיפורים

#### 1.10.0-alpha.5

* שיפור ההפניה האוטומטית **1**

**1**:

נוספה תמיכה ב-nftables וביירוט בקשות DNS.

רכיבי Inbound מסוג TUN שבהם מופעלים `auto_route` ו-`auto_redirect` פועלים כעת כמצופה בנתבים **ללא צורך בהתערבות**.

#### 1.10.0-alpha.4

* תיקון ההפניה האוטומטית **1**
* שיפור הניתוב האוטומטי ב-Linux **2**

**1**:

רכיבי Inbound מסוג TUN שבהם מופעלים `auto_route` ו-`auto_redirect` פועלים כעת כמצופה בנתבים.

**2**:

רכיבי Inbound מסוג TUN שבהם מופעלים `auto_route` ו-`strict_route` פועלים כעת כמצופה בנתבים ובשרתים, אך יש לעדכן את אופן השימוש ב-[exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* העברת ההפניה האוטומטית ל-TUN **1**
* תיקונים ושיפורים

**1**:

נוספה תמיכה ב-Linux.

ראו [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* הוספת תמיכה בפסיק סופי בתצורת JSON
* הוספת הפניה אוטומטית בסיסית ל-Android **1**
* הוספת מנגנון לזיהוי BitTorrent **2**

**1**:

התכונה מאפשרת להשתמש ב-Inbound מסוג redirect בלקוח sing-box ל-Android ומגדירה אוטומטית הפניה של חיבורי TCP ב-IPv4 באמצעות su.

אולי זה יקל על התסמינים של חלק מהאנשים עם OCD שסבורים ששימוש ב-redirect חוסך חשמל ביעילות בהשוואה לפרוקסי ה-HTTP של המערכת.

ראו [Redirect](/configuration/inbound/redirect/).

**2**:

ראו [זיהוי פרוטוקול](/configuration/route/sniff/).

### 1.9.0

* תיקונים ושיפורים

שינויים חשובים מאז 1.8:

* עדכון ההתנהגות של `domain_suffix` **1**
* עדכון הפורמט של `process_path` ב-Windows **2**
* הוספת פריטים לסינון כתובות בכללי DNS **3**
* הוספת תמיכה באפשרויות ה-DNS של `client-subnet` **4**
* הוספת תמיכה בשמירת תשובות DNS שנדחו במטמון **5**
* הוספת האפשרויות `bypass_domain` ו-`search_domain` לפרוקסי ה-HTTP של הפלטפורמה **6**
* השלמת הפריט החסר `rule_set_ipcidr_match_source` בכללי DNS **7**
* טיפול באירועים של ניהול צריכת החשמל ב-Windows
* השבתת המטמון תמיד בתעבורת DNS מסוג fake-ip כאשר `dns.independent_cache` מושבת
* שיפור אופן הקיטוע של תשובות DNS
* עדכון פרוטוקול Hysteria
* עדכון quic-go לגרסה v0.43.1
* עדכון gVisor לגרסה 20240422.0
* צמצום ההשפעה של מתקפות TunnelVision **8**

**1**:

ראו [הגירה](/migration/#עדכון-התנהגות-domain_suffix-domain_suffix-behavior-update).

**2**:

ראו [הגירה](/migration/#עדכון-הפורמט-של-process_path-ב-windows-process_path-format-update-on-windows).

**3**:

תכונת ה-DNS החדשה מאפשרת לעקוף את הפרוקסי ביתר דיוק עבור אתרים סיניים באמצעות **דליפות DNS**. בשימוש בשיטה זו אין להשתמש ב-DNS מקומי לא מוצפן.

ראו [שדות סינון הכתובות הישנים](/configuration/dns/rule#שדות-סינון-כתובות-מדור-קודם-legacy-address-filter-fields).

[דוגמת הלקוח](/manual/proxy/client#עקיפת-תעבורה-עבור-משתמשים-בסין-traffic-bypass-usage-for-chinese-users) עודכנה.

**4**:

ראו [DNS](/configuration/dns), [שרת DNS](/configuration/dns/server) ו[כללי DNS](/configuration/dns/rule).

מאחר שבזכות התכונה הזו בקשות DNS כבר אינן דולפות בתרחיש שתואר ב-`alpha.1`, עודכנה [דוגמת הלקוח](/manual/proxy/client#עקיפת-תעבורה-עבור-משתמשים-בסין-traffic-bypass-usage-for-chinese-users).

**5**:

התכונה החדשה מאפשרת לשמור במטמון את תוצאות הבדיקה של [שדות סינון הכתובות הישנים](/configuration/dns/rule/#שדות-סינון-כתובות-מדור-קודם-legacy-address-filter-fields) עד שתוקפן פג.

**6**:

ראו Inbound מסוג [TUN](/configuration/inbound/tun).

**7**:

ראו [כלל DNS](/configuration/dns/rule/).

**8**:

ראו [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* תיקונים ושיפורים

#### 1.9.0-rc.20

* מתן עדיפות ל-`*_route_address` בניתוב האוטומטי ב-Linux
* תיקון `*_route_address` בניתוב האוטומטי ב-Darwin

#### 1.8.14

* תיקון שגיאת panic ב-Hysteria2
* תיקונים ושיפורים

#### 1.9.0-rc.18

* הוספת תמיכה בקידומת מותאמת אישית באפשרויות רשת המשנה של הלקוח ב-EDNS0
* תיקון קריסה ב-Hysteria2
* תיקון בעיה שגרמה לשיבוש הנתונים של `store_rdrc`
* עדכון quic-go לגרסה v0.43.1
* תיקונים ושיפורים

#### 1.9.0-rc.16

* צמצום ההשפעה של מתקפות TunnelVision **1**
* תיקונים ושיפורים

**1**:

ראו [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* תיקונים ושיפורים

#### 1.8.13

* תיקון המיפוי של fake-ip
* תיקונים ושיפורים

#### 1.9.0-rc.14

* תיקונים ושיפורים

#### 1.9.0-rc.13

* עדכון פרוטוקול Hysteria
* עדכון quic-go לגרסה v0.43.0
* עדכון gVisor לגרסה 20240422.0
* תיקונים ושיפורים

#### 1.8.12

* כעת יש לנו מאגרי APT ו-DNF רשמיים **1**
* תיקון ערך ה-MTU של מנות בפרוטוקולים מבוססי QUIC
* תיקונים ושיפורים

**1**:

המאגרים כוללים גרסאות יציבות וגרסאות בטא. ראו <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* תיקונים ושיפורים

#### 1.8.11

* תיקונים ושיפורים

#### 1.8.10

* תיקונים ושיפורים

#### 1.9.0-beta.17

* עדכון `quic-go` לגרסה v0.42.0
* תיקונים ושיפורים

#### 1.9.0-beta.16

* תיקונים ושיפורים

_Apple חסמה זמנית את ההפצה שלנו דרך TestFlight (ייתכן שהסיבה היא ריבוי גרסאות בטא). כרגע לא ניתן להצטרף לבדיקות, להתקין את גרסת הבטא של אפליקציית sing-box או לעדכן אותה. אנא המתינו בסבלנות לסיום הטיפול._

#### 1.9.0-beta.14

* עדכון gVisor לגרסה 20240212.0-65-g71212d503
* תיקונים ושיפורים

#### 1.8.9

* תיקונים ושיפורים

#### 1.8.8

* תיקונים ושיפורים

#### 1.9.0-beta.7

* תיקונים ושיפורים

#### 1.9.0-beta.6

* תיקון פריטי סינון הכתובות בכללי DNS **1**
* תיקון בעיה שבה ה-Outbound מסוג DNS החזיר נתונים שגויים
* תיקונים ושיפורים

**1**:

תוקנה בעיה שבנסיבות מסוימות גרמה לדחייה שגויה של כלל DNS לסינון כתובות. אם הפעלתם את `store_rdrc` לשמירת התוצאות, מומלץ לשקול לנקות את קובץ המטמון.

#### 1.8.7

* תיקונים ושיפורים

#### 1.9.0-alpha.15

* תיקונים ושיפורים

#### 1.9.0-alpha.14

* שיפור אופן הקיטוע של תשובות DNS
* תיקונים ושיפורים

#### 1.9.0-alpha.13

* תיקונים ושיפורים

#### 1.8.6

* תיקונים ושיפורים

#### 1.9.0-alpha.12

* טיפול באירועים של ניהול צריכת החשמל ב-Windows
* השבתת המטמון תמיד בתעבורת DNS מסוג fake-ip כאשר `dns.independent_cache` מושבת
* תיקונים ושיפורים

#### 1.9.0-alpha.11

* השלמת הפריט החסר `rule_set_ipcidr_match_source` בכללי DNS **1**
* תיקונים ושיפורים

**1**:

ראו [כלל DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* הוספת האפשרויות `bypass_domain` ו-`search_domain` לפרוקסי ה-HTTP של הפלטפורמה **1**
* תיקונים ושיפורים

**1**:

ראו Inbound מסוג [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* הוספת תמיכה בשמירת תשובות DNS שנדחו במטמון **1**
* תיקונים ושיפורים

**1**:

התכונה החדשה מאפשרת לשמור במטמון את תוצאות הבדיקה של [שדות סינון הכתובות הישנים](/configuration/dns/rule/#שדות-סינון-כתובות-מדור-קודם-legacy-address-filter-fields) עד שתוקפן פג.

#### 1.9.0-alpha.7

* עדכון gVisor לגרסה 20240206.0
* תיקונים ושיפורים

#### 1.9.0-alpha.6

* תיקונים ושיפורים

#### 1.9.0-alpha.3

* עדכון `quic-go` לגרסה v0.41.0
* תיקונים ושיפורים

#### 1.9.0-alpha.2

* הוספת תמיכה באפשרויות ה-DNS של `client-subnet` **1**
* תיקונים ושיפורים

**1**:

ראו [DNS](/configuration/dns), [שרת DNS](/configuration/dns/server) ו[כללי DNS](/configuration/dns/rule).

מאחר שבזכות התכונה הזו בקשות DNS כבר אינן דולפות בתרחיש שתואר ב-`alpha.1`, עודכנה [דוגמת הלקוח](/manual/proxy/client#עקיפת-תעבורה-עבור-משתמשים-בסין-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* עדכון ההתנהגות של `domain_suffix` **1**
* עדכון הפורמט של `process_path` ב-Windows **2**
* הוספת פריטים לסינון כתובות בכללי DNS **3**

**1**:

ראו [הגירה](/migration/#עדכון-התנהגות-domain_suffix-domain_suffix-behavior-update).

**2**:

ראו [הגירה](/migration/#עדכון-הפורמט-של-process_path-ב-windows-process_path-format-update-on-windows).

**3**:

תכונת ה-DNS החדשה מאפשרת לעקוף את הפרוקסי ביתר דיוק עבור אתרים סיניים באמצעות **דליפות DNS**. בשימוש בשיטה זו אין להשתמש ב-DNS מקומי לא מוצפן.

ראו [שדות סינון הכתובות הישנים](/configuration/dns/rule#שדות-סינון-כתובות-מדור-קודם-legacy-address-filter-fields).

[דוגמת הלקוח](/manual/proxy/client#עקיפת-תעבורה-עבור-משתמשים-בסין-traffic-bypass-usage-for-chinese-users) עודכנה.

#### 1.8.5

* תיקונים ושיפורים

#### 1.8.4

* תיקונים ושיפורים

#### 1.8.2

* תיקונים ושיפורים

#### 1.8.1

* תיקונים ושיפורים

### 1.8.0

* תיקונים ושיפורים

שינויים חשובים מאז 1.7:

* העברת הגדרות קובץ המטמון מ-Clash API לאפשרויות נפרדות **1**
* הוספת [ערכות כללים](/configuration/rule-set/) **2**
* הוספת הפקודות `sing-box geoip`, `sing-box geosite` ו-`sing-box rule-set` **3**
* אפשרות לקנן כללים לוגיים **4**
* הפיכת `source_ip_is_private` ו-`ip_is_private` לכללים עצמאיים **5**
* הוספת הקשר להודעות שגיאה בפענוח JSON **6**
* דחיית שאילתות fake-ip פנימיות **7**
* הוספת תמיכה ב-GSO ל-TUN ולממשק המערכת של WireGuard **8**
* הוספת `idle_timeout` ל-Outbound מסוג URLTest **9**
* הוספת מנגנון בסיסי לזיהוי חיבורי loopback
* ייעול צריכת הזיכרון של חיבורים לא פעילים
* עדכון uTLS לגרסה 1.5.4 **10**
* עדכון תלויות **11**

**1**:

ראו [קובץ מטמון](/configuration/experimental/cache-file/) ו[הגירה](/migration/#הגירה-של-קובץ-המטמון-מ-clash-api-לאפשרויות-עצמאיות-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

ערכת כללים היא אוסף עצמאי של כללים שניתן להדר לפורמט בינרי לשיפור הביצועים. בהשוואה למשאבי GeoIP ו-Geosite הישנים, היא יכולה לכלול סוגים רבים יותר של כללים, נטענת מהר יותר, צורכת פחות זיכרון ויכולה להתעדכן אוטומטית.

ראו [ניתוב#rule_set](/configuration/route/#rule_set), [כלל ניתוב](/configuration/route/rule/), [כלל DNS](/configuration/dns/rule/), [ערכת כללים](/configuration/rule-set/), [פורמט מקור](/configuration/rule-set/source-format/) ו[כלל Headless](/configuration/rule-set/headless-rule/).

להנחיות להעברת משאבי GEO ראו [הגירה של GeoIP לערכות כללים](/migration/#הגירה-של-geoip-לערכות-כללים-migrate-geoip-to-rule-sets) ו[הגירה של Geosite לערכות כללים](/migration/#הגירה-של-geosite-לערכות-כללים-migrate-geosite-to-rule-sets).

**3**:

הפקודות החדשות מאפשרות לנהל משאבי GeoIP, Geosite וערכות כללים ומסייעות בהעברת משאבי GEO לערכות כללים.

**4**:

כעת ניתן לקנן כללים לוגיים בתוך כללים לוגיים אחרים בכללי ניתוב, בכללי DNS ובכלל ה-Headless החדש.

**5**:

המדינה `private` מעולם לא הייתה קיימת ב-GeoIP ולמעשה מומשה בתוך V2Ray. בעקבות הוצאת GeoIP משימוש הפכנו את הכלל הזה לעצמאי. ראו [הגירה](/migration/#הגירה-של-geoip-לערכות-כללים-migrate-geoip-to-rule-sets).

**6**:

שגיאות בניתוח JSON יכללו מעתה את הנתיב למפתח הנוכחי. השינוי חל רק בהידור עם Go 1.21 ומעלה.

**7**:

כל שאילתות ה-DNS הפנימיות מדלגות כעת על כללי DNS שבהם `server` הוא מסוג `fakeip`, ושרת ה-DNS המוגדר כברירת מחדל אינו יכול עוד להיות מסוג `fakeip`.

השינוי נועד להפסיק שימוש שגוי ובדרך כלל אינו מחייב כל פעולה.

**8**:

ראו Inbound מסוג [TUN](/configuration/inbound/tun/) ו-Outbound מסוג [WireGuard](/configuration/outbound/wireguard/).

**9**:

כאשר URLTest אינו פעיל במשך פרק זמן מסוים, בדיקות ההשהיה המתוזמנות מושהות.

**10**:

נוספו כמה [טביעות אצבע](/configuration/shared/tls#utls) חדשות. בנוסף, החל מגרסה זו נדרשת עבור uTLS גרסת Go 1.20 לפחות.

**11**:

עדכון `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ו-`wireguard-go` לגרסאות העדכניות ביותר, `quic-go` לגרסה `0.40.1` ו-`gvisor` לגרסה `20231204.0`

#### 1.8.0-rc.11

* תיקונים ושיפורים

#### 1.7.8

* תיקונים ושיפורים

#### 1.8.0-rc.10

* תיקונים ושיפורים

#### 1.7.7

* תיקון אופן האימות של `path` בתעבורת V2Ray **1**
* תיקונים ושיפורים

**1**:

ראו [תעבורת V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* תיקונים ושיפורים

#### 1.8.0-rc.3

* תיקון אופן האימות של `path` בתעבורת V2Ray **1**
* תיקונים ושיפורים

**1**:

ראו [תעבורת V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* תיקונים ושיפורים

#### 1.8.0-rc.1

* תיקונים ושיפורים

#### 1.8.0-beta.9

* הוספת מנגנון בסיסי לזיהוי חיבורי loopback
* תיקונים ושיפורים

#### 1.7.5

* תיקונים ושיפורים

#### 1.8.0-alpha.17

* הוספת תמיכה ב-GSO ל-TUN ולממשק המערכת של WireGuard **1**
* עדכון uTLS לגרסה 1.5.4 **2**
* עדכון תלויות **3**
* תיקונים ושיפורים

**1**:

ראו Inbound מסוג [TUN](/configuration/inbound/tun/) ו-Outbound מסוג [WireGuard](/configuration/outbound/wireguard/).

**2**:

נוספו כמה [טביעות אצבע](/configuration/shared/tls#utls) חדשות. בנוסף, החל מגרסה זו נדרשת עבור uTLS גרסת Go 1.20 לפחות.

**3**:

עדכון `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ו-`wireguard-go` לגרסאות העדכניות ביותר ו-`gvisor` לגרסה `20231204.0`

ייתכן שמשהו יפסיק לעבוד. בהצלחה!

#### 1.7.4

* תיקונים ושיפורים

_עקב ההמתנה הממושכת החלטנו לפרסם גרסה זו בלי להמשיך להמתין לאישור ה-App Store של Apple, ולכן העדכונים לפלטפורמות Apple יתעכבו._

#### 1.8.0-alpha.16

* תיקונים ושיפורים

#### 1.8.0-alpha.15

* כמה שינויים שעשו קצת בלגן **1**
* תיקונים ושיפורים

**1**:

השינוי נועד לייעל את צריכת הזיכרון של חיבורים לא פעילים ועשוי להשפיע על הפרוטוקולים הבאים:

| פרוטוקול | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| שרת פרוקסי HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| ריבוב | ✗ | ✓ |
| TLS רגיל (Trojan/VLESS ללא פרוטוקולי משנה נוספים) | ✓ | /                |
| פרוטוקולים אחרים | ✗ | ✗ |

עם זאת, ייתכן שכל מה שעבד עד כה יפסיק לעבוד. נשמח לקבל דיווחים על כל בעיה שתיתקלו בה בגרסה זו.

#### 1.8.0-alpha.13

* תיקונים ושיפורים

#### 1.8.0-alpha.10

* הוספת `idle_timeout` ל-Outbound מסוג URLTest **1**
* תיקונים ושיפורים

**1**:

כאשר URLTest אינו פעיל במשך פרק זמן מסוים, בדיקות ההשהיה המתוזמנות מושהות.

#### 1.7.2

* תיקונים ושיפורים

#### 1.8.0-alpha.8

* הוספת הקשר להודעות שגיאה בפענוח JSON **1**
* דחיית שאילתות fake-ip פנימיות **2**
* תיקונים ושיפורים

**1**:

שגיאות בניתוח JSON יכללו מעתה את הנתיב למפתח הנוכחי. השינוי חל רק בהידור עם Go 1.21 ומעלה.

**2**:

כל שאילתות ה-DNS הפנימיות מדלגות כעת על כללי DNS שבהם `server` הוא מסוג `fakeip`, ושרת ה-DNS המוגדר כברירת מחדל אינו יכול עוד להיות מסוג `fakeip`.

השינוי נועד להפסיק שימוש שגוי ובדרך כלל אינו מחייב כל פעולה.

#### 1.8.0-alpha.7

* תיקונים ושיפורים

#### 1.7.1

* תיקונים ושיפורים

#### 1.8.0-alpha.6

* תיקון לוגיקת ההתאמה של ערכות כללים **1**
* תיקונים ושיפורים

**1**:

מבחינה לוגית, אפשר כעת לראות את הכללים בפריט `rule_set` כאילו מוזגו לתוך הכלל שמשתמש בערכות הכללים, במקום להחיל עליהם תמיד את הפעולה הלוגית AND.

#### 1.8.0-alpha.5

* אתחול ערכות כללים במקביל
* הפיכת `source_ip_is_private` ו-`ip_is_private` לכללים עצמאיים **1**

**1**:

המדינה `private` מעולם לא הייתה קיימת ב-GeoIP ולמעשה מומשה בתוך V2Ray. בעקבות הוצאת GeoIP משימוש הפכנו את הכלל הזה לעצמאי. ראו [הגירה](/migration/#הגירה-של-geoip-לערכות-כללים-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* העברת הגדרות קובץ המטמון מ-Clash API לאפשרויות נפרדות **1**
* הוספת [ערכות כללים](/configuration/rule-set/) **2**
* הוספת הפקודות `sing-box geoip`, `sing-box geosite` ו-`sing-box rule-set` **3**
* אפשרות לקנן כללים לוגיים **4**

**1**:

ראו [קובץ מטמון](/configuration/experimental/cache-file/) ו[הגירה](/migration/#הגירה-של-קובץ-המטמון-מ-clash-api-לאפשרויות-עצמאיות-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

ערכת כללים היא אוסף עצמאי של כללים שניתן להדר לפורמט בינרי לשיפור הביצועים. בהשוואה למשאבי GeoIP ו-Geosite הישנים, היא יכולה לכלול סוגים רבים יותר של כללים, נטענת מהר יותר, צורכת פחות זיכרון ויכולה להתעדכן אוטומטית.

ראו [ניתוב#rule_set](/configuration/route/#rule_set), [כלל ניתוב](/configuration/route/rule/), [כלל DNS](/configuration/dns/rule/), [ערכת כללים](/configuration/rule-set/), [פורמט מקור](/configuration/rule-set/source-format/) ו[כלל Headless](/configuration/rule-set/headless-rule/).

להנחיות להעברת משאבי GEO ראו [הגירה של GeoIP לערכות כללים](/migration/#הגירה-של-geoip-לערכות-כללים-migrate-geoip-to-rule-sets) ו[הגירה של Geosite לערכות כללים](/migration/#הגירה-של-geosite-לערכות-כללים-migrate-geosite-to-rule-sets).

**3**:

הפקודות החדשות מאפשרות לנהל משאבי GeoIP, Geosite וערכות כללים ומסייעות בהעברת משאבי GEO לערכות כללים.

**4**:

כעת ניתן לקנן כללים לוגיים בתוך כללים לוגיים אחרים בכללי ניתוב, בכללי DNS ובכלל ה-Headless החדש.

### 1.7.0

* תיקונים ושיפורים

שינויים חשובים מאז 1.6:

* הוספת [תמיכה בהחרגת נתיבים](/configuration/inbound/tun/) ל-Inbound מסוג TUN
* הוספת `udp_disable_domain_unmapping` בתור [אפשרות האזנה של Inbound](/configuration/shared/listen/) **1**
* הוספת תמיכה ב[תעבורת HTTPUpgrade של V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* העברת שרתי הריבוב ו-UoT ל-Inbound **3**
* הוספת תמיכה ב-TCP Brutal לריבוב **4**
* הוספת הכללים `wifi_ssid` ו-`wifi_bssid` לניתוב ול-DNS **5**
* עדכון quic-go לגרסה v0.40.0
* עדכון gVisor לגרסה 20231113.0

**1**:

אם האפשרות מופעלת, בתשובה לבקשות פרוקסי UDP המיועדות לדומיין תישלח הכתובת המקורית של המנה במקום הדומיין הממופה.

אפשרות זו נועדה לשמור על תאימות ללקוחות שאינם תומכים בקבלת מנות UDP עם כתובות דומיין, כגון Surge.

**2**:

נוסף ב-V2Ray 5.10.0.

מנגנון התעבורה החדש HTTPUpgrade מציע ביצועים טובים יותר מ-WebSocket ומתאים יותר לניצול לרעה של רשתות CDN.

**3**:

החל מגרסה 1.7.0, התמיכה בריבוב אינה מופעלת עוד כברירת מחדל ויש להפעיל אותה במפורש באפשרויות ה-Inbound.

**4**

מימוש אלגוריתם בקרת הגודש Brutal של Hysteria ב-TCP. יש להתקין מודול ליבה בשרת ה-Linux. לפרטים ראו [TCP Brutal](/configuration/shared/tcp-brutal/).

**5**:

התמיכה זמינה רק בלקוחות הגרפיים ל-Android ולפלטפורמות Apple.

#### 1.7.0-rc.3

* תיקונים ושיפורים

#### 1.6.7

* macOS: הוספת כפתור להסרת הרחבת המערכת בלקוח הגרפי העצמאי
* תיקון בעיה שבה היה חסר הקשר המשתמש בחיבורי UDP ב-Inbounds מסוג TUIC ו-Hysteria2
* תיקונים ושיפורים

#### 1.7.0-rc.2

* תיקון בעיה שבה היה חסר הקשר המשתמש בחיבורי UDP ב-Inbounds מסוג TUIC ו-Hysteria2
* macOS: הוספת כפתור להסרת הרחבת המערכת בלקוח הגרפי העצמאי

#### 1.6.6

* תיקונים ושיפורים

#### 1.7.0-rc.1

* תיקונים ושיפורים

#### 1.7.0-beta.5

* עדכון gVisor לגרסה 20231113.0
* תיקונים ושיפורים

#### 1.7.0-beta.4

* הוספת הכללים `wifi_ssid` ו-`wifi_bssid` לניתוב ול-DNS **1**
* תיקונים ושיפורים

**1**:

התמיכה זמינה רק בלקוחות הגרפיים ל-Android ולפלטפורמות Apple.

#### 1.7.0-beta.3

* תיקון איפוס שגוי של TTL שערכו אפס
* תיקונים ושיפורים

#### 1.6.5

* תיקון קריסה בעת כשל באימות ב-Inbound מסוג TUIC
* תיקונים ושיפורים

#### 1.7.0-beta.2

* תיקון קריסה בעת כשל באימות ב-Inbound מסוג TUIC
* עדכון quic-go לגרסה v0.40.0
* תיקונים ושיפורים

#### 1.6.4

* תיקונים ושיפורים

#### 1.7.0-beta.1

* תיקונים ושיפורים

#### 1.6.3

* iOS/Android: תיקון העדכון האוטומטי של פרופילים
* תיקונים ושיפורים

#### 1.7.0-alpha.11

* iOS/Android: תיקון העדכון האוטומטי של פרופילים
* תיקונים ושיפורים

#### 1.7.0-alpha.10

* תיקון בעיה שמנעה מ-tcp-brutal לעבוד עם TLS
* תיקון בעיה שמנעה את סגירת הלקוח ל-Android במקרים מסוימים
* תיקונים ושיפורים

#### 1.6.2

* תיקונים ושיפורים

#### 1.6.1

* [הלקוח שלנו ל-Android](/clients/android/) זמין כעת בחנות Google Play ▶️
* תיקונים ושיפורים

#### 1.7.0-alpha.6

* תיקונים ושיפורים

#### 1.7.0-alpha.4

* העברת שרתי הריבוב ו-UoT ל-Inbound **1**
* הוספת תמיכה ב-TCP Brutal לריבוב **2**

**1**:

החל מגרסה 1.7.0, התמיכה בריבוב אינה מופעלת עוד כברירת מחדל ויש להפעיל אותה במפורש באפשרויות ה-Inbound.

**2**

מימוש אלגוריתם בקרת הגודש Brutal של Hysteria ב-TCP. יש להתקין מודול ליבה בשרת ה-Linux. לפרטים ראו [TCP Brutal](/configuration/shared/tcp-brutal/).

#### 1.7.0-alpha.3

* הוספת תמיכה ב[תעבורת HTTPUpgrade של V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* תיקונים ושיפורים

**1**:

נוסף ב-V2Ray 5.10.0.

מנגנון התעבורה החדש HTTPUpgrade מציע ביצועים טובים יותר מ-WebSocket ומתאים יותר לניצול לרעה של רשתות CDN.

### 1.6.0

* תיקונים ושיפורים

שינויים חשובים מאז 1.5:

* [הלקוח שלנו ל-Apple tvOS](/clients/apple/) זמין כעת ב-App Store 🍎
* עדכון בקרת הגודש BBR ב-TUIC וב-Hysteria2 **1**
* עדכון בקרת הגודש Brutal ב-Hysteria2
* הוספת האפשרות `brutal_debug` ל-Hysteria2
* עדכון פרוטוקול Hysteria הישן **2**
* הוספת פקודה ליצירת זוג מפתחות ותעודת TLS בחתימה עצמית
* הסרת [תכונות שהוצאו משימוש](/deprecated/) בהתאם ללוח הזמנים המוסכם

**1**:

אף אחד מהמימושים הקיימים של בקרת הגודש BBR ב-Go לא עבר סקירת קוד או בדיקות יחידה. עדכון זה נועד לטפל בליקויים בשליחה מרובה במימוש הישן ועלול לגרום לבעיות חדשות.

**2**

בעקבות דיונים עם המפתח המקורי עודכנו הפרמטרים של בקרת הגודש Brutal ושל פרוטוקול QUIC בפרוטוקול הישן (Hysteria 1) כך שיתאימו לאלו של Hysteria 2

#### 1.7.0-alpha.2

* תיקון באגים שנוספו בגרסה 1.7.0-alpha.1

#### 1.7.0-alpha.1

* הוספת [תמיכה בהחרגת נתיבים](/configuration/inbound/tun/) ל-Inbound מסוג TUN
* הוספת `udp_disable_domain_unmapping` בתור [אפשרות האזנה של Inbound](/configuration/shared/listen/) **1**
* תיקונים ושיפורים

**1**:

אם האפשרות מופעלת, בתשובה לבקשות פרוקסי UDP המיועדות לדומיין תישלח הכתובת המקורית של המנה במקום הדומיין הממופה.

אפשרות זו נועדה לשמור על תאימות ללקוחות שאינם תומכים בקבלת מנות UDP עם כתובות דומיין, כגון Surge.

#### 1.5.5

* תיקון `auto_route` עבור IPv6 ב-Linux **1**
* הוספת גרסאות המותאמות למערכות Windows ו-macOS ישנות **2**
* תיקונים ושיפורים

**1**:

כאשר `auto_route` מופעל ו-`strict_route` מושבת, ניתן כעת לגשת למכשיר מכתובות IPv6 חיצוניות.

**2**:

הגרסאות נבנו באמצעות Go 1.20, הגרסה האחרונה שפועלת ב-Windows 7, ב-Windows 8, ב-Windows Server 2008 וב-Windows Server 2012 וכן ב-macOS 10.13 High Sierra וב-macOS 10.14 Mojave.

#### 1.6.0-rc.4

* תיקונים ושיפורים

#### 1.6.0-rc.1

* הוספת גרסאות המותאמות למערכות Windows ו-macOS ישנות **1**
* תיקונים ושיפורים

**1**:

הגרסאות נבנו באמצעות Go 1.20, הגרסה האחרונה שפועלת ב-Windows 7, ב-Windows 8, ב-Windows Server 2008 וב-Windows Server 2012 וכן ב-macOS 10.13 High Sierra וב-macOS 10.14 Mojave.

#### 1.6.0-beta.4

* תיקון `auto_route` עבור IPv6 ב-Linux **1**
* תיקונים ושיפורים

**1**:

כאשר `auto_route` מופעל ו-`strict_route` מושבת, ניתן כעת לגשת למכשיר מכתובות IPv6 חיצוניות.

#### 1.5.4

* תיקון קריסה של מטמון Clash במכשירי arm32
* תיקונים ושיפורים

#### 1.6.0-beta.3

* עדכון פרוטוקול Hysteria הישן **1**
* תיקונים ושיפורים

**1**

בעקבות דיונים עם המפתח המקורי עודכנו הפרמטרים של בקרת הגודש Brutal ושל פרוטוקול QUIC בפרוטוקול הישן (Hysteria 1) כך שיתאימו לאלו של Hysteria 2

#### 1.6.0-beta.2

* הוספת פקודה ליצירת זוג מפתחות ותעודת TLS בחתימה עצמית
* עדכון בקרת הגודש Brutal ב-Hysteria2
* תיקון קריסה של מטמון Clash במכשירי arm32
* עדכון golang.org/x/net לגרסה v0.17.0
* תיקונים ושיפורים

#### 1.6.0-beta.3

* עדכון פרוטוקול Hysteria הישן **1**
* תיקונים ושיפורים

**1**

בעקבות דיונים עם המפתח המקורי עודכנו הפרמטרים של בקרת הגודש Brutal ושל פרוטוקול QUIC בפרוטוקול הישן (Hysteria 1) כך שיתאימו לאלו של Hysteria 2

#### 1.6.0-beta.2

* הוספת פקודה ליצירת זוג מפתחות ותעודת TLS בחתימה עצמית
* עדכון בקרת הגודש Brutal ב-Hysteria2
* תיקון קריסה של מטמון Clash במכשירי arm32
* עדכון golang.org/x/net לגרסה v0.17.0
* תיקונים ושיפורים

#### 1.5.3

* תיקון התאימות ל-Android 14
* תיקונים ושיפורים

#### 1.6.0-beta.1

* תיקונים ושיפורים

#### 1.6.0-alpha.5

* תיקון התאימות ל-Android 14
* עדכון בקרת הגודש BBR ב-TUIC וב-Hysteria2 **1**
* תיקונים ושיפורים

**1**:

אף אחד מהמימושים הקיימים של בקרת הגודש BBR ב-Go לא עבר סקירת קוד או בדיקות יחידה. עדכון זה נועד לתקן דליפת זיכרון במימוש החדש שנוסף בגרסה 1.6.0-alpha.1 ועלול לגרום לבעיות חדשות.

#### 1.6.0-alpha.4

* הוספת האפשרות `brutal_debug` ל-Hysteria2
* תיקונים ושיפורים

#### 1.5.2

* [הלקוח שלנו ל-Apple tvOS](/clients/apple/) זמין כעת ב-App Store 🍎
* תיקונים ושיפורים

#### 1.6.0-alpha.3

* תיקונים ושיפורים

#### 1.6.0-alpha.2

* תיקונים ושיפורים

#### 1.5.1

* תיקונים ושיפורים

#### 1.6.0-alpha.1

* עדכון בקרת הגודש BBR ב-TUIC וב-Hysteria2 **1**
* עדכון quic-go לגרסה v0.39.0
* עדכון gVisor לגרסה 20230814.0
* הסרת [תכונות שהוצאו משימוש](/deprecated/) בהתאם ללוח הזמנים המוסכם
* תיקונים ושיפורים

**1**:

אף אחד מהמימושים הקיימים של בקרת הגודש BBR ב-Go לא עבר סקירת קוד או בדיקות יחידה. עדכון זה נועד לטפל בליקויים בשליחה מרובה במימוש הישן ועלול לגרום לבעיות חדשות.

### 1.5.0

* תיקונים ושיפורים

שינויים חשובים מאז 1.4:

* הוספת תמיכה ב[שרת ECH](/configuration/shared/tls/) ל-TLS
* שיפור תצורת הלקוח של TLS ECH
* הוספת מחולל זוגות מפתחות ל-TLS ECH **1**
* הוספת תמיכה ב-TLS ECH לפרוטוקולים מבוססי QUIC **2**
* הוספת תמיכה ב-KDE לאפשרות `set_system_proxy` ב-Inbound מסוג HTTP
* הוספת תמיכה בפרוטוקול Hysteria2 **3**
* הוספת האפשרות `interrupt_exist_connections` לרכיבי Outbound מסוג `Selector` ו-`URLTest` **4**
* הוספת תמיכה באתגר DNS01 להנפקת תעודות TLS באמצעות ACME **5**
* הוספת הפקודה `merge` **6**
* סימון [תכונות שהוצאו משימוש](/deprecated/)

**1**:

פקודה: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

התמיכה זמינה בכל רכיבי ה-Inbound וה-Outbound, לרבות `Naiveproxy`, `Hysteria[/2]`, `TUIC` ו-`V2ray QUIC transport`.

**3**:

ראו [Inbound מסוג Hysteria2](/configuration/inbound/hysteria2/) ו-[Outbound מסוג Hysteria2](/configuration/outbound/hysteria2/)

לתיאור הפרוטוקול ראו [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

ניתוק חיבורים קיימים בעת שינוי ה-Outbound שנבחר.

הגדרה זו משפיעה על חיבורים נכנסים בלבד. חיבורים פנימיים תמיד ינותקו.

**5**:

התמיכה זמינה רק עבור `Alibaba Cloud DNS` ו-`Cloudflare`. ראו [שדות ACME](/configuration/shared/tls#שדות-acme-acme-fields) ו[שדות אתגר DNS01](/configuration/shared/dns01_challenge/).

**6**:

פקודה זו גם קוראת משאבים שהנתיבים שלהם מופיעים בקובץ התצורה ומחליפה את ההפניות אליהם בתוכן המוטמע בתצורה, למשל תעודות TLS או מפתחות SSH פרטיים.

#### 1.5.0-rc.6

* תיקונים ושיפורים

#### 1.4.6

* תיקונים ושיפורים

#### 1.5.0-rc.5

* תיקון חולשת אבטחה עקב אימות לקוי ב-Inbound מסוג SOCKS5
* תיקונים ושיפורים

**הודעת אבטחה**

עדכון זה מתקן חולשת אבטחה עקב אימות לקוי ב-Inbound מסוג SOCKS של sing-box. החולשה מאפשרת לתוקף לשלוח בקשות שתוכננו במיוחד לעקיפת אימות המשתמשים. לכל מי שחושף שרתי SOCKS עם אימות משתמשים בסביבה שאינה מאובטחת מומלץ לעדכן מיד.

#### 1.4.5

* תיקון חולשת אבטחה עקב אימות לקוי ב-Inbound מסוג SOCKS5
* תיקונים ושיפורים

**הודעת אבטחה**

עדכון זה מתקן חולשת אבטחה עקב אימות לקוי ב-Inbound מסוג SOCKS של sing-box. החולשה מאפשרת לתוקף לשלוח בקשות שתוכננו במיוחד לעקיפת אימות המשתמשים. לכל מי שחושף שרתי SOCKS עם אימות משתמשים בסביבה שאינה מאובטחת מומלץ לעדכן מיד.

#### 1.5.0-rc.3

* תיקונים ושיפורים

#### 1.5.0-beta.12

* הוספת הפקודה `merge` **1**
* תיקונים ושיפורים

**1**:

פקודה זו גם קוראת משאבים שהנתיבים שלהם מופיעים בקובץ התצורה ומחליפה את ההפניות אליהם בתוכן המוטמע בתצורה, למשל תעודות TLS או מפתחות SSH פרטיים.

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

* הוספת תמיכה באתגר DNS01 להנפקת תעודות TLS באמצעות ACME **1**
* תיקונים ושיפורים

**1**:

התמיכה זמינה רק עבור `Alibaba Cloud DNS` ו-`Cloudflare`. ראו [שדות ACME](/configuration/shared/tls#שדות-acme-acme-fields) ו[שדות אתגר DNS01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* הוספת האפשרות `interrupt_exist_connections` לרכיבי Outbound מסוג `Selector` ו-`URLTest` **1**
* תיקונים ושיפורים

**1**:

ניתוק חיבורים קיימים בעת שינוי ה-Outbound שנבחר.

הגדרה זו משפיעה על חיבורים נכנסים בלבד. חיבורים פנימיים תמיד ינותקו.

#### 1.4.3

* תיקונים ושיפורים

#### 1.5.0-beta.8

* תיקונים ושיפורים

#### 1.4.2

* תיקונים ושיפורים

#### 1.5.0-beta.6

* תיקון בעיות תאימות לשרת וללקוח הרשמיים של Hysteria2
* תיקונים ושיפורים
* סימון [תכונות שהוצאו משימוש](/deprecated/)

#### 1.5.0-beta.3

* תיקונים ושיפורים
* עדכון התיעוד של Hysteria2 **1**

**1**:

נוספו הערות בנוגע לבעיות תאימות לשרת וללקוח הרשמיים של Hysteria2 בשימוש ב-`fastOpen=false` או כאשר ערך ה-MTU של UDP הוא 1200 ומעלה.

#### 1.5.0-beta.2

* הוספת תמיכה בפרוטוקול Hysteria2 **1**
* תיקונים ושיפורים

**1**:

ראו [Inbound מסוג Hysteria2](/configuration/inbound/hysteria2/) ו-[Outbound מסוג Hysteria2](/configuration/outbound/hysteria2/)

לתיאור הפרוטוקול ראו [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* הוספת תמיכה ב[שרת ECH](/configuration/shared/tls/) ל-TLS
* שיפור תצורת הלקוח של TLS ECH
* הוספת מחולל זוגות מפתחות ל-TLS ECH **1**
* הוספת תמיכה ב-TLS ECH לפרוטוקולים מבוססי QUIC **2**
* הוספת תמיכה ב-KDE לאפשרות `set_system_proxy` ב-Inbound מסוג HTTP

**1**:

פקודה: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

התמיכה זמינה בכל רכיבי ה-Inbound וה-Outbound, לרבות `Naiveproxy`, `Hysteria`, `TUIC` ו-`V2ray QUIC transport`.

#### 1.4.1

* תיקונים ושיפורים

### 1.4.0

* תיקון באגים ועדכון תלויות

שינויים חשובים מאז 1.3:

* הוספת תמיכה ב-TUIC **1**
* הוספת האפשרות `udp_over_stream` ללקוח TUIC **2**
* הוספת תמיכה ב-MultiPath TCP **3**
* הוספת האפשרויות `include_interface` ו-`exclude_interface` ל-Inbound מסוג TUN
* השהיית משימות מחזוריות כשאין חיבור לרשת או כשהמכשיר במצב סרק
* שיפור הלקוחות ל-Android ולפלטפורמות Apple

*1*:

ראו [Inbound מסוג TUIC](/configuration/inbound/tuic/) ו-[Outbound מסוג TUIC](/configuration/outbound/tuic/)

**2**:

זוהי התאמה של [פרוטוקול UDP מעל TCP](/configuration/shared/udp-over-tcp/) ל-TUIC, שנועדה לספק מצב להעברת UDP על גבי זרמי QUIC שאינו זמין ב-TUIC עצמו. מכיוון שמדובר בפרוטוקול הרחבה, יש להשתמש ב-sing-box או בתוכנה אחרת התואמת לפרוטוקול בצד השרת.

מצב זה אינו מועיל בשימוש רגיל בפרוקסי UDP ויש להחיל אותו רק על העברת תעבורת UDP רציפה (בעיקר זרמי QUIC).

*3*:

נדרש הידור של sing-box באמצעות Go 1.21.

#### 1.4.0-rc.3

* תיקונים ושיפורים

#### 1.4.0-rc.2

* תיקונים ושיפורים

#### 1.4.0-rc.1

* תיקון UDP ב-TUIC

#### 1.4.0-beta.6

* הוספת האפשרות `udp_over_stream` ללקוח TUIC **1**
* הוספת האפשרויות `include_interface` ו-`exclude_interface` ל-Inbound מסוג TUN
* תיקונים ושיפורים

**1**:

זוהי התאמה של [פרוטוקול UDP מעל TCP](/configuration/shared/udp-over-tcp/) ל-TUIC, שנועדה לספק מצב להעברת UDP על גבי זרמי QUIC שאינו זמין ב-TUIC עצמו. מכיוון שמדובר בפרוטוקול הרחבה, יש להשתמש ב-sing-box או בתוכנה אחרת התואמת לפרוטוקול בצד השרת.

מצב זה אינו מועיל בשימוש רגיל בפרוקסי UDP ויש להחיל אותו רק על העברת תעבורת UDP רציפה (בעיקר זרמי QUIC).

#### 1.4.0-beta.5

* תיקונים ושיפורים

#### 1.4.0-beta.4

* לקוחות גרפיים: שמירת מצב ההרחבה של קבוצות
* תיקונים ושיפורים

#### 1.4.0-beta.3

* תיקונים ושיפורים

#### 1.4.0-beta.2

* הוספת תמיכה ב-MultiPath TCP **1**
* הסרת התמיכה ב-QUIC עבור Go 1.18 ו-1.19 עקב שינויים בפרויקט המקור
* תיקונים ושיפורים

*1*:

נדרש הידור של sing-box באמצעות Go 1.21.

#### 1.4.0-beta.1

* הוספת תמיכה ב-TUIC **1**
* השהיית משימות מחזוריות כשאין חיבור לרשת או כשהמכשיר במצב סרק
* תיקונים ושיפורים

*1*:

ראו [Inbound מסוג TUIC](/configuration/inbound/tuic/) ו-[Outbound מסוג TUIC](/configuration/outbound/tuic/)

#### 1.3.6

* תיקונים ושיפורים

#### 1.3.5

* תיקונים ושיפורים
* השקת יישומי הלקוח שלנו ל-[Apple tvOS](/clients/apple/) **1**
* הוספת תמיכה בפרוקסי לפי אפליקציה ובהפעלת פעולות בעת התקנה או עדכון של אפליקציות בלקוח ל-Android
* הוספת תמיכה בשיתוף פרופילים בלקוחות ל-Android, ל-iOS ול-macOS

**1**:

מכיוון שהאפליקציה דורשת tvOS 17, לפי שעה אי אפשר להגיש אותה ל-App Store וניתן להוריד אותה רק דרך TestFlight.

#### 1.3.4

* תיקונים ושיפורים
* אנחנו זמינים כעת ב-[App Store](https://apps.apple.com/us/app/sing-box/id6451272673), בחינם לתמיד! חשוב לציין שפרסום הגרסאות בחנות יתעכב בגלל תהליך הבדיקה המחמיר והאיטי יותר.
* יצרנו גרסה עצמאית של הלקוח ל-macOS (הרחבת האפליקציה המקורית תלויה בהפצה דרך ה-App Store). ניתן להוריד אותה מרשימת הקבצים של הגרסה בשם SFM-version-universal.zip.

#### 1.3.3

* תיקונים ושיפורים

#### 1.3.1-rc.1

* תיקון באגים ועדכון תלויות

#### 1.3.1-beta.3

* השקת יישומי הלקוח החדשים שלנו [ל-iOS](/clients/apple/) ול-[macOS](/clients/apple/) **1**
* תיקונים ושיפורים

**1**:

הקישור הישן ל-TestFlight והאפליקציה הישנה אינם תקפים עוד.

#### 1.3.1-beta.2

* תיקון באגים ועדכון תלויות

#### 1.3.1-beta.1

* תיקונים ושיפורים

### 1.3.0

* תיקון באגים ועדכון תלויות

שינויים חשובים מאז 1.2:

* הוספת תמיכה ב-[FakeIP](/configuration/dns/fakeip/) **1**
* שיפור הריבוב **2**
* הוספת תמיכה ב[מיפוי DNS הפוך](/configuration/dns#reverse_mapping)
* הוספת פעולת כלל ה-DNS ‏`rewrite_ttl`
* הוספת האפשרות `store_fakeip` ל-Clash API
* הוספת תמיכה במספר עמיתים ל-Outbound מסוג [WireGuard](/configuration/outbound/wireguard#peers)
* הוספת זיהוי חיבורי loopback
* הוספת תאימות ל-Clash.Meta API ב-Clash API
* הורדת Yacd-meta כברירת מחדל אם התיקייה שצוינה ב-`external_ui` של Clash ריקה
* הוספת אפשרויות להגדרת הנתיב והכותרות ב-Outbound מסוג HTTP
* ביצוע בדיקה חוזרת של URLTest לאחר שינויים ברשת
* תיקון מחסנית ה-TUN מסוג `system` ב-iOS
* תיקון ניטור הרשת ב-Android וב-iOS
* עדכון הפרוטוקולים VLESS ו-XUDP
* התאמת splice לעבודה עם מערכות לסטטיסטיקת תעבורה כגון Clash API
* הפחתה ניכרת בצריכת הזיכרון של חיבורים לא פעילים
* שיפור השימוש במטמון DNS
* הוספת [האפשרות](/configuration/dns#independent_cache) `independent_cache` ל-DNS
* מימוש מחדש של לקוח Shadowsocks
* הוספת תמיכה בריבוב ל-Outbound מסוג VLESS
* הוספה אוטומטית של כללים לחומת האש של Windows כדי לאפשר למחסנית ה-TUN של המערכת לפעול
* תיקון התמיכה ב-TLS 1.2 בלקוח ShadowTLS
* הוספת [האפשרות](/configuration/experimental/cache-file/#cache_id) `cache_id` לקובץ המטמון של Clash
* תיקון תעבורת DNS מסוג `local` ב-Android

*1*:

למידע נוסף ראו [שאלות נפוצות](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

*2*:

נוספו פרוטוקול הריבוב החדש `h2mux` ואפשרות הריבוב `padding`. ראו [ריבוב](/configuration/shared/multiplex/).

#### 1.3-rc2

* תיקון תעבורת DNS מסוג `local` ב-Android
* תיקון באגים ועדכון תלויות

#### 1.3-rc1

* תיקון באגים ועדכון תלויות

#### 1.3-beta14

* תיקונים ושיפורים

#### 1.3-beta13

* תיקון פענוח שמות דומיין ב-fakeip  **1**
* הוצאה משימוש של ניתוב בשכבה 3
* תיקון באגים ועדכון תלויות

**1**:

אם כתובת היעד של החיבור התקבלה מ-fakeip, המערכת תדלג על כללי DNS שבהם סוג השרת הוא fakeip.

#### 1.3-beta12

* הוספה אוטומטית של כללים לחומת האש של Windows כדי לאפשר למחסנית ה-TUN של המערכת לפעול
* תיקון התמיכה ב-TLS 1.2 בלקוח ShadowTLS
* הוספת [האפשרות](/configuration/experimental/cache-file/#cache_id) `cache_id` לקובץ המטמון של Clash
* תיקונים ושיפורים

#### 1.3-beta11

* תיקון באגים ועדכון תלויות

#### 1.3-beta10

* שיפור ההעתקה הישירה **1**
* שיפור השימוש במטמון DNS
* הוספת [האפשרות](/configuration/dns#independent_cache) `independent_cache` ל-DNS
* מימוש מחדש של לקוח Shadowsocks **2**
* הוספת תמיכה בריבוב ל-Outbound מסוג VLESS
* הגדרת TCP keepalive לחיבורי TCP של WireGuard במחסנית gVisor
* תיקונים ושיפורים

**1**:

* התאמת splice לעבודה עם מערכות לסטטיסטיקת תעבורה כגון Clash API
* הפחתה ניכרת בצריכת הזיכרון של חיבורים לא פעילים

**2**:

שיפור הביצועים והפחתת צריכת הזיכרון.

#### 1.3-beta9

* שיפור הריבוב **1**
* תיקונים ושיפורים

*1*:

נוספו פרוטוקול הריבוב החדש `h2mux` ואפשרות הריבוב `padding`. ראו [ריבוב](/configuration/shared/multiplex/).

#### 1.2.6

* תיקון באגים ועדכון תלויות

#### 1.3-beta8

* תיקון מחסנית ה-TUN מסוג `system` ב-iOS
* תיקון ניטור הרשת ב-Android וב-iOS
* עדכון הפרוטוקולים VLESS ו-XUDP **1**
* תיקונים ושיפורים

*1*:

כאשר מופעל מצב הזרימה vision, עדכון זה שובר את התאימות לאחור של XUDP ב-VLESS.

#### 1.3-beta7

* הוספת האפשרויות `path` ו-`headers` ל-Outbound מסוג HTTP
* הוספת תמיכה במספר משתמשים ל-Inbound הישן של Shadowsocks AEAD
* תיקונים ושיפורים

#### 1.2.4

* תיקונים ושיפורים

#### 1.3-beta6

* תיקון ההתחברות מחדש של WireGuard
* ביצוע בדיקה חוזרת של URLTest לאחר שינויים ברשת
* תיקון באגים ועדכון תלויות

#### 1.3-beta5

* הוספת תאימות ל-Clash.Meta API ב-Clash API
* הורדת Yacd-meta כברירת מחדל אם התיקייה שצוינה ב-`external_ui` של Clash ריקה
* הוספת אפשרויות להגדרת הנתיב והכותרות ב-Outbound מסוג HTTP
* תיקונים ושיפורים

#### 1.3-beta4

* תיקון באגים

#### 1.3-beta2

* הורדת clash-dashboard אם התיקייה שצוינה ב-`external_ui` של Clash ריקה
* תיקון באגים ועדכון תלויות

#### 1.3-beta1

* הוספת תמיכה ב[מיפוי DNS הפוך](/configuration/dns#reverse_mapping)
* הוספת תמיכה ב[ניתוב בשכבה 3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* הוספת פעולת כלל ה-DNS ‏`rewrite_ttl`
* הוספת תמיכה ב-[FakeIP](/configuration/dns/fakeip/) **2**
* הוספת האפשרות `store_fakeip` ל-Clash API
* הוספת תמיכה במספר עמיתים ל-Outbound מסוג [WireGuard](/configuration/outbound/wireguard#peers)
* הוספת זיהוי חיבורי loopback

*1*:

כעת ניתן להשתמש בתכונה כדי [לנתב חיבורים ישירות ל-WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) או לחסום חיבורים בשכבת ה-IP.

*2*:

למידע נוסף ראו [שאלות נפוצות](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md).

#### 1.2.3

* השקת [אפליקציית הלקוח החדשה שלנו ל-Android](/clients/android/)
* שיפור תרגום כתובות היעד ב-NAT עבור חיבורי UDP לדומיינים
* עדכון פרוטוקול REALITY
* תיקון חישוב ה-TTL של תשובות DNS
* תיקון התאימות של תעבורת HTTP ב-V2Ray
* תיקון באגים ועדכון תלויות

#### 1.2.2

* הוספת תמיכה ב-Outbound מסוג `any` בכללי DNS **1**
* תיקון באגים ועדכון תלויות

*1*:

כעת ניתן להשתמש בכלל ה-Outbound ‏`any` להתאמה לשאילתות על כתובות שרתים במקום להזין את כל הדומיינים של השרתים בכלל `domain`.

#### 1.2.1

* תיקון היעדר כתובת ברירת המחדל של המארח בבקשות תעבורת HTTP של V2Ray
* ניקוי מטמון ה-DNS ב-macOS בעת הפעלה או סגירה של TUN
* תיקון תאימות יירוט בקשות ה-DNS של TUN ל-systemd-resolved

### 1.2.0

* תיקון באגים ועדכון תלויות

שינויים חשובים מאז 1.1:

* השקת [אפליקציית הלקוח החדשה שלנו ל-iOS](/clients/apple/)
* השקת [גרסה 2 של פרוטוקול UDP מעל TCP](/configuration/shared/udp-over-tcp/)
* הוספת [אפשרויות פלטפורמה](/configuration/inbound/tun#platform) ל-Inbound מסוג TUN
* הוספת [גרסה 3 של פרוטוקול ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* הוספת תמיכה ב[שרת VLESS](/configuration/inbound/vless/) וב-[vision](/configuration/outbound/vless#flow)
* הוספת תמיכה ב-[REALITY TLS](/configuration/shared/tls/)
* הוספת [שירות NTP](/configuration/ntp/)
* הוספת תמיכה ב[שרת DNS מסוג DHCP](/configuration/dns/server/)
* הוספת תמיכה ב[אימות מפתח המארח](/configuration/outbound/ssh/) ב-SSH
* הוספת פריט כלל DNS מסוג [query_type](/configuration/dns/rule/)
* הוספת תמיכה במעבר לחלופה בתעבורת V2Ray
* הוספת תמיכה בשרת TLS מותאם אישית למנגנוני תעבורה של V2Ray המבוססים על HTTP
* הוספת תמיכה בבדיקות תקינות למנגנוני תעבורה של V2Ray המבוססים על HTTP
* הוספת תמיכה במספר קובצי תצורה

#### 1.2-rc1

* תיקון באגים ועדכון תלויות

#### 1.2-beta10

* הוספת תמיכה במספר קובצי תצורה **1**
* תיקון באגים ועדכון תלויות

*1*:

כעת ניתן להעביר את הפרמטר `--config` או `-c` מספר פעמים, או להשתמש בפרמטר החדש `--config-directory` או `-C` כדי לטעון את כל קובצי התצורה בתיקייה.

קובצי התצורה שנטענו ממוינים לפי שם. כדי לשלוט בסדר המיזוג, יש להוסיף קידומת מספרית לשם הקובץ.

#### 1.1.7

* שיפור היציבות של שרת VMess
* תיקון זיהוי שגוי של ממשק ברירת המחדל ב-Windows על ידי `auto_detect_interface`
* תיקון באגים ועדכון תלויות

#### 1.2-beta9

* השקת [גרסה 2 של פרוטוקול UDP מעל TCP](/configuration/shared/udp-over-tcp/)
* הוספת תמיכה בבדיקות תקינות למנגנוני תעבורה של V2Ray המבוססים על HTTP
* הסרת מגבלת האורך של short_id בתצורת REALITY TLS
* תיקון באגים ועדכון תלויות

#### 1.2-beta8

* עדכון הספריות REALITY ו-uTLS
* תיקון זיהוי שגוי של ממשק ברירת המחדל ב-Windows על ידי `auto_detect_interface`

#### 1.2-beta7

* תיקון בעיית תאימות בין פרוטוקול המשנה vision של VLESS ללקוח Xray-core
* שיפור היציבות של שרת VMess

#### 1.2-beta6

* השקת [אפליקציית הלקוח החדשה שלנו ל-iOS](/clients/apple/)
* הוספת [אפשרויות פלטפורמה](/configuration/inbound/tun#platform) ל-Inbound מסוג TUN
* הוספת תמיכה בשרת TLS מותאם אישית למנגנוני תעבורה של V2Ray המבוססים על HTTP
* הוספת פקודות generate
* הפעלת XUDP כברירת מחדל ב-VLESS
* עדכון שרת REALITY
* עדכון פרוטוקול vision
* תיקון [הגדרת הזרימה של המשתמש בשרת VLESS](/configuration/inbound/vless#usersflow)
* תיקוני באגים
* עדכון תלויות

#### 1.2-beta5

* הוספת תמיכה ב[שרת VLESS](/configuration/inbound/vless/) וב-[vision](/configuration/outbound/vless#flow)
* הוספת תמיכה ב-[REALITY TLS](/configuration/shared/tls/)
* תיקון התאמה לכתובות פרטיות

#### 1.1.6

* שיפור בקשות VMess
* תיקון ההפניה של תעבורת IPv6 ב-Linux
* תיקון ההתאמה ל-private ב-GeoIP
* תיקון פענוח הודעות UDP של Hysteria
* תיקון התשובה לבקשת חיבור ב-SOCKS
* השבתת ההגנה על כותרות VMess כאשר מופעל מנגנון תעבורה
* עדכון מספר הגרסה וערך ה-salt ההתחלתי של QUIC v2

#### 1.2-beta4

* הוספת [שירות NTP](/configuration/ntp/)
* הוספת תמיכה במספר שמות שרתים ובמספר משתמשים ב-ShadowTLS
* הוספת תמיכה במצב מחמיר ב-ShadowTLS v3
* הוספת תמיכה ב-uTLS ב-ShadowTLS v3

#### 1.2-beta3

* עדכון מספר הגרסה וערך ה-salt ההתחלתי של QUIC v2
* תיקון המימוש של ShadowTLS v3

#### 1.2-beta2

* הוספת [גרסה 3 של פרוטוקול ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* הוספת תמיכה במעבר לחלופה בתעבורת V2Ray
* תיקון פענוח הודעות UDP של Hysteria
* תיקון התשובה לבקשת חיבור ב-SOCKS
* השבתת ההגנה על כותרות VMess כאשר מופעל מנגנון תעבורה

#### 1.2-beta1

* הוספת תמיכה ב[שרת DNS מסוג DHCP](/configuration/dns/server/)
* הוספת תמיכה ב[אימות מפתח המארח](/configuration/outbound/ssh/) ב-SSH
* הוספת פריט כלל DNS מסוג [query_type](/configuration/dns/rule/)
* הוספת API של V2Ray ל[סטטיסטיקות משתמשים](/configuration/experimental/v2ray-api/#statsusers)
* הוספת API חדש של Clash לשאילתות DNS
* שיפור בקשות VMess
* תיקון ההפניה של תעבורת IPv6 ב-Linux
* תיקון ההתאמה ל-private ב-GeoIP

#### 1.1.5

* הוספת תמיכה ב-Go 1.20
* תיקון ערך ברירת המחדל של DF ב-Inbound
* תיקון ניתוב לפי auth_user ב-Inbound מסוג Naive
* תיקון הכותרת של gRPC lite
* התעלמות מהבדלי רישיות בשמות דומיין בכללי ניתוב

#### 1.1.4

* תיקון יומן ה-DNS
* תיקון ניסיון כתיבה לחיבור h2 לאחר סגירתו
* תיקון יצירת תעבורת DNS מעל UDP מכתובת IPv6 ללא תוספות

#### 1.1.2

* תיקון האימות בפרוקסי HTTP
* תיקון זיהוי המשתמש בחיבור מנות מעל זרם נתונים
* תיקון ערך ה-TTL בתשובות DNS
* תיקון דריסת ההגדרות של חיבור מנות
* מניעת דריסה של רשימת ההחרגות של פרוקסי המערכת
* שיפור יומן ה-DNS

#### 1.1.1

* תיקון תצורת ACME
* תיקון חיבורי מנות ב-VMess
* השתקת השגיאה בהגדרת DF ב-quic-go

#### 1.1

* תיקון סגירת המטמון של Clash

שינויים חשובים מאז 1.0:

* הוספת תמיכה בשימוש עם VpnService של Android
* הוספת תמיכה ב-TUN ל-Outbound מסוג WireGuard
* הוספת מחסנית ה-TUN של המערכת
* הוספת סינון הערות בקובצי תצורה
* הוספת אפשרות לקבל חיבורים עם כותרת PROXY protocol או בלעדיה
* הוספת תמיכה במצב Clash ובשמירתו בין הפעלות
* הוספת תמיכה ב-TLS ECH וב-uTLS לאפשרויות TLS יוצא
* שילוב מובנה של simple-obfs ו-v2ray-plugin
* הוספת Outbound מסוג ShadowsocksR
* הוספת Outbound מסוג VLESS ותמיכה ב-XUDP
* דילוג על ההמתנה לתשובת לחיצת היד של TCP ב-Hysteria
* הוספת תמיכה בריבוב של V2Ray לכל רכיבי ה-Inbound
* הוספת תמיכה ב-XUDP ל-VMess
* שיפור הכתיבה ל-WebSocket
* שיפור כתיבת התשובות ב-TProxy
* תיקון דליפת DNS שנגרמה מאופן פענוח השמות הרגיל של Windows בעת חיבור למספר רשתות
* הוספת אפשרות ההאזנה sniff_timeout
* הוספת תמיכה בנתיבים מותאמים אישית ל-TUN
* הוספת אפשרות להתאמה אישית של הבתים השמורים ב-WireGuard
* פיצול bind_address לשדות נפרדים ל-IPv4 ול-IPv6
* הוספת תמיכה ב-ShadowTLS v1 וב-ShadowTLS v2

#### 1.1-rc1

* תיקון תצורת ה-TLS של שרת h2
* תיקון קריסה בעת הזנת שיטה שגויה ב-Inbound של Shadowsocks עם מספר משתמשים
* תיקון ההאזנה ב-UDP
* תיקון הבדיקה של מנות לא תקינות ב-macOS

#### 1.1-beta18

* שיפור ההגנה של שרת ShadowTLS מפני בדיקות פעילות **1**

**1**:

האפשרות `fallback_after` הוסרה.

#### 1.1-beta17

* תיקון שרת ShadowTLS **1**

*1*:

נוספה האפשרות [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* הוספת תמיכה במנגנון החדש להגבלת זמן ב-x/h2
* תיקון ההעתקה בצינור נתונים
* תיקון פענוח מנות xplus מוצפנות
* תיקון ההתאמה לפי שם תהליך ב-macOS Ventura
* תיקון מנגנון keepalive ב-smux
* תיקון מאגר הנתונים הזמני של בקשות VMess
* תיקון תעבורת h2c
* תיקון GeoIP ב-Tor
* תיקון יצירת חיבורי UDP בלקוח הריבוב
* תיקון אסטרטגיית ברירת המחדל של תעבורת DNS

#### 1.1-beta16

* שיפור שרת ShadowTLS
* תיקון אסטרטגיית ברירת המחדל של תעבורת DNS
* עדכון uTLS לגרסה v1.2.0

#### 1.1-beta15

* הוספת תמיכה במנגנון החדש להגבלת זמן ב-x/h2
* תיקון יצירת חיבורי UDP בלקוח הריבוב
* תיקון מאגר הנתונים הזמני של DNS
* תיקון ניסיונות חוזרים של שאילתות DNS מעל QUIC
* תיקון יצירת תצורת TLS
* תיקון ALPN ב-WebSocket
* תיקון GeoIP ב-Tor

#### 1.1-beta14

* הוספת תמיכה במספר משתמשים ל-Inbound מסוג Hysteria **1**
* הוספת תמיכה בלקוח TLS מותאם אישית במימוש הסטנדרטי של gRPC
* תיקון מנגנון keepalive ב-smux
* תיקון מאגר הנתונים הזמני של בקשות VMess
* תיקון התנהגות ברירת המחדל של שרת ה-DNS המקומי
* תיקון תעבורת h2c

*1*:

השדה `users` החליף את השדות `auth` ו-`auth_str`.

#### 1.1-beta13

* הוספת אפשרות להגדרת מספר תהליכי העבודה ב-Outbound מסוג WireGuard
* פיצול bind_address לשדות נפרדים ל-IPv4 ול-IPv6
* העברת הטיפול ב-WFP למצב ניתוב מחמיר
* תיקון שגיאת panic בעת סגירת Outbound מסוג WireGuard
* תיקון ההתאמה לפי שם תהליך ב-macOS Ventura
* תיקון העברת חיבורי QUIC בין נתיבי רשת מאת @HyNetwork
* תיקון הטיפול ב-SNI של לקוח QUIC מאת @HyNetwork

#### 1.1-beta12

* תיקון תצורת uTLS
* עדכון quic-go לגרסה v0.30.0
* עדכון cloudflare-tls לגרסה go1.18.7

#### 1.1-beta11

* הוספת אפשרות להתאמה אישית של הבתים השמורים ב-WireGuard
* תיקון ShadowTLS v2
* תיקון תעבורת DNS מעל h3
* תיקון ההעתקה בצינור נתונים
* תיקון פענוח מנות xplus מוצפנות
* תיקון ה-API של V2Ray
* השתקת הודעת השגיאה על היעדר חיבור לרשת
* שיפור תעבורת ה-DNS המקומית

#### 1.1-beta10

* הוספת אפשרות ההאזנה [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* הוספת תמיכה ב[נתיבים מותאמים אישית](/configuration/inbound/tun#inet4_route_address) ל-TUN **1**
* תיקון ניטור ממשקי הרשת
* תיקון הקצאת המקום לכותרות ב-WebSocket
* תיקון לחיצת היד של uTLS
* תיקון ה-Outbound מסוג SSH
* תיקון הזיהוי של הודעות ClientHello מפוצלות ב-QUIC
* תיקון הגדרת DF ב-Hysteria
* תיקון גלישה ב-Naive
* בדיקת היעד לפני יצירת חיבור UDP
* עדכון uTLS לגרסה v1.1.5
* עדכון tfo-go לגרסה v2.0.2
* עדכון fsnotify לגרסה v1.6.0
* עדכון grpc לגרסה v1.50.1

*1*:

האפשרות `strict_route` הוסרה ב-Windows.

#### 1.0.6

* תיקון ה-Outbound מסוג SSH
* תיקון הזיהוי של הודעות ClientHello מפוצלות ב-QUIC
* תיקון גלישה ב-Naive
* בדיקת היעד לפני יצירת חיבור UDP

#### 1.1-beta9

* תיקון הניתוב ב-Windows **1**
* הוספת [API הסטטיסטיקה של V2Ray](/configuration/experimental/v2ray-api/)
* הוספת תמיכה ב-ShadowTLS v2 **2**
* תיקונים ושיפורים

**1**:

* תיקון דליפת DNS שנגרמה מ[אופן פענוח השמות הרגיל בעת חיבור למספר רשתות](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) ב-Windows
* ניקוי מטמון ה-DNS של Windows בעת הפעלה וסגירה

**2**:

ראו [Inbound מסוג ShadowTLS](/configuration/inbound/shadowtls#version) ו-[Outbound מסוג ShadowTLS](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* תיקון דליפות בעת הסגירה
* שיפור הכתיבה ל-WebSocket
* שיפור כתיבת התשובות ב-TProxy
* שיפור הטיפול ב-4in6
* תיקון התוספים של Shadowsocks
* תיקון בעיה שבה כתובת המקור הייתה חסרה בחיבור התעבורה
* תיקון חיבור יוצא מסוג SOCKS5 עם שם דומיין מלא (FQDN)
* תיקון קריאת כתובת המקור מ-grpc-go

#### 1.0.5

* תיקון בעיה שבה כתובת המקור הייתה חסרה בחיבור התעבורה
* תיקון חיבור יוצא מסוג SOCKS5 עם שם דומיין מלא (FQDN)
* תיקון קריאת כתובת המקור מ-grpc-go

#### 1.1-beta7

* הוספת תמיכה בריבוב של V2Ray וב-XUDP ל-Inbound מסוג VMess
* הוספת תמיכה ב-XUDP ל-Outbound מסוג VMess
* השבתת DF כברירת מחדל ב-Outbound מסוג direct
* תיקון באגים בגרסה 1.1-beta6

#### 1.1-beta6

* הוספת [Outbound מסוג URLTest](/configuration/outbound/urltest/)
* תיקון באגים בגרסה 1.1-beta5

#### 1.1-beta5

* הצגת תגים בפלט הפקודה version
* הפניית בקשת hello של Clash לממשק המשתמש החיצוני
* העברת המימוש של ShadowsocksR ל-Clash
* הפיכת gVisor לרכיב אופציונלי **1**
* שינוי המימוש לשימוש ב-miekg/dns
* ארגון מחדש של מנגנון בקרת הקישור (bind)
* תיקון הבנייה עם go1.18
* תיקון store-selected ב-Clash
* תיקון סגירת חיבורי gRPC
* תיקון לוגיקת ההתאמה בכללי פורטים
* תיקון סוג הפרוקסי ב-Clash API

*1*:

תג הבנייה `no_gvisor` הוחלף ב-`with_gvisor`.

מחסנית ברירת המחדל של TUN שונתה ל-system.

#### 1.0.4

* תיקון סגירת חיבורי gRPC
* תיקון לוגיקת ההתאמה בכללי פורטים
* תיקון סוג הפרוקסי ב-Clash API

#### 1.1-beta4

* הוספת תמיכה מובנית ב[תוספי Shadowsocks](/configuration/outbound/shadowsocks#plugin) מסוג simple-obfs ו-v2ray-plugin
* הוספת [Outbound מסוג ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* הוספת [Outbound מסוג VLESS ותמיכה ב-XUDP](/configuration/outbound/vless/)
* דילוג על ההמתנה לתשובת לחיצת היד של TCP ב-Hysteria
* תיקון לקוח SOCKS4
* תיקון ה-Inbound מסוג Hysteria
* תיקון כתיבה במקביל

#### 1.0.3

* תיקון לקוח SOCKS4
* תיקון ה-Inbound מסוג Hysteria
* תיקון כתיבה במקביל

#### 1.1-beta3

* תיקון השימוש בלקוח TLS מותאם אישית בלקוח HTTP/2
* תיקון באגים בגרסה 1.1-beta2

#### 1.1-beta2

* הוספת תמיכה במצב Clash ובשמירתו בין הפעלות **1**
* הוספת תמיכה ב-TLS ECH וב-uTLS לאפשרויות TLS יוצא **2**
* תיקון בקשות SOCKS4
* תיקון הטיפול בתוצאות DNS ריקות

*1*:

כעת יש תמיכה במעבר בין מצבים באמצעות Clash API וב-`store-selected`. ראו [תכונות ניסיוניות](/configuration/experimental/).

*2*:

ECH ‏(Encrypted Client Hello) היא הרחבה של TLS המאפשרת ללקוח להצפין את החלק הראשון של הודעת ה-ClientHello שלו. ראו [TLS#ECH](/configuration/shared/tls/#שדות-ech-ech-fields).

uTLS היא גרסה מפוצלת של ״crypto/tls״ המספקת הגנה מפני זיהוי לפי טביעת האצבע של ClientHello. ראו [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* תיקון בקשות SOCKS4
* תיקון הטיפול בתוצאות DNS ריקות

#### 1.1-beta1

* הוספת תמיכה בשימוש עם VpnService של Android **1**
* הוספת תמיכה ב-TUN ל-Outbound מסוג WireGuard **2**
* הוספת מחסנית ה-TUN של המערכת **3**
* הוספת סינון הערות בקובצי תצורה **4**
* הוספת אפשרות לקבל חיבורים עם כותרת PROXY protocol או בלעדיה
* הוספת תמיכה בסגירה חד-צדדית ב-smux
* הגדרת הדגל DF כברירת מחדל ב-UDP **5**
* הגדרת ערך ברירת המחדל של MTU ב-TUN ל-9000
* עדכון gVisor לגרסה 20220905.0

*1*:

בגרסאות קודמות, ה-VPN של Android לא פעל כאשר TUN היה מופעל.

כעת ניתן להשתמש ב-TUN מעל VPN וב-VPN מעל TUN. ראו [Inbound מסוג TUN](/configuration/inbound/tun#auto_route).

*2*:

בגרסאות קודמות, ה-Outbound מסוג WireGuard התבסס על הממשק הווירטואלי של gVisor, שביצועיו נמוכים יותר.

התמיכה האוטומטית בממשק המערכת מאפשרת להגיע לאותם ביצועים כמו ב-wireguard-go.

*3*:

מחסנית זו אינה תלויה ב-gVisor ובמקרים מסוימים ביצועיה טובים יותר.

רמת התאימות שלה נמוכה יותר וייתכן שהיא לא תהיה זמינה בסביבות מסוימות.

*4*:

כעת ניתן להשתמש בקובצי תצורה בפורמט JSON עם הערות.

*5*:

פיצול מנות UDP חסום כעת כברירת מחדל.

גם ב-shadowsocks-libev, ב-shadowsocks-rust וב-quic-go הפיצול מושבת כברירת מחדל.

ראו [שדות חיוג](/configuration/shared/dial#udp_fragment) ו[שדות האזנה](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* תיקון התאמת כתובות 4in6 ב-ip_cidr
* תיקון שגיאה בפורמט של רמת הרישום ביומן ב-Clash API
* תיקון בעיה שבה סוג הפרוקסי לא זוהה ב-Clash API

#### 1.0

* תיקון ההתחברות מחדש של WireGuard
* תיקון Naive Inbound
* תיקון הודעת השגיאה על פורמט JSON שגוי
* תיקון הטיפול באות הסיום של VMess
* תיקון שגיאה בזרמי נתונים של Hysteria
* תיקון סגירת המאזין בעת כשל ב-proxyproto

#### 1.0-rc1

* תיקון כתיבת חותמות זמן ליומן
* תיקון כתיבת בית שערכו אפס
* תיקון חיוג במקביל ב-Outbound מסוג direct
* תיקון כתיבת מנות UDP ב-Trojan
* תיקון ניתוב DNS
* הוספת תמיכה במאפיינים ל-Geosite
* עדכון התיעוד של [שדות חיוג](/configuration/shared/dial/)

#### 1.0-beta3

* הוספת תמיכה ב[שרשור חיבורים נכנסים](/configuration/shared/listen#detour)
* הוספת פריט הכלל process_path
* הוספת תמיכה בהפניה ב-macOS
* הוספת [Inbound](/configuration/inbound/shadowtls/), ‏[Outbound](/configuration/outbound/shadowtls/) ו[דוגמאות](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) ל-ShadowTLS
* תיקון חיפוש חבילות ב-Android עבור משתמשים שאינם בעלי המכשיר
* תיקון התנאי לבדיקת הסוג של socksaddr
* תיקון מצב ההפעלה של smux
* ארגון מחדש של התיעוד לרכיבי Inbound ו-Outbound
* תיקונים קלים

#### 1.0-beta2

* הוספת האפשרות strict_route ל-[Inbound מסוג TUN](/configuration/inbound/tun#strict_route)
* הוספת תמיכה ב-packetaddr ל-[Outbound מסוג VMess](/configuration/outbound/vmess/#packet_encoding)
* הוספת מימוש חלופי של gRPC בעל ביצועים טובים יותר
* הוספת [תמונת Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* תיקון דריסת כתובת היעד בעקבות זיהוי פרוטוקול

#### 1.0-beta1

* גרסה ראשונה

##### 2022/08/26

* תיקון ניתוב IPv6 ב-Linux
* תיקון קריאת הודעות DNS

##### 2022/08/25

* שימוש ב-zero במקום ב-auto ב-VMess כאשר TLS מופעל
* הוספת תמיכה בבחירת חלופה לפי ALPN ב-Trojan
* שיפור כלל ip_cidr
* תיקון הפורמט של bind_address
* תיקון הטיפול בתשובות דחוסות בפרוקסי HTTP
* תיקון ניתוב חיבורים

##### 2022/08/24

* תיקון הריפוד ב-Naive
* תיקון נתיב החיפוש ב-Unix
* תיקון סגירת חיבורים שאינם דו-כיווניים
* הוספת תמיכה ב-EAB עבור ACME
* תיקון סגירה מוקדמת ב-Windows ולכידת כל שגיאות ה-panic בעת סגירה מוקדמת
* תרגום ראשוני של התיעוד לסינית מפושטת (zh-CN)

##### 2022/08/23

* הוספת תמיכה ב[תעבורת V2Ray](/configuration/shared/v2ray-transport/) ל-VMess ול-Trojan
* מתן אפשרות לקבל בקשות HTTP לא מוצפנות ב-Inbound מסוג Naive (כעת ניתן להשתמש בו עם nginx)
* הוספת תמיכה בפרוטוקול PROXY
* שחרור זיכרון לאחר ההפעלה
* פענוח X-Forward-For בבקשות HTTP
* טיפול באות SIGHUP

##### 2022/08/22

* הוספת הגדרת אסטרטגיה לכל [שרת DNS](/configuration/dns/server/)
* הוספת אפשרות לקישור לכתובת מקור בהגדרות ה-Outbound

##### 2022/08/21

* הוספת [Outbound מסוג Tor](/configuration/outbound/tor/)
* הוספת [Outbound מסוג SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* ניסיון לחלץ כתובת IP משדה ה-FQDN של socksaddr
* תיקון קריאת חבילות ב-Android 12
* תיקון הניתוב בחלק ממכשירי Android
* שיפור חיפוש התהליכים ב-Linux
* תיקון כתיבת בקשת אימות באמצעות שם משתמש וסיסמה ב-SOCKS5
* דילוג על קישור חיבור לממשק כאשר כתובת היעד פרטית
* הוספת [תמיכה במעבר לחיבור חלופי ב-Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* הוספת [Inbound](/configuration/inbound/hysteria/) ו-[Outbound](/configuration/outbound/hysteria/) ל-Hysteria
* הוספת [מנגנון להנפקת תעודות TLS באמצעות ACME](/configuration/shared/tls/)
* אפשרות לקרוא את התצורה מהקלט הסטנדרטי (-c stdin)
* עדכון gVisor לגרסה 20220815.0

##### 2022/08/18

* תיקון איתור תהליכים עם מחסנית lwIP
* תיקון קריסה בשרת Shadowsocks
* תיקון קריסה ב-TUN ב-Darwin
* תיקון כתיבת היומן לקובץ

##### 2022/08/17

* שיפור מנגנוני התעבורה האסינכרוניים של DNS

##### 2022/08/16

* הוספת פריט הכלל ip_version לכללי ניתוב ו-DNS
* הוספת Outbound מסוג [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* הוספת תמיכה בכללים לפי UID, משתמש Android וחבילה בניתוב של [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* תיקון כתיבה במקביל ב-DNS

##### 2022/08/12

* שיפורי ביצועים
* הוספת אפשרות UoT ל-Outbound מסוג [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* הוספת אפשרות UoT ל-Outbound מסוג [Shadowsocks](/configuration/outbound/shadowsocks/) ותמיכה ב-UoT לכל רכיבי ה-Inbound

##### 2022/08/10

* הוספת Inbound מסוג [Naive](/configuration/inbound/naive/) עם כל התכונות
* תיקון האפשרות להגדרת שרת ברירת המחדל של DNS ‏[#9] מאת iKirby

##### 2022/08/09

אין יומן שינויים לתקופה מוקדמת יותר.

[#9]: https://github.com/SagerNet/sing-box/pull/9
