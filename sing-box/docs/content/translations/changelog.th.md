---
title: บันทึกการเปลี่ยนแปลง
---

#### 1.15.0-beta.1

* เพิ่มการรองรับไคลเอนต์และเซิร์ฟเวอร์ IKEv2 **1**
* ปรับปรุงการทำงานร่วมกับเซิร์ฟเวอร์ต่างๆ ของไคลเอนต์ MASQUE **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ปลายทางใหม่ [IKEv2 Client](/configuration/endpoint/ikev2-client/) และ [IKEv2 Server](/configuration/endpoint/ikev2-server/) รองรับ VPN แบบ IKEv2/IPsec ส่วน[เซิร์ฟเวอร์ DNS IKEv2](/configuration/dns/server/ikev2/) ใหม่ใช้การตั้งค่า DNS ที่ได้รับจากเซิร์ฟเวอร์ VPN

**2**:

ขณะนี้ [MASQUE Client](/configuration/endpoint/masque-client/) รองรับที่อยู่ทันเนลแบบคงที่และตัวเลือกโปรโตคอลใหม่เพื่อให้ใช้ร่วมกับเซิร์ฟเวอร์ได้มากขึ้น

#### 1.15.0-alpha.18

* เพิ่มการรองรับการยืนยันตัวตนอีกครั้งสำหรับปลายทาง Tailscale **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้คุณยืนยันตัวตนของปลายทาง [Tailscale](/configuration/endpoint/tailscale/) อีกครั้งได้โดยไม่ต้องออกจากระบบ ผ่านไคลเอนต์แบบกราฟิก แดชบอร์ด หรือ `sing-box api tailscale reauthenticate`

#### 1.14.9

* iOS/tvOS: ปฏิเสธ `tun.loopback_address` ในรุ่นสำหรับ App Store
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.17

* อัปเดต tailscale เป็น v1.106.3
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.8

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.16

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.15

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.14

* หยุดรองรับ go1.25 **1**
* แก้ไขปัญหาแพ็กเกจไคลเอนต์เดสก์ท็อป Linux ขัดแย้งกับแพ็กเกจ CLI **2**
* อัปเดต quic-go เป็น v0.66.0
* อัปเดต tailscale เป็น v1.106.1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.15.0 จึงต้องใช้ Go 1.26.11 ขึ้นไป

**2**:

แพ็กเกจ[ไคลเอนต์เดสก์ท็อป](/clients/desktop/) (`SFL`) สำหรับ Linux เปลี่ยนชื่อจาก `sing-box` เป็น `sfl` และไม่ติดตั้ง `/usr/bin/sing-box` อีกต่อไป ผู้ที่ใช้ SFL อยู่แล้วต้องลบแพ็กเกจ `sing-box` เดิมออกหนึ่งครั้งก่อนติดตั้งแพ็กเกจใหม่ (ข้อมูลของเดมอนใน `/var/lib/sing-box-daemon` จะยังคงอยู่)

#### 1.14.5

* อัปเดต NaiveProxy เป็น 154.0.8037.49-2
* แก้ไขปัญหาแพ็กเกจไคลเอนต์เดสก์ท็อป Linux ขัดแย้งกับแพ็กเกจ CLI **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

แพ็กเกจ[ไคลเอนต์เดสก์ท็อป](/clients/desktop/) (`SFL`) สำหรับ Linux เปลี่ยนชื่อจาก `sing-box` เป็น `sfl` และไม่ติดตั้ง `/usr/bin/sing-box` อีกต่อไป ผู้ที่ใช้ SFL อยู่แล้วต้องลบแพ็กเกจ `sing-box` เดิมออกหนึ่งครั้งก่อนติดตั้งแพ็กเกจใหม่ (ข้อมูลของเดมอนใน `/var/lib/sing-box-daemon` จะยังคงอยู่)

#### 1.15.0-alpha.13

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.12

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.10

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.9

* อัปเดต NaiveProxy เป็น 154.0.8037.49-2
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.8

* เพิ่มรายการกฎ `dns_server_address` และ `dns_search_domain` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

จับคู่ที่อยู่เซิร์ฟเวอร์และโดเมนการค้นหาที่เซิร์ฟเวอร์ DNS ได้รับจากระบบ, DHCP หรือ VPN

ดู[กฎการกำหนดเส้นทาง](/configuration/route/rule/#dns_server_address) และ[กฎ DNS](/configuration/dns/rule/#dns_server_address)

#### 1.14.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.7

* เพิ่มการรองรับไคลเอนต์และเซิร์ฟเวอร์ MASQUE **1**
* เพิ่มการรองรับ HTTP/2, HTTP/3 และ UDP สำหรับพร็อกซี HTTP **2**
* เพิ่มการตรึงใบรับรองทั้งฉบับสำหรับ TLS **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ปลายทางใหม่ [MASQUE Client](/configuration/endpoint/masque-client/) และ [MASQUE Server](/configuration/endpoint/masque-server/) รองรับการพร็อกซี IP ผ่าน HTTP (CONNECT-IP) ใช้ได้กับ HTTP/1.1, HTTP/2 และ HTTP/3 รวมถึงการจัดสรรที่อยู่และการประกาศเส้นทาง ใช้ได้ทั้งสแตกเครือข่ายภายในและอินเทอร์เฟซ TUN ของระบบ

**2**:

เขียนส่วนพร็อกซี HTTP ใหม่ โดยให้ HTTP ขาเข้าและขาออกรองรับ HTTP/2, HTTP/3 และการพร็อกซี UDP ผ่าน CONNECT-UDP

ขณะนี้ HTTP ขาออกใช้ HTTP/2 เป็นค่าเริ่มต้นและย้อนกลับไปใช้ HTTP/1.1 โดยอัตโนมัติ การกำหนดค่าที่ใช้ `path` หรือส่วนหัว `Host` จะยังใช้ HTTP/1.1 ต่อไป คุณเปิดใช้ HTTP/3 ได้ด้วยตัวเลือก `version`

โดยทั่วไป “MASQUE VPN” หมายถึง CONNECT-IP ส่วนการใช้ CONNECT ร่วมกับ CONNECT-UDP เป็นการขยายความสามารถของพร็อกซี HTTP ทาง IETF เรียก CONNECT-UDP และ CONNECT-IP รวมกันว่า [MASQUE](https://datatracker.ietf.org/wg/masque/about/) ส่วนเมธอด CONNECT ดั้งเดิมสำหรับพร็อกซี TCP ไม่ได้เป็นโปรโตคอล MASQUE ในตัวเอง

ดู [HTTP ขาเข้า](/configuration/inbound/http/) และ [HTTP ขาออก](/configuration/outbound/http/)

**3**:

ตัวเลือก TLS ใหม่ `certificate_sha256` และ `client_certificate_sha256` ตรึงแฮช SHA-256 ของใบรับรองทั้งฉบับ เสริมจากตัวเลือกการตรึงคีย์สาธารณะที่มีอยู่

ดู [TLS](/configuration/shared/tls/)

#### 1.15.0-alpha.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.5

* เพิ่มการรองรับ Tailcat **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

[Tailcat](https://github.com/tailscale/tailcat) คือส่วนรับส่งข้อมูลของ Tailscale ที่แยกส่วนควบคุมออก โดยเริ่มสร้างทันเนล WireGuard แบบจุดต่อจุดผ่าน DERP และรองรับการเชื่อมต่อข้าม NAT

ดู [Tailcat ขาเข้า](/configuration/inbound/tailcat/) และ [Tailcat ขาออก](/configuration/outbound/tailcat/)

บริการ DERP ตรวจสอบไคลเอนต์ Tailcat ได้ด้วยตัวเลือกใหม่ `verify_client_inbound` และ `verify_client_key` ดู[บริการ DERP](/configuration/service/derp/#verify_client_inbound)

#### 1.15.0-alpha.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.15.0-alpha.3

* เพิ่มประสิทธิภาพ TUN อย่างมากด้วยสแตก TCP/IP ใหม่ **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ตั้งแต่ 1.15.0 เป็นต้นมา sing-tun ใช้สแตก TCP/IP ของตัวเอง ซึ่งให้ประสิทธิภาพสูงสุดดีขึ้นมาก ประหยัดพลังงานและใช้หน่วยความจำน้อยลงมากเมื่อเทียบกับทุกรุ่นก่อนหน้า ให้ลบตัวเลือก `stack` เพื่อใช้งาน

ตัวเลือก `stack` เลิกใช้แล้วและจะถูกลบออกใน sing-box 1.17.0 ดู[การย้ายระบบ](/migration/#ย้ายสแตก-tun-migrate-tun-stack)

#### 1.15.0-alpha.1

* เพิ่ม `auto_redirect` ที่ทำงานได้ครบทุกฟังก์ชันบน Android **1**
* เพิ่มตัวเลือก `on_demand` สำหรับปลายทาง **2**
* เพิ่มบัฟเฟอร์สำหรับเขียนไฟล์แคช **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ Android รองรับ `auto_redirect` อย่างเต็มรูปแบบผ่านบริการรูทของไคลเอนต์แบบกราฟิกหรือเชลล์ที่มีสิทธิ์รูท

ดู [TUN](/configuration/inbound/tun/#auto_redirect)

**2**:

อนุญาตให้ตัดการเชื่อมต่อของปลายทางเมื่อจำเป็น

ดู [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN Client](/configuration/endpoint/openvpn-client/#on_demand) และ [OpenConnect](/configuration/endpoint/openconnect/#on_demand)

**3**:

ดู[ไฟล์แคช](/configuration/experimental/cache-file/#buffer_size)

#### 1.14.0

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.13

* ไคลเอนต์ iOS และ tvOS กลับมาให้ดาวน์โหลดบน [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) แล้ว **1**
* เพิ่มการรองรับไคลเอนต์และเซิร์ฟเวอร์ OpenVPN **2**
* เพิ่มการรองรับไคลเอนต์ OpenConnect **3**
* เพิ่มการรองรับโปรโตคอล Snell **4**
* เพิ่มการรองรับการส่งต่อที่ระดับ L3 และเพิ่ม bridge ขาออก **5**
* เพิ่มการรองรับเนมสเปซเครือข่าย **6**
* เปิดตัวบริการ sing-box API แดชบอร์ด และการควบคุมระยะไกล **7**
* เพิ่มคำสั่ง `api` **8**
* เพิ่มบริการ USB/IP **9**
* เพิ่มบริการ Hysteria Realm และรองรับการเชื่อมต่อข้าม NAT สำหรับ Hysteria2 **10**
* เพิ่มการเลียนแบบลายนิ้วมือ QUIC ของ Chrome โปรไฟล์ BBR การสุ่มช่วงเวลาเปลี่ยนพอร์ต และการพรางข้อมูลแบบ gecko สำหรับ Hysteria2 **11**
* เพิ่มการดำเนินการของกฎ DNS `evaluate` ฟิลด์จับคู่คำตอบ และการประเมินคำตอบ DNS แบบขนาน **12**
* ขณะนี้ `ip_version` และ `query_type` มีผลกับการค้นหา DNS ภายในด้วย **13**
* แก้ไขพฤติกรรมการจับคู่ rule-set ที่เดิมไม่ได้กำหนดไว้ชัดเจน **14**
* เพิ่มแคช DNS แบบ optimistic **15**
* เพิ่มตัวเลือกกำหนดเวลารอคำตอบ DNS **16**
* เพิ่มเซิร์ฟเวอร์ DNS mDNS และรายการกฎ DNS `preferred_by` **17**
* เพิ่มรายการกฎ `source_mac_address` และ `source_hostname` **18**
* อนุญาตให้ปรับโหมด DNS ของ TUN และดักรับ DNS ของอินเทอร์เฟซโดยค่าเริ่มต้น **19**
* เพิ่มตัวเลือกใหม่สำหรับ UDP NAT **20**
* เพิ่มการรองรับ `sniff` ในการจับคู่ล่วงหน้า **21**
* รวมไคลเอนต์ HTTP ให้ใช้รูปแบบเดียวกัน **22**
* ปรับพารามิเตอร์ของ HTTP/2 และ QUIC ให้ใช้รูปแบบเดียวกัน **23**
* ปรับโครงสร้างการรองรับ ACME ให้ใช้ระบบผู้ให้บริการใบรับรอง **24**
* เพิ่มผู้ให้บริการใบรับรอง Cloudflare Origin CA และ Tailscale **25**
* เพิ่มการปลอมแปลง TLS **26**
* เพิ่มเอนจิน TLS ของ Windows และ Apple รวมถึงเอนจิน HTTP ของ Apple **27**
* เพิ่มการรองรับเซิร์ฟเวอร์ Tailscale SSH และ Taildrop **28**
* เพิ่มการรองรับ JSON Schema **29**
* ให้ rule-set รองรับหลายแท็กและ `initial_path` **30**
* เพิ่มรายการ `package_name_regex` สำหรับกฎการกำหนดเส้นทาง กฎ DNS และกฎแบบไม่มีส่วนหัว
* เพิ่มรายการกฎ DNS `query_client_subnet` และ `query_dnssec` รวมถึงตัวเลือก `remove_client_subnet` สำหรับการดำเนินการของกฎ DNS
* เพิ่มตัวเลือกสำหรับกำหนดวิธีเข้ารหัส อัลกอริทึม MAC และอัลกอริทึมแลกเปลี่ยนคีย์สำหรับ SSH ขาออก
* เพิ่ม cloudflared ขาเข้า
* เพิ่มตัวเลือก TUN `include_mac_address` และ `exclude_mac_address`
* เพิ่มตัวเลือก TLS `handshake_timeout`
* เพิ่มตัวเลือก `listen_port` และ `accept_search_domain` สำหรับ Tailscale
* เก็บคอมเมนต์ไว้เมื่อจัดรูปแบบใหม่
* นำ[ฟีเจอร์ที่เลิกใช้แล้ว](/deprecated/)ออกตามที่ตกลงไว้
* เปิดตัว [sing-box for Desktop](/clients/desktop/) สำหรับ Windows และ Linux **31**
* เพิ่มรุ่นสำหรับ iOS ที่เจลเบรกแล้ว **32**
* Apple/Android/เดสก์ท็อป: เพิ่มการเติมข้อความอัตโนมัติในตัวแก้ไข JSON รายงานการใช้พลังงาน และการเข้ารหัสรายงานที่ส่งออก พร้อมปรับปรุงตัวอัปเดต
* เพิ่มช่องทางเผยแพร่ beta, testing และ oldstable สำหรับแพ็กเกจ Linux และ Docker **33**
* หยุดรองรับ go1.24 **34**
* อัปเดต quic-go เป็น v0.61.0
* อัปเดต gVisor เป็น 20260727.0
* อัปเดต Tailscale เป็น v1.102.1
* อัปเดต uTLS เป็น v1.8.7
* อัปเดต NaiveProxy เป็น v150.0.7871.63-2

**1**:

ย้ายไคลเอนต์บนแพลตฟอร์ม Apple ไปยังบัญชีนักพัฒนา Apple ใหม่แล้ว ขณะนี้ไคลเอนต์ iOS และ tvOS กลับมาให้ดาวน์โหลดบน App Store ในชื่อ sing-box MT ผู้ใช้รุ่นเดิมจาก App Store (sing-box VT) ต้องติดตั้งแอปใหม่

เนื่องจากข้อจำกัดด้านสิทธิ์ของแอป จึงไม่มี SFM บน macOS App Store อีกต่อไป ให้ใช้[รุ่นแยกต่างหาก](/clients/apple/#ดาวน์โหลด-เวอร์ชันสแตนด์อโลนสำหรับ-macos-download-macos-standalone-version)แทน โดยโปรไฟล์และการตั้งค่าจากแอปเดิมจะไม่โอนมาให้ ดู[การย้ายระบบ](/migration/#ย้ายข้อมูลไคลเอนต์สแตนด์อโลนสำหรับ-macos-migrate-the-macos-standalone-client-data)

**2**:

ปลายทางใหม่ [OpenVPN Client](/configuration/endpoint/openvpn-client/) และ [OpenVPN Server](/configuration/endpoint/openvpn-server/) ใช้ร่วมกับไคลเอนต์และเซิร์ฟเวอร์ OpenVPN มาตรฐานได้ รองรับโหมดคีย์คงที่ อัลกอริทึมเข้ารหัสและสร้างไดเจสต์แบบเดิม การตรวจสอบใบรับรองที่เข้ากันได้กับ OpenVPN รวมถึงตัวเลือกกำหนดที่อยู่ทันเนล การคำนวณ MSS ช่วงตรวจจับข้อมูลซ้ำ ตัวจับเวลา และการเจรจา TLS ใหม่ [เซิร์ฟเวอร์ DNS OpenVPN](/configuration/dns/server/openvpn/) ใหม่ใช้ตัวเลือก DNS ที่เซิร์ฟเวอร์ OpenVPN ส่งมา คุณยืนยันตัวตนของไคลเอนต์แบบโต้ตอบได้ผ่านไคลเอนต์แบบกราฟิกของ sing-box และ[แดชบอร์ด](https://github.com/SagerNet/sing-box-dashboard)

**3**:

ปลายทางใหม่ [OpenConnect Client](/configuration/endpoint/openconnect/) รองรับเซิร์ฟเวอร์ VPN ของ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure และ Juniper Network Connect พร้อมรองรับ SSO (single sign-on) สำหรับ AnyConnect เซสชันการยืนยันตัวตนที่มีอยู่ การยืนยันตัวตนแบบ OIDC Bearer การบีบอัดของ AnyConnect และการตรวจสอบโฮสต์ของ Fortinet ผ่าน [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ส่วน[เซิร์ฟเวอร์ DNS OpenConnect](/configuration/dns/server/openconnect/) ใหม่ใช้ตัวแปลงชื่อแบบ split-DNS ที่เซิร์ฟเวอร์ส่งมา คุณยืนยันตัวตนแบบโต้ตอบได้ผ่านไคลเอนต์แบบกราฟิกของ sing-box และ[แดชบอร์ด](https://github.com/SagerNet/sing-box-dashboard)

**4**:

Surge เชื่อว่าการปิดซอร์สและจำกัดการเผยแพร่จะช่วยปกปิด [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) ได้ แต่ในปี 2026 เรื่องนี้เป็นไปไม่ได้แล้ว Snell ยังมีข้อดีที่โปรโตคอลอื่นซึ่งสร้างทราฟฟิกแบบสุ่มไม่มี เช่น การมัลติเพล็กซ์ที่คงพฤติกรรมของ TCP ไว้ครบถ้วนและความหลากหลายของลักษณะทราฟฟิก เราจึง[พัฒนา Snell ด้วย Go](https://github.com/SagerNet/sing-snell) เพื่อไม่ให้ต้องออกแบบโปรโตคอลใหม่ โดยมีครบทุกฟีเจอร์ยกเว้นพร็อกซี QUIC ของ v5 ทำงานใกล้เคียงกับรุ่นทางการที่สุดและมีประสิทธิภาพอย่างน้อยเทียบเท่ากัน

ดู [Snell ขาเข้า](/configuration/inbound/snell/) และ [Snell ขาออก](/configuration/outbound/snell/)

**5**:

ต่อยอดจากการรองรับพร็อกซี ICMP ที่เพิ่มใน sing-box 1.13.0 ขณะนี้ส่งต่อทราฟฟิก TCP และ UDP จากขาเข้าระดับ L3 (TUN, WireGuard และ Tailscale) ไปยังปลายทาง WireGuard และ Tailscale ได้โดยตรงที่ระดับ L3 โดยไม่ต้องแปลงจาก L3 เป็น L4

ขาออก [`bridge`](/configuration/outbound/bridge/) ใหม่ทำหน้าที่เทียบเท่า `direct` ที่ระดับ L3 โดยส่งต่อทราฟฟิก L3 (TCP, UDP และ ICMP) จาก TUN หรือปลายทาง L3 อื่นออกทางอินเทอร์เฟซเครือข่ายโดยตรง ต้องใช้สิทธิ์ระดับสูงและใช้ได้บน Linux, macOS, Windows (ผ่าน WinDivert), Android ที่รูทแล้ว และ iOS ที่เจลเบรกแล้ว ทั้งยังใช้ร่วมกับรายการ [`preferred_by`](/configuration/route/rule/#preferred_by) ในกฎการกำหนดเส้นทางได้

ดู[การจับคู่ล่วงหน้า](/configuration/shared/pre-match/)

**6**:

ตัวเลือกใหม่ [`network_namespaces`](/configuration/network-namespace/) กำหนดเนมสเปซเครือข่าย Linux สำหรับขาเข้าและขาออก โดยอ้างอิงด้วยแท็กจากฟิลด์ [`netns`](/configuration/inbound/tun/#netns) ใหม่ของ tun และฟิลด์ `netns` ที่มีอยู่ใน [Listen](/configuration/shared/listen/#netns) และ [Dial](/configuration/shared/dial/#netns)

ประเภท [`unshare`](/configuration/network-namespace/unshare/) สร้างเนมสเปซเมื่อเริ่มทำงานโดยไม่ต้องใช้สิทธิ์รูท ทำให้ sing-box ที่ไม่มีสิทธิ์รูทสร้าง tun (รวมถึง `auto_route` และ `auto_redirect`) ในเนมสเปซที่เข้าใช้ได้ด้วย `nsenter`

**7**:

[บริการ sing-box API](/configuration/service/api/) ใหม่เป็นเซิร์ฟเวอร์ gRPC สำหรับติดตามและควบคุมอินสแตนซ์ sing-box ที่กำลังทำงาน โดยเปิดให้ใช้อินเทอร์เฟซเดียวกับที่ไคลเอนต์แบบกราฟิกใช้ในเครื่อง ครอบคลุมสถานะบริการ บันทึก กลุ่มขาออก (การเลือกและการทดสอบ URL) โหมด Clash การติดตามการเชื่อมต่อ และเครื่องมือต่างๆ เช่น การทดสอบคุณภาพเครือข่าย การทดสอบ STUN และการจัดการ Tailscale นอกจากนี้ยังดาวน์โหลด อัปเดต และให้บริการ [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) ผ่านตัวรับการเชื่อมต่อของบริการเองได้โดยตรงด้วยตัวเลือก [`dashboard`](/configuration/service/api/#dashboard)

ไคลเอนต์แบบกราฟิกควบคุมอินสแตนซ์ sing-box ระยะไกลที่เปิดบริการ API ได้แล้ว ส่วน [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) เป็นเว็บไคลเอนต์ใหม่สำหรับบริการ API ที่ให้ประสบการณ์ใช้งานแทบเหมือนกับไคลเอนต์แบบกราฟิก ใช้อินสแตนซ์สาธารณะได้ที่ <http://sing-box-dashboard.sagernet.org> (ทางลัด dash.sing-box.app)

**8**:

คำสั่งใหม่ `sing-box api` เป็นไคลเอนต์ CLI สำหรับ[บริการ API](/configuration/service/api/) ที่ใช้ทำงานได้เหมือนในไคลเอนต์แบบกราฟิกและแดชบอร์ด

**9**:

บริการใหม่ [เซิร์ฟเวอร์ USB/IP](/configuration/service/usbip-server/) และ[ไคลเอนต์ USB/IP](/configuration/service/usbip-client/) ใช้ส่งออกและนำเข้าอุปกรณ์ USB ผ่านโปรโตคอล [USB/IP](https://usbip.sourceforge.net/) โดยพัฒนาบนพื้นฐานของ [sing-usbip](https://github.com/SagerNet/sing-usbip) ที่เพิ่มการรองรับการเสียบและถอดอุปกรณ์ขณะทำงานและยังใช้ร่วมกับ USB/IP มาตรฐานได้ การส่งออกอุปกรณ์ในเครื่องที่ระบุไว้ในการกำหนดค่า (`provider: default`) ทำผ่าน CLI บน Linux, Windows และ macOS โดยต้องใช้สิทธิ์ระดับสูง (บน macOS ต้องใช้รุ่นที่คอมไพล์ด้วย CGO และปิด System Integrity Protection ด้วย) เมื่อใช้ `provider: dynamic` ไคลเอนต์แบบกราฟิกหรือ [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) จะส่งข้อมูลอุปกรณ์ให้ขณะทำงานผ่านบริการ API แทน

**10**:

[บริการ Hysteria Realm](/configuration/service/hysteria-realm/) ใหม่ทำหน้าที่เป็นจุดนัดพบสำหรับการเชื่อมต่อข้าม NAT ของ Hysteria2 โดยเซิร์ฟเวอร์ Hysteria2 ที่อยู่หลัง NAT ลงทะเบียนกับ realm ผ่านฟิลด์ [`realm`](/configuration/inbound/hysteria2/#realm) ใหม่ของขาเข้า และไคลเอนต์เชื่อมต่อผ่าน realm ด้วยฟิลด์ [`realm`](/configuration/outbound/hysteria2/#realm) ใหม่ของขาออก ส่วน [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) จำกัดการเชื่อมต่อกับ realm ให้ใช้ IP เวอร์ชันเดียว และ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) รักษาการแมปพอร์ต UDP บนเกตเวย์ภายในเครือข่ายผ่าน UPnP หรือ NAT-PMP

**11**:

ขณะนี้ไคลเอนต์ Hysteria2 เลียนแบบการจับมือ QUIC ของ Chrome โดยค่าเริ่มต้น ทำให้ระบุทราฟฟิกจากลายนิ้วมือของการจับมือได้ยากขึ้น เนื่องจาก Chrome ไม่ได้ประกาศว่ารองรับ Ed25519 การจับมือกับเซิร์ฟเวอร์ที่ใช้ใบรับรอง Ed25519 จึงล้มเหลว ดู [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)

นอกจากนี้ยังเพิ่ม [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) และ [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) รวมทั้งเพิ่ม `gecko` เป็นวิธีพรางทราฟฟิก QUIC แบบใหม่ควบคู่กับ `salamander` โดยกำหนด [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) และ [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) ได้

**12**:

ฟิลด์จับคู่คำตอบ ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) และ [`response_extra`](/configuration/dns/rule/#response_extra)) ใช้จับคู่คำตอบ DNS ที่ประเมินแล้ว โดยเปิดใช้ผ่านฟิลด์ใหม่ [`match_response`](/configuration/dns/rule/#match_response) และรับค่าจากการดำเนินการของกฎ DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) ที่ทำงานก่อนหน้า ทั้งยังส่งคำตอบที่ประเมินแล้วกลับได้โดยตรงด้วยการดำเนินการ [`respond`](/configuration/dns/rule_action/#respond)

`evaluate` กำหนด `tag` ให้แต่ละคำตอบได้ จึงเก็บคำตอบที่ประเมินแล้วไว้พร้อมกันได้หลายรายการและเลือกผ่านกฎ `match_response` ที่ระบุแท็ก ฟิลด์ใหม่ [`race`](/configuration/dns/rule_action/#race) ให้กฎที่ขึ้นกับคำตอบแข่งขันกันแบบขนาน โดยใช้กฎแรกที่ตรงเงื่อนไขและยกเลิกคำค้นที่เหลือ ตัวเลือก `speculative` เริ่มคำค้น `evaluate` และ `route` ได้ขณะที่กฎที่แข่งขันกันยังรอผลอยู่

จึงเลิกใช้ฟิลด์ตัวกรองที่อยู่แบบเดิมในกฎ DNS (`ip_cidr` และ `ip_is_private` ที่ไม่มี `match_response`) ตัวเลือก `strategy` แบบเดิมของการดำเนินการของกฎ DNS และรายการกฎ DNS `rule_set_ip_cidr_accept_empty` แบบเดิม โดยจะลบทั้งสามส่วนใน sing-box 1.16.0 ดู[การย้ายระบบ](/migration/#ย้ายฟิลด์ตัวกรองที่อยู่ไปเป็นการจับคู่การตอบกลับ-migrate-address-filter-fields-to-response-matching)

**13**:

ขณะนี้ `ip_version` และ `query_type` ในกฎ DNS รวมถึง `query_type` ใน rule-set ที่อ้างอิง มีผลทุกครั้งที่ประเมินกฎ DNS รวมถึงการจับคู่จากการแปลงชื่อโดเมนภายในที่ไม่ได้ระบุเซิร์ฟเวอร์ DNS เฉพาะ (เช่น การดำเนินการของกฎการกำหนดเส้นทาง `resolve` ที่ไม่ได้ตั้งค่า `server`) ไม่รองรับการใช้ฟิลด์เหล่านี้ร่วมกับฟิลด์ DNS แบบเดิมที่เลิกใช้ในข้อ **12** ภายในการกำหนดค่า DNS เดียวกันอีกต่อไป และระบบจะปฏิเสธการกำหนดค่าดังกล่าวเมื่อเริ่มทำงาน ดู[การย้ายระบบ](/migration/#การเปลี่ยนแปลงพฤติกรรมของ-ip_version-และ-query_type-ในกฎ-dns-ip_version-and-query_type-behavior-changes-in-dns-rules)

**14**:

ที่ผ่านมาคำอธิบายการจับคู่ rule-set ระบุเสมอว่าเป็นการจับคู่แบบรวม โดยถือว่าฟิลด์ของกฎใน rule-set รวมอยู่ในกฎที่อ้างอิงถึง แต่คำอธิบายนี้เข้าใจได้ง่ายก็ต่อเมื่อ rule-set มีเพียงกฎ `default` หนึ่งข้อที่ไม่มี `invert` ขณะนี้การจับคู่แบบรวมจึงใช้เฉพาะกรณีนี้ ส่วน rule-set อื่นที่อ้างอิงจะจับคู่แบบ `other field` ซึ่งจะตรงเงื่อนไขเมื่อกฎใดกฎหนึ่งตรงเงื่อนไขด้วยตัวเอง เนื่องจากพฤติกรรมเดิมในกรณีที่แก้ไขนั้นแทบไม่มีข้อกำหนดชัดเจน ขัดกับความเข้าใจทั่วไปและเข้าใจยาก เราจึงไม่ถือว่าการเปลี่ยนแปลงนี้ทำให้เสียความเข้ากันได้ ยกเว้นการกำหนดค่าที่ทำงานได้โดยผู้เขียนเองก็ไม่เข้าใจเหตุผล

**15**:

แคช DNS แบบ optimistic ส่งคำตอบที่หมดอายุในแคชกลับทันทีพร้อมกับอัปเดตข้อมูลในเบื้องหลัง ช่วยลดเวลารอในกรณีที่คำค้นซ้ำใช้เวลานาน เปิดใช้ด้วย [`optimistic`](/configuration/dns/#optimistic) ในตัวเลือก DNS และเก็บข้อมูลข้ามการรีสตาร์ตได้ด้วยตัวเลือกไฟล์แคชใหม่ [`store_dns`](/configuration/experimental/cache-file/#store_dns) นอกจากนี้ยังกำหนดฟิลด์ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) แยกตามคำค้นได้ในการดำเนินการของกฎ DNS และการดำเนินการของกฎการกำหนดเส้นทาง `resolve`

จึงเลิกใช้ตัวเลือก DNS `independent_cache` และตัวเลือกไฟล์แคช `store_rdrc` (ใช้ `store_dns` แทน) โดยจะลบทั้งสองตัวเลือกใน sing-box 1.16.0 ดู[การย้ายระบบ](/migration/#ย้ายแคช-dns-แบบอิสระ-migrate-independent-dns-cache)

**16**:

เพิ่ม [`dns.timeout`](/configuration/dns/#timeout) โดยกำหนดค่าทับแยกตามคำค้นได้ผ่าน[การดำเนินการของกฎ DNS](/configuration/dns/rule_action/#timeout) และ[การดำเนินการของกฎการกำหนดเส้นทาง `resolve`](/configuration/route/rule_action/#timeout) รวมถึงเพิ่มฟิลด์ `timeout` ใน [`domain_resolver`](/configuration/shared/dial/#domain_resolver)

**17**:

[เซิร์ฟเวอร์ DNS mDNS](/configuration/dns/server/mdns/) ใหม่ส่งคำค้นแบบมัลติคาสต์ในเครือข่ายภายใน ส่วน[เซิร์ฟเวอร์ DNS ในเครื่อง](/configuration/dns/server/local/) ที่ใช้เป็นค่าเริ่มต้นยังแปลง `*.local.` และโซนย้อนกลับสำหรับ IPv4/IPv6 แบบ link-local ได้ด้วย ตัวเลือกใหม่ [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ใช้ข้อมูลจาก[ตัวแปลงข้อมูลอุปกรณ์ใกล้เคียง](/configuration/shared/neighbor/)ตอบคำค้นชื่อโฮสต์ที่มีป้ายกำกับเดียว

รายการกฎ DNS ใหม่ [`preferred_by`](/configuration/dns/rule/#preferred_by) จับคู่โดเมนที่เซิร์ฟเวอร์ DNS ในรายการถือว่าเป็นชื่อที่ควรจัดการก่อน โดยรองรับเซิร์ฟเวอร์ประเภท `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` และ `resolved`

**18**:

เพิ่มรายการกฎสำหรับจับคู่อุปกรณ์ LAN ด้วยที่อยู่ MAC และชื่อโฮสต์ผ่าน[การแปลงข้อมูลอุปกรณ์ใกล้เคียง](/configuration/shared/neighbor/) รองรับบน Linux และ macOS รวมถึงในไคลเอนต์แบบกราฟิกบน Android และ macOS

ดู[กฎการกำหนดเส้นทาง](/configuration/route/rule/#source_mac_address) และ[กฎ DNS](/configuration/dns/rule/#source_mac_address)

**19**:

เพิ่ม [`dns_mode`](/configuration/inbound/tun/#dns_mode) และ [`dns_address`](/configuration/inbound/tun/#dns_address) ใน TUN ขาเข้า ขณะนี้โหมด `hijack` ซึ่งเป็นค่าเริ่มต้นจะตั้งค่า DNS ของอินเทอร์เฟซด้วยกลไกของแพลตฟอร์ม (`systemd-resolved` บน Linux และ DNS แยกตามอินเทอร์เฟซบน Windows และ Apple) พร้อมตั้งค่าการดักรับ DNS ระดับแพลตฟอร์ม (กฎ `iproute2` บน Linux, DNAT ของ nftables เมื่อเปิด `auto_redirect` และตัวกรอง WFP บน Windows เมื่อเปิด `strict_route`)

**20**:

ฟิลด์ใหม่ของ [UDP NAT](/configuration/shared/udp-nat/) ได้แก่ [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) และ [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) ใช้กำหนดพฤติกรรมการแมปและการกรองของ NAT รวมถึงจำนวนเซสชัน UDP NAT สูงสุดสำหรับ TUN และ TProxy ขาเข้า และปลายทาง WireGuard

**21**:

ขณะนี้ใช้การดำเนินการ `sniff` ในการจับคู่ล่วงหน้าสำหรับการเชื่อมต่อ UDP ได้แล้ว

ดู[การจับคู่ล่วงหน้า](/configuration/shared/pre-match/#sniff)

**22**:

ตัวเลือกระดับบนสุดใหม่ [`http_clients`](/configuration/shared/http-client/) กำหนดไคลเอนต์ HTTP ที่นำกลับมาใช้ซ้ำได้ (เอนจิน เวอร์ชัน ตัวเชื่อมต่อ การตั้งค่า TLS และพารามิเตอร์ HTTP/2 และ QUIC) ส่วนประกอบที่ส่งคำขอ HTTP ออกไป ได้แก่ rule-set ระยะไกล ผู้ให้บริการใบรับรอง ACME และ Cloudflare Origin CA รวมถึง `verify_client_url` ของ DERP ขณะนี้ระบุออบเจ็กต์ไคลเอนต์ HTTP แบบอินไลน์หรือแท็กของรายการ `http_clients` ได้แทนฟิลด์ dial และ TLS ที่เคยระบุในแต่ละส่วน

[`route.default_http_client`](/configuration/route/#default_http_client) เลือกไคลเอนต์เริ่มต้นสำหรับ rule-set ระยะไกล เลิกใช้วิธีสำรองแบบเดิม (ใช้ขาออกเริ่มต้นเมื่อ `http_clients` ว่างทั้งหมด) และจะลบออกใน sing-box 1.16.0 พร้อมกับตัวเลือก `download_detour` แบบเดิมของ rule-set ระยะไกล

**23**:

ขณะนี้ขาออกที่ใช้ QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) และไคลเอนต์ HTTP ที่ใช้ HTTP/2 หรือ HTTP/3 ใช้พารามิเตอร์ [HTTP/2](/configuration/shared/http2/) และ [QUIC](/configuration/shared/quic/) ร่วมกัน

จึงเลิกใช้ฟิลด์ปรับแต่ง Hysteria v1 ได้แก่ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` และ `disable_mtu_discovery` โดยจะลบออกใน sing-box 1.16.0

**24**:

เลิกใช้ตัวเลือก ACME แบบอินไลน์ใน TLS แล้ว ให้ใช้ระบบ[ผู้ให้บริการใบรับรอง](/configuration/shared/certificate-provider/)แทน โดยอ้างอิงผ่านฟิลด์ TLS ใหม่ [`certificate_provider`](/configuration/shared/tls/#certificate_provider) ผู้ให้บริการ [ACME](/configuration/shared/certificate-provider/acme/) เพิ่มตัวเลือก `account_key`, `key_type`, `profile` (รวมถึงใบรับรองสำหรับที่อยู่ IP) และ `http_client` ส่วนผู้ให้บริการ [DNS-01 Challenge](/configuration/shared/dns01_challenge/) เพิ่มตัวเลือก `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` และ `override_domain` ดู[การย้ายระบบ](/migration/#ย้าย-acme-แบบอินไลน์ไปยังผู้ให้บริการใบรับรอง-migrate-inline-acme-to-certificate-provider)

**25**:

ดู [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) และ [Tailscale](/configuration/shared/certificate-provider/tailscale/)

**26**:

เพิ่มฟิลด์ [`spoof`](/configuration/shared/tls/#spoof) และ [`spoof_method`](/configuration/shared/tls/#spoof_method) ใน TLS ขาออก รวมถึงฟิลด์ [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ในการดำเนินการของกฎการกำหนดเส้นทาง เมื่อเปิดใช้ ระบบจะส่ง ClientHello ปลอมที่มี SNI ในรายการอนุญาตก่อนการจับมือจริง เพื่อให้อุปกรณ์กลางที่กรอง SNI เข้าใจว่าเป็นชื่อที่อนุญาต บน Linux และ macOS ต้องมีสิทธิ์ `CAP_NET_RAW` + `CAP_NET_ADMIN` หรือรูท ส่วน Windows ต้องมีสิทธิ์ผู้ดูแลระบบ (ไม่รองรับ ARM64)

**27**:

ค่าใหม่ `windows` ของ [`engine`](/configuration/shared/tls/#engine) ใน TLS ขาออก ทำให้การจับมือ TLS ใช้ Schannel ผ่าน SSPI บน Windows บิลด์ 17763 ขึ้นไป

ค่าใหม่ `apple` ของ `engine` ใน TLS ขาออก ทำให้การจับมือ TLS ใช้ `Network.framework` ส่วนค่าใหม่ `apple` ของ [`engine` ของไคลเอนต์ HTTP](/configuration/shared/http-client/#engine) ทำให้ส่งคำขอ HTTP ผ่าน `NSURLSession`

**28**:

ฟิลด์ใหม่ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) เปิดเซิร์ฟเวอร์ Tailscale SSH ที่พอร์ต 22 ของ tailnet โดยควบคุมการเข้าถึงด้วย SSH ACL ในคอนโซลผู้ดูแลระบบ Tailscale

ขณะนี้ปลายทาง [Tailscale](/configuration/endpoint/tailscale/) รองรับ [Taildrop](https://tailscale.com/kb/1106/taildrop) ด้วย โดยเก็บไฟล์ที่ได้รับไว้ในไดเรกทอรีที่กำหนดด้วย [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) คุณส่งและจัดการไฟล์ได้ผ่านไคลเอนต์แบบกราฟิก แดชบอร์ด หรือคำสั่ง `sing-box api`

**29**:

ขณะนี้ sing-box มี [JSON Schema](/configuration/schema/) สำหรับการกำหนดค่า ช่วยเติมข้อความอัตโนมัติและตรวจสอบความถูกต้องในตัวแก้ไขที่รองรับ ใช้ฟิลด์ระดับบนสุดใหม่ `$schema` เพื่อเลือกสคีมาที่เผยแพร่พร้อมเอกสาร หรือใช้คำสั่งใหม่ `sing-box schema` เพื่อสร้างสคีมาที่ตรงกับไบนารีปัจจุบันและ build tag ที่ใช้

**30**:

ขณะนี้ฟิลด์ [`tag`](/configuration/rule-set/#tag) ของ rule-set รับรายการแท็กเพื่อกำหนด rule-set หลายชุดที่ใช้ตัวเลือกอื่นร่วมกันได้ในครั้งเดียว โดยแทนที่ตัวยึดตำแหน่ง `{tag}` ใน `path` หรือ `url` ด้วยแต่ละแท็ก ตัวเลือกใหม่ [`initial_path`](/configuration/rule-set/#initial_path) ระบุเนื้อหาเริ่มต้นให้ rule-set ระยะไกล

**31**:

ไคลเอนต์ใหม่ [sing-box for Desktop](/clients/desktop/) ให้ประสบการณ์ใช้งานเทียบเท่าไคลเอนต์แบบกราฟิกมาตรฐานอื่นของ sing-box ใช้ได้บน Windows 10+ (x64 / x86 / arm64) และ Linux (x64 / arm64 / armv7l) ดาวน์โหลดได้จาก [GitHub Releases](https://github.com/SagerNet/sing-box/releases)

**32**:

ไคลเอนต์ [sing-box for Apple](/clients/apple/) บน iOS มีรุ่นใหม่สำหรับอุปกรณ์ที่เจลเบรกแล้ว ดาวน์โหลดเป็นไฟล์ `.deb` สำหรับ iOS 15.0+ ที่เจลเบรกแบบ rootless ได้จาก [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) รุ่นนี้เปิด[เซิร์ฟเวอร์ Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) บนอุปกรณ์และรองรับ[การจับคู่โปรเซส](/configuration/route/rule/#process_name)ในกฎการกำหนดเส้นทางและกฎ DNS ได้ ซึ่งต่างจากรุ่น App Store และ TestFlight

**33**:

ขณะนี้เผยแพร่แพ็กเกจ Linux และอิมเมจ Docker ผ่าน 4 ช่องทาง ได้แก่ `sing-box` / `latest` (รุ่นเสถียร), `sing-box-beta` / `latest-beta` (รุ่นก่อนเผยแพร่ของสายเสถียร), `sing-box-testing` / `latest-testing` (สาขาทดสอบ) และ `sing-box-oldstable` / `latest-oldstable` (สาขาเสถียรก่อนหน้า)

**34**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.14.0 จึงต้องใช้ Go 1.25 ขึ้นไป

#### 1.14.0-rc.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.21

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-rc.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.20

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-rc.2

* ย้ายไคลเอนต์บนแพลตฟอร์ม Apple ไปยังบัญชีนักพัฒนา Apple ใหม่ **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

สำหรับไคลเอนต์ macOS รุ่นแยกต่างหาก โปรไฟล์และการตั้งค่าจะไม่โอนมาให้ ดู[การย้ายระบบ](/migration/#ย้ายข้อมูลไคลเอนต์สแตนด์อโลนสำหรับ-macos-migrate-the-macos-standalone-client-data)

#### 1.14.0-rc.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.19

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-beta.16

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-beta.15

* เพิ่มคำสั่ง `api` **1**
* เพิ่มการรองรับ Taildrop **2**
* เพิ่มตัวเลือก `listen_port` ให้ปลายทาง Tailscale
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

คำสั่งใหม่ `sing-box api` เป็นไคลเอนต์ CLI สำหรับ[บริการ API](/configuration/service/api/) ที่ใช้ทำงานได้เหมือนในไคลเอนต์แบบกราฟิกและแดชบอร์ด

**2**:

ขณะนี้ปลายทาง [Tailscale](/configuration/endpoint/tailscale/) รองรับ [Taildrop](https://tailscale.com/kb/1106/taildrop) ซึ่งเป็นฟีเจอร์แชร์ไฟล์ของ Tailscale โดยเก็บไฟล์ที่ได้รับในไดเรกทอรีที่กำหนดด้วยตัวเลือกใหม่ [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (ค่าเริ่มต้นคือ `Taildrop`) คุณส่งและจัดการไฟล์ได้ผ่านไคลเอนต์แบบกราฟิก แดชบอร์ด หรือคำสั่งใหม่ `sing-box api`

#### 1.14.0-beta.14

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.18

* อัปเดต naiveproxy เป็น v150.0.7871.63-1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-beta.10

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-beta.7

* เพิ่มการเลียนแบบลายนิ้วมือ QUIC ของ Chrome สำหรับ Hysteria2 **1**
* อัปเดต quic-go เป็น v0.61.0
* อัปเดต tailscale เป็น v1.102.1
* อัปเดต gvisor เป็น 20260727.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ไคลเอนต์ Hysteria2 เลียนแบบการจับมือ QUIC ของ Chrome โดยค่าเริ่มต้น ทำให้ระบุทราฟฟิกจากลายนิ้วมือของการจับมือได้ยากขึ้น เนื่องจาก Chrome ไม่ได้ประกาศว่ารองรับ Ed25519 การจับมือกับเซิร์ฟเวอร์ที่ใช้ใบรับรอง Ed25519 จึงล้มเหลว ดู [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot)

#### 1.14.0-beta.5

* นำข้อมูลเมตาของไคลเอนต์ออกจากคำขอ AnyTLS โดยค่าเริ่มต้น **1**
* อัปเดต naiveproxy เป็น v150.0.7871.63-1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เราพบว่าไคลเอนต์ AnyTLS อัปโหลดข้อมูลเมตาที่**เซิร์ฟเวอร์โอเพนซอร์สไม่ได้ใช้** และมีรายงานว่าผู้ให้บริการบางรายนำข้อมูลนี้ไปสร้างโปรไฟล์และเลือกปฏิบัติต่อผู้ใช้ ขณะนี้เราจึงเว้นค่านี้ว่างไว้โดยค่าเริ่มต้นและให้คุณปรับแต่งได้ ดู[ข้อมูลเมตาของไคลเอนต์ AnyTLS](/manual/misc/anytls-client-metadata/)

#### 1.13.16

* นำข้อมูลเมตาของไคลเอนต์ออกจากคำขอ AnyTLS โดยค่าเริ่มต้น **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เราพบว่าไคลเอนต์ AnyTLS อัปโหลดข้อมูลเมตาที่**เซิร์ฟเวอร์โอเพนซอร์สไม่ได้ใช้** และมีรายงานว่าผู้ให้บริการบางรายนำข้อมูลนี้ไปสร้างโปรไฟล์และเลือกปฏิบัติต่อผู้ใช้ ขณะนี้เราจึงเว้นค่านี้ว่างไว้โดยค่าเริ่มต้นและให้คุณปรับแต่งได้ ดู[ข้อมูลเมตาของไคลเอนต์ AnyTLS](/manual/misc/anytls-client-metadata/)

#### 1.14.0-beta.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.15

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-beta.2

* เพิ่มการรองรับ [JSON Schema](/configuration/schema/) **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ sing-box มี JSON Schema สำหรับการกำหนดค่า ช่วยเติมข้อความอัตโนมัติและตรวจสอบความถูกต้องในตัวแก้ไขที่รองรับ ใช้ฟิลด์ระดับบนสุดใหม่ `$schema` เพื่อเลือกสคีมาที่เผยแพร่พร้อมเอกสาร หรือใช้คำสั่งใหม่ `sing-box schema` เพื่อสร้างสคีมาที่ตรงกับไบนารีปัจจุบันและ build tag ที่ใช้

นอกจากนี้เรายังปรับปรุงการใช้งานตัวแก้ไข JSON ในไคลเอนต์แบบกราฟิกบน macOS, Android, Windows และ Linux พร้อมเพิ่มการเติมข้อความอัตโนมัติตามสคีมา

#### 1.14.0-beta.1

* แก้ไขพฤติกรรมการจับคู่ rule-set ที่เดิมไม่ได้กำหนดไว้ชัดเจน **1**
* เพิ่มการรองรับการประเมินคำตอบ DNS แบบขนาน **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ที่ผ่านมาคำอธิบายการจับคู่ rule-set ระบุเสมอว่าเป็นการจับคู่แบบรวม โดยถือว่าฟิลด์ของกฎใน rule-set รวมอยู่ในกฎที่อ้างอิงถึง แต่คำอธิบายนี้เข้าใจได้ง่ายก็ต่อเมื่อ rule-set มีเพียงกฎ `default` หนึ่งข้อที่ไม่มี `invert` ขณะนี้การจับคู่แบบรวมจึงใช้เฉพาะกรณีนี้ ส่วน rule-set อื่นที่อ้างอิงจะจับคู่แบบ `other field` ซึ่งจะตรงเงื่อนไขเมื่อกฎใดกฎหนึ่งตรงเงื่อนไขด้วยตัวเอง เนื่องจากพฤติกรรมเดิมในกรณีที่แก้ไขนั้นแทบไม่มีข้อกำหนดชัดเจน ขัดกับความเข้าใจทั่วไปและเข้าใจยาก เราจึงไม่ถือว่าการเปลี่ยนแปลงนี้ทำให้เสียความเข้ากันได้ ยกเว้นการกำหนดค่าที่ทำงานได้โดยผู้เขียนเองก็ไม่เข้าใจเหตุผล

**2**:

ขณะนี้การดำเนินการ [`evaluate`](/configuration/dns/rule_action/#evaluate) กำหนด `tag` ให้แต่ละคำตอบได้ จึงเก็บคำตอบที่ประเมินแล้วไว้พร้อมกันได้หลายรายการและเลือกผ่านกฎ [`match_response`](/configuration/dns/rule/#match_response) ที่ระบุแท็ก ฟิลด์ใหม่ [`race`](/configuration/dns/rule_action/#race) ให้กฎที่ขึ้นกับคำตอบแข่งขันกันแบบขนาน โดยใช้กฎแรกที่ตรงเงื่อนไขและยกเลิกคำค้นที่เหลือ ตัวเลือกใหม่ `speculative` เริ่มคำค้น `evaluate` และ `route` ได้ขณะที่กฎที่แข่งขันกันยังรอผลอยู่ ช่วยลดเวลารอแต่อาจมีคำค้นที่ไม่ได้นำผลมาใช้

#### 1.14.0-alpha.50

* ปรับปรุงการใช้งาน OpenVPN ร่วมกับระบบอื่น **1**
* ปรับปรุงการใช้งาน OpenConnect ร่วมกับระบบอื่น **2**
* เพิ่มการรองรับการตรวจสอบโฮสต์ของ Fortinet **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ไคลเอนต์และเซิร์ฟเวอร์ OpenVPN ใช้ร่วมกับระบบที่ติดตั้งอยู่แล้วได้มากขึ้นด้วยโหมดคีย์คงที่ อัลกอริทึมเข้ารหัสและสร้างไดเจสต์แบบเดิมที่เพิ่มเข้ามา และการตรวจสอบวัตถุประสงค์ของใบรับรอง การใช้คีย์ การใช้คีย์แบบขยาย และโปรไฟล์ใบรับรองให้เข้ากันได้กับ OpenVPN นอกจากนี้ยังรองรับตัวเลือก OpenVPN เพิ่มเติมสำหรับการกำหนดที่อยู่ทันเนล การคำนวณ MSS ช่วงตรวจจับข้อมูลซ้ำ ตัวจับเวลา และการเจรจา TLS ใหม่ [เซิร์ฟเวอร์ DNS OpenVPN](/configuration/dns/server/openvpn/) ใหม่ใช้ตัวเลือก DNS ทั้งแบบใหม่และแบบเดิมที่เซิร์ฟเวอร์ OpenVPN ส่งมาได้ ส่วนเซิร์ฟเวอร์ sing-box ก็ส่งได้ทั้งสองแบบ

**2**:

ขณะนี้ไคลเอนต์ OpenConnect รองรับเซสชันการยืนยันตัวตนที่มีอยู่ การยืนยันตัวตนแบบ OIDC Bearer ฟิลด์เพิ่มเติมสำหรับแพลตฟอร์มและข้อมูลประจำตัวบนมือถือของ AnyConnect การบีบอัดของ AnyConnect และการควบคุม MTU, DPD ระยะเวลาก่อนเชื่อมต่อใหม่ TCP keep alive ความเชื่อถือ TLS และการตรึงใบรับรอง [เซิร์ฟเวอร์ DNS OpenConnect](/configuration/dns/server/openconnect/) ใหม่ใช้ตัวแปลงชื่อแบบ split-DNS ที่เซิร์ฟเวอร์ส่งมาได้ และเมื่อเปิดใช้ก็ใช้ตัวแปลงชื่อทั่วไปที่เซิร์ฟเวอร์ส่งมาได้ด้วย

**3**:

ขณะนี้ปลายทาง [OpenConnect Client](/configuration/endpoint/openconnect/) ส่งผลการตรวจสอบโฮสต์ของ Fortinet ได้ด้วยตัวเลือกใหม่ [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check)

#### 1.14.0-alpha.48

* เพิ่มการรองรับ SSO สำหรับ AnyConnect **1**
* ให้[แอปไคลเอนต์เดสก์ท็อป](/clients/desktop/) รองรับ Linux **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ปลายทาง [OpenConnect Client](/configuration/endpoint/openconnect/) รองรับการยืนยันตัวตนแบบ SSO (single sign-on) สำหรับเซิร์ฟเวอร์ Cisco AnyConnect ผ่านไคลเอนต์แบบกราฟิกของ sing-box

**2**:

ขณะนี้ดาวน์โหลดไคลเอนต์ [sing-box for Desktop](/clients/desktop/) สำหรับ Linux (x64 / arm64 / armv7l) ได้จาก [GitHub Releases](https://github.com/SagerNet/sing-box/releases)

#### 1.14.0-alpha.47

* เพิ่มการรองรับไคลเอนต์และเซิร์ฟเวอร์ OpenVPN **1**
* เพิ่มการรองรับไคลเอนต์ OpenConnect **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ปลายทางใหม่ [OpenVPN Client](/configuration/endpoint/openvpn-client/) และ [OpenVPN Server](/configuration/endpoint/openvpn-server/) ใช้ร่วมกับไคลเอนต์และเซิร์ฟเวอร์ OpenVPN มาตรฐานได้ คุณยืนยันตัวตนของไคลเอนต์แบบโต้ตอบได้ผ่านไคลเอนต์แบบกราฟิกของ sing-box และ[แดชบอร์ด](https://github.com/SagerNet/sing-box-dashboard)

**2**:

ปลายทางใหม่ [OpenConnect Client](/configuration/endpoint/openconnect/) รองรับเซิร์ฟเวอร์ VPN ของ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure และ Juniper Network Connect คุณยืนยันตัวตนแบบโต้ตอบได้ผ่านไคลเอนต์แบบกราฟิกของ sing-box และ[แดชบอร์ด](https://github.com/SagerNet/sing-box-dashboard)

#### 1.14.0-alpha.46

* ให้ rule-set รองรับหลายแท็ก **1**
* เพิ่มตัวเลือกใหม่สำหรับ UDP NAT **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ฟิลด์ [`tag`](/configuration/rule-set/#tag) ของ rule-set รับรายการแท็กเพื่อกำหนด rule-set หลายชุดที่ใช้ตัวเลือกอื่นร่วมกันได้ในครั้งเดียว โดยแทนที่ตัวยึดตำแหน่ง `{tag}` ใน `path` หรือ `url` ด้วยแต่ละแท็ก

**2**:

ฟิลด์ใหม่ของ [UDP NAT](/configuration/shared/udp-nat/) ได้แก่ [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) และ [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) ใช้กำหนดพฤติกรรมการแมปและการกรองของ NAT รวมถึงจำนวนเซสชัน UDP NAT สูงสุดสำหรับ TUN และ TProxy ขาเข้า และปลายทาง WireGuard

#### 1.14.0-alpha.45

* ปรับปรุงแอปไคลเอนต์ Windows **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้[ไคลเอนต์ Windows](/clients/desktop/) มีตัวอัปเดต รองรับการแชร์โปรไฟล์ sing-box และไฟล์ JSON ผ่านระบบแชร์ของ Windows และแก้ไขเทอร์มินัล Tailscale SSH แล้ว ในไคลเอนต์แบบกราฟิก [เซิร์ฟเวอร์ Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) เปิดเซสชันให้ผู้ใช้ในเครื่องคนใดก็ได้ ขณะที่ไคลเอนต์บรรทัดคำสั่งยังคงจำกัดเฉพาะผู้ใช้ที่เรียกใช้ sing-box นอกจากนี้ระบบจะปฏิเสธการกำหนดค่าที่ใช้สิทธิ์ซึ่งไม่เกี่ยวข้องกับระบบเครือข่ายโดยค่าเริ่มต้น และมีโหมดไม่ปลอดภัยให้เลือกใช้เพื่ออนุญาตการกำหนดค่าเหล่านี้

#### 1.14.0-alpha.44

* เปิดตัว[แอปไคลเอนต์ Windows ใหม่](/clients/desktop/)ของเรา **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

[ไคลเอนต์ Windows](/clients/desktop/) ใหม่ให้ประสบการณ์ใช้งานเทียบเท่าไคลเอนต์แบบกราฟิกมาตรฐานอื่นของ sing-box ใช้ได้บน Windows 10+ (x64 / x86 / arm64) และดาวน์โหลดตัวติดตั้งได้จาก [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`)

#### 1.14.0-alpha.43

* เพิ่มการรองรับเนมสเปซเครือข่าย **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ตัวเลือกใหม่ [`network_namespaces`](/configuration/network-namespace/) กำหนดเนมสเปซเครือข่าย Linux สำหรับขาเข้าและขาออก โดยอ้างอิงด้วยแท็กจากฟิลด์ [`netns`](/configuration/inbound/tun/#netns) ใหม่ของ tun และฟิลด์ `netns` ที่มีอยู่ใน [Listen](/configuration/shared/listen/#netns) และ [Dial](/configuration/shared/dial/#netns)

ประเภท [`unshare`](/configuration/network-namespace/unshare/) สร้างเนมสเปซเมื่อเริ่มทำงานโดยไม่ต้องใช้สิทธิ์รูท ทำให้ sing-box ที่ไม่มีสิทธิ์รูทสร้าง tun (รวมถึง `auto_route` และ `auto_redirect`) ในเนมสเปซที่เข้าใช้ได้ด้วย `nsenter`

#### 1.14.0-alpha.42

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.41

* เพิ่ม bridge สำหรับ Windows **1**
* เพิ่มการรองรับ `preferred_by` สำหรับ bridge **2**
* เพิ่มการจำกัดเวอร์ชัน IP สำหรับ realm ของ Hysteria2 **3**
* เพิ่มการแมปพอร์ตสำหรับ realm ของ Hysteria2 **4**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ใช้ขาออก [`bridge`](/configuration/outbound/bridge/) บน Windows ได้ผ่าน WinDivert โดยต้องมีสิทธิ์ผู้ดูแลระบบ

**2**:

ขณะนี้ขาออก [`bridge`](/configuration/outbound/bridge/) ใช้ร่วมกับรายการ [`preferred_by`](/configuration/route/rule/#preferred_by) ในกฎการกำหนดเส้นทางได้ แนะนำให้ใช้ `preferred_by` เป็นเงื่อนไขคัดกรองในกฎ `route` เพราะจะจับคู่เฉพาะใน[การจับคู่ล่วงหน้า](/configuration/shared/pre-match/)และไม่นับที่อยู่ภายในเครื่องที่กำหนดเส้นทางไม่ได้

**3**:

ฟิลด์ใหม่ [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ของขาเข้าและขาออกจำกัดการเชื่อมต่อกับ realm (STUN การเจาะช่อง NAT และเส้นทาง QUIC ที่ได้) ให้ใช้ IP เวอร์ชันเดียว

**4**:

ฟิลด์ใหม่ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ของขาเข้าและขาออกรักษาการแมปพอร์ต UDP บนเกตเวย์ภายในผ่าน UPnP หรือ NAT-PMP ช่วยให้เจาะช่อง NAT ได้เสถียรขึ้นเมื่ออยู่หลังเกตเวย์ที่รองรับ

#### 1.14.0-alpha.40

* เพิ่ม bridge ขาออก **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขาออก `bridge` ใหม่ทำหน้าที่เทียบเท่า `direct` ที่ระดับ L3 โดยส่งต่อทราฟฟิก L3 (TCP, UDP และ ICMP) จาก TUN หรือปลายทาง L3 อื่นออกทางอินเทอร์เฟซเครือข่ายโดยตรง โดยไม่ต้องแปลงจาก L3 เป็น L4 ต้องใช้สิทธิ์ระดับสูงและใช้ได้บน Linux, macOS, Android ที่รูทแล้ว และ iOS ที่เจลเบรกแล้ว

ดู [Bridge](/configuration/outbound/bridge/)

#### 1.14.0-alpha.39

* เพิ่มการรองรับการส่งต่อที่ระดับ L3 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ต่อยอดจากการรองรับพร็อกซี ICMP ที่เพิ่มใน sing-box 1.13.0 ขณะนี้ส่งต่อทราฟฟิก TCP และ UDP จากขาเข้าระดับ L3 (TUN, WireGuard และ Tailscale) ไปยังปลายทาง WireGuard และ Tailscale ได้โดยตรงที่ระดับ L3 โดยไม่ต้องแปลงจาก L3 เป็น L4

ดู[การจับคู่ล่วงหน้า](/configuration/shared/pre-match/)

#### 1.14.0-alpha.38

* เพิ่มการรองรับโปรโตคอล Snell **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

Surge เชื่อว่าการปิดซอร์สและจำกัดการเผยแพร่จะช่วยปกปิด [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) ได้ แต่ในปี 2026 เรื่องนี้เป็นไปไม่ได้แล้ว Snell ยังมีข้อดีที่โปรโตคอลอื่นซึ่งสร้างทราฟฟิกแบบสุ่มไม่มี เช่น การมัลติเพล็กซ์ที่คงพฤติกรรมของ TCP ไว้ครบถ้วนและความหลากหลายของลักษณะทราฟฟิก เราจึง[พัฒนา Snell ด้วย Go](https://github.com/SagerNet/sing-snell) เพื่อไม่ให้ต้องออกแบบโปรโตคอลใหม่ โดยมีครบทุกฟีเจอร์ยกเว้นพร็อกซี QUIC ของ v5 ทำงานใกล้เคียงกับรุ่นทางการที่สุดและมีประสิทธิภาพอย่างน้อยเทียบเท่ากัน

ดู [Snell ขาเข้า](/configuration/inbound/snell/) และ [Snell ขาออก](/configuration/outbound/snell/)

#### 1.13.14

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.33

* เพิ่มรุ่นสำหรับ iOS ที่เจลเบรกแล้ว **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ไคลเอนต์ [sing-box for Apple](/clients/apple/) บน iOS มีรุ่นใหม่สำหรับอุปกรณ์ที่เจลเบรกแล้ว ดาวน์โหลดเป็นไฟล์ `.deb` สำหรับ iOS 15.0+ ที่เจลเบรกแบบ rootless ได้จาก [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`) รุ่นนี้เปิด[เซิร์ฟเวอร์ Tailscale SSH](/configuration/endpoint/tailscale/#ssh_server) บนอุปกรณ์และรองรับ[การจับคู่โปรเซส](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` เป็นต้น) ในกฎการกำหนดเส้นทางและกฎ DNS ได้ ซึ่งต่างจากรุ่น App Store และ TestFlight

#### 1.14.0-alpha.32

* ให้บริการ API รองรับแดชบอร์ด **1**
* เพิ่มบริการ USB/IP **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้[บริการ sing-box API](/configuration/service/api/) ดาวน์โหลด อัปเดต และให้บริการ [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) ผ่านตัวรับการเชื่อมต่อของบริการเองได้โดยตรง โดยกำหนดค่าผ่านตัวเลือกใหม่ [`dashboard`](/configuration/service/api/#dashboard)

**2**:

บริการใหม่ [เซิร์ฟเวอร์ USB/IP](/configuration/service/usbip-server/) และ[ไคลเอนต์ USB/IP](/configuration/service/usbip-client/) ใช้ส่งออกและนำเข้าอุปกรณ์ USB ผ่านโปรโตคอล [USB/IP](https://usbip.sourceforge.net/) โดยพัฒนาบนพื้นฐานของ [sing-usbip](https://github.com/SagerNet/sing-usbip) ที่เพิ่มการรองรับการเสียบและถอดอุปกรณ์ขณะทำงานและยังใช้ร่วมกับ USB/IP มาตรฐานได้ การส่งออกอุปกรณ์ในเครื่องที่ระบุไว้ในการกำหนดค่า (`provider: default`) ทำผ่าน CLI บน Linux, Windows และ macOS โดยต้องใช้สิทธิ์ระดับสูง (บน macOS ต้องใช้รุ่นที่คอมไพล์ด้วย CGO และปิด System Integrity Protection ด้วย) เมื่อใช้ `provider: dynamic` ไคลเอนต์แบบกราฟิกบน macOS และ Android หรือ [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) จะส่งข้อมูลอุปกรณ์ให้ขณะทำงานผ่านบริการ API แทน

#### 1.14.0-alpha.31

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.30

* เปิดตัวบริการ sing-box API **1**
* Apple/Android: เปิดตัวการควบคุมระยะไกล **2**
* เปิดตัว sing-box Dashboard **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

[บริการ sing-box API](/configuration/service/api/) ใหม่เป็นเซิร์ฟเวอร์ gRPC สำหรับติดตามและควบคุมอินสแตนซ์ sing-box ที่กำลังทำงาน โดยเปิดให้ใช้อินเทอร์เฟซเดียวกับที่ไคลเอนต์แบบกราฟิกใช้ในเครื่อง ครอบคลุมสถานะบริการ บันทึก กลุ่มขาออก (การเลือกและการทดสอบ URL) โหมด Clash การติดตามการเชื่อมต่อ และเครื่องมือต่างๆ เช่น การทดสอบคุณภาพเครือข่าย การทดสอบ STUN และการจัดการ Tailscale

**2**:

ขณะนี้ไคลเอนต์แบบกราฟิกสำหรับแพลตฟอร์ม Apple และ Android ควบคุมอินสแตนซ์ sing-box ระยะไกลที่เปิดบริการ API ได้แล้ว จัดการเซิร์ฟเวอร์ระยะไกล (URL และรหัสลับ) ได้ในการตั้งค่า จากนั้นหน้าแดชบอร์ด บันทึก การเชื่อมต่อ กลุ่ม และเครื่องมือจะสลับระหว่างบริการในเครื่องกับอินสแตนซ์ระยะไกลได้

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) เป็นเว็บไคลเอนต์ใหม่สำหรับบริการ API ที่ให้ประสบการณ์ใช้งานแทบเหมือนกับไคลเอนต์แบบกราฟิก ใช้อินสแตนซ์สาธารณะได้ที่ <http://sing-box-dashboard.sagernet.org> (ทางลัด dash.sing-box.app)

#### 1.14.0-alpha.29

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.13

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.27

* เพิ่มเซิร์ฟเวอร์ Tailscale SSH **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่มฟิลด์ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ในปลายทาง [Tailscale](/configuration/endpoint/tailscale/) เพื่อเปิดเซิร์ฟเวอร์ Tailscale SSH ที่พอร์ต 22 ของ tailnet โดยควบคุมการเข้าถึงด้วย SSH ACL ในคอนโซลผู้ดูแลระบบ Tailscale ซึ่งจับคู่แต่ละการเชื่อมต่อกับผู้ใช้ในเครื่อง (พฤติกรรมต่างกันตามแพลตฟอร์ม ยังไม่รองรับ iOS และ tvOS) ค่าที่ระบุได้คือ `true` (เทียบเท่ากับ `{ "enabled": true }`) หรือออบเจ็กต์ที่กำหนด [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) และ [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) เพิ่มเติม

#### 1.14.0-alpha.26

* เพิ่มการพรางข้อมูลแบบ gecko สำหรับ Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่ม `gecko` เป็นวิธีพรางทราฟฟิก QUIC แบบใหม่สำหรับ [Hysteria2 ขาเข้า](/configuration/inbound/hysteria2/#obfstype) และ[ขาออก](/configuration/outbound/hysteria2/#obfstype) ควบคู่กับ `salamander` ที่มีอยู่ โดย Gecko ให้กำหนดฟิลด์ [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ค่าเริ่มต้น 512) และ [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ค่าเริ่มต้น 1200) ได้

#### 1.14.0-alpha.25

* ยกเลิกการประกาศเลิกใช้ฟิลด์ Dial ของปลายทาง Tailscale และลบ `control_http_client` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ลบฟิลด์ `control_http_client` ของปลายทาง [Tailscale](/configuration/endpoint/tailscale/) ที่เพิ่มใน `1.14.0-alpha.13` แล้ว และยกเลิกการประกาศเลิกใช้[ฟิลด์ Dial](/configuration/endpoint/tailscale/#ฟิลด์-dial-dial-fields)

#### 1.13.12

* อัปเดต naiveproxy เป็น v148.0.7778.96-1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.22

* เพิ่มบริการ Hysteria Realm และรองรับการเชื่อมต่อข้าม NAT สำหรับ Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

[บริการ Hysteria Realm](/configuration/service/hysteria-realm/) ใหม่ทำหน้าที่เป็นจุดนัดพบสำหรับการเชื่อมต่อข้าม NAT ของ Hysteria2 โดยเซิร์ฟเวอร์ Hysteria2 ที่อยู่หลัง NAT ลงทะเบียนกับ realm ผ่านฟิลด์ [`realm`](/configuration/inbound/hysteria2/#realm) ใหม่ของขาเข้า และไคลเอนต์เชื่อมต่อผ่าน realm ด้วยฟิลด์ [`realm`](/configuration/outbound/hysteria2/#realm) ใหม่ของขาออก

#### 1.14.0-alpha.21

* อนุญาตให้ปรับโหมด DNS ของ TUN และดักรับ DNS ของอินเทอร์เฟซโดยค่าเริ่มต้น **1**
* เพิ่มเซิร์ฟเวอร์ DNS mDNS **2**
* เพิ่มรายการกฎ DNS `preferred_by` **3**
* เพิ่มการแปลงชื่อโฮสต์จากข้อมูลอุปกรณ์ใกล้เคียงให้เซิร์ฟเวอร์ DNS ในเครื่อง **4**
* อัปเดต NaiveProxy เป็น 148.0.7778.96-1
* เพิ่มวิธีการปลอมแปลง TLS และรองรับการใช้ในการดำเนินการของกฎการกำหนดเส้นทาง **5**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่ม [`dns_mode`](/configuration/inbound/tun/#dns_mode) และ [`dns_address`](/configuration/inbound/tun/#dns_address) ใน TUN ขาเข้า ขณะนี้โหมด `hijack` ซึ่งเป็นค่าเริ่มต้นจะตั้งค่า DNS ของอินเทอร์เฟซด้วยกลไกของแพลตฟอร์ม (`systemd-resolved` บน Linux และ DNS แยกตามอินเทอร์เฟซบน Windows และ Apple) พร้อมตั้งค่าการดักรับ DNS ระดับแพลตฟอร์ม (กฎ `iproute2` บน Linux, DNAT ของ nftables เมื่อเปิด `auto_redirect` และตัวกรอง WFP บน Windows เมื่อเปิด `strict_route`)

**2**:

[เซิร์ฟเวอร์ DNS mDNS](/configuration/dns/server/mdns/) ใหม่ส่งคำค้นแบบมัลติคาสต์ในเครือข่ายภายใน ส่วน[เซิร์ฟเวอร์ DNS ในเครื่อง](/configuration/dns/server/local/) ที่ใช้เป็นค่าเริ่มต้นยังแปลง `*.local.` และโซนย้อนกลับสำหรับ IPv4/IPv6 แบบ link-local ได้ด้วย

**3**:

รายการกฎ DNS ใหม่ [`preferred_by`](/configuration/dns/rule/#preferred_by) จับคู่โดเมนที่เซิร์ฟเวอร์ DNS ในรายการถือว่าเป็นชื่อที่ควรจัดการก่อน โดยรองรับเซิร์ฟเวอร์ประเภท `hosts`, `local`, `mdns`, `tailscale` และ `resolved` หน้าตัวอย่าง [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) และ [Resolved](/configuration/dns/server/resolved/) อัปเดตมาใช้รายการกฎนี้แทนรูปแบบ `evaluate` + `ip_accept_any` + `respond` เดิมแล้ว

**4**:

เพิ่ม [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ในเซิร์ฟเวอร์ DNS ในเครื่อง สำหรับส่วนต่อท้ายที่ระบุไว้ (แต่ละรายการขึ้นต้นด้วย `.`) ระบบจะตอบคำค้น A/AAAA ของโฮสต์ที่มีป้ายกำกับเดียวใต้ส่วนต่อท้ายนั้นโดยใช้ข้อมูลจาก[ตัวแปลงข้อมูลอุปกรณ์ใกล้เคียง](/configuration/shared/neighbor/)แทนเซิร์ฟเวอร์ต้นทาง (ตัวอย่างเช่น `[".", ".lan"]`)

**5**:

เพิ่ม[วิธีการปลอมแปลง](/configuration/shared/tls/#spoof_method) แบบ `wrong-ack`, `wrong-md5` และ `wrong-timestamp` พร้อมเพิ่ม [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ในการดำเนินการของกฎการกำหนดเส้นทางเพื่อปลอมแปลง TLS แยกตามกฎได้โดยไม่ต้องตั้งค่า TLS ขาออก

#### 1.14.0-alpha.20

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.19

* เก็บคอมเมนต์ไว้เมื่อจัดรูปแบบใหม่
* เพิ่มตัวเลือกสำหรับกำหนดวิธีเข้ารหัส อัลกอริทึม MAC และอัลกอริทึมแลกเปลี่ยนคีย์สำหรับ SSH ขาออก **1**
* เพิ่มตัวเลือกกำหนดเวลารอคำตอบ DNS **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [SSH](/configuration/outbound/ssh/#cipher)

**2**:

เพิ่ม [`dns.timeout`](/configuration/dns/#timeout) โดยกำหนดค่าทับแยกตามคำค้นได้ผ่าน[การดำเนินการของกฎ DNS](/configuration/dns/rule_action/#timeout) และ[การดำเนินการของกฎการกำหนดเส้นทาง `resolve`](/configuration/route/rule_action/#timeout) รวมถึงเพิ่มฟิลด์ `timeout` ใน [`domain_resolver`](/configuration/shared/dial/#domain_resolver)

#### 1.14.0-alpha.18

* เพิ่มเอนจิน TLS ของ Windows **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ค่าใหม่ `windows` ของ [`engine`](/configuration/shared/tls/#engine) ใน TLS ขาออก ทำให้การจับมือ TLS ใช้ Schannel ผ่าน SSPI ใช้ได้เฉพาะ Windows บิลด์ 17763 ขึ้นไป (Windows 10 รุ่น 1809, Windows Server 2019 หรือใหม่กว่า) โดยเจรจาใช้ TLS 1.3 ได้เฉพาะบน Windows 11 หรือ Windows Server 2022 ขึ้นไป

#### 1.13.11

* แก้ไขปัญหาตัวค้นหาโปรเซสทำงานล้มเหลวที่เกิดขึ้นใน 1.13.9
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.16

* เพิ่มการรองรับโปรไฟล์ ACME สำหรับใบรับรองที่อยู่ IP **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[ผู้ให้บริการใบรับรอง ACME](/configuration/shared/certificate-provider/acme/#profile)

#### 1.13.10

* แก้ไขปัญหาตัวค้นหาโปรเซสทำงานล้มเหลวที่เกิดขึ้นใน 1.13.9

#### 1.14.0-alpha.15

* เพิ่มการรองรับโดเมนการค้นหาสำหรับ Tailscale DNS **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[เซิร์ฟเวอร์ DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain)

#### 1.13.9

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.13

* รวมไคลเอนต์ HTTP ให้ใช้รูปแบบเดียวกัน **1**
* เพิ่มเอนจิน HTTP และ TLS ของ Apple **2**
* ปรับพารามิเตอร์ของ HTTP/2 และ QUIC ให้ใช้รูปแบบเดียวกัน **3**
* เพิ่มการปลอมแปลง TLS **4**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ตัวเลือกระดับบนสุดใหม่ [`http_clients`](/configuration/shared/http-client/) กำหนดไคลเอนต์ HTTP ที่นำกลับมาใช้ซ้ำได้ (เอนจิน เวอร์ชัน ตัวเชื่อมต่อ การตั้งค่า TLS และพารามิเตอร์ HTTP/2 และ QUIC) ส่วนประกอบที่ส่งคำขอ HTTP ออกไป ได้แก่ rule-set ระยะไกล ผู้ให้บริการใบรับรอง ACME และ Cloudflare Origin CA `verify_client_url` ของ DERP และ `control_http_client` ของ Tailscale ขณะนี้ระบุออบเจ็กต์ไคลเอนต์ HTTP แบบอินไลน์หรือแท็กของรายการ `http_clients` ได้แทนฟิลด์ dial และ TLS ที่เคยระบุในแต่ละส่วน

[`route.default_http_client`](/configuration/route/#default_http_client) เลือกไคลเอนต์ HTTP เริ่มต้นสำหรับ rule-set ระยะไกล หากเว้นว่างไว้จะใช้รายการแรกใน `http_clients` เลิกใช้วิธีสำรองแบบเดิม (ใช้ขาออกเริ่มต้นเมื่อ `http_clients` ว่างทั้งหมด) และจะลบออกใน sing-box 1.16.0 พร้อมกับตัวเลือก `download_detour` แบบเดิมของ rule-set ระยะไกล และฟิลด์ตัวเชื่อมต่อแบบเดิมของปลายทาง Tailscale

**2**:

บนแพลตฟอร์ม Apple มีเอนจิน `apple` ใหม่ให้ใช้แยกกันได้สองส่วน

* [`engine` ของไคลเอนต์ HTTP](/configuration/shared/http-client/#engine) ส่งคำขอ HTTP ผ่าน `NSURLSession`
* [`engine`](/configuration/shared/tls/#engine) ของ TLS ขาออก ทำการจับมือ TLS ผ่าน `Network.framework` สำหรับการเชื่อมต่อ TLS ของไคลเอนต์ผ่าน TCP โดยตรง

เอนจินทั้งสองมีข้อจำกัดด้านแพลตฟอร์มตามที่ระบุไว้ในเอกสารของแต่ละฟิลด์

**3**:

ขณะนี้พารามิเตอร์ของ [HTTP/2](/configuration/shared/http2/) และ [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size` และ `disable_path_mtu_discovery`) ใช้ร่วมกันได้ในขาออกที่ใช้ QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) และไคลเอนต์ HTTP ที่ใช้ HTTP/2 หรือ HTTP/3

จึงเลิกใช้ฟิลด์ปรับแต่ง Hysteria v1 ได้แก่ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` และ `disable_mtu_discovery` โดยจะลบออกใน sing-box 1.16.0

**4**:

เพิ่มฟิลด์ [`spoof`](/configuration/shared/tls/#spoof) และ [`spoof_method`](/configuration/shared/tls/#spoof_method) ใน TLS ขาออก เมื่อเปิดใช้ ระบบจะส่ง ClientHello ปลอมที่มี SNI ในรายการอนุญาตก่อนการจับมือจริง เพื่อให้อุปกรณ์กลางที่กรอง SNI เข้าใจว่าเป็นชื่อที่อนุญาต บน Linux และ macOS ต้องมีสิทธิ์ `CAP_NET_RAW` + `CAP_NET_ADMIN` หรือรูท ส่วน Windows ต้องมีสิทธิ์ผู้ดูแลระบบ (ไม่รองรับ ARM64) ระบบจะปฏิเสธชื่อเซิร์ฟเวอร์ที่ระบุเป็นที่อยู่ IP โดยตรง

#### 1.14.0-alpha.12

* แก้ไขให้เซิร์ฟเวอร์ DNS fake-ip ส่งค่า SUCCESS กลับเมื่อไม่ได้กำหนดค่าประเภทที่อยู่
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.8

* อัปเดต naiveproxy เป็น v147.0.7727.49-1
* แก้ไขให้เซิร์ฟเวอร์ DNS fake-ip ส่งค่า SUCCESS กลับเมื่อไม่ได้กำหนดค่าประเภทที่อยู่
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.11

* เพิ่มแคช DNS แบบ optimistic **1**
* อัปเดต NaiveProxy เป็น 147.0.7727.49
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

แคช DNS แบบ optimistic ส่งคำตอบที่หมดอายุในแคชกลับทันทีพร้อมกับอัปเดตข้อมูลในเบื้องหลัง ช่วยลดเวลารอในกรณีที่คำค้นซ้ำใช้เวลานาน เปิดใช้ด้วย [`optimistic`](/configuration/dns/#optimistic) ในตัวเลือก DNS และเก็บข้อมูลข้ามการรีสตาร์ตได้ด้วยตัวเลือกไฟล์แคชใหม่ [`store_dns`](/configuration/experimental/cache-file/#store_dns) นอกจากนี้ยังกำหนดฟิลด์ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) แยกตามคำค้นได้ในการดำเนินการของกฎ DNS และการดำเนินการของกฎการกำหนดเส้นทาง `resolve`

จึงเลิกใช้ตัวเลือก DNS `independent_cache` และตัวเลือกไฟล์แคช `store_rdrc` (ใช้ `store_dns` แทน) โดยจะลบทั้งสองตัวเลือกใน sing-box 1.16.0 ดู[การย้ายระบบ](/migration/#ย้ายแคช-dns-แบบอิสระ-migrate-independent-dns-cache)

#### 1.14.0-alpha.10

* เพิ่มการดำเนินการของกฎ DNS `evaluate` และฟิลด์จับคู่คำตอบ **1**
* ขณะนี้ `ip_version` และ `query_type` มีผลกับการค้นหา DNS ภายในด้วย **2**
* เพิ่มรายการ `package_name_regex` สำหรับกฎการกำหนดเส้นทาง กฎ DNS และกฎแบบไม่มีส่วนหัว **3**
* เพิ่ม cloudflared ขาเข้า **4**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ฟิลด์จับคู่คำตอบ ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) และ [`response_extra`](/configuration/dns/rule/#response_extra)) ใช้จับคู่คำตอบ DNS ที่ประเมินแล้ว โดยเปิดใช้ผ่านฟิลด์ใหม่ [`match_response`](/configuration/dns/rule/#match_response) และรับค่าจากการดำเนินการของกฎ DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) ที่ทำงานก่อนหน้า ทั้งยังส่งคำตอบที่ประเมินแล้วกลับได้โดยตรงด้วยการดำเนินการ [`respond`](/configuration/dns/rule_action/#respond)

จึงเลิกใช้ฟิลด์ตัวกรองที่อยู่แบบเดิมในกฎ DNS (`ip_cidr` และ `ip_is_private` ที่ไม่มี `match_response`) ตัวเลือก `strategy` แบบเดิมของการดำเนินการของกฎ DNS และรายการกฎ DNS `rule_set_ip_cidr_accept_empty` แบบเดิม โดยจะลบทั้งสามส่วนใน sing-box 1.16.0 ดู[การย้ายระบบ](/migration/#ย้ายฟิลด์ตัวกรองที่อยู่ไปเป็นการจับคู่การตอบกลับ-migrate-address-filter-fields-to-response-matching)

**2**:

ขณะนี้ `ip_version` และ `query_type` ในกฎ DNS รวมถึง `query_type` ใน rule-set ที่อ้างอิง มีผลทุกครั้งที่ประเมินกฎ DNS รวมถึงการจับคู่จากการแปลงชื่อโดเมนภายในที่ไม่ได้ระบุเซิร์ฟเวอร์ DNS เฉพาะ (เช่น การดำเนินการของกฎการกำหนดเส้นทาง `resolve` ที่ไม่ได้ตั้งค่า `server`) ไม่รองรับการใช้ฟิลด์เหล่านี้ร่วมกับฟิลด์ DNS แบบเดิมที่เลิกใช้ในข้อ **1** ภายในการกำหนดค่า DNS เดียวกันอีกต่อไป และระบบจะปฏิเสธการกำหนดค่าดังกล่าวเมื่อเริ่มทำงาน ดู[การย้ายระบบ](/migration/#การเปลี่ยนแปลงพฤติกรรมของ-ip_version-และ-query_type-ในกฎ-dns-ip_version-and-query_type-behavior-changes-in-dns-rules)

**3**:

ดู[กฎการกำหนดเส้นทาง](/configuration/route/rule/#package_name_regex) [กฎ DNS](/configuration/dns/rule/#package_name_regex) และ[กฎแบบไม่มีส่วนหัว](/configuration/rule-set/headless-rule/#package_name_regex)

**4**:

ดู [Cloudflared](/configuration/inbound/cloudflared/)

#### 1.13.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.8

* เพิ่มโปรไฟล์ BBR และการสุ่มช่วงเวลาเปลี่ยนพอร์ตสำหรับ Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [Hysteria2 ขาเข้า](/configuration/inbound/hysteria2/#bbr_profile) และ [Hysteria2 ขาออก](/configuration/outbound/hysteria2/#bbr_profile)

#### 1.13.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.4

* ปรับโครงสร้างการรองรับ ACME ให้ใช้ระบบผู้ให้บริการใบรับรอง **1**
* เพิ่มผู้ให้บริการใบรับรอง Cloudflare Origin CA **2**
* เพิ่มผู้ให้บริการใบรับรอง Tailscale **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[ผู้ให้บริการใบรับรอง](/configuration/shared/certificate-provider/) และ[การย้ายระบบ](/migration/#ย้าย-acme-แบบอินไลน์ไปยังผู้ให้บริการใบรับรอง-migrate-inline-acme-to-certificate-provider)

**2**:

ดู [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca)

**3**:

ดู [Tailscale](/configuration/shared/certificate-provider/tailscale)

#### 1.13.3

* เพิ่มแพ็กเกจ APK สำหรับ OpenWrt และ Alpine ในรุ่นที่เผยแพร่ **1**
* ปรับให้รองรับ macOS 10.13 High Sierra ย้อนหลัง **2**
* บริการ OCM: เพิ่มการรองรับ WebSocket สำหรับ Responses API **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ไฟล์ APK ของ Alpine ใช้ `linux` ในชื่อไฟล์เพื่อให้แยกจาก APK ของ OpenWrt ที่ใช้คำนำหน้า `openwrt`

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ขณะนี้ไบนารีสำหรับ macOS รุ่นเก่า (ลงท้ายด้วย `-legacy-macos-10.13`) รองรับ macOS 10.13 High Sierra โดยสร้างด้วย Go 1.25 ที่ใช้แพตช์จาก [SagerNet/go](https://github.com/SagerNet/go)

**3**:

ดู [OCM](/configuration/service/ocm)

#### 1.12.24

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.14.0-alpha.2

* เพิ่มแพ็กเกจ APK สำหรับ OpenWrt และ Alpine ในรุ่นที่เผยแพร่ **1**
* ปรับให้รองรับ macOS 10.13 High Sierra ย้อนหลัง **2**
* บริการ OCM: เพิ่มการรองรับ WebSocket สำหรับ Responses API **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ไฟล์ APK ของ Alpine ใช้ `linux` ในชื่อไฟล์เพื่อให้แยกจาก APK ของ OpenWrt ที่ใช้คำนำหน้า `openwrt`

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ขณะนี้ไบนารีสำหรับ macOS รุ่นเก่า (ลงท้ายด้วย `-legacy-macos-10.13`) รองรับ macOS 10.13 High Sierra โดยสร้างด้วย Go 1.25 ที่ใช้แพตช์จาก [SagerNet/go](https://github.com/SagerNet/go)

**3**:

ดู [OCM](/configuration/service/ocm)

#### 1.14.0-alpha.1

* เพิ่มรายการกฎ `source_mac_address` และ `source_hostname` **1**
* เพิ่มตัวเลือก TUN `include_mac_address` และ `exclude_mac_address` **2**
* อัปเดต NaiveProxy เป็น 145.0.7632.159 **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่มรายการกฎสำหรับจับคู่อุปกรณ์ LAN ด้วยที่อยู่ MAC และชื่อโฮสต์ผ่านการแปลงข้อมูลอุปกรณ์ใกล้เคียง รองรับบน Linux และ macOS รวมถึงในไคลเอนต์แบบกราฟิกบน Android และ macOS

ดู[กฎการกำหนดเส้นทาง](/configuration/route/rule/#source_mac_address) [กฎ DNS](/configuration/dns/rule/#source_mac_address) และ[การแปลงข้อมูลอุปกรณ์ใกล้เคียง](/configuration/shared/neighbor/)

**2**:

จำกัดหรือยกเว้นอุปกรณ์จากการกำหนดเส้นทางผ่าน TUN ตามที่อยู่ MAC ใช้ได้เฉพาะบน Linux ที่เปิด `auto_route` และ `auto_redirect`

ดู [TUN](/configuration/inbound/tun/#include_mac_address)

**3**:

รุ่นนี้เป็นการอัปเดตฐานโค้ด Chromium ที่ดูแลโดย Project S ไม่ใช่การอัปเดตอย่างเป็นทางการจาก NaiveProxy

#### 1.13.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.14

* นำการแก้ไขจากรุ่นใหม่มาใช้กับรุ่นก่อนหน้า

#### 1.13.0

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.12

* เพิ่ม NaiveProxy ขาออก **1**
* เพิ่มการรองรับการจับคู่ล่วงหน้าสำหรับ `auto_redirect` **2**
* ปรับปรุง `auto_redirect` **3**
* เพิ่มตัวเลือกใบรับรอง Chrome Root Store **4**
* เพิ่มตัวเลือกใหม่สำหรับผู้ให้บริการ ACME DNS-01 Challenge **5**
* เพิ่มการรองรับสถานะ Wi-Fi สำหรับ Linux และ Windows **6**
* เพิ่มตัวเลือก TLS สำหรับลำดับความสำคัญของเส้นโค้ง การตรึง SHA256 ของคีย์สาธารณะ mTLS และ `query_server_name` ของ ECH **7**
* เพิ่มการรองรับ kTLS **8**
* เพิ่มการรองรับพร็อกซี ICMP echo (ping) **9**
* เพิ่มรายการกฎ `interface_address`, `network_interface_address` และ `default_interface_address` **10**
* เพิ่มรายการ `preferred_by` ในกฎการกำหนดเส้นทาง **11**
* ปรับปรุงเซิร์ฟเวอร์ DNS `local` **12**
* เพิ่มตัวเลือก `disable_tcp_keep_alive`, `tcp_keep_alive` และ `tcp_keep_alive_interval` ในฟิลด์ Listen และ Dial **13**
* เพิ่มตัวเลือก `bind_address_no_port` ในฟิลด์ Dial **14**
* เพิ่มตัวเลือกอินเทอร์เฟซระบบ เซิร์ฟเวอร์รีเลย์ และการประกาศแท็กสำหรับปลายทาง Tailscale **15**
* เพิ่มบริการ Claude Code Multiplexer **16**
* เพิ่มบริการ OpenAI Codex Multiplexer **17**
* Apple/Android: ปรับโครงสร้าง GUI
* Apple/Android: เพิ่มการรองรับการแชร์การกำหนดค่าผ่าน [QRS](https://github.com/qifi-dev/qrs)
* Android: เพิ่มการรองรับการป้องกันการตรวจจับ VPN ผ่าน Xposed
* หยุดรองรับ go1.23 **18**
* หยุดรองรับ Android 5.0 **19**
* อัปเดต uTLS เป็น v1.8.2 **20**
* อัปเดต quic-go เป็น v0.59.0
* อัปเดต gVisor เป็น v20250811
* อัปเดต Tailscale เป็น v1.92.4

**1**:

ขณะนี้ NaiveProxy ขาออกรองรับ QUIC, ECH, UDP over TCP และการควบคุมความแออัดของ QUIC ที่ปรับแต่งได้

ใช้ได้เฉพาะบนแพลตฟอร์ม Apple, Android, Windows และ Linux บางสถาปัตยกรรม แต่ละรุ่นสำหรับ Windows มี `libcronet.dll` มาด้วย โปรดตรวจสอบว่าไฟล์นี้อยู่ในไดเรกทอรีเดียวกับ `sing-box.exe` หรือในไดเรกทอรีที่ระบุไว้ใน `PATH`

ดู [NaiveProxy ขาออก](/configuration/outbound/naive/)

**2**:

ขณะนี้ `auto_redirect` ให้คุณกำหนดให้การเชื่อมต่อข้าม sing-box ได้ตามกฎการกำหนดเส้นทาง

เพิ่มการดำเนินการของกฎใหม่ `bypass` เพื่อรองรับฟีเจอร์นี้ เมื่อกฎตรงเงื่อนไขระหว่างการจับคู่ล่วงหน้า ระบบจะข้าม sing-box และเชื่อมต่อโดยตรง

ฟีเจอร์นี้ต้องใช้ Linux ที่เปิด `auto_redirect`

ดู[การจับคู่ล่วงหน้า](/configuration/shared/pre-match/) และ[การดำเนินการของกฎ](/configuration/route/rule_action/#bypass)

**3**:

ขณะนี้ `auto_redirect` ปฏิเสธการเชื่อมต่อ MPTCP โดยค่าเริ่มต้นเพื่อแก้ไขปัญหาความเข้ากันได้ คุณเปลี่ยนให้ข้าม sing-box ได้ด้วยตัวเลือกใหม่ `exclude_mptcp`

เพิ่มกฎสำรองของ iproute2 ที่ระบบจะตรวจสอบหลังกฎเริ่มต้น (32766: main, 32767: default) เพื่อให้ส่งทราฟฟิกไปยังตารางของ sing-box เมื่อไม่พบเส้นทางในตารางของระบบ ปรับดัชนีของกฎได้ด้วย `auto_redirect_iproute2_fallback_rule_index` (ค่าเริ่มต้น 32768)

ดู [TUN](/configuration/inbound/tun/#exclude_mptcp)

**4**:

เพิ่ม `chrome` เป็นตัวเลือกใหม่สำหรับคลังใบรับรองควบคู่กับ `mozilla` คลังทั้งสองกรองใบรับรองของ CA ที่ตั้งอยู่ในจีนออก

ดู[ใบรับรอง](/configuration/certificate/#store)

**5**:

ดู [DNS-01 Challenge](/configuration/shared/dns01_challenge/)

**6**:

ขณะนี้ sing-box ติดตามสถานะ Wi-Fi บน Linux และ Windows เพื่อใช้กฎการกำหนดเส้นทางตาม `wifi_ssid` และ `wifi_bssid` ได้

ดู[สถานะ Wi-Fi](/configuration/shared/wifi-state/)

**7**:

ดู [TLS](/configuration/shared/tls/)

**8**:

เพิ่มตัวเลือก `kernel_tx` และ `kernel_rx` สำหรับ TLS ขาเข้า เพื่อให้เคอร์เนลประมวลผล TLS แทนผ่าน `splice(2)` บน Linux 5.1+ เมื่อใช้ TLS 1.3

ดู [TLS](/configuration/shared/tls/)

**9**:

ขณะนี้ sing-box เป็นพร็อกซีให้คำขอ ICMP echo (ping) ได้ มีประเภทเครือข่ายใหม่ `icmp` สำหรับกฎการกำหนดเส้นทาง รองรับการส่งจาก TUN, WireGuard และ Tailscale ขาเข้าไปยัง Direct, WireGuard และ Tailscale ขาออก การดำเนินการ `reject` ก็ตอบคำขอ ICMP echo ได้ด้วย

**10**:

เพิ่มรายการกฎสำหรับจับคู่ตามที่อยู่ IP ของอินเทอร์เฟซ ใช้ได้ในกฎการกำหนดเส้นทาง กฎ DNS และ rule-set

**11**:

จับคู่เส้นทางที่ขาออกเลือกใช้ก่อน สำหรับ Tailscale จะจับคู่โดเมน MagicDNS และ IP ที่อนุญาตของเพียร์ ส่วน WireGuard จะจับคู่ IP ที่อนุญาตของเพียร์

**12**:

ขณะนี้เซิร์ฟเวอร์ DNS `local` ใช้กลไกการแปลงชื่อของแพลตฟอร์ม ได้แก่ `getaddrinfo`/libresolv บนแพลตฟอร์ม Apple และ systemd-resolved DBus บน Linux หากไม่ต้องการใช้กลไกนี้ ให้ใช้ตัวเลือกใหม่ `prefer_go`

ดู [DNS ในเครื่อง](/configuration/dns/server/local/)

**13**:

ปรับค่าเริ่มต้นของช่วงเริ่มต้น TCP keep-alive จาก 10 นาทีเป็น 5 นาที

ดู[ฟิลด์ Dial](/configuration/shared/dial/#tcp_keep_alive)

**14**:

เพิ่มการรองรับตัวเลือกซ็อกเก็ต Linux `IP_BIND_ADDRESS_NO_PORT` เมื่อผูกกับที่อยู่ต้นทางอย่างชัดเจน

ทำให้การเชื่อมต่อหลายรายการใช้พอร์ตต้นทางเดียวกันซ้ำได้ ช่วยให้พร็อกซีขยายขนาดเพื่อรองรับการเชื่อมต่อพร้อมกันจำนวนมากได้ดีขึ้น

ดู[ฟิลด์ Dial](/configuration/shared/dial/#bind_address_no_port)

**15**:

ขณะนี้ปลายทาง Tailscale สร้างอินเทอร์เฟซ TUN ของระบบเพื่อจัดการทราฟฟิกโดยตรงได้ มีตัวเลือกใหม่ `relay_server_port` และ `relay_server_static_endpoints` สำหรับการเชื่อมต่อรีเลย์ขาเข้า และตัวเลือกใหม่ `advertise_tags` สำหรับประกาศแท็ก ACL

ดู[ปลายทาง Tailscale](/configuration/endpoint/tailscale/)

**16**:

บริการ CCM (Claude Code Multiplexer) ให้คุณใช้สิทธิ์สมาชิก Claude Code ในเครื่องจากระยะไกลผ่านโทเค็นที่กำหนดเองได้ จึงไม่ต้องยืนยันตัวตนด้วย OAuth บนไคลเอนต์ระยะไกล

ดู [CCM](/configuration/service/ccm)

**17**:

ดู [OCM](/configuration/service/ocm)

**18**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.13.0 จึงต้องใช้ Go 1.24 ขึ้นไป

**19**:

เนื่องจากดูแลรักษาได้ยาก sing-box 1.13.0 จะเป็นรุ่นสุดท้ายที่รองรับ Android 5.0 และจะรองรับเฉพาะบิลด์แยกสำหรับระบบรุ่นเก่า (ลงท้ายด้วย `-legacy-android-5`)

สำหรับไบนารีแบบสแตนด์อโลน ได้ปรับเวอร์ชันขั้นต่ำเป็น Android 6.0 เนื่องจาก Termux ต้องใช้ Android 7.0 ขึ้นไป

**20**:

การอัปเดตนี้แก้ไขปัญหาส่วนขยาย padding ที่หายไปจากลายนิ้วมือ Chrome 120+

นอกจากนี้ยังอัปเดตเอกสารเพื่อเตือนเรื่องจุดอ่อนของ uTLS ต่อการตรวจจับลายนิ้วมือ เนื่องจากข้อจำกัดพื้นฐานด้านสถาปัตยกรรม จึงไม่แนะนำให้ใช้ uTLS เพื่อหลีกเลี่ยงการเซ็นเซอร์ หากต้องการป้องกันการตรวจจับลายนิ้วมือ TLS ให้ใช้ NaiveProxy แทน

#### 1.12.23

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-rc.5

* เพิ่มการรองรับ `mipsle`, `mips64le`, `riscv64` และ `loong64` สำหรับ NaiveProxy ขาออก

#### 1.12.22

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-rc.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.21

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-rc.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.20

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-rc.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.19

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-beta.8

* เพิ่มกฎการกำหนดเส้นทางสำรองสำหรับ `auto_redirect` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่มกฎสำรองของ iproute2 ที่ระบบจะตรวจสอบหลังกฎเริ่มต้น (32766: main, 32767: default) เพื่อให้ส่งทราฟฟิกไปยังตารางของ sing-box เมื่อไม่พบเส้นทางในตารางของระบบ

ปรับดัชนีของกฎได้ด้วย `auto_redirect_iproute2_fallback_rule_index` (ค่าเริ่มต้น 32768)

#### 1.12.18

* เพิ่มกฎการกำหนดเส้นทางสำรองสำหรับ `auto_redirect` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่มกฎสำรองของ iproute2 ที่ระบบจะตรวจสอบหลังกฎเริ่มต้น (32766: main, 32767: default) เพื่อให้ส่งทราฟฟิกไปยังตารางของ sing-box เมื่อไม่พบเส้นทางในตารางของระบบ

ปรับดัชนีของกฎได้ด้วย `auto_redirect_iproute2_fallback_rule_index` (ค่าเริ่มต้น 32768)

#### 1.13.0-beta.6

* อัปเดต uTLS เป็น v1.8.2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

การอัปเดตนี้แก้ไขปัญหาส่วนขยาย padding ที่หายไปจากลายนิ้วมือ Chrome 120+

นอกจากนี้ยังอัปเดตเอกสารเพื่อเตือนเรื่องจุดอ่อนของ uTLS ต่อการตรวจจับลายนิ้วมือ เนื่องจากข้อจำกัดพื้นฐานด้านสถาปัตยกรรม จึงไม่แนะนำให้ใช้ uTLS เพื่อหลีกเลี่ยงการเซ็นเซอร์ หากต้องการป้องกันการตรวจจับลายนิ้วมือ TLS ให้ใช้ NaiveProxy แทน

#### 1.12.17

* อัปเดต uTLS เป็น v1.8.2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

การอัปเดตนี้แก้ไขปัญหาส่วนขยาย padding ที่หายไปจากลายนิ้วมือ Chrome 120+

นอกจากนี้ยังอัปเดตเอกสารเพื่อเตือนเรื่องจุดอ่อนของ uTLS ต่อการตรวจจับลายนิ้วมือ เนื่องจากข้อจำกัดพื้นฐานด้านสถาปัตยกรรม จึงไม่แนะนำให้ใช้ uTLS เพื่อหลีกเลี่ยงการเซ็นเซอร์ หากต้องการป้องกันการตรวจจับลายนิ้วมือ TLS ให้ใช้ NaiveProxy แทน

#### 1.13.0-beta.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.16

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-beta.4

* Apple/Android: เพิ่มการรองรับการแชร์การกำหนดค่าผ่าน [QRS](https://github.com/qifi-dev/qrs)
* Android: เพิ่มการรองรับการป้องกันการตรวจจับ VPN ผ่าน Xposed
* อัปเดต quic-go เป็น v0.59.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-beta.2

* เพิ่มตัวเลือก `bind_address_no_port` ในฟิลด์ Dial **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่มการรองรับตัวเลือกซ็อกเก็ต Linux `IP_BIND_ADDRESS_NO_PORT` เมื่อผูกกับที่อยู่ต้นทางอย่างชัดเจน

ทำให้การเชื่อมต่อหลายรายการใช้พอร์ตต้นทางเดียวกันซ้ำได้ ช่วยให้พร็อกซีขยายขนาดเพื่อรองรับการเชื่อมต่อพร้อมกันจำนวนมากได้ดีขึ้น

ดู[ฟิลด์ Dial](/configuration/shared/dial/#bind_address_no_port)

#### 1.13.0-beta.1

* เพิ่มการรองรับอินเทอร์เฟซระบบสำหรับปลายทาง Tailscale **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ปลายทาง Tailscale สร้างอินเทอร์เฟซ TUN ของระบบเพื่อจัดการทราฟฟิกโดยตรงได้

ดู[ปลายทาง Tailscale](/configuration/endpoint/tailscale/#system_interface)

#### 1.12.15

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.36

* ลดรุ่น quic-go ลงเป็น v0.57.1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.35

* เพิ่มการรองรับการจับคู่ล่วงหน้าสำหรับ `auto_redirect` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ `auto_redirect` ให้คุณกำหนดให้การเชื่อมต่อข้าม sing-box ได้ตามกฎการกำหนดเส้นทาง

เพิ่มการดำเนินการของกฎใหม่ `bypass` เพื่อรองรับฟีเจอร์นี้ เมื่อกฎตรงเงื่อนไขระหว่างการจับคู่ล่วงหน้า ระบบจะข้าม sing-box และเชื่อมต่อโดยตรง

ฟีเจอร์นี้ต้องใช้ Linux ที่เปิด `auto_redirect`

ดู[การจับคู่ล่วงหน้า](/configuration/shared/pre-match/) และ[การดำเนินการของกฎ](/configuration/route/rule_action/#bypass)

#### 1.13.0-alpha.34

* เพิ่มตัวเลือกใบรับรอง Chrome Root Store **1**
* เพิ่มตัวเลือกใหม่สำหรับผู้ให้บริการ ACME DNS-01 Challenge **2**
* เพิ่มการรองรับสถานะ Wi-Fi สำหรับ Linux และ Windows **3**
* อัปเดต naiveproxy เป็น 143.0.7499.109
* อัปเดต quic-go เป็น v0.58.0
* อัปเดต tailscale เป็น v1.92.4
* หยุดรองรับ go1.23 **4**
* หยุดรองรับ Android 5.0 **5**

**1**:

เพิ่ม `chrome` เป็นตัวเลือกใหม่สำหรับคลังใบรับรองควบคู่กับ `mozilla` คลังทั้งสองกรองใบรับรองของ CA ที่ตั้งอยู่ในจีนออก

ดู[ใบรับรอง](/configuration/certificate/#store)

**2**:

ดู [DNS-01 Challenge](/configuration/shared/dns01_challenge/)

**3**:

ขณะนี้ sing-box ติดตามสถานะ Wi-Fi บน Linux และ Windows เพื่อใช้กฎการกำหนดเส้นทางตาม `wifi_ssid` และ `wifi_bssid` ได้

ดู[สถานะ Wi-Fi](/configuration/shared/wifi-state/)

**4**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.13.0 จึงต้องใช้ Go 1.24 ขึ้นไป

**5**:

เนื่องจากดูแลรักษาได้ยาก sing-box 1.13.0 จะเป็นรุ่นสุดท้ายที่รองรับ Android 5.0 และจะรองรับเฉพาะบิลด์แยกสำหรับระบบรุ่นเก่า (ลงท้ายด้วย `-legacy-android-5`)

สำหรับไบนารีแบบสแตนด์อโลน ได้ปรับเวอร์ชันขั้นต่ำเป็น Android 6.0 เนื่องจาก Termux ต้องใช้ Android 7.0 ขึ้นไป

#### 1.12.14

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.33

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.32

* ลบตัวเลือก `certificate_public_key_sha256` ของ NaiveProxy ขาออก **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ใบรับรองที่ลงนามเองเปลี่ยนพฤติกรรมของทราฟฟิกอย่างมาก ทำให้ NaiveProxy ไม่บรรลุจุดประสงค์ที่ออกแบบมาเพื่อป้องกันการวิเคราะห์ทราฟฟิก เมื่อคำนึงถึงเหตุผลนี้และค่าใช้จ่ายในการดูแลรักษา จึงไม่มีเหตุผลให้รองรับ `certificate_public_key_sha256` ต่อไป เนื่องจากออกแบบมาเพื่อให้ใช้ใบรับรองที่ลงนามเองได้ง่ายขึ้น

#### 1.13.0-alpha.31

* เพิ่มการรองรับ QUIC สำหรับ NaiveProxy ขาออก **1**
* เพิ่มตัวเลือกการควบคุมความแออัดของ QUIC สำหรับ NaiveProxy **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ NaiveProxy ขาออกรองรับ QUIC แล้ว

ดู [NaiveProxy ขาออก](/configuration/outbound/naive/#quic)

**2**:

ขณะนี้ NaiveProxy ทั้งขาเข้าและขาออกให้เลือกอัลกอริทึมการควบคุมความแออัดของ QUIC ได้ รวมถึง BBR และ BBRv2

ดู [NaiveProxy ขาเข้า](/configuration/inbound/naive/#quic_congestion_control) และ [NaiveProxy ขาออก](/configuration/outbound/naive/#quic_congestion_control)

#### 1.13.0-alpha.30

* เพิ่มการรองรับ ECH สำหรับ NaiveProxy ขาออก **1**
* เพิ่มตัวเลือก `tls.ech.query_server_name` **2**
* แก้ไข NaiveProxy ขาออกบน Windows **3**
* เพิ่มบริการ OpenAI Codex Multiplexer **4**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [NaiveProxy ขาออก](/configuration/outbound/naive/#tls)

**2**:

ดู [TLS](/configuration/shared/tls/#query_server_name)

**3**:

ขณะนี้แต่ละรุ่นสำหรับ Windows มี `libcronet.dll` มาด้วย โปรดตรวจสอบว่าไฟล์นี้อยู่ในไดเรกทอรีเดียวกับ `sing-box.exe` หรือในไดเรกทอรีที่ระบุไว้ใน `PATH`

**4**:

ดู [OCM](/configuration/service/ocm)

#### 1.13.0-alpha.29

* เพิ่มการรองรับ UDP over TCP สำหรับ NaiveProxy ขาออก **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [NaiveProxy ขาออก](/configuration/outbound/naive/#udp_over_tcp)

#### 1.13.0-alpha.28

* เพิ่ม NaiveProxy ขาออก **1**
* เพิ่มตัวเลือก `disable_tcp_keep_alive`, `tcp_keep_alive` และ `tcp_keep_alive_interval` ในฟิลด์ Dial **2**
* ปรับค่าเริ่มต้นของช่วงเริ่มต้น TCP keep-alive จาก 10 นาทีเป็น 5 นาที
* อัปเดต quic-go เป็น v0.57.1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ใช้ได้เฉพาะบนแพลตฟอร์ม Apple, Android, Windows และ Linux บางสถาปัตยกรรม

ดู [NaiveProxy ขาออก](/configuration/outbound/naive/)

**2**:

ดู[ฟิลด์ Dial](/configuration/shared/dial/#tcp_keep_alive)

* __น่าเสียดายที่ขณะนี้เราไม่สามารถขอการรับรองจาก Apple สำหรับไคลเอนต์ macOS รุ่นแยกต่างหากได้ด้วยเหตุผลที่ไม่เกี่ยวกับเทคนิค เนื่องจากส่วนขยายระบบต้องมีลายเซ็นจึงจะทำงานได้ เราจึงต้องระงับการเผยแพร่รุ่นนี้ชั่วคราว__

__เราวางแผนจะแก้ไขปัญหาการเผยแพร่บน App Store และเปิดตัวไคลเอนต์เดสก์ท็อปรุ่นแยกต่างหากตัวใหม่ ระหว่างนี้จะใช้ได้เฉพาะไคลเอนต์บน TestFlight เท่านั้น (เว้นแต่คุณจะเป็นสมาชิก Apple Developer Program และคอมไพล์จากซอร์สโค้ดเอง)__

#### 1.12.13

* แก้ไข Naive ขาเข้า
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

__น่าเสียดายที่ขณะนี้เราไม่สามารถขอการรับรองจาก Apple สำหรับไคลเอนต์ macOS รุ่นแยกต่างหากได้ด้วยเหตุผลที่ไม่เกี่ยวกับเทคนิค เนื่องจากส่วนขยายระบบต้องมีลายเซ็นจึงจะทำงานได้ เราจึงต้องระงับการเผยแพร่รุ่นนี้ชั่วคราว__

__เราวางแผนจะแก้ไขปัญหาการเผยแพร่บน App Store และเปิดตัวไคลเอนต์เดสก์ท็อปรุ่นแยกต่างหากตัวใหม่ ระหว่างนี้จะใช้ได้เฉพาะไคลเอนต์บน TestFlight เท่านั้น (เว้นแต่คุณจะเป็นสมาชิก Apple Developer Program และคอมไพล์จากซอร์สโค้ดเอง)__

#### 1.12.12

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.26

* อัปเดต quic-go เป็น v0.55.0
* แก้ไขปัญหาหน่วยความจำรั่วใน Hysteria2
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.24

* เพิ่มบริการ Claude Code Multiplexer **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

บริการ CCM (Claude Code Multiplexer) ให้คุณใช้สิทธิ์สมาชิก Claude Code ในเครื่องจากระยะไกลผ่านโทเค็นที่กำหนดเองได้ จึงไม่ต้องยืนยันตัวตนด้วย OAuth บนไคลเอนต์ระยะไกล

ดู [CCM](/configuration/service/ccm)

#### 1.13.0-alpha.23

* แก้ไขปัญหาความเข้ากันได้กับ MPTCP **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ `auto_redirect` ปฏิเสธการเชื่อมต่อ MPTCP โดยค่าเริ่มต้นเพื่อแก้ไขปัญหาความเข้ากันได้ แต่คุณเปลี่ยนให้ข้าม sing-box ได้ด้วยตัวเลือกใหม่ `exclude_mptcp`

ดู [TUN](/configuration/inbound/tun/#exclude_mptcp)

#### 1.13.0-alpha.22

* อัปเดต uTLS เป็น v1.8.1 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

การอัปเดตนี้แก้ไขปัญหาร้ายแรงที่อาจทำให้ตรวจพบลายนิ้วมือ Chrome จำลองได้ ดู <https://github.com/refraction-networking/utls/pull/375>

#### 1.12.10

* อัปเดต uTLS เป็น v1.8.1 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

การอัปเดตนี้แก้ไขปัญหาร้ายแรงที่อาจทำให้ตรวจพบลายนิ้วมือ Chrome จำลองได้ ดู <https://github.com/refraction-networking/utls/pull/375>

#### 1.13.0-alpha.21

* แก้ไขปัญหาตัวเลือกไคลเอนต์ขาดการรองรับ mTLS **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

ดู [TLS](/configuration/shared/tls/)

#### 1.12.9

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.16

* เพิ่มตัวเลือก TLS สำหรับลำดับความสำคัญของเส้นโค้ง การตรึง SHA256 ของคีย์สาธารณะ และ mTLS **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

ดู [TLS](/configuration/shared/tls/)

#### 1.13.0-alpha.15

* อัปเดต quic-go เป็น v0.54.0
* อัปเดต gVisor เป็น v20250811
* อัปเดต Tailscale เป็น v1.86.5
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.8

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.13.0-alpha.10

* ปรับปรุงการรองรับ kTLS **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ kTLS ใช้ร่วมกับระบบ TLS ที่พัฒนาขึ้นเองได้ ยกเว้น uTLS

#### 1.12.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.0

* ปรับโครงสร้างเซิร์ฟเวอร์ DNS **1**
* เพิ่มตัวเลือกสำหรับกำหนดตัวแปลงชื่อโดเมน**2**
* เพิ่มการรองรับการแบ่งข้อมูล TLS และเรคคอร์ด TLS เป็นส่วนย่อยในตัวเลือกการกำหนดเส้นทางและตัวเลือก TLS ขาออก **3**
* เพิ่มตัวเลือกใบรับรอง **4**
* เพิ่มปลายทางและเซิร์ฟเวอร์ DNS ของ Tailscale **5**
* หยุดรองรับ go1.22 **6**
* เพิ่มโปรโตคอล AnyTLS **7**
* ย้ายไปใช้ ECH ของไลบรารีมาตรฐาน **8**
* เพิ่มตัวดักจับ NTP **9**
* เพิ่มการรองรับ SNI แบบไวลด์การ์ดสำหรับ ShadowTLS ขาเข้า **10**
* ปรับปรุง `auto_redirect` **11**
* เพิ่มตัวเลือกควบคุมตัวรับการเชื่อมต่อ **12**
* เพิ่มบริการ DERP **13**
* เพิ่มบริการและเซิร์ฟเวอร์ DNS ของ Resolved **14**
* เพิ่มบริการ SSM API **15**
* เพิ่มการรองรับที่อยู่ลูปแบ็กสำหรับ TUN **16**
* ปรับปรุงประสิทธิภาพ TUN บนแพลตฟอร์ม Apple **17**
* อัปเดต quic-go เป็น v0.52.0
* อัปเดต gVisor เป็น 20250319.0
* อัปเดตสถานะของไคลเอนต์แบบกราฟิกในร้านค้าแอป **18**

**1**:

ปรับโครงสร้างเซิร์ฟเวอร์ DNS เพื่อให้ทำงานได้มีประสิทธิภาพและขยายขนาดได้ดียิ่งขึ้น

ดู[เซิร์ฟเวอร์ DNS](/configuration/dns/server/)

สำหรับการย้ายระบบ ดู[การย้ายไปใช้รูปแบบเซิร์ฟเวอร์ DNS ใหม่](/migration/#ย้ายไปใช้รูปแบบเซิร์ฟเวอร์-dns-ใหม่-migrate-to-new-dns-server-formats)

จะยกเลิกการรองรับรูปแบบเก่าใน sing-box 1.14.0

**2**:

เลิกใช้กฎ DNS `outbound` แบบเดิมแล้ว โดยใช้ตัวเลือกใหม่ `domain_resolver` แทนได้

ดู[ฟิลด์ Dial](/configuration/shared/dial/#domain_resolver) และ[การกำหนดเส้นทาง](/configuration/route/#default_domain_resolver)

สำหรับการย้ายระบบ ดู[การย้ายรายการกฎ DNS ขาออกไปใช้ตัวแปลงชื่อโดเมน](/migration/#ย้ายรายการกฎ-dns-outbound-ไปยังตัวแก้ชื่อโดเมน-migrate-outbound-dns-rule-items-to-domain-resolver)

**3**:

ดู[การดำเนินการกำหนดเส้นทาง](/configuration/route/rule_action/#tls_fragment) และ [TLS](/configuration/shared/tls/)

**4**:

ตัวเลือกใบรับรองใหม่ช่วยให้จัดการรายการค่าเริ่มต้นของใบรับรอง CA แบบ X509 ที่เชื่อถือได้

สำหรับรายการใบรับรองของระบบ ได้แก้ไขปัญหาที่ Go อ่านใบรับรองที่เชื่อถือได้ของ Android ไม่ถูกต้อง

คุณยังเลือกใช้ Mozilla Included List แทน หรือเพิ่มใบรับรองที่เชื่อถือได้เองก็ได้

ดู[ใบรับรอง](/configuration/certificate/)

**5**:

ดู [Tailscale](/configuration/endpoint/tailscale/)

**6**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.12.0 จึงต้องใช้ Go 1.23 ขึ้นไป

สำหรับผู้ใช้ Windows 7 เรายังคงคอมไพล์ไบนารีสำหรับระบบรุ่นเก่าด้วย Go 1.23 และแพตช์จาก [MetaCubeX/go](https://github.com/MetaCubeX/go)

**7**:

โปรโตคอลใหม่ AnyTLS อ้างว่าช่วยลดลักษณะเฉพาะของทราฟฟิกพร็อกซี TLS ได้ และมาพร้อมกับวิธีทำมัลติเพล็กซ์แบบใหม่

ดู [AnyTLS ขาเข้า](/configuration/inbound/anytls/) และ [AnyTLS ขาออก](/configuration/outbound/anytls/)

**8**:

ดู [TLS](/configuration/shared/tls)

ไม่จำเป็นต้องใช้ build tag `with_ech` อีกต่อไป จึงลบออกแล้ว

**9**:

ดู[การดักจับโปรโตคอล](/configuration/route/sniff/)

**10**:

ดู [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)

**11**:

ขณะนี้ `auto_redirect` แก้ไขปัญหาความเข้ากันได้ระหว่าง TUN กับเครือข่ายบริดจ์ของ Docker แล้ว ดู [Tun](/configuration/inbound/tun/#auto_redirect)

**12**:

ขณะนี้กำหนด `bind_interface`, `routing_mark` และ `reuse_addr` ในฟิลด์ Listen ได้แล้ว

ดู[ฟิลด์ Listen](/configuration/shared/listen/)

**13**:

บริการ DERP เป็นเซิร์ฟเวอร์ Tailscale DERP คล้ายกับ [derper](https://pkg.go.dev/tailscale.com/cmd/derper)

ดู[บริการ DERP](/configuration/service/derp/)

**14**:

บริการ Resolved จำลองบริการ DBUS ของ systemd-resolved เพื่อรับการตั้งค่า DNS จากโปรแกรมอื่น (เช่น NetworkManager) และให้บริการแปลงชื่อ DNS

ดู[บริการ Resolved](/configuration/service/resolved/) และ[เซิร์ฟเวอร์ DNS Resolved](/configuration/dns/server/resolved/)

**15**:

บริการ SSM API เป็นเซิร์ฟเวอร์ RESTful API สำหรับจัดการเซิร์ฟเวอร์ Shadowsocks

ดู[บริการ SSM API](/configuration/service/ssm-api/)

**16**:

ขณะนี้ TUN รองรับ StosVPN ของ SideStore แล้ว

ดู [Tun](/configuration/inbound/tun/#loopback_address)

**17**:

เราปรับปรุงประสิทธิภาพ TUN ขาเข้าบนแพลตฟอร์ม Apple ขึ้นอย่างมาก โดยเฉพาะเมื่อใช้สแตก gVisor

ข้อมูลต่อไปนี้ได้จากการทดสอบด้วย [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) บน MacBook Pro ชิป M4

| เวอร์ชัน | สแต็ก | MTU | อัปโหลด | ดาวน์โหลด |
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

เรายังคงประสบปัญหาในการอัปเดตแอป sing-box บน App Store และ Play Store และถือว่ายังกู้คืนแอปเหล่านี้ไม่ได้จนกว่าเราจะเขียนแอปใหม่และส่งให้ตรวจอีกครั้ง ดังนั้นหลังจากรุ่นนี้เราจะไม่แจ้งเรื่องนี้ซ้ำ เว้นแต่จะมีข้อมูลใหม่

### 1.11.15

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.32

* ปรับปรุงประสิทธิภาพ TUN บนแพลตฟอร์ม Apple **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เราปรับปรุงประสิทธิภาพ TUN ขาเข้าบนแพลตฟอร์ม Apple ขึ้นอย่างมาก โดยเฉพาะเมื่อใช้สแตก gVisor

### 1.11.14

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.24

* อนุญาตให้เปิด `tls_fragment` และ `tls_record_fragment` พร้อมกัน **1**
* เพิ่มตัวเลือกการแบ่งข้อมูลเป็นส่วนย่อยในการกำหนดค่าไคลเอนต์ TLS ด้วย **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ใช้สำหรับแก้จุดบกพร่องเท่านั้น แนะนำให้ปิดหากการแบ่งเรคคอร์ดเป็นส่วนย่อยใช้งานได้

ดู[การดำเนินการกำหนดเส้นทาง](/configuration/route/rule_action/#tls_fragment)

**2**:

ดู [TLS](/configuration/shared/tls/)

#### 1.12.0-beta.23

* เพิ่มการรองรับที่อยู่ลูปแบ็กสำหรับ TUN **1**
* เพิ่มการรองรับแคชสำหรับ ssm-api **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ TUN รองรับ StosVPN ของ SideStore แล้ว

ดู [Tun](/configuration/inbound/tun/#loopback_address)

**2**:

ดู[บริการ SSM API](/configuration/service/ssm-api/#cache_path)

#### 1.12.0-beta.21

* แก้ไขปัญหาตัวเลือก `home` ของบริการ DERP หายไป **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้คุณเลือกสิ่งที่แสดงในหน้าแรกของ DERP ได้เช่นเดียวกับแฟล็ก `-home` ของ derper

ดู [DERP](/configuration/service/derp/#home)

### 1.11.13

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.17

* อัปเดต quic-go เป็น v0.52.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.0-beta.15

* เพิ่มบริการ DERP **1**
* เพิ่มบริการและเซิร์ฟเวอร์ DNS ของ Resolved **2**
* เพิ่มบริการ SSM API **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

บริการ DERP เป็นเซิร์ฟเวอร์ Tailscale DERP คล้ายกับ [derper](https://pkg.go.dev/tailscale.com/cmd/derper)

ดู[บริการ DERP](/configuration/service/derp/)

**2**:

บริการ Resolved จำลองบริการ DBUS ของ systemd-resolved เพื่อรับการตั้งค่า DNS จากโปรแกรมอื่น (เช่น NetworkManager) และให้บริการแปลงชื่อ DNS

ดู[บริการ Resolved](/configuration/service/resolved/) และ[เซิร์ฟเวอร์ DNS Resolved](/configuration/dns/server/resolved/)

**3**:

บริการ SSM API เป็นเซิร์ฟเวอร์ RESTful API สำหรับจัดการเซิร์ฟเวอร์ Shadowsocks

ดู[บริการ SSM API](/configuration/service/ssm-api/)

### 1.11.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.13

* เพิ่มตัวเลือกการกำหนดเส้นทางสำหรับแบ่งเรคคอร์ด TLS เป็นส่วนย่อย **1**
* เพิ่มตัวเลือก `accept_routes` ที่ขาดไปสำหรับ Tailscale **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[การดำเนินการกำหนดเส้นทาง](/configuration/route/rule_action/#tls_record_fragment)

**2**:

ดู [Tailscale](/configuration/endpoint/tailscale/#accept_routes)

#### 1.12.0-beta.10

* เพิ่มตัวเลือกควบคุมตัวรับการเชื่อมต่อ **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้กำหนด `bind_interface`, `routing_mark` และ `reuse_addr` ในฟิลด์ Listen ได้แล้ว

ดู[ฟิลด์ Listen](/configuration/shared/listen/)

### 1.11.10

* ยกเลิกการประกาศเลิกใช้ขาออก `block` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เนื่องจากเรายังไม่มีวิธีทดแทนการใช้ขาออก `block` ในตัวเลือกเส้นทาง จึงตัดสินใจยกเลิกการประกาศเลิกใช้ขาออก `block` ชั่วคราวจนกว่าจะมีวิธีทดแทนในอนาคต

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.9

* อัปเดต quic-go เป็น v0.51.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.11.9

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.11.8

* ปรับปรุง `auto_redirect` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ `auto_redirect` แก้ไขปัญหาความเข้ากันได้ระหว่าง TUN กับเครือข่ายบริดจ์ของ Docker แล้ว ดู [Tun](/configuration/inbound/tun/#auto_redirect)

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.11.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-beta.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ `auto_redirect` แก้ไขปัญหาความเข้ากันได้ระหว่าง TUN กับเครือข่ายบริดจ์ของ Docker แล้ว ดู [Tun](/configuration/inbound/tun/#auto_redirect)

### 1.11.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-alpha.19

* อัปเดต gVisor เป็น 20250319.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.0-alpha.18

* เพิ่มการรองรับ SNI แบบไวลด์การ์ดสำหรับ ShadowTLS ขาเข้า **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni)

#### 1.12.0-alpha.17

* เพิ่มตัวดักจับ NTP **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[การดักจับโปรโตคอล](/configuration/route/sniff/)

#### 1.12.0-alpha.16

* อัปเดตพฤติกรรมของ `domain_resolver` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อกำหนดเซิร์ฟเวอร์ DNS เพียงตัวเดียว คุณไม่จำเป็นต้องระบุ `route.default_domain_resolver` หรือ `outbound.domain_resolver` อีกต่อไป

ดู[ฟิลด์ Dial](/configuration/shared/dial/#domain_resolver)

### 1.11.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เราไม่สามารถอัปเดตแอป sing-box บน App Store ได้ชั่วคราว เนื่องจากผู้ตรวจเข้าใจผิดว่าเราละเมิดกฎ (ผู้ใช้ TestFlight ไม่ได้รับผลกระทบ)_

#### 1.12.0-alpha.13

* ย้ายเซิร์ฟเวอร์ DNS `predefined` ไปเป็นการดำเนินการของกฎ DNS **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[การดำเนินการของกฎ DNS](/configuration/dns/rule_action/#predefined)

### 1.11.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.0-alpha.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.0-alpha.10

* เพิ่มโปรโตคอล AnyTLS **1**
* ปรับปรุงการดำเนินการกำหนดเส้นทาง `resolve` **2**
* ย้ายไปใช้ ECH ของไลบรารีมาตรฐาน **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

โปรโตคอลใหม่ AnyTLS อ้างว่าช่วยลดลักษณะเฉพาะของทราฟฟิกพร็อกซี TLS ได้ และมาพร้อมกับวิธีทำมัลติเพล็กซ์แบบใหม่

ดู [AnyTLS ขาเข้า](/configuration/inbound/anytls/) และ [AnyTLS ขาออก](/configuration/outbound/anytls/)

**2**:

ขณะนี้การดำเนินการกำหนดเส้นทาง `resolve` รับ `disable_cache` และตัวเลือกอื่นได้เหมือนการดำเนินการกำหนดเส้นทาง DNS ดู[การดำเนินการกำหนดเส้นทาง](/configuration/route/rule_action)

**3**:

ดู [TLS](/configuration/shared/tls)

ไม่จำเป็นต้องใช้ build tag `with_ech` อีกต่อไป จึงลบออกแล้ว

#### 1.12.0-alpha.7

* เพิ่มเซิร์ฟเวอร์ DNS Tailscale **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [Tailscale](/configuration/dns/server/tailscale/)

#### 1.12.0-alpha.6

* เพิ่มปลายทาง Tailscale **1**
* หยุดรองรับ go1.22 **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [Tailscale](/configuration/endpoint/tailscale/)

**2**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.12.0 จึงต้องใช้ Go 1.23 ขึ้นไป

สำหรับผู้ใช้ Windows 7 เรายังคงคอมไพล์ไบนารีสำหรับระบบรุ่นเก่าด้วย Go 1.23 และแพตช์จาก [MetaCubeX/go](https://github.com/MetaCubeX/go)

### 1.11.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_รุ่นนี้เผยแพร่แทน 1.11.2 เนื่องจากข้อบกพร่องในกระบวนการผสานรวมอย่างต่อเนื่องทำให้เผยแพร่ไบนารีผิดชุด_

#### 1.12.0-alpha.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.11.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.0-alpha.2

* อัปเดต quic-go เป็น v0.49.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.12.0-alpha.1

* ปรับโครงสร้างเซิร์ฟเวอร์ DNS **1**
* เพิ่มตัวเลือกสำหรับกำหนดตัวแปลงชื่อโดเมน**2**
* เพิ่มตัวเลือกการกำหนดเส้นทางสำหรับแบ่งข้อมูล TLS เป็นส่วนย่อย **3**
* เพิ่มตัวเลือกใบรับรอง **4**

**1**:

ปรับโครงสร้างเซิร์ฟเวอร์ DNS เพื่อให้ทำงานได้มีประสิทธิภาพและขยายขนาดได้ดียิ่งขึ้น

ดู[เซิร์ฟเวอร์ DNS](/configuration/dns/server/)

สำหรับการย้ายระบบ ดู[การย้ายไปใช้รูปแบบเซิร์ฟเวอร์ DNS ใหม่](/migration/#ย้ายไปใช้รูปแบบเซิร์ฟเวอร์-dns-ใหม่-migrate-to-new-dns-server-formats)

จะยกเลิกการรองรับรูปแบบเก่าใน sing-box 1.14.0

**2**:

เลิกใช้กฎ DNS `outbound` แบบเดิมแล้ว โดยใช้ตัวเลือกใหม่ `domain_resolver` แทนได้

ดู[ฟิลด์ Dial](/configuration/shared/dial/#domain_resolver) และ[การกำหนดเส้นทาง](/configuration/route/#default_domain_resolver)

สำหรับการย้ายระบบ ดู[การย้ายรายการกฎ DNS ขาออกไปใช้ตัวแปลงชื่อโดเมน](/migration/#ย้ายรายการกฎ-dns-outbound-ไปยังตัวแก้ชื่อโดเมน-migrate-outbound-dns-rule-items-to-domain-resolver)

**3**:

ตัวเลือกการกำหนดเส้นทางใหม่สำหรับแบ่งข้อมูล TLS ช่วยให้แบ่งข้อมูลการจับมือ TLS เป็นส่วนย่อยเพื่อเลี่ยงไฟร์วอลล์ได้

ฟีเจอร์นี้มีไว้เพื่อเลี่ยงไฟร์วอลล์แบบง่ายที่อาศัย**การจับคู่แพ็กเก็ตข้อความล้วน** และไม่ควรใช้เพื่อเลี่ยงการเซ็นเซอร์จริง

เนื่องจากไม่ได้ออกแบบมาเพื่อเน้นประสิทธิภาพ จึงควรใช้เฉพาะกับชื่อเซิร์ฟเวอร์ที่ทราบว่าถูกบล็อก หลีกเลี่ยงการใช้กับทุกการเชื่อมต่อ

ดู[การดำเนินการกำหนดเส้นทาง](/configuration/route/rule_action/#tls_fragment)

**4**:

ตัวเลือกใบรับรองใหม่ช่วยให้จัดการรายการค่าเริ่มต้นของใบรับรอง CA แบบ X509 ที่เชื่อถือได้

สำหรับรายการใบรับรองของระบบ ได้แก้ไขปัญหาที่ Go อ่านใบรับรองที่เชื่อถือได้ของ Android ไม่ถูกต้อง

คุณยังเลือกใช้ Mozilla Included List แทน หรือเพิ่มใบรับรองที่เชื่อถือได้เองก็ได้

ดู[ใบรับรอง](/configuration/certificate/)

### 1.11.0

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.10

* เปิดตัวการดำเนินการของกฎ **1**
* ปรับปรุงความเข้ากันได้ของ TUN **3**
* รวมตัวเลือกการกำหนดเส้นทางไว้ในการดำเนินการกำหนดเส้นทาง **4**
* เพิ่มรายการกฎ `network_type`, `network_is_expensive` และ `network_is_constrainted` **5**
* เพิ่มการเชื่อมต่อผ่านหลายเครือข่าย **6**
* เพิ่มตัวเลือก DNS `cache_capacity` **7**
* เพิ่มตัวเลือกการกำหนดเส้นทาง `override_address` และ `override_port` **8**
* ยกระดับ WireGuard ขาออกเป็นปลายทาง **9**
* เพิ่มการรองรับ UDP GSO สำหรับ WireGuard
* ให้ GSO ปรับตามสภาพแวดล้อมโดยอัตโนมัติ **10**
* เพิ่มตัวเลือกการกำหนดเส้นทางสำหรับกำหนดระยะเวลารอ UDP **11**
* เพิ่มตัวเลือกการอำพรางเพิ่มเติมสำหรับ Hysteria2 **12**
* เพิ่มคำสั่ง `rule-set merge`
* เพิ่มการรองรับการสลับพอร์ตสำหรับ Hysteria2 **13**
* อัปเดตพฤติกรรม `ignore_client_bandwidth` ของ Hysteria2 **14**

**1**:

การดำเนินการของกฎแบบใหม่ใช้แทนฟิลด์ขาเข้าแบบเดิมและฟิลด์ขาออกพิเศษได้ รวมทั้งใช้ในการจับคู่ล่วงหน้าได้ด้วย **2**

ดู[กฎ](/configuration/route/rule/) [การดำเนินการของกฎ](/configuration/route/rule_action/) [กฎ DNS](/configuration/dns/rule/) และ[การดำเนินการของกฎ DNS](/configuration/dns/rule_action/)

สำหรับการย้ายระบบ ดู[การย้ายขาออกพิเศษแบบเดิมไปใช้การดำเนินการของกฎ](/migration/#ย้ายขาออกพิเศษแบบเดิมไปเป็นการดำเนินการของกฎ-migrate-legacy-special-outbounds-to-rule-actions) [การย้ายฟิลด์ขาเข้าแบบเดิมไปใช้การดำเนินการของกฎ](/migration/#ย้ายฟิลด์ขาเข้าแบบเดิมไปเป็นการดำเนินการของกฎ-migrate-legacy-inbound-fields-to-rule-actions) และ[การย้ายตัวเลือกการกำหนดเส้นทาง DNS แบบเดิมไปใช้การดำเนินการของกฎ](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)

**2**:

คล้ายกับการจับคู่ล่วงหน้าของ Surge

การดำเนินการของกฎแบบใหม่ช่วยให้ปฏิเสธการเชื่อมต่อได้ก่อนสร้างการเชื่อมต่อ โดยส่ง TCP RST (สำหรับการเชื่อมต่อ TCP) หรือ ICMP port unreachable (สำหรับแพ็กเก็ต UDP) เพื่อให้ TUN ใช้ร่วมกับระบบอื่นได้ดีขึ้น

ดู[การดำเนินการของกฎ](/configuration/route/rule_action/)

**3**:

เมื่อเปิดใช้สแตก TUN แบบ `gvisor` แม้คำขอจะผ่านการกำหนดเส้นทางแล้ว หากสร้างการเชื่อมต่อขาออกไม่สำเร็จ ก็ยังไม่จำเป็นต้องสร้างการเชื่อมต่อและระบบจะตอบกลับด้วย TCP RST

**4**:

ยกเลิกการประกาศเลิกใช้ตัวเลือกเส้นทางในการดำเนินการกำหนดเส้นทาง DNS แล้ว ดู[การดำเนินการกำหนดเส้นทาง DNS](/configuration/dns/rule_action/)

นอกจากนี้ยังกำหนด `udp_disable_domain_unmapping` และ `udp_connect` ในการดำเนินการกำหนดเส้นทางได้แล้ว ดู[การดำเนินการกำหนดเส้นทาง](/configuration/route/rule_action/)

**5**:

เมื่อใช้ไคลเอนต์แบบกราฟิก รายการกฎการกำหนดเส้นทางใหม่ช่วยให้จับคู่ตามประเภทเครือข่าย (Wi-Fi, เครือข่ายเซลลูลาร์ เป็นต้น) สถานะว่าเครือข่ายมีค่าใช้จ่ายสูงหรือไม่ และการเปิดใช้โหมดประหยัดข้อมูล

ดู[กฎการกำหนดเส้นทาง](/configuration/route/rule/) [กฎการกำหนดเส้นทาง DNS](/configuration/dns/rule/) และ[กฎแบบไม่มีส่วนหัว](/configuration/rule-set/headless-rule/)

**6**:

คล้ายกับกลยุทธ์ของ Surge

ตัวเลือกใหม่ให้คุณเชื่อมต่อผ่านอินเทอร์เฟซเครือข่ายหลายรายการ เลือกใช้อินเทอร์เฟซประเภทหนึ่งก่อนหรือใช้เฉพาะประเภทนั้น และกำหนดเวลารอก่อนสลับไปใช้อินเทอร์เฟซอื่นได้

ดู[ฟิลด์ Dial](/configuration/shared/dial/#network_strategy) [การดำเนินการของกฎ](/configuration/route/rule_action/#network_strategy) และ[การกำหนดเส้นทาง](/configuration/route/#default_network_strategy)

**7**:

ดู [DNS](/configuration/dns/#cache_capacity)

**8**:

ดู[การดำเนินการของกฎ](/configuration/route/rule_action/#override_address) และ[การย้ายฟิลด์แทนที่ปลายทางไปยังตัวเลือกการกำหนดเส้นทาง](/migration/#ย้ายฟิลด์แทนที่ปลายทางไปเป็นตัวเลือกการกำหนดเส้นทาง-migrate-destination-override-fields-to-route-options)

**9**:

ปลายทาง WireGuard ใหม่รวมความสามารถของทั้งขาเข้าและขาออกไว้ด้วยกัน โดยจะลบขาออกเดิมใน sing-box 1.13.0

ดู[ปลายทาง](/configuration/endpoint/) [ปลายทาง WireGuard](/configuration/endpoint/wireguard/) และ[การย้ายฟิลด์ WireGuard ขาออกไปยังตัวเลือกการกำหนดเส้นทาง](/migration/#ย้ายขาออก-wireguard-ไปเป็นปลายทาง-migrate-wireguard-outbound-to-endpoint)

**10**:

สำหรับ WireGuard ขาออกและปลายทาง ระบบจะเปิด GSO โดยอัตโนมัติเมื่อใช้งานได้ ดู [WireGuard ขาออก](/configuration/outbound/wireguard/#gso)

สำหรับ TUN ได้ลบ GSO ออกแล้ว ดู[ฟีเจอร์ที่เลิกใช้](/deprecated/#ตัวเลือก-gso-ใน-tun)

**11**:

ดู[การดำเนินการของกฎ](/configuration/route/rule_action/#udp_timeout)

**12**:

ดู [Hysteria2](/configuration/inbound/hysteria2/#masquerade)

**13**:

ดู [Hysteria2](/configuration/outbound/hysteria2/)

**14**:

เมื่อกำหนด `up_mbps` และ `down_mbps` แล้ว `ignore_client_bandwidth` จะห้ามไคลเอนต์ใช้ BBR CC แทน

### 1.10.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-beta.20

* อัปเดตพฤติกรรม `ignore_client_bandwidth` ของ Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อกำหนด `up_mbps` และ `down_mbps` แล้ว `ignore_client_bandwidth` จะห้ามไคลเอนต์ใช้ BBR CC แทน

ดู [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth)

#### 1.11.0-beta.17

* เพิ่มการรองรับการสลับพอร์ตสำหรับ Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [Hysteria2](/configuration/outbound/hysteria2/)

#### 1.11.0-beta.14

* อนุญาตให้เพิ่มชุดที่อยู่ที่รวมในเส้นทางหรือยกเว้นจากเส้นทางลงในตารางเส้นทาง **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อไม่ได้เปิด `auto_redirect` ให้เพิ่ม `route[_exclude]_address_set` ลงในเส้นทางของ TUN โดยตรง (เทียบเท่ากับ `route[_exclude]_address`)

โปรดทราบว่าฟีเจอร์นี้**ใช้ไม่ได้ในไคลเอนต์แบบกราฟิกบน Android** เพราะ VpnService ของ Android จัดการเส้นทางจำนวนมากไม่ได้ (DeadSystemException) แต่ใช้ได้ตามปกติในไคลเอนต์บรรทัดคำสั่งทั้งหมดและบนแพลตฟอร์ม Apple

ดู [route_address_set](/configuration/inbound/tun/#route_address_set) และ [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)

#### 1.11.0-beta.12

* เพิ่มคำสั่ง `rule-set merge`
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-beta.3

* เพิ่มตัวเลือกการอำพรางเพิ่มเติมสำหรับ Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [Hysteria2](/configuration/inbound/hysteria2/#masquerade)

#### 1.11.0-alpha.25

* อัปเดต quic-go เป็น v0.48.2
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-alpha.22

* เพิ่มตัวเลือกการกำหนดเส้นทางสำหรับกำหนดระยะเวลารอ UDP **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[การดำเนินการของกฎ](/configuration/route/rule_action/#udp_timeout)

#### 1.11.0-alpha.20

* เพิ่มการรองรับ UDP GSO สำหรับ WireGuard
* ให้ GSO ปรับตามสภาพแวดล้อมโดยอัตโนมัติ **1**

**1**:

สำหรับ WireGuard ขาออกและปลายทาง ระบบจะเปิด GSO โดยอัตโนมัติเมื่อใช้งานได้ ดู [WireGuard ขาออก](/configuration/outbound/wireguard/#gso)

สำหรับ TUN ได้ลบ GSO ออกแล้ว ดู[ฟีเจอร์ที่เลิกใช้](/deprecated/#ตัวเลือก-gso-ใน-tun)

#### 1.11.0-alpha.19

* ยกระดับ WireGuard ขาออกเป็นปลายทาง **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ปลายทาง WireGuard ใหม่รวมความสามารถของทั้งขาเข้าและขาออกไว้ด้วยกัน โดยจะลบขาออกเดิมใน sing-box 1.13.0

ดู[ปลายทาง](/configuration/endpoint/) [ปลายทาง WireGuard](/configuration/endpoint/wireguard/) และ[การย้ายฟิลด์ WireGuard ขาออกไปยังตัวเลือกการกำหนดเส้นทาง](/migration/#ย้ายขาออก-wireguard-ไปเป็นปลายทาง-migrate-wireguard-outbound-to-endpoint)

### 1.10.2

* เพิ่มคำเตือนการเลิกใช้
* แก้ไขการพร็อกซีการเชื่อมต่อ WebSocket ใน HTTP และ mixed ขาเข้า
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-alpha.18

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-alpha.16

* เพิ่มตัวเลือก DNS `cache_capacity` **1**
* เพิ่มตัวเลือกการกำหนดเส้นทาง `override_address` และ `override_port` **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [DNS](/configuration/dns/#cache_capacity)

**2**:

ดู[การดำเนินการของกฎ](/configuration/route/rule_action/#override_address) และ[การย้ายฟิลด์แทนที่ปลายทางไปยังตัวเลือกการกำหนดเส้นทาง](/migration/#ย้ายฟิลด์แทนที่ปลายทางไปเป็นตัวเลือกการกำหนดเส้นทาง-migrate-destination-override-fields-to-route-options)

#### 1.11.0-alpha.15

* ปรับปรุงการเชื่อมต่อผ่านหลายเครือข่าย **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ตัวเลือกใหม่ช่วยให้กำหนดค่ากลยุทธ์เครือข่ายได้อย่างยืดหยุ่น

ดู[ฟิลด์ Dial](/configuration/shared/dial/#network_strategy) [การดำเนินการของกฎ](/configuration/route/rule_action/#network_strategy) และ[การกำหนดเส้นทาง](/configuration/route/#default_network_strategy)

#### 1.11.0-alpha.14

* เพิ่มการเชื่อมต่อผ่านหลายเครือข่าย **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

คล้ายกับกลยุทธ์ของ Surge

ตัวเลือกใหม่ให้คุณเชื่อมต่อผ่านอินเทอร์เฟซเครือข่ายหลายรายการ เลือกใช้อินเทอร์เฟซประเภทหนึ่งก่อนหรือใช้เฉพาะประเภทนั้น และกำหนดเวลารอก่อนสลับไปใช้อินเทอร์เฟซอื่นได้

ดู[ฟิลด์ Dial](/configuration/shared/dial/#network_strategy) [การดำเนินการของกฎ](/configuration/route/rule_action/#network_strategy) และ[การกำหนดเส้นทาง](/configuration/route/#default_network_strategy)

#### 1.11.0-alpha.13

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-alpha.12

* รวมตัวเลือกการกำหนดเส้นทางไว้ในการดำเนินการกำหนดเส้นทาง **1**
* เพิ่มรายการกฎ `network_type`, `network_is_expensive` และ `network_is_constrainted` **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ยกเลิกการประกาศเลิกใช้ตัวเลือกเส้นทางในการดำเนินการกำหนดเส้นทาง DNS แล้ว ดู[การดำเนินการกำหนดเส้นทาง DNS](/configuration/dns/rule_action/)

นอกจากนี้ยังกำหนด `udp_disable_domain_unmapping` และ `udp_connect` ในการดำเนินการกำหนดเส้นทางได้แล้ว ดู[การดำเนินการกำหนดเส้นทาง](/configuration/route/rule_action/)

**2**:

เมื่อใช้ไคลเอนต์แบบกราฟิก รายการกฎการกำหนดเส้นทางใหม่ช่วยให้จับคู่ตามประเภทเครือข่าย (Wi-Fi, เครือข่ายเซลลูลาร์ เป็นต้น) สถานะว่าเครือข่ายมีค่าใช้จ่ายสูงหรือไม่ และการเปิดใช้โหมดประหยัดข้อมูล

ดู[กฎการกำหนดเส้นทาง](/configuration/route/rule/) [กฎการกำหนดเส้นทาง DNS](/configuration/dns/rule/) และ[กฎแบบไม่มีส่วนหัว](/configuration/rule-set/headless-rule/)

#### 1.11.0-alpha.9

* ปรับปรุงความเข้ากันได้ของ TUN **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อเปิดใช้สแตก TUN แบบ `gvisor` แม้คำขอจะผ่านการกำหนดเส้นทางแล้ว หากสร้างการเชื่อมต่อขาออกไม่สำเร็จ ก็ยังไม่จำเป็นต้องสร้างการเชื่อมต่อและระบบจะตอบกลับด้วย TCP RST

#### 1.11.0-alpha.7

* เปิดตัวการดำเนินการของกฎ **1**

**1**:

การดำเนินการของกฎแบบใหม่ใช้แทนฟิลด์ขาเข้าแบบเดิมและฟิลด์ขาออกพิเศษได้ รวมทั้งใช้ในการจับคู่ล่วงหน้าได้ด้วย **2**

ดู[กฎ](/configuration/route/rule/) [การดำเนินการของกฎ](/configuration/route/rule_action/) [กฎ DNS](/configuration/dns/rule/) และ[การดำเนินการของกฎ DNS](/configuration/dns/rule_action/)

สำหรับการย้ายระบบ ดู[การย้ายขาออกพิเศษแบบเดิมไปใช้การดำเนินการของกฎ](/migration/#ย้ายขาออกพิเศษแบบเดิมไปเป็นการดำเนินการของกฎ-migrate-legacy-special-outbounds-to-rule-actions) [การย้ายฟิลด์ขาเข้าแบบเดิมไปใช้การดำเนินการของกฎ](/migration/#ย้ายฟิลด์ขาเข้าแบบเดิมไปเป็นการดำเนินการของกฎ-migrate-legacy-inbound-fields-to-rule-actions) และ[การย้ายตัวเลือกการกำหนดเส้นทาง DNS แบบเดิมไปใช้การดำเนินการของกฎ](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)

**2**:

คล้ายกับการจับคู่ล่วงหน้าของ Surge

การดำเนินการของกฎแบบใหม่ช่วยให้ปฏิเสธการเชื่อมต่อได้ก่อนสร้างการเชื่อมต่อ โดยส่ง TCP RST (สำหรับการเชื่อมต่อ TCP) หรือ ICMP port unreachable (สำหรับแพ็กเก็ต UDP) เพื่อให้ TUN ใช้ร่วมกับระบบอื่นได้ดีขึ้น

ดู[การดำเนินการของกฎ](/configuration/route/rule_action/)

#### 1.11.0-alpha.6

* อัปเดต quic-go เป็น v0.48.1
* ตั้งค่าเกตเวย์ของ TUN ให้ถูกต้อง
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-alpha.2

* เพิ่มคำเตือนเมื่อใช้ฟีเจอร์ที่เลิกใช้แล้ว
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.11.0-alpha.1

* อัปเดต quic-go เป็น v0.48.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.10.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.10.0

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.9

* เปิดตัว auto-redirect **1**
* เพิ่มการรองรับตัวกรอง DNS ของ AdGuard **2**
* รวมฟิลด์ที่อยู่ของ TUN เข้าด้วยกัน **3**
* เพิ่มตัวเลือกปรับแต่ง `auto-route` และ `auto-redirect` **4**
* หยุดรองรับ go1.18 และ go1.19 **5**
* ให้การกำหนดค่า JSON รองรับเครื่องหมายจุลภาคท้ายรายการ
* ปรับปรุงตัวดักจับโปรโตคอล **6**
* เพิ่ม rule-set ประเภทใหม่ `inline` **7**
* เพิ่มตัวเลือกควบคุมการเข้าถึง Clash API **8**
* เพิ่มรายการกฎกรองที่อยู่ DNS `rule_set_ip_cidr_accept_empty` **9**
* เพิ่มการรองรับการโหลดใหม่อัตโนมัติสำหรับ rule-set ภายในเครื่อง
* อัปเดตการใช้งาน fsnotify **10**
* ให้คำสั่ง `rule-set match` รองรับที่อยู่ IP
* เพิ่มคำสั่ง `rule-set decompile`
* เพิ่มรายการกฎ `process_path_regex`
* อัปเดต uTLS เป็น v1.6.7 **11**
* ปรับปรุงการใช้หน่วยความจำของ rule-set **12**

**1**:

ฟีเจอร์ auto-redirect ใหม่ช่วยให้ TUN ตั้งค่าการเปลี่ยนเส้นทางการเชื่อมต่อโดยอัตโนมัติเพื่อเพิ่มประสิทธิภาพของพร็อกซี

เมื่อเปิด auto-redirect ตัวเลือกชุดที่อยู่เส้นทางใหม่จะให้คุณนำกฎ IP CIDR ปลายทางจากชุดกฎที่ระบุไปตั้งค่าในไฟร์วอลล์โดยอัตโนมัติได้

ปลายทางที่ระบุหรือไม่ได้ระบุจะข้ามเส้นทางของ sing-box เพื่อให้ได้ประสิทธิภาพที่ดีขึ้น (เช่น ยังคงให้ฮาร์ดแวร์ของเราเตอร์จัดการทราฟฟิกที่เชื่อมต่อโดยตรง)

ดู [TUN](/configuration/inbound/tun)

**2**:

ฟีเจอร์ใหม่ช่วยให้ใช้รายการตัวกรอง DNS ของ AdGuard ใน sing-box ได้โดยไม่ต้องมี AdGuard Home

ดู[ตัวกรอง DNS ของ AdGuard](/configuration/rule-set/adguard/)

**3**:

ดู[การย้ายระบบ](/migration/#ฟิลด์ที่อยู่ของ-tun-ถูกรวมเข้าด้วยกัน-tun-address-fields-are-merged)

**4**:

ดู [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) และ [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)

**5**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.10.0 จึงต้องใช้ Go 1.20 ขึ้นไป

**6**:

เพิ่มตัวดักจับ BitTorrent, DTLS, RDP และ SSH

ขณะนี้ตัวดักจับ QUIC ดึงชื่อเซิร์ฟเวอร์จากคำขอของ Chromium ได้ถูกต้อง และระบุไคลเอนต์ QUIC ที่ใช้กันทั่วไปได้ รวมถึง Chromium, Safari, Firefox และ quic-go (รวมถึง uquic ที่ปลอมเป็น Chrome)

**7**:

[rule-set](/configuration/rule-set/) ประเภทใหม่ inline (ซึ่งเป็นประเภทเริ่มต้นด้วย) ให้คุณเขียนกฎแบบไม่มีส่วนหัวได้โดยตรงโดยไม่ต้องสร้างไฟล์ rule-set

**8**:

ตัวเลือกควบคุมการเข้าถึงใหม่ช่วยให้คุณอนุญาตให้แดชบอร์ด Clash เข้าถึง Clash API บนเครือข่ายภายในได้ และยังเลือกจำกัดเว็บไซต์ที่จะเข้าถึง API ได้เองแทนการเปิดให้ทุกคน

ดู [Clash API](/configuration/experimental/clash-api/)

**9**:

ดู[กฎ DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)

**10**:

ขณะนี้ sing-box ใช้ fsnotify อย่างถูกต้องแล้ว จึงไม่หยุดเฝ้าดูเมื่อไฟล์เป้าหมายถูกลบหรือสร้างใหม่ด้วยการเปลี่ยนชื่อ (เช่น `mv`)

การเปลี่ยนแปลงนี้มีผลกับตัวเลือกพาธทั้งหมดที่รองรับการโหลดใหม่ รวมถึง `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` และ `rule_set.path`

**11**:

ลบลายนิ้วมือ chrome รุ่นเก่าบางรายการออกแล้ว โดยจะย้อนกลับไปใช้ chrome ดู [utls](/configuration/shared/tls#utls)

**12**:

ดู[รูปแบบต้นฉบับ](/configuration/rule-set/source-format/#version)

### 1.9.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-beta.11

* อัปเดต uTLS เป็น v1.6.7 **1**

**1**:

ลบลายนิ้วมือ chrome รุ่นเก่าบางรายการออกแล้ว โดยจะย้อนกลับไปใช้ chrome ดู [utls](/configuration/shared/tls#utls)

#### 1.10.0-beta.10

* เพิ่มรายการกฎ `process_path_regex`
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_ขณะนี้ sing-box รุ่นแยกต่างหากสำหรับ macOS (>=1.9.5/<1.10.0-beta.11) ไม่สามารถเริ่มทำงานได้และไม่แสดงข้อผิดพลาด คุณต้องให้สิทธิ์**การเข้าถึงดิสก์ทั้งหมด**แก่ส่วนขยายระบบด้วยตนเองก่อน สาเหตุน่าจะมาจากการเปลี่ยนนโยบายความปลอดภัยของ Apple เราจะแจ้งผู้ใช้เรื่องนี้ในรุ่นต่อไป_

### 1.9.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.9.5

* อัปเดต quic-go เป็น v0.47.0
* แก้ไขปัญหาตัวเชื่อมต่อโดยตรงไม่แปลงชื่อโดเมน
* แก้ไขปัญหาไม่ส่งข้อผิดพลาดกลับเมื่อดึงข้อมูลจากแคช DNS ที่ว่างเปล่า
* แก้ไขปัญหาการคอมไพล์ด้วย go1.23
* แก้ไขตัวดักจับสตรีม
* แก้ไขการเปลี่ยนเส้นทางที่ไม่ถูกต้องใน clash-api
* แก้ไขปัญหาช่องสัญญาณเหตุการณ์ของ WireGuard รั่ว
* แก้ไขปัญหาการเชื่อมต่อที่แคชไว้ทำให้กำหนดเวลาสิ้นสุดการอ่านไม่มีผล
* แก้ไขปัญหา Windows เลือกอินเทอร์เฟซที่ตัดการเชื่อมต่อแล้วเป็นค่าเริ่มต้น
* อัปเดต Bundle Identifier ของไคลเอนต์บนแพลตฟอร์ม Apple **1**

**1**:

ดู[การย้ายระบบ](/migration/#การอัปเดต-bundle-identifier-ในไคลเอนต์แพลตฟอร์ม-apple-bundle-identifier-updates-in-apple-platform-clients)

เรายังคงดำเนินการเพื่อนำแอป sing-box ทั้งหมดกลับขึ้น App Store คาดว่าจะเสร็จภายในหนึ่งสัปดาห์ (ขณะนี้ SFI พร้อมให้ใช้บน App Store และแอปอื่นพร้อมให้ใช้บน TestFlight แล้ว)

#### 1.10.0-beta.8

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_ด้วยความช่วยเหลือจากผู้ใช้อินเทอร์เน็ตรายหนึ่ง เรากำลังนำแอป sing-box กลับขึ้น App Store คาดว่าจะเสร็จภายในหนึ่งเดือน (ขณะนี้ใช้ TestFlight ได้แล้ว)_

#### 1.10.0-beta.7

* อัปเดต quic-go เป็น v0.47.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-beta.6

* เพิ่มตัวดักจับ RDP
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-beta.5

* เพิ่มการรองรับ PNA สำหรับ [Clash API](/configuration/experimental/clash-api/)
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-beta.3

* เพิ่มตัวดักจับ SSH
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-beta.2

* คอมไพล์ด้วย go1.23
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.9.4

* อัปเดต quic-go เป็น v0.46.0
* อัปเดตการควบคุมความแออัดแบบ BBR ของ Hysteria2
* กรอง ipv4hint/ipv6hint ของ HTTPS ตามกลยุทธ์โดเมน
* แก้ไขปัญหาโปรแกรมขัดข้องบน Android เมื่อใช้กฎโปรเซส
* แก้ไขปัญหากฎกรองที่อยู่ยอมรับคำค้นที่ไม่ได้ขอที่อยู่ IP
* แก้ไขเซิร์ฟเวอร์ UDP สำหรับ Shadowsocks AEAD ขาเข้าที่รองรับผู้ใช้หลายคน
* แก้ไขค่าเริ่มต้นของรายการโปรโตคอลถัดไปสำหรับ V2Ray QUIC transport
* แก้ไขค่าเริ่มต้นของพอร์ตสุดท้ายในตัวเลือกกำหนดช่วงพอร์ต
* แก้ไขการรีเซ็ต V2Ray transport
* แก้ไขปัญหาที่ทำให้เกิด panic เมื่อ rule-set สร้างคีย์ซ้ำสำหรับ `domain_suffix`
* แก้ไขปัญหาการเชื่อมต่อ UDP รั่วขณะดักจับโปรโตคอล
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เนื่องจากบัญชีนักพัฒนา Apple ของเรามีปัญหา จึงไม่สามารถดาวน์โหลดหรืออัปเดตแอป sing-box บนแพลตฟอร์ม Apple ได้ชั่วคราว หากบริษัทหรือองค์กรของคุณยินดีช่วยเรากลับขึ้น App Store โปรด[ติดต่อเรา](mailto:contact@sagernet.org)_

#### 1.10.0-alpha.29

* อัปเดต quic-go เป็น v0.46.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-alpha.25

* เพิ่มการรองรับตัวกรอง DNS ของ AdGuard **1**

**1**:

ฟีเจอร์ใหม่ช่วยให้ใช้รายการตัวกรอง DNS ของ AdGuard ใน sing-box ได้โดยไม่ต้องมี AdGuard Home

ดู[ตัวกรอง DNS ของ AdGuard](/configuration/rule-set/adguard/)

#### 1.10.0-alpha.23

* ให้ตัวดักจับ QUIC รองรับ Chromium
* ให้ตัวดักจับ QUIC รองรับการตรวจหาประเภทไคลเอนต์ **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ตัวดักจับ QUIC ดึงชื่อเซิร์ฟเวอร์จากคำขอของ Chromium ได้ถูกต้อง และระบุไคลเอนต์ QUIC ที่ใช้กันทั่วไปได้ รวมถึง Chromium, Safari, Firefox และ quic-go (รวมถึง uquic ที่ปลอมเป็น Chrome)

ดู[การดักจับโปรโตคอล](/configuration/route/sniff/) และ[กฎการกำหนดเส้นทาง](/configuration/route/rule/#client)

#### 1.10.0-alpha.22

* ปรับปรุงการใช้หน่วยความจำของ rule-set **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[รูปแบบต้นฉบับ](/configuration/rule-set/source-format/#version)

#### 1.10.0-alpha.20

* เพิ่มตัวดักจับ DTLS
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-alpha.19

* เพิ่มคำสั่ง `rule-set decompile`
* ให้คำสั่ง `rule-set match` รองรับที่อยู่ IP
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-alpha.18

* เพิ่ม rule-set ประเภทใหม่ `inline` **1**
* เพิ่มการรองรับการโหลดใหม่อัตโนมัติสำหรับ rule-set ภายในเครื่อง
* อัปเดตการใช้งาน fsnotify **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

[rule-set](/configuration/rule-set/) ประเภทใหม่ inline (ซึ่งเป็นประเภทเริ่มต้นด้วย) ให้คุณเขียนกฎแบบไม่มีส่วนหัวได้โดยตรงโดยไม่ต้องสร้างไฟล์ rule-set

**2**:

ขณะนี้ sing-box ใช้ fsnotify อย่างถูกต้องแล้ว จึงไม่หยุดเฝ้าดูเมื่อไฟล์เป้าหมายถูกลบหรือสร้างใหม่ด้วยการเปลี่ยนชื่อ (เช่น `mv`)

การเปลี่ยนแปลงนี้มีผลกับตัวเลือกพาธทั้งหมดที่รองรับการโหลดใหม่ รวมถึง `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` และ `rule_set.path`

#### 1.10.0-alpha.17

* มีการเปลี่ยนแปลงที่ค่อนข้างวุ่นวายบางส่วน **1**
* เปลี่ยนชื่อรายการกฎ `rule_set_ipcidr_match_source` **2**
* เพิ่มรายการกฎกรองที่อยู่ DNS `rule_set_ip_cidr_accept_empty` **3**
* อัปเดต quic-go เป็น v0.45.1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

บางอย่างอาจทำงานผิดพลาด โปรดช่วยกันรายงานปัญหาที่พบในรุ่นนี้

**2**:

เปลี่ยนชื่อรายการ `rule_set_ipcidr_match_source` ในกฎการกำหนดเส้นทางและกฎ DNS เป็น `rule_set_ip_cidr_match_source` และจะลบชื่อเดิมใน sing-box 1.11.0

**3**:

ดู[กฎ DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty)

#### 1.10.0-alpha.16

* เพิ่มตัวเลือกปรับแต่ง `auto-route` และ `auto-redirect` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) และ [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark)

#### 1.10.0-alpha.13

* รวมฟิลด์ที่อยู่ของ TUN เข้าด้วยกัน **1**
* เพิ่มการรองรับชุดที่อยู่เส้นทางสำหรับ auto-redirect **2**

**1**:

ดู[การย้ายระบบ](/migration/#ฟิลด์ที่อยู่ของ-tun-ถูกรวมเข้าด้วยกัน-tun-address-fields-are-merged)

**2**:

ฟีเจอร์ใหม่จะช่วยให้นำกฎ IP CIDR ปลายทางใน rule-set ที่ระบุไปตั้งค่าในไฟร์วอลล์โดยอัตโนมัติได้

ปลายทางที่ระบุหรือไม่ได้ระบุจะข้ามเส้นทางของ sing-box เพื่อให้ได้ประสิทธิภาพที่ดีขึ้น (เช่น ยังคงให้ฮาร์ดแวร์ของเราเตอร์จัดการทราฟฟิกที่เชื่อมต่อโดยตรง)

ดู [route_address_set](/configuration/inbound/tun/#route_address_set) และ [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set)

#### 1.10.0-alpha.12

* แก้ไขปัญหา auto-redirect ตั้งค่าเชน forward ของ nftables ไม่ถูกต้อง
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.9.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-alpha.10

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.9.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-alpha.8

* หยุดรองรับ go1.18 และ go1.19 **1**
* อัปเดต quic-go เป็น v0.45.0
* อัปเดตการควบคุมความแออัดแบบ BBR ของ Hysteria2
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เนื่องจากดูแลรักษาได้ยาก การคอมไพล์ sing-box 1.10.0 จึงต้องใช้ Go 1.20 ขึ้นไป

### 1.9.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-alpha.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.10.0-alpha.5

* ปรับปรุง auto-redirect **1**

**1**:

เพิ่มการรองรับ nftables และการดักรับ DNS

ขณะนี้ TUN ขาเข้าที่ใช้ `auto_route` และ `auto_redirect` ทำงานได้ตามคาดบนเราเตอร์**โดยไม่ต้องปรับแต่งเพิ่มเติม**

#### 1.10.0-alpha.4

* แก้ไข auto-redirect **1**
* ปรับปรุง auto-route บน Linux **2**

**1**:

ขณะนี้ TUN ขาเข้าที่ใช้ `auto_route` และ `auto_redirect` ทำงานได้ตามคาดบนเราเตอร์

**2**:

ขณะนี้ TUN ขาเข้าที่ใช้ `auto_route` และ `strict_route` ทำงานได้ตามคาดบนเราเตอร์และเซิร์ฟเวอร์ แต่ต้องปรับวิธีใช้ [exclude_interface](/configuration/inbound/tun/#exclude_interface)

#### 1.10.0-alpha.2

* ย้าย auto-redirect ไปไว้ใน TUN **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เพิ่มการรองรับ Linux

ดู [Tun](/configuration/inbound/tun/#auto_redirect)

#### 1.10.0-alpha.1

* ให้การกำหนดค่า JSON รองรับเครื่องหมายจุลภาคท้ายรายการ
* เพิ่ม auto-redirect แบบง่ายสำหรับ Android **1**
* เพิ่มตัวดักจับ BitTorrent **2**

**1**:

ใช้ redirect ขาเข้าในไคลเอนต์ sing-box บน Android ได้แล้ว โดยระบบจะตั้งค่าการเปลี่ยนเส้นทาง TCP ของ IPv4 ผ่าน su โดยอัตโนมัติ

ฟีเจอร์นี้อาจช่วยบรรเทาอาการของผู้ที่มีภาวะย้ำคิดย้ำทำ (OCD) บางคนที่เชื่อว่า redirect ประหยัดพลังงานได้ดีกว่าพร็อกซี HTTP ของระบบ

ดู [Redirect](/configuration/inbound/redirect/)

**2**:

ดู[การดักจับโปรโตคอล](/configuration/route/sniff/)

### 1.9.0

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.8

* อัปเดตพฤติกรรมของ `domain_suffix` **1**
* อัปเดตรูปแบบ `process_path` บน Windows **2**
* เพิ่มรายการกฎ DNS สำหรับกรองที่อยู่ **3**
* เพิ่มการรองรับตัวเลือก DNS `client-subnet` **4**
* เพิ่มการรองรับการแคชคำตอบ DNS ที่ถูกปฏิเสธ **5**
* เพิ่มตัวเลือก `bypass_domain` และ `search_domain` สำหรับพร็อกซี HTTP ของแพลตฟอร์ม **6**
* แก้ไขปัญหารายการ `rule_set_ipcidr_match_source` ที่ขาดไปในกฎ DNS **7**
* จัดการเหตุการณ์ด้านพลังงานของ Windows
* ปิดแคชของ DNS transport แบบ fake-ip เสมอเมื่อปิด `dns.independent_cache`
* ปรับปรุงพฤติกรรมการตัดทอนคำตอบ DNS
* อัปเดตโปรโตคอล Hysteria
* อัปเดต quic-go เป็น v0.43.1
* อัปเดต gVisor เป็น 20240422.0
* ลดผลกระทบจากการโจมตี TunnelVision **8**

**1**:

ดู[การย้ายระบบ](/migration/#การอัปเดตพฤติกรรมของ-domain_suffix-domain_suffix-behavior-update)

**2**:

ดู[การย้ายระบบ](/migration/#การอัปเดตรูปแบบ-process_path-บน-windows-process_path-format-update-on-windows)

**3**:

ฟีเจอร์ DNS ใหม่ช่วยให้ยกเว้นเว็บไซต์ในจีนจากพร็อกซีได้แม่นยำขึ้นผ่าน**การรั่วไหลของ DNS** อย่าใช้ DNS ในเครื่องแบบไม่เข้ารหัสหากเลือกใช้วิธีนี้

ดู[ฟิลด์ตัวกรองที่อยู่แบบเดิม](/configuration/dns/rule#ฟิลด์ตัวกรองที่อยู่แบบเดิม-legacy-address-filter-fields)

อัปเดต[ตัวอย่างไคลเอนต์](/manual/proxy/client#การข้ามทราฟฟิกสำหรับผู้ใช้ในจีน)แล้ว

**4**:

ดู [DNS](/configuration/dns) [เซิร์ฟเวอร์ DNS](/configuration/dns/server) และ[กฎ DNS](/configuration/dns/rule)

เนื่องจากฟีเจอร์นี้ทำให้คำขอ DNS ไม่รั่วไหลอีกต่อไปในกรณีที่กล่าวถึงใน `alpha.1` เราจึงอัปเดต[ตัวอย่างไคลเอนต์](/manual/proxy/client#การข้ามทราฟฟิกสำหรับผู้ใช้ในจีน)แล้ว

**5**:

ฟีเจอร์ใหม่ช่วยให้แคชผลการตรวจสอบ[ฟิลด์ตัวกรองที่อยู่แบบเดิม](/configuration/dns/rule/#ฟิลด์ตัวกรองที่อยู่แบบเดิม-legacy-address-filter-fields)ไว้ได้จนกว่าจะหมดอายุ

**6**:

ดู [TUN](/configuration/inbound/tun) ขาเข้า

**7**:

ดู[กฎ DNS](/configuration/dns/rule/)

**8**:

ดู [TunnelVision](/manual/misc/tunnelvision)

#### 1.9.0-rc.22

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-rc.20

* ให้ความสำคัญกับ `*_route_address` ก่อนใน auto-route บน Linux
* แก้ไข `*_route_address` ใน auto-route บน Darwin

#### 1.8.14

* แก้ไขปัญหา Hysteria2 เกิด panic
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-rc.18

* เพิ่มการรองรับคำนำหน้าที่กำหนดเองในตัวเลือกซับเน็ตไคลเอนต์ EDNS0
* แก้ไขปัญหา Hysteria2 ขัดข้อง
* แก้ไขปัญหา `store_rdrc` เสียหาย
* อัปเดต quic-go เป็น v0.43.1
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-rc.16

* ลดผลกระทบจากการโจมตี TunnelVision **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [TunnelVision](/manual/misc/tunnelvision)

#### 1.9.0-rc.15

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.13

* แก้ไขการแมป fake-ip
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-rc.14

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-rc.13

* อัปเดตโปรโตคอล Hysteria
* อัปเดต quic-go เป็น v0.43.0
* อัปเดต gVisor เป็น 20240422.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.12

* ขณะนี้เรามีคลังแพ็กเกจ APT และ DNF อย่างเป็นทางการแล้ว **1**
* แก้ไขค่า MTU ของแพ็กเก็ตสำหรับโปรโตคอล QUIC
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

รวมทั้งรุ่นเสถียรและรุ่นเบตา ดู <https://sing-box.sagernet.org/installation/package-manager/>

#### 1.9.0-rc.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.10

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-beta.17

* อัปเดต `quic-go` เป็น v0.42.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-beta.16

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_Apple ระงับการเผยแพร่ผ่าน TestFlight ของเราชั่วคราว (อาจเพราะมีรุ่นเบตามากเกินไป) ขณะนี้จึงยังเข้าร่วมทดสอบ ติดตั้ง หรืออัปเดตแอป sing-box รุ่นเบตาไม่ได้ โปรดรอจนกว่าจะดำเนินการเสร็จ_

#### 1.9.0-beta.14

* อัปเดต gVisor เป็น 20240212.0-65-g71212d503
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.9

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.8

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-beta.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-beta.6

* แก้ไขรายการกฎ DNS สำหรับกรองที่อยู่ **1**
* แก้ไขปัญหา DNS ขาออกตอบกลับด้วยข้อมูลผิด
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

แก้ไขปัญหากฎ DNS สำหรับกรองที่อยู่ถูกปฏิเสธอย่างไม่ถูกต้องในบางกรณี หากเปิด `store_rdrc` เพื่อบันทึกผลไว้ ให้พิจารณาล้างไฟล์แคช

#### 1.8.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.15

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.14

* ปรับปรุงพฤติกรรมการตัดทอนคำตอบ DNS
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.13

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.12

* จัดการเหตุการณ์ด้านพลังงานของ Windows
* ปิดแคชของ DNS transport แบบ fake-ip เสมอเมื่อปิด `dns.independent_cache`
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.11

* แก้ไขปัญหารายการ `rule_set_ipcidr_match_source` ที่ขาดไปในกฎ DNS **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู[กฎ DNS](/configuration/dns/rule/)

#### 1.9.0-alpha.10

* เพิ่มตัวเลือก `bypass_domain` และ `search_domain` สำหรับพร็อกซี HTTP ของแพลตฟอร์ม **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [TUN](/configuration/inbound/tun) ขาเข้า

#### 1.9.0-alpha.8

* เพิ่มการรองรับการแคชคำตอบ DNS ที่ถูกปฏิเสธ **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ฟีเจอร์ใหม่ช่วยให้แคชผลการตรวจสอบ[ฟิลด์ตัวกรองที่อยู่แบบเดิม](/configuration/dns/rule/#ฟิลด์ตัวกรองที่อยู่แบบเดิม-legacy-address-filter-fields)ไว้ได้จนกว่าจะหมดอายุ

#### 1.9.0-alpha.7

* อัปเดต gVisor เป็น 20240206.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.3

* อัปเดต `quic-go` เป็น v0.41.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.9.0-alpha.2

* เพิ่มการรองรับตัวเลือก DNS `client-subnet` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [DNS](/configuration/dns) [เซิร์ฟเวอร์ DNS](/configuration/dns/server) และ[กฎ DNS](/configuration/dns/rule)

เนื่องจากฟีเจอร์นี้ทำให้คำขอ DNS ไม่รั่วไหลอีกต่อไปในกรณีที่กล่าวถึงใน `alpha.1` เราจึงอัปเดต[ตัวอย่างไคลเอนต์](/manual/proxy/client#การข้ามทราฟฟิกสำหรับผู้ใช้ในจีน)แล้ว

#### 1.9.0-alpha.1

* อัปเดตพฤติกรรมของ `domain_suffix` **1**
* อัปเดตรูปแบบ `process_path` บน Windows **2**
* เพิ่มรายการกฎ DNS สำหรับกรองที่อยู่ **3**

**1**:

ดู[การย้ายระบบ](/migration/#การอัปเดตพฤติกรรมของ-domain_suffix-domain_suffix-behavior-update)

**2**:

ดู[การย้ายระบบ](/migration/#การอัปเดตรูปแบบ-process_path-บน-windows-process_path-format-update-on-windows)

**3**:

ฟีเจอร์ DNS ใหม่ช่วยให้ยกเว้นเว็บไซต์ในจีนจากพร็อกซีได้แม่นยำขึ้นผ่าน**การรั่วไหลของ DNS** อย่าใช้ DNS ในเครื่องแบบไม่เข้ารหัสหากเลือกใช้วิธีนี้

ดู[ฟิลด์ตัวกรองที่อยู่แบบเดิม](/configuration/dns/rule#ฟิลด์ตัวกรองที่อยู่แบบเดิม-legacy-address-filter-fields)

อัปเดต[ตัวอย่างไคลเอนต์](/manual/proxy/client#การข้ามทราฟฟิกสำหรับผู้ใช้ในจีน)แล้ว

#### 1.8.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.8.0

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.7

* ย้ายไฟล์แคชจาก Clash API ไปเป็นตัวเลือกอิสระ **1**
* เปิดตัว [rule-set](/configuration/rule-set/) **2**
* เพิ่มคำสั่ง `sing-box geoip`, `sing-box geosite` และ `sing-box rule-set` **3**
* อนุญาตให้ซ้อนกฎเชิงตรรกะ **4**
* แยกกฎ `source_ip_is_private` และ `ip_is_private` ให้เป็นอิสระ **5**
* เพิ่มข้อมูลบริบทในข้อความแจ้งข้อผิดพลาดเมื่อถอดรหัส JSON **6**
* ปฏิเสธคำค้น fake-ip ภายใน **7**
* เพิ่มการรองรับ GSO สำหรับ TUN และอินเทอร์เฟซระบบของ WireGuard **8**
* เพิ่ม `idle_timeout` สำหรับ URLTest ขาออก **9**
* เพิ่มการตรวจจับลูปแบ็กเบื้องต้น
* ปรับปรุงการใช้หน่วยความจำของการเชื่อมต่อที่ไม่ได้ใช้งาน
* อัปเดต uTLS เป็น 1.5.4 **10**
* อัปเดตไลบรารีที่ใช้ **11**

**1**:

ดู[ไฟล์แคช](/configuration/experimental/cache-file/) และ[การย้ายระบบ](/migration/#ย้ายไฟล์แคชจาก-clash-api-ไปเป็นตัวเลือกอิสระ-migrate-cache-file-from-clash-api-to-independent-options)

**2**:

rule-set คือชุดกฎอิสระที่คอมไพล์เป็นไบนารีเพื่อเพิ่มประสิทธิภาพได้ เมื่อเทียบกับทรัพยากร GeoIP และ Geosite แบบเดิม สามารถรวมกฎได้หลากหลายประเภทกว่า โหลดเร็วกว่า ใช้หน่วยความจำน้อยกว่า และอัปเดตได้โดยอัตโนมัติ

ดู[การกำหนดเส้นทาง#rule_set](/configuration/route/#rule_set) [กฎการกำหนดเส้นทาง](/configuration/route/rule/) [กฎ DNS](/configuration/dns/rule/) [rule-set](/configuration/rule-set/) [รูปแบบต้นฉบับ](/configuration/rule-set/source-format/) และ[กฎแบบไม่มีส่วนหัว](/configuration/rule-set/headless-rule/)

สำหรับการย้ายทรัพยากร GEO ดู[การย้าย GeoIP ไปใช้ rule-set](/migration/#ย้าย-geoip-ไปเป็นชุดกฎ-migrate-geoip-to-rule-sets) และ[การย้าย Geosite ไปใช้ rule-set](/migration/#ย้าย-geosite-ไปเป็นชุดกฎ-migrate-geosite-to-rule-sets)

**3**:

คำสั่งใหม่ใช้จัดการทรัพยากร GeoIP, Geosite และ rule-set รวมถึงช่วยย้ายทรัพยากร GEO ไปเป็น rule-set

**4**:

ขณะนี้กฎการกำหนดเส้นทาง กฎ DNS และกฎแบบไม่มีส่วนหัวที่เพิ่มใหม่รองรับการซ้อนกฎเชิงตรรกะแล้ว

**5**:

ไม่เคยมีประเทศ `private` ใน GeoIP จริงๆ ฟังก์ชันนี้ทำงานอยู่ใน V2Ray เมื่อเลิกใช้ GeoIP เราจึงแยกกฎนี้ออกมาเป็นอิสระ ดู[การย้ายระบบ](/migration/#ย้าย-geoip-ไปเป็นชุดกฎ-migrate-geoip-to-rule-sets)

**6**:

ขณะนี้ข้อผิดพลาดในการแยกวิเคราะห์ JSON จะระบุพาธของคีย์ปัจจุบันด้วย มีผลเฉพาะเมื่อคอมไพล์ด้วย Go 1.21+

**7**:

ขณะนี้คำค้น DNS ภายในทั้งหมดจะข้ามกฎ DNS ที่มี `server` ประเภท `fakeip` และไม่สามารถตั้งเซิร์ฟเวอร์ DNS เริ่มต้นเป็น `fakeip` ได้อีกต่อไป

การเปลี่ยนแปลงนี้มีจุดประสงค์เพื่อหยุดการใช้งานที่ไม่ถูกต้อง โดยทั่วไปคุณไม่ต้องดำเนินการใดๆ

**8**:

ดู [TUN](/configuration/inbound/tun/) ขาเข้าและ [WireGuard](/configuration/outbound/wireguard/) ขาออก

**9**:

เมื่อไม่มีการใช้งาน URLTest เป็นระยะเวลาหนึ่ง ระบบจะพักการทดสอบเวลาแฝงตามกำหนดการ

**10**:

เพิ่ม[ลายนิ้วมือ](/configuration/shared/tls#utls)ใหม่บางรายการ นอกจากนี้ตั้งแต่รุ่นนี้เป็นต้นไป uTLS ต้องใช้ Go 1.20 ขึ้นไป

**11**:

อัปเดต `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` และ `wireguard-go` เป็นรุ่นล่าสุด `quic-go` เป็น `0.40.1` และ `gvisor` เป็น `20231204.0`

#### 1.8.0-rc.11

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.8

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-rc.10

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.7

* แก้ไขพฤติกรรมการตรวจสอบ `path` ของ V2Ray transport **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [V2Ray transport](/configuration/shared/v2ray-transport/)

#### 1.8.0-rc.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-rc.3

* แก้ไขพฤติกรรมการตรวจสอบ `path` ของ V2Ray transport **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [V2Ray transport](/configuration/shared/v2ray-transport/)

#### 1.7.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-rc.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-beta.9

* เพิ่มการตรวจจับลูปแบ็กเบื้องต้น
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-alpha.17

* เพิ่มการรองรับ GSO สำหรับ TUN และอินเทอร์เฟซระบบของ WireGuard **1**
* อัปเดต uTLS เป็น 1.5.4 **2**
* อัปเดตไลบรารีที่ใช้ **3**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [TUN](/configuration/inbound/tun/) ขาเข้าและ [WireGuard](/configuration/outbound/wireguard/) ขาออก

**2**:

เพิ่ม[ลายนิ้วมือ](/configuration/shared/tls#utls)ใหม่บางรายการ นอกจากนี้ตั้งแต่รุ่นนี้เป็นต้นไป uTLS ต้องใช้ Go 1.20 ขึ้นไป

**3**:

อัปเดต `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` และ `wireguard-go` เป็นรุ่นล่าสุด และ `gvisor` เป็น `20231204.0`

อาจทำให้บางอย่างใช้งานไม่ได้ ขอให้โชคดี!

#### 1.7.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

_เนื่องจากรอมานานแล้ว เราจึงเผยแพร่รุ่นนี้โดยไม่รอการอนุมัติจาก Apple App Store อีกต่อไป การอัปเดตบนแพลตฟอร์ม Apple จะล่าช้าออกไป_

#### 1.8.0-alpha.16

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-alpha.15

* มีการเปลี่ยนแปลงที่ค่อนข้างวุ่นวายบางส่วน **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ออกแบบมาเพื่อปรับปรุงการใช้หน่วยความจำของการเชื่อมต่อที่ไม่ได้ใช้งาน อาจมีผลกับโปรโตคอลต่อไปนี้

| โปรโตคอล | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| เซิร์ฟเวอร์พร็อกซี HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplex | ✗ | ✓ |
| TLS ปกติ (Trojan/VLESS ที่ไม่มีโปรโตคอลย่อยเพิ่มเติม) | ✓ | /                |
| โปรโตคอลอื่นๆ | ✗ | ✗ |

ขณะเดียวกัน ฟังก์ชันที่มีอยู่ทั้งหมดอาจทำงานผิดพลาดได้ โปรดช่วยกันรายงานปัญหาที่พบในรุ่นนี้

#### 1.8.0-alpha.13

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-alpha.10

* เพิ่ม `idle_timeout` สำหรับ URLTest ขาออก **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อไม่มีการใช้งาน URLTest เป็นระยะเวลาหนึ่ง ระบบจะพักการทดสอบเวลาแฝงตามกำหนดการ

#### 1.7.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-alpha.8

* เพิ่มข้อมูลบริบทในข้อความแจ้งข้อผิดพลาดเมื่อถอดรหัส JSON **1**
* ปฏิเสธคำค้น fake-ip ภายใน **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ข้อผิดพลาดในการแยกวิเคราะห์ JSON จะระบุพาธของคีย์ปัจจุบันด้วย มีผลเฉพาะเมื่อคอมไพล์ด้วย Go 1.21+

**2**:

ขณะนี้คำค้น DNS ภายในทั้งหมดจะข้ามกฎ DNS ที่มี `server` ประเภท `fakeip` และไม่สามารถตั้งเซิร์ฟเวอร์ DNS เริ่มต้นเป็น `fakeip` ได้อีกต่อไป

การเปลี่ยนแปลงนี้มีจุดประสงค์เพื่อหยุดการใช้งานที่ไม่ถูกต้อง โดยทั่วไปคุณไม่ต้องดำเนินการใดๆ

#### 1.8.0-alpha.7

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.8.0-alpha.6

* แก้ไขตรรกะการจับคู่ rule-set **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ขณะนี้ถือว่ากฎที่ระบุผ่านรายการ `rule_set` รวมเป็นส่วนหนึ่งของกฎที่อ้างอิง rule-set แทนที่จะใช้ตรรกะ AND กับทุกเงื่อนไขเสมอ

#### 1.8.0-alpha.5

* เริ่มต้น rule-set แบบขนาน
* แยกกฎ `source_ip_is_private` และ `ip_is_private` ให้เป็นอิสระ **1**

**1**:

ไม่เคยมีประเทศ `private` ใน GeoIP จริงๆ ฟังก์ชันนี้ทำงานอยู่ใน V2Ray เมื่อเลิกใช้ GeoIP เราจึงแยกกฎนี้ออกมาเป็นอิสระ ดู[การย้ายระบบ](/migration/#ย้าย-geoip-ไปเป็นชุดกฎ-migrate-geoip-to-rule-sets)

#### 1.8.0-alpha.1

* ย้ายไฟล์แคชจาก Clash API ไปเป็นตัวเลือกอิสระ **1**
* เปิดตัว [rule-set](/configuration/rule-set/) **2**
* เพิ่มคำสั่ง `sing-box geoip`, `sing-box geosite` และ `sing-box rule-set` **3**
* อนุญาตให้ซ้อนกฎเชิงตรรกะ **4**

**1**:

ดู[ไฟล์แคช](/configuration/experimental/cache-file/) และ[การย้ายระบบ](/migration/#ย้ายไฟล์แคชจาก-clash-api-ไปเป็นตัวเลือกอิสระ-migrate-cache-file-from-clash-api-to-independent-options)

**2**:

rule-set คือชุดกฎอิสระที่คอมไพล์เป็นไบนารีเพื่อเพิ่มประสิทธิภาพได้ เมื่อเทียบกับทรัพยากร GeoIP และ Geosite แบบเดิม สามารถรวมกฎได้หลากหลายประเภทกว่า โหลดเร็วกว่า ใช้หน่วยความจำน้อยกว่า และอัปเดตได้โดยอัตโนมัติ

ดู[การกำหนดเส้นทาง#rule_set](/configuration/route/#rule_set) [กฎการกำหนดเส้นทาง](/configuration/route/rule/) [กฎ DNS](/configuration/dns/rule/) [rule-set](/configuration/rule-set/) [รูปแบบต้นฉบับ](/configuration/rule-set/source-format/) และ[กฎแบบไม่มีส่วนหัว](/configuration/rule-set/headless-rule/)

สำหรับการย้ายทรัพยากร GEO ดู[การย้าย GeoIP ไปใช้ rule-set](/migration/#ย้าย-geoip-ไปเป็นชุดกฎ-migrate-geoip-to-rule-sets) และ[การย้าย Geosite ไปใช้ rule-set](/migration/#ย้าย-geosite-ไปเป็นชุดกฎ-migrate-geosite-to-rule-sets)

**3**:

คำสั่งใหม่ใช้จัดการทรัพยากร GeoIP, Geosite และ rule-set รวมถึงช่วยย้ายทรัพยากร GEO ไปเป็น rule-set

**4**:

ขณะนี้กฎการกำหนดเส้นทาง กฎ DNS และกฎแบบไม่มีส่วนหัวที่เพิ่มใหม่รองรับการซ้อนกฎเชิงตรรกะแล้ว

### 1.7.0

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.6

* เพิ่ม[การรองรับการยกเว้นเส้นทาง](/configuration/inbound/tun/)สำหรับ TUN ขาเข้า
* เพิ่ม[ตัวเลือก Listen ของขาเข้า](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* เพิ่มการรองรับ [HTTPUpgrade V2Ray transport](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* ย้ายเซิร์ฟเวอร์ multiplex และ UoT ไปไว้ในขาเข้า **3**
* เพิ่มการรองรับ TCP Brutal สำหรับ multiplex **4**
* เพิ่ม `wifi_ssid` และ `wifi_bssid` ในกฎการกำหนดเส้นทางและกฎ DNS **5**
* อัปเดต quic-go เป็น v0.40.0
* อัปเดต gVisor เป็น 20231113.0

**1**:

เมื่อเปิดใช้ หากคำขอพร็อกซี UDP ระบุปลายทางเป็นโดเมน ระบบจะส่งที่อยู่ของแพ็กเก็ตเดิมกลับในคำตอบแทนโดเมนที่แมปไว้

ตัวเลือกนี้ช่วยให้ใช้ร่วมกับไคลเอนต์ที่ไม่รองรับการรับแพ็กเก็ต UDP ซึ่งระบุที่อยู่เป็นโดเมนได้ เช่น Surge

**2**:

เริ่มใช้ใน V2Ray 5.10.0

HTTPUpgrade transport แบบใหม่มีประสิทธิภาพสูงกว่า WebSocket และเหมาะกับการใช้ CDN ผิดวัตถุประสงค์มากกว่า

**3**:

ตั้งแต่ 1.7.0 เป็นต้นไป ระบบจะไม่เปิดการมัลติเพล็กซ์โดยค่าเริ่มต้นอีกต่อไป คุณต้องเปิดเองอย่างชัดเจนในตัวเลือกขาเข้า

**4**

อัลกอริทึมการควบคุมความแออัด Brutal ของ Hysteria สำหรับ TCP ต้องติดตั้งโมดูลเคอร์เนลบนเซิร์ฟเวอร์ Linux ดูรายละเอียดที่ [TCP Brutal](/configuration/shared/tcp-brutal/)

**5**:

รองรับเฉพาะในไคลเอนต์แบบกราฟิกบน Android และแพลตฟอร์ม Apple

#### 1.7.0-rc.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.7

* macOS: เพิ่มปุ่มถอนการติดตั้ง SystemExtension ในไคลเอนต์แบบกราฟิกรุ่นแยกต่างหาก
* แก้ไขปัญหาข้อมูลบริบทผู้ใช้ UDP หายไปใน TUIC/Hysteria2 ขาเข้า
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-rc.2

* แก้ไขปัญหาข้อมูลบริบทผู้ใช้ UDP หายไปใน TUIC/Hysteria2 ขาเข้า
* macOS: เพิ่มปุ่มถอนการติดตั้ง SystemExtension ในไคลเอนต์แบบกราฟิกรุ่นแยกต่างหาก

#### 1.6.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-rc.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-beta.5

* อัปเดต gVisor เป็น 20231113.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-beta.4

* เพิ่ม `wifi_ssid` และ `wifi_bssid` ในกฎการกำหนดเส้นทางและกฎ DNS **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

รองรับเฉพาะในไคลเอนต์แบบกราฟิกบน Android และแพลตฟอร์ม Apple

#### 1.7.0-beta.3

* แก้ไขปัญหาค่า TTL เป็นศูนย์ถูกรีเซ็ตผิดพลาด
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.5

* แก้ไขปัญหาโปรแกรมขัดข้องเมื่อการยืนยันตัวตนของ TUIC ขาเข้าล้มเหลว
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-beta.2

* แก้ไขปัญหาโปรแกรมขัดข้องเมื่อการยืนยันตัวตนของ TUIC ขาเข้าล้มเหลว
* อัปเดต quic-go เป็น v0.40.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-beta.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.3

* iOS/Android: แก้ไขการอัปเดตโปรไฟล์อัตโนมัติ
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-alpha.11

* iOS/Android: แก้ไขการอัปเดตโปรไฟล์อัตโนมัติ
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-alpha.10

* แก้ไขปัญหา tcp-brutal ใช้กับ TLS ไม่ได้
* แก้ไขปัญหาไคลเอนต์ Android ไม่ปิดในบางกรณี
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.1

* ขณะนี้[ไคลเอนต์ Android](/clients/android/)ของเราพร้อมให้ดาวน์โหลดใน Google Play Store แล้ว ▶️
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-alpha.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.7.0-alpha.4

* ย้ายเซิร์ฟเวอร์ multiplex และ UoT ไปไว้ในขาเข้า **1**
* เพิ่มการรองรับ TCP Brutal สำหรับ multiplex **2**

**1**:

ตั้งแต่ 1.7.0 เป็นต้นไป ระบบจะไม่เปิดการมัลติเพล็กซ์โดยค่าเริ่มต้นอีกต่อไป คุณต้องเปิดเองอย่างชัดเจนในตัวเลือกขาเข้า

**2**

อัลกอริทึมการควบคุมความแออัด Brutal ของ Hysteria สำหรับ TCP ต้องติดตั้งโมดูลเคอร์เนลบนเซิร์ฟเวอร์ Linux ดูรายละเอียดที่ [TCP Brutal](/configuration/shared/tcp-brutal/)

#### 1.7.0-alpha.3

* เพิ่มการรองรับ [HTTPUpgrade V2Ray transport](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เริ่มใช้ใน V2Ray 5.10.0

HTTPUpgrade transport แบบใหม่มีประสิทธิภาพสูงกว่า WebSocket และเหมาะกับการใช้ CDN ผิดวัตถุประสงค์มากกว่า

### 1.6.0

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.5

* ขณะนี้[ไคลเอนต์ Apple tvOS](/clients/apple/) ของเราพร้อมให้ดาวน์โหลดใน App Store แล้ว 🍎
* อัปเดตการควบคุมความแออัดแบบ BBR สำหรับ TUIC และ Hysteria2 **1**
* อัปเดตการควบคุมความแออัดแบบ brutal สำหรับ Hysteria2
* เพิ่มตัวเลือก `brutal_debug` สำหรับ Hysteria2
* อัปเดตโปรโตคอล Hysteria แบบเดิม **2**
* เพิ่มคำสั่งสร้างคู่คีย์สำหรับลงนามใบรับรอง TLS เอง
* นำ[ฟีเจอร์ที่เลิกใช้แล้ว](/deprecated/)ออกตามที่ตกลงไว้

**1**:

ยังไม่มีใครตรวจทานหรือทดสอบระดับหน่วยสำหรับโค้ดควบคุมความแออัดแบบ BBR ที่เขียนด้วย Go ชุดใดเลย การอัปเดตนี้มุ่งแก้ไขข้อบกพร่องในการส่งหลายครั้งของโค้ดเดิมและอาจทำให้เกิดปัญหาใหม่

**2**

หลังจากหารือกับผู้พัฒนาดั้งเดิม ได้อัปเดตพารามิเตอร์ brutal CC และโปรโตคอล QUIC ของโปรโตคอลเก่า (Hysteria 1) ให้สอดคล้องกับ Hysteria 2

#### 1.7.0-alpha.2

* แก้ไขข้อบกพร่องที่เกิดขึ้นใน 1.7.0-alpha.1

#### 1.7.0-alpha.1

* เพิ่ม[การรองรับการยกเว้นเส้นทาง](/configuration/inbound/tun/)สำหรับ TUN ขาเข้า
* เพิ่ม[ตัวเลือก Listen ของขาเข้า](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อเปิดใช้ หากคำขอพร็อกซี UDP ระบุปลายทางเป็นโดเมน ระบบจะส่งที่อยู่ของแพ็กเก็ตเดิมกลับในคำตอบแทนโดเมนที่แมปไว้

ตัวเลือกนี้ช่วยให้ใช้ร่วมกับไคลเอนต์ที่ไม่รองรับการรับแพ็กเก็ต UDP ซึ่งระบุที่อยู่เป็นโดเมนได้ เช่น Surge

#### 1.5.5

* แก้ไข `auto_route` สำหรับ IPv6 บน Linux **1**
* เพิ่มบิลด์สำหรับ Windows และ macOS รุ่นเก่า **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อเปิด `auto_route` และปิด `strict_route` ขณะนี้เข้าถึงอุปกรณ์จากที่อยู่ IPv6 ภายนอกได้แล้ว

**2**:

คอมไพล์ด้วย Go 1.20 ซึ่งเป็นรุ่นสุดท้ายที่ทำงานได้บน Windows 7, 8, Server 2008, Server 2012 และ macOS 10.13 High Sierra, 10.14 Mojave

#### 1.6.0-rc.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-rc.1

* เพิ่มบิลด์สำหรับ Windows และ macOS รุ่นเก่า **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

คอมไพล์ด้วย Go 1.20 ซึ่งเป็นรุ่นสุดท้ายที่ทำงานได้บน Windows 7, 8, Server 2008, Server 2012 และ macOS 10.13 High Sierra, 10.14 Mojave

#### 1.6.0-beta.4

* แก้ไข `auto_route` สำหรับ IPv6 บน Linux **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

เมื่อเปิด `auto_route` และปิด `strict_route` ขณะนี้เข้าถึงอุปกรณ์จากที่อยู่ IPv6 ภายนอกได้แล้ว

#### 1.5.4

* แก้ไขปัญหาแคช Clash ขัดข้องบนอุปกรณ์ arm32
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-beta.3

* อัปเดตโปรโตคอล Hysteria แบบเดิม **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**

หลังจากหารือกับผู้พัฒนาดั้งเดิม ได้อัปเดตพารามิเตอร์ brutal CC และโปรโตคอล QUIC ของโปรโตคอลเก่า (Hysteria 1) ให้สอดคล้องกับ Hysteria 2

#### 1.6.0-beta.2

* เพิ่มคำสั่งสร้างคู่คีย์สำหรับลงนามใบรับรอง TLS เอง
* อัปเดตการควบคุมความแออัดแบบ brutal สำหรับ Hysteria2
* แก้ไขปัญหาแคช Clash ขัดข้องบนอุปกรณ์ arm32
* อัปเดต golang.org/x/net เป็น v0.17.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-beta.3

* อัปเดตโปรโตคอล Hysteria แบบเดิม **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**

หลังจากหารือกับผู้พัฒนาดั้งเดิม ได้อัปเดตพารามิเตอร์ brutal CC และโปรโตคอล QUIC ของโปรโตคอลเก่า (Hysteria 1) ให้สอดคล้องกับ Hysteria 2

#### 1.6.0-beta.2

* เพิ่มคำสั่งสร้างคู่คีย์สำหรับลงนามใบรับรอง TLS เอง
* อัปเดตการควบคุมความแออัดแบบ brutal สำหรับ Hysteria2
* แก้ไขปัญหาแคช Clash ขัดข้องบนอุปกรณ์ arm32
* อัปเดต golang.org/x/net เป็น v0.17.0
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.5.3

* แก้ไขปัญหาความเข้ากันได้กับ Android 14
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-beta.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-alpha.5

* แก้ไขปัญหาความเข้ากันได้กับ Android 14
* อัปเดตการควบคุมความแออัดแบบ BBR สำหรับ TUIC และ Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ยังไม่มีใครตรวจทานหรือทดสอบระดับหน่วยสำหรับโค้ดควบคุมความแออัดแบบ BBR ที่เขียนด้วย Go ชุดใดเลย การอัปเดตนี้มุ่งแก้ไขปัญหาหน่วยความจำรั่วในโค้ดใหม่ที่เริ่มใช้ใน 1.6.0-alpha.1 และอาจทำให้เกิดปัญหาใหม่

#### 1.6.0-alpha.4

* เพิ่มตัวเลือก `brutal_debug` สำหรับ Hysteria2
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.5.2

* ขณะนี้[ไคลเอนต์ Apple tvOS](/clients/apple/) ของเราพร้อมให้ดาวน์โหลดใน App Store แล้ว 🍎
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-alpha.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-alpha.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.5.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.6.0-alpha.1

* อัปเดตการควบคุมความแออัดแบบ BBR สำหรับ TUIC และ Hysteria2 **1**
* อัปเดต quic-go เป็น v0.39.0
* อัปเดต gVisor เป็น 20230814.0
* นำ[ฟีเจอร์ที่เลิกใช้แล้ว](/deprecated/)ออกตามที่ตกลงไว้
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ยังไม่มีใครตรวจทานหรือทดสอบระดับหน่วยสำหรับโค้ดควบคุมความแออัดแบบ BBR ที่เขียนด้วย Go ชุดใดเลย การอัปเดตนี้มุ่งแก้ไขข้อบกพร่องในการส่งหลายครั้งของโค้ดเดิมและอาจทำให้เกิดปัญหาใหม่

### 1.5.0

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.4

* เพิ่มการรองรับ[เซิร์ฟเวอร์ ECH](/configuration/shared/tls/) สำหรับ TLS
* ปรับปรุงการกำหนดค่าไคลเอนต์ TLS ECH
* เพิ่มตัวสร้างคู่คีย์ TLS ECH **1**
* เพิ่มการรองรับ TLS ECH สำหรับโปรโตคอลที่ใช้ QUIC **2**
* ให้ตัวเลือก `set_system_proxy` ใน HTTP ขาเข้ารองรับ KDE
* เพิ่มการรองรับโปรโตคอล Hysteria2 **3**
* เพิ่มตัวเลือก `interrupt_exist_connections` สำหรับขาออก `Selector` และ `URLTest` **4**
* เพิ่มการรองรับ DNS01 Challenge สำหรับผู้ออกใบรับรอง TLS ผ่าน ACME **5**
* เพิ่มคำสั่ง `merge` **6**
* ทำเครื่องหมาย[ฟีเจอร์ที่เลิกใช้แล้ว](/deprecated/)

**1**:

คำสั่ง `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

รองรับขาเข้าและขาออกทั้งหมด รวมถึง `Naiveproxy`, `Hysteria[/2]`, `TUIC` และ `V2ray QUIC transport`

**3**:

ดู [Hysteria2 ขาเข้า](/configuration/inbound/hysteria2/) และ [Hysteria2 ขาออก](/configuration/outbound/hysteria2/)

ดูคำอธิบายโปรโตคอลได้ที่ [https://v2.hysteria.network](https://v2.hysteria.network)

**4**:

ตัดการเชื่อมต่อที่มีอยู่เมื่อขาออกที่เลือกเปลี่ยนไป

การตั้งค่านี้มีผลกับการเชื่อมต่อขาเข้าเท่านั้น ส่วนการเชื่อมต่อภายในจะถูกตัดเสมอ

**5**:

รองรับเฉพาะ `Alibaba Cloud DNS` และ `Cloudflare` ดู[ฟิลด์ ACME](/configuration/shared/tls#ฟิลด์-acme-acme-fields) และ[ฟิลด์ DNS01 Challenge](/configuration/shared/dns01_challenge/)

**6**:

คำสั่งนี้ยังอ่านทรัพยากรตามพาธที่ระบุในไฟล์การกำหนดค่า แล้วแทนที่ด้วยข้อมูลที่ฝังไว้ในการกำหนดค่า เช่น ใบรับรอง TLS หรือคีย์ส่วนตัว SSH

#### 1.5.0-rc.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.4.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.5.0-rc.5

* แก้ไขช่องโหว่จากการยืนยันตัวตนที่ไม่ถูกต้องใน SOCKS5 ขาเข้า
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**ประกาศด้านความปลอดภัย**

การอัปเดตนี้แก้ไขช่องโหว่จากการยืนยันตัวตนที่ไม่ถูกต้องใน SOCKS ขาเข้าของ sing-box ช่องโหว่นี้ทำให้ผู้โจมตีสร้างคำขอพิเศษเพื่อข้ามการยืนยันตัวตนของผู้ใช้ได้ หากคุณเปิดให้เข้าถึงเซิร์ฟเวอร์ SOCKS ที่ต้องยืนยันตัวตนในสภาพแวดล้อมที่ไม่ปลอดภัย เราขอแนะนำให้อัปเดตทันที

#### 1.4.5

* แก้ไขช่องโหว่จากการยืนยันตัวตนที่ไม่ถูกต้องใน SOCKS5 ขาเข้า
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**ประกาศด้านความปลอดภัย**

การอัปเดตนี้แก้ไขช่องโหว่จากการยืนยันตัวตนที่ไม่ถูกต้องใน SOCKS ขาเข้าของ sing-box ช่องโหว่นี้ทำให้ผู้โจมตีสร้างคำขอพิเศษเพื่อข้ามการยืนยันตัวตนของผู้ใช้ได้ หากคุณเปิดให้เข้าถึงเซิร์ฟเวอร์ SOCKS ที่ต้องยืนยันตัวตนในสภาพแวดล้อมที่ไม่ปลอดภัย เราขอแนะนำให้อัปเดตทันที

#### 1.5.0-rc.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.5.0-beta.12

* เพิ่มคำสั่ง `merge` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

คำสั่งนี้ยังอ่านทรัพยากรตามพาธที่ระบุในไฟล์การกำหนดค่า แล้วแทนที่ด้วยข้อมูลที่ฝังไว้ในการกำหนดค่า เช่น ใบรับรอง TLS หรือคีย์ส่วนตัว SSH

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

* เพิ่มการรองรับ DNS01 Challenge สำหรับผู้ออกใบรับรอง TLS ผ่าน ACME **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

รองรับเฉพาะ `Alibaba Cloud DNS` และ `Cloudflare` ดู[ฟิลด์ ACME](/configuration/shared/tls#ฟิลด์-acme-acme-fields) และ[ฟิลด์ DNS01 Challenge](/configuration/shared/dns01_challenge/)

#### 1.5.0-beta.10

* เพิ่มตัวเลือก `interrupt_exist_connections` สำหรับขาออก `Selector` และ `URLTest` **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ตัดการเชื่อมต่อที่มีอยู่เมื่อขาออกที่เลือกเปลี่ยนไป

การตั้งค่านี้มีผลกับการเชื่อมต่อขาเข้าเท่านั้น ส่วนการเชื่อมต่อภายในจะถูกตัดเสมอ

#### 1.4.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.5.0-beta.8

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.4.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.5.0-beta.6

* แก้ไขปัญหาความเข้ากันได้กับเซิร์ฟเวอร์และไคลเอนต์ Hysteria2 รุ่นทางการ
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน
* ทำเครื่องหมาย[ฟีเจอร์ที่เลิกใช้แล้ว](/deprecated/)

#### 1.5.0-beta.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน
* อัปเดตเอกสาร Hysteria2 **1**

**1**:

เพิ่มหมายเหตุเกี่ยวกับปัญหาความเข้ากันได้กับเซิร์ฟเวอร์และไคลเอนต์ Hysteria2 รุ่นทางการเมื่อใช้ `fastOpen=false` หรือ UDP MTU >= 1200

#### 1.5.0-beta.2

* เพิ่มการรองรับโปรโตคอล Hysteria2 **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ดู [Hysteria2 ขาเข้า](/configuration/inbound/hysteria2/) และ [Hysteria2 ขาออก](/configuration/outbound/hysteria2/)

ดูคำอธิบายโปรโตคอลได้ที่ [https://v2.hysteria.network](https://v2.hysteria.network)

#### 1.5.0-beta.1

* เพิ่มการรองรับ[เซิร์ฟเวอร์ ECH](/configuration/shared/tls/) สำหรับ TLS
* ปรับปรุงการกำหนดค่าไคลเอนต์ TLS ECH
* เพิ่มตัวสร้างคู่คีย์ TLS ECH **1**
* เพิ่มการรองรับ TLS ECH สำหรับโปรโตคอลที่ใช้ QUIC **2**
* ให้ตัวเลือก `set_system_proxy` ใน HTTP ขาเข้ารองรับ KDE

**1**:

คำสั่ง `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

รองรับขาเข้าและขาออกทั้งหมด รวมถึง `Naiveproxy`, `Hysteria`, `TUIC` และ `V2ray QUIC transport`

#### 1.4.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.4.0

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.3

* เพิ่มการรองรับ TUIC **1**
* เพิ่มตัวเลือก `udp_over_stream` สำหรับไคลเอนต์ TUIC **2**
* เพิ่มการรองรับ MultiPath TCP **3**
* เพิ่มตัวเลือก `include_interface` และ `exclude_interface` สำหรับ TUN ขาเข้า
* พักงานที่ทำซ้ำเมื่อไม่มีเครือข่ายหรืออุปกรณ์ไม่ได้ใช้งาน
* ปรับปรุงไคลเอนต์บน Android และแพลตฟอร์ม Apple

*1*:

ดู [TUIC ขาเข้า](/configuration/inbound/tuic/) และ [TUIC ขาออก](/configuration/outbound/tuic/)

**2**:

นี่คือ[โปรโตคอล UDP over TCP](/configuration/shared/udp-over-tcp/) ที่ปรับมาใช้กับ TUIC เพื่อให้มีโหมดรีเลย์ UDP ผ่านสตรีม QUIC ซึ่ง TUIC ไม่มีให้ เนื่องจากเป็นโปรโตคอลเสริม คุณจึงต้องใช้ sing-box หรือโปรแกรมอื่นที่เข้ากันได้กับโปรโตคอลนี้เป็นเซิร์ฟเวอร์

โหมดนี้ไม่มีประโยชน์สำหรับการพร็อกซี UDP ตามปกติ ควรใช้เฉพาะกับการรีเลย์ทราฟฟิก UDP แบบสตรีม (โดยหลักคือสตรีม QUIC)

*3*:

ต้องคอมไพล์ sing-box ด้วย Go 1.21

#### 1.4.0-rc.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.4.0-rc.2

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.4.0-rc.1

* แก้ไข UDP ของ TUIC

#### 1.4.0-beta.6

* เพิ่มตัวเลือก `udp_over_stream` สำหรับไคลเอนต์ TUIC **1**
* เพิ่มตัวเลือก `include_interface` และ `exclude_interface` สำหรับ TUN ขาเข้า
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

นี่คือ[โปรโตคอล UDP over TCP](/configuration/shared/udp-over-tcp/) ที่ปรับมาใช้กับ TUIC เพื่อให้มีโหมดรีเลย์ UDP ผ่านสตรีม QUIC ซึ่ง TUIC ไม่มีให้ เนื่องจากเป็นโปรโตคอลเสริม คุณจึงต้องใช้ sing-box หรือโปรแกรมอื่นที่เข้ากันได้กับโปรโตคอลนี้เป็นเซิร์ฟเวอร์

โหมดนี้ไม่มีประโยชน์สำหรับการพร็อกซี UDP ตามปกติ ควรใช้เฉพาะกับการรีเลย์ทราฟฟิก UDP แบบสตรีม (โดยหลักคือสตรีม QUIC)

#### 1.4.0-beta.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.4.0-beta.4

* ไคลเอนต์แบบกราฟิก: จดจำสถานะการขยายกลุ่ม
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.4.0-beta.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.4.0-beta.2

* เพิ่มการรองรับ MultiPath TCP **1**
* หยุดรองรับ QUIC บน Go 1.18 และ 1.19 เนื่องจากการเปลี่ยนแปลงจากโครงการต้นทาง
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

*1*:

ต้องคอมไพล์ sing-box ด้วย Go 1.21

#### 1.4.0-beta.1

* เพิ่มการรองรับ TUIC **1**
* พักงานที่ทำซ้ำเมื่อไม่มีเครือข่ายหรืออุปกรณ์ไม่ได้ใช้งาน
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

*1*:

ดู [TUIC ขาเข้า](/configuration/inbound/tuic/) และ [TUIC ขาออก](/configuration/outbound/tuic/)

#### 1.3.6

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.3.5

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน
* เปิดตัวแอปไคลเอนต์ [Apple tvOS](/clients/apple/) ของเรา **1**
* ให้ไคลเอนต์ Android รองรับพร็อกซีแยกตามแอปและการเรียกทำงานเมื่อติดตั้งหรืออัปเดตแอป
* ให้ไคลเอนต์ Android/iOS/macOS รองรับการแชร์โปรไฟล์

**1**:

เนื่องจากแอปต้องใช้ tvOS 17 จึงยังส่งขึ้น App Store ไม่ได้ในขณะนี้ และดาวน์โหลดได้ผ่าน TestFlight เท่านั้น

#### 1.3.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน
* ขณะนี้เราพร้อมให้ดาวน์โหลดบน [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) แล้ว ใช้ฟรีเสมอ! โปรดทราบว่าการเผยแพร่รุ่นบน Store จะล่าช้าเนื่องจากกระบวนการตรวจที่เข้มงวดขึ้นและใช้เวลานานขึ้น
* เราสร้างไคลเอนต์ macOS รุ่นแยกต่างหากแล้ว (เดิม Application Extension ต้องอาศัยการเผยแพร่ผ่าน App Store) คุณดาวน์โหลดได้จากไฟล์ที่แนบมากับรุ่นในชื่อ SFM-version-universal.zip

#### 1.3.3

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.3.1-rc.1

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3.1-beta.3

* เปิดตัวแอปไคลเอนต์ [iOS รุ่นใหม่](/clients/apple/) และ [macOS](/clients/apple/) ของเรา **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

ลิงก์ TestFlight เดิมและแอปเดิมใช้ไม่ได้แล้ว

#### 1.3.1-beta.2

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3.1-beta.1

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

### 1.3.0

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.2

* เพิ่มการรองรับ [FakeIP](/configuration/dns/fakeip/) **1**
* ปรับปรุง multiplex **2**
* เพิ่มการรองรับ[การแมป DNS ย้อนกลับ](/configuration/dns#reverse_mapping)
* เพิ่มการดำเนินการของกฎ DNS `rewrite_ttl`
* เพิ่มตัวเลือก Clash API `store_fakeip`
* ให้ขาออก [WireGuard](/configuration/outbound/wireguard#peers) รองรับเพียร์หลายราย
* เพิ่มการตรวจจับลูปแบ็ก
* ให้ Clash API ใช้ร่วมกับ Clash.Meta API ได้
* ดาวน์โหลด Yacd-meta โดยค่าเริ่มต้นหากไดเรกทอรี `external_ui` ของ Clash ที่ระบุว่างอยู่
* เพิ่มตัวเลือกพาธและส่วนหัวสำหรับ HTTP ขาออก
* ให้ URLTest ทดสอบซ้ำหลังเครือข่ายเปลี่ยน
* แก้ไขสแตก TUN แบบ `system` สำหรับ iOS
* แก้ไขตัวติดตามเครือข่ายสำหรับ Android/iOS
* อัปเดตโปรโตคอล VLESS และ XUDP
* ให้ splice ทำงานร่วมกับระบบสถิติทราฟฟิก เช่น Clash API ได้
* ลดการใช้หน่วยความจำของการเชื่อมต่อที่ไม่ได้ใช้งานลงอย่างมาก
* ปรับปรุงการแคช DNS
* เพิ่ม[ตัวเลือก](/configuration/dns#independent_cache) `independent_cache` สำหรับ DNS
* เขียนไคลเอนต์ Shadowsocks ใหม่
* ให้ VLESS ขาออกรองรับการมัลติเพล็กซ์
* เพิ่มกฎไฟร์วอลล์ Windows โดยอัตโนมัติเพื่อให้สแตก TUN ของระบบทำงานได้
* แก้ไขการรองรับ TLS 1.2 ของไคลเอนต์ ShadowTLS
* เพิ่ม[ตัวเลือก](/configuration/experimental/cache-file/#cache_id) `cache_id` สำหรับไฟล์แคช Clash
* แก้ไข DNS transport แบบ `local` สำหรับ Android

*1*:

ดูข้อมูลเพิ่มเติมใน[คำถามที่พบบ่อย](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)

*2*:

เพิ่มโปรโตคอลมัลติเพล็กซ์ใหม่ `h2mux` และตัวเลือกมัลติเพล็กซ์ `padding` ดู [Multiplex](/configuration/shared/multiplex/)

#### 1.3-rc2

* แก้ไข DNS transport แบบ `local` สำหรับ Android
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3-rc1

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3-beta14

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.3-beta13

* แก้ไขการแปลงชื่อโดเมนของ fakeip  **1**
* เลิกใช้การกำหนดเส้นทางระดับ L3
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

**1**:

หากได้ที่อยู่ปลายทางของการเชื่อมต่อมาจาก fakeip ระบบจะข้ามกฎ DNS ที่มีเซิร์ฟเวอร์ประเภท fakeip

#### 1.3-beta12

* เพิ่มกฎไฟร์วอลล์ Windows โดยอัตโนมัติเพื่อให้สแตก TUN ของระบบทำงานได้
* แก้ไขการรองรับ TLS 1.2 ของไคลเอนต์ ShadowTLS
* เพิ่ม[ตัวเลือก](/configuration/experimental/cache-file/#cache_id) `cache_id` สำหรับไฟล์แคช Clash
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.3-beta11

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3-beta10

* ปรับปรุงการคัดลอกโดยตรง **1**
* ปรับปรุงการแคช DNS
* เพิ่ม[ตัวเลือก](/configuration/dns#independent_cache) `independent_cache` สำหรับ DNS
* เขียนไคลเอนต์ Shadowsocks ใหม่ **2**
* ให้ VLESS ขาออกรองรับการมัลติเพล็กซ์
* ตั้งค่า TCP keepalive สำหรับการเชื่อมต่อ TCP ของ WireGuard ที่ใช้ gVisor
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

* ให้ splice ทำงานร่วมกับระบบสถิติทราฟฟิก เช่น Clash API ได้
* ลดการใช้หน่วยความจำของการเชื่อมต่อที่ไม่ได้ใช้งานลงอย่างมาก

**2**:

ปรับปรุงประสิทธิภาพและลดการใช้หน่วยความจำ

#### 1.3-beta9

* ปรับปรุง multiplex **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

*1*:

เพิ่มโปรโตคอลมัลติเพล็กซ์ใหม่ `h2mux` และตัวเลือกมัลติเพล็กซ์ `padding` ดู [Multiplex](/configuration/shared/multiplex/)

#### 1.2.6

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3-beta8

* แก้ไขสแตก TUN แบบ `system` สำหรับ iOS
* แก้ไขตัวติดตามเครือข่ายสำหรับ Android/iOS
* อัปเดตโปรโตคอล VLESS และ XUDP **1**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

*1*:

การอัปเดตนี้ทำให้ XUDP ใน VLESS เข้ากันไม่ได้กับรุ่นเดิมเมื่อเปิดใช้ flow แบบ vision

#### 1.3-beta7

* เพิ่มตัวเลือก `path` และ `headers` สำหรับ HTTP ขาออก
* ให้ Shadowsocks AEAD ขาเข้าแบบเดิมรองรับผู้ใช้หลายคน
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.2.4

* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.3-beta6

* แก้ไขการเชื่อมต่อใหม่ของ WireGuard
* ให้ URLTest ทดสอบซ้ำหลังเครือข่ายเปลี่ยน
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3-beta5

* ให้ Clash API ใช้ร่วมกับ Clash.Meta API ได้
* ดาวน์โหลด Yacd-meta โดยค่าเริ่มต้นหากไดเรกทอรี `external_ui` ของ Clash ที่ระบุว่างอยู่
* เพิ่มตัวเลือกพาธและส่วนหัวสำหรับ HTTP ขาออก
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

#### 1.3-beta4

* แก้ไขข้อบกพร่อง

#### 1.3-beta2

* ดาวน์โหลด clash-dashboard หากไดเรกทอรี `external_ui` ของ Clash ที่ระบุว่างอยู่
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.3-beta1

* เพิ่มการรองรับ[การแมป DNS ย้อนกลับ](/configuration/dns#reverse_mapping)
* เพิ่มการรองรับ[การกำหนดเส้นทางระดับ L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* เพิ่มการดำเนินการของกฎ DNS `rewrite_ttl`
* เพิ่มการรองรับ [FakeIP](/configuration/dns/fakeip/) **2**
* เพิ่มตัวเลือก Clash API `store_fakeip`
* ให้ขาออก [WireGuard](/configuration/outbound/wireguard#peers) รองรับเพียร์หลายราย
* เพิ่มการตรวจจับลูปแบ็ก

*1*:

ขณะนี้ใช้เพื่อ[กำหนดเส้นทางการเชื่อมต่อไปยัง WireGuard โดยตรง](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md)หรือบล็อกการเชื่อมต่อที่ชั้น IP ได้

*2*:

ดูข้อมูลเพิ่มเติมใน[คำถามที่พบบ่อย](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md)

#### 1.2.3

* เปิดตัว[แอปไคลเอนต์ Android ใหม่](/clients/android/)ของเรา
* ปรับปรุง NAT ปลายทางของ UDP ที่ระบุเป็นโดเมน
* อัปเดตโปรโตคอล reality
* แก้ไขการคำนวณ TTL ของคำตอบ DNS
* แก้ไขปัญหาความเข้ากันได้ของ V2Ray HTTP transport
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.2.2

* ยอมรับขาออก `any` ในกฎ DNS **1**
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

*1*:

ขณะนี้ใช้กฎขาออก `any` เพื่อจับคู่คำค้นที่อยู่เซิร์ฟเวอร์ได้โดยไม่ต้องใส่โดเมนของเซิร์ฟเวอร์ทั้งหมดในกฎ `domain`

#### 1.2.1

* แก้ไขปัญหาคำขอของ V2Ray HTTP transport ขาดโฮสต์เริ่มต้น
* ล้างแคช DNS บน macOS เมื่อเริ่มหรือปิด TUN
* แก้ไขปัญหาความเข้ากันได้ระหว่างการดักรับ DNS ของ TUN กับ systemd-resolved

### 1.2.0

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.1

* เปิดตัว[แอปไคลเอนต์ iOS ใหม่](/clients/apple/)ของเรา
* เปิดตัว[โปรโตคอล UDP over TCP รุ่น 2](/configuration/shared/udp-over-tcp/)
* เพิ่ม[ตัวเลือกแพลตฟอร์ม](/configuration/inbound/tun#platform)สำหรับ TUN ขาเข้า
* เพิ่ม[โปรโตคอล ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* เพิ่มการรองรับ[เซิร์ฟเวอร์ VLESS](/configuration/inbound/vless/) และ [vision](/configuration/outbound/vless#flow)
* เพิ่มการรองรับ [reality TLS](/configuration/shared/tls/)
* เพิ่ม[บริการ NTP](/configuration/ntp/)
* เพิ่มการรองรับ[เซิร์ฟเวอร์ DNS DHCP](/configuration/dns/server/)
* เพิ่มการรองรับ[การตรวจสอบคีย์โฮสต์](/configuration/outbound/ssh/)สำหรับ SSH
* เพิ่มรายการกฎ DNS [query_type](/configuration/dns/rule/)
* ให้ V2Ray transport รองรับการใช้วิธีสำรอง
* ให้ V2Ray transport ที่ใช้ HTTP รองรับเซิร์ฟเวอร์ TLS ที่กำหนดเอง
* ให้ V2Ray transport ที่ใช้ HTTP รองรับการตรวจสอบสถานะการทำงาน
* เพิ่มการรองรับการกำหนดค่าหลายชุด

#### 1.2-rc1

* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.2-beta10

* เพิ่มการรองรับการกำหนดค่าหลายชุด **1**
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

*1*:

ขณะนี้คุณระบุพารามิเตอร์ `--config` หรือ `-c` ซ้ำได้หลายครั้ง หรือใช้พารามิเตอร์ใหม่ `--config-directory` หรือ `-C` เพื่อโหลดไฟล์การกำหนดค่าทั้งหมดในไดเรกทอรีได้

ระบบจะเรียงไฟล์การกำหนดค่าที่โหลดตามชื่อ หากต้องการกำหนดลำดับการผสาน ให้ใส่ตัวเลขนำหน้าชื่อไฟล์

#### 1.1.7

* ปรับปรุงเสถียรภาพของเซิร์ฟเวอร์ VMess
* แก้ไขปัญหา `auto_detect_interface` ระบุอินเทอร์เฟซเริ่มต้นบน Windows ไม่ถูกต้อง
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.2-beta9

* เปิดตัว[โปรโตคอล UDP over TCP รุ่น 2](/configuration/shared/udp-over-tcp/)
* ให้ V2Ray transport ที่ใช้ HTTP รองรับการตรวจสอบสถานะการทำงาน
* ลบข้อจำกัดความยาวของ short_id ในการกำหนดค่า reality TLS
* แก้ไขข้อบกพร่องและอัปเดตไลบรารีที่ใช้

#### 1.2-beta8

* อัปเดตไลบรารี reality และ uTLS
* แก้ไขปัญหา `auto_detect_interface` ระบุอินเทอร์เฟซเริ่มต้นบน Windows ไม่ถูกต้อง

#### 1.2-beta7

* แก้ไขปัญหาความเข้ากันได้ระหว่างโปรโตคอลย่อย vision ของ VLESS กับไคลเอนต์ Xray-core
* ปรับปรุงเสถียรภาพของเซิร์ฟเวอร์ VMess

#### 1.2-beta6

* เปิดตัว[แอปไคลเอนต์ iOS ใหม่](/clients/apple/)ของเรา
* เพิ่ม[ตัวเลือกแพลตฟอร์ม](/configuration/inbound/tun#platform)สำหรับ TUN ขาเข้า
* ให้ V2Ray transport ที่ใช้ HTTP รองรับเซิร์ฟเวอร์ TLS ที่กำหนดเอง
* เพิ่มชุดคำสั่ง generate
* เปิดใช้ XUDP โดยค่าเริ่มต้นใน VLESS
* อัปเดตเซิร์ฟเวอร์ reality
* อัปเดตโปรโตคอล vision
* แก้ไข[ค่า flow ของผู้ใช้ในเซิร์ฟเวอร์ VLESS](/configuration/inbound/vless#usersflow)
* แก้ไขข้อบกพร่อง
* อัปเดตไลบรารีที่ใช้

#### 1.2-beta5

* เพิ่มการรองรับ[เซิร์ฟเวอร์ VLESS](/configuration/inbound/vless/) และ [vision](/configuration/outbound/vless#flow)
* เพิ่มการรองรับ [reality TLS](/configuration/shared/tls/)
* แก้ไขการจับคู่ที่อยู่ส่วนตัว

#### 1.1.6

* ปรับปรุงคำขอ VMess
* แก้ไขการเปลี่ยนเส้นทาง IPv6 บน Linux
* แก้ไขการจับคู่ GeoIP แบบ private
* แก้ไขการแยกวิเคราะห์ข้อความ UDP ของ Hysteria
* แก้ไขคำตอบ CONNECT ของ SOCKS
* ปิดการป้องกันส่วนหัว VMess เมื่อเปิดใช้ transport
* อัปเดตหมายเลขเวอร์ชันและค่า salt เริ่มต้นของ QUIC v2

#### 1.2-beta4

* เพิ่ม[บริการ NTP](/configuration/ntp/)
* ให้ ShadowTLS รองรับชื่อเซิร์ฟเวอร์หลายชื่อและผู้ใช้หลายคน
* ให้ ShadowTLS v3 รองรับโหมดเข้มงวด
* ให้ ShadowTLS v3 รองรับ uTLS

#### 1.2-beta3

* อัปเดตหมายเลขเวอร์ชันและค่า salt เริ่มต้นของ QUIC v2
* แก้ไขการทำงานของ ShadowTLS v3

#### 1.2-beta2

* เพิ่ม[โปรโตคอล ShadowTLS v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* ให้ V2Ray transport รองรับการใช้วิธีสำรอง
* แก้ไขการแยกวิเคราะห์ข้อความ UDP ของ Hysteria
* แก้ไขคำตอบ CONNECT ของ SOCKS
* ปิดการป้องกันส่วนหัว VMess เมื่อเปิดใช้ transport

#### 1.2-beta1

* เพิ่มการรองรับ[เซิร์ฟเวอร์ DNS DHCP](/configuration/dns/server/)
* เพิ่มการรองรับ[การตรวจสอบคีย์โฮสต์](/configuration/outbound/ssh/)สำหรับ SSH
* เพิ่มรายการกฎ DNS [query_type](/configuration/dns/rule/)
* เพิ่ม API [สถิติผู้ใช้](/configuration/experimental/v2ray-api/#statsusers)ของ V2Ray
* เพิ่ม API ค้นหา DNS ใหม่ของ Clash
* ปรับปรุงคำขอ VMess
* แก้ไขการเปลี่ยนเส้นทาง IPv6 บน Linux
* แก้ไขการจับคู่ GeoIP แบบ private

#### 1.1.5

* เพิ่มการรองรับ Go 1.20
* แก้ไขค่าเริ่มต้นของ DF สำหรับขาเข้า
* แก้ไขการกำหนดเส้นทางตาม auth_user สำหรับ Naive ขาเข้า
* แก้ไขส่วนหัว gRPC lite
* ไม่แยกตัวพิมพ์ใหญ่และเล็กของโดเมนในกฎการกำหนดเส้นทาง

#### 1.1.4

* แก้ไขบันทึก DNS
* แก้ไขปัญหาการเขียนข้อมูลไปยังการเชื่อมต่อ h2 ที่ปิดแล้ว
* แก้ไขการสร้าง DNS transport แบบ UDP จากที่อยู่ IPv6 ที่ระบุโดยตรง

#### 1.1.2

* แก้ไขการยืนยันตัวตนของพร็อกซี HTTP
* แก้ไขการดึงข้อมูลผู้ใช้จากการเชื่อมต่อแพ็กเก็ตแบบสตรีม
* แก้ไขค่า TTL ของคำตอบ DNS
* แก้ไขการแทนที่การเชื่อมต่อแพ็กเก็ต
* ข้ามการเขียนทับรายการยกเว้นพร็อกซีของระบบ
* ปรับปรุงบันทึก DNS

#### 1.1.1

* แก้ไขการกำหนดค่า ACME
* แก้ไขการเชื่อมต่อแพ็กเก็ตของ VMess
* ระงับการแสดงข้อผิดพลาดเมื่อตั้งค่า DF ของ quic-go

#### 1.1

* แก้ไขการปิดแคช Clash

การเปลี่ยนแปลงสำคัญตั้งแต่รุ่น 1.0

* เพิ่มการรองรับการใช้งานร่วมกับ VPNService ของ Android
* ให้ WireGuard ขาออกรองรับ TUN
* เพิ่มสแตก TUN ของระบบ
* เพิ่มตัวกรองคอมเมนต์ในการกำหนดค่า
* เพิ่มตัวเลือกให้ส่งหรือไม่ส่งส่วนหัว PROXY protocol ก็ได้
* เพิ่มการรองรับโหมด Clash และการบันทึกสถานะไว้ใช้งานครั้งถัดไป
* ให้ตัวเลือก TLS ขาออกรองรับ TLS ECH และ uTLS
* เพิ่ม simple-obfs และ v2ray-plugin ในตัว
* เพิ่ม ShadowsocksR ขาออก
* เพิ่ม VLESS ขาออกและ XUDP
* ข้ามการรอคำตอบการจับมือ TCP ของ Hysteria
* ให้ขาเข้าทุกประเภทรองรับ mux ของ V2Ray
* ให้ VMess รองรับ XUDP
* ปรับปรุงตัวเขียนข้อมูล WebSocket
* ปรับปรุงการเขียนข้อมูลกลับของ TProxy
* แก้ไขปัญหา DNS รั่วไหลจากพฤติกรรมปกติของการแปลงชื่อ DNS บน Windows เมื่อเชื่อมต่อหลายเครือข่าย
* เพิ่มตัวเลือก Listen ชื่อ sniff_timeout
* ให้ TUN รองรับเส้นทางที่กำหนดเอง
* เพิ่มตัวเลือกกำหนดไบต์สงวนของ WireGuard เอง
* แยก bind_address สำหรับ IPv4 และ IPv6
* เพิ่มการรองรับ ShadowTLS v1 และ v2

#### 1.1-rc1

* แก้ไขการกำหนดค่า TLS สำหรับเซิร์ฟเวอร์ h2
* แก้ไขปัญหาโปรแกรมขัดข้องเมื่อป้อนวิธีที่ไม่ถูกต้องใน Shadowsocks ขาเข้าที่รองรับผู้ใช้หลายคน
* แก้ไขการเปิดพอร์ตรับข้อมูล UDP
* แก้ไขการตรวจสอบแพ็กเก็ตที่ไม่ถูกต้องบน macOS

#### 1.1-beta18

* เสริมการป้องกันการตรวจสอบเชิงรุกสำหรับเซิร์ฟเวอร์ ShadowTLS **1**

**1**:

ลบตัวเลือก `fallback_after` แล้ว

#### 1.1-beta17

* แก้ไขเซิร์ฟเวอร์ ShadowTLS **1**

*1*:

เพิ่มตัวเลือก [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after)

#### 1.0.7

* เพิ่มการรองรับกำหนดเวลาสิ้นสุดแบบใหม่ของ x/h2
* แก้ไขการคัดลอกข้อมูลผ่านไปป์
* แก้ไขการถอดรหัสแพ็กเก็ต xplus
* แก้ไขการจับคู่ชื่อโปรเซสบน macOS Ventura
* แก้ไข keepalive ของ smux
* แก้ไขบัฟเฟอร์คำขอ VMess
* แก้ไข h2c transport
* แก้ไข GeoIP ของ Tor
* แก้ไขการเชื่อมต่อ UDP สำหรับไคลเอนต์ mux
* แก้ไขกลยุทธ์เริ่มต้นของ DNS transport

#### 1.1-beta16

* ปรับปรุงเซิร์ฟเวอร์ ShadowTLS
* แก้ไขกลยุทธ์เริ่มต้นของ DNS transport
* อัปเดต uTLS เป็น v1.2.0

#### 1.1-beta15

* เพิ่มการรองรับกำหนดเวลาสิ้นสุดแบบใหม่ของ x/h2
* แก้ไขการเชื่อมต่อ UDP สำหรับไคลเอนต์ mux
* แก้ไขบัฟเฟอร์ DNS
* แก้ไขการลองใหม่ของ DNS ผ่าน QUIC
* แก้ไขการสร้างการกำหนดค่า TLS
* แก้ไข ALPN ของ WebSocket
* แก้ไข GeoIP ของ Tor

#### 1.1-beta14

* ให้ Hysteria ขาเข้ารองรับผู้ใช้หลายคน **1**
* ให้ gRPC มาตรฐานรองรับไคลเอนต์ TLS ที่กำหนดเอง
* แก้ไข keepalive ของ smux
* แก้ไขบัฟเฟอร์คำขอ VMess
* แก้ไขพฤติกรรมเริ่มต้นของเซิร์ฟเวอร์ DNS ในเครื่อง
* แก้ไข h2c transport

*1*:

แทนที่ฟิลด์ `auth` และ `auth_str` ด้วยฟิลด์ `users` แล้ว

#### 1.1-beta13

* เพิ่มตัวเลือกกำหนดจำนวน worker สำหรับ WireGuard ขาออก
* แยก bind_address สำหรับ IPv4 และ IPv6
* ย้ายการจัดการ WFP ไปไว้ในโหมดกำหนดเส้นทางแบบเข้มงวด
* แก้ไขปัญหาที่ทำให้เกิด panic เมื่อปิด WireGuard ขาออก
* แก้ไขการจับคู่ชื่อโปรเซสบน macOS Ventura
* แก้ไขการย้ายการเชื่อมต่อ QUIC โดย @HyNetwork
* แก้ไขการจัดการ SNI ของไคลเอนต์ QUIC โดย @HyNetwork

#### 1.1-beta12

* แก้ไขการกำหนดค่า uTLS
* อัปเดต quic-go เป็น v0.30.0
* อัปเดต cloudflare-tls เป็น go1.18.7

#### 1.1-beta11

* เพิ่มตัวเลือกกำหนดไบต์สงวนของ WireGuard เอง
* แก้ไข ShadowTLS v2
* แก้ไข DNS transport แบบ h3
* แก้ไขการคัดลอกข้อมูลผ่านไปป์
* แก้ไขการถอดรหัสแพ็กเก็ต xplus
* แก้ไข V2Ray API
* ระงับการแสดงข้อผิดพลาดเมื่อไม่มีเครือข่าย
* ปรับปรุง DNS transport ในเครื่อง

#### 1.1-beta10

* เพิ่มตัวเลือก Listen ชื่อ [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* ให้ TUN รองรับ[เส้นทางที่กำหนดเอง](/configuration/inbound/tun#inet4_route_address) **1**
* แก้ไขตัวติดตามอินเทอร์เฟซ
* แก้ไขพื้นที่สำรองหน้าบัฟเฟอร์ของ WebSocket
* แก้ไขการจับมือของ uTLS
* แก้ไข SSH ขาออก
* แก้ไขการดักจับ ClientHello ของ QUIC ที่แบ่งเป็นส่วนย่อย
* แก้ไข DF สำหรับ Hysteria
* แก้ไขปัญหาค่าล้นใน Naive
* ตรวจสอบปลายทางก่อนเชื่อมต่อ UDP
* อัปเดต uTLS เป็น v1.1.5
* อัปเดต tfo-go เป็น v2.0.2
* อัปเดต fsnotify เป็น v1.6.0
* อัปเดต grpc เป็น v1.50.1

*1*:

ลบ `strict_route` บน Windows แล้ว

#### 1.0.6

* แก้ไข SSH ขาออก
* แก้ไขการดักจับ ClientHello ของ QUIC ที่แบ่งเป็นส่วนย่อย
* แก้ไขปัญหาค่าล้นใน Naive
* ตรวจสอบปลายทางก่อนเชื่อมต่อ UDP

#### 1.1-beta9

* แก้ไขการกำหนดเส้นทางบน Windows **1**
* เพิ่ม [API สถิติของ V2Ray](/configuration/experimental/v2ray-api/)
* เพิ่มการรองรับ ShadowTLS v2 **2**
* แก้ไขข้อบกพร่องและปรับปรุงการทำงาน

**1**:

* แก้ไขปัญหา DNS รั่วไหลจาก[พฤติกรรมปกติของการแปลงชื่อ DNS เมื่อเชื่อมต่อหลายเครือข่าย](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)ของ Windows
* ล้างแคช DNS บน Windows เมื่อเริ่มหรือปิดการทำงาน

**2**:

ดู [ShadowTLS ขาเข้า](/configuration/inbound/shadowtls#version) และ [ShadowTLS ขาออก](/configuration/outbound/shadowtls#version)

#### 1.1-beta8

* แก้ไขปัญหาทรัพยากรรั่วไหลเมื่อปิด
* ปรับปรุงตัวเขียนข้อมูล WebSocket
* ปรับปรุงการเขียนข้อมูลกลับของ TProxy
* ปรับปรุงการประมวลผล 4in6
* แก้ไขปลั๊กอิน Shadowsocks
* แก้ไขปัญหาที่อยู่ต้นทางหายไปจากการเชื่อมต่อของ transport
* แก้ไขการเชื่อมต่อ SOCKS5 ขาออกที่ใช้ FQDN
* แก้ไขการอ่านที่อยู่ต้นทางจาก grpc-go

#### 1.0.5

* แก้ไขปัญหาที่อยู่ต้นทางหายไปจากการเชื่อมต่อของ transport
* แก้ไขการเชื่อมต่อ SOCKS5 ขาออกที่ใช้ FQDN
* แก้ไขการอ่านที่อยู่ต้นทางจาก grpc-go

#### 1.1-beta7

* ให้ VMess ขาเข้ารองรับ mux ของ V2Ray และ XUDP
* ให้ VMess ขาออกรองรับ XUDP
* ปิด DF โดยค่าเริ่มต้นสำหรับ direct ขาออก
* แก้ไขข้อบกพร่องใน 1.1-beta6

#### 1.1-beta6

* เพิ่ม [URLTest ขาออก](/configuration/outbound/urltest/)
* แก้ไขข้อบกพร่องใน 1.1-beta5

#### 1.1-beta5

* แสดงแท็กในคำสั่ง version
* เปลี่ยนเส้นทางจากหน้าทักทายของ Clash ไปยัง UI ภายนอก
* ย้ายโค้ด ShadowsocksR ไปไว้ใน Clash
* ให้เลือกได้ว่าจะใช้ gVisor หรือไม่ **1**
* ปรับโครงสร้างไปใช้ miekg/dns
* ปรับโครงสร้างการควบคุมการผูกที่อยู่
* แก้ไขปัญหาการคอมไพล์บน go1.18
* แก้ไข store-selected ของ Clash
* แก้ไขการปิดการเชื่อมต่อ gRPC
* แก้ไขตรรกะการจับคู่กฎพอร์ต
* แก้ไขประเภทพร็อกซีใน Clash API

*1*:

แทนที่ build tag `no_gvisor` ด้วย `with_gvisor` แล้ว

เปลี่ยนสแตกเริ่มต้นของ TUN เป็น system

#### 1.0.4

* แก้ไขการปิดการเชื่อมต่อ gRPC
* แก้ไขตรรกะการจับคู่กฎพอร์ต
* แก้ไขประเภทพร็อกซีใน Clash API

#### 1.1-beta4

* เพิ่ม[ปลั๊กอิน Shadowsocks](/configuration/outbound/shadowsocks#plugin) แบบในตัว ได้แก่ simple-obfs และ v2ray-plugin
* เพิ่ม [ShadowsocksR ขาออก](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* เพิ่ม [VLESS ขาออกและ XUDP](/configuration/outbound/vless/)
* ข้ามการรอคำตอบการจับมือ TCP ของ Hysteria
* แก้ไขไคลเอนต์ SOCKS4
* แก้ไข Hysteria ขาเข้า
* แก้ไขการเขียนข้อมูลพร้อมกัน

#### 1.0.3

* แก้ไขไคลเอนต์ SOCKS4
* แก้ไข Hysteria ขาเข้า
* แก้ไขการเขียนข้อมูลพร้อมกัน

#### 1.1-beta3

* แก้ไขการใช้ไคลเอนต์ TLS ที่กำหนดเองในไคลเอนต์ HTTP/2
* แก้ไขข้อบกพร่องใน 1.1-beta2

#### 1.1-beta2

* เพิ่มการรองรับโหมด Clash และการบันทึกสถานะไว้ใช้งานครั้งถัดไป **1**
* ให้ตัวเลือก TLS ขาออกรองรับ TLS ECH และ uTLS **2**
* แก้ไขคำขอ SOCKS4
* แก้ไขการจัดการผลลัพธ์ DNS ที่ว่างเปล่า

*1*:

ขณะนี้รองรับการสลับโหมดผ่าน Clash API และ `store-selected` แล้ว ดู[ฟีเจอร์ทดลอง](/configuration/experimental/)

*2*:

ECH (Encrypted Client Hello) เป็นส่วนขยาย TLS ที่ช่วยให้ไคลเอนต์เข้ารหัสส่วนแรกของข้อความ ClientHello ได้ ดู [TLS#ECH](/configuration/shared/tls/#ฟิลด์-ech-ech-fields)

uTLS แยกพัฒนาจาก “crypto/tls” เพื่อป้องกันการตรวจจับลายนิ้วมือ ClientHello ดู [TLS#uTLS](/configuration/shared/tls#utls)

#### 1.0.2

* แก้ไขคำขอ SOCKS4
* แก้ไขการจัดการผลลัพธ์ DNS ที่ว่างเปล่า

#### 1.1-beta1

* เพิ่มการรองรับการใช้งานร่วมกับ VPNService ของ Android **1**
* ให้ WireGuard ขาออกรองรับ TUN **2**
* เพิ่มสแตก TUN ของระบบ **3**
* เพิ่มตัวกรองคอมเมนต์ในการกำหนดค่า **4**
* เพิ่มตัวเลือกให้ส่งหรือไม่ส่งส่วนหัว PROXY protocol ก็ได้
* ให้ smux รองรับการปิดการเชื่อมต่อด้านเดียว
* ตั้งค่า DF สำหรับ UDP โดยค่าเริ่มต้น **5**
* ตั้งค่า MTU เริ่มต้นของ TUN เป็น 9000
* อัปเดต gVisor เป็น 20220905.0

*1*:

ในรุ่นก่อนหน้า VPN ของ Android จะใช้งานไม่ได้เมื่อเปิด TUN

ขณะนี้รองรับการใช้ TUN ผ่าน VPN และ VPN ผ่าน TUN แล้ว ดู [Tun ขาเข้า](/configuration/inbound/tun#auto_route)

*2*:

ในรุ่นก่อนหน้า WireGuard ขาออกอาศัยอินเทอร์เฟซเสมือนของ gVisor ซึ่งมีประสิทธิภาพต่ำกว่า

การรองรับอินเทอร์เฟซระบบโดยอัตโนมัติทำให้ได้ประสิทธิภาพเท่ากับ wireguard-go

*3*:

ไม่ต้องพึ่ง gVisor และให้ประสิทธิภาพดีกว่าในบางกรณี

ความเข้ากันได้ต่ำกว่าและอาจใช้ไม่ได้ในบางสภาพแวดล้อม

*4*:

ขณะนี้รองรับไฟล์การกำหนดค่า JSON ที่มีคอมเมนต์แล้ว

*5*:

ขณะนี้ระบบบล็อกการแบ่งแพ็กเก็ต UDP เป็นส่วนย่อยโดยค่าเริ่มต้น

ทั้ง shadowsocks-libev, shadowsocks-rust และ quic-go ก็ปิดการแบ่งข้อมูลเป็นส่วนย่อยโดยค่าเริ่มต้นเช่นกัน

ดู[ฟิลด์ Dial](/configuration/shared/dial#udp_fragment) และ[ฟิลด์ Listen](/configuration/shared/listen#udp_fragment)

#### 1.0.1

* แก้ไขการจับคู่ที่อยู่ 4in6 ใน ip_cidr
* แก้ไขรูปแบบระดับบันทึกที่ไม่ถูกต้องใน Clash API
* แก้ไขปัญหา Clash API ไม่รู้จักประเภทพร็อกซี

#### 1.0

* แก้ไขการเชื่อมต่อใหม่ของ WireGuard
* แก้ไข Naive ขาเข้า
* แก้ไขข้อความแจ้งข้อผิดพลาดของรูปแบบ JSON
* แก้ไขการจัดการสัญญาณสิ้นสุดของ VMess
* แก้ไขข้อผิดพลาดของสตรีม Hysteria
* แก้ไขปัญหาตัวรับการเชื่อมต่อปิดเมื่อ proxyproto ล้มเหลว

#### 1.0-rc1

* แก้ไขการเขียนเวลาลงบันทึก
* แก้ไขการเขียนค่าศูนย์
* แก้ไขการเชื่อมต่อแบบขนานใน direct ขาออก
* แก้ไขการเขียนข้อมูล UDP ของ Trojan
* แก้ไขการกำหนดเส้นทาง DNS
* ให้ Geosite รองรับแอตทริบิวต์
* อัปเดตเอกสาร[ฟิลด์ Dial](/configuration/shared/dial/)

#### 1.0-beta3

* เพิ่มการรองรับ[ขาเข้าแบบต่อกันเป็นทอด](/configuration/shared/listen#detour)
* เพิ่มรายการกฎ process_path
* เพิ่มการรองรับ redirect บน macOS
* เพิ่ม[ขาเข้า](/configuration/inbound/shadowtls/) [ขาออก](/configuration/outbound/shadowtls/) และ[ตัวอย่าง](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md)สำหรับ ShadowTLS
* แก้ไขการค้นหาแพ็กเกจ Android สำหรับผู้ใช้ที่ไม่ใช่เจ้าของอุปกรณ์
* แก้ไขเงื่อนไขประเภท socksaddr
* แก้ไขสถานะเซสชัน smux
* ปรับโครงสร้างเอกสารขาเข้าและขาออก
* แก้ไขปัญหาเล็กน้อย

#### 1.0-beta2

* เพิ่มตัวเลือก strict_route สำหรับ [Tun ขาเข้า](/configuration/inbound/tun#strict_route)
* ให้ [VMess ขาออก](/configuration/outbound/vmess/#packet_encoding) รองรับ packetaddr
* เพิ่มทางเลือกสำหรับใช้งาน gRPC ที่มีประสิทธิภาพดีกว่า
* เพิ่ม[อิมเมจ Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* แก้ไขการแทนที่ปลายทางด้วยผลการดักจับโปรโตคอล

#### 1.0-beta1

* เผยแพร่รุ่นแรก

##### 2022/08/26

* แก้ไขการกำหนดเส้นทาง IPv6 บน Linux
* แก้ไขการอ่านข้อความ DNS

##### 2022/08/25

* ให้ VMess ใช้ zero แทน auto เมื่อเปิด TLS
* เพิ่มการเชื่อมต่อสำรองของ Trojan สำหรับ ALPN
* ปรับปรุงกฎ ip_cidr
* แก้ไขการจัดรูปแบบ bind_address
* แก้ไขพร็อกซี HTTP เมื่อได้รับคำตอบที่บีบอัด
* แก้ไขการกำหนดเส้นทางของการเชื่อมต่อ

##### 2022/08/24

* แก้ไขการเติมข้อมูลของ Naive
* แก้ไขพาธค้นหาบน Unix
* แก้ไขการปิดการเชื่อมต่อที่ไม่ได้รับส่งข้อมูลสองทาง
* เพิ่มการรองรับ ACME EAB
* แก้ไขปัญหาปิดก่อนกำหนดบน Windows และดักจับข้อผิดพลาดทุกประเภท
* เพิ่มเอกสารแปลภาษาจีนตัวย่อ (zh-CN) ฉบับแรก

##### 2022/08/23

* ให้ VMess และ Trojan รองรับ [V2Ray Transport](/configuration/shared/v2ray-transport/)
* อนุญาตคำขอ HTTP แบบไม่เข้ารหัสใน Naive ขาเข้า (ขณะนี้ใช้ร่วมกับ nginx ได้แล้ว)
* เพิ่มการรองรับ PROXY protocol
* คืนหน่วยความจำหลังเริ่มทำงาน
* แยกวิเคราะห์ X-Forward-For ในคำขอ HTTP
* จัดการสัญญาณ SIGHUP

##### 2022/08/22

* เพิ่มการตั้งค่ากลยุทธ์แยกตาม[เซิร์ฟเวอร์ DNS](/configuration/dns/server/)แต่ละเครื่อง
* เพิ่มที่อยู่สำหรับผูกการเชื่อมต่อในตัวเลือกขาออก

##### 2022/08/21

* เพิ่ม [Tor ขาออก](/configuration/outbound/tor/)
* เพิ่ม [SSH ขาออก](/configuration/outbound/ssh/)

##### 2022/08/20

* พยายามแยก IP ที่อยู่ในฟิลด์ FQDN ของ socksaddr ออกมา
* แก้ไขการอ่านแพ็กเกจบน Android 12
* แก้ไขการกำหนดเส้นทางบนอุปกรณ์ Android บางรุ่น
* ปรับปรุงตัวค้นหาโปรเซสบน Linux
* แก้ไขการเขียนคำขอยืนยันตัวตนด้วยชื่อผู้ใช้และรหัสผ่านของ SOCKS5
* ข้ามการผูกการเชื่อมต่อกับอินเทอร์เฟซเมื่อปลายทางเป็นที่อยู่ส่วนตัว
* เพิ่ม[การเชื่อมต่อสำรองของ Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* เพิ่ม Hysteria [ขาเข้า](/configuration/inbound/hysteria/) และ[ขาออก](/configuration/outbound/hysteria/)
* เพิ่ม[ผู้ออกใบรับรอง TLS ผ่าน ACME](/configuration/shared/tls/)
* อนุญาตให้อ่านการกำหนดค่าจาก stdin (-c stdin)
* อัปเดต gVisor เป็น 20220815.0

##### 2022/08/18

* แก้ไขการค้นหาโปรเซสเมื่อใช้สแตก lwIP
* แก้ไขปัญหาเซิร์ฟเวอร์ Shadowsocks ขัดข้อง
* แก้ไขปัญหา TUN ขัดข้องบน Darwin
* แก้ไขการเขียนบันทึกลงไฟล์

##### 2022/08/17

* ปรับปรุง DNS transport แบบอะซิงโครนัส

##### 2022/08/16

* เพิ่มรายการกฎ ip_version สำหรับการกำหนดเส้นทางและ DNS
* เพิ่ม [WireGuard](/configuration/outbound/wireguard/) ขาออก

##### 2022/08/15

* ให้การกำหนดเส้นทางของ [Tun](/configuration/inbound/tun/) รองรับกฎตาม uid, ผู้ใช้ Android และแพ็กเกจ

##### 2022/08/13

* แก้ไขการเขียนข้อมูล DNS พร้อมกัน

##### 2022/08/12

* ปรับปรุงประสิทธิภาพ
* เพิ่มตัวเลือก UoT สำหรับ [SOCKS](/configuration/outbound/socks/) ขาออก

##### 2022/08/11

* เพิ่มตัวเลือก UoT สำหรับ [Shadowsocks](/configuration/outbound/shadowsocks/) ขาออกและให้ขาเข้าทุกประเภทรองรับ UoT

##### 2022/08/10

* เพิ่ม [Naive](/configuration/inbound/naive/) ขาเข้าที่มีฟีเจอร์ครบถ้วน
* แก้ไขตัวเลือกเซิร์ฟเวอร์ DNS เริ่มต้น [#9] โดย iKirby

##### 2022/08/09

ไม่มีบันทึกการเปลี่ยนแปลงก่อนหน้านี้

[#9]: https://github.com/SagerNet/sing-box/pull/9
