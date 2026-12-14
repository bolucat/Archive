---
title: ਤਬਦੀਲੀਆਂ ਦੀ ਸੂਚੀ
---

#### 1.15.0-beta.1

* IKEv2 ਕਲਾਇੰਟ ਅਤੇ ਸਰਵਰ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* MASQUE ਕਲਾਇੰਟ ਦੀ ਅੰਤਰ-ਕਾਰਜਸ਼ੀਲਤਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੇਂ [IKEv2 ਕਲਾਇੰਟ](/configuration/endpoint/ikev2-client/) ਅਤੇ
[IKEv2 ਸਰਵਰ](/configuration/endpoint/ikev2-server/) ਐਂਡਪੁਆਇੰਟ IKEv2/IPsec VPN ਸਮਰਥਨ ਪ੍ਰਦਾਨ ਕਰਦੇ ਹਨ।
ਨਵਾਂ [IKEv2 DNS ਸਰਵਰ](/configuration/dns/server/ikev2/) VPN ਸਰਵਰ ਵੱਲੋਂ ਪ੍ਰਦਾਨ ਕੀਤੀਆਂ DNS ਸੈਟਿੰਗਾਂ ਵਰਤਦਾ ਹੈ।

**2**:

[MASQUE ਕਲਾਇੰਟ](/configuration/endpoint/masque-client/) ਹੁਣ ਵਧੇਰੇ ਸਰਵਰਾਂ ਨਾਲ ਅਨੁਕੂਲਤਾ ਲਈ ਸਥਿਰ ਟਨਲ ਪਤਿਆਂ
ਅਤੇ ਨਵੇਂ ਪ੍ਰੋਟੋਕੋਲ ਵਿਕਲਪਾਂ ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ।

#### 1.15.0-alpha.18

* Tailscale ਐਂਡਪੁਆਇੰਟ ਲਈ ਮੁੜ-ਪ੍ਰਮਾਣਿਕਤਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਤੁਸੀਂ ਹੁਣ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ, Dashboard, ਜਾਂ `sing-box api tailscale reauthenticate` ਰਾਹੀਂ
ਲੌਗ ਆਊਟ ਕੀਤੇ ਬਿਨਾਂ [Tailscale](/configuration/endpoint/tailscale/) ਐਂਡਪੁਆਇੰਟ ਦੀ ਮੁੜ-ਪ੍ਰਮਾਣਿਕਤਾ ਕਰ ਸਕਦੇ ਹੋ।

#### 1.14.9

* iOS/tvOS: App Store ਬਿਲਡਾਂ ਵਿੱਚ `tun.loopback_address` ਨੂੰ ਰੱਦ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.17

* tailscale ਨੂੰ v1.106.3 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.8

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.16

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.15

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.14

* go1.25 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **1**
* Linux ਡੈਸਕਟਾਪ ਕਲਾਇੰਟ ਪੈਕੇਜ ਦਾ CLI ਪੈਕੇਜ ਨਾਲ ਟਕਰਾਅ ਠੀਕ ਕੀਤਾ ਗਿਆ **2**
* quic-go ਨੂੰ v0.66.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* tailscale ਨੂੰ v1.106.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.15.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.26.11 ਦੀ ਲੋੜ ਹੈ।

**2**:

Linux [ਡੈਸਕਟਾਪ ਕਲਾਇੰਟ](/clients/desktop/) (`SFL`) ਪੈਕੇਜ ਦਾ ਨਾਮ `sing-box` ਤੋਂ ਬਦਲ ਕੇ `sfl` ਕਰ ਦਿੱਤਾ ਗਿਆ ਹੈ ਅਤੇ ਇਹ ਹੁਣ
`/usr/bin/sing-box` ਇੰਸਟਾਲ ਨਹੀਂ ਕਰਦਾ। ਮੌਜੂਦਾ SFL ਵਰਤੋਂਕਾਰਾਂ ਨੂੰ ਨਵਾਂ ਪੈਕੇਜ ਇੰਸਟਾਲ ਕਰਨ ਤੋਂ ਪਹਿਲਾਂ ਇੱਕ ਵਾਰ ਪੁਰਾਣਾ `sing-box`
ਪੈਕੇਜ ਹਟਾਉਣਾ ਲਾਜ਼ਮੀ ਹੈ (`/var/lib/sing-box-daemon` ਵਿੱਚ ਡੈਮਨ ਡੇਟਾ ਸੁਰੱਖਿਅਤ ਰਹਿੰਦਾ ਹੈ)।

#### 1.14.5

* NaiveProxy ਨੂੰ 154.0.8037.49-2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* Linux ਡੈਸਕਟਾਪ ਕਲਾਇੰਟ ਪੈਕੇਜ ਦਾ CLI ਪੈਕੇਜ ਨਾਲ ਟਕਰਾਅ ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Linux [ਡੈਸਕਟਾਪ ਕਲਾਇੰਟ](/clients/desktop/) (`SFL`) ਪੈਕੇਜ ਦਾ ਨਾਮ `sing-box` ਤੋਂ ਬਦਲ ਕੇ `sfl` ਕਰ ਦਿੱਤਾ ਗਿਆ ਹੈ ਅਤੇ ਇਹ ਹੁਣ
`/usr/bin/sing-box` ਇੰਸਟਾਲ ਨਹੀਂ ਕਰਦਾ। ਮੌਜੂਦਾ SFL ਵਰਤੋਂਕਾਰਾਂ ਨੂੰ ਨਵਾਂ ਪੈਕੇਜ ਇੰਸਟਾਲ ਕਰਨ ਤੋਂ ਪਹਿਲਾਂ ਇੱਕ ਵਾਰ ਪੁਰਾਣਾ `sing-box`
ਪੈਕੇਜ ਹਟਾਉਣਾ ਲਾਜ਼ਮੀ ਹੈ (`/var/lib/sing-box-daemon` ਵਿੱਚ ਡੈਮਨ ਡੇਟਾ ਸੁਰੱਖਿਅਤ ਰਹਿੰਦਾ ਹੈ)।

#### 1.15.0-alpha.13

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.12

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.10

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.9

* NaiveProxy ਨੂੰ 154.0.8037.49-2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.8

* `dns_server_address` ਅਤੇ `dns_search_domain` ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਉਹਨਾਂ ਸਰਵਰ ਪਤਿਆਂ ਅਤੇ ਖੋਜ ਡੋਮੇਨਾਂ ਨਾਲ ਮੇਲ ਕਰੋ ਜੋ DNS ਸਰਵਰ ਸਿਸਟਮ, DHCP ਜਾਂ VPN ਤੋਂ ਪ੍ਰਾਪਤ ਕਰਦੇ ਹਨ।

[ਰੂਟ ਨਿਯਮ](/configuration/route/rule/#dns_server_address) ਅਤੇ
[DNS ਨਿਯਮ](/configuration/dns/rule/#dns_server_address) ਦੇਖੋ।

#### 1.14.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.7

* MASQUE ਕਲਾਇੰਟ ਅਤੇ ਸਰਵਰ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* HTTP ਪ੍ਰੌਕਸੀ ਲਈ HTTP/2, HTTP/3 ਅਤੇ UDP ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* TLS ਲਈ ਪੂਰੇ ਸਰਟੀਫ਼ਿਕੇਟ ਦੀ ਪਿਨਿੰਗ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੇਂ [MASQUE ਕਲਾਇੰਟ](/configuration/endpoint/masque-client/) ਅਤੇ
[MASQUE ਸਰਵਰ](/configuration/endpoint/masque-server/) ਐਂਡਪੁਆਇੰਟ HTTP (CONNECT-IP) ਉੱਤੇ IP ਪ੍ਰੌਕਸੀਇੰਗ
ਪ੍ਰਦਾਨ ਕਰਦੇ ਹਨ, ਜੋ HTTP/1.1, HTTP/2 ਅਤੇ HTTP/3, ਪਤਾ ਨਿਰਧਾਰਨ ਅਤੇ ਰੂਟ ਇਸ਼ਤਿਹਾਰ ਦਾ ਸਮਰਥਨ ਕਰਦੇ ਹਨ।
ਇਹ ਅੰਦਰੂਨੀ ਨੈੱਟਵਰਕ ਸਟੈਕ ਜਾਂ ਸਿਸਟਮ TUN ਇੰਟਰਫ਼ੇਸ ਵਰਤ ਸਕਦੇ ਹਨ।

**2**:

HTTP ਪ੍ਰੌਕਸੀ ਲਾਗੂਕਰਨ ਨੂੰ ਦੁਬਾਰਾ ਲਿਖਿਆ ਗਿਆ ਹੈ, ਜਿਸ ਨਾਲ HTTP ਇਨਬਾਊਂਡਾਂ ਅਤੇ ਆਊਟਬਾਊਂਡਾਂ ਵਿੱਚ
CONNECT-UDP ਰਾਹੀਂ HTTP/2, HTTP/3 ਅਤੇ UDP ਪ੍ਰੌਕਸੀਇੰਗ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ ਹੈ।

HTTP ਆਊਟਬਾਊਂਡ ਹੁਣ HTTP/1.1 'ਤੇ ਆਟੋਮੈਟਿਕ ਫ਼ਾਲਬੈਕ ਦੇ ਨਾਲ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ HTTP/2 ਵਰਤਦੇ ਹਨ।
`path` ਜਾਂ `Host` ਹੈਡਰ ਵਰਤਣ ਵਾਲੀਆਂ ਸੰਰਚਨਾਵਾਂ HTTP/1.1 ਦੀ ਵਰਤੋਂ ਜਾਰੀ ਰੱਖਦੀਆਂ ਹਨ। `version` ਵਿਕਲਪ ਰਾਹੀਂ HTTP/3 ਸਮਰੱਥ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

"MASQUE VPN" ਸ਼ਬਦ ਆਮ ਤੌਰ 'ਤੇ CONNECT-IP ਨੂੰ ਦਰਸਾਉਂਦਾ ਹੈ, ਨਾ ਕਿ CONNECT ਅਤੇ CONNECT-UDP ਦੇ ਸੁਮੇਲ ਨੂੰ,
ਜੋ HTTP ਪ੍ਰੌਕਸੀਇੰਗ ਵਿੱਚ ਇੱਕ ਸੁਧਾਰ ਹੈ। CONNECT-UDP ਅਤੇ CONNECT-IP ਨੂੰ IETF ਵਿੱਚ ਸਾਂਝੇ ਤੌਰ 'ਤੇ
[MASQUE](https://datatracker.ietf.org/wg/masque/about/) ਕਿਹਾ ਜਾਂਦਾ ਹੈ; TCP ਪ੍ਰੌਕਸੀਇੰਗ ਲਈ ਰਵਾਇਤੀ CONNECT
ਢੰਗ ਆਪਣੇ ਆਪ ਵਿੱਚ MASQUE ਪ੍ਰੋਟੋਕੋਲ ਨਹੀਂ ਹੈ।

[HTTP ਇਨਬਾਊਂਡ](/configuration/inbound/http/) ਅਤੇ [HTTP ਆਊਟਬਾਊਂਡ](/configuration/outbound/http/) ਦੇਖੋ।

**3**:

ਨਵੇਂ `certificate_sha256` ਅਤੇ `client_certificate_sha256` TLS ਵਿਕਲਪ ਪੂਰੇ ਸਰਟੀਫ਼ਿਕੇਟ ਦੇ SHA-256 ਹੈਸ਼ ਨੂੰ
ਪਿਨ ਕਰਦੇ ਹਨ, ਜੋ ਮੌਜੂਦਾ ਪਬਲਿਕ ਕੀ ਪਿਨਿੰਗ ਵਿਕਲਪਾਂ ਦੇ ਪੂਰਕ ਹਨ।

[TLS](/configuration/shared/tls/) ਦੇਖੋ।

#### 1.15.0-alpha.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.5

* Tailcat ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Tailcat](https://github.com/tailscale/tailcat) Tailscale ਦਾ ਕੰਟਰੋਲ ਪਲੇਨ ਤੋਂ ਬਿਨਾਂ ਡੇਟਾ ਪਲੇਨ ਹੈ:
NAT ਟ੍ਰੈਵਰਸਲ ਦੇ ਨਾਲ, DERP ਰਾਹੀਂ ਬੂਟਸਟ੍ਰੈਪ ਕੀਤੇ ਪੁਆਇੰਟ-ਟੂ-ਪੁਆਇੰਟ WireGuard ਟਨਲ।

[Tailcat ਇਨਬਾਊਂਡ](/configuration/inbound/tailcat/) ਅਤੇ [Tailcat ਆਊਟਬਾਊਂਡ](/configuration/outbound/tailcat/) ਦੇਖੋ।

DERP ਸੇਵਾ ਨਵੇਂ `verify_client_inbound` ਅਤੇ `verify_client_key` ਵਿਕਲਪਾਂ ਨਾਲ Tailcat ਕਲਾਇੰਟਾਂ ਦੀ ਪੁਸ਼ਟੀ ਕਰ ਸਕਦੀ ਹੈ,
[DERP ਸੇਵਾ](/configuration/service/derp/#verify_client_inbound) ਦੇਖੋ।

#### 1.15.0-alpha.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.15.0-alpha.3

* ਨਵੇਂ TCP/IP ਸਟੈਕ ਨਾਲ TUN ਪ੍ਰਦਰਸ਼ਨ ਵਿੱਚ ਵੱਡਾ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

1.15.0 ਤੋਂ, sing-tun ਆਪਣਾ TCP/IP ਸਟੈਕ ਵਰਤਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ ਸਿਖਰ ਪ੍ਰਦਰਸ਼ਨ, ਊਰਜਾ ਕੁਸ਼ਲਤਾ ਅਤੇ ਮੈਮੋਰੀ ਵਰਤੋਂ ਵਿੱਚ
ਪਿਛਲੇ ਸਾਰੇ ਲਾਗੂਕਰਨਾਂ ਨਾਲੋਂ ਵੱਡੇ ਸੁਧਾਰ ਹਨ।
ਇਸ ਨੂੰ ਵਰਤਣ ਲਈ `stack` ਵਿਕਲਪ ਹਟਾਓ।

`stack` ਵਿਕਲਪ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕੀਤਾ ਗਿਆ ਹੈ ਅਤੇ sing-box 1.17.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#tun-ਸਟੈਕ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-tun-stack) ਦੇਖੋ।

#### 1.15.0-alpha.1

* Android ਲਈ ਪੂਰੀ ਤਰ੍ਹਾਂ ਕਾਰਜਸ਼ੀਲ `auto_redirect` ਲਾਗੂ ਕੀਤਾ ਗਿਆ **1**
* `on_demand` ਐਂਡਪੁਆਇੰਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਕੈਸ਼ ਫ਼ਾਈਲ ਰਾਈਟ ਬਫ਼ਰਿੰਗ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`auto_redirect` ਹੁਣ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਦੀ ਰੂਟ ਸੇਵਾ ਜਾਂ ਰੂਟ ਸ਼ੈੱਲ ਰਾਹੀਂ Android 'ਤੇ ਪੂਰੀ ਤਰ੍ਹਾਂ ਸਮਰਥਿਤ ਹੈ।

[TUN](/configuration/inbound/tun/#auto_redirect) ਦੇਖੋ।

**2**:

ਲੋੜ ਪੈਣ 'ਤੇ ਐਂਡਪੁਆਇੰਟ ਨੂੰ ਡਿਸਕਨੈਕਟ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੰਦਾ ਹੈ।

[WireGuard](/configuration/endpoint/wireguard/#on_demand),
[Tailscale](/configuration/endpoint/tailscale/#on_demand),
[OpenVPN ਕਲਾਇੰਟ](/configuration/endpoint/openvpn-client/#on_demand) ਅਤੇ
[OpenConnect](/configuration/endpoint/openconnect/#on_demand) ਦੇਖੋ।

**3**:

[ਕੈਸ਼ ਫ਼ਾਈਲ](/configuration/experimental/cache-file/#buffer_size) ਦੇਖੋ।

#### 1.14.0

1.13 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* iOS ਅਤੇ tvOS ਕਲਾਇੰਟ [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) 'ਤੇ ਵਾਪਸ ਆ ਗਏ ਹਨ **1**
* OpenVPN ਕਲਾਇੰਟ ਅਤੇ ਸਰਵਰ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* OpenConnect ਕਲਾਇੰਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* Snell ਪ੍ਰੋਟੋਕੋਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* L3 ਫ਼ਾਰਵਰਡਿੰਗ ਸਮਰਥਨ ਅਤੇ bridge ਆਊਟਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **5**
* ਨੈੱਟਵਰਕ ਨੇਮਸਪੇਸ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **6**
* sing-box API ਸੇਵਾ, Dashboard ਅਤੇ ਰਿਮੋਟ ਕੰਟਰੋਲ ਪੇਸ਼ ਕੀਤਾ ਗਿਆ **7**
* `api` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **8**
* USB/IP ਸੇਵਾਵਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **9**
* Hysteria Realm ਸੇਵਾ ਅਤੇ Hysteria2 NAT ਟ੍ਰੈਵਰਸਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **10**
* Hysteria2 ਲਈ Chrome QUIC ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਪੈਰੋਟਿੰਗ, BBR ਪ੍ਰੋਫ਼ਾਈਲ, ਹੌਪ ਅੰਤਰਾਲ ਰੈਂਡਮਾਈਜ਼ੇਸ਼ਨ ਅਤੇ gecko obfs ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **11**
* `evaluate` DNS ਨਿਯਮ ਐਕਸ਼ਨ, ਜਵਾਬ ਮੇਲ ਫ਼ੀਲਡ ਅਤੇ ਸਮਾਨਾਂਤਰ DNS ਜਵਾਬ ਮੁਲਾਂਕਣ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **12**
* `ip_version` ਅਤੇ `query_type` ਹੁਣ ਅੰਦਰੂਨੀ DNS ਲੁੱਕਅੱਪ 'ਤੇ ਵੀ ਲਾਗੂ ਹੁੰਦੇ ਹਨ **13**
* ਅਪਰਿਭਾਸ਼ਿਤ ਨਿਯਮ-ਸੈੱਟ ਮੇਲ ਅਰਥ-ਵਿਗਿਆਨ ਨੂੰ ਸਹੀ ਕੀਤਾ ਗਿਆ **14**
* ਆਸ਼ਾਵਾਦੀ DNS ਕੈਸ਼ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **15**
* DNS ਪੁੱਛਗਿੱਛ ਟਾਈਮਆਊਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **16**
* mDNS DNS ਸਰਵਰ ਅਤੇ `preferred_by` DNS ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **17**
* `source_mac_address` ਅਤੇ `source_hostname` ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **18**
* TUN DNS ਮੋਡ ਨੂੰ ਕਸਟਮਾਈਜ਼ ਕਰਨ ਅਤੇ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਇੰਟਰਫ਼ੇਸ DNS ਹਾਈਜੈਕ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ **19**
* ਨਵੇਂ UDP NAT ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **20**
* ਪ੍ਰੀ-ਮੈਚ ਲਈ `sniff` ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **21**
* HTTP ਕਲਾਇੰਟ ਨੂੰ ਇਕਸਾਰ ਕੀਤਾ ਗਿਆ **22**
* HTTP/2 ਅਤੇ QUIC ਪੈਰਾਮੀਟਰਾਂ ਨੂੰ ਇਕਸਾਰ ਕੀਤਾ ਗਿਆ **23**
* ACME ਸਮਰਥਨ ਨੂੰ ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ ਸਿਸਟਮ ਵਿੱਚ ਰੀਫ਼ੈਕਟਰ ਕੀਤਾ ਗਿਆ **24**
* Cloudflare Origin CA ਅਤੇ Tailscale ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **25**
* TLS ਸਪੂਫ਼ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **26**
* Windows ਅਤੇ Apple TLS ਇੰਜਣ ਅਤੇ Apple HTTP ਇੰਜਣ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **27**
* Tailscale SSH ਸਰਵਰ ਅਤੇ Taildrop ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **28**
* JSON Schema ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **29**
* ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਕਈ ਟੈਗਾਂ ਅਤੇ `initial_path` ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **30**
* `package_name_regex` ਰੂਟ, DNS ਅਤੇ ਹੈੱਡਲੈੱਸ ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* `query_client_subnet` ਅਤੇ `query_dnssec` DNS ਨਿਯਮ ਆਈਟਮਾਂ ਅਤੇ `remove_client_subnet` DNS ਨਿਯਮ ਐਕਸ਼ਨ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* SSH ਆਊਟਬਾਊਂਡ ਲਈ ਸਾਈਫ਼ਰ, MAC, ਅਤੇ ਕੀ ਐਕਸਚੇਂਜ ਐਲਗੋਰਿਦਮ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* cloudflared ਇਨਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* `include_mac_address` ਅਤੇ `exclude_mac_address` TUN ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* `handshake_timeout` TLS ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Tailscale ਲਈ `listen_port`, `accept_search_domain` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* ਫ਼ਾਰਮੈਟਿੰਗ ਦੌਰਾਨ ਟਿੱਪਣੀਆਂ ਨੂੰ ਸੁਰੱਖਿਅਤ ਰੱਖਿਆ ਗਿਆ
* ਸਮਝੌਤੇ ਅਨੁਸਾਰ [ਪੁਰਾਣੀਆਂ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ](/deprecated/) ਹਟਾਈਆਂ ਗਈਆਂ
* Windows ਅਤੇ Linux ਲਈ [sing-box for Desktop](/clients/desktop/) ਪੇਸ਼ ਕੀਤਾ ਗਿਆ **31**
* iOS ਜੇਲਬ੍ਰੇਕ ਰੀਲੀਜ਼ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **32**
* Apple/Android/Desktop: JSON ਸੰਪਾਦਕ ਕੰਪਲੀਸ਼ਨ, ਪਾਵਰ ਰਿਪੋਰਟ, ਰਿਪੋਰਟ ਐਕਸਪੋਰਟ ਐਨਕ੍ਰਿਪਸ਼ਨ ਅਤੇ ਅੱਪਡੇਟਰ ਸੁਧਾਰ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* Linux ਪੈਕੇਜਾਂ ਅਤੇ Docker ਲਈ beta, testing ਅਤੇ oldstable ਰੀਲੀਜ਼ ਟ੍ਰੈਕ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **33**
* go1.24 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **34**
* quic-go ਨੂੰ v0.61.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ 20260727.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* Tailscale ਨੂੰ v1.102.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* uTLS ਨੂੰ v1.8.7 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* NaiveProxy ਨੂੰ v150.0.7871.63-2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

**1**:

Apple ਪਲੇਟਫ਼ਾਰਮ ਕਲਾਇੰਟ ਇੱਕ ਨਵੇਂ Apple ਡਿਵੈਲਪਰ ਖਾਤੇ 'ਤੇ ਮਾਈਗ੍ਰੇਟ ਹੋ ਗਏ ਹਨ, ਅਤੇ iOS
ਅਤੇ tvOS ਕਲਾਇੰਟ sing-box MT ਵਜੋਂ App Store 'ਤੇ ਦੁਬਾਰਾ ਉਪਲਬਧ ਹਨ। ਪਿਛਲੇ App Store ਵਰਜਨ (sing-box VT)
ਦੇ ਵਰਤੋਂਕਾਰਾਂ ਨੂੰ ਨਵੀਂ ਐਪਲੀਕੇਸ਼ਨ ਇੰਸਟਾਲ ਕਰਨ ਦੀ ਲੋੜ ਹੈ।

ਐਨਟਾਈਟਲਮੈਂਟ ਪਾਬੰਦੀਆਂ ਕਾਰਨ, SFM ਹੁਣ macOS App Store 'ਤੇ ਉਪਲਬਧ ਨਹੀਂ ਹੈ; ਇਸ ਦੀ ਬਜਾਏ
[ਸਟੈਂਡਅਲੋਨ ਵਰਜਨ](/clients/apple/#ਡਾਊਨਲੋਡ-macos-ਸਟੈਂਡਅਲੋਨ-ਵਰਜ਼ਨ-download-macos-standalone-version) ਵਰਤੋ। ਇਸ ਦੀਆਂ ਪ੍ਰੋਫ਼ਾਈਲਾਂ ਅਤੇ ਸੈਟਿੰਗਾਂ
ਪਿਛਲੀ ਐਪਲੀਕੇਸ਼ਨ ਤੋਂ ਵਿਰਾਸਤ ਵਿੱਚ ਨਹੀਂ ਮਿਲਦੀਆਂ, [ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#macos-ਸਟੈਂਡਅਲੋਨ-ਕਲਾਇੰਟ-ਡੇਟਾ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-the-macos-standalone-client-data) ਦੇਖੋ।

**2**:

ਨਵੇਂ [OpenVPN ਕਲਾਇੰਟ](/configuration/endpoint/openvpn-client/) ਅਤੇ
[OpenVPN ਸਰਵਰ](/configuration/endpoint/openvpn-server/) ਐਂਡਪੁਆਇੰਟ ਮਿਆਰੀ OpenVPN ਕਲਾਇੰਟਾਂ ਅਤੇ ਸਰਵਰਾਂ ਨਾਲ
ਅਨੁਕੂਲ ਹਨ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ ਸਟੈਟਿਕ-ਕੀ ਮੋਡ, ਪੁਰਾਣੇ ਸਾਈਫ਼ਰ ਅਤੇ ਡਾਈਜੈਸਟ, OpenVPN-ਅਨੁਕੂਲ ਸਰਟੀਫ਼ਿਕੇਟ ਜਾਂਚਾਂ, ਅਤੇ
ਟਨਲ ਐਡਰੈਸਿੰਗ, MSS ਗਣਨਾ, ਰੀਪਲੇਅ ਵਿੰਡੋਜ਼, ਟਾਈਮਰਾਂ ਅਤੇ TLS ਰੀਨੈਗੋਸ਼ੀਏਸ਼ਨ ਲਈ ਵਿਕਲਪ ਸ਼ਾਮਲ ਹਨ। ਨਵਾਂ
[OpenVPN DNS ਸਰਵਰ](/configuration/dns/server/openvpn/) OpenVPN ਸਰਵਰਾਂ ਵੱਲੋਂ ਪੁਸ਼ ਕੀਤੇ DNS ਵਿਕਲਪ ਵਰਤਦਾ ਹੈ।
sing-box ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਅਤੇ [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ਰਾਹੀਂ
ਇੰਟਰਐਕਟਿਵ ਕਲਾਇੰਟ ਪ੍ਰਮਾਣਿਕਤਾ ਉਪਲਬਧ ਹੈ।

**3**:

ਨਵਾਂ [OpenConnect ਕਲਾਇੰਟ](/configuration/endpoint/openconnect/) ਐਂਡਪੁਆਇੰਟ Cisco AnyConnect,
GlobalProtect, Fortinet, F5, Pulse Connect Secure, ਅਤੇ Juniper Network Connect VPN ਸਰਵਰਾਂ ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ,
ਜਿਸ ਵਿੱਚ AnyConnect ਲਈ SSO (ਸਿੰਗਲ ਸਾਈਨ-ਆਨ), ਮੌਜੂਦਾ ਪ੍ਰਮਾਣਿਕਤਾ ਸੈਸ਼ਨ, OIDC Bearer ਪ੍ਰਮਾਣਿਕਤਾ,
AnyConnect ਕੰਪ੍ਰੈਸ਼ਨ, ਅਤੇ [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ਰਾਹੀਂ
Fortinet ਹੋਸਟ ਜਾਂਚ ਸ਼ਾਮਲ ਹੈ। ਨਵਾਂ [OpenConnect DNS ਸਰਵਰ](/configuration/dns/server/openconnect/) ਪੁਸ਼ ਕੀਤੇ
ਸਪਲਿਟ-DNS ਰਿਜ਼ੌਲਵਰ ਵਰਤਦਾ ਹੈ। sing-box ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਅਤੇ
[Dashboard](https://github.com/SagerNet/sing-box-dashboard) ਰਾਹੀਂ ਇੰਟਰਐਕਟਿਵ ਪ੍ਰਮਾਣਿਕਤਾ ਉਪਲਬਧ ਹੈ।

**4**:

Surge ਦਾ ਮੰਨਣਾ ਹੈ ਕਿ ਕਲੋਜ਼ਡ-ਸੋਰਸ ਰਹਿਣ ਅਤੇ ਨਾ ਫੈਲਣ ਨਾਲ
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) ਗੁਪਤ ਰਹਿ ਸਕਦਾ ਹੈ,
ਪਰ 2026 ਵਿੱਚ ਇਹ ਪਹਿਲਾਂ ਹੀ ਅਸੰਭਵ ਹੈ; ਇਹ ਧਿਆਨ ਵਿੱਚ ਰੱਖਦੇ ਹੋਏ ਕਿ Snell ਵਿੱਚ ਅਜੇ ਵੀ ਅਜਿਹੇ ਫ਼ਾਇਦੇ ਹਨ ਜੋ ਹੋਰ
ਰੈਂਡਮ-ਟ੍ਰੈਫ਼ਿਕ ਪ੍ਰੋਟੋਕੋਲਾਂ ਵਿੱਚ ਨਹੀਂ ਹਨ, ਜਿਵੇਂ ਕਿ ਪੂਰੇ TCP ਅਰਥ-ਵਿਗਿਆਨ ਨਾਲ ਮਲਟੀਪਲੈਕਸਿੰਗ ਸਮਰਥਨ ਅਤੇ
ਟ੍ਰੈਫ਼ਿਕ-ਵਿਸ਼ੇਸ਼ਤਾ ਵਿਭਿੰਨਤਾ, ਅਸੀਂ ਪਹੀਏ ਦੀ ਮੁੜ ਖੋਜ ਕਰਨ ਦੀ ਬਜਾਏ
[ਇਸ ਨੂੰ Go ਵਿੱਚ ਲਾਗੂ ਕੀਤਾ](https://github.com/SagerNet/sing-snell), ਜਿਸ ਵਿੱਚ v5 QUIC ਪ੍ਰੌਕਸੀ ਨੂੰ ਛੱਡ ਕੇ
ਬਾਕੀ ਸਾਰੀਆਂ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ, ਅਧਿਕਾਰਤ ਲਾਗੂਕਰਨ ਨਾਲ ਜਿੰਨਾ ਸੰਭਵ ਹੋ ਸਕੇ ਇਕਸਾਰ ਵਿਵਹਾਰ, ਅਤੇ ਘੱਟੋ-ਘੱਟ ਉਸ ਦੇ ਬਰਾਬਰ ਪ੍ਰਦਰਸ਼ਨ ਹੈ।

[Snell ਇਨਬਾਊਂਡ](/configuration/inbound/snell/) ਅਤੇ
[Snell ਆਊਟਬਾਊਂਡ](/configuration/outbound/snell/) ਦੇਖੋ।

**5**:

sing-box 1.13.0 ਵਿੱਚ ਪੇਸ਼ ਕੀਤੇ ਗਏ ICMP ਪ੍ਰੌਕਸੀ ਸਮਰਥਨ ਦੇ ਆਧਾਰ 'ਤੇ, L3 ਇਨਬਾਊਂਡਾਂ (TUN, WireGuard, ਅਤੇ Tailscale)
ਤੋਂ TCP ਅਤੇ UDP ਟ੍ਰੈਫ਼ਿਕ ਨੂੰ ਹੁਣ L3 ਤੋਂ L4 ਅਨੁਵਾਦ ਵਿੱਚੋਂ ਗੁਜ਼ਰੇ ਬਿਨਾਂ, L3 'ਤੇ ਸਿੱਧਾ WireGuard ਅਤੇ Tailscale
ਐਂਡਪੁਆਇੰਟਾਂ 'ਤੇ ਫ਼ਾਰਵਰਡ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

ਨਵਾਂ [`bridge`](/configuration/outbound/bridge/) ਆਊਟਬਾਊਂਡ `direct` ਦਾ L3 ਹਮਰੁਤਬਾ ਹੈ: ਇਹ TUN ਜਾਂ ਹੋਰ L3
ਐਂਡਪੁਆਇੰਟਾਂ ਤੋਂ L3 ਟ੍ਰੈਫ਼ਿਕ (TCP, UDP ਅਤੇ ICMP) ਨੂੰ ਸਿੱਧਾ ਨੈੱਟਵਰਕ ਇੰਟਰਫ਼ੇਸ ਤੋਂ ਬਾਹਰ ਫ਼ਾਰਵਰਡ ਕਰਦਾ ਹੈ। ਇਸ ਲਈ
ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ ਅਤੇ ਇਹ Linux, macOS, Windows (WinDivert ਰਾਹੀਂ), ਰੂਟ ਕੀਤੇ Android, ਅਤੇ
ਜੇਲਬ੍ਰੋਕਨ iOS 'ਤੇ ਸਮਰਥਿਤ ਹੈ। ਇਹ [`preferred_by`](/configuration/route/rule/#preferred_by) ਰੂਟ ਨਿਯਮ ਆਈਟਮ
ਨਾਲ ਵੀ ਕੰਮ ਕਰਦਾ ਹੈ।

[ਪ੍ਰੀ-ਮੈਚ](/configuration/shared/pre-match/) ਦੇਖੋ।

**6**:

ਨਵਾਂ [`network_namespaces`](/configuration/network-namespace/) ਵਿਕਲਪ ਇਨਬਾਊਂਡਾਂ ਅਤੇ ਆਊਟਬਾਊਂਡਾਂ ਲਈ
Linux ਨੈੱਟਵਰਕ ਨੇਮਸਪੇਸਾਂ ਨੂੰ ਪਰਿਭਾਸ਼ਿਤ ਕਰਦਾ ਹੈ, ਜਿਨ੍ਹਾਂ ਦਾ ਹਵਾਲਾ ਨਵੇਂ tun [`netns`](/configuration/inbound/tun/#netns)
ਫ਼ੀਲਡ ਅਤੇ ਮੌਜੂਦਾ [ਲਿਸਨ](/configuration/shared/listen/#netns) ਅਤੇ [ਡਾਇਲ](/configuration/shared/dial/#netns) `netns`
ਫ਼ੀਲਡਾਂ ਤੋਂ ਟੈਗ ਰਾਹੀਂ ਦਿੱਤਾ ਜਾਂਦਾ ਹੈ।

[`unshare`](/configuration/network-namespace/unshare/) ਕਿਸਮ ਰੂਟ ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਤੋਂ ਬਿਨਾਂ ਸ਼ੁਰੂਆਤ 'ਤੇ
ਨੇਮਸਪੇਸ ਬਣਾਉਂਦੀ ਹੈ: ਇੱਕ ਰੂਟਲੈੱਸ sing-box ਨੇਮਸਪੇਸ ਦੇ ਅੰਦਰ ਇੱਕ tun (`auto_route` ਅਤੇ `auto_redirect` ਸਮੇਤ)
ਪ੍ਰਦਾਨ ਕਰ ਸਕਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ `nsenter` ਨਾਲ ਦਾਖ਼ਲ ਹੋਇਆ ਜਾ ਸਕਦਾ ਹੈ।

**7**:

ਨਵੀਂ [sing-box API ਸੇਵਾ](/configuration/service/api/) ਚੱਲ ਰਹੀ sing-box ਇੰਸਟੈਂਸ ਨੂੰ ਦੇਖਣ ਅਤੇ ਕੰਟਰੋਲ ਕਰਨ ਲਈ
ਇੱਕ gRPC ਸਰਵਰ ਹੈ, ਜੋ ਉਹੀ ਇੰਟਰਫ਼ੇਸ ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ ਜੋ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਸਥਾਨਕ ਤੌਰ 'ਤੇ ਵਰਤਦੇ ਹਨ: ਸੇਵਾ ਸਥਿਤੀ,
ਲੌਗ, ਆਊਟਬਾਊਂਡ ਗਰੁੱਪ (ਚੋਣ ਅਤੇ URL ਟੈਸਟ), Clash ਮੋਡ, ਕਨੈਕਸ਼ਨ ਟ੍ਰੈਕਿੰਗ, ਅਤੇ ਨੈੱਟਵਰਕ ਗੁਣਵੱਤਾ ਟੈਸਟ, STUN ਟੈਸਟ,
ਅਤੇ Tailscale ਓਪਰੇਸ਼ਨਾਂ ਵਰਗੇ ਟੂਲ। ਇਹ [`dashboard`](/configuration/service/api/#dashboard) ਵਿਕਲਪ ਰਾਹੀਂ ਸਿੱਧੇ
ਆਪਣੇ ਲਿਸਨਰ ਉੱਤੇ [sing-box-dashboard](/configuration/service/api/#dashboard) ਨੂੰ ਡਾਊਨਲੋਡ, ਅੱਪਡੇਟ
ਅਤੇ ਸਰਵ ਵੀ ਕਰ ਸਕਦਾ ਹੈ।

ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ API ਸੇਵਾ ਚਲਾਉਣ ਵਾਲੀਆਂ ਰਿਮੋਟ sing-box ਇੰਸਟੈਂਸਾਂ ਨੂੰ ਕੰਟਰੋਲ ਕਰ ਸਕਦੇ ਹਨ।
[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API ਸੇਵਾ ਲਈ ਇੱਕ ਨਵਾਂ ਵੈੱਬ ਕਲਾਇੰਟ ਹੈ,
ਜੋ ਲਗਭਗ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਰਗਾ ਹੀ ਅਨੁਭਵ ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ। ਇੱਕ ਜਨਤਕ ਇੰਸਟੈਂਸ
<http://sing-box-dashboard.sagernet.org> (ਸ਼ਾਰਟਕੱਟ: dash.sing-box.app) 'ਤੇ ਉਪਲਬਧ ਹੈ।

**8**:

ਨਵੀਂ `sing-box api` ਕਮਾਂਡ [API ਸੇਵਾ](/configuration/service/api/) ਲਈ ਇੱਕ CLI ਕਲਾਇੰਟ ਹੈ,
ਜੋ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਅਤੇ Dashboard ਵਿੱਚ ਉਪਲਬਧ ਉਹੀ ਓਪਰੇਸ਼ਨ ਪ੍ਰਦਾਨ ਕਰਦੀ ਹੈ।

**9**:

ਨਵੀਆਂ [USB/IP ਸਰਵਰ](/configuration/service/usbip-server/) ਅਤੇ
[USB/IP ਕਲਾਇੰਟ](/configuration/service/usbip-client/) ਸੇਵਾਵਾਂ [USB/IP](https://usbip.sourceforge.net/)
ਪ੍ਰੋਟੋਕੋਲ ਉੱਤੇ USB ਡਿਵਾਈਸਾਂ ਨੂੰ ਐਕਸਪੋਰਟ ਅਤੇ ਇੰਪੋਰਟ ਕਰਦੀਆਂ ਹਨ, ਜੋ [sing-usbip](https://github.com/SagerNet/sing-usbip)
'ਤੇ ਬਣੀਆਂ ਹਨ, ਜੋ ਮਿਆਰੀ USB/IP ਨਾਲ ਅੰਤਰ-ਕਾਰਜਸ਼ੀਲ ਰਹਿੰਦੇ ਹੋਏ ਹੌਟਪਲੱਗ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ। ਸੰਰਚਨਾ-ਚੁਣੀਆਂ ਸਥਾਨਕ ਡਿਵਾਈਸਾਂ
(`provider: default`) ਨੂੰ ਐਕਸਪੋਰਟ ਕਰਨਾ Linux, Windows, ਅਤੇ macOS 'ਤੇ CLI ਰਾਹੀਂ ਚੱਲਦਾ ਹੈ ਅਤੇ ਇਸ ਲਈ ਉੱਚ ਵਿਸ਼ੇਸ਼
ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ (macOS ਨੂੰ ਇਸ ਤੋਂ ਇਲਾਵਾ CGO ਬਿਲਡ ਅਤੇ ਅਸਮਰੱਥ System Integrity Protection ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ)।
`provider: dynamic` ਨਾਲ, ਡਿਵਾਈਸਾਂ ਇਸ ਦੀ ਬਜਾਏ ਰਨਟਾਈਮ 'ਤੇ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਜਾਂ
[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ਵੱਲੋਂ API ਸੇਵਾ ਰਾਹੀਂ ਪ੍ਰਦਾਨ ਕੀਤੀਆਂ ਜਾਂਦੀਆਂ ਹਨ।

**10**:

ਨਵੀਂ [Hysteria Realm ਸੇਵਾ](/configuration/service/hysteria-realm/) Hysteria2 NAT ਟ੍ਰੈਵਰਸਲ ਲਈ ਇੱਕ ਰੈਂਡੇਵੂ ਸੇਵਾ ਹੈ।
NAT ਦੇ ਪਿੱਛੇ ਮੌਜੂਦ Hysteria2 ਸਰਵਰ ਨਵੇਂ [`realm`](/configuration/inbound/hysteria2/#realm) ਇਨਬਾਊਂਡ ਫ਼ੀਲਡ ਰਾਹੀਂ
realm 'ਤੇ ਰਜਿਸਟਰ ਕਰਦੇ ਹਨ, ਅਤੇ ਕਲਾਇੰਟ ਨਵੇਂ [`realm`](/configuration/outbound/hysteria2/#realm) ਆਊਟਬਾਊਂਡ ਫ਼ੀਲਡ
ਰਾਹੀਂ realm ਦੁਆਰਾ ਉਹਨਾਂ ਨਾਲ ਜੁੜਦੇ ਹਨ।
[`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) realm ਕਨੈਕਸ਼ਨਾਂ ਨੂੰ ਇੱਕੋ IP ਵਰਜਨ ਤੱਕ ਸੀਮਤ ਕਰਦਾ ਹੈ,
ਅਤੇ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) UPnP ਜਾਂ NAT-PMP ਰਾਹੀਂ ਸਥਾਨਕ ਗੇਟਵੇ 'ਤੇ
UDP ਪੋਰਟ ਮੈਪਿੰਗ ਬਣਾਈ ਰੱਖਦਾ ਹੈ।

**11**:

Hysteria2 ਕਲਾਇੰਟ ਕਨੈਕਸ਼ਨ ਹੁਣ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ Chrome ਦੇ QUIC ਹੈਂਡਸ਼ੇਕ ਦੀ ਨਕਲ (parrot) ਕਰਦੇ ਹਨ,
ਜਿਸ ਨਾਲ ਹੈਂਡਸ਼ੇਕ ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਿੰਗ ਰਾਹੀਂ ਟ੍ਰੈਫ਼ਿਕ ਦੀ ਪਛਾਣ ਕਰਨਾ ਔਖਾ ਹੋ ਜਾਂਦਾ ਹੈ। ਕਿਉਂਕਿ Chrome Ed25519 ਲਈ ਸਮਰਥਨ
ਘੋਸ਼ਿਤ ਨਹੀਂ ਕਰਦਾ, Ed25519 ਸਰਟੀਫ਼ਿਕੇਟ ਵਰਤਣ ਵਾਲੇ ਸਰਵਰਾਂ ਦਾ ਹੈਂਡਸ਼ੇਕ ਅਸਫ਼ਲ ਹੋ ਜਾਵੇਗਾ;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) ਦੇਖੋ।

ਇਸ ਤੋਂ ਇਲਾਵਾ [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile),
[`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max), ਅਤੇ `salamander` ਦੇ ਨਾਲ
ਸੰਰਚਨਾਯੋਗ [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) ਅਤੇ
[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) ਦੇ ਨਾਲ ਇੱਕ ਨਵੀਂ QUIC ਟ੍ਰੈਫ਼ਿਕ
ਔਬਫ਼ਸਕੇਸ਼ਨ ਕਿਸਮ ਵਜੋਂ `gecko` ਵੀ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ ਹੈ।

**12**:

ਜਵਾਬ ਮੇਲ ਫ਼ੀਲਡ ([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns), ਅਤੇ
[`response_extra`](/configuration/dns/rule/#response_extra)) ਮੁਲਾਂਕਣ ਕੀਤੇ DNS ਜਵਾਬ ਨਾਲ ਮੇਲ ਖਾਂਦੇ ਹਨ।
ਇਹ ਨਵੇਂ [`match_response`](/configuration/dns/rule/#match_response) ਫ਼ੀਲਡ ਵੱਲੋਂ ਨਿਯੰਤਰਿਤ ਹੁੰਦੇ ਹਨ ਅਤੇ
ਪਹਿਲਾਂ ਦੇ [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS ਨਿਯਮ ਐਕਸ਼ਨ ਵੱਲੋਂ ਭਰੇ ਜਾਂਦੇ ਹਨ;
ਮੁਲਾਂਕਣ ਕੀਤੇ ਜਵਾਬ ਨੂੰ [`respond`](/configuration/dns/rule_action/#respond) ਐਕਸ਼ਨ ਰਾਹੀਂ ਸਿੱਧਾ ਵਾਪਸ ਵੀ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

`evaluate` ਹਰ ਜਵਾਬ ਨੂੰ ਇੱਕ `tag` ਨਿਰਧਾਰਤ ਕਰ ਸਕਦਾ ਹੈ, ਜਿਸ ਨਾਲ ਕਈ ਮੁਲਾਂਕਣ ਕੀਤੇ ਜਵਾਬ ਇਕੱਠੇ ਮੌਜੂਦ ਰਹਿ ਸਕਦੇ ਹਨ
ਅਤੇ ਟੈਗ ਕੀਤੇ `match_response` ਨਿਯਮਾਂ ਰਾਹੀਂ ਚੁਣੇ ਜਾ ਸਕਦੇ ਹਨ। ਨਵਾਂ [`race`](/configuration/dns/rule_action/#race) ਫ਼ੀਲਡ
ਜਵਾਬ-ਨਿਰਭਰ ਨਿਯਮਾਂ ਨੂੰ ਸਮਾਨਾਂਤਰ ਮੁਕਾਬਲਾ ਕਰਨ ਦਿੰਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ ਪਹਿਲਾ ਮੇਲ ਖਾਂਦਾ ਨਿਯਮ ਲਾਗੂ ਹੁੰਦਾ ਹੈ ਅਤੇ ਬਾਕੀ ਪੁੱਛਗਿੱਛਾਂ
ਰੱਦ ਹੋ ਜਾਂਦੀਆਂ ਹਨ; `speculative` ਵਿਕਲਪ `evaluate` ਅਤੇ `route` ਪੁੱਛਗਿੱਛਾਂ ਨੂੰ ਉਦੋਂ ਹੀ ਸ਼ੁਰੂ ਕਰ ਸਕਦਾ ਹੈ ਜਦੋਂ race ਨਿਯਮ
ਅਜੇ ਬਕਾਇਆ ਹੋਣ।

ਇਹ DNS ਨਿਯਮਾਂ ਵਿੱਚ ਪੁਰਾਣੇ ਪਤਾ ਫ਼ਿਲਟਰ ਫ਼ੀਲਡ (`match_response` ਤੋਂ ਬਿਨਾਂ `ip_cidr`, `ip_is_private`), ਪੁਰਾਣੇ
`strategy` DNS ਨਿਯਮ ਐਕਸ਼ਨ ਵਿਕਲਪ, ਅਤੇ ਪੁਰਾਣੀ `rule_set_ip_cidr_accept_empty` DNS ਨਿਯਮ ਆਈਟਮ ਨੂੰ ਬੰਦ ਕੀਤੇ ਜਾਣ
ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਰਦਾ ਹੈ; ਇਹ ਤਿੰਨੋਂ sing-box 1.16.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤੇ ਜਾਣਗੇ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#ਪਤਾ-ਫ਼ਿਲਟਰ-ਫ਼ੀਲਡਾਂ-ਨੂੰ-ਜਵਾਬ-ਮੇਲ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-address-filter-fields-to-response-matching) ਦੇਖੋ।

**13**:

DNS ਨਿਯਮਾਂ ਵਿੱਚ `ip_version` ਅਤੇ `query_type`, ਹਵਾਲਾ ਦਿੱਤੇ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ `query_type` ਸਮੇਤ,
ਹੁਣ ਹਰ DNS ਨਿਯਮ ਮੁਲਾਂਕਣ 'ਤੇ ਲਾਗੂ ਹੁੰਦੇ ਹਨ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ ਅੰਦਰੂਨੀ ਡੋਮੇਨ ਰੈਜ਼ੋਲੂਸ਼ਨਾਂ ਦੇ ਮੇਲ ਵੀ ਸ਼ਾਮਲ ਹਨ ਜੋ ਕਿਸੇ ਖ਼ਾਸ
DNS ਸਰਵਰ ਨੂੰ ਨਿਸ਼ਾਨਾ ਨਹੀਂ ਬਣਾਉਂਦੇ (ਉਦਾਹਰਨ ਲਈ `server` ਸੈੱਟ ਕੀਤੇ ਬਿਨਾਂ ਇੱਕ `resolve` ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ)।
ਇੱਕੋ DNS ਸੰਰਚਨਾ ਵਿੱਚ ਇਹਨਾਂ ਫ਼ੀਲਡਾਂ ਨੂੰ **12** ਵਿੱਚ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਿਸੇ ਵੀ ਪੁਰਾਣੇ DNS ਫ਼ੀਲਡ ਨਾਲ ਜੋੜਨਾ
ਹੁਣ ਸਮਰਥਿਤ ਨਹੀਂ ਹੈ ਅਤੇ ਸ਼ੁਰੂਆਤ 'ਤੇ ਰੱਦ ਕਰ ਦਿੱਤਾ ਜਾਂਦਾ ਹੈ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#dns-ਨਿਯਮਾਂ-ਵਿੱਚ-ip_version-ਅਤੇ-query_type-ਵਿਵਹਾਰ-ਤਬਦੀਲੀਆਂ-ip_version-and-query_type-behavior-changes-in-dns-rules) ਦੇਖੋ।

**14**:

ਨਿਯਮ-ਸੈੱਟ ਮੇਲ ਨੂੰ ਹਮੇਸ਼ਾ ਮਿਲਾਏ ਗਏ ਮੇਲ (merged matching) ਵਜੋਂ ਦਰਸਾਇਆ ਗਿਆ ਹੈ: ਨਿਯਮ-ਸੈੱਟ ਨਿਯਮਾਂ ਦੇ ਫ਼ੀਲਡਾਂ ਨੂੰ
ਹਵਾਲਾ ਦੇਣ ਵਾਲੇ ਨਿਯਮ ਵਿੱਚ ਮਿਲਾਇਆ ਗਿਆ ਮੰਨਿਆ ਜਾਂਦਾ ਹੈ। ਹਾਲਾਂਕਿ, ਇਹ ਵੇਰਵਾ ਸਿਰਫ਼ ਉਦੋਂ ਹੀ ਸਹਿਜ ਹੁੰਦਾ ਹੈ ਜਦੋਂ ਕਿਸੇ
ਨਿਯਮ-ਸੈੱਟ ਵਿੱਚ `invert` ਤੋਂ ਬਿਨਾਂ ਸਿਰਫ਼ ਇੱਕ `default` ਨਿਯਮ ਹੋਵੇ। ਮਿਲਾਇਆ ਗਿਆ ਮੇਲ ਹੁਣ ਬਿਲਕੁਲ ਇਸੇ ਮਾਮਲੇ ਤੱਕ ਸੀਮਤ ਹੈ;
ਕੋਈ ਵੀ ਹੋਰ ਹਵਾਲਾ ਦਿੱਤਾ ਨਿਯਮ-ਸੈੱਟ `other field` ਵਜੋਂ ਮੇਲ ਖਾਂਦਾ ਹੈ, ਜੋ ਉਦੋਂ ਮੇਲ ਖਾਂਦਾ ਹੈ ਜਦੋਂ ਇਸ ਦਾ ਕੋਈ ਵੀ ਨਿਯਮ
ਆਪਣੇ ਆਪ ਮੇਲ ਖਾਂਦਾ ਹੈ।
ਕਿਉਂਕਿ ਸੁਧਾਰੇ ਗਏ ਮਾਮਲਿਆਂ ਵਿੱਚ ਪਿਛਲਾ ਵਿਵਹਾਰ ਅਸਲ ਵਿੱਚ ਅਪਰਿਭਾਸ਼ਿਤ, ਗ਼ੈਰ-ਸਹਿਜ ਅਤੇ ਸਮਝਣ ਵਿੱਚ ਔਖਾ ਸੀ, ਅਸੀਂ ਇਸ ਨੂੰ
ਬ੍ਰੇਕਿੰਗ ਤਬਦੀਲੀ ਨਹੀਂ ਮੰਨਦੇ — ਸਿਵਾਏ ਉਹਨਾਂ ਸੰਰਚਨਾਵਾਂ ਦੇ ਜੋ ਇਸ ਗੱਲ ਨੂੰ ਸਮਝੇ ਬਿਨਾਂ ਕੰਮ ਕਰਦੀਆਂ ਸਨ ਕਿ ਉਹ ਕਿਉਂ ਕੰਮ ਕਰ ਰਹੀਆਂ ਹਨ।

**15**:

ਆਸ਼ਾਵਾਦੀ DNS ਕੈਸ਼ ਮਿਆਦ ਪੁੱਗ ਚੁੱਕੇ ਕੈਸ਼ ਜਵਾਬ ਨੂੰ ਤੁਰੰਤ ਵਾਪਸ ਕਰਦਾ ਹੈ ਅਤੇ ਪਿਛੋਕੜ ਵਿੱਚ ਇਸ ਨੂੰ ਤਾਜ਼ਾ ਕਰਦਾ ਹੈ,
ਜਿਸ ਨਾਲ ਵਾਰ-ਵਾਰ ਪੁੱਛਗਿੱਛਾਂ ਲਈ ਟੇਲ ਲੇਟੈਂਸੀ ਘਟਦੀ ਹੈ। DNS ਵਿਕਲਪਾਂ ਵਿੱਚ [`optimistic`](/configuration/dns/#optimistic)
ਰਾਹੀਂ ਸਮਰੱਥ ਕੀਤਾ ਜਾਂਦਾ ਹੈ, ਅਤੇ ਨਵੇਂ [`store_dns`](/configuration/experimental/cache-file/#store_dns) ਕੈਸ਼ ਫ਼ਾਈਲ ਵਿਕਲਪ
ਨਾਲ ਮੁੜ-ਸ਼ੁਰੂਆਤ ਦੇ ਦੌਰਾਨ ਸੁਰੱਖਿਅਤ ਰੱਖਿਆ ਜਾ ਸਕਦਾ ਹੈ। DNS ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਅਤੇ `resolve` ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ 'ਤੇ ਪ੍ਰਤੀ-ਪੁੱਛਗਿੱਛ
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ਫ਼ੀਲਡ ਵੀ ਉਪਲਬਧ ਹੈ।

ਇਹ `independent_cache` DNS ਵਿਕਲਪ ਅਤੇ `store_rdrc` ਕੈਸ਼ ਫ਼ਾਈਲ ਵਿਕਲਪ (ਜਿਸ ਦੀ ਥਾਂ `store_dns` ਨੇ ਲਈ ਹੈ) ਨੂੰ ਬੰਦ ਕੀਤੇ ਜਾਣ
ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਰਦਾ ਹੈ; ਦੋਵੇਂ sing-box 1.16.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤੇ ਜਾਣਗੇ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#ਸੁਤੰਤਰ-dns-ਕੈਸ਼-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-independent-dns-cache) ਦੇਖੋ।

**16**:

[`dns.timeout`](/configuration/dns/#timeout) ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ [DNS ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/dns/rule_action/#timeout)
ਅਤੇ [`resolve` ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#timeout) ਰਾਹੀਂ ਪ੍ਰਤੀ-ਪੁੱਛਗਿੱਛ ਓਵਰਰਾਈਡ, ਅਤੇ
[`domain_resolver`](/configuration/shared/dial/#domain_resolver) 'ਤੇ ਇੱਕ `timeout` ਫ਼ੀਲਡ ਸ਼ਾਮਲ ਹੈ।

**17**:

ਨਵਾਂ [mDNS DNS ਸਰਵਰ](/configuration/dns/server/mdns/) ਸਥਾਨਕ ਨੈੱਟਵਰਕ 'ਤੇ ਮਲਟੀਕਾਸਟ ਰਾਹੀਂ ਪੁੱਛਗਿੱਛਾਂ ਭੇਜਦਾ ਹੈ।
ਡਿਫ਼ੌਲਟ [ਸਥਾਨਕ DNS ਸਰਵਰ](/configuration/dns/server/local/) `*.local.` ਅਤੇ IPv4/IPv6 ਲਿੰਕ-ਲੋਕਲ ਰਿਵਰਸ ਜ਼ੋਨਾਂ ਨੂੰ ਵੀ
ਰਿਜ਼ੌਲਵ ਕਰਦਾ ਹੈ, ਅਤੇ ਨਵਾਂ [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ਵਿਕਲਪ
[ਨੇਬਰ ਰਿਜ਼ੌਲਵਰ](/configuration/shared/neighbor/) ਤੋਂ ਸਿੰਗਲ-ਲੇਬਲ ਹੋਸਟਾਂ ਦਾ ਜਵਾਬ ਦਿੰਦਾ ਹੈ।

ਨਵੀਂ [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS ਨਿਯਮ ਆਈਟਮ ਉਹਨਾਂ ਡੋਮੇਨਾਂ ਨਾਲ ਮੇਲ ਖਾਂਦੀ ਹੈ ਜਿਨ੍ਹਾਂ ਨੂੰ
ਸੂਚੀਬੱਧ DNS ਸਰਵਰ ਆਪਣੇ ਤਰਜੀਹੀ ਨਾਮ ਮੰਨਦੇ ਹਨ। ਸਮਰਥਿਤ ਸਰਵਰ ਕਿਸਮਾਂ ਹਨ `hosts`,
`local`, `mdns`, `tailscale`, `openvpn`, `openconnect`, ਅਤੇ `resolved`।

**18**:

[ਨੇਬਰ ਰੈਜ਼ੋਲੂਸ਼ਨ](/configuration/shared/neighbor/) ਰਾਹੀਂ MAC ਪਤੇ ਅਤੇ ਹੋਸਟਨਾਮ ਦੁਆਰਾ LAN ਡਿਵਾਈਸਾਂ ਨਾਲ ਮੇਲ ਕਰਨ
ਲਈ ਨਵੀਆਂ ਨਿਯਮ ਆਈਟਮਾਂ। Linux, macOS, ਜਾਂ Android ਅਤੇ macOS 'ਤੇ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਸਮਰਥਿਤ।

[ਰੂਟ ਨਿਯਮ](/configuration/route/rule/#source_mac_address) ਅਤੇ
[DNS ਨਿਯਮ](/configuration/dns/rule/#source_mac_address) ਦੇਖੋ।

**19**:

TUN ਇਨਬਾਊਂਡ 'ਤੇ [`dns_mode`](/configuration/inbound/tun/#dns_mode) ਅਤੇ
[`dns_address`](/configuration/inbound/tun/#dns_address) ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।
ਡਿਫ਼ੌਲਟ `hijack` ਮੋਡ ਹੁਣ ਪਲੇਟਫ਼ਾਰਮ ਦਾ ਨੇਟਿਵ ਇੰਟਰਫ਼ੇਸ DNS (Linux 'ਤੇ `systemd-resolved`,
Windows ਅਤੇ Apple 'ਤੇ ਪ੍ਰਤੀ-ਇੰਟਰਫ਼ੇਸ DNS) ਸੈੱਟ ਕਰਦਾ ਹੈ ਅਤੇ ਪਲੇਟਫ਼ਾਰਮ-ਪੱਧਰ DNS ਹਾਈਜੈਕਿੰਗ
ਇੰਸਟਾਲ ਕਰਦਾ ਹੈ (Linux 'ਤੇ ਇੱਕ `iproute2` ਨਿਯਮ, `auto_redirect` ਸਮਰੱਥ ਹੋਣ 'ਤੇ nftables DNAT,
`strict_route` ਸਮਰੱਥ ਹੋਣ 'ਤੇ Windows 'ਤੇ WFP ਫ਼ਿਲਟਰ)।

**20**:

ਨਵੇਂ [UDP NAT](/configuration/shared/udp-nat/) ਫ਼ੀਲਡ
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ਅਤੇ
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN ਅਤੇ TProxy ਇਨਬਾਊਂਡਾਂ ਅਤੇ
WireGuard ਐਂਡਪੁਆਇੰਟ ਲਈ NAT ਮੈਪਿੰਗ ਅਤੇ ਫ਼ਿਲਟਰਿੰਗ ਵਿਵਹਾਰ ਅਤੇ UDP NAT ਸੈਸ਼ਨਾਂ ਦੀ ਵੱਧ ਤੋਂ ਵੱਧ ਗਿਣਤੀ
ਸੰਰਚਿਤ ਕਰਦੇ ਹਨ।

**21**:

`sniff` ਐਕਸ਼ਨ ਹੁਣ UDP ਕਨੈਕਸ਼ਨਾਂ ਲਈ ਪ੍ਰੀ-ਮੈਚ ਵਿੱਚ ਕੰਮ ਕਰਦਾ ਹੈ।

[ਪ੍ਰੀ-ਮੈਚ](/configuration/shared/pre-match/#sniff) ਦੇਖੋ।

**22**:

ਨਵਾਂ ਟੌਪ-ਲੈਵਲ [`http_clients`](/configuration/shared/http-client/) ਵਿਕਲਪ ਮੁੜ-ਵਰਤੋਂਯੋਗ HTTP ਕਲਾਇੰਟ
(ਇੰਜਣ, ਵਰਜਨ, ਡਾਇਲਰ, TLS, HTTP/2 ਅਤੇ QUIC ਪੈਰਾਮੀਟਰ) ਪਰਿਭਾਸ਼ਿਤ ਕਰਦਾ ਹੈ। ਆਊਟਬਾਊਂਡ HTTP ਬੇਨਤੀਆਂ ਕਰਨ
ਵਾਲੇ ਕੰਪੋਨੈਂਟ — ਰਿਮੋਟ ਨਿਯਮ-ਸੈੱਟ, ACME ਅਤੇ Cloudflare Origin CA ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ, ਅਤੇ DERP
`verify_client_url` — ਹੁਣ ਹਰ ਕੰਪੋਨੈਂਟ ਵਿੱਚ ਪਹਿਲਾਂ ਇਨਲਾਈਨ ਕੀਤੇ ਗਏ ਡਾਇਲ ਅਤੇ TLS ਫ਼ੀਲਡਾਂ ਦੀ ਥਾਂ ਇੱਕ
ਇਨਲਾਈਨ HTTP ਕਲਾਇੰਟ ਆਬਜੈਕਟ ਜਾਂ `http_clients` ਐਂਟਰੀ ਦਾ ਟੈਗ ਸਵੀਕਾਰ ਕਰਦੇ ਹਨ।

[`route.default_http_client`](/configuration/route/#default_http_client) ਰਿਮੋਟ ਨਿਯਮ-ਸੈੱਟਾਂ ਲਈ
ਡਿਫ਼ੌਲਟ ਕਲਾਇੰਟ ਚੁਣਦਾ ਹੈ। ਪੁਰਾਣਾ ਫ਼ਾਲਬੈਕ (`http_clients` ਪੂਰੀ ਤਰ੍ਹਾਂ ਖ਼ਾਲੀ ਹੋਣ 'ਤੇ ਡਿਫ਼ੌਲਟ ਆਊਟਬਾਊਂਡ ਵਰਤਣਾ)
ਪੁਰਾਣੇ `download_detour` ਰਿਮੋਟ ਨਿਯਮ-ਸੈੱਟ ਵਿਕਲਪ ਸਮੇਤ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕੀਤਾ ਗਿਆ ਹੈ ਅਤੇ sing-box 1.16.0
ਵਿੱਚ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।

**23**:

[HTTP/2](/configuration/shared/http2/) ਅਤੇ [QUIC](/configuration/shared/quic/) ਪੈਰਾਮੀਟਰ ਹੁਣ
QUIC-ਆਧਾਰਿਤ ਆਊਟਬਾਊਂਡਾਂ ([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ਅਤੇ HTTP/2
ਜਾਂ HTTP/3 ਚਲਾਉਣ ਵਾਲੇ HTTP ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਸਾਂਝੇ ਹਨ।

ਇਹ Hysteria v1 ਟਿਊਨਿੰਗ ਫ਼ੀਲਡਾਂ `recv_window_conn`, `recv_window`, `recv_window_client`,
`max_conn_client` ਅਤੇ `disable_mtu_discovery` ਨੂੰ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਰਦਾ ਹੈ; ਇਹ sing-box 1.16.0
ਵਿੱਚ ਹਟਾ ਦਿੱਤੇ ਜਾਣਗੇ।

**24**:

TLS ਵਿੱਚ ਇਨਲਾਈਨ ACME ਵਿਕਲਪ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕੀਤੇ ਗਏ ਹਨ ਅਤੇ ਇਹਨਾਂ ਦੀ ਥਾਂ
[ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ](/configuration/shared/certificate-provider/) ਸਿਸਟਮ ਨੇ ਲੈ ਲਈ ਹੈ, ਜਿਸ ਦਾ ਹਵਾਲਾ
ਨਵੇਂ [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS ਫ਼ੀਲਡ ਰਾਹੀਂ ਦਿੱਤਾ
ਜਾਂਦਾ ਹੈ। [ACME](/configuration/shared/certificate-provider/acme/) ਪ੍ਰਦਾਤਾ `account_key`, `key_type`,
`profile` (IP ਪਤਾ ਸਰਟੀਫ਼ਿਕੇਟਾਂ ਸਮੇਤ) ਅਤੇ `http_client` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ, ਅਤੇ
[DNS-01 ਚੈਲੇਂਜ](/configuration/shared/dns01_challenge/) ਪ੍ਰਦਾਤਾਵਾਂ ਵਿੱਚ `ttl`, `propagation_delay`,
`propagation_timeout`, `resolvers` ਅਤੇ `override_domain` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ ਹਨ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#ਇਨਲਾਈਨ-acme-ਨੂੰ-ਸਰਟੀਫ਼ਿਕੇਟ-ਪ੍ਰਦਾਤਾ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-inline-acme-to-certificate-provider) ਦੇਖੋ।

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) ਅਤੇ
[Tailscale](/configuration/shared/certificate-provider/tailscale/) ਦੇਖੋ।

**26**:

ਆਊਟਬਾਊਂਡ TLS [`spoof`](/configuration/shared/tls/#spoof) ਅਤੇ
[`spoof_method`](/configuration/shared/tls/#spoof_method) ਫ਼ੀਲਡ, ਅਤੇ
[`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ ਫ਼ੀਲਡ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ।
ਸਮਰੱਥ ਹੋਣ 'ਤੇ, SNI-ਫ਼ਿਲਟਰਿੰਗ ਮਿਡਲਬਾਕਸਾਂ ਨੂੰ ਧੋਖਾ ਦੇਣ ਲਈ ਅਸਲ ਹੈਂਡਸ਼ੇਕ ਤੋਂ ਪਹਿਲਾਂ ਵ੍ਹਾਈਟਲਿਸਟ ਕੀਤਾ SNI ਲੈ ਕੇ ਜਾਣ
ਵਾਲਾ ਇੱਕ ਨਕਲੀ ClientHello ਭੇਜਿਆ ਜਾਂਦਾ ਹੈ। Linux ਅਤੇ macOS 'ਤੇ `CAP_NET_RAW` + `CAP_NET_ADMIN` ਜਾਂ ਰੂਟ,
ਅਤੇ Windows 'ਤੇ ਪ੍ਰਸ਼ਾਸਕ ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ (ARM64 ਸਮਰਥਿਤ ਨਹੀਂ ਹੈ)।

**27**:

ਆਊਟਬਾਊਂਡ TLS [`engine`](/configuration/shared/tls/#engine) ਲਈ ਨਵਾਂ `windows` ਮੁੱਲ Windows ਬਿਲਡ 17763
ਜਾਂ ਇਸ ਤੋਂ ਬਾਅਦ ਵਾਲੇ 'ਤੇ SSPI ਰਾਹੀਂ Schannel ਦੁਆਰਾ TLS ਹੈਂਡਸ਼ੇਕ ਨੂੰ ਰੂਟ ਕਰਦਾ ਹੈ।

ਆਊਟਬਾਊਂਡ TLS `engine` ਲਈ ਨਵਾਂ `apple` ਮੁੱਲ `Network.framework` ਰਾਹੀਂ TLS ਹੈਂਡਸ਼ੇਕ ਨੂੰ ਰੂਟ ਕਰਦਾ ਹੈ,
ਅਤੇ ਨਵਾਂ `apple` [HTTP ਕਲਾਇੰਟ `engine`](/configuration/shared/http-client/#engine) `NSURLSession` ਰਾਹੀਂ
HTTP ਬੇਨਤੀਆਂ ਨੂੰ ਰੂਟ ਕਰਦਾ ਹੈ।

**28**:

ਨਵਾਂ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ਫ਼ੀਲਡ ਟੇਲਨੈੱਟ ਪੋਰਟ 22 'ਤੇ ਇੱਕ
Tailscale SSH ਸਰਵਰ ਚਲਾਉਂਦਾ ਹੈ, ਜਿਸ ਦੀ ਪਹੁੰਚ Tailscale ਐਡਮਿਨ ਕੰਸੋਲ ਵਿੱਚ SSH ACL ਰਾਹੀਂ ਨਿਯੰਤਰਿਤ ਕੀਤੀ ਜਾਂਦੀ ਹੈ।

[Tailscale](/configuration/endpoint/tailscale/) ਐਂਡਪੁਆਇੰਟ ਹੁਣ [Taildrop](https://tailscale.com/kb/1106/taildrop)
ਦਾ ਵੀ ਸਮਰਥਨ ਕਰਦੇ ਹਨ। ਪ੍ਰਾਪਤ ਹੋਈਆਂ ਫ਼ਾਈਲਾਂ [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory)
ਰਾਹੀਂ ਸੰਰਚਿਤ ਡਾਇਰੈਕਟਰੀ ਵਿੱਚ ਸਟੋਰ ਕੀਤੀਆਂ ਜਾਂਦੀਆਂ ਹਨ; ਫ਼ਾਈਲਾਂ ਨੂੰ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ, Dashboard, ਜਾਂ `sing-box api`
ਕਮਾਂਡ ਰਾਹੀਂ ਭੇਜਿਆ ਅਤੇ ਪ੍ਰਬੰਧਿਤ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

**29**:

sing-box ਹੁਣ ਆਪਣੀ ਸੰਰਚਨਾ ਲਈ ਇੱਕ [JSON Schema](/configuration/schema/) ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ, ਜੋ ਅਨੁਕੂਲ ਸੰਪਾਦਕਾਂ
ਵਿੱਚ ਕੰਪਲੀਸ਼ਨ ਅਤੇ ਪ੍ਰਮਾਣਿਕਤਾ ਨੂੰ ਸਮਰੱਥ ਬਣਾਉਂਦਾ ਹੈ। ਦਸਤਾਵੇਜ਼ਾਂ ਨਾਲ ਪ੍ਰਕਾਸ਼ਿਤ ਸਕੀਮਾ ਨੂੰ ਨਵੇਂ ਟੌਪ-ਲੈਵਲ `$schema` ਫ਼ੀਲਡ
ਨਾਲ ਚੁਣਿਆ ਜਾ ਸਕਦਾ ਹੈ, ਜਦਕਿ ਨਵੀਂ `sing-box schema` ਕਮਾਂਡ ਮੌਜੂਦਾ ਬਾਈਨਰੀ ਅਤੇ ਇਸ ਦੇ ਬਿਲਡ ਟੈਗਾਂ ਨਾਲ ਮੇਲ ਖਾਂਦਾ ਸਕੀਮਾ
ਬਣਾਉਂਦੀ ਹੈ।

**30**:

ਨਿਯਮ-ਸੈੱਟ [`tag`](/configuration/rule-set/#tag) ਫ਼ੀਲਡ ਹੁਣ ਇੱਕੋ ਸਮੇਂ ਹੋਰ ਵਿਕਲਪ ਸਾਂਝੇ ਕਰਨ ਵਾਲੇ ਕਈ ਨਿਯਮ-ਸੈੱਟ
ਪਰਿਭਾਸ਼ਿਤ ਕਰਨ ਲਈ ਟੈਗਾਂ ਦੀ ਸੂਚੀ ਸਵੀਕਾਰ ਕਰਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ `path` ਜਾਂ `url` ਵਿਚਲਾ `{tag}` ਪਲੇਸਹੋਲਡਰ ਹਰ ਟੈਗ ਨਾਲ
ਬਦਲਿਆ ਜਾਂਦਾ ਹੈ। ਨਵਾਂ [`initial_path`](/configuration/rule-set/#initial_path) ਵਿਕਲਪ ਰਿਮੋਟ ਨਿਯਮ-ਸੈੱਟਾਂ ਲਈ
ਸ਼ੁਰੂਆਤੀ ਸਮੱਗਰੀ ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ।

**31**:

ਨਵਾਂ [sing-box for Desktop](/clients/desktop/) ਕਲਾਇੰਟ ਹੋਰ ਮਿਆਰੀ sing-box ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਦੇ ਬਰਾਬਰ ਅਨੁਭਵ
ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ, Windows 10+ (x64 / x86 / arm64) ਅਤੇ Linux (x64 / arm64 / armv7l) ਲਈ ਉਪਲਬਧ ਹੈ, ਅਤੇ
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) ਤੋਂ ਵੰਡਿਆ ਜਾਂਦਾ ਹੈ।

**32**:

iOS [sing-box for Apple](/clients/apple/) ਕਲਾਇੰਟ ਦਾ ਇੱਕ ਨਵਾਂ ਜੇਲਬ੍ਰੇਕ ਬਿਲਡ ਉਪਲਬਧ ਹੈ, ਜੋ ਰੂਟਲੈੱਸ iOS 15.0+
ਲਈ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ਤੋਂ `.deb` (`SFI-iphoneos-arm64.deb`)
ਵਜੋਂ ਵੰਡਿਆ ਜਾਂਦਾ ਹੈ। App Store ਅਤੇ TestFlight ਬਿਲਡਾਂ ਦੇ ਉਲਟ, ਇਹ ਡਿਵਾਈਸ 'ਤੇ
[Tailscale SSH ਸਰਵਰ](/configuration/endpoint/tailscale/#ssh_server) ਚਲਾ ਸਕਦਾ ਹੈ ਅਤੇ ਰੂਟ ਅਤੇ DNS ਨਿਯਮਾਂ
ਵਿੱਚ [ਪ੍ਰਕਿਰਿਆ ਮੇਲ](/configuration/route/rule/#process_name) ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ।

**33**:

Linux ਪੈਕੇਜ ਅਤੇ Docker ਚਿੱਤਰ ਹੁਣ ਚਾਰ ਟ੍ਰੈਕਾਂ ਵਿੱਚ ਪ੍ਰਕਾਸ਼ਿਤ ਕੀਤੇ ਜਾਂਦੇ ਹਨ:
`sing-box` / `latest` (ਸਥਿਰ ਰੀਲੀਜ਼), `sing-box-beta` / `latest-beta` (ਸਥਿਰ ਪ੍ਰੀ-ਰੀਲੀਜ਼),
`sing-box-testing` / `latest-testing` (ਟੈਸਟਿੰਗ ਸ਼ਾਖਾ), ਅਤੇ `sing-box-oldstable` / `latest-oldstable`
(ਪਿਛਲੀ ਸਥਿਰ ਸ਼ਾਖਾ)।

**34**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.14.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.25 ਦੀ ਲੋੜ ਹੈ।

#### 1.14.0-rc.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.21

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-rc.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.20

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-rc.2

* Apple ਪਲੇਟਫ਼ਾਰਮ ਕਲਾਇੰਟਾਂ ਨੂੰ ਨਵੇਂ Apple ਡਿਵੈਲਪਰ ਖਾਤੇ 'ਤੇ ਮਾਈਗ੍ਰੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

macOS ਸਟੈਂਡਅਲੋਨ ਕਲਾਇੰਟ ਲਈ, ਪ੍ਰੋਫ਼ਾਈਲਾਂ ਅਤੇ ਸੈਟਿੰਗਾਂ ਵਿਰਾਸਤ ਵਿੱਚ ਨਹੀਂ ਮਿਲਦੀਆਂ,
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#macos-ਸਟੈਂਡਅਲੋਨ-ਕਲਾਇੰਟ-ਡੇਟਾ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-the-macos-standalone-client-data) ਦੇਖੋ।

#### 1.14.0-rc.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.19

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-beta.16

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-beta.15

* `api` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* Taildrop ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* Tailscale ਐਂਡਪੁਆਇੰਟ ਵਿੱਚ `listen_port` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੀਂ `sing-box api` ਕਮਾਂਡ [API ਸੇਵਾ](/configuration/service/api/) ਲਈ ਇੱਕ CLI ਕਲਾਇੰਟ ਹੈ,
ਜੋ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਅਤੇ Dashboard ਵਿੱਚ ਉਪਲਬਧ ਉਹੀ ਓਪਰੇਸ਼ਨ ਪ੍ਰਦਾਨ ਕਰਦੀ ਹੈ।

**2**:

[Tailscale](/configuration/endpoint/tailscale/) ਐਂਡਪੁਆਇੰਟ ਹੁਣ [Taildrop](https://tailscale.com/kb/1106/taildrop),
Tailscale ਦੀ ਫ਼ਾਈਲ ਸਾਂਝਾਕਰਨ ਵਿਸ਼ੇਸ਼ਤਾ, ਦਾ ਸਮਰਥਨ ਕਰਦੇ ਹਨ। ਪ੍ਰਾਪਤ ਹੋਈਆਂ ਫ਼ਾਈਲਾਂ ਨਵੇਂ
[`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ਵਿਕਲਪ (ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ `Taildrop`)
ਰਾਹੀਂ ਸੰਰਚਿਤ ਡਾਇਰੈਕਟਰੀ ਵਿੱਚ ਸਟੋਰ ਕੀਤੀਆਂ ਜਾਂਦੀਆਂ ਹਨ। ਫ਼ਾਈਲਾਂ ਨੂੰ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ, Dashboard, ਜਾਂ ਨਵੀਂ
`sing-box api` ਕਮਾਂਡ ਰਾਹੀਂ ਭੇਜਿਆ ਅਤੇ ਪ੍ਰਬੰਧਿਤ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

#### 1.14.0-beta.14

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.18

* naiveproxy ਨੂੰ v150.0.7871.63-1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-beta.10

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-beta.7

* Hysteria2 Chrome QUIC ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਪੈਰੋਟਿੰਗ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* quic-go ਨੂੰ v0.61.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* tailscale ਨੂੰ v1.102.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gvisor ਨੂੰ 20260727.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Hysteria2 ਕਲਾਇੰਟ ਕਨੈਕਸ਼ਨ ਹੁਣ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ Chrome ਦੇ QUIC ਹੈਂਡਸ਼ੇਕ ਦੀ ਨਕਲ (parrot) ਕਰਦੇ ਹਨ,
ਜਿਸ ਨਾਲ ਹੈਂਡਸ਼ੇਕ ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਿੰਗ ਰਾਹੀਂ ਟ੍ਰੈਫ਼ਿਕ ਦੀ ਪਛਾਣ ਕਰਨਾ ਔਖਾ ਹੋ ਜਾਂਦਾ ਹੈ। ਕਿਉਂਕਿ Chrome Ed25519 ਲਈ ਸਮਰਥਨ
ਘੋਸ਼ਿਤ ਨਹੀਂ ਕਰਦਾ, Ed25519 ਸਰਟੀਫ਼ਿਕੇਟ ਵਰਤਣ ਵਾਲੇ ਸਰਵਰਾਂ ਦਾ ਹੈਂਡਸ਼ੇਕ ਅਸਫ਼ਲ ਹੋ ਜਾਵੇਗਾ;
[disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) ਦੇਖੋ।

#### 1.14.0-beta.5

* ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ AnyTLS ਬੇਨਤੀਆਂ ਤੋਂ ਕਲਾਇੰਟ ਮੈਟਾਡੇਟਾ ਹਟਾਇਆ ਗਿਆ **1**
* naiveproxy ਨੂੰ v150.0.7871.63-1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਾਨੂੰ ਪਤਾ ਲੱਗਾ ਕਿ AnyTLS ਕਲਾਇੰਟ ਲਾਗੂਕਰਨ ਅਜਿਹਾ ਮੈਟਾਡੇਟਾ ਅੱਪਲੋਡ ਕਰਦਾ ਹੈ ਜੋ
**ਓਪਨ-ਸੋਰਸ ਸਰਵਰ ਵੱਲੋਂ ਨਹੀਂ ਵਰਤਿਆ ਜਾਂਦਾ**, ਅਤੇ ਅਜਿਹੀਆਂ ਰਿਪੋਰਟਾਂ ਹਨ ਕਿ ਵਿਕਰੇਤਾ ਇਸ ਦੀ ਵਰਤੋਂ
ਵਰਤੋਂਕਾਰਾਂ ਦੀ ਪ੍ਰੋਫ਼ਾਈਲਿੰਗ ਅਤੇ ਵਿਤਕਰੇ ਲਈ ਕਰਦੇ ਹਨ। ਅਸੀਂ ਹੁਣ ਇਸ ਨੂੰ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਖ਼ਾਲੀ ਛੱਡਦੇ ਹਾਂ
ਅਤੇ ਤੁਹਾਨੂੰ ਇਸ ਨੂੰ ਕਸਟਮਾਈਜ਼ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੰਦੇ ਹਾਂ,
[AnyTLS ਕਲਾਇੰਟ ਮੈਟਾਡੇਟਾ](/manual/misc/anytls-client-metadata/) ਦੇਖੋ।

#### 1.13.16

* ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ AnyTLS ਬੇਨਤੀਆਂ ਤੋਂ ਕਲਾਇੰਟ ਮੈਟਾਡੇਟਾ ਹਟਾਇਆ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਾਨੂੰ ਪਤਾ ਲੱਗਾ ਕਿ AnyTLS ਕਲਾਇੰਟ ਲਾਗੂਕਰਨ ਅਜਿਹਾ ਮੈਟਾਡੇਟਾ ਅੱਪਲੋਡ ਕਰਦਾ ਹੈ ਜੋ
**ਓਪਨ-ਸੋਰਸ ਸਰਵਰ ਵੱਲੋਂ ਨਹੀਂ ਵਰਤਿਆ ਜਾਂਦਾ**, ਅਤੇ ਅਜਿਹੀਆਂ ਰਿਪੋਰਟਾਂ ਹਨ ਕਿ ਵਿਕਰੇਤਾ ਇਸ ਦੀ ਵਰਤੋਂ
ਵਰਤੋਂਕਾਰਾਂ ਦੀ ਪ੍ਰੋਫ਼ਾਈਲਿੰਗ ਅਤੇ ਵਿਤਕਰੇ ਲਈ ਕਰਦੇ ਹਨ। ਅਸੀਂ ਹੁਣ ਇਸ ਨੂੰ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਖ਼ਾਲੀ ਛੱਡਦੇ ਹਾਂ
ਅਤੇ ਤੁਹਾਨੂੰ ਇਸ ਨੂੰ ਕਸਟਮਾਈਜ਼ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੰਦੇ ਹਾਂ,
[AnyTLS ਕਲਾਇੰਟ ਮੈਟਾਡੇਟਾ](/manual/misc/anytls-client-metadata/) ਦੇਖੋ।

#### 1.14.0-beta.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.15

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

sing-box ਹੁਣ ਆਪਣੀ ਸੰਰਚਨਾ ਲਈ ਇੱਕ JSON Schema ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ, ਜੋ ਅਨੁਕੂਲ ਸੰਪਾਦਕਾਂ ਵਿੱਚ ਕੰਪਲੀਸ਼ਨ
ਅਤੇ ਪ੍ਰਮਾਣਿਕਤਾ ਨੂੰ ਸਮਰੱਥ ਬਣਾਉਂਦਾ ਹੈ। ਦਸਤਾਵੇਜ਼ਾਂ ਨਾਲ ਪ੍ਰਕਾਸ਼ਿਤ ਸਕੀਮਾ ਨੂੰ ਨਵੇਂ ਟੌਪ-ਲੈਵਲ `$schema` ਫ਼ੀਲਡ
ਨਾਲ ਚੁਣਿਆ ਜਾ ਸਕਦਾ ਹੈ, ਜਦਕਿ ਨਵੀਂ `sing-box schema` ਕਮਾਂਡ ਮੌਜੂਦਾ ਬਾਈਨਰੀ ਅਤੇ ਇਸ ਦੇ ਬਿਲਡ ਟੈਗਾਂ ਨਾਲ
ਮੇਲ ਖਾਂਦਾ ਸਕੀਮਾ ਬਣਾਉਂਦੀ ਹੈ।

ਅਸੀਂ macOS, Android, Windows, ਅਤੇ Linux 'ਤੇ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਿੱਚ JSON ਸੰਪਾਦਕ ਅਨੁਭਵ ਵਿੱਚ ਵੀ ਸੁਧਾਰ
ਕੀਤਾ ਹੈ, ਅਤੇ ਸਕੀਮਾ-ਆਧਾਰਿਤ ਕੰਪਲੀਸ਼ਨ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਹੈ।

#### 1.14.0-beta.1

* ਅਪਰਿਭਾਸ਼ਿਤ ਨਿਯਮ-ਸੈੱਟ ਮੇਲ ਅਰਥ-ਵਿਗਿਆਨ ਨੂੰ ਸਹੀ ਕੀਤਾ ਗਿਆ **1**
* ਸਮਾਨਾਂਤਰ DNS ਜਵਾਬ ਮੁਲਾਂਕਣ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਿਯਮ-ਸੈੱਟ ਮੇਲ ਨੂੰ ਹਮੇਸ਼ਾ ਮਿਲਾਏ ਗਏ ਮੇਲ (merged matching) ਵਜੋਂ ਦਰਸਾਇਆ ਗਿਆ ਹੈ: ਨਿਯਮ-ਸੈੱਟ ਨਿਯਮਾਂ ਦੇ ਫ਼ੀਲਡਾਂ ਨੂੰ
ਹਵਾਲਾ ਦੇਣ ਵਾਲੇ ਨਿਯਮ ਵਿੱਚ ਮਿਲਾਇਆ ਗਿਆ ਮੰਨਿਆ ਜਾਂਦਾ ਹੈ। ਹਾਲਾਂਕਿ, ਇਹ ਵੇਰਵਾ ਸਿਰਫ਼ ਉਦੋਂ ਹੀ ਸਹਿਜ ਹੁੰਦਾ ਹੈ ਜਦੋਂ ਕਿਸੇ
ਨਿਯਮ-ਸੈੱਟ ਵਿੱਚ `invert` ਤੋਂ ਬਿਨਾਂ ਸਿਰਫ਼ ਇੱਕ `default` ਨਿਯਮ ਹੋਵੇ। ਮਿਲਾਇਆ ਗਿਆ ਮੇਲ ਹੁਣ ਬਿਲਕੁਲ ਇਸੇ ਮਾਮਲੇ ਤੱਕ ਸੀਮਤ ਹੈ;
ਕੋਈ ਵੀ ਹੋਰ ਹਵਾਲਾ ਦਿੱਤਾ ਨਿਯਮ-ਸੈੱਟ `other field` ਵਜੋਂ ਮੇਲ ਖਾਂਦਾ ਹੈ, ਜੋ ਉਦੋਂ ਮੇਲ ਖਾਂਦਾ ਹੈ ਜਦੋਂ ਇਸ ਦਾ ਕੋਈ ਵੀ ਨਿਯਮ
ਆਪਣੇ ਆਪ ਮੇਲ ਖਾਂਦਾ ਹੈ।
ਕਿਉਂਕਿ ਸੁਧਾਰੇ ਗਏ ਮਾਮਲਿਆਂ ਵਿੱਚ ਪਿਛਲਾ ਵਿਵਹਾਰ ਅਸਲ ਵਿੱਚ ਅਪਰਿਭਾਸ਼ਿਤ, ਗ਼ੈਰ-ਸਹਿਜ ਅਤੇ ਸਮਝਣ ਵਿੱਚ ਔਖਾ ਸੀ, ਅਸੀਂ ਇਸ ਨੂੰ
ਬ੍ਰੇਕਿੰਗ ਤਬਦੀਲੀ ਨਹੀਂ ਮੰਨਦੇ — ਸਿਵਾਏ ਉਹਨਾਂ ਸੰਰਚਨਾਵਾਂ ਦੇ ਜੋ ਇਸ ਗੱਲ ਨੂੰ ਸਮਝੇ ਬਿਨਾਂ ਕੰਮ ਕਰਦੀਆਂ ਸਨ ਕਿ ਉਹ ਕਿਉਂ ਕੰਮ ਕਰ ਰਹੀਆਂ ਹਨ।

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) ਐਕਸ਼ਨ ਹੁਣ ਹਰ ਜਵਾਬ ਨੂੰ ਇੱਕ `tag` ਨਿਰਧਾਰਤ ਕਰ ਸਕਦਾ ਹੈ,
ਜਿਸ ਨਾਲ ਕਈ ਮੁਲਾਂਕਣ ਕੀਤੇ ਜਵਾਬ ਇਕੱਠੇ ਮੌਜੂਦ ਰਹਿ ਸਕਦੇ ਹਨ ਅਤੇ ਟੈਗ ਕੀਤੇ
[`match_response`](/configuration/dns/rule/#match_response) ਨਿਯਮਾਂ ਰਾਹੀਂ ਚੁਣੇ ਜਾ ਸਕਦੇ ਹਨ। ਨਵਾਂ
[`race`](/configuration/dns/rule_action/#race) ਫ਼ੀਲਡ ਜਵਾਬ-ਨਿਰਭਰ ਨਿਯਮਾਂ ਨੂੰ ਸਮਾਨਾਂਤਰ ਮੁਕਾਬਲਾ ਕਰਨ ਦਿੰਦਾ ਹੈ,
ਜਿਸ ਵਿੱਚ ਪਹਿਲਾ ਮੇਲ ਖਾਂਦਾ ਨਿਯਮ ਲਾਗੂ ਹੁੰਦਾ ਹੈ ਅਤੇ ਬਾਕੀ ਪੁੱਛਗਿੱਛਾਂ ਰੱਦ ਹੋ ਜਾਂਦੀਆਂ ਹਨ। ਨਵਾਂ `speculative` ਵਿਕਲਪ
`evaluate` ਅਤੇ `route` ਪੁੱਛਗਿੱਛਾਂ ਨੂੰ ਉਦੋਂ ਹੀ ਸ਼ੁਰੂ ਕਰ ਸਕਦਾ ਹੈ ਜਦੋਂ race ਨਿਯਮ ਅਜੇ ਬਕਾਇਆ ਹੋਣ, ਜਿਸ ਨਾਲ ਸੰਭਾਵੀ
ਅਣਵਰਤੀਆਂ ਪੁੱਛਗਿੱਛਾਂ ਦੀ ਕੀਮਤ 'ਤੇ ਲੇਟੈਂਸੀ ਘਟਦੀ ਹੈ।

#### 1.14.0-alpha.50

* OpenVPN ਅੰਤਰ-ਕਾਰਜਸ਼ੀਲਤਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* OpenConnect ਅੰਤਰ-ਕਾਰਜਸ਼ੀਲਤਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **2**
* Fortinet ਹੋਸਟ ਜਾਂਚ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

OpenVPN ਕਲਾਇੰਟ ਅਤੇ ਸਰਵਰ ਹੁਣ ਸਟੈਟਿਕ-ਕੀ ਮੋਡ, ਵਾਧੂ ਪੁਰਾਣੇ ਸਾਈਫ਼ਰਾਂ ਅਤੇ ਡਾਈਜੈਸਟਾਂ, ਅਤੇ OpenVPN-ਅਨੁਕੂਲ
ਸਰਟੀਫ਼ਿਕੇਟ ਉਦੇਸ਼, ਕੀ ਵਰਤੋਂ, ਵਿਸਤ੍ਰਿਤ ਕੀ ਵਰਤੋਂ, ਅਤੇ ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰੋਫ਼ਾਈਲ ਜਾਂਚਾਂ ਰਾਹੀਂ ਵਧੇਰੇ ਮੌਜੂਦਾ ਤੈਨਾਤੀਆਂ
ਨਾਲ ਅੰਤਰ-ਕਾਰਜ ਕਰਦੇ ਹਨ। ਇਹ ਟਨਲ ਐਡਰੈਸਿੰਗ, MSS ਗਣਨਾ, ਰੀਪਲੇਅ ਵਿੰਡੋਜ਼, ਟਾਈਮਰਾਂ, ਅਤੇ TLS ਰੀਨੈਗੋਸ਼ੀਏਸ਼ਨ ਲਈ
ਹੋਰ OpenVPN ਵਿਕਲਪਾਂ ਦਾ ਵੀ ਸਮਰਥਨ ਕਰਦੇ ਹਨ। ਨਵਾਂ [OpenVPN DNS ਸਰਵਰ](/configuration/dns/server/openvpn/)
OpenVPN ਸਰਵਰਾਂ ਵੱਲੋਂ ਪੁਸ਼ ਕੀਤੇ ਆਧੁਨਿਕ ਅਤੇ ਪੁਰਾਣੇ ਦੋਵੇਂ DNS ਵਿਕਲਪ ਵਰਤ ਸਕਦਾ ਹੈ, ਜਦਕਿ sing-box ਸਰਵਰ ਦੋਵੇਂ
ਰੂਪ ਪੁਸ਼ ਕਰ ਸਕਦਾ ਹੈ।

**2**:

OpenConnect ਕਲਾਇੰਟ ਹੁਣ ਮੌਜੂਦਾ ਪ੍ਰਮਾਣਿਕਤਾ ਸੈਸ਼ਨਾਂ, OIDC Bearer ਪ੍ਰਮਾਣਿਕਤਾ, ਵਾਧੂ ਪਲੇਟਫ਼ਾਰਮ ਅਤੇ AnyConnect
ਮੋਬਾਈਲ ਪਛਾਣ ਫ਼ੀਲਡਾਂ, AnyConnect ਕੰਪ੍ਰੈਸ਼ਨ, ਅਤੇ MTU, DPD ਅਤੇ ਮੁੜ-ਕਨੈਕਟ ਸਮੇਂ, TCP keep alive, ਅਤੇ TLS ਭਰੋਸੇ
ਤੇ ਸਰਟੀਫ਼ਿਕੇਟ ਪਿਨਿੰਗ ਲਈ ਨਿਯੰਤਰਣਾਂ ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ। ਨਵਾਂ
[OpenConnect DNS ਸਰਵਰ](/configuration/dns/server/openconnect/) ਪੁਸ਼ ਕੀਤੇ ਸਪਲਿਟ-DNS ਰਿਜ਼ੌਲਵਰ ਅਤੇ,
ਸਮਰੱਥ ਹੋਣ 'ਤੇ, ਆਮ ਪੁਸ਼ ਕੀਤੇ ਰਿਜ਼ੌਲਵਰ ਵਰਤ ਸਕਦਾ ਹੈ।

**3**:

[OpenConnect ਕਲਾਇੰਟ](/configuration/endpoint/openconnect/) ਐਂਡਪੁਆਇੰਟ ਹੁਣ ਨਵੇਂ
[`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ਵਿਕਲਪ ਦੀ ਵਰਤੋਂ ਕਰਕੇ
Fortinet ਹੋਸਟ ਜਾਂਚ ਨਤੀਜੇ ਜਮ੍ਹਾਂ ਕਰ ਸਕਦਾ ਹੈ।

#### 1.14.0-alpha.48

* AnyConnect ਲਈ SSO ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* [ਡੈਸਕਟਾਪ ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨ](/clients/desktop/) ਲਈ Linux ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[OpenConnect ਕਲਾਇੰਟ](/configuration/endpoint/openconnect/) ਐਂਡਪੁਆਇੰਟ ਹੁਣ Cisco AnyConnect ਸਰਵਰਾਂ ਲਈ
SSO (ਸਿੰਗਲ ਸਾਈਨ-ਆਨ) ਪ੍ਰਮਾਣਿਕਤਾ ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ, ਜੋ sing-box ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਰਾਹੀਂ ਉਪਲਬਧ ਹੈ।

**2**:

[sing-box for Desktop](/clients/desktop/) ਕਲਾਇੰਟ ਹੁਣ
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) ਤੋਂ Linux (x64 / arm64 / armv7l) ਲਈ
ਉਪਲਬਧ ਹੈ।

#### 1.14.0-alpha.47

* OpenVPN ਕਲਾਇੰਟ ਅਤੇ ਸਰਵਰ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* OpenConnect ਕਲਾਇੰਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੇਂ [OpenVPN ਕਲਾਇੰਟ](/configuration/endpoint/openvpn-client/) ਅਤੇ
[OpenVPN ਸਰਵਰ](/configuration/endpoint/openvpn-server/) ਐਂਡਪੁਆਇੰਟ ਮਿਆਰੀ OpenVPN ਕਲਾਇੰਟਾਂ ਅਤੇ ਸਰਵਰਾਂ ਨਾਲ
ਅਨੁਕੂਲ ਹਨ। sing-box ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਅਤੇ [Dashboard](https://github.com/SagerNet/sing-box-dashboard)
ਰਾਹੀਂ ਇੰਟਰਐਕਟਿਵ ਕਲਾਇੰਟ ਪ੍ਰਮਾਣਿਕਤਾ ਉਪਲਬਧ ਹੈ।

**2**:

ਨਵਾਂ [OpenConnect ਕਲਾਇੰਟ](/configuration/endpoint/openconnect/) ਐਂਡਪੁਆਇੰਟ Cisco AnyConnect,
GlobalProtect, Fortinet, F5, Pulse Connect Secure, ਅਤੇ Juniper Network Connect VPN ਸਰਵਰਾਂ ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ।
sing-box ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਅਤੇ [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ਰਾਹੀਂ
ਇੰਟਰਐਕਟਿਵ ਪ੍ਰਮਾਣਿਕਤਾ ਉਪਲਬਧ ਹੈ।

#### 1.14.0-alpha.46

* ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਕਈ ਟੈਗਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਨਵੇਂ UDP NAT ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਿਯਮ-ਸੈੱਟ [`tag`](/configuration/rule-set/#tag) ਫ਼ੀਲਡ ਹੁਣ ਇੱਕੋ ਸਮੇਂ ਹੋਰ ਵਿਕਲਪ ਸਾਂਝੇ ਕਰਨ ਵਾਲੇ ਕਈ ਨਿਯਮ-ਸੈੱਟ
ਪਰਿਭਾਸ਼ਿਤ ਕਰਨ ਲਈ ਟੈਗਾਂ ਦੀ ਸੂਚੀ ਸਵੀਕਾਰ ਕਰਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ `path` ਜਾਂ `url` ਵਿਚਲਾ `{tag}` ਪਲੇਸਹੋਲਡਰ ਹਰ ਟੈਗ ਨਾਲ
ਬਦਲਿਆ ਜਾਂਦਾ ਹੈ।

**2**:

ਨਵੇਂ [UDP NAT](/configuration/shared/udp-nat/) ਫ਼ੀਲਡ
[`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping),
[`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ਅਤੇ
[`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN ਅਤੇ TProxy ਇਨਬਾਊਂਡਾਂ ਅਤੇ
WireGuard ਐਂਡਪੁਆਇੰਟ ਲਈ NAT ਮੈਪਿੰਗ ਅਤੇ ਫ਼ਿਲਟਰਿੰਗ ਵਿਵਹਾਰ ਅਤੇ UDP NAT ਸੈਸ਼ਨਾਂ ਦੀ ਵੱਧ ਤੋਂ ਵੱਧ ਗਿਣਤੀ
ਸੰਰਚਿਤ ਕਰਦੇ ਹਨ।

#### 1.14.0-alpha.45

* Windows ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Windows ਕਲਾਇੰਟ](/clients/desktop/) ਵਿੱਚ ਹੁਣ ਇੱਕ ਅੱਪਡੇਟਰ ਸ਼ਾਮਲ ਹੈ, sing-box ਪ੍ਰੋਫ਼ਾਈਲ ਅਤੇ JSON ਫ਼ਾਈਲਾਂ ਦੇ
Windows ਨੇਟਿਵ ਸ਼ੇਅਰਿੰਗ ਲਈ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ, ਅਤੇ Tailscale SSH ਟਰਮੀਨਲ ਨੂੰ ਠੀਕ ਕਰਦਾ ਹੈ।
[Tailscale SSH ਸਰਵਰ](/configuration/endpoint/tailscale/#ssh_server) ਹੁਣ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਵਿੱਚ ਕਿਸੇ ਵੀ
ਸਥਾਨਕ ਵਰਤੋਂਕਾਰ ਲਈ ਸੈਸ਼ਨ ਖੋਲ੍ਹ ਸਕਦਾ ਹੈ, ਜਦਕਿ ਕਮਾਂਡ ਲਾਈਨ ਕਲਾਇੰਟ ਉਸ ਵਰਤੋਂਕਾਰ ਤੱਕ ਸੀਮਤ ਰਹਿੰਦਾ ਹੈ ਜਿਸ ਵਜੋਂ
sing-box ਚੱਲਦਾ ਹੈ। ਇਸ ਤੋਂ ਇਲਾਵਾ, ਨੈੱਟਵਰਕਿੰਗ ਨਾਲ ਗ਼ੈਰ-ਸੰਬੰਧਿਤ ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰ ਵਰਤਣ ਵਾਲੀਆਂ ਸੰਰਚਨਾਵਾਂ ਨੂੰ ਹੁਣ
ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਰੱਦ ਕਰ ਦਿੱਤਾ ਜਾਂਦਾ ਹੈ; ਉਹਨਾਂ ਨੂੰ ਇਜਾਜ਼ਤ ਦੇਣ ਲਈ ਇੱਕ ਅਸੁਰੱਖਿਅਤ ਮੋਡ ਉਪਲਬਧ ਹੈ।

#### 1.14.0-alpha.44

* ਸਾਡੀ [ਨਵੀਂ Windows ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨ](/clients/desktop/) ਪੇਸ਼ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵਾਂ [Windows ਕਲਾਇੰਟ](/clients/desktop/) ਹੋਰ ਮਿਆਰੀ sing-box ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਦੇ ਬਰਾਬਰ ਅਨੁਭਵ ਪ੍ਰਦਾਨ
ਕਰਦਾ ਹੈ, Windows 10+ (x64 / x86 / arm64) ਲਈ ਉਪਲਬਧ ਹੈ, ਅਤੇ
[GitHub Releases](https://github.com/SagerNet/sing-box/releases) ਤੋਂ ਇੱਕ ਇੰਸਟਾਲਰ
(`SFW-<version>-<architecture>.exe`) ਵਜੋਂ ਵੰਡਿਆ ਜਾਂਦਾ ਹੈ।

#### 1.14.0-alpha.43

* ਨੈੱਟਵਰਕ ਨੇਮਸਪੇਸ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵਾਂ [`network_namespaces`](/configuration/network-namespace/) ਵਿਕਲਪ ਇਨਬਾਊਂਡਾਂ ਅਤੇ ਆਊਟਬਾਊਂਡਾਂ ਲਈ
Linux ਨੈੱਟਵਰਕ ਨੇਮਸਪੇਸਾਂ ਨੂੰ ਪਰਿਭਾਸ਼ਿਤ ਕਰਦਾ ਹੈ, ਜਿਨ੍ਹਾਂ ਦਾ ਹਵਾਲਾ ਨਵੇਂ tun [`netns`](/configuration/inbound/tun/#netns)
ਫ਼ੀਲਡ ਅਤੇ ਮੌਜੂਦਾ [ਲਿਸਨ](/configuration/shared/listen/#netns) ਅਤੇ [ਡਾਇਲ](/configuration/shared/dial/#netns) `netns`
ਫ਼ੀਲਡਾਂ ਤੋਂ ਟੈਗ ਰਾਹੀਂ ਦਿੱਤਾ ਜਾਂਦਾ ਹੈ।

[`unshare`](/configuration/network-namespace/unshare/) ਕਿਸਮ ਰੂਟ ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਤੋਂ ਬਿਨਾਂ ਸ਼ੁਰੂਆਤ 'ਤੇ
ਨੇਮਸਪੇਸ ਬਣਾਉਂਦੀ ਹੈ: ਇੱਕ ਰੂਟਲੈੱਸ sing-box ਨੇਮਸਪੇਸ ਦੇ ਅੰਦਰ ਇੱਕ tun (`auto_route` ਅਤੇ `auto_redirect` ਸਮੇਤ)
ਪ੍ਰਦਾਨ ਕਰ ਸਕਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ `nsenter` ਨਾਲ ਦਾਖ਼ਲ ਹੋਇਆ ਜਾ ਸਕਦਾ ਹੈ।

#### 1.14.0-alpha.42

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.41

* windows bridge ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* bridge ਲਈ `preferred_by` ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* hysteria2 realm IP ਵਰਜਨ ਪਾਬੰਦੀ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **3**
* hysteria2 realm ਪੋਰਟ ਮੈਪਿੰਗ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **4**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[`bridge`](/configuration/outbound/bridge/) ਆਊਟਬਾਊਂਡ ਹੁਣ Windows 'ਤੇ ਸਮਰਥਿਤ ਹੈ, ਜੋ WinDivert ਰਾਹੀਂ ਲਾਗੂ
ਕੀਤਾ ਗਿਆ ਹੈ ਅਤੇ ਇਸ ਲਈ ਪ੍ਰਸ਼ਾਸਕ ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ।

**2**:

[`bridge`](/configuration/outbound/bridge/) ਆਊਟਬਾਊਂਡ ਹੁਣ [`preferred_by`](/configuration/route/rule/#preferred_by)
ਰੂਟ ਨਿਯਮ ਆਈਟਮ ਨਾਲ ਕੰਮ ਕਰਦਾ ਹੈ। `route` ਨਿਯਮ ਵਿੱਚ `preferred_by` ਨੂੰ ਗੇਟ ਵਜੋਂ ਵਰਤਣ ਦੀ ਸਿਫ਼ਾਰਸ਼ ਕੀਤੀ ਜਾਂਦੀ ਹੈ:
ਇਹ ਸਿਰਫ਼ [ਪ੍ਰੀ-ਮੈਚ](/configuration/shared/pre-match/) ਵਿੱਚ ਮੇਲ ਖਾਂਦਾ ਹੈ ਅਤੇ ਉਹਨਾਂ ਸਥਾਨਕ ਪਤਿਆਂ ਨੂੰ ਬਾਹਰ ਰੱਖਦਾ ਹੈ
ਜਿਨ੍ਹਾਂ ਨੂੰ ਰੂਟ ਨਹੀਂ ਕੀਤਾ ਜਾ ਸਕਦਾ।

**3**:

ਨਵਾਂ [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ
ਫ਼ੀਲਡ realm ਕਨੈਕਸ਼ਨਾਂ (STUN, ਹੋਲ ਪੰਚਿੰਗ, ਅਤੇ ਨਤੀਜੇ ਵਜੋਂ QUIC ਮਾਰਗ) ਨੂੰ ਇੱਕੋ IP ਵਰਜਨ ਤੱਕ ਸੀਮਤ ਕਰਦਾ ਹੈ।

**4**:

ਨਵਾਂ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ
ਫ਼ੀਲਡ UPnP ਜਾਂ NAT-PMP ਰਾਹੀਂ ਸਥਾਨਕ ਗੇਟਵੇ 'ਤੇ UDP ਪੋਰਟ ਮੈਪਿੰਗ ਬਣਾਈ ਰੱਖਦਾ ਹੈ, ਜਿਸ ਨਾਲ ਇਸ ਦਾ ਸਮਰਥਨ ਕਰਨ ਵਾਲੇ
ਗੇਟਵੇਆਂ ਦੇ ਪਿੱਛੇ ਹੋਲ-ਪੰਚਿੰਗ ਦੀ ਭਰੋਸੇਯੋਗਤਾ ਵਿੱਚ ਸੁਧਾਰ ਹੁੰਦਾ ਹੈ।

#### 1.14.0-alpha.40

* bridge ਆਊਟਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵਾਂ `bridge` ਆਊਟਬਾਊਂਡ `direct` ਦਾ L3 ਹਮਰੁਤਬਾ ਹੈ: ਇਹ TUN ਜਾਂ ਹੋਰ L3 ਐਂਡਪੁਆਇੰਟਾਂ ਤੋਂ L3 ਟ੍ਰੈਫ਼ਿਕ
(TCP, UDP ਅਤੇ ICMP) ਨੂੰ L3 ਤੋਂ L4 ਅਨੁਵਾਦ ਵਿੱਚੋਂ ਗੁਜ਼ਰੇ ਬਿਨਾਂ ਸਿੱਧਾ ਨੈੱਟਵਰਕ ਇੰਟਰਫ਼ੇਸ ਤੋਂ ਬਾਹਰ ਫ਼ਾਰਵਰਡ
ਕਰਦਾ ਹੈ। ਇਸ ਲਈ ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ ਅਤੇ ਇਹ Linux, macOS, ਰੂਟ ਕੀਤੇ Android, ਅਤੇ ਜੇਲਬ੍ਰੋਕਨ iOS 'ਤੇ
ਸਮਰਥਿਤ ਹੈ।

[Bridge](/configuration/outbound/bridge/) ਦੇਖੋ।

#### 1.14.0-alpha.39

* L3 ਫ਼ਾਰਵਰਡਿੰਗ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

sing-box 1.13.0 ਵਿੱਚ ਪੇਸ਼ ਕੀਤੇ ਗਏ ICMP ਪ੍ਰੌਕਸੀ ਸਮਰਥਨ ਦੇ ਆਧਾਰ 'ਤੇ, L3 ਇਨਬਾਊਂਡਾਂ (TUN, WireGuard, ਅਤੇ Tailscale)
ਤੋਂ TCP ਅਤੇ UDP ਟ੍ਰੈਫ਼ਿਕ ਨੂੰ ਹੁਣ L3 ਤੋਂ L4 ਅਨੁਵਾਦ ਵਿੱਚੋਂ ਗੁਜ਼ਰੇ ਬਿਨਾਂ, L3 'ਤੇ ਸਿੱਧਾ WireGuard ਅਤੇ Tailscale
ਐਂਡਪੁਆਇੰਟਾਂ 'ਤੇ ਫ਼ਾਰਵਰਡ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

[ਪ੍ਰੀ-ਮੈਚ](/configuration/shared/pre-match/) ਦੇਖੋ।

#### 1.14.0-alpha.38

* Snell ਪ੍ਰੋਟੋਕੋਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Surge ਦਾ ਮੰਨਣਾ ਹੈ ਕਿ ਕਲੋਜ਼ਡ-ਸੋਰਸ ਰਹਿਣ ਅਤੇ ਨਾ ਫੈਲਣ ਨਾਲ
[Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) ਗੁਪਤ ਰਹਿ ਸਕਦਾ ਹੈ,
ਪਰ 2026 ਵਿੱਚ ਇਹ ਪਹਿਲਾਂ ਹੀ ਅਸੰਭਵ ਹੈ; ਇਹ ਧਿਆਨ ਵਿੱਚ ਰੱਖਦੇ ਹੋਏ ਕਿ Snell ਵਿੱਚ ਅਜੇ ਵੀ ਅਜਿਹੇ ਫ਼ਾਇਦੇ ਹਨ ਜੋ ਹੋਰ
ਰੈਂਡਮ-ਟ੍ਰੈਫ਼ਿਕ ਪ੍ਰੋਟੋਕੋਲਾਂ ਵਿੱਚ ਨਹੀਂ ਹਨ, ਜਿਵੇਂ ਕਿ ਪੂਰੇ TCP ਅਰਥ-ਵਿਗਿਆਨ ਨਾਲ ਮਲਟੀਪਲੈਕਸਿੰਗ ਸਮਰਥਨ ਅਤੇ
ਟ੍ਰੈਫ਼ਿਕ-ਵਿਸ਼ੇਸ਼ਤਾ ਵਿਭਿੰਨਤਾ, ਅਸੀਂ ਪਹੀਏ ਦੀ ਮੁੜ ਖੋਜ ਕਰਨ ਦੀ ਬਜਾਏ
[ਇਸ ਨੂੰ Go ਵਿੱਚ ਲਾਗੂ ਕੀਤਾ](https://github.com/SagerNet/sing-snell), ਜਿਸ ਵਿੱਚ v5 QUIC ਪ੍ਰੌਕਸੀ ਨੂੰ ਛੱਡ ਕੇ
ਬਾਕੀ ਸਾਰੀਆਂ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ, ਅਧਿਕਾਰਤ ਲਾਗੂਕਰਨ ਨਾਲ ਜਿੰਨਾ ਸੰਭਵ ਹੋ ਸਕੇ ਇਕਸਾਰ ਵਿਵਹਾਰ, ਅਤੇ ਘੱਟੋ-ਘੱਟ ਉਸ ਦੇ ਬਰਾਬਰ ਪ੍ਰਦਰਸ਼ਨ ਹੈ।

[Snell ਇਨਬਾਊਂਡ](/configuration/inbound/snell/) ਅਤੇ
[Snell ਆਊਟਬਾਊਂਡ](/configuration/outbound/snell/) ਦੇਖੋ।

#### 1.13.14

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.33

* iOS ਜੇਲਬ੍ਰੇਕ ਰੀਲੀਜ਼ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

iOS [sing-box for Apple](/clients/apple/) ਕਲਾਇੰਟ ਦਾ ਇੱਕ ਨਵਾਂ ਜੇਲਬ੍ਰੇਕ ਬਿਲਡ ਉਪਲਬਧ ਹੈ, ਜੋ ਰੂਟਲੈੱਸ iOS 15.0+
ਲਈ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ਤੋਂ `.deb` (`SFI-iphoneos-arm64.deb`)
ਵਜੋਂ ਵੰਡਿਆ ਜਾਂਦਾ ਹੈ। App Store ਅਤੇ TestFlight ਬਿਲਡਾਂ ਦੇ ਉਲਟ, ਇਹ ਡਿਵਾਈਸ 'ਤੇ
[Tailscale SSH ਸਰਵਰ](/configuration/endpoint/tailscale/#ssh_server) ਚਲਾ ਸਕਦਾ ਹੈ ਅਤੇ ਰੂਟ ਅਤੇ DNS ਨਿਯਮਾਂ
ਵਿੱਚ [ਪ੍ਰਕਿਰਿਆ ਮੇਲ](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user`,
ਆਦਿ) ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ।

#### 1.14.0-alpha.32

* API ਸੇਵਾ ਲਈ dashboard ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* USB/IP ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[sing-box API ਸੇਵਾ](/configuration/service/api/) ਹੁਣ ਨਵੇਂ [`dashboard`](/configuration/service/api/#dashboard)
ਵਿਕਲਪ ਰਾਹੀਂ ਸੰਰਚਿਤ ਕਰਕੇ ਸਿੱਧੇ ਆਪਣੇ ਲਿਸਨਰ ਉੱਤੇ [sing-box-dashboard](/configuration/service/api/#dashboard)
ਨੂੰ ਡਾਊਨਲੋਡ, ਅੱਪਡੇਟ ਅਤੇ ਸਰਵ ਕਰ ਸਕਦੀ ਹੈ।

**2**:

ਨਵੀਆਂ [USB/IP ਸਰਵਰ](/configuration/service/usbip-server/) ਅਤੇ
[USB/IP ਕਲਾਇੰਟ](/configuration/service/usbip-client/) ਸੇਵਾਵਾਂ [USB/IP](https://usbip.sourceforge.net/)
ਪ੍ਰੋਟੋਕੋਲ ਉੱਤੇ USB ਡਿਵਾਈਸਾਂ ਨੂੰ ਐਕਸਪੋਰਟ ਅਤੇ ਇੰਪੋਰਟ ਕਰਦੀਆਂ ਹਨ, ਜੋ [sing-usbip](https://github.com/SagerNet/sing-usbip)
'ਤੇ ਬਣੀਆਂ ਹਨ, ਜੋ ਮਿਆਰੀ USB/IP ਨਾਲ ਅੰਤਰ-ਕਾਰਜਸ਼ੀਲ ਰਹਿੰਦੇ ਹੋਏ ਹੌਟਪਲੱਗ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ। ਸੰਰਚਨਾ-ਚੁਣੀਆਂ ਸਥਾਨਕ ਡਿਵਾਈਸਾਂ
(`provider: default`) ਨੂੰ ਐਕਸਪੋਰਟ ਕਰਨਾ Linux, Windows, ਅਤੇ macOS 'ਤੇ CLI ਰਾਹੀਂ ਚੱਲਦਾ ਹੈ ਅਤੇ ਇਸ ਲਈ ਉੱਚ ਵਿਸ਼ੇਸ਼
ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ (macOS ਨੂੰ ਇਸ ਤੋਂ ਇਲਾਵਾ CGO ਬਿਲਡ ਅਤੇ ਅਸਮਰੱਥ System Integrity Protection ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ)।
`provider: dynamic` ਨਾਲ, ਡਿਵਾਈਸਾਂ ਇਸ ਦੀ ਬਜਾਏ ਰਨਟਾਈਮ 'ਤੇ macOS ਅਤੇ Android 'ਤੇ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਜਾਂ
[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ਵੱਲੋਂ API ਸੇਵਾ ਰਾਹੀਂ ਪ੍ਰਦਾਨ ਕੀਤੀਆਂ ਜਾਂਦੀਆਂ ਹਨ।

#### 1.14.0-alpha.31

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.30

* sing-box API ਸੇਵਾ ਪੇਸ਼ ਕੀਤੀ ਗਈ **1**
* Apple/Android: ਰਿਮੋਟ ਕੰਟਰੋਲ ਪੇਸ਼ ਕੀਤਾ ਗਿਆ **2**
* sing-box Dashboard ਪੇਸ਼ ਕੀਤਾ ਗਿਆ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੀਂ [sing-box API ਸੇਵਾ](/configuration/service/api/) ਚੱਲ ਰਹੀ sing-box ਇੰਸਟੈਂਸ ਨੂੰ ਦੇਖਣ ਅਤੇ ਕੰਟਰੋਲ ਕਰਨ
ਲਈ ਇੱਕ gRPC ਸਰਵਰ ਹੈ, ਜੋ ਉਹੀ ਇੰਟਰਫ਼ੇਸ ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ ਜੋ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਸਥਾਨਕ ਤੌਰ 'ਤੇ ਵਰਤਦੇ ਹਨ: ਸੇਵਾ ਸਥਿਤੀ,
ਲੌਗ, ਆਊਟਬਾਊਂਡ ਗਰੁੱਪ (ਚੋਣ ਅਤੇ URL ਟੈਸਟ), Clash ਮੋਡ, ਕਨੈਕਸ਼ਨ ਟ੍ਰੈਕਿੰਗ, ਅਤੇ ਨੈੱਟਵਰਕ ਗੁਣਵੱਤਾ ਟੈਸਟ, STUN ਟੈਸਟ,
ਅਤੇ Tailscale ਓਪਰੇਸ਼ਨਾਂ ਵਰਗੇ ਟੂਲ।

**2**:

Apple ਪਲੇਟਫ਼ਾਰਮਾਂ ਅਤੇ Android ਲਈ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਹੁਣ API ਸੇਵਾ ਚਲਾਉਣ ਵਾਲੀਆਂ ਰਿਮੋਟ sing-box ਇੰਸਟੈਂਸਾਂ ਨੂੰ
ਕੰਟਰੋਲ ਕਰ ਸਕਦੇ ਹਨ। ਰਿਮੋਟ ਸਰਵਰ (URL ਅਤੇ ਸੀਕ੍ਰੇਟ) ਸੈਟਿੰਗਾਂ ਵਿੱਚ ਪ੍ਰਬੰਧਿਤ ਕੀਤੇ ਜਾਂਦੇ ਹਨ; ਡੈਸ਼ਬੋਰਡ, ਲੌਗ, ਕਨੈਕਸ਼ਨ,
ਗਰੁੱਪ, ਅਤੇ ਟੂਲ ਪੰਨੇ ਫਿਰ ਸਥਾਨਕ ਸੇਵਾ ਅਤੇ ਰਿਮੋਟ ਇੰਸਟੈਂਸਾਂ ਵਿਚਕਾਰ ਸਵਿੱਚ ਕਰ ਸਕਦੇ ਹਨ।

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) API ਸੇਵਾ ਲਈ ਇੱਕ ਨਵਾਂ ਵੈੱਬ ਕਲਾਇੰਟ ਹੈ,
ਜੋ ਲਗਭਗ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਰਗਾ ਹੀ ਅਨੁਭਵ ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ। ਇੱਕ ਜਨਤਕ ਇੰਸਟੈਂਸ
<http://sing-box-dashboard.sagernet.org> (ਸ਼ਾਰਟਕੱਟ: dash.sing-box.app) 'ਤੇ ਉਪਲਬਧ ਹੈ।

#### 1.14.0-alpha.29

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.13

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.27

* Tailscale SSH ਸਰਵਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) ਐਂਡਪੁਆਇੰਟਾਂ ਵਿੱਚ ਇੱਕ
[`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ਫ਼ੀਲਡ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ, ਜੋ ਟੇਲਨੈੱਟ ਪੋਰਟ 22 'ਤੇ
ਇੱਕ Tailscale SSH ਸਰਵਰ ਚਲਾਉਂਦਾ ਹੈ। ਪਹੁੰਚ Tailscale ਐਡਮਿਨ ਕੰਸੋਲ ਵਿੱਚ SSH ACL ਰਾਹੀਂ ਨਿਯੰਤਰਿਤ ਕੀਤੀ ਜਾਂਦੀ ਹੈ,
ਜੋ ਹਰ ਕਨੈਕਸ਼ਨ ਨੂੰ ਇੱਕ ਸਥਾਨਕ ਵਰਤੋਂਕਾਰ ਨਾਲ ਮੈਪ ਕਰਦੀ ਹੈ (ਵਿਵਹਾਰ ਪਲੇਟਫ਼ਾਰਮ ਅਨੁਸਾਰ ਵੱਖਰਾ ਹੁੰਦਾ ਹੈ; iOS ਅਤੇ tvOS
ਅਜੇ ਸਮਰਥਿਤ ਨਹੀਂ ਹਨ)। ਮੁੱਲ `true` (`{ "enabled": true }` ਦੇ ਬਰਾਬਰ), ਜਾਂ ਇੱਕ ਆਬਜੈਕਟ ਹੋ ਸਕਦਾ ਹੈ ਜੋ ਇਸ ਤੋਂ ਇਲਾਵਾ
[`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty),
[`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp), ਅਤੇ
[`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) ਸੈੱਟ ਕਰਦਾ ਹੈ।

#### 1.14.0-alpha.26

* Hysteria2 ਲਈ gecko obfs ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਮੌਜੂਦਾ `salamander` ਦੇ ਨਾਲ [Hysteria2 ਇਨਬਾਊਂਡ](/configuration/inbound/hysteria2/#obfstype) ਅਤੇ
[ਆਊਟਬਾਊਂਡ](/configuration/outbound/hysteria2/#obfstype) ਲਈ ਇੱਕ ਨਵੀਂ QUIC ਟ੍ਰੈਫ਼ਿਕ ਔਬਫ਼ਸਕੇਸ਼ਨ ਕਿਸਮ
ਵਜੋਂ `gecko` ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ। Gecko ਸੰਰਚਨਾਯੋਗ
[`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ਡਿਫ਼ੌਲਟ 512) ਅਤੇ
[`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ਡਿਫ਼ੌਲਟ 1200) ਫ਼ੀਲਡਾਂ ਦਾ
ਸਮਰਥਨ ਕਰਦਾ ਹੈ।

#### 1.14.0-alpha.25

* Tailscale ਐਂਡਪੁਆਇੰਟ ਡਾਇਲ ਫ਼ੀਲਡਾਂ ਦੀ ਬੰਦ ਹੋਣ ਦੀ ਚਿੰਨ੍ਹਤਤਾ ਵਾਪਸ ਲਈ ਗਈ ਅਤੇ `control_http_client` ਹਟਾਇਆ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`1.14.0-alpha.13` ਵਿੱਚ ਪੇਸ਼ ਕੀਤਾ ਗਿਆ [Tailscale](/configuration/endpoint/tailscale/) ਐਂਡਪੁਆਇੰਟਾਂ 'ਤੇ
`control_http_client` ਫ਼ੀਲਡ ਹਟਾ ਦਿੱਤਾ ਗਿਆ ਹੈ, ਅਤੇ
[ਡਾਇਲ ਫ਼ੀਲਡਾਂ](/configuration/endpoint/tailscale/#ਡਾਇਲ-ਫ਼ੀਲਡ-dial-fields) ਨੂੰ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਰਨ ਦਾ ਫ਼ੈਸਲਾ
ਵਾਪਸ ਲੈ ਲਿਆ ਗਿਆ ਹੈ।

#### 1.13.12

* naiveproxy ਨੂੰ v148.0.7778.96-1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.22

* Hysteria Realm ਸੇਵਾ ਅਤੇ Hysteria2 NAT ਟ੍ਰੈਵਰਸਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੀਂ [Hysteria Realm ਸੇਵਾ](/configuration/service/hysteria-realm/) Hysteria2 NAT ਟ੍ਰੈਵਰਸਲ ਲਈ ਇੱਕ
ਰੈਂਡੇਵੂ ਸੇਵਾ ਹੈ। NAT ਦੇ ਪਿੱਛੇ ਮੌਜੂਦ Hysteria2 ਸਰਵਰ ਨਵੇਂ
[`realm`](/configuration/inbound/hysteria2/#realm) ਇਨਬਾਊਂਡ ਫ਼ੀਲਡ ਰਾਹੀਂ realm 'ਤੇ ਰਜਿਸਟਰ ਕਰਦੇ ਹਨ,
ਅਤੇ ਕਲਾਇੰਟ ਨਵੇਂ [`realm`](/configuration/outbound/hysteria2/#realm) ਆਊਟਬਾਊਂਡ ਫ਼ੀਲਡ ਰਾਹੀਂ realm ਦੁਆਰਾ
ਉਹਨਾਂ ਨਾਲ ਜੁੜਦੇ ਹਨ।

#### 1.14.0-alpha.21

* TUN DNS ਮੋਡ ਨੂੰ ਕਸਟਮਾਈਜ਼ ਕਰਨ ਅਤੇ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਇੰਟਰਫ਼ੇਸ DNS ਹਾਈਜੈਕ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ **1**
* mDNS DNS ਸਰਵਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* `preferred_by` DNS ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **3**
* ਸਥਾਨਕ DNS ਸਰਵਰ ਲਈ ਨੇਬਰ-ਆਧਾਰਿਤ ਹੋਸਟਨਾਮ ਰੈਜ਼ੋਲੂਸ਼ਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* NaiveProxy ਨੂੰ 148.0.7778.96-1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਹੋਰ TLS ਸਪੂਫ਼ ਢੰਗ ਅਤੇ ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **5**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

TUN ਇਨਬਾਊਂਡ 'ਤੇ [`dns_mode`](/configuration/inbound/tun/#dns_mode) ਅਤੇ
[`dns_address`](/configuration/inbound/tun/#dns_address) ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।
ਡਿਫ਼ੌਲਟ `hijack` ਮੋਡ ਹੁਣ ਪਲੇਟਫ਼ਾਰਮ ਦਾ ਨੇਟਿਵ ਇੰਟਰਫ਼ੇਸ DNS (Linux 'ਤੇ `systemd-resolved`,
Windows ਅਤੇ Apple 'ਤੇ ਪ੍ਰਤੀ-ਇੰਟਰਫ਼ੇਸ DNS) ਸੈੱਟ ਕਰਦਾ ਹੈ ਅਤੇ ਪਲੇਟਫ਼ਾਰਮ-ਪੱਧਰ DNS ਹਾਈਜੈਕਿੰਗ
ਇੰਸਟਾਲ ਕਰਦਾ ਹੈ (Linux 'ਤੇ ਇੱਕ `iproute2` ਨਿਯਮ, `auto_redirect` ਸਮਰੱਥ ਹੋਣ 'ਤੇ nftables DNAT,
`strict_route` ਸਮਰੱਥ ਹੋਣ 'ਤੇ Windows 'ਤੇ WFP ਫ਼ਿਲਟਰ)।

**2**:

ਨਵਾਂ [mDNS DNS ਸਰਵਰ](/configuration/dns/server/mdns/) ਸਥਾਨਕ ਨੈੱਟਵਰਕ 'ਤੇ ਮਲਟੀਕਾਸਟ ਰਾਹੀਂ ਪੁੱਛਗਿੱਛਾਂ
ਭੇਜਦਾ ਹੈ। ਡਿਫ਼ੌਲਟ [ਸਥਾਨਕ DNS ਸਰਵਰ](/configuration/dns/server/local/) `*.local.` ਅਤੇ IPv4/IPv6
ਲਿੰਕ-ਲੋਕਲ ਰਿਵਰਸ ਜ਼ੋਨਾਂ ਨੂੰ ਵੀ ਰਿਜ਼ੌਲਵ ਕਰਦਾ ਹੈ।

**3**:

ਨਵੀਂ [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS ਨਿਯਮ ਆਈਟਮ ਉਹਨਾਂ ਡੋਮੇਨਾਂ ਨਾਲ ਮੇਲ
ਖਾਂਦੀ ਹੈ ਜਿਨ੍ਹਾਂ ਨੂੰ ਸੂਚੀਬੱਧ DNS ਸਰਵਰ ਆਪਣੇ ਤਰਜੀਹੀ ਨਾਮ ਮੰਨਦੇ ਹਨ। ਸਮਰਥਿਤ ਸਰਵਰ ਕਿਸਮਾਂ ਹਨ `hosts`,
`local`, `mdns`, `tailscale`, ਅਤੇ `resolved`। [Tailscale](/configuration/dns/server/tailscale/),
[Hosts](/configuration/dns/server/hosts/) ਅਤੇ [Resolved](/configuration/dns/server/resolved/)
ਉਦਾਹਰਨ ਪੰਨਿਆਂ ਨੂੰ ਪਿਛਲੇ `evaluate` + `ip_accept_any` + `respond` ਪੈਟਰਨ ਦੀ ਥਾਂ ਇਸ ਨਿਯਮ ਆਈਟਮ ਦੀ ਵਰਤੋਂ
ਕਰਨ ਲਈ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ ਹੈ।

**4**:

ਸਥਾਨਕ DNS ਸਰਵਰ 'ਤੇ [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।
ਸੂਚੀਬੱਧ ਪਿਛੇਤਰ (ਹਰੇਕ `.` ਨਾਲ ਸ਼ੁਰੂ ਹੁੰਦਾ ਹੈ) ਉਹਨਾਂ ਪਿਛੇਤਰਾਂ ਅਧੀਨ ਸਿੰਗਲ-ਲੇਬਲ ਹੋਸਟਾਂ ਲਈ A/AAAA ਪੁੱਛਗਿੱਛਾਂ ਦਾ
ਜਵਾਬ ਅੱਪਸਟ੍ਰੀਮ ਦੀ ਬਜਾਏ [ਨੇਬਰ ਰਿਜ਼ੌਲਵਰ](/configuration/shared/neighbor/) ਤੋਂ ਦਿੰਦੇ ਹਨ (ਉਦਾਹਰਨ ਲਈ `[".", ".lan"]`)।

**5**:

`wrong-ack`, `wrong-md5`, ਅਤੇ `wrong-timestamp` [ਸਪੂਫ਼ ਢੰਗ](/configuration/shared/tls/#spoof_method)
ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ, ਅਤੇ ਆਊਟਬਾਊਂਡ TLS ਸੈਟਿੰਗਾਂ ਤੋਂ ਬਿਨਾਂ ਪ੍ਰਤੀ-ਨਿਯਮ TLS ਸਪੂਫ਼ਿੰਗ ਲਈ ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਵਿੱਚ
[`tls_spoof`](/configuration/route/rule_action/#tls_spoof) /
[`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।

#### 1.14.0-alpha.20

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.19

* ਫ਼ਾਰਮੈਟਿੰਗ ਦੌਰਾਨ ਟਿੱਪਣੀਆਂ ਨੂੰ ਸੁਰੱਖਿਅਤ ਰੱਖਿਆ ਗਿਆ
* SSH ਆਊਟਬਾਊਂਡ ਲਈ ਸਾਈਫ਼ਰ, MAC, ਅਤੇ ਕੀ ਐਕਸਚੇਂਜ ਐਲਗੋਰਿਦਮ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* DNS ਪੁੱਛਗਿੱਛ ਟਾਈਮਆਊਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[SSH](/configuration/outbound/ssh/#cipher) ਦੇਖੋ।

**2**:

[`dns.timeout`](/configuration/dns/#timeout) ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ, ਜਿਸ ਵਿੱਚ [DNS ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/dns/rule_action/#timeout)
ਅਤੇ [`resolve` ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#timeout) ਰਾਹੀਂ ਪ੍ਰਤੀ-ਪੁੱਛਗਿੱਛ ਓਵਰਰਾਈਡ, ਅਤੇ
[`domain_resolver`](/configuration/shared/dial/#domain_resolver) 'ਤੇ ਇੱਕ `timeout` ਫ਼ੀਲਡ ਸ਼ਾਮਲ ਹੈ।

#### 1.14.0-alpha.18

* Windows TLS ਇੰਜਣ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਆਊਟਬਾਊਂਡ TLS [`engine`](/configuration/shared/tls/#engine) ਲਈ ਨਵਾਂ `windows` ਮੁੱਲ SSPI ਰਾਹੀਂ Schannel
ਦੁਆਰਾ TLS ਹੈਂਡਸ਼ੇਕ ਨੂੰ ਰੂਟ ਕਰਦਾ ਹੈ। ਸਿਰਫ਼ Windows ਬਿਲਡ 17763 ਜਾਂ ਇਸ ਤੋਂ ਬਾਅਦ ਵਾਲੇ (Windows 10 ਵਰਜਨ 1809,
Windows Server 2019, ਜਾਂ ਨਵੇਂ) 'ਤੇ ਉਪਲਬਧ; TLS 1.3 ਸਿਰਫ਼ Windows 11 ਜਾਂ Windows Server 2022 ਅਤੇ ਨਵੇਂ 'ਤੇ
ਹੀ ਨੈਗੋਸ਼ੀਏਟ ਕੀਤਾ ਜਾਂਦਾ ਹੈ।

#### 1.13.11

* 1.13.9 ਵਿੱਚ ਆਈ ਪ੍ਰਕਿਰਿਆ ਖੋਜਕਰਤਾ ਅਸਫ਼ਲਤਾ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.16

* IP ਪਤਾ ਸਰਟੀਫ਼ਿਕੇਟਾਂ ਲਈ ACME ਪ੍ਰੋਫ਼ਾਈਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ACME ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ](/configuration/shared/certificate-provider/acme/#profile) ਦੇਖੋ।

#### 1.13.10

* 1.13.9 ਵਿੱਚ ਆਈ ਪ੍ਰਕਿਰਿਆ ਖੋਜਕਰਤਾ ਅਸਫ਼ਲਤਾ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.14.0-alpha.15

* Tailscale DNS ਲਈ ਖੋਜ ਡੋਮੇਨ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Tailscale DNS ਸਰਵਰ](/configuration/dns/server/tailscale/#accept_search_domain) ਦੇਖੋ।

#### 1.13.9

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.13

* HTTP ਕਲਾਇੰਟ ਨੂੰ ਇਕਸਾਰ ਕੀਤਾ ਗਿਆ **1**
* Apple HTTP ਅਤੇ TLS ਇੰਜਣ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* HTTP/2 ਅਤੇ QUIC ਪੈਰਾਮੀਟਰਾਂ ਨੂੰ ਇਕਸਾਰ ਕੀਤਾ ਗਿਆ **3**
* TLS ਸਪੂਫ਼ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵਾਂ ਟੌਪ-ਲੈਵਲ [`http_clients`](/configuration/shared/http-client/) ਵਿਕਲਪ ਮੁੜ-ਵਰਤੋਂਯੋਗ HTTP ਕਲਾਇੰਟ
(ਇੰਜਣ, ਵਰਜਨ, ਡਾਇਲਰ, TLS, HTTP/2 ਅਤੇ QUIC ਪੈਰਾਮੀਟਰ) ਪਰਿਭਾਸ਼ਿਤ ਕਰਦਾ ਹੈ। ਆਊਟਬਾਊਂਡ HTTP ਬੇਨਤੀਆਂ ਕਰਨ
ਵਾਲੇ ਕੰਪੋਨੈਂਟ — ਰਿਮੋਟ ਨਿਯਮ-ਸੈੱਟ, ACME ਅਤੇ Cloudflare Origin CA ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ, DERP
`verify_client_url`, ਅਤੇ Tailscale `control_http_client` — ਹੁਣ ਹਰ ਕੰਪੋਨੈਂਟ ਵਿੱਚ ਪਹਿਲਾਂ ਇਨਲਾਈਨ ਕੀਤੇ
ਗਏ ਡਾਇਲ ਅਤੇ TLS ਫ਼ੀਲਡਾਂ ਦੀ ਥਾਂ ਇੱਕ ਇਨਲਾਈਨ HTTP ਕਲਾਇੰਟ ਆਬਜੈਕਟ ਜਾਂ `http_clients` ਐਂਟਰੀ ਦਾ ਟੈਗ ਸਵੀਕਾਰ
ਕਰਦੇ ਹਨ।

[`route.default_http_client`](/configuration/route/#default_http_client) ਰਿਮੋਟ ਨਿਯਮ-ਸੈੱਟਾਂ ਲਈ
ਡਿਫ਼ੌਲਟ HTTP ਕਲਾਇੰਟ ਚੁਣਦਾ ਹੈ; ਜੇ ਖ਼ਾਲੀ ਹੋਵੇ, ਤਾਂ ਪਹਿਲੀ `http_clients` ਐਂਟਰੀ ਵਰਤੀ ਜਾਂਦੀ ਹੈ। ਪੁਰਾਣਾ
ਫ਼ਾਲਬੈਕ (`http_clients` ਪੂਰੀ ਤਰ੍ਹਾਂ ਖ਼ਾਲੀ ਹੋਣ 'ਤੇ ਡਿਫ਼ੌਲਟ ਆਊਟਬਾਊਂਡ ਵਰਤਣਾ) ਪੁਰਾਣੇ `download_detour`
ਰਿਮੋਟ ਨਿਯਮ-ਸੈੱਟ ਵਿਕਲਪ ਅਤੇ Tailscale ਐਂਡਪੁਆਇੰਟਾਂ 'ਤੇ ਪੁਰਾਣੇ ਡਾਇਲਰ ਫ਼ੀਲਡਾਂ ਸਮੇਤ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ
ਕੀਤਾ ਗਿਆ ਹੈ ਅਤੇ sing-box 1.16.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।

**2**:

Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ ਦੋ ਸੁਤੰਤਰ ਥਾਵਾਂ 'ਤੇ ਇੱਕ ਨਵਾਂ `apple` ਇੰਜਣ ਉਪਲਬਧ ਹੈ:

* [HTTP ਕਲਾਇੰਟ `engine`](/configuration/shared/http-client/#engine) —
  `NSURLSession` ਰਾਹੀਂ HTTP ਬੇਨਤੀਆਂ ਨੂੰ ਰੂਟ ਕਰਦਾ ਹੈ।
* ਆਊਟਬਾਊਂਡ TLS [`engine`](/configuration/shared/tls/#engine) — ਸਿੱਧੇ TCP TLS
  ਕਲਾਇੰਟ ਕਨੈਕਸ਼ਨਾਂ ਲਈ `Network.framework` ਰਾਹੀਂ TLS ਹੈਂਡਸ਼ੇਕ ਨੂੰ ਰੂਟ ਕਰਦਾ ਹੈ।

ਦੋਵਾਂ ਇੰਜਣਾਂ ਦੀਆਂ ਪਲੇਟਫ਼ਾਰਮ ਪਾਬੰਦੀਆਂ ਹਰ ਫ਼ੀਲਡ 'ਤੇ ਦਰਜ ਹਨ।

**3**:

[HTTP/2](/configuration/shared/http2/) ਅਤੇ [QUIC](/configuration/shared/quic/) ਪੈਰਾਮੀਟਰ
(`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`,
`max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) ਹੁਣ
QUIC-ਆਧਾਰਿਤ ਆਊਟਬਾਊਂਡਾਂ ([Hysteria](/configuration/outbound/hysteria/),
[Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ਅਤੇ HTTP/2
ਜਾਂ HTTP/3 ਚਲਾਉਣ ਵਾਲੇ HTTP ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਸਾਂਝੇ ਹਨ।

ਇਹ Hysteria v1 ਟਿਊਨਿੰਗ ਫ਼ੀਲਡਾਂ `recv_window_conn`, `recv_window`, `recv_window_client`,
`max_conn_client` ਅਤੇ `disable_mtu_discovery` ਨੂੰ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਰਦਾ ਹੈ; ਇਹ sing-box 1.16.0
ਵਿੱਚ ਹਟਾ ਦਿੱਤੇ ਜਾਣਗੇ।

**4**:

ਆਊਟਬਾਊਂਡ TLS [`spoof`](/configuration/shared/tls/#spoof) ਅਤੇ
[`spoof_method`](/configuration/shared/tls/#spoof_method) ਫ਼ੀਲਡ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ। ਸਮਰੱਥ ਹੋਣ 'ਤੇ,
SNI-ਫ਼ਿਲਟਰਿੰਗ ਮਿਡਲਬਾਕਸਾਂ ਨੂੰ ਧੋਖਾ ਦੇਣ ਲਈ ਅਸਲ ਹੈਂਡਸ਼ੇਕ ਤੋਂ ਪਹਿਲਾਂ ਵ੍ਹਾਈਟਲਿਸਟ ਕੀਤਾ SNI ਲੈ ਕੇ ਜਾਣ ਵਾਲਾ ਇੱਕ
ਨਕਲੀ ClientHello ਭੇਜਿਆ ਜਾਂਦਾ ਹੈ। Linux ਅਤੇ macOS 'ਤੇ `CAP_NET_RAW` + `CAP_NET_ADMIN` ਜਾਂ ਰੂਟ,
ਅਤੇ Windows 'ਤੇ ਪ੍ਰਸ਼ਾਸਕ ਵਿਸ਼ੇਸ਼ ਅਧਿਕਾਰਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ (ARM64 ਸਮਰਥਿਤ ਨਹੀਂ ਹੈ)। IP-ਲਿਟਰਲ ਸਰਵਰ
ਨਾਮ ਰੱਦ ਕਰ ਦਿੱਤੇ ਜਾਂਦੇ ਹਨ।

#### 1.14.0-alpha.12

* fake-ip DNS ਸਰਵਰ ਨੂੰ ਠੀਕ ਕੀਤਾ ਗਿਆ ਤਾਂ ਜੋ ਪਤਾ ਕਿਸਮ ਸੰਰਚਿਤ ਨਾ ਹੋਣ 'ਤੇ SUCCESS ਵਾਪਸ ਕਰੇ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.8

* naiveproxy ਨੂੰ v147.0.7727.49-1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* fake-ip DNS ਸਰਵਰ ਨੂੰ ਠੀਕ ਕੀਤਾ ਗਿਆ ਤਾਂ ਜੋ ਪਤਾ ਕਿਸਮ ਸੰਰਚਿਤ ਨਾ ਹੋਣ 'ਤੇ SUCCESS ਵਾਪਸ ਕਰੇ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.11

* ਆਸ਼ਾਵਾਦੀ DNS ਕੈਸ਼ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* NaiveProxy ਨੂੰ 147.0.7727.49 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਆਸ਼ਾਵਾਦੀ DNS ਕੈਸ਼ ਮਿਆਦ ਪੁੱਗ ਚੁੱਕੇ ਕੈਸ਼ ਜਵਾਬ ਨੂੰ ਤੁਰੰਤ ਵਾਪਸ ਕਰਦਾ ਹੈ ਅਤੇ ਪਿਛੋਕੜ ਵਿੱਚ ਇਸ ਨੂੰ ਤਾਜ਼ਾ ਕਰਦਾ ਹੈ,
ਜਿਸ ਨਾਲ ਵਾਰ-ਵਾਰ ਪੁੱਛਗਿੱਛਾਂ ਲਈ ਟੇਲ ਲੇਟੈਂਸੀ ਘਟਦੀ ਹੈ। DNS ਵਿਕਲਪਾਂ ਵਿੱਚ [`optimistic`](/configuration/dns/#optimistic)
ਰਾਹੀਂ ਸਮਰੱਥ ਕੀਤਾ ਜਾਂਦਾ ਹੈ, ਅਤੇ ਨਵੇਂ [`store_dns`](/configuration/experimental/cache-file/#store_dns) ਕੈਸ਼ ਫ਼ਾਈਲ ਵਿਕਲਪ
ਨਾਲ ਮੁੜ-ਸ਼ੁਰੂਆਤ ਦੇ ਦੌਰਾਨ ਸੁਰੱਖਿਅਤ ਰੱਖਿਆ ਜਾ ਸਕਦਾ ਹੈ। DNS ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਅਤੇ `resolve` ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ 'ਤੇ ਪ੍ਰਤੀ-ਪੁੱਛਗਿੱਛ
[`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ਫ਼ੀਲਡ ਵੀ ਉਪਲਬਧ ਹੈ।

ਇਹ `independent_cache` DNS ਵਿਕਲਪ ਅਤੇ `store_rdrc` ਕੈਸ਼ ਫ਼ਾਈਲ ਵਿਕਲਪ (ਜਿਸ ਦੀ ਥਾਂ `store_dns` ਨੇ ਲਈ ਹੈ) ਨੂੰ ਬੰਦ ਕੀਤੇ ਜਾਣ
ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਰਦਾ ਹੈ; ਦੋਵੇਂ sing-box 1.16.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤੇ ਜਾਣਗੇ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#ਸੁਤੰਤਰ-dns-ਕੈਸ਼-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-independent-dns-cache) ਦੇਖੋ।

#### 1.14.0-alpha.10

* `evaluate` DNS ਨਿਯਮ ਐਕਸ਼ਨ ਅਤੇ ਜਵਾਬ ਮੇਲ ਫ਼ੀਲਡ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* `ip_version` ਅਤੇ `query_type` ਹੁਣ ਅੰਦਰੂਨੀ DNS ਲੁੱਕਅੱਪ 'ਤੇ ਵੀ ਲਾਗੂ ਹੁੰਦੇ ਹਨ **2**
* `package_name_regex` ਰੂਟ, DNS ਅਤੇ ਹੈੱਡਲੈੱਸ ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **3**
* cloudflared ਇਨਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਜਵਾਬ ਮੇਲ ਫ਼ੀਲਡ ([`response_rcode`](/configuration/dns/rule/#response_rcode),
[`response_answer`](/configuration/dns/rule/#response_answer),
[`response_ns`](/configuration/dns/rule/#response_ns), ਅਤੇ
[`response_extra`](/configuration/dns/rule/#response_extra)) ਮੁਲਾਂਕਣ ਕੀਤੇ DNS ਜਵਾਬ ਨਾਲ ਮੇਲ ਖਾਂਦੇ ਹਨ।
ਇਹ ਨਵੇਂ [`match_response`](/configuration/dns/rule/#match_response) ਫ਼ੀਲਡ ਵੱਲੋਂ ਨਿਯੰਤਰਿਤ ਹੁੰਦੇ ਹਨ ਅਤੇ
ਪਹਿਲਾਂ ਦੇ [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS ਨਿਯਮ ਐਕਸ਼ਨ ਵੱਲੋਂ ਭਰੇ ਜਾਂਦੇ ਹਨ;
ਮੁਲਾਂਕਣ ਕੀਤੇ ਜਵਾਬ ਨੂੰ [`respond`](/configuration/dns/rule_action/#respond) ਐਕਸ਼ਨ ਰਾਹੀਂ ਸਿੱਧਾ ਵਾਪਸ ਵੀ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

ਇਹ DNS ਨਿਯਮਾਂ ਵਿੱਚ ਪੁਰਾਣੇ ਪਤਾ ਫ਼ਿਲਟਰ ਫ਼ੀਲਡ (`match_response` ਤੋਂ ਬਿਨਾਂ `ip_cidr`, `ip_is_private`), ਪੁਰਾਣੇ
`strategy` DNS ਨਿਯਮ ਐਕਸ਼ਨ ਵਿਕਲਪ, ਅਤੇ ਪੁਰਾਣੀ `rule_set_ip_cidr_accept_empty` DNS ਨਿਯਮ ਆਈਟਮ ਨੂੰ ਬੰਦ ਕੀਤੇ ਜਾਣ
ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਰਦਾ ਹੈ; ਇਹ ਤਿੰਨੋਂ sing-box 1.16.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤੇ ਜਾਣਗੇ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#ਪਤਾ-ਫ਼ਿਲਟਰ-ਫ਼ੀਲਡਾਂ-ਨੂੰ-ਜਵਾਬ-ਮੇਲ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-address-filter-fields-to-response-matching) ਦੇਖੋ।

**2**:

DNS ਨਿਯਮਾਂ ਵਿੱਚ `ip_version` ਅਤੇ `query_type`, ਹਵਾਲਾ ਦਿੱਤੇ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ `query_type` ਸਮੇਤ,
ਹੁਣ ਹਰ DNS ਨਿਯਮ ਮੁਲਾਂਕਣ 'ਤੇ ਲਾਗੂ ਹੁੰਦੇ ਹਨ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ ਅੰਦਰੂਨੀ ਡੋਮੇਨ ਰੈਜ਼ੋਲੂਸ਼ਨਾਂ ਦੇ ਮੇਲ ਵੀ ਸ਼ਾਮਲ ਹਨ ਜੋ ਕਿਸੇ ਖ਼ਾਸ
DNS ਸਰਵਰ ਨੂੰ ਨਿਸ਼ਾਨਾ ਨਹੀਂ ਬਣਾਉਂਦੇ (ਉਦਾਹਰਨ ਲਈ `server` ਸੈੱਟ ਕੀਤੇ ਬਿਨਾਂ ਇੱਕ `resolve` ਰੂਟ ਨਿਯਮ ਐਕਸ਼ਨ)।
ਇੱਕੋ DNS ਸੰਰਚਨਾ ਵਿੱਚ ਇਹਨਾਂ ਫ਼ੀਲਡਾਂ ਨੂੰ **1** ਵਿੱਚ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕਿਸੇ ਵੀ ਪੁਰਾਣੇ DNS ਫ਼ੀਲਡ ਨਾਲ ਜੋੜਨਾ
ਹੁਣ ਸਮਰਥਿਤ ਨਹੀਂ ਹੈ ਅਤੇ ਸ਼ੁਰੂਆਤ 'ਤੇ ਰੱਦ ਕਰ ਦਿੱਤਾ ਜਾਂਦਾ ਹੈ।
[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#dns-ਨਿਯਮਾਂ-ਵਿੱਚ-ip_version-ਅਤੇ-query_type-ਵਿਵਹਾਰ-ਤਬਦੀਲੀਆਂ-ip_version-and-query_type-behavior-changes-in-dns-rules) ਦੇਖੋ।

**3**:

[ਰੂਟ ਨਿਯਮ](/configuration/route/rule/#package_name_regex),
[DNS ਨਿਯਮ](/configuration/dns/rule/#package_name_regex) ਅਤੇ
[ਹੈੱਡਲੈੱਸ ਨਿਯਮ](/configuration/rule-set/headless-rule/#package_name_regex) ਦੇਖੋ।

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) ਦੇਖੋ।

#### 1.13.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.8

* Hysteria2 ਲਈ BBR ਪ੍ਰੋਫ਼ਾਈਲ ਅਤੇ ਹੌਪ ਅੰਤਰਾਲ ਰੈਂਡਮਾਈਜ਼ੇਸ਼ਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Hysteria2 ਇਨਬਾਊਂਡ](/configuration/inbound/hysteria2/#bbr_profile) ਅਤੇ [Hysteria2 ਆਊਟਬਾਊਂਡ](/configuration/outbound/hysteria2/#bbr_profile) ਦੇਖੋ।

#### 1.13.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.4

* ACME ਸਮਰਥਨ ਨੂੰ ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ ਸਿਸਟਮ ਵਿੱਚ ਰੀਫ਼ੈਕਟਰ ਕੀਤਾ ਗਿਆ **1**
* Cloudflare Origin CA ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* Tailscale ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ਸਰਟੀਫ਼ਿਕੇਟ ਪ੍ਰਦਾਤਾ](/configuration/shared/certificate-provider/) ਅਤੇ [ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#ਇਨਲਾਈਨ-acme-ਨੂੰ-ਸਰਟੀਫ਼ਿਕੇਟ-ਪ੍ਰਦਾਤਾ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-inline-acme-to-certificate-provider) ਦੇਖੋ।

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) ਦੇਖੋ।

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) ਦੇਖੋ।

#### 1.13.3

* ਰੀਲੀਜ਼ ਵਿੱਚ OpenWrt ਅਤੇ Alpine APK ਪੈਕੇਜ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* macOS 10.13 High Sierra ਲਈ ਬੈਕਪੋਰਟ ਕੀਤਾ ਗਿਆ **2**
* OCM ਸੇਵਾ: Responses API ਲਈ WebSocket ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Alpine APK ਫ਼ਾਈਲਾਂ OpenWrt APKs (ਜੋ `openwrt` ਅਗੇਤਰ ਵਰਤਦੇ ਹਨ) ਤੋਂ ਵੱਖ ਕਰਨ ਲਈ ਫ਼ਾਈਲਨਾਮ ਵਿੱਚ `linux` ਵਰਤਦੀਆਂ ਹਨ:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ਪੁਰਾਣੀਆਂ macOS ਬਾਈਨਰੀਆਂ (`-legacy-macos-10.13` ਪਿਛੇਤਰ ਨਾਲ) ਹੁਣ [SagerNet/go](https://github.com/SagerNet/go)
ਦੇ ਪੈਚਾਂ ਨਾਲ Go 1.25 ਵਰਤ ਕੇ ਬਣਾਈਆਂ ਗਈਆਂ macOS 10.13 High Sierra ਦਾ ਸਮਰਥਨ ਕਰਦੀਆਂ ਹਨ।

**3**:

[OCM](/configuration/service/ocm) ਦੇਖੋ।

#### 1.12.24

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.14.0-alpha.2

* ਰੀਲੀਜ਼ ਵਿੱਚ OpenWrt ਅਤੇ Alpine APK ਪੈਕੇਜ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* macOS 10.13 High Sierra ਲਈ ਬੈਕਪੋਰਟ ਕੀਤਾ ਗਿਆ **2**
* OCM ਸੇਵਾ: Responses API ਲਈ WebSocket ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Alpine APK ਫ਼ਾਈਲਾਂ OpenWrt APKs (ਜੋ `openwrt` ਅਗੇਤਰ ਵਰਤਦੇ ਹਨ) ਤੋਂ ਵੱਖ ਕਰਨ ਲਈ ਫ਼ਾਈਲਨਾਮ ਵਿੱਚ `linux` ਵਰਤਦੀਆਂ ਹਨ:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ਪੁਰਾਣੀਆਂ macOS ਬਾਈਨਰੀਆਂ (`-legacy-macos-10.13` ਪਿਛੇਤਰ ਨਾਲ) ਹੁਣ [SagerNet/go](https://github.com/SagerNet/go)
ਦੇ ਪੈਚਾਂ ਨਾਲ Go 1.25 ਵਰਤ ਕੇ ਬਣਾਈਆਂ ਗਈਆਂ macOS 10.13 High Sierra ਦਾ ਸਮਰਥਨ ਕਰਦੀਆਂ ਹਨ।

**3**:

[OCM](/configuration/service/ocm) ਦੇਖੋ।

#### 1.14.0-alpha.1

* `source_mac_address` ਅਤੇ `source_hostname` ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **1**
* `include_mac_address` ਅਤੇ `exclude_mac_address` TUN ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* NaiveProxy ਨੂੰ 145.0.7632.159 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨੇਬਰ ਰੈਜ਼ੋਲੂਸ਼ਨ ਰਾਹੀਂ MAC ਪਤੇ ਅਤੇ ਹੋਸਟਨਾਮ ਦੁਆਰਾ LAN ਡਿਵਾਈਸਾਂ ਨਾਲ ਮੇਲ ਕਰਨ ਲਈ ਨਵੀਆਂ ਨਿਯਮ ਆਈਟਮਾਂ।
Linux, macOS, ਜਾਂ Android ਅਤੇ macOS 'ਤੇ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਸਮਰਥਿਤ।

[ਰੂਟ ਨਿਯਮ](/configuration/route/rule/#source_mac_address), [DNS ਨਿਯਮ](/configuration/dns/rule/#source_mac_address) ਅਤੇ [ਨੇਬਰ ਰੈਜ਼ੋਲੂਸ਼ਨ](/configuration/shared/neighbor/) ਦੇਖੋ।

**2**:

MAC ਪਤੇ ਦੁਆਰਾ TUN ਰੂਟਿੰਗ ਤੋਂ ਡਿਵਾਈਸਾਂ ਨੂੰ ਸੀਮਤ ਜਾਂ ਬਾਹਰ ਰੱਖੋ।
ਸਿਰਫ਼ Linux 'ਤੇ `auto_route` ਅਤੇ `auto_redirect` ਸਮਰੱਥ ਹੋਣ ਨਾਲ ਸਮਰਥਿਤ।

[TUN](/configuration/inbound/tun/#include_mac_address) ਦੇਖੋ।

**3**:

ਇਹ NaiveProxy ਵੱਲੋਂ ਅਧਿਕਾਰਤ ਅੱਪਡੇਟ ਨਹੀਂ ਹੈ। ਇਸ ਦੀ ਬਜਾਏ, ਇਹ Project S ਵੱਲੋਂ ਸਾਂਭ-ਸੰਭਾਲ ਕੀਤਾ ਗਿਆ Chromium ਕੋਡਬੇਸ ਅੱਪਡੇਟ ਹੈ।

#### 1.13.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.14

* ਬੈਕਪੋਰਟ ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ

#### 1.13.0

1.12 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* NaiveProxy ਆਊਟਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* `auto_redirect` ਲਈ ਪ੍ਰੀ-ਮੈਚ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* `auto_redirect` ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **3**
* Chrome Root Store ਸਰਟੀਫ਼ਿਕੇਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* ACME DNS-01 ਚੈਲੇਂਜ ਪ੍ਰਦਾਤਾਵਾਂ ਲਈ ਨਵੇਂ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **5**
* Linux ਅਤੇ Windows ਲਈ Wi-Fi ਸਥਿਤੀ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **6**
* TLS ਵਿਕਲਪਾਂ ਲਈ ਕਰਵ ਤਰਜੀਹਾਂ, ਪਿੰਨ ਕੀਤੀ ਪਬਲਿਕ ਕੀ SHA256, mTLS ਅਤੇ ECH `query_server_name` ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **7**
* kTLS ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **8**
* ICMP echo (ping) ਪ੍ਰੌਕਸੀ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **9**
* `interface_address`, `network_interface_address` ਅਤੇ `default_interface_address` ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **10**
* `preferred_by` ਰੂਟ ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **11**
* `local` DNS ਸਰਵਰ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **12**
* ਲਿਸਨ ਅਤੇ ਡਾਇਲ ਫ਼ੀਲਡਾਂ ਲਈ `disable_tcp_keep_alive`, `tcp_keep_alive` ਅਤੇ `tcp_keep_alive_interval` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **13**
* ਡਾਇਲ ਫ਼ੀਲਡਾਂ ਲਈ `bind_address_no_port` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **14**
* Tailscale ਐਂਡਪੁਆਇੰਟ ਲਈ ਸਿਸਟਮ ਇੰਟਰਫ਼ੇਸ, ਰਿਲੇਅ ਸਰਵਰ ਅਤੇ ਐਡਵਰਟਾਈਜ਼ ਟੈਗ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **15**
* Claude Code Multiplexer ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **16**
* OpenAI Codex Multiplexer ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **17**
* Apple/Android: GUI ਨੂੰ ਰੀਫ਼ੈਕਟਰ ਕੀਤਾ ਗਿਆ
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ਰਾਹੀਂ ਸੰਰਚਨਾਵਾਂ ਸਾਂਝੀਆਂ ਕਰਨ ਲਈ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Android: Xposed ਰਾਹੀਂ VPN ਖੋਜ ਦਾ ਵਿਰੋਧ ਕਰਨ ਲਈ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* go1.23 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **18**
* Android 5.0 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **19**
* uTLS ਨੂੰ v1.8.2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **20**
* quic-go ਨੂੰ v0.59.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ v20250811 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* Tailscale ਨੂੰ v1.92.4 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

**1**:

NaiveProxy ਆਊਟਬਾਊਂਡ ਹੁਣ QUIC, ECH, UDP over TCP, ਅਤੇ ਸੰਰਚਨਾਯੋਗ QUIC ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ।

ਸਿਰਫ਼ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ, Android, Windows ਅਤੇ ਕੁਝ Linux ਆਰਕੀਟੈਕਚਰਾਂ 'ਤੇ ਉਪਲਬਧ।
ਹਰ Windows ਰੀਲੀਜ਼ ਵਿੱਚ `libcronet.dll` ਸ਼ਾਮਲ ਹੁੰਦਾ ਹੈ —
ਯਕੀਨੀ ਬਣਾਓ ਕਿ ਇਹ ਫ਼ਾਈਲ `sing-box.exe` ਵਾਲੀ ਡਾਇਰੈਕਟਰੀ ਵਿੱਚ ਜਾਂ `PATH` ਵਿੱਚ ਸੂਚੀਬੱਧ ਡਾਇਰੈਕਟਰੀ ਵਿੱਚ ਹੋਵੇ।

[NaiveProxy ਆਊਟਬਾਊਂਡ](/configuration/outbound/naive/) ਦੇਖੋ।

**2**:

`auto_redirect` ਹੁਣ ਤੁਹਾਨੂੰ ਰੂਟਿੰਗ ਨਿਯਮਾਂ ਦੇ ਆਧਾਰ 'ਤੇ ਕਨੈਕਸ਼ਨਾਂ ਲਈ sing-box ਨੂੰ ਬਾਈਪਾਸ ਕਰਨ ਦਿੰਦਾ ਹੈ।

ਇਸ ਵਿਸ਼ੇਸ਼ਤਾ ਦਾ ਸਮਰਥਨ ਕਰਨ ਲਈ ਇੱਕ ਨਵਾਂ ਨਿਯਮ ਐਕਸ਼ਨ `bypass` ਪੇਸ਼ ਕੀਤਾ ਗਿਆ ਹੈ। ਪ੍ਰੀ-ਮੈਚ ਦੌਰਾਨ ਮੇਲ ਖਾਣ 'ਤੇ,
ਕਨੈਕਸ਼ਨ sing-box ਨੂੰ ਬਾਈਪਾਸ ਕਰੇਗਾ ਅਤੇ ਸਿੱਧਾ ਕਨੈਕਟ ਹੋਵੇਗਾ।

ਇਸ ਵਿਸ਼ੇਸ਼ਤਾ ਲਈ `auto_redirect` ਸਮਰੱਥ ਵਾਲੇ Linux ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ।

[ਪ੍ਰੀ-ਮੈਚ](/configuration/shared/pre-match/) ਅਤੇ [ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#bypass) ਦੇਖੋ।

**3**:

`auto_redirect` ਹੁਣ ਅਨੁਕੂਲਤਾ ਸਮੱਸਿਆਵਾਂ ਨੂੰ ਠੀਕ ਕਰਨ ਲਈ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ MPTCP ਕਨੈਕਸ਼ਨਾਂ ਨੂੰ ਰੱਦ ਕਰਦਾ ਹੈ।
ਤੁਸੀਂ ਨਵੇਂ `exclude_mptcp` ਵਿਕਲਪ ਰਾਹੀਂ ਇਸ ਨੂੰ sing-box ਬਾਈਪਾਸ ਕਰਨ ਲਈ ਬਦਲ ਸਕਦੇ ਹੋ।

ਸਿਸਟਮ ਡਿਫ਼ੌਲਟ ਨਿਯਮਾਂ (32766: main, 32767: default) ਤੋਂ ਬਾਅਦ ਜਾਂਚਿਆ ਜਾਣ ਵਾਲਾ ਇੱਕ ਫ਼ਾਲਬੈਕ iproute2 ਨਿਯਮ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ,
ਜੋ ਯਕੀਨੀ ਬਣਾਉਂਦਾ ਹੈ ਕਿ ਸਿਸਟਮ ਟੇਬਲਾਂ ਵਿੱਚ ਕੋਈ ਰੂਟ ਨਾ ਮਿਲਣ 'ਤੇ ਟ੍ਰੈਫ਼ਿਕ sing-box ਟੇਬਲ ਵੱਲ ਰੂਟ ਹੋਵੇ।
ਨਿਯਮ ਇੰਡੈਕਸ ਨੂੰ `auto_redirect_iproute2_fallback_rule_index` (ਡਿਫ਼ੌਲਟ: 32768) ਰਾਹੀਂ ਕਸਟਮਾਈਜ਼ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

[TUN](/configuration/inbound/tun/#exclude_mptcp) ਦੇਖੋ।

**4**:

`mozilla` ਦੇ ਨਾਲ ਇੱਕ ਨਵੇਂ ਸਰਟੀਫ਼ਿਕੇਟ ਸਟੋਰ ਵਿਕਲਪ ਵਜੋਂ `chrome` ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।
ਦੋਵੇਂ ਸਟੋਰ ਚੀਨ-ਆਧਾਰਿਤ CA ਸਰਟੀਫ਼ਿਕੇਟਾਂ ਨੂੰ ਫ਼ਿਲਟਰ ਕਰਕੇ ਬਾਹਰ ਕੱਢਦੇ ਹਨ।

[ਸਰਟੀਫ਼ਿਕੇਟ](/configuration/certificate/#store) ਦੇਖੋ।

**5**:

[DNS-01 ਚੈਲੇਂਜ](/configuration/shared/dns01_challenge/) ਦੇਖੋ।

**6**:

sing-box ਹੁਣ `wifi_ssid` ਅਤੇ `wifi_bssid` ਦੇ ਆਧਾਰ 'ਤੇ ਰੂਟਿੰਗ ਨਿਯਮਾਂ ਨੂੰ ਸਮਰੱਥ ਕਰਨ ਲਈ Linux ਅਤੇ Windows 'ਤੇ Wi-Fi ਸਥਿਤੀ ਦੀ ਨਿਗਰਾਨੀ ਕਰ ਸਕਦਾ ਹੈ।

[Wi-Fi ਸਥਿਤੀ](/configuration/shared/wifi-state/) ਦੇਖੋ।

**7**:

[TLS](/configuration/shared/tls/) ਦੇਖੋ।

**8**:

TLS ਇਨਬਾਊਂਡ ਲਈ `kernel_tx` ਅਤੇ `kernel_rx` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।
TLS 1.3 ਨਾਲ Linux 5.1+ 'ਤੇ `splice(2)` ਰਾਹੀਂ ਕਰਨਲ-ਪੱਧਰ TLS ਆਫ਼ਲੋਡਿੰਗ ਸਮਰੱਥ ਕਰਦਾ ਹੈ।

[TLS](/configuration/shared/tls/) ਦੇਖੋ।

**9**:

sing-box ਹੁਣ ICMP echo (ping) ਬੇਨਤੀਆਂ ਨੂੰ ਪ੍ਰੌਕਸੀ ਕਰ ਸਕਦਾ ਹੈ।
ਰੂਟ ਨਿਯਮਾਂ ਲਈ ਇੱਕ ਨਵੀਂ `icmp` ਨੈੱਟਵਰਕ ਕਿਸਮ ਉਪਲਬਧ ਹੈ।
TUN, WireGuard ਅਤੇ Tailscale ਇਨਬਾਊਂਡਾਂ ਤੋਂ Direct, WireGuard ਅਤੇ Tailscale ਆਊਟਬਾਊਂਡਾਂ ਤੱਕ ਸਮਰਥਿਤ।
`reject` ਐਕਸ਼ਨ ICMP echo ਬੇਨਤੀਆਂ ਦਾ ਜਵਾਬ ਵੀ ਦੇ ਸਕਦਾ ਹੈ।

**10**:

ਇੰਟਰਫ਼ੇਸ IP ਪਤਿਆਂ ਦੇ ਆਧਾਰ 'ਤੇ ਮੇਲ ਕਰਨ ਲਈ ਨਵੀਆਂ ਨਿਯਮ ਆਈਟਮਾਂ, ਜੋ ਰੂਟ ਨਿਯਮਾਂ, DNS ਨਿਯਮਾਂ ਅਤੇ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਉਪਲਬਧ ਹਨ।

**11**:

ਆਊਟਬਾਊਂਡਾਂ ਦੇ ਤਰਜੀਹੀ ਰੂਟਾਂ ਨਾਲ ਮੇਲ ਖਾਂਦਾ ਹੈ।
Tailscale ਲਈ: MagicDNS ਡੋਮੇਨ ਅਤੇ ਪੀਅਰਾਂ ਦੇ ਇਜਾਜ਼ਤ-ਪ੍ਰਾਪਤ IP। WireGuard ਲਈ: ਪੀਅਰਾਂ ਦੇ ਇਜਾਜ਼ਤ-ਪ੍ਰਾਪਤ IP।

**12**:

`local` DNS ਸਰਵਰ ਹੁਣ ਪਲੇਟਫ਼ਾਰਮ-ਨੇਟਿਵ ਰੈਜ਼ੋਲੂਸ਼ਨ ਵਰਤਦਾ ਹੈ:
Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ `getaddrinfo`/libresolv, Linux 'ਤੇ systemd-resolved DBus।
ਬਾਹਰ ਨਿਕਲਣ ਲਈ ਇੱਕ ਨਵਾਂ `prefer_go` ਵਿਕਲਪ ਉਪਲਬਧ ਹੈ।

[ਸਥਾਨਕ DNS](/configuration/dns/server/local/) ਦੇਖੋ।

**13**:

ਡਿਫ਼ੌਲਟ TCP keep-alive ਸ਼ੁਰੂਆਤੀ ਮਿਆਦ ਨੂੰ 10 ਮਿੰਟਾਂ ਤੋਂ ਅੱਪਡੇਟ ਕਰਕੇ 5 ਮਿੰਟ ਕਰ ਦਿੱਤਾ ਗਿਆ ਹੈ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#tcp_keep_alive) ਦੇਖੋ।

**14**:

ਸਪਸ਼ਟ ਤੌਰ 'ਤੇ ਸਰੋਤ ਪਤੇ ਨਾਲ ਬਾਈਂਡ ਕਰਨ ਵੇਲੇ Linux ਸਾਕਟ ਵਿਕਲਪ `IP_BIND_ADDRESS_NO_PORT` ਸਮਰਥਨ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।

ਇਹ ਕਈ ਕਨੈਕਸ਼ਨਾਂ ਲਈ ਇੱਕੋ ਸਰੋਤ ਪੋਰਟ ਦੀ ਮੁੜ-ਵਰਤੋਂ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੰਦਾ ਹੈ, ਜਿਸ ਨਾਲ ਉੱਚ-ਸਮਕਾਲੀਨ ਪ੍ਰੌਕਸੀ ਸਥਿਤੀਆਂ ਲਈ ਸਕੇਲੇਬਿਲਟੀ ਵਿੱਚ ਸੁਧਾਰ ਹੁੰਦਾ ਹੈ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#bind_address_no_port) ਦੇਖੋ।

**15**:

Tailscale ਐਂਡਪੁਆਇੰਟ ਹੁਣ ਟ੍ਰੈਫ਼ਿਕ ਨੂੰ ਸਿੱਧਾ ਸੰਭਾਲਣ ਲਈ ਇੱਕ ਸਿਸਟਮ TUN ਇੰਟਰਫ਼ੇਸ ਬਣਾ ਸਕਦਾ ਹੈ।
ਆਉਣ ਵਾਲੇ ਰਿਲੇਅ ਕਨੈਕਸ਼ਨਾਂ ਲਈ ਨਵੇਂ `relay_server_port` ਅਤੇ `relay_server_static_endpoints` ਵਿਕਲਪ।
ACL ਟੈਗ ਇਸ਼ਤਿਹਾਰ ਲਈ ਨਵਾਂ `advertise_tags` ਵਿਕਲਪ।

[Tailscale ਐਂਡਪੁਆਇੰਟ](/configuration/endpoint/tailscale/) ਦੇਖੋ।

**16**:

CCM (Claude Code Multiplexer) ਸੇਵਾ ਤੁਹਾਨੂੰ ਕਸਟਮ ਟੋਕਨਾਂ ਰਾਹੀਂ ਆਪਣੀ ਸਥਾਨਕ Claude Code ਸਬਸਕ੍ਰਿਪਸ਼ਨ
ਤੱਕ ਰਿਮੋਟ ਪਹੁੰਚ ਕਰਨ ਦਿੰਦੀ ਹੈ, ਜਿਸ ਨਾਲ ਰਿਮੋਟ ਕਲਾਇੰਟਾਂ 'ਤੇ OAuth ਪ੍ਰਮਾਣਿਕਤਾ ਦੀ ਲੋੜ ਖ਼ਤਮ ਹੋ ਜਾਂਦੀ ਹੈ।

[CCM](/configuration/service/ccm) ਦੇਖੋ।

**17**:

[OCM](/configuration/service/ocm) ਦੇਖੋ।

**18**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.13.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.24 ਦੀ ਲੋੜ ਹੈ।

**19**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.13.0 Android 5.0 ਦਾ ਸਮਰਥਨ ਕਰਨ ਵਾਲਾ ਆਖ਼ਰੀ ਵਰਜਨ ਹੋਵੇਗਾ,
ਅਤੇ ਉਹ ਵੀ ਸਿਰਫ਼ ਇੱਕ ਵੱਖਰੇ ਪੁਰਾਣੇ ਬਿਲਡ (`-legacy-android-5` ਪਿਛੇਤਰ ਨਾਲ) ਰਾਹੀਂ।

ਸਟੈਂਡਅਲੋਨ ਬਾਈਨਰੀਆਂ ਲਈ, ਘੱਟੋ-ਘੱਟ Android ਵਰਜਨ ਨੂੰ Android 6.0 ਤੱਕ ਵਧਾ ਦਿੱਤਾ ਗਿਆ ਹੈ,
ਕਿਉਂਕਿ Termux ਨੂੰ Android 7.0 ਜਾਂ ਇਸ ਤੋਂ ਬਾਅਦ ਵਾਲੇ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ।

**20**:

ਇਹ ਅੱਪਡੇਟ Chrome 120+ ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਾਂ ਲਈ ਗਾਇਬ ਪੈਡਿੰਗ ਐਕਸਟੈਂਸ਼ਨ ਨੂੰ ਠੀਕ ਕਰਦਾ ਹੈ।

ਇਸ ਤੋਂ ਇਲਾਵਾ, ਦਸਤਾਵੇਜ਼ਾਂ ਨੂੰ uTLS ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਿੰਗ ਕਮਜ਼ੋਰੀਆਂ ਬਾਰੇ ਚੇਤਾਵਨੀ ਨਾਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ ਹੈ।
ਬੁਨਿਆਦੀ ਆਰਕੀਟੈਕਚਰਲ ਸੀਮਾਵਾਂ ਕਾਰਨ ਸੈਂਸਰਸ਼ਿਪ ਤੋਂ ਬਚਣ ਲਈ uTLS ਦੀ ਸਿਫ਼ਾਰਸ਼ ਨਹੀਂ ਕੀਤੀ ਜਾਂਦੀ;
TLS ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਪ੍ਰਤੀਰੋਧ ਲਈ ਇਸ ਦੀ ਬਜਾਏ NaiveProxy ਵਰਤੋ।

#### 1.12.23

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-rc.5

* NaiveProxy ਆਊਟਬਾਊਂਡ ਲਈ `mipsle`, `mips64le`, `riscv64` ਅਤੇ `loong64` ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

#### 1.12.22

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-rc.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.21

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-rc.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.20

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-rc.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.19

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-beta.8

* `auto_redirect` ਲਈ ਫ਼ਾਲਬੈਕ ਰੂਟਿੰਗ ਨਿਯਮ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਿਸਟਮ ਡਿਫ਼ੌਲਟ ਨਿਯਮਾਂ (32766: main, 32767: default) ਤੋਂ ਬਾਅਦ ਜਾਂਚਿਆ ਜਾਣ ਵਾਲਾ ਇੱਕ ਫ਼ਾਲਬੈਕ iproute2 ਨਿਯਮ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ,
ਜੋ ਯਕੀਨੀ ਬਣਾਉਂਦਾ ਹੈ ਕਿ ਸਿਸਟਮ ਟੇਬਲਾਂ ਵਿੱਚ ਕੋਈ ਰੂਟ ਨਾ ਮਿਲਣ 'ਤੇ ਟ੍ਰੈਫ਼ਿਕ sing-box ਟੇਬਲ ਵੱਲ ਰੂਟ ਹੋਵੇ।

ਨਿਯਮ ਇੰਡੈਕਸ ਨੂੰ `auto_redirect_iproute2_fallback_rule_index` (ਡਿਫ਼ੌਲਟ: 32768) ਰਾਹੀਂ ਕਸਟਮਾਈਜ਼ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

#### 1.12.18

* `auto_redirect` ਲਈ ਫ਼ਾਲਬੈਕ ਰੂਟਿੰਗ ਨਿਯਮ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਿਸਟਮ ਡਿਫ਼ੌਲਟ ਨਿਯਮਾਂ (32766: main, 32767: default) ਤੋਂ ਬਾਅਦ ਜਾਂਚਿਆ ਜਾਣ ਵਾਲਾ ਇੱਕ ਫ਼ਾਲਬੈਕ iproute2 ਨਿਯਮ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ,
ਜੋ ਯਕੀਨੀ ਬਣਾਉਂਦਾ ਹੈ ਕਿ ਸਿਸਟਮ ਟੇਬਲਾਂ ਵਿੱਚ ਕੋਈ ਰੂਟ ਨਾ ਮਿਲਣ 'ਤੇ ਟ੍ਰੈਫ਼ਿਕ sing-box ਟੇਬਲ ਵੱਲ ਰੂਟ ਹੋਵੇ।

ਨਿਯਮ ਇੰਡੈਕਸ ਨੂੰ `auto_redirect_iproute2_fallback_rule_index` (ਡਿਫ਼ੌਲਟ: 32768) ਰਾਹੀਂ ਕਸਟਮਾਈਜ਼ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

#### 1.13.0-beta.6

* uTLS ਨੂੰ v1.8.2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਇਹ ਅੱਪਡੇਟ Chrome 120+ ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਾਂ ਲਈ ਗਾਇਬ ਪੈਡਿੰਗ ਐਕਸਟੈਂਸ਼ਨ ਨੂੰ ਠੀਕ ਕਰਦਾ ਹੈ।

ਇਸ ਤੋਂ ਇਲਾਵਾ, ਦਸਤਾਵੇਜ਼ਾਂ ਨੂੰ uTLS ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਿੰਗ ਕਮਜ਼ੋਰੀਆਂ ਬਾਰੇ ਚੇਤਾਵਨੀ ਨਾਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ ਹੈ।
ਬੁਨਿਆਦੀ ਆਰਕੀਟੈਕਚਰਲ ਸੀਮਾਵਾਂ ਕਾਰਨ ਸੈਂਸਰਸ਼ਿਪ ਤੋਂ ਬਚਣ ਲਈ uTLS ਦੀ ਸਿਫ਼ਾਰਸ਼ ਨਹੀਂ ਕੀਤੀ ਜਾਂਦੀ;
TLS ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਪ੍ਰਤੀਰੋਧ ਲਈ ਇਸ ਦੀ ਬਜਾਏ NaiveProxy ਵਰਤੋ।

#### 1.12.17

* uTLS ਨੂੰ v1.8.2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਇਹ ਅੱਪਡੇਟ Chrome 120+ ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਾਂ ਲਈ ਗਾਇਬ ਪੈਡਿੰਗ ਐਕਸਟੈਂਸ਼ਨ ਨੂੰ ਠੀਕ ਕਰਦਾ ਹੈ।

ਇਸ ਤੋਂ ਇਲਾਵਾ, ਦਸਤਾਵੇਜ਼ਾਂ ਨੂੰ uTLS ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਿੰਗ ਕਮਜ਼ੋਰੀਆਂ ਬਾਰੇ ਚੇਤਾਵਨੀ ਨਾਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ ਹੈ।
ਬੁਨਿਆਦੀ ਆਰਕੀਟੈਕਚਰਲ ਸੀਮਾਵਾਂ ਕਾਰਨ ਸੈਂਸਰਸ਼ਿਪ ਤੋਂ ਬਚਣ ਲਈ uTLS ਦੀ ਸਿਫ਼ਾਰਸ਼ ਨਹੀਂ ਕੀਤੀ ਜਾਂਦੀ;
TLS ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਪ੍ਰਤੀਰੋਧ ਲਈ ਇਸ ਦੀ ਬਜਾਏ NaiveProxy ਵਰਤੋ।

#### 1.13.0-beta.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.16

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ਰਾਹੀਂ ਸੰਰਚਨਾਵਾਂ ਸਾਂਝੀਆਂ ਕਰਨ ਲਈ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Android: Xposed ਰਾਹੀਂ VPN ਖੋਜ ਦਾ ਵਿਰੋਧ ਕਰਨ ਲਈ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* quic-go ਨੂੰ v0.59.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-beta.2

* ਡਾਇਲ ਫ਼ੀਲਡਾਂ ਲਈ `bind_address_no_port` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਪਸ਼ਟ ਤੌਰ 'ਤੇ ਸਰੋਤ ਪਤੇ ਨਾਲ ਬਾਈਂਡ ਕਰਨ ਵੇਲੇ Linux ਸਾਕਟ ਵਿਕਲਪ `IP_BIND_ADDRESS_NO_PORT` ਸਮਰਥਨ ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।

ਇਹ ਕਈ ਕਨੈਕਸ਼ਨਾਂ ਲਈ ਇੱਕੋ ਸਰੋਤ ਪੋਰਟ ਦੀ ਮੁੜ-ਵਰਤੋਂ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੰਦਾ ਹੈ, ਜਿਸ ਨਾਲ ਉੱਚ-ਸਮਕਾਲੀਨ ਪ੍ਰੌਕਸੀ ਸਥਿਤੀਆਂ ਲਈ ਸਕੇਲੇਬਿਲਟੀ ਵਿੱਚ ਸੁਧਾਰ ਹੁੰਦਾ ਹੈ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#bind_address_no_port) ਦੇਖੋ।

#### 1.13.0-beta.1

* Tailscale ਐਂਡਪੁਆਇੰਟ ਲਈ ਸਿਸਟਮ ਇੰਟਰਫ਼ੇਸ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Tailscale ਐਂਡਪੁਆਇੰਟ ਹੁਣ ਟ੍ਰੈਫ਼ਿਕ ਨੂੰ ਸਿੱਧਾ ਸੰਭਾਲਣ ਲਈ ਇੱਕ ਸਿਸਟਮ TUN ਇੰਟਰਫ਼ੇਸ ਬਣਾ ਸਕਦਾ ਹੈ।

[Tailscale ਐਂਡਪੁਆਇੰਟ](/configuration/endpoint/tailscale/#system_interface) ਦੇਖੋ।

#### 1.12.15

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.36

* quic-go ਨੂੰ v0.57.1 'ਤੇ ਡਾਊਨਗ੍ਰੇਡ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.35

* `auto_redirect` ਲਈ ਪ੍ਰੀ-ਮੈਚ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`auto_redirect` ਹੁਣ ਤੁਹਾਨੂੰ ਰੂਟਿੰਗ ਨਿਯਮਾਂ ਦੇ ਆਧਾਰ 'ਤੇ ਕਨੈਕਸ਼ਨਾਂ ਲਈ sing-box ਨੂੰ ਬਾਈਪਾਸ ਕਰਨ ਦਿੰਦਾ ਹੈ।

ਇਸ ਵਿਸ਼ੇਸ਼ਤਾ ਦਾ ਸਮਰਥਨ ਕਰਨ ਲਈ ਇੱਕ ਨਵਾਂ ਨਿਯਮ ਐਕਸ਼ਨ `bypass` ਪੇਸ਼ ਕੀਤਾ ਗਿਆ ਹੈ। ਪ੍ਰੀ-ਮੈਚ ਦੌਰਾਨ ਮੇਲ ਖਾਣ 'ਤੇ,
ਕਨੈਕਸ਼ਨ sing-box ਨੂੰ ਬਾਈਪਾਸ ਕਰੇਗਾ ਅਤੇ ਸਿੱਧਾ ਕਨੈਕਟ ਹੋਵੇਗਾ।

ਇਸ ਵਿਸ਼ੇਸ਼ਤਾ ਲਈ `auto_redirect` ਸਮਰੱਥ ਵਾਲੇ Linux ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ।

[ਪ੍ਰੀ-ਮੈਚ](/configuration/shared/pre-match/) ਅਤੇ [ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#bypass) ਦੇਖੋ।

#### 1.13.0-alpha.34

* Chrome Root Store ਸਰਟੀਫ਼ਿਕੇਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ACME DNS-01 ਚੈਲੇਂਜ ਪ੍ਰਦਾਤਾਵਾਂ ਲਈ ਨਵੇਂ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* Linux ਅਤੇ Windows ਲਈ Wi-Fi ਸਥਿਤੀ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* naiveproxy ਨੂੰ 143.0.7499.109 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* quic-go ਨੂੰ v0.58.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* tailscale ਨੂੰ v1.92.4 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* go1.23 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **4**
* Android 5.0 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **5**

**1**:

`mozilla` ਦੇ ਨਾਲ ਇੱਕ ਨਵੇਂ ਸਰਟੀਫ਼ਿਕੇਟ ਸਟੋਰ ਵਿਕਲਪ ਵਜੋਂ `chrome` ਸ਼ਾਮਲ ਕਰਦਾ ਹੈ।
ਦੋਵੇਂ ਸਟੋਰ ਚੀਨ-ਆਧਾਰਿਤ CA ਸਰਟੀਫ਼ਿਕੇਟਾਂ ਨੂੰ ਫ਼ਿਲਟਰ ਕਰਕੇ ਬਾਹਰ ਕੱਢਦੇ ਹਨ।

[ਸਰਟੀਫ਼ਿਕੇਟ](/configuration/certificate/#store) ਦੇਖੋ।

**2**:

[DNS-01 ਚੈਲੇਂਜ](/configuration/shared/dns01_challenge/) ਦੇਖੋ।

**3**:

sing-box ਹੁਣ `wifi_ssid` ਅਤੇ `wifi_bssid` ਦੇ ਆਧਾਰ 'ਤੇ ਰੂਟਿੰਗ ਨਿਯਮਾਂ ਨੂੰ ਸਮਰੱਥ ਕਰਨ ਲਈ Linux ਅਤੇ Windows 'ਤੇ Wi-Fi ਸਥਿਤੀ ਦੀ ਨਿਗਰਾਨੀ ਕਰ ਸਕਦਾ ਹੈ।

[Wi-Fi ਸਥਿਤੀ](/configuration/shared/wifi-state/) ਦੇਖੋ।

**4**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.13.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.24 ਦੀ ਲੋੜ ਹੈ।

**5**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.13.0 Android 5.0 ਦਾ ਸਮਰਥਨ ਕਰਨ ਵਾਲਾ ਆਖ਼ਰੀ ਵਰਜਨ ਹੋਵੇਗਾ,
ਅਤੇ ਉਹ ਵੀ ਸਿਰਫ਼ ਇੱਕ ਵੱਖਰੇ ਪੁਰਾਣੇ ਬਿਲਡ (`-legacy-android-5` ਪਿਛੇਤਰ ਨਾਲ) ਰਾਹੀਂ।

ਸਟੈਂਡਅਲੋਨ ਬਾਈਨਰੀਆਂ ਲਈ, ਘੱਟੋ-ਘੱਟ Android ਵਰਜਨ ਨੂੰ Android 6.0 ਤੱਕ ਵਧਾ ਦਿੱਤਾ ਗਿਆ ਹੈ,
ਕਿਉਂਕਿ Termux ਨੂੰ Android 7.0 ਜਾਂ ਇਸ ਤੋਂ ਬਾਅਦ ਵਾਲੇ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ।

#### 1.12.14

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.33

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.32

* NaiveProxy ਆਊਟਬਾਊਂਡ ਲਈ `certificate_public_key_sha256` ਵਿਕਲਪ ਹਟਾਇਆ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਵੈ-ਦਸਤਖ਼ਤ ਕੀਤੇ ਸਰਟੀਫ਼ਿਕੇਟ ਟ੍ਰੈਫ਼ਿਕ ਵਿਵਹਾਰ ਨੂੰ ਕਾਫ਼ੀ ਬਦਲ ਦਿੰਦੇ ਹਨ, ਜੋ ਟ੍ਰੈਫ਼ਿਕ ਵਿਸ਼ਲੇਸ਼ਣ ਦਾ ਵਿਰੋਧ ਕਰਨ
ਲਈ NaiveProxy ਦੇ ਡਿਜ਼ਾਈਨ ਦੇ ਉਦੇਸ਼ ਨੂੰ ਨਾਕਾਮ ਕਰ ਦਿੰਦਾ ਹੈ।
ਇਸ ਕਾਰਨ, ਅਤੇ ਰੱਖ-ਰਖਾਅ ਦੀ ਲਾਗਤ ਕਾਰਨ, `certificate_public_key_sha256` ਦਾ ਸਮਰਥਨ ਜਾਰੀ ਰੱਖਣ ਦਾ ਕੋਈ
ਕਾਰਨ ਨਹੀਂ ਹੈ, ਜੋ ਸਵੈ-ਦਸਤਖ਼ਤ ਕੀਤੇ ਸਰਟੀਫ਼ਿਕੇਟਾਂ ਦੀ ਵਰਤੋਂ ਨੂੰ ਸਰਲ ਬਣਾਉਣ ਲਈ ਬਣਾਇਆ ਗਿਆ ਸੀ।

#### 1.13.0-alpha.31

* NaiveProxy ਆਊਟਬਾਊਂਡ ਲਈ QUIC ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* NaiveProxy ਲਈ QUIC ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

NaiveProxy ਆਊਟਬਾਊਂਡ ਹੁਣ QUIC ਦਾ ਸਮਰਥਨ ਕਰਦਾ ਹੈ।

[NaiveProxy ਆਊਟਬਾਊਂਡ](/configuration/outbound/naive/#quic) ਦੇਖੋ।

**2**:

NaiveProxy ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ ਹੁਣ BBR ਅਤੇ BBRv2 ਸਮੇਤ ਸੰਰਚਨਾਯੋਗ QUIC ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ
ਐਲਗੋਰਿਦਮਾਂ ਦਾ ਸਮਰਥਨ ਕਰਦੇ ਹਨ।

[NaiveProxy ਇਨਬਾਊਂਡ](/configuration/inbound/naive/#quic_congestion_control) ਅਤੇ [NaiveProxy ਆਊਟਬਾਊਂਡ](/configuration/outbound/naive/#quic_congestion_control) ਦੇਖੋ।

#### 1.13.0-alpha.30

* NaiveProxy ਆਊਟਬਾਊਂਡ ਲਈ ECH ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* `tls.ech.query_server_name` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* Windows 'ਤੇ NaiveProxy ਆਊਟਬਾਊਂਡ ਠੀਕ ਕੀਤਾ ਗਿਆ **3**
* OpenAI Codex Multiplexer ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **4**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[NaiveProxy ਆਊਟਬਾਊਂਡ](/configuration/outbound/naive/#tls) ਦੇਖੋ।

**2**:

[TLS](/configuration/shared/tls/#query_server_name) ਦੇਖੋ।

**3**:

ਹਰ Windows ਰੀਲੀਜ਼ ਵਿੱਚ ਹੁਣ `libcronet.dll` ਸ਼ਾਮਲ ਹੁੰਦਾ ਹੈ।
ਯਕੀਨੀ ਬਣਾਓ ਕਿ ਇਹ ਫ਼ਾਈਲ `sing-box.exe` ਵਾਲੀ ਡਾਇਰੈਕਟਰੀ ਵਿੱਚ ਜਾਂ `PATH` ਵਿੱਚ ਸੂਚੀਬੱਧ ਡਾਇਰੈਕਟਰੀ ਵਿੱਚ ਹੋਵੇ।

**4**:

[OCM](/configuration/service/ocm) ਦੇਖੋ।

#### 1.13.0-alpha.29

* naiveproxy ਆਊਟਬਾਊਂਡ ਲਈ UDP over TCP ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[NaiveProxy ਆਊਟਬਾਊਂਡ](/configuration/outbound/naive/#udp_over_tcp) ਦੇਖੋ।

#### 1.13.0-alpha.28

* naiveproxy ਆਊਟਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਡਾਇਲ ਫ਼ੀਲਡਾਂ ਲਈ `disable_tcp_keep_alive`, `tcp_keep_alive` ਅਤੇ `tcp_keep_alive_interval` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* ਡਿਫ਼ੌਲਟ TCP keep-alive ਸ਼ੁਰੂਆਤੀ ਮਿਆਦ ਨੂੰ 10 ਮਿੰਟਾਂ ਤੋਂ ਅੱਪਡੇਟ ਕਰਕੇ 5 ਮਿੰਟ ਕੀਤਾ ਗਿਆ
* quic-go ਨੂੰ v0.57.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਿਰਫ਼ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ, Android, Windows ਅਤੇ ਕੁਝ Linux ਆਰਕੀਟੈਕਚਰਾਂ 'ਤੇ ਉਪਲਬਧ।

[NaiveProxy ਆਊਟਬਾਊਂਡ](/configuration/outbound/naive/) ਦੇਖੋ।

**2**:

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#tcp_keep_alive) ਦੇਖੋ।

* __ਬਦਕਿਸਮਤੀ ਨਾਲ, ਗ਼ੈਰ-ਤਕਨੀਕੀ ਕਾਰਨਾਂ ਕਰਕੇ, ਅਸੀਂ ਇਸ ਸਮੇਂ macOS ਕਲਾਇੰਟ ਦੇ ਸਟੈਂਡਅਲੋਨ ਵਰਜਨ ਨੂੰ ਨੋਟਰਾਈਜ਼ ਕਰਨ ਵਿੱਚ ਅਸਮਰੱਥ ਹਾਂ:
ਕਿਉਂਕਿ ਸਿਸਟਮ ਐਕਸਟੈਂਸ਼ਨਾਂ ਨੂੰ ਕੰਮ ਕਰਨ ਲਈ ਦਸਤਖ਼ਤਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ, ਸਾਨੂੰ ਅਸਥਾਈ ਤੌਰ 'ਤੇ ਇਸ ਦੀ ਰੀਲੀਜ਼ ਰੋਕਣੀ ਪਈ ਹੈ।__

__ਅਸੀਂ App Store ਰੀਲੀਜ਼ ਸਮੱਸਿਆ ਨੂੰ ਠੀਕ ਕਰਨ ਅਤੇ ਇੱਕ ਨਵਾਂ ਸਟੈਂਡਅਲੋਨ ਡੈਸਕਟਾਪ ਕਲਾਇੰਟ ਲਾਂਚ ਕਰਨ ਦੀ ਯੋਜਨਾ ਬਣਾ ਰਹੇ ਹਾਂ, ਪਰ ਉਦੋਂ ਤੱਕ,
ਸਿਰਫ਼ TestFlight 'ਤੇ ਕਲਾਇੰਟ ਹੀ ਉਪਲਬਧ ਹੋਣਗੇ (ਜਦ ਤੱਕ ਤੁਹਾਡੇ ਕੋਲ Apple Developer Program ਨਾ ਹੋਵੇ ਅਤੇ ਤੁਸੀਂ ਸੋਰਸ ਕੋਡ ਤੋਂ ਕੰਪਾਈਲ ਨਾ ਕਰੋ)।__


#### 1.12.13

* naive ਇਨਬਾਊਂਡ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

__ਬਦਕਿਸਮਤੀ ਨਾਲ, ਗ਼ੈਰ-ਤਕਨੀਕੀ ਕਾਰਨਾਂ ਕਰਕੇ, ਅਸੀਂ ਇਸ ਸਮੇਂ macOS ਕਲਾਇੰਟ ਦੇ ਸਟੈਂਡਅਲੋਨ ਵਰਜਨ ਨੂੰ ਨੋਟਰਾਈਜ਼ ਕਰਨ ਵਿੱਚ ਅਸਮਰੱਥ ਹਾਂ:
ਕਿਉਂਕਿ ਸਿਸਟਮ ਐਕਸਟੈਂਸ਼ਨਾਂ ਨੂੰ ਕੰਮ ਕਰਨ ਲਈ ਦਸਤਖ਼ਤਾਂ ਦੀ ਲੋੜ ਹੁੰਦੀ ਹੈ, ਸਾਨੂੰ ਅਸਥਾਈ ਤੌਰ 'ਤੇ ਇਸ ਦੀ ਰੀਲੀਜ਼ ਰੋਕਣੀ ਪਈ ਹੈ।__

__ਅਸੀਂ App Store ਰੀਲੀਜ਼ ਸਮੱਸਿਆ ਨੂੰ ਠੀਕ ਕਰਨ ਅਤੇ ਇੱਕ ਨਵਾਂ ਸਟੈਂਡਅਲੋਨ ਡੈਸਕਟਾਪ ਕਲਾਇੰਟ ਲਾਂਚ ਕਰਨ ਦੀ ਯੋਜਨਾ ਬਣਾ ਰਹੇ ਹਾਂ, ਪਰ ਉਦੋਂ ਤੱਕ,
ਸਿਰਫ਼ TestFlight 'ਤੇ ਕਲਾਇੰਟ ਹੀ ਉਪਲਬਧ ਹੋਣਗੇ (ਜਦ ਤੱਕ ਤੁਹਾਡੇ ਕੋਲ Apple Developer Program ਨਾ ਹੋਵੇ ਅਤੇ ਤੁਸੀਂ ਸੋਰਸ ਕੋਡ ਤੋਂ ਕੰਪਾਈਲ ਨਾ ਕਰੋ)।__

#### 1.12.12

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.26

* quic-go ਨੂੰ v0.55.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* hysteria2 ਵਿੱਚ ਮੈਮੋਰੀ ਲੀਕ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.24

* Claude Code Multiplexer ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

CCM (Claude Code Multiplexer) ਸੇਵਾ ਤੁਹਾਨੂੰ ਕਸਟਮ ਟੋਕਨਾਂ ਰਾਹੀਂ ਆਪਣੀ ਸਥਾਨਕ Claude Code ਸਬਸਕ੍ਰਿਪਸ਼ਨ ਤੱਕ ਰਿਮੋਟ ਪਹੁੰਚ ਕਰਨ ਦਿੰਦੀ ਹੈ, ਜਿਸ ਨਾਲ ਰਿਮੋਟ ਕਲਾਇੰਟਾਂ 'ਤੇ OAuth ਪ੍ਰਮਾਣਿਕਤਾ ਦੀ ਲੋੜ ਖ਼ਤਮ ਹੋ ਜਾਂਦੀ ਹੈ।

[CCM](/configuration/service/ccm) ਦੇਖੋ।

#### 1.13.0-alpha.23

* MPTCP ਨਾਲ ਅਨੁਕੂਲਤਾ ਠੀਕ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`auto_redirect` ਹੁਣ ਅਨੁਕੂਲਤਾ ਦੀਆਂ ਸਮੱਸਿਆਵਾਂ ਨੂੰ ਠੀਕ ਕਰਨ ਲਈ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ MPTCP ਕਨੈਕਸ਼ਨਾਂ ਨੂੰ ਰੱਦ ਕਰਦਾ ਹੈ। ਤੁਸੀਂ ਨਵੇਂ `exclude_mptcp` ਵਿਕਲਪ ਰਾਹੀਂ ਇਸ ਨੂੰ sing-box ਬਾਈਪਾਸ ਕਰਨ ਲਈ ਬਦਲ ਸਕਦੇ ਹੋ।

[TUN](/configuration/inbound/tun/#exclude_mptcp) ਦੇਖੋ।

#### 1.13.0-alpha.22

* uTLS ਨੂੰ v1.8.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਇਸ ਅੱਪਡੇਟ ਵਿੱਚ ਇੱਕ ਗੰਭੀਰ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ ਹੈ ਜਿਸ ਕਾਰਨ ਨਕਲੀ Chrome ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਪਛਾਣੇ ਜਾ ਸਕਦੇ ਸਨ। <https://github.com/refraction-networking/utls/pull/375> ਦੇਖੋ।

#### 1.12.10

* uTLS ਨੂੰ v1.8.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਇਸ ਅੱਪਡੇਟ ਵਿੱਚ ਇੱਕ ਗੰਭੀਰ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ ਹੈ ਜਿਸ ਕਾਰਨ ਨਕਲੀ Chrome ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਪਛਾਣੇ ਜਾ ਸਕਦੇ ਸਨ। <https://github.com/refraction-networking/utls/pull/375> ਦੇਖੋ।

#### 1.13.0-alpha.21

* ਕਲਾਇੰਟ ਵਿਕਲਪਾਂ ਵਿੱਚ ਗੁੰਮ mTLS ਸਮਰਥਨ ਬਹਾਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

[TLS](/configuration/shared/tls/) ਦੇਖੋ।

#### 1.12.9

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.16

* TLS ਵਿਕਲਪਾਂ ਲਈ ਕਰਵ ਤਰਜੀਹਾਂ, ਪਿੰਨ ਕੀਤੀ ਪਬਲਿਕ ਕੀ SHA256 ਅਤੇ mTLS ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

[TLS](/configuration/shared/tls/) ਦੇਖੋ।

#### 1.13.0-alpha.15

* quic-go ਨੂੰ v0.54.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ v20250811 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* Tailscale ਨੂੰ v1.86.5 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.8

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.13.0-alpha.10

* kTLS ਸਮਰਥਨ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

kTLS ਹੁਣ uTLS ਤੋਂ ਇਲਾਵਾ ਹੋਰ ਕਸਟਮ TLS ਲਾਗੂਕਰਨਾਂ ਨਾਲ ਵੀ ਅਨੁਕੂਲ ਹੈ।

#### 1.12.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.0

* DNS ਸਰਵਰ ਮੁੜ ਬਣਾਏ ਗਏ **1**
* ਡੋਮੇਨ ਰਿਜ਼ੌਲਵਰ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ**2**
* ਰੂਟ ਵਿਕਲਪਾਂ ਅਤੇ ਆਊਟਬਾਊਂਡ TLS ਵਿਕਲਪਾਂ ਵਿੱਚ TLS ਫ੍ਰੈਗਮੈਂਟ ਅਤੇ ਰਿਕਾਰਡ ਫ੍ਰੈਗਮੈਂਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* ਸਰਟੀਫ਼ਿਕੇਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **4**
* Tailscale ਐਂਡਪੁਆਇੰਟ ਅਤੇ DNS ਸਰਵਰ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **5**
* go1.22 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **6**
* AnyTLS ਪ੍ਰੋਟੋਕੋਲ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **7**
* ਸਟੈਂਡਰਡ ਲਾਇਬ੍ਰੇਰੀ ਦਾ ECH ਲਾਗੂਕਰਨ ਅਪਣਾਇਆ ਗਿਆ **8**
* NTP ਸਨਿਫ਼ਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **9**
* ShadowTLS ਇਨਬਾਊਂਡ ਲਈ ਵਾਈਲਡਕਾਰਡ SNI ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **10**
* `auto_redirect` ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **11**
* ਲਿਸਨਰਾਂ ਲਈ ਕੰਟਰੋਲ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **12**
* DERP ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **13**
* Resolved ਸੇਵਾ ਅਤੇ DNS ਸਰਵਰ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **14**
* SSM API ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **15**
* tun ਲਈ ਲੂਪਬੈਕ ਪਤੇ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **16**
* Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ tun ਦੇ ਪ੍ਰਦਰਸ਼ਨ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **17**
* quic-go ਨੂੰ v0.52.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ 20250319.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਸਟੋਰਾਂ ਵਿੱਚ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਦੀ ਸਥਿਤੀ ਅੱਪਡੇਟ ਕੀਤੀ ਗਈ **18**

**1**:

ਬਿਹਤਰ ਪ੍ਰਦਰਸ਼ਨ ਅਤੇ ਵਧਦੀ ਮੰਗ ਨੂੰ ਸੰਭਾਲਣ ਲਈ DNS ਸਰਵਰ ਮੁੜ ਬਣਾਏ ਗਏ ਹਨ।

[DNS ਸਰਵਰ](/configuration/dns/server/) ਦੇਖੋ।

ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [ਨਵੇਂ DNS ਸਰਵਰ ਫ਼ਾਰਮੈਟ ਅਪਣਾਓ](/migration/#ਨਵੇਂ-dns-ਸਰਵਰ-ਫ਼ਾਰਮੈਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-to-new-dns-server-formats) ਦੇਖੋ।

sing-box 1.14.0 ਵਿੱਚ ਪੁਰਾਣੇ ਫ਼ਾਰਮੈਟਾਂ ਲਈ ਸਮਰਥਨ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।

**2**:

ਪੁਰਾਣੇ `outbound` DNS ਨਿਯਮ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਹਨ ਅਤੇ ਇਨ੍ਹਾਂ ਦੀ ਥਾਂ ਨਵਾਂ `domain_resolver` ਵਿਕਲਪ ਵਰਤਿਆ ਜਾ ਸਕਦਾ ਹੈ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#domain_resolver) ਅਤੇ [ਰੂਟ](/configuration/route/#default_domain_resolver) ਦੇਖੋ।

ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [ਆਊਟਬਾਊਂਡ DNS ਨਿਯਮ ਆਈਟਮਾਂ ਨੂੰ ਡੋਮੇਨ ਰਿਜ਼ੌਲਵਰ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਆਊਟਬਾਊਂਡ-dns-ਨਿਯਮ-ਆਈਟਮਾਂ-ਨੂੰ-ਡੋਮੇਨ-ਰਿਜ਼ਾਲਵਰ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-outbound-dns-rule-items-to-domain-resolver) ਦੇਖੋ।

**3**:

[ਰੂਟ ਐਕਸ਼ਨ](/configuration/route/rule_action/#tls_fragment) ਅਤੇ [TLS](/configuration/shared/tls/) ਦੇਖੋ।

**4**:

ਨਵੇਂ ਸਰਟੀਫ਼ਿਕੇਟ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ ਭਰੋਸੇਯੋਗ X509 CA ਸਰਟੀਫ਼ਿਕੇਟਾਂ ਦੀ ਡਿਫ਼ੌਲਟ ਸੂਚੀ ਦਾ ਪ੍ਰਬੰਧ ਕਰ ਸਕਦੇ ਹੋ।

ਸਿਸਟਮ ਸਰਟੀਫ਼ਿਕੇਟ ਸੂਚੀ ਲਈ Go ਵੱਲੋਂ Android ਦੇ ਭਰੋਸੇਯੋਗ ਸਰਟੀਫ਼ਿਕੇਟ ਸਹੀ ਢੰਗ ਨਾਲ ਨਾ ਪੜ੍ਹਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ।

ਤੁਸੀਂ ਇਸ ਦੀ ਥਾਂ Mozilla Included List ਵੀ ਵਰਤ ਸਕਦੇ ਹੋ ਜਾਂ ਖ਼ੁਦ ਭਰੋਸੇਯੋਗ ਸਰਟੀਫ਼ਿਕੇਟ ਜੋੜ ਸਕਦੇ ਹੋ।

[ਸਰਟੀਫ਼ਿਕੇਟ](/configuration/certificate/) ਦੇਖੋ।

**5**:

[Tailscale](/configuration/endpoint/tailscale/) ਦੇਖੋ।

**6**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.12.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.23 ਦੀ ਲੋੜ ਹੈ।

Windows 7 ਦੇ ਵਰਤੋਂਕਾਰਾਂ ਲਈ ਪੁਰਾਣੀਆਂ ਬਾਈਨਰੀਆਂ ਹੁਣ Go 1.23 ਅਤੇ [MetaCubeX/go](https://github.com/MetaCubeX/go) ਦੇ ਪੈਚਾਂ ਨਾਲ ਕੰਪਾਈਲ ਹੁੰਦੀਆਂ ਰਹਿਣਗੀਆਂ।

**7**:

ਨਵੇਂ AnyTLS ਪ੍ਰੋਟੋਕੋਲ ਦਾ ਦਾਅਵਾ ਹੈ ਕਿ ਇਹ TLS ਪ੍ਰੌਕਸੀ ਟ੍ਰੈਫ਼ਿਕ ਦੀਆਂ ਪਛਾਣਨਯੋਗ ਖ਼ਾਸੀਅਤਾਂ ਘਟਾਉਂਦਾ ਹੈ। ਇਸ ਵਿੱਚ ਮਲਟੀਪਲੈਕਸਿੰਗ ਦਾ ਨਵਾਂ ਤਰੀਕਾ ਵੀ ਸ਼ਾਮਲ ਹੈ।

[AnyTLS ਇਨਬਾਊਂਡ](/configuration/inbound/anytls/) ਅਤੇ [AnyTLS ਆਊਟਬਾਊਂਡ](/configuration/outbound/anytls/) ਦੇਖੋ।

**8**:

[TLS](/configuration/shared/tls) ਦੇਖੋ।

ਬਿਲਡ ਟੈਗ `with_ech` ਦੀ ਹੁਣ ਲੋੜ ਨਹੀਂ ਰਹੀ ਅਤੇ ਇਸ ਨੂੰ ਹਟਾ ਦਿੱਤਾ ਗਿਆ ਹੈ।

**9**:

[ਪ੍ਰੋਟੋਕੋਲ ਸਨਿਫ਼ਿੰਗ](/configuration/route/sniff/) ਦੇਖੋ।

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) ਦੇਖੋ।

**11**:

ਹੁਣ `auto_redirect` tun ਅਤੇ Docker ਬ੍ਰਿਜ ਨੈੱਟਵਰਕਾਂ ਵਿਚਕਾਰ ਅਨੁਕੂਲਤਾ ਦੀਆਂ ਸਮੱਸਿਆਵਾਂ ਠੀਕ ਕਰਦਾ ਹੈ। [Tun](/configuration/inbound/tun/#auto_redirect) ਦੇਖੋ।

**12**:

ਤੁਸੀਂ ਹੁਣ ਲਿਸਨ ਫ਼ੀਲਡਾਂ ਵਿੱਚ `bind_interface`, `routing_mark` ਅਤੇ `reuse_addr` ਸੈੱਟ ਕਰ ਸਕਦੇ ਹੋ।

[ਲਿਸਨ ਫ਼ੀਲਡ](/configuration/shared/listen/) ਦੇਖੋ।

**13**:

DERP ਸੇਵਾ [derper](https://pkg.go.dev/tailscale.com/cmd/derper) ਵਰਗਾ ਇੱਕ Tailscale DERP ਸਰਵਰ ਹੈ।

[DERP ਸੇਵਾ](/configuration/service/derp/) ਦੇਖੋ।

**14**:

Resolved ਸੇਵਾ ਇੱਕ ਨਕਲੀ systemd-resolved DBUS ਸੇਵਾ ਹੈ ਜੋ ਹੋਰ ਪ੍ਰੋਗਰਾਮਾਂ (ਜਿਵੇਂ NetworkManager) ਤੋਂ DNS ਸੈਟਿੰਗਾਂ ਪ੍ਰਾਪਤ ਕਰਦੀ ਹੈ ਅਤੇ DNS ਰੈਜ਼ੋਲੂਸ਼ਨ ਪ੍ਰਦਾਨ ਕਰਦੀ ਹੈ।

[Resolved ਸੇਵਾ](/configuration/service/resolved/) ਅਤੇ [Resolved DNS ਸਰਵਰ](/configuration/dns/server/resolved/) ਦੇਖੋ।

**15**:

SSM API ਸੇਵਾ Shadowsocks ਸਰਵਰਾਂ ਦਾ ਪ੍ਰਬੰਧ ਕਰਨ ਲਈ ਇੱਕ RESTful API ਸਰਵਰ ਹੈ।

[SSM API ਸੇਵਾ](/configuration/service/ssm-api/) ਦੇਖੋ।

**16**:

TUN ਵਿੱਚ ਹੁਣ SideStore ਦਾ StosVPN ਲਾਗੂ ਕੀਤਾ ਗਿਆ ਹੈ।

[Tun](/configuration/inbound/tun/#loopback_address) ਦੇਖੋ।

**17**:

ਅਸੀਂ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ tun ਇਨਬਾਊਂਡ ਦੇ ਪ੍ਰਦਰਸ਼ਨ ਵਿੱਚ ਵੱਡਾ ਸੁਧਾਰ ਕੀਤਾ ਹੈ, ਖ਼ਾਸ ਕਰਕੇ gVisor ਸਟੈਕ ਵਿੱਚ।

ਹੇਠਲੇ ਅੰਕੜੇ M4 MacBook Pro 'ਤੇ [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) ਵਰਤ ਕੇ ਕੀਤੀ ਜਾਂਚ ਤੋਂ ਮਿਲੇ ਹਨ।

| ਵਰਜਨ | ਸਟੈਕ | MTU | ਅੱਪਲੋਡ | ਡਾਊਨਲੋਡ |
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

ਸਾਨੂੰ App Store ਅਤੇ Play Store 'ਤੇ ਆਪਣੀਆਂ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਵਿੱਚ ਅਜੇ ਵੀ ਮੁਸ਼ਕਲਾਂ ਆ ਰਹੀਆਂ ਹਨ। ਜਦੋਂ ਤੱਕ ਅਸੀਂ ਐਪਾਂ ਨੂੰ ਮੁੜ ਲਿਖ ਕੇ ਜਮ੍ਹਾਂ ਨਹੀਂ ਕਰਵਾਉਂਦੇ, ਇਨ੍ਹਾਂ ਨੂੰ ਵਾਪਸ ਲਿਆਉਣਾ ਸੰਭਵ ਨਹੀਂ ਹੈ। ਇਸ ਲਈ ਇਸ ਰੀਲੀਜ਼ ਤੋਂ ਬਾਅਦ ਅਸੀਂ ਇਹ ਸੂਚਨਾ ਉਦੋਂ ਹੀ ਦੁਹਰਾਵਾਂਗੇ ਜਦੋਂ ਕੋਈ ਨਵੀਂ ਜਾਣਕਾਰੀ ਹੋਵੇਗੀ।

### 1.11.15

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.32

* Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ tun ਦੇ ਪ੍ਰਦਰਸ਼ਨ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਅਸੀਂ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ tun ਇਨਬਾਊਂਡ ਦੇ ਪ੍ਰਦਰਸ਼ਨ ਵਿੱਚ ਵੱਡਾ ਸੁਧਾਰ ਕੀਤਾ ਹੈ, ਖ਼ਾਸ ਕਰਕੇ gVisor ਸਟੈਕ ਵਿੱਚ।

### 1.11.14

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.24

* `tls_fragment` ਅਤੇ `tls_record_fragment` ਨੂੰ ਇਕੱਠੇ ਸਮਰੱਥ ਕਰਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ **1**
* TLS ਕਲਾਇੰਟ ਸੰਰਚਨਾ ਲਈ ਵੀ ਫ੍ਰੈਗਮੈਂਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਿਰਫ਼ ਡੀਬੱਗਿੰਗ ਲਈ। ਜੇ ਰਿਕਾਰਡ ਫ੍ਰੈਗਮੈਂਟੇਸ਼ਨ ਕੰਮ ਕਰਦੀ ਹੈ ਤਾਂ ਇਸ ਨੂੰ ਅਸਮਰੱਥ ਕਰਨ ਦੀ ਸਿਫ਼ਾਰਸ਼ ਕੀਤੀ ਜਾਂਦੀ ਹੈ।

[ਰੂਟ ਐਕਸ਼ਨ](/configuration/route/rule_action/#tls_fragment) ਦੇਖੋ।

**2**:

[TLS](/configuration/shared/tls/) ਦੇਖੋ।

#### 1.12.0-beta.23

* tun ਲਈ ਲੂਪਬੈਕ ਪਤੇ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ssm-api ਲਈ ਕੈਸ਼ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

TUN ਵਿੱਚ ਹੁਣ SideStore ਦਾ StosVPN ਲਾਗੂ ਕੀਤਾ ਗਿਆ ਹੈ।

[Tun](/configuration/inbound/tun/#loopback_address) ਦੇਖੋ।

**2**:

[SSM API ਸੇਵਾ](/configuration/service/ssm-api/#cache_path) ਦੇਖੋ।

#### 1.12.0-beta.21

* DERP ਸੇਵਾ ਵਿੱਚ ਗੁੰਮ `home` ਵਿਕਲਪ ਬਹਾਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

derper ਦੇ `-home` ਫ਼ਲੈਗ ਵਾਂਗ ਤੁਸੀਂ ਹੁਣ ਚੁਣ ਸਕਦੇ ਹੋ ਕਿ DERP ਹੋਮ ਪੇਜ 'ਤੇ ਕੀ ਦਿਖਾਇਆ ਜਾਵੇ।

[DERP](/configuration/service/derp/#home) ਦੇਖੋ।

### 1.11.13

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.17

* quic-go ਨੂੰ v0.52.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.0-beta.15

* DERP ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* Resolved ਸੇਵਾ ਅਤੇ DNS ਸਰਵਰ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* SSM API ਸੇਵਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

DERP ਸੇਵਾ [derper](https://pkg.go.dev/tailscale.com/cmd/derper) ਵਰਗਾ ਇੱਕ Tailscale DERP ਸਰਵਰ ਹੈ।

[DERP ਸੇਵਾ](/configuration/service/derp/) ਦੇਖੋ।

**2**:

Resolved ਸੇਵਾ ਇੱਕ ਨਕਲੀ systemd-resolved DBUS ਸੇਵਾ ਹੈ ਜੋ ਹੋਰ ਪ੍ਰੋਗਰਾਮਾਂ (ਜਿਵੇਂ NetworkManager) ਤੋਂ DNS ਸੈਟਿੰਗਾਂ ਪ੍ਰਾਪਤ ਕਰਦੀ ਹੈ ਅਤੇ DNS ਰੈਜ਼ੋਲੂਸ਼ਨ ਪ੍ਰਦਾਨ ਕਰਦੀ ਹੈ।

[Resolved ਸੇਵਾ](/configuration/service/resolved/) ਅਤੇ [Resolved DNS ਸਰਵਰ](/configuration/dns/server/resolved/) ਦੇਖੋ।

**3**:

SSM API ਸੇਵਾ Shadowsocks ਸਰਵਰਾਂ ਦਾ ਪ੍ਰਬੰਧ ਕਰਨ ਲਈ ਇੱਕ RESTful API ਸਰਵਰ ਹੈ।

[SSM API ਸੇਵਾ](/configuration/service/ssm-api/) ਦੇਖੋ।

### 1.11.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.13

* TLS ਰਿਕਾਰਡ ਫ੍ਰੈਗਮੈਂਟ ਰੂਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* Tailscale ਲਈ ਗੁੰਮ `accept_routes` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ਰੂਟ ਐਕਸ਼ਨ](/configuration/route/rule_action/#tls_record_fragment) ਦੇਖੋ।

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) ਦੇਖੋ।

#### 1.12.0-beta.10

* ਲਿਸਨਰਾਂ ਲਈ ਕੰਟਰੋਲ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਤੁਸੀਂ ਹੁਣ ਲਿਸਨ ਫ਼ੀਲਡਾਂ ਵਿੱਚ `bind_interface`, `routing_mark` ਅਤੇ `reuse_addr` ਸੈੱਟ ਕਰ ਸਕਦੇ ਹੋ।

[ਲਿਸਨ ਫ਼ੀਲਡ](/configuration/shared/listen/) ਦੇਖੋ।

### 1.11.10

* `block` ਆਊਟਬਾਊਂਡ ਨੂੰ ਬੰਦ ਕਰਨ ਦਾ ਫ਼ੈਸਲਾ ਵਾਪਸ ਲਿਆ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਚੋਣਕਾਰਾਂ ਵਿੱਚ `block` ਆਊਟਬਾਊਂਡ ਵਰਤਣ ਦਾ ਅਜੇ ਕੋਈ ਬਦਲ ਨਹੀਂ ਹੈ। ਇਸ ਲਈ ਅਸੀਂ ਬਦਲ ਉਪਲਬਧ ਹੋਣ ਤੱਕ `block` ਆਊਟਬਾਊਂਡ ਨੂੰ ਬੰਦ ਕਰਨ ਦਾ ਫ਼ੈਸਲਾ ਅਸਥਾਈ ਤੌਰ 'ਤੇ ਵਾਪਸ ਲੈ ਲਿਆ ਹੈ।

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.9

* quic-go ਨੂੰ v0.51.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.11.9

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.11.8

* `auto_redirect` ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਹੁਣ `auto_redirect` TUN ਅਤੇ Docker ਬ੍ਰਿਜ ਨੈੱਟਵਰਕਾਂ ਵਿਚਕਾਰ ਅਨੁਕੂਲਤਾ ਦੀਆਂ ਸਮੱਸਿਆਵਾਂ ਠੀਕ ਕਰਦਾ ਹੈ। [Tun](/configuration/inbound/tun/#auto_redirect) ਦੇਖੋ।

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.11.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-beta.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਹੁਣ `auto_redirect` tun ਅਤੇ Docker ਬ੍ਰਿਜ ਨੈੱਟਵਰਕਾਂ ਵਿਚਕਾਰ ਅਨੁਕੂਲਤਾ ਦੀਆਂ ਸਮੱਸਿਆਵਾਂ ਠੀਕ ਕਰਦਾ ਹੈ। [Tun](/configuration/inbound/tun/#auto_redirect) ਦੇਖੋ।

### 1.11.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-alpha.19

* gVisor ਨੂੰ 20250319.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.0-alpha.18

* ShadowTLS ਇਨਬਾਊਂਡ ਲਈ ਵਾਈਲਡਕਾਰਡ SNI ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) ਦੇਖੋ।

#### 1.12.0-alpha.17

* NTP ਸਨਿਫ਼ਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ਪ੍ਰੋਟੋਕੋਲ ਸਨਿਫ਼ਿੰਗ](/configuration/route/sniff/) ਦੇਖੋ।

#### 1.12.0-alpha.16

* `domain_resolver` ਦਾ ਵਿਹਾਰ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਜੇ ਸਿਰਫ਼ ਇੱਕ DNS ਸਰਵਰ ਸੈੱਟ ਕੀਤਾ ਗਿਆ ਹੈ ਤਾਂ `route.default_domain_resolver` ਜਾਂ `outbound.domain_resolver` ਸੈੱਟ ਕਰਨਾ ਹੁਣ ਲਾਜ਼ਮੀ ਨਹੀਂ ਹੈ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#domain_resolver) ਦੇਖੋ।

### 1.11.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਮੀਖਿਅਕ ਨੂੰ ਗ਼ਲਤੀ ਨਾਲ ਲੱਗਿਆ ਕਿ ਅਸੀਂ ਨਿਯਮਾਂ ਦੀ ਉਲੰਘਣਾ ਕੀਤੀ ਹੈ, ਇਸ ਲਈ ਅਸੀਂ ਅਸਥਾਈ ਤੌਰ 'ਤੇ App Store 'ਤੇ sing-box ਐਪਾਂ ਅੱਪਡੇਟ ਕਰਨ ਤੋਂ ਅਸਮਰੱਥ ਹਾਂ (TestFlight ਵਰਤੋਂਕਾਰ ਪ੍ਰਭਾਵਿਤ ਨਹੀਂ ਹੁੰਦੇ)।_

#### 1.12.0-alpha.13

* `predefined` DNS ਸਰਵਰ ਨੂੰ DNS ਨਿਯਮ ਐਕਸ਼ਨ ਵਿੱਚ ਬਦਲਿਆ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[DNS ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/dns/rule_action/#predefined) ਦੇਖੋ।

### 1.11.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.0-alpha.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.0-alpha.10

* AnyTLS ਪ੍ਰੋਟੋਕੋਲ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* `resolve` ਰੂਟ ਐਕਸ਼ਨ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **2**
* ਸਟੈਂਡਰਡ ਲਾਇਬ੍ਰੇਰੀ ਦਾ ECH ਲਾਗੂਕਰਨ ਅਪਣਾਇਆ ਗਿਆ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੇਂ AnyTLS ਪ੍ਰੋਟੋਕੋਲ ਦਾ ਦਾਅਵਾ ਹੈ ਕਿ ਇਹ TLS ਪ੍ਰੌਕਸੀ ਟ੍ਰੈਫ਼ਿਕ ਦੀਆਂ ਪਛਾਣਨਯੋਗ ਖ਼ਾਸੀਅਤਾਂ ਘਟਾਉਂਦਾ ਹੈ। ਇਸ ਵਿੱਚ ਮਲਟੀਪਲੈਕਸਿੰਗ ਦਾ ਨਵਾਂ ਤਰੀਕਾ ਵੀ ਸ਼ਾਮਲ ਹੈ।

[AnyTLS ਇਨਬਾਊਂਡ](/configuration/inbound/anytls/) ਅਤੇ [AnyTLS ਆਊਟਬਾਊਂਡ](/configuration/outbound/anytls/) ਦੇਖੋ।

**2**:

DNS ਰੂਟ ਐਕਸ਼ਨਾਂ ਵਾਂਗ `resolve` ਰੂਟ ਐਕਸ਼ਨ ਹੁਣ `disable_cache` ਅਤੇ ਹੋਰ ਵਿਕਲਪ ਸਵੀਕਾਰ ਕਰਦਾ ਹੈ। [ਰੂਟ ਐਕਸ਼ਨ](/configuration/route/rule_action) ਦੇਖੋ।

**3**:

[TLS](/configuration/shared/tls) ਦੇਖੋ।

ਬਿਲਡ ਟੈਗ `with_ech` ਦੀ ਹੁਣ ਲੋੜ ਨਹੀਂ ਰਹੀ ਅਤੇ ਇਸ ਨੂੰ ਹਟਾ ਦਿੱਤਾ ਗਿਆ ਹੈ।

#### 1.12.0-alpha.7

* Tailscale DNS ਸਰਵਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Tailscale](/configuration/dns/server/tailscale/) ਦੇਖੋ।

#### 1.12.0-alpha.6

* Tailscale ਐਂਡਪੁਆਇੰਟ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* go1.22 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Tailscale](/configuration/endpoint/tailscale/) ਦੇਖੋ।

**2**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.12.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.23 ਦੀ ਲੋੜ ਹੈ।

Windows 7 ਦੇ ਵਰਤੋਂਕਾਰਾਂ ਲਈ ਪੁਰਾਣੀਆਂ ਬਾਈਨਰੀਆਂ ਹੁਣ Go 1.23 ਅਤੇ [MetaCubeX/go](https://github.com/MetaCubeX/go) ਦੇ ਪੈਚਾਂ ਨਾਲ ਕੰਪਾਈਲ ਹੁੰਦੀਆਂ ਰਹਿਣਗੀਆਂ।

### 1.11.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਲਗਾਤਾਰ ਏਕੀਕਰਨ ਦੀ ਪ੍ਰਕਿਰਿਆ ਵਿੱਚ ਇੱਕ ਬੱਗ ਕਾਰਨ ਗ਼ਲਤ ਬਾਈਨਰੀਆਂ ਜਾਰੀ ਹੋ ਗਈਆਂ ਸਨ। ਇਸ ਲਈ ਇਹ ਵਰਜਨ 1.11.2 ਦੀ ਥਾਂ ਲੈਂਦਾ ਹੈ।_

#### 1.12.0-alpha.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.11.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.0-alpha.2

* quic-go ਨੂੰ v0.49.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.12.0-alpha.1

* DNS ਸਰਵਰ ਮੁੜ ਬਣਾਏ ਗਏ **1**
* ਡੋਮੇਨ ਰਿਜ਼ੌਲਵਰ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ**2**
* TLS ਫ੍ਰੈਗਮੈਂਟ ਰੂਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **3**
* ਸਰਟੀਫ਼ਿਕੇਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **4**

**1**:

ਬਿਹਤਰ ਪ੍ਰਦਰਸ਼ਨ ਅਤੇ ਵਧਦੀ ਮੰਗ ਨੂੰ ਸੰਭਾਲਣ ਲਈ DNS ਸਰਵਰ ਮੁੜ ਬਣਾਏ ਗਏ ਹਨ।

[DNS ਸਰਵਰ](/configuration/dns/server/) ਦੇਖੋ।

ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [ਨਵੇਂ DNS ਸਰਵਰ ਫ਼ਾਰਮੈਟ ਅਪਣਾਓ](/migration/#ਨਵੇਂ-dns-ਸਰਵਰ-ਫ਼ਾਰਮੈਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-to-new-dns-server-formats) ਦੇਖੋ।

sing-box 1.14.0 ਵਿੱਚ ਪੁਰਾਣੇ ਫ਼ਾਰਮੈਟਾਂ ਲਈ ਸਮਰਥਨ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।

**2**:

ਪੁਰਾਣੇ `outbound` DNS ਨਿਯਮ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਹਨ ਅਤੇ ਇਨ੍ਹਾਂ ਦੀ ਥਾਂ ਨਵਾਂ `domain_resolver` ਵਿਕਲਪ ਵਰਤਿਆ ਜਾ ਸਕਦਾ ਹੈ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#domain_resolver) ਅਤੇ [ਰੂਟ](/configuration/route/#default_domain_resolver) ਦੇਖੋ।

ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [ਆਊਟਬਾਊਂਡ DNS ਨਿਯਮ ਆਈਟਮਾਂ ਨੂੰ ਡੋਮੇਨ ਰਿਜ਼ੌਲਵਰ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਆਊਟਬਾਊਂਡ-dns-ਨਿਯਮ-ਆਈਟਮਾਂ-ਨੂੰ-ਡੋਮੇਨ-ਰਿਜ਼ਾਲਵਰ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-outbound-dns-rule-items-to-domain-resolver) ਦੇਖੋ।

**3**:

ਨਵੇਂ TLS ਫ੍ਰੈਗਮੈਂਟ ਰੂਟ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ ਫ਼ਾਇਰਵਾਲਾਂ ਨੂੰ ਬਾਈਪਾਸ ਕਰਨ ਲਈ TLS ਹੈਂਡਸ਼ੇਕ ਨੂੰ ਟੁਕੜਿਆਂ ਵਿੱਚ ਵੰਡ ਸਕਦੇ ਹੋ।

ਇਹ ਵਿਸ਼ੇਸ਼ਤਾ **ਪਲੇਨਟੈਕਸਟ ਪੈਕੇਟ ਦੇ ਮੇਲ** 'ਤੇ ਆਧਾਰਿਤ ਸਧਾਰਨ ਫ਼ਾਇਰਵਾਲਾਂ ਨੂੰ ਬਾਈਪਾਸ ਕਰਨ ਲਈ ਹੈ। ਅਸਲ ਸੈਂਸਰਸ਼ਿਪ ਤੋਂ ਬਚਣ ਲਈ ਇਸ ਦੀ ਵਰਤੋਂ ਨਹੀਂ ਕਰਨੀ ਚਾਹੀਦੀ।

ਇਹ ਵਿਸ਼ੇਸ਼ਤਾ ਤੇਜ਼ੀ ਨੂੰ ਧਿਆਨ ਵਿੱਚ ਰੱਖ ਕੇ ਨਹੀਂ ਬਣਾਈ ਗਈ। ਇਸ ਲਈ ਇਸ ਨੂੰ ਸਾਰੇ ਕਨੈਕਸ਼ਨਾਂ ਉੱਤੇ ਲਾਗੂ ਕਰਨ ਦੀ ਥਾਂ ਸਿਰਫ਼ ਉਨ੍ਹਾਂ ਸਰਵਰ ਨਾਵਾਂ ਉੱਤੇ ਲਾਗੂ ਕਰੋ ਜਿਨ੍ਹਾਂ ਬਾਰੇ ਪਤਾ ਹੈ ਕਿ ਉਹ ਬਲੌਕ ਹਨ।

[ਰੂਟ ਐਕਸ਼ਨ](/configuration/route/rule_action/#tls_fragment) ਦੇਖੋ।

**4**:

ਨਵੇਂ ਸਰਟੀਫ਼ਿਕੇਟ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ ਭਰੋਸੇਯੋਗ X509 CA ਸਰਟੀਫ਼ਿਕੇਟਾਂ ਦੀ ਡਿਫ਼ੌਲਟ ਸੂਚੀ ਦਾ ਪ੍ਰਬੰਧ ਕਰ ਸਕਦੇ ਹੋ।

ਸਿਸਟਮ ਸਰਟੀਫ਼ਿਕੇਟ ਸੂਚੀ ਲਈ Go ਵੱਲੋਂ Android ਦੇ ਭਰੋਸੇਯੋਗ ਸਰਟੀਫ਼ਿਕੇਟ ਸਹੀ ਢੰਗ ਨਾਲ ਨਾ ਪੜ੍ਹਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ।

ਤੁਸੀਂ ਇਸ ਦੀ ਥਾਂ Mozilla Included List ਵੀ ਵਰਤ ਸਕਦੇ ਹੋ ਜਾਂ ਖ਼ੁਦ ਭਰੋਸੇਯੋਗ ਸਰਟੀਫ਼ਿਕੇਟ ਜੋੜ ਸਕਦੇ ਹੋ।

[ਸਰਟੀਫ਼ਿਕੇਟ](/configuration/certificate/) ਦੇਖੋ।

### 1.11.0

1.10 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* ਨਿਯਮ ਐਕਸ਼ਨ ਪੇਸ਼ ਕੀਤੇ ਗਏ **1**
* tun ਦੀ ਅਨੁਕੂਲਤਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **3**
* ਰੂਟ ਵਿਕਲਪ ਰੂਟ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਮਿਲਾਏ ਗਏ **4**
* `network_type`, `network_is_expensive` ਅਤੇ `network_is_constrainted` ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **5**
* ਇੱਕ ਤੋਂ ਵੱਧ ਨੈੱਟਵਰਕਾਂ ਰਾਹੀਂ ਡਾਇਲ ਕਰਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **6**
* `cache_capacity` DNS ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **7**
* `override_address` ਅਤੇ `override_port` ਰੂਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **8**
* WireGuard ਆਊਟਬਾਊਂਡ ਨੂੰ ਐਂਡਪੁਆਇੰਟ ਵਿੱਚ ਅੱਪਗ੍ਰੇਡ ਕੀਤਾ ਗਿਆ **9**
* WireGuard ਲਈ UDP GSO ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* GSO ਨੂੰ ਹਾਲਾਤ ਮੁਤਾਬਕ ਆਪਣੇ ਆਪ ਢਲਣ ਯੋਗ ਬਣਾਇਆ ਗਿਆ **10**
* UDP ਟਾਈਮਆਊਟ ਰੂਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **11**
* hysteria2 ਲਈ ਹੋਰ ਮਾਸਕਰੇਡ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **12**
* `rule-set merge` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* Hysteria2 ਲਈ ਪੋਰਟ ਹੌਪਿੰਗ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **13**
* Hysteria2 ਵਿੱਚ `ignore_client_bandwidth` ਦਾ ਵਿਹਾਰ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **14**

**1**:

ਨਵੇਂ ਨਿਯਮ ਐਕਸ਼ਨ ਪੁਰਾਣੇ ਇਨਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਅਤੇ ਵਿਸ਼ੇਸ਼ ਆਊਟਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਦੀ ਥਾਂ ਲੈਂਦੇ ਹਨ ਅਤੇ ਪ੍ਰੀ-ਮੈਚਿੰਗ **2** ਲਈ ਵਰਤੇ ਜਾ ਸਕਦੇ ਹਨ।

[ਨਿਯਮ](/configuration/route/rule/), [ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/), [DNS ਨਿਯਮ](/configuration/dns/rule/) ਅਤੇ [DNS ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/dns/rule_action/) ਦੇਖੋ।

ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [ਪੁਰਾਣੇ ਵਿਸ਼ੇਸ਼ ਆਊਟਬਾਊਂਡਾਂ ਨੂੰ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਪੁਰਾਣੇ-ਖ਼ਾਸ-ਆਊਟਬਾਊਂਡਾਂ-ਨੂੰ-ਨਿਯਮ-ਐਕਸ਼ਨਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-legacy-special-outbounds-to-rule-actions), [ਪੁਰਾਣੇ ਇਨਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਨੂੰ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਪੁਰਾਣੇ-ਇਨਬਾਊਂਡ-ਫ਼ੀਲਡਾਂ-ਨੂੰ-ਨਿਯਮ-ਐਕਸ਼ਨਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-legacy-inbound-fields-to-rule-actions) ਅਤੇ [ਪੁਰਾਣੇ DNS ਰੂਟ ਵਿਕਲਪਾਂ ਨੂੰ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) ਦੇਖੋ।

**2**:

Surge ਦੀ ਪ੍ਰੀ-ਮੈਚਿੰਗ ਵਰਗੀ ਸਹੂਲਤ।

ਖ਼ਾਸ ਕਰਕੇ, tun ਦੀ ਅਨੁਕੂਲਤਾ ਬਿਹਤਰ ਬਣਾਉਣ ਲਈ ਨਵੇਂ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਰਾਹੀਂ ਤੁਸੀਂ ਕਨੈਕਸ਼ਨ ਸਥਾਪਤ ਹੋਣ ਤੋਂ ਪਹਿਲਾਂ ਹੀ ਉਸ ਨੂੰ ਰੱਦ ਕਰ ਸਕਦੇ ਹੋ। ਇਸ ਲਈ TCP ਕਨੈਕਸ਼ਨਾਂ ਵਾਸਤੇ TCP RST ਅਤੇ UDP ਪੈਕੇਟਾਂ ਵਾਸਤੇ ICMP ਪੋਰਟ ਪਹੁੰਚ ਤੋਂ ਬਾਹਰ ਹੋਣ ਦਾ ਸੁਨੇਹਾ ਭੇਜਿਆ ਜਾਂਦਾ ਹੈ।

[ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/) ਦੇਖੋ।

**3**:

`gvisor` tun ਸਟੈਕ ਸਮਰੱਥ ਹੋਣ 'ਤੇ ਜੇ ਬੇਨਤੀ ਰੂਟਿੰਗ ਜਾਂਚ ਪਾਸ ਕਰ ਲਵੇ ਪਰ ਆਊਟਬਾਊਂਡ ਕਨੈਕਸ਼ਨ ਸਥਾਪਤ ਨਾ ਹੋ ਸਕੇ ਤਾਂ ਵੀ ਆਉਣ ਵਾਲਾ ਕਨੈਕਸ਼ਨ ਸਥਾਪਤ ਕਰਨ ਦੀ ਲੋੜ ਨਹੀਂ ਪੈਂਦੀ। ਜਵਾਬ ਵਿੱਚ TCP RST ਭੇਜਿਆ ਜਾਂਦਾ ਹੈ।

**4**:

DNS ਰੂਟ ਐਕਸ਼ਨਾਂ ਦੇ ਰੂਟ ਵਿਕਲਪ ਹੁਣ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਨਹੀਂ ਮੰਨੇ ਜਾਣਗੇ। [DNS ਰੂਟ ਐਕਸ਼ਨ](/configuration/dns/rule_action/) ਦੇਖੋ।

ਇਸ ਤੋਂ ਇਲਾਵਾ ਹੁਣ ਰੂਟ ਐਕਸ਼ਨ ਵਿੱਚ `udp_disable_domain_unmapping` ਅਤੇ `udp_connect` ਵੀ ਸੈੱਟ ਕੀਤੇ ਜਾ ਸਕਦੇ ਹਨ। [ਰੂਟ ਐਕਸ਼ਨ](/configuration/route/rule_action/) ਦੇਖੋ।

**5**:

ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਨਵੀਆਂ ਰੂਟਿੰਗ ਨਿਯਮ ਆਈਟਮਾਂ ਰਾਹੀਂ ਤੁਸੀਂ ਨੈੱਟਵਰਕ ਦੀ ਕਿਸਮ (WIFI, ਸੈਲਿਊਲਰ ਆਦਿ) ਮੁਤਾਬਕ ਮੇਲ ਕਰ ਸਕਦੇ ਹੋ। ਤੁਸੀਂ ਇਹ ਵੀ ਜਾਂਚ ਸਕਦੇ ਹੋ ਕਿ ਨੈੱਟਵਰਕ ਮਹਿੰਗਾ ਹੈ ਜਾਂ ਨਹੀਂ ਅਤੇ ਘੱਟ ਡਾਟਾ ਮੋਡ ਸਮਰੱਥ ਹੈ ਜਾਂ ਨਹੀਂ।

[ਰੂਟ ਨਿਯਮ](/configuration/route/rule/), [DNS ਰੂਟ ਨਿਯਮ](/configuration/dns/rule/) ਅਤੇ [ਹੈੱਡਲੈੱਸ ਨਿਯਮ](/configuration/rule-set/headless-rule/) ਦੇਖੋ।

**6**:

Surge ਵਰਗੀ ਰਣਨੀਤੀ।

ਨਵੇਂ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ ਕਈ ਨੈੱਟਵਰਕ ਇੰਟਰਫ਼ੇਸਾਂ ਰਾਹੀਂ ਕਨੈਕਟ ਕਰ ਸਕਦੇ ਹੋ, ਇੱਕ ਕਿਸਮ ਦੇ ਇੰਟਰਫ਼ੇਸ ਨੂੰ ਤਰਜੀਹ ਦੇ ਸਕਦੇ ਹੋ ਜਾਂ ਸਿਰਫ਼ ਉਹੀ ਕਿਸਮ ਵਰਤ ਸਕਦੇ ਹੋ ਅਤੇ ਹੋਰ ਇੰਟਰਫ਼ੇਸਾਂ 'ਤੇ ਜਾਣ ਲਈ ਟਾਈਮਆਊਟ ਸੈੱਟ ਕਰ ਸਕਦੇ ਹੋ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#network_strategy), [ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#network_strategy) ਅਤੇ [ਰੂਟ](/configuration/route/#default_network_strategy) ਦੇਖੋ।

**7**:

[DNS](/configuration/dns/#cache_capacity) ਦੇਖੋ।

**8**:

[ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#override_address) ਅਤੇ [ਮੰਜ਼ਿਲ ਓਵਰਰਾਈਡ ਫ਼ੀਲਡਾਂ ਨੂੰ ਰੂਟ ਵਿਕਲਪਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਮੰਜ਼ਿਲ-ਓਵਰਰਾਈਡ-ਫ਼ੀਲਡਾਂ-ਨੂੰ-ਰੂਟ-ਵਿਕਲਪਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-destination-override-fields-to-route-options) ਦੇਖੋ।

**9**:

ਨਵਾਂ WireGuard ਐਂਡਪੁਆਇੰਟ ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ ਦੋਵਾਂ ਦੀਆਂ ਸਮਰੱਥਾਵਾਂ ਨੂੰ ਜੋੜਦਾ ਹੈ। ਪੁਰਾਣਾ ਆਊਟਬਾਊਂਡ sing-box 1.13.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।

[ਐਂਡਪੁਆਇੰਟ](/configuration/endpoint/), [WireGuard ਐਂਡਪੁਆਇੰਟ](/configuration/endpoint/wireguard/) ਅਤੇ [WireGuard ਆਊਟਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਨੂੰ ਰੂਟ ਵਿਕਲਪਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#wireguard-ਆਊਟਬਾਊਂਡ-ਨੂੰ-ਐਂਡਪੁਆਇੰਟ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-wireguard-outbound-to-endpoint) ਦੇਖੋ।

**10**:

WireGuard ਆਊਟਬਾਊਂਡ ਅਤੇ ਐਂਡਪੁਆਇੰਟ ਲਈ GSO ਉਪਲਬਧ ਹੋਣ 'ਤੇ ਆਪਣੇ ਆਪ ਸਮਰੱਥ ਹੋ ਜਾਵੇਗਾ। [WireGuard ਆਊਟਬਾਊਂਡ](/configuration/outbound/wireguard/#gso) ਦੇਖੋ।

TUN ਤੋਂ GSO ਹਟਾ ਦਿੱਤਾ ਗਿਆ ਹੈ। [ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ](/deprecated/#tun-ਵਿੱਚ-gso-ਵਿਕਲਪ-gso-option-in-tun) ਦੇਖੋ।

**11**:

[ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#udp_timeout) ਦੇਖੋ।

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) ਦੇਖੋ।

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) ਦੇਖੋ।

**14**:

`up_mbps` ਅਤੇ `down_mbps` ਸੈੱਟ ਹੋਣ 'ਤੇ `ignore_client_bandwidth` ਉਲਟਾ ਕਲਾਇੰਟਾਂ ਨੂੰ BBR CC ਵਰਤਣ ਤੋਂ ਰੋਕਦਾ ਹੈ।

### 1.10.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-beta.20

* Hysteria2 ਵਿੱਚ `ignore_client_bandwidth` ਦਾ ਵਿਹਾਰ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`up_mbps` ਅਤੇ `down_mbps` ਸੈੱਟ ਹੋਣ 'ਤੇ `ignore_client_bandwidth` ਉਲਟਾ ਕਲਾਇੰਟਾਂ ਨੂੰ BBR CC ਵਰਤਣ ਤੋਂ ਰੋਕਦਾ ਹੈ।

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) ਦੇਖੋ।

#### 1.11.0-beta.17

* Hysteria2 ਲਈ ਪੋਰਟ ਹੌਪਿੰਗ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) ਦੇਖੋ।

#### 1.11.0-beta.14

* ਰੂਟਾਂ ਵਿੱਚ ਪਤਿਆਂ ਦੇ ਸੈੱਟ ਜੋੜਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ ਬਾਹਰ ਰੱਖਣ ਵਾਲੇ ਪਤਿਆਂ ਦੇ ਸੈੱਟ ਵੀ ਸ਼ਾਮਲ ਹਨ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਜੇ `auto_redirect` ਸਮਰੱਥ ਨਹੀਂ ਹੈ ਤਾਂ `route[_exclude]_address_set` ਨੂੰ ਸਿੱਧਾ tun ਰੂਟਾਂ ਵਿੱਚ ਜੋੜੋ (`route[_exclude]_address` ਦੇ ਬਰਾਬਰ)।

ਧਿਆਨ ਦਿਓ ਕਿ ਇਹ **Android ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਵਿੱਚ ਕੰਮ ਨਹੀਂ ਕਰਦਾ** ਕਿਉਂਕਿ Android VpnService ਵੱਡੀ ਗਿਣਤੀ ਵਿੱਚ ਰੂਟ ਨਹੀਂ ਸੰਭਾਲ ਸਕਦੀ (DeadSystemException)। ਬਾਕੀ ਸਾਰੇ ਕਮਾਂਡ ਲਾਈਨ ਕਲਾਇੰਟਾਂ ਅਤੇ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ ਇਹ ਸਹੀ ਕੰਮ ਕਰਦਾ ਹੈ।

[route_address_set](/configuration/inbound/tun/#route_address_set) ਅਤੇ [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) ਦੇਖੋ।

#### 1.11.0-beta.12

* `rule-set merge` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-beta.3

* hysteria2 ਲਈ ਹੋਰ ਮਾਸਕਰੇਡ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) ਦੇਖੋ।

#### 1.11.0-alpha.25

* quic-go ਨੂੰ v0.48.2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-alpha.22

* UDP ਟਾਈਮਆਊਟ ਰੂਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#udp_timeout) ਦੇਖੋ।

#### 1.11.0-alpha.20

* WireGuard ਲਈ UDP GSO ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* GSO ਨੂੰ ਹਾਲਾਤ ਮੁਤਾਬਕ ਆਪਣੇ ਆਪ ਢਲਣ ਯੋਗ ਬਣਾਇਆ ਗਿਆ **1**

**1**:

WireGuard ਆਊਟਬਾਊਂਡ ਅਤੇ ਐਂਡਪੁਆਇੰਟ ਲਈ GSO ਉਪਲਬਧ ਹੋਣ 'ਤੇ ਆਪਣੇ ਆਪ ਸਮਰੱਥ ਹੋ ਜਾਵੇਗਾ। [WireGuard ਆਊਟਬਾਊਂਡ](/configuration/outbound/wireguard/#gso) ਦੇਖੋ।

TUN ਤੋਂ GSO ਹਟਾ ਦਿੱਤਾ ਗਿਆ ਹੈ। [ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ](/deprecated/#tun-ਵਿੱਚ-gso-ਵਿਕਲਪ-gso-option-in-tun) ਦੇਖੋ।

#### 1.11.0-alpha.19

* WireGuard ਆਊਟਬਾਊਂਡ ਨੂੰ ਐਂਡਪੁਆਇੰਟ ਵਿੱਚ ਅੱਪਗ੍ਰੇਡ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵਾਂ WireGuard ਐਂਡਪੁਆਇੰਟ ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ ਦੋਵਾਂ ਦੀਆਂ ਸਮਰੱਥਾਵਾਂ ਨੂੰ ਜੋੜਦਾ ਹੈ। ਪੁਰਾਣਾ ਆਊਟਬਾਊਂਡ sing-box 1.13.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।

[ਐਂਡਪੁਆਇੰਟ](/configuration/endpoint/), [WireGuard ਐਂਡਪੁਆਇੰਟ](/configuration/endpoint/wireguard/) ਅਤੇ [WireGuard ਆਊਟਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਨੂੰ ਰੂਟ ਵਿਕਲਪਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#wireguard-ਆਊਟਬਾਊਂਡ-ਨੂੰ-ਐਂਡਪੁਆਇੰਟ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-wireguard-outbound-to-endpoint) ਦੇਖੋ।

### 1.10.2

* ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ ਲਈ ਚੇਤਾਵਨੀਆਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ
* HTTP/mixed ਇਨਬਾਊਂਡਾਂ ਵਿੱਚ WebSocket ਕਨੈਕਸ਼ਨ ਪ੍ਰੌਕਸੀ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-alpha.18

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-alpha.16

* `cache_capacity` DNS ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* `override_address` ਅਤੇ `override_port` ਰੂਟ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[DNS](/configuration/dns/#cache_capacity) ਦੇਖੋ।

**2**:

[ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#override_address) ਅਤੇ [ਮੰਜ਼ਿਲ ਓਵਰਰਾਈਡ ਫ਼ੀਲਡਾਂ ਨੂੰ ਰੂਟ ਵਿਕਲਪਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਮੰਜ਼ਿਲ-ਓਵਰਰਾਈਡ-ਫ਼ੀਲਡਾਂ-ਨੂੰ-ਰੂਟ-ਵਿਕਲਪਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-destination-override-fields-to-route-options) ਦੇਖੋ।

#### 1.11.0-alpha.15

* ਕਈ ਨੈੱਟਵਰਕਾਂ ਰਾਹੀਂ ਡਾਇਲ ਕਰਨ ਦੀ ਸਹੂਲਤ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੇਂ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ ਆਪਣੀ ਲੋੜ ਮੁਤਾਬਕ ਨੈੱਟਵਰਕ ਰਣਨੀਤੀ ਸੈੱਟ ਕਰ ਸਕਦੇ ਹੋ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#network_strategy), [ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#network_strategy) ਅਤੇ [ਰੂਟ](/configuration/route/#default_network_strategy) ਦੇਖੋ।

#### 1.11.0-alpha.14

* ਇੱਕ ਤੋਂ ਵੱਧ ਨੈੱਟਵਰਕਾਂ ਰਾਹੀਂ ਡਾਇਲ ਕਰਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Surge ਵਰਗੀ ਰਣਨੀਤੀ।

ਨਵੇਂ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ ਕਈ ਨੈੱਟਵਰਕ ਇੰਟਰਫ਼ੇਸਾਂ ਰਾਹੀਂ ਕਨੈਕਟ ਕਰ ਸਕਦੇ ਹੋ, ਇੱਕ ਕਿਸਮ ਦੇ ਇੰਟਰਫ਼ੇਸ ਨੂੰ ਤਰਜੀਹ ਦੇ ਸਕਦੇ ਹੋ ਜਾਂ ਸਿਰਫ਼ ਉਹੀ ਕਿਸਮ ਵਰਤ ਸਕਦੇ ਹੋ ਅਤੇ ਹੋਰ ਇੰਟਰਫ਼ੇਸਾਂ 'ਤੇ ਜਾਣ ਲਈ ਟਾਈਮਆਊਟ ਸੈੱਟ ਕਰ ਸਕਦੇ ਹੋ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/#network_strategy), [ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/#network_strategy) ਅਤੇ [ਰੂਟ](/configuration/route/#default_network_strategy) ਦੇਖੋ।

#### 1.11.0-alpha.13

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-alpha.12

* ਰੂਟ ਵਿਕਲਪ ਰੂਟ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਮਿਲਾਏ ਗਏ **1**
* `network_type`, `network_is_expensive` ਅਤੇ `network_is_constrainted` ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

DNS ਰੂਟ ਐਕਸ਼ਨਾਂ ਦੇ ਰੂਟ ਵਿਕਲਪ ਹੁਣ ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਨਹੀਂ ਮੰਨੇ ਜਾਣਗੇ। [DNS ਰੂਟ ਐਕਸ਼ਨ](/configuration/dns/rule_action/) ਦੇਖੋ।

ਇਸ ਤੋਂ ਇਲਾਵਾ ਹੁਣ ਰੂਟ ਐਕਸ਼ਨ ਵਿੱਚ `udp_disable_domain_unmapping` ਅਤੇ `udp_connect` ਵੀ ਸੈੱਟ ਕੀਤੇ ਜਾ ਸਕਦੇ ਹਨ। [ਰੂਟ ਐਕਸ਼ਨ](/configuration/route/rule_action/) ਦੇਖੋ।

**2**:

ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਨਵੀਆਂ ਰੂਟਿੰਗ ਨਿਯਮ ਆਈਟਮਾਂ ਰਾਹੀਂ ਤੁਸੀਂ ਨੈੱਟਵਰਕ ਦੀ ਕਿਸਮ (WIFI, ਸੈਲਿਊਲਰ ਆਦਿ) ਮੁਤਾਬਕ ਮੇਲ ਕਰ ਸਕਦੇ ਹੋ। ਤੁਸੀਂ ਇਹ ਵੀ ਜਾਂਚ ਸਕਦੇ ਹੋ ਕਿ ਨੈੱਟਵਰਕ ਮਹਿੰਗਾ ਹੈ ਜਾਂ ਨਹੀਂ ਅਤੇ ਘੱਟ ਡਾਟਾ ਮੋਡ ਸਮਰੱਥ ਹੈ ਜਾਂ ਨਹੀਂ।

[ਰੂਟ ਨਿਯਮ](/configuration/route/rule/), [DNS ਰੂਟ ਨਿਯਮ](/configuration/dns/rule/) ਅਤੇ [ਹੈੱਡਲੈੱਸ ਨਿਯਮ](/configuration/rule-set/headless-rule/) ਦੇਖੋ।

#### 1.11.0-alpha.9

* tun ਦੀ ਅਨੁਕੂਲਤਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`gvisor` tun ਸਟੈਕ ਸਮਰੱਥ ਹੋਣ 'ਤੇ ਜੇ ਬੇਨਤੀ ਰੂਟਿੰਗ ਜਾਂਚ ਪਾਸ ਕਰ ਲਵੇ ਪਰ ਆਊਟਬਾਊਂਡ ਕਨੈਕਸ਼ਨ ਸਥਾਪਤ ਨਾ ਹੋ ਸਕੇ ਤਾਂ ਵੀ ਆਉਣ ਵਾਲਾ ਕਨੈਕਸ਼ਨ ਸਥਾਪਤ ਕਰਨ ਦੀ ਲੋੜ ਨਹੀਂ ਪੈਂਦੀ। ਜਵਾਬ ਵਿੱਚ TCP RST ਭੇਜਿਆ ਜਾਂਦਾ ਹੈ।

#### 1.11.0-alpha.7

* ਨਿਯਮ ਐਕਸ਼ਨ ਪੇਸ਼ ਕੀਤੇ ਗਏ **1**

**1**:

ਨਵੇਂ ਨਿਯਮ ਐਕਸ਼ਨ ਪੁਰਾਣੇ ਇਨਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਅਤੇ ਵਿਸ਼ੇਸ਼ ਆਊਟਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਦੀ ਥਾਂ ਲੈਂਦੇ ਹਨ ਅਤੇ ਪ੍ਰੀ-ਮੈਚਿੰਗ **2** ਲਈ ਵਰਤੇ ਜਾ ਸਕਦੇ ਹਨ।

[ਨਿਯਮ](/configuration/route/rule/), [ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/), [DNS ਨਿਯਮ](/configuration/dns/rule/) ਅਤੇ [DNS ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/dns/rule_action/) ਦੇਖੋ।

ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [ਪੁਰਾਣੇ ਵਿਸ਼ੇਸ਼ ਆਊਟਬਾਊਂਡਾਂ ਨੂੰ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਪੁਰਾਣੇ-ਖ਼ਾਸ-ਆਊਟਬਾਊਂਡਾਂ-ਨੂੰ-ਨਿਯਮ-ਐਕਸ਼ਨਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-legacy-special-outbounds-to-rule-actions), [ਪੁਰਾਣੇ ਇਨਬਾਊਂਡ ਫ਼ੀਲਡਾਂ ਨੂੰ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#ਪੁਰਾਣੇ-ਇਨਬਾਊਂਡ-ਫ਼ੀਲਡਾਂ-ਨੂੰ-ਨਿਯਮ-ਐਕਸ਼ਨਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-legacy-inbound-fields-to-rule-actions) ਅਤੇ [ਪੁਰਾਣੇ DNS ਰੂਟ ਵਿਕਲਪਾਂ ਨੂੰ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) ਦੇਖੋ।

**2**:

Surge ਦੀ ਪ੍ਰੀ-ਮੈਚਿੰਗ ਵਰਗੀ ਸਹੂਲਤ।

ਖ਼ਾਸ ਕਰਕੇ, tun ਦੀ ਅਨੁਕੂਲਤਾ ਬਿਹਤਰ ਬਣਾਉਣ ਲਈ ਨਵੇਂ ਨਿਯਮ ਐਕਸ਼ਨਾਂ ਰਾਹੀਂ ਤੁਸੀਂ ਕਨੈਕਸ਼ਨ ਸਥਾਪਤ ਹੋਣ ਤੋਂ ਪਹਿਲਾਂ ਹੀ ਉਸ ਨੂੰ ਰੱਦ ਕਰ ਸਕਦੇ ਹੋ। ਇਸ ਲਈ TCP ਕਨੈਕਸ਼ਨਾਂ ਵਾਸਤੇ TCP RST ਅਤੇ UDP ਪੈਕੇਟਾਂ ਵਾਸਤੇ ICMP ਪੋਰਟ ਪਹੁੰਚ ਤੋਂ ਬਾਹਰ ਹੋਣ ਦਾ ਸੁਨੇਹਾ ਭੇਜਿਆ ਜਾਂਦਾ ਹੈ।

[ਨਿਯਮ ਐਕਸ਼ਨ](/configuration/route/rule_action/) ਦੇਖੋ।

#### 1.11.0-alpha.6

* quic-go ਨੂੰ v0.48.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* tun ਲਈ ਗੇਟਵੇ ਸਹੀ ਢੰਗ ਨਾਲ ਸੈੱਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-alpha.2

* ਬੰਦ ਕੀਤੇ ਜਾਣ ਲਈ ਚਿੰਨ੍ਹਿਤ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ ਵਰਤਣ 'ਤੇ ਚੇਤਾਵਨੀਆਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.11.0-alpha.1

* quic-go ਨੂੰ v0.48.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.10.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.10.0

1.9 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਪੇਸ਼ ਕੀਤਾ ਗਿਆ **1**
* AdGuard DNS Filter ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* TUN ਪਤਾ ਫ਼ੀਲਡ ਮਿਲਾਏ ਗਏ **3**
* `auto-route` ਅਤੇ `auto-redirect` ਲਈ ਕਸਟਮ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **4**
* go1.18 ਅਤੇ go1.19 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **5**
* JSON ਸੰਰਚਨਾ ਵਿੱਚ ਆਖ਼ਰੀ ਆਈਟਮ ਤੋਂ ਬਾਅਦ ਕੌਮੇ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਸਨਿਫ਼ਰਾਂ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **6**
* `inline` ਨਾਂ ਦੀ ਨਵੀਂ ਨਿਯਮ-ਸੈੱਟ ਕਿਸਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **7**
* Clash API ਲਈ ਪਹੁੰਚ ਕੰਟਰੋਲ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **8**
* `rule_set_ip_cidr_accept_empty` DNS ਪਤਾ ਫ਼ਿਲਟਰ ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **9**
* ਸਥਾਨਕ ਨਿਯਮ-ਸੈੱਟ ਨੂੰ ਆਪਣੇ ਆਪ ਮੁੜ ਲੋਡ ਕਰਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* fsnotify ਦੀ ਵਰਤੋਂ ਅੱਪਡੇਟ ਕੀਤੀ ਗਈ **10**
* `rule-set match` ਕਮਾਂਡ ਲਈ IP ਪਤੇ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* `rule-set decompile` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* `process_path_regex` ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* uTLS ਨੂੰ v1.6.7 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **11**
* ਨਿਯਮ-ਸੈੱਟਾਂ ਦੀ ਮੈਮੋਰੀ ਦੀ ਵਰਤੋਂ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **12**

**1**:

ਨਵੀਂ ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ TUN ਪ੍ਰੌਕਸੀ ਪ੍ਰਦਰਸ਼ਨ ਬਿਹਤਰ ਬਣਾਉਣ ਲਈ ਕਨੈਕਸ਼ਨ ਰੀਡਾਇਰੈਕਸ਼ਨ ਆਪਣੇ ਆਪ ਸੈੱਟ ਕਰ ਸਕਦਾ ਹੈ।

ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਸਮਰੱਥ ਹੋਣ 'ਤੇ ਨਵੇਂ ਰੂਟ ਪਤਾ ਸੈੱਟ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ ਕਿਸੇ ਖ਼ਾਸ ਨਿਯਮ-ਸੈੱਟ ਤੋਂ ਮੰਜ਼ਿਲ ਦੇ IP CIDR ਨਿਯਮ ਫ਼ਾਇਰਵਾਲ ਵਿੱਚ ਆਪਣੇ ਆਪ ਸੈੱਟ ਕਰ ਸਕਦੇ ਹੋ।

ਬਿਹਤਰ ਪ੍ਰਦਰਸ਼ਨ ਲਈ ਦੱਸੀਆਂ ਜਾਂ ਨਾ ਦੱਸੀਆਂ ਮੰਜ਼ਿਲਾਂ ਵੱਲ ਜਾਣ ਵਾਲਾ ਟ੍ਰੈਫ਼ਿਕ sing-box ਦੇ ਰੂਟਾਂ ਨੂੰ ਬਾਈਪਾਸ ਕਰੇਗਾ (ਜਿਵੇਂ ਰਾਊਟਰ 'ਤੇ ਸਿੱਧੇ ਟ੍ਰੈਫ਼ਿਕ ਦੀ ਹਾਰਡਵੇਅਰ ਆਫ਼ਲੋਡਿੰਗ ਜਾਰੀ ਰੱਖਣ ਲਈ)।

[TUN](/configuration/inbound/tun) ਦੇਖੋ।

**2**:

ਨਵੀਂ ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ ਤੁਸੀਂ AdGuard Home ਤੋਂ ਬਿਨਾਂ sing-box ਵਿੱਚ AdGuard DNS Filter ਸੂਚੀਆਂ ਵਰਤ ਸਕਦੇ ਹੋ।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) ਦੇਖੋ।

**3**:

[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#tun-ਪਤਾ-ਫ਼ੀਲਡ-ਮਿਲਾ-ਦਿੱਤੇ-ਗਏ-ਹਨ-tun-address-fields-are-merged) ਦੇਖੋ।

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ਅਤੇ [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) ਦੇਖੋ।

**5**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.10.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.20 ਦੀ ਲੋੜ ਹੈ।

**6**:

BitTorrent, DTLS, RDP ਅਤੇ SSH ਸਨਿਫ਼ਰ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ ਹਨ।

QUIC ਸਨਿਫ਼ਰ ਹੁਣ Chromium ਬੇਨਤੀਆਂ ਤੋਂ ਸਰਵਰ ਦਾ ਨਾਮ ਸਹੀ ਢੰਗ ਨਾਲ ਕੱਢ ਸਕਦਾ ਹੈ ਅਤੇ ਆਮ QUIC ਕਲਾਇੰਟਾਂ ਨੂੰ ਪਛਾਣ ਸਕਦਾ ਹੈ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ Chromium, Safari, Firefox ਅਤੇ quic-go (Chrome ਵਰਗਾ ਦਿੱਸਣ ਵਾਲੇ uquic ਸਮੇਤ) ਸ਼ਾਮਲ ਹਨ।

**7**:

[ਨਿਯਮ-ਸੈੱਟ](/configuration/rule-set/) ਦੀ ਨਵੀਂ ਕਿਸਮ inline (ਜੋ ਹੁਣ ਡਿਫ਼ੌਲਟ ਕਿਸਮ ਵੀ ਹੈ) ਨਾਲ ਤੁਸੀਂ ਨਿਯਮ-ਸੈੱਟ ਫ਼ਾਈਲ ਬਣਾਏ ਬਿਨਾਂ ਸਿੱਧੇ ਹੈੱਡਲੈੱਸ ਨਿਯਮ ਲਿਖ ਸਕਦੇ ਹੋ।

**8**:

ਨਵੇਂ ਪਹੁੰਚ ਕੰਟਰੋਲ ਵਿਕਲਪਾਂ ਨਾਲ ਤੁਸੀਂ Clash ਡੈਸ਼ਬੋਰਡਾਂ ਨੂੰ ਆਪਣੇ ਸਥਾਨਕ ਨੈੱਟਵਰਕ 'ਤੇ Clash API ਤੱਕ ਪਹੁੰਚ ਦੇ ਸਕਦੇ ਹੋ। ਸਾਰਿਆਂ ਨੂੰ ਇਜਾਜ਼ਤ ਦੇਣ ਦੀ ਥਾਂ ਤੁਸੀਂ ਖ਼ੁਦ ਤੈਅ ਕਰ ਸਕਦੇ ਹੋ ਕਿ ਕਿਹੜੀਆਂ ਵੈੱਬਸਾਈਟਾਂ API ਤੱਕ ਪਹੁੰਚ ਕਰ ਸਕਦੀਆਂ ਹਨ।

[Clash API](/configuration/experimental/clash-api/) ਦੇਖੋ।

**9**:

[DNS ਨਿਯਮ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) ਦੇਖੋ।

**10**:

sing-box ਹੁਣ fsnotify ਨੂੰ ਸਹੀ ਢੰਗ ਨਾਲ ਵਰਤਦਾ ਹੈ। ਨਿਗਰਾਨੀ ਹੇਠਲੀ ਫ਼ਾਈਲ ਮਿਟਾਉਣ ਜਾਂ ਨਾਮ ਬਦਲ ਕੇ (ਜਿਵੇਂ `mv` ਰਾਹੀਂ) ਮੁੜ ਬਣਾਉਣ 'ਤੇ ਵੀ ਨਿਗਰਾਨੀ ਜਾਰੀ ਰਹਿੰਦੀ ਹੈ।

ਇਸ ਦਾ ਅਸਰ ਮੁੜ ਲੋਡ ਕਰਨ ਦਾ ਸਮਰਥਨ ਦੇਣ ਵਾਲੇ ਸਾਰੇ ਪਾਥ ਵਿਕਲਪਾਂ 'ਤੇ ਪੈਂਦਾ ਹੈ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ਅਤੇ `rule_set.path` ਸ਼ਾਮਲ ਹਨ।

**11**:

ਕੁਝ ਪੁਰਾਣੇ chrome ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਹਟਾ ਦਿੱਤੇ ਗਏ ਹਨ ਅਤੇ ਉਨ੍ਹਾਂ ਦੀ ਥਾਂ chrome ਵਰਤਿਆ ਜਾਵੇਗਾ। [utls](/configuration/shared/tls#utls) ਦੇਖੋ।

**12**:

[ਸੋਰਸ ਫ਼ਾਰਮੈਟ](/configuration/rule-set/source-format/#version) ਦੇਖੋ।

### 1.9.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-beta.11

* uTLS ਨੂੰ v1.6.7 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**

**1**:

ਕੁਝ ਪੁਰਾਣੇ chrome ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ ਹਟਾ ਦਿੱਤੇ ਗਏ ਹਨ ਅਤੇ ਉਨ੍ਹਾਂ ਦੀ ਥਾਂ chrome ਵਰਤਿਆ ਜਾਵੇਗਾ। [utls](/configuration/shared/tls#utls) ਦੇਖੋ।

#### 1.10.0-beta.10

* `process_path_regex` ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_sing-box ਦੇ ਸਟੈਂਡਅਲੋਨ macOS ਵਰਜਨ (>=1.9.5/<1.10.0-beta.11) ਹੁਣ ਬਿਨਾਂ ਕੋਈ ਗੜਬੜ ਦਿਖਾਏ ਸ਼ੁਰੂ ਹੋਣ ਵਿੱਚ ਅਸਫਲ ਰਹਿੰਦੇ ਹਨ। ਸ਼ੁਰੂ ਕਰਨ ਲਈ ਸਿਸਟਮ ਐਕਸਟੈਂਸ਼ਨ ਨੂੰ ਹੱਥੀਂ **Full Disk Access** ਦੀ ਇਜਾਜ਼ਤ ਦੇਣੀ ਪੈਂਦੀ ਹੈ। ਸ਼ਾਇਦ ਇਸ ਦਾ ਕਾਰਨ Apple ਦੀ ਬਦਲੀ ਹੋਈ ਸੁਰੱਖਿਆ ਨੀਤੀ ਹੈ। ਅਸੀਂ ਆਉਣ ਵਾਲੇ ਵਰਜਨਾਂ ਵਿੱਚ ਵਰਤੋਂਕਾਰਾਂ ਨੂੰ ਇਸ ਬਾਰੇ ਸੂਚਿਤ ਕਰਾਂਗੇ।_

### 1.9.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.9.5

* quic-go ਨੂੰ v0.47.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* direct ਡਾਇਲਰ ਵੱਲੋਂ ਡੋਮੇਨ ਰਿਜ਼ੌਲਵ ਨਾ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਖਾਲੀ DNS ਕੈਸ਼ ਮਿਲਣ 'ਤੇ ਗੜਬੜ ਵਾਪਸ ਨਾ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* go1.23 ਨਾਲ ਬਿਲਡ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਸਟ੍ਰੀਮ ਸਨਿਫ਼ਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* clash-api ਵਿੱਚ ਗ਼ਲਤ ਰੀਡਾਇਰੈਕਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* wireguard ਇਵੈਂਟ ਚੈਨਲ ਲੀਕ ਠੀਕ ਕੀਤੀ ਗਈ
* ਕੈਸ਼ ਕੀਤੇ ਕਨੈਕਸ਼ਨ ਕਾਰਨ ਪੜ੍ਹਨ ਦੀ ਸਮਾਂ-ਸੀਮਾ ਬੇਅਸਰ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* Windows ਵਿੱਚ ਡਿਸਕਨੈਕਟ ਹੋਏ ਇੰਟਰਫ਼ੇਸ ਦੇ ਡਿਫ਼ੌਲਟ ਵਜੋਂ ਚੁਣੇ ਜਾਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* Apple ਪਲੇਟਫ਼ਾਰਮ ਦੇ ਕਲਾਇੰਟਾਂ ਦੇ ਬੰਡਲ ਪਛਾਣਕਰਤਾ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ **1**

**1**:

[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#apple-ਪਲੇਟਫ਼ਾਰਮ-ਕਲਾਇੰਟਾਂ-ਵਿੱਚ-bundle-identifier-ਅੱਪਡੇਟ-bundle-identifier-updates-in-apple-platform-clients) ਦੇਖੋ।

ਅਸੀਂ ਸਾਰੀਆਂ sing-box ਐਪਾਂ ਨੂੰ App Store 'ਤੇ ਵਾਪਸ ਲਿਆਉਣ ਲਈ ਅਜੇ ਵੀ ਕੰਮ ਕਰ ਰਹੇ ਹਾਂ। ਇਹ ਕੰਮ ਇੱਕ ਹਫ਼ਤੇ ਵਿੱਚ ਪੂਰਾ ਹੋ ਜਾਣਾ ਚਾਹੀਦਾ ਹੈ (SFI App Store 'ਤੇ ਅਤੇ ਬਾਕੀ ਐਪਾਂ TestFlight 'ਤੇ ਪਹਿਲਾਂ ਹੀ ਉਪਲਬਧ ਹਨ)।

#### 1.10.0-beta.8

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਇੱਕ ਇੰਟਰਨੈੱਟ ਵਰਤੋਂਕਾਰ ਦੀ ਮਦਦ ਨਾਲ ਅਸੀਂ sing-box ਐਪਾਂ ਨੂੰ App Store 'ਤੇ ਵਾਪਸ ਲਿਆ ਰਹੇ ਹਾਂ। ਇਹ ਕੰਮ ਇੱਕ ਮਹੀਨੇ ਵਿੱਚ ਪੂਰਾ ਹੋ ਜਾਣਾ ਚਾਹੀਦਾ ਹੈ (TestFlight ਪਹਿਲਾਂ ਹੀ ਉਪਲਬਧ ਹੈ)।_

#### 1.10.0-beta.7

* quic-go ਨੂੰ v0.47.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-beta.6

* RDP ਸਨਿਫ਼ਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) ਲਈ PNA ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-beta.3

* SSH ਸਨਿਫ਼ਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-beta.2

* go1.23 ਨਾਲ ਬਿਲਡ ਬਣਾਇਆ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.9.4

* quic-go ਨੂੰ v0.46.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* Hysteria2 BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਡੋਮੇਨ ਰਣਨੀਤੀ ਅਨੁਸਾਰ HTTPS ipv4hint/ipv6hint ਫ਼ਿਲਟਰ ਕੀਤੇ ਗਏ
* ਪ੍ਰਕਿਰਿਆ ਨਿਯਮ ਵਰਤਣ 'ਤੇ Android ਵਿੱਚ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਪਤਾ ਫ਼ਿਲਟਰ ਨਿਯਮਾਂ ਵੱਲੋਂ ਗ਼ੈਰ-IP ਪੁੱਛਗਿੱਛਾਂ ਸਵੀਕਾਰ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* shadowsocks AEAD ਬਹੁ-ਵਰਤੋਂਕਾਰ ਇਨਬਾਊਂਡਾਂ ਲਈ UDP ਸਰਵਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* v2ray QUIC ਟ੍ਰਾਂਸਪੋਰਟ ਲਈ ਅਗਲੇ ਪ੍ਰੋਟੋਕੋਲਾਂ ਦੀ ਡਿਫ਼ੌਲਟ ਸੂਚੀ ਠੀਕ ਕੀਤੀ ਗਈ
* ਪੋਰਟ ਰੇਂਜ ਦੇ ਸੰਰਚਨਾ ਵਿਕਲਪਾਂ ਦਾ ਡਿਫ਼ੌਲਟ ਅੰਤਿਮ ਮੁੱਲ ਠੀਕ ਕੀਤਾ ਗਿਆ
* v2ray ਟ੍ਰਾਂਸਪੋਰਟਾਂ ਨੂੰ ਰੀਸੈੱਟ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਨਿਯਮ-ਸੈੱਟ ਵੱਲੋਂ `domain_suffix` ਲਈ ਦੁਹਰੀਆਂ ਕੁੰਜੀਆਂ ਬਣਾਉਣ ਕਾਰਨ ਆਉਣ ਵਾਲਾ ਪੈਨਿਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਸਨਿਫ਼ਿੰਗ ਦੌਰਾਨ UDP ਕਨੈਕਸ਼ਨ ਲੀਕ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਸਾਡੇ Apple ਡਿਵੈਲਪਰ ਖਾਤੇ ਵਿੱਚ ਸਮੱਸਿਆਵਾਂ ਕਾਰਨ ਫ਼ਿਲਹਾਲ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ sing-box ਐਪਾਂ ਡਾਊਨਲੋਡ ਜਾਂ ਅੱਪਡੇਟ ਨਹੀਂ ਕੀਤੀਆਂ ਜਾ ਸਕਦੀਆਂ। ਜੇ ਤੁਹਾਡੀ ਕੰਪਨੀ ਜਾਂ ਸੰਸਥਾ App Store 'ਤੇ ਵਾਪਸ ਆਉਣ ਵਿੱਚ ਸਾਡੀ ਮਦਦ ਕਰਨ ਲਈ ਤਿਆਰ ਹੈ ਤਾਂ ਕਿਰਪਾ ਕਰਕੇ [ਸਾਡੇ ਨਾਲ ਸੰਪਰਕ ਕਰੋ](mailto:contact@sagernet.org)।_

#### 1.10.0-alpha.29

* quic-go ਨੂੰ v0.46.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-alpha.25

* AdGuard DNS Filter ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**

**1**:

ਨਵੀਂ ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ ਤੁਸੀਂ AdGuard Home ਤੋਂ ਬਿਨਾਂ sing-box ਵਿੱਚ AdGuard DNS Filter ਸੂਚੀਆਂ ਵਰਤ ਸਕਦੇ ਹੋ।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) ਦੇਖੋ।

#### 1.10.0-alpha.23

* QUIC ਸਨਿਫ਼ਰ ਲਈ Chromium ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* QUIC ਸਨਿਫ਼ਰ ਲਈ ਕਲਾਇੰਟ ਦੀ ਕਿਸਮ ਪਛਾਣਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

QUIC ਸਨਿਫ਼ਰ ਹੁਣ Chromium ਬੇਨਤੀਆਂ ਤੋਂ ਸਰਵਰ ਦਾ ਨਾਮ ਸਹੀ ਢੰਗ ਨਾਲ ਕੱਢ ਸਕਦਾ ਹੈ ਅਤੇ ਆਮ QUIC ਕਲਾਇੰਟਾਂ ਨੂੰ ਪਛਾਣ ਸਕਦਾ ਹੈ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ Chromium, Safari, Firefox ਅਤੇ quic-go (Chrome ਵਰਗਾ ਦਿੱਸਣ ਵਾਲੇ uquic ਸਮੇਤ) ਸ਼ਾਮਲ ਹਨ।

[ਪ੍ਰੋਟੋਕੋਲ ਸਨਿਫ਼ਿੰਗ](/configuration/route/sniff/) ਅਤੇ [ਰੂਟ ਨਿਯਮ](/configuration/route/rule/#client) ਦੇਖੋ।

#### 1.10.0-alpha.22

* ਨਿਯਮ-ਸੈੱਟਾਂ ਦੀ ਮੈਮੋਰੀ ਦੀ ਵਰਤੋਂ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ਸੋਰਸ ਫ਼ਾਰਮੈਟ](/configuration/rule-set/source-format/#version) ਦੇਖੋ।

#### 1.10.0-alpha.20

* DTLS ਸਨਿਫ਼ਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-alpha.19

* `rule-set decompile` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* `rule-set match` ਕਮਾਂਡ ਲਈ IP ਪਤੇ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-alpha.18

* `inline` ਨਾਂ ਦੀ ਨਵੀਂ ਨਿਯਮ-ਸੈੱਟ ਕਿਸਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* ਸਥਾਨਕ ਨਿਯਮ-ਸੈੱਟ ਨੂੰ ਆਪਣੇ ਆਪ ਮੁੜ ਲੋਡ ਕਰਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* fsnotify ਦੀ ਵਰਤੋਂ ਅੱਪਡੇਟ ਕੀਤੀ ਗਈ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[ਨਿਯਮ-ਸੈੱਟ](/configuration/rule-set/) ਦੀ ਨਵੀਂ ਕਿਸਮ inline (ਜੋ ਹੁਣ ਡਿਫ਼ੌਲਟ ਕਿਸਮ ਵੀ ਹੈ) ਨਾਲ ਤੁਸੀਂ ਨਿਯਮ-ਸੈੱਟ ਫ਼ਾਈਲ ਬਣਾਏ ਬਿਨਾਂ ਸਿੱਧੇ ਹੈੱਡਲੈੱਸ ਨਿਯਮ ਲਿਖ ਸਕਦੇ ਹੋ।

**2**:

sing-box ਹੁਣ fsnotify ਨੂੰ ਸਹੀ ਢੰਗ ਨਾਲ ਵਰਤਦਾ ਹੈ। ਨਿਗਰਾਨੀ ਹੇਠਲੀ ਫ਼ਾਈਲ ਮਿਟਾਉਣ ਜਾਂ ਨਾਮ ਬਦਲ ਕੇ (ਜਿਵੇਂ `mv` ਰਾਹੀਂ) ਮੁੜ ਬਣਾਉਣ 'ਤੇ ਵੀ ਨਿਗਰਾਨੀ ਜਾਰੀ ਰਹਿੰਦੀ ਹੈ।

ਇਸ ਦਾ ਅਸਰ ਮੁੜ ਲੋਡ ਕਰਨ ਦਾ ਸਮਰਥਨ ਦੇਣ ਵਾਲੇ ਸਾਰੇ ਪਾਥ ਵਿਕਲਪਾਂ 'ਤੇ ਪੈਂਦਾ ਹੈ, ਜਿਨ੍ਹਾਂ ਵਿੱਚ `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ਅਤੇ `rule_set.path` ਸ਼ਾਮਲ ਹਨ।

#### 1.10.0-alpha.17

* ਕੁਝ ਉਥਲ-ਪੁਥਲ ਵਾਲੀਆਂ ਤਬਦੀਲੀਆਂ **1**
* `rule_set_ipcidr_match_source` ਨਿਯਮ ਆਈਟਮਾਂ ਦੇ ਨਾਮ ਬਦਲੇ ਗਏ **2**
* `rule_set_ip_cidr_accept_empty` DNS ਪਤਾ ਫ਼ਿਲਟਰ ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **3**
* quic-go ਨੂੰ v0.45.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਹੋ ਸਕਦਾ ਹੈ ਕੁਝ ਚੀਜ਼ਾਂ ਸਹੀ ਕੰਮ ਨਾ ਕਰਨ। ਇਸ ਵਰਜਨ ਵਿੱਚ ਆਉਣ ਵਾਲੀਆਂ ਸਮੱਸਿਆਵਾਂ ਦੀ ਰਿਪੋਰਟ ਜ਼ਰੂਰ ਕਰੋ।

**2**:

`rule_set_ipcidr_match_source` ਰੂਟ ਅਤੇ DNS ਨਿਯਮ ਆਈਟਮਾਂ ਦਾ ਨਾਮ ਬਦਲ ਕੇ `rule_set_ip_cidr_match_source` ਰੱਖਿਆ ਗਿਆ ਹੈ ਅਤੇ ਇਨ੍ਹਾਂ ਨੂੰ sing-box 1.11.0 ਵਿੱਚ ਹਟਾ ਦਿੱਤਾ ਜਾਵੇਗਾ।

**3**:

[DNS ਨਿਯਮ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) ਦੇਖੋ।

#### 1.10.0-alpha.16

* `auto-route` ਅਤੇ `auto-redirect` ਲਈ ਕਸਟਮ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ਅਤੇ [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) ਦੇਖੋ।

#### 1.10.0-alpha.13

* TUN ਪਤਾ ਫ਼ੀਲਡ ਮਿਲਾਏ ਗਏ **1**
* ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਲਈ ਰੂਟ ਪਤਾ ਸੈੱਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**

**1**:

[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#tun-ਪਤਾ-ਫ਼ੀਲਡ-ਮਿਲਾ-ਦਿੱਤੇ-ਗਏ-ਹਨ-tun-address-fields-are-merged) ਦੇਖੋ।

**2**:

ਨਵੀਂ ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ ਤੁਸੀਂ ਦੱਸੇ ਨਿਯਮ-ਸੈੱਟਾਂ ਦੇ ਮੰਜ਼ਿਲ IP CIDR ਨਿਯਮ ਫ਼ਾਇਰਵਾਲ ਵਿੱਚ ਆਪਣੇ ਆਪ ਸੈੱਟ ਕਰ ਸਕੋਗੇ।

ਬਿਹਤਰ ਪ੍ਰਦਰਸ਼ਨ ਲਈ ਦੱਸੀਆਂ ਜਾਂ ਨਾ ਦੱਸੀਆਂ ਮੰਜ਼ਿਲਾਂ ਵੱਲ ਜਾਣ ਵਾਲਾ ਟ੍ਰੈਫ਼ਿਕ sing-box ਦੇ ਰੂਟਾਂ ਨੂੰ ਬਾਈਪਾਸ ਕਰੇਗਾ (ਜਿਵੇਂ ਰਾਊਟਰ 'ਤੇ ਸਿੱਧੇ ਟ੍ਰੈਫ਼ਿਕ ਦੀ ਹਾਰਡਵੇਅਰ ਆਫ਼ਲੋਡਿੰਗ ਜਾਰੀ ਰੱਖਣ ਲਈ)।

[route_address_set](/configuration/inbound/tun/#route_address_set) ਅਤੇ [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) ਦੇਖੋ।

#### 1.10.0-alpha.12

* ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਵੱਲੋਂ nftables ਦੀ ਫ਼ਾਰਵਰਡ ਚੇਨ ਸਹੀ ਢੰਗ ਨਾਲ ਸੈੱਟ ਨਾ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.9.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-alpha.10

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.9.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-alpha.8

* go1.18 ਅਤੇ go1.19 ਲਈ ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ **1**
* quic-go ਨੂੰ v0.45.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* Hysteria2 BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਰੱਖ-ਰਖਾਅ ਦੀਆਂ ਮੁਸ਼ਕਲਾਂ ਕਾਰਨ, sing-box 1.10.0 ਨੂੰ ਕੰਪਾਈਲ ਕਰਨ ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.20 ਦੀ ਲੋੜ ਹੈ।

### 1.9.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-alpha.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.10.0-alpha.5

* ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**

**1**:

nftables ਸਮਰਥਨ ਅਤੇ DNS ਹਾਈਜੈਕਿੰਗ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ ਹਨ।

`auto_route` ਅਤੇ `auto_redirect` ਵਾਲੇ Tun ਇਨਬਾਊਂਡ ਹੁਣ ਰਾਊਟਰਾਂ 'ਤੇ **ਬਿਨਾਂ ਕਿਸੇ ਦਖ਼ਲ ਦੇ** ਉਮੀਦ ਮੁਤਾਬਕ ਕੰਮ ਕਰਦੇ ਹਨ।

#### 1.10.0-alpha.4

* ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* Linux 'ਤੇ ਆਟੋ-ਰੂਟ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **2**

**1**:

`auto_route` ਅਤੇ `auto_redirect` ਵਾਲੇ Tun ਇਨਬਾਊਂਡ ਹੁਣ ਰਾਊਟਰਾਂ 'ਤੇ ਉਮੀਦ ਮੁਤਾਬਕ ਕੰਮ ਕਰਦੇ ਹਨ।

**2**:

`auto_route` ਅਤੇ `strict_route` ਵਾਲੇ Tun ਇਨਬਾਊਂਡ ਹੁਣ ਰਾਊਟਰਾਂ ਅਤੇ ਸਰਵਰਾਂ 'ਤੇ ਉਮੀਦ ਮੁਤਾਬਕ ਕੰਮ ਕਰਦੇ ਹਨ ਪਰ [exclude_interface](/configuration/inbound/tun/#exclude_interface) ਦੀ ਵਰਤੋਂ ਦਾ ਤਰੀਕਾ ਅੱਪਡੇਟ ਕਰਨ ਦੀ ਲੋੜ ਹੈ।

#### 1.10.0-alpha.2

* ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਨੂੰ Tun ਵਿੱਚ ਭੇਜਿਆ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Linux ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ ਹੈ।

[Tun](/configuration/inbound/tun/#auto_redirect) ਦੇਖੋ।

#### 1.10.0-alpha.1

* JSON ਸੰਰਚਨਾ ਵਿੱਚ ਆਖ਼ਰੀ ਆਈਟਮ ਤੋਂ ਬਾਅਦ ਕੌਮੇ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Android ਲਈ ਸਧਾਰਨ ਆਟੋ-ਰੀਡਾਇਰੈਕਟ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* BitTorrent ਸਨਿਫ਼ਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**

**1**:

ਇਸ ਨਾਲ ਤੁਸੀਂ sing-box ਦੇ Android ਕਲਾਇੰਟ ਵਿੱਚ redirect ਇਨਬਾਊਂਡ ਵਰਤ ਸਕਦੇ ਹੋ ਅਤੇ ਇਹ su ਰਾਹੀਂ IPv4 TCP ਰੀਡਾਇਰੈਕਸ਼ਨ ਆਪਣੇ ਆਪ ਸੈੱਟ ਕਰਦਾ ਹੈ।

ਇਸ ਨਾਲ ਕੁਝ OCD ਮਰੀਜ਼ਾਂ ਦੇ ਲੱਛਣ ਘਟ ਸਕਦੇ ਹਨ ਜਿਨ੍ਹਾਂ ਨੂੰ ਲੱਗਦਾ ਹੈ ਕਿ ਸਿਸਟਮ HTTP ਪ੍ਰੌਕਸੀ ਦੇ ਮੁਕਾਬਲੇ redirect ਨਾਲ ਬਿਜਲੀ ਦੀ ਚੰਗੀ ਬੱਚਤ ਹੋ ਸਕਦੀ ਹੈ।

[ਰੀਡਾਇਰੈਕਟ](/configuration/inbound/redirect/) ਦੇਖੋ।

**2**:

[ਪ੍ਰੋਟੋਕੋਲ ਸਨਿਫ਼ਿੰਗ](/configuration/route/sniff/) ਦੇਖੋ।

### 1.9.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

1.8 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* `domain_suffix` ਦਾ ਵਿਹਾਰ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* Windows 'ਤੇ `process_path` ਦਾ ਫ਼ਾਰਮੈਟ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **2**
* ਪਤਾ ਫ਼ਿਲਟਰ DNS ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **3**
* `client-subnet` DNS ਵਿਕਲਪਾਂ ਲਈ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* ਰੱਦ ਕੀਤੇ DNS ਜਵਾਬ ਕੈਸ਼ ਕਰਨ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **5**
* `bypass_domain` ਅਤੇ `search_domain` ਪਲੇਟਫ਼ਾਰਮ HTTP ਪ੍ਰੌਕਸੀ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **6**
* DNS ਨਿਯਮਾਂ ਵਿੱਚ ਗੁੰਮ `rule_set_ipcidr_match_source` ਆਈਟਮ ਬਹਾਲ ਕੀਤੀ ਗਈ **7**
* Windows ਦੇ ਪਾਵਰ ਇਵੈਂਟ ਸੰਭਾਲਣ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* `dns.independent_cache` ਅਸਮਰੱਥ ਹੋਣ 'ਤੇ fake-ip DNS ਟ੍ਰਾਂਸਪੋਰਟ ਲਈ ਕੈਸ਼ ਹਮੇਸ਼ਾ ਅਸਮਰੱਥ ਰੱਖਿਆ ਜਾਂਦਾ ਹੈ
* DNS ਜਵਾਬ ਛੋਟੇ ਕਰਨ ਦੇ ਤਰੀਕੇ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* Hysteria ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* quic-go ਨੂੰ v0.43.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ 20240422.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* TunnelVision ਹਮਲਿਆਂ ਦਾ ਅਸਰ ਘਟਾਇਆ ਗਿਆ **8**

**1**:

[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#domain_suffix-ਵਿਵਹਾਰ-ਅੱਪਡੇਟ-domain_suffix-behavior-update) ਦੇਖੋ।

**2**:

[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#windows-ਤੇ-process_path-ਫ਼ਾਰਮੈਟ-ਅੱਪਡੇਟ-process_path-format-update-on-windows) ਦੇਖੋ।

**3**:

ਨਵੀਂ DNS ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ ਤੁਸੀਂ **DNS ਲੀਕਾਂ** ਰਾਹੀਂ ਚੀਨੀ ਵੈੱਬਸਾਈਟਾਂ ਨੂੰ ਹੋਰ ਸਟੀਕ ਢੰਗ ਨਾਲ ਬਾਈਪਾਸ ਕਰ ਸਕਦੇ ਹੋ। ਇਹ ਤਰੀਕਾ ਵਰਤਣ 'ਤੇ ਬਿਨਾਂ ਇਨਕ੍ਰਿਪਸ਼ਨ ਵਾਲਾ ਸਥਾਨਕ DNS ਨਾ ਵਰਤੋ।

[ਪੁਰਾਣੇ ਪਤਾ ਫ਼ਿਲਟਰ ਫ਼ੀਲਡ](/configuration/dns/rule#ਪੁਰਾਣੇ-ਐਡਰੈੱਸ-ਫ਼ਿਲਟਰ-ਫ਼ੀਲਡ-legacy-address-filter-fields) ਦੇਖੋ।

[ਕਲਾਇੰਟ ਦੀ ਉਦਾਹਰਨ](/manual/proxy/client#ਚੀਨੀ-ਵਰਤੋਂਕਾਰਾਂ-ਲਈ-ਟਰੈਫ਼ਿਕ-ਬਾਈਪਾਸ-ਵਰਤੋਂ-traffic-bypass-usage-for-chinese-users) ਅੱਪਡੇਟ ਕੀਤੀ ਗਈ।

**4**:

[DNS](/configuration/dns), [DNS ਸਰਵਰ](/configuration/dns/server) ਅਤੇ [DNS ਨਿਯਮ](/configuration/dns/rule) ਦੇਖੋ।

ਇਸ ਵਿਸ਼ੇਸ਼ਤਾ ਸਦਕਾ `alpha.1` ਵਿੱਚ ਦੱਸੀ ਸਥਿਤੀ ਵਿੱਚ ਹੁਣ DNS ਬੇਨਤੀਆਂ ਲੀਕ ਨਹੀਂ ਹੁੰਦੀਆਂ, ਇਸ ਲਈ [ਕਲਾਇੰਟ ਦੀ ਉਦਾਹਰਨ](/manual/proxy/client#ਚੀਨੀ-ਵਰਤੋਂਕਾਰਾਂ-ਲਈ-ਟਰੈਫ਼ਿਕ-ਬਾਈਪਾਸ-ਵਰਤੋਂ-traffic-bypass-usage-for-chinese-users) ਅੱਪਡੇਟ ਕੀਤੀ ਗਈ ਹੈ।

**5**:

ਨਵੀਂ ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ ਤੁਸੀਂ [ਪੁਰਾਣੇ ਪਤਾ ਫ਼ਿਲਟਰ ਫ਼ੀਲਡਾਂ](/configuration/dns/rule/#ਪੁਰਾਣੇ-ਐਡਰੈੱਸ-ਫ਼ਿਲਟਰ-ਫ਼ੀਲਡ-legacy-address-filter-fields) ਦੀ ਜਾਂਚ ਦੇ ਨਤੀਜੇ ਮਿਆਦ ਪੁੱਗਣ ਤੱਕ ਕੈਸ਼ ਕਰ ਸਕਦੇ ਹੋ।

**6**:

[TUN](/configuration/inbound/tun) ਇਨਬਾਊਂਡ ਦੇਖੋ।

**7**:

[DNS ਨਿਯਮ](/configuration/dns/rule/) ਦੇਖੋ।

**8**:

[TunnelVision](/manual/misc/tunnelvision) ਦੇਖੋ।

#### 1.9.0-rc.22

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-rc.20

* Linux ਆਟੋ-ਰੂਟ ਵਿੱਚ `*_route_address` ਨੂੰ ਤਰਜੀਹ ਦਿੱਤੀ ਗਈ
* Darwin ਆਟੋ-ਰੂਟ ਵਿੱਚ `*_route_address` ਠੀਕ ਕੀਤਾ ਗਿਆ

#### 1.8.14

* hysteria2 ਵਿੱਚ ਪੈਨਿਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-rc.18

* EDNS0 ਕਲਾਇੰਟ ਸਬਨੈੱਟ ਵਿਕਲਪਾਂ ਵਿੱਚ ਕਸਟਮ ਅਗੇਤਰ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* hysteria2 ਵਿੱਚ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* `store_rdrc` ਖ਼ਰਾਬ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* quic-go ਨੂੰ v0.43.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-rc.16

* TunnelVision ਹਮਲਿਆਂ ਦਾ ਅਸਰ ਘਟਾਇਆ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[TunnelVision](/manual/misc/tunnelvision) ਦੇਖੋ।

#### 1.9.0-rc.15

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.13

* fake-ip ਮੈਪਿੰਗ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-rc.14

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-rc.13

* Hysteria ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* quic-go ਨੂੰ v0.43.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ 20240422.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.12

* ਹੁਣ ਸਾਡੇ ਕੋਲ ਅਧਿਕਾਰਤ APT ਅਤੇ DNF ਰਿਪੋਜ਼ਿਟਰੀਆਂ ਹਨ **1**
* QUIC ਪ੍ਰੋਟੋਕੋਲਾਂ ਲਈ ਪੈਕੇਟ MTU ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਥਿਰ ਅਤੇ ਬੀਟਾ ਵਰਜਨ ਸ਼ਾਮਲ ਹਨ। <https://sing-box.sagernet.org/installation/package-manager/> ਦੇਖੋ

#### 1.9.0-rc.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.10

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-beta.17

* `quic-go` ਨੂੰ v0.42.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-beta.16

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_Apple ਨੇ ਸਾਡੀ TestFlight ਵੰਡ ਅਸਥਾਈ ਤੌਰ 'ਤੇ ਰੋਕ ਦਿੱਤੀ ਹੈ (ਸ਼ਾਇਦ ਬਹੁਤ ਜ਼ਿਆਦਾ ਬੀਟਾ ਵਰਜਨਾਂ ਕਾਰਨ)। ਹੁਣ ਤੁਸੀਂ ਟੈਸਟ ਵਿੱਚ ਸ਼ਾਮਲ ਨਹੀਂ ਹੋ ਸਕਦੇ ਅਤੇ sing-box ਬੀਟਾ ਐਪ ਇੰਸਟਾਲ ਜਾਂ ਅੱਪਡੇਟ ਨਹੀਂ ਕਰ ਸਕਦੇ। ਕਿਰਪਾ ਕਰਕੇ ਮਾਮਲਾ ਸੁਲਝਣ ਤੱਕ ਸਬਰ ਨਾਲ ਉਡੀਕ ਕਰੋ।_

#### 1.9.0-beta.14

* gVisor ਨੂੰ 20240212.0-65-g71212d503 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.9

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.8

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-beta.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-beta.6

* ਪਤਾ ਫ਼ਿਲਟਰ DNS ਨਿਯਮ ਆਈਟਮਾਂ ਠੀਕ ਕੀਤੀਆਂ ਗਈਆਂ **1**
* DNS ਆਊਟਬਾਊਂਡ ਵੱਲੋਂ ਜਵਾਬ ਵਿੱਚ ਗ਼ਲਤ ਡਾਟਾ ਭੇਜਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਕੁਝ ਹਾਲਾਤਾਂ ਵਿੱਚ ਪਤਾ ਫ਼ਿਲਟਰ DNS ਨਿਯਮ ਗ਼ਲਤੀ ਨਾਲ ਰੱਦ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ। ਜੇ ਤੁਸੀਂ ਨਤੀਜੇ ਸੰਭਾਲਣ ਲਈ `store_rdrc` ਸਮਰੱਥ ਕੀਤਾ ਹੈ ਤਾਂ ਕੈਸ਼ ਫ਼ਾਈਲ ਸਾਫ਼ ਕਰਨ ਬਾਰੇ ਵਿਚਾਰ ਕਰੋ।

#### 1.8.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.15

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.14

* DNS ਜਵਾਬ ਛੋਟੇ ਕਰਨ ਦੇ ਤਰੀਕੇ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.13

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.12

* Windows ਦੇ ਪਾਵਰ ਇਵੈਂਟ ਸੰਭਾਲਣ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* `dns.independent_cache` ਅਸਮਰੱਥ ਹੋਣ 'ਤੇ fake-ip DNS ਟ੍ਰਾਂਸਪੋਰਟ ਲਈ ਕੈਸ਼ ਹਮੇਸ਼ਾ ਅਸਮਰੱਥ ਰੱਖਿਆ ਜਾਂਦਾ ਹੈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.11

* DNS ਨਿਯਮਾਂ ਵਿੱਚ ਗੁੰਮ `rule_set_ipcidr_match_source` ਆਈਟਮ ਬਹਾਲ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[DNS ਨਿਯਮ](/configuration/dns/rule/) ਦੇਖੋ।

#### 1.9.0-alpha.10

* `bypass_domain` ਅਤੇ `search_domain` ਪਲੇਟਫ਼ਾਰਮ HTTP ਪ੍ਰੌਕਸੀ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[TUN](/configuration/inbound/tun) ਇਨਬਾਊਂਡ ਦੇਖੋ।

#### 1.9.0-alpha.8

* ਰੱਦ ਕੀਤੇ DNS ਜਵਾਬ ਕੈਸ਼ ਕਰਨ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਨਵੀਂ ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ ਤੁਸੀਂ [ਪੁਰਾਣੇ ਪਤਾ ਫ਼ਿਲਟਰ ਫ਼ੀਲਡਾਂ](/configuration/dns/rule/#ਪੁਰਾਣੇ-ਐਡਰੈੱਸ-ਫ਼ਿਲਟਰ-ਫ਼ੀਲਡ-legacy-address-filter-fields) ਦੀ ਜਾਂਚ ਦੇ ਨਤੀਜੇ ਮਿਆਦ ਪੁੱਗਣ ਤੱਕ ਕੈਸ਼ ਕਰ ਸਕਦੇ ਹੋ।

#### 1.9.0-alpha.7

* gVisor ਨੂੰ 20240206.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.3

* `quic-go` ਨੂੰ v0.41.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.9.0-alpha.2

* `client-subnet` DNS ਵਿਕਲਪਾਂ ਲਈ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[DNS](/configuration/dns), [DNS ਸਰਵਰ](/configuration/dns/server) ਅਤੇ [DNS ਨਿਯਮ](/configuration/dns/rule) ਦੇਖੋ।

ਇਸ ਵਿਸ਼ੇਸ਼ਤਾ ਸਦਕਾ `alpha.1` ਵਿੱਚ ਦੱਸੀ ਸਥਿਤੀ ਵਿੱਚ ਹੁਣ DNS ਬੇਨਤੀਆਂ ਲੀਕ ਨਹੀਂ ਹੁੰਦੀਆਂ, ਇਸ ਲਈ [ਕਲਾਇੰਟ ਦੀ ਉਦਾਹਰਨ](/manual/proxy/client#ਚੀਨੀ-ਵਰਤੋਂਕਾਰਾਂ-ਲਈ-ਟਰੈਫ਼ਿਕ-ਬਾਈਪਾਸ-ਵਰਤੋਂ-traffic-bypass-usage-for-chinese-users) ਅੱਪਡੇਟ ਕੀਤੀ ਗਈ ਹੈ।

#### 1.9.0-alpha.1

* `domain_suffix` ਦਾ ਵਿਹਾਰ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* Windows 'ਤੇ `process_path` ਦਾ ਫ਼ਾਰਮੈਟ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **2**
* ਪਤਾ ਫ਼ਿਲਟਰ DNS ਨਿਯਮ ਆਈਟਮਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **3**

**1**:

[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#domain_suffix-ਵਿਵਹਾਰ-ਅੱਪਡੇਟ-domain_suffix-behavior-update) ਦੇਖੋ।

**2**:

[ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#windows-ਤੇ-process_path-ਫ਼ਾਰਮੈਟ-ਅੱਪਡੇਟ-process_path-format-update-on-windows) ਦੇਖੋ।

**3**:

ਨਵੀਂ DNS ਵਿਸ਼ੇਸ਼ਤਾ ਨਾਲ ਤੁਸੀਂ **DNS ਲੀਕਾਂ** ਰਾਹੀਂ ਚੀਨੀ ਵੈੱਬਸਾਈਟਾਂ ਨੂੰ ਹੋਰ ਸਟੀਕ ਢੰਗ ਨਾਲ ਬਾਈਪਾਸ ਕਰ ਸਕਦੇ ਹੋ। ਇਹ ਤਰੀਕਾ ਵਰਤਣ 'ਤੇ ਬਿਨਾਂ ਇਨਕ੍ਰਿਪਸ਼ਨ ਵਾਲਾ ਸਥਾਨਕ DNS ਨਾ ਵਰਤੋ।

[ਪੁਰਾਣੇ ਪਤਾ ਫ਼ਿਲਟਰ ਫ਼ੀਲਡ](/configuration/dns/rule#ਪੁਰਾਣੇ-ਐਡਰੈੱਸ-ਫ਼ਿਲਟਰ-ਫ਼ੀਲਡ-legacy-address-filter-fields) ਦੇਖੋ।

[ਕਲਾਇੰਟ ਦੀ ਉਦਾਹਰਨ](/manual/proxy/client#ਚੀਨੀ-ਵਰਤੋਂਕਾਰਾਂ-ਲਈ-ਟਰੈਫ਼ਿਕ-ਬਾਈਪਾਸ-ਵਰਤੋਂ-traffic-bypass-usage-for-chinese-users) ਅੱਪਡੇਟ ਕੀਤੀ ਗਈ।

#### 1.8.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.8.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

1.7 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* ਕੈਸ਼ ਫ਼ਾਈਲ ਨੂੰ Clash API ਤੋਂ ਵੱਖਰੇ ਵਿਕਲਪਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕੀਤਾ ਗਿਆ **1**
* [ਨਿਯਮ-ਸੈੱਟ](/configuration/rule-set/) ਪੇਸ਼ ਕੀਤਾ ਗਿਆ **2**
* `sing-box geoip`, `sing-box geosite` ਅਤੇ `sing-box rule-set` ਕਮਾਂਡਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **3**
* ਇੱਕ ਤਰਕਪੂਰਨ ਨਿਯਮ ਅੰਦਰ ਦੂਜਾ ਰੱਖਣ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ **4**
* `source_ip_is_private` ਅਤੇ `ip_is_private` ਦੇ ਵੱਖਰੇ ਨਿਯਮ **5**
* JSON ਡੀਕੋਡ ਗੜਬੜ ਸੁਨੇਹੇ ਵਿੱਚ ਸੰਦਰਭ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **6**
* ਅੰਦਰੂਨੀ fake-ip ਪੁੱਛਗਿੱਛਾਂ ਰੱਦ ਕੀਤੀਆਂ ਗਈਆਂ **7**
* TUN ਅਤੇ WireGuard ਦੇ ਸਿਸਟਮ ਇੰਟਰਫ਼ੇਸ ਲਈ GSO ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **8**
* URLTest ਆਊਟਬਾਊਂਡ ਲਈ `idle_timeout` ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **9**
* ਲੂਪਬੈਕ ਦੀ ਸਧਾਰਨ ਪਛਾਣ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਵਿਹਲੇ ਕਨੈਕਸ਼ਨਾਂ ਦੀ ਮੈਮੋਰੀ ਦੀ ਵਰਤੋਂ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* uTLS ਨੂੰ 1.5.4 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **10**
* ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ **11**

**1**:

[ਕੈਸ਼ ਫ਼ਾਈਲ](/configuration/experimental/cache-file/) ਅਤੇ [ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#clash-api-ਤੋਂ-ਕੈਸ਼-ਫ਼ਾਈਲ-ਨੂੰ-ਸੁਤੰਤਰ-ਵਿਕਲਪਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-cache-file-from-clash-api-to-independent-options) ਦੇਖੋ।

**2**:

ਨਿਯਮ-ਸੈੱਟ ਨਿਯਮਾਂ ਦਾ ਇੱਕ ਸੁਤੰਤਰ ਸੰਗ੍ਰਹਿ ਹੈ ਜਿਸ ਨੂੰ ਪ੍ਰਦਰਸ਼ਨ ਬਿਹਤਰ ਬਣਾਉਣ ਲਈ ਬਾਈਨਰੀਆਂ ਵਿੱਚ ਕੰਪਾਈਲ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ। ਪੁਰਾਣੇ GeoIP ਅਤੇ Geosite ਸਰੋਤਾਂ ਦੇ ਮੁਕਾਬਲੇ ਇਸ ਵਿੱਚ ਵਧੇਰੇ ਕਿਸਮਾਂ ਦੇ ਨਿਯਮ ਸ਼ਾਮਲ ਹੋ ਸਕਦੇ ਹਨ। ਇਹ ਤੇਜ਼ੀ ਨਾਲ ਲੋਡ ਹੁੰਦਾ ਹੈ, ਘੱਟ ਮੈਮੋਰੀ ਵਰਤਦਾ ਹੈ ਅਤੇ ਆਪਣੇ ਆਪ ਅੱਪਡੇਟ ਹੋ ਸਕਦਾ ਹੈ।

[ਰੂਟ#rule_set](/configuration/route/#rule_set), [ਰੂਟ ਨਿਯਮ](/configuration/route/rule/), [DNS ਨਿਯਮ](/configuration/dns/rule/), [ਨਿਯਮ-ਸੈੱਟ](/configuration/rule-set/), [ਸੋਰਸ ਫ਼ਾਰਮੈਟ](/configuration/rule-set/source-format/) ਅਤੇ [ਹੈੱਡਲੈੱਸ ਨਿਯਮ](/configuration/rule-set/headless-rule/) ਦੇਖੋ।

GEO ਸਰੋਤਾਂ ਦੀ ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [GeoIP ਨੂੰ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#geoip-ਨੂੰ-ਨਿਯਮ-ਸੈੱਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-geoip-to-rule-sets) ਅਤੇ [Geosite ਨੂੰ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#geosite-ਨੂੰ-ਨਿਯਮ-ਸੈੱਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-geosite-to-rule-sets) ਦੇਖੋ।

**3**:

ਨਵੀਆਂ ਕਮਾਂਡਾਂ GeoIP, Geosite ਅਤੇ ਨਿਯਮ-ਸੈੱਟ ਸਰੋਤਾਂ ਦਾ ਪ੍ਰਬੰਧ ਕਰਦੀਆਂ ਹਨ ਅਤੇ GEO ਸਰੋਤਾਂ ਨੂੰ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰਨ ਵਿੱਚ ਤੁਹਾਡੀ ਮਦਦ ਕਰਦੀਆਂ ਹਨ।

**4**:

ਰੂਟ ਨਿਯਮਾਂ, DNS ਨਿਯਮਾਂ ਅਤੇ ਨਵੇਂ ਹੈੱਡਲੈੱਸ ਨਿਯਮ ਦੇ ਤਰਕਪੂਰਨ ਨਿਯਮਾਂ ਅੰਦਰ ਹੁਣ ਹੋਰ ਤਰਕਪੂਰਨ ਨਿਯਮ ਰੱਖੇ ਜਾ ਸਕਦੇ ਹਨ।

**5**:

GeoIP ਵਿੱਚ `private` ਨਾਂ ਦਾ ਕੋਈ ਦੇਸ਼ ਕਦੇ ਨਹੀਂ ਸੀ। ਅਸਲ ਵਿੱਚ ਇਹ V2Ray ਦੇ ਅੰਦਰ ਲਾਗੂ ਕੀਤਾ ਗਿਆ ਸੀ। GeoIP ਨੂੰ ਬੰਦ ਕਰਨ ਦਾ ਫ਼ੈਸਲਾ ਹੋਣ ਮਗਰੋਂ ਅਸੀਂ ਇਹ ਨਿਯਮ ਵੱਖਰਾ ਕਰ ਦਿੱਤਾ। [ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#geoip-ਨੂੰ-ਨਿਯਮ-ਸੈੱਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-geoip-to-rule-sets) ਦੇਖੋ।

**6**:

JSON ਪਾਰਸ ਗੜਬੜਾਂ ਵਿੱਚ ਹੁਣ ਮੌਜੂਦਾ ਕੁੰਜੀ ਦਾ ਪਾਥ ਸ਼ਾਮਲ ਹੋਵੇਗਾ। ਇਹ ਸਿਰਫ਼ Go 1.21+ ਨਾਲ ਕੰਪਾਈਲ ਕਰਨ 'ਤੇ ਲਾਗੂ ਹੁੰਦਾ ਹੈ।

**7**:

ਸਾਰੀਆਂ ਅੰਦਰੂਨੀ DNS ਪੁੱਛਗਿੱਛਾਂ ਹੁਣ ਉਹ DNS ਨਿਯਮ ਛੱਡ ਦਿੰਦੀਆਂ ਹਨ ਜਿਨ੍ਹਾਂ ਵਿੱਚ `server` ਦੀ ਕਿਸਮ `fakeip` ਹੈ। ਡਿਫ਼ੌਲਟ DNS ਸਰਵਰ ਵੀ ਹੁਣ `fakeip` ਨਹੀਂ ਹੋ ਸਕਦਾ ਹੈ।

ਇਸ ਤਬਦੀਲੀ ਦਾ ਮਕਸਦ ਗ਼ਲਤ ਵਰਤੋਂ ਨੂੰ ਰੋਕਣਾ ਹੈ। ਆਮ ਤੌਰ 'ਤੇ ਤੁਹਾਨੂੰ ਕੁਝ ਕਰਨ ਦੀ ਲੋੜ ਨਹੀਂ ਹੈ।

**8**:

[TUN](/configuration/inbound/tun/) ਇਨਬਾਊਂਡ ਅਤੇ [WireGuard](/configuration/outbound/wireguard/) ਆਊਟਬਾਊਂਡ ਦੇਖੋ।

**9**:

ਜਦੋਂ URLTest ਇੱਕ ਖ਼ਾਸ ਸਮੇਂ ਤੱਕ ਵਿਹਲਾ ਰਹੇਗਾ ਤਾਂ ਦੇਰੀ ਮਾਪਣ ਵਾਲਾ ਨਿਯਤ ਟੈਸਟ ਰੋਕ ਦਿੱਤਾ ਜਾਵੇਗਾ।

**10**:

ਕੁਝ ਨਵੇਂ [ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ](/configuration/shared/tls#utls) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ ਹਨ। ਇਸ ਤੋਂ ਇਲਾਵਾ ਇਸ ਰੀਲੀਜ਼ ਤੋਂ uTLS ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.20 ਦੀ ਲੋੜ ਹੈ।

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ਅਤੇ `wireguard-go` ਨੂੰ ਨਵੀਨਤਮ ਵਰਜਨ 'ਤੇ, `quic-go` ਨੂੰ `0.40.1` 'ਤੇ ਅਤੇ `gvisor` ਨੂੰ `20231204.0` 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

#### 1.8.0-rc.11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.8

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-rc.10

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.7

* V2Ray ਟ੍ਰਾਂਸਪੋਰਟ ਵਿੱਚ `path` ਦੀ ਪੁਸ਼ਟੀ ਦਾ ਤਰੀਕਾ ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[V2Ray ਟ੍ਰਾਂਸਪੋਰਟ](/configuration/shared/v2ray-transport/) ਦੇਖੋ।

#### 1.8.0-rc.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-rc.3

* V2Ray ਟ੍ਰਾਂਸਪੋਰਟ ਵਿੱਚ `path` ਦੀ ਪੁਸ਼ਟੀ ਦਾ ਤਰੀਕਾ ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[V2Ray ਟ੍ਰਾਂਸਪੋਰਟ](/configuration/shared/v2ray-transport/) ਦੇਖੋ।

#### 1.7.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-rc.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-beta.9

* ਲੂਪਬੈਕ ਦੀ ਸਧਾਰਨ ਪਛਾਣ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-alpha.17

* TUN ਅਤੇ WireGuard ਦੇ ਸਿਸਟਮ ਇੰਟਰਫ਼ੇਸ ਲਈ GSO ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* uTLS ਨੂੰ 1.5.4 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **2**
* ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ **3**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[TUN](/configuration/inbound/tun/) ਇਨਬਾਊਂਡ ਅਤੇ [WireGuard](/configuration/outbound/wireguard/) ਆਊਟਬਾਊਂਡ ਦੇਖੋ।

**2**:

ਕੁਝ ਨਵੇਂ [ਫ਼ਿੰਗਰਪ੍ਰਿੰਟ](/configuration/shared/tls#utls) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ ਹਨ। ਇਸ ਤੋਂ ਇਲਾਵਾ ਇਸ ਰੀਲੀਜ਼ ਤੋਂ uTLS ਲਈ ਘੱਟੋ-ਘੱਟ Go 1.20 ਦੀ ਲੋੜ ਹੈ।

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ਅਤੇ `wireguard-go` ਨੂੰ ਨਵੀਨਤਮ ਵਰਜਨ 'ਤੇ ਅਤੇ `gvisor` ਨੂੰ `20231204.0` 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

ਇਸ ਨਾਲ ਕੁਝ ਖ਼ਰਾਬ ਹੋ ਸਕਦਾ ਹੈ। ਸ਼ੁਭਕਾਮਨਾਵਾਂ!

#### 1.7.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

_ਲੰਮੀ ਉਡੀਕ ਕਾਰਨ ਇਸ ਵਰਜਨ ਲਈ ਹੁਣ Apple App Store ਦੀ ਮਨਜ਼ੂਰੀ ਦੀ ਉਡੀਕ ਨਹੀਂ ਕੀਤੀ ਜਾ ਰਹੀ। ਇਸ ਲਈ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ 'ਤੇ ਅੱਪਡੇਟ ਦੇਰੀ ਨਾਲ ਆਉਣਗੇ।_

#### 1.8.0-alpha.16

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-alpha.15

* ਕੁਝ ਉਥਲ-ਪੁਥਲ ਵਾਲੀਆਂ ਤਬਦੀਲੀਆਂ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਵਿਹਲੇ ਕਨੈਕਸ਼ਨਾਂ ਦੀ ਮੈਮੋਰੀ ਦੀ ਵਰਤੋਂ ਬਿਹਤਰ ਬਣਾਉਣ ਲਈ ਤਿਆਰ ਕੀਤੀਆਂ ਇਨ੍ਹਾਂ ਤਬਦੀਲੀਆਂ ਦਾ ਅਸਰ ਹੇਠਲੇ ਪ੍ਰੋਟੋਕੋਲਾਂ 'ਤੇ ਪੈ ਸਕਦਾ ਹੈ:

| ਪ੍ਰੋਟੋਕੋਲ | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP ਪ੍ਰੌਕਸੀ ਸਰਵਰ | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| ਮਲਟੀਪਲੈਕਸ | ✗ | ✓ |
| ਸਧਾਰਨ TLS (ਵਾਧੂ ਉਪ-ਪ੍ਰੋਟੋਕੋਲਾਂ ਤੋਂ ਬਿਨਾਂ Trojan/VLESS) | ✓ | /                |
| ਹੋਰ ਪ੍ਰੋਟੋਕੋਲ | ✗ | ✗ |

ਇਸੇ ਦੌਰਾਨ ਪਹਿਲਾਂ ਤੋਂ ਕੰਮ ਕਰਦੀ ਹਰ ਚੀਜ਼ ਖ਼ਰਾਬ ਵੀ ਹੋ ਸਕਦੀ ਹੈ। ਇਸ ਵਰਜਨ ਵਿੱਚ ਆਉਣ ਵਾਲੀਆਂ ਸਮੱਸਿਆਵਾਂ ਦੀ ਰਿਪੋਰਟ ਜ਼ਰੂਰ ਕਰੋ।

#### 1.8.0-alpha.13

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-alpha.10

* URLTest ਆਊਟਬਾਊਂਡ ਲਈ `idle_timeout` ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਜਦੋਂ URLTest ਇੱਕ ਖ਼ਾਸ ਸਮੇਂ ਤੱਕ ਵਿਹਲਾ ਰਹੇਗਾ ਤਾਂ ਦੇਰੀ ਮਾਪਣ ਵਾਲਾ ਨਿਯਤ ਟੈਸਟ ਰੋਕ ਦਿੱਤਾ ਜਾਵੇਗਾ।

#### 1.7.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-alpha.8

* JSON ਡੀਕੋਡ ਗੜਬੜ ਸੁਨੇਹੇ ਵਿੱਚ ਸੰਦਰਭ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਅੰਦਰੂਨੀ fake-ip ਪੁੱਛਗਿੱਛਾਂ ਰੱਦ ਕੀਤੀਆਂ ਗਈਆਂ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

JSON ਪਾਰਸ ਗੜਬੜਾਂ ਵਿੱਚ ਹੁਣ ਮੌਜੂਦਾ ਕੁੰਜੀ ਦਾ ਪਾਥ ਸ਼ਾਮਲ ਹੋਵੇਗਾ। ਇਹ ਸਿਰਫ਼ Go 1.21+ ਨਾਲ ਕੰਪਾਈਲ ਕਰਨ 'ਤੇ ਲਾਗੂ ਹੁੰਦਾ ਹੈ।

**2**:

ਸਾਰੀਆਂ ਅੰਦਰੂਨੀ DNS ਪੁੱਛਗਿੱਛਾਂ ਹੁਣ ਉਹ DNS ਨਿਯਮ ਛੱਡ ਦਿੰਦੀਆਂ ਹਨ ਜਿਨ੍ਹਾਂ ਵਿੱਚ `server` ਦੀ ਕਿਸਮ `fakeip` ਹੈ। ਡਿਫ਼ੌਲਟ DNS ਸਰਵਰ ਵੀ ਹੁਣ `fakeip` ਨਹੀਂ ਹੋ ਸਕਦਾ ਹੈ।

ਇਸ ਤਬਦੀਲੀ ਦਾ ਮਕਸਦ ਗ਼ਲਤ ਵਰਤੋਂ ਨੂੰ ਰੋਕਣਾ ਹੈ। ਆਮ ਤੌਰ 'ਤੇ ਤੁਹਾਨੂੰ ਕੁਝ ਕਰਨ ਦੀ ਲੋੜ ਨਹੀਂ ਹੈ।

#### 1.8.0-alpha.7

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.8.0-alpha.6

* ਨਿਯਮ-ਸੈੱਟ ਦਾ ਮੇਲ ਕਰਨ ਦਾ ਤਰਕ ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਹੁਣ `rule_set` ਨਿਯਮ ਆਈਟਮ ਦੇ ਸਾਰੇ ਨਿਯਮਾਂ ਉੱਤੇ ਲਾਜ਼ਮੀ ਤੌਰ 'ਤੇ AND ਲਾਗੂ ਨਹੀਂ ਹੁੰਦਾ। ਤਰਕ ਦੇ ਪੱਖੋਂ ਇਨ੍ਹਾਂ ਨਿਯਮਾਂ ਨੂੰ ਉਸ ਨਿਯਮ ਵਿੱਚ ਮਿਲਾਇਆ ਹੋਇਆ ਮੰਨ ਸਕਦੇ ਹੋ ਜੋ ਨਿਯਮ-ਸੈੱਟ ਵਰਤਦਾ ਹੈ।

#### 1.8.0-alpha.5

* ਨਿਯਮ-ਸੈੱਟਾਂ ਦੀ ਸਮਾਨਾਂਤਰ ਸ਼ੁਰੂਆਤ
* `source_ip_is_private` ਅਤੇ `ip_is_private` ਦੇ ਵੱਖਰੇ ਨਿਯਮ **1**

**1**:

GeoIP ਵਿੱਚ `private` ਨਾਂ ਦਾ ਕੋਈ ਦੇਸ਼ ਕਦੇ ਨਹੀਂ ਸੀ। ਅਸਲ ਵਿੱਚ ਇਹ V2Ray ਦੇ ਅੰਦਰ ਲਾਗੂ ਕੀਤਾ ਗਿਆ ਸੀ। GeoIP ਨੂੰ ਬੰਦ ਕਰਨ ਦਾ ਫ਼ੈਸਲਾ ਹੋਣ ਮਗਰੋਂ ਅਸੀਂ ਇਹ ਨਿਯਮ ਵੱਖਰਾ ਕਰ ਦਿੱਤਾ। [ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#geoip-ਨੂੰ-ਨਿਯਮ-ਸੈੱਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-geoip-to-rule-sets) ਦੇਖੋ।

#### 1.8.0-alpha.1

* ਕੈਸ਼ ਫ਼ਾਈਲ ਨੂੰ Clash API ਤੋਂ ਵੱਖਰੇ ਵਿਕਲਪਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕੀਤਾ ਗਿਆ **1**
* [ਨਿਯਮ-ਸੈੱਟ](/configuration/rule-set/) ਪੇਸ਼ ਕੀਤਾ ਗਿਆ **2**
* `sing-box geoip`, `sing-box geosite` ਅਤੇ `sing-box rule-set` ਕਮਾਂਡਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ **3**
* ਇੱਕ ਤਰਕਪੂਰਨ ਨਿਯਮ ਅੰਦਰ ਦੂਜਾ ਰੱਖਣ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ **4**

**1**:

[ਕੈਸ਼ ਫ਼ਾਈਲ](/configuration/experimental/cache-file/) ਅਤੇ [ਮਾਈਗ੍ਰੇਸ਼ਨ](/migration/#clash-api-ਤੋਂ-ਕੈਸ਼-ਫ਼ਾਈਲ-ਨੂੰ-ਸੁਤੰਤਰ-ਵਿਕਲਪਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-cache-file-from-clash-api-to-independent-options) ਦੇਖੋ।

**2**:

ਨਿਯਮ-ਸੈੱਟ ਨਿਯਮਾਂ ਦਾ ਇੱਕ ਸੁਤੰਤਰ ਸੰਗ੍ਰਹਿ ਹੈ ਜਿਸ ਨੂੰ ਪ੍ਰਦਰਸ਼ਨ ਬਿਹਤਰ ਬਣਾਉਣ ਲਈ ਬਾਈਨਰੀਆਂ ਵਿੱਚ ਕੰਪਾਈਲ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ। ਪੁਰਾਣੇ GeoIP ਅਤੇ Geosite ਸਰੋਤਾਂ ਦੇ ਮੁਕਾਬਲੇ ਇਸ ਵਿੱਚ ਵਧੇਰੇ ਕਿਸਮਾਂ ਦੇ ਨਿਯਮ ਸ਼ਾਮਲ ਹੋ ਸਕਦੇ ਹਨ। ਇਹ ਤੇਜ਼ੀ ਨਾਲ ਲੋਡ ਹੁੰਦਾ ਹੈ, ਘੱਟ ਮੈਮੋਰੀ ਵਰਤਦਾ ਹੈ ਅਤੇ ਆਪਣੇ ਆਪ ਅੱਪਡੇਟ ਹੋ ਸਕਦਾ ਹੈ।

[ਰੂਟ#rule_set](/configuration/route/#rule_set), [ਰੂਟ ਨਿਯਮ](/configuration/route/rule/), [DNS ਨਿਯਮ](/configuration/dns/rule/), [ਨਿਯਮ-ਸੈੱਟ](/configuration/rule-set/), [ਸੋਰਸ ਫ਼ਾਰਮੈਟ](/configuration/rule-set/source-format/) ਅਤੇ [ਹੈੱਡਲੈੱਸ ਨਿਯਮ](/configuration/rule-set/headless-rule/) ਦੇਖੋ।

GEO ਸਰੋਤਾਂ ਦੀ ਮਾਈਗ੍ਰੇਸ਼ਨ ਲਈ [GeoIP ਨੂੰ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#geoip-ਨੂੰ-ਨਿਯਮ-ਸੈੱਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-geoip-to-rule-sets) ਅਤੇ [Geosite ਨੂੰ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰੋ](/migration/#geosite-ਨੂੰ-ਨਿਯਮ-ਸੈੱਟਾਂ-ਵਿੱਚ-ਮਾਈਗ੍ਰੇਟ-ਕਰੋ-migrate-geosite-to-rule-sets) ਦੇਖੋ।

**3**:

ਨਵੀਆਂ ਕਮਾਂਡਾਂ GeoIP, Geosite ਅਤੇ ਨਿਯਮ-ਸੈੱਟ ਸਰੋਤਾਂ ਦਾ ਪ੍ਰਬੰਧ ਕਰਦੀਆਂ ਹਨ ਅਤੇ GEO ਸਰੋਤਾਂ ਨੂੰ ਨਿਯਮ-ਸੈੱਟਾਂ ਵਿੱਚ ਤਬਦੀਲ ਕਰਨ ਵਿੱਚ ਤੁਹਾਡੀ ਮਦਦ ਕਰਦੀਆਂ ਹਨ।

**4**:

ਰੂਟ ਨਿਯਮਾਂ, DNS ਨਿਯਮਾਂ ਅਤੇ ਨਵੇਂ ਹੈੱਡਲੈੱਸ ਨਿਯਮ ਦੇ ਤਰਕਪੂਰਨ ਨਿਯਮਾਂ ਅੰਦਰ ਹੁਣ ਹੋਰ ਤਰਕਪੂਰਨ ਨਿਯਮ ਰੱਖੇ ਜਾ ਸਕਦੇ ਹਨ।

### 1.7.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

1.6 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* TUN ਇਨਬਾਊਂਡ ਲਈ [ਰੂਟਾਂ ਨੂੰ ਬਾਹਰ ਰੱਖਣ ਦਾ ਸਮਰਥਨ](/configuration/inbound/tun/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* `udp_disable_domain_unmapping` [ਇਨਬਾਊਂਡ ਲਿਸਨ ਵਿਕਲਪ](/configuration/shared/listen/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* [HTTPUpgrade V2Ray ਟ੍ਰਾਂਸਪੋਰਟ](/configuration/shared/v2ray-transport/#httpupgrade) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਮਲਟੀਪਲੈਕਸ ਅਤੇ UoT ਸਰਵਰ ਨੂੰ ਇਨਬਾਊਂਡ ਵਿੱਚ ਤਬਦੀਲ ਕੀਤਾ ਗਿਆ **3**
* ਮਲਟੀਪਲੈਕਸ ਲਈ TCP Brutal ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* `wifi_ssid` ਅਤੇ `wifi_bssid` ਰੂਟ ਅਤੇ DNS ਨਿਯਮ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **5**
* quic-go ਨੂੰ v0.40.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ 20231113.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

**1**:

ਇਹ ਵਿਕਲਪ ਸਮਰੱਥ ਹੋਣ 'ਤੇ ਕਿਸੇ ਡੋਮੇਨ ਨੂੰ ਭੇਜੀਆਂ UDP ਪ੍ਰੌਕਸੀ ਬੇਨਤੀਆਂ ਦੇ ਜਵਾਬ ਵਿੱਚ ਮੈਪ ਕੀਤੇ ਡੋਮੇਨ ਦੀ ਥਾਂ ਮੂਲ ਪੈਕੇਟ ਦਾ ਪਤਾ ਭੇਜਿਆ ਜਾਵੇਗਾ।

ਇਹ ਵਿਕਲਪ Surge ਵਰਗੇ ਉਨ੍ਹਾਂ ਕਲਾਇੰਟਾਂ ਨਾਲ ਅਨੁਕੂਲਤਾ ਲਈ ਹੈ ਜੋ ਡੋਮੇਨ ਪਤਿਆਂ ਵਾਲੇ UDP ਪੈਕੇਟ ਪ੍ਰਾਪਤ ਕਰਨ ਦਾ ਸਮਰਥਨ ਨਹੀਂ ਕਰਦੇ।

**2**:

V2Ray 5.10.0 ਵਿੱਚ ਪੇਸ਼ ਕੀਤਾ ਗਿਆ।

ਨਵੇਂ HTTPUpgrade ਟ੍ਰਾਂਸਪੋਰਟ ਦਾ ਪ੍ਰਦਰਸ਼ਨ WebSocket ਤੋਂ ਬਿਹਤਰ ਹੈ ਅਤੇ ਇਹ CDN ਦੀ ਦੁਰਵਰਤੋਂ ਲਈ ਵਧੇਰੇ ਢੁੱਕਵਾਂ ਹੈ।

**3**:

1.7.0 ਤੋਂ ਮਲਟੀਪਲੈਕਸਿੰਗ ਸਮਰਥਨ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਸਮਰੱਥ ਨਹੀਂ ਰਹੇਗਾ। ਇਸ ਨੂੰ ਇਨਬਾਊਂਡ ਵਿਕਲਪਾਂ ਵਿੱਚ ਸਪਸ਼ਟ ਤੌਰ 'ਤੇ ਸਮਰੱਥ ਕਰਨਾ ਪਵੇਗਾ।

**4**

TCP ਵਿੱਚ Hysteria ਦਾ Brutal ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਐਲਗੋਰਿਦਮ। Linux ਸਰਵਰ 'ਤੇ ਇੱਕ ਕਰਨਲ ਮੋਡੀਊਲ ਇੰਸਟਾਲ ਕਰਨਾ ਪਵੇਗਾ। ਵੇਰਵਿਆਂ ਲਈ [TCP Brutal](/configuration/shared/tcp-brutal/) ਦੇਖੋ।

**5**:

Android ਅਤੇ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ ਦੇ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਹੀ ਸਮਰਥਿਤ।

#### 1.7.0-rc.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.7

* macOS: ਸਟੈਂਡਅਲੋਨ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਵਿੱਚ SystemExtension ਅਣਇੰਸਟਾਲ ਕਰਨ ਲਈ ਬਟਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* TUIC/Hysteria2 ਇਨਬਾਊਂਡਾਂ ਵਿੱਚ ਗੁੰਮ UDP ਵਰਤੋਂਕਾਰ ਸੰਦਰਭ ਬਹਾਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-rc.2

* TUIC/Hysteria2 ਇਨਬਾਊਂਡਾਂ ਵਿੱਚ ਗੁੰਮ UDP ਵਰਤੋਂਕਾਰ ਸੰਦਰਭ ਬਹਾਲ ਕੀਤਾ ਗਿਆ
* macOS: ਸਟੈਂਡਅਲੋਨ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ ਵਿੱਚ SystemExtension ਅਣਇੰਸਟਾਲ ਕਰਨ ਲਈ ਬਟਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

#### 1.6.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-rc.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-beta.5

* gVisor ਨੂੰ 20231113.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-beta.4

* `wifi_ssid` ਅਤੇ `wifi_bssid` ਰੂਟ ਅਤੇ DNS ਨਿਯਮ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Android ਅਤੇ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ ਦੇ ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਹੀ ਸਮਰਥਿਤ।

#### 1.7.0-beta.3

* ਸਿਫ਼ਰ TTL ਗ਼ਲਤੀ ਨਾਲ ਰੀਸੈੱਟ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.5

* TUIC ਇਨਬਾਊਂਡ ਦੀ ਪ੍ਰਮਾਣਿਕਤਾ ਅਸਫਲ ਹੋਣ 'ਤੇ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-beta.2

* TUIC ਇਨਬਾਊਂਡ ਦੀ ਪ੍ਰਮਾਣਿਕਤਾ ਅਸਫਲ ਹੋਣ 'ਤੇ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* quic-go ਨੂੰ v0.40.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-beta.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.3

* iOS/Android: ਪ੍ਰੋਫ਼ਾਈਲ ਦੇ ਆਟੋਮੈਟਿਕ ਅੱਪਡੇਟ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-alpha.11

* iOS/Android: ਪ੍ਰੋਫ਼ਾਈਲ ਦੇ ਆਟੋਮੈਟਿਕ ਅੱਪਡੇਟ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-alpha.10

* TLS ਨਾਲ tcp-brutal ਦੇ ਕੰਮ ਨਾ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਕੁਝ ਹਾਲਾਤਾਂ ਵਿੱਚ Android ਕਲਾਇੰਟ ਦੇ ਬੰਦ ਨਾ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.1

* ਸਾਡਾ [Android ਕਲਾਇੰਟ](/clients/android/) ਹੁਣ Google Play Store 'ਤੇ ਉਪਲਬਧ ਹੈ ▶️
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-alpha.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.7.0-alpha.4

* ਮਲਟੀਪਲੈਕਸ ਅਤੇ UoT ਸਰਵਰ ਨੂੰ ਇਨਬਾਊਂਡ ਵਿੱਚ ਤਬਦੀਲ ਕੀਤਾ ਗਿਆ **1**
* ਮਲਟੀਪਲੈਕਸ ਲਈ TCP Brutal ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**

**1**:

1.7.0 ਤੋਂ ਮਲਟੀਪਲੈਕਸਿੰਗ ਸਮਰਥਨ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਸਮਰੱਥ ਨਹੀਂ ਰਹੇਗਾ। ਇਸ ਨੂੰ ਇਨਬਾਊਂਡ ਵਿਕਲਪਾਂ ਵਿੱਚ ਸਪਸ਼ਟ ਤੌਰ 'ਤੇ ਸਮਰੱਥ ਕਰਨਾ ਪਵੇਗਾ।

**2**

TCP ਵਿੱਚ Hysteria ਦਾ Brutal ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਐਲਗੋਰਿਦਮ। Linux ਸਰਵਰ 'ਤੇ ਇੱਕ ਕਰਨਲ ਮੋਡੀਊਲ ਇੰਸਟਾਲ ਕਰਨਾ ਪਵੇਗਾ। ਵੇਰਵਿਆਂ ਲਈ [TCP Brutal](/configuration/shared/tcp-brutal/) ਦੇਖੋ।

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ਟ੍ਰਾਂਸਪੋਰਟ](/configuration/shared/v2ray-transport/#httpupgrade) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

V2Ray 5.10.0 ਵਿੱਚ ਪੇਸ਼ ਕੀਤਾ ਗਿਆ।

ਨਵੇਂ HTTPUpgrade ਟ੍ਰਾਂਸਪੋਰਟ ਦਾ ਪ੍ਰਦਰਸ਼ਨ WebSocket ਤੋਂ ਬਿਹਤਰ ਹੈ ਅਤੇ ਇਹ CDN ਦੀ ਦੁਰਵਰਤੋਂ ਲਈ ਵਧੇਰੇ ਢੁੱਕਵਾਂ ਹੈ।

### 1.6.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

1.5 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* ਸਾਡਾ [Apple tvOS ਕਲਾਇੰਟ](/clients/apple/) ਹੁਣ App Store 'ਤੇ ਉਪਲਬਧ ਹੈ 🍎
* TUIC ਅਤੇ Hysteria2 ਲਈ BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* Hysteria2 ਲਈ brutal ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* Hysteria2 ਲਈ `brutal_debug` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਪੁਰਾਣਾ Hysteria ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **2**
* ਸਵੈ-ਦਸਤਖ਼ਤ ਕੀਤੇ TLS ਸਰਟੀਫ਼ਿਕੇਟ ਲਈ ਕੁੰਜੀਆਂ ਦੀ ਜੋੜੀ ਬਣਾਉਣ ਦੀ ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਸਮਝੌਤੇ ਅਨੁਸਾਰ [ਪੁਰਾਣੀਆਂ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ](/deprecated/) ਹਟਾਈਆਂ ਗਈਆਂ

**1**:

Golang ਵਿੱਚ BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਦੇ ਕਿਸੇ ਵੀ ਮੌਜੂਦਾ ਲਾਗੂਕਰਨ ਦੀ ਸਮੀਖਿਆ ਜਾਂ ਯੂਨਿਟ ਟੈਸਟਿੰਗ ਨਹੀਂ ਹੋਈ। ਇਸ ਅੱਪਡੇਟ ਦਾ ਮਕਸਦ ਪੁਰਾਣੇ ਲਾਗੂਕਰਨ ਵਿੱਚ ਇੱਕੋ ਵਾਰ ਕਈ ਪੈਕੇਟ ਭੇਜਣ ਦੀਆਂ ਖ਼ਾਮੀਆਂ ਦੂਰ ਕਰਨਾ ਹੈ। ਇਸ ਨਾਲ ਨਵੀਆਂ ਸਮੱਸਿਆਵਾਂ ਵੀ ਆ ਸਕਦੀਆਂ ਹਨ।

**2**

ਮੂਲ ਲੇਖਕ ਨਾਲ ਚਰਚਾ ਤੋਂ ਬਾਅਦ ਪੁਰਾਣੇ ਪ੍ਰੋਟੋਕੋਲ (Hysteria 1) ਦੇ brutal CC ਅਤੇ QUIC ਪ੍ਰੋਟੋਕੋਲ ਦੇ ਪੈਰਾਮੀਟਰ Hysteria 2 ਮੁਤਾਬਕ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ

#### 1.7.0-alpha.2

* 1.7.0-alpha.1 ਵਿੱਚ ਆਏ ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ

#### 1.7.0-alpha.1

* TUN ਇਨਬਾਊਂਡ ਲਈ [ਰੂਟਾਂ ਨੂੰ ਬਾਹਰ ਰੱਖਣ ਦਾ ਸਮਰਥਨ](/configuration/inbound/tun/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* `udp_disable_domain_unmapping` [ਇਨਬਾਊਂਡ ਲਿਸਨ ਵਿਕਲਪ](/configuration/shared/listen/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਇਹ ਵਿਕਲਪ ਸਮਰੱਥ ਹੋਣ 'ਤੇ ਕਿਸੇ ਡੋਮੇਨ ਨੂੰ ਭੇਜੀਆਂ UDP ਪ੍ਰੌਕਸੀ ਬੇਨਤੀਆਂ ਦੇ ਜਵਾਬ ਵਿੱਚ ਮੈਪ ਕੀਤੇ ਡੋਮੇਨ ਦੀ ਥਾਂ ਮੂਲ ਪੈਕੇਟ ਦਾ ਪਤਾ ਭੇਜਿਆ ਜਾਵੇਗਾ।

ਇਹ ਵਿਕਲਪ Surge ਵਰਗੇ ਉਨ੍ਹਾਂ ਕਲਾਇੰਟਾਂ ਨਾਲ ਅਨੁਕੂਲਤਾ ਲਈ ਹੈ ਜੋ ਡੋਮੇਨ ਪਤਿਆਂ ਵਾਲੇ UDP ਪੈਕੇਟ ਪ੍ਰਾਪਤ ਕਰਨ ਦਾ ਸਮਰਥਨ ਨਹੀਂ ਕਰਦੇ।

#### 1.5.5

* Linux ਲਈ IPv6 `auto_route` ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* ਪੁਰਾਣੇ Windows ਅਤੇ macOS ਸਿਸਟਮਾਂ ਲਈ ਲੈਗੇਸੀ ਬਿਲਡ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`auto_route` ਸਮਰੱਥ ਅਤੇ `strict_route` ਅਸਮਰੱਥ ਹੋਣ 'ਤੇ ਹੁਣ ਬਾਹਰੀ IPv6 ਪਤਿਆਂ ਤੋਂ ਡਿਵਾਈਸ ਤੱਕ ਪਹੁੰਚਿਆ ਜਾ ਸਕਦਾ ਹੈ।

**2**:

Go 1.20 ਨਾਲ ਬਣਾਇਆ ਗਿਆ। ਇਹ Windows 7, 8, Server 2008, Server 2012 ਅਤੇ macOS 10.13 High Sierra, 10.14 Mojave 'ਤੇ ਚੱਲਣ ਵਾਲਾ Go ਦਾ ਆਖ਼ਰੀ ਵਰਜਨ ਹੈ।

#### 1.6.0-rc.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-rc.1

* ਪੁਰਾਣੇ Windows ਅਤੇ macOS ਸਿਸਟਮਾਂ ਲਈ ਲੈਗੇਸੀ ਬਿਲਡ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Go 1.20 ਨਾਲ ਬਣਾਇਆ ਗਿਆ। ਇਹ Windows 7, 8, Server 2008, Server 2012 ਅਤੇ macOS 10.13 High Sierra, 10.14 Mojave 'ਤੇ ਚੱਲਣ ਵਾਲਾ Go ਦਾ ਆਖ਼ਰੀ ਵਰਜਨ ਹੈ।

#### 1.6.0-beta.4

* Linux ਲਈ IPv6 `auto_route` ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

`auto_route` ਸਮਰੱਥ ਅਤੇ `strict_route` ਅਸਮਰੱਥ ਹੋਣ 'ਤੇ ਹੁਣ ਬਾਹਰੀ IPv6 ਪਤਿਆਂ ਤੋਂ ਡਿਵਾਈਸ ਤੱਕ ਪਹੁੰਚਿਆ ਜਾ ਸਕਦਾ ਹੈ।

#### 1.5.4

* arm32 ਡਿਵਾਈਸਾਂ 'ਤੇ Clash ਕੈਸ਼ ਦੇ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-beta.3

* ਪੁਰਾਣਾ Hysteria ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**

ਮੂਲ ਲੇਖਕ ਨਾਲ ਚਰਚਾ ਤੋਂ ਬਾਅਦ ਪੁਰਾਣੇ ਪ੍ਰੋਟੋਕੋਲ (Hysteria 1) ਦੇ brutal CC ਅਤੇ QUIC ਪ੍ਰੋਟੋਕੋਲ ਦੇ ਪੈਰਾਮੀਟਰ Hysteria 2 ਮੁਤਾਬਕ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ

#### 1.6.0-beta.2

* ਸਵੈ-ਦਸਤਖ਼ਤ ਕੀਤੇ TLS ਸਰਟੀਫ਼ਿਕੇਟ ਲਈ ਕੁੰਜੀਆਂ ਦੀ ਜੋੜੀ ਬਣਾਉਣ ਦੀ ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* Hysteria2 ਲਈ brutal ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* arm32 ਡਿਵਾਈਸਾਂ 'ਤੇ Clash ਕੈਸ਼ ਦੇ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* golang.org/x/net ਨੂੰ v0.17.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-beta.3

* ਪੁਰਾਣਾ Hysteria ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**

ਮੂਲ ਲੇਖਕ ਨਾਲ ਚਰਚਾ ਤੋਂ ਬਾਅਦ ਪੁਰਾਣੇ ਪ੍ਰੋਟੋਕੋਲ (Hysteria 1) ਦੇ brutal CC ਅਤੇ QUIC ਪ੍ਰੋਟੋਕੋਲ ਦੇ ਪੈਰਾਮੀਟਰ Hysteria 2 ਮੁਤਾਬਕ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ

#### 1.6.0-beta.2

* ਸਵੈ-ਦਸਤਖ਼ਤ ਕੀਤੇ TLS ਸਰਟੀਫ਼ਿਕੇਟ ਲਈ ਕੁੰਜੀਆਂ ਦੀ ਜੋੜੀ ਬਣਾਉਣ ਦੀ ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* Hysteria2 ਲਈ brutal ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* arm32 ਡਿਵਾਈਸਾਂ 'ਤੇ Clash ਕੈਸ਼ ਦੇ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* golang.org/x/net ਨੂੰ v0.17.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.5.3

* Android 14 ਨਾਲ ਅਨੁਕੂਲਤਾ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-beta.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-alpha.5

* Android 14 ਨਾਲ ਅਨੁਕੂਲਤਾ ਠੀਕ ਕੀਤੀ ਗਈ
* TUIC ਅਤੇ Hysteria2 ਲਈ BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Golang ਵਿੱਚ BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਦੇ ਕਿਸੇ ਵੀ ਮੌਜੂਦਾ ਲਾਗੂਕਰਨ ਦੀ ਸਮੀਖਿਆ ਜਾਂ ਯੂਨਿਟ ਟੈਸਟਿੰਗ ਨਹੀਂ ਹੋਈ। ਇਸ ਅੱਪਡੇਟ ਦਾ ਮਕਸਦ 1.6.0-alpha.1 ਵਿੱਚ ਪੇਸ਼ ਕੀਤੇ ਨਵੇਂ ਲਾਗੂਕਰਨ ਦੀ ਮੈਮੋਰੀ ਲੀਕ ਠੀਕ ਕਰਨਾ ਹੈ। ਇਸ ਨਾਲ ਨਵੀਆਂ ਸਮੱਸਿਆਵਾਂ ਵੀ ਆ ਸਕਦੀਆਂ ਹਨ।

#### 1.6.0-alpha.4

* Hysteria2 ਲਈ `brutal_debug` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.5.2

* ਸਾਡਾ [Apple tvOS ਕਲਾਇੰਟ](/clients/apple/) ਹੁਣ App Store 'ਤੇ ਉਪਲਬਧ ਹੈ 🍎
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-alpha.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-alpha.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.5.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.6.0-alpha.1

* TUIC ਅਤੇ Hysteria2 ਲਈ BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ **1**
* quic-go ਨੂੰ v0.39.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ 20230814.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* ਸਮਝੌਤੇ ਅਨੁਸਾਰ [ਪੁਰਾਣੀਆਂ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ](/deprecated/) ਹਟਾਈਆਂ ਗਈਆਂ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

Golang ਵਿੱਚ BBR ਕੰਜੈਸ਼ਨ ਕੰਟਰੋਲ ਦੇ ਕਿਸੇ ਵੀ ਮੌਜੂਦਾ ਲਾਗੂਕਰਨ ਦੀ ਸਮੀਖਿਆ ਜਾਂ ਯੂਨਿਟ ਟੈਸਟਿੰਗ ਨਹੀਂ ਹੋਈ। ਇਸ ਅੱਪਡੇਟ ਦਾ ਮਕਸਦ ਪੁਰਾਣੇ ਲਾਗੂਕਰਨ ਵਿੱਚ ਇੱਕੋ ਵਾਰ ਕਈ ਪੈਕੇਟ ਭੇਜਣ ਦੀਆਂ ਖ਼ਾਮੀਆਂ ਦੂਰ ਕਰਨਾ ਹੈ। ਇਸ ਨਾਲ ਨਵੀਆਂ ਸਮੱਸਿਆਵਾਂ ਵੀ ਆ ਸਕਦੀਆਂ ਹਨ।

### 1.5.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

1.4 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* TLS [ECH ਸਰਵਰ](/configuration/shared/tls/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* TLS ECH ਕਲਾਇੰਟ ਸੰਰਚਨਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* TLS ECH ਕੁੰਜੀਆਂ ਦੀ ਜੋੜੀ ਬਣਾਉਣ ਵਾਲਾ ਜਨਰੇਟਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* QUIC ਆਧਾਰਿਤ ਪ੍ਰੋਟੋਕੋਲਾਂ ਲਈ TLS ECH ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* HTTP ਇਨਬਾਊਂਡ ਦੇ `set_system_proxy` ਵਿਕਲਪ ਲਈ KDE ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Hysteria2 ਪ੍ਰੋਟੋਕੋਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* `Selector` ਅਤੇ `URLTest` ਆਊਟਬਾਊਂਡਾਂ ਲਈ `interrupt_exist_connections` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* ACME TLS ਸਰਟੀਫ਼ਿਕੇਟ ਜਾਰੀਕਰਤਾ ਲਈ DNS01 ਚੈਲੇਂਜ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **5**
* `merge` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **6**
* [ਪੁਰਾਣੀਆਂ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ](/deprecated/) ਨੂੰ ਬੰਦ ਕਰਨ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕੀਤਾ ਗਿਆ

**1**:

ਕਮਾਂਡ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC` ਅਤੇ `V2ray QUIC transport` ਸਮੇਤ ਸਾਰੇ ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ ਸਮਰਥਿਤ ਹਨ।

**3**:

[Hysteria2 ਇਨਬਾਊਂਡ](/configuration/inbound/hysteria2/) ਅਤੇ [Hysteria2 ਆਊਟਬਾਊਂਡ](/configuration/outbound/hysteria2/) ਦੇਖੋ

ਪ੍ਰੋਟੋਕੋਲ ਦੇ ਵੇਰਵੇ ਲਈ [https://v2.hysteria.network](https://v2.hysteria.network) ਦੇਖੋ

**4**:

ਚੁਣਿਆ ਆਊਟਬਾਊਂਡ ਬਦਲਣ 'ਤੇ ਮੌਜੂਦਾ ਕਨੈਕਸ਼ਨ ਤੋੜੋ।

ਇਸ ਸੈਟਿੰਗ ਦਾ ਅਸਰ ਸਿਰਫ਼ ਇਨਬਾਊਂਡ ਕਨੈਕਸ਼ਨਾਂ 'ਤੇ ਪੈਂਦਾ ਹੈ। ਅੰਦਰੂਨੀ ਕਨੈਕਸ਼ਨ ਹਮੇਸ਼ਾ ਤੋੜੇ ਜਾਣਗੇ।

**5**:

ਸਿਰਫ਼ `Alibaba Cloud DNS` ਅਤੇ `Cloudflare` ਸਮਰਥਿਤ ਹਨ। [ACME ਫ਼ੀਲਡ](/configuration/shared/tls#acme-ਫ਼ੀਲਡ-acme-fields) ਅਤੇ [DNS01 ਚੈਲੇਂਜ ਫ਼ੀਲਡ](/configuration/shared/dns01_challenge/) ਦੇਖੋ।

**6**:

ਇਹ ਕਮਾਂਡ ਸੰਰਚਨਾ ਫ਼ਾਈਲ ਵਿੱਚ ਦਿੱਤੇ ਪਾਥਾਂ 'ਤੇ ਮੌਜੂਦ ਸਰੋਤਾਂ ਨੂੰ ਵੀ ਪਾਰਸ ਕਰਦੀ ਹੈ ਅਤੇ ਉਨ੍ਹਾਂ ਦੀ ਥਾਂ ਸਮੱਗਰੀ ਸਿੱਧੀ ਸੰਰਚਨਾ ਵਿੱਚ ਜੋੜਦੀ ਹੈ, ਜਿਵੇਂ TLS ਸਰਟੀਫ਼ਿਕੇਟ ਜਾਂ SSH ਦੀਆਂ ਨਿੱਜੀ ਕੁੰਜੀਆਂ।

#### 1.5.0-rc.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.4.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.5.0-rc.5

* SOCKS5 ਇਨਬਾਊਂਡ ਵਿੱਚ ਗ਼ਲਤ ਪ੍ਰਮਾਣਿਕਤਾ ਕਾਰਨ ਪੈਦਾ ਹੋਈ ਸੁਰੱਖਿਆ ਖ਼ਾਮੀ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**ਸੁਰੱਖਿਆ ਸਲਾਹ**

ਇਹ ਅੱਪਡੇਟ sing-box ਦੇ SOCKS ਇਨਬਾਊਂਡ ਵਿੱਚ ਗ਼ਲਤ ਪ੍ਰਮਾਣਿਕਤਾ ਕਾਰਨ ਪੈਦਾ ਹੋਈ ਸੁਰੱਖਿਆ ਖ਼ਾਮੀ ਨੂੰ ਠੀਕ ਕਰਦਾ ਹੈ। ਇਸ ਖ਼ਾਮੀ ਕਾਰਨ ਹਮਲਾਵਰ ਖ਼ਾਸ ਬੇਨਤੀਆਂ ਬਣਾ ਕੇ ਵਰਤੋਂਕਾਰ ਪ੍ਰਮਾਣਿਕਤਾ ਨੂੰ ਬਾਈਪਾਸ ਕਰ ਸਕਦਾ ਹੈ। ਜਿਨ੍ਹਾਂ ਵਰਤੋਂਕਾਰਾਂ ਨੇ ਅਸੁਰੱਖਿਅਤ ਮਾਹੌਲ ਵਿੱਚ ਵਰਤੋਂਕਾਰ ਪ੍ਰਮਾਣਿਕਤਾ ਵਾਲੇ SOCKS ਸਰਵਰ ਬਾਹਰੀ ਪਹੁੰਚ ਲਈ ਖੋਲ੍ਹੇ ਹਨ, ਉਨ੍ਹਾਂ ਸਾਰਿਆਂ ਨੂੰ ਤੁਰੰਤ ਅੱਪਡੇਟ ਕਰਨ ਦੀ ਸਿਫ਼ਾਰਸ਼ ਕੀਤੀ ਜਾਂਦੀ ਹੈ।

#### 1.4.5

* SOCKS5 ਇਨਬਾਊਂਡ ਵਿੱਚ ਗ਼ਲਤ ਪ੍ਰਮਾਣਿਕਤਾ ਕਾਰਨ ਪੈਦਾ ਹੋਈ ਸੁਰੱਖਿਆ ਖ਼ਾਮੀ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**ਸੁਰੱਖਿਆ ਸਲਾਹ**

ਇਹ ਅੱਪਡੇਟ sing-box ਦੇ SOCKS ਇਨਬਾਊਂਡ ਵਿੱਚ ਗ਼ਲਤ ਪ੍ਰਮਾਣਿਕਤਾ ਕਾਰਨ ਪੈਦਾ ਹੋਈ ਸੁਰੱਖਿਆ ਖ਼ਾਮੀ ਨੂੰ ਠੀਕ ਕਰਦਾ ਹੈ। ਇਸ ਖ਼ਾਮੀ ਕਾਰਨ ਹਮਲਾਵਰ ਖ਼ਾਸ ਬੇਨਤੀਆਂ ਬਣਾ ਕੇ ਵਰਤੋਂਕਾਰ ਪ੍ਰਮਾਣਿਕਤਾ ਨੂੰ ਬਾਈਪਾਸ ਕਰ ਸਕਦਾ ਹੈ। ਜਿਨ੍ਹਾਂ ਵਰਤੋਂਕਾਰਾਂ ਨੇ ਅਸੁਰੱਖਿਅਤ ਮਾਹੌਲ ਵਿੱਚ ਵਰਤੋਂਕਾਰ ਪ੍ਰਮਾਣਿਕਤਾ ਵਾਲੇ SOCKS ਸਰਵਰ ਬਾਹਰੀ ਪਹੁੰਚ ਲਈ ਖੋਲ੍ਹੇ ਹਨ, ਉਨ੍ਹਾਂ ਸਾਰਿਆਂ ਨੂੰ ਤੁਰੰਤ ਅੱਪਡੇਟ ਕਰਨ ਦੀ ਸਿਫ਼ਾਰਸ਼ ਕੀਤੀ ਜਾਂਦੀ ਹੈ।

#### 1.5.0-rc.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.5.0-beta.12

* `merge` ਕਮਾਂਡ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਇਹ ਕਮਾਂਡ ਸੰਰਚਨਾ ਫ਼ਾਈਲ ਵਿੱਚ ਦਿੱਤੇ ਪਾਥਾਂ 'ਤੇ ਮੌਜੂਦ ਸਰੋਤਾਂ ਨੂੰ ਵੀ ਪਾਰਸ ਕਰਦੀ ਹੈ ਅਤੇ ਉਨ੍ਹਾਂ ਦੀ ਥਾਂ ਸਮੱਗਰੀ ਸਿੱਧੀ ਸੰਰਚਨਾ ਵਿੱਚ ਜੋੜਦੀ ਹੈ, ਜਿਵੇਂ TLS ਸਰਟੀਫ਼ਿਕੇਟ ਜਾਂ SSH ਦੀਆਂ ਨਿੱਜੀ ਕੁੰਜੀਆਂ।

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

* ACME TLS ਸਰਟੀਫ਼ਿਕੇਟ ਜਾਰੀਕਰਤਾ ਲਈ DNS01 ਚੈਲੇਂਜ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਸਿਰਫ਼ `Alibaba Cloud DNS` ਅਤੇ `Cloudflare` ਸਮਰਥਿਤ ਹਨ। [ACME ਫ਼ੀਲਡ](/configuration/shared/tls#acme-ਫ਼ੀਲਡ-acme-fields) ਅਤੇ [DNS01 ਚੈਲੇਂਜ ਫ਼ੀਲਡ](/configuration/shared/dns01_challenge/) ਦੇਖੋ।

#### 1.5.0-beta.10

* `Selector` ਅਤੇ `URLTest` ਆਊਟਬਾਊਂਡਾਂ ਲਈ `interrupt_exist_connections` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਚੁਣਿਆ ਆਊਟਬਾਊਂਡ ਬਦਲਣ 'ਤੇ ਮੌਜੂਦਾ ਕਨੈਕਸ਼ਨ ਤੋੜੋ।

ਇਸ ਸੈਟਿੰਗ ਦਾ ਅਸਰ ਸਿਰਫ਼ ਇਨਬਾਊਂਡ ਕਨੈਕਸ਼ਨਾਂ 'ਤੇ ਪੈਂਦਾ ਹੈ। ਅੰਦਰੂਨੀ ਕਨੈਕਸ਼ਨ ਹਮੇਸ਼ਾ ਤੋੜੇ ਜਾਣਗੇ।

#### 1.4.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.5.0-beta.8

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.4.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.5.0-beta.6

* ਅਧਿਕਾਰਤ Hysteria2 ਸਰਵਰ ਅਤੇ ਕਲਾਇੰਟ ਨਾਲ ਅਨੁਕੂਲਤਾ ਦੀਆਂ ਸਮੱਸਿਆਵਾਂ ਠੀਕ ਕੀਤੀਆਂ ਗਈਆਂ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ
* [ਪੁਰਾਣੀਆਂ ਵਿਸ਼ੇਸ਼ਤਾਵਾਂ](/deprecated/) ਨੂੰ ਬੰਦ ਕਰਨ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕੀਤਾ ਗਿਆ

#### 1.5.0-beta.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ
* Hysteria2 ਦੇ ਦਸਤਾਵੇਜ਼ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ **1**

**1**:

`fastOpen=false` ਜਾਂ UDP MTU >= 1200 ਵਰਤਣ 'ਤੇ ਅਧਿਕਾਰਤ Hysteria2 ਸਰਵਰ ਅਤੇ ਕਲਾਇੰਟ ਨਾਲ ਅਨੁਕੂਲਤਾ ਦੀਆਂ ਸਮੱਸਿਆਵਾਂ ਬਾਰੇ ਨੋਟ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ।

#### 1.5.0-beta.2

* hysteria2 ਪ੍ਰੋਟੋਕੋਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

[Hysteria2 ਇਨਬਾਊਂਡ](/configuration/inbound/hysteria2/) ਅਤੇ [Hysteria2 ਆਊਟਬਾਊਂਡ](/configuration/outbound/hysteria2/) ਦੇਖੋ

ਪ੍ਰੋਟੋਕੋਲ ਦੇ ਵੇਰਵੇ ਲਈ [https://v2.hysteria.network](https://v2.hysteria.network) ਦੇਖੋ

#### 1.5.0-beta.1

* TLS [ECH ਸਰਵਰ](/configuration/shared/tls/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* TLS ECH ਕਲਾਇੰਟ ਸੰਰਚਨਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* TLS ECH ਕੁੰਜੀਆਂ ਦੀ ਜੋੜੀ ਬਣਾਉਣ ਵਾਲਾ ਜਨਰੇਟਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* QUIC ਆਧਾਰਿਤ ਪ੍ਰੋਟੋਕੋਲਾਂ ਲਈ TLS ECH ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* HTTP ਇਨਬਾਊਂਡ ਦੇ `set_system_proxy` ਵਿਕਲਪ ਲਈ KDE ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

**1**:

ਕਮਾਂਡ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria`, `TUIC` ਅਤੇ `V2ray QUIC transport` ਸਮੇਤ ਸਾਰੇ ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ ਸਮਰਥਿਤ ਹਨ।

#### 1.4.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.4.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

1.3 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* TUIC ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* TUIC ਕਲਾਇੰਟ ਲਈ `udp_over_stream` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* MultiPath TCP ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* tun ਇਨਬਾਊਂਡ ਲਈ `include_interface` ਅਤੇ `exclude_interface` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* ਨੈੱਟਵਰਕ ਨਾ ਹੋਣ ਜਾਂ ਡਿਵਾਈਸ ਵਿਹਲਾ ਹੋਣ 'ਤੇ ਵਾਰ-ਵਾਰ ਚੱਲਣ ਵਾਲੇ ਕੰਮ ਰੋਕੇ ਜਾਂਦੇ ਹਨ
* Android ਅਤੇ Apple ਪਲੇਟਫ਼ਾਰਮਾਂ ਦੇ ਕਲਾਇੰਟਾਂ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ

*1*:

[TUIC ਇਨਬਾਊਂਡ](/configuration/inbound/tuic/) ਅਤੇ [TUIC ਆਊਟਬਾਊਂਡ](/configuration/outbound/tuic/) ਦੇਖੋ

**2**:

ਇਹ [UDP over TCP ਪ੍ਰੋਟੋਕੋਲ](/configuration/shared/udp-over-tcp/) ਦਾ TUIC ਲਈ ਤਿਆਰ ਕੀਤਾ ਵਰਜਨ ਹੈ। ਇਹ QUIC ਸਟ੍ਰੀਮ ਆਧਾਰਿਤ UDP ਰਿਲੇਅ ਮੋਡ ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ ਜੋ TUIC ਵਿੱਚ ਨਹੀਂ ਮਿਲਦਾ। ਇਹ ਇੱਕ ਵਾਧੂ ਪ੍ਰੋਟੋਕੋਲ ਹੈ, ਇਸ ਲਈ ਤੁਹਾਨੂੰ ਸਰਵਰ ਵਜੋਂ sing-box ਜਾਂ ਇਸ ਪ੍ਰੋਟੋਕੋਲ ਨਾਲ ਅਨੁਕੂਲ ਕੋਈ ਹੋਰ ਪ੍ਰੋਗਰਾਮ ਵਰਤਣਾ ਪਵੇਗਾ।

ਜਿੱਥੇ UDP ਪ੍ਰੌਕਸੀ ਸਹੀ ਢੰਗ ਨਾਲ ਕੰਮ ਕਰਦੀ ਹੈ ਉੱਥੇ ਇਸ ਮੋਡ ਦਾ ਕੋਈ ਲਾਭ ਨਹੀਂ ਹੈ। ਇਸ ਨੂੰ ਸਿਰਫ਼ ਸਟ੍ਰੀਮਿੰਗ UDP ਟ੍ਰੈਫ਼ਿਕ (ਮੁੱਖ ਤੌਰ 'ਤੇ QUIC ਸਟ੍ਰੀਮਾਂ) ਰਿਲੇਅ ਕਰਨ ਲਈ ਵਰਤਣਾ ਚਾਹੀਦਾ ਹੈ।

*3*:

sing-box ਨੂੰ Go 1.21 ਨਾਲ ਕੰਪਾਈਲ ਕਰਨਾ ਲਾਜ਼ਮੀ ਹੈ।

#### 1.4.0-rc.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.4.0-rc.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.4.0-rc.1

* TUIC UDP ਠੀਕ ਕੀਤਾ ਗਿਆ

#### 1.4.0-beta.6

* TUIC ਕਲਾਇੰਟ ਲਈ `udp_over_stream` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* tun ਇਨਬਾਊਂਡ ਲਈ `include_interface` ਅਤੇ `exclude_interface` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਇਹ [UDP over TCP ਪ੍ਰੋਟੋਕੋਲ](/configuration/shared/udp-over-tcp/) ਦਾ TUIC ਲਈ ਤਿਆਰ ਕੀਤਾ ਵਰਜਨ ਹੈ। ਇਹ QUIC ਸਟ੍ਰੀਮ ਆਧਾਰਿਤ UDP ਰਿਲੇਅ ਮੋਡ ਪ੍ਰਦਾਨ ਕਰਦਾ ਹੈ ਜੋ TUIC ਵਿੱਚ ਨਹੀਂ ਮਿਲਦਾ। ਇਹ ਇੱਕ ਵਾਧੂ ਪ੍ਰੋਟੋਕੋਲ ਹੈ, ਇਸ ਲਈ ਤੁਹਾਨੂੰ ਸਰਵਰ ਵਜੋਂ sing-box ਜਾਂ ਇਸ ਪ੍ਰੋਟੋਕੋਲ ਨਾਲ ਅਨੁਕੂਲ ਕੋਈ ਹੋਰ ਪ੍ਰੋਗਰਾਮ ਵਰਤਣਾ ਪਵੇਗਾ।

ਜਿੱਥੇ UDP ਪ੍ਰੌਕਸੀ ਸਹੀ ਢੰਗ ਨਾਲ ਕੰਮ ਕਰਦੀ ਹੈ ਉੱਥੇ ਇਸ ਮੋਡ ਦਾ ਕੋਈ ਲਾਭ ਨਹੀਂ ਹੈ। ਇਸ ਨੂੰ ਸਿਰਫ਼ ਸਟ੍ਰੀਮਿੰਗ UDP ਟ੍ਰੈਫ਼ਿਕ (ਮੁੱਖ ਤੌਰ 'ਤੇ QUIC ਸਟ੍ਰੀਮਾਂ) ਰਿਲੇਅ ਕਰਨ ਲਈ ਵਰਤਣਾ ਚਾਹੀਦਾ ਹੈ।

#### 1.4.0-beta.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.4.0-beta.4

* ਗ੍ਰਾਫ਼ਿਕਲ ਕਲਾਇੰਟ: ਗਰੁੱਪ ਦੇ ਖੁੱਲ੍ਹੇ ਜਾਂ ਸੁੰਗੜੇ ਹੋਣ ਦੀ ਸਥਿਤੀ ਸੰਭਾਲੀ ਜਾਂਦੀ ਹੈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.4.0-beta.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.4.0-beta.2

* MultiPath TCP ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਅੱਪਸਟ੍ਰੀਮ ਤਬਦੀਲੀਆਂ ਕਾਰਨ Go 1.18 ਅਤੇ 1.19 ਲਈ QUIC ਸਮਰਥਨ ਹਟਾਇਆ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

*1*:

sing-box ਨੂੰ Go 1.21 ਨਾਲ ਕੰਪਾਈਲ ਕਰਨਾ ਲਾਜ਼ਮੀ ਹੈ।

#### 1.4.0-beta.1

* TUIC ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਨੈੱਟਵਰਕ ਨਾ ਹੋਣ ਜਾਂ ਡਿਵਾਈਸ ਵਿਹਲਾ ਹੋਣ 'ਤੇ ਵਾਰ-ਵਾਰ ਚੱਲਣ ਵਾਲੇ ਕੰਮ ਰੋਕੇ ਜਾਂਦੇ ਹਨ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

*1*:

[TUIC ਇਨਬਾਊਂਡ](/configuration/inbound/tuic/) ਅਤੇ [TUIC ਆਊਟਬਾਊਂਡ](/configuration/outbound/tuic/) ਦੇਖੋ

#### 1.3.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.3.5

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ
* ਸਾਡੀਆਂ [Apple tvOS](/clients/apple/) ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨਾਂ ਪੇਸ਼ ਕੀਤੀਆਂ ਗਈਆਂ **1**
* Android ਕਲਾਇੰਟ ਲਈ ਹਰੇਕ ਐਪ ਦੀ ਵੱਖਰੀ ਪ੍ਰੌਕਸੀ ਅਤੇ ਐਪ ਇੰਸਟਾਲ ਜਾਂ ਅੱਪਡੇਟ ਹੋਣ 'ਤੇ ਟ੍ਰਿਗਰ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Android/iOS/macOS ਕਲਾਇੰਟਾਂ ਲਈ ਪ੍ਰੋਫ਼ਾਈਲ ਸਾਂਝਾ ਕਰਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ

**1**:

tvOS 17 ਦੀ ਲੋੜ ਕਾਰਨ ਫ਼ਿਲਹਾਲ ਐਪ ਨੂੰ App Store ਵਿੱਚ ਜਮ੍ਹਾਂ ਨਹੀਂ ਕਰਵਾਇਆ ਜਾ ਸਕਦਾ। ਇਸ ਨੂੰ ਸਿਰਫ਼ TestFlight ਰਾਹੀਂ ਡਾਊਨਲੋਡ ਕੀਤਾ ਜਾ ਸਕਦਾ ਹੈ।

#### 1.3.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ
* ਅਸੀਂ ਹੁਣ [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) 'ਤੇ ਹਾਂ, ਹਮੇਸ਼ਾ ਲਈ ਮੁਫ਼ਤ! ਧਿਆਨ ਦਿਓ ਕਿ ਸਖ਼ਤ ਅਤੇ ਹੌਲੀ ਸਮੀਖਿਆ ਕਾਰਨ ਸਟੋਰ ਦੇ ਵਰਜਨ ਦੇਰੀ ਨਾਲ ਜਾਰੀ ਹੋਣਗੇ।
* ਅਸੀਂ macOS ਕਲਾਇੰਟ ਦਾ ਸਟੈਂਡਅਲੋਨ ਵਰਜਨ ਬਣਾਇਆ ਹੈ (ਮੂਲ Application Extension App Store ਰਾਹੀਂ ਵੰਡ 'ਤੇ ਨਿਰਭਰ ਕਰਦੀ ਹੈ)। ਤੁਸੀਂ ਇਸ ਨੂੰ ਰੀਲੀਜ਼ ਦੀਆਂ ਫ਼ਾਈਲਾਂ ਵਿੱਚ SFM-version-universal.zip ਵਜੋਂ ਡਾਊਨਲੋਡ ਕਰ ਸਕਦੇ ਹੋ।

#### 1.3.3

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.3.1-rc.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3.1-beta.3

* [iOS](/clients/apple/) ਅਤੇ [macOS](/clients/apple/) ਲਈ ਸਾਡੀਆਂ ਨਵੀਆਂ ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨਾਂ ਪੇਸ਼ ਕੀਤੀਆਂ ਗਈਆਂ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

ਪੁਰਾਣਾ TestFlight ਲਿੰਕ ਅਤੇ ਐਪ ਹੁਣ ਵੈਧ ਨਹੀਂ ਰਹੇ।

#### 1.3.1-beta.2

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3.1-beta.1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

### 1.3.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

1.2 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* [FakeIP](/configuration/dns/fakeip/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਮਲਟੀਪਲੈਕਸ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **2**
* [DNS ਰਿਵਰਸ ਮੈਪਿੰਗ](/configuration/dns#reverse_mapping) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* `rewrite_ttl` DNS ਨਿਯਮ ਐਕਸ਼ਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* `store_fakeip` Clash API ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [WireGuard](/configuration/outbound/wireguard#peers) ਆਊਟਬਾਊਂਡ ਲਈ ਕਈ ਪੀਅਰਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਲੂਪਬੈਕ ਦੀ ਪਛਾਣ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* Clash API ਵਿੱਚ Clash.Meta API ਨਾਲ ਅਨੁਕੂਲਤਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਜੇ ਦੱਸੀ ਗਈ Clash `external_ui` ਡਾਇਰੈਕਟਰੀ ਖਾਲੀ ਹੈ ਤਾਂ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ Yacd-meta ਡਾਊਨਲੋਡ ਕੀਤਾ ਜਾਂਦਾ ਹੈ
* HTTP ਆਊਟਬਾਊਂਡ ਲਈ ਪਾਥ ਅਤੇ ਹੈਡਰ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* ਨੈੱਟਵਰਕ ਬਦਲਣ ਤੋਂ ਬਾਅਦ URLTest ਦੀ ਮੁੜ ਜਾਂਚ ਕੀਤੀ ਜਾਂਦੀ ਹੈ
* iOS ਲਈ `system` tun ਸਟੈਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* Android/iOS ਲਈ ਨੈੱਟਵਰਕ ਮਾਨੀਟਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* VLESS ਅਤੇ XUDP ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ
* splice ਨੂੰ Clash API ਵਰਗੇ ਟ੍ਰੈਫ਼ਿਕ ਦੇ ਅੰਕੜੇ ਰੱਖਣ ਵਾਲੇ ਸਿਸਟਮਾਂ ਨਾਲ ਕੰਮ ਕਰਨ ਯੋਗ ਬਣਾਇਆ ਗਿਆ
* ਵਿਹਲੇ ਕਨੈਕਸ਼ਨਾਂ ਦੀ ਮੈਮੋਰੀ ਦੀ ਵਰਤੋਂ ਵਿੱਚ ਵੱਡੀ ਕਮੀ
* DNS ਕੈਸ਼ਿੰਗ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* DNS ਲਈ `independent_cache` [ਵਿਕਲਪ](/configuration/dns#independent_cache) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* shadowsocks ਕਲਾਇੰਟ ਮੁੜ ਲਾਗੂ ਕੀਤਾ ਗਿਆ
* VLESS ਆਊਟਬਾਊਂਡ ਲਈ ਮਲਟੀਪਲੈਕਸ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਸਿਸਟਮ tun ਸਟੈਕ ਚਲਾਉਣ ਲਈ Windows ਫ਼ਾਇਰਵਾਲ ਨਿਯਮ ਆਪਣੇ ਆਪ ਜੋੜੇ ਜਾਂਦੇ ਹਨ
* shadow-tls ਕਲਾਇੰਟ ਲਈ TLS 1.2 ਸਮਰਥਨ ਠੀਕ ਕੀਤਾ ਗਿਆ
* Clash ਕੈਸ਼ ਫ਼ਾਈਲ ਲਈ `cache_id` [ਵਿਕਲਪ](/configuration/experimental/cache-file/#cache_id) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Android ਲਈ `local` DNS ਟ੍ਰਾਂਸਪੋਰਟ ਠੀਕ ਕੀਤਾ ਗਿਆ

*1*:

ਹੋਰ ਜਾਣਕਾਰੀ ਲਈ [ਅਕਸਰ ਪੁੱਛੇ ਜਾਂਦੇ ਸਵਾਲ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) ਦੇਖੋ।

*2*:

ਨਵਾਂ `h2mux` ਮਲਟੀਪਲੈਕਸ ਪ੍ਰੋਟੋਕੋਲ ਅਤੇ `padding` ਮਲਟੀਪਲੈਕਸ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ ਹਨ। [ਮਲਟੀਪਲੈਕਸ](/configuration/shared/multiplex/) ਦੇਖੋ।

#### 1.3-rc2

* Android ਲਈ `local` DNS ਟ੍ਰਾਂਸਪੋਰਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3-rc1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3-beta14

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.3-beta13

* fakeip ਡੋਮੇਨਾਂ ਨੂੰ ਰਿਜ਼ੌਲਵ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ  **1**
* L3 ਰੂਟਿੰਗ ਨੂੰ ਬੰਦ ਕਰਨ ਲਈ ਚਿੰਨ੍ਹਿਤ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

**1**:

ਜੇ ਕਨੈਕਸ਼ਨ ਦੀ ਮੰਜ਼ਿਲ ਦਾ ਪਤਾ fakeip ਤੋਂ ਮਿਲਿਆ ਹੈ ਤਾਂ fakeip ਸਰਵਰ ਕਿਸਮ ਵਾਲੇ DNS ਨਿਯਮ ਛੱਡ ਦਿੱਤੇ ਜਾਣਗੇ।

#### 1.3-beta12

* ਸਿਸਟਮ tun ਸਟੈਕ ਚਲਾਉਣ ਲਈ Windows ਫ਼ਾਇਰਵਾਲ ਨਿਯਮ ਆਪਣੇ ਆਪ ਜੋੜੇ ਜਾਂਦੇ ਹਨ
* shadow-tls ਕਲਾਇੰਟ ਲਈ TLS 1.2 ਸਮਰਥਨ ਠੀਕ ਕੀਤਾ ਗਿਆ
* Clash ਕੈਸ਼ ਫ਼ਾਈਲ ਲਈ `cache_id` [ਵਿਕਲਪ](/configuration/experimental/cache-file/#cache_id) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.3-beta11

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3-beta10

* ਸਿੱਧੀ ਕਾਪੀ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* DNS ਕੈਸ਼ਿੰਗ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* DNS ਲਈ `independent_cache` [ਵਿਕਲਪ](/configuration/dns#independent_cache) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* shadowsocks ਕਲਾਇੰਟ ਮੁੜ ਲਾਗੂ ਕੀਤਾ ਗਿਆ **2**
* VLESS ਆਊਟਬਾਊਂਡ ਲਈ ਮਲਟੀਪਲੈਕਸ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* WireGuard gVisor TCP ਕਨੈਕਸ਼ਨਾਂ ਲਈ TCP keepalive ਸੈੱਟ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

* splice ਨੂੰ Clash API ਵਰਗੇ ਟ੍ਰੈਫ਼ਿਕ ਦੇ ਅੰਕੜੇ ਰੱਖਣ ਵਾਲੇ ਸਿਸਟਮਾਂ ਨਾਲ ਕੰਮ ਕਰਨ ਯੋਗ ਬਣਾਇਆ ਗਿਆ
* ਵਿਹਲੇ ਕਨੈਕਸ਼ਨਾਂ ਦੀ ਮੈਮੋਰੀ ਦੀ ਵਰਤੋਂ ਵਿੱਚ ਵੱਡੀ ਕਮੀ

**2**:

ਪ੍ਰਦਰਸ਼ਨ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ ਅਤੇ ਮੈਮੋਰੀ ਦੀ ਵਰਤੋਂ ਘਟਾਈ ਗਈ।

#### 1.3-beta9

* ਮਲਟੀਪਲੈਕਸ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

*1*:

ਨਵਾਂ `h2mux` ਮਲਟੀਪਲੈਕਸ ਪ੍ਰੋਟੋਕੋਲ ਅਤੇ `padding` ਮਲਟੀਪਲੈਕਸ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ ਹਨ। [ਮਲਟੀਪਲੈਕਸ](/configuration/shared/multiplex/) ਦੇਖੋ।

#### 1.2.6

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3-beta8

* iOS ਲਈ `system` tun ਸਟੈਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* Android/iOS ਲਈ ਨੈੱਟਵਰਕ ਮਾਨੀਟਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* VLESS ਅਤੇ XUDP ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

*1*:

ਜੇ vision ਫ਼ਲੋ ਸਮਰੱਥ ਹੈ ਤਾਂ VLESS ਵਿੱਚ XUDP ਲਈ ਇਹ ਅੱਪਡੇਟ ਪੁਰਾਣੇ ਵਰਜਨਾਂ ਨਾਲ ਅਨੁਕੂਲ ਨਹੀਂ ਹੈ।

#### 1.3-beta7

* HTTP ਆਊਟਬਾਊਂਡ ਲਈ `path` ਅਤੇ `headers` ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* Shadowsocks ਦੇ ਪੁਰਾਣੇ AEAD ਇਨਬਾਊਂਡ ਲਈ ਕਈ ਵਰਤੋਂਕਾਰਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.2.4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.3-beta6

* WireGuard ਦੇ ਮੁੜ ਕਨੈਕਟ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਨੈੱਟਵਰਕ ਬਦਲਣ ਤੋਂ ਬਾਅਦ URLTest ਦੀ ਮੁੜ ਜਾਂਚ ਕੀਤੀ ਜਾਂਦੀ ਹੈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3-beta5

* Clash API ਵਿੱਚ Clash.Meta API ਨਾਲ ਅਨੁਕੂਲਤਾ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਜੇ ਦੱਸੀ ਗਈ Clash `external_ui` ਡਾਇਰੈਕਟਰੀ ਖਾਲੀ ਹੈ ਤਾਂ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ Yacd-meta ਡਾਊਨਲੋਡ ਕੀਤਾ ਜਾਂਦਾ ਹੈ
* HTTP ਆਊਟਬਾਊਂਡ ਲਈ ਪਾਥ ਅਤੇ ਹੈਡਰ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

#### 1.3-beta4

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ

#### 1.3-beta2

* ਜੇ ਦੱਸੀ ਗਈ Clash `external_ui` ਡਾਇਰੈਕਟਰੀ ਖਾਲੀ ਹੈ ਤਾਂ clash-dashboard ਡਾਊਨਲੋਡ ਕੀਤਾ ਜਾਂਦਾ ਹੈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.3-beta1

* [DNS ਰਿਵਰਸ ਮੈਪਿੰਗ](/configuration/dns#reverse_mapping) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [L3 ਰੂਟਿੰਗ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* `rewrite_ttl` DNS ਨਿਯਮ ਐਕਸ਼ਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [FakeIP](/configuration/dns/fakeip/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* `store_fakeip` Clash API ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [WireGuard](/configuration/outbound/wireguard#peers) ਆਊਟਬਾਊਂਡ ਲਈ ਕਈ ਪੀਅਰਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਲੂਪਬੈਕ ਦੀ ਪਛਾਣ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ

*1*:

ਇਸ ਵੇਲੇ ਇਸ ਨੂੰ [ਕਨੈਕਸ਼ਨ ਸਿੱਧੇ WireGuard ਵੱਲ ਰੂਟ ਕਰਨ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) ਜਾਂ IP ਪਰਤ 'ਤੇ ਕਨੈਕਸ਼ਨ ਬਲੌਕ ਕਰਨ ਲਈ ਵਰਤਿਆ ਜਾ ਸਕਦਾ ਹੈ।

*2*:

ਹੋਰ ਜਾਣਕਾਰੀ ਲਈ [ਅਕਸਰ ਪੁੱਛੇ ਜਾਂਦੇ ਸਵਾਲ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) ਦੇਖੋ।

#### 1.2.3

* ਸਾਡੀ [ਨਵੀਂ Android ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨ](/clients/android/) ਪੇਸ਼ ਕੀਤੀ ਗਈ
* UDP ਡੋਮੇਨ ਮੰਜ਼ਿਲ NAT ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* reality ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* DNS ਜਵਾਬ ਦੀ TTL ਗਣਨਾ ਠੀਕ ਕੀਤੀ ਗਈ
* v2ray HTTP ਟ੍ਰਾਂਸਪੋਰਟ ਦੀ ਅਨੁਕੂਲਤਾ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.2.2

* DNS ਨਿਯਮ ਵਿੱਚ `any` ਆਊਟਬਾਊਂਡ ਸਵੀਕਾਰ ਕੀਤਾ ਜਾਂਦਾ ਹੈ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

*1*:

ਤੁਸੀਂ ਹੁਣ ਸਰਵਰ ਪਤਿਆਂ ਦੀਆਂ ਪੁੱਛਗਿੱਛਾਂ ਨਾਲ ਮੇਲ ਕਰਨ ਲਈ `domain` ਨਿਯਮ ਵਿੱਚ ਸਾਰੇ ਸਰਵਰ ਡੋਮੇਨ ਭਰਨ ਦੀ ਥਾਂ `any` ਆਊਟਬਾਊਂਡ ਨਿਯਮ ਵਰਤ ਸਕਦੇ ਹੋ।

#### 1.2.1

* v2ray HTTP ਟ੍ਰਾਂਸਪੋਰਟ ਦੀ ਬੇਨਤੀ ਵਿੱਚ ਡਿਫ਼ੌਲਟ ਹੋਸਟ ਨਾ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* tun ਸ਼ੁਰੂ ਜਾਂ ਬੰਦ ਹੋਣ 'ਤੇ macOS ਵਿੱਚ DNS ਕੈਸ਼ ਸਾਫ਼ ਕੀਤਾ ਜਾਂਦਾ ਹੈ
* systemd-resolved ਨਾਲ tun ਦੀ DNS ਹਾਈਜੈਕਿੰਗ ਦੀ ਅਨੁਕੂਲਤਾ ਠੀਕ ਕੀਤੀ ਗਈ

### 1.2.0

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

1.1 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* ਸਾਡੀ [ਨਵੀਂ iOS ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨ](/clients/apple/) ਪੇਸ਼ ਕੀਤੀ ਗਈ
* [UDP over TCP ਪ੍ਰੋਟੋਕੋਲ ਵਰਜਨ 2](/configuration/shared/udp-over-tcp/) ਪੇਸ਼ ਕੀਤਾ ਗਿਆ
* tun ਇਨਬਾਊਂਡ ਲਈ [ਪਲੇਟਫ਼ਾਰਮ ਵਿਕਲਪ](/configuration/inbound/tun#platform) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* [ShadowTLS ਪ੍ਰੋਟੋਕੋਲ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [VLESS ਸਰਵਰ](/configuration/inbound/vless/) ਅਤੇ [vision](/configuration/outbound/vless#flow) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [reality TLS](/configuration/shared/tls/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [NTP ਸੇਵਾ](/configuration/ntp/) ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* [DHCP DNS ਸਰਵਰ](/configuration/dns/server/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* SSH [ਹੋਸਟ ਕੁੰਜੀ ਦੀ ਪੁਸ਼ਟੀ](/configuration/outbound/ssh/) ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [query_type](/configuration/dns/rule/) DNS ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* v2ray ਟ੍ਰਾਂਸਪੋਰਟ ਲਈ ਫ਼ਾਲਬੈਕ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* HTTP ਆਧਾਰਿਤ v2ray ਟ੍ਰਾਂਸਪੋਰਟਾਂ ਲਈ ਕਸਟਮ TLS ਸਰਵਰ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* HTTP ਆਧਾਰਿਤ v2ray ਟ੍ਰਾਂਸਪੋਰਟਾਂ ਲਈ ਸਿਹਤ ਜਾਂਚ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਕਈ ਸੰਰਚਨਾਵਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

#### 1.2-rc1

* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.2-beta10

* ਕਈ ਸੰਰਚਨਾਵਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

*1*:

ਤੁਸੀਂ ਹੁਣ `--config` ਜਾਂ `-c` ਪੈਰਾਮੀਟਰ ਕਈ ਵਾਰ ਦੇ ਸਕਦੇ ਹੋ ਜਾਂ ਕਿਸੇ ਡਾਇਰੈਕਟਰੀ ਦੀਆਂ ਸਾਰੀਆਂ ਸੰਰਚਨਾ ਫ਼ਾਈਲਾਂ ਲੋਡ ਕਰਨ ਲਈ ਨਵਾਂ `--config-directory` ਜਾਂ `-C` ਪੈਰਾਮੀਟਰ ਵਰਤ ਸਕਦੇ ਹੋ।

ਲੋਡ ਕੀਤੀਆਂ ਸੰਰਚਨਾ ਫ਼ਾਈਲਾਂ ਨਾਮ ਅਨੁਸਾਰ ਕ੍ਰਮਬੱਧ ਹੁੰਦੀਆਂ ਹਨ। ਜੇ ਤੁਸੀਂ ਇਨ੍ਹਾਂ ਨੂੰ ਮਿਲਾਉਣ ਦਾ ਕ੍ਰਮ ਤੈਅ ਕਰਨਾ ਚਾਹੁੰਦੇ ਹੋ ਤਾਂ ਫ਼ਾਈਲ ਦੇ ਨਾਮ ਅੱਗੇ ਅੰਕ ਲਗਾਓ।

#### 1.1.7

* VMESS ਸਰਵਰ ਦੀ ਸਥਿਰਤਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* Windows 'ਤੇ `auto_detect_interface` ਵੱਲੋਂ ਡਿਫ਼ੌਲਟ ਇੰਟਰਫ਼ੇਸ ਦੀ ਗ਼ਲਤ ਪਛਾਣ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.2-beta9

* [UDP over TCP ਪ੍ਰੋਟੋਕੋਲ ਵਰਜਨ 2](/configuration/shared/udp-over-tcp/) ਪੇਸ਼ ਕੀਤਾ ਗਿਆ
* HTTP ਆਧਾਰਿਤ v2ray ਟ੍ਰਾਂਸਪੋਰਟਾਂ ਲਈ ਸਿਹਤ ਜਾਂਚ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* reality TLS ਸੰਰਚਨਾ ਵਿੱਚ short_id ਦੀ ਲੰਬਾਈ ਦੀ ਸੀਮਾ ਹਟਾਈ ਗਈ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.2-beta8

* reality ਅਤੇ uTLS ਲਾਇਬ੍ਰੇਰੀਆਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ
* Windows 'ਤੇ `auto_detect_interface` ਵੱਲੋਂ ਡਿਫ਼ੌਲਟ ਇੰਟਰਫ਼ੇਸ ਦੀ ਗ਼ਲਤ ਪਛਾਣ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.2-beta7

* VLESS ਦੇ vision ਉਪ-ਪ੍ਰੋਟੋਕੋਲ ਅਤੇ Xray-core ਕਲਾਇੰਟ ਵਿਚਕਾਰ ਅਨੁਕੂਲਤਾ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* VMESS ਸਰਵਰ ਦੀ ਸਥਿਰਤਾ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ

#### 1.2-beta6

* ਸਾਡੀ [ਨਵੀਂ iOS ਕਲਾਇੰਟ ਐਪਲੀਕੇਸ਼ਨ](/clients/apple/) ਪੇਸ਼ ਕੀਤੀ ਗਈ
* tun ਇਨਬਾਊਂਡ ਲਈ [ਪਲੇਟਫ਼ਾਰਮ ਵਿਕਲਪ](/configuration/inbound/tun#platform) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* HTTP ਆਧਾਰਿਤ v2ray ਟ੍ਰਾਂਸਪੋਰਟਾਂ ਲਈ ਕਸਟਮ TLS ਸਰਵਰ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* generate ਕਮਾਂਡਾਂ ਸ਼ਾਮਲ ਕੀਤੀਆਂ ਗਈਆਂ
* VLESS ਵਿੱਚ XUDP ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਸਮਰੱਥ ਕੀਤਾ ਗਿਆ
* reality ਸਰਵਰ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* vision ਪ੍ਰੋਟੋਕੋਲ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* [vless ਸਰਵਰ ਵਿੱਚ ਵਰਤੋਂਕਾਰ ਫ਼ਲੋ](/configuration/inbound/vless#usersflow) ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ
* ਨਿਰਭਰਤਾਵਾਂ ਅੱਪਡੇਟ ਕੀਤੀਆਂ ਗਈਆਂ

#### 1.2-beta5

* [VLESS ਸਰਵਰ](/configuration/inbound/vless/) ਅਤੇ [vision](/configuration/outbound/vless#flow) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [reality TLS](/configuration/shared/tls/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਨਿੱਜੀ ਪਤੇ ਨਾਲ ਮੇਲ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1.6

* vmess ਬੇਨਤੀ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* Linux 'ਤੇ IPv6 ਰੀਡਾਇਰੈਕਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* geoip private ਨਾਲ ਮੇਲ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* hysteria UDP ਸੁਨੇਹਾ ਪਾਰਸ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* socks connect ਦਾ ਜਵਾਬ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਟ੍ਰਾਂਸਪੋਰਟ ਸਮਰੱਥ ਹੋਣ 'ਤੇ vmess ਹੈਡਰ ਸੁਰੱਖਿਆ ਅਸਮਰੱਥ ਕੀਤੀ ਗਈ
* QUIC v2 ਦਾ ਵਰਜਨ ਨੰਬਰ ਅਤੇ ਸ਼ੁਰੂਆਤੀ ਸਾਲਟ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ

#### 1.2-beta4

* [NTP ਸੇਵਾ](/configuration/ntp/) ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* shadowtls ਲਈ ਕਈ ਸਰਵਰ ਨਾਵਾਂ ਅਤੇ ਕਈ ਵਰਤੋਂਕਾਰਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* shadowtls v3 ਲਈ ਸਖ਼ਤ ਮੋਡ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* shadowtls v3 ਲਈ uTLS ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

#### 1.2-beta3

* QUIC v2 ਦਾ ਵਰਜਨ ਨੰਬਰ ਅਤੇ ਸ਼ੁਰੂਆਤੀ ਸਾਲਟ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ
* shadowtls v3 ਦਾ ਲਾਗੂਕਰਨ ਠੀਕ ਕੀਤਾ ਗਿਆ

#### 1.2-beta2

* [ShadowTLS ਪ੍ਰੋਟੋਕੋਲ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* v2ray ਟ੍ਰਾਂਸਪੋਰਟ ਲਈ ਫ਼ਾਲਬੈਕ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* hysteria UDP ਸੁਨੇਹਾ ਪਾਰਸ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* socks connect ਦਾ ਜਵਾਬ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਟ੍ਰਾਂਸਪੋਰਟ ਸਮਰੱਥ ਹੋਣ 'ਤੇ vmess ਹੈਡਰ ਸੁਰੱਖਿਆ ਅਸਮਰੱਥ ਕੀਤੀ ਗਈ

#### 1.2-beta1

* [DHCP DNS ਸਰਵਰ](/configuration/dns/server/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* SSH [ਹੋਸਟ ਕੁੰਜੀ ਦੀ ਪੁਸ਼ਟੀ](/configuration/outbound/ssh/) ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [query_type](/configuration/dns/rule/) DNS ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* v2ray [ਵਰਤੋਂਕਾਰ ਅੰਕੜਿਆਂ](/configuration/experimental/v2ray-api/#statsusers) ਲਈ API ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਨਵੀਂ Clash DNS ਪੁੱਛਗਿੱਛ API ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* vmess ਬੇਨਤੀ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* Linux 'ਤੇ IPv6 ਰੀਡਾਇਰੈਕਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* geoip private ਨਾਲ ਮੇਲ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1.5

* Go 1.20 ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਇਨਬਾਊਂਡ ਦਾ ਡਿਫ਼ੌਲਟ DF ਮੁੱਲ ਠੀਕ ਕੀਤਾ ਗਿਆ
* naive ਇਨਬਾਊਂਡ ਲਈ auth_user ਰੂਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* gRPC lite ਹੈਡਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਰੂਟ ਨਿਯਮਾਂ ਵਿੱਚ ਡੋਮੇਨ ਦੇ ਵੱਡੇ-ਛੋਟੇ ਅੱਖਰਾਂ ਦਾ ਫ਼ਰਕ ਅਣਡਿੱਠਾ ਕੀਤਾ ਜਾਂਦਾ ਹੈ

#### 1.1.4

* DNS ਲੌਗ ਠੀਕ ਕੀਤਾ ਗਿਆ
* h2 ਕਨੈਕਸ਼ਨ ਬੰਦ ਹੋਣ ਮਗਰੋਂ ਉਸ 'ਤੇ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਸਾਦੇ IPv6 ਪਤੇ ਤੋਂ UDP DNS ਟ੍ਰਾਂਸਪੋਰਟ ਬਣਾਉਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1.2

* HTTP ਪ੍ਰੌਕਸੀ ਪ੍ਰਮਾਣਿਕਤਾ ਠੀਕ ਕੀਤੀ ਗਈ
* ਸਟ੍ਰੀਮ ਪੈਕੇਟ ਕਨੈਕਸ਼ਨ ਤੋਂ ਵਰਤੋਂਕਾਰ ਪ੍ਰਾਪਤ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* DNS ਜਵਾਬ ਦਾ TTL ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਪੈਕੇਟ ਕਨੈਕਸ਼ਨ ਓਵਰਰਾਈਡ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਸਿਸਟਮ ਪ੍ਰੌਕਸੀ ਦੀ ਬਾਈਪਾਸ ਸੂਚੀ ਹੁਣ ਓਵਰਰਾਈਡ ਨਹੀਂ ਕੀਤੀ ਜਾਂਦੀ
* DNS ਲੌਗ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ

#### 1.1.1

* ACME ਸੰਰਚਨਾ ਠੀਕ ਕੀਤੀ ਗਈ
* vmess ਪੈਕੇਟ ਕਨੈਕਸ਼ਨ ਠੀਕ ਕੀਤਾ ਗਿਆ
* quic-go ਵਿੱਚ DF ਸੈੱਟ ਕਰਨ ਦੀ ਗੜਬੜ ਦਬਾਈ ਗਈ

#### 1.1

* Clash ਕੈਸ਼ ਬੰਦ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

1.0 ਤੋਂ ਬਾਅਦ ਦੀਆਂ ਮਹੱਤਵਪੂਰਨ ਤਬਦੀਲੀਆਂ:

* Android VPNService ਨਾਲ ਵਰਤੋਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* WireGuard ਆਊਟਬਾਊਂਡ ਲਈ tun ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਸਿਸਟਮ tun ਸਟੈਕ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਸੰਰਚਨਾ ਲਈ ਟਿੱਪਣੀਆਂ ਦਾ ਫ਼ਿਲਟਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਵਿਕਲਪਿਕ ਪ੍ਰੌਕਸੀ ਪ੍ਰੋਟੋਕੋਲ ਹੈਡਰ ਦੀ ਇਜਾਜ਼ਤ ਦੇਣ ਲਈ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Clash ਮੋਡ ਅਤੇ ਉਸ ਦੀ ਸਥਿਤੀ ਸੰਭਾਲਣ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਆਊਟਬਾਊਂਡ TLS ਵਿਕਲਪਾਂ ਲਈ TLS ECH ਅਤੇ uTLS ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਅੰਦਰੂਨੀ simple-obfs ਅਤੇ v2ray-plugin ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* ShadowsocksR ਆਊਟਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* VLESS ਆਊਟਬਾਊਂਡ ਅਤੇ XUDP ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* hysteria TCP ਹੈਂਡਸ਼ੇਕ ਦੇ ਜਵਾਬ ਦੀ ਉਡੀਕ ਛੱਡੀ ਗਈ
* ਸਾਰੇ ਇਨਬਾਊਂਡਾਂ ਲਈ v2ray mux ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* VMess ਲਈ XUDP ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* WebSocket ਰਾਈਟਰ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* tproxy ਦੀ ਵਾਪਸ ਲਿਖਣ ਦੀ ਪ੍ਰਕਿਰਿਆ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* Windows ਵਿੱਚ ਕਈ ਇੰਟਰਫ਼ੇਸਾਂ 'ਤੇ ਆਮ DNS ਰੈਜ਼ੋਲੂਸ਼ਨ ਕਾਰਨ ਹੋਣ ਵਾਲੀ DNS ਲੀਕ ਠੀਕ ਕੀਤੀ ਗਈ
* sniff_timeout ਲਿਸਨ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* tun ਲਈ ਕਸਟਮ ਰੂਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* WireGuard ਦੇ ਰਾਖਵੇਂ ਬਾਈਟ ਖ਼ੁਦ ਸੈੱਟ ਕਰਨ ਲਈ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* bind_address ਨੂੰ IPv4 ਅਤੇ IPv6 ਲਈ ਵੱਖ ਕੀਤਾ ਗਿਆ
* ShadowTLS v1 ਅਤੇ v2 ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

#### 1.1-rc1

* h2 ਸਰਵਰ ਲਈ TLS ਸੰਰਚਨਾ ਠੀਕ ਕੀਤੀ ਗਈ
* shadowsocks ਬਹੁ-ਵਰਤੋਂਕਾਰ ਇਨਬਾਊਂਡ ਵਿੱਚ ਗ਼ਲਤ ਵਿਧੀ ਦੇਣ 'ਤੇ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* UDP ਪੈਕੇਟ ਸੁਣਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* macOS 'ਤੇ ਅਵੈਧ ਪੈਕੇਟ ਦੀ ਜਾਂਚ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1-beta18

* shadowtls ਸਰਵਰ ਵਿੱਚ ਸਰਗਰਮ ਪੜਤਾਲ ਤੋਂ ਬਚਾਅ ਮਜ਼ਬੂਤ ਕੀਤਾ ਗਿਆ **1**

**1**:

`fallback_after` ਵਿਕਲਪ ਹਟਾਇਆ ਗਿਆ ਹੈ।

#### 1.1-beta17

* shadowtls ਸਰਵਰ ਠੀਕ ਕੀਤਾ ਗਿਆ **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ।

#### 1.0.7

* x/h2 ਦੀ ਨਵੀਂ ਸਮਾਂ-ਸੀਮਾ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਕਾਪੀ ਪਾਈਪ ਠੀਕ ਕੀਤੀ ਗਈ
* xplus ਪੈਕੇਟ ਡੀਕ੍ਰਿਪਟ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* macOS Ventura ਵਿੱਚ ਪ੍ਰਕਿਰਿਆ ਦੇ ਨਾਮ ਨਾਲ ਮੇਲ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* smux keepalive ਠੀਕ ਕੀਤਾ ਗਿਆ
* vmess ਬੇਨਤੀ ਬਫ਼ਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* h2c ਟ੍ਰਾਂਸਪੋਰਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* tor geoip ਠੀਕ ਕੀਤਾ ਗਿਆ
* mux ਕਲਾਇੰਟ ਲਈ UDP ਕਨੈਕਟ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਡਿਫ਼ੌਲਟ DNS ਟ੍ਰਾਂਸਪੋਰਟ ਰਣਨੀਤੀ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1-beta16

* shadowtls ਸਰਵਰ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* ਡਿਫ਼ੌਲਟ DNS ਟ੍ਰਾਂਸਪੋਰਟ ਰਣਨੀਤੀ ਠੀਕ ਕੀਤੀ ਗਈ
* uTLS ਨੂੰ v1.2.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

#### 1.1-beta15

* x/h2 ਦੀ ਨਵੀਂ ਸਮਾਂ-ਸੀਮਾ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* mux ਕਲਾਇੰਟ ਲਈ UDP ਕਨੈਕਟ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* DNS ਬਫ਼ਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* QUIC ਰਾਹੀਂ DNS ਪੁੱਛਗਿੱਛ ਮੁੜ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* TLS ਸੰਰਚਨਾ ਬਣਾਉਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* WebSocket ALPN ਠੀਕ ਕੀਤਾ ਗਿਆ
* tor geoip ਠੀਕ ਕੀਤਾ ਗਿਆ

#### 1.1-beta14

* hysteria ਇਨਬਾਊਂਡ ਲਈ ਕਈ ਵਰਤੋਂਕਾਰਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਸਟੈਂਡਰਡ gRPC ਲਈ ਕਸਟਮ TLS ਕਲਾਇੰਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* smux keepalive ਠੀਕ ਕੀਤਾ ਗਿਆ
* vmess ਬੇਨਤੀ ਬਫ਼ਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਡਿਫ਼ੌਲਟ ਸਥਾਨਕ DNS ਸਰਵਰ ਦਾ ਵਿਹਾਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* h2c ਟ੍ਰਾਂਸਪੋਰਟ ਠੀਕ ਕੀਤਾ ਗਿਆ

*1*:

`auth` ਅਤੇ `auth_str` ਫ਼ੀਲਡਾਂ ਦੀ ਥਾਂ `users` ਫ਼ੀਲਡ ਨੇ ਲੈ ਲਈ ਹੈ।

#### 1.1-beta13

* WireGuard ਆਊਟਬਾਊਂਡ ਲਈ ਵਰਕਰਾਂ ਦੀ ਗਿਣਤੀ ਖ਼ੁਦ ਸੈੱਟ ਕਰਨ ਦਾ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* bind_address ਨੂੰ IPv4 ਅਤੇ IPv6 ਲਈ ਵੱਖ ਕੀਤਾ ਗਿਆ
* WFP ਕੰਟਰੋਲ ਨੂੰ ਸਖ਼ਤ ਰੂਟਿੰਗ ਵਿੱਚ ਭੇਜਿਆ ਗਿਆ
* WireGuard ਆਊਟਬਾਊਂਡ ਬੰਦ ਹੋਣ 'ਤੇ ਆਉਣ ਵਾਲਾ ਪੈਨਿਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* macOS Ventura ਵਿੱਚ ਪ੍ਰਕਿਰਿਆ ਦੇ ਨਾਮ ਨਾਲ ਮੇਲ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* @HyNetwork ਨੇ QUIC ਕਨੈਕਸ਼ਨ ਮਾਈਗ੍ਰੇਸ਼ਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ
* @HyNetwork ਨੇ QUIC ਕਲਾਇੰਟ SNI ਸੰਭਾਲਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ

#### 1.1-beta12

* uTLS ਸੰਰਚਨਾ ਠੀਕ ਕੀਤੀ ਗਈ
* quic-go ਨੂੰ v0.30.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* cloudflare-tls ਨੂੰ go1.18.7 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

#### 1.1-beta11

* WireGuard ਦੇ ਰਾਖਵੇਂ ਬਾਈਟ ਖ਼ੁਦ ਸੈੱਟ ਕਰਨ ਲਈ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* shadowtls v2 ਠੀਕ ਕੀਤਾ ਗਿਆ
* h3 DNS ਟ੍ਰਾਂਸਪੋਰਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਕਾਪੀ ਪਾਈਪ ਠੀਕ ਕੀਤੀ ਗਈ
* xplus ਪੈਕੇਟ ਡੀਕ੍ਰਿਪਟ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* v2ray API ਠੀਕ ਕੀਤੀ ਗਈ
* ਨੈੱਟਵਰਕ ਨਾ ਹੋਣ ਦੀ ਗੜਬੜ ਦਬਾਈ ਗਈ
* ਸਥਾਨਕ DNS ਟ੍ਰਾਂਸਪੋਰਟ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) ਲਿਸਨ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* tun ਲਈ [ਕਸਟਮ ਰੂਟ](/configuration/inbound/tun#inet4_route_address) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਇੰਟਰਫ਼ੇਸ ਮਾਨੀਟਰ ਠੀਕ ਕੀਤਾ ਗਿਆ
* WebSocket ਹੈੱਡਰੂਮ ਠੀਕ ਕੀਤਾ ਗਿਆ
* uTLS ਹੈਂਡਸ਼ੇਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* SSH ਆਊਟਬਾਊਂਡ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਟੁਕੜਿਆਂ ਵਿੱਚ ਵੰਡੇ QUIC ClientHello ਦੀ ਸਨਿਫ਼ਿੰਗ ਠੀਕ ਕੀਤੀ ਗਈ
* hysteria ਲਈ DF ਠੀਕ ਕੀਤਾ ਗਿਆ
* naive ਵਿੱਚ ਓਵਰਫ਼ਲੋ ਠੀਕ ਕੀਤਾ ਗਿਆ
* UDP ਕਨੈਕਟ ਕਰਨ ਤੋਂ ਪਹਿਲਾਂ ਮੰਜ਼ਿਲ ਦੀ ਜਾਂਚ ਕੀਤੀ ਜਾਂਦੀ ਹੈ
* uTLS ਨੂੰ v1.1.5 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* tfo-go ਨੂੰ v2.0.2 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* fsnotify ਨੂੰ v1.6.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ
* grpc ਨੂੰ v1.50.1 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

*1*:

Windows 'ਤੇ `strict_route` ਹਟਾਇਆ ਗਿਆ ਹੈ।

#### 1.0.6

* SSH ਆਊਟਬਾਊਂਡ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਟੁਕੜਿਆਂ ਵਿੱਚ ਵੰਡੇ QUIC ClientHello ਦੀ ਸਨਿਫ਼ਿੰਗ ਠੀਕ ਕੀਤੀ ਗਈ
* naive ਵਿੱਚ ਓਵਰਫ਼ਲੋ ਠੀਕ ਕੀਤਾ ਗਿਆ
* UDP ਕਨੈਕਟ ਕਰਨ ਤੋਂ ਪਹਿਲਾਂ ਮੰਜ਼ਿਲ ਦੀ ਜਾਂਚ ਕੀਤੀ ਜਾਂਦੀ ਹੈ

#### 1.1-beta9

* Windows ਰੂਟ ਠੀਕ ਕੀਤਾ ਗਿਆ **1**
* [v2ray ਅੰਕੜੇ API](/configuration/experimental/v2ray-api/) ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ShadowTLS v2 ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ ਅਤੇ ਸੁਧਾਰ

**1**:

* Windows ਦੇ [ਕਈ ਇੰਟਰਫ਼ੇਸਾਂ 'ਤੇ ਆਮ DNS ਰੈਜ਼ੋਲੂਸ਼ਨ ਦੇ ਵਿਹਾਰ](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) ਕਾਰਨ ਹੋਣ ਵਾਲੀ DNS ਲੀਕ ਠੀਕ ਕੀਤੀ ਗਈ
* ਸ਼ੁਰੂ ਜਾਂ ਬੰਦ ਹੋਣ 'ਤੇ Windows DNS ਕੈਸ਼ ਸਾਫ਼ ਕੀਤਾ ਜਾਂਦਾ ਹੈ

**2**:

[ShadowTLS ਇਨਬਾਊਂਡ](/configuration/inbound/shadowtls#version) ਅਤੇ [ShadowTLS ਆਊਟਬਾਊਂਡ](/configuration/outbound/shadowtls#version) ਦੇਖੋ

#### 1.1-beta8

* ਬੰਦ ਕਰਨ ਵੇਲੇ ਹੋਣ ਵਾਲੀਆਂ ਲੀਕਾਂ ਠੀਕ ਕੀਤੀਆਂ ਗਈਆਂ
* WebSocket ਰਾਈਟਰ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* tproxy ਦੀ ਵਾਪਸ ਲਿਖਣ ਦੀ ਪ੍ਰਕਿਰਿਆ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* 4in6 ਦੀ ਪ੍ਰੋਸੈਸਿੰਗ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* shadowsocks ਪਲੱਗਇਨ ਠੀਕ ਕੀਤੇ ਗਏ
* ਟ੍ਰਾਂਸਪੋਰਟ ਕਨੈਕਸ਼ਨ ਵਿੱਚ ਸੋਰਸ ਪਤਾ ਨਾ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* FQDN ਵਾਲਾ SOCKS5 ਆਊਟਬਾਊਂਡ ਕਨੈਕਸ਼ਨ ਠੀਕ ਕੀਤਾ ਗਿਆ
* grpc-go ਤੋਂ ਸੋਰਸ ਪਤਾ ਪੜ੍ਹਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.0.5

* ਟ੍ਰਾਂਸਪੋਰਟ ਕਨੈਕਸ਼ਨ ਵਿੱਚ ਸੋਰਸ ਪਤਾ ਨਾ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* FQDN ਵਾਲਾ SOCKS5 ਆਊਟਬਾਊਂਡ ਕਨੈਕਸ਼ਨ ਠੀਕ ਕੀਤਾ ਗਿਆ
* grpc-go ਤੋਂ ਸੋਰਸ ਪਤਾ ਪੜ੍ਹਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1-beta7

* VMess ਇਨਬਾਊਂਡ ਲਈ v2ray mux ਅਤੇ XUDP ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* VMess ਆਊਟਬਾਊਂਡ ਲਈ XUDP ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* direct ਆਊਟਬਾਊਂਡ 'ਤੇ DF ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਅਸਮਰੱਥ ਕੀਤਾ ਗਿਆ
* 1.1-beta6 ਦੇ ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ

#### 1.1-beta6

* [URLTest ਆਊਟਬਾਊਂਡ](/configuration/outbound/urltest/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* 1.1-beta5 ਦੇ ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ

#### 1.1-beta5

* version ਕਮਾਂਡ ਵਿੱਚ ਟੈਗ ਦਿਖਾਏ ਜਾਂਦੇ ਹਨ
* Clash hello ਨੂੰ ਬਾਹਰੀ UI ਵੱਲ ਰੀਡਾਇਰੈਕਟ ਕੀਤਾ ਗਿਆ
* shadowsocksr ਦਾ ਲਾਗੂਕਰਨ Clash ਵਿੱਚ ਭੇਜਿਆ ਗਿਆ
* gVisor ਨੂੰ ਵਿਕਲਪਿਕ ਬਣਾਇਆ ਗਿਆ **1**
* miekg/dns ਵਰਤਣ ਲਈ ਕੋਡ ਮੁੜ ਲਿਖਿਆ ਗਿਆ
* ਬਾਈਂਡ ਕੰਟਰੋਲ ਮੁੜ ਬਣਾਇਆ ਗਿਆ
* go1.18 'ਤੇ ਬਿਲਡ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* Clash store-selected ਠੀਕ ਕੀਤਾ ਗਿਆ
* gRPC ਕਨੈਕਸ਼ਨ ਬੰਦ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਪੋਰਟ ਨਿਯਮ ਦਾ ਮੇਲ ਕਰਨ ਦਾ ਤਰਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* Clash API ਵਿੱਚ ਪ੍ਰੌਕਸੀ ਦੀ ਕਿਸਮ ਠੀਕ ਕੀਤੀ ਗਈ

*1*:

`no_gvisor` ਬਿਲਡ ਟੈਗ ਦੀ ਥਾਂ `with_gvisor` ਨੇ ਲੈ ਲਈ ਹੈ।

ਡਿਫ਼ੌਲਟ tun ਸਟੈਕ ਬਦਲ ਕੇ system ਕਰ ਦਿੱਤਾ ਗਿਆ ਹੈ।

#### 1.0.4

* gRPC ਕਨੈਕਸ਼ਨ ਬੰਦ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਪੋਰਟ ਨਿਯਮ ਦਾ ਮੇਲ ਕਰਨ ਦਾ ਤਰਕ ਠੀਕ ਕੀਤਾ ਗਿਆ
* Clash API ਵਿੱਚ ਪ੍ਰੌਕਸੀ ਦੀ ਕਿਸਮ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1-beta4

* ਅੰਦਰੂਨੀ simple-obfs ਅਤੇ v2ray-plugin [Shadowsocks ਪਲੱਗਇਨ](/configuration/outbound/shadowsocks#plugin) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* [ShadowsocksR ਆਊਟਬਾਊਂਡ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [VLESS ਆਊਟਬਾਊਂਡ ਅਤੇ XUDP](/configuration/outbound/vless/) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* hysteria TCP ਹੈਂਡਸ਼ੇਕ ਦੇ ਜਵਾਬ ਦੀ ਉਡੀਕ ਛੱਡੀ ਗਈ
* SOCKS4 ਕਲਾਇੰਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* hysteria ਇਨਬਾਊਂਡ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਇੱਕੋ ਸਮੇਂ ਕਈ ਵਾਰ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.0.3

* SOCKS4 ਕਲਾਇੰਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* hysteria ਇਨਬਾਊਂਡ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਇੱਕੋ ਸਮੇਂ ਕਈ ਵਾਰ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1-beta3

* HTTP/2 ਕਲਾਇੰਟ ਵਿੱਚ ਕਸਟਮ TLS ਕਲਾਇੰਟ ਵਰਤਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* 1.1-beta2 ਦੇ ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ

#### 1.1-beta2

* Clash ਮੋਡ ਅਤੇ ਉਸ ਦੀ ਸਥਿਤੀ ਸੰਭਾਲਣ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* ਆਊਟਬਾਊਂਡ TLS ਵਿਕਲਪਾਂ ਲਈ TLS ECH ਅਤੇ uTLS ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* SOCKS4 ਬੇਨਤੀ ਠੀਕ ਕੀਤੀ ਗਈ
* ਖਾਲੀ DNS ਨਤੀਜਾ ਸੰਭਾਲਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

*1*:

ਹੁਣ Clash API ਰਾਹੀਂ ਮੋਡ ਬਦਲਣ ਅਤੇ `store-selected` ਦਾ ਸਮਰਥਨ ਉਪਲਬਧ ਹੈ। [ਪ੍ਰਯੋਗਾਤਮਕ](/configuration/experimental/) ਦੇਖੋ।

*2*:

ECH (Encrypted Client Hello) ਇੱਕ TLS ਐਕਸਟੈਂਸ਼ਨ ਹੈ ਜਿਸ ਨਾਲ ਕਲਾਇੰਟ ਆਪਣੇ ClientHello ਸੁਨੇਹੇ ਦਾ ਪਹਿਲਾ ਹਿੱਸਾ ਇਨਕ੍ਰਿਪਟ ਕਰ ਸਕਦਾ ਹੈ। [TLS#ECH](/configuration/shared/tls/#ech-ਫ਼ੀਲਡ-ech-fields) ਦੇਖੋ।

uTLS “crypto/tls” ਦਾ ਇੱਕ ਫ਼ੋਰਕ ਹੈ ਜੋ ClientHello ਫ਼ਿੰਗਰਪ੍ਰਿੰਟਿੰਗ ਤੋਂ ਬਚਾਅ ਕਰਦਾ ਹੈ। [TLS#uTLS](/configuration/shared/tls#utls) ਦੇਖੋ।

#### 1.0.2

* SOCKS4 ਬੇਨਤੀ ਠੀਕ ਕੀਤੀ ਗਈ
* ਖਾਲੀ DNS ਨਤੀਜਾ ਸੰਭਾਲਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.1-beta1

* Android VPNService ਨਾਲ ਵਰਤੋਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **1**
* WireGuard ਆਊਟਬਾਊਂਡ ਲਈ tun ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **2**
* ਸਿਸਟਮ tun ਸਟੈਕ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **3**
* ਸੰਰਚਨਾ ਲਈ ਟਿੱਪਣੀਆਂ ਦਾ ਫ਼ਿਲਟਰ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ **4**
* ਵਿਕਲਪਿਕ ਪ੍ਰੌਕਸੀ ਪ੍ਰੋਟੋਕੋਲ ਹੈਡਰ ਦੀ ਇਜਾਜ਼ਤ ਦੇਣ ਲਈ ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* smux ਲਈ ਕਨੈਕਸ਼ਨ ਨੂੰ ਇੱਕ ਪਾਸੇ ਤੋਂ ਬੰਦ ਕਰਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* UDP DF ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਸੈੱਟ ਕੀਤਾ ਗਿਆ **5**
* tun ਦਾ ਡਿਫ਼ੌਲਟ MTU 9000 ਸੈੱਟ ਕੀਤਾ ਗਿਆ
* gVisor ਨੂੰ 20220905.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

*1*:

ਪਿਛਲੇ ਵਰਜਨਾਂ ਵਿੱਚ tun ਸਮਰੱਥ ਹੋਣ 'ਤੇ Android VPN ਕੰਮ ਨਹੀਂ ਕਰਦਾ ਸੀ।

ਹੁਣ VPN ਉੱਤੇ tun ਅਤੇ tun ਉੱਤੇ VPN ਵਰਤਣ ਦਾ ਸਮਰਥਨ ਉਪਲਬਧ ਹੈ। [Tun ਇਨਬਾਊਂਡ](/configuration/inbound/tun#auto_route) ਦੇਖੋ।

*2*:

ਪਿਛਲੀਆਂ ਰੀਲੀਜ਼ਾਂ ਵਿੱਚ WireGuard ਆਊਟਬਾਊਂਡ ਘੱਟ ਪ੍ਰਦਰਸ਼ਨ ਵਾਲੇ gVisor ਵਰਚੁਅਲ ਇੰਟਰਫ਼ੇਸ 'ਤੇ ਨਿਰਭਰ ਸੀ।

ਸਿਸਟਮ ਇੰਟਰਫ਼ੇਸ ਦਾ ਆਟੋਮੈਟਿਕ ਸਮਰਥਨ ਦੇਣ ਨਾਲ ਇਸ ਦਾ ਪ੍ਰਦਰਸ਼ਨ wireguard-go ਦੇ ਬਰਾਬਰ ਹੋ ਜਾਂਦਾ ਹੈ।

*3*:

ਇਹ gVisor 'ਤੇ ਨਿਰਭਰ ਨਹੀਂ ਹੈ ਅਤੇ ਕੁਝ ਹਾਲਾਤਾਂ ਵਿੱਚ ਇਸ ਦਾ ਪ੍ਰਦਰਸ਼ਨ ਬਿਹਤਰ ਹੈ।

ਇਸ ਦੀ ਅਨੁਕੂਲਤਾ ਘੱਟ ਹੈ ਅਤੇ ਕੁਝ ਮਾਹੌਲਾਂ ਵਿੱਚ ਇਹ ਸ਼ਾਇਦ ਉਪਲਬਧ ਨਾ ਹੋਵੇ।

*4*:

ਟਿੱਪਣੀਆਂ ਵਾਲੀਆਂ JSON ਸੰਰਚਨਾ ਫ਼ਾਈਲਾਂ ਹੁਣ ਸਮਰਥਿਤ ਹਨ।

*5*:

UDP ਫ੍ਰੈਗਮੈਂਟੇਸ਼ਨ ਹੁਣ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਰੋਕੀ ਜਾਂਦੀ ਹੈ।

shadowsocks-libev, shadowsocks-rust ਅਤੇ quic-go ਸਮੇਤ ਸਾਰੇ ਡਿਫ਼ੌਲਟ ਤੌਰ 'ਤੇ ਸੈਗਮੈਂਟੇਸ਼ਨ ਅਸਮਰੱਥ ਰੱਖਦੇ ਹਨ।

[ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial#udp_fragment) ਅਤੇ [ਲਿਸਨ ਫ਼ੀਲਡ](/configuration/shared/listen#udp_fragment) ਦੇਖੋ।

#### 1.0.1

* ip_cidr ਵਿੱਚ 4in6 ਪਤੇ ਨਾਲ ਮੇਲ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* Clash API ਵਿੱਚ ਲੌਗ ਪੱਧਰ ਦੇ ਫ਼ਾਰਮੈਟ ਦੀ ਗੜਬੜ ਠੀਕ ਕੀਤੀ ਗਈ
* Clash API ਵਿੱਚ ਅਣਜਾਣ ਪ੍ਰੌਕਸੀ ਕਿਸਮ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.0

* WireGuard ਦੇ ਮੁੜ ਕਨੈਕਟ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* naive ਇਨਬਾਊਂਡ ਠੀਕ ਕੀਤਾ ਗਿਆ
* JSON ਫ਼ਾਰਮੈਟ ਗੜਬੜ ਦਾ ਸੁਨੇਹਾ ਠੀਕ ਕੀਤਾ ਗਿਆ
* vmess ਨੂੰ ਬੰਦ ਕਰਨ ਦਾ ਸਿਗਨਲ ਸੰਭਾਲਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* hysteria ਸਟ੍ਰੀਮ ਦੀ ਗੜਬੜ ਠੀਕ ਕੀਤੀ ਗਈ
* proxyproto ਅਸਫਲ ਹੋਣ 'ਤੇ ਲਿਸਨਰ ਬੰਦ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.0-rc1

* ਲੌਗ ਵਿੱਚ ਟਾਈਮਸਟੈਂਪ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਸਿਫ਼ਰ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* direct ਆਊਟਬਾਊਂਡ ਵਿੱਚ ਸਮਾਨਾਂਤਰ ਡਾਇਲ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* trojan UDP ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* DNS ਰੂਟਿੰਗ ਠੀਕ ਕੀਤੀ ਗਈ
* geosite ਲਈ ਐਟ੍ਰਿਬਿਊਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [ਡਾਇਲ ਫ਼ੀਲਡ](/configuration/shared/dial/) ਦੇ ਦਸਤਾਵੇਜ਼ ਅੱਪਡੇਟ ਕੀਤੇ ਗਏ

#### 1.0-beta3

* [ਲੜੀਬੱਧ ਇਨਬਾਊਂਡ](/configuration/shared/listen#detour) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* process_path ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* macOS ਲਈ ਰੀਡਾਇਰੈਕਟ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ShadowTLS [ਇਨਬਾਊਂਡ](/configuration/inbound/shadowtls/), [ਆਊਟਬਾਊਂਡ](/configuration/outbound/shadowtls/) ਅਤੇ [ਉਦਾਹਰਨਾਂ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* Android ਉੱਤੇ ਡਿਵਾਈਸ ਦੇ ਮਾਲਕ ਤੋਂ ਇਲਾਵਾ ਹੋਰ ਵਰਤੋਂਕਾਰਾਂ ਲਈ ਪੈਕੇਜ ਲੱਭਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* socksaddr ਕਿਸਮ ਦੀ ਸ਼ਰਤ ਠੀਕ ਕੀਤੀ ਗਈ
* smux ਸੈਸ਼ਨ ਦੀ ਸਥਿਤੀ ਠੀਕ ਕੀਤੀ ਗਈ
* ਇਨਬਾਊਂਡ ਅਤੇ ਆਊਟਬਾਊਂਡ ਦੇ ਦਸਤਾਵੇਜ਼ ਮੁੜ ਸੰਗਠਿਤ ਕੀਤੇ ਗਏ
* ਮਾਮੂਲੀ ਬੱਗ ਠੀਕ ਕੀਤੇ ਗਏ

#### 1.0-beta2

* [Tun ਇਨਬਾਊਂਡ](/configuration/inbound/tun#strict_route) ਲਈ strict_route ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [VMess ਆਊਟਬਾਊਂਡ](/configuration/outbound/vmess/#packet_encoding) ਲਈ packetaddr ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਬਿਹਤਰ ਪ੍ਰਦਰਸ਼ਨ ਵਾਲਾ ਵਿਕਲਪਿਕ gRPC ਲਾਗੂਕਰਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [Docker ਇਮੇਜ](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਸਨਿਫ਼ਿੰਗ ਰਾਹੀਂ ਮੰਜ਼ਿਲ ਓਵਰਰਾਈਡ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

#### 1.0-beta1

* ਪਹਿਲੀ ਰੀਲੀਜ਼

##### 2022/08/26

* Linux 'ਤੇ IPv6 ਰੂਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* DNS ਸੁਨੇਹਾ ਪੜ੍ਹਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

##### 2022/08/25

* TLS ਸਮਰੱਥ ਹੋਣ 'ਤੇ vmess ਹੁਣ auto ਦੀ ਥਾਂ zero ਵਰਤਦਾ ਹੈ
* ALPN ਲਈ trojan ਫ਼ਾਲਬੈਕ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ip_cidr ਨਿਯਮ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* bind_address ਦਾ ਫ਼ਾਰਮੈਟ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਕੰਪਰੈੱਸ ਕੀਤੇ ਜਵਾਬ ਨਾਲ HTTP ਪ੍ਰੌਕਸੀ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਕਨੈਕਸ਼ਨਾਂ ਨੂੰ ਰੂਟ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

##### 2022/08/24

* naive ਪੈਡਿੰਗ ਠੀਕ ਕੀਤੀ ਗਈ
* Unix ਖੋਜ ਪਾਥ ਠੀਕ ਕੀਤਾ ਗਿਆ
* ਗ਼ੈਰ-ਡੁਪਲੈਕਸ ਕਨੈਕਸ਼ਨਾਂ ਨੂੰ ਬੰਦ ਕਰਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ACME EAB ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Windows 'ਤੇ ਸਮੇਂ ਤੋਂ ਪਹਿਲਾਂ ਬੰਦ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ ਅਤੇ ਇਸ ਦੌਰਾਨ ਆਉਣ ਵਾਲੇ ਕਿਸੇ ਵੀ ਪੈਨਿਕ ਨੂੰ ਫੜਨ ਦੀ ਸਹੂਲਤ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਦਸਤਾਵੇਜ਼ ਦਾ ਪਹਿਲਾ zh-CN ਅਨੁਵਾਦ

##### 2022/08/23

* VMess ਅਤੇ Trojan ਲਈ [V2Ray ਟ੍ਰਾਂਸਪੋਰਟ](/configuration/shared/v2ray-transport/) ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* Naive ਇਨਬਾਊਂਡ ਵਿੱਚ ਸਧਾਰਨ HTTP ਬੇਨਤੀਆਂ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ (ਹੁਣ ਇਸ ਨੂੰ nginx ਨਾਲ ਵਰਤਿਆ ਜਾ ਸਕਦਾ ਹੈ)
* ਪ੍ਰੌਕਸੀ ਪ੍ਰੋਟੋਕੋਲ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* ਸ਼ੁਰੂਆਤ ਤੋਂ ਬਾਅਦ ਮੈਮੋਰੀ ਖਾਲੀ ਕੀਤੀ ਜਾਂਦੀ ਹੈ
* HTTP ਬੇਨਤੀਆਂ ਵਿੱਚ X-Forward-For ਪਾਰਸ ਕੀਤਾ ਜਾਂਦਾ ਹੈ
* SIGHUP ਸਿਗਨਲ ਸੰਭਾਲਿਆ ਜਾਂਦਾ ਹੈ

##### 2022/08/22

* ਹਰੇਕ [DNS ਸਰਵਰ](/configuration/dns/server/) ਲਈ ਰਣਨੀਤੀ ਸੈਟਿੰਗ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* ਆਊਟਬਾਊਂਡ ਵਿਕਲਪਾਂ ਵਿੱਚ ਬਾਈਂਡ ਪਤਾ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

##### 2022/08/21

* [Tor ਆਊਟਬਾਊਂਡ](/configuration/outbound/tor/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* [SSH ਆਊਟਬਾਊਂਡ](/configuration/outbound/ssh/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

##### 2022/08/20

* ip-in-fqdn socksaddr ਵਿੱਚ ਲਪੇਟਿਆ IP ਕੱਢਣ ਦੀ ਕੋਸ਼ਿਸ਼ ਕੀਤੀ ਜਾਂਦੀ ਹੈ
* Android 12 ਵਿੱਚ ਪੈਕੇਜ ਪੜ੍ਹਨ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਕੁਝ Android ਡਿਵਾਈਸਾਂ 'ਤੇ ਰੂਟਿੰਗ ਠੀਕ ਕੀਤੀ ਗਈ
* Linux 'ਤੇ ਪ੍ਰਕਿਰਿਆ ਖੋਜ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ
* SOCKS5 ਵਿੱਚ ਵਰਤੋਂਕਾਰ ਨਾਮ ਅਤੇ ਪਾਸਵਰਡ ਵਾਲੀ ਪ੍ਰਮਾਣਿਕਤਾ ਬੇਨਤੀ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਨਿੱਜੀ ਮੰਜ਼ਿਲ ਵਾਲੇ ਕਨੈਕਸ਼ਨਾਂ ਨੂੰ ਇੰਟਰਫ਼ੇਸ ਨਾਲ ਬਾਈਂਡ ਨਹੀਂ ਕੀਤਾ ਜਾਂਦਾ ਹੈ
* [Trojan ਕਨੈਕਸ਼ਨ ਫ਼ਾਲਬੈਕ](/configuration/inbound/trojan#fallback) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

##### 2022/08/19

* Hysteria [ਇਨਬਾਊਂਡ](/configuration/inbound/hysteria/) ਅਤੇ [ਆਊਟਬਾਊਂਡ](/configuration/outbound/hysteria/) ਸ਼ਾਮਲ ਕੀਤੇ ਗਏ
* [ACME TLS ਸਰਟੀਫ਼ਿਕੇਟ ਜਾਰੀਕਰਤਾ](/configuration/shared/tls/) ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* stdin (-c stdin) ਤੋਂ ਸੰਰਚਨਾ ਪੜ੍ਹਨ ਦੀ ਇਜਾਜ਼ਤ ਦਿੱਤੀ ਗਈ
* gVisor ਨੂੰ 20220815.0 'ਤੇ ਅੱਪਡੇਟ ਕੀਤਾ ਗਿਆ

##### 2022/08/18

* lwip ਸਟੈਕ ਨਾਲ ਪ੍ਰਕਿਰਿਆ ਲੱਭਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* shadowsocks ਸਰਵਰ ਵਿੱਚ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* Darwin tun ਵਿੱਚ ਕਰੈਸ਼ ਹੋਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ
* ਫ਼ਾਈਲ ਵਿੱਚ ਲੌਗ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

##### 2022/08/17

* ਅਸਿੰਕ੍ਰੋਨਸ DNS ਟ੍ਰਾਂਸਪੋਰਟਾਂ ਵਿੱਚ ਸੁਧਾਰ ਕੀਤਾ ਗਿਆ

##### 2022/08/16

* ip_version (route/dns) ਨਿਯਮ ਆਈਟਮ ਸ਼ਾਮਲ ਕੀਤੀ ਗਈ
* [WireGuard](/configuration/outbound/wireguard/) ਆਊਟਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

##### 2022/08/15

* [Tun](/configuration/inbound/tun/) ਰੂਟਿੰਗ ਵਿੱਚ uid, Android ਵਰਤੋਂਕਾਰ ਅਤੇ ਪੈਕੇਜ ਨਿਯਮਾਂ ਦਾ ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ।

##### 2022/08/13

* DNS ਵਿੱਚ ਇੱਕੋ ਸਮੇਂ ਕਈ ਵਾਰ ਲਿਖਣ ਦੀ ਸਮੱਸਿਆ ਠੀਕ ਕੀਤੀ ਗਈ

##### 2022/08/12

* ਪ੍ਰਦਰਸ਼ਨ ਵਿੱਚ ਸੁਧਾਰ
* [SOCKS](/configuration/outbound/socks/) ਆਊਟਬਾਊਂਡ ਲਈ UoT ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) ਆਊਟਬਾਊਂਡ ਲਈ UoT ਵਿਕਲਪ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ ਅਤੇ ਸਾਰੇ ਇਨਬਾਊਂਡਾਂ ਲਈ UoT ਸਮਰਥਨ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ

##### 2022/08/10

* ਸਾਰੀਆਂ ਸਹੂਲਤਾਂ ਵਾਲਾ [Naive](/configuration/inbound/naive/) ਇਨਬਾਊਂਡ ਸ਼ਾਮਲ ਕੀਤਾ ਗਿਆ
* iKirby ਨੇ ਡਿਫ਼ੌਲਟ DNS ਸਰਵਰ ਦਾ ਵਿਕਲਪ ਠੀਕ ਕੀਤਾ [#9]

##### 2022/08/09

ਇਸ ਤੋਂ ਪਹਿਲਾਂ ਦੀਆਂ ਤਬਦੀਲੀਆਂ ਦਾ ਕੋਈ ਰਿਕਾਰਡ ਨਹੀਂ ਹੈ।

[#9]: https://github.com/SagerNet/sing-box/pull/9
