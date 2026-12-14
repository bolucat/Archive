---
title: ફેરફારોની સૂચિ
---

#### 1.15.0-beta.1

* IKEv2 ક્લાયન્ટ અને સર્વર સપોર્ટ ઉમેરવામાં આવ્યો **1**
* MASQUE ક્લાયન્ટ ઇન્ટરઑપરેબિલિટીમાં સુધારો કરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

નવા [IKEv2 ક્લાયન્ટ](/configuration/endpoint/ikev2-client/) અને
[IKEv2 સર્વર](/configuration/endpoint/ikev2-server/) એન્ડપોઇન્ટ્સ IKEv2/IPsec VPN સપોર્ટ પૂરો પાડે છે.
નવું [IKEv2 DNS સર્વર](/configuration/dns/server/ikev2/) VPN સર્વર દ્વારા પૂરા પાડવામાં આવેલ DNS સેટિંગ્સનો ઉપયોગ કરે છે.

**2**:

[MASQUE ક્લાયન્ટ](/configuration/endpoint/masque-client/) હવે વધુ સર્વર્સ સાથે સુસંગતતા માટે સ્ટૅટિક ટનલ ઍડ્રેસ
અને નવા પ્રોટોકોલ વિકલ્પોને સપોર્ટ કરે છે.

#### 1.15.0-alpha.18

* Tailscale એન્ડપોઇન્ટ માટે પુનઃપ્રમાણીકરણ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

તમે હવે ગ્રાફિકલ ક્લાયન્ટ્સ, ડૅશબોર્ડ અથવા `sing-box api tailscale reauthenticate` દ્વારા લૉગ આઉટ કર્યા વિના
[Tailscale](/configuration/endpoint/tailscale/) એન્ડપોઇન્ટનું પુનઃપ્રમાણીકરણ કરી શકો છો.

#### 1.14.9

* iOS/tvOS: App Store બિલ્ડ્સમાં `tun.loopback_address` અસ્વીકાર કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.17

* tailscaleને v1.106.3 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.14.8

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.16

* ફિક્સ અને સુધારાઓ

#### 1.14.7

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.15

* ફિક્સ અને સુધારાઓ

#### 1.14.6

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.14

* go1.25 માટે સપોર્ટ દૂર કરવામાં આવ્યો **1**
* Linux ડેસ્કટોપ ક્લાયન્ટ પૅકેજ અને CLI પૅકેજ વચ્ચેનો સંઘર્ષ ફિક્સ કરવામાં આવ્યો **2**
* quic-goને v0.66.0 પર અપડેટ કરવામાં આવ્યું
* tailscaleને v1.106.1 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.15.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.26.11 જરૂરી છે.

**2**:

Linux [ડેસ્કટોપ ક્લાયન્ટ](/clients/desktop/) (`SFL`) પૅકેજનું નામ `sing-box`થી બદલીને `sfl` કરવામાં આવ્યું છે અને તે હવે
`/usr/bin/sing-box` ઇન્સ્ટોલ કરતું નથી. હાલના SFL વપરાશકર્તાઓએ નવું પૅકેજ ઇન્સ્ટોલ કરતાં પહેલાં જૂનું `sing-box` પૅકેજ
એકવાર દૂર કરવું જરૂરી છે (`/var/lib/sing-box-daemon`માં રહેલો ડિમન ડેટા સુરક્ષિત રહે છે).

#### 1.14.5

* NaiveProxyને 154.0.8037.49-2 પર અપડેટ કરવામાં આવ્યું
* Linux ડેસ્કટોપ ક્લાયન્ટ પૅકેજ અને CLI પૅકેજ વચ્ચેનો સંઘર્ષ ફિક્સ કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

Linux [ડેસ્કટોપ ક્લાયન્ટ](/clients/desktop/) (`SFL`) પૅકેજનું નામ `sing-box`થી બદલીને `sfl` કરવામાં આવ્યું છે અને તે હવે
`/usr/bin/sing-box` ઇન્સ્ટોલ કરતું નથી. હાલના SFL વપરાશકર્તાઓએ નવું પૅકેજ ઇન્સ્ટોલ કરતાં પહેલાં જૂનું `sing-box` પૅકેજ
એકવાર દૂર કરવું જરૂરી છે (`/var/lib/sing-box-daemon`માં રહેલો ડિમન ડેટા સુરક્ષિત રહે છે).

#### 1.15.0-alpha.13

* ફિક્સ અને સુધારાઓ

#### 1.14.4

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.12

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.11

* ફિક્સ અને સુધારાઓ

#### 1.14.3

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.10

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.9

* NaiveProxyને 154.0.8037.49-2 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.8

* `dns_server_address` અને `dns_search_domain` નિયમ આઇટમ્સ ઉમેરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

DNS સર્વર્સ સિસ્ટમ, DHCP અથવા VPN પાસેથી મેળવે છે તે સર્વર ઍડ્રેસ અને સર્ચ ડોમેન્સ સાથે મેળ ખાય છે.

[રૂટ નિયમ](/configuration/route/rule/#dns_server_address) અને
[DNS નિયમ](/configuration/dns/rule/#dns_server_address) જુઓ.

#### 1.14.2

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.7

* MASQUE ક્લાયન્ટ અને સર્વર સપોર્ટ ઉમેરવામાં આવ્યો **1**
* HTTP પ્રોક્સી માટે HTTP/2, HTTP/3 અને UDP સપોર્ટ ઉમેરવામાં આવ્યો **2**
* TLS માટે સંપૂર્ણ પ્રમાણપત્ર પિનિંગ ઉમેરવામાં આવ્યું **3**
* ફિક્સ અને સુધારાઓ

**1**:

નવા [MASQUE ક્લાયન્ટ](/configuration/endpoint/masque-client/) અને
[MASQUE સર્વર](/configuration/endpoint/masque-server/) એન્ડપોઇન્ટ્સ HTTP ઉપર IP પ્રોક્સિંગ
(CONNECT-IP) પૂરું પાડે છે, જે HTTP/1.1, HTTP/2 અને HTTP/3, ઍડ્રેસ અસાઇનમેન્ટ અને રૂટ જાહેરાતને સપોર્ટ કરે છે.
તે આંતરિક નેટવર્ક સ્ટૅક અથવા સિસ્ટમ TUN ઇન્ટરફેસનો ઉપયોગ કરી શકે છે.

**2**:

HTTP પ્રોક્સી અમલીકરણને ફરીથી લખવામાં આવ્યું છે, જેમાં HTTP ઇનબાઉન્ડ્સ અને આઉટબાઉન્ડ્સમાં
CONNECT-UDP દ્વારા HTTP/2, HTTP/3 અને UDP પ્રોક્સિંગ ઉમેરવામાં આવ્યું છે.

HTTP આઉટબાઉન્ડ્સ હવે HTTP/1.1 પર ઑટોમેટિક ફૉલબૅક સાથે ડિફૉલ્ટ રીતે HTTP/2નો ઉપયોગ કરે છે.
`path` અથવા `Host` હેડરનો ઉપયોગ કરતાં કન્ફિગરેશન્સ HTTP/1.1નો ઉપયોગ ચાલુ રાખે છે. `version` વિકલ્પ દ્વારા HTTP/3 સક્ષમ કરી શકાય છે.

“MASQUE VPN” શબ્દ સામાન્ય રીતે CONNECT અને CONNECT-UDPના સંયોજનને બદલે CONNECT-IPનો સંદર્ભ આપે છે,
જે HTTP પ્રોક્સિંગનો વિસ્તાર છે. IETFમાં CONNECT-UDP અને CONNECT-IPને સામૂહિક રીતે
[MASQUE](https://datatracker.ietf.org/wg/masque/about/) તરીકે ઓળખવામાં આવે છે; TCP પ્રોક્સિંગ માટેની પરંપરાગત CONNECT
પદ્ધતિ પોતે MASQUE પ્રોટોકોલ નથી.

[HTTP ઇનબાઉન્ડ](/configuration/inbound/http/) અને [HTTP આઉટબાઉન્ડ](/configuration/outbound/http/) જુઓ.

**3**:

નવા `certificate_sha256` અને `client_certificate_sha256` TLS વિકલ્પો સમગ્ર પ્રમાણપત્રના SHA-256 હૅશને
પિન કરે છે, જે હાલના પબ્લિક કી પિનિંગ વિકલ્પોને પૂરક બનાવે છે.

[TLS](/configuration/shared/tls/) જુઓ.

#### 1.15.0-alpha.6

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.5

* Tailcat સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Tailcat](https://github.com/tailscale/tailcat) એ Tailscaleનો તેના કંટ્રોલ પ્લેન વિનાનો ડેટા પ્લેન છે:
NAT ટ્રાવર્સલ સાથે, DERP દ્વારા બૂટસ્ટ્રૅપ કરાયેલ પૉઇન્ટ-ટુ-પૉઇન્ટ WireGuard ટનલ્સ.

[Tailcat ઇનબાઉન્ડ](/configuration/inbound/tailcat/) અને [Tailcat આઉટબાઉન્ડ](/configuration/outbound/tailcat/) જુઓ.

DERP સેવા નવા `verify_client_inbound` અને `verify_client_key` વિકલ્પો વડે Tailcat ક્લાયન્ટ્સની ચકાસણી કરી શકે છે,
[DERP સેવા](/configuration/service/derp/#verify_client_inbound) જુઓ.

#### 1.15.0-alpha.4

* ફિક્સ અને સુધારાઓ

#### 1.14.1

* ફિક્સ અને સુધારાઓ

#### 1.15.0-alpha.3

* નવા TCP/IP સ્ટૅક સાથે TUN પ્રદર્શનમાં નોંધપાત્ર સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

1.15.0થી, sing-tun પોતાનો TCP/IP સ્ટૅક વાપરે છે, જેમાં મહત્તમ પ્રદર્શન, ઊર્જા કાર્યક્ષમતા અને મેમરી વપરાશમાં
અગાઉના તમામ અમલીકરણો કરતાં નોંધપાત્ર સુધારા છે.
તેનો ઉપયોગ કરવા `stack` વિકલ્પ દૂર કરો.

`stack` વિકલ્પ નાપસંદ છે અને sing-box 1.17.0માં દૂર કરવામાં આવશે.
[સ્થાનાંતરણ](/migration/#tun-સ્ટૅક-સ્થાનાંતરિત-કરો-migrate-tun-stack) જુઓ.

#### 1.15.0-alpha.1

* Android માટે સંપૂર્ણ કાર્યક્ષમ `auto_redirect` અમલમાં મૂકવામાં આવ્યું **1**
* `on_demand` એન્ડપોઇન્ટ વિકલ્પ ઉમેરવામાં આવ્યો **2**
* કૅશ ફાઇલ રાઇટ બફરિંગ ઉમેરવામાં આવ્યું **3**
* ફિક્સ અને સુધારાઓ

**1**:

ગ્રાફિકલ ક્લાયન્ટની રૂટ સેવા અથવા રૂટ શેલ દ્વારા હવે Android પર `auto_redirect`ને સંપૂર્ણ સપોર્ટ છે.

[TUN](/configuration/inbound/tun/#auto_redirect) જુઓ.

**2**:

જરૂરી હોય ત્યારે એન્ડપોઇન્ટને ડિસ્કનેક્ટ કરવાની મંજૂરી આપે છે.

[WireGuard](/configuration/endpoint/wireguard/#on_demand),
[Tailscale](/configuration/endpoint/tailscale/#on_demand),
[OpenVPN ક્લાયન્ટ](/configuration/endpoint/openvpn-client/#on_demand) અને
[OpenConnect](/configuration/endpoint/openconnect/#on_demand) જુઓ.

**3**:

[કૅશ ફાઇલ](/configuration/experimental/cache-file/#buffer_size) જુઓ.

#### 1.14.0

1.13 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* iOS અને tvOS ક્લાયન્ટ્સ [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) પર પાછાં આવી ગયાં છે **1**
* OpenVPN ક્લાયન્ટ અને સર્વર સપોર્ટ ઉમેરવામાં આવ્યો **2**
* OpenConnect ક્લાયન્ટ સપોર્ટ ઉમેરવામાં આવ્યો **3**
* Snell પ્રોટોકોલ સપોર્ટ ઉમેરવામાં આવ્યો **4**
* L3 ફોરવર્ડિંગ સપોર્ટ અને bridge આઉટબાઉન્ડ ઉમેરવામાં આવ્યું **5**
* નેટવર્ક નેમસ્પેસ સપોર્ટ ઉમેરવામાં આવ્યો **6**
* sing-box API સેવા, ડૅશબોર્ડ અને રિમોટ કંટ્રોલની રજૂઆત **7**
* `api` કમાન્ડ ઉમેરવામાં આવ્યો **8**
* USB/IP સેવાઓ ઉમેરવામાં આવી **9**
* Hysteria Realm સેવા અને Hysteria2 NAT ટ્રાવર્સલ સપોર્ટ ઉમેરવામાં આવ્યો **10**
* Hysteria2 માટે Chrome QUIC ફિંગરપ્રિન્ટ પૅરોટિંગ, BBR પ્રોફાઇલ, હૉપ ઇન્ટરવલ રૅન્ડમાઇઝેશન અને gecko obfs ઉમેરવામાં આવ્યાં **11**
* `evaluate` DNS નિયમ ઍક્શન, રિસ્પૉન્સ મૅચ ફીલ્ડ્સ અને સમાંતર DNS રિસ્પૉન્સ મૂલ્યાંકન ઉમેરવામાં આવ્યાં **12**
* `ip_version` અને `query_type` હવે આંતરિક DNS લુકઅપ્સ પર પણ લાગુ પડે છે **13**
* અવ્યાખ્યાયિત નિયમ-સેટ મૅચિંગ સિમેન્ટિક્સ સુધારવામાં આવ્યા **14**
* ઑપ્ટિમિસ્ટિક DNS કૅશ ઉમેરવામાં આવ્યું **15**
* DNS ક્વેરી ટાઇમઆઉટ વિકલ્પો ઉમેરવામાં આવ્યા **16**
* mDNS DNS સર્વર અને `preferred_by` DNS નિયમ આઇટમ ઉમેરવામાં આવી **17**
* `source_mac_address` અને `source_hostname` નિયમ આઇટમ્સ ઉમેરવામાં આવી **18**
* TUN DNS મોડ કસ્ટમાઇઝ કરવાની મંજૂરી આપવામાં આવી અને ડિફૉલ્ટ રીતે ઇન્ટરફેસ DNS હાઇજૅક કરવામાં આવે છે **19**
* નવા UDP NAT વિકલ્પો ઉમેરવામાં આવ્યા **20**
* પ્રી-મૅચ માટે `sniff` સપોર્ટ ઉમેરવામાં આવ્યો **21**
* HTTP ક્લાયન્ટને એકીકૃત કરવામાં આવ્યું **22**
* HTTP/2 અને QUIC પરિમાણોને એકીકૃત કરવામાં આવ્યા **23**
* ACME સપોર્ટને પ્રમાણપત્ર પ્રદાતા સિસ્ટમમાં રિફૅક્ટર કરવામાં આવ્યો **24**
* Cloudflare Origin CA અને Tailscale પ્રમાણપત્ર પ્રદાતાઓ ઉમેરવામાં આવ્યા **25**
* TLS સ્પૂફ ઉમેરવામાં આવ્યું **26**
* Windows અને Apple TLS એન્જિન્સ તથા Apple HTTP એન્જિન ઉમેરવામાં આવ્યાં **27**
* Tailscale SSH સર્વર અને Taildrop સપોર્ટ ઉમેરવામાં આવ્યો **28**
* JSON Schema સપોર્ટ ઉમેરવામાં આવ્યો **29**
* નિયમ-સેટ્સમાં બહુવિધ ટૅગ્સ અને `initial_path` સપોર્ટ ઉમેરવામાં આવ્યો **30**
* `package_name_regex` રૂટ, DNS અને હેડલેસ નિયમ આઇટમ ઉમેરવામાં આવી
* `query_client_subnet` અને `query_dnssec` DNS નિયમ આઇટમ્સ તથા `remove_client_subnet` DNS નિયમ ઍક્શન વિકલ્પ ઉમેરવામાં આવ્યો
* SSH આઉટબાઉન્ડ માટે સાઇફર, MAC અને કી એક્સચેન્જ અલ્ગોરિધમ વિકલ્પો ઉમેરવામાં આવ્યા
* cloudflared ઇનબાઉન્ડ ઉમેરવામાં આવ્યું
* `include_mac_address` અને `exclude_mac_address` TUN વિકલ્પો ઉમેરવામાં આવ્યા
* `handshake_timeout` TLS વિકલ્પ ઉમેરવામાં આવ્યો
* Tailscale માટે `listen_port`, `accept_search_domain` વિકલ્પો ઉમેરવામાં આવ્યા
* ફૉર્મેટિંગ દરમિયાન ટિપ્પણીઓ સાચવી રાખવામાં આવે છે
* સમજૂતી અનુસાર [નાપસંદ સુવિધાઓ](/deprecated/) દૂર કરવામાં આવી
* Windows અને Linux માટે [ડેસ્કટોપ માટે sing-box](/clients/desktop/)ની રજૂઆત **31**
* iOS જેલબ્રેક રિલીઝ ઉમેરવામાં આવ્યું **32**
* Apple/Android/Desktop: JSON એડિટર કમ્પ્લીશન, પાવર રિપોર્ટ, રિપોર્ટ એક્સપોર્ટ એન્ક્રિપ્શન અને અપડેટર સુધારાઓ ઉમેરવામાં આવ્યા
* Linux પૅકેજ અને Docker માટે beta, testing અને oldstable રિલીઝ ટ્રૅક્સ ઉમેરવામાં આવ્યા **33**
* go1.24 માટે સપોર્ટ દૂર કરવામાં આવ્યો **34**
* quic-goને v0.61.0 પર અપડેટ કરવામાં આવ્યું
* gVisorને 20260727.0 પર અપડેટ કરવામાં આવ્યું
* Tailscaleને v1.102.1 પર અપડેટ કરવામાં આવ્યું
* uTLSને v1.8.7 પર અપડેટ કરવામાં આવ્યું
* NaiveProxyને v150.0.7871.63-2 પર અપડેટ કરવામાં આવ્યું

**1**:

Apple પ્લેટફૉર્મ ક્લાયન્ટ્સ નવા Apple ડેવલપર ખાતા પર સ્થાનાંતરિત થયાં છે, અને iOS
તથા tvOS ક્લાયન્ટ્સ ફરીથી App Store પર sing-box MT તરીકે ઉપલબ્ધ છે.
અગાઉના App Store વર્ઝન (sing-box VT)ના વપરાશકર્તાઓએ નવી ઍપ્લિકેશન ઇન્સ્ટોલ કરવી જરૂરી છે.

એન્ટાઇટલમેન્ટ પ્રતિબંધોને કારણે, SFM હવે macOS App Store પર ઉપલબ્ધ નથી;
તેના બદલે [સ્ટેન્ડઅલોન વર્ઝન](/clients/apple/#ડાઉનલોડ-macos-સ્ટેન્ડઅલોન-વર્ઝન-download-macos-standalone-version) વાપરો.
તેની પ્રોફાઇલ્સ અને સેટિંગ્સ અગાઉની ઍપ્લિકેશનમાંથી વારસામાં મળતાં નથી, [સ્થાનાંતરણ](/migration/#macos-સ્ટેન્ડઅલોન-ક્લાયન્ટ-ડેટા-સ્થાનાંતરિત-કરો-migrate-the-macos-standalone-client-data) જુઓ.

**2**:

નવા [OpenVPN ક્લાયન્ટ](/configuration/endpoint/openvpn-client/) અને
[OpenVPN સર્વર](/configuration/endpoint/openvpn-server/) એન્ડપોઇન્ટ્સ
માનક OpenVPN ક્લાયન્ટ્સ અને સર્વર્સ સાથે સુસંગત છે, જેમાં સ્ટૅટિક-કી મોડ,
જૂના સાઇફર્સ અને ડાયજેસ્ટ્સ, OpenVPN-સુસંગત પ્રમાણપત્ર તપાસ, અને
ટનલ ઍડ્રેસિંગ, MSS ગણતરી, રિપ્લે વિન્ડોઝ, ટાઇમર્સ અને TLS પુનઃવાટાઘાટ માટેના વિકલ્પોનો સમાવેશ થાય છે.
નવું [OpenVPN DNS સર્વર](/configuration/dns/server/openvpn/)
OpenVPN સર્વર્સ દ્વારા પુશ કરાયેલ DNS વિકલ્પોનો ઉપયોગ કરે છે. ઇન્ટરેક્ટિવ ક્લાયન્ટ પ્રમાણીકરણ
sing-box ગ્રાફિકલ ક્લાયન્ટ્સ અને
[ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard) દ્વારા ઉપલબ્ધ છે.

**3**:

નવું [OpenConnect ક્લાયન્ટ](/configuration/endpoint/openconnect/) એન્ડપોઇન્ટ
Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure
અને Juniper Network Connect VPN સર્વર્સને સપોર્ટ કરે છે, જેમાં AnyConnect માટે SSO (સિંગલ સાઇન-ઑન),
હાલના પ્રમાણીકરણ સત્રો, OIDC Bearer પ્રમાણીકરણ, AnyConnect કમ્પ્રેશન અને
[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) દ્વારા Fortinet હોસ્ટ તપાસનો સમાવેશ થાય છે.
નવું [OpenConnect DNS સર્વર](/configuration/dns/server/openconnect/) પુશ કરાયેલ સ્પ્લિટ-DNS રિઝૉલ્વર્સનો ઉપયોગ કરે છે.
ઇન્ટરેક્ટિવ પ્રમાણીકરણ sing-box ગ્રાફિકલ ક્લાયન્ટ્સ અને
[ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard) દ્વારા ઉપલબ્ધ છે.

**4**:

Surge માને છે કે ક્લોઝ્ડ-સોર્સ રહેવું અને ફેલાવો ન થવો એ
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)ને
ગુપ્ત રાખી શકે છે, પરંતુ 2026માં આ પહેલેથી જ અશક્ય છે; એ ધ્યાનમાં રાખીને કે Snell પાસે હજુ પણ એવા ફાયદા છે
જે અન્ય રૅન્ડમ-ટ્રાફિક પ્રોટોકોલ્સ પાસે નથી, જેમ કે સંપૂર્ણ TCP સિમેન્ટિક્સ સાથે મલ્ટિપ્લેક્સિંગ સપોર્ટ અને
ટ્રાફિક-લાક્ષણિકતાની વિવિધતા, અમે ફરીથી નવું બનાવવાને બદલે તેને
[Goમાં અમલમાં મૂક્યું](https://github.com/SagerNet/sing-snell), v5 QUIC પ્રોક્સી સિવાયની તમામ સુવિધાઓ સાથે,
સત્તાવાર અમલીકરણ સાથે શક્ય તેટલી સુસંગત વર્તણૂક અને ઓછામાં ઓછું તેની સમકક્ષ પ્રદર્શન સાથે.

[Snell ઇનબાઉન્ડ](/configuration/inbound/snell/) અને
[Snell આઉટબાઉન્ડ](/configuration/outbound/snell/) જુઓ.

**5**:

sing-box 1.13.0માં રજૂ કરાયેલ ICMP પ્રોક્સી સપોર્ટ પર આગળ વધીને, L3 ઇનબાઉન્ડ્સ (TUN, WireGuard અને Tailscale)માંથી
આવતો TCP અને UDP ટ્રાફિક હવે L3થી L4 રૂપાંતરણમાંથી પસાર થયા વિના સીધો જ
L3 પર WireGuard અને Tailscale એન્ડપોઇન્ટ્સ પર ફોરવર્ડ કરી શકાય છે.

નવું [`bridge`](/configuration/outbound/bridge/) આઉટબાઉન્ડ એ `direct`નું L3
સમકક્ષ છે: તે TUN અથવા અન્ય L3 એન્ડપોઇન્ટ્સમાંથી આવતા L3 ટ્રાફિક (TCP, UDP અને ICMP)ને સીધો જ નેટવર્ક ઇન્ટરફેસથી બહાર ફોરવર્ડ કરે છે.
તેને વિશેષાધિકારોની જરૂર છે અને તે Linux, macOS, Windows (WinDivert દ્વારા), રૂટેડ Android અને જેલબ્રોકન iOS પર સપોર્ટેડ છે.
તે [`preferred_by`](/configuration/route/rule/#preferred_by) રૂટ નિયમ આઇટમ સાથે પણ કામ કરે છે.

[પ્રી-મૅચ](/configuration/shared/pre-match/) જુઓ.

**6**:

નવો [`network_namespaces`](/configuration/network-namespace/) વિકલ્પ ઇનબાઉન્ડ્સ અને આઉટબાઉન્ડ્સ માટે
Linux નેટવર્ક નેમસ્પેસિસ વ્યાખ્યાયિત કરે છે, જેનો સંદર્ભ નવા tun [`netns`](/configuration/inbound/tun/#netns) ફીલ્ડ અને હાલના
[Listen](/configuration/shared/listen/#netns) તથા
[Dial](/configuration/shared/dial/#netns) `netns` ફીલ્ડ્સમાંથી ટૅગ દ્વારા લેવામાં આવે છે.

[`unshare`](/configuration/network-namespace/unshare/) પ્રકાર રૂટ વિશેષાધિકારોની જરૂર વિના સ્ટાર્ટઅપ સમયે
નેમસ્પેસ બનાવે છે: રૂટલેસ sing-box નેમસ્પેસની અંદર (`auto_route` અને `auto_redirect` સહિત) tun પૂરું પાડી શકે છે,
જેમાં `nsenter` વડે પ્રવેશી શકાય છે.

**7**:

નવી [sing-box API સેવા](/configuration/service/api/) એ ચાલી રહેલા sing-box ઇન્સ્ટન્સનું નિરીક્ષણ અને નિયંત્રણ કરવા માટેનું gRPC
સર્વર છે, જે ગ્રાફિકલ ક્લાયન્ટ્સ સ્થાનિક રીતે ઉપયોગ કરે છે તે જ ઇન્ટરફેસ પૂરું પાડે છે: સેવાની
સ્થિતિ, લૉગ્સ, આઉટબાઉન્ડ ગ્રુપ્સ (પસંદગી અને URL ટેસ્ટ્સ), Clash મોડ,
કનેક્શન ટ્રૅકિંગ, અને નેટવર્ક ગુણવત્તા ટેસ્ટ્સ, STUN ટેસ્ટ્સ તથા Tailscale ઑપરેશન્સ જેવાં ટૂલ્સ. તે
[`dashboard`](/configuration/service/api/#dashboard) વિકલ્પ દ્વારા સીધા જ તેના લિસનર પર
[sing-box-dashboard](/configuration/service/api/#dashboard) ડાઉનલોડ, અપડેટ અને સર્વ પણ કરી શકે છે.

ગ્રાફિકલ ક્લાયન્ટ્સ API સેવા ચલાવતા રિમોટ sing-box ઇન્સ્ટન્સિસને નિયંત્રિત કરી શકે છે.
[sing-box ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard)
એ API સેવા માટેનું નવું વેબ ક્લાયન્ટ છે, જે ગ્રાફિકલ ક્લાયન્ટ્સ જેવો જ લગભગ સમાન અનુભવ પૂરો પાડે છે.
એક પબ્લિક ઇન્સ્ટન્સ <http://sing-box-dashboard.sagernet.org> (શૉર્ટકટ: dash.sing-box.app) પર ઉપલબ્ધ છે.

**8**:

નવો `sing-box api` કમાન્ડ [API સેવા](/configuration/service/api/) માટેનો CLI ક્લાયન્ટ છે,
જે ગ્રાફિકલ ક્લાયન્ટ્સ અને ડૅશબોર્ડમાં ઉપલબ્ધ એ જ ઑપરેશન્સ પૂરા પાડે છે.

**9**:

નવી [USB/IP સર્વર](/configuration/service/usbip-server/) અને
[USB/IP ક્લાયન્ટ](/configuration/service/usbip-client/) સેવાઓ
[sing-usbip](https://github.com/SagerNet/sing-usbip) પર નિર્મિત [USB/IP](https://usbip.sourceforge.net/) પ્રોટોકોલ દ્વારા
USB ડિવાઇસિસ એક્સપોર્ટ અને ઇમ્પોર્ટ કરે છે, જે માનક USB/IP સાથે ઇન્ટરઑપરેબલ રહીને હૉટપ્લગ ઉમેરે છે.
કન્ફિગ દ્વારા પસંદ કરેલ લોકલ ડિવાઇસિસ એક્સપોર્ટ કરવાનું (`provider: default`) Linux, Windows અને macOS પર CLI દ્વારા ચાલે છે અને
ઉચ્ચ વિશેષાધિકારોની જરૂર છે (macOSમાં વધારામાં CGO બિલ્ડ અને બંધ System Integrity Protection જરૂરી છે).
`provider: dynamic` સાથે, ડિવાઇસિસ રનટાઇમ પર API સેવા દ્વારા ગ્રાફિકલ ક્લાયન્ટ્સ અથવા
[sing-box ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard) દ્વારા પૂરા પાડવામાં આવે છે.

**10**:

નવી [Hysteria Realm સેવા](/configuration/service/hysteria-realm/)
એ Hysteria2 NAT ટ્રાવર્સલ માટેની રેન્ડેવૂ સેવા છે. NAT પાછળના Hysteria2 સર્વર્સ નવા
[`realm`](/configuration/inbound/hysteria2/#realm) ઇનબાઉન્ડ ફીલ્ડ દ્વારા realm પર નોંધણી કરે છે, અને ક્લાયન્ટ્સ
નવા [`realm`](/configuration/outbound/hysteria2/#realm) આઉટબાઉન્ડ ફીલ્ડ દ્વારા realm મારફતે તેમની સાથે કનેક્ટ થાય છે.
[`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version)
realm કનેક્શન્સને એક જ IP વર્ઝન સુધી મર્યાદિત કરે છે, અને
[`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping)
UPnP અથવા NAT-PMP દ્વારા લોકલ ગેટવે પર UDP પોર્ટ મૅપિંગ જાળવી રાખે છે.

**11**:

Hysteria2 ક્લાયન્ટ કનેક્શન્સ હવે ડિફૉલ્ટ રીતે Chromeના QUIC હૅન્ડશેકની નકલ (પૅરોટિંગ) કરે છે,
જેનાથી હૅન્ડશેક ફિંગરપ્રિન્ટિંગ દ્વારા ટ્રાફિકને ઓળખવો વધુ મુશ્કેલ બને છે.
Chrome Ed25519 માટે સપોર્ટ જાહેર કરતું નથી, તેથી Ed25519 પ્રમાણપત્રોનો ઉપયોગ કરતા સર્વર્સ પર હૅન્ડશેક નિષ્ફળ જશે;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) જુઓ.

આ ઉપરાંત [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile),
[`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max)
અને `salamander`ની સાથે નવા QUIC ટ્રાફિક ઑબ્ફસ્કેશન પ્રકાર તરીકે `gecko` ઉમેરવામાં આવ્યું છે, જેમાં કન્ફિગર કરી શકાય તેવા
[`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) અને
[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) વિકલ્પો છે.

**12**:

રિસ્પૉન્સ મૅચ ફીલ્ડ્સ
([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns)
અને [`response_extra`](/configuration/dns/rule/#response_extra))
મૂલ્યાંકિત DNS રિસ્પૉન્સ સાથે મેળ ખાય છે. તે નવા
[`match_response`](/configuration/dns/rule/#match_response) ફીલ્ડ દ્વારા નિયંત્રિત થાય છે અને
અગાઉના [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS નિયમ ઍક્શન દ્વારા ભરાય છે;
મૂલ્યાંકિત રિસ્પૉન્સને [`respond`](/configuration/dns/rule_action/#respond) ઍક્શન દ્વારા સીધો પણ પરત કરી શકાય છે.

`evaluate` દરેક રિસ્પૉન્સને એક `tag` અસાઇન કરી શકે છે, જેનાથી બહુવિધ મૂલ્યાંકિત
રિસ્પૉન્સ એકસાથે અસ્તિત્વમાં રહી શકે છે અને ટૅગ કરેલા `match_response` નિયમો દ્વારા પસંદ કરી શકાય છે.
નવું [`race`](/configuration/dns/rule_action/#race) ફીલ્ડ રિસ્પૉન્સ-આધારિત નિયમોને સમાંતર રીતે સ્પર્ધા કરવા દે છે,
જેમાં પ્રથમ મૅચ થતો નિયમ અમલમાં આવે છે અને બાકીની ક્વેરીઝ રદ થાય છે; જ્યારે race નિયમો હજુ બાકી હોય ત્યારે
`speculative` વિકલ્પ `evaluate` અને `route` ક્વેરીઝ શરૂ કરી શકે છે.

આ DNS નિયમોમાં જૂનાં ઍડ્રેસ ફિલ્ટર ફીલ્ડ્સ (`match_response` વિના `ip_cidr`, `ip_is_private`),
જૂનો `strategy` DNS નિયમ ઍક્શન વિકલ્પ અને જૂની `rule_set_ip_cidr_accept_empty` DNS નિયમ આઇટમને નાપસંદ કરે છે;
આ ત્રણેય sing-box 1.16.0માં દૂર કરવામાં આવશે.
[સ્થાનાંતરણ](/migration/#ઍડ્રેસ-ફિલ્ટર-ફીલ્ડ્સને-પ્રતિસાદ-મૅચિંગમાં-સ્થાનાંતરિત-કરો-migrate-address-filter-fields-to-response-matching) જુઓ.

**13**:

DNS નિયમોમાં `ip_version` અને `query_type`, તથા સંદર્ભિત નિયમ-સેટ્સમાં `query_type`,
હવે દરેક DNS નિયમ મૂલ્યાંકન પર લાગુ પડે છે, જેમાં કોઈ ચોક્કસ DNS સર્વરને લક્ષ્ય ન બનાવતાં
આંતરિક ડોમેન રિઝોલ્યુશનના મૅચનો પણ સમાવેશ થાય છે (ઉદાહરણ તરીકે `server` સેટ કર્યા વિનાનું `resolve` રૂટ નિયમ ઍક્શન).
આ ફીલ્ડ્સને **12**માં નાપસંદ કરાયેલા કોઈપણ જૂનાં DNS ફીલ્ડ્સ સાથે એક જ DNS કન્ફિગરેશનમાં સંયોજિત કરવાનું હવે સપોર્ટેડ નથી
અને સ્ટાર્ટઅપ સમયે અસ્વીકારવામાં આવે છે.
[સ્થાનાંતરણ](/migration/#dns-નિયમોમાં-ip_version-અને-query_type-વર્તણૂકમાં-ફેરફારો-ip_version-and-query_type-behavior-changes-in-dns-rules) જુઓ.

**14**:

નિયમ-સેટ મૅચિંગનું વર્ણન હંમેશા મર્જ્ડ મૅચિંગ તરીકે કરવામાં આવ્યું છે: નિયમ-સેટ નિયમોનાં ફીલ્ડ્સને સંદર્ભિત નિયમમાં
મર્જ થયેલાં માનવામાં આવે છે. જોકે, આ વર્ણન ત્યારે જ સ્વાભાવિક લાગે છે જ્યારે નિયમ-સેટમાં `invert` વિના માત્ર એક જ `default`
નિયમ હોય. મર્જ્ડ મૅચિંગ હવે બરાબર આ જ કિસ્સા પૂરતું મર્યાદિત છે; અન્ય કોઈપણ સંદર્ભિત નિયમ-સેટને `other field` તરીકે
મૅચ કરવામાં આવે છે, જે ત્યારે મૅચ થાય છે જ્યારે તેનો કોઈપણ નિયમ પોતાની રીતે મૅચ થાય.
સુધારેલા કિસ્સાઓમાં અગાઉની વર્તણૂક અસરકારક રીતે અવ્યાખ્યાયિત, અસ્વાભાવિક અને સમજવામાં મુશ્કેલ હતી,
તેથી અમે આને બ્રેકિંગ ચેન્જ માનતા નથી — સિવાય કે એવાં કન્ફિગરેશન્સ માટે જે તેમના લેખકને કારણ સમજ્યા વિના કામ કરતાં હતાં.

**15**:

ઑપ્ટિમિસ્ટિક DNS કૅશ એક્સપાયર થયેલા કૅશ રિસ્પૉન્સને બૅકગ્રાઉન્ડમાં રિફ્રેશ કરતી વખતે તરત જ પરત કરે છે,
જેનાથી વારંવારની ક્વેરીઝ માટે ટેઇલ લેટન્સી ઘટે છે. તેને DNS વિકલ્પોમાં [`optimistic`](/configuration/dns/#optimistic) દ્વારા સક્ષમ કરવામાં આવે છે,
અને નવા [`store_dns`](/configuration/experimental/cache-file/#store_dns) કૅશ ફાઇલ વિકલ્પ સાથે પુનઃશરૂ કર્યા પછી પણ સાચવી શકાય છે.
DNS નિયમ ઍક્શન્સ અને `resolve` રૂટ નિયમ ઍક્શન પર પ્રતિ-ક્વેરી
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ફીલ્ડ પણ ઉપલબ્ધ છે.

આ `independent_cache` DNS વિકલ્પ અને `store_rdrc` કૅશ ફાઇલ વિકલ્પ (જેનું સ્થાન `store_dns`એ લીધું છે)ને નાપસંદ કરે છે;
બંને sing-box 1.16.0માં દૂર કરવામાં આવશે.
[સ્થાનાંતરણ](/migration/#સ્વતંત્ર-dns-કૅશ-સ્થાનાંતરિત-કરો-migrate-independent-dns-cache) જુઓ.

**16**:

[`dns.timeout`](/configuration/dns/#timeout) ઉમેરવામાં આવ્યું છે, જેમાં
[DNS નિયમ ઍક્શન](/configuration/dns/rule_action/#timeout) અને
[`resolve` રૂટ નિયમ ઍક્શન](/configuration/route/rule_action/#timeout) દ્વારા પ્રતિ-ક્વેરી ઓવરરાઇડ્સ,
તથા [`domain_resolver`](/configuration/shared/dial/#domain_resolver) પર `timeout` ફીલ્ડ ઉપલબ્ધ છે.

**17**:

નવું [mDNS DNS સર્વર](/configuration/dns/server/mdns/) લોકલ નેટવર્ક પર મલ્ટિકાસ્ટ દ્વારા ક્વેરીઝ મોકલે છે.
ડિફૉલ્ટ [લોકલ DNS સર્વર](/configuration/dns/server/local/) પણ `*.local.` અને IPv4/IPv6 લિંક-લોકલ રિવર્સ ઝોન્સને રિઝૉલ્વ કરે છે,
અને નવો [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) વિકલ્પ
[નેઇબર રિઝૉલ્વર](/configuration/shared/neighbor/)માંથી સિંગલ-લેબલ હોસ્ટ્સનો જવાબ આપે છે.

નવી [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS નિયમ આઇટમ એવા ડોમેન્સ સાથે મેળ ખાય છે
જેને સૂચિબદ્ધ DNS સર્વર્સ તેમનાં પસંદગીનાં નામો માને છે. સપોર્ટેડ સર્વર પ્રકારોમાં `hosts`,
`local`, `mdns`, `tailscale`, `openvpn`, `openconnect` અને `resolved`નો સમાવેશ થાય છે.

**18**:

[નેઇબર રિઝોલ્યુશન](/configuration/shared/neighbor/) દ્વારા MAC ઍડ્રેસ અને હોસ્ટનેમ વડે LAN ડિવાઇસિસને મૅચ કરવા માટે નવી નિયમ આઇટમ્સ.
Linux, macOS પર અથવા Android અને macOS પરના ગ્રાફિકલ ક્લાયન્ટ્સમાં સપોર્ટેડ છે.

[રૂટ નિયમ](/configuration/route/rule/#source_mac_address) અને
[DNS નિયમ](/configuration/dns/rule/#source_mac_address) જુઓ.

**19**:

TUN ઇનબાઉન્ડ પર [`dns_mode`](/configuration/inbound/tun/#dns_mode) અને
[`dns_address`](/configuration/inbound/tun/#dns_address) ઉમેરવામાં આવ્યાં છે.
ડિફૉલ્ટ `hijack` મોડ હવે પ્લેટફૉર્મનું નેટિવ ઇન્ટરફેસ DNS સેટ કરે છે
(Linux પર `systemd-resolved`, Windows અને Apple પર પ્રતિ-ઇન્ટરફેસ DNS) અને પ્લેટફૉર્મ-સ્તરનું DNS હાઇજૅકિંગ ઇન્સ્ટોલ કરે છે
(Linux પર `iproute2` નિયમ, `auto_redirect` સક્ષમ હોય ત્યારે nftables DNAT, Windows પર `strict_route` સક્ષમ હોય ત્યારે WFP ફિલ્ટર્સ).

**20**:

નવાં [UDP NAT](/configuration/shared/udp-nat/) ફીલ્ડ્સ
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) અને
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN અને TProxy ઇનબાઉન્ડ્સ તથા WireGuard એન્ડપોઇન્ટ માટે
NAT મૅપિંગ અને ફિલ્ટરિંગ વર્તણૂક તેમજ મહત્તમ UDP NAT સત્રોની સંખ્યા કન્ફિગર કરે છે.

**21**:

`sniff` ઍક્શન હવે UDP કનેક્શન્સ માટે પ્રી-મૅચમાં કામ કરે છે.

[પ્રી-મૅચ](/configuration/shared/pre-match/#sniff) જુઓ.

**22**:

નવો ટૉપ-લેવલ [`http_clients`](/configuration/shared/http-client/) વિકલ્પ ફરીથી વાપરી શકાય તેવા HTTP ક્લાયન્ટ્સ
(એન્જિન, વર્ઝન, ડાયલર, TLS, HTTP/2 અને QUIC પરિમાણો) વ્યાખ્યાયિત કરે છે. આઉટબાઉન્ડ HTTP વિનંતીઓ કરતાં ઘટકો
— રિમોટ નિયમ-સેટ્સ, ACME અને Cloudflare Origin CA પ્રમાણપત્ર પ્રદાતાઓ, તથા DERP `verify_client_url` — હવે
ઇનલાઇન HTTP ક્લાયન્ટ ઑબ્જેક્ટ અથવા `http_clients` એન્ટ્રીનો ટૅગ સ્વીકારે છે, જે અગાઉ દરેક ઘટકમાં ઇનલાઇન રહેલાં
ડાયલ અને TLS ફીલ્ડ્સનું સ્થાન લે છે.

[`route.default_http_client`](/configuration/route/#default_http_client)
રિમોટ નિયમ-સેટ્સ માટે ડિફૉલ્ટ ક્લાયન્ટ પસંદ કરે છે. જૂનો ફૉલબૅક (`http_clients` સંપૂર્ણપણે ખાલી હોય ત્યારે ડિફૉલ્ટ આઉટબાઉન્ડ વાપરવું)
નાપસંદ છે અને જૂના `download_detour` રિમોટ નિયમ-સેટ વિકલ્પ સાથે sing-box 1.16.0માં દૂર કરવામાં આવશે.

**23**:

[HTTP/2](/configuration/shared/http2/) અને
[QUIC](/configuration/shared/quic/) પરિમાણો હવે QUIC-આધારિત આઉટબાઉન્ડ્સ
([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/),
[TUIC](/configuration/outbound/tuic/)) અને HTTP/2 અથવા HTTP/3 ચલાવતા HTTP ક્લાયન્ટ્સમાં સામાન્ય રીતે શેર કરવામાં આવે છે.

આ Hysteria v1 ટ્યુનિંગ ફીલ્ડ્સ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` અને
`disable_mtu_discovery`ને નાપસંદ કરે છે; તે sing-box 1.16.0માં દૂર કરવામાં આવશે.

**24**:

TLSમાં ઇનલાઇન ACME વિકલ્પો નાપસંદ છે અને તેને નવા
[`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS ફીલ્ડ દ્વારા સંદર્ભિત
[પ્રમાણપત્ર પ્રદાતા](/configuration/shared/tls/#certificate_provider) સિસ્ટમ દ્વારા બદલવામાં આવ્યા છે.
[ACME](/configuration/shared/certificate-provider/acme/) પ્રદાતા `account_key`, `key_type`, `profile` (IP ઍડ્રેસ પ્રમાણપત્રો સહિત)
અને `http_client` વિકલ્પો ઉમેરે છે, અને [DNS-01 ચૅલેન્જ](/configuration/shared/dns01_challenge/) પ્રદાતાઓને
`ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` અને `override_domain` વિકલ્પો મળે છે.
[સ્થાનાંતરણ](/migration/#ઇનલાઇન-acmeને-પ્રમાણપત્ર-પ્રદાતામાં-સ્થાનાંતરિત-કરો-migrate-inline-acme-to-certificate-provider) જુઓ.

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/)
અને [Tailscale](/configuration/shared/certificate-provider/tailscale/) જુઓ.

**26**:

આઉટબાઉન્ડ TLS [`spoof`](/configuration/shared/tls/#spoof) અને
[`spoof_method`](/configuration/shared/tls/#spoof_method) ફીલ્ડ્સ, તથા
[`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) રૂટ નિયમ ઍક્શન ફીલ્ડ્સ ઉમેરવામાં આવ્યાં છે.
સક્ષમ હોય ત્યારે, SNI-ફિલ્ટરિંગ મિડલબૉક્સિસને છેતરવા માટે વાસ્તવિક હૅન્ડશેક પહેલાં વ્હાઇટલિસ્ટ કરેલ SNI ધરાવતું બનાવટી ClientHello
મોકલવામાં આવે છે. Linux અને macOS પર `CAP_NET_RAW` + `CAP_NET_ADMIN` અથવા રૂટ અને Windows પર ઍડ્મિનિસ્ટ્રેટર વિશેષાધિકારોની
જરૂર છે (ARM64 સપોર્ટેડ નથી).

**27**:

આઉટબાઉન્ડ TLS [`engine`](/configuration/shared/tls/#engine) માટેનું નવું `windows` મૂલ્ય Windows બિલ્ડ 17763 અથવા ત્યારબાદના પર
SSPI દ્વારા Schannel મારફતે TLS હૅન્ડશેક રૂટ કરે છે.

આઉટબાઉન્ડ TLS `engine` માટેનું નવું `apple` મૂલ્ય `Network.framework` દ્વારા TLS હૅન્ડશેક રૂટ કરે છે,
અને નવું `apple` [HTTP ક્લાયન્ટ `engine`](/configuration/shared/http-client/#engine) `NSURLSession` દ્વારા HTTP વિનંતીઓ રૂટ કરે છે.

**28**:

નવું [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ફીલ્ડ tailnet પોર્ટ 22 પર Tailscale SSH સર્વર ચલાવે છે,
જેનો ઍક્સેસ Tailscale ઍડ્મિન કન્સોલમાં SSH ACL દ્વારા નિયંત્રિત થાય છે.

[Tailscale](/configuration/endpoint/tailscale/) એન્ડપોઇન્ટ્સ હવે
[Taildrop](https://tailscale.com/kb/1106/taildrop)ને પણ સપોર્ટ કરે છે. પ્રાપ્ત ફાઇલો
[`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) દ્વારા કન્ફિગર કરાયેલ ડિરેક્ટરીમાં સંગ્રહિત થાય છે;
ફાઇલો ગ્રાફિકલ ક્લાયન્ટ્સ, ડૅશબોર્ડ અથવા `sing-box api` કમાન્ડ દ્વારા મોકલી અને મેનેજ કરી શકાય છે.

**29**:

sing-box હવે તેના કન્ફિગરેશન માટે [JSON Schema](/configuration/schema/) પૂરું પાડે છે, જે સુસંગત એડિટર્સમાં કમ્પ્લીશન
અને વૅલિડેશન સક્ષમ કરે છે. દસ્તાવેજીકરણ સાથે પ્રકાશિત સ્કીમાને નવા ટૉપ-લેવલ `$schema` ફીલ્ડ વડે પસંદ કરી શકાય છે,
જ્યારે નવો `sing-box schema` કમાન્ડ વર્તમાન બાઇનરી અને તેના બિલ્ડ ટૅગ્સ સાથે મેળ ખાતો સ્કીમા જનરેટ કરે છે.

**30**:

નિયમ-સેટ [`tag`](/configuration/rule-set/#tag) ફીલ્ડ હવે એકસાથે અન્ય વિકલ્પો શેર કરતા બહુવિધ નિયમ-સેટ્સ વ્યાખ્યાયિત કરવા માટે
ટૅગ્સની સૂચિ સ્વીકારે છે, જેમાં `path` અથવા `url`માં રહેલા `{tag}` પ્લેસહોલ્ડરને દરેક ટૅગ દ્વારા બદલવામાં આવે છે.
નવો [`initial_path`](/configuration/rule-set/#initial_path) વિકલ્પ રિમોટ નિયમ-સેટ્સ માટે પ્રારંભિક સામગ્રી પૂરી પાડે છે.

**31**:

નવો [ડેસ્કટોપ માટે sing-box](/clients/desktop/) ક્લાયન્ટ અન્ય માનક sing-box ગ્રાફિકલ ક્લાયન્ટ્સ જેવો જ અનુભવ પૂરો પાડે છે,
Windows 10+ (x64 / x86 / arm64) અને Linux (x64 / arm64 / armv7l) માટે ઉપલબ્ધ છે, અને
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) પરથી વિતરિત થાય છે.

**32**:

iOS [Apple માટે sing-box](/clients/apple/) ક્લાયન્ટનું નવું જેલબ્રેક બિલ્ડ ઉપલબ્ધ છે, જે રૂટલેસ iOS 15.0+ માટે
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) પરથી `.deb` (`SFI-iphoneos-arm64.deb`) તરીકે વિતરિત થાય છે.
App Store અને TestFlight બિલ્ડ્સથી વિપરીત, તે ડિવાઇસ પર [Tailscale SSH સર્વર](/configuration/endpoint/tailscale/#ssh_server) ચલાવી શકે છે
અને રૂટ તથા DNS નિયમોમાં [પ્રોસેસ મૅચિંગ](/configuration/route/rule/#process_name)ને સપોર્ટ કરે છે.

**33**:

Linux પૅકેજીસ અને Docker ઇમેજીસ હવે ચાર ટ્રૅક્સમાં પ્રકાશિત થાય છે:
`sing-box` / `latest` (સ્ટેબલ રિલીઝ), `sing-box-beta` / `latest-beta` (સ્ટેબલ પ્રી-રિલીઝ),
`sing-box-testing` / `latest-testing` (ટેસ્ટિંગ બ્રાન્ચ), અને `sing-box-oldstable` / `latest-oldstable` (અગાઉની સ્ટેબલ બ્રાન્ચ).

**34**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.14.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.25 જરૂરી છે.

#### 1.14.0-rc.5

* ફિક્સ અને સુધારાઓ

#### 1.13.21

* ફિક્સ અને સુધારાઓ

#### 1.14.0-rc.4

* ફિક્સ અને સુધારાઓ

#### 1.13.20

* ફિક્સ અને સુધારાઓ

#### 1.14.0-rc.2

* Apple પ્લેટફૉર્મ ક્લાયન્ટ્સને નવા Apple ડેવલપર ખાતા પર સ્થાનાંતરિત કરવામાં આવ્યાં **1**
* ફિક્સ અને સુધારાઓ

**1**:

macOS સ્ટેન્ડઅલોન ક્લાયન્ટ માટે પ્રોફાઇલ્સ અને સેટિંગ્સ વારસામાં મળતાં નથી,
[સ્થાનાંતરણ](/migration/#macos-સ્ટેન્ડઅલોન-ક્લાયન્ટ-ડેટા-સ્થાનાંતરિત-કરો-migrate-the-macos-standalone-client-data) જુઓ.

#### 1.14.0-rc.1

* ફિક્સ અને સુધારાઓ

#### 1.13.19

* ફિક્સ અને સુધારાઓ

#### 1.14.0-beta.16

* ફિક્સ અને સુધારાઓ

#### 1.14.0-beta.15

* `api` કમાન્ડ ઉમેરવામાં આવ્યો **1**
* Taildrop સપોર્ટ ઉમેરવામાં આવ્યો **2**
* Tailscale એન્ડપોઇન્ટમાં `listen_port` વિકલ્પ ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

**1**:

નવો `sing-box api` કમાન્ડ [API સેવા](/configuration/service/api/) માટેનો CLI ક્લાયન્ટ છે,
જે ગ્રાફિકલ ક્લાયન્ટ્સ અને ડૅશબોર્ડમાં ઉપલબ્ધ એ જ ઑપરેશન્સ પૂરા પાડે છે.

**2**:

[Tailscale](/configuration/endpoint/tailscale/) એન્ડપોઇન્ટ્સ હવે Tailscaleની ફાઇલ શેરિંગ સુવિધા
[Taildrop](https://tailscale.com/kb/1106/taildrop)ને સપોર્ટ કરે છે. પ્રાપ્ત ફાઇલો નવા
[`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) વિકલ્પ દ્વારા કન્ફિગર કરાયેલ ડિરેક્ટરીમાં
(ડિફૉલ્ટ રીતે `Taildrop`) સંગ્રહિત થાય છે. ફાઇલો ગ્રાફિકલ ક્લાયન્ટ્સ, ડૅશબોર્ડ અથવા નવા `sing-box api` કમાન્ડ દ્વારા
મોકલી અને મેનેજ કરી શકાય છે.

#### 1.14.0-beta.14

* ફિક્સ અને સુધારાઓ

#### 1.13.18

* naiveproxyને v150.0.7871.63-1 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.14.0-beta.10

* ફિક્સ અને સુધારાઓ

#### 1.14.0-beta.7

* Hysteria2 Chrome QUIC ફિંગરપ્રિન્ટ પૅરોટિંગ ઉમેરવામાં આવ્યું **1**
* quic-goને v0.61.0 પર અપડેટ કરવામાં આવ્યું
* tailscaleને v1.102.1 પર અપડેટ કરવામાં આવ્યું
* gvisorને 20260727.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

Hysteria2 ક્લાયન્ટ કનેક્શન્સ હવે ડિફૉલ્ટ રીતે Chromeના QUIC હૅન્ડશેકની નકલ (પૅરોટિંગ) કરે છે,
જેનાથી હૅન્ડશેક ફિંગરપ્રિન્ટિંગ દ્વારા ટ્રાફિકને ઓળખવો વધુ મુશ્કેલ બને છે.
Chrome Ed25519 માટે સપોર્ટ જાહેર કરતું નથી, તેથી Ed25519 પ્રમાણપત્રોનો ઉપયોગ કરતા સર્વર્સ પર હૅન્ડશેક નિષ્ફળ જશે;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) જુઓ.

#### 1.14.0-beta.5

* ડિફૉલ્ટ રીતે AnyTLS વિનંતીઓમાંથી ક્લાયન્ટ મેટાડેટા દૂર કરવામાં આવ્યો **1**
* naiveproxyને v150.0.7871.63-1 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

અમને જાણવા મળ્યું કે AnyTLS ક્લાયન્ટ અમલીકરણ એવો મેટાડેટા અપલોડ કરે છે જે
**ઓપન-સોર્સ સર્વર દ્વારા ઉપયોગમાં લેવાતો નથી**, અને એવા અહેવાલો છે કે વિક્રેતાઓ તેનો ઉપયોગ
વપરાશકર્તાઓની પ્રોફાઇલિંગ કરવા અને ભેદભાવ કરવા માટે કરે છે. અમે હવે તેને ડિફૉલ્ટ રીતે ખાલી રાખીએ છીએ
અને તમને તેને કસ્ટમાઇઝ કરવાની મંજૂરી આપીએ છીએ, [AnyTLS ક્લાયન્ટ મેટાડેટા](/manual/misc/anytls-client-metadata/) જુઓ.

#### 1.13.16

* ડિફૉલ્ટ રીતે AnyTLS વિનંતીઓમાંથી ક્લાયન્ટ મેટાડેટા દૂર કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

અમને જાણવા મળ્યું કે AnyTLS ક્લાયન્ટ અમલીકરણ એવો મેટાડેટા અપલોડ કરે છે જે
**ઓપન-સોર્સ સર્વર દ્વારા ઉપયોગમાં લેવાતો નથી**, અને એવા અહેવાલો છે કે વિક્રેતાઓ તેનો ઉપયોગ
વપરાશકર્તાઓની પ્રોફાઇલિંગ કરવા અને ભેદભાવ કરવા માટે કરે છે. અમે હવે તેને ડિફૉલ્ટ રીતે ખાલી રાખીએ છીએ
અને તમને તેને કસ્ટમાઇઝ કરવાની મંજૂરી આપીએ છીએ, [AnyTLS ક્લાયન્ટ મેટાડેટા](/manual/misc/anytls-client-metadata/) જુઓ.

#### 1.14.0-beta.4

* ફિક્સ અને સુધારાઓ

#### 1.13.15

* ફિક્સ અને સુધારાઓ

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

sing-box હવે તેના કન્ફિગરેશન માટે JSON Schema પૂરું પાડે છે, જે સુસંગત એડિટર્સમાં કમ્પ્લીશન
અને વૅલિડેશન સક્ષમ કરે છે. દસ્તાવેજીકરણ સાથે પ્રકાશિત સ્કીમાને નવા ટૉપ-લેવલ `$schema` ફીલ્ડ વડે પસંદ કરી શકાય છે,
જ્યારે નવો `sing-box schema` કમાન્ડ વર્તમાન બાઇનરી અને તેના બિલ્ડ ટૅગ્સ સાથે મેળ ખાતો સ્કીમા જનરેટ કરે છે.

અમે macOS, Android, Windows અને Linux પરના ગ્રાફિકલ ક્લાયન્ટ્સમાં JSON એડિટરનો અનુભવ પણ સુધાર્યો છે,
અને સ્કીમા-આધારિત કમ્પ્લીશન સપોર્ટ ઉમેર્યો છે.

#### 1.14.0-beta.1

* અવ્યાખ્યાયિત નિયમ-સેટ મૅચિંગ સિમેન્ટિક્સ સુધારવામાં આવ્યા **1**
* સમાંતર DNS રિસ્પૉન્સ મૂલ્યાંકન સપોર્ટ ઉમેરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

નિયમ-સેટ મૅચિંગનું વર્ણન હંમેશા મર્જ્ડ મૅચિંગ તરીકે કરવામાં આવ્યું છે: નિયમ-સેટ નિયમોનાં ફીલ્ડ્સને સંદર્ભિત નિયમમાં
મર્જ થયેલાં માનવામાં આવે છે. જોકે, આ વર્ણન ત્યારે જ સ્વાભાવિક લાગે છે જ્યારે નિયમ-સેટમાં `invert` વિના માત્ર એક જ `default`
નિયમ હોય. મર્જ્ડ મૅચિંગ હવે બરાબર આ જ કિસ્સા પૂરતું મર્યાદિત છે; અન્ય કોઈપણ સંદર્ભિત નિયમ-સેટને `other field` તરીકે
મૅચ કરવામાં આવે છે, જે ત્યારે મૅચ થાય છે જ્યારે તેનો કોઈપણ નિયમ પોતાની રીતે મૅચ થાય.
સુધારેલા કિસ્સાઓમાં અગાઉની વર્તણૂક અસરકારક રીતે અવ્યાખ્યાયિત, અસ્વાભાવિક અને સમજવામાં મુશ્કેલ હતી,
તેથી અમે આને બ્રેકિંગ ચેન્જ માનતા નથી — સિવાય કે એવાં કન્ફિગરેશન્સ માટે જે તેમના લેખકને કારણ સમજ્યા વિના કામ કરતાં હતાં.

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) ઍક્શન હવે દરેક રિસ્પૉન્સને એક `tag` અસાઇન કરી શકે છે,
જેનાથી બહુવિધ મૂલ્યાંકિત રિસ્પૉન્સ એકસાથે અસ્તિત્વમાં રહી શકે છે અને ટૅગ કરેલા
[`match_response`](/configuration/dns/rule/#match_response) નિયમો દ્વારા પસંદ કરી શકાય છે. નવું
[`race`](/configuration/dns/rule_action/#race) ફીલ્ડ રિસ્પૉન્સ-આધારિત નિયમોને સમાંતર રીતે સ્પર્ધા કરવા દે છે,
જેમાં પ્રથમ મૅચ થતો નિયમ અમલમાં આવે છે અને બાકીની ક્વેરીઝ રદ થાય છે. નવો `speculative` વિકલ્પ
જ્યારે race નિયમો હજુ બાકી હોય ત્યારે `evaluate` અને `route` ક્વેરીઝ શરૂ કરી શકે છે, જે સંભવિત રીતે
વપરાયા વિનાની ક્વેરીઝના ભોગે લેટન્સી ઘટાડે છે.

#### 1.14.0-alpha.50

* OpenVPN ઇન્ટરઑપરેબિલિટીમાં સુધારો કરવામાં આવ્યો **1**
* OpenConnect ઇન્ટરઑપરેબિલિટીમાં સુધારો કરવામાં આવ્યો **2**
* Fortinet હોસ્ટ તપાસ સપોર્ટ ઉમેરવામાં આવ્યો **3**
* ફિક્સ અને સુધારાઓ

**1**:

OpenVPN ક્લાયન્ટ અને સર્વર હવે સ્ટૅટિક-કી મોડ, વધારાના જૂના સાઇફર્સ અને ડાયજેસ્ટ્સ, તેમજ
OpenVPN-સુસંગત પ્રમાણપત્ર હેતુ, કી વપરાશ, વિસ્તૃત કી વપરાશ અને પ્રમાણપત્ર પ્રોફાઇલ તપાસ દ્વારા
વધુ હાલના ડિપ્લૉયમેન્ટ્સ સાથે ઇન્ટરઑપરેટ કરે છે. તે ટનલ ઍડ્રેસિંગ, MSS ગણતરી, રિપ્લે વિન્ડોઝ, ટાઇમર્સ અને
TLS પુનઃવાટાઘાટ માટે વધુ OpenVPN વિકલ્પોને પણ સપોર્ટ કરે છે. નવું [OpenVPN DNS સર્વર](/configuration/dns/server/openvpn/)
OpenVPN સર્વર્સ દ્વારા પુશ કરાયેલ આધુનિક અને જૂના બંને DNS વિકલ્પોનો ઉપયોગ કરી શકે છે, જ્યારે sing-box સર્વર
બંને સ્વરૂપો પુશ કરી શકે છે.

**2**:

OpenConnect ક્લાયન્ટ હવે હાલના પ્રમાણીકરણ સત્રો, OIDC Bearer પ્રમાણીકરણ, વધારાનાં પ્લેટફૉર્મ અને AnyConnect
મોબાઇલ ઓળખ ફીલ્ડ્સ, AnyConnect કમ્પ્રેશન, અને MTU, DPD તથા પુનઃકનેક્ટ ટાઇમિંગ, TCP કીપ અલાઇવ, અને
TLS ટ્રસ્ટ તથા પ્રમાણપત્ર પિનિંગ માટેના નિયંત્રણોને સપોર્ટ કરે છે. નવું
[OpenConnect DNS સર્વર](/configuration/dns/server/openconnect/) પુશ કરાયેલ સ્પ્લિટ-DNS રિઝૉલ્વર્સનો અને,
સક્ષમ હોય ત્યારે, સામાન્ય પુશ કરાયેલ રિઝૉલ્વર્સનો ઉપયોગ કરી શકે છે.

**3**:

[OpenConnect ક્લાયન્ટ](/configuration/endpoint/openconnect/) એન્ડપોઇન્ટ હવે નવા
[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) વિકલ્પનો ઉપયોગ કરીને
Fortinet હોસ્ટ તપાસનાં પરિણામો સબમિટ કરી શકે છે.

#### 1.14.0-alpha.48

* AnyConnect માટે SSO સપોર્ટ ઉમેરવામાં આવ્યો **1**
* [ડેસ્કટોપ ક્લાયન્ટ ઍપ્લિકેશન](/clients/desktop/) માટે Linux સપોર્ટ ઉમેરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

[OpenConnect ક્લાયન્ટ](/configuration/endpoint/openconnect/) એન્ડપોઇન્ટ હવે Cisco AnyConnect સર્વર્સ માટે
SSO (સિંગલ સાઇન-ઑન) પ્રમાણીકરણને સપોર્ટ કરે છે, જે sing-box ગ્રાફિકલ ક્લાયન્ટ્સ દ્વારા ઉપલબ્ધ છે.

**2**:

[ડેસ્કટોપ માટે sing-box](/clients/desktop/) ક્લાયન્ટ હવે Linux (x64 / arm64 / armv7l) માટે
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) પરથી ઉપલબ્ધ છે.

#### 1.14.0-alpha.47

* OpenVPN ક્લાયન્ટ અને સર્વર સપોર્ટ ઉમેરવામાં આવ્યો **1**
* OpenConnect ક્લાયન્ટ સપોર્ટ ઉમેરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

નવા [OpenVPN ક્લાયન્ટ](/configuration/endpoint/openvpn-client/) અને
[OpenVPN સર્વર](/configuration/endpoint/openvpn-server/) એન્ડપોઇન્ટ્સ માનક OpenVPN ક્લાયન્ટ્સ અને સર્વર્સ સાથે સુસંગત છે.
ઇન્ટરેક્ટિવ ક્લાયન્ટ પ્રમાણીકરણ sing-box ગ્રાફિકલ ક્લાયન્ટ્સ અને
[ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard) દ્વારા ઉપલબ્ધ છે.

**2**:

નવું [OpenConnect ક્લાયન્ટ](/configuration/endpoint/openconnect/) એન્ડપોઇન્ટ
Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure અને Juniper Network Connect VPN સર્વર્સને સપોર્ટ કરે છે.
ઇન્ટરેક્ટિવ પ્રમાણીકરણ sing-box ગ્રાફિકલ ક્લાયન્ટ્સ અને
[ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard) દ્વારા ઉપલબ્ધ છે.

#### 1.14.0-alpha.46

* નિયમ-સેટ્સમાં બહુવિધ ટૅગ્સ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* નવા UDP NAT વિકલ્પો ઉમેરવામાં આવ્યા **2**
* ફિક્સ અને સુધારાઓ

**1**:

નિયમ-સેટ [`tag`](/configuration/rule-set/#tag) ફીલ્ડ હવે એકસાથે અન્ય વિકલ્પો શેર કરતા બહુવિધ નિયમ-સેટ્સ વ્યાખ્યાયિત કરવા માટે
ટૅગ્સની સૂચિ સ્વીકારે છે, જેમાં `path` અથવા `url`માં રહેલા `{tag}` પ્લેસહોલ્ડરને દરેક ટૅગ દ્વારા બદલવામાં આવે છે.

**2**:

નવાં [UDP NAT](/configuration/shared/udp-nat/) ફીલ્ડ્સ
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) અને
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN અને TProxy ઇનબાઉન્ડ્સ તથા WireGuard એન્ડપોઇન્ટ માટે
NAT મૅપિંગ અને ફિલ્ટરિંગ વર્તણૂક તેમજ મહત્તમ UDP NAT સત્રોની સંખ્યા કન્ફિગર કરે છે.

#### 1.14.0-alpha.45

* Windows ક્લાયન્ટ ઍપ્લિકેશનમાં સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Windows ક્લાયન્ટ](/clients/desktop/)માં હવે અપડેટર સામેલ છે, sing-box પ્રોફાઇલ અને JSON ફાઇલોના
Windows નેટિવ શેરિંગ માટે સપોર્ટ ઉમેરે છે અને Tailscale SSH ટર્મિનલ ફિક્સ કરે છે.
[Tailscale SSH સર્વર](/configuration/endpoint/tailscale/#ssh_server) હવે ગ્રાફિકલ ક્લાયન્ટમાં કોઈપણ લોકલ
વપરાશકર્તા માટે સત્રો ખોલી શકે છે, જ્યારે કમાન્ડ લાઇન ક્લાયન્ટ sing-box જે વપરાશકર્તા તરીકે ચાલે છે તેના પૂરતો મર્યાદિત રહે છે.
વધુમાં, નેટવર્કિંગ સાથે સંબંધિત ન હોય તેવા વિશેષાધિકારોનો ઉપયોગ કરતાં કન્ફિગરેશન્સ હવે ડિફૉલ્ટ રીતે અસ્વીકારવામાં આવે છે;
તેમને મંજૂરી આપવા માટે અસુરક્ષિત મોડ ઉપલબ્ધ છે.

#### 1.14.0-alpha.44

* અમારી [નવી Windows ક્લાયન્ટ ઍપ્લિકેશન](/clients/desktop/)ની રજૂઆત **1**
* ફિક્સ અને સુધારાઓ

**1**:

નવો [Windows ક્લાયન્ટ](/clients/desktop/) અન્ય માનક sing-box ગ્રાફિકલ ક્લાયન્ટ્સ જેવો જ અનુભવ પૂરો પાડે છે,
Windows 10+ (x64 / x86 / arm64) માટે ઉપલબ્ધ છે, અને
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) પરથી ઇન્સ્ટૉલર તરીકે વિતરિત થાય છે
(`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* નેટવર્ક નેમસ્પેસ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

નવો [`network_namespaces`](/configuration/network-namespace/) વિકલ્પ ઇનબાઉન્ડ્સ અને આઉટબાઉન્ડ્સ માટે
Linux નેટવર્ક નેમસ્પેસિસ વ્યાખ્યાયિત કરે છે, જેનો સંદર્ભ નવા tun [`netns`](/configuration/inbound/tun/#netns) ફીલ્ડ અને હાલના
[Listen](/configuration/shared/listen/#netns) તથા
[Dial](/configuration/shared/dial/#netns) `netns` ફીલ્ડ્સમાંથી ટૅગ દ્વારા લેવામાં આવે છે.

[`unshare`](/configuration/network-namespace/unshare/) પ્રકાર રૂટ વિશેષાધિકારોની જરૂર વિના સ્ટાર્ટઅપ સમયે
નેમસ્પેસ બનાવે છે: રૂટલેસ sing-box નેમસ્પેસની અંદર (`auto_route` અને `auto_redirect` સહિત) tun પૂરું પાડી શકે છે,
જેમાં `nsenter` વડે પ્રવેશી શકાય છે.

#### 1.14.0-alpha.42

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.41

* Windows bridge ઉમેરવામાં આવ્યું **1**
* bridge માટે `preferred_by` સપોર્ટ ઉમેરવામાં આવ્યો **2**
* hysteria2 realm IP વર્ઝન પ્રતિબંધ ઉમેરવામાં આવ્યો **3**
* hysteria2 realm પોર્ટ મૅપિંગ ઉમેરવામાં આવ્યું **4**
* ફિક્સ અને સુધારાઓ

**1**:

[`bridge`](/configuration/outbound/bridge/) આઉટબાઉન્ડ હવે Windows પર સપોર્ટેડ છે, જે WinDivert દ્વારા અમલમાં મૂકાયેલ છે
અને ઍડ્મિનિસ્ટ્રેટર વિશેષાધિકારોની જરૂર છે.

**2**:

[`bridge`](/configuration/outbound/bridge/) આઉટબાઉન્ડ હવે
[`preferred_by`](/configuration/route/rule/#preferred_by) રૂટ નિયમ આઇટમ સાથે કામ કરે છે.
`route` નિયમમાં ગેટ તરીકે `preferred_by`નો ઉપયોગ કરવાની ભલામણ કરવામાં આવે છે: તે માત્ર
[પ્રી-મૅચ](/configuration/shared/pre-match/)માં જ મેળ ખાય છે અને રૂટ ન કરી શકાય તેવાં લોકલ ઍડ્રેસને બાકાત રાખે છે.

**3**:

નવું [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ઇનબાઉન્ડ અને આઉટબાઉન્ડ ફીલ્ડ
realm કનેક્શન્સ (STUN, હોલ પંચિંગ અને પરિણામી QUIC પાથ)ને એક જ IP વર્ઝન સુધી મર્યાદિત કરે છે.

**4**:

નવું [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ઇનબાઉન્ડ અને આઉટબાઉન્ડ ફીલ્ડ
UPnP અથવા NAT-PMP દ્વારા લોકલ ગેટવે પર UDP પોર્ટ મૅપિંગ જાળવી રાખે છે, જે તેને સપોર્ટ કરતા ગેટવે પાછળ
હોલ-પંચિંગની વિશ્વસનીયતા સુધારે છે.

#### 1.14.0-alpha.40

* bridge આઉટબાઉન્ડ ઉમેરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

નવું `bridge` આઉટબાઉન્ડ એ `direct`નું L3 સમકક્ષ છે: તે TUN અથવા અન્ય L3 એન્ડપોઇન્ટ્સમાંથી આવતા L3 ટ્રાફિક
(TCP, UDP અને ICMP)ને L3થી L4 રૂપાંતરણમાંથી પસાર થયા વિના સીધો જ નેટવર્ક ઇન્ટરફેસથી બહાર ફોરવર્ડ કરે છે.
તેને વિશેષાધિકારોની જરૂર છે અને તે Linux, macOS, રૂટેડ Android અને જેલબ્રોકન iOS પર સપોર્ટેડ છે.

[Bridge](/configuration/outbound/bridge/) જુઓ.

#### 1.14.0-alpha.39

* L3 ફોરવર્ડિંગ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

sing-box 1.13.0માં રજૂ કરાયેલ ICMP પ્રોક્સી સપોર્ટ પર આગળ વધીને, L3 ઇનબાઉન્ડ્સ (TUN, WireGuard અને Tailscale)માંથી
આવતો TCP અને UDP ટ્રાફિક હવે L3થી L4 રૂપાંતરણમાંથી પસાર થયા વિના સીધો જ
L3 પર WireGuard અને Tailscale એન્ડપોઇન્ટ્સ પર ફોરવર્ડ કરી શકાય છે.

[પ્રી-મૅચ](/configuration/shared/pre-match/) જુઓ.

#### 1.14.0-alpha.38

* Snell પ્રોટોકોલ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

Surge માને છે કે ક્લોઝ્ડ-સોર્સ રહેવું અને ફેલાવો ન થવો એ
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell)ને
ગુપ્ત રાખી શકે છે, પરંતુ 2026માં આ પહેલેથી જ અશક્ય છે; એ ધ્યાનમાં રાખીને કે Snell પાસે હજુ પણ એવા ફાયદા છે
જે અન્ય રૅન્ડમ-ટ્રાફિક પ્રોટોકોલ્સ પાસે નથી, જેમ કે સંપૂર્ણ TCP સિમેન્ટિક્સ સાથે મલ્ટિપ્લેક્સિંગ સપોર્ટ અને
ટ્રાફિક-લાક્ષણિકતાની વિવિધતા, અમે ફરીથી નવું બનાવવાને બદલે તેને
[Goમાં અમલમાં મૂક્યું](https://github.com/SagerNet/sing-snell), v5 QUIC પ્રોક્સી સિવાયની તમામ સુવિધાઓ સાથે,
સત્તાવાર અમલીકરણ સાથે શક્ય તેટલી સુસંગત વર્તણૂક અને ઓછામાં ઓછું તેની સમકક્ષ પ્રદર્શન સાથે.

[Snell ઇનબાઉન્ડ](/configuration/inbound/snell/) અને
[Snell આઉટબાઉન્ડ](/configuration/outbound/snell/) જુઓ.

#### 1.13.14

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.33

* iOS જેલબ્રેક રિલીઝ ઉમેરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

iOS [Apple માટે sing-box](/clients/apple/) ક્લાયન્ટનું નવું જેલબ્રેક બિલ્ડ ઉપલબ્ધ છે, જે રૂટલેસ iOS 15.0+ માટે
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) પરથી `.deb` (`SFI-iphoneos-arm64.deb`) તરીકે વિતરિત થાય છે.
App Store અને TestFlight બિલ્ડ્સથી વિપરીત, તે ડિવાઇસ પર [Tailscale SSH સર્વર](/configuration/endpoint/tailscale/#ssh_server) ચલાવી શકે છે
અને રૂટ તથા DNS નિયમોમાં [પ્રોસેસ મૅચિંગ](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` વગેરે)ને સપોર્ટ કરે છે.

#### 1.14.0-alpha.32

* API સેવા માટે ડૅશબોર્ડ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* USB/IP સેવા ઉમેરવામાં આવી **2**
* ફિક્સ અને સુધારાઓ

**1**:

[sing-box API સેવા](/configuration/service/api/) હવે નવા
[`dashboard`](/configuration/service/api/#dashboard) વિકલ્પ દ્વારા કન્ફિગર કરીને સીધા જ તેના લિસનર પર
[sing-box-dashboard](/configuration/service/api/#dashboard) ડાઉનલોડ, અપડેટ અને સર્વ કરી શકે છે.

**2**:

નવી [USB/IP સર્વર](/configuration/service/usbip-server/) અને
[USB/IP ક્લાયન્ટ](/configuration/service/usbip-client/) સેવાઓ
[sing-usbip](https://github.com/SagerNet/sing-usbip) પર નિર્મિત [USB/IP](https://usbip.sourceforge.net/) પ્રોટોકોલ દ્વારા
USB ડિવાઇસિસ એક્સપોર્ટ અને ઇમ્પોર્ટ કરે છે, જે માનક USB/IP સાથે ઇન્ટરઑપરેબલ રહીને હૉટપ્લગ ઉમેરે છે.
કન્ફિગ દ્વારા પસંદ કરેલ લોકલ ડિવાઇસિસ એક્સપોર્ટ કરવાનું (`provider: default`) Linux, Windows અને macOS પર CLI દ્વારા ચાલે છે અને
ઉચ્ચ વિશેષાધિકારોની જરૂર છે (macOSમાં વધારામાં CGO બિલ્ડ અને બંધ System Integrity Protection જરૂરી છે).
`provider: dynamic` સાથે, ડિવાઇસિસ રનટાઇમ પર API સેવા દ્વારા macOS અને Android પરના ગ્રાફિકલ ક્લાયન્ટ્સ અથવા
[sing-box ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard) દ્વારા પૂરા પાડવામાં આવે છે.

#### 1.14.0-alpha.31

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.30

* sing-box API સેવાની રજૂઆત **1**
* Apple/Android: રિમોટ કંટ્રોલની રજૂઆત **2**
* sing-box ડૅશબોર્ડની રજૂઆત **3**
* ફિક્સ અને સુધારાઓ

**1**:

નવી [sing-box API સેવા](/configuration/service/api/) એ ચાલી રહેલા sing-box ઇન્સ્ટન્સનું નિરીક્ષણ અને નિયંત્રણ કરવા માટેનું gRPC
સર્વર છે, જે ગ્રાફિકલ ક્લાયન્ટ્સ સ્થાનિક રીતે ઉપયોગ કરે છે તે જ ઇન્ટરફેસ પૂરું પાડે છે: સેવાની
સ્થિતિ, લૉગ્સ, આઉટબાઉન્ડ ગ્રુપ્સ (પસંદગી અને URL ટેસ્ટ્સ), Clash મોડ,
કનેક્શન ટ્રૅકિંગ, અને નેટવર્ક ગુણવત્તા ટેસ્ટ્સ, STUN ટેસ્ટ્સ તથા Tailscale ઑપરેશન્સ જેવાં ટૂલ્સ.

**2**:

Apple પ્લેટફૉર્મ્સ અને Android માટેના ગ્રાફિકલ ક્લાયન્ટ્સ હવે API સેવા ચલાવતા રિમોટ sing-box ઇન્સ્ટન્સિસને નિયંત્રિત કરી શકે છે.
રિમોટ સર્વર્સ (URL અને સીક્રેટ) સેટિંગ્સમાં મેનેજ કરવામાં આવે છે; ત્યારબાદ ડૅશબોર્ડ, લૉગ્સ, કનેક્શન્સ, ગ્રુપ્સ અને ટૂલ્સ
પૃષ્ઠો સ્થાનિક સેવા અને રિમોટ ઇન્સ્ટન્સિસ વચ્ચે સ્વિચ કરી શકે છે.

**3**:

[sing-box ડૅશબોર્ડ](https://github.com/SagerNet/sing-box-dashboard) એ API સેવા માટેનું નવું વેબ ક્લાયન્ટ છે,
જે ગ્રાફિકલ ક્લાયન્ટ્સ જેવો જ લગભગ સમાન અનુભવ પૂરો પાડે છે.
એક પબ્લિક ઇન્સ્ટન્સ <http://sing-box-dashboard.sagernet.org> (શૉર્ટકટ: dash.sing-box.app) પર ઉપલબ્ધ છે.

#### 1.14.0-alpha.29

* ફિક્સ અને સુધારાઓ

#### 1.13.13

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.27

* Tailscale SSH સર્વર ઉમેરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) એન્ડપોઇન્ટ્સમાં [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ફીલ્ડ
ઉમેરે છે, જે tailnet પોર્ટ 22 પર Tailscale SSH સર્વર ચલાવે છે. ઍક્સેસ Tailscale ઍડ્મિન કન્સોલમાં SSH ACL દ્વારા નિયંત્રિત થાય છે,
જે દરેક કનેક્શનને લોકલ વપરાશકર્તા સાથે મૅપ કરે છે (વર્તણૂક પ્લેટફૉર્મ પ્રમાણે બદલાય છે; iOS અને tvOS હજુ સપોર્ટેડ નથી).
મૂલ્ય `true` (`{ "enabled": true }`ની સમકક્ષ) અથવા એવો ઑબ્જેક્ટ હોઈ શકે છે જે વધારામાં
[`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty),
[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) અને
[`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) સેટ કરે છે.

#### 1.14.0-alpha.26

* Hysteria2 માટે gecko obfs ઉમેરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

હાલના `salamander`ની સાથે [Hysteria2 ઇનબાઉન્ડ](/configuration/inbound/hysteria2/#obfstype) અને
[આઉટબાઉન્ડ](/configuration/outbound/hysteria2/#obfstype) માટે નવા QUIC ટ્રાફિક ઑબ્ફસ્કેશન પ્રકાર તરીકે `gecko` ઉમેરે છે.
Gecko કન્ફિગર કરી શકાય તેવાં
[`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ડિફૉલ્ટ 512) અને
[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ડિફૉલ્ટ 1200) ફીલ્ડ્સને સપોર્ટ કરે છે.

#### 1.14.0-alpha.25

* Tailscale એન્ડપોઇન્ટ ડાયલ ફીલ્ડ્સની નાપસંદગી પાછી ખેંચવામાં આવી અને `control_http_client` દૂર કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

`1.14.0-alpha.13`માં [Tailscale](/configuration/endpoint/tailscale/) એન્ડપોઇન્ટ્સ પર રજૂ કરાયેલ `control_http_client` ફીલ્ડ
દૂર કરવામાં આવ્યું છે, અને [ડાયલ ફીલ્ડ્સ](/configuration/endpoint/tailscale/#ડાયલ-ફીલ્ડ-dial-fields)ની નાપસંદગી પાછી ખેંચવામાં આવી છે.

#### 1.13.12

* naiveproxyને v148.0.7778.96-1 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.22

* Hysteria Realm સેવા અને Hysteria2 NAT ટ્રાવર્સલ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

નવી [Hysteria Realm સેવા](/configuration/service/hysteria-realm/)
એ Hysteria2 NAT ટ્રાવર્સલ માટેની રેન્ડેવૂ સેવા છે. NAT પાછળના Hysteria2 સર્વર્સ નવા
[`realm`](/configuration/inbound/hysteria2/#realm) ઇનબાઉન્ડ ફીલ્ડ દ્વારા realm પર નોંધણી કરે છે, અને ક્લાયન્ટ્સ
નવા [`realm`](/configuration/outbound/hysteria2/#realm) આઉટબાઉન્ડ ફીલ્ડ દ્વારા realm મારફતે તેમની સાથે કનેક્ટ થાય છે.

#### 1.14.0-alpha.21

* TUN DNS મોડ કસ્ટમાઇઝ કરવાની મંજૂરી આપવામાં આવી અને ડિફૉલ્ટ રીતે ઇન્ટરફેસ DNS હાઇજૅક કરવામાં આવે છે **1**
* mDNS DNS સર્વર ઉમેરવામાં આવ્યું **2**
* `preferred_by` DNS નિયમ આઇટમ ઉમેરવામાં આવી **3**
* લોકલ DNS સર્વર માટે નેઇબર-આધારિત હોસ્ટનેમ રિઝોલ્યુશન ઉમેરવામાં આવ્યું **4**
* NaiveProxyને 148.0.7778.96-1 પર અપડેટ કરવામાં આવ્યું
* વધુ TLS સ્પૂફ પદ્ધતિઓ અને રૂટ નિયમ ઍક્શન સપોર્ટ ઉમેરવામાં આવ્યો **5**
* ફિક્સ અને સુધારાઓ

**1**:

TUN ઇનબાઉન્ડ પર [`dns_mode`](/configuration/inbound/tun/#dns_mode) અને
[`dns_address`](/configuration/inbound/tun/#dns_address) ઉમેરવામાં આવ્યાં છે.
ડિફૉલ્ટ `hijack` મોડ હવે પ્લેટફૉર્મનું નેટિવ ઇન્ટરફેસ DNS સેટ કરે છે
(Linux પર `systemd-resolved`, Windows અને Apple પર પ્રતિ-ઇન્ટરફેસ DNS) અને પ્લેટફૉર્મ-સ્તરનું DNS હાઇજૅકિંગ ઇન્સ્ટોલ કરે છે
(Linux પર `iproute2` નિયમ, `auto_redirect` સક્ષમ હોય ત્યારે nftables DNAT, Windows પર `strict_route` સક્ષમ હોય ત્યારે WFP ફિલ્ટર્સ).

**2**:

નવું [mDNS DNS સર્વર](/configuration/dns/server/mdns/) લોકલ નેટવર્ક પર મલ્ટિકાસ્ટ દ્વારા ક્વેરીઝ મોકલે છે.
ડિફૉલ્ટ [લોકલ DNS સર્વર](/configuration/dns/server/local/) પણ `*.local.` અને IPv4/IPv6 લિંક-લોકલ રિવર્સ ઝોન્સને રિઝૉલ્વ કરે છે.

**3**:

નવી [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS નિયમ આઇટમ એવા ડોમેન્સ સાથે મેળ ખાય છે
જેને સૂચિબદ્ધ DNS સર્વર્સ તેમનાં પસંદગીનાં નામો માને છે. સપોર્ટેડ સર્વર પ્રકારોમાં `hosts`, `local`, `mdns`, `tailscale`
અને `resolved`નો સમાવેશ થાય છે. [Tailscale](/configuration/dns/server/tailscale/),
[Hosts](/configuration/dns/server/hosts/) અને [Resolved](/configuration/dns/server/resolved/) ઉદાહરણ પૃષ્ઠોને
અગાઉની `evaluate` + `ip_accept_any` + `respond` પૅટર્નને બદલે આ નિયમ આઇટમ વાપરવા માટે અપડેટ કરવામાં આવ્યાં છે.

**4**:

લોકલ DNS સર્વર પર [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ઉમેરવામાં આવ્યું છે.
સૂચિબદ્ધ સફિક્સ (દરેક `.`થી શરૂ થતાં) તે સફિક્સ હેઠળના સિંગલ-લેબલ હોસ્ટ્સ માટેની A/AAAA ક્વેરીઝનો જવાબ
અપસ્ટ્રીમને બદલે [નેઇબર રિઝૉલ્વર](/configuration/shared/neighbor/)માંથી અપાવે છે (ઉદાહરણ તરીકે `[".", ".lan"]`).

**5**:

`wrong-ack`, `wrong-md5` અને `wrong-timestamp`
[સ્પૂફ પદ્ધતિઓ](/configuration/shared/tls/#spoof_method) ઉમેરવામાં આવી છે, અને આઉટબાઉન્ડ TLS સેટિંગ્સ વિના
પ્રતિ-નિયમ TLS સ્પૂફિંગ માટે રૂટ નિયમ ઍક્શન્સમાં [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ઉમેરવામાં આવ્યાં છે.

#### 1.14.0-alpha.20

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.19

* ફૉર્મેટિંગ દરમિયાન ટિપ્પણીઓ સાચવી રાખવામાં આવે છે
* SSH આઉટબાઉન્ડ માટે સાઇફર, MAC અને કી એક્સચેન્જ અલ્ગોરિધમ વિકલ્પો ઉમેરવામાં આવ્યા **1**
* DNS ક્વેરી ટાઇમઆઉટ વિકલ્પો ઉમેરવામાં આવ્યા **2**
* ફિક્સ અને સુધારાઓ

**1**:

[SSH](/configuration/outbound/ssh/#cipher) જુઓ.

**2**:

[`dns.timeout`](/configuration/dns/#timeout) ઉમેરવામાં આવ્યું છે, જેમાં
[DNS નિયમ ઍક્શન](/configuration/dns/rule_action/#timeout) અને
[`resolve` રૂટ નિયમ ઍક્શન](/configuration/route/rule_action/#timeout) દ્વારા પ્રતિ-ક્વેરી ઓવરરાઇડ્સ,
તથા [`domain_resolver`](/configuration/shared/dial/#domain_resolver) પર `timeout` ફીલ્ડ ઉપલબ્ધ છે.

#### 1.14.0-alpha.18

* Windows TLS એન્જિન ઉમેરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

આઉટબાઉન્ડ TLS [`engine`](/configuration/shared/tls/#engine) માટેનું નવું `windows` મૂલ્ય SSPI દ્વારા
Schannel મારફતે TLS હૅન્ડશેક રૂટ કરે છે. માત્ર Windows બિલ્ડ 17763 અથવા ત્યારબાદના
(Windows 10 વર્ઝન 1809, Windows Server 2019 અથવા નવા) પર ઉપલબ્ધ છે; TLS 1.3 માત્ર
Windows 11 અથવા Windows Server 2022 અને નવા પર જ નેગોશિએટ થાય છે.

#### 1.13.11

* 1.13.9માં રજૂ થયેલી પ્રોસેસ સર્ચર નિષ્ફળતા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.16

* IP ઍડ્રેસ પ્રમાણપત્રો માટે ACME પ્રોફાઇલ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[ACME પ્રમાણપત્ર પ્રદાતા](/configuration/shared/certificate-provider/acme/#profile) જુઓ.

#### 1.13.10

* 1.13.9માં રજૂ થયેલી પ્રોસેસ સર્ચર નિષ્ફળતા ફિક્સ કરવામાં આવી

#### 1.14.0-alpha.15

* Tailscale DNS માટે સર્ચ ડોમેન સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Tailscale DNS સર્વર](/configuration/dns/server/tailscale/#accept_search_domain) જુઓ.

#### 1.13.9

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.13

* HTTP ક્લાયન્ટને એકીકૃત કરવામાં આવ્યું **1**
* Apple HTTP અને TLS એન્જિન્સ ઉમેરવામાં આવ્યાં **2**
* HTTP/2 અને QUIC પરિમાણોને એકીકૃત કરવામાં આવ્યા **3**
* TLS સ્પૂફ ઉમેરવામાં આવ્યું **4**
* ફિક્સ અને સુધારાઓ

**1**:

નવો ટૉપ-લેવલ [`http_clients`](/configuration/shared/http-client/) વિકલ્પ ફરીથી વાપરી શકાય તેવા HTTP ક્લાયન્ટ્સ
(એન્જિન, વર્ઝન, ડાયલર, TLS, HTTP/2 અને QUIC પરિમાણો) વ્યાખ્યાયિત કરે છે. આઉટબાઉન્ડ HTTP વિનંતીઓ કરતાં ઘટકો
— રિમોટ નિયમ-સેટ્સ, ACME અને Cloudflare Origin CA પ્રમાણપત્ર પ્રદાતાઓ, DERP `verify_client_url`, અને Tailscale
`control_http_client` — હવે ઇનલાઇન HTTP ક્લાયન્ટ ઑબ્જેક્ટ અથવા `http_clients` એન્ટ્રીનો ટૅગ સ્વીકારે છે,
જે અગાઉ દરેક ઘટકમાં ઇનલાઇન રહેલાં ડાયલ અને TLS ફીલ્ડ્સનું સ્થાન લે છે.

[`route.default_http_client`](/configuration/route/#default_http_client) રિમોટ નિયમ-સેટ્સ માટે ડિફૉલ્ટ HTTP ક્લાયન્ટ
પસંદ કરે છે; જો ખાલી હોય, તો પ્રથમ `http_clients` એન્ટ્રીનો ઉપયોગ થાય છે. જૂનો ફૉલબૅક (`http_clients` સંપૂર્ણપણે
ખાલી હોય ત્યારે ડિફૉલ્ટ આઉટબાઉન્ડ વાપરવું) નાપસંદ છે અને જૂના `download_detour` રિમોટ નિયમ-સેટ વિકલ્પ તથા
Tailscale એન્ડપોઇન્ટ્સ પરના જૂનાં ડાયલર ફીલ્ડ્સ સાથે sing-box 1.16.0માં દૂર કરવામાં આવશે.

**2**:

Apple પ્લેટફૉર્મ્સ પર બે સ્વતંત્ર સ્થળોએ નવું `apple` એન્જિન ઉપલબ્ધ છે :

* [HTTP ક્લાયન્ટ `engine`](/configuration/shared/http-client/#engine) —
  `NSURLSession` દ્વારા HTTP વિનંતીઓ રૂટ કરે છે.
* આઉટબાઉન્ડ TLS [`engine`](/configuration/shared/tls/#engine) — ડાયરેક્ટ TCP TLS
  ક્લાયન્ટ કનેક્શન્સ માટે `Network.framework` દ્વારા TLS હૅન્ડશેક રૂટ કરે છે.

બંને એન્જિન્સમાં દરેક ફીલ્ડ પર દસ્તાવેજીકૃત પ્લેટફૉર્મ પ્રતિબંધો છે.

**3**:

[HTTP/2](/configuration/shared/http2/) અને
[QUIC](/configuration/shared/quic/) પરિમાણો
(`idle_timeout`, `keep_alive_period`, `stream_receive_window`,
`connection_receive_window`, `max_concurrent_streams`,
`initial_packet_size`, `disable_path_mtu_discovery`) હવે QUIC-આધારિત આઉટબાઉન્ડ્સ
([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/),
[TUIC](/configuration/outbound/tuic/)) અને HTTP/2 અથવા HTTP/3 ચલાવતા HTTP ક્લાયન્ટ્સમાં સામાન્ય રીતે શેર કરવામાં આવે છે.

આ Hysteria v1 ટ્યુનિંગ ફીલ્ડ્સ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` અને
`disable_mtu_discovery`ને નાપસંદ કરે છે; તે sing-box 1.16.0માં દૂર કરવામાં આવશે.

**4**:

આઉટબાઉન્ડ TLS [`spoof`](/configuration/shared/tls/#spoof) અને
[`spoof_method`](/configuration/shared/tls/#spoof_method) ફીલ્ડ્સ ઉમેરવામાં આવ્યાં છે.
સક્ષમ હોય ત્યારે, SNI-ફિલ્ટરિંગ મિડલબૉક્સિસને છેતરવા માટે વાસ્તવિક હૅન્ડશેક પહેલાં વ્હાઇટલિસ્ટ કરેલ SNI ધરાવતું બનાવટી ClientHello
મોકલવામાં આવે છે. Linux અને macOS પર `CAP_NET_RAW` + `CAP_NET_ADMIN` અથવા રૂટ અને Windows પર ઍડ્મિનિસ્ટ્રેટર વિશેષાધિકારોની
જરૂર છે (ARM64 સપોર્ટેડ નથી). IP-લિટરલ સર્વર નામો અસ્વીકારવામાં આવે છે.

#### 1.14.0-alpha.12

* ઍડ્રેસ પ્રકાર કન્ફિગર ન હોય ત્યારે fake-ip DNS સર્વરે SUCCESS પરત કરવું જોઈએ તે ફિક્સ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.13.8

* naiveproxyને v147.0.7727.49-1 પર અપડેટ કરવામાં આવ્યું
* ઍડ્રેસ પ્રકાર કન્ફિગર ન હોય ત્યારે fake-ip DNS સર્વરે SUCCESS પરત કરવું જોઈએ તે ફિક્સ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.11

* ઑપ્ટિમિસ્ટિક DNS કૅશ ઉમેરવામાં આવ્યું **1**
* NaiveProxyને 147.0.7727.49 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

ઑપ્ટિમિસ્ટિક DNS કૅશ એક્સપાયર થયેલા કૅશ રિસ્પૉન્સને બૅકગ્રાઉન્ડમાં રિફ્રેશ કરતી વખતે તરત જ પરત કરે છે,
જેનાથી વારંવારની ક્વેરીઝ માટે ટેઇલ લેટન્સી ઘટે છે. તેને DNS વિકલ્પોમાં [`optimistic`](/configuration/dns/#optimistic) દ્વારા સક્ષમ કરવામાં આવે છે,
અને નવા [`store_dns`](/configuration/experimental/cache-file/#store_dns) કૅશ ફાઇલ વિકલ્પ સાથે પુનઃશરૂ કર્યા પછી પણ સાચવી શકાય છે.
DNS નિયમ ઍક્શન્સ અને `resolve` રૂટ નિયમ ઍક્શન પર પ્રતિ-ક્વેરી
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ફીલ્ડ પણ ઉપલબ્ધ છે.

આ `independent_cache` DNS વિકલ્પ અને `store_rdrc` કૅશ ફાઇલ વિકલ્પ (જેનું સ્થાન `store_dns`એ લીધું છે)ને નાપસંદ કરે છે;
બંને sing-box 1.16.0માં દૂર કરવામાં આવશે.
[સ્થાનાંતરણ](/migration/#સ્વતંત્ર-dns-કૅશ-સ્થાનાંતરિત-કરો-migrate-independent-dns-cache) જુઓ.

#### 1.14.0-alpha.10

* `evaluate` DNS નિયમ ઍક્શન અને રિસ્પૉન્સ મૅચ ફીલ્ડ્સ ઉમેરવામાં આવ્યાં **1**
* `ip_version` અને `query_type` હવે આંતરિક DNS લુકઅપ્સ પર પણ લાગુ પડે છે **2**
* `package_name_regex` રૂટ, DNS અને હેડલેસ નિયમ આઇટમ ઉમેરવામાં આવી **3**
* cloudflared ઇનબાઉન્ડ ઉમેરવામાં આવ્યું **4**
* ફિક્સ અને સુધારાઓ

**1**:

રિસ્પૉન્સ મૅચ ફીલ્ડ્સ
([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns)
અને [`response_extra`](/configuration/dns/rule/#response_extra))
મૂલ્યાંકિત DNS રિસ્પૉન્સ સાથે મેળ ખાય છે. તે નવા
[`match_response`](/configuration/dns/rule/#match_response) ફીલ્ડ દ્વારા નિયંત્રિત થાય છે અને
અગાઉના [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS નિયમ ઍક્શન દ્વારા ભરાય છે;
મૂલ્યાંકિત રિસ્પૉન્સને [`respond`](/configuration/dns/rule_action/#respond) ઍક્શન દ્વારા સીધો પણ પરત કરી શકાય છે.

આ DNS નિયમોમાં જૂનાં ઍડ્રેસ ફિલ્ટર ફીલ્ડ્સ (`match_response` વિના `ip_cidr`, `ip_is_private`),
જૂનો `strategy` DNS નિયમ ઍક્શન વિકલ્પ અને જૂની `rule_set_ip_cidr_accept_empty` DNS નિયમ આઇટમને નાપસંદ કરે છે;
આ ત્રણેય sing-box 1.16.0માં દૂર કરવામાં આવશે.
[સ્થાનાંતરણ](/migration/#ઍડ્રેસ-ફિલ્ટર-ફીલ્ડ્સને-પ્રતિસાદ-મૅચિંગમાં-સ્થાનાંતરિત-કરો-migrate-address-filter-fields-to-response-matching) જુઓ.

**2**:

DNS નિયમોમાં `ip_version` અને `query_type`, તથા સંદર્ભિત નિયમ-સેટ્સમાં `query_type`,
હવે દરેક DNS નિયમ મૂલ્યાંકન પર લાગુ પડે છે, જેમાં કોઈ ચોક્કસ DNS સર્વરને લક્ષ્ય ન બનાવતાં
આંતરિક ડોમેન રિઝોલ્યુશનના મૅચનો પણ સમાવેશ થાય છે (ઉદાહરણ તરીકે `server` સેટ કર્યા વિનાનું `resolve` રૂટ નિયમ ઍક્શન).
આ ફીલ્ડ્સને **1**માં નાપસંદ કરાયેલા કોઈપણ જૂનાં DNS ફીલ્ડ્સ સાથે એક જ DNS કન્ફિગરેશનમાં સંયોજિત કરવાનું હવે સપોર્ટેડ નથી
અને સ્ટાર્ટઅપ સમયે અસ્વીકારવામાં આવે છે.
[સ્થાનાંતરણ](/migration/#dns-નિયમોમાં-ip_version-અને-query_type-વર્તણૂકમાં-ફેરફારો-ip_version-and-query_type-behavior-changes-in-dns-rules) જુઓ.

**3**:

[રૂટ નિયમ](/configuration/route/rule/#package_name_regex),
[DNS નિયમ](/configuration/dns/rule/#package_name_regex) અને
[હેડલેસ નિયમ](/configuration/rule-set/headless-rule/#package_name_regex) જુઓ.

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) જુઓ.

#### 1.13.7

* ફિક્સ અને સુધારો

#### 1.13.6

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.8

* Hysteria2 માટે BBR પ્રોફાઇલ અને હૉપ ઇન્ટરવલ રૅન્ડમાઇઝેશન ઉમેરવામાં આવ્યાં **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Hysteria2 ઇનબાઉન્ડ](/configuration/inbound/hysteria2/#bbr_profile) અને [Hysteria2 આઉટબાઉન્ડ](/configuration/outbound/hysteria2/#bbr_profile) જુઓ.

#### 1.13.5

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.7

* ફિક્સ અને સુધારાઓ

#### 1.13.4

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.4

* ACME સપોર્ટને પ્રમાણપત્ર પ્રદાતા સિસ્ટમમાં રિફૅક્ટર કરવામાં આવ્યો **1**
* Cloudflare Origin CA પ્રમાણપત્ર પ્રદાતા ઉમેરવામાં આવ્યો **2**
* Tailscale પ્રમાણપત્ર પ્રદાતા ઉમેરવામાં આવ્યો **3**
* ફિક્સ અને સુધારાઓ

**1**:

[પ્રમાણપત્ર પ્રદાતા](/configuration/shared/certificate-provider/) અને [સ્થાનાંતરણ](/migration/#ઇનલાઇન-acmeને-પ્રમાણપત્ર-પ્રદાતામાં-સ્થાનાંતરિત-કરો-migrate-inline-acme-to-certificate-provider) જુઓ.

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) જુઓ.

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) જુઓ.

#### 1.13.3

* રિલીઝમાં OpenWrt અને Alpine APK પૅકેજીસ ઉમેરવામાં આવ્યાં **1**
* macOS 10.13 High Sierra પર બૅકપોર્ટ કરવામાં આવ્યું **2**
* OCM સેવા: Responses API માટે WebSocket સપોર્ટ ઉમેરવામાં આવ્યો **3**
* ફિક્સ અને સુધારાઓ

**1**:

Alpine APK ફાઇલો ફાઇલનામમાં `linux` વાપરે છે જેથી તેને `openwrt` પ્રિફિક્સ વાપરતી OpenWrt APKsથી અલગ પાડી શકાય :

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

જૂનાં macOS બાઇનરીઝ (`-legacy-macos-10.13` સફિક્સ સાથે) હવે
[SagerNet/go](https://github.com/SagerNet/go)ના પૅચ સાથે Go 1.25નો ઉપયોગ કરીને બિલ્ડ કરાયેલા
macOS 10.13 High Sierraને સપોર્ટ કરે છે.

**3**:

[OCM](/configuration/service/ocm) જુઓ.

#### 1.12.24

* ફિક્સ અને સુધારાઓ

#### 1.14.0-alpha.2

* રિલીઝમાં OpenWrt અને Alpine APK પૅકેજીસ ઉમેરવામાં આવ્યાં **1**
* macOS 10.13 High Sierra પર બૅકપોર્ટ કરવામાં આવ્યું **2**
* OCM સેવા: Responses API માટે WebSocket સપોર્ટ ઉમેરવામાં આવ્યો **3**
* ફિક્સ અને સુધારાઓ

**1**:

Alpine APK ફાઇલો ફાઇલનામમાં `linux` વાપરે છે જેથી તેને `openwrt` પ્રિફિક્સ વાપરતી OpenWrt APKsથી અલગ પાડી શકાય :

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

જૂનાં macOS બાઇનરીઝ (`-legacy-macos-10.13` સફિક્સ સાથે) હવે
[SagerNet/go](https://github.com/SagerNet/go)ના પૅચ સાથે Go 1.25નો ઉપયોગ કરીને બિલ્ડ કરાયેલા
macOS 10.13 High Sierraને સપોર્ટ કરે છે.

**3**:

[OCM](/configuration/service/ocm) જુઓ.

#### 1.14.0-alpha.1

* `source_mac_address` અને `source_hostname` નિયમ આઇટમ્સ ઉમેરવામાં આવી **1**
* `include_mac_address` અને `exclude_mac_address` TUN વિકલ્પો ઉમેરવામાં આવ્યા **2**
* NaiveProxyને 145.0.7632.159 પર અપડેટ કરવામાં આવ્યું **3**
* ફિક્સ અને સુધારાઓ

**1**:

નેઇબર રિઝોલ્યુશન દ્વારા MAC ઍડ્રેસ અને હોસ્ટનેમ વડે LAN ડિવાઇસિસને મૅચ કરવા માટે નવી નિયમ આઇટમ્સ.
Linux, macOS પર અથવા Android અને macOS પરના ગ્રાફિકલ ક્લાયન્ટ્સમાં સપોર્ટેડ છે.

[રૂટ નિયમ](/configuration/route/rule/#source_mac_address), [DNS નિયમ](/configuration/dns/rule/#source_mac_address) અને [નેઇબર રિઝોલ્યુશન](/configuration/shared/neighbor/) જુઓ.

**2**:

MAC ઍડ્રેસ દ્વારા TUN રૂટિંગમાંથી ડિવાઇસિસને મર્યાદિત કરો અથવા બાકાત રાખો.
માત્ર `auto_route` અને `auto_redirect` સક્ષમ હોય તેવા Linux પર સપોર્ટેડ છે.

[TUN](/configuration/inbound/tun/#include_mac_address) જુઓ.

**3**:

આ NaiveProxy તરફથી સત્તાવાર અપડેટ નથી. તેના બદલે, તે Project S દ્વારા જાળવવામાં આવતું Chromium કોડબેઝ અપડેટ છે.

#### 1.13.2

* ફિક્સ અને સુધારાઓ

#### 1.13.1

* ફિક્સ અને સુધારાઓ

#### 1.12.14

* બૅકપોર્ટ ફિક્સ

#### 1.13.0

1.12 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* NaiveProxy આઉટબાઉન્ડ ઉમેરવામાં આવ્યું **1**
* `auto_redirect` માટે પ્રી-મૅચ સપોર્ટ ઉમેરવામાં આવ્યો **2**
* `auto_redirect`માં સુધારો કરવામાં આવ્યો **3**
* Chrome Root Store પ્રમાણપત્ર વિકલ્પ ઉમેરવામાં આવ્યો **4**
* ACME DNS-01 ચૅલેન્જ પ્રદાતાઓ માટે નવા વિકલ્પો ઉમેરવામાં આવ્યા **5**
* Linux અને Windows માટે Wi-Fi સ્થિતિ સપોર્ટ ઉમેરવામાં આવ્યો **6**
* TLS વિકલ્પો માટે કર્વ પસંદગીઓ, પિન કરેલ પબ્લિક કી SHA256, mTLS અને ECH `query_server_name` ઉમેરવામાં આવ્યાં **7**
* kTLS સપોર્ટ ઉમેરવામાં આવ્યો **8**
* ICMP ઇકો (ping) પ્રોક્સી સપોર્ટ ઉમેરવામાં આવ્યો **9**
* `interface_address`, `network_interface_address` અને `default_interface_address` નિયમ આઇટમ્સ ઉમેરવામાં આવી **10**
* `preferred_by` રૂટ નિયમ આઇટમ ઉમેરવામાં આવી **11**
* `local` DNS સર્વરમાં સુધારો કરવામાં આવ્યો **12**
* લિસન અને ડાયલ ફીલ્ડ્સ માટે `disable_tcp_keep_alive`, `tcp_keep_alive` અને `tcp_keep_alive_interval` વિકલ્પો ઉમેરવામાં આવ્યા **13**
* ડાયલ ફીલ્ડ્સ માટે `bind_address_no_port` વિકલ્પ ઉમેરવામાં આવ્યો **14**
* Tailscale એન્ડપોઇન્ટ માટે સિસ્ટમ ઇન્ટરફેસ, રિલે સર્વર અને જાહેરાત ટૅગ્સ વિકલ્પો ઉમેરવામાં આવ્યા **15**
* Claude Code Multiplexer સેવા ઉમેરવામાં આવી **16**
* OpenAI Codex Multiplexer સેવા ઉમેરવામાં આવી **17**
* Apple/Android: GUI રિફૅક્ટર કરવામાં આવ્યું
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) દ્વારા કન્ફિગરેશન્સ શેર કરવા માટે સપોર્ટ ઉમેરવામાં આવ્યો
* Android: Xposed દ્વારા VPN ડિટેક્શનનો પ્રતિકાર કરવા માટે સપોર્ટ ઉમેરવામાં આવ્યો
* go1.23 માટે સપોર્ટ દૂર કરવામાં આવ્યો **18**
* Android 5.0 માટે સપોર્ટ દૂર કરવામાં આવ્યો **19**
* uTLSને v1.8.2 પર અપડેટ કરવામાં આવ્યું **20**
* quic-goને v0.59.0 પર અપડેટ કરવામાં આવ્યું
* gVisorને v20250811 પર અપડેટ કરવામાં આવ્યું
* Tailscaleને v1.92.4 પર અપડેટ કરવામાં આવ્યું

**1**:

NaiveProxy આઉટબાઉન્ડ હવે QUIC, ECH, UDP over TCP અને કન્ફિગર કરી શકાય તેવા QUIC કન્જેશન કંટ્રોલને સપોર્ટ કરે છે.

માત્ર Apple પ્લેટફૉર્મ્સ, Android, Windows અને કેટલાક Linux આર્કિટેક્ચર્સ પર ઉપલબ્ધ છે.
દરેક Windows રિલીઝમાં `libcronet.dll` સામેલ હોય છે —
ખાતરી કરો કે આ ફાઇલ `sing-box.exe` જે ડિરેક્ટરીમાં છે તે જ ડિરેક્ટરીમાં અથવા `PATH`માં સૂચિબદ્ધ ડિરેક્ટરીમાં હોય.

[NaiveProxy આઉટબાઉન્ડ](/configuration/outbound/naive/) જુઓ.

**2**:

`auto_redirect` હવે તમને રૂટિંગ નિયમોના આધારે કનેક્શન્સ માટે sing-boxને બાયપાસ કરવાની મંજૂરી આપે છે.

આ સુવિધાને સપોર્ટ કરવા માટે એક નવું નિયમ ઍક્શન `bypass` રજૂ કરવામાં આવ્યું છે. પ્રી-મૅચ દરમિયાન મૅચ થાય ત્યારે,
કનેક્શન sing-boxને બાયપાસ કરીને સીધું કનેક્ટ થશે.

આ સુવિધા માટે `auto_redirect` સક્ષમ હોય તેવું Linux જરૂરી છે.

[પ્રી-મૅચ](/configuration/shared/pre-match/) અને [નિયમ ઍક્શન](/configuration/route/rule_action/#bypass) જુઓ.

**3**:

સુસંગતતાની સમસ્યાઓ ફિક્સ કરવા માટે `auto_redirect` હવે ડિફૉલ્ટ રીતે MPTCP કનેક્શન્સ અસ્વીકાર કરે છે.
તમે નવા `exclude_mptcp` વિકલ્પ દ્વારા તેને sing-box બાયપાસ કરવા માટે બદલી શકો છો.

સિસ્ટમ ડિફૉલ્ટ નિયમો (32766: main, 32767: default) પછી તપાસવામાં આવતો ફૉલબૅક iproute2 નિયમ ઉમેરે છે,
જે ખાતરી કરે છે કે સિસ્ટમ ટેબલ્સમાં કોઈ રૂટ ન મળે ત્યારે ટ્રાફિક sing-box ટેબલ પર રૂટ થાય.
નિયમનો ઇન્ડેક્સ `auto_redirect_iproute2_fallback_rule_index` (ડિફૉલ્ટ: 32768) દ્વારા કસ્ટમાઇઝ કરી શકાય છે.

[TUN](/configuration/inbound/tun/#exclude_mptcp) જુઓ.

**4**:

`mozilla`ની સાથે નવા પ્રમાણપત્ર સ્ટોર વિકલ્પ તરીકે `chrome` ઉમેરે છે.
બંને સ્ટોર્સ ચીન-આધારિત CA પ્રમાણપત્રોને ફિલ્ટર કરીને દૂર કરે છે.

[પ્રમાણપત્ર](/configuration/certificate/#store) જુઓ.

**5**:

[DNS-01 ચૅલેન્જ](/configuration/shared/dns01_challenge/) જુઓ.

**6**:

sing-box હવે `wifi_ssid` અને `wifi_bssid` પર આધારિત રૂટિંગ નિયમોને સક્ષમ કરવા માટે Linux અને Windows પર Wi-Fi સ્થિતિનું નિરીક્ષણ કરી શકે છે.

[Wi-Fi સ્થિતિ](/configuration/shared/wifi-state/) જુઓ.

**7**:

[TLS](/configuration/shared/tls/) જુઓ.

**8**:

TLS ઇનબાઉન્ડ માટે `kernel_tx` અને `kernel_rx` વિકલ્પો ઉમેરે છે.
TLS 1.3 સાથે Linux 5.1+ પર `splice(2)` દ્વારા કર્નલ-સ્તરનું TLS ઑફલોડિંગ સક્ષમ કરે છે.

[TLS](/configuration/shared/tls/) જુઓ.

**9**:

sing-box હવે ICMP ઇકો (ping) વિનંતીઓને પ્રોક્સી કરી શકે છે.
રૂટ નિયમો માટે નવો `icmp` નેટવર્ક પ્રકાર ઉપલબ્ધ છે.
TUN, WireGuard અને Tailscale ઇનબાઉન્ડ્સથી Direct, WireGuard અને Tailscale આઉટબાઉન્ડ્સ સુધી સપોર્ટેડ છે.
`reject` ઍક્શન પણ ICMP ઇકો વિનંતીઓનો જવાબ આપી શકે છે.

**10**:

ઇન્ટરફેસ IP ઍડ્રેસના આધારે મૅચિંગ કરવા માટે નવી નિયમ આઇટમ્સ, જે રૂટ નિયમો, DNS નિયમો અને નિયમ-સેટ્સમાં ઉપલબ્ધ છે.

**11**:

આઉટબાઉન્ડ્સના પસંદગીના રૂટ્સ સાથે મેળ ખાય છે.
Tailscale માટે : MagicDNS ડોમેન્સ અને પિયર્સના મંજૂર IPs. WireGuard માટે : પિયર્સના મંજૂર IPs.

**12**:

`local` DNS સર્વર હવે પ્લેટફૉર્મ-નેટિવ રિઝોલ્યુશનનો ઉપયોગ કરે છે :
Apple પ્લેટફૉર્મ્સ પર `getaddrinfo`/libresolv, Linux પર systemd-resolved DBus.
તેમાંથી બહાર નીકળવા માટે નવો `prefer_go` વિકલ્પ ઉપલબ્ધ છે.

[લોકલ DNS](/configuration/dns/server/local/) જુઓ.

**13**:

ડિફૉલ્ટ TCP કીપ-અલાઇવ પ્રારંભિક સમયગાળો 10 મિનિટથી અપડેટ કરીને 5 મિનિટ કરવામાં આવ્યો છે.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#tcp_keep_alive) જુઓ.

**14**:

સોર્સ ઍડ્રેસ સાથે સ્પષ્ટપણે બાઇન્ડ કરતી વખતે Linux સૉકેટ વિકલ્પ `IP_BIND_ADDRESS_NO_PORT` માટે સપોર્ટ ઉમેરે છે.

આ બહુવિધ કનેક્શન્સ માટે સમાન સોર્સ પોર્ટનો ફરીથી ઉપયોગ કરવાની મંજૂરી આપે છે, જે ઉચ્ચ-સમવર્તી પ્રોક્સી પરિસ્થિતિઓ માટે સ્કેલેબિલિટી સુધારે છે.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#bind_address_no_port) જુઓ.

**15**:

Tailscale એન્ડપોઇન્ટ હવે સીધો ટ્રાફિક હૅન્ડલ કરવા માટે સિસ્ટમ TUN ઇન્ટરફેસ બનાવી શકે છે.
ઇનકમિંગ રિલે કનેક્શન્સ માટે નવા `relay_server_port` અને `relay_server_static_endpoints` વિકલ્પો.
ACL ટૅગ જાહેરાત માટે નવો `advertise_tags` વિકલ્પ.

[Tailscale એન્ડપોઇન્ટ](/configuration/endpoint/tailscale/) જુઓ.

**16**:

CCM (Claude Code Multiplexer) સેવા તમને કસ્ટમ ટોકન્સ દ્વારા તમારા લોકલ Claude Code સબ્સ્ક્રિપ્શનને રિમોટલી ઍક્સેસ કરવા દે છે,
જેનાથી રિમોટ ક્લાયન્ટ્સ પર OAuth પ્રમાણીકરણની જરૂરિયાત દૂર થાય છે.

[CCM](/configuration/service/ccm) જુઓ.

**17**:

[OCM](/configuration/service/ocm) જુઓ.

**18**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.13.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.24 જરૂરી છે.

**19**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.13.0 એ Android 5.0ને સપોર્ટ કરતું અંતિમ વર્ઝન હશે,
અને માત્ર અલગ લેગસી બિલ્ડ (`-legacy-android-5` સફિક્સ સાથે) દ્વારા જ.

સ્ટેન્ડઅલોન બાઇનરીઝ માટે, ન્યૂનતમ Android વર્ઝન વધારીને Android 6.0 કરવામાં આવ્યું છે,
કારણ કે Termux માટે Android 7.0 અથવા ત્યારબાદનું જરૂરી છે.

**20**:

આ અપડેટ Chrome 120+ ફિંગરપ્રિન્ટ્સ માટે ખૂટતા પૅડિંગ એક્સટેન્શનને ફિક્સ કરે છે.

તેમજ, uTLS ફિંગરપ્રિન્ટિંગ નબળાઈઓ અંગેની ચેતવણી સાથે દસ્તાવેજીકરણ અપડેટ કરવામાં આવ્યું છે.
મૂળભૂત આર્કિટેક્ચરલ મર્યાદાઓને કારણે સેન્સરશિપ ટાળવા માટે uTLSની ભલામણ કરવામાં આવતી નથી;
TLS ફિંગરપ્રિન્ટ પ્રતિકાર માટે તેના બદલે NaiveProxyનો ઉપયોગ કરો.

#### 1.12.23

* ફિક્સ અને સુધારાઓ

#### 1.13.0-rc.5

* NaiveProxy આઉટબાઉન્ડ માટે `mipsle`, `mips64le`, `riscv64` અને `loong64` સપોર્ટ ઉમેરવામાં આવ્યો

#### 1.12.22

* ફિક્સ અને સુધારાઓ

#### 1.13.0-rc.3

* ફિક્સ અને સુધારાઓ

#### 1.12.21

* ફિક્સ અને સુધારાઓ

#### 1.13.0-rc.2

* ફિક્સ અને સુધારાઓ

#### 1.12.20

* ફિક્સ અને સુધારાઓ

#### 1.13.0-rc.1

* ફિક્સ અને સુધારાઓ

#### 1.12.19

* ફિક્સ અને સુધારાઓ

#### 1.13.0-beta.8

* `auto_redirect` માટે ફૉલબૅક રૂટિંગ નિયમ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

સિસ્ટમ ડિફૉલ્ટ નિયમો (32766: main, 32767: default) પછી તપાસવામાં આવતો ફૉલબૅક iproute2 નિયમ ઉમેરે છે,
જે ખાતરી કરે છે કે સિસ્ટમ ટેબલ્સમાં કોઈ રૂટ ન મળે ત્યારે ટ્રાફિક sing-box ટેબલ પર રૂટ થાય.

નિયમનો ઇન્ડેક્સ `auto_redirect_iproute2_fallback_rule_index` (ડિફૉલ્ટ: 32768) દ્વારા કસ્ટમાઇઝ કરી શકાય છે.

#### 1.12.18

* `auto_redirect` માટે ફૉલબૅક રૂટિંગ નિયમ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

સિસ્ટમ ડિફૉલ્ટ નિયમો (32766: main, 32767: default) પછી તપાસવામાં આવતો ફૉલબૅક iproute2 નિયમ ઉમેરે છે,
જે ખાતરી કરે છે કે સિસ્ટમ ટેબલ્સમાં કોઈ રૂટ ન મળે ત્યારે ટ્રાફિક sing-box ટેબલ પર રૂટ થાય.

નિયમનો ઇન્ડેક્સ `auto_redirect_iproute2_fallback_rule_index` (ડિફૉલ્ટ: 32768) દ્વારા કસ્ટમાઇઝ કરી શકાય છે.

#### 1.13.0-beta.6

* uTLSને v1.8.2 પર અપડેટ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

આ અપડેટ Chrome 120+ ફિંગરપ્રિન્ટ્સ માટે ખૂટતા પૅડિંગ એક્સટેન્શનને ફિક્સ કરે છે.

તેમજ, uTLS ફિંગરપ્રિન્ટિંગ નબળાઈઓ અંગેની ચેતવણી સાથે દસ્તાવેજીકરણ અપડેટ કરવામાં આવ્યું છે.
મૂળભૂત આર્કિટેક્ચરલ મર્યાદાઓને કારણે સેન્સરશિપ ટાળવા માટે uTLSની ભલામણ કરવામાં આવતી નથી;
TLS ફિંગરપ્રિન્ટ પ્રતિકાર માટે તેના બદલે NaiveProxyનો ઉપયોગ કરો.

#### 1.12.17

* uTLSને v1.8.2 પર અપડેટ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

આ અપડેટ Chrome 120+ ફિંગરપ્રિન્ટ્સ માટે ખૂટતા પૅડિંગ એક્સટેન્શનને ફિક્સ કરે છે.

તેમજ, uTLS ફિંગરપ્રિન્ટિંગ નબળાઈઓ અંગેની ચેતવણી સાથે દસ્તાવેજીકરણ અપડેટ કરવામાં આવ્યું છે.
મૂળભૂત આર્કિટેક્ચરલ મર્યાદાઓને કારણે સેન્સરશિપ ટાળવા માટે uTLSની ભલામણ કરવામાં આવતી નથી;
TLS ફિંગરપ્રિન્ટ પ્રતિકાર માટે તેના બદલે NaiveProxyનો ઉપયોગ કરો.

#### 1.13.0-beta.5

* ફિક્સ અને સુધારાઓ

#### 1.12.16

* ફિક્સ અને સુધારાઓ

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) દ્વારા કન્ફિગરેશન્સ શેર કરવા માટે સપોર્ટ ઉમેરવામાં આવ્યો
* Android: Xposed દ્વારા VPN ડિટેક્શનનો પ્રતિકાર કરવા માટે સપોર્ટ ઉમેરવામાં આવ્યો
* quic-goને v0.59.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.13.0-beta.2

* ડાયલ ફીલ્ડ્સ માટે `bind_address_no_port` વિકલ્પ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

સોર્સ ઍડ્રેસ સાથે સ્પષ્ટપણે બાઇન્ડ કરતી વખતે Linux સૉકેટ વિકલ્પ `IP_BIND_ADDRESS_NO_PORT` માટે સપોર્ટ ઉમેરે છે.

આ બહુવિધ કનેક્શન્સ માટે સમાન સોર્સ પોર્ટનો ફરીથી ઉપયોગ કરવાની મંજૂરી આપે છે, જે ઉચ્ચ-સમવર્તી પ્રોક્સી પરિસ્થિતિઓ માટે સ્કેલેબિલિટી સુધારે છે.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#bind_address_no_port) જુઓ.

#### 1.13.0-beta.1

* Tailscale એન્ડપોઇન્ટ માટે સિસ્ટમ ઇન્ટરફેસ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

Tailscale એન્ડપોઇન્ટ હવે સીધો ટ્રાફિક હૅન્ડલ કરવા માટે સિસ્ટમ TUN ઇન્ટરફેસ બનાવી શકે છે.

[Tailscale એન્ડપોઇન્ટ](/configuration/endpoint/tailscale/#system_interface) જુઓ.

#### 1.12.15

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.36

* quic-goને v0.57.1 પર ડાઉનગ્રેડ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.35

* `auto_redirect` માટે પ્રી-મૅચ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

`auto_redirect` હવે તમને રૂટિંગ નિયમોના આધારે કનેક્શન્સ માટે sing-boxને બાયપાસ કરવાની મંજૂરી આપે છે.

આ સુવિધાને સપોર્ટ કરવા માટે એક નવું નિયમ ઍક્શન `bypass` રજૂ કરવામાં આવ્યું છે. પ્રી-મૅચ દરમિયાન મૅચ થાય ત્યારે,
કનેક્શન sing-boxને બાયપાસ કરીને સીધું કનેક્ટ થશે.

આ સુવિધા માટે `auto_redirect` સક્ષમ હોય તેવું Linux જરૂરી છે.

[પ્રી-મૅચ](/configuration/shared/pre-match/) અને [નિયમ ઍક્શન](/configuration/route/rule_action/#bypass) જુઓ.

#### 1.13.0-alpha.34

* Chrome Root Store પ્રમાણપત્ર વિકલ્પ ઉમેરવામાં આવ્યો **1**
* ACME DNS-01 ચૅલેન્જ પ્રદાતાઓ માટે નવા વિકલ્પો ઉમેરવામાં આવ્યા **2**
* Linux અને Windows માટે Wi-Fi સ્થિતિ સપોર્ટ ઉમેરવામાં આવ્યો **3**
* naiveproxyને 143.0.7499.109 પર અપડેટ કરવામાં આવ્યું
* quic-goને v0.58.0 પર અપડેટ કરવામાં આવ્યું
* tailscaleને v1.92.4 પર અપડેટ કરવામાં આવ્યું
* go1.23 માટે સપોર્ટ દૂર કરવામાં આવ્યો **4**
* Android 5.0 માટે સપોર્ટ દૂર કરવામાં આવ્યો **5**

**1**:

`mozilla`ની સાથે નવા પ્રમાણપત્ર સ્ટોર વિકલ્પ તરીકે `chrome` ઉમેરે છે.
બંને સ્ટોર્સ ચીન-આધારિત CA પ્રમાણપત્રોને ફિલ્ટર કરીને દૂર કરે છે.

[પ્રમાણપત્ર](/configuration/certificate/#store) જુઓ.

**2**:

[DNS-01 ચૅલેન્જ](/configuration/shared/dns01_challenge/) જુઓ.

**3**:

sing-box હવે `wifi_ssid` અને `wifi_bssid` પર આધારિત રૂટિંગ નિયમોને સક્ષમ કરવા માટે Linux અને Windows પર Wi-Fi સ્થિતિનું નિરીક્ષણ કરી શકે છે.

[Wi-Fi સ્થિતિ](/configuration/shared/wifi-state/) જુઓ.

**4**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.13.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.24 જરૂરી છે.

**5**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.13.0 એ Android 5.0ને સપોર્ટ કરતું અંતિમ વર્ઝન હશે,
અને માત્ર અલગ લેગસી બિલ્ડ (`-legacy-android-5` સફિક્સ સાથે) દ્વારા જ.

સ્ટેન્ડઅલોન બાઇનરીઝ માટે, ન્યૂનતમ Android વર્ઝન વધારીને Android 6.0 કરવામાં આવ્યું છે,
કારણ કે Termux માટે Android 7.0 અથવા ત્યારબાદનું જરૂરી છે.

#### 1.12.14

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.33

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.32

* NaiveProxy આઉટબાઉન્ડ માટે `certificate_public_key_sha256` વિકલ્પ દૂર કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

સેલ્ફ-સાઇન્ડ પ્રમાણપત્રો ટ્રાફિક વર્તણૂકમાં નોંધપાત્ર ફેરફાર કરે છે, જે ટ્રાફિક વિશ્લેષણનો પ્રતિકાર કરવાના NaiveProxyની ડિઝાઇનના હેતુને નિષ્ફળ બનાવે છે.
આ કારણોસર, અને જાળવણી ખર્ચને કારણે, સેલ્ફ-સાઇન્ડ પ્રમાણપત્રોનો ઉપયોગ સરળ બનાવવા માટે રચાયેલ `certificate_public_key_sha256`ને સપોર્ટ કરવાનું ચાલુ રાખવાનું કોઈ કારણ નથી.

#### 1.13.0-alpha.31

* NaiveProxy આઉટબાઉન્ડ માટે QUIC સપોર્ટ ઉમેરવામાં આવ્યો **1**
* NaiveProxy માટે QUIC કન્જેશન કંટ્રોલ વિકલ્પ ઉમેરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

NaiveProxy આઉટબાઉન્ડ હવે QUICને સપોર્ટ કરે છે.

[NaiveProxy આઉટબાઉન્ડ](/configuration/outbound/naive/#quic) જુઓ.

**2**:

NaiveProxy ઇનબાઉન્ડ અને આઉટબાઉન્ડ હવે BBR અને BBRv2 સહિત કન્ફિગર કરી શકાય તેવા QUIC કન્જેશન કંટ્રોલ અલ્ગોરિધમ્સને સપોર્ટ કરે છે.

[NaiveProxy ઇનબાઉન્ડ](/configuration/inbound/naive/#quic_congestion_control) અને [NaiveProxy આઉટબાઉન્ડ](/configuration/outbound/naive/#quic_congestion_control) જુઓ.

#### 1.13.0-alpha.30

* NaiveProxy આઉટબાઉન્ડ માટે ECH સપોર્ટ ઉમેરવામાં આવ્યો **1**
* `tls.ech.query_server_name` વિકલ્પ ઉમેરવામાં આવ્યો **2**
* Windows પર NaiveProxy આઉટબાઉન્ડ ફિક્સ કરવામાં આવ્યું **3**
* OpenAI Codex Multiplexer સેવા ઉમેરવામાં આવી **4**
* ફિક્સ અને સુધારાઓ

**1**:

[NaiveProxy આઉટબાઉન્ડ](/configuration/outbound/naive/#tls) જુઓ.

**2**:

[TLS](/configuration/shared/tls/#query_server_name) જુઓ.

**3**:

દરેક Windows રિલીઝમાં હવે `libcronet.dll` સામેલ હોય છે.
ખાતરી કરો કે આ ફાઇલ `sing-box.exe` જે ડિરેક્ટરીમાં છે તે જ ડિરેક્ટરીમાં અથવા `PATH`માં સૂચિબદ્ધ ડિરેક્ટરીમાં હોય.

**4**:

[OCM](/configuration/service/ocm) જુઓ.

#### 1.13.0-alpha.29

* naiveproxy આઉટબાઉન્ડ માટે UDP over TCP સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[NaiveProxy આઉટબાઉન્ડ](/configuration/outbound/naive/#udp_over_tcp) જુઓ.

#### 1.13.0-alpha.28

* naiveproxy આઉટબાઉન્ડ ઉમેરવામાં આવ્યું **1**
* ડાયલ ફીલ્ડ્સ માટે `disable_tcp_keep_alive`, `tcp_keep_alive` અને `tcp_keep_alive_interval` વિકલ્પો ઉમેરવામાં આવ્યા **2**
* ડિફૉલ્ટ TCP કીપ-અલાઇવ પ્રારંભિક સમયગાળો 10 મિનિટથી અપડેટ કરીને 5 મિનિટ કરવામાં આવ્યો
* quic-goને v0.57.1 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

માત્ર Apple પ્લેટફૉર્મ્સ, Android, Windows અને કેટલાક Linux આર્કિટેક્ચર્સ પર ઉપલબ્ધ છે.

[NaiveProxy આઉટબાઉન્ડ](/configuration/outbound/naive/) જુઓ.

**2**:

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#tcp_keep_alive) જુઓ.

* __દુર્ભાગ્યે, બિન-તકનીકી કારણોસર, અમે હાલમાં macOS ક્લાયન્ટના સ્ટેન્ડઅલોન વર્ઝનને નોટરાઇઝ કરવામાં અસમર્થ છીએ :
કારણ કે સિસ્ટમ એક્સટેન્શન્સને કાર્ય કરવા માટે સિગ્નેચરની જરૂર હોય છે, તેથી અમારે તેનું રિલીઝ અસ્થાયી રૂપે રોકવું પડ્યું છે.__

__અમે App Store રિલીઝ સમસ્યાને ફિક્સ કરવાની અને નવો સ્ટેન્ડઅલોન ડેસ્કટોપ ક્લાયન્ટ લૉન્ચ કરવાની યોજના ધરાવીએ છીએ, પરંતુ ત્યાં સુધી,
માત્ર TestFlight પરના ક્લાયન્ટ્સ જ ઉપલબ્ધ રહેશે (સિવાય કે તમારી પાસે Apple Developer Program હોય અને તમે સોર્સ કોડમાંથી કમ્પાઇલ કરો).__

#### 1.12.13

* naive ઇનબાઉન્ડ ફિક્સ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

__દુર્ભાગ્યે, બિન-તકનીકી કારણોસર, અમે હાલમાં macOS ક્લાયન્ટના સ્ટેન્ડઅલોન વર્ઝનને નોટરાઇઝ કરવામાં અસમર્થ છીએ : કારણ
કે સિસ્ટમ એક્સટેન્શન્સને કાર્ય કરવા માટે સિગ્નેચરની જરૂર હોય છે, તેથી અમારે તેનું રિલીઝ અસ્થાયી રૂપે રોકવું પડ્યું
છે.__

__અમે App Store રિલીઝ સમસ્યાને ફિક્સ કરવાની અને નવો સ્ટેન્ડઅલોન ડેસ્કટોપ ક્લાયન્ટ લૉન્ચ કરવાની યોજના ધરાવીએ છીએ,
પરંતુ ત્યાં સુધી, માત્ર TestFlight પરના ક્લાયન્ટ્સ જ ઉપલબ્ધ રહેશે (સિવાય કે તમારી પાસે Apple Developer Program હોય
અને તમે સોર્સ કોડમાંથી કમ્પાઇલ કરો).__

#### 1.12.12

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.26

* quic-goને v0.55.0 પર અપડેટ કરવામાં આવ્યું
* hysteria2માં મેમરી લીક ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.12.11

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.24

* Claude Code Multiplexer સેવા ઉમેરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

CCM (Claude Code Multiplexer) સેવા તમને કસ્ટમ ટોકન્સ દ્વારા તમારા લોકલ Claude Code સબ્સ્ક્રિપ્શનને રિમોટલી ઍક્સેસ
કરવા દે છે, જેનાથી રિમોટ ક્લાયન્ટ્સ પર OAuth પ્રમાણીકરણની જરૂરિયાત દૂર થાય છે.

[CCM](/configuration/service/ccm) જુઓ.

#### 1.13.0-alpha.23

* MPTCP સાથેની સુસંગતતાની સમસ્યા ફિક્સ કરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

સુસંગતતાની સમસ્યાઓ ઉકેલવા માટે `auto_redirect` હવે ડિફૉલ્ટ રીતે MPTCP કનેક્શન નકારે છે, પરંતુ નવા `exclude_mptcp`
વિકલ્પ દ્વારા તમે આ કનેક્શનને sing-box બાયપાસ કરવા દઈ શકો છો.

[TUN](/configuration/inbound/tun/#exclude_mptcp) જુઓ.

#### 1.13.0-alpha.22

* uTLSને v1.8.1 પર અપડેટ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

આ અપડેટમાં એક ગંભીર સમસ્યા ફિક્સ કરવામાં આવી જેના કારણે Chromeની નકલ કરતી ફિંગરપ્રિન્ટ ઓળખાઈ જતી હતી.
<https://github.com/refraction-networking/utls/pull/375> જુઓ.

#### 1.12.10

* uTLSને v1.8.1 પર અપડેટ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

આ અપડેટમાં એક ગંભીર સમસ્યા ફિક્સ કરવામાં આવી જેના કારણે Chromeની નકલ કરતી ફિંગરપ્રિન્ટ ઓળખાઈ જતી હતી.
<https://github.com/refraction-networking/utls/pull/375> જુઓ.

#### 1.13.0-alpha.21

* ક્લાયન્ટના વિકલ્પોમાં mTLS સપોર્ટ ખૂટતો હોવાની સમસ્યા ફિક્સ કરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

[TLS](/configuration/shared/tls/) જુઓ.

#### 1.12.9

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.16

* TLS વિકલ્પોમાં કર્વની પસંદગી, પિન કરેલી પબ્લિક કીનો SHA256 અને mTLS ઉમેરવામાં આવ્યાં **1**
* ફિક્સ અને સુધારાઓ

[TLS](/configuration/shared/tls/) જુઓ.

#### 1.13.0-alpha.15

* quic-goને v0.54.0 પર અપડેટ કરવામાં આવ્યું
* gVisorને v20250811 પર અપડેટ કરવામાં આવ્યું
* Tailscaleને v1.86.5 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.12.8

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.11

* ફિક્સ અને સુધારાઓ

#### 1.12.5

* ફિક્સ અને સુધારાઓ

#### 1.13.0-alpha.10

* kTLS સપોર્ટમાં સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

kTLS હવે uTLS સિવાયનાં કસ્ટમ TLS અમલીકરણો સાથે પણ સુસંગત છે.

#### 1.12.4

* ફિક્સ અને સુધારાઓ

#### 1.12.3

* ફિક્સ અને સુધારાઓ

#### 1.12.2

* ફિક્સ અને સુધારાઓ

#### 1.12.1

* ફિક્સ અને સુધારાઓ

#### 1.12.0

* DNS સર્વરની આંતરિક રચના બદલવામાં આવી **1**
* ડોમેન રિઝૉલ્વરના વિકલ્પો ઉમેરવામાં આવ્યા **2**
* રૂટ વિકલ્પો અને આઉટબાઉન્ડ TLS વિકલ્પોમાં TLS ફ્રૅગમેન્ટ/રેકૉર્ડ ફ્રૅગમેન્ટ સપોર્ટ ઉમેરવામાં આવ્યો **3**
* પ્રમાણપત્રના વિકલ્પો ઉમેરવામાં આવ્યા **4**
* Tailscale એન્ડપોઇન્ટ અને DNS સર્વર ઉમેરવામાં આવ્યાં **5**
* go1.22 માટે સપોર્ટ દૂર કરવામાં આવ્યો **6**
* AnyTLS પ્રોટોકોલ ઉમેરવામાં આવ્યો **7**
* સ્ટાન્ડર્ડ લાઇબ્રેરીના ECH અમલીકરણ પર સ્થાનાંતરણ કરવામાં આવ્યું **8**
* NTP સ્નિફર ઉમેરવામાં આવ્યો **9**
* ShadowTLS ઇનબાઉન્ડ માટે વાઇલ્ડકાર્ડ SNI સપોર્ટ ઉમેરવામાં આવ્યો **10**
* `auto_redirect`માં સુધારો કરવામાં આવ્યો **11**
* લિસનર્સ માટે કંટ્રોલ વિકલ્પો ઉમેરવામાં આવ્યા **12**
* DERP સેવા ઉમેરવામાં આવી **13**
* Resolved સેવા અને DNS સર્વર ઉમેરવામાં આવ્યાં **14**
* SSM API સેવા ઉમેરવામાં આવી **15**
* tun માટે લૂપબૅક ઍડ્રેસ સપોર્ટ ઉમેરવામાં આવ્યો **16**
* Apple પ્લેટફૉર્મ્સ પર tunના પ્રદર્શનમાં સુધારો કરવામાં આવ્યો **17**
* quic-goને v0.52.0 પર અપડેટ કરવામાં આવ્યું
* gVisorને 20250319.0 પર અપડેટ કરવામાં આવ્યું
* સ્ટોરમાં ગ્રાફિકલ ક્લાયન્ટ્સની સ્થિતિ અપડેટ કરવામાં આવી **18**

**1**:

વધુ સારું પ્રદર્શન મેળવવા અને વધતા લોડને સંભાળી શકવા માટે DNS સર્વરની આંતરિક રચના બદલવામાં આવી છે.

[DNS સર્વર](/configuration/dns/server/) જુઓ.

સ્થાનાંતરણ માટે [DNS સર્વરનાં નવાં ફૉર્મૅટ પર જાઓ](/migration/#નવાં-dns-સર્વર-ફૉર્મેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-to-new-dns-server-formats) જુઓ.

sing-box 1.14.0માં જૂનાં ફૉર્મૅટ માટે સપોર્ટ દૂર કરવામાં આવશે.

**2**:

જૂના `outbound` DNS નિયમો હવે અપ્રચલિત છે. તેમની જગ્યાએ તમે નવો `domain_resolver` વિકલ્પ વાપરી શકો છો.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#domain_resolver) અને
[રૂટ](/configuration/route/#default_domain_resolver) જુઓ.

સ્થાનાંતરણ માટે
[આઉટબાઉન્ડ DNS નિયમની આઇટમને ડોમેન રિઝૉલ્વરમાં ખસેડો](/migration/#આઉટબાઉન્ડ-dns-નિયમ-આઇટમ્સને-ડોમેન-રિઝોલ્વરમાં-સ્થાનાંતરિત-કરો-migrate-outbound-dns-rule-items-to-domain-resolver)
જુઓ.

**3**:

[રૂટ ઍક્શન](/configuration/route/rule_action/#tls_fragment) અને [TLS](/configuration/shared/tls/) જુઓ.

**4**:

પ્રમાણપત્રના નવા વિકલ્પો દ્વારા તમે વિશ્વસનીય X509 CA પ્રમાણપત્રોની ડિફૉલ્ટ સૂચિનું સંચાલન કરી શકો છો.

સિસ્ટમની પ્રમાણપત્ર સૂચિ માટે Go દ્વારા Androidનાં વિશ્વસનીય પ્રમાણપત્રો યોગ્ય રીતે ન વંચાતાં હોવાની સમસ્યા ફિક્સ
કરવામાં આવી.

તમે તેના બદલે Mozilla Included Listનો ઉપયોગ કરી શકો છો અથવા જાતે વિશ્વસનીય પ્રમાણપત્રો ઉમેરી શકો છો.

[પ્રમાણપત્ર](/configuration/certificate/) જુઓ.

**5**:

[Tailscale](/configuration/endpoint/tailscale/) જુઓ.

**6**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.12.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.23 જરૂરી છે.

Windows 7ના વપરાશકર્તાઓ માટે લેગસી બાઇનરી હજી પણ Go 1.23 અને [MetaCubeX/go](https://github.com/MetaCubeX/go)ના પૅચ
દ્વારા કમ્પાઇલ કરવામાં આવે છે.

**7**:

નવો AnyTLS પ્રોટોકોલ TLS પ્રોક્સી ટ્રાફિકની વિશિષ્ટ લાક્ષણિકતાઓ ઘટાડવાનો દાવો કરે છે અને તેમાં મલ્ટિપ્લેક્સિંગની
નવી પદ્ધતિ છે.

[AnyTLS ઇનબાઉન્ડ](/configuration/inbound/anytls/) અને [AnyTLS આઉટબાઉન્ડ](/configuration/outbound/anytls/) જુઓ.

**8**:

[TLS](/configuration/shared/tls) જુઓ.

બિલ્ડ ટૅગ `with_ech` હવે જરૂરી નથી, તેથી તેને દૂર કરવામાં આવ્યો છે.

**9**:

[પ્રોટોકોલ સ્નિફિંગ](/configuration/route/sniff/) જુઓ.

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) જુઓ.

**11**:

હવે `auto_redirect` tun અને Docker બ્રિજ નેટવર્ક વચ્ચેની સુસંગતતાની સમસ્યાઓ ઉકેલે છે.
[Tun](/configuration/inbound/tun/#auto_redirect) જુઓ.

**12**:

તમે હવે લિસન ફીલ્ડ્સમાં `bind_interface`, `routing_mark` અને `reuse_addr` સેટ કરી શકો છો.

[લિસન ફીલ્ડ્સ](/configuration/shared/listen/) જુઓ.

**13**:

DERP સેવા એ [derper](https://pkg.go.dev/tailscale.com/cmd/derper) જેવું Tailscale DERP સર્વર છે.

[DERP સેવા](/configuration/service/derp/) જુઓ.

**14**:

Resolved એ systemd-resolvedની DBUS સેવાનું અનુકરણ કરતી સેવા છે, જે અન્ય પ્રોગ્રામ (દા.ત. NetworkManager) પાસેથી DNS
સેટિંગ્સ મેળવે છે અને DNS રિઝૉલ્યુશન પૂરું પાડે છે.

[Resolved સેવા](/configuration/service/resolved/) અને [Resolved DNS સર્વર](/configuration/dns/server/resolved/)
જુઓ.

**15**:

SSM API સેવા એ Shadowsocks સર્વરનું સંચાલન કરવા માટેનું RESTful API સર્વર છે.

[SSM API સેવા](/configuration/service/ssm-api/) જુઓ.

**16**:

TUNમાં હવે SideStoreના StosVPNનો અમલ કરવામાં આવ્યો છે.

[Tun](/configuration/inbound/tun/#loopback_address) જુઓ.

**17**:

અમે Apple પ્લેટફૉર્મ્સ પર tun ઇનબાઉન્ડના પ્રદર્શનમાં, ખાસ કરીને gVisor સ્ટૅકમાં, નોંધપાત્ર સુધારો કર્યો છે.

નીચેનાં પરિણામો M4 MacBook Pro પર
[tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) વડે કરેલા
પરીક્ષણમાંથી મળ્યાં છે.

| વર્ઝન | સ્ટૅક | MTU | અપલોડ | ડાઉનલોડ |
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

App Store અને Play Store પર અમારી sing-box ઍપ અપડેટ કરવામાં અમને હજી પણ સમસ્યાઓ નડે છે. અમે ઍપ ફરીથી લખીને સબમિટ ન
કરીએ ત્યાં સુધી તેને પુનઃસ્થાપિત કરવી શક્ય જણાતી નથી. તેથી આ રિલીઝ પછી કોઈ નવી માહિતી મળે તો જ અમે ફરી આ સૂચના
આપીશું.

### 1.11.15

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.32

* Apple પ્લેટફૉર્મ્સ પર tunના પ્રદર્શનમાં સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

અમે Apple પ્લેટફૉર્મ્સ પર tun ઇનબાઉન્ડના પ્રદર્શનમાં, ખાસ કરીને gVisor સ્ટૅકમાં, નોંધપાત્ર સુધારો કર્યો છે.

### 1.11.14

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.24

* `tls_fragment` અને `tls_record_fragment` એકસાથે સક્ષમ કરવાની સુવિધા ઉમેરવામાં આવી **1**
* TLS ક્લાયન્ટ કન્ફિગરેશન માટે પણ ફ્રૅગમેન્ટ વિકલ્પો ઉમેરવામાં આવ્યા **2**
* ફિક્સ અને સુધારાઓ

**1**:

માત્ર ડિબગિંગ માટે. જો રેકૉર્ડ ફ્રૅગમેન્ટેશન કામ કરતું હોય તો આને અક્ષમ કરવાની ભલામણ કરવામાં આવે છે.

[રૂટ ઍક્શન](/configuration/route/rule_action/#tls_fragment) જુઓ.

**2**:

[TLS](/configuration/shared/tls/) જુઓ.

#### 1.12.0-beta.23

* tun માટે લૂપબૅક ઍડ્રેસ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ssm-api માટે કૅશ સપોર્ટ ઉમેરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

TUNમાં હવે SideStoreના StosVPNનો અમલ કરવામાં આવ્યો છે.

[Tun](/configuration/inbound/tun/#loopback_address) જુઓ.

**2**:

[SSM API સેવા](/configuration/service/ssm-api/#cache_path) જુઓ.

#### 1.12.0-beta.21

* DERP સેવા માટે `home` વિકલ્પ ખૂટતો હોવાની સમસ્યા ફિક્સ કરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

derperના `-home` ફ્લૅગની જેમ જ તમે હવે DERP હોમ પેજ પર શું દેખાય તે પસંદ કરી શકો છો.

[DERP](/configuration/service/derp/#home) જુઓ.

### 1.11.13

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.17

* quic-goને v0.52.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.12.0-beta.15

* DERP સેવા ઉમેરવામાં આવી **1**
* Resolved સેવા અને DNS સર્વર ઉમેરવામાં આવ્યાં **2**
* SSM API સેવા ઉમેરવામાં આવી **3**
* ફિક્સ અને સુધારાઓ

**1**:

DERP સેવા એ [derper](https://pkg.go.dev/tailscale.com/cmd/derper) જેવું Tailscale DERP સર્વર છે.

[DERP સેવા](/configuration/service/derp/) જુઓ.

**2**:

Resolved એ systemd-resolvedની DBUS સેવાનું અનુકરણ કરતી સેવા છે, જે અન્ય પ્રોગ્રામ (દા.ત. NetworkManager) પાસેથી DNS
સેટિંગ્સ મેળવે છે અને DNS રિઝૉલ્યુશન પૂરું પાડે છે.

[Resolved સેવા](/configuration/service/resolved/) અને [Resolved DNS સર્વર](/configuration/dns/server/resolved/)
જુઓ.

**3**:

SSM API સેવા એ Shadowsocks સર્વરનું સંચાલન કરવા માટેનું RESTful API સર્વર છે.

[SSM API સેવા](/configuration/service/ssm-api/) જુઓ.

### 1.11.11

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.13

* TLS રેકૉર્ડ ફ્રૅગમેન્ટ માટે રૂટ વિકલ્પો ઉમેરવામાં આવ્યા **1**
* Tailscale માટે ખૂટતો `accept_routes` વિકલ્પ ઉમેરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

[રૂટ ઍક્શન](/configuration/route/rule_action/#tls_record_fragment) જુઓ.

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) જુઓ.

#### 1.12.0-beta.10

* લિસનર્સ માટે કંટ્રોલ વિકલ્પો ઉમેરવામાં આવ્યા **1**
* ફિક્સ અને સુધારાઓ

**1**:

તમે હવે લિસન ફીલ્ડ્સમાં `bind_interface`, `routing_mark` અને `reuse_addr` સેટ કરી શકો છો.

[લિસન ફીલ્ડ્સ](/configuration/shared/listen/) જુઓ.

### 1.11.10

* `block` આઉટબાઉન્ડને અપ્રચલિત જાહેર કરવાનો નિર્ણય પાછો ખેંચવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

સિલેક્ટરમાં `block` આઉટબાઉન્ડ વાપરવાનો હજી કોઈ વિકલ્પ નથી. આથી ભવિષ્યમાં વિકલ્પ ઉપલબ્ધ થાય ત્યાં સુધી અમે `block`
આઉટબાઉન્ડને અપ્રચલિત ગણવાનો નિર્ણય હંગામી ધોરણે પાછો ખેંચ્યો છે.

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.9

* quic-goને v0.51.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

### 1.11.9

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.5

* ફિક્સ અને સુધારાઓ

### 1.11.8

* `auto_redirect`માં સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

હવે `auto_redirect` TUN અને Docker બ્રિજ નેટવર્ક વચ્ચેની સુસંગતતાની સમસ્યાઓ ઉકેલે છે.
[Tun](/configuration/inbound/tun/#auto_redirect) જુઓ.

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.3

* ફિક્સ અને સુધારાઓ

### 1.11.7

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-beta.1

* ફિક્સ અને સુધારાઓ

**1**:

હવે `auto_redirect` tun અને Docker બ્રિજ નેટવર્ક વચ્ચેની સુસંગતતાની સમસ્યાઓ ઉકેલે છે.
[Tun](/configuration/inbound/tun/#auto_redirect) જુઓ.

### 1.11.6

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-alpha.19

* gVisorને 20250319.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.12.0-alpha.18

* ShadowTLS ઇનબાઉન્ડ માટે વાઇલ્ડકાર્ડ SNI સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) જુઓ.

#### 1.12.0-alpha.17

* NTP સ્નિફર ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[પ્રોટોકોલ સ્નિફિંગ](/configuration/route/sniff/) જુઓ.

#### 1.12.0-alpha.16

* `domain_resolver`ની વર્તણૂક બદલવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

માત્ર એક DNS સર્વર કન્ફિગર કરેલું હોય એ સ્થિતિમાં હવે `route.default_domain_resolver` અથવા
`outbound.domain_resolver` વૈકલ્પિક છે.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#domain_resolver) જુઓ.

### 1.11.5

* ફિક્સ અને સુધારાઓ

_સમીક્ષકે ભૂલથી એવું તારણ કાઢ્યું કે અમે નિયમોનો ભંગ કર્યો છે. આથી અમે હાલ App Store પર sing-box ઍપ અપડેટ કરી શકતા
નથી (TestFlight વપરાશકર્તાઓને અસર થતી નથી)._

#### 1.12.0-alpha.13

* `predefined` DNS સર્વરને DNS નિયમ ઍક્શનમાં ખસેડવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

[DNS નિયમ ઍક્શન](/configuration/dns/rule_action/#predefined) જુઓ.

### 1.11.4

* ફિક્સ અને સુધારાઓ

#### 1.12.0-alpha.11

* ફિક્સ અને સુધારાઓ

#### 1.12.0-alpha.10

* AnyTLS પ્રોટોકોલ ઉમેરવામાં આવ્યો **1**
* `resolve` રૂટ ઍક્શનમાં સુધારો કરવામાં આવ્યો **2**
* સ્ટાન્ડર્ડ લાઇબ્રેરીના ECH અમલીકરણ પર સ્થાનાંતરણ કરવામાં આવ્યું **3**
* ફિક્સ અને સુધારાઓ

**1**:

નવો AnyTLS પ્રોટોકોલ TLS પ્રોક્સી ટ્રાફિકની વિશિષ્ટ લાક્ષણિકતાઓ ઘટાડવાનો દાવો કરે છે અને તેમાં મલ્ટિપ્લેક્સિંગની
નવી પદ્ધતિ છે.

[AnyTLS ઇનબાઉન્ડ](/configuration/inbound/anytls/) અને [AnyTLS આઉટબાઉન્ડ](/configuration/outbound/anytls/) જુઓ.

**2**:

DNS રૂટ ઍક્શનની જેમ હવે `resolve` રૂટ ઍક્શન પણ `disable_cache` અને અન્ય વિકલ્પો સ્વીકારે છે.
[રૂટ ઍક્શન](/configuration/route/rule_action) જુઓ.

**3**:

[TLS](/configuration/shared/tls) જુઓ.

બિલ્ડ ટૅગ `with_ech` હવે જરૂરી નથી, તેથી તેને દૂર કરવામાં આવ્યો છે.

#### 1.12.0-alpha.7

* Tailscale DNS સર્વર ઉમેરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Tailscale](/configuration/dns/server/tailscale/) જુઓ.

#### 1.12.0-alpha.6

* Tailscale એન્ડપોઇન્ટ ઉમેરવામાં આવ્યો **1**
* go1.22 માટે સપોર્ટ દૂર કરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

[Tailscale](/configuration/endpoint/tailscale/) જુઓ.

**2**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.12.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.23 જરૂરી છે.

Windows 7ના વપરાશકર્તાઓ માટે લેગસી બાઇનરી હજી પણ Go 1.23 અને [MetaCubeX/go](https://github.com/MetaCubeX/go)ના પૅચ
દ્વારા કમ્પાઇલ કરવામાં આવે છે.

### 1.11.3

* ફિક્સ અને સુધારાઓ

_સતત એકીકરણની પ્રક્રિયામાં બગને કારણે ખોટી બાઇનરી રિલીઝ થઈ હતી, તેથી આ વર્ઝન 1.11.2ને ઓવરરાઇટ કરે છે._

#### 1.12.0-alpha.5

* ફિક્સ અને સુધારાઓ

### 1.11.1

* ફિક્સ અને સુધારાઓ

#### 1.12.0-alpha.2

* quic-goને v0.49.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.12.0-alpha.1

* DNS સર્વરની આંતરિક રચના બદલવામાં આવી **1**
* ડોમેન રિઝૉલ્વરના વિકલ્પો ઉમેરવામાં આવ્યા **2**
* TLS ફ્રૅગમેન્ટ માટે રૂટ વિકલ્પો ઉમેરવામાં આવ્યા **3**
* પ્રમાણપત્રના વિકલ્પો ઉમેરવામાં આવ્યા **4**

**1**:

વધુ સારું પ્રદર્શન મેળવવા અને વધતા લોડને સંભાળી શકવા માટે DNS સર્વરની આંતરિક રચના બદલવામાં આવી છે.

[DNS સર્વર](/configuration/dns/server/) જુઓ.

સ્થાનાંતરણ માટે [DNS સર્વરનાં નવાં ફૉર્મૅટ પર જાઓ](/migration/#નવાં-dns-સર્વર-ફૉર્મેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-to-new-dns-server-formats) જુઓ.

sing-box 1.14.0માં જૂનાં ફૉર્મૅટ માટે સપોર્ટ દૂર કરવામાં આવશે.

**2**:

જૂના `outbound` DNS નિયમો હવે અપ્રચલિત છે. તેમની જગ્યાએ તમે નવો `domain_resolver` વિકલ્પ વાપરી શકો છો.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#domain_resolver) અને
[રૂટ](/configuration/route/#default_domain_resolver) જુઓ.

સ્થાનાંતરણ માટે
[આઉટબાઉન્ડ DNS નિયમની આઇટમને ડોમેન રિઝૉલ્વરમાં ખસેડો](/migration/#આઉટબાઉન્ડ-dns-નિયમ-આઇટમ્સને-ડોમેન-રિઝોલ્વરમાં-સ્થાનાંતરિત-કરો-migrate-outbound-dns-rule-items-to-domain-resolver)
જુઓ.

**3**:

TLS ફ્રૅગમેન્ટના નવા રૂટ વિકલ્પો દ્વારા તમે ફાયરવૉલ બાયપાસ કરવા TLS હૅન્ડશેકના ટુકડા કરી શકો છો.

આ સુવિધા **પ્લેનટેક્સ્ટ પૅકેટ મૅચિંગ** પર આધારિત સરળ ફાયરવૉલને બાયપાસ કરવા માટે છે. વાસ્તવિક સેન્સરશિપ બાયપાસ કરવા
તેનો ઉપયોગ ન કરવો જોઈએ.

તેની રચનામાં પ્રદર્શનને પ્રાથમિકતા આપવામાં આવી નથી, તેથી તેને તમામ કનેક્શન પર લાગુ કરવાને બદલે માત્ર બ્લૉક થયાં
હોવાનું જાણીતું હોય એવાં સર્વર નામો પર જ લાગુ કરવી જોઈએ.

[રૂટ ઍક્શન](/configuration/route/rule_action/#tls_fragment) જુઓ.

**4**:

પ્રમાણપત્રના નવા વિકલ્પો દ્વારા તમે વિશ્વસનીય X509 CA પ્રમાણપત્રોની ડિફૉલ્ટ સૂચિનું સંચાલન કરી શકો છો.

સિસ્ટમની પ્રમાણપત્ર સૂચિ માટે Go દ્વારા Androidનાં વિશ્વસનીય પ્રમાણપત્રો યોગ્ય રીતે ન વંચાતાં હોવાની સમસ્યા ફિક્સ
કરવામાં આવી.

તમે તેના બદલે Mozilla Included Listનો ઉપયોગ કરી શકો છો અથવા જાતે વિશ્વસનીય પ્રમાણપત્રો ઉમેરી શકો છો.

[પ્રમાણપત્ર](/configuration/certificate/) જુઓ.

### 1.11.0

1.10 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* નિયમ ઍક્શન રજૂ કરવામાં આવી **1**
* tunની સુસંગતતામાં સુધારો કરવામાં આવ્યો **3**
* રૂટ વિકલ્પોને રૂટ ઍક્શનમાં ભેળવવામાં આવ્યા **4**
* `network_type`, `network_is_expensive` અને `network_is_constrainted` નિયમ આઇટમ્સ ઉમેરવામાં આવી **5**
* એકથી વધુ નેટવર્ક દ્વારા ડાયલ કરવાની સુવિધા ઉમેરવામાં આવી **6**
* `cache_capacity` DNS વિકલ્પ ઉમેરવામાં આવ્યો **7**
* `override_address` અને `override_port` રૂટ વિકલ્પો ઉમેરવામાં આવ્યા **8**
* WireGuard આઉટબાઉન્ડને એન્ડપોઇન્ટમાં અપગ્રેડ કરવામાં આવ્યું **9**
* WireGuard માટે UDP GSO સપોર્ટ ઉમેરવામાં આવ્યો
* GSOને પરિસ્થિતિ પ્રમાણે આપમેળે બદલાતું કરવામાં આવ્યું **10**
* UDP ટાઇમઆઉટ માટે રૂટ વિકલ્પ ઉમેરવામાં આવ્યો **11**
* hysteria2 માટે માસ્કરેડના વધુ વિકલ્પો ઉમેરવામાં આવ્યા **12**
* `rule-set merge` કમાન્ડ ઉમેરવામાં આવ્યો
* Hysteria2 માટે પોર્ટ હૉપિંગ સપોર્ટ ઉમેરવામાં આવ્યો **13**
* Hysteria2માં `ignore_client_bandwidth`ની વર્તણૂક બદલવામાં આવી **14**

**1**:

નવાં નિયમ ઍક્શન જૂનાં ઇનબાઉન્ડ ફીલ્ડ્સ અને વિશેષ આઉટબાઉન્ડ ફીલ્ડ્સનું સ્થાન લે છે અને પ્રી-મૅચિંગ **2** માટે વાપરી
શકાય છે.

[નિયમ](/configuration/route/rule/), [નિયમ ઍક્શન](/configuration/route/rule_action/),
[DNS નિયમ](/configuration/dns/rule/) અને [DNS નિયમ ઍક્શન](/configuration/dns/rule_action/) જુઓ.

સ્થાનાંતરણ માટે
[જૂનાં વિશેષ આઉટબાઉન્ડને નિયમ ઍક્શનમાં ખસેડો](/migration/#જૂનાં-ખાસ-આઉટબાઉન્ડ્સને-નિયમ-ઍક્શન્સમાં-સ્થાનાંતરિત-કરો-migrate-legacy-special-outbounds-to-rule-actions),
[જૂનાં ઇનબાઉન્ડ ફીલ્ડ્સને નિયમ ઍક્શનમાં ખસેડો](/migration/#જૂનાં-ઇનબાઉન્ડ-ફીલ્ડ્સને-નિયમ-ઍક્શન્સમાં-સ્થાનાંતરિત-કરો-migrate-legacy-inbound-fields-to-rule-actions) અને
[જૂના DNS રૂટ વિકલ્પોને નિયમ ઍક્શનમાં ખસેડો](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)
જુઓ.

**2**:

Surgeના પ્રી-મૅચિંગ જેવું.

ખાસ કરીને tunની સુસંગતતા સુધારવા માટે નવાં નિયમ ઍક્શન દ્વારા તમે કનેક્શન સ્થપાય એ પહેલાં જ TCP RST (TCP કનેક્શન
માટે) અને ICMP પોર્ટ અનરીચેબલ (UDP પૅકેટ માટે) વડે કનેક્શન નકારી શકો છો.

[નિયમ ઍક્શન](/configuration/route/rule_action/) જુઓ.

**3**:

`gvisor` tun સ્ટૅક સક્ષમ હોય ત્યારે રિક્વેસ્ટ રૂટિંગમાંથી પસાર થઈ જાય તો પણ, જો આઉટબાઉન્ડ કનેક્શન સ્થાપિત કરવામાં
નિષ્ફળતા મળે તો કનેક્શન સ્થાપિત કરવાની જરૂર રહેતી નથી અને જવાબમાં TCP RST મોકલાય છે.

**4**:

DNS રૂટ ઍક્શનમાંના રૂટ વિકલ્પોને હવેથી અપ્રચલિત ગણવામાં આવશે નહીં. [DNS રૂટ ઍક્શન](/configuration/dns/rule_action/)
જુઓ.

ઉપરાંત, હવે રૂટ ઍક્શનમાં `udp_disable_domain_unmapping` અને `udp_connect` પણ કન્ફિગર કરી શકાય છે.
[રૂટ ઍક્શન](/configuration/route/rule_action/) જુઓ.

**5**:

ગ્રાફિકલ ક્લાયન્ટ્સમાં નવા રૂટિંગ નિયમની આઇટમ્સ દ્વારા તમે નેટવર્કના પ્રકાર (WIFI, સેલ્યુલર વગેરે), નેટવર્ક ખર્ચાળ
છે કે નહીં અને લો ડેટા મોડ સક્ષમ છે કે નહીં તેના આધારે મૅચ કરી શકો છો.

[રૂટ નિયમ](/configuration/route/rule/), [DNS રૂટ નિયમ](/configuration/dns/rule/) અને
[હેડલેસ નિયમ](/configuration/rule-set/headless-rule/) જુઓ.

**6**:

Surgeની વ્યૂહરચના જેવી.

નવા વિકલ્પો દ્વારા તમે એકથી વધુ નેટવર્ક ઇન્ટરફેસ વડે કનેક્ટ થઈ શકો છો, કોઈ એક પ્રકારના ઇન્ટરફેસને પ્રાથમિકતા આપી
શકો છો અથવા માત્ર તેનો જ ઉપયોગ કરી શકો છો અને બીજા ઇન્ટરફેસ પર ફૉલબૅક કરવા માટે ટાઇમઆઉટ કન્ફિગર કરી શકો છો.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#network_strategy),
[નિયમ ઍક્શન](/configuration/route/rule_action/#network_strategy) અને
[રૂટ](/configuration/route/#default_network_strategy) જુઓ.

**7**:

[DNS](/configuration/dns/#cache_capacity) જુઓ.

**8**:

[નિયમ ઍક્શન](/configuration/route/rule_action/#override_address) અને
[ગંતવ્યને ઓવરરાઇડ કરતાં ફીલ્ડ્સને રૂટ વિકલ્પોમાં ખસેડો](/migration/#ગંતવ્ય-ઓવરરાઇડ-ફીલ્ડ્સને-રૂટ-વિકલ્પોમાં-સ્થાનાંતરિત-કરો-migrate-destination-override-fields-to-route-options)
જુઓ.

**9**:

નવા WireGuard એન્ડપોઇન્ટમાં ઇનબાઉન્ડ અને આઉટબાઉન્ડ બંનેની ક્ષમતાઓ સંયોજિત છે. જૂનું આઉટબાઉન્ડ sing-box 1.13.0માં
દૂર કરવામાં આવશે.

[એન્ડપોઇન્ટ](/configuration/endpoint/), [WireGuard એન્ડપોઇન્ટ](/configuration/endpoint/wireguard/) અને
[WireGuard આઉટબાઉન્ડ ફીલ્ડ્સને રૂટ વિકલ્પોમાં ખસેડો](/migration/#wireguard-આઉટબાઉન્ડને-એન્ડપોઇન્ટમાં-સ્થાનાંતરિત-કરો-migrate-wireguard-outbound-to-endpoint) જુઓ.

**10**:

WireGuard આઉટબાઉન્ડ અને એન્ડપોઇન્ટ માટે GSO ઉપલબ્ધ હોય ત્યારે આપમેળે સક્ષમ થશે.
[WireGuard આઉટબાઉન્ડ](/configuration/outbound/wireguard/#gso) જુઓ.

TUNમાંથી GSO દૂર કરવામાં આવ્યું છે. [અપ્રચલિત સુવિધાઓ](/deprecated/#tunમાં-gso-વિકલ્પ-gso-option-in-tun) જુઓ.

**11**:

[નિયમ ઍક્શન](/configuration/route/rule_action/#udp_timeout) જુઓ.

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) જુઓ.

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) જુઓ.

**14**:

`up_mbps` અને `down_mbps` સેટ હોય ત્યારે `ignore_client_bandwidth` હવે ક્લાયન્ટ્સને BBR CC વાપરતા અટકાવે છે.

### 1.10.7

* ફિક્સ અને સુધારાઓ

#### 1.11.0-beta.20

* Hysteria2માં `ignore_client_bandwidth`ની વર્તણૂક બદલવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

`up_mbps` અને `down_mbps` સેટ હોય ત્યારે `ignore_client_bandwidth` હવે ક્લાયન્ટ્સને BBR CC વાપરતા અટકાવે છે.

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) જુઓ.

#### 1.11.0-beta.17

* Hysteria2 માટે પોર્ટ હૉપિંગ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) જુઓ.

#### 1.11.0-beta.14

* રૂટમાં સામેલ કરવાના અથવા બાકાત રાખવાના ઍડ્રેસ સેટ ઉમેરવાની સુવિધા ઉમેરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

`auto_redirect` સક્ષમ ન હોય ત્યારે `route[_exclude]_address_set`ને સીધું tun રૂટમાં ઉમેરવામાં આવે છે (આ
`route[_exclude]_address`ની સમકક્ષ છે).

ધ્યાન રાખો કે Androidનું VpnService મોટી સંખ્યામાં રૂટ હૅન્ડલ કરી શકતું ન હોવાથી **આ સુવિધા Android ગ્રાફિકલ
ક્લાયન્ટ પર કામ કરતી નથી** (DeadSystemException). અન્ય તમામ કમાન્ડ લાઇન ક્લાયન્ટ્સ અને Apple પ્લેટફૉર્મ્સ પર તે
બરાબર કામ કરે છે.

[route_address_set](/configuration/inbound/tun/#route_address_set) અને
[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) જુઓ.

#### 1.11.0-beta.12

* `rule-set merge` કમાન્ડ ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.11.0-beta.3

* hysteria2 માટે માસ્કરેડના વધુ વિકલ્પો ઉમેરવામાં આવ્યા **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) જુઓ.

#### 1.11.0-alpha.25

* quic-goને v0.48.2 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.11.0-alpha.22

* UDP ટાઇમઆઉટ માટે રૂટ વિકલ્પ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[નિયમ ઍક્શન](/configuration/route/rule_action/#udp_timeout) જુઓ.

#### 1.11.0-alpha.20

* WireGuard માટે UDP GSO સપોર્ટ ઉમેરવામાં આવ્યો
* GSOને પરિસ્થિતિ પ્રમાણે આપમેળે બદલાતું કરવામાં આવ્યું **1**

**1**:

WireGuard આઉટબાઉન્ડ અને એન્ડપોઇન્ટ માટે GSO ઉપલબ્ધ હોય ત્યારે આપમેળે સક્ષમ થશે.
[WireGuard આઉટબાઉન્ડ](/configuration/outbound/wireguard/#gso) જુઓ.

TUNમાંથી GSO દૂર કરવામાં આવ્યું છે. [અપ્રચલિત સુવિધાઓ](/deprecated/#tunમાં-gso-વિકલ્પ-gso-option-in-tun) જુઓ.

#### 1.11.0-alpha.19

* WireGuard આઉટબાઉન્ડને એન્ડપોઇન્ટમાં અપગ્રેડ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

નવા WireGuard એન્ડપોઇન્ટમાં ઇનબાઉન્ડ અને આઉટબાઉન્ડ બંનેની ક્ષમતાઓ સંયોજિત છે. જૂનું આઉટબાઉન્ડ sing-box 1.13.0માં
દૂર કરવામાં આવશે.

[એન્ડપોઇન્ટ](/configuration/endpoint/), [WireGuard એન્ડપોઇન્ટ](/configuration/endpoint/wireguard/) અને
[WireGuard આઉટબાઉન્ડ ફીલ્ડ્સને રૂટ વિકલ્પોમાં ખસેડો](/migration/#wireguard-આઉટબાઉન્ડને-એન્ડપોઇન્ટમાં-સ્થાનાંતરિત-કરો-migrate-wireguard-outbound-to-endpoint) જુઓ.

### 1.10.2

* અપ્રચલિત સુવિધાઓ વિશે ચેતવણીઓ ઉમેરવામાં આવી
* HTTP/mixed ઇનબાઉન્ડમાં WebSocket કનેક્શન પ્રોક્સી કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.11.0-alpha.18

* ફિક્સ અને સુધારાઓ

#### 1.11.0-alpha.16

* `cache_capacity` DNS વિકલ્પ ઉમેરવામાં આવ્યો **1**
* `override_address` અને `override_port` રૂટ વિકલ્પો ઉમેરવામાં આવ્યા **2**
* ફિક્સ અને સુધારાઓ

**1**:

[DNS](/configuration/dns/#cache_capacity) જુઓ.

**2**:

[નિયમ ઍક્શન](/configuration/route/rule_action/#override_address) અને
[ગંતવ્યને ઓવરરાઇડ કરતાં ફીલ્ડ્સને રૂટ વિકલ્પોમાં ખસેડો](/migration/#ગંતવ્ય-ઓવરરાઇડ-ફીલ્ડ્સને-રૂટ-વિકલ્પોમાં-સ્થાનાંતરિત-કરો-migrate-destination-override-fields-to-route-options)
જુઓ.

#### 1.11.0-alpha.15

* એકથી વધુ નેટવર્ક દ્વારા ડાયલ કરવાની સુવિધામાં સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

નવા વિકલ્પો દ્વારા તમે જરૂરિયાત પ્રમાણે નેટવર્ક વ્યૂહરચના કન્ફિગર કરી શકો છો.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#network_strategy),
[નિયમ ઍક્શન](/configuration/route/rule_action/#network_strategy) અને
[રૂટ](/configuration/route/#default_network_strategy) જુઓ.

#### 1.11.0-alpha.14

* એકથી વધુ નેટવર્ક દ્વારા ડાયલ કરવાની સુવિધા ઉમેરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

Surgeની વ્યૂહરચના જેવી.

નવા વિકલ્પો દ્વારા તમે એકથી વધુ નેટવર્ક ઇન્ટરફેસ વડે કનેક્ટ થઈ શકો છો, કોઈ એક પ્રકારના ઇન્ટરફેસને પ્રાથમિકતા આપી
શકો છો અથવા માત્ર તેનો જ ઉપયોગ કરી શકો છો અને બીજા ઇન્ટરફેસ પર ફૉલબૅક કરવા માટે ટાઇમઆઉટ કન્ફિગર કરી શકો છો.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/#network_strategy),
[નિયમ ઍક્શન](/configuration/route/rule_action/#network_strategy) અને
[રૂટ](/configuration/route/#default_network_strategy) જુઓ.

#### 1.11.0-alpha.13

* ફિક્સ અને સુધારાઓ

#### 1.11.0-alpha.12

* રૂટ વિકલ્પોને રૂટ ઍક્શનમાં ભેળવવામાં આવ્યા **1**
* `network_type`, `network_is_expensive` અને `network_is_constrainted` નિયમ આઇટમ્સ ઉમેરવામાં આવી **2**
* ફિક્સ અને સુધારાઓ

**1**:

DNS રૂટ ઍક્શનમાંના રૂટ વિકલ્પોને હવેથી અપ્રચલિત ગણવામાં આવશે નહીં. [DNS રૂટ ઍક્શન](/configuration/dns/rule_action/)
જુઓ.

ઉપરાંત, હવે રૂટ ઍક્શનમાં `udp_disable_domain_unmapping` અને `udp_connect` પણ કન્ફિગર કરી શકાય છે.
[રૂટ ઍક્શન](/configuration/route/rule_action/) જુઓ.

**2**:

ગ્રાફિકલ ક્લાયન્ટ્સમાં નવા રૂટિંગ નિયમની આઇટમ્સ દ્વારા તમે નેટવર્કના પ્રકાર (WIFI, સેલ્યુલર વગેરે), નેટવર્ક ખર્ચાળ
છે કે નહીં અને લો ડેટા મોડ સક્ષમ છે કે નહીં તેના આધારે મૅચ કરી શકો છો.

[રૂટ નિયમ](/configuration/route/rule/), [DNS રૂટ નિયમ](/configuration/dns/rule/) અને
[હેડલેસ નિયમ](/configuration/rule-set/headless-rule/) જુઓ.

#### 1.11.0-alpha.9

* tunની સુસંગતતામાં સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

`gvisor` tun સ્ટૅક સક્ષમ હોય ત્યારે રિક્વેસ્ટ રૂટિંગમાંથી પસાર થઈ જાય તો પણ, જો આઉટબાઉન્ડ કનેક્શન સ્થાપિત કરવામાં
નિષ્ફળતા મળે તો કનેક્શન સ્થાપિત કરવાની જરૂર રહેતી નથી અને જવાબમાં TCP RST મોકલાય છે.

#### 1.11.0-alpha.7

* નિયમ ઍક્શન રજૂ કરવામાં આવી **1**

**1**:

નવાં નિયમ ઍક્શન જૂનાં ઇનબાઉન્ડ ફીલ્ડ્સ અને વિશેષ આઉટબાઉન્ડ ફીલ્ડ્સનું સ્થાન લે છે અને પ્રી-મૅચિંગ **2** માટે વાપરી
શકાય છે.

[નિયમ](/configuration/route/rule/), [નિયમ ઍક્શન](/configuration/route/rule_action/),
[DNS નિયમ](/configuration/dns/rule/) અને [DNS નિયમ ઍક્શન](/configuration/dns/rule_action/) જુઓ.

સ્થાનાંતરણ માટે
[જૂનાં વિશેષ આઉટબાઉન્ડને નિયમ ઍક્શનમાં ખસેડો](/migration/#જૂનાં-ખાસ-આઉટબાઉન્ડ્સને-નિયમ-ઍક્શન્સમાં-સ્થાનાંતરિત-કરો-migrate-legacy-special-outbounds-to-rule-actions),
[જૂનાં ઇનબાઉન્ડ ફીલ્ડ્સને નિયમ ઍક્શનમાં ખસેડો](/migration/#જૂનાં-ઇનબાઉન્ડ-ફીલ્ડ્સને-નિયમ-ઍક્શન્સમાં-સ્થાનાંતરિત-કરો-migrate-legacy-inbound-fields-to-rule-actions) અને
[જૂના DNS રૂટ વિકલ્પોને નિયમ ઍક્શનમાં ખસેડો](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions)
જુઓ.

**2**:

Surgeના પ્રી-મૅચિંગ જેવું.

ખાસ કરીને tunની સુસંગતતા સુધારવા માટે નવાં નિયમ ઍક્શન દ્વારા તમે કનેક્શન સ્થપાય એ પહેલાં જ TCP RST (TCP કનેક્શન
માટે) અને ICMP પોર્ટ અનરીચેબલ (UDP પૅકેટ માટે) વડે કનેક્શન નકારી શકો છો.

[નિયમ ઍક્શન](/configuration/route/rule_action/) જુઓ.

#### 1.11.0-alpha.6

* quic-goને v0.48.1 પર અપડેટ કરવામાં આવ્યું
* tun માટે ગેટવે યોગ્ય રીતે સેટ કરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.11.0-alpha.2

* અપ્રચલિત સુવિધાઓના ઉપયોગ અંગે ચેતવણીઓ ઉમેરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.11.0-alpha.1

* quic-goને v0.48.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

### 1.10.1

* ફિક્સ અને સુધારાઓ

### 1.10.0

1.9 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* ઑટો-રિડાયરેક્ટ સુવિધા રજૂ કરવામાં આવી **1**
* AdGuard DNS Filter સપોર્ટ ઉમેરવામાં આવ્યો **2**
* TUNનાં ઍડ્રેસ ફીલ્ડ્સ ભેળવવામાં આવ્યાં **3**
* `auto-route` અને `auto-redirect` માટે કસ્ટમ વિકલ્પો ઉમેરવામાં આવ્યા **4**
* go1.18 અને go1.19 માટે સપોર્ટ દૂર કરવામાં આવ્યો **5**
* JSON કન્ફિગરેશનમાં છેલ્લી આઇટમ પછી અલ્પવિરામ મૂકવાનો સપોર્ટ ઉમેરવામાં આવ્યો
* સ્નિફર્સ સુધારવામાં આવ્યા **6**
* નવો `inline` નિયમ-સેટ પ્રકાર ઉમેરવામાં આવ્યો **7**
* Clash API માટે ઍક્સેસ કંટ્રોલ વિકલ્પો ઉમેરવામાં આવ્યા **8**
* `rule_set_ip_cidr_accept_empty` DNS ઍડ્રેસ ફિલ્ટર નિયમ આઇટમ ઉમેરવામાં આવી **9**
* લોકલ નિયમ-સેટ આપમેળે ફરી લોડ કરવાનો સપોર્ટ ઉમેરવામાં આવ્યો
* fsnotify વાપરવાની રીત બદલવામાં આવી **10**
* `rule-set match` કમાન્ડ માટે IP ઍડ્રેસ સપોર્ટ ઉમેરવામાં આવ્યો
* `rule-set decompile` કમાન્ડ ઉમેરવામાં આવ્યો
* `process_path_regex` નિયમ આઇટમ ઉમેરવામાં આવી
* uTLSને v1.6.7 પર અપડેટ કરવામાં આવ્યું **11**
* નિયમ-સેટ દ્વારા મેમરીનો ઉપયોગ વધુ કાર્યક્ષમ બનાવવામાં આવ્યો **12**

**1**:

નવી ઑટો-રિડાયરેક્ટ સુવિધા દ્વારા TUN પ્રોક્સીનું પ્રદર્શન સુધારવા માટે કનેક્શન રિડાયરેક્શન આપમેળે કન્ફિગર કરી શકે
છે.

ઑટો-રિડાયરેક્ટ સક્ષમ હોય ત્યારે નવા રૂટ ઍડ્રેસ સેટ વિકલ્પો દ્વારા તમે આપેલા નિયમ-સેટમાંથી ગંતવ્ય IP CIDR નિયમો
આપમેળે ફાયરવૉલમાં કન્ફિગર કરી શકશો.

વધુ સારું પ્રદર્શન મેળવવા માટે નિર્દિષ્ટ અથવા બાકીનાં ગંતવ્યો sing-boxના રૂટ બાયપાસ કરશે (ઉદાહરણ તરીકે, રાઉટર પર
સીધા ટ્રાફિક માટે હાર્ડવેર ઑફલોડિંગ ચાલુ રાખવા માટે).

[TUN](/configuration/inbound/tun) જુઓ.

**2**:

નવી સુવિધા દ્વારા તમે AdGuard Home વિના sing-boxમાં AdGuard DNS Filterની સૂચિઓ વાપરી શકો છો.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) જુઓ.

**3**:

[સ્થાનાંતરણ](/migration/#tun-ઍડ્રેસ-ફીલ્ડ્સ-વિલીન-કરવામાં-આવ્યાં-છે-tun-address-fields-are-merged) જુઓ.

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index),
[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index),
[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) અને
[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) જુઓ.

**5**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.10.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.20 જરૂરી છે.

**6**:

BitTorrent, DTLS, RDP અને SSH સ્નિફર્સ ઉમેરવામાં આવ્યા છે.

QUIC સ્નિફર હવે Chromiumની રિક્વેસ્ટમાંથી સર્વરનું નામ યોગ્ય રીતે કાઢી શકે છે અને Chromium, Safari, Firefox તથા
quic-go (Chromeનો દેખાવ ધારણ કરતા uquic સહિત) જેવા પ્રચલિત QUIC ક્લાયન્ટ્સને ઓળખી શકે છે.

**7**:

નવા [નિયમ-સેટ](/configuration/rule-set/) પ્રકાર inline (જે હવે ડિફૉલ્ટ પ્રકાર પણ છે) દ્વારા તમે નિયમ-સેટ ફાઇલ
બનાવ્યા વિના સીધા હેડલેસ નિયમો લખી શકો છો.

**8**:

નવા ઍક્સેસ કંટ્રોલ વિકલ્પો દ્વારા તમે Clash ડૅશબોર્ડને તમારા લોકલ નેટવર્ક પર Clash APIનો ઍક્સેસ આપી શકો છો. બધાને
ઍક્સેસ આપવાને બદલે કઈ વેબસાઇટ API ઍક્સેસ કરી શકે તે પણ તમે જાતે નક્કી કરી શકો છો.

[Clash API](/configuration/experimental/clash-api/) જુઓ.

**9**:

[DNS નિયમ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) જુઓ.

**10**:

sing-box હવે fsnotifyનો યોગ્ય રીતે ઉપયોગ કરે છે. લક્ષ્ય ફાઇલ કાઢી નાખવામાં આવે અથવા નામ બદલીને (દા.ત. `mv` વડે) ફરી
બનાવવામાં આવે તો પણ તે ફાઇલ પર નજર રાખવાનું બંધ કરશે નહીં.

આની અસર ફરી લોડ કરવાની સુવિધા ધરાવતા તમામ પાથ વિકલ્પો પર થાય છે, જેમાં `tls.certificate_path`, `tls.key_path`,
`tls.ech.key_path` અને `rule_set.path` સામેલ છે.

**11**:

Chromeની કેટલીક જૂની ફિંગરપ્રિન્ટ દૂર કરવામાં આવી છે. તેમની જગ્યાએ chrome પર ફૉલબૅક થશે.
[utls](/configuration/shared/tls#utls) જુઓ.

**12**:

[સ્રોત ફૉર્મૅટ](/configuration/rule-set/source-format/#version) જુઓ.

### 1.9.7

* ફિક્સ અને સુધારાઓ

#### 1.10.0-beta.11

* uTLSને v1.6.7 પર અપડેટ કરવામાં આવ્યું **1**

**1**:

Chromeની કેટલીક જૂની ફિંગરપ્રિન્ટ દૂર કરવામાં આવી છે. તેમની જગ્યાએ chrome પર ફૉલબૅક થશે.
[utls](/configuration/shared/tls#utls) જુઓ.

#### 1.10.0-beta.10

* `process_path_regex` નિયમ આઇટમ ઉમેરવામાં આવી
* ફિક્સ અને સુધારાઓ

_કદાચ Appleની સુરક્ષા નીતિમાં ફેરફારને કારણે sing-boxનાં macOS માટેનાં સ્ટેન્ડઅલોન વર્ઝન (>=1.9.5/<1.10.0-beta.11)
હવે કોઈ ભૂલ દર્શાવ્યા વિના નિષ્ફળ જાય છે. શરૂ કરવા માટે સિસ્ટમ એક્સટેન્શનને જાતે **Full Disk Access** પરવાનગી આપવી
જરૂરી છે. આવનારાં વર્ઝનમાં અમે વપરાશકર્તાઓને આ વિશે સૂચના આપીશું._

### 1.9.6

* ફિક્સ અને સુધારાઓ

### 1.9.5

* quic-goને v0.47.0 પર અપડેટ કરવામાં આવ્યું
* ડાયરેક્ટ ડાયલર ડોમેન રિઝૉલ્વ ન કરતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* ખાલી DNS કૅશ મળતાં ભૂલ પાછી ન આવવાની સમસ્યા ફિક્સ કરવામાં આવી
* go1.23 સાથે બિલ્ડ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* સ્ટ્રીમ સ્નિફર ફિક્સ કરવામાં આવ્યો
* clash-apiમાં ખોટા રિડાયરેક્ટની સમસ્યા ફિક્સ કરવામાં આવી
* WireGuardની ઇવેન્ટ ચૅનલ લીક થવાની સમસ્યા ફિક્સ કરવામાં આવી
* કૅશ કરેલા કનેક્શનમાં રીડ ડેડલાઇન અમલમાં ન આવવાની સમસ્યા ફિક્સ કરવામાં આવી
* Windowsમાં ડિસ્કનેક્ટ થયેલું ઇન્ટરફેસ ડિફૉલ્ટ તરીકે પસંદ થવાની સમસ્યા ફિક્સ કરવામાં આવી
* Apple પ્લેટફૉર્મના ક્લાયન્ટ્સ માટે બન્ડલ આઇડેન્ટિફાયર અપડેટ કરવામાં આવ્યા **1**

**1**:

[સ્થાનાંતરણ](/migration/#apple-પ્લેટફૉર્મ-ક્લાયન્ટ્સમાં-bundle-identifier-અપડેટ્સ-bundle-identifier-updates-in-apple-platform-clients) જુઓ.

અમે હજી પણ બધી sing-box ઍપ App Store પર પાછી લાવવાનું કામ કરી રહ્યા છીએ. આ કામ એક અઠવાડિયામાં પૂરું થવું જોઈએ (SFI
App Store પર અને બાકીની ઍપ TestFlight પર ઉપલબ્ધ થઈ ચૂકી છે).

#### 1.10.0-beta.8

* ફિક્સ અને સુધારાઓ

_એક ઇન્ટરનેટ વપરાશકર્તાની મદદથી અમે sing-box ઍપ App Store પર પાછી લાવી રહ્યા છીએ. આ કામ એક મહિનામાં પૂરું થવું જોઈએ
(TestFlight પહેલેથી ઉપલબ્ધ છે)._

#### 1.10.0-beta.7

* quic-goને v0.47.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.10.0-beta.6

* RDP સ્નિફર ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) માટે PNA સપોર્ટ ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.10.0-beta.3

* SSH સ્નિફર ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.10.0-beta.2

* go1.23 વડે બિલ્ડ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

### 1.9.4

* quic-goને v0.46.0 પર અપડેટ કરવામાં આવ્યું
* Hysteria2નું BBR કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું
* ડોમેન વ્યૂહરચના પ્રમાણે HTTPS ipv4hint/ipv6hint ફિલ્ટર કરવામાં આવે છે
* Android પર પ્રોસેસ નિયમો વાપરતી વખતે થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* ઍડ્રેસ ફિલ્ટર નિયમો IP સિવાયની ક્વેરી સ્વીકારતા હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* Shadowsocks AEAD મલ્ટિ-યુઝર ઇનબાઉન્ડ માટે UDP સર્વર ફિક્સ કરવામાં આવ્યું
* V2Ray QUIC ટ્રાન્સપોર્ટ માટે ડિફૉલ્ટ નેક્સ્ટ પ્રોટોકોલ ફિક્સ કરવામાં આવ્યા
* પોર્ટ રેન્જના કન્ફિગરેશન વિકલ્પોમાં અંતિમ ડિફૉલ્ટ મૂલ્ય ફિક્સ કરવામાં આવ્યું
* V2Ray ટ્રાન્સપોર્ટ રીસેટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* `domain_suffix` માટે નિયમ-સેટમાં ડુપ્લિકેટ કી બનવાથી થતો પૅનિક ફિક્સ કરવામાં આવ્યો
* સ્નિફિંગ વખતે UDP કનેક્શન લીક થવાની સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

_અમારા Apple ડેવલપર અકાઉન્ટમાં સમસ્યાઓને કારણે Apple પ્લેટફૉર્મ્સ પર sing-box ઍપ હાલ ડાઉનલોડ કે અપડેટ કરી શકાતી
નથી. તમારી કંપની કે સંસ્થા અમને App Store પર પાછા ફરવામાં મદદ કરવા તૈયાર હોય તો
[અમારો સંપર્ક કરો](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-goને v0.46.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.10.0-alpha.25

* AdGuard DNS Filter સપોર્ટ ઉમેરવામાં આવ્યો **1**

**1**:

નવી સુવિધા દ્વારા તમે AdGuard Home વિના sing-boxમાં AdGuard DNS Filterની સૂચિઓ વાપરી શકો છો.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) જુઓ.

#### 1.10.0-alpha.23

* QUIC સ્નિફર માટે Chromium સપોર્ટ ઉમેરવામાં આવ્યો
* QUIC સ્નિફર માટે ક્લાયન્ટનો પ્રકાર ઓળખવાનો સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

QUIC સ્નિફર હવે Chromiumની રિક્વેસ્ટમાંથી સર્વરનું નામ યોગ્ય રીતે કાઢી શકે છે અને Chromium, Safari, Firefox તથા
quic-go (Chromeનો દેખાવ ધારણ કરતા uquic સહિત) જેવા પ્રચલિત QUIC ક્લાયન્ટ્સને ઓળખી શકે છે.

[પ્રોટોકોલ સ્નિફિંગ](/configuration/route/sniff/) અને [રૂટ નિયમ](/configuration/route/rule/#client) જુઓ.

#### 1.10.0-alpha.22

* નિયમ-સેટ દ્વારા મેમરીનો ઉપયોગ વધુ કાર્યક્ષમ બનાવવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[સ્રોત ફૉર્મૅટ](/configuration/rule-set/source-format/#version) જુઓ.

#### 1.10.0-alpha.20

* DTLS સ્નિફર ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.10.0-alpha.19

* `rule-set decompile` કમાન્ડ ઉમેરવામાં આવ્યો
* `rule-set match` કમાન્ડ માટે IP ઍડ્રેસ સપોર્ટ ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.10.0-alpha.18

* નવો `inline` નિયમ-સેટ પ્રકાર ઉમેરવામાં આવ્યો **1**
* લોકલ નિયમ-સેટ આપમેળે ફરી લોડ કરવાનો સપોર્ટ ઉમેરવામાં આવ્યો
* fsnotify વાપરવાની રીત બદલવામાં આવી **2**
* ફિક્સ અને સુધારાઓ

**1**:

નવા [નિયમ-સેટ](/configuration/rule-set/) પ્રકાર inline (જે હવે ડિફૉલ્ટ પ્રકાર પણ છે) દ્વારા તમે નિયમ-સેટ ફાઇલ
બનાવ્યા વિના સીધા હેડલેસ નિયમો લખી શકો છો.

**2**:

sing-box હવે fsnotifyનો યોગ્ય રીતે ઉપયોગ કરે છે. લક્ષ્ય ફાઇલ કાઢી નાખવામાં આવે અથવા નામ બદલીને (દા.ત. `mv` વડે) ફરી
બનાવવામાં આવે તો પણ તે ફાઇલ પર નજર રાખવાનું બંધ કરશે નહીં.

આની અસર ફરી લોડ કરવાની સુવિધા ધરાવતા તમામ પાથ વિકલ્પો પર થાય છે, જેમાં `tls.certificate_path`, `tls.key_path`,
`tls.ech.key_path` અને `rule_set.path` સામેલ છે.

#### 1.10.0-alpha.17

* કેટલાક અસ્તવ્યસ્ત ફેરફારો **1**
* `rule_set_ipcidr_match_source` નિયમ આઇટમ્સનું નામ બદલવામાં આવ્યું **2**
* `rule_set_ip_cidr_accept_empty` DNS ઍડ્રેસ ફિલ્ટર નિયમ આઇટમ ઉમેરવામાં આવી **3**
* quic-goને v0.45.1 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

કદાચ અમુક સુવિધાઓ કામ ન કરે. આ વર્ઝનમાં કોઈ સમસ્યા જણાય તો અમને જરૂરથી જાણ કરો.

**2**:

`rule_set_ipcidr_match_source` રૂટ અને DNS નિયમ આઇટમ્સનું નામ બદલીને `rule_set_ip_cidr_match_source` કરવામાં આવ્યું
છે. જૂનું નામ sing-box 1.11.0માં દૂર કરવામાં આવશે.

**3**:

[DNS નિયમ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) જુઓ.

#### 1.10.0-alpha.16

* `auto-route` અને `auto-redirect` માટે કસ્ટમ વિકલ્પો ઉમેરવામાં આવ્યા **1**
* ફિક્સ અને સુધારાઓ

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index),
[iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index),
[auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) અને
[auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) જુઓ.

#### 1.10.0-alpha.13

* TUNનાં ઍડ્રેસ ફીલ્ડ્સ ભેળવવામાં આવ્યાં **1**
* ઑટો-રિડાયરેક્ટ માટે રૂટ ઍડ્રેસ સેટ સપોર્ટ ઉમેરવામાં આવ્યો **2**

**1**:

[સ્થાનાંતરણ](/migration/#tun-ઍડ્રેસ-ફીલ્ડ્સ-વિલીન-કરવામાં-આવ્યાં-છે-tun-address-fields-are-merged) જુઓ.

**2**:

નવી સુવિધા દ્વારા તમે નિર્દિષ્ટ નિયમ-સેટમાંના ગંતવ્ય IP CIDR નિયમો આપમેળે ફાયરવૉલમાં કન્ફિગર કરી શકશો.

વધુ સારું પ્રદર્શન મેળવવા માટે નિર્દિષ્ટ અથવા બાકીનાં ગંતવ્યો sing-boxના રૂટ બાયપાસ કરશે (ઉદાહરણ તરીકે, રાઉટર પર
સીધા ટ્રાફિક માટે હાર્ડવેર ઑફલોડિંગ ચાલુ રાખવા માટે).

[route_address_set](/configuration/inbound/tun/#route_address_set) અને
[route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) જુઓ.

#### 1.10.0-alpha.12

* ઑટો-રિડાયરેક્ટ nftablesની ફોરવર્ડ ચેઇન યોગ્ય રીતે કન્ફિગર ન કરતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

### 1.9.3

* ફિક્સ અને સુધારાઓ

#### 1.10.0-alpha.10

* ફિક્સ અને સુધારાઓ

### 1.9.2

* ફિક્સ અને સુધારાઓ

#### 1.10.0-alpha.8

* go1.18 અને go1.19 માટે સપોર્ટ દૂર કરવામાં આવ્યો **1**
* quic-goને v0.45.0 પર અપડેટ કરવામાં આવ્યું
* Hysteria2નું BBR કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

જાળવણીની મુશ્કેલીઓને કારણે, sing-box 1.10.0 કમ્પાઇલ કરવા માટે ઓછામાં ઓછું Go 1.20 જરૂરી છે.

### 1.9.1

* ફિક્સ અને સુધારાઓ

#### 1.10.0-alpha.7

* ફિક્સ અને સુધારાઓ

#### 1.10.0-alpha.5

* ઑટો-રિડાયરેક્ટમાં સુધારો કરવામાં આવ્યો **1**

**1**:

nftables સપોર્ટ અને DNS હાઇજૅકિંગ ઉમેરવામાં આવ્યાં છે.

`auto_route` અને `auto_redirect` ધરાવતાં Tun ઇનબાઉન્ડ હવે રાઉટર પર **કોઈ હસ્તક્ષેપ વિના** અપેક્ષા પ્રમાણે કામ કરે
છે.

#### 1.10.0-alpha.4

* ઑટો-રિડાયરેક્ટ ફિક્સ કરવામાં આવ્યું **1**
* Linux પર ઑટો-રૂટમાં સુધારો કરવામાં આવ્યો **2**

**1**:

`auto_route` અને `auto_redirect` ધરાવતાં Tun ઇનબાઉન્ડ હવે રાઉટર પર અપેક્ષા પ્રમાણે કામ કરે છે.

**2**:

`auto_route` અને `strict_route` ધરાવતાં Tun ઇનબાઉન્ડ હવે રાઉટર અને સર્વર પર અપેક્ષા પ્રમાણે કામ કરે છે, પરંતુ
[exclude_interface](/configuration/inbound/tun/#exclude_interface) વાપરવાની રીત બદલવી જરૂરી છે.

#### 1.10.0-alpha.2

* ઑટો-રિડાયરેક્ટને Tunમાં ખસેડવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

Linux સપોર્ટ ઉમેરવામાં આવ્યો છે.

[Tun](/configuration/inbound/tun/#auto_redirect) જુઓ.

#### 1.10.0-alpha.1

* JSON કન્ફિગરેશનમાં છેલ્લી આઇટમ પછી અલ્પવિરામ મૂકવાનો સપોર્ટ ઉમેરવામાં આવ્યો
* Android માટે સરળ ઑટો-રિડાયરેક્ટ સુવિધા ઉમેરવામાં આવી **1**
* BitTorrent સ્નિફર ઉમેરવામાં આવ્યો **2**

**1**:

આ સુવિધા વડે તમે sing-box Android ક્લાયન્ટમાં રિડાયરેક્ટ ઇનબાઉન્ડ વાપરી શકો છો. તે su વડે IPv4 TCP રિડાયરેક્શન
આપમેળે કન્ફિગર કરે છે.

સિસ્ટમની HTTP પ્રોક્સી કરતાં રિડાયરેક્ટથી વધુ અસરકારક રીતે પાવર બચાવી શકાય એવું માનતા કેટલાક OCD દર્દીઓનાં લક્ષણો
આનાથી હળવાં થઈ શકે છે.

[રિડાયરેક્ટ](/configuration/inbound/redirect/) જુઓ.

**2**:

[પ્રોટોકોલ સ્નિફિંગ](/configuration/route/sniff/) જુઓ.

### 1.9.0

* ફિક્સ અને સુધારાઓ

1.8 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* `domain_suffix`ની વર્તણૂક બદલવામાં આવી **1**
* Windows પર `process_path`નું ફૉર્મૅટ અપડેટ કરવામાં આવ્યું **2**
* ઍડ્રેસ ફિલ્ટર માટે DNS નિયમ આઇટમ્સ ઉમેરવામાં આવી **3**
* `client-subnet` DNS વિકલ્પો માટે સપોર્ટ ઉમેરવામાં આવ્યો **4**
* નકારેલા DNS રિસ્પૉન્સ કૅશ કરવાનો સપોર્ટ ઉમેરવામાં આવ્યો **5**
* પ્લેટફૉર્મની HTTP પ્રોક્સી માટે `bypass_domain` અને `search_domain` વિકલ્પો ઉમેરવામાં આવ્યા **6**
* DNS નિયમોમાં `rule_set_ipcidr_match_source` આઇટમ ખૂટતી હોવાની સમસ્યા ફિક્સ કરવામાં આવી **7**
* Windowsની પાવર ઇવેન્ટ હૅન્ડલ કરવાની સુવિધા ઉમેરવામાં આવી
* `dns.independent_cache` અક્ષમ હોય તો fake-ip DNS ટ્રાન્સપોર્ટ માટે કૅશ હંમેશાં અક્ષમ રહે છે
* DNS રિસ્પૉન્સ ટૂંકાવવાની રીતમાં સુધારો કરવામાં આવ્યો
* Hysteria પ્રોટોકોલ અપડેટ કરવામાં આવ્યો
* quic-goને v0.43.1 પર અપડેટ કરવામાં આવ્યું
* gVisorને 20240422.0 પર અપડેટ કરવામાં આવ્યું
* TunnelVision હુમલાની અસર ઓછી કરવા પગલાં લેવામાં આવ્યાં **8**

**1**:

[સ્થાનાંતરણ](/migration/#domain_suffix-વર્તણૂક-અપડેટ-domain_suffix-behavior-update) જુઓ.

**2**:

[સ્થાનાંતરણ](/migration/#windows-પર-process_path-ફૉર્મેટ-અપડેટ-process_path-format-update-on-windows) જુઓ.

**3**:

નવી DNS સુવિધા દ્વારા તમે **DNS લીક** વડે ચીનની વેબસાઇટને વધુ ચોકસાઈથી બાયપાસ કરી શકો છો. આ પદ્ધતિ વાપરતી વખતે
સાદું લોકલ DNS વાપરશો નહીં.

[જૂનાં ઍડ્રેસ ફિલ્ટર ફીલ્ડ્સ](/configuration/dns/rule#લેગસી-ઍડ્રેસ-ફિલ્ટર-ફીલ્ડ-legacy-address-filter-fields) જુઓ.

[ક્લાયન્ટનું ઉદાહરણ](/manual/proxy/client#ચીની-વપરાશકર્તાઓ-માટે-ટ્રૅફિક-બાયપાસ-ઉપયોગ-traffic-bypass-usage-for-chinese-users) અપડેટ કરવામાં આવ્યું.

**4**:

[DNS](/configuration/dns), [DNS સર્વર](/configuration/dns/server) અને [DNS નિયમો](/configuration/dns/rule) જુઓ.

આ સુવિધાથી `alpha.1`માં જણાવેલી પરિસ્થિતિમાં DNS રિક્વેસ્ટ હવે લીક થતી નથી, તેથી
[ક્લાયન્ટનું ઉદાહરણ](/manual/proxy/client#ચીની-વપરાશકર્તાઓ-માટે-ટ્રૅફિક-બાયપાસ-ઉપયોગ-traffic-bypass-usage-for-chinese-users) અપડેટ કરવામાં આવ્યું છે.

**5**:

નવી સુવિધા દ્વારા તમે [જૂનાં ઍડ્રેસ ફિલ્ટર ફીલ્ડ્સ](/configuration/dns/rule/#લેગસી-ઍડ્રેસ-ફિલ્ટર-ફીલ્ડ-legacy-address-filter-fields)ની
તપાસનાં પરિણામો તેમની મુદત પૂરી થાય ત્યાં સુધી કૅશ કરી શકો છો.

**6**:

[TUN](/configuration/inbound/tun) ઇનબાઉન્ડ જુઓ.

**7**:

[DNS નિયમ](/configuration/dns/rule/) જુઓ.

**8**:

[TunnelVision](/manual/misc/tunnelvision) જુઓ.

#### 1.9.0-rc.22

* ફિક્સ અને સુધારાઓ

#### 1.9.0-rc.20

* Linuxના ઑટો-રૂટમાં `*_route_address`ને પ્રાથમિકતા આપવામાં આવી
* Darwinના ઑટો-રૂટમાં `*_route_address` ફિક્સ કરવામાં આવ્યું

#### 1.8.14

* Hysteria2માં થતો પૅનિક ફિક્સ કરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.9.0-rc.18

* EDNS0 ક્લાયન્ટ સબનેટ વિકલ્પોમાં કસ્ટમ પ્રીફિક્સ સપોર્ટ ઉમેરવામાં આવ્યો
* Hysteria2માં થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* `store_rdrc` દૂષિત થવાની સમસ્યા ફિક્સ કરવામાં આવી
* quic-goને v0.43.1 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.9.0-rc.16

* TunnelVision હુમલાની અસર ઓછી કરવા પગલાં લેવામાં આવ્યાં **1**
* ફિક્સ અને સુધારાઓ

**1**:

[TunnelVision](/manual/misc/tunnelvision) જુઓ.

#### 1.9.0-rc.15

* ફિક્સ અને સુધારાઓ

#### 1.8.13

* fake-ip મૅપિંગ ફિક્સ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.9.0-rc.14

* ફિક્સ અને સુધારાઓ

#### 1.9.0-rc.13

* Hysteria પ્રોટોકોલ અપડેટ કરવામાં આવ્યો
* quic-goને v0.43.0 પર અપડેટ કરવામાં આવ્યું
* gVisorને 20240422.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.8.12

* હવે અમારી સત્તાવાર APT અને DNF રિપોઝિટરી ઉપલબ્ધ છે **1**
* QUIC પ્રોટોકોલ માટે પૅકેટ MTU ફિક્સ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

સ્ટેબલ અને બીટા વર્ઝન સહિત, <https://sing-box.sagernet.org/installation/package-manager/> જુઓ

#### 1.9.0-rc.11

* ફિક્સ અને સુધારાઓ

#### 1.8.11

* ફિક્સ અને સુધારાઓ

#### 1.8.10

* ફિક્સ અને સુધારાઓ

#### 1.9.0-beta.17

* `quic-go`ને v0.42.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.9.0-beta.16

* ફિક્સ અને સુધારાઓ

_Appleએ અમારું TestFlight વિતરણ હંગામી ધોરણે અટકાવ્યું છે (કદાચ બીટા વર્ઝન વધુ હોવાથી). તમે હમણાં પરીક્ષણમાં જોડાઈ
શકતા નથી કે sing-box બીટા ઍપ ઇન્સ્ટૉલ અથવા અપડેટ કરી શકતા નથી. પ્રક્રિયા પૂરી થાય ત્યાં સુધી ધીરજ રાખો._

#### 1.9.0-beta.14

* gVisorને 20240212.0-65-g71212d503 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.8.9

* ફિક્સ અને સુધારાઓ

#### 1.8.8

* ફિક્સ અને સુધારાઓ

#### 1.9.0-beta.7

* ફિક્સ અને સુધારાઓ

#### 1.9.0-beta.6

* ઍડ્રેસ ફિલ્ટર DNS નિયમ આઇટમ્સ ફિક્સ કરવામાં આવી **1**
* DNS આઉટબાઉન્ડ જવાબમાં ખોટો ડેટા મોકલતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

**1**:

અમુક સંજોગોમાં ઍડ્રેસ ફિલ્ટર DNS નિયમ ખોટી રીતે નકારાતો હોવાની સમસ્યા ફિક્સ કરવામાં આવી છે. જો તમે પરિણામો સાચવવા
માટે `store_rdrc` સક્ષમ કર્યું હોય તો કૅશ ફાઇલ સાફ કરવાનું વિચારો.

#### 1.8.7

* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.15

* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.14

* DNS રિસ્પૉન્સ ટૂંકાવવાની રીતમાં સુધારો કરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.13

* ફિક્સ અને સુધારાઓ

#### 1.8.6

* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.12

* Windowsની પાવર ઇવેન્ટ હૅન્ડલ કરવાની સુવિધા ઉમેરવામાં આવી
* `dns.independent_cache` અક્ષમ હોય તો fake-ip DNS ટ્રાન્સપોર્ટ માટે કૅશ હંમેશાં અક્ષમ રહે છે
* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.11

* DNS નિયમોમાં `rule_set_ipcidr_match_source` આઇટમ ખૂટતી હોવાની સમસ્યા ફિક્સ કરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

[DNS નિયમ](/configuration/dns/rule/) જુઓ.

#### 1.9.0-alpha.10

* પ્લેટફૉર્મની HTTP પ્રોક્સી માટે `bypass_domain` અને `search_domain` વિકલ્પો ઉમેરવામાં આવ્યા **1**
* ફિક્સ અને સુધારાઓ

**1**:

[TUN](/configuration/inbound/tun) ઇનબાઉન્ડ જુઓ.

#### 1.9.0-alpha.8

* નકારેલા DNS રિસ્પૉન્સ કૅશ કરવાનો સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

નવી સુવિધા દ્વારા તમે [જૂનાં ઍડ્રેસ ફિલ્ટર ફીલ્ડ્સ](/configuration/dns/rule/#લેગસી-ઍડ્રેસ-ફિલ્ટર-ફીલ્ડ-legacy-address-filter-fields)ની
તપાસનાં પરિણામો તેમની મુદત પૂરી થાય ત્યાં સુધી કૅશ કરી શકો છો.

#### 1.9.0-alpha.7

* gVisorને 20240206.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.6

* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.3

* `quic-go`ને v0.41.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.9.0-alpha.2

* `client-subnet` DNS વિકલ્પો માટે સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[DNS](/configuration/dns), [DNS સર્વર](/configuration/dns/server) અને [DNS નિયમો](/configuration/dns/rule) જુઓ.

આ સુવિધાથી `alpha.1`માં જણાવેલી પરિસ્થિતિમાં DNS રિક્વેસ્ટ હવે લીક થતી નથી, તેથી
[ક્લાયન્ટનું ઉદાહરણ](/manual/proxy/client#ચીની-વપરાશકર્તાઓ-માટે-ટ્રૅફિક-બાયપાસ-ઉપયોગ-traffic-bypass-usage-for-chinese-users) અપડેટ કરવામાં આવ્યું છે.

#### 1.9.0-alpha.1

* `domain_suffix`ની વર્તણૂક બદલવામાં આવી **1**
* Windows પર `process_path`નું ફૉર્મૅટ અપડેટ કરવામાં આવ્યું **2**
* ઍડ્રેસ ફિલ્ટર માટે DNS નિયમ આઇટમ્સ ઉમેરવામાં આવી **3**

**1**:

[સ્થાનાંતરણ](/migration/#domain_suffix-વર્તણૂક-અપડેટ-domain_suffix-behavior-update) જુઓ.

**2**:

[સ્થાનાંતરણ](/migration/#windows-પર-process_path-ફૉર્મેટ-અપડેટ-process_path-format-update-on-windows) જુઓ.

**3**:

નવી DNS સુવિધા દ્વારા તમે **DNS લીક** વડે ચીનની વેબસાઇટને વધુ ચોકસાઈથી બાયપાસ કરી શકો છો. આ પદ્ધતિ વાપરતી વખતે
સાદું લોકલ DNS વાપરશો નહીં.

[જૂનાં ઍડ્રેસ ફિલ્ટર ફીલ્ડ્સ](/configuration/dns/rule#લેગસી-ઍડ્રેસ-ફિલ્ટર-ફીલ્ડ-legacy-address-filter-fields) જુઓ.

[ક્લાયન્ટનું ઉદાહરણ](/manual/proxy/client#ચીની-વપરાશકર્તાઓ-માટે-ટ્રૅફિક-બાયપાસ-ઉપયોગ-traffic-bypass-usage-for-chinese-users) અપડેટ કરવામાં આવ્યું.

#### 1.8.5

* ફિક્સ અને સુધારાઓ

#### 1.8.4

* ફિક્સ અને સુધારાઓ

#### 1.8.2

* ફિક્સ અને સુધારાઓ

#### 1.8.1

* ફિક્સ અને સુધારાઓ

### 1.8.0

* ફિક્સ અને સુધારાઓ

1.7 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* કૅશ ફાઇલને Clash APIમાંથી અલગ વિકલ્પોમાં ખસેડવામાં આવી **1**
* [નિયમ-સેટ](/configuration/rule-set/) રજૂ કરવામાં આવ્યો **2**
* `sing-box geoip`, `sing-box geosite` અને `sing-box rule-set` કમાન્ડ ઉમેરવામાં આવ્યા **3**
* એક લૉજિકલ નિયમની અંદર બીજા લૉજિકલ નિયમો રાખવાની સુવિધા ઉમેરવામાં આવી **4**
* `source_ip_is_private` અને `ip_is_private` નિયમોને સ્વતંત્ર બનાવવામાં આવ્યા **5**
* JSON ડિકોડ કરતી વખતે આવતા ભૂલ સંદેશમાં સંદર્ભ ઉમેરવામાં આવ્યો **6**
* આંતરિક fake-ip ક્વેરી નકારવામાં આવે છે **7**
* TUN અને WireGuard સિસ્ટમ ઇન્ટરફેસ માટે GSO સપોર્ટ ઉમેરવામાં આવ્યો **8**
* URLTest આઉટબાઉન્ડ માટે `idle_timeout` ઉમેરવામાં આવ્યું **9**
* લૂપબૅક ઓળખવાની સરળ સુવિધા ઉમેરવામાં આવી
* નિષ્ક્રિય કનેક્શનમાં મેમરીનો ઉપયોગ વધુ કાર્યક્ષમ બનાવવામાં આવ્યો
* uTLSને 1.5.4 પર અપડેટ કરવામાં આવ્યું **10**
* ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી **11**

**1**:

[કૅશ ફાઇલ](/configuration/experimental/cache-file/) અને
[સ્થાનાંતરણ](/migration/#clash-apiમાંથી-કૅશ-ફાઇલને-સ્વતંત્ર-વિકલ્પોમાં-સ્થાનાંતરિત-કરો-migrate-cache-file-from-clash-api-to-independent-options) જુઓ.

**2**:

નિયમ-સેટ એ નિયમોનો સ્વતંત્ર સંગ્રહ છે. વધુ સારું પ્રદર્શન મેળવવા માટે તેને બાઇનરીમાં કમ્પાઇલ કરી શકાય છે. જૂના
GeoIP અને Geosite સંસાધનોની સરખામણીમાં તેમાં વધુ પ્રકારના નિયમો સમાવી શકાય છે. તે વધુ ઝડપથી લોડ થાય છે, ઓછી મેમરી
વાપરે છે અને આપમેળે અપડેટ થઈ શકે છે.

[રૂટ#rule_set](/configuration/route/#rule_set), [રૂટ નિયમ](/configuration/route/rule/),
[DNS નિયમ](/configuration/dns/rule/), [નિયમ-સેટ](/configuration/rule-set/),
[સ્રોત ફૉર્મૅટ](/configuration/rule-set/source-format/) અને [હેડલેસ નિયમ](/configuration/rule-set/headless-rule/)
જુઓ.

GEO સંસાધનોના સ્થાનાંતરણ માટે [GeoIPને નિયમ-સેટમાં ખસેડો](/migration/#geoipને-નિયમ-સેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-geoip-to-rule-sets) અને
[Geositeને નિયમ-સેટમાં ખસેડો](/migration/#geositeને-નિયમ-સેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-geosite-to-rule-sets) જુઓ.

**3**:

નવા કમાન્ડ GeoIP, Geosite અને નિયમ-સેટનાં સંસાધનોનું સંચાલન કરે છે અને GEO સંસાધનોને નિયમ-સેટમાં ખસેડવામાં તમારી
મદદ કરે છે.

**4**:

રૂટ નિયમો, DNS નિયમો અને નવા હેડલેસ નિયમમાં હવે લૉજિકલ નિયમોની અંદર બીજા લૉજિકલ નિયમો મૂકી શકાય છે.

**5**:

GeoIPમાં `private` નામનો દેશ ક્યારેય અસ્તિત્વમાં નહોતો. વાસ્તવમાં તેનો અમલ V2Rayની અંદર કરવામાં આવ્યો હતો. GeoIP
અપ્રચલિત થતાં અમે આ નિયમને સ્વતંત્ર બનાવ્યો છે. [સ્થાનાંતરણ](/migration/#geoipને-નિયમ-સેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-geoip-to-rule-sets) જુઓ.

**6**:

JSON પાર્સ કરતી વખતે આવતી ભૂલમાં હવે હાલનો કી પાથ પણ સામેલ હશે. આ માત્ર Go 1.21+ વડે કમ્પાઇલ કર્યું હોય ત્યારે જ
લાગુ પડે છે.

**7**:

હવે બધી આંતરિક DNS ક્વેરી એવા DNS નિયમો છોડી દે છે જેમાં `server`નો પ્રકાર `fakeip` હોય. હવે ડિફૉલ્ટ DNS સર્વર પણ
`fakeip` હોઈ શકતું નથી.

આ ફેરફારનો હેતુ ખોટી રીતે થતો ઉપયોગ અટકાવવાનો છે. સામાન્ય રીતે તમારે કંઈ કરવાની જરૂર નથી.

**8**:

[TUN](/configuration/inbound/tun/) ઇનબાઉન્ડ અને [WireGuard](/configuration/outbound/wireguard/) આઉટબાઉન્ડ જુઓ.

**9**:

URLTest ચોક્કસ સમય સુધી નિષ્ક્રિય રહે ત્યારે વિલંબ માપતું નિર્ધારિત પરીક્ષણ થોભાવવામાં આવશે.

**10**:

કેટલીક નવી [ફિંગરપ્રિન્ટ](/configuration/shared/tls#utls) ઉમેરવામાં આવી છે. ઉપરાંત, આ રિલીઝથી uTLS માટે ઓછામાં ઓછું
Go 1.20 જરૂરી છે.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` અને `wireguard-go`ને નવીનતમ વર્ઝન પર, `quic-go`ને `0.40.1` પર અને
`gvisor`ને `20231204.0` પર અપડેટ કરવામાં આવ્યાં

#### 1.8.0-rc.11

* ફિક્સ અને સુધારાઓ

#### 1.7.8

* ફિક્સ અને સુધારાઓ

#### 1.8.0-rc.10

* ફિક્સ અને સુધારાઓ

#### 1.7.7

* V2Ray ટ્રાન્સપોર્ટમાં `path`ની ચકાસણીની રીત ફિક્સ કરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

[V2Ray ટ્રાન્સપોર્ટ](/configuration/shared/v2ray-transport/) જુઓ.

#### 1.8.0-rc.7

* ફિક્સ અને સુધારાઓ

#### 1.8.0-rc.3

* V2Ray ટ્રાન્સપોર્ટમાં `path`ની ચકાસણીની રીત ફિક્સ કરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

[V2Ray ટ્રાન્સપોર્ટ](/configuration/shared/v2ray-transport/) જુઓ.

#### 1.7.6

* ફિક્સ અને સુધારાઓ

#### 1.8.0-rc.1

* ફિક્સ અને સુધારાઓ

#### 1.8.0-beta.9

* લૂપબૅક ઓળખવાની સરળ સુવિધા ઉમેરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.7.5

* ફિક્સ અને સુધારાઓ

#### 1.8.0-alpha.17

* TUN અને WireGuard સિસ્ટમ ઇન્ટરફેસ માટે GSO સપોર્ટ ઉમેરવામાં આવ્યો **1**
* uTLSને 1.5.4 પર અપડેટ કરવામાં આવ્યું **2**
* ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી **3**
* ફિક્સ અને સુધારાઓ

**1**:

[TUN](/configuration/inbound/tun/) ઇનબાઉન્ડ અને [WireGuard](/configuration/outbound/wireguard/) આઉટબાઉન્ડ જુઓ.

**2**:

કેટલીક નવી [ફિંગરપ્રિન્ટ](/configuration/shared/tls#utls) ઉમેરવામાં આવી છે. ઉપરાંત, આ રિલીઝથી uTLS માટે ઓછામાં ઓછું
Go 1.20 જરૂરી છે.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` અને `wireguard-go`ને નવીનતમ વર્ઝન પર અને `gvisor`ને `20231204.0` પર
અપડેટ કરવામાં આવ્યાં

આનાથી કંઈક બગડી શકે છે, શુભેચ્છાઓ!

#### 1.7.4

* ફિક્સ અને સુધારાઓ

_લાંબા સમયથી રાહ જોવી પડી હોવાથી આ વર્ઝન માટે હવે Apple App Storeની મંજૂરીની રાહ જોવામાં આવતી નથી. તેથી Apple
પ્લેટફૉર્મ્સ પર અપડેટ મોડું આવશે._

#### 1.8.0-alpha.16

* ફિક્સ અને સુધારાઓ

#### 1.8.0-alpha.15

* કેટલાક અસ્તવ્યસ્ત ફેરફારો **1**
* ફિક્સ અને સુધારાઓ

**1**:

નિષ્ક્રિય કનેક્શનમાં મેમરીનો ઉપયોગ વધુ કાર્યક્ષમ બનાવવા માટે કરેલો આ ફેરફાર નીચેના પ્રોટોકોલ પર લાગુ પડી શકે છે :

| પ્રોટોકોલ | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP પ્રોક્સી સર્વર | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| મલ્ટિપ્લેક્સ | ✗ | ✓ |
| સાદું TLS (વધારાના સબ-પ્રોટોકોલ વિનાનું Trojan/VLESS) | ✓ | /                |
| અન્ય પ્રોટોકોલ | ✗ | ✗ |

સાથે જ, હાલની કોઈ પણ સુવિધા કામ કરતી બંધ થઈ શકે છે. આ વર્ઝનમાં કોઈ સમસ્યા જણાય તો અમને જરૂરથી જાણ કરો.

#### 1.8.0-alpha.13

* ફિક્સ અને સુધારાઓ

#### 1.8.0-alpha.10

* URLTest આઉટબાઉન્ડ માટે `idle_timeout` ઉમેરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

URLTest ચોક્કસ સમય સુધી નિષ્ક્રિય રહે ત્યારે વિલંબ માપતું નિર્ધારિત પરીક્ષણ થોભાવવામાં આવશે.

#### 1.7.2

* ફિક્સ અને સુધારાઓ

#### 1.8.0-alpha.8

* JSON ડિકોડ કરતી વખતે આવતા ભૂલ સંદેશમાં સંદર્ભ ઉમેરવામાં આવ્યો **1**
* આંતરિક fake-ip ક્વેરી નકારવામાં આવે છે **2**
* ફિક્સ અને સુધારાઓ

**1**:

JSON પાર્સ કરતી વખતે આવતી ભૂલમાં હવે હાલનો કી પાથ પણ સામેલ હશે. આ માત્ર Go 1.21+ વડે કમ્પાઇલ કર્યું હોય ત્યારે જ
લાગુ પડે છે.

**2**:

હવે બધી આંતરિક DNS ક્વેરી એવા DNS નિયમો છોડી દે છે જેમાં `server`નો પ્રકાર `fakeip` હોય. હવે ડિફૉલ્ટ DNS સર્વર પણ
`fakeip` હોઈ શકતું નથી.

આ ફેરફારનો હેતુ ખોટી રીતે થતો ઉપયોગ અટકાવવાનો છે. સામાન્ય રીતે તમારે કંઈ કરવાની જરૂર નથી.

#### 1.8.0-alpha.7

* ફિક્સ અને સુધારાઓ

#### 1.7.1

* ફિક્સ અને સુધારાઓ

#### 1.8.0-alpha.6

* નિયમ-સેટ મૅચિંગનું લૉજિક ફિક્સ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

હવે `rule_set` નિયમ આઇટમમાંના નિયમો પર સંપૂર્ણપણે AND લૉજિક લાગુ થવાને બદલે તેમને તાર્કિક રીતે નિયમ-સેટ વાપરતા
નિયમમાં ભળેલા ગણી શકાય છે.

#### 1.8.0-alpha.5

* નિયમ-સેટ સમાંતર રીતે શરૂ કરવામાં આવે છે
* `source_ip_is_private` અને `ip_is_private` નિયમોને સ્વતંત્ર બનાવવામાં આવ્યા **1**

**1**:

GeoIPમાં `private` નામનો દેશ ક્યારેય અસ્તિત્વમાં નહોતો. વાસ્તવમાં તેનો અમલ V2Rayની અંદર કરવામાં આવ્યો હતો. GeoIP
અપ્રચલિત થતાં અમે આ નિયમને સ્વતંત્ર બનાવ્યો છે. [સ્થાનાંતરણ](/migration/#geoipને-નિયમ-સેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-geoip-to-rule-sets) જુઓ.

#### 1.8.0-alpha.1

* કૅશ ફાઇલને Clash APIમાંથી અલગ વિકલ્પોમાં ખસેડવામાં આવી **1**
* [નિયમ-સેટ](/configuration/rule-set/) રજૂ કરવામાં આવ્યો **2**
* `sing-box geoip`, `sing-box geosite` અને `sing-box rule-set` કમાન્ડ ઉમેરવામાં આવ્યા **3**
* એક લૉજિકલ નિયમની અંદર બીજા લૉજિકલ નિયમો રાખવાની સુવિધા ઉમેરવામાં આવી **4**

**1**:

[કૅશ ફાઇલ](/configuration/experimental/cache-file/) અને
[સ્થાનાંતરણ](/migration/#clash-apiમાંથી-કૅશ-ફાઇલને-સ્વતંત્ર-વિકલ્પોમાં-સ્થાનાંતરિત-કરો-migrate-cache-file-from-clash-api-to-independent-options) જુઓ.

**2**:

નિયમ-સેટ એ નિયમોનો સ્વતંત્ર સંગ્રહ છે. વધુ સારું પ્રદર્શન મેળવવા માટે તેને બાઇનરીમાં કમ્પાઇલ કરી શકાય છે. જૂના
GeoIP અને Geosite સંસાધનોની સરખામણીમાં તેમાં વધુ પ્રકારના નિયમો સમાવી શકાય છે. તે વધુ ઝડપથી લોડ થાય છે, ઓછી મેમરી
વાપરે છે અને આપમેળે અપડેટ થઈ શકે છે.

[રૂટ#rule_set](/configuration/route/#rule_set), [રૂટ નિયમ](/configuration/route/rule/),
[DNS નિયમ](/configuration/dns/rule/), [નિયમ-સેટ](/configuration/rule-set/),
[સ્રોત ફૉર્મૅટ](/configuration/rule-set/source-format/) અને [હેડલેસ નિયમ](/configuration/rule-set/headless-rule/)
જુઓ.

GEO સંસાધનોના સ્થાનાંતરણ માટે [GeoIPને નિયમ-સેટમાં ખસેડો](/migration/#geoipને-નિયમ-સેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-geoip-to-rule-sets) અને
[Geositeને નિયમ-સેટમાં ખસેડો](/migration/#geositeને-નિયમ-સેટ્સમાં-સ્થાનાંતરિત-કરો-migrate-geosite-to-rule-sets) જુઓ.

**3**:

નવા કમાન્ડ GeoIP, Geosite અને નિયમ-સેટનાં સંસાધનોનું સંચાલન કરે છે અને GEO સંસાધનોને નિયમ-સેટમાં ખસેડવામાં તમારી
મદદ કરે છે.

**4**:

રૂટ નિયમો, DNS નિયમો અને નવા હેડલેસ નિયમમાં હવે લૉજિકલ નિયમોની અંદર બીજા લૉજિકલ નિયમો મૂકી શકાય છે.

### 1.7.0

* ફિક્સ અને સુધારાઓ

1.6 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* TUN ઇનબાઉન્ડ માટે [રૂટ બાકાત રાખવાનો સપોર્ટ](/configuration/inbound/tun/) ઉમેરવામાં આવ્યો
* `udp_disable_domain_unmapping` [ઇનબાઉન્ડ લિસન વિકલ્પ](/configuration/shared/listen/) ઉમેરવામાં આવ્યો **1**
* [HTTPUpgrade V2Ray ટ્રાન્સપોર્ટ](/configuration/shared/v2ray-transport/#httpupgrade) સપોર્ટ ઉમેરવામાં આવ્યો **2**
* મલ્ટિપ્લેક્સ અને UoT સર્વરને ઇનબાઉન્ડમાં ખસેડવામાં આવ્યાં **3**
* મલ્ટિપ્લેક્સ માટે TCP Brutal સપોર્ટ ઉમેરવામાં આવ્યો **4**
* `wifi_ssid` અને `wifi_bssid` રૂટ અને DNS નિયમો ઉમેરવામાં આવ્યા **5**
* quic-goને v0.40.0 પર અપડેટ કરવામાં આવ્યું
* gVisorને 20231113.0 પર અપડેટ કરવામાં આવ્યું

**1**:

આ વિકલ્પ સક્ષમ હોય ત્યારે ડોમેનને મોકલેલી UDP પ્રોક્સી રિક્વેસ્ટના જવાબમાં મૅપ કરેલા ડોમેનને બદલે મૂળ પૅકેટનું
ઍડ્રેસ મોકલવામાં આવશે.

આ વિકલ્પ Surge જેવા ક્લાયન્ટ્સ સાથે સુસંગતતા જાળવવા માટે છે, જે ડોમેન ઍડ્રેસવાળાં UDP પૅકેટ મેળવવાને સપોર્ટ કરતા
નથી.

**2**:

V2Ray 5.10.0માં રજૂ કરવામાં આવ્યું હતું.

નવા HTTPUpgrade ટ્રાન્સપોર્ટનું પ્રદર્શન WebSocket કરતાં સારું છે અને તે CDNના દુરુપયોગ માટે વધુ અનુકૂળ છે.

**3**:

1.7.0થી મલ્ટિપ્લેક્સિંગનો સપોર્ટ ડિફૉલ્ટ રીતે સક્ષમ નથી. તેને ઇનબાઉન્ડ વિકલ્પોમાં સ્પષ્ટપણે ચાલુ કરવો જરૂરી છે.

**4**

TCPમાં Hysteria Brutal કન્જેશન કંટ્રોલ અલ્ગોરિધમ. Linux સર્વર પર કર્નલ મૉડ્યુલ ઇન્સ્ટૉલ કરવું જરૂરી છે. વિગતો માટે
[TCP Brutal](/configuration/shared/tcp-brutal/) જુઓ.

**5**:

માત્ર Android અને Apple પ્લેટફૉર્મ્સ પરના ગ્રાફિકલ ક્લાયન્ટ્સમાં સપોર્ટેડ છે.

#### 1.7.0-rc.3

* ફિક્સ અને સુધારાઓ

#### 1.6.7

* macOS: સ્ટેન્ડઅલોન ગ્રાફિકલ ક્લાયન્ટમાં SystemExtension અનઇન્સ્ટૉલ કરવા માટે બટન ઉમેરવામાં આવ્યું
* TUIC/Hysteria2 ઇનબાઉન્ડમાં UDP વપરાશકર્તાનો સંદર્ભ ખૂટતો હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.7.0-rc.2

* TUIC/Hysteria2 ઇનબાઉન્ડમાં UDP વપરાશકર્તાનો સંદર્ભ ખૂટતો હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* macOS: સ્ટેન્ડઅલોન ગ્રાફિકલ ક્લાયન્ટમાં SystemExtension અનઇન્સ્ટૉલ કરવા માટે બટન ઉમેરવામાં આવ્યું

#### 1.6.6

* ફિક્સ અને સુધારાઓ

#### 1.7.0-rc.1

* ફિક્સ અને સુધારાઓ

#### 1.7.0-beta.5

* gVisorને 20231113.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.7.0-beta.4

* `wifi_ssid` અને `wifi_bssid` રૂટ અને DNS નિયમો ઉમેરવામાં આવ્યા **1**
* ફિક્સ અને સુધારાઓ

**1**:

માત્ર Android અને Apple પ્લેટફૉર્મ્સ પરના ગ્રાફિકલ ક્લાયન્ટ્સમાં સપોર્ટેડ છે.

#### 1.7.0-beta.3

* શૂન્ય TTL ખોટી રીતે રીસેટ થવાની સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.6.5

* TUIC ઇનબાઉન્ડનું પ્રમાણીકરણ નિષ્ફળ જાય ત્યારે થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.7.0-beta.2

* TUIC ઇનબાઉન્ડનું પ્રમાણીકરણ નિષ્ફળ જાય ત્યારે થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* quic-goને v0.40.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.6.4

* ફિક્સ અને સુધારાઓ

#### 1.7.0-beta.1

* ફિક્સ અને સુધારાઓ

#### 1.6.3

* iOS/Android: પ્રોફાઇલ આપમેળે અપડેટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.7.0-alpha.11

* iOS/Android: પ્રોફાઇલ આપમેળે અપડેટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.7.0-alpha.10

* TLS સાથે tcp-brutal કામ ન કરતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* અમુક સંજોગોમાં Android ક્લાયન્ટ બંધ ન થવાની સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.6.2

* ફિક્સ અને સુધારાઓ

#### 1.6.1

* અમારું [Android ક્લાયન્ટ](/clients/android/) હવે Google Play Store પર ઉપલબ્ધ છે ▶️
* ફિક્સ અને સુધારાઓ

#### 1.7.0-alpha.6

* ફિક્સ અને સુધારાઓ

#### 1.7.0-alpha.4

* મલ્ટિપ્લેક્સ અને UoT સર્વરને ઇનબાઉન્ડમાં ખસેડવામાં આવ્યાં **1**
* મલ્ટિપ્લેક્સ માટે TCP Brutal સપોર્ટ ઉમેરવામાં આવ્યો **2**

**1**:

1.7.0થી મલ્ટિપ્લેક્સિંગનો સપોર્ટ ડિફૉલ્ટ રીતે સક્ષમ નથી. તેને ઇનબાઉન્ડ વિકલ્પોમાં સ્પષ્ટપણે ચાલુ કરવો જરૂરી છે.

**2**

TCPમાં Hysteria Brutal કન્જેશન કંટ્રોલ અલ્ગોરિધમ. Linux સર્વર પર કર્નલ મૉડ્યુલ ઇન્સ્ટૉલ કરવું જરૂરી છે. વિગતો માટે
[TCP Brutal](/configuration/shared/tcp-brutal/) જુઓ.

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ટ્રાન્સપોર્ટ](/configuration/shared/v2ray-transport/#httpupgrade) સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

V2Ray 5.10.0માં રજૂ કરવામાં આવ્યું હતું.

નવા HTTPUpgrade ટ્રાન્સપોર્ટનું પ્રદર્શન WebSocket કરતાં સારું છે અને તે CDNના દુરુપયોગ માટે વધુ અનુકૂળ છે.

### 1.6.0

* ફિક્સ અને સુધારાઓ

1.5 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* અમારું [Apple tvOS ક્લાયન્ટ](/clients/apple/) હવે App Store પર ઉપલબ્ધ છે 🍎
* TUIC અને Hysteria2 માટે BBR કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું **1**
* Hysteria2 માટે brutal કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું
* Hysteria2 માટે `brutal_debug` વિકલ્પ ઉમેરવામાં આવ્યો
* જૂનો Hysteria પ્રોટોકોલ અપડેટ કરવામાં આવ્યો **2**
* TLS માટે સેલ્ફ-સાઇન્ડ કી પેર જનરેટ કરવાનો કમાન્ડ ઉમેરવામાં આવ્યો
* સમજૂતી અનુસાર [નાપસંદ સુવિધાઓ](/deprecated/) દૂર કરવામાં આવી

**1**:

Golangમાં BBR કન્જેશન કંટ્રોલના હાલના કોઈ પણ અમલીકરણની સમીક્ષા કે યુનિટ ટેસ્ટિંગ થયું નથી. આ અપડેટનો હેતુ જૂના
અમલીકરણમાં એકથી વધુ વાર મોકલવા સંબંધિત ખામીઓ દૂર કરવાનો છે. તેનાથી નવી સમસ્યાઓ પણ ઊભી થઈ શકે છે.

**2**

મૂળ લેખક સાથેની ચર્ચાના આધારે જૂના પ્રોટોકોલ (Hysteria 1)ના brutal CC અને QUIC પ્રોટોકોલના પૅરામીટર Hysteria 2 સાથે
સુસંગત કરવા અપડેટ કરવામાં આવ્યા

#### 1.7.0-alpha.2

* 1.7.0-alpha.1માં આવેલા બગ ફિક્સ કરવામાં આવ્યા

#### 1.7.0-alpha.1

* TUN ઇનબાઉન્ડ માટે [રૂટ બાકાત રાખવાનો સપોર્ટ](/configuration/inbound/tun/) ઉમેરવામાં આવ્યો
* `udp_disable_domain_unmapping` [ઇનબાઉન્ડ લિસન વિકલ્પ](/configuration/shared/listen/) ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

આ વિકલ્પ સક્ષમ હોય ત્યારે ડોમેનને મોકલેલી UDP પ્રોક્સી રિક્વેસ્ટના જવાબમાં મૅપ કરેલા ડોમેનને બદલે મૂળ પૅકેટનું
ઍડ્રેસ મોકલવામાં આવશે.

આ વિકલ્પ Surge જેવા ક્લાયન્ટ્સ સાથે સુસંગતતા જાળવવા માટે છે, જે ડોમેન ઍડ્રેસવાળાં UDP પૅકેટ મેળવવાને સપોર્ટ કરતા
નથી.

#### 1.5.5

* Linux માટે IPv6 `auto_route` ફિક્સ કરવામાં આવ્યું **1**
* જૂની Windows અને macOS સિસ્ટમ માટે લેગસી બિલ્ડ ઉમેરવામાં આવ્યાં **2**
* ફિક્સ અને સુધારાઓ

**1**:

`auto_route` સક્ષમ અને `strict_route` અક્ષમ હોય ત્યારે હવે બાહ્ય IPv6 ઍડ્રેસ પરથી ડિવાઇસ સુધી પહોંચી શકાય છે.

**2**:

Go 1.20 વડે બિલ્ડ કરવામાં આવ્યું છે. Windows 7, 8, Server 2008, Server 2012 અને macOS 10.13 High Sierra, 10.14
Mojave પર ચાલતું આ છેલ્લું Go વર્ઝન છે.

#### 1.6.0-rc.4

* ફિક્સ અને સુધારાઓ

#### 1.6.0-rc.1

* જૂની Windows અને macOS સિસ્ટમ માટે લેગસી બિલ્ડ ઉમેરવામાં આવ્યાં **1**
* ફિક્સ અને સુધારાઓ

**1**:

Go 1.20 વડે બિલ્ડ કરવામાં આવ્યું છે. Windows 7, 8, Server 2008, Server 2012 અને macOS 10.13 High Sierra, 10.14
Mojave પર ચાલતું આ છેલ્લું Go વર્ઝન છે.

#### 1.6.0-beta.4

* Linux માટે IPv6 `auto_route` ફિક્સ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

`auto_route` સક્ષમ અને `strict_route` અક્ષમ હોય ત્યારે હવે બાહ્ય IPv6 ઍડ્રેસ પરથી ડિવાઇસ સુધી પહોંચી શકાય છે.

#### 1.5.4

* arm32 ડિવાઇસ પર Clash કૅશમાં થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.6.0-beta.3

* જૂનો Hysteria પ્રોટોકોલ અપડેટ કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**

મૂળ લેખક સાથેની ચર્ચાના આધારે જૂના પ્રોટોકોલ (Hysteria 1)ના brutal CC અને QUIC પ્રોટોકોલના પૅરામીટર Hysteria 2 સાથે
સુસંગત કરવા અપડેટ કરવામાં આવ્યા

#### 1.6.0-beta.2

* TLS માટે સેલ્ફ-સાઇન્ડ કી પેર જનરેટ કરવાનો કમાન્ડ ઉમેરવામાં આવ્યો
* Hysteria2 માટે brutal કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું
* arm32 ડિવાઇસ પર Clash કૅશમાં થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* golang.org/x/netને v0.17.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.6.0-beta.3

* જૂનો Hysteria પ્રોટોકોલ અપડેટ કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**

મૂળ લેખક સાથેની ચર્ચાના આધારે જૂના પ્રોટોકોલ (Hysteria 1)ના brutal CC અને QUIC પ્રોટોકોલના પૅરામીટર Hysteria 2 સાથે
સુસંગત કરવા અપડેટ કરવામાં આવ્યા

#### 1.6.0-beta.2

* TLS માટે સેલ્ફ-સાઇન્ડ કી પેર જનરેટ કરવાનો કમાન્ડ ઉમેરવામાં આવ્યો
* Hysteria2 માટે brutal કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું
* arm32 ડિવાઇસ પર Clash કૅશમાં થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* golang.org/x/netને v0.17.0 પર અપડેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

#### 1.5.3

* Android 14 સાથેની સુસંગતતાની સમસ્યા ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ

#### 1.6.0-beta.1

* ફિક્સ અને સુધારાઓ

#### 1.6.0-alpha.5

* Android 14 સાથેની સુસંગતતાની સમસ્યા ફિક્સ કરવામાં આવી
* TUIC અને Hysteria2 માટે BBR કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું **1**
* ફિક્સ અને સુધારાઓ

**1**:

Golangમાં BBR કન્જેશન કંટ્રોલના હાલના કોઈ પણ અમલીકરણની સમીક્ષા કે યુનિટ ટેસ્ટિંગ થયું નથી. આ અપડેટનો હેતુ
1.6.0-alpha.1માં રજૂ કરેલા નવા અમલીકરણમાં મેમરી લીકની ખામી દૂર કરવાનો છે. તેનાથી નવી સમસ્યાઓ પણ ઊભી થઈ શકે છે.

#### 1.6.0-alpha.4

* Hysteria2 માટે `brutal_debug` વિકલ્પ ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.5.2

* અમારું [Apple tvOS ક્લાયન્ટ](/clients/apple/) હવે App Store પર ઉપલબ્ધ છે 🍎
* ફિક્સ અને સુધારાઓ

#### 1.6.0-alpha.3

* ફિક્સ અને સુધારાઓ

#### 1.6.0-alpha.2

* ફિક્સ અને સુધારાઓ

#### 1.5.1

* ફિક્સ અને સુધારાઓ

#### 1.6.0-alpha.1

* TUIC અને Hysteria2 માટે BBR કન્જેશન કંટ્રોલ અપડેટ કરવામાં આવ્યું **1**
* quic-goને v0.39.0 પર અપડેટ કરવામાં આવ્યું
* gVisorને 20230814.0 પર અપડેટ કરવામાં આવ્યું
* સમજૂતી અનુસાર [નાપસંદ સુવિધાઓ](/deprecated/) દૂર કરવામાં આવી
* ફિક્સ અને સુધારાઓ

**1**:

Golangમાં BBR કન્જેશન કંટ્રોલના હાલના કોઈ પણ અમલીકરણની સમીક્ષા કે યુનિટ ટેસ્ટિંગ થયું નથી. આ અપડેટનો હેતુ જૂના
અમલીકરણમાં એકથી વધુ વાર મોકલવા સંબંધિત ખામીઓ દૂર કરવાનો છે. તેનાથી નવી સમસ્યાઓ પણ ઊભી થઈ શકે છે.

### 1.5.0

* ફિક્સ અને સુધારાઓ

1.4 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* TLS [ECH સર્વર](/configuration/shared/tls/) સપોર્ટ ઉમેરવામાં આવ્યો
* TLS ECH ક્લાયન્ટ કન્ફિગરેશન સુધારવામાં આવ્યું
* TLS ECH કી પેર જનરેટર ઉમેરવામાં આવ્યું **1**
* QUIC આધારિત પ્રોટોકોલ માટે TLS ECH સપોર્ટ ઉમેરવામાં આવ્યો **2**
* HTTP ઇનબાઉન્ડમાં `set_system_proxy` વિકલ્પ માટે KDE સપોર્ટ ઉમેરવામાં આવ્યો
* Hysteria2 પ્રોટોકોલ સપોર્ટ ઉમેરવામાં આવ્યો **3**
* `Selector` અને `URLTest` આઉટબાઉન્ડ માટે `interrupt_exist_connections` વિકલ્પ ઉમેરવામાં આવ્યો **4**
* ACME TLS પ્રમાણપત્ર જારી કરનાર માટે DNS01 ચૅલેન્જ સપોર્ટ ઉમેરવામાં આવ્યો **5**
* `merge` કમાન્ડ ઉમેરવામાં આવ્યો **6**
* [અપ્રચલિત સુવિધાઓ](/deprecated/) ચિહ્નિત કરવામાં આવી

**1**:

કમાન્ડ : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC` અને `V2ray QUIC transport` સહિત તમામ ઇનબાઉન્ડ અને આઉટબાઉન્ડ સપોર્ટેડ છે.

**3**:

[Hysteria2 ઇનબાઉન્ડ](/configuration/inbound/hysteria2/) અને
[Hysteria2 આઉટબાઉન્ડ](/configuration/outbound/hysteria2/) જુઓ

પ્રોટોકોલના વર્ણન માટે [https://v2.hysteria.network](https://v2.hysteria.network) જુઓ

**4**:

પસંદ કરેલું આઉટબાઉન્ડ બદલાય ત્યારે હાલનાં કનેક્શન તોડી નાખો.

આ સેટિંગ માત્ર ઇનબાઉન્ડ કનેક્શનને અસર કરે છે. આંતરિક કનેક્શન હંમેશાં તોડી નાખવામાં આવશે.

**5**:

માત્ર `Alibaba Cloud DNS` અને `Cloudflare` સપોર્ટેડ છે. [ACME ફીલ્ડ્સ](/configuration/shared/tls#acme-ફીલ્ડ્સ-acme-fields) અને
[DNS01 ચૅલેન્જ ફીલ્ડ્સ](/configuration/shared/dns01_challenge/) જુઓ.

**6**:

આ કમાન્ડ કન્ફિગરેશન ફાઇલમાં આપેલા પાથ પરનાં સંસાધનો પણ પાર્સ કરે છે અને પાથની જગ્યાએ તેમનું કન્ફિગરેશન સીધું જ
ઉમેરે છે, જેમ કે TLS પ્રમાણપત્રો અથવા SSH પ્રાઇવેટ કી.

#### 1.5.0-rc.6

* ફિક્સ અને સુધારાઓ

#### 1.4.6

* ફિક્સ અને સુધારાઓ

#### 1.5.0-rc.5

* SOCKS5 ઇનબાઉન્ડમાં અયોગ્ય પ્રમાણીકરણને કારણે સર્જાતી સુરક્ષા ખામી દૂર કરવામાં આવી
* ફિક્સ અને સુધારાઓ

**સુરક્ષા સૂચના**

આ અપડેટમાં sing-boxના SOCKS ઇનબાઉન્ડમાં અયોગ્ય પ્રમાણીકરણને કારણે સર્જાતી સુરક્ષા ખામી દૂર કરવામાં આવી છે. આ ખામીને
કારણે હુમલાખોર ખાસ પ્રકારની રિક્વેસ્ટ બનાવીને વપરાશકર્તાનું પ્રમાણીકરણ ટાળી શકે છે. અસુરક્ષિત વાતાવરણમાં વપરાશકર્તા
પ્રમાણીકરણવાળું SOCKS સર્વર બહારથી ઍક્સેસ કરવા દેતા તમામ વપરાશકર્તાઓને તાત્કાલિક અપડેટ કરવાની ભલામણ કરવામાં આવે છે.

#### 1.4.5

* SOCKS5 ઇનબાઉન્ડમાં અયોગ્ય પ્રમાણીકરણને કારણે સર્જાતી સુરક્ષા ખામી દૂર કરવામાં આવી
* ફિક્સ અને સુધારાઓ

**સુરક્ષા સૂચના**

આ અપડેટમાં sing-boxના SOCKS ઇનબાઉન્ડમાં અયોગ્ય પ્રમાણીકરણને કારણે સર્જાતી સુરક્ષા ખામી દૂર કરવામાં આવી છે. આ ખામીને
કારણે હુમલાખોર ખાસ પ્રકારની રિક્વેસ્ટ બનાવીને વપરાશકર્તાનું પ્રમાણીકરણ ટાળી શકે છે. અસુરક્ષિત વાતાવરણમાં વપરાશકર્તા
પ્રમાણીકરણવાળું SOCKS સર્વર બહારથી ઍક્સેસ કરવા દેતા તમામ વપરાશકર્તાઓને તાત્કાલિક અપડેટ કરવાની ભલામણ કરવામાં આવે છે.

#### 1.5.0-rc.3

* ફિક્સ અને સુધારાઓ

#### 1.5.0-beta.12

* `merge` કમાન્ડ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

આ કમાન્ડ કન્ફિગરેશન ફાઇલમાં આપેલા પાથ પરનાં સંસાધનો પણ પાર્સ કરે છે અને પાથની જગ્યાએ તેમનું કન્ફિગરેશન સીધું જ
ઉમેરે છે, જેમ કે TLS પ્રમાણપત્રો અથવા SSH પ્રાઇવેટ કી.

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

* ACME TLS પ્રમાણપત્ર જારી કરનાર માટે DNS01 ચૅલેન્જ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

માત્ર `Alibaba Cloud DNS` અને `Cloudflare` સપોર્ટેડ છે. [ACME ફીલ્ડ્સ](/configuration/shared/tls#acme-ફીલ્ડ્સ-acme-fields) અને
[DNS01 ચૅલેન્જ ફીલ્ડ્સ](/configuration/shared/dns01_challenge/) જુઓ.

#### 1.5.0-beta.10

* `Selector` અને `URLTest` આઉટબાઉન્ડ માટે `interrupt_exist_connections` વિકલ્પ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

પસંદ કરેલું આઉટબાઉન્ડ બદલાય ત્યારે હાલનાં કનેક્શન તોડી નાખો.

આ સેટિંગ માત્ર ઇનબાઉન્ડ કનેક્શનને અસર કરે છે. આંતરિક કનેક્શન હંમેશાં તોડી નાખવામાં આવશે.

#### 1.4.3

* ફિક્સ અને સુધારાઓ

#### 1.5.0-beta.8

* ફિક્સ અને સુધારાઓ

#### 1.4.2

* ફિક્સ અને સુધારાઓ

#### 1.5.0-beta.6

* સત્તાવાર Hysteria2 સર્વર અને ક્લાયન્ટ સાથેની સુસંગતતાની સમસ્યાઓ ફિક્સ કરવામાં આવી
* ફિક્સ અને સુધારાઓ
* [અપ્રચલિત સુવિધાઓ](/deprecated/) ચિહ્નિત કરવામાં આવી

#### 1.5.0-beta.3

* ફિક્સ અને સુધારાઓ
* Hysteria2નું દસ્તાવેજીકરણ અપડેટ કરવામાં આવ્યું **1**

**1**:

`fastOpen=false` અથવા UDP MTU >= 1200 વાપરતી વખતે સત્તાવાર Hysteria2 સર્વર અને ક્લાયન્ટ સાથેની સુસંગતતાની સમસ્યાઓ
વિશે નોંધો ઉમેરવામાં આવી છે.

#### 1.5.0-beta.2

* hysteria2 પ્રોટોકોલ સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

**1**:

[Hysteria2 ઇનબાઉન્ડ](/configuration/inbound/hysteria2/) અને
[Hysteria2 આઉટબાઉન્ડ](/configuration/outbound/hysteria2/) જુઓ

પ્રોટોકોલના વર્ણન માટે [https://v2.hysteria.network](https://v2.hysteria.network) જુઓ

#### 1.5.0-beta.1

* TLS [ECH સર્વર](/configuration/shared/tls/) સપોર્ટ ઉમેરવામાં આવ્યો
* TLS ECH ક્લાયન્ટ કન્ફિગરેશન સુધારવામાં આવ્યું
* TLS ECH કી પેર જનરેટર ઉમેરવામાં આવ્યું **1**
* QUIC આધારિત પ્રોટોકોલ માટે TLS ECH સપોર્ટ ઉમેરવામાં આવ્યો **2**
* HTTP ઇનબાઉન્ડમાં `set_system_proxy` વિકલ્પ માટે KDE સપોર્ટ ઉમેરવામાં આવ્યો

**1**:

કમાન્ડ : `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria`, `TUIC` અને `V2ray QUIC transport` સહિત તમામ ઇનબાઉન્ડ અને આઉટબાઉન્ડ સપોર્ટેડ છે.

#### 1.4.1

* ફિક્સ અને સુધારાઓ

### 1.4.0

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

1.3 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* TUIC સપોર્ટ ઉમેરવામાં આવ્યો **1**
* TUIC ક્લાયન્ટ માટે `udp_over_stream` વિકલ્પ ઉમેરવામાં આવ્યો **2**
* MultiPath TCP સપોર્ટ ઉમેરવામાં આવ્યો **3**
* tun ઇનબાઉન્ડ માટે `include_interface` અને `exclude_interface` વિકલ્પો ઉમેરવામાં આવ્યા
* નેટવર્ક ન હોય અથવા ડિવાઇસ નિષ્ક્રિય હોય ત્યારે વારંવાર થતાં કાર્યો થોભાવવામાં આવે છે
* Android અને Apple પ્લેટફૉર્મના ક્લાયન્ટ્સમાં સુધારો કરવામાં આવ્યો

*1*:

[TUIC ઇનબાઉન્ડ](/configuration/inbound/tuic/) અને [TUIC આઉટબાઉન્ડ](/configuration/outbound/tuic/) જુઓ

**2**:

આ [UDP over TCP પ્રોટોકોલ](/configuration/shared/udp-over-tcp/)નું TUIC માટેનું રૂપાંતરણ છે. તે TUICમાં ઉપલબ્ધ ન
હોય એવો QUIC સ્ટ્રીમ આધારિત UDP રિલે મોડ પૂરો પાડવા માટે બનાવવામાં આવ્યું છે. આ વધારાનો પ્રોટોકોલ હોવાથી તમારે
સર્વર તરીકે sing-box અથવા આ પ્રોટોકોલ સાથે સુસંગત અન્ય પ્રોગ્રામ વાપરવો પડશે.

સામાન્ય UDP પ્રોક્સી માટે આ મોડથી કોઈ ફાયદો થતો નથી. તેનો ઉપયોગ માત્ર સ્ટ્રીમિંગ UDP ટ્રાફિક (મુખ્યત્વે QUIC
સ્ટ્રીમ) રિલે કરવા માટે કરવો જોઈએ.

*3*:

sing-boxને Go 1.21 વડે કમ્પાઇલ કરવું જરૂરી છે.

#### 1.4.0-rc.3

* ફિક્સ અને સુધારાઓ

#### 1.4.0-rc.2

* ફિક્સ અને સુધારાઓ

#### 1.4.0-rc.1

* TUIC UDP ફિક્સ કરવામાં આવ્યું

#### 1.4.0-beta.6

* TUIC ક્લાયન્ટ માટે `udp_over_stream` વિકલ્પ ઉમેરવામાં આવ્યો **1**
* tun ઇનબાઉન્ડ માટે `include_interface` અને `exclude_interface` વિકલ્પો ઉમેરવામાં આવ્યા
* ફિક્સ અને સુધારાઓ

**1**:

આ [UDP over TCP પ્રોટોકોલ](/configuration/shared/udp-over-tcp/)નું TUIC માટેનું રૂપાંતરણ છે. તે TUICમાં ઉપલબ્ધ ન
હોય એવો QUIC સ્ટ્રીમ આધારિત UDP રિલે મોડ પૂરો પાડવા માટે બનાવવામાં આવ્યું છે. આ વધારાનો પ્રોટોકોલ હોવાથી તમારે
સર્વર તરીકે sing-box અથવા આ પ્રોટોકોલ સાથે સુસંગત અન્ય પ્રોગ્રામ વાપરવો પડશે.

સામાન્ય UDP પ્રોક્સી માટે આ મોડથી કોઈ ફાયદો થતો નથી. તેનો ઉપયોગ માત્ર સ્ટ્રીમિંગ UDP ટ્રાફિક (મુખ્યત્વે QUIC
સ્ટ્રીમ) રિલે કરવા માટે કરવો જોઈએ.

#### 1.4.0-beta.5

* ફિક્સ અને સુધારાઓ

#### 1.4.0-beta.4

* ગ્રાફિકલ ક્લાયન્ટ્સ : ગ્રુપ વિસ્તારેલું છે કે નહીં તે સ્થિતિ સાચવવામાં આવે છે
* ફિક્સ અને સુધારાઓ

#### 1.4.0-beta.3

* ફિક્સ અને સુધારાઓ

#### 1.4.0-beta.2

* MultiPath TCP સપોર્ટ ઉમેરવામાં આવ્યો **1**
* અપસ્ટ્રીમ ફેરફારોને કારણે Go 1.18 અને 1.19 માટે QUIC સપોર્ટ દૂર કરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

*1*:

sing-boxને Go 1.21 વડે કમ્પાઇલ કરવું જરૂરી છે.

#### 1.4.0-beta.1

* TUIC સપોર્ટ ઉમેરવામાં આવ્યો **1**
* નેટવર્ક ન હોય અથવા ડિવાઇસ નિષ્ક્રિય હોય ત્યારે વારંવાર થતાં કાર્યો થોભાવવામાં આવે છે
* ફિક્સ અને સુધારાઓ

*1*:

[TUIC ઇનબાઉન્ડ](/configuration/inbound/tuic/) અને [TUIC આઉટબાઉન્ડ](/configuration/outbound/tuic/) જુઓ

#### 1.3.6

* ફિક્સ અને સુધારાઓ

#### 1.3.5

* ફિક્સ અને સુધારાઓ
* અમારી [Apple tvOS](/clients/apple/) ક્લાયન્ટ ઍપ્લિકેશનો રજૂ કરવામાં આવી **1**
* Android ક્લાયન્ટમાં દરેક ઍપ માટે અલગ પ્રોક્સી અને ઍપ ઇન્સ્ટૉલ કે અપડેટ થાય ત્યારે ટ્રિગરનો સપોર્ટ ઉમેરવામાં આવ્યો
* Android/iOS/macOS ક્લાયન્ટ્સ માટે પ્રોફાઇલ શૅર કરવાનો સપોર્ટ ઉમેરવામાં આવ્યો

**1**:

tvOS 17ની આવશ્યકતાને કારણે ઍપ હાલ App Store પર સબમિટ કરી શકાતી નથી. તે માત્ર TestFlight પરથી ડાઉનલોડ કરી શકાય છે.

#### 1.3.4

* ફિક્સ અને સુધારાઓ
* અમે હવે [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) પર છીએ અને હંમેશાં મફત રહીશું! ધ્યાન રાખો કે વધુ કડક અને ધીમી સમીક્ષાને કારણે સ્ટોરનાં વર્ઝન મોડાં રિલીઝ થશે.
* અમે macOS ક્લાયન્ટનું સ્ટેન્ડઅલોન વર્ઝન બનાવ્યું છે (મૂળ Application Extension App Store મારફતે વિતરણ પર આધાર રાખે છે). તમે તેને રિલીઝની ફાઇલોમાંથી SFM-version-universal.zip તરીકે ડાઉનલોડ કરી શકો છો.

#### 1.3.3

* ફિક્સ અને સુધારાઓ

#### 1.3.1-rc.1

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3.1-beta.3

* અમારી [નવી iOS](/clients/apple/) અને [macOS](/clients/apple/) ક્લાયન્ટ ઍપ્લિકેશનો રજૂ કરવામાં આવી **1**
* ફિક્સ અને સુધારાઓ

**1**:

જૂની TestFlight લિંક અને ઍપ હવે માન્ય નથી.

#### 1.3.1-beta.2

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3.1-beta.1

* ફિક્સ અને સુધારાઓ

### 1.3.0

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

1.2 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* [FakeIP](/configuration/dns/fakeip/) સપોર્ટ ઉમેરવામાં આવ્યો **1**
* મલ્ટિપ્લેક્સમાં સુધારો કરવામાં આવ્યો **2**
* [DNS રિવર્સ મૅપિંગ](/configuration/dns#reverse_mapping) સપોર્ટ ઉમેરવામાં આવ્યો
* `rewrite_ttl` DNS નિયમ ઍક્શન ઉમેરવામાં આવી
* `store_fakeip` Clash API વિકલ્પ ઉમેરવામાં આવ્યો
* [WireGuard](/configuration/outbound/wireguard#peers) આઉટબાઉન્ડ માટે એકથી વધુ પીઅરનો સપોર્ટ ઉમેરવામાં આવ્યો
* લૂપબૅક ઓળખવાની સુવિધા ઉમેરવામાં આવી
* Clash APIમાં Clash.Meta API સાથે સુસંગતતા ઉમેરવામાં આવી
* Clash માટે આપેલી `external_ui` ડિરેક્ટરી ખાલી હોય તો ડિફૉલ્ટ રીતે Yacd-meta ડાઉનલોડ થાય છે
* HTTP આઉટબાઉન્ડ માટે પાથ અને હેડરના વિકલ્પો ઉમેરવામાં આવ્યા
* નેટવર્ક બદલાયા પછી URLTest ફરીથી તપાસ કરે છે
* iOS માટે `system` tun સ્ટૅક ફિક્સ કરવામાં આવ્યો
* Android/iOS માટે નેટવર્ક મૉનિટર ફિક્સ કરવામાં આવ્યું
* VLESS અને XUDP પ્રોટોકોલ અપડેટ કરવામાં આવ્યા
* Clash API જેવી ટ્રાફિકના આંકડા એકત્ર કરતી સિસ્ટમ સાથે splice કામ કરે તેવો ફેરફાર કરવામાં આવ્યો
* નિષ્ક્રિય કનેક્શનમાં મેમરીનો વપરાશ નોંધપાત્ર રીતે ઘટાડવામાં આવ્યો
* DNS કૅશિંગમાં સુધારો કરવામાં આવ્યો
* DNS માટે `independent_cache` [વિકલ્પ](/configuration/dns#independent_cache) ઉમેરવામાં આવ્યો
* Shadowsocks ક્લાયન્ટનું અમલીકરણ ફરીથી લખવામાં આવ્યું
* VLESS આઉટબાઉન્ડ માટે મલ્ટિપ્લેક્સ સપોર્ટ ઉમેરવામાં આવ્યો
* સિસ્ટમ tun સ્ટૅક કામ કરી શકે તે માટે Windows ફાયરવૉલના નિયમો આપમેળે ઉમેરવામાં આવે છે
* shadow-tls ક્લાયન્ટ માટે TLS 1.2 સપોર્ટ ફિક્સ કરવામાં આવ્યો
* Clash કૅશ ફાઇલ માટે `cache_id` [વિકલ્પ](/configuration/experimental/cache-file/#cache_id) ઉમેરવામાં આવ્યો
* Android માટે `local` DNS ટ્રાન્સપોર્ટ ફિક્સ કરવામાં આવ્યો

*1*:

વધુ માહિતી માટે [વારંવાર પૂછાતા પ્રશ્નો](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) જુઓ.

*2*:

નવો `h2mux` મલ્ટિપ્લેક્સ પ્રોટોકોલ અને `padding` મલ્ટિપ્લેક્સ વિકલ્પ ઉમેરવામાં આવ્યા છે.
[મલ્ટિપ્લેક્સ](/configuration/shared/multiplex/) જુઓ.

#### 1.3-rc2

* Android માટે `local` DNS ટ્રાન્સપોર્ટ ફિક્સ કરવામાં આવ્યો
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3-rc1

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3-beta14

* ફિક્સ અને સુધારાઓ

#### 1.3-beta13

* fakeip ડોમેન રિઝૉલ્વ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી  **1**
* L3 રૂટિંગને અપ્રચલિત જાહેર કરવામાં આવ્યું
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

**1**:

કનેક્શનનું ગંતવ્ય ઍડ્રેસ fakeipમાંથી મળ્યું હોય તો fakeip પ્રકારનું સર્વર ધરાવતા DNS નિયમો છોડી દેવામાં આવશે.

#### 1.3-beta12

* સિસ્ટમ tun સ્ટૅક કામ કરી શકે તે માટે Windows ફાયરવૉલના નિયમો આપમેળે ઉમેરવામાં આવે છે
* shadow-tls ક્લાયન્ટ માટે TLS 1.2 સપોર્ટ ફિક્સ કરવામાં આવ્યો
* Clash કૅશ ફાઇલ માટે `cache_id` [વિકલ્પ](/configuration/experimental/cache-file/#cache_id) ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.3-beta11

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3-beta10

* ડાયરેક્ટ કૉપીમાં સુધારો કરવામાં આવ્યો **1**
* DNS કૅશિંગમાં સુધારો કરવામાં આવ્યો
* DNS માટે `independent_cache` [વિકલ્પ](/configuration/dns#independent_cache) ઉમેરવામાં આવ્યો
* Shadowsocks ક્લાયન્ટનું અમલીકરણ ફરીથી લખવામાં આવ્યું **2**
* VLESS આઉટબાઉન્ડ માટે મલ્ટિપ્લેક્સ સપોર્ટ ઉમેરવામાં આવ્યો
* WireGuard gVisor TCP કનેક્શન માટે TCP કીપ-અલાઇવ સેટ કરવામાં આવ્યું
* ફિક્સ અને સુધારાઓ

**1**:

* Clash API જેવી ટ્રાફિકના આંકડા એકત્ર કરતી સિસ્ટમ સાથે splice કામ કરે તેવો ફેરફાર કરવામાં આવ્યો
* નિષ્ક્રિય કનેક્શનમાં મેમરીનો વપરાશ નોંધપાત્ર રીતે ઘટાડવામાં આવ્યો

**2**:

પ્રદર્શનમાં સુધારો થયો છે અને મેમરીનો વપરાશ ઘટ્યો છે.

#### 1.3-beta9

* મલ્ટિપ્લેક્સમાં સુધારો કરવામાં આવ્યો **1**
* ફિક્સ અને સુધારાઓ

*1*:

નવો `h2mux` મલ્ટિપ્લેક્સ પ્રોટોકોલ અને `padding` મલ્ટિપ્લેક્સ વિકલ્પ ઉમેરવામાં આવ્યા છે.
[મલ્ટિપ્લેક્સ](/configuration/shared/multiplex/) જુઓ.

#### 1.2.6

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3-beta8

* iOS માટે `system` tun સ્ટૅક ફિક્સ કરવામાં આવ્યો
* Android/iOS માટે નેટવર્ક મૉનિટર ફિક્સ કરવામાં આવ્યું
* VLESS અને XUDP પ્રોટોકોલ અપડેટ કરવામાં આવ્યા **1**
* ફિક્સ અને સુધારાઓ

*1*:

vision ફ્લો સક્ષમ હોય તો આ અપડેટ VLESSમાં XUDPના અગાઉના વર્ઝન સાથે સુસંગત નથી.

#### 1.3-beta7

* HTTP આઉટબાઉન્ડ માટે `path` અને `headers` વિકલ્પો ઉમેરવામાં આવ્યા
* Shadowsocks લેગસી AEAD ઇનબાઉન્ડ માટે એકથી વધુ વપરાશકર્તાનો સપોર્ટ ઉમેરવામાં આવ્યો
* ફિક્સ અને સુધારાઓ

#### 1.2.4

* ફિક્સ અને સુધારાઓ

#### 1.3-beta6

* WireGuard ફરી કનેક્ટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* નેટવર્ક બદલાયા પછી URLTest ફરીથી તપાસ કરે છે
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3-beta5

* Clash APIમાં Clash.Meta API સાથે સુસંગતતા ઉમેરવામાં આવી
* Clash માટે આપેલી `external_ui` ડિરેક્ટરી ખાલી હોય તો ડિફૉલ્ટ રીતે Yacd-meta ડાઉનલોડ થાય છે
* HTTP આઉટબાઉન્ડ માટે પાથ અને હેડરના વિકલ્પો ઉમેરવામાં આવ્યા
* ફિક્સ અને સુધારાઓ

#### 1.3-beta4

* બગ ફિક્સ કરવામાં આવ્યા

#### 1.3-beta2

* Clash માટે આપેલી `external_ui` ડિરેક્ટરી ખાલી હોય તો clash-dashboard ડાઉનલોડ થાય છે
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.3-beta1

* [DNS રિવર્સ મૅપિંગ](/configuration/dns#reverse_mapping) સપોર્ટ ઉમેરવામાં આવ્યો
* [L3 રૂટિંગ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) સપોર્ટ ઉમેરવામાં આવ્યો **1**
* `rewrite_ttl` DNS નિયમ ઍક્શન ઉમેરવામાં આવી
* [FakeIP](/configuration/dns/fakeip/) સપોર્ટ ઉમેરવામાં આવ્યો **2**
* `store_fakeip` Clash API વિકલ્પ ઉમેરવામાં આવ્યો
* [WireGuard](/configuration/outbound/wireguard#peers) આઉટબાઉન્ડ માટે એકથી વધુ પીઅરનો સપોર્ટ ઉમેરવામાં આવ્યો
* લૂપબૅક ઓળખવાની સુવિધા ઉમેરવામાં આવી

*1*:

હાલમાં તેનો ઉપયોગ
[કનેક્શનને સીધાં WireGuard પર રૂટ કરવા](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md)
અથવા IP સ્તરે કનેક્શન બ્લૉક કરવા માટે કરી શકાય છે.

*2*:

વધુ માહિતી માટે [વારંવાર પૂછાતા પ્રશ્નો](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) જુઓ.

#### 1.2.3

* અમારી [નવી Android ક્લાયન્ટ ઍપ્લિકેશન](/clients/android/) રજૂ કરવામાં આવી
* UDP ડોમેન ડેસ્ટિનેશન NATમાં સુધારો કરવામાં આવ્યો
* reality પ્રોટોકોલ અપડેટ કરવામાં આવ્યો
* DNS રિસ્પૉન્સ માટે TTLની ગણતરી ફિક્સ કરવામાં આવી
* V2Ray HTTP ટ્રાન્સપોર્ટની સુસંગતતાની સમસ્યા ફિક્સ કરવામાં આવી
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.2.2

* DNS નિયમમાં `any` આઉટબાઉન્ડ સ્વીકારવામાં આવે છે **1**
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

*1*:

હવે તમે તમામ સર્વર ડોમેન `domain` નિયમમાં લખવાને બદલે સર્વરના ઍડ્રેસની ક્વેરી મૅચ કરવા માટે `any` આઉટબાઉન્ડ નિયમ
વાપરી શકો છો.

#### 1.2.1

* V2Ray HTTP ટ્રાન્સપોર્ટની રિક્વેસ્ટમાં ડિફૉલ્ટ હોસ્ટ ખૂટતો હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* macOSમાં tun શરૂ કે બંધ થાય ત્યારે DNS કૅશ સાફ કરવામાં આવે છે
* tunના DNS હાઇજૅકિંગની systemd-resolved સાથેની સુસંગતતાની સમસ્યા ફિક્સ કરવામાં આવી

### 1.2.0

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

1.1 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* અમારી [નવી iOS ક્લાયન્ટ ઍપ્લિકેશન](/clients/apple/) રજૂ કરવામાં આવી
* [UDP over TCP પ્રોટોકોલનું વર્ઝન 2](/configuration/shared/udp-over-tcp/) રજૂ કરવામાં આવ્યું
* tun ઇનબાઉન્ડ માટે [પ્લેટફૉર્મ વિકલ્પો](/configuration/inbound/tun#platform) ઉમેરવામાં આવ્યા
* [ShadowTLS પ્રોટોકોલ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ઉમેરવામાં આવ્યો
* [VLESS સર્વર](/configuration/inbound/vless/) અને [vision](/configuration/outbound/vless#flow) માટે સપોર્ટ ઉમેરવામાં આવ્યો
* [reality TLS](/configuration/shared/tls/) સપોર્ટ ઉમેરવામાં આવ્યો
* [NTP સેવા](/configuration/ntp/) ઉમેરવામાં આવી
* [DHCP DNS સર્વર](/configuration/dns/server/) સપોર્ટ ઉમેરવામાં આવ્યો
* SSH [હોસ્ટ કી ચકાસણી](/configuration/outbound/ssh/) સપોર્ટ ઉમેરવામાં આવ્યો
* [query_type](/configuration/dns/rule/) DNS નિયમ આઇટમ ઉમેરવામાં આવી
* V2Ray ટ્રાન્સપોર્ટ માટે ફૉલબૅક સપોર્ટ ઉમેરવામાં આવ્યો
* HTTP આધારિત V2Ray ટ્રાન્સપોર્ટ માટે કસ્ટમ TLS સર્વર સપોર્ટ ઉમેરવામાં આવ્યો
* HTTP આધારિત V2Ray ટ્રાન્સપોર્ટ માટે હેલ્થ ચેક સપોર્ટ ઉમેરવામાં આવ્યો
* એકથી વધુ કન્ફિગરેશનનો સપોર્ટ ઉમેરવામાં આવ્યો

#### 1.2-rc1

* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.2-beta10

* એકથી વધુ કન્ફિગરેશનનો સપોર્ટ ઉમેરવામાં આવ્યો **1**
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

*1*:

હવે તમે `--config` અથવા `-c` પૅરામીટર એકથી વધુ વાર આપી શકો છો અથવા ડિરેક્ટરીમાંની બધી કન્ફિગરેશન ફાઇલ લોડ કરવા માટે
નવા `--config-directory` અથવા `-C` પૅરામીટરનો ઉપયોગ કરી શકો છો.

લોડ થયેલી કન્ફિગરેશન ફાઇલો નામ પ્રમાણે ગોઠવાય છે. ફાઇલો કયા ક્રમમાં ભેળવવી તે નક્કી કરવા માટે ફાઇલના નામની શરૂઆતમાં
સંખ્યા ઉમેરો.

#### 1.1.7

* VMESS સર્વરની સ્થિરતામાં સુધારો કરવામાં આવ્યો
* Windows પર `auto_detect_interface` ડિફૉલ્ટ ઇન્ટરફેસ ખોટી રીતે ઓળખતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.2-beta9

* [UDP over TCP પ્રોટોકોલનું વર્ઝન 2](/configuration/shared/udp-over-tcp/) રજૂ કરવામાં આવ્યું
* HTTP આધારિત V2Ray ટ્રાન્સપોર્ટ માટે હેલ્થ ચેક સપોર્ટ ઉમેરવામાં આવ્યો
* reality TLS કન્ફિગરેશનમાં short_idની લંબાઈ પરની મર્યાદા દૂર કરવામાં આવી
* બગ ફિક્સ કરવામાં આવ્યા અને ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.2-beta8

* reality અને uTLS લાઇબ્રેરી અપડેટ કરવામાં આવી
* Windows પર `auto_detect_interface` ડિફૉલ્ટ ઇન્ટરફેસ ખોટી રીતે ઓળખતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી

#### 1.2-beta7

* VLESSના vision સબ-પ્રોટોકોલ અને Xray-core ક્લાયન્ટ વચ્ચેની સુસંગતતાની સમસ્યા ફિક્સ કરવામાં આવી
* VMESS સર્વરની સ્થિરતામાં સુધારો કરવામાં આવ્યો

#### 1.2-beta6

* અમારી [નવી iOS ક્લાયન્ટ ઍપ્લિકેશન](/clients/apple/) રજૂ કરવામાં આવી
* tun ઇનબાઉન્ડ માટે [પ્લેટફૉર્મ વિકલ્પો](/configuration/inbound/tun#platform) ઉમેરવામાં આવ્યા
* HTTP આધારિત V2Ray ટ્રાન્સપોર્ટ માટે કસ્ટમ TLS સર્વર સપોર્ટ ઉમેરવામાં આવ્યો
* generate કમાન્ડ ઉમેરવામાં આવ્યા
* VLESSમાં XUDP ડિફૉલ્ટ રીતે સક્ષમ કરવામાં આવ્યું
* reality સર્વર અપડેટ કરવામાં આવ્યું
* vision પ્રોટોકોલ અપડેટ કરવામાં આવ્યો
* [VLESS સર્વરમાં વપરાશકર્તાનો ફ્લો](/configuration/inbound/vless#usersflow) ફિક્સ કરવામાં આવ્યો
* બગ ફિક્સ
* ડિપેન્ડન્સીઓ અપડેટ કરવામાં આવી

#### 1.2-beta5

* [VLESS સર્વર](/configuration/inbound/vless/) અને [vision](/configuration/outbound/vless#flow) માટે સપોર્ટ ઉમેરવામાં આવ્યો
* [reality TLS](/configuration/shared/tls/) સપોર્ટ ઉમેરવામાં આવ્યો
* પ્રાઇવેટ ઍડ્રેસ મૅચ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.1.6

* VMess રિક્વેસ્ટમાં સુધારો કરવામાં આવ્યો
* Linux પર IPv6 રિડાયરેક્ટ ફિક્સ કરવામાં આવ્યું
* geoip private મૅચ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* Hysteria UDP મેસેજ પાર્સ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* SOCKS કનેક્ટ રિસ્પૉન્સ ફિક્સ કરવામાં આવ્યો
* ટ્રાન્સપોર્ટ સક્ષમ હોય ત્યારે VMess હેડર સુરક્ષા અક્ષમ કરવામાં આવે છે
* QUIC v2નો વર્ઝન નંબર અને પ્રારંભિક સૉલ્ટ અપડેટ કરવામાં આવ્યા

#### 1.2-beta4

* [NTP સેવા](/configuration/ntp/) ઉમેરવામાં આવી
* ShadowTLS માટે એકથી વધુ સર્વર નામ અને વપરાશકર્તાનો સપોર્ટ ઉમેરવામાં આવ્યો
* ShadowTLS v3 માટે સ્ટ્રિક્ટ મોડ સપોર્ટ ઉમેરવામાં આવ્યો
* ShadowTLS v3 માટે uTLS સપોર્ટ ઉમેરવામાં આવ્યો

#### 1.2-beta3

* QUIC v2નો વર્ઝન નંબર અને પ્રારંભિક સૉલ્ટ અપડેટ કરવામાં આવ્યા
* ShadowTLS v3નું અમલીકરણ ફિક્સ કરવામાં આવ્યું

#### 1.2-beta2

* [ShadowTLS પ્રોટોકોલ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ઉમેરવામાં આવ્યો
* V2Ray ટ્રાન્સપોર્ટ માટે ફૉલબૅક સપોર્ટ ઉમેરવામાં આવ્યો
* Hysteria UDP મેસેજ પાર્સ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* SOCKS કનેક્ટ રિસ્પૉન્સ ફિક્સ કરવામાં આવ્યો
* ટ્રાન્સપોર્ટ સક્ષમ હોય ત્યારે VMess હેડર સુરક્ષા અક્ષમ કરવામાં આવે છે

#### 1.2-beta1

* [DHCP DNS સર્વર](/configuration/dns/server/) સપોર્ટ ઉમેરવામાં આવ્યો
* SSH [હોસ્ટ કી ચકાસણી](/configuration/outbound/ssh/) સપોર્ટ ઉમેરવામાં આવ્યો
* [query_type](/configuration/dns/rule/) DNS નિયમ આઇટમ ઉમેરવામાં આવી
* V2Ray [વપરાશકર્તાના આંકડા](/configuration/experimental/v2ray-api/#statsusers) માટે API ઉમેરવામાં આવી
* Clash માટે નવી DNS ક્વેરી API ઉમેરવામાં આવી
* VMess રિક્વેસ્ટમાં સુધારો કરવામાં આવ્યો
* Linux પર IPv6 રિડાયરેક્ટ ફિક્સ કરવામાં આવ્યું
* geoip private મૅચ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.1.5

* Go 1.20 સપોર્ટ ઉમેરવામાં આવ્યો
* ઇનબાઉન્ડનું ડિફૉલ્ટ DF મૂલ્ય ફિક્સ કરવામાં આવ્યું
* naive ઇનબાઉન્ડ માટે auth_user રૂટ ફિક્સ કરવામાં આવ્યો
* gRPC lite હેડર ફિક્સ કરવામાં આવ્યું
* રૂટ નિયમોમાં ડોમેનના મોટા અને નાના અક્ષરો વચ્ચેનો તફાવત અવગણવામાં આવે છે

#### 1.1.4

* DNS લૉગ ફિક્સ કરવામાં આવ્યો
* બંધ થઈ ગયેલા h2 કનેક્શનમાં લખવાની સમસ્યા ફિક્સ કરવામાં આવી
* સાદા IPv6 ઍડ્રેસ પરથી UDP DNS ટ્રાન્સપોર્ટ બનાવવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.1.2

* HTTP પ્રોક્સીનું પ્રમાણીકરણ ફિક્સ કરવામાં આવ્યું
* સ્ટ્રીમ પૅકેટ કનેક્શનમાંથી વપરાશકર્તા મેળવવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* DNS રિસ્પૉન્સનું TTL ફિક્સ કરવામાં આવ્યું
* પૅકેટ કનેક્શન ઓવરરાઇડ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* સિસ્ટમ પ્રોક્સીની બાયપાસ સૂચિ હવે ઓવરરાઇડ કરવામાં આવતી નથી
* DNS લૉગમાં સુધારો કરવામાં આવ્યો

#### 1.1.1

* ACME કન્ફિગરેશન ફિક્સ કરવામાં આવ્યું
* VMess પૅકેટ કનેક્શન ફિક્સ કરવામાં આવ્યું
* quic-goમાં DF સેટ કરતી વખતે આવતી ભૂલ છુપાવવામાં આવી

#### 1.1

* Clash કૅશ બંધ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

1.0 પછીના મહત્ત્વપૂર્ણ ફેરફારો :

* Android VPNService સાથે ઉપયોગ કરવાનો સપોર્ટ ઉમેરવામાં આવ્યો
* WireGuard આઉટબાઉન્ડ માટે tun સપોર્ટ ઉમેરવામાં આવ્યો
* સિસ્ટમ tun સ્ટૅક ઉમેરવામાં આવ્યો
* કન્ફિગરેશન માટે ટિપ્પણી ફિલ્ટર ઉમેરવામાં આવ્યું
* પ્રોક્સી પ્રોટોકોલ હેડર વૈકલ્પિક રાખવાનો વિકલ્પ ઉમેરવામાં આવ્યો
* Clash મોડ અને સ્થિતિ સાચવવાનો સપોર્ટ ઉમેરવામાં આવ્યો
* આઉટબાઉન્ડ TLS વિકલ્પો માટે TLS ECH અને uTLS સપોર્ટ ઉમેરવામાં આવ્યો
* આંતરિક simple-obfs અને v2ray-plugin ઉમેરવામાં આવ્યાં
* ShadowsocksR આઉટબાઉન્ડ ઉમેરવામાં આવ્યું
* VLESS આઉટબાઉન્ડ અને XUDP ઉમેરવામાં આવ્યાં
* Hysteria TCP હૅન્ડશેકના જવાબની રાહ જોવાનું બંધ કરવામાં આવ્યું
* બધાં ઇનબાઉન્ડ માટે V2Ray mux સપોર્ટ ઉમેરવામાં આવ્યો
* VMess માટે XUDP સપોર્ટ ઉમેરવામાં આવ્યો
* WebSocket રાઇટર સુધારવામાં આવ્યું
* tproxyમાં જવાબ લખવાની રીત સુધારવામાં આવી
* Windowsમાં એકથી વધુ નેટવર્ક ઇન્ટરફેસ પર DNS રિઝૉલ્યુશનની સામાન્ય વર્તણૂકને કારણે DNS લીક થવાની સમસ્યા ફિક્સ કરવામાં આવી
* sniff_timeout લિસન વિકલ્પ ઉમેરવામાં આવ્યો
* tun માટે કસ્ટમ રૂટ સપોર્ટ ઉમેરવામાં આવ્યો
* WireGuard માટે રિઝર્વ કરેલા બાઇટ્સ જાતે સેટ કરવાનો વિકલ્પ ઉમેરવામાં આવ્યો
* bind_addressને ipv4 અને ipv6માં વહેંચવામાં આવ્યું
* ShadowTLS v1 અને v2 સપોર્ટ ઉમેરવામાં આવ્યો

#### 1.1-rc1

* h2 સર્વર માટે TLS કન્ફિગરેશન ફિક્સ કરવામાં આવ્યું
* Shadowsocks મલ્ટિ-યુઝર ઇનબાઉન્ડમાં ખોટી મેથડ આપતાં થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* UDP પર લિસન કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* macOS પર અમાન્ય પૅકેટ તપાસવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.1-beta18

* ShadowTLS સર્વરને સક્રિય પ્રોબ સામે વધુ સારી સુરક્ષા આપવામાં આવી **1**

**1**:

`fallback_after` વિકલ્પ દૂર કરવામાં આવ્યો છે.

#### 1.1-beta17

* ShadowTLS સર્વર ફિક્સ કરવામાં આવ્યું **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after)
વિકલ્પ ઉમેરવામાં આવ્યો છે.

#### 1.0.7

* નવી x/h2 ડેડલાઇન માટે સપોર્ટ ઉમેરવામાં આવ્યો
* કૉપી પાઇપ ફિક્સ કરવામાં આવી
* xplus પૅકેટ ડિક્રિપ્ટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* macOS Ventura પર પ્રોસેસનું નામ મૅચ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* smux કીપ-અલાઇવ ફિક્સ કરવામાં આવ્યું
* VMess રિક્વેસ્ટ બફર ફિક્સ કરવામાં આવ્યું
* h2c ટ્રાન્સપોર્ટ ફિક્સ કરવામાં આવ્યો
* Tor GeoIP ફિક્સ કરવામાં આવ્યું
* mux ક્લાયન્ટ માટે UDP કનેક્ટ ફિક્સ કરવામાં આવ્યું
* ડિફૉલ્ટ DNS ટ્રાન્સપોર્ટ વ્યૂહરચના ફિક્સ કરવામાં આવી

#### 1.1-beta16

* ShadowTLS સર્વરમાં સુધારો કરવામાં આવ્યો
* ડિફૉલ્ટ DNS ટ્રાન્સપોર્ટ વ્યૂહરચના ફિક્સ કરવામાં આવી
* uTLSને v1.2.0 પર અપડેટ કરવામાં આવ્યું

#### 1.1-beta15

* નવી x/h2 ડેડલાઇન માટે સપોર્ટ ઉમેરવામાં આવ્યો
* mux ક્લાયન્ટ માટે UDP કનેક્ટ ફિક્સ કરવામાં આવ્યું
* DNS બફર ફિક્સ કરવામાં આવ્યું
* QUIC DNSમાં ફરી પ્રયાસ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* TLS કન્ફિગરેશન બનાવવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* WebSocket ALPN ફિક્સ કરવામાં આવ્યું
* Tor GeoIP ફિક્સ કરવામાં આવ્યું

#### 1.1-beta14

* Hysteria ઇનબાઉન્ડ માટે એકથી વધુ વપરાશકર્તાનો સપોર્ટ ઉમેરવામાં આવ્યો **1**
* સ્ટાન્ડર્ડ gRPC માટે કસ્ટમ TLS ક્લાયન્ટ સપોર્ટ ઉમેરવામાં આવ્યો
* smux કીપ-અલાઇવ ફિક્સ કરવામાં આવ્યું
* VMess રિક્વેસ્ટ બફર ફિક્સ કરવામાં આવ્યું
* લોકલ DNS સર્વરની ડિફૉલ્ટ વર્તણૂક ફિક્સ કરવામાં આવી
* h2c ટ્રાન્સપોર્ટ ફિક્સ કરવામાં આવ્યો

*1*:

`auth` અને `auth_str` ફીલ્ડ્સની જગ્યાએ હવે `users` ફીલ્ડ છે.

#### 1.1-beta13

* WireGuard આઉટબાઉન્ડ માટે વર્કરની સંખ્યા જાતે નક્કી કરવાનો વિકલ્પ ઉમેરવામાં આવ્યો
* bind_addressને ipv4 અને ipv6માં વહેંચવામાં આવ્યું
* WFPનું નિયંત્રણ સ્ટ્રિક્ટ રૂટમાં ખસેડવામાં આવ્યું
* WireGuard આઉટબાઉન્ડ બંધ કરતી વખતે થતો પૅનિક ફિક્સ કરવામાં આવ્યો
* macOS Ventura પર પ્રોસેસનું નામ મૅચ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* QUIC કનેક્શનના સ્થાનાંતરણની સમસ્યા ફિક્સ કરવામાં આવી (@HyNetwork દ્વારા)
* QUIC ક્લાયન્ટનું SNI હૅન્ડલ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી (@HyNetwork દ્વારા)

#### 1.1-beta12

* uTLS કન્ફિગરેશન ફિક્સ કરવામાં આવ્યું
* quic-goને v0.30.0 પર અપડેટ કરવામાં આવ્યું
* cloudflare-tlsને go1.18.7 પર અપડેટ કરવામાં આવ્યું

#### 1.1-beta11

* WireGuard માટે રિઝર્વ કરેલા બાઇટ્સ જાતે સેટ કરવાનો વિકલ્પ ઉમેરવામાં આવ્યો
* ShadowTLS v2 ફિક્સ કરવામાં આવ્યું
* h3 DNS ટ્રાન્સપોર્ટ ફિક્સ કરવામાં આવ્યો
* કૉપી પાઇપ ફિક્સ કરવામાં આવી
* xplus પૅકેટ ડિક્રિપ્ટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* V2Ray API ફિક્સ કરવામાં આવી
* નેટવર્ક ન હોવાની ભૂલ છુપાવવામાં આવી
* લોકલ DNS ટ્રાન્સપોર્ટમાં સુધારો કરવામાં આવ્યો

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) લિસન વિકલ્પ ઉમેરવામાં આવ્યો
* tun માટે [કસ્ટમ રૂટ](/configuration/inbound/tun#inet4_route_address) સપોર્ટ ઉમેરવામાં આવ્યો **1**
* ઇન્ટરફેસ મૉનિટર ફિક્સ કરવામાં આવ્યું
* WebSocket હેડરૂમ ફિક્સ કરવામાં આવ્યું
* uTLS હૅન્ડશેક ફિક્સ કરવામાં આવ્યો
* SSH આઉટબાઉન્ડ ફિક્સ કરવામાં આવ્યું
* ટુકડાઓમાં વહેંચાયેલો QUIC ClientHello સ્નિફ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* Hysteria માટે DF ફિક્સ કરવામાં આવ્યું
* naiveમાં ઓવરફ્લોની સમસ્યા ફિક્સ કરવામાં આવી
* UDP કનેક્ટ કરતાં પહેલાં ગંતવ્ય તપાસવામાં આવે છે
* uTLSને v1.1.5 પર અપડેટ કરવામાં આવ્યું
* tfo-goને v2.0.2 પર અપડેટ કરવામાં આવ્યું
* fsnotifyને v1.6.0 પર અપડેટ કરવામાં આવ્યું
* grpcને v1.50.1 પર અપડેટ કરવામાં આવ્યું

*1*:

Windows પર `strict_route` દૂર કરવામાં આવ્યું છે.

#### 1.0.6

* SSH આઉટબાઉન્ડ ફિક્સ કરવામાં આવ્યું
* ટુકડાઓમાં વહેંચાયેલો QUIC ClientHello સ્નિફ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* naiveમાં ઓવરફ્લોની સમસ્યા ફિક્સ કરવામાં આવી
* UDP કનેક્ટ કરતાં પહેલાં ગંતવ્ય તપાસવામાં આવે છે

#### 1.1-beta9

* Windows રૂટ ફિક્સ કરવામાં આવ્યો **1**
* [V2Ray આંકડાની API](/configuration/experimental/v2ray-api/) ઉમેરવામાં આવી
* ShadowTLS v2 સપોર્ટ ઉમેરવામાં આવ્યો **2**
* ફિક્સ અને સુધારાઓ

**1**:

* Windowsમાં [એકથી વધુ નેટવર્ક ઇન્ટરફેસ પર DNS રિઝૉલ્યુશનની સામાન્ય વર્તણૂક](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29)ને કારણે DNS લીક થવાની સમસ્યા ફિક્સ કરવામાં આવી
* શરૂ કે બંધ કરતી વખતે Windows DNS કૅશ સાફ કરવામાં આવે છે

**2**:

[ShadowTLS ઇનબાઉન્ડ](/configuration/inbound/shadowtls#version) અને
[ShadowTLS આઉટબાઉન્ડ](/configuration/outbound/shadowtls#version) જુઓ

#### 1.1-beta8

* બંધ કરતી વખતે લીક થવાની સમસ્યા ફિક્સ કરવામાં આવી
* WebSocket રાઇટર સુધારવામાં આવ્યું
* tproxyમાં જવાબ લખવાની રીત સુધારવામાં આવી
* 4in6ની પ્રક્રિયામાં સુધારો કરવામાં આવ્યો
* Shadowsocks પ્લગ-ઇન ફિક્સ કરવામાં આવ્યા
* ટ્રાન્સપોર્ટ કનેક્શનમાં સ્રોત ઍડ્રેસ ખૂટતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* FQDN સાથે SOCKS5 આઉટબાઉન્ડ કનેક્શનની સમસ્યા ફિક્સ કરવામાં આવી
* grpc-goમાંથી સ્રોત ઍડ્રેસ વાંચવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.0.5

* ટ્રાન્સપોર્ટ કનેક્શનમાં સ્રોત ઍડ્રેસ ખૂટતું હોવાની સમસ્યા ફિક્સ કરવામાં આવી
* FQDN સાથે SOCKS5 આઉટબાઉન્ડ કનેક્શનની સમસ્યા ફિક્સ કરવામાં આવી
* grpc-goમાંથી સ્રોત ઍડ્રેસ વાંચવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.1-beta7

* VMess ઇનબાઉન્ડ માટે V2Ray mux અને XUDP સપોર્ટ ઉમેરવામાં આવ્યો
* VMess આઉટબાઉન્ડ માટે XUDP સપોર્ટ ઉમેરવામાં આવ્યો
* ડાયરેક્ટ આઉટબાઉન્ડ પર DF ડિફૉલ્ટ રીતે અક્ષમ કરવામાં આવ્યું
* 1.1-beta6ના બગ ફિક્સ કરવામાં આવ્યા

#### 1.1-beta6

* [URLTest આઉટબાઉન્ડ](/configuration/outbound/urltest/) ઉમેરવામાં આવ્યું
* 1.1-beta5ના બગ ફિક્સ કરવામાં આવ્યા

#### 1.1-beta5

* version કમાન્ડમાં ટૅગ દર્શાવવામાં આવે છે
* Clashના helloને બાહ્ય UI પર રિડાયરેક્ટ કરવામાં આવ્યું
* ShadowsocksRનું અમલીકરણ Clashમાં ખસેડવામાં આવ્યું
* gVisor વૈકલ્પિક બનાવવામાં આવ્યું **1**
* miekg/dns વાપરવા માટે આંતરિક રચના બદલવામાં આવી
* બાઇન્ડ કંટ્રોલની આંતરિક રચના બદલવામાં આવી
* go1.18 પર બિલ્ડ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* Clashમાં store-selected ફિક્સ કરવામાં આવ્યું
* gRPC કનેક્શન બંધ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* પોર્ટના નિયમનું મૅચિંગ લૉજિક ફિક્સ કરવામાં આવ્યું
* Clash APIમાં પ્રોક્સીનો પ્રકાર ફિક્સ કરવામાં આવ્યો

*1*:

બિલ્ડ ટૅગ `no_gvisor`ની જગ્યાએ હવે `with_gvisor` વપરાય છે.

ડિફૉલ્ટ tun સ્ટૅક બદલીને system કરવામાં આવ્યો છે.

#### 1.0.4

* gRPC કનેક્શન બંધ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* પોર્ટના નિયમનું મૅચિંગ લૉજિક ફિક્સ કરવામાં આવ્યું
* Clash APIમાં પ્રોક્સીનો પ્રકાર ફિક્સ કરવામાં આવ્યો

#### 1.1-beta4

* આંતરિક simple-obfs અને v2ray-plugin [Shadowsocks પ્લગ-ઇન](/configuration/outbound/shadowsocks#plugin) ઉમેરવામાં આવ્યા
* [ShadowsocksR આઉટબાઉન્ડ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) ઉમેરવામાં આવ્યું
* [VLESS આઉટબાઉન્ડ અને XUDP](/configuration/outbound/vless/) ઉમેરવામાં આવ્યાં
* Hysteria TCP હૅન્ડશેકના જવાબની રાહ જોવાનું બંધ કરવામાં આવ્યું
* SOCKS4 ક્લાયન્ટ ફિક્સ કરવામાં આવ્યું
* Hysteria ઇનબાઉન્ડ ફિક્સ કરવામાં આવ્યું
* એકસાથે લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.0.3

* SOCKS4 ક્લાયન્ટ ફિક્સ કરવામાં આવ્યું
* Hysteria ઇનબાઉન્ડ ફિક્સ કરવામાં આવ્યું
* એકસાથે લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.1-beta3

* HTTP/2 ક્લાયન્ટમાં કસ્ટમ TLS ક્લાયન્ટ વાપરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* 1.1-beta2ના બગ ફિક્સ કરવામાં આવ્યા

#### 1.1-beta2

* Clash મોડ અને સ્થિતિ સાચવવાનો સપોર્ટ ઉમેરવામાં આવ્યો **1**
* આઉટબાઉન્ડ TLS વિકલ્પો માટે TLS ECH અને uTLS સપોર્ટ ઉમેરવામાં આવ્યો **2**
* SOCKS4 રિક્વેસ્ટ ફિક્સ કરવામાં આવી
* ખાલી DNS પરિણામની પ્રક્રિયામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

*1*:

હવે Clash API દ્વારા મોડ બદલવા અને `store-selected` માટે સપોર્ટ છે.
[પ્રાયોગિક સુવિધાઓ](/configuration/experimental/) જુઓ.

*2*:

ECH (Encrypted Client Hello) એ TLS એક્સટેન્શન છે જે ક્લાયન્ટને તેના ClientHello મેસેજનો પહેલો ભાગ એન્ક્રિપ્ટ કરવા
દે છે. [TLS#ECH](/configuration/shared/tls/#ech-ફીલ્ડ્સ-ech-fields) જુઓ.

uTLS એ “crypto/tls”નું ફોર્ક છે જે ClientHello ફિંગરપ્રિન્ટિંગ સામે રક્ષણ આપે છે.
[TLS#uTLS](/configuration/shared/tls#utls) જુઓ.

#### 1.0.2

* SOCKS4 રિક્વેસ્ટ ફિક્સ કરવામાં આવી
* ખાલી DNS પરિણામની પ્રક્રિયામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.1-beta1

* Android VPNService સાથે ઉપયોગ કરવાનો સપોર્ટ ઉમેરવામાં આવ્યો **1**
* WireGuard આઉટબાઉન્ડ માટે tun સપોર્ટ ઉમેરવામાં આવ્યો **2**
* સિસ્ટમ tun સ્ટૅક ઉમેરવામાં આવ્યો **3**
* કન્ફિગરેશન માટે ટિપ્પણી ફિલ્ટર ઉમેરવામાં આવ્યું **4**
* પ્રોક્સી પ્રોટોકોલ હેડર વૈકલ્પિક રાખવાનો વિકલ્પ ઉમેરવામાં આવ્યો
* smux માટે હાફ-ક્લોઝ સુવિધા ઉમેરવામાં આવી
* UDP DF ડિફૉલ્ટ રીતે સેટ કરવામાં આવ્યું **5**
* tunનું ડિફૉલ્ટ MTU 9000 સેટ કરવામાં આવ્યું
* gVisorને 20220905.0 પર અપડેટ કરવામાં આવ્યું

*1*:

અગાઉનાં વર્ઝનમાં tun સક્ષમ હોય ત્યારે Android VPN કામ કરતું ન હતું.

હવે VPN પર tun અને tun પર VPN વાપરવા માટે સપોર્ટ છે. [Tun ઇનબાઉન્ડ](/configuration/inbound/tun#auto_route) જુઓ.

*2*:

અગાઉની રિલીઝમાં WireGuard આઉટબાઉન્ડ ઓછું પ્રદર્શન આપતા gVisor વર્ચ્યુઅલ ઇન્ટરફેસ પર આધાર રાખતું હતું.

સિસ્ટમ ઇન્ટરફેસને આપમેળે સપોર્ટ કરીને તે wireguard-go જેટલું જ પ્રદર્શન આપે છે.

*3*:

તે gVisor પર આધાર રાખતું નથી અને કેટલાક સંજોગોમાં વધુ સારું પ્રદર્શન આપે છે.

તેની સુસંગતતા ઓછી છે અને કદાચ કેટલાક વાતાવરણમાં તે ઉપલબ્ધ ન હોય.

*4*:

હવે ટિપ્પણીઓ ધરાવતી JSON કન્ફિગરેશન ફાઇલો પણ સપોર્ટેડ છે.

*5*:

UDP ફ્રૅગમેન્ટેશન હવે ડિફૉલ્ટ રીતે બ્લૉક કરવામાં આવે છે.

shadowsocks-libev, shadowsocks-rust અને quic-go સહિત બધા જ ડિફૉલ્ટ રીતે સેગમેન્ટેશન અક્ષમ રાખે છે.

[ડાયલ ફીલ્ડ્સ](/configuration/shared/dial#udp_fragment) અને
[લિસન ફીલ્ડ્સ](/configuration/shared/listen#udp_fragment) જુઓ.

#### 1.0.1

* ip_cidrમાં 4in6 ઍડ્રેસ મૅચ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* Clash APIમાં લૉગ લેવલના ફૉર્મૅટની ભૂલ ફિક્સ કરવામાં આવી
* Clash APIમાં અજાણ્યા પ્રોક્સી પ્રકારની સમસ્યા ફિક્સ કરવામાં આવી

#### 1.0

* WireGuard ફરી કનેક્ટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* naive ઇનબાઉન્ડ ફિક્સ કરવામાં આવ્યું
* JSON ફૉર્મૅટની ભૂલનો સંદેશ ફિક્સ કરવામાં આવ્યો
* VMess ટર્મિનેશન સિગ્નલની પ્રક્રિયામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* Hysteria સ્ટ્રીમની ભૂલ ફિક્સ કરવામાં આવી
* proxyproto નિષ્ફળ જાય ત્યારે લિસનર બંધ થવાની સમસ્યા ફિક્સ કરવામાં આવી

#### 1.0-rc1

* લૉગમાં ટાઇમસ્ટૅમ્પ લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* શૂન્ય લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* ડાયરેક્ટ આઉટબાઉન્ડમાં સમાંતર ડાયલ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* Trojan UDPમાં લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* DNS રૂટિંગ ફિક્સ કરવામાં આવ્યું
* geosite માટે ઍટ્રિબ્યૂટ સપોર્ટ ઉમેરવામાં આવ્યો
* [ડાયલ ફીલ્ડ્સ](/configuration/shared/dial/)નું દસ્તાવેજીકરણ અપડેટ કરવામાં આવ્યું

#### 1.0-beta3

* [એકબીજા સાથે જોડાયેલાં ઇનબાઉન્ડ](/configuration/shared/listen#detour) માટે સપોર્ટ ઉમેરવામાં આવ્યો
* process_path નિયમ આઇટમ ઉમેરવામાં આવી
* macOS પર રિડાયરેક્ટ સપોર્ટ ઉમેરવામાં આવ્યો
* ShadowTLS માટે [ઇનબાઉન્ડ](/configuration/inbound/shadowtls/), [આઉટબાઉન્ડ](/configuration/outbound/shadowtls/) અને [ઉદાહરણો](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) ઉમેરવામાં આવ્યાં
* ડિવાઇસના માલિક સિવાયના વપરાશકર્તાઓ માટે Android પૅકેજ શોધવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* socksaddrના પ્રકારની શરત ફિક્સ કરવામાં આવી
* smux સેશનની સ્થિતિ ફિક્સ કરવામાં આવી
* ઇનબાઉન્ડ અને આઉટબાઉન્ડનું દસ્તાવેજીકરણ ફરીથી ગોઠવવામાં આવ્યું
* નાના ફિક્સ

#### 1.0-beta2

* [Tun ઇનબાઉન્ડ](/configuration/inbound/tun#strict_route) માટે strict_route વિકલ્પ ઉમેરવામાં આવ્યો
* [VMess આઉટબાઉન્ડ](/configuration/outbound/vmess/#packet_encoding) માટે packetaddr સપોર્ટ ઉમેરવામાં આવ્યો
* વધુ સારું પ્રદર્શન આપતું વૈકલ્પિક gRPC અમલીકરણ ઉમેરવામાં આવ્યું
* [Docker ઇમેજ](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) ઉમેરવામાં આવી
* સ્નિફિંગ વખતે ગંતવ્ય ઓવરરાઇડ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

#### 1.0-beta1

* પ્રથમ રિલીઝ

##### 2022/08/26

* Linux પર IPv6 રૂટ ફિક્સ કરવામાં આવ્યો
* DNS મેસેજ વાંચવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

##### 2022/08/25

* TLS સક્ષમ હોય ત્યારે VMess હવે autoને બદલે zero વાપરે છે
* ALPN માટે Trojan ફૉલબૅક ઉમેરવામાં આવ્યો
* ip_cidr નિયમ સુધારવામાં આવ્યો
* bind_addressનું ફૉર્મૅટ ફિક્સ કરવામાં આવ્યું
* કમ્પ્રેસ કરેલા રિસ્પૉન્સ સાથે HTTP પ્રોક્સીમાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* કનેક્શન રૂટ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

##### 2022/08/24

* naive પૅડિંગ ફિક્સ કરવામાં આવ્યું
* Unix સર્ચ પાથ ફિક્સ કરવામાં આવ્યો
* નૉન-ડુપ્લેક્સ કનેક્શન બંધ કરવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* ACME EAB સપોર્ટ ઉમેરવામાં આવ્યો
* Windows પર વહેલું બંધ થવાની સમસ્યા ફિક્સ કરવામાં આવી અને બધી ભૂલો હૅન્ડલ કરવામાં આવે છે
* દસ્તાવેજોનો પ્રારંભિક zh-CN અનુવાદ

##### 2022/08/23

* VMess અને Trojan માટે [V2Ray ટ્રાન્સપોર્ટ](/configuration/shared/v2ray-transport/) સપોર્ટ ઉમેરવામાં આવ્યો
* Naive ઇનબાઉન્ડમાં સાદી HTTP રિક્વેસ્ટની મંજૂરી આપવામાં આવી (હવે તે nginx સાથે વાપરી શકાય છે)
* પ્રોક્સી પ્રોટોકોલ સપોર્ટ ઉમેરવામાં આવ્યો
* શરૂ થયા પછી મેમરી ખાલી કરવામાં આવે છે
* HTTP રિક્વેસ્ટમાં X-Forward-For પાર્સ કરવામાં આવે છે
* SIGHUP સિગ્નલ હૅન્ડલ કરવામાં આવે છે

##### 2022/08/22

* દરેક [DNS સર્વર](/configuration/dns/server/) માટે વ્યૂહરચનાનું સેટિંગ ઉમેરવામાં આવ્યું
* આઉટબાઉન્ડ વિકલ્પોમાં બાઇન્ડ ઍડ્રેસ ઉમેરવામાં આવ્યું

##### 2022/08/21

* [Tor આઉટબાઉન્ડ](/configuration/outbound/tor/) ઉમેરવામાં આવ્યું
* [SSH આઉટબાઉન્ડ](/configuration/outbound/ssh/) ઉમેરવામાં આવ્યું

##### 2022/08/20

* ip-in-fqdn socksaddrને અનરૅપ કરવાનો પ્રયાસ કરવામાં આવે છે
* Android 12 પર પૅકેજ વાંચવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* કેટલાંક Android ડિવાઇસ પર રૂટની સમસ્યા ફિક્સ કરવામાં આવી
* Linux પર પ્રોસેસ શોધવાની રીતમાં સુધારો કરવામાં આવ્યો
* SOCKS5 યુઝરનેમ અને પાસવર્ડ પ્રમાણીકરણની રિક્વેસ્ટ લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* પ્રાઇવેટ ગંતવ્ય ધરાવતાં કનેક્શનને ઇન્ટરફેસ સાથે બાઇન્ડ કરવાનું ટાળવામાં આવે છે
* [Trojan કનેક્શન ફૉલબૅક](/configuration/inbound/trojan#fallback) ઉમેરવામાં આવ્યો

##### 2022/08/19

* Hysteria [ઇનબાઉન્ડ](/configuration/inbound/hysteria/) અને [આઉટબાઉન્ડ](/configuration/outbound/hysteria/) ઉમેરવામાં આવ્યાં
* [ACME TLS પ્રમાણપત્ર જારી કરવાની સુવિધા](/configuration/shared/tls/) ઉમેરવામાં આવી
* stdinમાંથી કન્ફિગરેશન વાંચવાની સુવિધા ઉમેરવામાં આવી (-c stdin)
* gVisorને 20220815.0 પર અપડેટ કરવામાં આવ્યું

##### 2022/08/18

* lwIP સ્ટૅક વડે પ્રોસેસ શોધવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી
* Shadowsocks સર્વર પર થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* Darwin tun પર થતો ક્રૅશ ફિક્સ કરવામાં આવ્યો
* ફાઇલમાં લૉગ લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

##### 2022/08/17

* અસિંક્રોનસ DNS ટ્રાન્સપોર્ટમાં સુધારો કરવામાં આવ્યો

##### 2022/08/16

* ip_version (રૂટ/DNS) નિયમ આઇટમ ઉમેરવામાં આવી
* [WireGuard](/configuration/outbound/wireguard/) આઉટબાઉન્ડ ઉમેરવામાં આવ્યું

##### 2022/08/15

* [Tun](/configuration/inbound/tun/) રૂટિંગમાં uid, Android વપરાશકર્તા અને પૅકેજના નિયમો માટે સપોર્ટ ઉમેરવામાં આવ્યો.

##### 2022/08/13

* DNSમાં એકસાથે લખવામાં થતી સમસ્યા ફિક્સ કરવામાં આવી

##### 2022/08/12

* પ્રદર્શનમાં સુધારાઓ
* [SOCKS](/configuration/outbound/socks/) આઉટબાઉન્ડ માટે UoT વિકલ્પ ઉમેરવામાં આવ્યો

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) આઉટબાઉન્ડ માટે UoT વિકલ્પ ઉમેરવામાં આવ્યો અને બધાં ઇનબાઉન્ડ માટે UoT સપોર્ટ ઉમેરવામાં આવ્યો

##### 2022/08/10

* બધી સુવિધાઓ ધરાવતું [Naive](/configuration/inbound/naive/) ઇનબાઉન્ડ ઉમેરવામાં આવ્યું
* ડિફૉલ્ટ DNS સર્વર વિકલ્પ ફિક્સ કરવામાં આવ્યો [#9] (iKirby દ્વારા)

##### 2022/08/09

આ પહેલાં ફેરફારોની કોઈ નોંધ નથી.

[#9]: https://github.com/SagerNet/sing-box/pull/9
