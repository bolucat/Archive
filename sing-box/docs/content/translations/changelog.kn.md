---
title: ಬದಲಾವಣೆಗಳ ಪಟ್ಟಿ
---

#### 1.15.0-beta.1

* IKEv2 ಕ್ಲೈಂಟ್ ಮತ್ತು ಸರ್ವರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* MASQUE ಕ್ಲೈಂಟ್‌ನ ಪರಸ್ಪರ ಕಾರ್ಯನಿರ್ವಹಣೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [IKEv2 ಕ್ಲೈಂಟ್](/configuration/endpoint/ikev2-client/) ಮತ್ತು [IKEv2 ಸರ್ವರ್](/configuration/endpoint/ikev2-server/) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳು IKEv2/IPsec VPN ಬೆಂಬಲ ನೀಡುತ್ತವೆ. ಹೊಸ [IKEv2 DNS ಸರ್ವರ್](/configuration/dns/server/ikev2/) VPN ಸರ್ವರ್ ಒದಗಿಸುವ DNS ಸೆಟ್ಟಿಂಗ್‌ಗಳನ್ನು ಬಳಸುತ್ತದೆ.

**2**:

[MASQUE ಕ್ಲೈಂಟ್](/configuration/endpoint/masque-client/) ಈಗ ಹೆಚ್ಚಿನ ಸರ್ವರ್‌ಗಳ ಜೊತೆ ಕಾರ್ಯನಿರ್ವಹಿಸಲು ಸ್ಥಿರ ಟನಲ್ ವಿಳಾಸಗಳು ಮತ್ತು ಹೊಸ ಪ್ರೋಟೋಕಾಲ್ ಆಯ್ಕೆಗಳನ್ನು ಬೆಂಬಲಿಸುತ್ತದೆ.

#### 1.15.0-alpha.18

* Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ ಮರುದೃಢೀಕರಣದ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಈಗ ನೀವು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳ ಮೂಲಕ, Dashboard ಮೂಲಕ ಅಥವಾ `sing-box api tailscale reauthenticate` ಬಳಸಿ ಲಾಗ್ ಔಟ್ ಮಾಡದೆಯೇ [Tailscale](/configuration/endpoint/tailscale/) ಎಂಡ್‌ಪಾಯಿಂಟ್ ಅನ್ನು ಮರುದೃಢೀಕರಿಸಬಹುದು.

#### 1.14.9

* iOS/tvOS: App Store ಬಿಲ್ಡ್‌ಗಳಲ್ಲಿ `tun.loopback_address` ಅನ್ನು ತಿರಸ್ಕರಿಸಲಾಗುತ್ತದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.17

* tailscale ಅನ್ನು v1.106.3 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.8

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.16

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.15

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.14

* go1.25 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **1**
* Linux ಡೆಸ್ಕ್‌ಟಾಪ್ ಕ್ಲೈಂಟ್ ಪ್ಯಾಕೇಜ್ ಮತ್ತು CLI ಪ್ಯಾಕೇಜ್ ನಡುವಿನ ಸಂಘರ್ಷವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **2**
* quic-go ಅನ್ನು v0.66.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* tailscale ಅನ್ನು v1.106.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.15.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.26.11 ಅಗತ್ಯವಿದೆ.

**2**:

Linux [ಡೆಸ್ಕ್‌ಟಾಪ್ ಕ್ಲೈಂಟ್](/clients/desktop/) (`SFL`) ಪ್ಯಾಕೇಜ್‌ನ ಹೆಸರನ್ನು `sing-box` ನಿಂದ `sfl` ಗೆ ಬದಲಾಯಿಸಲಾಗಿದೆ. ಇದು ಇನ್ನು ಮುಂದೆ `/usr/bin/sing-box` ಅನ್ನು ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡುವುದಿಲ್ಲ. ಪ್ರಸ್ತುತ SFL ಬಳಕೆದಾರರು ಹೊಸ ಪ್ಯಾಕೇಜ್ ಅನ್ನು ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡುವ ಮೊದಲು ಹಳೆಯ `sing-box` ಪ್ಯಾಕೇಜ್ ಅನ್ನು ಒಮ್ಮೆ ತೆಗೆದುಹಾಕಬೇಕು (`/var/lib/sing-box-daemon` ನಲ್ಲಿರುವ ಡೀಮನ್ ಡೇಟಾ ಉಳಿಯುತ್ತದೆ).

#### 1.14.5

* NaiveProxy ಅನ್ನು 154.0.8037.49-2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Linux ಡೆಸ್ಕ್‌ಟಾಪ್ ಕ್ಲೈಂಟ್ ಪ್ಯಾಕೇಜ್ ಮತ್ತು CLI ಪ್ಯಾಕೇಜ್ ನಡುವಿನ ಸಂಘರ್ಷವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Linux [ಡೆಸ್ಕ್‌ಟಾಪ್ ಕ್ಲೈಂಟ್](/clients/desktop/) (`SFL`) ಪ್ಯಾಕೇಜ್‌ನ ಹೆಸರನ್ನು `sing-box` ನಿಂದ `sfl` ಗೆ ಬದಲಾಯಿಸಲಾಗಿದೆ. ಇದು ಇನ್ನು ಮುಂದೆ `/usr/bin/sing-box` ಅನ್ನು ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡುವುದಿಲ್ಲ. ಪ್ರಸ್ತುತ SFL ಬಳಕೆದಾರರು ಹೊಸ ಪ್ಯಾಕೇಜ್ ಅನ್ನು ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡುವ ಮೊದಲು ಹಳೆಯ `sing-box` ಪ್ಯಾಕೇಜ್ ಅನ್ನು ಒಮ್ಮೆ ತೆಗೆದುಹಾಕಬೇಕು (`/var/lib/sing-box-daemon` ನಲ್ಲಿರುವ ಡೀಮನ್ ಡೇಟಾ ಉಳಿಯುತ್ತದೆ).

#### 1.15.0-alpha.13

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.12

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.10

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.9

* NaiveProxy ಅನ್ನು 154.0.8037.49-2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.8

* `dns_server_address` ಮತ್ತು `dns_search_domain` ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

DNS ಸರ್ವರ್‌ಗಳು ಸಿಸ್ಟಂ, DHCP ಅಥವಾ VPN ನಿಂದ ಪಡೆಯುವ ಸರ್ವರ್ ವಿಳಾಸಗಳು ಮತ್ತು ಹುಡುಕಾಟದ ಡೊಮೇನ್‌ಗಳನ್ನು ಹೊಂದಿಸಿ.

[ರೂಟ್ ನಿಯಮ](/configuration/route/rule/#dns_server_address) ಮತ್ತು [DNS ನಿಯಮ](/configuration/dns/rule/#dns_server_address) ನೋಡಿ.

#### 1.14.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.7

* MASQUE ಕ್ಲೈಂಟ್ ಮತ್ತು ಸರ್ವರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* HTTP ಪ್ರಾಕ್ಸಿಗೆ HTTP/2, HTTP/3 ಮತ್ತು UDP ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* TLS ಗೆ ಸಂಪೂರ್ಣ ಪ್ರಮಾಣಪತ್ರವನ್ನು ಪಿನ್ ಮಾಡುವ ಸೌಲಭ್ಯ ಸೇರಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [MASQUE ಕ್ಲೈಂಟ್](/configuration/endpoint/masque-client/) ಮತ್ತು [MASQUE ಸರ್ವರ್](/configuration/endpoint/masque-server/) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳು HTTP ಮೂಲಕ IP ಪ್ರಾಕ್ಸಿ ಸೇವೆ (CONNECT-IP) ಒದಗಿಸುತ್ತವೆ. ಇವು HTTP/1.1, HTTP/2 ಮತ್ತು HTTP/3, ವಿಳಾಸ ಹಂಚಿಕೆ ಮತ್ತು ರೂಟ್ ಪ್ರಕಟಣೆಯನ್ನು ಬೆಂಬಲಿಸುತ್ತವೆ. ಇವು ಆಂತರಿಕ ನೆಟ್‌ವರ್ಕ್ ಸ್ಟ್ಯಾಕ್ ಅಥವಾ ಸಿಸ್ಟಂ TUN ಇಂಟರ್‌ಫೇಸ್ ಅನ್ನು ಬಳಸಬಹುದು.

**2**:

HTTP ಪ್ರಾಕ್ಸಿ ಅನುಷ್ಠಾನವನ್ನು ಮರುಬರೆಯಲಾಗಿದೆ. HTTP ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ HTTP/2, HTTP/3 ಮತ್ತು CONNECT-UDP ಮೂಲಕ UDP ಪ್ರಾಕ್ಸಿ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ.

HTTP ಔಟ್‌ಬೌಂಡ್‌ಗಳು ಈಗ ಡೀಫಾಲ್ಟ್ ಆಗಿ HTTP/2 ಬಳಸುತ್ತವೆ ಮತ್ತು ಅಗತ್ಯವಿದ್ದರೆ ಸ್ವಯಂಚಾಲಿತವಾಗಿ HTTP/1.1 ಗೆ ಮರಳುತ್ತವೆ. `path` ಅಥವಾ `Host` ಹೆಡರ್ ಬಳಸುವ ಕಾನ್ಫಿಗರೇಶನ್‌ಗಳು HTTP/1.1 ಅನ್ನೇ ಬಳಸುತ್ತವೆ. `version` ಆಯ್ಕೆಯ ಮೂಲಕ HTTP/3 ಸಕ್ರಿಯಗೊಳಿಸಬಹುದು.

“MASQUE VPN” ಎಂಬ ಪದ ಸಾಮಾನ್ಯವಾಗಿ CONNECT-IP ಅನ್ನು ಸೂಚಿಸುತ್ತದೆ. CONNECT ಮತ್ತು CONNECT-UDP ಸಂಯೋಜನೆಯು HTTP ಪ್ರಾಕ್ಸಿ ಸೌಲಭ್ಯದ ವಿಸ್ತರಣೆಯಷ್ಟೇ. IETF ನಲ್ಲಿ CONNECT-UDP ಮತ್ತು CONNECT-IP ಅನ್ನು ಒಟ್ಟಾಗಿ [MASQUE](https://datatracker.ietf.org/wg/masque/about/) ಎಂದು ಕರೆಯಲಾಗುತ್ತದೆ. TCP ಪ್ರಾಕ್ಸಿ ಸೇವೆಗೆ ಬಳಸುವ ಸಾಂಪ್ರದಾಯಿಕ CONNECT ವಿಧಾನವು ಸ್ವತಃ MASQUE ಪ್ರೋಟೋಕಾಲ್ ಅಲ್ಲ.

[HTTP ಇನ್‌ಬೌಂಡ್](/configuration/inbound/http/) ಮತ್ತು [HTTP ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/http/) ನೋಡಿ.

**3**:

ಹೊಸ `certificate_sha256` ಮತ್ತು `client_certificate_sha256` TLS ಆಯ್ಕೆಗಳು ಇಡೀ ಪ್ರಮಾಣಪತ್ರದ SHA-256 ಹ್ಯಾಶ್ ಅನ್ನು ಪಿನ್ ಮಾಡುತ್ತವೆ. ಇವು ಈಗಾಗಲೇ ಇರುವ ಸಾರ್ವಜನಿಕ ಕೀ ಪಿನ್ನಿಂಗ್ ಆಯ್ಕೆಗಳಿಗೆ ಪೂರಕವಾಗಿವೆ.

[TLS](/configuration/shared/tls/) ನೋಡಿ.

#### 1.15.0-alpha.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.5

* Tailcat ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Tailcat](https://github.com/tailscale/tailcat) ಎಂಬುದು Tailscale ನ ನಿಯಂತ್ರಣ ಪದರವಿಲ್ಲದ ಡೇಟಾ ಪದರ. ಇದು DERP ಮೂಲಕ ಆರಂಭವಾಗುವ, NAT ಟ್ರಾವರ್ಸಲ್ ಸೌಲಭ್ಯವಿರುವ ಪಾಯಿಂಟ್-ಟು-ಪಾಯಿಂಟ್ WireGuard ಟನಲ್‌ಗಳನ್ನು ಒಳಗೊಂಡಿದೆ.

[Tailcat ಇನ್‌ಬೌಂಡ್](/configuration/inbound/tailcat/) ಮತ್ತು [Tailcat ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/tailcat/) ನೋಡಿ.

DERP ಸೇವೆಯು ಹೊಸ `verify_client_inbound` ಮತ್ತು `verify_client_key` ಆಯ್ಕೆಗಳ ಮೂಲಕ Tailcat ಕ್ಲೈಂಟ್‌ಗಳನ್ನು ಪರಿಶೀಲಿಸಬಹುದು. [DERP ಸೇವೆ](/configuration/service/derp/#verify_client_inbound) ನೋಡಿ.

#### 1.15.0-alpha.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.15.0-alpha.3

* ಹೊಸ TCP/IP ಸ್ಟ್ಯಾಕ್ ಮೂಲಕ TUN ಕಾರ್ಯಕ್ಷಮತೆಯನ್ನು ಗಣನೀಯವಾಗಿ ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

1.15.0 ರಿಂದ sing-tun ತನ್ನದೇ ಆದ TCP/IP ಸ್ಟ್ಯಾಕ್ ಅನ್ನು ಬಳಸುತ್ತದೆ. ಹಿಂದಿನ ಎಲ್ಲ ಅನುಷ್ಠಾನಗಳಿಗೆ ಹೋಲಿಸಿದರೆ ಗರಿಷ್ಠ ಕಾರ್ಯಕ್ಷಮತೆ, ಶಕ್ತಿ ದಕ್ಷತೆ ಮತ್ತು ಮೆಮೊರಿ ಬಳಕೆಯಲ್ಲಿ ಗಣನೀಯ ಸುಧಾರಣೆಯಾಗಿದೆ. ಇದನ್ನು ಬಳಸಲು `stack` ಆಯ್ಕೆಯನ್ನು ತೆಗೆದುಹಾಕಿ.

`stack` ಆಯ್ಕೆಯನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಇದನ್ನು sing-box 1.17.0 ನಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ. [ವಲಸೆ](/migration/#tun-ಸ್ಟ್ಯಾಕ್-ವಲಸೆ-ಮಾಡಿ-migrate-tun-stack) ನೋಡಿ.

#### 1.15.0-alpha.1

* Android ಗೆ ಸಂಪೂರ್ಣವಾಗಿ ಕಾರ್ಯನಿರ್ವಹಿಸುವ `auto_redirect` ಅನ್ನು ಅಳವಡಿಸಲಾಗಿದೆ **1**
* `on_demand` ಎಂಡ್‌ಪಾಯಿಂಟ್ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ಕ್ಯಾಶ್ ಫೈಲ್‌ಗೆ ಬರೆಯುವಾಗ ಬಫರ್ ಬಳಸುವ ಸೌಲಭ್ಯ ಸೇರಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Android ನಲ್ಲಿ ಈಗ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ನ ರೂಟ್ ಸೇವೆ ಅಥವಾ ರೂಟ್ ಶೆಲ್ ಮೂಲಕ `auto_redirect` ಗೆ ಪೂರ್ಣ ಬೆಂಬಲವಿದೆ.

[TUN](/configuration/inbound/tun/#auto_redirect) ನೋಡಿ.

**2**:

ಅಗತ್ಯವಿದ್ದಾಗ ಎಂಡ್‌ಪಾಯಿಂಟ್‌ನ ಸಂಪರ್ಕವನ್ನು ಕಡಿತಗೊಳಿಸಲು ಅವಕಾಶ ನೀಡಲಾಗಿದೆ.

[WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN ಕ್ಲೈಂಟ್](/configuration/endpoint/openvpn-client/#on_demand) ಮತ್ತು [OpenConnect](/configuration/endpoint/openconnect/#on_demand) ನೋಡಿ.

**3**:

[ಕ್ಯಾಶ್ ಫೈಲ್](/configuration/experimental/cache-file/#buffer_size) ನೋಡಿ.

#### 1.14.0

1.13 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* iOS ಮತ್ತು tvOS ಕ್ಲೈಂಟ್‌ಗಳು ಮತ್ತೆ [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) ನಲ್ಲಿ ಲಭ್ಯವಿವೆ **1**
* OpenVPN ಕ್ಲೈಂಟ್ ಮತ್ತು ಸರ್ವರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* OpenConnect ಕ್ಲೈಂಟ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* Snell ಪ್ರೋಟೋಕಾಲ್‌ಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **4**
* L3 ಫಾರ್ವರ್ಡಿಂಗ್ ಬೆಂಬಲ ಮತ್ತು bridge ಔಟ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ **5**
* ನೆಟ್‌ವರ್ಕ್ ನೇಮ್‌ಸ್ಪೇಸ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **6**
* sing-box API ಸೇವೆ, Dashboard ಮತ್ತು ರಿಮೋಟ್ ನಿಯಂತ್ರಣವನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **7**
* `api` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **8**
* USB/IP ಸೇವೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **9**
* Hysteria Realm ಸೇವೆ ಮತ್ತು Hysteria2 NAT ಟ್ರಾವರ್ಸಲ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **10**
* Hysteria2 ಗೆ Chrome QUIC ಫಿಂಗರ್‌ಪ್ರಿಂಟ್ ಅನುಕರಣೆ, BBR ಪ್ರೊಫೈಲ್, ಯಾದೃಚ್ಛಿಕ ಹಾಪ್ ಮಧ್ಯಂತರ ಮತ್ತು gecko ಮರೆಮಾಚುವಿಕೆ ಸೇರಿಸಲಾಗಿದೆ **11**
* `evaluate` DNS ನಿಯಮ ಕ್ರಿಯೆ, ಪ್ರತಿಕ್ರಿಯೆ ಹೊಂದಾಣಿಕೆ ಕ್ಷೇತ್ರಗಳು ಮತ್ತು DNS ಪ್ರತಿಕ್ರಿಯೆಗಳ ಸಮಾನಾಂತರ ಮೌಲ್ಯಮಾಪನ ಸೇರಿಸಲಾಗಿದೆ **12**
* `ip_version` ಮತ್ತು `query_type` ಈಗ ಆಂತರಿಕ DNS ಹುಡುಕಾಟಗಳಿಗೂ ಅನ್ವಯಿಸುತ್ತವೆ **13**
* ನಿಯಮ ಸೆಟ್ ಹೊಂದಾಣಿಕೆಯ ಅಸ್ಪಷ್ಟ ನಿಯಮಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **14**
* ಆಪ್ಟಿಮಿಸ್ಟಿಕ್ DNS ಕ್ಯಾಶ್ ಸೇರಿಸಲಾಗಿದೆ **15**
* DNS ಕ್ವೆರಿ ಟೈಮ್‌ಔಟ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **16**
* mDNS DNS ಸರ್ವರ್ ಮತ್ತು `preferred_by` DNS ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ **17**
* `source_mac_address` ಮತ್ತು `source_hostname` ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **18**
* TUN DNS ಮೋಡ್ ಅನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಲು ಅವಕಾಶ ನೀಡಲಾಗಿದೆ ಮತ್ತು ಡೀಫಾಲ್ಟ್ ಆಗಿ ಇಂಟರ್‌ಫೇಸ್ DNS ಅನ್ನು ಹೈಜಾಕ್ ಮಾಡಲಾಗುತ್ತದೆ **19**
* ಹೊಸ UDP NAT ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **20**
* ಪ್ರೀ-ಮ್ಯಾಚ್‌ಗೆ `sniff` ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **21**
* HTTP ಕ್ಲೈಂಟ್ ಅನ್ನು ಏಕೀಕರಿಸಲಾಗಿದೆ **22**
* HTTP/2 ಮತ್ತು QUIC ಪ್ಯಾರಾಮೀಟರ್‌ಗಳನ್ನು ಏಕೀಕರಿಸಲಾಗಿದೆ **23**
* ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರ ವ್ಯವಸ್ಥೆಯನ್ನು ಬಳಸುವಂತೆ ACME ಬೆಂಬಲವನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ **24**
* Cloudflare Origin CA ಮತ್ತು Tailscale ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರರನ್ನು ಸೇರಿಸಲಾಗಿದೆ **25**
* TLS ಸ್ಪೂಫಿಂಗ್ ಸೇರಿಸಲಾಗಿದೆ **26**
* Windows ಮತ್ತು Apple TLS ಎಂಜಿನ್‌ಗಳು ಹಾಗೂ Apple HTTP ಎಂಜಿನ್ ಸೇರಿಸಲಾಗಿದೆ **27**
* Tailscale SSH ಸರ್ವರ್ ಮತ್ತು Taildrop ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **28**
* JSON Schema ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **29**
* ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ಬಹು ಟ್ಯಾಗ್‌ಗಳು ಮತ್ತು `initial_path` ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **30**
* ರೂಟ್, DNS ಮತ್ತು ಹೆಡ್‌ಲೆಸ್ ನಿಯಮಗಳಿಗೆ `package_name_regex` ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* `query_client_subnet` ಮತ್ತು `query_dnssec` DNS ನಿಯಮ ಅಂಶಗಳನ್ನು ಹಾಗೂ `remove_client_subnet` DNS ನಿಯಮ ಕ್ರಿಯೆಯ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* SSH ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಸೈಫರ್, MAC ಮತ್ತು ಕೀ ವಿನಿಮಯ ಅಲ್ಗಾರಿದಮ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* cloudflared ಇನ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ
* `include_mac_address` ಮತ್ತು `exclude_mac_address` TUN ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* `handshake_timeout` TLS ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* Tailscale ಗೆ `listen_port`, `accept_search_domain` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ಫಾರ್ಮ್ಯಾಟ್ ಮಾಡುವಾಗ ಕಾಮೆಂಟ್‌ಗಳನ್ನು ಉಳಿಸಿಕೊಳ್ಳಲಾಗುತ್ತದೆ
* ಒಪ್ಪಂದದಂತೆ [ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳನ್ನು](/deprecated/) ತೆಗೆದುಹಾಕಲಾಗಿದೆ
* Windows ಮತ್ತು Linux ಗಾಗಿ [sing-box for Desktop](/clients/desktop/) ಅನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **31**
* ಜೈಲ್‌ಬ್ರೇಕ್ ಮಾಡಿದ iOS ಗಾಗಿ ಬಿಡುಗಡೆ ಸೇರಿಸಲಾಗಿದೆ **32**
* Apple/Android/ಡೆಸ್ಕ್‌ಟಾಪ್: JSON ಎಡಿಟರ್‌ನಲ್ಲಿ ಸ್ವಯಂಪೂರ್ಣಗೊಳಿಸುವಿಕೆ, ವಿದ್ಯುತ್ ಬಳಕೆಯ ವರದಿ ಮತ್ತು ವರದಿ ರಫ್ತಿಗೆ ಎನ್‌ಕ್ರಿಪ್ಶನ್ ಸೇರಿಸಲಾಗಿದೆ. ಅಪ್‌ಡೇಟರ್ ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* Linux ಪ್ಯಾಕೇಜ್‌ಗಳ ಮತ್ತು Docker ಗಾಗಿ beta, testing ಮತ್ತು oldstable ಬಿಡುಗಡೆ ಚಾನಲ್‌ಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **33**
* go1.24 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **34**
* quic-go ಅನ್ನು v0.61.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು 20260727.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Tailscale ಅನ್ನು v1.102.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* uTLS ಅನ್ನು v1.8.7 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* NaiveProxy ಅನ್ನು v150.0.7871.63-2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

**1**:

Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಕ್ಲೈಂಟ್‌ಗಳು ಹೊಸ Apple ಡೆವಲಪರ್ ಖಾತೆಗೆ ವಲಸೆ ಹೋಗಿವೆ. iOS ಮತ್ತು tvOS ಕ್ಲೈಂಟ್‌ಗಳು sing-box MT ಹೆಸರಿನಲ್ಲಿ ಮತ್ತೆ App Store ನಲ್ಲಿ ಲಭ್ಯವಿವೆ. ಹಿಂದಿನ App Store ಆವೃತ್ತಿಯ (sing-box VT) ಬಳಕೆದಾರರು ಹೊಸ ಆ್ಯಪ್ ಅನ್ನು ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡಬೇಕು.

ಹಕ್ಕುಗಳ ಮೇಲಿನ ನಿರ್ಬಂಧಗಳಿಂದಾಗಿ SFM ಇನ್ನು ಮುಂದೆ macOS App Store ನಲ್ಲಿ ಲಭ್ಯವಿಲ್ಲ. ಬದಲಿಗೆ [ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಆವೃತ್ತಿ](/clients/apple/#ಡೌನ್ಲೋಡ್-macos-ಸ್ವತಂತ್ರ-ಆವೃತ್ತಿ) ಬಳಸಿ. ಹಿಂದಿನ ಆ್ಯಪ್‌ನ ಪ್ರೊಫೈಲ್‌ಗಳು ಮತ್ತು ಸೆಟ್ಟಿಂಗ್‌ಗಳು ಹೊಸದಕ್ಕೆ ವರ್ಗಾವಣೆಯಾಗುವುದಿಲ್ಲ. [ವಲಸೆ](/migration/#macos-ಸ್ಟ್ಯಾಂಡ್ಅಲೋನ್-ಕ್ಲೈಂಟ್-ಡೇಟಾ-ವಲಸೆ-ಮಾಡಿ-migrate-the-macos-standalone-client-data) ನೋಡಿ.

**2**:

ಹೊಸ [OpenVPN ಕ್ಲೈಂಟ್](/configuration/endpoint/openvpn-client/) ಮತ್ತು [OpenVPN ಸರ್ವರ್](/configuration/endpoint/openvpn-server/) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳು ಪ್ರಮಾಣಿತ OpenVPN ಕ್ಲೈಂಟ್‌ಗಳು ಮತ್ತು ಸರ್ವರ್‌ಗಳ ಜೊತೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತವೆ. ಸ್ಥಿರ ಕೀ ಮೋಡ್, ಲೆಗಸಿ ಸೈಫರ್‌ಗಳು ಮತ್ತು ಡೈಜೆಸ್ಟ್‌ಗಳು, OpenVPN ಗೆ ಹೊಂದುವ ಪ್ರಮಾಣಪತ್ರ ಪರಿಶೀಲನೆಗಳು ಹಾಗೂ ಟನಲ್ ವಿಳಾಸ ನಿಯೋಜನೆ, MSS ಲೆಕ್ಕಾಚಾರ, ರಿಪ್ಲೇ ವಿಂಡೋಗಳು, ಟೈಮರ್‌ಗಳು ಮತ್ತು TLS ಮರುಸಂಧಾನದ ಆಯ್ಕೆಗಳಿಗೆ ಬೆಂಬಲವಿದೆ. ಹೊಸ [OpenVPN DNS ಸರ್ವರ್](/configuration/dns/server/openvpn/) OpenVPN ಸರ್ವರ್‌ಗಳು ಕಳುಹಿಸುವ DNS ಆಯ್ಕೆಗಳನ್ನು ಬಳಸುತ್ತದೆ. sing-box ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಮತ್ತು [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ಮೂಲಕ ಸಂವಾದಾತ್ಮಕ ಕ್ಲೈಂಟ್ ದೃಢೀಕರಣ ಲಭ್ಯವಿದೆ.

**3**:

ಹೊಸ [OpenConnect ಕ್ಲೈಂಟ್](/configuration/endpoint/openconnect/) ಎಂಡ್‌ಪಾಯಿಂಟ್ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ಮತ್ತು Juniper Network Connect VPN ಸರ್ವರ್‌ಗಳನ್ನು ಬೆಂಬಲಿಸುತ್ತದೆ. AnyConnect ಗಾಗಿ SSO (ಏಕ ಸೈನ್-ಆನ್), ಅಸ್ತಿತ್ವದಲ್ಲಿರುವ ದೃಢೀಕರಣ ಸೆಷನ್‌ಗಳು, OIDC Bearer ದೃಢೀಕರಣ, AnyConnect ಸಂಕುಚನ ಮತ್ತು [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ಮೂಲಕ Fortinet ಹೋಸ್ಟ್ ಪರಿಶೀಲನೆಗೆ ಬೆಂಬಲವಿದೆ. ಹೊಸ [OpenConnect DNS ಸರ್ವರ್](/configuration/dns/server/openconnect/) ಸರ್ವರ್ ಕಳುಹಿಸಿದ ಸ್ಪ್ಲಿಟ್-DNS ರಿಸಾಲ್ವರ್‌ಗಳನ್ನು ಬಳಸುತ್ತದೆ. sing-box ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಮತ್ತು [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ಮೂಲಕ ಸಂವಾದಾತ್ಮಕ ದೃಢೀಕರಣ ಲಭ್ಯವಿದೆ.

**4**:

ಸೋರ್ಸ್ ಕೋಡ್ ಬಹಿರಂಗಪಡಿಸದೆ, ವ್ಯಾಪಕವಾಗಿ ಹರಡದಂತೆ ನೋಡಿಕೊಂಡರೆ [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) ಅನ್ನು ರಹಸ್ಯವಾಗಿಡಬಹುದು ಎಂದು Surge ನಂಬಿದೆ. ಆದರೆ 2026 ರಲ್ಲಿ ಇದು ಈಗಾಗಲೇ ಅಸಾಧ್ಯ. ಸಂಪೂರ್ಣ TCP ನಡವಳಿಕೆಯನ್ನು ಉಳಿಸುವ ಮಲ್ಟಿಪ್ಲೆಕ್ಸಿಂಗ್ ಬೆಂಬಲ ಮತ್ತು ಟ್ರಾಫಿಕ್ ಲಕ್ಷಣಗಳ ವೈವಿಧ್ಯದಂತಹ ಅನುಕೂಲಗಳು ಇತರ ಯಾದೃಚ್ಛಿಕ ಟ್ರಾಫಿಕ್ ಪ್ರೋಟೋಕಾಲ್‌ಗಳಲ್ಲಿ ಇಲ್ಲದಿದ್ದರೂ Snell ನಲ್ಲಿವೆ. ಹಾಗಾಗಿ ಎಲ್ಲವನ್ನೂ ಮೊದಲಿನಿಂದ ರೂಪಿಸುವ ಬದಲು ನಾವು [ಇದನ್ನು Go ನಲ್ಲಿ ಅಳವಡಿಸಿದ್ದೇವೆ](https://github.com/SagerNet/sing-snell). v5 QUIC ಪ್ರಾಕ್ಸಿ ಹೊರತುಪಡಿಸಿ ಎಲ್ಲ ವೈಶಿಷ್ಟ್ಯಗಳೂ ಇವೆ. ನಡವಳಿಕೆ ಅಧಿಕೃತ ಅನುಷ್ಠಾನಕ್ಕೆ ಸಾಧ್ಯವಾದಷ್ಟು ಹತ್ತಿರವಾಗಿದೆ ಮತ್ತು ಕಾರ್ಯಕ್ಷಮತೆ ಕನಿಷ್ಠ ಅದಕ್ಕೆ ಸಮನಾಗಿದೆ.

[Snell ಇನ್‌ಬೌಂಡ್](/configuration/inbound/snell/) ಮತ್ತು [Snell ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/snell/) ನೋಡಿ.

**5**:

sing-box 1.13.0 ರಲ್ಲಿ ಪರಿಚಯಿಸಿದ ICMP ಪ್ರಾಕ್ಸಿ ಬೆಂಬಲದ ಆಧಾರದ ಮೇಲೆ, L3 ಇನ್‌ಬೌಂಡ್‌ಗಳಿಂದ (TUN, WireGuard ಮತ್ತು Tailscale) ಬರುವ TCP ಮತ್ತು UDP ಟ್ರಾಫಿಕ್ ಅನ್ನು L3 ರಿಂದ L4 ಗೆ ಪರಿವರ್ತಿಸದೆ L3 ನಲ್ಲೇ WireGuard ಮತ್ತು Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳಿಗೆ ಈಗ ನೇರವಾಗಿ ರವಾನಿಸಬಹುದು.

ಹೊಸ [`bridge`](/configuration/outbound/bridge/) ಔಟ್‌ಬೌಂಡ್ ಎಂಬುದು `direct` ಗೆ ಸಮಾನವಾದ L3 ಆಯ್ಕೆ. ಇದು TUN ಅಥವಾ ಇತರ L3 ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳಿಂದ ಬರುವ L3 ಟ್ರಾಫಿಕ್ ಅನ್ನು (TCP, UDP ಮತ್ತು ICMP) ನೆಟ್‌ವರ್ಕ್ ಇಂಟರ್‌ಫೇಸ್ ಮೂಲಕ ನೇರವಾಗಿ ಹೊರಗೆ ಕಳುಹಿಸುತ್ತದೆ. ಇದಕ್ಕೆ ವಿಶೇಷ ಅನುಮತಿಗಳು ಬೇಕು. Linux, macOS, Windows (WinDivert ಮೂಲಕ), ರೂಟ್ ಮಾಡಿದ Android ಮತ್ತು ಜೈಲ್‌ಬ್ರೇಕ್ ಮಾಡಿದ iOS ನಲ್ಲಿ ಬೆಂಬಲವಿದೆ. ಇದು [`preferred_by`](/configuration/route/rule/#preferred_by) ರೂಟ್ ನಿಯಮ ಅಂಶದೊಂದಿಗೂ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತದೆ.

[ಪ್ರೀ-ಮ್ಯಾಚ್](/configuration/shared/pre-match/) ನೋಡಿ.

**6**:

ಹೊಸ [`network_namespaces`](/configuration/network-namespace/) ಆಯ್ಕೆ ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ Linux ನೆಟ್‌ವರ್ಕ್ ನೇಮ್‌ಸ್ಪೇಸ್‌ಗಳನ್ನು ವ್ಯಾಖ್ಯಾನಿಸುತ್ತದೆ. ಹೊಸ tun [`netns`](/configuration/inbound/tun/#netns) ಕ್ಷೇತ್ರದಿಂದ ಮತ್ತು ಈಗಿರುವ [ಲಿಸನ್](/configuration/shared/listen/#netns) ಹಾಗೂ [ಡಯಲ್](/configuration/shared/dial/#netns) `netns` ಕ್ಷೇತ್ರಗಳಿಂದ ಟ್ಯಾಗ್ ಮೂಲಕ ಇವನ್ನು ಉಲ್ಲೇಖಿಸಬಹುದು.

[`unshare`](/configuration/network-namespace/unshare/) ಪ್ರಕಾರವು ರೂಟ್ ಅನುಮತಿ ಇಲ್ಲದೆ ಆರಂಭದಲ್ಲೇ ನೇಮ್‌ಸ್ಪೇಸ್ ಅನ್ನು ರಚಿಸುತ್ತದೆ. ರೂಟ್ ಅನುಮತಿ ಇಲ್ಲದ sing-box ನೇಮ್‌ಸ್ಪೇಸ್ ಒಳಗೆ tun ಅನ್ನು (`auto_route` ಮತ್ತು `auto_redirect` ಸಹಿತ) ಒದಗಿಸಬಹುದು. `nsenter` ಬಳಸಿ ಇದನ್ನು ಪ್ರವೇಶಿಸಬಹುದು.

**7**:

ಹೊಸ [sing-box API ಸೇವೆ](/configuration/service/api/) ಚಾಲನೆಯಲ್ಲಿರುವ sing-box ಇನ್‌ಸ್ಟನ್ಸ್ ಅನ್ನು ಗಮನಿಸಲು ಮತ್ತು ನಿಯಂತ್ರಿಸಲು ಬಳಸುವ gRPC ಸರ್ವರ್ ಆಗಿದೆ. ಇದು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಸ್ಥಳೀಯವಾಗಿ ಬಳಸುವ ಅದೇ ಇಂಟರ್‌ಫೇಸ್ ಅನ್ನು ಒದಗಿಸುತ್ತದೆ. ಸೇವೆಯ ಸ್ಥಿತಿ, ಲಾಗ್‌ಗಳು, ಔಟ್‌ಬೌಂಡ್ ಗುಂಪುಗಳು (ಆಯ್ಕೆ ಮತ್ತು URL ಪರೀಕ್ಷೆಗಳು), Clash ಮೋಡ್, ಸಂಪರ್ಕ ಟ್ರ್ಯಾಕಿಂಗ್ ಹಾಗೂ ನೆಟ್‌ವರ್ಕ್ ಗುಣಮಟ್ಟ ಪರೀಕ್ಷೆ, STUN ಪರೀಕ್ಷೆ ಮತ್ತು Tailscale ಕಾರ್ಯಾಚರಣೆಗಳಂತಹ ಪರಿಕರಗಳು ಇದರಲ್ಲಿ ಸೇರಿವೆ. [`dashboard`](/configuration/service/api/#dashboard) ಆಯ್ಕೆಯ ಮೂಲಕ [sing-box-dashboard](/configuration/service/api/#dashboard) ಅನ್ನು ಡೌನ್‌ಲೋಡ್ ಮಾಡಿ, ಅಪ್‌ಡೇಟ್ ಮಾಡಿ ತನ್ನದೇ ಲಿಸನರ್ ಮೂಲಕ ನೇರವಾಗಿ ಒದಗಿಸಬಹುದು.

API ಸೇವೆಯನ್ನು ಚಲಾಯಿಸುತ್ತಿರುವ ರಿಮೋಟ್ sing-box ಇನ್‌ಸ್ಟನ್ಸ್‌ಗಳನ್ನು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ನಿಯಂತ್ರಿಸಬಹುದು. [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API ಸೇವೆಗಾಗಿ ರೂಪಿಸಿದ ಹೊಸ ವೆಬ್ ಕ್ಲೈಂಟ್ ಆಗಿದ್ದು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳ ಬಹುತೇಕ ಅದೇ ಅನುಭವ ನೀಡುತ್ತದೆ. ಸಾರ್ವಜನಿಕ ಇನ್‌ಸ್ಟನ್ಸ್ <http://sing-box-dashboard.sagernet.org> ನಲ್ಲಿ ಲಭ್ಯವಿದೆ (ಶಾರ್ಟ್‌ಕಟ್: dash.sing-box.app).

**8**:

ಹೊಸ `sing-box api` ಆಜ್ಞೆ [API ಸೇವೆ](/configuration/service/api/) ಗೆ CLI ಕ್ಲೈಂಟ್ ಆಗಿದೆ. ಇದು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಮತ್ತು Dashboard ನಲ್ಲಿ ಲಭ್ಯವಿರುವ ಅದೇ ಕಾರ್ಯಾಚರಣೆಗಳನ್ನು ಒದಗಿಸುತ್ತದೆ.

**9**:

ಹೊಸ [USB/IP ಸರ್ವರ್](/configuration/service/usbip-server/) ಮತ್ತು [USB/IP ಕ್ಲೈಂಟ್](/configuration/service/usbip-client/) ಸೇವೆಗಳು [USB/IP](https://usbip.sourceforge.net/) ಪ್ರೋಟೋಕಾಲ್ ಮೂಲಕ USB ಸಾಧನಗಳನ್ನು ರಫ್ತು ಮತ್ತು ಆಮದು ಮಾಡುತ್ತವೆ. ಇವು [sing-usbip](https://github.com/SagerNet/sing-usbip) ಆಧರಿಸಿವೆ. ಇದು ಪ್ರಮಾಣಿತ USB/IP ಜೊತೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತಲೇ ಹಾಟ್‌ಪ್ಲಗ್ ಸೌಲಭ್ಯ ನೀಡುತ್ತದೆ. ಕಾನ್ಫಿಗರೇಶನ್‌ನಲ್ಲಿ ಆಯ್ಕೆ ಮಾಡಿದ ಸ್ಥಳೀಯ ಸಾಧನಗಳನ್ನು (`provider: default`) Linux, Windows ಮತ್ತು macOS ನಲ್ಲಿ CLI ಮೂಲಕ ರಫ್ತು ಮಾಡಲು ಹೆಚ್ಚಿನ ಅನುಮತಿಗಳು ಬೇಕು (macOS ನಲ್ಲಿ CGO ಬಿಲ್ಡ್ ಕೂಡ ಬೇಕು ಮತ್ತು System Integrity Protection ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಬೇಕು). `provider: dynamic` ಬಳಸಿದರೆ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಅಥವಾ [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ರನ್‌ಟೈಮ್‌ನಲ್ಲಿ API ಸೇವೆಯ ಮೂಲಕ ಸಾಧನಗಳನ್ನು ಒದಗಿಸುತ್ತವೆ.

**10**:

ಹೊಸ [Hysteria Realm ಸೇವೆ](/configuration/service/hysteria-realm/) Hysteria2 NAT ಟ್ರಾವರ್ಸಲ್‌ಗಾಗಿ ಸಂಪರ್ಕ ಕಲ್ಪಿಸುವ ಸೇವೆ. NAT ಹಿಂದಿರುವ Hysteria2 ಸರ್ವರ್‌ಗಳು ಹೊಸ [`realm`](/configuration/inbound/hysteria2/#realm) ಇನ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರದ ಮೂಲಕ realm ನಲ್ಲಿ ನೋಂದಾಯಿಸಿಕೊಳ್ಳುತ್ತವೆ. ಕ್ಲೈಂಟ್‌ಗಳು ಹೊಸ [`realm`](/configuration/outbound/hysteria2/#realm) ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರದ ಮೂಲಕ realm ಬಳಸಿ ಅವುಗಳಿಗೆ ಸಂಪರ್ಕಿಸುತ್ತವೆ. [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) realm ಸಂಪರ್ಕಗಳನ್ನು ಒಂದೇ IP ಆವೃತ್ತಿಗೆ ಸೀಮಿತಗೊಳಿಸುತ್ತದೆ ಮತ್ತು [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) UPnP ಅಥವಾ NAT-PMP ಮೂಲಕ ಸ್ಥಳೀಯ ಗೇಟ್‌ವೇಯಲ್ಲಿ UDP ಪೋರ್ಟ್ ಮ್ಯಾಪಿಂಗ್ ನಿರ್ವಹಿಸುತ್ತದೆ.

**11**:

Hysteria2 ಕ್ಲೈಂಟ್ ಸಂಪರ್ಕಗಳು ಈಗ ಡೀಫಾಲ್ಟ್ ಆಗಿ Chrome ನ QUIC ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಅನ್ನು ಅನುಕರಿಸುತ್ತವೆ. ಇದರಿಂದ ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಫಿಂಗರ್‌ಪ್ರಿಂಟ್ ಮೂಲಕ ಟ್ರಾಫಿಕ್ ಗುರುತಿಸುವುದು ಕಷ್ಟವಾಗುತ್ತದೆ. Chrome Ed25519 ಗೆ ಬೆಂಬಲ ಘೋಷಿಸದ ಕಾರಣ Ed25519 ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಬಳಸುವ ಸರ್ವರ್‌ಗಳಲ್ಲಿ ಹ್ಯಾಂಡ್‌ಶೇಕ್ ವಿಫಲವಾಗುತ್ತದೆ. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) ನೋಡಿ.

[`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile), [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) ಮತ್ತು `salamander` ಜೊತೆಗೆ ಹೊಸ QUIC ಟ್ರಾಫಿಕ್ ಮರೆಮಾಚುವ ಪ್ರಕಾರವಾಗಿ `gecko` ಅನ್ನೂ ಸೇರಿಸಲಾಗಿದೆ. ಇದರಲ್ಲಿ [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) ಮತ್ತು [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

**12**:

ಪ್ರತಿಕ್ರಿಯೆ ಹೊಂದಾಣಿಕೆ ಕ್ಷೇತ್ರಗಳು ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ಮತ್ತು [`response_extra`](/configuration/dns/rule/#response_extra)) ಮೌಲ್ಯಮಾಪನ ಮಾಡಿದ DNS ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ಹೊಂದಿಸುತ್ತವೆ. ಹೊಸ [`match_response`](/configuration/dns/rule/#match_response) ಕ್ಷೇತ್ರ ಇವುಗಳನ್ನು ಸಕ್ರಿಯಗೊಳಿಸುತ್ತದೆ ಮತ್ತು ಹಿಂದಿನ [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS ನಿಯಮ ಕ್ರಿಯೆ ಈ ಕ್ಷೇತ್ರಗಳನ್ನು ಭರ್ತಿ ಮಾಡುತ್ತದೆ. [`respond`](/configuration/dns/rule_action/#respond) ಕ್ರಿಯೆಯ ಮೂಲಕ ಮೌಲ್ಯಮಾಪನ ಮಾಡಿದ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ನೇರವಾಗಿ ಹಿಂದಿರುಗಿಸಬಹುದು.

`evaluate` ಪ್ರತಿ ಪ್ರತಿಕ್ರಿಯೆಗೆ `tag` ನೀಡಬಹುದು. ಹೀಗಾಗಿ ಅನೇಕ ಪ್ರತಿಕ್ರಿಯೆಗಳನ್ನು ಒಂದೇ ವೇಳೆ ಮೌಲ್ಯಮಾಪನ ಮಾಡಿ ಉಳಿಸಿಕೊಂಡು, ಟ್ಯಾಗ್ ಹೊಂದಿರುವ `match_response` ನಿಯಮಗಳ ಮೂಲಕ ಆಯ್ಕೆ ಮಾಡಬಹುದು. ಹೊಸ [`race`](/configuration/dns/rule_action/#race) ಕ್ಷೇತ್ರ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ಅವಲಂಬಿಸುವ ನಿಯಮಗಳು ಸಮಾನಾಂತರವಾಗಿ ಸ್ಪರ್ಧಿಸಲು ಅನುವು ಮಾಡಿಕೊಡುತ್ತದೆ. ಮೊದಲು ಹೊಂದುವ ನಿಯಮ ಜಾರಿಗೆ ಬರುತ್ತದೆ ಮತ್ತು ಉಳಿದ ಕ್ವೆರಿ‌ಗಳು ರದ್ದಾಗುತ್ತವೆ. ಸ್ಪರ್ಧೆಯ ಫಲಿತಾಂಶ ಬಾಕಿ ಇರುವಾಗಲೇ `speculative` ಆಯ್ಕೆಯಿಂದ `evaluate` ಮತ್ತು `route` ಕ್ವೆರಿ‌ಗಳನ್ನು ಆರಂಭಿಸಬಹುದು.

ಇದರೊಂದಿಗೆ DNS ನಿಯಮಗಳಲ್ಲಿನ ಲೆಗಸಿ ವಿಳಾಸ ಫಿಲ್ಟರ್ ಕ್ಷೇತ್ರಗಳನ್ನು (`match_response` ಇಲ್ಲದ `ip_cidr`, `ip_is_private`), ಲೆಗಸಿ `strategy` DNS ನಿಯಮ ಕ್ರಿಯೆಯ ಆಯ್ಕೆಯನ್ನು ಮತ್ತು ಲೆಗಸಿ `rule_set_ip_cidr_accept_empty` DNS ನಿಯಮದ ಅಂಶವನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಮೂರನ್ನೂ sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ. [ವಲಸೆ](/migration/#ವಿಳಾಸ-ಫಿಲ್ಟರ್-ಕ್ಷೇತ್ರಗಳನ್ನು-ಪ್ರತಿಕ್ರಿಯೆ-ಹೊಂದಾಣಿಕೆಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-address-filter-fields-to-response-matching) ನೋಡಿ.

**13**:

DNS ನಿಯಮಗಳ `ip_version` ಮತ್ತು `query_type` ಜೊತೆಗೆ ಉಲ್ಲೇಖಿಸಿದ ನಿಯಮ ಸೆಟ್‌ಗಳಲ್ಲಿನ `query_type` ಈಗ ಪ್ರತಿ DNS ನಿಯಮ ಮೌಲ್ಯಮಾಪನಕ್ಕೂ ಅನ್ವಯಿಸುತ್ತವೆ. ನಿರ್ದಿಷ್ಟ DNS ಸರ್ವರ್ ಅನ್ನು ಗುರಿಯಾಗಿಸದ ಆಂತರಿಕ ಡೊಮೇನ್ ರೆಸಲ್ಯೂಶನ್‌ಗಳ ಹೊಂದಾಣಿಕೆಗಳೂ ಇದರಲ್ಲಿ ಸೇರಿವೆ (ಉದಾಹರಣೆಗೆ `server` ಸೆಟ್ ಮಾಡದ `resolve` ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆ). ಒಂದೇ DNS ಕಾನ್ಫಿಗರೇಶನ್‌ನಲ್ಲಿ ಈ ಕ್ಷೇತ್ರಗಳನ್ನು **12** ರಲ್ಲಿ ಅಸಮ್ಮತಗೊಳಿಸಿದ ಯಾವುದೇ ಲೆಗಸಿ DNS ಕ್ಷೇತ್ರದೊಂದಿಗೆ ಬಳಸಲು ಇನ್ನು ಮುಂದೆ ಬೆಂಬಲವಿಲ್ಲ. ಅಂತಹ ಕಾನ್ಫಿಗರೇಶನ್ ಅನ್ನು ಆರಂಭದಲ್ಲೇ ತಿರಸ್ಕರಿಸಲಾಗುತ್ತದೆ. [ವಲಸೆ](/migration/#dns-ನಿಯಮಗಳಲ್ಲಿ-ip_version-ಮತ್ತು-query_type-ವರ್ತನೆ-ಬದಲಾವಣೆಗಳು-ip_version-and-query_type-behavior-changes-in-dns-rules) ನೋಡಿ.

**14**:

ನಿಯಮ ಸೆಟ್ ಹೊಂದಾಣಿಕೆಯನ್ನು ಯಾವಾಗಲೂ ವಿಲೀನಗೊಂಡ ಹೊಂದಾಣಿಕೆ ಎಂದೇ ವಿವರಿಸಲಾಗಿದೆ. ಅಂದರೆ ನಿಯಮ ಸೆಟ್‌ನಲ್ಲಿನ ನಿಯಮಗಳ ಕ್ಷೇತ್ರಗಳನ್ನು ಅದನ್ನು ಉಲ್ಲೇಖಿಸುವ ನಿಯಮದಲ್ಲಿ ವಿಲೀನಗೊಂಡಂತೆ ಪರಿಗಣಿಸಲಾಗುತ್ತದೆ. ಆದರೆ ನಿಯಮ ಸೆಟ್‌ನಲ್ಲಿ `invert` ಇಲ್ಲದ ಒಂದೇ `default` ನಿಯಮ ಇದ್ದಾಗ ಮಾತ್ರ ಈ ವಿವರಣೆ ಸಹಜವಾಗಿ ಅರ್ಥವಾಗುತ್ತದೆ. ಈಗ ವಿಲೀನಗೊಂಡ ಹೊಂದಾಣಿಕೆಯನ್ನು ಈ ಸಂದರ್ಭಕ್ಕೆ ಮಾತ್ರ ಸೀಮಿತಗೊಳಿಸಲಾಗಿದೆ. ಉಲ್ಲೇಖಿಸಿದ ಬೇರೆ ಯಾವುದೇ ನಿಯಮ ಸೆಟ್ ಅನ್ನು `other field` ಎಂದು ಪರಿಗಣಿಸಲಾಗುತ್ತದೆ. ಅದರ ಯಾವುದೇ ನಿಯಮ ಪ್ರತ್ಯೇಕವಾಗಿ ಹೊಂದಿದರೂ ಸಾಕು. ತಿದ್ದುಪಡಿ ಮಾಡಿದ ಸಂದರ್ಭಗಳಲ್ಲಿ ಹಿಂದಿನ ನಡವಳಿಕೆ ಅಸ್ಪಷ್ಟವಾಗಿತ್ತು, ನಿರೀಕ್ಷೆಗೆ ವಿರುದ್ಧವಾಗಿತ್ತು ಮತ್ತು ಅರ್ಥಮಾಡಿಕೊಳ್ಳಲು ಕಷ್ಟವಾಗಿತ್ತು. ಹೀಗಾಗಿ ಇದನ್ನು ಹೊಂದಾಣಿಕೆ ಮುರಿಯುವ ಬದಲಾವಣೆ ಎಂದು ನಾವು ಪರಿಗಣಿಸುವುದಿಲ್ಲ. ತಮ್ಮ ಕಾನ್ಫಿಗರೇಶನ್ ಏಕೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತಿದೆ ಎಂಬುದು ಅದನ್ನು ಬರೆದವರಿಗೇ ತಿಳಿದಿರದ ಸಂದರ್ಭಗಳು ಇದಕ್ಕೆ ಅಪವಾದ.

**15**:

ಆಪ್ಟಿಮಿಸ್ಟಿಕ್ DNS ಕ್ಯಾಶ್ ಅವಧಿ ಮೀರಿದ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ತಕ್ಷಣ ಹಿಂದಿರುಗಿಸಿ ಹಿನ್ನೆಲೆಯಲ್ಲಿ ಅದನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡುತ್ತದೆ. ಇದರಿಂದ ಪುನರಾವರ್ತಿತ ಕ್ವೆರಿ‌ಗಳ ಗರಿಷ್ಠ ವಿಳಂಬ ಕಡಿಮೆಯಾಗುತ್ತದೆ. DNS ಆಯ್ಕೆಗಳಲ್ಲಿ [`optimistic`](/configuration/dns/#optimistic) ಮೂಲಕ ಇದನ್ನು ಸಕ್ರಿಯಗೊಳಿಸಬಹುದು. ಹೊಸ [`store_dns`](/configuration/experimental/cache-file/#store_dns) ಕ್ಯಾಶ್ ಫೈಲ್ ಆಯ್ಕೆಯ ಮೂಲಕ ಮರುಪ್ರಾರಂಭದ ನಂತರವೂ ಉಳಿಸಿಕೊಳ್ಳಬಹುದು. DNS ನಿಯಮ ಕ್ರಿಯೆಗಳಲ್ಲಿ ಮತ್ತು `resolve` ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆ ಯಲ್ಲಿ ಪ್ರತಿ ಕ್ವೆರಿಗೂ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ಕ್ಷೇತ್ರ ಲಭ್ಯವಿದೆ.

ಇದರೊಂದಿಗೆ `independent_cache` DNS ಆಯ್ಕೆಯನ್ನು ಮತ್ತು `store_rdrc` ಕ್ಯಾಶ್ ಫೈಲ್ ಆಯ್ಕೆಯನ್ನು (ಅದರ ಜಾಗದಲ್ಲಿ `store_dns`) ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಎರಡನ್ನೂ sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ. [ವಲಸೆ](/migration/#ಸ್ವತಂತ್ರ-dns-ಕ್ಯಾಶ್-ವಲಸೆ-ಮಾಡಿ-migrate-independent-dns-cache) ನೋಡಿ.

**16**:

[`dns.timeout`](/configuration/dns/#timeout) ಸೇರಿಸಲಾಗಿದೆ. [DNS ನಿಯಮ ಕ್ರಿಯೆ](/configuration/dns/rule_action/#timeout) ಮತ್ತು [`resolve` ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#timeout) ಮೂಲಕ ಪ್ರತಿ ಕ್ವೆರಿಗೂ ಅದರ ಮೌಲ್ಯವನ್ನು ಬದಲಾಯಿಸಬಹುದು. [`domain_resolver`](/configuration/shared/dial/#domain_resolver) ಗೆ `timeout` ಕ್ಷೇತ್ರ ಸೇರಿಸಲಾಗಿದೆ.

**17**:

ಹೊಸ [mDNS DNS ಸರ್ವರ್](/configuration/dns/server/mdns/) ಸ್ಥಳೀಯ ನೆಟ್‌ವರ್ಕ್‌ನಲ್ಲಿ ಮಲ್ಟಿಕಾಸ್ಟ್ ಮೂಲಕ ಕ್ವೆರಿ‌ಗಳನ್ನು ಕಳುಹಿಸುತ್ತದೆ. ಡೀಫಾಲ್ಟ್ [ಸ್ಥಳೀಯ DNS ಸರ್ವರ್](/configuration/dns/server/local/) `*.local.` ಮತ್ತು IPv4/IPv6 ಲಿಂಕ್-ಲೋಕಲ್ ರಿವರ್ಸ್ ಝೋನ್‌ಗಳನ್ನೂ ಪರಿಹರಿಸುತ್ತದೆ. ಹೊಸ [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ಆಯ್ಕೆಯು ಒಂದೇ ಲೇಬಲ್ ಇರುವ ಹೋಸ್ಟ್‌ಗಳಿಗೆ [ನೆರೆಯ ಸಾಧನಗಳ ರಿಸಾಲ್ವರ್](/configuration/shared/neighbor/) ಮೂಲಕ ಉತ್ತರಿಸುತ್ತದೆ.

ಹೊಸ [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS ನಿಯಮದ ಅಂಶ ಪಟ್ಟಿಯಲ್ಲಿರುವ DNS ಸರ್ವರ್‌ಗಳು ಆದ್ಯತೆಯ ಹೆಸರುಗಳೆಂದು ಪರಿಗಣಿಸುವ ಡೊಮೇನ್‌ಗಳನ್ನು ಹೊಂದಿಸುತ್ತದೆ. ಬೆಂಬಲಿತ ಸರ್ವರ್ ಪ್ರಕಾರಗಳು `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` ಮತ್ತು `resolved`.

**18**:

[ನೆರೆಯ ಸಾಧನಗಳ ರೆಸಲ್ಯೂಶನ್](/configuration/shared/neighbor/) ಮೂಲಕ MAC ವಿಳಾಸ ಮತ್ತು ಹೋಸ್ಟ್ ಹೆಸರಿನ ಆಧಾರದಲ್ಲಿ LAN ಸಾಧನಗಳನ್ನು ಹೊಂದಿಸಲು ಹೊಸ ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. Linux, macOS ಹಾಗೂ Android ಮತ್ತು macOS ನ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಬೆಂಬಲವಿದೆ.

[ರೂಟ್ ನಿಯಮ](/configuration/route/rule/#source_mac_address) ಮತ್ತು [DNS ನಿಯಮ](/configuration/dns/rule/#source_mac_address) ನೋಡಿ.

**19**:

TUN ಇನ್‌ಬೌಂಡ್‌ಗೆ [`dns_mode`](/configuration/inbound/tun/#dns_mode) ಮತ್ತು [`dns_address`](/configuration/inbound/tun/#dns_address) ಸೇರಿಸಲಾಗಿದೆ. ಡೀಫಾಲ್ಟ್ `hijack` ಮೋಡ್ ಈಗ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ನ ಸ್ವಂತ ಇಂಟರ್‌ಫೇಸ್ DNS ಅನ್ನು ಸೆಟ್ ಮಾಡುತ್ತದೆ (Linux ನಲ್ಲಿ `systemd-resolved`, Windows ಮತ್ತು Apple ನಲ್ಲಿ ಪ್ರತಿ ಇಂಟರ್‌ಫೇಸ್‌ಗೆ ಪ್ರತ್ಯೇಕ DNS). ಜೊತೆಗೆ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಮಟ್ಟದಲ್ಲಿ DNS ಹೈಜಾಕಿಂಗ್ ಜಾರಿಗೊಳಿಸುತ್ತದೆ (Linux ನಲ್ಲಿ `iproute2` ನಿಯಮ, `auto_redirect` ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ nftables DNAT, Windows ನಲ್ಲಿ `strict_route` ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ WFP ಫಿಲ್ಟರ್‌ಗಳು).

**20**:

ಹೊಸ [UDP NAT](/configuration/shared/udp-nat/) ಕ್ಷೇತ್ರಗಳಾದ [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ಮತ್ತು [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) ಮೂಲಕ TUN ಮತ್ತು TProxy ಇನ್‌ಬೌಂಡ್‌ಗಳಿಗೆ ಮತ್ತು WireGuard ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ NAT ಮ್ಯಾಪಿಂಗ್, ಫಿಲ್ಟರಿಂಗ್ ನಡವಳಿಕೆ ಮತ್ತು UDP NAT ಸೆಷನ್‌ಗಳ ಗರಿಷ್ಠ ಸಂಖ್ಯೆಯನ್ನು ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

**21**:

`sniff` ಕ್ರಿಯೆ ಈಗ UDP ಸಂಪರ್ಕಗಳಿಗೆ ಪ್ರೀ-ಮ್ಯಾಚ್‌ನಲ್ಲಿ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತದೆ.

[ಪ್ರೀ-ಮ್ಯಾಚ್](/configuration/shared/pre-match/#sniff) ನೋಡಿ.

**22**:

ಹೊಸ ಉನ್ನತ ಮಟ್ಟದ [`http_clients`](/configuration/shared/http-client/) ಆಯ್ಕೆಯು ಮರುಬಳಸಬಹುದಾದ HTTP ಕ್ಲೈಂಟ್‌ಗಳನ್ನು ವ್ಯಾಖ್ಯಾನಿಸುತ್ತದೆ (ಎಂಜಿನ್, ಡಯಲರ್, TLS, HTTP/2 ಮತ್ತು QUIC ಪ್ಯಾರಾಮೀಟರ್‌ಗಳು ಹಾಗೂ ಆವೃತ್ತಿ). ಹೊರಹೋಗುವ HTTP ವಿನಂತಿಗಳನ್ನು ಮಾಡುವ ಘಟಕಗಳು, ಅಂದರೆ ರಿಮೋಟ್ ನಿಯಮ ಸೆಟ್‌ಗಳು, ACME ಮತ್ತು Cloudflare Origin CA ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರರು ಹಾಗೂ DERP `verify_client_url`, ಈಗ ಇನ್‌ಲೈನ್ HTTP ಕ್ಲೈಂಟ್ ಆಬ್ಜೆಕ್ಟ್ ಅಥವಾ `http_clients` ನಮೂದಿನ ಟ್ಯಾಗ್ ಸ್ವೀಕರಿಸುತ್ತವೆ. ಇದು ಪ್ರತಿ ಘಟಕದಲ್ಲೂ ಹಿಂದೆ ಇದ್ದ ಇನ್‌ಲೈನ್ ಡಯಲ್ ಮತ್ತು TLS ಕ್ಷೇತ್ರಗಳನ್ನು ಬದಲಿಸುತ್ತದೆ.

[`route.default_http_client`](/configuration/route/#default_http_client) ರಿಮೋಟ್ ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ಡೀಫಾಲ್ಟ್ ಕ್ಲೈಂಟ್ ಅನ್ನು ಆಯ್ಕೆ ಮಾಡುತ್ತದೆ. ಲೆಗಸಿ ಫಾಲ್‌ಬ್ಯಾಕ್ ಅನ್ನು (`http_clients` ಸಂಪೂರ್ಣ ಖಾಲಿಯಿದ್ದಾಗ ಡೀಫಾಲ್ಟ್ ಔಟ್‌ಬೌಂಡ್ ಬಳಸುವುದು) ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಇದನ್ನು ಲೆಗಸಿ `download_detour` ರಿಮೋಟ್ ನಿಯಮ ಸೆಟ್ ಆಯ್ಕೆಯೊಂದಿಗೆ sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

**23**:

[HTTP/2](/configuration/shared/http2/) ಮತ್ತು [QUIC](/configuration/shared/quic/) ಪ್ಯಾರಾಮೀಟರ್‌ಗಳನ್ನು ಈಗ QUIC ಆಧಾರಿತ ಔಟ್‌ಬೌಂಡ್‌ಗಳು ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ಮತ್ತು HTTP/2 ಅಥವಾ HTTP/3 ಬಳಸುವ HTTP ಕ್ಲೈಂಟ್‌ಗಳ ನಡುವೆ ಹಂಚಿಕೊಳ್ಳಲಾಗುತ್ತದೆ.

ಇದರೊಂದಿಗೆ Hysteria v1 ಟ್ಯೂನಿಂಗ್ ಕ್ಷೇತ್ರಗಳಾದ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ಮತ್ತು `disable_mtu_discovery` ಅನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಇವುಗಳನ್ನು sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

**24**:

TLS ನ ಇನ್‌ಲೈನ್ ACME ಆಯ್ಕೆಗಳನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಅವುಗಳ ಬದಲು ಹೊಸ [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS ಕ್ಷೇತ್ರದ ಮೂಲಕ ಉಲ್ಲೇಖಿಸುವ [ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರ](/configuration/shared/tls/#certificate_provider) ವ್ಯವಸ್ಥೆಯನ್ನು ಬಳಸಲಾಗುತ್ತದೆ. [ACME](/configuration/shared/certificate-provider/acme/) ಪೂರೈಕೆದಾರರಿಗೆ `account_key`, `key_type`, `profile` (IP ವಿಳಾಸ ಪ್ರಮಾಣಪತ್ರಗಳೂ ಸೇರಿ) ಮತ್ತು `http_client` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. [DNS-01 ಸವಾಲು](/configuration/shared/dns01_challenge/) ಪೂರೈಕೆದಾರರಿಗೆ `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` ಮತ್ತು `override_domain` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. [ವಲಸೆ](/migration/#ಇನ್ಲೈನ್-acme-ಅನ್ನು-ಪ್ರಮಾಣಪತ್ರ-ಪೂರೈಕೆದಾರರಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-inline-acme-to-certificate-provider) ನೋಡಿ.

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) ಮತ್ತು [Tailscale](/configuration/shared/certificate-provider/tailscale/) ನೋಡಿ.

**26**:

ಔಟ್‌ಬೌಂಡ್ TLS ಗೆ [`spoof`](/configuration/shared/tls/#spoof) ಮತ್ತು [`spoof_method`](/configuration/shared/tls/#spoof_method) ಕ್ಷೇತ್ರಗಳನ್ನು, ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆಗೆ [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ಕ್ಷೇತ್ರಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. ಸಕ್ರಿಯಗೊಳಿಸಿದಾಗ SNI ಫಿಲ್ಟರ್ ಮಾಡುವ ಮಧ್ಯವರ್ತಿ ಸಾಧನಗಳನ್ನು ದಾರಿ ತಪ್ಪಿಸಲು ನಿಜವಾದ ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಗೂ ಮೊದಲು ಅನುಮತಿಸಿದ ಪಟ್ಟಿಯಲ್ಲಿರುವ SNI ಹೊಂದಿದ ನಕಲಿ ClientHello ಕಳುಹಿಸಲಾಗುತ್ತದೆ. Linux ಮತ್ತು macOS ನಲ್ಲಿ `CAP_NET_RAW` + `CAP_NET_ADMIN` ಅಥವಾ ರೂಟ್ ಅನುಮತಿ, Windows ನಲ್ಲಿ ನಿರ್ವಾಹಕ ಅನುಮತಿ ಅಗತ್ಯ (ARM64 ಗೆ ಬೆಂಬಲವಿಲ್ಲ).

**27**:

ಔಟ್‌ಬೌಂಡ್ TLS [`engine`](/configuration/shared/tls/#engine) ನ ಹೊಸ `windows` ಮೌಲ್ಯವು Windows ಬಿಲ್ಡ್ 17763 ಅಥವಾ ನಂತರದ ಆವೃತ್ತಿಗಳಲ್ಲಿ SSPI ಬಳಸಿ Schannel ಮೂಲಕ TLS ಹ್ಯಾಂಡ್‌ಶೇಕ್ ನಡೆಸುತ್ತದೆ.

ಔಟ್‌ಬೌಂಡ್ TLS `engine` ನ ಹೊಸ `apple` ಮೌಲ್ಯವು `Network.framework` ಮೂಲಕ TLS ಹ್ಯಾಂಡ್‌ಶೇಕ್ ನಡೆಸುತ್ತದೆ. [HTTP ಕ್ಲೈಂಟ್ `engine`](/configuration/shared/http-client/#engine) ನ ಹೊಸ `apple` ಮೌಲ್ಯವು `NSURLSession` ಮೂಲಕ HTTP ವಿನಂತಿಗಳನ್ನು ಕಳುಹಿಸುತ್ತದೆ.

**28**:

ಹೊಸ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ಕ್ಷೇತ್ರ tailnet ಪೋರ್ಟ್ 22 ರಲ್ಲಿ Tailscale SSH ಸರ್ವರ್ ಚಲಾಯಿಸುತ್ತದೆ. Tailscale ನಿರ್ವಾಹಕ ಕನ್ಸೋಲ್‌ನ SSH ACL ಪ್ರವೇಶವನ್ನು ನಿಯಂತ್ರಿಸುತ್ತದೆ.

[Tailscale](/configuration/endpoint/tailscale/) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳು ಈಗ [Taildrop](https://tailscale.com/kb/1106/taildrop) ಅನ್ನೂ ಬೆಂಬಲಿಸುತ್ತವೆ. ಬಂದ ಫೈಲ್‌ಗಳನ್ನು [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ಮೂಲಕ ಕಾನ್ಫಿಗರ್ ಮಾಡಿದ ಡೈರೆಕ್ಟರಿಯಲ್ಲಿ ಸಂಗ್ರಹಿಸಲಾಗುತ್ತದೆ. ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು, Dashboard ಅಥವಾ `sing-box api` ಆಜ್ಞೆಯ ಮೂಲಕ ಫೈಲ್‌ಗಳನ್ನು ಕಳುಹಿಸಬಹುದು ಮತ್ತು ನಿರ್ವಹಿಸಬಹುದು.

**29**:

sing-box ಈಗ ತನ್ನ ಕಾನ್ಫಿಗರೇಶನ್‌ಗಾಗಿ [JSON Schema](/configuration/schema/) ಒದಗಿಸುತ್ತದೆ. ಇದರಿಂದ ಹೊಂದಾಣಿಕೆಯ ಎಡಿಟರ್‌ಗಳಲ್ಲಿ ಸ್ವಯಂಪೂರ್ಣಗೊಳಿಸುವಿಕೆ ಮತ್ತು ಪರಿಶೀಲನೆ ಸಾಧ್ಯವಾಗುತ್ತದೆ. ಹೊಸ ಉನ್ನತ ಮಟ್ಟದ `$schema` ಕ್ಷೇತ್ರದ ಮೂಲಕ ದಾಖಲಾತಿಯೊಂದಿಗೆ ಪ್ರಕಟಿಸಿದ ಸ್ಕೀಮಾ ಆಯ್ಕೆ ಮಾಡಬಹುದು. ಹೊಸ `sing-box schema` ಆಜ್ಞೆ ಪ್ರಸ್ತುತ ಬೈನರಿ ಮತ್ತು ಅದರ ಬಿಲ್ಡ್ ಟ್ಯಾಗ್‌ಗಳಿಗೆ ಹೊಂದುವ ಸ್ಕೀಮಾ ರಚಿಸುತ್ತದೆ.

**30**:

ನಿಯಮ ಸೆಟ್‌ನಲ್ಲಿನ [`tag`](/configuration/rule-set/#tag) ಕ್ಷೇತ್ರ ಈಗ ಟ್ಯಾಗ್‌ಗಳ ಪಟ್ಟಿಯನ್ನು ಸ್ವೀಕರಿಸುತ್ತದೆ. ಇದರಿಂದ ಒಂದೇ ಬಾರಿ ಉಳಿದ ಆಯ್ಕೆಗಳನ್ನು ಹಂಚಿಕೊಳ್ಳುವ ಹಲವು ನಿಯಮ ಸೆಟ್‌ಗಳನ್ನು ವ್ಯಾಖ್ಯಾನಿಸಬಹುದು. `path` ಅಥವಾ `url` ರಲ್ಲಿನ `{tag}` ಪ್ಲೇಸ್‌ಹೋಲ್ಡರ್ ಬದಲು ಪ್ರತಿ ಟ್ಯಾಗ್ ಬಳಸಲಾಗುತ್ತದೆ. ಹೊಸ [`initial_path`](/configuration/rule-set/#initial_path) ಆಯ್ಕೆಯು ರಿಮೋಟ್ ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ಆರಂಭಿಕ ವಿಷಯ ಒದಗಿಸುತ್ತದೆ.

**31**:

ಹೊಸ [sing-box for Desktop](/clients/desktop/) ಕ್ಲೈಂಟ್ ಇತರ ಪ್ರಮಾಣಿತ sing-box ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳ ಅನುಭವವನ್ನೇ ನೀಡುತ್ತದೆ. ಇದನ್ನು Windows 10+ (x64 / x86 / arm64) ಮತ್ತು Linux (x64 / arm64 / armv7l) ಗಾಗಿ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ಮೂಲಕ ವಿತರಿಸಲಾಗುತ್ತದೆ.

**32**:

iOS [sing-box for Apple](/clients/apple/) ಕ್ಲೈಂಟ್‌ನ ಹೊಸ ಜೈಲ್‌ಬ್ರೇಕ್ ಬಿಲ್ಡ್ ಲಭ್ಯವಿದೆ. ರೂಟ್‌ಲೆಸ್ iOS 15.0+ ಗಾಗಿ ಇದನ್ನು [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ಮೂಲಕ `.deb` ರೂಪದಲ್ಲಿ ವಿತರಿಸಲಾಗುತ್ತದೆ (`SFI-iphoneos-arm64.deb`). App Store ಮತ್ತು TestFlight ಬಿಲ್ಡ್‌ಗಳಿಗಿಂತ ಭಿನ್ನವಾಗಿ, ಇದು ಸಾಧನದಲ್ಲೇ [Tailscale SSH ಸರ್ವರ್](/configuration/endpoint/tailscale/#ssh_server) ಚಲಾಯಿಸಬಹುದು ಮತ್ತು ರೂಟ್ ಹಾಗೂ DNS ನಿಯಮಗಳಲ್ಲಿ [ಪ್ರಕ್ರಿಯೆ ಹೊಂದಾಣಿಕೆ](/configuration/route/rule/#process_name) ಗೆ ಬೆಂಬಲ ನೀಡುತ್ತದೆ.

**33**:

Linux ಪ್ಯಾಕೇಜ್‌ಗಳು ಮತ್ತು Docker ಇಮೇಜ್‌ಗಳನ್ನು ಈಗ ನಾಲ್ಕು ಚಾನಲ್‌ಗಳಲ್ಲಿ ಪ್ರಕಟಿಸಲಾಗುತ್ತದೆ: `sing-box` / `latest` (ಸ್ಥಿರ ಬಿಡುಗಡೆ), `sing-box-beta` / `latest-beta` (ಸ್ಥಿರ ಪೂರ್ವ ಬಿಡುಗಡೆ), `sing-box-testing` / `latest-testing` (ಪರೀಕ್ಷಾ ಶಾಖೆ) ಮತ್ತು `sing-box-oldstable` / `latest-oldstable` (ಹಿಂದಿನ ಸ್ಥಿರ ಶಾಖೆ).

**34**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.14.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.25 ಅಗತ್ಯವಿದೆ.

#### 1.14.0-rc.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.21

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-rc.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.20

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-rc.2

* Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಕ್ಲೈಂಟ್‌ಗಳನ್ನು ಹೊಸ Apple ಡೆವಲಪರ್ ಖಾತೆಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

macOS ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಕ್ಲೈಂಟ್‌ಗೆ ಹಿಂದಿನ ಪ್ರೊಫೈಲ್‌ಗಳು ಮತ್ತು ಸೆಟ್ಟಿಂಗ್‌ಗಳು ವರ್ಗಾವಣೆಯಾಗುವುದಿಲ್ಲ. [ವಲಸೆ](/migration/#macos-ಸ್ಟ್ಯಾಂಡ್ಅಲೋನ್-ಕ್ಲೈಂಟ್-ಡೇಟಾ-ವಲಸೆ-ಮಾಡಿ-migrate-the-macos-standalone-client-data) ನೋಡಿ.

#### 1.14.0-rc.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.19

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-beta.16

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-beta.15

* `api` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* Taildrop ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ `listen_port` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ `sing-box api` ಆಜ್ಞೆ [API ಸೇವೆ](/configuration/service/api/) ಗೆ CLI ಕ್ಲೈಂಟ್ ಆಗಿದೆ. ಇದು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಮತ್ತು Dashboard ನಲ್ಲಿ ಲಭ್ಯವಿರುವ ಅದೇ ಕಾರ್ಯಾಚರಣೆಗಳನ್ನು ಒದಗಿಸುತ್ತದೆ.

**2**:

[Tailscale](/configuration/endpoint/tailscale/) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳು ಈಗ Tailscale ನ ಫೈಲ್ ಹಂಚಿಕೆ ವೈಶಿಷ್ಟ್ಯವಾದ [Taildrop](https://tailscale.com/kb/1106/taildrop) ಅನ್ನು ಬೆಂಬಲಿಸುತ್ತವೆ. ಬಂದ ಫೈಲ್‌ಗಳನ್ನು ಹೊಸ [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ಆಯ್ಕೆಯ ಮೂಲಕ ಕಾನ್ಫಿಗರ್ ಮಾಡಿದ ಡೈರೆಕ್ಟರಿಯಲ್ಲಿ (ಡೀಫಾಲ್ಟ್ ಆಗಿ `Taildrop`) ಸಂಗ್ರಹಿಸಲಾಗುತ್ತದೆ. ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು, Dashboard ಅಥವಾ ಹೊಸ `sing-box api` ಆಜ್ಞೆಯ ಮೂಲಕ ಫೈಲ್‌ಗಳನ್ನು ಕಳುಹಿಸಬಹುದು ಮತ್ತು ನಿರ್ವಹಿಸಬಹುದು.

#### 1.14.0-beta.14

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.18

* naiveproxy ಅನ್ನು v150.0.7871.63-1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-beta.10

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-beta.7

* Hysteria2 ಗೆ Chrome QUIC ಫಿಂಗರ್‌ಪ್ರಿಂಟ್ ಅನುಕರಣೆ ಸೇರಿಸಲಾಗಿದೆ **1**
* quic-go ಅನ್ನು v0.61.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* tailscale ಅನ್ನು v1.102.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gvisor ಅನ್ನು 20260727.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Hysteria2 ಕ್ಲೈಂಟ್ ಸಂಪರ್ಕಗಳು ಈಗ ಡೀಫಾಲ್ಟ್ ಆಗಿ Chrome ನ QUIC ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಅನ್ನು ಅನುಕರಿಸುತ್ತವೆ. ಇದರಿಂದ ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಫಿಂಗರ್‌ಪ್ರಿಂಟ್ ಮೂಲಕ ಟ್ರಾಫಿಕ್ ಗುರುತಿಸುವುದು ಕಷ್ಟವಾಗುತ್ತದೆ. Chrome Ed25519 ಗೆ ಬೆಂಬಲ ಘೋಷಿಸದ ಕಾರಣ Ed25519 ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಬಳಸುವ ಸರ್ವರ್‌ಗಳಲ್ಲಿ ಹ್ಯಾಂಡ್‌ಶೇಕ್ ವಿಫಲವಾಗುತ್ತದೆ. [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) ನೋಡಿ.

#### 1.14.0-beta.5

* AnyTLS ವಿನಂತಿಗಳಿಂದ ಡೀಫಾಲ್ಟ್ ಆಗಿ ಕ್ಲೈಂಟ್ ಮೆಟಾಡೇಟಾ ತೆಗೆದುಹಾಕಲಾಗಿದೆ **1**
* naiveproxy ಅನ್ನು v150.0.7871.63-1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

AnyTLS ಕ್ಲೈಂಟ್ ಅನುಷ್ಠಾನವು **ಓಪನ್ ಸೋರ್ಸ್ ಸರ್ವರ್ ಬಳಸದ** ಮೆಟಾಡೇಟಾ ಅಪ್‌ಲೋಡ್ ಮಾಡುತ್ತದೆ ಎಂದು ನಾವು ಕಂಡುಕೊಂಡಿದ್ದೇವೆ. ಕೆಲವು ಮಾರಾಟಗಾರರು ಅದರಿಂದ ಬಳಕೆದಾರರ ವಿವರಗಳನ್ನು ಕಲೆಹಾಕಿ ಅವರ ವಿರುದ್ಧ ತಾರತಮ್ಯ ಮಾಡುತ್ತಿರುವ ವರದಿಗಳಿವೆ. ಈಗ ನಾವು ಅದನ್ನು ಡೀಫಾಲ್ಟ್ ಆಗಿ ಖಾಲಿ ಬಿಡುತ್ತೇವೆ ಮತ್ತು ನಿಮಗೆ ಅದನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಲು ಅವಕಾಶ ನೀಡುತ್ತೇವೆ. [AnyTLS ಕ್ಲೈಂಟ್ ಮೆಟಾಡೇಟಾ](/manual/misc/anytls-client-metadata/) ನೋಡಿ.

#### 1.13.16

* AnyTLS ವಿನಂತಿಗಳಿಂದ ಡೀಫಾಲ್ಟ್ ಆಗಿ ಕ್ಲೈಂಟ್ ಮೆಟಾಡೇಟಾ ತೆಗೆದುಹಾಕಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

AnyTLS ಕ್ಲೈಂಟ್ ಅನುಷ್ಠಾನವು **ಓಪನ್ ಸೋರ್ಸ್ ಸರ್ವರ್ ಬಳಸದ** ಮೆಟಾಡೇಟಾ ಅಪ್‌ಲೋಡ್ ಮಾಡುತ್ತದೆ ಎಂದು ನಾವು ಕಂಡುಕೊಂಡಿದ್ದೇವೆ. ಕೆಲವು ಮಾರಾಟಗಾರರು ಅದರಿಂದ ಬಳಕೆದಾರರ ವಿವರಗಳನ್ನು ಕಲೆಹಾಕಿ ಅವರ ವಿರುದ್ಧ ತಾರತಮ್ಯ ಮಾಡುತ್ತಿರುವ ವರದಿಗಳಿವೆ. ಈಗ ನಾವು ಅದನ್ನು ಡೀಫಾಲ್ಟ್ ಆಗಿ ಖಾಲಿ ಬಿಡುತ್ತೇವೆ ಮತ್ತು ನಿಮಗೆ ಅದನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಲು ಅವಕಾಶ ನೀಡುತ್ತೇವೆ. [AnyTLS ಕ್ಲೈಂಟ್ ಮೆಟಾಡೇಟಾ](/manual/misc/anytls-client-metadata/) ನೋಡಿ.

#### 1.14.0-beta.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.15

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

sing-box ಈಗ ತನ್ನ ಕಾನ್ಫಿಗರೇಶನ್‌ಗಾಗಿ JSON Schema ಒದಗಿಸುತ್ತದೆ. ಇದರಿಂದ ಹೊಂದಾಣಿಕೆಯ ಎಡಿಟರ್‌ಗಳಲ್ಲಿ ಸ್ವಯಂಪೂರ್ಣಗೊಳಿಸುವಿಕೆ ಮತ್ತು ಪರಿಶೀಲನೆ ಸಾಧ್ಯವಾಗುತ್ತದೆ. ಹೊಸ ಉನ್ನತ ಮಟ್ಟದ `$schema` ಕ್ಷೇತ್ರದ ಮೂಲಕ ದಾಖಲಾತಿಯೊಂದಿಗೆ ಪ್ರಕಟಿಸಿದ ಸ್ಕೀಮಾ ಆಯ್ಕೆ ಮಾಡಬಹುದು. ಹೊಸ `sing-box schema` ಆಜ್ಞೆ ಪ್ರಸ್ತುತ ಬೈನರಿ ಮತ್ತು ಅದರ ಬಿಲ್ಡ್ ಟ್ಯಾಗ್‌ಗಳಿಗೆ ಹೊಂದುವ ಸ್ಕೀಮಾ ರಚಿಸುತ್ತದೆ.

macOS, Android, Windows ಮತ್ತು Linux ನ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ JSON ಎಡಿಟರ್ ಅನುಭವವನ್ನೂ ಸುಧಾರಿಸಲಾಗಿದೆ ಮತ್ತು ಸ್ಕೀಮಾ ಆಧಾರಿತ ಸ್ವಯಂಪೂರ್ಣಗೊಳಿಸುವಿಕೆಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ.

#### 1.14.0-beta.1

* ನಿಯಮ ಸೆಟ್ ಹೊಂದಾಣಿಕೆಯ ಅಸ್ಪಷ್ಟ ನಿಯಮಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* DNS ಪ್ರತಿಕ್ರಿಯೆಗಳ ಸಮಾನಾಂತರ ಮೌಲ್ಯಮಾಪನಕ್ಕೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ನಿಯಮ ಸೆಟ್ ಹೊಂದಾಣಿಕೆಯನ್ನು ಯಾವಾಗಲೂ ವಿಲೀನಗೊಂಡ ಹೊಂದಾಣಿಕೆ ಎಂದೇ ವಿವರಿಸಲಾಗಿದೆ. ಅಂದರೆ ನಿಯಮ ಸೆಟ್‌ನಲ್ಲಿನ ನಿಯಮಗಳ ಕ್ಷೇತ್ರಗಳನ್ನು ಅದನ್ನು ಉಲ್ಲೇಖಿಸುವ ನಿಯಮದಲ್ಲಿ ವಿಲೀನಗೊಂಡಂತೆ ಪರಿಗಣಿಸಲಾಗುತ್ತದೆ. ಆದರೆ ನಿಯಮ ಸೆಟ್‌ನಲ್ಲಿ `invert` ಇಲ್ಲದ ಒಂದೇ `default` ನಿಯಮ ಇದ್ದಾಗ ಮಾತ್ರ ಈ ವಿವರಣೆ ಸಹಜವಾಗಿ ಅರ್ಥವಾಗುತ್ತದೆ. ಈಗ ವಿಲೀನಗೊಂಡ ಹೊಂದಾಣಿಕೆಯನ್ನು ಈ ಸಂದರ್ಭಕ್ಕೆ ಮಾತ್ರ ಸೀಮಿತಗೊಳಿಸಲಾಗಿದೆ. ಉಲ್ಲೇಖಿಸಿದ ಬೇರೆ ಯಾವುದೇ ನಿಯಮ ಸೆಟ್ ಅನ್ನು `other field` ಎಂದು ಪರಿಗಣಿಸಲಾಗುತ್ತದೆ. ಅದರ ಯಾವುದೇ ನಿಯಮ ಪ್ರತ್ಯೇಕವಾಗಿ ಹೊಂದಿದರೂ ಸಾಕು. ತಿದ್ದುಪಡಿ ಮಾಡಿದ ಸಂದರ್ಭಗಳಲ್ಲಿ ಹಿಂದಿನ ನಡವಳಿಕೆ ಅಸ್ಪಷ್ಟವಾಗಿತ್ತು, ನಿರೀಕ್ಷೆಗೆ ವಿರುದ್ಧವಾಗಿತ್ತು ಮತ್ತು ಅರ್ಥಮಾಡಿಕೊಳ್ಳಲು ಕಷ್ಟವಾಗಿತ್ತು. ಹೀಗಾಗಿ ಇದನ್ನು ಹೊಂದಾಣಿಕೆ ಮುರಿಯುವ ಬದಲಾವಣೆ ಎಂದು ನಾವು ಪರಿಗಣಿಸುವುದಿಲ್ಲ. ತಮ್ಮ ಕಾನ್ಫಿಗರೇಶನ್ ಏಕೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತಿದೆ ಎಂಬುದು ಅದನ್ನು ಬರೆದವರಿಗೇ ತಿಳಿದಿರದ ಸಂದರ್ಭಗಳು ಇದಕ್ಕೆ ಅಪವಾದ.

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) ಕ್ರಿಯೆ ಈಗ ಪ್ರತಿ ಪ್ರತಿಕ್ರಿಯೆಗೆ `tag` ನೀಡಬಹುದು. ಹೀಗಾಗಿ ಅನೇಕ ಪ್ರತಿಕ್ರಿಯೆಗಳನ್ನು ಒಂದೇ ವೇಳೆ ಮೌಲ್ಯಮಾಪನ ಮಾಡಿ ಉಳಿಸಿಕೊಂಡು, ಟ್ಯಾಗ್ ಹೊಂದಿರುವ [`match_response`](/configuration/dns/rule/#match_response) ನಿಯಮಗಳ ಮೂಲಕ ಆಯ್ಕೆ ಮಾಡಬಹುದು. ಹೊಸ [`race`](/configuration/dns/rule_action/#race) ಕ್ಷೇತ್ರ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ಅವಲಂಬಿಸುವ ನಿಯಮಗಳು ಸಮಾನಾಂತರವಾಗಿ ಸ್ಪರ್ಧಿಸಲು ಅನುವು ಮಾಡಿಕೊಡುತ್ತದೆ. ಮೊದಲು ಹೊಂದುವ ನಿಯಮ ಜಾರಿಗೆ ಬರುತ್ತದೆ ಮತ್ತು ಉಳಿದ ಕ್ವೆರಿ‌ಗಳು ರದ್ದಾಗುತ್ತವೆ. ಸ್ಪರ್ಧೆಯ ಫಲಿತಾಂಶ ಬಾಕಿ ಇರುವಾಗಲೇ ಹೊಸ `speculative` ಆಯ್ಕೆಯಿಂದ `evaluate` ಮತ್ತು `route` ಕ್ವೆರಿ‌ಗಳನ್ನು ಆರಂಭಿಸಬಹುದು. ಇದರಿಂದ ವಿಳಂಬ ಕಡಿಮೆಯಾಗುತ್ತದೆ, ಆದರೆ ಕೆಲವು ಕ್ವೆರಿಗಳು ಬಳಕೆಯಾಗದೆ ಹೋಗಬಹುದು.

#### 1.14.0-alpha.50

* ಇತರ ಅನುಷ್ಠಾನಗಳೊಂದಿಗೆ OpenVPN ನ ಹೊಂದಾಣಿಕೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ಇತರ ಅನುಷ್ಠಾನಗಳೊಂದಿಗೆ OpenConnect ನ ಹೊಂದಾಣಿಕೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **2**
* Fortinet ಹೋಸ್ಟ್ ಪರಿಶೀಲನೆಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಸ್ಥಿರ ಕೀ ಮೋಡ್, ಹೆಚ್ಚುವರಿ ಲೆಗಸಿ ಸೈಫರ್‌ಗಳು ಮತ್ತು ಡೈಜೆಸ್ಟ್‌ಗಳು ಹಾಗೂ OpenVPN ಗೆ ಹೊಂದುವ ಪ್ರಮಾಣಪತ್ರ ಉದ್ದೇಶ, ಕೀ ಬಳಕೆ, ವಿಸ್ತೃತ ಕೀ ಬಳಕೆ ಮತ್ತು ಪ್ರಮಾಣಪತ್ರ ಪ್ರೊಫೈಲ್ ಪರಿಶೀಲನೆಗಳಿಂದ OpenVPN ಕ್ಲೈಂಟ್ ಮತ್ತು ಸರ್ವರ್ ಈಗ ಇನ್ನಷ್ಟು ಅಸ್ತಿತ್ವದಲ್ಲಿರುವ ವ್ಯವಸ್ಥೆಗಳೊಂದಿಗೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತವೆ. ಟನಲ್ ವಿಳಾಸ ನಿಯೋಜನೆ, MSS ಲೆಕ್ಕಾಚಾರ, ರಿಪ್ಲೇ ವಿಂಡೋಗಳು, ಟೈಮರ್‌ಗಳು ಮತ್ತು TLS ಮರುಸಂಧಾನಕ್ಕೆ ಇನ್ನಷ್ಟು OpenVPN ಆಯ್ಕೆಗಳನ್ನೂ ಬೆಂಬಲಿಸುತ್ತವೆ. ಹೊಸ [OpenVPN DNS ಸರ್ವರ್](/configuration/dns/server/openvpn/) OpenVPN ಸರ್ವರ್‌ಗಳು ಕಳುಹಿಸುವ ಆಧುನಿಕ ಮತ್ತು ಲೆಗಸಿ DNS ಆಯ್ಕೆಗಳನ್ನು ಬಳಸಬಹುದು. sing-box ಸರ್ವರ್ ಎರಡೂ ರೂಪಗಳನ್ನು ಕಳುಹಿಸಬಹುದು.

**2**:

OpenConnect ಕ್ಲೈಂಟ್ ಈಗ ಅಸ್ತಿತ್ವದಲ್ಲಿರುವ ದೃಢೀಕರಣ ಸೆಷನ್‌ಗಳು, OIDC Bearer ದೃಢೀಕರಣ, ಹೆಚ್ಚುವರಿ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಮತ್ತು AnyConnect ಮೊಬೈಲ್ ಗುರುತಿನ ಕ್ಷೇತ್ರಗಳು ಹಾಗೂ AnyConnect ಸಂಕುಚನವನ್ನು ಬೆಂಬಲಿಸುತ್ತದೆ. MTU, DPD ಮತ್ತು ಮರುಸಂಪರ್ಕದ ಸಮಯ, TCP ಕೀಪ್ ಅಲೈವ್, TLS ವಿಶ್ವಾಸ ಮತ್ತು ಪ್ರಮಾಣಪತ್ರ ಪಿನ್ನಿಂಗ್ ನಿಯಂತ್ರಣಗಳಿಗೂ ಬೆಂಬಲವಿದೆ. ಹೊಸ [OpenConnect DNS ಸರ್ವರ್](/configuration/dns/server/openconnect/) ಕಳುಹಿಸಲಾದ ಸ್ಪ್ಲಿಟ್-DNS ರಿಸಾಲ್ವರ್‌ಗಳನ್ನು ಮತ್ತು ಸಕ್ರಿಯಗೊಳಿಸಿದಾಗ ಕಳುಹಿಸಲಾದ ಸಾಮಾನ್ಯ ರಿಸಾಲ್ವರ್‌ಗಳನ್ನು ಬಳಸಬಹುದು.

**3**:

[OpenConnect ಕ್ಲೈಂಟ್](/configuration/endpoint/openconnect/) ಎಂಡ್‌ಪಾಯಿಂಟ್ ಈಗ ಹೊಸ [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ಆಯ್ಕೆಯ ಮೂಲಕ Fortinet ಹೋಸ್ಟ್ ಪರಿಶೀಲನೆಯ ಫಲಿತಾಂಶಗಳನ್ನು ಸಲ್ಲಿಸಬಹುದು.

#### 1.14.0-alpha.48

* AnyConnect ಗೆ SSO ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* [ಡೆಸ್ಕ್‌ಟಾಪ್ ಕ್ಲೈಂಟ್ ಆ್ಯಪ್](/clients/desktop/) ಗೆ Linux ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[OpenConnect ಕ್ಲೈಂಟ್](/configuration/endpoint/openconnect/) ಎಂಡ್‌ಪಾಯಿಂಟ್ ಈಗ Cisco AnyConnect ಸರ್ವರ್‌ಗಳಿಗೆ SSO (ಏಕ ಸೈನ್-ಆನ್) ದೃಢೀಕರಣವನ್ನು ಬೆಂಬಲಿಸುತ್ತದೆ. ಇದು sing-box ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳ ಮೂಲಕ ಲಭ್ಯವಿದೆ.

**2**:

Linux ಗಾಗಿ (x64 / arm64 / armv7l) [sing-box for Desktop](/clients/desktop/) ಕ್ಲೈಂಟ್ ಈಗ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ಮೂಲಕ ಲಭ್ಯವಿದೆ.

#### 1.14.0-alpha.47

* OpenVPN ಕ್ಲೈಂಟ್ ಮತ್ತು ಸರ್ವರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* OpenConnect ಕ್ಲೈಂಟ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [OpenVPN ಕ್ಲೈಂಟ್](/configuration/endpoint/openvpn-client/) ಮತ್ತು [OpenVPN ಸರ್ವರ್](/configuration/endpoint/openvpn-server/) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳು ಪ್ರಮಾಣಿತ OpenVPN ಕ್ಲೈಂಟ್‌ಗಳು ಮತ್ತು ಸರ್ವರ್‌ಗಳ ಜೊತೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತವೆ. sing-box ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಮತ್ತು [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ಮೂಲಕ ಸಂವಾದಾತ್ಮಕ ಕ್ಲೈಂಟ್ ದೃಢೀಕರಣ ಲಭ್ಯವಿದೆ.

**2**:

ಹೊಸ [OpenConnect ಕ್ಲೈಂಟ್](/configuration/endpoint/openconnect/) ಎಂಡ್‌ಪಾಯಿಂಟ್ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ಮತ್ತು Juniper Network Connect VPN ಸರ್ವರ್‌ಗಳನ್ನು ಬೆಂಬಲಿಸುತ್ತದೆ. sing-box ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಮತ್ತು [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ಮೂಲಕ ಸಂವಾದಾತ್ಮಕ ದೃಢೀಕರಣ ಲಭ್ಯವಿದೆ.

#### 1.14.0-alpha.46

* ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ಬಹು ಟ್ಯಾಗ್‌ಗಳ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಹೊಸ UDP NAT ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ನಿಯಮ ಸೆಟ್‌ನಲ್ಲಿನ [`tag`](/configuration/rule-set/#tag) ಕ್ಷೇತ್ರ ಈಗ ಟ್ಯಾಗ್‌ಗಳ ಪಟ್ಟಿಯನ್ನು ಸ್ವೀಕರಿಸುತ್ತದೆ. ಇದರಿಂದ ಒಂದೇ ಬಾರಿ ಉಳಿದ ಆಯ್ಕೆಗಳನ್ನು ಹಂಚಿಕೊಳ್ಳುವ ಹಲವು ನಿಯಮ ಸೆಟ್‌ಗಳನ್ನು ವ್ಯಾಖ್ಯಾನಿಸಬಹುದು. `path` ಅಥವಾ `url` ರಲ್ಲಿನ `{tag}` ಪ್ಲೇಸ್‌ಹೋಲ್ಡರ್ ಬದಲು ಪ್ರತಿ ಟ್ಯಾಗ್ ಬಳಸಲಾಗುತ್ತದೆ.

**2**:

ಹೊಸ [UDP NAT](/configuration/shared/udp-nat/) ಕ್ಷೇತ್ರಗಳಾದ [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ಮತ್ತು [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) ಮೂಲಕ TUN ಮತ್ತು TProxy ಇನ್‌ಬೌಂಡ್‌ಗಳಿಗೆ ಮತ್ತು WireGuard ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ NAT ಮ್ಯಾಪಿಂಗ್, ಫಿಲ್ಟರಿಂಗ್ ನಡವಳಿಕೆ ಮತ್ತು UDP NAT ಸೆಷನ್‌ಗಳ ಗರಿಷ್ಠ ಸಂಖ್ಯೆಯನ್ನು ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

#### 1.14.0-alpha.45

* Windows ಕ್ಲೈಂಟ್ ಆ್ಯಪ್ ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Windows ಕ್ಲೈಂಟ್](/clients/desktop/) ಈಗ ಅಪ್‌ಡೇಟರ್ ಒಳಗೊಂಡಿದೆ. Windows ನ ಸ್ವಂತ ಹಂಚಿಕೆ ಸೌಲಭ್ಯದಿಂದ sing-box ಪ್ರೊಫೈಲ್‌ಗಳು ಮತ್ತು JSON ಫೈಲ್‌ಗಳನ್ನು ಹಂಚಿಕೊಳ್ಳಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ. Tailscale SSH ಟರ್ಮಿನಲ್ ಸರಿಪಡಿಸಲಾಗಿದೆ. [Tailscale SSH ಸರ್ವರ್](/configuration/endpoint/tailscale/#ssh_server) ಈಗ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ನಲ್ಲಿ ಯಾವುದೇ ಸ್ಥಳೀಯ ಬಳಕೆದಾರರಿಗಾಗಿ ಸೆಷನ್ ಆರಂಭಿಸಬಹುದು. ಕಮಾಂಡ್ ಲೈನ್ ಕ್ಲೈಂಟ್ ಇನ್ನೂ sing-box ಚಲಾಯಿಸುವ ಬಳಕೆದಾರರಿಗೆ ಮಾತ್ರ ಸೀಮಿತವಾಗಿದೆ. ಜೊತೆಗೆ ನೆಟ್‌ವರ್ಕ್‌ಗೆ ಸಂಬಂಧಿಸದ ವಿಶೇಷ ಅನುಮತಿಗಳನ್ನು ಬಳಸುವ ಕಾನ್ಫಿಗರೇಶನ್‌ಗಳನ್ನು ಈಗ ಡೀಫಾಲ್ಟ್ ಆಗಿ ತಿರಸ್ಕರಿಸಲಾಗುತ್ತದೆ. ಅವುಗಳನ್ನು ಅನುಮತಿಸಲು ಅಸುರಕ್ಷಿತ ಮೋಡ್ ಲಭ್ಯವಿದೆ.

#### 1.14.0-alpha.44

* ನಮ್ಮ [ಹೊಸ Windows ಕ್ಲೈಂಟ್ ಆ್ಯಪ್](/clients/desktop/) ಅನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [Windows ಕ್ಲೈಂಟ್](/clients/desktop/) ಇತರ ಪ್ರಮಾಣಿತ sing-box ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳ ಅನುಭವವನ್ನೇ ನೀಡುತ್ತದೆ. Windows 10+ (x64 / x86 / arm64) ಗಾಗಿ ಇದನ್ನು [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ಮೂಲಕ ಇನ್‌ಸ್ಟಾಲರ್ ರೂಪದಲ್ಲಿ ವಿತರಿಸಲಾಗುತ್ತದೆ (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* ನೆಟ್‌ವರ್ಕ್ ನೇಮ್‌ಸ್ಪೇಸ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [`network_namespaces`](/configuration/network-namespace/) ಆಯ್ಕೆ ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ Linux ನೆಟ್‌ವರ್ಕ್ ನೇಮ್‌ಸ್ಪೇಸ್‌ಗಳನ್ನು ವ್ಯಾಖ್ಯಾನಿಸುತ್ತದೆ. ಹೊಸ tun [`netns`](/configuration/inbound/tun/#netns) ಕ್ಷೇತ್ರದಿಂದ ಮತ್ತು ಈಗಿರುವ [ಲಿಸನ್](/configuration/shared/listen/#netns) ಹಾಗೂ [ಡಯಲ್](/configuration/shared/dial/#netns) `netns` ಕ್ಷೇತ್ರಗಳಿಂದ ಟ್ಯಾಗ್ ಮೂಲಕ ಇವನ್ನು ಉಲ್ಲೇಖಿಸಬಹುದು.

[`unshare`](/configuration/network-namespace/unshare/) ಪ್ರಕಾರವು ರೂಟ್ ಅನುಮತಿ ಇಲ್ಲದೆ ಆರಂಭದಲ್ಲೇ ನೇಮ್‌ಸ್ಪೇಸ್ ಅನ್ನು ರಚಿಸುತ್ತದೆ. ರೂಟ್ ಅನುಮತಿ ಇಲ್ಲದ sing-box ನೇಮ್‌ಸ್ಪೇಸ್ ಒಳಗೆ tun ಅನ್ನು (`auto_route` ಮತ್ತು `auto_redirect` ಸಹಿತ) ಒದಗಿಸಬಹುದು. `nsenter` ಬಳಸಿ ಇದನ್ನು ಪ್ರವೇಶಿಸಬಹುದು.

#### 1.14.0-alpha.42

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.41

* Windows ಗೆ bridge ಸೇರಿಸಲಾಗಿದೆ **1**
* bridge ಗೆ `preferred_by` ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* Hysteria2 realm ಗೆ IP ಆವೃತ್ತಿಯ ನಿರ್ಬಂಧ ಸೇರಿಸಲಾಗಿದೆ **3**
* Hysteria2 realm ಗೆ ಪೋರ್ಟ್ ಮ್ಯಾಪಿಂಗ್ ಸೇರಿಸಲಾಗಿದೆ **4**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[`bridge`](/configuration/outbound/bridge/) ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಈಗ Windows ನಲ್ಲಿ ಬೆಂಬಲವಿದೆ. WinDivert ಮೂಲಕ ಇದನ್ನು ಅಳವಡಿಸಲಾಗಿದೆ ಮತ್ತು ನಿರ್ವಾಹಕ ಅನುಮತಿ ಬೇಕು.

**2**:

[`bridge`](/configuration/outbound/bridge/) ಔಟ್‌ಬೌಂಡ್ ಈಗ [`preferred_by`](/configuration/route/rule/#preferred_by) ರೂಟ್ ನಿಯಮ ಅಂಶದೊಂದಿಗೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತದೆ. `route` ನಿಯಮದಲ್ಲಿ `preferred_by` ಅನ್ನು ಪೂರ್ವಷರತ್ತಾಗಿ ಬಳಸಲು ಶಿಫಾರಸು ಮಾಡಲಾಗಿದೆ. ಇದು [ಪ್ರೀ-ಮ್ಯಾಚ್](/configuration/shared/pre-match/) ನಲ್ಲಿ ಮಾತ್ರ ಹೊಂದಿಕೆಯಾಗುತ್ತದೆ ಮತ್ತು ರೂಟ್ ಮಾಡಲಾಗದ ಸ್ಥಳೀಯ ವಿಳಾಸಗಳನ್ನು ಹೊರಗಿಡುತ್ತದೆ.

**3**:

ಹೊಸ [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರ realm ಸಂಪರ್ಕಗಳನ್ನು (STUN, ಹೋಲ್ ಪಂಚಿಂಗ್ ಮತ್ತು ಅವುಗಳಿಂದ ರೂಪುಗೊಳ್ಳುವ QUIC ಮಾರ್ಗ) ಒಂದೇ IP ಆವೃತ್ತಿಗೆ ಸೀಮಿತಗೊಳಿಸುತ್ತದೆ.

**4**:

ಹೊಸ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರ UPnP ಅಥವಾ NAT-PMP ಮೂಲಕ ಸ್ಥಳೀಯ ಗೇಟ್‌ವೇಯಲ್ಲಿ UDP ಪೋರ್ಟ್ ಮ್ಯಾಪಿಂಗ್ ನಿರ್ವಹಿಸುತ್ತದೆ. ಇದನ್ನು ಬೆಂಬಲಿಸುವ ಗೇಟ್‌ವೇಗಳ ಹಿಂದೆ ಹೋಲ್ ಪಂಚಿಂಗ್ ಹೆಚ್ಚು ವಿಶ್ವಾಸಾರ್ಹವಾಗುತ್ತದೆ.

#### 1.14.0-alpha.40

* bridge ಔಟ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ `bridge` ಔಟ್‌ಬೌಂಡ್ ಎಂಬುದು `direct` ಗೆ ಸಮಾನವಾದ L3 ಆಯ್ಕೆ. ಇದು TUN ಅಥವಾ ಇತರ L3 ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳಿಂದ ಬರುವ L3 ಟ್ರಾಫಿಕ್ ಅನ್ನು (TCP, UDP ಮತ್ತು ICMP) L3 ರಿಂದ L4 ಗೆ ಪರಿವರ್ತಿಸದೆ ನೆಟ್‌ವರ್ಕ್ ಇಂಟರ್‌ಫೇಸ್ ಮೂಲಕ ನೇರವಾಗಿ ಹೊರಗೆ ಕಳುಹಿಸುತ್ತದೆ. ಇದಕ್ಕೆ ವಿಶೇಷ ಅನುಮತಿಗಳು ಬೇಕು. Linux, macOS, ರೂಟ್ ಮಾಡಿದ Android ಮತ್ತು ಜೈಲ್‌ಬ್ರೇಕ್ ಮಾಡಿದ iOS ನಲ್ಲಿ ಬೆಂಬಲವಿದೆ.

[ಬ್ರಿಡ್ಜ್](/configuration/outbound/bridge/) ನೋಡಿ.

#### 1.14.0-alpha.39

* L3 ಫಾರ್ವರ್ಡಿಂಗ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

sing-box 1.13.0 ರಲ್ಲಿ ಪರಿಚಯಿಸಿದ ICMP ಪ್ರಾಕ್ಸಿ ಬೆಂಬಲದ ಆಧಾರದ ಮೇಲೆ, L3 ಇನ್‌ಬೌಂಡ್‌ಗಳಿಂದ (TUN, WireGuard ಮತ್ತು Tailscale) ಬರುವ TCP ಮತ್ತು UDP ಟ್ರಾಫಿಕ್ ಅನ್ನು L3 ರಿಂದ L4 ಗೆ ಪರಿವರ್ತಿಸದೆ L3 ನಲ್ಲೇ WireGuard ಮತ್ತು Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳಿಗೆ ಈಗ ನೇರವಾಗಿ ರವಾನಿಸಬಹುದು.

[ಪ್ರೀ-ಮ್ಯಾಚ್](/configuration/shared/pre-match/) ನೋಡಿ.

#### 1.14.0-alpha.38

* Snell ಪ್ರೋಟೋಕಾಲ್‌ಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಸೋರ್ಸ್ ಕೋಡ್ ಬಹಿರಂಗಪಡಿಸದೆ, ವ್ಯಾಪಕವಾಗಿ ಹರಡದಂತೆ ನೋಡಿಕೊಂಡರೆ [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) ಅನ್ನು ರಹಸ್ಯವಾಗಿಡಬಹುದು ಎಂದು Surge ನಂಬಿದೆ. ಆದರೆ 2026 ರಲ್ಲಿ ಇದು ಈಗಾಗಲೇ ಅಸಾಧ್ಯ. ಸಂಪೂರ್ಣ TCP ನಡವಳಿಕೆಯನ್ನು ಉಳಿಸುವ ಮಲ್ಟಿಪ್ಲೆಕ್ಸಿಂಗ್ ಬೆಂಬಲ ಮತ್ತು ಟ್ರಾಫಿಕ್ ಲಕ್ಷಣಗಳ ವೈವಿಧ್ಯದಂತಹ ಅನುಕೂಲಗಳು ಇತರ ಯಾದೃಚ್ಛಿಕ ಟ್ರಾಫಿಕ್ ಪ್ರೋಟೋಕಾಲ್‌ಗಳಲ್ಲಿ ಇಲ್ಲದಿದ್ದರೂ Snell ನಲ್ಲಿವೆ. ಹಾಗಾಗಿ ಎಲ್ಲವನ್ನೂ ಮೊದಲಿನಿಂದ ರೂಪಿಸುವ ಬದಲು ನಾವು [ಇದನ್ನು Go ನಲ್ಲಿ ಅಳವಡಿಸಿದ್ದೇವೆ](https://github.com/SagerNet/sing-snell). v5 QUIC ಪ್ರಾಕ್ಸಿ ಹೊರತುಪಡಿಸಿ ಎಲ್ಲ ವೈಶಿಷ್ಟ್ಯಗಳೂ ಇವೆ. ನಡವಳಿಕೆ ಅಧಿಕೃತ ಅನುಷ್ಠಾನಕ್ಕೆ ಸಾಧ್ಯವಾದಷ್ಟು ಹತ್ತಿರವಾಗಿದೆ ಮತ್ತು ಕಾರ್ಯಕ್ಷಮತೆ ಕನಿಷ್ಠ ಅದಕ್ಕೆ ಸಮನಾಗಿದೆ.

[Snell ಇನ್‌ಬೌಂಡ್](/configuration/inbound/snell/) ಮತ್ತು [Snell ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/snell/) ನೋಡಿ.

#### 1.13.14

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.33

* ಜೈಲ್‌ಬ್ರೇಕ್ ಮಾಡಿದ iOS ಗಾಗಿ ಬಿಡುಗಡೆ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

iOS [sing-box for Apple](/clients/apple/) ಕ್ಲೈಂಟ್‌ನ ಹೊಸ ಜೈಲ್‌ಬ್ರೇಕ್ ಬಿಲ್ಡ್ ಲಭ್ಯವಿದೆ. ರೂಟ್‌ಲೆಸ್ iOS 15.0+ ಗಾಗಿ ಇದನ್ನು [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ಮೂಲಕ `.deb` ರೂಪದಲ್ಲಿ ವಿತರಿಸಲಾಗುತ್ತದೆ (`SFI-iphoneos-arm64.deb`). App Store ಮತ್ತು TestFlight ಬಿಲ್ಡ್‌ಗಳಿಗಿಂತ ಭಿನ್ನವಾಗಿ, ಇದು ಸಾಧನದಲ್ಲೇ [Tailscale SSH ಸರ್ವರ್](/configuration/endpoint/tailscale/#ssh_server) ಚಲಾಯಿಸಬಹುದು ಮತ್ತು ರೂಟ್ ಹಾಗೂ DNS ನಿಯಮಗಳಲ್ಲಿ [ಪ್ರಕ್ರಿಯೆ ಹೊಂದಾಣಿಕೆ](/configuration/route/rule/#process_name) ಗೆ (`process_name`, `process_path`, `user` ಇತ್ಯಾದಿ) ಬೆಂಬಲ ನೀಡುತ್ತದೆ.

#### 1.14.0-alpha.32

* API ಸೇವೆಗೆ ಡ್ಯಾಶ್‌ಬೋರ್ಡ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* USB/IP ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[sing-box API ಸೇವೆ](/configuration/service/api/) ಈಗ [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) ಅನ್ನು ಡೌನ್‌ಲೋಡ್ ಮಾಡಿ, ಅಪ್‌ಡೇಟ್ ಮಾಡಿ ತನ್ನದೇ ಲಿಸನರ್ ಮೂಲಕ ನೇರವಾಗಿ ಒದಗಿಸಬಹುದು. ಇದನ್ನು ಹೊಸ [`dashboard`](/configuration/service/api/#dashboard) ಆಯ್ಕೆಯ ಮೂಲಕ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

**2**:

ಹೊಸ [USB/IP ಸರ್ವರ್](/configuration/service/usbip-server/) ಮತ್ತು [USB/IP ಕ್ಲೈಂಟ್](/configuration/service/usbip-client/) ಸೇವೆಗಳು [USB/IP](https://usbip.sourceforge.net/) ಪ್ರೋಟೋಕಾಲ್ ಮೂಲಕ USB ಸಾಧನಗಳನ್ನು ರಫ್ತು ಮತ್ತು ಆಮದು ಮಾಡುತ್ತವೆ. ಇವು [sing-usbip](https://github.com/SagerNet/sing-usbip) ಆಧರಿಸಿವೆ. ಇದು ಪ್ರಮಾಣಿತ USB/IP ಜೊತೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತಲೇ ಹಾಟ್‌ಪ್ಲಗ್ ಸೌಲಭ್ಯ ನೀಡುತ್ತದೆ. ಕಾನ್ಫಿಗರೇಶನ್‌ನಲ್ಲಿ ಆಯ್ಕೆ ಮಾಡಿದ ಸ್ಥಳೀಯ ಸಾಧನಗಳನ್ನು (`provider: default`) Linux, Windows ಮತ್ತು macOS ನಲ್ಲಿ CLI ಮೂಲಕ ರಫ್ತು ಮಾಡಲು ಹೆಚ್ಚಿನ ಅನುಮತಿಗಳು ಬೇಕು (macOS ನಲ್ಲಿ CGO ಬಿಲ್ಡ್ ಕೂಡ ಬೇಕು ಮತ್ತು System Integrity Protection ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಬೇಕು). `provider: dynamic` ಬಳಸಿದರೆ macOS ಮತ್ತು Android ನ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಅಥವಾ [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ರನ್‌ಟೈಮ್‌ನಲ್ಲಿ API ಸೇವೆಯ ಮೂಲಕ ಸಾಧನಗಳನ್ನು ಒದಗಿಸುತ್ತವೆ.

#### 1.14.0-alpha.31

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.30

* sing-box API ಸೇವೆಯನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **1**
* Apple/Android: ರಿಮೋಟ್ ನಿಯಂತ್ರಣವನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **2**
* sing-box Dashboard ಅನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [sing-box API ಸೇವೆ](/configuration/service/api/) ಚಾಲನೆಯಲ್ಲಿರುವ sing-box ಇನ್‌ಸ್ಟನ್ಸ್ ಅನ್ನು ಗಮನಿಸಲು ಮತ್ತು ನಿಯಂತ್ರಿಸಲು ಬಳಸುವ gRPC ಸರ್ವರ್ ಆಗಿದೆ. ಇದು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಸ್ಥಳೀಯವಾಗಿ ಬಳಸುವ ಅದೇ ಇಂಟರ್‌ಫೇಸ್ ಅನ್ನು ಒದಗಿಸುತ್ತದೆ. ಸೇವೆಯ ಸ್ಥಿತಿ, ಲಾಗ್‌ಗಳು, ಔಟ್‌ಬೌಂಡ್ ಗುಂಪುಗಳು (ಆಯ್ಕೆ ಮತ್ತು URL ಪರೀಕ್ಷೆಗಳು), Clash ಮೋಡ್, ಸಂಪರ್ಕ ಟ್ರ್ಯಾಕಿಂಗ್ ಹಾಗೂ ನೆಟ್‌ವರ್ಕ್ ಗುಣಮಟ್ಟ ಪರೀಕ್ಷೆ, STUN ಪರೀಕ್ಷೆ ಮತ್ತು Tailscale ಕಾರ್ಯಾಚರಣೆಗಳಂತಹ ಪರಿಕರಗಳು ಇದರಲ್ಲಿ ಸೇರಿವೆ.

**2**:

Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳ ಮತ್ತು Android ನ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು ಈಗ API ಸೇವೆ ಚಲಾಯಿಸುವ ರಿಮೋಟ್ sing-box ಇನ್‌ಸ್ಟನ್ಸ್‌ಗಳನ್ನು ನಿಯಂತ್ರಿಸಬಹುದು. ರಿಮೋಟ್ ಸರ್ವರ್‌ಗಳನ್ನು (URL ಮತ್ತು ರಹಸ್ಯ ಕೀ) ಸೆಟ್ಟಿಂಗ್‌ಗಳಲ್ಲಿ ನಿರ್ವಹಿಸಲಾಗುತ್ತದೆ. ನಂತರ ಡ್ಯಾಶ್‌ಬೋರ್ಡ್, ಲಾಗ್‌ಗಳು, ಸಂಪರ್ಕಗಳು, ಗುಂಪುಗಳು ಮತ್ತು ಪರಿಕರಗಳ ಪುಟಗಳನ್ನು ಸ್ಥಳೀಯ ಸೇವೆ ಮತ್ತು ರಿಮೋಟ್ ಇನ್‌ಸ್ಟನ್ಸ್‌ಗಳ ನಡುವೆ ಬದಲಾಯಿಸಬಹುದು.

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API ಸೇವೆಗಾಗಿ ರೂಪಿಸಿದ ಹೊಸ ವೆಬ್ ಕ್ಲೈಂಟ್ ಆಗಿದ್ದು ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳ ಬಹುತೇಕ ಅದೇ ಅನುಭವ ನೀಡುತ್ತದೆ. ಸಾರ್ವಜನಿಕ ಇನ್‌ಸ್ಟನ್ಸ್ <http://sing-box-dashboard.sagernet.org> ನಲ್ಲಿ ಲಭ್ಯವಿದೆ (ಶಾರ್ಟ್‌ಕಟ್: dash.sing-box.app).

#### 1.14.0-alpha.29

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.13

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.27

* Tailscale SSH ಸರ್ವರ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳಿಗೆ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ಕ್ಷೇತ್ರ ಸೇರಿಸಲಾಗಿದೆ. ಇದು tailnet ಪೋರ್ಟ್ 22 ರಲ್ಲಿ Tailscale SSH ಸರ್ವರ್ ಚಲಾಯಿಸುತ್ತದೆ. Tailscale ನಿರ್ವಾಹಕ ಕನ್ಸೋಲ್‌ನ SSH ACL ಪ್ರವೇಶವನ್ನು ನಿಯಂತ್ರಿಸಿ ಪ್ರತಿ ಸಂಪರ್ಕವನ್ನು ಸ್ಥಳೀಯ ಬಳಕೆದಾರರಿಗೆ ಮ್ಯಾಪ್ ಮಾಡುತ್ತದೆ (ನಡವಳಿಕೆ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗೆ ಅನುಗುಣವಾಗಿ ಬದಲಾಗುತ್ತದೆ. iOS ಮತ್ತು tvOS ಗೆ ಇನ್ನೂ ಬೆಂಬಲವಿಲ್ಲ). ಮೌಲ್ಯವು `true` (`{ "enabled": true }` ಗೆ ಸಮಾನ) ಅಥವಾ ಹೆಚ್ಚುವರಿಯಾಗಿ [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) ಮತ್ತು [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) ಸೆಟ್ ಮಾಡುವ ಆಬ್ಜೆಕ್ಟ್ ಆಗಿರಬಹುದು.

#### 1.14.0-alpha.26

* Hysteria2 ಗೆ gecko ಮರೆಮಾಚುವಿಕೆ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Hysteria2 ಇನ್‌ಬೌಂಡ್](/configuration/inbound/hysteria2/#obfstype) ಮತ್ತು [ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/hysteria2/#obfstype) ಗೆ ಈಗಿರುವ `salamander` ಜೊತೆಗೆ `gecko` ಅನ್ನು ಹೊಸ QUIC ಟ್ರಾಫಿಕ್ ಮರೆಮಾಚುವ ಪ್ರಕಾರವಾಗಿ ಸೇರಿಸಲಾಗಿದೆ. Gecko ದಲ್ಲಿ [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ಡೀಫಾಲ್ಟ್ 512) ಮತ್ತು [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ಡೀಫಾಲ್ಟ್ 1200) ಕ್ಷೇತ್ರಗಳನ್ನು ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

#### 1.14.0-alpha.25

* Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ನ ಡಯಲ್ ಕ್ಷೇತ್ರಗಳನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಿದ ನಿರ್ಧಾರ ಹಿಂಪಡೆಯಲಾಗಿದೆ ಮತ್ತು `control_http_client` ತೆಗೆದುಹಾಕಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`1.14.0-alpha.13` ರಲ್ಲಿ [Tailscale](/configuration/endpoint/tailscale/) ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳಿಗೆ ಪರಿಚಯಿಸಿದ `control_http_client` ಕ್ಷೇತ್ರವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ ಮತ್ತು [ಡಯಲ್ ಕ್ಷೇತ್ರಗಳನ್ನು](/configuration/endpoint/tailscale/#ಡಯಲ್-ಕ್ಷೇತ್ರಗಳು-dial-fields) ಅಸಮ್ಮತಗೊಳಿಸಿದ ನಿರ್ಧಾರ ಹಿಂಪಡೆಯಲಾಗಿದೆ.

#### 1.13.12

* naiveproxy ಅನ್ನು v148.0.7778.96-1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.22

* Hysteria Realm ಸೇವೆ ಮತ್ತು Hysteria2 NAT ಟ್ರಾವರ್ಸಲ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [Hysteria Realm ಸೇವೆ](/configuration/service/hysteria-realm/) Hysteria2 NAT ಟ್ರಾವರ್ಸಲ್‌ಗಾಗಿ ಸಂಪರ್ಕ ಕಲ್ಪಿಸುವ ಸೇವೆ. NAT ಹಿಂದಿರುವ Hysteria2 ಸರ್ವರ್‌ಗಳು ಹೊಸ [`realm`](/configuration/inbound/hysteria2/#realm) ಇನ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರದ ಮೂಲಕ realm ನಲ್ಲಿ ನೋಂದಾಯಿಸಿಕೊಳ್ಳುತ್ತವೆ. ಕ್ಲೈಂಟ್‌ಗಳು ಹೊಸ [`realm`](/configuration/outbound/hysteria2/#realm) ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರದ ಮೂಲಕ realm ಬಳಸಿ ಅವುಗಳಿಗೆ ಸಂಪರ್ಕಿಸುತ್ತವೆ.

#### 1.14.0-alpha.21

* TUN DNS ಮೋಡ್ ಅನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಲು ಅವಕಾಶ ನೀಡಲಾಗಿದೆ ಮತ್ತು ಡೀಫಾಲ್ಟ್ ಆಗಿ ಇಂಟರ್‌ಫೇಸ್ DNS ಅನ್ನು ಹೈಜಾಕ್ ಮಾಡಲಾಗುತ್ತದೆ **1**
* mDNS DNS ಸರ್ವರ್ ಸೇರಿಸಲಾಗಿದೆ **2**
* `preferred_by` DNS ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* ಸ್ಥಳೀಯ DNS ಸರ್ವರ್‌ಗೆ ನೆರೆಯ ಸಾಧನಗಳನ್ನು ಆಧರಿಸಿದ ಹೋಸ್ಟ್ ಹೆಸರು ರೆಸಲ್ಯೂಶನ್ ಸೇರಿಸಲಾಗಿದೆ **4**
* NaiveProxy ಅನ್ನು 148.0.7778.96-1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* TLS ಸ್ಪೂಫಿಂಗ್‌ಗೆ ಇನ್ನಷ್ಟು ವಿಧಾನಗಳು ಮತ್ತು ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆಗಳ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **5**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

TUN ಇನ್‌ಬೌಂಡ್‌ಗೆ [`dns_mode`](/configuration/inbound/tun/#dns_mode) ಮತ್ತು [`dns_address`](/configuration/inbound/tun/#dns_address) ಸೇರಿಸಲಾಗಿದೆ. ಡೀಫಾಲ್ಟ್ `hijack` ಮೋಡ್ ಈಗ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ನ ಸ್ವಂತ ಇಂಟರ್‌ಫೇಸ್ DNS ಅನ್ನು ಸೆಟ್ ಮಾಡುತ್ತದೆ (Linux ನಲ್ಲಿ `systemd-resolved`, Windows ಮತ್ತು Apple ನಲ್ಲಿ ಪ್ರತಿ ಇಂಟರ್‌ಫೇಸ್‌ಗೆ ಪ್ರತ್ಯೇಕ DNS). ಜೊತೆಗೆ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಮಟ್ಟದಲ್ಲಿ DNS ಹೈಜಾಕಿಂಗ್ ಜಾರಿಗೊಳಿಸುತ್ತದೆ (Linux ನಲ್ಲಿ `iproute2` ನಿಯಮ, `auto_redirect` ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ nftables DNAT, Windows ನಲ್ಲಿ `strict_route` ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ WFP ಫಿಲ್ಟರ್‌ಗಳು).

**2**:

ಹೊಸ [mDNS DNS ಸರ್ವರ್](/configuration/dns/server/mdns/) ಸ್ಥಳೀಯ ನೆಟ್‌ವರ್ಕ್‌ನಲ್ಲಿ ಮಲ್ಟಿಕಾಸ್ಟ್ ಮೂಲಕ ಕ್ವೆರಿ‌ಗಳನ್ನು ಕಳುಹಿಸುತ್ತದೆ. ಡೀಫಾಲ್ಟ್ [ಸ್ಥಳೀಯ DNS ಸರ್ವರ್](/configuration/dns/server/local/) `*.local.` ಮತ್ತು IPv4/IPv6 ಲಿಂಕ್-ಲೋಕಲ್ ರಿವರ್ಸ್ ಝೋನ್‌ಗಳನ್ನೂ ಪರಿಹರಿಸುತ್ತದೆ.

**3**:

ಹೊಸ [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS ನಿಯಮದ ಅಂಶ ಪಟ್ಟಿಯಲ್ಲಿರುವ DNS ಸರ್ವರ್‌ಗಳು ಆದ್ಯತೆಯ ಹೆಸರುಗಳೆಂದು ಪರಿಗಣಿಸುವ ಡೊಮೇನ್‌ಗಳನ್ನು ಹೊಂದಿಸುತ್ತದೆ. ಬೆಂಬಲಿತ ಸರ್ವರ್ ಪ್ರಕಾರಗಳು `hosts`, `local`, `mdns`, `tailscale` ಮತ್ತು `resolved`. ಹಿಂದಿನ `evaluate` + `ip_accept_any` + `respond` ಮಾದರಿಯ ಬದಲು ಈ ನಿಯಮದ ಅಂಶ ಬಳಸುವಂತೆ [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) ಮತ್ತು [Resolved](/configuration/dns/server/resolved/) ಉದಾಹರಣೆ ಪುಟಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ.

**4**:

ಸ್ಥಳೀಯ DNS ಸರ್ವರ್‌ಗೆ [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ಸೇರಿಸಲಾಗಿದೆ. ಪಟ್ಟಿಯ ಪ್ರತಿ ಪ್ರತ್ಯಯವೂ `.` ನಿಂದ ಆರಂಭವಾಗುತ್ತದೆ (ಉದಾಹರಣೆಗೆ `[".", ".lan"]`). ಈ ಪ್ರತ್ಯಯಗಳ ಅಡಿಯಲ್ಲಿನ ಒಂದೇ ಲೇಬಲ್ ಇರುವ ಹೋಸ್ಟ್‌ಗಳ A/AAAA ಕ್ವೆರಿ‌ಗಳಿಗೆ ಅಪ್‌ಸ್ಟ್ರೀಮ್ ಬದಲು [ನೆರೆಯ ಸಾಧನಗಳ ರಿಸಾಲ್ವರ್](/configuration/shared/neighbor/) ಉತ್ತರಿಸುತ್ತದೆ.

**5**:

`wrong-ack`, `wrong-md5` ಮತ್ತು `wrong-timestamp` [ಸ್ಪೂಫಿಂಗ್ ವಿಧಾನಗಳನ್ನು](/configuration/shared/tls/#spoof_method) ಸೇರಿಸಲಾಗಿದೆ. ಔಟ್‌ಬೌಂಡ್ TLS ಸೆಟ್ಟಿಂಗ್‌ಗಳಿಲ್ಲದೆ ಪ್ರತಿ ನಿಯಮಕ್ಕೂ TLS ಸ್ಪೂಫಿಂಗ್ ಮಾಡಲು ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆಗಳಿಗೆ [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ಸೇರಿಸಲಾಗಿದೆ.

#### 1.14.0-alpha.20

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.19

* ಫಾರ್ಮ್ಯಾಟ್ ಮಾಡುವಾಗ ಕಾಮೆಂಟ್‌ಗಳನ್ನು ಉಳಿಸಿಕೊಳ್ಳಲಾಗುತ್ತದೆ
* SSH ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಸೈಫರ್, MAC ಮತ್ತು ಕೀ ವಿನಿಮಯ ಅಲ್ಗಾರಿದಮ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* DNS ಕ್ವೆರಿ ಟೈಮ್‌ಔಟ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[SSH](/configuration/outbound/ssh/#cipher) ನೋಡಿ.

**2**:

[`dns.timeout`](/configuration/dns/#timeout) ಸೇರಿಸಲಾಗಿದೆ. [DNS ನಿಯಮ ಕ್ರಿಯೆ](/configuration/dns/rule_action/#timeout) ಮತ್ತು [`resolve` ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#timeout) ಮೂಲಕ ಪ್ರತಿ ಕ್ವೆರಿಗೂ ಅದರ ಮೌಲ್ಯವನ್ನು ಬದಲಾಯಿಸಬಹುದು. [`domain_resolver`](/configuration/shared/dial/#domain_resolver) ಗೆ `timeout` ಕ್ಷೇತ್ರ ಸೇರಿಸಲಾಗಿದೆ.

#### 1.14.0-alpha.18

* Windows TLS ಎಂಜಿನ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಔಟ್‌ಬೌಂಡ್ TLS [`engine`](/configuration/shared/tls/#engine) ನ ಹೊಸ `windows` ಮೌಲ್ಯವು SSPI ಬಳಸಿ Schannel ಮೂಲಕ TLS ಹ್ಯಾಂಡ್‌ಶೇಕ್ ನಡೆಸುತ್ತದೆ. Windows ಬಿಲ್ಡ್ 17763 ಅಥವಾ ನಂತರದ ಆವೃತ್ತಿಗಳಲ್ಲಿ ಮಾತ್ರ ಲಭ್ಯವಿದೆ (Windows 10 ಆವೃತ್ತಿ 1809, Windows Server 2019 ಅಥವಾ ಹೊಸದು). TLS 1.3 ಸಂಧಾನ Windows 11 ಅಥವಾ Windows Server 2022 ಮತ್ತು ನಂತರದ ಆವೃತ್ತಿಗಳಲ್ಲಿ ಮಾತ್ರ ನಡೆಯುತ್ತದೆ.

#### 1.13.11

* 1.13.9 ರಲ್ಲಿ ಕಾಣಿಸಿಕೊಂಡ ಪ್ರಕ್ರಿಯೆ ಹುಡುಕಾಟದ ವೈಫಲ್ಯವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.16

* IP ವಿಳಾಸ ಪ್ರಮಾಣಪತ್ರಗಳಿಗೆ ACME ಪ್ರೊಫೈಲ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[ACME ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರ](/configuration/shared/certificate-provider/acme/#profile) ನೋಡಿ.

#### 1.13.10

* 1.13.9 ರಲ್ಲಿ ಕಾಣಿಸಿಕೊಂಡ ಪ್ರಕ್ರಿಯೆ ಹುಡುಕಾಟದ ವೈಫಲ್ಯವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.14.0-alpha.15

* Tailscale DNS ಗೆ ಹುಡುಕಾಟದ ಡೊಮೇನ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Tailscale DNS ಸರ್ವರ್](/configuration/dns/server/tailscale/#accept_search_domain) ನೋಡಿ.

#### 1.13.9

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.13

* HTTP ಕ್ಲೈಂಟ್ ಅನ್ನು ಏಕೀಕರಿಸಲಾಗಿದೆ **1**
* Apple HTTP ಮತ್ತು TLS ಎಂಜಿನ್‌ಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* HTTP/2 ಮತ್ತು QUIC ಪ್ಯಾರಾಮೀಟರ್‌ಗಳನ್ನು ಏಕೀಕರಿಸಲಾಗಿದೆ **3**
* TLS ಸ್ಪೂಫಿಂಗ್ ಸೇರಿಸಲಾಗಿದೆ **4**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ ಉನ್ನತ ಮಟ್ಟದ [`http_clients`](/configuration/shared/http-client/) ಆಯ್ಕೆಯು ಮರುಬಳಸಬಹುದಾದ HTTP ಕ್ಲೈಂಟ್‌ಗಳನ್ನು ವ್ಯಾಖ್ಯಾನಿಸುತ್ತದೆ (ಎಂಜಿನ್, ಡಯಲರ್, TLS, HTTP/2 ಮತ್ತು QUIC ಪ್ಯಾರಾಮೀಟರ್‌ಗಳು ಹಾಗೂ ಆವೃತ್ತಿ). ಹೊರಹೋಗುವ HTTP ವಿನಂತಿಗಳನ್ನು ಮಾಡುವ ಘಟಕಗಳು, ಅಂದರೆ ರಿಮೋಟ್ ನಿಯಮ ಸೆಟ್‌ಗಳು, ACME ಮತ್ತು Cloudflare Origin CA ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರರು, DERP `verify_client_url` ಹಾಗೂ Tailscale `control_http_client`, ಈಗ ಇನ್‌ಲೈನ್ HTTP ಕ್ಲೈಂಟ್ ಆಬ್ಜೆಕ್ಟ್ ಅಥವಾ `http_clients` ನಮೂದಿನ ಟ್ಯಾಗ್ ಸ್ವೀಕರಿಸುತ್ತವೆ. ಇದು ಪ್ರತಿ ಘಟಕದಲ್ಲೂ ಹಿಂದೆ ಇದ್ದ ಇನ್‌ಲೈನ್ ಡಯಲ್ ಮತ್ತು TLS ಕ್ಷೇತ್ರಗಳನ್ನು ಬದಲಿಸುತ್ತದೆ.

[`route.default_http_client`](/configuration/route/#default_http_client) ರಿಮೋಟ್ ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ಡೀಫಾಲ್ಟ್ HTTP ಕ್ಲೈಂಟ್ ಅನ್ನು ಆಯ್ಕೆ ಮಾಡುತ್ತದೆ. ಖಾಲಿಯಿದ್ದರೆ ಮೊದಲ `http_clients` ನಮೂದು ಬಳಸಲಾಗುತ್ತದೆ. ಲೆಗಸಿ ಫಾಲ್‌ಬ್ಯಾಕ್ ಅನ್ನು (`http_clients` ಸಂಪೂರ್ಣ ಖಾಲಿಯಿದ್ದಾಗ ಡೀಫಾಲ್ಟ್ ಔಟ್‌ಬೌಂಡ್ ಬಳಸುವುದು) ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಇದನ್ನು ಲೆಗಸಿ `download_detour` ರಿಮೋಟ್ ನಿಯಮ ಸೆಟ್ ಆಯ್ಕೆ ಮತ್ತು Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗಳಲ್ಲಿನ ಲೆಗಸಿ ಡಯಲರ್ ಕ್ಷೇತ್ರಗಳೊಂದಿಗೆ sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

**2**:

Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ ಎರಡು ಪ್ರತ್ಯೇಕ ಸ್ಥಳಗಳಲ್ಲಿ ಹೊಸ `apple` ಎಂಜಿನ್ ಲಭ್ಯವಿದೆ:

* [HTTP ಕ್ಲೈಂಟ್ `engine`](/configuration/shared/http-client/#engine) — `NSURLSession` ಮೂಲಕ HTTP ವಿನಂತಿಗಳನ್ನು ಕಳುಹಿಸುತ್ತದೆ.
* ಔಟ್‌ಬೌಂಡ್ TLS [`engine`](/configuration/shared/tls/#engine) — ನೇರ TCP TLS ಕ್ಲೈಂಟ್ ಸಂಪರ್ಕಗಳಿಗೆ `Network.framework` ಮೂಲಕ TLS ಹ್ಯಾಂಡ್‌ಶೇಕ್ ನಡೆಸುತ್ತದೆ.

ಎರಡೂ ಎಂಜಿನ್‌ಗಳಿಗೆ ಅನ್ವಯಿಸುವ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ನಿರ್ಬಂಧಗಳನ್ನು ಆಯಾ ಕ್ಷೇತ್ರಗಳಲ್ಲಿ ವಿವರಿಸಲಾಗಿದೆ.

**3**:

[HTTP/2](/configuration/shared/http2/) ಮತ್ತು [QUIC](/configuration/shared/quic/) ಪ್ಯಾರಾಮೀಟರ್‌ಗಳನ್ನು (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) ಈಗ QUIC ಆಧಾರಿತ ಔಟ್‌ಬೌಂಡ್‌ಗಳು ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ಮತ್ತು HTTP/2 ಅಥವಾ HTTP/3 ಬಳಸುವ HTTP ಕ್ಲೈಂಟ್‌ಗಳ ನಡುವೆ ಹಂಚಿಕೊಳ್ಳಲಾಗುತ್ತದೆ.

ಇದರೊಂದಿಗೆ Hysteria v1 ಟ್ಯೂನಿಂಗ್ ಕ್ಷೇತ್ರಗಳಾದ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ಮತ್ತು `disable_mtu_discovery` ಅನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಇವುಗಳನ್ನು sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

**4**:

ಔಟ್‌ಬೌಂಡ್ TLS ಗೆ [`spoof`](/configuration/shared/tls/#spoof) ಮತ್ತು [`spoof_method`](/configuration/shared/tls/#spoof_method) ಕ್ಷೇತ್ರಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. ಸಕ್ರಿಯಗೊಳಿಸಿದಾಗ SNI ಫಿಲ್ಟರ್ ಮಾಡುವ ಮಧ್ಯವರ್ತಿ ಸಾಧನಗಳನ್ನು ದಾರಿ ತಪ್ಪಿಸಲು ನಿಜವಾದ ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಗೂ ಮೊದಲು ಅನುಮತಿಸಿದ ಪಟ್ಟಿಯಲ್ಲಿರುವ SNI ಹೊಂದಿದ ನಕಲಿ ClientHello ಕಳುಹಿಸಲಾಗುತ್ತದೆ. Linux ಮತ್ತು macOS ನಲ್ಲಿ `CAP_NET_RAW` + `CAP_NET_ADMIN` ಅಥವಾ ರೂಟ್ ಅನುಮತಿ, Windows ನಲ್ಲಿ ನಿರ್ವಾಹಕ ಅನುಮತಿ ಅಗತ್ಯ (ARM64 ಗೆ ಬೆಂಬಲವಿಲ್ಲ). IP ವಿಳಾಸವನ್ನೇ ಸರ್ವರ್ ಹೆಸರಾಗಿ ಬಳಸಿದರೆ ತಿರಸ್ಕರಿಸಲಾಗುತ್ತದೆ.

#### 1.14.0-alpha.12

* ವಿಳಾಸ ಪ್ರಕಾರ ಕಾನ್ಫಿಗರ್ ಮಾಡದಿದ್ದಾಗ fake-IP DNS ಸರ್ವರ್ SUCCESS ಹಿಂದಿರುಗಿಸುವಂತೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.8

* naiveproxy ಅನ್ನು v147.0.7727.49-1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ವಿಳಾಸ ಪ್ರಕಾರ ಕಾನ್ಫಿಗರ್ ಮಾಡದಿದ್ದಾಗ fake-IP DNS ಸರ್ವರ್ SUCCESS ಹಿಂದಿರುಗಿಸುವಂತೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.11

* ಆಪ್ಟಿಮಿಸ್ಟಿಕ್ DNS ಕ್ಯಾಶ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* NaiveProxy ಅನ್ನು 147.0.7727.49 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಆಪ್ಟಿಮಿಸ್ಟಿಕ್ DNS ಕ್ಯಾಶ್ ಅವಧಿ ಮೀರಿದ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ತಕ್ಷಣ ಹಿಂದಿರುಗಿಸಿ ಹಿನ್ನೆಲೆಯಲ್ಲಿ ಅದನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡುತ್ತದೆ. ಇದರಿಂದ ಪುನರಾವರ್ತಿತ ಕ್ವೆರಿ‌ಗಳ ಗರಿಷ್ಠ ವಿಳಂಬ ಕಡಿಮೆಯಾಗುತ್ತದೆ. DNS ಆಯ್ಕೆಗಳಲ್ಲಿ [`optimistic`](/configuration/dns/#optimistic) ಮೂಲಕ ಇದನ್ನು ಸಕ್ರಿಯಗೊಳಿಸಬಹುದು. ಹೊಸ [`store_dns`](/configuration/experimental/cache-file/#store_dns) ಕ್ಯಾಶ್ ಫೈಲ್ ಆಯ್ಕೆಯ ಮೂಲಕ ಮರುಪ್ರಾರಂಭದ ನಂತರವೂ ಉಳಿಸಿಕೊಳ್ಳಬಹುದು. DNS ನಿಯಮ ಕ್ರಿಯೆಗಳಲ್ಲಿ ಮತ್ತು `resolve` ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆ ಯಲ್ಲಿ ಪ್ರತಿ ಕ್ವೆರಿಗೂ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ಕ್ಷೇತ್ರ ಲಭ್ಯವಿದೆ.

ಇದರೊಂದಿಗೆ `independent_cache` DNS ಆಯ್ಕೆಯನ್ನು ಮತ್ತು `store_rdrc` ಕ್ಯಾಶ್ ಫೈಲ್ ಆಯ್ಕೆಯನ್ನು (ಅದರ ಜಾಗದಲ್ಲಿ `store_dns`) ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಎರಡನ್ನೂ sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ. [ವಲಸೆ](/migration/#ಸ್ವತಂತ್ರ-dns-ಕ್ಯಾಶ್-ವಲಸೆ-ಮಾಡಿ-migrate-independent-dns-cache) ನೋಡಿ.

#### 1.14.0-alpha.10

* `evaluate` DNS ನಿಯಮ ಕ್ರಿಯೆ ಮತ್ತು ಪ್ರತಿಕ್ರಿಯೆ ಹೊಂದಾಣಿಕೆ ಕ್ಷೇತ್ರಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* `ip_version` ಮತ್ತು `query_type` ಈಗ ಆಂತರಿಕ DNS ಹುಡುಕಾಟಗಳಿಗೂ ಅನ್ವಯಿಸುತ್ತವೆ **2**
* ರೂಟ್, DNS ಮತ್ತು ಹೆಡ್‌ಲೆಸ್ ನಿಯಮಗಳಿಗೆ `package_name_regex` ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* cloudflared ಇನ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ **4**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಪ್ರತಿಕ್ರಿಯೆ ಹೊಂದಾಣಿಕೆ ಕ್ಷೇತ್ರಗಳು ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ಮತ್ತು [`response_extra`](/configuration/dns/rule/#response_extra)) ಮೌಲ್ಯಮಾಪನ ಮಾಡಿದ DNS ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ಹೊಂದಿಸುತ್ತವೆ. ಹೊಸ [`match_response`](/configuration/dns/rule/#match_response) ಕ್ಷೇತ್ರ ಇವುಗಳನ್ನು ಸಕ್ರಿಯಗೊಳಿಸುತ್ತದೆ ಮತ್ತು ಹಿಂದಿನ [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS ನಿಯಮ ಕ್ರಿಯೆ ಈ ಕ್ಷೇತ್ರಗಳನ್ನು ಭರ್ತಿ ಮಾಡುತ್ತದೆ. [`respond`](/configuration/dns/rule_action/#respond) ಕ್ರಿಯೆಯ ಮೂಲಕ ಮೌಲ್ಯಮಾಪನ ಮಾಡಿದ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ನೇರವಾಗಿ ಹಿಂದಿರುಗಿಸಬಹುದು.

ಇದರೊಂದಿಗೆ DNS ನಿಯಮಗಳಲ್ಲಿನ ಲೆಗಸಿ ವಿಳಾಸ ಫಿಲ್ಟರ್ ಕ್ಷೇತ್ರಗಳನ್ನು (`match_response` ಇಲ್ಲದ `ip_cidr`, `ip_is_private`), ಲೆಗಸಿ `strategy` DNS ನಿಯಮ ಕ್ರಿಯೆಯ ಆಯ್ಕೆಯನ್ನು ಮತ್ತು ಲೆಗಸಿ `rule_set_ip_cidr_accept_empty` DNS ನಿಯಮದ ಅಂಶವನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಮೂರನ್ನೂ sing-box 1.16.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ. [ವಲಸೆ](/migration/#ವಿಳಾಸ-ಫಿಲ್ಟರ್-ಕ್ಷೇತ್ರಗಳನ್ನು-ಪ್ರತಿಕ್ರಿಯೆ-ಹೊಂದಾಣಿಕೆಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-address-filter-fields-to-response-matching) ನೋಡಿ.

**2**:

DNS ನಿಯಮಗಳ `ip_version` ಮತ್ತು `query_type` ಜೊತೆಗೆ ಉಲ್ಲೇಖಿಸಿದ ನಿಯಮ ಸೆಟ್‌ಗಳಲ್ಲಿನ `query_type` ಈಗ ಪ್ರತಿ DNS ನಿಯಮ ಮೌಲ್ಯಮಾಪನಕ್ಕೂ ಅನ್ವಯಿಸುತ್ತವೆ. ನಿರ್ದಿಷ್ಟ DNS ಸರ್ವರ್ ಅನ್ನು ಗುರಿಯಾಗಿಸದ ಆಂತರಿಕ ಡೊಮೇನ್ ರೆಸಲ್ಯೂಶನ್‌ಗಳ ಹೊಂದಾಣಿಕೆಗಳೂ ಇದರಲ್ಲಿ ಸೇರಿವೆ (ಉದಾಹರಣೆಗೆ `server` ಸೆಟ್ ಮಾಡದ `resolve` ರೂಟ್ ನಿಯಮ ಕ್ರಿಯೆ). ಒಂದೇ DNS ಕಾನ್ಫಿಗರೇಶನ್‌ನಲ್ಲಿ ಈ ಕ್ಷೇತ್ರಗಳನ್ನು **1** ರಲ್ಲಿ ಅಸಮ್ಮತಗೊಳಿಸಿದ ಯಾವುದೇ ಲೆಗಸಿ DNS ಕ್ಷೇತ್ರದೊಂದಿಗೆ ಬಳಸಲು ಇನ್ನು ಮುಂದೆ ಬೆಂಬಲವಿಲ್ಲ. ಅಂತಹ ಕಾನ್ಫಿಗರೇಶನ್ ಅನ್ನು ಆರಂಭದಲ್ಲೇ ತಿರಸ್ಕರಿಸಲಾಗುತ್ತದೆ. [ವಲಸೆ](/migration/#dns-ನಿಯಮಗಳಲ್ಲಿ-ip_version-ಮತ್ತು-query_type-ವರ್ತನೆ-ಬದಲಾವಣೆಗಳು-ip_version-and-query_type-behavior-changes-in-dns-rules) ನೋಡಿ.

**3**:

[ರೂಟ್ ನಿಯಮ](/configuration/route/rule/#package_name_regex), [DNS ನಿಯಮ](/configuration/dns/rule/#package_name_regex) ಮತ್ತು [ಹೆಡ್‌ಲೆಸ್ ನಿಯಮ](/configuration/rule-set/headless-rule/#package_name_regex) ನೋಡಿ.

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) ನೋಡಿ.

#### 1.13.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.8

* Hysteria2 ಗೆ BBR ಪ್ರೊಫೈಲ್ ಮತ್ತು ಯಾದೃಚ್ಛಿಕ ಹಾಪ್ ಮಧ್ಯಂತರ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Hysteria2 ಇನ್‌ಬೌಂಡ್](/configuration/inbound/hysteria2/#bbr_profile) ಮತ್ತು [Hysteria2 ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/hysteria2/#bbr_profile) ನೋಡಿ.

#### 1.13.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.4

* ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರ ವ್ಯವಸ್ಥೆಯನ್ನು ಬಳಸುವಂತೆ ACME ಬೆಂಬಲವನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ **1**
* Cloudflare Origin CA ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರರನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* Tailscale ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರರನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[ಪ್ರಮಾಣಪತ್ರ ಪೂರೈಕೆದಾರ](/configuration/shared/certificate-provider/) ಮತ್ತು [ವಲಸೆ](/migration/#ಇನ್ಲೈನ್-acme-ಅನ್ನು-ಪ್ರಮಾಣಪತ್ರ-ಪೂರೈಕೆದಾರರಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-inline-acme-to-certificate-provider) ನೋಡಿ.

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) ನೋಡಿ.

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) ನೋಡಿ.

#### 1.13.3

* ಬಿಡುಗಡೆಗೆ OpenWrt ಮತ್ತು Alpine APK ಪ್ಯಾಕೇಜ್‌ಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* macOS 10.13 High Sierra ಗೆ ಬ್ಯಾಕ್‌ಪೋರ್ಟ್ ಮಾಡಲಾಗಿದೆ **2**
* OCM ಸೇವೆ: Responses API ಗೆ WebSocket ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`openwrt` ಪೂರ್ವಪ್ರತ್ಯಯ ಬಳಸುವ OpenWrt APK ಗಳಿಂದ ಪ್ರತ್ಯೇಕಿಸಲು Alpine APK ಫೈಲ್‌ಗಳು ಫೈಲ್ ಹೆಸರಿನಲ್ಲಿ `linux` ಬಳಸುತ್ತವೆ:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ಲೆಗಸಿ macOS ಬೈನರಿಗಳು (`-legacy-macos-10.13` ಪ್ರತ್ಯಯ ಹೊಂದಿರುವವು) ಈಗ macOS 10.13 High Sierra ಬೆಂಬಲಿಸುತ್ತವೆ. ಇವುಗಳನ್ನು [SagerNet/go](https://github.com/SagerNet/go) ನ ಪ್ಯಾಚ್‌ಗಳೊಂದಿಗೆ Go 1.25 ಬಳಸಿ ನಿರ್ಮಿಸಲಾಗಿದೆ.

**3**:

[OCM](/configuration/service/ocm) ನೋಡಿ.

#### 1.12.24

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.14.0-alpha.2

* ಬಿಡುಗಡೆಗೆ OpenWrt ಮತ್ತು Alpine APK ಪ್ಯಾಕೇಜ್‌ಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* macOS 10.13 High Sierra ಗೆ ಬ್ಯಾಕ್‌ಪೋರ್ಟ್ ಮಾಡಲಾಗಿದೆ **2**
* OCM ಸೇವೆ: Responses API ಗೆ WebSocket ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`openwrt` ಪೂರ್ವಪ್ರತ್ಯಯ ಬಳಸುವ OpenWrt APK ಗಳಿಂದ ಪ್ರತ್ಯೇಕಿಸಲು Alpine APK ಫೈಲ್‌ಗಳು ಫೈಲ್ ಹೆಸರಿನಲ್ಲಿ `linux` ಬಳಸುತ್ತವೆ:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ಲೆಗಸಿ macOS ಬೈನರಿಗಳು (`-legacy-macos-10.13` ಪ್ರತ್ಯಯ ಹೊಂದಿರುವವು) ಈಗ macOS 10.13 High Sierra ಬೆಂಬಲಿಸುತ್ತವೆ. ಇವುಗಳನ್ನು [SagerNet/go](https://github.com/SagerNet/go) ನ ಪ್ಯಾಚ್‌ಗಳೊಂದಿಗೆ Go 1.25 ಬಳಸಿ ನಿರ್ಮಿಸಲಾಗಿದೆ.

**3**:

[OCM](/configuration/service/ocm) ನೋಡಿ.

#### 1.14.0-alpha.1

* `source_mac_address` ಮತ್ತು `source_hostname` ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* `include_mac_address` ಮತ್ತು `exclude_mac_address` TUN ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* NaiveProxy ಅನ್ನು 145.0.7632.159 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ನೆರೆಯ ಸಾಧನಗಳ ರೆಸಲ್ಯೂಶನ್ ಮೂಲಕ MAC ವಿಳಾಸ ಮತ್ತು ಹೋಸ್ಟ್ ಹೆಸರಿನ ಆಧಾರದಲ್ಲಿ LAN ಸಾಧನಗಳನ್ನು ಹೊಂದಿಸಲು ಹೊಸ ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. Linux, macOS ಹಾಗೂ Android ಮತ್ತು macOS ನ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಬೆಂಬಲವಿದೆ.

[ರೂಟ್ ನಿಯಮ](/configuration/route/rule/#source_mac_address), [DNS ನಿಯಮ](/configuration/dns/rule/#source_mac_address) ಮತ್ತು [ನೆರೆಯ ಸಾಧನಗಳ ರೆಸಲ್ಯೂಶನ್](/configuration/shared/neighbor/) ನೋಡಿ.

**2**:

MAC ವಿಳಾಸದಿಂದ ಸಾಧನಗಳನ್ನು TUN ರೂಟಿಂಗ್‌ಗೆ ಸೀಮಿತಗೊಳಿಸಿ ಅಥವಾ ಅದರಿಂದ ಹೊರಗಿಡಿ. `auto_route` ಮತ್ತು `auto_redirect` ಸಕ್ರಿಯಗೊಳಿಸಿದ Linux ನಲ್ಲಿ ಮಾತ್ರ ಬೆಂಬಲವಿದೆ.

[TUN](/configuration/inbound/tun/#include_mac_address) ನೋಡಿ.

**3**:

ಇದು NaiveProxy ಯ ಅಧಿಕೃತ ಅಪ್‌ಡೇಟ್ ಅಲ್ಲ. ಇದು Project S ನಿರ್ವಹಿಸುವ Chromium ಕೋಡ್‌ಬೇಸ್‌ನ ಅಪ್‌ಡೇಟ್ ಆಗಿದೆ.

#### 1.13.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.14

* ಹಿಂದಿನ ಆವೃತ್ತಿಗೂ ದೋಷ ಪರಿಹಾರಗಳನ್ನು ಅನ್ವಯಿಸಲಾಗಿದೆ

#### 1.13.0

1.12 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* NaiveProxy ಔಟ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* `auto_redirect` ಗೆ ಪ್ರೀ-ಮ್ಯಾಚ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* `auto_redirect` ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **3**
* Chrome Root Store ಪ್ರಮಾಣಪತ್ರ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **4**
* ACME DNS-01 ಸವಾಲಿನ ಪೂರೈಕೆದಾರರಿಗೆ ಹೊಸ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **5**
* Linux ಮತ್ತು Windows ಗೆ Wi-Fi ಸ್ಥಿತಿಯ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **6**
* TLS ಆಯ್ಕೆಗಳಿಗೆ ಕರ್ವ್ ಆದ್ಯತೆಗಳು, ಪಿನ್ ಮಾಡಿದ ಸಾರ್ವಜನಿಕ ಕೀಯ SHA256, mTLS ಮತ್ತು ECH `query_server_name` ಸೇರಿಸಲಾಗಿದೆ **7**
* kTLS ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **8**
* ICMP ಎಕೋ (ಪಿಂಗ್) ಪ್ರಾಕ್ಸಿ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **9**
* `interface_address`, `network_interface_address` ಮತ್ತು `default_interface_address` ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **10**
* `preferred_by` ರೂಟ್ ನಿಯಮ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ **11**
* `local` DNS ಸರ್ವರ್ ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **12**
* ಲಿಸನ್ ಮತ್ತು ಡಯಲ್ ಕ್ಷೇತ್ರಗಳಿಗೆ `disable_tcp_keep_alive`, `tcp_keep_alive` ಮತ್ತು `tcp_keep_alive_interval` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **13**
* ಡಯಲ್ ಕ್ಷೇತ್ರಗಳಿಗೆ `bind_address_no_port` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **14**
* Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ ಸಿಸ್ಟಂ ಇಂಟರ್‌ಫೇಸ್, ರಿಲೇ ಸರ್ವರ್ ಮತ್ತು ಟ್ಯಾಗ್ ಪ್ರಕಟಣೆಯ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **15**
* Claude Code Multiplexer ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **16**
* OpenAI Codex Multiplexer ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **17**
* Apple/Android: GUI ಮರುರಚಿಸಲಾಗಿದೆ
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ಮೂಲಕ ಕಾನ್ಫಿಗರೇಶನ್‌ಗಳನ್ನು ಹಂಚಿಕೊಳ್ಳಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Android: Xposed ಮೂಲಕ VPN ಪತ್ತೆಯನ್ನು ತಡೆಯಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* go1.23 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **18**
* Android 5.0 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **19**
* uTLS ಅನ್ನು v1.8.2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **20**
* quic-go ಅನ್ನು v0.59.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು v20250811 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Tailscale ಅನ್ನು v1.92.4 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

**1**:

NaiveProxy ಔಟ್‌ಬೌಂಡ್ ಈಗ QUIC, ECH, TCP ಮೂಲಕ UDP ಮತ್ತು ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದಾದ QUIC ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಬೆಂಬಲಿಸುತ್ತದೆ.

Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳು, Android, Windows ಮತ್ತು ಕೆಲವು Linux ಆರ್ಕಿಟೆಕ್ಚರ್‌ಗಳಲ್ಲಿ ಮಾತ್ರ ಲಭ್ಯವಿದೆ. ಪ್ರತಿ Windows ಬಿಡುಗಡೆಯಲ್ಲಿ `libcronet.dll` ಇರುತ್ತದೆ. ಈ ಫೈಲ್ `sing-box.exe` ಇರುವ ಡೈರೆಕ್ಟರಿಯಲ್ಲೇ ಅಥವಾ `PATH` ರಲ್ಲಿ ಪಟ್ಟಿ ಮಾಡಿದ ಡೈರೆಕ್ಟರಿಯಲ್ಲಿದೆ ಎಂದು ಖಚಿತಪಡಿಸಿಕೊಳ್ಳಿ.

[NaiveProxy ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/naive/) ನೋಡಿ.

**2**:

`auto_redirect` ಮೂಲಕ ಈಗ ರೂಟಿಂಗ್ ನಿಯಮಗಳ ಆಧಾರದಲ್ಲಿ ಸಂಪರ್ಕಗಳು sing-box ಅನ್ನು ಬೈಪಾಸ್ ಮಾಡುವಂತೆ ಮಾಡಬಹುದು.

ಈ ವೈಶಿಷ್ಟ್ಯಕ್ಕಾಗಿ `bypass` ಎಂಬ ಹೊಸ ನಿಯಮ ಕ್ರಿಯೆಯನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ. ಪ್ರೀ-ಮ್ಯಾಚ್ ಸಮಯದಲ್ಲಿ ನಿಯಮ ಹೊಂದಿದರೆ ಸಂಪರ್ಕವು sing-box ಅನ್ನು ಬೈಪಾಸ್ ಮಾಡಿ ನೇರವಾಗಿ ಸ್ಥಾಪನೆಯಾಗುತ್ತದೆ.

ಈ ವೈಶಿಷ್ಟ್ಯಕ್ಕೆ `auto_redirect` ಸಕ್ರಿಯಗೊಳಿಸಿದ Linux ಬೇಕು.

[ಪ್ರೀ-ಮ್ಯಾಚ್](/configuration/shared/pre-match/) ಮತ್ತು [ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#bypass) ನೋಡಿ.

**3**:

ಹೊಂದಾಣಿಕೆಯ ಸಮಸ್ಯೆಗಳನ್ನು ಸರಿಪಡಿಸಲು `auto_redirect` ಈಗ ಡೀಫಾಲ್ಟ್ ಆಗಿ MPTCP ಸಂಪರ್ಕಗಳನ್ನು ತಿರಸ್ಕರಿಸುತ್ತದೆ. ಹೊಸ `exclude_mptcp` ಆಯ್ಕೆಯ ಮೂಲಕ ಅವು sing-box ಅನ್ನು ಬೈಪಾಸ್ ಮಾಡುವಂತೆ ಬದಲಾಯಿಸಬಹುದು.

ಸಿಸ್ಟಂ ಡೀಫಾಲ್ಟ್ ನಿಯಮಗಳ (32766: main, 32767: default) ನಂತರ ಪರಿಶೀಲಿಸುವ ಫಾಲ್‌ಬ್ಯಾಕ್ iproute2 ನಿಯಮ ಸೇರಿಸಲಾಗಿದೆ. ಸಿಸ್ಟಂ ಕೋಷ್ಟಕಗಳಲ್ಲಿ ರೂಟ್ ಸಿಗದಿದ್ದಾಗ ಟ್ರಾಫಿಕ್ sing-box ಕೋಷ್ಟಕಕ್ಕೆ ಹೋಗುವುದನ್ನು ಇದು ಖಚಿತಪಡಿಸುತ್ತದೆ. `auto_redirect_iproute2_fallback_rule_index` ಮೂಲಕ ನಿಯಮದ ಸೂಚ್ಯಂಕವನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಬಹುದು (ಡೀಫಾಲ್ಟ್: 32768).

[TUN](/configuration/inbound/tun/#exclude_mptcp) ನೋಡಿ.

**4**:

`mozilla` ಜೊತೆಗೆ ಹೊಸ ಪ್ರಮಾಣಪತ್ರ ಸಂಗ್ರಹದ ಆಯ್ಕೆಯಾಗಿ `chrome` ಸೇರಿಸಲಾಗಿದೆ. ಎರಡೂ ಸಂಗ್ರಹಗಳು ಚೀನಾ ಮೂಲದ CA ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಹೊರಗಿಡುತ್ತವೆ.

[ಪ್ರಮಾಣಪತ್ರ](/configuration/certificate/#store) ನೋಡಿ.

**5**:

[DNS-01 ಸವಾಲು](/configuration/shared/dns01_challenge/) ನೋಡಿ.

**6**:

`wifi_ssid` ಮತ್ತು `wifi_bssid` ಆಧಾರಿತ ರೂಟಿಂಗ್ ನಿಯಮಗಳನ್ನು ಸಕ್ರಿಯಗೊಳಿಸಲು sing-box ಈಗ Linux ಮತ್ತು Windows ನಲ್ಲಿ Wi-Fi ಸ್ಥಿತಿಯನ್ನು ಗಮನಿಸಬಹುದು.

[Wi-Fi ಸ್ಥಿತಿ](/configuration/shared/wifi-state/) ನೋಡಿ.

**7**:

[TLS](/configuration/shared/tls/) ನೋಡಿ.

**8**:

TLS ಇನ್‌ಬೌಂಡ್‌ಗೆ `kernel_tx` ಮತ್ತು `kernel_rx` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. TLS 1.3 ಜೊತೆಗೆ Linux 5.1+ ನಲ್ಲಿ `splice(2)` ಮೂಲಕ ಕರ್ನಲ್ ಮಟ್ಟದ TLS ಆಫ್‌ಲೋಡಿಂಗ್ ಸಾಧ್ಯವಾಗುತ್ತದೆ.

[TLS](/configuration/shared/tls/) ನೋಡಿ.

**9**:

sing-box ಈಗ ICMP ಎಕೋ (ಪಿಂಗ್) ವಿನಂತಿಗಳನ್ನು ಪ್ರಾಕ್ಸಿ ಮಾಡಬಹುದು. ರೂಟ್ ನಿಯಮ ಗಳಿಗೆ `icmp` ಎಂಬ ಹೊಸ ನೆಟ್‌ವರ್ಕ್ ಪ್ರಕಾರ ಲಭ್ಯವಿದೆ. TUN, WireGuard ಮತ್ತು Tailscale ಇನ್‌ಬೌಂಡ್‌ಗಳಿಂದ Direct, WireGuard ಮತ್ತು Tailscale ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ ಬೆಂಬಲವಿದೆ. `reject` ಕ್ರಿಯೆಯೂ ICMP ಎಕೋ ವಿನಂತಿಗಳಿಗೆ ಉತ್ತರಿಸಬಹುದು.

**10**:

ಇಂಟರ್‌ಫೇಸ್ IP ವಿಳಾಸಗಳ ಆಧಾರದಲ್ಲಿ ಹೊಂದಿಸಲು ಹೊಸ ನಿಯಮ ಅಂಶಗಳು ರೂಟ್ ನಿಯಮ ಗಳಲ್ಲಿ, DNS ನಿಯಮಗಳಲ್ಲಿ ಮತ್ತು ನಿಯಮ ಸೆಟ್‌ಗಳಲ್ಲಿ ಲಭ್ಯವಿವೆ.

**11**:

ಔಟ್‌ಬೌಂಡ್‌ಗಳ ಆದ್ಯತೆಯ ರೂಟ್‌ಗಳನ್ನು ಹೊಂದಿಸುತ್ತದೆ. Tailscale ಗೆ MagicDNS ಡೊಮೇನ್‌ಗಳು ಮತ್ತು ಪೀರ್‌ಗಳ ಅನುಮತಿತ IP ವಿಳಾಸಗಳು. WireGuard ಗೆ ಪೀರ್‌ಗಳ ಅನುಮತಿತ IP ವಿಳಾಸಗಳು.

**12**:

`local` DNS ಸರ್ವರ್ ಈಗ ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ನ ಸ್ವಂತ ರೆಸಲ್ಯೂಶನ್ ಬಳಸುತ್ತದೆ. Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ `getaddrinfo`/libresolv ಮತ್ತು Linux ನಲ್ಲಿ systemd-resolved DBus ಬಳಸುತ್ತದೆ. ಇದನ್ನು ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಲು ಹೊಸ `prefer_go` ಆಯ್ಕೆ ಲಭ್ಯವಿದೆ.

[ಸ್ಥಳೀಯ DNS](/configuration/dns/server/local/) ನೋಡಿ.

**13**:

TCP ಕೀಪ್-ಅಲೈವ್‌ನ ಡೀಫಾಲ್ಟ್ ಆರಂಭಿಕ ಅವಧಿಯನ್ನು 10 ನಿಮಿಷಗಳಿಂದ 5 ನಿಮಿಷಗಳಿಗೆ ಬದಲಾಯಿಸಲಾಗಿದೆ.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#tcp_keep_alive) ನೋಡಿ.

**14**:

ಮೂಲ ವಿಳಾಸಕ್ಕೆ ಸ್ಪಷ್ಟವಾಗಿ ಬೈಂಡ್ ಮಾಡುವಾಗ Linux ಸಾಕೆಟ್ ಆಯ್ಕೆ `IP_BIND_ADDRESS_NO_PORT` ಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ.

ಇದು ಅನೇಕ ಸಂಪರ್ಕಗಳಿಗೆ ಒಂದೇ ಮೂಲ ಪೋರ್ಟ್ ಮರುಬಳಸಲು ಅನುವು ಮಾಡುತ್ತದೆ. ಇದರಿಂದ ಏಕಕಾಲದಲ್ಲಿ ಹೆಚ್ಚಿನ ಪ್ರಾಕ್ಸಿ ಸಂಪರ್ಕಗಳನ್ನು ನಿರ್ವಹಿಸಲು ಸಾಧ್ಯವಾಗುತ್ತದೆ.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#bind_address_no_port) ನೋಡಿ.

**15**:

Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್ ಈಗ ಟ್ರಾಫಿಕ್ ಅನ್ನು ನೇರವಾಗಿ ನಿರ್ವಹಿಸಲು ಸಿಸ್ಟಂ TUN ಇಂಟರ್‌ಫೇಸ್ ರಚಿಸಬಹುದು. ಒಳಬರುವ ರಿಲೇ ಸಂಪರ್ಕಗಳಿಗೆ ಹೊಸ `relay_server_port` ಮತ್ತು `relay_server_static_endpoints` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ. ACL ಟ್ಯಾಗ್ ಪ್ರಕಟಿಸಲು ಹೊಸ `advertise_tags` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ.

[Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್](/configuration/endpoint/tailscale/) ನೋಡಿ.

**16**:

CCM (Claude Code Multiplexer) ಸೇವೆಯು ಕಸ್ಟಮ್ ಟೋಕನ್‌ಗಳ ಮೂಲಕ ನಿಮ್ಮ ಸ್ಥಳೀಯ Claude Code ಚಂದಾದಾರಿಕೆಯನ್ನು ದೂರದಿಂದಲೇ ಬಳಸಲು ಅನುವು ಮಾಡುತ್ತದೆ. ಇದರಿಂದ ರಿಮೋಟ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ OAuth ದೃಢೀಕರಣ ಅಗತ್ಯವಿಲ್ಲ.

[CCM](/configuration/service/ccm) ನೋಡಿ.

**17**:

[OCM](/configuration/service/ocm) ನೋಡಿ.

**18**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.13.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.24 ಅಗತ್ಯವಿದೆ.

**19**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.13.0 Android 5.0 ಅನ್ನು ಬೆಂಬಲಿಸುವ ಕೊನೆಯ ಆವೃತ್ತಿಯಾಗಿರುತ್ತದೆ. ಅದೂ ಪ್ರತ್ಯೇಕ ಲೆಗಸಿ ಬಿಲ್ಡ್ ಮೂಲಕ ಮಾತ್ರ (`-legacy-android-5` ಪ್ರತ್ಯಯದೊಂದಿಗೆ).

Termux ಗೆ Android 7.0 ಅಥವಾ ನಂತರದ ಆವೃತ್ತಿ ಬೇಕಿರುವುದರಿಂದ ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಬೈನರಿಗಳಿಗೆ ಕನಿಷ್ಠ Android ಆವೃತ್ತಿಯನ್ನು Android 6.0 ಗೆ ಏರಿಸಲಾಗಿದೆ.

**20**:

ಈ ಅಪ್‌ಡೇಟ್‌ನಲ್ಲಿ Chrome 120+ ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳಲ್ಲಿ ಪ್ಯಾಡಿಂಗ್ ಎಕ್ಸ್‌ಟೆನ್ಶನ್ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ.

uTLS ಫಿಂಗರ್‌ಪ್ರಿಂಟಿಂಗ್‌ನ ದುರ್ಬಲತೆಗಳ ಕುರಿತ ಎಚ್ಚರಿಕೆಯನ್ನೂ ದಾಖಲಾತಿಗೆ ಸೇರಿಸಲಾಗಿದೆ. ವಿನ್ಯಾಸದಲ್ಲಿನ ಮೂಲಭೂತ ಮಿತಿಗಳಿಂದಾಗಿ ಸೆನ್ಸಾರ್‌ಶಿಪ್ ತಪ್ಪಿಸಲು uTLS ಅನ್ನು ಶಿಫಾರಸು ಮಾಡುವುದಿಲ್ಲ. TLS ಫಿಂಗರ್‌ಪ್ರಿಂಟಿಂಗ್ ತಡೆಯಲು ಬದಲಿಗೆ NaiveProxy ಬಳಸಿ.

#### 1.12.23

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-rc.5

* NaiveProxy ಔಟ್‌ಬೌಂಡ್‌ಗೆ `mipsle`, `mips64le`, `riscv64` ಮತ್ತು `loong64` ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ

#### 1.12.22

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-rc.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.21

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-rc.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.20

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-rc.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.19

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-beta.8

* `auto_redirect` ಗೆ ಫಾಲ್‌ಬ್ಯಾಕ್ ರೂಟಿಂಗ್ ನಿಯಮ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಸಿಸ್ಟಂ ಡೀಫಾಲ್ಟ್ ನಿಯಮಗಳ (32766: main, 32767: default) ನಂತರ ಪರಿಶೀಲಿಸುವ ಫಾಲ್‌ಬ್ಯಾಕ್ iproute2 ನಿಯಮ ಸೇರಿಸಲಾಗಿದೆ. ಸಿಸ್ಟಂ ಕೋಷ್ಟಕಗಳಲ್ಲಿ ರೂಟ್ ಸಿಗದಿದ್ದಾಗ ಟ್ರಾಫಿಕ್ sing-box ಕೋಷ್ಟಕಕ್ಕೆ ಹೋಗುವುದನ್ನು ಇದು ಖಚಿತಪಡಿಸುತ್ತದೆ.

`auto_redirect_iproute2_fallback_rule_index` ಮೂಲಕ ನಿಯಮದ ಸೂಚ್ಯಂಕವನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಬಹುದು (ಡೀಫಾಲ್ಟ್: 32768).

#### 1.12.18

* `auto_redirect` ಗೆ ಫಾಲ್‌ಬ್ಯಾಕ್ ರೂಟಿಂಗ್ ನಿಯಮ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಸಿಸ್ಟಂ ಡೀಫಾಲ್ಟ್ ನಿಯಮಗಳ (32766: main, 32767: default) ನಂತರ ಪರಿಶೀಲಿಸುವ ಫಾಲ್‌ಬ್ಯಾಕ್ iproute2 ನಿಯಮ ಸೇರಿಸಲಾಗಿದೆ. ಸಿಸ್ಟಂ ಕೋಷ್ಟಕಗಳಲ್ಲಿ ರೂಟ್ ಸಿಗದಿದ್ದಾಗ ಟ್ರಾಫಿಕ್ sing-box ಕೋಷ್ಟಕಕ್ಕೆ ಹೋಗುವುದನ್ನು ಇದು ಖಚಿತಪಡಿಸುತ್ತದೆ.

`auto_redirect_iproute2_fallback_rule_index` ಮೂಲಕ ನಿಯಮದ ಸೂಚ್ಯಂಕವನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಬಹುದು (ಡೀಫಾಲ್ಟ್: 32768).

#### 1.13.0-beta.6

* uTLS ಅನ್ನು v1.8.2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಈ ಅಪ್‌ಡೇಟ್‌ನಲ್ಲಿ Chrome 120+ ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳಲ್ಲಿ ಪ್ಯಾಡಿಂಗ್ ಎಕ್ಸ್‌ಟೆನ್ಶನ್ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ.

uTLS ಫಿಂಗರ್‌ಪ್ರಿಂಟಿಂಗ್‌ನ ದುರ್ಬಲತೆಗಳ ಕುರಿತ ಎಚ್ಚರಿಕೆಯನ್ನೂ ದಾಖಲಾತಿಗೆ ಸೇರಿಸಲಾಗಿದೆ. ವಿನ್ಯಾಸದಲ್ಲಿನ ಮೂಲಭೂತ ಮಿತಿಗಳಿಂದಾಗಿ ಸೆನ್ಸಾರ್‌ಶಿಪ್ ತಪ್ಪಿಸಲು uTLS ಅನ್ನು ಶಿಫಾರಸು ಮಾಡುವುದಿಲ್ಲ. TLS ಫಿಂಗರ್‌ಪ್ರಿಂಟಿಂಗ್ ತಡೆಯಲು ಬದಲಿಗೆ NaiveProxy ಬಳಸಿ.

#### 1.12.17

* uTLS ಅನ್ನು v1.8.2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಈ ಅಪ್‌ಡೇಟ್‌ನಲ್ಲಿ Chrome 120+ ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳಲ್ಲಿ ಪ್ಯಾಡಿಂಗ್ ಎಕ್ಸ್‌ಟೆನ್ಶನ್ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ.

uTLS ಫಿಂಗರ್‌ಪ್ರಿಂಟಿಂಗ್‌ನ ದುರ್ಬಲತೆಗಳ ಕುರಿತ ಎಚ್ಚರಿಕೆಯನ್ನೂ ದಾಖಲಾತಿಗೆ ಸೇರಿಸಲಾಗಿದೆ. ವಿನ್ಯಾಸದಲ್ಲಿನ ಮೂಲಭೂತ ಮಿತಿಗಳಿಂದಾಗಿ ಸೆನ್ಸಾರ್‌ಶಿಪ್ ತಪ್ಪಿಸಲು uTLS ಅನ್ನು ಶಿಫಾರಸು ಮಾಡುವುದಿಲ್ಲ. TLS ಫಿಂಗರ್‌ಪ್ರಿಂಟಿಂಗ್ ತಡೆಯಲು ಬದಲಿಗೆ NaiveProxy ಬಳಸಿ.

#### 1.13.0-beta.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.16

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ಮೂಲಕ ಕಾನ್ಫಿಗರೇಶನ್‌ಗಳನ್ನು ಹಂಚಿಕೊಳ್ಳಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Android: Xposed ಮೂಲಕ VPN ಪತ್ತೆಯನ್ನು ತಡೆಯಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.59.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-beta.2

* ಡಯಲ್ ಕ್ಷೇತ್ರಗಳಿಗೆ `bind_address_no_port` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಮೂಲ ವಿಳಾಸಕ್ಕೆ ಸ್ಪಷ್ಟವಾಗಿ ಬೈಂಡ್ ಮಾಡುವಾಗ Linux ಸಾಕೆಟ್ ಆಯ್ಕೆ `IP_BIND_ADDRESS_NO_PORT` ಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ.

ಇದು ಅನೇಕ ಸಂಪರ್ಕಗಳಿಗೆ ಒಂದೇ ಮೂಲ ಪೋರ್ಟ್ ಮರುಬಳಸಲು ಅನುವು ಮಾಡುತ್ತದೆ. ಇದರಿಂದ ಏಕಕಾಲದಲ್ಲಿ ಹೆಚ್ಚಿನ ಪ್ರಾಕ್ಸಿ ಸಂಪರ್ಕಗಳನ್ನು ನಿರ್ವಹಿಸಲು ಸಾಧ್ಯವಾಗುತ್ತದೆ.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#bind_address_no_port) ನೋಡಿ.

#### 1.13.0-beta.1

* Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ ಸಿಸ್ಟಂ ಇಂಟರ್‌ಫೇಸ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್ ಈಗ ಟ್ರಾಫಿಕ್ ಅನ್ನು ನೇರವಾಗಿ ನಿರ್ವಹಿಸಲು ಸಿಸ್ಟಂ TUN ಇಂಟರ್‌ಫೇಸ್ ರಚಿಸಬಹುದು.

[Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್](/configuration/endpoint/tailscale/#system_interface) ನೋಡಿ.

#### 1.12.15

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.36

* quic-go ಅನ್ನು ಹಿಂದಿನ v0.57.1 ಆವೃತ್ತಿಗೆ ಇಳಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.35

* `auto_redirect` ಗೆ ಪ್ರೀ-ಮ್ಯಾಚ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`auto_redirect` ಮೂಲಕ ಈಗ ರೂಟಿಂಗ್ ನಿಯಮಗಳ ಆಧಾರದಲ್ಲಿ ಸಂಪರ್ಕಗಳು sing-box ಅನ್ನು ಬೈಪಾಸ್ ಮಾಡುವಂತೆ ಮಾಡಬಹುದು.

ಈ ವೈಶಿಷ್ಟ್ಯಕ್ಕಾಗಿ `bypass` ಎಂಬ ಹೊಸ ನಿಯಮ ಕ್ರಿಯೆಯನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ. ಪ್ರೀ-ಮ್ಯಾಚ್ ಸಮಯದಲ್ಲಿ ನಿಯಮ ಹೊಂದಿದರೆ ಸಂಪರ್ಕವು sing-box ಅನ್ನು ಬೈಪಾಸ್ ಮಾಡಿ ನೇರವಾಗಿ ಸ್ಥಾಪನೆಯಾಗುತ್ತದೆ.

ಈ ವೈಶಿಷ್ಟ್ಯಕ್ಕೆ `auto_redirect` ಸಕ್ರಿಯಗೊಳಿಸಿದ Linux ಬೇಕು.

[ಪ್ರೀ-ಮ್ಯಾಚ್](/configuration/shared/pre-match/) ಮತ್ತು [ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#bypass) ನೋಡಿ.

#### 1.13.0-alpha.34

* Chrome Root Store ಪ್ರಮಾಣಪತ್ರ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ACME DNS-01 ಸವಾಲಿನ ಪೂರೈಕೆದಾರರಿಗೆ ಹೊಸ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* Linux ಮತ್ತು Windows ಗೆ Wi-Fi ಸ್ಥಿತಿಯ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* naiveproxy ಅನ್ನು 143.0.7499.109 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.58.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* tailscale ಅನ್ನು v1.92.4 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* go1.23 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **4**
* Android 5.0 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **5**

**1**:

`mozilla` ಜೊತೆಗೆ ಹೊಸ ಪ್ರಮಾಣಪತ್ರ ಸಂಗ್ರಹದ ಆಯ್ಕೆಯಾಗಿ `chrome` ಸೇರಿಸಲಾಗಿದೆ. ಎರಡೂ ಸಂಗ್ರಹಗಳು ಚೀನಾ ಮೂಲದ CA ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಹೊರಗಿಡುತ್ತವೆ.

[ಪ್ರಮಾಣಪತ್ರ](/configuration/certificate/#store) ನೋಡಿ.

**2**:

[DNS-01 ಸವಾಲು](/configuration/shared/dns01_challenge/) ನೋಡಿ.

**3**:

`wifi_ssid` ಮತ್ತು `wifi_bssid` ಆಧಾರಿತ ರೂಟಿಂಗ್ ನಿಯಮಗಳನ್ನು ಸಕ್ರಿಯಗೊಳಿಸಲು sing-box ಈಗ Linux ಮತ್ತು Windows ನಲ್ಲಿ Wi-Fi ಸ್ಥಿತಿಯನ್ನು ಗಮನಿಸಬಹುದು.

[Wi-Fi ಸ್ಥಿತಿ](/configuration/shared/wifi-state/) ನೋಡಿ.

**4**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.13.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.24 ಅಗತ್ಯವಿದೆ.

**5**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.13.0 Android 5.0 ಅನ್ನು ಬೆಂಬಲಿಸುವ ಕೊನೆಯ ಆವೃತ್ತಿಯಾಗಿರುತ್ತದೆ. ಅದೂ ಪ್ರತ್ಯೇಕ ಲೆಗಸಿ ಬಿಲ್ಡ್ ಮೂಲಕ ಮಾತ್ರ (`-legacy-android-5` ಪ್ರತ್ಯಯದೊಂದಿಗೆ).

Termux ಗೆ Android 7.0 ಅಥವಾ ನಂತರದ ಆವೃತ್ತಿ ಬೇಕಿರುವುದರಿಂದ ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಬೈನರಿಗಳಿಗೆ ಕನಿಷ್ಠ Android ಆವೃತ್ತಿಯನ್ನು Android 6.0 ಗೆ ಏರಿಸಲಾಗಿದೆ.

#### 1.12.14

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.33

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.32

* NaiveProxy ಔಟ್‌ಬೌಂಡ್‌ನಲ್ಲಿನ `certificate_public_key_sha256` ಆಯ್ಕೆಯನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಸ್ವಯಂ ಸಹಿ ಮಾಡಿದ ಪ್ರಮಾಣಪತ್ರಗಳು ಟ್ರಾಫಿಕ್ ನಡವಳಿಕೆಯನ್ನು ಗಣನೀಯವಾಗಿ ಬದಲಾಯಿಸುತ್ತವೆ. ಇದರಿಂದ ಟ್ರಾಫಿಕ್ ವಿಶ್ಲೇಷಣೆಯನ್ನು ತಡೆಯುವ NaiveProxy ವಿನ್ಯಾಸದ ಉದ್ದೇಶವೇ ವಿಫಲವಾಗುತ್ತದೆ. ಈ ಕಾರಣದಿಂದ ಮತ್ತು ನಿರ್ವಹಣೆಯ ವೆಚ್ಚದಿಂದಾಗಿ, ಸ್ವಯಂ ಸಹಿ ಮಾಡಿದ ಪ್ರಮಾಣಪತ್ರಗಳ ಬಳಕೆಯನ್ನು ಸರಳಗೊಳಿಸಲು ರೂಪಿಸಿದ `certificate_public_key_sha256` ಗೆ ಬೆಂಬಲ ಮುಂದುವರಿಸಲು ಕಾರಣವಿಲ್ಲ.

#### 1.13.0-alpha.31

* NaiveProxy ಔಟ್‌ಬೌಂಡ್‌ಗೆ QUIC ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* NaiveProxy ಗೆ QUIC ದಟ್ಟಣೆ ನಿಯಂತ್ರಣದ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

NaiveProxy ಔಟ್‌ಬೌಂಡ್ ಈಗ QUIC ಅನ್ನು ಬೆಂಬಲಿಸುತ್ತದೆ.

[NaiveProxy ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/naive/#quic) ನೋಡಿ.

**2**:

NaiveProxy ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್ ಈಗ BBR ಮತ್ತು BBRv2 ಸೇರಿದಂತೆ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದಾದ QUIC ದಟ್ಟಣೆ ನಿಯಂತ್ರಣ ಅಲ್ಗಾರಿದಮ್‌ಗಳನ್ನು ಬೆಂಬಲಿಸುತ್ತವೆ.

[NaiveProxy ಇನ್‌ಬೌಂಡ್](/configuration/inbound/naive/#quic_congestion_control) ಮತ್ತು [NaiveProxy ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/naive/#quic_congestion_control) ನೋಡಿ.

#### 1.13.0-alpha.30

* NaiveProxy ಔಟ್‌ಬೌಂಡ್‌ಗೆ ECH ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* `tls.ech.query_server_name` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* Windows ನಲ್ಲಿ NaiveProxy ಔಟ್‌ಬೌಂಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ **3**
* OpenAI Codex Multiplexer ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **4**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[NaiveProxy ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/naive/#tls) ನೋಡಿ.

**2**:

[TLS](/configuration/shared/tls/#query_server_name) ನೋಡಿ.

**3**:

ಪ್ರತಿ Windows ಬಿಡುಗಡೆಯಲ್ಲೂ ಈಗ `libcronet.dll` ಇರುತ್ತದೆ. ಈ ಫೈಲ್ `sing-box.exe` ಇರುವ ಡೈರೆಕ್ಟರಿಯಲ್ಲೇ ಅಥವಾ `PATH` ರಲ್ಲಿ ಪಟ್ಟಿ ಮಾಡಿದ ಡೈರೆಕ್ಟರಿಯಲ್ಲಿದೆ ಎಂದು ಖಚಿತಪಡಿಸಿಕೊಳ್ಳಿ.

**4**:

[OCM](/configuration/service/ocm) ನೋಡಿ.

#### 1.13.0-alpha.29

* NaiveProxy ಔಟ್‌ಬೌಂಡ್‌ಗೆ TCP ಮೂಲಕ UDP ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[NaiveProxy ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/naive/#udp_over_tcp) ನೋಡಿ.

#### 1.13.0-alpha.28

* NaiveProxy ಔಟ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಡಯಲ್ ಕ್ಷೇತ್ರಗಳಿಗೆ `disable_tcp_keep_alive`, `tcp_keep_alive` ಮತ್ತು `tcp_keep_alive_interval` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* TCP ಕೀಪ್-ಅಲೈವ್‌ನ ಡೀಫಾಲ್ಟ್ ಆರಂಭಿಕ ಅವಧಿಯನ್ನು 10 ನಿಮಿಷಗಳಿಂದ 5 ನಿಮಿಷಗಳಿಗೆ ಬದಲಾಯಿಸಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.57.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳು, Android, Windows ಮತ್ತು ಕೆಲವು Linux ಆರ್ಕಿಟೆಕ್ಚರ್‌ಗಳಲ್ಲಿ ಮಾತ್ರ ಲಭ್ಯವಿದೆ.

[NaiveProxy ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/naive/) ನೋಡಿ.

**2**:

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#tcp_keep_alive) ನೋಡಿ.

* __ದುರದೃಷ್ಟವಶಾತ್ ತಾಂತ್ರಿಕವಲ್ಲದ ಕಾರಣಗಳಿಂದಾಗಿ macOS ಕ್ಲೈಂಟ್‌ನ ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಆವೃತ್ತಿಗೆ ಸದ್ಯ ನೋಟರೈಸೇಶನ್ ಪಡೆಯಲು ನಮಗೆ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ. ಸಿಸ್ಟಂ ಎಕ್ಸ್‌ಟೆನ್ಶನ್‌ಗಳು ಕಾರ್ಯನಿರ್ವಹಿಸಲು ಸಹಿ ಅಗತ್ಯವಾದ್ದರಿಂದ ಇದರ ಬಿಡುಗಡೆಯನ್ನು ತಾತ್ಕಾಲಿಕವಾಗಿ ನಿಲ್ಲಿಸಬೇಕಾಗಿದೆ.__

__App Store ಬಿಡುಗಡೆಯ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಿ ಹೊಸ ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಡೆಸ್ಕ್‌ಟಾಪ್ ಕ್ಲೈಂಟ್ ಪರಿಚಯಿಸಲು ನಾವು ಯೋಜಿಸಿದ್ದೇವೆ. ಅಲ್ಲಿಯವರೆಗೆ TestFlight ನ ಕ್ಲೈಂಟ್‌ಗಳು ಮಾತ್ರ ಲಭ್ಯವಿರುತ್ತವೆ (ನೀವು Apple Developer Program ಸದಸ್ಯರಾಗಿದ್ದು ಮೂಲ ಕೋಡ್‌ನಿಂದ ಕಂಪೈಲ್ ಮಾಡಿದರೆ ಇದಕ್ಕೆ ಅಪವಾದ).__

#### 1.12.13

* naive ಇನ್‌ಬೌಂಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

__ದುರದೃಷ್ಟವಶಾತ್ ತಾಂತ್ರಿಕವಲ್ಲದ ಕಾರಣಗಳಿಂದಾಗಿ macOS ಕ್ಲೈಂಟ್‌ನ ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಆವೃತ್ತಿಗೆ ಸದ್ಯ ನೋಟರೈಸೇಶನ್ ಪಡೆಯಲು ನಮಗೆ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ. ಸಿಸ್ಟಂ ಎಕ್ಸ್‌ಟೆನ್ಶನ್‌ಗಳು ಕಾರ್ಯನಿರ್ವಹಿಸಲು ಸಹಿ ಅಗತ್ಯವಾದ್ದರಿಂದ ಇದರ ಬಿಡುಗಡೆಯನ್ನು ತಾತ್ಕಾಲಿಕವಾಗಿ ನಿಲ್ಲಿಸಬೇಕಾಗಿದೆ.__

__App Store ಬಿಡುಗಡೆಯ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಿ ಹೊಸ ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಡೆಸ್ಕ್‌ಟಾಪ್ ಕ್ಲೈಂಟ್ ಪರಿಚಯಿಸಲು ನಾವು ಯೋಜಿಸಿದ್ದೇವೆ. ಅಲ್ಲಿಯವರೆಗೆ TestFlight ನ ಕ್ಲೈಂಟ್‌ಗಳು ಮಾತ್ರ ಲಭ್ಯವಿರುತ್ತವೆ (ನೀವು Apple Developer Program ಸದಸ್ಯರಾಗಿದ್ದು ಮೂಲ ಕೋಡ್‌ನಿಂದ ಕಂಪೈಲ್ ಮಾಡಿದರೆ ಇದಕ್ಕೆ ಅಪವಾದ).__

#### 1.12.12

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.26

* quic-go ಅನ್ನು v0.55.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Hysteria2 ನಲ್ಲಿನ ಮೆಮೊರಿ ಸೋರಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.24

* Claude Code Multiplexer ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

CCM (Claude Code Multiplexer) ಸೇವೆಯು ಕಸ್ಟಮ್ ಟೋಕನ್‌ಗಳ ಮೂಲಕ ನಿಮ್ಮ ಸ್ಥಳೀಯ Claude Code ಚಂದಾದಾರಿಕೆಯನ್ನು ದೂರದಿಂದಲೇ ಬಳಸಲು ಅನುವು ಮಾಡುತ್ತದೆ. ಇದರಿಂದ ರಿಮೋಟ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ OAuth ದೃಢೀಕರಣ ಅಗತ್ಯವಿಲ್ಲ.

[CCM](/configuration/service/ccm) ನೋಡಿ.

#### 1.13.0-alpha.23

* MPTCP ಜೊತೆಗಿನ ಹೊಂದಾಣಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಂದಾಣಿಕೆಯ ಸಮಸ್ಯೆಗಳನ್ನು ಸರಿಪಡಿಸಲು `auto_redirect` ಈಗ ಡೀಫಾಲ್ಟ್ ಆಗಿ MPTCP ಸಂಪರ್ಕಗಳನ್ನು ತಿರಸ್ಕರಿಸುತ್ತದೆ. ಆದರೆ ಹೊಸ `exclude_mptcp` ಆಯ್ಕೆಯ ಮೂಲಕ ಅವು sing-box ಅನ್ನು ಬೈಪಾಸ್ ಮಾಡುವಂತೆ ಬದಲಾಯಿಸಬಹುದು.

[TUN](/configuration/inbound/tun/#exclude_mptcp) ನೋಡಿ.

#### 1.13.0-alpha.22

* uTLS ಅನ್ನು v1.8.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಈ ಅಪ್‌ಡೇಟ್ ಅನುಕರಿಸಿದ Chrome ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳ ಪತ್ತೆಗೆ ಕಾರಣವಾಗಬಹುದಾದ ಗಂಭೀರ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸುತ್ತದೆ. <https://github.com/refraction-networking/utls/pull/375> ನೋಡಿ.

#### 1.12.10

* uTLS ಅನ್ನು v1.8.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಈ ಅಪ್‌ಡೇಟ್ ಅನುಕರಿಸಿದ Chrome ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳ ಪತ್ತೆಗೆ ಕಾರಣವಾಗಬಹುದಾದ ಗಂಭೀರ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸುತ್ತದೆ. <https://github.com/refraction-networking/utls/pull/375> ನೋಡಿ.

#### 1.13.0-alpha.21

* ಕ್ಲೈಂಟ್ ಆಯ್ಕೆಗಳಲ್ಲಿ mTLS ಬೆಂಬಲ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

[TLS](/configuration/shared/tls/) ನೋಡಿ.

#### 1.12.9

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.16

* TLS ಆಯ್ಕೆಗಳಿಗೆ ಕರ್ವ್ ಆದ್ಯತೆಗಳು, ಪಿನ್ ಮಾಡಿದ ಸಾರ್ವಜನಿಕ ಕೀಯ SHA256 ಮತ್ತು mTLS ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

[TLS](/configuration/shared/tls/) ನೋಡಿ.

#### 1.13.0-alpha.15

* quic-go ಅನ್ನು v0.54.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು v20250811 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Tailscale ಅನ್ನು v1.86.5 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.8

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.13.0-alpha.10

* kTLS ಬೆಂಬಲವನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

kTLS ಈಗ uTLS ಹೊರತುಪಡಿಸಿ ಇತರ ಕಸ್ಟಮ್ TLS ಅನುಷ್ಠಾನಗಳೊಂದಿಗೆ ಹೊಂದಿಕೊಳ್ಳುತ್ತದೆ.

#### 1.12.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.0

* DNS ಸರ್ವರ್‌ಗಳನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ **1**
* ಡೊಮೇನ್ ರಿಸಾಲ್ವರ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ**2**
* ರೂಟ್ ಆಯ್ಕೆಗಳಿಗೆ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್ TLS ಆಯ್ಕೆಗಳಿಗೆ TLS ಫ್ರಾಗ್ಮೆಂಟ್/ರೆಕಾರ್ಡ್ ಫ್ರಾಗ್ಮೆಂಟ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* ಪ್ರಮಾಣಪತ್ರ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **4**
* Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್ ಮತ್ತು DNS ಸರ್ವರ್ ಸೇರಿಸಲಾಗಿದೆ **5**
* go1.22 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **6**
* AnyTLS ಪ್ರೋಟೋಕಾಲ್ ಸೇರಿಸಲಾಗಿದೆ **7**
* ಪ್ರಮಾಣಿತ ಲೈಬ್ರರಿಯ ECH ಅನುಷ್ಠಾನಕ್ಕೆ ವಲಸೆ ಮಾಡಲಾಗಿದೆ **8**
* NTP ಸ್ನಿಫರ್ ಸೇರಿಸಲಾಗಿದೆ **9**
* ShadowTLS ಇನ್‌ಬೌಂಡ್‌ಗೆ ವೈಲ್ಡ್‌ಕಾರ್ಡ್ SNI ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **10**
* `auto_redirect` ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **11**
* ಲಿಸನರ್‌ಗಳಿಗೆ ನಿಯಂತ್ರಣ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **12**
* DERP ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **13**
* Resolved ಸೇವೆ ಮತ್ತು DNS ಸರ್ವರ್ ಸೇರಿಸಲಾಗಿದೆ **14**
* SSM API ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **15**
* tun ಗೆ ಲೂಪ್‌ಬ್ಯಾಕ್ ವಿಳಾಸ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **16**
* Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ tun ಕಾರ್ಯಕ್ಷಮತೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **17**
* quic-go ಅನ್ನು v0.52.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು 20250319.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ಸ್ಟೋರ್‌ಗಳಲ್ಲಿ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳ ಸ್ಥಿತಿಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **18**

**1**:

ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆ ಮತ್ತು ವಿಸ್ತರಣಾ ಸಾಮರ್ಥ್ಯಕ್ಕಾಗಿ DNS ಸರ್ವರ್‌ಗಳನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ.

[DNS ಸರ್ವರ್](/configuration/dns/server/) ನೋಡಿ.

ವಲಸೆಗಾಗಿ [ಹೊಸ DNS ಸರ್ವರ್ ಫಾರ್ಮ್ಯಾಟ್‌ಗಳಿಗೆ ವಲಸೆ ಮಾಡುವುದು](/migration/#ಹೊಸ-dns-ಸರ್ವರ್-ಫಾರ್ಮ್ಯಾಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-to-new-dns-server-formats) ನೋಡಿ.

ಹಳೆಯ ಫಾರ್ಮ್ಯಾಟ್‌ಗಳೊಂದಿಗಿನ ಹೊಂದಾಣಿಕೆಯನ್ನು sing-box 1.14.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

**2**:

ಲೆಗಸಿ `outbound` DNS ನಿಯಮಗಳನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಅವುಗಳ ಬದಲು ಹೊಸ `domain_resolver` ಆಯ್ಕೆಯನ್ನು ಬಳಸಬಹುದು.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#domain_resolver) ಮತ್ತು [ರೂಟ್](/configuration/route/#default_domain_resolver) ನೋಡಿ.

ವಲಸೆಗಾಗಿ [ಔಟ್‌ಬೌಂಡ್ DNS ನಿಯಮ ಅಂಶಗಳನ್ನು ಡೊಮೇನ್ ರಿಸಾಲ್ವರ್‌ಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಔಟ್ಬೌಂಡ್-dns-ನಿಯಮ-ಐಟಂಗಳನ್ನು-ಡೊಮೇನ್-ರಿಸಾಲ್ವರ್ಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-outbound-dns-rule-items-to-domain-resolver) ನೋಡಿ.

**3**:

[ರೂಟ್ ಕ್ರಿಯೆ](/configuration/route/rule_action/#tls_fragment) ಮತ್ತು [TLS](/configuration/shared/tls/) ನೋಡಿ.

**4**:

ಹೊಸ ಪ್ರಮಾಣಪತ್ರ ಆಯ್ಕೆಗಳ ಮೂಲಕ ವಿಶ್ವಾಸಾರ್ಹ X509 CA ಪ್ರಮಾಣಪತ್ರಗಳ ಡೀಫಾಲ್ಟ್ ಪಟ್ಟಿಯನ್ನು ನಿರ್ವಹಿಸಬಹುದು.

ಸಿಸ್ಟಂ ಪ್ರಮಾಣಪತ್ರ ಪಟ್ಟಿಯಲ್ಲಿ Go Android ನ ವಿಶ್ವಾಸಾರ್ಹ ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಸರಿಯಾಗಿ ಓದದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ.

ಬದಲಿಗೆ Mozilla Included List ಬಳಸಬಹುದು ಅಥವಾ ನೀವೇ ವಿಶ್ವಾಸಾರ್ಹ ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಸೇರಿಸಬಹುದು.

[ಪ್ರಮಾಣಪತ್ರ](/configuration/certificate/) ನೋಡಿ.

**5**:

[Tailscale](/configuration/endpoint/tailscale/) ನೋಡಿ.

**6**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.12.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.23 ಅಗತ್ಯವಿದೆ.

Windows 7 ಬಳಕೆದಾರರಿಗಾಗಿ ಲೆಗಸಿ ಬೈನರಿಗಳನ್ನು ಈಗ Go 1.23 ಮತ್ತು [MetaCubeX/go](https://github.com/MetaCubeX/go) ನ ಪ್ಯಾಚ್‌ಗಳೊಂದಿಗೆ ಕಂಪೈಲ್ ಮಾಡುವುದನ್ನು ಮುಂದುವರಿಸಲಾಗಿದೆ.

**7**:

ಹೊಸ AnyTLS ಪ್ರೋಟೋಕಾಲ್ TLS ಪ್ರಾಕ್ಸಿ ಟ್ರಾಫಿಕ್ ಲಕ್ಷಣಗಳನ್ನು ಕಡಿಮೆ ಮಾಡುತ್ತದೆ ಎನ್ನಲಾಗಿದೆ. ಇದರಲ್ಲಿ ಹೊಸ ಮಲ್ಟಿಪ್ಲೆಕ್ಸಿಂಗ್ ವಿಧಾನವೂ ಇದೆ.

[AnyTLS ಇನ್‌ಬೌಂಡ್](/configuration/inbound/anytls/) ಮತ್ತು [AnyTLS ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/anytls/) ನೋಡಿ.

**8**:

[TLS](/configuration/shared/tls) ನೋಡಿ.

`with_ech` ಬಿಲ್ಡ್ ಟ್ಯಾಗ್ ಇನ್ನು ಮುಂದೆ ಅಗತ್ಯವಿಲ್ಲದ ಕಾರಣ ಅದನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ.

**9**:

[ಪ್ರೋಟೋಕಾಲ್ ಸ್ನಿಫಿಂಗ್](/configuration/route/sniff/) ನೋಡಿ.

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) ನೋಡಿ.

**11**:

`auto_redirect` ಈಗ tun ಮತ್ತು Docker ಬ್ರಿಡ್ಜ್ ನೆಟ್‌ವರ್ಕ್‌ಗಳ ನಡುವಿನ ಹೊಂದಾಣಿಕೆ ಸಮಸ್ಯೆಗಳನ್ನು ಸರಿಪಡಿಸುತ್ತದೆ. [Tun](/configuration/inbound/tun/#auto_redirect) ನೋಡಿ.

**12**:

ಈಗ ಲಿಸನ್ ಕ್ಷೇತ್ರಗಳಲ್ಲಿ `bind_interface`, `routing_mark` ಮತ್ತು `reuse_addr` ಸೆಟ್ ಮಾಡಬಹುದು.

[ಲಿಸನ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/listen/) ನೋಡಿ.

**13**:

DERP ಸೇವೆಯು [derper](https://pkg.go.dev/tailscale.com/cmd/derper) ನಂತಹ Tailscale DERP ಸರ್ವರ್ ಆಗಿದೆ.

[DERP ಸೇವೆ](/configuration/service/derp/) ನೋಡಿ.

**14**:

Resolved ಸೇವೆಯು ಇತರ ಪ್ರೋಗ್ರಾಂಗಳಿಂದ (ಉದಾಹರಣೆಗೆ NetworkManager) DNS ಸೆಟ್ಟಿಂಗ್‌ಗಳನ್ನು ಸ್ವೀಕರಿಸಿ DNS ರೆಸಲ್ಯೂಶನ್ ಒದಗಿಸಲು systemd-resolved DBUS ಸೇವೆಯನ್ನು ಅನುಕರಿಸುತ್ತದೆ.

[Resolved ಸೇವೆ](/configuration/service/resolved/) ಮತ್ತು [Resolved DNS ಸರ್ವರ್](/configuration/dns/server/resolved/) ನೋಡಿ.

**15**:

SSM API ಸೇವೆಯು Shadowsocks ಸರ್ವರ್‌ಗಳನ್ನು ನಿರ್ವಹಿಸುವ RESTful API ಸರ್ವರ್ ಆಗಿದೆ.

[SSM API ಸೇವೆ](/configuration/service/ssm-api/) ನೋಡಿ.

**16**:

TUN ನಲ್ಲಿ ಈಗ SideStore ನ StosVPN ಅಳವಡಿಸಲಾಗಿದೆ.

[Tun](/configuration/inbound/tun/#loopback_address) ನೋಡಿ.

**17**:

Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ, ವಿಶೇಷವಾಗಿ gVisor ಸ್ಟ್ಯಾಕ್‌ನಲ್ಲಿ, tun ಇನ್‌ಬೌಂಡ್‌ನ ಕಾರ್ಯಕ್ಷಮತೆಯನ್ನು ಗಣನೀಯವಾಗಿ ಸುಧಾರಿಸಲಾಗಿದೆ.

ಕೆಳಗಿನ ಡೇಟಾವನ್ನು M4 MacBook Pro ನಲ್ಲಿ [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) ಬಳಸಿ ಪರೀಕ್ಷಿಸಲಾಗಿದೆ.

| ಆವೃತ್ತಿ | ಸ್ಟ್ಯಾಕ್ | MTU | ಅಪ್‌ಲೋಡ್ | ಡೌನ್‌ಲೋಡ್ |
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

App Store ಮತ್ತು Play Store ನಲ್ಲಿ ನಮ್ಮ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡುವಾಗ ಸಮಸ್ಯೆಗಳು ಮುಂದುವರಿದಿವೆ. ಆ್ಯಪ್‌ಗಳನ್ನು ಮರುಬರೆದು ಮತ್ತೆ ಸಲ್ಲಿಸುವವರೆಗೆ ಅವುಗಳನ್ನು ಮರುಸ್ಥಾಪಿಸಲು ಸಾಧ್ಯವಿಲ್ಲವೆಂದು ಪರಿಗಣಿಸಿದ್ದೇವೆ. ಆದ್ದರಿಂದ ಈ ಬಿಡುಗಡೆಯ ನಂತರ ಹೊಸ ಮಾಹಿತಿ ಇದ್ದರೆ ಮಾತ್ರ ಈ ಸೂಚನೆಯನ್ನು ಮತ್ತೆ ನೀಡುತ್ತೇವೆ.

### 1.11.15

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.32

* Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ tun ಕಾರ್ಯಕ್ಷಮತೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ, ವಿಶೇಷವಾಗಿ gVisor ಸ್ಟ್ಯಾಕ್‌ನಲ್ಲಿ, tun ಇನ್‌ಬೌಂಡ್‌ನ ಕಾರ್ಯಕ್ಷಮತೆಯನ್ನು ಗಣನೀಯವಾಗಿ ಸುಧಾರಿಸಲಾಗಿದೆ.

### 1.11.14

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.24

* `tls_fragment` ಮತ್ತು `tls_record_fragment` ಎರಡನ್ನೂ ಒಟ್ಟಿಗೆ ಸಕ್ರಿಯಗೊಳಿಸಲು ಅವಕಾಶ ನೀಡಲಾಗಿದೆ **1**
* TLS ಕ್ಲೈಂಟ್ ಕಾನ್ಫಿಗರೇಶನ್ ಗೂ ಫ್ರಾಗ್ಮೆಂಟ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಡೀಬಗ್ ಮಾಡಲು ಮಾತ್ರ. ರೆಕಾರ್ಡ್ ಫ್ರಾಗ್ಮೆಂಟೇಶನ್ ಕಾರ್ಯನಿರ್ವಹಿಸಿದರೆ ಇದನ್ನು ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಲು ಶಿಫಾರಸು ಮಾಡಲಾಗಿದೆ.

[ರೂಟ್ ಕ್ರಿಯೆ](/configuration/route/rule_action/#tls_fragment) ನೋಡಿ.

**2**:

[TLS](/configuration/shared/tls/) ನೋಡಿ.

#### 1.12.0-beta.23

* tun ಗೆ ಲೂಪ್‌ಬ್ಯಾಕ್ ವಿಳಾಸ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ssm-api ಗೆ ಕ್ಯಾಶ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

TUN ನಲ್ಲಿ ಈಗ SideStore ನ StosVPN ಅಳವಡಿಸಲಾಗಿದೆ.

[Tun](/configuration/inbound/tun/#loopback_address) ನೋಡಿ.

**2**:

[SSM API ಸೇವೆ](/configuration/service/ssm-api/#cache_path) ನೋಡಿ.

#### 1.12.0-beta.21

* DERP ಸೇವೆಯಲ್ಲಿ `home` ಆಯ್ಕೆ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

derper ನ `-home` ಫ್ಲ್ಯಾಗ್‌ನಂತೆ ಈಗ DERP ಮುಖಪುಟದಲ್ಲಿ ಏನು ತೋರಿಸಬೇಕೆಂದು ಆಯ್ಕೆ ಮಾಡಬಹುದು.

[DERP](/configuration/service/derp/#home) ನೋಡಿ.

### 1.11.13

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.17

* quic-go ಅನ್ನು v0.52.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.0-beta.15

* DERP ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **1**
* Resolved ಸೇವೆ ಮತ್ತು DNS ಸರ್ವರ್ ಸೇರಿಸಲಾಗಿದೆ **2**
* SSM API ಸೇವೆ ಸೇರಿಸಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

DERP ಸೇವೆಯು [derper](https://pkg.go.dev/tailscale.com/cmd/derper) ನಂತಹ Tailscale DERP ಸರ್ವರ್ ಆಗಿದೆ.

[DERP ಸೇವೆ](/configuration/service/derp/) ನೋಡಿ.

**2**:

Resolved ಸೇವೆಯು ಇತರ ಪ್ರೋಗ್ರಾಂಗಳಿಂದ (ಉದಾಹರಣೆಗೆ NetworkManager) DNS ಸೆಟ್ಟಿಂಗ್‌ಗಳನ್ನು ಸ್ವೀಕರಿಸಿ DNS ರೆಸಲ್ಯೂಶನ್ ಒದಗಿಸಲು systemd-resolved DBUS ಸೇವೆಯನ್ನು ಅನುಕರಿಸುತ್ತದೆ.

[Resolved ಸೇವೆ](/configuration/service/resolved/) ಮತ್ತು [Resolved DNS ಸರ್ವರ್](/configuration/dns/server/resolved/) ನೋಡಿ.

**3**:

SSM API ಸೇವೆಯು Shadowsocks ಸರ್ವರ್‌ಗಳನ್ನು ನಿರ್ವಹಿಸುವ RESTful API ಸರ್ವರ್ ಆಗಿದೆ.

[SSM API ಸೇವೆ](/configuration/service/ssm-api/) ನೋಡಿ.

### 1.11.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.13

* TLS ರೆಕಾರ್ಡ್ ಫ್ರಾಗ್ಮೆಂಟ್ ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* Tailscale ನಲ್ಲಿ ಬಿಟ್ಟುಹೋಗಿದ್ದ `accept_routes` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[ರೂಟ್ ಕ್ರಿಯೆ](/configuration/route/rule_action/#tls_record_fragment) ನೋಡಿ.

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) ನೋಡಿ.

#### 1.12.0-beta.10

* ಲಿಸನರ್‌ಗಳಿಗೆ ನಿಯಂತ್ರಣ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಈಗ ಲಿಸನ್ ಕ್ಷೇತ್ರಗಳಲ್ಲಿ `bind_interface`, `routing_mark` ಮತ್ತು `reuse_addr` ಸೆಟ್ ಮಾಡಬಹುದು.

[ಲಿಸನ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/listen/) ನೋಡಿ.

### 1.11.10

* `block` ಔಟ್‌ಬೌಂಡ್‌ನ ಅಸಮ್ಮತಿ ಹಿಂಪಡೆಯಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಸೆಲೆಕ್ಟರ್‌ಗಳಲ್ಲಿ `block` ಔಟ್‌ಬೌಂಡ್ ಬಳಸುವುದಕ್ಕೆ ಇನ್ನೂ ಪರ್ಯಾಯವಿಲ್ಲ. ಆದ್ದರಿಂದ ಮುಂದೆ ಪರ್ಯಾಯ ಲಭ್ಯವಾಗುವವರೆಗೆ `block` ಔಟ್‌ಬೌಂಡ್‌ನ ಅಸಮ್ಮತಿಯನ್ನು ತಾತ್ಕಾಲಿಕವಾಗಿ ಹಿಂಪಡೆಯಲು ನಿರ್ಧರಿಸಿದ್ದೇವೆ.

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.9

* quic-go ಅನ್ನು v0.51.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.11.9

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.11.8

* `auto_redirect` ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`auto_redirect` ಈಗ TUN ಮತ್ತು Docker ಬ್ರಿಡ್ಜ್ ನೆಟ್‌ವರ್ಕ್‌ಗಳ ನಡುವಿನ ಹೊಂದಾಣಿಕೆ ಸಮಸ್ಯೆಗಳನ್ನು ಸರಿಪಡಿಸುತ್ತದೆ. [Tun](/configuration/inbound/tun/#auto_redirect) ನೋಡಿ.

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.11.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-beta.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`auto_redirect` ಈಗ tun ಮತ್ತು Docker ಬ್ರಿಡ್ಜ್ ನೆಟ್‌ವರ್ಕ್‌ಗಳ ನಡುವಿನ ಹೊಂದಾಣಿಕೆ ಸಮಸ್ಯೆಗಳನ್ನು ಸರಿಪಡಿಸುತ್ತದೆ. [Tun](/configuration/inbound/tun/#auto_redirect) ನೋಡಿ.

### 1.11.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-alpha.19

* gVisor ಅನ್ನು 20250319.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.0-alpha.18

* ShadowTLS ಇನ್‌ಬೌಂಡ್‌ಗೆ ವೈಲ್ಡ್‌ಕಾರ್ಡ್ SNI ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) ನೋಡಿ.

#### 1.12.0-alpha.17

* NTP ಸ್ನಿಫರ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[ಪ್ರೋಟೋಕಾಲ್ ಸ್ನಿಫಿಂಗ್](/configuration/route/sniff/) ನೋಡಿ.

#### 1.12.0-alpha.16

* `domain_resolver` ನಡವಳಿಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಒಂದೇ DNS ಸರ್ವರ್ ಕಾನ್ಫಿಗರ್ ಮಾಡಿದಾಗ `route.default_domain_resolver` ಅಥವಾ `outbound.domain_resolver` ಈಗ ಐಚ್ಛಿಕವಾಗಿದೆ.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#domain_resolver) ನೋಡಿ.

### 1.11.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಾವು ನಿಯಮಗಳನ್ನು ಉಲ್ಲಂಘಿಸಿದ್ದೇವೆಂದು ಪರಿಶೀಲಕರು ತಪ್ಪಾಗಿ ನಿರ್ಧರಿಸಿದ್ದರಿಂದ App Store ನಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ತಾತ್ಕಾಲಿಕವಾಗಿ ಸಾಧ್ಯವಾಗುತ್ತಿಲ್ಲ (TestFlight ಬಳಕೆದಾರರಿಗೆ ಪರಿಣಾಮವಿಲ್ಲ)._

#### 1.12.0-alpha.13

* `predefined` DNS ಸರ್ವರ್ ಅನ್ನು DNS ನಿಯಮ ಕ್ರಿಯೆಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[DNS ನಿಯಮ ಕ್ರಿಯೆ](/configuration/dns/rule_action/#predefined) ನೋಡಿ.

### 1.11.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.0-alpha.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.0-alpha.10

* AnyTLS ಪ್ರೋಟೋಕಾಲ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* `resolve` ರೂಟ್ ಕ್ರಿಯೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **2**
* ಪ್ರಮಾಣಿತ ಲೈಬ್ರರಿಯ ECH ಅನುಷ್ಠಾನಕ್ಕೆ ವಲಸೆ ಮಾಡಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ AnyTLS ಪ್ರೋಟೋಕಾಲ್ TLS ಪ್ರಾಕ್ಸಿ ಟ್ರಾಫಿಕ್ ಲಕ್ಷಣಗಳನ್ನು ಕಡಿಮೆ ಮಾಡುತ್ತದೆ ಎನ್ನಲಾಗಿದೆ. ಇದರಲ್ಲಿ ಹೊಸ ಮಲ್ಟಿಪ್ಲೆಕ್ಸಿಂಗ್ ವಿಧಾನವೂ ಇದೆ.

[AnyTLS ಇನ್‌ಬೌಂಡ್](/configuration/inbound/anytls/) ಮತ್ತು [AnyTLS ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/anytls/) ನೋಡಿ.

**2**:

DNS ರೂಟ್ ಕ್ರಿಯೆಗಳಂತೆ `resolve` ರೂಟ್ ಕ್ರಿಯೆಯೂ ಈಗ `disable_cache` ಮತ್ತು ಇತರ ಆಯ್ಕೆಗಳನ್ನು ಸ್ವೀಕರಿಸುತ್ತದೆ. [ರೂಟ್ ಕ್ರಿಯೆ](/configuration/route/rule_action) ನೋಡಿ.

**3**:

[TLS](/configuration/shared/tls) ನೋಡಿ.

`with_ech` ಬಿಲ್ಡ್ ಟ್ಯಾಗ್ ಇನ್ನು ಮುಂದೆ ಅಗತ್ಯವಿಲ್ಲದ ಕಾರಣ ಅದನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ.

#### 1.12.0-alpha.7

* Tailscale DNS ಸರ್ವರ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Tailscale](/configuration/dns/server/tailscale/) ನೋಡಿ.

#### 1.12.0-alpha.6

* Tailscale ಎಂಡ್‌ಪಾಯಿಂಟ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* go1.22 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Tailscale](/configuration/endpoint/tailscale/) ನೋಡಿ.

**2**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.12.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.23 ಅಗತ್ಯವಿದೆ.

Windows 7 ಬಳಕೆದಾರರಿಗಾಗಿ ಲೆಗಸಿ ಬೈನರಿಗಳನ್ನು ಈಗ Go 1.23 ಮತ್ತು [MetaCubeX/go](https://github.com/MetaCubeX/go) ನ ಪ್ಯಾಚ್‌ಗಳೊಂದಿಗೆ ಕಂಪೈಲ್ ಮಾಡುವುದನ್ನು ಮುಂದುವರಿಸಲಾಗಿದೆ.

### 1.11.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಿರಂತರ ಏಕೀಕರಣ ಪ್ರಕ್ರಿಯೆಯ ದೋಷದಿಂದಾಗಿ ತಪ್ಪಾದ ಬೈನರಿಗಳನ್ನು ಬಿಡುಗಡೆ ಮಾಡಿದ್ದರಿಂದ ಈ ಆವೃತ್ತಿ 1.11.2 ಅನ್ನು ಬದಲಿಸುತ್ತದೆ._

#### 1.12.0-alpha.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.11.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.0-alpha.2

* quic-go ಅನ್ನು v0.49.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.12.0-alpha.1

* DNS ಸರ್ವರ್‌ಗಳನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ **1**
* ಡೊಮೇನ್ ರಿಸಾಲ್ವರ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ**2**
* TLS ಫ್ರಾಗ್ಮೆಂಟ್ ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* ಪ್ರಮಾಣಪತ್ರ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **4**

**1**:

ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆ ಮತ್ತು ವಿಸ್ತರಣಾ ಸಾಮರ್ಥ್ಯಕ್ಕಾಗಿ DNS ಸರ್ವರ್‌ಗಳನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ.

[DNS ಸರ್ವರ್](/configuration/dns/server/) ನೋಡಿ.

ವಲಸೆಗಾಗಿ [ಹೊಸ DNS ಸರ್ವರ್ ಫಾರ್ಮ್ಯಾಟ್‌ಗಳಿಗೆ ವಲಸೆ ಮಾಡುವುದು](/migration/#ಹೊಸ-dns-ಸರ್ವರ್-ಫಾರ್ಮ್ಯಾಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-to-new-dns-server-formats) ನೋಡಿ.

ಹಳೆಯ ಫಾರ್ಮ್ಯಾಟ್‌ಗಳೊಂದಿಗಿನ ಹೊಂದಾಣಿಕೆಯನ್ನು sing-box 1.14.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

**2**:

ಲೆಗಸಿ `outbound` DNS ನಿಯಮಗಳನ್ನು ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ. ಅವುಗಳ ಬದಲು ಹೊಸ `domain_resolver` ಆಯ್ಕೆಯನ್ನು ಬಳಸಬಹುದು.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#domain_resolver) ಮತ್ತು [ರೂಟ್](/configuration/route/#default_domain_resolver) ನೋಡಿ.

ವಲಸೆಗಾಗಿ [ಔಟ್‌ಬೌಂಡ್ DNS ನಿಯಮ ಅಂಶಗಳನ್ನು ಡೊಮೇನ್ ರಿಸಾಲ್ವರ್‌ಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಔಟ್ಬೌಂಡ್-dns-ನಿಯಮ-ಐಟಂಗಳನ್ನು-ಡೊಮೇನ್-ರಿಸಾಲ್ವರ್ಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-outbound-dns-rule-items-to-domain-resolver) ನೋಡಿ.

**3**:

ಹೊಸ TLS ಫ್ರಾಗ್ಮೆಂಟ್ ರೂಟ್ ಆಯ್ಕೆಗಳಿಂದ TLS ಹ್ಯಾಂಡ್‌ಶೇಕ್‌ಗಳನ್ನು ತುಂಡುಗಳಾಗಿ ವಿಭಜಿಸಿ ಫೈರ್‌ವಾಲ್‌ಗಳನ್ನು ಬೈಪಾಸ್ ಮಾಡಬಹುದು.

ಈ ವೈಶಿಷ್ಟ್ಯವು **ಸರಳ ಪಠ್ಯದ ಪ್ಯಾಕೆಟ್ ಹೊಂದಾಣಿಕೆ** ಆಧಾರಿತ ಸರಳ ಫೈರ್‌ವಾಲ್‌ಗಳನ್ನು ತಪ್ಪಿಸಲು ಉದ್ದೇಶಿಸಲಾಗಿದೆ. ನೈಜ ಸೆನ್ಸಾರ್‌ಶಿಪ್ ತಪ್ಪಿಸಲು ಇದನ್ನು ಬಳಸಬಾರದು.

ಕಾರ್ಯಕ್ಷಮತೆಯನ್ನು ಗಮನದಲ್ಲಿಟ್ಟುಕೊಂಡು ಇದನ್ನು ವಿನ್ಯಾಸಗೊಳಿಸಿಲ್ಲ. ಆದ್ದರಿಂದ ಎಲ್ಲ ಸಂಪರ್ಕಗಳಿಗೂ ಅನ್ವಯಿಸದೆ ನಿರ್ಬಂಧಿತವೆಂದು ತಿಳಿದಿರುವ ಸರ್ವರ್ ಹೆಸರುಗಳಿಗೆ ಮಾತ್ರ ಅನ್ವಯಿಸಬೇಕು.

[ರೂಟ್ ಕ್ರಿಯೆ](/configuration/route/rule_action/#tls_fragment) ನೋಡಿ.

**4**:

ಹೊಸ ಪ್ರಮಾಣಪತ್ರ ಆಯ್ಕೆಗಳ ಮೂಲಕ ವಿಶ್ವಾಸಾರ್ಹ X509 CA ಪ್ರಮಾಣಪತ್ರಗಳ ಡೀಫಾಲ್ಟ್ ಪಟ್ಟಿಯನ್ನು ನಿರ್ವಹಿಸಬಹುದು.

ಸಿಸ್ಟಂ ಪ್ರಮಾಣಪತ್ರ ಪಟ್ಟಿಯಲ್ಲಿ Go Android ನ ವಿಶ್ವಾಸಾರ್ಹ ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಸರಿಯಾಗಿ ಓದದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ.

ಬದಲಿಗೆ Mozilla Included List ಬಳಸಬಹುದು ಅಥವಾ ನೀವೇ ವಿಶ್ವಾಸಾರ್ಹ ಪ್ರಮಾಣಪತ್ರಗಳನ್ನು ಸೇರಿಸಬಹುದು.

[ಪ್ರಮಾಣಪತ್ರ](/configuration/certificate/) ನೋಡಿ.

### 1.11.0

1.10 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* ನಿಯಮ ಕ್ರಿಯೆಗಳನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **1**
* tun ಹೊಂದಾಣಿಕೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **3**
* ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ರೂಟ್ ಕ್ರಿಯೆಗಳಲ್ಲಿ ವಿಲೀನಗೊಳಿಸಲಾಗಿದೆ **4**
* `network_type`, `network_is_expensive` ಮತ್ತು `network_is_constrainted` ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **5**
* ಬಹು ನೆಟ್‌ವರ್ಕ್ ಡಯಲಿಂಗ್ ಸೇರಿಸಲಾಗಿದೆ **6**
* `cache_capacity` DNS ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **7**
* `override_address` ಮತ್ತು `override_port` ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **8**
* WireGuard ಔಟ್‌ಬೌಂಡ್ ಅನ್ನು ಎಂಡ್‌ಪಾಯಿಂಟ್ ಆಗಿ ಅಪ್‌ಗ್ರೇಡ್ ಮಾಡಲಾಗಿದೆ **9**
* WireGuard ಗೆ UDP GSO ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಪರಿಸ್ಥಿತಿಗೆ ತಕ್ಕಂತೆ GSO ಹೊಂದಿಕೊಳ್ಳುವಂತೆ ಮಾಡಲಾಗಿದೆ **10**
* UDP ಟೈಮ್‌ಔಟ್ ರೂಟ್ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **11**
* Hysteria2 ಗೆ ಇನ್ನಷ್ಟು ಮರೆಮಾಚುವ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **12**
* `rule-set merge` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* Hysteria2 ಗೆ ಪೋರ್ಟ್ ಹಾಪಿಂಗ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **13**
* Hysteria2 `ignore_client_bandwidth` ನಡವಳಿಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **14**

**1**:

ಹೊಸ ನಿಯಮ ಕ್ರಿಯೆಗಳು ಲೆಗಸಿ ಇನ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳು ಮತ್ತು ವಿಶೇಷ ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳ ಸ್ಥಾನ ಪಡೆಯುತ್ತವೆ. ಇವನ್ನು ಪ್ರೀ-ಮ್ಯಾಚ್‌ಗಾಗಿಯೂ ಬಳಸಬಹುದು **2**.

[ನಿಯಮ](/configuration/route/rule/), [ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/), [DNS ನಿಯಮ](/configuration/dns/rule/) ಮತ್ತು [DNS ನಿಯಮ ಕ್ರಿಯೆ](/configuration/dns/rule_action/) ನೋಡಿ.

ವಲಸೆಗಾಗಿ [ಲೆಗಸಿ ವಿಶೇಷ ಔಟ್‌ಬೌಂಡ್‌ಗಳನ್ನು ನಿಯಮ ಕ್ರಿಯೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಲೆಗಸಿ-ವಿಶೇಷ-ಔಟ್ಬೌಂಡ್ಗಳನ್ನು-ನಿಯಮ-ಕ್ರಿಯೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-legacy-special-outbounds-to-rule-actions), [ಲೆಗಸಿ ಇನ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳನ್ನು ನಿಯಮ ಕ್ರಿಯೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಲೆಗಸಿ-ಇನ್ಬೌಂಡ್-ಕ್ಷೇತ್ರಗಳನ್ನು-ನಿಯಮ-ಕ್ರಿಯೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-legacy-inbound-fields-to-rule-actions) ಮತ್ತು [ಲೆಗಸಿ DNS ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ನಿಯಮ ಕ್ರಿಯೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) ನೋಡಿ.

**2**:

Surge ನ ಪ್ರೀ-ಮ್ಯಾಚ್ ಅನ್ನು ಹೋಲುತ್ತದೆ.

ನಿರ್ದಿಷ್ಟವಾಗಿ ಹೇಳುವುದಾದರೆ, tun ಹೊಂದಾಣಿಕೆ ಸುಧಾರಿಸಲು ಹೊಸ ನಿಯಮ ಕ್ರಿಯೆಗಳು ಸಂಪರ್ಕ ಸ್ಥಾಪನೆಗೂ ಮುನ್ನವೇ TCP RST ಮೂಲಕ (TCP ಸಂಪರ್ಕಗಳಿಗೆ) ಮತ್ತು ICMP ಪೋರ್ಟ್ ತಲುಪಲಾಗದ ಸೂಚನೆಯ ಮೂಲಕ (UDP ಪ್ಯಾಕೆಟ್‌ಗಳಿಗೆ) ಸಂಪರ್ಕಗಳನ್ನು ತಿರಸ್ಕರಿಸಲು ಅನುವು ಮಾಡುತ್ತವೆ.

[ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/) ನೋಡಿ.

**3**:

`gvisor` tun ಸ್ಟ್ಯಾಕ್ ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ ವಿನಂತಿ ರೂಟಿಂಗ್ ಹಂತ ದಾಟಿದರೂ ಔಟ್‌ಬೌಂಡ್ ಸಂಪರ್ಕ ಸ್ಥಾಪನೆ ವಿಫಲವಾದರೆ ಸಂಪರ್ಕವನ್ನು ಸ್ಥಾಪಿಸುವ ಅಗತ್ಯವಿಲ್ಲ. ಪ್ರತಿಯಾಗಿ TCP RST ಕಳುಹಿಸಲಾಗುತ್ತದೆ.

**4**:

DNS ರೂಟ್ ಕ್ರಿಯೆಗಳಲ್ಲಿನ ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ಇನ್ನು ಮುಂದೆ ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ ಎಂದು ಪರಿಗಣಿಸುವುದಿಲ್ಲ. [DNS ರೂಟ್ ಕ್ರಿಯೆ](/configuration/dns/rule_action/) ನೋಡಿ.

ಜೊತೆಗೆ ಈಗ ರೂಟ್ ಕ್ರಿಯೆಯಲ್ಲಿ `udp_disable_domain_unmapping` ಮತ್ತು `udp_connect` ಅನ್ನೂ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು. [ರೂಟ್ ಕ್ರಿಯೆ](/configuration/route/rule_action/) ನೋಡಿ.

**5**:

ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಬಳಸುವಾಗ ಹೊಸ ರೂಟಿಂಗ್ ನಿಯಮ ಅಂಶಗಳಿಂದ ನೆಟ್‌ವರ್ಕ್ ಪ್ರಕಾರ (Wi-Fi, ಸೆಲ್ಯುಲರ್ ಇತ್ಯಾದಿ), ನೆಟ್‌ವರ್ಕ್ ದುಬಾರಿಯೇ ಮತ್ತು ಕಡಿಮೆ ಡೇಟಾ ಮೋಡ್ ಸಕ್ರಿಯವಾಗಿದೆಯೇ ಎಂಬುದರ ಆಧಾರದಲ್ಲಿ ಹೊಂದಿಸಬಹುದು.

[ರೂಟ್ ನಿಯಮ](/configuration/route/rule/), [DNS ರೂಟ್ ನಿಯಮ](/configuration/dns/rule/) ಮತ್ತು [ಹೆಡ್‌ಲೆಸ್ ನಿಯಮ](/configuration/rule-set/headless-rule/) ನೋಡಿ.

**6**:

Surge ನ ಕಾರ್ಯತಂತ್ರವನ್ನು ಹೋಲುತ್ತದೆ.

ಹೊಸ ಆಯ್ಕೆಗಳಿಂದ ಹಲವು ನೆಟ್‌ವರ್ಕ್ ಇಂಟರ್‌ಫೇಸ್‌ಗಳನ್ನು ಬಳಸಿ ಸಂಪರ್ಕಿಸಬಹುದು, ಒಂದೇ ಪ್ರಕಾರದ ಇಂಟರ್‌ಫೇಸ್‌ಗೆ ಆದ್ಯತೆ ನೀಡಬಹುದು ಅಥವಾ ಅದನ್ನೇ ಬಳಸಬಹುದು ಹಾಗೂ ಇತರ ಇಂಟರ್‌ಫೇಸ್‌ಗಳಿಗೆ ಬದಲಾಗಲು ಟೈಮ್‌ಔಟ್ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#network_strategy), [ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#network_strategy) ಮತ್ತು [ರೂಟ್](/configuration/route/#default_network_strategy) ನೋಡಿ.

**7**:

[DNS](/configuration/dns/#cache_capacity) ನೋಡಿ.

**8**:

[ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#override_address) ಮತ್ತು [ಗಮ್ಯಸ್ಥಾನ ಓವರ್‌ರೈಡ್ ಕ್ಷೇತ್ರಗಳನ್ನು ರೂಟ್ ಆಯ್ಕೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಗಮ್ಯಸ್ಥಾನ-ಓವರ್ರೈಡ್-ಕ್ಷೇತ್ರಗಳನ್ನು-ರೂಟ್-ಆಯ್ಕೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-destination-override-fields-to-route-options) ನೋಡಿ.

**9**:

ಹೊಸ WireGuard ಎಂಡ್‌ಪಾಯಿಂಟ್ ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್ ಸಾಮರ್ಥ್ಯಗಳನ್ನು ಸಂಯೋಜಿಸುತ್ತದೆ. ಹಳೆಯ ಔಟ್‌ಬೌಂಡ್ ಅನ್ನು sing-box 1.13.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

[ಎಂಡ್‌ಪಾಯಿಂಟ್](/configuration/endpoint/), [WireGuard ಎಂಡ್‌ಪಾಯಿಂಟ್](/configuration/endpoint/wireguard/) ಮತ್ತು [WireGuard ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳನ್ನು ರೂಟ್ ಆಯ್ಕೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#wireguard-ಔಟ್ಬೌಂಡ್-ಅನ್ನು-ಎಂಡ್ಪಾಯಿಂಟ್ಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-wireguard-outbound-to-endpoint) ನೋಡಿ.

**10**:

WireGuard ಔಟ್‌ಬೌಂಡ್ ಮತ್ತು ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ GSO ಲಭ್ಯವಿದ್ದಾಗ ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಸಕ್ರಿಯಗೊಳ್ಳುತ್ತದೆ. [WireGuard ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/wireguard/#gso) ನೋಡಿ.

TUN ನಿಂದ GSO ತೆಗೆದುಹಾಕಲಾಗಿದೆ. [ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳು](/deprecated/#tun-ನಲ್ಲಿ-gso-ಆಯ್ಕೆ-gso-option-in-tun) ನೋಡಿ.

**11**:

[ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#udp_timeout) ನೋಡಿ.

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) ನೋಡಿ.

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) ನೋಡಿ.

**14**:

`up_mbps` ಮತ್ತು `down_mbps` ಸೆಟ್ ಮಾಡಿದ್ದರೆ `ignore_client_bandwidth` ಬದಲಾಗಿ ಕ್ಲೈಂಟ್‌ಗಳು BBR CC ಬಳಸದಂತೆ ತಡೆಯುತ್ತದೆ.

### 1.10.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-beta.20

* Hysteria2 `ignore_client_bandwidth` ನಡವಳಿಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`up_mbps` ಮತ್ತು `down_mbps` ಸೆಟ್ ಮಾಡಿದ್ದರೆ `ignore_client_bandwidth` ಬದಲಾಗಿ ಕ್ಲೈಂಟ್‌ಗಳು BBR CC ಬಳಸದಂತೆ ತಡೆಯುತ್ತದೆ.

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) ನೋಡಿ.

#### 1.11.0-beta.17

* Hysteria2 ಗೆ ಪೋರ್ಟ್ ಹಾಪಿಂಗ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) ನೋಡಿ.

#### 1.11.0-beta.14

* ರೂಟ್ (ಹೊರಗಿಡುವ) ವಿಳಾಸ ಸೆಟ್‌ಗಳನ್ನು ರೂಟ್‌ಗಳಿಗೆ ಸೇರಿಸಲು ಅವಕಾಶ ನೀಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`auto_redirect` ಸಕ್ರಿಯವಾಗಿಲ್ಲದಾಗ `route[_exclude]_address_set` ಅನ್ನು ನೇರವಾಗಿ tun ರೂಟ್‌ಗಳಿಗೆ ಸೇರಿಸಿ (`route[_exclude]_address` ಗೆ ಸಮಾನ).

Android VpnService ಹೆಚ್ಚಿನ ಸಂಖ್ಯೆಯ ರೂಟ್‌ಗಳನ್ನು ನಿರ್ವಹಿಸಲು ಸಾಧ್ಯವಿಲ್ಲದ ಕಾರಣ (DeadSystemException) ಇದು **Android ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ನಲ್ಲಿ ಕಾರ್ಯನಿರ್ವಹಿಸುವುದಿಲ್ಲ** ಎಂಬುದನ್ನು ಗಮನಿಸಿ. ಇತರ ಎಲ್ಲ ಕಮಾಂಡ್ ಲೈನ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಮತ್ತು Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ ಸರಿಯಾಗಿ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತದೆ.

[route_address_set](/configuration/inbound/tun/#route_address_set) ಮತ್ತು [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) ನೋಡಿ.

#### 1.11.0-beta.12

* `rule-set merge` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-beta.3

* Hysteria2 ಗೆ ಇನ್ನಷ್ಟು ಮರೆಮಾಚುವ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) ನೋಡಿ.

#### 1.11.0-alpha.25

* quic-go ಅನ್ನು v0.48.2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-alpha.22

* UDP ಟೈಮ್‌ಔಟ್ ರೂಟ್ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#udp_timeout) ನೋಡಿ.

#### 1.11.0-alpha.20

* WireGuard ಗೆ UDP GSO ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಪರಿಸ್ಥಿತಿಗೆ ತಕ್ಕಂತೆ GSO ಹೊಂದಿಕೊಳ್ಳುವಂತೆ ಮಾಡಲಾಗಿದೆ **1**

**1**:

WireGuard ಔಟ್‌ಬೌಂಡ್ ಮತ್ತು ಎಂಡ್‌ಪಾಯಿಂಟ್‌ಗೆ GSO ಲಭ್ಯವಿದ್ದಾಗ ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಸಕ್ರಿಯಗೊಳ್ಳುತ್ತದೆ. [WireGuard ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/wireguard/#gso) ನೋಡಿ.

TUN ನಿಂದ GSO ತೆಗೆದುಹಾಕಲಾಗಿದೆ. [ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳು](/deprecated/#tun-ನಲ್ಲಿ-gso-ಆಯ್ಕೆ-gso-option-in-tun) ನೋಡಿ.

#### 1.11.0-alpha.19

* WireGuard ಔಟ್‌ಬೌಂಡ್ ಅನ್ನು ಎಂಡ್‌ಪಾಯಿಂಟ್ ಆಗಿ ಅಪ್‌ಗ್ರೇಡ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ WireGuard ಎಂಡ್‌ಪಾಯಿಂಟ್ ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್ ಸಾಮರ್ಥ್ಯಗಳನ್ನು ಸಂಯೋಜಿಸುತ್ತದೆ. ಹಳೆಯ ಔಟ್‌ಬೌಂಡ್ ಅನ್ನು sing-box 1.13.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

[ಎಂಡ್‌ಪಾಯಿಂಟ್](/configuration/endpoint/), [WireGuard ಎಂಡ್‌ಪಾಯಿಂಟ್](/configuration/endpoint/wireguard/) ಮತ್ತು [WireGuard ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳನ್ನು ರೂಟ್ ಆಯ್ಕೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#wireguard-ಔಟ್ಬೌಂಡ್-ಅನ್ನು-ಎಂಡ್ಪಾಯಿಂಟ್ಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-wireguard-outbound-to-endpoint) ನೋಡಿ.

### 1.10.2

* ಅಸಮ್ಮತಿ ಎಚ್ಚರಿಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* HTTP/mixed ಇನ್‌ಬೌಂಡ್‌ಗಳಲ್ಲಿ WebSocket ಸಂಪರ್ಕಗಳ ಪ್ರಾಕ್ಸಿ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-alpha.18

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-alpha.16

* `cache_capacity` DNS ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* `override_address` ಮತ್ತು `override_port` ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[DNS](/configuration/dns/#cache_capacity) ನೋಡಿ.

**2**:

[ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#override_address) ಮತ್ತು [ಗಮ್ಯಸ್ಥಾನ ಓವರ್‌ರೈಡ್ ಕ್ಷೇತ್ರಗಳನ್ನು ರೂಟ್ ಆಯ್ಕೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಗಮ್ಯಸ್ಥಾನ-ಓವರ್ರೈಡ್-ಕ್ಷೇತ್ರಗಳನ್ನು-ರೂಟ್-ಆಯ್ಕೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-destination-override-fields-to-route-options) ನೋಡಿ.

#### 1.11.0-alpha.15

* ಬಹು ನೆಟ್‌ವರ್ಕ್ ಡಯಲಿಂಗ್ ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ ಆಯ್ಕೆಗಳಿಂದ ನೆಟ್‌ವರ್ಕ್ ಕಾರ್ಯತಂತ್ರವನ್ನು ಅಗತ್ಯಕ್ಕೆ ತಕ್ಕಂತೆ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#network_strategy), [ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#network_strategy) ಮತ್ತು [ರೂಟ್](/configuration/route/#default_network_strategy) ನೋಡಿ.

#### 1.11.0-alpha.14

* ಬಹು ನೆಟ್‌ವರ್ಕ್ ಡಯಲಿಂಗ್ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Surge ನ ಕಾರ್ಯತಂತ್ರವನ್ನು ಹೋಲುತ್ತದೆ.

ಹೊಸ ಆಯ್ಕೆಗಳಿಂದ ಹಲವು ನೆಟ್‌ವರ್ಕ್ ಇಂಟರ್‌ಫೇಸ್‌ಗಳನ್ನು ಬಳಸಿ ಸಂಪರ್ಕಿಸಬಹುದು, ಒಂದೇ ಪ್ರಕಾರದ ಇಂಟರ್‌ಫೇಸ್‌ಗೆ ಆದ್ಯತೆ ನೀಡಬಹುದು ಅಥವಾ ಅದನ್ನೇ ಬಳಸಬಹುದು ಹಾಗೂ ಇತರ ಇಂಟರ್‌ಫೇಸ್‌ಗಳಿಗೆ ಬದಲಾಗಲು ಟೈಮ್‌ಔಟ್ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/#network_strategy), [ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/#network_strategy) ಮತ್ತು [ರೂಟ್](/configuration/route/#default_network_strategy) ನೋಡಿ.

#### 1.11.0-alpha.13

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-alpha.12

* ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ರೂಟ್ ಕ್ರಿಯೆಗಳಲ್ಲಿ ವಿಲೀನಗೊಳಿಸಲಾಗಿದೆ **1**
* `network_type`, `network_is_expensive` ಮತ್ತು `network_is_constrainted` ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

DNS ರೂಟ್ ಕ್ರಿಯೆಗಳಲ್ಲಿನ ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ಇನ್ನು ಮುಂದೆ ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ ಎಂದು ಪರಿಗಣಿಸುವುದಿಲ್ಲ. [DNS ರೂಟ್ ಕ್ರಿಯೆ](/configuration/dns/rule_action/) ನೋಡಿ.

ಜೊತೆಗೆ ಈಗ ರೂಟ್ ಕ್ರಿಯೆಯಲ್ಲಿ `udp_disable_domain_unmapping` ಮತ್ತು `udp_connect` ಅನ್ನೂ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು. [ರೂಟ್ ಕ್ರಿಯೆ](/configuration/route/rule_action/) ನೋಡಿ.

**2**:

ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಬಳಸುವಾಗ ಹೊಸ ರೂಟಿಂಗ್ ನಿಯಮ ಅಂಶಗಳಿಂದ ನೆಟ್‌ವರ್ಕ್ ಪ್ರಕಾರ (Wi-Fi, ಸೆಲ್ಯುಲರ್ ಇತ್ಯಾದಿ), ನೆಟ್‌ವರ್ಕ್ ದುಬಾರಿಯೇ ಮತ್ತು ಕಡಿಮೆ ಡೇಟಾ ಮೋಡ್ ಸಕ್ರಿಯವಾಗಿದೆಯೇ ಎಂಬುದರ ಆಧಾರದಲ್ಲಿ ಹೊಂದಿಸಬಹುದು.

[ರೂಟ್ ನಿಯಮ](/configuration/route/rule/), [DNS ರೂಟ್ ನಿಯಮ](/configuration/dns/rule/) ಮತ್ತು [ಹೆಡ್‌ಲೆಸ್ ನಿಯಮ](/configuration/rule-set/headless-rule/) ನೋಡಿ.

#### 1.11.0-alpha.9

* tun ಹೊಂದಾಣಿಕೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`gvisor` tun ಸ್ಟ್ಯಾಕ್ ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ ವಿನಂತಿ ರೂಟಿಂಗ್ ಹಂತ ದಾಟಿದರೂ ಔಟ್‌ಬೌಂಡ್ ಸಂಪರ್ಕ ಸ್ಥಾಪನೆ ವಿಫಲವಾದರೆ ಸಂಪರ್ಕವನ್ನು ಸ್ಥಾಪಿಸುವ ಅಗತ್ಯವಿಲ್ಲ. ಪ್ರತಿಯಾಗಿ TCP RST ಕಳುಹಿಸಲಾಗುತ್ತದೆ.

#### 1.11.0-alpha.7

* ನಿಯಮ ಕ್ರಿಯೆಗಳನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **1**

**1**:

ಹೊಸ ನಿಯಮ ಕ್ರಿಯೆಗಳು ಲೆಗಸಿ ಇನ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳು ಮತ್ತು ವಿಶೇಷ ಔಟ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳ ಸ್ಥಾನ ಪಡೆಯುತ್ತವೆ. ಇವನ್ನು ಪ್ರೀ-ಮ್ಯಾಚ್‌ಗಾಗಿಯೂ ಬಳಸಬಹುದು **2**.

[ನಿಯಮ](/configuration/route/rule/), [ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/), [DNS ನಿಯಮ](/configuration/dns/rule/) ಮತ್ತು [DNS ನಿಯಮ ಕ್ರಿಯೆ](/configuration/dns/rule_action/) ನೋಡಿ.

ವಲಸೆಗಾಗಿ [ಲೆಗಸಿ ವಿಶೇಷ ಔಟ್‌ಬೌಂಡ್‌ಗಳನ್ನು ನಿಯಮ ಕ್ರಿಯೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಲೆಗಸಿ-ವಿಶೇಷ-ಔಟ್ಬೌಂಡ್ಗಳನ್ನು-ನಿಯಮ-ಕ್ರಿಯೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-legacy-special-outbounds-to-rule-actions), [ಲೆಗಸಿ ಇನ್‌ಬೌಂಡ್ ಕ್ಷೇತ್ರಗಳನ್ನು ನಿಯಮ ಕ್ರಿಯೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#ಲೆಗಸಿ-ಇನ್ಬೌಂಡ್-ಕ್ಷೇತ್ರಗಳನ್ನು-ನಿಯಮ-ಕ್ರಿಯೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-legacy-inbound-fields-to-rule-actions) ಮತ್ತು [ಲೆಗಸಿ DNS ರೂಟ್ ಆಯ್ಕೆಗಳನ್ನು ನಿಯಮ ಕ್ರಿಯೆಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) ನೋಡಿ.

**2**:

Surge ನ ಪ್ರೀ-ಮ್ಯಾಚ್ ಅನ್ನು ಹೋಲುತ್ತದೆ.

ನಿರ್ದಿಷ್ಟವಾಗಿ ಹೇಳುವುದಾದರೆ, tun ಹೊಂದಾಣಿಕೆ ಸುಧಾರಿಸಲು ಹೊಸ ನಿಯಮ ಕ್ರಿಯೆಗಳು ಸಂಪರ್ಕ ಸ್ಥಾಪನೆಗೂ ಮುನ್ನವೇ TCP RST ಮೂಲಕ (TCP ಸಂಪರ್ಕಗಳಿಗೆ) ಮತ್ತು ICMP ಪೋರ್ಟ್ ತಲುಪಲಾಗದ ಸೂಚನೆಯ ಮೂಲಕ (UDP ಪ್ಯಾಕೆಟ್‌ಗಳಿಗೆ) ಸಂಪರ್ಕಗಳನ್ನು ತಿರಸ್ಕರಿಸಲು ಅನುವು ಮಾಡುತ್ತವೆ.

[ನಿಯಮ ಕ್ರಿಯೆ](/configuration/route/rule_action/) ನೋಡಿ.

#### 1.11.0-alpha.6

* quic-go ಅನ್ನು v0.48.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* tun ಗೆ ಗೇಟ್‌ವೇ ಸರಿಯಾಗಿ ಸೆಟ್ ಆಗುವಂತೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-alpha.2

* ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳ ಬಳಕೆಗೆ ಎಚ್ಚರಿಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.11.0-alpha.1

* quic-go ಅನ್ನು v0.48.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.10.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.10.0

1.9 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನವನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **1**
* AdGuard DNS Filter ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* TUN ವಿಳಾಸ ಕ್ಷೇತ್ರಗಳನ್ನು ವಿಲೀನಗೊಳಿಸಲಾಗಿದೆ **3**
* `auto-route` ಮತ್ತು `auto-redirect` ಗೆ ಕಸ್ಟಮ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **4**
* go1.18 ಮತ್ತು go1.19 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **5**
* JSON ಕಾನ್ಫಿಗರೇಶನ್‌ನಲ್ಲಿ ಕೊನೆಯ ಅಂಶದ ನಂತರ ಅಲ್ಪವಿರಾಮ ಬಳಸಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಸ್ನಿಫರ್‌ಗಳನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **6**
* ಹೊಸ `inline` ನಿಯಮ ಸೆಟ್ ಪ್ರಕಾರ ಸೇರಿಸಲಾಗಿದೆ **7**
* Clash API ಗೆ ಪ್ರವೇಶ ನಿಯಂತ್ರಣ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **8**
* `rule_set_ip_cidr_accept_empty` DNS ವಿಳಾಸ ಫಿಲ್ಟರ್ ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ **9**
* ಸ್ಥಳೀಯ ನಿಯಮ ಸೆಟ್‌ಗೆ ಸ್ವಯಂಚಾಲಿತ ಮರುಲೋಡ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* fsnotify ಬಳಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **10**
* `rule-set match` ಆಜ್ಞೆಗೆ IP ವಿಳಾಸ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* `rule-set decompile` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* `process_path_regex` ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* uTLS ಅನ್ನು v1.6.7 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **11**
* ನಿಯಮ ಸೆಟ್‌ಗಳ ಮೆಮೊರಿ ಬಳಕೆಯನ್ನು ಉತ್ತಮಗೊಳಿಸಲಾಗಿದೆ **12**

**1**:

ಹೊಸ ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನ ವೈಶಿಷ್ಟ್ಯದಿಂದ ಪ್ರಾಕ್ಸಿ ಕಾರ್ಯಕ್ಷಮತೆ ಹೆಚ್ಚಿಸಲು TUN ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಸಂಪರ್ಕ ಮರುನಿರ್ದೇಶನ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನ ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ ಹೊಸ ರೂಟ್ ವಿಳಾಸ ಸೆಟ್ ಆಯ್ಕೆಗಳಿಂದ ನಿರ್ದಿಷ್ಟ ನಿಯಮ ಸೆಟ್ ನ ಗಮ್ಯಸ್ಥಾನ IP CIDR ನಿಯಮಗಳನ್ನು ಫೈರ್‌ವಾಲ್‌ನಲ್ಲಿ ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆಗೆ ನಿರ್ದಿಷ್ಟಪಡಿಸಿದ ಅಥವಾ ನಿರ್ದಿಷ್ಟಪಡಿಸದ ಗಮ್ಯಸ್ಥಾನಗಳು sing-box ರೂಟ್‌ಗಳನ್ನು ಬೈಪಾಸ್ ಮಾಡುತ್ತವೆ (ಉದಾಹರಣೆಗೆ ರೂಟರ್‌ನಲ್ಲಿ ನೇರ ಟ್ರಾಫಿಕ್‌ಗೆ ಹಾರ್ಡ್‌ವೇರ್ ಆಫ್‌ಲೋಡಿಂಗ್ ಉಳಿಸಿಕೊಳ್ಳಬಹುದು).

[TUN](/configuration/inbound/tun) ನೋಡಿ.

**2**:

ಹೊಸ ವೈಶಿಷ್ಟ್ಯದಿಂದ AdGuard Home ಇಲ್ಲದೆಯೇ sing-box ನಲ್ಲಿ AdGuard DNS Filter ಪಟ್ಟಿಗಳನ್ನು ಬಳಸಬಹುದು.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) ನೋಡಿ.

**3**:

[ವಲಸೆ](/migration/#tun-ವಿಳಾಸ-ಕ್ಷೇತ್ರಗಳನ್ನು-ವಿಲೀನಗೊಳಿಸಲಾಗಿದೆ-tun-address-fields-are-merged) ನೋಡಿ.

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ಮತ್ತು [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) ನೋಡಿ.

**5**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.10.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.20 ಅಗತ್ಯವಿದೆ.

**6**:

BitTorrent, DTLS, RDP ಮತ್ತು SSH ಸ್ನಿಫರ್‌ಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ.

QUIC ಸ್ನಿಫರ್ ಈಗ Chromium ವಿನಂತಿಗಳಿಂದ ಸರ್ವರ್ ಹೆಸರನ್ನು ಸರಿಯಾಗಿ ಹೊರತೆಗೆಯಬಹುದು. Chromium, Safari, Firefox ಮತ್ತು quic-go (Chrome ನಂತೆ ಕಾಣುವ uquic ಸೇರಿದಂತೆ) ನಂತಹ ಸಾಮಾನ್ಯ QUIC ಕ್ಲೈಂಟ್‌ಗಳನ್ನು ಗುರುತಿಸಬಹುದು.

**7**:

ಹೊಸ [ನಿಯಮ ಸೆಟ್](/configuration/rule-set/) ಪ್ರಕಾರ inline (ಇದೇ ಡೀಫಾಲ್ಟ್ ಪ್ರಕಾರವೂ ಆಗಿದೆ) ನಿಯಮ ಸೆಟ್ ಫೈಲ್ ರಚಿಸದೆಯೇ ಹೆಡ್‌ಲೆಸ್ ನಿಯಮಗಳನ್ನು ನೇರವಾಗಿ ಬರೆಯಲು ಅನುವು ಮಾಡುತ್ತದೆ.

**8**:

ಹೊಸ ಪ್ರವೇಶ ನಿಯಂತ್ರಣ ಆಯ್ಕೆಗಳಿಂದ ನಿಮ್ಮ ಸ್ಥಳೀಯ ನೆಟ್‌ವರ್ಕ್‌ನಲ್ಲಿನ Clash API ಗೆ Clash ಡ್ಯಾಶ್‌ಬೋರ್ಡ್‌ಗಳು ಪ್ರವೇಶ ಪಡೆಯಲು ಅನುಮತಿಸಬಹುದು. ಎಲ್ಲರಿಗೂ ಅನುಮತಿ ನೀಡುವ ಬದಲು API ಪ್ರವೇಶಿಸಬಹುದಾದ ವೆಬ್‌ಸೈಟ್‌ಗಳನ್ನು ನೀವೇ ಮಿತಿಗೊಳಿಸಬಹುದು.

[Clash API](/configuration/experimental/clash-api/) ನೋಡಿ.

**9**:

[DNS ನಿಯಮ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) ನೋಡಿ.

**10**:

sing-box ಈಗ fsnotify ಅನ್ನು ಸರಿಯಾಗಿ ಬಳಸುತ್ತದೆ. ಗುರಿ ಫೈಲ್ ಅನ್ನು ಅಳಿಸಿದರೆ ಅಥವಾ ಹೆಸರು ಬದಲಿಸುವ ಮೂಲಕ ಮರುರಚಿಸಿದರೆ (ಉದಾಹರಣೆಗೆ `mv`) ಗಮನಿಸುವುದನ್ನು ನಿಲ್ಲಿಸುವುದಿಲ್ಲ.

`tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ಮತ್ತು `rule_set.path` ಸೇರಿದಂತೆ ಮರುಲೋಡ್ ಬೆಂಬಲಿಸುವ ಎಲ್ಲ ಮಾರ್ಗದ ಆಯ್ಕೆಗಳಿಗೆ ಇದು ಅನ್ವಯಿಸುತ್ತದೆ.

**11**:

ಕೆಲವು ಲೆಗಸಿ chrome ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ. ಅವುಗಳ ಬದಲು chrome ಬಳಸಲಾಗುತ್ತದೆ. [utls](/configuration/shared/tls#utls) ನೋಡಿ.

**12**:

[ಮೂಲ ಫಾರ್ಮ್ಯಾಟ್](/configuration/rule-set/source-format/#version) ನೋಡಿ.

### 1.9.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-beta.11

* uTLS ಅನ್ನು v1.6.7 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**

**1**:

ಕೆಲವು ಲೆಗಸಿ chrome ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ. ಅವುಗಳ ಬದಲು chrome ಬಳಸಲಾಗುತ್ತದೆ. [utls](/configuration/shared/tls#utls) ನೋಡಿ.

#### 1.10.0-beta.10

* `process_path_regex` ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_sing-box ನ macOS ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಆವೃತ್ತಿಗಳು (>=1.9.5/<1.10.0-beta.11) ಈಗ ಯಾವುದೇ ಸೂಚನೆ ನೀಡದೆ ವಿಫಲವಾಗುತ್ತಿವೆ. ಆರಂಭಿಸಲು ಸಿಸ್ಟಂ ಎಕ್ಸ್‌ಟೆನ್ಶನ್‌ಗೆ **Full Disk Access** ಅನುಮತಿಯನ್ನು ನೀವೇ ನೀಡಬೇಕು. ಬಹುಶಃ Apple ನ ಭದ್ರತಾ ನೀತಿಯ ಬದಲಾವಣೆ ಇದಕ್ಕೆ ಕಾರಣ. ಮುಂದಿನ ಆವೃತ್ತಿಗಳಲ್ಲಿ ಬಳಕೆದಾರರಿಗೆ ಇದರ ಕುರಿತು ಸೂಚನೆ ನೀಡುತ್ತೇವೆ._

### 1.9.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.9.5

* quic-go ಅನ್ನು v0.47.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* direct ಡಯಲರ್ ಡೊಮೇನ್ ಪರಿಹರಿಸದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಖಾಲಿ DNS ಕ್ಯಾಶ್ ಪಡೆದಾಗ ದೋಷ ಹಿಂದಿರುಗಿಸದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* go1.23 ಜೊತೆಗಿನ ಬಿಲ್ಡ್ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಸ್ಟ್ರೀಮ್ ಸ್ನಿಫರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* clash-api ನಲ್ಲಿನ ತಪ್ಪಾದ ಮರುನಿರ್ದೇಶನವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* WireGuard ಈವೆಂಟ್ ಚಾನಲ್ ಸೋರಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಕ್ಯಾಶ್ ಮಾಡಿದ ಸಂಪರ್ಕ ಓದುವ ಸಮಯಮಿತಿಯನ್ನು ಕಡೆಗಣಿಸುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Windows ನಲ್ಲಿ ಸಂಪರ್ಕ ಕಡಿತಗೊಂಡ ಇಂಟರ್‌ಫೇಸ್ ಡೀಫಾಲ್ಟ್ ಆಗಿ ಆಯ್ಕೆಯಾಗುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಕ್ಲೈಂಟ್‌ಗಳ ಬಂಡಲ್ ಗುರುತುಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**

**1**:

[ವಲಸೆ](/migration/#apple-ಪ್ಲಾಟ್ಫಾರ್ಮ್-ಕ್ಲೈಂಟ್ಗಳಲ್ಲಿ-bundle-identifier-ನವೀಕರಣಗಳು-bundle-identifier-updates-in-apple-platform-clients) ನೋಡಿ.

ಎಲ್ಲ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಮತ್ತೆ App Store ಗೆ ತರಲು ಪ್ರಯತ್ನಿಸುತ್ತಿದ್ದೇವೆ. ಒಂದು ವಾರದಲ್ಲಿ ಇದು ಪೂರ್ಣಗೊಳ್ಳುವ ನಿರೀಕ್ಷೆಯಿದೆ (App Store ನಲ್ಲಿ SFI ಮತ್ತು TestFlight ನಲ್ಲಿ ಇತರ ಆ್ಯಪ್‌ಗಳು ಈಗಾಗಲೇ ಲಭ್ಯವಿವೆ).

#### 1.10.0-beta.8

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ಇಂಟರ್ನೆಟ್ ಬಳಕೆದಾರರೊಬ್ಬರ ನೆರವಿನಿಂದ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ಮತ್ತೆ App Store ಗೆ ತರುತ್ತಿದ್ದೇವೆ. ಒಂದು ತಿಂಗಳಲ್ಲಿ ಇದು ಪೂರ್ಣಗೊಳ್ಳುವ ನಿರೀಕ್ಷೆಯಿದೆ (TestFlight ಈಗಾಗಲೇ ಲಭ್ಯವಿದೆ)._

#### 1.10.0-beta.7

* quic-go ಅನ್ನು v0.47.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-beta.6

* RDP ಸ್ನಿಫರ್ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) ಗೆ PNA ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-beta.3

* SSH ಸ್ನಿಫರ್ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-beta.2

* go1.23 ಬಳಸಿ ನಿರ್ಮಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.9.4

* quic-go ಅನ್ನು v0.46.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Hysteria2 BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ಡೊಮೇನ್ ಕಾರ್ಯತಂತ್ರದ ಆಧಾರದಲ್ಲಿ HTTPS ipv4hint/ipv6hint ಫಿಲ್ಟರ್ ಮಾಡಲಾಗುತ್ತದೆ
* Android ನಲ್ಲಿ ಪ್ರಕ್ರಿಯೆ ನಿಯಮಗಳನ್ನು ಬಳಸುವಾಗ ಉಂಟಾಗುತ್ತಿದ್ದ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ವಿಳಾಸ ಫಿಲ್ಟರ್ ನಿಯಮಗಳು IP ಅಲ್ಲದ ಕ್ವೆರಿ‌ಗಳನ್ನು ಸ್ವೀಕರಿಸುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Shadowsocks AEAD ಬಹುಬಳಕೆದಾರ ಇನ್‌ಬೌಂಡ್‌ಗಳ UDP ಸರ್ವರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* V2Ray QUIC ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗಾಗಿ ಡೀಫಾಲ್ಟ್ ಮುಂದಿನ ಪ್ರೋಟೋಕಾಲ್‌ಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಪೋರ್ಟ್ ವ್ಯಾಪ್ತಿಯ ಕಾನ್ಫಿಗರೇಶನ್ ಆಯ್ಕೆಗಳ ಡೀಫಾಲ್ಟ್ ಅಂತಿಮ ಮೌಲ್ಯವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗಳನ್ನು ರೀಸೆಟ್ ಮಾಡುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* `domain_suffix` ಗಾಗಿ ನಿಯಮ ಸೆಟ್ ನಕಲಿ ಕೀಗಳನ್ನು ರಚಿಸುವುದರಿಂದ ಉಂಟಾಗುತ್ತಿದ್ದ ಪ್ಯಾನಿಕ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಸ್ನಿಫಿಂಗ್ ವೇಳೆ UDP ಸಂಪರ್ಕ ಸೋರಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ನಮ್ಮ Apple ಡೆವಲಪರ್ ಖಾತೆಯಲ್ಲಿನ ಸಮಸ್ಯೆಗಳಿಂದಾಗಿ Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳಲ್ಲಿ sing-box ಆ್ಯಪ್‌ಗಳನ್ನು ತಾತ್ಕಾಲಿಕವಾಗಿ ಡೌನ್‌ಲೋಡ್ ಅಥವಾ ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ಸಾಧ್ಯವಿಲ್ಲ. App Store ಗೆ ಮರಳಲು ನಿಮ್ಮ ಕಂಪನಿ ಅಥವಾ ಸಂಸ್ಥೆ ನೆರವು ನೀಡಲು ಸಿದ್ಧವಿದ್ದರೆ ದಯವಿಟ್ಟು [ನಮ್ಮನ್ನು ಸಂಪರ್ಕಿಸಿ](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* quic-go ಅನ್ನು v0.46.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-alpha.25

* AdGuard DNS Filter ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**

**1**:

ಹೊಸ ವೈಶಿಷ್ಟ್ಯದಿಂದ AdGuard Home ಇಲ್ಲದೆಯೇ sing-box ನಲ್ಲಿ AdGuard DNS Filter ಪಟ್ಟಿಗಳನ್ನು ಬಳಸಬಹುದು.

[AdGuard DNS Filter](/configuration/rule-set/adguard/) ನೋಡಿ.

#### 1.10.0-alpha.23

* QUIC ಸ್ನಿಫರ್‌ಗೆ Chromium ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* QUIC ಸ್ನಿಫರ್‌ಗೆ ಕ್ಲೈಂಟ್ ಪ್ರಕಾರ ಪತ್ತೆಹಚ್ಚಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

QUIC ಸ್ನಿಫರ್ ಈಗ Chromium ವಿನಂತಿಗಳಿಂದ ಸರ್ವರ್ ಹೆಸರನ್ನು ಸರಿಯಾಗಿ ಹೊರತೆಗೆಯಬಹುದು. Chromium, Safari, Firefox ಮತ್ತು quic-go (Chrome ನಂತೆ ಕಾಣುವ uquic ಸೇರಿದಂತೆ) ನಂತಹ ಸಾಮಾನ್ಯ QUIC ಕ್ಲೈಂಟ್‌ಗಳನ್ನು ಗುರುತಿಸಬಹುದು.

[ಪ್ರೋಟೋಕಾಲ್ ಸ್ನಿಫಿಂಗ್](/configuration/route/sniff/) ಮತ್ತು [ರೂಟ್ ನಿಯಮ](/configuration/route/rule/#client) ನೋಡಿ.

#### 1.10.0-alpha.22

* ನಿಯಮ ಸೆಟ್‌ಗಳ ಮೆಮೊರಿ ಬಳಕೆಯನ್ನು ಉತ್ತಮಗೊಳಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[ಮೂಲ ಫಾರ್ಮ್ಯಾಟ್](/configuration/rule-set/source-format/#version) ನೋಡಿ.

#### 1.10.0-alpha.20

* DTLS ಸ್ನಿಫರ್ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-alpha.19

* `rule-set decompile` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* `rule-set match` ಆಜ್ಞೆಗೆ IP ವಿಳಾಸ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-alpha.18

* ಹೊಸ `inline` ನಿಯಮ ಸೆಟ್ ಪ್ರಕಾರ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಸ್ಥಳೀಯ ನಿಯಮ ಸೆಟ್‌ಗೆ ಸ್ವಯಂಚಾಲಿತ ಮರುಲೋಡ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* fsnotify ಬಳಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ [ನಿಯಮ ಸೆಟ್](/configuration/rule-set/) ಪ್ರಕಾರ inline (ಇದೇ ಡೀಫಾಲ್ಟ್ ಪ್ರಕಾರವೂ ಆಗಿದೆ) ನಿಯಮ ಸೆಟ್ ಫೈಲ್ ರಚಿಸದೆಯೇ ಹೆಡ್‌ಲೆಸ್ ನಿಯಮಗಳನ್ನು ನೇರವಾಗಿ ಬರೆಯಲು ಅನುವು ಮಾಡುತ್ತದೆ.

**2**:

sing-box ಈಗ fsnotify ಅನ್ನು ಸರಿಯಾಗಿ ಬಳಸುತ್ತದೆ. ಗುರಿ ಫೈಲ್ ಅನ್ನು ಅಳಿಸಿದರೆ ಅಥವಾ ಹೆಸರು ಬದಲಿಸುವ ಮೂಲಕ ಮರುರಚಿಸಿದರೆ (ಉದಾಹರಣೆಗೆ `mv`) ಗಮನಿಸುವುದನ್ನು ನಿಲ್ಲಿಸುವುದಿಲ್ಲ.

`tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ಮತ್ತು `rule_set.path` ಸೇರಿದಂತೆ ಮರುಲೋಡ್ ಬೆಂಬಲಿಸುವ ಎಲ್ಲ ಮಾರ್ಗದ ಆಯ್ಕೆಗಳಿಗೆ ಇದು ಅನ್ವಯಿಸುತ್ತದೆ.

#### 1.10.0-alpha.17

* ಕೆಲವು ಗೊಂದಲಮಯ ಬದಲಾವಣೆಗಳು **1**
* `rule_set_ipcidr_match_source` ನಿಯಮದ ಅಂಶಗಳ ಹೆಸರುಗಳನ್ನು ಬದಲಾಯಿಸಲಾಗಿದೆ **2**
* `rule_set_ip_cidr_accept_empty` DNS ವಿಳಾಸ ಫಿಲ್ಟರ್ ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* quic-go ಅನ್ನು v0.45.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಕೆಲವು ವೈಶಿಷ್ಟ್ಯಗಳು ಕಾರ್ಯನಿರ್ವಹಿಸದಿರಬಹುದು. ಈ ಆವೃತ್ತಿಯಲ್ಲಿ ಕಂಡುಬರುವ ಸಮಸ್ಯೆಗಳನ್ನು ತಪ್ಪದೆ ವರದಿ ಮಾಡಿ.

**2**:

`rule_set_ipcidr_match_source` ರೂಟ್ ಮತ್ತು DNS ನಿಯಮದ ಅಂಶಗಳ ಹೆಸರನ್ನು `rule_set_ip_cidr_match_source` ಗೆ ಬದಲಾಯಿಸಲಾಗಿದೆ. ಹಳೆಯ ಹೆಸರನ್ನು sing-box 1.11.0 ರಲ್ಲಿ ತೆಗೆದುಹಾಕಲಾಗುತ್ತದೆ.

**3**:

[DNS ನಿಯಮ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) ನೋಡಿ.

#### 1.10.0-alpha.16

* `auto-route` ಮತ್ತು `auto-redirect` ಗೆ ಕಸ್ಟಮ್ ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ಮತ್ತು [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) ನೋಡಿ.

#### 1.10.0-alpha.13

* TUN ವಿಳಾಸ ಕ್ಷೇತ್ರಗಳನ್ನು ವಿಲೀನಗೊಳಿಸಲಾಗಿದೆ **1**
* ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನಕ್ಕೆ ರೂಟ್ ವಿಳಾಸ ಸೆಟ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**

**1**:

[ವಲಸೆ](/migration/#tun-ವಿಳಾಸ-ಕ್ಷೇತ್ರಗಳನ್ನು-ವಿಲೀನಗೊಳಿಸಲಾಗಿದೆ-tun-address-fields-are-merged) ನೋಡಿ.

**2**:

ಹೊಸ ವೈಶಿಷ್ಟ್ಯದಿಂದ ನಿರ್ದಿಷ್ಟ ನಿಯಮ ಸೆಟ್‌ಗಳಲ್ಲಿನ ಗಮ್ಯಸ್ಥಾನ IP CIDR ನಿಯಮಗಳನ್ನು ಫೈರ್‌ವಾಲ್‌ನಲ್ಲಿ ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಕಾನ್ಫಿಗರ್ ಮಾಡಬಹುದು.

ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆಗೆ ನಿರ್ದಿಷ್ಟಪಡಿಸಿದ ಅಥವಾ ನಿರ್ದಿಷ್ಟಪಡಿಸದ ಗಮ್ಯಸ್ಥಾನಗಳು sing-box ರೂಟ್‌ಗಳನ್ನು ಬೈಪಾಸ್ ಮಾಡುತ್ತವೆ (ಉದಾಹರಣೆಗೆ ರೂಟರ್‌ನಲ್ಲಿ ನೇರ ಟ್ರಾಫಿಕ್‌ಗೆ ಹಾರ್ಡ್‌ವೇರ್ ಆಫ್‌ಲೋಡಿಂಗ್ ಉಳಿಸಿಕೊಳ್ಳಬಹುದು).

[route_address_set](/configuration/inbound/tun/#route_address_set) ಮತ್ತು [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) ನೋಡಿ.

#### 1.10.0-alpha.12

* ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನ nftables ಫಾರ್ವರ್ಡ್ ಚೈನ್ ಅನ್ನು ಸರಿಯಾಗಿ ಕಾನ್ಫಿಗರ್ ಮಾಡದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.9.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-alpha.10

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.9.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-alpha.8

* go1.18 ಮತ್ತು go1.19 ಗೆ ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ **1**
* quic-go ಅನ್ನು v0.45.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Hysteria2 BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ನಿರ್ವಹಣೆಯಲ್ಲಿನ ತೊಂದರೆಗಳಿಂದಾಗಿ sing-box 1.10.0 ಅನ್ನು ಕಂಪೈಲ್ ಮಾಡಲು ಕನಿಷ್ಠ Go 1.20 ಅಗತ್ಯವಿದೆ.

### 1.9.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-alpha.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.10.0-alpha.5

* ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನವನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**

**1**:

nftables ಬೆಂಬಲ ಮತ್ತು DNS ಹೈಜಾಕಿಂಗ್ ಸೇರಿಸಲಾಗಿದೆ.

`auto_route` ಮತ್ತು `auto_redirect` ಹೊಂದಿರುವ TUN ಇನ್‌ಬೌಂಡ್‌ಗಳು ಈಗ ರೂಟರ್‌ಗಳಲ್ಲಿ **ಹಸ್ತಕ್ಷೇಪವಿಲ್ಲದೆ** ನಿರೀಕ್ಷೆಯಂತೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತವೆ.

#### 1.10.0-alpha.4

* ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* Linux ನಲ್ಲಿ auto-route ಸುಧಾರಿಸಲಾಗಿದೆ **2**

**1**:

`auto_route` ಮತ್ತು `auto_redirect` ಹೊಂದಿರುವ TUN ಇನ್‌ಬೌಂಡ್‌ಗಳು ಈಗ ರೂಟರ್‌ಗಳಲ್ಲಿ ನಿರೀಕ್ಷೆಯಂತೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತವೆ.

**2**:

`auto_route` ಮತ್ತು `strict_route` ಹೊಂದಿರುವ TUN ಇನ್‌ಬೌಂಡ್‌ಗಳು ಈಗ ರೂಟರ್‌ಗಳಲ್ಲಿ ಮತ್ತು ಸರ್ವರ್‌ಗಳಲ್ಲಿ ನಿರೀಕ್ಷೆಯಂತೆ ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತವೆ. ಆದರೆ [exclude_interface](/configuration/inbound/tun/#exclude_interface) ಬಳಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಬೇಕು.

#### 1.10.0-alpha.2

* ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನವನ್ನು TUN ಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Linux ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ.

[Tun](/configuration/inbound/tun/#auto_redirect) ನೋಡಿ.

#### 1.10.0-alpha.1

* JSON ಕಾನ್ಫಿಗರೇಶನ್‌ನಲ್ಲಿ ಕೊನೆಯ ಅಂಶದ ನಂತರ ಅಲ್ಪವಿರಾಮ ಬಳಸಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Android ಗೆ ಸರಳ ಸ್ವಯಂ ಮರುನಿರ್ದೇಶನ ಸೇರಿಸಲಾಗಿದೆ **1**
* BitTorrent ಸ್ನಿಫರ್ ಸೇರಿಸಲಾಗಿದೆ **2**

**1**:

ಇದರಿಂದ sing-box Android ಕ್ಲೈಂಟ್‌ನಲ್ಲಿ redirect ಇನ್‌ಬೌಂಡ್ ಬಳಸಬಹುದು. ಇದು su ಮೂಲಕ IPv4 TCP ಮರುನಿರ್ದೇಶನವನ್ನು ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಕಾನ್ಫಿಗರ್ ಮಾಡುತ್ತದೆ.

ಸಿಸ್ಟಂ HTTP ಪ್ರಾಕ್ಸಿಗಿಂತ redirect ಬಳಸುವುದರಿಂದ ವಿದ್ಯುತ್ ಉಳಿತಾಯವಾಗುತ್ತದೆ ಎಂದು ಭಾವಿಸುವ ಕೆಲ OCD ರೋಗಿಗಳ ಲಕ್ಷಣಗಳನ್ನು ಇದು ತಗ್ಗಿಸಬಹುದು.

[ಮರುನಿರ್ದೇಶನ](/configuration/inbound/redirect/) ನೋಡಿ.

**2**:

[ಪ್ರೋಟೋಕಾಲ್ ಸ್ನಿಫಿಂಗ್](/configuration/route/sniff/) ನೋಡಿ.

### 1.9.0

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

1.8 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* `domain_suffix` ನಡವಳಿಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* Windows ನಲ್ಲಿ `process_path` ಫಾರ್ಮ್ಯಾಟ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **2**
* ವಿಳಾಸ ಫಿಲ್ಟರ್ DNS ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* `client-subnet` DNS ಆಯ್ಕೆಗಳಿಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **4**
* ತಿರಸ್ಕರಿಸಿದ DNS ಪ್ರತಿಕ್ರಿಯೆಗಳನ್ನು ಕ್ಯಾಶ್ ಮಾಡಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **5**
* ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ HTTP ಪ್ರಾಕ್ಸಿಗೆ `bypass_domain` ಮತ್ತು `search_domain` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **6**
* DNS ನಿಯಮಗಳಲ್ಲಿ `rule_set_ipcidr_match_source` ಅಂಶ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **7**
* Windows ವಿದ್ಯುತ್ ಸ್ಥಿತಿಯ ಈವೆಂಟ್‌ಗಳನ್ನು ನಿರ್ವಹಿಸಲಾಗುತ್ತದೆ
* `dns.independent_cache` ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದರೆ fake-IP DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗೆ ಕ್ಯಾಶ್ ಅನ್ನು ಯಾವಾಗಲೂ ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಲಾಗುತ್ತದೆ
* DNS ಪ್ರತಿಕ್ರಿಯೆ ಮೊಟಕುಗೊಳಿಸುವ ವಿಧಾನವನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* Hysteria ಪ್ರೋಟೋಕಾಲ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.43.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು 20240422.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* TunnelVision ದಾಳಿಗಳ ಪರಿಣಾಮ ತಗ್ಗಿಸಲಾಗಿದೆ **8**

**1**:

[ವಲಸೆ](/migration/#domain_suffix-ವರ್ತನೆ-ನವೀಕರಣ-domain_suffix-behavior-update) ನೋಡಿ.

**2**:

[ವಲಸೆ](/migration/#windows-ನಲ್ಲಿ-process_path-ಫಾರ್ಮ್ಯಾಟ್-ನವೀಕರಣ-process_path-format-update-on-windows) ನೋಡಿ.

**3**:

ಹೊಸ DNS ವೈಶಿಷ್ಟ್ಯದಿಂದ **DNS ಸೋರಿಕೆಗಳ** ಮೂಲಕ ಚೀನಾದ ವೆಬ್‌ಸೈಟ್‌ಗಳನ್ನು ಹೆಚ್ಚು ನಿಖರವಾಗಿ ಬೈಪಾಸ್ ಮಾಡಬಹುದು. ಈ ವಿಧಾನ ಬಳಸುತ್ತಿದ್ದರೆ ಎನ್‌ಕ್ರಿಪ್ಶನ್ ಇಲ್ಲದ ಸ್ಥಳೀಯ DNS ಬಳಸಬೇಡಿ.

[ಲೆಗಸಿ ವಿಳಾಸ ಫಿಲ್ಟರ್ ಕ್ಷೇತ್ರಗಳು](/configuration/dns/rule#ಲೆಗಸಿ-ವಿಳಾಸ-ಫಿಲ್ಟರ್-ಕ್ಷೇತ್ರಗಳು-legacy-address-filter-fields) ನೋಡಿ.

[ಕ್ಲೈಂಟ್ ಉದಾಹರಣೆ](/manual/proxy/client#ಚೀನೀ-ಬಳಕೆದಾರರಿಗಾಗಿ-ಟ್ರಾಫಿಕ್-ಬೈಪಾಸ್-ಬಳಕೆ-traffic-bypass-usage-for-chinese-users) ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ.

**4**:

[DNS](/configuration/dns), [DNS ಸರ್ವರ್](/configuration/dns/server) ಮತ್ತು [DNS ನಿಯಮಗಳು](/configuration/dns/rule) ನೋಡಿ.

ಈ ವೈಶಿಷ್ಟ್ಯದಿಂದ `alpha.1` ರಲ್ಲಿ ತಿಳಿಸಿದ ಸಂದರ್ಭದಲ್ಲೂ ಇನ್ನು ಮುಂದೆ DNS ವಿನಂತಿಗಳು ಸೋರಿಕೆಯಾಗುವುದಿಲ್ಲ. ಹೀಗಾಗಿ [ಕ್ಲೈಂಟ್ ಉದಾಹರಣೆ](/manual/proxy/client#ಚೀನೀ-ಬಳಕೆದಾರರಿಗಾಗಿ-ಟ್ರಾಫಿಕ್-ಬೈಪಾಸ್-ಬಳಕೆ-traffic-bypass-usage-for-chinese-users) ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ.

**5**:

ಹೊಸ ವೈಶಿಷ್ಟ್ಯದಿಂದ [ಲೆಗಸಿ ವಿಳಾಸ ಫಿಲ್ಟರ್ ಕ್ಷೇತ್ರಗಳು](/configuration/dns/rule/#ಲೆಗಸಿ-ವಿಳಾಸ-ಫಿಲ್ಟರ್-ಕ್ಷೇತ್ರಗಳು-legacy-address-filter-fields) ಪರಿಶೀಲನೆಯ ಫಲಿತಾಂಶಗಳನ್ನು ಅವಧಿ ಮುಗಿಯುವವರೆಗೆ ಕ್ಯಾಶ್ ಮಾಡಬಹುದು.

**6**:

[TUN](/configuration/inbound/tun) ಇನ್‌ಬೌಂಡ್ ನೋಡಿ.

**7**:

[DNS ನಿಯಮ](/configuration/dns/rule/) ನೋಡಿ.

**8**:

[TunnelVision](/manual/misc/tunnelvision) ನೋಡಿ.

#### 1.9.0-rc.22

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-rc.20

* Linux auto-route ನಲ್ಲಿ `*_route_address` ಗೆ ಆದ್ಯತೆ ನೀಡಲಾಗಿದೆ
* Darwin auto-route ನಲ್ಲಿ `*_route_address` ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.8.14

* Hysteria2 ಪ್ಯಾನಿಕ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-rc.18

* EDNS0 ಕ್ಲೈಂಟ್ ಸಬ್‌ನೆಟ್ ಆಯ್ಕೆಗಳಿಗೆ ಕಸ್ಟಮ್ ಪೂರ್ವಪ್ರತ್ಯಯದ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Hysteria2 ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* `store_rdrc` ಹಾನಿಗೊಳ್ಳುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.43.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-rc.16

* TunnelVision ದಾಳಿಗಳ ಪರಿಣಾಮ ತಗ್ಗಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[TunnelVision](/manual/misc/tunnelvision) ನೋಡಿ.

#### 1.9.0-rc.15

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.13

* fake-IP ಮ್ಯಾಪಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-rc.14

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-rc.13

* Hysteria ಪ್ರೋಟೋಕಾಲ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.43.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು 20240422.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.12

* ಈಗ ಅಧಿಕೃತ APT ಮತ್ತು DNF ರೆಪೊಸಿಟರಿಗಳು ಲಭ್ಯವಿವೆ **1**
* QUIC ಪ್ರೋಟೋಕಾಲ್‌ಗಳಿಗೆ ಪ್ಯಾಕೆಟ್ MTU ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಸ್ಥಿರ ಮತ್ತು ಬೀಟಾ ಆವೃತ್ತಿಗಳು ಸೇರಿವೆ. <https://sing-box.sagernet.org/installation/package-manager/> ನೋಡಿ

#### 1.9.0-rc.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.10

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-beta.17

* `quic-go` ಅನ್ನು v0.42.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-beta.16

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_Apple ನಮ್ಮ TestFlight ವಿತರಣೆಯನ್ನು ತಾತ್ಕಾಲಿಕವಾಗಿ ನಿರ್ಬಂಧಿಸಿದೆ (ಬಹುಶಃ ತುಂಬಾ ಬೀಟಾ ಆವೃತ್ತಿಗಳಿದ್ದುದರಿಂದ). ಸದ್ಯ ನೀವು ಪರೀಕ್ಷೆಗೆ ಸೇರಲು, sing-box ಬೀಟಾ ಆ್ಯಪ್ ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡಲು ಅಥವಾ ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ಸಾಧ್ಯವಿಲ್ಲ. ದಯವಿಟ್ಟು ಪ್ರಕ್ರಿಯೆ ಪೂರ್ಣಗೊಳ್ಳುವವರೆಗೆ ತಾಳ್ಮೆಯಿಂದ ಕಾಯಿರಿ._

#### 1.9.0-beta.14

* gVisor ಅನ್ನು 20240212.0-65-g71212d503 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.9

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.8

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-beta.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-beta.6

* ವಿಳಾಸ ಫಿಲ್ಟರ್ DNS ನಿಯಮ ಅಂಶಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* DNS ಔಟ್‌ಬೌಂಡ್ ತಪ್ಪಾದ ಡೇಟಾ ಹಿಂದಿರುಗಿಸುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಕೆಲವು ಸಂದರ್ಭಗಳಲ್ಲಿ ವಿಳಾಸ ಫಿಲ್ಟರ್ DNS ನಿಯಮವನ್ನು ತಪ್ಪಾಗಿ ತಿರಸ್ಕರಿಸುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ. ಫಲಿತಾಂಶ ಉಳಿಸಲು `store_rdrc` ಸಕ್ರಿಯಗೊಳಿಸಿದ್ದರೆ ಕ್ಯಾಶ್ ಫೈಲ್ ತೆರವುಗೊಳಿಸಲು ಪರಿಗಣಿಸಿ.

#### 1.8.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.15

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.14

* DNS ಪ್ರತಿಕ್ರಿಯೆ ಮೊಟಕುಗೊಳಿಸುವ ವಿಧಾನವನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.13

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.12

* Windows ವಿದ್ಯುತ್ ಸ್ಥಿತಿಯ ಈವೆಂಟ್‌ಗಳನ್ನು ನಿರ್ವಹಿಸಲಾಗುತ್ತದೆ
* `dns.independent_cache` ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದರೆ fake-IP DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗೆ ಕ್ಯಾಶ್ ಅನ್ನು ಯಾವಾಗಲೂ ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಲಾಗುತ್ತದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.11

* DNS ನಿಯಮಗಳಲ್ಲಿ `rule_set_ipcidr_match_source` ಅಂಶ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[DNS ನಿಯಮ](/configuration/dns/rule/) ನೋಡಿ.

#### 1.9.0-alpha.10

* ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ HTTP ಪ್ರಾಕ್ಸಿಗೆ `bypass_domain` ಮತ್ತು `search_domain` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[TUN](/configuration/inbound/tun) ಇನ್‌ಬೌಂಡ್ ನೋಡಿ.

#### 1.9.0-alpha.8

* ತಿರಸ್ಕರಿಸಿದ DNS ಪ್ರತಿಕ್ರಿಯೆಗಳನ್ನು ಕ್ಯಾಶ್ ಮಾಡಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹೊಸ ವೈಶಿಷ್ಟ್ಯದಿಂದ [ಲೆಗಸಿ ವಿಳಾಸ ಫಿಲ್ಟರ್ ಕ್ಷೇತ್ರಗಳು](/configuration/dns/rule/#ಲೆಗಸಿ-ವಿಳಾಸ-ಫಿಲ್ಟರ್-ಕ್ಷೇತ್ರಗಳು-legacy-address-filter-fields) ಪರಿಶೀಲನೆಯ ಫಲಿತಾಂಶಗಳನ್ನು ಅವಧಿ ಮುಗಿಯುವವರೆಗೆ ಕ್ಯಾಶ್ ಮಾಡಬಹುದು.

#### 1.9.0-alpha.7

* gVisor ಅನ್ನು 20240206.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.3

* `quic-go` ಅನ್ನು v0.41.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.9.0-alpha.2

* `client-subnet` DNS ಆಯ್ಕೆಗಳಿಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[DNS](/configuration/dns), [DNS ಸರ್ವರ್](/configuration/dns/server) ಮತ್ತು [DNS ನಿಯಮಗಳು](/configuration/dns/rule) ನೋಡಿ.

ಈ ವೈಶಿಷ್ಟ್ಯದಿಂದ `alpha.1` ರಲ್ಲಿ ತಿಳಿಸಿದ ಸಂದರ್ಭದಲ್ಲೂ ಇನ್ನು ಮುಂದೆ DNS ವಿನಂತಿಗಳು ಸೋರಿಕೆಯಾಗುವುದಿಲ್ಲ. ಹೀಗಾಗಿ [ಕ್ಲೈಂಟ್ ಉದಾಹರಣೆ](/manual/proxy/client#ಚೀನೀ-ಬಳಕೆದಾರರಿಗಾಗಿ-ಟ್ರಾಫಿಕ್-ಬೈಪಾಸ್-ಬಳಕೆ-traffic-bypass-usage-for-chinese-users) ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ.

#### 1.9.0-alpha.1

* `domain_suffix` ನಡವಳಿಕೆಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* Windows ನಲ್ಲಿ `process_path` ಫಾರ್ಮ್ಯಾಟ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **2**
* ವಿಳಾಸ ಫಿಲ್ಟರ್ DNS ನಿಯಮ ಅಂಶಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**

**1**:

[ವಲಸೆ](/migration/#domain_suffix-ವರ್ತನೆ-ನವೀಕರಣ-domain_suffix-behavior-update) ನೋಡಿ.

**2**:

[ವಲಸೆ](/migration/#windows-ನಲ್ಲಿ-process_path-ಫಾರ್ಮ್ಯಾಟ್-ನವೀಕರಣ-process_path-format-update-on-windows) ನೋಡಿ.

**3**:

ಹೊಸ DNS ವೈಶಿಷ್ಟ್ಯದಿಂದ **DNS ಸೋರಿಕೆಗಳ** ಮೂಲಕ ಚೀನಾದ ವೆಬ್‌ಸೈಟ್‌ಗಳನ್ನು ಹೆಚ್ಚು ನಿಖರವಾಗಿ ಬೈಪಾಸ್ ಮಾಡಬಹುದು. ಈ ವಿಧಾನ ಬಳಸುತ್ತಿದ್ದರೆ ಎನ್‌ಕ್ರಿಪ್ಶನ್ ಇಲ್ಲದ ಸ್ಥಳೀಯ DNS ಬಳಸಬೇಡಿ.

[ಲೆಗಸಿ ವಿಳಾಸ ಫಿಲ್ಟರ್ ಕ್ಷೇತ್ರಗಳು](/configuration/dns/rule#ಲೆಗಸಿ-ವಿಳಾಸ-ಫಿಲ್ಟರ್-ಕ್ಷೇತ್ರಗಳು-legacy-address-filter-fields) ನೋಡಿ.

[ಕ್ಲೈಂಟ್ ಉದಾಹರಣೆ](/manual/proxy/client#ಚೀನೀ-ಬಳಕೆದಾರರಿಗಾಗಿ-ಟ್ರಾಫಿಕ್-ಬೈಪಾಸ್-ಬಳಕೆ-traffic-bypass-usage-for-chinese-users) ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ.

#### 1.8.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.8.0

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

1.7 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* ಕ್ಯಾಶ್ ಫೈಲ್ ಅನ್ನು Clash API ಯಿಂದ ಪ್ರತ್ಯೇಕ ಆಯ್ಕೆಗಳಿಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ **1**
* [ನಿಯಮ ಸೆಟ್](/configuration/rule-set/) ಪರಿಚಯಿಸಲಾಗಿದೆ **2**
* `sing-box geoip`, `sing-box geosite` ಮತ್ತು `sing-box rule-set` ಆಜ್ಞೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* ತಾರ್ಕಿಕ ನಿಯಮಗಳೊಳಗೆ ಇತರ ತಾರ್ಕಿಕ ನಿಯಮಗಳಿಗೆ ಅವಕಾಶ ನೀಡಲಾಗಿದೆ **4**
* `source_ip_is_private` ಮತ್ತು `ip_is_private` ಈಗ ಸ್ವತಂತ್ರ ನಿಯಮಗಳು **5**
* JSON ಡಿಕೋಡ್ ದೋಷ ಸಂದೇಶಕ್ಕೆ ಸಂದರ್ಭ ಸೇರಿಸಲಾಗಿದೆ **6**
* ಆಂತರಿಕ fake-IP ಕ್ವೆರಿ‌ಗಳನ್ನು ತಿರಸ್ಕರಿಸಲಾಗುತ್ತದೆ **7**
* TUN ಮತ್ತು WireGuard ಸಿಸ್ಟಂ ಇಂಟರ್‌ಫೇಸ್‌ಗೆ GSO ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **8**
* URLTest ಔಟ್‌ಬೌಂಡ್‌ಗೆ `idle_timeout` ಸೇರಿಸಲಾಗಿದೆ **9**
* ಸರಳ ಲೂಪ್‌ಬ್ಯಾಕ್ ಪತ್ತೆ ಸೇರಿಸಲಾಗಿದೆ
* ನಿಷ್ಕ್ರಿಯ ಸಂಪರ್ಕಗಳ ಮೆಮೊರಿ ಬಳಕೆಯನ್ನು ಉತ್ತಮಗೊಳಿಸಲಾಗಿದೆ
* uTLS ಅನ್ನು 1.5.4 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **10**
* ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **11**

**1**:

[ಕ್ಯಾಶ್ ಫೈಲ್](/configuration/experimental/cache-file/) ಮತ್ತು [ವಲಸೆ](/migration/#clash-api-ನಿಂದ-ಕ್ಯಾಶ್-ಫೈಲ್-ಅನ್ನು-ಸ್ವತಂತ್ರ-ಆಯ್ಕೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-cache-file-from-clash-api-to-independent-options) ನೋಡಿ.

**2**:

ನಿಯಮ ಸೆಟ್ ಎಂಬುದು ನಿಯಮಗಳ ಸ್ವತಂತ್ರ ಸಂಗ್ರಹ. ಕಾರ್ಯಕ್ಷಮತೆ ಸುಧಾರಿಸಲು ಇದನ್ನು ಬೈನರಿಗೆ ಕಂಪೈಲ್ ಮಾಡಬಹುದು. ಲೆಗಸಿ GeoIP ಮತ್ತು Geosite ಸಂಪನ್ಮೂಲಗಳಿಗೆ ಹೋಲಿಸಿದರೆ ಇದು ಹೆಚ್ಚು ಬಗೆಯ ನಿಯಮಗಳನ್ನು ಒಳಗೊಳ್ಳಬಲ್ಲದು, ವೇಗವಾಗಿ ಲೋಡ್ ಆಗುತ್ತದೆ, ಕಡಿಮೆ ಮೆಮೊರಿ ಬಳಸುತ್ತದೆ ಮತ್ತು ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಅಪ್‌ಡೇಟ್ ಆಗುತ್ತದೆ.

[ರೂಟ್#rule_set](/configuration/route/#rule_set), [ರೂಟ್ ನಿಯಮ](/configuration/route/rule/), [DNS ನಿಯಮ](/configuration/dns/rule/), [ನಿಯಮ ಸೆಟ್](/configuration/rule-set/), [ಮೂಲ ಫಾರ್ಮ್ಯಾಟ್](/configuration/rule-set/source-format/) ಮತ್ತು [ಹೆಡ್‌ಲೆಸ್ ನಿಯಮ](/configuration/rule-set/headless-rule/) ನೋಡಿ.

GEO ಸಂಪನ್ಮೂಲಗಳ ವಲಸೆಗಾಗಿ [GeoIP ಅನ್ನು ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#geoip-ಅನ್ನು-ನಿಯಮ-ಸೆಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-geoip-to-rule-sets) ಮತ್ತು [Geosite ಅನ್ನು ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#geosite-ಅನ್ನು-ನಿಯಮ-ಸೆಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-geosite-to-rule-sets) ನೋಡಿ.

**3**:

ಹೊಸ ಆಜ್ಞೆಗಳು GeoIP, Geosite ಮತ್ತು ನಿಯಮ ಸೆಟ್ ಸಂಪನ್ಮೂಲಗಳನ್ನು ನಿರ್ವಹಿಸುತ್ತವೆ ಮತ್ತು GEO ಸಂಪನ್ಮೂಲಗಳನ್ನು ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ವರ್ಗಾಯಿಸಲು ನೆರವಾಗುತ್ತವೆ.

**4**:

ರೂಟ್ ನಿಯಮಗಳು, DNS ನಿಯಮಗಳು ಮತ್ತು ಹೊಸ ಹೆಡ್‌ಲೆಸ್ ನಿಯಮದಲ್ಲಿನ ತಾರ್ಕಿಕ ನಿಯಮಗಳೊಳಗೆ ಈಗ ಇತರ ತಾರ್ಕಿಕ ನಿಯಮಗಳನ್ನು ಸೇರಿಸಬಹುದು.

**5**:

GeoIP ಯಲ್ಲಿ `private` ಎಂಬ ದೇಶ ಎಂದೂ ಇರಲಿಲ್ಲ. ಅದನ್ನು V2Ray ಒಳಗೇ ಅಳವಡಿಸಲಾಗಿತ್ತು. GeoIP ಅಸಮ್ಮತಗೊಂಡಿದ್ದರಿಂದ ಈ ನಿಯಮವನ್ನು ಸ್ವತಂತ್ರಗೊಳಿಸಿದ್ದೇವೆ. [ವಲಸೆ](/migration/#geoip-ಅನ್ನು-ನಿಯಮ-ಸೆಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-geoip-to-rule-sets) ನೋಡಿ.

**6**:

JSON ಪಾರ್ಸಿಂಗ್ ದೋಷಗಳು ಈಗ ಪ್ರಸ್ತುತ ಕೀ ಮಾರ್ಗವನ್ನೂ ಒಳಗೊಂಡಿರುತ್ತವೆ. Go 1.21+ ಬಳಸಿ ಕಂಪೈಲ್ ಮಾಡಿದಾಗ ಮಾತ್ರ ಇದು ಅನ್ವಯಿಸುತ್ತದೆ.

**7**:

ಎಲ್ಲ ಆಂತರಿಕ DNS ಕ್ವೆರಿ‌ಗಳು ಈಗ `server` ಪ್ರಕಾರ `fakeip` ಆಗಿರುವ DNS ನಿಯಮಗಳನ್ನು ಬಿಟ್ಟುಬಿಡುತ್ತವೆ. ಡೀಫಾಲ್ಟ್ DNS ಸರ್ವರ್ ಇನ್ನು ಮುಂದೆ `fakeip` ಆಗಿರುವಂತಿಲ್ಲ.

ತಪ್ಪಾದ ಬಳಕೆ ತಡೆಯುವುದು ಈ ಬದಲಾವಣೆಯ ಉದ್ದೇಶ. ಸಾಮಾನ್ಯವಾಗಿ ಯಾವುದೇ ಕ್ರಮ ಅಗತ್ಯವಿಲ್ಲ.

**8**:

[TUN](/configuration/inbound/tun/) ಇನ್‌ಬೌಂಡ್ ಮತ್ತು [WireGuard](/configuration/outbound/wireguard/) ಔಟ್‌ಬೌಂಡ್ ನೋಡಿ.

**9**:

URLTest ನಿರ್ದಿಷ್ಟ ಅವಧಿಯವರೆಗೆ ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದರೆ ನಿಗದಿತ ವಿಳಂಬ ಪರೀಕ್ಷೆಯನ್ನು ವಿರಾಮಗೊಳಿಸಲಾಗುತ್ತದೆ.

**10**:

ಕೆಲವು ಹೊಸ [ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳನ್ನು](/configuration/shared/tls#utls) ಸೇರಿಸಲಾಗಿದೆ. ಈ ಬಿಡುಗಡೆಯಿಂದ uTLS ಗೆ ಕನಿಷ್ಠ Go 1.20 ಅಗತ್ಯ.

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ಮತ್ತು `wireguard-go` ಅನ್ನು ಇತ್ತೀಚಿನ ಆವೃತ್ತಿಗೆ, `quic-go` ಅನ್ನು `0.40.1` ಗೆ ಮತ್ತು `gvisor` ಅನ್ನು `20231204.0` ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.8.0-rc.11

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.8

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-rc.10

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.7

* V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ನಲ್ಲಿನ `path` ಪರಿಶೀಲನೆಯ ನಡವಳಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್](/configuration/shared/v2ray-transport/) ನೋಡಿ.

#### 1.8.0-rc.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-rc.3

* V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ನಲ್ಲಿನ `path` ಪರಿಶೀಲನೆಯ ನಡವಳಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್](/configuration/shared/v2ray-transport/) ನೋಡಿ.

#### 1.7.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-rc.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-beta.9

* ಸರಳ ಲೂಪ್‌ಬ್ಯಾಕ್ ಪತ್ತೆ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-alpha.17

* TUN ಮತ್ತು WireGuard ಸಿಸ್ಟಂ ಇಂಟರ್‌ಫೇಸ್‌ಗೆ GSO ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* uTLS ಅನ್ನು 1.5.4 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **2**
* ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **3**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[TUN](/configuration/inbound/tun/) ಇನ್‌ಬೌಂಡ್ ಮತ್ತು [WireGuard](/configuration/outbound/wireguard/) ಔಟ್‌ಬೌಂಡ್ ನೋಡಿ.

**2**:

ಕೆಲವು ಹೊಸ [ಫಿಂಗರ್‌ಪ್ರಿಂಟ್‌ಗಳನ್ನು](/configuration/shared/tls#utls) ಸೇರಿಸಲಾಗಿದೆ. ಈ ಬಿಡುಗಡೆಯಿಂದ uTLS ಗೆ ಕನಿಷ್ಠ Go 1.20 ಅಗತ್ಯ.

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ಮತ್ತು `wireguard-go` ಅನ್ನು ಇತ್ತೀಚಿನ ಆವೃತ್ತಿಗೆ ಮತ್ತು `gvisor` ಅನ್ನು `20231204.0` ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

ಇದರಿಂದ ಕೆಲವು ಕೆಲಸಗಳು ನಿಲ್ಲಬಹುದು. ಶುಭವಾಗಲಿ!

#### 1.7.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

_ದೀರ್ಘ ಕಾಲ ಕಾಯಬೇಕಾಗಿರುವುದರಿಂದ ಈ ಆವೃತ್ತಿಗೆ Apple App Store ಅನುಮೋದನೆಗಾಗಿ ಇನ್ನು ಕಾಯುತ್ತಿಲ್ಲ. ಆದ್ದರಿಂದ Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳ ಅಪ್‌ಡೇಟ್‌ಗಳಿಗೆ ವಿಳಂಬವಾಗಲಿದೆ._

#### 1.8.0-alpha.16

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-alpha.15

* ಕೆಲವು ಗೊಂದಲಮಯ ಬದಲಾವಣೆಗಳು **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ನಿಷ್ಕ್ರಿಯ ಸಂಪರ್ಕಗಳ ಮೆಮೊರಿ ಬಳಕೆಯನ್ನು ಉತ್ತಮಗೊಳಿಸಲು ಇದನ್ನು ರೂಪಿಸಲಾಗಿದೆ. ಈ ಕೆಳಗಿನ ಪ್ರೋಟೋಕಾಲ್‌ಗಳಿಗೆ ಅನ್ವಯಿಸಬಹುದು:

| ಪ್ರೋಟೋಕಾಲ್ | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP ಪ್ರಾಕ್ಸಿ ಸರ್ವರ್ | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ | ✗ | ✓ |
| ಸರಳ TLS (ಹೆಚ್ಚುವರಿ ಉಪಪ್ರೋಟೋಕಾಲ್‌ಗಳಿಲ್ಲದ Trojan/VLESS) | ✓ | /                |
| ಇತರ ಪ್ರೋಟೋಕಾಲ್‌ಗಳು | ✗ | ✗ |

ಅದೇ ಸಮಯದಲ್ಲಿ ಈಗಿರುವ ಎಲ್ಲವೂ ಕೆಲಸ ಮಾಡುವುದನ್ನು ನಿಲ್ಲಿಸಬಹುದು. ದಯವಿಟ್ಟು ಈ ಆವೃತ್ತಿಯಲ್ಲಿ ಕಂಡುಬರುವ ಸಮಸ್ಯೆಗಳನ್ನು ತಪ್ಪದೆ ವರದಿ ಮಾಡಿ.

#### 1.8.0-alpha.13

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-alpha.10

* URLTest ಔಟ್‌ಬೌಂಡ್‌ಗೆ `idle_timeout` ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

URLTest ನಿರ್ದಿಷ್ಟ ಅವಧಿಯವರೆಗೆ ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದರೆ ನಿಗದಿತ ವಿಳಂಬ ಪರೀಕ್ಷೆಯನ್ನು ವಿರಾಮಗೊಳಿಸಲಾಗುತ್ತದೆ.

#### 1.7.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-alpha.8

* JSON ಡಿಕೋಡ್ ದೋಷ ಸಂದೇಶಕ್ಕೆ ಸಂದರ್ಭ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಆಂತರಿಕ fake-IP ಕ್ವೆರಿ‌ಗಳನ್ನು ತಿರಸ್ಕರಿಸಲಾಗುತ್ತದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

JSON ಪಾರ್ಸಿಂಗ್ ದೋಷಗಳು ಈಗ ಪ್ರಸ್ತುತ ಕೀ ಮಾರ್ಗವನ್ನೂ ಒಳಗೊಂಡಿರುತ್ತವೆ. Go 1.21+ ಬಳಸಿ ಕಂಪೈಲ್ ಮಾಡಿದಾಗ ಮಾತ್ರ ಇದು ಅನ್ವಯಿಸುತ್ತದೆ.

**2**:

ಎಲ್ಲ ಆಂತರಿಕ DNS ಕ್ವೆರಿ‌ಗಳು ಈಗ `server` ಪ್ರಕಾರ `fakeip` ಆಗಿರುವ DNS ನಿಯಮಗಳನ್ನು ಬಿಟ್ಟುಬಿಡುತ್ತವೆ. ಡೀಫಾಲ್ಟ್ DNS ಸರ್ವರ್ ಇನ್ನು ಮುಂದೆ `fakeip` ಆಗಿರುವಂತಿಲ್ಲ.

ತಪ್ಪಾದ ಬಳಕೆ ತಡೆಯುವುದು ಈ ಬದಲಾವಣೆಯ ಉದ್ದೇಶ. ಸಾಮಾನ್ಯವಾಗಿ ಯಾವುದೇ ಕ್ರಮ ಅಗತ್ಯವಿಲ್ಲ.

#### 1.8.0-alpha.7

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.8.0-alpha.6

* ನಿಯಮ ಸೆಟ್ ಹೊಂದಾಣಿಕೆ ತರ್ಕವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`rule_set` ನಿಯಮದ ಅಂಶದಲ್ಲಿನ ನಿಯಮಗಳು ಸಂಪೂರ್ಣವಾಗಿ AND ತರ್ಕವನ್ನು ಅನುಸರಿಸುವ ಬದಲು ನಿಯಮ ಸೆಟ್‌ಗಳನ್ನು ಬಳಸುವ ನಿಯಮದಲ್ಲಿ ವಿಲೀನಗೊಂಡಿವೆ ಎಂದು ಈಗ ತಾರ್ಕಿಕವಾಗಿ ಪರಿಗಣಿಸಬಹುದು.

#### 1.8.0-alpha.5

* ನಿಯಮ ಸೆಟ್‌ಗಳ ಸಮಾನಾಂತರ ಆರಂಭ
* `source_ip_is_private` ಮತ್ತು `ip_is_private` ಈಗ ಸ್ವತಂತ್ರ ನಿಯಮಗಳು **1**

**1**:

GeoIP ಯಲ್ಲಿ `private` ಎಂಬ ದೇಶ ಎಂದೂ ಇರಲಿಲ್ಲ. ಅದನ್ನು V2Ray ಒಳಗೇ ಅಳವಡಿಸಲಾಗಿತ್ತು. GeoIP ಅಸಮ್ಮತಗೊಂಡಿದ್ದರಿಂದ ಈ ನಿಯಮವನ್ನು ಸ್ವತಂತ್ರಗೊಳಿಸಿದ್ದೇವೆ. [ವಲಸೆ](/migration/#geoip-ಅನ್ನು-ನಿಯಮ-ಸೆಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-geoip-to-rule-sets) ನೋಡಿ.

#### 1.8.0-alpha.1

* ಕ್ಯಾಶ್ ಫೈಲ್ ಅನ್ನು Clash API ಯಿಂದ ಪ್ರತ್ಯೇಕ ಆಯ್ಕೆಗಳಿಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ **1**
* [ನಿಯಮ ಸೆಟ್](/configuration/rule-set/) ಪರಿಚಯಿಸಲಾಗಿದೆ **2**
* `sing-box geoip`, `sing-box geosite` ಮತ್ತು `sing-box rule-set` ಆಜ್ಞೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **3**
* ತಾರ್ಕಿಕ ನಿಯಮಗಳೊಳಗೆ ಇತರ ತಾರ್ಕಿಕ ನಿಯಮಗಳಿಗೆ ಅವಕಾಶ ನೀಡಲಾಗಿದೆ **4**

**1**:

[ಕ್ಯಾಶ್ ಫೈಲ್](/configuration/experimental/cache-file/) ಮತ್ತು [ವಲಸೆ](/migration/#clash-api-ನಿಂದ-ಕ್ಯಾಶ್-ಫೈಲ್-ಅನ್ನು-ಸ್ವತಂತ್ರ-ಆಯ್ಕೆಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-cache-file-from-clash-api-to-independent-options) ನೋಡಿ.

**2**:

ನಿಯಮ ಸೆಟ್ ಎಂಬುದು ನಿಯಮಗಳ ಸ್ವತಂತ್ರ ಸಂಗ್ರಹ. ಕಾರ್ಯಕ್ಷಮತೆ ಸುಧಾರಿಸಲು ಇದನ್ನು ಬೈನರಿಗೆ ಕಂಪೈಲ್ ಮಾಡಬಹುದು. ಲೆಗಸಿ GeoIP ಮತ್ತು Geosite ಸಂಪನ್ಮೂಲಗಳಿಗೆ ಹೋಲಿಸಿದರೆ ಇದು ಹೆಚ್ಚು ಬಗೆಯ ನಿಯಮಗಳನ್ನು ಒಳಗೊಳ್ಳಬಲ್ಲದು, ವೇಗವಾಗಿ ಲೋಡ್ ಆಗುತ್ತದೆ, ಕಡಿಮೆ ಮೆಮೊರಿ ಬಳಸುತ್ತದೆ ಮತ್ತು ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಅಪ್‌ಡೇಟ್ ಆಗುತ್ತದೆ.

[ರೂಟ್#rule_set](/configuration/route/#rule_set), [ರೂಟ್ ನಿಯಮ](/configuration/route/rule/), [DNS ನಿಯಮ](/configuration/dns/rule/), [ನಿಯಮ ಸೆಟ್](/configuration/rule-set/), [ಮೂಲ ಫಾರ್ಮ್ಯಾಟ್](/configuration/rule-set/source-format/) ಮತ್ತು [ಹೆಡ್‌ಲೆಸ್ ನಿಯಮ](/configuration/rule-set/headless-rule/) ನೋಡಿ.

GEO ಸಂಪನ್ಮೂಲಗಳ ವಲಸೆಗಾಗಿ [GeoIP ಅನ್ನು ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#geoip-ಅನ್ನು-ನಿಯಮ-ಸೆಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-geoip-to-rule-sets) ಮತ್ತು [Geosite ಅನ್ನು ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ವರ್ಗಾಯಿಸುವುದು](/migration/#geosite-ಅನ್ನು-ನಿಯಮ-ಸೆಟ್ಗಳಿಗೆ-ವಲಸೆ-ಮಾಡಿ-migrate-geosite-to-rule-sets) ನೋಡಿ.

**3**:

ಹೊಸ ಆಜ್ಞೆಗಳು GeoIP, Geosite ಮತ್ತು ನಿಯಮ ಸೆಟ್ ಸಂಪನ್ಮೂಲಗಳನ್ನು ನಿರ್ವಹಿಸುತ್ತವೆ ಮತ್ತು GEO ಸಂಪನ್ಮೂಲಗಳನ್ನು ನಿಯಮ ಸೆಟ್‌ಗಳಿಗೆ ವರ್ಗಾಯಿಸಲು ನೆರವಾಗುತ್ತವೆ.

**4**:

ರೂಟ್ ನಿಯಮಗಳು, DNS ನಿಯಮಗಳು ಮತ್ತು ಹೊಸ ಹೆಡ್‌ಲೆಸ್ ನಿಯಮದಲ್ಲಿನ ತಾರ್ಕಿಕ ನಿಯಮಗಳೊಳಗೆ ಈಗ ಇತರ ತಾರ್ಕಿಕ ನಿಯಮಗಳನ್ನು ಸೇರಿಸಬಹುದು.

### 1.7.0

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

1.6 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* TUN ಇನ್‌ಬೌಂಡ್‌ಗೆ [ರೂಟ್ ಹೊರಗಿಡುವ ಬೆಂಬಲ](/configuration/inbound/tun/) ಸೇರಿಸಲಾಗಿದೆ
* `udp_disable_domain_unmapping` [ಇನ್‌ಬೌಂಡ್ ಲಿಸನ್ ಆಯ್ಕೆ](/configuration/shared/listen/) ಸೇರಿಸಲಾಗಿದೆ **1**
* [HTTPUpgrade V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್](/configuration/shared/v2ray-transport/#httpupgrade) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಮತ್ತು UoT ಸರ್ವರ್ ಅನ್ನು ಇನ್‌ಬೌಂಡ್‌ಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ **3**
* ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್‌ಗೆ TCP Brutal ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **4**
* `wifi_ssid` ಮತ್ತು `wifi_bssid` ರೂಟ್ ಮತ್ತು DNS ನಿಯಮಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **5**
* quic-go ಅನ್ನು v0.40.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು 20231113.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

**1**:

ಇದನ್ನು ಸಕ್ರಿಯಗೊಳಿಸಿದರೆ ಡೊಮೇನ್‌ಗೆ ಕಳುಹಿಸಿದ UDP ಪ್ರಾಕ್ಸಿ ವಿನಂತಿಗಳಿಗೆ ಪ್ರತಿಕ್ರಿಯೆಯಲ್ಲಿ ಮ್ಯಾಪ್ ಮಾಡಿದ ಡೊಮೇನ್ ಬದಲು ಮೂಲ ಪ್ಯಾಕೆಟ್ ವಿಳಾಸ ಕಳುಹಿಸಲಾಗುತ್ತದೆ.

ಡೊಮೇನ್ ವಿಳಾಸಗಳಿರುವ UDP ಪ್ಯಾಕೆಟ್‌ಗಳನ್ನು ಸ್ವೀಕರಿಸಲು ಬೆಂಬಲ ನೀಡದ Surge ನಂತಹ ಕ್ಲೈಂಟ್‌ಗಳ ಹೊಂದಾಣಿಕೆಗೆ ಈ ಆಯ್ಕೆಯನ್ನು ಬಳಸಲಾಗುತ್ತದೆ.

**2**:

V2Ray 5.10.0 ರಲ್ಲಿ ಪರಿಚಯಿಸಲಾಗಿದೆ.

ಹೊಸ HTTPUpgrade ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ WebSocket ಗಿಂತ ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆ ನೀಡುತ್ತದೆ ಮತ್ತು CDN ದುರ್ಬಳಕೆಗೆ ಹೆಚ್ಚು ಸೂಕ್ತವಾಗಿದೆ.

**3**:

1.7.0 ರಿಂದ ಮಲ್ಟಿಪ್ಲೆಕ್ಸಿಂಗ್ ಬೆಂಬಲ ಇನ್ನು ಮುಂದೆ ಡೀಫಾಲ್ಟ್ ಆಗಿ ಸಕ್ರಿಯವಾಗಿರುವುದಿಲ್ಲ. ಇನ್‌ಬೌಂಡ್ ಆಯ್ಕೆಗಳಲ್ಲಿ ಅದನ್ನು ಸ್ಪಷ್ಟವಾಗಿ ಸಕ್ರಿಯಗೊಳಿಸಬೇಕು.

**4**

TCP ಯಲ್ಲಿ Hysteria Brutal ದಟ್ಟಣೆ ನಿಯಂತ್ರಣ ಅಲ್ಗಾರಿದಮ್. Linux ಸರ್ವರ್‌ನಲ್ಲಿ ಕರ್ನಲ್ ಮಾಡ್ಯೂಲ್ ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡಬೇಕು. ವಿವರಗಳಿಗಾಗಿ [TCP Brutal](/configuration/shared/tcp-brutal/) ನೋಡಿ.

**5**:

Android ಮತ್ತು Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಮಾತ್ರ ಬೆಂಬಲವಿದೆ.

#### 1.7.0-rc.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.7

* macOS: ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ನಲ್ಲಿ SystemExtension ಅನ್‌ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡಲು ಬಟನ್ ಸೇರಿಸಲಾಗಿದೆ
* TUIC/Hysteria2 ಇನ್‌ಬೌಂಡ್‌ಗಳಲ್ಲಿ UDP ಬಳಕೆದಾರರ ಸಂದರ್ಭ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-rc.2

* TUIC/Hysteria2 ಇನ್‌ಬೌಂಡ್‌ಗಳಲ್ಲಿ UDP ಬಳಕೆದಾರರ ಸಂದರ್ಭ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* macOS: ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ನಲ್ಲಿ SystemExtension ಅನ್‌ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡಲು ಬಟನ್ ಸೇರಿಸಲಾಗಿದೆ

#### 1.6.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-rc.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-beta.5

* gVisor ಅನ್ನು 20231113.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-beta.4

* `wifi_ssid` ಮತ್ತು `wifi_bssid` ರೂಟ್ ಮತ್ತು DNS ನಿಯಮಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Android ಮತ್ತು Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್‌ಗಳ ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳಲ್ಲಿ ಮಾತ್ರ ಬೆಂಬಲವಿದೆ.

#### 1.7.0-beta.3

* ಶೂನ್ಯ TTL ಅನ್ನು ತಪ್ಪಾಗಿ ರೀಸೆಟ್ ಮಾಡುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.5

* TUIC ಇನ್‌ಬೌಂಡ್ ದೃಢೀಕರಣ ವಿಫಲವಾದಾಗ ಉಂಟಾಗುತ್ತಿದ್ದ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-beta.2

* TUIC ಇನ್‌ಬೌಂಡ್ ದೃಢೀಕರಣ ವಿಫಲವಾದಾಗ ಉಂಟಾಗುತ್ತಿದ್ದ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.40.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-beta.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.3

* iOS/Android: ಪ್ರೊಫೈಲ್‌ನ ಸ್ವಯಂಚಾಲಿತ ಅಪ್‌ಡೇಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-alpha.11

* iOS/Android: ಪ್ರೊಫೈಲ್‌ನ ಸ್ವಯಂಚಾಲಿತ ಅಪ್‌ಡೇಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-alpha.10

* TLS ಜೊತೆ tcp-brutal ಕಾರ್ಯನಿರ್ವಹಿಸದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಕೆಲವು ಸಂದರ್ಭಗಳಲ್ಲಿ Android ಕ್ಲೈಂಟ್ ಮುಚ್ಚದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.1

* ನಮ್ಮ [Android ಕ್ಲೈಂಟ್](/clients/android/) ಈಗ Google Play Store ನಲ್ಲಿ ಲಭ್ಯವಿದೆ ▶️
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-alpha.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.7.0-alpha.4

* ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಮತ್ತು UoT ಸರ್ವರ್ ಅನ್ನು ಇನ್‌ಬೌಂಡ್‌ಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ **1**
* ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್‌ಗೆ TCP Brutal ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**

**1**:

1.7.0 ರಿಂದ ಮಲ್ಟಿಪ್ಲೆಕ್ಸಿಂಗ್ ಬೆಂಬಲ ಇನ್ನು ಮುಂದೆ ಡೀಫಾಲ್ಟ್ ಆಗಿ ಸಕ್ರಿಯವಾಗಿರುವುದಿಲ್ಲ. ಇನ್‌ಬೌಂಡ್ ಆಯ್ಕೆಗಳಲ್ಲಿ ಅದನ್ನು ಸ್ಪಷ್ಟವಾಗಿ ಸಕ್ರಿಯಗೊಳಿಸಬೇಕು.

**2**

TCP ಯಲ್ಲಿ Hysteria Brutal ದಟ್ಟಣೆ ನಿಯಂತ್ರಣ ಅಲ್ಗಾರಿದಮ್. Linux ಸರ್ವರ್‌ನಲ್ಲಿ ಕರ್ನಲ್ ಮಾಡ್ಯೂಲ್ ಇನ್‌ಸ್ಟಾಲ್ ಮಾಡಬೇಕು. ವಿವರಗಳಿಗಾಗಿ [TCP Brutal](/configuration/shared/tcp-brutal/) ನೋಡಿ.

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್](/configuration/shared/v2ray-transport/#httpupgrade) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

V2Ray 5.10.0 ರಲ್ಲಿ ಪರಿಚಯಿಸಲಾಗಿದೆ.

ಹೊಸ HTTPUpgrade ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ WebSocket ಗಿಂತ ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆ ನೀಡುತ್ತದೆ ಮತ್ತು CDN ದುರ್ಬಳಕೆಗೆ ಹೆಚ್ಚು ಸೂಕ್ತವಾಗಿದೆ.

### 1.6.0

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

1.5 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* ನಮ್ಮ [Apple tvOS ಕ್ಲೈಂಟ್](/clients/apple/) ಈಗ App Store ನಲ್ಲಿ ಲಭ್ಯವಿದೆ 🍎
* TUIC ಮತ್ತು Hysteria2 ಗೆ BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* Hysteria2 ಗೆ Brutal ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Hysteria2 ಗೆ `brutal_debug` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ಲೆಗಸಿ Hysteria ಪ್ರೋಟೋಕಾಲ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **2**
* TLS ಸ್ವಯಂ ಸಹಿಗಾಗಿ ಕೀ ಜೋಡಿ ರಚಿಸುವ ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ಒಪ್ಪಂದದಂತೆ [ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳನ್ನು](/deprecated/) ತೆಗೆದುಹಾಕಲಾಗಿದೆ

**1**:

ಅಸ್ತಿತ್ವದಲ್ಲಿರುವ Golang BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣದ ಯಾವುದೇ ಅನುಷ್ಠಾನದ ಪರಿಶೀಲನೆ ಅಥವಾ ಘಟಕ ಪರೀಕ್ಷೆ ನಡೆದಿಲ್ಲ. ಈ ಅಪ್‌ಡೇಟ್ ಹಳೆಯ ಅನುಷ್ಠಾನದಲ್ಲಿ ಹಲವು ಬಾರಿ ಕಳುಹಿಸುವಾಗ ಉಂಟಾಗುವ ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸುವ ಉದ್ದೇಶ ಹೊಂದಿದೆ. ಇದರಿಂದ ಹೊಸ ಸಮಸ್ಯೆಗಳೂ ಉಂಟಾಗಬಹುದು.

**2**

ಮೂಲ ಲೇಖಕರೊಂದಿಗಿನ ಚರ್ಚೆಗಳ ಆಧಾರದಲ್ಲಿ ಹಳೆಯ ಪ್ರೋಟೋಕಾಲ್‌ನ (Hysteria 1) Brutal CC ಮತ್ತು QUIC ಪ್ರೋಟೋಕಾಲ್ ಪ್ಯಾರಾಮೀಟರ್‌ಗಳನ್ನು Hysteria 2 ಗೆ ಹೊಂದುವಂತೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.7.0-alpha.2

* 1.7.0-alpha.1 ರಲ್ಲಿ ಕಾಣಿಸಿಕೊಂಡ ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.7.0-alpha.1

* TUN ಇನ್‌ಬೌಂಡ್‌ಗೆ [ರೂಟ್ ಹೊರಗಿಡುವ ಬೆಂಬಲ](/configuration/inbound/tun/) ಸೇರಿಸಲಾಗಿದೆ
* `udp_disable_domain_unmapping` [ಇನ್‌ಬೌಂಡ್ ಲಿಸನ್ ಆಯ್ಕೆ](/configuration/shared/listen/) ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಇದನ್ನು ಸಕ್ರಿಯಗೊಳಿಸಿದರೆ ಡೊಮೇನ್‌ಗೆ ಕಳುಹಿಸಿದ UDP ಪ್ರಾಕ್ಸಿ ವಿನಂತಿಗಳಿಗೆ ಪ್ರತಿಕ್ರಿಯೆಯಲ್ಲಿ ಮ್ಯಾಪ್ ಮಾಡಿದ ಡೊಮೇನ್ ಬದಲು ಮೂಲ ಪ್ಯಾಕೆಟ್ ವಿಳಾಸ ಕಳುಹಿಸಲಾಗುತ್ತದೆ.

ಡೊಮೇನ್ ವಿಳಾಸಗಳಿರುವ UDP ಪ್ಯಾಕೆಟ್‌ಗಳನ್ನು ಸ್ವೀಕರಿಸಲು ಬೆಂಬಲ ನೀಡದ Surge ನಂತಹ ಕ್ಲೈಂಟ್‌ಗಳ ಹೊಂದಾಣಿಕೆಗೆ ಈ ಆಯ್ಕೆಯನ್ನು ಬಳಸಲಾಗುತ್ತದೆ.

#### 1.5.5

* Linux ನಲ್ಲಿ IPv6 `auto_route` ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ಹಳೆಯ Windows ಮತ್ತು macOS ವ್ಯವಸ್ಥೆಗಳಿಗೆ ಲೆಗಸಿ ಬಿಲ್ಡ್‌ಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`auto_route` ಸಕ್ರಿಯವಾಗಿದ್ದು `strict_route` ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದಾಗ ಈಗ ಬಾಹ್ಯ IPv6 ವಿಳಾಸಗಳಿಂದ ಸಾಧನವನ್ನು ತಲುಪಬಹುದು.

**2**:

Windows 7, 8, Server 2008, Server 2012 ಮತ್ತು macOS 10.13 High Sierra, 10.14 Mojave ನಲ್ಲಿ ಕಾರ್ಯನಿರ್ವಹಿಸುವ ಕೊನೆಯ ಆವೃತ್ತಿಯಾದ Go 1.20 ಬಳಸಿ ನಿರ್ಮಿಸಲಾಗಿದೆ.

#### 1.6.0-rc.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-rc.1

* ಹಳೆಯ Windows ಮತ್ತು macOS ವ್ಯವಸ್ಥೆಗಳಿಗೆ ಲೆಗಸಿ ಬಿಲ್ಡ್‌ಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

Windows 7, 8, Server 2008, Server 2012 ಮತ್ತು macOS 10.13 High Sierra, 10.14 Mojave ನಲ್ಲಿ ಕಾರ್ಯನಿರ್ವಹಿಸುವ ಕೊನೆಯ ಆವೃತ್ತಿಯಾದ Go 1.20 ಬಳಸಿ ನಿರ್ಮಿಸಲಾಗಿದೆ.

#### 1.6.0-beta.4

* Linux ನಲ್ಲಿ IPv6 `auto_route` ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`auto_route` ಸಕ್ರಿಯವಾಗಿದ್ದು `strict_route` ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದಾಗ ಈಗ ಬಾಹ್ಯ IPv6 ವಿಳಾಸಗಳಿಂದ ಸಾಧನವನ್ನು ತಲುಪಬಹುದು.

#### 1.5.4

* arm32 ಸಾಧನಗಳಲ್ಲಿ Clash ಕ್ಯಾಶ್ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-beta.3

* ಲೆಗಸಿ Hysteria ಪ್ರೋಟೋಕಾಲ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**

ಮೂಲ ಲೇಖಕರೊಂದಿಗಿನ ಚರ್ಚೆಗಳ ಆಧಾರದಲ್ಲಿ ಹಳೆಯ ಪ್ರೋಟೋಕಾಲ್‌ನ (Hysteria 1) Brutal CC ಮತ್ತು QUIC ಪ್ರೋಟೋಕಾಲ್ ಪ್ಯಾರಾಮೀಟರ್‌ಗಳನ್ನು Hysteria 2 ಗೆ ಹೊಂದುವಂತೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.6.0-beta.2

* TLS ಸ್ವಯಂ ಸಹಿಗಾಗಿ ಕೀ ಜೋಡಿ ರಚಿಸುವ ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* Hysteria2 ಗೆ Brutal ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* arm32 ಸಾಧನಗಳಲ್ಲಿ Clash ಕ್ಯಾಶ್ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* golang.org/x/net ಅನ್ನು v0.17.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-beta.3

* ಲೆಗಸಿ Hysteria ಪ್ರೋಟೋಕಾಲ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**

ಮೂಲ ಲೇಖಕರೊಂದಿಗಿನ ಚರ್ಚೆಗಳ ಆಧಾರದಲ್ಲಿ ಹಳೆಯ ಪ್ರೋಟೋಕಾಲ್‌ನ (Hysteria 1) Brutal CC ಮತ್ತು QUIC ಪ್ರೋಟೋಕಾಲ್ ಪ್ಯಾರಾಮೀಟರ್‌ಗಳನ್ನು Hysteria 2 ಗೆ ಹೊಂದುವಂತೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.6.0-beta.2

* TLS ಸ್ವಯಂ ಸಹಿಗಾಗಿ ಕೀ ಜೋಡಿ ರಚಿಸುವ ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* Hysteria2 ಗೆ Brutal ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* arm32 ಸಾಧನಗಳಲ್ಲಿ Clash ಕ್ಯಾಶ್ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* golang.org/x/net ಅನ್ನು v0.17.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.5.3

* Android 14 ಜೊತೆಗಿನ ಹೊಂದಾಣಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-beta.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-alpha.5

* Android 14 ಜೊತೆಗಿನ ಹೊಂದಾಣಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* TUIC ಮತ್ತು Hysteria2 ಗೆ BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಅಸ್ತಿತ್ವದಲ್ಲಿರುವ Golang BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣದ ಯಾವುದೇ ಅನುಷ್ಠಾನದ ಪರಿಶೀಲನೆ ಅಥವಾ ಘಟಕ ಪರೀಕ್ಷೆ ನಡೆದಿಲ್ಲ. ಈ ಅಪ್‌ಡೇಟ್ 1.6.0-alpha.1 ರಲ್ಲಿ ಪರಿಚಯಿಸಿದ ಹೊಸ ಅನುಷ್ಠಾನದ ಮೆಮೊರಿ ಸೋರಿಕೆ ದೋಷವನ್ನು ಸರಿಪಡಿಸುವ ಉದ್ದೇಶ ಹೊಂದಿದೆ. ಇದರಿಂದ ಹೊಸ ಸಮಸ್ಯೆಗಳೂ ಉಂಟಾಗಬಹುದು.

#### 1.6.0-alpha.4

* Hysteria2 ಗೆ `brutal_debug` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.5.2

* ನಮ್ಮ [Apple tvOS ಕ್ಲೈಂಟ್](/clients/apple/) ಈಗ App Store ನಲ್ಲಿ ಲಭ್ಯವಿದೆ 🍎
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-alpha.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-alpha.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.5.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.6.0-alpha.1

* TUIC ಮತ್ತು Hysteria2 ಗೆ BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣವನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* quic-go ಅನ್ನು v0.39.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು 20230814.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ಒಪ್ಪಂದದಂತೆ [ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳನ್ನು](/deprecated/) ತೆಗೆದುಹಾಕಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಅಸ್ತಿತ್ವದಲ್ಲಿರುವ Golang BBR ದಟ್ಟಣೆ ನಿಯಂತ್ರಣದ ಯಾವುದೇ ಅನುಷ್ಠಾನದ ಪರಿಶೀಲನೆ ಅಥವಾ ಘಟಕ ಪರೀಕ್ಷೆ ನಡೆದಿಲ್ಲ. ಈ ಅಪ್‌ಡೇಟ್ ಹಳೆಯ ಅನುಷ್ಠಾನದಲ್ಲಿ ಹಲವು ಬಾರಿ ಕಳುಹಿಸುವಾಗ ಉಂಟಾಗುವ ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸುವ ಉದ್ದೇಶ ಹೊಂದಿದೆ. ಇದರಿಂದ ಹೊಸ ಸಮಸ್ಯೆಗಳೂ ಉಂಟಾಗಬಹುದು.

### 1.5.0

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

1.4 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* TLS [ECH ಸರ್ವರ್](/configuration/shared/tls/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* TLS ECH ಕ್ಲೈಂಟ್ ಕಾನ್ಫಿಗರೇಶನ್ ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* TLS ECH ಕೀ ಜೋಡಿ ರಚಿಸುವ ಪರಿಕರ ಸೇರಿಸಲಾಗಿದೆ **1**
* QUIC ಆಧಾರಿತ ಪ್ರೋಟೋಕಾಲ್‌ಗಳಿಗೆ TLS ECH ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* HTTP ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿನ `set_system_proxy` ಆಯ್ಕೆಗೆ KDE ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Hysteria2 ಪ್ರೋಟೋಕಾಲ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* `Selector` ಮತ್ತು `URLTest` ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ `interrupt_exist_connections` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **4**
* ACME TLS ಪ್ರಮಾಣಪತ್ರ ವಿತರಕರಿಗೆ DNS01 ಸವಾಲಿನ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **5**
* `merge` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **6**
* [ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳನ್ನು](/deprecated/) ಗುರುತಿಸಲಾಗಿದೆ

**1**:

ಆಜ್ಞೆ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC` ಮತ್ತು `V2ray QUIC transport` ಸೇರಿದಂತೆ ಎಲ್ಲ ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ ಬೆಂಬಲವಿದೆ.

**3**:

[Hysteria2 ಇನ್‌ಬೌಂಡ್](/configuration/inbound/hysteria2/) ಮತ್ತು [Hysteria2 ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/hysteria2/) ನೋಡಿ

ಪ್ರೋಟೋಕಾಲ್‌ನ ವಿವರಣೆಗಾಗಿ [https://v2.hysteria.network](https://v2.hysteria.network) ನೋಡಿ

**4**:

ಆಯ್ಕೆಯಾದ ಔಟ್‌ಬೌಂಡ್ ಬದಲಾದಾಗ ಈಗಿರುವ ಸಂಪರ್ಕಗಳನ್ನು ಕಡಿತಗೊಳಿಸಿ.

ಈ ಸೆಟ್ಟಿಂಗ್ ಒಳಬರುವ ಸಂಪರ್ಕಗಳಿಗೆ ಮಾತ್ರ ಅನ್ವಯಿಸುತ್ತದೆ. ಆಂತರಿಕ ಸಂಪರ್ಕಗಳನ್ನು ಯಾವಾಗಲೂ ಕಡಿತಗೊಳಿಸಲಾಗುತ್ತದೆ.

**5**:

`Alibaba Cloud DNS` ಮತ್ತು `Cloudflare` ಗೆ ಮಾತ್ರ ಬೆಂಬಲವಿದೆ. [ACME ಕ್ಷೇತ್ರಗಳು](/configuration/shared/tls#acme-ಕ್ಷೇತ್ರಗಳು-acme-fields) ಮತ್ತು [DNS01 ಸವಾಲಿನ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dns01_challenge/) ನೋಡಿ.

**6**:

ಈ ಆಜ್ಞೆಯು ಕಾನ್ಫಿಗರೇಶನ್ ಫೈಲ್‌ನಲ್ಲಿ ಮಾರ್ಗಗಳ ಮೂಲಕ ಉಲ್ಲೇಖಿಸಿರುವ TLS ಪ್ರಮಾಣಪತ್ರಗಳು ಅಥವಾ SSH ಖಾಸಗಿ ಕೀಗಳಂತಹ ಸಂಪನ್ಮೂಲಗಳನ್ನೂ ಪಾರ್ಸ್ ಮಾಡಿ ಅವುಗಳನ್ನು ಕಾನ್ಫಿಗರೇಶನ್ ನಲ್ಲೇ ಎಂಬೆಡ್ ಮಾಡುತ್ತದೆ.

#### 1.5.0-rc.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.4.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.5.0-rc.5

* SOCKS5 ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿನ ಅಸಮರ್ಪಕ ದೃಢೀಕರಣದ ಭದ್ರತಾ ದೋಷವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**ಭದ್ರತಾ ಸೂಚನೆ**

ಈ ಅಪ್‌ಡೇಟ್ sing-box SOCKS ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿನ ಅಸಮರ್ಪಕ ದೃಢೀಕರಣದ ಭದ್ರತಾ ದೋಷವನ್ನು ಸರಿಪಡಿಸುತ್ತದೆ. ಈ ದೋಷದಿಂದ ಆಕ್ರಮಣಕಾರರು ವಿಶೇಷ ವಿನಂತಿಗಳನ್ನು ರಚಿಸಿ ಬಳಕೆದಾರರ ದೃಢೀಕರಣವನ್ನು ಬೈಪಾಸ್ ಮಾಡಬಹುದು. ಅಸುರಕ್ಷಿತ ಪರಿಸರದಲ್ಲಿ ಬಳಕೆದಾರರ ದೃಢೀಕರಣ ಇರುವ SOCKS ಸರ್ವರ್‌ಗಳನ್ನು ಪ್ರವೇಶಕ್ಕೆ ತೆರೆದಿಟ್ಟಿರುವ ಎಲ್ಲ ಬಳಕೆದಾರರೂ ತಕ್ಷಣ ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ಶಿಫಾರಸು ಮಾಡಲಾಗಿದೆ.

#### 1.4.5

* SOCKS5 ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿನ ಅಸಮರ್ಪಕ ದೃಢೀಕರಣದ ಭದ್ರತಾ ದೋಷವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**ಭದ್ರತಾ ಸೂಚನೆ**

ಈ ಅಪ್‌ಡೇಟ್ sing-box SOCKS ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿನ ಅಸಮರ್ಪಕ ದೃಢೀಕರಣದ ಭದ್ರತಾ ದೋಷವನ್ನು ಸರಿಪಡಿಸುತ್ತದೆ. ಈ ದೋಷದಿಂದ ಆಕ್ರಮಣಕಾರರು ವಿಶೇಷ ವಿನಂತಿಗಳನ್ನು ರಚಿಸಿ ಬಳಕೆದಾರರ ದೃಢೀಕರಣವನ್ನು ಬೈಪಾಸ್ ಮಾಡಬಹುದು. ಅಸುರಕ್ಷಿತ ಪರಿಸರದಲ್ಲಿ ಬಳಕೆದಾರರ ದೃಢೀಕರಣ ಇರುವ SOCKS ಸರ್ವರ್‌ಗಳನ್ನು ಪ್ರವೇಶಕ್ಕೆ ತೆರೆದಿಟ್ಟಿರುವ ಎಲ್ಲ ಬಳಕೆದಾರರೂ ತಕ್ಷಣ ಅಪ್‌ಡೇಟ್ ಮಾಡಲು ಶಿಫಾರಸು ಮಾಡಲಾಗಿದೆ.

#### 1.5.0-rc.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.5.0-beta.12

* `merge` ಆಜ್ಞೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಈ ಆಜ್ಞೆಯು ಕಾನ್ಫಿಗರೇಶನ್ ಫೈಲ್‌ನಲ್ಲಿ ಮಾರ್ಗಗಳ ಮೂಲಕ ಉಲ್ಲೇಖಿಸಿರುವ TLS ಪ್ರಮಾಣಪತ್ರಗಳು ಅಥವಾ SSH ಖಾಸಗಿ ಕೀಗಳಂತಹ ಸಂಪನ್ಮೂಲಗಳನ್ನೂ ಪಾರ್ಸ್ ಮಾಡಿ ಅವುಗಳನ್ನು ಕಾನ್ಫಿಗರೇಶನ್ ನಲ್ಲೇ ಎಂಬೆಡ್ ಮಾಡುತ್ತದೆ.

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

* ACME TLS ಪ್ರಮಾಣಪತ್ರ ವಿತರಕರಿಗೆ DNS01 ಸವಾಲಿನ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

`Alibaba Cloud DNS` ಮತ್ತು `Cloudflare` ಗೆ ಮಾತ್ರ ಬೆಂಬಲವಿದೆ. [ACME ಕ್ಷೇತ್ರಗಳು](/configuration/shared/tls#acme-ಕ್ಷೇತ್ರಗಳು-acme-fields) ಮತ್ತು [DNS01 ಸವಾಲಿನ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dns01_challenge/) ನೋಡಿ.

#### 1.5.0-beta.10

* `Selector` ಮತ್ತು `URLTest` ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ `interrupt_exist_connections` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಆಯ್ಕೆಯಾದ ಔಟ್‌ಬೌಂಡ್ ಬದಲಾದಾಗ ಈಗಿರುವ ಸಂಪರ್ಕಗಳನ್ನು ಕಡಿತಗೊಳಿಸಿ.

ಈ ಸೆಟ್ಟಿಂಗ್ ಒಳಬರುವ ಸಂಪರ್ಕಗಳಿಗೆ ಮಾತ್ರ ಅನ್ವಯಿಸುತ್ತದೆ. ಆಂತರಿಕ ಸಂಪರ್ಕಗಳನ್ನು ಯಾವಾಗಲೂ ಕಡಿತಗೊಳಿಸಲಾಗುತ್ತದೆ.

#### 1.4.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.5.0-beta.8

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.4.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.5.0-beta.6

* ಅಧಿಕೃತ Hysteria2 ಸರ್ವರ್ ಮತ್ತು ಕ್ಲೈಂಟ್ ಜೊತೆಗಿನ ಹೊಂದಾಣಿಕೆ ಸಮಸ್ಯೆಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು
* [ಅಸಮ್ಮತಗೊಳಿಸಿದ ವೈಶಿಷ್ಟ್ಯಗಳನ್ನು](/deprecated/) ಗುರುತಿಸಲಾಗಿದೆ

#### 1.5.0-beta.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು
* Hysteria2 ದಾಖಲಾತಿಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**

**1**:

`fastOpen=false` ಅಥವಾ UDP MTU >= 1200 ಬಳಸುವಾಗ ಅಧಿಕೃತ Hysteria2 ಸರ್ವರ್ ಮತ್ತು ಕ್ಲೈಂಟ್ ಜೊತೆಗಿನ ಹೊಂದಾಣಿಕೆ ಸಮಸ್ಯೆಗಳ ಕುರಿತ ಟಿಪ್ಪಣಿಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ.

#### 1.5.0-beta.2

* Hysteria2 ಪ್ರೋಟೋಕಾಲ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

[Hysteria2 ಇನ್‌ಬೌಂಡ್](/configuration/inbound/hysteria2/) ಮತ್ತು [Hysteria2 ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/hysteria2/) ನೋಡಿ

ಪ್ರೋಟೋಕಾಲ್‌ನ ವಿವರಣೆಗಾಗಿ [https://v2.hysteria.network](https://v2.hysteria.network) ನೋಡಿ

#### 1.5.0-beta.1

* TLS [ECH ಸರ್ವರ್](/configuration/shared/tls/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* TLS ECH ಕ್ಲೈಂಟ್ ಕಾನ್ಫಿಗರೇಶನ್ ಅನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* TLS ECH ಕೀ ಜೋಡಿ ರಚಿಸುವ ಪರಿಕರ ಸೇರಿಸಲಾಗಿದೆ **1**
* QUIC ಆಧಾರಿತ ಪ್ರೋಟೋಕಾಲ್‌ಗಳಿಗೆ TLS ECH ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* HTTP ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿನ `set_system_proxy` ಆಯ್ಕೆಗೆ KDE ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ

**1**:

ಆಜ್ಞೆ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria`, `TUIC` ಮತ್ತು `V2ray QUIC transport` ಸೇರಿದಂತೆ ಎಲ್ಲ ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್‌ಗಳಿಗೆ ಬೆಂಬಲವಿದೆ.

#### 1.4.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.4.0

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

1.3 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* TUIC ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* TUIC ಕ್ಲೈಂಟ್‌ಗೆ `udp_over_stream` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **2**
* MultiPath TCP ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **3**
* tun ಇನ್‌ಬೌಂಡ್‌ಗೆ `include_interface` ಮತ್ತು `exclude_interface` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ನೆಟ್‌ವರ್ಕ್ ಇಲ್ಲದಿದ್ದಾಗ ಅಥವಾ ಸಾಧನ ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದಾಗ ಪುನರಾವರ್ತಿತ ಕಾರ್ಯಗಳನ್ನು ವಿರಾಮಗೊಳಿಸಲಾಗುತ್ತದೆ
* Android ಮತ್ತು Apple ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಕ್ಲೈಂಟ್‌ಗಳನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ

*1*:

[TUIC ಇನ್‌ಬೌಂಡ್](/configuration/inbound/tuic/) ಮತ್ತು [TUIC ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/tuic/) ನೋಡಿ

**2**:

ಇದು [TCP ಮೂಲಕ UDP ಪ್ರೋಟೋಕಾಲ್](/configuration/shared/udp-over-tcp/) ನ TUIC ರೂಪಾಂತರ. TUIC ಒದಗಿಸದ QUIC ಸ್ಟ್ರೀಮ್ ಆಧಾರಿತ UDP ರಿಲೇ ಮೋಡ್ ಒದಗಿಸಲು ಇದನ್ನು ರೂಪಿಸಲಾಗಿದೆ. ಇದು ಹೆಚ್ಚುವರಿ ಪ್ರೋಟೋಕಾಲ್ ಆದ್ದರಿಂದ ಸರ್ವರ್ ಆಗಿ sing-box ಅಥವಾ ಈ ಪ್ರೋಟೋಕಾಲ್‌ಗೆ ಹೊಂದುವ ಬೇರೆ ಪ್ರೋಗ್ರಾಂ ಬಳಸಬೇಕು.

ಸಾಮಾನ್ಯ UDP ಪ್ರಾಕ್ಸಿ ಬಳಕೆಯಲ್ಲಿ ಈ ಮೋಡ್‌ನಿಂದ ಪ್ರಯೋಜನವಿಲ್ಲ. ಸ್ಟ್ರೀಮಿಂಗ್ UDP ಟ್ರಾಫಿಕ್ ಅನ್ನು (ಮುಖ್ಯವಾಗಿ QUIC ಸ್ಟ್ರೀಮ್‌ಗಳು) ರಿಲೇ ಮಾಡಲು ಮಾತ್ರ ಬಳಸಬೇಕು.

*3*:

sing-box ಅನ್ನು Go 1.21 ಬಳಸಿ ಕಂಪೈಲ್ ಮಾಡಿರಬೇಕು.

#### 1.4.0-rc.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.4.0-rc.2

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.4.0-rc.1

* TUIC UDP ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.4.0-beta.6

* TUIC ಕ್ಲೈಂಟ್‌ಗೆ `udp_over_stream` ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ **1**
* tun ಇನ್‌ಬೌಂಡ್‌ಗೆ `include_interface` ಮತ್ತು `exclude_interface` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಇದು [TCP ಮೂಲಕ UDP ಪ್ರೋಟೋಕಾಲ್](/configuration/shared/udp-over-tcp/) ನ TUIC ರೂಪಾಂತರ. TUIC ಒದಗಿಸದ QUIC ಸ್ಟ್ರೀಮ್ ಆಧಾರಿತ UDP ರಿಲೇ ಮೋಡ್ ಒದಗಿಸಲು ಇದನ್ನು ರೂಪಿಸಲಾಗಿದೆ. ಇದು ಹೆಚ್ಚುವರಿ ಪ್ರೋಟೋಕಾಲ್ ಆದ್ದರಿಂದ ಸರ್ವರ್ ಆಗಿ sing-box ಅಥವಾ ಈ ಪ್ರೋಟೋಕಾಲ್‌ಗೆ ಹೊಂದುವ ಬೇರೆ ಪ್ರೋಗ್ರಾಂ ಬಳಸಬೇಕು.

ಸಾಮಾನ್ಯ UDP ಪ್ರಾಕ್ಸಿ ಬಳಕೆಯಲ್ಲಿ ಈ ಮೋಡ್‌ನಿಂದ ಪ್ರಯೋಜನವಿಲ್ಲ. ಸ್ಟ್ರೀಮಿಂಗ್ UDP ಟ್ರಾಫಿಕ್ ಅನ್ನು (ಮುಖ್ಯವಾಗಿ QUIC ಸ್ಟ್ರೀಮ್‌ಗಳು) ರಿಲೇ ಮಾಡಲು ಮಾತ್ರ ಬಳಸಬೇಕು.

#### 1.4.0-beta.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.4.0-beta.4

* ಗ್ರಾಫಿಕಲ್ ಕ್ಲೈಂಟ್‌ಗಳು: ಗುಂಪುಗಳ ವಿಸ್ತರಣಾ ಸ್ಥಿತಿಯನ್ನು ಉಳಿಸಿಕೊಳ್ಳಲಾಗುತ್ತದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.4.0-beta.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.4.0-beta.2

* MultiPath TCP ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಅಪ್‌ಸ್ಟ್ರೀಮ್ ಬದಲಾವಣೆಗಳಿಂದಾಗಿ Go 1.18 ಮತ್ತು 1.19 ಗೆ QUIC ಬೆಂಬಲವನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

*1*:

sing-box ಅನ್ನು Go 1.21 ಬಳಸಿ ಕಂಪೈಲ್ ಮಾಡಿರಬೇಕು.

#### 1.4.0-beta.1

* TUIC ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ನೆಟ್‌ವರ್ಕ್ ಇಲ್ಲದಿದ್ದಾಗ ಅಥವಾ ಸಾಧನ ನಿಷ್ಕ್ರಿಯವಾಗಿದ್ದಾಗ ಪುನರಾವರ್ತಿತ ಕಾರ್ಯಗಳನ್ನು ವಿರಾಮಗೊಳಿಸಲಾಗುತ್ತದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

*1*:

[TUIC ಇನ್‌ಬೌಂಡ್](/configuration/inbound/tuic/) ಮತ್ತು [TUIC ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/tuic/) ನೋಡಿ

#### 1.3.6

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.3.5

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು
* ನಮ್ಮ [Apple tvOS](/clients/apple/) ಕ್ಲೈಂಟ್ ಆ್ಯಪ್‌ಗಳನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **1**
* Android ಕ್ಲೈಂಟ್‌ಗೆ ಪ್ರತಿ ಆ್ಯಪ್‌ಗೂ ಪ್ರತ್ಯೇಕ ಪ್ರಾಕ್ಸಿ ಮತ್ತು ಆ್ಯಪ್ ಇನ್‌ಸ್ಟಾಲ್ ಅಥವಾ ಅಪ್‌ಡೇಟ್ ಆದಾಗ ಕಾರ್ಯ ಪ್ರಚೋದಿಸಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Android/iOS/macOS ಕ್ಲೈಂಟ್‌ಗಳಿಗೆ ಪ್ರೊಫೈಲ್ ಹಂಚಿಕೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ

**1**:

tvOS 17 ಅಗತ್ಯವಿರುವುದರಿಂದ ಸದ್ಯ ಆ್ಯಪ್ ಅನ್ನು App Store ಗೆ ಸಲ್ಲಿಸಲು ಸಾಧ್ಯವಿಲ್ಲ. TestFlight ಮೂಲಕ ಮಾತ್ರ ಡೌನ್‌ಲೋಡ್ ಮಾಡಬಹುದು.

#### 1.3.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು
* ನಾವೀಗ [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) ನಲ್ಲಿ ಲಭ್ಯವಿದ್ದೇವೆ. ಎಂದಿಗೂ ಉಚಿತ! ಹೆಚ್ಚು ಕಟ್ಟುನಿಟ್ಟಾದ ಮತ್ತು ನಿಧಾನವಾದ ಪರಿಶೀಲನೆಯಿಂದಾಗಿ Store ಆವೃತ್ತಿಗಳ ಬಿಡುಗಡೆ ವಿಳಂಬವಾಗಲಿದೆ ಎಂಬುದನ್ನು ಗಮನಿಸಿ.
* ನಾವು macOS ಕ್ಲೈಂಟ್‌ನ ಸ್ಟ್ಯಾಂಡ್‌ಅಲೋನ್ ಆವೃತ್ತಿಯನ್ನು ಸಿದ್ಧಪಡಿಸಿದ್ದೇವೆ (ಮೂಲ Application Extension App Store ವಿತರಣೆಯನ್ನು ಅವಲಂಬಿಸಿದೆ). ಬಿಡುಗಡೆ ಫೈಲ್‌ಗಳಲ್ಲಿ SFM-version-universal.zip ಹೆಸರಿನಿಂದ ಇದನ್ನು ಡೌನ್‌ಲೋಡ್ ಮಾಡಬಹುದು.

#### 1.3.3

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.3.1-rc.1

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3.1-beta.3

* ನಮ್ಮ [ಹೊಸ iOS](/clients/apple/) ಮತ್ತು [macOS](/clients/apple/) ಕ್ಲೈಂಟ್ ಆ್ಯಪ್‌ಗಳನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

ಹಳೆಯ TestFlight ಲಿಂಕ್ ಮತ್ತು ಆ್ಯಪ್ ಇನ್ನು ಮುಂದೆ ಮಾನ್ಯವಾಗಿಲ್ಲ.

#### 1.3.1-beta.2

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3.1-beta.1

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

### 1.3.0

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

1.2 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* [FakeIP](/configuration/dns/fakeip/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಸುಧಾರಿಸಲಾಗಿದೆ **2**
* [DNS ರಿವರ್ಸ್ ಮ್ಯಾಪಿಂಗ್](/configuration/dns#reverse_mapping) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* `rewrite_ttl` DNS ನಿಯಮ ಕ್ರಿಯೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* `store_fakeip` Clash API ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* [WireGuard](/configuration/outbound/wireguard#peers) ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಬಹು ಪೀರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಲೂಪ್‌ಬ್ಯಾಕ್ ಪತ್ತೆ ಸೇರಿಸಲಾಗಿದೆ
* Clash API ಗೆ Clash.Meta API ಹೊಂದಾಣಿಕೆ ಸೇರಿಸಲಾಗಿದೆ
* ನಿರ್ದಿಷ್ಟಪಡಿಸಿದ Clash `external_ui` ಡೈರೆಕ್ಟರಿ ಖಾಲಿಯಿದ್ದರೆ ಡೀಫಾಲ್ಟ್ ಆಗಿ Yacd-meta ಡೌನ್‌ಲೋಡ್ ಮಾಡಲಾಗುತ್ತದೆ
* HTTP ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಮಾರ್ಗ ಮತ್ತು ಹೆಡರ್‌ಗಳ ಆಯ್ಕೆ ಸೇರಿಸಲಾಗಿದೆ
* ನೆಟ್‌ವರ್ಕ್ ಬದಲಾವಣೆಗಳ ನಂತರ URLTest ಮರುಪರಿಶೀಲನೆ ನಡೆಸಲಾಗುತ್ತದೆ
* iOS ಗಾಗಿ `system` tun ಸ್ಟ್ಯಾಕ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Android/iOS ಗಾಗಿ ನೆಟ್‌ವರ್ಕ್ ಮಾನಿಟರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* VLESS ಮತ್ತು XUDP ಪ್ರೋಟೋಕಾಲ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Clash API ಯಂತಹ ಟ್ರಾಫಿಕ್ ಅಂಕಿಅಂಶ ವ್ಯವಸ್ಥೆಗಳೊಂದಿಗೆ splice ಕಾರ್ಯನಿರ್ವಹಿಸುವಂತೆ ಮಾಡಲಾಗಿದೆ
* ನಿಷ್ಕ್ರಿಯ ಸಂಪರ್ಕಗಳ ಮೆಮೊರಿ ಬಳಕೆಯನ್ನು ಗಣನೀಯವಾಗಿ ಕಡಿಮೆ ಮಾಡಲಾಗಿದೆ
* DNS ಕ್ಯಾಶಿಂಗ್ ಸುಧಾರಿಸಲಾಗಿದೆ
* DNS ಗೆ `independent_cache` [ಆಯ್ಕೆ](/configuration/dns#independent_cache) ಸೇರಿಸಲಾಗಿದೆ
* Shadowsocks ಕ್ಲೈಂಟ್ ಅನ್ನು ಮರುಅಳವಡಿಸಲಾಗಿದೆ
* VLESS ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಸಿಸ್ಟಂ tun ಸ್ಟ್ಯಾಕ್ ಕಾರ್ಯನಿರ್ವಹಿಸಲು Windows ಫೈರ್‌ವಾಲ್ ನಿಯಮಗಳನ್ನು ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಸೇರಿಸಲಾಗುತ್ತದೆ
* shadow-tls ಕ್ಲೈಂಟ್‌ಗೆ TLS 1.2 ಬೆಂಬಲವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Clash ಕ್ಯಾಶ್ ಫೈಲ್‌ಗೆ `cache_id` [ಆಯ್ಕೆ](/configuration/experimental/cache-file/#cache_id) ಸೇರಿಸಲಾಗಿದೆ
* Android ಗಾಗಿ `local` DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ

*1*:

ಹೆಚ್ಚಿನ ವಿವರಗಳಿಗಾಗಿ [ಪದೇ ಪದೇ ಕೇಳುವ ಪ್ರಶ್ನೆಗಳು](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) ನೋಡಿ.

*2*:

ಹೊಸ `h2mux` ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಪ್ರೋಟೋಕಾಲ್ ಮತ್ತು `padding` ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ. [ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್](/configuration/shared/multiplex/) ನೋಡಿ.

#### 1.3-rc2

* Android ಗಾಗಿ `local` DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3-rc1

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3-beta14

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.3-beta13

* fakeip ಡೊಮೇನ್‌ಗಳನ್ನು ಪರಿಹರಿಸುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ  **1**
* L3 ರೂಟಿಂಗ್ ಅಸಮ್ಮತಗೊಳಿಸಲಾಗಿದೆ
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

**1**:

ಸಂಪರ್ಕದ ಗಮ್ಯಸ್ಥಾನದ ವಿಳಾಸ fakeip ನಿಂದ ಬಂದಿದ್ದರೆ ಸರ್ವರ್ ಪ್ರಕಾರ fakeip ಆಗಿರುವ DNS ನಿಯಮಗಳನ್ನು ಬಿಟ್ಟುಬಿಡಲಾಗುತ್ತದೆ.

#### 1.3-beta12

* ಸಿಸ್ಟಂ tun ಸ್ಟ್ಯಾಕ್ ಕಾರ್ಯನಿರ್ವಹಿಸಲು Windows ಫೈರ್‌ವಾಲ್ ನಿಯಮಗಳನ್ನು ಸ್ವಯಂಚಾಲಿತವಾಗಿ ಸೇರಿಸಲಾಗುತ್ತದೆ
* shadow-tls ಕ್ಲೈಂಟ್‌ಗೆ TLS 1.2 ಬೆಂಬಲವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Clash ಕ್ಯಾಶ್ ಫೈಲ್‌ಗೆ `cache_id` [ಆಯ್ಕೆ](/configuration/experimental/cache-file/#cache_id) ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.3-beta11

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3-beta10

* ನೇರ ನಕಲು ಪ್ರಕ್ರಿಯೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* DNS ಕ್ಯಾಶಿಂಗ್ ಸುಧಾರಿಸಲಾಗಿದೆ
* DNS ಗೆ `independent_cache` [ಆಯ್ಕೆ](/configuration/dns#independent_cache) ಸೇರಿಸಲಾಗಿದೆ
* Shadowsocks ಕ್ಲೈಂಟ್ ಅನ್ನು ಮರುಅಳವಡಿಸಲಾಗಿದೆ **2**
* VLESS ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* WireGuard gVisor TCP ಸಂಪರ್ಕಗಳಿಗೆ TCP ಕೀಪ್‌ಅಲೈವ್ ಸೆಟ್ ಮಾಡಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

* Clash API ಯಂತಹ ಟ್ರಾಫಿಕ್ ಅಂಕಿಅಂಶ ವ್ಯವಸ್ಥೆಗಳೊಂದಿಗೆ splice ಕಾರ್ಯನಿರ್ವಹಿಸುವಂತೆ ಮಾಡಲಾಗಿದೆ
* ನಿಷ್ಕ್ರಿಯ ಸಂಪರ್ಕಗಳ ಮೆಮೊರಿ ಬಳಕೆಯನ್ನು ಗಣನೀಯವಾಗಿ ಕಡಿಮೆ ಮಾಡಲಾಗಿದೆ

**2**:

ಕಾರ್ಯಕ್ಷಮತೆಯನ್ನು ಸುಧಾರಿಸಿ ಮೆಮೊರಿ ಬಳಕೆಯನ್ನು ಕಡಿಮೆ ಮಾಡಲಾಗಿದೆ.

#### 1.3-beta9

* ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಸುಧಾರಿಸಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

*1*:

ಹೊಸ `h2mux` ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಪ್ರೋಟೋಕಾಲ್ ಮತ್ತು `padding` ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ. [ಮಲ್ಟಿಪ್ಲೆಕ್ಸ್](/configuration/shared/multiplex/) ನೋಡಿ.

#### 1.2.6

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3-beta8

* iOS ಗಾಗಿ `system` tun ಸ್ಟ್ಯಾಕ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Android/iOS ಗಾಗಿ ನೆಟ್‌ವರ್ಕ್ ಮಾನಿಟರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* VLESS ಮತ್ತು XUDP ಪ್ರೋಟೋಕಾಲ್‌ಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ **1**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

*1*:

vision ಫ್ಲೋ ಸಕ್ರಿಯವಾಗಿದ್ದರೆ ಈ ಅಪ್‌ಡೇಟ್ VLESS ನಲ್ಲಿನ XUDP ಜೊತೆ ಹೊಂದಿಕೆಯಾಗುವುದಿಲ್ಲ.

#### 1.3-beta7

* HTTP ಔಟ್‌ಬೌಂಡ್‌ಗೆ `path` ಮತ್ತು `headers` ಆಯ್ಕೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* Shadowsocks ಲೆಗಸಿ AEAD ಇನ್‌ಬೌಂಡ್‌ಗೆ ಬಹುಬಳಕೆದಾರ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.2.4

* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.3-beta6

* WireGuard ಮರುಸಂಪರ್ಕವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ನೆಟ್‌ವರ್ಕ್ ಬದಲಾವಣೆಗಳ ನಂತರ URLTest ಮರುಪರಿಶೀಲನೆ ನಡೆಸಲಾಗುತ್ತದೆ
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3-beta5

* Clash API ಗೆ Clash.Meta API ಹೊಂದಾಣಿಕೆ ಸೇರಿಸಲಾಗಿದೆ
* ನಿರ್ದಿಷ್ಟಪಡಿಸಿದ Clash `external_ui` ಡೈರೆಕ್ಟರಿ ಖಾಲಿಯಿದ್ದರೆ ಡೀಫಾಲ್ಟ್ ಆಗಿ Yacd-meta ಡೌನ್‌ಲೋಡ್ ಮಾಡಲಾಗುತ್ತದೆ
* HTTP ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಮಾರ್ಗ ಮತ್ತು ಹೆಡರ್‌ಗಳ ಆಯ್ಕೆ ಸೇರಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

#### 1.3-beta4

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.3-beta2

* ನಿರ್ದಿಷ್ಟಪಡಿಸಿದ Clash `external_ui` ಡೈರೆಕ್ಟರಿ ಖಾಲಿಯಿದ್ದರೆ clash-dashboard ಡೌನ್‌ಲೋಡ್ ಮಾಡಲಾಗುತ್ತದೆ
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.3-beta1

* [DNS ರಿವರ್ಸ್ ಮ್ಯಾಪಿಂಗ್](/configuration/dns#reverse_mapping) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* [L3 ರೂಟಿಂಗ್](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* `rewrite_ttl` DNS ನಿಯಮ ಕ್ರಿಯೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* [FakeIP](/configuration/dns/fakeip/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* `store_fakeip` Clash API ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* [WireGuard](/configuration/outbound/wireguard#peers) ಔಟ್‌ಬೌಂಡ್‌ಗೆ ಬಹು ಪೀರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಲೂಪ್‌ಬ್ಯಾಕ್ ಪತ್ತೆ ಸೇರಿಸಲಾಗಿದೆ

*1*:

ಸದ್ಯ ಇದನ್ನು [ಸಂಪರ್ಕಗಳನ್ನು ನೇರವಾಗಿ WireGuard ಗೆ ರೂಟ್ ಮಾಡಲು](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) ಅಥವಾ IP ಪದರದಲ್ಲಿ ಸಂಪರ್ಕಗಳನ್ನು ನಿರ್ಬಂಧಿಸಲು ಬಳಸಬಹುದು.

*2*:

ಹೆಚ್ಚಿನ ವಿವರಗಳಿಗಾಗಿ [ಪದೇ ಪದೇ ಕೇಳುವ ಪ್ರಶ್ನೆಗಳು](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) ನೋಡಿ.

#### 1.2.3

* ನಮ್ಮ [ಹೊಸ Android ಕ್ಲೈಂಟ್ ಆ್ಯಪ್](/clients/android/) ಅನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ
* UDP ಡೊಮೇನ್ ಗಮ್ಯಸ್ಥಾನ NAT ಸುಧಾರಿಸಲಾಗಿದೆ
* reality ಪ್ರೋಟೋಕಾಲ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* DNS ಪ್ರತಿಕ್ರಿಯೆಯ TTL ಲೆಕ್ಕಾಚಾರ ಸರಿಪಡಿಸಲಾಗಿದೆ
* V2Ray HTTP ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಹೊಂದಾಣಿಕೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.2.2

* DNS ನಿಯಮದಲ್ಲಿ `any` ಔಟ್‌ಬೌಂಡ್ ಅನ್ನು ಸ್ವೀಕರಿಸಲಾಗುತ್ತದೆ **1**
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

*1*:

ಈಗ ಎಲ್ಲ ಸರ್ವರ್ ಡೊಮೇನ್‌ಗಳನ್ನು `domain` ನಿಯಮದಲ್ಲಿ ನಮೂದಿಸುವ ಬದಲು `any` ಔಟ್‌ಬೌಂಡ್ ನಿಯಮ ಬಳಸಿ ಸರ್ವರ್ ವಿಳಾಸದ ಕ್ವೆರಿ‌ಗಳನ್ನು ಹೊಂದಿಸಬಹುದು.

#### 1.2.1

* V2Ray HTTP ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ನ ವಿನಂತಿಯಲ್ಲಿ ಡೀಫಾಲ್ಟ್ ಹೋಸ್ಟ್ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* macOS ನಲ್ಲಿ tun ಆರಂಭಿಸಿದಾಗ ಅಥವಾ ಮುಚ್ಚಿದಾಗ DNS ಕ್ಯಾಶ್ ತೆರವುಗೊಳಿಸಲಾಗುತ್ತದೆ
* systemd-resolved ಜೊತೆ tun DNS ಹೈಜಾಕಿಂಗ್ ಹೊಂದಾಣಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

### 1.2.0

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

1.1 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* ನಮ್ಮ [ಹೊಸ iOS ಕ್ಲೈಂಟ್ ಆ್ಯಪ್](/clients/apple/) ಅನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ
* [TCP ಮೂಲಕ UDP ಪ್ರೋಟೋಕಾಲ್ ಆವೃತ್ತಿ 2](/configuration/shared/udp-over-tcp/) ಪರಿಚಯಿಸಲಾಗಿದೆ
* tun ಇನ್‌ಬೌಂಡ್‌ಗೆ [ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಆಯ್ಕೆಗಳನ್ನು](/configuration/inbound/tun#platform) ಸೇರಿಸಲಾಗಿದೆ
* [ShadowTLS ಪ್ರೋಟೋಕಾಲ್ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ಸೇರಿಸಲಾಗಿದೆ
* [VLESS ಸರ್ವರ್](/configuration/inbound/vless/) ಮತ್ತು [vision](/configuration/outbound/vless#flow) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* [reality TLS](/configuration/shared/tls/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* [NTP ಸೇವೆಯನ್ನು](/configuration/ntp/) ಸೇರಿಸಲಾಗಿದೆ
* [DHCP DNS ಸರ್ವರ್](/configuration/dns/server/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* SSH [ಹೋಸ್ಟ್ ಕೀ ಪರಿಶೀಲನೆಗೆ](/configuration/outbound/ssh/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* [query_type](/configuration/dns/rule/) DNS ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗೆ ಫಾಲ್‌ಬ್ಯಾಕ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* HTTP ಆಧಾರಿತ V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗಳಿಗೆ ಕಸ್ಟಮ್ TLS ಸರ್ವರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* HTTP ಆಧಾರಿತ V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗಳಿಗೆ ಕಾರ್ಯಸ್ಥಿತಿ ಪರಿಶೀಲನೆಯ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಬಹು ಕಾನ್ಫಿಗರೇಶನ್‌ಗಳಿಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ

#### 1.2-rc1

* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.2-beta10

* ಬಹು ಕಾನ್ಫಿಗರೇಶನ್‌ಗಳಿಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

*1*:

ಈಗ `--config` ಅಥವಾ `-c` ಪ್ಯಾರಾಮೀಟರ್ ಅನ್ನು ಹಲವು ಬಾರಿ ನೀಡಬಹುದು. ಡೈರೆಕ್ಟರಿಯ ಎಲ್ಲ ಕಾನ್ಫಿಗರೇಶನ್ ಫೈಲ್‌ಗಳನ್ನು ಲೋಡ್ ಮಾಡಲು ಹೊಸ `--config-directory` ಅಥವಾ `-C` ಪ್ಯಾರಾಮೀಟರ್ ಬಳಸಬಹುದು.

ಲೋಡ್ ಮಾಡಿದ ಕಾನ್ಫಿಗರೇಶನ್ ಫೈಲ್‌ಗಳನ್ನು ಹೆಸರಿನ ಪ್ರಕಾರ ವಿಂಗಡಿಸಲಾಗುತ್ತದೆ. ವಿಲೀನದ ಕ್ರಮವನ್ನು ನಿಯಂತ್ರಿಸಲು ಫೈಲ್ ಹೆಸರಿಗೆ ಸಂಖ್ಯೆಯ ಪೂರ್ವಪ್ರತ್ಯಯ ಸೇರಿಸಿ.

#### 1.1.7

* VMess ಸರ್ವರ್‌ನ ಸ್ಥಿರತೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* Windows ನಲ್ಲಿ `auto_detect_interface` ಡೀಫಾಲ್ಟ್ ಇಂಟರ್‌ಫೇಸ್ ಅನ್ನು ತಪ್ಪಾಗಿ ಗುರುತಿಸುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.2-beta9

* [TCP ಮೂಲಕ UDP ಪ್ರೋಟೋಕಾಲ್ ಆವೃತ್ತಿ 2](/configuration/shared/udp-over-tcp/) ಪರಿಚಯಿಸಲಾಗಿದೆ
* HTTP ಆಧಾರಿತ V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗಳಿಗೆ ಕಾರ್ಯಸ್ಥಿತಿ ಪರಿಶೀಲನೆಯ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* reality TLS ಕಾನ್ಫಿಗರೇಶನ್‌ನಲ್ಲಿನ short_id ಉದ್ದದ ಮಿತಿಯನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ
* ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಿ ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.2-beta8

* reality ಮತ್ತು uTLS ಲೈಬ್ರರಿಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* Windows ನಲ್ಲಿ `auto_detect_interface` ಡೀಫಾಲ್ಟ್ ಇಂಟರ್‌ಫೇಸ್ ಅನ್ನು ತಪ್ಪಾಗಿ ಗುರುತಿಸುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.2-beta7

* VLESS ನ vision ಉಪಪ್ರೋಟೋಕಾಲ್ ಮತ್ತು Xray-core ಕ್ಲೈಂಟ್ ನಡುವಿನ ಹೊಂದಾಣಿಕೆ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* VMess ಸರ್ವರ್‌ನ ಸ್ಥಿರತೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ

#### 1.2-beta6

* ನಮ್ಮ [ಹೊಸ iOS ಕ್ಲೈಂಟ್ ಆ್ಯಪ್](/clients/apple/) ಅನ್ನು ಪರಿಚಯಿಸಲಾಗಿದೆ
* tun ಇನ್‌ಬೌಂಡ್‌ಗೆ [ಪ್ಲಾಟ್‌ಫಾರ್ಮ್ ಆಯ್ಕೆಗಳನ್ನು](/configuration/inbound/tun#platform) ಸೇರಿಸಲಾಗಿದೆ
* HTTP ಆಧಾರಿತ V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗಳಿಗೆ ಕಸ್ಟಮ್ TLS ಸರ್ವರ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* generate ಆಜ್ಞೆಗಳನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* VLESS ನಲ್ಲಿ XUDP ಡೀಫಾಲ್ಟ್ ಆಗಿ ಸಕ್ರಿಯಗೊಳಿಸಲಾಗಿದೆ
* reality ಸರ್ವರ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* vision ಪ್ರೋಟೋಕಾಲ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* [VLESS ಸರ್ವರ್‌ನಲ್ಲಿನ ಬಳಕೆದಾರರ ಫ್ಲೋ](/configuration/inbound/vless#usersflow) ಸರಿಪಡಿಸಲಾಗಿದೆ
* ದೋಷ ಪರಿಹಾರಗಳು
* ಅವಲಂಬನೆಗಳನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.2-beta5

* [VLESS ಸರ್ವರ್](/configuration/inbound/vless/) ಮತ್ತು [vision](/configuration/outbound/vless#flow) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* [reality TLS](/configuration/shared/tls/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಖಾಸಗಿ ವಿಳಾಸ ಹೊಂದಾಣಿಕೆ ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1.6

* VMess ವಿನಂತಿಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* Linux ನಲ್ಲಿ IPv6 ಮರುನಿರ್ದೇಶನ ಸರಿಪಡಿಸಲಾಗಿದೆ
* GeoIP private ಹೊಂದಾಣಿಕೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Hysteria UDP ಸಂದೇಶ ಪಾರ್ಸಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* SOCKS ಸಂಪರ್ಕ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸಕ್ರಿಯವಾಗಿದ್ದರೆ VMess ಹೆಡರ್ ರಕ್ಷಣೆಯನ್ನು ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಲಾಗುತ್ತದೆ
* QUIC v2 ಆವೃತ್ತಿ ಸಂಖ್ಯೆ ಮತ್ತು ಆರಂಭಿಕ ಸಾಲ್ಟ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.2-beta4

* [NTP ಸೇವೆಯನ್ನು](/configuration/ntp/) ಸೇರಿಸಲಾಗಿದೆ
* ShadowTLS ಗೆ ಹಲವು ಸರ್ವರ್ ಹೆಸರುಗಳ ಮತ್ತು ಬಹುಬಳಕೆದಾರ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ShadowTLS v3 ಗೆ ಕಟ್ಟುನಿಟ್ಟಿನ ಮೋಡ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ShadowTLS v3 ಗೆ uTLS ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ

#### 1.2-beta3

* QUIC v2 ಆವೃತ್ತಿ ಸಂಖ್ಯೆ ಮತ್ತು ಆರಂಭಿಕ ಸಾಲ್ಟ್ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* ShadowTLS v3 ಅನುಷ್ಠಾನ ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.2-beta2

* [ShadowTLS ಪ್ರೋಟೋಕಾಲ್ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ಸೇರಿಸಲಾಗಿದೆ
* V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗೆ ಫಾಲ್‌ಬ್ಯಾಕ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Hysteria UDP ಸಂದೇಶ ಪಾರ್ಸಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* SOCKS ಸಂಪರ್ಕ ಪ್ರತಿಕ್ರಿಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸಕ್ರಿಯವಾಗಿದ್ದರೆ VMess ಹೆಡರ್ ರಕ್ಷಣೆಯನ್ನು ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಲಾಗುತ್ತದೆ

#### 1.2-beta1

* [DHCP DNS ಸರ್ವರ್](/configuration/dns/server/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* SSH [ಹೋಸ್ಟ್ ಕೀ ಪರಿಶೀಲನೆಗೆ](/configuration/outbound/ssh/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* [query_type](/configuration/dns/rule/) DNS ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* V2Ray [ಬಳಕೆದಾರರ ಅಂಕಿಅಂಶಗಳ](/configuration/experimental/v2ray-api/#statsusers) API ಸೇರಿಸಲಾಗಿದೆ
* ಹೊಸ Clash DNS ಕ್ವೆರಿ API ಸೇರಿಸಲಾಗಿದೆ
* VMess ವಿನಂತಿಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* Linux ನಲ್ಲಿ IPv6 ಮರುನಿರ್ದೇಶನ ಸರಿಪಡಿಸಲಾಗಿದೆ
* GeoIP private ಹೊಂದಾಣಿಕೆ ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1.5

* Go 1.20 ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಇನ್‌ಬೌಂಡ್‌ನ ಡೀಫಾಲ್ಟ್ DF ಮೌಲ್ಯ ಸರಿಪಡಿಸಲಾಗಿದೆ
* naive ಇನ್‌ಬೌಂಡ್‌ನ auth_user ರೂಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* gRPC lite ಹೆಡರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ರೂಟ್ ನಿಯಮಗಳಲ್ಲಿ ಡೊಮೇನ್ ಹೆಸರಿನ ದೊಡ್ಡ ಮತ್ತು ಸಣ್ಣ ಅಕ್ಷರಗಳ ವ್ಯತ್ಯಾಸವನ್ನು ಕಡೆಗಣಿಸಲಾಗುತ್ತದೆ

#### 1.1.4

* DNS ಲಾಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* h2 ಸಂಪರ್ಕವನ್ನು ಮುಚ್ಚಿದ ನಂತರವೂ ಬರೆಯುತ್ತಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಸರಳ IPv6 ವಿಳಾಸದಿಂದ UDP DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ರಚಿಸುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1.2

* HTTP ಪ್ರಾಕ್ಸಿ ದೃಢೀಕರಣ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಸ್ಟ್ರೀಮ್ ಪ್ಯಾಕೆಟ್ ಸಂಪರ್ಕದಿಂದ ಬಳಕೆದಾರರನ್ನು ಪಡೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* DNS ಪ್ರತಿಕ್ರಿಯೆಯ TTL ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಪ್ಯಾಕೆಟ್ ಸಂಪರ್ಕ ಓವರ್‌ರೈಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಸಿಸ್ಟಂ ಪ್ರಾಕ್ಸಿ ಬೈಪಾಸ್ ಪಟ್ಟಿಯನ್ನು ಬದಲಿಸದೆ ಉಳಿಸಲಾಗುತ್ತದೆ
* DNS ಲಾಗ್ ಸುಧಾರಿಸಲಾಗಿದೆ

#### 1.1.1

* ACME ಕಾನ್ಫಿಗರೇಶನ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* VMess ಪ್ಯಾಕೆಟ್ ಸಂಪರ್ಕ ಸರಿಪಡಿಸಲಾಗಿದೆ
* quic-go ನಲ್ಲಿ DF ಸೆಟ್ ಮಾಡುವಾಗಿನ ದೋಷ ಸಂದೇಶವನ್ನು ಮರೆಮಾಡಲಾಗಿದೆ

#### 1.1

* Clash ಕ್ಯಾಶ್ ಮುಚ್ಚುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

1.0 ರಿಂದೀಚಿನ ಪ್ರಮುಖ ಬದಲಾವಣೆಗಳು:

* Android VPNService ಜೊತೆ ಬಳಸಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* WireGuard ಔಟ್‌ಬೌಂಡ್‌ಗೆ tun ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಸಿಸ್ಟಂ tun ಸ್ಟ್ಯಾಕ್ ಸೇರಿಸಲಾಗಿದೆ
* ಕಾನ್ಫಿಗರೇಶನ್‌ಗಾಗಿ ಕಾಮೆಂಟ್ ಫಿಲ್ಟರ್ ಸೇರಿಸಲಾಗಿದೆ
* ಐಚ್ಛಿಕ ಪ್ರಾಕ್ಸಿ ಪ್ರೋಟೋಕಾಲ್ ಹೆಡರ್ ಅನುಮತಿಸಲು ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* Clash ಮೋಡ್ ಮತ್ತು ಸ್ಥಿತಿ ಉಳಿಸಿಕೊಳ್ಳಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಔಟ್‌ಬೌಂಡ್ TLS ಆಯ್ಕೆಗಳಿಗೆ TLS ECH ಮತ್ತು uTLS ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಆಂತರಿಕ simple-obfs ಮತ್ತು v2ray-plugin ಸೇರಿಸಲಾಗಿದೆ
* ShadowsocksR ಔಟ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ
* VLESS ಔಟ್‌ಬೌಂಡ್ ಮತ್ತು XUDP ಸೇರಿಸಲಾಗಿದೆ
* Hysteria TCP ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಪ್ರತಿಕ್ರಿಯೆಗಾಗಿ ಕಾಯುವುದನ್ನು ನಿಲ್ಲಿಸಲಾಗಿದೆ
* ಎಲ್ಲ ಇನ್‌ಬೌಂಡ್‌ಗಳಿಗೆ V2Ray mux ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* VMess ಗೆ XUDP ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* WebSocket ರೈಟರ್ ಸುಧಾರಿಸಲಾಗಿದೆ
* TProxy ಯಲ್ಲಿ ಮರಳಿ ಬರೆಯುವ ವಿಧಾನವನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* Windows ನ ಸಾಮಾನ್ಯ ಬಹು ನೆಟ್‌ವರ್ಕ್ DNS ರೆಸಲ್ಯೂಶನ್ ನಡವಳಿಕೆಯಿಂದ ಉಂಟಾಗುತ್ತಿದ್ದ DNS ಸೋರಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* sniff_timeout ಲಿಸನ್ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* tun ಗೆ ಕಸ್ಟಮ್ ರೂಟ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* WireGuard ನ ಕಾಯ್ದಿರಿಸಿದ ಬೈಟ್‌ಗಳನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಲು ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* bind_address ಅನ್ನು IPv4 ಮತ್ತು IPv6 ಗೆ ಪ್ರತ್ಯೇಕಿಸಲಾಗಿದೆ
* ShadowTLS v1 ಮತ್ತು v2 ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ

#### 1.1-rc1

* h2 ಸರ್ವರ್‌ನ TLS ಕಾನ್ಫಿಗರೇಶನ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Shadowsocks ಬಹುಬಳಕೆದಾರ ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿ ತಪ್ಪಾದ ವಿಧಾನ ನೀಡಿದಾಗ ಉಂಟಾಗುತ್ತಿದ್ದ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* UDP ಲಿಸನ್ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* macOS ನಲ್ಲಿ ಅಮಾನ್ಯ ಪ್ಯಾಕೆಟ್ ಪರಿಶೀಲನೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta18

* ShadowTLS ಸರ್ವರ್‌ನ ಸಕ್ರಿಯ ಪ್ರೋಬ್ ವಿರುದ್ಧದ ರಕ್ಷಣೆಯನ್ನು ಬಲಪಡಿಸಲಾಗಿದೆ **1**

**1**:

`fallback_after` ಆಯ್ಕೆಯನ್ನು ತೆಗೆದುಹಾಕಲಾಗಿದೆ.

#### 1.1-beta17

* ShadowTLS ಸರ್ವರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ.

#### 1.0.7

* ‌ನಲ್ಲಿನ/h2 ನ ಹೊಸ ಸಮಯಮಿತಿಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ನಕಲು ಪೈಪ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* xplus ಪ್ಯಾಕೆಟ್ ಡೀಕ್ರಿಪ್ಶನ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* macOS Ventura ನಲ್ಲಿ ಪ್ರಕ್ರಿಯೆ ಹೆಸರಿನ ಹೊಂದಾಣಿಕೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* smux ಕೀಪ್‌ಅಲೈವ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* VMess ವಿನಂತಿಯ ಬಫರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* h2c ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Tor GeoIP ಸರಿಪಡಿಸಲಾಗಿದೆ
* mux ಕ್ಲೈಂಟ್‌ನ UDP ಸಂಪರ್ಕವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಡೀಫಾಲ್ಟ್ DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಕಾರ್ಯತಂತ್ರ ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta16

* ShadowTLS ಸರ್ವರ್ ಸುಧಾರಿಸಲಾಗಿದೆ
* ಡೀಫಾಲ್ಟ್ DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಕಾರ್ಯತಂತ್ರ ಸರಿಪಡಿಸಲಾಗಿದೆ
* uTLS ಅನ್ನು v1.2.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.1-beta15

* ‌ನಲ್ಲಿನ/h2 ನ ಹೊಸ ಸಮಯಮಿತಿಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* mux ಕ್ಲೈಂಟ್‌ನ UDP ಸಂಪರ್ಕವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* DNS ಬಫರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* QUIC DNS ಮರುಪ್ರಯತ್ನ ಸರಿಪಡಿಸಲಾಗಿದೆ
* TLS ಕಾನ್ಫಿಗರೇಶನ್ ರಚನೆಯ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* WebSocket ALPN ಸರಿಪಡಿಸಲಾಗಿದೆ
* Tor GeoIP ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta14

* Hysteria ಇನ್‌ಬೌಂಡ್‌ಗೆ ಬಹುಬಳಕೆದಾರ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಪ್ರಮಾಣಿತ gRPC ಗೆ ಕಸ್ಟಮ್ TLS ಕ್ಲೈಂಟ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* smux ಕೀಪ್‌ಅಲೈವ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* VMess ವಿನಂತಿಯ ಬಫರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಡೀಫಾಲ್ಟ್ ಸ್ಥಳೀಯ DNS ಸರ್ವರ್ ನಡವಳಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* h2c ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ

*1*:

`auth` ಮತ್ತು `auth_str` ಕ್ಷೇತ್ರಗಳ ಬದಲು `users` ಕ್ಷೇತ್ರ ಬಳಸಲಾಗಿದೆ.

#### 1.1-beta13

* WireGuard ಔಟ್‌ಬೌಂಡ್‌ಗೆ ವರ್ಕರ್‌ಗಳ ಸಂಖ್ಯೆ ಕಸ್ಟಮೈಸ್ ಮಾಡುವ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* bind_address ಅನ್ನು IPv4 ಮತ್ತು IPv6 ಗೆ ಪ್ರತ್ಯೇಕಿಸಲಾಗಿದೆ
* WFP ನಿರ್ವಹಣೆಯನ್ನು ಕಟ್ಟುನಿಟ್ಟಿನ ರೂಟಿಂಗ್‌ಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ
* WireGuard ಔಟ್‌ಬೌಂಡ್ ಮುಚ್ಚುವಾಗ ಉಂಟಾಗುತ್ತಿದ್ದ ಪ್ಯಾನಿಕ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* macOS Ventura ನಲ್ಲಿ ಪ್ರಕ್ರಿಯೆ ಹೆಸರಿನ ಹೊಂದಾಣಿಕೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* QUIC ಸಂಪರ್ಕ ವಲಸೆಯನ್ನು @HyNetwork ಅವರು ಸರಿಪಡಿಸಿದ್ದಾರೆ
* QUIC ಕ್ಲೈಂಟ್ SNI ನಿರ್ವಹಣೆಯನ್ನು @HyNetwork ಅವರು ಸರಿಪಡಿಸಿದ್ದಾರೆ

#### 1.1-beta12

* uTLS ಕಾನ್ಫಿಗರೇಶನ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* quic-go ಅನ್ನು v0.30.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* cloudflare-tls ಅನ್ನು go1.18.7 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.1-beta11

* WireGuard ನ ಕಾಯ್ದಿರಿಸಿದ ಬೈಟ್‌ಗಳನ್ನು ಕಸ್ಟಮೈಸ್ ಮಾಡಲು ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* ShadowTLS v2 ಸರಿಪಡಿಸಲಾಗಿದೆ
* h3 DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ನಕಲು ಪೈಪ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* xplus ಪ್ಯಾಕೆಟ್ ಡೀಕ್ರಿಪ್ಶನ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* V2Ray API ಸರಿಪಡಿಸಲಾಗಿದೆ
* ನೆಟ್‌ವರ್ಕ್ ಇಲ್ಲದಿರುವ ದೋಷ ಸಂದೇಶವನ್ನು ಮರೆಮಾಡಲಾಗಿದೆ
* ಸ್ಥಳೀಯ DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸುಧಾರಿಸಲಾಗಿದೆ

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) ಲಿಸನ್ ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* tun ಗೆ [ಕಸ್ಟಮ್ ರೂಟ್](/configuration/inbound/tun#inet4_route_address) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಇಂಟರ್‌ಫೇಸ್ ಮಾನಿಟರ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* WebSocket ಹೆಡ್‌ರೂಮ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* uTLS ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* SSH ಔಟ್‌ಬೌಂಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ತುಂಡುಗಳಾದ QUIC ClientHello ಗುರುತಿಸುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Hysteria ಗಾಗಿ DF ಸರಿಪಡಿಸಲಾಗಿದೆ
* naive ಓವರ್‌ಫ್ಲೋ ಸರಿಪಡಿಸಲಾಗಿದೆ
* UDP ಸಂಪರ್ಕ ಸ್ಥಾಪಿಸುವ ಮೊದಲು ಗಮ್ಯಸ್ಥಾನ ಪರಿಶೀಲಿಸಲಾಗುತ್ತದೆ
* uTLS ಅನ್ನು v1.1.5 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* tfo-go ಅನ್ನು v2.0.2 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* fsnotify ಅನ್ನು v1.6.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ
* grpc ಅನ್ನು v1.50.1 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

*1*:

Windows ನಲ್ಲಿ `strict_route` ತೆಗೆದುಹಾಕಲಾಗಿದೆ.

#### 1.0.6

* SSH ಔಟ್‌ಬೌಂಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ತುಂಡುಗಳಾದ QUIC ClientHello ಗುರುತಿಸುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* naive ಓವರ್‌ಫ್ಲೋ ಸರಿಪಡಿಸಲಾಗಿದೆ
* UDP ಸಂಪರ್ಕ ಸ್ಥಾಪಿಸುವ ಮೊದಲು ಗಮ್ಯಸ್ಥಾನ ಪರಿಶೀಲಿಸಲಾಗುತ್ತದೆ

#### 1.1-beta9

* Windows ರೂಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ **1**
* [V2Ray ಅಂಕಿಅಂಶಗಳ API](/configuration/experimental/v2ray-api/) ಸೇರಿಸಲಾಗಿದೆ
* ShadowTLS v2 ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* ದೋಷ ಪರಿಹಾರಗಳು ಮತ್ತು ಸುಧಾರಣೆಗಳು

**1**:

* Windows ನ [ಸಾಮಾನ್ಯ ಬಹು ನೆಟ್‌ವರ್ಕ್ DNS ರೆಸಲ್ಯೂಶನ್ ನಡವಳಿಕೆಯಿಂದ](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) ಉಂಟಾಗುತ್ತಿದ್ದ DNS ಸೋರಿಕೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಆರಂಭಿಸುವಾಗ ಮತ್ತು ಮುಚ್ಚುವಾಗ Windows DNS ಕ್ಯಾಶ್ ತೆರವುಗೊಳಿಸಲಾಗುತ್ತದೆ

**2**:

[ShadowTLS ಇನ್‌ಬೌಂಡ್](/configuration/inbound/shadowtls#version) ಮತ್ತು [ShadowTLS ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/shadowtls#version) ನೋಡಿ

#### 1.1-beta8

* ಮುಚ್ಚುವಾಗ ಉಂಟಾಗುತ್ತಿದ್ದ ಸೋರಿಕೆಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* WebSocket ರೈಟರ್ ಸುಧಾರಿಸಲಾಗಿದೆ
* TProxy ಯಲ್ಲಿ ಮರಳಿ ಬರೆಯುವ ವಿಧಾನವನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* 4in6 ಸಂಸ್ಕರಣೆಯನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ
* Shadowsocks ಪ್ಲಗಿನ್‌ಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸಂಪರ್ಕದಲ್ಲಿ ಮೂಲ ವಿಳಾಸ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* FQDN ಬಳಸುವ SOCKS5 ಔಟ್‌ಬೌಂಡ್ ಸಂಪರ್ಕ ಸರಿಪಡಿಸಲಾಗಿದೆ
* grpc-go ನಿಂದ ಮೂಲ ವಿಳಾಸವನ್ನು ಓದುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.0.5

* ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್ ಸಂಪರ್ಕದಲ್ಲಿ ಮೂಲ ವಿಳಾಸ ಇಲ್ಲದಿದ್ದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* FQDN ಬಳಸುವ SOCKS5 ಔಟ್‌ಬೌಂಡ್ ಸಂಪರ್ಕ ಸರಿಪಡಿಸಲಾಗಿದೆ
* grpc-go ನಿಂದ ಮೂಲ ವಿಳಾಸವನ್ನು ಓದುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta7

* VMess ಇನ್‌ಬೌಂಡ್‌ಗೆ V2Ray mux ಮತ್ತು XUDP ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* VMess ಔಟ್‌ಬೌಂಡ್‌ಗೆ XUDP ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* direct ಔಟ್‌ಬೌಂಡ್‌ನಲ್ಲಿ DF ಅನ್ನು ಡೀಫಾಲ್ಟ್ ಆಗಿ ನಿಷ್ಕ್ರಿಯಗೊಳಿಸಲಾಗಿದೆ
* 1.1-beta6 ರಲ್ಲಿನ ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta6

* [URLTest ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/urltest/) ಸೇರಿಸಲಾಗಿದೆ
* 1.1-beta5 ರಲ್ಲಿನ ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta5

* version ಆಜ್ಞೆಯಲ್ಲಿ ಟ್ಯಾಗ್‌ಗಳನ್ನು ಮುದ್ರಿಸಲಾಗುತ್ತದೆ
* Clash hello ಅನ್ನು ಬಾಹ್ಯ UI ಗೆ ಮರುನಿರ್ದೇಶಿಸಲಾಗಿದೆ
* ShadowsocksR ಅನುಷ್ಠಾನವನ್ನು Clash ಗೆ ವರ್ಗಾಯಿಸಲಾಗಿದೆ
* gVisor ಅನ್ನು ಐಚ್ಛಿಕಗೊಳಿಸಲಾಗಿದೆ **1**
* miekg/dns ಬಳಸುವಂತೆ ಮರುರಚಿಸಲಾಗಿದೆ
* ಬೈಂಡ್ ನಿಯಂತ್ರಣವನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ
* go1.18 ಜೊತೆಗಿನ ಬಿಲ್ಡ್ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Clash store-selected ಸರಿಪಡಿಸಲಾಗಿದೆ
* gRPC ಸಂಪರ್ಕ ಮುಚ್ಚುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಪೋರ್ಟ್ ನಿಯಮ ಹೊಂದಾಣಿಕೆ ತರ್ಕ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Clash API ಪ್ರಾಕ್ಸಿ ಪ್ರಕಾರ ಸರಿಪಡಿಸಲಾಗಿದೆ

*1*:

`no_gvisor` ಬಿಲ್ಡ್ ಟ್ಯಾಗ್ ಬದಲು `with_gvisor` ಬಳಸಲಾಗಿದೆ.

ಡೀಫಾಲ್ಟ್ tun ಸ್ಟ್ಯಾಕ್ ಅನ್ನು system ಗೆ ಬದಲಾಯಿಸಲಾಗಿದೆ.

#### 1.0.4

* gRPC ಸಂಪರ್ಕ ಮುಚ್ಚುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಪೋರ್ಟ್ ನಿಯಮ ಹೊಂದಾಣಿಕೆ ತರ್ಕ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Clash API ಪ್ರಾಕ್ಸಿ ಪ್ರಕಾರ ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta4

* ಆಂತರಿಕ simple-obfs ಮತ್ತು v2ray-plugin [Shadowsocks ಪ್ಲಗಿನ್‌ಗಳನ್ನು](/configuration/outbound/shadowsocks#plugin) ಸೇರಿಸಲಾಗಿದೆ
* [ShadowsocksR ಔಟ್‌ಬೌಂಡ್](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) ಸೇರಿಸಲಾಗಿದೆ
* [VLESS ಔಟ್‌ಬೌಂಡ್ ಮತ್ತು XUDP](/configuration/outbound/vless/) ಸೇರಿಸಲಾಗಿದೆ
* Hysteria TCP ಹ್ಯಾಂಡ್‌ಶೇಕ್ ಪ್ರತಿಕ್ರಿಯೆಗಾಗಿ ಕಾಯುವುದನ್ನು ನಿಲ್ಲಿಸಲಾಗಿದೆ
* SOCKS4 ಕ್ಲೈಂಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Hysteria ಇನ್‌ಬೌಂಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಏಕಕಾಲದಲ್ಲಿ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.0.3

* SOCKS4 ಕ್ಲೈಂಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Hysteria ಇನ್‌ಬೌಂಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಏಕಕಾಲದಲ್ಲಿ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta3

* HTTP/2 ಕ್ಲೈಂಟ್‌ನಲ್ಲಿ ಕಸ್ಟಮ್ TLS ಕ್ಲೈಂಟ್ ಬಳಸುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* 1.1-beta2 ರಲ್ಲಿನ ದೋಷಗಳನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta2

* Clash ಮೋಡ್ ಮತ್ತು ಸ್ಥಿತಿ ಉಳಿಸಿಕೊಳ್ಳಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* ಔಟ್‌ಬೌಂಡ್ TLS ಆಯ್ಕೆಗಳಿಗೆ TLS ECH ಮತ್ತು uTLS ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* SOCKS4 ವಿನಂತಿ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಖಾಲಿ DNS ಫಲಿತಾಂಶ ನಿರ್ವಹಣೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

*1*:

Clash API ಮೂಲಕ ಮೋಡ್ ಬದಲಿಸಲು ಮತ್ತು `store-selected` ಗೆ ಈಗ ಬೆಂಬಲವಿದೆ. [ಪ್ರಾಯೋಗಿಕ](/configuration/experimental/) ನೋಡಿ.

*2*:

ECH (Encrypted Client Hello) ಎಂಬುದು ಕ್ಲೈಂಟ್ ತನ್ನ ClientHello ಸಂದೇಶದ ಮೊದಲ ಭಾಗವನ್ನು ಎನ್‌ಕ್ರಿಪ್ಟ್ ಮಾಡಲು ಅನುವು ಮಾಡುವ TLS ಎಕ್ಸ್‌ಟೆನ್ಶನ್. [TLS#ECH](/configuration/shared/tls/#ech-ಕ್ಷೇತ್ರಗಳು-ech-fields) ನೋಡಿ.

uTLS ಎಂಬುದು “crypto/TLS” ನ ಫೋರ್ಕ್. ಇದು ClientHello ಫಿಂಗರ್‌ಪ್ರಿಂಟಿಂಗ್ ವಿರುದ್ಧ ರಕ್ಷಣೆ ನೀಡುತ್ತದೆ. [TLS#uTLS](/configuration/shared/tls#utls) ನೋಡಿ.

#### 1.0.2

* SOCKS4 ವಿನಂತಿ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಖಾಲಿ DNS ಫಲಿತಾಂಶ ನಿರ್ವಹಣೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.1-beta1

* Android VPNService ಜೊತೆ ಬಳಸಲು ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **1**
* WireGuard ಔಟ್‌ಬೌಂಡ್‌ಗೆ tun ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ **2**
* ಸಿಸ್ಟಂ tun ಸ್ಟ್ಯಾಕ್ ಸೇರಿಸಲಾಗಿದೆ **3**
* ಕಾನ್ಫಿಗರೇಶನ್‌ಗಾಗಿ ಕಾಮೆಂಟ್ ಫಿಲ್ಟರ್ ಸೇರಿಸಲಾಗಿದೆ **4**
* ಐಚ್ಛಿಕ ಪ್ರಾಕ್ಸಿ ಪ್ರೋಟೋಕಾಲ್ ಹೆಡರ್ ಅನುಮತಿಸಲು ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* smux ಗೆ ಸಂಪರ್ಕ ಭಾಗಶಃ ಮುಚ್ಚುವ ಸೌಲಭ್ಯ ಸೇರಿಸಲಾಗಿದೆ
* UDP DF ಅನ್ನು ಡೀಫಾಲ್ಟ್ ಆಗಿ ಸೆಟ್ ಮಾಡಲಾಗಿದೆ **5**
* ಡೀಫಾಲ್ಟ್ tun MTU ಅನ್ನು 9000 ಕ್ಕೆ ಸೆಟ್ ಮಾಡಲಾಗಿದೆ
* gVisor ಅನ್ನು 20220905.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

*1*:

ಹಿಂದಿನ ಆವೃತ್ತಿಗಳಲ್ಲಿ tun ಸಕ್ರಿಯವಾಗಿದ್ದಾಗ Android VPN ಕಾರ್ಯನಿರ್ವಹಿಸುತ್ತಿರಲಿಲ್ಲ.

VPN ಮೇಲೆ tun ಮತ್ತು tun ಮೇಲೆ VPN ಬಳಸಲು ಈಗ ಬೆಂಬಲವಿದೆ. [Tun ಇನ್‌ಬೌಂಡ್](/configuration/inbound/tun#auto_route) ನೋಡಿ.

*2*:

ಹಿಂದಿನ ಬಿಡುಗಡೆಗಳಲ್ಲಿ WireGuard ಔಟ್‌ಬೌಂಡ್ ಬೆಂಬಲ ಕಡಿಮೆ ಕಾರ್ಯಕ್ಷಮತೆಯ gVisor ವರ್ಚುವಲ್ ಇಂಟರ್‌ಫೇಸ್ ಅನ್ನು ಅವಲಂಬಿಸಿತ್ತು.

ಸ್ವಯಂಚಾಲಿತ ಸಿಸ್ಟಂ ಇಂಟರ್‌ಫೇಸ್ ಬೆಂಬಲ ಒದಗಿಸುವ ಮೂಲಕ ಇದು wireguard-go ಗೆ ಸಮಾನವಾದ ಕಾರ್ಯಕ್ಷಮತೆ ನೀಡುತ್ತದೆ.

*3*:

ಇದು gVisor ಮೇಲೆ ಅವಲಂಬಿತವಾಗಿಲ್ಲ ಮತ್ತು ಕೆಲವು ಸಂದರ್ಭಗಳಲ್ಲಿ ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆ ನೀಡುತ್ತದೆ.

ಇದರ ಹೊಂದಾಣಿಕೆ ಕಡಿಮೆ. ಕೆಲವು ಪರಿಸರಗಳಲ್ಲಿ ಲಭ್ಯವಿಲ್ಲದಿರಬಹುದು.

*4*:

ಕಾಮೆಂಟ್‌ಗಳಿರುವ JSON ಕಾನ್ಫಿಗರೇಶನ್ ಫೈಲ್‌ಗಳಿಗೆ ಈಗ ಬೆಂಬಲವಿದೆ.

*5*:

UDP ಫ್ರಾಗ್ಮೆಂಟೇಶನ್ ಅನ್ನು ಈಗ ಡೀಫಾಲ್ಟ್ ಆಗಿ ನಿರ್ಬಂಧಿಸಲಾಗುತ್ತದೆ.

shadowsocks-libev, shadowsocks-rust ಮತ್ತು quic-go ಸೇರಿದಂತೆ ಎಲ್ಲವೂ ಡೀಫಾಲ್ಟ್ ಆಗಿ ವಿಭಜನೆಯನ್ನು ನಿಷ್ಕ್ರಿಯಗೊಳಿಸುತ್ತವೆ.

[ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial#udp_fragment) ಮತ್ತು [ಲಿಸನ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/listen#udp_fragment) ನೋಡಿ.

#### 1.0.1

* ip_cidr ನಲ್ಲಿ 4in6 ವಿಳಾಸ ಹೊಂದಾಣಿಕೆ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Clash API ಲಾಗ್ ಮಟ್ಟದ ಫಾರ್ಮ್ಯಾಟ್ ದೋಷ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Clash API ಯಲ್ಲಿ ಅಜ್ಞಾತ ಪ್ರಾಕ್ಸಿ ಪ್ರಕಾರದ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.0

* WireGuard ಮರುಸಂಪರ್ಕವನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* naive ಇನ್‌ಬೌಂಡ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* JSON ಫಾರ್ಮ್ಯಾಟ್ ದೋಷ ಸಂದೇಶ ಸರಿಪಡಿಸಲಾಗಿದೆ
* VMess ಮುಕ್ತಾಯ ಸಂಕೇತದ ನಿರ್ವಹಣೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Hysteria ಸ್ಟ್ರೀಮ್ ದೋಷ ಸರಿಪಡಿಸಲಾಗಿದೆ
* proxyproto ವಿಫಲವಾದಾಗ ಲಿಸನರ್ ಮುಚ್ಚುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.0-rc1

* ಲಾಗ್ ಸಮಯಮುದ್ರೆ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಶೂನ್ಯ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* direct ಔಟ್‌ಬೌಂಡ್‌ನಲ್ಲಿ ಸಮಾನಾಂತರ ಡಯಲಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Trojan UDP ಗೆ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* DNS ರೂಟಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Geosite ಗೆ ಗುಣಲಕ್ಷಣಗಳ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* [ಡಯಲ್ ಕ್ಷೇತ್ರಗಳು](/configuration/shared/dial/) ಕುರಿತ ದಾಖಲಾತಿಯನ್ನು ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

#### 1.0-beta3

* [ಸರಪಳಿಯಂತೆ ಜೋಡಿಸಿದ ಇನ್‌ಬೌಂಡ್](/configuration/shared/listen#detour) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* process_path ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* macOS ಗೆ ಮರುನಿರ್ದೇಶನ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ShadowTLS [ಇನ್‌ಬೌಂಡ್](/configuration/inbound/shadowtls/), [ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/shadowtls/) ಮತ್ತು [ಉದಾಹರಣೆಗಳನ್ನು](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) ಸೇರಿಸಲಾಗಿದೆ
* ಮಾಲೀಕರಲ್ಲದ ಬಳಕೆದಾರರ Android ಪ್ಯಾಕೇಜ್ ಹುಡುಕಾಟ ಸರಿಪಡಿಸಲಾಗಿದೆ
* socksaddr ಪ್ರಕಾರದ ಷರತ್ತು ಸರಿಪಡಿಸಲಾಗಿದೆ
* smux ಸೆಷನ್ ಸ್ಥಿತಿ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಇನ್‌ಬೌಂಡ್ ಮತ್ತು ಔಟ್‌ಬೌಂಡ್ ದಾಖಲಾತಿಯನ್ನು ಮರುರಚಿಸಲಾಗಿದೆ
* ಸಣ್ಣ ದೋಷ ಪರಿಹಾರಗಳು

#### 1.0-beta2

* [Tun ಇನ್‌ಬೌಂಡ್](/configuration/inbound/tun#strict_route) ಗೆ strict_route ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* [VMess ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/vmess/#packet_encoding) ಗೆ packetaddr ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಉತ್ತಮ ಕಾರ್ಯಕ್ಷಮತೆ ನೀಡುವ ಪರ್ಯಾಯ gRPC ಅನುಷ್ಠಾನ ಸೇರಿಸಲಾಗಿದೆ
* [Docker ಇಮೇಜ್](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) ಸೇರಿಸಲಾಗಿದೆ
* ಸ್ನಿಫಿಂಗ್ ವೇಳೆ ಗಮ್ಯಸ್ಥಾನ ಬದಲಿಸುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

#### 1.0-beta1

* ಮೊದಲ ಬಿಡುಗಡೆ

##### 2022/08/26

* Linux ನಲ್ಲಿ IPv6 ರೂಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* DNS ಸಂದೇಶ ಓದುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

##### 2022/08/25

* TLS ಸಕ್ರಿಯವಾಗಿದ್ದರೆ VMess auto ಬದಲು zero ಬಳಸುವಂತೆ ಮಾಡಲಾಗಿದೆ
* ALPN ಗಾಗಿ Trojan ಫಾಲ್‌ಬ್ಯಾಕ್ ಸೇರಿಸಲಾಗಿದೆ
* ip_cidr ನಿಯಮ ಸುಧಾರಿಸಲಾಗಿದೆ
* bind_address ಫಾರ್ಮ್ಯಾಟ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಸಂಕುಚಿತ ಪ್ರತಿಕ್ರಿಯೆಯೊಂದಿಗೆ HTTP ಪ್ರಾಕ್ಸಿ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಸಂಪರ್ಕಗಳ ರೂಟಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ

##### 2022/08/24

* naive ಪ್ಯಾಡಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Unix ಹುಡುಕಾಟದ ಮಾರ್ಗ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಡ್ಯೂಪ್ಲೆಕ್ಸ್ ಅಲ್ಲದ ಸಂಪರ್ಕಗಳನ್ನು ಮುಚ್ಚುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ACME EAB ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Windows ನಲ್ಲಿ ಅವಧಿಗೂ ಮುನ್ನ ಮುಚ್ಚುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಿ ಎಲ್ಲ ದೋಷಗಳನ್ನೂ ಹಿಡಿಯುವಂತೆ ಮಾಡಲಾಗಿದೆ
* ದಾಖಲಾತಿಯ ಮೊದಲ zh-CN ಅನುವಾದ

##### 2022/08/23

* VMess ಮತ್ತು Trojan ಗೆ [V2Ray ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್](/configuration/shared/v2ray-transport/) ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* Naive ಇನ್‌ಬೌಂಡ್‌ನಲ್ಲಿ ಸರಳ HTTP ವಿನಂತಿಗಳಿಗೆ ಅವಕಾಶ ನೀಡಲಾಗಿದೆ (ಈಗ nginx ಜೊತೆಗೆ ಬಳಸಬಹುದು)
* ಪ್ರಾಕ್ಸಿ ಪ್ರೋಟೋಕಾಲ್ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ
* ಆರಂಭದ ನಂತರ ಮೆಮೊರಿ ಬಿಡುಗಡೆ ಮಾಡಲಾಗುತ್ತದೆ
* HTTP ವಿನಂತಿಗಳಲ್ಲಿ X-Forward-For ಪಾರ್ಸ್ ಮಾಡಲಾಗುತ್ತದೆ
* SIGHUP ಸಂಕೇತ ನಿರ್ವಹಿಸಲಾಗುತ್ತದೆ

##### 2022/08/22

* ಪ್ರತಿ [DNS ಸರ್ವರ್](/configuration/dns/server/) ಗೂ ಕಾರ್ಯತಂತ್ರದ ಸೆಟ್ಟಿಂಗ್ ಸೇರಿಸಲಾಗಿದೆ
* ಔಟ್‌ಬೌಂಡ್ ಆಯ್ಕೆಗಳಿಗೆ ಬೈಂಡ್ ವಿಳಾಸ ಸೇರಿಸಲಾಗಿದೆ

##### 2022/08/21

* [Tor ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/tor/) ಸೇರಿಸಲಾಗಿದೆ
* [SSH ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/ssh/) ಸೇರಿಸಲಾಗಿದೆ

##### 2022/08/20

* FQDN ಒಳಗೆ IP ಇರುವ socksaddr ಅನ್ನು ಅನ್‌ರ್ಯಾಪ್ ಮಾಡಲು ಪ್ರಯತ್ನಿಸಲಾಗುತ್ತದೆ
* Android 12 ರಲ್ಲಿ ಪ್ಯಾಕೇಜ್‌ಗಳನ್ನು ಓದುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಕೆಲವು Android ಸಾಧನಗಳಲ್ಲಿ ರೂಟಿಂಗ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Linux ಪ್ರಕ್ರಿಯೆ ಹುಡುಕಾಟ ಸುಧಾರಿಸಲಾಗಿದೆ
* SOCKS5 ಬಳಕೆದಾರ ಹೆಸರು ಮತ್ತು ಪಾಸ್‌ವರ್ಡ್ ದೃಢೀಕರಣ ವಿನಂತಿ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಖಾಸಗಿ ಗಮ್ಯಸ್ಥಾನ ಇರುವ ಸಂಪರ್ಕವನ್ನು ಇಂಟರ್‌ಫೇಸ್‌ಗೆ ಬೈಂಡ್ ಮಾಡುವ ಹಂತ ಬಿಟ್ಟುಬಿಡಲಾಗುತ್ತದೆ
* [Trojan ಸಂಪರ್ಕ ಫಾಲ್‌ಬ್ಯಾಕ್](/configuration/inbound/trojan#fallback) ಸೇರಿಸಲಾಗಿದೆ

##### 2022/08/19

* Hysteria [ಇನ್‌ಬೌಂಡ್](/configuration/inbound/hysteria/) ಮತ್ತು [ಔಟ್‌ಬೌಂಡ್](/configuration/outbound/hysteria/) ಸೇರಿಸಲಾಗಿದೆ
* [ACME TLS ಪ್ರಮಾಣಪತ್ರ ವಿತರಕರನ್ನು](/configuration/shared/tls/) ಸೇರಿಸಲಾಗಿದೆ
* stdin ನಿಂದ ಕಾನ್ಫಿಗರೇಶನ್ ಓದಲು ಅವಕಾಶ ನೀಡಲಾಗಿದೆ (-c stdin)
* gVisor ಅನ್ನು 20220815.0 ಗೆ ಅಪ್‌ಡೇಟ್ ಮಾಡಲಾಗಿದೆ

##### 2022/08/18

* lwIP ಸ್ಟ್ಯಾಕ್‌ನಲ್ಲಿ ಪ್ರಕ್ರಿಯೆ ಹುಡುಕುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ
* Shadowsocks ಸರ್ವರ್‌ನಲ್ಲಿ ಉಂಟಾಗುತ್ತಿದ್ದ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* Darwin tun ನಲ್ಲಿ ಉಂಟಾಗುತ್ತಿದ್ದ ಕ್ರ್ಯಾಶ್ ಸರಿಪಡಿಸಲಾಗಿದೆ
* ಫೈಲ್‌ಗೆ ಲಾಗ್ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

##### 2022/08/17

* ಅಸಿಂಕ್ರೊನಸ್ DNS ಟ್ರಾನ್ಸ್‌ಪೋರ್ಟ್‌ಗಳನ್ನು ಸುಧಾರಿಸಲಾಗಿದೆ

##### 2022/08/16

* ip_version (ರೂಟ್/DNS) ನಿಯಮದ ಅಂಶವನ್ನು ಸೇರಿಸಲಾಗಿದೆ
* [WireGuard](/configuration/outbound/wireguard/) ಔಟ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ

##### 2022/08/15

* [Tun](/configuration/inbound/tun/) ರೂಟಿಂಗ್‌ನಲ್ಲಿ uid, Android ಬಳಕೆದಾರ ಮತ್ತು ಪ್ಯಾಕೇಜ್ ನಿಯಮಗಳಿಗೆ ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ.

##### 2022/08/13

* DNS ಗೆ ಏಕಕಾಲದಲ್ಲಿ ಬರೆಯುವ ಸಮಸ್ಯೆಯನ್ನು ಸರಿಪಡಿಸಲಾಗಿದೆ

##### 2022/08/12

* ಕಾರ್ಯಕ್ಷಮತೆಯ ಸುಧಾರಣೆಗಳು
* [SOCKS](/configuration/outbound/socks/) ಔಟ್‌ಬೌಂಡ್‌ಗೆ UoT ಆಯ್ಕೆಯನ್ನು ಸೇರಿಸಲಾಗಿದೆ

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) ಔಟ್‌ಬೌಂಡ್‌ಗೆ UoT ಆಯ್ಕೆಯನ್ನು ಮತ್ತು ಎಲ್ಲ ಇನ್‌ಬೌಂಡ್‌ಗಳಿಗೆ UoT ಬೆಂಬಲ ಸೇರಿಸಲಾಗಿದೆ

##### 2022/08/10

* ಎಲ್ಲ ವೈಶಿಷ್ಟ್ಯಗಳಿರುವ [Naive](/configuration/inbound/naive/) ಇನ್‌ಬೌಂಡ್ ಸೇರಿಸಲಾಗಿದೆ
* ಡೀಫಾಲ್ಟ್ DNS ಸರ್ವರ್ ಆಯ್ಕೆಯನ್ನು iKirby ಅವರು ಸರಿಪಡಿಸಿದ್ದಾರೆ [#9]

##### 2022/08/09

ಇದಕ್ಕಿಂತ ಹಿಂದಿನ ಬದಲಾವಣೆಗಳ ಪಟ್ಟಿ ಇಲ್ಲ.

[#9]: https://github.com/SagerNet/sing-box/pull/9
